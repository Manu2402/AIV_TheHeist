using System.Collections;
using UnityEngine;

public class EnemyShooter : MonoBehaviour, IShooter
{
    #region PrivateFields

    private int currentAmmo;
    private bool canShoot;
    private float reloadTimer = 0f;
    private float fireTime = 0f;

    private readonly Vector3[] directions = new Vector3[10];
    private Transform boneWeapon;
    private bool isReloading = false;
    private Animator animator;

    private AudioConfigScriptableObject AudioConfig;
    private AudioSource ShootignAudioSource;

    #endregion

    #region SerializeField

    [SerializeField] private WeaponData weaponData;
    [SerializeField] private float randomRange;
    [SerializeField] private TrailRenderer trailRenderer;

    #endregion

    #region Properties

    public WeaponData WeaponData
    {
        get { return weaponData; }
    }

    #endregion

    #region Mono

    public void Start()
    {
        currentAmmo = weaponData.MaxAmmoForMagazine;
        canShoot = true;
        animator = GetComponent<Animator>();

        SetDirectionShoot();

        Transform[] allBones = gameObject.GetComponentsInChildren<Transform>();
        boneWeapon = FindBone(allBones, "WeaponHand_R");

        GameObject instance = Instantiate(WeaponData.Prefab, boneWeapon.position, boneWeapon.rotation);
        instance.layer = gameObject.layer;
        instance.transform.SetParent(boneWeapon);
        instance.GetComponent<MeshCollider>().enabled = false;

        ShootignAudioSource = instance.GetComponent<AudioSource>();
        AudioConfig = weaponData.AudioConfig;
    }

    public void FixedUpdate()
    {
        if (reloadTimer > 0f)
        {
            reloadTimer -= Time.deltaTime;

            if (reloadTimer <= 0f)
            {
                currentAmmo = weaponData.MaxAmmoForMagazine;
                canShoot = true;
                isReloading = false;
            }
        }

        if (fireTime > 0f)
        {
            fireTime -= Time.deltaTime;

            if (fireTime <= 0f)
            {
                canShoot = true;
            }
        }
    }

    #endregion

    #region PrivateMethods

    private void SetDirectionShoot()
    {
        for (int i = 0; i < directions.Length; i++)
        {
            float randomX = Random.Range(-randomRange, randomRange);
            float randomY = Random.Range(-randomRange, randomRange);
            float randomZ = Random.Range(-randomRange, randomRange);
            directions[i] = new Vector3(randomX, randomY, randomZ);
        }
    }

    private Transform FindBone(Transform[] allBones, string boneName)
    {
        foreach (Transform bone in allBones)
        {
            if (bone.name == boneName)
            {
                return bone;
            }
        }

        return null;
    }

    private IEnumerator SpawnTrail(Vector3 initialPos, Vector3 targetPosition) // Use GameObject instead of TrailRenderer,
    {
        TrailRenderer trail = GameObject.Instantiate(trailRenderer, initialPos, Quaternion.identity);
        float time = 0;
        Vector3 startPosition = trail.transform.position;

        while (time < weaponData.RateOfFire * 3)
        {
            if (!trail) yield return null;

            trail.transform.position = Vector3.Lerp(startPosition, targetPosition, time);
            time += Time.deltaTime / trail.time;

            yield return null;
        }

        Destroy(trail.gameObject, time);
    }

    #endregion

    #region IShooter

    public void Reload()
    {
        if (currentAmmo >= weaponData.MaxAmmoForMagazine || reloadTimer > 0f)
        {
            return;
        }

        if (currentAmmo == 0 && ShootignAudioSource != null)
        {
            AudioConfig.PlayOutOfAmmo(ShootignAudioSource);
        }

        if (ShootignAudioSource != null)
        {
            AudioConfig.PlayReloadClip(ShootignAudioSource);
        }

        animator.SetTrigger("Reload");
        canShoot = false;
        isReloading = true;
        reloadTimer = weaponData.ReloadTime;
    }

    public bool Shoot(Vector3 initialPosition, Vector3 direction, ShootType WeaponData)
    {
        if (canShoot && currentAmmo > 0)
        {
            currentAmmo--;
            fireTime = weaponData.RateOfFire;
            canShoot = false;
            AudioConfig.PlayShootingClip(ShootignAudioSource, currentAmmo == 1);

            int randomDirectionIndex = UnityEngine.Random.Range(0, directions.Length);
            Vector3 randomDirection = directions[randomDirectionIndex];
            Vector3 finalDirection = direction + randomDirection;

            if (Physics.Raycast(initialPosition, finalDirection, out RaycastHit hit, weaponData.Range))
            {
                if (hit.collider.gameObject.GetComponent<IDamageble>() == null && hit.collider.gameObject != gameObject)
                {
                    Vector3 endPosition = initialPosition + finalDirection * weaponData.Range;
                    Debug.DrawLine(initialPosition, endPosition, Color.red, 0.1f);
                    StartCoroutine(SpawnTrail(initialPosition, endPosition));
                }

                if (hit.collider.gameObject.CompareTag("Player"))
                {
                    IDamageble playerDamager = hit.collider.gameObject.GetComponent<IDamageble>();
                    playerDamager.TakeDamage(weaponData.DamageContainer);
                    Debug.DrawLine(initialPosition, hit.point, Color.green, 0.1f);
                    StartCoroutine(SpawnTrail(initialPosition, hit.point));
                }
            }
            else
            {
                Vector3 endPosition = initialPosition + finalDirection * weaponData.Range;
                Debug.DrawLine(initialPosition, endPosition, Color.red, 0.1f);
                StartCoroutine(SpawnTrail(initialPosition, endPosition));
            }
        }
        else if (fireTime <= 0f)
        {
            Reload();
        }

        return isReloading;
    }

    #endregion
}
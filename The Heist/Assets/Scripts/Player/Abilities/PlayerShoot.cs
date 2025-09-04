using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{
    public class PlayerShoot : PlayerAbilityBase, IShooter
    {
        private const string reloadStringParameter = "Reload";

        #region Variables

        [SerializeField] private Transform socketShoot;
        [SerializeField] private TrailRenderer trailRenderer;

        private AudioConfigScriptableObject AudioConfig;
        private AudioSource ShootingAudioSource;

        // Bleh.
        private WeaponData currentWeaponData
        {
            get { return playerController.CurrentWeaponData; }
            set { playerController.CurrentWeaponData = value; }
        }

        private int currentWeaponIndex;

        private int currentAmmoInMagazine;

        private float reloadTimer = 0.0f;
        private float fireTime;

        private bool canShoot = true;

        private bool hasShot = false;
        private bool hasMultiShot = false;
        private GameObject weaponVisual;

        #endregion

        #region Mono

        private void OnEnable()
        {
            InputManager.Player.Shoot.performed += OnShootPerformed;
            InputManager.Player.Shoot.canceled += OnShootCanceled;
            playerController.OnChangeWeapon += ChangeWeapon;
            playerController.OnPickUpItem += PickUpWeapon;
        }

        private void OnDisable()
        {
            InputManager.Player.Shoot.performed -= OnShootPerformed;
            InputManager.Player.Shoot.canceled -= OnShootCanceled;
            playerController.OnChangeWeapon -= ChangeWeapon;
            playerController.OnPickUpItem -= PickUpWeapon;
        }

        private void FixedUpdate()
        {
            if (reloadTimer > 0f)
            {
                reloadTimer -= Time.fixedDeltaTime;
                return;
            }

            if (fireTime > 0f)
            {
                fireTime -= Time.fixedDeltaTime;
                return;
            }

            if (!canShoot)
            {
                canShoot = true;
            }

            if (!hasMultiShot) return;
            InternalOnShootPerformed();
        }

        #endregion

        #region PrivateMethods

        private void OnShootPerformed(InputAction.CallbackContext context)
        {
            InternalOnShootPerformed();
        }

        private void InternalOnShootPerformed()
        {
            if (currentWeaponData == null) return;

            if (CanShoot())
            {
                Vector3 initialPosition = playerController.CameraPositionTransform.position;
                Vector3 finalPosition = initialPosition + (playerController.CameraPositionTransform.forward * currentWeaponData.Range);

                Shoot(initialPosition, finalPosition, currentWeaponData.TypeOfShoot);
            }
            else if (fireTime <= 0f)
            {
                Reload();
            }
            else if (currentAmmoInMagazine == 0 && ShootingAudioSource != null)
            {
                AudioConfig.PlayOutOfAmmo(ShootingAudioSource);
            }
        }

        private void OnShootCanceled(InputAction.CallbackContext context)
        {
            hasShot = false;
            hasMultiShot = false;
        }

        private bool CanShoot()
        {
            return !isPrevented && currentAmmoInMagazine > 0 && canShoot && playerController.IsAiming;
        }

        private void ChangeWeapon(WeaponData newWeapon)
        {
            if (currentWeaponData == newWeapon) return;

            currentWeaponData = newWeapon;
            currentWeaponIndex = playerController.Inventory.FindWeaponSlot(currentWeaponData);
            ReloadCurrentAmmo();
            VisualChangeWeapon(newWeapon);
            ShootingAudioSource = weaponVisual.GetComponent<AudioSource>();
            AudioConfig = currentWeaponData.AudioConfig;
        }

        private void VisualChangeWeapon(WeaponData data)
        {
            Destroy(weaponVisual);
            weaponVisual = Instantiate(data.Prefab, playerController.BoneWeapon.position, playerController.BoneWeapon.rotation);
            weaponVisual.transform.SetParent(playerController.BoneWeapon);
        }

        private void PickUpWeapon(ItemData item)
        {
            if (!(item is WeaponData) || currentWeaponData == null) return;
            WeaponData newWeapon = item as WeaponData;
            if (newWeapon.ItemType != currentWeaponData.ItemType) return;
            ChangeWeapon(newWeapon);
        }

        private void ReloadCurrentAmmo()
        {
            currentAmmoInMagazine = playerController.Inventory.InventorySlots[currentWeaponIndex].Amount >= currentWeaponData.MaxAmmoForMagazine
                ? currentWeaponData.MaxAmmoForMagazine
                : playerController.Inventory.InventorySlots[currentWeaponIndex].Amount;
        }


        private void ComputeShootRange(Vector3 initialPosition, Vector3 finalPosition)
        {
            Vector3 contactPoint = Vector3.zero;

            if (Physics.Linecast(initialPosition, finalPosition, out RaycastHit hit))
            {
                contactPoint = hit.point;
                Debug.DrawLine(socketShoot.position, contactPoint, Color.red, .1f);
                StartCoroutine(SpawnTrail(socketShoot.position, contactPoint));

                IDamageble damageble = hit.collider.gameObject.GetComponent<IDamageble>();
                if (damageble == null) return;
                damageble.TakeDamage(currentWeaponData.DamageContainer);
            }
            else
            {
                contactPoint = finalPosition;
                Debug.DrawLine(socketShoot.position, finalPosition, Color.red, .1f);
                StartCoroutine(SpawnTrail(socketShoot.position, finalPosition));
            }
        }

        private IEnumerator SpawnTrail(Vector3 initialPos, Vector3 targetPosition)
        {
            TrailRenderer trail = GameObject.Instantiate(trailRenderer, initialPos, Quaternion.identity);
            Vector3 startPosition = trail.transform.position;
            float time = 0;

            while (time < 0.8)
            {
                if (!trail) yield return null;

                trail.transform.position = Vector3.Lerp(startPosition, targetPosition, time);
                time += Time.deltaTime / trail.time;

                yield return null;
            }

            Destroy(trail.gameObject, time);
        }

        #endregion

        #region ShootTypes

        private void ShotgunShot(Vector3 initialPosition, Vector3 finalPosition)
        {
            float randomRange = 2f;
            for (int i = 0; i < 5; i++)
            {
                float randomX = UnityEngine.Random.Range(-randomRange, randomRange);
                float randomY = UnityEngine.Random.Range(-randomRange, randomRange);
                float randomZ = UnityEngine.Random.Range(-randomRange, randomRange);
                Vector3 randDirection = new Vector3(randomX, randomY, randomZ);

                Vector3 contactPoint = Vector3.zero;

                if (Physics.Linecast(initialPosition, finalPosition + randDirection, out RaycastHit hit))
                {
                    contactPoint = hit.point;
                    Debug.DrawLine(socketShoot.position, contactPoint, Color.red, .1f);
                    StartCoroutine(SpawnTrail(socketShoot.position, contactPoint));

                    IDamageble damageble = hit.collider.gameObject.GetComponent<IDamageble>();
                    if (damageble == null) continue;
                    damageble.TakeDamage(currentWeaponData.DamageContainer);
                }
                else
                {
                    contactPoint = finalPosition + randDirection;
                    Debug.DrawLine(socketShoot.position, finalPosition + randDirection, Color.red, .1f);
                    StartCoroutine(SpawnTrail(socketShoot.position, finalPosition + randDirection));
                }
            }

            Reload();
        }

        #endregion

        #region InputMethods

        public override void OnInputDisabled()
        {
            isPrevented = true;
        }

        public override void OnInputEnabled()
        {
            isPrevented = false;
        }

        public override void StopAbility() { }

        #endregion

        #region IShooter

        public void Reload()
        {
            if (currentAmmoInMagazine > 0) return;
            if (reloadTimer > 0f)
            {
                playerController.OnReloadEnded?.Invoke();
                return;
            }

            canShoot = false;
            ReloadCurrentAmmo();
            if (currentAmmoInMagazine > 0)
            {
                playerController.OnReloadStarted?.Invoke();
                playerVisual.SetAnimatorParameter("Aim", false);
                playerVisual.SetAnimatorParameter(reloadStringParameter);
                reloadTimer = currentWeaponData.ReloadTime;
                if (ShootingAudioSource != null)
                {
                    AudioConfig.PlayReloadClip(ShootingAudioSource);
                }
            }
        }

        public bool Shoot(Vector3 initialPosition, Vector3 finalPosition, ShootType currentShootType)
        {
            canShoot = false;
            fireTime = currentWeaponData.RateOfFire;
            currentAmmoInMagazine--;
            AudioConfig.PlayShootingClip(ShootingAudioSource, currentAmmoInMagazine == 1);
            GlobalEventManager.CastEvent(GlobalEventIndex.Shoot, GlobalEventArgsFactory.ShootFactory(currentWeaponData.Prefab, 1));
            playerController.Inventory.InventorySlots[currentWeaponIndex].AddAmount(-1);

            switch (currentShootType)
            {
                case ShootType.Single:
                    if (hasShot) return true;
                    ComputeShootRange(initialPosition, finalPosition);
                    break;
                case ShootType.Multiple:
                    hasMultiShot = true;
                    ComputeShootRange(initialPosition, finalPosition);
                    break;
                case ShootType.Shotgun:
                    ShotgunShot(initialPosition, finalPosition);
                    break;
                default: return true;
            }

            return true;
        }

        #endregion
    }
}
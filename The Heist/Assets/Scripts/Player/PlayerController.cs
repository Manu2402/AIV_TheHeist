using Cinemachine;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Player
{
    public class PlayerController : MonoBehaviour, IDamageble
    {
        private const string currentSpeedParameter = "CurrentSpeed";
        private const string hittedParameter = "Hitted";

        #region SerializeField
        [SerializeField]
        protected Transform playerTransform;
        [SerializeField]
        protected Rigidbody playerRigidbody;
        [SerializeField]
        protected Collider playerPhysicsCollider;
        [SerializeField]
        protected PlayerVisual playerVisual;
        [SerializeField]
        protected Transform cameraPositionTransform;
        [SerializeField]
        protected HealthModule healthModule;
        [SerializeField]
        private Transform boneWeapon;
        #endregion

        private PlayerAbilityBase[] abilities;

        #region PlayerCollision
        public bool IsGrounded { get; set; }

        public Action OnGroundLanded;
        public Action OnGroundReleased;
        #endregion

        #region PlayerMovement
        public Vector2 ComputedDirection { get; set; }

        public Action OnWalkStarted;
        public Action OnWalkEnded;

        public Action OnRunStarted;
        public Action OnRunEnded;
        #endregion

        #region PublicProperties
        public Transform PlayerTransform
        {
            get { return playerTransform; }
        }

        public Transform CameraPositionTransform
        {
            get { return cameraPositionTransform; }
        }

        public Collider PlayerPhysicsCollider
        {
            get { return playerPhysicsCollider; }
        }

        public Transform BoneWeapon
        {
            get { return boneWeapon; }
        }
        #endregion

        #region PlayerJump
        public bool IsJumping { get; set; }
        public Action JumpStarted;
        #endregion

        #region PlayerThrowGrenade
        public Action<IGrenade> OnThrowGrenade;
        #endregion

        #region PlayerInteract
        public Action OnItemDetected;
        public Action OnItemUndetected;
        public Action<ItemData> OnPickUpItem;

        [SerializeField]
        private InventoryData inventory;
        public InventoryData Inventory { get { return inventory; } }
        #endregion

        #region PlayerAim + PlayerShoot
        public bool IsAiming { get; set; }
        public Action OnAimStarted;
        public Action OnAimEnded;

        public Action OnReloadStarted;
        public Action OnReloadEnded;

        void EndReloadAnimation()
        {
            OnReloadEnded.Invoke();

        }

        public WeaponData CurrentWeaponData { get; set; }
        #endregion

        #region PlayerChangeWeapon
        public Action<WeaponData> OnChangeWeapon;

        public bool CanChangeWeapon { get; set; }
        public void SetChangeWeaponToTrue()
        {
            CanChangeWeapon = true;
        }
        #endregion

        #region PlayerCurrency
        public Func<int, bool> OnTryToBuyItem;
        #endregion

        #region Mono
        private void Awake()
        {
            abilities = GetComponentsInChildren<PlayerAbilityBase>();
            foreach (var ability in abilities)
            {
                if (ability.enabled) return;
                ability.Init(this, playerVisual);
                ability.enabled = true;
            }

            healthModule.Reset();
        }

        private void OnEnable()
        {
            EnableInput();
            NotifyHealthUpdatedGlobal();
            cameraPositionTransform = FindObjectOfType<CinemachineBrain>().transform;
            SceneManager.sceneLoaded += OnSceneLoaded;
            healthModule.OnDeath += IsDeath;
            OnPickUpItem += HealthUpdate;
        }

        private void OnDisable()
        {
            healthModule.OnDeath -= IsDeath;
            OnPickUpItem -= HealthUpdate;
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void Start()
        {
            ResetHealth();
        }

        private void FixedUpdate()
        {
            playerVisual.SetAnimatorParameter(currentSpeedParameter, GetDistanceSquared(velocityX: playerRigidbody.velocity.x, velocityZ: playerRigidbody.velocity.z));
        }
        #endregion

        #region RigidbodyMethods 
        public Vector3 GetVelocity()
        {
            return playerRigidbody.velocity;
        }

        public void SetVelocity(Vector3 velocity)
        {
            playerRigidbody.velocity = velocity;
        }

        public void SetImpulse(Vector3 impulse)
        {
            SetVelocity(Vector3.zero);
            playerRigidbody.AddForce(impulse, ForceMode.Impulse);
        }
        #endregion

        #region PublicMethods
        public float GetDistanceSquared(float velocityX = 0f, float velocityY = 0f, float velocityZ = 0f)
        {
            return Math.Abs((velocityX * velocityX) + (velocityY + velocityY) + (velocityZ * velocityZ));
        }
        #endregion

        #region PrivateMethods
        private void DisableInput()
        {
            foreach (var ability in abilities)
            {
                ability.OnInputDisabled();
            }
        }

        private void EnableInput()
        {
            foreach (var ability in abilities)
            {
                ability.OnInputEnabled();
            }
        }

        #endregion

        #region Interface IDamageble
        public void TakeDamage(DamageContainer damage)
        {
            if (healthModule.IsDead) return;
            if (healthModule.CurrentHP <= 0) return;
            InternalTakeDamage(damage);
        }
        #endregion

        #region HealthModule
        public void ResetHealth()
        {
            healthModule.Reset();
            NotifyHealthUpdatedGlobal();
        }

        private void HealthUpdate(ItemData item)
        {
            if (!(item is ConsumableData)) return;
            ConsumableData medikit = (ConsumableData)item;
            healthModule.IncreaseHealth(medikit.HP);
            NotifyHealthUpdatedGlobal();
        }

        private void InternalTakeDamage(DamageContainer damage)
        {
            healthModule.TakeDamage(damage);
            playerVisual.SetAnimatorParameter(hittedParameter);
            NotifyHealthUpdatedGlobal();
        }

        private void IsDeath()
        {
            playerRigidbody.useGravity = false;
            CapsuleCollider playerCapsule = GetComponent<CapsuleCollider>();
            playerCapsule.enabled = false;
            DisableInput();
            playerVisual.SetAnimatorParameter("Death");
            GlobalEventManager.CastEvent(GlobalEventIndex.WinLoseLevel, GlobalEventArgsFactory.WinLoseLevelFactory(false, 0));
            StartCoroutine(RespawnCoroutine());
        }

        private IEnumerator RespawnCoroutine()
        {
            yield return new WaitForSeconds(3f);
            ChangeScene changeScene = FindObjectOfType<ChangeScene>();
            if (changeScene == null) yield return null;
            playerRigidbody.useGravity = true;
            CapsuleCollider playerCapsule = GetComponent<CapsuleCollider>();
            playerCapsule.enabled = true;
            healthModule.Reset();
            EnableInput();
            playerVisual.SetAnimatorParameter("Respawn");
            changeScene.ChangeSceneStarter = true;
        }

        private void NotifyHealthUpdatedGlobal()
        {
            GlobalEventManager.CastEvent(GlobalEventIndex.PlayerHealthUpdated,
                GlobalEventArgsFactory.PlayerHealthUpdatedFactory(healthModule.MaxHP, healthModule.CurrentHP));
        }

        private void OnSceneLoaded(Scene arg0, LoadSceneMode arg1)
        {
            NotifyHealthUpdatedGlobal();
        }
        #endregion
    }
}
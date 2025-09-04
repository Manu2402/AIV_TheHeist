using UnityEngine.InputSystem;

namespace Player
{
    public class PlayerChangeWeapon : PlayerAbilityBase
    {
        private const string riflePullOutAnimatorParameter = "Rifle Pull Out";

        // Bleh.
        private bool canChangeWeapon
        {
            get { return playerController.CanChangeWeapon; }
            set { playerController.CanChangeWeapon = value; }
        }

        private int lastWeaponSlotChanged;

        #region Mono
        
        private void OnEnable()
        {
            InputManager.Player.ChangeWeapon.performed += OnChangeWeaponPerformed;

            playerController.OnGroundReleased += OnGroundReleased;
            playerController.OnGroundLanded += OnGroundLanded;

            playerController.OnAimStarted += OnAimStarted;
            playerController.OnAimEnded += OnAimEnded;
        }

        private void OnDisable()
        {
            InputManager.Player.ChangeWeapon.performed -= OnChangeWeaponPerformed;

            playerController.OnGroundReleased -= OnGroundReleased;
            playerController.OnGroundLanded -= OnGroundLanded;

            playerController.OnAimStarted += OnAimStarted;
            playerController.OnAimEnded += OnAimEnded;
        }
        
        #endregion

        #region Callbacks
        
        private void OnGroundLanded()
        {
            canChangeWeapon = true;
        }

        private void OnGroundReleased()
        {
            canChangeWeapon = false;
        }

        private void OnAimEnded()
        {
            isPrevented = false;
        }

        private void OnAimStarted()
        {
            isPrevented = true;
        }
        
        #endregion

        #region PrivateMethods
        
        private void OnChangeWeaponPerformed(InputAction.CallbackContext context)
        {
            if (!CanChangeWeapon()) return;

            int currentWeaponSlotChanged;
            WeaponData weapon;
            if (context.control.displayName.Equals("D-Pad Left"))
            {
                currentWeaponSlotChanged = 1;
            }
            else if (context.control.displayName.Equals("D-Pad Right"))
            {  
                currentWeaponSlotChanged = 2;
            }
            else
            {
                currentWeaponSlotChanged = int.Parse(context.control.displayName);
            }
            switch (currentWeaponSlotChanged)
            {
                case 1:
                    weapon = (WeaponData)playerController.Inventory.GetItem((int)ItemType.FirstWeapon);
                    break;
                case 2:
                    weapon = (WeaponData)playerController.Inventory.GetItem((int)ItemType.SecondWeapon);
                    break;
                default: return;
            }
            if (weapon == null) return;
            if (lastWeaponSlotChanged == currentWeaponSlotChanged) return;

            canChangeWeapon = false;
            lastWeaponSlotChanged = currentWeaponSlotChanged;

            playerVisual.SetAnimatorParameter(riflePullOutAnimatorParameter);
            playerController.OnChangeWeapon?.Invoke(weapon);
        }

        private bool CanChangeWeapon()
        {
            return !isPrevented && canChangeWeapon;
        }
        
        #endregion

        #region PublicMethods
        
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
    }
}
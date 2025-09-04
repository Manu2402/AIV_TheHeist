using Cinemachine;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{
    public class PlayerAim : PlayerAbilityBase
    {
        private const string aimStringParameter = "Aim";

        #region SerializeField
        [SerializeField]
        private CinemachineVirtualCamera vCam;
        [SerializeField]
        private float zoomInValue;
        [SerializeField]
        private string[] animationBlockingAimNames;
        #endregion

        #region Mono
        private void OnEnable()
        {
            InputManager.Player.Aim.performed += OnAimPerformed;
            InputManager.Player.Aim.canceled += OnAimCanceled;

            playerController.OnGroundLanded += OnGroundLanded; // Enable
            playerController.OnGroundReleased += OnGroundReleased; // Disable
            playerController.OnRunEnded += OnRunEnded; // Enable
            playerController.OnRunStarted += OnRunStarted; // Disable
            playerController.OnReloadStarted += OnReloadStarted; // Disable
            playerController.OnReloadEnded += OnReloadEnded; // Enable
        }

        private void OnDisable()
        {
            InputManager.Player.Aim.performed -= OnAimPerformed;
            InputManager.Player.Aim.canceled -= OnAimCanceled;

            playerController.OnGroundLanded -= OnGroundLanded; // Enable
            playerController.OnGroundReleased -= OnGroundReleased; // Disable
            playerController.OnRunEnded -= OnRunEnded; // Enable
            playerController.OnRunStarted -= OnRunStarted; // Disable
            playerController.OnReloadStarted -= OnReloadStarted; // Disable
            playerController.OnReloadEnded -= OnReloadEnded; // Enable
        }
        #endregion

        #region Callbacks
        private void OnRunStarted()
        {
            StopAbility();
        }

        private void OnRunEnded()
        {
            SetAimEnable(true);
        }

        private void OnReloadStarted()
        {
            SetAimEnable(false);
        }

        private void OnReloadEnded()
        {
            SetAimEnable(true);

            if (!playerController.IsAiming) return;
            InternalOnAimPerformed();
        }

        private void OnGroundReleased()
        {
            StopAbility();
        }

        private void OnGroundLanded()
        {
            SetAimEnable(true);
        }
        #endregion

        #region PrivateMethods
        private bool CanAim()
        {
            return !isPrevented
                && playerController.CurrentWeaponData != null
                && playerVisual.CheckAnimationInAnimator(animationBlockingAimNames);
        }

        private void SetAimEnable(bool value)
        {
            isPrevented = !value;
        }

        private void InternalOnAimPerformed()
        {
            if (!CanAim()) return;
            playerController.IsAiming = true;
            playerVisual.SetAnimatorParameter(aimStringParameter, playerController.IsAiming);
            vCam.m_Lens.FieldOfView = zoomInValue;
            playerController.OnAimStarted?.Invoke();
        }

        private void OnAimPerformed(InputAction.CallbackContext context)
        {
            InternalOnAimPerformed();
        }

        private void OnAimCanceled(InputAction.CallbackContext context)
        {
            playerController.IsAiming = false;
            playerVisual.SetAnimatorParameter(aimStringParameter, playerController.IsAiming);
            vCam.m_Lens.FieldOfView = 45;
            playerController.OnAimEnded?.Invoke();
        }
        #endregion

        #region PublicMethods
        public override void OnInputDisabled()
        {
            StopAbility();
        }

        public override void OnInputEnabled()
        {
            SetAimEnable(true);
        }

        public override void StopAbility()
        {
            SetAimEnable(false);

            playerController.IsAiming = false;
            playerVisual.SetAnimatorParameter(aimStringParameter, playerController.IsAiming);
            vCam.m_Lens.FieldOfView = 45;
        }
        #endregion
    }
}
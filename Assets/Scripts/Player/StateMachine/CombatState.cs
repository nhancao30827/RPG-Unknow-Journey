using StarterAssets;
using UnityEngine;

namespace RPGCore
{
    /// <summary>
    /// Handles the combat state of the player, managing weapon drawing/sheathing,
    /// combat movement, rotations, and transitions to other states.
    /// </summary>
    public class CombatState : PlayerState
    {
        #region Constants
        private const float WEAPON_TRANSITION_TIME = 1.0f;
        private const int ROLL_RESET_FRAMES = 3;
        private const float SPEED_OFFSET = 0.1f;
        private const float ANIMATION_BLEND_THRESHOLD = 0.01f;
        #endregion

        #region State Properties
        public override PlayerStateType StateType => PlayerStateType.Combat;
        public bool IsWeaponDrawn => weaponState.IsDrawn;
        #endregion

        #region Private Fields
        // Weapon state management
        private readonly WeaponStateManager weaponState;

        // Movement and animation
        private float currentSpeed;
        private float animationBlend;

        // Roll state tracking
        private bool wasRolling;
        private int frameCountSinceRoll;

        // State flags
        private bool hasEnteredOnce;
        private bool isExiting;
        private bool isAttacking;
        #endregion

        #region Constructor
        public CombatState(ThirdPersonController controller, StateMachine<PlayerStateType> stateMachine)
            : base(controller, stateMachine)
        {
            weaponState = new WeaponStateManager(controller, WEAPON_TRANSITION_TIME);
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Sets the rolling state flag, typically called when transitioning from roll state
        /// </summary>
        public void SetWasRolling(bool value)
        {
            wasRolling = value;
            frameCountSinceRoll = 0;
            Debug.Log($"Roll state set to: {wasRolling}");
        }
        #endregion

        #region State Machine Overrides
        public override void Enter()
        {
            hasEnteredOnce = true;
            isExiting = false;

            // Reset input flags to prevent unwanted actions
            ResetInputFlags();

            Debug.Log($"Entering Combat State - wasRolling: {wasRolling}, weaponDrawn: {weaponState.IsDrawn}");

            // Handle different entry scenarios
            if (wasRolling)
            {
                MaintainCombatStateAfterRoll();
            }
            else if (ShouldDrawWeaponOnEntry())
            {
                weaponState.StartDrawing();
            }

            LogCurrentState();
        }

        public override void Update()
        {
            var input = controller.GetInput();

            // Update all systems
            weaponState.Update();
            HandleWeaponToggle(input);
            HandleMovement(input);
            HandleRotation(input);
            UpdateAnimations(input);
            UpdateRollState();

            LogStateIfNeeded(input);
        }

        public override void Exit()
        {
            Debug.Log($"Exiting Combat State - wasRolling: {wasRolling}, weaponDrawn: {weaponState.IsDrawn}");
            isExiting = true;

            // Sheath weapon if conditions are met
            if (ShouldSheathWeaponOnExit())
            {
                weaponState.StartSheathing();
            }
        }

        public override PlayerStateType? CheckTransitions()
        {
            // Block transitions during weapon transitions or while exiting
            if (ShouldBlockTransitions())
            {
                Debug.Log("Transition blocked: In weapon transition or exiting");
                return null;
            }

            // Check for ground state transition
            if (CanTransitionToGround())
            {
                Debug.Log("Transitioning to Ground state");
                return PlayerStateType.Ground;
            }

            // Handle input-based transitions
            var input = controller.GetInput();
            return HandleInputTransitions(input);
        }

        public override bool CanTransitionTo(PlayerStateType targetState)
        {
            if (weaponState.IsTransitioning)
            {
                Debug.Log("Transition blocked: Weapon is transitioning");
                return false;
            }

            return targetState switch
            {
                PlayerStateType.Ground => CanTransitionToGroundState(),
                PlayerStateType.Jump => true,
                PlayerStateType.Fall => true,
                PlayerStateType.Attack => weaponState.IsDrawn && !weaponState.IsTransitioning,
                PlayerStateType.Roll => weaponState.IsDrawn && !weaponState.IsTransitioning,
                _ => false
            };
        }
        #endregion

        #region Private Helper Methods

        #region Input Handling
        /// <summary>
        /// Resets all input flags to prevent unwanted actions on state entry
        /// </summary>
        private void ResetInputFlags()
        {
            var input = controller.GetInput();
            input.AttackInput(false);
            input.RollInput(false);
        }

        /// <summary>
        /// Handles weapon toggle input from the player
        /// </summary>
        private void HandleWeaponToggle(StarterAssetsInputs input)
        {
            if (!input.toggleWeapon) return;

            input.ToggleWeaponValue(false);
            Debug.Log($"Weapon toggle requested - current state: drawn={weaponState.IsDrawn}, exiting={isExiting}");

            // Block toggle during transitions or specific states
            if (weaponState.IsTransitioning)
            {
                Debug.LogWarning("Weapon toggle blocked: Currently transitioning");
                return;
            }

            // Toggle weapon state
            if (weaponState.IsDrawn)
            {
                weaponState.StartSheathing();
                ResetRollState();
            }
            else
            {
                weaponState.StartDrawing();
            }
        }

        /// <summary>
        /// Processes input-based state transitions
        /// </summary>
        private PlayerStateType? HandleInputTransitions(StarterAssetsInputs input)
        {
            // Handle jump input (consume but don't transition in combat)
            if (input.jump)
            {
                input.JumpInput(false);
                Debug.Log("Jump input consumed in Combat state");
            }

            // Attack transition
            if (input.attack && weaponState.IsDrawn && !weaponState.IsTransitioning)
            {
                input.AttackInput(false);
                isAttacking = true;
                Debug.Log("Transitioning to Attack state");
                return PlayerStateType.Attack;
            }

            // Roll transition
            if (input.roll && controller.Grounded && weaponState.IsDrawn && !weaponState.IsTransitioning)
            {
                input.RollInput(false);
                Debug.Log("Transitioning to Roll state");
                return PlayerStateType.Roll;
            }

            // Fall transition
            if (!controller.Grounded && controller.GetVerticalVelocity() < 0f)
            {
                Debug.Log("Transitioning to Fall state");
                return PlayerStateType.Fall;
            }

            return null;
        }
        #endregion

        #region Movement and Animation
        /// <summary>
        /// Handles character movement based on input
        /// </summary>
        private void HandleMovement(StarterAssetsInputs input)
        {
            // Calculate target speed based on input
            float targetSpeed = input.move == Vector2.zero ? 0f : controller.MoveSpeed;
            float currentHorizontalSpeed = controller.GetHorizontalSpeed();
            float inputMagnitude = input.analogMovement ? input.move.magnitude : 1f;

            // Smooth speed interpolation
            if (Mathf.Abs(currentHorizontalSpeed - targetSpeed) > SPEED_OFFSET)
            {
                currentSpeed = Mathf.Lerp(currentHorizontalSpeed, targetSpeed * inputMagnitude,
                                        Time.deltaTime * controller.SpeedChangeRate);
                currentSpeed = Mathf.Round(currentSpeed * 1000f) / 1000f;
            }
            else
            {
                currentSpeed = targetSpeed;
            }

            controller.MoveCharacter(currentSpeed, input.move);
        }

        /// <summary>
        /// Handles character rotation based on movement input
        /// </summary>
        private void HandleRotation(StarterAssetsInputs input)
        {
            if (input.move != Vector2.zero)
            {
                controller.RotateTowardsMovement(input.move);
            }
        }

        /// <summary>
        /// Updates animation parameters based on current movement
        /// </summary>
        private void UpdateAnimations(StarterAssetsInputs input)
        {
            // Smooth animation blend
            animationBlend = Mathf.Lerp(animationBlend, currentSpeed, Time.deltaTime * controller.SpeedChangeRate);

            // Clamp small values to zero for cleaner animations
            if (animationBlend < ANIMATION_BLEND_THRESHOLD)
                animationBlend = 0f;

            float inputMagnitude = input.analogMovement ? input.move.magnitude : 1f;
            UpdateAnimator(animationBlend, inputMagnitude);
        }
        #endregion

        #region State Management
        /// <summary>
        /// Maintains combat state when returning from roll
        /// </summary>
        private void MaintainCombatStateAfterRoll()
        {
            weaponState.SetDrawn(true);
            controller.SetAnimatorBool("IsCombat", true);
            Debug.Log("Maintaining Combat state after roll");
        }

        /// <summary>
        /// Updates roll state tracking for proper transitions
        /// </summary>
        private void UpdateRollState()
        {
            if (!wasRolling) return;

            frameCountSinceRoll++;
            if (frameCountSinceRoll > ROLL_RESET_FRAMES)
            {
                ResetRollState();
                Debug.Log("Roll state reset after safety frames");
            }
        }

        /// <summary>
        /// Resets roll-related state flags
        /// </summary>
        private void ResetRollState()
        {
            wasRolling = false;
            frameCountSinceRoll = 0;
        }
        #endregion

        #region Transition Conditions
        /// <summary>
        /// Determines if weapon should be drawn when entering combat state
        /// </summary>
        private bool ShouldDrawWeaponOnEntry()
        {
            return !weaponState.IsDrawn &&
                   !weaponState.IsTransitioning &&
                   !weaponState.IsWaitingToDraw &&
                   !weaponState.IsWaitingToSheath;
        }

        /// <summary>
        /// Determines if weapon should be sheathed when exiting combat state
        /// </summary>
        private bool ShouldSheathWeaponOnExit()
        {
            return weaponState.IsDrawn &&
                   !weaponState.IsTransitioning &&
                   hasEnteredOnce &&
                   !weaponState.IsWaitingToSheath &&
                   !isAttacking;
        }

        /// <summary>
        /// Checks if transitions should be blocked
        /// </summary>
        private bool ShouldBlockTransitions()
        {
            return (isExiting && weaponState.IsTransitioning) ||
                   weaponState.IsTransitioning ||
                   weaponState.IsWaitingToDraw ||
                   weaponState.IsWaitingToSheath;
        }

        /// <summary>
        /// Determines if can transition to ground state
        /// </summary>
        private bool CanTransitionToGround()
        {
            return !weaponState.IsDrawn &&
                   weaponState.IsSheathed &&
                   !wasRolling &&
                   frameCountSinceRoll == 0;
        }

        /// <summary>
        /// Determines if can transition to ground state (for CanTransitionTo method)
        /// </summary>
        private bool CanTransitionToGroundState()
        {
            return (!weaponState.IsDrawn || weaponState.IsSheathed) && !wasRolling;
        }
        #endregion

        #region Debugging
        /// <summary>
        /// Logs current state information for debugging
        /// </summary>
        [System.Diagnostics.Conditional("UNITY_EDITOR")]
        private void LogCurrentState()
        {
            // Uncomment for detailed state logging
            // Debug.Log($"Combat State - wasRolling: {wasRolling}, framesSinceRoll: {frameCountSinceRoll}, " +
            //          $"weaponDrawn: {weaponState.IsDrawn}, transitioning: {weaponState.IsTransitioning}");
        }

        /// <summary>
        /// Logs state information when specific conditions are met
        /// </summary>
        private void LogStateIfNeeded(StarterAssetsInputs input)
        {
            if (input.toggleWeapon || weaponState.IsTransitioning || wasRolling)
            {
                Debug.Log($"Combat Update - weaponDrawn: {weaponState.IsDrawn}, " +
                         $"transitioning: {weaponState.IsTransitioning}, " +
                         $"waitingToDraw: {weaponState.IsWaitingToDraw}, " +
                         $"waitingToSheath: {weaponState.IsWaitingToSheath}, " +
                         $"wasRolling: {wasRolling}");
            }
        }
        #endregion

        #endregion
    }

    #region Helper Classes
    /// <summary>
    /// Manages weapon drawing and sheathing states
    /// </summary>
    internal class WeaponStateManager
    {
        private readonly ThirdPersonController controller;
        private readonly float transitionTime;

        private bool isDrawn;
        private bool isTransitioning;
        private bool isWaitingToDraw;
        private bool isWaitingToSheath;
        private bool isSheathed;
        private float transitionTimer;

        public bool IsDrawn => isDrawn;
        public bool IsTransitioning => isTransitioning;
        public bool IsWaitingToDraw => isWaitingToDraw;
        public bool IsWaitingToSheath => isWaitingToSheath;
        public bool IsSheathed => isSheathed;

        public WeaponStateManager(ThirdPersonController controller, float transitionTime)
        {
            this.controller = controller;
            this.transitionTime = transitionTime;
        }

        /// <summary>
        /// Sets the weapon drawn state directly (used for roll recovery)
        /// </summary>
        public void SetDrawn(bool drawn)
        {
            isDrawn = drawn;
            isSheathed = !drawn;
        }

        /// <summary>
        /// Starts the weapon drawing process
        /// </summary>
        public void StartDrawing()
        {
            if (isTransitioning || isWaitingToDraw || isWaitingToSheath)
            {
                Debug.Log("Cannot start drawing: Already in transition");
                return;
            }

            Debug.Log("Starting weapon draw...");
            isTransitioning = true;
            transitionTimer = transitionTime;
            isWaitingToDraw = true;
            isSheathed = false;
            controller.SetAnimatorTrigger("DrawWeapon");
        }

        /// <summary>
        /// Starts the weapon sheathing process
        /// </summary>
        public void StartSheathing()
        {
            if (isTransitioning || isWaitingToDraw || isWaitingToSheath)
            {
                Debug.LogWarning("Cannot start sheathing: Already in transition");
                return;
            }

            Debug.Log("Starting weapon sheath...");
            isTransitioning = true;
            transitionTimer = transitionTime;
            isWaitingToSheath = true;
            controller.SetAnimatorTrigger("SheathWeapon");
            controller.SetAnimatorBool("IsCombat", false);
        }

        /// <summary>
        /// Updates the weapon transition timer and completes transitions
        /// </summary>
        public void Update()
        {
            if (!isTransitioning) return;

            transitionTimer -= Time.deltaTime;

            if (transitionTimer > 0f) return;

            // Complete the transition
            isTransitioning = false;

            if (isWaitingToDraw)
            {
                CompleteDrawing();
            }
            else if (isWaitingToSheath)
            {
                CompleteSheathing();
            }
        }

        /// <summary>
        /// Completes the weapon drawing process
        /// </summary>
        private void CompleteDrawing()
        {
            isDrawn = true;
            isWaitingToDraw = false;
            Debug.Log("Weapon draw completed");
        }

        /// <summary>
        /// Completes the weapon sheathing process
        /// </summary>
        private void CompleteSheathing()
        {
            isDrawn = false;
            isWaitingToSheath = false;
            isSheathed = true;
            Debug.Log("Weapon sheath completed");
        }
    }
    #endregion
}
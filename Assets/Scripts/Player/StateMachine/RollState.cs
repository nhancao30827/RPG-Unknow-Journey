using StarterAssets;
using UnityEngine;

namespace RPGCore
{
    public class RollState : PlayerState
    {
        private float rollTimer;
        private Vector3 rollDirection;
        private float rollSpeed;

        public override PlayerStateType StateType => PlayerStateType.Roll;

        public RollState(ThirdPersonController controller, StateMachine<PlayerStateType> stateMachine)
            : base(controller, stateMachine) { }

        public override void Enter()
        {
            if (!CanStartRoll())
            {
                TransitionToPreviousState();
                return;
            }

            InitializeRoll();
        }

        public override void Update()
        {
            rollTimer -= Time.deltaTime;
            HandleRollMovement();
            controller.ApplyGravity();
        }

        public override PlayerStateType? CheckTransitions()
        {
            if (rollTimer <= 0f)
            {
                if (stateMachine.PreviousState?.StateType == PlayerStateType.Combat)
                {
                    if (stateMachine.GetState<CombatState>() is CombatState combatState)
                    {
                        combatState.SetWasRolling(true);
                        Debug.Log("Returning to CombatState after roll, wasRolling set to true");
                    }
                    return PlayerStateType.Combat;
                }
                Debug.Log("Returning to GroundState or FallState after roll");
                return controller.Grounded ? PlayerStateType.Ground : PlayerStateType.Fall;
            }
            return null;
        }

        public override bool CanTransitionTo(PlayerStateType targetState)
        {
            return targetState is PlayerStateType.Ground or PlayerStateType.Fall or PlayerStateType.Combat;
        }

        private bool CanStartRoll()
        {
            if (!controller.Grounded)
            {
                Debug.Log("Roll canceled: Not grounded");
                return false;
            }

            if (controller.GetRollCooldownRemaining() > 0f)
            {
                Debug.Log($"Roll canceled: Cooldown remaining = {controller.GetRollCooldownRemaining()}");
                return false;
            }

            if (!controller.stamina.UseStamina(controller.StaminaCostPerRoll))
            {
                Debug.Log($"Roll canceled: Insufficient stamina, Current Stamina = {controller.stamina.CurrentStamina}");
                return false;
            }

            if (controller.RollDuration <= 0f)
            {
                Debug.LogError("Roll canceled: Invalid RollDuration");
                return false;
            }

            return true;
        }

        private void InitializeRoll()
        {
            Debug.Log("Roll started successfully");
            rollTimer = controller.RollDuration;
            rollSpeed = controller.RollDistance / controller.RollDuration;

            var input = controller.GetInput();
            rollDirection = input.move != Vector2.zero
                ? controller.GetCameraRelativeDirection(new Vector3(input.move.x, 0.0f, input.move.y).normalized)
                : controller.transform.forward;

            controller.SetRotationToDirection(rollDirection);
            SetAnimatorTrigger("Roll");
            controller.PlayRollAudio();
            controller.SetRollCooldown(controller.RollCooldown);
            controller.GetInput().roll = false;
        }

        private void TransitionToPreviousState()
        {
            controller.GetInput().roll = false;
            var targetState = stateMachine.PreviousState?.StateType == PlayerStateType.Combat
                ? PlayerStateType.Combat
                : PlayerStateType.Ground;
            stateMachine.TryChangeState(targetState);
        }

        private void HandleRollMovement()
        {
            Vector3 rollMovement = rollDirection * rollSpeed * Time.deltaTime;
            controller.MoveCharacterDirect(rollMovement);
        }
    }
}
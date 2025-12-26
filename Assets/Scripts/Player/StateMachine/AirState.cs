using StarterAssets;
using UnityEngine;

namespace RPGCore
{
    public class AirState : PlayerState
    {
        private float fallTimeoutDelta;

        public override PlayerStateType StateType => PlayerStateType.Air;

        public AirState(ThirdPersonController controller, StateMachine<PlayerStateType> stateMachine)
            : base(controller, stateMachine) { }

        public override void Enter()
        {
            fallTimeoutDelta = controller.FallTimeout;
            SetAnimatorBool("Grounded", false);
        }

        public override void Update()
        {
            HandleAirMovement();
            HandleFallAnimation();
            controller.ApplyGravity();
        }

        public override PlayerStateType? CheckTransitions()
        {
            if (controller.Grounded)
            {
                return PlayerStateType.Ground;
            }
            return null;
        }

        private void HandleAirMovement()
        {
            var input = controller.GetInput();
            // Reduced air control
            float airControlFactor = 0.5f;
            float targetSpeed = (input.sprint ? controller.SprintSpeed : controller.MoveSpeed) * airControlFactor;

            if (input.move == Vector2.zero)
                targetSpeed = 0.0f;

            controller.MoveCharacter(targetSpeed, input.move);
        }

        private void HandleFallAnimation()
        {
            if (fallTimeoutDelta >= 0.0f)
            {
                fallTimeoutDelta -= Time.deltaTime;
            }
            else
            {
                SetAnimatorBool("FreeFall", true);
            }
        }
    }
}

using StarterAssets;
using UnityEngine;

namespace RPGCore
{
    public class JumpState : PlayerState
    {
        private float jumpTimeoutDelta;
        private float airMovingSpeedFactor = 0.8f; 

        public override PlayerStateType StateType => PlayerStateType.Jump;

        public JumpState(ThirdPersonController controller, StateMachine<PlayerStateType> stateMachine)
            : base(controller, stateMachine) { }

        public override void Enter()
        {
            // Apply jump velocity
            controller.ApplyJumpVelocity();
            SetAnimatorBool("Jump", true);
            SetAnimatorBool("Grounded", false);

            controller.GetInput().jump = false;
            jumpTimeoutDelta = controller.JumpTimeout;
        }

        public override void Update()
        {
            HandleAirMovement();
            controller.ApplyGravity();

            jumpTimeoutDelta -= Time.deltaTime;
        }

        public override PlayerStateType? CheckTransitions()
        {
            // Transition to fall state after jump timeout or when falling
            if (jumpTimeoutDelta <= 0.0f || controller.GetVerticalVelocity() < 0.0f)
            {
                return PlayerStateType.Fall;
            }
            return null;
        }

        private void HandleAirMovement()
        {
            var input = controller.GetInput();
            
            float targetSpeed = (input.sprint ? controller.SprintSpeed : controller.MoveSpeed) * airMovingSpeedFactor;

            if (input.move == Vector2.zero)
                targetSpeed = 0.0f;

            controller.MoveCharacter(targetSpeed, input.move);
        }
    }
}

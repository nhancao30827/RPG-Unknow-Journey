using StarterAssets;
using UnityEngine;

namespace RPGCore
{
    public class FallState : PlayerState
    {
        private float airMovingSpeedFactor = 0.8f;

        public override PlayerStateType StateType => PlayerStateType.Fall;

        public FallState(ThirdPersonController controller, StateMachine<PlayerStateType> stateMachine)
            : base(controller, stateMachine) { }

        public override void Enter()
        {
            SetAnimatorBool("Jump", false);
            SetAnimatorBool("FreeFall", true);
            SetAnimatorBool("Grounded", false);
        }

        public override void Update()
        {
            HandleAirMovement();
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

        public override bool CanTransitionTo(PlayerStateType targetState)
        {
            return targetState == PlayerStateType.Ground;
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

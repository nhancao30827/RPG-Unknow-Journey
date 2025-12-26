using StarterAssets;
using UnityEngine;

namespace RPGCore
{
    public class GroundState : PlayerState
    {
        private float speed;
        private float animationBlend;

        public override PlayerStateType StateType => PlayerStateType.Ground;

        public GroundState(ThirdPersonController controller, StateMachine<PlayerStateType> stateMachine)
            : base(controller, stateMachine) { }

        public override void Enter()
        {
            controller.ResetVerticalVelocity();
            SetAnimatorBool("Grounded", true);
            SetAnimatorBool("Jump", false);
            SetAnimatorBool("FreeFall", false);
        }

        public override void Update()
        {
            HandleMovement();
            HandleRotation();
            UpdateAnimations();
        }

        public override PlayerStateType? CheckTransitions()
        {
            var input = controller.GetInput();

            

            // Check for weapon toggle (enter combat)
            if (input.toggleWeapon)
            {
                //if (input.attack) input.attack = false; // Prevent attack input from being processed in combat state

                return PlayerStateType.Combat;
            }

            // Check for roll input
            if (input.roll && CanRoll())
            {
                return PlayerStateType.Roll;
            }

            // Check for jump input
            if (input.jump && controller.CanJump())
            {
                return PlayerStateType.Jump;
            }

            // Check if not grounded
            if (!controller.Grounded)
            {
                return PlayerStateType.Fall;
            }

            return null;
        }

        private void HandleMovement()
        {
            var input = controller.GetInput();
            float targetSpeed = input.sprint ? controller.SprintSpeed : controller.MoveSpeed;
            if (input.move == Vector2.zero)
                targetSpeed = 0.0f;

            float currentHorizontalSpeed = controller.GetHorizontalSpeed();
            float speedOffset = 0.1f;
            float inputMagnitude = input.analogMovement ? input.move.magnitude : 1f;

            if (currentHorizontalSpeed < targetSpeed - speedOffset ||
                currentHorizontalSpeed > targetSpeed + speedOffset)
            {
                speed = Mathf.Lerp(currentHorizontalSpeed, targetSpeed * inputMagnitude,
                    Time.deltaTime * controller.SpeedChangeRate);
                speed = Mathf.Round(speed * 1000f) / 1000f;
            }
            else
            {
                speed = targetSpeed;
            }

            // Move the character
            controller.MoveCharacter(speed, input.move);
        }

        private void HandleRotation()
        {
            var input = controller.GetInput();
            if (input.move != Vector2.zero)
            {
                controller.RotateTowardsMovement(input.move);
            }
        }

        private void UpdateAnimations()
        {
            var input = controller.GetInput();
            animationBlend = Mathf.Lerp(animationBlend, speed, Time.deltaTime * controller.SpeedChangeRate);
            if (animationBlend < 0.01f) animationBlend = 0f;

            float inputMagnitude = input.analogMovement ? input.move.magnitude : 1f;
            UpdateAnimator(animationBlend, inputMagnitude);
        }

        private bool CanRoll()
        {
            if (!controller.Grounded || controller.GetRollCooldownRemaining() > 0.0f)
                return false;

            var input = controller.GetInput();
            bool hasMovementInput = input.move != Vector2.zero;
            if (hasMovementInput && !controller.CanRollWhileMoving)
                return false;
            if (!hasMovementInput && !controller.CanRollWhileStationary)
                return false;

            return true;
        }
    }
}
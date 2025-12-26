using StarterAssets;
using UnityEngine;

namespace RPGCore
{
    public abstract class PlayerState : IState<PlayerStateType> 
    {
        protected ThirdPersonController controller;
        protected StateMachine<PlayerStateType> stateMachine;

        public abstract PlayerStateType StateType { get; }

        public PlayerState(ThirdPersonController controller, StateMachine<PlayerStateType> stateMachine)
        {
            this.controller = controller;
            this.stateMachine = stateMachine;
        }

        public virtual void Enter() { }
        public virtual void Update() { }
        public virtual void FixedUpdate() { }
        public virtual void Exit() { }
        public virtual bool CanTransitionTo(PlayerStateType targetState) => true;
        public virtual PlayerStateType? CheckTransitions() => null;


        protected void UpdateAnimator(float speed, float motionSpeed)
        {
            if (controller.HasAnimator)
            {
                controller.SetAnimatorFloat("Speed", speed);
                controller.SetAnimatorFloat("MotionSpeed", motionSpeed);
            }
        }

        protected void SetAnimatorBool(string parameter, bool value)
        {
            if (controller.HasAnimator)
            {
                controller.SetAnimatorBool(parameter, value);
            }
        }

        protected void SetAnimatorTrigger(string parameter)
        {
            if (controller.HasAnimator)
            {
                controller.SetAnimatorTrigger(parameter);
            }
        }
    }
}

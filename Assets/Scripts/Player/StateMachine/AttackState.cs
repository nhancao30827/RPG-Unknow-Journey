using StarterAssets;
using UnityEngine;

namespace RPGCore
{
    public class AttackState : PlayerState
    {
        private float timePassed;
        private float clipLength;
        private float clipSpeed;
        private bool wantsToCombo;
        private bool canReceiveComboInput;

        public override PlayerStateType StateType => PlayerStateType.Attack;

        public AttackState(ThirdPersonController controller, StateMachine<PlayerStateType> stateMachine)
            : base(controller, stateMachine) { }

        public override void Enter()
        {
            // Reset mọi cờ mỗi khi vào lại Attack

            if (HasEnoughStamina())
            {
                wantsToCombo = false;
                canReceiveComboInput = false;
                timePassed = 0f;
                controller.Animator.applyRootMotion = true;
                controller.SetAnimatorTrigger("Attack");
                controller.SetAnimatorFloat("Speed", 0f);
                Debug.Log(">> Enter AttackState");
            }
            else
            {
                stateMachine.TryChangeState(PlayerStateType.Combat);
            }
        }

        public override void Update()
        {
            timePassed += Time.deltaTime;
            UpdateComboInputWindow();
            CheckAttackPressed();
            HandleAnimationCompletion();
        }

        public override void Exit()
        {
            controller.Animator.applyRootMotion = false;
        }

        private void UpdateComboInputWindow()
        {
            var animatorInfo = controller.Animator.GetCurrentAnimatorStateInfo(1);
            if (animatorInfo.length == 0) return;

            clipLength = controller.Animator.GetCurrentAnimatorClipInfo(1)[0].clip.length;
            clipSpeed = animatorInfo.speed;
            float normalizedDuration = clipLength / Mathf.Max(clipSpeed, 0.01f);

            // Chỉ mở cửa sổ nhận combo khoảng 30% đến 90% thời gian animation
            if (timePassed >= normalizedDuration * 0.3f && timePassed <= normalizedDuration * 0.9f)
            {
                canReceiveComboInput = true;
            }
            else
            {
                canReceiveComboInput = false;
            }
        }

        private void CheckAttackPressed()
        {
            if (canReceiveComboInput && controller.AttackAction.triggered)
            {
                Debug.Log(">> Combo input received");
                wantsToCombo = true;
                canReceiveComboInput = false; // tránh nhận 2 lần
            }
        }

        private void HandleAnimationCompletion()
        {
            var animatorInfo = controller.Animator.GetCurrentAnimatorStateInfo(1);
            if (animatorInfo.length == 0) return;

            clipLength = controller.Animator.GetCurrentAnimatorClipInfo(1)[0].clip.length;
            clipSpeed = animatorInfo.speed;
            float normalizedDuration = clipLength / Mathf.Max(clipSpeed, 0.01f);

            if (timePassed < normalizedDuration) return;

            if (wantsToCombo /*&& HasEnoughStamina()*/)
            {
                // Reset cờ trước khi chuyển state
                wantsToCombo = false;
                canReceiveComboInput = false;

                Debug.Log(">> Combo tiếp tục sang đòn mới");
                stateMachine.TryChangeState(PlayerStateType.Attack); // Combo tiếp
            }
            else
            {
                Debug.Log(">> Kết thúc combo, quay về Combat");
                stateMachine.TryChangeState(PlayerStateType.Combat);
                controller.Animator.SetTrigger("Move");
            }
        }

        public override bool CanTransitionTo(PlayerStateType targetState)
        {
            // Chỉ cho phép chuyển sang Combat hoặc Attack tiếp
            return targetState == PlayerStateType.Combat || targetState == PlayerStateType.Attack;


        }

        private bool HasEnoughStamina()
        {
            if (!controller.stamina.UseStamina(controller.StaminaCostPerAttack))
            {
                Debug.LogWarning("Not enough stamina to attack");
                return false;
            }
            return true;
        }
    }
}

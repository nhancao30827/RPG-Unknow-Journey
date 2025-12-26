using UnityEngine;

namespace RPGCore
{
    public enum NPCAnimation
    {
        Idle,
        Talking1,
        Talking2,
        Greeting
    }

    public class NPCAnimationController : MonoBehaviour
    {
        [Header("Chọn animation sẽ phát")]
        public NPCAnimation selectedAnimation;

        [SerializeField] private Animator animator;

        void Awake()
        {
            animator = GetComponent<Animator>();
            if (animator == null)
            {
                Debug.LogError($"Animator component is missing on {gameObject.name}.", this);
            }
        }

        private void Update()
        {
            PlaySelectedAnimation();
        }

        [ContextMenu("Play Selected Animation")]
        public void PlaySelectedAnimation()
        {
            if (animator == null)
            {
                Debug.LogWarning($"Cannot play animation: Animator is not assigned on {gameObject.name}.");
                return;
            }

            string animationState = selectedAnimation switch
            {
                NPCAnimation.Talking1 => "NPC_Talking_1",
                NPCAnimation.Talking2 => "NPC_Talking_2", // Fixed to use a unique state
                NPCAnimation.Greeting => "NPC_Walking", // Adjusted to match naming convention
                _ => null
            };

            if (!string.IsNullOrEmpty(animationState))
            {
                if (Animator.StringToHash(animationState) != 0) // Check if state exists
                {
                    animator.Play(animationState);
                }
                else
                {
                    Debug.LogWarning($"Animation state '{animationState}' does not exist in the Animator Controller.", this);
                }
            }
            else
            {
                Debug.LogWarning($"No animation state defined for {selectedAnimation}.", this);
            }
        }

        //private void Update()
        //{
        //    PlaySelectedAnimation();
        //}
    }
}
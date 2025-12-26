using UnityEngine;
using StarterAssets; // Assuming StarterAssetsInput is defined in this namespace

namespace RPGCore
{
    public class TestInput : MonoBehaviour
    {
        public StarterAssetsInputs input;
        public Animator animator;

        private void Awake()
        {
            input = GetComponent<StarterAssetsInputs>();
            animator = GetComponent<Animator>();
        }

        private void Update()
        {
            if (input.attack)
            {
                Debug.Log("Attack input received: " + input.attack);
                animator.SetTrigger("Attack");
                input.attack = false; // Reset the attack input after triggering
            }
        }

    }
}

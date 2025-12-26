using UnityEngine;

namespace RPGCore
{
    public class GateKeeperAnimation : MonoBehaviour
    {
       

        public void SetAnimationBool(bool value)
        {
            Animator animator = GetComponent<Animator>();
            animator.SetBool("isTalking", value);
        }

        

        
    }
}

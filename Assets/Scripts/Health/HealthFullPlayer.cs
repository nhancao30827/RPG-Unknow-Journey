using UnityEngine;

namespace RPGCore
{
    public class HealthFullPlayer : MonoBehaviour
    {
        //private void On(Collision collision)
        //{
        //    if (collision.gameObject.CompareTag("Player"))
        //    {
        //        // Assuming the player has a Health component that manages health
        //        Health playerHealth = GetComponent<Health>();
        //        playerHealth?.RecoverFull();
        //        Debug.Log("Player health fully recovered.");
        //    }
        //}

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                // Assuming the player has a Health component that manages health
                Health playerHealth = other.GetComponent<Health>();
                if (playerHealth != null)
                {
                    playerHealth.RecoverFull();
                    Debug.Log("Player health fully recovered.");
                }
            }
        }
    }
    
}

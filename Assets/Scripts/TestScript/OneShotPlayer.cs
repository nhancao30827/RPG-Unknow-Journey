using UnityEngine;

namespace RPGCore
{
    public class OneShotPlayer : MonoBehaviour
    {
        public Transform tpTransform;
        
        private CharacterController characterController;
        private Health health;

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();
            health = GetComponent<Health>();
        }

        private void Update()
        {
            HalfHealth();
            RevivePlayer();
        }

        private void RevivePlayer()
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                if (this.gameObject.activeSelf == false)
                {

                    characterController.enabled = false; // Tắt CharacterController
                    this.transform.position = tpTransform.position; // Di chuyển đến vị trí mới
                    characterController.enabled = true; // Bật lại CharacterController
                }
            }
        }    

        private void HalfHealth()
        {
            if (Input.GetKeyDown(KeyCode.H))
            {
                if (health != null)
                {
                    health.TakeDamage(health.MaxHealth / 2); // Giảm một nửa máu
                }
            }
        }
    }
}

using UnityEngine;
using UnityEngine.UI;

namespace RPGCore
{
    public class PlayerBar : MonoBehaviour
    {
        [Header("Health UI")]
        public Slider healthSlider;
        public Slider easeHealthSlider;

        [Header("Stamina UI")]
        public Slider staminaSlider;
        public Slider easeStaminaSlider;

        [Header("Ease Settings")]
        [Range(0f, 1f)]
        public float slerpSpeed = 0.1f;

        [SerializeField] private Health health;
        [SerializeField] private Stamina stamina;

        private void OnEnable()
        {
            if (health == null) health = GetComponent<Health>();
            if (stamina == null) stamina = GetComponent<Stamina>();

            if (health != null)
            {
                health.OnHealthChanged += UpdateHealthBar;
                SetUpHealthValue();
            }    

            if (stamina != null)
                stamina.OnStaminaChanged += UpdateStaminaBar;
        }

        private void OnDisable()
        {
            if (health != null)
                health.OnHealthChanged -= UpdateHealthBar;

            if (stamina != null)
                stamina.OnStaminaChanged -= UpdateStaminaBar;
        }

        private void Start()
        {
            
            if (healthSlider == null || easeHealthSlider == null ||
                staminaSlider == null || easeStaminaSlider == null)
            {
                Debug.LogError("Sliders are not assigned.");
                enabled = false;
                return;
            }

            SetUpHealthValue();
            SetUpStaminaValue();


        }

        private void Update()
        {
            //if (Input.GetKeyDown(KeyCode.H)) // For testing health loss
            //{
            //    health.TakeDamage(10); // Giảm 10 máu
            //    Debug.Log("Giảm 10 máu thành công.");
            //}

            // Smooth Health Bar
            if (easeHealthSlider.value > healthSlider.value)
                easeHealthSlider.value = Mathf.Lerp(easeHealthSlider.value, healthSlider.value, slerpSpeed);
            else
                easeHealthSlider.value = healthSlider.value;

            //if (Input.GetKeyDown(KeyCode.J)) // For testing stamina loss
            //{
            //    if (stamina.UseStamina(10))
            //    {
            //        Debug.Log("Giảm 10 stamina thành công.");
            //    }
            //    else
            //    {
            //        Debug.Log("Không đủ stamina.");
            //    }
            //}

            // Smooth Stamina Bar
            if (easeStaminaSlider.value > staminaSlider.value)
                easeStaminaSlider.value = Mathf.Lerp(easeStaminaSlider.value, staminaSlider.value, slerpSpeed);
            else
                easeStaminaSlider.value = staminaSlider.value;
        }

        private void SetUpHealthValue()
        {
            healthSlider.maxValue = health.MaxHealth;
            easeHealthSlider.maxValue = health.MaxHealth;

            healthSlider.value = health.CurrentHealth;
            easeHealthSlider.value = health.CurrentHealth;
        }

        private void SetUpStaminaValue()
        {
            staminaSlider.maxValue = stamina.MaxStamina;
            easeStaminaSlider.maxValue = stamina.MaxStamina;

            staminaSlider.value = stamina.CurrentStamina;
            easeStaminaSlider.value = stamina.CurrentStamina;
        }

        private void UpdateHealthBar(int current, int max)
        {
            healthSlider.maxValue = max;
            easeHealthSlider.maxValue = max;

            healthSlider.value = current;
            // Không gán trực tiếp easeHealthSlider.value để giữ hiệu ứng trượt
        }

        private void UpdateStaminaBar(int current, int max)
        {
            staminaSlider.maxValue = max;
            easeStaminaSlider.maxValue = max;

            staminaSlider.value = current;
            // Không gán trực tiếp easeStaminaSlider.value để giữ hiệu ứng trượt
        }
    }
}

using UnityEngine;
using System;

namespace RPGCore
{
    public class Health : MonoBehaviour
    {
        [SerializeField] private PlayerStatsSO playerBaseStats;

        private int maxHealth;
        private int currentHealth;

        public Action<int, int> OnHealthChanged;
        public Action OnDeath;

        public int MaxHealth => maxHealth;
        public int CurrentHealth => currentHealth;

        private void Awake()
        {
            if (playerBaseStats == null)
            {
                Debug.LogError("Player Base Stats not assigned in Health component.");
                return;
            }
            

            maxHealth = playerBaseStats.health;
            Debug.Log(maxHealth);
            currentHealth = maxHealth;

        }

        public void TakeDamage(int damage)
        {
            currentHealth = Mathf.Max(currentHealth - damage, 0);
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
            Debug.Log($"Current Health: {currentHealth} / {maxHealth}");

            if (currentHealth <= 0)
            {
                OnDeath?.Invoke();
            }
        }

        public void Heal(int amount)
        {
            currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }

        public void SetMaxHealth(int value)
        {
            maxHealth = value;
            currentHealth = Mathf.Min(currentHealth, maxHealth);
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }

        public void RecoverFull()
        {
            currentHealth = maxHealth;
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }
    }
}



using UnityEngine;
using System;

namespace RPGCore
{
    public class EnemyHealth : MonoBehaviour
    {
        [SerializeField] private EnemyStatsSO enemyStats;

        private int maxHealth;
        private int currentHealth;

        public Action<int, int> OnHealthChanged;
        public Action OnDeath;

        public int MaxHealth => maxHealth;
        public int CurrentHealth => currentHealth;

        private Animator enemyAnimator;

        private void Awake()
        {
            if (enemyStats == null)
            {
                Debug.LogError("Player Base Stats not assigned in Health component.");
                return;
            }

            enemyAnimator = GetComponent<Animator>();
            maxHealth = enemyStats.health;
            Debug.Log(maxHealth);
            currentHealth = maxHealth;

        }

        public void TakeDamage(int damage)
        {
            currentHealth = Mathf.Max(currentHealth - damage, 0);
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
            Debug.Log($"<color=red>Current Health: {currentHealth} / {maxHealth}</color>");
            enemyAnimator?.SetTrigger("Hit");
            if (currentHealth <= 0)
            {
                Debug.Log($"<color=red>Enemy {gameObject.name} has died.</color>");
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
    }
}



using UnityEngine;
using UnityEngine.Playables;

namespace RPGCore
{
    [RequireComponent(typeof(Health))]
    [RequireComponent(typeof(Stamina))]
    public class PlayerRuntimeStats : MonoBehaviour
    {
        [Header("Base Stats (ScriptableObject)")]
        [SerializeField] private PlayerStatsSO baseStats;

        [Header("Runtime Stats")]
        public int currentExp;
        public int level;
        public int attack;
        public int defense;
        public int expToLevelUp = 100;

        private Health health;
        private Stamina stamina;

        public Health Health => health;
        public Stamina Stamina => stamina;

        private void Awake()
        {
            health = GetComponent<Health>();
            stamina = GetComponent<Stamina>();

            InitStat();
        }

        private void Update()
        {
            if(Input.GetKeyDown(KeyCode.L)) // For testing level up
            {
                GainExperience(100); // Simulate gaining enough exp to level up
            }
        }


        private void InitStat()
        {
            health.SetMaxHealth(baseStats.health);
            stamina.SetMaxStamina(baseStats.stamina);
            attack = baseStats.attackPower;
            defense = baseStats.defense;
            level = baseStats.level;
            currentExp = baseStats.experience;
        }

        private void LevelUp()
        {
            if (level <= 10)
            {
                Debug.Log("Max level reached!");
                return;
            }
            else
            {
                level++;

                // Tăng các chỉ số theo mỗi cấp
                int newMaxHealth = health.MaxHealth + baseStats.healthPerLevel;
                int newMaxStamina = stamina.MaxStamina + baseStats.staminaPerLevel;
                int newAttack = attack + baseStats.attackPerLevel;
                int newDefense = defense + baseStats.defensePerLevel;

                // Cập nhật chỉ số
                health.SetMaxHealth(newMaxHealth);
                stamina.SetMaxStamina(newMaxStamina);
                attack = newAttack;
                defense = newDefense;

                // Hồi đầy máu và stamina nếu muốn
                health.Heal(newMaxHealth);
                stamina.RecoverFull();

                // Reset hoặc giữ lại currentExp tùy logic
                currentExp = 0;

                Debug.Log($"Level Up! New Level: {level}, Health: {newMaxHealth}, Stamina: {newMaxStamina}");
            }    
        
        }

        public void GainExperience(int exp)
        {
            currentExp += exp;

            while (currentExp >= expToLevelUp)
            {
                currentExp -= expToLevelUp;
                LevelUp();
            }
        }

        public void RecoverFull()
        {
            health.Heal(health.MaxHealth);
            stamina.RecoverFull();
        }

    }
}

using UnityEngine;

namespace RPGCore
{
    [CreateAssetMenu(fileName = "PlayerStatsSO", menuName = "Scriptable Objects/PlayerStatsSO")]
    public class PlayerStatsSO : StatsSO
    {
        public int health = 100;
        public int healthPerLevel = 10; // Health increase per level
        public int stamina = 50;
        public int staminaPerLevel = 5; // Stamina increase per level
        public int attackPower = 15;
        public int attackPerLevel = 2; // Attack power increase per level
        public int defense = 5;
        public int defensePerLevel = 1; // Defense increase per level
        public int level = 1;
        public int experience = 0;
    }
}

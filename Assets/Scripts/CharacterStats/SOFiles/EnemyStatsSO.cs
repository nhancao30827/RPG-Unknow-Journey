using UnityEngine;

namespace RPGCore
{
    [CreateAssetMenu(fileName = "EnemyStatsSO", menuName = "Scriptable Objects/EnemyStatsSO")]
    public class EnemyStatsSO : StatsSO
    {
        public int health = 100;
        public int attackDamage = 10;
        public int experienceReward = 50;
        public int goldReward = 20;
    }
}

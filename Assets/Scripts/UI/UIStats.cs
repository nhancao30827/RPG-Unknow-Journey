using TMPro;
using UnityEngine;
using UnityEngine.UIElements; // Ensure you have the correct using directive for TextMeshPro

namespace RPGCore
{
    public class UIStats : MonoBehaviour
    {
        public TextMeshProUGUI statstext;
        public PlayerRuntimeStats playerStats;
        public Slider expSlider;


        private void Update()
        {
            statstext.text = 
                $"Health: {playerStats.Health.CurrentHealth}/{playerStats.Health.MaxHealth}\n" +
                $"Stamina: {playerStats.Stamina.CurrentStamina}/{playerStats.Stamina.MaxStamina}\n" +
                $"Attack: {playerStats.attack}\n" +
                $"Level: {playerStats.level}\n" +
                $"Exp: {playerStats.currentExp}";
        }

    }
}

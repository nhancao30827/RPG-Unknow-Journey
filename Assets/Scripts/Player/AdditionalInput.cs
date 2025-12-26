using UnityEngine;
using UnityEngine.InputSystem;

namespace RPGCore
{
    public class AdditionalInput : MonoBehaviour
    {
        public bool rollButtonPressed;
        public bool attackButtonPressed;

        public void OnRollButtonPressed(InputValue value) => IsRollButtonPresses(value.isPressed);
        public void OnAttackButtonPressed(InputValue value) => IsAttackButtonPressed(value.isPressed);

        public void IsRollButtonPresses(bool isPressed) => rollButtonPressed = isPressed;
        public void IsAttackButtonPressed(bool isPressed) => attackButtonPressed = isPressed;
    }
}

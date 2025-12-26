using UnityEngine;
using UnityEngine.InputSystem;
using System;

namespace RPGCore
{
    public class UIInput : MonoBehaviour
    {
        // Events để giao tiếp với UIManager
        public static Action OnInventoryToggle;
        public static Action OnSettingsToggle;
        public static Action OnQuestLogToggle;
        public static Action OnCharacterSheetToggle;
        public static Action OnCancelPressed;

        // Input System callbacks
        public void OnToggleInventory(InputValue value)
        {
            if (value.isPressed)
            {
                OnInventoryToggle?.Invoke();
                Debug.Log("Inventory toggle triggered");
            }
        }

        public void OnToggleSettings(InputValue value)
        {
            if (value.isPressed)
            {
                OnSettingsToggle?.Invoke();
                Debug.Log("Settings toggle triggered");
            }
        }

        public void OnOpenQuestLog(InputValue value)
        {
            if (value.isPressed)
            {
                OnQuestLogToggle?.Invoke();
                Debug.Log("Quest Log toggle triggered");
            }
        }

        public void OnOpenCharacterSheet(InputValue value)
        {
            if (value.isPressed)
            {
                OnCharacterSheetToggle?.Invoke();
                Debug.Log("Character Sheet toggle triggered");
            }
        }

        public void OnCancel(InputValue value)
        {
            if (value.isPressed)
            {
                Debug.Log("Cancel action triggered");
            }
        }

        // Cleanup khi script bị destroy
        private void OnDestroy()
        {
            OnInventoryToggle = null;
            OnSettingsToggle = null;
            OnQuestLogToggle = null;
            OnCharacterSheetToggle = null;
        }
    }
}
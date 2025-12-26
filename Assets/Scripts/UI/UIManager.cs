using UnityEngine;
using UnityEngine.InputSystem;

namespace RPGCore
{
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }

        [Header("UI Panels")]
        [SerializeField] private GameObject inventoryMenu;
        [SerializeField] private GameObject settingMenu;
        [SerializeField] private GameObject questLogMenu;
        [SerializeField] private GameObject characterSheetMenu;

        [Header("Input System")]
        [SerializeField] private PlayerInput playerInput;

        private GameObject currentMenu;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;

            if (playerInput == null)
                playerInput = FindFirstObjectByType<PlayerInput>();

            if (playerInput == null)
                Debug.LogError("PlayerInput component not found!");

            ExitUIMode(); // Ẩn chuột ngay từ khi game khởi động
        }

        private void OnEnable()
        {
            UIInput.OnInventoryToggle += () => ToggleMenu(inventoryMenu);
            UIInput.OnSettingsToggle += () => ToggleMenu(settingMenu);
            UIInput.OnQuestLogToggle += () => ToggleMenu(questLogMenu);
            UIInput.OnCharacterSheetToggle += () => ToggleMenu(characterSheetMenu);
            UIInput.OnCancelPressed += CloseCurrentMenu;
        }

        private void OnDisable()
        {
            UIInput.OnInventoryToggle -= () => ToggleMenu(inventoryMenu);
            UIInput.OnSettingsToggle -= () => ToggleMenu(settingMenu);
            UIInput.OnQuestLogToggle -= () => ToggleMenu(questLogMenu);
            UIInput.OnCharacterSheetToggle -= () => ToggleMenu(characterSheetMenu);
            UIInput.OnCancelPressed -= CloseCurrentMenu;
        }

        private void ToggleMenu(GameObject menu)
        {
            if (menu == null) return;

            if (currentMenu == menu)
            {
                CloseCurrentMenu();
                return;
            }

            CloseCurrentMenu(); // Close old one
            menu.SetActive(true);
            currentMenu = menu;
            EnterUIMode();
        }

        private void CloseCurrentMenu()
        {
            if (currentMenu == null) return;

            currentMenu.SetActive(false);
            currentMenu = null;
            ExitUIMode();
        }

        private void EnterUIMode()
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;

            if (playerInput != null && playerInput.currentActionMap.name != "UI")
                playerInput.SwitchCurrentActionMap("UI");

            Time.timeScale = 0f;
        }

        private void ExitUIMode()
        {
            if (currentMenu != null) return;

            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;

            if (playerInput != null && playerInput.currentActionMap.name != "Player")
                playerInput.SwitchCurrentActionMap("Player");

            Time.timeScale = 1f;
        }

        public void SaveWarning()
        { 
        
        }

        public void CloseAllMenus() => CloseCurrentMenu();
        public bool IsInUIMode() => currentMenu != null;
    }
}

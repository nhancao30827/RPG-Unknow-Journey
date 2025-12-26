using UnityEngine;
using StarterAssets;
using PixelCrushers.DialogueSystem;
using System.Collections;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem; // nếu bạn dùng PlayerInput
#endif

namespace RPGCore
{
    public class DialogueInputHandler : MonoBehaviour
    {
        [Header("Components")]
        private ThirdPersonController controller;
        private StarterAssetsInputs gameplayInput;

        [Tooltip("KHÔNG tắt UI/EventSystem. Để trống nếu không dùng.")]
        [SerializeField] private Behaviour[] uiBehavioursToKeepEnabled; // ví dụ: DialogueSystemController, StandaloneInputModule/InputSystemUIInputModule, v.v.

        [Header("Cursor Settings")]
        [SerializeField] private bool restorePreviousCursorState = true;

        private CursorLockMode originalCursorLockState;
        private bool originalCursorVisible;
        private bool _inConversation;

#if ENABLE_INPUT_SYSTEM
        [Header("Input System (tuỳ chọn)")]
        [SerializeField] private PlayerInput playerInput;   // gán nếu bạn dùng Input System mới
        [SerializeField] private string gameplayMap = "Player";
        [SerializeField] private string uiMap = "UI";
#endif

        private void Awake()
        {
            controller = GetComponent<ThirdPersonController>();
            gameplayInput = GetComponent<StarterAssetsInputs>();

            // Chỉ ẩn khóa con trỏ khi KHÔNG ở trong hội thoại
            StartCoroutine(EnsureLockedCursorOnStart());
        }

        private IEnumerator EnsureLockedCursorOnStart()
        {
            yield return null; // đợi 1 frame để UI khởi tạo xong
            if (!_inConversation)
            {
                Cursor.visible = false;
                Cursor.lockState = CursorLockMode.Locked;
            }
        }

        private void Start()
        {
            originalCursorLockState = Cursor.lockState;
            originalCursorVisible = Cursor.visible;
        }

        private void OnEnable()
        {
            // Register Lua functions for dialogue events (most reliable method)
            Lua.RegisterFunction("OnConversationStart", this, typeof(DialogueInputHandler).GetMethod("OnConversationStart", new System.Type[0]));
            Lua.RegisterFunction("OnConversationEnd", this, typeof(DialogueInputHandler).GetMethod("OnConversationEnd", new System.Type[0]));
        }

        private void OnDisable()
        {
            // Unregister Lua functions
            Lua.UnregisterFunction("OnConversationStart");
            Lua.UnregisterFunction("OnConversationEnd");
        }

        private void OnConversationStart(Transform actor)
        {
            _inConversation = true;

            if (restorePreviousCursorState)
            {
                originalCursorLockState = Cursor.lockState;
                originalCursorVisible = Cursor.visible;
            }

            // Chỉ tắt input/gameplay; KHÔNG tắt UI
            SetGameplayEnabled(false);

            // Hiện trỏ chuột để chọn đáp án
            ForceCursor(true);

#if ENABLE_INPUT_SYSTEM
            // Chuyển sang UI map để UI nhận input
            if (playerInput != null && !string.IsNullOrEmpty(uiMap))
                playerInput.SwitchCurrentActionMap(uiMap);
#endif

            Debug.Log("Conversation started - gameplay input disabled, cursor shown");
        }

        private void OnConversationEnd(Transform actor)
        {
            _inConversation = false;

#if ENABLE_INPUT_SYSTEM
            // Trả về gameplay map
            if (playerInput != null && !string.IsNullOrEmpty(gameplayMap))
                playerInput.SwitchCurrentActionMap(gameplayMap);
#endif

            // Mở lại input gameplay
            SetGameplayEnabled(true);

            // Khôi phục trạng thái con trỏ
            if (restorePreviousCursorState)
            {
                Cursor.lockState = originalCursorLockState;
                Cursor.visible = originalCursorVisible;
            }
            else
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }

            Debug.Log("Conversation ended - gameplay input enabled, cursor restored");
        }

        private void SetGameplayEnabled(bool enabled)
        {
            if (controller != null) controller.enabled = enabled;
            if (gameplayInput != null) gameplayInput.enabled = enabled;

            // BẢO ĐẢM các UI behaviours LUÔN bật
            if (uiBehavioursToKeepEnabled != null)
            {
                foreach (var b in uiBehavioursToKeepEnabled)
                    if (b != null) b.enabled = true;
            }
        }

        private void ForceCursor(bool show)
        {
            Cursor.lockState = show ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = show;
        }

        // “Nẹp” con trỏ mỗi frame khi đang hội thoại để chống bị script khác ghi đè
        private void LateUpdate()
        {
            if (_inConversation)
            {
                if (Cursor.lockState != CursorLockMode.None || !Cursor.visible)
                    ForceCursor(true);
            }
        }
    }
}

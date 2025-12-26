using UnityEngine;
using System.Collections;
using System;

namespace RPGCore
{
    public class Stamina : MonoBehaviour
    {
        [Header("Stamina Settings")]
        [SerializeField] private int maxStamina = 100;
        [SerializeField] private int regenAmount = 10;
        [SerializeField] private float regenInterval = 1f;
        [SerializeField] private float regenDelay = 2f;

        public int MaxStamina => maxStamina;
        public int CurrentStamina { get; private set; }

        private Coroutine regenCoroutine;
        private bool regenEnabled = true;   // mới: cho phép bật/tắt regen
        private bool regenSuspended = false; // mới: tạm dừng (ví dụ khi Load/Respawn)

        public Action<int, int> OnStaminaChanged;

        private void Start()
        {
            CurrentStamina = maxStamina;
            OnStaminaChanged?.Invoke(CurrentStamina, maxStamina);
        }

        #region Public API hiện có
        public bool UseStamina(int amount)
        {
            if (CurrentStamina >= amount)
            {
                CurrentStamina -= amount;
                OnStaminaChanged?.Invoke(CurrentStamina, maxStamina);
                RestartRegen();
                return true;
            }
            return false;
        }

        public void RestartRegen()
        {
            if (regenCoroutine != null) StopCoroutine(regenCoroutine);
            if (!regenEnabled || regenSuspended) return; // mới: không regen nếu bị tắt/tạm dừng
            regenCoroutine = StartCoroutine(RegenStamina());
        }

        private IEnumerator RegenStamina()
        {
            // chờ delay trước khi bắt đầu hồi
            yield return new WaitForSeconds(regenDelay);

            while (!regenSuspended && regenEnabled && CurrentStamina < maxStamina)
            {
                CurrentStamina += regenAmount;
                if (CurrentStamina > maxStamina) CurrentStamina = maxStamina;
                OnStaminaChanged?.Invoke(CurrentStamina, maxStamina);
                yield return new WaitForSeconds(regenInterval);
            }

            regenCoroutine = null;
        }

        public void SetMaxStamina(int value)
        {
            maxStamina = Mathf.Max(0, value);
            CurrentStamina = Mathf.Min(CurrentStamina, maxStamina);
            OnStaminaChanged?.Invoke(CurrentStamina, maxStamina);
        }

        public void RecoverFull()
        {
            CurrentStamina = maxStamina;
            OnStaminaChanged?.Invoke(CurrentStamina, maxStamina);
        }
        #endregion

        #region **BỔ SUNG**: hỗ trợ Save/Load & gameplay mượt
        /// <summary>
        /// Đặt trực tiếp CurrentStamina. Dùng khi Load/Respawn.
        /// </summary>
        public void SetCurrentStamina(int value, bool invokeEvent = true)
        {
            int clamped = Mathf.Clamp(value, 0, maxStamina);
            if (clamped == CurrentStamina) return;
            CurrentStamina = clamped;
            if (invokeEvent) OnStaminaChanged?.Invoke(CurrentStamina, maxStamina);
        }

        /// <summary>
        /// Đổi Max nhưng giữ tỷ lệ % hiện có (hữu ích khi LevelUp).
        /// </summary>
        public void SetMaxStaminaKeepRatio(int newMax, bool invokeEvent = true)
        {
            float ratio = maxStamina > 0 ? (float)CurrentStamina / maxStamina : 1f;
            maxStamina = Mathf.Max(0, newMax);
            CurrentStamina = Mathf.RoundToInt(maxStamina * Mathf.Clamp01(ratio));
            if (invokeEvent) OnStaminaChanged?.Invoke(CurrentStamina, maxStamina);
        }

        /// <summary>
        /// Bật/tắt cơ chế regen (ví dụ khi ở trạng thái combat đặc biệt).
        /// </summary>
        public void SetRegenEnabled(bool enabled)
        {
            regenEnabled = enabled;
            if (!regenEnabled && regenCoroutine != null)
            {
                StopCoroutine(regenCoroutine);
                regenCoroutine = null;
            }
            else if (regenEnabled && regenCoroutine == null && CurrentStamina < maxStamina && !regenSuspended)
            {
                regenCoroutine = StartCoroutine(RegenStamina());
            }
        }

        /// <summary>
        /// Tạm dừng regen (dùng trong ApplyData/Respawn để tránh ghi đè).
        /// Nhớ gọi ResumeRegen() sau khi set xong dữ liệu.
        /// </summary>
        public void SuspendRegen()
        {
            regenSuspended = true;
            if (regenCoroutine != null)
            {
                StopCoroutine(regenCoroutine);
                regenCoroutine = null;
            }
        }

        public void ResumeRegen()
        {
            regenSuspended = false;
            if (regenEnabled && regenCoroutine == null && CurrentStamina < maxStamina)
            {
                regenCoroutine = StartCoroutine(RegenStamina());
            }
        }
        #endregion
    }
}

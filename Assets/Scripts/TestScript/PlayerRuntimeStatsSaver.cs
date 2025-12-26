using UnityEngine;
using PixelCrushers;
using RPGCore;

[System.Serializable]
public class PlayerRuntimeStatsSaveData
{
    public int level;
    public int currentExp;
    public int attack;
    public int defense;
    public int expToLevelUp;

    public int maxHealth;
    public int currentHealth;

    public int maxStamina;
    public int currentStamina;
}

[AddComponentMenu("Pixel Crushers/Save System/Custom/Player Runtime Stats Saver")]
[DisallowMultipleComponent]
public class PlayerRuntimeStatsSaver : Saver
{
    [Header("Refs")]
    public PlayerRuntimeStats runtimeStats; // kéo component này vào, hoặc để Reset tự tìm

    public override void Reset()
    {
        base.Reset();
        runtimeStats = GetComponent<PlayerRuntimeStats>();
    }

    public override string RecordData()
    {
        if (runtimeStats == null) return string.Empty;

        var h = runtimeStats.Health;
        var s = runtimeStats.Stamina;

        var data = new PlayerRuntimeStatsSaveData
        {
            level = runtimeStats.level,
            currentExp = Mathf.Max(0, runtimeStats.currentExp),
            attack = runtimeStats.attack,
            defense = runtimeStats.defense,
            expToLevelUp = Mathf.Max(1, runtimeStats.expToLevelUp),

            maxHealth = h != null ? h.MaxHealth : 0,
            currentHealth = h != null ? h.CurrentHealth : 0,

            maxStamina = s != null ? s.MaxStamina : 0,
            currentStamina = s != null ? s.CurrentStamina : 0
        };

        return SaveSystem.Serialize(data);
    }

    public override void ApplyData(string s)
    {
        if (string.IsNullOrEmpty(s) || runtimeStats == null) return;

        var d = SaveSystem.Deserialize<PlayerRuntimeStatsSaveData>(s);
        if (d == null) return;

        var h = runtimeStats.Health;
        var st = runtimeStats.Stamina;

        // --- 1) Khôi phục stats cấp cao ---
        runtimeStats.level = d.level;
        runtimeStats.currentExp = Mathf.Max(0, d.currentExp);
        runtimeStats.attack = d.attack;
        runtimeStats.defense = d.defense;
        runtimeStats.expToLevelUp = Mathf.Max(1, d.expToLevelUp);

        // --- 2) Health: đặt Max trước, rồi Current qua Heal/TakeDamage ---
        if (h != null)
        {
            if (d.maxHealth > 0) h.SetMaxHealth(d.maxHealth);

            int targetHP = Mathf.Clamp(d.currentHealth, 0, h.MaxHealth);
            int deltaHP = targetHP - h.CurrentHealth;

            if (deltaHP > 0) h.Heal(deltaHP);
            else if (deltaHP < 0) h.TakeDamage(-deltaHP);
        }

        // --- 3) Stamina: dùng SuspendRegen/ResumeRegen + SetCurrentStamina ---
        if (st != null)
        {
            // Tạm dừng regen để tránh coroutine ghi đè trong lúc khôi phục
            st.SuspendRegen();

            if (d.maxStamina > 0) st.SetMaxStamina(d.maxStamina);

            // Ưu tiên setter trực tiếp (bạn đã thêm):
            st.SetCurrentStamina(Mathf.Clamp(d.currentStamina, 0, st.MaxStamina));

            // Tiếp tục regen nếu cần
            st.ResumeRegen();
        }
    }
}

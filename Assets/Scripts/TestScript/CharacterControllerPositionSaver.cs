using UnityEngine;
using PixelCrushers;

[System.Serializable]
public class CCPosData { public Vector3 p; public Quaternion r; }

public class CharacterControllerPositionSaver : Saver
{
    public Transform target;               // Player root
    public CharacterController cc;         // gán CC của player

    public override string RecordData()
    {
        var d = new CCPosData { p = target.position, r = target.rotation };
        return SaveSystem.Serialize(d);
    }

    public override void ApplyData(string s)
    {
        if (string.IsNullOrEmpty(s)) return;
        var d = SaveSystem.Deserialize<CCPosData>(s);
        if (d == null) return;

        bool wasEnabled = cc.enabled;
        cc.enabled = false;                          // ngắt controller
        target.SetPositionAndRotation(d.p, d.r);     // đặt vị trí/hướng
        cc.enabled = wasEnabled;                     // bật lại
    }
}

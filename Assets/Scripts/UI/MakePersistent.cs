using UnityEngine;

namespace RPGCore
{
    using UnityEngine;
    public class MakePersistent : MonoBehaviour
    {
        void Awake() => DontDestroyOnLoad(gameObject);
    }

}

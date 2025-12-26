using UnityEngine;
using UnityEngine.SceneManagement;

public class DialogueSceneLoader : MonoBehaviour
{
    [Tooltip("Tên scene cần load (phải có trong Build Settings)")]
    public string sceneName;

    // Gọi hàm này từ UnityEvent khi response được chọn
    public void LoadConfiguredScene()
    {
        if (!string.IsNullOrEmpty(sceneName))
        {
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            Debug.LogWarning("DialogueSceneLoader: sceneName trống.");
        }
    }

    // Hoặc nếu bạn muốn truyền tên scene từ sự kiện:
    public void LoadSceneByName(string nameToLoad)
    {
        if (!string.IsNullOrEmpty(nameToLoad))
            SceneManager.LoadScene(nameToLoad);
    }
}

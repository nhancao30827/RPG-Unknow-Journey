using UnityEngine;
using UnityEngine.SceneManagement; // Ensure you have this using directive for scene management

namespace RPGCore
{
    public class Loading : MonoBehaviour
    {
        public string sceneName = "MainMenuScene"; // Default scene name
        public void LoadScene()
        {
                       // Load the scene here, e.g., using UnityEngine.SceneManagement.SceneManager
            SceneManager.LoadScene(sceneName);
            Debug.Log("Loading scene...");
        }    
    }
}

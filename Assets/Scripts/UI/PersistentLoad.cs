using UnityEngine;
using UnityEngine.SceneManagement;

namespace RPGCore
{
    public class PersistentLoad : MonoBehaviour
    {
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            SceneManager.LoadScene("MainMenuScene");   
        }

        
    }
}

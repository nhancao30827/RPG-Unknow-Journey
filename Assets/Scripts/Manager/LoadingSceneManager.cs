using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace RPGCore
{
    public class LoadingSceneManager : MonoBehaviour
    {
        [SerializeField] private GameObject mainMenuUI;
        [SerializeField] private GameObject loadingScreen;
        [SerializeField] private Slider slider;
        [SerializeField] private string sceneToLoad;

        public void StartGameBtn()
        {
            mainMenuUI.SetActive(false);
            loadingScreen.SetActive(true);
            StartCoroutine(WaitThenLoadScene());
        }

        public void QuitGameBtn()
        {
            Application.Quit();
        }

        private IEnumerator WaitThenLoadScene()
        {
            // ✅ Đợi 1 frame để UI loading hiện lên
            yield return null;
            yield return StartCoroutine(LoadingScreenAsync());
        }

        private IEnumerator LoadingScreenAsync()
        {
            AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneToLoad);
            asyncLoad.allowSceneActivation = false;

            while (!asyncLoad.isDone)
            {
                // ✅ Hiển thị tiến trình mượt hơn từ 0 → 1
                float progress = Mathf.Clamp01(asyncLoad.progress / 0.9f);
                slider.value = progress;

                if (asyncLoad.progress >= 0.9f)
                {
                    // ✅ Đợi thêm để thấy thanh đầy (hoặc thêm nút Continue nếu muốn)
                    slider.value = 1f;
                    yield return new WaitForSeconds(0.5f); // Tuỳ chọn, tạo cảm giác mượt
                    asyncLoad.allowSceneActivation = true;
                }

                yield return null;
            }
        }
    }
}

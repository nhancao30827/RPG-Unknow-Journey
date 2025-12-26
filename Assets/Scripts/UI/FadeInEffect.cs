using UnityEngine;
using UnityEngine.UI;
using System.Collections;

namespace RPGCore
{
    public class FadeInEffect : MonoBehaviour
    {
        [SerializeField] private Image fadeImage;
        [SerializeField] private float fadeDuration = 1f;

        private void Awake()
        {
            if (fadeImage == null)
                Debug.LogError("[FadeInEffect] Missing fadeImage reference.");
        }

        private void Start()
        {
            // Ví dụ: Fade in khi bắt đầu game
            StartCoroutine(FadeIn(true)); // true = tắt image khi kết thúc
        }

        public IEnumerator FadeIn(bool deactivateAtEnd = true)
        {
            if (fadeImage == null) yield break;

            // Đảm bảo Image đang bật để nhìn thấy hiệu ứng
            if (!fadeImage.gameObject.activeSelf)
                fadeImage.gameObject.SetActive(true);

            Color color = fadeImage.color;
            color.a = 1f;                  // bắt đầu từ đen
            fadeImage.color = color;

            float t = 0f;
            while (t < fadeDuration)
            {
                t += Time.deltaTime;
                color.a = Mathf.Lerp(1f, 0f, t / fadeDuration); // về trong suốt
                fadeImage.color = color;
                yield return null;
            }

            // Chốt alpha và tuỳ chọn tắt Image
            color.a = 0f;
            fadeImage.color = color;

            if (deactivateAtEnd)
                fadeImage.gameObject.SetActive(false);
        }

        public IEnumerator FadeOut(bool deactivateAtEnd = false)
        {
            if (fadeImage == null) yield break;

            if (!fadeImage.gameObject.activeSelf)
                fadeImage.gameObject.SetActive(true);

            Color color = fadeImage.color;
            color.a = 0f;                  // bắt đầu trong suốt
            fadeImage.color = color;

            float t = 0f;
            while (t < fadeDuration)
            {
                t += Time.deltaTime;
                color.a = Mathf.Lerp(0f, 1f, t / fadeDuration); // về đen
                fadeImage.color = color;
                yield return null;
            }

            color.a = 1f;
            fadeImage.color = color;

            if (deactivateAtEnd)
                fadeImage.gameObject.SetActive(false);
        }
    }
}

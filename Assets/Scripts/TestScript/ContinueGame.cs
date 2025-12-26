using UnityEngine;
using UnityEngine.UI;
using PixelCrushers;

public class MainMenuContinue : MonoBehaviour
{
    public Button continueButton;

    void Start()
    {
        if (continueButton != null)
            continueButton.interactable = SaveSystem.HasSavedGameInSlot(1);
        // Nếu bạn muốn tự ẩn nút:
        // continueButton.gameObject.SetActive(SaveSystem.HasSavedGameInSlot(1));
    }

    public void OnContinue()
    {
        // Đi thẳng vào save gần nhất của slot 1 (sẽ load scene đã lưu, ở đây là Game)
        SaveSystem.LoadFromSlot(1);
    }
}

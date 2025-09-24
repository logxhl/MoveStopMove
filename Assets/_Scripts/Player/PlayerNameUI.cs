using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerNameUI : MonoBehaviour {
    [Header("References")]
    public Button nameButton;                 // Button chứa chữ "You"
    public TMP_InputField nameInputField;     // Input field để nhập tên
    public TextMeshProUGUI nameText;          // Text hiện tên dưới player

    private void Start() {
        // Khi bấm nút "You" -> bật input
        nameButton.onClick.AddListener(OpenInputField);

        // Khi người dùng xong -> đổi tên
        nameInputField.onEndEdit.AddListener(SetPlayerName);

        // Ẩn input lúc đầu
        nameInputField.gameObject.SetActive(false);

        // Load tên từ data khi start
        LoadPlayerName();
    }

    private void LoadPlayerName() {
        // Đợi DataManager load xong
        if (DataManager.Ins != null && DataManager.Ins.isLoaded) {
            string savedName = DataManager.Ins.GetPlayerName();
            nameText.text = savedName;
        }
        else {
            // Nếu chưa load xong, thử lại sau
            Invoke(nameof(LoadPlayerName), 0.1f);
        }
    }

    private void OpenInputField() {
        nameInputField.gameObject.SetActive(true);
        nameInputField.text = nameText.text;   // gán sẵn tên cũ
        nameInputField.Select();
        nameInputField.ActivateInputField();
    }

    private void SetPlayerName(string newName) {
        if (!string.IsNullOrWhiteSpace(newName)) {
            nameText.text = newName;

            // Lưu tên vào DataManager
            if (DataManager.Ins != null) {
                DataManager.Ins.SetPlayerName(newName);
            }
        }
        nameInputField.gameObject.SetActive(false); // ẩn input sau khi nhập
    }

    // Method public để các script khác có thể cập nhật tên
    public void UpdateNameDisplay() {
        if (DataManager.Ins != null && DataManager.Ins.isLoaded) {
            nameText.text = DataManager.Ins.GetPlayerName();
        }
    }
}
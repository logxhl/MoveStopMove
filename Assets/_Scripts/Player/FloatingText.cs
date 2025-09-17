using UnityEngine;
using TMPro;

public class FloatingText : MonoBehaviour {
    public float floatSpeed = 2f;     // Tốc độ bay lên
    public float duration = 0.5f;       // Thời gian tồn tại
    public TextMeshProUGUI textMesh;
    private float timer;

    private void OnEnable() {
        timer = 0f;
    }

    private void Update() {
        // Bay lên
        transform.position += Vector3.up * floatSpeed * Time.deltaTime;

        // Đếm thời gian rồi destroy
        timer += Time.deltaTime;
        if (timer >= duration) {
            Destroy(gameObject);
        }
    }

    public void SetText(string value, Color color) {
        if (textMesh != null) {
            textMesh.text = value;
            textMesh.color = color;
        }
    }
}

using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class CircleAroundPlayer : MonoBehaviour {
    public float radius = 4f;
    public int segments = 60;
    public float lineWidth = 0.05f;

    private LineRenderer line;
    private bool isInitialized = false;

    void Awake() {
        InitializeLineRenderer();
    }

    void Start() {
        if (!isInitialized) {
            InitializeLineRenderer();
        }
        DrawCircle();
    }

    private void InitializeLineRenderer() {
        if (line == null) {
            line = GetComponent<LineRenderer>();
        }

        if (line != null && !isInitialized) {
            line.useWorldSpace = false;
            line.loop = true;
            line.startWidth = lineWidth;
            line.endWidth = lineWidth;
            line.positionCount = segments;
            isInitialized = true;
        }
    }

    public void DrawCircle() {
        // Đảm bảo LineRenderer được khởi tạo trước khi vẽ
        if (!isInitialized) {
            InitializeLineRenderer();
        }

        // Kiểm tra lần cuối trước khi vẽ
        if (line == null) {
            Debug.LogError("LineRenderer is null in CircleAroundPlayer on " + gameObject.name);
            return;
        }

        float angle = 0f;
        for (int i = 0; i < segments; i++) {
            float x = Mathf.Cos(angle) * radius;
            float z = Mathf.Sin(angle) * radius;
            line.SetPosition(i, new Vector3(x, 0.01f, z));
            angle += 2 * Mathf.PI / segments;
        }
    }

    // Method để set radius và vẽ lại
    public void SetRadius(float newRadius) {
        radius = newRadius;
        DrawCircle();
    }

    // Method để ẩn/hiện circle
    public void SetCircleVisible(bool visible) {
        if (line != null) {
            line.enabled = visible;
        }
    }
}
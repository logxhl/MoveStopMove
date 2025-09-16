using UnityEngine;

public class ArrowFloat : MonoBehaviour {
    [Header("Float Settings")]
    public float amplitude = 10f;   // Biên độ (mũi tên đi lên xuống bao nhiêu pixel/đơn vị)
    public float speed = 2f;        // Tốc độ lên xuống

    private Vector3 startPos;

    private void Start() {
        startPos = transform.localPosition; // Lưu vị trí ban đầu (local để UI Image trong Canvas không bị lệch)
    }

    private void Update() {
        float offsetZ = Mathf.Sin(Time.time * speed) * amplitude;
        transform.localPosition = startPos + new Vector3(0, 0, offsetZ);
    }
}

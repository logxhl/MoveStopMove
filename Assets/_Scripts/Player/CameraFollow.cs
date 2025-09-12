using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour {
    public static CameraFollow instance;

    // ============ FOLLOW SETTINGS ============
    [Header("------------Follow Settings------------")]
    public Transform target;                           // Đối tượng cần follow (thường là Player)
    public Vector3 offset = new Vector3(0, 10, -10);   // Vị trí lệch so với target
    public float smoothTime = 0.2f;                    // Thời gian làm mượt khi di chuyển camera

    // ============ OBSTACLE FADE SETTINGS ============
    [Header("------------Obstacle Fade Settings------------")]
    public LayerMask obstacleMask;                     // Layer cản trở camera nhìn thấy target
    public float sphereRadius = 0.3f;                  // Bán kính spherecast check va chạm
    public float checkInterval = 0.1f;                 // Thời gian giữa 2 lần check obstacle
    [Range(0f, 1f)] public float fadeAlpha = 0.3f;     // Alpha target khi bị che khuất
    public float fadeSpeed = 5f;                       // Tốc độ chuyển alpha (làm mượt fade in/out)

    // ============ PRIVATE VARIABLES ============
    private float _nextCheckTime;                      // Thời gian cho lần check tiếp theo
    private readonly Dictionary<Renderer, float> _currentAlpha = new(); // Alpha hiện tại của Renderer
    private readonly Dictionary<Renderer, float> _targetAlpha = new();  // Alpha target Renderer cần đạt
    private readonly List<Renderer> _hitsThisFrame = new();             // Renderer bị che ở frame hiện tại

    private MaterialPropertyBlock _mpb;                // Property block để set màu mà không clone material
    private static readonly int BaseColor = Shader.PropertyToID("_BaseColor"); // ID của thuộc tính màu

    private Vector3 _velocity;                         // Biến lưu vận tốc dùng cho SmoothDamp
    private Vector3 defaultOffset;                     // Offset mặc định
    private float defaultScale = 1f;                   // Scale mặc định của target

    private void Awake() {
        instance = this;
        _mpb = new MaterialPropertyBlock();

        // Nếu chưa set layer, mặc định tìm layer "Obstruction"
        if (obstacleMask.value == 0)
            obstacleMask = LayerMask.GetMask("Obstruction");
    }

    private void Start() {
        defaultOffset = offset;
        if (target != null)
            defaultScale = target.localScale.x;
    }

    private void LateUpdate() {
        if (target == null) return;

        // ===== Dynamic offset theo scale của target =====
        float scaleFactor = target.localScale.x / defaultScale;
        Vector3 dynamicOffset = offset * scaleFactor;

        // ===== Smooth follow =====
        Vector3 desiredPosition = target.position + dynamicOffset;
        transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref _velocity, smoothTime);

        // ===== Giữ rotation cố định =====
        transform.rotation = Quaternion.Euler(45f, 0f, 0f);
        // Góc X = 45 => camera nghiêng, Y = 0 => nhìn thẳng trục Z

        // ===== Obstacle fade =====
        if (Time.time >= _nextCheckTime) {
            DoOcclusionCheck();
            _nextCheckTime = Time.time + checkInterval;
        }
        UpdateAlphas();
    }

    // Kiểm tra object nào che khuất camera và áp dụng alpha fade
    private void DoOcclusionCheck() {
        _hitsThisFrame.Clear();

        Vector3 camPos = transform.position;
        Vector3 dir = target.position - camPos;
        float dist = dir.magnitude;
        if (dist < 0.01f) return;
        dir /= dist;

        // SphereCast để tìm obstacle
        var hits = Physics.SphereCastAll(camPos, sphereRadius, dir, dist, obstacleMask, QueryTriggerInteraction.Ignore);

        foreach (var h in hits) {
            foreach (var r in h.collider.GetComponentsInChildren<Renderer>()) {
                _hitsThisFrame.Add(r);
                _targetAlpha[r] = fadeAlpha;
                if (!_currentAlpha.ContainsKey(r)) _currentAlpha[r] = 1f;
            }
        }

        // Các Renderer không bị che khuất => trả alpha về 1
        foreach (var r in _currentAlpha.Keys) {
            if (!_hitsThisFrame.Contains(r))
                _targetAlpha[r] = 1f;
        }
    }

    // Cập nhật alpha của tất cả Renderer theo target alpha
    private void UpdateAlphas() {
        var keys = new List<Renderer>(_targetAlpha.Keys);
        foreach (var r in keys) {
            float cur = _currentAlpha.TryGetValue(r, out var a) ? a : 1f;
            float next = Mathf.MoveTowards(cur, _targetAlpha[r], fadeSpeed * Time.deltaTime);
            _currentAlpha[r] = next;

            ApplyAlpha(r, next);

            // Nếu alpha đã về 1 và object không còn bị che => xóa khỏi danh sách
            if (Mathf.Approximately(next, 1f) && !_hitsThisFrame.Contains(r)) {
                _targetAlpha.Remove(r);
            }
        }
    }

    // Áp dụng alpha vào material renderer
    private void ApplyAlpha(Renderer r, float a) {
        if (r == null) return;
        r.GetPropertyBlock(_mpb);

        // Lấy màu gốc từ material, nếu không có thì mặc định là trắng
        Color baseCol = r.sharedMaterial.HasProperty(BaseColor)
            ? r.sharedMaterial.GetColor(BaseColor)
            : Color.white;

        baseCol.a = a;
        _mpb.SetColor(BaseColor, baseCol);
        r.SetPropertyBlock(_mpb);
    }

    // ======= CAMERA OFFSET CONTROL =======
    public void ShiftUp(float height) {
        // Tăng offset lên theo trục Y, lùi camera theo trục Z để giữ góc nhìn
        offset += new Vector3(0, height, -height);
    }

    public void ResetOffset() {
        // Reset offset về mặc định
        offset = defaultOffset;
    }

    public void WinCam() {
        // Camera đặc biệt khi thắng
        offset = new Vector3(0, 6, -5);
    }
}

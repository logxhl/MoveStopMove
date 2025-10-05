// using System.Collections.Generic;
// using UnityEngine;

// public class CameraFollow : MonoBehaviour {
//     public static CameraFollow instance; // Singleton instance để truy cập camera từ script khác

//     // ============ FOLLOW SETTINGS ============
//     [Header("------------Follow Settings------------")]
//     public Transform target; // Transform của player để camera follow
//     public Vector3 offset = new Vector3(0, 10, -10); // Vị trí lệch mặc định của camera so với target
//     private Vector3 targetOffset; // Vị trí lệch mục tiêu để smooth khi chuyển offset
//     public float offsetSmoothSpeed = 5f; // Tốc độ chuyển đổi offset mượt mà

//     // ============ OBSTACLE FADE SETTINGS ============
//     [Header("------------Obstacle Fade Settings------------")]
//     public LayerMask obstacleMask; // Layer chứa các vật cản cần làm mờ
//     public float sphereRadius = 3f; // Bán kính SphereCast để kiểm tra vật cản
//     public float checkInterval = 0.1f; // Thời gian giữa mỗi lần check vật cản
//     [Range(0f, 1f)] public float fadeAlpha = 0.3f; // Alpha khi làm mờ vật cản
//     public float fadeSpeed = 5f; // Tốc độ chuyển alpha khi làm mờ

//     // ============ PRIVATE VARIABLES ============
//     private float _nextCheckTime; // Thời gian lần tiếp theo kiểm tra vật cản
//     private readonly Dictionary<Renderer, float> _currentAlpha = new(); // Alpha hiện tại của mỗi renderer
//     private readonly Dictionary<Renderer, float> _targetAlpha = new(); // Alpha mục tiêu cho mỗi renderer
//     private readonly List<Renderer> _hitsThisFrame = new(); // Danh sách renderer bị chắn trong frame hiện tại

//     private MaterialPropertyBlock _mpb; // MaterialPropertyBlock để thay đổi alpha mà không tạo instance mới
//     private static readonly int BaseColor = Shader.PropertyToID("_BaseColor"); // ID của thuộc tính màu trong shader

//     private Vector3 defaultOffset; // Offset mặc định ban đầu
//     private float defaultScale = 1f; // Scale mặc định của target để tính offset động

//     private bool isWin = false; // Cờ đánh dấu khi game đã win

//     private void Awake() {
//         instance = this; // Gán singleton
//         _mpb = new MaterialPropertyBlock();

//         if (obstacleMask.value == 0)
//             obstacleMask = LayerMask.GetMask("Obstruction"); // Gán layer mặc định nếu chưa có
//     }

//     private void Start() {
//         defaultOffset = offset; // Lưu offset mặc định
//         targetOffset = offset; // Gán targetOffset ban đầu
//         if (target != null)
//             defaultScale = target.localScale.x; // Lưu scale mặc định của target
//     }
//     private void LateUpdate() {
//         if (target == null) return;

//         // Smooth offset theo thời gian
//         offset = Vector3.Lerp(offset, targetOffset, offsetSmoothSpeed * Time.deltaTime);

//         // Cập nhật vị trí camera theo scale của target
//         float scaleFactor = target.localScale.x / defaultScale;
//         Vector3 dynamicOffset = offset * scaleFactor;
//         transform.position = target.position + dynamicOffset;

//         // Giữ góc nhìn cố định
//         transform.rotation = Quaternion.Euler(45f, 0f, 0f);

//         // Kiểm tra vật cản và làm mờ
//         if (Time.time >= _nextCheckTime) {
//             DoOcclusionCheck();
//             _nextCheckTime = Time.time + checkInterval;
//         }
//         UpdateAlphas();
//     }

//     // ======= DoOcclusionCheck =======
//     // Kiểm tra vật cản giữa camera và player và đánh dấu để làm mờ
//     private void DoOcclusionCheck() {
//         _hitsThisFrame.Clear();

//         Vector3 camPos = transform.position;
//         Vector3 dir = target.position - camPos;
//         float dist = dir.magnitude;
//         if (dist < 0.01f) return;
//         dir /= dist;

//         var hits = Physics.SphereCastAll(camPos, sphereRadius, dir, dist, obstacleMask, QueryTriggerInteraction.Ignore);

//         foreach (var h in hits) {
//             foreach (var r in h.collider.GetComponentsInChildren<Renderer>()) {
//                 _hitsThisFrame.Add(r);
//                 _targetAlpha[r] = fadeAlpha;
//                 if (!_currentAlpha.ContainsKey(r)) _currentAlpha[r] = 1f;
//             }
//         }

//         foreach (var r in _currentAlpha.Keys) {
//             if (!_hitsThisFrame.Contains(r))
//                 _targetAlpha[r] = 1f;
//         }
//     }

//     // ======= UpdateAlphas =======
//     // Cập nhật alpha của tất cả renderer để làm mờ hoặc phục hồi dần
//     private void UpdateAlphas() {
//         var keys = new List<Renderer>(_targetAlpha.Keys);
//         foreach (var r in keys) {
//             float cur = _currentAlpha.TryGetValue(r, out var a) ? a : 1f;
//             float next = Mathf.MoveTowards(cur, _targetAlpha[r], fadeSpeed * Time.deltaTime);
//             _currentAlpha[r] = next;

//             ApplyAlpha(r, next);

//             if (Mathf.Approximately(next, 1f) && !_hitsThisFrame.Contains(r)) {
//                 _targetAlpha.Remove(r);
//             }
//         }
//     }

//     // ======= ApplyAlpha =======
//     // Áp dụng alpha mới cho renderer bằng MaterialPropertyBlock
//     private void ApplyAlpha(Renderer r, float a) {
//         if (r == null) return;
//         r.GetPropertyBlock(_mpb);

//         Color baseCol = r.sharedMaterial.HasProperty(BaseColor)
//             ? r.sharedMaterial.GetColor(BaseColor)
//             : Color.white;

//         baseCol.a = a;
//         _mpb.SetColor(BaseColor, baseCol);
//         r.SetPropertyBlock(_mpb);
//     }

//     // ======= ShiftUp =======
//     // Tăng offset camera khi player to ra (nhảy cao, thay đổi trạng thái, v.v.)
//     public void ShiftUp(float height) {
//         if (isWin) return;
//         targetOffset += new Vector3(0, height, -height);
//     }

//     // ======= ResetOffset =======
//     // Đặt lại offset camera về mặc định
//     public void ResetOffset() {
//         if (isWin) return;
//         targetOffset = defaultOffset;
//     }

//     // ======= WinCam =======
//     // Chuyển camera sang vị trí win (góc quay cinematic)
//     public void WinCam() {
//         isWin = true;
//         targetOffset = new Vector3(0, 6, -5);
//     }
// }
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class CameraFollow : MonoBehaviour {
    public static CameraFollow instance;

    // ============ FOLLOW SETTINGS ============
    [Header("------------Follow Settings------------")]
    public Transform target;
    public Vector3 offset = new Vector3(0, 10, -10);
    private Vector3 targetOffset;
    public float offsetSmoothSpeed = 5f;

    // ============ OBSTACLE FADE SETTINGS ============
    [Header("------------Obstacle Fade Settings------------")]
    public LayerMask obstacleMask;
    public float sphereRadius = 3f;
    public float checkInterval = 0.1f;
    [Range(0f, 1f)] public float fadeAlpha = 0.3f;
    public float fadeSpeed = 5f;

    // ============ PRIVATE VARIABLES ============
    private float _nextCheckTime;
    private readonly Dictionary<Renderer, float> _currentAlpha = new();
    private readonly Dictionary<Renderer, float> _targetAlpha = new();
    private readonly List<Renderer> _hitsThisFrame = new();

    private MaterialPropertyBlock _mpb;
    private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
    private static readonly int ColorPropFallback = Shader.PropertyToID("_Color");

    private Vector3 defaultOffset;
    private float defaultScale = 1f;
    private bool isWin = false;

    // ============ MATERIAL MANAGEMENT (NEW) ============
    private readonly Dictionary<Renderer, Material[]> _dicOriginal = new();
    private readonly Dictionary<Renderer, Material[]> _dicFaded = new();

    private void Awake() {
        instance = this;
        _mpb = new MaterialPropertyBlock();

        if (obstacleMask.value == 0)
            obstacleMask = LayerMask.GetMask("Obstruction");
    }

    private void Start() {
        defaultOffset = offset;
        targetOffset = offset;
        if (target != null)
            defaultScale = target.localScale.x;
    }

    private void LateUpdate() {
        if (target == null) return;

        // Smooth offset theo thời gian
        offset = Vector3.Lerp(offset, targetOffset, offsetSmoothSpeed * Time.deltaTime);

        // Cập nhật vị trí camera theo scale của target
        float scaleFactor = target.localScale.x / defaultScale;
        Vector3 dynamicOffset = offset * scaleFactor;
        transform.position = target.position + dynamicOffset;

        // Giữ góc nhìn cố định
        transform.rotation = Quaternion.Euler(45f, 0f, 0f);

        // Kiểm tra vật cản và làm mờ
        if (Time.time >= _nextCheckTime) {
            DoOcclusionCheck();
            _nextCheckTime = Time.time + checkInterval;
        }
        UpdateAlphas();
    }

    // ======= DoOcclusionCheck =======
    private void DoOcclusionCheck() {
        _hitsThisFrame.Clear();

        Vector3 camPos = transform.position;
        Vector3 dir = target.position - camPos;
        float dist = dir.magnitude;
        if (dist < 0.01f) return;
        dir /= dist;

        var hits = Physics.SphereCastAll(camPos, sphereRadius, dir, dist, obstacleMask, QueryTriggerInteraction.Ignore);

        foreach (var h in hits) {
            foreach (var r in h.collider.GetComponentsInChildren<Renderer>()) {
                _hitsThisFrame.Add(r);
                _targetAlpha[r] = fadeAlpha;
                if (!_currentAlpha.ContainsKey(r)) _currentAlpha[r] = 1f;
            }
        }

        foreach (var r in _currentAlpha.Keys) {
            if (!_hitsThisFrame.Contains(r))
                _targetAlpha[r] = 1f;
        }
    }

    // ======= UpdateAlphas =======
    private void UpdateAlphas() {
        var keys = new List<Renderer>(_targetAlpha.Keys);
        foreach (var r in keys) {
            if (r == null) continue;

            float cur = _currentAlpha.TryGetValue(r, out var a) ? a : 1f;
            float next = Mathf.MoveTowards(cur, _targetAlpha[r], fadeSpeed * Time.deltaTime);
            _currentAlpha[r] = next;

            ApplyAlpha(r, next);

            // Dọn dẹp khi đã trở về opaque và không còn bị che
            if (Mathf.Approximately(next, 1f) && !_hitsThisFrame.Contains(r)) {
                _targetAlpha.Remove(r);
                _currentAlpha.Remove(r);
                TryRestoreSharedAndCleanup(r);
            }
        }
    }

    // ======= ApplyAlpha (IMPROVED) =======
    private void ApplyAlpha(Renderer r, float a) {
        if (r == null) return;

        const float opaqueThreshold = 0.999f;

        // Chọn bộ materials trước: faded (transparent) hoặc original (opaque)
        if (a < opaqueThreshold) 
            ApplySet(r, faded: true);
        else if (!_hitsThisFrame.Contains(r)) 
            ApplySet(r, faded: false);

        // Set alpha qua PropertyBlock
        r.GetPropertyBlock(_mpb);

        // Lấy màu hiện tại từ material đang gán
        var currentMats = (a < opaqueThreshold) ? r.materials : r.sharedMaterials;
        Color baseCol = Color.white;
        var m0 = (currentMats != null && currentMats.Length > 0) ? currentMats[0] : null;

        if (m0 && m0.HasProperty(BaseColor)) 
            baseCol = m0.GetColor(BaseColor);
        else if (m0 && m0.HasProperty(ColorPropFallback)) 
            baseCol = m0.GetColor(ColorPropFallback);

        baseCol.a = Mathf.Clamp01(a);

        if (m0 && m0.HasProperty(BaseColor)) 
            _mpb.SetColor(BaseColor, baseCol);
        else 
            _mpb.SetColor(ColorPropFallback, baseCol);

        r.SetPropertyBlock(_mpb);
    }

    // ======= TryRestoreSharedAndCleanup =======
    private void TryRestoreSharedAndCleanup(Renderer r) {
        if (r == null) return;

        // Trả về original để không giữ instance lơ lửng
        if (_dicOriginal.TryGetValue(r, out var originals))
            r.sharedMaterials = originals;

        _dicFaded.Remove(r);
        _dicOriginal.Remove(r);
    }

    // ======= MakeTransparentClone =======
    private Material MakeTransparentClone(Material src) {
        var m = new Material(src);

        // Chỉ làm nếu là URP/Lit hoặc shader tương thích
        if (m.HasProperty("_Surface")) {
            m.SetFloat("_Surface", 1f);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.DisableKeyword("_ALPHAPREMULTIPLY_ON");

            m.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
            m.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
            m.SetInt("_ZWrite", 0);

            m.renderQueue = (int)RenderQueue.Transparent;

            if (m.HasProperty("_AlphaClip")) 
                m.SetFloat("_AlphaClip", 0f);
        } else {
            // Fallback cho shader khác
            m.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
            m.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
            m.SetInt("_ZWrite", 0);
            m.renderQueue = (int)RenderQueue.Transparent;
        }

        return m;
    }

    // ======= EnsureMaterialSets =======
    private void EnsureMaterialSets(Renderer r) {
        if (!_dicOriginal.ContainsKey(r)) {
            // Lưu bản gốc (opaque)
            _dicOriginal[r] = r.sharedMaterials;

            // Tạo bộ transparent clones
            var src = _dicOriginal[r];
            var clones = new Material[src.Length];
            for (int i = 0; i < src.Length; i++)
                clones[i] = MakeTransparentClone(src[i]);

            _dicFaded[r] = clones;
        }
    }

    // ======= ApplySet =======
    private void ApplySet(Renderer r, bool faded) {
        EnsureMaterialSets(r);

        if (faded) {
            // Dùng instance để không ảnh hưởng shared
            r.materials = _dicFaded[r];
            r.receiveShadows = true; // Vẫn nhận bóng khi transparent
        } else {
            // Trả về shared materials
            r.sharedMaterials = _dicOriginal[r];
            r.receiveShadows = true; // Nhận bóng bình thường
        }
    }

    // ======= ShiftUp =======
    public void ShiftUp(float height) {
        if (isWin) return;
        targetOffset += new Vector3(0, height, -height);
    }

    // ======= ResetOffset =======
    public void ResetOffset() {
        if (isWin) return;
        targetOffset = defaultOffset;
    }

    // ======= WinCam =======
    public void WinCam() {
        isWin = true;
        targetOffset = new Vector3(0, 6, -5);
    }

    // ======= Cleanup on Destroy =======
    private void OnDestroy() {
        // Dọn dẹp các material clones khi script bị destroy
        foreach (var mats in _dicFaded.Values) {
            if (mats != null) {
                foreach (var m in mats) {
                    if (m != null) Destroy(m);
                }
            }
        }
        _dicFaded.Clear();
        _dicOriginal.Clear();
    }
}
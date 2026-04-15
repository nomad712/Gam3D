using UnityEngine;

public class SimpleGemsAnim : MonoBehaviour
{
    [Header("Rotation")]
    public bool isRotating = true;
    public Vector3 rotationAxis = Vector3.up;
    public float rotationSpeed = 85f;

    [Header("Scaling (Disabled)")]
    public bool isScaling = false; // luôn OFF nếu muốn giữ size
    public bool useEasingForScaling = false;

    private Vector3 initialScale;
    private Vector3 initialPosition;

    void Start()
    {
        // ✅ Ép scale cố định (đổi số tùy bạn)
        transform.localScale = Vector3.one * 0.05f;

        initialScale = transform.localScale;
        initialPosition = transform.position;
    }

    void Update()
    {
        HandleRotation();

        // ❌ Scaling chỉ chạy nếu bật (mặc định là tắt)
        if (isScaling)
        {
            HandleScaling();
        }
    }

    void HandleRotation()
    {
        if (!isRotating) return;

        transform.Rotate(rotationAxis * rotationSpeed * Time.deltaTime);
    }

    void HandleScaling()
    {
        // 👉 Nếu bạn KHÔNG muốn scale thì để trống
        // (hoặc xóa hẳn function này cũng được)

        // Ví dụ nếu sau này cần lại:
        /*
        float scale = Mathf.Sin(Time.time) * 0.1f + 1f;
        transform.localScale = initialScale * scale;
        */
    }
}

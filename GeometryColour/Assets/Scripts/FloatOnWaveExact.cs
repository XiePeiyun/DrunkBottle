using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class FloatOnWaveExact : MonoBehaviour
{
    [Header("References")]
    public Transform waterPlane;

    [Header("Wave (MATCH SHADER EXACTLY)")]
    public float amplitude = 0.74f;
    public float frequency = 1.95f;

    [Header("Buoyancy")]
    public float floatForce = 60f;
    public float maxSubmergeDepth = 0.3f;
    public float buoyancyOffset = 0.0f;


    [Header("Damping")]
    public float verticalDamping = 6f;
    public float waterDrag = 3f;
    public float waterAngularDrag = 2f;


    Rigidbody rb;
    float originalDrag;
    float originalAngularDrag;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        originalDrag = rb.drag;
        originalAngularDrag = rb.angularDrag;
    }

    void FixedUpdate()
    {
        if (waterPlane == null) return;

        // 采样点（通常在船底附近）
        Vector3 samplePos = transform.position + Vector3.up * buoyancyOffset;

        float time = Time.time;

        // =====Shader 同款水面高度 =====
        float waveHeight = -amplitude * Mathf.Sin(samplePos.x * frequency - time);
        float waterSurfaceY = waterPlane.position.y + waveHeight;

        // =====吃水深度 =====
        float depth = waterSurfaceY - samplePos.y;

        if (depth > 0f)
        {
            //float submersion = Mathf.Clamp01(depth / maxSubmergeDepth);

            //// =====浮力（核心）=====
            //rb.AddForce(Vector3.up * submersion * floatForce, ForceMode.Acceleration);

            //// =====轻微顺波推动（可选）=====
            //Vector3 waveNormal = CalculateWaveNormal(samplePos, time);
            //rb.AddForce(waveNormal * submersion * floatForce * 0.25f, ForceMode.Acceleration);

            //// =====水阻力 =====
            //rb.drag = Mathf.Lerp(originalDrag, waterDrag, submersion);
            //rb.angularDrag = Mathf.Lerp(originalAngularDrag, waterAngularDrag, submersion);

            //////////////

            //rb.AddForce(Vector3.up * depth * floatForce, ForceMode.Acceleration);

            //rb.drag = waterDrag;
            //rb.angularDrag = waterAngularDrag;

            //////////////////
            // 限制吃水，防止爆力
            float submersion = Mathf.Clamp01(depth / maxSubmergeDepth);

            // ===== 平滑浮力 =====
            Vector3 buoyancy = Vector3.up * submersion * floatForce;

            // ===== 垂直阻尼（消灭弹飞）=====
            float verticalVelocity = rb.velocity.y;
            Vector3 dampingForce = Vector3.down * verticalVelocity * verticalDamping;

            rb.AddForce(buoyancy + dampingForce, ForceMode.Acceleration);

            rb.drag = Mathf.Lerp(originalDrag, waterDrag, submersion);
            rb.angularDrag = Mathf.Lerp(originalAngularDrag, waterAngularDrag, submersion);


        }
        else
        {
            rb.drag = originalDrag;
            rb.angularDrag = originalAngularDrag;
        }
    }

    // ===== 波浪法线（来自 y = -A sin(xf - t)）=====
    Vector3 CalculateWaveNormal(Vector3 worldPos, float time)
    {
        // y = -A sin(xf - t)
        // dy/dx = -A f cos(xf - t)
        float dydx = -amplitude * frequency * Mathf.Cos(worldPos.x * frequency - time);

        Vector3 normal = new Vector3(-dydx, 1f, 0f);
        return normal.normalized;
    }
}
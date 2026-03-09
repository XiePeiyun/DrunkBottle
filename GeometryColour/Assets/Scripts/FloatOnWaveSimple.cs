using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class FloatOnWaveSimple : MonoBehaviour
{
    public Transform waterPlane;     // 水面Plane的Transform
    public float amplitude = 0.5f;   // 波浪幅度
    public float frequency = 1.0f;   // 波浪频率
    public float floatForce = 15f;   // 浮力大小
    public float waveForce = 8f;     // 波浪推动力
    public float offset = 0.5f;      // 浮力中心偏移
    public bool useXZ = true;        // 使用x还是x+z混合

    private Rigidbody rb;
    private float originalDrag;
    private float originalAngularDrag;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        originalDrag = rb.drag;
        originalAngularDrag = rb.angularDrag;

        // 从水材质获取波浪参数
        var mat = waterPlane.GetComponent<Renderer>().material;
        if (mat.HasProperty("WaveAmplitude"))
            amplitude = mat.GetFloat("WaveAmplitude");
        if (mat.HasProperty("WaveFrequency"))
            frequency = mat.GetFloat("WaveFrequency");
    }

    void FixedUpdate()
    {
        if (waterPlane == null) return;

        Vector3 pos = transform.position + Vector3.up * offset;
        float time = Time.time;

        // 计算波浪高度和法线
        float xValue = useXZ ? (pos.x + pos.z) : pos.x;
        float waveHeight = amplitude * Mathf.Sin(xValue * frequency - time);
        float waterSurfaceY = waterPlane.position.y + waveHeight;

        // 计算浸入水中的程度 (0-1)
        float submersion = Mathf.Clamp01((waterSurfaceY - pos.y) / 1f);
        bool isInWater = submersion > 0.01f;

        if (isInWater)
        {
            // 1. 基础浮力 (阿基米德原理)
            float buoyancy = Mathf.Clamp01(1f - (pos.y - waterPlane.position.y) / 1f);
            rb.AddForce(Vector3.up * buoyancy * floatForce, ForceMode.Acceleration);

            // 2. 波浪推动力 (沿波浪法线方向)
            Vector3 waveNormal = CalculateWaveNormal(pos, time);
            rb.AddForce(waveNormal * waveForce * submersion, ForceMode.Acceleration);

            // 3. 增加水中阻力
            rb.drag = Mathf.Lerp(originalDrag, 3f, submersion);
            rb.angularDrag = Mathf.Lerp(originalAngularDrag, 2f, submersion);
        }
        else
        {
            // 恢复原始物理参数
            rb.drag = originalDrag;
            rb.angularDrag = originalAngularDrag;
        }
    }

    // 计算波浪法线 (用于推动玩家)
    Vector3 CalculateWaveNormal(Vector3 position, float time)
    {
        float xValue = useXZ ? (position.x + position.z) : position.x;
        float derivative = amplitude * frequency * Mathf.Cos(xValue * frequency - time);

        // 创建法线向量 (考虑波浪斜率)
        Vector3 normal = new Vector3(-derivative, 1f, useXZ ? -derivative : 0f).normalized;
        return normal;
    }

    // 当需要强制离开水面时调用 (例如施放技能时)
    public void ApplyEscapeForce(float forceAmount)
    {
        rb.AddForce(Vector3.up * forceAmount, ForceMode.Impulse);
    }
}

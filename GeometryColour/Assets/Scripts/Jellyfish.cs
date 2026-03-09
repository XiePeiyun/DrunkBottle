using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Jellyfish : MonoBehaviour
{
    [Header("自转设置")]
    public float rotationSpeed = 90f; // 每秒自转角度（度）

    [Header("缩放设置")]
    public float scaleAmplitude = 0.2f;  // 缩放振幅（百分比）
    public float scaleFrequency = 1f;    // 缩放频率（次数/秒）



    private Vector3 initialScale;

    void Start()
    {
        // 初始缩放
        initialScale = transform.localScale;

    }


    void Update()
    {
        // 自转
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.Self);

        // 缩放（随时间正弦变化）
        float scaleOffset = Mathf.Sin(Time.time * Mathf.PI * 2f * scaleFrequency) * scaleAmplitude;
        transform.localScale = initialScale * (1f + scaleOffset);



    }




}

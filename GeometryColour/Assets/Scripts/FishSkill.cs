using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FishSkill : MonoBehaviour
{
    public float distance = 10f;
    public float duration = 3f;
    public float speed = 5f;

    private Vector3 startPos;
    private Vector3 targetPos;
    public Camera mainCamera;
    private Vector3 camOriginalPos;

    public float bounceAmplitude = 0.5f;  // 振幅
    public float bounceFrequency = 5f;    // 频率

    public GameObject player;
    //public Transform player; // 玩家引用

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");

        startPos = transform.position;
        targetPos = startPos + transform.forward * distance;

        mainCamera = Camera.main;
        camOriginalPos = mainCamera.transform.position;

        StartCoroutine(ScoutRoutine());
    }

    IEnumerator ScoutRoutine()
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            // 基础位置：前进
            Vector3 flatPos = Vector3.MoveTowards(transform.position, targetPos, speed * Time.deltaTime);

            // 跳跃偏移（只影响Y轴）
            float bounce = Mathf.Sin(elapsed * bounceFrequency) * bounceAmplitude;

            // 最终位置 = 平移 + 跳跃高度
            transform.position = new Vector3(flatPos.x, flatPos.y + bounce, flatPos.z);

            // Y轴旋转
            transform.Rotate(0, 180 * Time.deltaTime, 0);



            // 相机平滑跟随
            Vector3 desiredCamPos = transform.position + new Vector3(0, 15, -18);
            mainCamera.transform.position = Vector3.Lerp(mainCamera.transform.position, desiredCamPos, 60f * Time.deltaTime);



            elapsed += Time.deltaTime;
            yield return null;
        }

        // 传送玩家到鱼的目标位置（保持原Y轴）
        if (player != null)
        {
            Vector3 newPlayerPos = targetPos;
            newPlayerPos.y = player.transform.position.y;
            player.transform.position = newPlayerPos;
        }

        mainCamera.transform.position = camOriginalPos;

        Destroy(gameObject);
    }
}

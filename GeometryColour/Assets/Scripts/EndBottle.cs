using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EndBottle : MonoBehaviour
{
    [Header("需要检测是否全部显示的对象")]
    public List<GameObject> targetObjects;

    [Header("最终显示的对象")]
    public GameObject endBottle;
    public float waitTime = 10f;

    [Header("玩家控制")]
    public GameObject playerObject;         // 玩家对象，用于关闭控制脚本
    public Camera mainCamera;               // 原主相机
    public Camera endSceneCamera;           // 切换的最终相机

    [Header("移动设置")]
    public float moveDistance = 2f;       // 向上移动的距离
    public float moveSpeed = 1f;          // 移动速度
    public float scaleSpeed = 2f;  // 缩放速度，可调节

    private bool allShown = false;
    private bool timerStarted = false;
    private float timer = 0f;

    private bool isMoving = false;
    private bool isScaling = false;

    private float scaleProgress = 0f; // 用于追踪缩放进度

    private Vector3 startPosition;
    private Vector3 targetPosition;

    private Vector3 originalScale;
    private Vector3 targetScale;


    private bool hasTriggeredEndScene = false;




    private void Start()
    {
        mainCamera.gameObject.SetActive(true);
        mainCamera.enabled = true;

        endSceneCamera.gameObject.SetActive(false);  // 完全隐藏备用相机

    }


    void Update()
    {
        // 检查是否全部显示
        if (!allShown)
        {
            allShown = CheckAllVisible();
            if (allShown)
            {
                timerStarted = true;
                timer = 0f;
            }
        }

        // 倒计时等待
        if (timerStarted)
        {
            timer += Time.deltaTime;
            if (timer >= waitTime)
            {
                if (endBottle != null)
                {
                    endBottle.SetActive(true);
                    TriggerEndScene();

                    startPosition = endBottle.transform.position;
                    targetPosition = startPosition + Vector3.up * moveDistance;
                    isMoving = true;

                    originalScale = endBottle.transform.localScale;
                    targetScale = originalScale * 10f;


                }
                timerStarted = false;
            }
        }

        // 激活后向上移动
        if (isMoving && endBottle != null)
        {
            endBottle.transform.position = Vector3.MoveTowards(
                endBottle.transform.position,
                targetPosition,
                moveSpeed * Time.deltaTime
            );

            if (Vector3.Distance(endBottle.transform.position, targetPosition) < 0.01f)
            {
                isMoving = false;

                isScaling = true;

                //Debug.Log("开始缩放 EndBottle");
            }

        }

        if (isScaling)
        {
            scaleProgress += Time.deltaTime * scaleSpeed;
            endBottle.transform.localScale = Vector3.Lerp(originalScale, targetScale, scaleProgress);

            if (scaleProgress >= 1f)
            {
                endBottle.transform.localScale = targetScale;
                isScaling = false;
                //Debug.Log("缩放完成！");
            }
        }
    }

    bool CheckAllVisible()
    {
        foreach (GameObject obj in targetObjects)
        {
            if (!obj.activeInHierarchy)
                return false;
        }
        return true;
    }

    void TriggerEndScene()
    {
        if (hasTriggeredEndScene) return;
        hasTriggeredEndScene = true;

        // 关闭玩家操作
        if (playerObject != null)
        {
            CharacterControl control = playerObject.GetComponent<CharacterControl>();
            if (control != null) control.enabled = false;
        }

        // 关闭主相机（整个 GameObject）
        if (mainCamera != null) mainCamera.gameObject.SetActive(false);

        // 启用最终相机（整个 GameObject）
        if (endSceneCamera != null) endSceneCamera.gameObject.SetActive(true);


        //强制锁定最终相机当前的 Rotation
        endSceneCamera.transform.rotation = endSceneCamera.transform.rotation;
    }



}

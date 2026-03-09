using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DirectionIndicator : MonoBehaviour
{
    public GameObject arrowPrefab;      // 拖入箭头Prefab
    public Transform playerTransform;   // 拖入角色
    public Camera playerCamera;          // 拖入你正在使用的相机！

    public float arrowDistance = 3f;    // 箭头距离角色多远
    public float arrowHeight = 0.1f;    // 箭头高度略微浮起
    public float displayDuration = 1.5f;

    private GameObject currentArrow;

    void Update()
    {
        if (Input.GetMouseButtonDown(1)) // 右键点击
        {
            ShowArrowToMousePosition();
        }
    }

    void ShowArrowToMousePosition()
    {
        // 鼠标世界方向
        Ray ray = playerCamera.ScreenPointToRay(Input.mousePosition);
        Plane plane = new Plane(Vector3.up, playerTransform.position);
        if (plane.Raycast(ray, out float distance))
        {
            Vector3 mouseWorldPos = ray.GetPoint(distance);
            Vector3 direction = (mouseWorldPos - playerTransform.position).normalized;

            // 计算箭头位置
            Vector3 arrowPos = playerTransform.position + direction * arrowDistance;
            arrowPos.y += arrowHeight;

            // 创建或更新箭头
            if (currentArrow != null)
                Destroy(currentArrow);

            currentArrow = Instantiate(arrowPrefab, arrowPos, Quaternion.LookRotation(direction));
            Destroy(currentArrow, displayDuration); // 一段时间后销毁
        }
    }
}

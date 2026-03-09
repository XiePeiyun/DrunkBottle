using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CameraOrbit : MonoBehaviour
{
    public Transform target;            // 要围绕旋转的目标（例如 endBottle）
    public float rotateSpeed = 10f;  // 每秒旋转的角度
    public Button targetButton;  // 需要显示的Button
    private void Start()
    {
        // 一开始隐藏按钮
        targetButton.gameObject.SetActive(false);

        // 启动协程，等待10秒后显示按钮
        StartCoroutine(ShowButtonCoroutine());
    }
    void LateUpdate()
    {
        if (target == null) return;

        // 始终朝向目标
        transform.RotateAround(target.position, Vector3.up, rotateSpeed * Time.deltaTime);
    }


    private System.Collections.IEnumerator ShowButtonCoroutine()
    {
        yield return new WaitForSeconds(10f);
        targetButton.gameObject.SetActive(true);
    }
}

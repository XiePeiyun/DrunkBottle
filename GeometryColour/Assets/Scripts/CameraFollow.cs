using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;        // 要跟随的目标（主角）
    public Vector3 offset = new Vector3(0, 5, -7);  // 相对位置偏移

    public float smoothSpeed = 5f;  // 平滑移动速度

    private CharacterControl character;

    void Start()
    {
        if (target != null)
        {
            character = target.GetComponent<CharacterControl>();
        }



    }

    void LateUpdate()
    {
        if (target == null) return;

        // 根据角色当前朝向，计算世界空间中的偏移位置
        Vector3 desiredPosition = target.TransformPoint(offset);

        // 平滑移动摄像机到目标位置
        transform.position = Vector3.Lerp(transform.position, desiredPosition, Time.deltaTime * smoothSpeed);

        // 摄像机始终看向角色头部位置
        Vector3 lookTarget = target.position + Vector3.up * 1.6f;
        transform.rotation = Quaternion.Slerp(transform.rotation,
            Quaternion.LookRotation(lookTarget - transform.position),
            Time.deltaTime * smoothSpeed);


    }
}

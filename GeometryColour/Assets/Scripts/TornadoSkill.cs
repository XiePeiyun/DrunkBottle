using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TornadoSkill : MonoBehaviour
{
    public float rotationSpeed = 10f;  // 龙卷风的旋转速度（度/秒）
    public float upwardSpeed = 5f;     // 龙卷风的上升速度（单位：米/秒）
    public float effectRadius = 5f;    // 龙卷风的影响半径
    public float duration = 5f;        // 龙卷风持续时间
    public float heightTarget = 10f;   // 玩家上升到的目标高度

    private float currentDuration;
    private bool isActive = true;

    void Start()
    {
        currentDuration = duration;
        Destroy(gameObject, duration);  // 在持续时间后销毁龙卷风
    }

    void Update()
    {
        if (isActive)
        {
            ApplyRotationAndLift();
        }
    }

    public void Initialize(Vector3 playerPosition)
    {
        // 在玩家位置下方生成龙卷风
        transform.position = new Vector3(playerPosition.x , playerPosition.y - 3f, playerPosition.z);
    }

    void ApplyRotationAndLift()
    {
        // 旋转龙卷风
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);

        // 竖直方向的上升力
        transform.position += Vector3.up * upwardSpeed * Time.deltaTime;

        // 让玩家受到龙卷风的影响：旋转并向上移动
        Collider[] colliders = Physics.OverlapSphere(transform.position, effectRadius);
        foreach (Collider collider in colliders)
        {
            // 排除龙卷风本身的碰撞体
            if (collider.gameObject == gameObject) continue;

            Rigidbody rb = collider.GetComponent<Rigidbody>();
            if (rb != null)
            {
                // 计算到龙卷风中心的方向
                Vector3 directionToTornado = (transform.position - collider.transform.position).normalized;

                // 让玩家和龙卷风一起旋转
                rb.AddForce(Vector3.up * upwardSpeed, ForceMode.Force);  // 施加上升力
                rb.AddTorque(Vector3.up * rotationSpeed, ForceMode.Force);  // 施加旋转力
            }
        }
    }

}

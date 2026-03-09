using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WoodSkill : MonoBehaviour
{
    public float pushForce = 10f;
    public float lifetime = 3f;
    public float power1 = 10f; // 木头的飞出力量
    public float power2 = 5f;  // 玩家受到的反作用力

    public Vector3 pushDirection = Vector3.back; // 默认向后推力方向
    public float verticalOffset = 0.5f; // 生成点在玩家下方的垂直偏移

    public GameObject player; // 从外部赋值
    private Rigidbody playerRb;
    private Rigidbody woodRb;



    void Start()
    {
        // 找到玩家并获取Rigidbody
        player = GameObject.FindGameObjectWithTag("Player");
        playerRb = player.GetComponent<Rigidbody>();
        woodRb = GetComponent<Rigidbody>();

        // 给玩家施加反向推力
        //ApplyPushToPlayer();

        // 向后发射木头 & 向前推动玩家
        ApplyForces();

        // 让木头在 lifetime 秒后自动销毁
        Destroy(gameObject, lifetime);
    }
    void ApplyPushToPlayer()
    {
        if (player != null)
        {
            Rigidbody playerRb = player.GetComponent<Rigidbody>();
            if (playerRb != null)
            {
                // 关键修改：使用预设的水平方向（默认Vector3.back）
                Vector3 forceDirection = pushDirection.normalized;

                // 完全水平方向（y=0）
                forceDirection.y = 0;
                forceDirection.Normalize();

                playerRb.AddForce(-forceDirection * pushForce, ForceMode.Impulse);
            }
        }
    }

    void ApplyForces()
    {
        if (player == null || playerRb == null || woodRb == null) return;

        // 修正方向：因为模型面朝 -Z，我们取 -forward 为“正前方”
        Vector3 forward = -player.transform.forward;
        forward.y = 0;
        forward.Normalize();

        Vector3 woodDirection = -forward; // 木头向背后飞

        woodRb.AddForce(woodDirection * power1, ForceMode.Impulse);
        playerRb.AddForce(forward * power2, ForceMode.Impulse);

        transform.rotation = Quaternion.LookRotation(woodDirection);


    }


}

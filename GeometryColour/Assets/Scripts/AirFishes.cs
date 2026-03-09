using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AirFishes : MonoBehaviour
{
    [Header("圆周运动")]
    public Transform center;         // 圆心对象
    public float radius = 10f;       // 半径
    public float angularSpeed = 30f; // 角速度（度/秒）


    [Header("上下移动")]
    public float verticalSpeed = 30f;   // 上下移动速度
    public float downDistance = 10f;    // 第一次下沉距离
    public float upDistance = 20f;      // 上升距离
    public float downAgainDistance = 10f; // 第二次下降距离


    private float angle = 0f;

    private enum VerticalPhase { Down1, Up, Down2 }
    private VerticalPhase currentPhase = VerticalPhase.Down1;
    private float verticalMoved = 0f;
    private float baseY; // 初始 Y 位置


    void Start()
    {
        baseY = transform.position.y;
    }

    void Update()
    {
        if (center == null) return;



        // --- 圆周运动 ---

        // 增加角度（角速度 * 时间）
        angle += angularSpeed * Time.deltaTime;
        if (angle > 360f) angle -= 360f;

        // 将角度转换为弧度
        float radians = angle * Mathf.Deg2Rad;

        // 计算新位置（在XZ平面上做圆周运动）
        //Vector3 offset = new Vector3(Mathf.Cos(radians), 0f, Mathf.Sin(radians)) * radius;
        //transform.position = center.position + offset;

        Vector3 horizontalOffset = new Vector3(Mathf.Cos(radians), 0f, Mathf.Sin(radians)) * radius;





        // --- 垂直运动 ---
        float moveY = verticalSpeed * Time.deltaTime;
        switch (currentPhase)
        {
            case VerticalPhase.Down1:
                verticalMoved += moveY;
                if (verticalMoved >= downDistance)
                {
                    moveY -= (verticalMoved - downDistance);
                    verticalMoved = 0f;
                    currentPhase = VerticalPhase.Up;
                }
                transform.position = new Vector3(center.position.x, transform.position.y - moveY, center.position.z) + horizontalOffset;
                break;

            case VerticalPhase.Up:
                verticalMoved += moveY;
                if (verticalMoved >= upDistance)
                {
                    moveY -= (verticalMoved - upDistance);
                    verticalMoved = 0f;
                    currentPhase = VerticalPhase.Down2;
                }
                transform.position = new Vector3(center.position.x, transform.position.y + moveY, center.position.z) + horizontalOffset;
                break;

            case VerticalPhase.Down2:
                verticalMoved += moveY;
                if (verticalMoved >= downAgainDistance)
                {
                    moveY -= (verticalMoved - downAgainDistance);
                    verticalMoved = 0f;
                    currentPhase = VerticalPhase.Down1;
                }
                transform.position = new Vector3(center.position.x, transform.position.y - moveY, center.position.z) + horizontalOffset;
                break;
        }
    }
}

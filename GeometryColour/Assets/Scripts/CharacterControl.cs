using System.Collections;   // 协程必须
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class CharacterControl : MonoBehaviour
{
    public Transform startPoint; // 场景里玩家开始游戏的位置
    public Vector3 localSpawnOffset = new Vector3(0, -1, 6);
    public GameObject[] skillPrefabs;
    public Vector3 MoveDirection { get; private set; }

    [Header("Movement")]
    public float moveForce = 8f;
    public float turnTorque = 5f;
    public float maxSpeed = 4f;

    [Header("Skill")]
    public int currentSkill = 0;
    public float skillCooldown = 5f;
    public CooldownTimer cooldownUI;

    Rigidbody rb;
    Camera mainCamera;

    bool isSkillReady = true;
    public float cooldownTimer;

    Vector3 initialPosition;
    Quaternion initialRotation;

    public float delayBeforeControl = 1f; // 玩家进入游戏后静止1秒
    private bool canMove = false;


    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true; // 先让玩家静止
    }

    void Start()
    {
        mainCamera = Camera.main;
        // 开始计时协程，1秒后记录初始位置并允许移动
        StartCoroutine(EnableControlAfterDelay());
    }

    IEnumerator EnableControlAfterDelay()
    {
        yield return new WaitForSeconds(delayBeforeControl);

        // 记录此刻的位置作为初始位置
        initialPosition = transform.position;
        initialRotation = transform.rotation;

        rb.isKinematic = false; // 允许物理移动
        canMove = true;
    }

    void Update()
    {
        if (!canMove) return; // 前 1 秒不能操作
        HandleSkillInput();
        UpdateCooldown();
        RestartPosition();
    }

    void FixedUpdate()
    {
        HandleMovement();
    }

    // ===== 移动（物理方式）=====
    void HandleMovement()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");


        // 前进方向使用模型本地 Y 轴（红色 X 轴朝上时的“前方”）
        Vector3 forward = transform.up;
        MoveDirection = forward * v;



        // 推进
        if (rb.velocity.magnitude < maxSpeed)
        {
            rb.AddForce(forward * v * moveForce, ForceMode.Acceleration);
        }

        // 转向（绕 X 轴旋转，使船左右偏转）
        rb.AddTorque(transform.right * +h * turnTorque, ForceMode.Acceleration);
        // transform.right = 红色 X 轴
        // 负号保证 A/D 键方向正确
    }

    // ===== 技能输入 =====
    void HandleSkillInput()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            currentSkill = (currentSkill + 1) % skillPrefabs.Length;
        }

        if (Input.GetKeyDown(KeyCode.Space) && isSkillReady)
        {
            FireSkill(GetMouseWorldDirection());
        }
    }

    void UpdateCooldown()
    {
        if (!isSkillReady)
        {
            cooldownTimer -= Time.deltaTime;
            cooldownUI.StartCooldown();

            if (cooldownTimer <= 0f)
                isSkillReady = true;
        }
    }

    void RestartPosition()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            transform.position = initialPosition;
            transform.rotation = initialRotation;
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }

    Vector3 GetMouseWorldDirection()
    {
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);

        Plane plane = new Plane(Vector3.forward, transform.position);// XY 平面

        return plane.Raycast(ray, out float dist)
            ? (ray.GetPoint(dist) - transform.position).normalized
            : transform.up;// 默认前方
    }

    void FireSkill(Vector3 direction)
    {
        if (skillPrefabs.Length == 0 || skillPrefabs[currentSkill] == null)
            return;

        Vector3 spawnPos = transform.TransformPoint(localSpawnOffset);


        Quaternion rotation = Quaternion.LookRotation(direction, Vector3.forward);

        Instantiate(skillPrefabs[currentSkill], spawnPos, rotation);

        isSkillReady = false;
        cooldownTimer = skillCooldown;
    }


    public int GetCurrentSkill()
    {
        return currentSkill;
    }


}

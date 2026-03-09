using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class JellyfishTrigger : MonoBehaviour
{
    public Image uiImage;              // UI Image，Inspector拖入
    public float xOffset = 0f;         // 玩家X轴偏移
    public float heightOffset = 5f;    // 拉升高度（调大点）
    public float liftDuration = 3f;    // 拉升耗时（秒，调慢点）

    private CharacterControl playerControl;
    private bool hasTriggered = false;
    public GameObject Jellyfish;
    public float dropDistance = 10f;   // 向下移动距离
    public float dropSpeed = 2f;       // 向下移动速度

    private AudioSource jellyAudio;

    private AudioSource playerSound;


    private void Start()
    {
        if (uiImage != null)
            uiImage.gameObject.SetActive(false);  // 确保UI初始隐藏
        if (Jellyfish != null)
        {
            jellyAudio = Jellyfish.GetComponent<AudioSource>(); //赋值一次即可
        }

    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered) return;

        if (other.CompareTag("Player"))
        {
            playerControl = other.GetComponent<CharacterControl>();

            // 明确找到 Sound 子物体的 AudioSource
            Transform soundObj = other.transform.Find("Sound");
            if (soundObj != null)
            {
                playerSound = soundObj.GetComponent<AudioSource>();
            }


            if (playerControl == null)
            {
                Debug.LogWarning("Player missing CharacterControl!");
                return;
            }

            Jellyfish jellyfish = GetComponentInChildren<Jellyfish>();
            if (jellyfish == null)
            {
                Debug.LogWarning("No Jellyfish child found!");
                return;
            }

            hasTriggered = true;

            playerControl.enabled = false;

            Vector3 targetPos = jellyfish.transform.position + new Vector3(xOffset, heightOffset, 0);

            StartCoroutine(LiftPlayerCoroutine(other.transform, targetPos));
        }
    }

    private IEnumerator LiftPlayerCoroutine(Transform player, Vector3 targetPosition)
    {
        Vector3 startPos = player.position;
        float elapsed = 0f;

        while (elapsed < liftDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / liftDuration);
            player.position = Vector3.Lerp(startPos, targetPosition, t);
            yield return null;
        }

        player.position = targetPosition;

        if (uiImage != null)
            uiImage.gameObject.SetActive(true);

        //旋转水母对象
        if (Jellyfish != null)
        {
            Jellyfish.transform.Rotate(180f, 0f, 0f);

        }

        if (jellyAudio != null)
        {
            jellyAudio.enabled = false; // 彻底关闭 AudioSource 组件
                                       
        }

        if (playerSound != null)
        {
            playerSound.PlayOneShot(playerSound.clip);
        }

        // 旋转后开始向下移动
        StartCoroutine(DropJellyfishCoroutine());

        // UI保持显示，玩家控制仍未恢复，按你需求可手动恢复
        playerControl.enabled = true;



    }

    private IEnumerator DropJellyfishCoroutine()
    {
        float dropped = 0f;
        Vector3 startPos = Jellyfish.transform.position;

        while (dropped < dropDistance)
        {
            float moveThisFrame = dropSpeed * Time.deltaTime;
            Jellyfish.transform.position -= new Vector3(0f, moveThisFrame, 0f);
            dropped += moveThisFrame;
            yield return null;
        }

        // 确保精确位置
        Jellyfish.transform.position = startPos - new Vector3(0f, dropDistance, 0f);
    }


}

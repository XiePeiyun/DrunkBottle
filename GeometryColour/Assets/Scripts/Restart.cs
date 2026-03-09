using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Restart : MonoBehaviour
{
    [Header("重置位置的目标点")]
    public Transform restartPoint;

    [Header("允许触发重置的对象列表")]
    public List<GameObject> allowedObjects = new List<GameObject>();

    void Update()
    {
        // 按下 R 键手动重置
        if (Input.GetKeyDown(KeyCode.R))
        {
            foreach (GameObject obj in allowedObjects)
            {
                if (obj != null && (obj.CompareTag("Player") || obj.CompareTag("Fish")))
                {
                    ResetObject(obj);  //调用此方法
                }
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if ((other.CompareTag("Player") || other.CompareTag("Fish")) &&
            allowedObjects.Contains(other.gameObject))
        {
            ResetObject(other.gameObject);  //调用此方法
        }
    }

    //确保这个方法写在类内部，但不嵌套在其他方法中！
    private void ResetObject(GameObject obj)
    {
        if (restartPoint == null)
        {
            Debug.LogWarning("Restart 点未设置！");
            return;
        }

        obj.transform.position = restartPoint.position;
        obj.transform.rotation = restartPoint.rotation;

        Rigidbody rb = obj.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }
}

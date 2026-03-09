using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ImageSwitcher : MonoBehaviour
{
    public GameObject[] uiObjects;   // 所有需要切换显示的UI GameObject
    private int currentIndex = 0;

    private void Start()
    {
        // 初始化：只显示第一个，隐藏其他
        for (int i = 0; i < uiObjects.Length; i++)
        {
            uiObjects[i].SetActive(i == currentIndex);
        }
    }

    // 绑定到Button点击事件
    public void OnNextButtonClicked()
    {
        if (uiObjects.Length == 0) return;

        // 隐藏当前
        uiObjects[currentIndex].SetActive(false);

        // 切换到下一个
        currentIndex = (currentIndex + 1) % uiObjects.Length;

        // 显示下一个
        uiObjects[currentIndex].SetActive(true);
    }
}

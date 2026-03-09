using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ImageSwitch : MonoBehaviour
{
    public Image targetImage;      // 目标 Image 组件
    public Sprite sprite1;         // 按键时显示
    public Sprite sprite2;         // 默认显示

    void Update()
    {
        if (targetImage == null || sprite1 == null || sprite2 == null) return;

        if (Input.anyKey)
        {
            if (targetImage.sprite != sprite1)
                targetImage.sprite = sprite1;
        }
        else
        {
            if (targetImage.sprite != sprite2)
                targetImage.sprite = sprite2;
        }
    }
}

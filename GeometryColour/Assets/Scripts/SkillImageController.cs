using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SkillImageController : MonoBehaviour
{

    public Image skillUIImage;  // 要更新的 UI Image
    public Sprite[] skillSprites;  // 存储不同技能图标的数组

    private CharacterControl characteControl;


    // Start is called before the first frame update
    void Start()
    {
        // 获取 CharacteControl 脚本的引用
        characteControl = FindObjectOfType<CharacterControl>();

        // 初始时更新技能图标
        UpdateSkillImage();
    }

    // Update is called once per frame
    void Update()
    {
        // 每帧检查技能是否变化，如果变化则更新 UI
        if (characteControl != null)
        {
            UpdateSkillImage();
        }
    }

    void UpdateSkillImage()
    {
        // 确保 skillsSprites 数组有足够的元素，并更新 UI Image
        if (skillSprites.Length > 0 && characteControl != null)
        {
            int currentSkill = characteControl.GetCurrentSkill(); // 获取玩家当前技能
            skillUIImage.sprite = skillSprites[currentSkill]; // 更新 UI Image
        }
    }

}

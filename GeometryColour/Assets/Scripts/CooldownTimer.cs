using UnityEngine;
using UnityEngine.UI;

public class CooldownTimer : MonoBehaviour
{
    public Image cooldownImage;         // 圆形冷却条Image（this.gameObject）
    public GameObject skillIconObject;        // 技能图标Image
    public CharacterControl character;  // 引用角色脚本

    private float timer;
    private bool isCoolingDown = false;


    void Start()
    {
        // 初始状态：只显示技能图标，不显示冷却条
        cooldownImage.fillAmount = 0f;
        cooldownImage.gameObject.SetActive(false);
        skillIconObject.SetActive(true);

    }

    void Update()
    {
        if (isCoolingDown)
        {
            timer -= Time.deltaTime;
            cooldownImage.fillAmount = timer / character.cooldownTimer;

            if (timer <= 0f)
            {
                isCoolingDown = false;
                cooldownImage.fillAmount = 0;
                cooldownImage.gameObject.SetActive(false);
                skillIconObject.SetActive(true);
            }
        }
    }

    // 供角色调用的公共接口：触发冷却
    public void StartCooldown()
    {
        timer= character.cooldownTimer;  // 确保更新
        cooldownImage.fillAmount = 1f;

        cooldownImage.gameObject.SetActive(true);
        skillIconObject.SetActive(false);  // 冷却开始，隐藏图标
        isCoolingDown = true;
    }
}
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AlphaFadeLoop : MonoBehaviour
{
    public float fadeDuration = 1.5f;
    public float pauseDuration = 3f;

    private enum FadeState { FadingOut, Pausing, FadingIn }
    private FadeState state = FadeState.FadingOut;

    private float timer = 0f;
    private float originalAlpha;

    private Graphic uiGraphic; // 适用于 Image, Text
    private TextMeshProUGUI tmpText;

    void Start()
    {
        uiGraphic = GetComponent<Graphic>();
        tmpText = GetComponent<TextMeshProUGUI>();

        if (uiGraphic != null)
        {
            originalAlpha = uiGraphic.color.a;
        }
        else if (tmpText != null)
        {
            originalAlpha = tmpText.color.a;
        }
        else
        {
            Debug.LogError("AlphaFadeLoop 需要挂载在 UI Image / Text / TMP 上！");
            enabled = false;
        }
    }

    void Update()
    {
        timer += Time.deltaTime;

        switch (state)
        {
            case FadeState.FadingOut:
                SetAlpha(Mathf.Lerp(originalAlpha, 0f, timer / fadeDuration));
                if (timer >= fadeDuration)
                {
                    timer = 0f;
                    state = FadeState.Pausing;
                }
                break;

            case FadeState.Pausing:
                SetAlpha(0f);
                if (timer >= pauseDuration)
                {
                    timer = 0f;
                    state = FadeState.FadingIn;
                }
                break;

            case FadeState.FadingIn:
                SetAlpha(Mathf.Lerp(0f, originalAlpha, timer / fadeDuration));
                if (timer >= fadeDuration)
                {
                    timer = 0f;
                    state = FadeState.FadingOut;
                }
                break;
        }
    }

    void SetAlpha(float alpha)
    {
        if (uiGraphic != null)
        {
            Color c = uiGraphic.color;
            c.a = alpha;
            uiGraphic.color = c;
        }
        else if (tmpText != null)
        {
            Color c = tmpText.color;
            c.a = alpha;
            tmpText.color = c;
        }
    }
}

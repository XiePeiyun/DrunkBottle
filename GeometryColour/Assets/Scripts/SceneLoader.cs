using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public void LoadEndScene()
    {
        SceneManager.LoadScene("EndScene"); // ªÚ SceneManager.LoadScene(2);  π”√ index
    }

    public void LoadStartScene()
    {
        SceneManager.LoadScene("StartScene");
    }

    public void LoadGameScene()
    {
        SceneManager.LoadScene("SampleScene");
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class JellyfishIcon : MonoBehaviour
{
    public Image JellyfishProcess;
    public Sprite UnLight;
    public Sprite Light;
    public GameObject DrinkProcess;


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (JellyfishProcess == null || UnLight == null || Light == null) return;

        if (DrinkProcess.activeInHierarchy)
        {
            JellyfishProcess.sprite = Light;
        }
        else
        {
            JellyfishProcess.sprite = UnLight;
        }



    }
}

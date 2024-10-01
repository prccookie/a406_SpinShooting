using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AdsIcon : MonoBehaviour
{
    private Image myImage;
    // Start is called before the first frame update
    void Start()
    {
        myImage = GetComponent<Image>();
    }

    // Update is called once per frame
    void Update()
    {
        if (GManager.Instance.AdsCount >= 5)
        {
            myImage.color = Color.white;
        }
        else
        {
            myImage.color = Color.clear;
        }
    }
}

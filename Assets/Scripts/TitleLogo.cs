using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TitleLogo : MonoBehaviour
{
    [SerializeField]
    private GameObject TitleKana;
    [SerializeField]
    private GameObject TitleAlpha;
    [SerializeField]
    private float timer;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        timer = (Time.time - GManager.Instance.starttime) % 6;
        if (timer < 2.8f)
        {
            TitleKana.SetActive(true);
            TitleAlpha.SetActive(false);
        }
        else if (timer < 3.0f)
        {
            TitleKana.SetActive(false);
            TitleAlpha.SetActive(false);
        }
        else if (timer < 5.8f)
        {
            TitleKana.SetActive(false);
            TitleAlpha.SetActive(true); 
        }
        else
        {
            TitleKana.SetActive(false);
            TitleAlpha.SetActive(false);
        }
    }
}

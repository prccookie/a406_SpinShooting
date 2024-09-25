using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChargeBar : MonoBehaviour
{
    private string myname;
    public int myid;
    private Image myImage;
    // Start is called before the first frame update
    void Start()
    {
        myname = this.gameObject.name;
        myid = int.Parse(myname.Substring(12, 1));
        myImage = GetComponent<Image>();
    }

    // Update is called once per frame
    void Update()
    {
        if (myid * 10 > GManager.Instance.charge)
        {
            myImage.color = Color.clear;
        }
        else
        {
            myImage.color = Color.white;
        }
    }
}

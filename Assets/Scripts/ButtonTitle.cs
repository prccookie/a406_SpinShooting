using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonTitle : MonoBehaviour, IPointerClickHandler
{
    private string myname;
    // Start is called before the first frame update
    void Start()
    {
        myname = this.gameObject.name;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OnPointerClick(PointerEventData pointerData)
    {
        GManager.Instance.starttime = Time.time;
        if (GManager.Instance.GamePlay == 0)
        {
            if (myname == "Start")
            {
                GManager.Instance.maingame();
            }
            if (myname == "Howto")
            {
                GManager.Instance.howto();
            }
            if (myname == "HowtoEnd")
            {
                GManager.Instance.pageNO = 0;
                GManager.Instance.howtoend();
            }
            if (myname == "HowtoUp")
            {
                GManager.Instance.pageNO++;
            }
            if (myname == "HowtoDown")
            {
                GManager.Instance.pageNO--;
            }
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Pause_on : MonoBehaviour, IPointerClickHandler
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
        if (GManager.Instance.GamePlay == 1)
        {
            if (myname == "pause")
            {
                GManager.Instance.pause();
            }
        }
        if (GManager.Instance.GamePlay == 2)
        {
            if (myname == "pause_off")
            {
                GManager.Instance.pause_off();
            }
            if (myname == "ReturnTitle")
            {
                GManager.Instance.returntitle();
            }
            if (myname == "Replay")
            {
                GManager.Instance.replay();
            }
        }
        if (GManager.Instance.GamePlay == 3)
        {
            if (myname == "ReturnTitle")
            {
                GManager.Instance.returntitle();
            }
            if (myname == "Replay")
            {
                GManager.Instance.replay();
            }
        }
    }
}

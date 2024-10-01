using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SocialPlatforms.Impl;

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
                SoundManager.Instance.Play("ボタン");
                GManager.Instance.maingame();
            }
            if (myname == "Howto")
            {
                SoundManager.Instance.Play("ボタン");
                GManager.Instance.howto();
            }
            if (myname == "HowtoEnd")
            {
                SoundManager.Instance.Play("ボタン");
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
            if (myname == "ScoreReset")
            {
                SoundManager.Instance.Play("ボタン");
                GManager.Instance.scorereset();
            }
            if (myname == "Delete")
            {
                SoundManager.Instance.Play("倒された");
                GManager.Instance.score = 0;
                GManager.Instance.Hscore = 0;
                PlayerPrefs.SetInt("HIGHSCORE", 0);
                GManager.Instance.pageNO = 0;
                GManager.Instance.howtoend();
            }
        }
    }
}

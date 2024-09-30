using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class HVShoot_on : MonoBehaviour, IPointerClickHandler
{
    private Image myImage;
    private Sprite mySprite;
    private Sprite mySprite2;
    // Start is called before the first frame update
    void Start()
    {
        myImage = GetComponent<Image>();
        mySprite = myImage.sprite;
        mySprite2 = GManager.Instance.HVshootButtom_sprite;
    }

    // Update is called once per frame
    void Update()
    {
        if (GManager.Instance.HVshoot_off)
        {
            myImage.sprite = mySprite;
            GManager.Instance.HVshoot_off = false;
        }
    }
    public void OnPointerClick(PointerEventData pointerData)
    {
        if (GManager.Instance.charge >= 10 && !GManager.Instance.HVshoot)
        {
            GManager.Instance.charge -= 10;
            myImage.sprite = mySprite2;
            GManager.Instance.HVshoot = true;
            SoundManager.Instance.Play("高速連射モード発動");
        }
    }
}

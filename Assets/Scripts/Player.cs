using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    public float ShootTimer = 0.0f;
    public float ShootApart = 1.0f;
    public float HVShootTimer;
    public GameObject Bullet;
    private SpriteRenderer myRenderer;
    private Sprite mySprite;
    [SerializeField]
    private Sprite[] mySprites = new Sprite[4];
    private float AnimTimer;
    // Start is called before the first frame update
    void Start()
    {
        myRenderer = GetComponent<SpriteRenderer>();
        mySprite = myRenderer.sprite;
    }

    // Update is called once per frame
    void Update()
    {
        if (GManager.Instance.GamePlay == 0)
        {
            this.transform.rotation = Quaternion.identity;
        }
        if (GManager.Instance.GamePlay == 1)
        {
            ShootTimer += Time.deltaTime;
            AnimTimer += Time.deltaTime;
            if (AnimTimer > 0.25f)
            {
                if (!GManager.Instance.HVshoot)
                {
                    myRenderer.sprite = mySprites[0];
                }
                if (GManager.Instance.HVshoot)
                {
                    myRenderer.sprite = mySprites[2];
                }
            }
            if (AnimTimer > 0.5f)
            {
                AnimTimer -= 0.5f;
                myRenderer.sprite = mySprites[1];
            }
        }

        if (ShootTimer > ShootApart)
        {
            Instantiate(Bullet, this.transform.localPosition + 0.6f * transform.up + 0.515f * transform.right, this.transform.localRotation);
            Instantiate(Bullet, this.transform.localPosition + 0.6f * transform.up - 0.515f * transform.right, this.transform.localRotation);
            ShootTimer -= ShootApart;
        }
        
        if (GManager.Instance.HVshoot)
        {
            ShootApart = 0.6f;
            HVShootTimer += Time.deltaTime;
            //myRenderer.sprite = GManager.Instance.HVshootPlayer_sprite;
            if (HVShootTimer > 6.0f)
            {
                GManager.Instance.HVshoot = false;
                GManager.Instance.HVshoot_off = true;
                //myRenderer.sprite = mySprite;
                ShootApart = 1.0f;
                HVShootTimer = 0.0f;
                ShootTimer = -1.0f;
                GManager.Instance.score += GManager.Instance.score_atHVS * GManager.Instance.hit_atHVS;
                GManager.Instance.score_atHVS = 0;
                GManager.Instance.hit_atHVS = 0;
            }
        }
    }
}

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
    public GameObject Bullet2;
    private SpriteRenderer myRenderer;
    private Sprite mySprite;
    [SerializeField]
    private Sprite[] mySprites = new Sprite[4];
    //private float AnimTimer;
    private bool respawn;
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
            myRenderer.color = Color.clear;
            myRenderer.sprite = mySprites[0];
            respawn = false;
            GManager.Instance.dameged_flag = false;
        }
        if (GManager.Instance.GamePlay == 1)
        {
            ShootTimer += Time.deltaTime;
            //AnimTimer += Time.deltaTime;
            if (!GManager.Instance.dameged_flag && !respawn)
            {
                //通常時、かつダメージを受けていないときは、自機のspriteは0
                if (!GManager.Instance.HVshoot)
                {
                    myRenderer.color = Color.white;
                    myRenderer.sprite = mySprites[0];
                }
                //高速発射時、かつダメージを受けていないときは、自機のspriteは1、発射前後のみ2
                if (GManager.Instance.HVshoot)
                {
                    if (ShootTimer > ShootApart - 0.15f)
                        myRenderer.sprite = mySprites[2];
                    else if (ShootTimer < 0.15f)
                        myRenderer.sprite = mySprites[2];
                    else
                        myRenderer.sprite = mySprites[1];
                }
            }
        }

        if (ShootTimer > ShootApart)
        {
            Instantiate(Bullet, this.transform.localPosition + 0.6f * transform.up + 0.515f * transform.right, this.transform.localRotation);
            Instantiate(Bullet2, this.transform.localPosition + 0.6f * transform.up - 0.515f * transform.right, this.transform.localRotation);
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
        if (GManager.Instance.dameged_flag && !respawn)
        {
            //ダメージ処理
            //ライフ減算
            GManager.Instance.life --;
            ShootTimer = -5.0f;
            HVShootTimer += 7.0f;
            //自機が爆発する
            myRenderer.sprite = mySprites[3];
            SoundManager.Instance.Play("倒された");
            if (GManager.Instance.life > 0)
            {
                //ライフ1以上なら続行
                respawn = true;
            }
            else
            {
                //0ならゲームオーバー画面
                GManager.Instance.dameged_flag = false;
                GManager.Instance.gameover();
            }
        }
        if(respawn)
        {
            if(ShootTimer > 0.0f)
            {
                GManager.Instance.del_enemys = false;
                //自機が復活
                myRenderer.sprite = mySprites[0];
                myRenderer.color = Color.white;
                respawn = false;
                GManager.Instance.dameged_flag = false;
            }
            else if (ShootTimer > -1.0f)
            {
                //自機の爆発跡を消す
                myRenderer.color = Color.clear;
                //敵がすべて消える
                GManager.Instance.del_enemys = true;
            }
        }
    }
}

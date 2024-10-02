using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    private int life_random;
    private int life;
    private int score;
    private float speed = 0.05f;

    int i = 0;
    int[] life_score = { 100, 200, 300, 400, 500, 600, 700, 850, 1000, 1500, 2000, 5000, 7500, 10000, 15000, 30000, 1000000000 };
    int[,] life_table = { 
        { 50, 90, 100, 100, 100 },//敵の硬さは、50%の確率で1、40%の確率で2、10%の確率で3。4以上は出ない。//現在得点が100未満のときに選択される。
        { 40, 85, 100, 100, 100 },//40:1,45:2,15:3//現在得点200未満
        { 35, 80, 100, 100, 100 },//35:1,45:2,20:3//現在得点300未満
        { 35, 75, 90, 100, 100 },//35:1,40:2,15:3,10:4//400
        { 35, 70, 85, 100, 100 },//35:1,35:2,15:3,15:4//500
        { 30, 60, 80, 100, 100 },//30:1,30:2,20:3,20:4//600
        { 30, 55, 75, 90, 100 },//30:1,25:2,20:3,15:4,10:5//700
        { 25, 50, 70, 85, 100 },//25:1,25:2,20:3,15:4,15:5//850
        { 20, 45, 65, 85, 100 },//20:1,25:2,20:3,20:4,15:5//1000
        { 20, 40, 65, 85, 100 },//20:1,20:2,25:3,20:4,15:5//1500
        { 20, 40, 60, 85, 100 },//20:1,20:2,20:3,25:4,15:5//2000
        { 20, 40, 60, 80, 100 },//すべて20%の確率/5000
        { 15, 30, 55, 80, 100 },//15:1,15:2,25:3,25:4,20:5
        { 10, 25, 45, 75, 100 },//10:1,15:2,20:3,30:4,25:5
        { 10, 25, 40, 70, 100 },//10:1,15:2,15:3,30:4,30:5
        { 10, 20, 35, 70, 100 },//10:1,10:2,15:3,35:4,30:5
        { 10, 20, 30, 65, 100 },//10:1,10:2,10:3,35:4,35:5
        { 0, 10, 30, 65, 100 },//0:1,10:2,20:3,35:4,35:5
        { 0, 10, 25, 60, 100 },//0:1,10:2,15:3,35:4,40:5
        { 0, 5, 15, 55, 100 },//0:1,5:2,10:3,40:4,45:5
        { 0, 5, 15, 50, 100 },//0:1,5:2,10:3,35:4,50:5
        { 0, 0, 10, 45, 100 },//0:1,0:2,10:3,35:4,55:5
        { 0, 0, 10, 40, 100 },//0:1,0:2,10:3,30:4,60:5
        { 0, 0, 5, 30, 100 },//0:1,0:2,5:3,25:4,70:5
        { 0, 0, 5, 20, 100 },//0:1,0:2,5:3,15:4,80:5
        { 0, 0, 0, 10, 100 },//0:1,0:2,0:3,10:4,90:5
        { 0, 0, 0, 0, 100 }//5しか出ない
    };

    private SpriteRenderer myRenderer;
    private BoxCollider2D myCollider;
    private GameObject kaboon;

    // Start is called before the first frame update
    void Start()
    {
        //原点を向くように角度を調整
        Vector3 eulerAngles = transform.eulerAngles; // ローカル変数に格納
        eulerAngles.z = Mathf.Atan2(this.transform.position.x * 1, this.transform.position.y * -1) * Mathf.Rad2Deg; // ローカル変数に格納した値を上書き
        transform.eulerAngles = eulerAngles; // ローカル変数を代入
        //敵の硬さを設定
        life_random = Random.Range(0, 100);//0～99までの乱数を生成
        for (int n = 0; GManager.Instance.score > life_score[i]; n++)
        {
            i++;//現在得点をもとに敵の硬さ確率テーブルを選択
        }
        life = 1;
        for (int n = 0; life_random > life_table[i, n]; n++)
        {
            life++;//乱数もとに敵の硬さを決定
        }
        //硬さをもとに撃破得点を設定
        if (life <= 2)
        {
            score = life * 10 - 5;
        }
        if (life >= 3)
        {
            score = life * 10;
        }
        //硬さをもとに外見を設定
        myRenderer = GetComponent<SpriteRenderer>();
        myRenderer.sprite = GManager.Instance.enemy_sprite[life-1];
        //硬さをもとに当たり判定を設定
        myCollider = GetComponent<BoxCollider2D>();
        if (life == 1)
        {
            myCollider.offset = new Vector2(0.0f, 0.25f);
            myCollider.size = new Vector2(0.9f, 0.5f);
        }
        if (life == 2)
        {
            myCollider.offset = new Vector2(0.0f, 0.26f);
            myCollider.size = new Vector2(1.1f, 0.85f);
        }
        if (life == 3)
        {
            myCollider.offset = new Vector2(0.0f, 0.23f);
            myCollider.size = new Vector2(1.5f, 1.25f);
        }
        if (life == 4)
        {
            myCollider.offset = new Vector2(0.0f, 0.35f);
            myCollider.size = new Vector2(1.7f, 1.7f);
        }
        if (life == 5)
        {
            myCollider.offset = new Vector2(0.0f, 0.35f);
            myCollider.size = new Vector2(3.0f, 1.4f);
        }
        //獲得得点をもとに加速
        speed += 0.0005f * GManager.Instance.score;
        speed = Mathf.Clamp(speed, 0.05f, 1.5f);
        kaboon = GManager.Instance.enemy_kaboon;
    }

    // Update is called once per frame
    void Update()
    {
        if (GManager.Instance.GamePlay == 1)
            this.transform.localPosition += transform.up * speed * Time.deltaTime;

        if (life <= 0)
        {
            GManager.Instance.score += score;
            GManager.Instance.charge ++;
            GManager.Instance.charge = Mathf.Clamp(GManager.Instance.charge, 0, 50);
            if(GManager.Instance.HVshoot)
            {
                GManager.Instance.score_atHVS += score;
                GManager.Instance.hit_atHVS ++;
            }
            SoundManager.Instance.Play("倒した");
            Instantiate(kaboon, this.transform.localPosition, this.transform.localRotation);
            Destroy(this.gameObject);
        }
        if (GManager.Instance.del_enemys)
        {
            Destroy(this.gameObject);
        }
        if (GManager.Instance.GamePlay == 0)
        {
            Destroy(this.gameObject);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Bullet"))
        {
            Destroy(collision.gameObject);
            life--;
        }
        if (collision.gameObject.CompareTag("Player"))
        {
            GManager.Instance.dameged_flag = true;
            Destroy(this.gameObject);
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    private int life;
    private int score;
    private float speed = 0.05f;

    private SpriteRenderer myRenderer;
    private BoxCollider2D myCollider;

    // Start is called before the first frame update
    void Start()
    {
        //原点を向くように角度を調整
        Vector3 eulerAngles = transform.eulerAngles; // ローカル変数に格納
        eulerAngles.z = Mathf.Atan2(this.transform.position.x * 1, this.transform.position.y * -1) * Mathf.Rad2Deg; // ローカル変数に格納した値を上書き
        transform.eulerAngles = eulerAngles; // ローカル変数を代入
        //敵の硬さを設定
        life = Random.Range(1, 6);
        //硬さをもとに得点を設定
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
            myCollider.offset = new Vector2(0.0f, 0.0f);
            myCollider.size = new Vector2(1.0f, 0.5f);
        }
        if (life == 2)
        {
            myCollider.offset = new Vector2(0.0f, -0.4f);
            myCollider.size = new Vector2(1.0f, 1.25f);
        }
        if (life == 3)
        {
            myCollider.offset = new Vector2(0.0f, -0.23f);
            myCollider.size = new Vector2(1.35f, 1.25f);
        }
        if (life == 4)
        {
            myCollider.offset = new Vector2(0.0f, -0.35f);
            myCollider.size = new Vector2(1.7f, 1.7f);
        }
        if (life == 5)
        {
            myCollider.offset = new Vector2(0.0f, -0.35f);
            myCollider.size = new Vector2(3.0f, 1.4f);
        }
        //獲得得点をもとに加速
        speed += 0.0005f * GManager.Instance.score;
        speed = Mathf.Clamp(speed, 0.05f, 1.5f);
    }

    // Update is called once per frame
    void Update()
    {
        if (GManager.Instance.GamePlay == 1)
            this.transform.localPosition += transform.up * speed * Time.deltaTime;

        if (life < 0)
        {
            GManager.Instance.score += score;
            GManager.Instance.charge ++;
            GManager.Instance.charge = Mathf.Clamp(GManager.Instance.charge, 0, 50);
            if(GManager.Instance.HVshoot)
            {
                GManager.Instance.score_atHVS += score;
                GManager.Instance.hit_atHVS ++;
            }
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
        if (collision.gameObject.CompareTag("player"))
        {
            GManager.Instance.dameged_flag = true;
            Destroy(this.gameObject);
        }
    }
}

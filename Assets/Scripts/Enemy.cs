using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    private int life;
    private int score;
    private float speed = 0.5f;

    private SpriteRenderer myRenderer;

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
        //獲得得点をもとに加速
        speed += 0.01f * GManager.Instance.score;
    }

    // Update is called once per frame
    void Update()
    {
        this.transform.localPosition += transform.up * speed * Time.deltaTime;

        if (life < 0)
        {
            GManager.Instance.score += score;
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
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public float ShootTimer = 0.0f;
    public float ShootApart = 1.0f;
    public float HVShootTimer;
    public GameObject Bullet;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (GManager.Instance.GamePlay == 1)
            ShootTimer += Time.deltaTime;

        if (ShootTimer > ShootApart)
        {
            Instantiate(Bullet, this.transform.localPosition + 0.6f * transform.up + 0.515f * transform.right, this.transform.localRotation);
            Instantiate(Bullet, this.transform.localPosition + 0.61f * transform.up - 0.515f * transform.right, this.transform.localRotation);
            ShootTimer -= ShootApart;
        }
        
        if (GManager.Instance.HVshoot)
        {
            ShootApart = 0.6f;
            HVShootTimer += Time.deltaTime;
            if (HVShootTimer > 6.0f)
            {
                GManager.Instance.HVshoot = false;
                ShootApart = 1.0f;
                HVShootTimer = 0.0f;
                ShootTimer = 0.0f;
                //●高速モード中に倒した敵の数×高速モード中に稼いだスコアが加算される。高速発射モード時、ゲームオーバーになったら、その時の倒し
            }
        }
    }
}

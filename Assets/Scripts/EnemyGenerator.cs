using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyGenerator : MonoBehaviour
{
    public GameObject Enemy;
    //public float EnemyTimer = 0.0f;//GManagerに移転
    private float EnemyApartBasic = 4.0f;//初期値
    [SerializeField]
    private float EnemyApart;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (GManager.Instance.GamePlay == 1)
            GManager.Instance.EnemyTimer += Time.deltaTime;
        else
            EnemyApart = EnemyApartBasic;

        if (GManager.Instance.EnemyTimer > EnemyApart)
        {
            float kakudo = Random.Range(0.0f, 360.0f);
            float kyori = Random.Range(10.0f, 14.0f);
            Instantiate(Enemy, new Vector3(Mathf.Cos(kakudo) * kyori, Mathf.Sin(kakudo) * kyori, 0.0f), Quaternion.identity);
            GManager.Instance.EnemyTimer -= EnemyApart;
            //獲得点数に応じてEnemyApartに補正。
            EnemyApart = Mathf.Clamp(EnemyApartBasic - GManager.Instance.score * 0.0008f, 1.5f, EnemyApartBasic);
        }
    }
}

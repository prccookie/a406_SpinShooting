using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyGenerator : MonoBehaviour
{
    public GameObject Enemy;
    public float EnemyTimer = 0.0f;
    public float EnemyApart = 5.0f;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (GManager.Instance.GamePlay == 1)
            EnemyTimer += Time.deltaTime;

        if (EnemyTimer > EnemyApart)
        {
            float kakudo = Random.Range(0.0f, 360.0f);
            float kyori = Random.Range(10.0f, 15.0f);
            Instantiate(Enemy, new Vector3(Mathf.Cos(kakudo) * kyori, Mathf.Sin(kakudo) * kyori, 0.0f), Quaternion.identity);
            EnemyTimer -= EnemyApart;
        }
        //獲得点数に応じてEnemyApartに補正。
    }
}

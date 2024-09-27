using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyKaboon : MonoBehaviour
{
    private float timer;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        this.transform.localScale = Vector3.one * Mathf.Cos(timer * Mathf.PI / 2);
        if (timer > 1.0f)
            Destroy(this.gameObject);
    }
}

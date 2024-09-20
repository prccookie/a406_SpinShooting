using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    private float speed = 2.5f;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        this.transform.localPosition += transform.up * speed * Time.deltaTime;
        if (this.transform.position.magnitude > 10)
            Destroy(this.gameObject);
    }
}

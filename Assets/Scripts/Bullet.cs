using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    private float speed = 10.5f;
    private SpriteRenderer myRenderer;
    // Start is called before the first frame update
    void Start()
    {
        SoundManager.Instance.Play("発射");
        if (GManager.Instance.HVshoot)
        {
            speed *= 1.5f;
            myRenderer = GetComponent<SpriteRenderer>();
            myRenderer.sprite = GManager.Instance.HVbullet_sprite;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (GManager.Instance.GamePlay == 1)
            this.transform.localPosition += transform.up * speed * Time.deltaTime;
        if (this.transform.position.magnitude > 30)
            Destroy(this.gameObject);
        if (GManager.Instance.GamePlay == 0)
        {
            Destroy(this.gameObject);
        }
    }
}

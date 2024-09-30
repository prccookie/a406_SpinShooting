using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicManager : SingletonMonoBehaviour<MusicManager>
{
    private bool _bgm = true;//trueのとき音が出る

    private GameObject[] bgm = new GameObject[3];
    private AudioSource audioSource = null;

    // Start is called before the first frame update
    void Start()
    {
        bgm[0] = transform.Find("BGM_Title").gameObject;
        bgm[1] = transform.Find("BGM_MainGame").gameObject;
        bgm[2] = transform.Find("BGM_GameOver").gameObject;
        audioSource = bgm[0].GetComponent<AudioSource>();
        if (_bgm)
            audioSource.Play();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void MusicChange(int n)
    {
        audioSource.Stop();
        audioSource = bgm[n].GetComponent<AudioSource>();
        if (_bgm)
            audioSource.Play();
    }
    public void MusicStop()
    {
        audioSource.Stop();
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GManager : SingletonMonoBehaviour<GManager>
{
    public int life;
    public int score;
    public int Hscore;
    public int charge;
    public int GamePlay = 1;//0:タイトル画面 1:プレイ中 2:ポーズ中 3:ゲームオーバー（リザルト画面）
    //public bool Pouse;//ポーズ中はon
    public bool HVshoot;//高速連射開始でon
    //public bool wall_right;
    public Sprite[] enemy_sprite = new Sprite[5];
    [System.NonSerialized]
    public GameObject button_left;
    public GameObject button_right;
    // Start is called before the first frame update
    void Start()
    {
        Application.targetFrameRate = 30; // 30fpsに設定
        Hscore = PlayerPrefs.GetInt("HIGHSCORE", 0);
    }

    // Update is called once per frame
    void Update()
    {

    }
}

using System.Collections;
using System.Collections.Generic;
using TMPro;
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
    public Sprite[] enemy_sprite = new Sprite[5];
    public Sprite HVbullet_sprite;
    [System.NonSerialized]
    public GameObject button_left;

    [SerializeField]
    private GameObject TextScore;
    [SerializeField]
    private GameObject TextLife;
    [SerializeField]
    private GameObject TextCharge;
    private TextMeshProUGUI TXScore;
    private TextMeshProUGUI TXLife;
    private TextMeshProUGUI TXCharge;
    //    private TextMeshProUGUI TXResult;

    // Start is called before the first frame update
    void Start()
    {
        Application.targetFrameRate = 30; // 30fpsに設定
        Hscore = PlayerPrefs.GetInt("HIGHSCORE", 0);

        TXScore = TextScore.GetComponent<TextMeshProUGUI>();
        TXLife = TextLife.GetComponent<TextMeshProUGUI>();
        TXCharge = TextCharge.GetComponent<TextMeshProUGUI>();
    }

    // Update is called once per frame
    void Update()
    {
        TXScore.text = string.Format("Score:{0:000000}", score);
        TXLife.text = string.Format("LIFE:{0}", life);
        TXCharge.text = string.Format("charges:{0}", charge/10);
        //TXScore.text = Mathf.Clamp(mode1 - score, 0, 100) + "";
        //TXTime2.text = string.Format("<color=#E6E6E600>0</color><size=7>{0}</size>", time002[1]);
        //TXResult.text = string.Format("{0}<color=#ECC37B00>{1}</color>", str1, str2);
    }
}

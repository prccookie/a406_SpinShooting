using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GManager : SingletonMonoBehaviour<GManager>
{
    public int life;
    public int score;
    public int Hscore;
    public int charge;
    //[System.NonSerialized]
    public int GamePlay = 0;//0:タイトル画面 1:プレイ中 2:ポーズ中 3:ゲームオーバー（リザルト画面）
    //public bool Pouse;//ポーズ中はon
    public bool HVshoot;//高速連射開始でon
    public bool HVshoot_off;//高速連射終了でon
    public int score_atHVS;//高速連射中の獲得点
    public int hit_atHVS;//高速連射中の撃破数

    public Sprite[] enemy_sprite = new Sprite[5];
    public Sprite HVbullet_sprite;
    public Sprite HVshootButtom_sprite;
    public Sprite HVshootPlayer_sprite;

    [SerializeField]
    private GameObject TextScore;
    [SerializeField]
    private GameObject TextLife;
    [SerializeField]
    private GameObject TextCharge;
    [SerializeField]
    private GameObject TextHiScore;
    [SerializeField]
    private GameObject TextScore_res;
    [SerializeField]
    private GameObject TextHiScore_res;
    private TextMeshProUGUI TXScore;
    private TextMeshProUGUI TXLife;
    private TextMeshProUGUI TXCharge;
    //    private TextMeshProUGUI TXResult;
    public Slider slider_charge;
    private TextMeshProUGUI TXHiScore;
    private TextMeshProUGUI TXScore_res;
    private TextMeshProUGUI TXHiScore_res;

    public GameObject TextScore2pos;//4:3用のTXScore位置
    private Vector2 PosScore;
    private Vector2 PosScore2;

    public GameObject canvus0;//GamePlay = 0 のときに 表示されるcanvus
    public GameObject canvus0_title;//GamePlay = 0 のときに 表示されるcanvus1
    public GameObject canvus0_howto;//GamePlay = 0 のときに 表示されるcanvus2
    public GameObject canvus0_reset;//GamePlay = 0 のときに 表示されるcanvus3
    public GameObject canvus1;//GamePlay = 1 のときに 表示されるcanvus
    public GameObject pause_board;
    public GameObject result_board;
    public GameObject gameover_logo;
    public GameObject enemy_kaboon;

    public float EnemyTimer = 0.0f;
    private bool replay_flag;
    private float ReplayTimer = 0.0f;
    public float GameoverTimer = 0.0f;

    //[System.NonSerialized]
    public bool dameged_flag;
    public bool gameover_flag;
    public bool del_enemys;

    [System.NonSerialized]
    public int pageNO;
    [System.NonSerialized]
    public float starttime;

    [System.NonSerialized]
    public int AdsCount = 0;//動画広告用カウント
    //[System.NonSerialized]
    //public bool Ads_Mobvie;//動画広告用boolカウント

    // Start is called before the first frame update
    void Start()
    {
        Application.targetFrameRate = 30; // 30fpsに設定
        Hscore = PlayerPrefs.GetInt("HIGHSCORE", 0);

        TXScore = TextScore.GetComponent<TextMeshProUGUI>();
        TXLife = TextLife.GetComponent<TextMeshProUGUI>();
        TXCharge = TextCharge.GetComponent<TextMeshProUGUI>();
        PosScore = TextScore.transform.position;
        PosScore2 = TextScore2pos.transform.position;
        TXHiScore = TextHiScore.GetComponent<TextMeshProUGUI>();
        TXScore_res = TextScore_res.GetComponent<TextMeshProUGUI>();
        TXHiScore_res = TextHiScore_res.GetComponent<TextMeshProUGUI>();

        canvus1.SetActive(false);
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
        TXHiScore.text = string.Format("{0:000000}", Hscore);
        TXScore_res.text = string.Format("      Score     :{0:000000}", score);
        TXHiScore_res.text = string.Format("HighScore:{0:000000}", Hscore);

        slider_charge.value = charge;

        if(1.0f * Screen.width/Screen.height > 1.5f)
        {
            TextScore.transform.position = PosScore;
        }
        else
        {
            TextScore.transform.position = PosScore2;
        }

        if (score > Hscore)
        {
            Hscore = score;
            PlayerPrefs.SetInt("HIGHSCORE", Hscore);
        }

        if(replay_flag)
        {
            ReplayTimer += Time.deltaTime;
            if (ReplayTimer > 0.1f)
            {
                replay_flag = false;
                ReplayTimer = 0;
                maingame();
            }
        }
        if (gameover_flag && GamePlay == 3)
        {
            gameover_logo.SetActive(true);
            GameoverTimer += Time.deltaTime;
            if(GameoverTimer > 2.0f)
            {
                gameover_logo.SetActive(false);
                result_board.SetActive(true);
                gameover_flag = false;
                GameoverTimer = 0.0f;
                MusicManager.Instance.MusicChange(2);
            }
        }
    }
    //タイトル画面でStartを選択したとき
    public void maingame()
    {
        life = 3;
        score = 0;
        charge = 0;
        HVshoot = false;
        HVshoot_off = true;
        score_atHVS = 0;
        hit_atHVS = 0;
        EnemyTimer = 25.0f;
        GameoverTimer = 0.0f;

        GamePlay = 1;
        Time.timeScale = 1.0f;
        canvus0.SetActive(false);
        canvus1.SetActive(true);
        pause_board.SetActive(false);
        result_board.SetActive(false);
        gameover_logo.SetActive(false);
        MusicManager.Instance.MusicChange(1);
    }
    //タイトル画面で遊び方を選択したとき
    public void howto()
    {
        canvus0_howto.SetActive(true);
        canvus0_title.SetActive(false);
    }
    //遊び方画面で戻るを選択したとき
    public void howtoend()
    {
        canvus0_title.SetActive(true);
        canvus0_howto.SetActive(false);
        canvus0_reset.SetActive(false);
    }
    //ゲーム画面でポーズを選択したとき
    public void pause()
    {
        SoundManager.Instance.Play("ポーズ");
        pause_board.SetActive(true);
        GamePlay = 2;
        Time.timeScale = 0.0f;
    }
    //ポーズ画面でReturnToGameを選択したとき
    public void pause_off()
    {
        GamePlay = 1;
        Time.timeScale = 1.0f;
        SoundManager.Instance.Play("ボタン");
        pause_board.SetActive(false);
    }
    //ポーズ画面でReturnToTitleを選択したとき
    public void returntitle()
    {
        life = 3;
        score = 0;
        charge = 0;
        HVshoot = false;
        HVshoot_off = true;
        score_atHVS = 0;
        hit_atHVS = 0;
        EnemyTimer = 0.0f;

        GamePlay = 0;
        Time.timeScale = 1.0f;
        canvus0.SetActive(true);
        canvus1.SetActive(false);
        MusicManager.Instance.MusicChange(0);
    }
    //ポーズ画面でReplayを選択したとき
    public void replay()
    {
        Time.timeScale = 1.0f;
        GamePlay = 0;
        canvus1.SetActive(false);
        replay_flag = true;
        MusicManager.Instance.MusicChange(1);
    }
    //life=0になったとき
    public void gameover()
    {
        AdsCount++;
        GamePlay = 3;
        gameover_flag = true;
        MusicManager.Instance.MusicStop();
    }
    //タイトル画面で記録消去を選択したとき
    public void scorereset()
    {
        canvus0_reset.SetActive(true);
        canvus0_title.SetActive(false);
    }
}

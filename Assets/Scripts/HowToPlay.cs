using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HowToPlay : MonoBehaviour
{
    [SerializeField]
    private GameObject TextHowto;
    private TextMeshProUGUI TXHowto;

    private string[] str = new string[3];

    [SerializeField]
    private GameObject SHIORI;
    private Vector2 ShioriPos;
    private RectTransform ShioriRect;

    [SerializeField]
    private GameObject DownButton;
    [SerializeField]
    private GameObject UpButton;

    [SerializeField]
    private GameObject[] HowtoObj = new GameObject[3];
    [SerializeField]
    private Slider slider_charge;
    [SerializeField]
    private GameObject[] HowtoBar = new GameObject[5];
    [SerializeField]
    //private GameObject TextCharge;
    private TextMeshProUGUI TXCharge;

    // Start is called before the first frame update
    private void Awake()
    {
        ShioriRect = SHIORI.GetComponent<RectTransform>();
        TXHowto = TextHowto.GetComponent<TextMeshProUGUI>();
    }
    void Start()
    {
        str[0] = "戦闘機に向かって敵がぶつかってきます。\n戦闘機は弾を自動発射するので、戦闘機をドラッグでくるくる回して敵へ狙いを向けましょう。";
        str[1] = "敵を10機倒すごとに連続発射モードを5回までストックできます。ストックがあるときに右下の「発射」ボタンを押すと6秒間だけ連続発射モードになります。\n連続発射モードが終わると倒した敵の数に応じて得点が更に加算されます。";
        str[2] = "敵は、弾を一発当てれば壊れるもの、数回当てないと壊れないものがあります。得点で敵の速度、数がアップします。";
        ShioriPos = ShioriRect.localPosition;
    }

    // Update is called once per frame
    void Update()
    {
        if (GManager.Instance.GamePlay == 0)
        {
            //説明用自機は常に回転
            HowtoObj[0].transform.eulerAngles = new Vector3(0,0,360*Mathf.Sin(Time.time - GManager.Instance.starttime));
            //説明用ゲージは常に増加
            slider_charge.value = Mathf.Clamp(-5 + ((Time.time - GManager.Instance.starttime) * 10 % 60), 0,50);
            //slider_charge.value/10番目以下のゲージをtrue、それ以上はfalse
            for (int i = 0; i < 5; i++)
            {
                if (slider_charge.value < (i+1)*10)
                    HowtoBar[i].SetActive(false);
                else
                    HowtoBar[i].SetActive(true);
            }
            TXCharge.text = string.Format("charges:{0}", (int)slider_charge.value / 10);
            //説明内容をpageNO番目の記述に変更
            TXHowto.text = str[GManager.Instance.pageNO];
            //SHIORIをpageNO番目の位置に移動
            ShioriRect.localPosition = ShioriPos + GManager.Instance.pageNO * new Vector2(50, 0);
            //HowtoObjをpageNO番目のみ表示
            for (int i2 = 0; i2 < 3; i2++)
            {
                if (GManager.Instance.pageNO == i2)
                    HowtoObj[i2].SetActive(true);
                else
                    HowtoObj[i2].SetActive(false);
            }
            if (GManager.Instance.pageNO == 0)
            {
                DownButton.SetActive(false);
                UpButton.SetActive(true);
            }
            else if (GManager.Instance.pageNO == 2)
            {
                UpButton.SetActive(false);
                DownButton.SetActive(true);
            }
            else
            {
                DownButton.SetActive(true);
                UpButton.SetActive(true);
            }
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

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
    // Start is called before the first frame update
    private void Awake()
    {
        ShioriRect = SHIORI.GetComponent<RectTransform>();
        TXHowto = TextHowto.GetComponent<TextMeshProUGUI>();
    }
    void Start()
    {
        str[0] = "戦闘機に向かって敵がぶつかってきます。\n戦闘機は弾を自動発射するので、戦闘機をくるくる回して敵へ狙いを向けましょう。";
        str[1] = "敵を10機倒すごとに連続発射モードを5回までストックできます。ストックがあるときに右下の「発射」ボタンを押すと6秒間だけ連続発射モードになります。連続発射モードが終わると倒した敵の数に応じて得点が加算されます。";
        str[2] = "敵は、弾を一発当てれば壊れるもの、数回当てないと壊れないものがあります。得点で敵の速度、数がアップします。";
        ShioriPos = ShioriRect.localPosition;
    }

    // Update is called once per frame
    void Update()
    {
        if (GManager.Instance.GamePlay == 0)
        {
            //説明内容をpageNO番目の記述に変更
            TXHowto.text = str[GManager.Instance.pageNO];
            //SHIORIをpageNO番目の位置に移動
            ShioriRect.localPosition = ShioriPos + GManager.Instance.pageNO * new Vector2(50, 0);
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

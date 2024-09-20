using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.PlayerSettings;

public class PlayerRot : MonoBehaviour
{
    private Vector3 previousPos, currentPos;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // スワイプによる移動処理
        if (Input.GetMouseButtonDown(0))
        {
            previousPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        }
        if (Input.GetMouseButton(0))
        {
            // スワイプによる移動距離を取得
            currentPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            float diffRotation = (Mathf.Atan2(currentPos.y, currentPos.x) * Mathf.Rad2Deg - Mathf.Atan2(previousPos.y, previousPos.x) * Mathf.Rad2Deg);

            Vector3 eulerAngles = transform.eulerAngles; // ローカル変数に格納
            eulerAngles.z += diffRotation; // ローカル変数に格納した値を上書き
            transform.eulerAngles = eulerAngles; // ローカル変数を代入

            // タップ位置を更新
            previousPos = currentPos;
        }
    }
}

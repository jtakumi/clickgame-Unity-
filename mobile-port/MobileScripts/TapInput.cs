// スマホ対応のための共通タップ入力ヘルパー。
// スマホでは「指を離した瞬間」、PC/エディタでは「マウスボタンを離した瞬間」を
// 同じ API で検出できるようにする。
using UnityEngine;

public static class TapInput
{
    // タップ(またはクリック)が離された瞬間に true を返し、その画面座標を返す。
    public static bool GetTapUp(out Vector3 position)
    {
        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i);
            if (touch.phase == TouchPhase.Ended)
            {
                position = touch.position;
                return true;
            }
        }

        // タッチが無い環境(エディタ・PC)ではマウスにフォールバック
        if (Input.touchCount == 0 && Input.GetMouseButtonUp(0))
        {
            position = Input.mousePosition;
            return true;
        }

        position = Vector3.zero;
        return false;
    }
}

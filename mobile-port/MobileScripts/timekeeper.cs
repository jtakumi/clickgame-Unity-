// スマホ対応版 timekeeper。ロジックは元コードと同じ。
// (カウントダウンは入力に依存しないため、変更はタイマー停止後の
//  マイナス値継続を防ぐ Clamp のみ)
using UnityEngine;
using UnityEngine.UI;

public class timekeeper : MonoBehaviour
{
    public Text timerText;
    public float totalTime = 15f; // 元ビルドのシーン設定値は 15 秒 (docs/GAME_SPEC.md)
    public int seconds;

    void Update()
    {
        totalTime -= Time.deltaTime;
        if (totalTime < 0f)
        {
            totalTime = 0f;
        }
        seconds = (int)totalTime;
        timerText.text = "残り時間" + seconds.ToString();
        if (seconds <= 0)
        {
            timerText.text = "終了";
        }
    }
}

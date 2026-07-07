// Managed/Assembly-CSharp.dll から復元したソースコード(逆コンパイル)。
// 残り時間をカウントダウンして UI テキストに表示する。
// totalTime の初期値はインスペクタ(シーン側)で 15.0 に設定されている
// (docs/GAME_SPEC.md 参照)。
using UnityEngine;
using UnityEngine.UI;

public class timekeeper : MonoBehaviour
{
    public Text timerText;
    public float totalTime;
    public int seconds;

    void Start()
    {
    }

    void Update()
    {
        totalTime -= Time.deltaTime;
        seconds = (int)totalTime;
        timerText.text = "残り時間" + seconds.ToString();
        if (seconds <= 0)
        {
            timerText.text = "終了";
        }
    }
}

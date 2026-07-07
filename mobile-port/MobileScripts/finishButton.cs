// スマホ対応版 finishButton。
// 元コードの Input.GetMouseButtonUp(0) チェックは削除
// (uGUI ボタンの onClick はタップを離した時点で呼ばれるので不要。
//  むしろタッチ環境では false になって終了できないことがある)。
// iOS では Application.Quit が非推奨のためスタート画面に戻す。
using UnityEngine;
using UnityEngine.SceneManagement;

public class finishButton : MonoBehaviour
{
    public void GameEnd()
    {
#if UNITY_IOS
        SceneManager.LoadScene("クリックボールスタート画面");
#else
        Application.Quit();
#endif
    }
}

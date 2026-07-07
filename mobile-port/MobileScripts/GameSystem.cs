// スマホ対応版 GameSystem。
// iOS ではアプリの自主終了(Application.Quit)が Apple のガイドラインで
// 非推奨のため、GameEnd はスタート画面へ戻す動作に置き換えている。
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSystem : MonoBehaviour
{
    public void GameStart()
    {
        SceneManager.LoadScene("練習");
    }

    public void GameEnd()
    {
#if UNITY_IOS
        SceneManager.LoadScene("クリックボールスタート画面");
#else
        Application.Quit();
#endif
    }
}

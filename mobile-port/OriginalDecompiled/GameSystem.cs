// Managed/Assembly-CSharp.dll から復元したソースコード(逆コンパイル)。
// スタート画面のボタンから呼ばれるシーン遷移・終了処理。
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
        Application.Quit();
    }
}

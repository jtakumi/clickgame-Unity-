// Managed/Assembly-CSharp.dll から復元したソースコード(逆コンパイル)。
// ゲーム画面からスタート画面(シーン「クリックボールスタート画面」)へ戻る。
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameFinish : MonoBehaviour
{
    public void GameEnd()
    {
        SceneManager.LoadScene("クリックボールスタート画面");
    }
}

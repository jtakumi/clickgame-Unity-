// GameFinish は uGUI ボタンの onClick から呼ばれるシーン遷移のみで、
// タッチでもそのまま動くため元コードのまま。
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameFinish : MonoBehaviour
{
    public void GameEnd()
    {
        SceneManager.LoadScene("クリックボールスタート画面");
    }
}

// Managed/Assembly-CSharp.dll から復元したソースコード(逆コンパイル)。
// クリックを離した瞬間にアプリを終了する。
using UnityEngine;

public class finishButton : MonoBehaviour
{
    public void GameEnd()
    {
        if (Input.GetMouseButtonUp(0))
        {
            Application.Quit();
        }
    }
}

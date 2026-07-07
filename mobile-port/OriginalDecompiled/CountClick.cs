// Managed/Assembly-CSharp.dll から復元したソースコード(逆コンパイル)。
// クリック(マウスボタンを離した瞬間)を数えて UI テキストに表示する。
using UnityEngine;
using UnityEngine.UI;

public class CountClick : MonoBehaviour
{
    public Text countText;
    public int count;

    void Start()
    {
    }

    void Update()
    {
        if (Input.GetMouseButtonUp(0))
        {
            count += 1;
            countText.text = "クリック回数" + count.ToString();
        }
    }
}

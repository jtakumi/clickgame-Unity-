// スマホ対応版 CountClick。
// 元コードの Input.GetMouseButtonUp(0) はタッチでも一応動くが、
// マルチタッチや端末差異に強いタッチ入力対応にした。
using UnityEngine;
using UnityEngine.UI;

public class CountClick : MonoBehaviour
{
    public Text countText;
    public int count;

    void Update()
    {
        Vector3 tapPosition;
        if (TapInput.GetTapUp(out tapPosition))
        {
            count += 1;
            countText.text = "クリック回数" + count.ToString();
        }
    }
}

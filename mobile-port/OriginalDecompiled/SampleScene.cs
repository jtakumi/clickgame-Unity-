// Managed/Assembly-CSharp.dll から復元したソースコード(逆コンパイル)。
// これはサードパーティ製の日本語フォントアセット
// (FutureCartographer.U3DJapaneseFont)のデモスクリプトで、
// このゲームのロジックとは無関係(docs/GAME_SPEC.md 6.9 参照)。
// ボタンのクリック処理は空。移植の際は再現不要。
using UnityEngine;

namespace FutureCartographer.U3DJapaneseFont.Demo
{
    public class SampleScene : MonoBehaviour
    {
        public GUISkin customSkin;
        public int buttonW = 200;
        public int buttonH = 48;
        public int buttonT = 60;

        void OnGUI()
        {
            int x = Screen.width / 2 - buttonW / 2;
            int y = (Screen.height - buttonT * 3) / 2;
            GUI.skin = customSkin;
            if (GUI.Button(new Rect(x, y + buttonT * 0, buttonW, buttonH), "最初から始める"))
            {
            }
            if (GUI.Button(new Rect(x, y + buttonT * 1, buttonW, buttonH), "続きから"))
            {
            }
            if (GUI.Button(new Rect(x, y + buttonT * 2, buttonW, buttonH), "環境設定"))
            {
            }
        }

        void Update()
        {
            transform.Rotate(0f, 10f * Time.deltaTime, 0f);
        }
    }
}

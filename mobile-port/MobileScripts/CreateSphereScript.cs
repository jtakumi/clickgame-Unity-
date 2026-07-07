// スマホ対応版 CreateSphereScript。
// タップした画面位置(カメラから 5 ユニット先)に球のプレハブを生成する。
using UnityEngine;

public class CreateSphereScript : MonoBehaviour
{
    public GameObject prefab;
    private Vector3 tapPosition;

    void Update()
    {
        if (TapInput.GetTapUp(out tapPosition))
        {
            tapPosition.z = 5f;
            Instantiate(prefab, Camera.main.ScreenToWorldPoint(tapPosition), prefab.transform.rotation);
        }
    }
}

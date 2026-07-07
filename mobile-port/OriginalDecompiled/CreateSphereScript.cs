// Managed/Assembly-CSharp.dll から復元したソースコード(逆コンパイル)。
// クリックした画面位置(カメラから 5 ユニット先)にプレハブの球を生成する。
using UnityEngine;

public class CreateSphereScript : MonoBehaviour
{
    public GameObject prefab;
    private Vector3 mousePosition;

    void Update()
    {
        if (Input.GetMouseButtonUp(0))
        {
            mousePosition = Input.mousePosition;
            mousePosition.z = 5f;
            Instantiate(prefab, Camera.main.ScreenToWorldPoint(mousePosition), prefab.transform.rotation);
        }
    }
}

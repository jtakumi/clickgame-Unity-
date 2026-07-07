// Managed/Assembly-CSharp.dll から復元したソースコード(逆コンパイル)。
// "Sphere" という名前のオブジェクトが衝突してきたら、
// 自分のマテリアルの色を赤に変える(床などに付けるスクリプト)。
using UnityEngine;

public class CollisionEnterScript : MonoBehaviour
{
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == "Sphere")
        {
            GetComponent<Renderer>().material.color = Color.red;
        }
    }
}

// CollisionEnterScript は入力に依存しないため元コードのまま。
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

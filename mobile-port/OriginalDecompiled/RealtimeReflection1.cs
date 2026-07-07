// Managed/Assembly-CSharp.dll から復元したソースコード(逆コンパイル)。
// リフレクションプローブをカメラ位置(Z 反転)に追従させて毎フレーム描画する。
using UnityEngine;

public class RealtimeReflection1 : MonoBehaviour
{
    private ReflectionProbe probe;

    void Awake()
    {
        probe = GetComponent<ReflectionProbe>();
    }

    void Update()
    {
        probe.transform.position = new Vector3(
            Camera.main.transform.position.x,
            Camera.main.transform.position.y,
            -Camera.main.transform.position.z);
        probe.RenderProbe();
    }
}

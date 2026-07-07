// スマホ対応版 RealtimeReflection。
// 毎フレームのリアルタイム反射はスマホ GPU に負荷が大きいため、
// 更新間隔を間引けるようにした(デフォルト 0.1 秒ごと)。
using UnityEngine;

public class RealtimeReflection : MonoBehaviour
{
    public float updateInterval = 0.1f; // 0 にすると毎フレーム更新(元の動作)
    private ReflectionProbe probe;
    private float nextUpdate;

    void Awake()
    {
        probe = GetComponent<ReflectionProbe>();
    }

    void Update()
    {
        if (Time.time < nextUpdate)
        {
            return;
        }
        nextUpdate = Time.time + updateInterval;

        probe.transform.position = new Vector3(
            Camera.main.transform.position.x,
            -Camera.main.transform.position.y,
            Camera.main.transform.position.z);
        probe.RenderProbe();
    }
}

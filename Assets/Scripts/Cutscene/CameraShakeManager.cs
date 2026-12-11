using UnityEngine;
using Unity.Cinemachine;
public class CameraShakeManager : MonoBehaviour
{
    public static CameraShakeManager Instance;
    float shakeForce = 30f;
    private void Awake()
    {
        Instance = this;
    }

    public void CameraShake(CinemachineImpulseSource _impulseSource)
    {
        _impulseSource.GenerateImpulseWithForce(shakeForce);
    }
}

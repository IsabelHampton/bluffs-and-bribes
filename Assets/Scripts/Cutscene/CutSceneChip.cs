using DG.Tweening;
using System.Collections;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;

public class CutSceneChip : MonoBehaviour
{
    [Header("Position Properties")]
    Vector3 startPos;
    public bool isFromLeft;
    float maxVerticalOffSet = 50;

    float minHorizontalOffSet = 2000;
    float maxHorizontalOffSet = 3000;
    Vector3 startOffset;


    [Header("Animation Properties")]
    bool animStarted;
    float animDuration = 0.5f;

    [Header("References")]
    private CinemachineImpulseSource impulseSource;
    CinemachineCamera camera;
    private void Awake()
    {
        impulseSource = GetComponent<CinemachineImpulseSource>();
        camera = FindFirstObjectByType<CinemachineCamera>();
    }
    private void Start()
    { 
        startPos = transform.position;
        if (isFromLeft)
            startOffset = new Vector2(Random.Range(-maxHorizontalOffSet, -minHorizontalOffSet), Random.Range(-maxVerticalOffSet, maxVerticalOffSet));
        else
            startOffset = new Vector2(Random.Range(minHorizontalOffSet, maxHorizontalOffSet), Random.Range(-maxVerticalOffSet, maxVerticalOffSet));

        transform.position += startOffset; // Put chip where should start from offscreen for animation
    }

    private void Update()
    {
        if (animStarted)
            return;

        if (camera.transform.position.y <= transform.position.y + 500 && CameraShakeManager.Instance != null)
        {
            StartCoroutine(StartAnimation());
        }

    }
    private IEnumerator StartAnimation()
    {
        animStarted = true;

        Tween tween = transform.DOBlendableMoveBy(startPos - transform.position, animDuration)
            .SetEase(Ease.OutExpo);

        yield return tween.WaitForCompletion();

        if(impulseSource.enabled)
            CameraShakeManager.Instance.CameraShake(impulseSource);
    }
}

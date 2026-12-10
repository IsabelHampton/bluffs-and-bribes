using UnityEngine;

public class CutSceneChip : MonoBehaviour
{
    float startTime;
    public float animDelay;
    bool animStarted;
    private void Start()
    {
        startTime = Time.time;
    }

    private void Update()
    {
        if (animStarted)
            return;


    }
}

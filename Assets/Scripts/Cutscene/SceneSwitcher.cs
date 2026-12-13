using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneSwitcher : MonoBehaviour
{
    float startTime;
    float lifeTime = 6.5f;
    const string sceneName = "SampleScene";
    void Start()
    {
        startTime = Time.time;
    }

    void Update()
    {
        if (Time.time - startTime >= lifeTime) 
        { 
            SceneManager.LoadScene(sceneName);
        }

    }
}

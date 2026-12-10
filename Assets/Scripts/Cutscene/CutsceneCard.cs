using UnityEngine;

public class CutsceneCard : MonoBehaviour
{
    float speed = 50;
    [SerializeField] public bool isRight;
    
    void Start()
    {
        if (!isRight)
            speed *= -1;
    }
    // Update is called once per frame
    void Update()
    {
        transform.position += new Vector3(speed * Time.deltaTime, 0, 0);
    }
}

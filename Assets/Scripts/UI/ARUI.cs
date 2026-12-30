using UnityEngine;
using UnityEngine.UI;

public class ARUI : MonoBehaviour
{
    //public ARUI Instance;

    public Button ARModeButton;

    void Awake()
    {
        //Instance = this;
        GameManager.OnGameStateChanged += GameManagerOnStateChanged;
    }
    private void OnDestroy()
    {
        GameManager.OnGameStateChanged -= GameManagerOnStateChanged;
    }
    private void GameManagerOnStateChanged(GameState _state)
    {
        // TO DO: Add more conditions
        if (TutorialManager.Instance.isInTutorial)
            ARModeButton.interactable = false;
        else 
            ARModeButton.interactable = true;
    }
}

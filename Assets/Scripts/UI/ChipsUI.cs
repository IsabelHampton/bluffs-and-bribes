using System;
using UnityEngine;
using TMPro;
using System.Collections;

public class ChipsUI : MonoBehaviour
{
    public static ChipsUI Instance;

    public TMP_Text playerChipsDisplay;
    public TMP_Text e1ChipsDisplay;
    public TMP_Text e2ChipsDisplay;
    public TMP_Text e3ChipsDisplay;
    public TMP_Text potChipsDisplay;

    float displayUpdateDelay = 0.05f;
    void Awake()
    {
        Instance = this;
        GameManager.OnGameStateChanged += GameManagerOnStateChanged;
    }
    private void OnDestroy()
    {
        GameManager.OnGameStateChanged -= GameManagerOnStateChanged;
    }
    private void GameManagerOnStateChanged(GameState _state)
    {
        switch (GameManager.Instance.State)
        {
            case GameState.BRIBE:
                UpdateElements();
                break;
            case GameState.PLAYER_TURN:
                UpdateElements();
                break;
            case GameState.OPPONENT1_TURN:
                UpdateElements();
                break;
            case GameState.OPPONENT2_TURN:
                UpdateElements();
                break;
            case GameState.OPPONENT3_TURN:
                UpdateElements();
                break;
            case GameState.REVEAL:
                UpdateElements();
                break;
            case GameState.END_ROUND:
                UpdateElements();
                break;
            default:
                break;
        }
    }
    public void UpdateElements()
    {
        playerChipsDisplay.text = Convert.ToString(BetManager.Instance.chips[(int)PlayerOrder.PLAYER]);
        e1ChipsDisplay.text = Convert.ToString(BetManager.Instance.chips[(int)PlayerOrder.OPPONENT1]);
        e2ChipsDisplay.text = Convert.ToString(BetManager.Instance.chips[(int)PlayerOrder.OPPONENT2]);
        e3ChipsDisplay.text = Convert.ToString(BetManager.Instance.chips[(int)PlayerOrder.OPPONENT3]);
        potChipsDisplay.text = Convert.ToString(BetManager.Instance.pot);

        /*StartCoroutine(GradualChangeValueDisplay(playerChipsDisplay, BetManager.Instance.chips[(int)PlayerOrder.PLAYER]));
        StartCoroutine(GradualChangeValueDisplay(e1ChipsDisplay, BetManager.Instance.chips[(int)PlayerOrder.OPPONENT1]));
        StartCoroutine(GradualChangeValueDisplay(e2ChipsDisplay, BetManager.Instance.chips[(int)PlayerOrder.OPPONENT2]));
        StartCoroutine(GradualChangeValueDisplay(e3ChipsDisplay, BetManager.Instance.chips[(int)PlayerOrder.OPPONENT3]));
        StartCoroutine(GradualChangeValueDisplay(potChipsDisplay, BetManager.Instance.pot));*/
    }
    /*public IEnumerator GradualChangeValueDisplay(TMP_Text _display, int _targetValue)
    {
        int displayValue = Convert.ToInt32(_display.text);
        int valueDiff = _targetValue - displayValue;
        int increment = valueDiff / Mathf.Abs(valueDiff); // get if increment or decrement
        while (displayValue != _targetValue)
        {
            _display.text = Convert.ToString(displayValue + increment);
            yield return new WaitForSeconds(displayUpdateDelay);
        }
        yield return null;
    }*/
}

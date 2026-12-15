using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameUI : MonoBehaviour
{
    [SerializeField] private AnimationsSettings animationsSettings;
    [SerializeField] private Animator gameOverUiAnimator;
    [SerializeField] private TextMeshProUGUI gameOverText;
    private bool _isWhitesTurn;
    
    public void Rematch() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    
    public void Menu() => SceneManager.LoadScene("Menu");

    public void Resign() => Events.RaiseOnGameOver(LevelOptions.Instance.IsBotGame? (LevelOptions.Instance.BotIsWhite? "White Won" : "Black Won") : (_isWhitesTurn? "Black Won" : "White Won"));

    private void OnEnable()
    {
        Events.OnGameOver += HandleGameOver;
        Events.OnTurnChanged += HandleOnTurnChanged;
    }

    private void OnDisable()
    {
        Events.OnGameOver -= HandleGameOver;
        Events.OnTurnChanged -= HandleOnTurnChanged;
    }

    private void HandleOnTurnChanged(bool isWhitesTurn) => _isWhitesTurn = isWhitesTurn;

    private void HandleGameOver(string message) => StartCoroutine(GameOverRoutine(message));

    private IEnumerator GameOverRoutine(string message)
    {
        yield return new WaitForSeconds(animationsSettings.coolDownBeforeGameOverPopup);
        gameOverText.text = message;
        gameOverUiAnimator.SetTrigger("Open");
    }
}

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Menu : MonoBehaviour
{
    [SerializeField] private Toggle blackToggle;
    [SerializeField] private Toggle whiteToggle;
    private bool _botIsWhite;
    
    public void PlayWithBot(int difficulty) => SetOptionsAndLoad(true, difficulty, _botIsWhite);

    public void PlayWithFriend() => SetOptionsAndLoad(false, 0, false);

    private void SetOptionsAndLoad(bool isBotGame, int difficulty, bool botIsWhite)
    {
        LevelOptions.Instance.SetLevelOptions(isBotGame, difficulty, botIsWhite);
        SceneManager.LoadScene("Game");
    }

    public void SetPlayerIsBlack(bool playerIsBlack) =>
        _botIsWhite = playerIsBlack;
}
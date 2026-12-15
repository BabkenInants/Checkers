using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    public void PlayWithBot(int difficulty) => SetOptionsAndLoad(true, difficulty);

    public void PlayWithFriend() => SetOptionsAndLoad(false, 0);

    private void SetOptionsAndLoad(bool isBotGame, int difficulty)
    {
        LevelOptions.Instance.SetLevelOptions(isBotGame, difficulty);
        SceneManager.LoadScene("Game");
    }
}
using UnityEngine;

public class LevelOptions : MonoBehaviour
{
    public static LevelOptions Instance;
    public bool IsBotGame {get; private set;}
    public int BotDifficulty {get; private set;}
    public bool BotIsWhite { get; private set; }
    public BotSettings CurrentBotSetting { get; private set; }
    [SerializeField] private BotSettings[] botSettings;

    public void SetLevelOptions(bool isBotGame, int botDifficulty, bool botIsWhite)
    {
        IsBotGame = isBotGame;
        BotDifficulty = botDifficulty;
        BotIsWhite = botIsWhite;
        if(botSettings[botDifficulty] == null) Debug.LogError($"{botDifficulty} bot difficulty settings are missing");
        else CurrentBotSetting = botSettings[botDifficulty];
    }
    
    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
        DontDestroyOnLoad(gameObject);
    }
    
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetInstance() => Instance = null;
}
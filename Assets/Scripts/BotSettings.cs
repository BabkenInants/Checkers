using UnityEngine;

[CreateAssetMenu(menuName = "Settings/Bot Settings", fileName = "Bot Settings")]
public class BotSettings : ScriptableObject
{
    public int manValue = 1;
    public int queenValue = 30;
    public int rowMultiplier = 2;
    public int winScore = 100000;
    public int depth = 5;
}
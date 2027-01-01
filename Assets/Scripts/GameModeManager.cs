using UnityEngine;

public class GameModeManager : MonoBehaviour
{
    [Header("Player 1 (Manual in both modes)")]
    public PlayerController player1Controller;
    public SimpleBotAI player1BotAI;

    [Header("Player 2 (AI in Single, Manual in Two)")]
    public PlayerController player2Controller;
    public SimpleBotAI player2BotAI;

    private void Start()
    {
        bool isTwoPlayers = GameSessionData.SelectedMode == GameSessionData.GameMode.TwoPlayers;

        // Player 1 همیشه دستی
        if (player1Controller != null) player1Controller.enabled = true;
        if (player1BotAI != null) player1BotAI.enabled = false;

        // Player 2 در دونفره دستی و در تک‌نفره AI
        if (player2Controller != null) player2Controller.enabled = isTwoPlayers;
        if (player2BotAI != null) player2BotAI.enabled = !isTwoPlayers;
    }
}
public static class GameSessionData
{
    public enum GameMode
    {
        SinglePlayer,
        TwoPlayers
    }

    public static GameMode SelectedMode = GameMode.SinglePlayer;
    public static int Player1SkinIndex = 0;
    public static int Player2SkinIndex = 1;
    public static int StadiumIndex = 0;
    public static float MasterVolume = 1f;
}
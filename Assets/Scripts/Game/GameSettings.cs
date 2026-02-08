public static class GameSettings
{
    public static bool HasSelectedDifficulty { get; private set; }
    public static AiDifficulty SelectedDifficulty { get; private set; } = AiDifficulty.Medium;

    public static void SetDifficulty(AiDifficulty difficulty)
    {
        SelectedDifficulty = difficulty;
        HasSelectedDifficulty = true;
    }
}

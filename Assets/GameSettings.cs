// Holds the chosen difficulty and character between scenes.

public static class GameSettings
{
    // 1 = Easy, 2 = Hard. Set by the start menu, read by the pipe spawner.
    public static int level = 1;

    // PHASE 2: index of the character picked in the shop (0 = Tiger).
    public static int selectedCharacter = 0;
}
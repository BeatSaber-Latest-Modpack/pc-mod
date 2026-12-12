namespace ScoreSaber.Core.Gameplay {
    internal static class GameModes {
#if BEAT_SABER_1_29_0 || BEAT_SABER_1_37_1 || BEAT_SABER_1_38_0 || BEAT_SABER_1_40_0 || BEAT_SABER_1_42_0
        internal const string Solo = "Solo";
        internal const string Replay = "Replay";

        internal static string Name(string gameMode) => gameMode;
#else
        internal const GameMode Solo = GameMode.Solo;
        // GameMode has no replay value; Practice keeps other mods from treating playback as a real play
        internal const GameMode Replay = GameMode.Practice;

        internal static string Name(GameMode gameMode) => gameMode.ToString();
#endif
    }
}

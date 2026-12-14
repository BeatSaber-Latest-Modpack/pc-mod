namespace ScoreSaber.Core.Gameplay {
    internal static class LevelCompletionResultsExtensions {
#if BEAT_SABER_1_29_0 || BEAT_SABER_1_37_1 || BEAT_SABER_1_38_0 || BEAT_SABER_1_40_0 || BEAT_SABER_1_42_0
        internal static int MultipliedScore(this LevelCompletionResults results) => results.multipliedScore;

        internal static int ModifiedScore(this LevelCompletionResults results) => results.modifiedScore;

        internal static int MissedCount(this LevelCompletionResults results) => results.missedCount;
#else
        internal static int MultipliedScore(this LevelCompletionResults results) => results.score.multiplied;

        internal static int ModifiedScore(this LevelCompletionResults results) => results.score.modified;

        internal static int MissedCount(this LevelCompletionResults results) => results.missedCutsCount;
#endif
    }
}

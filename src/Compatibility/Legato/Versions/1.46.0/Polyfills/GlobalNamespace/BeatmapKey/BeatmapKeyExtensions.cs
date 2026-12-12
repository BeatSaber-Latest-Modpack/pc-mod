#nullable enable

namespace Legato {
    internal static class BeatmapKeyExtensions {
        internal static string CharacteristicSerializedName(this BeatmapKey beatmapKey) => beatmapKey.characteristic.SerializedName();

        internal static bool CharacteristicMatches(this BeatmapKey beatmapKey, string name) =>
            name == beatmapKey.characteristic.SerializedName()
            || name == beatmapKey.characteristic.NameLocalizationKey();

        internal static string GetEnvironmentName(this BeatmapLevel beatmapLevel, in BeatmapKey beatmapKey) =>
            beatmapLevel.GetEnvironmentName(beatmapKey.gameplayType, beatmapKey.characteristic, beatmapKey.difficulty);

        internal static BeatmapBasicData? GetDifficultyBeatmapData(this BeatmapLevel beatmapLevel, in BeatmapKey beatmapKey) =>
            beatmapLevel.GetDifficultyBeatmapData(beatmapKey.gameplayType, beatmapKey.characteristic, beatmapKey.difficulty);

        internal static ColorScheme? GetColorScheme(this BeatmapLevel beatmapLevel, in BeatmapKey beatmapKey) =>
            beatmapLevel.GetColorScheme(in beatmapKey);
    }
}

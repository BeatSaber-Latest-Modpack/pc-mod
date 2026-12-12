#nullable enable

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Legato.Beatmaps {
    internal class BeatmapMaxScoreCache {

        private readonly Dictionary<BeatmapKey, int> _cache = new Dictionary<BeatmapKey, int>();

        public async Task<int> GetMaxScore(BeatmapLevel beatmapLevel, BeatmapKey beatmapKey) {
            if (_cache.TryGetValue(beatmapKey, out int cachedScore)) {
                return cachedScore;
            }

            int maxScore;
            try {
                maxScore = await ComputeMaxScore(beatmapLevel, beatmapKey);
            } catch (Exception ex) when (!(ex is OperationCanceledException)) {
                // The full load runs the game's unpatched beatmap processing: in the menu, Noodle Extensions' patches are
                // off, and a map with notes off the 4-column grid (Noodle maps) throws IndexOutOfRangeException. Fall back
                // to the game's own estimate from the note count instead of failing the whole leaderboard. Custom levels
                // report 0 notes there, so the estimate is 0, which the leaderboard treats as unknown (it then shows the
                // accuracy the server reports).
                BeatmapBasicData? basicData = beatmapLevel.GetDifficultyBeatmapData(in beatmapKey);
                if (basicData == null) {
                    throw;
                }

                maxScore = ScoreModel.ComputeQuickInaccurateMaxMultipliedScoreForBeatmap(basicData);
                ScoreSaber.Plugin.Log.Warn($"Could not load {beatmapKey.levelId} to compute its max score ({ex.GetType().Name}: {ex.Message}); {(maxScore > 0 ? $"using the estimate from its {basicData.notesCount} notes: {maxScore}" : "max score unknown, the leaderboard shows the server's accuracy")}");
            }

            _cache[beatmapKey] = maxScore;
            return maxScore;
        }

        private readonly BeatmapLevelLoader _beatmapLevelLoader;
        private readonly BeatmapDataLoader _beatmapDataLoader;
        private readonly BeatmapLevelsEntitlementModel _beatmapLevelsEntitlementModel;

        public BeatmapMaxScoreCache(BeatmapLevelLoader beatmapLevelLoader, BeatmapDataLoader beatmapDataLoader, BeatmapLevelsEntitlementModel beatmapLevelsEntitlementModel) {
            _beatmapLevelLoader = beatmapLevelLoader;
            _beatmapDataLoader = beatmapDataLoader;
            _beatmapLevelsEntitlementModel = beatmapLevelsEntitlementModel;
        }

        private async Task<int> ComputeMaxScore(BeatmapLevel beatmapLevel, BeatmapKey beatmapKey) {
            var beatmapLevelDataVersion = await _beatmapLevelsEntitlementModel.GetLevelDataVersionAsync(beatmapKey.levelId, CancellationToken.None);
            var beatmapLevelData = (await _beatmapLevelLoader.LoadBeatmapLevelDataAsync(beatmapLevel, beatmapLevelDataVersion, CancellationToken.None)).beatmapLevelData;
            if (beatmapLevelData == null) {
                throw new InvalidOperationException($"Beatmap data is unavailable for {beatmapKey.levelId}");
            }
            var beatmapData = await _beatmapDataLoader.LoadBeatmapDataAsync(beatmapLevelData: beatmapLevelData,
                                                                            beatmapKey: beatmapKey,
                                                                            startBpm: beatmapLevel.beatsPerMinute,
                                                                            loadingForDesignatedEnvironment: false,
                                                                            originalEnvironmentInfo: null,
                                                                            targetEnvironmentInfo: null,
                                                                            beatmapLevelDataVersion: beatmapLevelDataVersion,
                                                                            gameplayModifiers: null,
                                                                            playerSpecificSettings: null);
            if (beatmapData == null) {
                throw new InvalidOperationException($"Beatmap could not be loaded for {beatmapKey.levelId}");
            }
            return ScoreModel.ComputeMaxMultipliedScoreForBeatmap(beatmapData);
        }
    }
}

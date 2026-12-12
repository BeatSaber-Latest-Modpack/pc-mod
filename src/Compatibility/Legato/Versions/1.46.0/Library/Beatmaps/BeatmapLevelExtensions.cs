#nullable enable

using SongCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Legato.Beatmaps {
    internal static class BeatmapLevelExtensions {
        internal static IEnumerable<BeatmapLevel> GetLoadedBeatmapLevels(this BeatmapLevelsModel beatmapLevelsModel) {
            if (beatmapLevelsModel == null) {
                return Enumerable.Empty<BeatmapLevel>();
            }

            return beatmapLevelsModel
                .GetAllPacks()
                .SelectMany(AllBeatmapLevels)
                .Where(level => level.gameplayTypeBeatmapBasicData.Count > 0);
        }

        internal static Task<BeatmapLevel?> GetLevelByHash(this BeatmapLevelsModel beatmapLevelsModel, string hash, CancellationToken cancellationToken) {
            if (string.IsNullOrEmpty(hash)) {
                return Task.FromResult<BeatmapLevel?>(null);
            }

            return Task.FromResult(Loader.GetLevelByHash(hash.ToUpperInvariant()));
        }


        internal static bool TryGetDifficultyDetails(this BeatmapLevel level, in BeatmapKey key, out BeatmapDifficultyDetails details) {
            if (level == null) {
                details = default;
                return false;
            }

            BeatmapBasicData? beatmapData = level.GetDifficultyBeatmapData(key);
            if (beatmapData == null) {
                details = default;
                return false;
            }

            details = new BeatmapDifficultyDetails(
                MappersFor(level, beatmapData.mappers),
                beatmapData.notesCount,
                beatmapData.cuttableObjectsCount,
                beatmapData.obstaclesCount,
                beatmapData.bombsCount,
                beatmapData.noteJumpMovementSpeed,
                beatmapData.noteJumpStartBeatOffset);
            return true;
        }

        private static IEnumerable<BeatmapLevel> AllBeatmapLevels(BeatmapLevelPack pack) {
            return pack.AllBeatmapLevels();
        }

        private static string[] MappersFor(BeatmapLevel level, IEnumerable<string> beatmapMappers) {
            string[] mappers = (beatmapMappers ?? Array.Empty<string>())
                .Where(mapper => !string.IsNullOrWhiteSpace(mapper))
                .ToArray();
            return mappers.Length == 0 ? level.allMappers : mappers;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ScoreSaber.Features.Replays.Legacy {

    internal static class LegacyReplayHandedness {
        private const float SaberLength = 1f;
        private const float TimeWindow = 0.12f;
        private const float MaxDistance = 1f;
        private const float LaneWidth = 0.6f;
        private const int LaneCount = 4;
        private static readonly float[] LayerHeights = { 0.85f, 1.4f, 1.9f };

        internal static bool? IsLeftHanded(List<Z.Keyframe> keyframes, IReadonlyBeatmapData beatmapData) {
            float normalDistance = 0f;
            float mirroredDistance = 0f;
            int firstKeyframe = 0;

            foreach (NoteData note in beatmapData.GetBeatmapDataItems<NoteData>(0).OrderBy(x => x.time)) {
                int layer = (int)note.noteLineLayer;
                if (note.colorType == ColorType.None || note.lineIndex < 0 || note.lineIndex >= LaneCount || layer < 0 || layer >= LayerHeights.Length) {
                    continue;
                }

                while (firstKeyframe < keyframes.Count && keyframes[firstKeyframe]._time < note.time - TimeWindow) {
                    firstKeyframe++;
                }

                bool leftSaber = note.colorType == ColorType.ColorA;
                var position = new Vector2((note.lineIndex - (LaneCount - 1) * 0.5f) * LaneWidth, LayerHeights[layer]);
                var mirroredPosition = new Vector2(-position.x, position.y);
                float closest = MaxDistance;
                float closestMirrored = MaxDistance;

                for (int i = firstKeyframe; i < keyframes.Count && keyframes[i]._time <= note.time + TimeWindow; i++) {
                    closest = Mathf.Min(closest, DistanceToSaber(keyframes[i], leftSaber, position));
                    closestMirrored = Mathf.Min(closestMirrored, DistanceToSaber(keyframes[i], !leftSaber, mirroredPosition));
                }

                normalDistance += closest;
                mirroredDistance += closestMirrored;
            }

            return Mathf.Approximately(normalDistance, mirroredDistance) ? (bool?)null : mirroredDistance < normalDistance;
        }

        internal static void Mirror(List<Z.Keyframe> keyframes) {
            foreach (Z.Keyframe keyframe in keyframes) {
                (keyframe._pos1, keyframe._pos2) = (Mirror(keyframe._pos2), Mirror(keyframe._pos1));
                (keyframe._rot1, keyframe._rot2) = (Mirror(keyframe._rot2), Mirror(keyframe._rot1));
                keyframe._pos3 = Mirror(keyframe._pos3);
                keyframe._rot3 = Mirror(keyframe._rot3);
            }
        }

        private static Vector3 Mirror(Vector3 position) => new Vector3(-position.x, position.y, position.z);

        private static Quaternion Mirror(Quaternion rotation) => new Quaternion(rotation.x, -rotation.y, -rotation.z, rotation.w);

        private static float DistanceToSaber(Z.Keyframe keyframe, bool leftSaber, Vector2 point) {
            Vector3 position = leftSaber ? keyframe._pos2 : keyframe._pos1;
            Quaternion rotation = leftSaber ? keyframe._rot2 : keyframe._rot1;

            Vector2 handle = position;
            Vector2 blade = rotation * Vector3.forward * SaberLength;
            float t = Mathf.Clamp01(Vector2.Dot(point - handle, blade) / Mathf.Max(blade.sqrMagnitude, 0.000001f));
            return Vector2.Distance(handle + blade * t, point);
        }
    }
}

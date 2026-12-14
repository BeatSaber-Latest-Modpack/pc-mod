using SiraUtil.Affinity;

namespace ScoreSaber.Features.Replays.HarmonyPatches {

    internal interface IReplayDesktopMode {
        bool StartedInDesktopMode { get; }
    }

    internal class DesktopReplayPausePatch : IAffinity {

        private readonly IReplayDesktopMode _desktopMode;

        public DesktopReplayPausePatch(IReplayDesktopMode desktopMode) {

            _desktopMode = desktopMode;
        }

        [AffinityPrefix, AffinityPatch(typeof(PauseController), nameof(PauseController.GetCanPauseOnXrStateLoss))]
        private bool DisableXrLossPauseInDesktopReplay(ref bool __result) {

            if (!_desktopMode.StartedInDesktopMode) {
                return true;
            }

            __result = false;
            return false;
        }
    }
}

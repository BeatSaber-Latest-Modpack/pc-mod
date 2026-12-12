using SiraUtil.Affinity;

namespace ScoreSaber.Features.Replays.HarmonyPatches {

    /// <summary>
    /// Implemented by the replay players, which turn SiraUtil's FPFC off so the replay camera can drive the view.
    /// </summary>
    internal interface IReplayDesktopMode {
        /// <summary>Whether FPFC (desktop mode) was enabled when the replay started.</summary>
        bool StartedInDesktopMode { get; }
    }

    /// <summary>
    /// The replay players disable FPFC, which makes SiraUtil report <c>HadFpfcEnabledAtInit = false</c>.
    /// Without a headset the game then treats the missing XR focus as "focus lost" and pauses on level start
    /// and again on every XR state event, so the replay can't be unpaused. Keep XR-loss pausing off for
    /// replays that started in desktop mode; manual pausing is unaffected.
    /// </summary>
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

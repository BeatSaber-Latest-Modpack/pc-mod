using SiraUtil.Affinity;
using UnityEngine;
using UnityEngine.XR;

namespace ScoreSaber.Features.Replays.HarmonyPatches {

    internal class DesktopReplayHandPosePatch : IAffinity {

        private readonly IReplayDesktopMode _desktopMode;
        private readonly SaberManager _saberManager;
        private readonly PlayerTransforms _playerTransforms;

        public DesktopReplayHandPosePatch(IReplayDesktopMode desktopMode, SaberManager saberManager, PlayerTransforms playerTransforms) {

            _desktopMode = desktopMode;
            _saberManager = saberManager;
            _playerTransforms = playerTransforms;
        }

        [AffinityPostfix, AffinityPatch(typeof(UnityXRHelper), nameof(UnityXRHelper.GetNodePose))]
        private void UnityXRHelperNodePose(XRNode nodeType, ref Vector3 pos, ref Quaternion rot, ref bool __result) {

            OverrideHandPose(nodeType, ref pos, ref rot, ref __result);
        }

        [AffinityPostfix, AffinityPatch(typeof(DevicelessVRHelper), nameof(DevicelessVRHelper.GetNodePose))]
        private void DevicelessVRHelperNodePose(XRNode nodeType, ref Vector3 pos, ref Quaternion rot, ref bool __result) {

            OverrideHandPose(nodeType, ref pos, ref rot, ref __result);
        }

        private void OverrideHandPose(XRNode nodeType, ref Vector3 pos, ref Quaternion rot, ref bool result) {

            if (!_desktopMode.StartedInDesktopMode || _saberManager == null || _playerTransforms == null) {
                return;
            }

            Saber saber;
            if (nodeType == XRNode.LeftHand) {
                saber = _saberManager.leftSaber;
            } else if (nodeType == XRNode.RightHand) {
                saber = _saberManager.rightSaber;
            } else {
                return;
            }

            Transform origin = _playerTransforms._originTransform;
            if (saber == null || origin == null) {
                return;
            }

            Transform saberTransform = saber.transform;
            Quaternion saberRotation = saberTransform.rotation;

            if (Quaternion.Dot(saberRotation, saberRotation) < 0.0001f) {
                return;
            }

            pos = origin.InverseTransformPoint(saberTransform.position);
            rot = Quaternion.Inverse(origin.rotation) * saberRotation;
            result = true;
        }
    }
}

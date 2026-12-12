#nullable enable

using Legato.XR.InputFocus;
using HarmonyLib;

namespace Legato {
    [HarmonyPatch(typeof(UnityXRHelper), nameof(UnityXRHelper.hasInputFocus), MethodType.Getter)]
    internal static class UnityXRHelperInputFocusPatch {
        private static void Postfix(ref bool __result) => __result = InputFocusEvents.RaiseInputFocusEvaluated(__result);
    }
}

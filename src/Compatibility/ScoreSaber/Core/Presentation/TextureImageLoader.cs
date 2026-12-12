using System;
using UnityEngine;

namespace ScoreSaber.Core.Presentation {
    internal static class TextureImageLoader {
        // Unity 6 adds ReadOnlySpan overloads typed against its own mscorlib, which the compiler can't resolve
        // against .NET Framework during overload resolution; bind the byte[] overload explicitly instead
        private static readonly Func<Texture2D, byte[], bool> LoadImageFromBytes = (Func<Texture2D, byte[], bool>)Delegate.CreateDelegate(
            typeof(Func<Texture2D, byte[], bool>),
            typeof(ImageConversion).GetMethod(nameof(ImageConversion.LoadImage), new[] { typeof(Texture2D), typeof(byte[]) }));

        internal static bool LoadImageBytes(this Texture2D texture, byte[] data) => LoadImageFromBytes(texture, data);
    }
}

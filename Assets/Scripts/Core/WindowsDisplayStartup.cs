#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
using UnityEngine;

namespace OnlyTheNow
{
    internal static class WindowsDisplayStartup
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)]
        private static void OpenBorderless()
        {
            if (Application.isBatchMode)
                return;

            Resolution desktop = Screen.currentResolution;
            Screen.SetResolution(desktop.width, desktop.height, FullScreenMode.FullScreenWindow);
        }
    }
}
#endif

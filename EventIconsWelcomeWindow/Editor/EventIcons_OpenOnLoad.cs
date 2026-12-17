#if UNITY_EDITOR
using UnityEditor;

namespace BlueprintParadox.EventIcons.WelcomeWindow
{
    [InitializeOnLoad]
    public static class WelcomeOpenOnLoad
    {
        private const string HideKey = "BlueprintParadox.EventIcons.WelcomeWindow.Hidden";
        private const string VersionKey = "BlueprintParadox.EventIcons.WelcomeWindow.LastVersion";
        private const string TriedKey   = "BlueprintParadox.EventIcons.WelcomeWindow.TriedThisSession";

        static WelcomeOpenOnLoad()
        {
            EditorApplication.delayCall += TryOpenSafe;
        }

        private static void TryOpenSafe()
        {
            //Debug.LogError("[WW] 1 try open safe");
            // Prevent multiple attempts per editor session
            if (SessionState.GetBool(TriedKey, false))
                return;

            //Debug.LogError("[WW] 2");
            // Editor not ready yet  retry next frame
            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
            {
                EditorApplication.delayCall += TryOpenSafe;
                return;
            }
            //Debug.LogError("[WW] 3");

            SessionState.SetBool(TriedKey, true);

            // Respect "Do not show again"
            if (EditorPrefs.GetBool(HideKey, false))
                return;
            //Debug.LogError("[WW] 4");

            var settings = WelcomeWindow.LoadSettingsStatic();
            if (settings == null)
            {
                //Debug.Log("[WelcomeWindow] Settings not found, aborting auto-open.");
                return;
            }
            //Debug.LogError("[WW] 5");

            // Version-based re-show
            string lastVersion = EditorPrefs.GetString(VersionKey, string.Empty);
            if (lastVersion == settings.Version)
                return;
            //Debug.LogError("[WW] 6");

            WelcomeWindow.ShowWindow();
            EditorPrefs.SetString(VersionKey, settings.Version);
        }
    }
}
#endif
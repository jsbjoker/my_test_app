using UnityEditor;
using UnityEditor.SceneManagement;

namespace Auto_Gladiators.Editor
{
    [InitializeOnLoad]
    public static class AutoBootPlayMode
    {
        private const string MenuName = "Tools/Auto Boot";
        private const string BootScenePath = "Assets/Auto-Gladiators/Common/Scenes/Boot.unity";
        private const string PrefKey = "AutoBootEnabled";
        private const string LastSceneKey = "AutoBootLastScene";
        
        static AutoBootPlayMode()
        {
            Menu.SetChecked(MenuName, EditorPrefs.GetBool(PrefKey, false));
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        [MenuItem(MenuName)]
        private static void ToggleAutoBoot()
        {
            bool enabled = !EditorPrefs.GetBool(PrefKey, false);
            EditorPrefs.SetBool(PrefKey, enabled);
            Menu.SetChecked(MenuName, enabled);
        }

        private static void OnPlayModeChanged(PlayModeStateChange state)
        {
            bool autoBoot = EditorPrefs.GetBool(PrefKey, false);

            if (!autoBoot) return;

            if (state == PlayModeStateChange.ExitingEditMode)
            {
                string currentScenePath = EditorSceneManager.GetActiveScene().path;
                if (!string.IsNullOrEmpty(currentScenePath))
                {
                    EditorPrefs.SetString(LastSceneKey, currentScenePath);
                }

                if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                {
                    EditorSceneManager.OpenScene(BootScenePath);
                }
                else
                {
                    EditorApplication.isPlaying = false;
                }
            }
            else if (state == PlayModeStateChange.EnteredEditMode)
            {
                string lastScenePath = EditorPrefs.GetString(LastSceneKey, "");
                if (!string.IsNullOrEmpty(lastScenePath) && lastScenePath != BootScenePath)
                {
                    EditorSceneManager.OpenScene(lastScenePath);
                }
            }
        }
    }
}
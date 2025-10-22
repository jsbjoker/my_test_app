using UnityEditor;
using UnityEngine;

namespace Auto_Gladiators.Editor
{
    public static class PrefsMenu
    {
        [MenuItem("Tools/Prefs/ClearAll")]
        public static void ClearAllPrefs()
        {
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
        }
    }
}
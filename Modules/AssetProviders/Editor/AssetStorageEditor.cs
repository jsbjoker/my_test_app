using UnityEditor;
using UnityEngine;

namespace Modules.AssetProviders
{
    [CustomEditor(typeof(AssetsRoster<,>), editorForChildClasses: true)]
    public class AssetStorageEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            if (GUILayout.Button("Add all to preload"))
            {
                var preloadProperty = serializedObject.FindProperty("_preload");
                var keysProperty = serializedObject.FindProperty("_assets").FindPropertyRelative("_keys");
                
                preloadProperty.ClearArray();
                
                for (int i = 0; i < keysProperty.arraySize; i++)
                {
                    var key = keysProperty.GetArrayElementAtIndex(i).FindPropertyRelative("Key");
                    preloadProperty.InsertArrayElementAtIndex(i);
                    preloadProperty.GetArrayElementAtIndex(i).enumValueIndex = key.enumValueIndex;
                }

                serializedObject.ApplyModifiedProperties();
            }
        }
    }
}
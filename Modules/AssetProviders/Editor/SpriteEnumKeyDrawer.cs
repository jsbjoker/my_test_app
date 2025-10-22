using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Modules.AssetProviders
{
    [CustomPropertyDrawer(typeof(ESpriteKey), true)]
    public class SpriteEnumKeyDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var enumType = fieldInfo.FieldType;

            if (enumType.IsArray)
                enumType = enumType.GetElementType();
            else if (enumType.IsGenericType && enumType.GetGenericTypeDefinition() == typeof(List<>))
                enumType = enumType.GetGenericArguments()[0];

            if (!enumType.IsEnum)
            {
                EditorGUI.LabelField(position, label.text, "Not an enum");
                return;
            }

            var enumValues = Enum.GetValues(enumType).Cast<Enum>().ToArray();

            var menuItems = enumValues.Select(e =>
            {
                string rawName = e.ToString();
                var parts = rawName.Split('_');
                string path = string.Join("/", parts);
                return new { EnumValue = e, Path = path };
            }).ToArray();

            int currentIndex = Array.FindIndex(menuItems, m => m.EnumValue.Equals((Enum)Enum.Parse(enumType, property.enumNames[property.enumValueIndex])));
            int selectedIndex = EditorGUI.Popup(position, label.text, currentIndex, menuItems.Select(m => m.Path).ToArray());

            if (selectedIndex >= 0 && selectedIndex < menuItems.Length)
                property.enumValueIndex = Array.IndexOf(enumValues, menuItems[selectedIndex].EnumValue);
        }

    }
}
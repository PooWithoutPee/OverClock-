using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(Effect), true)]
public class EffectDrawer : PropertyDrawer
{
    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        => EditorGUI.GetPropertyHeight(property, true);

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        Rect buttonRect = new(position.x + EditorGUIUtility.labelWidth, position.y, position.width - EditorGUIUtility.labelWidth, EditorGUIUtility.singleLineHeight);
        string typeName = property.managedReferenceValue?.GetType().Name ?? "Select Effect...";

        if (GUI.Button(buttonRect, typeName, EditorStyles.popup))
        {
            GenericMenu menu = new();
            var types = TypeCache.GetTypesDerivedFrom<Effect>().Where(t => !t.IsAbstract);
            foreach (Type t in types)
            {
                menu.AddItem(new GUIContent(t.Name), false, () =>
                {
                    property.managedReferenceValue = Activator.CreateInstance(t);
                    property.serializedObject.ApplyModifiedProperties();
                });
            }
            menu.ShowAsContext();
        }

        EditorGUI.PropertyField(position, property, label, true);
    }
}

// Ayuda para que los menús de Editor asignen campos [SerializeField] private,
// igual que si se arrastraran a mano en el Inspector.
using UnityEditor;
using UnityEngine;

public static class SerializedFieldUtility
{
    public static void SetObject(Object target, string fieldName, Object value)
    {
        SerializedObject serialized = new SerializedObject(target);
        serialized.FindProperty(fieldName).objectReferenceValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    public static void SetObjects(Object target, string fieldName, Object[] values)
    {
        SerializedObject serialized = new SerializedObject(target);
        SerializedProperty property = serialized.FindProperty(fieldName);
        property.arraySize = values.Length;

        for (int i = 0; i < values.Length; i++)
        {
            property.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        }

        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    public static void SetFloat(Object target, string fieldName, float value)
    {
        SerializedObject serialized = new SerializedObject(target);
        serialized.FindProperty(fieldName).floatValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    public static void SetBool(Object target, string fieldName, bool value)
    {
        SerializedObject serialized = new SerializedObject(target);
        serialized.FindProperty(fieldName).boolValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }
}

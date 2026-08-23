#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

[CustomEditor(typeof(SpawnerData))]
public class SpawnerDataEditor : Editor
{
    private SerializedProperty _conditionsProperty;
    private List<System.Type> _conditionTypes;
    private List<string> _conditionTypeNames;

    private void OnEnable()
    {
        _conditionsProperty = serializedObject.FindProperty("Conditions");

        // Находим все типы, реализующие ISpawnCondition
        _conditionTypes = new List<System.Type>();
        _conditionTypeNames = new List<string>();

        foreach (var assembly in System.AppDomain.CurrentDomain.GetAssemblies())
        {
            foreach (var type in assembly.GetTypes())
            {
                if (typeof(ISpawnCondition).IsAssignableFrom(type) &&
                    !type.IsInterface && !type.IsAbstract)
                {
                    _conditionTypes.Add(type);
                    _conditionTypeNames.Add(type.Name);
                }
            }
        }
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        // Рисуем все стандартные поля, включая Conditions
        DrawDefaultInspector();

        // Добавляем кнопки управления массивом
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Conditions Management", EditorStyles.boldLabel);

        EditorGUILayout.BeginHorizontal();

        // Кнопка добавления условия
        if (GUILayout.Button("Add Condition", GUILayout.Height(30)))
        {
            ShowAddTypeMenu();
        }

        // Кнопка очистки всех условий
        if (GUILayout.Button("Clear All", GUILayout.Height(30)))
        {
            _conditionsProperty.ClearArray();
            serializedObject.ApplyModifiedProperties();
        }

        EditorGUILayout.EndHorizontal();

        serializedObject.ApplyModifiedProperties();
    }

    private void ShowAddTypeMenu()
    {
        var menu = new GenericMenu();

        for (int i = 0; i < _conditionTypes.Count; i++)
        {
            int index = i;
            var type = _conditionTypes[index];
            var typeName = _conditionTypeNames[index];

            menu.AddItem(new GUIContent(typeName), false, () =>
            {
                _conditionsProperty.arraySize++;
                var newElement = _conditionsProperty.GetArrayElementAtIndex(_conditionsProperty.arraySize - 1);
                var newCondition = System.Activator.CreateInstance(type) as ISpawnCondition;
                newElement.managedReferenceValue = newCondition;
                serializedObject.ApplyModifiedProperties();
            });
        }

        menu.ShowAsContext();
    }
}
#endif
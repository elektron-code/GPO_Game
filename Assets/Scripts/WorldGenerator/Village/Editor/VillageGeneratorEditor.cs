using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(VillageGenerator))]
public class VillageGeneratorEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        EditorGUILayout.Space();
        if (!GUILayout.Button("Собрать ассеты деревни из Assets/Village/Sprites")) return;

        VillageAssetBaker.Build();

        var config = serializedObject.FindProperty("_config").objectReferenceValue as VillageConfig;
        if (config == null)
        {
            Debug.LogWarning("[VillageGeneratorEditor] Назначьте VillageConfig в поле Config, чтобы ассеты подставились автоматически");
            return;
        }

        VillageAssetBaker.AssignTo(config);
    }
}

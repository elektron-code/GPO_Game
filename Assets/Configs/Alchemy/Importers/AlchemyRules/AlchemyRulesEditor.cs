#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(AlchemyRules))]
public class AlchemyRulesEditor : Editor
{
    private AlchemyRulesImporter _importer;
    private readonly string _folderPath = "Assets/Configs/Alchemy/AlchemyRules";

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Import", EditorStyles.boldLabel);

        if (GUILayout.Button("Reload from CSV"))
        {
            ReloadFromCSV();
        }

        EditorGUILayout.HelpBox(
            "CSV files must be in: " + _folderPath,
            MessageType.Info
        );
    }

    private void ReloadFromCSV()
    {
        var targetRules = target as AlchemyRules;
        if (targetRules == null) return;

        _importer = new AlchemyRulesImporter(_folderPath);
        var newRules = _importer.Load();

        // Копируем данные из newRules в targetRules
        targetRules.PrimaryInteractions = newRules.PrimaryInteractions;
        targetRules.ModificationRules = newRules.ModificationRules;
        targetRules.BaseEffects = newRules.BaseEffects;
        targetRules.CompositeRules = newRules.CompositeRules;

        EditorUtility.SetDirty(targetRules);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("[AlchemyRulesEditor] Rules reloaded from CSV.");
    }
}
#endif
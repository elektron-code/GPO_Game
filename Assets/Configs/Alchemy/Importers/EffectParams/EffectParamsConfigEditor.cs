#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(EffectParams))]
public class EffectParamsConfigEditor : Editor
{
    private EffectParamsImporter _importer;
    private readonly string _folderPath = "Assets/Configs/Alchemy/EffectParams";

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
            "CSV file must be at: " + _folderPath + "/EffectParams.csv",
            MessageType.Info
        );
    }

    private void ReloadFromCSV()
    {
        var targetConfig = target as EffectParams;
        if (targetConfig == null) return;

        _importer = new EffectParamsImporter(_folderPath);
        var newConfig = _importer.Load();

        targetConfig.entries = newConfig.entries;

        EditorUtility.SetDirty(targetConfig);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("[EffectParamsConfigEditor] Effect params reloaded from CSV.");
    }
}
#endif
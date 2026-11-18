using System;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// После компиляции один раз собирает ассеты деревни из Assets/Village/Sprites и подставляет их в VillageConfig.
/// Повторно не запускается, пока существует Assets/Village/VillageTileset.asset. Заново собрать можно кнопкой на VillageGenerator.
/// </summary>
[InitializeOnLoad]
public static class VillageAssetAutoBuild
{
    private const string TilesetPath = "Assets/Village/VillageTileset.asset";
    private const string AttemptedKey = "VillageAssetAutoBuild.Attempted";

    static VillageAssetAutoBuild()
    {
        EditorApplication.delayCall += Run;
    }

    private static void Run()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (SessionState.GetBool(AttemptedKey, false)) return;
        if (AssetDatabase.LoadAssetAtPath<VillageTileset>(TilesetPath) != null) return;
        if (!Directory.Exists("Assets/Village/Sprites/Houses")) return;

        SessionState.SetBool(AttemptedKey, true);

        try
        {
            VillageAssetBaker.Build();

            foreach (string guid in AssetDatabase.FindAssets("t:VillageConfig"))
            {
                var config = AssetDatabase.LoadAssetAtPath<VillageConfig>(AssetDatabase.GUIDToAssetPath(guid));
                VillageAssetBaker.AssignTo(config);
            }
        }
        catch (Exception exception)
        {
            Debug.LogError($"[VillageAssetAutoBuild] Не удалось собрать ассеты деревни: {exception}");
        }
    }
}

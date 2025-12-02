using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;
using Newtonsoft.Json;
using System;

[CustomEditor(typeof(ItemDatabase))]
public class ItemDatabaseEditor : Editor
{
    private ItemDatabase _itemDatabase;
    private string _newId = ""; // Initialize _newId

    // Настройки сериализации для игнорирования null значений и добавления отступов
    private static readonly JsonSerializerSettings _jsonSettings = new JsonSerializerSettings
    {
        NullValueHandling = NullValueHandling.Ignore,
        Formatting = Formatting.Indented
    };

    private void OnEnable()
    {
        _itemDatabase = (ItemDatabase)target;
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        EditorGUILayout.LabelField("Items", EditorStyles.boldLabel);

        for (int i = 0; i < _itemDatabase.items.Count; i++)
        {
            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.LabelField($"Item {i + 1}", EditorStyles.boldLabel);
            DrawItemData(_itemDatabase.items[i], i); // Pass the index
            EditorGUILayout.EndVertical();
            EditorGUILayout.Space();
        }

        EditorGUILayout.LabelField("Add New Item", EditorStyles.boldLabel);
        _newId = EditorGUILayout.TextField("New Item ID", _newId);

        if (GUILayout.Button("Add Item"))
        {
            if (!string.IsNullOrEmpty(_newId) && !_itemDatabase.items.Exists(item => item.id == _newId))
            {
                ItemData newItem = new ItemData { id = _newId };
                _itemDatabase.items.Add(newItem);
                _newId = ""; // Clear the input field
            }
            else
            {
                EditorGUILayout.HelpBox("ID cannot be empty or duplicate.", MessageType.Error);
            }
        }

        if (GUILayout.Button("Save to JSON"))
        {
            SaveToJson();
        }
        if (GUILayout.Button("Load from JSON"))
        {
            LoadFromJson();
        }

        serializedObject.ApplyModifiedProperties();
    }

    private void DrawItemData(ItemData itemData, int index)
    {
        // Use EditorGUILayout.BeginHorizontal() и EditorGUILayout.EndHorizontal() для более гибкой компоновки
        EditorGUILayout.BeginHorizontal();
        itemData.id = EditorGUILayout.TextField("ID", itemData.id);
        if (GUILayout.Button("Remove", GUILayout.Width(70)))
        {
            RemoveItemAtIndex(index);
            return; // Чтобы избежать ошибок индексации
        }
        EditorGUILayout.EndHorizontal();

        itemData.name = EditorGUILayout.TextField("Name", itemData.name);
        itemData.description = EditorGUILayout.TextField("Description", itemData.description);
        itemData.pathToIcon = EditorGUILayout.TextField("Icon Path", itemData.pathToIcon);
        itemData.type = (ItemType)EditorGUILayout.EnumPopup("Type", itemData.type);
        itemData.isStackable = EditorGUILayout.Toggle("Is Stackable", itemData.isStackable);

        // Draw specific properties based on item type
        switch (itemData.type)
        {
            case ItemType.Weapon:
                itemData.weaponType = (WeaponType)EditorGUILayout.EnumPopup("Weapon Type", itemData.weaponType);
                itemData.damage = EditorGUILayout.IntField("Damage", itemData.damage);
                break;
            case ItemType.Tool:
                itemData.toolType = (ToolType)EditorGUILayout.EnumPopup("Tool Type", itemData.toolType);
                itemData.power = EditorGUILayout.FloatField("Power", itemData.power);
                break;
            case ItemType.Resource:
                itemData.resourceType = (ResourceType)EditorGUILayout.EnumPopup("Resource Type", itemData.resourceType);
                break;
            case ItemType.Ingredient:
                itemData.ingredientType = (IngredientType)EditorGUILayout.EnumPopup("Ingredient Type", itemData.ingredientType);
                itemData.ingredientAttribute = (IngredientAttribute)EditorGUILayout.EnumPopup("Ingredient Attribute", itemData.ingredientAttribute);
                itemData.power = EditorGUILayout.IntField("Power", itemData.power);
                break;
        }
    }

    private void SaveToJson()
    {
        string filePath = EditorUtility.SaveFilePanel("Save Item Database", Application.dataPath, "item_database", "json");
        if (!string.IsNullOrEmpty(filePath))
        {
            string jsonData = JsonConvert.SerializeObject(_itemDatabase.items, _jsonSettings);
            try
            {
                File.WriteAllText(filePath, jsonData);
                AssetDatabase.Refresh();
                Debug.Log("Item database saved to JSON: " + filePath);
            }
            catch (Exception e)
            {
                Debug.LogError($"Error saving JSON: {e.Message}");
            }

        }
    }

    private void LoadFromJson()
    {
        string filePath = EditorUtility.OpenFilePanel("Load Item Database", Application.dataPath, "json");
        if (!string.IsNullOrEmpty(filePath))
        {
            string jsonData = File.ReadAllText(filePath);

            try
            {
                _itemDatabase.items = JsonConvert.DeserializeObject<List<ItemData>>(jsonData, _jsonSettings);
                EditorUtility.SetDirty(_itemDatabase); // Mark as dirty so changes are saved
                AssetDatabase.SaveAssets(); // Save changes to the asset
                AssetDatabase.Refresh();
                Debug.Log("Item database loaded from JSON: " + filePath);
            }
            catch (JsonException e)
            {
                Debug.LogError("Error loading JSON: " + e.Message);
            }
            catch (Exception e)
            {
                Debug.LogError($"Unexpected error loading JSON: {e.Message}");
            }
        }
    }

    private void RemoveItemAtIndex(int index)
    {
        if (index >= 0 && index < _itemDatabase.items.Count)
        {
            _itemDatabase.items.RemoveAt(index);
            EditorUtility.SetDirty(_itemDatabase); // Mark as dirty to save changes
        }
    }
}

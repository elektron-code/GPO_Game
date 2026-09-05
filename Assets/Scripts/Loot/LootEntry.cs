using UnityEngine;

[System.Serializable]
public class LootEntry
{
    public string ItemId;
    [Range(0, 1)]
    public float DropChance = 1f;
    public int MinAmount = 1;
    public int MaxAmount = 1;
}
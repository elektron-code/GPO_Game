using System;
using UnityEngine;

[Serializable]
public class PlayerSaveData
{
    public float CurrentHealth { get; set; }
    public float MaxHealth { get; set; }

    public float[] Position = new float[3];
}

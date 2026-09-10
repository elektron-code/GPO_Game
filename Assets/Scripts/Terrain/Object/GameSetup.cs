// GameSetup.cs
using UnityEngine;

public class GameSetup : MonoBehaviour
{
    [SerializeField] private GameObject itemDropPrefab; // ← назначьте в инспекторе

    void Awake()
    {
        // Передаём префаб статическому классу
        ObjectInteractionHandler.ItemPrefab = itemDropPrefab;
    }
}
using UnityEngine;

public interface ISaveLoadService
{
    void SaveGame();
    void LoadGame();
    void Register(ISaveable saveable);
    void Unregister(ISaveable saveable);
}

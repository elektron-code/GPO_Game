using UnityEngine;
using VContainer;

/// <summary>
/// Дверь дома снаружи. Интерьер создаётся при первом входе.
/// </summary>
public class HouseEntrance : MonoBehaviour, IInteractable
{
    private BuildingPreset _preset;
    private Transform _interiorsRoot;
    private IObjectResolver _container;
    private Vector3 _outsidePosition;
    private int _seed;
    private HouseInterior _interior;

    public void Setup(BuildingPreset preset, Transform interiorsRoot, IObjectResolver container, Vector3 outsidePosition, int seed)
    {
        _preset = preset;
        _interiorsRoot = interiorsRoot;
        _container = container;
        _outsidePosition = outsidePosition;
        _seed = seed;
    }

    public bool CanInteract() => !PlayerTeleporter.IsBusy;

    public void Interact()
    {
        if (_interior == null)
        {
            _interior = HouseInterior.Create(_preset, _interiorsRoot, _container, _outsidePosition, _seed);
        }
        PlayerTeleporter.Instance.TeleportTo(_interior.SpawnPoint);
    }

    public void StopInteract() { }
}

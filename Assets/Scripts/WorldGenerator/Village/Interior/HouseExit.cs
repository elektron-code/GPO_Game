using UnityEngine;

/// <summary>
/// Дверь внутри дома: возвращает игрока на улицу к входу.
/// </summary>
public class HouseExit : MonoBehaviour, IInteractable
{
    public Vector3 ReturnPosition;

    public bool CanInteract() => !PlayerTeleporter.IsBusy;

    public void Interact()
    {
        PlayerTeleporter.Instance.TeleportTo(ReturnPosition);
    }

    public void StopInteract() { }
}

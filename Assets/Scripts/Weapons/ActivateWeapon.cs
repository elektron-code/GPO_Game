using UnityEngine;
using static UnityEngine.GraphicsBuffer;

/// <summary>
/// Хранит выбранное оружие.
/// </summary>
public class ActivateWeapon : MonoBehaviour
{
    /// <summary>
    /// Возвращает и задает объект ActivateWeapon.
    /// </summary>
    public static ActivateWeapon Instance { get; private set; }

    /// <summary>
    /// Объект меча.
    /// </summary>
    [SerializeField] private Sword _sword;

    private void Awake()
    {
        Instance = this;
    }

    /// <summary>
    /// Возвращает объекта меча.
    /// </summary>
    public Sword GetActivateWeapon
    {
        get
        {
            return _sword;
        }
    }
}

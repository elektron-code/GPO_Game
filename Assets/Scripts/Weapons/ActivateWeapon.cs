using UnityEngine;
using static UnityEngine.GraphicsBuffer;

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

    private Vector2 _moveInput;

    private void Start()
    {
        
    }

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        _moveInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));

        if (_moveInput != Vector2.zero)
        {
            FollowDirection(_moveInput.normalized);
        }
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

    /// <summary>
    /// Поворачивает меч за направление игрока.
    /// </summary>
    private void FollowDirection(Vector3 direction)
    {
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        _sword.transform.rotation = Quaternion.Euler(0f, 0f, angle - 90f);
    }
}

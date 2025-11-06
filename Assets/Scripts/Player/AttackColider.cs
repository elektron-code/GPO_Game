using UnityEngine;

public class AttackController : MonoBehaviour
{
    [Header("Attack Settings")]
    [SerializeField] private Transform attackCollider; // AttackColider из иерархии
    [SerializeField] private float attackDistance = 1f;
    [SerializeField] private float attackDuration = 0.3f;

    private Vector2 lastDirection = Vector2.right;
    private bool isAttacking = false;

    private void Update()
    {
        HandleInput();
    }

    private void HandleInput()
    {
        // Получаем направление движения из GameInput
        Vector2 moveDirection = GetMoveDirectionFromGameInput();

        if (moveDirection != Vector2.zero)
        {
            lastDirection = moveDirection.normalized;
            // Обновляем визуал игрока (если нужно)
            UpdatePlayerVisual(moveDirection);
        }

        // Атака
        if (Input.GetKeyDown(KeyCode.Space) && !isAttacking)
        {
            StartAttack(lastDirection);
        }
    }

    private Vector2 GetMoveDirectionFromGameInput()
    {
        // Если у вас есть отдельный скрипт GameInput, получите направление оттуда
        return new Vector2(
            Input.GetAxisRaw("Horizontal"),
            Input.GetAxisRaw("Vertical")
        );
    }

    private void UpdatePlayerVisual(Vector2 direction)
    {
        // Если нужно повернуть PlayerVisual
        if (direction.x != 0)
        {
            // Поворот по горизонтали
            float scaleX = Mathf.Sign(direction.x);
            transform.localScale = new Vector3(scaleX, 1, 1);
        }
    }

    private void StartAttack(Vector2 direction)
    {
        isAttacking = true;

        // 1. Активируем коллайдер
        attackCollider.gameObject.SetActive(true);

        // 2. Устанавливаем позицию
        attackCollider.localPosition = direction * attackDistance;

        // 3. Поворачиваем коллайдер
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        attackCollider.localRotation = Quaternion.Euler(0, 0, angle);

        // 4. Отзеркаливаем коллайдер по Y если смотрим вверх/вниз
        MirrorAttackCollider(direction);

        // 5. Выключаем через время
        Invoke(nameof(EndAttack), attackDuration);
    }

    private void MirrorAttackCollider(Vector2 direction)
    {
        if (attackCollider == null) return;

        Vector3 newScale = Vector3.one;

        // Отзеркаливание по Y когда смотрим вверх/вниз
        if (Mathf.Abs(direction.y) > Mathf.Abs(direction.x))
        {
            // Вертикальное направление преобладает
            newScale.y = Mathf.Sign(direction.y); // +1 для вверх, -1 для вниз
        }
        else
        {
            // Горизонтальное направление преобладает
            newScale.x = Mathf.Sign(direction.x); // +1 для вправо, -1 для влево
            newScale.y = 1; // Сбрасываем зеркалирование по Y
        }

        attackCollider.localScale = newScale;
    }

    private void EndAttack()
    {
        if (attackCollider != null)
            attackCollider.gameObject.SetActive(false);
        isAttacking = false;
    }
}
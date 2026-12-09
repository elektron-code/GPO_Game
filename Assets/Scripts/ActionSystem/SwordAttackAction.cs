using System.Collections.Generic;
using UnityEngine;

public class SwordAttackAction : IAttackAction
{
    private readonly Weapon _weapon;
    private float _lastAttackTime;
    private bool _isAttacking;
    private HashSet<GameObject> _alreadyHit; // предотвращает двойное попадание за одну атаку

    // Настройки звука
    private const string _swingSoundName = "SwordAttack";

    public float Cooldown => _weapon.AttackSpeed;

    public SwordAttackAction(Weapon weapon)
    {
        _weapon = weapon;
        _alreadyHit = new HashSet<GameObject>();
    }

    public bool CanPerform(GameObject user)
    {
        // Нельзя атаковать, если уже атакуем, или если не прошло время перезарядки
        return !_isAttacking && Time.time - _lastAttackTime >= Cooldown;
    }

    public void Perform(GameObject user, ISFXPlayer sfxPlayer = null)
    {
        // Запоминаем время начала
        _lastAttackTime = Time.time;
        _isAttacking = true;
        _alreadyHit.Clear();

        // Воспроизводим звук взмаха
        if (sfxPlayer != null)
        {
            sfxPlayer.PlaySFX(_swingSoundName, user.transform.position);
        }

        // 1. Запуск анимации
        Animator animator = user.GetComponentInChildren<Animator>();
        if (animator != null)
        {
            animator.SetTrigger("Attack");
        }

        // 2. Регистрируем себя в AttackHandler для получения событий анимации
        AttackHandler handler = user.GetComponentInChildren<AttackHandler>();
        if (handler != null)
        {
            handler.SetCurrentAttackAction(this);
        }
        else
        {
            Debug.LogError($"AttackHandler not found on {user.name}. Add AttackHandler component.");
        }

        // 3. Можно запустить звук взмаха здесь, но лучше через Animation Event
    }

    public void OnAttackHit(GameObject user)
    {
        if (!_isAttacking) return; // защита от случайных вызовов

        DetectHits(user);
    }

    public void OnAttackEnd(GameObject user)
    {
        _isAttacking = false;

        // Отвязываем себя от обработчика
        AttackHandler handler = user.GetComponent<AttackHandler>();
        if (handler != null && handler.CurrentAttackAction == this)
        {
            handler.SetCurrentAttackAction(null);
        }
    }

    private void DetectHits(GameObject user)
    {
        // Получаем направление, куда смотрит игрок
        PlayerVisual visual = user.GetComponent<PlayerVisual>();
        Vector2 direction = visual != null ? visual.FaceDirection : Vector2.right;

        float range = _weapon.AttackRange;
        float width = _weapon.AttackWidth;
        float damage = _weapon.Damage;

        Vector2 origin = (Vector2)user.transform.position + direction * (range * 0.5f);

        // 1. Находим все коллайдеры в области атаки (без ограничения по слоям)
        Collider2D[] hits = Physics2D.OverlapBoxAll(
            origin,
            new Vector2(range, width),
            Vector2.SignedAngle(Vector2.right, direction)
        // layerMask убран – проверяем все слои
        );

        foreach (Collider2D hit in hits)
        {
            if (hit.gameObject == user) continue;
            if (_alreadyHit.Contains(hit.gameObject)) continue;

            // 2. Проверка по тегу "Enemy"
            if (!hit.CompareTag("Enemy")) continue;

            // 3. Ищем IDamageable на этом объекте или его родителе
            IDamageable damageable = hit.GetComponent<IDamageable>();
            if (damageable == null)
                damageable = hit.GetComponentInParent<IDamageable>();

            if (damageable != null)
            {
                damageable.TakeDamage(damage);
                _alreadyHit.Add(hit.gameObject);
                //Debug.Log($"Hit {hit.name} for {damage} damage");
            }
        }

        // Отладка
        DebugDrawAttack(user, origin, direction, range, width);
    }

    private void DebugDrawAttack(GameObject user, Vector2 origin, Vector2 direction, float range, float width)
    {
        float angle = Vector2.SignedAngle(Vector2.right, direction);
        Quaternion rotation = Quaternion.Euler(0, 0, angle);
        Vector2 size = new Vector2(range, width);

        // Преобразуем локальные точки в Vector3, умножаем на кватернион, потом обратно в Vector2
        Vector3[] corners3D = new Vector3[4];
        corners3D[0] = rotation * new Vector3(-size.x / 2, -size.y / 2, 0);
        corners3D[1] = rotation * new Vector3(size.x / 2, -size.y / 2, 0);
        corners3D[2] = rotation * new Vector3(size.x / 2, size.y / 2, 0);
        corners3D[3] = rotation * new Vector3(-size.x / 2, size.y / 2, 0);

        // Преобразуем в Vector2 для рисования линий (Debug.DrawLine принимает Vector3, но можно передать Vector2)
        Vector2[] corners = new Vector2[4];
        for (int i = 0; i < 4; i++)
        {
            corners[i] = (Vector2)corners3D[i] + origin;
        }

        Debug.DrawLine(corners[0], corners[1], Color.red, 1f);
        Debug.DrawLine(corners[1], corners[2], Color.red, 1f);
        Debug.DrawLine(corners[2], corners[3], Color.red, 1f);
        Debug.DrawLine(corners[3], corners[0], Color.red, 1f);
    }
}
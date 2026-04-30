using UnityEngine;

/// <summary>
/// Описывает создание scriptable object врага.
/// </summary>
[CreateAssetMenu()]
public class EnemySO : ScriptableObject
{
    /// <summary>
    /// Название врага.
    /// </summary>
    public string enemyName;

    /// <summary>
    /// Здоровье врага.
    /// </summary>
    public int enemyHealth;

    /// <summary>
    /// Количество уроана, которое наносит враг.
    /// </summary>
    public int enemyDamageAmount;
}

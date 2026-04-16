using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D.Animation;

public class Generate : MonoBehaviour
{
    /// <summary>
    /// Префаб с вложенными SpriteResolver.
    /// </summary>
    public GameObject _unitPrefab;

    /// <summary>
    /// Количество unit's.
    /// </summary>
    public int _unitCount = 1;

    /// <summary>
    /// Счетчик для отслеживания количества врагов.
    /// </summary>
    private static int _stop = 0;

    /// <summary>
    /// Список с категориями Head, Body, RightArm, LeftArm.
    /// </summary>
    private List<SpriteResolver> _resolvers = new List<SpriteResolver>();

    /// <summary>
    /// Размер перечисления.
    /// </summary>
    private int _enumLength = System.Enum.GetValues(typeof(UnitType)).Length;

    /// <summary>
    /// Перечисление классов Keepers.
    /// </summary>
    private enum UnitType
    {
        Earth,
        Sand,
        Ice,
        Fire
    }

    void Awake()
    {
        _resolvers = new List<SpriteResolver>(GetComponentsInChildren<SpriteResolver>());
    }

    void Start()
    {
       if (_stop != _unitCount)
       {
           GenerateUnits();
            _stop++;
       }
    }

    /// <summary>
    /// Генерирует уникальных Keepers.
    /// </summary>
    void GenerateUnits()
    {
        for (int i = 0; i < _unitCount; i++)
        {
            float x = Random.Range(-2f, 2f);
            float y = Random.Range(-1.5f, 1.5f);
            Vector3 pos = new Vector3(x, y, 0);
            GameObject unit = Instantiate(_unitPrefab, pos, Quaternion.identity);

            foreach (Transform child in unit.transform)
            {
                if (child.gameObject.activeSelf)
                {
                    child.localPosition += pos;
                }
            }

            // Случайный стиль
            foreach (var resolver in _resolvers)
            {
                UnitType type = (UnitType)Random.Range(0, _enumLength);
                resolver.SetCategoryAndLabel(resolver.GetCategory(), type.ToString());
            }
        }
    }
}

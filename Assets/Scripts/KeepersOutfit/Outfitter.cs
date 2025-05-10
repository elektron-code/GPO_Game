using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D.Animation;

/// <summary>
/// Хранит изменение спрайтов у Keepers.
/// </summary>
public class Outfitter : MonoBehaviour
{
    /// <summary>
    /// Список с категориями Head, Body, RightArm, LeftArm.
    /// </summary>
    private List<SpriteResolver> _resolvers;

    /// <summary>
    /// Выбранные тип из перечисления.
    /// </summary>
    private UnitType _type;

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
    // Start is called once before the
    // first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ChangeOutfit();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            ChangeOutfit();
        }

        if (Input.GetKeyDown(KeyCode.C))
        {
            Color randomColor = new Color(Random.value, Random.value, Random.value, 1f);
            ChangeColor(randomColor);
        }
    }

    /// <summary>
    /// Чередует разные спрайты Keepers.
    /// </summary>
    private void ChangeOutfit()
    {
        foreach (var resolvers in _resolvers)
        {    
            _type = (UnitType)Random.Range(0, _enumLength);
            resolvers.SetCategoryAndLabel(resolvers.GetCategory(), _type.ToString());
        }
    }

    private void ChangeColor(Color color)
    {
        foreach (var resolver in _resolvers)
        {
            var renderer = resolver.GetComponent<SpriteRenderer>();
            if (renderer != null)
            {
                renderer.color = color;
            }
        }
    }

}

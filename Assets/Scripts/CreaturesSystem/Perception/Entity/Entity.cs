using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Entity — компонент, обозначающий GameObject как участника игрового мира 
/// и предоставляющий его базовую семантическую информацию, прежде всего Tags. 
/// Он не является контейнером остальных компонентов и не содержит игровую логику.
/// </summary>
public class Entity : MonoBehaviour
{
    [SerializeField]
    private List<EntityTag> _tags = new();

    public IReadOnlyList<EntityTag> Tags => _tags;

    public bool HasTag(EntityTag tag)
    {
        return _tags.Contains(tag);
    }
}
using System.Collections.Generic;
using UnityEngine;

public class CreaturePerception : MonoBehaviour, IPerception
{
    public IReadOnlyList<PerceivedEntity> Entities => _entities;

    private readonly List<PerceivedEntity> _entities = new();

    public void Refresh()
    {
        ///
    }
}
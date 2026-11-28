
using System.Collections.Generic;

public class CreaturePerception : IPerception
{
    private readonly IPerception[] _sensors;
    private readonly List<PerceivedEntity> _entities = new();

    public IReadOnlyList<PerceivedEntity> Entities => _entities;

    public CreaturePerception(params IPerception[] sensors)
    {
        _sensors = sensors;
    }

    /// <summary>
    /// Проверяет, обнаружена ли указанная сущность
    /// хотя бы одним из сенсоров.
    /// </summary>
    public bool IsPerceived(Entity entity)
    {
        foreach (PerceivedEntity perceived in _entities)
        {
            if (perceived.Entity == entity)
                return true;
        }

        return false;
    }

    public void Tick()
    {
        _entities.Clear();

        HashSet<Entity> foundEntities = new();

        foreach (IPerception sensor in _sensors)
        {
            sensor.Tick();

            foreach (PerceivedEntity perceived in sensor.Entities)
            {
                if (foundEntities.Add(perceived.Entity))
                    _entities.Add(perceived);
            }
        }
    }
}

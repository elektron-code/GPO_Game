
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

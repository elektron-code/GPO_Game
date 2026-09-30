using System.Collections.Generic;

public interface IPerception
{
    IReadOnlyList<PerceivedEntity> Entities { get; }

    void Refresh();
}
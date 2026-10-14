using System.Collections.Generic;

public interface IPerception
{
    IReadOnlyList<PerceivedEntity> Entities { get; }

    // Можно дать другое имя методу, если есть более подходящее.
    void Tick();
}
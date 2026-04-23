using UnityEngine;

public interface IMineable
{
    void Mine(float damage, GameObject miner);
    bool CanMine { get; }
    ToolType RequiredToolType { get; }
}

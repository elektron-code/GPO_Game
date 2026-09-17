public interface IIslandMaskProvider
{
    float[,] GenerateMask(int size, float falloffPower, float radiusMultiplier);
}
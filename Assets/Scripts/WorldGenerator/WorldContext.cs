public class WorldContext 
{
    public float[,] HeightMap { get; set; }
    public float[,] MoistureMap { get; set; }
    public int[,] LayerMap { get; set; } // Индекс слоя в каждой клетке
    public string[,] PlacedMap { get; set; } // Карта размещённых объектов
}

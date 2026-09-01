public static class TerrainExtensions
{
    public static ResourceType GetResource(this TerrainType terrain)
    {
        return terrain switch
        {
            TerrainType.Forest => ResourceType.Wood,
            TerrainType.Hills => ResourceType.Brick,
            TerrainType.Pasture => ResourceType.Sheep,
            TerrainType.Fields => ResourceType.Wheat,
            TerrainType.Mountains => ResourceType.Ore,

            _ => ResourceType.None
        };
    }
}
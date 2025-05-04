namespace ConsoleRoguelike.Demo.Worlds.MapBuilding.Ogmo;

public class OgmoLevel
{
    public string OgmoVersion { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }
    public int OffsetX { get; set; }
    public int OffsetY { get; set; }
    public List<OgmoLayer> Layers { get; set; }
}
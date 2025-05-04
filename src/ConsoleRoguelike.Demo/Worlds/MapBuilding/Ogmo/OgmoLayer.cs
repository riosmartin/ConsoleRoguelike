using Newtonsoft.Json;

namespace ConsoleRoguelike.Demo.Worlds.MapBuilding.Ogmo;

public class OgmoLayer
{
    public string Name { get; set; }
    [JsonProperty(PropertyName = "_eid")]
    public int EId { get; set; }
    public int OffsetX { get; set; }
    public int OffsetY { get; set; }
    public int GridCellWidth { get; set; }
    public int GridCellHeight { get; set; }
    public int GridCellsX { get; set; }
    public int GridCellsY { get; set; }
    public string Tileset { get; set; }
    public int ExportMode { get; set; }
    public int ArrayMode { get; set; }
    public int[][] Data2D { get; set; }
    public List<OgmoEntity> Entities { get; set; }
}
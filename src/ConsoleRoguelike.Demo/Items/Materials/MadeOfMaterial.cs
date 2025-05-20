namespace ConsoleRoguelike.Demo.Items.Materials;

public interface MadeOfMaterial
{
    public Material Material { get; }
    public void SetMaterial(Material material);
}


namespace ConsoleRoguelike.Application.Screens;

public class InventoryScreen : ScreenSurface
{
    public delegate void OnTileMouseNotification(Point point);
    public event OnTileMouseNotification OnTileMouseOver;

    public InventoryScreen(int screenWidth, int screenHeight) : base(screenWidth, screenHeight)
    {
        UseMouse = true;
    }

}
namespace ConsoleRoguelike.GameRules.Combat;

public class Healing
{
    public int Amount { get; private set; }

    public Healing(int amount)
    {
        Amount = amount;
    }

    public void MultiplyHealing(float factor)
    {
        Amount = (int) (Amount * factor);
    }
}
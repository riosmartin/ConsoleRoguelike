namespace ConsoleRoguelike.GameRules.Shared;

public class ResourceF
{
    public float MaxValue { get; private set; }
    public float CurrentValue { get; private set; }
    public bool AllowNegative { get; private set; }

    public float AvailableCapacity => MaxValue - CurrentValue;
    public ResourceF(float currentValue,
                     float maxValue,
                     bool allowNegative = false)
    {
        if (!allowNegative && currentValue < 0)
            throw new ArgumentException($"currentValue ({currentValue}) can't be lower than 0");

        if (maxValue < 0)
            throw new ArgumentException($"maxValue ({maxValue}) can't be lower than 0");

        if (currentValue > maxValue)
            throw new ArgumentException($"Resource's currentValue ({currentValue}) must be higher than it's maxValue ({maxValue})");

        MaxValue = maxValue;
        CurrentValue = currentValue;
        AllowNegative = allowNegative;
    }

    public float Ratio()
    {
        return (float)CurrentValue / MaxValue;
    }

    public bool IsFull()
    {
        return CurrentValue == MaxValue;
    }

    public void SetCurrentValue(float value)
    {
        CurrentValue = Math.Min(value, MaxValue);
        if (!AllowNegative)
            CurrentValue = Math.Max(CurrentValue, 0);
    }

    public void AlterCurrentValue(float deltaValue)
    {
        CurrentValue = Math.Min(CurrentValue += deltaValue, MaxValue);
        if (!AllowNegative)
            CurrentValue = Math.Max(CurrentValue, 0);
    }

    public void AlterMaxValue(float deltaMaxValue)
    {
        MaxValue = Math.Max(MaxValue + deltaMaxValue, 0);
        CurrentValue = Math.Min(CurrentValue, MaxValue);
    }

    public void FillUp()
    {
        CurrentValue = MaxValue;
    }
}
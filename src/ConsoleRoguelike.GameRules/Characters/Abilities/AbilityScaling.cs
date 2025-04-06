using ConsoleRoguelike.GameRules.Characters.Skills;

namespace ConsoleRoguelike.GameRules.Characters.Abilities;

public static class AbilityScaling
{
    public static float GetDefaultScaling(int intelligence, int parentSkillValue)
    {
        return 1f + intelligence / 20f + parentSkillValue / 50f;
    }

    public static int GetScaledValue(int value, int intelligence, int parentSkillValue)
    {
        return (int)(value * (1f + intelligence / 20f + parentSkillValue / 50f));
    }
}
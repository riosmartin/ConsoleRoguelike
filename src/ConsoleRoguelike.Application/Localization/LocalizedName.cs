namespace ConsoleRoguelike.Application.Localization;

/// <summary>
/// A name used as an argument of a text, with what the rest of the sentence needs to agree with it. An argument called "item" gives the text
/// three values: $item (the name), $itemGender and $itemInitial ("vowel" or "consonant"). Each language uses the ones it needs.
/// </summary>
/// <param name="Text">The name as it is shown. It can have colours and symbols.</param>
/// <param name="Gender">See <see cref="GameTexts.GetGender"/>.</param>
/// <param name="Initial">The first letter of the name, without colours nor symbols.</param>
public record LocalizedName(string Text, string Gender, char Initial)
{
    private const string Vowels = "AEIOU";

    public bool StartsWithVowel => Vowels.Contains(char.ToUpperInvariant(Initial));
}

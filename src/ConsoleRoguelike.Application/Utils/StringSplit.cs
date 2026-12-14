namespace ConsoleRoguelike.Application.Utils;

public static class StringSplit
{
    public static List<string> SplitElegantly(this string input, int maxLength)
    {
        List<string> result = new List<string>();
        string currentChunk = "";

        // Split the input string into words
        string[] words = input.Split(' ');

        foreach (var word in words)
        {
            // Check if adding the current word exceeds maxLength (the separator is only needed if the chunk already has words)
            int separatorLength = currentChunk.Length > 0 ? 1 : 0;
            if (currentChunk.Length + separatorLength + word.Length <= maxLength)
            {
                // If not, add the word to the current chunk
                if (currentChunk.Length > 0)
                    currentChunk += " ";  // Add space if it's not the first word in the chunk
                currentChunk += word;
            }
            else
            {
                // If yes, push the current chunk to the result list and start a new chunk.
                // A word longer than maxLength starting a chunk leaves nothing to push.
                if (currentChunk.Length > 0)
                    result.Add(currentChunk);
                currentChunk = word;  // Start the new chunk with the current word
            }
        }

        // Add the last chunk if it contains any words
        if (!string.IsNullOrEmpty(currentChunk))
            result.Add(currentChunk);

        return result;
    }

    /// <summary>
    /// The text itself, or its beginning followed by "..." when it is longer than the width.
    /// </summary>
    public static ColoredString Fit(this ColoredString str, int width)
    {
        if (str.Length <= width)
            return str;

        ColoredGlyphBase last = str[width - 4];
        return str.SubString(0, width - 3) + new ColoredString("...", last.Foreground, last.Background);
    }

    public static List<ColoredString> Split(this ColoredString str, char separator)
    {
        List<ColoredString> words = new List<ColoredString>();

        int lastIndex = 0;
        for (int i = 0; i < str.Length; i++)
        {
            if (str[i].Glyph == separator)
            {
                words.Add(str.SubString(lastIndex, i - lastIndex));
                lastIndex = i + 1;
            }
        }

        words.Add(str.SubString(lastIndex, str.Length - lastIndex));
        return words;
    }

    public static List<ColoredString> SplitElegantly(this ColoredString input, int maxLength)
    {
        List<ColoredString> result = new List<ColoredString>();
        ColoredString currentChunk = new ColoredString();

        // Split the input string into words
        List<ColoredString> words = input.Split(' ');

        foreach (var word in words)
        {
            // Check if adding the current word exceeds maxLength (the separator is only needed if the chunk already has words)
            int separatorLength = currentChunk.Length > 0 ? 1 : 0;
            if (currentChunk.Length + separatorLength + word.Length <= maxLength)
            {
                // If not, add the word to the current chunk
                if (currentChunk.Length > 0)
                    currentChunk += " ";  // Add space if it's not the first word in the chunk
                currentChunk += word;
            }
            else
            {
                // If yes, push the current chunk to the result list and start a new chunk.
                // A word longer than maxLength starting a chunk leaves nothing to push.
                if (currentChunk.Length > 0)
                    result.Add(currentChunk);
                currentChunk = word;  // Start the new chunk with the current word
            }
        }

        // Add the last chunk if it contains any words
        if (currentChunk.Length > 0)
            result.Add(currentChunk);

        return result;
    }
}
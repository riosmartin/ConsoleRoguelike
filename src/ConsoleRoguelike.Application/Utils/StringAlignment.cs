namespace ConsoleRoguelike.Application.Utils;

public static class StringAlignment
{
    public static string Center(string str, int totalLength)
    {
        return string.Format("{0,-" + totalLength + "}", string.Format("{0," + ((totalLength + str.Length) / 2).ToString() + "}", str));
    }

    public static string Left(string str, int totalLength)
    {
        return string.Format("{0,-" + totalLength + "}", str);
    }

    public static string Right(string str, int totalLength)
    {
        return string.Format("{0," + totalLength + "}", str);
    }
}
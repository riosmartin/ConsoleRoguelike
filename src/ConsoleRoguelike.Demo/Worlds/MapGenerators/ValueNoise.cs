namespace ConsoleRoguelike.Demo.Worlds.MapGenerators;

/// <summary>
/// Smooth noise between 0 and 1: random values in a grid of points separated by the scale, interpolated in between.
/// </summary>
public class ValueNoise
{
    private readonly double[,] _values;
    private readonly int _scale;

    public ValueNoise(int width, int height, int scale, Random random)
    {
        _scale = scale;
        _values = new double[width / scale + 2, height / scale + 2];

        for (int column = 0; column < _values.GetLength(0); column++)
        {
            for (int row = 0; row < _values.GetLength(1); row++)
            {
                _values[column, row] = random.NextDouble();
            }
        }
    }

    public double GetValue(Point position)
    {
        int column = position.X / _scale;
        int row = position.Y / _scale;
        double horizontalWeight = Smooth((position.X % _scale) / (double)_scale);
        double verticalWeight = Smooth((position.Y % _scale) / (double)_scale);

        double top = Interpolate(_values[column, row], _values[column + 1, row], horizontalWeight);
        double bottom = Interpolate(_values[column, row + 1], _values[column + 1, row + 1], horizontalWeight);
        return Interpolate(top, bottom, verticalWeight);
    }

    private static double Smooth(double value)
    {
        return value * value * (3 - 2 * value);
    }

    private static double Interpolate(double start, double end, double weight)
    {
        return start + (end - start) * weight;
    }
}

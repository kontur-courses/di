using System.Drawing;

namespace TagsCloudVisualization;

public class PlacedWord
{
    public string Value { get; }
    public Rectangle Bounder { get; }
    public float FontSize { get; }

    public PlacedWord(string value, Rectangle bounder, float fontSize)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(fontSize);

        Value = value;
        Bounder = bounder;
        FontSize = fontSize;
    }
}
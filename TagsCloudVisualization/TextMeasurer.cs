using System.Drawing;

namespace TagsCloudVisualization;

public class TextMeasurer
{
    private const float Scale = 1.05f;

    public (Size Size, float FontSize) GetSize(Font font, string word, int count)
    {
        var fontSize = font.Size * (float)Math.Pow(Scale, count - 1);
        using var bitmap = new Bitmap(1, 1);
        using var graphics = Graphics.FromImage(bitmap);
        using var newFont = new Font(font.Name, fontSize);

        var size = graphics.MeasureString(word, font);
        var width = (int)(size.Width * (count - 1) * Scale);
        var height = (int)(size.Height * (count - 1) * Scale);

        return (new Size(width, height), fontSize);
    }
}
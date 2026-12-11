using System.Drawing;
using System.Drawing.Imaging;

namespace TagsCloudVisualization.Renderers;

public  class PngCloudRenderer: IRenderer
{
    public void Save(IEnumerable<PlacedWord> placedWords, Size imageSize, string fontName, Color backgroundColor,
            Color textColor, string path)
    {
        using var picture = new Bitmap(imageSize.Width, imageSize.Height);
        using var graphics = Graphics.FromImage(picture);
        using var brush = new SolidBrush(textColor);

        graphics.Clear(backgroundColor);

        foreach (var placedWord in placedWords)
        {
            using var font = new Font(fontName, placedWord.FontSize, GraphicsUnit.Pixel);

            graphics.DrawString(placedWord.Value, font, brush, placedWord.Bounder.Location);
        }

        picture.Save(path, ImageFormat.Png);
    }
}
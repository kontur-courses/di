using System.Drawing;

namespace TagsCloudVisualization.Renderers;

public interface IRenderer
{
    void Save(IEnumerable<PlacedWord> placedWords, Size imageSize, string fontName, Color backgroundColor,
        Color textColor, string path);
}
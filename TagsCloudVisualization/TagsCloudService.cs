using System.Drawing;
using TagsCloudVisualization.FileReaders;
using TagsCloudVisualization.Filters;
using TagsCloudVisualization.Renderers;

namespace TagsCloudVisualization;

public class TagsCloudService(IFilter filter, IFileReader fileReader, TagsCloudLayouter layouter, IRenderer renderer)
{
    public void CreateTagCloud(string fromFilePath, string toFilePath, Color backgroundColor, Color textColor,
        Font font, Size imageSize)
    {
        var words = fileReader.ReadFromFile(fromFilePath).Select(w => w.ToLower());
        var filteredWords = filter.Filter(words);
        var placedWords = layouter.PutTags(font, filteredWords, imageSize);
        renderer.Save(placedWords, imageSize, font.Name, backgroundColor, textColor, toFilePath);
    }
}
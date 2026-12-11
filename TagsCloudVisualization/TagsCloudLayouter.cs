using System.Drawing;
using TagsCloudVisualization.PointGenerators;

namespace TagsCloudVisualization;

public class TagsCloudLayouter(IPointGenerator pointGenerator, TextMeasurer textMeasurer)
{
    public IEnumerable<PlacedWord> PutTags(Font font, IEnumerable<string> words, Size imageSize)
    {
        var tagsWithCount = words.GroupBy(word => word);
        var center = new Point(imageSize.Width / 2, imageSize.Height / 2);
        var bounders = new List<Rectangle>();
        var result = new List<PlacedWord>();

        foreach (var group in tagsWithCount)
        {
            var word = group.Key;
            var count = group.Count();
            var (size, fontSize) = textMeasurer.GetSize(font, word, count);
            Rectangle bounder = new();
            foreach (var point in pointGenerator.Generate(center))
            {
                bounder = new Rectangle(
                    point.X - size.Width / 2,
                    point.Y - size.Height / 2,
                    size.Width,
                    size.Height);

                if (bounders.Any(r => r.IntersectsWith(bounder)))
                    continue;

                break;
            }

            bounders.Add(bounder);
            result.Add(new PlacedWord(word, bounder, fontSize));
        }

        return result;
    }
}
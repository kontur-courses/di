using System.Drawing;

namespace TagsCloudVisualization.PointGenerators;

public interface IPointGenerator
{
    IEnumerable<Point> Generate(Point center);
}
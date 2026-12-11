using System.Drawing;

namespace TagsCloudVisualization.PointGenerators;

public class ArchimedeanSpiralPointGenerator : IPointGenerator
{
    public double TurnSpacing { get; }
    public double AngleStep { get; }

    public ArchimedeanSpiralPointGenerator(double turnSpacing = 5, double angleStep = 0.1)
    {
        if (!double.IsFinite(angleStep) || angleStep <= 0)
            throw new ArgumentOutOfRangeException(nameof(angleStep));

        if (!double.IsFinite(turnSpacing) || turnSpacing <= 0)
            throw new ArgumentOutOfRangeException(nameof(turnSpacing));

        TurnSpacing = turnSpacing;
        AngleStep = angleStep;
    }

    public IEnumerable<Point> Generate(Point center)
    {
        var angle = 0.0;
        while (true)
        {
            var radius = TurnSpacing * angle / (2 * Math.PI);
            var offsetX = (int)Math.Round(radius * Math.Cos(angle));
            var offsetY = (int)Math.Round(radius * Math.Sin(angle));
            var newPoint = new Point(center.X + offsetX, center.Y + offsetY);
            yield return newPoint;
            angle += AngleStep;
        }
    }
}
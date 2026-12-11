namespace TagsCloudVisualization.Filters;

public class TagsFilter : IFilter
{
    private readonly HashSet<string> _boringWords = new() { "Дэдлайн" };

    public IEnumerable<string> Filter(IEnumerable<string> words)
    {
        throw new NotImplementedException();
    }
}
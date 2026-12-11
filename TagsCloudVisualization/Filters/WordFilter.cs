namespace TagsCloudVisualization.Filters;

public class WordFilter : IFilter
{
    private readonly HashSet<string> boringWords = new() { "Дэдлайн" };

    public IEnumerable<string> Filter(IEnumerable<string> words)
    {
        throw new NotImplementedException();
    }
}
namespace TagsCloudVisualization.Filters;

public interface IFilter
{
    IEnumerable<string> Filter(IEnumerable<string> words);
}
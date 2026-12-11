namespace TagsCloudVisualization.FileReaders;

public interface IFileReader
{
    IEnumerable<string> ReadFromFile(string filePath);
}
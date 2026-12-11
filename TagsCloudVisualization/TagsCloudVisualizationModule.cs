using Autofac;
using TagsCloudVisualization.FileReaders;
using TagsCloudVisualization.Filters;
using TagsCloudVisualization.PointGenerators;
using TagsCloudVisualization.Renderers;

namespace TagsCloudVisualization;

public class TagsCloudVisualizationModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterType<WordFilter>().As<IFilter>().InstancePerLifetimeScope();
        builder.RegisterType<ArchimedeanSpiralPointGenerator>().As<IPointGenerator>().InstancePerLifetimeScope();
        builder.RegisterType<TxtFileReader>().As<IFileReader>().InstancePerLifetimeScope();
        builder.RegisterType<TagsCloudLayouter>().InstancePerLifetimeScope();
        builder.RegisterType<TextMeasurer>().InstancePerLifetimeScope();
        builder.RegisterType<PngCloudRenderer>().As<IRenderer>().InstancePerLifetimeScope();
    }
}
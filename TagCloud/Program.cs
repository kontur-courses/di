using Microsoft.Extensions.DependencyInjection;
using TagCloud.API;
using TagCloud.CircularCloudLayouter;
using TagCloud.CloudDrawer;
using TagCloud.Config;
using TagCloud.ReadWriter;
using TagCloud.Service;
using TagCloud.TagCloudService;
using TagCloud.WordsProcessor;

ServiceCollection services = new();

services.AddSingleton<AppConfig>();
services.AddSingleton<IReadWriter, ConsoleReadWriter>();
services.AddSingleton<IWordProcessor, WordProcessor>();
services.AddSingleton<ICloudLayouter, CircularCloudLayouter>();
services.AddSingleton<ITagCloudService, TagCloudService>();
services.AddSingleton<ICloudDrawer, CloudDrawer>();

services.AddSingleton<ConsoleAPI>();

using ServiceProvider provider = services.BuildServiceProvider();

var api = provider.GetService<ConsoleAPI>();

api.Start();

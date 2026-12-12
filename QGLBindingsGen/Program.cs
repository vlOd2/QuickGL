#define SHOW_TASK_TIMINGS

using QGLBindingsGen.CParsing;
using QGLBindingsGen.Generate;
using QGLBindingsGen.GLRegistry;
#if SHOW_TASK_TIMINGS
using System.Diagnostics;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Xml;
#endif

namespace QGLBindingsGen;

public static partial class Program
{
    private const string OUT_DIR = "Bindings";
    private const string BINDINGS_NAMESPACE = "QuickGL.Bindings";
    private const string GL_REGISTRY_URL = "https://raw.githubusercontent.com/KhronosGroup/OpenGL-Registry/refs/heads/main/xml/gl.xml";
    private static readonly HttpClient httpClient = new();

    private static async Task<string[]> GetOrCacheFile(string fileName, string url)
    {
        List<string> lines;

        if (!File.Exists(fileName))
        {
            StringReader reader = new(await httpClient.GetStringAsync(url));
            lines = [];

            while (await reader.ReadLineAsync() is string line)
                lines.Add(line);

            await File.WriteAllLinesAsync(fileName, lines);
        }
        else
            lines = [.. await File.ReadAllLinesAsync(fileName)];

        return [.. lines];
    }

    private static async Task<List<GLFeature>> ParseGLRegistry(List<string> allowedFeatures, List<string> allowedExt)
    {
        string[] registry = await TaskRunner.Run("Downloading GL registry", GetOrCacheFile("gl.xml", GL_REGISTRY_URL));
        return await GLRegistryParser.Parse(registry, allowedFeatures, allowedExt);
    }

    private static async Task MainAsync()
    {
        Directory.CreateDirectory(OUT_DIR);

        Logger.Info("Generating bindings for OpenGL");
        //List<GLFeature> features = await ParseGLRegistry(null, ["@/GL_ARB_.*", "@/GL_EXT_.*"]);
        List<GLFeature> features = await ParseGLRegistry(null, []);

        if (features.Any(feature => feature.IsExtension))
            Directory.CreateDirectory(Path.Combine(OUT_DIR, "Extensions"));

        await Parallel.ForEachAsync(features, async (feature, token) =>
        {
            string classData = Generator.GenerateGLFeature(feature, feature.IsExtension ? $"{BINDINGS_NAMESPACE}.Extensions" : BINDINGS_NAMESPACE);
            string outDir = OUT_DIR;

            if (feature.IsExtension)
                outDir = Path.Combine(OUT_DIR, "Extensions");

            await File.WriteAllTextAsync(Path.Combine(outDir, $"{TypeHelpers.GetClassName(feature)}.cs"), classData, token);
        });

        Logger.Info("Generating OpenGL bindings manager");
        await File.WriteAllTextAsync(Path.Combine(OUT_DIR, "GLBindingsManager.cs"), Generator.GenerateGLBindingsMgr(features, BINDINGS_NAMESPACE));

        Logger.Info("Done! Bindings generated successfully");


        XmlDocument root = new();
        root.Load(new StringReader(string.Join('\n', await GetOrCacheFile("gl.xml", GL_REGISTRY_URL))));
    }

    public static void Main()
    {
        try
        {
            MainAsync().GetAwaiter().GetResult();

#if SHOW_TASK_TIMINGS
            Logger.Info("Task timings:");

            double totalTime = 0;

            foreach (KeyValuePair<string, (long, long)> timing in TaskRunner.TaskTimings)
            {
                TimeSpan time = Stopwatch.GetElapsedTime(timing.Value.Item1, timing.Value.Item2);
                totalTime += time.TotalMilliseconds;
                Logger.Info($"- {timing.Key}: {time.TotalMilliseconds:F2} ms");
            }

            Logger.Info($"Total time: {totalTime:F2} ms");
#endif
        }
        catch (Exception ex)
        {
            Logger.Log(Logger.LogLevel.ERROR, $"An error has occured", ex);
#if DEBUG
            throw;
#endif
        }
    }
}

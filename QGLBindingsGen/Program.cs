//#define ALL_EXTENSIONS

using QGLBindingsGen.OpenGL;
using System.Diagnostics;

namespace QGLBindingsGen;

public static partial class Program
{
    public const string OUT_DIR = "Bindings";

    public static async Task Main()
    {
        try
        {
            Directory.CreateDirectory(Path.Join(OUT_DIR, "Extensions"));
            await TaskRunner.Run("Generate OpenGL bindings", GLGenerator.Generate());

            Logger.Info("Task timings:");
            double totalTime = 0;

            foreach (KeyValuePair<string, (long, long)> timing in TaskRunner.TaskTimings)
            {
                TimeSpan time = Stopwatch.GetElapsedTime(timing.Value.Item1, timing.Value.Item2);
                totalTime += time.TotalMilliseconds;
                Logger.Info($"- {timing.Key}: {time.TotalMilliseconds:F2} ms");
            }

            Logger.Info($"Total time: {totalTime:F2} ms");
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

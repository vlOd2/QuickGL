using QGLBindingsGen.Helpers;

namespace QGLBindingsGen.OpenGL;

internal class GLGenerator
{
    private static readonly List<string> AllowedFeatures = null;
#if ALL_EXTENSIONS
    private static readonly List<string> AllowedExtensions = ["@/GL_ARB_.*", "@/GL_EXT_.*"];
#else
    private static readonly List<string> AllowedExtensions = [];
#endif

    private static async Task<GLParsedRegistry> ParseRegistry()
    {
        string[] data = await TaskRunner.Run("Fetch registry data", LibraryFetcher.FetchGLRegistry());
        return await TaskRunner.Run("Parse registry", GLRegistryParser.Parse(data, AllowedFeatures, AllowedExtensions));
    }

    private static async ValueTask GenerateFeature(GLFeature feature, CancellationToken token)
    {
        string built = GLBuilder.BuildFeature(feature, TypeHelpers.GetNamespace(feature));
        string dir = feature.IsExtension ? Path.Combine(Program.OUT_DIR, "Extensions") : Program.OUT_DIR;
        string file = $"{TypeHelpers.GetClassName(feature)}.g.cs";
        await File.WriteAllTextAsync(Path.Combine(dir, file), built, token);
    }

    private static async Task GenerateBindingsManager(GLParsedRegistry registry)
    {
        string built = GLBuilder.BuildBindingsManager(registry.Features, TypeHelpers.BINDINGS_NAMESPACE);
        await File.WriteAllTextAsync(Path.Combine(Program.OUT_DIR, "GLBindingsManager.g.cs"), built);
    }

    private static async Task GenerateTypes(GLParsedRegistry registry)
    {
        string built = GLBuilder.BuildTypes(registry.BaseContext, TypeHelpers.BINDINGS_NAMESPACE);
        await File.WriteAllTextAsync(Path.Combine(Program.OUT_DIR, "GLTypes.g.cs"), built);
    }

    public static async Task Generate()
    {
        GLParsedRegistry registry = await ParseRegistry();
        await TaskRunner.Run("Generate types", GenerateTypes(registry));
        await TaskRunner.Run("Generate features", Parallel.ForEachAsync(registry.Features, GenerateFeature));
        await TaskRunner.Run("Generate bindings manager", GenerateBindingsManager(registry));
    }
}

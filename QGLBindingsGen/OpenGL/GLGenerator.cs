using QGLBindingsGen.Helpers;

namespace QGLBindingsGen.OpenGL;

internal class GLGenerator
{
    // Here you can specify which features and extensions the generator is allowed to generate
    //
    // A null list means all features or extensions
    // An empty list means no features or extensions
    // Each feature or extension is checked to see if it contains any item in it's name
    // Extensions only: items starting with @/ are parsed as regex patterns instead
    //
    // Defaults:
    // - AllowedFeatures: null, all features
    // - AllowedExtensions: [], no extensions
    //
    // Common extensions to enable: "@/GL_ARB_.*", "@/GL_EXT_.*"
    // Keep in mind most extensions are for deprecated hardware or GL versions,
    // so it's not recommended to enable all extensions, as you will bloat your bindings for no reason
    //
    private static readonly List<string> AllowedFeatures = null;
    private static readonly List<string> AllowedExtensions = [];

    private static async Task<GLParsedRegistry> ParseRegistry()
    {
        string[] data = await TaskRunner.Run("Fetch registry data", LibraryFetcher.FetchGLRegistry());
        return await TaskRunner.Run("Parse registry", GLRegistryParser.Parse(data, AllowedFeatures, AllowedExtensions));
    }

    private static async ValueTask GenerateFeature(GLFeature feature, CancellationToken token)
    {
        string built = GLBuilder.BuildFeature(feature);
        string dir = feature.IsExtension ? Path.Combine(Program.OUT_DIR, "Extensions") : Program.OUT_DIR;
        string file = $"{TypeHelpers.GetClassName(feature)}.g.cs";
        await File.WriteAllTextAsync(Path.Combine(dir, file), built, token);
    }

    private static async Task GenerateBindingsManager(GLParsedRegistry registry)
    {
        string built = GLBuilder.BuildBindingsManager(registry.Features);
        await File.WriteAllTextAsync(Path.Combine(Program.OUT_DIR, "GLBindingsManager.g.cs"), built);
    }

    private static async Task GenerateTypes(GLParsedRegistry registry)
    {
        string built = GLBuilder.BuildTypes(registry.BaseContext);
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

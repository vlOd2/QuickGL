using QGLBindingsGen.CParsing;
using QGLBindingsGen.OpenGL;
using System.Text;

namespace QGLBindingsGen.Helpers;

internal static class TypeHelpers
{
    public const string BINDINGS_NAMESPACE = "QuickGL.Bindings";

    public static string GetClassName(GLFeature feature)
        => feature.Name.Replace("GL_", "GL").Replace("VERSION_", "").Replace("_", "").Trim();

    public static string GetFuncPointerType(CFunction func)
    {
        StringBuilder builder = new();
        builder.Append($"delegate* unmanaged<");
        if (func.Args.Count > 0)
            builder.Append(string.Join(", ", func.Args.Values) + ", ");
        builder.Append($"{func.ReturnType}>");
        return builder.ToString();
    }

    public static string GetNamespace(GLFeature feature)
        => feature.IsExtension ? $"{BINDINGS_NAMESPACE}.Extensions" : BINDINGS_NAMESPACE;
}
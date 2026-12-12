using QGLBindingsGen.CParsing;
using QGLBindingsGen.GLRegistry;
using System.Text;

namespace QGLBindingsGen.Generate;

internal static class TypeHelpers
{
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
}
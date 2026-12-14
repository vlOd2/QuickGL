using QGLBindingsGen.CParsing;
using QGLBindingsGen.Helpers;
using QGLBindingsGen.Parser;

namespace QGLBindingsGen.OpenGL;

internal static class GLBuilder
{
    private static void BuildFunctions(IndentedStringBuilder builder, CParserContext ctx)
    {
        foreach (CFunction func in ctx.Functions)
        {
            builder
                .Append("internal static ")
                .Append(TypeHelpers.GetFuncPointerType(func))
                .Append(" _").Append(func.Name)
                .AppendLine(" = null;");
        }
        builder.AppendLine();

        builder
            .AppendLine("internal static void Load()")
            .AppendLine("{")
            .Indent();

        foreach (CFunction func in ctx.Functions)
        {
            builder.Append('_').Append(func.Name)
                .Append(" = ")
                .Append("(").Append(TypeHelpers.GetFuncPointerType(func)).Append(")")
                .Append("QGL.GetProcAddress(").Append('"').Append(func.Name).Append('"').AppendLine(");");
        }

        builder
            .Unindent()
            .AppendLine("}")
            .AppendLine()
            .AppendLine("internal static void Unload()")
            .AppendLine("{")
            .Indent();

        foreach (CFunction func in ctx.Functions)
        {
            builder.Append('_').Append(func.Name).AppendLine(" = null;");
        }

        builder
            .Unindent()
            .AppendLine("}")
            .AppendLine();

        foreach (CFunction func in ctx.Functions)
        {
            builder
                .Append("public static ").Append(func.ReturnType).Append(' ').Append(func.Name)
                .Append('(')
                .Append(string.Join(", ",
                    func.Args.Select(p => $"{p.Value} {p.Key}")
                ))
                .Append(')')
                .AppendLine()
                .AppendLine("{")
                .Indent()
                .Append("QGLFeature.VerifyFunc((nint)_").Append(func.Name).AppendLine(");");

            if (func.ReturnType.Name != "void" || func.ReturnType.PointerCount != 0)
                builder.Append("return ");
            builder.Append('_').Append(func.Name).Append('(').Append(string.Join(", ", func.Args.Keys)).AppendLine(");");

            builder
                .Unindent()
                .AppendLine("}")
                .AppendLine();
        }
    }

    public static string BuildFeature(GLFeature feature)
    {
        IndentedStringBuilder builder = new();

        builder
            .AppendHeader(TypeHelpers.GetNamespace(feature), [$"static {TypeHelpers.BINDINGS_NAMESPACE}.GLTypes"])
            .AppendLine()
            .Append("public static unsafe class ")
            .AppendLine(TypeHelpers.GetClassName(feature))
            .AppendLine("{")
            .Indent();

        BuildFunctions(builder, feature.ParserContext);

        builder
            .Append("internal static QGLFeature FeatureInfo => ")
            .Append("new(")
            .Append('"').Append(feature.Name).Append('"').Append(", ")
            .Append(feature.IsExtension ? "true" : "false").Append(", ")
            .Append(feature.IsES ? "true" : "false")
            .AppendLine(");")
            .Unindent()
            .AppendLine("}");

        return builder.ToString();
    }

    public static string BuildBindingsManager(List<GLFeature> features)
    {
        IndentedStringBuilder builder = new();

        builder
            .AppendHeader(TypeHelpers.BINDINGS_NAMESPACE, features.Any(feature => feature.IsExtension) ? 
                [$"{TypeHelpers.BINDINGS_NAMESPACE}.Extensions"] : null)
            .AppendLine()
            .AppendLine($"internal static unsafe class GLBindingsManager")
            .AppendLine("{")
            .Indent()
            .AppendLine("internal static void Load()")
            .AppendLine("{")
            .Indent();

        foreach (GLFeature feature in features)
        {
            string className = TypeHelpers.GetClassName(feature);
            builder
                .Append("if (QGL.IsFeatureSupported(").Append(className).AppendLine(".FeatureInfo))")
                .Indent().Append(className).AppendLine(".Load();").Unindent();
        }

        builder
            .Unindent()
            .AppendLine("}")
            .AppendLine()
            .AppendLine("internal static void Unload()")
            .AppendLine("{")
            .Indent();

        foreach (GLFeature feature in features)
        {
            builder
                .Append(TypeHelpers.GetClassName(feature))
                .AppendLine(".Unload();");
        }

        builder
            .Unindent()
            .AppendLine("}")
            .Unindent()
            .AppendLine("}");

        return builder.ToString();
    }

    public static string BuildTypes(CParserContext context)
    {
        IndentedStringBuilder builder = new();

        builder
            .AppendHeader(TypeHelpers.BINDINGS_NAMESPACE)
            .AppendLine()
            .AppendLine($"public static unsafe class GLTypes")
            .AppendLine("{")
            .Indent();

        foreach (CConstant @const in context.Constants)
            builder.AppendConstant(@const);

        if (context.Constants.Count > 0) 
            builder.AppendLine();

        foreach (CDefinition definition in context.Definitions)
            builder.AppendDefinition(definition).AppendLine();

        foreach (CEnum @enum in context.Enums)
            builder.AppendEnum(@enum).AppendLine();

        foreach (CStruct @struct in context.Structs)
            builder.AppendStruct(@struct).AppendLine();

        builder
            .Unindent()
            .AppendLine("}");

        return builder.ToString();
    }
}

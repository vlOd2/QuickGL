using QGLBindingsGen.CParsing;
using QGLBindingsGen.GLRegistry;

namespace QGLBindingsGen.Generate;

internal static partial class Generator
{
    public static void BuildFunctionPtrs(IndentedStringBuilder builder, CParserContext ctx)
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
                .Append("QGL.GetGLProcAddress(").Append('"').Append(func.Name).Append('"').AppendLine(");");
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
            builder.Append('_').Append(func.Name).Append(" = null;");
        }

        builder
            .Unindent()
            .AppendLine("}");
    }

    //public static string Generate(CParserContext ctx, string name, string @namespace, string procAddrFunc)
    //{
    //    StringBuilder builder = new();

    //    GenerateFileHeader(builder, @namespace);
    //    builder.AppendLine();

    //    if (ctx.Definitions.Count > 0 || ctx.Structs.Count > 0 || ctx.Enums.Count > 0)
    //    {
    //        GenerateOtherTypes(ctx, builder);
    //        builder.AppendLine();
    //    }

    //    builder.AppendLine($"public static unsafe class {name}");
    //    builder.AppendLine("{");
    //    GenerateConstants(ctx, builder);
    //    builder.AppendLine();
    //    GenerateFunctionPtrs(ctx, builder, procAddrFunc);
    //    builder.AppendLine();
    //    GenerateFunctionWrappers(ctx, builder);
    //    builder.AppendLine("}");

    //    return builder.ToString();
    //}

    //public static string GenerateGLFeature(GLFeature feature, string @namespace)
    //{
    //    StringBuilder builder = new();

    //    GenerateFileHeader(builder, @namespace);
    //    builder.AppendLine();

    //    if (feature.ParserContext.Structs.Count > 0 || feature.ParserContext.Definitions.Count > 0)
    //    {
    //        GenerateOtherTypes(feature.ParserContext, builder);
    //        builder.AppendLine();
    //    }

    //    builder.AppendLine($"public static unsafe class {GeneratorHelpers.GetClassName(feature)}");
    //    builder.AppendLine("{");
    //    GenerateConstants(feature.ParserContext, builder);
    //    builder.AppendLine();
    //    GenerateFunctionPtrs(feature.ParserContext, builder, "QGL.GetGLProcAddress");
    //    builder.AppendLine();
    //    GenerateFunctionWrappers(feature.ParserContext, builder);
    //    builder.AppendLine();
    //    builder.Append($"    internal static QGLFeature FeatureInfo => ");
    //    builder.AppendLine($"new(\"{feature.Name}\", {(feature.IsExtension ? "true" : "false")}, {(feature.IsES ? "true" : "false")});");
    //    builder.AppendLine("}");

    //    return builder.ToString();
    //}

    public static string GenerateGLBindingsMgr(List<GLFeature> features, string ns)
    {
        IndentedStringBuilder builder = new();

        builder
            .AppendHeader(ns, features.Any(feature => feature.IsExtension) ? [$"{ns}.Extensions"] : null)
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
            builder.AppendLine($"if (QGL.IsFeatureSupported({className}.FeatureInfo)) {className}.Load();");
        }

        builder
            .Unindent()
            .AppendLine("}")
            .AppendLine()
            .AppendLine("internal static void Unload()")
            .AppendLine("{")
            .Indent();

        foreach (GLFeature feature in features)
            builder.AppendLine($"        {TypeHelpers.GetClassName(feature)}.Unload();");

        builder
            .Unindent()
            .AppendLine("}")
            .Unindent()
            .AppendLine("}");

        return builder.ToString();
    }
}

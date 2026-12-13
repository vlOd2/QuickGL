using QGLBindingsGen.CParsing;
using QGLBindingsGen.Parser;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Xml;

namespace QGLBindingsGen.OpenGL;

internal record GLParsedRegistry(CParserContext BaseContext, List<GLFeature> Features);

internal static partial class GLRegistryParser
{
    [GeneratedRegex(@"\bGLenum\b")]
    private static partial Regex EnumArgTypePattern();

    private static void ParseEnums(CParserContext ctx, XmlDocument root)
    {
        Dictionary<string, Dictionary<string, string>> enums = [];
        CType eType = new("int");

        foreach (XmlElement enm in root.GetElementsByTagName("enum"))
        {
            string name = enm.GetAttribute("name").Trim();
            string rawValue = enm.GetAttribute("value").Trim();
            (CType type, string value) = CTypeConverter.ProcessConstant(rawValue);

            if (type == null)
                continue;

            if (type.Name != "int")
                eType = type;

            string[] groups = enm.GetAttribute("group").Trim().Split(',',
                StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            if (groups.Length == 0)
            {
                if (enm.ParentNode is not XmlElement parent)
                {
                    Logger.Error($"Enum has no group and no parent: {name}");
                    continue;
                }

                string group = parent.GetAttribute("group").Trim() is string s && !string.IsNullOrWhiteSpace(s) ? s : null;

                if (group == null)
                {
                    string start = parent.GetAttribute("start").Trim();
                    string end = parent.GetAttribute("end").Trim();
                    string vendor = parent.GetAttribute("vendor").Trim();
                    int _start = start.StartsWith("0x") ? int.Parse(start[2..], NumberStyles.HexNumber) : int.Parse(start);
                    int _end = end.StartsWith("0x") ? int.Parse(end[2..], NumberStyles.HexNumber) : int.Parse(end);
                    group = $"Ven_{vendor}_0x{_start:X}_0x{_end:X}";
                }

                groups = [group];
            }

            groups = [.. groups.Select(s => $"GL{s}")];

            foreach (string group in groups)
            {
                if (!enums.TryGetValue(group, out Dictionary<string, string> groupVals))
                    enums[group] = groupVals = [];

                if (groupVals.ContainsKey(name))
                    Logger.Warn($"Enum {name} is already added to group (will be overridden): {group}");

                groupVals[name] = value;
            }
        }

        foreach (KeyValuePair<string, Dictionary<string, string>> enm in enums)
        {
            if (!ctx.CheckSymbol(enm.Key))
                continue;

            ctx.Enums.Add(new CEnum(enm.Key, eType, enm.Value));
        }
    }

    private static void ParseTypes(CParserContext ctx, XmlDocument root)
    {
        List<XmlElement> allTypes = [];

        foreach (XmlElement types in root.GetElementsByTagName("types"))
            foreach (XmlElement type in types.GetElementsByTagName("type"))
                allTypes.Add(type);

        foreach (XmlElement type in allTypes)
        {
            CTypeAlias alias = CTypeAlias.Parse(type.InnerText);

            if (alias == null)
                continue;

            ctx.TypeAliases.Add(alias);
        }
         
        foreach (XmlElement type in allTypes)
        {
            CDefinition callback = CDefinition.ParseCallback(ctx, type.InnerText);

            if (callback == null || !ctx.CheckSymbol(callback.Name))
                continue;

            ctx.Definitions.Add(callback);
        }
    }

    private static void ParseCommands(CParserContext ctx, XmlDocument root)
    {
        string ParseArgType(XmlNode node)
        {
            string type = node.Value?.Trim() ?? "";

            foreach (XmlNode child in node.ChildNodes)
            {
                if (child.Name == "name")
                    continue;
                type += child.InnerText;
            }

            if (EnumArgTypePattern().Match(type) is { Success: true } && node.Attributes["group"] is XmlAttribute group)
            {
                string enumType = $"GL{group.Value}";

                if (ctx.Enums.FirstOrDefault(e => e.Name == enumType) is not null)
                    type = EnumArgTypePattern().Replace(type, enumType);
                else
                    Logger.Warn($"Argument type is enum but the enum type was not found: {enumType[2..]}");
            }

            return type.Trim();
        }

        foreach (XmlElement commands in root.GetElementsByTagName("commands"))
        {
            foreach (XmlElement cmd in commands.GetElementsByTagName("command"))
            {
                XmlNode protoElem = cmd.SelectSingleNode("proto");

                if (protoElem == null)
                    continue;

                XmlNode nameElem = protoElem.SelectSingleNode("name");

                if (nameElem == null)
                    continue;

                string args = "";

                foreach (XmlElement arg in cmd.GetElementsByTagName("param"))
                {
                    XmlNode aNameElem = arg.SelectSingleNode("name");

                    if (aNameElem == null)
                        continue;

                    args += $"{ParseArgType(arg)} {aNameElem.InnerText.Trim()}, ";
                }

                if (args.Length != 0)
                    args = args[..^2];

                string name = nameElem.InnerText.Trim();
                string retType = ParseArgType(protoElem);

                if (!ctx.CheckSymbol(name))
                    continue;

                ctx.Functions.Add(new CFunction(ctx, name, retType, args));
            }
        }
    }

    private static CParserContext BuildFeature(CParserContext baseCtx, XmlElement feature)
    {
        CParserContext context = new(baseCtx);

        foreach (CFunction func in context.Functions)
            context.RemoveSymbol(func.Name);
        context.Functions.Clear();

        foreach (XmlElement require in feature.GetElementsByTagName("require"))
        {
            // TODO: generate only the required enums instead of ALL
            //foreach (XmlElement enm in require.GetElementsByTagName("enum"))
            //{
            //    string name = enm.GetAttribute("name").Trim();
            //}

            foreach (XmlElement cmd in require.GetElementsByTagName("command"))
            {
                string name = cmd.GetAttribute("name").Trim();

                foreach (CFunction func in baseCtx.Functions)
                {
                    if (func.Name == name)
                    {
                        if (context.CheckSymbol(func.Name))
                            context.Functions.Add(func);
                        break;
                    }
                }
            }
        }

        return context;
    }

    public static async Task<GLParsedRegistry> Parse(string[] registryData, List<string> allowedFeatures, List<string> allowedExt)
    {
        XmlDocument root = new();
        root.Load(new StringReader(string.Join('\n', registryData)));

        CParserContext baseCtx = new();
        List<GLFeature> features = [];

        await TaskRunner.Run("Parse enums", () => ParseEnums(baseCtx, root));
        await TaskRunner.Run("Parse types", () => ParseTypes(baseCtx, root));
        await TaskRunner.Run("Parse commands", () => ParseCommands(baseCtx, root));

        await TaskRunner.Run("Build features", () =>
        {
            foreach (XmlElement feature in root.GetElementsByTagName("feature"))
            {
                string name = feature.GetAttribute("name").Trim();
                string api = feature.GetAttribute("api").Trim();

                if (allowedFeatures != null && !allowedFeatures.Contains(name))
                    return;

                CParserContext ctx = BuildFeature(baseCtx, feature);
                features.Add(new GLFeature(name, false, api.Contains("gles"), ctx));
            }
        });

        await TaskRunner.Run("Build extensions", () =>
        {
            foreach (XmlElement extension in root.GetElementsByTagName("extension"))
            {
                string name = extension.GetAttribute("name").Trim();

                if (allowedExt != null && !allowedExt.Contains(name))
                {
                    foreach (string pattern in allowedExt)
                    {
                        if (!pattern.StartsWith("@/"))
                            continue;

                        if (Regex.IsMatch(name, pattern[2..]))
                            goto passed;
                    }
                    continue;
                }

            passed:
                string[] supportedAPI = extension.GetAttribute("supported").Trim().Split('|');
                bool isEs = !supportedAPI.Contains("gl") && !supportedAPI.Contains("glcore");
                CParserContext ctx = BuildFeature(baseCtx, extension);
                features.Add(new GLFeature(name, true, isEs, ctx));
            }
        });

        return new(baseCtx, features);
    }
}

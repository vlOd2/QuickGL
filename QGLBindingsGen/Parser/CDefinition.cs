using QGLBindingsGen.Parser;
using System.Text.RegularExpressions;

namespace QGLBindingsGen.CParsing;

// represents opaque structs or function pointers (callbacks)
internal partial class CDefinition(string name, CFunction callback)
{
    public string Name = name;
    public CFunction Callback = callback;

    #region Pattern
    [GeneratedRegex(@"typedef struct ([a-zA-Z0-9_*]+) ([a-zA-Z0-9_*]+);")]
    public static partial Regex OpaqueStructPattern();

    [GeneratedRegex(@"typedef\s*?([a-zA-Z0-9_ *]+)\(\s*?\*\s*([a-zA-Z0-9_]+)\)\((.*)\)\s*?;")]
    private static partial Regex CallbackPattern();
    #endregion

    public static CDefinition ParseOpaqueStruct(string line)
    {
        Match match = OpaqueStructPattern().Match(line);

        if (!match.Success)
            return null;

        return new(match.Groups[2].Value.Trim(), null);
    }

    public static CDefinition ParseCallback(CParserContext ctx, string line)
    {
        Match match = CallbackPattern().Match(line);

        if (!match.Success)
            return null;

        string name = match.Groups[2].Value.Trim();
        string returnType = match.Groups[1].Value.Trim();
        string args = match.Groups[3].Value.Trim();

        return new(name, new CFunction(ctx, name, returnType, args));
    }
}

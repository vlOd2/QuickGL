using System.Text.RegularExpressions;

namespace QGLBindingsGen.CParsing;

internal partial class CTypeAlias(string name, string actualType)
{
    public string Name = name;
    public string ActualType = actualType;

    [GeneratedRegex(@"typedef\s*?([a-zA-Z0-9_ *]+?)\s*?([a-zA-Z0-9_]+)\s*?;")]
    private static partial Regex AliasPattern();

    public static CTypeAlias Parse(string line)
    {
        Match match = AliasPattern().Match(line);

        if (!match.Success)
            return null;

        string name = match.Groups[2].Value.Trim();
        string aliasedtype = match.Groups[1].Value.Trim();

        return new(name, aliasedtype);
    }
}

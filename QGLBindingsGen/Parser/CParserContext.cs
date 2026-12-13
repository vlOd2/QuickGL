using QGLBindingsGen.CParsing;

namespace QGLBindingsGen.Parser;

internal class CParserContext
{
    public CTypeConverter TypeConv { get; init; }
    public readonly Dictionary<string, string> TypeMap = [];
    public readonly List<string> RemoveWords = [];
    public readonly List<CConstant> Constants = [];
    public readonly List<CDefinition> Definitions = [];
    public readonly List<CTypeAlias> TypeAliases = [];
    public readonly List<CStruct> Structs = [];
    public readonly List<CEnum> Enums = [];
    public readonly List<string> UnknownTypes = [];
    public readonly List<CFunction> Functions = [];
    private readonly List<string> declaredSymbols = [];

    public CParserContext()
    {
        TypeConv = new(this);
    }

    public CParserContext(CParserContext from) : this()
    {
        RemoveWords.AddRange(from.RemoveWords);
        Constants.AddRange(from.Constants);
        Definitions.AddRange(from.Definitions);
        TypeAliases.AddRange(from.TypeAliases);
        Structs.AddRange(from.Structs);
        Enums.AddRange(from.Enums);
        UnknownTypes.AddRange(from.UnknownTypes);
        Functions.AddRange(from.Functions);
        declaredSymbols.AddRange(from.declaredSymbols);
    }

    public bool CheckSymbol(string name)
    {
        if (declaredSymbols.Contains(name))
        {
            Logger.Warn($"Symbol \"{name}\" is already declared");
            return false;
        }
        declaredSymbols.Add(name);
        return true;
    }

    public void RemoveSymbol(string name) => declaredSymbols.Remove(name);
}

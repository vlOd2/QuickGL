using QGLBindingsGen.CParsing;

namespace QGLBindingsGen.GLRegistry;

internal class GLFeature(string name, bool isExtension, bool isEs, CParserContext ctx)
{
    public string Name = name;
    public bool IsExtension = isExtension;
    public bool IsES = isEs;
    public CParserContext ParserContext = ctx;
}

namespace QuickGL;

internal class QGLFeature(string name, bool isExt, bool isGLES)
{
    public string Name { get; private set; } = name;
    public bool IsExtension { get; private set; } = isExt;
    public bool IsGLES { get; private set; } = isGLES;

    public static void VerifyFunc(nint funcPtr)
    {
        if (funcPtr == 0)
            throw new InvalidOperationException("API has not been loaded");
    }
}
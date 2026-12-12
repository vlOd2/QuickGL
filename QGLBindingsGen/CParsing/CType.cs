namespace QGLBindingsGen.CParsing;

internal class CType(string name, int pointerCount = 0, string nativeConvertedName = null)
{
    public string Name = name;
    public int PointerCount = pointerCount;
    public string NativeConvertedName = nativeConvertedName;

    public override string ToString() => Name + "".PadRight(PointerCount, '*');
}

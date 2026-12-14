using System.Runtime.InteropServices;
using System.Text;

namespace QuickGL;

[Obsolete("QGLString will be soon replaced with managed string wrappers")]
internal unsafe class QGLString : IDisposable
{
    private static readonly List<QGLString> pool = [];
    private nint data;
    private readonly bool notOwned;
    public int Length { get; private set; }
    public string Data => Marshal.PtrToStringAnsi(data);
    public byte* RawData => (byte*)data;

    public QGLString(byte* data)
    {
        ArgumentNullException.ThrowIfNull(data, nameof(data));
        this.data = (nint)data;
        int idx = 0;
        while (data[idx++] != 0x00) ;
        Length = idx - 1;
        notOwned = true;
    }

    public QGLString(string data)
    {
        ArgumentNullException.ThrowIfNull(data, nameof(data));
        this.data = Marshal.StringToHGlobalAnsi(data);
        Length = Encoding.ASCII.GetByteCount(data);
    }

    public QGLString(int size)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(size, 0, nameof(size));
        data = Marshal.AllocHGlobal(size);
        Length = size;
    }

    ~QGLString()
    {
        Dispose(false);
    }

    public static implicit operator byte*(QGLString str) => str.RawData;

    public static implicit operator string(QGLString str) => str.Data;

    public static implicit operator QGLString(byte* data) => new(data);

    public static implicit operator QGLString(string data) => new(data);

    public override int GetHashCode() => Data.GetHashCode();

    public override string ToString() => Data;

    protected virtual void Dispose(bool disposing)
    {
        if (notOwned || data == nint.Zero)
            return;
        Marshal.FreeHGlobal(data);
        data = nint.Zero;
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}
using QuickGL.Bindings;
using System.Runtime.InteropServices;
using static QuickGL.Bindings.GLTypes;

namespace QuickGL.Test;

public class QGLTest
{
    private readonly ITestOutputHelper output;
    private readonly List<nint> nativeStrings = [];
    private static GCHandle testHandle;

    public QGLTest(ITestOutputHelper output)
    {
        this.output = output;
        testHandle = GCHandle.Alloc(this, GCHandleType.Normal);
    }

    private static nint AlwaysNullLoader(string _) => 0;

    private static unsafe nint NullStringOnlyLoader(string str)
    {
        [UnmanagedCallersOnly]
        static byte* glGetString(GLStringName name) => null;

        if (str != "glGetString")
            return 0;

        return (nint)(delegate* unmanaged<GLStringName, byte*>)&glGetString;
    }

    private static unsafe nint InvalidVersionStringOnlyLoader(string str)
    {
        [UnmanagedCallersOnly]
        static byte* glGetString(GLStringName name)
        {
            if (testHandle.Target is not QGLTest test)
                throw new Exception("Test handle is invalid?");

            string s = name switch
            {
                GLStringName.GL_VERSION => "VeryInvalidVersion",
                _ => null
            };

            if (s == null)
                return null;

            nint ptr = Marshal.StringToHGlobalAnsi(s);
            test.nativeStrings.Add(ptr);
            return (byte*)ptr;
        }

        if (str != "glGetString")
            return 0;

        return (nint)(delegate* unmanaged<GLStringName, byte*>)&glGetString;
    }

    private static unsafe nint NullExtensionsStringOnlyLoader(string str)
    {
        [UnmanagedCallersOnly]
        static byte* glGetString(GLStringName name)
        {
            if (testHandle.Target is not QGLTest test)
                throw new Exception("Test handle is invalid?");

            string s = name switch
            {
                GLStringName.GL_VERSION => "VeryInvalidVersion",
                _ => null
            };

            if (s == null)
                return null;

            nint ptr = Marshal.StringToHGlobalAnsi(s);
            test.nativeStrings.Add(ptr);
            return (byte*)ptr;
        }

        if (str != "glGetString")
            return 0;

        return (nint)(delegate* unmanaged<GLStringName, byte*>)&glGetString;
    }

    private static unsafe nint ValidStringOnlyLoader(string str)
    {
        [UnmanagedCallersOnly]
        static byte* glGetString(GLStringName name)
        {
            if (testHandle.Target is not QGLTest test)
                throw new Exception("Test handle is invalid?");

            string s = name switch
            {
                GLStringName.GL_VERSION => "1.0 MyVendor",
                GLStringName.GL_EXTENSIONS => "MyExtension1 MyExtension2 MyExtension3",
                _ => null
            };

            if (s == null)
                return null;

            nint ptr = Marshal.StringToHGlobalAnsi(s);
            test.nativeStrings.Add(ptr);
            return (byte*)ptr;
        }

        if (str != "glGetString")
            return 0;

        return (nint)(delegate* unmanaged<GLStringName, byte*>)&glGetString;
    }

    [Fact] 
    public void InitNoLoader() => Assert.Throws<ArgumentNullException>(() => QGL.Init(null));

    [Fact] 
    public void InitAlwaysNullLoader()
    {
        try
        {
            Assert.Throws<GLException>(() => QGL.Init(AlwaysNullLoader));
        }
        finally
        {
            QGL.Destroy();
        }
    }

    [Fact]
    public void InitNullStringOnlyLoader()
    {
        try
        {
            Assert.Throws<GLException>(() => QGL.Init(NullStringOnlyLoader));
        }
        finally
        {
            QGL.Destroy();
        }
    }

    [Fact]
    public void InitInvalidVersionStringOnlyLoader()
    {
        try
        {
            Assert.Throws<GLException>(() => QGL.Init(InvalidVersionStringOnlyLoader));
        }
        finally
        {
            QGL.Destroy();
            foreach (nint str in nativeStrings)
                Marshal.FreeHGlobal(str);
            nativeStrings.Clear();
        }
    }

    [Fact]
    public void InitNullExtensionsStringOnlyLoader()
    {
        try
        {
            Assert.Throws<GLException>(() => QGL.Init(NullExtensionsStringOnlyLoader));
        }
        finally
        {
            QGL.Destroy();
            foreach (nint str in nativeStrings)
                Marshal.FreeHGlobal(str);
            nativeStrings.Clear();
        }
    }

    [Fact]
    public void InitValidStringOnlyLoader()
    {
        try
        {
            QGL.Init(ValidStringOnlyLoader);
            Assert.True(QGL.IsInitialized);
            Assert.False(QGL.IsGLESContext);
            Assert.True(QGL.IsVersionAvailable(1, 0));
            Assert.Equal(1, QGL.MajorVersion);
            Assert.Equal(0, QGL.MinorVersion);
            Assert.Equal(["MyExtension1", "MyExtension2", "MyExtension3"], QGL.SupportedExtensions);
            Assert.Throws<InvalidOperationException>(() => GL10.glViewport(0, 0, 0, 0));
        }
        finally
        {
            QGL.Destroy();
            foreach (nint str in nativeStrings)
                Marshal.FreeHGlobal(str);
            nativeStrings.Clear();
        }
    }
}

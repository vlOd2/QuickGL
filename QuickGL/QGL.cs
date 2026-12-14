using QuickGL.Bindings;

namespace QuickGL;

public static partial class QGL
{
    /// <summary>
    /// Indicates if QuickGL has been initialized
    /// </summary>
    public static bool IsInitialized => initialized;

    /// <summary>
    /// Indicates if the current context is for OpenGL ES
    /// </summary>
    public static bool IsGLESContext { get; private set; }

    /// <summary>
    /// The major version of the current OpenGL context
    /// </summary>
    public static int MajorVersion { get; private set; }

    /// <summary>
    /// The minor version of the current OpenGL context
    /// </summary>
    public static int MinorVersion { get; private set; }

    /// <summary>
    /// List of all available OpenGL extensions
    /// </summary>
    public static string[] SupportedExtensions { get; private set; }

    /// <summary>
    /// Initializes QuickGL and loads OpenGL functions
    /// </summary>
    /// <param name="loader">the OpenGL function loader</param>
    /// <param name="gles">is the current context a ES one</param>
    public static void Init(QGLGetProcAddress loader, bool gles = false)
    {
        if (initialized)
            throw new GLException("Already initialized");
        ArgumentNullException.ThrowIfNull(loader, nameof(loader));

        initialized = true;
        IsGLESContext = gles;
        glLoader = loader;

        ParseVersion();
        GLBindingsManager.Load();
    }

    /// <summary>
    /// Checks if the given OpenGL feature version can be used
    /// </summary>
    /// <param name="major">the major part of the version</param>
    /// <param name="minor">the minor part of the version</param>
    /// <returns>true if the version can be used, false if otherwise</returns>
    /// <exception cref="GLException">if not initialized or no context is found</exception>
    public static bool IsVersionAvailable(int major, int minor)
    {
        CheckState();
        return MajorVersion > major || (MajorVersion == major && MinorVersion >= minor);
    }

    /// <summary>
    /// Gets a function pointer to an OpenGL function.
    /// This will call the passed in loader function.
    /// Usually trying to resolve invalid/unvailable GL functions will return an undefined value
    /// </summary>
    /// <param name="name">the name of the function</param>
    /// <returns>the pointer to the native function</returns>
    public static nint GetProcAddress(string name)
    {
        CheckState();
        return glLoader(name);
    }

    /// <summary>
    /// Cleans up QuickGL and releases any unmanaged resources
    /// </summary>
    public static void Destroy()
    {
        GLBindingsManager.Unload();
        glLoader = null;
        MajorVersion = MinorVersion = 0;
        initialized = false;
    }
}
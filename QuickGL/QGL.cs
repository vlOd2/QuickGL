using QuickGL.Bindings;
using System.Text.RegularExpressions;
using static QuickGL.Bindings.GLTypes;
using static QuickGL.Bindings.GLTypes.GLStringName;
using static QuickGL.Bindings.GLTypes.GLGetPName;

namespace QuickGL;

public static unsafe partial class QGL
{
    internal static bool initialized;
    internal static QGLGetProcAddress glLoader;

    #region Properties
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
    public static int GLVersionMajor { get; private set; }
    /// <summary>
    /// The minor version of the current OpenGL context
    /// </summary>
    public static int GLVersionMinor { get; private set; }
    /// <summary>
    /// List of all available OpenGL extensions
    /// </summary>
    public static string[] SupportedExtensions { get; private set; }
    #endregion

    [GeneratedRegex(@"(\d)\.(\d)(?:\.\d)?(?= )")]
    private static partial Regex GLVersionRegex();

    /// <summary>
    /// Initializes QuickGL<br/>
    /// You may omit a loader if you do not want to use OpenGL
    /// </summary>
    /// <param name="loader">the OpenGL function loader, or null</param>
    /// <param name="gles">is the current context for gles</param>
    public static void Init(QGLGetProcAddress loader, bool gles = false)
    {
        if (initialized)
            throw new GLException("Already initialized");
        initialized = true;
        IsGLESContext = gles;
        glLoader = loader;
    }

    private static void PerformContextChecks()
    {
        if (!initialized)
            throw new GLException("Not initialized");
    }

    /// <summary>
    /// Loads OpenGL/GLES functions
    /// </summary>
    /// <exception cref="GLException"></exception>
    public static void LoadGL()
    {
        PerformContextChecks();
        if (glLoader == null)
            throw new GLException("Invalid GL loader function");
        ParseGLVersion();
        GLBindingsManager.Load();
    }

    #region GL context helpers
    private static void ParseGLVersion()
    {
        GL10._glGetString = (delegate* unmanaged<GLStringName, byte*>)GetGLProcAddress("glGetString");

        if (GL10._glGetString == null)
            throw new GLException("Could not initialize OpenGL");

        byte* versionRaw = GL10._glGetString(GL_VERSION);

        if (versionRaw == null)
            throw new GLException("Could not figure out OpenGL version");

        using QGLString version = new(versionRaw);
        Match match = GLVersionRegex().Match(version);

        if (!match.Success)
            throw new GLException("Could not parse OpenGL version");

        GLVersionMajor = int.Parse(match.Groups[1].Value);
        GLVersionMinor = int.Parse(match.Groups[2].Value);

        if (GLVersionMajor >= 3)
        {
            GL30._glGetStringi = (delegate* unmanaged<GLStringName, uint, byte*>)GetGLProcAddress("glGetStringi");
            GL10._glGetIntegerv = (delegate* unmanaged<GLGetPName, int*, void>)GetGLProcAddress("glGetIntegerv");

            if (GL30._glGetStringi == null || GL10._glGetIntegerv == null)
                throw new GLException("Could not figure out OpenGL extensions");

            int count;
            GL10._glGetIntegerv(GL_NUM_EXTENSIONS, &count);

            List<string> ext = [];

            for (int i = 0; i < count; i++)
            {
                using QGLString str = new(GL30._glGetStringi(GL_EXTENSIONS, (uint)i));
                ext.Add(str.Data);
            }

            SupportedExtensions = [.. ext];
        }
        else
        {
            byte* extensionsRaw = GL10._glGetString(GL_EXTENSIONS);

            if (extensionsRaw == null)
                throw new GLException("Could not figure out OpenGL extensions");

            using QGLString extensions = new(extensionsRaw);
            SupportedExtensions = ((string)extensions).Trim().Split(" ");
        }
    }

    internal static bool IsFeatureSupported(QGLFeature feature)
    {
        if (feature.IsGLES != IsGLESContext)
            return false;
        if (feature.IsExtension)
            return SupportedExtensions.Contains(feature.Name.Trim());
        string[] featureVer = feature.Name.Split('_')[^2..];
        if (featureVer.Length != 2)
            throw new ArgumentException("Invalid feature version");
        if (!int.TryParse(featureVer[0], out int majorVer) || !int.TryParse(featureVer[1], out int minorVer))
            throw new ArgumentException("Could not parse feature version");
        return IsGLVersionAvailable(majorVer, minorVer);
    }

    /// <summary>
    /// Checks if the given OpenGL version can be used
    /// </summary>
    /// <param name="major">the major part of the version</param>
    /// <param name="minor">the minor part of the version</param>
    /// <returns>true if the version can be used, false if otherwise</returns>
    /// <exception cref="GLException">if not initialized or no context is found</exception>
    public static bool IsGLVersionAvailable(int major, int minor)
    {
        PerformContextChecks();
        return GLVersionMajor > major || (GLVersionMajor == major && GLVersionMinor >= minor);
    }
    #endregion

    /// <summary>
    /// Gets the native pointer to an OpenGL function<br />
    /// Attempting to resolve invalid/unavailable functions will return an undefined value
    /// </summary>
    /// <param name="name">the name of the function</param>
    /// <returns>the pointer to the native function</returns>
    public static nint GetGLProcAddress(string name)
    {
        PerformContextChecks();
        if (glLoader == null)
            throw new GLException("Invalid GL loader function");
        return glLoader(name);
    }

    /// <summary>
    /// Cleans up QuickGL and releases any unmanaged resources
    /// </summary>
    public static void Destroy()
    {
        GLBindingsManager.Unload();
        glLoader = null;
        GLVersionMajor = GLVersionMinor = 0;
        initialized = false;
    }
}
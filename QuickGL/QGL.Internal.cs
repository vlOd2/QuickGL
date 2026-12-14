using QuickGL.Bindings;
using System.Text.RegularExpressions;
using static QuickGL.Bindings.GLTypes;
using static QuickGL.Bindings.GLTypes.GLStringName;
using static QuickGL.Bindings.GLTypes.GLGetPName;

namespace QuickGL;

// TODO: remove QGLString
#pragma warning disable CS0618 // Type or member is obsolete

public static unsafe partial class QGL
{
    internal static bool initialized;
    internal static QGLGetProcAddress glLoader;

    [GeneratedRegex(@"(\d)\.(\d)(?:\.\d)?(?= )")]
    private static partial Regex GLVersionRegex();

    private static void CheckState()
    {
        if (!initialized)
            throw new GLException("Not initialized");

        if (glLoader == null)
            throw new GLException("Invalid GL loader function");
    }

    private static void ParseVersion()
    {
        GL10._glGetString = (delegate* unmanaged<GLStringName, byte*>)GetProcAddress("glGetString");

        if (GL10._glGetString == null)
            throw new GLException("Could not initialize OpenGL");

        byte* versionRaw = GL10._glGetString(GL_VERSION);

        if (versionRaw == null)
            throw new GLException("Could not figure out OpenGL version");

        using QGLString version = new(versionRaw);
        Match match = GLVersionRegex().Match(version);

        if (!match.Success)
            throw new GLException("Could not parse OpenGL version");

        MajorVersion = int.Parse(match.Groups[1].Value);
        MinorVersion = int.Parse(match.Groups[2].Value);

        if (MajorVersion >= 3)
        {
            GL30._glGetStringi = (delegate* unmanaged<GLStringName, uint, byte*>)GetProcAddress("glGetStringi");
            GL10._glGetIntegerv = (delegate* unmanaged<GLGetPName, int*, void>)GetProcAddress("glGetIntegerv");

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

        return IsVersionAvailable(majorVer, minorVer);
    }
}

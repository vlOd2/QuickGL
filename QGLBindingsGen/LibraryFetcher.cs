namespace QGLBindingsGen;

internal static class LibraryFetcher
{
    private static readonly HttpClient Client = new();

    public static async Task<string[]> FetchFile(string fileName, string url)
    {
        List<string> lines;

        if (!File.Exists(fileName))
        {
            StringReader reader = new(await Client.GetStringAsync(url));
            lines = [];

            while (await reader.ReadLineAsync() is string line)
                lines.Add(line);

            await File.WriteAllLinesAsync(fileName, lines);
        }
        else
            lines = [.. await File.ReadAllLinesAsync(fileName)];

        return [.. lines];
    }

    public static Task<string[]> FetchGLRegistry()
        => FetchFile("gl.xml", "https://raw.githubusercontent.com/KhronosGroup/OpenGL-Registry/refs/heads/main/xml/gl.xml");
}
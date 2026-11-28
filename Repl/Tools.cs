using System.Reflection;
using System.Text;

namespace Repl;

internal static class Tools
{
    internal static string WriteControlFile(string name)
    {
        var a = Assembly.GetExecutingAssembly();

        using var stream = a.GetManifestResourceStream($"Repl.Programs.{name}.txt");
        if (stream is null)
        {
            throw new Exception($"Cannot find resource: {name}");
        }

        string content;

        using (var reader = new StreamReader(stream, Encoding.UTF8))
        {
            content = reader.ReadToEnd();
        }

        var pathname = Path.GetTempFileName();
        File.WriteAllText(pathname, content);

        return pathname;
    }
}
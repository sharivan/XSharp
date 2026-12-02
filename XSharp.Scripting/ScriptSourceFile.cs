using System.Text;

namespace XSharp.Scripting;

/// <summary>Bounded UTF-8 source loading for trusted hosts and package readers. Does not execute code.</summary>
public static class ScriptSourceFile
{
    public static string Read(Stream stream, int characterLimit)
    {
        ArgumentNullException.ThrowIfNull(stream);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(characterLimit);
        using var reader = new StreamReader(stream, new UTF8Encoding(false, true), true, 4096, leaveOpen: true);
        var source = new StringBuilder();
        var buffer = new char[4096];
        int count;
        while ((count = reader.Read(buffer, 0, buffer.Length)) != 0)
        {
            if (source.Length > characterLimit - count)
                throw new ScriptException("Script source limit exceeded.");
            source.Append(buffer, 0, count);
        }
        return source.ToString();
    }
}

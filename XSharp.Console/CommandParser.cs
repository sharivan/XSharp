using System.Text;

namespace XSharp.CommandConsole;

/// <summary>Source-style command lists: quoted tokens, semicolons/newlines and // comments outside quotes.</summary>
public static class CommandParser
{
    public static IReadOnlyList<CommandArguments> Parse(string text)
    {
        if (text.Length > 262144 || text.Contains('\0'))
            throw new ConsoleCommandException("Console command buffer is too large or invalid.");
        var result = new List<CommandArguments>();
        var tokens = new List<string>();
        var token = new StringBuilder();
        var raw = new StringBuilder();
        bool quote = false, started = false;
        void Token()
        {
            if (started)
            {
                tokens.Add(token.ToString());
                token.Clear();
                started = false;
            }
        }
        void Command()
        {
            Token();
            if (tokens.Count > 64)
                throw new ConsoleCommandException("A command has too many arguments.");
            if (tokens.Count != 0)
                result.Add(new(tokens.ToArray(), raw.ToString().Trim()));
            tokens.Clear();
            raw.Clear();
            if (result.Count > 4096)
                throw new ConsoleCommandException("Too many queued commands.");
        }
        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            if (!quote && c == '/' && i + 1 < text.Length && text[i + 1] == '/')
            {
                while (i < text.Length && text[i] != '\n')
                    i++;
                Command();
                continue;
            }
            if (!quote && c is ';' or '\r' or '\n')
            {
                Command();
                continue;
            }
            raw.Append(c);
            if (c == '\\' && quote && i + 1 < text.Length && text[i + 1] is '"' or '\\')
            {
                char escaped = text[++i];
                token.Append(escaped);
                raw.Append(escaped);
                started = true;
                continue;
            }
            if (c == '"')
            {
                quote = !quote;
                started = true;
                continue;
            }
            if (!quote && char.IsWhiteSpace(c))
            {
                Token();
                continue;
            }
            token.Append(c);
            started = true;
        }
        if (quote)
            throw new ConsoleCommandException("Unterminated quoted string.");
        Command();
        return result;
    }
    public static string Quote(string text)
    {
        return '"' + text.Replace("\\", "\\\\").Replace("\"", "\\\"") + '"';
    }
}

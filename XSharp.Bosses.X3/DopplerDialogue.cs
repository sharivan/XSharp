using System.Text;

namespace XSharp.Bosses.X3;

internal static class DopplerDialogue
{
    // English messages $1A-$1C and $4A-$4C. Strip portrait, delay and speaker commands,
    // retaining the ROM's text, hard line breaks and page boundaries.
    internal static string Decode(byte[] data, ref int cursor)
    {
        var pages = new List<string>();
        var page = new StringBuilder();
        while (cursor < data.Length)
        {
            int code = data[cursor++];
            if (code is 0x81 or 0x82)
            {
                if (page.Length > 0) pages.Add(page.ToString().Trim());
                if (code == 0x82) return string.Join("\n---\n", pages);
                page.Clear();
            }
            else if (code == 0x80)
            {
                if (page.Length > 0 && page[^1] != '\n') page.Append('\n');
            }
            else if (code == 0x89) cursor += 2;
            else if (code is 0x86 or 0x87 or 0x88 or 0x8B) cursor++;
            else if (code is >= 32 and < 127) page.Append((char)code);
        }
        throw new InvalidDataException("Unterminated Doppler message.");
    }
}

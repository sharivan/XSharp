using System.Globalization;
using System.Text.Json;
using XSharp.LevelEditing;

namespace XSharp.Editor;

internal static class AsepriteImportCommand
{
    private const string Usage =
        "Usage: XSharpLevelEditor --import-aseprite <source.ase|source.aseprite|source.json> <output.xanim> " +
        "[--image <sheet.png>] [--pivot <x> <y>] [--columns <count>] [--overwrite]";

    internal static int Run(string[] args, TextWriter output, TextWriter error)
    {
        if (args is ["--import-aseprite", "--help"])
        {
            output.WriteLine(Usage);
            return 0;
        }

        AsepriteImportOptions options;
        try
        {
            if (args.Length < 3 || args[1].StartsWith("--", StringComparison.Ordinal) || args[2].StartsWith("--", StringComparison.Ordinal))
                throw new ArgumentException("Supply an Aseprite source file and a destination manifest.");
            options = ParseOptions(args);
        }
        catch (ArgumentException ex)
        {
            error.WriteLine(ex.Message);
            error.WriteLine(Usage);
            return 2;
        }

        try
        {
            var result = AsepriteImporter.Import(args[1], args[2], options);
            output.WriteLine(JsonSerializer.Serialize(result));
            return 0;
        }
        catch (Exception ex)
        {
            error.WriteLine("Aseprite import failed. " + ex.Message);
            return 1;
        }
    }

    private static AsepriteImportOptions ParseOptions(string[] args)
    {
        bool overwrite = false;
        string? image = null;
        int? pivotX = null, pivotY = null, columns = null;
        var seen = new HashSet<string>(StringComparer.Ordinal);
        for (int i = 3; i < args.Length; i++)
        {
            string option = args[i];
            if (!seen.Add(option)) throw new ArgumentException($"Duplicate option '{option}'.");
            string Value()
            {
                if (++i >= args.Length || args[i].StartsWith("--", StringComparison.Ordinal) || string.IsNullOrWhiteSpace(args[i]))
                    throw new ArgumentException($"Missing value for '{option}'.");
                return args[i];
            }
            int Number()
            {
                if (!int.TryParse(Value(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int result))
                    throw new ArgumentException($"Expected a whole number for '{option}'.");
                return result;
            }
            switch (option)
            {
                case "--image":
                    image = Value();
                    break;
                case "--pivot":
                    pivotX = Number();
                    pivotY = Number();
                    break;
                case "--columns":
                    columns = Number();
                    if (columns < 1) throw new ArgumentException("The column count must be positive.");
                    break;
                case "--overwrite":
                    overwrite = true;
                    break;
                default:
                    throw new ArgumentException($"Unknown option '{option}'.");
            }
        }
        if (image != null && !Path.GetExtension(args[1]).Equals(".json", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Use --image only with a JSON sprite sheet.");
        return new AsepriteImportOptions(overwrite, image, pivotX, pivotY, columns);
    }
}

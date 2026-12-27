using System.Text.RegularExpressions;
using System.Xml.Linq;
using Xunit;

namespace XSharp.LevelEditing.Tests;

/// <summary>Guard the CodeDOM-incompatible constructs behind the reported VS InitializeComponent failure.</summary>
public sealed class DesignerSourceTests
{
    [Theory]
    [InlineData("LevelEditorForm")]
    [InlineData("AsepriteImportForm")]
    [InlineData("MusicPickerForm")]
    [InlineData("ResourceEditorForm")]
    [InlineData("ResourceBrowserForm")]
    [InlineData("TerrainEditorForm")]
    [InlineData("TextAssetForm")]
    [InlineData("RenameEntityForm")]
    [InlineData("TiledMapImportForm")]
    public void FormsHaveDesignerResourcesMetadataAndConventionalInitialization(string name)
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (root != null && !File.Exists(Path.Combine(root.FullName, "XSharp.sln"))) root = root.Parent;
        Assert.NotNull(root);
        string folder = Path.Combine(root.FullName, "XSharpLevelEditor");
        string primary = Path.Combine(folder, "Editor", name + ".cs");
        string designer = Path.Combine(folder, "Editor", name + ".Designer.cs");
        string resources = Path.Combine(folder, "Editor", name + ".resx");
        Assert.True(File.Exists(primary)); Assert.True(File.Exists(resources));
        var project = XDocument.Load(Path.Combine(folder, "XSharpLevelEditor.csproj"));
        Assert.Contains(project.Descendants("Compile"), e => (string?)e.Attribute("Update") == "Editor/" + name + ".cs" && (string?)e.Element("SubType") == "Form");
        Assert.Contains(project.Descendants("Compile"), e => (string?)e.Attribute("Update") == "Editor/" + name + ".Designer.cs" && (string?)e.Element("DependentUpon") == name + ".cs");
        Assert.Contains(project.Descendants("EmbeddedResource"), e => (string?)e.Attribute("Update") == "Editor/" + name + ".resx" && (string?)e.Element("DependentUpon") == name + ".cs");
        string source = File.ReadAllText(designer);
        Assert.Empty(Unsupported(source));
        Assert.Contains("InitializeComponent();", File.ReadAllText(primary));
    }

    [Fact]
    public void GuardRejectsOriginalFactoryAndLambdaStyle()
    {
        const string broken = "private void InitializeComponent() { var panel = new Panel { Dock = DockStyle.Fill }; button.Click += (_, _) => Save(); foreach (var tool in tools) Add(tool); }";
        Assert.Contains("inferred locals", Unsupported(broken));
        Assert.Contains("anonymous handlers", Unsupported(broken));
        Assert.Contains("control flow", Unsupported(broken));
    }

    private static string[] Unsupported(string source)
    {
        // Ignore comments and string contents; a control caption may legitimately contain these words.
        string tokens = Regex.Replace(source, "//[^\\r\\n]*|/\\*[\\s\\S]*?\\*/|\"(?:\\\\.|[^\"\\\\])*\"", " ");
        var method = Regex.Match(tokens, @"\bvoid\s+InitializeComponent\s*\(\s*\)\s*\{");
        Assert.True(method.Success, "Missing InitializeComponent.");
        int start = method.Index + method.Length, end = start, braces = 1;
        while (end < tokens.Length && braces > 0) { char c = tokens[end++]; if (c == '{') braces++; else if (c == '}') braces--; }
        string body = tokens[start..(end - 1)];
        var issues = new List<string>();
        if (Regex.IsMatch(body, @"\bvar\s+")) issues.Add("inferred locals");
        if (body.Contains("=>")) issues.Add("anonymous handlers");
        if (Regex.IsMatch(body, @"\b(foreach|while|for)\s*\(")) issues.Add("control flow");
        if (Regex.IsMatch(body, @"\bnew\s*\(")) issues.Add("target-typed constructors");
        if (Regex.IsMatch(body, @"\(\s*\[")) issues.Add("collection expressions");
        if (body.Contains("MenuAction(") || body.Contains("SettingsButton(")) issues.Add("UI factories");
        return issues.ToArray();
    }
}

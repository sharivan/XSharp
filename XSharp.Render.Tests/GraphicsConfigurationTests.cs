#nullable enable

using System.Configuration;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Xml.Linq;
using XSharp.Engine;
using Xunit;

namespace XSharp.Render.Tests;

public sealed class GraphicsConfigurationTests
{
    private const string SectionName = "ProgramConfiguratinSection";
    private const string TypeName = "XSharp.Engine.ProgramConfiguratinSection";
    private sealed class SettingsSdl : SdlEngine { protected override string RendererDriver => "direct3d11"; }

    [Theory]
    [InlineData("sdl", "XSharpDX9")]
    [InlineData("dx9", "XSharpSDL")]
    [InlineData("sdl", "XSharpSDL")]
    [InlineData("dx9", "XSharpDX9")]
    public void ExistingRendererConfigurationsLoadRepeatedlyAndKeepTheirValues(string driver, string owner)
    {
        WithConfiguration(driver, $"<configSections><section name='{SectionName}' type='{TypeName}, {owner}'/></configSections>" +
            $"<appSettings><add key='retained' value='user setting'/></appSettings><{SectionName} left='229' top='16' width='900' height='700' currentSaveSlot='99' showInfoText='false'/>",
            (engine, config, path, form) =>
            {
                byte[] original = File.ReadAllBytes(path);
                Invoke(engine, "LoadConfig", config); Invoke(engine, "LoadConfig", config);
                Assert.Equal(original, File.ReadAllBytes(path));
                Assert.Equal(99, engine.CurrentSaveSlot); Assert.Equal(229, form.Left); Assert.Equal(16, form.Top);
                engine.CurrentSaveSlot = 42;
                Invoke(engine, "SaveConfig", config);
                var reopened = Open(path);
                Assert.Equal("user setting", reopened.AppSettings.Settings["retained"].Value);
                var section = reopened.Sections[SectionName];
                Assert.Equal(900, section.ElementInformation.Properties["width"].Value);
                Assert.Equal(700, section.ElementInformation.Properties["height"].Value);
                Assert.Equal(false, section.ElementInformation.Properties["showInfoText"].Value);
                Assert.Equal(42, section.ElementInformation.Properties["currentSaveSlot"].Value);
                Assert.Single(XDocument.Load(path).Root!.Element("configSections")!.Elements("section"), e => (string?)e.Attribute("name") == SectionName);
            });
    }

    [Theory]
    [InlineData("sdl")]
    [InlineData("dx9")]
    public void ANewConfigurationCreatesOnlyOneSectionAcrossRepeatedLoadAndSave(string driver)
    {
        WithConfiguration(driver, "", (engine, config, path, form) =>
        {
            Invoke(engine, "LoadConfig", config); Invoke(engine, "LoadConfig", config);
            Invoke(engine, "SaveConfig", config);
            Assert.NotNull(Open(path).Sections[SectionName]);
            Assert.Single(XDocument.Load(path).Root!.Element("configSections")!.Elements("section"), e => (string?)e.Attribute("name") == SectionName);
        });
    }

    [Fact]
    public void LegacyAssemblyQualifiedNamesResolveToOneSharedSectionType()
    {
        Assert.Same(typeof(DX9Engine).Assembly.GetType(TypeName, true), typeof(SdlEngine).Assembly.GetType(TypeName, true));
    }

    private static Configuration Open(string path) => ConfigurationManager.OpenMappedExeConfiguration(new ExeConfigurationFileMap { ExeConfigFilename = path }, ConfigurationUserLevel.None);
    private static void Invoke(BaseEngine engine, string operation, Configuration config)
    {
        var type = engine is SdlEngine ? typeof(SdlEngine) : typeof(DX9Engine);
        try { type.GetMethod(operation, BindingFlags.Instance | BindingFlags.NonPublic, null, [typeof(Configuration)], null)!.Invoke(engine, [config]); }
        catch (TargetInvocationException error) when (error.InnerException != null) { ExceptionDispatchInfo.Capture(error.InnerException).Throw(); }
    }
    private static void WithConfiguration(string driver, string xml, Action<BaseEngine, Configuration, string, Form> action)
    {
        string root = Path.GetFullPath(Path.Combine(Path.GetTempPath(), "xsharp-render-config-" + Guid.NewGuid().ToString("N")));
        Directory.CreateDirectory(root);
        string file = Path.Combine(root, "host.config");
        File.WriteAllText(file, "<?xml version='1.0'?><configuration>" + xml + "</configuration>");
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                using var form = new Form { ShowInTaskbar = false };
                BaseEngine engine = driver == "sdl" ? new SettingsSdl() : new DX9Engine();
                (driver == "sdl" ? typeof(SdlEngine) : typeof(DX9Engine)).GetProperty("Control")!.SetValue(engine, form);
                action(engine, Open(file), file, form);
            }
            catch (Exception error) { failure = error; }
        });
        thread.SetApartmentState(ApartmentState.STA); thread.Start();
        bool completed = thread.Join(TimeSpan.FromSeconds(30));
        if (completed && Directory.Exists(root)) Directory.Delete(root, true);
        Assert.True(completed, "Configuration test timed out.");
        if (failure != null) ExceptionDispatchInfo.Capture(failure).Throw();
    }
}

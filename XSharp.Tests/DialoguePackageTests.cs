using System.IO.Compression;
using System.Text;
using XSharp.Dialogs;
using XSharp.Engine.IO;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class DialoguePackageTests
{
    [Fact]
    public void LevelRetainsValidatedDialogueSourcesAndImagesWithoutRendererOrRom()
    {
        using var stream = LevelPackageTests.Archive(LevelPackageTests.Fixture());
        using (var zip = new ZipArchive(stream, ZipArchiveMode.Update, true))
        {
            using (var writer = new StreamWriter(zip.CreateEntry("Dialogs/Capsule.md").Open(), new UTF8Encoding(false)))
                writer.Write(":::language en-US\nEnter!\n:::language pt-BR\nEntre!");
            using var image = zip.CreateEntry("Dialogs/Images/portrait.png").Open(); image.Write([1, 2, 3]);
        }
        stream.Position = 0; var package = LevelPackage.Read(stream);
        Assert.Contains("Entre!", package.DialogueSources["Dialogs/Capsule.md"]);
        Assert.Equal(new byte[] { 1, 2, 3 }, package.DialogueImages["Dialogs/Images/portrait.png"]);
        package.ValidateForRuntime();
    }

    [Fact]
    public void DialogueAssetNamesCannotSilentlyReplaceAnotherTranslationFileByCasing()
    {
        using var stream = LevelPackageTests.Archive(LevelPackageTests.Fixture());
        using (var zip = new ZipArchive(stream, ZipArchiveMode.Update, true))
            foreach (string name in new[] { "Dialogs/Test.md", "Dialogs/test.md" })
            {
                using var writer = new StreamWriter(zip.CreateEntry(name).Open()); writer.Write("Hello.");
            }
        stream.Position = 0;
        Assert.Throws<InvalidDataException>(() => LevelPackage.Read(stream));
    }

    [Fact]
    public void SelectedDocumentRetainsUnicodePagesThroughBinaryState()
    {
        var selected = LocalizedDialogue.Parse(":::language en-US\nHello!\n:::language pt-BR\n# Dr. Light\nOlá!\n---\nAté logo.").Resolve("pt-BR");
        using var bytes = new MemoryStream(); using var serializer = new BinarySerializer(bytes);
        serializer.WriteObject(selected.Document); bytes.Position = 0;
        var restored = Assert.IsType<DialogueDocument>(serializer.ReadObject()); serializer.Resolve();
        Assert.Equal("Olá!", restored.Pages[0].Blocks[1].Text);
        Assert.Equal("Até logo.", restored.Pages[1].Blocks[0].Text);
    }
}

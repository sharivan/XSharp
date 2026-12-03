using XSharp.Dialogs;
using Xunit;

namespace XSharp.Tests;

public sealed class DialogueDocumentTests
{
    [Fact]
    public void MarkdownPagesPreserveUnicodeTextHeadingsAndLocalImages()
    {
        var document = DialogueDocument.Parse("# Dr. Light\n\nOlá, X!\nEntre na cápsula.\n\n![Light](Dialogs/Images/light.png)\n---\nReady!");
        Assert.Equal(2, document.Pages.Length);
        Assert.Equal(new DialogueBlock(DialogueBlockKind.Heading, "Dr. Light"), document.Pages[0].Blocks[0]);
        Assert.Equal("Olá, X!\nEntre na cápsula.", document.Pages[0].Blocks[1].Text);
        Assert.Equal(new DialogueBlock(DialogueBlockKind.Image, "Light", "Dialogs/Images/light.png"), document.Pages[0].Blocks[2]);
        Assert.Equal("Ready!", Assert.Single(document.Pages[1].Blocks).Text);
        Assert.Throws<ArgumentException>(() => DialogueDocument.Parse("![bad](../../../outside.png)"));
        Assert.Throws<ArgumentException>(() => DialogueDocument.Parse("![bad](https://example.com/image.png)"));
    }

    [Fact]
    public void PlainTextDefaultsToUnitedStatesEnglishAndLocalizedSourcesFallBackToIt()
    {
        var plain = LocalizedDialogue.Parse("Enter this capsule, X.");
        Assert.Equal("en-US", plain.Resolve("pt-BR").Language);
        var source = LocalizedDialogue.Parse(":::language en-US\nEnter this capsule.\n:::language pt-BR\nEntre nesta cápsula.\n:::language ja\nカプセルに入ってください。");
        Assert.Contains("Entre", source.Resolve("pt-br").Document.Pages[0].Blocks[0].Text);
        Assert.Equal("ja", source.Resolve("ja-JP").Language);
        Assert.Equal("en-US", source.Resolve("fr-FR").Language);
        Assert.Equal("en-US", LocalizedDialogue.NormalizeLanguage(null));
        Assert.Equal("en-US", LocalizedDialogue.NormalizeLanguage(""));
        Assert.Throws<System.IO.InvalidDataException>(() => LocalizedDialogue.Parse(":::language en-US\nA\n:::language en-US\nB"));
        Assert.Throws<System.IO.InvalidDataException>(() => LocalizedDialogue.Parse(":::language pt-BR\nSem fallback."));
    }

    [Fact]
    public void LocalizationWalksEveryParentBeforeUsingTheDefault()
    {
        var source = LocalizedDialogue.Parse(":::language en-US\nHello.\n:::language zh\n你好。");
        Assert.Equal("zh", source.Resolve("zh-Hans-CN").Language);
        Assert.Equal("en-US", source.Resolve(null).Language);
    }
}

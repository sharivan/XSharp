using System.Text;
using System.Text.Json.Nodes;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed class X3CapsuleDialoguePresentationTests
{
    private static byte[] Asset(string name) => File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Fixtures/Capsules",name));
    private static X3CapsuleDialoguePresentation.Data Read(JsonNode? manifest=null,byte[]? font=null)
    {
        using var stream=new MemoryStream(manifest==null ? Asset("ArmorCapsuleDialogueX3.json") : Encoding.UTF8.GetBytes(manifest.ToJsonString()));
        return X3CapsuleDialoguePresentation.Read(stream,font??Asset("ArmorCapsuleFontX3.bin"),Asset("ArmorCapsuleTextPaletteX3.bin"));
    }
    [Fact]
    public void PreparedPackageContainsEverySourceMessageAndDetachedNativeArt()
    {
        var data=Read(); Assert.Equal(11,data.Programs.Count);
        Assert.Equal(2304,data.Font.Length); Assert.Equal(32,data.Palette.Length);
        foreach(var program in data.Programs.Values) Assert.True(new X3CapsuleDialogueTextControl(program).Active);
    }
    [Theory]
    [InlineData("Game")] [InlineData("FontAsset")] [InlineData("HardwareLayer")]
    [InlineData("FontSha256")] [InlineData("ProgramSha256")] [InlineData("MissingMessage")] [InlineData("DuplicateMessage")]
    public void MalformedPackageIsRejectedBeforeAnyGraphicsResourceIsCreated(string kind)
    {
        var json=JsonNode.Parse(Asset("ArmorCapsuleDialogueX3.json"))!;
        switch(kind)
        {
            case "Game":json["Game"]="X2";break;
            case "FontAsset":json["Font"]!["FontAsset"]="external.bin";break;
            case "HardwareLayer":json["Font"]!["HardwareLayer"]="BG2";break;
            case "FontSha256":json["Font"]!["FontSha256"]="bad";break;
            case "ProgramSha256":json["Messages"]![0]!["Sha256"]="bad";break;
            case "MissingMessage":json["Messages"]!.AsArray().RemoveAt(0);break;
            case "DuplicateMessage":json["Messages"]!.AsArray().Add(json["Messages"]![0]!.DeepClone());break;
        }
        Assert.Throws<InvalidDataException>(() => Read(json));
    }
}

using XSharp.Tools.Enemies;
using Xunit;
namespace EnemyExtractor.Tests;

public sealed class TornadoFangExtractorTests
{
    [X3RomFact]
    public void PlayerDirectoryIsDistinctFromEnemyProjectilesAndRetainsBothFangControllers()
    {
        var rom=RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        var p=PlayerWeaponExtractor.Read(rom,PlayerWeaponExtractor.TornadoFangId);
        Assert.Equal(0x13,p.SpriteAssembly);Assert.Equal(42,p.Images.Length);Assert.Equal(15,p.Animations.Length);
        Assert.Contains(p.Source,s=>s.Address==0x01A9F6&&s.Length==0x28C);
        Assert.Contains(p.Source,s=>s.Address==0x01BE58&&s.Length==0x23D);
        Assert.Equal(new[]{0x50,0x110},p.Palettes.Select(c=>c.Resource));
        Assert.Equal(new[]{176,144},p.Palettes.Select(c=>c.CgramColorIndex));
        Assert.Equal(new byte[]{2,0,32},p.Animations[13].Entries[0]);
        Assert.Equal(new byte[]{2,128,38},p.Animations[14].Entries[^1]);
        Assert.All(p.Images,i=>Assert.Equal(5,i.Uploads.Length));
        Assert.DoesNotContain(p.Source,s=>s.Address==0x80F8D8);
    }
    [X3RomFact]
    public void ExportIsDeterministicAndResolvesEveryBaseAndChargedPhaseTile()
    {
        var rom=RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        string root=Path.Combine(Path.GetTempPath(),"xsharp-tornado-export-"+Guid.NewGuid().ToString("N"));
        try
        {
            string a=Path.Combine(root,"a"),b=Path.Combine(root,"b");
            PlayerWeaponExtractor.Export(rom,PlayerWeaponExtractor.TornadoFangId,a);
            PlayerWeaponExtractor.Export(rom,PlayerWeaponExtractor.TornadoFangId,b);
            var names=Directory.GetFiles(a).Select(Path.GetFileName).Order().ToArray();
            Assert.Equal(14,names.Length);
            foreach(string name in names!)Assert.Equal(File.ReadAllBytes(Path.Combine(a,name)),File.ReadAllBytes(Path.Combine(b,name)));
            foreach(var (stem,count) in new[]{("TornadoFangX3",42),("TornadoFangChargeX3",48)})
            {
                using var json=System.Text.Json.JsonDocument.Parse(File.ReadAllText(Path.Combine(a,stem+".json")));
                var frames=json.RootElement.GetProperty("Frames");Assert.Equal(count,frames.GetArrayLength());
                foreach(var frame in frames.EnumerateArray())Assert.Equal(0,frame.GetProperty("MissingTiles").GetArrayLength());
            }
            Assert.Contains("namespace XSharp.Engine.Players;",File.ReadAllText(Path.Combine(a,"X3TornadoFangData.g.cs")));
            // AB9B reads both velocity words before it tests a zero duration.
            var motion = Convert.FromHexString(PlayerWeaponExtractor.Read(rom,PlayerWeaponExtractor.TornadoFangId)
                .Source.Single(span => span.Address == 0x06BA32).Hex);
            Assert.Contains("Motion = [" + string.Join(",", motion.Skip(4).Take(40)) + "];",
                File.ReadAllText(Path.Combine(a,"X3TornadoFangData.g.cs")));
            Assert.Contains("BaseCost = 256;",File.ReadAllText(Path.Combine(a,"X3TornadoFangData.g.cs")));
            Assert.Contains("ChargedExtraCost = 512;",File.ReadAllText(Path.Combine(a,"X3TornadoFangData.g.cs")));
        }
        finally{if(Directory.Exists(root))Directory.Delete(root,true);}
    }
    private sealed class X3RomFactAttribute:FactAttribute
    {
        public X3RomFactAttribute()
        {if(!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))Skip="Set XSHARP_TEST_ROM_X3 to the supported local X3 USA ROM.";}
    }
}

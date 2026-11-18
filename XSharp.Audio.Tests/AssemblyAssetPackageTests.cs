using System.Reflection;
using System.Text.Json;
using XSharp.Assets;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Sound;
using Xunit;

namespace XSharp.Audio.Tests;

public sealed partial class ManifestIntegrationTests
{
    [Fact]
    public void AssemblyPackagesContainOnlyDataAndCanSupplyAnyProfileResource()
    {
        var assembly=Assembly.Load("XSharp.AssetFixture");
        Assert.Empty(assembly.DefinedTypes);
        Assert.DoesNotContain(assembly.GetReferencedAssemblies(),a=>a.Name!.StartsWith("XSharp"));
        var package=new AssemblyAssetPackage(assembly);
        using(var json=JsonDocument.Parse(package.Open("Profiles/fixture.json"))) Assert.Equal(1,json.RootElement.GetProperty("schema").GetInt32());
        var mounts=new AssetPackageCollection(); mounts.Add(package);
        Assert.True(mounts.Contains("Profiles/./fixture.json"));
        Assert.Throws<InvalidOperationException>(()=>mounts.Add(package)); Assert.Single(mounts.Packages);
        Assert.Throws<ArgumentException>(()=>mounts.Open("../escape"));
        Assert.Throws<ArgumentException>(()=>mounts.Open("C:/escape"));
        engine.RegisterAssetAssembly(assembly);
        var player=engine.LoadPlayerProfileAsset("Profiles/X1/player.json");
        Assert.Equal("x1",player.Physics.Name);
        Assert.Equal(OriginalGame.X1,player.Buster.SourceGame);
        Assert.Equal(new XSharp.Engine.Players.NativeAudioCue(OriginalGame.X1, 0x29),
            player.Audio.ResolveCollection(XSharp.Engine.Players.CollectionAudioAction.HeartTank, OriginalGame.X3));
        var defaults=new AssemblyAssetPackage(Assembly.Load("XSharp.Assets.Common"));
        Assert.DoesNotContain(typeof(BaseEngine).Assembly.GetManifestResourceNames(),n=>n.EndsWith("Sprites.X.Weapons.png"));
        Assert.Empty(Assembly.Load("XSharp.Assets.Common").DefinedTypes);
        Assert.True(defaults.Contains("Sprites.X.Weapons.png"));
        using(var json=JsonDocument.Parse(engine.OpenAssetForPrecache("Profiles/fixture.json"))) Assert.Equal(2,json.RootElement.GetProperty("palette").GetArrayLength());
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.LevelAssetsPrecached))!.SetValue(engine,true);
        Assert.Throws<InvalidOperationException>(()=>engine.RegisterAssetAssembly(assembly));
        Assert.Throws<InvalidOperationException>(()=>engine.OpenAssetForPrecache("Profiles/fixture.json"));
    }

    [Fact]
    public void NativeManifestLoopsAndThreeAudioFormatsLoadFromAnAssemblyWithoutLooseAssets()
    {
        string root=Path.Combine(Path.GetTempPath(),"xsharp-absent-assets-"+Guid.NewGuid().ToString("N"));
        Assert.False(Directory.Exists(root));
        var channels=Enumerable.Range(0,8).Select(_=>new SilentChannel()).ToArray();
        try
        {
            engine.SoundAssetsDirectory=root;
            Set("soundChannels",channels.Cast<SoundChannel>().ToList());
            Assert.False(engine.PrecacheNativeSoundContext(OriginalGame.X1));
            engine.RegisterAssetAssembly(Assembly.Load("XSharp.AssetFixture"));
            Assert.True(engine.PrecacheNativeSoundContext(OriginalGame.X1));
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.LevelAssetsPrecached))!.SetValue(engine,true);
            for(byte id=0;id<3;id++)
            {
                Assert.True(engine.PlayNativeSound(OriginalGame.X1,id,"assembly fixture","test",channelIndex:1));
                var stream=channels[1].Stream;
                Assert.Equal(2000L*stream.Source.Stream.BlockAlign,stream.LoopPoint);
                Assert.Equal(id,stream.Source.Metadata.Id);
            }
            Assert.False(Directory.Exists(root));
            Assert.Null(channels[0].Stream.Source); Assert.Null(channels[3].Stream.Source);
        }
        finally { foreach(var c in channels)c.Dispose(); }
    }
}

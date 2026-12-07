using System.Reflection;
using System.Text.Json;
using Moq;
using Moq.Protected;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Graphics;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void WeaponHudUsesDistinctPrecachedNativeFramesAndCustomOverrideWithoutRuntimeAssetAccess()
    {
        var mock=Mock.Get(engine);
        mock.Protected().Setup<SpriteSheet>("CreateSpriteSheet",ItExpr.IsAny<bool>(),ItExpr.IsAny<bool>()).Returns(()=>new Sheet());
        int textureLoads=0;
        mock.Setup(e=>e.CreateImageTextureFromStream(It.IsAny<Stream>(),It.IsAny<bool>())).Returns((Stream stream,bool memory)=>
        {
            textureLoads++;byte[] header=new byte[24];stream.ReadExactly(header);
            var texture=new Mock<ITexture>();
            texture.SetupGet(t=>t.Width).Returns(System.Buffers.Binary.BinaryPrimitives.ReadInt32BigEndian(header.AsSpan(16,4)));
            texture.SetupGet(t=>t.Height).Returns(System.Buffers.Binary.BinaryPrimitives.ReadInt32BigEndian(header.AsSpan(20,4)));
            return texture.Object;
        });
        engine.RegisterAssetAssembly(typeof(WeaponHudIconTests).Assembly);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine,
            new DemoGameManager("hud",new LevelDefinition("test",()=>new MemoryStream())));
        var wheel=new SpecialWeaponDefinition("spin_wheel","Spin Wheel",28,1){SourceGame=OriginalGame.X2};
        var chain=new SpecialWeaponDefinition("strike_chain","Strike Chain",28,1){SourceGame=OriginalGame.X2};
        var fang=new SpecialWeaponDefinition("tornado_fang","Tornado Fang",28,1){SourceGame=OriginalGame.X3};
        var custom=new SpecialWeaponDefinition("custom","Custom",28,1){HudIconAsset="HUD/Tests/custom.png"};
        foreach(var weapon in new[]{wheel,chain,fang,custom})engine.RegisterSpecialWeapon(weapon,_=>true);
        var precache=typeof(BaseEngine).GetMethod("PrecacheWeaponHudIcons",BindingFlags.Instance|BindingFlags.NonPublic)!;
        precache.Invoke(engine,null);
        Assert.Equal(3,textureLoads);
        Assert.NotNull(engine.WeaponHudIcon(wheel));Assert.NotNull(engine.WeaponHudIcon(fang));Assert.NotNull(engine.WeaponHudIcon(custom));
        Assert.NotSame(engine.WeaponHudIcon(wheel),engine.WeaponHudIcon(chain));
        Assert.Equal(12,engine.WeaponHudIcon(wheel).SourceBox.Width.Floor());
        Assert.Equal(11,engine.WeaponHudIcon(wheel).SourceBox.Height.Floor());
        Assert.Equal(engine.WeaponHudIcon(wheel).SourceBox.Origin,engine.WeaponHudIcon(wheel).SourceBox.LeftTop);
        Assert.Null(engine.WeaponHudIcon(new("missing","Missing",28,1)));Assert.Null(engine.WeaponHudIcon(null));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.LevelAssetsPrecached))!.SetValue(engine,true);
        foreach(var weapon in new[]{wheel,chain,fang,custom})
        {
            engine.TryUnlockWeapon(weapon.Id);Assert.True(engine.TrySelectWeapon(weapon.Id));
            for(int i=0;i<20;i++)Assert.Same(engine.WeaponHudIcon(weapon),engine.WeaponHudIcon(engine.SelectedSpecialWeapon));
        }
        Assert.Equal(3,textureLoads);
    }
}

public sealed class WeaponHudIconTests
{
    [Theory]
    [InlineData("X1",9)] [InlineData("X2",11)] [InlineData("X3",10)]
    public void EverySourceGameHasAnIndependentValidatedIconCatalog(string game,int count)
    {
        using var stream=typeof(WeaponHudIconTests).Assembly.GetManifestResourceStream($"HUD/{game}/WeaponIcons.json")!;
        var manifest=JsonSerializer.Deserialize<WeaponHudIconAtlas>(stream,new JsonSerializerOptions{PropertyNameCaseInsensitive=true})!;
        manifest.Validate(game);Assert.Equal(count,manifest.Icons.Length);
        Assert.Throws<InvalidDataException>(()=>manifest.Validate(game=="X1"?"X2":"X1"));
        manifest.Icons[1].Weapon=manifest.Icons[0].Weapon;
        Assert.Throws<InvalidDataException>(()=>manifest.Validate(game));
    }
    [Fact]
    public void CustomWeaponsCanDeclareAnIconAndRejectEmptyAssetNames()
    {
        new SpecialWeaponDefinition("custom","Custom",28,1){HudIconAsset="HUD/Custom/drill.png"}.Validate();
        Assert.Throws<ArgumentException>(()=>new SpecialWeaponDefinition("bad","Bad",28,1){HudIconAsset=" "}.Validate());
    }
}

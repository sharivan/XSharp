using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void GigaNativePosesKeepAllFiveLayersOnTheSamePivotWithoutRenderTimeFrameCreation()
    {
        var sheet=new MemorySheet();engine.BuildGigaCrushPlayerGraphics(sheet);
        Assert.Equal(25,sheet.FrameCount);
        for(byte image=99;image<=103;image++)
        {
            var part=new ArmorPartEquipment(OriginalGame.X2);
            Assert.True(engine.TryGetGigaCrushPlayerLayers(image,new(){Helmet=part,Arms=part,Legs=part,Body=part},out var layers));
            var frames=new[]{layers.Base,layers.Arms,layers.Legs,layers.Body};
            Assert.Equal(new[]{64,128,192,256},frames.Select(frame=>frame.SourceBox.Top.Floor()));
            Assert.All(frames,frame=>{Assert.Equal(new Vector(-32,-32),frame.SourceBox.Mins);Assert.Equal(new Vector(32,32),frame.SourceBox.Maxs);});
            Assert.True(engine.TryGetGigaCrushPlayerLayers(image,new(),out var blue));Assert.Equal(0,blue.Base.SourceBox.Top.Floor());
            Assert.Null(blue.Arms);Assert.Null(blue.Legs);Assert.Null(blue.Body);
        }
        Assert.False(engine.TryGetGigaCrushPlayerLayers(98,new(),out _));Assert.Equal(25,sheet.FrameCount);
    }

    [Theory]
    [InlineData(OriginalGame.X2, 30, 1)] [InlineData(OriginalGame.X3, 55, 46)]
    public void NativePoseBindingsRetainTheirOriginalCaptureEvidenceAndAtlasDifferences(OriginalGame game, int captured, int exact)
    {
        using var document = System.Text.Json.JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,
            "Fixtures", "Armor", game.ToString().ToLowerInvariant() + "-pose-map.json")));
        var frames = document.RootElement.GetProperty("frames").EnumerateArray().ToArray();
        Assert.Equal(captured, frames.Length);
        Assert.Equal(exact, frames.Count(frame => frame.GetProperty("mismatchedPixels").GetInt32() == 0));
        foreach (var frame in frames)
        {
            var capture = frame.GetProperty("capture");
            var pose = new NativeArmorPose(game, int.Parse(capture.GetProperty("sheet").GetString()!) is 0x33 or 0x34,
                byte.Parse(capture.GetProperty("image").GetString()!));
            var box = NativeArmorPoseAtlas.Poses[pose];
            var origin = frame.GetProperty("origin");
            Assert.Equal(new Vector(origin[0].GetInt32(), origin[1].GetInt32()), box.Origin);
            var source = frame.GetProperty("sourceBox");
            Assert.True(box.Left <= source[0].GetInt32() && box.Top <= source[1].GetInt32());
            Assert.True(box.Right >= source[0].GetInt32() + source[2].GetInt32());
            Assert.True(box.Bottom >= source[1].GetInt32() + source[3].GetInt32());
            Assert.Equal(int.Parse(capture.GetProperty("cpu_frame").GetString()!) + 1,
                int.Parse(capture.GetProperty("ppu_frame").GetString()!));
            Assert.NotEmpty(frame.GetProperty("assemblies").EnumerateArray());
        }
    }

    [Fact]
    public void NativeFiringPosesUseEachSourceFamilysPivotAndKeepAllFramesPrecached()
    {
        var sheet = new MemorySheet();
        engine.BuildNativePlayerArmorGraphics(sheet);
        int count = sheet.FrameCount;
        Assert.Equal(41, NativeArmorPoseAtlas.Poses.Count);
        foreach (var game in new[] { OriginalGame.X2, OriginalGame.X3 })
        for (byte image = 82; image <= 98; image++)
        {
            var pose = new NativeArmorPose(game, false, image);
            var equipment = new ArmorLoadout { Helmet = new(OriginalGame.X2), Arms = new(game),
                Body = new(OriginalGame.X3), Legs = new(OriginalGame.X3, true) };
            Assert.True(engine.TryGetNativePlayerArmorLayers(pose, equipment, out var layers));
            foreach (var (part, frame) in new[] { (ArmorParts.Helmet, layers.Base), (ArmorParts.Arms, layers.Arms),
                (ArmorParts.Legs, layers.Legs), (ArmorParts.Body, layers.Body) })
            {
                var sourceGame = equipment.Get(part)!.Game;
                var source = NativeArmorPoseAtlas.Poses[pose with { Game = sourceGame }];
                Assert.True(ArmorSpriteAtlas.TrySource(source, part, sourceGame, out var crop, source));
                Assert.Equal(crop, frame.SourceBox);
                Assert.Equal(XSharp.Engine.Consts.HITBOX, frame.Hitbox);
            }
        }
        Assert.Equal(count, sheet.FrameCount); // Selection never creates an asset.
        Assert.False(engine.TryGetNativePlayerArmorLayers(new(OriginalGame.X2, false, 81), ArmorLoadout.Empty, out _));
    }

    [Fact]
    public void UpwardDashHasSevenDistinctNativeFramesAndRetainsUnsupportedHybridPresentation()
    {
        var sheet = new MemorySheet(); engine.BuildNativePlayerArmorGraphics(sheet);
        var equipment = ArmorLoadout.FromParts(ArmorParts.Helmet | ArmorParts.Body | ArmorParts.Arms | ArmorParts.Legs, OriginalGame.X3);
        var frames = new HashSet<XSharp.Engine.Graphics.SpriteSheet.Frame>();
        for (byte image = 22; image <= 28; image++)
        {
            var pose = new NativeArmorPose(OriginalGame.X3, true, image);
            Assert.True(engine.TryGetNativePlayerArmorLayers(pose, equipment, out var layers));
            frames.Add(layers.Base);
            Assert.Equal(NativeArmorPoseAtlas.Poses[pose].Mins, layers.Legs.SourceBox.Mins);
            // There is no original X2 upward pose to translate by panel offset.
            Assert.False(engine.TryGetNativePlayerArmorLayers(pose, equipment with { Body = new(OriginalGame.X2) }, out _));
        }
        Assert.Equal(7, frames.Count);
    }

    [Fact]
    public void DashArmorHaloDoesNotCaptureThePreviousPoseOrTheNextPanel()
    {
        var dash=new Box(48,348,34,341,38,26);
        var cell=ArmorSpriteAtlas.PoseCell(dash,[new Box(4,335,28,31),dash,new Box(76,335,37,31)]);
        Assert.Equal(new Box(33,337,41,32),cell);
        Assert.True(ArmorSpriteAtlas.TrySource(dash,ArmorParts.Legs,OriginalGame.X2,out var crop,cell));
        Assert.Equal((cell.Left+473,cell.Top+1107),(crop.Left,crop.Top));
        Assert.Equal(cell.LeftTop-dash.Origin,crop.Mins);
        Assert.Equal(cell.RightBottom-dash.Origin,crop.Maxs);
        Assert.Equal(dash.Origin+new Vector(473,1107),crop.Origin);
    }

    [Fact]
    public void PlayerArmorPrecacheUsesNeighborBoundsWithoutMovingTheDashPivot()
    {
        var source = new MemorySheet();
        var dash = source.AddFrame(new Box(48, 348, 34, 341, 38, 26), Box.EMPTY_BOX);
        source.AddFrame(new Box(4, 335, 28, 31), Box.EMPTY_BOX);
        source.AddFrame(new Box(76, 335, 37, 31), Box.EMPTY_BOX);
        var armor = new MemorySheet();
        engine.BuildPlayerArmorGraphics(source, armor);
        foreach (var game in new[] { OriginalGame.X1, OriginalGame.X2, OriginalGame.X3 })
        {
            var part = new ArmorPartEquipment(game);
            var equipment = new ArmorLoadout { Helmet = part, Arms = part, Legs = part, Body = part };
            Assert.True(engine.TryGetPlayerArmorLayers(dash, equipment, out var layers));
            foreach (var frame in new[] { layers.Base, layers.Arms, layers.Legs, layers.Body })
            {
                Assert.Equal(new Vector(-15, -11), frame.SourceBox.Mins);
                Assert.Equal(new Vector(26, 21), frame.SourceBox.Maxs);
                Assert.Equal(dash.Hitbox, frame.Hitbox);
            }
        }
    }
    [Theory]
    [InlineData(OriginalGame.X1,0)] [InlineData(OriginalGame.X2,473)] [InlineData(OriginalGame.X3,947)]
    public void ArmorAtlasPreservesThePosePivotAndSelectsEverySourceFamily(OriginalGame game,int column)
    {
        var source=new Box(234,32,226,29,30,34);
        foreach(var (slot,row) in new[]{(ArmorParts.Helmet,369),(ArmorParts.Arms,738),(ArmorParts.Legs,1107),(ArmorParts.Body,1476)})
        {
            Assert.True(ArmorSpriteAtlas.TrySource(source,slot,game,out var result));
            Assert.Equal(source.Origin+new Vector(column,row),result.Origin);
            Assert.Equal(source.Mins-new Vector(4,4),result.Mins);
            Assert.Equal(source.Maxs+new Vector(4,4),result.Maxs);
        }
    }

    [Fact]
    public void EveryMixedArmorCombinationReusesPrecachedFramesAndOrdersBodyOverArmsAndBoots()
    {
        var source=new MemorySheet();var frame=source.AddFrame(new Box(234,32,226,29,30,34),new Box(-4,-8,8,16));
        var armor=new MemorySheet();engine.BuildPlayerArmorGraphics(source,armor);
        Assert.Equal(12,armor.FrameCount);
        ArmorPartEquipment? Part(int value)=>value==0?null:new((OriginalGame)(value-1));
        int checkedCases=0;
        for(int helmet=0;helmet<4;helmet++)for(int arms=0;arms<4;arms++)for(int legs=0;legs<4;legs++)for(int body=0;body<4;body++)
        {
            var equipment=new ArmorLoadout {Helmet=Part(helmet),Arms=Part(arms),Legs=Part(legs),Body=Part(body)};
            bool present=engine.TryGetPlayerArmorLayers(frame,equipment,out var layers);
            Assert.Equal(equipment.Parts!=ArmorParts.None,present);
            if(present)
            {
                Assert.Equal(helmet==0,ReferenceEquals(frame,layers.Base));
                Assert.Equal(arms!=0,layers.Arms!=null);Assert.Equal(legs!=0,layers.Legs!=null);Assert.Equal(body!=0,layers.Body!=null);
                if(arms!=0)Assert.Equal(frame.SourceBox.Top+738-4,layers.Arms.SourceBox.Top);
                if(legs!=0)Assert.Equal(frame.SourceBox.Top+1107-4,layers.Legs.SourceBox.Top);
                if(body!=0)Assert.Equal(frame.SourceBox.Top+1476-4,layers.Body.SourceBox.Top);
            }
            checkedCases++;
        }
        Assert.Equal(256,checkedCases);Assert.Equal(12,armor.FrameCount);
    }

    [Fact]
    public void X3BodyArmsAndEnhancedBootsSelectAllThreeVisibleLayersWithoutAHelmet()
    {
        var source=new MemorySheet();var frame=source.AddFrame(new Box(234,32,226,29,30,34),Box.EMPTY_BOX);
        var armor=new MemorySheet();engine.BuildPlayerArmorGraphics(source,armor);
        var equipment=new ArmorLoadout {Body=new(OriginalGame.X3),Arms=new(OriginalGame.X3),Legs=new(OriginalGame.X3,true)};
        Assert.True(engine.TryGetPlayerArmorLayers(frame,equipment,out var layers));Assert.Same(frame,layers.Base);
        foreach(var layer in new[]{layers.Arms,layers.Legs,layers.Body})
        {
            Assert.NotNull(layer);Assert.Equal(frame.SourceBox.Left+947-4,layer.SourceBox.Left);
            Assert.Equal(frame.Hitbox,layer.Hitbox);
        }
    }
}

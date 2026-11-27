using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.IO;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class ArmorTerrainSourceTests
{
    [Fact]
    public void ControlledNativeHeadPauseAndBootProbeMatchTheirRetainedStates()
    {
        string root = Path.Combine(AppContext.BaseDirectory,"Fixtures","Armor");
        byte[] data = File.ReadAllBytes(Path.Combine(root,"x1-armor-terrain.csv"));
        using var receipt = JsonDocument.Parse(File.ReadAllText(Path.Combine(root,"x1-armor-terrain-capture.json")));
        Assert.Equal(receipt.RootElement.GetProperty("traceSha256").GetString(),Convert.ToHexStringLower(SHA256.HashData(data)));
        var rows = File.ReadAllLines(Path.Combine(root,"x1-armor-terrain.csv")).Skip(1).Select(l=>l.Split(',')).ToArray();
        var head = rows.Where(r=>r[0]=="helmet").ToArray(); var control = new X1ArmorTerrainControl();
        control.QueueHead(); Assert.True(control.TakeHeadRequest()); control.BeginHeadBonk();
        for(int step=9;step<=11;step++)
        {
            if(step>9) Assert.True(control.AdvancePause());
            Assert.Equal(int.Parse(head[step][10]),control.Snapshot.Remaining);
            Assert.Equal(head[8][5],head[step][5]); Assert.Equal(head[8][7],head[step][7]);
            Assert.Equal("800|800",head[step][15]);
        }
        Assert.False(control.AdvancePause());
        Assert.Equal(new Vector(152,367),X1ArmorTerrainControl.HeadProbe((144,386),true));
        Assert.Equal(new Vector(136,367),X1ArmorTerrainControl.HeadProbe((144,386),false));
        var kick=rows.Single(r=>r[0]=="boots"&&r[1]=="14");
        Assert.Equal("799|799|799|800|799",kick[15]);
        Assert.Equal(new Vector(176,396),X1ArmorTerrainControl.BootProbe((int.Parse(kick[4]),int.Parse(kick[5])),true));
        Assert.All(rows.Where(r=>r[0]=="no-helmet"||r[0]=="no-boots"),r=>Assert.DoesNotContain("800",r[15]));
    }

    [Fact]
    public void AuthoredMapSuccessorValidationAndLegacyMigrationKeepTheirOwnMeanings()
    {
        using var level=JsonDocument.Parse("{\"sourceSha1\":\"449A00631208FBCC8D58209E66D0D488674B7FB1\"}");
        using var old=JsonDocument.Parse("{\"id\":5,\"collision\":60}");
        Assert.Equal(6,JsonLevelLoader.ReadBrokenMapID(OriginalGame.X1,level.RootElement,old.RootElement,8));
        Assert.Null(JsonLevelLoader.ReadBrokenMapID(OriginalGame.X2,level.RootElement,old.RootElement,8));
        using var explicitClear=JsonDocument.Parse("{\"id\":5,\"collision\":60,\"breaksTo\":-1}");
        Assert.Equal(-1,JsonLevelLoader.ReadBrokenMapID(OriginalGame.X1,level.RootElement,explicitClear.RootElement,8));
        var entries=LevelPackageTests.Fixture(); var map=entries["tilemaps/test.json"]["maps"]![0]!;
        map["breaksTo"]=1; using(var stream=LevelPackageTests.Archive(entries)) Assert.Throws<InvalidDataException>(()=>LevelPackage.Read(stream));
        map["breaksTo"]=-1; using(var stream=LevelPackageTests.Archive(entries)) { var package=LevelPackage.Read(stream); Assert.NotNull(package); }
    }
}

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void X1HelmetAdmitsBreakableHeadroomForAWallKickButStillRejectsOrdinarySolidCeilings()
    {
        var player=ArmorTerrainPlayer(ArmorParts.Legs,OriginalGame.X1);var layout=engine.World.ForegroundLayout;
        layout.AddMap((144,128),CollisionData.BREAKABLE);layout.AddMap((160,128),CollisionData.BREAKABLE);
        layout.AddMap((176,160),CollisionData.BREAKABLE);player.Origin=(162,162);player.Fall();
        Assert.False(player.CanWallJump);
        engine.EquipArmor(ArmorParts.Helmet,new(OriginalGame.X1));Assert.True(player.CanWallJump);
        layout.SetMapLocal((144,128),layout.AddMap(CollisionData.SOLID));Assert.False(player.CanWallJump);
    }
    private Probe ArmorTerrainPlayer(ArmorParts slot, OriginalGame game)
    {
        var manager = new DemoGameManager("terrain",new LevelDefinition("stage",()=>new MemoryStream()));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine,manager);
        engine.EquipArmor(slot,new(game)); engine.PlayerPhysics=PlayerPhysicsProfile.MegaManX;
        var player=CapturePlayer(); Set("player",engine.Entities.GetReferenceTo<Player>(player));
        player.ApplyConsolePhysics(engine.PlayerPhysics);
        typeof(Sprite).GetProperty(nameof(Sprite.CheckCollisionWithWorld))!.SetValue(player,true);
        typeof(Sprite).GetProperty(nameof(Sprite.CheckCollisionWithSolidSprites))!.SetValue(player,false);
        return player;
    }

    [Fact]
    public void HeadBreakChangesOnlyTouchedPlacementsAndPreservesUpwardSpeedDuringTwoUpdatePause()
    {
        var player=ArmorTerrainPlayer(ArmorParts.Helmet,OriginalGame.X1); var layout=engine.World.ForegroundLayout;
        var left=layout.AddMap((112,128),CollisionData.BREAKABLE);
        var right=layout.AddMap((128,128),CollisionData.BREAKABLE);
        var replacement=layout.AddMap(CollisionData.NONE); left.BrokenReplacement=right.BrokenReplacement=replacement;
        layout.SetMap((160,128),left); // The same prepared metatile remains elsewhere.
        player.Origin=(128,162);player.AscendingJump(10);player.Velocity=(0,-3.5);
        typeof(Player).GetMethod("OnBlockedUp",BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(player,null);
        Assert.True(player.ArmorTerrainState.PendingHead);
        var origin=player.Origin; var velocity=player.Velocity;
        for(int i=0;i<3;i++)
        {
            player.Tick(Keys.JUMP);
            Assert.Equal(origin,player.Origin);Assert.Equal(velocity,player.Velocity);
            Assert.Equal(2-i,player.ArmorTerrainState.Remaining);
        }
        Assert.Same(replacement,layout.GetMapFrom((112,128)));Assert.Same(replacement,layout.GetMapFrom((128,128)));
        Assert.Same(left,layout.GetMapFrom((160,128)));
        player.Tick(Keys.JUMP); Assert.True(player.Origin.Y<origin.Y); Assert.True(player.Velocity.Y<0);
        string changes=layout.CaptureMapChanges();layout.ResetMapChanges();Assert.Same(left,layout.GetMapFrom((112,128)));
        layout.RestoreMapChanges(changes);Assert.Same(replacement,layout.GetMapFrom((112,128)));
    }

    [Theory]
    [InlineData(OriginalGame.X1,true,"x1")] [InlineData(OriginalGame.X2,false,"x1")] [InlineData(OriginalGame.X3,false,"x1")]
    [InlineData(OriginalGame.X1,true,"x2")] [InlineData(OriginalGame.X2,false,"x2")] [InlineData(OriginalGame.X3,false,"x2")]
    public void AcceptedWallJumpUsesOnlyX1BootsToBreakTheFootwardTerrain(OriginalGame boots,bool broken,string physics)
    {
        var player=ArmorTerrainPlayer(ArmorParts.Legs,boots);var layout=engine.World.ForegroundLayout;
        var map=layout.AddMap((176,384),CollisionData.BREAKABLE); var replacement=layout.AddMap(CollisionData.NONE);map.BrokenReplacement=replacement;
        engine.Camera.SetOrigin((256,512),false); // Keep the controlled geometry above the camera's abyss threshold.
        player.ApplyConsolePhysics(PlayerPhysicsProfile.FromName(physics));
        player.Origin=(162,388);player.ClearFloorContact();player.Slide(Direction.RIGHT);player.Velocity=(0,1);
        player.ResolvedWallContact=Direction.RIGHT;
        Assert.True(player.CanWallJump,$"wall={player.GetWallJumpDir()}, blockedUp={player.BlockedUp}, box={player.CollisionBox}, right={player.BlockedRight}");
        player.PushKeys(Keys.RIGHT); player.PushKeys(Keys.RIGHT);
        player.Tick(Keys.RIGHT|Keys.JUMP);
        Assert.True(player.WallJumping);
        Assert.Same(broken?replacement:map,layout.GetMapFrom((176,384)));
    }
}

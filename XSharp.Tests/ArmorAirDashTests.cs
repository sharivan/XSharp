using System.Globalization;
using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class ArmorAirDashTests
{
    internal static Vector Velocity(int x,int y) => new(FixedSingle.FromSubpixels(x),FixedSingle.FromSubpixels(-y));
    [Fact]
    public void SourceTracesPinMovementStoredVelocityEarlyReleaseAndRecovery()
    {
        var rows=File.ReadLines(Path.Combine(AppContext.BaseDirectory,"Fixtures","Armor","x2-air-dash.csv"))
            .Skip(1).Select(line=>line.Split(',')).GroupBy(row=>row[0]);int compared=0;
        foreach(var group in rows.Where(group=>group.Key!="no-boots"))
        {
            var trace=group.ToArray();var initial=trace.Single(row=>row[1]=="13");
            int N(string[] row,int index)=>int.Parse(row[index],CultureInfo.InvariantCulture);
            var control=new ArmorAirDashControl();
            Assert.True(control.TryBegin(new(OriginalGame.X2),FixedSingle.FromSubpixels(N(initial,11)),true,
                Velocity(N(initial,9),N(initial,10))));
            var position=new Vector(FixedSingle.FromSubpixels(N(initial,7)),FixedSingle.FromSubpixels(N(initial,8)));
            foreach(var row in trace.Where(row=>N(row,1)>=14))
            {
                Assert.Equal(0,N(row,3)); // This source window has no skipped simulation updates.
                int buttons=N(row,4);
                control.Advance((buttons&2)!=0,false,(buttons&8)!=0,false,0.25,6);
                position+=control.Motion;
                Assert.Equal(N(row,5),control.NativeState);Assert.Equal(N(row,6),control.NativeSubstate);
                Assert.Equal(N(row,12),control.Snapshot.Timer);
                Assert.Equal(Velocity(N(row,9),N(row,10)),control.Velocity);
                Assert.Equal(new Vector(FixedSingle.FromSubpixels(N(row,7)),FixedSingle.FromSubpixels(N(row,8))),position);
                compared++;
                // Save and resume at every update, including the dash/recovery boundary.
                var restored=new ArmorAirDashControl();restored.Restore(control.Snapshot);control=restored;
                if(!control.Active)break;
            }
        }
        Assert.Equal(63,compared);
    }

    [Fact]
    public void DashJumpLatchAndMissingBootsRejectAnotherAirDash()
    {
        var c=new ArmorAirDashControl();
        Assert.False(c.TryBegin(null!,1,true,default));
        Assert.False(c.TryBegin(new(OriginalGame.X1),1,true,default));
        Assert.False(c.TryBegin(new(OriginalGame.X2),ArmorAirDashControl.Speed,true,default));
        Assert.True(c.TryBegin(new(OriginalGame.X2),1,false,Velocity(0,851)));
        c.Advance(true,false,false,false,0.25,6);Assert.Equal(-ArmorAirDashControl.Speed,c.Motion.X);
        Assert.Equal((FixedSingle)0,c.Motion.Y);Assert.Equal(FixedSingle.FromSubpixels(173),c.Velocity.Y);
        c.Advance(true,true,true,false,0.25,6);Assert.Equal(Vector.NULL_VECTOR,c.Motion);
        Assert.Equal(ArmorAirDashPhase.Recovery,c.Phase);
        c.Advance(true,false,true,false,0.25,6);Assert.False(c.Active);Assert.Equal(Vector.NULL_VECTOR,c.Motion);
        c.Cancel();Assert.Equal(default,c.Snapshot);
        Assert.Throws<ArgumentException>(()=>c.Restore(new(ArmorAirDashPhase.Dash,true,true,17,0,default,default)));
    }
}

public sealed partial class LadderGapPhysicsTests
{
    private void PrepareX2Boots(string profile="x2")
    {
        var manager=new DemoGameManager("air-dash",new LevelDefinition("stage",()=>new MemoryStream()));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine,manager);
        engine.PlayerProfile=PlayerProfile.FromName(profile);engine.EquipArmor(ArmorParts.Legs,new(OriginalGame.X2));
    }

    [Theory]
    [InlineData("custom")] [InlineData("x1")] [InlineData("x2")] [InlineData("x3")]
    public void RealPlayerAirDashFreezesHeightRetainsVelocityAndLeavesItsOwnRecovery(string profile)
    {
        PrepareX2Boots(profile);var player=CapturePlayer();player.ApplyConsolePhysics(engine.PlayerPhysics);
        player.Origin=(128,160);player.ClearFloorContact();player.Fall();player.Velocity=ArmorAirDashTests.Velocity(0,851);
        player.Direction=Direction.RIGHT;
        Vector origin=player.Origin;
        for(int i=0;i<17;i++)
        {
            player.Tick(Keys.DASH);
            Assert.Equal(origin+new Vector((i+1)*ArmorAirDashControl.Speed,0),player.Origin);
            Assert.Equal(FixedSingle.FromSubpixels(173),player.Velocity.Y);
        }
        Assert.True(player.RecoveringAirDash);Assert.False(player.AirDashing);
        for(int i=1;i<=7;i++)
        {
            player.Tick(Keys.NONE);
            Assert.Equal(origin.Y+FixedSingle.FromSubpixels(64*i*(i+1)/2),player.Origin.Y);
            Assert.Equal(FixedSingle.FromSubpixels(64*i),player.Velocity.Y);
        }
        var before=player.Origin;player.Tick(Keys.NONE);Assert.Equal(before,player.Origin);
        Assert.False(player.RecoveringAirDash);player.Tick(Keys.NONE);Assert.True(player.Origin.Y>before.Y);
    }

    [Fact]
    public void AirDashRuntimeSnapshotUsesRawScalarsAndOlderStatesClearTheController()
    {
        PrepareX2Boots();var player=CapturePlayer();player.ClearFloorContact();player.Fall();player.Origin=(128,160);
        Set("player",engine.Entities.GetReferenceTo<XSharp.Engine.Entities.Player>(player));
        player.Tick(Keys.DASH);var expected=player.ArmorAirDashState;
        var flags=BindingFlags.Instance|BindingFlags.NonPublic;
        var capture=typeof(BaseEngine).GetMethod("CapturePlayerArmorRuntime",flags)!;
        var restore=typeof(BaseEngine).GetMethod("RestorePlayerArmorRuntime",flags)!;
        string json=(string)capture.Invoke(engine,null)!;
        using var document=JsonDocument.Parse(json);Assert.True(document.RootElement.TryGetProperty("Vx",out _));
        player.Tick(Keys.NONE);restore.Invoke(engine,[json]);Assert.Equal(expected,player.ArmorAirDashState);
        restore.Invoke(engine,[null]);Assert.Equal(default,player.ArmorAirDashState);
        Assert.Null(capture.Invoke(engine,null));
    }
}

using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(1,true)] [InlineData(2,true)] [InlineData(3,true)] [InlineData(4,true)]
    [InlineData(5,true)] [InlineData(6,true)] [InlineData(7,true)] [InlineData(8,true)]
    [InlineData(9,true)] [InlineData(10,true)] [InlineData(11,true)] [InlineData(12,true)]
    [InlineData(1,false)] [InlineData(2,false)] [InlineData(3,false)] [InlineData(4,false)]
    [InlineData(5,false)] [InlineData(6,false)] [InlineData(7,false)] [InlineData(8,false)]
    [InlineData(9,false)] [InlineData(10,false)] [InlineData(11,false)] [InlineData(12,false)]
    public void StrictX1SlopeSideHandlersDoNotBlockRisingMotion(int material,bool right)
    {
        engine.World.ForegroundLayout.AddMap((128,128),(CollisionData)material);
        Probe player=engine.Entities.Create<Probe>();player.Prepare(PlayerPhysicsProfile.MegaManXStrict);
        player.Origin=(right?120:152,144);player.AscendingJump(9);
        player.Direction=right?Direction.RIGHT:Direction.LEFT;player.SetAirSpeed(player.Physics.WalkingSpeed);
        var dx=right?player.Physics.WalkingSpeed:-player.Physics.WalkingSpeed;
        player.Velocity=(dx,-2);player.PushKeys(Keys.JUMP);player.PushKeys(Keys.JUMP);
        var before=player.Origin;
        player.Tick((right?Keys.RIGHT:Keys.LEFT)|Keys.JUMP);
        Assert.Equal(dx,player.Origin.X-before.X);
        Assert.False(right?player.BlockedRight:player.BlockedLeft);
    }

    [Theory]
    [InlineData("common")] [InlineData("custom")] [InlineData("x1")]
    [InlineData("x1-strict")] [InlineData("x2")] [InlineData("x3")]
    public void DefaultGroundContactMatchesThePenguinWalkingClipWithoutActorsOrRenderers(string profileName)
    {
        using var json=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"Fixtures/X1/penguin-ground-contact.json")));
        foreach(var cell in json.RootElement.GetProperty("cells").EnumerateArray())
            engine.World.ForegroundLayout.AddMap((cell[0].GetInt32(),cell[1].GetInt32()),(CollisionData)cell[2].GetInt32());
        var rows=json.RootElement.GetProperty("frames").EnumerateArray().ToArray();
        Probe player=engine.Entities.Create<Probe>();
        player.Prepare(profileName switch
        {
            "common" => PlayerPhysicsProfile.Common,
            "custom" => PlayerPhysicsProfile.Legacy,
            "x1" => PlayerPhysicsProfile.MegaManX,
            "x1-strict" => PlayerPhysicsProfile.MegaManXStrict,
            "x2" => PlayerPhysicsProfile.MegaManX2,
            "x3" => PlayerPhysicsProfile.MegaManX3,
            _ => throw new ArgumentOutOfRangeException(nameof(profileName))
        });
        player.Origin=(FixedSingle.FromSubpixels(rows[0].GetProperty("x").GetInt32()),FixedSingle.FromSubpixels(rows[0].GetProperty("y").GetInt32()));
        player.Walk(Direction.RIGHT);
        player.ConfirmFloorContact();
        player.PushKeys(Keys.RIGHT);player.PushKeys(Keys.RIGHT);
        foreach(var row in rows.Skip(1))
        {
            player.Tick(Keys.RIGHT);
            int frame=row.GetProperty("frame").GetInt32();
            Assert.True(player.Origin.X==FixedSingle.FromSubpixels(row.GetProperty("x").GetInt32()),$"Frame{frame}: X={player.Origin.X}");
            Assert.True(player.Origin.Y==FixedSingle.FromSubpixels(row.GetProperty("y").GetInt32()),$"Frame{frame}: Y={player.Origin.Y}, expected={row.GetProperty("y").GetInt32()/256.0}, slope={player.WorldCollider.LandedOnSlope}");
            Assert.Equal(FixedSingle.FromSubpixels(row.GetProperty("vx").GetInt32()),player.Velocity.X);
            Assert.Equal(-FixedSingle.FromSubpixels(row.GetProperty("vy").GetInt32()),player.Velocity.Y);
            Assert.True(player.Walking);
        }
        // Non-strict profiles intentionally retain their own delayed release.
        // The native rows above compare contact while walking; do not require
        // X1's immediate input-release timing from a custom/game profile.
        if (!player.Physics.UseOriginalWalkingStopTiming)
            for(int i=0;i<player.Physics.MovementInputLatency+8;i++) player.Tick(Keys.NONE);
        var stopped=player.Origin;
        for(int i=0;i<8;i++) player.Tick(Keys.NONE);
        Assert.Equal(stopped,player.Origin);
        Assert.True(player.Standing);
    }
}

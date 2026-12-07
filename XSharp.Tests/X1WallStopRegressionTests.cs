using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData("x1-strict", false)] [InlineData("x1-strict", true)]
    [InlineData("x2", false)] [InlineData("x2", true)]
    [InlineData("x1", false)] [InlineData("x1", true)]
    [InlineData("x3", false)] [InlineData("x3", true)]
    [InlineData("legacy", false)] [InlineData("legacy", true)]
    public void PenguinSlopeWallContactStopsWalkingAndRemainsStationaryWhileDirectionIsHeld(string profile, bool mirror)
    {
        using var data = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures/X1/left-slope-wall.json")));
        foreach (var cell in data.RootElement.GetProperty("cells").EnumerateArray())
        {
            int material = cell[2].GetInt32();
            if (mirror)
                material = material switch
                {
                    1 => 3, 2 => 4, 3 => 1, 4 => 2, 5 => 9, 6 => 10,
                    7 => 11, 8 => 12, 9 => 5, 10 => 6, 11 => 7, 12 => 8,
                    0x39 => 0x3A, 0x3A => 0x39, _ => material
                };
            engine.World.ForegroundLayout.AddMap((mirror ? 176 - cell[0].GetInt32() : cell[0].GetInt32(), cell[1].GetInt32()), (CollisionData)material);
        }
        var row = data.RootElement.GetProperty("initialState");
        Probe player = engine.Entities.Create<Probe>();
        player.Prepare(PlayerPhysicsProfile.FromName(profile));
        player.Origin = (FixedSingle.FromRawValue(row.GetProperty("x").GetInt32()) - 4480,
            FixedSingle.FromRawValue(row.GetProperty("y").GetInt32()) - 832);
        if (mirror) player.Origin = (192 - player.Origin.X, player.Origin.Y);
        var direction = mirror ? Direction.RIGHT : Direction.LEFT;
        var key = mirror ? Keys.RIGHT : Keys.LEFT;
        player.ConfirmFloorContact();
        player.Walk(direction);
        player.PushKeys(key); player.PushKeys(key);
        bool stopped = false;
        int firstContact = -1;
        XSharp.Math.Fixed.Geometry.Vector stoppedAt = default;
        for (int tick = 0; tick < 100; tick++)
        {
            player.Tick(key, animate: true);
            bool blocked = mirror ? player.BlockedRight : player.BlockedLeft;
            if (firstContact < 0 && blocked && player.Landed) firstContact = tick;
            if (firstContact >= 0 && tick > firstContact + 1)
                Assert.True(player.Standing, $"{profile}: slope/wall contact did not stop walking promptly.");
            if (!stopped && player.Standing && blocked)
            {
                stopped = true;
                stoppedAt = player.Origin;
            }
            else if (stopped)
            {
                Assert.True(player.Standing, $"Walking resumed at update {tick}.");
                Assert.Equal("Stand", player.CurrentAnimation?.Name);
                Assert.Equal(stoppedAt.X, player.Origin.X);
                Assert.Equal(stoppedAt.Y, player.Origin.Y);
            }
        }
        Assert.True(stopped, "The player kept walking against the wall at the top of the Penguin slope.");
    }

    public static IEnumerable<object[]> GroundWallStopProfiles()
    {
        foreach(string name in new[]{"legacy","x1","x1-strict","x2","x3"})
            foreach(bool dash in new[]{false,true})
                foreach(bool right in new[]{false,true})
                    yield return new object[]{name,dash,right};
    }

    [Theory]
    [MemberData(nameof(GroundWallStopProfiles))]
    public void GroundWallContactDoesNotLeaveLocomotionAnimationLooping(string profile,bool dash,bool right)
    {
        var p=StandingPlayer(PlayerPhysicsProfile.FromName(profile));
        int wallX=right?96:48;
        for(int y=272;y<320;y+=16)engine.World.ForegroundLayout.AddMap((wallX,y),CollisionData.SOLID);
        var dir=right?Direction.RIGHT:Direction.LEFT;
        var key=right?Keys.RIGHT:Keys.LEFT;
        p.Direction=dir;
        if(dash)
        {
            p.Dash(dir);
            p.Velocity=(right?p.Physics.DashSpeed:-p.Physics.DashSpeed,0);
            key|=Keys.DASH;
        }
        else p.Walk(dir);
        p.PushKeys(key);p.PushKeys(key);
        for(int i=0;i<20;i++)p.Tick(key,animate:true);
        Assert.True(p.Landed);
        Assert.False(p.Walking,$"{profile}: walking into the wall, pose={p.CurrentAnimation?.Name}");
        Assert.False(p.Dashing,$"{profile}: dashing into the wall, pose={p.CurrentAnimation?.Name}");
        Assert.True(p.Standing || p.PostDashing);
    }

    [Theory]
    [InlineData(0,605)]
    [InlineData(740,833)]
    public void X1NativeWallContactStopsWalkingAndDashAnimation(int begin,int end)
    {
        using var data=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"Fixtures/X1/collision-regression.json")));
        foreach(var c in data.RootElement.GetProperty("cells").EnumerateArray())
            engine.World.ForegroundLayout.AddMap((c[0].GetInt32(),c[1].GetInt32()),(CollisionData)c[2].GetInt32());
        Probe p=engine.Entities.Create<Probe>();p.Prepare(PlayerPhysicsProfile.MegaManXStrict);
        var rows=data.RootElement.GetProperty("frames").EnumerateArray().ToArray();
        var first=rows[begin];p.Direction=first.GetProperty("facingRight").GetBoolean()?Direction.RIGHT:Direction.LEFT;
        p.Origin=(FixedSingle.FromSubpixels(first.GetProperty("x").GetInt32()),FixedSingle.FromSubpixels(first.GetProperty("y").GetInt32()));
        p.SetStandState();p.WalkingResumeUpdates=first.GetProperty("walkingResume").GetInt32();
        p.Velocity=(FixedSingle.FromSubpixels(first.GetProperty("vx").GetInt32()),-FixedSingle.FromSubpixels(first.GetProperty("vy").GetInt32()));
        p.PushKeys((Keys)first.GetProperty("input").GetInt32());p.PushKeys((Keys)first.GetProperty("input").GetInt32());
        for(int f=begin+1;f<=end;f++)
        {
            var r=rows[f];p.Tick((Keys)r.GetProperty("input").GetInt32(),animate:true);
            int native=r.GetProperty("state").GetInt32();
            bool matching=native switch{0=>p.Standing,2=>p.PreWalking,4=>p.WalkingOnly,20=>p.Dashing,32=>p.PostDashing,_=>false};
            Assert.True(matching,$"Frame{f}: native={native:X2}/{r.GetProperty("substate").GetInt32():X2}; engine={p.State}, pose={p.CurrentAnimation?.Name}");
            Assert.True(native switch
            {
                0=>p.CurrentAnimation?.Name=="Stand",
                2=>p.CurrentAnimation?.Name=="PreWalking",
                4=>p.CurrentAnimation?.Name=="Walking",
                20=>p.CurrentAnimation?.Name is "PreDashing" or "Dashing",
                32=>p.CurrentAnimation?.Name=="PostDashing",
                _=>false
            },$"Frame{f}: unexpected animation {p.CurrentAnimation?.Name} for native state{native:X2}");
            Assert.True(p.Origin.X==FixedSingle.FromSubpixels(r.GetProperty("x").GetInt32()),$"Frame{f}: X={p.Origin.X}");
            Assert.True(p.Origin.Y==FixedSingle.FromSubpixels(r.GetProperty("y").GetInt32()),$"Frame{f}: Y={p.Origin.Y}");
            Assert.True(p.Velocity.X==FixedSingle.FromSubpixels(r.GetProperty("vx").GetInt32()),$"Frame{f}: VX={p.Velocity.X}");
            Assert.True(p.Velocity.Y==-FixedSingle.FromSubpixels(r.GetProperty("vy").GetInt32()),$"Frame{f}: VY={p.Velocity.Y}");
        }
    }
}

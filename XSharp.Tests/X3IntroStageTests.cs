using System.Security.Cryptography;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Enemies.X3;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3IntroStageTests
{
    [Fact]
    public void TheOpeningResolvesNewAndExistingWeaponsBeforeReleasingThePlayer()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX3(0, 0);
        var engine = stage.Game;
        using var buffer = new MemoryStream();
        using var bytes = new BinaryWriter(buffer);
        var hits = new List<int>();
        var launches = new List<int>();
        var slashes = new List<int>();
        int turn = -1, admission = -1;
        var bannerVisits = new List<int>();
        bool released = false;
        for (int visit = 0; visit < 2300; visit++)
        {
            var prior = engine.Entities.OfType<X3IntroScene>().SingleOrDefault();
            stage.Tick(prior?.Flight?.Partner.State == X3IntroPartner.Phase.Talk ? Keys.SHOT : Keys.NONE);
            if (engine.Player?.Alive != true)
            {
                Assert.False(engine.ReadyHUD is { Alive: true, Visible: true });
                continue;
            }
            turn++;
            var data = Assert.Single(engine.Entities.OfType<X3IntroScene>()).Flight;
            Assert.NotNull(data);
            if (admission < 0 && data.State == X3IntroControl.Phase.Reload) admission = turn;
            var banner = engine.Entities.OfType<X3IntroReady>().SingleOrDefault(a => a.Alive && !a.MarkedToRemove);
            if (banner != null)
            {
                Assert.Equal(X3IntroControl.Phase.Reload, data.State);
                Assert.False(data.Partner.Active);
                Assert.True(engine.Player.Landed);
                Assert.Equal(ReadyHUD.StageSequenceLength - 1 - (turn - admission), banner.Remaining);
                if (banner.Visible) bannerVisits.Add(turn);
            }
            if (data.LaunchShot) launches.Add(turn);
            if (data.Partner.Slash) slashes.Add(turn);
            var carrier = engine.Entities.OfType<X3IntroActor>()
                .SingleOrDefault(x => x.Alive && !x.MarkedToRemove && x.Actor == X3IntroActor.Role.Carrier);
            if (carrier?.OriginalObjectPalette == 0) hits.Add(turn);
            if (turn is >= 878 and < 1016)
            {
                bytes.Write(carrier?.OriginalObjectPalette == 0 ? 0 : 4);
                var shots = engine.Entities.OfType<X3IntroShot>()
                    .Where(x => x.Alive && !x.MarkedToRemove).ToDictionary(x => x.Address);
                for (ushort address = 0x10D8; address <= 0x1118; address += 64)
                {
                    if (!shots.Remove(address, out var shot))
                    {
                        bytes.Write(new byte[40]);
                        continue;
                    }
                    var item = Assert.IsType<X3IntroShotControl>(shot.Control);
                    bytes.Write(1);
                    bytes.Write(item.Routine);
                    bytes.Write(shot.Origin.X.RawValue >> 8);
                    bytes.Write(shot.Origin.Y.RawValue >> 8);
                    bytes.Write(shot.Velocity.X.RawValue >> 8);
                    bytes.Write(-shot.Velocity.Y.RawValue >> 8);
                    bytes.Write(item.Saber ? 0x50 : 8);
                    bytes.Write(item.Pose);
                    bytes.Write(item.Palette);
                    bytes.Write(shot.Visible ? 0x81 : 1);
                }
                Assert.Empty(shots);
            }
            if (data.State != X3IntroControl.Phase.Done) continue;
            released = true;
            break;
        }
        Assert.True(released);
        Assert.True(admission > 0);
        Assert.Equal(Enumerable.Range(admission + 33, 130), bannerVisits);
        Assert.Equal(Enumerable.Range(0, 14).Select(i => 879 + 8 * i), launches);
        Assert.Equal(new[] { 978 }, slashes);
        Assert.Equal(Enumerable.Range(0, 13).Select(i => 879 + 8 * i).Concat(Enumerable.Range(983, 8)), hits);
        Assert.Equal("6005756ec0194e6bb31ad2a4d1f1dc567ecf5cfddc247c23d366ebdd7fca8cc1",
            Convert.ToHexStringLower(SHA256.HashData(buffer.ToArray())));
        Assert.Equal(0, engine.CurrentCheckpoint.Point);
        Assert.Equal(new Vector(2560, 1024), engine.Camera.LeftTop);
        Assert.NotNull(engine.Player);
        Assert.Equal(new Vector(2656.5, 1199), engine.Player.Origin);
        Assert.False(engine.Player.InputLocked);
    }
}

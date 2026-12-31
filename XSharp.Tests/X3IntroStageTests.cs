using System.Security.Cryptography;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Effects;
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
            if (turn is >= 878 and < 1016)
            {
                var impacts = engine.Entities.OfType<X3WeaponImpact>()
                    .Where(effect => effect.Alive && !effect.MarkedToRemove && effect.Visible);
                int elapsed = turn - 880;
                if (elapsed is >= 0 and < 104 && elapsed % 8 < 7)
                {
                    var flash = Assert.Single(impacts);
                    Assert.Equal(new Vector(2452 + elapsed / 8 * 16, 366), flash.Origin);
                    int tick = elapsed % 8;
                    Assert.Equal(tick, flash.CurrentAnimation.CurrentFrame);
                    Assert.Equal(tick switch { < 4 => 0, < 6 => 1, _ => 2 },
                        flash.SpriteSheet.GetFrameSequence("Impact")[tick].Index);
                }
                else Assert.Empty(impacts);
            }
            if (turn is 750 or 879 or 1195)
            {
                var art = ((IPlayerPoseEffect)prior!).GetPlayerPose(engine.Player);
                Assert.True(art.HasValue && art.Value.UseSheetPalette);
                Assert.Equal(Direction.RIGHT, engine.Player.Direction);
                Assert.Equal("X3.Opening.Pilot", engine.GetSpriteSheetByName(art.Value.Sheet).CurrentPalette.Name);
            }
            if (turn is >= 1195 and < 1494)
            {
                Assert.Equal(X3IntroPartner.Phase.Talk, data.Partner.State);
                bool open = turn is >= 1296 and < 1336 && ((turn - 1296) & 8) == 0 ||
                    turn is >= 1378 and < 1418 && ((turn - 1378) & 8) == 0;
                Assert.Equal(open ? 99 : 0, data.Partner.Pose);
            }
            if (turn == 1494) Assert.Equal(X3IntroPartner.Phase.Pause, data.Partner.State);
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

    [Fact]
    public void AllPilotFramesKeepTheirRightFacingPivotsAndFacePixels()
    {
        using var stage = new PackagedStage(true, keepFrames: true);
        stage.MountData(OriginalGame.X3);
        X3IntroScene.Prepare();
        Assert.Equal("2f1f588a35e3b82af7540e0f59ca6b3d601dc79abe0149358daa284101694c81",
            PilotImages(stage.Game));
    }

    private static string PilotImages(BaseEngine engine)
    {
        var sheet = engine.GetSpriteSheetByName("X3.Opening.Pilot");
        using var images = new MemoryStream();
        using var writer = new BinaryWriter(images);
        for (int i = 0; i < 9; i++)
        {
            var frame = sheet.GetFrame(i);
            var bounds = frame.BoundingBox;
            var texture = Assert.IsType<LevelReaderTests.MemoryTexture>(frame.Texture);
            writer.Write(bounds.Left.Floor());
            writer.Write(bounds.Top.Floor());
            writer.Write(bounds.Width.Floor());
            writer.Write(bounds.Height.Floor());
            for (int y = 0; y < bounds.Height.Floor(); y++)
                writer.Write(texture.Bytes, y * texture.Pitch, bounds.Width.Floor());
        }
        return Convert.ToHexStringLower(SHA256.HashData(images.ToArray()));
    }
}

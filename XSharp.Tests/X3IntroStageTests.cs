using System.Security.Cryptography;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.HUD;
using XSharp.Enemies.X3;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3IntroStageTests
{
    [Fact]
    public void AFullPoolSuppressesOnlyTheSecondDiagonalDraw()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX3(0, 0);
        var engine = stage.Game;
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 40 && pool.HasFree; i++)
            Assert.True(pool.TryAllocate(1000 + i, out _));
        Assert.False(pool.HasFree);
        int entities = engine.Entities.Count;
        var flight = new X3IntroControl((256, 256), (2560, 1024), 384);
        for (int i = 0; i < 164; i++) flight.AdvanceReady();
        Vector player = (flight.SpawnX, 256);
        int draws = 0;
        engine.RNG.Advanced += (_, _) => draws++;
        for (int t = 0; t <= 371; t++)
        {
            var phase = flight.State;
            int left = flight.CameraX, top = flight.CameraY;
            var frame = flight.Advance(player, false, false, engine.RNG, (_, _) => null);
            player += frame.Motion;
            if (t < 364) continue;
            // The command roll always runs. The first falling aircraft
            // adds 2 coordinates on $09CC = 112, 116 and a cue on 112.
            // The shifted task clock selects a trail only at t=370.
            draws = 0;
            X3IntroTrail.Emit(flight, phase, (byte)(t - 10), left, top);
            Assert.Equal(t switch { 367 => 4, 370 => 2, 371 => 3, _ => 1 }, draws);
            Assert.Equal(entities, engine.Entities.Count);
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void FlightEffectsUseIndependentClocksAndRetireAfterTheLastCameraMove(bool originalSlots)
    {
        using var stage = new PackagedStage(originalSlots, nativeCameraBounds: true);
        stage.LoadX3(0, 0);
        var engine = stage.Game;
        using var actors = new MemoryStream();
        using var seeds = new MemoryStream();
        using var rows = new BinaryWriter(actors);
        using var rng = new BinaryWriter(seeds);
        int turn = -1, trails = 0, bursts = 0;
        int[] burstPoses = [5, 6, 6, 5, 5, 5, 7, 7, 7, 8, 8, 8, 9, 9, 9, 10, 10, 10, 11, 11, 13, 13];
        for (int visit = 0; visit < 1600 && turn < 1160; visit++)
        {
            stage.Tick(Keys.NONE);
            if (engine.Player?.Alive != true) continue;
            if (++turn == 0)
            {
                // Cold-start task phase. $09CC has its own gameplay origin.
                engine.Player.AlignX3TaskClock(0xF6);
                continue;
            }
            if (turn <= 1137) rng.Write((int)engine.RNG.Value);
            var effects = engine.Entities.OfType<Sprite>().Where(s => s.Alive && !s.MarkedToRemove &&
                    s is X3IntroTrail or X3SmallExplosionEffect)
                .OrderBy(s => s is X3SmallExplosionEffect).ThenBy(s => s.Origin.X.RawValue)
                .ThenBy(s => s.Origin.Y.RawValue).ThenBy(s => s.CurrentAnimation.CurrentFrame).ToArray();
            rows.Write(effects.Length);
            foreach (var e in effects)
            {
                bool burst = e is X3SmallExplosionEffect;
                if (e.Visible)
                {
                    if (burst) bursts++;
                    else trails++;
                }
                int frame = e.CurrentAnimation.CurrentFrame;
                rows.Write(burst ? 0x0502 : 16);
                rows.Write(e.Origin.X.RawValue >> 8);
                rows.Write(e.Origin.Y.RawValue >> 8);
                rows.Write(burst ? burstPoses[frame] : frame + 4);
                rows.Write(burst ? 0 : e.Velocity.X.RawValue >> 8);
                rows.Write(burst ? 0 : e.Velocity.Y.RawValue >> 8);
                rows.Write(e.Visible ? 0x81 : 0);
                rows.Write((int)e.ReleasedQueue!.Value);
                rows.Write((int)e.OriginalObjectPalette!.Value);
                rows.Write((int)(e.OriginalObjectPriority ?? (e.Layer == 0 ? 2 : 3)));
            }
        }
        Assert.Equal(1160, turn);
        Assert.Equal((2219, 1681), (trails, bursts));
        Assert.Equal("60b0cfed11792395c1b50960a25fd632ffa14b054668ddcc9cf7abd3ac52289a",
            Convert.ToHexStringLower(SHA256.HashData(seeds.ToArray())));
        Assert.Equal("3c509de54666ca6e60c64f1aef1160c12ed8afecc353b7de1a3d92e0e1e99668",
            Convert.ToHexStringLower(SHA256.HashData(actors.ToArray())));
    }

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
            Images(stage.Game, "X3.Opening.Pilot", 9));
        Assert.Equal("754d6ee690f1287e631544fe6e11524507d067c8204f90e8fb42d35fdcf8ba38",
            Images(stage.Game, X3IntroTrail.Sheet, 5));
    }

    private static string Images(BaseEngine engine, string name, int count)
    {
        var sheet = engine.GetSpriteSheetByName(name);
        using var images = new MemoryStream();
        using var writer = new BinaryWriter(images);
        for (int i = 0; i < count; i++)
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

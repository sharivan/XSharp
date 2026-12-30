using System.Buffers.Binary;
using System.Reflection;
using System.Security.Cryptography;
using Moq;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Matrix = XSharp.Math.Geometry.Matrix;
using Snail = XSharp.Bosses.X2.CrystalSnailControl;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private CrystalSnail SpawnSnailForRendering(bool rematch)
    {
        int left = rematch ? 0 : 5376;
        int top = rematch ? 1024 : 512;
        PrepareX2CameraPool(true);
        X2EncounterTerrain(rematch ? "12" : "06", new Box(left, top, 256, 256));
        PrepareFacingSprite<BossHealthHUD>("HP", "Boss", 1);
        PrepareIndexedBossAtlas(typeof(CrystalSnailAtlas));
        engine.StageSize = (256, 224);
        engine.Camera.LeftTop = (left, top);
        engine.DrawScale = 1;
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in new[] { typeof(CrystalSnail), typeof(CrystalSnailShot) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var boss = engine.Entities.Create<CrystalSnail>().Target;
        boss.Origin = (left + 208, top + (rematch ? 32 : 0));
        boss.Spawn();
        engine.CompleteGameplaySpawns();
        return boss;
    }

    private static Action<CrystalSnail, Snail.Output> SnailShotHandler() =>
        typeof(CrystalSnailShot).GetMethod("Handle", BindingFlags.Static | BindingFlags.NonPublic)!
            .CreateDelegate<Action<CrystalSnail, Snail.Output>>();

    // Compare the visible OBJ plane. A transparent sample lets the next object
    // through. The engine draws back to front, while OAM lists the nearest first.
    private int[] AppendSnailPlane(IncrementalHash sequence, IEnumerable<Sprite> actors)
    {
        var queue = new Dictionary<Sprite, BaseEngine.MovieDraw>();
        engine.ObserveMovieDrawQueues(queue);
        var mock = Mock.Get(engine);
        var calls = new List<IInvocation>();
        foreach (var actor in actors.OrderBy(s => queue[s].Layer).ThenBy(s => queue[s].Order))
        {
            Assert.True(actor.Visible);
            mock.Invocations.Clear();
            actor.Render(null!);
            var call = Assert.Single(mock.Invocations, c => c.Method.Name == "RenderSprite");
            var matrix = Assert.IsType<Matrix>(call.Arguments[4]);
            Assert.Equal(actor.Direction == Direction.RIGHT ? -1f : 1f, matrix.M11);
            calls.Add(call);
        }
        var screen = X2IndexedActorPlane.Compose(engine, calls.ToArray());

        // The X2 USA comparison records a 128-bit SHA-256 prefix per visit,
        // covering each occupied screen offset (little-endian) and BGRA value.
        using var frame = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        Span<byte> pixel = stackalloc byte[6];
        for (int i = 0; i < screen.Length; i++)
        {
            if (screen[i] == 0) continue;
            BinaryPrimitives.WriteUInt16LittleEndian(pixel, (ushort)i);
            BinaryPrimitives.WriteInt32LittleEndian(pixel[2..], screen[i]);
            frame.AppendData(pixel);
        }
        sequence.AppendData(frame.GetHashAndReset().AsSpan(0, 16));
        return screen;
    }

    [Theory]
    [InlineData(false, false, "6A8136143FD82633D321ED0A5A190913A258AA358094DBCC16D108544891000B")]
    [InlineData(false, true, "FCF44532CDDB1F6B86780350C8D5EB02376E92F155FFA6AC5562EBB4E31CBDD2")]
    [InlineData(true, false, "FDDC7A160CD4B97FCAA5BB120E109185C5E23CA5FC80559211275F063890D7C4")]
    [InlineData(true, true, "98807EFD7866E246DB10C6C3B049423F891FC3BB6427CED05475AAC468D63267")]
    public void SnailShellAndPlumeCoverTheQueuedRingsAtBothCeilings(bool rematch, bool right, string expected)
    {
        if (typeof(CrystalSnail).Assembly.GetManifestResourceInfo("Objects/X2/CrystalSnailShell.bin") == null) return;
        using var graphics = new StageGraphics(engine);
        var boss = SpawnSnailForRendering(rematch);
        var sync = typeof(CrystalSnail).GetMethod("SyncBody", BindingFlags.Instance | BindingFlags.NonPublic)!
            .CreateDelegate<Action>(boss);
        var submit = SnailShotHandler();
        var body = boss.Control;
        int left = engine.Camera.Left.Floor(), top = engine.Camera.Top.Floor();
        var terrain = default(CrystalSnailTerrain.Result);
        using var sequence = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        CollisionData Material(int x, int y) => engine.World.ForegroundLayout
            .GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET)?.CollisionData ?? CollisionData.NONE;
        Snail.Output Tick(int t, bool rush)
        {
            var before = body.Position;
            var state = body.State;
            var output = body.Advance(new((ushort)(left + (right ? 232 : 24)), (ushort)(top + 175), (byte)t,
                terrain.Grounded, terrain.Wall, terrain.Ceiling, Rematch: rematch, ForceRush: rush && t < 2,
                CameraX: (ushort)left, CameraY: (ushort)top), () => 31);
            if (output.Requests.HasFlag(Snail.Request.SweepTerrain))
            {
                terrain = CrystalSnailTerrain.Resolve(body, before, Material, terrain.Flight, state);
                body.ApplyTerrain(terrain.Corrected);
            }
            if (body.Animation >= 0) sync();
            return output;
        }

        // The room masks the placement to its top. Verify the clipped entry,
        // alignment, all five floor contacts and the last closed-shell visit.
        for (int t = 0; t < 692; t++)
        {
            Tick(t, false);
            if (t is not (2 or 5 or 370 or 385 or 413 or 437 or 457 or 473 or 503)) continue;
            var plane = AppendSnailPlane(sequence, [boss]);
            if (t < 385) continue;

            // B267. Both BSNES captures show a 22-pixel contour on line 189,
            // then a clear line at 190. BG1 starts at 191. The closed shell
            // therefore has a visible gap even on the five contact frames.
            Assert.Equal(top + 174, body.Position.Y >> 8);
            Assert.Equal(Enumerable.Range(195, 22),
                Enumerable.Range(0, 256).Where(x => plane[189 * 256 + x] != 0));
            Assert.Equal(-1, Array.FindIndex(plane, 190 * 256, pixel => pixel != 0));
        }
        Assert.Equal(Snail.Phase.Idle, body.State);
        typeof(Snail).GetProperty(nameof(Snail.Right))!.SetValue(body, right);
        body.ApplyTerrain(body.Position with { X = (left + (right ? 48 : 208)) << 8 });
        // $07:C038 releases each ring before the body correction. The body
        // uses $05:B640. Its released rings select $05:B660.
        for (int t = 0; t <= 238; t++)
        {
            submit(boss, Tick(t, true));
            foreach (var shot in engine.Entities.OfType<CrystalSnailShot>().OrderBy(s => s.ControllerPriority).ToArray())
            {
                if (shot.Spawning) FinishSpawn(shot);
                else
                {
                    shot.PreThink();
                    shot.DoFrame();
                    shot.PostThink();
                }
                if (shot.MarkedToRemove) FinishRemoval(shot);
            }
            if (t is 31 or 33 or 34 or 64 or 68 or 81 or 82 or 83 or 84 or 85 or 86 or 175 or 177 or 178 or
                186 or 230 or 232 or 233 or 238)
            {
                var rings = engine.Entities.OfType<CrystalSnailShot>().Where(s => s.Alive && s.Visible);
                AppendSnailPlane(sequence, rings.Cast<Sprite>().Append(boss));
            }
        }
        Assert.Equal(expected, Convert.ToHexString(sequence.GetHashAndReset()));
    }

    [Theory]
    [InlineData(false, "6BBEA8988DB7A779EAABA59D1F0FBDBD5B6F6BC5333D8BB88FA15D3DFE357C3A")]
    [InlineData(true, "027CF83FD3101D42D502AEB74FF95107EFC3F28F2D63B84F3C3DDFA41BB59847")]
    public void SnailCrystalFramesKeepTheTrapAndSplashPalettesWhenMirrored(bool right, string expected)
    {
        using var graphics = new StageGraphics(engine);
        var boss = SpawnSnailForRendering(false);
        var submit = SnailShotHandler();
        submit(boss, new() { Shots = new(5504, 624, right, 3, 2, 1) });
        engine.CompleteGameplaySpawns();
        var shot = engine.Entities.OfType<CrystalSnailShot>().First();
        shot.Visible = true;
        // Stage 06 selector 8 supplies group $30 with the $05:B660 colors.
        // The fully formed trap in pose 11 has a transparent center.
        using var sequence = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        for (int pose = 0; pose < 20; pose++)
        {
            shot.SetCurrentAnimationByName("Shot", pose);
            shot.Animating = false;
            AppendSnailPlane(sequence, [shot]);
        }
        Assert.Equal(expected, Convert.ToHexString(sequence.GetHashAndReset()));
    }
}

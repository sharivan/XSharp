using System.Dynamic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies.TurnCannon;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

internal static class Program
{
    private static CycleCannon? tracked;
    private static readonly Dictionary<ITexture, string> textureHashes = [];
    private static Dictionary<string, int> images = [];
    private static int[][] original = [];
    private static readonly List<long> shots = [];
    private static long lastAge;
    private static int observations;

    [STAThread]
    private static int Main()
    {
        using var form = new Form { ClientSize = new System.Drawing.Size(768, 672), ShowInTaskbar = false };
        dynamic initializers = new ExpandoObject();
        initializers.control = form;
        try
        {
            BaseEngine.Initialize<DX9Engine>(initializers);
            var engine = BaseEngine.Engine;
            for (int frame = 0; frame < 420; frame++) BaseEngine.RunSingleFrame();
            byte[] initial = Save(engine);
            foreach (bool diagonal in new[] { false, true })
                foreach (bool upsideDown in new[] { false, true })
                {
                    Restore(engine, initial);
                    TurnCannon cannon = engine.AddTurnCannon((ushort)(upsideDown ? 1 : 0), engine.Player.Origin + (48, -48));
                    cannon.Spawn();
                    BaseEngine.RunSingleFrame();
                    var previousShots = engine.Entities.OfType<TurnCannonShot>().ToHashSet();
                    var previousSmoke = engine.Entities.OfType<Smoke>().ToHashSet();
                    string method = diagonal ? "ShootDiagonally" : "ShootHorizontally";
                    typeof(TurnCannon).GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(cannon, null);
                    var shots = engine.Entities.OfType<TurnCannonShot>().Where(shot => !previousShots.Contains(shot)).OrderBy(shot => shot.Index).ToArray();
                    var smoke = engine.Entities.OfType<Smoke>().Where(effect => !previousSmoke.Contains(effect)).OrderBy(effect => effect.Index).ToArray();
                    Require(shots.Length == 2 && smoke.Length == 2, "The production path did not create two projectile/smoke pairs.");
                    for (int barrel = 0; barrel < 2; barrel++)
                    {
                        int xSign = barrel == 0 ? -1 : 1;
                        int ySign = upsideDown ? 1 : -1;
                        FixedSingle speed = diagonal ? (FixedSingle)(0x170 / 256.0) : (FixedSingle)2;
                        Require(shots[barrel].Origin == cannon.Origin + (xSign * (diagonal ? 9 : 16), diagonal ? ySign * 8 : 0), "Wrong projectile origin.");
                        Require(shots[barrel].Velocity == new Vector(xSign * speed, diagonal ? ySign * speed : FixedSingle.ZERO), "Wrong projectile velocity.");
                        Require(smoke[barrel].Origin == cannon.Origin + (xSign * (diagonal ? 12 : 20), diagonal ? ySign * 11 : 0), "Wrong muzzle smoke origin.");
                        Require(shots[barrel].Index < smoke[barrel].Index, "Smoke was allocated before its projectile.");
                    }
                    Require(smoke[0].Index < shots[1].Index, "The right pair was allocated before the left pair finished.");
                    for (int frame = 0; frame < 3; frame++) BaseEngine.RunSingleFrame();
                    byte[] checkpoint = Save(engine);
                    var expected = shots.Select(shot => (shot.Name, shot.Index, shot.Origin, shot.Velocity)).ToArray();
                    Restore(engine, checkpoint);
                    var restored = engine.Entities.OfType<TurnCannonShot>().Where(shot => expected.Any(item => item.Index == shot.Index)).OrderBy(shot => shot.Index).ToArray();
                    Require(restored.Length == 2, "Projectiles were lost during state restoration.");
                    for (int barrel = 0; barrel < 2; barrel++)
                        Require(restored[barrel].Origin == expected[barrel].Origin && restored[barrel].Velocity == expected[barrel].Velocity, "State restoration changed projectile subpixels.");
                    BaseEngine.RunSingleFrame();
                }
            Console.WriteLine("PASS production Turn Cannon spawns, four angle/orientation cases, ordered muzzle effects and save-state restoration.");
            foreach (bool upsideDown in new[] { false, true })
                foreach (bool mobile in new[] { false, true })
                    CheckCycle(engine, initial, upsideDown, mobile);
            Console.WriteLine("PASS four 454-tick cycles and mid-cycle save restoration against original ROM frame traces.");
            return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error); return 1; }
        finally { BaseEngine.DisposeEngine(); }
    }

    private static byte[] Save(BaseEngine engine)
    {
        using var stream = new MemoryStream();
        engine.Serialize(new BinaryWriter(stream));
        return stream.ToArray();
    }

    private static void Restore(BaseEngine engine, byte[] state) => engine.Deserialize(new BinaryReader(new MemoryStream(state)));

    private static void CheckCycle(BaseEngine engine, byte[] initial, bool upsideDown, bool mobile)
    {
        Restore(engine, initial);
        engine.CallPrecacheAction<TurnCannon>();
        int subtype = (upsideDown ? 1 : 0) | (mobile ? 0x80 : 0);
        original = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "TurnCannon", $"turn-cannon-original-{subtype:x2}.csv"))
            .Skip(1).Select(line => line.Split(',').Select(value => int.Parse(value, System.Globalization.CultureInfo.InvariantCulture)).ToArray()).ToArray();
        CycleBase? parent = null;
        var origin = engine.Player.Origin + (72, -72);
        if (mobile)
        {
            parent = engine.Entities.Create<CycleBase>(new { Origin = origin });
            parent.Spawn();
        }
        tracked = engine.Entities.Create<CycleCannon>(new { Origin = origin, UpsideDown = upsideDown });
        if (parent != null) tracked.Parent = parent;
        images = [];
        var sheet = tracked.SpriteSheet;
        var rotation = sheet.GetFrameSequence("TurningToShotDiagonallyFixed");
        for (int image = 0; image < 4; image++) images[Hash(rotation[((image + 2) % 4) * 8].Texture)] = image;
        images[Hash(sheet.GetFrameSequence("ShootingDiagonallyFixed")[32].Texture)] = 4;
        images[Hash(sheet.GetFrameSequence("ShootingHorizontallyFixed")[32].Texture)] = 5;
        shots.Clear();
        observations = 0;
        lastAge = -1;
        tracked.Spawn();
        byte[]? middle = null;
        int guard = 0;
        while (tracked.FrameCounter < 454 && guard++ < 1000)
        {
            BaseEngine.RunSingleFrame();
            if (tracked.FrameCounter == 96 && middle == null) middle = Save(engine);
        }
        Require(observations == 454, $"Expected 454 cycle observations, got {observations} for subtype {subtype:x2}.");
        Require(shots.SequenceEqual(new long[] { 81, 81, 190, 190, 308, 308, 417, 417 }), "Production shot timing differs from the original.");
        Require(middle != null, "Mid-cycle checkpoint was not captured.");
        Restore(engine, middle!);
        tracked = engine.Entities.OfType<CycleCannon>().Single();
        lastAge = 95;
        observations = 0;
        shots.Clear();
        guard = 0;
        while (tracked.FrameCounter < 454 && guard++ < 1000) BaseEngine.RunSingleFrame();
        Require(observations == 358, "The restored cycle missed an original frame.");
        Require(shots.SequenceEqual(new long[] { 190, 190, 308, 308, 417, 417 }), "Restoration shifted or duplicated a shot.");
        tracked = null;
        Console.WriteLine($"PASS cycle subtype {subtype:x2}: original images, pause flags and shots; restore at age 96.");
    }

    internal static void Observe(CycleCannon cannon)
    {
        if (!ReferenceEquals(tracked, cannon)) return;
        long age = cannon.FrameCounter - 1; // Render observes this tick after Entity.DoFrame increments its age.
        if (age == lastAge) return;
        Require(age == lastAge + 1, $"Skipped cycle update {lastAge} -> {age}.");
        lastAge = age;
        int[] row = original[(int)age];
        var animation = cannon.CurrentAnimation;
        var texture = cannon.SpriteSheet.GetFrameSequence(animation.FrameSequenceName)[animation.CurrentFrame].Texture;
        Require(images.TryGetValue(Hash(texture), out int image), "An unexpected cannon image was displayed.");
        int expectedImage = (row[7] & 0x7F) - (cannon.UpsideDown ? 9 : 0);
        Require(image == expectedImage, $"Image mismatch at {age}: {image}, expected {expectedImage}.");
        Require((cannon.Base?.Paused ?? false) == (row[9] != 0), $"Parent pause differs at {age}.");
        int pointer = row[6] - (cannon.UpsideDown ? 0x5E : 0);
        TurnCannonState state = row[2] == 4 ? TurnCannonState.TURNING_TO_SHOT_DIAGONALLY
            : pointer < 0xDD18 ? TurnCannonState.SHOOTING_DIAGONALLY
            : pointer < 0xDD27 ? TurnCannonState.TURNING_TO_SHOT_HORIZONTALLY : TurnCannonState.SHOOTING_HORIZONTALLY;
        Require(cannon.State == state, $"State mismatch at {age}.");
        observations++;
    }

    internal static void ObserveShot(CycleCannon cannon)
    {
        if (ReferenceEquals(tracked, cannon)) shots.Add(cannon.FrameCounter);
    }

    private static string Hash(ITexture texture)
    {
        if (textureHashes.TryGetValue(texture, out string? hash)) return hash;
        var rectangle = texture.LockRectangle();
        try
        {
            byte[] pixels = new byte[texture.Width * texture.Height]; // Cannon frames use the normal L8 palette textures.
            for (int row = 0; row < texture.Height; row++)
                Marshal.Copy(rectangle.DataPointer + row * rectangle.Pitch, pixels, row * texture.Width, texture.Width);
            hash = Convert.ToHexString(SHA256.HashData(pixels));
            textureHashes.Add(texture, hash);
            return hash;
        }
        finally { texture.UnlockRectangle(); }
    }

    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}

public sealed class CycleCannon : TurnCannon
{
    public override void Render(IRenderTarget target)
    {
        Program.Observe(this);
        base.Render(target);
    }

    protected override EntityReference<TurnCannonShot> Shoot(Vector origin, Vector velocity, Vector smokeOrigin)
    {
        Program.ObserveShot(this);
        return base.Shoot(origin, velocity, smokeOrigin);
    }
}

// A stationary parent isolates the cannon's pause contract from the rolling-platform implementation.
public sealed class CycleBase : Entity, IControllable
{
    public bool Paused { get; private set; }
    public void Pause() => Paused = true;
    public void Resume() => Paused = false;
    protected override Box GetHitbox() => Box.EMPTY_BOX;
}

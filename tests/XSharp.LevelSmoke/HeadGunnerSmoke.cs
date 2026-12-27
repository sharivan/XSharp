using System.Runtime.InteropServices;
using System.Text.Json;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

internal static class HeadGunnerSmoke
{
    internal static int Run(BaseEngine engine, bool customer, Action<Sprite, string> checkRenderedSprite)
    {
        string mode = customer ? "customer" : "masspro";
        string binding = Environment.GetEnvironmentVariable("XSHARP_X3_HEAD_GUNNER") ??
            Environment.GetEnvironmentVariable("XSHARP_CVAR_SV_X3_HEAD_GUNNER") ?? "";
        Require(engine.CurrentGame == OriginalGame.X3 && engine.CurrentStage == 1 &&
            engine.CurrentCheckpoint.Point == 0, "Select X3/01 checkpoint 0.");
        Require(binding == mode && engine.Console.Variables["sv_x3_head_gunner"].String == mode,
            $"Expected {mode} from the startup environment, got '{binding}'.");

        // $3C:D18A is the first ordinary event $18 in Blast Hornet. Admit its
        // column at scroll X=800, then center the view without reaching X=1232.
        var gun = engine.Entities.OfType<HeadGunner>().Single(g => g.Origin == new Vector(1072, 928));
        Require(gun.SpawnOnCameraColumn && !gun.Alive && gun.InitialFacing == HeadGunnerFacing.Right,
            "Missing the dormant right-facing gun at (1072,928).");
        engine.Camera.FocusOn = null!;
        engine.NoCameraConstraints = true;
        var player = engine.Player;
        player.GodMode = player.NoClip = true;
        player.Velocity = default;
        player.Origin = (1024, 920); // Behind the gun, preserving its initial countdown.
        engine.Camera.SetOrigin((928, 920), false);
        for (int i = 0; i < 3; i++) BaseEngine.RunSingleFrame();
        engine.Camera.SetOrigin((1056, 920), false);
        for (int i = 0; i < 3; i++) BaseEngine.RunSingleFrame();
        Require(gun.Alive && gun.Visible && gun.Direction == Direction.RIGHT &&
            gun.Origin.RoundToFloor() == new Vector(1072, 920) && gun.AttackTicks == 48,
            $"Unexpected admission at {gun.Origin}, alive={gun.Alive}, countdown={gun.AttackTicks}.");
        Require(gun.Health == (customer ? 18 : 12) && gun.ContactDamage == (customer ? 6 : 4) &&
            gun.AnimationSelector == (customer ? 1 : 0), $"Wrong {mode} body profile.");
        CheckFrame(gun, customer, shot: false);
        // Right-facing placement, with slot 01D2 or 0086 applied before submission.
        // Include positions in the signature so shifting the pivot also fails.
        checkRenderedSprite(gun, customer
            ? "9A4C5F691741FB15854C3859516443B61A0AE646CEE5AE2829FA2FD13A56A7FE"
            : "106751D77B3C923E9156CABAF0CD1C1F9FCF0FF960A23A2CEBD4B853CC1556AD");

        player.Origin = (1144, 920);
        for (int i = 0; i < 68; i++)
        {
            BaseEngine.RunSingleFrame();
            var shot = engine.Entities.OfType<HeadGunnerShot>().SingleOrDefault(s =>
                s.Alive && !s.MarkedToRemove && s.Visible && s.FlightTicks > 0);
            if (shot == null) continue;
            Require(!shot.IsBallistic && shot.Reinforced == customer && shot.Origin.Y.Floor() == 912 &&
                shot.LaunchVelocity.X == FixedSingle.FromSubpixels(customer ? 0x370 : 0x270),
                $"Wrong {mode} shot at {shot.Origin}, velocity={shot.LaunchVelocity}.");
            Require(shot.FlightTicks == 1 && shot.AnimationFrame == 19, "Missing first projectile image.");
            CheckFrame(shot, customer, shot: true);
            checkRenderedSprite(shot, customer
                ? "6AA6C7E9EE3E91D322C3A10F5566757D6113392F2772D551207B89EFEE2A679B"
                : "D8D5F85D5A532E5366C3D4645E87734D1DF7A53E989692B3CA1C1D46DFF3D339");
            BaseEngine.RunSingleFrame();
            Require(shot.FlightTicks == 2 && shot.AnimationFrame == 20, "Missing second projectile image.");
            CheckFrame(shot, customer, shot: true);
            checkRenderedSprite(shot, customer
                ? "AA914B815BCC9E3AD3FC88136CD738D7564CF540741F219D705E1E03961FE021"
                : "28418C27DCF6A7B2EDB592EB788B20644CA052EB3E37315B7C177396E11D8CCE");
            Console.WriteLine(JsonSerializer.Serialize(new
            {
                headGunner = mode, originalSlots = engine.UseOriginalObjectSlots,
                bodyPalette = gun.PaletteName, shotPalette = shot.PaletteName, firstFlight = i + 1
            }));
            return 0;
        }
        throw new InvalidOperationException($"No visible first {mode} shot. Countdown={gun.AttackTicks}.");
    }

    private static void CheckFrame(Sprite actor, bool customer, bool shot)
    {
        var palette = actor.Palette ?? throw new InvalidOperationException($"Missing palette on {actor}.");
        Require(actor.SpriteSheetName == HeadGunner.Data.Key &&
            palette.Name == (customer ? HeadGunnerCustomer.Data.Key : HeadGunner.Data.Key),
            $"Wrong sheet or palette on {actor}.");
        // Opaque BGR555 entries from $0C:E6E8 and $0C:E708. The engine
        // expands components with << 3 and makes index zero transparent.
        int[] words = [0, 0x1190, 0x4090, 0x5154, 0x6218,
            customer ? 0x000E : 0x0140, customer ? 0x0057 : 0x1206, customer ? 0x193F : 0x230C,
            0x4188, 0x5A0E, 0x7294, 0x318C, 0x5294, 0x739C, 0x129C, customer ? 0x1084 : 0x18C6];
        Require(palette.GetColor(0).A == 0, $"Opaque index zero on {actor}.");
        for (int i = 1; i < words.Length; i++)
        {
            var color = palette.GetColor(i);
            int word = words[i];
            Require(color.A == 255 && color.R == (word & 31) * 8 &&
                color.G == ((word >> 5) & 31) * 8 && color.B == ((word >> 10) & 31) * 8,
                $"{palette.Name} entry {i} differs from ${word:X4}.");
        }

        // Confirm the live indexed frame actually references the changed ramp.
        int pose = actor.CurrentAnimation.CurrentFrame;
        Require(actor.CurrentAnimationName == "Original" && (shot ? pose is 19 or 20 : pose == (customer ? 1 : 0)),
            $"Unexpected {actor} image {pose}.");
        var frame = actor.SpriteSheet.GetFrameSequence("Original")[pose];
        var texture = frame.Texture;
        int width = frame.BoundingBox.Width.Floor(), height = frame.BoundingBox.Height.Floor();
        Require(width <= texture.Width && height <= texture.Height, $"Image {pose} exceeds its texture.");
        var data = texture.LockRectangle();
        int used = 0;
        try
        {
            for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                byte index = Marshal.ReadByte(data.DataPointer, y * data.Pitch + x);
                if (index >= 16) throw new InvalidOperationException($"Unexpected color {index} at ({x},{y}).");
                used |= 1 << index;
            }
        }
        finally { texture.UnlockRectangle(); }
        int expected = (1 << 5) | (1 << 6) | (1 << 15) | (shot ? 0 : 1 << 7);
        Require((used & expected) == expected, $"Image {pose} lacks the native color indices.");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}

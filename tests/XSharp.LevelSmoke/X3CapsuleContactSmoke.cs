using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

internal static class X3CapsuleContactSmoke
{
    private static void Require(bool test, string message)
    { if (!test) throw new InvalidOperationException(message); }

    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        var anchor = engine.Player.Origin.RoundToFloor() + new Vector(48, 0);
        engine.EquipArmor(ArmorParts.Legs, null);
        var cases = new List<object>();
        foreach (bool roof in new[] { false, true })
        foreach (bool leftOfCapsule in new[] { true, false })
        {
            var origin = anchor + new Vector(0, roof ? -96 : 0);
            var player = engine.Player;
            player.NoClip = false; player.InputLocked = false; player.Invincible = true;
            player.Origin = origin + new Vector(leftOfCapsule ? -37 : 37, -50);
            player.StopMoving(); player.State = PlayerState.FALL;
            var capsule = engine.Entities.Create<ArmorCapsuleX3>(new
            { Origin = origin, Sequence = X3CapsuleSequence.Legs, KillOnOffscreen = false }).Target;
            capsule.Spawn(); input(Keys.NONE);
            for (int tick = 0; tick < 3; tick++) BaseEngine.RunSingleFrame();
            var side = leftOfCapsule ? Direction.RIGHT : Direction.LEFT;
            Require(!capsule.PlayerControlled, "Side-contact probe accidentally entered the capsule scene.");
            Require(capsule.GetPlayerSolidContact(player).WallJumpSide == side && player.GetWallJumpDir() == side,
                "Expanded native side contact did not reach the player controller.");
            Require(!player.BlockedLeft && !player.BlockedRight,
                "Expanded wall-jump tolerance became a physical blocking side.");
            Require(player.WorldCollider.BlockedUp == roof, "Prepared roof/clearance case does not match the loaded level.");
            Require(player.CanWallJump, "Real capsule side contact was discarded by ordinary geometry probes.");
            input(Keys.JUMP); BaseEngine.RunSingleFrame();
            Require(player.WallJumping, "The real capsule failed to initiate a wall jump.");
            int index = capsule.Index;
            string Observe() => JsonSerializer.Serialize(new
            {
                x = (double)player.Origin.X, y = (double)player.Origin.Y,
                vx = (double)player.Velocity.X, vy = (double)player.Velocity.Y,
                player.State, player.WallJumping, player.WallJumpAge, player.InputLocked,
                worldCeiling = player.WorldCollider.BlockedUp,
                contact = capsule.GetPlayerSolidContact(player)
            });
            using var snapshot = new MemoryStream();
            using (var writer = new BinaryWriter(snapshot, System.Text.Encoding.UTF8, true)) engine.Serialize(writer);
            string initial = Observe();
            var startY = player.Origin.Y;
            var trace = new List<string> { initial };
            for (int tick = 0; tick < 10; tick++) { BaseEngine.RunSingleFrame(); trace.Add(Observe()); }
            bool expectedMotion = roof
                ? !player.WallJumping && player.Velocity.Y >= 0 && player.Origin.Y >= startY
                : player.Velocity.Y < 0 && player.Origin.Y < startY &&
                    (leftOfCapsule ? player.Velocity.X < 0 : player.Velocity.X > 0);
            Require(expectedMotion, $"Unexpected capsule wall jump (left={leftOfCapsule}, roof={roof}): {string.Join(';', trace)}");
            string expected = Observe(); var rng = engine.RNG.Value;
            snapshot.Position = 0;
            using (var reader = new BinaryReader(snapshot, System.Text.Encoding.UTF8, true)) engine.Deserialize(reader);
            player = engine.Player;
            capsule = engine.Entities.OfType<ArmorCapsuleX3>().Single(e => e.Index == index);
            Require(initial == Observe(), "Solid-controller contact changed while restoring the engine state.");
            for (int tick = 0; tick < 10; tick++) BaseEngine.RunSingleFrame();
            Require(expected == Observe() && rng == engine.RNG.Value, "Object-contact wall jump diverged after restore.");
            cases.Add(new { leftOfCapsule, roof, trace });
            capsule.Kill(); input(Keys.NONE); BaseEngine.RunSingleFrame();
        }
        Require(engine.ROMPath == null, "Object-contact test acquired a runtime ROM dependency.");
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            capsuleObjectWallJump = true, directions = 2, roofAndClearanceCases = 4, expandedSideTolerance = true,
            separateBlockingSides = true, upwardAndAwayImpulse = true, binaryAndRngContinuation = true,
            ordinaryRoofStillStopsImpulse = true, cases,
            noRom = true, muted = true,
            physicsProfile = engine.Player.Physics.Name,
            scope = "Real X3 capsule and production player in a prepared Sponge fixture; original rendered-room and task scheduling parity remain separate."
        }));
        return 0;
    }
}

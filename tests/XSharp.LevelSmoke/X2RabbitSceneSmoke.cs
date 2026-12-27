using System.Text.Json;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X2;
using Keys = XSharp.Engine.Keys;

internal static class X2RabbitSceneSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> step, Func<int[]> readStage, Func<Sprite, int[]> readSprite)
    {
        var player = engine.Player;
        int frames = 0;
        void Require(bool valid, string reason)
        {
            if (!valid)
                throw new InvalidOperationException($"X2/{engine.CurrentStage:D2} scene +{frames}, " +
                    $"player={player.Origin}, camera={engine.Camera.LeftTop}: {reason}");
        }

        void Tick(Keys keys = Keys.NONE)
        {
            step(keys);
            frames++;
            Require(player.Alive && !player.MarkedToRemove, "Player lost during the approach.");
        }

        void Until(Func<bool> ready, int limit, string reason, Keys keys = Keys.NONE)
        {
            for (int i = 0; i < limit && !ready(); i++) Tick(keys);
            Require(ready(), reason);
        }

        // Compare the actual stage with the same sprite rendered against the host's clear color.
        // The isolated pass replaces the stage texture, so advance a frame between samples.
        int[] CheckVisible(Sprite actor, int[]? empty = null)
        {
            Require(actor.Alive && !actor.MarkedToRemove && actor.Visible, $"Inactive {actor}.");
            var stage = readStage();
            var sprite = readSprite(actor);
            int scale = sprite.Length / (256 * 224);
            Require(scale > 0 && stage.Length == sprite.Length && (empty == null || empty.Length == sprite.Length),
                "Unexpected render target dimensions.");
            int visible = 0, added = 0;
            for (int i = 0; i < sprite.Length; i++)
            {
                int color = sprite[i] & 0xFFFFFF;
                if (color == 0x010203 || (stage[i] & 0xFFFFFF) != color) continue;
                visible++;
                if (empty != null && (empty[i] & 0xFFFFFF) == 0x010203) added++;
            }
            Require(visible >= 32 * scale && (empty == null || added >= 8 * scale),
                $"{actor} at {actor.Origin}: {visible} visible pixels, {added} outside the empty hull.");
            return sprite;
        }

        Require(engine.CurrentGame == OriginalGame.X2 && engine.PlayerProfile.SourceGame == OriginalGame.X2 &&
            engine.CurrentStage is 6 or 8 && engine.CurrentCheckpoint.Point == 0, "Use X2/06 or X2/08, point 0, X2 player.");
        bool neutral = engine.CurrentStage == 6;
        var marker = engine.Entities.OfType<RabbitRideArmor>().Single();
        var pilots = engine.Entities.OfType<RideroidG>().OrderBy(p => p.Origin.X.Floor()).ToArray();
        var expected = neutral ? Array.Empty<(int, int, bool)>() :
            new[] { (592, 1871, false), (800, 1888, true), (1104, 1920, true), (1296, 1920, true) };
        Require(marker.Origin == (neutral ? new Vector(1088, 872) : new Vector(800, 1696)) &&
            marker.OffsetFromApproach && marker.SpawnOnCameraColumn && !RabbitRideArmor.SlotOccupied(engine),
            $"Expected a dormant neutral placement, got {marker.Origin}.");
        Require(pilots.All(p => !p.ArmorOnly) &&
            pilots.Select(p => (p.Origin.X.Floor(), p.Origin.Y.Floor(), p.StartsMounted)).SequenceEqual(expected),
            "Incorrect pilot or mounted enemy placements.");

        // Seek to the preceding column after normal startup. This exercises local event admission
        // and interaction, without measuring traversal time from the checkpoint.
        Sprite source = neutral ? marker : pilots[0];
        var anchor = source.Origin;
        int column = anchor.X.Floor() & ~31, centerY = anchor.Y.Floor() - 24;
        engine.Camera.FocusOn = null!;
        engine.NoCameraConstraints = true;
        player.GodMode = player.NoClip = true;
        player.Velocity = default;
        player.Origin = anchor + (neutral ? -48 : -112, -16);
        engine.Camera.SetOrigin((column - 160, centerY), false);
        Tick();
        Require(!source.Alive && !source.Spawning, "Source admitted before its column.");
        engine.Camera.SetOrigin((column - 128, centerY), false);
        Tick();
        Tick();
        engine.Camera.SetOrigin((column - 40, centerY), false);
        Tick();
        Until(() => source.Alive && engine.Entities.OfType<RabbitRideArmor>().Any(a => a.Alive && !a.MarkedToRemove),
            12, "Camera crossing did not admit the expected source and armor.");
        var armor = engine.Entities.OfType<RabbitRideArmor>().Single(a => a.Alive && !a.MarkedToRemove);
        Require(ReferenceEquals(armor, marker) == neutral && armor.Rider == null &&
            armor.Origin.X.Floor() == anchor.X.Floor() + 32 && armor.Direction == Direction.LEFT,
            $"Wrong unoccupied vehicle at {armor.Origin}, direction={armor.Direction}.");
        if (neutral)
        {
            Until(() => armor.Landed && armor.Control.CanMount && !armor.CameraShakeActive, 60, "Armor never settled.");
            Require(armor.CurrentAnimation.CurrentFrame == RabbitRideArmorVisuals.IdleImage, "Wrong empty cockpit image.");
        }
        var emptyOrigin = armor.Origin;
        var empty = CheckVisible(armor);

        player.NoClip = false;
        player.Velocity = default;
        Tick();
        if (neutral)
        {
            Until(() => player.MountedVehicle != null, 120, "Walking into the idle sensor did not mount X.", Keys.RIGHT);
            Tick();
            Require(player.MountedVehicle == armor && armor.Rider == player && armor.Control.Mounted &&
                !player.Visible && player.InputLocked && armor.Phase == RabbitRideArmorState.Mounting &&
                armor.CurrentAnimation.CurrentFrame == RabbitRideArmorVisuals.IdleImage && armor.Origin == emptyOrigin,
                $"Incorrect boarding state at {armor.Origin}, phase={armor.Phase}.");
            CheckVisible(armor, empty);
            Until(() => armor.Phase == RabbitRideArmorState.Standing, 48, "Boarding never completed.");
            Require(player.Origin.RoundToFloor() == armor.Origin.RoundToFloor(), "Rider detached from the standing body.");
            for (int i = 0; i < 5; i++) Tick(Keys.JUMP);
            Require(!armor.Landed && armor.Origin.Y < emptyOrigin.Y && armor.Rider == player, "No mounted ascent.");
            Tick(Keys.UP);
            Until(() => player.MountedVehicle == null, 5, "Up + new Jump did not eject X.", Keys.UP | Keys.JUMP);
            Require(!armor.Landed && armor.Rider == null && !armor.Control.Mounted && player.Velocity.Y < 0 &&
                player.Visible && !player.InputLocked && player.CheckCollisionWithWorld &&
                player.CheckCollisionWithSolidSprites && player.CheckTouchingEntities, "Air exit left invalid rider state.");
            var launch = player.Origin.Y;
            Tick(Keys.LEFT | Keys.JUMP);
            Tick(Keys.LEFT | Keys.JUMP);
            Require(player.Origin.Y < launch, "X lost upward motion after ejection.");
            Until(() => armor.Landed && armor.Control.CanMount, 70, "Empty armor failed to rearm.", Keys.LEFT);
            Require(armor.Rider == null && player.MountedVehicle == null, "X was reclaimed without a new approach.");
        }
        else
        {
            var pilot = pilots[0];
            Require(pilot.Health == 3 && !marker.Alive && !marker.Spawning, "Waiting pilot started mounted.");
            CheckVisible(pilot);
            Until(() => player.Origin.X >= anchor.X - 80, 48, "X failed to approach the waiting pilot.", Keys.RIGHT);
            Until(() => pilot.Origin.Y < anchor.Y - 4 && pilot.Health == 3, 90, "Pilot failed to jump for the armor.");
            Until(() => pilot.Health == 48 && !armor.Alive, 90, "Pilot failed to consume the free armor.");
            Tick();
            Require(!RabbitRideArmor.SlotOccupied(engine) && !marker.Alive && !marker.Spawning &&
                player.MountedVehicle == null && armor.Rider == null, "Enemy boarding leaked a rider or armor slot.");
            CheckVisible(pilot);
        }

        for (int channel = 0; channel < 8; channel++)
            Require(engine.GetSoundChannelByIndex(channel) is XSharp.Engine.Sound.NAudioSoundChannel { Muted: true, OutputVolume: 0 },
                $"Unmuted output on channel {channel}.");
        Console.WriteLine(JsonSerializer.Serialize(new { x2Rabbit = engine.CurrentStage, scriptedApproach = true,
            owner = neutral ? "player-air-exit" : "enemy-boarding", frames, originalSlots = engine.UseOriginalObjectSlots, muted = true }));
        return 0;
    }
}

using System.Security.Cryptography;
using XSharp.Engine.Demos;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X2TeleportPlayerTests
{
    private static void VerifyRecovery(X2NormalGameplayClock run, X2CameraBoundsControl bounds, byte[] image,
        DemoMovie inputs, int cursor, Func<ushort, ushort, byte> terrain, Entrants entrants, ulong occupied,
        X2PaletteUploadTask palette, ushort paletteLink, byte[] items, X2NmiAudioState audio,
        byte equipment, SnesObjectSlot releasedSlot)
    {
        Assert.Equal(367, cursor);
        var handlers = new int[40];
        var sprites = new X2Cx4SpriteRecord[64];
        using var proof = new X2AirborneSearchTests.SpriteLists();
        using var state = new BinaryWriter(new MemoryStream());
        using var timing = new BinaryWriter(new MemoryStream());
        var crystal = new X2CrystalHunterTask(releasedSlot, terrain);
        var commands = new Queue<byte>();
        if (audio.Pending) commands.Enqueue(audio.Command);
        bool firing = false;
        X2ImpactSparkTask? impact = null;
        X2TracerPlacement? tracer = null;
        X2GraphicsTrigger[] triggers = [];
        byte floor = 8;
        while (cursor < 419)
        {
            audio = commands.TryDequeue(out var command) ? new(true, true, command) : default;
            Assert.NotNull(run.BeginDisplay(X2NormalPlayerAdmission.Pad(inputs[cursor++]), audio));
            var prior = run.Player;
            long stageEntry = run.Clock.MasterCycles;
            firing |= (run.Pressed & 0x4000) != 0;
            var move = firing
                ? run.DispatchCrystalHunter(crystal, occupied, terrain, equipment, image)
                : run.DispatchIdleWeapon(occupied, terrain, (equipment & 2) != 0, image.AsSpan(6 * 0x8000, 0x8000),
                    weaponSlots: 0);
            long early = run.Clock.MasterCycles;
            X2NormalStageTasks.AllocateEffects(prior, move, entrants.Effects, entrants.FractionsY);
            if (move.SelectionSound is byte sound) commands.Enqueue(sound);
            if (move.RefreshArmor && move.Player.Mode is 0x54 or 0x14) commands.Enqueue(10);
            if (prior.Mode == 8 && move.Player.Mode == 4)
            {
                floor = 0;
                commands.Enqueue(9);
            }
            if (move.Player.Mode == 6 || move.Player.Mode == 8 && prior.Mode != 8)
                floor = 8;
            if (crystal.Cue is byte cue) commands.Enqueue(cue);
            entrants.Small = move.SmallSlots;
            entrants.Visit(run, floor, image, weapons: crystal.Weapon is { } active ? [active] : [],
                crystal: firing ? crystal : null);
            if (entrants.EnemyCue is byte other) commands.Enqueue(other);
            run.ResolvePlayer(floor, 0, terrain,
                pool10D8: crystal.HandlerMasterCycles > 0 ? [crystal.HandlerMasterCycles] : [],
                pool0D18: [.. entrants.EnemyWork]);
            long resolved = run.Clock.MasterCycles;
            run.TrackCamera(bounds);
            long tracked = run.Clock.MasterCycles;
            var supports = entrants.VisitSupports(run, image.AsSpan(0x2F * 32768, 32768));
            occupied = entrants.Small;
            int count = 0;
            if (crystal.CreatedImpact is { } created)
            {
                Assert.Null(impact);
                impact = created;
            }
            int impactWork = impact?.Visit(run.CameraX, run.CameraY) ?? 0;
            if (impact?.Sprite is { } spark) sprites[count++] = spark;
            if (impact is { Released: true })
            {
                occupied &= ~(1UL << impact.Slot);
                impact = null;
            }
            int first = count;
            if (crystal.Sprite is { } projectile) sprites[count++] = projectile;
            if (entrants.ShieldSprite is { } shield) sprites[count++] = shield;
            int visited = X2NormalStageTasks.VisitEffects(run, entrants.Effects, entrants.FractionsY, ref occupied,
                handlers, sprites, ref count, out int sparks);
            if (impactWork > 0) handlers[visited++] = impactWork;
            int front = count - sparks;
            if (entrants.DiskSprite is { } disk)
            {
                sprites.AsSpan(front, sparks).CopyTo(sprites.AsSpan(front + 1));
                sprites[front] = disk;
                count++;
            }
            if (tracer is { } marker)
            {
                handlers[visited++] = X2SmallObjectWorkPlanner.ItemTracerMarker(marker.X, marker.Y, run.CameraX,
                    run.CameraY, true, out bool retired);
                Assert.False(retired);
            }
            var placements = new X2TriggerPlacementBuffer((ushort)((1 << triggers.Length) - 1),
                entrants.Occupied, true, occupied,
                tracer is { } live ? [paletteLink, live.PlacementAddress] : [paletteLink]);
            byte[] counts = [(byte)first, (byte)(front - first), (byte)(count - front), (byte)entrants.Behind.Count, 0, 0];
            var behind = entrants.Behind.ToArray();
            int update = palette.Visit(run.Loader.Queue, image.AsSpan(5 * 32768, 32768),
                image.AsSpan(6 * 32768, 32768), 1, (ushort)(run.Player.Motion.XRaw >> 8),
                (ushort)(run.Player.Motion.YRaw >> 8), 26).IntrinsicMasterCycles;
            proof.Append(run, sprites.AsSpan(0, count), behind, counts);
            var end = run.CompleteDisplay(image, 1, [update, .. supports, .. handlers.AsSpan(0, visited)],
                triggers, 26, 26, true, sprites.AsSpan(0, count), behind, previousResident: true, commandResident: true,
                placements: placements, enemyLinks: entrants.Links, itemSlots: items, priorityCounts: counts);
            Assert.False(end.Discarded);
            for (int i = 0; i < triggers.Length; i++)
            {
                Assert.False(end.Triggers[i].Retired);
                triggers[i] = end.Triggers[i].Retain(triggers[i]);
            }
            triggers = [.. triggers, .. placements.Added];
            if (placements.Markers.Count != 0)
            {
                Assert.Null(tracer);
                tracer = Assert.Single(placements.Markers);
                occupied = placements.OccupiedSmall!.Value;
            }
            Assert.Empty(placements.Palettes);
            foreach (var entry in placements.PendingEnemies)
                entrants.Place(entry);
            Assert.Equal(placements.OccupiedEnemies!.Value, entrants.Occupied);

            timing.Write(stageEntry);
            timing.Write(early);
            timing.Write(resolved);
            timing.Write(tracked);
            timing.Write(end.ArmorEntry);
            timing.Write(end.EventScanEntry);
            timing.Write(end.HudEntry);
            timing.Write(end.SlotAcknowledgement);
            X2AirborneSearchTests.WriteState(state, run, occupied);
            state.Write(run.Player.Arm.Weapon33);
            if (firing)
            {
                state.Write((ushort)(crystal.Emission.Energy & 0x7FFF));
                state.Write(crystal.Total);
                state.Write(crystal.Captured);
                if (crystal.Weapon is { } weapon)
                {
                    var slot = crystal.State;
                    state.Write((byte)slot.X);
                    state.Write((ushort)(slot.X >> 8));
                    state.Write((byte)slot.Y);
                    state.Write((ushort)(slot.Y >> 8));
                    state.Write(slot.Vx);
                    state.Write(slot.NativeVy);
                    state.Write(slot.Remaining);
                    state.Write(slot.Script);
                    state.Write(slot.Image);
                    state.Write(weapon.InhibitContact);
                }
            }
            if (cursor == 400)
                Check(33, 257, "EAF878111D03DBC22A0F7849B3703A6A7FCA707D0C55F147E5FC4A21C0008B75",
                    "CDF1B47BD39D8EC0B6AA1944BECFBAAC716ABA2499E201E2FA36820DE9E5DC40",
                    "5950EFAE99D161671711CF51EFD3B49357CB34E523387FBF2EF2C0F522133464");
        }
        Assert.Equal(2, run.Player.Arm.Weapon33);
        Assert.Equal(0, crystal.TargetSlot);
        Assert.Equal(new byte[] { 0x42, 0x20 }, commands);
        Check(19, 150, "9BFB7F7E37FCE624D0635EE1468498AD3050CC8594BC1B79A6447DDF0EDB0C65",
            "0935ADD72058BA925B428A5FCBFC6422EE8892C042DF9944B97D233BC5AA9B5E",
            "124FB58F6A66E3428C3DC6FFC66E499C102D3D3805A0FCF800C77A4E2D56538F");

        void Check(int visits, int total, string schedule, string states, string lists)
        {
            Assert.Equal(schedule, Digest(timing));
            Assert.Equal(states, Digest(state));
            proof.Check(visits, total, lists);
        }

        static string Digest(BinaryWriter writer)
        {
            var stream = (MemoryStream)writer.BaseStream;
            string digest = Convert.ToHexString(SHA256.HashData(stream.ToArray()));
            stream.SetLength(0);
            return digest;
        }
    }
}

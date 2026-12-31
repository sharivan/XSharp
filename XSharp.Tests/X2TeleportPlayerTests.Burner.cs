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
        byte equipment, SnesObjectSlot releasedSlot, X2ChargeParticleTask particle)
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
        while (cursor < 452)
        {
            audio = commands.TryDequeue(out var command) ? new(true, true, command) : default;
            Assert.NotNull(run.BeginDisplay(X2NormalPlayerAdmission.Pad(inputs[cursor++]), audio));
            var prior = run.Player;
            long stageEntry = run.Clock.MasterCycles;
            firing |= (run.Pressed & 0x4000) != 0;
            var move = firing
                ? run.DispatchCrystalHunter(crystal, occupied, terrain, equipment, image, particle)
                : run.DispatchIdleWeapon(occupied, terrain, (equipment & 2) != 0, image.AsSpan(6 * 0x8000, 0x8000),
                    weaponSlots: 0);
            long early = run.Clock.MasterCycles;
            X2NormalStageTasks.AllocateEffects(prior, move, entrants.Effects, entrants.FractionsY);
            if (move.SelectionSound is byte sound) commands.Enqueue(sound);
            if (move.RefreshArmor && move.Player.Mode is 0x54 or 0x14) commands.Enqueue(10);
            if (move.ChargeParticleRequested) commands.Enqueue(2);
            if (prior.Mode is 8 or 6 && move.Player.Mode == 4)
            {
                floor = 0;
                commands.Enqueue(9);
            }
            if (prior is { Mode: 6, Substate: 0 }) commands.Enqueue(8);
            if (move.Player.Mode == 6 || move.Player.Mode == 8 && prior.Mode != 8)
                floor = 8;
            if (crystal.Cue is byte cue) commands.Enqueue(cue);
            entrants.Small = move.SmallSlots;
            entrants.Visit(run, floor, image, weapons: crystal.Weapon is { } active ? [active] : [],
                crystal: firing ? crystal : null);
            if (entrants.EnemyCue is byte other) commands.Enqueue(other);
            run.ResolveChargingPlayer(floor, 0, terrain, particle, run.Player.ArmCharge, 16, (equipment & 2) != 0,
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
            int extra = (particle.Submitted ? 1 : 0) + (entrants.DiskSprite.HasValue ? 1 : 0);
            sprites.AsSpan(front, sparks).CopyTo(sprites.AsSpan(front + extra));
            count = front;
            if (particle.Submitted) sprites[count++] = particle.Sprite;
            if (entrants.DiskSprite is { } disk) sprites[count++] = disk;
            count += sparks;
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
            if (cursor >= 439)
            {
                state.Write(run.Player.Contact2C);
                state.Write(crystal.ActorContact);
                state.Write(run.Player.Arm.PaletteCountdown5A);
                state.Write(run.Player.Arm.PaletteTimer5B);
                state.Write(run.Player.Arm.PaletteSelector82);
            }
            if (cursor == 400)
                Check(33, 257, "EAF878111D03DBC22A0F7849B3703A6A7FCA707D0C55F147E5FC4A21C0008B75",
                    "CDF1B47BD39D8EC0B6AA1944BECFBAAC716ABA2499E201E2FA36820DE9E5DC40",
                    "5950EFAE99D161671711CF51EFD3B49357CB34E523387FBF2EF2C0F522133464");
            if (cursor == 419)
            {
                Assert.Equal(2, run.Player.Arm.Weapon33);
                Assert.Equal(0, crystal.TargetSlot);
                Assert.Equal(new byte[] { 0x42, 0x20 }, commands);
                Check(19, 150, "9BFB7F7E37FCE624D0635EE1468498AD3050CC8594BC1B79A6447DDF0EDB0C65",
                    "0935ADD72058BA925B428A5FCBFC6422EE8892C042DF9944B97D233BC5AA9B5E",
                    "124FB58F6A66E3428C3DC6FFC66E499C102D3D3805A0FCF800C77A4E2D56538F");
            }
            if (cursor == 438)
                Check(19, 152, "5D4EF9D0CFE5DA848757CF7B415C82EF7DD1A6750799E0E03B85E8AB2CEEFE77",
                    "975FB16E88340D005E91624840B72797035B553FBC1F61518711EF4746412B97",
                    "2FD45DA5C054AC1232288AFE04CCA61E1773A0B8F06CAAA2AC08E788C2A53302");
            if (cursor == 445)
                Check(7, 59, "C36F917C328AFA5D9657D8A56FAB4B71B0AD9E0A22BB76B0DB4AFF0B28669A61",
                    "81F661F15C025E6D1D0DC1A851053EF5E59F9690745F3912E435324DF4E1F348",
                    "AB625CC8100D1DCB16F3E4F75EDA534BB22F8DB6E47719B9671442B7DE45A7E0");
        }
        Check(7, 63, "C4602460208F920FE68C56E0319CB91E5BE76985BC1E281265452FEEC2BF6777",
            "4B0058A1D6B70D03CCA2D618A42540ED9E2DFA724CDEB4F71FC22C199D71A6A6",
            "277185C68B17547685470AEAFE7222DAA67A6B260EB9EB2D30435E1DF9D33624");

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

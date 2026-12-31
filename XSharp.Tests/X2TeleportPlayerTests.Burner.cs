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
        ReadOnlySpan<byte> initial, SnesObjectSlot releasedSlot, X2ChargeParticleTask particle)
    {
        Assert.Equal(367, cursor);
        byte equipment = initial[0x1FD0];
        byte lives = initial[0x1FB3];
        var inventory = new X2HeartInventory(initial[0x1FD1], initial[0x1FD1], initial[0x1FD3]);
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
        while (cursor < 606)
        {
            audio = commands.TryPeek(out var command) ? new(true, true, command) : default;
            var admission = run.BeginDisplay(X2NormalPlayerAdmission.Pad(inputs[cursor++]), audio);
            Assert.NotNull(admission);
            if (admission.Value.NmiEntry.HasValue && audio.Pending) commands.Dequeue();
            var prior = run.Player;
            long stageEntry = run.Clock.MasterCycles;
            firing |= (run.Pressed & 0x4000) != 0;
            bool crystalPass = firing && prior.Arm.Weapon33 == 2 && (run.Pressed & 0x30) == 0;
            var move = crystalPass
                ? run.DispatchCrystalHunter(crystal, occupied, terrain, equipment, image, particle)
                : run.DispatchSelectedWeapon(occupied, terrain, (equipment & 2) != 0, image.AsSpan(6 * 32768, 32768),
                    crystal.WeaponMask);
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
            if (prior is { Mode: 6 or 0x10, Substate: 0 }) commands.Enqueue(8);
            if (prior is { Mode: 0x12, Substate: 0 }) commands.Enqueue(0x12);
            if (move.Player.Mode == 0x12) floor = 0;
            if (move.Player.Mode == 6 && prior.Mode is not (6 or 0x10) || move.Player.Mode == 8 && prior.Mode != 8)
                floor = 8;
            if (crystal.Cue is byte cue) commands.Enqueue(cue);
            X2Cx4SpriteRecord? itemSprite = null;
            int itemWork = 0;
            if (items[0] != 0 && items[10] == 0x0B)
            {
                var graphics = X2PlacedHeartWork.Graphics(run.Loader, image.AsSpan(6 * 32768, 32768));
                var heart = X2PlacedHeartWork.Visit(items.AsSpan(0, 48), image.AsSpan(0x2F * 32768, 32768),
                    run.CameraX, run.CameraY, run.Player, inventory, terrain, graphics);
                Assert.False(heart.PausesActors);
                itemSprite = heart.Sprite;
                itemWork = heart.HandlerMasterCycles;
            }
            else if (items[0] != 0)
            {
                var life = X2PlacedLifeWork.Visit(items.AsSpan(0, 48), image.AsSpan(0x2F * 32768, 32768),
                    run.CameraX, run.CameraY, run.Player, inventory.Health, terrain, lives);
                if (life.SoundRequest is byte pickup) commands.Enqueue(pickup);
                if (life.UpdatedLives is byte updated) lives = updated;
                itemSprite = life.Sprite;
                itemWork = life.HandlerMasterCycles;
            }
            entrants.Small = move.SmallSlots;
            entrants.Visit(run, floor, image, weapons: crystal.Weapon is { } active ? [active] : [],
                crystal: firing ? crystal : null);
            if (entrants.EnemyCue is byte other) commands.Enqueue(other);
            run.ResolveChargingPlayer(floor, 0, terrain, particle, run.Player.ArmCharge, inventory.Health, (equipment & 2) != 0,
                pool10D8: crystal.HandlerMasterCycles > 0 ? [crystal.HandlerMasterCycles] : [],
                pool0D18: [.. entrants.EnemyWork], pool1518: itemWork != 0 ? [itemWork] : []);
            long resolved = run.Clock.MasterCycles;
            run.TrackCamera(bounds);
            long tracked = run.Clock.MasterCycles;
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
            if (itemSprite is { } item) sprites[count++] = item with { OwnerAddress = 0x1518 };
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
            int update = palette.Visit(run.Loader.Queue, image.AsSpan(5 * 32768, 32768),
                image.AsSpan(6 * 32768, 32768), 1, (ushort)(run.Player.Motion.XRaw >> 8),
                (ushort)(run.Player.Motion.YRaw >> 8), 26).IntrinsicMasterCycles;
            visited += entrants.VisitField(run, image, ref occupied, handlers.AsSpan(visited));
            var supports = entrants.VisitSupports(run, image.AsSpan(0x2F * 32768, 32768));
            var links = new List<ushort> { paletteLink };
            if (tracer is { } live) links.Add(live.PlacementAddress);
            if (entrants.Field?.Owner is { Retired: false } field) links.Add(field.PlacementAddress);
            var placements = new X2TriggerPlacementBuffer((ushort)((1 << triggers.Length) - 1),
                entrants.Occupied, true, occupied, [.. links]) { CollectMagneticFields = true };
            byte[] counts = [(byte)first, (byte)(front - first), (byte)(count - front), (byte)entrants.Behind.Count, 0, 0];
            var behind = entrants.Behind.ToArray();
            proof.Append(run, sprites.AsSpan(0, count), behind, counts);
            audio = commands.TryPeek(out command) ? new(true, true, command) : default;
            var end = run.CompleteDisplay(image, 1, [update, .. supports, .. handlers.AsSpan(0, visited)],
                triggers, 26, 26, true, sprites.AsSpan(0, count), behind, previousResident: true, commandResident: true,
                placements: placements, enemyLinks: entrants.Links, itemSlots: items, priorityCounts: counts, audio: audio);
            if (end.NmiEntry.HasValue && audio.Pending) commands.Dequeue();
            Assert.False(end.Discarded);
            for (int i = 0; i < triggers.Length; i++)
            {
                Assert.False(end.Triggers[i].Retired);
                if (end.Triggers[i].BoundWrites != 0)
                    bounds.Request(X2GraphicsTriggerWorkPlanner.ReadCameraRequest(triggers[i], 1,
                        image.AsSpan(2 * 32768, 32768), bounds.Requested));
                triggers[i] = end.Triggers[i].Retain(triggers[i]);
            }
            triggers = [.. triggers, .. placements.Added];
            if (!placements.ItemSlots.IsEmpty) placements.ItemSlots.CopyTo(items);
            if (placements.Fields.Count != 0)
            {
                Assert.Null(entrants.Field);
                entrants.Field = new(Assert.Single(placements.Fields), image.AsSpan(6 * 32768, 32768));
                occupied = placements.OccupiedSmall!.Value;
            }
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
            if (cursor >= 453)
            {
                var fieldTask = Assert.IsType<X2SteadyMagneticField>(entrants.Field);
                state.Write((byte)fieldTask.Applied);
                state.Write(run.Player.Motion.GravityY);
                state.Write(crystal.State.Remaining);
                // The dash spark can reuse the retired field slot. Its
                // +$11 now holds sprite attributes instead of a delay.
                state.Write(entrants.Effects[fieldTask.Owner.Slot]?.Flags11 ??
                    (fieldTask.Owner.Routine == 0 ? (byte)0 : fieldTask.Delay));
                state.Write(entrants.Occupied);
                state.Write(items, 0, 14);
                state.Write(items, 17, 8);
                state.Write(items, 26, 4);
                for (int i = 0; i < 40; i++)
                {
                    if ((fieldTask.Fragments & (1UL << i)) == 0) continue;
                    var piece = fieldTask.Fragment(i);
                    state.Write((byte)i);
                    state.Write(piece.X);
                    state.Write(entrants.FractionsY[i]);
                    state.Write(piece.Y);
                    state.Write(piece.Speed);
                    state.Write(piece.Target);
                }
            }
            if (cursor >= 529)
            {
                state.Write(lives);
                state.Write(inventory.Owned);
                state.Write(run.Player.Arm.Stock8E);
                state.Write(inventory.Health);
                state.Write(inventory.Capacity);
                state.Write(run.Player.Wall.SlideVelocity61);
                state.Write(checked((ushort)bounds.Effective.MaxX));
                state.Write(checked((ushort)bounds.Requested.MaxX));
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
            if (cursor == 452)
                Check(7, 63, "C4602460208F920FE68C56E0319CB91E5BE76985BC1E281265452FEEC2BF6777",
                    "4B0058A1D6B70D03CCA2D618A42540ED9E2DFA724CDEB4F71FC22C199D71A6A6",
                    "277185C68B17547685470AEAFE7222DAA67A6B260EB9EB2D30435E1DF9D33624");
            if (cursor == 482)
                Check(30, 266, "B6D38C23C15CD8629F8FA1FA8E01A74CB00412A056EAB9401D182580748E1F70",
                    "1062AF6FF83694252610AB2AA1DC186A586C757DB28291C8344B2E794EB116C5",
                    "EDF7FA66252A97CCBA41FCA5F49DD8AD972273CC1784C6A56697FB109772C6BA");
            if (cursor == 506)
                Check(24, 214, "3F42CC9A5E5155B4E95A3D4FA03C8F60029BBDB7D9799D57895AEEC3E6A8EA81",
                    "7000A27108307630A20F7F63A9F0A083B3B0CAEF9DA726881A51B6E078F7DF9D",
                    "D07E67810102E304EE7B7DE3614C1D7C38CD6F897831AB082969652E257CA89D");
            if (cursor == 528)
                Check(22, 154, "86F9EDFF8679524660C912C4BD26A381A4838A6B6248A202A1D144477B08FFB3",
                    "047B0003073935BC210BA14C8790F6327E7DCC784A1AEE996B1FCD9A14A2800E",
                    "4C37BE768EBBE1A3B8415565FA35B34F0F624A8419A96E2A5EE14C8134B62119");
            if (cursor == 559)
                Check(31, 180, "9526BA9EC738A1A1ED72B8392975E787DBE80A8D86B090F1A695A2260E691E06",
                    "610BE0A3FDEECDE70821724170B3715D1C057649D8D79FD048AB1537FF19EF13",
                    "BB9A4DBAC11A878E2724238A4C739C432A977D0DAA7E03235EA54B58638A518E");
            if (cursor == 580)
                Check(21, 152, "271C8B44165469C48DB519F64D21C69F0337A0679E785441262454967AA6AAA7",
                    "11FA15E93CD7614908B9EE9D505F1C471AFC6EA10833E90E68B3A12B1F545517",
                    "A0832F0D0B2A1CD537C029FC03B042BE1D328B389F166F4142A0D82D4402953A");
        }
        Check(26, 171, "E4FFD6F7BDEC97D00ECD7F423EC126CCD988E83AE044CCDEB7B62F6E1BDD0AB4",
            "B9471B5E14E57A454435BE278F9C5DF9CCC7DF3F9E17CE6EEF849846640ABC12",
            "59459AD0F335C7E46EA9230AE80F255F772665462D3AC4D334A0C3EB13522DFF");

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

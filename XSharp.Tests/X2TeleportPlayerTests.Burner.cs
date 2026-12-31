using System.Security.Cryptography;
using XSharp.Engine.Demos;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X2TeleportPlayerTests
{
    private static void VerifyRecovery(X2NormalGameplayClock run, X2CameraBoundsControl bounds, byte[] image,
        DemoMovie inputs, int cursor, Func<ushort, ushort, byte> terrain, Entrants entrants, ulong occupied,
        X2PaletteUploadTask palette, ushort paletteLink, byte[] items, X2NmiAudioState audio, bool arms)
    {
        Assert.Equal(367, cursor);
        var handlers = new int[40];
        var sprites = new X2Cx4SpriteRecord[64];
        using var proof = new X2AirborneSearchTests.SpriteLists();
        using var state = new BinaryWriter(new MemoryStream());
        using var timing = new BinaryWriter(new MemoryStream());
        while (cursor < 400)
        {
            Assert.NotNull(run.BeginDisplay(X2NormalPlayerAdmission.Pad(inputs[cursor++]), audio));
            var prior = run.Player;
            long stageEntry = run.Clock.MasterCycles;
            var move = run.DispatchIdleWeapon(occupied, terrain, arms, image.AsSpan(6 * 0x8000, 0x8000), weaponSlots: 0);
            long early = run.Clock.MasterCycles;
            X2NormalStageTasks.AllocateEffects(prior, move, entrants.Effects, entrants.FractionsY);
            audio = move.SelectionSound is byte sound ? new(true, true, sound)
                : move.RefreshArmor && move.Player.Mode == 0x54 ? new(true, true, 10) : default;
            entrants.Small = move.SmallSlots;
            entrants.Visit(run, 8, image);
            run.ResolvePlayer(8, 0, terrain, pool0D18: [.. entrants.EnemyWork]);
            long resolved = run.Clock.MasterCycles;
            run.TrackCamera(bounds);
            long tracked = run.Clock.MasterCycles;
            var supports = entrants.VisitSupports(run, image.AsSpan(0x2F * 32768, 32768));
            occupied = entrants.Small;
            int count = 0;
            if (entrants.ShieldSprite is { } shield) sprites[count++] = shield;
            int visited = X2NormalStageTasks.VisitEffects(run, entrants.Effects, entrants.FractionsY, ref occupied,
                handlers, sprites, ref count, out int sparks);
            int front = count - sparks;
            if (entrants.DiskSprite is { } disk)
            {
                sprites.AsSpan(front, sparks).CopyTo(sprites.AsSpan(front + 1));
                sprites[front] = disk;
                count++;
            }
            var placements = new X2TriggerPlacementBuffer(0, entrants.Occupied, true, occupied, [paletteLink]);
            byte[] counts = [0, (byte)front, (byte)(count - front), (byte)entrants.Behind.Count, 0, 0];
            var behind = entrants.Behind.ToArray();
            int update = palette.Visit(run.Loader.Queue, image.AsSpan(5 * 32768, 32768),
                image.AsSpan(6 * 32768, 32768), 1, (ushort)(run.Player.Motion.XRaw >> 8),
                (ushort)(run.Player.Motion.YRaw >> 8), 26).IntrinsicMasterCycles;
            proof.Append(run, sprites.AsSpan(0, count), behind, counts);
            var end = run.CompleteDisplay(image, 1, [update, .. supports, .. handlers.AsSpan(0, visited)],
                [], 26, 26, true, sprites.AsSpan(0, count), behind, previousResident: true, commandResident: true,
                placements: placements, enemyLinks: entrants.Links, itemSlots: items, priorityCounts: counts);
            Assert.False(end.Discarded);
            Assert.Empty(placements.Added);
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
        }
        Assert.Equal(2, run.Player.Arm.Weapon33);
        Assert.Equal("EAF878111D03DBC22A0F7849B3703A6A7FCA707D0C55F147E5FC4A21C0008B75",
            Convert.ToHexString(SHA256.HashData(((MemoryStream)timing.BaseStream).ToArray())));
        Assert.Equal("CDF1B47BD39D8EC0B6AA1944BECFBAAC716ABA2499E201E2FA36820DE9E5DC40",
            Convert.ToHexString(SHA256.HashData(((MemoryStream)state.BaseStream).ToArray())));
        proof.Check(33, 257, "5950EFAE99D161671711CF51EFD3B49357CB34E523387FBF2EF2C0F522133464");
    }
}

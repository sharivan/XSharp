using System.Security.Cryptography;
using XSharp.Engine.Demos;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X2TeleportPlayerTests
{
    // CPU observations after the regular actor pass include the arm before
    // its first active visit, the support contact and the falling body.
    private static void CheckReleasedShot(X2NormalGameplayClock run, X2CameraBoundsControl bounds,
        byte[] image, DemoMovie inputs, ReadOnlySpan<byte> ram, Entrants entrants, ulong occupied,
        Func<ushort, ushort, byte> terrain, byte[] items, Action<X2NormalGameplayClock> recordCamera)
    {
        using var tracked = new MemoryStream();
        using var fields = new BinaryWriter(tracked);
        using var armSlots = new MemoryStream();
        using var weapon = new BinaryWriter(armSlots);
        void RecordPlayer(int visit)
        {
            var p = run.Player;
            fields.Write((ushort)visit);
            fields.Write(p.Mode);
            fields.Write(p.Substate);
            void Coordinate(int n)
            {
                fields.Write((byte)n);
                fields.Write((ushort)(n >> 8));
            }
            Coordinate(p.Motion.XRaw);
            Coordinate(p.Motion.YRaw);
            fields.Write((short)p.Motion.VelocityX);
            fields.Write((short)p.Motion.VelocityY);
            fields.Write(p.Animation.Remaining);
            fields.Write(p.Animation.ScriptAddress);
            fields.Write(p.Flags11);
            fields.Write(p.Animation.FrameFlags);
            fields.Write(p.Animation.Flags);
            fields.Write(p.Contacts2B);
            fields.Write(p.Shot.Active35);
            fields.Write(p.Timers.TapTime);
            fields.Write(p.Timers.DashTime);
            fields.Write(p.DashBoost55);
            fields.Write(p.Arm.PaletteCountdown5A);
            fields.Write(p.Arm.PaletteTimer5B);
            fields.Write(p.Arm.Charged7D);
            fields.Write(p.Arm.Active7E);
            fields.Write(p.Arm.Stock8E);
            fields.Write(p.Arm.Stock8F);
            fields.Write(p.Arm.PaletteSelector82);
            fields.Write(p.FallFlags87);
            fields.Write(p.Arm.TriggerA5);
            fields.Write((byte)(run.Loader.Queue.Transfers.Length * 8));
            fields.Write((byte)run.Loader.Queue.UsedUnits);
        }
        Assert.Equal(0, run.Player.Arm.TriggerA5);
        RecordPlayer(240);
        weapon.Write((byte)255);
        run.TrackCamera(bounds);
        recordCamera(run);
        var nextWave = new X2TriggerPlacementBuffer(0, entrants.Occupied, queuePendingEnemies: true);
        var finish = run.CompleteDisplay(image, 1, [], [], 16, 16, false, [], [],
            previousResident: true, commandResident: true, placements: nextWave,
            enemyLinks: entrants.Links, itemSlots: items);
        Assert.Empty(nextWave.PendingEnemies);
        Assert.False(finish.Discarded);
        var task = new X2AirborneBusterTask(ram);
        for (int visit = 241; visit <= 262; visit++)
        {
            Assert.NotNull(run.BeginDisplay(X2NormalPlayerAdmission.Pad(inputs[257 + visit - 70])));
            var flight = run.DispatchAirborneBuster(task, occupied, terrain);
            Assert.InRange(flight.Weapons.Length, 0, 1);
            entrants.Visit(run, 8, task, flight.Weapons.IsEmpty ? null : flight.Weapons[0].PrimaryHitbox);
            run.ResolvePlayer(8, 0, terrain, flight.WeaponHandlers);
            RecordPlayer(visit);
            foreach (var shot in flight.Weapons)
            {
                weapon.Write((byte)3);
                weapon.Write((byte)shot.XRaw);
                weapon.Write((ushort)(shot.XRaw >> 8));
                weapon.Write((byte)shot.YRaw);
                weapon.Write((ushort)(shot.YRaw >> 8));
                weapon.Write(shot.VelocityX);
                weapon.Write(shot.VelocityY);
                weapon.Write(shot.Flags);
                weapon.Write(shot.Selector);
                weapon.Write(shot.Group);
                weapon.Write(shot.Image);
                weapon.Write(shot.Remaining);
            }
            weapon.Write((byte)255);
            run.TrackCamera(bounds);
            recordCamera(run);
            var scan = new X2TriggerPlacementBuffer(0, entrants.Occupied, queuePendingEnemies: true);
            var end = run.CompleteDisplay(image, 1, [], [], 16, 16, true,
                flight.BeforePlayer, flight.AfterPlayer, previousResident: true, commandResident: true,
                placements: scan, enemyLinks: entrants.Links, priorityCounts: flight.PriorityCounts, itemSlots: items);
            Assert.False(end.Discarded);
            Assert.Empty(scan.PendingEnemies);
        }
        Assert.Equal(1, entrants.SupportsReleased);
        Assert.Equal(1, entrants.BodiesDepleted);

        Assert.Equal("F047E01F2DAD8B6F1D82A0A4143FED36EFD2A9CF0741BF3743CA63D42C7973FB",
            Convert.ToHexString(SHA256.HashData(tracked.ToArray())));
        Assert.Equal("207D8915ABE0E4EBCDE7B12ABCEFEF1BCD97F82EF891D383AE3FE38B112188E0",
            Convert.ToHexString(SHA256.HashData(armSlots.ToArray())));
        Assert.Equal("62CD4F934E1713C2A74B09248FFEACF79686028CC136E1EABAE4BBFBDA7BD6E1",
            entrants.Digest());
    }
}

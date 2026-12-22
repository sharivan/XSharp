using System.Reflection;

using XSharp.Bosses.X3;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    // Observe the exact order of overlap requests without changing the boss,
    // switching its receiver or triggering a second animation during the test.
    private sealed class BossScanProbe : Weapon, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => OriginalGame.X3;
        public byte NativeWeaponIndex { get; set; }
        public bool Overlap { get; set; } = true;
        public List<int> Visits { get; set; } = null!;
        public int Slot { get; set; }

        internal void Arm(Player player)
        {
            Shooter = player;
            Alive = true;
            Damage = 0;
        }

        public override bool CanHit(Enemy enemy)
        {
            Visits.Add(Slot);
            return Overlap;
        }
    }

    private BossScanProbe ArmBossScan(List<int> visits, int slot, byte column = 0)
    {
        var type = typeof(BossScanProbe);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var shot = engine.Entities.Create<BossScanProbe>().Target;
        shot.Visits = visits;
        shot.Slot = slot;
        shot.NativeWeaponIndex = column;
        shot.Arm(engine.Player);
        if (engine.UseOriginalObjectSlots)
            Assert.True(engine.X3WeaponPool().Pool.TryAllocateAt(shot.Index, slot, out _));
        return shot;
    }

    private Action PrepareBossScan(Type type, bool slotted = true)
    {
        Floor();
        Target().Origin = (200, 160);
        if (slotted) EnableX3ProjectileSlots();
        var boss = (Enemy)Activator.CreateInstance(type)!;
        boss.Visible = true;
        if (boss is BlizzardBuffalo buffalo)
            typeof(BlizzardBuffaloControl).GetProperty(nameof(BlizzardBuffaloControl.Visible))!.SetValue(buffalo.Control, true);
        var pass = type.GetMethod(boss is BlastHornet ? "ResolveContacts" : "ResolveWeapons",
            BindingFlags.Instance | BindingFlags.NonPublic)!;
        return () => pass.Invoke(boss, boss is TunnelRhino ? [0x18] : null);
    }

    [Theory]
    [InlineData(typeof(BlastHornet))]
    [InlineData(typeof(BlizzardBuffalo))]
    [InlineData(typeof(GravityBeetle))]
    [InlineData(typeof(ToxicSeahorse))]
    [InlineData(typeof(VoltCatfish))]
    [InlineData(typeof(CrushCrawfish))]
    [InlineData(typeof(TunnelRhino))]
    [InlineData(typeof(NeonTiger))]
    public void X3BossScanUsesRecordOrderAndStopsAtFirstOverlap(Type type)
    {
        var scan = PrepareBossScan(type);
        var visits = new List<int>();
        ArmBossScan(visits, 8);
        var first = ArmBossScan(visits, 0);
        ArmBossScan(visits, 3);
        scan();
        Assert.Equal(new[] { 0 }, visits);
        visits.Clear();
        first.Overlap = false;
        scan();
        Assert.Equal(new[] { 0, 3 }, visits);
    }

    [Theory]
    [InlineData(typeof(BlastHornet), 0x0C)]
    [InlineData(typeof(GravityBeetle), 0x15)]
    [InlineData(typeof(TunnelRhino), 0x0C)]
    public void X3BossScanGravityWellEndsTheScanAtItsSlot(Type type, byte column)
    {
        var scan = PrepareBossScan(type);
        var visits = new List<int>();
        ArmBossScan(visits, 7);
        ArmBossScan(visits, 1, column);
        var early = ArmBossScan(visits, 0);
        early.Overlap = false;
        scan();
        Assert.Equal(new[] { 0 }, visits);
    }

    [Theory]
    [InlineData(typeof(BlastHornet), 4)]
    [InlineData(typeof(TunnelRhino), 1)]
    public void X3BossScanSkipsOnlyExcludedTriadField(Type type, int expected)
    {
        var scan = PrepareBossScan(type);
        var visits = new List<int>();
        ArmBossScan(visits, 4, 0x0F);
        ArmBossScan(visits, 1, 0x12);
        scan();
        Assert.Equal(new[] { expected }, visits);
    }

    [Fact]
    public void X3BossScanFieldOnlyBlocksLaterRecordsWhileActive()
    {
        var scan = PrepareBossScan(typeof(TunnelRhino));
        var visits = new List<int>();
        ArmBossScan(visits, 8);
        var type = typeof(DrillFieldProbe);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var field = engine.Entities.Create<DrillFieldProbe>().Target;
        field.Arm(engine.Player);
        Assert.True(engine.X3WeaponPool().Pool.TryAllocateAt(field.Index, 1, out _));
        field.FieldActive = true;
        scan();
        Assert.Empty(visits);
        field.FieldActive = false;
        scan();
        Assert.Equal(new[] { 8 }, visits);
        visits.Clear();
        ArmBossScan(visits, 0);
        field.FieldActive = true;
        scan();
        Assert.Equal(new[] { 0 }, visits);
    }

    [Fact]
    public void X3BossScanClawUsesPlayerRecordsAndRestoresResponse()
    {
        Floor();
        Target();
        EnableX3ProjectileSlots();
        var visits = new List<int>();
        ArmBossScan(visits, 5);
        ArmBossScan(visits, 2);
        var claw = new CrushCrawfishShot();
        typeof(CrushCrawfishShot).GetMethod("ScanWeapons", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(claw, [new CrushCrawfishProjectileControl(CrushCrawfishProjectile.Claw, (110, 160), true)]);
        Assert.Equal(new[] { 2 }, visits);
        Assert.Equal(HitResponse.IGNORE, claw.HitResponse);
    }

    [Fact]
    public void X3BossScanPreservesHostOrderWithoutRecords()
    {
        var scan = PrepareBossScan(typeof(TunnelRhino), false);
        var visits = new List<int>();
        ArmBossScan(visits, 8);
        ArmBossScan(visits, 0);
        scan();
        Assert.Equal(new[] { 8 }, visits);
    }
}

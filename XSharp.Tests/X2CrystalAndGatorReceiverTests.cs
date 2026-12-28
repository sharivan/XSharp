using XSharp.Enemies.X2;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private void PrepareReinforcedBlocks(byte id, bool packaged = false)
    {
        PrepareX2CameraPool(true);
        if (id == 0x40) PrepareFacingSprite<IceBlock>(IceBlock.SheetName, "Original", 5);
        else if (!packaged) PrepareFacingSprite<WheelGatorBarrier>(WheelGatorBarrier.SheetName, "Original", 1);
        else Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(Enemy).AssemblyQualifiedName!] =
            new PrecacheAction(typeof(Enemy)) { Called = true };
        foreach (var type in new[] { typeof(X2EnemyDebris), typeof(ReinforcedProbe) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
                new PrecacheAction(type) { Called = true };
        PrepareEnemyExplosion();
        PrepareFacingSprite<X2EnemyExplosion>("X2 Enemy Explosion", "Original", 9);
        Get<Dictionary<string, int>>("precachedSoundsByName")["Enemy Helmet Hit"] = 0;
        Get<Dictionary<string, int>>("precachedSoundsByName")["Small Hit"] = 0;
    }

    private sealed class ReinforcedProbe : Weapon, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => OriginalGame.X2;
        public byte NativeWeaponIndex { get; set; }
        public bool UsesOriginalWeaponDamage => true;
        internal int Reflections { get; private set; }
        internal void Bind(Player player) => Shooter = player;
        public override void Reflect() => Reflections++;
        protected override void OnHit(Enemy enemy, FixedSingle damage) { }
        protected override Box GetHitbox() => new(-1, -1, 2, 2);
    }

    private ReinforcedProbe TestReinforcedAttack(byte column)
    {
        var probe = engine.Entities.Create<ReinforcedProbe>().Target;
        probe.Alive = true;
        probe.Damage = 127;
        probe.NativeWeaponIndex = column;
        return probe;
    }

    [Theory]
    [InlineData("06", 0x40, 26)]
    [InlineData("08", 0x42, 1)]
    public void CrystalAndGatorReceiversUseAllInstalledEvents(string stage, byte id, int count)
    {
        PrepareReinforcedBlocks(id);
        var package = X2EncounterTerrain(stage, Box.EMPTY_BOX);
        var placements = package.Entries["events/native.json"].EnumerateArray().Where(e =>
            e.GetProperty("type").GetInt32() == 3 && e.GetProperty("id").GetInt32() == id).ToArray();
        Assert.Equal(count, placements.Length);
        foreach (var e in placements)
        {
            Vector point = (e.GetProperty("x").GetInt32(), e.GetProperty("y").GetInt32());
            Assert.True(engine.Content.TryCreate(OriginalGame.X2, id, engine,
                e.GetProperty("subtype").GetUInt16(), point, out var actor));
            Assert.Equal(point, actor.Origin);
            Assert.True(actor.SpawnOnNear);
        }
    }

    [Fact]
    public void CrystalAndGatorReceiversShareAllThirtyEightNativeColumns()
    {
        int[] row =
        [
            128, 128, 128, 128, 16, 128, 128, 128, 128, 128, 128, 128,
            128, 128, 128, 128, 128, 128, 128, 128, 128, 128, 128, 128,
            128, 1, 2, 128, 128, 128, 128, 128, 128, 128, 128, 1, 7, 127
        ];
        for (byte id = 0; id < row.Length; id++) Assert.Equal(row[id], X2ReinforcedBlock.WeaponResponse(id));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void CrystalAndGatorReceiversInspectTheFirstLiveOverlappingWeaponSlot(bool ice)
    {
        X2ReinforcedBlock target = ice ? EnterIce() : EnterGatorBarrier();
        var shots = SnesObjectPoolController.X2PlayerWeapons(engine).Pool;
        var later = TestReinforcedAttack(0x04);
        var first = TestReinforcedAttack(0x13);
        first.Bind(engine.Player);
        later.Bind(engine.Player);
        later.Origin = first.Origin = target.PixelOrigin;
        Assert.True(shots.TryAllocate(first.Index, out _));
        Assert.True(shots.TryAllocate(later.Index, out _));
        StepCrystalRoom(target);
        Assert.Equal(1, first.Reflections);
        Assert.Equal(ice ? 8 : 32, target.Health.Floor());
        first.Origin += (80, 0);
        StepCrystalRoom(target);
        Assert.Equal(1, first.Reflections);
        if (ice)
        {
            Assert.Equal(1, Assert.Single(engine.Entities.OfType<X2ActorDispatcher>()).Ice.Damage[10]);
            CrystalMap((2496, 928), 12);
        }
        else Assert.Equal(16, target.Health.Floor());
    }
}

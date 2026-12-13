using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    public sealed class ShieldProjectileProbe : Enemy, INativeProjectileContact
    {
        public OriginalGame ProjectileGame => OriginalGame.X3;
        public byte NativeProjectileId { get; set; }
        public int Slot { get; set; }
        public override int ControllerPriority => -100 + Slot;
        public Box Bounds { get; set; }
        public bool ExcludeFromShieldScan { get; set; }
        protected override Box GetHitbox() => Bounds;
    }

    private (X3FrostShieldWeapon shield, Action advance) FormShield(bool right)
    {
        var player = PrepareFrostShield();
        player.Direction = right ? Direction.RIGHT : Direction.LEFT;
        Assert.True(engine.TryFireSelectedWeapon(player, true));
        var shield = Assert.Single(FrostShots());
        shield.CreateResources();
        shield.NotifySpawn();
        shield.PostSpawn();
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        typeof(X3FrostShieldWeapon).GetField("initializedFrame", flags)!.SetValue(shield, -1L);
        var think = typeof(X3FrostShieldWeapon).GetMethod("OnThink", flags)!;
        void Advance() => think.Invoke(shield, null);
        for (int i = 0; i < 43; i++) Advance();
        Assert.True(shield.Damage > 0);
        return (shield, Advance);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ReflectedFrostShieldEmitsOneImpactAtSavedContact(bool charged)
    {
        var player = PrepareFrostShield();
        var sheet = new Sheet();
        sheet.AddFrameSquence("LemonShotExplode").AddFrame(new Box(0, 0, 12, 12), Box.EMPTY_BOX, 1, false);
        var sheets = (List<SpriteSheet>)typeof(BaseEngine).GetField("spriteSheets", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        var names = (Dictionary<string, int>)typeof(BaseEngine).GetField("spriteSheetsByName", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        names["X Weapons"] = sheets.Count;
        sheets.Add(sheet);
        Assert.True(engine.TryFireSelectedWeapon(player, charged));
        var shot = Assert.Single(FrostShots());
        Assert.Equal(charged, shot.DelaysWeaponPassUntilAfterItems);
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        typeof(X3FrostShieldWeapon).GetField("initializedFrame", flags)!.SetValue(shot, -1L);
        var think = typeof(X3FrostShieldWeapon).GetMethod("OnThink", flags)!;
        void Advance() => think.Invoke(shot, null);
        for (int i = 0; i < (charged ? 43 : 4); i++) Advance();
        Assert.True(shot.Damage > 0);
        shot.Origin = (115.75, 91.5);
        // Drive the receiver latch directly. This host has no audio output.
        var controller = typeof(X3FrostShieldWeapon).GetField(charged ? "charge" : "normal", flags)!.GetValue(shot);
        if (controller is X3ChargedFrostShieldControl held) held.Reflect(shot.Origin);
        else ((X3FrostShieldControl)controller!).Reflect(shot.Origin);
        shot.Origin = (140, 120);
        Assert.Empty(engine.Entities.OfType<SpriteEffect>());
        Advance();
        var impact = Assert.Single(engine.Entities.OfType<SpriteEffect>());
        Assert.Equal(new Vector(115, 91), impact.Origin);
        Assert.Equal(shot.Layer, impact.Layer);
        Advance();
        Assert.Same(impact, Assert.Single(engine.Entities.OfType<SpriteEffect>()));
    }

    private ShieldProjectileProbe Incoming(Vector origin, int slot, int damage, int w = 2, int h = 2)
    {
        var shot = engine.Entities.Create<ShieldProjectileProbe>().Target;
        shot.Slot = slot;
        shot.Alive = true;
        shot.Origin = origin;
        shot.Bounds = new(Vector.NULL_VECTOR, (-w, -h), (w, h));
        shot.ContactDamage = damage;
        shot.HitResponse = HitResponse.IGNORE;
        return shot;
    }

    [Theory]
    [InlineData(2969)]
    [InlineData(2970)]
    [InlineData(2971)]
    [InlineData(2972)]
    [InlineData(2973)]
    [InlineData(3134)]
    [InlineData(3135)]
    [InlineData(3136)]
    [InlineData(3137)]
    public void FrostShieldScansRecordedProjectileSlots(int frame)
    {
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X3", "shield-scan.csv"))
            .Skip(1).Select(line => line.Split(',').Select(int.Parse).ToArray()).Where(row => row[0] == frame).ToArray();
        Assert.NotEmpty(rows);
        var (shield, advance) = FormShield(rows[0][1] != 0);
        var shots = rows.Reverse().Select(row =>
        {
            var shot = Incoming(shield.Origin.RoundToFloor() + new Vector(row[6], row[7]), row[2], row[4], row[8], row[9]);
            shot.NativeProjectileId = (byte)row[3];
            shot.ExcludeFromShieldScan = row[5] != 0;
            return (shot, cleared: row[10] != 0);
        }).ToArray();
        advance();
        foreach (var (shot, cleared) in shots)
            Assert.Equal(cleared, shot.MarkedToRemove);
    }

    [Theory]
    [InlineData(0, false, -1)]
    [InlineData(13, false, 5)]
    [InlineData(3, true, 5)]
    [InlineData(3, false, 1)]
    public void FrostShieldUsesSlotOrderAndContactResponse(int damage, bool exclude, int removed)
    {
        var (shield, advance) = FormShield(true);
        var later = Incoming(shield.Origin, 5, 1);
        var earlier = Incoming(shield.Origin, 1, damage);
        earlier.ExcludeFromShieldScan = exclude;
        Assert.False(shield.CanHit(earlier));
        Assert.False(shield.CanHit(later));
        advance();
        Assert.Equal(removed == 1, earlier.MarkedToRemove);
        Assert.Equal(removed == 5, later.MarkedToRemove);
    }

    [Fact]
    public void FrostShieldChecksOnlyTheFirstEightSlotsEvenWhenCreatedOutOfOrder()
    {
        var (shield, advance) = FormShield(true);
        var ninth = Incoming(shield.Origin, 8, 1);
        for (int i = 7; i > 0; --i)
            Incoming(shield.Origin, i, 13);
        var first = Incoming(shield.Origin, 0, 1);
        advance();
        Assert.True(first.MarkedToRemove);
        Assert.False(ninth.MarkedToRemove);
        advance();
        Assert.True(ninth.MarkedToRemove);
    }

    [Fact]
    public void CommonShotsParticipateWithoutClaimingNativeProjectileIdentity()
    {
        var (shield, advance) = FormShield(true);
        var shot = engine.Entities.Create<XSharp.Enemies.Common.EnemyShot>().Target;
        shot.Origin = shield.Origin;
        shot.Alive = true;
        shot.ContactDamage = 1;
        shot.HitResponse = HitResponse.IGNORE;
        typeof(XSharp.Enemies.Common.EnemyShot).GetField("hitbox", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(shot, new Box(-2, -2, 4, 4));
        Assert.IsNotAssignableFrom<INativeProjectileContact>(shot);
        advance();
        Assert.True(shot.MarkedToRemove);
    }

    private Probe PrepareFrostShield()
    {
        var player=PrepareNativeChargeHost();player.Origin=(100,100);
        var flags=BindingFlags.Instance|BindingFlags.NonPublic;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine,
            new DemoGameManager("fang",new LevelDefinition("test",()=>new MemoryStream())));
        var sheets=(List<SpriteSheet>)typeof(BaseEngine).GetField("spriteSheets",flags)!.GetValue(engine)!;
        var names=(Dictionary<string,int>)typeof(BaseEngine).GetField("spriteSheetsByName",flags)!.GetValue(engine)!;
        foreach(var (name,count) in new[]{(BaseEngine.FrostShieldSheet,63)})
        {
            var sheet=new Sheet();var sequence=sheet.AddFrameSquence("Original");
            for(int i=0;i<count;i++)sequence.AddFrame(new Box(0,0,32,32),Box.EMPTY_BOX,1,i==0);
            names[name]=sheets.Count;sheets.Add(sheet);
        }
        var actions=(Dictionary<string,PrecacheAction>)typeof(BaseEngine).GetField("precacheActions",flags)!.GetValue(engine)!;
        actions[typeof(Enemy).AssemblyQualifiedName!] = new PrecacheAction(typeof(Enemy)) { Called = true };
        actions[typeof(XSharp.Enemies.Common.EnemyShot).AssemblyQualifiedName!] =
            new PrecacheAction(typeof(XSharp.Enemies.Common.EnemyShot)) { Called = true };
        actions[typeof(ShieldProjectileProbe).AssemblyQualifiedName!] = new PrecacheAction(typeof(ShieldProjectileProbe)) { Called = true };
        actions[typeof(X3FrostShieldWeapon).AssemblyQualifiedName!]=new PrecacheAction(typeof(X3FrostShieldWeapon)){Called=true};
        engine.RegisterSpecialWeapon(new("frost_shield","Frost Shield",7168,256)
        {SourceGame=OriginalGame.X3,ChargeGame=OriginalGame.X3,ChargedShotCost=768,MinimumShotEnergy=256,EnergyUnitsPerPoint=256,NativeEnergyCosts=true},
            new(p=>Fire(p,false)){ChargedFire=p=>Fire(p,true)});
        engine.TryUnlockWeapon("frost_shield");engine.TrySelectWeapon("frost_shield");
        return player;
        bool Fire(Player p,bool charged)=>(bool)typeof(BaseEngine).GetMethod("FireFrostShield",flags)!.Invoke(engine,[p,charged])!;
    }
    private X3FrostShieldWeapon[] FrostShots()=>engine.Entities.OfType<X3FrostShieldWeapon>().Where(w=>!w.MarkedToRemove&&(w.Alive||w.Spawning)).ToArray();
    [Fact]
    public void AttachedFrostShieldFollowsLatePlayerMotionExactlyOnce()
    {
        var player = PrepareFrostShield();
        player.Origin = (100.875, 100.75);
        player.Fall();
        Assert.True(engine.TryFireSelectedWeapon(player, true));
        var shot = Assert.Single(FrostShots());
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        var initial = shot.Origin;
        var initialImage = shot.CurrentAnimation.CurrentFrame;
        var before = player.Origin.RoundToFloor();
        player.Velocity = (0, 4);
        player.Tick(Keys.NONE);
        var delta = player.RequestedPhysicsOrigin.RoundToFloor() - before;
        Assert.True(delta.Y >= 4);
        var move = typeof(X3FrostShieldWeapon).GetMethod("DoPhysics",
            BindingFlags.NonPublic | BindingFlags.Instance, null, Type.EmptyTypes, null)!;
        move.Invoke(shot, null);
        Assert.Equal(initial + delta, shot.Origin);
        move.Invoke(shot, null);
        Assert.Equal(initial + delta, shot.Origin);
        Assert.Equal(initialImage, shot.CurrentAnimation.CurrentFrame);
    }

    [Theory]
    [InlineData(false, 8)]
    [InlineData(true, 1)]
    public void FrostShieldLosesItsGunOnFirstFallUpdateAfterAirDash(bool steering, int recovery)
    {
        var player = PrepareFrostShield();
        player.Origin = (100, 100);
        player.Fall();
        player.RestoreArmorAirDash(new(ArmorAirDashPhase.Dash, true, true, 16, 0,
            Vector.NULL_VECTOR, Vector.NULL_VECTOR, OriginalGame.X3));
        bool previous = false;
        // $54 counts through zero, then underflows into $56 on tick 17.
        for (int i = 0; i < 17; i++)
        {
            player.Tick(Keys.DASH);
            Assert.Equal(i == 0 ? 57 : i < 3 ? 58 : 59, player.FrostShieldGunPose(ref previous));
        }
        for (int i = 0; i < recovery; i++)
        {
            player.Tick(steering ? Keys.RIGHT : Keys.NONE);
            Assert.Equal(57, player.FrostShieldGunPose(ref previous));
        }
        Assert.False(player.RecoveringAirDash);
        player.Tick(Keys.NONE);
        var pose = player.FrostShieldGunPose(ref previous);
        Assert.Equal(27, pose);
        Assert.False(X3BusterControl.TryGunOrigin(player.Origin, pose, true, out _));
    }

    [Theory]
    [InlineData(false, 0x0D, 6912)]
    [InlineData(true, 0x16, 6400)]
    public void FrostShieldLimitsOrdinaryPairsAndExclusiveChargedShotsWithoutExtraDebit(bool charged, int actor, int remaining)
    {
        var player = PrepareFrostShield();
        Assert.True(engine.TryFireSelectedWeapon(player, charged));
        var shot = Assert.Single(FrostShots());
        Assert.Equal(remaining, engine.GetWeaponEnergy("frost_shield"));
        if (!charged)
        {
            Assert.True(engine.TryFireSelectedWeapon(player, false));
            Assert.Equal(2, FrostShots().Length);
            remaining -= 256;
        }
        Assert.False(engine.TryFireSelectedWeapon(player, false));
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        Assert.Equal(actor, shot.NativeWeaponIndex);
        Assert.Equal(5, shot.BaseDamage.Floor());
        Assert.Equal(OriginalGame.X3, shot.WeaponGame);
        Assert.Equal("frost_shield", shot.InventoryFamily);
        Assert.Equal(remaining, engine.GetWeaponEnergy("frost_shield"));
        Assert.Equal(charged, shot.HoldsFiringPose(player));
        Assert.False(engine.TryFireSelectedWeapon(player, true));
        Assert.Equal(remaining, engine.GetWeaponEnergy("frost_shield"));
    }
}

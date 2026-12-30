using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Weapons;

[NativeSoundGame(OriginalGame.X2)]
public sealed class X2SilkShotWeapon : X2ScriptedWeapon
{
    [Precache] internal new static void Precache() => Engine.PrecacheSilkShot();
    private X2SilkShotControl control;
    private Vector previousPlayer;
    private Vector? contactPoint;
    public byte InheritedMaterial { get; set; }
    public bool ImmediateRelease { get; set; }
    public override byte NativeWeaponIndex => control.Alive ? control.Weapon : Charged ? (byte)18 : (byte)9;
    protected override string Sheet => BaseEngine.SilkShotSheet;
    protected override string Family => BaseEngine.SilkShotWeaponId;
    protected override FixedSingle GetBaseDamage() => Charged || Member != 0 ? 1 : 2;
    protected override Box GetHitbox() => control.Hitbox;
    internal override void OnMineChain() => control.Contact(X2WeaponResponse.MineChain);

    private byte ReadMaterial()
    {
        foreach (var actor in Engine.Entities)
            if (actor is DebrisMaterial { Alive: true, Enabled: true, Material: >= 0 and <= 6 } selector &&
                ReferenceEquals(Engine.EntityLayout(selector), Engine.EntityLayout(this)))
                return (byte)selector.Material;
        return 0;
    }

    protected override void Begin()
    {
        contactPoint = null;
        if (Charged && Member == 0)
        {
            // $01:A135 restores the extra debit, then reserves the
            // descending group while the requesting slot is still busy.
            Engine.AdjustSilkShotEnergy(512);
            Engine.SpawnSilkGroup(PlayerOwner, release: true);
            Kill();
            return;
        }

        previousPlayer = PlayerOwner.Origin.RoundToFloor();
        byte material = ReadMaterial();
        var at = Member == 0 ? LaunchOrigin(Direction) : Origin;
        control.Begin(Engine.SilkShotArt, at, Direction == Direction.RIGHT, Charged, Member,
            ImmediateRelease, InheritedMaterial, material, Engine.CurrentStage == 0x0E,
            CameraX, CameraY, static () => (byte)Engine.RNG.NextValue());
        if (control.Cue != 0) Cue(control.Cue);
        if (control.Refund) Engine.AdjustSilkShotEnergy(256);
        if (!control.Alive) Kill();
    }

    protected override void Step()
    {
        var player = PlayerOwner;
        var at = player.Origin.RoundToFloor();
        var owner = new X2SilkOwner(player.SpecialWeaponGunOrigin, at - previousPlayer,
            player.X2ShotDirection == Direction.RIGHT,
            player.PressingShot && !player.TakingDamage && !player.CrossingBossDoor &&
            !player.TopLadderClimbing && !player.TopLadderDescending && !player.PreLadderClimbing);
        previousPlayer = at;
        control.Step(Engine.SilkShotArt, owner, unchecked((int)ILogicClockSource.GetTick(this)),
            CameraX, CameraY, Material, static () => (byte)Engine.RNG.NextValue());
        if (!control.Alive)
        {
            Kill();
            return;
        }
        if (control.Debit) Engine.AdjustSilkShotEnergy(-64);
        if (control.Impact) EmitImpact();
        if (control.Trail) X2SilkTrail.Emit(this, control.Origin);
        if (control.Split)
            for (byte i = 4; i > 0; i--)
                if (!Engine.SpawnSilkMember(player, control.Origin, Direction, i, false, false, control.Material))
                    break;
        if (control.Burst)
        {
            Cue(0x23);
            Engine.SpawnSilentX2Explosion(control.Origin.RoundToFloor());
        }
        if (control.Cue != 0) Cue(control.Cue);
        if (control.Item == 1) Item.DropX2Ammo(Engine, control.Origin, large: true);
        if (control.Item == 2) Item.DropX2Health(Engine, control.Origin, large: true);
    }

    private void EmitImpact()
    {
        foreach (var actor in Engine.Entities)
        {
            if (actor is not IX2WeaponImpactEmitter emitter || !actor.Alive || actor.MarkedToRemove ||
                !ReferenceEquals(Engine.EntityLayout(this), Engine.EntityLayout(actor))) continue;
            emitter.SpawnImpact(WeaponSlot.Address, contactPoint ?? Origin);
            break;
        }
        contactPoint = null;
    }

    protected override void Present()
    {
        Direction = control.Right ? Direction.RIGHT : Direction.LEFT;
        int image = control.Image;
        var origin = control.Origin;
        bool recovery = Charged && control.Material >= 5;
        if (recovery)
        {
            image = Engine.SilkShotArt.Poses.Frames.Length + (control.Material == 5 ? 0 : 1 + (control.ItemAge / 2 & 3));
            origin += new Vector(0, control.Material == 5 ? 6 : 7);
        }
        Present(origin, control.Velocity, control.Visible, control.CanDamage, image);
    }

    protected override void OnHit(Enemy enemy, FixedSingle damage)
    {
        base.OnHit(enemy, damage);
        if (control.CanDamage) contactPoint = Gameplay.X2.X2BusterControl.ContactPoint(enemy.Hitbox, Hitbox, Origin);
        control.Contact(RegisterHit(enemy, damage));
    }

    public override void Reflect()
    {
        control.Contact(X2WeaponResponse.Reflected);
        base.Reflect();
    }
}

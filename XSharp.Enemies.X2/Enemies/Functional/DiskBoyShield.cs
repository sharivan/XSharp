using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Enemies.X2;

/// <summary>Separate one-HP shield receiver and native recovery cycle.</summary>
internal sealed class DiskBoyShield : Enemy
{
    internal EntityReference<DiskBoyControl> Owner { get; private set; } = null!;
    internal DiskBoyShieldMotion Motion { get; private set; } = null!;
    private SnesObjectSlot slot;
    private long initializedFrame;
    [NotSerializable] private bool checkingWeapons;
    public override bool InitializeInCurrentUpdate => true;
    protected override byte? OriginalObjectQueue => slot.Address == 0 ? base.OriginalObjectQueue : (byte)0;
    protected override int? ObjectSubmissionIndex => slot.Address == 0 ? base.ObjectSubmissionIndex : slot.Address;
    public override int ControllerPriority => slot.Address == 0 ? 101 : 100 + (slot.Address - 0xD18) / 64;
    public override OriginalGame SoundGame => OriginalGame.X2;
    // $06:F5D1 + 07 is 01. The one-HP shield breaks without forming a crystal.
    public override bool TakesCrystalHunterDamageWithoutCapture => true;
    [Precache]
    internal static void Precache()
    {
    }
    internal void Initialize(DiskBoyControl owner, SnesObjectSlot allocated)
    {
        Owner = Engine.Entities.GetReferenceTo(owner);
        slot = allocated;
    }
    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = DiskBoy08.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        Health = 1;
        ContactDamage = 2;
        Motion = new(slot.ApplyFractions(Origin), Owner.Target.Motion.Facing);
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        KillOnOffscreen = false;
        initializedFrame = Engine.FrameCounter;
        Sync();
        Visible = false;
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Sync();
        Visible = false;
    }
    protected override void OnThink()
    {
        base.OnThink();
        // $05:8FD8 retires the returning shield when its owner enters state 06.
        if (Owner?.Target is not { } control || control.Body.Target is not { Alive: true, MarkedToRemove: false, IsCrystallized: false } body)
        {
            Kill();
            return;
        }
        if (control.Retiring)
        {
            Visible = false;
            return;
        }
        if (initializedFrame == Engine.FrameCounter)
            return;
        var m = control.Motion;
        if (m.ShieldVisible && Motion.State == 0)
        {
            Origin = m.Origin.RoundToFloor() + (Motion.Origin - Motion.Origin.RoundToFloor());
            Direction = m.Facing;
            checkingWeapons = true;
            try
            {
                foreach (var shot in Engine.Entities.OfType<Weapon>())
                    if (shot.Alive && !shot.MarkedToRemove && shot.Shooter == Engine.Player && shot.CanHit(this))
                    {
                        shot.Hit(this);
                        break;
                    }
            }
            finally { checkingWeapons = false; }
        }
        byte cue = Motion.Advance(new(m.Origin, m.Facing, m.Animation.Flags, m.ShieldCondition, m.ShieldVisible, true));
        if (Motion.OwnerConditionWrite is { } state)
            m.ShieldCondition = state;
        Sync();
        if (cue != 0)
            PlayNativeSound(cue, "Disk Boy shield break");
        if (Motion.State == 0 && Visible && Engine.Player is { Alive: true } player && Hitbox.IsOverlaping(player.Hitbox))
            Hurt(player, ContactDamage);
    }
    private void Sync()
    {
        Origin = Motion.Origin;
        Velocity = Motion.Velocity;
        Direction = Motion.Facing;
        Visible = Motion.Visible;
        ContactDamage = Motion.State == 0 ? 2 : 0;
        SetCurrentAnimationByName("Original", Motion.Animation.Frame);
        Animating = false;
    }
    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (Motion?.State != 0 || !Owner.Target.Motion.ShieldVisible ||
            attacker is Weapon w && Engine.Player != null && w.Shooter == Engine.Player && !checkingWeapons)
            return false;
        byte? response = DiskBoy08.NativeDamage(attacker, 0x06F5D1);
        if (response == 0x80 || response == null && attacker is BusterLemon { DashLemon: false })
        {
            if (attacker is Weapon weapon)
            {
                weapon.ReflectionSoundGame = SoundGame;
                weapon.Reflect();
            }
            damage = 0;
            return false;
        }
        if (response is byte value && value < 128)
            damage = value;
        return base.OnTakeDamage(attacker, ref damage);
    }
    protected override bool OnBreak()
    {
        Motion.QueueLethalHit();
        Health = 1;
        return false;
    }
    protected override Box GetHitbox()
    {
        return Motion?.State == 2 ? new(-9, -8, 14, 16) : new(-20, -12, 10, 26);
    }

    protected override void DoPhysics()
    {
    }
    protected override void OnDeath()
    {
        Engine.Entities.OfType<X2ActorDispatcher>().FirstOrDefault()?.ReleaseEnemySlot(this);
        base.OnDeath();
    }
}

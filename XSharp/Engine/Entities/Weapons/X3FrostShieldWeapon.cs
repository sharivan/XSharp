using System;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Weapons;

[NativeSoundGame(OriginalGame.X3)]
public sealed class X3FrostShieldWeapon : X3SpecialWeapon, INativeWeaponAttack, IPlayerFiringPoseSource
{
    [Precache] internal new static void Precache() => Engine.PrecacheFrostShieldArt();

    private X3FrostShieldControl normal = new();
    private bool previousAirDash;
    private X3ChargedFrostShieldControl charge = new();
    [XSharp.Serialization.NotSerializable]
    private Vector? sampledPlayerOrigin;
    private long initializedFrame;
    public Player PlayerOwner { get => (Player)Shooter; set => Shooter = value; }
    public bool Charged { get; set; }
    public bool Detached { get; set; }
    internal override bool DelaysWeaponPassUntilAfterItems => Charged && !Detached;
    public Direction InitialDirection { get; set; }
    public OriginalGame WeaponGame => OriginalGame.X3;
    public byte NativeWeaponIndex => Charged ? (byte)0x16 : (byte)0x0D;
    public override WeaponAttackIdentity AttackIdentity => new(BaseEngine.FrostShieldWeaponId, Charged ? "charged" : "normal");
    public override bool InitializeInCurrentUpdate => true;
    public bool HoldsFiringPose(Player player) => Charged && !Detached && charge.Alive && charge.Routine != 10 &&
        charge.Phase <= 6 && player == PlayerOwner && Engine.SelectedSpecialWeapon?.Id == BaseEngine.FrostShieldWeaponId &&
        !player.Dying && !player.TakingDamage && !player.Teleporting && !player.CrossingBossDoor && !player.NoClip && !player.IsCaptured;

    protected override FixedSingle GetBaseDamage() => X3BusterDamageData.Common(NativeWeaponIndex);

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = BaseEngine.FrostShieldSheet;
        SetAnimationNames("Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        initializedFrame = Engine.FrameCounter;
        DefaultDirection = Direction.LEFT;
        Direction = InitialDirection;
        Layer = PlayerOwner.Layer;
        KillOnOffscreen = false;
        CheckCollisionWithWorld = true;
        CheckCollisionWithSolidSprites = AutoAdjustOnTheFloor = false;
        ReflectionSoundGame = OriginalGame.X3;
        if (Charged)
        {
            previousAirDash = false;
            charge = new();
            charge.Begin(Origin, Direction == Direction.RIGHT, Detached);
            // $01:BB0F advances the held animation during allocation, unlike the child.
            if (!Detached)
                charge.Step(ShieldInput(PlayerOwner), Resolve);
        }
        else
        {
            (Origin, Direction) = PlayerOwner.X3WeaponLaunch(Origin, Direction);
            normal.Begin(Origin, Direction == Direction.RIGHT, Material(), PlayerOwner.FrostGraphicsResident);
        }
        PlayerOwner.FrostGraphicsResident = !Charged;
        Sync();
    }

    protected override void OnPostSpawn() { base.OnPostSpawn(); Sync(); }

    private byte Material()
    {
        var layout = Engine.World.ForegroundLayout;
        var p = Origin + Consts.WORLD_OFFSET;
        return p.X < 0 || p.Y < 0 || p.X >= layout.Width || p.Y >= layout.Height ? (byte)0 :
            (byte)((int)(layout.GetMapFrom(p)?.CollisionData ?? CollisionData.NONE) & 127);
    }

    private X3FrostShieldControl.Terrain Resolve(Vector requested, Box box)
    {
        if (Detached && TryResolveDetached(requested, box, out var result)) return result;
        var collider = WorldCollider;
        Velocity = Charged ? charge.Velocity : normal.Velocity;
        Origin += Move(collider, requested - Origin, true, false);
        return new(Origin, (byte)((collider.BlockedLeft ? 1 : 0) | (collider.BlockedRight ? 2 : 0) |
            (collider.Landed ? 4 : 0) | (collider.BlockedUp ? 8 : 0)));
    }

    // $01:BCB0 calls $04:C0F7 after moving. Probe the leading side first,
    // then the center and corners of the vertical edge at the new X.
    private bool TryResolveDetached(Vector requested, Box box, out X3FrostShieldControl.Terrain terrain)
    {
        var layout = Engine.World.ForegroundLayout;
        bool needsCollider = false;
        int floorHeight = 0;
        bool Solid(int x, int y, bool floor = false, bool center = false)
        {
            var point = new Vector(x, y) + Consts.WORLD_OFFSET;
            var material = layout.GetMapFrom(point)?.CollisionData ?? CollisionData.NONE;
            // $04:C1B0 clears bit 7 after the first floor sample. The
            // slope routines ($04:C627..C7B0) require it, and compare
            // the surface to a one-based Y. Sides and ceilings pass through.
            if (SnesSlopeSurface.TryGetHeight(material, x & 15, out int height))
            {
                if (!center || !floor || (y & 15) < height) return false;
                floorHeight = height;
                return true;
            }
            // Flat responses shared by $04:C296, C3E9 and C553.
            if ((int)material is >= 0x33 and <= 0x36 or >= 0x3B and <= 0x3D) return true;
            if (!floor && (int)material is >= 0x37 and <= 0x3A) return true;
            if (material == CollisionData.TOP_LADDER) return floor;
            if (material != CollisionData.NONE && !material.IsWater()) needsCollider = true;
            return false;
        }

        int x = requested.X.Floor(), y = requested.Y.Floor();
        int left = x + box.Left.Floor(), right = x + box.Right.Floor();
        int top = y + box.Top.Floor(), bottom = y + box.Bottom.Floor();
        bool west = x < Origin.X.Floor();
        int side = west ? left : right;
        int inset = X3FrostShieldData.Charged[23];
        terrain = new(requested, 0);
        if (x != Origin.X.Floor() && (Solid(side, y) || Solid(side, top + inset) || Solid(side, bottom - inset)))
        {
            int dx = west ? 16 - (side & 15) : -1 - (side & 15);
            terrain = new(requested + (dx, 0), (byte)(west ? 2 : 1));
            return !needsCollider;
        }

        // $04:C126 compares integer words. $04:C4F7 looks four pixels
        // below the bottom and snaps only the integer part of Y.
        bool rising = y < Origin.Y.Floor();
        int edge = rising ? top : bottom + 4;
        if (Solid(x, edge, !rising, center: true) || Solid(left, edge, !rising) || Solid(right, edge, !rising))
        {
            int dy = (rising ? 16 : 3 + floorHeight) - (edge & 15);
            terrain = new(requested + (0, dy), (byte)(rising ? 8 : 4));
        }
        return !needsCollider;
    }

    private X3ChargedFrostShieldControl.Input ShieldInput(Player player)
    {
        var camera = Engine.Camera;
        int x = camera.Left.Floor();
        int? water = X3ChargedFrostShieldControl.WaterSurface(Engine.CurrentStage, x, Engine.CurrentGame == OriginalGame.X3);
        // $01:BD2A waits on $0A82. Shared across the parent and detached ice.
        bool hold = charge.Routine == 10 && charge.Phase == 0 && HasIceFragments();
        sampledPlayerOrigin = player.ArmAttachmentOrigin;
        return new(sampledPlayerOrigin.Value, player.FrostShieldGunPose(ref previousAirDash), player.X3ArmFacing == Direction.RIGHT,
            unchecked((int)Engine.FrameCounter), x, camera.Top.Floor(), water, hold,
            camera.Width.Floor(), camera.Height.Floor());
    }

    private bool HasIceFragments()
    {
        foreach (var entity in Engine.Entities)
            if (entity is X3FrostFragment shard && !shard.MarkedToRemove && (shard.Alive || shard.Spawning))
                return true;
        return false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (PlayerOwner is not { Alive: true, Dying: false } player) { Kill(); return; }
        if (initializedFrame == Engine.FrameCounter) return;
        var camera = Engine.Camera;
        int x = camera.Left.Floor(), y = camera.Top.Floor();
        int w = camera.Width.Floor(), h = camera.Height.Floor();
        if (Charged)
        {
            var input = ShieldInput(player);
            if (charge.Phase == 4 && charge.Visible)
                Intercept(input);
            else charge.Step(input, Resolve);
            if (charge.ChildRequested)
                Engine.SpawnFrostShield(player, true, true, Direction, charge.Origin);
        }
        else
        {
            byte pad = (byte)((player.Keys.HasFlag(Keys.UP) ? 8 : 0) | (player.Keys.HasFlag(Keys.DOWN) ? 4 : 0));
            var emission = normal.Origin;
            normal.Step(new(x, y, Material(), pad, unchecked((int)Engine.FrameCounter), w, h), Resolve);
            if (normal.BubbleRequested) Engine.EmitFrostBubble(emission, Direction, Layer);
        }
        if (Charged ? charge.ReflectionRequested : normal.ReflectionRequested)
            Engine.EmitX3WeaponImpact(Charged ? charge.ReflectionOrigin : normal.ReflectionOrigin, Layer);
        if (Charged && charge.FragmentImage is byte selector)
            Engine.EmitFrostFragments(charge.Origin, Direction, Layer, selector);
        else if (!Charged && normal.DebrisRequested)
            Engine.EmitFrostFragments(normal.Origin, Direction, Layer, 4);
        if ((Charged ? charge.SoundRequested : normal.SoundRequested) is byte cue)
            Engine.PlayNativeSound(OriginalGame.X3, cue, "Frost Shield", GetType().FullName);
        Sync();
        if (Charged && charge.TrailRequested) Engine.EmitFrostTrail(this);
        if (!(Charged ? charge.Alive : normal.Alive)) Kill();
    }

    private void Intercept(X3ChargedFrostShieldControl.Input input)
    {
        // $04:CC0E walks $1318..$1517 in slot order. Native dispatchers
        // expose that order via ControllerPriority. Keep ties in creation order.
        Span<int> shots = stackalloc int[8];
        int count = 0;
        foreach (var entity in Engine.Entities)
        {
            if (entity is not Enemy { Alive: true, MarkedToRemove: false } shot || shot is not IEnemyProjectile)
                continue;
            int at = count;
            while (at > 0 && Engine.Entities[shots[at - 1]].ControllerPriority > shot.ControllerPriority)
            {
                if (at < shots.Length) shots[at] = shots[at - 1];
                at--;
            }
            if (at == shots.Length) continue;
            shots[at] = shot.Index;
            if (count < shots.Length) count++;
        }

        Span<X3ChargedFrostShieldControl.ProjectileSlot> slots = stackalloc X3ChargedFrostShieldControl.ProjectileSlot[count];
        for (int i = 0; i < count; i++)
        {
            var shot = (Enemy)Engine.Entities[shots[i]];
            var bounds = shot.Hitbox;
            // +28 is independent of HitResponse, which governs incoming weapon damage.
            var projectile = (IEnemyProjectile)shot;
            byte response = projectile.ShieldResponse ?? (byte)System.Math.Clamp(shot.ContactDamage.Floor(), 0, 255);
            slots[i] = new(bounds.Width > 0 && bounds.Height > 0 ? bounds : null, response,
                projectile.ExcludeFromShieldScan);
        }
        charge.Step(input, Resolve, slots);
        if (charge.InterceptedSlot >= 0)
        {
            var intercepted = Engine.Entities[shots[charge.InterceptedSlot]];
            ((IEnemyProjectile)intercepted).OnShieldIntercepted();
            intercepted.Kill();
        }
    }

    private void Sync()
    {
        if (Charged) PublishWeaponRecord(charge.SlotHitbox, unchecked((byte)charge.Timer));
        else PublishWeaponRecord(normal.HitboxAddress, normal.SlotCounter);
        Origin = Charged ? charge.Origin : normal.Origin;
        Velocity = Charged ? charge.Velocity : normal.Velocity;
        if (Charged) Direction = charge.Right ? Direction.RIGHT : Direction.LEFT;
        Visible = Charged ? charge.Visible : normal.Visible;
        Damage = (Charged ? charge.CanDamage : normal.CanDamage) ? BaseDamage : 0;
        SetCurrentAnimationByName("Original", Charged ? charge.Image : normal.Image);
        Animating = false;
    }

    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        base.RenderAnimation(target, animation);
        if (Charged || animation.SpriteSheet.GetFrameSequence("RocketIce") is not { } ice)
            return;
        int index = animation.CurrentFrame switch
        {
            13 => 0, 15 => 1, 11 or 16 => 2, 17 => 3, 18 => 4,
            20 or 21 or 22 => 5, _ => -1
        };
        if (index >= 0) animation.Render(target, ice[index]);
    }

    protected override Box GetHitbox()
    {
        // The controllers already mirror their offsets. Entity.Hitbox applies
        // facing once more, so return local geometry in the default direction.
        Box box = Charged ? charge.Hitbox : normal.Hitbox;
        return Direction == DefaultDirection ? box : box.Mirror(Vector.NULL_VECTOR);
    }
    protected override Box GetCollisionBox() => GetHitbox();
    public override bool CanHit(Enemy enemy) => Damage > 0 &&
        !(Charged && !Detached && charge.Phase == 4 && enemy is IEnemyProjectile) &&
        X2BusterControl.Intersects(Hitbox, enemy.Hitbox);
    protected override void OnStartTouch(Entity entity) { if (entity is Enemy enemy && CanHit(enemy)) Hit(enemy); }
    protected override void OnTouching(Entity entity) { if (entity is Enemy enemy && CanHit(enemy)) Hit(enemy); }
    protected override void OnHit(Enemy enemy, FixedSingle damage)
    {
        base.OnHit(enemy, damage);
        if (Charged) charge.Contact(); else normal.Contact();
        Damage = 0;
    }
    public override void Reflect()
    {
        if (Charged) charge.Reflect(Origin); else normal.Reflect(Origin);
        Damage = 0;
        PlayReflectionSound();
    }
    protected override void DoPhysics()
    {
        if (Charged && charge.HoldArmRequested && charge.Routine != 10 && PlayerOwner != null && sampledPlayerOrigin is Vector sampled)
        {
            var integrated = PlayerOwner.ArmAttachmentOrigin;
            charge.TranslateAttachment(integrated.RoundToFloor() - sampled.RoundToFloor());
            sampledPlayerOrigin = null;
            Origin = charge.Origin;
        }
    }
}

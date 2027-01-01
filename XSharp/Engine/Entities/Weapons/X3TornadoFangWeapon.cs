using System.Collections.Generic;
using XSharp.Engine.Content;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Parity;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Weapons;

/// <summary>A receiver which can leave the ordinary drill hold early.</summary>
public interface IX3DrillReceiver
{
    int DrillTicks { get; }
}

[NativeSoundGame(OriginalGame.X3)]
public sealed class X3TornadoFangWeapon : X3SpecialWeapon, INativeWeaponAttack, IPlayerFiringPoseSource
{
    [Precache] internal new static void Precache()=>Engine.PrecacheEntityAssets<X3DrillDebris>();
    private X3TornadoFangControl normal = new();
    private X3ChargedTornadoFangControl charge = new();
    [XSharp.Serialization.NotSerializable]
    private Vector? sampledPlayerOrigin;
    private long initializedFrame;
    private long reflectionDeadline; // legacy saves
    [XSharp.Serialization.NamedSnapshotOnly] private Vector? drillContact;
    [XSharp.Serialization.NamedSnapshotOnly] private bool chargedContact;
    [XSharp.Serialization.NamedSnapshotOnly] private bool chargedReflection;
    // Equivalent to the receiver's 16-update drilling cooldown without changing
    // unrelated enemies' damage/blink policies. Entity references survive states.
    private readonly List<EntityReference<Enemy>> victims = [];
    private readonly List<long> victimDeadlines = [];
    public Player PlayerOwner { get=>(Player)Shooter;set=>Shooter=value; }
    public bool Charged { get;set; }
    public bool SplitVolley { get;set; }
    public bool LowerDrill { get;set; }
    public Direction InitialDirection { get;set; }
    public bool AdmissionMarker=>!Charged && (normal.AdmissionMarker || Spawning && !SplitVolley);
    public OriginalGame WeaponGame=>OriginalGame.X3;
    public byte NativeWeaponIndex=>Charged?(byte)0x17:(byte)0x0E;
    public override WeaponAttackIdentity AttackIdentity=>new(BaseEngine.TornadoFangWeaponId,Charged?"charged":"normal");
    public X3TornadoFangControl.State OrdinaryState=>normal.Snapshot;
    public X3ChargedTornadoFangControl.State ChargedState=>charge.Snapshot;
    public override bool InitializeInCurrentUpdate=>true;
    // $01:BE99 increments $1F35. Receivers see the incoming attachment
    // before the late player-weapon pass moves it. The release request
    // keeps the latch until $01:BF5B frees the slot on the next visit.
    internal override bool DelaysWeaponPassUntilAfterItems => Charged;
    internal bool SustainingFiringPose => Charged && charge.Attached && initializedFrame != Engine.FrameCounter;
    protected override byte? OriginalObjectQueue => Engine?.CurrentGame == OriginalGame.X3
        ? (byte)(Charged ? 0 : 2) : base.OriginalObjectQueue;
    protected override int? ObjectSubmissionIndex => X3SubmissionOrder(NativeSlot.Address, Charged);
    public bool HoldsFiringPose(Player player)=>Charged && player==PlayerOwner && charge.Attached &&
        Engine.SelectedSpecialWeapon?.Id==BaseEngine.TornadoFangWeaponId && !player.Dying && !player.TakingDamage &&
        !player.Teleporting && !player.CrossingBossDoor && !player.NoClip && !player.IsCaptured &&
        !player.InputLocked && player.MountedVehicle == null &&
        player.ArmorAirDashState is not { Upward: true, Phase: ArmorAirDashPhase.Dash or ArmorAirDashPhase.Recovery };
    protected override FixedSingle GetBaseDamage()=>Charged?1:2;
    protected override void OnCreate() { base.OnCreate();SpriteSheetName=BaseEngine.TornadoFangSheet;SetAnimationNames("Original"); }
    protected override void OnSpawn()
    {
        base.OnSpawn();initializedFrame=Engine.FrameCounter;DefaultDirection=Direction.LEFT;Direction=InitialDirection;
        Layer=PlayerOwner.Layer;KillOnOffscreen=false;CheckCollisionWithWorld=false;CheckCollisionWithSolidSprites=false;
        ReflectionSoundGame=OriginalGame.X3;victims.Clear();victimDeadlines.Clear();reflectionDeadline=0;
        drillContact = null;
        chargedContact = chargedReflection = false;
        if(Charged)
        {
            if (!TryAttachment(out var gun, out byte image))
            {
                // The pose can change after the weapon slot is reserved.
                Visible = false;
                Damage = 0;
                return;
            }
            if (WeaponSlots is { } slots)
                charge.Begin(gun, Direction == Direction.RIGHT, image, slots.RetainedVelocity(this),
                    slots.Pool.ReadRetainedWord(Index, 0x14), slots.Pool.ReadRetainedByte(Index, 0x13));
            else
                charge.Begin(gun, Direction == Direction.RIGHT, image);
            // $01:BE69 reserves the slot before $01:AF78 samples Shot
            // on the late pass. An immediate release never reaches age one.
            bool right = Direction == Direction.RIGHT;
            bool held = Engine.PlayerProfile.SourceGame != OriginalGame.X3 || !PlayerOwner.Shooting || PlayerOwner.PressingShot;
            charge.Step(gun, right, image, held, held && ProbeDrillWall(gun, right, image));
            if (charge.Attached)
                PlayerOwner.RefreshX3DrillFiringTimer();
            else
            {
                Origin = gun;
                Visible = false;
                Damage = 0;
            }
            PlayCue(0x44);
        }
        else
        {
            (Origin, Direction) = PlayerOwner.X3WeaponLaunch(Origin, Direction);
            var layout=Engine.World.ForegroundLayout;var point=Origin+Consts.WORLD_OFFSET;
            var material=point.X<0 || point.Y<0 || point.X>=layout.Width || point.Y>=layout.Height ? CollisionData.NONE :
                layout.GetMapFrom(point)?.CollisionData??CollisionData.NONE;
            normal.Begin(Origin,Direction==Direction.RIGHT,SplitVolley,LowerDrill,((CollisionData)((int)material&127)).IsWater());
        }
        Sync();
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        if (!Charged || charge.Alive) Sync();
    }

    internal bool ProbeDrillWall(Vector gun, bool right, byte image)
    {
        if (image != 14) return false;
        if (Engine.PlayerProfile.SourceGame != OriginalGame.X3) return PlayerOwner.WallSliding;

        // $01:BFC4 samples a point above the socket. The outgoing wall
        // image can outlive the sliding state on a transition to fall.
        var point = gun.RoundToFloor() + new Vector(right ? -8 : 8, -16) + Consts.WORLD_OFFSET;
        var layout = Engine.World.ForegroundLayout;
        if (point.X < 0 || point.Y < 0 || point.X >= layout.Width || point.Y >= layout.Height) return false;
        int material = (int)(layout.GetMapFrom(point)?.CollisionData ?? CollisionData.NONE) & 255;
        // CMP #$33 followed by BPL tests bit 7 of the difference.
        return material is >= 0x33 and <= 0xB2;
    }

    private bool TryAttachment(out Vector gun, out byte image)
    {
        byte pose = PlayerOwner.X3DrillGunPose;
        Direction = PlayerOwner.X3ArmFacing;
        bool right=Direction==Direction.RIGHT;
        sampledPlayerOrigin = PlayerOwner.ArmAttachmentOrigin;
        if (!X3ChargedTornadoFangControl.TryAttachment(sampledPlayerOrigin.Value, pose, right, out gun, out image))
            return false;
        // $01:BF62 updates the two integer words, leaving +04 and +07 intact.
        if (HasWeaponSlot) gun += Origin - PixelOrigin;
        return true;
    }
    protected override void OnThink()
    {
        base.OnThink();
        // Both $01:AB43 and $01:BEEE request routine 0A. The actor owns
        // its slot until $01:AC79 or $01:BF52 on the next dispatch.
        if (PlayerOwner == null || !PlayerOwner.Alive || PlayerOwner.Dying ||
            (Charged ? !charge.Alive && initializedFrame != Engine.FrameCounter : !normal.Alive))
        {
            Kill();
            return;
        }
        if(initializedFrame!=Engine.FrameCounter)
        {
            if(Charged)
            {
                // $01:BEAE releases the slot only on this late weapon
                // pass. $01:BF1B instead frees the tip from the arm and
                // keeps the reflected projectile outside the contact scan.
                chargedContact = false;
                if (chargedReflection)
                {
                    chargedReflection = false;
                    charge.Detach();
                }
                // $01:AF4A runs before the sustain debit and gun lookup.
                bool held = PlayerOwner.PressingShot && HoldsFiringPose(PlayerOwner) &&
                    Engine.GetWeaponEnergy(BaseEngine.TornadoFangWeaponId) > 0;
                Vector gun = charge.Origin;
                byte image = charge.Image;
                if (held && !TryAttachment(out gun, out image))
                    image = 0;
                bool right = Direction == Direction.RIGHT;
                charge.Step(gun, right, image, held, held && charge.Attached && ProbeDrillWall(gun, right, image));
                if (charge.DebrisRequested)
                    EmitDebris(charge.Origin + (Direction == Direction.RIGHT ? -4 : 4, -4));
                if(charge.EnergyDebit!=0)Engine.DebitTornadoFang();
                bool drawn=charge.Origin.X>=Engine.Camera.Left-32 && charge.Origin.X<Engine.Camera.Right+32 &&
                    charge.Origin.Y>=Engine.Camera.Top-32 && charge.Origin.Y<Engine.Camera.Bottom+32;
                charge.SetVisible(charge.Alive && drawn);
            }
            else
            {
                // +33/+35 retain the receiver contact before drilling motion.
                Vector contact = drillContact ?? normal.Origin;
                drillContact = null;
                normal.Step(Engine.Camera.Left.Floor(),Engine.Camera.Top.Floor(),Engine.Camera.Width.Floor(),Engine.Camera.Height.Floor());
                if (normal.DebrisRequested) EmitDebris(contact);
                else if (normal.SoundRequested is {} sound) PlayCue(sound);
                if(normal.ExplosionRequested)Engine.CreateExplosionEffect(normal.Origin,nativeGame:OriginalGame.X3);
            }
        }
        Sync();
    }
    private void EmitDebris(Vector origin)
    {
        var pool = Engine.UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool : null;
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES || pool is { HasFree: false }) return;
        X3DrillDebris effect = Engine.Entities.Create<X3DrillDebris>();
        if (pool != null)
        {
            if (!pool.TryAllocate(effect.Index, out var slot))
                throw new System.InvalidOperationException("Drill debris allocation changed.");
            effect.NativeSlot = slot;
        }
        effect.Origin = origin.RoundToFloor();
        effect.InitialDirection = Direction.Oposite();
        // $01:C064 forces both priority bits. The ordinary path at
        // $01:ABF8 only flips facing and retains the drill's plane.
        effect.Layer = Charged && Engine.CurrentGame == OriginalGame.X3 ? 1 : Layer;
        effect.Spawn();
        PlayCue(0x45);
    }

    // $02:D933 frees the slot without clearing its motion or animation
    // registers. Publish even the invisible movement before routine 0A.
    private void PublishDrillRecord()
    {
        if (WeaponSlots is not { } slots) return;
        if (Charged)
        {
            PublishWeaponRecord(charge.HitboxAddress, charge.GraphicsClock);
            if (!charge.Alive || charge.Attached) return;
            var state = charge.Snapshot;
            WriteMotion(state.Vx, state.NativeVy, state.Animation, state.Remaining);
        }
        else
        {
            PublishWeaponRecord(X3TornadoFangControl.HitboxAddress, normal.Admission);
            var state = normal.Snapshot;
            WriteMotion(state.Vx, state.NativeVy, state.Animation, state.Remaining);
        }

        void WriteMotion(short vx, short vy, ushort cursor, byte remaining)
        {
            slots.Pool.WriteRetainedWord(Index, 0x1A, unchecked((ushort)vx));
            slots.Pool.WriteRetainedWord(Index, 0x1C, unchecked((ushort)vy));
            slots.Pool.WriteRetainedWord(Index, 0x14, cursor);
            slots.Pool.WriteRetainedByte(Index, 0x13, remaining);
        }
    }

    private void Sync()
    {
        PublishDrillRecord();
        Origin=Charged?charge.Origin:normal.Origin;Velocity=Charged?charge.Velocity:normal.Velocity;
        Damage=(Charged?charge.Alive:normal.CanDamage)?BaseDamage:0;Visible=Charged?charge.Visible:normal.Visible;
        PaletteName=BaseEngine.TornadoFangSheet;
        SetCurrentAnimationByName("Original",Charged?charge.Image:normal.Image);Animating=false;
    }
    protected override void RenderAnimation(IRenderTarget target,Animation animation)
    {
        if(Charged && charge.ChargedGraphicsReady)
        {
            int frame=X3ChargedTornadoFangControl.AtlasFrame(charge.Image,charge.GraphicsPhase);
            animation.Render(target,Engine.GetSpriteSheetByName(BaseEngine.TornadoFangChargeSheet).GetFrameSequence("Original")[frame]);
        }
        else base.RenderAnimation(target,animation);
    }
    protected override Box GetHitbox()
    {
        // Both native controllers already orient the contact offset.
        // Entity.Hitbox mirrors local geometry for the current facing.
        Box box = Charged ? charge.Hitbox : normal.Hitbox;
        return Direction == DefaultDirection ? box : box.Mirror(Vector.NULL_VECTOR);
    }
    protected override Box GetCollisionBox()=>GetHitbox();
    public override bool CanHit(Enemy enemy)
    {
        if (Charged && (chargedContact || chargedReflection || !charge.Attached)) return false;
        if(Damage<=0 || Engine.FrameCounter<reflectionDeadline || Hitbox.Width<=0 || Hitbox.Height<=0 ||
            !X2BusterControl.Intersects(Hitbox,enemy.Hitbox))return false;
        for(int i=victims.Count-1;i>=0;i--)
        {
            // $07:B709 clears +$30 early for an intact shell at 1..4 HP.
            // A host deadline must not outlive the actual receiver hold.
            if(victimDeadlines[i]<=Engine.FrameCounter || victims[i]?.Target is not {Alive:true}
                || victims[i].Target is IX3DrillReceiver { DrillTicks: 0 })
            {victims.RemoveAt(i);victimDeadlines.RemoveAt(i);}
            else if(victims[i].Target==enemy)return false;
        }
        return true;
    }
    protected override void OnStartTouch(Entity entity) { if(entity is Enemy enemy && CanHit(enemy))Hit(enemy); }
    protected override void OnTouching(Entity entity) { if(entity is Enemy enemy && CanHit(enemy))Hit(enemy); }
    protected override void OnHit(Enemy enemy,FixedSingle damage)
    {
        base.OnHit(enemy,damage);
        victims.Add(Engine.Entities.GetReferenceTo(enemy));victimDeadlines.Add(Engine.FrameCounter+16);
        // Enemy notifies the weapon before Sprite subtracts damage.
        bool destroyed = !enemy.Invincible && damage >= enemy.Health;
        if (!Charged)
        {
            // $04:CFD2/$CFD8 save the point while the matching
            // receiver box is still selected. $01:ABDC consumes the
            // integer words before the next drilling displacement.
            int? pivot = enemy.UpsideDown ? enemy.Origin.Y.Floor() : null;
            drillContact = X3BusterControl.ContactPoint(enemy.Hitbox, Hitbox, Origin, pivot);
            normal.DrillContact(destroyed);
        }
        else chargedContact = !destroyed;
        Sync();
    }
    public override void Reflect()
    {
        if(!Charged)normal.Reflect();
        else chargedReflection = true;
        PlayReflectionSound();Sync();
    }
    private void PlayCue(byte command)=>Engine.PlayNativeSound(OriginalGame.X3,command,"Tornado Fang",GetType().FullName);
    protected override void DoPhysics()
    {
        if (Charged && charge.Attached && PlayerOwner != null && sampledPlayerOrigin is Vector sampled)
        {
            var integrated = PlayerOwner.ArmAttachmentOrigin;
            charge.TranslateAttachment(integrated.RoundToFloor() - sampled.RoundToFloor());
            sampledPlayerOrigin = null;
            Origin = charge.Origin;
        }
    }
    protected override void OnDeath() { normal.Retire();charge.Retire();base.OnDeath(); }
}

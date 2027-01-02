using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Body = XSharp.Bosses.X2.WireSpongeControl;
using Phase = XSharp.Bosses.X2.WireSpongeControl.Phase;
using Timeline = XSharp.Bosses.X2.WireSpongeAnimation;
using Contact = XSharp.Bosses.X2.WireSpongeContact;

namespace XSharp.Bosses.X2;

public sealed class WireSponge : X2Maverick, XSharp.Serialization.ISerializableListener
{
    public override byte RematchCheckpoint => 3;
    private const string Overlay = "Overlay-58";
    private bool outside;
    private bool landingEnd, fullRed;
    private byte signal;
    internal WireSpongeSplit? Split { get; private set; }
    public int AnimationAge { get; private set; }
    private Body.Hit? pendingHit;

    protected override byte? OriginalObjectQueue => 4;
    public Body Control { get; private set; } = new();
    public override bool ControlsDoorIntroduction => !FortressRoom;
    public override bool OwnsWeaponCollisionPass => true;
    public override OriginalGame SoundGame => OriginalGame.X2;

    // Older named saves counted elapsed visits on this actor. Keep the
    // original field identity for those records, including the first visit.
    [XSharp.Serialization.NamedSnapshotOnly] private int defeatDelay = -1;

    void XSharp.Serialization.ISerializableListener.OnSerialized(XSharp.Serialization.Serializer serializer) { }

    void XSharp.Serialization.ISerializableListener.OnDeserialized(XSharp.Serialization.Serializer serializer)
    {
        if (defeatDelay >= 0 && Control?.State == Phase.Explosion)
            RestoreX2Opening(defeatDelay, motionFirst: false);
        defeatDelay = -1;
    }

    [Precache]
    internal static void Precache()
    {
        WireSpongeAtlas.Precache(Engine);
        Engine.PrecacheEntityAssets<WireSpongeShot>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X2);
        Engine.PrecacheNativeSoundContext(OriginalGame.X2, Overlay);
        Engine.PrecacheNativeMusic(OriginalGame.X2, 0x27, 0x1A);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SpriteSheetName = PaletteName = WireSpongeAtlas.Sheet;
        SetAnimationNames("Body", "Charge");
        InitialAnimationName = "Body";
    }

    protected override void OnSpawn()
    {
        PaletteName = WireSpongeAtlas.Sheet;
        base.OnSpawn();
        bool cleared = Engine.GameManager?.Context is CampaignContext campaign &&
            (campaign.DefeatedMavericks.TryGetValue(SoundGame, out var stages) && stages.Contains(2) ||
             Engine.HasNativeStageExitWeapon(SoundGame, 2));
        Control = new(rematch: FortressRoom, cleared: cleared);
        AnimationAge = signal = 0;
        landingEnd = fullRed = false;
        Split = null;
        pendingHit = null;
        outside = true;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Visible = Animating = HealthHUD.Visible = false;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
    }

    protected override void DoPhysics() { }
    protected override void OnPlayBossBattleOST() { }
    protected override Box GetHitbox() => Contact.Hitbox(Control.CurrentShape);
    protected override Box GetCollisionBox() => Contact.CollisionBox(Control.CurrentShape);

    internal static Vector FromQ8(int horizontal, int vertical) =>
        new(FixedSingle.FromRawValue(horizontal << 8), FixedSingle.FromRawValue(vertical << 8));

    internal static CollisionData MaterialAt(int x, int y) =>
        Engine.World.ForegroundLayout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET)
            ?.CollisionData ?? CollisionData.NONE;

    internal void Receive(WireSpongeHook hook)
    {
        if (hook.IsLink || hook.IsDebris || hook.IsSpark) return;
        if (hook.LinkSignal != 0) signal = hook.LinkSignal;
        landingEnd |= hook.LandingEnd;
    }

    protected override void OnThink()
    {
        if (AwaitFortressAdmission()) return;
        bool exploding = Exploding;
        base.OnThink();
        if (exploding && !Exploding)
        {
            Control.Advance(new(0, DefeatComplete: true));
            KillOnNextFrame();
            return;
        }

        var player = Engine.Player;
        if (player is not { Alive: true, Dying: false } || player.Health <= 0) return;
        var camera = Engine.Camera.LeftTop;
        var previous = Control.State;
        int scanTimer = previous == Phase.Charge ? 72 : Control.Timer;
        var effects = Control.Advance(new(
            (ushort)player.Origin.X.Floor(), (ushort)camera.X.Floor(), (ushort)camera.Y.Floor(),
            Loading: FortressRoom && Engine.X2ObjectGraphicsBusy,
            Marker: Timeline.Marker(Control.Animation, AnimationAge),
            End: previous == Phase.LandingEnd ? landingEnd : Timeline.Terminal(Control.Animation, AnimationAge),
            Clock: (byte)Engine.FrameCounter,
            Resolve: static body => WireSpongeTerrain.Resolve(body, MaterialAt),
            NextRandom: Draw, LinkSignal: signal, ActiveSeeds: WireSpongeShot.Seeds(this),
            MainSlot: WireSpongeShot.Main.Pool.HasFree,
            SmallSlots: (byte)System.Math.Min(11, WireSpongeShot.Small.Pool.FreeCount),
            ResolveHit: ResolveContacts));

        if (Control.State == Phase.Complete)
        {
            EndPlacedIntroduction();
            NotifyDefeated();
            KillOnNextFrame();
            return;
        }
        if (effects.RequestEntry)
        {
            player.InputLocked = player.Invincible = true;
            player.StopMoving();
            if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x27);
            return;
        }
        if (Control.State == Phase.Fill || previous == Phase.Fill)
        {
            InitializeHealth(Control.Health);
            HealthHUD.Visible = true;
            if (effects.FillPulse) PlayCue(0x15);
            if (effects.ReleasePlayer)
            {
                if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x1A);
                OnStartBattle();
            }
        }
        if (effects.RestartAnimation) AnimationAge = 0;
        if (effects.AdvanceAnimation) AnimationAge = Timeline.Advance(Control.Animation, AnimationAge);
        if (effects.Cue != 0) PlayCue(effects.Cue);
        if (previous == Phase.Charging && Control.State == Phase.Flash) fullRed = true;
        if (effects.CancelChildren) ClearChildren();
        else foreach (var request in effects.Children)
        {
            if (request.Role is Body.Child.EntryHook or Body.Child.PullHook or Body.Child.CeilingHook or Body.Child.GuardHook)
                signal = 0;
            if (request.Role == Body.Child.Flash) fullRed = false;
            WireSpongeShot.Launch(this, request);
        }

        if (Control.State == Phase.Defeat) Die();
        if (Control.State == Phase.Split && previous != Phase.Defeat)
        {
            // $04:A716 returns after selecting the route. $04:A76A
            // installs the split pose only on the next dispatch.
            Split ??= new(Control);
            if (Split.Opening) FreezeX2Defeat();
            if (Split.Advance(MaterialAt) && !Exploding) Explode();
            if (Split.SpawnDebris)
            {
                WireSpongeShot.SplitPart(this, 0);
                WireSpongeShot.SplitPart(this, 1);
            }
            if (Split.SpawnFragment) WireSpongeShot.SplitPart(this, 2);
            if (Split.Cue != 0) PlayCue(Split.Cue);
            PlaceWithoutCollision(FromQ8(Split.XRaw, Split.YRaw));
            Direction = Split.FacingRight ? Direction.RIGHT : Direction.LEFT;
            SetCurrentAnimationByName("Body", Split.Pose);
        }
        else
        {
            // $04:A6F3 chooses the branch and returns. Only the following
            // $04:A722 update reaches the shared opening at $2A:BFE7.
            if (previous == Phase.Defeat && Control.State == Phase.Explosion) BeginX2Opening();
            SyncPosition();
            int pose = Timeline.Pose(Control.Animation, AnimationAge);
            if (Control.State == Phase.Charging)
                SetCurrentAnimationByName("Charge", WireSpongeAtlas.ChargeFrame(pose, Control.Y - camera.Y.Floor(), scanTimer));
            else
                SetCurrentAnimationByName("Body", pose);
        }
        outside = OverdriveOstrich.IsOutside(Origin.X.Floor() - camera.X.Floor(), Origin.Y.Floor() - camera.Y.Floor());
        // $04:9D58 submits the hit pose. Neither route at $04:A6F3
        // submits until its first shared call on the following visit.
        Visible = !outside && previous != Phase.Defeat;
        Animating = false;
        HitResponse = !outside && Control.State is >= Phase.Choose and < Phase.Defeat ? HitResponse.ACCEPT : HitResponse.IGNORE;
        if (!Exploding)
            PaletteName = Control.State == Phase.Charging ? WireSpongeAtlas.ChargePalette :
                Control.State < Phase.Defeat && Control.HitTime > 0 && (Engine.FrameCounter & 2) != 0 ? "flashingPalette" :
                // Use the same boosted visit as the hook, including the last one
                // when BoostTime has just reached zero ($04:9C8C).
                WireSpongeAtlas.Palette(fullRed || Control.ContactDamage == 7);
    }

    internal static byte Draw() => (byte)Engine.RNG.NextValue();

    internal void PlayCue(byte command) => Engine.PlayNativeSound(SoundGame, command, "Wire Sponge",
        GetType().FullName, command >= 0x70 ? Overlay : "Common", channelIndex: command == 0x15 ? 0 : null);

    private void SyncPosition()
    {
        PlaceWithoutCollision(FromQ8(Control.XRaw, Control.YRaw));
        Direction = Control.FacingRight ? Direction.RIGHT : Direction.LEFT;
        Velocity = Control.State >= Phase.Defeat ? Vector.NULL_VECTOR : FromQ8(Control.VelocityX, -Control.VelocityY);
        ContactDamage = Control.State >= Phase.Defeat ? 0 : Control.ContactDamage;
    }

    private Body.Hit? ResolveContacts()
    {
        SyncPosition();
        var player = Engine.Player;
        var victim = player.MountedVehicle ?? player;
        if (!outside && Contact.Overlaps(Control.CurrentShape, Control.FacingRight, Origin, victim.Hitbox))
            Hurt(victim, ContactDamage);
        if (pendingHit == null && Contact.CanScanWeapons(!outside, player.Dying || player.Health <= 0, Control.Health))
        {
            HitResponse = HitResponse.ACCEPT;
            SnesObjectPoolController.FirstX2PlayerWeapon(this, includeOtherWeapons: true)?.Hit(this);
        }
        var hit = pendingHit;
        pendingHit = null;
        if (hit.HasValue) PlayCue(0x21);
        return hit;
    }

    internal static byte Column(Sprite attacker) =>
        attacker is INativeWeaponAttack { WeaponGame: OriginalGame.X2, UsesOriginalWeaponDamage: true,
            NativeWeaponIndex: < Contact.ColumnCount } native ? native.NativeWeaponIndex : byte.MaxValue;

    private byte? Response(Sprite attacker) => Contact.ResolveHit(Control.WeaponDamageRow, Column(attacker)) is { } hit
        ? hit.Reflected ? Contact.Reflect : hit.Damage : Control.WeaponDamageRow switch { 0 => Contact.Reflect, 5 => (byte)0, _ => null };

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (IgnoreShots || Exploding || pendingHit != null || Control.State is < Phase.Choose or >= Phase.Defeat)
            return false;
        byte? response = Response(attacker);
        if (response is not (0 or Contact.Reflect)) return base.OnTakeDamage(attacker, ref damage);
        if (attacker is Weapon weapon)
        {
            if (response == Contact.Reflect)
            {
                weapon.ReflectionSoundGame = SoundGame;
                weapon.Reflect();
            }
            else NotifyBlockedWeapon(weapon);
        }
        damage = 0;
        return false;
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        damage > 0 && Response(attacker) is byte code ? code == Contact.Reflect ? 0 : code :
            base.GetWeaponDamage(attacker, damage);

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        if (damage > 0)
            pendingHit = new((byte)Health.Floor(), Column(attacker),
                Contact.HitFacesRight(attacker.Velocity.X.RawValue >> 8, attacker.Origin.X.Floor(), Control.X));
    }

    // Finish the current contact pass before starting the shared victory sequence.
    protected override bool OnBreak() => false;
    // Wait for $04:A6F3 to distinguish the split route from normal defeat.
    protected override void OnDying() { }

    private void ClearChildren()
    {
        foreach (var shot in Engine.Entities.OfType<WireSpongeShot>().ToArray())
            if (shot.Owner == this && !shot.MarkedToRemove) shot.Kill();
    }

    protected override void OnDeath()
    {
        ClearChildren();
        base.OnDeath();
    }
}

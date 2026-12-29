using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>Doppler II $5B. The event directory already selected the
/// room variant. Only the defeat routine reads the active pilot.</summary>
public sealed class Mosquitus : ProjectionActor, IX3WeaponTarget, IX3ZeroPresenter,
    IStageMusicEffect, IX3RoomDefeatSource
{
    internal const string Sheet = "X3.Mosquitus";
    private const int RescueScripts = 0x3FD248 - MosquitusRescueControl.Scripts;
    private static byte[] motion, rescue, hazards;
    private EntityReference<MosquitusRescue> partner;
    private X3RoomDefeat defeat = new();
    private int nextBurst, defeatTick, departure;
    private long initialized;
    private bool received;
    private Keys previous;
    private MosquitusPalette palette;
    public MosquitusControl Control { get; private set; } = new();
    public bool Terminal => departure > 0;
    internal bool Hidden => Terminal || defeatTick > X3RoomDefeat.Schedule.HideVisit;
    public override OriginalGame SoundGame => OriginalGame.X3;
    public override byte? OriginalObjectPriority => 2;
    public override byte? OriginalObjectPalette => (Control.Flash & 1) != 0 || received ? (byte)0 : (byte)4;
    protected override byte? OriginalObjectQueue => 6;
    protected override bool UsesSingleHitFlash => false;
    bool IX3WeaponTarget.ActiveForTargeting => CheckTouchingEntities;
    bool IX3WeaponTarget.Submitted => Visible;
    bool IX3ZeroPresenter.CanPresentZero => X3ZeroPresentation.Ready;
    void IX3ZeroPresenter.PresentZero(Player player) =>
        Engine.Entities.Create<X3ZeroPresentation>().Target.Start(player);
    int? IX3RoomDefeatSource.DefeatPaletteTick => X3RoomDefeat.PaletteTick(defeatTick);
    float IStageMusicEffect.StageMusicGain => defeat.MusicGain;
    void IStageMusicEffect.AdvanceAudioFrame() => defeat.AdvanceAudioFrame();

    [Precache(PerLevel = true)]
    internal static void Precache()
    {
        var assembly = typeof(Mosquitus).Assembly;
        motion = Engine.PrecacheObjectBank("Objects/X3/Mosquitus.bin", [Sheet],
            109, 22, 182 + 24 + 38, 0, 128, 1, 128, assembly);
        rescue = Engine.PrecacheObjectBank("Objects/X3/MosquitusRescue.bin", [MosquitusRescue.Sheet],
            0, 13, RescueScripts + 389, 64, 128, 1, 128, assembly);
        hazards = Engine.PrecacheObjectBank("Objects/X3/MosquitusHazard.bin", [MosquitusShot.Sheet],
            77, 22, 135, 0, 128, 1, 128, assembly);
        Engine.PrecacheEntityAssets<MosquitusWings>();
        Engine.PrecacheEntityAssets<MosquitusShot>();
        Engine.PrecacheEntityAssets<MosquitusRescue>();
        Engine.CallPrecacheAction<X3ZeroPresentation>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X3);
    }

    internal static int Read(int address, bool single)
    {
        (byte[] bytes, int start) = address switch
        {
            >= MosquitusRescueControl.Scripts => (rescue, MosquitusRescueControl.Scripts),
            >= MosquitusShotControl.Scripts => (hazards, MosquitusShotControl.Scripts),
            _ => (motion, MosquitusControl.Scripts)
        };
        int index = address - start;
        return single ? bytes[index] : bytes[index] | bytes[index + 1] << 8;
    }

    internal static ReadOnlySpan<byte> Message => rescue.AsSpan(RescueScripts, 389);

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override Box GetHitbox() => new((0, 0), (-28, -18), (28, 18));

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Control = new();
        defeat = new();
        nextBurst = 1;
        defeatTick = departure = 0;
        partner = null;
        received = false;
        initialized = Engine.FrameCounter;
        CanGoOutOfMapBounds = true;
        if (motion is not { Length: 244 } || hazards is not { Length: 135 } ||
            rescue is not { Length: RescueScripts + 389 })
        {
            Kill();
            return;
        }
        palette = new();
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        // A scene owner can only take the player's input once live.
        if (Engine.Player is { } player)
        {
            previous = player.PhysicalKeys;
            Enter(player);
        }
    }

    private static byte RandomByte() => (byte)Engine.RNG.NextValue();

    private void Enter(Player player)
    {
        bool submit = Control.AdvanceEntry(Engine.Camera.LeftTop, player.PixelOrigin,
            player.CrossingBossDoor, RandomByte, Read);
        if (Control.Lock) BeginProjection();
        if (Control.Release) ReleasePlayer();
        if (!submit) return;
        if (Control.SpawnHelper)
        {
            Health = 32;
            ContactDamage = 8;
            PlaceWithoutCollision(Control.Origin);
            MosquitusWings.Allocate(this);
        }
        Show();
    }

    private void Show()
    {
        Direction = Control.FacingRight ? Direction.RIGHT : Direction.LEFT;
        PlaceWithoutCollision(Control.Origin);
        Velocity = Control.Velocity;
        Visible = Control.Submit && X3ProjectileSlots.InDrawWindow(Origin);
        if (Visible) SetCurrentAnimationByName("Original", Control.Image);
        Animating = false;
    }

    private (Vector Position, int Contact) Resolve(Vector position, Vector delta)
    {
        var hit = X3ProjectileTerrain.ProbeBothAxes(Engine.World.ForegroundLayout,
            position - delta, delta, GetHitbox(), 4);
        return (hit.Position, hit.Flags);
    }

    private bool Capture(Vector at)
    {
        var player = Engine.Player;
        return player.CanBeCapturedBy(this) &&
            X3BusterControl.Intersects(new Box(at.RoundToFloor(), (-28, -18), (28, 18)), player.Hitbox) &&
            player.TryCapture(this);
    }

    private void ApplyCapture(Player player, bool held)
    {
        if (player.CaptureOwner != this) return;
        // $08:987F latches the integer Y on contact. The first X write
        // belongs to the next update. Both coordinates retain their fractions.
        if (held)
        {
            var next = new Vector(PixelOrigin.X, Control.CapturedY) + (player.Origin - player.PixelOrigin);
            player.SetCapturedPose(this, next, false, false);
            player.ShowCapturedHurtPose(this);
        }
        ContactDamage = 4;
        if (Control.Drain > 0 && player.DamageCapturedWithEnergy(this, Control.Drain, out var cue))
            PlayNativeSound(cue ?? 0x0D, "Mosquitus drain");
        if (!Control.Captured || player.NoClip || player.GodMode) player.ReleaseCaptureIntoFall(this);
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FrameCounter == initialized || Engine.Player is not { } player) return;
        bool pressed = (player.PhysicalKeys & ~previous) != 0;
        previous = player.PhysicalKeys;
        received = false;
        switch (Control.Phase)
        {
            case MosquitusPhase.Entry: Enter(player); return;
            case MosquitusPhase.Defeat: AdvanceDefeat(player); return;
        }
        bool held = Control.Captured;
        var row = Engine.GetPaletteByName(Sheet);
        bool equal = palette.Advance(Control, row);
        Control.BeginCombat(player.PixelOrigin, player.Health.Floor(), pressed, equal,
            Capture, Resolve, RandomByte, Read);
        palette.Select(Control, row, motion.AsSpan(182, 24));
        PlaceWithoutCollision(Control.Origin);
        Direction = Control.FacingRight ? Direction.RIGHT : Direction.LEFT;
        ApplyCapture(player, held);
        if (Control.Attack != MosquitusAttack.None) MosquitusShot.Allocate(this, Control.Attack);
        HitResponse = HitResponse.ACCEPT;
        CheckTouchingEntities = true;
        CheckFirstX3Weapon();
        Control.FinishCombat(received, Health <= 0, Read);
        if (Control.Lock)
        {
            player.ReleaseCaptureIntoFall(this);
            BeginProjection();
            CheckTouchingEntities = false;
            HitResponse = HitResponse.IGNORE;
        }
        else if (!received && !Control.Captured) X3EnemyContact.CheckPlayer(this, Hitbox);
        Show();
    }

    private void AdvanceDefeat(Player player)
    {
        if (departure != 0)
        {
            if (--departure > 0) return;
            defeat.Release(this, partner is null ? (byte)0x17 : null);
            ReleaseRoom();
            partner?.Target?.ContinueAfterBody();
            Unplace();
            Kill();
            return;
        }
        if (defeatTick == 0)
        {
            bool common = Control.AdvancePursuit(player.PlayingX3Zero, player.PixelOrigin,
                Resolve, RandomByte, Read);
            if (Control.Spark) Engine.EmitX3SmallExplosion(PixelOrigin + Control.SparkOffset, nameof(Mosquitus));
            Show();
            if (!common) return;
            if (Control.ReturningZero)
            {
                partner = MosquitusRescue.Allocate(this);
                if (partner is not null) player.Health = 1;
            }
            defeatTick = 1;
        }

        defeat.Update(this, defeatTick, partner?.Target);
        EmitX3RoomDefeatSmoke(X3RoomDefeat.Schedule, defeatTick, driftRight: true);
        var step = X3RoomDefeat.Advance(ref defeatTick, ref nextBurst, out int radius);
        if (radius > 0) EmitX3RoomDestructionBurst(1 - radius, 2 * radius - 1);
        if (step == X3RoomDefeat.Step.Hide)
        {
            Visible = false;
            PlayNativeSound(0x29, "Room defeat");
        }
        if (step == X3RoomDefeat.Step.Done) departure = 60;
    }

    protected override void OnDeath()
    {
        Engine.Player?.ReleaseCaptureIntoFall(this);
        palette?.Restore(Engine.GetPaletteByName(Sheet));
        defeat.Release(this);
        base.OnDeath();
    }

    protected override bool OnBreak() => false;

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (!CheckTouchingEntities) return false;
        var row = Control.Flash == 0 ? motion.AsSpan(206, 38) : X3EnemyDamageData.Receiver01;
        if (attacker is INativeWeaponAttack { UsesOriginalWeaponDamage: true,
            WeaponGame: OriginalGame.X3, NativeWeaponIndex: var column } && column < row.Length)
        {
            if (row[column] == 0x80 && attacker is Weapon reflected)
            {
                reflected.ReflectionSoundGame = OriginalGame.X3;
                reflected.Reflect();
                return false;
            }
            if (row[column] == 0)
            {
                if (attacker is Weapon blocked) NotifyBlockedWeapon(blocked);
                return false;
            }
        }
        return Control.Flash == 0 && base.OnTakeDamage(attacker, ref damage);
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        damage > 0 && attacker is INativeWeaponAttack { UsesOriginalWeaponDamage: true,
            WeaponGame: OriginalGame.X3, NativeWeaponIndex: < 38 and var index }
            ? motion[206 + index] : base.GetWeaponDamage(attacker, damage);

    protected override void OnTakeDamagePost(Sprite attacker, FixedSingle damage)
    {
        base.OnTakeDamagePost(attacker, damage);
        received = damage > 0;
        if (received && Health > 0) PlayNativeSound(0x21, "Mosquitus hit");
    }
}

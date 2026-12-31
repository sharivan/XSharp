using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.Entities.Enemies;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using static XSharp.Bosses.X3.DopplerCorridorControl;

namespace XSharp.Bosses.X3;

internal sealed class DopplerCorridorArt
{
    internal const string Sigma = "X3.DopplerCorridor", Doctor = "X3.DopplerRescue";
    private const int Orbit = 69, Messages = Orbit + 128, Rescue = 79;
    private static readonly ConditionalWeakTable<BaseEngine, DopplerCorridorArt> prepared = new();
    private readonly byte[] sigma, doctor, zero;

    internal static DopplerCorridorArt Get(BaseEngine engine) =>
        prepared.TryGetValue(engine, out var current) ? current : null;

    internal static void Prepare(BaseEngine engine)
    {
        prepared.Remove(engine);
        if (!engine.AssetExistsForPrecache("Objects/X3/DopplerCorridor.bin") ||
            !engine.AssetExistsForPrecache("Objects/X3/DopplerRescue.bin") ||
            !engine.AssetExistsForPrecache("Objects/X3/ZeroBody.bin") ||
            !engine.AssetExistsForPrecache("Objects/X3/ZeroBlade.bin")) return;
        prepared.Add(engine, new(engine));
    }

    private DopplerCorridorArt(BaseEngine engine)
    {
        sigma = engine.PrecacheObjectBank("Objects/X3/DopplerCorridor.bin", [Sigma], 41, 9,
            Messages + 54 + 105 + 449 + 516, 0, 128, 1, 128);
        doctor = engine.PrecacheObjectBank("Objects/X3/DopplerRescue.bin", [Doctor], 76, 9,
            Rescue + 143, 0, 128, 1, 128);
        zero = engine.PrecacheObjectBank("Objects/X3/ZeroBody.bin", [Player.X3ZeroBodySheet], 0, 112 + 14,
            SlashProgram - ZeroProgram, 64, 96, 1, 128, null, mirrorHorizontally: true);
        engine.PrecacheObjectBank("Objects/X3/ZeroBlade.bin", [Player.X3ZeroBladeSheet], 0, 14,
            0, 96, 96, 1, 128, null, mirrorHorizontally: true);
    }

    internal int Read(int address, bool single)
    {
        ReadOnlySpan<byte> bytes = address switch
        {
            >= DopplerProgram => doctor.AsSpan(address - DopplerProgram, Rescue - (address - DopplerProgram)),
            >= SigmaProgram => sigma.AsSpan(address - SigmaProgram, Orbit - (address - SigmaProgram)),
            >= SlashProgram => doctor.AsSpan(Rescue + address - SlashProgram),
            >= ZeroProgram => zero.AsSpan(address - ZeroProgram),
            _ => sigma.AsSpan(Orbit + address - Offsets)
        };
        return single ? bytes[0] : BinaryPrimitives.ReadUInt16LittleEndian(bytes);
    }

    internal ReadOnlySpan<byte> Message(byte id) => id switch
    {
        0x50 => sigma.AsSpan(Messages, 54),
        0x18 => sigma.AsSpan(Messages + 54, 105),
        0 => sigma.AsSpan(Messages + 54 + 105, 449),
        1 => sigma.AsSpan(Messages + 54 + 105 + 449, 516),
        _ => throw new ArgumentOutOfRangeException(nameof(id))
    };
}

/// <summary>Type three $64. Its contact rectangle is for the fixed record only.</summary>
public sealed class DopplerCorridorSigma : Enemy, IMovieActorState
{
    public override OriginalGame SoundGame => OriginalGame.X3;
    public override bool OwnsWeaponCollisionPass => true;
    public override bool OwnsPlayerCollisionPass => true;
    protected override bool AutomaticallyRetireOffscreen => false;
    public override byte? OriginalObjectPriority => 2;
    public override byte? OriginalObjectPalette => 4;
    protected override byte? OriginalObjectQueue => 2;
    internal EntityReference<DopplerCorridor> Scene;
    private DopplerCorridorControl Control => Scene?.Target?.Control;
    internal int Address => CameraEventSlotAddress;
    object IMovieActorState.DescribeMovieActor() => new
    {
        pool = "enemy", dispatch = 0x64, subtype = 0, action = Control?.Action, image = Control?.Image,
        ownedSlots = Address == 0 ? null : new[] { Address }
    };

    [Precache]
    internal static void Precache() { }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = DopplerCorridorArt.Sigma;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Direction = Direction.RIGHT;
        CheckCollisionWithSolidSprites = CheckCollisionWithWorld = CheckTouchingEntities = false;
        Visible = Animating = KillOnOffscreen = false;
        CanGoOutOfMapBounds = true;
        Invincible = true;
        HitResponse = HitResponse.IGNORE;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Scene?.Target is not { Alive: true, MarkedToRemove: false }) Kill();
    }

    internal void Present()
    {
        if (!Alive || Control == null) return;
        PlaceWithoutCollision(Control.Origin);
        Visible = Control.BodyVisible;
        if (Visible) SetCurrentAnimationByName("Original", Control.Image);
    }

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DropItems() { }
}

/// <summary>Presentation for the alternating small effect, the dedicated
/// $0CC8 record and its blade. Their three queues remain independent.</summary>
public sealed class DopplerCorridorPart : Sprite
{
    internal enum Role { Reflection, Zero, Doppler, Blade }
    private Role role;
    private X3SaberAnimation saber;
    private int firstImage = -1;
    public override byte? OriginalObjectPriority => 2;
    public override byte? OriginalObjectPalette => role switch
    {
        Role.Reflection => 4, Role.Blade => 7, _ => 6
    };
    protected override byte? OriginalObjectQueue => role switch
    {
        Role.Reflection => 2, Role.Doppler => 4, _ => 0
    };
    public override bool InitializeInCurrentUpdate => true;
    protected override bool AutomaticallyRetireOffscreen => false;

    [Precache]
    internal static void Precache() { }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = DopplerCorridorArt.Sigma;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    internal static EntityReference<DopplerCorridorPart> Create(Role role)
    {
        var slots = !Engine.UseOriginalObjectSlots ? null : role switch
        {
            Role.Reflection => SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40),
            Role.Blade => Engine.X3WeaponPool(),
            _ => null
        };
        if (slots is { Pool.HasFree: false } || !Engine.Entities.TryCreate<DopplerCorridorPart>(out var reference))
            return null;
        var part = reference.Target;
        if (slots != null && !slots.TryReserveUntilDeath(part, out _))
            throw new InvalidOperationException("The final orbit slot changed during allocation.");
        part.role = role;
        // The body and blade share the playable pilot's right-facing banks.
        part.DefaultDirection = role is Role.Zero or Role.Blade ? Direction.RIGHT : Direction.LEFT;
        if (role == Role.Blade)
        {
            part.saber = new();
            part.saber.Restore(new(true, true, 0, 0, 3) { Zero = true });
        }
        part.SpriteSheetName = part.PaletteName = role switch
        {
            Role.Doppler => DopplerCorridorArt.Doctor,
            Role.Zero => Player.X3ZeroBodySheet,
            Role.Blade => Player.X3ZeroBladeSheet,
            _ => DopplerCorridorArt.Sigma
        };
        part.Spawn();
        return reference;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Direction = Direction.RIGHT;
        CheckCollisionWithSolidSprites = CheckCollisionWithWorld = CheckTouchingEntities = false;
        KillOnOffscreen = Animating = false;
        CanGoOutOfMapBounds = true;
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        // The owner has already visited the slot. Sprite.OnSpawn resets
        // visibility and the pose, including the hidden half of an orbit.
        Visible = firstImage >= 0;
        if (Visible) SetCurrentAnimationByName("Original", firstImage);
    }

    internal void AdvanceBlade(Vector point)
    {
        if (MarkedToRemove) return;
        if (saber is null)
        {
            Kill();
            return;
        }
        // $02:D8C4 runs in the same visit as the $4B event. The final
        // visible cell is followed by one hidden visit before freeing the slot.
        if (saber.Flags >= 128 && saber.Snapshot.Remaining == 1)
        {
            Visible = false;
            saber = null;
            return;
        }
        saber.Advance();
        Present(point, saber.Image, true);
    }

    internal void Present(Vector point, int frame, bool show)
    {
        Origin = point;
        if (Spawning)
        {
            firstImage = show ? frame : -1;
            return;
        }
        Visible = show;
        if (show) SetCurrentAnimationByName("Original", frame);
    }

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
}

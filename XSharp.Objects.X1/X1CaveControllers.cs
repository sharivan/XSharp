using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Objects.X1;

public sealed partial class X1ObjectsModule
{
    static partial void RegisterCaveControllers(EnemyContentRegistry registry)
    {
        registry.RegisterSubtype(OriginalGame.X1, 0x18, 1, (engine, _, origin) =>
        {
            var actor = engine.Entities.Create<X1CaveScanner>(new { Origin = origin, SpawnOnCameraColumn = true }).Target;
            actor.Place();
            return actor;
        });
        registry.RegisterEntityFactory("logic_cave_generator", (engine, origin) =>
        {
            var generator = engine.Entities.Create<X1CaveGenerator>(new { Origin = origin, SpawnOnCameraColumn = true }).Target;
            generator.Place();
            return generator;
        });
        registry.RegisterEntityFactory("logic_cave_room", (engine, origin) =>
        {
            var room = engine.Entities.Create<X1CaveRoom>(new { Origin = origin, SpawnOnCameraColumn = true }).Target;
            room.Place();
            return room;
        });
    }
}

/// <summary>Family zero $0D. Admission, uniqueness and the first decrement
/// all precede the ordinary $18 scan. X is re-aligned on each visit.</summary>
public sealed class X1CaveGenerator : Entity, IX1StageObject, IMovieActorState
{
    private EntityReference<Player> releasedBy;
    public bool Suppressed => releasedBy?.Target is { Alive: true, MarkedToRemove: false, Dying: false } player &&
        player == Engine.Player && player.Health > 0;
    public int Remaining { get; private set; }
    public int Selected { get; private set; }
    public override int ControllerPriority => -1;
    public override bool CanSpawnFromProximity() => !Suppressed && base.CanSpawnFromProximity();
    protected override bool ContactsEnabledByDefault => false;
    protected override bool AutomaticallyRetireOffscreen => false;
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    object IMovieActorState.DescribeMovieActor() => new { Remaining, Selected, Suppressed };

    [Precache]
    internal static void Precache() => Engine.PrecacheEntityAssets<X1CaveRock>();

    internal void ReleaseForLife(Player player) => releasedBy = Engine.Entities.GetReferenceTo(player);

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false;
        Remaining = 0;
    }

    internal static bool WithinCave(int left) => left is >= 1088 and < 3232;

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused) return;
        int left = Engine.Camera.Left.Floor();
        if (Suppressed || !WithinCave(left) || Engine.Camera.Top.Floor() < 320)
        {
            RetireForProximity();
            return;
        }
        Origin += ((left & ~15) + 136 - Origin.X.Floor(), 0);
        if (Remaining == 0)
        {
            Selected = Engine.RNG.NextValue() & 0xF0;
            Remaining = 30;
            if (Engine.Entities.OfType<X1CaveGenerator>().Any(other =>
                other != this && other.Alive && !other.MarkedToRemove))
            {
                RetireForProximity();
                return;
            }
        }
        if (--Remaining != 0) return;
        Remaining = 30;

        // $83:EFB6 rerolls before the terrain and pool tests. A custom
        // all-zero fixed point would otherwise loop forever.
        int candidate;
        do
        {
            ushort previous = Engine.RNG.Value;
            candidate = Engine.RNG.NextValue() & 0xF0;
            if (candidate == Selected && Engine.RNG.Value == previous) return;
        } while (candidate == Selected);
        Selected = candidate;
        var at = PixelOrigin + (unchecked((sbyte)Selected), 0);
        if (X1CaveRock.Material(at + (0, 32)) >= 0x34) return;
        X1OceanActors.Create<X1CaveRock>(Engine, at);
    }
}

/// <summary>Type 2 event $1D. With the X1 boss module, the room controls
/// admission of the physical Body capsule. A standalone object module
/// keeps its previous ownership gate without requesting an absent boss.</summary>
public sealed partial class X1CaveRoom : Entity, IX1CameraEventController, IX1BodyCapsuleGate, IMovieActorState
{
    public bool Entered { get; private set; }
    public int ReleaseDelay { get; private set; }
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 300 + (CameraEventSlotAddress == 0 ? 0 : (CameraEventSlotAddress - 0x1D08) / 16);
    protected override bool ContactsEnabledByDefault => false;
    protected override bool AutomaticallyRetireOffscreen => false;
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    object IMovieActorState.DescribeMovieActor() => encounter == null ? new { Entered, ReleaseDelay } :
        new { Entered, ReleaseDelay, phase = (byte)encounter.Phase, encounter.Remaining, encounter.Rows };

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = Entered = false;
        ReleaseDelay = 0;
        encounter = HasEncounter ? new() : null;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused) return;
        if (Engine.Player is not { Alive: true, MarkedToRemove: false, Dying: false } player || player.Health <= 0)
        {
            RetireForProximity();
            return;
        }
        if (!Entered)
        {
            if (unchecked((ushort)(player.Origin.X.Floor() - 48)) < Origin.X.Floor())
            {
                if (!AirportMargins.Contains(Engine, Origin)) RetireForProximity();
                return;
            }
            if (encounter != null && !EnterRoom(player)) return;
            Entered = true;
            if (encounter != null) return;
        }
        if (encounter != null)
        {
            VisitRoom(player);
            return;
        }
        if (ReleaseDelay == 0)
        {
            if (Engine.InspectArmorCapsule(OriginalGame.X1, ArmorParts.Body) == ArmorCapsuleAdmission.AlreadyAcquired)
                ReleaseDelay = 180 + 5 * 20 + 255;
            return;
        }
        // $87:FC44..FCC8. Six row requests at 180,200,...280 and 255
        // further visits before publishing bit zero in the stage byte.
        if (--ReleaseDelay != 0) return;
        foreach (var marker in Engine.Entities.OfType<X1CaveGenerator>()) marker.ReleaseForLife(player);
        RetireForProximity();
    }
}

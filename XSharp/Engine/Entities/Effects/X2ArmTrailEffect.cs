using XSharp.Engine.Demos;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

/// <summary>X2 $01:8539. A small-slot reader of a single arm satellite's history.</summary>
internal sealed class X2ArmTrailEffect : SpriteEffect, IMovieActorState
{
    // The weapon owns the shared atlas.
    [Graphics.Precache] internal new static void Precache() { }

    private EntityReference<X2PurpleBuster> producer;
    internal X2PurpleBuster Producer => producer;
    internal byte Ordinal { get; private set; }
    internal byte Selector { get; private set; }
    internal SnesObjectSlot NativeSlot { get; private set; }
    // Each delayed image keeps its own selector across an orbit change.
    protected override byte? OriginalObjectQueue => NativeSlot.Address != 0 && Visible ? Selector : base.OriginalObjectQueue;
    protected override int? ObjectSubmissionIndex => NativeSlot.Address != 0 ? NativeSlot.Address : base.ObjectSubmissionIndex;
    public override bool InitializeInCurrentUpdate => true;
    protected override bool ContactsEnabledByDefault => false;

    internal static void Emit(X2PurpleBuster source)
    {
        // $2A:C4AB allocates in descending order. A full table keeps
        // the readers which already succeeded, without retrying.
        for (int ordinal = 2; ordinal >= 0; ordinal--)
        {
            if (!SnesObjectPoolController.TryGetEffectPool(Engine, 0xB48, 32, 12, out var pool))
                break;
            X2ArmTrailEffect reader = Engine.Entities.Create<X2ArmTrailEffect>();
            if (pool != null)
            {
                if (!pool.TryAllocate(reader.Index, out var slot))
                    throw new System.InvalidOperationException("Arm trail small allocation changed.");
                reader.NativeSlot = slot;
            }
            reader.producer = Engine.Entities.GetReferenceTo(source);
            reader.Ordinal = (byte)ordinal;
            reader.Layer = source.Layer;
            reader.Spawn();
        }
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = "X Weapons";
        SetAnimationNames("X2/ArmTrail");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false;
        Visible = false;
        DefaultDirection = Direction.RIGHT;
        Direction = Producer.Direction;
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        SetCurrentAnimationByName("X2/ArmTrail", Ordinal == 0 ? 1 : 0);
        Animating = false;
        ReadSample();
    }

    protected override void OnThink()
    {
        base.OnThink();
        ReadSample();
    }

    private void ReadSample()
    {
        if (Producer is not { Alive: true, MarkedToRemove: false } source)
        {
            Kill();
            return;
        }

        var point = source.ReadTrail(Ordinal);
        if (point.Terminal)
        {
            Kill();
            return;
        }
        // $01:8572 leaves the slot's X/Y fractions untouched.
        Origin = NativeSlot.ApplyFractions(new Vector(point.X, point.Y));
        Selector = point.RenderClass;
        Visible = point != X2ArmTrailPoint.Empty &&
            unchecked((ushort)(point.X - Engine.Camera.Left.Floor() + 32)) < 320 &&
            unchecked((ushort)(point.Y - Engine.Camera.Top.Floor() + 16)) < 256;
        if (Visible)
            Engine.OrderX2ArmImage(this);
    }

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void OnDeath()
    {
        if (NativeSlot.Address != 0)
            SnesObjectPoolController.GetOrCreate(Engine, 0xB48, 32, 12).Pool.Release(Index, Origin);
        NativeSlot = default;
        base.OnDeath();
    }

    object IMovieActorState.DescribeMovieActor() => new
    {
        dispatch = 5, Ordinal, producer = Producer?.Index, cursor = Producer?.OriginalState.TrailIndex,
        Selector, Submitted = Visible, facingRight = Direction == Direction.RIGHT
    };
}

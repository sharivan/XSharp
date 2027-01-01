using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

/// <summary>X3 $32 reader. Each delayed position carries the draw queue
/// from its own sample, independent of the current orbiter.</summary>
internal sealed class X3ArmOrbTrail : SpriteEffect, IMovieActorState
{
    private EntityReference<X3ArmOrbWeapon> producer;
    private X3ArmOrbHistory history;
    private byte selector;

    internal X3ArmOrbWeapon Producer => producer;
    internal int Subtype { get; private set; }
    internal byte Selector => selector;
    internal bool Submitted => Visible;
    protected override byte? OriginalObjectQueue => Visible ? selector : null;
    protected override int? ObjectSubmissionIndex => X3SubmissionOrder(CameraEventSlotAddress);
    public override byte? OriginalObjectPriority => 2;
    public override byte? OriginalObjectPalette => Producer?.Variant switch { 1 => 0, 2 => 2, 3 => 3, _ => null };

    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    protected override bool ContactsEnabledByDefault => false;
    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;

    internal static void Emit(X3ArmOrbWeapon source)
    {
        if (!Engine.UseOriginalObjectSlots || Engine.CurrentGame != OriginalGame.X3)
            return;

        // $01:C4F2 keeps the first reader if the second allocation fails.
        var page = new X3ArmOrbHistory();
        for (int subtype = 1; subtype >= 0; subtype--)
        {
            var reader = Engine.CreateSmallPoolEffect<X3ArmOrbTrail>((0x7F00, 0x7F00), source);
            if (reader == null) break;
            reader.producer = Engine.Entities.GetReferenceTo(source);
            reader.history = page;
            reader.Subtype = subtype;
            reader.KillOnOffscreen = false;
            reader.Layer = source.Layer;
            reader.Spawn();
        }
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = "X Weapons";
        SetAnimationNames("X3/ArmTrail");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        DefaultDirection = Direction.RIGHT;
        Direction = Producer.Direction;
        Visible = false;
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        SetCurrentAnimationByName("X3/ArmTrail", Producer.Variant - 1);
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

        var previous = OriginalObjectQueue;
        source.UpdateHistory(history);
        if (!history.TryRead(Subtype, out var point, out selector))
        {
            Kill();
            return;
        }
        // $87A1/$87A7 copy just the integer words of the short slot.
        Origin = point + (Origin - PixelOrigin);
        Visible = Engine.Camera is not { } camera || X3WeaponArea.Contains(
            Origin, Engine.EffectCameraLeftTop, camera.Width.Floor(), camera.Height.Floor(), 32);
        if (Visible && previous != selector)
            RefreshObjectOrder();
    }

    object IMovieActorState.DescribeMovieActor() => new
    {
        dispatch = 0x32, Subtype, producer = Producer?.Index, history.Cursor, selector, Submitted
    };
}

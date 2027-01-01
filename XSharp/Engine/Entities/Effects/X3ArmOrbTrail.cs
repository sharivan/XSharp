using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

/// <summary>Logical X3 $32 reader. Owns a $1818 slot and a submission
/// decision without adding a sprite, weapon, collision or RNG request.</summary>
internal sealed class X3ArmOrbTrail : Entity, IMovieActorState
{
    private EntityReference<X3ArmOrbWeapon> producer;
    private X3ArmOrbHistory history;
    private byte selector;

    internal X3ArmOrbWeapon Producer => producer;
    internal int Subtype { get; private set; }
    internal byte Selector => selector;
    internal bool Submitted { get; private set; }

    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    protected override bool ContactsEnabledByDefault => false;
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
            reader.DefaultDirection = source.Direction;
            reader.Spawn();
        }
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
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

        source.UpdateHistory(history);
        if (!history.TryRead(Subtype, out var point, out selector))
        {
            Kill();
            return;
        }
        // $87A1/$87A7 copy just the integer words of the short slot.
        Origin = point + (Origin - PixelOrigin);
        Submitted = Engine.Camera is not { } camera || X3WeaponArea.Contains(
            Origin, Engine.EffectCameraLeftTop, camera.Width.Floor(), camera.Height.Floor(), 32);
    }

    object IMovieActorState.DescribeMovieActor() => new
    {
        dispatch = 0x32, Subtype, producer = Producer?.Index, history.Cursor, selector, Submitted
    };
}

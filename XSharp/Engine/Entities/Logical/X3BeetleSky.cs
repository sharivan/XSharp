using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Engine.Entities.Logical;

/// <summary>X3 $03:C4DA. Both $05 markers select the same resident BG2 map.</summary>
[Entity("env_x3_beetle_sky")]
public sealed class X3BeetleSky : LogicalEntity, IBackgroundScrollSource
{
    internal enum Phase { Waiting, Request, Characters, Pages, Scrolling }

    [field: NamedSnapshotOnly] internal Phase State { get; private set; }
    [field: NamedSnapshotOnly] internal int Remaining { get; private set; }
    [field: NamedSnapshotOnly] public Vector BackgroundCameraPosition { get; private set; }
    public bool ControlsBackground => Enabled && State != Phase.Waiting;
    public bool RepeatHorizontally => true;
    public override bool UpdateAfterCamera => true;

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false;
        State = Phase.Waiting;
        Remaining = 0;
        BackgroundCameraPosition = Vector.NULL_VECTOR;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (!Enabled || Engine.IsInterfaceEntity(this) || Engine.Player is not { } player) return;

        // $00:DB7E admits the marked loading task, but holds the other passes.
        if (player.DoorHoldsCameraTriggers && State is Phase.Waiting or Phase.Scrolling) return;
        switch (State)
        {
            case Phase.Waiting:
                if (player.Origin.X < 2560) return;
                foreach (var other in Engine.Entities)
                    if (other is X3BeetleSky { Alive: true, MarkedToRemove: false } sky &&
                        sky != this && !Engine.IsInterfaceEntity(sky))
                    {
                        Kill();
                        return;
                    }
                State = Phase.Request;
                break;

            case Phase.Request:
                // $08:8A57 stages GFX $55. The worker clears $40 after seven
                // updates. The next $03:C548 visit starts the tile request.
                State = Phase.Characters;
                Remaining = 8;
                break;

            case Phase.Characters:
                if (--Remaining > 0) return;
                State = Phase.Pages;
                // Four transfers of $400 bytes, then release on the next visit.
                Remaining = 5;
                break;

            case Phase.Pages:
                if (--Remaining > 0) return;
                State = Phase.Scrolling;
                break;

            case Phase.Scrolling:
                var camera = Engine.Camera;
                int dx = camera.EventScroll.X.Floor() - camera.PreviousScroll.X.Floor();
                int x = BackgroundCameraPosition.X.Floor() + dx - (player.X3LogicCounter & 1);
                BackgroundCameraPosition = new Vector(unchecked((ushort)x), 0);
                break;
        }
    }
}

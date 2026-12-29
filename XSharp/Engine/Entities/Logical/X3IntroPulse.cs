using System.Linq;
using XSharp.Engine.Content;

namespace XSharp.Engine.Entities.Logical;

public abstract class X3IntroMarker : LogicalEntity
{
    protected X3IntroMarker()
    {
        SpawnOnNear = true;
        Respawnable = false;
    }

    protected override bool AutomaticallyRetireOffscreen => false;
    protected virtual bool UsesStageObjectSlot => false;

    public override void Spawn()
    {
        if (Engine.CurrentGame != OriginalGame.X3 || Engine.CurrentStage != 0 ||
            Engine.IsInterfaceEntity(this) || Alive || Spawning)
            return;

        // The two records enter independently, even when their columns are scanned together.
        if (Engine.UseOriginalObjectSlots)
        {
            var slots = UsesStageObjectSlot
                ? SnesObjectPoolController.X3StageObjects(Engine)
                : SnesObjectPoolController.GetOrCreate(Engine, 0x1D18, 16, 16, OriginalGame.X3);
            if (!slots.TryReserveUntilDeath(this, out var slot)) return;
            CameraEventSlotAddress = slot.Address;
        }
        base.Spawn();
    }
}

/// <summary>Type 0 ID 08 shares the door's position but watches the camera independently.</summary>
[Entity("logic_x3_intro_signal")]
public sealed class X3IntroSignal : X3IntroMarker
{
    protected override bool UsesStageObjectSlot => true;

    protected override void OnThink()
    {
        base.OnThink();
        if (!Enabled || Engine.Camera == null) return;
        int left = Engine.Camera.Left.Floor();
        int top = Engine.Camera.Top.Floor();
        // $01:E463 selects state $0E. Only its next dispatch can write $1F53.
        if (FrameCounter != 0 && unchecked((ushort)left) >= 0x1400)
        {
            foreach (var pulse in Engine.Entities.OfType<X3IntroPulse>())
                if (ReferenceEquals(Engine.EntityLayout(this), Engine.EntityLayout(pulse)))
                    pulse.SignalReceived = true;
            Kill();
            return;
        }

        // $02:D58A runs after a nonterminal dispatch, including initialization.
        if (unchecked((ushort)(Origin.X.Floor() - left + 64)) >= 384 ||
            unchecked((ushort)(Origin.Y.Floor() - top + 64)) >= 352)
            RetireForProximity();
    }
}

/// <summary>Type 2 ID 0D subtracts a fixed color from both tile planes in the X3 intro.</summary>
[Entity("env_x3_intro_pulse")]
public sealed class X3IntroPulse : X3IntroMarker
{
    // The signal can arrive while the placement is dormant and survives a new admission.
    internal bool SignalReceived { get; set; }
    private int remaining;
    private int level;
    private bool descending;

    // $39:BB41 switches to cleanup before copying the zero level to blue.
    internal (int Red, int Green, int Blue) Subtraction => Enabled && Alive && !MarkedToRemove
        ? (level >> 1, level, descending && level == 0 ? 1 : level) : default;

    protected override void OnSpawn()
    {
        remaining = level = 0;
        descending = false;
        base.OnSpawn();
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (!Enabled) return;
        if (remaining == 0)
        {
            // $39:BAD9 rejects duplicates on the first dispatch, after admission.
            if (Engine.Entities.OfType<X3IntroPulse>().Any(other => other != this &&
                (other.Alive || other.Spawning) && !other.MarkedToRemove &&
                ReferenceEquals(Engine.EntityLayout(this), Engine.EntityLayout(other))))
            {
                RetireForProximity();
                return;
            }
            remaining = 8;
            return;
        }
        if (descending && level == 0)
        {
            RetireForProximity();
            return;
        }
        if (--remaining != 0) return;
        remaining = 8;
        level += descending ? -1 : 1;
        if (level == 12)
        {
            level = 11;
            descending = true;
        }
        else if (descending && level < 4 && !SignalReceived)
        {
            level = 5;
            descending = false;
        }
    }
}

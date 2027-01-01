using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.NPCs;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X1;

namespace XSharp.Enemies.X1;

// Stage 09, family 1 $41. This placement runs in the small-effect pass,
// after Zero's enemy record. The door marker $66/06 has its own lifetime.
public sealed class FortressPursuit : NPC, IX1CameraEffectPlacement, IX1SmallPoolEffect, IMovieActorState
{
    private const string Sheet = "X1 fortress pursuit";
    private EntityReference<FortressPursuitZero> partner;
    private byte phase, delay;
    private FixedSingle fallSpeed;
    public int NativeSlot { get; private set; } = -1;
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 200 + NativeSlot;
    protected override bool ContactsEnabledByDefault => false;
    protected override bool AutomaticallyRetireOffscreen => false;

    public bool TryReserveEffectSlot()
    {
        if (NativeSlot >= 0 || Alive || Spawning || MarkedToRemove ||
            Engine.FindFreeX1SmallEffectSlot(Engine.UseOriginalObjectSlots ? 31 : Consts.MAX_ENTITIES) is not int slot)
            return false;
        NativeSlot = slot;
        Engine.RetainX1SmallEffectPosition(this, slot);
        return true;
    }

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheObjectGroup(typeof(FortressPursuit).Assembly, Sheet, "X1Pursuit.A8.bin");
        Engine.PrecacheEntityAssets<FortressPursuitZero>();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        phase = delay = 0;
        Visible = Animating = false;
        Direction = Direction.LEFT;
    }

    private void Pose(int image)
    {
        Visible = true;
        SetCurrentAnimationByName("Original", image);
        Animating = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused || Engine.Player is not { Alive: true, Dying: false } player)
            return;
        if (X1FortressEncounter.For(Engine).Progress != 0)
        {
            Kill();
            return;
        }
        switch (phase)
        {
            case 0:
                // A checkpoint arrival touches this floor before the teleport
                // animation releases X. Replacing that pose would strand him.
                if (player.State is PlayerState.SPAWN or PlayerState.SPAWN_END ||
                    player.InputLocked || !player.Landed || player.PixelOrigin.Y != 1439)
                    return;
                player.BeginEncounterHold(this);
                if (player.IsEncounterHeldBy(this)) phase = 2;
                break;
            case 2:
                fallSpeed = 0;
                phase = 4;
                Pose(6);
                break;
            case 4:
                fallSpeed += FixedSingle.FromSubpixels(64);
                Origin += (0, fallSpeed);
                if (Origin.Y < 1439)
                {
                    Pose(6 + ((fallSpeed.RawValue >> 15) & 1));
                    break;
                }
                Origin -= (0, Origin.Y.Floor() - 1435);
                phase = 6;
                delay = 4;
                Pose(1);
                break;
            case 6:
                if (delay != 0) { delay--; break; }
                phase = 8;
                delay = 60;
                Pose(0);
                break;
            case 8:
                if (delay != 0) { delay--; break; }
                // Retry if no safe enemy record is available.
                if (!FortressPursuitZero.TryEnter(this, out partner)) break;
                phase = 10;
                delay = 60;
                break;
            case 10:
                if (delay != 0) { delay--; break; }
                if (partner?.Target is { WaitingOnDialogue: true }) break;
                phase = 12;
                delay = 60;
                break;
            case 12:
                if (delay != 0) { delay--; break; }
                phase = 14;
                Direction = Direction.RIGHT;
                Pose(1);
                delay = 3;
                break;
            case 14:
                Origin += (4, 0);
                if (delay != 0 && --delay == 0) Pose(8);
                break;
        }
        if (Origin.X >= 2304) Kill();
    }

    protected override void OnDeath()
    {
        Engine.Player?.EndEncounterHold(this);
        base.OnDeath();
    }

    object IMovieActorState.DescribeMovieActor() => new { phase, delay, NativeSlot };
}

// Dynamic $66/00. The landing pose samples the contact from the preceding pass.
public sealed class FortressPursuitZero : NPC, IMovieActorState
{
    private EntityReference<FortressPursuit> source;
    private EntityReference<IntroDialoguePortrait> portrait;
    private EntityReference<X1CapsuleDialogueHUD> panel;
    internal FortressAmbushControl Control { get; private set; }
    internal bool WaitingOnDialogue => Control == null || Control.Action < 4;
    protected override bool ContactsEnabledByDefault => false;
    protected override byte? OriginalObjectQueue => 6;
    protected override bool AutomaticallyRetireOffscreen => false;

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheEntityAssets<FortressZero>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X1);
    }

    internal static bool TryEnter(FortressPursuit marker, out EntityReference<FortressPursuitZero> partner)
    {
        partner = null;
        var bank = Engine.UseOriginalObjectSlots
            ? SnesObjectPoolController.GetOrCreate(Engine, 0x0E68, 64, 15) : null;
        if (bank?.Pool.HasFree == false || !Engine.Entities.TryCreate(out partner))
            return false;
        var actor = partner.Target;
        SnesObjectSlot slot = default;
        if (bank != null && !bank.TryReserveUntilDeath(actor, out slot))
            throw new InvalidOperationException("Fortress partner allocation changed.");
        actor.source = Engine.Entities.GetReferenceTo(marker);
        actor.Origin = slot.ApplyFractions(new Vector(2178, 1268));
        actor.Spawn();
        return true;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = FortressZero.Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Visible = Animating = false;
        Direction = Direction.RIGHT;
        Control = new();
    }

    private static byte Material(X1TerrainSample cell) =>
        (byte)(Engine.World.ForegroundLayout.GetMapFrom(new Vector(cell.X, cell.Y) + Consts.WORLD_OFFSET)?.CollisionData ?? 0);

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused || Engine.Player is not { Alive: true, Dying: false } player)
            return;
        if (Control.Phase == 0)
        {
            player.EndEncounterHold(source.Target);
            player.BeginEncounterHold(this);
            Control.Initialize(Origin, 0, 0);
            Origin = Control.Origin;
            return;
        }
        var window = panel?.Target;
        byte cue = window?.TextState?.Visible ?? 0;
        byte mouth = window?.TextState?.Mouth ?? 0;
        bool printing = window?.DialogueSignals.Printing == true;
        if (Control.Action == 0 && Control.Step == 0)
            Engine.PlayNativeSound(OriginalGame.X1, 14, "Fortress pursuit", GetType().FullName);
        var request = Control.Pursue(new(cue, mouth, printing), Material);
        if (request.Message is byte id)
        {
            if (!X1CapsuleDialogueHUD.TryOpenFortressMessage(id, out panel))
            {
                Kill();
                return;
            }
            FortressZero.ReservePortrait(IntroSpeaker.PursuitAlly, out portrait);
        }
        if (portrait?.Target is { Alive: true, MarkedToRemove: false } face)
            face.Advance(cue, mouth, printing);
        if (request.Release) player.EndEncounterHold(this);
        if (Control.Phase == 0)
        {
            Kill();
            return;
        }
        Origin = Control.Origin;
        Visible = Control.Cursor != 0;
        if (Visible) SetCurrentAnimationByName("Original", Control.Image);
        Animating = false;
    }

    protected override void OnDeath()
    {
        Engine.Player?.EndEncounterHold(this);
        portrait?.Target?.Kill();
        panel?.Target?.Kill();
        base.OnDeath();
    }

    object IMovieActorState.DescribeMovieActor() => Control == null ? null : new
    {
        Control.Phase, Control.Action, Control.Step, Control.Delay, Control.Image, Control.Cursor
    };
}

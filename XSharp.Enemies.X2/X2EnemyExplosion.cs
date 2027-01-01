using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

public readonly record struct X2ExplosionOriginalState(byte AnimationRemaining, byte AnimationFlags, byte AnimationFrame, ushort AnimationScript);

/// <summary>Native death explosion with shared small-slot ownership and simulation-side lifetime.</summary>
public sealed class X2EnemyExplosion : SpriteEffect
{
    private const string NativeSheet = "X2DefeatEffects";
    private X2ExplosionControl control = new();
    private SnesObjectSlot slot;
    private bool previouslyVisible;
    private bool soundAlreadyRequested, nativeSoundPlayed;
    public ushort NativeSlotAddress => slot.Address;

    // $01:E69E clears +$12 before the first $D859 submission. $CF39
    // visits the reserved small slots in ascending order after enemies.
    private bool HasDrawSlot => slot.Address != 0 && !MarkedToRemove;
    protected override byte? OriginalObjectQueue => HasDrawSlot ? (byte)0 : base.OriginalObjectQueue;
    protected override int? ObjectSubmissionIndex => HasDrawSlot ? slot.Address : base.ObjectSubmissionIndex;

    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 200 + (slot.Address == 0 ? 0 : (slot.Address - 0x1818) / 32);
    public X2ExplosionOriginalState OriginalState => new(control.Animation.Remaining, control.Animation.Flags, control.Animation.Frame, control.Animation.ScriptAddress);
    internal void AssignSlot(SnesObjectSlot value)
    {
        slot = value;
    }

    internal void SetPreparedSound(bool played)
    {
        soundAlreadyRequested = true;
        nativeSoundPlayed = played;
    }

    [Precache]
    internal static void Precache()
    {
        var sheet = Engine.CreateSpriteSheet("X2 Enemy Explosion", true, true);
        // Sheet $08 ($0D:CABF..CB42) anchors the burst above the slot.
        // Keep the old hitbox while aligning the art within each 38x48 cell.
        sheet.CurrentTexture = Engine.CreateImageTextureFromEmbeddedResource(typeof(Player).Assembly, "Sprites.Effects.Explosion.png");
        var sequence = sheet.AddFrameSquence("Original");
        sequence.Hitbox = new Box(-19, -24, 38, 48);
        foreach (var (left, top, pivotY) in new[]
        {
            (0, 0, 37), (38, 0, 37), (0, 0, 37), (76, 0, 38), (114, 0, 37),
            (0, 48, 37), (38, 48, 36), (76, 48, 39), (114, 48, 40)
        })
            sequence.AddFrame(19, pivotY, left, top, 38, 48, 1);
        sheet.ReleaseCurrentTexture();
    }
    protected override void OnCreate()
    {
        base.OnCreate();
        if (Engine.GetSpriteSheetByName(NativeSheet)?.GetFrameSequence("Explosion") is { Count: 22 })
        {
            SpriteSheetName = PaletteName = NativeSheet;
            SetAnimationNames("Explosion");
        }
        else
        {
            SpriteSheetName = "X2 Enemy Explosion";
            SetAnimationNames("Original");
        }
        DefaultDirection = Direction.LEFT;
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false;
        Direction = Direction.LEFT;
        control.Reset();
        SyncVisual();
        if (nativeSoundPlayed)
            return;
        if (!soundAlreadyRequested && Engine.PlayNativeSound(XSharp.Engine.Content.OriginalGame.X2, 0x23, "Enemy explosion", GetType().FullName))
            return;
        Engine.PlaySound(2, "Enemy Die (1)");
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Origin = slot.ApplyFractions(Origin);
        previouslyVisible = InsideVisibilityWindow();
        Visible = previouslyVisible;
    }
    protected override void OnThink()
    {
        base.OnThink();
        if (!control.Step(previouslyVisible))
        {
            Kill();
            return;
        }
        previouslyVisible = InsideVisibilityWindow();
        Visible = previouslyVisible;
        SyncVisual();
    }
    private bool InsideVisibilityWindow()
    {
        return unchecked((ushort) (Origin.X.Floor() - Engine.Camera.Left.Floor() + 32)) < 320 &&
        unchecked((ushort) (Origin.Y.Floor() - Engine.Camera.EventScroll.Y.Floor() + 16)) < 256;
    }

    private void SyncVisual()
    {
        // The indexed sequence includes the holds and the second $05.
        // The simulation cursor owns timing, including after a restore.
        if (SpriteSheetName == NativeSheet)
        {
            SetCurrentAnimationByName("Explosion", control.Animation.Elapsed);
            Animating = false;
            return;
        }

        int frame = control.Animation.Frame switch
        {
            5 => 0,
            6 => 1,
            7 => 3,
            8 => 4,
            9 => 5,
            10 => 6,
            11 => 7,
            13 => 8,
            _ => throw new InvalidOperationException("Unknown explosion frame.")
        };
        SetCurrentAnimationByName("Original", frame);
        Animating = false;
    }
    protected override void DoPhysics()
    {
    }
    protected override void OnDeath()
    {
        SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool.Release(Index, Origin);
        base.OnDeath();
    }
}

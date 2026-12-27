using System;
using XSharp.Engine.Collision;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

/// <summary>X1 type 1 $18 at $82:EF0D. Only stages 01 and 02 place this follower.</summary>
internal sealed class X1WaterFollower : SpriteEffect, IX1SmallPoolEffect
{
    private const string Sheet = "GulpferBubble";
    private const byte Unknown = 0xFF;
    private byte previousAction = Unknown;
    private byte selector = 3;
    private int age;
    private bool latched;
    private long initialized;

    public int NativeSlot { get; private set; }
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    protected override bool AutomaticallyRetireOffscreen => false;

    [Precache] internal new static void Precache() { }

    internal static EntityReference<X1WaterFollower> Start(Player player)
    {
        if (!Engine.WaterFollowerEnabled || Engine.CurrentCheckpoint?.Point > 0 || Engine.Player != player)
            return null;

        // $82:EF11 rejects a second $18. A replaced player can reuse the
        // admitted follower even before the first post-camera update.
        foreach (var entity in Engine.Entities)
            if (entity is X1WaterFollower { MarkedToRemove: false } current && (current.Alive || current.Spawning))
                return Engine.Entities.GetReferenceTo<X1WaterFollower>(current);
        if (Engine.FindFreeX1SmallEffectSlot(Engine.UseOriginalObjectSlots ? 31 : Consts.MAX_ENTITIES) is not int slot ||
            !Engine.Entities.TryCreate<X1WaterFollower>(out var reference))
            return null;

        var actor = reference.Target;
        actor.NativeSlot = slot;
        actor.Layer = player.Layer;
        actor.Origin = player.PixelOrigin;
        Engine.RetainX1SmallEffectPosition(actor, slot);
        actor.Spawn();
        return reference;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        // Group $2B is shared with Gulpfer. The shipped sheet ends at frame 11.
        // Only a complete group can present the follower's frames 12 through 22.
        if (Engine.GetSpriteSheetByName(Sheet)?.GetFrameSequence("Original")?.Count >= 23)
        {
            PaletteName = SpriteSheetName = Sheet;
            SetAnimationNames("Original");
            InitialAnimationName = "Original";
        }
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        initialized = Engine.FrameCounter;
        CheckCollisionWithSolidSprites = Animating = Visible = KillOnOffscreen = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (initialized == Engine.FrameCounter) return;
        if (!Engine.WaterFollowerEnabled || Engine.Player is not { Alive: true, MarkedToRemove: false } player)
        {
            Kill();
            return;
        }

        int x = player.Origin.X.Floor(), y = (player.Origin.Y.Floor() + 8) & ~15;
        // $82:EF35 overwrites only the integer words and probes the middle
        // of the aligned row. The player's facing controls horizontal flip.
        Origin += (x - Origin.X.Floor(), y - Origin.Y.Floor());
        Direction = player.Direction;
        bool marker = Engine.World.ForegroundLayout.GetMapAtCell((y + 8) >> 4, x >> 4)?.CollisionData ==
            CollisionData.WATER_SURFACE;
        int image = AdvancePose(player.State, marker, player.X1FourTickBoundary, out bool emit);
        if (emit) player.EmitSurfaceBubble((x, y + 16));
        Visible = image >= 0 && CurrentAnimation != null;
        if (Visible) CurrentAnimation.CurrentFrame = image;
    }

    // $82:EF5D..EFF8. History is written even when the material or action
    // suppresses submission. Active transitions do not emit on their first visit.
    internal int AdvancePose(PlayerState state, bool marker, bool fourthTick, out bool emit)
    {
        byte action = state switch
        {
            PlayerState.STAND => 0,
            PlayerState.PRE_WALK => 2,
            PlayerState.WALK => 4,
            PlayerState.PRE_DASH or PlayerState.DASH => 0x14,
            _ => Unknown
        };
        bool changed = previousAction != action;
        previousAction = action;
        emit = false;
        if (!marker || action == Unknown) return -1;
        if (action != 0)
        {
            if (changed) Restart(3);
            else
            {
                emit = fourthTick;
                age++;
            }
        }
        else if (changed) Restart(5);
        else if (selector == 5 && latched)
        {
            // The terminal flag is inspected before the clock step. The
            // clearing visit still submits frame 17, then idle starts.
            if (age >= 16) latched = false;
            age++;
        }
        else if (!latched) Restart(4);
        else age++;

        // $AF:B8A5 selector directory. Sequences 3 and 4 loop. Sequence
        // 5 reaches its first flagged record after four four-tick frames.
        ReadOnlySpan<byte> moving = [12, 13, 14, 15, 14, 13];
        ReadOnlySpan<byte> idle = [18, 19, 20, 19];
        ReadOnlySpan<byte> slowing = [21, 22, 16, 17];
        return selector switch
        {
            3 => moving[age / 4 % moving.Length],
            4 => idle[age / 6 % idle.Length],
            _ => slowing[System.Math.Min(3, age / 4)]
        };
    }

    private void Restart(byte sequence)
    {
        selector = sequence;
        latched = true;
        age = 0;
    }

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
}

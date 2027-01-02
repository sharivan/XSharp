using System;
using System.Linq;

using XSharp.Engine.Collision;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

using static XSharp.Engine.Consts;

using Box = XSharp.Math.Fixed.Geometry.Box;

namespace XSharp.Engine.Entities;

public delegate void SpriteEvent(Sprite source);
public delegate void TakeDamageEvent(Sprite source, Sprite attacker, FixedSingle damage);
public delegate void HurtEvent(Sprite source, Sprite victim, FixedSingle damage);
public delegate void HealthChangedEvent(Sprite source, FixedSingle health);
public delegate void AnimationEndEvent(Sprite source, Animation animation);

public abstract partial class Sprite : Entity, IRenderable
{
    // $82:80B4 tests the integer origin against the viewport with a
    // 32-pixel horizontal and 16-pixel vertical margin, upper bound excluded.
    internal static bool OutsideX1Viewport(int dx, int dy, int width, int height)
        => dx < -32 || dx >= width + 32 || dy < -16 || dy >= height + 16;

    protected bool InX1Viewport()
    {
        var camera = Engine.Camera;
        return camera == null || !OutsideX1Viewport(
            Origin.X.Floor() - camera.Left.Floor(), Origin.Y.Floor() - camera.Top.Floor(),
            camera.Width.Floor(), camera.Height.Floor());
    }

    /// <summary>Reviewed original OAM palette0..7 for optional SNES color math.
    /// Custom/unclassified sprites have no native palette assignment.</summary>
    public virtual byte? OriginalObjectPalette => null;

    // A late collision can release the hardware slot after a draw has
    // already been queued. Only that submission survives until display.
    protected internal virtual bool RetainSubmittedImage => false;

    // Some X3 actors draw a moving BG2 page as a sprite. The page follows
    // the tile ramp during defeat, independently of the boss's OBJ atlas.
    protected internal virtual bool UsesX3BackgroundPage => false;

    // OBJ0 and OBJ1 share the low sibling list, but their positions relative
    // to the two maps depend on the active background mode. A raised layer wins.
    public virtual bool BehindLowTiles => false;
    public virtual byte? OriginalObjectPriority => BehindLowTiles ? (byte)1 : null;
    internal int ObjectPlane => Layer == 0 && OriginalObjectPriority is byte priority && priority < 2
        ? priority - 2 : Layer;
    public event TakeDamageEvent TakeDamageEvent;
    public event HurtEvent HurtEvent;
    public event HealthChangedEvent HealthChangedEvent;
    public event AnimationEndEvent AnimationEndEvent;
    public event SpriteEvent BeforeMoveEvent;
    public event SpriteEvent MoveEvent;
    public event SpriteEvent StartMovingEvent;
    public event SpriteEvent StopMovingEvent;
    public event SpriteEvent BlockedLeftEvent;
    public event SpriteEvent BlockedRightEvent;
    public event SpriteEvent BlockedUpEvent;
    public event SpriteEvent LandedEvent;
    public event SpriteEvent BrokeEvent;

    private string paletteName = null;

    [NotSerializable]
    private Palette palette = null;

    private string spriteSheetName = null;

    [NotSerializable]
    private SpriteSheet spriteSheet = null;
    internal int layer = 0;
    internal int priority = -1;

    private (string name, int count, bool startWithCounterSuffix, int startCounterSuffix)[] animationNames;
    private AnimationReference currentAnimation = null;

    protected SpriteCollider worldCollider;
    protected SpriteCollider spriteCollider;
    private bool lastBlockedLeft = false;
    private bool lastBlockedRight = false;
    protected bool moving;
    protected bool breakable;
    protected FixedSingle health;
    private bool invincible;
    private int invincibilityFrames;
    private int invincibilityFrameCounter = 0;
    protected bool broke;
    private bool blinking;
    private int blinkFrames;
    private int blinkFrameCounter = 0;
    protected int BlinkAge => blinkFrameCounter;

    private EntitySet<Sprite> touchingSpritesLeft;
    private EntitySet<Sprite> touchingSpritesUp;
    private EntitySet<Sprite> touchingSpritesRight;
    private EntitySet<Sprite> touchingSpritesDown;

    public AnimationFactory Animations
    {
        get;
        private set;
    }

    public bool UpsideDown
    {
        get;
        set;
    } = false;

    public NinetyRotation Rotation
    {
        get;
        set;
    } = NinetyRotation.ANGLE_0;

    public bool Visible
    {
        get;

        set
        {
            field = value;
            UpdatePartition();
        }
    } = true;

    internal void ResolveSpawnLayer(SpriteLayerMode mode)
    {
        int fallback = SpriteLayers.Resolve(mode, layer);
        layer = GetConfigurationValue(nameof(Layer), fallback);
    }

    public int Layer
    {
        get => layer;

        set
        {
            if (!Alive)
                layer = value;
            else if (layer != value)
                Engine.UpdateSpriteLayer(this, value);
        }
    }

    // +$12 chooses a submission queue. The +$11 priority bits select a
    // plane relative to the maps, so those bits alone cannot order two OBJs.
    protected virtual byte? OriginalObjectQueue => Engine?.CurrentGame == Content.OriginalGame.X1
        ? X1ObjectQueue : null;

    internal byte? ReleasedQueue => OriginalObjectQueue;

    internal const int PlayerDrawGroup = 3;

    // X1 $82:80E7, X2 $00:D88C and X3 $02:D669. The player is packed
    // between the first and last three lists. X3 selector $0C skips packing.
    internal static int? ObjectDrawGroup(byte selector) => selector switch
    {
        10 or >= 128 => 0,
        0 => 1,
        2 => 2,
        4 => 4,
        6 => 5,
        8 => 6,
        _ => null
    };

    private int? DrawGroup => this is Player ? PlayerDrawGroup :
        OriginalObjectQueue is byte selector ? ObjectDrawGroup(selector) : null;

    // Resolve once at insertion. A smaller OAM index wins an overlap, so
    // insert later submissions behind the earlier ones. Leave unclassified
    // sprites in their existing relative order and keep explicit priorities.
    protected internal virtual int GetSpawnPriority(System.Collections.Generic.IReadOnlyList<Sprite> sprites)
    {
        if (DrawGroup is not int group) return -1;
        for (int i = 0; i < sprites.Count; i++)
        {
            Sprite other = sprites[i];
            if (other == this || other.DrawGroup is not int previous) continue;
            // X3 can release a slot one tick before removing its render
            // entry. That empty record cannot break the live submission order.
            if (other.MarkedToRemove && Engine is { UseOriginalObjectSlots: true, CurrentGame: Content.OriginalGame.X3 }
                && ObjectSubmissionIndex.HasValue)
                continue;
            if (group > previous || group == previous && SubmittedAfter(other))
                return i;
        }
        return -1;
    }

    public int Priority
    {
        get => priority;

        set
        {
            if (!Alive)
                priority = value;
            else if (priority != value)
                Engine.UpdateSpritePriority(this, value);
        }
    }

    public bool ResourcesCreated
    {
        get;
        private set;
    } = false;

    public bool MultiAnimation
    {
        get;
        protected set;
    } = false;

    public Box DrawBox
    {
        get
        {
            if (!MultiAnimation)
                return CurrentAnimation != null ? CurrentAnimation.DrawBox : PixelOrigin + Box.EMPTY_BOX;

            Box result = Box.EMPTY_BOX;
            foreach (var animation in Animations)
            {
                if (animation.Visible)
                    result |= animation.DrawBox;
            }

            return result;
        }
    }

    public string CurrentAnimationName
    {
        // Restored references may carry only the index until their first lookup.
        get => CurrentAnimation?.Name;
        set => SetCurrentAnimationByName(value);
    }

    public int CurrentAnimationIndex
    {
        get => CurrentAnimation?.Index ?? -1;
        set => SetCurrentAnimationByIndex(value);
    }

    public Animation CurrentAnimation
    {
        get => currentAnimation;
        set
        {
            Animation animation;
            bool animating = false;
            int animationFrame = -1;
            if (!MultiAnimation)
            {
                animation = currentAnimation;
                if (animation != null)
                {
                    animating = animation.Animating;
                    animationFrame = animation.CurrentFrame;
                    animation.Stop();
                    animation.Visible = false;
                }
            }

            currentAnimation = value;
            animation = currentAnimation;
            if (animation != null)
            {
                animation.CurrentFrame = animationFrame != -1 ? animationFrame : 0;
                animation.Animating = animating;
                animation.Visible = true;
            }
        }
    }

    public bool MirrorAnimationFromDirection
    {
        get;
        set;
    } = true;

    public float Opacity
    {
        get;
        set;
    } = 1;

    public CollisionData CollisionData
    {
        get;
        set;
    } = CollisionData.NONE;

    public bool Inertial
    {
        get;
        set;
    } = false;

    public bool CanSmash
    {
        get;
        set;
    } = false;

    public string InitialAnimationName
    {
        get;
        set;
    } = null;

    public int InitialAnimationIndex => InitialAnimationName is not null and not "" ? GetAnimationIndex(InitialAnimationName) : -1;

    new public SpriteState CurrentState
    {
        get => (SpriteState) base.CurrentState;
        set => base.CurrentState = value;
    }

    public bool Static
    {
        get;
        set;
    }

    public bool NoClip
    {
        get;
        set;
    }

    public bool Moving => moving;

    public bool Broke => broke;

    public bool Invincible
    {
        get => invincible;
        set
        {
            bool lastInvincible = invincible;

            if (value)
                MakeInvincible();

            invincible = value;

            if (lastInvincible && !value)
                OnEndInvincibility();
        }
    }

    public bool Blinking
    {
        get => blinking;
        set
        {
            bool lastBlinking = blinking;

            if (value)
                MakeBlinking();

            blinking = value;

            if (lastBlinking && !value)
                OnEndBlinking();
        }
    }

    public FadingControl FadingControl
    {
        get;
        private set;
    }

    public bool InvisibleOnNextFrame
    {
        get;
        set;
    }

    public FixedSingle Health
    {
        get => health;
        set
        {
            SetCurrentHealth(value);

            if (health == 0)
                Break();
        }
    }

    /// <summary>Initialize a spawn's health without treating a zero source value as lethal damage.</summary>
    protected void InitializeHealth(FixedSingle initialHealth)
    {
        health = initialHealth;
        OnHealthChanged(initialHealth);
    }

    public Vector Velocity
    {
        get;
        set
        {
            LastVelocity = field;
            field = value.TruncFracPart();
        }
    }

    public Vector LastVelocity
    {
        get;
        protected set;
    }

    public Vector ExternalVelocity
    {
        get;
        private set;
    } = Vector.NULL_VECTOR;

    public bool ResetExternalVelocityOnFrame
    {
        get;
        set;
    } = true;

    public override Box Hitbox
    {
        get
        {
            Box box = base.Hitbox;

            if (UpsideDown)
                box = box.Flip(Origin);

            if (Rotation != NinetyRotation.ANGLE_0)
                box = box.Rotate(Origin, Rotation);

            //if (Scale != 1)
            //    box = box.Scale(Origin, Scale);

            return box;
        }

        protected set
        {
            Box box = value;

            //if (Scale != 1)
            //    box = box.ScaleInverse(Origin, Scale);

            if (Rotation != NinetyRotation.ANGLE_0)
                box = box.Rotate(Origin, Rotation.Inverse());

            if (UpsideDown)
                box = box.Flip(Origin);

            base.Hitbox = box;
        }
    }

    public virtual Box CollisionBox
    {
        get
        {
            Box box = Origin + GetCollisionBox();

            if (Direction != DefaultDirection)
                box = box.Mirror(Origin);

            if (UpsideDown)
                box = box.Flip(Origin);

            if (Rotation != NinetyRotation.ANGLE_0)
                box = box.Rotate(Origin, Rotation);

            //if (Scale != 1)
            //    box = box.Scale(Origin, Scale);

            return box;
        }
    }

    public SpriteCollider WorldCollider
    {
        get
        {
            worldCollider?.Box = CollisionBox;

            return worldCollider;
        }
    }

    public SpriteCollider SpriteCollider
    {
        get
        {
            if (spriteCollider != null)
            {
                spriteCollider.ClearIgnoredSprites();
                spriteCollider.Box = Hitbox;
            }

            return spriteCollider;
        }
    }

    public FixedSingle Gravity => GetGravity();

    internal virtual void AddIgnoredSolidSprites(EntitySet<Sprite> solids) { }

    public FixedSingle TerminalDownwardSpeed => GetTerminalDownwardSpeed();

    public bool CheckCollisionWithWorld
    {
        get => worldCollider != null && worldCollider.CheckCollisionWithWorld;
        protected set => worldCollider?.CheckCollisionWithWorld = value;
    }

    public bool CheckCollisionWithSolidSprites
    {
        get => spriteCollider != null && spriteCollider.CheckCollisionWithSolidSprites;

        protected set => spriteCollider?.CheckCollisionWithSolidSprites = value;
    }

    public bool CanBeCarriedWhenLanded
    {
        get;
        set;
    } = true;

    public bool CanBePushedHorizontally
    {
        get;
        set;
    } = true;

    public bool CanBePushedVertically
    {
        get;
        set;
    } = true;

    public bool AutoAdjustOnTheFloor
    {
        get;
        set;
    } = true;

    public virtual bool BlockedUp => !NoClip && (CheckCollisionWithWorld && WorldCollider.BlockedUp || CheckCollisionWithSolidSprites && SpriteCollider.BlockedUp);

    public virtual bool BlockedLeft => !NoClip && (CheckCollisionWithWorld && WorldCollider.BlockedLeft || CheckCollisionWithSolidSprites && SpriteCollider.BlockedLeft);

    public virtual bool BlockedRight => !NoClip && (CheckCollisionWithWorld && WorldCollider.BlockedRight || CheckCollisionWithSolidSprites && SpriteCollider.BlockedRight);

    public bool TouchingLethalSpikeLeft => !NoClip && (CheckCollisionWithWorld && WorldCollider.TouchingLethalSpikeLeft || CheckCollisionWithSolidSprites && SpriteCollider.TouchingLethalSpikeLeft);

    public bool TouchingNonLethalSpikeLeft => !NoClip && (CheckCollisionWithWorld && WorldCollider.TouchingNonLethalSpikeLeft || CheckCollisionWithSolidSprites && SpriteCollider.TouchingNonLethalSpikeLeft);

    public bool TouchingLethalSpikeUp => !NoClip && (CheckCollisionWithWorld && WorldCollider.TouchingLethalSpikeUp || CheckCollisionWithSolidSprites && SpriteCollider.TouchingLethalSpikeUp);

    public bool TouchingNonLethalSpikeUp => !NoClip && (CheckCollisionWithWorld && WorldCollider.TouchingNonLethalSpikeUp || CheckCollisionWithSolidSprites && SpriteCollider.TouchingNonLethalSpikeUp);

    public bool TouchingLethalSpikeRight => !NoClip && (CheckCollisionWithWorld && WorldCollider.TouchingLethalSpikeRight || CheckCollisionWithSolidSprites && SpriteCollider.TouchingLethalSpikeRight);

    public bool TouchingNonLethalSpikeRight => !NoClip && (CheckCollisionWithWorld && WorldCollider.TouchingNonLethalSpikeRight || CheckCollisionWithSolidSprites && SpriteCollider.TouchingNonLethalSpikeRight);

    /// <summary>Align standing actors by whole pixels without copying the support's subpixel position.</summary>
    public virtual bool PreserveRiderSubpixels => false;

    public virtual bool Landed => !NoClip && (CheckCollisionWithWorld && WorldCollider.Landed || CheckCollisionWithSolidSprites && SpriteCollider.Landed) && Velocity.Y >= 0;

    /// <summary>Opt into an inclusive rightmost world-floor pixel; body and solid-sprite probes retain their dimensions.</summary>
    protected internal virtual bool UseInclusiveWorldFloorProbes => false;

    /// <summary>Include the rightmost head pixel and the upper side pixel on a rising terrain probe.</summary>
    protected internal virtual bool UseInclusiveWorldRiseProbes => false;

    /// <summary>On an inclusive world floor, sample the center and two feet. Only the center accepts slopes.</summary>
    protected internal virtual bool UseThreePointWorldFloorProbes => false;

    /// <summary>Pixels below the spike tips that support this actor's three-point feet.</summary>
    protected internal virtual int LethalSpikeFloorInset => 0;

    /// <summary>The existing serialized landing latch, shared with movement's contact notifications.</summary>
    protected bool WasLanded { get; set; } = false;

    /// <summary>Existing serialized ceiling-contact latch, available to actors with deferred contact policies.</summary>
    protected bool WasBlockedUp { get; set; } = false;

    public bool LandedOnSlope => !NoClip && (CheckCollisionWithWorld && WorldCollider.LandedOnSlope || CheckCollisionWithSolidSprites && SpriteCollider.LandedOnSlope);

    public bool LandedOnTopLadder => !NoClip && CheckCollisionWithWorld && (WorldCollider.LandedOnTopLadder || CheckCollisionWithSolidSprites && SpriteCollider.LandedOnTopLadder);

    public bool LandedOnLethalSpike => !NoClip && (CheckCollisionWithWorld && WorldCollider.LandedOnLethalSpike || CheckCollisionWithSolidSprites && SpriteCollider.LandedOnLethalSpike);

    public bool LandedOnNonLethalSpike => !NoClip && (CheckCollisionWithWorld && WorldCollider.LandedOnNonLethalSpike || CheckCollisionWithSolidSprites && SpriteCollider.LandedOnNonLethalSpike);

    public RightTriangle LandedSlope => CheckCollisionWithWorld && WorldCollider.LandedOnSlope ? WorldCollider.LandedSlope : CheckCollisionWithSolidSprites && SpriteCollider.LandedOnSlope ? SpriteCollider.LandedSlope : RightTriangle.EMPTY;

    protected static IDynamicWaterSource DynamicWater => Engine?.DynamicWaterSource;

    protected static bool InDynamicWater(Vector position) => DynamicWater?.IsSubmerged(position) == true;

    public bool Underwater => !NoClip && (CheckCollisionWithWorld && (WorldCollider.Underwater || InDynamicWater(Origin)) ||
        CheckCollisionWithSolidSprites && SpriteCollider.Underwater);

    public bool CanGoOutOfMapBounds
    {
        get;
        protected set;
    } = true;

    public string PaletteName
    {
        get => paletteName;

        set
        {
            paletteName = value;
            palette = paletteName == null ? null : Engine.GetPaletteByName(value);
        }
    }

    public virtual Palette Palette
    {
        get
        {
            if (palette == null)
            {
                if (PaletteName != null)
                    palette = Engine.GetPaletteByName(PaletteName);
            }

            return palette;
        }

        set
        {
            palette = value;
            paletteName = value != null ? palette.Name : null;
        }
    }

    public string SpriteSheetName
    {
        get => spriteSheetName;

        protected set
        {
            spriteSheetName = value;
            spriteSheet = spriteSheetName == null ? null : Engine.GetSpriteSheetByName(value);
        }
    }

    public SpriteSheet SpriteSheet
    {
        get
        {
            if (spriteSheet == null)
            {
                if (SpriteSheetName != null)
                    spriteSheet = Engine.GetSpriteSheetByName(SpriteSheetName);
            }

            return spriteSheet;
        }

        set
        {
            spriteSheet = value;
            spriteSheetName = value != null ? spriteSheet.Name : null;
        }
    }

    public bool Animating
    {
        get;
        set;
    } = true;

    public bool KnockPlayerOnHurt
    {
        get;
        set;
    } = true;

    protected Sprite()
    {
        FadingControl = new FadingControl();

        touchingSpritesLeft = [];
        touchingSpritesRight = [];
        touchingSpritesUp = [];
        touchingSpritesDown = [];
    }

    protected override void OnCreate()
    {
        base.OnCreate();

        Animations = new AnimationFactory(this);
    }

    public void SetAnimationNames(params string[] animationNames)
    {
        (string name, int count, bool startWithCounterSuffix, int startCounterSuffix)[] @params = new (string, int, bool, int)[animationNames.Length];
        for (int i = 0; i < animationNames.Length; i++)
            @params[i] = (animationNames[i], 1, false, 1);

        SetAnimationNames(@params);
    }

    public void SetAnimationNames(params (string name, int count)[] animationNames)
    {
        (string name, int count, bool startWithCounterSuffix, int startCounterSuffix)[] @params = new (string, int, bool, int)[animationNames.Length];
        for (int i = 0; i < animationNames.Length; i++)
            @params[i] = (animationNames[i].name, animationNames[i].count, false, 1);

        SetAnimationNames(@params);
    }

    public void SetAnimationNames(params (string name, int count, bool startWithCounterSuffix, int startCounterSuffix)[] animationNames)
    {
        if (animationNames != null && animationNames.Length > 0)
        {
            this.animationNames = animationNames;
            InitialAnimationName = animationNames[0].name;
        }
        else
        {
            SetAnimationNames();
        }
    }

    public void SetAnimationNames()
    {
        var names = SpriteSheet.FrameSequenceNames;
        animationNames = new (string, int, bool, int)[names.Count()];

        int i = 0;
        foreach (var name in names)
            animationNames[i++] = (name, 1, false, 1);

        InitialAnimationName = null;
    }

    public int GetAnimationIndex(string animationName)
    {
        var animation = Animations[animationName];
        return animation != null ? animation.Index : -1;
    }

    protected override Type GetStateBaseType()
    {
        return typeof(SpriteState);
    }

    protected new StateClass RegisterState<StateClass>() where StateClass : SpriteState
    {
        return (StateClass) RegisterState(typeof(StateClass));
    }

    protected new StateClass RegisterState<StateClass>(int id) where StateClass : SpriteState
    {
        return (StateClass) RegisterState(id, typeof(StateClass));
    }

    protected SpriteState RegisterState(int id, EntityStateStartEvent onStart, EntityStateFrameEvent onFrame, EntityStateEndEvent onEnd, int subStateCount, int animationIndex, int initialFrame = 0)
    {
        var state = (SpriteState) base.RegisterState(id, onStart, onFrame, onEnd, subStateCount);
        state.AnimationIndex = animationIndex;
        state.InitialFrame = initialFrame;
        return state;
    }

    protected SpriteState RegisterState(int id, EntityStateStartEvent onStart, int subStateCount, int animationIndex, int initialFrame = 0)
    {
        return RegisterState(id, onStart, null, null, subStateCount, animationIndex, initialFrame);
    }

    protected SpriteState RegisterState(int id, EntityStateFrameEvent onFrame, int subStateCount, int animationIndex, int initialFrame = 0)
    {
        return RegisterState(id, null, onFrame, null, subStateCount, animationIndex, initialFrame);
    }

    protected SpriteState RegisterState(int id, EntityStateEndEvent onEnd, int subStateCount, int animationIndex, int initialFrame = 0)
    {
        return RegisterState(id, null, null, onEnd, subStateCount, animationIndex, initialFrame);
    }

    protected SpriteState RegisterState(int id, int subStateCount, int animationIndex, int initialFrame = 0)
    {
        return RegisterState(id, null, null, null, subStateCount, animationIndex, initialFrame);
    }

    protected SpriteState RegisterState<T>(T id, EntityStateStartEvent onStart, EntityStateFrameEvent onFrame, EntityStateEndEvent onEnd, int animationIndex, int initialFrame = 0) where T : struct, Enum
    {
        return RegisterState((int) (object) id, onStart, onFrame, onEnd, 0, animationIndex, initialFrame);
    }

    protected SpriteState RegisterState<T>(T id, EntityStateStartEvent onStart, int animationIndex, int initialFrame = 0) where T : struct, Enum
    {
        return RegisterState((int) (object) id, onStart, null, null, 0, animationIndex, initialFrame);
    }

    protected SpriteState RegisterState<T>(T id, EntityStateFrameEvent onFrame, int animationIndex, int initialFrame = 0) where T : struct, Enum
    {
        return RegisterState((int) (object) id, null, onFrame, null, 0, animationIndex, initialFrame);
    }

    protected SpriteState RegisterState<T>(T id, EntityStateEndEvent onEnd, int animationIndex, int initialFrame = 0) where T : struct, Enum
    {
        return RegisterState((int) (object) id, null, null, onEnd, 0, animationIndex, initialFrame);
    }

    protected SpriteState RegisterState<T>(T id, int animationIndex, int initialFrame = 0) where T : struct, Enum
    {
        return RegisterState((int) (object) id, null, null, null, 0, animationIndex, initialFrame);
    }

    protected SpriteState RegisterState<T, U>(T id, EntityStateStartEvent onStart, EntityStateFrameEvent onFrame, EntityStateEndEvent onEnd, int animationIndex, int initialFrame = 0) where T : struct, Enum where U : struct, Enum
    {
        return RegisterState((int) (object) id, onStart, onFrame, onEnd, Enum.GetNames<U>().Length, animationIndex, initialFrame);
    }

    protected SpriteState RegisterState<T, U>(T id, EntityStateStartEvent onStart, int animationIndex, int initialFrame = 0) where T : struct, Enum where U : struct, Enum
    {
        return RegisterState((int) (object) id, onStart, null, null, Enum.GetNames<U>().Length, animationIndex, initialFrame);
    }

    protected SpriteState RegisterState<T, U>(T id, EntityStateFrameEvent onFrame, int animationIndex, int initialFrame = 0) where T : struct, Enum where U : struct, Enum
    {
        return RegisterState((int) (object) id, null, onFrame, null, Enum.GetNames<U>().Length, animationIndex, initialFrame);
    }

    protected SpriteState RegisterState<T, U>(T id, EntityStateEndEvent onEnd, int animationIndex, int initialFrame = 0) where T : struct, Enum where U : struct, Enum
    {
        return RegisterState((int) (object) id, null, null, onEnd, Enum.GetNames<U>().Length, animationIndex, initialFrame);
    }

    protected SpriteState RegisterState<T, U>(T id, int animationIndex, int initialFrame = 0) where T : struct, Enum where U : struct, Enum
    {
        return RegisterState((int) (object) id, null, null, null, Enum.GetNames<U>().Length, animationIndex, initialFrame);
    }

    protected SpriteState RegisterState(int id, EntityStateStartEvent onStart, EntityStateFrameEvent onFrame, EntityStateEndEvent onEnd, int subStateCount, string animationName, int initialFrame = 0)
    {
        var state = (SpriteState) base.RegisterState(id, onStart, onFrame, onEnd, subStateCount);
        state.AnimationName = animationName;
        state.InitialFrame = initialFrame;
        return state;
    }

    protected SpriteState RegisterState(int id, EntityStateStartEvent onStart, int subStateCount, string animationName, int initialFrame = 0)
    {
        return RegisterState(id, onStart, null, null, subStateCount, animationName, initialFrame);
    }

    protected SpriteState RegisterState(int id, EntityStateFrameEvent onFrame, int subStateCount, string animationName, int initialFrame = 0)
    {
        return RegisterState(id, null, onFrame, null, subStateCount, animationName, initialFrame);
    }

    protected SpriteState RegisterState(int id, EntityStateEndEvent onEnd, int subStateCount, string animationName, int initialFrame = 0)
    {
        return RegisterState(id, null, null, onEnd, subStateCount, animationName, initialFrame);
    }

    protected SpriteState RegisterState(int id, int subStateCount, string animationName, int initialFrame = 0)
    {
        return RegisterState(id, null, null, null, subStateCount, animationName, initialFrame);
    }

    protected SpriteState RegisterState<T>(T id, EntityStateStartEvent onStart, EntityStateFrameEvent onFrame, EntityStateEndEvent onEnd, string animationName, int initialFrame = 0) where T : struct, Enum
    {
        return RegisterState((int) (object) id, onStart, onFrame, onEnd, 0, animationName, initialFrame);
    }

    protected SpriteState RegisterState<T>(T id, EntityStateStartEvent onStart, string animationName, int initialFrame = 0) where T : struct, Enum
    {
        return RegisterState((int) (object) id, onStart, null, null, 0, animationName, initialFrame);
    }

    protected SpriteState RegisterState<T>(T id, EntityStateFrameEvent onFrame, string animationName, int initialFrame = 0) where T : struct, Enum
    {
        return RegisterState((int) (object) id, null, onFrame, null, 0, animationName, initialFrame);
    }

    protected SpriteState RegisterState<T>(T id, EntityStateEndEvent onEnd, string animationName, int initialFrame = 0) where T : struct, Enum
    {
        return RegisterState((int) (object) id, null, null, onEnd, 0, animationName, initialFrame);
    }

    protected SpriteState RegisterState<T>(T id, string animationName, int initialFrame = 0) where T : struct, Enum
    {
        return RegisterState((int) (object) id, null, null, null, 0, animationName, initialFrame);
    }

    protected SpriteState RegisterState<T, U>(T id, EntityStateStartEvent onStart, EntityStateFrameEvent onFrame, EntityStateEndEvent onEnd, string animationName, int initialFrame = 0) where T : struct, Enum where U : struct, Enum
    {
        return RegisterState((int) (object) id, onStart, onFrame, onEnd, Enum.GetNames<U>().Length, animationName, initialFrame);
    }

    protected SpriteState RegisterState<T, U>(T id, EntityStateStartEvent onStart, string animationName, int initialFrame = 0) where T : struct, Enum where U : struct, Enum
    {
        return RegisterState((int) (object) id, onStart, null, null, Enum.GetNames<U>().Length, animationName, initialFrame);
    }

    protected SpriteState RegisterState<T, U>(T id, EntityStateFrameEvent onFrame, string animationName, int initialFrame = 0) where T : struct, Enum where U : struct, Enum
    {
        return RegisterState((int) (object) id, null, onFrame, null, Enum.GetNames<U>().Length, animationName, initialFrame);
    }

    protected SpriteState RegisterState<T, U>(T id, EntityStateEndEvent onEnd, string animationName, int initialFrame = 0) where T : struct, Enum where U : struct, Enum
    {
        return RegisterState((int) (object) id, null, null, onEnd, Enum.GetNames<U>().Length, animationName, initialFrame);
    }

    protected SpriteState RegisterState<T, U>(T id, string animationName, int initialFrame = 0) where T : struct, Enum where U : struct, Enum
    {
        return RegisterState((int) (object) id, null, null, null, Enum.GetNames<U>().Length, animationName, initialFrame);
    }

    protected virtual bool OnCreateAnimation(string animationName, ref Vector offset, ref int repeatX, ref int repeatY, ref int initialSequenceIndex, ref bool startVisible, ref bool startOn)
    {
        return true;
    }

    protected virtual void OnAnimationCreated(Animation animation)
    {
    }

    public override string ToString()
    {
        return $"{GetType().Name}[{Name}, {Origin}]";
    }

    public override Vector GetVector(VectorKind kind)
    {
        return kind switch
        {
            VectorKind.COLLISIONBOX_CENTER => CollisionBox.Center,
            _ => base.GetVector(kind)
        };
    }

    public override Vector GetLastVector(VectorKind kind)
    {
        return kind switch
        {
            VectorKind.COLLISIONBOX_CENTER => GetLastBox(BoxKind.COLLISIONBOX).Center,
            _ => base.GetLastVector(kind)
        };
    }

    public override Box GetBox(BoxKind kind)
    {
        return kind switch
        {
            BoxKind.COLLISIONBOX => CollisionBox,
            _ => base.GetBox(kind)
        };
    }

    protected override Box GetHitbox()
    {
        if (!MultiAnimation)
            return CurrentAnimation != null ? CurrentAnimation.CurrentFrameHitbox : Box.EMPTY_BOX;

        Box result = Box.EMPTY_BOX;
        foreach (var animation in Animations)
        {
            if (animation.Visible)
                result |= animation.CurrentFrameHitbox;
        }

        return result;
    }

    protected override Box GetTouchingBox()
    {
        return GetHitbox().ClipLeft(-STEP_SIZE).ClipTop(-STEP_SIZE).ClipRight(-STEP_SIZE).ClipBottom(-STEP_SIZE);
    }

    protected override Box GetDeadBox()
    {
        if (Animations.Count == 0)
            return base.GetDeadBox();

        Animation animation;
        Box drawBox = InitialAnimationName is not null and not "" && (animation = Animations[InitialAnimationName]) != null
            ? animation.DrawBox
            : InitialAnimationIndex >= 0 && InitialAnimationIndex < Animations.Count ? Animations[InitialAnimationIndex].DrawBox : Animations.Count > 0 ? Animations[0].DrawBox : Box.EMPTY_BOX;

        return (MirrorAnimationFromDirection && Direction != DefaultDirection ? drawBox.Mirror(Origin) : drawBox) - Origin;
    }

    protected virtual Box GetCollisionBox()
    {
        return GetHitbox();
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();

        Visible = true;
        Animating = true;
        CheckCollisionWithWorld = true;
        CheckCollisionWithSolidSprites = false;
        CollisionData = CollisionData.NONE;
        Velocity = Vector.NULL_VECTOR;
        ExternalVelocity = Vector.NULL_VECTOR;
        NoClip = false;
        moving = false;
        Static = false;
        breakable = true;
        health = DEFAULT_HEALTH;
        Invincible = false;
        Blinking = false;
        invincibilityFrames = DEFAULT_INVINCIBLE_TIME;
        broke = false;

        FadingControl.Reset();

        CurrentAnimationIndex = InitialAnimationIndex;
        CurrentAnimation?.StartFromBegin();
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();

        if (CheckCollisionWithWorld || CheckCollisionWithSolidSprites)
        {
            worldCollider.Box = CollisionBox;

            spriteCollider.ClearIgnoredSprites();
            spriteCollider.Box = Hitbox;

            if (BlockedUp)
            {
                OnBlockedUp();
                WasBlockedUp = true;
            }
            else
            {
                WasBlockedUp = false;
            }

            if (BlockedLeft)
            {
                OnBlockedLeft();
                lastBlockedLeft = true;
            }
            else
            {
                lastBlockedLeft = false;
            }

            if (BlockedRight)
            {
                OnBlockedRight();
                lastBlockedRight = true;
            }
            else
            {
                lastBlockedRight = false;
            }

            if (Landed)
            {
                OnLanded();
                WasLanded = true;
            }
            else
            {
                WasLanded = false;
            }
        }
    }

    protected virtual FixedSingle GetCollisionBoxHeadHeight()
    {
        return 0;
    }

    protected virtual FixedSingle GetCollisionBoxLegsHeight()
    {
        return 0;
    }

    protected virtual FixedSingle GetHitboxHeadHeight()
    {
        return 0;
    }

    protected virtual FixedSingle GetHitboxLegsHeight()
    {
        return 0;
    }

    protected virtual bool IsUsingCollisionPlacements()
    {
        return false;
    }

    protected virtual SpriteCollider CreateWorldCollider()
    {
        return new SpriteCollider(this, CollisionBox, GetCollisionBoxHeadHeight(), GetCollisionBoxLegsHeight(), IsUsingCollisionPlacements(), true, false);
    }

    protected virtual SpriteCollider CreateSpriteCollider()
    {
        return new SpriteCollider(this, Hitbox, GetHitboxHeadHeight(), GetHitboxLegsHeight(), IsUsingCollisionPlacements(), false, true);
    }

    internal void CreateResources()
    {
        OnCreateResources();
    }

    protected virtual void OnCreateResources()
    {
        if (ResourcesCreated)
            return;

        worldCollider = CreateWorldCollider();
        spriteCollider = CreateSpriteCollider();

        if ((animationNames == null || animationNames.Length == 0) && SpriteSheet != null && SpriteSheet.FrameSequenceCount > 0)
            SetAnimationNames();

        if (animationNames != null)
        {
            foreach (var (name, count, startWithCounterSuffix, startCounterSuffix) in animationNames)
            {
                SpriteSheet.FrameSequence sequence = SpriteSheet.GetFrameSequence(name);
                string frameSequenceName = sequence.Name;
                Vector offset = Vector.NULL_VECTOR;
                int repeatX = 1;
                int repeatY = 1;
                int initialFrame = 0;
                bool startVisible = false;
                bool startOn = true;

                bool add = OnCreateAnimation(frameSequenceName, ref offset, ref repeatX, ref repeatY, ref initialFrame, ref startVisible, ref startOn);
                if (add)
                {
                    for (int i = 0; i < count; i++)
                    {
                        var animation = Animations.Create(frameSequenceName, offset, repeatX, repeatY, initialFrame, startVisible, startOn);
                        animation.Name = Animations.GetExclusiveName(name, startWithCounterSuffix, startCounterSuffix);
                        OnAnimationCreated(animation);
                    }
                }
            }
        }

        ResourcesCreated = true;
    }

    public override void Spawn()
    {
        base.Spawn();
        CreateResources();
    }

    public override void Place(bool respawnable = true, Direction spawnOnlyOnDirection = Direction.BOTH)
    {
        CreateResources();
        base.Place(respawnable, spawnOnlyOnDirection);

        if (!SpawnOnCameraColumn && IsInSpawnArea(VectorKind.ORIGIN) && CanSpawnFromProximity())
            Spawn();
    }

    public void BringToFront()
    {
        int count = this is HUD.HUD ? Engine.GetHUDs(Layer).Count : Engine.GetSprites(Layer).Count;
        Priority = count - 1;
    }

    public void SendToBack()
    {
        Priority = 0;
    }

    protected virtual bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        return !Invincible && !NoClip;
    }

    protected virtual void OnTakeDamagePost(Sprite attacker, FixedSingle damage)
    {
        TakeDamageEvent?.Invoke(this, attacker, damage);
    }

    protected virtual void OnHealthChanged(FixedSingle health)
    {
        HealthChangedEvent?.Invoke(this, health);
    }

    protected virtual void OnHurt(Sprite victim, FixedSingle damage)
    {
        HurtEvent?.Invoke(this, victim, damage);
    }

    /// <summary>Unconditional receiver veto, including accepted-contact damage
    /// that intentionally skips ordinary invincibility timers.</summary>
    protected virtual bool IgnoreDamage => false;

    public void Hurt(Sprite victim, FixedSingle damage)
    {
        ApplyHurt(victim, damage, true);
    }

    private void SetCurrentHealth(FixedSingle value)
    {
        health = value;
        if (value <= 0 && this is Enemies.Enemy)
        {
            // Accepted follow-ups may kill through an earlier damage timer.
            // Health observers and the attacker's hit callback see the same state.
            if (invincibilityFrames > 0) Invincible = false;
            if (blinkFrames > 0) Blinking = false;
        }
        OnHealthChanged(value);
    }

    public void MakeInvincible(int frames = 0, bool blink = false)
    {
        if (frames > 0 && health <= 0 && this is Enemies.Enemy) return;
        invincible = true;
        invincibilityFrames = frames;
        invincibilityFrameCounter = 0;

        if (blink)
            MakeBlinking(frames);
    }

    public void MakeBlinking(int frames = 0)
    {
        if (frames > 0 && health <= 0 && this is Enemies.Enemy) return;
        blinking = true;
        blinkFrameCounter = 0;
        blinkFrames = frames;
    }

    protected virtual bool ShouldCollide(Sprite sprite)
    {
        return false;
    }

    protected override bool CheckTouching(Entity entity)
    {
        if (CollisionData.IsSolidBlock() && entity is Sprite sprite && sprite.Alive && sprite.CheckCollisionWithSolidSprites)
        {
            Box box = Hitbox.RoundOriginToFloor();
            SpriteCollider collider = sprite.SpriteCollider;

            if (box.IsOverlaping(collider.UpCollider - (0, STEP_SIZE)))
                touchingSpritesDown.Add(sprite);

            if (box.IsOverlaping(collider.RightCollider + (STEP_SIZE, 0)))
                touchingSpritesLeft.Add(sprite);

            if (box.IsOverlaping(collider.LeftCollider - (STEP_SIZE, 0)))
                touchingSpritesRight.Add(sprite);

            if (box.IsOverlaping(collider.DownCollider + (0, STEP_SIZE)))
                touchingSpritesUp.Add(sprite);
        }

        return base.CheckTouching(entity);
    }

    /// <summary>Optional controller-defined slope motion; the shared sweep still resolves solid walls.</summary>
    protected virtual bool TryGetSlopeMotion(SpriteCollider collider, FixedSingle dx, out Vector motion)
    {
        motion = Vector.NULL_VECTOR;
        return false;
    }

    /// <summary>Materials ignored by this actor's horizontal world/sprite probes.</summary>
    protected internal virtual CollisionFlags GetHorizontalCollisionIgnoreFlags(SpriteCollider collider) => CollisionFlags.NONE;

    private void MoveAlongSlope(SpriteCollider collider, RightTriangle slope, FixedSingle dx, bool gravity, bool autoAdjustOnTheFloor)
    {
        Vector requestedOrigin = collider.Box.Origin;
        var lastLeftCollider = collider.LeftCollider;
        var lastRightCollider = collider.RightCollider;

        var h = slope.HCathetusVector.X;
        int slopeSign = h.Signal;
        int dxs = dx.Signal;
        bool goingDown = dxs == slopeSign;

        bool controllerMotion = TryGetSlopeMotion(collider, dx, out Vector delta);
        if (!controllerMotion)
        {
            var dy = (FixedSingle) (((FixedDouble) slope.VCathetus * dx / slope.HCathetus).Abs * dxs * slopeSign);
            delta = (dx, dy);
        }
        requestedOrigin += delta;

        collider.Translate(delta);

        var boxCollider = dx > 0 ? lastRightCollider | collider.RightCollider : lastLeftCollider | collider.LeftCollider;
        var collisionFlags = Engine.World.GetCollisionFlags(boxCollider, collider.IgnoreSprites, GetHorizontalCollisionIgnoreFlags(collider), collider.CheckCollisionWithWorld, collider.CheckCollisionWithSolidSprites);

        if (collisionFlags.CanBlockTheMove(delta.GetDirection()))
        {
            collider.Translate((delta.X > 0 ? (-delta.X).Floor() : (-delta.X).Ceil(), delta.Y > 0 ? (-delta.Y).Floor() : (-delta.Y).Ceil()));
            collider.MoveContactSolid(delta, dx.Abs.Ceil(), (goingDown ? Direction.NONE : Direction.UP) | (dxs > 0 ? Direction.RIGHT : Direction.LEFT), CollisionFlags.SLOPE);
        }

        if (gravity && !controllerMotion)
            collider.TryMoveContactFloor();

        if (!controllerMotion && collider.Landed && autoAdjustOnTheFloor)
            collider.AdjustOnTheFloor();

        // Slope following uses a diagonal sweep rather than MoveX's flat-wall
        // path. Publish its final horizontal contact too, including contact
        // reached by a full step. Otherwise native player control never sees
        // the wall and keeps walking/rounding against it on following updates.
        if (dx < 0 && collider.BlockedLeft)
            OnHorizontalCollision(collider, requestedOrigin, Direction.LEFT);
        else if (dx > 0 && collider.BlockedRight)
            OnHorizontalCollision(collider, requestedOrigin, Direction.RIGHT);
    }

    // TODO : Slope collision detection inside this method must be refined and some trash code should be removed.
    private void MoveX(SpriteCollider collider, FixedSingle dx, bool gravity, bool followSlopes, bool autoAdjustOnTheFloor)
    {
        Vector delta = (dx, 0);

        var lastBox = collider.Box;
        bool wasLanded = collider.Landed;
        bool wasLandedOnSlope = collider.LandedOnSlope;
        var lastSlope = collider.LandedSlope;
        var lastLeftCollider = collider.LeftCollider;
        var lastRightCollider = collider.RightCollider;

        collider.Translate(delta);

        var boxCollider = dx > 0 ? lastRightCollider | collider.RightCollider : lastLeftCollider | collider.LeftCollider;
        var collisionFlags = Engine.World.GetCollisionFlags(boxCollider, collider.IgnoreSprites, GetHorizontalCollisionIgnoreFlags(collider), collider.CheckCollisionWithWorld, collider.CheckCollisionWithSolidSprites);

        if (collisionFlags.CanBlockTheMove(delta.GetDirection()))
        {
            if (collisionFlags.HasFlag(CollisionFlags.SLOPE))
            {
                if (collider.LandedOnSlope)
                {
                    var slope = collider.LandedSlope;
                    var x = lastBox.Origin.X;
                    var stx = dx > 0 ? slope.Left : slope.Right;
                    var stx_x = stx - x;
                    if (dx > 0 && stx_x < 0 && stx_x >= dx || dx < 0 && stx_x > 0 && stx_x <= dx)
                    {
                        dx -= stx_x;
                        delta = (dx, 0);

                        if (delta.X > 0)
                            collider.Translate((-delta).RoundToFloor());
                        else
                            collider.Translate((-delta).RoundToCeil());

                        if (wasLandedOnSlope)
                            MoveAlongSlope(collider, lastSlope, stx_x, gravity, autoAdjustOnTheFloor);
                        else
                            collider.Translate((stx_x, 0));

                        MoveAlongSlope(collider, slope, dx, gravity, autoAdjustOnTheFloor);
                    }
                    else if (wasLandedOnSlope)
                    {
                        if (delta.X > 0)
                            collider.Translate((-delta).RoundToFloor());
                        else
                            collider.Translate((-delta).RoundToCeil());

                        MoveAlongSlope(collider, lastSlope, dx, gravity, autoAdjustOnTheFloor);
                    }
                }
                else if (!wasLanded)
                {
                    if (dx > 0)
                    {
                        collider.Translate((-delta).RoundToFloor());
                        collider.MoveContactSolid(delta, dx.Ceil(), Direction.RIGHT, CollisionFlags.NONE);
                    }
                    else
                    {
                        collider.Translate((-delta).RoundToCeil());
                        collider.MoveContactSolid(delta, (-dx).Ceil(), Direction.LEFT, CollisionFlags.NONE);
                    }
                }
            }
            else if (dx > 0)
            {
                collider.Translate((-delta).RoundToFloor());
                collider.MoveContactSolid(delta, dx.Ceil(), Direction.RIGHT, CollisionFlags.NONE);
                OnHorizontalCollision(collider, lastBox.Origin + delta, Direction.RIGHT);
            }
            else
            {
                collider.Translate((-delta).RoundToCeil());
                collider.MoveContactSolid(delta, (-dx).Ceil(), Direction.LEFT, CollisionFlags.NONE);
                OnHorizontalCollision(collider, lastBox.Origin + delta, Direction.LEFT);
            }
        }
        else if (gravity && followSlopes && wasLanded)
        {
            if (collider.LandedOnSlope)
            {
                var slope = collider.LandedSlope;
                var h = slope.HCathetusVector.X;
                if (h > 0 && dx > 0 || h < 0 && dx < 0)
                {
                    var x = lastBox.Origin.X;
                    var stx = dx > 0 ? slope.Left : slope.Right;
                    var stx_x = stx - x;
                    if (dx > 0 && stx_x > 0 && stx_x <= dx || dx < 0 && stx_x < 0 && stx_x >= dx)
                    {
                        dx -= stx_x;
                        delta = (dx, 0);

                        if (delta.X > 0)
                            collider.Translate((-delta).RoundToFloor());
                        else
                            collider.Translate((-delta).RoundToCeil());

                        if (wasLandedOnSlope)
                            MoveAlongSlope(collider, lastSlope, stx_x, gravity, autoAdjustOnTheFloor);
                        else
                            collider.Translate((stx_x, 0));

                        MoveAlongSlope(collider, slope, dx, gravity, autoAdjustOnTheFloor);
                    }
                    else
                    {
                        if (wasLandedOnSlope)
                        {
                            if (delta.X > 0)
                                collider.Translate((-delta).RoundToFloor());
                            else
                                collider.Translate((-delta).RoundToCeil());

                            MoveAlongSlope(collider, lastSlope, dx, gravity, autoAdjustOnTheFloor);
                        }
                    }
                }
                else
                {
                    if (wasLandedOnSlope)
                    {
                        if (delta.X > 0)
                            collider.Translate((-delta).RoundToFloor());
                        else
                            collider.Translate((-delta).RoundToCeil());

                        MoveAlongSlope(collider, lastSlope, dx, gravity, autoAdjustOnTheFloor);
                    }
                }
            }
            else if (Engine.World.GetCollisionFlags(collider.DownCollider, collider.IgnoreSprites, CollisionFlags.NONE, collider.CheckCollisionWithWorld, collider.CheckCollisionWithSolidSprites).HasFlag(CollisionFlags.SLOPE))
            {
                collider.TryMoveContactFloor();
            }
        }
    }

    // Some controllers resolve the integer floor only after the lateral sweep.
    protected virtual bool ResolveFloorAfterHorizontalSweep => false;

    private void MoveX(SpriteCollider collider, Vector delta, bool gravity, bool wasLanded, bool autoAdjustOnTheFloor)
    {
        var dx = delta.X;

        if (delta.Y == 0 && collider == worldCollider && wasLanded && ResolveFloorAfterHorizontalSweep)
            MoveX(collider, dx, gravity, false, false);
        else if (collider.LandedOnSlope)
        {
            if (collider.LandedSlope.HCathetusSign == dx.Signal)
            {
                if (gravity)
                    MoveAlongSlope(collider, collider.LandedSlope, dx, gravity, autoAdjustOnTheFloor);
            }
            else
            {
                MoveAlongSlope(collider, collider.LandedSlope, dx, gravity, autoAdjustOnTheFloor);
            }
        }
        else
        {
            MoveX(collider, dx, gravity, true, autoAdjustOnTheFloor);
        }

        if (delta.Y >= 0)
        {
            if (TryGetSlopeMotion(collider, 0, out Vector supportMotion))
            {
                collider.Translate(supportMotion);
                return;
            }
            if (collider.Landed)
            {
                if (autoAdjustOnTheFloor)
                    collider.AdjustOnTheFloor();
            }
            else if (gravity && wasLanded)
                collider.TryMoveContactSlope(QUERY_MAX_DISTANCE * FixedSingle.HALF);
        }
    }

    private void MoveY(SpriteCollider collider, Vector delta)
    {
        var deltaY = delta.YVector;
        var previousBottom = collider.Box.Bottom;
        var lastUpCollider = collider.UpCollider;
        var lastDownCollider = collider.DownCollider;
        collider.Translate(deltaY);
        Vector requestedOrigin = collider.Box.Origin;

        if (deltaY.Y > 0 && collider.TryAlignToSolidSpriteSurface(previousBottom - STEP_SIZE, collider.Box.Bottom))
        {
            // Solid sprites can move by fractions of a pixel. Land on their
            // actual surface so later carry updates keep the same foot offset.
            OnVerticalCollision(collider, requestedOrigin, Direction.DOWN);
            return;
        }

        var union = deltaY.Y > 0 ? lastDownCollider | collider.DownCollider : lastUpCollider | collider.UpCollider;

        if (Engine.World.GetCollisionFlags(union, collider.IgnoreSprites, CollisionFlags.NONE, collider.CheckCollisionWithWorld, collider.CheckCollisionWithSolidSprites).CanBlockTheMove(deltaY.GetDirection()))
        {
            if (deltaY.Y > 0)
            {
                collider.Translate((-deltaY).RoundToFloor());
                collider.MoveContactFloor(deltaY.Y.Ceil());
                OnVerticalCollision(collider, requestedOrigin, Direction.DOWN);
            }
            else if (!DeferUpwardCollisionResolution(collider))
            {
                collider.Translate((-deltaY).RoundToCeil());
                collider.MoveContactSolid(deltaY, (-deltaY.Y).Ceil(), Direction.UP);
                OnVerticalCollision(collider, requestedOrigin, Direction.UP);
            }
        }
    }

    /// <summary>Called after a vertical sweep resolves contact; the collider may still precede the entity origin update.</summary>
    protected virtual void OnVerticalCollision(SpriteCollider collider, Vector requestedOrigin, Direction direction)
    {
    }

    /// <summary>Called after a horizontal sweep resolves a nonslope obstacle, before updating the entity origin.</summary>
    protected virtual void OnHorizontalCollision(SpriteCollider collider, Vector requestedOrigin, Direction direction)
    {
    }

    /// <summary>Allow an actor to resolve an upward world contact after its horizontal movement is also known.</summary>
    protected virtual bool DeferUpwardCollisionResolution(SpriteCollider collider)
    {
        return false;
    }

    /// <summary>Probe horizontal obstacles at the destination height during a downward move, before resolving its floor contact.</summary>
    protected virtual bool ResolveHorizontalAtDestinationHeight(SpriteCollider collider)
    {
        return false;
    }

    /// <summary>Resolves a controller-owned displacement through the shared collision
    /// solver. The returned displacement does not apply gravity or move the owner.</summary>
    protected Vector Move(SpriteCollider collider, Vector delta, bool gravity, bool autoAdjustOnTheFloor)
    {
        var lastBoxOrigin = collider.Box.Origin;
        bool wasLanded = collider.Landed;

        if (delta.Y > 0)
        {
            if (delta.X != 0)
            {
                if (ResolveHorizontalAtDestinationHeight(collider))
                {
                    // Preview only the side-contact height. Vertical displacement and floor
                    // correction still run once, at the resulting X, through MoveY below.
                    var y = collider.Box.Origin.Y;
                    collider.Translate(delta.YVector);
                    MoveX(collider, delta.X, gravity, false, false);
                    collider.Translate((0, y - collider.Box.Origin.Y));
                }
                else
                    MoveX(collider, delta, gravity, wasLanded, autoAdjustOnTheFloor);
            }

            MoveY(collider, delta);
        }
        else if (delta.Y < 0)
        {
            MoveY(collider, delta);

            if (delta.X != 0)
                MoveX(collider, delta, gravity, wasLanded, autoAdjustOnTheFloor);
        }
        else if (delta.X != 0)
        {
            MoveX(collider, delta, gravity, wasLanded, autoAdjustOnTheFloor);
        }

        return collider.Box.Origin - lastBoxOrigin;
    }

    protected virtual void OnBeforeMove(ref Vector origin)
    {
        BeforeMoveEvent?.Invoke(this);
    }

    protected virtual void OnMoveEvent(Vector lastOrigin, Vector origin)
    {
        MoveEvent?.Invoke(this);
    }

    public bool MoveContactFloor(FixedSingle maxDistance, CollisionFlags ignore = CollisionFlags.NONE, bool world = true, bool sprite = true)
    {
        bool worldContact = false;
        bool spriteContact = false;
        FixedSingle worldDelta = maxDistance;
        FixedSingle spriteDelta = maxDistance;

        if (world && CheckCollisionWithWorld)
        {
            var lastBox = CollisionBox;
            worldCollider.Box = lastBox;
            worldContact = worldCollider.MoveContactFloor(maxDistance, ignore);

            worldDelta = worldCollider.Box.Origin.Y - lastBox.Origin.Y;
        }

        if (sprite && CheckCollisionWithSolidSprites)
        {
            var lastBox = Hitbox;
            spriteCollider.ClearIgnoredSprites();
            spriteCollider.Box = lastBox;
            spriteContact = spriteCollider.MoveContactFloor(maxDistance, ignore);

            spriteDelta = spriteCollider.Box.Origin.Y - lastBox.Origin.Y;
        }

        FixedSingle delta = worldContact ? spriteContact ? FixedSingle.Min(worldDelta, spriteDelta) : worldDelta : spriteContact ? spriteDelta : 0;
        if (delta != 0)
            Origin += (0, delta);

        return worldContact || spriteContact;
    }

    public bool MoveContactFloor(CollisionFlags ignore = CollisionFlags.NONE, bool world = true, bool sprite = true)
    {
        return MoveContactFloor(QUERY_MAX_DISTANCE, ignore, world, sprite);
    }

    public bool TryMoveContactFloor(FixedSingle maxDistance, CollisionFlags ignore = CollisionFlags.NONE, bool world = true, bool sprite = true)
    {
        bool worldContact = false;
        bool spriteContact = false;
        FixedSingle worldDelta = maxDistance;
        FixedSingle spriteDelta = maxDistance;

        if (world && CheckCollisionWithWorld)
        {
            var lastBox = CollisionBox;
            worldCollider.Box = lastBox;
            worldContact = worldCollider.TryMoveContactFloor(maxDistance, ignore);

            worldDelta = worldCollider.Box.Origin.Y - lastBox.Origin.Y;
        }

        if (sprite && CheckCollisionWithSolidSprites)
        {
            var lastBox = Hitbox;
            spriteCollider.ClearIgnoredSprites();
            spriteCollider.Box = lastBox;
            spriteContact = spriteCollider.TryMoveContactFloor(maxDistance, ignore);

            spriteDelta = spriteCollider.Box.Origin.Y - lastBox.Origin.Y;
        }

        FixedSingle delta = worldContact ? spriteContact ? FixedSingle.Min(worldDelta, spriteDelta) : worldDelta : spriteContact ? spriteDelta : 0;
        if (delta != 0)
            Origin += (0, delta);

        return worldContact || spriteContact;
    }

    public bool TryMoveContactFloor(CollisionFlags ignore = CollisionFlags.NONE, bool world = true, bool sprite = true)
    {
        return TryMoveContactFloor(QUERY_MAX_DISTANCE * FixedSingle.HALF, ignore, world, sprite);
    }

    public bool AdjustOnTheFloor(FixedSingle maxDistance, CollisionFlags ignore = CollisionFlags.NONE, bool world = true, bool sprite = true)
    {
        bool worldContact = false;
        bool spriteContact = false;
        FixedSingle worldDelta = 0;
        FixedSingle spriteDelta = 0;

        if (world && CheckCollisionWithWorld)
        {
            var lastBox = CollisionBox;
            worldCollider.Box = lastBox;
            worldContact = worldCollider.AdjustOnTheFloor(maxDistance, ignore);

            worldDelta = worldCollider.Box.Origin.Y - lastBox.Origin.Y;
        }

        if (sprite && CheckCollisionWithSolidSprites)
        {
            var lastBox = Hitbox;
            spriteCollider.ClearIgnoredSprites();
            spriteCollider.Box = lastBox;
            spriteContact = spriteCollider.AdjustOnTheFloor(maxDistance, ignore);

            spriteDelta = spriteCollider.Box.Origin.Y - lastBox.Origin.Y;
        }

        FixedSingle delta = worldContact ? spriteContact ? FixedSingle.Max(worldDelta, spriteDelta) : worldDelta : spriteContact ? spriteDelta : 0;
        if (delta != 0)
            Origin += (0, delta);

        return worldContact || spriteContact;
    }

    public bool AdjustOnTheFloor(CollisionFlags ignore = CollisionFlags.NONE, bool world = true, bool sprite = true)
    {
        return AdjustOnTheFloor(QUERY_MAX_DISTANCE, ignore, world, sprite);
    }

    protected void Clamp(Box limitBox, ref Vector origin)
    {
        var delta = origin - Origin;

        var hitbox = Hitbox;
        var box = limitBox.RestrictIn(hitbox + delta);
        var newDelta = box.Origin - hitbox.Origin;

        if (delta != newDelta)
            origin += newDelta - delta;
    }

    /// <summary>Allows a movement controller to defer automatic support pushout for its current phase.</summary>
    protected virtual bool AutoAdjustOnTheFloorDuringPhysics => AutoAdjustOnTheFloor;

    private static bool CanCarryRider(Sprite rider, Box supportBeforeMove, Box? priorFeet = null)
    {
        if (!rider.CanBeCarriedWhenLanded || !rider.Alive || rider.MarkedToRemove ||
            rider.Static || rider.NoClip || !rider.CheckCollisionWithSolidSprites ||
            (!priorFeet.HasValue && rider.Velocity.Y < 0))
            return false;

        Box feet = priorFeet ?? rider.Hitbox.RoundOriginToFloor();
        return feet.Right > supportBeforeMove.Left && feet.Left < supportBeforeMove.Right &&
            (feet.Bottom - supportBeforeMove.Top).Abs <= STEP_SIZE;
    }

    // Controllers that resolve terrain themselves can still use the normal
    // rider collision pass, including exclusion of the moving support.
    protected void CarryRider(Sprite rider, Box supportBeforeMove, Vector delta) =>
        CarryRider(rider, supportBeforeMove, delta, null);

    // An actor running after player motion may have sampled contact before
    // the player walked or jumped. That earlier contact authorizes one last
    // transfer even on takeoff. Resolve it against live geometry.
    protected void CarryRider(Sprite rider, Box supportBeforeMove, Vector delta, Box? priorFeet)
    {
        if (rider != null && delta != Vector.NULL_VECTOR && CanCarryRider(rider, supportBeforeMove, priorFeet))
            rider.DoPhysics(this, delta);
    }

    private Vector DoPhysics(Sprite physicsParent, Vector delta)
    {
        if (Static)
            return Vector.NULL_VECTOR;

        Vector lastOrigin = Origin;
        Box supportBeforeMove = Hitbox.RoundOriginToFloor();

        if (!NoClip)
        {
            var gravity = Gravity;

            if (CheckCollisionWithWorld)
            {
                worldCollider.Box = CollisionBox;
                delta = Move(worldCollider, delta, gravity != 0, AutoAdjustOnTheFloorDuringPhysics);
            }

            if (CheckCollisionWithSolidSprites)
            {
                spriteCollider.ClearIgnoredSprites();

                if (physicsParent != null)
                    spriteCollider.IgnoreSprites.Add(physicsParent);

                spriteCollider.Box = Hitbox;
                delta = Move(spriteCollider, delta, gravity != 0, AutoAdjustOnTheFloorDuringPhysics);
            }
        }

        if (delta == Vector.NULL_VECTOR)
        {
            if (CheckCollisionWithWorld || CheckCollisionWithSolidSprites)
            {
                if (Landed && !BlockedUp && AutoAdjustOnTheFloorDuringPhysics)
                    AdjustOnTheFloor();
                //else
                //    TryMoveContactFloor();
            }

            return Vector.NULL_VECTOR;
        }

        var newOrigin = Origin + delta;

        if (!CanGoOutOfMapBounds)
            Clamp(Engine.World.ForegroundLayout.BoundingBox.ClipTop(-2 * BLOCK_SIZE).ClipBottom(-2 * BLOCK_SIZE), ref newOrigin);

        OnBeforeMove(ref newOrigin);
        Origin = newOrigin;

        if (lastOrigin != Origin)
            StartMoving();
        else if (moving)
            StopMoving();

        delta = Origin - lastOrigin;
        var deltaX = delta.X > 0 ? delta.X.Ceil() : delta.X.Floor();
        var deltaY = delta.Y > 0 ? delta.Y.Ceil() : delta.Y.Floor();

        if (CollisionData.IsSolidBlock())
        {
            if (deltaX < 0)
            {
                foreach (var sprite in touchingSpritesLeft)
                {
                    if (sprite != physicsParent && sprite.CanBePushedHorizontally)
                        sprite.DoPhysics(this, (deltaX, 0));
                }
            }
            else if (deltaX > 0)
            {
                foreach (var sprite in touchingSpritesRight)
                {
                    if (sprite != physicsParent && sprite.CanBePushedHorizontally)
                        sprite.DoPhysics(this, (deltaX, 0));
                }
            }

            if (deltaY > 0)
            {
                foreach (var sprite in touchingSpritesDown)
                {
                    if (sprite != physicsParent && sprite.CanBePushedVertically)
                        sprite.DoPhysics(this, (0, deltaY));
                }
            }

            if (delta != Vector.NULL_VECTOR)
            {
                foreach (var sprite in touchingSpritesUp)
                {
                    if (sprite != physicsParent && CanCarryRider(sprite, supportBeforeMove))
                    {
                        // Carry is a displacement, not a floor search or a change to the
                        // rider's jump velocity. A contact collected before its jump may
                        // already be stale when this platform reaches its physics phase.
                        sprite.DoPhysics(this, delta);
                    }
                }
            }
        }

        if (CheckCollisionWithWorld || CheckCollisionWithSolidSprites)
        {
            if (CheckCollisionWithWorld)
                worldCollider.Box = CollisionBox;

            if (CheckCollisionWithSolidSprites)
            {
                spriteCollider.ClearIgnoredSprites();
                spriteCollider.Box = Hitbox;
            }

            if (BlockedUp)
            {
                if (!WasBlockedUp)
                {
                    OnBlockedUp();
                    WasBlockedUp = true;
                }
            }
            else
            {
                WasBlockedUp = false;
            }

            if (BlockedLeft)
            {
                if (!lastBlockedLeft)
                {
                    OnBlockedLeft();
                    lastBlockedLeft = true;
                }
            }
            else
            {
                lastBlockedLeft = false;
            }

            if (BlockedRight)
            {
                if (!lastBlockedRight)
                {
                    OnBlockedRight();
                    lastBlockedRight = true;
                }
            }
            else
            {
                lastBlockedRight = false;
            }

            if (Landed)
            {
                if (!WasLanded)
                {
                    OnLanded();
                    WasLanded = true;
                }
            }
            else
            {
                WasLanded = false;
            }
        }

        if (delta != Vector.NULL_VECTOR)
            OnMoveEvent(lastOrigin, Origin);

        return delta;
    }

    public virtual FixedSingle GetGravity()
    {
        return Underwater ? UNDERWATER_GRAVITY : GRAVITY;
    }

    protected virtual FixedSingle GetTerminalDownwardSpeed()
    {
        return Underwater ? UNDERWATER_TERMINAL_DOWNWARD_SPEED : TERMINAL_DOWNWARD_SPEED;
    }

    protected virtual void OnBlockedRight()
    {
        BlockedRightEvent?.Invoke(this);
    }

    protected virtual void OnBlockedLeft()
    {
        BlockedLeftEvent?.Invoke(this);
    }

    protected virtual void OnBlockedUp()
    {
        BlockedUpEvent?.Invoke(this);
    }

    protected virtual void OnLanded()
    {
        LandedEvent?.Invoke(this);
    }

    // TODO : Implement call to this
    protected bool CollisionCheck(Sprite sprite)
    {
        return ShouldCollide(sprite) && sprite.ShouldCollide(this);
    }

    public Animation GetAnimation(int index)
    {
        return Animations[index];
    }

    public int GetAnimationIndexByName(string name)
    {
        Animation animation = GetAnimationByName(name);
        return animation != null ? animation.Index : -1;
    }

    public AnimationReference GetAnimationByName(string name)
    {
        return Animations[name];
    }

    public void SetCurrentAnimationByIndex(int index, int initialFrame = -1)
    {
        var lastAnimation = CurrentAnimation;

        var animation = Animations[index];
        CurrentAnimation = animation;

        if (animation == null)
            return;

        switch (initialFrame)
        {
            case -1: // current animation will continue from the current frame from the last animation
                initialFrame = lastAnimation != null ? lastAnimation.CurrentFrame : 0;
                break;

            case -2: // current animation will continue from the current frame from the current animation
                initialFrame = animation.CurrentFrame;
                break;

            default: // current animation will continue from the specified frame
                if (initialFrame < 0)
                    throw new ArgumentException($"Invalid negative initial frame '{initialFrame}'.");

                break;
        }

        animation.Start(initialFrame);
    }

    public void SetCurrentAnimationByName(string name, int initialFrame = -1)
    {
        var lastAnimation = CurrentAnimation;

        var animation = Animations[name];
        CurrentAnimation = animation;

        if (animation == null)
            return;

        switch (initialFrame)
        {
            case -1: // current animation will continue from the current frame from the last animation
                initialFrame = lastAnimation != null ? lastAnimation.CurrentFrame : 0;
                break;

            case -2: // current animation will continue from the current frame from the current animation
                initialFrame = animation.CurrentFrame;
                break;

            default: // current animation will continue from the specified frame
                if (initialFrame < 0)
                    throw new ArgumentException($"Invalid negative initial frame '{initialFrame}'.");

                break;
        }

        animation.Start(initialFrame);
    }

    public void SetAnimationsVisibility(string name, bool visible)
    {
        var animation = Animations[name];
        if (animation == null)
            return;

        animation.Visible = visible;
    }

    public void SetAnimationsVisibilityExclusively(string name, bool visible)
    {
        foreach (var animation in Animations)
            animation.Visible = animation.Name == name ? visible : !visible;
    }

    protected override bool OnPreThink()
    {
        if (!Engine.Paused)
        {
            touchingSpritesLeft.Clear();
            touchingSpritesRight.Clear();
            touchingSpritesUp.Clear();
            touchingSpritesDown.Clear();
        }

        return base.OnPreThink();
    }

    protected override void OnThink()
    {
    }

    protected virtual void OnPostRender()
    {
        InvisibleOnNextFrame = false;

        if (Blinking)
        {
            OnBlink(blinkFrameCounter);

            blinkFrameCounter++;

            if (blinkFrames > 0 && blinkFrameCounter >= blinkFrames)
            {
                Blinking = false;
                OnEndBlinking();
            }
        }

        if (Animating)
        {
            foreach (Animation animation in Animations)
                animation.NextFrame();
        }
    }

    /// <summary>Last integrated movement target before collision pushout, available to simulation adapters.</summary>
    public Vector RequestedPhysicsOrigin
    {
        get; private set;
    }

    /// <summary>Commits controller-owned motion that deliberately bypasses world
    /// collision, keeping the requested-origin diagnostics synchronized.</summary>
    protected void PlaceWithoutCollision(Vector origin)
    {
        Origin = RequestedPhysicsOrigin = origin;
    }

    protected virtual void DoPhysics()
    {
        RequestedPhysicsOrigin = Origin;
        if (Static)
            return;

        bool landed = false;
        bool blockedUp = false;
        bool blockedLeft = false;
        bool blockedRight = false;

        if (!NoClip)
        {
            if (CheckCollisionWithWorld || CheckCollisionWithSolidSprites)
            {
                landed = Landed;
                blockedUp = BlockedUp;
            }
        }

        Vector vel = !NoClip ? IntegratePhysicsVelocity(landed, blockedUp) + ExternalVelocity : Velocity;
        ExternalVelocity = Vector.NULL_VECTOR;
        RequestedPhysicsOrigin = Origin + vel;

        Vector delta = DoPhysics(null, vel);

        if (CheckCollisionWithWorld || CheckCollisionWithSolidSprites)
        {
            blockedLeft = BlockedLeft;
            blockedRight = BlockedRight;
        }

        // A controller can retain a speed while deliberately requesting no
        // displacement. Adjacency alone must not clear that stored speed.
        if (vel.X != 0 && ClearHorizontalVelocityOnBlockedMotion && delta.X.Abs < STEP_SIZE && delta.Y.Abs < STEP_SIZE && (blockedLeft && Velocity.X < 0 || blockedRight && Velocity.X > 0))
            Velocity = Velocity.YVector;
    }

    /// <summary>Whether subpixel motion blocked by a wall also clears the stored horizontal speed.</summary>
    protected virtual bool ClearHorizontalVelocityOnBlockedMotion => true;

    /// <summary>Updates stored velocity and returns this tick's requested motion before geometry resolution.</summary>
    protected virtual Vector IntegratePhysicsVelocity(bool landed, bool blockedUp) =>
        IntegrateGravityStep(landed, blockedUp, Gravity, NormalizeDownwardRemainder);

    protected Vector IntegrateGravityStep(bool landed, bool blockedUp, FixedSingle gravity, bool normalizeDownwardRemainder)
    {
        FixedSingle limit = gravity != 0 && !(landed && Velocity.Y < 0) ? TerminalDownwardSpeed : 0;
        var step = XSharp.Physics.VerticalPhysics.Step(Velocity.Y, gravity, limit, landed, blockedUp, normalizeDownwardRemainder);
        if (step.Updated)
        {
            Velocity = (Velocity.X, step.Velocity);
            LastVelocity = (Velocity.X, step.PreviousVelocity);
        }

        return Velocity;
    }

    protected override void OnPostThink()
    {
        base.OnPostThink();

        if (!Alive || MarkedToRemove || Engine.Paused && !Engine.IsInterfaceEntity(this))
            return;

        if (Invincible)
            AdvanceInvincibility();

        OnPostRender();
        if (Engine.EntityPhysicsEnabled(this)) DoPhysics();
    }

    internal int RemainingInvincibilityFrames => Invincible ? invincibilityFrames - invincibilityFrameCounter : 0;

    protected virtual void AdvanceInvincibility()
    {
        invincibilityFrameCounter++;
        if (invincibilityFrames > 0 && invincibilityFrameCounter >= invincibilityFrames)
            Invincible = false; // The setter dispatches OnEndInvincibility.
    }

    protected virtual void OnBlink(int frameCounter)
    {
        InvisibleOnNextFrame = frameCounter % 2 == 0;
    }

    protected virtual void OnEndInvincibility()
    {
    }

    protected virtual void OnEndBlinking()
    {
    }

    public virtual void Render(IRenderTarget target)
    {
        if (Engine.Editing)
        {
            Animation animation = null;
            if (InitialAnimationName is not null and not "")
                animation = Animations[InitialAnimationName];
            else if (InitialAnimationIndex >= 0 && InitialAnimationIndex < Animations.Count)
                animation = Animations[InitialAnimationIndex];
            else if (Animations.Count > 0)
                animation = Animations[0];

            if (animation != null)
                RenderAnimation(target, animation);
        }
        else if (Alive && (!MarkedToRemove || RetainSubmittedImage) && Visible && !InvisibleOnNextFrame)
        {
            if (MultiAnimation)
            {
                foreach (var animation in Animations)
                    RenderAnimation(target, animation);
            }
            else
            {
                var animation = CurrentAnimation;
                if (animation != null)
                    RenderAnimation(target, animation);
            }
        }
    }

    /// <summary>Presentation-only hook; replacing layers never advances simulation or animation.</summary>
    protected virtual void RenderAnimation(IRenderTarget target, Animation animation)
    {
        animation.Render(target);
    }

    internal void NotifyAnimationEnd(Animation animation)
    {
        OnAnimationEnd(animation);
    }

    protected virtual void OnAnimationEnd(Animation animation)
    {
        AnimationEndEvent?.Invoke(this, animation);
    }

    private void StartMoving()
    {
        if (moving)
            return;

        moving = true;
        OnStartMoving();
    }

    private void StopMoving()
    {
        if (!moving)
            return;

        moving = false;
        OnStopMoving();
    }

    protected virtual void OnStartMoving()
    {
        StartMovingEvent?.Invoke(this);
    }

    protected virtual void OnStopMoving()
    {
        StopMovingEvent?.Invoke(this);
    }

    protected virtual bool OnBreak()
    {
        return true;
    }

    protected virtual void OnBroke()
    {
        BrokeEvent?.Invoke(this);
    }

    public void Break()
    {
        if (Alive && !broke && !MarkedToRemove && breakable && OnBreak())
        {
            health = 0;
            broke = true;
            OnBroke();
            Kill();
        }
    }
    protected override void OnCleanup()
    {
        base.OnCleanup();

        CurrentAnimationIndex = -1;
        moving = false;
        invincible = false;
        invincibilityFrames = -1;
        invincibilityFrameCounter = 0;
        blinking = false;
        blinkFrames = -1;
        blinkFrameCounter = 0;
        NoClip = false;
        InvisibleOnNextFrame = false;
        FadingControl.Reset();
    }

    internal void OnDeviceReset()
    {
        palette = null;
        spriteSheet = null;

        foreach (var animation in Animations)
            animation.OnDeviceReset();
    }

    public void FaceToPosition(Vector pos)
    {
        var faceDirection = GetHorizontalDirection(pos);
        Direction = faceDirection;
    }

    public void FaceToEntity(Entity entity)
    {
        FaceToPosition(entity.Origin);
    }

    public void FaceToPlayer()
    {
        if (Engine.Player != null)
            FaceToEntity(Engine.Player);
    }

    public void FaceToScreenCenter()
    {
        FaceToPosition(Engine.Camera.Origin);
    }

    public void ResetExternalVelocity()
    {
        ExternalVelocity = Vector.NULL_VECTOR;
    }

    public void AddExternalVelocity(Vector velocity)
    {
        ExternalVelocity += velocity;
    }

    public void SubtractExternalVelocity(Vector velocity)
    {
        ExternalVelocity -= velocity;
    }

    // Appended to preserve existing legacy callback method ordinals.
    protected virtual bool NormalizeDownwardRemainder => true;

    /// <summary>Continues damage from an already accepted contact. X3's attached
    /// saber uses receiver HP bit40 (02:DE1C), which bypasses collision, reflection
    /// and the ordinary hurt timer, while retaining health/death notifications.</summary>
    internal void HurtAfterAcceptedContact(Sprite victim, FixedSingle damage)
    {
        if (damage > 0)
            ApplyHurt(victim, damage, false);
    }

    private void ApplyHurt(Sprite victim, FixedSingle damage, bool testReceiver)
    {
        if (!Alive || MarkedToRemove)
            return;

        // Accepted-contact continuations may bypass ordinary hurt timers, but
        // cannot bypass the player's explicitly enabled cheat protection.
        if (IsWorldGeometry || victim.IsWorldGeometry || victim.IgnoreDamage)
            return;

        if (!victim.Alive || victim.broke || victim.MarkedToRemove || victim.health <= 0)
            return;

        if (!testReceiver || victim.OnTakeDamage(this, ref damage))
        {
            FixedSingle h = victim.health;
            h -= damage;

            if (h < 0)
                h = 0;

            victim.SetCurrentHealth(h);
            victim.OnTakeDamagePost(this, damage);

            OnHurt(victim, damage);

            if (victim.health == 0)
                victim.Break();
        }
    }

}

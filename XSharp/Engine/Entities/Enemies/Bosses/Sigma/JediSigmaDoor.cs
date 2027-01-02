using XSharp.Engine.Collision;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Enemies.Bosses.Sigma;

public enum JediSigmaDoorState
{
    OPEN,
    CLOSING,
    CLOSED
}

public class JediSigmaDoor : Sprite, IFSMEntity<JediSigmaDoorState>, IPlayerControlSource
{
    #region StaticFields
    public static readonly Box HITBOX = ((0, 0), (-32, -11), (32, 11));
    #endregion

    #region Precache
    [Precache]
    internal static void Precache()
    {
        var spriteSheet = Engine.CreateSpriteSheet("JediSigmaDoor", true, true);
        spriteSheet.CurrentTexture = Engine.CreateImageTextureFromEmbeddedResource("Sprites.Objects.Jedi Sigma Door.png");

        var sequence = spriteSheet.AddFrameSquence("Open");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(0, -3, 0, 32, 64, 16, 1, true);

        sequence = spriteSheet.AddFrameSquence("Closing");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(0, -3, 0, 32, 64, 16, 30);
        sequence.AddFrame(0, -3, 0, 0, 64, 16, 16);

        sequence = spriteSheet.AddFrameSquence("Closed");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(0, -3, 0, 16, 64, 16, 1, true);

        spriteSheet.ReleaseCurrentTexture();
    }
    #endregion

    internal EntityReference<JediSigma> sigma;

    public JediSigma Sigma => sigma;

    public JediSigmaDoorState State
    {
        get => GetState<JediSigmaDoorState>();
        set => SetState(value);
    }

    public JediSigmaDoor()
    {
    }

    protected override void OnCreate()
    {
        base.OnCreate();

        SpriteSheetName = "JediSigmaDoor";
        KillOnOffscreen = false;

        SetAnimationNames("Open", "Closing", "Closed");

        SetupStateArray<JediSigmaDoorState>();
        RegisterState(JediSigmaDoorState.OPEN, OnStartOpen, OnOpen, null, "Open");
        RegisterState(JediSigmaDoorState.CLOSING, OnStartClosing, OnClosing, null, "Closing");
        RegisterState(JediSigmaDoorState.CLOSED, OnStartClosed, "Closed");
    }

    [XSharp.Serialization.NamedSnapshotOnly] private bool crossing;
    [XSharp.Serialization.NamedSnapshotOnly] private int sealDelay;
    [XSharp.Serialization.NamedSnapshotOnly] private byte approach;
    [XSharp.Serialization.NamedSnapshotOnly] private FixedSingle stride;

    internal void BeginCrossing()
    {
        crossing = true;
        sealDelay = -1;
    }

    // $88:C404 waits with player action $18. The camera owns the
    // vertical scroll. Keep the player above the gap until both inner
    // cells have become solid, regardless of the starting camera Y.
    private void OnOpen(EntityState state, long frameCounter)
    {
        if (!crossing || Engine.Camera.Top.Floor() != Engine.CameraConstraintsOrigin.Y.Floor()) return;
        if (sealDelay < 0)
            sealDelay = 30;
        else if (--sealDelay == 0)
            Close();
    }

    private bool MapHatch => Engine.CurrentGame == Content.OriginalGame.X1 && Engine.CurrentStage == 12;

    private void Seal(int first, int last)
    {
        if (!MapHatch) return;
        foreach (int i in new[] { first, last })
            Engine.World.ForegroundLayout.SetMapLocal(Origin + (16 * i - 32, -7) + Consts.WORLD_OFFSET,
                Engine.ResolveLevelMap("ForegroundTilemap", 0x22 + i));
    }

    public bool ControlsPlayer(Player player) => approach != 0 && Engine.Player == player;

    // $81:930E, action $3A. A stationary fall, a separate direction
    // choice, then integer distance tests before each 8.8 stride.
    public PlayerControlFrame AdvancePlayerControl(Player player)
    {
        switch (approach)
        {
            case 1:
                approach = player.HasFloorContact ? (byte)4 : (byte)2;
                return new(default, default, approach == 4 ? PlayerState.STAND : PlayerState.FALL, true);
            case 2:
                if (player.HasFloorContact)
                {
                    approach = 4;
                    return new(default, default, PlayerState.STAND);
                }
                var fall = new Vector(0, player.Velocity.Y + FixedSingle.FromSubpixels(64));
                return new(fall, fall, PlayerState.FALL, AnimationStart: -1);
            case 4:
                stride = FixedSingle.FromSubpixels(player.Origin.X.Floor() < Engine.Camera.Left.Floor() + 48 ? 376 : -376);
                player.Direction = stride < 0 ? Direction.LEFT : Direction.RIGHT;
                approach = 6;
                return new((stride, 0), default, PlayerState.WALK);
            default:
                if (System.Math.Abs(player.Origin.X.Floor() - Engine.Camera.Left.Floor() - 48) >= 2)
                    return new((stride, 0), (stride, 0), PlayerState.WALK, AnimationStart: -1);
                approach = 0;
                Sigma.OnPlayerWalkingEnd();
                return new(default, default, PlayerState.STAND);
        }
    }

    public void Close()
    {
        if (State is not JediSigmaDoorState.CLOSING and not JediSigmaDoorState.CLOSED)
            State = JediSigmaDoorState.CLOSING;
    }

    private void OnStartOpen(EntityState state, EntityState lastState)
    {
        CollisionData = CollisionData.NONE;
    }

    private void OnStartClosing(EntityState state, EntityState lastState)
    {
        Seal(0, 3);
        CollisionData = CollisionData.NONE;
    }

    private void OnClosing(EntityState state, long frameCounter)
    {
        if (frameCounter >= 15)
            State = JediSigmaDoorState.CLOSED;
    }

    private void OnStartClosed(EntityState state, EntityState lastState)
    {
        Seal(1, 2);
        CollisionData = MapHatch ? CollisionData.NONE : CollisionData.SOLID;
        if (!crossing) return;
        crossing = false;
        Sigma.OnDoorClosed();
        BeginApproach();
    }

    internal void BeginApproach() => approach = 1;

    public override FixedSingle GetGravity()
    {
        return 0;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();

        crossing = false;
        approach = 0;
        Visible = !MapHatch;
        State = JediSigmaDoorState.OPEN;
    }
}
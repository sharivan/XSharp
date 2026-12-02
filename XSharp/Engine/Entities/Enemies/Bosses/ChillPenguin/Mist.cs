using XSharp.Engine.Content;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using static XSharp.Engine.Consts;

namespace XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin;

[NativeSoundGame(OriginalGame.X1)]
internal class Mist : HUD.HUD
{
    #region Precache
    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheNativeSoundContext(OriginalGame.X1);
        Engine.PrecacheSound("Enemy Sound (05)", @"X1\68 - MMX - Enemy Sound (05).wav");

        var spriteSheet = Engine.CreateSpriteSheet("Mist", true, true);

        spriteSheet.CurrentTexture = Engine.CreateImageTextureFromEmbeddedResource("Sprites.Effects.Mist.png");

        var sequence = spriteSheet.AddFrameSquence("Mist");
        sequence.OriginOffset = Vector.NULL_VECTOR;
        sequence.Hitbox = (Vector.NULL_VECTOR, Vector.NULL_VECTOR, (SCENE_SIZE, SCENE_SIZE));
        sequence.AddFrame(0, 0, 0, 0, 256, 256, 1, true);

        spriteSheet.ReleaseCurrentTexture();
    }
    #endregion

    public FixedSingle Speed
    {
        get;
        set;
    } = 2;

    public Direction MistDirection
    {
        get;
        set;
    } = Direction.RIGHT;

    public bool StartPlaying
    {
        get;
        set;
    } = false;

    public bool Playing => Visible;

    public Mist()
    {
        SpriteSheetName = "Mist";

        SetAnimationNames("Mist");
    }

    protected override Box GetHitbox()
    {
        return (0, 0, 2 * SCENE_SIZE, 2 * SCENE_SIZE);
    }

    private void ResetOffset()
    {
        Offset = (MistDirection == Direction.RIGHT ? -SCENE_SIZE : 0, -SCENE_SIZE);
    }

    private bool nativeSnowSound;

    private void PlaySnowSound()
    {
        // $87:EFF6..F02D: one centered request at the start of the 120-update storm.
        // The native $73 program is finite; do not repeat its captured PCM.
        nativeSnowSound = Engine.PlayNativeSound(OriginalGame.X1, 0x73,
            "Chill Penguin snowstorm", GetType().FullName, channelIndex: 5);
        if (!nativeSnowSound)
            Engine.PlaySound(5, "Enemy Sound (05)", 1.2, 0.128);
    }

    private void FinishSnowSoundLoop()
    {
        // The original controller does not issue a sound-stop command on expiry.
        if (!nativeSnowSound)
            Engine.ClearSoundLoopPoint(5, "Enemy Sound (05)", true);
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();

        Visible = false;
        ResetOffset();
        if (StartPlaying)
            Play();
    }

    protected override void OnPostThink()
    {
        if (!Visible)
            return;

        Offset += (MistDirection == Direction.RIGHT ? Speed : -Speed, Speed);
        if (Offset.Y >= 0)
            ResetOffset();

        base.OnPostThink();
    }

    protected override bool OnCreateAnimation(string frameSequenceName, ref Vector offset, ref int repeatX, ref int repeatY, ref int initialFrame, ref bool startVisible, ref bool startOn)
    {
        switch (frameSequenceName)
        {
            case "Mist":
                startOn = true;
                startVisible = true;
                repeatX = 2;
                repeatY = 2;
                break;

            default:
                return false;
        }

        return base.OnCreateAnimation(frameSequenceName, ref offset, ref repeatX, ref repeatY, ref initialFrame, ref startVisible, ref startOn);
    }

    public void Play()
    {
        if (!Visible)
        {
            Visible = true;
            PlaySnowSound();
            ResetOffset();
        }
    }

    public void Stop()
    {
        if (Visible)
        {
            Visible = false;
            FinishSnowSoundLoop();
        }
    }
}

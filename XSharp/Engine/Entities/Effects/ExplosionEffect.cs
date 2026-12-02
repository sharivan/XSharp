using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

public enum ExplosionEffectSound
{
    NONE = 0,
    ENEMY_DIE_1 = 1,
    ENEMY_DIE_2 = 2,
    ENEMY_DIE_3 = 3,
    ENEMY_DIE_4 = 4
}

internal class ExplosionEffect : SpriteEffect
{
    public XSharp.Engine.Content.OriginalGame? NativeSoundGame
    {
        get; set;
    }
    /// <summary>X1 actor 4A checks $82:806E before its own initialization cue.
    /// Opt in for this deferred helper; immediate shared explosions already own their sound.</summary>
    public bool UseX1NativeSoundBounds
    {
        get; set;
    }

    internal static bool InsideX1SoundBounds(Vector origin, Vector camera)
    {
        return unchecked((ushort) (origin.X.Floor() - camera.X.Floor() + 64)) < 384 &&
               unchecked((ushort) (origin.Y.Floor() - camera.Y.Floor() + 64)) < 352;
    }
    #region Precache
    [Precache]
    new internal static void Precache()
    {
        var spriteSheet = Engine.CreateSpriteSheet("Explosion", true, true);
        spriteSheet.CurrentTexture = Engine.CreateImageTextureFromEmbeddedResource("Sprites.Effects.Explosion.png");

        var sequence = spriteSheet.AddFrameSquence("Explosion");
        sequence.AddFrame(0, 0, 38, 48, 1, false, OriginPosition.CENTER);
        sequence.AddFrame(38, 0, 38, 48, 2, false, OriginPosition.CENTER);
        sequence.AddFrame(0, 0, 38, 48, 3, false, OriginPosition.CENTER);
        sequence.AddFrame(76, 0, 38, 48, 3, false, OriginPosition.CENTER);
        sequence.AddFrame(114, 0, 38, 48, 3, false, OriginPosition.CENTER);
        sequence.AddFrame(0, 48, 38, 48, 3, false, OriginPosition.CENTER);
        sequence.AddFrame(38, 48, 38, 48, 3, false, OriginPosition.CENTER);
        sequence.AddFrame(76, 48, 38, 48, 2, false, OriginPosition.CENTER);
        sequence.AddFrame(114, 48, 38, 48, 2, false, OriginPosition.CENTER);

        spriteSheet.ReleaseCurrentTexture();
    }
    #endregion

    public ExplosionEffectSound EffectSound
    {
        get;
        set;
    } = ExplosionEffectSound.ENEMY_DIE_1;

    public int SoundChannel
    {
        get;
        set;
    } = 2;

    public ExplosionEffect()
    {
        SpriteSheetName = "Explosion";

        SetAnimationNames("Explosion");
    }

    protected override void OnCreate()
    {
        base.OnCreate();

        Layer = 1;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();

        if (UseX1NativeSoundBounds && NativeSoundGame == XSharp.Engine.Content.OriginalGame.X1 &&
            Engine.Camera is { } camera && !InsideX1SoundBounds(Origin, camera.LeftTop))
            return;

        if (EffectSound == ExplosionEffectSound.ENEMY_DIE_1 &&
            (NativeSoundGame.HasValue || Engine.CommonAudio.SourceGame.HasValue || Engine.CommonAudio.Explosion != null) &&
            Engine.PlayCommonSound(XSharp.Engine.Players.CommonAudioAction.EnemyExplosion, NativeSoundGame ?? Engine.CurrentGame,
                "Enemy explosion", GetType().FullName))
            return;

        switch (EffectSound)
        {
            case ExplosionEffectSound.ENEMY_DIE_1:
                Engine.PlaySound(SoundChannel, "Enemy Die (1)");
                break;

            case ExplosionEffectSound.ENEMY_DIE_2:
                Engine.PlaySound(SoundChannel, "Enemy Die (2)");
                break;

            case ExplosionEffectSound.ENEMY_DIE_3:
                Engine.PlaySound(SoundChannel, "Enemy Die (3)");
                break;

            case ExplosionEffectSound.ENEMY_DIE_4:
                Engine.PlaySound(SoundChannel, "Enemy Die (4)");
                break;
        }
    }

    protected override void OnAnimationEnd(Animation animation)
    {
        base.OnAnimationEnd(animation);
        KillOnNextFrame();
    }
}

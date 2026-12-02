using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X1;

/// <summary>Original generic small-object 02 explosion: assembly 08, script 05,
/// common graphics 0A at tile 128 and palette 1C. Native frame pivots must not be recentered.</summary>
public sealed class ArmorSoldierExplosion : OriginalAnimatedEnemy
{
    public ArmorSoldierExplosion()
    {
    }
    public static EnemyDefinition Data
    {
        get;
    } = new(typeof(ArmorSoldierExplosion),
        new(EnemyMotion.Stationary, Health: 1, Damage: 0), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    public bool PlayExplosionSound
    {
        get; set;
    }
    private bool soundAlreadyRequested, nativeSoundPlayed;
    internal void SetPreparedSound(bool played)
    {
        soundAlreadyRequested = true;
        nativeSoundPlayed = played;
    }
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }

    protected override void InitializeOriginalControl()
    {
        Health = 1;
        ContactDamage = 0;
        Invincible = true;
        HitResponse = HitResponse.IGNORE;
        Direction = DefaultDirection;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        SetOriginalAnimation(5);
        if (PlayExplosionSound && !nativeSoundPlayed && (soundAlreadyRequested || !Engine.PlayCommonSound(XSharp.Engine.Players.CommonAudioAction.EnemyExplosion, SoundGame, "Armor Soldier final explosion", GetType().FullName)))
            Engine.PlaySound(2, "Enemy Die (1)");
    }
    protected override void ThinkOriginalControl()
    {
        AdvanceOriginalAnimation();
        if ((OriginalAnimation.Flags & 128) != 0)
            Kill();
    }
}

using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X1;

/// <summary>Functional patrol with original walking animation, frame-entry footstep and mechanical breakup cues.
/// The native multi-hit component/debris sequence and movement/contact services remain adapters.</summary>
public sealed class MoleBorer : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(MoleBorer), new(EnemyMotion.Patrol, EnemyAttack.None, EnemyDefense.FrontalShield, Health: 16, Damage: 4, Speed: 0.75, Range: 256, Period: 90, Active: 32, JumpSpeed: 4, ShotSpeed: 3), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    private NativeSpriteAnimation walking = new();
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SetAnimationNames("Idle", "Move", "Attack", "Original");
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        walking = new();
        var data = Data.Art.OriginalAnimation;
        walking.Set(data.Table, 0, data.Read);
        SyncWalking();
    }
    protected override void UpdateController()
    {
        base.UpdateController();
        if (Landed && Velocity.X != 0)
        {
            bool newFrame = walking.Remaining == 1;
            var data = Data.Art.OriginalAnimation;
            walking.Advance(data.Table & 0xFF0000, data.Read);
            // $83:C036..C049 consumes bit 7 of the newly read frame byte,
            // then queues only for frame 3. Holding that pose must stay silent.
            if (newFrame && walking.Frame == 3)
                PlayNativeSound(0x42, "Mole Borer footstep");
        }
        SyncWalking();
    }
    private void SyncWalking()
    {
        SetCurrentAnimationByName("Original", walking.Frame);
        Animating = false;
    }
    protected override void OnExplode()
    {
        // $83:BFBC is mechanical component breakup, not a generic 23 explosion.
        bool played = PlayNativeSound(0x21, "Mole Borer mechanical breakup");
        if (Engine.Entities.Count < Consts.MAX_ENTITIES)
            Engine.SpawnExplosion(Origin, played ? ExplosionEffectSound.NONE : ExplosionEffectSound.ENEMY_DIE_3);
    }
}

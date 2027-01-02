using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Enemies.X2;

/// <summary>X2 USA $02:CB3A..CC83. Timed gas ($30) and continuous fire ($6A).</summary>
public sealed class GasPipe : OriginalAnimatedEnemy, IX2LegacyPlacement
{
    void ISerializableListener.OnDeserialized(Serializer serializer) =>
        IX2LegacyPlacement.Restore(this, serializer, GetConfigurationValue<object?>, SetConfigurationValue<object>);

    public static EnemyDefinition Data { get; } = new(typeof(GasPipe), new(EnemyMotion.Stationary, Defense: EnemyDefense.Armored, Health: 1, Damage: 2, Speed: 0), nativeAnimation: true)
    {
        PlacementParameters = (source, origin) => new
        {
            Origin = origin,
            StartsRight = (source & 0x40) != 0,
            FlippedVertically = (source & 0x80) != 0
        }
    };

    public override EnemyDefinition Definition => Data;
    // $02:CB85 checks the Morgun tail and $02:CBFA checks X. Neither
    // dispatches the weapon scan, including while the flame is active.
    public override bool OwnsWeaponCollisionPass => true;
    [field: NamedSnapshotOnly]
    public bool StartsRight { get; set; }
    [field: NamedSnapshotOnly]
    public bool FlippedVertically { get; set; }
    public bool ContinuousFire
    {
        get => GetConfigurationValue(nameof(ContinuousFire), false);
        internal set => SetConfigurationValue(nameof(ContinuousFire), value);
    }
    private byte mode, timer;
    [NamedSnapshotOnly] private bool releasing;
    [NamedSnapshotOnly] private bool presented;

    internal bool Releasing => releasing;
    internal bool Presented => presented;
    internal byte Remaining => timer;
    internal string ActionName => mode switch
    {
        0 => "Waiting",
        2 => "Emitting",
        4 => "Igniting",
        6 => "Burning",
        8 => "Closing",
        _ => throw new InvalidOperationException("Unexpected gas pipe action.")
    };
    internal NativeSpriteAnimation PipeAnimation => OriginalAnimation;

    private X2ActorDispatcher? CameraDispatcher => SpawnOnNear && SpawnOnCameraColumn &&
        Engine.UseOriginalObjectSlots && Engine.CurrentGame == OriginalGame.X2
        ? Engine.Entities.OfType<X2ActorDispatcher>().FirstOrDefault(d =>
            d.Alive && !d.MarkedToRemove && d.LinkedEnemyPriority(this) != 0)
        : null;

    protected override bool AutomaticallyRetireOffscreen => CameraDispatcher == null;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }

    protected override void InitializeOriginalControl()
    {
        // $02:CC28 loads fire directly, bypassing gas, Morgun and cooldown.
        mode = ContinuousFire ? (byte) 6 : (byte) 0;
        timer = ContinuousFire ? (byte) 0 : (byte) 30;
        releasing = presented = false;
        Invincible = true;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = ContinuousFire ? 4 : 0;
        Visible = ContinuousFire;
        Direction = StartsRight ? Direction.RIGHT : Direction.LEFT;
        UpsideDown = FlippedVertically;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        SetOriginalAnimation(ContinuousFire ? 1 : 0);
    }
    public void Ignite()
    {
        if (mode != 2)
            return;
        PlayNativeSound(0x5F, "Gas Pipe ignition"); // $02CB9D.
        mode = 4; // Initialization runs on the following tick, just like changing $33 inside the emitting branch.
    }
    protected override void ThinkOriginalControl()
    {
        var dispatcher = CameraDispatcher;
        if (dispatcher != null)
        {
            // $02:CB3A returns after setup. $02:CB51 can select release
            // without running the action, even if the camera moves back.
            if (FrameCounter == 0)
                return;
            if (releasing)
            {
                RetireForProximity();
                return;
            }
            var scroll = Engine.Camera.EventScroll;
            if (KillOnOffscreen && X2ActorCulling.IsOutsideCamera(Origin.X.Floor(), Origin.Y.Floor(),
                    scroll.X.Floor(), scroll.Y.Floor()))
            {
                releasing = true;
                Visible = false;
                ContactDamage = 0;
                return;
            }
        }

        bool fire = mode is 4 or 6 or 8;
        switch (mode)
        {
            case 0:
                Visible = false;
                ContactDamage = 0;
                if (--timer == 0)
                {
                    timer = 240;
                    mode = 2;
                    SetOriginalAnimation(0);
                }
                break;
            case 2:
                if (--timer == 0)
                {
                    mode = 0;
                    timer = 120;
                    Visible = false;
                    return;
                }
                // $08:D7E3 tests the prior presentation, including on hidden updates.
                if (dispatcher == null
                    ? Engine.Entities.OfType<Morgun>().Any(m => m.ControllerAge >= 2 && m.HasFlameContact(Hitbox))
                    : presented && dispatcher.GasReachesFlame(this))
                    Ignite();
                // $02:CBA7 advances on phase zero even outside the draw window.
                long counter = dispatcher == null ? Engine.FrameCounter : dispatcher.CurrentLogicCounter;
                Visible = (counter & 3) == 0;
                if (Visible)
                    AdvanceOriginalAnimation();
                break;
            case 4:
                timer = 90;
                mode = 6;
                ContactDamage = 2;
                Visible = true;
                SetOriginalAnimation(1);
                break;
            case 6:
                AdvanceOriginalAnimation();
                if (OriginalAnimation.ConsumeEventFlags() != 0)
                    PlayNativeSound(0x38, "Gas Pipe flame pulse"); // $02CBE9 -> $02CC7D clears $0F after use.
                if (!ContinuousFire && --timer == 0)
                {
                    SetOriginalAnimation(2);
                    mode = 8;
                }
                break;
            case 8:
                AdvanceOriginalAnimation();
                if ((OriginalAnimation.Flags & 128) != 0)
                {
                    mode = 0;
                    timer = 120;
                    ContactDamage = 0;
                    Visible = false;
                }
                break;
        }

        // $02:CBC2 requests presentation even on the terminal closing
        // update. Only $00:D859 rewrites the retained low bit of +$0E.
        if (dispatcher != null && (fire || Visible))
        {
            var scroll = Engine.Camera.EventScroll;
            Visible = presented = X2ActorCulling.IsInsideDrawWindow(Origin.X.Floor(), Origin.Y.Floor(),
                scroll.X.Floor(), scroll.Y.Floor());
        }
    }
    protected override Box GetHitbox()
    {
        var data = Definition.Art.OriginalAnimation;
        if (data is null)
            return Definition.Hitbox;
        // $02:CBCC installs the fire box on burn initialization, one tick after ignition.
        int pointer = mode is 6 or 8 ? 0x06CDDD : 0x06CDD8;
        int x = (sbyte) data.Read(pointer, true), y = (sbyte) data.Read(pointer + 1, true);
        int w = data.Read(pointer + 2, true), h = data.Read(pointer + 3, true);
        return new(x - w, y - h, w * 2, h * 2);
    }
}

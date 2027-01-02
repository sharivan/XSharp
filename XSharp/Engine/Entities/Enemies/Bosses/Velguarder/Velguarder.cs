using System;
using XSharp.Engine.Entities.Enemies.Bosses.Sigma;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Enemies.Bosses.Velguarder;

public class Velguarder : SigmaRoomBoss
{
    protected override ReadOnlySpan<byte> Resistance =>
        [1, 2, 3, 3, 32, 2, 2, 1, 1, 1, 1, 1, 1, 1, 3, 1, 2, 0, 2, 2, 2, 2, 2, 4, 1, 1, 1, 127, 1, 1];

    private enum Action { Arrival, Howl, Leap, Recover, Fire, Ice, Stagger, Defeat, Falling, Burst }
    private Action action;
    private int timer;
    private Vector speed;
    internal EntityReference<JediSigma> Handler { get; set; }
    protected override bool ControlsDefeatEffects => true;

    [Precache]
    new internal static void Precache()
    {
        FortressBoss.PrecacheFortressMusic();
        var sheet = Engine.CreateSpriteSheet("Velguarder", true, true);
        sheet.CurrentTexture = Engine.CreateImageTextureFromEmbeddedResource("Sprites.Enemies.Bosses.X1.Velguarder.png");
        sheet.CurrentPalette = Engine.PrecachePalette("Velguarder", [
            Color.Transparent, new(40,32,48,255), new(96,40,184,255), new(136,72,216,255),
            new(160,160,176,255), new(224,224,240,255), new(168,120,224,255), new(80,80,96,255),
            new(232,176,96,255), new(176,104,40,255), new(248,224,144,255), new(144,16,8,255),
            new(88,192,112,255), new(136,224,240,255), new(48,136,64,255), new(192,64,8,255),
            new(88,112,192,255), new(112,168,216,255), new(240,136,16,255), new(248,248,248,255),
            new(0,0,0,255)
        ]);
        var frame = sheet.AddFrameSquence("Body");
        frame.AddFrame(17,15,4,5,50,31,1);
        frame.AddFrame(31,11,65,11,64,25,1);
        frame.AddFrame(24,20,146,2,52,37,1);
        frame.AddFrame(25,16,215,7,51,32,1);
        frame.AddFrame(25,15,284,8,50,29,1);
        frame.AddFrame(21,14,17,46,48,30,1);
        frame.AddFrame(22,16,9,94,45,32,1);
        var fire = sheet.AddFrameSquence("Fire");
        fire.AddFrame(7,7,278,49,15,15,3,true);
        fire.AddFrame(8,7,277,68,16,14,3);
        fire.AddFrame(8,7,277,87,16,14,3);
        var ice = sheet.AddFrameSquence("Ice");
        ice.AddFrame(8,8,277,109,16,16,3);
        ice.AddFrame(7,7,278,129,14,14,3,true);
        ice.AddFrame(8,8,277,148,16,16,3);
        sheet.ReleaseCurrentTexture();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        PaletteName = SpriteSheetName = "Velguarder";
        SetAnimationNames("Body");
        InitialAnimationName = "Body";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        LockPlayerOnDefeat = false;
        InvincibilityFrames = 24;
        Direction = Direction.LEFT;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        CanGoOutOfMapBounds = true;
        Animating = false;
        action = Action.Arrival;
        timer = 0;
    }

    public override FixedSingle GetGravity() => 0;
    protected override Box GetHitbox() => new(-17, -16, 34, 32);
    protected override void DoPhysics() { }

    internal void BeginHowl()
    {
        action = Action.Howl;
        timer = 81;
        SetCurrentAnimationByName("Body", 6);
    }

    protected override void OnPlayBossBattleOST()
    {
        if (Consts.ENABLE_OST && !Engine.PlayNativeMusic(Content.OriginalGame.X1, 0x1E))
            Engine.PlayBossBatleOST();
    }

    protected override void OnStartBattle()
    {
        base.OnStartBattle();
        ContactDamage = 6;
        Leap();
    }

    private void Leap()
    {
        FaceToPlayer();
        action = Action.Leap;
        speed = (6 * Direction.GetHorizontalSignal(), FixedSingle.FromSubpixels(-0x550));
        SetCurrentAnimationByName("Body", 1);
    }

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        bool stagger = attacker is INativeWeaponAttack { NativeWeaponIndex: 2 or 3 } && Health > 0;
        InvincibilityFrames = stagger ? 34 : 24;
        base.OnDamaged(attacker, damage);
        if (!stagger) return;
        action = Action.Stagger;
        timer = 34;
        speed = (-Direction.GetHorizontalSignal(), FixedSingle.FromSubpixels(-0x3D5));
        SetCurrentAnimationByName("Body", 5);
    }

    protected override void OnDying()
    {
        HoldForTransition();
        action = Action.Defeat;
        timer = 33;
        SetCurrentAnimationByName("Body", 5);
    }

    private bool MoveArc()
    {
        speed += (0, FixedSingle.FromSubpixels(64));
        Origin += speed;
        if (Origin.X < 17 || Origin.X > 239)
        {
            Origin = (Origin.X < 17 ? 17 : 239, Origin.Y);
            speed = (0, speed.Y);
        }
        Velocity = speed;
        if (Origin.Y < 192 || speed.Y < 0) return false;
        Origin = (Origin.X, 192);
        Velocity = speed = Vector.NULL_VECTOR;
        return true;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (HealthFilling) return;
        switch (action)
        {
            case Action.Howl:
                if (--timer == 0) StartHealthFilling();
                break;
            case Action.Leap:
                SetCurrentAnimationByName("Body", speed.Y < -2 ? 2 : speed.Y < 2 ? 3 : 4);
                if (!MoveArc()) break;
                action = Action.Recover;
                timer = 14;
                SetCurrentAnimationByName("Body", 0);
                break;
            case Action.Stagger:
                MoveArc();
                if (--timer > 0) break;
                action = Action.Recover;
                timer = 1;
                break;
            case Action.Recover:
                if (--timer > 0) break;
                FaceToPlayer();
                int roll = Engine.RNG.NextValue(16);
                if (roll < ((Engine.Player.Origin.X - Origin.X).Abs < 80 ? 10 : 4)) Leap();
                else
                {
                    action = roll < 12 ? Action.Ice : Action.Fire;
                    timer = 48;
                    SetCurrentAnimationByName("Body", action == Action.Ice ? 6 : 5);
                }
                break;
            case Action.Ice:
            case Action.Fire:
                int sign = Direction.GetHorizontalSignal();
                bool ice = action == Action.Ice;
                if (timer <= 36 && timer > 12 && timer % (ice ? 6 : 2) == 0)
                    Launch("Velguarder", ice ? "Ice" : "Fire", Origin + (sign * 18, -6),
                        sign * 768, ice ? (timer - 36) * 48 : (timer - 30) * 12, 0, 59, 4, 6, "Velguarder");
                if (--timer == 0) Leap();
                break;
            case Action.Defeat:
                if (--timer > 0) break;
                speed = (FixedSingle.FromSubpixels(Engine.Player.Origin.X < Origin.X ? 640 : -640),
                    FixedSingle.FromSubpixels(-1152));
                action = Action.Falling;
                break;
            case Action.Falling:
                if (!MoveArc()) break;
                Visible = false;
                action = Action.Burst;
                timer = 79;
                Engine.CreateExplosionEffect(Origin);
                break;
            case Action.Burst:
                if (--timer > 0) break;
                Handler?.Target?.ResumeAfterVelguarder();
                Kill();
                break;
        }
    }
}

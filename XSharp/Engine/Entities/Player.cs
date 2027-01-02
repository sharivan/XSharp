using System;

using XSharp.Engine.Collision;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Physics;

using static XSharp.Engine.Consts;

namespace XSharp.Engine.Entities;

public enum PlayerState
{
    NONE = -1,
    SPAWN = 0,
    SPAWN_END = 1,
    STAND = 2,
    PRE_WALK = 3,
    WALK = 4,
    JUMP = 5,
    GOING_UP = 6,
    FALL = 7,
    LAND = 8,
    PRE_DASH = 9,
    DASH = 10,
    POST_DASH = 11,
    WALL_SLIDE = 12,
    WALL_JUMP = 13,
    PRE_LADDER_CLIMB = 14,
    LADDER = 15,
    TOP_LADDER_CLIMB = 16,
    TOP_LADDER_DESCEND = 17,
    TAKING_DAMAGE = 18,
    DYING = 19,
    VICTORY = 20,
    PRE_TELEPORTING = 21,
    TELEPORTING = 22,
    HEART_HOLD = 23,
    DOOR_HOLD = 24,
    BOSS_HOLD = 25,
    RIDE_ARMOR = 26,
    CAPSULE_WAIT_REQUEST = 27,
    CAPSULE_AIR_WAIT = 28,
    CAPSULE_WAIT = 29,
    CAPSULE_CELEBRATION_REQUEST = 30,
    CAPSULE_CELEBRATION = 31
}

// TODO : This class needs a huge refactor
public partial class Player : Sprite, IFSMEntity<PlayerState>
{
    #region StaticFields
    internal const string X1BusterPalette = "X1 Buster Player";
    public static readonly Color[] PALETTE =
    [
        Color.Transparent, // 0
        new Color(224, 224, 224, 255), // 1
        new Color(232, 224, 64, 255), // 2
        new Color(240, 64, 16, 255), // 3
        new Color(120, 216, 240, 255), // 4
        new Color(80, 160, 240, 255), // 5
        new Color(24, 88, 176, 255), // 6
        new Color(0, 128, 248, 255), // 7
        new Color(0, 64, 240, 255), // 8
        new Color(32, 48, 128, 255), // 9
        new Color(248, 176, 128, 255), // 10
        new Color(184, 96, 72, 255), // 11
        new Color(128, 64, 32, 255), // 12
        new Color(240, 240, 240, 255), // 13
        new Color(152, 152, 152, 255), // 14
        new Color(24, 24, 24, 255), // 15
        Color.Transparent, // 16
        new Color(248, 248, 248, 255), // 17
        new Color(240, 248, 248, 255), // 18
        new Color(232, 248, 248, 255), // 19
        new Color(224, 248, 248, 255), // 20
        new Color(216, 248, 248, 255), // 21
        new Color(208, 248, 248, 255), // 22
        new Color(200, 248, 248, 255), // 23
        new Color(192, 248, 248, 255), // 24
        new Color(184, 248, 248, 255), // 25
        new Color(176, 248, 248, 255), // 26
        new Color(168, 248, 248, 255), // 27
        new Color(160, 248, 248, 255), // 28
        new Color(152, 248, 248, 255), // 29
        new Color(144, 248, 248, 255), // 30
        new Color(136, 248, 248, 255) // 31
    ];
    #endregion

    #region Precache
    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheSound("X Regular Shot", @"X1\01 - MMX - X Regular Shot.wav");
        // The standalone X1 host mounts the native bank without legacy X2 audio.
        const string legacySemi = @"X2\X Semi Charged Shot.wav";
        if (Engine.SoundAssetExists(legacySemi))
            Engine.PrecacheSound("X Semi Charged Shot", legacySemi);
        else
            Engine.PrecacheSoundFromManifest("X Semi Charged Shot", @"Native/X1/Sfx/Common/manifest.json", 4);
        Engine.PrecacheSound("X Charge Shot", @"X1\02 - MMX - X Charge Shot.wav");
        Engine.PrecacheSound("X Charge", @"X1\04 - MMX - X Charge.wav");
        Engine.PrecacheSound("X Dash", @"X1\07 - MMX - X Dash.wav");
        Engine.PrecacheSound("X Jump", @"X1\08 - MMX - X Jump.wav");
        Engine.PrecacheSound("X Land", @"X1\09 - MMX - X Land.wav");
        Engine.PrecacheSound("X Fade In", @"X1\17 - MMX - X Fade In.wav");
        Engine.PrecacheSound("X Hurt", @"X1\10 - MMX - X Hurt.wav");
        Engine.PrecacheSound("X Die", @"X1\11 - MMX - X Die.wav");
        Engine.PrecacheSound("X Upgrade Complete", @"X1\16 - MMX - X Upgrade Complete.wav");
        Engine.PrecacheSound("X Fade Out", @"X1\18 - MMX - X Fade Out.wav");
        Engine.PrecacheSound("X Life Gain", @"X1\12 - MMX - X Life Gain.wav");
        Engine.PrecacheSound("X Extra Life", @"X1\13 - MMX - X Extra Life.wav");
        Engine.PrecacheSound("X Sub Tank-Heart Powerup", @"X1\14 - MMX - X Sub Tank-Heart Powerup.wav");

        var palette = Engine.PrecachePalette("x1NormalPalette", PALETTE);
        // Keep the shared atlas indices. X1 OBJ 1 repeats $739C in
        // slots 1 and 13 and uses $4210 in slot 14.
        var x1 = (Color[])PALETTE.Clone();
        x1[13] = x1[1];
        x1[14] = new Color(128, 128, 128, 255);
        Engine.PrecachePalette(X1BusterPalette, x1);
        var spriteSheet = Engine.CreateSpriteSheet("X", true, true);

        spriteSheet.CurrentTexture = Engine.CreateImageTextureFromEmbeddedResource("Sprites.X.X[small].png");
        spriteSheet.CurrentPalette = palette;
        AddPlayerSequences(spriteSheet);
        if (Engine.AssetExistsForPrecache("Capsules/X3/ArmorCapsulePalettesX3.json"))
            XSharp.Engine.Players.X3CapsulePalettes.Precache(Engine);
        Engine.PrecachePlayerArmorGraphics(spriteSheet, palette);
        Engine.PrecachePlayerTechniquesForEntity();
        // Keep the shared frame numbers. In X1 the discharge crossing
        // the body is a separate object, even over the bright silhouette.
        var bright = spriteSheet.AddFrameSquence("X1BrightRecoil");
        bright.AddFrame(17, 25, 578, 149, 32, 28);
        bright.AddFrame(17, -3, 727, 177, 32, 20);
        var white = new Color[PALETTE.Length];
        white[1] = x1[1];
        Engine.PrecachePalette(X1HurtPulse.WhitePalette, white);
        var pulse = new Color[PALETTE.Length];
        pulse[2] = x1[2];
        pulse[13] = x1[13];
        Engine.PrecachePalette(X1HurtPulse.SparkPalette, pulse);
        // In the middle band the discharge shares white ink with the
        // gloves, while the eye uses the other white. Isolate this band.
        var sparks = spriteSheet.AddFrameSquence("X1RecoilBands");
        sparks.AddFrame(16, 15, 692, 159, 29, 34);
        sparks.AddFrame(-1, 15, 709, 159, 8, 34);
        // The fourth spark extends two columns beyond the body crop.
        sparks.AddFrame(18, 15, 768, 159, 31, 34);
        var yellow = new Color[PALETTE.Length];
        yellow[2] = x1[2];
        Engine.PrecachePalette(X1HurtPulse.OutlinePalette, yellow);
        var core = (Color[])yellow.Clone();
        core[1] = x1[1];
        Engine.PrecachePalette(X1HurtPulse.CorePalette, core);
        // X2 OBJ 1 uses $7BDE for the discharge, including the
        // center of the third image, instead of X1's $739C.
        var x2Pulse = (Color[])pulse.Clone();
        x2Pulse[13] = PALETTE[13];
        Engine.PrecachePalette(X2RecoilSpark.SparkPalette, x2Pulse);
        var x2Core = (Color[])core.Clone();
        x2Core[1] = PALETTE[13];
        Engine.PrecachePalette(X2RecoilSpark.CorePalette, x2Core);
        spriteSheet.ReleaseCurrentTexture();
    }

    internal static void AddPlayerSequences(SpriteSheet spriteSheet)
    {
        var sequence = spriteSheet.AddFrameSquence("Spawn");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(-4, 17, 5, 15, 8, 48);

        sequence = spriteSheet.AddFrameSquence("SpawnEnd");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(-4, 17, 5, 15, 8, 48);
        sequence.AddFrame(3, -2, 19, 34, 22, 29, 2);
        sequence.AddFrame(8, 11, 46, 21, 30, 42);
        sequence.AddFrame(8, 8, 84, 24, 30, 39);
        sequence.AddFrame(8, 5, 120, 27, 30, 36);
        sequence.AddFrame(8, 3, 156, 28, 30, 35);
        sequence.AddFrame(8, 1, 191, 31, 30, 32, 3);

        sequence = spriteSheet.AddFrameSquence("Stand");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(8, 3, 226, 29, 30, 34, 80, true);
        sequence.AddFrame(8, 3, 261, 29, 30, 34, 4);
        sequence.AddFrame(8, 3, 295, 29, 30, 34, 8);
        sequence.AddFrame(8, 3, 261, 29, 30, 34, 4);
        sequence.AddFrame(8, 3, 226, 29, 30, 34, 48);
        sequence.AddFrame(8, 3, 261, 29, 30, 34, 4);
        sequence.AddFrame(8, 3, 295, 29, 30, 34, 4);
        sequence.AddFrame(8, 3, 261, 29, 30, 34, 4);
        sequence.AddFrame(8, 3, 226, 29, 30, 34, 4);
        sequence.AddFrame(8, 3, 261, 29, 30, 34, 4);
        sequence.AddFrame(8, 3, 295, 29, 30, 34, 4);
        sequence.AddFrame(8, 3, 261, 29, 30, 34, 4);

        sequence = spriteSheet.AddFrameSquence("Tired");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(8, 4, 166, 331, 30, 35, 10, true);
        sequence.AddFrame(8, 3, 198, 332, 30, 34, 10);
        sequence.AddFrame(8, 2, 230, 333, 30, 33, 10);
        sequence.AddFrame(8, 3, 198, 332, 30, 34, 10);
        sequence.AddFrame(8, 4, 166, 331, 30, 35, 10);
        sequence.AddFrame(8, 3, 198, 332, 30, 34, 10);
        sequence.AddFrame(8, 2, 230, 333, 30, 33, 10);
        sequence.AddFrame(8, 3, 198, 332, 30, 34, 10);
        sequence.AddFrame(8, 4, 166, 331, 30, 35, 10);
        sequence.AddFrame(8, 3, 262, 332, 30, 34, 2);
        sequence.AddFrame(8, 3, 294, 332, 30, 34, 6);
        sequence.AddFrame(8, 3, 262, 332, 30, 34, 2);
        sequence.AddFrame(8, 2, 230, 333, 30, 33, 10);
        sequence.AddFrame(8, 3, 198, 332, 30, 34, 10);

        // The motion and firing cells below use the original OBJ pivots.
        // AddFrame offsets are relative to the current hitbox top left.
        sequence = spriteSheet.AddFrameSquence("Shooting");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(10, 3, 365, 29, 30, 34, 4);
        sequence.AddFrame(10, 3, 402, 29, 29, 34, 12, true);

        sequence = spriteSheet.AddFrameSquence("PreWalking");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(8, 3, 5, 67, 30, 34, 5);

        sequence = spriteSheet.AddFrameSquence("Walking");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(-1, 3, 50, 67, 20, 34, 1, true);
        sequence.AddFrame(2, 4, 75, 67, 23, 35, 2);
        sequence.AddFrame(6, 3, 105, 68, 32, 34, 3);
        sequence.AddFrame(8, 2, 145, 68, 34, 33, 3);
        sequence.AddFrame(4, 2, 190, 68, 26, 33, 3);
        sequence.AddFrame(1, 3, 222, 67, 22, 34, 2);
        sequence.AddFrame(3, 4, 248, 67, 25, 35, 2);
        sequence.AddFrame(4, 3, 280, 67, 30, 34, 3);
        sequence.AddFrame(7, 2, 318, 68, 34, 33, 3);
        sequence.AddFrame(5, 2, 359, 68, 29, 33, 3);
        sequence.AddFrame(-1, 3, 50, 67, 20, 34);

        sequence = spriteSheet.AddFrameSquence("ShootWalking");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(-1, 3, 41, 107, 29, 34, 1, true);
        sequence.AddFrame(2, 4, 76, 107, 32, 35, 2);
        sequence.AddFrame(5, 3, 115, 108, 35, 34, 3);
        sequence.AddFrame(8, 2, 159, 108, 38, 33, 3);
        sequence.AddFrame(4, 2, 204, 108, 34, 33, 3);
        sequence.AddFrame(1, 3, 246, 107, 31, 34, 2);
        sequence.AddFrame(3, 4, 284, 107, 33, 35, 2);
        sequence.AddFrame(5, 2, 326, 107, 35, 34, 3);
        sequence.AddFrame(7, 2, 369, 108, 37, 33, 3);
        sequence.AddFrame(5, 2, 413, 108, 35, 33, 3);
        sequence.AddFrame(-1, 3, 41, 107, 29, 34);

        sequence = spriteSheet.AddFrameSquence("Jumping");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(-1, 4, 6, 148, 25, 37, 3);
        sequence.AddFrame(-5, 5, 37, 148, 15, 41);

        sequence = spriteSheet.AddFrameSquence("ShootJumping");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(-1, 4, 201, 148, 29, 37, 3);
        sequence.AddFrame(-5, 5, 240, 148, 24, 41);

        sequence = spriteSheet.AddFrameSquence("GoingUp");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(-1, 8, 56, 146, 19, 46, 1, true);

        sequence = spriteSheet.AddFrameSquence("ShootGoingUp");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(-1, 8, 271, 146, 27, 46, 1, true);

        sequence = spriteSheet.AddFrameSquence("Falling");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(2, 4, 80, 150, 23, 41, 4);
        sequence.AddFrame(5, 3, 108, 150, 27, 42, 1, true);

        sequence = spriteSheet.AddFrameSquence("ShootFalling");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(2, 4, 304, 150, 31, 41, 4);
        sequence.AddFrame(2, 3, 341, 150, 31, 42, 1, true);

        sequence = spriteSheet.AddFrameSquence("Landing");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(1, 2, 139, 151, 24, 38, 2);
        sequence.AddFrame(8, 1, 166, 153, 30, 32, 2);

        sequence = spriteSheet.AddFrameSquence("ShootLanding");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(1, 2, 378, 151, 30, 38, 2);
        sequence.AddFrame(8, 1, 413, 153, 36, 32, 2);

        sequence = spriteSheet.AddFrameSquence("PreDashing");
        sequence.OriginOffset = -DASHING_HITBOX.Origin - DASHING_HITBOX.Mins;
        sequence.Hitbox = DASHING_HITBOX;
        sequence.AddFrame(4, 12, 4, 335, 28, 31, 3);

        sequence = spriteSheet.AddFrameSquence("ShootPreDashing");
        sequence.OriginOffset = -DASHING_HITBOX.Origin - DASHING_HITBOX.Mins;
        sequence.Hitbox = DASHING_HITBOX;
        sequence.AddFrame(4, 12, 76, 335, 37, 31, 3);

        sequence = spriteSheet.AddFrameSquence("Dashing");
        sequence.OriginOffset = -DASHING_HITBOX.Origin - DASHING_HITBOX.Mins;
        sequence.Hitbox = DASHING_HITBOX;
        sequence.AddFrame(9, 6, 34, 341, 38, 26, 1, true);

        sequence = spriteSheet.AddFrameSquence("ShootDashing");
        sequence.OriginOffset = -DASHING_HITBOX.Origin - DASHING_HITBOX.Mins;
        sequence.Hitbox = DASHING_HITBOX;
        sequence.AddFrame(9, 6, 115, 341, 48, 26, 1, true);

        sequence = spriteSheet.AddFrameSquence("PostDashing");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(4, 0, 4, 335, 28, 31, 8);

        sequence = spriteSheet.AddFrameSquence("ShootPostDashing");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(4, 0, 76, 335, 37, 31, 8);

        sequence = spriteSheet.AddFrameSquence("WallSliding");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(4, 5, 5, 197, 25, 42, 5);
        sequence.AddFrame(8, 7, 33, 196, 27, 43, 6);
        sequence.AddFrame(8, 6, 64, 196, 28, 42, 1, true);

        sequence = spriteSheet.AddFrameSquence("ShootWallSliding");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(4, 2, 158, 200, 31, 39, 5);
        sequence.AddFrame(13, 7, 201, 196, 32, 43, 6);
        sequence.AddFrame(12, 6, 240, 196, 32, 42, 1, true);

        sequence = spriteSheet.AddFrameSquence("WallJumping");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(7, 2, 95, 199, 30, 39, 3);
        sequence.AddFrame(5, 10, 128, 195, 27, 44);

        sequence = spriteSheet.AddFrameSquence("ShootWallJumping");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(7, 1, 276, 200, 31, 38, 3);
        sequence.AddFrame(5, 5, 315, 200, 32, 39);

        sequence = spriteSheet.AddFrameSquence("PreLadderClimbing");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(3, 4, 7, 267, 21, 36, 8);

        sequence = spriteSheet.AddFrameSquence("LadderMoving");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(2, 10, 111, 261, 18, 49, 8, true);
        sequence.AddFrame(4, 5, 84, 266, 20, 40, 3);
        sequence.AddFrame(5, 6, 60, 266, 20, 40, 3);
        sequence.AddFrame(5, 14, 36, 261, 18, 49, 8);
        sequence.AddFrame(5, 6, 60, 266, 20, 40, 3);
        sequence.AddFrame(4, 5, 84, 266, 20, 40, 3);

        sequence = spriteSheet.AddFrameSquence("ShootLadder");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(6, 10, 137, 261, 26, 48, 16, true);

        sequence = spriteSheet.AddFrameSquence("TopLadderClimbing");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.AddFrame(5, -11, 169, 281, 21, 32, 4);
        sequence.AddFrame(2, -4, 195, 274, 18, 34, 4);

        sequence = spriteSheet.AddFrameSquence("TopLadderDescending");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(2, -4, 195, 274, 18, 34, 4);
        sequence.AddFrame(5, -11, 169, 281, 21, 32, 4);

        sequence = spriteSheet.AddFrameSquence("TakingDamage");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(6, 1, 478, 157, 26, 36, 4);
        sequence.AddFrame(10, -1, 509, 159, 29, 34, 1);
        sequence.AddFrame(10, -1, 543, 159, 29, 34, 1);
        sequence.AddFrame(11, 9, 578, 149, 32, 48, 2);
        sequence.AddFrame(10, 1, 616, 159, 31, 34, 2);
        sequence.AddFrame(11, 11, 654, 149, 32, 48, 2);
        sequence.AddFrame(10, 1, 692, 159, 29, 34, 2);
        sequence.AddFrame(11, 11, 727, 149, 32, 48, 2);
        sequence.AddFrame(10, -1, 770, 159, 29, 34, 1);
        sequence.AddFrame(10, 1, 804, 158, 29, 35, 1);
        sequence.AddFrame(10, -1, 509, 159, 29, 34, 8);
        sequence.AddFrame(6, 1, 478, 157, 26, 36, 2);

        sequence = spriteSheet.AddFrameSquence("Dying");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(6, 1, 478, 157, 26, 36, 30);

        sequence = spriteSheet.AddFrameSquence("Victory");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(7, 14, 221, 256, 28, 45, 10);
        sequence.AddFrame(7, 14, 259, 256, 29, 45, 1);
        sequence.AddFrame(7, 17, 297, 253, 34, 48, 2);
        sequence.AddFrame(7, 14, 335, 256, 29, 45, 2);
        sequence.AddFrame(7, 14, 373, 256, 31, 45, 3);
        sequence.AddFrame(7, 14, 221, 256, 28, 45, 40);

        sequence = spriteSheet.AddFrameSquence("PreTeleporting");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(8, 1, 191, 31, 30, 32, 3);
        sequence.AddFrame(8, 4, 156, 28, 30, 35);
        sequence.AddFrame(8, 5, 120, 27, 30, 36);
        sequence.AddFrame(8, 8, 84, 24, 30, 39);
        sequence.AddFrame(8, 11, 46, 21, 30, 42);
        sequence.AddFrame(3, -3, 19, 34, 22, 29, 2);
        sequence.AddFrame(-4, 32, 5, 15, 8, 48);

        sequence = spriteSheet.AddFrameSquence("DyingExplosion");
        sequence.AddFrame(396, 344, 6, 6, 8, false, OriginPosition.CENTER);
        sequence.AddFrame(406, 343, 8, 8, 8, false, OriginPosition.CENTER);
        sequence.AddFrame(417, 342, 9, 9, 8, false, OriginPosition.CENTER);
        sequence.AddFrame(429, 341, 11, 11, 8, true, OriginPosition.CENTER);
        sequence.AddFrame(443, 339, 15, 15, 8, false, OriginPosition.CENTER);

        // The open mouth in X3 wait script $87 is image $63. Keep it
        // separate from Stand so the ordinary blink cycle stays intact.
        sequence = spriteSheet.AddFrameSquence("X3Talking");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(8, 3, 330, 29, 30, 34);
        // OBJ $20 covers only the mouth on the unhelmeted idle face.
        sequence.AddFrame(8 - 19, 3 - 12, 330 + 19, 29 + 12, 2, 2);

        sequence = spriteSheet.AddFrameSquence("Stagger");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(6, 3, 478, 157, 26, 36);
        sequence.AddFrame(10, 0, 509, 159, 29, 34);
        // X1 images $4B and $4C share the fallen body, two pixels apart.
        sequence.OriginOffset = Vector.NULL_VECTOR;
        sequence.AddFrame(19, 8, 416, 277, 35, 24);
        sequence.AddFrame(19, 10, 416, 277, 35, 24);
    }
    #endregion

    private readonly Keys[] keyBuffer = new Keys[KEY_BUFFER_COUNT];
    protected bool death;

    // Action holds reuse the outgoing row. Keep the original animation
    // matrix, including its spare index, for existing snapshots.
    private readonly AnimationReference[,] animations = new AnimationReference[(int)PlayerState.HEART_HOLD + 1, 3];

    private long frameCounter = 0;

    private bool jumping;
    private int jumpingFrames;
    [XSharp.Serialization.NamedSnapshotOnly] private bool vehicleLaunchBeforeInput;
    private bool immediateWalkingJump;

    // $3F:CF03 advances on launch, excluding the prepared jump update.
    private int JumpScriptAge => jumpingFrames - (immediateWalkingJump ? 0 : 1);
    private bool X3JumpScript => Physics is MegaManX3PhysicsProfile && jumping && NormalJumping;
    private bool dashReleased;
    private bool teleporting;

    private FixedSingle baseHSpeed = Consts.WALKING_SPEED;
    private long lastMovingFrame = 0;
    private int landingFramesRemaining;
    private bool initializeWalkingAfterTransition;
    // A blocked turn or completed landing leaves a stationary walking request before initialization.
    private bool idleWallTurnPending;
    private int dashFrameCounter;
    [XSharp.Serialization.NamedSnapshotOnly]
    private byte x1DashDustCount;
    [XSharp.Serialization.NamedSnapshotOnly]
    private byte x3DashDustCount;

    internal bool UsesX1MovementEffects => Physics is StrictMegaManXPhysicsProfile &&
        Engine.CurrentGame == Content.OriginalGame.X1 && Engine.UseOriginalObjectSlots;

    internal bool UsesX3MovementFlashes => Engine.UseOriginalObjectSlots && X3WallSlideDust.Supports(this);

    // Keep the original field name for X1 snapshots. Both controllers latch
    // the supporting probe before the boots can break the contacted tile.
    [XSharp.Serialization.NamedSnapshotOnly]
    private int x1WallKickOffset;

    internal int WallKickFlashOffset() => WallJumping ? x1WallKickOffset : WallProbeOffset(Direction);

    // X1 $84:9A24 and X3 $04:CA7F both test bottom, center, top. X3
    // includes material $33. The offset tables are $86:BACF and $06:B3B1.
    private int WallProbeOffset(Direction side) => WallProbe(side, 14, Physics is MegaManX3PhysicsProfile ? 0x33 : 0x34).Offset;

    private (CollisionData Material, int Offset) WallProbe(Direction side, int reach, int firstSolid = 0x34)
    {
        if (SolidWallJumpSide != Direction.NONE)
            return default;
        // The probe already indexes the original 16-pixel cell grid.
        // WORLD_OFFSET is only needed when asking for a world-space box.
        var point = PixelOrigin;
        var layout = Engine.World.ForegroundLayout;
        int x = (point.X.Floor() + (side == Direction.LEFT ? -reach : reach)) >> 4;
        int y = point.Y.Floor();
        foreach (int offset in (System.ReadOnlySpan<int>)[8, -1, -18])
        {
            var tile = layout.GetMapAtCell((y + offset) >> 4, x);
            if (tile == null || (int)tile.CollisionData < firstSolid || (int)tile.CollisionData > 0x3F)
                continue;
            if (tile.CollisionData == CollisionData.UNCLIMBABLE_SOLID ||
                offset == 8 && tile.CollisionData == CollisionData.BREAKABLE)
                return default;
            return (tile.CollisionData, offset == 8 ? 18 : offset == -1 ? 0 : -16);
        }
        return default;
    }

    [XSharp.Serialization.NotSerializable]
    private bool skipX1SpikeKickMotion;

    private bool RequestX1SpikeRecoil(Direction wall)
    {
        // X1 Rev 1 $81:858B checks clearance, then $84:9A24 uses the
        // $86:A552 descriptor's half-width 7 plus 8. This can reach $3E
        // from beyond the ordinary side mask even with no horizontal input.
        if (Physics is not StrictMegaManXPhysicsProfile || !Falling || WallJumping ||
            !CheckCollisionWithWorld || PressingLeft || PressingRight ||
            WallProbe(wall, 15).Material != CollisionData.NON_LETHAL_SPIKE)
            return false;

        // $81:9686 requests $0E/00 only. Keep the old facing, velocity
        // and position until the recoil initializer loads the impulse.
        var incoming = Velocity;
        DoHurtAnimation();
        pendingFrozenRecoil = Velocity;
        Velocity = incoming;
        skipX1SpikeKickMotion = true;
        return true;
    }

    // $81:9C15..9C6F checks both points below the previous player origin.
    // Mud and water suppress dust without consuming one of the six emissions.
    private void EmitX1DashDust()
    {
        if (x1DashDustCount >= 6 || !X1FourTickBoundary || Underwater)
            return;
        // $81:9C4D calls $84:90A0 on integer coordinates in the tile grid.
        var point = PixelOrigin;
        var layout = Engine.World.ForegroundLayout;
        int x = point.X.Floor() >> 4;
        int y = point.Y.Floor();
        if (layout.GetMapAtCell((y + 34) >> 4, x)?.CollisionData == CollisionData.MUD ||
            layout.GetMapAtCell((y + 16) >> 4, x)?.CollisionData == CollisionData.MUD)
            return;
        if (Engine.StartDashSmokeEffect(this) is not null)
            x1DashDustCount++;
    }
    private bool spawning;
    [XSharp.Serialization.NotSerializable]
    private bool importedLandingTick;
    private byte spawnCollisionUpdatesRemaining;

    private bool LatchTeleportContact => Physics is StrictMegaManXPhysicsProfile ||
        Physics is MegaManX2PhysicsProfile or MegaManX3PhysicsProfile && SpawnCollisionDelay != 0;

    /// <summary>Checkpoint telDwn countdown for the next descent. A custom spawn can leave it at zero.</summary>
    public byte SpawnCollisionDelay
    {
        get; set;
    }
    private int wallJumpFrameCounter;
    private int wallSlideFrameCounter;
    // Keep the serialized field name used by earlier X1 saves.
    private byte x1WallDustPhase = 0;
    [XSharp.Serialization.NamedSnapshotOnly] private bool whirlpoolContact;
    public void GrantWhirlpoolJump() => whirlpoolContact = true;
    private byte x3LogicPhase;
    private byte x3TaskPhase;

    /// <summary>$09CB advances with the task scan, independently of $09CC.</summary>
    public byte X3TaskCounter => unchecked((byte)(Engine.FrameCounter + x3TaskPhase));

    internal void AlignX3TaskClock(byte counter) =>
        x3TaskPhase = unchecked((byte)(counter - Engine.FrameCounter));

    /// <summary>X3's $09CC gameplay counter relative to the imported scene.</summary>
    public byte X3LogicCounter => unchecked((byte)(Engine.FrameCounter + x3LogicPhase));

    internal void AlignX3LogicClock(byte counter) =>
        x3LogicPhase = unchecked((byte)(counter - Engine.FrameCounter));

    /// <summary>X1's $0B9C logic clock, including the imported replay phase.</summary>
    public byte X1LogicCounter => x1IntroExitClock ?? unchecked((byte)(Engine.FrameCounter + x1WallDustPhase));
    public int X1LogicPhase => X1LogicCounter & 3;
    internal bool X1FourTickBoundary => X1LogicPhase == 0;
    public int X1EightTickPhase => X1LogicCounter & 7;
    public bool X1EightTickBoundary => X1EightTickPhase == 0;

    internal void AlignX1LogicClock(byte counter) =>
        x1WallDustPhase = unchecked((byte)(counter - Engine.FrameCounter));

    private PlayerState state = PlayerState.NONE;
    private Direction stateDirection;

    private enum TopLadderDescentPhase
    {
        NONE, INITIALIZE, START_ANIMATION, ANIMATING, FINISH
    }
    private TopLadderDescentPhase topLadderDescentPhase;
    private enum TopLadderClimbPhase
    {
        NONE, INITIALIZE, MOVE, START_ANIMATION, ANIMATING, FINISH
    }
    private TopLadderClimbPhase topLadderClimbPhase;
    private int topLadderClimbMoveFrames;
    private enum LadderMountPhase
    {
        NONE, INITIALIZE, ANIMATING, FINISH, INITIALIZE_LADDER
    }
    private LadderMountPhase ladderMountPhase;
    private int ladderMountFrames;
    private Vector pendingLadderMountOrigin;
    [XSharp.Serialization.NotSerializable]
    private bool allowLadderMountAfterMotion;
    internal int shots;
    private int shotFrameCounter;
    private bool charging;
    private int chargingFrameCounter;
    private int chargingFrameCounter2;
    internal bool shootingCharged;

    /// <summary>A semi-charged or stronger buster shot still belongs to this player.</summary>
    public bool ChargedBusterActive => shootingCharged;

    private bool spawnSoundPlayed;

    private EntityReference<SpriteEffect> dashSparkEffect = null;
    private EntityReference<ChargingEffect> chargingEffect = null;

    internal SpriteEffect DashSparkEffect => dashSparkEffect;

    internal ChargingEffect ChargingEffect => chargingEffect;

    public bool CanWallJump => HasWallJumpHeadroom() && GetWallJumpDir() != Direction.NONE;

    public bool CrossingBossDoor
    {
        get;
        private set;
    }

    public bool ScriptedWalking
    {
        get;
        private set;
    }

    private bool ScriptedWalkingLeft
    {
        get;
        set;
    }

    public Vector ScriptedWalkingDestination
    {
        get;
        private set;
    }

    public Action ScriptedWalkingEnd
    {
        get;
        private set;
    }

    public bool CanGoOutOfCameraBounds
    {
        get;
        set;
    } = false;

    public PlayerState State
    {
        get => state;
        set => SetState(value);
    }

    public PlayerState ForcedState
    {
        get;
        set
        {
            field = value;
            SetState(field, 0);
        }
    } = PlayerState.NONE;

    public PlayerState ForcedStateException
    {
        get;
        set;
    } = PlayerState.NONE;

    private long firingPoseRequestFrame = -1;

    // Enemies reacting to a new shot must not treat a held firing pose
    // as another request on each of its subsequent updates.
    public bool FiringPoseRequestedThisFrame => firingPoseRequestFrame == Engine.FrameCounter;

    public bool Shooting
    {
        get;
        private set
        {
            field = value;
            if (value) firingPoseRequestFrame = Engine.FrameCounter;
        }
    }

    // State is the active action. Movement predicates also describe
    // the pose retained while a native action hold owns X.
    public bool Dashing => MovementState is PlayerState.PRE_DASH or PlayerState.DASH;

    public bool DashingOnly => MovementState == PlayerState.DASH;

    public bool DashingLeft => Dashing && stateDirection == Direction.LEFT;

    public bool DashingRight => Dashing && stateDirection == Direction.RIGHT;

    public bool PostDashing => MovementState == PlayerState.POST_DASH;

    public bool GoingUp => MovementState == PlayerState.GOING_UP;

    public bool Falling => MovementState == PlayerState.FALL;

    public bool WallSliding => MovementState == PlayerState.WALL_SLIDE;

    // X2 $08:BA57 clears the airborne reaction on wall slide. $08:BA48
    // preserves it on a kick, so jumping directly from a side contact
    // differs from kicking after a slide until fall entry ($08:BA25).
    private bool wallKickFromSlide;
    public bool AirborneForEnemyReaction => !OnLadder && !WallSliding &&
        !(wallKickFromSlide && (WallJumping || GoingUp)) &&
        // Flat floor resolution clears +2F immediately ($08:D265).
        // The slope path at $08:D282 leaves it for walk/land entry.
        // Walking checks the preceding support at $08:97FA, one
        // update after the sweep first loses the ground.
        (TakingDamage || !Landed && !Walking || Falling && LandedOnSlope);

    public bool WallJumping
    {
        get;
        private set;
    }

    /// <summary>Elapsed controller updates in the active wall jump; zero outside that sequence.</summary>
    public int WallJumpAge => WallJumping ? wallJumpFrameCounter : 0;

    private bool UsesX2WallKickDispatch => Physics is MegaManX2PhysicsProfile { UseOriginalWallJumpTiming: true };
    private bool UsesX23WallKickDispatch => UsesX2WallKickDispatch ||
        Physics is MegaManX3PhysicsProfile { UseOriginalWallJumpTiming: true } &&
        Engine.PlayerProfile.SourceGame == Content.OriginalGame.X3;
    private bool X23WallKickRequest => state == PlayerState.WALL_JUMP && WallJumpAge == 1 && UsesX23WallKickDispatch;
    private bool X2WallKickRequest => X23WallKickRequest && UsesX2WallKickDispatch;

    /// <summary>Native idle resume counter; a slide can also retain the wall-kick direction byte here.</summary>
    public int WalkingResumeUpdatesRemaining
    {
        get; private set;
    }

    /// <summary>The wall retained by slide control, independently of the player's current facing.</summary>
    public Direction WallSlideDirection => WallSliding || wallKickFromSlide && X1WallKickRequest ? stateDirection : Direction.NONE;

    private bool UsesX2SlideFacing => Physics is MegaManX2PhysicsProfile { UseOriginalWallSlideTiming: true } &&
        Engine.PlayerProfile.UsesLegacyVisualProjection;

    // Attachments that were placed relative to the wall must not turn again
    // when X2 or the temporary pilot publishes the second cell's facing.
    internal Direction WallSideOrFacing => WallSliding && (UsesX2SlideFacing || PlayingX3Zero) ? stateDirection : Direction;

    private Direction NextX23WallFacing(Direction wall) =>
        wallSlideFrameCounter < 5 ? wall : wall.Oposite();

    public bool WallJumpingToLeft => MovementState == PlayerState.WALL_JUMP && stateDirection == Direction.LEFT;

    public bool WallJumpingToRight => MovementState == PlayerState.WALL_JUMP && stateDirection == Direction.RIGHT;

    public bool NormalJumping => MovementState == PlayerState.JUMP;

    public bool Jumping => MovementState is PlayerState.JUMP or PlayerState.WALL_JUMP;

    public bool Landing => MovementState == PlayerState.LAND;

    public bool Walking => MovementState is PlayerState.PRE_WALK or PlayerState.WALK;

    public bool PreWalking => MovementState == PlayerState.PRE_WALK;

    // X1 $81:834D, X2 $08:96FB and X3 $04:8333 check the resume timer independently of the shot pose.
    private bool ShouldStartPreWalk => baseHSpeed == Physics.PreWalkingSpeed &&
        (!Shooting || UsesOriginalWalkClock);

    // X1 $81:8453, X2 $08:97F5 and X3 $04:842A clear +$4F on a side stop.
    // A button release starts a fast-resume window instead.
    private void StopAtWalkingContact()
    {
        if (Physics is StrictMegaManXPhysicsProfile or MegaManX2PhysicsProfile or MegaManX3PhysicsProfile)
            WalkingResumeUpdatesRemaining = 0;
        skipIdleTransitionMotion = true;
    }

    public bool WalkingOnly => MovementState == PlayerState.WALK;

    public bool WalkingLeft => Walking && stateDirection == Direction.LEFT;

    public bool PreWalkingLeft => PreWalking && stateDirection == Direction.LEFT;

    public bool WalkingLeftOnly => WalkingOnly && stateDirection == Direction.LEFT;

    public bool WalkingRight => Walking && stateDirection == Direction.RIGHT;

    public bool PreWalkingRight => PreWalking && stateDirection == Direction.RIGHT;

    public bool WalkingRightOnly => WalkingOnly && stateDirection == Direction.RIGHT;

    public bool PlayerSpawning => MovementState == PlayerState.SPAWN;

    public bool Teleporting => MovementState == PlayerState.TELEPORTING;

    // StartTeleporting locks the player before the final upward motion. A
    // standalone victory pose (for example in a capsule) does not start it.
    internal bool TeleportSequenceActive => teleporting || Teleporting;

    // An unrelated input lock can still use triggers.
    internal bool StageExitActive => X1VictoryActive || X2VictoryActive || TeleportSequenceActive ||
        X3VictoryActive ||
        Engine?.DelayedAction is { } action && ReferenceEquals(action.Target, this) && action == DepartAfterVictory;

    internal void DepartAfterVictory()
    {
        EndX2Victory();
        StartTeleporting(true);
    }

    public bool VictoryPosing => MovementState == PlayerState.VICTORY;

    public bool Standing => MovementState == PlayerState.STAND;

    public bool PreLadderClimbing => MovementState == PlayerState.PRE_LADDER_CLIMB;

    public bool TopLadderClimbing => MovementState == PlayerState.TOP_LADDER_CLIMB;

    public bool TopLadderDescending => MovementState == PlayerState.TOP_LADDER_DESCEND;

    public bool OnLadder => OnLadderOnly || TopLadderDescending || TopLadderClimbing || PreLadderClimbing;

    public bool OnLadderOnly => MovementState == PlayerState.LADDER;

    public bool LadderMoving => Velocity.Y != 0 && OnLadder;

    public bool LadderClimbing => Velocity.Y < 0 && OnLadder;

    public bool LadderDescending => Velocity.Y > 0 && OnLadder;

    public bool TakingDamage => MovementState == PlayerState.TAKING_DAMAGE;

    public int TakingDamageFrameCounter
    {
        get;
        private set;
    } = 0;

    public bool Dying => MovementState == PlayerState.DYING;

    public bool Freezed
    {
        get;
        private set;
    }

    public Keys Keys => GetKeys(0);

    /// <summary>Physical or replay commands before entity-owned input effects.
    /// Dialogue can consume these while a scene replaces gameplay commands.</summary>
    public Keys PhysicalKeys { get; private set; }

    public Keys LastKeys => GetLastKeys(0);

    public Keys LastKeysWithoutLatency => GetLastKeys(0);

    private EntityReference encounterHoldOwner;
    private Vector? encounterControllerSpeed;
    public bool EncounterHeld => encounterHoldOwner?.Target is { Alive: true, MarkedToRemove: false };
    public bool IsEncounterHeldBy(Entity owner) => EncounterHeld && ReferenceEquals(encounterHoldOwner.Target, owner);

    // This lock leaves integration to IPlayerControlSource, including the
    // airborne part of action $1E. It never releases a door's own lock.
    [XSharp.Serialization.NamedSnapshotOnly] private EntityReference sceneInputOwner;
    public bool TryLockSceneInput(Entity owner)
    {
        if (owner is not { Alive: true, MarkedToRemove: false } || InputLocked ||
            !Alive || Dying || NoClip || IsCaptured || CrossingBossDoor)
            return false;
        sceneInputOwner = Engine.Entities.GetReferenceTo(owner);
        return true;
    }

    public void ReleaseSceneInput(Entity owner)
    {
        if (sceneInputOwner?.Target == owner) sceneInputOwner = null;
    }

    // Preserve both the field position for positional saves and its
    // original identifier for named snapshots.
    [XSharp.Serialization.SnapshotMember("XSharp.Engine.Entities.Player, XSharp/<InputLocked>k__BackingField")]
    private bool inputLocked;
    private bool IndependentInputLock => inputLocked || sceneInputOwner?.Target is { Alive: true, MarkedToRemove: false };
    public bool InputLocked
    {
        get => IndependentInputLock || EncounterHeld;
        set => inputLocked = value;
    }

    // Keep cinematic control separate from locks owned by other systems.
    public void BeginEncounterHold(Entity owner) => BeginEncounterHold(owner, null);

    public void BeginEncounterHold(Entity owner, Vector? controllerVelocity) =>
        BeginEncounterHold(owner, controllerVelocity, false);

    public void BeginX1DoorWait(Entity owner) => BeginEncounterHold(owner, null, false, restartIdle: true);

    private void BeginEncounterHold(Entity owner, Vector? controllerVelocity, bool waitForFloor, bool restartIdle = false)
    {
        if (owner == null || !owner.Alive || owner.MarkedToRemove || EncounterHeld ||
            !Alive || Dying || NoClip || IsCaptured || MountedVehicle != null || CrossingBossDoor)
            return;

        // $84:9FEB requests $1E after the player pass. EndFiringPose
        // clears the selector before the wait controller runs.
        // A boss replacing the door's $1E wait requests a fresh idle
        // script after the player pass, even if both poses are standing.
        // Closing already forces a fresh script on the next visit.
        // Keep the outgoing cell visible if the boss takes over now.
        if (restartIdle && UsesX1ActionHolds && x1StandHeld && !x1StandDuringDoorClose && x1StandScript == StandScript.Idle)
            x1StandHeld = false;
        x1EncounterFiringEntry = X1PreWalkFiringPresentation;
        encounterHoldOwner = Engine.Entities.GetReferenceTo(owner);
        encounterControllerSpeed = controllerVelocity;
        iceWait = waitForFloor ? IceWait.Request : IceWait.None;
        if (Physics is StrictMegaManXPhysicsProfile && Shooting && !x1StandHeld)
            x1StandResumeTimer = (byte)(Consts.SHOT_DURATION - shotFrameCounter);
        // $84:9FEB and $84:A075 set +$6E. The idle charge dispatcher
        // returns at $81:983B without writing +$57 or +$82.
        SuspendBusterForWait();
        EndFiringPose();
        ResetExternalVelocity();
        if (waitForFloor) return;
        // X1 $84:9FEB requests $1E without clearing the speed registers.
        // The grounded controller ($81:8B79) suspends integration instead.
        bool grounded = HasFloorContact;
        bool preserveSpeed = grounded && Physics is StrictMegaManXPhysicsProfile;
        if (!preserveSpeed)
            Velocity = Vector.NULL_VECTOR;
        if (ResourcesCreated && grounded)
            SetStandState(stop: !preserveSpeed);
    }

    internal void WalkDuringEncounterHold(Entity owner, Direction facing, FixedSingle step)
    {
        if (encounterHoldOwner?.Target != owner) return;
        Direction = facing;
        SetState(PlayerState.WALK, facing, WalkingOnly ? -1 : 0);
        // EncounterHeld suppresses normal integration. Only the owning
        // controller advances X and releasing the hold cannot carry momentum.
        Origin += (step, 0);
    }

    public void EndEncounterHold(Entity owner)
    {
        if (encounterHoldOwner?.Target == owner)
        {
            encounterHoldOwner = null;
            x1StaggerCount = 0;
            encounterControllerSpeed = null;
            iceWait = iceWait == IceWait.Grounded ? IceWait.Released : IceWait.None;
            x1EncounterFiringEntry = null;
        }
    }

    public int Lives
    {
        get => Engine.GameManager?.Context.Lives ?? field;
        set
        {
            if (value is < MIN_LIVES or > MAX_LIVES)
                return;

            field = value;
            Engine.GameManager?.Context.Lives = value;
        }
    }

    // X1 $81:9A70, X2 $08:BFAD and X3 $04:B104 include the last whole HP at one quarter of capacity.
    public bool Tired => Physics is StrictMegaManXPhysicsProfile or MegaManX2PhysicsProfile or MegaManX3PhysicsProfile
        ? Health <= Engine.HealthCapacity.Floor() / 4
        : Health / Engine.HealthCapacity < X_TIRED_PERCENTAGE;

    public bool PressingNothing => InputLocked || Keys == 0;

    public bool PressingNoLeftRight => !InputLocked && !PressingLeft && !PressingRight;

    private int HorizontalInputLatency => PlayingX3Zero && OnLadderOnly ? 0 : Landed &&
        (Physics.UseOriginalWalkingStartTiming && Standing ||
         Physics.UseOriginalWalkingStopTiming && Walking || Physics.UseOriginalLandingTiming && Landing) ? 0 :
        Physics.AirMovementInputLatency.HasValue && !Landed && !OnLadder
        ? Physics.AirMovementInputLatency.Value : Physics.MovementInputLatency;

    public bool PressingLeft => !InputLocked && GetKeys(HorizontalInputLatency).HasFlag(Keys.LEFT);

    public bool WasPressingLeft => !InputLocked && GetLastKeys(HorizontalInputLatency).HasFlag(Keys.LEFT);

    public bool PressedLeft => !WasPressingLeft && PressingLeft;

    public bool PressingRight => !InputLocked && GetKeys(HorizontalInputLatency).HasFlag(Keys.RIGHT);

    public bool WasPressingRight => !InputLocked && GetLastKeys(HorizontalInputLatency).HasFlag(Keys.RIGHT);

    public bool PressedRight => !WasPressingRight && PressingRight;

    private int VerticalInputLatency => (OnLadderOnly || PlayingX3Zero && Standing) && Physics.LadderMovementInputLatency.HasValue
        ? Physics.LadderMovementInputLatency.Value : Physics.MovementInputLatency;

    private int DownInputLatency => OnLadderOnly ? VerticalInputLatency :
        Physics.LadderDescentInputLatency ?? Physics.MovementInputLatency;

    public bool PressingDown => !InputLocked && GetKeys(DownInputLatency).HasFlag(Keys.DOWN);

    public bool WasPressingDown => !InputLocked && GetLastKeys(DownInputLatency).HasFlag(Keys.DOWN);

    public bool PressedDown => !WasPressingDown && PressingDown;

    public bool PressingUp => !InputLocked && GetKeys(VerticalInputLatency).HasFlag(Keys.UP);

    public bool WasPressingUp => !InputLocked && GetLastKeys(VerticalInputLatency).HasFlag(Keys.UP);

    public bool PressedUp => !WasPressingUp && PressingUp;

    public bool PressingShot => !InputLocked && Keys.HasFlag(Keys.SHOT);

    public bool WasPressingShot => !InputLocked && LastKeys.HasFlag(Keys.SHOT);

    public bool PressedShot => !InputLocked && !MagneticShotBlocked && (!WasPressingShot && PressingShot || ForcedPressedKeys.HasFlag(Keys.SHOT));

    public bool PressingWeapon => !InputLocked && Keys.HasFlag(Keys.WEAPON);

    public bool WasPressingWeapon => !InputLocked && LastKeys.HasFlag(Keys.WEAPON);

    public bool PressedWeapon => !WasPressingWeapon && PressingWeapon;

    public bool PressingJump => !InputLocked && Keys.HasFlag(Keys.JUMP);

    public bool WasPressingJump => !InputLocked && LastKeys.HasFlag(Keys.JUMP);

    public bool PressedJump => !InputLocked && (!WasPressingJump && PressingJump || ForcedPressedKeys.HasFlag(Keys.JUMP));

    public bool PressingDash => !InputLocked && (commandDashActive ? HoldingCommandDash : Keys.HasFlag(Keys.DASH)) &&
        (NoClip || Engine.CanPlayerDash);

    public bool WasPressingDash => !InputLocked && (LastKeys.HasFlag(Keys.DASH) || commandDashWasHeld) &&
        (NoClip || Engine.CanPlayerDash);

    public bool PressedDash => !InputLocked && (NoClip || Engine.CanPlayerDash) &&
        (!LastKeys.HasFlag(Keys.DASH) && Keys.HasFlag(Keys.DASH) || commandDashStarted || ForcedPressedKeys.HasFlag(Keys.DASH));

    private bool PressedUnblockedDash => PressedDash && (Direction == Direction.LEFT ? !BlockedLeft : !BlockedRight);

    // X1 $81:8770 and X2 $08:9AF7 sample +$56 on the sixth update.
    // X2 $08:BA4B already cleared the +$6C inhibit on the request.
    private bool HasWallDashImpulse => commandWallDashRemaining != 0 ||
        Physics is not StrictMegaManXPhysicsProfile && !UsesX2WallKickDispatch && PressingDash;

    private Keys ForcedPressedKeys => Engine?.GetForcedPlayerPresses(this) ?? Keys.NONE;

    public bool PressingLWeaponSwitch => !InputLocked && Keys.HasFlag(Keys.LWS);

    public bool WasPressingLWeaponSwitch => !InputLocked && LastKeys.HasFlag(Keys.LWS);

    public bool PressedLWeaponSwitch => !WasPressingLWeaponSwitch && PressingLWeaponSwitch;

    public bool PressingRWeaponSwitch => !InputLocked && Keys.HasFlag(Keys.RWS);

    public bool WasPressingRWeaponSwitch => !InputLocked && LastKeys.HasFlag(Keys.RWS);

    public bool PressedRWeaponSwitch => !WasPressingRWeaponSwitch && PressingRWeaponSwitch;

    public bool PressingStart => !InputLocked && Keys.HasFlag(Keys.START);

    public bool WasPressingStart => !InputLocked && LastKeys.HasFlag(Keys.START);

    // In the X2 rematch the world consumes this edge after all actors.
    // Pausing here would cancel X's final teleport visit before the boss
    // can observe it. Keep the sampled button and the menu input intact.
    public bool PressedStart => !WasPressingStart && PressingStart && (Engine.Paused || !Engine.DefersX2RematchPause);

    public bool PressingSelect => !InputLocked && Keys.HasFlag(Keys.SELECT);

    public bool WasPressingSelect => !InputLocked && LastKeys.HasFlag(Keys.SELECT);

    public bool PressedSelect => !WasPressingSelect && PressingSelect;

    public bool DeadByAbiss
    {
        get;
        private set;
    }

    // Consumed by physics in the same tick as the animation callback; never persists across complete ticks.
    [XSharp.Serialization.NotSerializable]
    private bool skipWalkingTransitionMotion;
    private bool skipGroundSupportLossMotion;

    [XSharp.Serialization.NotSerializable]
    private bool skipIdleTransitionMotion;

    // $04:8441 requests idle. The next dispatch ($04:82D0) loads the
    // idle cell and returns before the +4F decrement at $04:8326.
    // Legacy field name. Walk, landing and post-dash all request $00/00
    // before the X3 controller can install the first idle cell.
    [XSharp.Serialization.NamedSnapshotOnly] private bool x3WalkIdlePending;
    [XSharp.Serialization.NotSerializable] private bool x3IdleInitializing;
    [XSharp.Serialization.NotSerializable] private bool releasedAscentThisStep;
    [XSharp.Serialization.NotSerializable] private bool x2FallInitializedThisStep;
    [XSharp.Serialization.NotSerializable] private bool x3VehicleLaunchThisStep;

    [XSharp.Serialization.NotSerializable]
    private bool completeDashMotion;

    // X2's $2B side bits describe resolved contact from the preceding update,
    // not the collider's one-pixel adjacency query. This history survives saves.
    private Direction originalWallContact;

    private bool initializeFallAfterTransition;
    private bool X2WallKickFallRequest => initializeFallAfterTransition && Falling && WallJumping &&
        Physics is MegaManX2PhysicsProfile && wallJumpFrameCounter == Physics.WallJumpDuration + 1;

    [XSharp.Serialization.NotSerializable]
    private Direction resolvedWallContact;

    [XSharp.Serialization.NotSerializable]
    private bool skipWallSlideExitMotion;

    [XSharp.Serialization.NotSerializable]
    private bool skipCeilingContactMotion;

    [XSharp.Serialization.NotSerializable]
    private bool skipLadderMountMotion;

    [XSharp.Serialization.NotSerializable]
    private bool skipDashTransitionMotion;

    [field: XSharp.Serialization.NotSerializable]
    public PlayerPhysicsProfile Physics { get => field ??= Engine?.PlayerPhysics ?? PlayerPhysicsProfile.Legacy; private set; } = PlayerPhysicsProfile.Legacy;
    internal void ApplyConsolePhysics(PlayerPhysicsProfile profile)
    {
        profile.Validate();
        Physics = profile;
    }

    private bool UsesOriginalFloorTiming => (Physics.DeferFlatFloorContact || Physics.DeferTopLadderContact) &&
        !spawning && !teleporting && !CrossingBossDoor;

    private bool HasLostGroundSupport => Physics.UseOriginalGroundSupportLossTiming && !spawning && !teleporting && !NoClip &&
        !CrossingBossDoor && !ScriptedWalking && ForcedState == PlayerState.NONE && (Walking || Standing || Dashing) && !Landed;

    private bool UsesDeferredWorldFloorContact => UsesOriginalFloorTiming && CheckCollisionWithWorld && !OnLadder &&
        (Physics.DeferFlatFloorContact && (WorldCollider.LandedOnBlock && !worldCollider.LandedOnTopLadder ||
            DeferSlopeContact && worldCollider.LandedOnSlope) ||
            Physics.DeferTopLadderContact && WorldCollider.LandedOnTopLadder) &&
        !HasSolidContact(Direction.DOWN) && !(CheckCollisionWithSolidSprites && SpriteCollider.Landed);

    public override bool Landed => (doorLanding && doorFloorReached || HasSolidContact(Direction.DOWN)) && Velocity.Y >= 0 ||
        base.Landed && (!UsesDeferredWorldFloorContact || WasLanded);

    protected internal override bool UseInclusiveWorldFloorProbes => Physics.UseInclusiveWorldFloorProbes;

    // $08:CE7F tests Y - 10 before $08:CD95 checks the head at Y - 18.
    protected internal override bool UseInclusiveWorldRiseProbes =>
        Physics is MegaManX2PhysicsProfile && Velocity.Y < 0;

    private bool UsesDeferredWorldCeilingContact => DeferPlayerCeiling(null);

    private bool DeferPlayerCeiling(SpriteCollider sweep) =>
        (Physics.DeferWorldCeilingContact || IsX3RiseCeiling(sweep)) && !spawning && !teleporting &&
        !CrossingBossDoor && (!TakingDamage || X2CeilingRecoil) && !Dying && !OnLadder && CheckCollisionWithWorld &&
        !HasSolidContact(Direction.UP) && !(CheckCollisionWithSolidSprites && SpriteCollider.BlockedUp);

    private bool IsX3RiseCeiling(SpriteCollider sweep)
    {
        if (Physics is not MegaManX3PhysicsProfile || !jumping || !(NormalJumping || GoingUp) ||
            WallJumping || armorAirDashMotionPrepared || armorAirDashControl?.Active == true ||
            NativeArmFiringState.Active || Velocity.Y >= 0 || Static || NoClip || !CheckCollisionWithWorld ||
            Engine.PlayerProfile.SourceGame != Content.OriginalGame.X3 || Engine.CurrentGame != Content.OriginalGame.X3)
            return false;

        // $04:C130..C147 probes the center of the integrated head first.
        // The $3B handler at $C481 corrects integer Y and leaves VY alone.
        // Before and after the sweep, the adjacent pixel is one row higher.
        // Avoid resetting the moving collider through the WorldCollider getter.
        Box box = sweep?.Box ?? CollisionBox;
        int row = (box.Top.Floor() - (sweep == null ? 1 : 0)) >> 4;
        return Engine.World.ForegroundLayout.GetMapAtCell(row, box.Origin.X.Floor() >> 4)?.CollisionData == CollisionData.SOLID;
    }

    public override bool BlockedUp => HasSolidContact(Direction.UP) ||
        base.BlockedUp && (!UsesDeferredWorldCeilingContact || WasBlockedUp);

    protected override void OnVerticalCollision(SpriteCollider collider, Vector requestedOrigin, Direction direction)
    {
        base.OnVerticalCollision(collider, requestedOrigin, direction);
        // Do not access WorldCollider here: its getter resets the in-flight collider to the entity's old origin.
        if (direction == Direction.DOWN && UsesOriginalFloorTiming && collider == worldCollider &&
            DeferSlopeContact && !OnLadder &&
            TrySampleSlope(collider, 0, out _, out var slopeCorrection))
        {
            // X1 $84:9242 disables extra reach while falling. The slope
            // handlers (e.g. $84:979E) reject equality with the one-based
            // foot sample. Latch contact only past the resolved integer Y.
            // Gravity can reverse VY while the controller is still in GOING_UP.
            // An uphill horizontal step may already have lifted the collider.
            // Resolve existing penetration against the pre-step feet as well.
            var surfaceY = collider.Box.Origin.Y.Floor() + slopeCorrection;
            // The first falling update after releasing Jump still starts
            // at the ascent position (Penguin opening, uphill at the apex).
            bool enteringFall = GoingUp || releasedAscentThisStep;
            bool enteringRecoilFloor = TakingDamage && Physics is MegaManX2PhysicsProfile &&
                !WasLanded && FrameCounter != x2RecoilFloorReachFrame;
            if ((enteringRecoilFloor || (Falling || GoingUp) && (!enteringFall || surfaceY >= Origin.Y.Floor())) &&
                surfaceY >= requestedOrigin.Y.Floor())
            {
                collider.Translate((0, requestedOrigin.Y - collider.Box.Origin.Y));
                if (enteringRecoilFloor && ResolveX2RecoilEdge(collider)) return;
                WasLanded = false;
                return;
            }
            collider.Translate((0, slopeCorrection +
                FixedSingle.FromRawValue((int)requestedOrigin.Y.RawFracPart) -
                FixedSingle.FromRawValue((int)collider.Box.Origin.Y.RawFracPart)));
            WasLanded = true;
            return;
        }
        if (direction != Direction.DOWN || !UsesOriginalFloorTiming || collider != worldCollider ||
            OnLadder || !(Physics.DeferFlatFloorContact && collider.LandedOnBlock && !collider.LandedOnTopLadder ||
                Physics.DeferTopLadderContact && collider.LandedOnTopLadder))
            return;

        // X2 $08:D261 writes the integer Y word only, retaining the fraction produced by this update's motion.
        // The first downward step may begin with the feet already inside a platform
        // after rising vertically beside its edge. Resolve the whole overlap now,
        // rather than leaving the ordinary next-update floor adjustment to finish it.
        collider.AdjustOnTheFloor(MAP_SIZE);
        FixedSingle fraction = FixedSingle.FromRawValue((int) requestedOrigin.Y.RawFracPart);
        FixedSingle resolvedFraction = FixedSingle.FromRawValue((int) collider.Box.Origin.Y.RawFracPart);
        collider.Translate((0, fraction - resolvedFraction));
        // X2 records contact now, but its controller consumes it next tick. Reuse Sprite's serialized latch.
        WasLanded = true;
    }

    protected override void OnHorizontalCollision(SpriteCollider collider, Vector requestedOrigin, Direction direction)
    {
        base.OnHorizontalCollision(collider, requestedOrigin, direction);
        // $08:CE4C..CE57 skips side resolution when integer X has not moved.
        // MoveAlongSlope can finish the entire step next to a wall.
        // Origin still names the start of the sweep at this point.
        var resolved = Physics is MegaManX2PhysicsProfile ? collider.Box.Origin : Origin;
        if ((Physics.UseOriginalWallSlideTiming || Physics.UseOriginalWalkingStopTiming) &&
            requestedOrigin.X.Floor() != resolved.X.Floor() &&
            (collider == worldCollider || collider == spriteCollider))
            resolvedWallContact |= direction;
    }

    private void ConsumeFloorContact()
    {
        // X2 $08:9868 enters the fall dispatcher on jump release. $08:98DC
        // then reads the previous object's floor bit, even with upward speed.
        if (!Engine.Paused && Physics is MegaManX2PhysicsProfile && HasSolidContact(Direction.DOWN) &&
            (Falling || (NormalJumping || GoingUp) && (!PressingJump || Velocity.Y > 0)))
        {
            // $08:98DC enters landing without a mover call. The idle
            // initializer clears a fall speed only after the last cell.
            // Jump release still has to cancel upward motion.
            if (Velocity.Y < 0) Velocity = Velocity.XVector;
            WasLanded = true;
            OnLanded();
            return;
        }
        // A late X1 or X3 support can acquire the feet after player physics.
        // Dispatch landing before horizontal input, once (TAScar 605..606).
        if (!Engine.Paused && Physics is StrictMegaManXPhysicsProfile or MegaManX3PhysicsProfile && Falling &&
            !WasLanded && Velocity.Y >= 0 && HasSolidContact(Direction.DOWN))
        {
            WasLanded = true;
            OnLanded();
            return;
        }
        if (!Engine.Paused && UsesDeferredWorldFloorContact && WasLanded && base.Landed && Velocity.Y > 0 &&
            !(Physics.UseOriginalLandingTiming && (Landing || Standing)) &&
            !(Physics.UseOriginalWallSlideTiming && WallSliding) &&
            // An air burner can finish on the floor with a retained positive
            // VY. $20 is already grounded and must not dispatch $0A first.
            !(Physics is MegaManX2PhysicsProfile && PostDashing))
            OnLanded();
    }

    private bool ConsumeCeilingContact()
    {
        bool field = X2FieldCeilingRequest;
        if (Engine.Paused || Velocity.Y >= 0 || !field && (X2CeilingRecoil || !UsesDeferredWorldCeilingContact || !WasBlockedUp))
            return false;
        if (WallJumping || state != PlayerState.FALL)
        {
            RefreshX2ChainOnCeilingRequest();
            // $08:9832..985C enters the rise row and samples +$5C before
            // reading the previous head bit. An unguarded Land/PostDash
            // jump can reach this branch without moving up even once.
            bool x2Takeoff = Physics is MegaManX2PhysicsProfile && jumping && NormalJumping &&
                !WallJumping && JumpScriptAge == 0;
            if (x2Takeoff)
            {
                jumpingFrames++;
                Velocity = (PressingLeft ? -baseHSpeed : PressingRight ? baseHSpeed : 0, Velocity.Y);
                if (!Engine.TryPlayPlayerJumpSound(wallJump: false))
                    PlaySound("X Jump");
            }
            // X1 $81:8295 advances charge before the movement dispatch.
            // $81:84BE (rise) and $81:87A6 (kick) fire before testing the
            // ceiling, but the $9662 fall request skips the +$50 tail.
            bool x1Air = Physics is StrictMegaManXPhysicsProfile && (WallJumping || NormalJumping || GoingUp);
            if (x1Air && UsesStrictX1BusterControl)
            {
                x1ControllerGunPose = GetX1ControllerGunPose();
                UpdateX1BusterInput(advanceFiringPose: false);
                x1ControllerGunPose = null;
                UpdateX1ChargeEffects();
            }
            // X2 $08:9856 and $9B26 take the +$5E:08 branch to $BA25.
            // The $08/00 request keeps the outgoing script, position and speeds.
            byte? heldImage = x1Air || Physics is MegaManX2PhysicsProfile && Engine.PlayerProfile.UsesLegacyVisualProjection
                ? AirPresentation?.Image : null;
            // X3 $04:848E..8494 reads +$5E before steering. $A75B requests
            // $08/00 without ticking the rise pose or changing either speed.
            if (IsX3RiseCeiling(null))
            {
                // $04:8207 has already advanced charge and palette before
                // the rise controller observes the ceiling at $04:848E.
                if (UsesNativeCharge && NativeChargeGame == Content.OriginalGame.X3)
                {
                    UpdateWeaponInput();
                    UpdateBusterChargeEffects();
                    if (nativeArmMotionPrepared)
                        return true;
                }
                initializeFallAfterTransition = true;
            }
            WallJumping = false;
            jumping = false;
            SetState(PlayerState.FALL, 0);
            if (heldImage.HasValue && Falling)
                x1RequestImage = heldImage;
            // A head correction may have pushed the feet into the floor.
            // $08:BA25 keeps +$2F nonzero. Clear the previous floor latch
            // so $08:98B5 runs gravity and publishes a *new* floor bit.
            if (x2Takeoff)
                WasLanded = false;
            if (field)
            {
                initializeFallAfterTransition = true;
                // $08:BA25 leaves +$2F nonzero. A stationary request with
                // upward speed has not renewed the old world floor bit.
                if (UsesDeferredWorldFloorContact)
                    WasLanded = false;
            }
            skipCeilingContactMotion = true;
            return true;
        }
        Velocity = Velocity.XVector;
        WasBlockedUp = false;
        return false;
    }

    internal void CapturePhysics(PlayerPhysicsProfile profile)
    {
        profile.Validate();
        Physics = profile;
        baseHSpeed = profile.WalkingSpeed;
        if (worldCollider != null)
        {
            worldCollider.HeadHeight = profile.SideCollisionHeadHeight;
            worldCollider.LegsHeight = profile.SideCollisionLegsHeight;
        }
    }

    public Player()
    {
    }

    protected override void OnCreate()
    {
        base.OnCreate();

        SpriteSheetName = Engine.PlayerProfile.SpriteSheetName;
        Respawnable = true;
        RefreshSpriteLayer();
    }

    protected override Box GetCollisionBox()
    {
        if (PlayingX3Zero) return X3ZeroWorldBox;
        return Dashing || PostDashing && dashFrameCounter == 0 ? Physics.GroundDashCollisionBox : Physics.CollisionBox;
    }

    protected override Box GetHitbox()
    {
        if (MountedVehicle is IPlayerVehicle { RiderHitbox: { } riderBox })
            return riderBox;
        if (PlayingX3Zero) return Dashing ? X3ZeroDashBox : X3ZeroStandingBox;
        return Dashing || ArmorAirDashUsesDashPose ? DASHING_HITBOX : HITBOX;
    }

    protected override FixedSingle GetTerminalDownwardSpeed()
    {
        return spawning || teleporting
            ? Physics.TeleportSpeed
            : WallSliding
            ? (Underwater ? Physics.WaterWallSlideSpeed : Physics.WallSlideSpeed)
            : Underwater ? Physics.WaterMaximumFallSpeed : Physics.MaximumFallSpeed;
    }

    protected void SetState(PlayerState state, int startAnimationIndex = -1)
    {
        SetState(state, Direction, startAnimationIndex);
    }

    protected void SetState(PlayerState state, Direction direction, int startAnimationIndex = -1)
    {
        if (state == PlayerState.NONE || IsX1OwnedAction(state) || IsX1ActionHold(this.state) ||
            state is not (PlayerState.DYING or PlayerState.SPAWN) &&
                (IsX1CapsuleAction(this.state) || this.state == PlayerState.RIDE_ARMOR && MountedVehicle != null) ||
            ForcedState != PlayerState.NONE && state != ForcedStateException && state != ForcedState)
            return;

        // X2's new teleport slot leaves +$5C clear. $08:96C0 loads
        // the walking magnitude on the first idle dispatch after the beam.
        if (state == PlayerState.SPAWN && Physics is MegaManX2PhysicsProfile && LatchTeleportContact)
            baseHSpeed = 0;
        if (state == PlayerState.PRE_DASH && !Dashing)
            x1DashDustCount = x3DashDustCount = 0;
        if (state == PlayerState.STAND)
            TakingDamageFrameCounter = 0;

        bool enteringTopClimb = Physics.UseOriginalLadderTiming && state == PlayerState.TOP_LADDER_CLIMB && this.state != state;
        bool enteringTopLadder = Physics.UseOriginalLadderTiming && state == PlayerState.TOP_LADDER_DESCEND && this.state != state;
        if (Physics.UseOriginalLandingTiming && state == PlayerState.LAND && this.state != state)
            landingFramesRemaining = Physics.LandingDuration;
        if (OnLadderOnly && state is PlayerState.FALL or PlayerState.TOP_LADDER_CLIMB)
            HoldX2MovingLadderPose();
        if (Physics is StrictMegaManXPhysicsProfile && this.state != state)
        {
            CaptureX1RequestImage(state);
            UpdateX1DashShotState(state);
        }
        else if (this.state != state && UsesOriginalWalkClock)
            CaptureMovementRequestImage(state);
        if (state == PlayerState.WALK && this.state != state)
            x1WalkGunFrame = x1WalkGunRemaining = 0;
        if (state == PlayerState.FALL && this.state != state)
            x1FallGunAge = 0;
        if (state is PlayerState.FALL or PlayerState.LAND or PlayerState.STAND or PlayerState.SPAWN or PlayerState.JUMP)
            wallKickFromSlide = false;
        var previousAnimation = CurrentAnimation;
        int? ladderFrame = enteringTopClimb && Physics is StrictMegaManXPhysicsProfile && OnLadderOnly &&
            CurrentAnimationName == "LadderMoving" ? previousAnimation.CurrentFrame : null;
        x3RecoilFallRow = state == PlayerState.FALL && TakingDamage &&
            startedRecoilProtection && Shooting && UsesX3RecoilClock;
        this.state = state;
        stateDirection = direction;

        var animation = GetAnimation(state, Shooting && !x3RecoilFallRow);
        if (animation != CurrentAnimation)
        {
            CurrentAnimation = animation;
            CurrentAnimation?.Start(startAnimationIndex);
        }
        // $08:97F7 returns with the walk image. $96C6 binds the next
        // row on the following visit, including the low-health script.
        if (X2WalkingIdleRequest && CurrentAnimationName is "Stand" or "Shooting" or "Tired")
            HoldX2StandingCell();
        if (enteringTopLadder)
        {
            topLadderDescentPhase = TopLadderDescentPhase.INITIALIZE;
            // The animation setter copies the incoming row's index. Keep the
            // old frame as well as its row throughout the $28/00 request.
            CurrentAnimation = previousAnimation ?? CurrentAnimation;
            if (x2GroundRequest is { } held && CurrentAnimationName == held.Sequence)
                CurrentAnimation.CurrentFrame = held.Index;
            CurrentAnimation?.Stop();
        }
        else if (state != PlayerState.TOP_LADDER_DESCEND)
            topLadderDescentPhase = TopLadderDescentPhase.NONE;
        if (enteringTopClimb)
        {
            topLadderClimbPhase = TopLadderClimbPhase.INITIALIZE;
            CurrentAnimation = previousAnimation ?? CurrentAnimation;
            if (ladderFrame is int frame)
                CurrentAnimation.CurrentFrame = frame;
            CurrentAnimation?.Stop();
            skipLadderMountMotion = true;
        }
        else if (state != PlayerState.TOP_LADDER_CLIMB)
            topLadderClimbPhase = TopLadderClimbPhase.NONE;
    }

    protected AnimationReference GetAnimation(PlayerState state, bool shooting)
    {
        // X1 Rev 1 $81:9691, X2 $08:BA54 and X3 $04:A77D write the
        // action first. The following dispatch changes the animation.
        if (IsX1OwnedAction(state) ||
            state == PlayerState.WALL_JUMP && (X1WallKickRequest || X23WallKickRequest))
            return CurrentAnimation;
        if (state == PlayerState.FALL && ArmorAirDashUsesDashPose)
            state = PlayerState.DASH;
        return animations[(int) state, shooting && !(spawning || teleporting || TopLadderClimbing || TopLadderDescending || PreLadderClimbing || PreWalking || TakingDamage || Dying || VictoryPosing) ? 1 : state == PlayerState.STAND && Tired ? 2 : 0];
    }

    public Keys GetKeys(int latency)
    {
        return keyBuffer[latency];
    }

    public Keys GetLastKeys(int latency)
    {
        return keyBuffer[latency + 1];
    }

    protected override void OnStartMoving()
    {
    }

    protected override void OnStopMoving()
    {
    }

    public void SetStandState(Direction direction, int startAnimationIndex = 0, bool stop = true)
    {
        if (LandedOnTopLadder && !BlockedUp && AutoAdjustOnTheFloor)
            AdjustOnTheFloor();

        if (stop)
            Velocity = Vector.NULL_VECTOR;

        // A blocked idle step never enters pre-walk. Keep +$5C at
        // walking speed without changing the outgoing motion register.
        if (Standing && Physics is MegaManX2PhysicsProfile && baseHSpeed == Physics.PreWalkingSpeed)
            baseHSpeed = Physics.WalkingSpeed;
        SetState(PlayerState.STAND, direction, startAnimationIndex);
        // Native idle already confirms support, including the stationary ladder
        // exit. Its first walking step must not dispatch a second landing.
        if (Physics.DeferFlatFloorContact || Physics.DeferTopLadderContact || Physics.UseOriginalWalkingStartTiming)
        {
            // X1 $81:8140, X2 $08:943A and X3 $04:82F8 retain actor
            // support from +$2C in +$5E. Do not dispatch another landing
            // on the first step after standing on that support.
            WasLanded = base.Landed || WasLanded &&
                (Physics is StrictMegaManXPhysicsProfile or MegaManX2PhysicsProfile || Physics is MegaManX3PhysicsProfile &&
                    Engine.PlayerProfile.SourceGame == Content.OriginalGame.X3) &&
                Velocity.Y >= 0 && HasSolidContact(Direction.DOWN);
        }
    }

    public void SetStandState(int startAnimationIndex = 0, bool stop = true)
    {
        SetStandState(Direction, startAnimationIndex, stop);
    }

    public void StopMoving()
    {
        // A room can take input on the first floor contact ($08:E722,
        // $08:DCDD). The beam still needs its animation-end callback to
        // restore input processing and gravity after the scripted lock.
        if (spawning)
        {
            // The rematch lock posts $1E after X's dispatch. Drop the
            // beam speed immediately but keep $22 until his next turn.
            if (X2RematchTakesOverBeam) Velocity = Vector.NULL_VECTOR;
            return;
        }
        // Grounded $1E/04 has already parked X. Starting the encounter on
        // the same pass as X2 $01:E150 or X3 $01:E248 keeps the stored speed.
        if (resumeDoorIdle && HoldDoorLanding &&
            (Physics is MegaManX2PhysicsProfile || Engine.CurrentGame == Content.OriginalGame.X3))
            return;
        WallJumping = false;
        jumping = false;
        Velocity = Vector.NULL_VECTOR;

        if (Landed)
            SetStandState();
        else
            SetAirStateAnimation();
    }

    // Raw $3E request before equipment. X1 $84:943F/$9590/$98B0 also
    // covers strict X1. X2 $08:D116/$D509 and X3 $04:C4BB/$C8D8 use two.
    private FixedSingle NonLethalSpikeDamage => Physics switch
    {
        MegaManXPhysicsProfile => 8,
        MegaManX2PhysicsProfile or MegaManX3PhysicsProfile => 2,
        _ => NON_LETHAN_SPIKE_DAMAGE
    };

    protected override void OnBlockedUp()
    {
        base.OnBlockedUp();
        if (QueueArmorHeadContact())
            return;

        if (CrossingBossDoor || teleporting || Dying)
            return;

        if (TakingDamage && Velocity.Y < 0)
        {
            Velocity = Velocity.XVector;
            return;
        }

        if (!IsDamageImmune)
        {
            if (TouchingLethalSpikeUp)
            {
                Die();
                return;
            }

            if (TouchingNonLethalSpikeUp)
            {
                Hurt(this, NonLethalSpikeDamage);
                return;
            }
        }

        if (UsesDeferredWorldCeilingContact)
            return;

        if (WallJumping && wallJumpFrameCounter >= 7)
        {
            Velocity = Vector.NULL_VECTOR;
            WallJumping = false;
            jumping = false;
            SetAirStateAnimation(true);
        }
        else if (Velocity.Y < 0)
        {
            //Velocity = Velocity.XVector;

            if (Landed)
                SetStandState();
            else
                SetAirStateAnimation();
        }
    }

    protected override void OnBlockedLeft()
    {
        base.OnBlockedLeft();

        if (CrossingBossDoor || teleporting || Dying)
            return;

        if (TakingDamage)
        {
            if (!UsesNativeRecoil && PressingLeft && TakingDamageFrameCounter >= 4)
                OnKnockbackEnd();
        }
        else if (Velocity.X < 0)
        {
            if (!IsDamageImmune)
            {
                if (TouchingLethalSpikeLeft)
                {
                    Die();
                    return;
                }

                if (TouchingNonLethalSpikeLeft)
                {
                    Hurt(this, NonLethalSpikeDamage);
                    return;
                }
            }

            if (Landed && !Physics.UseOriginalWalkingStopTiming)
                SetStandState(0, false);
        }
    }

    protected override void OnBlockedRight()
    {
        base.OnBlockedRight();

        if (CrossingBossDoor || teleporting || Dying)
            return;

        if (TakingDamage)
        {
            if (!UsesNativeRecoil && PressingRight && TakingDamageFrameCounter >= 4)
                OnKnockbackEnd();
        }
        else if (Velocity.X > 0)
        {
            if (!IsDamageImmune)
            {
                if (TouchingLethalSpikeRight)
                {
                    Die();
                    return;
                }

                if (TouchingNonLethalSpikeRight)
                {
                    Hurt(this, NonLethalSpikeDamage);
                    return;
                }
            }

            if (Landed && !Physics.UseOriginalWalkingStopTiming)
                SetStandState(0, false);
        }
    }

    protected override void OnLanded()
    {
        base.OnLanded();

        if (Velocity.Y < 0)
            return;

        supportMomentumX = 0;
        WallJumping = false;
        jumping = false;
        if (!spawning || Physics is not MegaManX2PhysicsProfile || !LatchTeleportContact)
            baseHSpeed = Physics.WalkingSpeed;

        if (Staggered || CrossingBossDoor || teleporting || Dying || X3WalkAcrossGap && scriptedDrop == ScriptedDrop.Falling)
            return;

        if (!spawning)
        {
            if (!TakingDamage)
            {
                if (!IsDamageImmune && !UsesX1CarriedCeiling)
                {
                    if (LandedOnLethalSpike)
                    {
                        Die();
                        return;
                    }

                    if (LandedOnNonLethalSpike)
                    {
                        Hurt(this, NonLethalSpikeDamage);
                        return;
                    }
                }

                if (sceneControlPrepared || X2VictoryActive || X3VictoryActive)
                    return;
                if (state == PlayerState.FALL && !ContainsAnimation(PlayerState.LAND, CurrentAnimation, true))
                    PlayLandingSound();

                if (Physics.UseOriginalLandingTiming)
                {
                    // Native landing dispatches current input in the controller phase,
                    // not in the preceding collision callback. Walking initialization
                    // clears vertical speed even when its old side contact requests idle.
                    SetState(PlayerState.LAND, 0);
                    if (PressingLeft || PressingRight)
                        Velocity = Velocity.XVector;
                }
                else if (PressingLeft)
                    TryMoveLeft();
                else if (PressingRight)
                    TryMoveRight();
                else if (state != PlayerState.STAND)
                    SetState(PlayerState.LAND, 0);
            }
            else if (!HasSolidContact(Direction.DOWN) ||
                !(Physics is StrictMegaManXPhysicsProfile || Physics is MegaManX2PhysicsProfile && UsesX23RecoilClock))
            {
                // X1 and X2 keep the gravity step on an actor-owned floor.
                // X2 $08:9A69 clears the old speed before $00:D928.
                Velocity = Velocity.XVector;
            }
        }
        else if (!LatchTeleportContact)
        {
            SetState(PlayerState.SPAWN_END, Engine.Demo.ImportingReady ? 1 : 0);
        }
    }

    protected override FixedSingle GetCollisionBoxHeadHeight()
    {
        return Physics.SideCollisionHeadHeight;
    }

    protected override FixedSingle GetCollisionBoxLegsHeight()
    {
        return Physics.SideCollisionLegsHeight;
    }

    protected override FixedSingle GetHitboxHeadHeight()
    {
        return 5;
    }

    protected override FixedSingle GetHitboxLegsHeight()
    {
        return 5;
    }

    protected override bool IsUsingCollisionPlacements()
    {
        return true;
    }

    protected override void OnOutOfLiveArea()
    {
        if (teleporting && !X1VictoryActive && !X2VictoryActive && !X3VictoryActive)
            Engine.OnPlayerTeleported();
    }

    protected override void OnSpawn()
    {
        whirlpoolContact = false;
        EndX3Intro(refill: false, retiring: true);
        SetSceneLayer(XSharp.Engine.IO.SpriteLayerMode.Automatic);
        RestoreX1Action();
        bubbleRepeat = 0;
        fireWaveRepeat = 4;
        supportMomentumX = 0;
        carriedBySupport = false;
        waterMarker = false;
        hasWaterSample = false;
        x2LineWaterGravity = null;
        WaterReference = 0;
        X2WaterActive = false;
        X2WaterFirstFixedVisit = false;
        DisplayedWaterScroll = SubmittedWaterScroll = null;
        DisplayedWaterWindow = SubmittedWaterWindow = null;
        X3WaterMarker = 0;
        X3WaterOffset = 0;
        WaterDescent = null;
        sprayTicks = breathTicks = 0;
        encounterHoldOwner = sceneInputOwner = null;
        x1StaggerCount = 0;
        x1ImpactContactsReady = false;
        iceWait = IceWait.None;
        updraftSource = null;
        triadCast = null;
        victoryPhase = X1VictoryPhase.None;
        x1IntroExitClock = null;
        EndX2Victory();
        EndX3Victory();
        defeatControllerSpeed = null;
        x3DefeatRiseFacing = null;
        hadoukenAction = null;
        saberAction=null;saberMotionPrepared=false;
        shoryukenAction=null;shoryukenCommand=null;shoryukenMotionPrepared=false;
        finishingShoryuken = false;
        hadoukenCommand = null;
        hadoukenMotionPrepared = false;
        hadoukenIdlePending = false;
        CancelGigaCrush();
        Engine.ResetHeadImpactShake();
        ResetArmorTerrain();
        ResetHelmetRecovery();
        ResetBodyBarrier();
        nativeChargeControl = null;
        nativeX1Charge = null;
        nativeArmFiring?.Cancel();
        RestorePendingX2ArmRequest(0);
        RestorePendingX3ArmRequest(0);
        nativeArmMotionPrepared = false;
        NativeArmFallRemainder = false;
        armorAirDashControl?.Cancel(resetBudget: true);
        armorAirDashMotionPrepared = false;
        ReleaseCaptureCore(false);
        mountedVehicle = null; // A new life must not inherit a recycled vehicle slot.
        pendingFrozenRecoil = null;
        pendingX3ProjectileRecoil = null;
        CapturePhysics(Engine.PlayerPhysics);
        SeedX2ArmorFollowers();
        SeedX3ArmorFollowers();
        base.OnSpawn();
        x2ScannerHeldAtEntry = x2ScannerHeldLastVisit = false;
        iceSlopeSpeed = iceFloorSpeed = 0;

        spawning = true;
        spawnCollisionUpdatesRemaining = SpawnCollisionDelay;

        frameCounter = 0;
        WalkingResumeUpdatesRemaining = 0;
        x3WalkIdlePending = x3IdleInitializing = false;
        x3StandingShotAge = null;
        x3NeutralRecoilExpiry = false;
        landingFramesRemaining = 0;
        initializeWalkingAfterTransition = false;
        idleWallTurnPending = false;
        immediateWalkingJump = false;
        originalWallContact = Direction.NONE;
        solidContactSides = solidWallJumpSide = Direction.NONE;
        sceneControlPrepared = false;
        capsuleFloorPosition = null;
        resolvedWallContact = Direction.NONE;
        initializeFallAfterTransition = false;
        topLadderDescentPhase = TopLadderDescentPhase.NONE;
        topLadderClimbPhase = TopLadderClimbPhase.NONE;
        topLadderClimbMoveFrames = 0;
        ladderMountPhase = LadderMountPhase.NONE;
        CheckCollisionWithWorld = false;
        CheckCollisionWithSolidSprites = false;
        PaletteName = Engine.NormalPlayerPalette;
        Velocity = Physics.TeleportSpeed * Vector.DOWN_VECTOR;
        Lives = Engine.GameManager?.Context.Lives ?? X_INITIAL_LIVES;
        Health = ConsumeRoomArrivalHealth();
        Freezed = false;
        waterIdlePending = resumeDoorIdle = doorFloorReached = doorLanding = false;
        CrossingBossDoor = false;
        ScriptedWalking = false;
        CanGoOutOfCameraBounds = false;
        DeadByAbiss = false;
        TakingDamageFrameCounter = 0;
        ResetGodRecovery();

        bool heldOnReady = HeldX2ArrivalCharge;
        ResetKeys();

        if (!TryStartStageArrival())
        {
            SetState(PlayerState.SPAWN, 0);
            if (heldOnReady)
            {
                keyBuffer[0] = Keys.SHOT;
                UpdateNativeBusterInput(allowShot: false);
            }
        }
    }

    private void ResetKeys()
    {
        RestoreCommandDash(default);
        for (int i = 0; i < keyBuffer.Length; i++)
            keyBuffer[i] = 0;
    }

    protected override void OnDeath()
    {
        EndX3Intro(refill: false, retiring: true);
        x2ArmorFollowers?.Clear();
        CancelGigaCrush();
        ResetArmorTerrain();
        ResetHelmetRecovery();
        ResetBodyBarrier();
        ReleaseCaptureCore(false);
        if (MountedVehicle != null)
            DismountVehicle(Vector.NULL_VECTOR);
        // TODO : Implement the remaining

        if (Engine.GameManager is { } manager)
            manager.OnPlayerDeath(Engine, this);
        else
            Lives--;

        base.OnDeath();
    }

    private void TryMoveLeft(bool standOnly = false, bool startWithNullHorizontalSpeed = false,
        bool? idleProbeBlocked = null)
    {
        if (CrossingBossDoor || teleporting || TakingDamage || Dying)
            return;

        if (!IsDamageImmune)
        {
            if (TouchingLethalSpikeLeft)
            {
                Die();
                return;
            }

            if (TouchingNonLethalSpikeLeft)
            {
                Hurt(this, NonLethalSpikeDamage);
                return;
            }
        }

        bool originalAirControl = Physics.UseOriginalWallSlideTiming && !Landed && !OnLadder;
        bool originalWalkingContact = Physics.UseOriginalWalkingStopTiming && Landed &&
            (Walking || Physics.UseOriginalLandingTiming && Landing);
        bool blocked = idleProbeBlocked ??
            (originalWalkingContact ? (PreviousHorizontalContact & Direction.LEFT) != 0 : BlockedLeft);
        Velocity = !startWithNullHorizontalSpeed && !standOnly && (!blocked || WasPressingLeft || originalAirControl) ? (-baseHSpeed, Velocity.Y) : (0, Velocity.Y);

        if (Landed)
        {
            if (standOnly || blocked)
            {
                bool wasStanding = Standing;
                SetStandState(Direction.LEFT, !wasStanding ? 0 : -1, !WalkingLeft && !(originalWalkingContact && blocked));
                if (originalWalkingContact && blocked)
                    StopAtWalkingContact();
            }
            else
            {
                if (ShouldStartPreWalk)
                {
                    bool wasPreWalkingLeft = PreWalkingLeft;
                    SetState(PlayerState.PRE_WALK, Direction.LEFT, !wasPreWalkingLeft ? 0 : -1);
                }
                else
                {
                    baseHSpeed = GetWalkingSpeed();
                    bool wasWalkingLeftOnly = WalkingLeftOnly;
                    SetState(PlayerState.WALK, Direction.LEFT, !wasWalkingLeftOnly ? 0 : -1);
                }
            }
        }
        else if (!OnLadder)
        {
            if (!Jumping && !GoingUp)
            {
                if (!Physics.UseOriginalWallSlideTiming && BlockedLeft && GetWallJumpDir() == Direction.LEFT)
                {
                    if (!WallSliding)
                    {
                        Velocity = (PressingLeft ? -baseHSpeed : PressingRight ? baseHSpeed : 0, 0);
                        wallSlideFrameCounter = 0;
                        SetState(PlayerState.WALL_SLIDE, Direction.LEFT, 0);
                        PlaySound("X Land");
                    }
                }
                else if (!WallJumping)
                {
                    SetAirStateAnimation();
                }
            }
            else if (!WallJumping)
            {
                SetAirStateAnimation();
            }
        }
    }

    private void TryMoveRight(bool standOnly = false, bool startWithNullHorizontalSpeed = false,
        bool? idleProbeBlocked = null)
    {
        if (CrossingBossDoor || teleporting || TakingDamage || Dying)
            return;

        if (!IsDamageImmune)
        {
            if (TouchingLethalSpikeRight)
            {
                Die();
                return;
            }

            if (TouchingNonLethalSpikeRight)
            {
                Hurt(this, NonLethalSpikeDamage);
                return;
            }
        }

        bool originalAirControl = Physics.UseOriginalWallSlideTiming && !Landed && !OnLadder;
        bool originalWalkingContact = Physics.UseOriginalWalkingStopTiming && Landed &&
            (Walking || Physics.UseOriginalLandingTiming && Landing);
        bool blocked = idleProbeBlocked ??
            (originalWalkingContact ? (PreviousHorizontalContact & Direction.RIGHT) != 0 : BlockedRight);
        Velocity = !startWithNullHorizontalSpeed && !standOnly && (!blocked || WasPressingRight || originalAirControl) ? (baseHSpeed, Velocity.Y) : (0, Velocity.Y);

        if (Landed)
        {
            if (standOnly || blocked)
            {
                bool wasStanding = Standing;
                SetStandState(Direction.RIGHT, !wasStanding ? 0 : -1, !WalkingRight && !(originalWalkingContact && blocked));
                if (originalWalkingContact && blocked)
                    StopAtWalkingContact();
            }
            else
            {
                if (ShouldStartPreWalk)
                {
                    bool wasPreWalkingRight = PreWalkingRight;
                    SetState(PlayerState.PRE_WALK, Direction.RIGHT, !wasPreWalkingRight ? 0 : -1);
                }
                else
                {
                    baseHSpeed = GetWalkingSpeed();
                    bool wasWalkingRightOnly = WalkingRightOnly;
                    SetState(PlayerState.WALK, Direction.RIGHT, !wasWalkingRightOnly ? 0 : -1);
                }
            }
        }
        else if (!OnLadder)
        {
            if (!Jumping && !GoingUp)
            {
                if (!Physics.UseOriginalWallSlideTiming && BlockedRight && GetWallJumpDir() == Direction.RIGHT)
                {
                    if (!WallSliding)
                    {
                        Velocity = (PressingLeft ? -baseHSpeed : PressingRight ? baseHSpeed : 0, 0);
                        wallSlideFrameCounter = 0;
                        SetState(PlayerState.WALL_SLIDE, Direction.RIGHT, 0);
                        PlaySound("X Land");
                    }
                }
                else if (!WallJumping)
                {
                    SetAirStateAnimation();
                }
            }
            else if (!WallJumping)
            {
                SetAirStateAnimation();
            }
        }
    }

    private FixedSingle GetWalkingSpeed() => GetDirectionalWalkingSpeed(Velocity.X.Signal);

    private FixedSingle GetDirectionalWalkingSpeed(int movementSign)
    {
        // At a seam the rear foot can still report a flat support. X1 selects
        // downhill speed from the previous center contact, before moving.
        if ((Walking || Landing) && Physics is StrictMegaManXPhysicsProfile && Physics.UseOriginalSlopeContact)
        {
            var collider = WorldCollider;
            bool center = TrySampleSlope(collider, 0, out var material, out var correction) && correction == 0;
            // A landing can miss the triangle completely while the rear foot
            // still touches its base. X1 $84:9835 publishes the upper sample.
            bool edge = !center && collider.LandedOnBlock;
            if (edge)
                material = FootMaterial(resolveSlopeBase: true);
            if ((center || edge) && SnesSlopeSurface.TryGetHeight(material, 0, out int left))
            {
                SnesSlopeSurface.TryGetHeight(material, 15, out int right);
                return ((right - left) * movementSign) switch
                {
                    4 => Physics.SlopeWalkingSpeed1,
                    8 => Physics.SlopeWalkingSpeed2,
                    _ => Physics.WalkingSpeed
                };
            }
            // Leaving a descending lip, the trailing probe can still support
            // the previous speed while the center is already over empty space.
            if (material == CollisionData.NONE && (baseHSpeed == Physics.SlopeWalkingSpeed1 ||
                baseHSpeed == Physics.SlopeWalkingSpeed2) && WorldCollider.Landed)
                return baseHSpeed;
            return Physics.WalkingSpeed;
        }
        // $08:BE9B uses +$2E even when a slope base, rather than a
        // triangle, supports the player. $08:D71C uses the previous VX
        // sign and $06:AF11 selects the half- or quarter-slope speed.
        if (WalkingOnly && Physics is MegaManX2PhysicsProfile && CheckCollisionWithWorld && WorldCollider.LandedOnBlock)
        {
            var surface = FootMaterial(resolveSlopeBase: true);
            int sign = movementSign == 0 ? Direction.GetHorizontalSignal() : movementSign;
            return surface switch
            {
                CollisionData.SLOPE_16_8 or CollisionData.SLOPE_8_0 when sign < 0 => Physics.SlopeWalkingSpeed2,
                CollisionData.SLOPE_8_16 or CollisionData.SLOPE_0_8 when sign > 0 => Physics.SlopeWalkingSpeed2,
                >= CollisionData.SLOPE_16_12 and <= CollisionData.SLOPE_4_0 when sign < 0 => Physics.SlopeWalkingSpeed1,
                >= CollisionData.SLOPE_12_16 and <= CollisionData.SLOPE_0_4 when sign > 0 => Physics.SlopeWalkingSpeed1,
                _ => Physics.WalkingSpeed
            };
        }
        if (Walking && LandedOnSlope && LandedSlope.HCathetusSign == Velocity.X.Signal)
        {
            // X2 publishes the ice material in +$2E. Its descent is
            // driven by $0A7F, without the dry slope's walking bonus.
            if (Physics is MegaManX2PhysicsProfile && FootMaterial(resolveSlopeBase: true).IsSlipperySlope())
                return Physics.WalkingSpeed;

            RightTriangle slope = LandedSlope;
            FixedSingle ratio = slope.HCathetus / slope.VCathetus;

            if (ratio == 4)
                return Physics.SlopeWalkingSpeed1;

            if (ratio == 2)
                return Physics.SlopeWalkingSpeed2;
        }

        return Physics.WalkingSpeed;
    }

    private FixedSingle GetInitialJumpSpeed()
    {
        if (Walking)
        {
            if (baseHSpeed == Physics.SlopeWalkingSpeed1)
                return Physics.SlopeJumpSpeed1;

            if (baseHSpeed == Physics.SlopeWalkingSpeed2)
                return Physics.SlopeJumpSpeed2;
        }

        return Physics.JumpSpeed;
    }

    internal virtual void PlaySound(string name, bool ignoreUpdatesUntilFinished = false)
    {
        Engine.PlaySound(0, name, ignoreUpdatesUntilFinished);
    }

    protected override void OnBeforeMove(ref Vector origin)
    {
        Box limit = Engine.World.ForegroundLayout.BoundingBox;
        if (!CanGoOutOfCameraBounds && !CrossingBossDoor && !Engine.NoCameraConstraints && !Engine.Camera.NoConstraints)
        {
            var bounds = Engine.CameraConstraintsBox;
            // X1 and X2 clip integer X after the actors have moved.
            // Restricting the hitbox here would discard the player's fraction.
            limit &= Engine.Camera.UsesX1HorizontalFollow(this) || Engine.Camera.UsesX2HorizontalClip(this)
                ? new Box(limit.Left, bounds.Top, limit.Width, bounds.Height)
                : bounds;
        }

        Clamp(limit.ClipTop(-2 * BLOCK_SIZE).ClipBottom(-2 * BLOCK_SIZE), ref origin);
    }

    protected override void OnThink()
    {
        // $81:F5CF publishes +$3C after the player. $81:85AD checks
        // it only on a fresh jump edge after the wall test fails.
        bool whirlpoolJump = whirlpoolContact && Falling;
        if (!Engine.Paused) whirlpoolContact = false;
        // $08:95F7 reads the previous action before the first held
        // visit posts $18. The return visit still reads $18.
        if (!Engine.Paused)
        {
            x2ScannerHeldLastVisit = x2ScannerHeldAtEntry;
            x2ScannerHeldAtEntry = CaptureOwner is IX2ScannerCapture;
        }
        RecordX1ImpactContacts();
        // $08:C12D reads +$70 from the previous terrain pass. The beam
        // can re-enable the collider before it moves on this very visit.
        x2WetAtEntry = Engine.CurrentGame == Content.OriginalGame.X2 && CheckCollisionWithWorld && WorldCollider.Underwater;
        // A side stop retains the walking row and clears +$4F. $04:82D0
        // sets up idle before $82F8 can test support on the next visit.
        bool x3IdleFromWalk = x1RequestImage is >= 3 and <= 0x16 &&
            WalkingResumeUpdatesRemaining == 0 && UsesX3GroundPresentation ||
            PlayingX3Zero && x1RequestImage is 0x51 or >= 0x27 and <= 0x29 or >= 0x2C and <= 0x2E;
        // $04:82D0 also consumes the landing request before $82F8 can steer.
        bool x3IdleFromLanding = x1RequestImage is 0x1D or 0x26 && UsesX3LandingPresentation;
        bool x3IdleFromArm = X3GroundArmIdleRequest;
        bool initializeX3Idle = !Engine.Paused && Standing && x3WalkIdlePending &&
            (x1RequestImage == RecoilInitialImage && UsesX3RecoilClock ||
             x1RequestImage == 0 && x2MovementRequestTicks == 255 && UsesX3LandingPresentation ||
             x3IdleFromLanding || x3IdleFromWalk || x3IdleFromArm);
        bool holdWaitRequest = x1DefeatWaitRequested && X1ForcedWait && Standing;
        if (!Engine.Paused)
        {
            if (iceWait == IceWait.Released)
            {
                iceWait = IceWait.None;
                Velocity = Vector.NULL_VECTOR;
                RestartIdleAfterX3Wait();
            }
            BeginX2StandingPresentation();
            BeginX2LadderPresentation();
            x3IdleInitializing = x3WalkIdlePending && Standing && Physics is MegaManX3PhysicsProfile;
            x3WalkIdlePending = false;
            x1DefeatWaitRequested = false;
            if (!holdWaitRequest)
            {
                x1RequestImage = null;
                x1MovementRequestTicks = null;
            }
            x1EncounterFiringEntry = null;
            x3RepeatedKickAge = 0;
            horizontalDashRequestPose = null;
            x2HeldDashTicks = null;
            if (!PostDashing && !(RecoveringAirDash && UsesHorizontalAirClock))
                x2PostDashAge = null;
        }
        protectedDuringActorPass = startedRecoilProtection = false;
        if (X1VictoryActive)
        {
            base.OnThink();
            AdvanceX1Victory();
            return;
        }
        if (X2VictoryActive)
        {
            base.OnThink();
            AdvanceX2Victory();
            return;
        }
        if (X3VictoryActive)
        {
            base.OnThink();
            AdvanceX3Victory();
            return;
        }
        if (!HoldDoorLanding && resumeDoorIdle && !Engine.Paused)
        {
            resumeDoorIdle = false;
            // A room may return control before the boss requests a second
            // wait. Its new $1E must sample the current X2 support.
            if (!CrossingBossDoor && !InputLocked && Physics is MegaManX2PhysicsProfile)
                doorFloorReached = false;
            // An intervening room controller replaces the pending idle.
            // Grounded $1E keeps the restored VX without integrating it.
            if (waterIdlePending || sceneInputOwner?.Target is not { Alive: true, MarkedToRemove: false })
                Velocity = Vector.NULL_VECTOR;
            if (waterIdlePending)
            {
                // $04:D1EF was called after the previous player pass.
                // Consume idle before accepting another movement request.
                waterIdlePending = false;
                base.OnThink();
                return;
            }
        }
        if (CrossingBossDoor || HoldDoorLanding)
            AdvanceX1LockedCharge();
        // Opening holds the incoming cell. Once the panel releases the
        // animation, the door owns displacement but the walk row still
        // advances once per player visit, in either physics order.
        if (CrossingBossDoor && !doorLanding && state != PlayerState.DOOR_HOLD &&
            WalkingOnly && Animating && !Engine.Paused)
            AdvanceOriginalGunClock();
        if (CrossingBossDoor && !doorLanding && UsesX1ActionHolds)
        {
            // $18 and $1C both skip the movement controller and its dust.
            // Only the scrolling action advances the outgoing script.
            if (state != PlayerState.DOOR_HOLD && !Engine.Paused)
                AdvanceX1DoorScrollPose();
            base.OnThink();
            UpdateBusterChargeEffects();
            return;
        }
        if (Staggered)
        {
            x1StaggerVisit = true;
            base.OnThink();
            return;
        }
        if (EncounterHeld || HoldDoorLanding || CrossingBossDoor && doorLanding)
        {
            if (EncounterHeld || HoldDoorLanding && UsesX1ActionHolds)
                AdvanceX1StandPresentation();
            base.OnThink();
            return;
        }
        saberMotionPrepared=false;
        hadoukenMotionPrepared = false;
        bool sceneWasStanding = sceneControlPrepared && sceneControlPose == PlayerState.STAND;
        sceneControlPrepared = false;
        shoryukenMotionPrepared=false;
        AdvanceWaterMarker();
        RefreshSolidContacts();
        ApplyMagneticContacts(MagneticDrain);
        armorHeadMotionStopped = false;
        gigaMotionPrepared = false;
        AdvanceHelmetRecovery();
        nativeArmMotionPrepared = false;
        armorAirDashMotionPrepared = false;
        armMotionIntegrated = false;
        x2CrystalCorrection = default;
        skipWalkingTransitionMotion = false;
        skipIdleTransitionMotion = false;
        allowLadderMountAfterMotion = false;
        releasedAscentThisStep = false;
        x2FallInitializedThisStep = false;
        x3VehicleLaunchThisStep = false;
        bool originalLandingComplete = false;
        base.OnThink();
        if (!Engine.Paused && pendingX3ProjectileRecoil is Direction recoilDirection)
        {
            pendingX3ProjectileRecoil = null;
            // The actor can post $8E against its own trap. The held
            // image and zero velocity last through the contact pass.
            if (CaptureOwner is ICaptureActionPolicy { RecoilSource: not null }) ReleaseCaptureCore(false);
            DoHurtAnimationCore(recoilDirection, true, null);
            // The first $0E update prepares the impulse but does not move.
            if (TakingDamage)
                pendingFrozenRecoil = Velocity;
        }
        // X2 $08:9B7A..9B8A selects $06/02 without moving. Only that
        // visit is locked. Both dash admission ($BB65) and ordinary
        // steering and release ($985F..987B) see a jump on the next one.
        if (!Engine.Paused && UsesX2WallKickDispatch && GoingUp && WallJumpAge == Physics.WallJumpDuration + 1)
            WallJumping = false;
        jumpEntryGunPose = GetX1JumpEntryGunPose();
        AdvanceCommandDash();
        if (UpdateCapturedControl())
        {
            armorAirDashControl?.Cancel();
            return;
        }
        if (InputLocked && ForcedState == PlayerState.STAND && Standing)
        {
            if (X1ForcedWait && !holdWaitRequest && !Engine.Paused)
            {
                AdvanceX1LockedCharge();
                // $81:8B58 selects the neutral row on the first wait visit.
                if (Shooting)
                    EndFiringPose();
                AdvanceX1StandPresentation();
            }
            return;
        }
        bool vehicleLaunch = vehicleLaunchBeforeInput && jumping;
        vehicleLaunchBeforeInput = false;
        if (MountedVehicle is { } vehicle)
        {
            armorAirDashControl?.Cancel();
            if (!vehicle.Alive || vehicle.MarkedToRemove)
                DismountVehicle(Vector.NULL_VECTOR);
            else
            {
                Keys pressed = Keys & ~LastKeys;
                if (pressed.HasFlag(Keys.START))
                {
                    if (Engine.Paused)
                        Engine.ContinueGame();
                    else
                        Engine.PauseGame();
                }
                if (!Engine.Paused)
                {
                    var controller = (IPlayerVehicle)vehicle;
                    if (controller.AllowsWeaponSwitch && !pressed.HasFlag(Keys.START))
                        ReadWeaponSwitchInput(mounted: true);
                    controller.ReadRiderInput(this, Keys, pressed);
                }
                if (MountedVehicle != null || !jumping)
                    return;
                // X3 $03:A1E3 posts $86 before $04:845C runs. Steering and
                // release belong to this update, even on a one-tick pulse.
                vehicleLaunch = true;
                x3VehicleLaunchThisStep = Physics is MegaManX3PhysicsProfile;
            }
        }
        if (UpdateTriadCast() || UpdateRayCast() || UpdateGigaCrush())
            return;
        if (PrepareX2RematchArrival() || UpdateSceneControl())
            return;
        if (UpdateFightingTechnique())
            return;
        if(UpdateSaberAction())return;
        if (UpdateArmorHeadBonk())
            return;
        bool enteringFall = !Engine.Paused && initializeFallAfterTransition && Falling;
        bool enteringX3Fall = enteringFall &&
            Physics is MegaManX3PhysicsProfile && Engine.PlayerProfile.SourceGame == Content.OriginalGame.X3 &&
            !UsesX3DashRecoveryFallRow;
        if (!Engine.Paused && initializeFallAfterTransition)
        {
            // X2's $08/00 falling entry clears the old slide/ladder speed on
            // the following update, before ordinary gravity/air control resumes.
            if (X2WallKickFallRequest)
                jumping = WallJumping = false;
            if (Falling)
            {
                Velocity = Velocity.XVector;
                x2FallInitializedThisStep = Physics is MegaManX2PhysicsProfile;
            }
            initializeFallAfterTransition = false;
        }
        if (!Engine.Paused && initializeWalkingAfterTransition)
        {
            // $02/00 and $04/00 initialize their speeds before release/support.
            // The request update may retain speed or stop without displacement.
            if (Walking)
            {
                baseHSpeed = PreWalking ? Physics.PreWalkingSpeed : Physics.WalkingSpeed;
                if (PreWalking)
                    CurrentAnimation?.Start();
                else if (Physics is MegaManX2PhysicsProfile { UseOriginalWalkingStopTiming: true } &&
                    UsesOriginalWalkClock && !Shooting && !PressedShot && !charging && x1WalkGunRemaining == 0)
                {
                    // $08:97BA initializes the walking cell before side or
                    // direction checks. An immediate stop keeps its full time.
                    x1WalkGunRemaining = X1WalkingDurations[x1WalkGunFrame];
                }
                Velocity = (stateDirection == Direction.LEFT ? -baseHSpeed : baseHSpeed, 0);
            }
            initializeWalkingAfterTransition = false;
        }
        if (UpdateOriginalLadderMount())
            return;
        if (ReleaseUnsupportedLadder())
            return;
        if (UpdateOriginalTopLadderClimb())
            return;
        UpdateOriginalTopLadderDescent();
        if (initializeX3Idle && Standing)
        {
            InitializeX3IdleAfterRequest(x3IdleFromLanding || x3IdleFromWalk || x3IdleFromArm);
            return;
        }
        if (TakingDamage && AdvanceX23RecoilTransition())
            return;
        if (!Engine.Paused && TakingDamage && Physics is StrictMegaManXPhysicsProfile &&
            TakingDamageFrameCounter == RecoilTerminalAge)
        {
            // $81:869B..86A8 caps the incoming speed before testing the
            // marker. This visit skips both the floor response and gravity.
            Velocity = (Velocity.X, FixedSingle.Min(Velocity.Y, FixedSingle.FromSubpixels(0x580)));
            RecoverBodyBarrier();
            MakeInvincible(60, true);
            startedRecoilProtection = true;
            if (UsesX1Charge && Engine.SelectedSpecialWeapon == null)
                UpdateX1BusterInput();
            if (Landed)
            {
                SetStandState(0, false);
                skipIdleTransitionMotion = true;
                x1StandScript = StandScript.None;
                x1StandResumeTimer = 0;
            }
            else
            {
                TakingDamageFrameCounter = 0;
                SetState(PlayerState.FALL, 0);
                skipGroundSupportLossMotion = true;
            }
            return;
        }
        if (AdvanceScriptedDrop()) return;
        // $81:8568 samples the fall gun before $856B tests the previous
        // floor contact. The first landing visit can then jump or walk.
        byte? x1FallGun = Falling ? GetX1ControllerGunPose() : null;
        // X2 $08:BB49 checks the incoming action before $08:99B9 can
        // jump from the newly acquired floor. Fall ($08) cannot start
        // a ground dash on that visit, even when Jump is also pressed.
        bool x2FallContact = Physics is MegaManX2PhysicsProfile && Falling && Landed;
        ConsumeFloorContact();
        if (ConsumeCeilingContact())
            return;
        if (UpdateNativeArmFiringControl())
            return;
        if (UpdateArmorAirDash())
            return;
        // $81:894D dispatches before the outgoing dash checks jump,
        // support and cancellation. An already active post-dash never emits.
        if (Dashing && UsesX1MovementEffects)
            EmitX1DashDust();
        else if (Dashing)
            X3DashDust.Emit(this, ref x3DashDustCount);
        // X1 Rev 1 $81:896E checks the Jump edge before testing contact bit
        // $5E:04. Only the outgoing ground controller can accept this request.
        bool lostSupport = HasLostGroundSupport;
        // $08:96F2, $977B, $97E1 and $9CC3 use the incoming controller
        // before updating facing, support or the dash descriptor. Land
        // ($99B9) and dash recovery ($9DC1) go directly to $B9C8.
        bool roofBlocksJump = PressedJump && Physics is MegaManX2PhysicsProfile &&
            (Standing || Walking || Dashing) && X2GroundJumpHitsRoof();
        // X2 startup ($08:9775), walk ($97DB) and dash ($9CBD) test Jump
        // before support. Idle checks support first ($96D1) unless a fresh
        // dash has already selected the dash controller ($BBB8..BBC1).
        // X3 checks Jump before support while walking or dashing, but
        // its idle controller checks the floor first ($04:82F8).
        bool jumpBeforeSupportLoss = lostSupport && PressedJump && !roofBlocksJump && !BlockedUp &&
            (Physics is StrictMegaManXPhysicsProfile ||
                Physics is MegaManX2PhysicsProfile && (!Standing || PressedUnblockedDash) ||
                Physics is MegaManX3PhysicsProfile && !Standing);
        if (lostSupport && !jumpBeforeSupportLoss)
        {
            // $81:8295 has already advanced charge when the ground controller
            // sees the missing support ($81:8320/$81:8458) and requests fall.
            if (UsesStrictX1BusterControl)
            {
                x1ControllerGunPose = GetX1ControllerGunPose();
                UpdateX1BusterInput(advanceFiringPose: false);
                x1ControllerGunPose = null;
                UpdateX1ChargeEffects();
            }
            else if (Physics switch
            {
                MegaManX2PhysicsProfile => Engine.SelectedSpecialWeapon is { } weapon
                    ? weapon.ChargeGame == Content.OriginalGame.X2
                    : UsesNativeCharge || Engine.PlayerBuster is Players.MegaManX2BusterProfile,
                MegaManX3PhysicsProfile => UsesNativeCharge && NativeChargeGame == Content.OriginalGame.X3,
                _ => false
            })
            {
                // $08:9602 runs $08:BBD1 before dispatching the outgoing
                // ground action. $08:9CBA fires before $08:9CCF requests a
                // fall, including the base buster and special weapons.
                // X3 also calls $04:AB61 at $04:8207 before support is
                // checked (e.g. $04:8A81 on the last grounded dash tick).
                UpdateWeaponInput();
                UpdateBusterChargeEffects();
            }
            // $04:8422..842C uses this update's held directions against
            // the previous side contacts. Jump and weapon input already ran.
            // A matching side requests idle before $842F tests the floor.
            // $04:83B6..83BE has the same exit on the pre-walk row.
            if (UsesX3GroundPresentation && (WalkingOnly || PlayingX3Zero && PreWalking) &&
                Physics.UseOriginalWalkingStopTiming && !InputLocked && !Engine.Paused &&
                (Keys.HasLeft() && (PreviousHorizontalContact & Direction.LEFT) != 0 ||
                 Keys.HasRight() && (PreviousHorizontalContact & Direction.RIGHT) != 0))
            {
                SetStandState(0, false);
                StopAtWalkingContact();
                x3WalkIdlePending = true;
                return;
            }
            if (Dashing)
            {
                horizontalDashRequestPose = ReadHorizontalDashPose();
                x2HeldDashTicks = ActiveDashTicks;
                // $08:9CD5 calls dash-effect cleanup before requesting $08/00.
                SpriteEffect spark = dashSparkEffect;
                spark?.KillOnNextFrame();
                dashSparkEffect = null;
            }
            // $08:BEAE changes the live walk VX, leaving the $0178
            // air-control word at +$5C intact for $08:994D..$08:BEB3.
            // The support-loss request itself retains the previous VX.
            // X1 Rev 1 $81:8417 also writes $0178 to +$5C. $81:9662
            // retains the live slope speed until $81:85D5 calls $9982.
            if (WalkingOnly && Physics is (StrictMegaManXPhysicsProfile or MegaManX2PhysicsProfile))
                baseHSpeed = Physics.WalkingSpeed;
            jumping = false;
            WallJumping = false;
            SetState(PlayerState.FALL, 0);
            initializeFallAfterTransition = true;
            // $81:8320 consumes the missing support even when X does
            // not move. A shell can reacquire the feet later this tick.
            if (Physics is StrictMegaManXPhysicsProfile)
                WasLanded = false;
            skipGroundSupportLossMotion = true;
            return;
        }
        bool originalIdleLadderControl = Standing;
        bool originalIdleWalkingRequest = Physics.UseOriginalWalkingStartTiming && Standing && Landed;
        bool idleTurnBlockedByPreviousFacing = false;
        bool? idleProbeBlocked = null;
        bool delayWalkingRequestAfterTurn = !Engine.Paused && idleWallTurnPending;
        if (!Engine.Paused)
            idleWallTurnPending = false;
        // X2's global dash request runs before walking control ($08:BBB8..BBC1).
        // A newly accepted dash + jump therefore uses $08:BA14's prepared jump;
        // an already-held dash does not preempt the immediate walking-jump path.
        // X1 Rev 1 $81:9793 checks both walls in pre-walk ($02), even
        // while moving away. Full walk ($04) takes the ground dash path.
        bool reserveWallDash = Physics is StrictMegaManXPhysicsProfile && !Engine.Paused &&
            PressedDash && !commandDashStarted && (PreWalking || Falling || WallSliding || WallJumping) &&
            GetWallJumpDir() != Direction.NONE;
        if (reserveWallDash)
            commandWallDashRemaining = 10;
        bool dashPreemptsWalkingJump = !reserveWallDash && !x2FallContact && PressedUnblockedDash;
        // X3 $04:A9BF checks the incoming action before movement can
        // change it. $A93F admits idle, startup, walk and landing only.
        bool x3GroundDashRequest = dashPreemptsWalkingJump && !commandDashStarted &&
            UsesX3GroundPresentation && (Standing || Walking || Landing);
        bool walkingJumpOnEntry = Physics.LaunchWalkingJumpImmediately && WalkingOnly && (Landed || jumpBeforeSupportLoss) && !dashPreemptsWalkingJump;
        FixedSingle walkingJumpSpeed = Velocity.X;
        FixedSingle walkingJumpImpulse = GetInitialJumpSpeed();
        if (!Engine.Paused && (Physics.UseOriginalDashStopTiming || Physics.UseOriginalWalkingStopTiming || Physics.UseOriginalLandingTiming) && Standing && Landed)
            Velocity = Physics.UseOriginalLandingTiming ? Vector.NULL_VECTOR : Velocity.YVector;

        if (Engine.Paused)
        {
            if (PressedStart)
            {
                Engine.ContinueGame();
                ConsumeFloorContact();
            }
        }
        else if (ScriptedWalking)
        {
            if (!Landed)
                return;

            var dest = ScriptedWalkingDestination;
            if (dest.X < Origin.X)
            {
                if (!ScriptedWalkingLeft)
                {
                    ScriptedWalking = false;
                    ScriptedWalkingEnd?.Invoke();
                }
                else
                {
                    TryMoveLeft();
                }
            }
            else if (dest.X > Origin.X)
            {
                if (ScriptedWalkingLeft)
                {
                    ScriptedWalking = false;
                    ScriptedWalkingEnd?.Invoke();
                }
                else
                {
                    TryMoveRight();
                }
            }
            else
            {
                ScriptedWalking = false;
                ScriptedWalkingEnd?.Invoke();
            }
        }
        else if (!CrossingBossDoor && !Dying && !teleporting && !VictoryPosing)
        {
            var x1Landing = X1LandingPresentation;
            var controllerGunPose = (Landing ? x1FallGun : null) ?? GetX1ControllerGunPose();
            var x2AirPose = X2AirGunPose();
            var x2GroundPose = ReadX2GroundGunPose();
            var dashPose = ReadHorizontalDashPose();
            var dashTicks = ActiveDashTicks;
            // X2 $08:9AA7 and X3 $04:8858 restore the retained wall on
            // the first preparation visit, after the request has fired.
            if (X23WallKickRequest)
                Direction = stateDirection;
            var x2Contact = ReadX2ContactShot();
            var kickWall = Direction.NONE;
            frameCounter++;
            // X1 Rev 1 $81:9793 accepts dash before the idle dispatcher.
            // $81:8340 requests jump before $834D decrements +4F and $8353
            // samples the new facing. Blocked requests still run idle control.
            bool x1IdleDash = Physics is StrictMegaManXPhysicsProfile && Standing && PressedDash && !commandDashStarted && Landed;
            // X2 $08:96F8 and the button dash path at $9CCC both
            // request jump before $96FB decrements +$4F or $9701
            // turns X. $9834 reads direction on the first moving ascent.
            // $04:831F also returns before $04:8328 turns the pilot.
            bool jumpBeforeIdleTurn = (PlayingX3Zero || Physics is StrictMegaManXPhysicsProfile ||
                Physics is MegaManX2PhysicsProfile { UseOriginalDashStopTiming: true } && !commandDashStarted) &&
                Standing && PressedJump && Landed && !roofBlocksJump && !BlockedUp;
            if (Physics.UseOriginalWalkingResumeTiming && Standing && WalkingResumeUpdatesRemaining > 0 &&
                !x3IdleInitializing && !jumpBeforeIdleTurn && !(Physics is StrictMegaManXPhysicsProfile && dashPreemptsWalkingJump))
                WalkingResumeUpdatesRemaining--;

            if (Velocity.X != 0)
                lastMovingFrame = frameCounter;

            if (spawning)
            {
                if (!spawnSoundPlayed)
                {
                    PlaySound("X Fade In");
                    spawnSoundPlayed = true;
                }

                if (LatchTeleportContact)
                {
                    // X3 $04:9216 decrements +64 then tests bit 2 of +5E.
                    // X2 $08:A60A/$08:C31D follows the same order as X1.
                    // $81:8A25 samples the previous contact ($5E) before
                    // movement. $81:9D67 checks the decremented $64 later
                    // in the same update, so the final step can hit the floor.
                    if (spawnCollisionUpdatesRemaining > 0)
                        spawnCollisionUpdatesRemaining--;
                    if (state == PlayerState.SPAWN && CheckCollisionWithWorld && WasLanded)
                        SetState(PlayerState.SPAWN_END, 1);
                    CheckCollisionWithWorld = CheckCollisionWithSolidSprites = spawnCollisionUpdatesRemaining == 0;
                }
                else if (spawnCollisionUpdatesRemaining > 0)
                {
                    spawnCollisionUpdatesRemaining--;
                    CheckCollisionWithWorld = false;
                    CheckCollisionWithSolidSprites = false;
                }
                else if (!CheckCollisionWithWorld)
                {
                    // The checkpoint countdown already selects which platforms to
                    // pass through. A floor at its expiry is valid support, not
                    // another platform to ignore (notably X1's intro checkpoint).
                    CheckCollisionWithWorld = true;
                    CheckCollisionWithSolidSprites = true;
                    // Restored support can stop vertical integration before a
                    // sweep occurs, so it must also finish the descending beam.
                    if (Landed)
                        OnLanded();
                }
            }
            else
            {
                CheckCollisionWithWorld = true;
                CheckCollisionWithSolidSprites = true;
            }

            // A missing floor must not leave a descending teleport alive forever.
            // Keep the ordinary abyss boundary and the no-clip exemption during spawn.
            if (!NoClip && Origin.Y >= Engine.Camera.Top + SCENE_SIZE)
            {
                if (TryRecoverGodFromAbyss())
                    return;
                DeadByAbiss = true;
                Die();
                return;
            }

            if (NoClip)
            {
                if (spawning) Engine.ReleaseArrivalCameraTop();
                spawning = false;

                bool mirrored = false;
                Direction direction = PressingLeft ? Direction.LEFT : PressingRight ? Direction.RIGHT : Direction.NONE;
                if (direction != Direction.NONE && direction != Direction)
                {
                    mirrored = true;
                    Direction = direction;
                    RefreshAnimation();
                }

                baseHSpeed = PressingDash ? NO_CLIP_SPEED_BOOST : NO_CLIP_SPEED;
                Velocity = new Vector(mirrored ? 0 : PressingLeft ? -baseHSpeed : PressingRight ? baseHSpeed : 0, PressingUp ? -baseHSpeed : PressingDown ? baseHSpeed : 0);
                SetAirStateAnimation();
            }
            else if (!spawning)
            {
                Direction lastDirection = Direction;
                // X2 dispatches the idle dash before $08:B96A reads a new facing.
                // $08:BE74 keeps the old signed speed, then $08:C2ED cancels
                // opposite input into post-dash before the first displacement.
                // X1 $81:9777 probes the incoming side before the turn.
                // $81:9D24 also stops that dash before any displacement.
                // X2 checks the incoming side before turning. A blocked
                // button edge cannot start a dash on the newly open side.
                bool blockedX2IdleDash = Physics is MegaManX2PhysicsProfile && Standing && Landed &&
                    PressedDash && !PressedUnblockedDash;
                bool idleDashReversal = (Physics is MegaManX2PhysicsProfile && !blockedX2IdleDash || x1IdleDash && dashPreemptsWalkingJump) &&
                    Physics.UseOriginalDashStopTiming &&
                    Standing && PressedDash && !PressedJump &&
                    (lastDirection == Direction.LEFT ? Keys.HasRight() : Keys.HasLeft()) && Landed;
                if (Physics.UseOriginalWalkingStopTiming && Standing && Landed && !InputLocked && !idleDashReversal && !jumpBeforeIdleTurn)
                {
                    // X2 idle control updates facing from current hardware input
                    // before the gun request, even while movement entry is stationary.
                    bool oldFacingBlocked = lastDirection == Direction.LEFT ? BlockedLeft : BlockedRight;
                    // X2 $08:9706 and Zero $04:8328 use the old +$11
                    // for the side probe even when turning into a wall.
                    if (PlayingX3Zero || Physics is MegaManX2PhysicsProfile)
                        idleProbeBlocked = oldFacingBlocked;
                    if (Keys.HasLeft())
                        Direction = Direction.LEFT;
                    else if (Keys.HasRight())
                        Direction = Direction.RIGHT;
                    // $08:D60C tests the preceding sprite orientation, whereas
                    // B96A has already selected the requested/gun direction.
                    if (Direction != lastDirection && oldFacingBlocked && !PressedJump && (!PressedDash || blockedX2IdleDash))
                    {
                        if (Physics.UseOriginalWalkingStartTiming)
                            idleTurnBlockedByPreviousFacing = true;
                        else
                            idleWallTurnPending = true;
                    }
                    if (Direction != lastDirection)
                        RefreshAnimation();
                }

                // $08:B613 posts idle at the end of a celebration. The
                // next ordinary visit runs $08:96C0 even when the scene
                // already projected STAND while holding the dash magnitude.
                if (baseHSpeed == Physics.PreWalkingSpeed ||
                    Physics is MegaManX2PhysicsProfile && Standing && (baseHSpeed == 0 || sceneWasStanding))
                    baseHSpeed = Physics.WalkingSpeed;

                if (TakingDamage)
                {
                    TakingDamageFrameCounter++;
                    if (Physics is StrictMegaManXPhysicsProfile && X1HurtPulse.Triggered(TakingDamageFrameCounter) &&
                        RecoilWallSide == Direction.NONE)
                        X1HurtPulse.Emit();
                    // $08:9A74 branches around $08:C232 with Body.
                    else if (TakingDamageFrameCounter == 5 && Physics is MegaManX2PhysicsProfile &&
                        UsesX23RecoilClock && Engine.CurrentGame == Content.OriginalGame.X2 && !UsesBodyRecoil)
                        X2RecoilSpark.Emit(this);
                    else if (UsesX3MovementFlashes && X3RecoilPresentation is { Index: 4 })
                        X3RecoilSpark.Emit(this);
                }
                else
                {
                    if (!IsDamageImmune && !UsesX1CarriedCeiling)
                    {
                        if (LandedOnLethalSpike)
                        {
                            Die();
                            return;
                        }

                        if (LandedOnNonLethalSpike)
                        {
                            Hurt(this, NonLethalSpikeDamage);
                            return;
                        }
                    }

                    if (Physics.UseOriginalLandingTiming && Landing && --landingFramesRemaining <= 0)
                    {
                        // $08:99AA..99B0 completes landing before reading Jump or
                        // walking input. Its idle request retains incoming speed.
                        WalkingResumeUpdatesRemaining = 0;
                        SetStandState(0, false);
                        HoldLandingPose();
                        skipIdleTransitionMotion = true;
                        // The buffered idle input must still request walking on
                        // the following update before initialization can move.
                        idleWallTurnPending = true;
                        originalLandingComplete = true;
                    }

                    FixedSingle? x2FallSpeed = UsesX2WallKickDispatch && Falling && !WallJumping &&
                        !x2FallInitializedThisStep ? Velocity.X : null;
                    bool activeGroundDash = Dashing && Landed && UsesX2OrX3GroundDashControl;
                    bool originalPostDash = Physics.UseOriginalDashStopTiming && PostDashing && Landed;
                    // X3 $04:A999 checks the incoming action before $8B30.
                    // Neither $A93F nor $A95B admits $20, even on the visit
                    // that requests walking. Keep the button edge consumed.
                    bool recoveringX3Dash = originalPostDash && UsesX3GroundDashControl;
                    if (originalPostDash)
                        UpdateOriginalPostDash();

                    if (!idleDashReversal && !jumpBeforeIdleTurn && !jumpBeforeSupportLoss && !commandDashStarted && !originalLandingComplete && !WallJumping && !(Physics.UseOriginalWallSlideTiming && WallSliding) && !originalPostDash)
                    {
                        // X2 $08:9CBD and X3 $04:8A6F test Jump before dash
                        // continuation. Neither runs walking's facing update.
                        if (!OnLadder && !activeGroundDash)
                        {
                            // $08:975A initializes the signed speed once. During
                            // $02/02 a reversal changes facing, but $08:97BA
                            // only reselects velocity on the first walking step.
                            if (PreWalking && Landed && UsesOriginalWalkClock &&
                                Physics is MegaManX2PhysicsProfile { UseOriginalWalkingStartTiming: true } &&
                                (PressingLeft || PressingRight))
                            {
                                // $08:9784 checks the previous sweep before
                                // changing heading or advancing the startup.
                                if ((!PressedJump || BlockedUp) &&
                                    (PressingLeft && (PreviousHorizontalContact & Direction.LEFT) != 0 ||
                                     PressingRight && (PreviousHorizontalContact & Direction.RIGHT) != 0))
                                {
                                    SetStandState(0, false);
                                    StopAtWalkingContact();
                                }
                                else
                                    Direction = PressingLeft ? Direction.LEFT : Direction.RIGHT;
                            }
                            else if (PressingLeft && !idleTurnBlockedByPreviousFacing)
                            {
                                Direction = Direction.LEFT;

                                bool mirrored = false;
                                if (lastDirection == Direction.RIGHT && !WalkingRight && !DashingRight)
                                {
                                    mirrored = (Physics.PauseOnAirTurn || Physics.PauseOnGroundTurn && Landed) && !(Physics.UseOriginalLandingTiming && Landing);
                                    RefreshAnimation();
                                }

                                if (Standing || PostDashing || WalkingRight || DashingRight || Physics.UseOriginalLandingTiming && Landing)
                                {
                                    baseHSpeed = Standing && (Physics.UseOriginalWalkingResumeTiming
                                        ? WalkingResumeUpdatesRemaining == 0
                                        : frameCounter - lastMovingFrame > Physics.WalkingSpeedPreservationFrames)
                                        ? Physics.PreWalkingSpeed : Landing && Physics is StrictMegaManXPhysicsProfile
                                            ? GetDirectionalWalkingSpeed(-1) : Physics.WalkingSpeed;
                                    TryMoveLeft(mirrored, idleProbeBlocked: idleProbeBlocked);
                                    if ((delayWalkingRequestAfterTurn || originalIdleWalkingRequest) && Walking)
                                    {
                                        Velocity = Vector.NULL_VECTOR;
                                        initializeWalkingAfterTransition = true;
                                        if (PreWalking)
                                            CurrentAnimation?.Stop();
                                    }
                                }
                                else if (Landed && (WalkingLeftOnly || PlayingX3Zero && PreWalking &&
                                    (!PressedJump || BlockedUp) && (PreviousHorizontalContact & Direction.LEFT) != 0))
                                {
                                    baseHSpeed = GetWalkingSpeed();
                                    TryMoveLeft();
                                }
                                else if (!Landed)
                                {
                                    if (!Physics.UseOriginalWallSlideTiming && BlockedLeft && !Jumping && !GoingUp && GetWallJumpDir() == Direction.LEFT)
                                    {
                                        if (!WallSliding)
                                        {
                                            Velocity = (PressingLeft ? -baseHSpeed : PressingRight ? baseHSpeed : 0, 0);
                                            wallSlideFrameCounter = 0;
                                            SetState(PlayerState.WALL_SLIDE, Direction.LEFT, 0);
                                            PlaySound("X Land");
                                        }
                                        else if (!WallJumping)
                                        {
                                            TryMoveLeft(mirrored);
                                        }
                                    }
                                    else if (!WallJumping)
                                    {
                                        TryMoveLeft(mirrored);
                                    }
                                }
                            }
                            else if (PressingRight && !idleTurnBlockedByPreviousFacing)
                            {
                                Direction = Direction.RIGHT;

                                bool mirrored = false;
                                if (lastDirection == Direction.LEFT && !WalkingLeft && !DashingLeft)
                                {
                                    mirrored = (Physics.PauseOnAirTurn || Physics.PauseOnGroundTurn && Landed) && !(Physics.UseOriginalLandingTiming && Landing);
                                    RefreshAnimation();
                                }

                                if (Standing || PostDashing || WalkingLeft || DashingLeft || Physics.UseOriginalLandingTiming && Landing)
                                {
                                    baseHSpeed = Standing && (Physics.UseOriginalWalkingResumeTiming
                                        ? WalkingResumeUpdatesRemaining == 0
                                        : frameCounter - lastMovingFrame > Physics.WalkingSpeedPreservationFrames)
                                        ? Physics.PreWalkingSpeed : Landing && Physics is StrictMegaManXPhysicsProfile
                                            ? GetDirectionalWalkingSpeed(1) : Physics.WalkingSpeed;
                                    TryMoveRight(mirrored, idleProbeBlocked: idleProbeBlocked);
                                    if ((delayWalkingRequestAfterTurn || originalIdleWalkingRequest) && Walking)
                                    {
                                        Velocity = Vector.NULL_VECTOR;
                                        initializeWalkingAfterTransition = true;
                                        if (PreWalking)
                                            CurrentAnimation?.Stop();
                                    }
                                }
                                else if (Landed && (WalkingRightOnly || PlayingX3Zero && PreWalking &&
                                    (!PressedJump || BlockedUp) && (PreviousHorizontalContact & Direction.RIGHT) != 0))
                                {
                                    baseHSpeed = GetWalkingSpeed();
                                    TryMoveRight();
                                }
                                else if (!Landed)
                                {
                                    if (!Physics.UseOriginalWallSlideTiming && BlockedRight && !Jumping && !GoingUp && GetWallJumpDir() == Direction.RIGHT)
                                    {
                                        if (!WallSliding)
                                        {
                                            Velocity = (PressingLeft ? -baseHSpeed : PressingRight ? baseHSpeed : 0, 0);
                                            wallSlideFrameCounter = 0;
                                            SetState(PlayerState.WALL_SLIDE, Direction.RIGHT, 0);
                                            PlaySound("X Land");
                                        }
                                        else if (!WallJumping)
                                        {
                                            TryMoveRight(mirrored);
                                        }
                                    }
                                    else if (!WallJumping)
                                    {
                                        TryMoveRight(mirrored);
                                    }
                                }
                            }
                            else
                            {
                                if (Landed)
                                {
                                    if (!Standing && !Dashing)
                                    {
                                        bool originalWalkingStop = Physics.UseOriginalWalkingStopTiming && Walking;
                                        // X1 Rev 1 $81:8439..8448 accepts the walking jump
                                        // before a release can write ten to +$4F at $8468.
                                        if (Physics.UseOriginalWalkingResumeTiming && (WalkingLeftOnly || WalkingRightOnly) &&
                                            !(Physics is StrictMegaManXPhysicsProfile && walkingJumpOnEntry && PressedJump && !BlockedUp))
                                        {
                                            WalkingResumeUpdatesRemaining = Physics.WalkingSpeedPreservationFrames;
                                            x3WalkIdlePending = Physics is MegaManX3PhysicsProfile;
                                        }
                                        // $08:99AB's landing animation retains both
                                        // incoming speeds until idle initialization.
                                        if (!WallJumping && !originalWalkingStop && !(Physics.UseOriginalLandingTiming && Landing))
                                            Velocity = new Vector(0, Velocity.Y);

                                        if (!Landing && !PostDashing)
                                        {
                                            // X2 $08:9803..980C returns through $B9B4 before movement,
                                            // changing to idle without clearing the incoming stored speed.
                                            SetStandState(0, !originalWalkingStop);
                                            skipIdleTransitionMotion = originalWalkingStop;
                                        }
                                    }
                                }
                                else
                                {
                                    if (!WallJumping)
                                        Velocity = new Vector(0, Velocity.Y);

                                    SetAirStateAnimation();
                                }
                            }
                        }

                        if (PressingUp && !(Physics.UseOriginalLandingTiming && Landing))
                        {
                            if (OnLadderOnly)
                            {
                                if (!Shooting)
                                {
                                    Box ladderCollisionBox = Physics.UseOriginalLadderTiming
                                        ? new Box(Origin.RoundToFloor() + LadderProbeOffset, 1, 1)
                                        : Hitbox.ClipTop(HITBOX.Height - 5);
                                    CollisionFlags flags = Engine.World.GetCollisionFlags(ladderCollisionBox, CollisionFlags.NONE, CheckCollisionWithWorld, CheckCollisionWithSolidSprites, this);
                                    if (flags.HasFlag(CollisionFlags.TOP_LADDER))
                                    {
                                        if (!TopLadderClimbing && !TopLadderDescending)
                                        {
                                            if (!Physics.UseOriginalLadderTiming)
                                            {
                                                Box collisionBox = CollisionBox;
                                                worldCollider.Box = collisionBox + Physics.LadderMoveOffset * Vector.UP_VECTOR;
                                                worldCollider.AdjustOnTheFloor(MAP_SIZE);
                                                Vector delta = worldCollider.Box.Origin - collisionBox.Origin;
                                                worldCollider.Box = collisionBox;
                                                Origin += delta;
                                                Velocity = Vector.NULL_VECTOR;
                                            }
                                            else
                                                // Native ladder control selects VY before requesting
                                                // top exit; the request itself does not move X.
                                                Velocity = new Vector(0, -EffectiveLadderSpeed);
                                            SetState(PlayerState.TOP_LADDER_CLIMB, 0);
                                        }
                                    }
                                    else if (!TopLadderClimbing && !TopLadderDescending)
                                    {
                                        if (LadderAscentBlocked())
                                        {
                                            Velocity = Vector.NULL_VECTOR;
                                            CurrentAnimation?.Stop();
                                        }
                                        else
                                        {
                                            Velocity = new Vector(0, -EffectiveLadderSpeed);
                                            CurrentAnimation?.Start();
                                        }
                                    }
                                }
                            }
                            else if (!OnLadder && !Physics.UseOriginalLadderTiming)
                            {
                                if (TryGetLadderMountOrigin(out Vector mountOrigin))
                                {
                                    Origin = mountOrigin;
                                    jumping = false;
                                    WallJumping = false;
                                    SetState(PlayerState.PRE_LADDER_CLIMB, 0);
                                    if (!Physics.UseOriginalLadderTiming)
                                        Velocity = Vector.NULL_VECTOR;
                                }
                            }
                        }
                        else if (PressingDown && !(Physics.UseOriginalLandingTiming && Landing))
                        {
                            if (OnLadderOnly)
                            {
                                if (!Shooting)
                                {
                                    SpriteCollider collider = WorldCollider;
                                    if (collider.Landed && !PlayingX3Zero)
                                    {
                                        if (!Standing)
                                            SetState(PlayerState.LAND, 0);
                                    }
                                    else
                                    {
                                        Box ladderCollisionBox = Hitbox.ClipTop(15);
                                        CollisionFlags flags = Engine.World.GetCollisionFlags(ladderCollisionBox, CollisionFlags.NONE, CheckCollisionWithWorld, CheckCollisionWithSolidSprites, this);
                                        // X2 has already validated the native center anchor above.
                                        // Its downward controller does not test this legacy hitbox strip.
                                        if (!Physics.UseOriginalLadderTiming && !flags.HasFlag(CollisionFlags.LADDER))
                                        {
                                            if (Landed)
                                            {
                                                if (!Standing)
                                                    SetState(PlayerState.LAND, 0);
                                            }
                                            else if (!TopLadderClimbing && !TopLadderDescending)
                                            {
                                                Velocity = Vector.NULL_VECTOR;
                                                SetAirStateAnimation();
                                            }
                                        }
                                        else if (!TopLadderClimbing && !TopLadderDescending)
                                        {
                                            Velocity = new Vector(0, EffectiveLadderSpeed);
                                            CurrentAnimation?.Start();
                                        }
                                    }
                                }
                            }
                            // Native walking has no Down ladder probe. A walking
                            // release requests idle first; idle tests Down next tick.
                            else if ((!Physics.UseOriginalLadderTiming || originalIdleLadderControl && Landed) &&
                                LandedOnTopLadder && !TopLadderDescending && !TopLadderClimbing &&
                                (!Physics.UseOriginalLadderTiming || IsCenteredOnTopLadder()))
                            {
                                Velocity = Vector.NULL_VECTOR;

                                if (!Physics.UseOriginalLadderTiming)
                                {
                                    SpriteCollider collider = WorldCollider;
                                    var lastOrigin = collider.Box.Origin;
                                    collider.AdjustOnTheLadder();
                                    Vector delta = collider.Box.Origin - lastOrigin;
                                    Origin += delta;
                                }

                                SetState(PlayerState.TOP_LADDER_DESCEND, 0);
                            }
                        }
                        else if (OnLadderOnly)
                        {
                            Velocity = Vector.NULL_VECTOR;
                            CurrentAnimation.Stop();
                        }
                    }

                    if (!originalLandingComplete && PressedJump && !roofBlocksJump && !TopLadderClimbing && !TopLadderDescending)
                    {
                        SpriteCollider worldCollider = WorldCollider;
                        SpriteCollider spriteCollider = SpriteCollider;

                        // Late solid controllers report support without inserting geometry
                        // into the sweep. Use the same contact that allowed ground movement.
                        bool groundContact = UsesDeferredWorldFloorContact || HasSolidContact(Direction.DOWN)
                            ? Landed : worldCollider.Landed || spriteCollider.Landed;
                        bool splashJump = !jumpBeforeSupportLoss && !groundContact &&
                            Physics is MegaManX2PhysicsProfile or MegaManX3PhysicsProfile &&
                            (worldCollider.TouchingWaterSurface || spriteCollider.TouchingWaterSurface) && !CanWallJump;
                        if (jumpBeforeSupportLoss || groundContact || splashJump || whirlpoolJump && !CanWallJump)
                        {
                            if (splashJump)
                            {
                                // X2 retains the airborne speed even after the dash button
                                // is released. X3 starts a fresh jump at walking speed.
                                if (Physics is MegaManX3PhysicsProfile) baseHSpeed = Physics.WalkingSpeed;
                            }
                            else if (Physics.PrepareGroundJumpImpulse)
                            {
                                // $08:BA14 selects dash air speed only after an
                                // accepted dash. Holding a rejected wall-facing
                                // request must keep the ordinary jump's +5C speed
                                // when the engine's held-dash extension is disabled.
                                baseHSpeed = Dashing || Physics is MegaManX2PhysicsProfile && PostDashing ||
                                    dashPreemptsWalkingJump || Physics.AllowHeldDashGroundJumps && PressingDash
                                    ? Physics.DashSpeed : Physics.WalkingSpeed;
                            }
                            else if (Physics.AllowHeldDashGroundJumps && PressingDash)
                                baseHSpeed = Physics.DashSpeed;

                            if (!BlockedUp || X2FieldGroundJump)
                            {
                                jumping = true;
                                jumpingFrames = 0;
                                immediateWalkingJump = walkingJumpOnEntry;
                                // A fresh dash and jump can leave the dash controller on its first visit.
                                if (Physics is StrictMegaManXPhysicsProfile && dashPreemptsWalkingJump)
                                {
                                    x1DashShotArmed = true;
                                    // Rev 1 $81:9777 accepts ground states $00/$02/$04/$0A.
                                    // $81:8929 selects the first dash cell before firing
                                    // at $895A and requesting $06/00 via $896E.
                                    if (Standing || Walking || Landing)
                                    {
                                        dashPose = X2DashPose(0);
                                        dashTicks = 2; // $AF:A4BB and $AF:A4D1 have not advanced.
                                        controllerGunPose = jumpEntryGunPose = dashPose;
                                    }
                                }
                                else if (Physics is MegaManX2PhysicsProfile && dashPreemptsWalkingJump &&
                                    (x2GroundPose.HasValue || commandDashStarted && Dashing))
                                {
                                    // X2 $08:9C88 selects the first dash cell before the
                                    // gun request at $9CBA and the jump edge at $9CBD.
                                    dashPose = X2DashPose(0);
                                    dashTicks = 2;
                                }
                                else if (x3GroundDashRequest)
                                {
                                    PlayGroundDashSound();
                                    // $04:8A46 selects the dash row before $A74A
                                    // requests jump. Neither path ticks $3F:D03E/D06E.
                                    dashPose = X2DashPose(0);
                                    dashTicks = 2;
                                }
                            }
                            else if (Velocity.Y < 0)
                            {
                                Velocity = Velocity.XVector;
                            }
                        }
                        else if (OnLadder)
                        {
                            if (Physics.UseOriginalLadderTiming)
                            {
                                // $08:B378..B380 requests falling after ladder control
                                // has selected this update's VY. $08/00 clears it next tick.
                                baseHSpeed = Physics.WalkingSpeed;
                                SetState(PlayerState.FALL, 0);
                                initializeFallAfterTransition = true;
                                skipLadderMountMotion = true;
                            }
                            else
                            {
                                Velocity = Vector.NULL_VECTOR;
                                SetAirStateAnimation();
                            }
                        }
                        else if (BlockedUp && Velocity.Y < 0)
                        {
                            Velocity = Velocity.XVector;
                        }
                        // X2 $08:9A99..9B16 prepares the kick without testing
                        // fresh Jump. Only $10/04 ($08:9B2F) admits another
                        // request, after update6 has prepared the impulse.
                        else if ((!WallJumping || wallJumpFrameCounter >= (Physics.UseOriginalWallJumpTiming ? 6 : 3)) && HasWallJumpHeadroom())
                        {
                            Direction wallJumpDir = GetWallJumpDir();
                            if (wallJumpDir != Direction.NONE)
                            {
                                if (!IsDamageImmune)
                                {
                                    if (RequestX1SpikeRecoil(wallJumpDir))
                                        return;

                                    if (wallJumpDir == Direction.RIGHT)
                                    {
                                        if (TouchingLethalSpikeRight)
                                        {
                                            Die();
                                            return;
                                        }

                                        if (TouchingNonLethalSpikeRight)
                                        {
                                            // X2 $08:9915 and X3 $04:8550 apply damage on
                                            // a successful probe even without steering.
                                            // X1 $81:967C requests only the hurt pose.
                                            if (!PressingRight && Physics is not (MegaManX2PhysicsProfile or MegaManX3PhysicsProfile))
                                                DoHurtAnimation();
                                            else
                                                Hurt(this, NonLethalSpikeDamage);

                                            return;
                                        }
                                    }
                                    else
                                    {
                                        if (TouchingLethalSpikeLeft)
                                        {
                                            Die();
                                            return;
                                        }

                                        if (TouchingNonLethalSpikeLeft)
                                        {
                                            if (!PressingLeft && Physics is not (MegaManX2PhysicsProfile or MegaManX3PhysicsProfile))
                                                DoHurtAnimation();
                                            else
                                                Hurt(this, NonLethalSpikeDamage);

                                            return;
                                        }
                                    }
                                }

                                // $08:9BB9 initializes slide speeds before $9C20
                                // accepts Jump on the slide's first controller update.
                                if (Physics.UseOriginalWallSlideTiming && WallSliding && wallSlideFrameCounter == 0)
                                    PrepareOriginalWallSlideSpeeds();
                                // X2 $08:9B40/9B59 and X3 $04:890B exit before
                                // advancing the current kick. Its cell survives $10/00.
                                if (WallJumping && wallJumpFrameCounter >= 6 && wallJumpFrameCounter <= Physics.WallJumpDuration &&
                                    UsesX23WallKickDispatch)
                                {
                                    x3RepeatedKickAge = (byte)wallJumpFrameCounter;
                                    x3RepeatedKickShooting = Shooting;
                                }
                                // A re-kick through $08:BA47 also retains +$2F.
                                if (!UsesX2WallKickDispatch || x3RepeatedKickAge == 0)
                                    wallKickFromSlide = WallSliding;
                                if (UsesX1MovementEffects || UsesX3MovementFlashes)
                                    x1WallKickOffset = WallProbeOffset(wallJumpDir);
                                WallJumping = true;
                                BreakArmorBootTerrain(wallJumpDir);
                                wallJumpFrameCounter = 0;
                                if (Physics is StrictMegaManXPhysicsProfile)
                                    x1DashShotArmed = false; // $81:9693 precedes the wall impulse.
                                // X1 $81:9690, X2 $08:BA50 and X3 $04:A786 store the wall in +$4F.
                                // The outgoing fall can still face away from it.
                                if (UsesX1WallKickDispatch || UsesX23WallKickDispatch)
                                    kickWall = wallJumpDir;
                                if (UsesX2WallKickDispatch || (UsesX23WallKickDispatch && Falling))
                                    Direction = lastDirection;
                                else if (Physics is not StrictMegaManXPhysicsProfile { UseOriginalWalkingResumeTiming: true })
                                    Direction = wallJumpDir;
                                // $08:BA4D..BA50 reuses idle's +4F counter as the
                                // retained wall-facing direction. A slide that reaches
                                // the floor can return to idle with that byte intact.
                                if (Physics.UseOriginalWalkingResumeTiming)
                                    WalkingResumeUpdatesRemaining = wallJumpDir == Direction.RIGHT ? 0x40 : 0;
                                // X2 active fall accepts a kick at $08:98E8..9928
                                // before $994D clears VX for steering. The impulse
                                // replaces VX and +$5C together at $9B06..9B10.
                                if (x2FallSpeed.HasValue)
                                    Velocity = (x2FallSpeed.Value, Velocity.Y);
                                else if (!UsesX2WallKickDispatch)
                                    baseHSpeed = HasWallDashImpulse ? Physics.DashSpeed : Physics.WalkingSpeed;
                                else if (WallSliding)
                                    baseHSpeed = Physics.WalkingSpeed; // $08:9BC4, before slide-to-kick admission.

                                jumping = true;
                                jumpingFrames = 0;
                                if (!Physics.UseOriginalWallJumpTiming)
                                    Velocity = Vector.NULL_VECTOR;
                            }
                        }
                    }

                    if (!OnLadder && !WallJumping && !initializeFallAfterTransition)
                    {
                        // X2 $08:C2FC and X3 $04:B55A use this visit's +$37.
                        // Command dashes already test held forward in PressingDash.
                        bool reverseButtonDash = activeGroundDash && !commandDashActive &&
                            (DashingLeft ? Keys.HasRight() : Keys.HasLeft());
                        if (PressingDash && !reverseButtonDash)
                        {
                            if (!jumping)
                            {
                                if (!blockedX2IdleDash && !reserveWallDash && !x2FallContact && !recoveringX3Dash && PressedDash && !commandDashStarted && !Dashing &&
                                    (!x1IdleDash || dashPreemptsWalkingJump))
                                {
                                    dashReleased = false;
                                    if (idleDashReversal || Landed && (Direction == Direction.LEFT ? !BlockedLeft : !BlockedRight))
                                    {
                                        baseHSpeed = Physics.DashSpeed;
                                        dashFrameCounter = 0;
                                        Velocity = new Vector(Direction == Direction.LEFT ? -Physics.DashSpeed : Physics.DashSpeed, Velocity.Y);
                                        SetState(idleDashReversal ? PlayerState.POST_DASH : PlayerState.PRE_DASH, 0);
                                        // X2 $08:9C88 binds the startup row. Reversing
                                        // direction requests the stop before its first tick.
                                        if (idleDashReversal && Physics is MegaManX2PhysicsProfile &&
                                            Engine.PlayerProfile.UsesLegacyVisualProjection)
                                        {
                                            dashPose = X2DashPose(0);
                                            dashTicks = DashCellTicks(0);
                                        }
                                        if (!idleDashReversal && UsesX1MovementEffects)
                                            EmitX1DashDust();
                                        else if (!idleDashReversal)
                                            X3DashDust.Emit(this, ref x3DashDustCount);
                                        PlayGroundDashSound();
                                    }
                                }
                                else if (!Landed && !WallJumping && !WallSliding && !OnLadder)
                                {
                                    SetAirStateAnimation();
                                }
                            }
                        }
                        else if (Dashing && !(activeGroundDash && jumping))
                        {
                            if (!dashReleased)
                            {
                                dashReleased = true;

                                if (Landed)
                                {
                                    if (!UsesX2OrX3GroundDashControl)
                                        baseHSpeed = Physics.WalkingSpeed;

                                    if (Dashing)
                                    {
                                        SpriteEffect effect = dashSparkEffect;
                                        if (effect != null)
                                        {
                                            effect.KillOnNextFrame();
                                            dashSparkEffect = null;
                                        }

                                        if (Physics.UseOriginalDashStopTiming)
                                        {
                                            dashFrameCounter = 0;
                                            SetState(PlayerState.POST_DASH, 0);
                                        }
                                        else if (PressingLeft && !BlockedLeft)
                                        {
                                            Velocity = new Vector(-baseHSpeed, Velocity.Y);
                                            SetState(PlayerState.WALK, 0);
                                        }
                                        else if (PressingRight && !BlockedRight)
                                        {
                                            Velocity = new Vector(baseHSpeed, Velocity.Y);
                                            SetState(PlayerState.WALK, 0);
                                        }
                                        else
                                        {
                                            Velocity = new Vector(0, Velocity.Y);
                                            SetState(PlayerState.POST_DASH, 0);
                                        }
                                    }
                                }
                            }
                        }
                    }

                    // Native dash control consumes the preceding side contact
                    // before movement, retaining speed while requesting post-dash.
                    if (Physics.UseOriginalDashStopTiming && Dashing && !jumping && Landed &&
                        (PreviousHorizontalContact & stateDirection) != 0)
                    {
                        dashSparkEffect?.Target?.KillOnNextFrame();
                        dashSparkEffect = null;
                        if (!UsesX2OrX3GroundDashControl)
                            baseHSpeed = Physics.WalkingSpeed;
                        dashFrameCounter = 0;
                        SetState(PlayerState.POST_DASH, 0);
                        skipDashTransitionMotion = true;
                    }

                    if (Dashing && !jumping)
                    {
                        // X3 $04:8AA8 tests the third cell's $40 marker
                        // after the fourth movement, before advancing the pose.
                        if (dashFrameCounter == (UsesX1MovementEffects || UsesX3MovementFlashes ? 3 : 0))
                            dashSparkEffect = Engine.StartDashSparkEffect(this);

                        dashFrameCounter++;

                        if (!UsesX1MovementEffects && !X3WallSlideDust.Supports(this) && dashFrameCounter % 4 == 0 && !Underwater)
                            Engine.StartDashSmokeEffect(this);

                        bool nativeDashExpiry = Physics.UseOriginalDashStopTiming && dashFrameCounter >= Physics.DashDuration;
                        if (nativeDashExpiry || dashFrameCounter > Physics.DashDuration)
                        {
                            SpriteEffect effect = dashSparkEffect;
                            if (effect != null)
                            {
                                effect.KillOnNextFrame();
                                dashSparkEffect = null;
                            }

                            if (!UsesX2OrX3GroundDashControl)
                                baseHSpeed = Physics.WalkingSpeed;
                            if (nativeDashExpiry)
                            {
                                // $08:9CEF moves before the duration test requests $20/00.
                                // Post-dash control begins on the following update.
                                dashFrameCounter = 0;
                                SetState(PlayerState.POST_DASH, 0);
                                completeDashMotion = true;
                            }
                            else if (PressingLeft && !BlockedLeft)
                            {
                                Velocity = new Vector(-baseHSpeed, Velocity.Y);
                                SetState(PlayerState.WALK, 0);
                            }
                            else if (PressingRight && !BlockedRight)
                            {
                                Velocity = new Vector(baseHSpeed, Velocity.Y);
                                SetState(PlayerState.WALK, 0);
                            }
                            else
                            {
                                if (Physics.UseOriginalDashStopTiming)
                                    dashFrameCounter = 0;
                                else
                                    Velocity = Velocity.YVector;
                                SetState(PlayerState.POST_DASH, 0);
                            }
                        }
                    }
                    else
                    {
                        SpriteEffect effect = dashSparkEffect;
                        if (effect != null)
                        {
                            effect.KillOnNextFrame();
                            dashSparkEffect = null;
                        }
                    }

                    if (jumping)
                    {
                        // DismountVehicle already counted the launch pose.
                        if (!vehicleLaunch) jumpingFrames++;

                        if (WallJumping)
                        {
                            wallJumpFrameCounter++;

                            if (wallJumpFrameCounter < 7)
                            {
                                // X2 $08:9AAB..9AB3 checks held Dash just once
                                // on entry to preparation, after the button edge.
                                if (wallJumpFrameCounter == 2 && UsesX2WallKickDispatch &&
                                    !InputLocked && Engine.CanPlayerDash && Keys.HasFlag(Keys.DASH))
                                    commandWallDashRemaining = X2HeldWallDashWindow;
                                // $81:8729..8737 commits the saved side immediately
                                // before the wall effect, on the first $10/02 visit.
                                if (wallJumpFrameCounter == 2 && Physics is StrictMegaManXPhysicsProfile { UseOriginalWalkingResumeTiming: true })
                                    Direction = (WalkingResumeUpdatesRemaining & 0x40) != 0 ? Direction.RIGHT : Direction.LEFT;
                                // X3 $04:8873 also issues the effect on this visit.
                                if (wallJumpFrameCounter == 2 && (UsesX1MovementEffects || UsesX3MovementFlashes))
                                    Engine.StartWallKickEffect(this);
                                bool earlyKick = UsesX1WallKickDispatch || UsesX23WallKickDispatch;
                                if (wallJumpFrameCounter == 2 && earlyKick ||
                                    wallJumpFrameCounter == 3 && (!earlyKick || state != PlayerState.WALL_JUMP))
                                {
                                    // Older saves at age two can still
                                    // hold the outgoing action. Bind its side before launch.
                                    SetState(PlayerState.WALL_JUMP, 0);
                                }
                                else if (wallJumpFrameCounter == 4)
                                {
                                    if (!Engine.TryPlayPlayerJumpSound(wallJump: true))
                                        PlaySound("X Jump");
                                    if (!UsesX1MovementEffects && !UsesX3MovementFlashes)
                                        Engine.StartWallKickEffect(this);
                                }

                                if (!Physics.UseOriginalWallJumpTiming)
                                    Velocity = Vector.NULL_VECTOR;
                                else if (wallJumpFrameCounter == 6)
                                {
                                    // X2 $10/02 prepares the impulse, then returns without displacement.
                                    baseHSpeed = HasWallDashImpulse ? Physics.DashSpeed : Physics.WalkingSpeed;
                                    if (Physics is StrictMegaManXPhysicsProfile)
                                        x1DashShotArmed = HasWallDashImpulse; // $81:8784
                                    Velocity = (WallJumpingToLeft ? baseHSpeed : -baseHSpeed, -Physics.JumpSpeed);
                                }
                            }
                            else if (wallJumpFrameCounter == 7)
                            {
                                if (!Physics.UseOriginalWallJumpTiming)
                                {
                                    baseHSpeed = HasWallDashImpulse ? Physics.DashSpeed : Physics.WalkingSpeed;
                                    Velocity = new Vector(WallJumpingToLeft ? baseHSpeed : -baseHSpeed, -Physics.JumpSpeed);
                                }
                            }
                            else if (Physics.UseOriginalWallJumpTiming && wallJumpFrameCounter == Physics.WallJumpDuration + 1)
                            {
                                if (Physics is MegaManX2PhysicsProfile && !PressingJump)
                                {
                                    // X2 $08:9B78 -> $9B8B -> $BA25 requests $08/00.
                                    // Keep the kick's image, stored velocity and motion
                                    // lock through this update. Initialize fall next time.
                                    SetState(PlayerState.FALL, 0);
                                    initializeFallAfterTransition = true;
                                }
                                else
                                {
                                    if (UsesOriginalAscentExit && PressingJump)
                                    {
                                        // X1 $81:8806, X2 $08:9B7A and X3 $04:892C
                                        // enter the third jump cell with all four ticks.
                                        immediateWalkingJump = false;
                                        jumpingFrames = 1 + X1RiseScriptAge;
                                    }
                                    SetState(PlayerState.GOING_UP, 0);
                                }
                            }
                            else if (wallJumpFrameCounter > Physics.WallJumpDuration + (Physics.UseOriginalWallJumpTiming ? 1 : 0))
                            {
                                WallJumping = false;
                                FixedSingle vy;
                                if (!PressingJump)
                                {
                                    jumping = false;
                                    vy = !Landed && !WallSliding && Velocity.Y < 0 ? 0 : Velocity.Y;
                                }
                                else
                                {
                                    vy = Velocity.Y;
                                }

                                // X1 Rev 1 $81:8806 leaves the handoff stationary.
                                // On the next update $81:84E4 calls $9982/$9580
                                // to set both the held direction and horizontal speed.
                                if (Physics is StrictMegaManXPhysicsProfile { UseOriginalWallJumpTiming: true } &&
                                    (PressingLeft || PressingRight))
                                    Direction = PressingLeft ? Direction.LEFT : Direction.RIGHT;

                                // X3 $04:849D -> $AFA6 -> $A62A reads direction before
                                // applying speed on the first moving $06/02 visit.
                                if (Physics is MegaManX3PhysicsProfile && Engine.PlayerProfile.SourceGame == Content.OriginalGame.X3)
                                {
                                    if (PressingLeft)
                                        Direction = Direction.LEFT;
                                    else if (PressingRight)
                                        Direction = Direction.RIGHT;
                                }
                                Velocity = new Vector(PressingLeft ? -baseHSpeed : PressingRight ? baseHSpeed : 0, vy);
                                SetState(PlayerState.GOING_UP, 0);
                            }
                        }
                        else
                        {
                            var jumpAction = vehicleLaunch
                                ? (PressingJump ? GroundJumpAction.Wait : GroundJumpAction.Release)
                                : GroundJumpPhysics.GetAction(jumpingFrames, PressingJump, Physics.PrepareGroundJumpImpulse, immediateWalkingJump);
                            if (jumpAction == GroundJumpAction.Prepare)
                            {
                                // The original prepares the speed now, but its jump substate returns before moving.
                                Velocity = (0, -GetInitialJumpSpeed());
                                SetState(PlayerState.JUMP, 0);
                            }
                            else if (jumpAction == GroundJumpAction.Launch)
                            {
                                bool hspeedNull = false;
                                if (Physics.AllowHeldDashGroundJumps && PressingDash)
                                {
                                    baseHSpeed = Physics.DashSpeed;
                                }
                                else if (immediateWalkingJump)
                                {
                                    baseHSpeed = walkingJumpSpeed.Abs;
                                }
                                else if (PreWalking)
                                {
                                    baseHSpeed = Physics.WalkingSpeed;
                                    hspeedNull = true;
                                }

                                // Walking release may already have selected idle. Read this
                                // jump update's input rather than idle's delayed movement input.
                                bool jumpLeft = immediateWalkingJump ? !InputLocked && Keys.HasLeft() : PressingLeft;
                                bool jumpRight = immediateWalkingJump ? !InputLocked && Keys.HasRight() : PressingRight;
                                Velocity = (hspeedNull ? 0 : jumpLeft ? -baseHSpeed : jumpRight ? baseHSpeed : 0,
                                    -(immediateWalkingJump ? walkingJumpImpulse : GetInitialJumpSpeed()));
                                SetState(PlayerState.JUMP, 0);
                                if (!Engine.TryPlayPlayerJumpSound(wallJump: false))
                                    PlaySound("X Jump");
                            }
                            else if (X3JumpScript && JumpScriptAge >= 8 && jumpAction == GroundJumpAction.Wait)
                            {
                                SetState(PlayerState.GOING_UP, 0);
                            }
                            else if (jumpAction == GroundJumpAction.Release ||
                                UsesOriginalAscentExit && (NormalJumping || GoingUp) && Velocity.Y > 0)
                            {
                                jumping = false;
                                WallJumping = false;

                                if (Velocity.Y < 0)
                                    Velocity = Velocity.XVector;
                                // An X2 wall crash can restore the player's feet on the
                                // floor. Releasing the ejection cancels the upward speed,
                                // so there will be no later downward contact to end Jump.
                                if (vehicleLaunch && Physics is MegaManX2PhysicsProfile && Landed)
                                    OnLanded();
                                else if (UsesOriginalAscentExit && (NormalJumping || GoingUp) && !Landed)
                                {
                                    releasedAscentThisStep = true;
                                    SetState(PlayerState.FALL, 0);
                                }
                            }
                        }
                    }

                    if (WallSliding && (!Physics.UseOriginalWallJumpTiming || !WallJumping))
                    {
                        if (Physics.UseOriginalWallSlideTiming)
                            UpdateOriginalWallSlide();
                        else
                        {
                            wallSlideFrameCounter++;
                            baseHSpeed = Physics.WalkingSpeed;
                            Velocity = (PressingLeft ? -baseHSpeed : PressingRight ? baseHSpeed : 0, wallSlideFrameCounter < 8 ? 0 : Underwater ? Physics.WaterWallSlideSpeed : Physics.WallSlideSpeed);
                        }

                        // X3 $01:BFC4 sets the wall latch for the next $04:8A19 update.
                        if (WallSliding && Engine.SelectedSpecialWeapon?.Id == BaseEngine.TornadoFangWeaponId &&
                            Engine.ActiveTornadoFangPose(this) is byte drillPose &&
                            (wallSlideFrameCounter <= 8 || drillPose == 15))
                            Velocity = Velocity.XVector;
                        else if (WallSliding && Physics is StrictMegaManXPhysicsProfile)
                            EmitX1WallDust();
                        else if (WallSliding && wallSlideFrameCounter >= 11 && !X3WallSlideDust.Supports(this))
                        {
                            int diff = wallSlideFrameCounter - 11;
                            // The X2 controller emits after motion, using its own
                            // clock and small-object allocation at $08:C171.
                            if (!Underwater && diff % 4 == 0 && !IX2DustEmitter.HandlesWallSlide(this))
                                Engine.StartWallSlideEffect(this);
                        }
                        if (WallSliding && X3WallSlideDust.Supports(this))
                            X3WallSlideDust.Emit(this, wallSlideFrameCounter, stateDirection);
                    }
                }
            }

            x1ControllerGunPose = controllerGunPose;
            x2ControllerGunPose = x2AirPose;
            x2ControllerGroundPose = x2GroundPose;
            x2ControllerDashPose = dashPose;
            if (!Dashing && (PostDashing || NormalJumping || Falling || Standing || WalkingOnly))
            {
                horizontalDashRequestPose = dashPose;
                x2HeldDashTicks = dashTicks;
            }
            // X2 $08:97BA and X3 $04:83EC select the entry row before
            // the first fire request. Switching rows preserves the countdown.
            if (Physics is (MegaManX2PhysicsProfile or MegaManX3PhysicsProfile) && UsesOriginalWalkClock && WalkingOnly &&
                !initializeWalkingAfterTransition && x1WalkGunRemaining == 0)
                x1WalkGunRemaining = (Shooting ? X1FiringWalkDurations : X1WalkingDurations)[x1WalkGunFrame];
            // X3 $04:84F0 loads both speeds from $06:B28A/B28C on
            // ordinary $08/00 entry. A kick at $8523 leaves the fresh
            // fall cell at four ticks, before steering or gravity.
            bool firstFallKick = enteringX3Fall && WallJumpAge == 1;
            if (firstFallKick)
                Velocity = Vector.NULL_VECTOR;
            x2ControllerContact = x2Contact;
            bool wasShooting = Shooting;
            UpdateWeaponInput();
            // $81:8647 requests jump before advancing the landing script.
            // A fresh shot already selected the corresponding firing cell.
            if (x1Landing is { } landing && NormalJumping && jumping && jumpingFrames == 1 &&
                !immediateWalkingJump && !dashPreemptsWalkingJump)
            {
                x1RequestImage = (byte)((Shooting ? 0x25 : 0x1C) + (landing.Index == 0 ? 0 : 1));
                x1MovementRequestTicks = landing.Ticks;
            }
            if (dashPose == 46 && UsesGroundDashClock && Physics.UseOriginalDashStopTiming)
                AdvanceDashStopClock(wasShooting, dashFrameCounter == 1, PostDashing);
            x2ControllerContact = null;
            x2ControllerDashPose = null;
            x2ControllerGroundPose = null;
            x2ControllerGunPose = null;
            x1ControllerGunPose = null;
            if (!firstFallKick)
                AdvanceOriginalGunClock();
            if (kickWall != Direction.NONE && WallJumpAge == 1)
            {
                if (UsesX1WallKickDispatch)
                    RequestX1WallKick(kickWall, enteringFall);
                else
                    RequestX23WallKick(kickWall);
            }
            AdvanceX1StandPresentation();
            AdvanceX3StandingPresentation(wasShooting);

            if (PressedStart)
                Engine.PauseGame();
        }

        UpdateBusterChargeEffects();
        if (CanRequestOriginalLadderMount)
        {
            bool jumpController = Jumping || GoingUp;
            bool preparedJump = jumping && jumpingFrames == 1 && !immediateWalkingJump;
            allowLadderMountAfterMotion = !initializeFallAfterTransition &&
                (Falling || jumpController && (!jumping || Velocity.Y > 0));
            // $06 tests Up before gravity/motion; $08 tests it after C61A/C2D3.
            // Idle also tests Up, but a newly prepared idle jump returns first.
            if (!preparedJump && !allowLadderMountAfterMotion &&
                (originalIdleLadderControl || jumpController && jumping) &&
                !InputLocked && Keys.HasFlag(Keys.UP) && TryGetLadderMountOrigin(out Vector mount))
            {
                if (originalIdleLadderControl)
                    Velocity = Vector.NULL_VECTOR;
                RequestOriginalLadderMount(mount, true);
            }
        }
    }

    private bool CanRequestOriginalLadderMount => Physics.UseOriginalLadderTiming &&
        !Engine.Paused && !NoClip && !spawning && !teleporting && !TakingDamage && !Dying &&
        !CrossingBossDoor && !ScriptedWalking && ForcedState == PlayerState.NONE && !OnLadder && !Dashing && !WallJumping;

    private void RequestOriginalLadderMount(Vector mountOrigin, bool beforeMotion)
    {
        HoldX2LadderMountPose();
        var previousAnimation = CurrentAnimation;
        jumping = false;
        WallJumping = false;
        pendingLadderMountOrigin = mountOrigin;
        SetState(PlayerState.PRE_LADDER_CLIMB, 0);
        ladderMountPhase = LadderMountPhase.INITIALIZE;
        CurrentAnimation = previousAnimation ?? CurrentAnimation;
        CurrentAnimation?.Stop();
        if (beforeMotion)
            skipLadderMountMotion = true;
    }

    private bool UpdateOriginalLadderMount()
    {
        if (Engine.Paused || !Physics.UseOriginalLadderTiming || ladderMountPhase == LadderMountPhase.NONE)
            return false;
        if (ladderMountPhase == LadderMountPhase.INITIALIZE_LADDER && OnLadderOnly)
        {
            CurrentAnimation = GetAnimation(PlayerState.LADDER, false);
            CurrentAnimation.Start(0);
            ladderMountPhase = LadderMountPhase.NONE;
            baseHSpeed = Physics.WalkingSpeed;
            return false;
        }
        if (!PreLadderClimbing)
        {
            ladderMountPhase = LadderMountPhase.NONE;
            return false;
        }
        AdvanceX1LadderTransitionCharge();
        if (ladderMountPhase == LadderMountPhase.INITIALIZE)
        {
            Origin = (pendingLadderMountOrigin.X, Origin.Y);
            Shooting = false;
            shotFrameCounter = 0;
            CurrentAnimation = GetAnimation(PlayerState.PRE_LADDER_CLIMB, false);
            CurrentAnimation.Start(0);
            CurrentAnimation.Stop();
            // Sprite 00 / script 68 runs seven updates, then the controller
            // observes its marker on the following update ($08:B274).
            ladderMountFrames = Physics.LadderMountDuration;
            ladderMountPhase = LadderMountPhase.ANIMATING;
        }
        if (ladderMountPhase == LadderMountPhase.ANIMATING)
        {
            if (--ladderMountFrames == 0)
                ladderMountPhase = LadderMountPhase.FINISH;
        }
        else if (ladderMountPhase == LadderMountPhase.FINISH)
        {
            var previousAnimation = CurrentAnimation;
            SetState(PlayerState.LADDER, 0);
            CurrentAnimation = previousAnimation;
            CurrentAnimation?.Stop();
            ladderMountPhase = LadderMountPhase.INITIALIZE_LADDER;
            skipLadderMountMotion = true;
        }
        return true;
    }

    // $04:B723 and $04:9FBD measure from Y+4 for the taller pilot.
    private Vector LadderProbeOffset => !Physics.UseOriginalLadderTiming ? Vector.NULL_VECTOR :
        PlayingX3Zero ? WORLD_OFFSET + (0, 4) : WORLD_OFFSET;

    private bool TryGetLadderMountOrigin(out Vector mountOrigin)
    {
        // X2 USA $08:C418..C43D tests the actor's integer Y at X, X+8, then X-8.
        // Only $12 (ladder body) permits mounting upward; $13 (top) is a separate transition.
        // A lower hitbox overlapping the top must not attach an actor whose anchor is already above it.
        foreach (int offset in new[] { 0, 8, -8 })
        {
            var probe = new Box(Origin.RoundToFloor() + (offset, 0) + LadderProbeOffset, 1, 1);
            foreach (var placement in Engine.World.GetCollisionPlacements(probe, CollisionFlags.NONE,
                         CheckCollisionWithWorld, CheckCollisionWithSolidSprites, this))
            {
                if (placement.CollisionData != CollisionData.LADDER)
                    continue;
                FixedSingle x = placement.ObstableBox.Left + MAP_SIZE * FixedSingle.HALF;
                if (Physics.UseOriginalLadderTiming)
                    x += FixedSingle.FromRawValue((int) Origin.X.RawFracPart);
                mountOrigin = (x, Origin.Y);
                return true;
            }
        }
        mountOrigin = Origin;
        return false;
    }

    // $08:B32E..B34D samples the live map before applying upward
    // speed. $B399 holds the pose when the step was suppressed. The
    // top-rung transition and jump release have their own tests.
    // X3 $04:9F89 uses the same Y-22 probe.
    private bool LadderAscentBlocked()
    {
        if (Physics is not MegaManX2PhysicsProfile && !PlayingX3Zero || !CheckCollisionWithWorld || NoClip)
            return false;
        int row = (Origin.Y.Floor() - 22) >> 4;
        var map = Engine.World.ForegroundLayout.GetMapAtCell(row, Origin.X.Floor() >> 4);
        return map != null && (byte)map.CollisionData >= 0x33;
    }

    private bool IsCenteredOnTopLadder()
    {
        // The descent controller aligns X within its current map cell. A top
        // rung touched only by the side of the foot box cannot be that cell.
        // $04:8349 uses Y+28 to find the top when Zero presses Down.
        var floor = WorldCollider.DownCollider.RoundOriginToFloor();
        var probe = PlayingX3Zero
            ? new Box(Origin.RoundToFloor() + (0, 28) + WORLD_OFFSET, 1, 1)
            : new Box(Origin.X.Floor(), floor.Bottom, STEP_SIZE, STEP_SIZE);
        return Engine.World.GetCollisionFlags(probe, CollisionFlags.NONE, CheckCollisionWithWorld, false, this).IsTopLadder();
    }

    private bool ReleaseUnsupportedLadder()
    {
        if (Engine.Paused || NoClip || !(OnLadderOnly || PreLadderClimbing))
            return false;
        if (FinishX3ZeroLadder())
            return true;
        // Native point probes address unshifted level pixels; terrain is offset in the engine.
        var probe = new Box(Origin.RoundToFloor() + LadderProbeOffset, 1, 1);
        if (Engine.World.GetCollisionFlags(probe, CollisionFlags.NONE,
                CheckCollisionWithWorld, CheckCollisionWithSolidSprites, this).IsLadder())
            return false;
        bool retainLadderSpeed = Physics.UseOriginalLadderTiming && OnLadderOnly;
        jumping = false;
        WallJumping = false;
        baseHSpeed = Physics.WalkingSpeed;
        if (!retainLadderSpeed)
            Velocity = Vector.NULL_VECTOR;
        SetState(PlayerState.FALL, 0);
        if (Physics.UseOriginalLadderTiming)
        {
            // $08:B37E -> BA25 retains this ladder update's speed and returns;
            // ordinary falling clears it on the following update.
            initializeFallAfterTransition = retainLadderSpeed;
            skipLadderMountMotion = true;
            return true;
        }
        return false;
    }

    private bool UpdateOriginalTopLadderClimb()
    {
        if (Engine.Paused || !Physics.UseOriginalLadderTiming || !TopLadderClimbing)
            return false;
        AdvanceX1LadderTransitionCharge();
        if (topLadderClimbPhase == TopLadderClimbPhase.INITIALIZE)
        {
            // X2 $08:B288..B2A3 aligns integer Y, retains its fraction,
            // then moves upward two pixels on each of four controller updates.
            Origin = (Origin.X, (Origin.Y.Floor() & ~(MAP_SIZE - 1)) - 7 + FixedSingle.FromRawValue((int) Origin.Y.RawFracPart));
            Velocity = (0, -2);
            topLadderClimbMoveFrames = 4;
            CurrentAnimation = GetAnimation(PlayerState.TOP_LADDER_CLIMB, false);
            CurrentAnimation.Start(0);
            CurrentAnimation.Stop();
            topLadderClimbPhase = TopLadderClimbPhase.MOVE;
        }
        switch (topLadderClimbPhase)
        {
            case TopLadderClimbPhase.MOVE:
                if (topLadderClimbMoveFrames > 0)
                    topLadderClimbMoveFrames--;
                else
                {
                    if (!Physics.TopLadderClimbMovesBeforeTimer)
                        Velocity = Vector.NULL_VECTOR;
                    topLadderClimbPhase = TopLadderClimbPhase.START_ANIMATION;
                }
                break;
            case TopLadderClimbPhase.START_ANIMATION:
                CurrentAnimation.Start(0);
                topLadderClimbPhase = TopLadderClimbPhase.ANIMATING;
                break;
            case TopLadderClimbPhase.FINISH:
                SetStandState();
                HoldX2TopLadderPose();
                skipIdleTransitionMotion = true;
                break;
        }
        return true;
    }

    private void UpdateOriginalTopLadderDescent()
    {
        if (Engine.Paused || !Physics.UseOriginalLadderTiming || !TopLadderDescending)
            return;
        switch (topLadderDescentPhase)
        {
            case TopLadderDescentPhase.INITIALIZE:
                // $08:B2D5 clears the shooting pose timer, allowing ladder
                // motion immediately after the descent animation completes.
                Shooting = false;
                shotFrameCounter = 0;
                // $08:B2C7..B2D1 writes only integer X, preserving the fractional byte.
                int cellLeft = Origin.X.Floor() & ~(MAP_SIZE - 1);
                Origin = (cellLeft + MAP_SIZE / 2 + FixedSingle.FromRawValue((int) Origin.X.RawFracPart), Origin.Y);
                CurrentAnimation = GetAnimation(PlayerState.TOP_LADDER_DESCEND, false);
                CurrentAnimation.Start(0);
                CurrentAnimation.Stop();
                topLadderDescentPhase = TopLadderDescentPhase.START_ANIMATION;
                break;
            case TopLadderDescentPhase.START_ANIMATION:
                CurrentAnimation.Start(0);
                topLadderDescentPhase = TopLadderDescentPhase.ANIMATING;
                break;
            case TopLadderDescentPhase.FINISH:
                // The controller observes the end marker on the following update,
                // adds $18 to Y, then runs ordinary ladder control in this same tick.
                Origin += (Physics.TopLadderDescendOffset ?? Physics.LadderMoveOffset) * Vector.DOWN_VECTOR;
                Velocity = Vector.NULL_VECTOR;
                SetState(PlayerState.LADDER, 0);
                break;
        }
    }

    private Vector GetShotOrigin()
    {
        if (ArmorAirDashUsesDashPose)
            return new Vector(24, 1);
        return state switch
        {
            PlayerState.STAND or PlayerState.LAND => new Vector(7, 9),
            PlayerState.WALK => new Vector(16, 8),
            PlayerState.JUMP or PlayerState.WALL_JUMP or PlayerState.GOING_UP or PlayerState.FALL => new Vector(16, 9),
            PlayerState.PRE_DASH => new Vector(19, -3),
            PlayerState.DASH => new Vector(24, 1),
            PlayerState.POST_DASH => new Vector(22, 9),
            PlayerState.LADDER => new Vector(7, 6),
            PlayerState.WALL_SLIDE when wallSlideFrameCounter >= 11 => new Vector(7, 11),
            _ => new Vector(7, 9),
        };
    }

    /// <summary>Releases a shot owned by an optional gameplay module.</summary>
    public void NotifyShotEnded(bool charged)
    {
        if (shots > 0)
            shots--;
        if (charged)
            shootingCharged = false;
    }

    private bool CanAllocateBasicBuster => Engine.PlayerBuster switch
    {
        XSharp.Engine.Players.MegaManX2BusterProfile => Engine.HasX2ShotCapacity,
        XSharp.Engine.Players.MegaManX3BusterProfile => Engine.HasX3ShotCapacity,
        _ => true
    };

    public void ShootLemon()
    {
        if (!CanAllocateBasicBuster || !Engine.CanEmitPlayerWeaponFamily(this, "buster")) return;
        shots++;

        Vector shotOrigin = FiringGunOrigin;

        Engine.ShootLemon(this, shotOrigin, SelectDashLemon(),
            Engine.PlayerBuster is XSharp.Engine.Players.MegaManXBusterProfile ? X1ArmGunPose : (byte?)null);
    }

    public void ShootSemiCharged()
    {
        if (!CanAllocateBasicBuster || !Engine.CanEmitPlayerWeaponFamily(this, "buster")) return;
        shots++;

        Vector shotOrigin = FiringGunOrigin;

        Engine.ShootSemiCharged(this, shotOrigin);
    }

    public void ShootCharged()
    {
        if (!CanAllocateBasicBuster || !Engine.CanEmitPlayerWeaponFamily(this, "buster")) return;
        shots++;

        Vector shotOrigin = FiringGunOrigin;

        Engine.ShootCharged(this, shotOrigin,
            Engine.PlayerBuster is XSharp.Engine.Players.MegaManXBusterProfile ? X1ArmGunPose : (byte?)null);
    }

    private bool X2GroundJumpHitsRoof()
    {
        if (!CheckCollisionWithWorld || NoClip)
            return false;

        // $08:D5B5..D60B reads the first blocking cell at Y-20 for both
        // $A153 and $B045. The shorter dash collider and the deferred
        // ceiling latch describe movement, not clearance for takeoff.
        var layout = Engine.World.ForegroundLayout;
        int x = PixelOrigin.X.Floor();
        int row = (PixelOrigin.Y.Floor() - 20) >> 4;
        foreach (int dx in (System.ReadOnlySpan<int>)[0, 6, -6])
        {
            var tile = layout.GetMapAtCell(row, (x + dx) >> 4);
            if (tile == null || (int)tile.CollisionData is < 0x33 or > 0x3F)
                continue;
            return tile.CollisionData != CollisionData.BREAKABLE || Engine.PlayerArmorEquipment.Helmet == null;
        }
        return false;
    }

    private bool HasWallJumpHeadroom()
    {
        // An object controller supplies its reviewed clearance policy. X3's
        // $04:8529..8534 accepts this contact before probing the map ceiling.
        return SolidWallJumpSide != Direction.NONE || HasJumpHeadroom();
    }

    private bool HasJumpHeadroom()
    {
        if (CheckCollisionWithSolidSprites && SpriteCollider.BlockedUp)
            return false;
        if (!CheckCollisionWithWorld)
            return true;

        // X2 $08:D5B5..D60B checks center/right/left two pixels above the
        // collision box before testing the wall. This is current geometry,
        // independent of fall speed or a deferred ceiling-contact event.
        // Original grid coordinates map into the engine through WORLD_OFFSET.
        Box box = WorldCollider.Box.TruncateOrigin();
        bool BlockedAt(FixedSingle x)
        {
            Vector point = new Vector(x, box.Top - 2) + WORLD_OFFSET;
            // X1 $84:99A0..99AC admits3C headroom when helmet01 is present;
            // the head controller is allowed to break it after kick admission.
            if (Engine.PlayerArmorEquipment.Helmet?.Game == XSharp.Engine.Content.OriginalGame.X1 &&
                Engine.World.ForegroundLayout.GetMapFrom(point)?.CollisionData == CollisionData.BREAKABLE)
                return false;
            return Engine.World.GetCollisionFlags(new Box(point, 1, 1), CollisionFlags.TOP_LADDER | CollisionFlags.SLOPE,
                true, false, this).CanBlockTheMove(Direction.UP);
        }
        return !BlockedAt(box.Origin.X) && !BlockedAt(box.Right) && !BlockedAt(box.Left);
    }

    private bool CanWallJumpOnWorldLeft()
    {
        var collider = WorldCollider;
        var leftWallJumpBoxDetector = new Box(collider.Box.LeftTop - (8, 1), 8, collider.Box.Height - collider.LegsHeight);
        return Engine.World.GetCollisionFlags(leftWallJumpBoxDetector, CollisionFlags.SLOPE | CollisionFlags.UNCLIMBABLE_WALL, true, false, this).IsClimbable();
    }

    private bool CanWallJumpOnSprites(SpriteCollider collider, Box detector)
    {
        const CollisionFlags ignore = CollisionFlags.SLOPE | CollisionFlags.UNCLIMBABLE_WALL;
        // X2 actors resolve contact after player motion. A second geometric
        // test against the same sprite can extend a missed receiver by a pixel.
        return (Physics is MegaManX2PhysicsProfile
            ? Engine.World.GetCollisionFlags(detector, collider.IgnoreSprites, ignore, false, true)
            : Engine.World.GetCollisionFlags(detector, ignore, false, true, this)).IsClimbable();
    }

    private bool CanWallJumpOnSpritesLeft()
    {
        var collider = SpriteCollider;
        var leftWallJumpBoxDetector = new Box(collider.Box.LeftTop - (1, 0), 1, collider.Box.Height - collider.LegsHeight);
        return CanWallJumpOnSprites(collider, leftWallJumpBoxDetector);
    }

    private bool CanWallJumpLeft()
    {
        return CheckCollisionWithWorld && CanWallJumpOnWorldLeft() || CheckCollisionWithSolidSprites && CanWallJumpOnSpritesLeft();
    }

    private bool CanWallJumpOnWorldRight()
    {
        var collider = WorldCollider;
        var rightWallJumpBoxDetector = new Box(collider.Box.RightTop + (1, -1), 8, collider.Box.Height - collider.LegsHeight);
        return Engine.World.GetCollisionFlags(rightWallJumpBoxDetector, CollisionFlags.SLOPE | CollisionFlags.UNCLIMBABLE_WALL, true, false, this).IsClimbable();
    }

    private bool CanWallJumpOnSpritesRight()
    {
        var collider = SpriteCollider;
        var rightWallJumpBoxDetector = new Box(collider.Box.RightTop + (1, 0), 1, collider.Box.Height - collider.LegsHeight);
        return CanWallJumpOnSprites(collider, rightWallJumpBoxDetector);
    }

    private bool CanWallJumpRight()
    {
        return CheckCollisionWithWorld && CanWallJumpOnWorldRight() || CheckCollisionWithSolidSprites && CanWallJumpOnSpritesRight();
    }

    // X2 $08:9938 and $08:9BB1 use the low contact bits for a slide.
    // An object may set those without the early jump test at $08:98EE.
    private bool CanSlideOnWall(Direction side) =>
        Physics is MegaManX2PhysicsProfile && HasSolidContact(side) || GetWallJumpDir() == side;

    public Direction GetWallJumpDir()
    {
        if (SolidWallJumpSide != Direction.NONE) return SolidWallJumpSide;
        // $08:9C11 permits the kick from a held slide on the same side.
        if (Physics is MegaManX2PhysicsProfile && WallSliding && HasSolidContact(stateDirection))
            return stateDirection;
        bool cwjl = CanWallJumpLeft();
        bool cwjr = CanWallJumpRight();

        /*return PressingLeft && cwjl
            ? Direction.LEFT
            : PressingRight && cwjr
            ? Direction.RIGHT
            : Direction == Direction.LEFT && cwjl
            ? Direction.LEFT 
            : Direction == Direction.RIGHT && cwjr
            ? Direction.RIGHT : cwjr
            ? Direction.RIGHT : cwjl
            ? Direction.LEFT : Direction.NONE;*/

        return cwjr ? Direction.RIGHT : cwjl ? Direction.LEFT : Direction.NONE;
    }

    // X1 $81:84E7, X2 $08:9868 and X3 $04:84A0 enter fall control on the first
    // update starting with downward speed, or immediately on jump release.
    private bool UsesOriginalAscentExit => Physics is StrictMegaManXPhysicsProfile or MegaManX2PhysicsProfile or MegaManX3PhysicsProfile;

    private void SetAirStateAnimation(bool forceGoingUp = false)
    {
        if (UsesOriginalAscentExit && Falling && !forceGoingUp &&
            (Velocity.Y >= 0 || PreservingNativeArmFall))
            return;
        if (Velocity.Y >= Physics.FallAnimationMinimumSpeed)
        {
            if (!Falling)
            {
                if (WallSliding)
                    baseHSpeed = Physics.WalkingSpeed;

                SetState(PlayerState.FALL, 0);
            }
        }
        else if (forceGoingUp || !Jumping && !GoingUp)
        {
            SetState(PlayerState.GOING_UP, 0);
        }
    }

    public static Vector GetVectorDir(Direction direction)
    {
        return direction switch
        {
            Direction.LEFT => Vector.LEFT_VECTOR,
            Direction.UP => Vector.UP_VECTOR,
            Direction.RIGHT => Vector.RIGHT_VECTOR,
            Direction.DOWN => Vector.DOWN_VECTOR,
            _ => Vector.NULL_VECTOR,
        };
    }

    internal void PushKeys(Keys value)
    {
        weaponSwitchConsumed = false;
        if (death)
            return;

        Array.Copy(keyBuffer, 0, keyBuffer, 1, keyBuffer.Length - 1);
        PhysicalKeys = value;
        keyBuffer[0] = Engine?.ApplyPlayerInputEffects(this, value) ?? value;
    }

    private void RefreshAnimation()
    {
        x3RecoilFallRow = false;
        CurrentAnimation = GetAnimation(state, Shooting);
    }

    private void RefreshStandingShotAnimation()
    {
        // X1 $81:83BA and X2 $08:9772 fire inside the pre-walk controller. Retain its
        // animation clock and horizontal motion until walking or jumping.
        if (PreWalking && UsesOriginalWalkClock)
            return;
        // The native idle-request update retains incoming speed even when a
        // shot changes the pose. Physics consumes the existing transition latch.
        x3StandingShotAge = null;
        SetStandState(0, !(Standing && skipIdleTransitionMotion));
    }

    protected bool ContainsAnimation(PlayerState state, AnimationReference animation, bool checkShooting = false)
    {
        return animations[(int) state, 0] == animation || checkShooting && animations[(int) state, 1] == animation;
    }

    private void OnKnockbackEnd()
    {
        RecoverBodyBarrier();
        MakeInvincible(60, true);
        SetStandState(0, false);

        if (PressingLeft)
            TryMoveLeft();
        else if (PressingRight)
            TryMoveRight();
        else if (Landed)
            SetStandState();
        else
            SetAirStateAnimation();
    }

    protected override void OnAnimationEnd(Animation animation)
    {
        base.OnAnimationEnd(animation);

        if (state == PlayerState.RIDE_ARMOR || IsX1CapsuleAction(state) ||
            X1VictoryActive || X2VictoryActive || X3VictoryActive)
            return;

        // Action 42 owns its cast clock and motion. A hidden walking/dash
        // animation must not run locomotion callbacks underneath that action.
        if (hadoukenAction?.Active == true)
            return;

        if (CrossingBossDoor && !ContainsAnimation(PlayerState.PRE_DASH, animation, true))
            return;

        if (ContainsAnimation(PlayerState.SPAWN_END, animation))
        {
            spawning = false;
            Engine.ReleaseArrivalCameraTop();
            // $08:B9BA requests idle, retaining the teleport velocity
            // until the next dispatch initializes that state.
            importedLandingTick = Engine.Demo.ImportingReady || Physics is StrictMegaManXPhysicsProfile ||
                Physics is MegaManX2PhysicsProfile && LatchTeleportContact;
            Engine.Demo.EndReady();
            SetStandState(0, !importedLandingTick);
        }
        else if (ContainsAnimation(PlayerState.PRE_WALK, animation, true))
        {
            if (Landed && Walking)
            {
                var previousVelocity = Velocity;
                baseHSpeed = GetWalkingSpeed();

                if (Direction == Direction.LEFT)
                    TryMoveLeft(false, Physics.PauseAfterWalkingAnimation);
                else
                    TryMoveRight(false, Physics.PauseAfterWalkingAnimation);

                if (Physics.PreserveWalkingTransitionVelocity && Physics.PauseAfterWalkingAnimation && WalkingOnly)
                {
                    Velocity = (previousVelocity.X, Velocity.Y);
                    skipWalkingTransitionMotion = true;
                    initializeWalkingAfterTransition = true;
                }
            }
        }
        else if (ContainsAnimation(PlayerState.JUMP, animation, true))
        {
            if (!X3JumpScript)
                SetState(PlayerState.GOING_UP, 0);
        }
        else if (ContainsAnimation(PlayerState.LAND, animation, true))
        {
            // Native landing timing belongs to the controller countdown. Visual
            // animation completion must not dispatch a second transition.
            if (!Physics.UseOriginalLandingTiming)
                SetStandState();
        }
        else if (ContainsAnimation(PlayerState.PRE_DASH, animation, true))
        {
            if (dashSparkEffect?.Target is DashSparkEffect effect)
                effect.State = DashingSparkEffectState.DASHING;

            SetState(PlayerState.DASH, 0);
        }
        else if (ContainsAnimation(PlayerState.POST_DASH, animation, true))
        {
            // X2's controller owns the eight updates after the entry frame, independent of the resource animation.
            if (Physics.UseOriginalDashStopTiming && Landed)
                return;
            if (Landed)
            {
                baseHSpeed = Physics.WalkingSpeed;
                if (PressingLeft)
                    TryMoveLeft();
                else if (PressingRight)
                    TryMoveRight();
                else
                    SetStandState();
            }
            else
            {
                SetAirStateAnimation();
            }
        }
        else if (ContainsAnimation(PlayerState.PRE_LADDER_CLIMB, animation, true))
        {
            SetState(PlayerState.LADDER, 0);

            if (Physics.UseOriginalLadderTiming)
            {
                // X2 $24/01 -> $2A/00 returns with the mount's incoming stored speeds.
                baseHSpeed = Physics.WalkingSpeed;
                skipLadderMountMotion = true;
                return;
            }

            if (PressingUp)
                Velocity = new Vector(0, Shooting ? 0 : -EffectiveLadderSpeed);
            else if (PressingDown)
                Velocity = new Vector(0, Shooting ? 0 : EffectiveLadderSpeed);
            else
                CurrentAnimation.Stop();

            if (Shooting)
                CurrentAnimation.Stop();
        }
        else if (ContainsAnimation(PlayerState.TOP_LADDER_CLIMB, animation, true))
        {
            if (Physics.UseOriginalLadderTiming)
                topLadderClimbPhase = TopLadderClimbPhase.FINISH;
            else
                SetStandState();
        }
        else if (ContainsAnimation(PlayerState.TOP_LADDER_DESCEND, animation, true))
        {
            if (Physics.UseOriginalLadderTiming)
            {
                topLadderDescentPhase = TopLadderDescentPhase.FINISH;
                CurrentAnimation.Stop();
                return;
            }
            Origin += (Physics.TopLadderDescendOffset ?? Physics.LadderMoveOffset) * Vector.DOWN_VECTOR;

            SetState(PlayerState.LADDER, 0);

            if (PressingUp)
                Velocity = new Vector(0, Shooting ? 0 : -EffectiveLadderSpeed);
            else if (PressingDown)
                Velocity = new Vector(0, Shooting ? 0 : EffectiveLadderSpeed);
            else
                CurrentAnimation.Stop();

            if (Shooting)
                CurrentAnimation.Stop();
        }
        else if (ContainsAnimation(PlayerState.TAKING_DAMAGE, animation, false))
        {
            if (Physics is not StrictMegaManXPhysicsProfile && !UsesX23RecoilClock)
                OnKnockbackEnd();
        }
        else if (ContainsAnimation(PlayerState.DYING, animation, false))
        {
            Freezed = false;
            Engine.PlaySound(2, "X Die");
            PaletteName = "flashingPalette";

            Engine.StartDyingEffect();
            KillOnNextFrame();
        }
        else if (ContainsAnimation(PlayerState.VICTORY, animation, false))
        {
            if (teleporting)
            {
                InputLocked = true;
                Invincible = true;
                SetState(PlayerState.PRE_TELEPORTING, 0);
                PlaySound("X Fade Out");
            }
            else
            {
                Invincible = false;
                InputLocked = false;
                SetStandState();
            }
        }
        else if (ContainsAnimation(PlayerState.PRE_TELEPORTING, animation, false))
        {
            Invincible = true;
            Velocity = Physics.TeleportSpeed * Vector.UP_VECTOR;
            CheckCollisionWithSolidSprites = false;
            CheckCollisionWithWorld = false;
            SetState(PlayerState.TELEPORTING, 0);
        }
    }

    public void StartVictoryPosing()
    {
        EnterVictoryPose();
        PlaySound("X Upgrade Complete");
    }

    private void EnterVictoryPose()
    {
        Invincible = true;
        InputLocked = true;
        SetState(PlayerState.VICTORY, 0);
    }

    public void StartTeleporting(bool withVictoryPose) => StartTeleporting(withVictoryPose, true);

    private void StartTeleporting(bool withVictoryPose, bool playDepartureSound)
    {
        if (MountedVehicle != null)
            DismountVehicle(Vector.NULL_VECTOR);
        CanGoOutOfCameraBounds = true;
        teleporting = true;

        if (withVictoryPose)
        {
            StartVictoryPosing();
        }
        else
        {
            Invincible = true;
            InputLocked = true;
            SetState(PlayerState.PRE_TELEPORTING, 0);
            if (playDepartureSound) PlaySound("X Fade Out");
        }
    }

    private void SetAnimation(PlayerState state, AnimationReference animation, bool shooting, bool tired = false)
    {
        animations[(int) state, shooting ? 1 : tired ? 2 : 0] = animation;
    }

    protected override void OnAnimationCreated(Animation animation)
    {
        switch (animation.Name)
        {
            case "Spawn":
                SetAnimation(PlayerState.SPAWN, animation, false);
                SetAnimation(PlayerState.TELEPORTING, animation, false);
                break;

            case "SpawnEnd":
                SetAnimation(PlayerState.SPAWN_END, animation, false);
                break;

            case "Stand":
                SetAnimation(PlayerState.STAND, animation, false);
                break;

            case "Shooting":
                SetAnimation(PlayerState.STAND, animation, true);
                break;

            case "Tired":
                SetAnimation(PlayerState.STAND, animation, false, true);
                break;

            case "PreWalking":
                SetAnimation(PlayerState.PRE_WALK, animation, false);
                break;

            case "Walking":
                SetAnimation(PlayerState.WALK, animation, false);
                break;

            case "ShootWalking":
                SetAnimation(PlayerState.WALK, animation, true);
                break;

            case "Jumping":
                SetAnimation(PlayerState.JUMP, animation, false);
                break;

            case "ShootJumping":
                SetAnimation(PlayerState.JUMP, animation, true);
                break;

            case "GoingUp":
                SetAnimation(PlayerState.GOING_UP, animation, false);
                break;

            case "ShootGoingUp":
                SetAnimation(PlayerState.GOING_UP, animation, true);
                break;

            case "Falling":
                SetAnimation(PlayerState.FALL, animation, false);
                break;

            case "ShootFalling":
                SetAnimation(PlayerState.FALL, animation, true);
                break;

            case "Landing":
                SetAnimation(PlayerState.LAND, animation, false);
                break;

            case "ShootLanding":
                SetAnimation(PlayerState.LAND, animation, true);
                break;

            case "PreDashing":
                SetAnimation(PlayerState.PRE_DASH, animation, false);
                break;

            case "ShootPreDashing":
                SetAnimation(PlayerState.PRE_DASH, animation, true);
                break;

            case "Dashing":
                SetAnimation(PlayerState.DASH, animation, false);
                break;

            case "ShootDashing":
                SetAnimation(PlayerState.DASH, animation, true);
                break;

            case "PostDashing":
                SetAnimation(PlayerState.POST_DASH, animation, false);
                break;

            case "ShootPostDashing":
                SetAnimation(PlayerState.POST_DASH, animation, true);
                break;

            case "WallSliding":
                SetAnimation(PlayerState.WALL_SLIDE, animation, false);
                break;

            case "ShootWallSliding":
                SetAnimation(PlayerState.WALL_SLIDE, animation, true);
                break;

            case "WallJumping":
                SetAnimation(PlayerState.WALL_JUMP, animation, false);
                break;

            case "ShootWallJumping":
                SetAnimation(PlayerState.WALL_JUMP, animation, true);
                break;

            case "PreLadderClimbing":
                SetAnimation(PlayerState.PRE_LADDER_CLIMB, animation, false);
                break;

            case "LadderMoving":
                SetAnimation(PlayerState.LADDER, animation, false);
                break;

            case "ShootLadder":
                SetAnimation(PlayerState.LADDER, animation, true);
                break;

            case "TopLadderClimbing":
                SetAnimation(PlayerState.TOP_LADDER_CLIMB, animation, false);
                break;

            case "TopLadderDescending":
                SetAnimation(PlayerState.TOP_LADDER_DESCEND, animation, false);
                break;

            case "TakingDamage":
                SetAnimation(PlayerState.TAKING_DAMAGE, animation, false);
                break;

            case "Dying":
                SetAnimation(PlayerState.DYING, animation, false);
                break;

            case "Victory":
                SetAnimation(PlayerState.VICTORY, animation, false);
                break;

            case "PreTeleporting":
                SetAnimation(PlayerState.PRE_TELEPORTING, animation, false);
                break;
        }
    }

    [NotStartupable]
    public int FieldGravity
    {
        get => GetConfigurationValue(nameof(FieldGravity), 0);
        internal set => SetConfigurationValue(nameof(FieldGravity), value);
    }

    public override FixedSingle GetGravity()
    {
        if (armorHeadMotionStopped)
            return 0;
        if (armorAirDashControl?.Active == true)
            return 0;
        if (spawning || teleporting || WallJumping && wallJumpFrameCounter < 7 || WallSliding || OnLadder || Dying || CrossingBossDoor)
            return 0;
        // X3 $03:A1E3 restores normal gravity on release. The water tile
        // reached by $04:845C supplies the next update's gravity.
        return x3VehicleLaunchThisStep ? Physics.Gravity : MovementGravity(FieldGravity);
    }

    private FixedSingle MovementGravity(int fieldGravity = 0)
    {
        // The X2 moving surface writes $20, one subpixel below the shared
        // tile-water value. Respect an explicitly customized profile.
        if (x2LineWaterGravity == true && Physics.WaterGravity == UNDERWATER_GRAVITY)
            return FixedSingle.FromSubpixels(32);
        if (x2LineWaterGravity ?? Underwater)
            return Physics.WaterGravity;
        return fieldGravity > 0 ? FixedSingle.FromSubpixels(fieldGravity) : Physics.Gravity;
    }

    private void PrepareOriginalWallSlideSpeeds()
    {
        Velocity = (stateDirection == Direction.LEFT ? -Physics.PreWalkingSpeed : Physics.PreWalkingSpeed, Physics.WallSlideSpeed);
    }

    private void EmitX1WallDust()
    {
        // $81:9BBF checks water, +$77 and the global tick after the slide
        // movement, before the wall corrects X. Allocation precedes the draw.
        if (Underwater || wallSlideFrameCounter < 8 || !X1FourTickBoundary)
            return;

        if (Engine.UseOriginalObjectSlots && Engine.CurrentGame == XSharp.Engine.Content.OriginalGame.X1)
        {
            X1WallSlideDust.Emit(this, Origin + Velocity, stateDirection);
            return;
        }

        var dust = Engine.StartWallSlideEffect(this)?.Target;
        if (dust == null)
            return;
        Vector position = Origin + Velocity;
        int jitter = Engine.RNG.NextValue() & 3;
        dust.Origin = (position.X.Floor() + (stateDirection == Direction.RIGHT ? 12 : -12) + jitter,
            position.Y.Floor() + 12);
    }

    private void UpdateOriginalWallSlide()
    {
        bool towardLeft = stateDirection == Direction.LEFT;
        // $08:9BEA advances the wall script. $9BED..9C01 publishes the
        // new facing before checking floor or side contact. +$4E stays put.
        // $04:89A6..89BA performs the same XOR from the saved wall.
        if (UsesX2SlideFacing || PlayingX3Zero)
            Direction = NextX23WallFacing(stateDirection);
        if (Landed)
        {
            // $08:9BB9 prepares slide speeds before $9C23 consumes the old floor
            // contact and requests idle. Its first idle update clears them later.
            if (wallSlideFrameCounter == 0)
            {
                PrepareOriginalWallSlideSpeeds();
                // $08:9BC4 resets +$5C even when the floor ends the slide.
                if (Physics is MegaManX2PhysicsProfile)
                    baseHSpeed = Physics.WalkingSpeed;
            }
            SetStandState(0, false);
            if (PlayingX3Zero) x3WalkIdlePending = true;
            skipIdleTransitionMotion = true;
            return;
        }
        bool touching = (PreviousHorizontalContact & stateDirection) != 0 && (towardLeft ? PressingLeft : PressingRight);
        if (!touching || !CanSlideOnWall(stateDirection))
        {
            // $08:9BB1 initializes both slide speeds before the old
            // contact test. The fall request preserves them without
            // moving, including a launch through $08:B797.
            if (wallSlideFrameCounter == 0 &&
                Physics is StrictMegaManXPhysicsProfile or MegaManX2PhysicsProfile or MegaManX3PhysicsProfile)
                PrepareOriginalWallSlideSpeeds();
            if (Physics is StrictMegaManXPhysicsProfile or MegaManX3PhysicsProfile)
            {
                // The second slide pose flips the facing bit on update six
                // ($81:8887, $04:89A7). Carry that facing into fall.
                if (wallSlideFrameCounter >= 5 && !PressingLeft && !PressingRight)
                    Direction = stateDirection.Oposite();
            }
            // The wall row is still rendered on the request. Keep the wall
            // side separate from the facing selected for the next fall.
            baseHSpeed = Physics.WalkingSpeed;
            SetState(PlayerState.FALL, Physics is MegaManX2PhysicsProfile or MegaManX3PhysicsProfile ? stateDirection : Direction, 0);
            skipWallSlideExitMotion = true;
            initializeFallAfterTransition = true;
            return;
        }

        wallSlideFrameCounter++;
        baseHSpeed = Physics.WalkingSpeed;
        // $08:9BBE initializes $77 to eight. $9C64..9C68 consume it and clear VY.
        Velocity = (towardLeft ? -Physics.PreWalkingSpeed : Physics.PreWalkingSpeed,
            wallSlideFrameCounter <= 8 ? 0 : Underwater ? Physics.WaterWallSlideSpeed : Physics.WallSlideSpeed);
    }

    private bool UsesX3GroundDashControl =>
        Physics is MegaManX3PhysicsProfile { UseOriginalDashStopTiming: true } &&
        Engine.PlayerProfile.SourceGame == Content.OriginalGame.X3;

    private bool UsesX2OrX3GroundDashControl =>
        Physics is MegaManX2PhysicsProfile { UseOriginalDashStopTiming: true } || UsesX3GroundDashControl;

    private void UpdateOriginalPostDash()
    {
        dashFrameCounter++;
        // X2 $08:9D8B and X3 $04:8B36 reset +$5C here. Release, side
        // contact and expiry all request $20/00 with dash speed stored.
        if (dashFrameCounter == 1 && UsesX2OrX3GroundDashControl)
            baseHSpeed = Physics.WalkingSpeed;
        // X2 $08:9D85 checks jump before direction. +55 still selects
        // the normal dash impulse via $08:B9C8.
        if (Physics is MegaManX2PhysicsProfile && dashFrameCounter < 8 && PressedJump && !BlockedUp)
            return;
        Direction movement = InputLocked ? Direction.NONE : Keys.HasFlag(Keys.LEFT) ? Direction.LEFT :
            Keys.HasFlag(Keys.RIGHT) ? Direction.RIGHT : Direction.NONE;
        if (movement != Direction.NONE)
        {
            // X2 $08:9DCA and X3 $04:8B72 request walking. The walking
            // controller reads facing on its own visit at $9803 or $8438.
            if (!UsesX2OrX3GroundDashControl)
                Direction = movement;
            baseHSpeed = Physics.WalkingSpeed;
            SetState(PlayerState.WALK, 0);
            initializeWalkingAfterTransition = true;
            skipDashTransitionMotion = true;
        }
        else if (dashFrameCounter >= 8)
        {
            WalkingResumeUpdatesRemaining = 0;
            SetStandState(0, false);
            // $04:8B60 requests idle before the animation tick.
            if (UsesX3GroundPresentation)
                x3WalkIdlePending = true;
            skipDashTransitionMotion = true;
        }
    }

    protected override bool AutoAdjustOnTheFloorDuringPhysics =>
        // X1's wait action retains the landing coordinate until movement resumes.
        capsuleFloorPosition != Origin &&
        base.AutoAdjustOnTheFloorDuringPhysics && !(Physics.UseOriginalLadderTiming && TopLadderClimbing) &&
        !UsesX1CarriedCeiling && !HasSlopeSupportForFloorAdjustment && !SinkingInMud;

    // X2 $08:9938..995A selects the slide and integrates both speeds
    // before $08:CD75..CD78 can publish a new side and floor together.
    // The fall keeps its VX and its decision until the next controller visit.
    private bool X2FallDefersLanding =>
        Physics is MegaManX2PhysicsProfile && Falling && UsesDeferredWorldFloorContact;

    protected override bool ClearHorizontalVelocityOnBlockedMotion =>
        // Wind can push an idle request against a wall without consuming
        // the velocity retained by its outgoing controller.
        !(Physics is StrictMegaManXPhysicsProfile && (TakingDamage || Standing && skipIdleTransitionMotion)) &&
        // $00:D9B6 integrates the stored X2 recoil on every visit.
        // $08:CF94 corrects integer X without consuming that speed.
        !(TakingDamage && Physics is MegaManX2PhysicsProfile && UsesX23RecoilClock) &&
        !(Physics.UseOriginalWalkingStopTiming && Walking) &&
        !(Physics.UseOriginalDashStopTiming && (Dashing || PostDashing)) &&
        !(Physics.UseOriginalWallSlideTiming && !spawning && !teleporting && !CrossingBossDoor &&
          !NoClip && !TakingDamage && !Dying && (!Landed || X2FallDefersLanding) && !OnLadder);

    private FixedSingle supportMomentumX;
    private bool carriedBySupport;

    /// <summary>Moves a rider with a support that transfers its horizontal speed on takeoff.</summary>
    public void CarryWithMomentum(Vector displacement, FixedSingle speedX)
    {
        Origin += displacement;
        supportMomentumX = speedX;
        carriedBySupport = true;
    }

    [XSharp.Serialization.NotSerializable] private FixedSingle x1ExternalMotionX;

    [XSharp.Serialization.NotSerializable] private bool x1GunBeforeFloorCorrection;

    // X1 samples the muzzle before blizzard displacement and floor correction.
    // Rev 1 $81:A5AA and $83:9544 read $0BB0 while walking or dashing on a
    // slope, or before a falling player is pushed up to the floor.
    internal Vector X1GunAnchor => new(
        x1ExternalMotionX == 0 ? Origin.X : RequestedPhysicsOrigin.X - x1ExternalMotionX,
        x1GunBeforeFloorCorrection ? RequestedPhysicsOrigin.Y : Origin.Y);

    protected override void DoPhysics()
    {
        x1ExternalMotionX = 0;
        x1GunBeforeFloorCorrection = false;
        if (supportMomentumX != 0 && (NoClip || Static || CrossingBossDoor || EncounterHeld ||
            !(NormalJumping || GoingUp || Falling || carriedBySupport && (Standing || Walking || Dashing || Landing))))
            supportMomentumX = 0;
        carriedBySupport = false;
        if (X1VictoryActive && victoryPhase != X1VictoryPhase.AwaitLanding ||
            X2VictoryActive && !x2VictoryFallStep)
            return;
        if (X3VictoryActive)
        {
            if (x3VictoryFallStep)
            {
                ResetExternalVelocity();
                base.DoPhysics();
            }
            return;
        }
        if (EncounterHeld)
        {
            if (Staggered) AdvanceX1Stagger();
            else AdvanceIceWait();
            return;
        }
        if (X3WalkAcrossGap && scriptedDrop != ScriptedDrop.None)
        {
            if (scriptedDrop == ScriptedDrop.Falling && !Engine.Paused)
            {
                ResetExternalVelocity();
                base.DoPhysics();
            }
            return;
        }
        if (HoldDoorLanding || resumeDoorIdle) return;
        if (CrossingBossDoor)
        {
            if (doorLanding)
            {
                AdvanceDoorLanding();
                // The floor probe can snap X while $1E/02 still owns the
                // air cell. $81:8B8C loads idle on the next grounded visit.
                if (doorFloorReached && Standing && UsesX1ActionHolds)
                    AdvanceX1StandPresentation();
                // X1 $81:8B4D waits while the independent floor pass at
                // $84:98FA still carries X, starting on the landing tick.
                if (doorFloorReached && Engine.CurrentGame == Content.OriginalGame.X1)
                    ApplyFloorDisplacement(ConveyorDisplacement(FootMaterial()));
            }
            else
                PlaceWithoutCollision(Origin + DoorMotion);
            return;
        }
        if (gigaMotionPrepared)
        {
            PlaceWithoutCollision(GigaCrush.Origin);
            return;
        }
        if (IsCaptured)
            return;
        if (MountedVehicle != null)
            return;
        if (sceneControlPrepared)
        {
            CompleteSceneMotion();
            return;
        }
        // $04:9FFC integrates the ladder velocity after its point probes.
        // A full standing sweep would stop Zero before Y+16 reaches the floor.
        if (PlayingX3Zero && OnLadderOnly && !NoClip && !skipLadderMountMotion)
        {
            ResetExternalVelocity();
            if (!Shooting)
                Origin += Velocity.YVector;
            return;
        }
        // X2 $08:A60A integrates before $08:C31D reopens the floor probe.
        // On the last countdown step the old foot can still be in the overhead
        // slab. A swept collision from there would cancel the descending beam.
        // The X1 plant checkpoint also exits an overhead slab on this update.
        if (spawning && state == PlayerState.SPAWN && LatchTeleportContact &&
            SpawnCollisionDelay > 0 && CheckCollisionWithWorld && !NoClip && Velocity.Y > 0)
        {
            var foot = Origin.RoundToFloor() + (0, 16) + WORLD_OFFSET;
            var layout = Engine.World.ForegroundLayout;
            // $06:A158 spans both feet. A pipe can cover only the left
            // or right foot on the last countdown step. $08:CD5E samples
            // the new position, so keep any real support under either end.
            bool BlockAt(Vector point) => layout.GetMapFrom(point)?.CollisionData.IsSolidBlock() == true;
            var next = foot + Velocity;
            bool exitsCeiling = BlockAt(foot);
            if (Physics is MegaManX2PhysicsProfile)
            {
                var edge = new Vector(6, 0);
                exitsCeiling = (exitsCeiling || BlockAt(foot - edge) || BlockAt(foot + edge)) &&
                    layout.GetMapFrom(next - edge)?.CollisionData.IsSolid() != true &&
                    layout.GetMapFrom(next + edge)?.CollisionData.IsSolid() != true;
            }
            if (exitsCeiling && layout.GetMapFrom(next)?.CollisionData.IsSolid() == false)
            {
                PlaceWithoutCollision(Origin + Velocity);
                WasLanded = false;
                return;
            }
        }
        // X2 $08:9938..9946 tests the previous contact ($5E) before moving.
        // A wall acquired by this sweep can start a slide only on the next update.
        Direction recoilWall = RecoilWallSide;
        Direction wall = Physics.UseOriginalWallSlideTiming
            ? PressingLeft && (PreviousHorizontalContact & Direction.LEFT) != 0 ? Direction.LEFT :
                PressingRight && (PreviousHorizontalContact & Direction.RIGHT) != 0 ? Direction.RIGHT : Direction.NONE
            : Direction.NONE;
        if (wall != Direction.NONE && !CanSlideOnWall(wall))
            wall = Direction.NONE;
        // X2 $08:9868 and X3 $04:84A0 also test the sign before gravity.
        // Crossing the apex during this step cannot start a slide yet.
        if (UsesOriginalAscentExit && wall != Direction.NONE && GoingUp)
        {
            if (Velocity.Y < 0)
                wall = Direction.NONE;
            else if (jumping)
                Velocity = Velocity.XVector;
        }
        Vector before = Origin;
        resolvedWallContact = Direction.NONE;
        bool strictMotion = Physics is StrictMegaManXPhysicsProfile && !NoClip && !Static;
        bool fallingBeforeMove = strictMotion && Falling;
        bool groundStride = strictMotion && (Walking || Dashing);
        if (strictMotion)
            x1ExternalMotionX = ExternalVelocity.X;
        ApplyMagneticJumpLimit(MagneticDrain);
        IntegratePlayerMotion();
        x3VehicleLaunchThisStep = false;
        ResolveX2WallKickSlopeSupport();
        if (Origin == before && RequestedPhysicsOrigin == before)
            ResolveRestingSlopeSupport();
        ApplyFloorMotion(before);
        AdvanceWaterEffects(before);
        x1GunBeforeFloorCorrection =
            (fallingBeforeMove && RequestedPhysicsOrigin.Y > before.Y && RequestedPhysicsOrigin.Y > Origin.Y) ||
            (groundStride && RequestedPhysicsOrigin.Y == before.Y && Origin.Y != before.Y);
        armMotionIntegrated = true;
        skipIdleTransitionMotion = false;
        // X1 $81:8D8E moves first, then $8D96 clears VY on the zero-timer
        // update. Keep the final displacement without retaining speed afterward.
        if (Physics.TopLadderClimbMovesBeforeTimer && TopLadderClimbing &&
            topLadderClimbPhase == TopLadderClimbPhase.START_ANIMATION)
            Velocity = Vector.NULL_VECTOR;
        originalWallContact = resolvedWallContact;
        if (allowLadderMountAfterMotion && CanRequestOriginalLadderMount && !InputLocked && Keys.HasFlag(Keys.UP) &&
            TryGetLadderMountOrigin(out Vector mount))
            RequestOriginalLadderMount(mount, false);
        allowLadderMountAfterMotion = false;
        // Horizontal floor adjustment can resolve an overlap before the vertical sweep runs,
        // including flat platform edges (X2 $08:D261 / Stag frame 130) as well as ladder tops.
        // Latch that corrected world contact without consuming it or clearing stored fall speed.
        if (UsesDeferredWorldFloorContact && Velocity.Y > 0 && Origin.Y < before.Y)
            WasLanded = true;
        // $04:9216 reads the previous contact on the next beam visit.
        // Re-enabling terrain can correct a one-pixel overlap and zero
        // the descent without a vertical sweep (X3 Intro checkpoint 2).
        if (spawning && state == PlayerState.SPAWN && Physics is MegaManX3PhysicsProfile &&
            LatchTeleportContact && CheckCollisionWithWorld && !NoClip && Velocity.Y == 0 && base.Landed)
            WasLanded = true;
        ResolveWorldCeilingPenetration(ApplyX2TerrainFields(before));
        if (recoilWall != Direction.NONE && TakingDamage)
        {
            FinishRecoilAtWall(recoilWall);
            return;
        }
        if (Physics.UseOriginalWallSlideTiming && WallSliding)
            ResolveWallSlideFloorSnap();
        RememberGodRecoveryGround();
        if (armorAirDashMotionPrepared || !Physics.UseOriginalWallSlideTiming || Static || NoClip || spawning || teleporting ||
            CrossingBossDoor || TakingDamage || Dying || OnLadder || Landed && !X2FallDefersLanding ||
            WallJumping || WallSliding || Velocity.Y <= 0)
            return;

        if (wall == Direction.NONE)
            return;

        // Commit the selected $12/00 after ordinary falling motion so its incoming
        // velocity/gravity are preserved; $12/02 prepares the slide next update.
        jumping = false;
        wallSlideFrameCounter = 0;
        SetState(PlayerState.WALL_SLIDE, wall, 0);
        ResolveWallSlideFloorSnap();
        PlaySound("X Land");
    }

    private void ResolveWallSlideFloorSnap()
    {
        // X2 $08:CDE4 extends the native foot by six. The collider bottom
        // already samples the next pixel, just as on the first slide kick.
        int reach = Physics.WallSlideFloorSnapDistance;
        ResolveExtendedFloorSnap(Physics is MegaManX2PhysicsProfile ? reach - 1 : reach);
    }

    private void ResolveExtendedFloorSnap(int distance, bool recoil = false)
    {
        if (distance <= 0 || (!UsesOriginalFloorTiming && !recoil) ||
            !CheckCollisionWithWorld || Static || NoClip || TakingDamage || Dying)
            return;
        // $08:BA57 clears $2F on slide entry. During the player collision phase,
        // $1F2E is temporarily 80 ($00:CF10..CF1E), so $08:CDE4..CDF9 extends
        // the floor sample by six pixels, independently of water physics.
        var collider = WorldCollider;
        Box original = collider.Box;
        if (collider.Landed)
        {
            // Contact may already be exact, without a correcting sweep/callback
            // (Stag 1256). The native floor probe still records it for next update.
            if (collider.LandedOnBlock && Physics.DeferFlatFloorContact ||
                collider.LandedOnTopLadder && Physics.DeferTopLadderContact)
                WasLanded = true;
            return;
        }
        collider.Translate((0, distance));
        if ((collider.LandedOnBlock && (Physics.DeferFlatFloorContact || recoil) ||
            collider.LandedOnTopLadder && Physics.DeferTopLadderContact) && collider.AdjustOnTheFloor(MAP_SIZE))
        {
            Origin += collider.Box.Origin - original.Origin;
            WasLanded = true;
        }
        else
            collider.Box = original;
    }

    private void ResolveWorldCeilingPenetration(bool liftedByField)
    {
        if (!liftedByField && (!UsesDeferredWorldCeilingContact || Static || NoClip || Velocity.Y >= 0 || skipCeilingContactMotion))
            return;
        // Both axes have moved. A lateral step can place the head inside a ledge after the vertical sweep.
        // X2 $08:D0DE..D0EC pushes integer Y out while preserving the movement-produced fractional byte.
        // The world probe starts at the integrated head plus WORLD_OFFSET (0, -1).
        // Keep the same endpoints for penetration and the subsequent spike check.
        Box head = WorldCollider.UpCollider;
        int push = 0;
        while (push < MAP_SIZE && Engine.World.GetCollisionFlags(head, CollisionFlags.TOP_LADDER | CollisionFlags.SLOPE,
                   true, false).CanBlockTheMove(Direction.UP))
        {
            head += Vector.DOWN_VECTOR;
            push++;
        }
        if (push == 0 || push == MAP_SIZE)
            return;
        // $08:D0DE uses 17 - ((sampleY & 15) + 1), including the last
        // solid pixel. The converted sample already accounts for that boundary.
        Origin += push * Vector.DOWN_VECTOR;
        WasBlockedUp = true;
        // The deferred latch suppresses Sprite's rising edge. Resolve only the
        // hazard here, after the integer correction ($84:9590 / $08:D116).
        // Ordinary ceilings still wait for the next controller update.
        if (Physics is (StrictMegaManXPhysicsProfile or MegaManX2PhysicsProfile) && WorldCollider.UpMaskFlags.IsSpike())
            OnBlockedUp();
    }

    protected override bool DeferUpwardCollisionResolution(SpriteCollider collider)
    {
        return collider == worldCollider && DeferPlayerCeiling(collider);
    }

    protected override bool ResolveHorizontalAtDestinationHeight(SpriteCollider collider)
    {
        if (!Physics.UseOriginalWallSlideTiming || collider != worldCollider)
            return false;
        if (WallSliding)
            return true;
        if (Physics is not MegaManX2PhysicsProfile || !Falling)
            return false;

        // $08:CE4C..CEA2 uses the integrated Y for the side probes before
        // the floor pass. A descending lower probe can enter a new solid
        // row where testing the old Y would put the leading foot on top.
        var delta = RequestedPhysicsOrigin.RoundToFloor() - Origin.RoundToFloor();
        if (delta.X == 0 || delta.Y <= 0)
            return false;
        var side = delta.X < 0 ? collider.LeftCollider : collider.RightCollider;
        var lower = new Vector(side.Left + delta.X, side.Bottom - STEP_SIZE);
        var next = Functions.GetMapCellFromPos(lower + delta.YVector);
        return next.Row != Functions.GetMapCellFromPos(lower).Row &&
            Engine.World.ForegroundLayout.GetMapAtCell(next.Row, next.Col)?.CollisionData.IsSolidBlock() == true;
    }

    protected override Vector IntegratePhysicsVelocity(bool landed, bool blockedUp)
    {
        if (Staggered) return Velocity;
        // X3 $04:9D95, $04:93B8 and $04:A15C reach $02:D6F8 with +$1E = $40.
        if (x3VictoryFallStep || iceWait == IceWait.Falling && EncounterHeld ||
            scriptedDrop == ScriptedDrop.Falling && X3WalkAcrossGap)
        {
            Velocity = (0, Velocity.Y + FixedSingle.FromSubpixels(0x40));
            return Velocity;
        }
        // X1 keeps the beam's downward speed until the first idle dispatch.
        if (importedLandingTick || spawning && state == PlayerState.SPAWN_END &&
            (Engine.Demo.ImportingReady || LatchTeleportContact))
        {
            importedLandingTick = false;
            return Vector.NULL_VECTOR;
        }
        if (!landed || State != PlayerState.STAND || Origin != capsuleFloorPosition)
            capsuleFloorPosition = null;
        if (skipX1SpikeKickMotion)
        {
            skipX1SpikeKickMotion = false;
            return Vector.NULL_VECTOR;
        }
        if (pendingFrozenRecoil is Vector impulse)
        {
            pendingFrozenRecoil = null;
            if (TakingDamage)
            {
                Velocity = impulse;
                return Vector.NULL_VECTOR;
            }
        }
        // $81:86ED clears downward speed on ground contact before the
        // mover adds gravity. Integer floor correction keeps the fraction.
        // The X1 shell can reacquire the feet during upward recoil. Its
        // contact bit survives to the next damage update (TAScar 639..640).
        // X3 $04:86CD..86D9 likewise clears grounded VY before gravity.
        if (TakingDamage && (Physics is StrictMegaManXPhysicsProfile || UsesX23RecoilClock) &&
            (landed && Velocity.Y >= 0 || HasSolidContact(Direction.DOWN)))
        {
            Velocity = (Velocity.X, Gravity);
            return Velocity;
        }
        // A forced stationary pose retains stored X speed. External motion
        // (e.g. blizzard wind) still goes through normal world collision.
        if (InputLocked && ForcedState == PlayerState.STAND && Standing && landed)
            return Vector.NULL_VECTOR;
        if (!landed && triadCast?.Target is { WaitingForFloor: true } cast && cast.PlayerOwner == this && !InUpdraft)
        {
            // $04:A2ED clamps the previous speed before $02:D6F8 adds $40.
            Velocity = (0, FixedSingle.Min(Velocity.Y, FixedSingle.FromSubpixels(0x580)) + FixedSingle.FromSubpixels(0x40));
            return Velocity;
        }
        if(saberMotionPrepared)return saberMotion;
        if(shoryukenMotionPrepared)return shoryukenMotion;
        if (hadoukenMotionPrepared)
            return Vector.NULL_VECTOR;
        if (sceneControlPrepared)
            return sceneControlMotion;
        if (armorHeadMotionStopped)
            return Vector.NULL_VECTOR;
        if (nativeArmMotionPrepared)
            return nativeArmMotion;
        if (armorAirDashMotionPrepared)
            return ArmorAirDash.Motion;
        bool finishDashMotion = completeDashMotion;
        completeDashMotion = false;
        if (skipGroundSupportLossMotion)
        {
            skipGroundSupportLossMotion = false;
            return Vector.NULL_VECTOR;
        }
        if (skipIdleTransitionMotion && Standing)
            return Vector.NULL_VECTOR;
        if (Physics.UseOriginalLandingTiming && landed && Landing)
            return Vector.NULL_VECTOR;
        if (skipDashTransitionMotion)
        {
            skipDashTransitionMotion = false;
            return Vector.NULL_VECTOR;
        }
        if (Physics.UseOriginalDashStopTiming && PostDashing && landed && !finishDashMotion)
            return Vector.NULL_VECTOR;
        if (skipLadderMountMotion)
        {
            skipLadderMountMotion = false;
            return Vector.NULL_VECTOR;
        }
        if (Physics.UseOriginalLadderTiming && PreLadderClimbing)
            return Vector.NULL_VECTOR;
        if (skipCeilingContactMotion)
        {
            skipCeilingContactMotion = false;
            return Vector.NULL_VECTOR;
        }
        if (skipWallSlideExitMotion)
        {
            skipWallSlideExitMotion = false;
            return Vector.NULL_VECTOR;
        }
        bool skipWalking = skipWalkingTransitionMotion && Physics.PreserveWalkingTransitionVelocity;
        skipWalkingTransitionMotion = false;
        if (Physics.UseOriginalWallJumpTiming && WallJumping &&
            (wallJumpFrameCounter < 7 || wallJumpFrameCounter == Physics.WallJumpDuration + 1))
            return Vector.NULL_VECTOR;
        if (Physics.PrepareGroundJumpImpulse && !immediateWalkingJump && jumping && !WallJumping && jumpingFrames == 1)
            return Vector.NULL_VECTOR;
        // Walking control initializes and advances the native jump in one update,
        // so its previous floor contact must not suppress this update's gravity.
        PrepareNativeArmFallMotion();
        if (blockedUp && X2CeilingRecoil && UsesDeferredWorldCeilingContact)
            blockedUp = false;
        bool grounded = landed && !(immediateWalkingJump && jumping && jumpingFrames == 1);
        Vector motion;
        bool x1AscentExit = releasedAscentThisStep && Physics is StrictMegaManXPhysicsProfile;
        if (Falling && (x1AscentExit || x2FallInitializedThisStep) && (x2LineWaterGravity ?? Underwater))
        {
            // X1 $81:84F2 calls $81:9658 and enters $81:851D. The fall
            // initializer at $81:8542 reloads +$1E = $40 for this visit.
            // X2 $08:98B5 calls $08:BE74 for action $08. Its $06:AE75 record
            // loads zero speed and +$1E = $40 before water writes the next
            // gravity value, so only the entry step uses ordinary gravity.
            motion = IntegrateGravityStep(grounded, blockedUp, Physics.Gravity, NormalizeDownwardRemainder);
        }
        else if (Falling && Physics is MegaManX2PhysicsProfile && FieldGravity > 0 && !(x2LineWaterGravity ?? Underwater))
        {
            // X2 $08:98B5 loads state $08 from $06:AE75 before the field
            // runs. The next update adds the field to the full signed speed.
            var gravity = Gravity;
            if (releasedAscentThisStep && gravity != 0)
            {
                Velocity = Velocity.XVector;
                gravity = Physics.Gravity;
            }
            motion = IntegrateGravityStep(grounded, blockedUp, gravity, normalizeDownwardRemainder: false);
        }
        else
            motion = base.IntegratePhysicsVelocity(grounded, blockedUp);
        // X1 $81:9D00 adds the signed support speed after input integration.
        // Keep it out of Velocity.X so steering and collision retain their own speed.
        if (supportMomentumX != 0 && (NormalJumping || GoingUp || Falling) && (!landed || motion.Y < 0))
            motion += (supportMomentumX, 0);
        return skipWalking ? motion.YVector : motion;
    }

    public void DoHurtAnimation(Direction direction, bool knockback = true)
    {
        DoHurtAnimationCore(direction, knockback, null);
    }

    public void DoHurtAnimation(bool knockback = true)
    {
        // TODO : Implement knockback check
        DoHurtAnimation(Direction);
    }

    // Retain the serialized name used by older saves. X1 hurt state $0E/00
    // keeps the incoming speed even outside a forced pose (TAScar 637).
    private Vector? pendingFrozenRecoil;

    // Keep the existing field name for named snapshots. X2 and X3
    // projectiles can both postpone the action change until the next visit.
    [XSharp.Serialization.NamedSnapshotOnly]
    private Direction? pendingX3ProjectileRecoil;

    /// <summary>X2 $08:D752 checks the active burner before enemy contact.
    /// Logical hazards can use this gate without occupying an enemy slot twice.</summary>
    public bool X2EnemyContactBlocked =>
        Engine.GetPlayerControlSource(this) is Weapons.X2SpeedBurnerWeapon { ProtectsFromEnemyContact: true };

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (TakingDamage || pendingX3ProjectileRecoil.HasValue || Dying ||
            IsDamageImmune || GigaCrushInvulnerable || Shoryukening)
            return false;
        if (attacker is Enemies.Enemy && X2EnemyContactBlocked)
            return false;

        Direction direction = attacker == null || attacker == this ? Direction : GetHorizontalDirection(attacker);
        byte? hyperCue = null;
        if (damage > 0)
        {
            Engine.AbsorbGigaCrushProjectile(attacker);
            hyperCue = Engine.AbsorbHyperChargeDamage(damage.Floor());
            damage = ApplyArmorDamage(damage);
            if (damage == 0)
                return false;
        }
        // X2 $08:D969 and X3 $04:CD74 set +30 during the actor pass. The next player update
        // consumes it. HP and protection apply now, with the old pose and speed.
        if (damage > 0 && Health > damage && hyperCue == null && Engine.UpdatePlayerPhysicsBeforeActors &&
            attacker is INativeRecoilContact { DefersPlayerRecoil: true } source &&
            (Physics is MegaManX3PhysicsProfile && source.RecoilGame == Content.OriginalGame.X3 ||
             Physics is MegaManX2PhysicsProfile && source.RecoilGame == Content.OriginalGame.X2) &&
            attacker.KnockPlayerOnHurt && MountedVehicle == null && ForcedState == PlayerState.NONE &&
            (!IsCaptured || CaptureOwner is ICaptureActionPolicy policy && policy.RecoilSource == attacker))
        {
            if (source.UsesPreTerrainContact(this))
                direction = attacker.Origin.X.Floor() < RequestedPhysicsOrigin.X.Floor() ? Direction.LEFT : Direction.RIGHT;
            pendingX3ProjectileRecoil = direction;
            return true;
        }
        Vector incoming = Velocity;
        // The actor pass can kill X after he already submitted his rising shot.
        Direction riseFacing = Health > 0 && Health <= damage && CurrentAnimationName == "ShootGoingUp"
            ? Direction : Direction.NONE;
        DoHurtAnimationCore(direction, attacker?.KnockPlayerOnHurt ?? true, hyperCue);
        if (Physics is StrictMegaManXPhysicsProfile && TakingDamage &&
            Health > damage && Engine.UpdatePlayerPhysicsBeforeActors)
        {
            pendingFrozenRecoil = Velocity;
            Velocity = incoming;
        }

        if (Health > 0 && Health - damage <= 0)
        {
            // X3 $04:CE17 queues death without clearing +1A/+1C. Preserve
            // the actor-pass registers separately from the frozen body.
            if (Physics is MegaManX3PhysicsProfile && Engine.UpdatePlayerPhysicsBeforeActors &&
                Engine.CurrentGame == Content.OriginalGame.X3 && Engine.PlayerProfile.SourceGame == Content.OriginalGame.X3 &&
                attacker is Enemies.Enemy { OwnsPlayerCollisionPass: true } &&
                attacker is not INativeRecoilContact { RecoilGame: not Content.OriginalGame.X3 } &&
                MountedVehicle == null && !IsCaptured && ForcedState == PlayerState.NONE)
            {
                defeatControllerSpeed = incoming;
                x3DefeatRiseFacing = riseFacing;
            }

            Velocity = Vector.NULL_VECTOR;
        }

        return true;
    }

    public void Die()
    {
        Health = 0;
    }

    protected override bool OnBreak()
    {
        pendingX3ProjectileRecoil = null;
        ReleaseCaptureCore(false);
        Invincible = true;
        WallJumping = false;
        jumping = false;
        Velocity = Vector.NULL_VECTOR;
        Freezed = true;
        nativeChargeControl?.Cancel();
        nativeArmFiring?.Cancel();
        RestorePendingX2ArmRequest(0);
        RestorePendingX3ArmRequest(0);
        nativeArmMotionPrepared = false;
        NativeArmFallRemainder = false;
        charging = false;

        ChargingEffect effect = ChargingEffect;
        if (effect != null)
        {
            effect.KillOnNextFrame();
            chargingEffect = null;
        }

        SetState(PlayerState.DYING, 0);

        return false;
    }

    public void Heal(int amount)
    {
        FixedSingle health = Health;
        health += amount;
        if (health > Engine.HealthCapacity)
            health = Engine.HealthCapacity;

        if (health > Health)
            Engine.StartHealthRecovering((int) (health - Health));
    }

    internal void RefreshEquipmentPalette()
    {
        if (!charging && !TakingDamage && !Dying)
            PaletteName = Engine.NormalPlayerPalette;
    }

    public void ReloadAmmo(int amount)
    {
        Engine.StartWeaponEnergyRecovery(amount);
    }

    internal void EndFiringPose()
    {
        shotFrameCounter = 0;
        if (!Shooting) return;
        Shooting = false;
        RefreshAnimation();
    }

    internal void CancelBusterCharge() => CancelBusterCharge(preserveIdleX1: false);

    internal void SuspendBusterForWait() => CancelBusterCharge(preserveIdleX1: UsesStrictX1BusterControl);

    private void CancelVehicleCharge()
    {
        // $81:97E4 clears the active phase, level and palette timer while
        // mounted. The countdown and palette cursor survive the ejection.
        if (UsesStrictX1BusterControl && nativeX1Charge is { Charging: true } charge)
            charge.Step(held: false, arms: HasX1ArmUpgrade, cancelled: true);
        CancelBusterCharge(preserveIdleX1: UsesStrictX1BusterControl);
    }

    private void CancelBusterCharge(bool preserveIdleX1, bool preserveX2Clock = false)
    {
        CancelHyperCharge();
        if (!preserveIdleX1 || nativeX1Charge is { Charging: true })
            nativeX1Charge?.Cancel();
        if (!preserveX2Clock)
            nativeChargeControl?.Cancel();
        nativeArmFiring?.Cancel();
        RestorePendingX2ArmRequest(0);
        RestorePendingX3ArmRequest(0);
        nativeArmMotionPrepared = false;
        NativeArmFallRemainder = false;
        if (NativeChargeSoundGame is { } chargeGame)
            Engine.StopNativeChargeSound(chargeGame);
        // A stored second shot has phase zero, so charging is already false.
        // Its blink and particle entity still need to be cleared on cancellation.
        if (!charging && NativeChargeSoundGame == null)
            return;
        charging = false;
        chargingFrameCounter = chargingFrameCounter2 = 0;
        PaletteName = Engine.NormalPlayerPalette;
        ChargingEffect?.KillOnNextFrame();
        chargingEffect = null;
    }

    internal Vector DoorMotion { get; set; }
    // Both a scripted walk and a live scene controller can take movement
    // from the closed panel. A scene's input lock must not hold its own AI.
    private bool HoldDoorLanding => !CrossingBossDoor && !ScriptedWalking && doorFloorReached &&
        InputLocked && Engine.BossIntroducing && sceneInputOwner?.Target is not { Alive: true, MarkedToRemove: false };
    private bool resumeDoorIdle;
    [XSharp.Serialization.NamedSnapshotOnly] private bool waterIdlePending;

    internal void AdvanceRoomDoorCrossing(bool horizontalMotion)
    {
        PlaceWithoutCollision(Origin + (horizontalMotion ? new Vector(Velocity.X, 0) : new Vector(0, Velocity.Y)));
    }

    internal void RestoreDoorControllerSpeed(Vector entry)
    {
        // X1 $81:E811 and X2 $01:E150 restore the incoming X speed
        // for the handoff. The stationary controller keeps the last
        // fall speed without applying either value as displacement.
        if (Physics is not (StrictMegaManXPhysicsProfile or MegaManX2PhysicsProfile) || !doorFloorReached) return;
        Velocity = (entry.X, DoorLandingVelocity);
        resumeDoorIdle = true;
    }

    private bool doorLanding;
    private bool doorLandingInitialized;
    private bool doorFloorReached;
    internal FixedSingle DoorLandingVelocity { get; private set; }

    internal void BeginDoorLanding()
    {
        EndX1DoorHold();
        EndFiringPose();
        armorAirDashControl?.Cancel();
        dashSparkEffect?.Target?.KillOnNextFrame();
        dashSparkEffect = null;
        ResetExternalVelocity();
        DoorMotion = Vector.NULL_VECTOR;
        // X1 $81:8B57 dispatches substate 0, 2 (fall), 4 (wait).
        CheckCollisionWithWorld = true;
        doorLanding = true;
        doorLandingInitialized = doorFloorReached = false;
        DoorLandingVelocity = Velocity.Y;
    }

    private void AdvanceDoorLanding()
    {
        if (doorFloorReached)
        {
            if (Falling)
                SetStandState(0, false);
            return;
        }
        var collider = WorldCollider;
        if (!doorLandingInitialized)
        {
            doorLandingInitialized = true;
            x1DoorDashTicks = null;
            if (collider.Landed)
            {
                doorFloorReached = true;
                // X3 $04:9397 loads the standing script without calling
                // the airborne motion reset. The door still owns +$1A.
                SetStandState(stop: Physics is not StrictMegaManXPhysicsProfile &&
                    Engine.CurrentGame != Content.OriginalGame.X3);
                return;
            }
            Velocity = Vector.NULL_VECTOR;
            SetState(PlayerState.FALL, 0);
            return;
        }

        var speed = FixedSingle.Min(Velocity.Y + Physics.Gravity, Physics.MaximumFallSpeed);
        // X2 $08:A78A caps the register after $00:D9CC integrates
        // gravity. The final step can move by $05C0 and store $0580.
        DoorLandingVelocity = Physics is MegaManX2PhysicsProfile
            ? FixedSingle.Min(speed, Physics.MaximumFallSpeed - Physics.Gravity) : speed;
        Velocity = (0, DoorLandingVelocity);
        var target = Origin + (0, speed);
        var before = collider.Box.Origin.Y;
        if (collider.TryMoveContactFloor(speed + Physics.MaximumFallSpeed))
        {
            // Preserve the fractional Y produced by gravity even on floor snap.
            var distance = collider.Box.Origin.Y.Floor() - before.Floor();
            target = (Origin.X, Origin.Y.Floor() + distance + FixedSingle.FromRawValue((int) target.Y.RawFracPart));
            doorFloorReached = true;
        }
        else if (Engine.Boss is Objects.IBossRoomPreparation room && room.DoorLandingY(target) is int floor)
        {
            target += (0, floor - target.Y.Floor());
            doorFloorReached = true;
        }
        PlaceWithoutCollision(target);
    }


    internal bool DoorHoldsCameraTriggers { get; private set; }

    internal void StartBossDoorCrossing(bool holdCameraTriggers = false)
    {
        if (UsesX1ActionHolds)
        {
            // Keep +$13 independent of the stopped +$52 movement counter.
            x1DoorDashTicks = DashingOnly && !Shooting && dashFrameCounter >= 4 ? ActiveDashTicks : null;
            BeginX1ActionHold(PlayerState.DOOR_HOLD);
        }
        DoorHoldsCameraTriggers = holdCameraTriggers;
        doorFloorReached = doorLanding = false;
        CrossingBossDoor = true;
        CheckCollisionWithWorld = false;
        CheckCollisionWithSolidSprites = false;
        Invincible = true;
        Blinking = false;
        WallJumping = false;
        jumping = false;
        baseHSpeed = Physics.WalkingSpeed;
        DoorMotion = Vector.NULL_VECTOR;
    }

    internal void RestoreRoomExitSpeed(FixedSingle entrySpeed, bool waterRelease = false)
    {
        DoorHoldsCameraTriggers = false;
        Velocity = (entrySpeed, Velocity.Y);
        // A delayed release happens in the door controller. The pending player
        // physics pass must not turn the saved speed into an extra walking step.
        if (!CrossingBossDoor && Standing)
        {
            resumeDoorIdle = true;
            waterIdlePending = waterRelease;
        }
    }

    internal void StopBossDoorCrossing()
    {
        EndX1DoorHold();
        // $22 -> $18 -> $1E. The hatch kept the beam through the
        // scroll. Its floor contact does not run the SpawnEnd callback.
        if (spawning && CrossingBossDoor)
        {
            spawning = false;
            spawnCollisionUpdatesRemaining = 0;
            Engine.Demo.EndReady();
        }
        x1DoorDashTicks = null;
        DoorHoldsCameraTriggers = false;
        doorLanding = false;
        CrossingBossDoor = false;
        CheckCollisionWithWorld = true;
        CheckCollisionWithSolidSprites = true;
        Invincible = false;
        Velocity = Vector.NULL_VECTOR;

        DoorMotion = Vector.NULL_VECTOR;
        EndFiringPose();
        // Door motion disables solid-sprite checks. Restore the actual
        // support (including the oil) before handing control to the room.
        if (doorFloorReached && Engine.Boss is Objects.IBossRoomPreparation)
            RefreshSolidContacts();
        if (doorFloorReached || Landed)
            SetStandState();
        else
            SetState(PlayerState.FALL, 0);
    }

    public void WalkTo(Vector dest, Action onWalkingEnd)
    {
        scriptedDrop = ScriptedDrop.None;
        ScriptedWalking = true;
        ScriptedWalkingLeft = dest.X < Origin.X;
        ScriptedWalkingDestination = dest;
        ScriptedWalkingEnd = onWalkingEnd;

        Direction = ScriptedWalkingLeft ? Direction.LEFT : Direction.RIGHT;
    }

    // Vehicle members are appended to preserve compiler-generated callback names in older demo states.
    private EntityReference<Sprite> mountedVehicle;
    private EntityReference<Sprite> updraftSource;

    public bool InUpdraft => (Sprite)updraftSource is { Alive: true, MarkedToRemove: false };

    public void SetUpdraft(Sprite source, bool active)
    {
        if (active) updraftSource = Engine.Entities.GetReferenceTo(source);
        else if ((Sprite)updraftSource == source) updraftSource = null;
    }
    public Sprite MountedVehicle => mountedVehicle;
    private bool vehicleVisible, vehicleWorldCollision, vehicleSpriteCollision, vehicleTouching;

    /// <summary>Hands control to optional vehicle content without introducing a game-specific dependency.</summary>
    public bool MountVehicle(Sprite vehicle)
    {
        if (vehicle is not IPlayerVehicle || !vehicle.Alive || MountedVehicle != null || IsCaptured || !Alive ||
            Dying || PlayerSpawning || teleporting || InputLocked || NoClip)
            return false;
        mountedVehicle = Engine.Entities.GetReferenceTo(vehicle);
        vehicleVisible = Visible;
        vehicleWorldCollision = CheckCollisionWithWorld;
        vehicleSpriteCollision = CheckCollisionWithSolidSprites;
        vehicleTouching = CheckTouchingEntities;
        // Boarding interrupts the pre-dash animation before it can detach the spark.
        dashSparkEffect?.Target?.KillOnNextFrame();
        dashSparkEffect = null;
        StopMoving();
        CancelVehicleCharge();
        ChargingEffect?.KillOnNextFrame();
        chargingEffect = null;
        InputLocked = true;
        MakeInvincible();
        Visible = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        // X1 $83:8605 writes the pilot action ($2C) on contact. The
        // vehicle supplies the new script. X has no locomotion row for it.
        if (UsesX1ActionHolds && vehicle is IPlayerVehicle { UsesX1PilotAction: true })
            state = PlayerState.RIDE_ARMOR;
        return true;
    }

    /// <summary>Release from a vehicle that dispatches ahead of this player's input pass.</summary>
    public void DismountVehicleBeforeUpdate(Vector launchVelocity) =>
        DismountVehicleBeforeUpdate(launchVelocity, launchVelocity.X.Abs);

    /// <summary>Apply the vehicle's separate steering limit on the same player visit.</summary>
    public void DismountVehicleBeforeUpdate(Vector launchVelocity, FixedSingle airSpeed)
    {
        if (MountedVehicle == null)
            return;
        DismountVehicle(launchVelocity, airSpeed);
        // X1 $80:D229 and $83:8670 precede the ordinary player handler.
        // The launch already consumed the first tick of $AF:A3BE.
        vehicleLaunchBeforeInput = jumping;
    }

    public void DismountVehicle(Vector launchVelocity) =>
        DismountVehicle(launchVelocity, launchVelocity.X.Abs);

    /// <summary>Some vehicles launch vertically and supply a separate air steering speed.</summary>
    public void DismountVehicle(Vector launchVelocity, FixedSingle airSpeed)
    {
        Sprite vehicle = mountedVehicle;
        if (vehicle == null)
            return;
        mountedVehicle = null;
        Visible = vehicleVisible;
        CheckCollisionWithWorld = vehicleWorldCollision;
        CheckCollisionWithSolidSprites = vehicleSpriteCollision;
        CheckTouchingEntities = vehicleTouching;
        InputLocked = false;
        CancelVehicleCharge();
        jumping = false;
        WallJumping = false;
        if (!Dying && !teleporting)
        {
            SetState(PlayerState.JUMP, 0);
            Velocity = launchVelocity;
            // The vehicle supplies an already launched impulse ($83:8670..86B5
            // in X1). Resume variable-height ascent without preparing/relaunching
            // a ground jump on the next player update.
            jumping = launchVelocity.Y < 0;
            jumpingFrames = 2;
            immediateWalkingJump = false;
            baseHSpeed = airSpeed != 0 ? airSpeed.Abs : Physics.WalkingSpeed;
            int protection = ((IPlayerVehicle) vehicle).DismountInvincibilityFrames;
            if (protection > 0)
                MakeInvincible(protection);
            else
                Invincible = false;
        }
        ((IPlayerVehicle) vehicle).RiderDetached(this);
    }

    // Capture is entity-owned simulation control, independent of any enemy module or backend.
    private EntityReference captureOwner;
    private bool captureHidden, captureAllowWeapons;
    private bool captureVisible, captureStatic, captureAnimating, captureWorld, captureSolids, captureTouching;
    private Vector captureVelocity;
    private Vector? captureControllerSpeed;
    private PlayerState captureState;
    private Direction captureDirection;
    private int captureAnimationFrame;
    private EntityReference<ChargingEffect> captureChargeEffect;
    private bool captureChargeVisible;

    public bool IsCaptured => captureOwner is not null;
    public Entity CaptureOwner => captureOwner?.Target;

    /// <summary>Temporarily delegates position/movement to optional content. Physical input is
    /// retained; the captor may separately permit the normal buster/special-weapon controller.</summary>
    public bool TryCapture(Entity owner)
    {
        if (!CanBeCapturedBy(owner))
            return false;
        captureOwner = Engine.Entities.GetReferenceTo(owner);
        captureVisible = Visible;
        captureStatic = Static;
        captureAnimating = Animating;
        captureWorld = CheckCollisionWithWorld;
        captureSolids = CheckCollisionWithSolidSprites;
        captureTouching = CheckTouchingEntities;
        captureVelocity = Velocity;
        captureControllerSpeed = null;
        captureState = state;
        captureDirection = stateDirection;
        captureAnimationFrame = CurrentAnimation?.CurrentFrame ?? 0;
        captureHidden = false;
        captureAllowWeapons = owner is ICaptureActionPolicy { AllowsPlayerActions: true };
        Static = true;
        Animating = false;
        Velocity = Vector.NULL_VECTOR;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        UpdateCaptureEffectVisibility();
        return true;
    }

    /// <summary>Only the current live captor may place/hide the player or enable weapon input.</summary>
    public bool SetCapturedPose(Entity owner, Vector origin, bool hidden, bool allowWeapons)
        => SetCapturedPose(owner, origin, hidden, allowWeapons, null);

    // A captor can integrate motion itself while retaining the controller's
    // speed for snapshots and handoffs. Never integrate that speed twice.
    public bool SetCapturedPose(Entity owner, Vector origin, bool hidden, bool allowWeapons, Vector? controllerVelocity)
    {
        if (owner == null || CaptureOwner != owner || !owner.Alive || owner.MarkedToRemove)
            return false;
        Origin = origin;
        Velocity = Vector.NULL_VECTOR;
        captureControllerSpeed = controllerVelocity ??
            (captiveAction != CaptiveAction.None ? captureControllerSpeed ?? captureVelocity : null);
        captureHidden = hidden;
        captureAllowWeapons = allowWeapons;
        Visible = captureVisible && !hidden;
        UpdateCaptureEffectVisibility();
        return true;
    }

    /// <summary>Restore the pre-capture state at the current position. An optional impulse replaces
    /// the saved velocity. Missing/removed owners are also released automatically on player update.</summary>
    public bool ReleaseCapture(Entity owner, Vector? releaseVelocity = null)
    {
        if (owner == null || CaptureOwner != owner)
            return false;
        ReleaseCaptureCore(true, releaseVelocity);
        return true;
    }

    /// <summary>Drop the capture lock without replacing the new damage pose or its knockback.</summary>
    public bool ReleaseCaptureOnHurt(Entity owner)
    {
        if (owner == null || CaptureOwner != owner || !TakingDamage)
            return false;
        ReleaseCaptureCore(false);
        return true;
    }

    /// <summary>Release a captive into free fall, cancelling the speed and action saved on entry.</summary>
    public bool ReleaseCaptureIntoFall(Entity owner)
    {
        if (owner == null || CaptureOwner != owner)
            return false;
        var outgoing = captiveAction != CaptiveAction.None ? captureControllerSpeed : null;
        ReleaseCaptureCore(false);
        if (!Dying && !teleporting && !spawning)
        {
            // The actor posts $08 after the player pass. The next player
            // dispatch initializes the fall from rest.
            captureControllerSpeed = outgoing;
            Velocity = Vector.NULL_VECTOR;
            SetState(PlayerState.FALL, 0);
        }
        return true;
    }

    private void ReleaseCaptureCore(bool restoreState, Vector? releaseVelocity = null)
    {
        if (captureOwner is null)
            return;
        captureOwner = null;
        captureControllerSpeed = null;
        captiveAction = pendingCaptiveAction = CaptiveAction.None;
        captiveAge = 0;
        Visible = captureVisible;
        Static = captureStatic;
        Animating = captureAnimating;
        CheckCollisionWithWorld = captureWorld;
        CheckCollisionWithSolidSprites = captureSolids;
        CheckTouchingEntities = captureTouching;
        captureHidden = captureAllowWeapons = false;
        if (ChargingEffect is { } effect && ReferenceEquals(captureChargeEffect?.Target, effect))
            effect.Visible = captureChargeVisible;
        captureChargeEffect = null;
        if (restoreState && !Dying && !teleporting && !spawning)
        {
            SetState(captureState, captureDirection, captureAnimationFrame);
            Velocity = releaseVelocity ?? captureVelocity;
        }
    }

    private bool CaptureBlocksPause => CaptureOwner is ICapturePausePolicy { BlocksPause: true };

    private bool UpdateCapturedControl()
    {
        if (captureOwner is null)
        {
            captureControllerSpeed = null;
            return false;
        }
        if (CaptureOwner is not { Alive: true, MarkedToRemove: false } || NoClip || GodMode || Dying)
        {
            ReleaseCaptureCore(!Dying);
            return false;
        }
        if (Engine.Paused)
        {
            if (PressedStart)
                Engine.ContinueGame();
        }
        else
        {
            AdvanceX2CapturePose();
            if (captureAllowWeapons)
            {
                if (!CaptureBlocksWeaponInput)
                    UpdateCapturedActions();
                UpdateWeaponInput();
                UpdateBusterChargeEffects();
            }
            else if (x2ScannerHeldAtEntry)
                AdvancePickupPalette(Content.OriginalGame.X2);
            else if (AdvancesX2CaptureCharge)
            {
                UpdateNativeBusterInput();
                UpdateBusterChargeEffects();
            }
            if (PressedStart && !CaptureBlocksPause)
                Engine.PauseGame();
        }
        UpdateCaptureEffectVisibility();
        return true;
    }

    private void UpdateCaptureEffectVisibility()
    {
        if (ChargingEffect is not { } effect)
            return;
        if (!ReferenceEquals(captureChargeEffect?.Target, effect))
        {
            captureChargeEffect = Engine.Entities.GetReferenceTo(effect);
            captureChargeVisible = effect.Visible;
        }
        effect.Visible = captureChargeVisible && captureVisible && !captureHidden;
    }

    // Keep appended helpers after existing members to preserve legacy callback method ordinals.
    private void UpdateWeaponInput()
    {
        ReadWeaponSwitchInput();

        if (Engine.UsesSpecialChargeClock)
        {
            UpdateChargedSpecialWeaponInput();
            return;
        }

        if (Engine.NativeHyperChargeSelected)
        {
            UpdateHyperChargeInput();
            return;
        }
        if (UsesX1Charge && Engine.SelectedSpecialWeapon == null)
        {
            UpdateX1BusterInput();
            return;
        }
        if (UsesNativeCharge && Engine.SelectedSpecialWeapon == null)
        {
            UpdateNativeBusterInput();
            return;
        }

        if (!TakingDamage && !InputLocked && Engine.SelectedSpecialWeapon is { } selectedWeapon)
        {
            CancelBusterCharge();
            if (PressedShot && !spawning && !PreLadderClimbing && !TopLadderClimbing && !TopLadderDescending &&
                Engine.TryFireSelectedWeapon(this))
            {
                Shooting = selectedWeapon.UsesFiringPose;
                shotFrameCounter = 0;
                if (Standing || PreWalking)
                    RefreshStandingShotAnimation();
                else
                    RefreshAnimation();
            }
        }
        else if (!TakingDamage && !InputLocked)
        {
            if (PressingShot || PressedShot)
            {
                if (PressedShot)
                {
                    if (!spawning && shots < Engine.PlayerBuster.MaximumShots && Engine.CanEmitPlayerWeaponFamily(this, "buster") && !PreLadderClimbing && !TopLadderClimbing && !TopLadderDescending)
                    {
                        Shooting = true;
                        shotFrameCounter = 0;

                        if (OnLadderOnly)
                        {
                            Velocity = Vector.NULL_VECTOR;

                            if (PressingLeft)
                                Direction = Direction.LEFT;
                            else if (PressingRight)
                                Direction = Direction.RIGHT;

                            RefreshAnimation();
                        }
                        else if (Standing || PreWalking)
                        {
                            RefreshStandingShotAnimation();
                        }
                        else
                        {
                            RefreshAnimation();
                        }

                        ShootLemon();
                    }
                }
                else if (!Shooting && !charging && !shootingCharged && shots < Engine.PlayerBuster.MaximumShots)
                {
                    charging = true;
                    chargingFrameCounter = 0;
                    chargingFrameCounter2 = 0;
                }
            }

            if (!InputLocked && charging && !PressingShot)
            {
                bool charging = this.charging;
                int chargingFrameCounter = this.chargingFrameCounter;
                this.charging = false;
                this.chargingFrameCounter = 0;
                chargingFrameCounter2 = 0;

                PaletteName = Engine.NormalPlayerPalette;

                ChargingEffect effect = ChargingEffect;
                if (effect != null)
                {
                    effect.KillOnNextFrame();
                    chargingEffect = null;
                }

                if (!spawning && charging && chargingFrameCounter >= Engine.PlayerBuster.MinimumChargeFrames && shots < Engine.PlayerBuster.MaximumShots && Engine.CanEmitPlayerWeaponFamily(this, "buster") && !PreLadderClimbing && !TopLadderClimbing && !TopLadderDescending)
                {
                    Shooting = true;
                    shootingCharged = true;
                    shotFrameCounter = 0;

                    if (OnLadderOnly)
                    {
                        Velocity = Vector.NULL_VECTOR;

                        if (PressingLeft)
                            Direction = Direction.LEFT;
                        else if (PressingRight)
                            Direction = Direction.RIGHT;

                        RefreshAnimation();
                    }
                    else if (Standing || PreWalking)
                    {
                        RefreshStandingShotAnimation();
                    }
                    else
                    {
                        RefreshAnimation();
                    }

                    if (chargingFrameCounter >= Engine.PlayerBuster.FullChargeFrames)
                        ShootCharged();
                    else
                        ShootSemiCharged();
                }
            }
        }

        AdvanceWeaponFiringPoseClock();
    }

    private void UpdateBusterChargeEffects()
    {
        if (MagneticDrain > 0)
        {
            CancelBusterCharge();
            return;
        }
        if (Engine.UsesSpecialChargeClock)
        {
            if (X1SpecialSelected)
                UpdateX1ChargeEffects();
            else
                UpdateNativeChargeEffects();
            return;
        }
        if (Engine.NativeHyperChargeSelected)
        {
            UpdateHyperChargeEffects();
            return;
        }
        if (UsesX1Charge && Engine.SelectedSpecialWeapon == null)
        {
            UpdateX1ChargeEffects();
            return;
        }
        if (UsesNativeCharge && Engine.SelectedSpecialWeapon == null)
        {
            UpdateNativeChargeEffects();
            return;
        }
        if (charging)
        {
            if (!InputLocked)
                chargingFrameCounter++;

            chargingFrameCounter2++;

            if (chargingFrameCounter >= Engine.PlayerBuster.MinimumChargeFrames)
            {
                int frame = chargingFrameCounter2 - Engine.PlayerBuster.MinimumChargeFrames;
                PaletteName = (frame & 2) is 0 or 1 ? "chargeLevel1Palette" : Engine.NormalPlayerPalette;

                ChargingEffect effect = ChargingEffect;
                if (effect == null)
                {
                    chargingEffect = Engine.StartChargingEffect(this);
                    effect = ChargingEffect;
                }

                if (chargingFrameCounter == Engine.PlayerBuster.FullChargeFrames + Engine.PlayerBuster.MinimumChargeFrames)
                    effect.Level = 2;
            }
        }
    }

    // X2 $00:9F3E checks Start on short-room arrival and through $0A46.
    // Keep unrelated scene and encounter holds independent of the boss.
    private bool X2RematchAllowsPause => Engine.InX2RematchRoom && Health > 0 && !NoClip && !IsCaptured &&
        !EncounterHeld && sceneInputOwner?.Target is not { Alive: true, MarkedToRemove: false } &&
        (!inputLocked || Engine.BossIntroducing && Engine.Boss is IX2RematchBoss rematch &&
            Engine.IsX2RematchRoom(rematch.RematchCheckpoint) &&
            Engine.Boss is IPlayerControlSource source && source.ControlsPlayer(this));

    internal bool CanEnterNativePauseMenu => Alive && ((!InputLocked && !spawning) || X2RematchAllowsPause) && !Freezed && !Dying &&
        !teleporting && !VictoryPosing && !CrossingBossDoor && !ScriptedWalking && !CaptureBlocksPause;

    private FixedSingle EffectiveLadderSpeed => Engine.GetArmoredLadderSpeed(Physics.LadderSpeed);

}

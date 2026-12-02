using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X1;

/// <summary>X1 small object 2B, $83:F945; subtype data $86:E025. Armor uses assembly 4F
/// selectors 0E..17 and 1C/1D. Debris cannot cause damage or allocate another enemy.</summary>
public sealed class ArmorSoldierDebris : OriginalAnimatedEnemy
{
    public ArmorSoldierDebris()
    {
    }
    public override EnemyDefinition Definition => ArmorSoldier.Data;
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    public int Selector
    {
        get; set;
    }
    public short NativeVelocityX
    {
        get; set;
    }
    public short NativeVelocityY
    {
        get; set;
    }
    public Direction Facing
    {
        get; set;
    }
    public string SourcePalette
    {
        get; set;
    }
    private int age;
    [Precache]
    internal static void Precache()
    {
    } // Owner precaches the shared 4F sheet.
    protected override void InitializeOriginalControl()
    {
        Direction = Facing;
        age = 0;
        Health = 1;
        ContactDamage = 0;
        HitResponse = HitResponse.IGNORE;
        Invincible = true;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        if (SourcePalette != null)
            PaletteName = SourcePalette;
        SetOriginalAnimation(Selector);
    }
    protected override void ThinkOriginalControl()
    {
        if (++age == 180)
        {
            Kill();
            return;
        }
        NativeVelocityY = unchecked((short) (NativeVelocityY - 0x30)); // $828174, before motion.
        MoveOriginal(NativeVelocityX, NativeVelocityY);
        AdvanceOriginalAnimation();
        Visible = ((age >> 1) & 1) == (Index & 1); // Alternating presentation groups; no hostile collision.
    }
}

using System;
using System.Buffers.Binary;
using System.Text.Json;
using XSharp.Math.Fixed;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

/// <summary>Shared effect 0C. Selector zero retains the X3 import contract. Its slot and clock also run without a presentation sheet.</summary>
internal sealed class X3WaterSplash : SpriteEffect
{
    internal const string Sheet = "X3 Water Splash";
    private static ReadOnlySpan<byte> Durations => [4, 4, 6, 6, 6, 8, 8];
    private const int Script = 0xAB1C;
    private int elapsed;
    private long initialized;
    [XSharp.Serialization.NotSerializable] private int importedBreathPhase;

    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;

    internal int Selector { get; set; }
    internal int? BreathPhase => Selector == 3 && elapsed > 0 ? (elapsed - 1) % 20 + 1 : null;

    [Precache]
    internal new static void Precache()
    {
        if (Engine.GetSpriteSheetByName(Sheet) != null) return;
        using var stream = Engine.OpenAssetForPrecache("Sprites.Water.json");
        using var doc = JsonDocument.Parse(stream);
        var frames = doc.RootElement.GetProperty("Frames");
        var sheet = Engine.CreateSpriteSheet(Sheet, true, true);
        sheet.CurrentTexture = Engine.CreateImageTextureFromAsset("Sprites.Water.png");
        // Group $1A has the same pivots, tiles and visible colors in all three games.
        Add("Original", [0, 1, 2, 3, 4, 5, 6]);
        Add("Exit", [0, 1, 13, 14, 15, 5, 6]);
        Add("Bubble", [7, 8, 9, 10, 11, 12]);
        sheet.ReleaseCurrentTexture();

        void Add(string name, ReadOnlySpan<int> indexes)
        {
            var sequence = sheet.AddFrameSquence(name);
            foreach (int index in indexes)
            {
                var f = frames[index];
                sequence.AddFrame((FixedSingle)f.GetProperty("OriginX").GetInt32(), f.GetProperty("OriginY").GetInt32(),
                    f.GetProperty("Left").GetInt32(), f.GetProperty("Top").GetInt32(),
                    f.GetProperty("Width").GetInt32(), f.GetProperty("Height").GetInt32());
            }
        }
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        MirrorAnimationFromDirection = false;
        // The shared bubble packet starts at image seven. Never substitute
        // its frames for a missing selector-zero animation.
        if (Engine.GetSpriteSheetByName(Sheet)?.GetFrameSequence("Original")?.Count == Durations.Length)
        {
            SpriteSheetName = Sheet;
            if (Engine.GetSpriteSheetByName(Sheet).GetFrameSequence("Exit") != null)
                SetAnimationNames("Original", "Exit", "Bubble");
            else
                SetAnimationNames("Original");
        }
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        initialized = Engine.FrameCounter;
        Animating = KillOnOffscreen = CheckCollisionWithSolidSprites = false;
        // $01:F64F branches directly to $01:F677 on initialization.
        if (Selector != 0 && CurrentAnimation != null)
            SetCurrentAnimationByName(Selector == 1 ? "Exit" : "Bubble", 0);
        if (importedBreathPhase != 0)
        {
            // The imported position already includes the most recent move.
            elapsed = importedBreathPhase;
            importedBreathPhase = 0;
            Velocity = (0, FixedSingle.FromSubpixels(-320));
            Present(CurrentParticle.Image(19 + elapsed) - 7, true);
            return;
        }
        elapsed = 0;
        AdvanceSplash();
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FrameCounter != initialized) AdvanceSplash();
    }

    internal static int Image(int age)
    {
        if (age <= 0) return -1;
        for (int i = 0; i < Durations.Length; i++)
        {
            if (age < Durations[i]) return i;
            age -= Durations[i];
        }
        return -1;
    }

    internal void AdvanceSplash()
    {
        if (Selector >= 2)
        {
            // $81:F13D, $01:EB94 and $01:F651. The follower sets bit 7
            // to slow selector 3 without changing its starting animation.
            Velocity = (0, FixedSingle.FromSubpixels(Selector switch { 2 => -512, 0x83 => -192, _ => -320 }));
            Origin += Velocity;
            // $81:F19A subtracts the tide before the three-pixel probe.
            var probe = Origin + (0, -3 - Engine.WaterTideOffset);
            if (!(Engine.World.ForegroundLayout.GetMapAtCell(probe.Y.Floor() >> 4, probe.X.Floor() >> 4)?.CollisionData
                    is Collision.CollisionData.WATER or Collision.CollisionData.WATER_SURFACE || InDynamicWater(Origin)) ||
                Engine.Camera is { } view && !InSubmissionWindow(view, rising: true))
            {
                Kill();
                return;
            }
            // $01:EBB2 moves immediately and skips the first clock tick.
            // Scripts 3 and $83 start four five-tick records into script 2.
            int scriptTick = elapsed++ + (Selector == 2 ? 0 : 20);
            Present(CurrentParticle.Image(scriptTick) - 7, true);
            return;
        }
        // X2 $01:EBBE copies the current waterline on each subsequent update.
        if (DynamicWater?.GetSurfaceY(Origin) is int line)
            Origin += (0, line - Origin.Y.Floor());
        // X1 $81:F16F writes the display offset at +$19. The entity's
        // actual Y word and retained fraction are independent of the tide.
        if (CurrentAnimation != null)
            CurrentAnimation.Offset = (0, Engine.WaterTideOffset);
        int image = Image(++elapsed);
        if (image < 0 || Engine.Camera is { } camera && !InSubmissionWindow(camera, rising: false))
        {
            Kill();
            return;
        }
        Present(image, true);
    }

    private bool InSubmissionWindow(Camera camera, bool rising)
    {
        if (Engine.UseOriginalObjectSlots && Engine.CurrentGame == Content.OriginalGame.X2)
        {
            // $01:EBF5 -> $00:D859 tests the integer center, with
            // horizontal and vertical margins of 32 and 16 respectively.
            int x = Origin.X.Floor() - camera.Left.Floor();
            int y = Origin.Y.Floor() - camera.Top.Floor();
            return unchecked((ushort) (x + 32)) < 320 && unchecked((ushort) (y + 16)) < 256;
        }
        return rising ? CurrentParticle.InView(Origin, camera, 32) :
            X3WeaponArea.Contains(Origin, Engine.EffectCameraLeftTop, camera.Width.Floor(), camera.Height.Floor(), 32);
    }

    private void Present(int image, bool submitted)
    {
        Visible = submitted && CurrentAnimation != null;
        if (CurrentAnimation != null && image >= 0) CurrentAnimation.CurrentFrame = image;
    }

    internal static bool TryReadX2Breath(ReadOnlySpan<byte> row, out int phase)
    {
        phase = 0;
        if (row.Length != 32 || row[0] != 1 || row[1] != 1 || row[10] != 0x0C || row[11] != 3 ||
            row[14] != 0x81 || row[19] is < 1 or > 5 || row[22] != 0x1A ||
            BinaryPrimitives.ReadUInt16LittleEndian(row[26..]) != 0 ||
            BinaryPrimitives.ReadUInt16LittleEndian(row[28..]) != 320 ||
            BinaryPrimitives.ReadUInt16LittleEndian(row[30..]) != 0) return false;

        // $2F:C869 starts a repeating sequence of four five-tick poses.
        // Recover the position in the loop without inferring an age.
        int offset = BinaryPrimitives.ReadUInt16LittleEndian(row[20..]) - 0xC869;
        if (offset is not (0 or 3 or 6 or 9) || row[15] != (offset == 9 ? 0x80 : 0) ||
            (row[23] & 127) != CurrentParticle.Image(20 + 5 * (offset / 3))) return false;
        phase = 5 * (offset / 3) + 6 - row[19];
        return true;
    }

    internal void PrepareX2Breath(int phase)
    {
        Selector = 3;
        importedBreathPhase = phase;
    }

    internal static bool TryRead(ReadOnlySpan<byte> row, out int age)
    {
        age = 0;
        if (row.Length != 32 || row[0] != 1 || row[10] != 0x0C || row[11] != 0) return false;
        // A newly allocated record may still contain its previous script.
        if (row[1] == 0) return true;
        if (row[1] != 1 || row[22] != 0x1A || row[15] != 0) return false;
        int offset = BinaryPrimitives.ReadUInt16LittleEndian(row[20..]) - Script;
        int image = offset / 3;
        if (offset < 0 || offset % 3 != 0 || image >= Durations.Length ||
            (row[23] & 127) != image || row[19] == 0 || row[19] > Durations[image]) return false;
        for (int i = 0; i <= image; i++) age += Durations[i];
        age -= row[19];
        return age > 0;
    }

    internal void RestoreMotion(int age, byte flags)
    {
        elapsed = age;
        RestoreImportedAge(age);
        Present(Image(age), age > 0 && (flags & 0x80) != 0);
    }

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
}

using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

/// <summary>X1 Flame Pillar emergence/return and audio adapted from $87:BDB5..BEF2.
/// Warnings and floor fragments use the shared X1 small-effect slots.</summary>
public sealed class FlamePillar : OriginalAnimatedEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(FlamePillar), new(EnemyMotion.Stationary, EnemyAttack.None, EnemyDefense.Armored, Health: 12, Damage: 2, Speed: 0, Range: 160, Period: 120, Active: 64, JumpSpeed: 4, ShotSpeed: 3), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.PrecacheEntityAssets<FlamePillarSurface>();
        Engine.PrecacheEntityAssets<FlamePillarSpark>();
        Engine.PrecacheEntityAssets<FlamePillarFragment>();
    }

    private FlamePillarControl control = new();
    private Vector eventOrigin;
    public FixedSingle EmergenceDepth { get; set; } = 126;
    public bool UseOriginalTerrainPatches { get; set; } = true;

    protected override void InitializeOriginalControl()
    {
        eventOrigin = Origin;
        control.Initialize(eventOrigin, EmergenceDepth);
        Origin = control.Origin;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        SetOriginalAnimation(0);
    }

    protected override void ThinkOriginalControl()
    {
        // This script probes native map coordinates directly. The player's one-pixel
        // collision bias would make the probe and the terrain patch address different rows.
        var step = control.Step(point => (byte) (Engine.World.ForegroundLayout.GetMapFrom(point)?.CollisionData ?? 0));
        Origin = control.Origin;
        // The script retains return velocity during the wait without integrating it.
        Velocity = (0, -FixedSingle.FromSubpixels(control.UpwardSpeed));
        if (control.WarningSelector != 0)
            FlamePillarEffect.Warn(eventOrigin, control.WarningSelector);
        if (step.SoundCommand is { } sound)
            PlayNativeSound(sound, "Flame Pillar emergence");
        if (step.TerrainPatch is { } patch)
            ApplyTerrainPatch(patch);
        if (step.ResetAnimation)
            SetOriginalAnimation(0);
        else if (step.AdvanceAnimation)
            AdvanceOriginalAnimation();
    }

    private void ApplyTerrainPatch(byte patch)
    {
        // $84:C0AE/C0BF: stage-4 patches 0/1, four horizontal maps at (X-32,Y-37).
        // Custom levels keep their own map IDs; never overwrite them with SNES stage IDs.
        if (!UseOriginalTerrainPatches || Engine.CurrentGame != OriginalGame.X1 || Engine.CurrentStage != 4 || patch > 1 ||
            Engine.CurrentLevelPackage is not { } package || !package.Entries["level.json"].TryGetProperty("sourceSha1", out var source) ||
            !string.Equals(source.GetString(), Data.Art.RomSha1, System.StringComparison.OrdinalIgnoreCase))
            return;
        int firstMap = patch == 0 ? 0x186 : 0x182;
        var layout = Engine.World.ForegroundLayout;
        for (int col = 0; col < 4; col++)
        {
            var position = Origin + (-32 + col * 16, -37);
            if (layout.GetSceneFrom(position) != null)
                layout.SetMapLocal(position, Engine.ResolveLevelMap("ForegroundTilemap", firstMap + col));
        }
        if (patch == 0)
            Engine.BeginPillarImpactShake();
        FlamePillarEffect.BreakFloor(Origin);
    }

    // Native lifetime checks temporarily substitute the event Y ($87:BD7E..BDA3).
    public override bool IsOffscreen(VectorKind kind)
    {
        return kind == VectorKind.ORIGIN
        ? !Engine.Camera.BoundingBox.RoundOriginToFloor().Contains(eventOrigin.RoundToFloor()) : base.IsOffscreen(kind);
    }

    public override bool IsInLiveArea(VectorKind kind)
    {
        return kind == VectorKind.ORIGIN
            ? Engine.Camera.LiveBoundingBox.RoundOriginToFloor().Contains(eventOrigin.RoundToFloor()) : base.IsInLiveArea(kind);
    }

    protected override Box GetHitbox()
    {
        return new(-14, -61, 28, 122); // $86:D282: 00 00 0E 3D.
    }
}

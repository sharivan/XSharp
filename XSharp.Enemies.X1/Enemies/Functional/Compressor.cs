using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

/// <summary>X1 $83:E1BC: proximity, twenty-update tremor, accelerated descent,
/// command3D impact and delayed return. Column and plate remain separate shapes.</summary>
public sealed class Compressor : OriginalAnimatedEnemy, IPlayerSolidContactSource
{
    public static EnemyDefinition Data
    {
        get;
    } = new(typeof(Compressor), new(EnemyMotion.Drop,
        Defense: EnemyDefense.Armored, Health: 1, Damage: 4, Solid: true), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    internal CompressorMotion Motion { get; private set; } = null!;
    /// <summary>Optional level binding for original active object2A within forty X pixels.</summary>
    public bool PressureActorPresent
    {
        get; set;
    }
    private byte terrainBelow, terrainSide;
    [XSharp.Serialization.NamedSnapshotOnly] private Direction contactSide;
    public PlayerSolidContact GetPlayerSolidContact(Player player) =>
        Alive && !MarkedToRemove && !player.NoClip && player == Engine.Player ? new(contactSide, contactSide) : default;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
    }
    protected override void InitializeOriginalControl()
    {
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        terrainBelow = terrainSide = 0;
        contactSide = Direction.NONE;
        Motion = new(Origin);
        Origin = Motion.Origin;
        OriginalAnimation = Motion.Animation;
    }
    // $83:E200 restores Y before $80:D6D9 reads the queued actor.
    // The 48-pixel plate offset belongs only to the contact probes.
    protected override void ThinkOriginalControl()
    {
        contactSide = Direction.NONE;
        var player = Engine.Player;
        // The last tremor enters mode 6 but still uses mode 4's contact path.
        bool descending = Motion.Mode == 6;
        Motion.Advance(unchecked((ushort) (player?.Origin.X.Floor() ?? 0)), unchecked((ushort) (player?.Origin.Y.Floor() ?? 0)),
            PressureActorPresent || Motion.Mode == 2 && Engine.Entities.OfType<FactoryChuteBody>().Any(b =>
                b.Alive && !b.MarkedToRemove && System.Math.Abs(b.Origin.X.Floor() - Origin.X.Floor()) < 40),
            Resolve, () => PushPlayer(descending), plate => Engine.Entities.OfType<FactoryChuteBody>().Any(b =>
                b.Alive && !b.MarkedToRemove && b.UnderPlate(plate, b.Origin)));
        Origin = Motion.Origin;
        Velocity = (0, FixedSingle.FromSubpixels(-Motion.Upward));
        foreach (var shot in Engine.Entities.OfType<Weapon>())
            if (shot.Alive && !shot.MarkedToRemove && shot.Shooter == player && shot.Hitbox.RoundOriginToFloor().IsOverlaping(ColumnBox))
                shot.Hit(this);
        if (Motion.RequestsImpact)
            PlayNativeSound(0x3D, "Compressor ground impact");
    }
    private X1TerrainResult Resolve(CompressorTerrainQuery q)
    {
        var r = X1EnemyTerrain.Resolve(q.Moved, unchecked((ushort) q.Previous.X.Floor()), unchecked((ushort) q.Previous.Y.Floor()),
            q.Upward, 80, 0, false, new(0, 48, 30, 16, 0),
            p => (byte) (Engine.World.ForegroundLayout.GetMapFrom(new Vector(p.X, p.Y) + Consts.WORLD_OFFSET)?.CollisionData ?? 0), terrainBelow, terrainSide);
        terrainBelow = r.Below;
        terrainSide = r.Side;
        return r;
    }
    private Box ColumnBox => Motion.Origin + new Box(-13, -74, 26, 108);
    private void PushPlayer(bool descending)
    {
        if (Engine.Player is not { Alive: true, NoClip: false } player)
            return;
        Push(ColumnBox, false);
        Push(Motion.Origin + new Box(-30, 32, 60, 32), true);

        void Push(Box box, bool plate)
        {
            // $84:9C0E uses integer centers and counts the coincident edge pixel.
            // $82:D7D0 resolves the column first, then samples the player again.
            box = box.RoundOriginToFloor();
            var target = player.Hitbox.RoundOriginToFloor();
            var dx = target.Center.X - box.Center.X;
            var dy = target.Center.Y - box.Center.Y;
            int overlapX = (box.Width / 2 + target.Width / 2 - dx.Abs).Floor() + 1;
            int overlapY = (box.Height / 2 + target.Height / 2 - dy.Abs).Floor() + 1;
            if (overlapX <= 0 || overlapY <= 0)
                return;
            if (overlapY >= 8)
            {
                player.Origin += ((System.Math.Min(overlapX, 7) - 1) * (dx < 0 ? -1 : 1), 0);
                contactSide = dx < 0 ? Direction.RIGHT : Direction.LEFT;
            }
            else if (dy < 0)
                player.Origin -= (0, System.Math.Min(overlapY, 3) - 1);
            else if (plate && descending)
            {
                // $83:E2FC..E33F subtracts the same bounded underside push
                // before checking for crush damage, even while MoveClock waits.
                if (player.Landed)
                    Hurt(player, ContactDamage);
            }
            else
                player.Origin += (0, System.Math.Min(overlapY, 3));
        }
    }
    protected override Box GetHitbox()
    {
        return new(-30, 32, 60, 32);
    }

    protected override Box GetCollisionBox()
    {
        return new(-30, 32, 60, 32);
    }
}

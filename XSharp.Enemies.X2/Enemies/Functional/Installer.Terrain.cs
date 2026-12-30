using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Enemies.X2;

public sealed partial class Installer : IPlayerSolidContactSource
{
    // $04:E384, transposed from the native three vertical runs into rows.
    private static readonly int[] PlacedMaps = [5, 6, 7, 41, 22, 23, 57, 38, 39];

    [NamedSnapshotOnly] private bool usesTerrain;
    [NamedSnapshotOnly] private bool linkedReceiver;
    [NamedSnapshotOnly] private Direction contact;
    [NamedSnapshotOnly] private Direction wall;

    public PlayerSolidContact GetPlayerSolidContact(Player player) => new(contact, wall);

    void IPlayerSolidContactSource.AddResolvedSolids(Player player, EntitySet<Sprite> solids)
    {
        // The 48-pixel graphic and the 52-pixel receiver are alternatives.
        // Installed blocks already use ordinary foreground cells.
        if (usesTerrain && Engine.UpdatePlayerPhysicsBeforeActors &&
            motion.Phase is not (InstallerPhase.Installed or InstallerPhase.Inactive or InstallerPhase.Retired))
            solids.Add(this);
    }

    private bool CanInstall()
    {
        if (Engine.CurrentGame != OriginalGame.X2 || Engine.CurrentStage != 5 ||
            Engine.World?.ForegroundLayout == null) return false;
        try
        {
            return Engine.ResolveLevelMap("ForegroundTilemap", 0)?.CollisionData == CollisionData.NONE &&
                PlacedMaps.All(id => Engine.ResolveLevelMap("ForegroundTilemap", id)?.CollisionData == CollisionData.SOLID);
        }
        catch (ArgumentOutOfRangeException)
        {
            // Authored layouts can omit the original level's map recipes.
            return false;
        }
    }

    private void WriteFootprint(Vector center, bool place)
    {
        var layout = Engine.World.ForegroundLayout;
        for (int i = 0; i < PlacedMaps.Length; i++)
        {
            Vector point = center + ((i % 3 - 1) * Consts.MAP_SIZE, (i / 3 - 1) * Consts.MAP_SIZE);
            if (!layout.BoundingBox.Contains(point)) continue;
            layout.SetMapLocal(point, Engine.ResolveLevelMap("ForegroundTilemap", place ? PlacedMaps[i] : 0));
        }
    }

    private void LeaveBlock(bool breakable)
    {
        // $2A:CA4A..CAB1 tries the optional shot receiver before the map
        // update. No free actor slot still commits a solid foreground block.
        if (!usesTerrain || breakable)
        {
            var slots = usesTerrain && Engine.UseOriginalObjectSlots ? X2EnemyFactories.EnsureDispatcher(Engine) : null;
            if (slots is not { HasFreeEnemySlot: false } && Engine.Entities.TryCreate<Installer>(out var reference))
            {
                var block = reference.Target;
                block.Pattern = breakable ? InstallerPattern.InstalledBreakable : InstallerPattern.InstalledSolid;
                block.Origin = usesTerrain ? PixelOrigin : Origin;
                block.installedExit = motion.RetireAtX;
                block.inheritedHealth = Health;
                if (slots != null)
                {
                    if (!slots.AllocateLinkedEnemy(block, out var slot))
                        throw new InvalidOperationException("Installer receiver slot changed during allocation.");
                    block.linkedReceiver = true;
                    block.Origin = slot.ApplyFractions(PixelOrigin);
                }
                block.Spawn();
            }
        }
        if (usesTerrain) WriteFootprint(PixelOrigin, true);
    }

    private void ResolveContact()
    {
        contact = wall = Direction.NONE;
        if (!usesTerrain || motion.Phase is InstallerPhase.Installed or InstallerPhase.Inactive) return;
        var player = Engine.Player;
        contact = X2MovingSolid.Probe(player, Origin, 26, 26, out var correction, out wall);
        if (contact == Direction.NONE) return;
        if (contact == Direction.UP && player.CheckCollisionWithWorld && player.WorldCollider.Landed)
            Hurt(player, 127);
        player.Origin += correction;
    }

    private void ApplyDisplacement()
    {
        // $08:CD2E applies the moving block's whole-pixel delta to a rider.
        // Relocating to the next block is not a movement step.
        if (contact == Direction.NONE || Engine.Player is not { Alive: true } player) return;
        if (contact == Direction.DOWN)
            player.Origin += motion.Origin.RoundToFloor() - PixelOrigin;
        // $2A:C8BF only issues a damage request with both side bits set.
        if (motion.Phase != InstallerPhase.Waiting && player.CheckCollisionWithWorld &&
            (contact == Direction.RIGHT && player.WorldCollider.BlockedLeft ||
             contact == Direction.LEFT && player.WorldCollider.BlockedRight))
            Hurt(player, 127);
    }

    protected override bool OnBreak()
    {
        // $2A:CA01. A routine exit leaves the installed terrain intact.
        if (usesTerrain && Pattern == InstallerPattern.InstalledBreakable) WriteFootprint(PixelOrigin, false);
        return base.OnBreak();
    }

    protected override void OnDeath()
    {
        // $2A:C9BF closes a completed route via $00:DB5C. Keep its
        // camera placement consumed, even when the last block was shot.
        if (usesTerrain && SpawnOnCameraColumn && !KilledOnOffscreen)
            Respawnable = false;
        if (linkedReceiver)
        {
            Engine.Entities.OfType<X2ActorDispatcher>().FirstOrDefault()?.ReleaseEnemySlot(this);
            linkedReceiver = false;
        }
        contact = wall = Direction.NONE;
        base.OnDeath();
    }
}

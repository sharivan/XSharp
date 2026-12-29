using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

public partial class Player
{
    [XSharp.Serialization.NotSerializable]
    private X1ArmorTerrainControl armorTerrain;
    [XSharp.Serialization.NotSerializable]
    private bool armorHeadMotionStopped;
    internal X1ArmorTerrainControl.State ArmorTerrainState => armorTerrain?.Snapshot ?? default;
    internal void RestoreArmorTerrain(X1ArmorTerrainControl.State state)
    {
        (armorTerrain ??= new()).Restore(state);
    }

    internal void ResetArmorTerrain()
    {
        armorTerrain?.Reset();
        armorHeadMotionStopped = false;
    }
    private bool CanUseArmorTerrain => !NoClip && !spawning && !teleporting && !Dying && !TakingDamage &&
        !CrossingBossDoor && !ScriptedWalking && MountedVehicle == null && !IsCaptured && CheckCollisionWithWorld;

    private bool QueueArmorHeadContact()
    {
        if (!CanUseArmorTerrain || Engine.PlayerArmorEquipment.Helmet?.Game != OriginalGame.X1 ||
            Velocity.Y >= 0 || !(Jumping || GoingUp || WallJumping))
            return false;
        var layout = Engine.World.ForegroundLayout;
        if (layout.GetMapFrom(X1ArmorTerrainControl.HeadProbe(Origin, true) + Consts.WORLD_OFFSET)?.CollisionData != CollisionData.BREAKABLE &&
            layout.GetMapFrom(X1ArmorTerrainControl.HeadProbe(Origin, false) + Consts.WORLD_OFFSET)?.CollisionData != CollisionData.BREAKABLE)
            return false;
        (armorTerrain ??= new()).QueueHead();
        return true;
    }

    private bool UpdateArmorHeadBonk()
    {
        armorHeadMotionStopped = false;
        if (Engine.Paused)
            return false;
        if (WasBlockedUp)
            QueueArmorHeadContact(); // Deferred profiles consume the same contact on their next tick.
        if (armorTerrain == null)
            return false;
        if (!CanUseArmorTerrain || Engine.PlayerArmorEquipment.Helmet?.Game != OriginalGame.X1)
        {
            ResetArmorTerrain();
            return false;
        }
        if (armorTerrain.TakeHeadRequest())
        {
            bool right = BreakArmorMap(X1ArmorTerrainControl.HeadProbe(Origin, true));
            bool left = BreakArmorMap(X1ArmorTerrainControl.HeadProbe(Origin, false));
            if (right || left)
            {
                WasBlockedUp = false;
                armorTerrain.BeginHeadBonk();
                armorHeadMotionStopped = true;
                Engine.BeginHeadImpactShake();
            }
        }
        else
            armorHeadMotionStopped = armorTerrain.AdvancePause();
        if (!armorHeadMotionStopped)
            return false;
        UpdateWeaponInput();
        UpdateBusterChargeEffects();
        if (PressedStart)
            Engine.PauseGame();
        return true;
    }

    private void BreakArmorBootTerrain(Direction wall)
    {
        if (CanUseArmorTerrain && Engine.PlayerArmorEquipment.Legs?.Game == OriginalGame.X1)
            BreakArmorMap(X1ArmorTerrainControl.BootProbe(Origin, wall == Direction.RIGHT), boots: true);
    }

    private bool BreakArmorMap(Vector position, bool boots = false)
    {
        // Native probes use unshifted map pixels; placed engine terrain has
        // WORLD_OFFSET (one pixel upward), like the existing ceiling probes.
        if (!Engine.World.ForegroundLayout.TryBreakMap(position + Consts.WORLD_OFFSET))
            return false;
        Engine.PlayNativeSound(OriginalGame.X1, 0x23, "Armor terrain break", "Player");
        Engine.SpawnX1TerrainDebris(this, boots, position.X >= Origin.X);
        return true;
    }

    protected override void OnPostRender()
    {
        // $81:8514 returns without calling the native Player animation clock.
        // Keep blinking/palette handling alive while holding the existing pose.
        bool animating = Animating;
        // The walk request still displays its outgoing cell. X3 initializes
        // the standing script on the following visit without advancing it.
        bool holdIdle = (x3WalkIdlePending || x3IdleInitializing) && Standing &&
            (!Shooting || UsesX3GroundPresentation);
        if (armorHeadMotionStopped || GigaCrushInvulnerable || holdIdle || HoldScriptedWalkFrame)
            Animating = false;
        try
        {
            base.OnPostRender();
        }
        finally { Animating = animating; }
    }
}

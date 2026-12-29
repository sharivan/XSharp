using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.World;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Objects.X1;

public sealed partial class X1CaveRoom
{
    public enum Step : byte
    {
        Waiting, Align = 2, Seal = 4, Battle = 6, LoadCapsule = 8,
        Upgrade = 10, Open = 12, Release = 14
    }

    [XSharp.Serialization.Serializable]
    private sealed class Encounter
    {
        internal Step Phase;
        internal byte Rows, Remaining;
        internal EntityReference<X1CapsulePlayerScene> Wait;
        internal EntityReference<Sprite> Body;
        internal bool Locked;
        internal Box SavedBounds;
        internal Vector SavedOrigin;
        internal Vector[] SavedExtensions;
    }

    [XSharp.Serialization.NamedSnapshotOnly] private Encounter encounter;
    [XSharp.Serialization.NamedSnapshotOnly] private EntityReference<Player> clearedBy;
    public Step Phase => encounter?.Phase ?? Step.Waiting;
    public byte Rows => encounter?.Rows ?? 0;
    public int Remaining => encounter?.Remaining ?? 0;

    private Vector Corner => PixelOrigin - (0, 64);
    private static bool HasEncounter => Engine.Content.GetDefaultActorType(OriginalGame.X1, 9) != null;

    private bool Cleared => clearedBy?.Target is { Alive: true, MarkedToRemove: false, Dying: false } player &&
        player == Engine.Player && player.Health > 0;
    public override bool CanSpawnFromProximity() => !Cleared && base.CanSpawnFromProximity();

    // The placement contains the reward properties. The room owns admission.
    // Keep other authored capsules outside this room independent.
    bool IX1BodyCapsuleGate.Holds(ArmorCapsule capsule) => HasEncounter && Inside(capsule);

    private bool Inside(ArmorCapsule capsule)
    {
        var local = capsule.PixelOrigin - Corner;
        return capsule.Game == OriginalGame.X1 && capsule.Part == ArmorParts.Body &&
            local.X >= 0 && local.X < 256 && local.Y >= 0 && local.Y < 256;
    }

    [Precache]
    internal static void Precache()
    {
        var type = Engine.Content.GetDefaultActorType(OriginalGame.X1, 9);
        if (type == null) return;
        Engine.PrecacheEntityAssets(type);
        Engine.PrecacheEntityAssets<X1CaveBlock>();
        Engine.PrecacheEntityAssets<X1CaveDebris>();
        Engine.PrecacheEntityAssets<X1CapsulePlayerScene>();
    }

    private bool EnterRoom(Player player)
    {
        if (!Engine.Entities.TryCreate<X1CapsulePlayerScene>(out var wait, new { PlayerOwner = player }))
            return false;
        encounter.Wait = wait;
        wait.Target.Spawn();
        encounter.Phase = Step.Align;
        encounter.SavedBounds = Engine.CameraConstraintsBox;
        encounter.SavedOrigin = Engine.CameraConstraintsOrigin;
        encounter.SavedExtensions = Engine.CameraConstraints.ToArray();
        encounter.Locked = true;
        var corner = Corner;
        Engine.SetCameraConstraints(corner, Array.Empty<Vector>(), new CameraConstraintRequest(
            corner.X, corner.X + Engine.Camera.Width, corner.Y, corner.Y + Engine.Camera.Height, CameraConstraintEdges.All));
        return true;
    }

    private void ReleasePlayer()
    {
        if (encounter.Wait?.Target is { } wait)
        {
            wait.Release();
            wait.Kill();
            encounter.Wait = null;
        }
    }

    private void VisitRoom(Player player)
    {
        switch (encounter.Phase)
        {
            case Step.Align:
                if (Engine.Camera.Left.Floor() != Corner.X.Floor()) return;
                encounter.Phase = Step.Seal;
                encounter.Rows = 6;
                encounter.Remaining = 60;
                return;

            case Step.Seal:
                if (--encounter.Remaining != 0) return;
                if (!X1CaveBlock.Request(Corner + (16, 0)))
                {
                    encounter.Remaining = 1;
                    return;
                }
                if (--encounter.Rows != 0)
                {
                    encounter.Remaining = 60;
                    return;
                }
                ReleasePlayer();
                Engine.Content.TryCreate(OriginalGame.X1, 9, Engine, 0, Corner + (208, -32), out var body);
                if (body == null)
                {
                    // $87:FBFE leaves both counters at zero. Retain the
                    // first underflow and limit edits to valid programs.
                    encounter.Phase = Step.Open;
                    return;
                }
                encounter.Body = Engine.Entities.GetReferenceTo(body);
                body.Spawn();
                encounter.Phase = Step.Battle;
                return;

            case Step.Battle:
                if (encounter.Body?.Target is { MarkedToRemove: false } actor && (actor.Alive || actor.Spawning))
                    return;
                encounter.Body = null;
                encounter.Phase = Step.LoadCapsule;
                encounter.Remaining = 96;
                return;

            case Step.LoadCapsule:
                if (--encounter.Remaining != 0) return;
                var capsule = Engine.Entities.OfType<ArmorCapsule>().FirstOrDefault(Inside);
                if (capsule == null || !AdmitCapsule(capsule))
                {
                    // $87:FC37 prepares these counters before its unmatched
                    // short return. No emulated control transfer is assumed.
                    Open(2);
                    return;
                }
                encounter.Phase = Step.Upgrade;
                return;

            case Step.Upgrade:
                if (Engine.InspectArmorCapsule(OriginalGame.X1, ArmorParts.Body) == ArmorCapsuleAdmission.AlreadyAcquired)
                    Open(180);
                return;

            case Step.Open:
                if (ReleaseDelay > 0) ReleaseDelay--;
                encounter.Remaining = unchecked((byte)(encounter.Remaining - 1));
                if (encounter.Remaining != 0) return;
                if (encounter.Rows == 0)
                {
                    Open(20);
                    return;
                }
                var row = Corner + (0, (6 - encounter.Rows) * 32);
                X1CaveBlock.Edit(row, encounter.Rows);
                var point = row + (16, 16);
                Engine.PlayNativeSound(OriginalGame.X1, 0x23, "Cave barrier opening", GetType().FullName);
                Engine.SpawnX1ImpactExplosion(point);
                X1CaveDebris.Burst(point);
                if (--encounter.Rows == 0)
                {
                    encounter.Phase = Step.Release;
                    encounter.Remaining = 255;
                }
                else encounter.Remaining = 20;
                return;

            case Step.Release:
                ReleaseDelay--;
                if (--encounter.Remaining != 0) return;
                foreach (var marker in Engine.Entities.OfType<X1CaveGenerator>()) marker.ReleaseForLife(player);
                clearedBy = Engine.Entities.GetReferenceTo(player);
                encounter.Locked = false;
                Engine.SetCameraConstraints(Corner, Array.Empty<Vector>(), new CameraConstraintRequest(
                    0, 7424 + Engine.Camera.Width, Corner.Y, Corner.Y + 287 + Engine.Camera.Height, CameraConstraintEdges.All));
                RetireForProximity();
                return;
        }
    }

    private static bool AdmitCapsule(ArmorCapsule capsule)
    {
        if (capsule.Alive || capsule.Spawning) return true;
        var slots = SnesObjectPoolController.GetOrCreate(Engine, 0x0E68, 64, 15);
        if (!slots.TryAdmitX1Actor(capsule, capsule.Origin)) return false;
        capsule.Spawn();
        return true;
    }

    private void Open(byte delay)
    {
        encounter.Phase = Step.Open;
        encounter.Rows = 6;
        encounter.Remaining = delay;
        ReleaseDelay = delay + 5 * 20 + 255;
    }

    protected override void OnDeath()
    {
        if (encounter is { Locked: true })
        {
            ReleasePlayer();
            var bounds = encounter.SavedBounds;
            Engine.SetCameraConstraints(encounter.SavedOrigin, encounter.SavedExtensions, new CameraConstraintRequest(
                bounds.Left, bounds.Right, bounds.Top, bounds.Bottom, CameraConstraintEdges.All));
            encounter.Locked = false;
        }
        base.OnDeath();
    }
}

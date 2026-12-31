using System.Runtime.CompilerServices;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>Appearance of the playable record after the Intro handoff.
/// The actual player continues to own input, damage, physics and weapons.</summary>
internal sealed class X3ZeroPresentation : Entity, IPlayerPoseEffect
{
    private static readonly ConditionalWeakTable<BaseEngine, byte[]> Scripts = new();
    private EntityReference<Player>? participant;
    private X3ZeroPoseControl pose = new();
    public override bool UpdateAfterCamera => true;
    internal int Image => pose.Pose;
    internal byte Remaining => pose.Remaining;

    [Precache]
    internal static void Prepare()
    {
        var assembly = typeof(X3ZeroPresentation).Assembly;
        // Groups $4A, $4B and $50 face left at +$11 bit 6 clear.
        // The active player and his weapon use right-facing source frames.
        var data = Engine.PrecacheObjectBank("Objects/X3/ZeroBody.bin", [Player.X3ZeroBodySheet], 0, 112 + 14,
            0x3FD0E8 - X3ZeroPoseControl.Scripts, 64, 96, 1, 128, assembly, mirrorHorizontally: true);
        Engine.PrecacheObjectBank("Objects/X3/ZeroBlade.bin", [Player.X3ZeroBladeSheet], 0, 14,
            0, 96, 96, 1, 128, assembly, mirrorHorizontally: true);
        // Older packs can still enter and leave the scene. The existing
        // buster art remains available when this optional bank is absent.
        Engine.PrecacheObjectBank("Objects/X3/ZeroBuster.bin", [XSharp.Engine.Entities.Weapons.NativeX3Buster.ZeroSheet],
            0, 28, 0, 0x48, 96, 1, 96, assembly, mirrorHorizontally: true);
        Scripts.AddOrUpdate(Engine, data);
    }

    internal static bool Ready => Scripts.TryGetValue(Engine, out var data) && data.Length != 0 &&
        Engine.GetSpriteSheetByName(Player.X3ZeroBodySheet) != null &&
        Engine.GetSpriteSheetByName(Player.X3ZeroBladeSheet) != null;

    internal static int Read(int address, bool one)
    {
        var bytes = Scripts.GetValue(Engine, _ => throw new InvalidOperationException("Missing Zero actor resources."));
        int i = address - X3ZeroPoseControl.Scripts;
        return one ? bytes[i] : bytes[i] | bytes[i + 1] << 8;
    }

    internal void Start(Player player)
    {
        participant = Engine.Entities.GetReferenceTo(player);
        pose = new();
        Spawn();
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;

    protected override void OnThink()
    {
        base.OnThink();
        if (participant?.Target is not { Alive: true, PlayingX3Zero: true } player || player != Engine.Player)
        {
            Kill();
            return;
        }
        if (Engine.Paused) return;
        var cell = player.X3ZeroPose;
        pose.Advance(cell.Image, cell.Selector, Read);
    }

    PlayerPoseOverlay? IPlayerPoseEffect.GetPlayerPose(Player player) =>
        player.PlayingX3Zero && participant?.Target == player ? new(Player.X3ZeroBodySheet, pose.Pose) : null;
}

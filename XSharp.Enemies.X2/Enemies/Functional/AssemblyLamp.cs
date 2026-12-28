using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>The two $33 programs spawned by the leading items. $07:F3DE
/// retires their exact slots and rewrites the resting colors at departure.</summary>
internal sealed class AssemblyLamp : Entity
{
    private int piece, position, order;
    private int Count => piece == 0 ? 3 : 1;
    private int Destination => piece == 0 ? 92 : 79;
    protected override bool ContactsEnabledByDefault => false;
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => order;

    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<BaseEngine, byte[]> programs = new();

    [Precache]
    internal static void Precache() { }

    internal static void SetProgram(byte[] data) => programs.AddOrUpdate(Engine, data);

    internal static EntityReference<AssemblyLamp>? Start(AssemblyBelt item)
    {
        int piece = item.Motion.Piece;
        if (piece >= 2 || item.Motion.Station >= 8 || !item.Motion.Batch.Loaded) return null;
        int dx = item.PixelOrigin.X.Floor() - Engine.Camera.Left.Floor();
        if (dx is <= 0 or > 256) return null;
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40);
        if (!pool.Pool.HasFree || !Engine.Entities.TryCreate<AssemblyLamp>(out var reference)) return null;
        var lamp = reference.Target;
        if (!pool.TryReserveUntilDeath(lamp, out var slot))
            throw new InvalidOperationException("Factory light slot changed during admission.");
        lamp.piece = piece;
        lamp.order = slot.Address == 0 ? 200 : 200 + (slot.Address - 0x1818) / 32;
        lamp.Origin = item.PixelOrigin;
        lamp.Spawn();
        return reference;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (position == 0)
        {
            if (Engine.Entities.OfType<AssemblyLamp>().Any(other => other != this &&
                other.Alive && !other.MarkedToRemove && other.piece == piece))
            {
                Kill();
                return;
            }
            position = 1;
            return;
        }
        var player = Engine.Player;
        if (player is not { Alive: true } || player.Health <= 0 ||
            (uint)player.PixelOrigin.X.Floor() >= 7872 || (uint)player.PixelOrigin.Y.Floor() >= 8191) return;
        int clock = position - 1;
        int duration = piece == 0 ? 8 : 4;
        if (clock % duration == 0)
            Write((piece == 0 ? 8 : 26) + clock / duration * Count * 2);
        position = 1 + (clock + 1) % (piece == 0 ? 24 : 32);
    }

    internal void Stop()
    {
        Write(piece == 0 ? 0 : 6);
        Kill();
    }

    private void Write(int offset)
    {
        if (!programs.TryGetValue(Engine, out var data)) return;
        Span<Color> colors = stackalloc Color[Count];
        for (int i = 0; i < colors.Length; i++)
        {
            int word = BinaryPrimitives.ReadUInt16LittleEndian(data.AsSpan(offset + i * 2));
            // Stage palettes use the high five bits of each eight-bit channel.
            colors[i] = new Color((word & 31) << 3, ((word >> 5) & 31) << 3, ((word >> 10) & 31) << 3);
        }
        Engine.ForegroundPalette?.SetColors(Destination, colors);
        if (Engine.ForegroundPalette != Engine.BackgroundPalette)
            Engine.BackgroundPalette?.SetColors(Destination, colors);
    }
}

using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;
using static XSharp.Engine.Players.X3TriadThunderData;

namespace XSharp.Engine.Players;

/// <summary>X3 USA actor $1B, connecting arcs and outgoing lightning.</summary>
[Serializable]
internal sealed class X3TriadArc
{
    private X3WeaponAnimation animation = new();
    private SnesObjectSlot slot;
    private int contact;
    private int index;
    public byte Routine { get; private set; }
    public int Phase { get; private set; }
    public int Timer { get; private set; }
    public bool Visible { get; private set; }
    public bool CanDamage { get; private set; }
    public bool Mirror { get; private set; }
    public bool Flip { get; private set; }
    public byte? Sound { get; private set; }
    public byte Image => animation.Frame;
    public Vector Origin { get; private set; }
    public Vector Velocity { get; private set; }
    public bool ScatterRequested { get; private set; }
    private static byte Data(int address) => ArcData[address - 0xB93C];
    private static int Word(int address) => unchecked((short)(Data(address) | Data(address + 1) << 8));
    internal ushort HitboxAddress => (ushort)contact;
    public Box Hitbox => X3WeaponHitboxes.At(HitboxAddress, Mirror, Flip);

    private void Select(int address)
    {
        int selector = Data(address + index);
        Mirror = (selector & 128) != 0;
        animation.Set(11, (byte)(selector & 127));
    }

    public void Begin(int node, bool outgoing, bool flipped, X3TriadNode.Input input, SnesObjectSlot allocation = default,
        ushort? previousBox = null)
    {
        if ((uint)node > 2) throw new System.ArgumentOutOfRangeException(nameof(node));
        index = node;
        slot = allocation;
        Routine = 2;
        Phase = outgoing ? 4 : 0;
        Timer = outgoing ? 0 : 30;
        CanDamage = outgoing;
        ScatterRequested = false;
        Sound = outgoing ? (byte)0x3E : (byte)0x3D;
        Flip = flipped;
        Select(outgoing ? 0xB995 : 0xB983);
        Velocity = Vector.NULL_VECTOR;
        if (outgoing)
        {
            int i = Data(0xB980 + index) * 2;
            Velocity = new(FixedSingle.FromSubpixels(4 * Speeds[i]),
                FixedSingle.FromSubpixels((Flip ? 4 : -4) * Speeds[i + 1]));
            // $01:9D48 jumps to $9E4E. Only the next update calls $9E8A.
            if (previousBox.HasValue) contact = previousBox.Value;
            else UpdateContact();
        }
        else contact = index == 0 ? 0xB940 : 0xB944;
        Follow(input.Player);
        Draw(input);
    }

    private void Follow(Vector player)
    {
        int p = (Phase < 4 ? 0xB989 : 0xB9B0) + index * 4;
        Origin = slot.ApplyFractions(player.RoundToFloor() + (Word(p), (Flip ? -1 : 1) * Word(p + 2)));
    }

    private void Draw(X3TriadNode.Input input)
    {
        int x = Origin.X.Floor() - input.CameraX, y = Origin.Y.Floor() - input.CameraY;
        Visible = x >= -32 && x < input.Width + 32 && y >= -32 && y < input.Height + 32;
    }

    private void UpdateContact()
    {
        int flags = animation.Flags & 127;
        int alternate = flags & 0x30;
        contact = index == 0 ? 0xB968 + flags * 4 :
            (animation.Remaining & 1) == 0 && alternate != 0 ? 0xB95C + (alternate - 16) / 4 :
            0xB948 + flags * 4;
    }

    // $01:9ED1 indexes the current image before retiring the arc. Each
    // run in $01:9FA0 consists of direction, signed X, signed Y triples.
    internal static int ScatterStart(int image) => image is >= 10 and < 40 ? Scatter[image - 10] : 30;

    internal static (Vector Offset, Vector Velocity) Fragment(int cursor, bool mirror, bool flip)
    {
        int i = Scatter[cursor] * 2;
        int sx = mirror ? -1 : 1;
        int sy = flip ? -1 : 1;
        return (new(sx * (sbyte)Scatter[cursor + 1], sy * (sbyte)Scatter[cursor + 2]),
            new(FixedSingle.FromSubpixels(sx * 4 * Speeds[i]), FixedSingle.FromSubpixels(-sy * 4 * Speeds[i + 1])));
    }

    private void End()
    {
        CanDamage = false;
        Routine = 10;
    }

    public void Step(X3TriadNode.Input input, bool interrupted = false)
    {
        Sound = null;
        ScatterRequested = false;
        if (Routine == 0) return;
        if (Routine == 10) { Routine = 0; Visible = false; return; }
        if (interrupted || Phase != 6 && !input.Linked)
        {
            ScatterRequested = true;
            End();
            return;
        }

        if (Phase == 0)
        {
            if (animation.Flags != 0) CanDamage = true;
            if (--Timer == 0) { Phase = 2; Select(0xB986); }
            else animation.Advance();
        }
        else if (Phase == 2)
        {
            if (animation.Flags != 0) CanDamage = false;
            animation.Advance();
            if (animation.Marker && animation.Remaining == 1) { End(); return; }
        }
        else
        {
            animation.Advance();
            UpdateContact();
            if (Phase == 6)
            {
                if (!Visible) { End(); return; }
                Origin += Velocity;
                Draw(input);
                return;
            }
            if (animation.Marker && animation.Remaining == 1) Phase = 6;
        }
        Follow(input.Player);
        Draw(input);
    }
}

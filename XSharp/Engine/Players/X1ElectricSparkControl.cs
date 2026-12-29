using System;
using System.IO;
using XSharp.Engine.Content;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

internal sealed class X1ElectricSparkProgram
{
    public NativeSpecialWeaponArt Art { get; }
    private readonly Vector[] directions = new Vector[256];

    public X1ElectricSparkProgram(Stream stream)
    {
        Art = new(stream, OriginalGame.X1, 12);
        using var reader = new BinaryReader(new MemoryStream(Art.Parameters, writable: false));
        for (int i = 0; i < directions.Length; i++)
            directions[i] = new(FixedSingle.FromSubpixels(reader.ReadInt16()), FixedSingle.FromSubpixels(reader.ReadInt16()));
    }

    // $83:97A8. The first allocated fragment moves in the opposite
    // direction to the table vector. The table is stored in world axes.
    public Vector FirstFragment(byte material, Vector origin, Func<Vector, byte> sample) => material switch
    {
        0x39 or 0x3A => directions[sample(origin + (0, -16))],
        >= 0x34 => new(0, 6),
        _ => directions[material]
    };
}

/// <summary>X1 $83:965B and $83:A0DA. The original outer selector handles
/// enemy contact separately from the delayed split on a map cell.</summary>
[Serializable]
internal struct X1ElectricSparkControl
{
    private NativeWeaponAnimation animation;
    private byte material;
    private bool right;
    private bool secondary;
    private bool charged;
    private bool entered;
    public byte Routine { get; private set; }
    public byte Phase { get; private set; }
    public Vector Origin { get; private set; }
    public Vector Velocity { get; private set; }
    public bool Visible { get; private set; }
    // $83:96A4 resumes routine 2 without reopening +$30. In contrast,
    // a terrain trigger enters the same split delay with +$30 clear.
    [XSharp.Serialization.NamedSnapshotOnly] private bool inhibited;
    public bool CanDamage => Visible && !inhibited && Routine is 2 or 6;
    public byte Image => animation.Image;
    internal NativeWeaponAnimation Animation => animation;
    public int Children { get; private set; }
    public Vector FragmentVelocity { get; private set; }

    public Box Hitbox
    {
        get
        {
            // $86:BF34 and $86:C000 + 4 * (animation flags & 15).
            (int w, int h) = !charged ? (10, 10) : (animation.Flags & 15) switch
            {
                1 => (16, 16), 2 => (20, 20), 3 => (12, 23), 4 => (12, 31),
                5 => (12, 41), 6 => (12, 53), _ => (12, 12)
            };
            return new(Vector.NULL_VECTOR, (-w, -h), (w, h));
        }
    }

    public void Begin(Vector origin, bool facingRight, bool isCharged, bool child = false, Vector speed = default)
    {
        this = new()
        {
            Routine = 2, Origin = origin, Velocity = speed, right = facingRight,
            charged = isCharged, secondary = child, Phase = child ? (byte)(isCharged ? 2 : 4) : (byte)0
        };
    }

    public void Contact(bool reflect) => Contact(reflect, lethal: false);

    public void Contact(bool reflect, bool lethal)
    {
        if (!CanDamage) return;
        Routine = reflect ? (byte)4 : lethal ? (byte)6 : (byte)8;
    }

    private void Transition(byte phase)
    {
        Phase = phase;
        entered = false;
    }

    public void Step(X1ElectricSparkProgram program, X1ShotgunIceControl.View view, Func<Vector, byte> sample)
    {
        Children = 0;
        if (Routine is 0 or 10)
        {
            Visible = false;
            Routine = 0;
            return;
        }
        var art = program.Art;
        if (charged)
        {
            // Hit and reflect both restore the saved phase, including the
            // growth animation. The opposite shot uses its own slot.
            Routine = 2;
            if (Phase == 0)
            {
                if (!entered)
                {
                    entered = true;
                    animation.Set(art, 0x47, 2);
                }
                if ((animation.Flags & 0x80) != 0)
                {
                    Transition(2);
                    Children = 1;
                }
                else animation.Advance(art);
            }
            else Travel(art, 3, new(right ? 8 : -8, 0));
        }
        else if (Routine is 6 or 8)
        {
            // $83:9748 closes the gate even after a lethal response.
            inhibited = true;
            animation.Set(art, 0x47, 1);
            if ((animation.Flags & 0x80) != 0) Routine = 10;
            animation.Advance(art);
        }
        else
        {
            if (Routine == 4)
            {
                inhibited = true;
                Routine = 2;
                if (!secondary)
                {
                    material = 0;
                    Transition(2);
                }
            }
            if (Phase == 0)
            {
                if (entered)
                {
                    byte current = sample(Origin);
                    if (current is >= 1 and <= 12 or >= 0x34)
                    {
                        material = current;
                        Transition(2);
                    }
                    Origin += Velocity;
                    animation.Advance(art);
                }
                else Travel(art, 0, new(right ? 3 : -3, 0));
            }
            else if (Phase == 2)
            {
                if (!entered)
                {
                    entered = true;
                    animation.Set(art, 0x47, 1, restart: true);
                }
                else if ((animation.Flags & 0x80) != 0)
                {
                    Routine = 10;
                    FragmentVelocity = program.FirstFragment(material, Origin, sample);
                    Children = 2;
                }
                else animation.Advance(art);
            }
            else Travel(art, 0, Velocity);
        }
        Visible = view.Contains(Origin);
        if (!Visible && Routine == 2) Routine = 10;
    }

    private void Travel(NativeSpecialWeaponArt art, byte selector, Vector speed)
    {
        if (!entered)
        {
            entered = true;
            Velocity = speed;
            animation.Set(art, 0x47, selector);
            return;
        }
        Origin += Velocity;
        animation.Advance(art);
    }
}

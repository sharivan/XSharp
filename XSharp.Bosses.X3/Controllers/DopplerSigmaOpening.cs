using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

/// <summary>Action zero of the two forms at $05:93D1 and $05:9937.
/// The window flag, transfer worker and palette completion belong to
/// separate passes. None of them can be replaced by a dialogue timer.</summary>
[XSharp.Serialization.Serializable]
public sealed class DopplerSigmaOpening
{
    public enum Request
    {
        None, Prepare, Approach, Publish, Shield, Message, Award, Release,
        LoadKaiser, LoadParts, RestoreBackground, Parts, TurnRight, Reveal, Darken, Fade
    }

    public const int CapScripts = 0x3FC88D;
    public const int KaiserScripts = 0x3FC9EE;
    public const int Destination = 0x0740;
    private NativeSpriteAnimation pose = new();
    private int rest;
    public bool Kaiser { get; private set; }
    public byte Action { get; private set; }
    public byte Step { get; private set; }
    public int Timer { get; private set; }
    public int Palette { get; private set; }
    public int Health { get; private set; }
    public int Amplitude { get; private set; }
    public int Decay { get; private set; }
    public bool Combat { get; private set; }
    public bool Submitted { get; private set; }
    public Vector Origin { get; private set; }
    public int Image => pose.Frame;
    public int Remaining => pose.Remaining;
    public int Flags => pose.Flags;
    public byte DamageRow => (byte)(Kaiser ? 32 : 31);
    public byte Message => (byte)(Kaiser ? 0x33 : 0x32);

    public DopplerSigmaOpening() { }
    public DopplerSigmaOpening(bool kaiser) => Kaiser = kaiser;

    public Request Advance(Vector camera, int playerX, bool grounded, bool transferring, bool window,
        Func<int, bool, int> read)
    {
        if (Combat) return Request.None;
        Submitted = false;
        if (!Kaiser)
        {
            switch (Action)
            {
                case 0:
                    Action = 2;
                    Palette = 31;
                    Health = 32;
                    return Request.Prepare;
                case 2:
                    if (transferring) return Request.None;
                    Action = 4;
                    Health = 0;
                    Origin = (camera.X.Floor() + 208, 0);
                    rest = camera.Y.Floor() + 160;
                    Amplitude = 240;
                    Decay = 32;
                    Timer = 30;
                    pose.Set(CapScripts, 0, read);
                    return Request.None;
            }
        }
        else
        {
            switch (Action)
            {
                case 0:
                    if (Step == 0)
                    {
                        Step = 1;
                        Timer = 16;
                        return Request.LoadKaiser;
                    }
                    if (Timer > 0) { Timer--; return Request.None; }
                    Step = 0;
                    Action = 2;
                    return Request.LoadParts;
                case 2:
                    if (transferring) return Request.None;
                    Action = 4;
                    return Request.RestoreBackground;
                case 4:
                    Action = 6;
                    Palette = 32;
                    Origin = camera.RoundToFloor() + (180, 128);
                    return Request.Parts;
                case 6:
                    if (playerX >= Destination + 2) return Request.None;
                    Action = 8;
                    Timer = 60;
                    return Request.TurnRight;
                case 8:
                    if (--Timer != 0) return Request.None;
                    Action = 10;
                    pose.Set(KaiserScripts, 0x10, read);
                    return Request.Reveal;
            }
        }
        var request = Kaiser ? AdvanceKaiser(window, read) : AdvanceCap(playerX, grounded, window, read);
        // Both actions submit before advancing the same three-byte program.
        Submitted = true;
        pose.Advance(0x3F0000, read);
        return request;
    }

    private Request AdvanceCap(int playerX, bool grounded, bool window, Func<int, bool, int> read)
    {
        switch (Step)
        {
            case 0:
                if (!grounded) return Request.None;
                Step = 2;
                return Request.Approach;
            case 2:
                if (playerX >= Destination + 2) return Request.None;
                Step = 4;
                return Request.Publish;
            case 4:
                Step = 6;
                Timer = 0;
                pose.Set(CapScripts, 0, read);
                return Request.Shield;
            case 6:
                // $05:98CA halves before the even displacement. The
                // first even displacement below four snaps to rest.
                if ((++Timer & 7) == 0) Decay >>= 1;
                if ((Timer & 1) != 0)
                {
                    Amplitude -= Decay;
                    Origin = (Origin.X, rest + Amplitude);
                }
                else
                {
                    Origin = (Origin.X, rest - Amplitude);
                    if (Amplitude < 4)
                    {
                        Origin = (Origin.X, rest);
                        Step = 8;
                        return Request.Message;
                    }
                }
                return Request.None;
            case 8:
                if (window) return Request.None;
                Step = 10;
                Timer = 2;
                return Request.None;
            default:
                return Fill();
        }
    }

    private Request AdvanceKaiser(bool window, Func<int, bool, int> read)
    {
        switch (Step)
        {
            case 0:
                if ((pose.Flags & 128) == 0) return Request.None;
                Step = 2;
                return Request.Message;
            case 2:
                if (window) return Request.None;
                Step = 4;
                Timer = 60;
                return Request.None;
            case 4:
                Timer = (Timer - 1) & 255;
                if (Timer < 128) return Request.None;
                Step = 6;
                Palette = 0;
                pose.Set(KaiserScripts, 0x17, read);
                return Request.Darken;
            case 6:
                if (Palette != 3) return Request.Fade;
                Step = 8;
                Timer = 2;
                return Request.None;
            default:
                return Fill();
        }
    }

    /// <summary>$02:E1FD runs each unfinished palette range on one
    /// out of eight visits. A successful comparison is sticky.</summary>
    public void AdvancePalette(int clock, Func<int, int, bool> advance)
    {
        if (!Kaiser || Action != 10 || Step != 6 || (clock & 7) != 0) return;
        if ((Palette & 1) == 0 && advance(0x20, 0x70)) Palette |= 1;
        if ((Palette & 2) == 0 && advance(0x180, 0x20)) Palette |= 2;
    }

    private Request Fill()
    {
        if (--Timer != 0) return Request.None;
        Timer = 2;
        if (Health < 32)
        {
            Health++;
            return Request.Award;
        }
        Palette = DamageRow;
        Action = Step = 0;
        Combat = true;
        return Request.Release;
    }
}

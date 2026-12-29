using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

public enum DopplerScene
{
    WaitForRoom, FadeIn, Pause, Speech, RemoveLens, Fill, Combat,
    Fall, Smoke, Replace, FadeBack, BeforeReply, Reply, AfterReply, Complete
}

public enum DopplerSceneRequest
{
    None, StartFade, Speak, Lens, StartCombat, BeginDefeat, LoadEscape, ChangeSheet, Answer, Finish
}

public readonly record struct DopplerSpeech(bool Printing, bool Running, bool Speaker, byte Mouth);

/// <summary>
/// $13:D607 opens the encounter. $13:DA22 owns the local defeat instead
/// of dispatching the shared Maverick explosion. Palette jobs, terrain,
/// graphics transfers and dialogue completion are independent inputs.
/// </summary>
[XSharp.Serialization.Serializable]
public sealed class DoctorDopplerSceneControl
{
    public const int EscapeScripts = 0x3FE17A;
    private NativeSpriteAnimation animation = new();
    private bool launched, falling;
    private int fallSpeed, smokePhase;
    private byte previousMouth;

    public DopplerScene Phase { get; private set; }
    public int Timer { get; private set; }
    public bool Submitted { get; private set; }
    public bool Smoke { get; private set; }
    public int Health { get; private set; }
    public int Pose => animation.Frame;
    public int Remaining => animation.Remaining;
    public int Flags => animation.Flags;
    public Vector Origin { get; private set; }

    public void Defeat(Vector origin, bool airborne, int timer, Func<int, bool, int> read)
    {
        Phase = DopplerScene.Fall;
        Origin = origin;
        falling = airborne;
        smokePhase = timer & 3;
        fallSpeed = Timer = 0;
        animation.Set(DoctorDopplerControl.Scripts, 27, read);
        animation.Advance(0x3F0000, read);
    }

    public DopplerSceneRequest Advance(DopplerSpeech speech, bool colorsComplete, bool loading,
        Func<Vector, Vector, DopplerContact> resolve, Func<int, bool, int> read)
    {
        Smoke = false;
        Submitted = true;
        var request = DopplerSceneRequest.None;
        switch (Phase)
        {
            case DopplerScene.WaitForRoom:
                Submitted = false;
                if (loading) return request;
                Phase = DopplerScene.FadeIn;
                Select(0);
                return DopplerSceneRequest.StartFade;
            case DopplerScene.FadeIn:
                if (!colorsComplete) break;
                Phase = DopplerScene.Pause;
                Timer = 30;
                break;
            case DopplerScene.Pause:
                if (Timer != 0) { Timer--; break; }
                Phase = DopplerScene.Speech;
                previousMouth = 0x1D;
                request = DopplerSceneRequest.Speak;
                break;
            case DopplerScene.Speech:
                if (speech.Printing) { Talk(0, 1); break; }
                Phase = DopplerScene.RemoveLens;
                Select(2);
                break;
            case DopplerScene.RemoveLens:
                if (!launched && (Flags & 64) != 0)
                {
                    launched = true;
                    request = DopplerSceneRequest.Lens;
                }
                if ((Flags & 128) == 0) break;
                Phase = DopplerScene.Fill;
                Timer = 2;
                Select(4);
                break;
            case DopplerScene.Fill:
                if (--Timer != 0) break;
                Timer = 2;
                if (Health < 32) Health++;
                else
                {
                    Phase = DopplerScene.Combat;
                    request = DopplerSceneRequest.StartCombat;
                }
                break;
            case DopplerScene.Fall:
                if (falling)
                {
                    fallSpeed += 64;
                    var delta = new Vector(0, FixedSingle.FromSubpixels(fallSpeed));
                    var contact = resolve(Origin + delta, delta);
                    Origin = contact.Origin;
                    if ((contact.Flags & 4) == 0) return request;
                    falling = false;
                }
                Phase = DopplerScene.Smoke;
                Timer = 60;
                request = DopplerSceneRequest.BeginDefeat;
                break;
            case DopplerScene.Smoke:
                // $08:972E advances the retained action timer even on
                // the last pass before the new graphics are requested.
                smokePhase = (smokePhase + 1) & 3;
                Smoke = smokePhase == 0;
                if (Timer > 0) Timer--;
                else if (colorsComplete)
                {
                    Phase = DopplerScene.Replace;
                    Submitted = false;
                    return DopplerSceneRequest.LoadEscape;
                }
                break;
            case DopplerScene.Replace:
                Submitted = false;
                if (loading) return request;
                Phase = DopplerScene.FadeBack;
                Select(2);
                return DopplerSceneRequest.ChangeSheet;
            case DopplerScene.FadeBack:
                if (colorsComplete)
                {
                    Timer = 30;
                    Phase = DopplerScene.BeforeReply;
                }
                return request;
            case DopplerScene.BeforeReply:
                if (--Timer != 0) return request;
                Phase = DopplerScene.Reply;
                previousMouth = 0x1E;
                return DopplerSceneRequest.Answer;
            case DopplerScene.Reply:
                if (speech.Printing)
                {
                    Talk(2, 2);
                    if (!speech.Speaker || previousMouth != 0) return request;
                    break;
                }
                Phase = DopplerScene.AfterReply;
                Timer = 30;
                goto case DopplerScene.AfterReply;
            case DopplerScene.AfterReply:
                if (--Timer != 0) return request;
                Phase = DopplerScene.Complete;
                return DopplerSceneRequest.Finish;
            default:
                throw new InvalidOperationException("The body has no active scene.");
        }
        animation.Advance(0x3F0000, read);
        return request;

        void Select(int selector) => animation.Set(
            Phase >= DopplerScene.FadeBack ? EscapeScripts : DoctorDopplerControl.Scripts, selector, read);

        void Talk(int whenZero, int otherwise)
        {
            if (!speech.Running || !speech.Speaker || previousMouth == speech.Mouth) return;
            Select(previousMouth == 0 ? whenZero : otherwise);
            previousMouth = speech.Mouth;
        }
    }
}

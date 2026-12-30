namespace XSharp.Bosses.X2;

public sealed partial class X2SigmaVirusControl
{
    private int bounce, speed, jawIndex, pulse;

    // $2A:D674 keeps the body's submission alive independently of
    // the shots. Only after the wireframe has disappeared do the two
    // particle emitters and the dialogue own the remainder of the scene.
    private void Defeat(Input input, ref Output result)
    {
        switch (Action)
        {
            case 0:
                result.Hold = true;
                sway = false;
                Array.Clear(ticks);
                Timer = 120;
                Action = 2;
                break;
            case 2 when --Timer == 0:
                result.Resume = true;
                sway = true;
                Action = 4;
                break;
            case 4 when input.Grounded:
                result.Face = result.EndBeam = true;
                Center();
                Jaw = Bias = 0;
                sway = false;
                Action = 6;
                break;
            case 6 when !Rotating:
                speed = bounce = 0;
                Timer = 255;
                pulse = 1;
                Action = 8;
                break;
            case 8:
                rotation[0] = (Pitch + 1) & 255;
                rotation[1] = (Yaw + 2) & 255;
                rotation[2] = (Roll + 1) & 255;
                speed = System.Math.Min(1536, speed + 8);
                Move(64 + bounce * 128, speed);
                bounce ^= KeepInRoom() switch { 1 => 1, 2 => 3, _ => 0 };
                if (Timer > 0)
                {
                    Timer--;
                    break;
                }
                Segments -= 2;
                if (Segments > 0) break;
                Visible = false;
                Segments = 1;
                Timer = 60;
                Action = 10;
                break;
            case 10 when --Timer == 0:
                MoveTo(3712, 3456);
                Array.Clear(rotation);
                Visible = sway = true;
                Action = 12;
                break;
            case 12 when ++Segments >= 114:
                pulse = 0;
                result.Sound = 0x7B;
                Timer = 8;
                jawIndex = 0;
                Action = 14;
                break;
            case 14:
                ReadOnlySpan<int> stops = [-12, -8, -8, -4];
                if (--Jaw >= stops[jawIndex]) break;
                jawIndex = (jawIndex + 1) & 3;
                Action = 16;
                break;
            case 16 when ++Jaw == 0:
                wait = 8;
                Action = 18;
                break;
            case 18 when --wait == 0:
                Action = --Timer == 0 ? 20 : 14;
                break;
            case 20 when --Jaw < -12:
                Timer = 31;
                Action = 22;
                break;
            case 22 when --Timer == 0:
                Action = 24;
                break;
            case 24 when --Scale == 0:
                Visible = false;
                MoveTo(3712, 3456);
                result.Sound = 0x7C;
                Timer = 240;
                Action = 26;
                break;
            case 26 when --Timer == 0:
                Action = 28;
                break;
            case 28:
                result.Message = true;
                Action = 30;
                break;
            case 30 when !input.MessageOpen:
                PaletteTick = 0;
                Action = 32;
                break;
            case 32:
                if (input.PaletteDone)
                {
                    Timer = 63;
                    Action = 34;
                }
                else PaletteTick++;
                break;
            case 34 when --Timer == 0:
                result.Clear = true;
                Action = 36;
                State = Phase.Done;
                break;
        }
        if (pulse > 0 && --pulse == 0)
        {
            pulse = 189;
            result.Sound = 0x7B;
        }
        result.Particles = Action >= 26;
    }
}

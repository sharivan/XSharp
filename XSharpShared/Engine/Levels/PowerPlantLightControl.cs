namespace XSharp.Engine.Levels;

/// <summary>X1 $87:F5FF. The internal ramp counter can differ from the last
/// fixed color written to the PPU, notably at the upper limit.</summary>
[XSharp.Serialization.Serializable]
public sealed class PowerPlantLightControl
{
    private enum Phase { Watch, Darken, Brighten, Hold, Death }
    private Phase phase;
    private int timer, counter, minimum;
    private bool dark, outside;
    public int Subtraction { get; private set; }

    public void Initialize(bool outage)
    {
        counter = Subtraction = 0;
        dark = false;
        outside = true;
        minimum = outage ? 15 : 0;
        phase = outage ? Phase.Hold : Phase.Watch;
        timer = 96;
    }

    public void Advance(bool inside, bool outage, bool dead)
    {
        switch (phase)
        {
            case Phase.Watch:
                if (inside != dark)
                    Ramp(inside);
                break;
            case Phase.Hold:
                if (!outside) timer--;
                if (!inside)
                {
                    outside = true;
                    minimum = 0;
                    Ramp(false);
                }
                else if (outside || timer == 0)
                {
                    outside = false;
                    Ramp(!dark);
                }
                break;
            case Phase.Darken:
                if (--timer != 0) break;
                timer = 2;
                if (++counter >= (outage ? 31 : 23))
                    EndRamp(true, outage);
                else
                    Subtraction = counter;
                break;
            case Phase.Brighten:
                if (--timer != 0) break;
                timer = 2;
                if (--counter < minimum)
                {
                    counter = minimum;
                    if (outage) minimum = 15;
                    EndRamp(false, outage);
                }
                else
                    Subtraction = counter;
                break;
            case Phase.Death:
                if (counter > 0) Subtraction = --counter;
                break;
        }
        if (dead) phase = Phase.Death;
    }

    private void Ramp(bool subtract)
    {
        phase = subtract ? Phase.Darken : Phase.Brighten;
        timer = 2;
    }

    private void EndRamp(bool subtract, bool outage)
    {
        dark = subtract;
        phase = outage ? Phase.Hold : Phase.Watch;
        timer = 96;
    }
}

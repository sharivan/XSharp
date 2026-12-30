using XSharp.Engine;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3TaskClockCaptureTests
{
    // The low-WRAM projections expose the new occupants of $1818 before
    // camera events. A draw belongs to an admitted fragment, not to each
    // frame in which that fragment stays alive.
    private sealed class EffectDraws
    {
        private int frost, shell, commander, destroyed, bursts;

        public ushort Advance(ushort seed, byte[] previous, byte[] current)
        {
            int launches = 0, pieces = 0;
            for (int page = 0x1818; page < 0x1D18; page += 32)
            {
                if (previous[page] != 0 || current[page] == 0) continue;
                byte type = current[page + 10];
                if (type == 0x37)
                    frost++;
                else if (type == 0x2B)
                {
                    int image = current[page + 23] & 127;
                    if (current[page + 22] == 0x20)
                    {
                        shell++;
                        if (image is >= 17 and <= 20)
                        {
                            int bit = 1 << (image - 17);
                            Assert.Equal(0, pieces & bit);
                            pieces |= bit;
                        }
                    }
                    else
                    {
                        Assert.Equal(9, current[page + 22]);
                        Assert.InRange(image, 25, 26);
                        commander++;
                    }
                }
                else continue;
                launches++;
            }

            if (launches == 0) return seed;
            bursts++;
            // $02:D96D draws the four orientations before checking
            // vacancies. Only complete destruction volleys occur here.
            if (pieces != 0)
            {
                Assert.Equal(15, pieces);
                destroyed++;
                for (int i = 0; i < 5; i++)
                    seed = SnesRandom.NextSeed(seed); // Four flips and the item roll.
            }

            for (int i = 0; i < launches; i++)
            {
                seed = SnesRandom.NextSeed(seed);
                seed = SnesRandom.NextSeed(seed);
            }
            return seed;
        }

        public void CheckCoverage() =>
            Assert.Equal((72, 56, 20, 13, 29), (frost, shell, commander, destroyed, bursts));
    }
}

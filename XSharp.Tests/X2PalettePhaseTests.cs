using System.Text.Json;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void X2PalettePhaseDistinguishesAdmissionWaitingAndActiveRecords()
    {
        PrepareX2PaletteStage(true);
        var actor = X2TestPalette(0x20, 128, 896, 120, 12, 4, 6);

        void Check(int phase, int? ticks = null)
        {
            var state = X2MovieActor(actor);
            Assert.Equal(phase, state.GetProperty("phase").GetInt32());
            if (ticks is int remaining)
            {
                Assert.Equal(remaining, state.GetProperty("remaining").GetInt32());
                Assert.Equal(XSharp.Engine.BaseEngine.X2PaletteStarts[0x20],
                    state.GetProperty("instruction").GetInt32());
            }
            else
            {
                Assert.Equal(JsonValueKind.Null, state.GetProperty("remaining").ValueKind);
                Assert.Equal(JsonValueKind.Null, state.GetProperty("instruction").ValueKind);
            }
        }

        actor.Spawn();
        Check(0);
        actor.NotifySpawn();
        actor.PostSpawn();
        Check(0);
        TickPalette(actor);
        Check(2);
        TickPalette(actor);
        Check(4, 12);
        TickPalette(actor);
        Check(4, 11);
        actor.RestoreClock(0, 0, pending: true);
        Check(0);
        actor.RestoreClock(0, 0, pending: false);
        Check(2);
    }
}

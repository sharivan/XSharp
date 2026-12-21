using System.Linq;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using Xunit;

namespace XSharp.Tests;

public class RideArmorStationTests
{
    [Fact]
    public void NavigationSkipsMissingModulesAndStopsAtEdges()
    {
        for (int mask = 1; mask < 16; mask += 2)
        {
            var owned = (RideArmorModels)mask;
            var rows = new[] { RideArmorModels.Chimera, RideArmorModels.Kangaroo,
                RideArmorModels.Hawk, RideArmorModels.Frog }.Where(bit => (owned & bit) != 0).ToArray();
            for (int i = 0; i < rows.Length; i++)
            {
                Assert.Equal(rows[i == 0 ? i : i - 1], RideArmorStation.Navigate(rows[i], owned, false));
                Assert.Equal(rows[i + 1 == rows.Length ? i : i + 1], RideArmorStation.Navigate(rows[i], owned, true));
            }
        }
    }
}

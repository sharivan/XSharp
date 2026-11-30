using System.Globalization;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class SlidameFieldContactTests
{
    [Fact]
    public void SlidameMiddleFieldsMatchThirtyTwoNativeContactProbes()
    {
        string fixture = Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "slidame-field-contact.csv");
        var rows = File.ReadLines(fixture).Skip(1).ToArray();
        Assert.Equal(32, rows.Length);
        foreach (string row in rows)
        {
            int[] v = row.Split(',').Select(value => int.Parse(value, CultureInfo.InvariantCulture)).ToArray();
            bool right = v[1] == 0x15D8;
            Vector field = (v[2], v[3]);
            // Fractional coordinates are retained on the original write to the integer bytes.
            Vector player = (v[4] + 0.5, v[5] + 0.25);
            var contacts = SlidameFieldContact.Resolve(1, right, field, player, player + Consts.HITBOX, out var offset);
            Assert.True(player + offset == new Vector(v[6] + 0.5, v[7] + 0.25), $"Native displacement differs: {row}");
            var expectedContacts = (v[8] & 1) != 0 ? Direction.LEFT : Direction.NONE;
            if ((v[8] & 2) != 0)
                expectedContacts |= Direction.RIGHT;
            Assert.Equal(expectedContacts, contacts);
        }
    }

    [Theory]
    [InlineData(Direction.NONE, false, false, false, false)]
    [InlineData(Direction.RIGHT, false, false, false, false)]
    [InlineData(Direction.LEFT, true, false, false, true)]
    [InlineData(Direction.RIGHT, true, false, false, true)]
    [InlineData(Direction.BOTH_HORIZONTAL, false, false, false, true)]
    [InlineData(Direction.BOTH_HORIZONTAL, false, true, false, true)]
    [InlineData(Direction.BOTH_HORIZONTAL, false, true, true, false)]
    [InlineData(Direction.RIGHT, true, true, true, false)]
    public void SlidameCrushGateUsesLadderContactAndThePairedStopBits(Direction contacts,
        bool onLadder, bool leftStopped, bool rightStopped, bool expected)
    {
        Assert.Equal(expected, SlidameFieldContact.Crushes(contacts, onLadder, leftStopped, rightStopped));
    }
}

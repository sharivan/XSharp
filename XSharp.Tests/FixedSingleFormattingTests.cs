using System.Globalization;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed class FixedSingleFormattingTests
{
    [Theory]
    [InlineData(-81921, "G", "en-US")]
    [InlineData(81921, "F4", "pt-BR")]
    [InlineData(int.MinValue, "G", "en-US")]
    [InlineData(int.MaxValue, "G17", "pt-BR")]
    public void SpanFormattingMatchesTheExistingDecimalStringContract(int raw, string format, string culture)
    {
        var value = FixedSingle.FromRawValue(raw);
        var provider = CultureInfo.GetCultureInfo(culture);
        Span<char> destination = stackalloc char[64];
        Assert.True(value.TryFormat(destination, out int written, format, provider));
        Assert.Equal(value.ToString(format, provider), destination[..written].ToString());
        Assert.Equal(raw, value.RawValue);
    }

    [Fact]
    public void SmallBufferReturnsFalseWithoutThrowing()
    {
        var value = (FixedSingle) 123.5;
        Span<char> destination = stackalloc char[2];
        Assert.False(value.TryFormat(destination, out int written, "F2", CultureInfo.InvariantCulture));
        Assert.Equal(0, written);
    }

    [Fact]
    public void InterpolatedDiagnosticsUseTheSpanFormatter()
    {
        var value = (FixedSingle) 6.25;
        Assert.Equal("HP=6.25", string.Create(CultureInfo.InvariantCulture, $"HP={value:F2}"));
    }
}

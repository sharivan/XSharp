using Xunit;

namespace XSharp.Tests;

internal sealed class BizHawkCaptureTheoryAttribute : TheoryAttribute
{
    public BizHawkCaptureTheoryAttribute(string variable)
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(variable)))
            Skip = $"Set {variable} to the local BizHawk capture root.";
    }
}

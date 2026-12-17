using XSharp.Engine.Diagnostics;
using Xunit;

namespace XSharp.Tests;

public sealed class FatalErrorReportTests
{
    private sealed class TempDirectory : IDisposable
    {
        public DirectoryInfo Directory { get; } = System.IO.Directory.CreateTempSubdirectory();
        public void Dispose() => Directory.Delete(true);
    }

    [Fact]
    public void ReportPreservesInnerFailureAndStackWithoutEnablingDumps()
    {
        using var temp = new TempDirectory();
        var directory = temp.Directory;
        try { throw new ArgumentOutOfRangeException("index"); }
        catch (Exception inner)
        {
            var error = new InvalidOperationException("removing entity", inner);
            var path = FatalErrorReports.Write(error, directory.FullName, false);
            Assert.Equal(path, FatalErrorReports.Write(error, directory.FullName, false));
            Assert.Single(directory.GetFiles());
            var text = File.ReadAllText(path!);
            Assert.Contains("removing entity", text);
            Assert.Contains("ArgumentOutOfRangeException", text);
            Assert.Contains(nameof(ReportPreservesInnerFailureAndStackWithoutEnablingDumps), text);
            Assert.Contains("XSharp", text);
            Assert.Contains("UTC", text);
            Assert.NotEqual(path, FatalErrorReports.Write(new Exception("second"), directory.FullName, false));
        }
    }

    [Fact]
    public void UnwritablePathDoesNotReplaceTheOriginalFailure()
    {
        using var temp = new TempDirectory();
        var directory = temp.Directory;
        string file = Path.Combine(directory.FullName, "file");
        File.WriteAllText(file, "existing");
        Assert.Null(FatalErrorReports.Write(new Exception("original"), file, false));
        Assert.Equal("existing", File.ReadAllText(file));
    }
}

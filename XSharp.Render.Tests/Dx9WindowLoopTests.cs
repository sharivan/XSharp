using System.Reflection;
using System.Runtime.ExceptionServices;
using XSharp.Engine;
using Xunit;

namespace XSharp.Render.Tests;

public sealed class Dx9WindowLoopTests
{
    private sealed class HiddenHost : SharpDX.Windows.RenderForm
    {
        internal bool ShowRequested;
        protected override void SetVisibleCore(bool value)
        {
            ShowRequested |= value;
            base.SetVisibleCore(false); // Exercise Show without interrupting the user's desktop.
        }
    }
    [Fact]
    public void ANewOrRestartedDx9LoopExplicitlyShowsItsHostWindow()
    {
        Exception failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                using var form = new HiddenHost();
                var engine = new DX9Engine();
                typeof(DX9Engine).GetProperty("Control")!.SetValue(engine, form);
                var running = typeof(BaseEngine).GetProperty("Running")!;
                running.SetValue(engine, true);
                int calls = 0;
                Action frame = () => { calls++; running.SetValue(engine, false); };
                typeof(DX9Engine).GetMethod("DoRenderLoop", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(engine, [frame]);
                Assert.True(form.ShowRequested, "The DX9 loop must show a fresh/reused host like the SDL loop does.");
                Assert.Equal(1, calls);
            }
            catch (Exception error) { failure = error; }
        });
        thread.SetApartmentState(ApartmentState.STA); thread.Start();
        Assert.True(thread.Join(TimeSpan.FromSeconds(15)));
        if (failure != null) ExceptionDispatchInfo.Capture(failure).Throw();
    }
}

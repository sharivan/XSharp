using XSharp.Engine.Menus;
using Xunit;

namespace XSharp.Tests;

public sealed class NativePauseMenuVideoTests
{
    [Fact]
    public void CpuWritesWaitForTheFollowingNmiAndReserveReturnWaitsForItsWindowCommand()
    {
        var original=new X1PauseMenuView { Health=10,Cursor=10,TankEnergy=[0,0,0,0] };
        var video=new NativePauseMenuVideo(new(original,true,15),new(original,true,15));
        var next=original with { Health=11,TankEnergy=[14,0,0,0] };
        video.Queue(new(next,true,13));
        Assert.Equal(10,video.Front.View.Health); Assert.Equal(15,video.Front.Brightness);
        video.Advance(); Assert.Equal(11,video.Front.View.Health); Assert.Equal(13,video.Front.Brightness);
        video.Queue(new(next with { Cursor=0 },true,15),retainQueuedCursor:true);
        video.Advance(); Assert.Equal(10,video.Front.View.Cursor);
        video.Queue(new(next with { Cursor=0 },true,15)); video.Advance(); Assert.Equal(0,video.Front.View.Cursor);
        var restored=new NativePauseMenuVideo(video.Front,video.Queued); Assert.Equal(video.Front,restored.Front);
    }
    [Fact]
    public void VideoFramesRejectMixedFamiliesAndInvalidBrightness()
    {
        Assert.Throws<ArgumentException>(()=>new NativePauseMenuVideo(new(new X1PauseMenuView(),true,15),new(new X2PauseMenuView(),true,15)));
        Assert.Throws<ArgumentException>(()=>new NativePauseMenuVideo(new(new X1PauseMenuView(),true,16),new(new X1PauseMenuView(),true,15)));
    }
    [Fact]
    public void NativeX1NavigationTestsOwnershipAndSixLowBitsRatherThanOnlyMeterUnits()
    {
        var menu=new X1PauseMenuController(); menu.Open(0);
        var view=new X1PauseMenuView { NativeTankBytes=[128,128,240,0] };
        menu.Update(0x0800,view,false); Assert.Equal(12,menu.Cursor);
        Assert.Equal(2,X1PauseMenuController.ReserveHealthPerStep(view with { Health=10,NativeTankBytes=[127,128,128,128] }));
    }
}

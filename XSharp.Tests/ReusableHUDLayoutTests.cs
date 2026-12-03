using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.IO;
using Xunit;

namespace XSharp.Tests;

public partial class LadderGapPhysicsTests
{
    [Entity("hud_shared_probe")]
    public sealed class SharedHUDProbe : HUD
    {
        public int Thinks { get; private set; }
        public int AnimationSteps { get; private set; }
        public EntityOutputSystem LastOutputs { get; private set; } = null!;
        public Action<SharedHUDProbe>? Thinking { get; set; }
        protected override void OnThink()
        {
            base.OnThink(); Thinks++; LastOutputs = Engine.EntityOutputs; Thinking?.Invoke(this);
        }
        protected override void OnPostRender() { base.OnPostRender(); AnimationSteps++; }
    }
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ExistingHUDClassesUseMenuClocksAndAnimationsWithoutSubclassingMenuHUD(bool paused)
    {
        PrepareMenuHost();
        Set("paused", paused); OutputFrame(500);
        var menu = engine.Stage.GetMenuLayout("shared");
        var hud = menu.AddHUD<SharedHUDProbe>(new { Offset = new XSharp.Math.Fixed.Geometry.Vector(20, 30) });
        menu.Active = true;
        menu.Advance(Keys.NONE);
        engine.AdvanceEntityControllers(false);
        Assert.Single(menu.HUDs);
        Assert.Empty(menu.Elements);
        Assert.Same(menu.Outputs, hud.LastOutputs);
        Assert.Equal(1, hud.Thinks);
        Assert.Equal(1, hud.AnimationSteps);
        Assert.Equal(1, hud.FrameCounter);
        Assert.Equal(new XSharp.Math.Fixed.Geometry.Vector(20, 30), hud.Origin);
        Assert.Equal(500, engine.FrameCounter);
        menu.Advance(Keys.NONE);
        Assert.Equal(2, hud.Thinks);
        Assert.Equal(2, hud.AnimationSteps);
    }
    [Fact]
    public void MenuHUDsDoNotDependOnTheGameplayCameraOrRetireFromItsStreamingArea()
    {
        PrepareMenuHost();
        var menu = engine.Stage.GetMenuLayout("shared");
        var hud = menu.Add<SharedHUDProbe>(new { KillOnOffscreen = true });
        menu.Active = true;
        engine.Camera.SetOrigin((5000, 5000), false);
        for (int frame = 0; frame < 8; frame++) menu.Advance(Keys.NONE);
        Assert.True(hud.Alive);
        Assert.Equal(8, hud.Thinks);
        Set("camera", null!);
        menu.Advance(Keys.NONE);
        Assert.True(hud.Alive);
        Assert.Equal(9, hud.Thinks);
    }
    [Fact]
    public void DetachedHUDIsNotUpdatedAgainByGameplayDuringTheSameHostTick()
    {
        PrepareMenuHost(); OutputFrame(500);
        var menu = engine.Stage.GetMenuLayout("shared");
        var hud = menu.AddHUD<SharedHUDProbe>();
        menu.Active = true;
        hud.Thinking = current => menu.Detach(current);
        engine.Stage.AdvanceInterfaces(Keys.NONE);
        engine.AdvanceEntityControllers(false);
        Assert.Equal(1, hud.Thinks);
        Assert.Empty(menu.HUDs);
        hud.Thinking = null;
        engine.Stage.AdvanceInterfaces(Keys.NONE);
        engine.AdvanceEntityControllers(false);
        Assert.Equal(2, hud.Thinks);
    }
    [Fact]
    public void ReparentedHUDReceivesOnlyOneUpdateAcrossMenuLayouts()
    {
        PrepareMenuHost();
        var first = engine.Stage.GetMenuLayout("first");
        var second = engine.Stage.GetMenuLayout("second");
        first.Active = second.Active = true;
        var hud = first.AddHUD<SharedHUDProbe>();
        hud.Thinking = current => second.Attach(current);
        engine.Stage.AdvanceInterfaces(Keys.NONE);
        Assert.Equal(1, hud.Thinks);
        Assert.Empty(first.HUDs);
        Assert.Same(hud, Assert.Single(second.HUDs));
        engine.Stage.AdvanceInterfaces(Keys.NONE);
        Assert.Equal(2, hud.Thinks);
    }
    [Fact]
    public void ReparentingPreservesTheRemainingKillDelayAcrossDifferentClocks()
    {
        PrepareMenuHost(); OutputFrame(900);
        var first = engine.Stage.GetMenuLayout("first");
        var second = engine.Stage.GetMenuLayout("second");
        first.Active = second.Active = true;
        var hud = first.AddHUD<SharedHUDProbe>();
        first.Advance(Keys.NONE);
        first.Advance(Keys.NONE);
        hud.KillOnNextFrame();
        first.Detach(hud);
        second.Attach(hud);
        second.Advance(Keys.NONE);
        Assert.False(hud.Alive);
        Assert.Empty(second.HUDs);
        Assert.Equal(900, engine.FrameCounter);
    }
    [Fact]
    public void AttachingToTheSameClockDoesNotPostponeAnAlreadyDueKill()
    {
        PrepareMenuHost();
        var menu = engine.Stage.GetMenuLayout("shared");
        var button = menu.Add<MenuButtonHUD>();
        var hud = menu.AddHUD<SharedHUDProbe>();
        menu.Active = true;
        menu.Advance(Keys.NONE);
        hud.KillOnNextFrame();
        button.Pressed += _ => menu.Attach(hud);
        menu.Advance(Keys.SHOT);
        Assert.False(hud.Alive);
    }
    [Fact]
    public void SnapshotRestoresSharedHUDMembershipBeforeBindingLocalOutputs()
    {
        PrepareMenuHost();
        var menu = engine.Stage.GetMenuLayout("shared");
        var button = menu.Add<MenuButtonHUD>(new { TargetName = "button" });
        var hud = menu.AddHUD<SharedHUDProbe>(new { TargetName = "target" });
        menu.Outputs.Configure([new(Guid.NewGuid(), "button", "OnPressed", "target", "Kill")]);
        menu.Active = true;
        menu.Advance(Keys.NONE);
        var snapshot = engine.Stage.Capture();
        menu.Detach(hud);
        engine.Stage.Restore(snapshot);
        Assert.Contains(hud, menu.HUDs);
        menu.Advance(Keys.SHOT);
        Assert.False(hud.Alive);
        Assert.Equal(0, menu.Outputs.IsolatedCount);
    }
    [Fact]
    public void JSONMenuCanDeclareExistingHUDClassesWithoutMenuHUDProperties()
    {
        PrepareMenuHost();
        using var definition = new MemoryStream(System.Text.Encoding.UTF8.GetBytes("""
        {"name":"shared","entities":[{"classname":"hud_shared_probe","properties":{"TargetName":"shared","Offset":{"x":20,"y":30}}}]}
        """));
        var menu = engine.LoadMenuLayout(definition);
        menu.Advance(Keys.NONE);
        Assert.Equal(new XSharp.Math.Fixed.Geometry.Vector(20, 30), Assert.Single(menu.HUDs).Origin);
        Assert.Empty(menu.Elements);
    }
    [Fact]
    public void VersionOneStageSnapshotsRemainReadableAndInvalidBindingsAreRejected()
    {
        PrepareMenuHost();
        var menu = engine.Stage.GetMenuLayout("shared");
        var hud = menu.AddHUD<SharedHUDProbe>();
        var snapshot = engine.Stage.Capture();
        engine.Stage.Restore(snapshot with { Version = 1, HUDs = null, Entities = null });
        Assert.Empty(menu.HUDs);
        Assert.Throws<System.IO.InvalidDataException>(() => engine.Stage.Restore(snapshot with
        {
            Entities = [new(-1, "shared", "hud", 0)]
        }));
        Assert.Throws<System.IO.InvalidDataException>(() => engine.Stage.Restore(snapshot with
        {
            Entities = [new(hud.Index, "missing", "hud", 0)]
        }));
    }
    [Fact]
    public void NativeEquipmentAllowsCustomEntitiesAlongsideNativeParts()
    {
        PrepareMenuHost();
        int count = engine.Entities.Count;
        var hud = engine.Stage.GetMenuLayout("pause.native").AddHUD<SharedHUDProbe>();
        Assert.Same(hud, Assert.Single(engine.Stage.GetMenuLayout("pause.native").Entities));
        Assert.Equal(count + 1, engine.Entities.Count);
    }

    [Fact]
    public void MenuSpritesUseTheLayoutScaleWhileGameplayKeepsItsOwnScale()
    {
        engine.DrawScale = 4;
        typeof(BaseEngine).GetProperty("DrawBox")!.SetValue(engine, new XSharp.Math.Fixed.Geometry.Box(0, 0, 768, 672));
        var menu = engine.Stage.GetMenuLayout("shared");
        Assert.Equal(4, engine.AnimationDrawScale);
        engine.RenderMenuLayout(menu, () => Assert.Equal(3, engine.AnimationDrawScale));
        Assert.Equal(4, engine.AnimationDrawScale);
    }

}

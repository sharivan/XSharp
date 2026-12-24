using System.Reflection;
using System.Text;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.Stages;
using XSharp.Math.Fixed.Geometry;
using XSharp.Scripting;
using Xunit;

namespace XSharp.Tests;

public partial class LadderGapPhysicsTests
{
    [Entity("layout_actor_probe")]
    public sealed class LayoutActorProbe : Entity
    {
        public int Thinks { get; private set; }
        public Keys Pressed { get; private set; }
        public Action<LayoutActorProbe>? Thinking { get; set; }
        protected override Box GetHitbox() => new(0, 0, 16, 16);
        protected override void OnThink() { base.OnThink(); Thinks++; Thinking?.Invoke(this); }
        protected override void OnLayoutInput(Keys keys, Keys pressed) => Pressed = pressed;
    }
    public sealed class LayoutSpriteProbe : Sprite
    {
        public int AnimationTicks { get; private set; }
        public int PhysicsTicks { get; private set; }
        public int Draws { get; private set; }
        protected override void OnPostRender() { base.OnPostRender(); AnimationTicks++; }
        protected override void DoPhysics() { PhysicsTicks++; Origin += Velocity; }
        public override void Render(XSharp.Engine.Graphics.IRenderTarget target) => Draws++;
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ArbitraryLayoutActorsReceiveLocalInputAndOnlyOneUpdate(bool paused)
    {
        PrepareMenuHost(); Set("paused", paused); OutputFrame(900);
        var layout = engine.Stage.CreateLayout("demonstration");
        var actor = layout.Add<LayoutActorProbe>();
        layout.Active = true;
        layout.Advance(Keys.RIGHT);
        engine.AdvanceEntityControllers(false);
        Assert.Same(actor, Assert.Single(layout.Entities));
        Assert.Empty(layout.HUDs);
        Assert.Equal(Keys.RIGHT, actor.Pressed);
        Assert.Equal(1, actor.Thinks);
        Assert.Equal(900, engine.FrameCounter);
        layout.Advance(Keys.RIGHT);
        Assert.Equal(Keys.NONE, actor.Pressed);
        layout.ReceivesInput = false;
        layout.Advance(Keys.LEFT);
        Assert.Equal(Keys.NONE, actor.Pressed);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void OrdinarySpritesUseLayoutAnimationAndOptionalPhysicsDuringGameplayPause(bool physics)
    {
        PrepareMenuHost(); Set("paused", true);
        var layout = engine.Stage.CreateLayout("preview");
        var sprite = layout.Add<LayoutSpriteProbe>(new { Velocity = new Vector(2, 0) });
        layout.PhysicsEnabled = physics;
        layout.Active = true;
        for (int i = 0; i < 3; i++) layout.Advance(Keys.NONE);
        Assert.Equal(3, sprite.AnimationTicks);
        Assert.Equal(physics ? 3 : 0, sprite.PhysicsTicks);
        Assert.Equal(new Vector(physics ? 6 : 0, 0), sprite.Origin);
        layout.UpdatesEnabled = false;
        layout.Advance(Keys.NONE);
        Assert.Equal(3, sprite.AnimationTicks);
    }

    [Fact]
    public void TimersAndRelaysDriveMenuOutputsOnTheLocalClock()
    {
        PrepareMenuHost(); Set("paused", true); OutputFrame(900);
        var layout = engine.Stage.CreateLayout("logical");
        var timer = layout.Add<LogicalTimer>(new { TargetName = "timer", Interval = 1 });
        var relay = layout.Add<LogicalRelay>(new { TargetName = "relay", AllowFastRetrigger = true });
        var text = layout.Add<MenuTextHUD>(new { TargetName = "text", Text = "before" });
        layout.Outputs.Configure([
            new(Guid.NewGuid(), "timer", "OnTimer", "relay", "Trigger"),
            new(Guid.NewGuid(), "relay", "OnTrigger", "text", "SetText", "after", 2.0 / Consts.TICKRATE)
        ]);
        layout.Active = true;
        for (int i = 0; i < 3; i++) layout.Advance(Keys.NONE);
        Assert.Equal("before", text.Text);
        layout.Advance(Keys.NONE);
        Assert.Equal("after", text.Text);
        Assert.Equal(900, engine.FrameCounter);
        Assert.Equal(4, relay.FrameCounter);
        Assert.Equal(0, layout.Outputs.IsolatedCount);
    }

    [Fact]
    public void GameplayOutputsIgnoreMenuTimersWithTheSameName()
    {
        PrepareMenuHost();
        OutputFrame(900);
        var clock = OutputEntity<LogicalTimer>("clock");
        var result = OutputEntity<MathCounter>("result");
        var menu = engine.Stage.CreateLayout("preview");
        menu.Add<LogicalTimer>(new { TargetName = "clock", Interval = 0 });
        var preview = menu.Add<MathCounter>(new { TargetName = "preview_result" });
        menu.Outputs.Configure([new(Guid.NewGuid(), "clock", "OnTimer", "preview_result", "Add", "1")]);
        menu.Active = true;
        menu.Advance(Keys.NONE);
        Assert.Equal(1f, preview.Value);

        var io = engine.LevelOutputs;
        io.Configure([new(Guid.NewGuid(), "clock", "OnTimer", "result", "Add", "1", 0.1)]);
        io.Bind();
        menu.Advance(Keys.NONE);
        Assert.Equal(2f, preview.Value);
        Assert.Equal(0, io.PendingCount);

        clock.FireTimer();
        Assert.Equal(1, io.PendingCount);
        OutputFrame(906);
        io.Drain();
        Assert.Equal(1f, result.Value);
    }

    [Fact]
    public void RestoredGameplayOutputsIgnoreMenuTargetsWithTheSameName()
    {
        PrepareMenuHost();
        OutputFrame(900);
        var clock = OutputEntity<LogicalTimer>("clock");
        var result = OutputEntity<MathCounter>("result");
        var io = engine.LevelOutputs;
        io.Configure([new(Guid.NewGuid(), "clock", "OnTimer", "result", "Add", "1", 0.1)]);
        io.Bind();
        clock.FireTimer();
        var snapshot = io.Capture();

        // The menu target appears after emission, before the restored queue resolves its recipients.
        var menu = engine.Stage.CreateLayout("preview");
        var preview = menu.Add<MathCounter>(new { TargetName = "result" });
        menu.Active = true;
        menu.Advance(Keys.NONE);
        io.Restore(snapshot);
        OutputFrame(905);
        io.Drain();
        Assert.Equal(1, io.PendingCount);
        Assert.Equal(0f, result.Value);
        OutputFrame(906);
        io.Drain();
        Assert.Equal(0, io.PendingCount);
        Assert.Equal(1f, result.Value);
        Assert.Equal(0f, preview.Value);
    }

    [Fact]
    public void RelaySpawnOutputDefersOneLayoutTickInsteadOfWaitingForGameplay()
    {
        PrepareMenuHost(); OutputFrame(900);
        var layout = engine.Stage.CreateLayout("logical");
        layout.Add<LogicalRelay>(new { TargetName = "relay" });
        var text = layout.Add<MenuTextHUD>(new { TargetName = "text", Text = "before" });
        layout.Outputs.Configure([new(Guid.NewGuid(), "relay", "OnSpawn", "text", "SetText", "spawned")]);
        layout.Active = true;
        layout.Advance(Keys.NONE);
        Assert.Equal("before", text.Text);
        layout.Advance(Keys.NONE);
        Assert.Equal("spawned", text.Text);
    }

    [Fact]
    public void ScriptsUseLocalFrameSchedulingAndRandomWithoutAdvancingGameplayRng()
    {
        PrepareMenuHost(); Set("paused", true); OutputFrame(900);
        typeof(BaseEngine).GetProperty("RNG")!.SetValue(engine, new RNG());
        engine.PrecacheScript("menu-test", """
            local value = 0
            function Later() value = engine.frame(); engine.random_int(100) end
            function Value() return value end
            """);
        var layout = engine.Stage.CreateLayout("script");
        var script = layout.Add<LogicScript>(new { ScriptId = "menu-test" });
        layout.Active = true;
        layout.Advance(Keys.NONE);
        script.Schedule("Later", 2);
        ushort gameSeed = engine.RNG.Value;
        layout.Advance(Keys.NONE);
        Assert.Equal(0, script.CallFunction("Value").AsNumber());
        layout.Advance(Keys.NONE);
        Assert.Equal(3, script.CallFunction("Value").AsNumber());
        Assert.Equal(gameSeed, engine.RNG.Value);
        Assert.Equal(900, engine.FrameCounter);
        Assert.Null(script.LastError);
        var saved = engine.Stage.Capture();
        var seed = layout.Random.Value;
        layout.Advance(Keys.NONE);
        engine.Stage.Restore(saved);
        Assert.Equal(seed, layout.Random.Value);
    }

    [Fact]
    public void MovingAScheduledScriptBetweenLayoutsPreservesItsRemainingDelay()
    {
        PrepareMenuHost(); OutputFrame(900);
        engine.PrecacheScript("moving-script", "local n=0; function Later() n=n+1 end; function Value() return n end");
        var first = engine.Stage.CreateLayout("first");
        var second = engine.Stage.CreateLayout("second");
        var script = first.Add<LogicScript>(new { ScriptId = "moving-script" });
        first.Active = second.Active = true;
        first.Advance(Keys.NONE);
        script.Schedule("Later", 2);
        second.Attach(script);
        second.Advance(Keys.NONE);
        Assert.Equal(0, script.CallFunction("Value").AsNumber());
        second.Advance(Keys.NONE);
        Assert.Equal(1, script.CallFunction("Value").AsNumber());
        Assert.Empty(first.Entities);
    }

    [Theory]
    [InlineData(false, false, false)]
    [InlineData(true, true, false)]
    [InlineData(false, true, true)]
    [InlineData(true, false, true)]
    public void MovingAScheduledScriptPreservesOnlyLiveCallerAndActivatorIdentities(
        bool scriptFirst, bool equalClocks, bool replaceActivator)
    {
        PrepareMenuHost();
        OutputFrame(900);
        var observed = new List<EntityIOContext>();
        engine.Scripts.RegisterApi("observe_context", (_, _) =>
        {
            observed.Add(engine.EntityOutputs.CurrentContext);
            return ScriptValue.Nil;
        });
        engine.PrecacheScript("moving-context", """
            function Start() engine.schedule('Later', 2) end
            function Later() engine.call('observe_context') end
            """);
        var first = engine.Stage.CreateLayout("first");
        var second = engine.Stage.CreateLayout("second");
        var script = first.Add<LogicScript>(new { ScriptId = "moving-context" });
        var caller = first.Add<MathCounter>(new { TargetName = "caller" });
        var activator = first.Add<MathCounter>(new { TargetName = "activator" });
        first.Active = second.Active = true;
        first.Advance(Keys.NONE);
        if (equalClocks) second.Advance(Keys.NONE);

        var input = new EntityIOContext(script, activator, caller, Guid.NewGuid());
        var self = new EntityIOContext(script, script, script, Guid.NewGuid());
        first.Outputs.AcceptInput(script, "CallScriptFunction", EntityIOValue.FromText("Start"), input);
        first.Outputs.AcceptInput(script, "CallScriptFunction", EntityIOValue.FromText("Start"), self);
        Assert.Equal(2, script.PendingCallCount);

        if (scriptFirst) second.Attach(script);
        second.Attach(caller);
        if (replaceActivator)
        {
            int slot = activator.Index;
            engine.Entities.Remove(activator);
            var replacement = second.Add<MathCounter>(new { TargetName = "activator" });
            Assert.Equal(slot, replacement.Index);
        }
        else
            second.Attach(activator);
        if (!scriptFirst) second.Attach(script);

        second.Advance(Keys.NONE);
        Assert.Empty(observed);
        second.Advance(Keys.NONE);
        Assert.Null(script.LastError);
        Assert.Equal(0, script.PendingCallCount);
        Assert.Equal(2, observed.Count);
        Assert.Same(script, observed[0].Self);
        Assert.Same(caller, observed[0].Caller);
        if (replaceActivator)
            Assert.Null(observed[0].Activator);
        else
            Assert.Same(activator, observed[0].Activator);
        Assert.Equal(input.OutputId, observed[0].OutputId);
        Assert.Equal(self, observed[1]);
        Assert.Equal(default, second.Outputs.CurrentContext);
    }

    [Theory]
    [InlineData(true, true)]
    [InlineData(false, true)]
    [InlineData(false, false)]
    public void ControllerInputsResolveOnlyEntitiesPresentAtDelivery(bool controllerFirst, bool transferActivator)
    {
        PrepareMenuHost();
        var first = engine.Stage.CreateLayout("first");
        var second = engine.Stage.CreateLayout("second");
        var controller = first.Add<LogicalMultiCompare>();
        var caller = first.Add<MathCounter>();
        var activator = first.Add<MathCounter>();
        first.Active = second.Active = true;
        first.Advance(Keys.NONE);

        var observed = new List<EntityIOContext>();
        controller.OnEqual += _ => observed.Add(engine.EntityOutputs.CurrentContext);
        Assert.True(first.Outputs.EnqueueControllerInput(nameof(LogicalMultiCompare.CompareValues), 0,
            new(controller, activator, caller)));
        if (controllerFirst) second.Attach(controller);
        second.Attach(caller);
        if (transferActivator) second.Attach(activator);
        if (!controllerFirst) second.Attach(controller);

        first.Advance(Keys.NONE);
        Assert.Empty(observed);
        second.Advance(Keys.NONE);
        var delivered = Assert.Single(observed);
        Assert.Same(controller, delivered.Self);
        Assert.Same(caller, delivered.Caller);
        Assert.Same(transferActivator ? activator : null, delivered.Activator);
    }

    [Fact]
    public void MovingDoorRetainsTheActivatorOfItsPendingClose()
    {
        PrepareMenuHost();
        var first = engine.Stage.CreateLayout("first");
        var second = engine.Stage.CreateLayout("second");
        const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance;
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine)
            .GetField("precacheActions", flags)!.GetValue(engine)!;
        foreach (var type in new[] { typeof(BossDoor), typeof(BossDoorSprite) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var door = engine.Entities.Create<BossDoor>(new { AwaysVisible = false }).Target;
        first.Attach(door);
        var actor = first.Add<MathCounter>();
        // Start with a pending close to isolate the layout handoff from player physics.
        typeof(BossDoor).GetField("touchActivator", flags)!
            .SetValue(door, first.Outputs.CaptureEntityIdentity(actor));
        var closed = new List<Entity>();
        door.OnFullyClosed += (_, activator) => closed.Add(activator);

        second.Attach(actor);
        second.Attach(door);
        engine.WithEntityOutputs(second.Outputs, () => door.OnStartClosed(true));
        Assert.Same(actor, Assert.Single(closed));
    }

    [Fact]
    public void ChildEntitiesCreatedByLayoutCallbacksInheritTheirOwnership()
    {
        PrepareMenuHost(); Set("paused", true);
        var layout = engine.Stage.CreateLayout("demonstration");
        var actor = layout.Add<LayoutActorProbe>();
        LayoutActorProbe? child = null;
        actor.Thinking = _ =>
        {
            if (child != null) return;
            child = engine.Entities.Create<LayoutActorProbe>(null);
            child.Spawn();
        };
        layout.Active = true;
        layout.Advance(Keys.NONE);
        Assert.Equal(2, layout.Entities.Count);
        Assert.False(child!.Alive);
        layout.Advance(Keys.NONE);
        Assert.True(child.Alive);
        Assert.Equal(1, child.Thinks);
        Assert.Equal(2, actor.Thinks);
        Assert.Same(layout, engine.EntityLayout(child));
    }

    [Fact]
    public void LayoutContactsAreLocalEvenWithOverlappingGameplayEntities()
    {
        PrepareMenuHost();
        var first = engine.Stage.CreateLayout("first");
        var second = engine.Stage.CreateLayout("second");
        var actor = first.Add<LayoutActorProbe>();
        var neighbor = first.Add<LayoutActorProbe>();
        var other = second.Add<LayoutActorProbe>();
        var gameplay = (LayoutActorProbe)engine.Entities.Create<LayoutActorProbe>(null);
        gameplay.Spawn(); gameplay.NotifySpawn(); gameplay.PostSpawn();
        first.Active = second.Active = true;
        second.Advance(Keys.NONE);
        first.Advance(Keys.NONE);
        Assert.Contains(neighbor, actor.TouchingEntities);
        Assert.DoesNotContain(other, actor.TouchingEntities);
        Assert.DoesNotContain(gameplay, actor.TouchingEntities);
        gameplay.DoFrame();
        Assert.DoesNotContain(actor, gameplay.TouchingEntities);
    }

    [Fact]
    public void ArbitraryActorsStayAliveWithoutAGameplayCamera()
    {
        PrepareMenuHost(); Set("camera", null!);
        var layout = engine.Stage.CreateLayout("title");
        var actor = layout.Add<LayoutActorProbe>(new { KillOnOffscreen = true });
        layout.Active = true;
        for (int i = 0; i < 12; i++) layout.Advance(Keys.NONE);
        Assert.True(actor.Alive);
        Assert.Equal(12, actor.Thinks);
    }

    [Fact]
    public void LayoutDefinitionsAcceptMixedEntitiesAndArbitraryNamedLayersAndSceneExtents()
    {
        PrepareMenuHost();
        using var json = new MemoryStream(Encoding.UTF8.GetBytes("""
        {"name":"cutscene","sceneRows":1,"sceneColumns":300,
         "layers":[{"name":"actors","kind":"Actors"},{"name":"logic","kind":"HUD"}],
         "entities":[
          {"classname":"layout_actor_probe","layer":"actors","order":3,"properties":{"targetname":"actor"}},
          {"classname":"logic_timer","layer":"logic","properties":{"Interval":30}},
          {"classname":"hud_text","properties":{"Text":"Cutscene"}}]}
        """));
        var layout = engine.LoadMenuLayout(json);
        layout.Advance(Keys.NONE);
        Assert.Equal(3, layout.Entities.Count);
        Assert.Single(layout.HUDs);
        Assert.Equal(300, layout.Tiles.SceneColCount);
        Assert.Equal(300 * Consts.SCENE_SIZE, layout.Tiles.Width);
        Assert.Equal("actors", engine.Stage.EntityLayer(layout.Entities.OfType<LayoutActorProbe>().Single()));
        for (int i = 0; i < 20; i++) layout.AddLayer("extra" + i, LayoutLayerKind.Actors, new InterfaceTileLayout(1, 1));
        Assert.Equal(24, layout.Layers.Count);
    }

    [Fact]
    public void GenericSpritesRenderOnTheirNamedLayerAndLogicalActorsDoNotDraw()
    {
        PrepareMenuHost();
        var layout = engine.Stage.CreateLayout("preview");
        var sprite = layout.Add<LayoutSpriteProbe>();
        layout.Add<LogicalTimer>();
        layout.Active = true;
        layout.Advance(Keys.NONE);
        layout.Render(engine);
        Assert.Equal(1, sprite.Draws);
        layout.Layers.Single(layer => layer.Name == "hud").Visible = false;
        layout.Render(engine);
        Assert.Equal(1, sprite.Draws);
        Assert.Equal(2, layout.Entities.Count);
    }

    [Fact]
    public void NativeEquipmentCanContainLogicalEntitiesAndOrdinarySprites()
    {
        PrepareMenuHost();
        var layout = engine.Stage.GetMenuLayout("pause.native");
        var sprite = layout.Add<LayoutSpriteProbe>();
        var timer = layout.Add<LogicalTimer>();
        layout.Active = true;
        layout.Advance(Keys.NONE);
        layout.RenderNativeParts(engine);
        Assert.Equal(0, sprite.Draws);
        layout.RenderNativeOverlay(engine);
        Assert.Equal(1, sprite.Draws);
        Assert.Equal(1, timer.FrameCounter);
    }

    [Fact]
    public void LayoutSnapshotSupportsVersionTwoBindingsAndRestoresGenericEntityOwnership()
    {
        PrepareMenuHost();
        var layout = engine.Stage.CreateLayout("logical");
        var timer = layout.Add<LogicalTimer>();
        var snapshot = engine.Stage.Capture();
        Assert.Equal(3, snapshot.Version);
        layout.Detach(timer);
        engine.Stage.Restore(snapshot);
        Assert.Same(timer, Assert.Single(layout.Entities));
        engine.Stage.Restore(snapshot with { Version = 2, HUDs = snapshot.Entities, Entities = null });
        Assert.Same(timer, Assert.Single(layout.Entities));
    }

    [Fact]
    public void GameplayLayoutsExposeTheSameEntityApiAndRenderAdditionalNamedLayers()
    {
        PrepareMenuHost();
        StageLayout game = engine.Stage.Gameplay!;
        game.AddLayer("demonstration", LayoutLayerKind.Actors, new InterfaceTileLayout(1, 1));
        var sprite = game.Add<LayoutSpriteProbe>();
        var timer = game.Add<LogicalTimer>();
        sprite.NotifySpawn(); sprite.PostSpawn();
        timer.NotifySpawn(); timer.PostSpawn();
        game.Attach(sprite, "demonstration");
        Assert.Contains(sprite, game.Entities);
        Assert.Contains(timer, game.Entities);
        Assert.False(engine.IsInterfaceEntity(sprite));
        engine.Stage.RenderAdditionalGameplayLayers(engine);
        Assert.Equal(1, sprite.Draws);
        game.Layers.Single(layer => layer.Name == "demonstration").Visible = false;
        engine.Stage.RenderAdditionalGameplayLayers(engine);
        Assert.Equal(1, sprite.Draws);
    }

    [Fact]
    public void HUDSpecializationsCanMoveBetweenLayoutDomainsWithoutTypeRestrictions()
    {
        PrepareMenuHost(); OutputFrame(900);
        var menu = engine.Stage.CreateLayout("menu");
        var label = menu.Add<MenuTextHUD>();
        menu.Active = true;
        menu.Advance(Keys.NONE);
        menu.Detach(label);
        Assert.False(engine.IsInterfaceEntity(label));
        Assert.DoesNotContain(label, menu.Entities);
        Assert.Contains(label, engine.Stage.Gameplay!.Entities);
        Assert.Equal(900, label.LifecycleFrameNumber);
        menu.Attach(label);
        Assert.True(engine.IsInterfaceEntity(label));
        Assert.Equal(menu.Frame, label.LifecycleFrameNumber);
    }

    [Fact]
    public void LayoutJsonUsesTheSharedFactoryCapacityInsteadOfASeparateMenuQuota()
    {
        PrepareMenuHost();
        var entities = Enumerable.Range(0, 257).Select(_ => new { classname = "logic_timer", properties = new { Interval = 60 } });
        using var json = new MemoryStream(System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(new { name = "large", entities }));
        var layout = engine.LoadMenuLayout(json);
        Assert.Equal(257, layout.Entities.Count);
        Assert.True(engine.Entities.Count < Consts.MAX_ENTITIES);
    }
}

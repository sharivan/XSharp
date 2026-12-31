"""B353. Exercise the compiled Jedi defeat signal with direct, sandbox and campaign handlers."""
from pathlib import Path

from managed_clock_control import run_control
from managed_field_symbols import documents, source_bytes
import managed_x1_jedi_slash as slash


EXTRA = (
    "XSharp/Engine/Games/GameManager.cs",
    "XSharp/Engine/Levels/LevelDefinition.cs",
    "XSharp/Engine/FadingControl.cs",
    "XSharp/Engine/Graphics/Animation.cs",
    "XSharp/Engine/PlayerProfiles.cs",
    "XSharp/Engine/Entities/Effects/X1BossSmoke.cs",
    "XSharp/Engine/Entities/Camera.cs",
    "XSharp/Engine/Entities/PlayerX1ControllerDispatch.cs",
    "XSharp/Engine/Entities/PlayerX1Victory.cs",
    "XSharp/Engine/Entities/SnesObjectPoolController.cs",
    "XSharp/Engine/Entities/SnesObjectPoolController.X1.cs",
    "XSharpShared/Engine/StrictMegaManXPhysicsProfile.cs",
    "XSharp/Engine/Entities/Enemies/Bosses/Sigma/WolfSigma.cs",
)
SOURCES = (*slash.SOURCES, *EXTRA)


PROGRAM = r"""
using Moq;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Engine.Content;
using Moq.Protected;
using XSharp.Engine.Sound;
using XSharp.Engine.Entities.Effects;
using XSharp.Math.Fixed;
""" + slash.FIXTURE + r"""
typeof(BaseEngine).GetProperty("FadingControl", instance).SetValue(engine, new FadingControl());
typeof(BaseEngine).GetProperty("CurrentStage", instance).SetValue(engine, (ushort)12);
var channel = new Mock<SoundChannel>(1f);
channel.Protected().Setup<ISoundStream>("CreateSoundStream").Returns(new Mock<ISoundStream>().Object);
Assign("soundChannels", Enumerable.Repeat(channel.Object, 8).ToList());
Assign("precachedSoundsByName", new Dictionary<string, int> { ["Boss Explosion"] = 0, ["Boss Final Explode"] = 0 });
Assign("precachedSounds", new List<PrecachedSound> { new("Silence", "fixture") });
Assign("freezingSpriteExceptions", Activator.CreateInstance(Field("freezingSpriteExceptions").FieldType));
engine.UseOriginalObjectSlots = engine.UpdatePlayerPhysicsBeforeActors = true;
player.CapturePhysics(engine.PlayerProfile.Physics);
foreach (var t in new[] {typeof(X1BossSmoke),typeof(SnesObjectPoolController)})
    actions[t.AssemblyQualifiedName] = new PrecacheAction(t) { Called = true };
for (int i = 0; i < 31; i++)
{
    var smoke = engine.Entities.Create<X1BossSmoke>().Target;
    smoke.NativeSlot = i;
    smoke.Alive = true;
}
if (engine.FindFreeX1SmallEffectSlot(31) != null) throw new InvalidDataException("Occupied slots");
var effects = typeof(BaseEngine).GetMethod("HandleScreenEffects", instance);
var think = typeof(JediSigma).GetMethod("OnThink", instance);
var zero = typeof(Sprite).GetMethod("InitializeHealth", instance);
int trial = 0;
foreach (var mode in new[] {"direct", "sandbox", "campaign"})
foreach (int hp in new[] {16, 0})
{
    if (trial > 0)
    {
        player = engine.Entities.Create<Player>(new { Origin = new Vector(128, 176), CheckTouchingEntities = false });
        player.Alive = true;
        Assign("player", engine.Entities.GetReferenceTo(player));
        player.CapturePhysics(engine.PlayerProfile.Physics);
        sigma = engine.AddJediSigma(new Vector(168, 175)).Target;
        sigma.CreateResources();
        sigma.Alive = true;
        sigma.CheckTouchingEntities = false;
    }
    typeof(Sprite).GetMethod("PlaceWithoutCollision", instance).Invoke(sigma, [new Vector(168, 175)]);
    zero.Invoke(player, [(FixedSingle)hp]);
    var level = new LevelDefinition("stage-12", () => throw new InvalidOperationException("No level I/O expected"));
    GameManager manager = mode switch
    {
        "sandbox" => new LevelTestGameManager(level),
        "campaign" => new CampaignGameManager("probe", [level], level.Id) { SourceGame = OriginalGame.X1 },
        _ => null
    };
    typeof(BaseEngine).GetProperty("GameManager", instance).SetValue(engine, manager);
    typeof(BaseEngine).GetProperty("CurrentLevelDefinition", instance).SetValue(engine, level);
    manager?.OnLevelLoaded(engine, level);
    bool Completed() => manager switch
    {
        CampaignGameManager campaign => campaign.Context.CompletedStages.Contains(level.Id),
        LevelTestGameManager sandbox => (bool)sandbox.Context.GetType().GetProperty("RefillAfterVictory").GetValue(sandbox.Context),
        _ => false
    };
    if (engine.CurrentGame != OriginalGame.X1 || engine.CurrentStage != 12 || !engine.UseOriginalObjectSlots ||
        player.Health != hp || sigma.UseX1DefeatSequence || Completed() || player.X1VictoryActive)
        throw new InvalidDataException("Unexpected initial state");
    void Tick(int t) => typeof(BaseEngine).GetProperty("FrameCounter", instance)
                                            .SetValue(engine, (long)(1416 + 1000 * trial + t));
    Tick(0);
    sigma.State = JediSigmaState.SHOOTING;
    zero.Invoke(sigma, [(FixedSingle)0]);
    sigma.Visible = true;
    int events = 0;
    sigma.BossDefeatedEvent += (boss, killer) => {
        if (boss != sigma || killer != player) throw new InvalidDataException("Wrong pair");
        events++;
    };
    sigma.Die();
    for (int d = 0; d <= 604; d++)
    {
        Tick(d);
        if (d > 0) effects.Invoke(engine, null);
        if (d > 0 && !engine.FreezingSprites) think.Invoke(sigma, null);
        if (engine.FindFreeX1SmallEffectSlot(31) != null || engine.Boss != sigma)
            throw new InvalidDataException("Unexpected slot or owner change");
        Console.WriteLine($"{mode} {hp} {d} {sigma.State} {engine.FreezingSprites} {sigma.Exploding} " +
                          $"{sigma.ExplodingFrameCounter} {events} {player.VictoryPhase} {Completed()} {sigma.MarkedToRemove}");
    }
    trial++;
}
"""


def player_members(revision):
    """The only changed condition here concerns a door landing in X2/X3."""
    text = source_bytes("XSharp/Engine/Entities/Player.cs", revision=revision).decode("utf-8")
    methods = []
    for signature in ("internal void CapturePhysics(", "public void StopMoving(",
                      "internal void EndFiringPose(", "private void CancelBusterCharge("):
        start = text.index("    " + signature)
        body = text[start:text.index("\n    }", start)]
        if signature == "public void StopMoving(":
            old = "if (Physics is MegaManX2PhysicsProfile && resumeDoorIdle && HoldDoorLanding)"
            new = ("if (resumeDoorIdle && HoldDoorLanding &&\n"
                   "            (Physics is MegaManX2PhysicsProfile || Engine.CurrentGame == Content.OriginalGame.X3))")
            body = body.replace(new, old)
        methods.append([line for line in body.splitlines() if not line.strip().startswith("//")])
    return methods


def commands(build):
    slash.check_sources()
    if player_members(slash.BUILD) != player_members(slash.REVISION):
        raise ValueError("Review changed Player methods")
    for path in EXTRA:
        if source_bytes(path, revision=slash.BUILD) != source_bytes(path, revision=slash.REVISION):
            raise ValueError("Review changes in " + path)
    directory = Path(build).expanduser().resolve(strict=True)
    rows = list(documents(directory, SOURCES, revision=slash.BUILD))
    return run_control(directory, PROGRAM, rows, moq=True)

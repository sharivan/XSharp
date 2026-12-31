"""B353. Run the compiled first Jedi attack predicate against stationary player origins."""
from pathlib import Path

from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents, source_bytes
from managed_x1_armadillo_order import BUILD, REVISION


SOURCES = (
    "XSharp.Tests/LadderGapPhysicsTests.cs",
    "XSharp/Engine/BaseEngine.cs",
    "XSharp/Engine/RNG.cs",
    "XSharp/Engine/Entities/Entity.cs",
    "XSharp/Engine/Entities/Sprite.cs",
    "XSharp/Engine/Entities/EntityFactory.cs",
    "XSharp/Engine/Entities/EntityState.cs",
    "XSharp/Engine/Entities/Player.cs",
    "XSharp/Engine/Entities/Enemies/Enemy.cs",
    "XSharp/Engine/Entities/Enemies/Bosses/Boss.cs",
    "XSharp/Engine/Entities/Enemies/Bosses/Sigma/JediSigma.cs",
    "XSharp/Engine/Entities/Enemies/Bosses/Sigma/JediSigmaDoor.cs",
    "XSharp/Engine/Entities/Enemies/Bosses/Sigma/JediSigmaCape.cs",
    "XSharp/Engine/Entities/Triggers/Trigger.cs",
    "XSharp/Engine/Entities/Triggers/BaseTrigger.cs",
    "XSharpShared/Math/Fixed/Geometry/Box.cs",
    "XSharpShared/Math/Fixed/Geometry/Vector.cs",
    "XSharp/Engine/Players/PlayerProfile.cs",
)


def check_sources():
    # Player is only a position provider. Verify the compiled version against
    # its own PDB but make no parity claim about its changed input routines.
    for path in SOURCES:
        if path.endswith("/Player.cs"):
            continue
        old, new = (source_bytes(path, revision=r) for r in (BUILD, REVISION))
        if path.endswith("/Boss.cs"):
            new = new.replace(b"    public virtual bool PausesX3PaletteCycles => false;\n", b"")
        if old != new:
            raise ValueError("Review changes in " + path)


FIXTURE = r"""
#nullable disable
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Enemies.Bosses.Sigma;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
""" + SYMBOL_CHECK + r"""
_ = hidden;
var suite = tests.GetType("XSharp.Tests.LadderGapPhysicsTests", true);
using var fixture = (IDisposable)Activator.CreateInstance(suite);
var engine = (BaseEngine)suite.GetField("engine", instance).GetValue(fixture);
FieldInfo Field(string name) => typeof(BaseEngine).GetField(name, instance);
void Assign(string name, object value) => Field(name).SetValue(engine, value);
T Read<T>(string name) => (T)Field(name).GetValue(engine);
typeof(BaseEngine).GetProperty("RNG").SetValue(engine, new RNG(1));
var actions = Read<Dictionary<string, PrecacheAction>>("precacheActions");
foreach (var type in new[] { typeof(Boss), typeof(BossHealthHUD), typeof(Player), typeof(JediSigma),
                             typeof(JediSigmaDoor), typeof(JediSigmaCape), typeof(Trigger) })
    actions[type.AssemblyQualifiedName] = new PrecacheAction(type) { Called = true };
void EmptySheet(string name, params string[] poses)
{
    var sheets = Read<List<SpriteSheet>>("spriteSheets");
    var sheet = (SpriteSheet)Activator.CreateInstance(suite.GetNestedType("Sheet", BindingFlags.NonPublic));
    Read<Dictionary<string, int>>("spriteSheetsByName")[name] = sheets.Count;
    sheets.Add(sheet);
    foreach (string pose in poses)
        sheet.AddFrameSquence(pose).AddFrame(new Box(0, 0, 24, 24), Box.EMPTY_BOX, 1, true);
}
EmptySheet("JediSigma", "PreIntroducing", "Introducing", "Idle", "Defending", "PreAttack", "Attacking",
           "WallJumping", "Shooting", "PostShooting", "Slashing", "Dying", "Cape");
EmptySheet("JediSigmaDoor", "Open", "Closing", "Closed");
Assign("aliveEntities", Activator.CreateInstance(Field("aliveEntities").FieldType));
Assign("sprites", Enumerable.Range(0, Consts.NUM_SPRITE_LAYERS).Select(_ => new List<Sprite>()).ToArray());
engine.PlayerProfile = PlayerProfile.X1Strict;
Player player = engine.Entities.Create<Player>(new { Origin = new Vector(128, 176), CheckTouchingEntities = false });
player.Alive = true;
player.Health = 32;
Assign("player", engine.Entities.GetReferenceTo(player));
engine.Camera.NoConstraints = true;
engine.Camera.SetOrigin((128, 112), false);
var sigma = engine.AddJediSigma(new Vector(160, 160)).Target;
sigma.CreateResources();
sigma.Alive = true;
sigma.CheckTouchingEntities = false;
"""


PROGRAM = FIXTURE + r"""
var place = typeof(Sprite).GetMethod("PlaceWithoutCollision", instance);
var run = typeof(JediSigma).GetMethod("OnAttacking", instance);
var slash = typeof(JediSigma).GetMethod("OnSlashing", instance);
while (Console.ReadLine() is string row)
{
    var values = row.Split(' ').Select(int.Parse).ToArray();
    int face = values[0], dx = values[1], dy = values[2];
    place.Invoke(sigma, [new Vector(128, 128)]);
    place.Invoke(player, [new Vector(128 + dx, 128 + dy)]);
    sigma.Direction = face > 0 ? Direction.RIGHT : Direction.LEFT;
    sigma.State = JediSigmaState.IDLE;
    sigma.State = JediSigmaState.ATTACKING;
    var delta = player.Origin - sigma.Origin;
    if (delta.X != dx || delta.Y != dy) throw new InvalidDataException("Actor origin moved");
    int vx = sigma.Velocity.X.Floor();
    run.Invoke(sigma, [null, 0L]);
    int after = sigma.Velocity.X.Floor();
    var state = sigma.State;
    if (state == JediSigmaState.SLASHING)
    {
        slash.Invoke(sigma, [null, 43L]);
        if (sigma.State != JediSigmaState.SLASHING) throw new InvalidDataException("Early exit");
        slash.Invoke(sigma, [null, 44L]);
        if (sigma.State != JediSigmaState.IDLE) throw new InvalidDataException("Late exit");
    }
    Console.WriteLine($"{face} {dx} {dy} {vx} {after} {state}");
}
"""


def commands(build, cases):
    check_sources()
    directory = Path(build).expanduser().resolve(strict=True)
    rows = list(documents(directory, SOURCES, revision=BUILD))
    rows.extend(" ".join(map(str, case)) for case in cases)
    return run_control(directory, PROGRAM, rows)

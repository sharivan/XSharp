"""B353. Compare the persistent damage calculation and the actual boss intake callback."""
from pathlib import Path

from managed_clock_control import run_control
from managed_field_symbols import documents, source_bytes
import managed_x1_jedi_slash as slash


EXTRA = (
    "XSharp/Engine/Entities/Weapons/Weapon.cs",
    "XSharp/Engine/Entities/Weapons/BusterWeapon.cs",
    "XSharp/Engine/Entities/Weapons/BusterLemon.cs",
    "XSharp/Engine/Entities/Weapons/BusterSemiCharged.cs",
    "XSharp/Engine/Entities/Weapons/BusterCharged.cs",
    "XSharp/Engine/Entities/Weapons/X1HadoukenWeapon.cs",
    "XSharp/Engine/Entities/Weapons/X1ArmBusterWeapon.cs",
    "XSharp/Engine/Entities/Weapons/X1ArmMuzzleWeapon.cs",
    "XSharpShared/Engine/Players/X1/X1ArmMuzzleControl.cs",
    "XSharp/Engine/Entities/Weapons/X1SpecialWeapon.cs",
    "XSharp/Engine/Entities/Weapons/X1ElectricSparkWeapon.cs",
    "XSharp/Engine/Players/BusterProfile.cs",
    "XSharpShared/Engine/Players/X1/X1EnemyDamageData.g.cs",
)
SOURCES = (*slash.SOURCES, *EXTRA)


PROGRAM = r"""
using Moq;
using Moq.Protected;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Sound;
""" + slash.FIXTURE + r"""
engine.PlayerBuster = BusterProfile.X1Strict;
foreach (var type in new[] { typeof(Weapon), typeof(BusterWeapon), typeof(BusterLemon),
                             typeof(BusterSemiCharged), typeof(BusterCharged), typeof(X1HadoukenWeapon),
                             typeof(X1ArmBusterWeapon), typeof(X1ArmMuzzleWeapon),
                             typeof(X1SpecialWeapon), typeof(X1ElectricSparkWeapon) })
    actions[type.AssemblyQualifiedName] = new PrecacheAction(type) { Called = true };
var channel = new Mock<SoundChannel>(1f);
channel.Protected().Setup<ISoundStream>("CreateSoundStream").Returns(new Mock<ISoundStream>().Object);
Assign("soundChannels", Enumerable.Repeat(channel.Object, 8).ToList());
Assign("precachedSoundsByName", new Dictionary<string, int> { ["Small Hit"] = 0 });
Assign("precachedSounds", new List<PrecachedSound> { new("Small Hit", "fixture") });
engine.NativeSoundRequested += _ => {};
sigma.Health = 32;
var receive = typeof(Boss).GetMethod("OnTakeDamage", instance);
foreach (var state in new[] { JediSigmaState.IDLE, JediSigmaState.DEFENDING, JediSigmaState.ATTACKING })
{
    sigma.State = state;
    Weapon[] shots = [
        engine.Entities.Create<BusterLemon>().Target,
        engine.Entities.Create<BusterSemiCharged>().Target,
        engine.Entities.Create<X1ArmBusterWeapon>().Target,
        engine.Entities.Create<BusterCharged>().Target,
        engine.Entities.Create<X1HadoukenWeapon>().Target,
        engine.Entities.Create<X1ElectricSparkWeapon>().Target,
        engine.Entities.Create<X1ElectricSparkWeapon>(new { Charged = true }).Target,
        engine.Entities.Create<X1ArmMuzzleWeapon>().Target
    ];
    foreach (var weapon in shots)
    {
        int column = ((INativeWeaponAttack)weapon).NativeWeaponIndex;
        var incoming = weapon.BaseDamage;
        var persistent = sigma.ResolvePersistentWeaponDamage(weapon, incoming);
        object[] argsForHit = [weapon, incoming];
        bool accepted = (bool)receive.Invoke(sigma, argsForHit);
        var resolved = (XSharp.Math.Fixed.FixedSingle)argsForHit[1];
        if (!accepted || !sigma.AcceptShots ||
            sigma.Invincible || sigma.Health != 32 || sigma.State != state)
            throw new InvalidDataException("Unexpected boss intake condition");
        Console.WriteLine($"{state} {column} {incoming.Floor()} {persistent.Floor()} {resolved.Floor()}");
    }
}
"""


def commands(build):
    slash.check_sources()
    for path in EXTRA:
        if source_bytes(path, revision=slash.BUILD) != source_bytes(path, revision=slash.REVISION):
            raise ValueError("Review changes in " + path)
    directory = Path(build).expanduser().resolve(strict=True)
    rows = list(documents(directory, SOURCES, revision=slash.BUILD))
    return run_control(directory, PROGRAM, rows, moq=True)

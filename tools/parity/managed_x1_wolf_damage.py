"""B353. Measure compiled Wolf Sigma intake and the first eligible retry on an isolated boss."""
from hashlib import sha256
from pathlib import Path

from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents, source_bytes
from native_x1_factory_chute import check


REVISION = "12d90e3ea87b48a14846a9298e24379a6834dbf2"
BOSS = "XSharp/Engine/Entities/Enemies/Bosses/Sigma/WolfSigma.cs"
SOURCES = ("XSharp.Tests/LadderGapPhysicsTests.cs", BOSS,
           "XSharpShared/Engine/Players/X1/X1ArmBusterControl.cs",
           "XSharpShared/Engine/Players/X1/X1EnemyDamageData.g.cs") + tuple("XSharp/Engine/" + name + ".cs" for name in (
               "BaseEngine", "Entities/Entity", "Entities/Sprite", "Entities/Enemies/Enemy", "Entities/Enemies/Bosses/Boss",
               "Entities/Weapons/Weapon", "Entities/Weapons/X1RollingShieldWeapon", "Entities/Weapons/BusterWeapon",
               "Entities/Weapons/BusterLemon", "Entities/Weapons/X1ArmBusterWeapon", "Players/BusterProfile",
               "Players/X1RollingShieldControl"
           ))
PROFILES = {9: (8, 8, 8), 18: (6, 6, 6), 2: (4, 4, 3), 0: (1, 0, 0)}
RETRIES = (1, 59, 60, 61, 67, 68, 69)


PROGRAM = r"""
#nullable disable
using Moq;
using Moq.Protected;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses.Sigma;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
""" + SYMBOL_CHECK + r"""
_ = hidden;
var suite = tests.GetType("XSharp.Tests.LadderGapPhysicsTests", true);
using var fixture = (IDisposable)Activator.CreateInstance(suite);
var engine = (BaseEngine)suite.GetField("engine", instance).GetValue(fixture);
void Assign(string name, object value) => typeof(BaseEngine).GetField(name, instance).SetValue(engine, value);
engine.PlayerBuster = BusterProfile.X1Strict;
var channel = new Mock<SoundChannel>(1f);
channel.Protected().Setup<ISoundStream>("CreateSoundStream").Returns(new Mock<ISoundStream>().Object);
Assign("soundChannels", Enumerable.Repeat(channel.Object, 8).ToList());
Assign("precachedSoundsByName", new Dictionary<string, int> {
    ["Small Hit"] = 0, ["Big Hit"] = 0, ["Enemy Helmet Hit"] = 0
});
Assign("precachedSounds", new List<PrecachedSound> { new("Small Hit", "fixture") });
engine.NativeSoundRequested += _ => {};
var timer = typeof(Sprite).GetMethod("AdvanceInvincibility", instance);
foreach (int test in new[]{9, 18, 2, 0})
{
    Weapon Shot()
    {
        Weapon shot = test switch {
            9 => new X1RollingShieldWeapon(),
            18 => new X1RollingShieldWeapon { Charged = true },
            2 => new X1ArmBusterWeapon(),
            _ => new BusterLemon()
        };
        typeof(Entity).GetProperty(nameof(Entity.Alive), instance).SetValue(shot, true);
        if (((INativeWeaponAttack)shot).NativeWeaponIndex != test) throw new InvalidDataException("Weapon ID");
        return shot;
    }
    var sigma = new WolfSigma();
    typeof(Entity).GetProperty(nameof(Entity.Alive), instance).SetValue(sigma, true);
    sigma.Health = 32;
    var shot = Shot();
    var incoming = shot.BaseDamage;
    var policy = sigma.ResolvePersistentWeaponDamage(shot, incoming);
    shot.Hurt(sigma, incoming);
    Console.WriteLine($"first {test} {incoming.Floor()} {policy.Floor()} {sigma.Health.Floor()} " +
        $"{sigma.RemainingInvincibilityFrames} {sigma.InvincibilityFrames} {shot.ReflectionSoundGame.HasValue}");
    if (!sigma.Invincible) continue;
    for (int i = 1; i <= 69; i++)
    {
        timer.Invoke(sigma, null);
        if (i is 1 or 59 or 60 or 61 or 67 or 68 or 69)
        {
            var other = Shot();
            other.Hurt(sigma, other.BaseDamage);
            Console.WriteLine($"retry {test} {i} {sigma.Health.Floor()} {sigma.RemainingInvincibilityFrames}");
        }
    }
}
"""


def expected():
    rows = []
    for column, (incoming, policy, damage) in PROFILES.items():
        rows.append(f"first {column} {incoming} {policy} {32-damage} {68 if damage else 0} 68 {not damage}")
        if damage:
            for i in RETRIES:
                rows.append(f"retry {column} {i} {32 - damage*(1+i//68)} {68-i%68}")
    return rows


def fingerprint():
    data = b"".join(sha256(source_bytes(p, revision=REVISION)).digest() for p in SOURCES)
    return sha256(data).hexdigest()


def replay(directory):
    directory = Path(directory).expanduser().resolve(strict=True)
    records = documents(directory, SOURCES, revision=REVISION)
    rows = list(run_control(directory, PROGRAM, records, moq=True))
    check(rows == expected(), f"Unexpected Wolf intake {rows}")
    return rows

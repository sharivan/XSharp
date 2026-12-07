# Strict X1 floor contact, landing and a separate native platform carry

The [heart acquisition correction](../heart-fix/README.md) matched motion through
318. After restoration, position differed by one horizontal pixel at319; stored
vertical speed differed at323. These have different causes.

## Falling and landing evidence

`../landing-source.json` retains reviewed raw USA1.0/Rev1 bytes. Native floor
sampling at`$84:9242` tests the current integer center, left and right. The dispatch
at`$84:95C4` records contact; flat-floor pushout at`$84:96B5` writes only integer Y.
The existing fractional byte and stored fall velocity survive that correction.
The falling controller at`$81:8561` consumes that preceding contact next update.
Landing at`$81:85FF` initializes four updates, consumes the first immediately,
and returns idle at zero. Idle initialization subsequently clears stored speed.

Strict X1 now selects the existing deferred flat/top-ladder floor policies,
inclusive integer floor probes and controller-owned landing countdown. General
X1, X2 and X3 defaults remain unchanged. The30-state native319..348 fixture tests
falling, contact, fraction-preserving pushout, stationary landing and idle.
The existing dash-jump clip111..120 now imports its native initial floor latch04
in addition to its pose and velocity; this is one-time fixture initialization.

## The horizontal pixel belongs to a native actor

A new narrow read-only CPU write trace identifies the writer at319. The player's
own integration preserves X416968/256. The platform rider helper then writes
integer X1629 instead of1628, retaining fraction200/256. Its reported post-write
PC is`84ABA0`, direct page`0EA8`, through mirrored WRAM address`860BAD`.

The retained original states establish the chain:

1. At228, slot`0EA8` is inactive but retains contact byte`2C=80` from actor3F.
2. At229 it is reused for Hover Platform16, variant01. The old contact remains.
3. Heart acquisition freezes its initialization until318. The initializer sets
   speed0180 but does not clear2C; its old integer X becomes1462.
4. At319 it moves1462 to1463 before the rider helper consumes2C. The helper adds
   that one-pixel delta to X, although X is nowhere near the platform.
5. The helper then refreshes contact and clears2C, so this false carry occurs once.

USA1.0`$87:97B0` retains the initializer, `$87:97F7` the move/helper order and
`$84:AB77` the old-contact carry; the corresponding Rev1 helper starts`84AB81`.
This is not a jump acceleration or a reason to offset every falling player.
Matching it autonomously requires native slot reuse/residual state and correct
actor admission/order. It remains an optional native-object compatibility task.
The production host does not import the initial native actor pools, so it cannot
claim to reproduce that state merely by limiting slot counts.

`position-writes.csv` and`position-write-metadata.json` retain the direct trace.
The tooling option`--position-write-window FIRST LAST` registers CPU write callbacks
only in the requested interval. It does not replace input or write memory.
The repeated complete player trace and low-WRAM dump hashes match the previously
retained capture exactly. BSNESv115+ was necessary to replay this existing movie's
embedded BSNES state; new independent X1 investigations still use Snes9x. The
emulator ran muted on the existing private non-input desktop launcher.

See the [cross-game review](../../../physics-cross-game-calibration.md) before
promoting physics defaults. Slot-residue compatibility is separate from ordinary
movement and must not become the general engine behavior by accident.

## Production replay result

The unchanged418-input production run now matches Y, VX, VY, HP and RNG on every
input result. Joint position/motion remains318/418 (76.0766%), because X differs
by exactly one pixel from319 onward due to the independently identified platform
carry. Y has no remaining error, and both stored velocities match418/418 (100%).
No source cadence, per-frame trajectory correction or forced seed is applied.
The diagnostic still initializes only part of the native scene; camera first
differs at1 and whole-scene fidelity is not established.

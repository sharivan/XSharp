# Strict X1 heart acquisition clock and restoration

The previous [ceiling correction](../ceiling-fix/README.md) matched player motion
through229, but item contact happened before the engine's deferred player motion.
The player moved an additional update before freezing. Merely changing the
freeze duration would not repair that ordering or the missing restoration RNG draw.

## Original source and capture

`../heart-source.json` preserves raw source for USA1.0 and USA Rev1, including
reviewed address and call relocations. `../heart-fixture.json` retains92 consecutive
native player/item/health/RNG states from the existing hash-verified capture.
The script `tools/parity/extract_x1_heart_source.py` regenerates both records.

- `$80:D22C` dispatches the player before the small-object pool at `$80:D25A`.
  The heart contact therefore sees the completed controller displacement.
- `$81:EAD3` checks health/capacity, freezes the pools, saves player state,
  initializes the four-update HP tick and80-update wait, and issues sound29.
- `$81:EB1D` consumes the80-update wait. `$81:EB2A` increments capacity and HP
  before issuing recovery sound0C, once every four updates, with capacity capped32.
- `$81:EB62` restores the pools and saved player state on the following update.
  `$84:9FAD` additionally calls the RNG before its ROM-mirror check. The engine
  reproduces that owned RNG draw; it does not replace the seed from the trace.
  The ROM-less engine does not reproduce the hardware ROM-mirror check.

In Iceless, contact is229, HP increments313 and317, restoration318 and resumed
player movement319. The small item occupies native slot`001628`. Restoring the
player after its already-frozen pass does not execute a second player pass318.

## Engine behavior and tests

Strict X1 enables the existing player-before-actor motion phase so contact occurs
on229. Its player bundle selects the source-derived heart acquisition clock.
`FreezeForUpdates` expresses an exact count of following updates; legacy`Freeze`
keeps its existing counter convention. An ephemeral current-update admission hold
prevents player controller, motion and pose-clock updates on the restoration tick,
while other admitted controllers may continue. The next update clears that hold.

Nine tests cover exact counts1/2/4/84, the unchanged legacy and indefinite clocks,
native HP/RNG progression, actor/player admission on restoration, capacity31/32,
and isolation from other player bundles. The full6863-test suite passed with
X1/X2 ROM source checks enabled. Production parity host and Sandbox built with
zero warnings/errors. Automated replay was muted and hidden; no new original
capture or reference-assisted cadence was used.

## Measured result and remaining limits

Across418 input results, excluding the aligned frame zero:

| Exact equality | Results | Percent |
| --- | ---: | ---: |
| Player position |318 |76.0766% |
| Player stored velocity |413 |98.8038% |
| Position and velocity together |318 |76.0766% |
| HP |418 |100% |
| RNG seed |418 |100% |

The first remaining position difference is319 (one pixel horizontally), and the
first velocity difference is323 during floor contact. Maximum errors are1pixel X
and0.75pixel Y. Camera still differs from1. These are conditional player-motion,
HP and RNG measurements, not whole-scene fidelity or complete save-state import.

The engine's early full physics phase includes world collision, whereas native
X1 resolves world contact later than small-item control. This milestone verifies
the measured contact/restore sequence; complete native per-pool collision and
freeze admission ordering remains pending. The native heart also remains alive
in its acquisition state, whereas the engine's collectible is removed at contact;
its full presentation/state lifecycle is not proven equivalent by these tests.

Before promoting the policy into common defaults, independently verify X2/X3
item clocks, state restoration, RNG side effects and actor scheduling as required
by the [cross-game review](../../../physics-cross-game-calibration.md).

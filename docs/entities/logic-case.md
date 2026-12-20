# Routing events with logic_case

The reference is [Valve Source SDK 2013, CLogicCase](https://github.com/ValveSoftware/source-sdk-2013/blob/3e957b70b167929f120360115d359d1ecb4c1699/src/game/server/logicentities.cpp#L1654-L1872).
The executable reference for the XSharp adaptation is
`XSharp.Tests/SourceLogicCaseTests.cs`.

## Authoring

Add `logic_case` from the editor's logic category. Give it a target name
and set any of the string properties `Case01` through `Case16`.
For example, set `Case01` to `open`, connect `OnCase01` to a door's
`Open` input and send `OPEN` to the router's `InValue` input.

- Matching ignores case, preserves spaces and checks nonempty labels in
  ascending slot order. The first matching label wins even if unwired.
  Each numbered output is a signal without a value.
- An unmatched input fires `OnDefault`. Leave its output parameter unset to
  forward the original typed value. Even when the comparison uses a target
  name, delayed delivery keeps the entity handle. Explicit output parameters
  still override the forwarded value.
- The router is the caller and the original activator remains the activator.
  Disabling the router suspends matching and drawing without resetting the round.

## Drawing from connected outputs

`PickRandom` draws from the currently connected numbered outputs. A label
is optional. A slot with multiple actions still occupies one place. Consumed
actions do not qualify for a fresh draw. Direct C# listeners also count.

`PickRandomShuffle` builds the same list at the start of each round. Each
draw removes one slot. With more than one choice, the last draw from the
previous round cannot be the first draw of the next round. New connections
join at the next refill. Ordinary draws leave the remaining list
unchanged. A disconnected slot still in the current
round can produce a silent draw. Empty lists consume no randomness.

XSharp uses the entity layout's deterministic RNG. These rules describe
selection semantics, without claiming identical random numbers to Valve's
engine. The existing `logic_switch` keeps its numeric selector. The separate
`logic_random` always chooses among all 16 slots, including unconnected
ones. It now advances the generator once per accepted trigger and can reach
`OnTrigger16`. Recordings using its former non-advancing draw can diverge.

## Regression coverage

The editor self-test checks the final label and the exposed I/O. The
`--logic-case` LevelSmoke scenario starts on X1/08 checkpoint 2 and saves
mid-round with one delayed output and eleven queued draws. It compares 40
frames after a save restore and after BK2 playback against their respective
uninterrupted runs, checking four rounds, caller, activator, values, frame
counter, RNG, queue size and muted audio. This tests XSharp continuation
and makes no whole-scene parity claim about original-game movies.

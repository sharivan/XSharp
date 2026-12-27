# Wire Sponge animation and split timing

The supplied X2 USA image has SHA-1 `637079014421563283CDED6AEAA0604597B2E33C`.
Group `$3E` includes the body, links, seeds, lightning, debris and both halves.
The long pointer at `$2F:A0BA` selects `$2F:E932..EC37`. The first word is
108, the size of 54 little-endian offsets relative to the selector table.
Each step contains duration, flags and raw assembly pose. The final step
is followed by a signed displacement relative to the displacement word.
`$08:C690` selects age zero. `$08:C673` consumes one animation tick.

Selectors are hexadecimal. Ages and pose numbers are decimal. An age counts
completed animation advances and can stay constant across many body updates.
The table lists the first pass only. Flag intervals include both endpoints.
For the complete flags use `WireSpongeAnimation.Flags`. Lightning `$24` uses
the low bits as offsets 0,4,...,36 before its terminal step at age 10.

| Selector | First step | Ticks | Restart age | $40 ages | $80 starts | Poses |
| --- | --- | ---: | ---: | --- | ---: | --- |
| 00 | 2F:E99E | 1 | 0 | - | 0 | 0 |
| 01 | 2F:E9A3 | 20 | 19 | - | 19 | 0, 1, 0, 0 |
| 02 | 2F:E9B1 | 9 | 0 | - | 0 | 2 |
| 03 | 2F:E9B6 | 14 | 13 | - | 13 | 3, 4, 4 |
| 04 | 2F:E9C1 | 32 | 31 | - | 31 | 0, 1, 0, 0 |
| 05 | 2F:E9CF | 12 | 0 | - | 9 | 5, 6, 5, 7 |
| 06 | 2F:E9DD | 32 | 31 | 23 | 31 | 0, 1, 8, 25, 9, 9, 9, 10, 11, 10, 10 |
| 07 | 2F:EA00 | 28 | 21 | 7..13 | 21 | 10, 12, 13, 14 |
| 08 | 2F:EA0E | 23 | 0 | - | 12 | 15, 16, 15 |
| 09 | 2F:EA19 | 23 | 22 | - | 22 | 14, 13, 3, 4, 4 |
| 0A | 2F:EA2A | 59 | 43 | 36 | 43 | 2, 17, 26, 18, 18, 19, 20, 19, 19 |
| 0B | 2F:EA47 | 36 | 35 | 29 | 35 | 0, 21, 22, 23, 23, 24, 24, 23 |
| 0C | 2F:EA61 | 16 | 0 | - | 0 | 27 |
| 0D | 2F:EA66 | 47 | 46 | 17..31 | 46 | 27, 23, 24, 23, 27, 27 |
| 0E | 2F:EA7A | 22 | 21 | - | 21 | 27, 28, 27, 27 |
| 0F | 2F:EA88 | 32 | 0 | - | 22 | 31, 30, 29, 27 |
| 10 | 2F:EA96 | 8 | 0 | - | 4 | 34, 35 |
| 11 | 2F:EA9E | 45 | 43 | 17..18 | 43 | 34, 36, 36, 37, 37, 38, 38, 39, 39, 39, 39 |
| 12 | 2F:EAC1 | 20 | 19 | - | 19 | 40, 41, 41 |
| 13 | 2F:EACC | 10 | 0 | - | 0 | 42 |
| 14 | 2F:EAD1 | 10 | 0 | - | 0 | 43 |
| 15 | 2F:EAD6 | 16 | 0 | - | 0 | 44 |
| 16 | 2F:EADB | 16 | 0 | - | 0 | 45 |
| 17 | 2F:EAE0 | 16 | 0 | - | 0 | 46 |
| 18 | 2F:EAE5 | 6 | 5 | - | 5 | 47, 48, 49, 49 |
| 19 | 2F:EAF3 | 16 | 0 | - | 0 | 50 |
| 1A | 2F:EAF8 | 18 | 0 | - | 0 | 51 |
| 1B | 2F:EAFD | 20 | 19 | - | 19 | 52, 53, 53 |
| 1C | 2F:EB08 | 20 | 19 | - | 19 | 50, 54, 54 |
| 1D | 2F:EB13 | 16 | 0 | - | 0 | 55 |
| 1E | 2F:EB18 | 16 | 0 | - | 0 | 56 |
| 1F | 2F:EB1D | 55 | 0 | - | 48 | 39, 38, 57, 58, 59, 60, 61 |
| 20 | 2F:EB34 | 16 | 0 | - | 0 | 62 |
| 21 | 2F:EB39 | 16 | 0 | - | 0 | 63 |
| 22 | 2F:EB3E | 16 | 0 | - | 0 | 64 |
| 23 | 2F:EB43 | 8 | 0 | - | 7 | 65, 66, 67, 68, 69, 70, 71, 72 |
| 24 | 2F:EB5D | 11 | 10 | - | 10 | 76, 77, 78, 79, 80, 81, 82, 83, 84, 85, 85 |
| 25 | 2F:EB80 | 28 | 26 | - | 26 | 86, 87, 88, 89, 90, 91, 92, 93, 93 |
| 26 | 2F:EB9D | 16 | 0 | - | 0 | 94 |
| 27 | 2F:EBA2 | 16 | 0 | - | 0 | 95 |
| 28 | 2F:EBA7 | 12 | 0 | - | 9 | 96, 97, 98, 99 |
| 29 | 2F:EBB5 | 9 | 0 | - | 6 | 100, 101, 102 |
| 2A | 2F:EBC0 | 1 | 0 | - | 0 | 103 |
| 2B | 2F:EBC5 | 1 | 0 | - | 0 | 104 |
| 2C | 2F:EBCA | 1 | 0 | - | 0 | 105 |
| 2D | 2F:EBCF | 1 | 0 | - | 0 | 106 |
| 2E | 2F:EBD4 | 1 | 0 | - | 0 | 107 |
| 2F | 2F:EBD9 | 1 | 0 | - | 0 | 108 |
| 30 | 2F:EBDE | 1 | 0 | - | 0 | 109 |
| 31 | 2F:EBE3 | 1 | 0 | - | 0 | 110 |
| 32 | 2F:EBE8 | 1 | 0 | - | 0 | 111 |
| 33 | 2F:EBED | 1 | 0 | - | 0 | 112 |
| 34 | 2F:EBF2 | 139 | 0 | - | 123 | 39, 73, 39, 74, 39, 73, 39, 74, 39, 75, 64 |
| 35 | 2F:EC15 | 85 | 0 | 47 | 75 | 27, 29, 30, 31, 32, 33, 33, 31, 30, 29, 27 |

## Entry and attack markers

- `$04:9BB0` waits for a floor check after the 20-count guard. It selects
  `$0D` and advances once on that update. At `$04:9BF4` the marker at age 17
  switches to the wait state and advances once more. `$04:9C01` then holds
  pose 24 at age 18. The hook writes the owner's end bit from `$03:D9B8`
  only when hook Y is greater than body Y minus 41. Waiting for age 46
  would deadlock this handoff.
- `$04:9C14` holds the idle and pose timers without stepping animation.
  `$11` has two marked ticks. The health sequence branches on the first
  one. `$04:A56E` also checks the flags during charge and can revisit a
  marked step on consecutive updates. The guard and seed scripts likewise
  expose the whole marked interval to the controller.
- `X2WireSpongeAnimationTests` walks the raw selector records through two
  backward branches for every selector, checking 1,769 samples with
  `XSHARP_TEST_ROM_X2` set. Separate tests cover markers, loops, entry
  acknowledgement and lightning without a ROM.

## Defeat with weapon column $0B

`$04:A6F3` sets the shared child flags. Only column `$0B` selects the
split route. The body and its two kinds of detached actors have separate
clocks. The following counts refer to updates after the preceding event.

| Native range | Event | Clock |
| --- | --- | --- |
| 04:A76A..A7A0 | Select $12, negate horizontal speed and clear vertical speed | Call $2A:BFE7 on entry, then $2A:BFFC counts 60 updates. On the next update $04:A79A branches into the first falling step. |
| 04:A7A1..A7D7 | Fall with gravity $40 and foreground probes | Use zero lookahead, keep fractional bytes and stop horizontal speed on a wall. On floor contact select $00. |
| 04:A7D8..A85C | Hold the landed pose | After 30 updates select $18 and request two small $2B actors with variants $52 and $53. |
| 04:A85D..A8B1 | Cut and separate | On update 6 the pre-tick age is 5. Select $1A, request small $1F variant $0E at integer coordinates and advance to age 1. |
| 04:A8B2..A8D2 | Drift 1/16 pixel per update, opposite facing | On update 60 select $1B and clear $7F:CD94. Drift also runs on this update. |
| 04:A8D3..A8EC | Return control to shared explosion | On the next update invoke $2A:C00B. Continue horizontal motion and animation while the effect runs. |

`$01:F068` reads `$06:EC80/EC84` and selects scripts `$14/$15`. Both
debris actors start with zero speed and gravity `$40`. The initialization
returns before drawing. The slot offset bit `$20` chooses the alternating
draw phase. `$00:D813` checks the camera margin before integrating motion.
`$03:F1EC` holds the detached half at the separation point with script
`$19` until `$7F:CD94` clears. It then selects `$1C` at age zero. Its second
pose changes one tick after the moving half's change if small actors are
processed after the body on the same update. The native positive status
after the explosion removes the detached half.

`WireSpongeSplit` models successful requests in consecutive small slots,
starting with an even slot, and a fixed arena camera page. The host owns
effect lifetime during the shared explosion. A missing small slot can affect
the native timer write at `$04:A8A3`. Slot exhaustion, phase relative to
other actors, engine audio and live room playback still require comparison.
The split tests use a synthetic flat floor and the packaged stage 02
terrain at event 107. They check release, fall, pose timing and handoff. See also [room integration](../../encounters/X2-WireSponge.md).

# Morph Moth animation clocks

The supplied X2 USA image has SHA-1 `637079014421563283CDED6AEAA0604597B2E33C`.
This analysis covers the cocoon ($3B), adult ($4B), thread, scrap and dust.
See the [controller notes](../X2-MorphMoth.md) and [room integration](../../encounters/X2-MorphMoth.md).

## How to read the table

The long pointers at `$2F:A000 + 3 * group` lead to selector tables with
little-endian relative offsets. Each record has a duration, flags and raw
pose. The final step carries bit $80 for **all** its ticks and precedes a
signed displacement relative to its own displacement word. All other flags
are zero in these 37 selectors. The actor tests the current step before
advancing. `$08:C690` selects age 0. `$08:C673` consumes an animation tick.

Group and selector are hexadecimal. Age counts completed ticks of the
animation service. Other numbers are decimal. Terminal gives the first
age exposing bit $80. Restart gives the new age after the backward branch.
The pose list repeats frame indices wherever the source repeats a step.

| Group | Script | First step | Ticks | Terminal | Restart | Poses |
| --- | --- | --- | ---: | ---: | ---: | --- |
| 4E | 00 | 2F:F0D7 | 16 | 0 | 0 | 0 |
| 4E | 01 | 2F:F0DC | 21 | 20 | 20 | 1, 3, 4, 1, 3, 4, 1, 3, 4, 1, 3, 4, 2, 0 |
| 4E | 02 | 2F:F108 | 28 | 12 | 12 | 5, 6, 7, 8, 5, 6, 7, 8, 5, 6, 7, 8, 0 |
| 4E | 03 | 2F:F131 | 4 | 3 | 0 | 5, 6, 7, 8 |
| 4E | 04 | 2F:F13F | 16 | 0 | 0 | 9 |
| 4E | 05 | 2F:F144 | 4 | 2 | 0 | 0, 1 |
| 4E | 06 | 2F:F14C | 16 | 8 | 0 | 0, 1 |
| 4F | 00 | 2F:F174 | 16 | 0 | 0 | 0 |
| 4F | 01 | 2F:F179 | 16 | 0 | 0 | 1 |
| 4F | 02 | 2F:F17E | 16 | 0 | 0 | 2 |
| 4F | 03 | 2F:F183 | 16 | 0 | 0 | 3 |
| 4F | 04 | 2F:F188 | 16 | 0 | 0 | 4 |
| 4F | 05 | 2F:F18D | 16 | 0 | 0 | 5 |
| 4F | 06 | 2F:F192 | 16 | 0 | 0 | 6 |
| 4F | 07 | 2F:F197 | 16 | 0 | 0 | 7 |
| 4F | 08 | 2F:F19C | 16 | 0 | 0 | 8 |
| 4F | 09 | 2F:F1A1 | 16 | 0 | 0 | 9 |
| 4F | 0A | 2F:F1A6 | 16 | 0 | 0 | 10 |
| 4F | 0B | 2F:F1AB | 16 | 0 | 0 | 11 |
| 4F | 0C | 2F:F1B0 | 16 | 0 | 0 | 12 |
| 4F | 0D | 2F:F1B5 | 16 | 0 | 0 | 13 |
| 4F | 0E | 2F:F1BA | 16 | 0 | 0 | 14 |
| 4F | 0F | 2F:F1BF | 16 | 0 | 0 | 15 |
| 50 | 00 | 2F:F1DC | 32 | 24 | 0 | 1, 0, 2, 0 |
| 50 | 01 | 2F:F1EA | 96 | 88 | 0 | 4, 15, 5, 3, 4, 3, 5, 3, 4, 3, 5, 3 |
| 50 | 02 | 2F:F210 | 10 | 6 | 6 | 6, 6 |
| 50 | 03 | 2F:F218 | 4 | 0 | 0 | 2 |
| 50 | 04 | 2F:F21D | 32 | 16 | 0 | 7, 8 |
| 50 | 05 | 2F:F225 | 16 | 0 | 0 | 8 |
| 50 | 06 | 2F:F22A | 16 | 0 | 0 | 1 |
| 50 | 07 | 2F:F22F | 68 | 52 | 0 | 9, 10, 9, 10, 9, 10, 9, 10, 9, 10, 9, 10, 11, 12, 11 |
| 50 | 08 | 2F:F25E | 16 | 0 | 0 | 11 |
| 50 | 09 | 2F:F263 | 25 | 9 | 0 | 13, 14, 13 |
| 50 | 0A | 2F:F26E | 32 | 24 | 0 | 17, 16, 18, 16 |
| 50 | 0B | 2F:F27C | 60 | 44 | 0 | 19, 20, 19, 20, 19, 20, 19, 20, 19, 20, 21, 22, 21 |
| 69 | 00 | 2F:F2A9 | 16 | 0 | 0 | 0 |
| 69 | 01 | 2F:F2AE | 16 | 12 | 0 | 1, 2, 3, 4 |

## Cocoon and small actors

- `$03:AADD` chooses $4E/00. Entry and fill run `$03:B364` for the
  rotating shell without advancing the pose. During active combat
  `$03:ABE2` calls the animation service only when the slice counter
  at +$37 is zero after the CX4 work. `$06:D35A` contains six strip
  offsets from 0 to 40 by eights. The slice index restarts on swing,
  roll alignment, thread catch and burn setup. During the transformation
  `$03:B02A` advances the selector on every scheduled cocoon update.
- `$03:B623` selects $4E/05 on a normal hit. A weakness hit sets the
  recovery sentinel. `$03:B53B` selects $4E/01 and resets the slice index.
  `$03:B567` waits for terminal age 20, then restores the base selector.
  Roll uses $03 and spin uses $06 in the cocoon group. Two $37/02 shell
  halves use $4E/04 at `$06:ED3C`. The original body also selects $04
  before the 120-count replacement timer.
- `$03:E8BA` selects a thread pose and orientation from `$06:E6CE`
  using the high nibble of the angle. All $4F selectors are single poses.
  `$29:C7BA` chooses $0C..0F by random low bits for the scrap. Scatter
  uses $69/00. Its trail reads $69/01 at `$06:E87B`.

## Independent wings and body

The wing actor is small $10 variant $21. Its descriptor at `$06:E873`
selects $50/00. `$29:8DB9` copies position, attributes and the low seven
bits of +$3A into the wing visibility field. A nonzero +$3B is a one-shot
selector request. `$03:EC92` strips its high bit and selects age zero
instead of advancing that tick. With no request it advances before testing
visibility. The wing can keep time while hidden.

The adult uses $50/01 in flight. Its 96-tick cycle includes pose 15 only
once. The wings independently loop every 32 ticks. Requests $80/$83/$86
choose selectors 0, 3 and 6 for flapping, folding and stun or defeat.
`$29:8A70` clears visibility when changing to the dive pose. During aim
`$29:8BA4` sets +$3A to $81 and leaves +$3B unchanged. This writes
visibility 1 without restarting the wing selector.

| Action | Selector | Gate | Result |
| --- | --- | --- | --- |
| Fold, recover or unfold | $50/02 | Age 6 | Pose 6 stays the same while its flags change. |
| Dive | $50/04 | Age 16 | Switch to $05 and hold pose 8. |
| Aim | $50/07 | Age 52 | Set $08 and start the 16-count ray. |
| Stun | $50/09 | Recovery timer | Leave once the remaining count is below 30. |
| Defeat | $50/09 | Shared motion gate | The defeat routine does not advance the body selector. |

`$29:88F8` normally advances the new body selector in the same update as
its selection. The lethal branch skips that advance. `$29:8D4F` hides
the wings on the burst signal. `$29:8D61` frees their slot on completion.

## Verification scope

`X2MorphMothAnimationTests` walks all 37 selectors across two backward
branches in the supplied ROM using `XSHARP_TEST_ROM_X2`. There are
1,562 samples across the four groups. The controller test supplies
synthetic floor, wall and targeting inputs to exercise folding, sweeping,
beam setup and aim. These checks leave rendered CX4 strips, actor scheduling,
effect allocation and live visual parity to encounter testing.

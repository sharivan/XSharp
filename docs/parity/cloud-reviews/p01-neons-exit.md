# P01 · X2 USA · Neons, the final dash step and first recovery

**Move first on display 525, then enter `56/00` without ticking the
pose.** The timer changes from $00 to $FF. Retaining a normal dash
visit in its place produces the same X, but advances the animation
and adds **280 master clocks**. Steering on 526 enters `08/00`
without moving. Horizontal speed returns to +885 on 527.

[Visit data](p01-neons-exit.json) ·
[Generator](../../../tools/parity/native_x2_neons_exit.py) ·
[Tests](../../../tools/parity/test_x2_neons_exit.py)

## Handoff for the stage test

The [integrated test](https://github.com/sharivan/XSharp/blob/78be450ea58391343df487a277d8339b13e9d38e/XSharp.Tests/X2AirborneSearchTests.Approach.cs)
at `78be450ea` stops at 524. Each subsequent display through
530 has one ordinary admission. The [native prefix](p01-neons-air-dash.md)
continues through 529. This report adds the complete task boundaries
through 530 and isolates recovery against the newer build.

| Display | Player | Weapons | Other scans before late player | Late player with wrapper | Camera and tracking | Scans after tracking | Event scan to HUD | Final small mask |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 524 | 11,926 | 4,448 | 58,850 | 24,136 | 37,686 | 20,388 | 1,024 | 07 |
| 525 | 10,964 | 4,266 | 58,850 | 24,136 | 8,700 | 18,834 | 1,024 | 03 |
| 526 | 15,980 | 4,266 | 57,886 | 13,850 | 8,594 | 18,132 | 1,018 | 03 |
| 527 | 18,716 | 4,266 | 57,072 | 24,136 | 66,672 | 18,296 | 4,402 | 03 |
| 528 | 12,936 | 4,266 | 56,878 | 24,060 | 8,700 | 18,296 | 1,024 | 03 |
| 529 | 12,936 | 4,266 | 58,242 | 24,060 | 8,700 | 22,146 | 1,024 | 07 |
| 530 | 13,618 | 4,266 | 71,728 | 24,060 | 37,686 | 20,356 | 1,024 | 07 |

These columns are intrinsic CPU master clocks. Also charge 596 from
`CE75` to `CEA4` and 2,364 from `CF49` to `DC50` each time. The
late-player column includes 176 around `CF1A JSL $08C314`.
The [late planner](https://github.com/sharivan/XSharp/blob/78be450ea58391343df487a277d8339b13e9d38e/XSharp.Gameplay.X2/X2LatePlayerWorkPlanner.cs) matches all
seven handler costs, X/Y and contact bytes with stage collision
data. It charges 23,960 on 525 and 13,674 on the stationary 526.
The event scan expands to 4,402 on 527. $0D58 is occupied at the
end of 527. Its first body call occurs on 528.

The following SHA-256 values use the [existing packing order](https://github.com/sharivan/XSharp/blob/78be450ea58391343df487a277d8339b13e9d38e/tools/parity/test_x2_stage_task_clock.py).
Each line covers **492 through the named display inclusive**.
For 525 set continuation to 34. For 530 use 39. Compare eight
little-endian 64-bit pre-instruction stamps per admission, in order
`CE75 CEA8 CF26 CF2F CF49 DC50 D25A 812B`, all bank $00.
The independent state stream uses 54 bytes per admission. Both
prefixes through 524 reproduce the published values. The later
digests are native targets for the implementation.

| Through | Clock digest | State digest |
| ---: | --- | --- |
| 524 | `166b7f7756c797cfef395d5b29a8fd363ed39b487c71d67ab54910df2d0bbe0a` | `b71588c2e092f6a5cef35fb28cd9ef96b2feb63f4548db434f77ecdc91c98554` |
| 525 | `9c2fe2cdc35fe83e75bc565daf8efaf26ab2e97494ab37293e8520f3ca2937fb` | `461b5e3b95953c8560e76ee08f73f1d622ec9321478fdeb5be8ecbb182571aff` |
| 526 | `ef03b318d5de28be6a44dccc13eb166e68a2bcad0f62f606d0e501f3afef3ee6` | `d3b957e883d944a32a34df00e2845d42bac5e7b5c98f28bd01dc8aa9b5fd664e` |
| 527 | `abd557b21e1866b3a5004c1985a4be8378dfc8fd4056049185522f1899c98447` | `c9a64a1d76ba0ff549361fefd733d3080152a9f653a50d7d4b7e3e997489af49` |
| 528 | `ceb6b3bb4f9a9a9b78921b6bbd231c53b163db7e2cd04bd62f5a185783f7e37f` | `a3469a7402aab74e97b0608930a6abf8adf430fcfd98ceed4371835a8f440309` |
| 529 | `193ce263a13c1bf9e3628f9af5cc89479c614ffecec81b6e4e92a7371bc3e2eb` | `585c5887262b89ff787a6507d44ac938ad304a6299356f38c5e7c15725c206ba` |
| 530 | `22bcbb207093d249b5b36a81756c4b005715b4b6e0299542c4a29d39deac05ef` | `50ba29dd55ad87447aca61ed771471e21762fc640217d117796efc4e8e23b73b` |

## Exit and recovery in the ROM

At `$00:CEA4` (file `004EA4`) the long player call enters
`$08:9428` (file `041428`). The following body runs with D $09D8,
DBR $06 and byte accumulator and indices except where marked.
Offsets refer to player memory. Speeds use 1/256 pixel. Positive
native VY points upward.

| SNES | File | Decoded control and effect |
| --- | --- | --- |
| `08:9D68` | `041D68` | `JSR $C2ED / BNE $9D70`. Taken while the dash continues. Otherwise `JMP $BA79`. |
| `08:C2ED` | `0442ED` | `BIT $7E / BVS $C2FC` selects the physical check. `BIT $69` tests facing. Reject the opposite direction in +$37, then test $80 in +$36. With bit 6 of +$7E clear, test the matching direction instead. |
| `08:9D70` | `041D70` | `JSR $C610` calls `$00:D9E3`. Advance X even with timer zero. `DEC $52 / BMI $9D6D` exits on the new negative byte, bypassing `BIT $0F`, the spark branch and pose advance. |
| `08:BA79` | `043A79` | `BIT #$04` on +$5E is clear. `LDA #$56 / JMP $C664` stores mode 56 and zeroes +$03. Preserve the current motion and descriptor. |
| `08:9DD2` | `041DD2` | `LDX $03 / BNE $9DF7` falls through on first entry. Increment substate. `REP #$20` sets descriptor +$20 to $A153 and clears both velocity words. `SEP #$20` restores A8. Set gravity $0040 and +$4E to eight, then initialize selector $17 plus +$6F. |
| `08:9E06` | `041E06` | `DEC $4E / BNE $9E13`. A held direction passes `LDA $37 / BIT #$03`, clears +$4F and sets bit 2 of +$87 before `JMP $BA25` enters mode 08. With neither direction, `JSR $C61A` applies gravity until expiry. |

### Timing controls

* The [dispatch planner](https://github.com/sharivan/XSharp/blob/78be450ea58391343df487a277d8339b13e9d38e/XSharp.Gameplay.X2/X2PlayerDispatchWorkPlanner.cs)
  rejects timer zero on 525 and mode 56 on 526 before any tile
  lookup. Fresh native-state imports on 524 and 527–530 match
  all 19 fields and early clocks. The 525 timer-one control also
  matches, at 11,244 clocks. The real 525 costs 10,964.
* On 525 the CPU reaches $9D70 at +8,364 clocks and $9D73 at
  +8,888 from $CEA4. X becomes 203,985 while Y remains 201,882.
  Script $A61D retains countdown two. Releasing Dash exits at
  10,368 or pressing Left at 10,460, with X still 203,100 and timer
  zero. Holding Dash without direction keeps the last step.
  Clearing bit 6 and retaining only Right plus Fire takes 10,896.
* The first recovery costs 15,980 with Right and 16,096 with a
  new Left press. Both leave timer seven and velocity zero.
  The no-direction case costs 17,380 and lands in `56/01` with
  raw Y 201,946 and VY −64. Independent left and right controls
  show seven such gravity steps, then a stationary exit on visit
  eight. The normal dash recovery at $9D85 has a different path.
  The CPU keeps air speed +885 in +$5C and boost $10 in +$55.
* The [small effect](https://github.com/sharivan/XSharp/blob/78be450ea58391343df487a277d8339b13e9d38e/XSharp.Gameplay.X2/X2SmallObjectWorkPlanner.cs) at $1858
  retires on 525 for 424 plus 104 dispatch clocks. $0D58 claims
  that slot on 529. A fresh `RequestSupport` predicts 5,036.
  The body starts at X928 in the [neutral field window](p01-burner-reploid.md)
  and consumes **5,202**. Its new support still runs that display.
  The invisible $0D98 survivor matches `PrepareHop` through 530.
* On 530 the [contact helper](https://github.com/sharivan/XSharp/blob/78be450ea58391343df487a277d8339b13e9d38e/XSharp.Gameplay.X2/X2ContactBox.cs) now reaches
  the same impact exception with and without forcing submission.
  The [earlier result](p01-neons-invisible-satellite.md) at
  `654638a98` predates that change. Contact is still (934,814).
  The CPU spends 18,278 clocks in $0D58 and 1,886 in its support.
  The low-level projectile check explicitly supplies the hit.
  Automatic contact handling and complete managed stage timing
  beyond 524 remain open.

## Reproduction and scope

A fresh private [task observation](https://github.com/sharivan/XSharp/blob/78be450ea58391343df487a277d8339b13e9d38e/tools/parity/x2_stage_task_clock.py)
used muted BizHawk 2.11, BSNESv115+ with CX4 and a separate Xvfb
display. The log reported one Waterbox memory-block hash warning
and two X11 BadMatch warnings. All 918 low-WRAM samples of 8 KiB
match the previous series. All **312** selected stamps and beam
coordinates from the new 22,813 callbacks agree with the native
replay. The existing paired runs provide 31,396 callbacks in total.
Through 530 the shared comparison covers 10,991 callbacks, DMA
requests and 342 low-memory samples. This verifies CPU timing and
selected state in X2 USA. These checks do not measure pixels or audio.

The JSON `work` intervals run between successive bank $00 addresses
`CE75 CEA4 CEA8 CEBD CECA CED7 CEE4 CEF1 CF10 CF26 CF29 CF2C CF2F
CF3C CF49 DC50 D25A`. Actor entries give dispatch PC, ID and clocks
including the trampoline. `moves` begins with total and offsets at
`08:947B`, `08:960B` and `08:947E`, followed by mode, substate, raw
X/Y, VX/VY, descriptor, dash timer, +$7E, +$35, +$7D, +$87, +$4E,
air speed, boost, pose pointer, countdown, flags and frame flags.
Synthetic controls use separate clear terrain and two occupied parts.

```sh
cd tools/parity
python -B native_x2_neons_exit.py --verify
python -B -m unittest test_x2_neons_exit
python -B native_x2_neons_exit.py --verify --rom
python -B native_x2_neons_exit.py --verify --private "$PAIRED" \
  --reference-dir "$LOW_SERIES" --tasks "$TASK_SERIES" --build "$TRUSTED_BUILD"
```

Supply `XSHARP_TEST_ROM_X2` for CPU checks. Use the paired Moth
captures, low memory and task observer parent directories and
a trusted Release build with gameplay and shared portable symbols.
Regenerate with `--write` and all private arguments. Keep the
recording, ROM, raw event and memory files outside the repository.

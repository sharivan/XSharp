# B72 · When the Crystal Snail block starts shaking the camera

**The block reaches the right place on the right visit. The horizontal
shake starts one visit late.** In the 999a448e actor dispatcher, a new
`CrystalImpact` spends its first visit waiting to join the active list.
The SNES camera has already consumed the first tick by that point.
The resulting three-pixel errors alternate in sign on 56 observations
in each approach. This is independent of the [73-pixel vertical
difference at the gap](b72-snail-passage.md).

## First impact on the approach from the left

Each column gives the horizontal origin in pixels. The first three
managed columns use identical terrain, player input positions and
base camera positions. Only the handling of a newly requested impact
changes. The last column is the engine's event coordinate in all
three cases.

| Visit | SNES foreground | Ordinary dispatch | Admit now | Admit and tick now | Event X |
|---:|---:|---:|---:|---:|---:|
| 87 | 4719 | 4719 | 4722 | 4719 | 4719 |
| 88 | 4720 | 4717 | 4717 | 4720 | 4717 |
| 89 | 4716 | 4719 | 4719 | 4716 | 4716 |
| 90 | 4717 | 4714 | 4714 | 4717 | 4714 |
| 114 | 4699 | 4696 | 4696 | 4699 | 4696 |
| 115 | 4696 | 4699 | 4699 | 4696 | 4696 |
| 116 | 4696 | 4696 | 4696 | 4696 | 4696 |

The first equal observation hides a difference. On visit 87 the CPU
has 29 ticks left and phase $80. The pending managed effect has 30
and its initial offset is +3. A pending effect is absent from the
foreground sum. Simply admitting it would expose those three pixels
at once. The second control also runs its first controller step,
which leaves 29 and an offset of zero.

## From the actor to the camera

The two [block requests](../native-code/x2/x2-actor-51.md) enter
[the same shake routine](../native-code/x2/x2-shared-08df87.md).
Offsets refer to the headerless USA X2 image.

| SNES | File | Role |
|---|---|---|
| $05:9445 | $029445 | Request after the debris pass. |
| $05:93CD | $0293CD | Request at the slide endpoint. |
| $08:DF87 | $045F87 | Save P. Use the low byte of A, strength 3 and divider 1. |
| $00:DDF0 | $005DF0 | Call the horizontal consumer after $00:DDEB tests bit 0 of $1E88. |
| $00:E104 | $006104 | Consume duration and, unless it expired, the divider and phase. |
| $00:E12B | $00612B | Write foreground integer X at $1E5D with D=$1E58. |

Both callers use A8 and index registers of eight bits. The helper
writes $1E89, $1E92, $1E8E and $1E90, clears $1E94, sets the horizontal
enable bit and restores P before returning. The camera enters with
A16 and X8. These selected instructions show why no displacement
appears on the request visit.

```asm
00:E104  SEP #$20    ; switch A and memory to bytes
00:E106  DEC $31     ; 30 becomes 29 before testing phase
00:E108  BEQ $E12E   ; zero clears the horizontal enable
00:E10A  DEC $38     ; the default period reaches zero here
00:E10C  BNE $E118   ; retain the phase if the divider is still running
00:E10E  LDA $3C
00:E110  EOR #$80    ; toggle bit 7
00:E112  STA $3C
00:E114  LDA $36
00:E116  STA $38     ; reload the divider
00:E118  LDA $3C
00:E11A  BMI $E132   ; N set on the request visit skips the addition
```

The nonnegative path zero-extends the strength at $0000, sets A16
and clears carry with `REP #$21` at $00:E124. The addition affects
the current integer camera origin. It does not subtract three from
the next one. With a 30-tick request the effective positive offsets
occur at ages 1, 3, …, 27. Age 29 takes the expiration branch.

## Results with the original moving solid

| Window | Gate crossed | Requests | Ordinary foreground X differences | Block retires |
|---|---:|---|---|---:|
| Left, first 170 visits | 39 | 87 and 137 | 88–115 and 138–165 | 139 |
| [Right ledge](b72-snail-cliff.md), first 140 visits | 1 | 49 and 99 | 50–77 and 100–127 | 101 |

The two left routes still share the same inputs in this interval.
Across 238 live block observations, the integer positions and both
fractions agree. At the end of the slide X is 4896 + 23/256 and Y
is 784 + 242/256. The impact continues after the actor retires.

The managed control reads the unchanged stage 06 package, loads
the foreground around the block and selects event $51/03 at
(4960,751). It uses `CrystalBlock.Create` and `X2ActorDispatcher`
with just this placement. Player motion is held at the positions
from the original CPU. Each visit supplies the unshaken camera base
to isolate the effect. The managed block selects its own actions
and requests its effects without receiving any impact times.

1. `CompleteGameplaySpawns` runs before `AdvanceEntityControllers`.
   The block requests the effect inside that controller pass.
   `CrystalImpact` inherits `InitializeInCurrentUpdate == false`.
   At the end of the pass it is still pending. On the next visit
   `OnThink` advances the clock for the first time.
2. In the admission control the pending object is made live immediately
   after the controller pass. This adds two discrepancies per window,
   both on the request visits. The other 56 remain.
3. In the second control the newly activated actor runs `PreThink`
   and `DoFrame` once before sampling. Both `EffectCameraLeftTop`
   and `ObserveForegroundScroll` now match the original throughout
   both windows. `EventScroll` continues to report the base.

Both slot settings give the same results. Two further controls per
setting keep X at 4880 + 255/256 for ten visits. Holding there for
130 more produces no request. Advancing one subpixel at visit 11
causes requests on 59 and 109. The full test checks 2,420 managed
observations, including these controls.

## Repeat and extend

Use the same .NET 9 test build, X2 ROM and package as the
[approach control](b72-snail-passage.md#reproduction).

```sh
python -B tools/parity/test_x2_snail_impact.py -v
```

The comparison fixes the expected behavior of the named checkout.
For an engine change, check the first tick **once** before the
camera samples a new effect. Keep the two negative controls when
testing a new implementation. An already active effect receiving
a second request, a vertical impact, the shared enemy scanner,
an unscripted player and the final Windows image still need their
own checks. This test does not change the engine.

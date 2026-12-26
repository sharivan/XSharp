# X3 Stage Select arrival depends on the previous cursor

In 6 of 56 ordered transitions the second preview arrives one visit earlier than it does from zero fractions. On arrival the game snaps integer coordinates to the target and retains both fractional bytes. A later launch replaces just the integer coordinates. The two CX4 commands supply the same velocity for that cursor in both trials.

[CPU listing](../native-code/x3/x3-shared-03822d.md) · [Page 02](../native-cx4-programs/program.md#page-02) · [Page 09](../native-cx4-programs/program.md#page-09) · [All transitions](x3.json) · [Probe](../../../tools/parity/native_cx4_preview.py)

## From a cursor row to velocity

Use X3 USA. The cursor variable at `$0DCC` is nine times the row number. With D=`$0D98`, DBR 06 and 8-bit A and indices, `$03:827C` admits the same cursor only when the old +3E is at least 16. A changed cursor bypasses the wait. The tag comes from `$06:9C0C,X`. Rows 2 and 7 have tags 80 and FF hex and issue neither math command.

For an ordinary row, define dx and dy as target minus source in screen pixels. The target X is 208 for source X below 128 and 48 otherwise. Target Y is 112. Both calls use the installed service at `$7E:26A3`. Its page word is 02. The low 16-bit input components are signed even though the host writes zero to their high extension bytes.

1. At `$03:8315` command 15 takes (dx, dy) in R0 and R1. The two SXW instructions extend the words. `09:8E` sums the low halves of squares, `02:32` computes a fixed-point root and `02:1D` shifts it right 12. The response in R0 is the integer distance for every row.
2. At `$03:834B` command 0D takes (dx, −dy, 6 × distance) in R0 through R2. `09:00` forms the products and normalizes them using the repeated root. The host reads the low words of R3 and R4 at `$7F89` and `$7F8C`. The resulting (+1A, +1C) is (6 × dx, −6 × dy) for these eight inputs. Positive stored Y velocity means up.

| Cursor | Source | Target | Distance | VX / up in 1/256 px | Arrival | Fraction after snap |
| ---: | --- | --- | ---: | ---: | ---: | --- |
| 0 | (16, 112) | (208, 112) | 192 | 1152 / 0 | 48 | (0, 0) |
| 1 | (192, 136) | (48, 112) | 145 | -864 / 144 | 48 | (64, 96) |
| 3 | (80, 120) | (208, 112) | 128 | 768 / 48 | 48 | (0, 32) |
| 4 | (176, 96) | (48, 112) | 128 | -768 / -96 | 49 | (0, 32) |
| 5 | (224, 120) | (48, 112) | 176 | -1056 / 48 | 48 | (192, 32) |
| 6 | (40, 136) | (208, 112) | 169 | 1008 / 144 | 48 | (96, 96) |
| 8 | (240, 88) | (48, 112) | 193 | -1152 / -144 | 49 | (128, 48) |
| 9 | (48, 88) | (208, 112) | 161 | 960 / -144 | 49 | (64, 48) |

## Entry and arrival

Count visits to phase 04 from one after launch. Six visits decrement +3E without moving, including the visit that reaches zero. Then `$02:D78E` moves the preview before `$03:840F` checks the integer coordinates. The strict conditions are `abs(X − targetX) < 4` and `Y == 112`. At `$03:83D1` the routine replaces +05 and +08 with the targets, retains +04 and +07, sets +3A to 1002 hex and enters phase 06 with a six-visit hold.

On visit 48 the preview has moved 42 times. If the starting Y fraction is f, the residual at that point is `f − 4 × dy` subpixels. X is already inside its tolerance. A residual from 0 through 255 passes. Any other value in the tested range passes one visit later. For example, 96 plus 42 increments of 96/256 is 111.75. In contrast, 136 minus 42 increments of 144/256 is 112.375. Only the latter has integer Y=112.

| Cursor | Lower f | Visit | Next f | Visit |
| ---: | ---: | ---: | ---: | ---: |
| 1 | 159 | 48 | 160 | 49 |
| 3 | 223 | 48 | 224 | 49 |
| 4 | 63 | 49 | 64 | 48 |
| 5 | 223 | 48 | 224 | 49 |
| 6 | 159 | 48 | 160 | 49 |
| 8 | 95 | 49 | 96 | 48 |
| 9 | 95 | 49 | 96 | 48 |

## Ordered transitions

Start at `$03:822D` with D=`$1E58`, DBR 06, map-motion gate clear, phase zero and a selected cursor. The first launch occurs on dispatch 16. Change only the cursor byte immediately after arrival. The next dispatch returns to phase 02. Its successor admits the second cursor. This supplies a controlled cursor schedule and does not establish pad reachability.

The second flight takes 48 visits in 41 transitions and 49 in 15. The transitions that differ from a fresh start are 1→4, 1→8, 1→9, 6→4, 6→8, 6→9.

| Route | First arrival | Second launch | Initial fraction | Second arrival | Elapsed |
| --- | ---: | ---: | --- | ---: | ---: |
| 0→4 | 64 | 66 | (0, 0) | 115 | 49 |
| 1→4 | 64 | 66 | (64, 96) | 114 | 48 |
| 1→8 | 64 | 66 | (64, 96) | 114 | 48 |
| 1→9 | 64 | 66 | (64, 96) | 114 | 48 |
| 6→4 | 64 | 66 | (96, 96) | 114 | 48 |
| 6→8 | 64 | 66 | (96, 96) | 114 | 48 |
| 6→9 | 64 | 66 | (96, 96) | 114 | 48 |

## Scope and verification

The direct trajectories run phases 02 and 04 with no output routine. The paired routes run the complete dispatcher and slice counter. Four graphics and transfer calls are intercepted at `$7E:26A0`, `$7E:26A9`, `$04:D98B` and `$04:D8F3`. The two math calls run through the WRAM service and the HG51B word interpreter with the busy flag clear. Per-visit digests cover the visit, phase, both positions in subpixels, parameter, countdown and slice for paired routes. Direct digests put phase after both positions. The ordered calls are measured in controller visits and provide no GPU or full-scene comparison.

Compare the cursor, phase, snap and fractional bytes before changing menu animation. The existing XSharp stage exit rules alone do not demonstrate a matching preview.

Run `python -B tools/parity/native_cx4_preview.py` with the X3 USA image configured. For these calls the only data ROM lookup needed is the square-root term at `0x100+n`, computed as `isqrt(n << 40)` for positive n below 256. The two command paths reject every other lookup in this control. Pass `--cx4 PATH` for an independent repeat with the private device data. Add `--write` to regenerate.

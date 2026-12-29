# B194–195 · Doppler IV hatch and first boss admission

ENG-20261229-15, R47–48, X3 USA. The first missing stage object to check
is the type-zero hatch at (1911,2760). Its contact starts a vertical camera
move that can admit two enemies while their updates are locked. The
`$5E` placement, its first dispatch and publication of its owner are three
distinct events.

## Moving scans

`$00:DD75` builds the event buffer. On an upward move `$00:DE3A` scans
a strip 32 pixels above the new camera Y, with ten columns beginning at
X minus 32. These are the tested endpoints at camera X 1792. Each Y
interval is inclusive, with one-pixel misses on both sides.

| Index and address | Kind and ID/subtype | World X,Y | Camera Y | Compact record |
| --- | --- | --- | --- | --- |
| 17 · `$3C:FB6D` | 0 · `$06/82` | 1911,2760 | 2761–2792 | `$7E:FA57` |
| 21 · `$3C:FB8A` | 3 · `$02/05` | 1920,2624 | 2625–2656 | `$7E:FA6B` |
| 30 · `$3C:FBCA` | 3 · `$5E/00` | 1984,2576 | 2577–2608 | `$7E:FA98` |

At Y 2608, the upward scan admits `$5E` at X 1728 and 2047 and misses at
1727 and 2048. Holding both axes still skips admission. Moving directly
up to Y 2560 misses. There is a separate horizontal route at Y 2560
when X advances from 1727 to 1728. The adjacent steps on either side
miss. An existing `$7E:FA98=1` prevents a second allocation. Filling
all 15 enemy slots calls `$02:D8A7` and leaves the record available,
without the success path through `$00:DF75`.

## Controlled ascent

Use the real stage 13 foreground. Supply an upward camera step from Y
2793 to 2792, then a separate contact seed with camera (1792,2688),
requested and effective bounds (1792,1792,2688,3584), standard follow
parameters and no strip descriptor. X begins at (1911,2781), airborne
in action `$06:02`, VY +640 in Q8. Clear the submission queues and
`$1F38` each visit. Run `$00:D957` then `$00:DE3A`. The counts below
start at the first scene visit and depend on this seed.

| Visit | CPU observation |
| ---: | --- |
| 0 | `$01:DCC7` initializes item `$1518` in mode 2. With hatch box `$D515` and player box `$B404`, inclusive player origin offsets are X −18…+18 and Y −26…+28. Removing the player box rejects contact. |
| 1 | `$01:DD16` accepts contact. The item becomes `$04FF`, saves VY +512, posts `$98` at `$0A7B` and sets `$1F25–2A`. Stage `$0D` skips the opening map patch at `$01:DD66`. |
| 2 | Player action `$18`. `$01:DDB7` sets +192 and both requested vertical limits `$1E78/7E` to 2560. The camera remains at 2688 while the effective top starts moving. |
| 3–66 | `$01:DDCF` integrates upward by 0.75 pixel 64 times. Player Y moves from 2776.75 to 2728.75. Camera Y at visits 3,4,5,6 is 2686,2684,2681,2678, then falls by two per visit until 2560 at 65. |
| 17 and 41 | The moving scans allocate `$02/05` in `$0D18` at camera Y 2656, then `$5E` in `$0D58` at Y 2608. Both keep activity 1, mode zero and their original coordinates through visit 147. |
| 66 | The item sees camera equality on its next update, enters mode 8 and reaches `$01:DE12`. Supplying 2561 keeps mode 6. Player Y holds through the closing animation. |
| 148 | `$01:DE37 → $01:DFD5 → $04:BED1` writes the only foreground patch. Map words 1,2,3 at `$7E:3D8C/8E/90` cover X 1895,1911,1927 at Y 2760. The six gates clear, VY +512 is restored and `$9E` is pending. `$00:DCC0` reaches `$05:93D1` in this same pass. `$1F57=31`, `$1F5D` bit 3 is set and the boss advances to secondary 2. |
| 149 | X enters `$1E:02` with VY zero. Sigma sets its target X to 2000 and Y reference to 2720. |
| 152–153 | Support at `$0A03` bit 2 is visible at the end of 152. On 153 the hatch retires via `$01:DE76`. `$04:D200` posts `$80` and `$04:D261` overwrites it with `$E6` in the same pass. Sigma reaches secondary 4, tertiary 2. Clearing support holds both the hatch and Sigma in their waits. |
| 191–192 | Player X 1858 still waits. At X 1856, `$05:9487` publishes the actual owner `$0D58` in `$1F1F`. An isolated X 1857 also passes the signed comparison with `$0742`. |

The control omits travel between the seeds, strip transfers, interrupt
timing and device output. `$1FB2=1` suppresses the command transfer.
These are CPU visit counts. No numbered frame was supplied for the
report. For the instruction listings see the
[hatch](../native-code/x3/x3-pool-f49b-06.md) and
[Cap Sigma](../native-code/x3/x3-shared-0593d1.md) notes.

Run `python -B -m unittest -v test_x3_doppler_hatch` from `tools/parity`
with `XSHARP_TEST_ROM_X3` pointing to the verified private USA image.

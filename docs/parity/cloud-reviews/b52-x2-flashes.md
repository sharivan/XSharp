# B52 · X2 explosions in the second flash sequence

The eight stage bosses keep the blue replacement row through **all 32
visits** from task age 154 through 185. This includes three two-visit white
pulses in the test background word. Of 190,202 winning burst pixels across
these visits, 83,547 would become warmer if OBJ2 reverted to its ordinary
row. All other winning burst pixels and all 103,014 winning smoke
pixels use unchanged grays or white. The counts resolve overlap between
the two effect types only. Other actors and BG can still mask them.

## A check for the engine

For Crystal Snail at task age 154, sample OAM coordinate (128, 69).
Burst `$18D8` on pose 8 has physical slot 26 with CGRAM
index `$A1`. It beats burst `$18F8` on pose 6,
slot 30 with `$A2`. Reversing these two selects a
different index, but neither yields orange with the defeat row.
The [OAM upload](../native-code/x2/x2-service-7e2043.md) clears rotation,
so the lowest opaque slot wins here. Both entries have priority 2.

The [host row](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp/Engine/Graphics/X2DefeatPalette.cs#L59-L74) at
`79557df3a` matches all 15 opaque words. The
[burst](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp/Engine/Entities/Effects/BossDefeatExplosion.cs#L15-L25) and
[smoke](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp/Engine/Entities/Effects/BossDefeatSmoke.cs#L12-L23) classes
declare OBJ2 and selectors `$00` and `$FF`. The
[insertion rule](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp/Engine/Entities/Sprite.cs#L155-L185) places smoke in
group 0 and bursts in group 1. Within a group,
[submission order](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp/Engine/Entities/Sprite.X1ObjectOrder.cs#L37-L57)
can depend on assigned slots. Check those addresses in the live room.

There is an earlier difference in **when the row becomes available**.
The ROM copies the row at hold release. In the host, a standard X2
[owner](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp/Engine/HighwayLighting.cs#L207-L230) must be exploding and its
[palette tick](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp/Engine/Entities/Enemies/Bosses/Boss.cs#L435-L438)
is the explosion counter minus one. The
[override](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp/Engine/HighwayLighting.cs#L265-L303) requires a nonnegative
tick, a non-null source and original object palette 2. For airborne
[Flame Stag](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Bosses.X2/Controllers/FlameStagControl.cs#L658-L695),
requesting the explosion also waits for landing. This gives a concrete
interval to inspect for **existing** OBJ2 actors. The first observed
defeat burst in every fixture comes one visit after the post, so the early
difference alone does not explain orange during cyan. At the reported
frame, check the winning effect ID, source, owner and selected word before
changing the asset. No Windows render, same-queue host allocation or
screenshot match was measured.

## Measurements

Visits start at 1 after lethal contact. Posting worker `$20` defines task age 0. First
gives the first burst visit. The adjacent sample gives one changed
point on pose 5 as (x, y), WRAM owner, OAM slot and CGRAM index.
All other counts sum screen coordinates per visit across ages 154–185.
Burst and smoke count opaque winners. Cyan and white count the subset of
burst winners with changed indices at the corresponding background color.
Covered counts points where a burst hides a changed index from at least
one other burst. This can include points whose winner is also blue.

| Stage | Copy | Post | First | Opening sample | Burst | Cyan | White | Covered | Smoke |
|---|---:|---:|---:|---|---:|---:|---:|---:|---:|
| 01 Morph Moth | 62 | 63 | 64 | (121, 73) · `$1858` / 20 / `$A5` | 23560 | 9246 | 2011 | 5532 | 10161 |
| 02 Wire Sponge | 62 | 63 | 64 | (121, 73) · `$1838` / 17 / `$A5` | 23806 | 9408 | 2055 | 5532 | 13255 |
| 03 Bubble Crab | 61 | 62 | 63 | (121, 73) · `$1818` / 16 / `$A5` | 23806 | 7973 | 2221 | 6666 | 13267 |
| 04 Flame Stag | 61 | 89 | 90 | (121, 176) · `$1818` / 16 / `$A5` | 23806 | 7678 | 2179 | 6822 | 13270 |
| 05 Magna Centipede | 61 | 62 | 63 | (121, 73) · `$1898` / 16 / `$A5` | 23806 | 7973 | 2221 | 6666 | 13260 |
| 06 Crystal Snail | 61 | 62 | 63 | (123, 73) · `$1818` / 16 / `$A5` | 23806 | 7973 | 2221 | 6666 | 13267 |
| 07 Overdrive Ostrich | 61 | 62 | 63 | (121, 73) · `$1818` / 16 / `$A5` | 23806 | 7973 | 2221 | 6666 | 13267 |
| 08 Wheel Gator | 61 | 62 | 63 | (121, 73) · `$1818` / 16 / `$A5` | 23806 | 7973 | 2221 | 6666 | 13267 |

Each boss submitted 65 bursts and 208 smoke records over the 26 cyan
visits, plus 17 bursts and 48 smoke records over the six white visits.
Count a persisting actor once per submission. Across all eight scenes
51,216 points have a burst in front of another burst's
changed index. No smoke winner covers such an index in this window.
[Numeric results](b52-x2-flashes.json) include both classes, five
boundary samples and one contested coordinate per boss. In `contest`
the fields are age, x, y, then two groups of owner address, pose,
physical slot and CGRAM index. The winning group comes first.

The black test word at `$0302` reaches cyan at age 154 and starts
adding red at 186. White pulses occupy 162–163, 172–173 and 182–183.
For Crystal Snail the samples as age / background word / blue winners
are 153 / `$7FC0` / 482, 154 / `$7FE0` / 482, 162 / `$7FFF` / 412, 185 / `$7FE0` / 290, 186 / `$7FE1` / 436. These are palette buffer values before display.

## Native path

X2 USA, SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. Selected instructions show
headerless ROM offset, SNES bus PC, accumulator and index widths in
bits, and the role of the instruction. The direct page is the effect
record at initialization and zero on worker entry, DBR `$06`,
decimal clear. The last row is the ROM source of a WRAM routine.

```text
1540C7  2A:C0C7   8  8  LDY #$C8          Choose palette program $C8 when releasing the hold.
1540C9  2A:C0C9   8  8  JSL $018011       Copy 32 bytes into OBJ2 before posting the task.
0013A8  00:93A8   8  8  STZ $0058         Start worker $20 with status zero.
001424  00:9424   8  8  JSR $95FA         After status two, request three pulses.
00E695  01:E695   8  8  LDA $09E9         Burst reads the player attributes.
00E698  01:E698   8  8  AND #$30          Preserve the two priority bits.
00E69A  01:E69A   8  8  ORA #$04          Select OBJ2. N and Z are both clear.
00E69E  01:E69E   8  8  STZ $12           Burst queue selector at D+$12.
00EA44  01:EA44   8  8  LDA #$FF          Smoke chooses the high-bit selector.
00EA46  01:EA46   8  8  STA $12           Store it at D+$12.
005291  00:D291   8 16  JSR $D36D         Pack the first three queues, including smoke then bursts.
04004E  08:804E   8 16  STZ $2103         At $7E:204E, clear OAM rotation for upload.
```

The [hold release](../native-code/x2/x2-shared-2ac082.md) writes every
byte of `$0440–045F`. The [worker](../native-code/x2/x2-shared-0093a8.md)
and [pulse helper](../native-code/x2/x2-shared-0095fa.md) operate on
`$0300–03FF` and `$0480–04FF`. OBJ2 lies in the gap.
These are the changed BGR555 words, from `$05:B220` (file `$02B220`)
and `$05:B9A0` (file `$02B9A0`). In each case the low red component
starts above the high blue component and ends below it.

| CGRAM | Ordinary | Defeat |
|---|---|---|
| `$A2` | `$3B9F` | `$7FB3` |
| `$A3` | `$1EDE` | `$7B49` |
| `$A4` | `$325E` | `$7A8D` |
| `$A5` | `$1DDF` | `$7A27` |
| `$A6` | `$087F` | `$7C62` |

The [isolated pose study](b52-effect-indices.md) covers X2 and X3.
[X3 Sigma](x3-b52-sigma-flashes.md) has its own admissions and timing.
This experiment covers X2 stage bosses only. X1 was outside its scope.

## Reproduction and limits

- Use [the contact fixture](../../../tools/parity/test_x2_boss_victory.py)
  with 1 HP, the default shot, adult Morph Moth, Flame Stag at Y=560,
  a grounded player, `$09E9 = $62`, `$0A7A = $20` and a fixed camera.
  Seed the worker stack pointer at `$0056` with `$02DF`, OBJ2 with
  the ordinary row, and `$0302` with black.
  Clear the previous queues, admit the body through `$00:D211`, then
  from the post onward run the small pool at `$00:D008` and slot `$20`
  through `$00:810A` with a separate stack sharing WRAM. Resume on
  each visit through task age 186. Read status from `$0058`.
- At age 1 and 153–186, run the [packer](../native-code/x2/x2-service-00d25a.md)
  and CX4 on a copy of the state. Verify the physical records against
  an independent projection starting at OAM slot 16. Keep all submitted
  actors for numbering. Resolve opaque pixels only for small records
  `$1818–1D17` with ID/variant `$02/$05` and `$09/$80` at +10/+11
  decimal. They use groups `$08` and `$17` with attribute `$24`.
  Rebuild common resource 10 privately, reject missing tiles and
  check scanline limits for this effect subset.
- This controlled schedule omits other room actors, full scanline
  contention, live VRAM transfers, BG selection, color math and stalls.
  Counts are aggregate observations. No graphics or state files are saved.

Set `XSHARP_TEST_ROM_X2` to the private unheadered revision.
The optional `--check-host` also reads the pinned Git object and
checks its opaque words. Omit `--write` for a fresh comparison.

```sh
python -B tools/parity/native_x2_b52_flashes.py --write --check-host
python -B tools/parity/test_x2_b52_flashes.py -v
```

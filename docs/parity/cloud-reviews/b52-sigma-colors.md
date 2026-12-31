# B52 · Sigma's burst colors on the X3 USA display

**Both forms show blue bursts** in this controlled stage 13 route.
The analysis covers 1,256 physical displays with scheduled burst
submissions across the two defeats. There are 420,634 visible
points where the replacement row turns a red-dominant index
blue-dominant. Of these, 419,044 have a color unique in that
display's CGRAM. The result covers Sigma on the original core.
It does not classify the user's screenshot or the Windows renderer.

## From the actor to the screen

Use the early movement from [the Kaiser defeat](b195-kaiser-exit.md).
The first positive charge or pellet hit against each form changes
the boss HP from 32 to one at `$04:CF38`, after the damage lookup.
Frame numbers below count completed advances from the cold start.
Each scheduled burst callback is associated by master cycles with the
next command producer at `$03:8DAE`.

| Form | `$3F:E2D3` | `$3F:E21B` | `$00:96F6` | First–last `$01:F322` | Births | Displays with bursts |
| --- | ---: | ---: | ---: | --- | ---: | --- |
| Cap | 4741 | 4742 | 4742 | 4743–5328 | 43 | 4744–5371 |
| Kaiser | 6742 | 6743 | 6743 | 6744–7329 | 43 | 6745–7372 |

The ordinary row at `$0C:B0E0` (file `$0630E0`) and the
defeat row at `$0C:B760` (file `$063760`) differ at indices
2–6 and 12. The 15 nontransparent words of OBJ 2 first match
the alternate row on 4742 for Cap and 6743
for Kaiser. They return to the ordinary row on 5488
and 7439 respectively. These are physical CGRAM
observations, independent of when the copies update WRAM.

`$01:F322` observes the transition bit clear on Cap, set on
Kaiser. The player's priority stays two. Cap's burst attribute
has low bits `$24`, Kaiser's `$34`. Smoke keeps `$24`. The
difference is priority. All three still use OBJ 2. The
[isolated pose counts](x3-b52-sigma-flashes.md) show why smoke
does not contribute any changed points.

## The earlier missile impact is red

This is a separate `$02/05` effect before the 43 appointments.
On 6588 the last `$1358` missile command is at (1812,2695).
The shared state `$1F54` changes from 2 to 4. Its
[closing path](../native-code/x3/x3-pool-f8d8-2c.md)
requests the impact before taking another movement step.
At 6589, `$01:F322` runs on `$18B8`. The new record is at those
same coordinates. `$1F5D` is still eight and `$09E9` is `$62`.
The attribute is `$24`. When the transition byte becomes nine,
the already initialized burst retains that attribute.

The first visible submission is on 6591. At (20,119), slot 24
shows ordinary OBJ 2 index 5. Its first 208 changed-index points
split into 166 red-dominant points and 42 covered by high BG1.
The full 22-display interval ends on 6612, well before the
palette copy at 6742. It supplies at least **3,146**
red-dominant points. On every one of those samples, the displayed
RGB5 value uniquely identifies a changed index in the ordinary
row and no overlapping object outside this effect can select
that bank at this location. Mode 1 backgrounds cannot select
those object indices. The test also excludes color math.

For this earlier impact, matching full VRAM snapshots cover
10 of 22 displays. On the other 12 the count uses
only that conservative color and object-area test. No background
or tile reconstruction is inferred on the missing snapshots.
The principal blue-burst tables below have complete VRAM coverage.

The isolated CPU control gives `$18B8` with the first five effect
slots occupied. With no occupancy it gives `$1818`. With 40
occupied slots it still retires the missile without allocating
an effect. Forcing the transition bit at initialization selects
`$34` instead. These are occupancy controls. The display log
observes the chosen slot, not the availability of every earlier
record. At XSharp `8a7af9301`, `DopplerSigmaShot.OnThink`
calls `Kill()` when `body.Closing` is true. Check for the separate
ordinary-color impact before comparing the scheduled bursts.
That source path is unchanged at `78be450ea`. The separate
wall-shot revision at `97d851baa` was not part of a managed
replay. The source alone does not establish a rendered result.

## Overlap and the two flash groups

Age zero is the command following the task post. The first burst
appears on age one. Each form supplies consecutive ages 1–508 in
the displayed lists. A row without holds uses the first transfer
of each listed command. A row including holds additionally counts
every later screen retaining the same command. Equal totals are
printed once. The cyan group is ages 154–185 excluding the white
pairs at 162–163, 172–173 and 182–183. The off group covers
Kaiser's remaining bursts with BG2 already disabled. The first
of those displays holds age 488. The first new list with BG2 off
has age 489.

| Selection | Displays | Bursts | Smoke | Changed | Over budget | Earlier OBJ | BG1 high | BG2 high | Blue | Unique |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Cap first | 1 | 1 | 0 | 208 | 0 | 0 | 0 | 0 | 208 | 208 |
| Cap first incl. holds | 2 | 2 | 0 | 416 | 0 | 0 | 0 | 0 | 416 | 416 |
| Cap cyan | 26 | 44 | 208 | 8331 | 0 | 697 | 0 | 0 | 7634 | 7634 |
| Cap cyan incl. holds | 30 | 49 | 240 | 9501 | 0 | 797 | 0 | 0 | 8704 | 8704 |
| Cap white | 6 | 9 | 48 | 1855 | 0 | 285 | 0 | 0 | 1570 | 1570 |
| Cap all | 508 | 946 | 1984 | 186092 | 0 | 10172 | 3841 | 0 | 172079 | 171337 |
| Cap all incl. holds | 628 | 1134 | 2712 | 223786 | 0 | 13935 | 4151 | 0 | 205700 | 204571 |
| Kaiser first | 1 | 1 | 0 | 208 | 0 | 0 | 0 | 0 | 208 | 208 |
| Kaiser first incl. holds | 2 | 2 | 0 | 416 | 0 | 0 | 0 | 0 | 416 | 416 |
| Kaiser cyan | 26 | 44 | 208 | 8802 | 0 | 254 | 0 | 0 | 8548 | 8548 |
| Kaiser cyan incl. holds | 30 | 49 | 240 | 9972 | 0 | 284 | 0 | 0 | 9688 | 9688 |
| Kaiser white | 6 | 9 | 48 | 2032 | 0 | 115 | 0 | 0 | 1917 | 1917 |
| Kaiser all | 508 | 946 | 1984 | 190073 | 0 | 8938 | 0 | 0 | 181135 | 180839 |
| Kaiser all incl. holds | 628 | 1134 | 2712 | 227772 | 0 | 12838 | 0 | 0 | 214934 | 214473 |
| Kaiser off | 20 | 30 | 0 | 5626 | 0 | 0 | 0 | 0 | 5626 | 5626 |
| Kaiser off incl. holds | 41 | 63 | 0 | 11832 | 0 | 0 | 0 | 0 | 11832 | 11832 |

Burst and smoke totals count submitted records. For each display,
each point counts once at the first opaque burst tile in OAM order.
Only a changed index reaches the remaining columns. Over-budget
lines exceed 32 objects or 34 eight-pixel slivers. An earlier
opaque object excludes the point from the burst even when a
background later covers that object. The two BG columns require
the burst to be the first opaque OBJ. Blue means the burst survives
both tests and its recorded RGB5 matches the alternate CGRAM entry.
Unique is the subset whose color occurs only once in all 256
physical palette words.

| Including holds | Index 2 | Index 3 | Index 4 | Index 5 | Index 6 | Visible total |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Cap | 62870 | 42988 | 30118 | 39445 | 30279 | 205700 |
| Kaiser | 65849 | 44551 | 31259 | 41394 | 31881 | 214934 |

### Individually distinguishable points

The coordinates use the 256 × 224 screen. Indices are local to
OBJ 2. No image data is included.

| Group | Display | Producer | OAM slot | X | Y | Index |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Cap first | 4744 | 4743 | 24 | 209 | 151 | 5 |
| Cap cyan | 4962 | 4960 | 34 | 195 | 130 | 5 |
| Cap white | 4971 | 4969 | 34 | 195 | 133 | 4 |
| Kaiser first | 6745 | 6744 | 16 | 90 | 112 | 5 |
| Kaiser cyan | 6963 | 6961 | 26 | 83 | 112 | 5 |
| Kaiser white | 6972 | 6970 | 26 | 83 | 115 | 4 |
| Kaiser off | 7333 | 7331 | 16 | 78 | 95 | 3 |

### Selected instructions

A and X give widths in bits. D holds the boss record on the
defeat path and the allocated effect on the attribute path.
At the post, the A register retains the high byte from XBA.
Offsets assume headerless LoROM.

```asm
; Bus       File    A  X   Instruction
$04:E8C6  $0268C6  8  8   LDA $1F54         ; D=$1358. Read the encounter state before moving.
$04:E8C9  $0268C9  8  8   CMP #$04          ; State four takes the impact path.
$04:E8CD  $0268CD  8  8   JSL $04D6E0       ; Request the common impact at the current position.
$04:D6F3  $0256F3 16  8   LDA #$0508        ; Pass assembly eight and subtype five.
$04:D6B3  $0256B3  8 16   JSL $02D859       ; Request one small effect record.
$04:D6B7  $0256B7  8 16   BNE $04:D6DE      ; Skip initialization on pool exhaustion.
$04:D6BE  $0256BE  8 16   STA $000A,X       ; Write ID two to the allocated slot.
$04:E8D3  $0268D3  8  8   STA $01           ; Set the missile state to four even if allocation failed.
$3F:E2D3  $1FE2D3  8  8   LDY #$C8          ; Select the defeat colors one actor update before the post.
$3F:E2D5  $1FE2D5  8  8   JSL $01805B       ; Queue the selected row through the palette loader.
$3F:E21B  $1FE21B  8  8   JSL $0081AF       ; A=$96F6, X=$20. Install the independent task.
$01:F322  $00F322  8  8   LDA $1F5D         ; Read the transition byte at effect initialization.
$01:F325  $00F325  8  8   BIT #$01          ; Test bit zero. With an immediate operand only Z changes.
$01:F327  $00F327  8  8   BEQ $01:F32D      ; Take the player branch when the bit is clear.
$01:F329  $00F329  8  8   LDA #$34          ; Force priority 3, OBJ palette 2.
$01:F32D  $00F32D  8  8   LDA $09E9         ; Read the player attribute.
$01:F330  $00F330  8  8   AND #$30          ; Keep its priority bits.
$01:F332  $00F332  8  8   ORA #$04          ; Supply palette 2. Both branches use the same colors.
$01:F334  $00F334  8  8   STA $11           ; D identifies the live effect. Save its attribute.
$05:9E24  $029E24  8 16   LDX #$00A0        ; Kaiser only. Address the OBJ 2 destination.
$05:9E27  $029E27  8 16   LDY #$001C        ; Select the ordinary row.
$05:9E2A  $029E2A  8 16   JSL $01804A       ; Restore the row after the first wait.
```

## Boundaries and regeneration

The comparison uses the [live physical lists](b195-kaiser-display.md),
the OAM origin, both scroll latches, the main mask, Mode 1
priorities and the actual CGRAM row. A display without its own
VRAM snapshot may reuse another one only when the entire 64 KiB
domain has the same SHA-256. Every participating burst tile is
checked against the original common object page. Colors are
tested after clipping and before counting a witness. The
[compiled palette selectors](b195-kaiser-tint.md) separately check
the two backgrounds, the armor and both effect selectors. A
difference in hull tint does not establish orange burst pixels.
For X2 see [the independent flash control](b52-x2-flashes.md).
The X1 worker and other X3 bosses are outside this comparison.

From `tools/parity`, set `XSHARP_TEST_ROM_X3` to the pinned USA
image. Set `XSHARP_TEST_KAISER_CONTROLS` to the private parent of
the two early-route captures in `lift`. Use the same Xvfb,
BSNESv115+ and Lua setup as the exit report. Run

```sh
python -B linux_x3_sigma_colors.py --base "$XSHARP_TEST_KAISER_CONTROLS"
python -B -m unittest test_x3_sigma_colors
```

Add `--write` to the first command to regenerate. No movies,
images, game data or firmware are written to the repository.

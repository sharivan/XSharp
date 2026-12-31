# X2 USA · Fragment identity at the first small-slot visit

Two records with the same subtype can choose different animations.
For `$8E`, a `$2B` record reads group `$0B` and selector `$0A`.
A `$37` record reads group `$49` and selector `$18`. Both examples
occur in the selected paths. Preserve the type until the reads
complete, and save the original parameter before +$0B changes.

[Machine-readable evidence](x2.json) ·
[Generator](../../../tools/parity/native_x2_fragment_reads.py) ·
[Tests](../../../tools/parity/test_x2_fragment_reads.py) ·
[Full decoded consumer](../native-code/x2/x2-actor-hanged-reploid.md#01f068)

## Scope of the evidence

The [approved X2 revision](../native-code/README.md) has SHA-1
`637079014421563283cded6aeaa0604597b2e33c`. Six existing test methods exercise the opening
wounded actor, Ostrich, the reunion, Violen, Beetron and the intro
sequence. The seventh path extends the [Refleczer slot test](../../../tools/parity/test_x2_banks01_03.py)
at `2F:F6C1` / file `17F6C1` through all six fresh children.
It uses the real request sequence `C0 C0 BF BF 84 83`, six available
slots and a controlled seed. Only the requested children advance
to animation selection. The normal stage scheduler is outside this
last control.

Across those routes, **229 complete sets of four reads**
reach 39 distinct descriptors covering 156 bytes.
The bank-$06 ranges are individual four-byte receipts. The project
union can already contain some of those bytes. No intervening ranges,
maximum table sizes or gameplay frequencies follow from the sample.
In particular the last observed `$37` read at `06:EE37` precedes the
horizontal velocity words at `06:EE38`.

| ID | Index | SNES | ROM | Resource | Group | Selector | +$12 | Visits |
| --- | --- | --- | --- | --- | --- | --- | --- | ---: |
| `2B` | `00` | `06:EB38` | `036B38` | `04` | `06` | `05` | `02` | 4 |
| `2B` | `01` | `06:EB3C` | `036B3C` | `04` | `06` | `06` | `02` | 4 |
| `2B` | `02` | `06:EB40` | `036B40` | `04` | `06` | `07` | `02` | 2 |
| `2B` | `0B` | `06:EB64` | `036B64` | `07` | `0B` | `06` | `02` | 1 |
| `2B` | `0C` | `06:EB68` | `036B68` | `07` | `0B` | `07` | `02` | 1 |
| `2B` | `0D` | `06:EB6C` | `036B6C` | `07` | `0B` | `08` | `02` | 1 |
| `2B` | `0E` | `06:EB70` | `036B70` | `07` | `0B` | `0A` | `02` | 1 |
| `2B` | `0F` | `06:EB74` | `036B74` | `07` | `0B` | `0B` | `02` | 1 |
| `2B` | `10` | `06:EB78` | `036B78` | `07` | `0B` | `0C` | `02` | 1 |
| `2B` | `11` | `06:EB7C` | `036B7C` | `07` | `0B` | `0D` | `02` | 1 |
| `2B` | `12` | `06:EB80` | `036B80` | `07` | `0B` | `0D` | `02` | 1 |
| `2B` | `1A` | `06:EBA0` | `036BA0` | `26` | `27` | `01` | `00` | 1 |
| `2B` | `20` | `06:EBB8` | `036BB8` | `23` | `22` | `05` | `00` | 10 |
| `2B` | `21` | `06:EBBC` | `036BBC` | `23` | `22` | `06` | `00` | 6 |
| `2B` | `22` | `06:EBC0` | `036BC0` | `23` | `22` | `07` | `00` | 1 |
| `2B` | `23` | `06:EBC4` | `036BC4` | `23` | `22` | `08` | `00` | 1 |
| `2B` | `24` | `06:EBC8` | `036BC8` | `23` | `22` | `09` | `00` | 1 |
| `2B` | `44` | `06:EC48` | `036C48` | `3F` | `32` | `11` | `02` | 1 |
| `2B` | `45` | `06:EC4C` | `036C4C` | `3F` | `32` | `12` | `00` | 1 |
| `2B` | `46` | `06:EC50` | `036C50` | `3F` | `32` | `13` | `02` | 1 |
| `2B` | `47` | `06:EC54` | `036C54` | `3F` | `32` | `14` | `00` | 1 |
| `2B` | `48` | `06:EC58` | `036C58` | `3F` | `32` | `15` | `00` | 1 |
| `2B` | `4A` | `06:EC60` | `036C60` | `3F` | `32` | `17` | `00` | 1 |
| `2B` | `4B` | `06:EC64` | `036C64` | `3F` | `32` | `18` | `00` | 1 |
| `37` | `03` | `06:ED40` | `036D40` | `74` | `73` | `06` | `04` | 1 |
| `37` | `04` | `06:ED44` | `036D44` | `74` | `73` | `07` | `04` | 1 |
| `37` | `0E` | `06:ED6C` | `036D6C` | `4D` | `49` | `18` | `00` | 6 |
| `37` | `0F` | `06:ED70` | `036D70` | `4D` | `49` | `19` | `00` | 9 |
| `37` | `1D` | `06:EDA8` | `036DA8` | `4E` | `72` | `1A` | `00` | 155 |
| `37` | `37` | `06:EE10` | `036E10` | `39` | `3A` | `12` | `00` | 1 |
| `37` | `38` | `06:EE14` | `036E14` | `39` | `3A` | `13` | `00` | 1 |
| `37` | `39` | `06:EE18` | `036E18` | `39` | `3A` | `14` | `00` | 1 |
| `37` | `3A` | `06:EE1C` | `036E1C` | `39` | `3A` | `15` | `00` | 1 |
| `37` | `3B` | `06:EE20` | `036E20` | `39` | `3A` | `16` | `00` | 1 |
| `37` | `3C` | `06:EE24` | `036E24` | `39` | `3A` | `17` | `00` | 1 |
| `37` | `3D` | `06:EE28` | `036E28` | `39` | `3A` | `18` | `00` | 1 |
| `37` | `3E` | `06:EE2C` | `036E2C` | `39` | `3A` | `19` | `00` | 1 |
| `37` | `3F` | `06:EE30` | `036E30` | `74` | `73` | `08` | `04` | 2 |
| `37` | `40` | `06:EE34` | `036E34` | `74` | `73` | `09` | `04` | 2 |

IDs, masked indices, addresses and fields are hexadecimal. Visits
are decimal. Each row of `routes` is [ID, slot, original parameter,
descriptor bus address, complete visits], in decimal. Visits are
counted only after matching the four ROM operands in CPU order.

## Consumer and ownership

On entry to `01:F068` / file `00F068`, D is one of the 40 small
slots at `$1818 + 32n`. DBR is $06, M8 and X8. Only the first
visit with +$01 zero is counted. The initializer increments it.
A nonzero phase jumps to flight at `01:F0F1`. The following lines
summarize the [disassembly](../native-code/x2/x2-actor-hanged-reploid.md#01f06f).
Each line shows its own instruction boundary.

```asm
01:F073  16/8   LDA #$EB38       ; $2B uses 06:EB38 / 036B38.
01:F07C  16/8   LDA #$ED34       ; Only $37 overrides it, file 036D34.
01:F07F  16/8   STA $0E          ; Slot-local pointer. DBR supplies the bank.
01:F085  16/16  AND #$007F       ; ASL twice and TAY. Ignore the next byte.
01:F090   8/16  LDA ($0E),Y      ; Offset 0 after clearing B. TAX indexes WRAM.
01:F0AE   8/16  LDA ($0E),Y      ; Offset 3 to +$12.
01:F0B4   8/16  LDA ($0E),Y      ; Offset 1 to +$16. Clear +$10.
01:F0BC  16/16  BIT $0A          ; N comes from the high bit of +$0B.
01:F0E8   8/16  STA $0B          ; Replace subtype with (D - $1818) & $20.
01:F0EB   8/16  LDA ($0E),Y      ; Offset 2 in A low for the animation service.
01:F0ED   8/16  JML $08C690      ; No new return address. Target file 044690.
```

The first byte indexes `$7F8200` for +$18. When `+$11 & $0E`
is zero, +$11 keeps bits 4–6 and merges the low nibble read from
`$7F8300` with the same index. Otherwise the original attribute
survives. Operand reads use X16 even when the index is small.
At the animation boundary D, DBR and S still match entry, Y equals
four times the masked index plus two and the CPU is in M8/X16.

## Prepared motion versus a fresh draw

A set high bit triggers two calls to `08:CB42` / file `044B42`.
Each new state at $09D6 supplies its own even offset `state & 14`.
Horizontal and upward words come from `06:EE38` and `06:EE48`.
The word at +$1E becomes $0030. A clear bit preserves all three
incoming words, including the high byte of the acceleration word.

The [opening producer](../native-code/x2/x2-pool-f653-14.md#2afa12)
at `2A:FA12` / file `157A12` already draws twice. Its horizontal
word includes $0500. For an initial $F268, the helper leaves
[seed, VX, upward VY, acceleration] at `85C4 0700 0580 0030`.
Each of $1A and $20–24 preserves these values. Setting bit 7 in
a copy selects the same descriptor and replaces the words with
`B308 0080 0380 0030` including two additional draws. This high-bit
case is a controlled change. It does not establish a recorded event.

The 624 isolated comparisons use two consecutive
slots, both high-bit states, attribute $F1 or $FA and two seeds
for every observed descriptor. The budget in intrinsic master
clocks through the JML, excluding the animation service, is
1,200 for $2B plus 18 for the alternative $37 directory, 140 for
attribute fallback and 1,176 for the two draws and velocity setup.
The clock uses the low program banks with no refresh, DMA or IRQ.
The twelve separate prepared-motion checks are excluded from that count.

## XSharp boundaries and reproduction

In [X2DebrisMotion](https://github.com/sharivan/XSharp/blob/78be450ea58391343df487a277d8339b13e9d38e/XSharp.Enemies.X2/X2DebrisMotion.cs)
`InitializeIntro` includes the producer's two draws and bias.
Counting two more at the first actor call changes the shared state.
The generic `Initialize` treats $8B–92 as Cannon Driver and reads
the first directory. A path passing $37/$8E to that method by
subtype alone would select $0A instead of $18. This is a limit
of that entry point. The study does not establish that a live
Ostrich caller uses it. See [Violen](../native-violen-particles/README.md)
and [Beetron](../native-beetron/README.md) for separate actor checks.

Set `XSHARP_TEST_ROM_X2` to the approved private file. Run in
`tools/parity`. The first command rechecks source digests, ROM
receipts and controls from the saved visit counts. Replay also
runs all seven paths. Use `--write` to regenerate after a replay.

```sh
python -B native_x2_fragment_reads.py
python -B -m unittest test_x2_fragment_reads
python -B native_x2_fragment_reads.py --replay
python -B native_x2_fragment_reads.py --write
```

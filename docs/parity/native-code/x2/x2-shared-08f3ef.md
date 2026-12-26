# X2 — Overdrive Ostrich scale parameters and three-part Cx4 publication

Entry `$08:F3EF` at file offset `$0473EF` in the unheadered image. X2 USA. D selects type 3 ID $35 and DBR=$06. Decimal clear. Role 2 enters through $08:F3EB after each anticipation or in-window jump step. Its preceding $08:CA5C call submits the pose, including a repeated pose. This continuation writes eight three-byte parameters through DBR $06, calls the relocated $7E:2680 procedure with A=3, X=1, Y=0, copies the current result and appends a queue group only after part 2. The room-opening fixture counts 52 calls on t90–141. The 17 complete triples queue on t92,95,…,140. The final part 0 on t141 has no following group in this role.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $35 at D | +$33 | 2 | Role 2 scale. Both triplets receive the same word. | `08:F428`, `08:F430` |
| Type 3 ID $35 at D | +$3E | 1 | Part 0, 1, 2, then reset. | `08:F44B`, `08:F45E`, `08:F466`, `08:F468`, `08:F46E` |
| Cx4 window | $06:7F80 | 3 | Zero. | `08:F3F4`, `08:F3F9` |
| Cx4 window | $06:7F83 | 3 | Constant 20. | `08:F3FE`, `08:F401`, `08:F404` |
| Cx4 window | $06:7F86 | 3 | Constant 36. | `08:F409`, `08:F40C`, `08:F40F` |
| Cx4 window | $06:7F89 | 3 | Constant 40. | `08:F414`, `08:F417`, `08:F41A` |
| Cx4 window | $06:7F8C | 3 | Constant 72. | `08:F41F`, `08:F422`, `08:F425` |
| Cx4 window | $06:7F8F | 3 | First scale copy. | `08:F42A`, `08:F432`, `08:F438` |
| Cx4 window | $06:7F92 | 3 | Second scale copy. | `08:F42D`, `08:F435`, `08:F43B` |
| Cx4 window | $06:7F95 | 3 | Part-dependent parameter $001800, $001818 or $001830. | `08:F440`, `08:F443`, `08:F448`, `08:F450` |
| Low WRAM | $00A4 | 1 | Queue cursor advanced by 72 bytes on a completed triple. | `08:F472` |
| Low WRAM | $1F38 | 1 | Queued work increases by 45 units. | `08:F472` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:F45A` | `80 26 7E` | encoded | `7E:2680` | `08:F459` | Invoke the relocated procedure with A=3, X=1, Y=0 after the pose upload. |
| `08:F463` | `9B E3 08` | encoded | `08:E39B` | `08:F462` | The records at $06:B1E0, $06:B1E8 and $06:B1F0 move 480 bytes each from $00:6000, $61E0 and $63C0 to $7F:C040, $C220 and $C400. |
| `08:F473` | `03 E3 08` | encoded | `08:E303` | `08:F472` | Append nine 160-byte records, source increasing by $00A0 from $7F:C040 and destination increasing by $0100 from $7000. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:CF60` | `034F60` | `08:F44D` | 3 | 1 | 1 | 3 | Low byte of the final Cx4 parameter for the three parts. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:F3EF

Write parameters, run program 3 and queue each completed triple

```asm
; Source    M   X   Instruction       Interpretation
08:F3EF   8   8   REP #$20          ; Widen A for the first two bytes. X stays 8.
08:F3F1  16   8   LDA #$0000
08:F3F4  16   8   STA $7F80         ; Begin the zero triplet in the Cx4 window. These absolute addresses use DBR $06.
08:F3F7  16   8   SEP #$20
08:F3F9   8   8   STZ $7F82         ; Complete the first triplet with byte A restored.
08:F3FC   8   8   LDA #$14
08:F3FE   8   8   STA $7F83         ; Second triplet $000014.
08:F401   8   8   STZ $7F84
08:F404   8   8   STZ $7F85
08:F407   8   8   LDA #$24
08:F409   8   8   STA $7F86         ; Third triplet $000024.
08:F40C   8   8   STZ $7F87
08:F40F   8   8   STZ $7F88
08:F412   8   8   LDA #$28
08:F414   8   8   STA $7F89         ; Fourth triplet $000028.
08:F417   8   8   STZ $7F8A
08:F41A   8   8   STZ $7F8B
08:F41D   8   8   LDA #$48
08:F41F   8   8   STA $7F8C         ; Fifth triplet $000048.
08:F422   8   8   STZ $7F8D
08:F425   8   8   STZ $7F8E
08:F428   8   8   LDA $33           ; Read the low scale byte.
08:F42A   8   8   STA $7F8F         ; Start two equal positive triplets.
08:F42D   8   8   STA $7F92
08:F430   8   8   LDA $34           ; Read the high scale byte.
08:F432   8   8   STA $7F90
08:F435   8   8   STA $7F93         ; Complete the second middle byte.
08:F438   8   8   STZ $7F91         ; Clear both extensions.
08:F43B   8   8   STZ $7F94
08:F43E   8   8   LDA #$00
08:F440   8   8   STA $7F95         ; Initialize the variable triplet before replacing its low byte.
08:F443   8   8   STZ $7F97
08:F446   8   8   LDA #$18
08:F448   8   8   STA $7F96         ; Keep the middle byte at $18.
08:F44B   8   8   LDX $3E           ; Index by part 0, 1 or 2.
08:F44D   8   8   LDA $CF60,X       ; Read $00, $18 or $30 from $06:CF60.
08:F450   8   8   STA $7F95         ; Write the variable low byte last.
08:F453   8   8   LDA #$03
08:F455   8   8   LDX #$01
08:F457   8   8   LDY #$00
08:F459   8   8   JSL $7E2680       ; Invoke the relocated procedure with A=3, X=1, Y=0 after the pose upload.
08:F45D   8   8   CLC
08:F45E   8   8   LDA $3E
08:F460   8   8   ADC #$08          ; Part plus 8 gives movement selectors 8, 9 and 10.
08:F462   8   8   JSL $08E39B       ; The records at $06:B1E0, $06:B1E8 and $06:B1F0 move 480 bytes each from $00:6000, $61E0 and $63C0 to $7F:C040, $C220 and $C400.
08:F466   8   8   INC $3E           ; Count only after the copy.
08:F468   8   8   LDA $3E
08:F46A   8   8   CMP #$03
08:F46C   8   8   BNE $08:F476      ; A partial group returns here without publishing.
08:F46E   8   8   STZ $3E           ; Reset the part before queueing.
08:F470   8   8   LDX #$18          ; Byte offset $18 selects the template at $06:B168.
08:F472   8   8   JSL $08E303       ; Append nine 160-byte records, source increasing by $00A0 from $7F:C040 and destination increasing by $0100 from $7000.
08:F476   8   8   RTS               ; Return with M8 X8, D and DBR restored.
```

## Sources

- `docs/parity/native-code/x2/x2-overdrive-ostrich.md`
- `docs/parity/native-code/x2/x2-shared-08e9e9.md`
- `docs/parity/native-code/x2/x2-actor-tiranos.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-07.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/bosses/review/X2-OverdriveOstrich.md`
- `XSharp.Bosses.X2/OverdriveOstrich.cs`
- `XSharp.Bosses.X2/Controllers/OverdriveOstrichControl.cs`
- `XSharp.Tests/X2OverdriveOstrichControlTests.cs`
- `docs/parity/native-code/x2/x2-shared-08ca5c.md`
- `docs/parity/native-code/x2/x2-pool-f653-24.md`
- `docs/parity/native-code/x2/x2-service-00d98d.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `XSharp.Bosses.X2/Controllers/OverdriveRunnerControl.cs`
- `XSharp.Tests/X2OverdriveRunnerControlTests.cs`
- `XSharp.Bosses.X2/OverdriveAtlas.cs`
- `tools/parity/test_x2_boss_victory.py`
- `docs/parity/native-code/x2/x2-service-07bdc6.md`
- `docs/parity/native-code/x2/x2-service-00d25a.md`
- `docs/parity/native-code/x2/x2-shared-03b364.md`
- `tools/parity/test_x2_bank08_ostrich_runner.py`

## Open questions

- The CPU probe runs the original loader at $00:CE41 and the relocated code from $00:CCF2. Device-ready reads use $7F5E=0. Synthetic identifiers in the three output windows verify the source selection, all 480 byte writes per part and each of nine descriptors after the last part. Starting queue cursor 8 and workload 2 end at 80 and 47. No transformed device data, VRAM transfer timing or pixels are inferred.
- OverdriveRunnerControl.Scale advances each jump visit and OverdriveAtlas.RunnerIndex maps image 3 to seven discrete scale ranges. The CPU presents the scale separately on each of three successive visits before queueing. A single displayed pose cannot establish whether these partial updates match in the rendered scene.

# X1 — Stage Select rectangle rows appended to the VRAM queue

X1 USA v1.0, $80:8BE4 at headerless file offset $000BE4. Eleven long calls supply a byte displacement in Y. A bank-$86 directory points at a seven-byte rectangle record. Width and height are in words and rows. One eight-byte descriptor is appended for each row, with source advancing by twice the width and VRAM destination advancing by 32 words. The producer publishes the byte end once, after the loop. The reviewed requests are six by six or twelve by twelve. The existing $80:8332 display pass issues the transfers later.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Stage Select D = $1E48 | +$03 | 1 | Page value 0, 2 or 4. | `80:C24B`, `80:C257`, `80:C0F8` |
| Stage Select D = $1E48 | +$04 | 1 | Column 0..3. | `80:BDDC`, `80:C100` |
| Stage Select D = $1E48 | +$07 | 1 | Row 0..3. | `80:BDD8`, `80:C0F1` |
| Stage Select D = $1E48 | +$14 | 1 | Previous page survives the producer's scratch writes. | `80:C24D` |
| Stage Select D = $1E48 | +$1E | 1 | Fortress latch for setup and navigation. | `80:BDC5`, `80:C10C` |
| Low WRAM | $0010 | 2 | Bank-local pointer to the rectangle header. | `80:8BEE`, `80:8BF2`, `80:8BF8`, `80:8BFE`, `80:8C06` |
| Low WRAM | $0014 | 2 | Width and height, then zero-extended row length in bytes. | `80:8BF4`, `80:8C0C`, `80:8C0E`, `80:8C10`, `80:8C14` |
| Low WRAM | $0018 | 2 | Current VRAM destination in words. | `80:8BFA`, `80:8C19`, `80:8C3C` |
| Low WRAM | $001C | 3 | Source position in bytes, with no carry into its bank. | `80:8C00`, `80:8C08`, `80:8C1E`, `80:8C2A`, `80:8C43` |
| Low WRAM | $00A3 | 1 | Next queue offset. Six rows consume $30 bytes and twelve consume $60. | `80:8C0A`, `80:8C48`, `80:8332`, `80:8373` |
| Low WRAM | $1F90 | 1 | Progress bit 6 substitutes the cell request in both caller paths. | `80:BDE7`, `80:C115` |
| Low WRAM | $0500 + X | 8 | Control, word destination, word byte count, source low word and bank, in that order. | `80:8C27`, `80:8C1B`, `80:8C16`, `80:8C20`, `80:8C2C` |
| DBR $86 | $9AB4 | 40 | First twenty directory words. Entries seven and eight alias $9B25. Only eight was seen among the reviewed selectors for this pair. | `80:8BEB` |
| DBR $86 | $9AF4 | 133 | Nineteen distinct seven-byte records. Width, height, word destination, 24-bit source. | `80:8BF2`, `80:8BF8`, `80:8BFE`, `80:8C06` |
| DBR $86 | $9BD7 | 48 | Three row-major grids of request IDs, one per even page. | `80:BDDF`, `80:C103` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:BDA2` | `E4 8B 80` | encoded | `80:8BE4` | `80:BDA1` | Append rectangle rows. |
| `80:BDA8` | `E4 8B 80` | encoded | `80:8BE4` | `80:BDA7` | Append rectangle rows. |
| `80:BDB1` | `E4 8B 80` | encoded | `80:8BE4` | `80:BDB0` | Append rectangle rows. |
| `80:BDD2` | `E4 8B 80` | encoded | `80:8BE4` | `80:BDD1` | Append rectangle rows. |
| `80:BDF4` | `E4 8B 80` | encoded | `80:8BE4` | `80:BDF3` | Append rectangle rows. |
| `80:C023` | `E4 8B 80` | encoded | `80:8BE4` | `80:C022` | Append rectangle rows. |
| `80:C074` | `E4 8B 80` | encoded | `80:8BE4` | `80:C073` | Append rectangle rows. |
| `80:C0AF` | `E4 8B 80` | encoded | `80:8BE4` | `80:C0AE` | Append rectangle rows. |
| `80:C122` | `E4 8B 80` | encoded | `80:8BE4` | `80:C121` | Append rectangle rows. |
| `80:C253` | `E4 8B 80` | encoded | `80:8BE4` | `80:C252` | Append rectangle rows. |
| `80:C25C` | `E4 8B 80` | encoded | `80:8BE4` | `80:C25B` | Append rectangle rows. |
| `80:BDAC` | `00 81` | `80` | `80:8100` | `80:BDAB` | Scheduling boundary. |
| `80:BDD6` | `00 81` | `80` | `80:8100` | `80:BDD5` | Scheduling boundary. |
| `80:C01E` | `00 81` | `80` | `80:8100` | `80:C01D` | Scheduling boundary. |
| `80:C06F` | `00 81` | `80` | `80:8100` | `80:C06E` | Scheduling boundary. |
| `80:C0AA` | `00 81` | `80` | `80:8100` | `80:C0A9` | Scheduling boundary. |
| `80:BDE0` | `D7 9B` | `86` | `86:9BD7` | `80:BDDF` | Request ID grid. |
| `80:C104` | `D7 9B` | `86` | `86:9BD7` | `80:C103` | Request ID grid. |
| `86:9AB4` | `F4 9A` | `86` | `86:9AF4` | `80:8BEB` | ID $00, 6 by 6 words at VRAM $5044. |
| `86:9AF8` | `98 DE AC` | encoded | `AC:DE98` | `80:8BFE` | First source byte for rectangle at VRAM $5044. |
| `86:9AB6` | `FB 9A` | `86` | `86:9AFB` | `80:8BEB` | ID $01, 6 by 6 words at VRAM $5044. |
| `86:9AFF` | `50 DE AC` | encoded | `AC:DE50` | `80:8BFE` | First source byte for rectangle at VRAM $5044. |
| `86:9AB8` | `02 9B` | `86` | `86:9B02` | `80:8BEB` | ID $02, 6 by 6 words at VRAM $5056. |
| `86:9B06` | `08 DE AC` | encoded | `AC:DE08` | `80:8BFE` | First source byte for rectangle at VRAM $5056. |
| `86:9ABA` | `09 9B` | `86` | `86:9B09` | `80:8BEB` | ID $03, 6 by 6 words at VRAM $5056. |
| `86:9B0D` | `C0 DD AC` | encoded | `AC:DDC0` | `80:8BFE` | First source byte for rectangle at VRAM $5056. |
| `86:9ABC` | `10 9B` | `86` | `86:9B10` | `80:8BEB` | ID $04, 6 by 6 words at VRAM $5284. |
| `86:9B14` | `28 DF AC` | encoded | `AC:DF28` | `80:8BFE` | First source byte for rectangle at VRAM $5284. |
| `86:9ABE` | `17 9B` | `86` | `86:9B17` | `80:8BEB` | ID $05, 6 by 6 words at VRAM $5284. |
| `86:9B1B` | `E0 DE AC` | encoded | `AC:DEE0` | `80:8BFE` | First source byte for rectangle at VRAM $5284. |
| `86:9AC0` | `1E 9B` | `86` | `86:9B1E` | `80:8BEB` | ID $06, 6 by 6 words at VRAM $5296. |
| `86:9B22` | `90 E9 AC` | encoded | `AC:E990` | `80:8BFE` | First source byte for rectangle at VRAM $5296. |
| `86:9AC2` | `25 9B` | `86` | `86:9B25` | `80:8BEB` | ID $07, 12 by 12 words at VRAM $590A. |
| `86:9AC4` | `25 9B` | `86` | `86:9B25` | `80:8BEB` | ID $08, 12 by 12 words at VRAM $590A. |
| `86:9B29` | `A0 DC AC` | encoded | `AC:DCA0` | `80:8BFE` | First source byte for rectangle at VRAM $590A. |
| `86:9AC6` | `2C 9B` | `86` | `86:9B2C` | `80:8BEB` | ID $09, 12 by 12 words at VRAM $590A. |
| `86:9B30` | `70 DF AC` | encoded | `AC:DF70` | `80:8BFE` | First source byte for rectangle at VRAM $590A. |
| `86:9AC8` | `33 9B` | `86` | `86:9B33` | `80:8BEB` | ID $0A, 12 by 12 words at VRAM $590A. |
| `86:9B37` | `90 E0 AC` | encoded | `AC:E090` | `80:8BFE` | First source byte for rectangle at VRAM $590A. |
| `86:9ACA` | `3A 9B` | `86` | `86:9B3A` | `80:8BEB` | ID $0B, 12 by 12 words at VRAM $590A. |
| `86:9B3E` | `50 E7 AC` | encoded | `AC:E750` | `80:8BFE` | First source byte for rectangle at VRAM $590A. |
| `86:9ACC` | `41 9B` | `86` | `86:9B41` | `80:8BEB` | ID $0C, 12 by 12 words at VRAM $590A. |
| `86:9B45` | `B0 E1 AC` | encoded | `AC:E1B0` | `80:8BFE` | First source byte for rectangle at VRAM $590A. |
| `86:9ACE` | `48 9B` | `86` | `86:9B48` | `80:8BEB` | ID $0D, 12 by 12 words at VRAM $590A. |
| `86:9B4C` | `D0 E2 AC` | encoded | `AC:E2D0` | `80:8BFE` | First source byte for rectangle at VRAM $590A. |
| `86:9AD0` | `4F 9B` | `86` | `86:9B4F` | `80:8BEB` | ID $0E, 12 by 12 words at VRAM $590A. |
| `86:9B53` | `F0 E3 AC` | encoded | `AC:E3F0` | `80:8BFE` | First source byte for rectangle at VRAM $590A. |
| `86:9AD2` | `56 9B` | `86` | `86:9B56` | `80:8BEB` | ID $0F, 12 by 12 words at VRAM $590A. |
| `86:9B5A` | `10 E5 AC` | encoded | `AC:E510` | `80:8BFE` | First source byte for rectangle at VRAM $590A. |
| `86:9AD4` | `5D 9B` | `86` | `86:9B5D` | `80:8BEB` | ID $10, 12 by 12 words at VRAM $590A. |
| `86:9B61` | `30 E6 AC` | encoded | `AC:E630` | `80:8BFE` | First source byte for rectangle at VRAM $590A. |
| `86:9AD6` | `64 9B` | `86` | `86:9B64` | `80:8BEB` | ID $11, 12 by 12 words at VRAM $590A. |
| `86:9B68` | `70 E8 AC` | encoded | `AC:E870` | `80:8BFE` | First source byte for rectangle at VRAM $590A. |
| `86:9AD8` | `6B 9B` | `86` | `86:9B6B` | `80:8BEB` | ID $12, 12 by 12 words at VRAM $590A. |
| `86:9B6F` | `D8 E9 AC` | encoded | `AC:E9D8` | `80:8BFE` | First source byte for rectangle at VRAM $590A. |
| `86:9ADA` | `72 9B` | `86` | `86:9B72` | `80:8BEB` | ID $13, 12 by 12 words at VRAM $590A. |
| `86:9B76` | `F8 EA AC` | encoded | `AC:EAF8` | `80:8BFE` | First source byte for rectangle at VRAM $590A. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:BCD1

Stage Select dispatch. D = $1E48, normal DBR $86, M8/X8.

```asm
; Source    M   X   Instruction       Interpretation
80:BCD1   8   8   PHD
80:BCD2   8   8   PEA $1E48
80:BCD5   8   8   PLD               ; Install the selector record as D.
80:BCD6   8   8   LDA $04
80:BCD8   8   8   STA $22           ; Preserve column and row for later comparison.
80:BCDA   8   8   LDA $07
80:BCDC   8   8   STA $24
80:BCDE   8   8   LDX $01
80:BCE0   8   8   JSR ($BCEF,X)     ; The setup and navigation paths below use the same direct page.
```

### 80:BD9F

Opening page indicators. See x1-shared-80c2ff for the separate HDMA list construction.

```asm
; Source    M   X   Instruction       Interpretation
80:BD9F   8   8   LDY #$00
80:BDA1   8   8   JSL $808BE4       ; Row directory displacement zero, six descriptors.
80:BDA5   8   8   LDY #$06
80:BDA7   8   8   JSL $808BE4       ; Displacement six, six additional descriptors before any explicit yield.
80:BDAB   8   8   JSR $8100         ; Allow a display pass between groups.
80:BDAE   8   8   LDY #$0A
80:BDB0   8   8   JSL $808BE4       ; Displacement $0A adds the third six-row rectangle.
```

### 80:BDC5

Optional fortress request and initial cell.

```asm
; Source    M   X   Instruction       Interpretation
80:BDC5   8   8   LDA $1E
80:BDC7   8   8   BEQ $80:BDD8      ; A zero latch skips the six-row fortress update.
80:BDC9   8   8   LDY #$0A
80:BDCB   8   8   JSL $828011
80:BDCF   8   8   LDY #$0C
80:BDD1   8   8   JSL $808BE4       ; Displacement $0C for the fortress indicator.
80:BDD5   8   8   JSR $8100         ; Yield before composing the large cell request.
80:BDD8   8   8   LDA $07
80:BDDA   8   8   ASL A
80:BDDB   8   8   ASL A
80:BDDC   8   8   ADC $04           ; For rows 0..3, the second ASL cleared C. Add the column.
80:BDDE   8   8   TAX
80:BDDF   8   8   LDA $9BD7,X       ; Read the page-zero request ID at row * 4 + column.
80:BDE2   8   8   CMP #$0F
80:BDE4   8   8   BNE $80:BDF1      ; Only ID $0F can change with progress.
80:BDE6   8   8   TAX
80:BDE7   8   8   LDA $1F90
80:BDEA   8   8   ASL A
80:BDEB   8   8   ASL A             ; Weapon high byte bit 6 becomes C.
80:BDEC   8   8   TXA
80:BDED   8   8   BCC $80:BDF1
80:BDEF   8   8   LDA #$13          ; Select ID $13 on that completed path.
80:BDF1   8   8   ASL A             ; Double the ID to obtain a byte displacement.
80:BDF2   8   8   TAY
80:BDF3   8   8   JSL $808BE4       ; Unlike navigation, setup does not first reject a zero ID in this block.
```

### 80:C24A

Change page, preserving the old page in selector +$14. The producer uses global $14 on a different direct page.

```asm
; Source    M   X   Instruction       Interpretation
80:C24A   8   8   PHA               ; Save incoming page 0, 2 or 4.
80:C24B   8   8   LDA $03
80:C24D   8   8   STA $14           ; Remember outgoing page.
80:C24F   8   8   INC A
80:C250   8   8   ASL A             ; Y = 2 * (outgoing page + 1).
80:C251   8   8   TAY
80:C252   8   8   JSL $808BE4       ; Append six rows for the old page.
80:C256   8   8   PLA
80:C257   8   8   STA $03           ; Install the incoming page after restoring A.
80:C259   8   8   ASL A
80:C25A   8   8   TAY
80:C25B   8   8   JSL $808BE4       ; Y = 2 * incoming page. Append another six rows.
80:C25F   8   8   STZ $16           ; Reset the separate transition byte.
80:C261   8   8   RTS
```

### 80:C01D

Page zero, displacement $14.

```asm
; Source    M   X   Instruction       Interpretation
80:C01D   8   8   JSR $8100         ; Yield after the paired page requests.
80:C020   8   8   LDY #$14
80:C022   8   8   JSL $808BE4       ; Append twelve rows for the selected page.
```

### 80:C06E

Page two, displacement $10.

```asm
; Source    M   X   Instruction       Interpretation
80:C06E   8   8   JSR $8100         ; Yield after the paired page requests.
80:C071   8   8   LDY #$10
80:C073   8   8   JSL $808BE4       ; Append twelve rows for the selected page.
```

### 80:C0A9

Page four, displacement $12.

```asm
; Source    M   X   Instruction       Interpretation
80:C0A9   8   8   JSR $8100         ; Yield after the paired page requests.
80:C0AC   8   8   LDY #$12
80:C0AE   8   8   JSL $808BE4       ; Append twelve rows for the selected page.
```

### 80:C0F1

Navigation refresh. Page numbers are even, providing three 16-cell regions.

```asm
; Source    M   X   Instruction       Interpretation
80:C0F1   8   8   LDA $07
80:C0F3   8   8   ASL A
80:C0F4   8   8   ASL A
80:C0F5   8   8   STA $0000         ; Save row * 4.
80:C0F8   8   8   LDA $03
80:C0FA   8   8   ASL A
80:C0FB   8   8   ASL A
80:C0FC   8   8   ASL A
80:C0FD   8   8   ADC $0000
80:C100   8   8   ADC $04           ; For legal inputs the three shifts and previous addition leave C clear. Add column to page * 8 + row * 4.
80:C102   8   8   TAX
80:C103   8   8   LDA $9BD7,X       ; Page two gives all zeroes. Page four has eight entries for ID nine.
80:C106   8   8   BEQ $80:C13B      ; Skip zero requests.
80:C108   8   8   CMP #$12
80:C10A   8   8   BNE $80:C110
80:C10C   8   8   LDX $1E
80:C10E   8   8   BEQ $80:C13B      ; Skip ID $12 if the fortress is locked.
80:C110   8   8   CMP #$0F
80:C112   8   8   BNE $80:C11F
80:C114   8   8   TAX
80:C115   8   8   LDA $1F90
80:C118   8   8   ASL A
80:C119   8   8   ASL A             ; As in setup, substitute ID $13 for $0F on progress bit 6.
80:C11A   8   8   TXA
80:C11B   8   8   BCC $80:C11F
80:C11D   8   8   LDA #$13
80:C11F   8   8   ASL A
80:C120   8   8   TAY
80:C121   8   8   JSL $808BE4       ; Call with twice the resulting ID in Y.
```

### 80:8BE4

Rectangle producer. Requires X8, an even selector in Y, DBR $86 and binary arithmetic. No valid-path dependence on incoming A, X value or arithmetic flags.

```asm
; Source    M   X   Instruction       Interpretation
80:8BE4   8   8   PHD               ; Save the selector record address.
80:8BE5   8   8   PEA $0000
80:8BE8   8   8   PLD               ; Install D zero for global scratch and the transfer cursor.
80:8BE9   8   8   REP #$20
80:8BEB  16   8   LDA $9AB4,Y       ; Read a little-endian bank-local pointer. Y is already a byte offset.
80:8BEE  16   8   STA $10
80:8BF0  16   8   LDY #$00          ; Reset Y to zero and walk the seven-byte header.
80:8BF2  16   8   LDA ($10),Y
80:8BF4  16   8   STA $14           ; Low byte width, high byte height.
80:8BF6  16   8   INY
80:8BF7  16   8   INY
80:8BF8  16   8   LDA ($10),Y
80:8BFA  16   8   STA $18           ; VRAM starting word.
80:8BFC  16   8   INY
80:8BFD  16   8   INY
80:8BFE  16   8   LDA ($10),Y
80:8C00  16   8   STA $1C           ; Source low word.
80:8C02  16   8   SEP #$20
80:8C04   8   8   INY
80:8C05   8   8   INY
80:8C06   8   8   LDA ($10),Y
80:8C08   8   8   STA $1E           ; Source bank, unchanged across rows.
80:8C0A   8   8   LDX $A3           ; X is the exclusive byte end of the current list.
80:8C0C   8   8   LDY $15           ; Height into byte Y. This is a do-while loop. Invalid zero would iterate 256 times.
80:8C0E   8   8   STZ $15           ; Force the transfer-length high byte to zero.
80:8C10   8   8   ASL $14           ; Double width in one byte. Widths here are six or twelve, so length is 12 or 24 bytes.
80:8C12   8   8   REP #$20
80:8C14  16   8   LDA $14
80:8C16  16   8   STA $0503,X       ; Write byte count first.
80:8C19  16   8   LDA $18
80:8C1B  16   8   STA $0501,X       ; Destination VRAM word.
80:8C1E  16   8   LDA $1C
80:8C20  16   8   STA $0505,X       ; Source address word.
80:8C23  16   8   SEP #$20
80:8C25   8   8   LDA #$80
80:8C27   8   8   STA $0500,X       ; VMAIN $80 selects increment after the high port.
80:8C2A   8   8   LDA $1E
80:8C2C   8   8   STA $0507,X       ; Complete the descriptor with the source bank.
80:8C2F   8   8   TXA
80:8C30   8   8   CLC
80:8C31   8   8   ADC #$08          ; Advance X by eight modulo 256, without checking available space.
80:8C33   8   8   TAX
80:8C34   8   8   REP #$20
80:8C36  16   8   LDA $18
80:8C38  16   8   CLC
80:8C39  16   8   ADC #$0020        ; Stride $20 VRAM words per row.
80:8C3C  16   8   STA $18
80:8C3E  16   8   LDA $14
80:8C40  16   8   CLC
80:8C41  16   8   ADC $1C           ; Advance only the source low word by the row byte count. C/V on exit come from the last addition.
80:8C43  16   8   STA $1C
80:8C45  16   8   DEY
80:8C46  16   8   BNE $80:8C12      ; Continue until Y reaches zero.
80:8C48  16   8   STX $A3           ; Publish the final byte offset only after all rows are written.
80:8C4A  16   8   SEP #$20
80:8C4C   8   8   PLD               ; Restore selector D. PLD sets N/Z from D, both clear for $1E48.
80:8C4D   8   8   RTL               ; M8/X8, X = published cursor, Y = 0, B:A = source low word after the final advance, DBR unchanged.
```

### 80:8332

NMI consumer under D zero. Full pass is in x1-service-8082c8.

```asm
; Source    M   X   Instruction       Interpretation
80:8332   8   8   LDA $A3
80:8334   8   8   BEQ $80:8378      ; A cursor wrapped exactly to zero makes even a newly populated list appear empty.
```

### 80:8369

Descriptor completion in the consumer.

```asm
; Source    M   X   Instruction       Interpretation
80:8369   8   8   TXA
80:836A   8   8   ADC #$08          ; Advance by eight from the descriptor's starting position.
80:836C   8   8   BCS $80:836C      ; Carry would spin here. The producer and consumer both rely on a reachable aligned end.
80:836E   8   8   TAX
80:836F   8   8   CPX $A3           ; Stop at the published exclusive end.
80:8371   8   8   BNE $80:8342
80:8373   8   8   STZ $A3           ; Clear the consumed end.
80:8375   8   8   STZ $1F25
```

## Sources

- `docs/parity/native-code/x1/x1-shared-80c2ff.md`
- `docs/parity/native-code/x1/x1-shared-80c18d.md`
- `docs/parity/native-code/x1/x1-shared-818000.md`
- `docs/parity/native-code/x1/x1-service-8082c8.md`
- `docs/parity/native-code/x1/x1-stage-route.md`
- `XSharp/Engine/Games/GameManager.cs`
- `XSharpShared/Engine/Menus/NativePauseMenuVideo.cs`
- `XSharp.Tests/NativeStageExitTests.cs`
- `tools/parity/test_x1_shared_services.py`

## Open questions

- Regression case. Change from page two to page four. Before the next yield, verify the outgoing and incoming six-row descriptors, old page retained at $1E5C and cursor advanced by $60. A separate twelve-row request starting at $A0 wraps to zero. Measure queue occupancy before attributing such overflow to gameplay.
- GameManager.StageSelectionLevelId routes to an authored level. NativePauseMenuVideo keeps queued and front menu views separate. Neither reviewed API alone establishes the eleven X1 Stage Select request sites, the alias at $9B25 or ordering relative to the HDMA lists.
- The descriptor contract and NMI register writes can be checked without reading or publishing graphics payloads. Verify timing against actual NMI admission and queue competition. The unreferenced alias at index seven and out-of-range selectors are outside the observed caller set.

# X1 — Pause HP packet, short end cell and reserve redraw order

X1 USA v1.0, $80:CC56 at headerless file offset $004C56. Both pause opening and a healing tick append an inline request to VRAM word $5B0B. For an ordinary even capacity of 16 through 32, let q be the integer quotient of capacity by four. The request occupies 2q + 8 bytes including its header. It always starts with one cap and q four-point cells. The last word is a flipped cap at capacities divisible by four or a separate short cell at the other even capacities. A full-health reserve drain skips only this HP packet.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1F9A | 1 | HP capacity. Bit one selects the short end cell. | `80:C752`, `80:C75F`, `80:CC6A`, `80:CC6D` |
| Low WRAM | $0BCF | 1 | HP in the low seven bits. The display producer leaves it intact. | `80:C74D`, `80:C762`, `80:CC77`, `80:CC7E`, `80:CC90` |
| Low WRAM | $0000 | 2 | Remainder at $00, short-end flag at $01. The reserve path later reuses $00 for energy. | `80:CC71`, `80:CC7C`, `80:CCDF`, `80:CD18`, `80:CD6B` |
| Low WRAM | $0002 | 2 | Full-width cell count q. | `80:CC75`, `80:CC87`, `80:CCA5` |
| Low WRAM | $0004 | 2 | Full cell loop counter, later the reserve cell word. | `80:CC85`, `80:CCC4`, `80:CCCE`, `80:CD5F`, `80:CD7C` |
| Low WRAM | $0006 | 2 | Adjusted empty cell count, later the reserve destination. | `80:CC8C`, `80:CC9B`, `80:CD00`, `80:CD65`, `80:CD86` |
| Low WRAM | $0008 | 2 | Remaining bytes after the first cap, including the last word. | `80:CCA9`, `80:CCD0`, `80:CCE3`, `80:CCF0`, `80:CD02` |
| Low WRAM | $000A | 1 | Unadjusted q minus f. | `80:CC8E`, `80:CD14` |
| Low WRAM | $00A4 | 1 | Byte cursor into the inline queue. | `80:CC9D`, `80:CD26`, `80:CD8E`, `80:CDB3` |
| Low WRAM | $0600 | 256 | Mode, word destination, byte length then inline payload. No local space check. | `80:CCA2`, `80:CCAD`, `80:CCB5`, `80:CCBF`, `80:CD21`, `80:CD94`, `80:CD9A` |
| Low WRAM | $1F83 | 4 | Packed reserves. Drain the absolute slot obtained from the cursor. | `80:C74A`, `80:C76A`, `80:C770` |
| D = $1EC8 | +$10 | 1 | Four-visit countdown. | `80:C739`, `80:C73F` |
| D = $1EC8 | +$11 | 1 | Healing increment latched during activation. | `80:C758` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:C602` | `2C CD` | `80` | `80:CD2C` | `80:C601` | Reserve prefix. |
| `80:C60E` | `00 81` | `80` | `80:8100` | `80:C60D` | Wait. |
| `80:C611` | `56 CC` | `80` | `80:CC56` | `80:C610` | Opening HP. |
| `80:C767` | `56 CC` | `80` | `80:CC56` | `80:C766` | Updated HP. |
| `80:C76E` | `3D CD` | `80` | `80:CD3D` | `80:C76D` | Reserve halves. |
| `80:C778` | `B7 CD` | `80` | `80:CDB7` | `80:C777` | Compaction. |
| `80:C77B` | `2C CD` | `80` | `80:CD2C` | `80:C77A` | Redraw prefix. |
| `80:CD69` | `8E CD` | `80` | `80:CD8E` | `80:CD68` | Upper pair. |
| `80:CD8A` | `8E CD` | `80` | `80:CD8E` | `80:CD89` | Lower pair. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:A105` | `032105` | `80:CD62` | 4 | 2 | 2 | 8 | Four upper meter word addresses. The lower halves use the same entries plus $20. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:C601

Opening caller. D zero, DBR $86 and M8/X8.

```asm
; Source    M   X   Instruction       Interpretation
80:C601   8   8   JSR $CD2C         ; Prepare the owned reserve prefix.
80:C604   8   8   JSR $CA96
80:C607   8   8   JSR $CB2F
80:C60A   8   8   JSR $CC21
80:C60D   8   8   JSR $8100         ; The scheduler can drain earlier requests here.
80:C610   8   8   JSR $CC56         ; Then queue HP.
```

### 80:C739

Healing boundary from x1-sub-tanks. D = $1EC8, M8/X8.

```asm
; Source    M   X   Instruction       Interpretation
80:C739   8   8   DEC $10
80:C73B   8   8   BNE $80:C785      ; No redraw or drain between four-visit ticks.
80:C73D   8   8   LDA #$04
80:C73F   8   8   STA $10
80:C741   8   8   LDA #$0C
80:C743   8   8   JSL $8088CD
80:C747   8   8   LDA $0A
80:C749   8   8   SEC
80:C74A   8   8   SBC #$0A          ; Cursor minus ten selects the draining slot.
80:C74C   8   8   TAX
80:C74D   8   8   LDA $0BCF
80:C750   8   8   AND #$7F
80:C752   8   8   CMP $1F9A
80:C755   8   8   BEQ $80:C76A      ; At capacity bypass the HP store and redraw only.
80:C757   8   8   CLC
80:C758   8   8   ADC $11           ; Add the previously latched gain.
80:C75A   8   8   CMP $1F9A
80:C75D   8   8   BCC $80:C762      ; Clamp before storing.
80:C75F   8   8   LDA $1F9A
80:C762   8   8   STA $0BCF
80:C765   8   8   PHX               ; Protect the reserve index. The producer returns the inline cursor in X.
80:C766   8   8   JSR $CC56         ; Insert HP ahead of the reserve packets.
80:C769   8   8   PLX
```

### 80:C76A

The rest of the existing reserve tick.

```asm
; Source    M   X   Instruction       Interpretation
80:C76A   8   8   DEC $1F83,X       ; Debit even if already at capacity.
80:C76D   8   8   JSR $CD3D         ; Append both meter halves.
80:C770   8   8   LDA $1F83,X
80:C773   8   8   AND #$0F
80:C775   8   8   BNE $80:C785      ; Only an empty low nibble triggers compaction and the further prefix redraw.
80:C777   8   8   JSR $CDB7
80:C77A   8   8   JSR $CD2C
80:C77D   8   8   STZ $02
80:C77F   8   8   LDA $0BDB
80:C782   8   8   LSR A
80:C783   8   8   STA $0A           ; Restore the equipped cursor.
80:C785   8   8   RTS
```

### 80:CC56

The producer saves P and D and forces both registers to bytes. Absolute accesses use DBR $86. Binary arithmetic is required.

```asm
; Source    M   X   Instruction       Interpretation
80:CC56   8   8   PHP
80:CC57   8   8   SEP #$30
80:CC59   8   8   PHD
80:CC5A   8   8   PEA $0000
80:CC5D   8   8   PLD               ; Scratch always starts at page zero.
80:CC5E   8   8   STZ $01           ; Clear the end-cell flag and zero-extend the later counters.
80:CC60   8   8   STZ $03
80:CC62   8   8   STZ $05
80:CC64   8   8   STZ $06
80:CC66   8   8   STZ $07
80:CC68   8   8   STZ $09
80:CC6A   8   8   LDA $1F9A
80:CC6D   8   8   BIT #$02          ; Capacity bit one requests a short final cell.
80:CC6F   8   8   BEQ $80:CC73
80:CC71   8   8   INC $01
80:CC73   8   8   LSR A
80:CC74   8   8   LSR A
80:CC75   8   8   STA $02           ; q = floor(capacity / 4).
80:CC77   8   8   LDA $0BCF
80:CC7A   8   8   AND #$03
80:CC7C   8   8   STA $00           ; Health remainder modulo four.
80:CC7E   8   8   LDA $0BCF
80:CC81   8   8   AND #$7F          ; Ignore the refresh bit for the full-cell count.
80:CC83   8   8   LSR A
80:CC84   8   8   LSR A
80:CC85   8   8   STA $04           ; Store f = floor(masked HP / 4).
80:CC87   8   8   LDA $02
80:CC89   8   8   SEC
80:CC8A   8   8   SBC $04           ; Unsigned q minus f. There is no local health clamp.
80:CC8C   8   8   STA $06
80:CC8E   8   8   STA $0A           ; Preserve that original gap for the end cell.
80:CC90   8   8   LDA $0BCF
80:CC93   8   8   AND #$03
80:CC95   8   8   BEQ $80:CC9D
80:CC97   8   8   LDA $06
80:CC99   8   8   BEQ $80:CC9D
80:CC9B   8   8   DEC $06           ; If a partial main cell fits, reserve it by subtracting one from the empty count.
```

### 80:CC9D

Header, left cap and full cells.

```asm
; Source    M   X   Instruction       Interpretation
80:CC9D   8   8   LDX $00A4         ; Start at the published queue end.
80:CCA0   8   8   LDA #$80
80:CCA2   8   8   STA $0600,X       ; VMAIN $80.
80:CCA5   8   8   LDA $02
80:CCA7   8   8   INC A
80:CCA8   8   8   ASL A
80:CCA9   8   8   STA $08           ; After the first cap, room for 2q + 2 data bytes.
80:CCAB   8   8   INC A
80:CCAC   8   8   INC A
80:CCAD   8   8   STA $0603,X       ; Header gives the full payload length 2q + 4.
80:CCB0   8   8   REP #$20
80:CCB2  16   8   LDA #$5B0B
80:CCB5  16   8   STA $0601,X       ; Word destination $5B0B.
80:CCB8  16   8   INX
80:CCB9  16   8   INX
80:CCBA  16   8   INX
80:CCBB  16   8   INX
80:CCBC  16   8   LDA #$0882
80:CCBF  16   8   STA $0600,X       ; Left cap $0882.
80:CCC2  16   8   INX
80:CCC3  16   8   INX
80:CCC4  16   8   LDA $04
80:CCC6  16   8   BEQ $80:CCD8      ; Exit the loop after f writes.
80:CCC8  16   8   LDA #$0887
80:CCCB  16   8   STA $0600,X       ; Each full segment represents four HP.
80:CCCE  16   8   DEC $04
80:CCD0  16   8   DEC $08
80:CCD2  16   8   DEC $08           ; Spend two remaining payload bytes per word.
80:CCD4  16   8   INX
80:CCD5  16   8   INX
80:CCD6  16   8   BRA $80:CCC4
```

### 80:CCD8

Partial segment test.

```asm
; Source    M   X   Instruction       Interpretation
80:CCD8  16   8   LDA $00
80:CCDA  16   8   AND #$0003        ; Discard the flag in the high byte.
80:CCDD  16   8   BEQ $80:CCF6      ; Zero remainder means no partial.
80:CCDF  16   8   LDY $01
80:CCE1  16   8   BEQ $80:CCE9
80:CCE3  16   8   LDY $08
80:CCE5  16   8   CPY #$02
80:CCE7  16   8   BEQ $80:CD0A      ; With a short end cell and only two bytes left, leave the remainder for that end cell.
80:CCE9  16   8   CLC
80:CCEA  16   8   ADC #$0883        ; Partial tile is $0883 plus the remainder.
80:CCED  16   8   STA $0600,X
80:CCF0  16   8   DEC $08
80:CCF2  16   8   DEC $08           ; Charge two bytes.
80:CCF4  16   8   INX
80:CCF5  16   8   INX
```

### 80:CCF6

Empty loop.

```asm
; Source    M   X   Instruction       Interpretation
80:CCF6  16   8   LDA $06
80:CCF8  16   8   BEQ $80:CD0A      ; Stop at zero.
80:CCFA  16   8   LDA #$0883
80:CCFD  16   8   STA $0600,X       ; $0883 represents zero HP.
80:CD00  16   8   DEC $06
80:CD02  16   8   DEC $08
80:CD04  16   8   DEC $08
80:CD06  16   8   INX
80:CD07  16   8   INX
80:CD08  16   8   BRA $80:CCF6      ; Continue until the adjusted empty count is exhausted.
```

### 80:CD0A

Final cell and publication.

```asm
; Source    M   X   Instruction       Interpretation
80:CD0A  16   8   LDA #$4882
80:CD0D  16   8   LDY $01
80:CD0F  16   8   BEQ $80:CD21      ; Standard right cap $4882 when bit one was clear.
80:CD11  16   8   LDA #$0000
80:CD14  16   8   LDY $0A
80:CD16  16   8   BNE $80:CD1D      ; If any full-cell space was originally unfilled, leave the short end empty.
80:CD18  16   8   LDA $00
80:CD1A  16   8   AND #$0003        ; Otherwise use the low two HP bits for that cell.
80:CD1D  16   8   CLC
80:CD1E  16   8   ADC #$0899        ; Add to $0899.
80:CD21  16   8   STA $0600,X       ; Append the last word.
80:CD24  16   8   INX
80:CD25  16   8   INX
80:CD26  16   8   STX $00A4         ; Publish X once, immediately past the last word, modulo 256.
80:CD29  16   8   PLD               ; Restore the caller's direct page.
80:CD2A  16   8   PLP               ; Restore P including original status flags and widths.
```

### 80:CD2B

Caller return.

```asm
; Source    M   X   Instruction       Interpretation
80:CD2B   8   8   RTS               ; Both reviewed callers use M8/X8. B:A still contains the final word. X is the new cursor. Y is scratch.
```

### 80:CD50

Complete the missing arithmetic in x1-sub-tanks. The preceding code has clamped the tank low nibble to 14 and doubled X.

```asm
; Source    M   X   Instruction       Interpretation
80:CD50   8   8   SEC
80:CD51   8   8   SBC #$06          ; Upper half = max(energy minus six, zero).
80:CD53   8   8   BCS $80:CD57
80:CD55   8   8   LDA #$00
80:CD57   8   8   REP #$21
80:CD59  16   8   AND #$00FF
80:CD5C  16   8   ADC #$1889        ; Upper base $1889.
80:CD5F  16   8   STA $0004
80:CD62  16   8   LDA $A105,X       ; Word destination for this slot.
80:CD65  16   8   STA $0006
80:CD68  16   8   JSR $CD8E         ; Call with word A. The helper returns with byte A.
```

### 80:CD6B

Lower half.

```asm
; Source    M   X   Instruction       Interpretation
80:CD6B   8   8   LDA $0000
80:CD6E   8   8   CMP #$07
80:CD70   8   8   BCC $80:CD74      ; Cap the low nibble at six.
80:CD72   8   8   LDA #$06
80:CD74   8   8   REP #$21
80:CD76  16   8   AND #$00FF
80:CD79  16   8   ADC #$1892        ; Lower base $1892.
80:CD7C  16   8   STA $0004
80:CD7F  16   8   LDA $A105,X
80:CD82  16   8   CLC
80:CD83  16   8   ADC #$0020        ; Advance one 32-word row.
80:CD86  16   8   STA $0006
80:CD89  16   8   JSR $CD8E         ; Append the second packet. The existing epilogue restores X.
```

### 80:CD8E

Shared reserve packet helper. M16/X8 to M8/X8.

```asm
; Source    M   X   Instruction       Interpretation
80:CD8E  16   8   LDY $00A4         ; Use Y so the doubled slot index in X survives.
80:CD91  16   8   LDA $0004
80:CD94  16   8   STA $0604,Y       ; First word.
80:CD97  16   8   ORA #$4000        ; Set horizontal flip on its neighbor.
80:CD9A  16   8   STA $0606,Y
80:CD9D  16   8   LDA $0006
80:CDA0  16   8   STA $0601,Y       ; Destination word.
80:CDA3  16   8   SEP #$20
80:CDA5   8   8   LDA #$04
80:CDA7   8   8   STA $0603,Y       ; Four data bytes.
80:CDAA   8   8   LDA #$80
80:CDAC   8   8   STA $0600,Y
80:CDAF   8   8   TYA
80:CDB0   8   8   CLC
80:CDB1   8   8   ADC #$08
80:CDB3   8   8   STA $00A4         ; Publish eight more bytes.
80:CDB6   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-pause-open.md`
- `docs/parity/native-code/x1/x1-sub-tanks.md`
- `docs/parity/native-code/x1/x1-life-cycle.md`
- `docs/parity/native-code/x1/x1-service-8082c8.md`
- `tools/parity/native_notes/x3-shared-00d521.json`
- `XSharpShared/Engine/Menus/X1PauseMenuRaster.cs`
- `XSharp/Engine/NativePauseMenu.cs`
- `XSharp.Tests/X1PauseMenuTests.cs`
- `docs/native-pause-menus.md`
- `tools/parity/test_x1_bank80_services.py`

## Open questions

- Regression case. Check every integer HP from zero through each even capacity 16..32 with the refresh bit clear and set. At capacity 18 the last word is $0899, $089A or $089B for health 16, 17 or 18. Test a fourth-visit reserve tick both at and below capacity, including the order of the two subsequent meter packets.
- X1PauseMenuRaster.Draw uses the same segment and cap formulas on the validated domain. BaseEngine.GetNativePauseView floors capacity to an even value and clamps HP. The native producer trusts its inputs. At the synthetic odd pair 17/17 it writes an extra partial word beyond the declared length. The intermediate heart capacity in x1-life-cycle does not itself prove pause admission at that time.
- X3 $00:D521 also uses a short end but targets $5953 and uses absolute accesses. This X1 routine changes D and targets $5B0B. Avoid transferring its scratch offsets to X2 or X3. Confirm live queue occupancy and the first frame displaying a newly healed point.

# X2 — Actor $6D writes paired Cx4 rows and requests a transfer to VRAM word $1000

Entry `$04:CB8E` at file offset `$024B8E` in the unheadered image. The long calls from $02:D526 and $02:D536 use byte registers, DBR $06 and D at the large actor. The writer replaces two fixed eight-byte rows at $1E28, sets the VRAM destination and adds sixteen to the pending byte count. It neither appends at that count nor submits the command itself. The nonempty branch left open in x2-service-00d25a processes one row per Cx4 program 8 call, switches back to program 2 and increments $1F67. The subsequent frame transfer at $7E:2388 reads that flag. The independent camera-relative check at $04:CBE8 follows publication. A rejected position skips the offset writes without canceling the rows.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor $6D D | +$01 | 2 | Lifetime followed by local action, both even word-table offsets. | `02:D4B4`, `02:D52C`, `02:D52E`, `02:D531`, `02:D5F2` |
| Actor $6D D | +$05 | 2 | Integer X for the independent margin check. | `04:CBF1`, `04:CC0F` |
| Actor $6D D | +$08 | 2 | Integer Y for the same check. | `04:CC03`, `04:CC20` |
| Actor $6D D | +$33 | 6 | Three word phases. Both rows receive only the high bytes. The second advances first, then the first. The reviewed phases leave the third at zero. | `02:D4D3`, `02:D608`, `02:D617`, `04:CB8E`, `04:CB96`, `04:CB9E` |
| Actor $6D D | +$39 | 3 | Accumulator whose middle and high bytes feed offsets four and five. | `02:D4DF`, `02:D4E3`, `02:D589`, `04:CBA6`, `04:CBAE` |
| Actor $6D D | +$3C | 2 | Initial 128-visit word count, then a byte counter for three 48-visit holds. | `02:D58E`, `02:D596`, `02:D59D`, `02:D5AC`, `02:D5BC`, `02:D5CA` |
| Low WRAM | $1E28 | 8 | First row. Directory offset $10, five actor bytes, $10 and $0D. | `04:CBC0`, `04:CB90`, `04:CBB8`, `04:CBC7`, `08:E49A`, `08:E4AA` |
| Low WRAM | $1E30 | 8 | Second row. Offset $0C, the same five actor bytes and $10, then $CC. | `04:CBCC`, `04:CB93`, `04:CBBB`, `04:CBD3`, `08:E49A`, `08:E4AA` |
| Low WRAM | $1E38 | 1 | Adjacent byte copied to $6296 by the last word access. No store by this producer. | `08:E4AA`, `08:E4AD` |
| Low WRAM | $1F69 | 1 | Pending byte count, incremented by $10 for $6D and $5E or eight for Chop Register. | `04:CBDF`, `04:CBE4`, `29:857B`, `2A:D9AC`, `08:E4F5`, `08:E507` |
| Low WRAM | $1F67 | 1 | Transfer request incremented once per nonempty drain and tested as a byte. | `08:E50A`, `08:8388`, `08:838D` |
| Low WRAM | $1F73 | 2 | Word destination for VRAM. $1000 for $6D, zero for the other two producers. | `04:CBD6`, `04:CBDB`, `29:856F`, `2A:D9A0`, `08:8397` |
| Low WRAM | $1F75 | 1 | Nonzero enables duplication of the display offset pair at $7E:213D. | `02:D4D0` |
| Low WRAM | $0992 | 4 | Offsets X and Y. The enabled copy in x2-service-7e2043 duplicates them to $0973 and $0978. | `04:CC1C`, `04:CC2D` |
| Low WRAM | $00CB | 3 | Three final increments. Only $CD low five bits are compared for completion. | `02:D5DE`, `02:D5E1`, `02:D5E4`, `02:D5EA` |
| Bank $28 | $E000 | 20 | Five four-byte entries reached by the three producers. The reader uses the first word. Two producers also read a third byte directly. | `04:CBC3`, `04:CBCF`, `29:8568`, `08:E49D` |
| Cx4 window | $6295 | 2 | Row tail plus its neighbor. The effect of the high byte remains unverified. | `08:E4AD` |
| Cx4 window | $7F80 | 4 | Directory word, bank $28 and zero. | `08:E4A1`, `08:E4A7` |
| Cx4 window | $7F86 | 3 | Offsets one, two and three. | `08:E4B5`, `08:E4BB`, `08:E4C1` |
| Cx4 window | $7F8F | 3 | Zero followed by offsets four and five. | `08:E4C4`, `08:E4CA`, `08:E4D0` |
| Cx4 window | $7FA4 | 3 | Zero, offset six and zero. | `08:E4D3`, `08:E4D9`, `08:E4DC` |
| Low WRAM | $0882 | 2 | First initial count and its working copy. Both start at 114. | `2A:D166`, `2A:D169` |
| Low WRAM | $0896 | 2 | Second initial count and its working copy. Both start at 31. | `2A:D170`, `2A:D173` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `02:D4B9` | `BF D4` | `02` | `02:D4BF` | `02:D4B6` | Setup sequence. |
| `02:D4BB` | `31 D5` | `02` | `02:D531` | `02:D4B6` | Active dispatch. |
| `02:D4BD` | `F5 D5` | `02` | `02:D5F5` | `02:D4B6` | Cleanup. |
| `02:D53F` | `51 D5` | `02` | `02:D551` | `02:D533` | Zero sets $00C1=4 and +$3C=$0080. |
| `02:D541` | `63 D5` | `02` | `02:D563` | `02:D533` | Two moves left one pixel and down $C0 subpixels for 128 visits. |
| `02:D543` | `9D D5` | `02` | `02:D59D` | `02:D533` | Four counts down to the $95 request. |
| `02:D545` | `B5 D5` | `02` | `02:D5B5` | `02:D533` | Six steps +$35 until zero. |
| `02:D547` | `AC D5` | `02` | `02:D5AC` | `02:D533` | Eight waits 48 visits. |
| `02:D549` | `C3 D5` | `02` | `02:D5C3` | `02:D533` | $0A steps +$33 until zero. |
| `02:D54B` | `AC D5` | `02` | `02:D5AC` | `02:D533` | $0C waits another 48 visits through the same handler. |
| `02:D54D` | `D1 D5` | `02` | `02:D5D1` | `02:D533` | $0E initializes the final controls. |
| `02:D54F` | `DE D5` | `02` | `02:D5DE` | `02:D533` | $10 waits for the low five bits to become $1F. |
| `28:E000` | `14 E0` | `28` | `28:E014` | `08:E49D` | Chop Register selector zero. |
| `28:E004` | `8F E2` | `28` | `28:E28F` | `08:E49D` | Actor $5E first row. |
| `28:E008` | `A3 E6` | `28` | `28:E6A3` | `08:E49D` | Actor $5E second row. |
| `28:E00C` | `DA E7` | `28` | `28:E7DA` | `08:E49D` | Actor $6D second row. |
| `28:E010` | `CA EE` | `28` | `28:EECA` | `08:E49D` | Actor $6D first row. |
| `08:8312` | `88 23` | `7E` | `7E:2388` | `08:8311` | Program bank $7E after the boot copy, with ROM source $08:8388. |
| `02:D527` | `8E CB 04` | encoded | `04:CB8E` | `02:D526` | Publish a first pair before active processing. |
| `02:D537` | `8E CB 04` | encoded | `04:CB8E` | `02:D536` | Capture the updated values even when a phase has just ended. |
| `02:D53B` | `E8 CB 04` | encoded | `04:CBE8` | `02:D53A` | Run the separate display offset calculation after both rows are ready. |
| `02:D58A` | `1C D6` | `02` | `02:D61C` | `02:D589` | Add $0100 to +$39..3B, then cap only +$3A at $7A. From zero the visible parameter stops growing on visit 122. |
| `02:D5A8` | `07 EA 00` | encoded | `00:EA07` | `02:D5A7` | Pass $95 to the shared service. The next local phase uses no completion check here. |
| `02:D5B6` | `FE D5` | `02` | `02:D5FE` | `02:D5B5` | Add $0200 modulo $8000 to +$35. |
| `02:D5C4` | `0D D6` | `02` | `02:D60D` | `02:D5C3` | Add $0200 modulo $8000 to +$33. |
| `02:D5FB` | `5C DB 00` | encoded | `00:DB5C` | `02:D5FA` | Tail-call the large-slot cleanup. |
| `00:D2A7` | `80 26 7E` | encoded | `7E:2680` | `00:D2A6` | First submit program zero with X=1 and Y=0. |
| `00:D2AB` | `8E E4 08` | encoded | `08:E48E` | `00:D2AA` | Then check for nonzero row work. |
| `08:E4EC` | `80 26 7E` | encoded | `7E:2680` | `08:E4EB` | Program eight, X=1. The first call and subsequent calls use different Y commands. |
| `08:E4FF` | `86 26 7E` | encoded | `7E:2686` | `08:E4FE` | Switch to program two, X=0, via the bridge without a Y command. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 02:D4B4

Large actor dispatcher. The source of the placement and the setup branch are in x2-additional-checkpoints-06.

```asm
; Source    M   X   Instruction       Interpretation
02:D4B4   8   8   LDX $01           ; Read the lifetime selector.
02:D4B6   8   8   JMP ($D4B9,X)     ; The final phase does not run the row writer.
```

### 02:D4D0

First setup phase, before the $A6 and $A8 service calls.

```asm
; Source    M   X   Instruction       Interpretation
02:D4D0   8   8   INC $1F75         ; Increment the byte which gates the $0992 mirror copy at $7E:213D.
02:D4D3   8   8   STZ $33           ; Clear the three phase words and the three-byte accumulator.
02:D4D5   8   8   STZ $34
02:D4D7   8   8   STZ $35
02:D4D9   8   8   STZ $36
02:D4DB   8   8   STZ $37
02:D4DD   8   8   STZ $38
02:D4DF   8   8   STZ $39
02:D4E1   8   8   STZ $3A
02:D4E3   8   8   STZ $3B           ; The last clear supplies a zero high byte for the paired parameter.
```

### 02:D526

Setup completion. Only the fixed rows are published here.

```asm
; Source    M   X   Instruction       Interpretation
02:D526   8   8   JSL $04CB8E       ; Publish a first pair before active processing.
02:D52A   8   8   LDA #$02
02:D52C   8   8   STA $01           ; Set lifetime selector two.
02:D52E   8   8   STZ $02           ; Restart the local table at offset zero.
02:D530   8   8   RTL
```

### 02:D531

Active actor path. Every returning handler publishes, including the last one.

```asm
; Source    M   X   Instruction       Interpretation
02:D531   8   8   LDX $02           ; The local phase index is already a byte displacement.
02:D533   8   8   JSR ($D53F,X)     ; Run the motion or timer first.
02:D536   8   8   JSL $04CB8E       ; Capture the updated values even when a phase has just ended.
02:D53A   8   8   JSL $04CBE8       ; Run the separate display offset calculation after both rows are ready.
02:D53E   8   8   RTL
```

### 02:D589

Tail of the 128-visit movement loop traced in x2-additional-checkpoints-06.

```asm
; Source    M   X   Instruction       Interpretation
02:D589   8   8   JSR $D61C         ; Add $0100 to +$39..3B, then cap only +$3A at $7A. From zero the visible parameter stops growing on visit 122.
02:D58C   8   8   REP #$20
02:D58E  16   8   DEC $3C           ; The first countdown is a word.
02:D590  16   8   SEP #$20
02:D592   8   8   BNE $02:D59C      ; SEP did not disturb the result of DEC.
02:D594   8   8   LDA #$30
02:D596   8   8   STA $3C           ; Reload only the low byte to 48.
02:D598   8   8   INC $02
02:D59A   8   8   INC $02
02:D59C   8   8   RTS
```

### 02:D59D

Offset four.

```asm
; Source    M   X   Instruction       Interpretation
02:D59D   8   8   DEC $3C           ; Wait 48 visits after the last move.
02:D59F   8   8   BNE $02:D5AB
02:D5A1   8   8   INC $02           ; Advance before issuing the request.
02:D5A3   8   8   INC $02
02:D5A5   8   8   LDA #$95
02:D5A7   8   8   JSL $00EA07       ; Pass $95 to the shared service. The next local phase uses no completion check here.
02:D5AB   8   8   RTS
```

### 02:D5AC

Shared pause at offsets eight and twelve.

```asm
; Source    M   X   Instruction       Interpretation
02:D5AC   8   8   DEC $3C           ; Byte countdown reloaded by the preceding phase.
02:D5AE   8   8   BNE $02:D5B4
02:D5B0   8   8   INC $02           ; Two increments advance to the next table word.
02:D5B2   8   8   INC $02
02:D5B4   8   8   RTS
```

### 02:D5B5

Phase word +$35, starting at zero after setup.

```asm
; Source    M   X   Instruction       Interpretation
02:D5B5   8   8   JSR $D5FE         ; Add $0200 modulo $8000 to +$35.
02:D5B8   8   8   BNE $02:D5C2      ; The helper preserves Z from AND through the store, SEP and RTS.
02:D5BA   8   8   LDA #$30          ; On the 64th such call from zero, reload 48.
02:D5BC   8   8   STA $3C
02:D5BE   8   8   INC $02           ; Advance to the shared wait handler.
02:D5C0   8   8   INC $02
02:D5C2   8   8   RTS
```

### 02:D5C3

Phase word +$33, starting at zero after setup.

```asm
; Source    M   X   Instruction       Interpretation
02:D5C3   8   8   JSR $D60D         ; Add $0200 modulo $8000 to +$33.
02:D5C6   8   8   BNE $02:D5D0      ; The helper preserves Z from AND through the store, SEP and RTS.
02:D5C8   8   8   LDA #$30          ; On the 64th such call from zero, reload 48.
02:D5CA   8   8   STA $3C
02:D5CC   8   8   INC $02           ; Advance to the shared wait handler.
02:D5CE   8   8   INC $02
02:D5D0   8   8   RTS
```

### 02:D5D1

Final control setup.

```asm
; Source    M   X   Instruction       Interpretation
02:D5D1   8   8   STZ $00C9         ; Clear $C9.
02:D5D4   8   8   LDA #$94
02:D5D6   8   8   STA $00CA         ; Set $CA to $94, leaving the three counters intact.
02:D5D9   8   8   INC $02           ; Next visit uses the final offset.
02:D5DB   8   8   INC $02
02:D5DD   8   8   RTS
```

### 02:D5DE

Final active handler.

```asm
; Source    M   X   Instruction       Interpretation
02:D5DE   8   8   INC $00CB         ; Increment three shared bytes once per visit.
02:D5E1   8   8   INC $00CC
02:D5E4   8   8   INC $00CD
02:D5E7   8   8   LDA $00CD
02:D5EA   8   8   AND #$1F          ; Test the low five bits of the new $CD.
02:D5EC   8   8   CMP #$1F
02:D5EE   8   8   BNE $02:D5F4      ; This takes 31 visits from zero or 32 from low bits $1F.
02:D5F0   8   8   LDA #$04
02:D5F2   8   8   STA $01           ; Select cleanup. The caller still publishes the last two rows.
02:D5F4   8   8   RTS
```

### 02:D5F5

Cleanup on a later dispatch.

```asm
; Source    M   X   Instruction       Interpretation
02:D5F5   8   8   LDA #$13
02:D5F7   8   8   STA $00C1         ; Return the main-screen mirror to $13.
02:D5FA   8   8   JML $00DB5C       ; Tail-call the large-slot cleanup.
```

### 02:D5FE

Second phase word.

```asm
; Source    M   X   Instruction       Interpretation
02:D5FE   8   8   REP #$21          ; Widen A only and clear carry.
02:D600  16   8   LDA $35
02:D602  16   8   ADC #$0200        ; One visit advances the high byte by two.
02:D605  16   8   AND #$7FFF        ; Keep 15 bits. A zero is reachable only from the matching residue modulo $0200.
02:D608  16   8   STA $35           ; The zero result is also published.
02:D60A  16   8   SEP #$20          ; Return to byte mode without changing Z.
02:D60C   8   8   RTS
```

### 02:D60D

First phase word.

```asm
; Source    M   X   Instruction       Interpretation
02:D60D   8   8   REP #$21          ; Widen A only and clear carry.
02:D60F  16   8   LDA $33
02:D611  16   8   ADC #$0200        ; One visit advances the high byte by two.
02:D614  16   8   AND #$7FFF        ; Keep 15 bits. A zero is reachable only from the matching residue modulo $0200.
02:D617  16   8   STA $33           ; The zero result is also published.
02:D619  16   8   SEP #$20          ; Return to byte mode without changing Z.
02:D61B   8   8   RTS
```

### 04:CB8E

Fixed pair writer. All actor reads and all stores are one byte.

```asm
; Source    M   X   Instruction       Interpretation
04:CB8E   8   8   LDA $34           ; Take the high byte of +$33.
04:CB90   8   8   STA $1E29
04:CB93   8   8   STA $1E31         ; Duplicate it at offset one of the second row.
04:CB96   8   8   LDA $36           ; High byte of +$35 to both offset-two fields.
04:CB98   8   8   STA $1E2A
04:CB9B   8   8   STA $1E32
04:CB9E   8   8   LDA $38           ; High byte of +$37 to both offset-three fields.
04:CBA0   8   8   STA $1E2B
04:CBA3   8   8   STA $1E33
04:CBA6   8   8   LDA $3A           ; Middle byte of +$39 to both offset-four fields.
04:CBA8   8   8   STA $1E2C
04:CBAB   8   8   STA $1E34
04:CBAE   8   8   LDA $3B           ; High byte of +$39 to both offset-five fields.
04:CBB0   8   8   STA $1E2D
04:CBB3   8   8   STA $1E35
04:CBB6   8   8   LDA #$10          ; Both records use $10 at offset six.
04:CBB8   8   8   STA $1E2E
04:CBBB   8   8   STA $1E36
04:CBBE   8   8   LDA #$10
04:CBC0   8   8   STA $1E28         ; First directory displacement is $10.
04:CBC3   8   8   LDA $28E012       ; Read $0D from the third byte of the corresponding four-byte directory entry.
04:CBC7   8   8   STA $1E2F
04:CBCA   8   8   LDA #$0C
04:CBCC   8   8   STA $1E30         ; Second directory displacement is $0C.
04:CBCF   8   8   LDA $28E00E       ; This entry supplies $CC.
04:CBD3   8   8   STA $1E37
04:CBD6   8   8   STZ $1F73         ; Set the low byte of the eventual VRAM word address to zero.
04:CBD9   8   8   LDA #$10
04:CBDB   8   8   STA $1F74         ; High byte $10 selects word $1000.
04:CBDE   8   8   CLC               ; Discard incoming carry before updating the pending byte count.
04:CBDF   8   8   LDA $1F69
04:CBE2   8   8   ADC #$10          ; Add sixteen modulo 256 regardless of the original count.
04:CBE4   8   8   STA $1F69
04:CBE7   8   8   RTL               ; A holds the new count. N, V, Z and C are from ADC. X, Y, B, D, DBR and widths survive.
```

### 04:CBE8

Position-dependent offset service. This does not discard an already published pair.

```asm
; Source    M   X   Instruction       Interpretation
04:CBE8   8   8   REP #$21          ; Use word A and clear carry.
04:CBEA  16   8   LDA $1E5D
04:CBED  16   8   ADC #$0080
04:CBF0  16   8   SEC
04:CBF1  16   8   SBC $05           ; Subtract integer actor X from camera X plus 128.
04:CBF3  16   8   CLC
04:CBF4  16   8   ADC #$00E0
04:CBF7  16   8   CMP #$01C0        ; Unsigned comparison of 352 minus relative X against 448.
04:CBFA  16   8   BCS $04:CC33      ; Accept relative X from -95 through 352 in the signed local range.
04:CBFC  16   8   LDA $1E60
04:CBFF  16   8   ADC #$0080        ; The preceding accepted CMP left carry clear.
04:CC02  16   8   SEC
04:CC03  16   8   SBC $08
04:CC05  16   8   CLC
04:CC06  16   8   ADC #$00E0
04:CC09  16   8   CMP #$01C0
04:CC0C  16   8   BCS $04:CC33      ; Apply the same interval to relative Y.
04:CC0E  16   8   SEC
04:CC0F  16   8   LDA $05
04:CC11  16   8   SBC $1E5D
04:CC14  16   8   EOR #$FFFF        ; Negate relative X in two’s complement.
04:CC17  16   8   INC A
04:CC18  16   8   CLC
04:CC19  16   8   ADC #$0030
04:CC1C  16   8   STA $0992         ; Store 48 minus relative X.
04:CC1F  16   8   SEC
04:CC20  16   8   LDA $08
04:CC22  16   8   SBC $1E60
04:CC25  16   8   EOR #$FFFF
04:CC28  16   8   INC A
04:CC29  16   8   CLC
04:CC2A  16   8   ADC #$0030
04:CC2D  16   8   STA $0994         ; Store 48 minus relative Y.
04:CC30  16   8   SEP #$30          ; Both exits restore byte widths.
04:CC32   8   8   RTL
```

### 04:CC33

Rejected position, A wide on branch entry.

```asm
; Source    M   X   Instruction       Interpretation
04:CC33  16   8   SEP #$30          ; Leave $0992..95 unchanged and carry set.
04:CC35   8   8   RTL
```

### 29:8557

Single-row comparison. This continues $29:8534 in x2-actor-chop-register.

```asm
; Source    M   X   Instruction       Interpretation
29:8557   8   8   LDA $0894         ; Read the low and high bytes of the alternative parameter at $0894.
29:855A   8   8   STA $1E2C
29:855D   8   8   LDA $0895
29:8560   8   8   STA $1E2D
29:8563   8   8   LDA #$10
29:8565   8   8   STA $1E2E
29:8568   8   8   LDA $28E002       ; Selector zero uses the byte at $28:E002.
29:856C   8   8   STA $1E2F
29:856F   8   8   STZ $1F73         ; The eventual VRAM destination here is zero.
29:8572   8   8   STZ $1F74
29:8575   8   8   CLC
29:8576   8   8   LDA $1F69
29:8579   8   8   ADC #$08          ; Publish only eight bytes before the projection work at $857E.
29:857B   8   8   STA $1F69
```

### 2A:D956

Actor $5E comparison after the three phase bytes traced in x2-shared-2ada71.

```asm
; Source    M   X   Instruction       Interpretation
2A:D956   8   8   LDA $0880         ; Use the parameter at $0880.
2A:D959   8   8   STA $1E2C
2A:D95C   8   8   LDA $0881
2A:D95F   8   8   STA $1E2D
2A:D962   8   8   LDA #$10
2A:D964   8   8   STA $1E2E
2A:D967   8   8   LDA $0883         ; The row tail is a live byte, independent of the directory.
2A:D96A   8   8   STA $1E2F
2A:D96D   8   8   LDA #$08
2A:D96F   8   8   STA $1E30         ; The second selector is eight. The first is four.
```

### 2A:D984

End of the second $5E row.

```asm
; Source    M   X   Instruction       Interpretation
2A:D984   8   8   LDA $3E           ; Duplicate the third phase.
2A:D986   8   8   STA $1E33
2A:D989   8   8   LDA $0880
2A:D98C   8   8   STA $1E34
2A:D98F   8   8   LDA $0881
2A:D992   8   8   STA $1E35
2A:D995   8   8   LDA #$10
2A:D997   8   8   STA $1E36
2A:D99A   8   8   LDA $0897         ; Use a different live byte for this tail.
2A:D99D   8   8   STA $1E37
2A:D9A0   8   8   STZ $1F73         ; Set both VRAM destination bytes to zero.
2A:D9A3   8   8   STZ $1F74
2A:D9A6   8   8   CLC
2A:D9A7   8   8   LDA $1F69
2A:D9AA   8   8   ADC #$10          ; Publish sixteen bytes as in $04:CB8E.
2A:D9AC   8   8   STA $1F69
2A:D9AF   8   8   RTS
```

### 00:D29D

Call from the common display preparation after the sprite queues.

```asm
; Source    M   X   Instruction       Interpretation
00:D29D   8  16   PHP               ; Save byte A and word-index status.
00:D29E   8  16   SEP #$30          ; Normalize both widths for the two long calls.
00:D2A0   8   8   LDA #$00
00:D2A2   8   8   LDX #$01
00:D2A4   8   8   LDY #$00
00:D2A6   8   8   JSL $7E2680       ; First submit program zero with X=1 and Y=0.
00:D2AA   8   8   JSL $08E48E       ; Then check for nonzero row work.
00:D2AE   8   8   PLP               ; Restore the prior status.
```

### 08:E48D

Empty count return.

```asm
; Source    M   X   Instruction       Interpretation
08:E48D   8   8   RTL               ; The zero path does not change $1F67 or issue Cx4 commands.
```

### 08:E48E

The row reader expects byte indices. It keeps Y as the byte displacement and never reads D-relative memory.

```asm
; Source    M   X   Instruction       Interpretation
08:E48E   8   8   LDA $1F69         ; Test the pending byte count.
08:E491   8   8   BEQ $08:E48D      ; Return immediately at zero.
08:E493   8   8   STZ $7F4C         ; Clear this control before the first record.
08:E496   8   8   LDY #$00          ; First record at $1E28.
08:E498   8   8   REP #$20
08:E49A  16   8   LDX $1E28,Y       ; With A wide but X narrow, fetch one directory displacement.
08:E49D  16   8   LDA $28E000,X     ; Read the little-endian source word at that displacement.
08:E4A1  16   8   STA $7F80         ; Install the low and middle address bytes.
08:E4A4  16   8   LDA #$0028
08:E4A7  16   8   STA $7F82         ; Store $28 at $7F82 and zero at $7F83.
08:E4AA  16   8   LDA $1E2F,Y       ; Word access spans row byte seven and the following byte.
08:E4AD  16   8   STA $6295         ; Write both bytes, including the next selector for the first record.
08:E4B0  16   8   SEP #$20          ; Narrow A for the remaining writes.
08:E4B2   8   8   LDA $1E29,Y
08:E4B5   8   8   STA $7F86         ; Three phase bytes target $7F86..88.
08:E4B8   8   8   LDA $1E2A,Y
08:E4BB   8   8   STA $7F87
08:E4BE   8   8   LDA $1E2B,Y
08:E4C1   8   8   STA $7F88
08:E4C4   8   8   STZ $7F8F         ; Set the low byte to zero before writing $7F90 and $7F91.
08:E4C7   8   8   LDA $1E2C,Y
08:E4CA   8   8   STA $7F90
08:E4CD   8   8   LDA $1E2D,Y
08:E4D0   8   8   STA $7F91
08:E4D3   8   8   STZ $7FA4         ; Place the row-six value between two zeros.
08:E4D6   8   8   LDA $1E2E,Y
08:E4D9   8   8   STA $7FA5
08:E4DC   8   8   STZ $7FA6
08:E4DF   8   8   PHY               ; Save the byte offset across the Cx4 bridge.
08:E4E0   8   8   TYX
08:E4E1   8   8   LDY #$01
08:E4E3   8   8   TXA
08:E4E4   8   8   BEQ $08:E4E7      ; The first row retains Y=1.
08:E4E6   8   8   DEY               ; Later rows use Y=0.
08:E4E7   8   8   LDA #$08
08:E4E9   8   8   LDX #$01
08:E4EB   8   8   JSL $7E2680       ; Program eight, X=1. The first call and subsequent calls use different Y commands.
08:E4EF   8   8   PLY
08:E4F0   8   8   CLC
08:E4F1   8   8   TYA
08:E4F2   8   8   ADC #$08          ; Add eight modulo 256 to the saved offset.
08:E4F4   8   8   TAY
08:E4F5   8   8   CPY $1F69         ; Compare for equality with the live count, without an upper-bound exit.
08:E4F8   8   8   BNE $08:E498
08:E4FA   8   8   LDA #$02
08:E4FC   8   8   LDX #$00
08:E4FE   8   8   JSL $7E2686       ; Switch to program two, X=0, via the bridge without a Y command.
08:E502   8   8   LDA #$01
08:E504   8   8   STA $7F4C         ; Restore the control byte to one.
08:E507   8   8   STZ $1F69         ; Clear the pending row count.
08:E50A   8   8   INC $1F67         ; Increment the separate transfer flag modulo 256.
08:E50D   8   8   RTL               ; With the reviewed bridge, X=0, Y is the final byte count and A low is one. N/Z reflect the increment.
```

### 08:8311

Relocated frame path when $09CE and $09D0 are both zero. See x2-interrupts for the dispatch gates.

Executed from `7E:2311` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8311  7E:2311   8   8   JSR $2388         ; Call the copy at $7E:2388 after two other transfers.
```

### 08:8388

Consume the pending flag through the low WRAM and I/O mirrors. D is zero on the interrupt path.

Executed from `7E:2388` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8388  7E:2388   8   8   LDA $1F67         ; Test one byte. Any nonzero value requests one transfer.
08:838B  7E:238B   8   8   BEQ $08:83BF      ; Zero returns without port writes.
08:838D  7E:238D   8   8   STZ $1F67         ; Clear the flag before programming DMA.
08:8390  7E:2390   8   8   LDA #$80
08:8392  7E:2392   8   8   STA $2115         ; Increment VRAM word after the high port write.
08:8395  7E:2395   8   8   REP #$10          ; Widen only the indices.
08:8397  7E:2397   8  16   LDX $1F73         ; Load the live destination word, $1000 in the $6D fixture.
08:839A  7E:239A   8  16   STX $2116         ; Set VMADD via $2116..17.
08:839D  7E:239D   8  16   LDA #$01
08:839F  7E:239F   8  16   STA $4300         ; Mode one alternates two B-bus ports.
08:83A2  7E:23A2   8  16   LDA #$18
08:83A4  7E:23A4   8  16   STA $4301         ; Use $2118 and $2119.
08:83A7  7E:23A7   8  16   LDX #$6300
08:83AA  7E:23AA   8  16   STX $4302         ; Source offset $6300.
08:83AD  7E:23AD   8  16   LDA #$00
08:83AF  7E:23AF   8  16   STA $4304         ; Source bank zero.
08:83B2  7E:23B2   8  16   LDX #$0900
08:83B5  7E:23B5   8  16   STX $4305         ; Transfer $0900 bytes, independent of the prior row count.
08:83B8  7E:23B8   8  16   LDA #$01
08:83BA  7E:23BA   8  16   STA $420B         ; Start channel zero.
08:83BD  7E:23BD   8  16   SEP #$10          ; Return to byte indices, leaving X low zero.
08:83BF  7E:23BF   8   8   RTS
```

### 2A:D162

Initial CX4 list counts in the two live producer records. DBR 06 selects low WRAM. The long reads do not depend on DBR or D. Neither register width changes.

```asm
; Source    M   X   Instruction       Interpretation
2A:D162   8   8   LDA $28E006       ; Load 114 from the count byte at 28:E006. N and Z clear.
2A:D166   8   8   STA $0882         ; Save the initial count for the first row.
2A:D169   8   8   STA $0883         ; The producer later reads this copy into $1E2F.
2A:D16C   8   8   LDA $28E00A       ; Load 31 from 28:E00A. N and Z clear. Carry is preserved.
2A:D170   8   8   STA $0896         ; Retain the initial count for the second row.
2A:D173   8   8   STA $0897         ; Copy 31 to $0897 for $1E37. A remains 31 at the fragment boundary.
```

## Sources

- `docs/parity/native-code/x2/x2-additional-checkpoints-06.md`
- `docs/parity/native-code/x2/x2-shared-008707.md`
- `docs/parity/native-code/x2/x2-service-00d25a.md`
- `docs/parity/native-code/x2/x2-service-7e2043.md`
- `docs/parity/native-code/x2/x2-interrupts.md`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/parity/native-code/x2/x2-actor-chop-register.md`
- `docs/parity/native-code/x2/x2-shared-2ada71.md`
- `docs/parity/native-code/x2/x2-shared-00ea07.md`
- `docs/parity/native-placements/x2.md`
- `XSharp.Enemies.X2/Roster.cs`
- `XSharp.Bosses.X2/Module.cs`
- `XSharpShared/Engine/Parity/X2SceneMemory.cs`
- `tools/parity/test_x2_shared_queue.py`
- `tools/parity/native_cx4_inputs.py`
- `tools/parity/test_native_cx4_inputs.py`
- `docs/parity/native-cx4-inputs/README.md`
- `docs/parity/native-cx4-programs/segments.md`

## Open questions

- The fixture gives +$34,$36,$38,$3A,$3B distinct values. Expect two commands with Y=1 then 0, parameters at $7F86..88 and $7F90..91, and a word write to $6295 on each. Its first high byte is the second selector $0C. Its second high byte comes from $1E38, which this writer leaves alone. A pending count of $F0 wraps to zero and suppresses the consumer. The tests observe CPU writes, with the copied Cx4 entries intercepted. No device output, IRQ timing or pixel equivalence has been measured.
- The phase bytes and scale-like value match the layout used by Chop Register and actor $5E. The command 08 probe rotates Y/Z, X/Z and X/Y using the low, middle and high angle bytes. The live values during gameplay remain unverified. Duplicate producer calls before a drain would overwrite the same slots while increasing the count. The reader terminates on equality with a byte advancing by eight. A stable nonmultiple of eight cannot match, and multiple producers would need scheduling checks. No collision of producers is claimed.
- The placements at $29:D438 and $29:E94D are type 3 $6D/00 in stages $00 and $06. No $6D registration was found in the inspected X2 enemy roster or boss module. X2SceneMemory describes a low-WRAM frame, sufficient for the row and camera values but insufficient for Cx4 port traffic. Capture $1F69 before $08:E48E and $1F67 before the interrupt. Neither placement proves a route to checkpoint 06/4.
- The paired CX4 input study joins this seed fragment to the two-row producer and its consumer in isolation. The X2 actor 5E and X3 actor 60 lists have matching normalized record hashes. The live count can be changed independently of the directory pointer. Intervening gameplay and device output are separate questions.
- Under the command 08 interpreter, 08:58 and 08:5C read and write only the count at $6295. Inverting $6296 leaves every visited word, record address, projected endpoint and remaining internal RAM byte unchanged in the test. The adjacent byte is outside the counter on this path.

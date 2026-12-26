# X3 — Scene character palette versus pause cursor preview

$04:8E49 (headerless file offset $020E49). With D=$0CC8 the scene terminal action writes the $0460 row using the low character selector shifted right. The preview wrapper at $04:B6C3 (file $0236C3) supplies the cursor to the existing $04:B6E0 selector with D=$1ED8, leaving the equipped weapon intact. It writes $0420, clears $A1 and increments $A2. Both callers start in M8/X8, DBR=$06 with binary arithmetic.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Scene $0CC8 | +$0E | 1 | Terminal action requires zero. | `03:AEBA`, `03:AEBC` |
| Low WRAM | $0A8E | 1 | Scene divides by two. Preview tests nonzero. | `04:8E3A`, `04:8E3D`, `04:B6E0` |
| Menu $1ED8 | +$0A | 1 | Even cursor copied to low A. | `00:C79D`, `00:C79F` |
| Low WRAM | $0004 | 1 | Preview cursor under DBR=$06. | `04:B6C8`, `04:B6F0`, `04:B701` |
| Low WRAM | $1FD7 | 1 | High nibble chip mask. | `04:B70A`, `04:B70D` |
| Low WRAM | $00A1 | 2 | Two distinct byte publication flags. | `04:8E44`, `04:B71C`, `04:B71F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:A82B` | `0F AD` | `03` | `03:AD0F` | `03:A824` | Phase four. |
| `03:AD24` | `B6 AE` | `03` | `03:AEB6` | `03:AD11` | Action $10. |
| `03:AEB7` | `12 D8 02` | encoded | `02:D812` | `03:AEB6` | Motion. |
| `03:AEBF` | `36 D6 02` | encoded | `02:D636` | `03:AEBE` | Still active. |
| `03:AEC3` | `A6 DB 04` | encoded | `04:DBA6` | `03:AEC2` | Capacity. |
| `03:AECF` | `2F 87 00` | encoded | `00:872F` | `03:AECE` | Graphics list. |
| `03:AED6` | `49 8E 04` | encoded | `04:8E49` | `03:AED5` | Scene palette. |
| `03:AEDE` | `BC 84 00` | encoded | `00:84BC` | `03:AEDD` | CPU command. |
| `04:8E4A` | `3A 8E` | `04` | `04:8E3A` | `04:8E49` | Character selection. |
| `04:8E45` | `4A 80 01` | encoded | `01:804A` | `04:8E44` | Biased writer. |
| `00:C7A1` | `C3 B6 04` | encoded | `04:B6C3` | `00:C7A0` | Preview. |
| `04:B6CC` | `E0 B6` | `04` | `04:B6E0` | `04:B6CB` | Cursor-based entry. |
| `04:B6E9` | `5B 80 01` | encoded | `01:805B` | `04:B6E8` | Zero. |
| `04:B6FC` | `5B 80 01` | encoded | `01:805B` | `04:B6FB` | X. |
| `04:B717` | `5B 80 01` | encoded | `01:805B` | `04:B716` | All chips. |
| `06:81C0` | `1E 84` | `06` | `06:841E` | `01:806B` | Scene X. |
| `06:8252` | `56 85` | `06` | `06:8556` | `01:806B` | Scene Zero. |
| `06:8250` | `51 85` | `06` | `06:8551` | `01:806B` | Preview Zero. |
| `06:8338` | `50 87` | `06` | `06:8750` | `01:806B` | Chip overwrite. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:B270` | `033270` | `04:8E3F` | 2 | 1 | 1 | 2 | Character directory offsets, X and Zero. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:A822

Fixed scene dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
03:A822   8   8   LDX $01
03:A824   8   8   JMP ($A827,X)     ; For +$01=4 select $AD0F.
```

### 03:AD0F

Action dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:AD0F   8   8   LDX $02
03:AD11   8   8   JMP ($AD14,X)     ; Byte offset $10 selects the terminal motion.
```

### 03:AEB6

Advance and test the scene visibility byte.

```asm
; Source    M   X   Instruction       Interpretation
03:AEB6   8   8   JSL $02D812
03:AEBA   8   8   LDA $0E
03:AEBC   8   8   BEQ $03:AEC2      ; Zero allows the exit. Otherwise submit the scene again.
03:AEBE   8   8   JML $02D636
```

### 03:AEC2

Restore health and transfer state before retiring the record.

```asm
; Source    M   X   Instruction       Interpretation
03:AEC2   8   8   JSL $04DBA6       ; Recompute health capacity from the eight heart bits.
03:AEC6   8   8   LDA $1FD2
03:AEC9   8   8   STA $09FF         ; Copy capacity to player HP.
03:AECC   8   8   LDY #$5A
03:AECE   8   8   JSL $00872F       ; Request graphics list $5A before changing the palette.
03:AED2   8   8   DEC $0A54         ; Decrement the byte at $0A54 before calling the helper.
03:AED5   8   8   JSL $048E49
03:AED9   8   8   STZ $00           ; Clear the current scene status after changing the palette.
03:AEDB   8   8   LDA #$12
03:AEDD   8   8   JML $0084BC       ; Tail-transfer with CPU command $12.
```

### 04:8E49

Scene entry.

```asm
; Source    M   X   Instruction       Interpretation
04:8E49   8   8   JSR $8E3A         ; Bridge from long to short return convention.
04:8E4C   8   8   RTL
```

### 04:8E3A

Character selection with byte indexes.

```asm
; Source    M   X   Instruction       Interpretation
04:8E3A   8   8   LDA $0A8E
04:8E3D   8   8   LSR A             ; Carry receives bit zero. Expected values zero and two select offsets zero and one.
04:8E3E   8   8   TAX
04:8E3F   8   8   LDY $B270,X       ; The two bytes yield Y=$40 and $D2 respectively.
04:8E42   8   8   LDX #$30
04:8E44   8   8   JSL $01804A       ; Bias $60 plus doubled destination $80 selects $0460. Both descriptors move 16 words.
04:8E48   8   8   RTS               ; Return A low one, X=$80, Y=0, N/Z clear, C from the shift, V preserved. D and DBR restored.
```

### 00:C79D

After menu availability accepts a candidate.

```asm
; Source    M   X   Instruction       Interpretation
00:C79D   8   8   STX $0A           ; The even cursor becomes the preview, independent of the prior weapon.
00:C79F   8   8   TXA
00:C7A0   8   8   JSL $04B6C3       ; Pass it in low A.
00:C7A4   8   8   SEP #$30
```

### 04:B6C3

Preview entry bypassing the equipped-weapon read.

```asm
; Source    M   X   Instruction       Interpretation
04:B6C3   8   8   PHP
04:B6C4   8   8   SEP #$20
04:B6C6   8   8   REP #$10
04:B6C8   8  16   STA $0004         ; Replace only the low scratch byte. The existing selector masks the high byte.
04:B6CB   8  16   JSR $B6E0         ; Join $04:B6E0, past the ordinary $0A0B lookup.
04:B6CE   8  16   PLP               ; Restore the original P including all flags and widths. A/X/Y values are scratch.
```

### 04:B6CF

Preview return.

```asm
; Source    M   X   Instruction       Interpretation
04:B6CF   8   8   RTL               ; Menu caller has M8/X8.
```

### 04:B6E0

Existing Zero branch.

```asm
; Source    M   X   Instruction       Interpretation
04:B6E0   8  16   LDA $0A8E
04:B6E3   8  16   BEQ $04:B6EE
04:B6E5   8  16   LDY #$00D0        ; Any nonzero selector uses list $D0 at $0420 independent of cursor.
04:B6E8   8  16   JSL $01805B
04:B6EC   8  16   BRA $04:B71A
```

### 04:B6EE

Existing X preview and follow-up rule.

```asm
; Source    M   X   Instruction       Interpretation
04:B6EE   8  16   REP #$20
04:B6F0  16  16   LDA $0004
04:B6F3  16  16   AND #$00FF
04:B6F6  16  16   CLC
04:B6F7  16  16   ADC #$0100        ; Raw byte offset plus $0100.
04:B6FA  16  16   TAY
04:B6FB  16  16   JSL $01805B
04:B6FF  16  16   SEP #$20
04:B701   8  16   LDA $0004
04:B704   8  16   BEQ $04:B70A      ; Only $00 and $12 can receive the chip overwrite.
04:B706   8  16   CMP #$12
04:B708   8  16   BNE $04:B71A
04:B70A   8  16   LDA $1FD7
04:B70D   8  16   AND #$F0
04:B70F   8  16   CMP #$F0
04:B711   8  16   BNE $04:B71A      ; Require all four high bits.
04:B713   8  16   LDY #$01B8
04:B716   8  16   JSL $01805B       ; The second pass overwrites the same 16 entries.
04:B71A   8  16   SEP #$30
04:B71C   8   8   STZ $00A1         ; Undo the writer request at $A1.
04:B71F   8   8   INC $00A2         ; Increment the alternate byte request modulo 256.
04:B722   8   8   RTS
```

### 01:806B

Directory shared by the two writers.

```asm
; Source    M   X   Instruction       Interpretation
01:806B   8  16   LDA $8180,Y       ; The low and high bytes are read with the same Y index under DBR=$06.
01:806E   8  16   STA $10
01:8070   8  16   LDA $8181,Y
01:8073   8  16   STA $11
```

## Sources

- `docs/parity/native-code/x3/x3-shared-0084bc.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-pause-open.md`
- `docs/parity/native-code/x3/x3-pool-f8d8-1c.md`
- `docs/parity/native-code/x3/x3-service-04b6d6.md`
- `docs/parity/native-code/x3/x3-service-04b645.md`
- `XSharp/Engine/PlayerArmor.cs`
- `XSharpShared/Engine/Menus/X3PauseMenuController.cs`
- `XSharpShared/Engine/Menus/X3PauseMenuRaster.cs`

## Open questions

- Regression. Execute the fixed scene branch for both valid characters and a nonterminal record. Check the differing palette sources, destination $0460, health restoration, actor removal and command handoff. Probe every even preview candidate through $14, both characters and incomplete versus complete chip sets. Exercise P restoration with wide entry and a nonzero high scratch byte.
- X3PauseMenuController derives PreviewWeapon from the cursor or return slot. X3PauseMenuRaster uses that value alone for PreviewPalette and excludes cursor 10 from valid views. PlayerArmor.NormalPlayerPalette has a separate Hyper Chip condition. Check whether the pause package or another layer supplies the native chip overwrite and character distinction. The normally unavailable $14 candidate is an isolated test.

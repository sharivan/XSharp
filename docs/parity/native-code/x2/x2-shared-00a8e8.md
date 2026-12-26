# X2 — Sixteen brightness writes precede a fixed color from the saved stage

Entry `$00:A8E8` at file offset `$0028E8` in the unheadered image. The second entry in the $00:A7F3 dispatch uses D=$0D18, DBR=$06, M8/X8 and binary arithmetic. For +$35 below sixteen it copies the counter into the brightness shadow, increments and enters the existing $AC16 producer. On the next visit it computes twice (saved stage minus one) in byte arithmetic, then widens A and the indexes. The word from $06:8860 plus twelve indexes the long data source at $05:B100. Low five bits, bits 5..9 and bits 10..14 are unpacked as three individual bytes. The caller then sets the window and color math controls, clears the counter and selects state four.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Parent D | +$35 | 1 | Brightness counter, reset for the window sweep. | `00:A8E8`, `00:A8F2`, `00:A95A` |
| Parent D | +$36 | 1 | Saved stage in the reviewed range one through eight. | `00:A8F6`, `00:A8FA`, `00:A8FD` |
| Low WRAM | $00B4 | 1 | Brightness shadow updated before increment. | `00:A8EE` |
| Low WRAM | $0000 | 6 | Unpacked red, green and blue as three zero-extended words. | `00:A90D`, `00:A91A`, `00:A926` |
| Low WRAM | $00CB | 3 | Low bytes of the three components. | `00:A92E`, `00:A934`, `00:A93A` |
| Low WRAM | $00C5 | 2 | Window selectors sent to $2123 and $2124. | `00:A93D`, `00:A940` |
| Low WRAM | $00C8 | 3 | Control shadows initialized with $30,$10,$30. | `00:A945`, `00:A94A`, `00:A94F` |
| PPU | $2126 | 2 | Direct window-one boundary writes. | `00:A952`, `00:A957` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:A7F5` | `E8 A8` | `00` | `00:A8E8` | `00:A7C8` | Offset two of the parent dispatch. |
| `00:A961` | `16 AC` | `00` | `00:AC16` | `00:A960` | Add the unsigned speed increment and test effect admission as in x2-pool-f653-42. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:8860` | `030860` | `00:A8FD` | 8 | 2 | 2 | 16 | Eight byte offsets relative to $05:B100. This reader adds twelve before the source read. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:A7C6

Dispatch from the parent. The skip check precedes these two instructions.

```asm
; Source    M   X   Instruction       Interpretation
00:A7C6   8   8   LDX $01           ; Read the even phase byte.
00:A7C8   8   8   JSR ($A7F3,X)     ; Use a program-bank pointer table.
```

### 00:A8E8

Write every brightness level once.

```asm
; Source    M   X   Instruction       Interpretation
00:A8E8   8   8   LDA $35           ; Read the counter before increment.
00:A8EA   8   8   CMP #$10
00:A8EC   8   8   BCS $00:A8F6      ; Sixteen or higher starts fixed-color setup.
00:A8EE   8   8   STA $00B4         ; Publish 0..15.
00:A8F1   8   8   INC A
00:A8F2   8   8   STA $35
00:A8F4   8   8   BRA $00:A960      ; Enter the common tail through $A960.
```

### 00:A8F6

Read the seventh word in the first selected row.

```asm
; Source    M   X   Instruction       Interpretation
00:A8F6   8   8   LDA $36           ; The parent retained the stage number before the temporary substitution.
00:A8F8   8   8   DEC A
00:A8F9   8   8   ASL A
00:A8FA   8   8   TAX               ; X=2*(stage-1) modulo 256.
00:A8FB   8   8   REP #$30          ; Use word registers.
00:A8FD  16  16   LDA $8860,X       ; Read the first stage table from DBR $06.
00:A900  16  16   CLC
00:A901  16  16   ADC #$000C        ; Skip six words.
00:A904  16  16   TAX
00:A905  16  16   LDA $05B100,X     ; Read the selected 16-bit word.
00:A909  16  16   PHA
00:A90A  16  16   AND #$001F        ; Isolate the red component.
00:A90D  16  16   STA $0000
00:A910  16  16   PLA               ; Restore the original value before shifting five times.
00:A911  16  16   LSR A
00:A912  16  16   LSR A
00:A913  16  16   LSR A
00:A914  16  16   LSR A
00:A915  16  16   LSR A
00:A916  16  16   PHA
00:A917  16  16   AND #$001F        ; Green is now in the low five bits.
00:A91A  16  16   STA $0002
00:A91D  16  16   PLA               ; Restore the once-shifted value.
00:A91E  16  16   LSR A
00:A91F  16  16   LSR A
00:A920  16  16   LSR A
00:A921  16  16   LSR A
00:A922  16  16   LSR A
00:A923  16  16   AND #$001F        ; Blue is now in the low five bits. Ignore the original bit fifteen.
00:A926  16  16   STA $0004
00:A929  16  16   SEP #$30          ; Return to byte modes.
```

### 00:A92B

Publish the three components and initialize the window.

```asm
; Source    M   X   Instruction       Interpretation
00:A92B   8   8   LDA $0000
00:A92E   8   8   STA $00CB         ; Fixed red.
00:A931   8   8   LDA $0002
00:A934   8   8   STA $00CC         ; Fixed green.
00:A937   8   8   LDA $0004
00:A93A   8   8   STA $00CD         ; Fixed blue.
00:A93D   8   8   STZ $00C5         ; Clear both background window-selection shadows.
00:A940   8   8   STZ $00C6
00:A943   8   8   LDA #$30
00:A945   8   8   STA $00C8         ; Write the three control shadows $30,$10,$30.
00:A948   8   8   LDA #$10
00:A94A   8   8   STA $00C9
00:A94D   8   8   LDA #$30
00:A94F   8   8   STA $00CA
00:A952   8   8   STZ $2126         ; Direct hardware request for window-one left edge zero.
00:A955   8   8   LDA #$FF
00:A957   8   8   STA $2127         ; Right edge 255.
00:A95A   8   8   STZ $35           ; Restart counter from zero for state four.
00:A95C   8   8   LDA #$04
00:A95E   8   8   STA $01           ; Next visit starts the inward sweep.
```

### 00:A960

Shared producer from both paths.

```asm
; Source    M   X   Instruction       Interpretation
00:A960   8   8   JMP $AC16         ; Add the unsigned speed increment and test effect admission as in x2-pool-f653-42.
```

## Sources

- `docs/parity/native-code/x2/x2-boss-victory.md`
- `docs/parity/native-code/x2/x2-pool-f653-42.md`
- `docs/parity/native-code/x2/x2-shared-00acff.md`
- `docs/parity/native-code/x2/x2-shared-00abcc.md`
- `XSharp/Engine/BaseEngine.cs`
- `docs/parity/native-code/x2/x2-service-018011.md`
- `docs/parity/native-code/x2/x2-interrupts.md`
- `docs/parity/native-code/x2/x2-service-7e2043.md`
- `XSharpShared/Engine/Menus/NativeStageExitRules.cs`
- `XSharp/Engine/Entities/Logical/PaletteAnimation.cs`
- `tools/parity/test_x2_bank00_award.py`

## Open questions

- For all eight saved stages the regression executes sixteen writes 0 through 15, checks the seventeenth visit against the source word at row offset twelve and verifies state four starts at counter zero. The integrated scene counts initialization as visit one. Its writes occur on visits 2..17 and the stage-three fixed components are (31,28,4) on visit 18.
- The stage number remains distinct from the weapon slot. NativeStageExitRules.RequiredWeaponSlot maps X2 stages one through eight to slots 3,6,2,8,7,1,5,4. The offset table here is indexed directly by saved stage minus one while the global stage is fourteen. A generic palette selection by current weapon or by global stage would use a different index.
- PaletteAnimation.ApplyFrame targets configured color entries. These three bytes feed the separate fixed-color shadows. The isolated $7E:2043 consumer receives these shadow bytes and writes each in RGB order with its selector bit to $2132. Capture the NMI phase and the stage-specific visual composition before claiming host parity. The tested index domain is one through eight. No local check enforces it.

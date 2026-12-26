# X3 — Press Disposer nozzle expiry patches eight live cells before four independent debris requests

$13:D17E (headerless file offset $09D17E). At expiry the child sends request 3, patches the open nozzle, attempts $2B/$0D once and $2B/$0C three times, then schedules retirement regardless of capacity. The patch itself supplies the scratch bytes subsequently used as effect attributes. D is the nozzle actor, DBR=$06 and M8/X8 before the patch. Stage $0A uses the background grid in bank $7E.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Nozzle | +$39 | 1 | Countdown, final path on one to zero. | `13:CA89` |
| Bank $7F | $CD90 | 1 | Publish request 3 to the core. | `13:CA8F` |
| Low WRAM | $002C | 4 | Fixed patch origin X and Y. | `13:D007`, `13:D00D` |
| Low WRAM | $0000 | 2 | Final X scratch consumed as two bytes by the effect service. | `02:C4D9`, `02:D9E2`, `02:D9F4` |
| Low WRAM | $0002 | 2 | Subtype and ID until success stores the allocated slot. | `02:D9C5`, `02:D9CA`, `02:DA12` |
| Effect | +$0A | 2 | ID $2B and subtype $0D or $0C. | `02:D9EB`, `02:D9F1` |
| Effect | +$11 | 2 | Inherited attributes and byte $D0 from the completed patch. | `02:D9E5`, `02:D9FB` |
| Nozzle | +$3B | 1 | Child retirement starts at 4. | `13:CEC1` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `13:CA96` | `02 D0` | `13` | `13:D002` | `13:CA95` | Patch at the fixed anchor. |
| `13:CA99` | `7E D1` | `13` | `13:D17E` | `13:CA98` | Four effect calls. |
| `13:CA9C` | `B7 CE` | `13` | `13:CEB7` | `13:CA9B` | Retire the nozzle. |
| `13:CABB` | `FB D6 04` | encoded | `04:D6FB` | `13:CABA` | Earlier destruction burst. |
| `13:D017` | `11 C4 02` | encoded | `02:C411` | `13:D016` | Generic patcher. |
| `02:C4C9` | `EF C4` | `02` | `02:C4EF` | `02:C4C8` | Display selection. |
| `02:D9CE` | `59 D8 02` | encoded | `02:D859` | `02:D9CD` | Effect pool allocator. |
| `13:D181` | `C0 D9 02` | encoded | `02:D9C0` | `13:D180` | Effect ID $2B. |
| `13:D187` | `C0 D9 02` | encoded | `02:D9C0` | `13:D186` | Effect ID $2B. |
| `13:D18D` | `C0 D9 02` | encoded | `02:D9C0` | `13:D18C` | Effect ID $2B. |
| `13:D193` | `C0 D9 02` | encoded | `02:D9C0` | `13:D192` | Effect ID $2B. |
| `05:E7D7` | `A6 EE` | `05` | `05:EEA6` | `02:C433` | Background patch $0E. Two $88 commands with Y offsets 0 and 16 address the cells at $05:F01C and $05:F024. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `05:E74D` | `02E74D` | `02:C42F` | 1 | 2 | 2 | 2 | Operand `05:E739`, first byte index 20. Stage displacement. |
| `05:E7D7` | `02E7D7` | `02:C433` | 1 | 2 | 2 | 2 | Operand `05:E739`, first byte index 158. Local patch pointer. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 13:CA89

Nozzle destruction clock.

```asm
; Source    M   X   Instruction       Interpretation
13:CA89   8   8   DEC $39           ; Decrement first. Starting at zero wraps to $FF and takes the nonfinal path.
13:CA8B   8   8   BNE $13:CA9F
13:CA8D   8   8   LDA #$03
13:CA8F   8   8   STA $7FCD90       ; Publish the cancellation request before writing tiles.
13:CA93   8   8   LDY #$0E          ; The stage patch selector is $0E, separate from all four effect subtypes.
13:CA95   8   8   JSR $D002
13:CA98   8   8   JSR $D17E
13:CA9B   8   8   JSR $CEB7         ; Run retirement even when the fourth attempt returned carry set.
13:CA9E   8   8   RTS
```

### 13:CA9F

Separate nonfinal branch.

```asm
; Source    M   X   Instruction       Interpretation
13:CA9F   8   8   REP #$20
13:CAA1  16   8   LDA #$000F
13:CAA4  16   8   STA $0000         ; Seed two masks of 15, two offsets of 8 and an interval mask of 7.
13:CAA7  16   8   STA $0002
13:CAAA  16   8   LDA #$0008
13:CAAD  16   8   STA $0004
13:CAB0  16   8   STA $0006
13:CAB3  16   8   SEP #$20
13:CAB5   8   8   LDA #$07
13:CAB7   8   8   STA $0008
13:CABA   8   8   JSL $04D6FB       ; Use the ordinary repeated burst service until expiry.
13:CABE   8   8   RTS
```

### 13:D002

Fixed background patch anchor.

```asm
; Source    M   X   Instruction       Interpretation
13:D002   8   8   REP #$20
13:D004  16   8   LDA #$0F90
13:D007  16   8   STA $002C         ; X=$0F90 corresponds to 144 pixels into the background room.
13:D00A  16   8   LDA #$0538
13:D00D  16   8   STA $002E         ; Y=$0538 lies eight pixels inside the 16-pixel row beginning at $0530.
13:D010  16   8   AND #$00FF
13:D013  16   8   SEP #$20
13:D015   8   8   TYA               ; Transfer selector $0E to A low. B is zero after masking.
13:D016   8   8   JSL $02C411       ; The generic patcher restores the record D and DBR, leaving absolute scratch $0000..03 updated.
13:D01A   8   8   RTS
```

### 02:C41A

Stage and patch lookup after doubling the selector.

```asm
; Source    M   X   Instruction       Interpretation
02:C41A   8   8   PHD
02:C41B   8   8   PHB
02:C41C   8   8   LDA #$05
02:C41E   8   8   PHA
02:C41F   8   8   PLB               ; Use bank $05 for the directory and data.
02:C420   8   8   PEA $0000
02:C423   8   8   PLD
02:C424   8   8   REP #$31
02:C426  16  16   LDA $1FAE
02:C429  16  16   AND #$00FF
02:C42C  16  16   ASL A
02:C42D  16  16   TAX
02:C42E  16  16   TYA
02:C42F  16  16   ADC $E739,X       ; Add relative offset $0082 to byte index $001C.
02:C432  16  16   TAX
02:C433  16  16   LDA $E739,X       ; The resulting directory word at $05:E7D7 selects $EEA6.
02:C436  16  16   STA $20
```

### 02:C4C2

Cell write loop.

```asm
; Source    M   X   Instruction       Interpretation
02:C4C2  16  16   LDA ($24)
02:C4C4  16  16   STA $7E2800,X     ; At scene 7 these two rows begin at $7E:B472 and $7E:B492.
02:C4C8  16  16   JSR $C4EF         ; Check display work after changing the in-memory map.
02:C4CB  16  16   INC $24
02:C4CD  16  16   INC $24
02:C4CF  16  16   PHX
02:C4D0  16  16   LDX $1FEA
02:C4D3  16  16   LDA $00,X         ; The selected axis is horizontal, so the repeated step updates scratch $0000.
02:C4D5  16  16   CLC
02:C4D6  16  16   ADC #$0010        ; Increment after the last cell too. Final X scratch is $0FD0.
02:C4D9  16  16   STA $00,X
02:C4DB  16  16   PLX
02:C4DC  16  16   DEC $0A
02:C4DE  16  16   BNE $02:C4AE
```

### 13:D17E

Four independent requests.

```asm
; Source    M   X   Instruction       Interpretation
13:D17E   8   8   LDA #$0D
13:D180   8   8   JSL $02D9C0       ; First vacancy receives subtype $0D.
13:D184   8   8   LDA #$0C
13:D186   8   8   JSL $02D9C0       ; The remaining three calls each reload $0C.
13:D18A   8   8   LDA #$0C
13:D18C   8   8   JSL $02D9C0
13:D190   8   8   LDA #$0C
13:D192   8   8   JSL $02D9C0       ; There is no short circuit. Only the final carry escapes.
13:D196   8   8   RTS               ; Return M8/X8. Y, D and DBR survive. Last success gives A low=$0C, X low of its slot and C clear. Last failure gives A low=1, X low=$18 and C set.
```

### 02:D9C0

Shared $2B constructor.

```asm
; Source    M   X   Instruction       Interpretation
02:D9C0   8   8   PHP               ; Save status, including widths. The calling LDA gives N=Z=0.
02:D9C1   8   8   SEP #$20
02:D9C3   8   8   REP #$10
02:D9C5   8  16   STA $0002         ; Publish subtype and ID before attempting allocation.
02:D9C8   8  16   LDA #$2B
02:D9CA   8  16   STA $0003
02:D9CD   8  16   JSL $02D859       ; Forty 32-byte slots begin at $1818. An occupied header in either byte prevents reuse.
02:D9D1   8  16   BNE $02:DA18
```

### 02:D9D3

Successful constructor.

```asm
; Source    M   X   Instruction       Interpretation
02:D9D3   8  16   LDA #$01
02:D9D5   8  16   STA $0000,X
02:D9D8   8  16   LDA $16           ; Inherit parent +$16 and +$18.
02:D9DA   8  16   STA $0016,X
02:D9DD   8  16   LDA $18
02:D9DF   8  16   STA $0018,X
02:D9E2   8  16   LDA $0000         ; Scratch low byte $D0 becomes effect +$12.
02:D9E5   8  16   STA $0012,X
02:D9E8   8  16   LDA $0003
02:D9EB   8  16   STA $000A,X
02:D9EE   8  16   LDA $0002
02:D9F1   8  16   STA $000B,X
02:D9F4   8  16   LDA $0001
02:D9F7   8  16   AND #$C0          ; The two high bits of $0F are clear. XOR therefore preserves the full nozzle attribute.
02:D9F9   8  16   EOR $11
02:D9FB   8  16   STA $0011,X
02:D9FE   8  16   REP #$20
02:DA00  16  16   STZ $000C
02:DA03  16  16   LDA $05           ; The effect position is the nozzle integer position, independent of the patch anchor.
02:DA05  16  16   STA $0005,X
02:DA08  16  16   LDA $08
02:DA0A  16  16   STA $0008,X
02:DA0D  16  16   SEP #$20
02:DA0F   8  16   LDA $0002
02:DA12   8  16   STX $0002         ; Replace both scratch bytes with the selected slot word.
02:DA15   8  16   PLP
```

### 02:DA16

Success return.

```asm
; Source    M   X   Instruction       Interpretation
02:DA16   8   8   CLC               ; Restore the caller widths first, then clear carry.
02:DA17   8   8   RTL
```

### 02:DA18

Failure restore.

```asm
; Source    M   X   Instruction       Interpretation
02:DA18   8  16   PLP               ; Scratch still contains $2B0C after the final unsuccessful call.
```

### 02:DA19

Failure return.

```asm
; Source    M   X   Instruction       Interpretation
02:DA19   8   8   SEC               ; Set carry explicitly after restoring status.
02:DA1A   8   8   RTL
```

### 13:CEB7

Child retirement.

```asm
; Source    M   X   Instruction       Interpretation
13:CEB7   8   8   LDA #$04
13:CEB9   8   8   STA $01           ; Set main phase 4 and clear both nested states.
13:CEBB   8   8   STZ $02
13:CEBD   8   8   STZ $03
13:CEBF   8   8   LDA #$04
13:CEC1   8   8   STA $3B           ; Start retirement at offset 4. Carry still describes only the final effect.
13:CEC3   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-actor-5a.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-actor-hamma-hamma.md`
- `docs/parity/native-code/x3/x3-shared-13cfe6.md`
- `tools/parity/native_layouts.py`
- `XSharp.Bosses.X3/PressDisposer.cs`
- `XSharp.Bosses.X3/PressDisposerPart.cs`
- `XSharp.Bosses.X3/Controllers/PressDisposerControl.cs`

## Open questions

- Regression. test_x3_banks13_3f.py loads the original stage 10 background, supplies chamber scroll and the terminal nozzle visit, checks both rows and slot fields, then varies free capacity from zero through four. The fixture proves the in-memory patch, independently of the display queue or rendered scene.
- PressDisposer.SetNozzle uses the same eight open IDs and the same eight original closed IDs in this room. PressDisposerPart emits repeated bursts in Breaking and returns in Broken. Its nozzle branch does not express these four terminal $2B requests. Trace any generic effect handling and controller ordering before treating their omission as visible.

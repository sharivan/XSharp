# X1 — Stage five actor $48, player attributes, lift path and group-seven handoff

X1 USA v1.0, $87:C242 at headerless file offset $03C242. The same player attribute update runs on both arms of the checkpoint branch in x1-shared-849ff2. It sets bit five unconditionally and replaces bit four with the result of $1500 <= player X < $1920. Subsequent phases clear bit four, move the actor through three segments, execute eleven map commands and restore bit four. The stage placement at $85:948E is (5632, 208). Setup puts the actual actor at (6208, 352).

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$01 | 3 | Three nested even offsets. | `87:C07A`, `87:C0B4`, `87:C103`, `87:C171`, `87:C1FE` |
| Actor direct page | +$05 | 2 | Integer X. | `87:C0A1`, `87:C16C` |
| Actor direct page | +$08 | 2 | Integer Y. | `87:C0A6`, `87:C0C3`, `87:C0FA` |
| Actor direct page | +$0F | 1 | Signed pose marker. | `87:C121` |
| Actor direct page | +$1A | 4 | Two speeds, horizontal then upward. | `87:C09C`, `87:C22F`, `87:C234` |
| Actor direct page | +$20 | 2 | Collision descriptor. | `87:C0AB`, `87:C12E` |
| Actor direct page | +$2C | 1 | Contact latch. | `87:C0AE`, `87:C0B9`, `87:C0D6` |
| Actor direct page | +$33 | 2 | Saved Y, then duration, then low delay and high command. | `87:C0FC`, `87:C14F`, `87:C22A`, `87:C157`, `87:C1AF`, `87:C1CC` |
| Actor direct page | +$35 | 1 | Next motion row offset. | `87:C13E`, `87:C217`, `87:C23D` |
| Low WRAM | $0000 | 6 | Scratch. Masked attributes or effect masks, bias and intermediate coordinates. | `87:C25E`, `87:C292`, `87:C336`, `87:C339`, `87:C341` |
| Low WRAM | $0040 | 1 | Wait for zero after group request. | `87:C1F7` |
| Low WRAM | $0BAD | 2 | Integer player X. | `87:C227`, `87:C246` |
| Low WRAM | $0BB0 | 2 | Integer player Y. | `87:C151` |
| Low WRAM | $0BB9 | 1 | Player attributes. | `87:C259`, `87:C265`, `87:C114`, `87:C1D6` |
| Low WRAM | $0C0C | 1 | Player +$64. | `87:C0DE`, `87:C1D9` |
| Low WRAM | $0C11 | 1 | Player +$69. | `87:C162` |
| Low WRAM | $1E5E | 4 | Requested X bounds. | `87:C133`, `87:C139` |
| Low WRAM | $1E68 | 2 | Requested minimum Y. | `87:C193` |
| Low WRAM | $1E6E | 2 | Requested maximum Y. | `87:C199` |
| Low WRAM | $1F08 | 1 | Requested group. | `87:C1EF` |
| Low WRAM | $1F81 | 1 | Checkpoint. | `87:C0E3` |
| Group $29 at $AF:B790 | +$0004 | 2 | Selector $02. Add the word to the group base for $AF:B7C7. Initial duration 4, marker $00 and image $03. | `87:C093` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `87:C07F` | `85 C0` | `87` | `87:C085` | `87:C07C` | Offset $00. Setup. |
| `87:C081` | `AE C0` | `87` | `87:C0AE` | `87:C07C` | Offset $02. Active. |
| `87:C083` | `11 C2` | `87` | `87:C211` | `87:C07C` | Offset $04. Release. |
| `87:C0D0` | `D6 C0` | `87` | `87:C0D6` | `87:C0B6` | Offset $00. Contact. |
| `87:C0D2` | `03 C1` | `87` | `87:C103` | `87:C0B6` | Offset $02. Transport. |
| `87:C0D4` | `71 C1` | `87` | `87:C171` | `87:C0B6` | Offset $04. Arrival. |
| `87:C108` | `0E C1` | `87` | `87:C10E` | `87:C105` | Offset $00. Start. |
| `87:C10A` | `1D C1` | `87` | `87:C11D` | `87:C105` | Offset $02. Tick. |
| `87:C10C` | `57 C1` | `87` | `87:C157` | `87:C105` | Offset $04. Move. |
| `87:C176` | `80 C1` | `87` | `87:C180` | `87:C173` | Offset $00. Arrival. |
| `87:C178` | `A3 C1` | `87` | `87:C1A3` | `87:C173` | Offset $02. Wait. |
| `87:C17A` | `B2 C1` | `87` | `87:C1B2` | `87:C173` | Offset $04. Map. |
| `87:C17C` | `E5 C1` | `87` | `87:C1E5` | `87:C173` | Offset $06. Group. |
| `87:C17E` | `F7 C1` | `87` | `87:C1F7` | `87:C173` | Offset $08. Allocate. |
| `87:C0A9` | `9C D2` | `86` | `86:D29C` | `87:C0A8` | Collision descriptor. |
| `87:C12C` | `A0 D2` | `86` | `86:D2A0` | `87:C12B` | Collision descriptor. |
| `87:C086` | `7D 82 82` | encoded | `82:827D` | `87:C085` | Standard actor setup. ID $48 gives group $29 and resource $26 from $86:A672. |
| `87:C094` | `07 8F 84` | encoded | `84:8F07` | `87:C093` | Selector two. |
| `87:C0B1` | `D0 D7 82` | encoded | `82:D7D0` | `87:C0B0` | Resolve player contact first. |
| `87:C0BE` | `0E C7 82` | encoded | `82:C70E` | `87:C0BD` | Carry integer displacement only for a nonzero latch. |
| `87:C0CD` | `8F 80 82` | encoded | `82:808F` | `87:C0CC` | Use normal presentation gate at or above 288. |
| `87:C0E7` | `F2 9F 84` | encoded | `84:9FF2` | `87:C0E6` | Request player $46. |
| `87:C0EB` | `5F C3` | `87` | `87:C35F` | `87:C0EA` | Clear other main actors. |
| `87:C0EE` | `8B A2 84` | encoded | `84:A28B` | `87:C0ED` | Clear projectiles. |
| `87:C0F2` | `A7 A2 84` | encoded | `84:A2A7` | `87:C0F1` | Selective weapon and charge-effect reset. |
| `87:C101` | `42 C2` | `87` | `87:C242` | `87:C100` | Both paths set player attributes before returning to $C0B9. |
| `87:C11A` | `33 A3 84` | encoded | `84:A333` | `87:C119` | Vertical shake duration 16 with default settings. |
| `87:C11E` | `EA 8E 84` | encoded | `84:8EEA` | `87:C11D` | Tick before checking the marker. |
| `87:C141` | `15 C2` | `87` | `87:C215` | `87:C140` | Install first velocity and duration. No motion on this visit. |
| `87:C15C` | `15 C2` | `87` | `87:C215` | `87:C15B` | Advance the motion row on zero. |
| `87:C16D` | `0A 82 82` | encoded | `82:820A` | `87:C16C` | Add horizontal 8.8 speed and subtract upward 8.8 speed from the 16.8 coordinates. |
| `87:C18B` | `1A A3 84` | encoded | `84:A31A` | `87:C18A` | Horizontal shake duration 120, amplitude five, period two. |
| `87:C1BD` | `A2 88 80` | encoded | `80:88A2` | `87:C1BC` | CPU request $21. |
| `87:C1C1` | `AA C2` | `87` | `87:C2AA` | `87:C1C0` | First packet, up to four small effects. |
| `87:C1C4` | `69 C2` | `87` | `87:C269` | `87:C1C3` | Second packet, up to another four even if the first ran out. |
| `87:C1C9` | `00 80 84` | encoded | `84:8000` | `87:C1C8` | Map command from +$34, no offsets. |
| `87:C1F3` | `87 B0 80` | encoded | `80:B087` | `87:C1F2` | Submit group using the scheduler wrapper. |
| `87:C201` | `21 83 82` | encoded | `82:8321` | `87:C200` | Seek one main slot. Failure spends the request. |
| `87:C212` | `98 83 82` | encoded | `82:8398` | `87:C211` | Release even if $52 allocation failed. |
| `87:C2B0` | `D3 82 82` | encoded | `82:82D3` | `87:C2AF` | Claim a small slot. Stop this packet on failure. |
| `87:C2BE` | `86 90 84` | encoded | `84:9086` | `87:C2BD` | One draw per accepted $2B. |
| `87:C2E3` | `20 C3` | `87` | `87:C320` | `87:C2E2` | Jitter on both axes. |
| `87:C2EF` | `D3 82 82` | encoded | `82:82D3` | `87:C2EE` | Repeat allocation. |
| `87:C315` | `20 C3` | `87` | `87:C320` | `87:C314` | Draw twice even with both masks zero. Y is fixed at $B0. |
| `87:C275` | `D3 82 82` | encoded | `82:82D3` | `87:C274` | Try up to four small slots. Exit on first failure. |
| `87:C29F` | `20 C3` | `87` | `87:C320` | `87:C29E` | Jitter on both axes. |
| `87:C321` | `86 90 84` | encoded | `84:9086` | `87:C320` | Vertical draw. |
| `87:C333` | `86 90 84` | encoded | `84:9086` | `87:C332` | Horizontal draw. |
| `AF:A07B` | `90 B7 AF` | encoded | `AF:B790` | `87:C093` | Group $29. Each selector addresses a relative word from this base. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:D2A4` | `0352A4` | `87:C145` | 4 | 1 | 2 | 5 | DBR $86. Markers zero through three. Read a word but use only the low byte, overlapping the next duration at marker three. |
| `86:D2A8` | `0352A8` | `87:C219`, `87:C22C`, `87:C231` | 3 | 6 | 2 + 2 + 2 | 18 | DBR $86. Duration, horizontal speed and upward speed, indexed at zero, six and twelve. |
| `86:D2BA` | `0352BA` | `87:C219` | 1 | 2 | 2 | 2 | Operand `86:D2A8`, first byte index 18. End word $FFFF. No speed reads at this index. |
| `86:D2BC` | `0352BC` | `87:C354` | 22 | 2 | 2 | 44 | DBR $86. Eleven pairs for commands ten through twenty. For zero-based row i, left = $17D0 - 16i, right = $17E0 + 16i. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 87:C07A

Main actor D, DBR $86, M8/X8, binary arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
87:C07A   8   8   LDX $01
87:C07C   8   8   JMP ($C07F,X)     ; Three even offsets.
```

### 87:C085

Primary zero.

```asm
; Source    M   X   Instruction       Interpretation
87:C085   8   8   JSL $82827D       ; Standard actor setup. ID $48 gives group $29 and resource $26 from $86:A672.
87:C089   8   8   LDA #$04
87:C08B   8   8   STA $12
87:C08D   8   8   LDA #$40
87:C08F   8   8   TSB $11           ; Set facing.
87:C091   8   8   LDA #$02
87:C093   8   8   JSL $848F07       ; Selector two.
87:C097   8   8   REP #$20
87:C099  16   8   LDA #$0100
87:C09C  16   8   STA $1C           ; Upward one pixel per movement.
87:C09E  16   8   LDA #$1840
87:C0A1  16   8   STA $05           ; Replace placement X.
87:C0A3  16   8   LDA #$0160
87:C0A6  16   8   STA $08           ; Replace placement Y.
87:C0A8  16   8   LDA #$D29C
87:C0AB  16   8   STA $20           ; Collision descriptor in bank $86.
87:C0AD  16   8   RTL               ; Initializer leaves M16/X8. The branch from $C0CA returns with M8/X8.
```

### 87:C0AE

Primary two, fresh platform contact per visit as in x1-checkpoint-loader.

```asm
; Source    M   X   Instruction       Interpretation
87:C0AE   8   8   STZ $2C
87:C0B0   8   8   JSL $82D7D0       ; Resolve player contact first.
87:C0B4   8   8   LDX $02
87:C0B6   8   8   JSR ($C0D0,X)     ; Secondary phase via short call.
```

### 87:C0B9

After any secondary phase.

```asm
; Source    M   X   Instruction       Interpretation
87:C0B9   8   8   LDA $2C
87:C0BB   8   8   BEQ $87:C0C1
87:C0BD   8   8   JSL $82C70E       ; Carry integer displacement only for a nonzero latch.
87:C0C1   8   8   REP #$20
87:C0C3  16   8   LDA $08
87:C0C5  16   8   CMP #$0120
87:C0C8  16   8   SEP #$20
87:C0CA   8   8   BCC $87:C0AD      ; Skip presentation when unsigned actor Y is below 288.
87:C0CC   8   8   JML $82808F       ; Use normal presentation gate at or above 288.
```

### 87:C0D6

Secondary zero. Reuse x1-shared-849ff2 and x1-shared-84a2a7 for the player hold and reset details.

```asm
; Source    M   X   Instruction       Interpretation
87:C0D6   8   8   LDA $2C
87:C0D8   8   8   BEQ $87:C100      ; Skip setup on zero contact.
87:C0DA   8   8   LDA #$02
87:C0DC   8   8   STA $02
87:C0DE   8   8   STA $0C0C         ; Set player +$64.
87:C0E1   8   8   LDA #$02
87:C0E3   8   8   STA $1F81         ; Select checkpoint two.
87:C0E6   8   8   JSL $849FF2       ; Request player $46.
87:C0EA   8   8   JSR $C35F         ; Clear other main actors.
87:C0ED   8   8   JSL $84A28B       ; Clear projectiles.
87:C0F1   8   8   JSL $84A2A7       ; Selective weapon and charge-effect reset.
87:C0F5   8   8   INC $1F41
87:C0F8   8   8   REP #$20
87:C0FA  16   8   LDA $08
87:C0FC  16   8   STA $33           ; Save actor integer Y.
87:C0FE  16   8   SEP #$20
87:C100   8   8   JMP $C242         ; Both paths set player attributes before returning to $C0B9.
```

### 87:C242

Player X interval. This tail reuses the return address from $C0B6.

```asm
; Source    M   X   Instruction       Interpretation
87:C242   8   8   REP #$20
87:C244  16   8   LDX #$20
87:C246  16   8   LDA $0BAD
87:C249  16   8   CMP #$1500        ; Compare unsigned integer X.
87:C24C  16   8   BCC $87:C257      ; Below $1500, use $20.
87:C24E  16   8   LDX #$30          ; Inside, use $30.
87:C250  16   8   CMP #$1920
87:C253  16   8   BCC $87:C257      ; Exclude $1920.
87:C255  16   8   LDX #$20
87:C257  16   8   SEP #$20
87:C259   8   8   LDA $0BB9
87:C25C   8   8   AND #$CF          ; Retain the six unrelated bits.
87:C25E   8   8   STA $0000         ; Low WRAM scratch, independent of D.
87:C261   8   8   TXA
87:C262   8   8   ORA $0000
87:C265   8   8   STA $0BB9         ; Publish.
87:C268   8   8   RTS               ; M8/X8. X is $20 or $30. Low A is the new byte. Z clear, N its sign, C set only at X coordinate >= $1920. V, Y, D and DBR preserved.
```

### 87:C103

Secondary two.

```asm
; Source    M   X   Instruction       Interpretation
87:C103   8   8   LDX $03
87:C105   8   8   JMP ($C108,X)     ; Three inner phases.
```

### 87:C10E

Set up and advance the same visit.

```asm
; Source    M   X   Instruction       Interpretation
87:C10E   8   8   LDA #$02
87:C110   8   8   STA $03
87:C112   8   8   LDA #$10
87:C114   8   8   TRB $0BB9         ; Remove bit four.
87:C117   8   8   LDA #$10
87:C119   8   8   JSL $84A333       ; Vertical shake duration 16 with default settings.
87:C11D   8   8   JSL $848EEA       ; Tick before checking the marker.
87:C121   8   8   LDX $0F
87:C123   8   8   BPL $87:C143      ; Nonnegative marker indexes the drop table.
87:C125   8   8   LDA #$04
87:C127   8   8   STA $03
87:C129   8   8   REP #$20
87:C12B  16   8   LDA #$D2A0
87:C12E  16   8   STA $20           ; New collision descriptor.
87:C130  16   8   LDA #$1760
87:C133  16   8   STA $1E5E         ; Align requested X bounds at $1760.
87:C136  16   8   LDA #$1760
87:C139  16   8   STA $1E60
87:C13C  16   8   SEP #$20
87:C13E   8   8   STZ $35           ; Reset motion offset.
87:C140   8   8   JMP $C215         ; Install first velocity and duration. No motion on this visit.
```

### 87:C143

Nonnegative marker.

```asm
; Source    M   X   Instruction       Interpretation
87:C143   8   8   REP #$21          ; Word A and clear carry.
87:C145  16   8   LDA $D2A4,X       ; Word read, byte index. Only its low byte survives.
87:C148  16   8   AND #$00FF
87:C14B  16   8   EOR #$FFFF
87:C14E  16   8   INC A
87:C14F  16   8   ADC $33           ; Saved Y minus 0, 5, 9 or 13. No carry-changing instruction since REP.
87:C151  16   8   STA $0BB0         ; Replace integer player Y only.
87:C154  16   8   SEP #$20
87:C156   8   8   RTS
```

### 87:C157

Motion countdown.

```asm
; Source    M   X   Instruction       Interpretation
87:C157   8   8   DEC $33           ; Predecrement the low byte.
87:C159   8   8   BNE $87:C16C
87:C15B   8   8   JSR $C215         ; Advance the motion row on zero.
87:C15E   8   8   BPL $87:C16C      ; A valid replacement row applies immediately. Negative ends movement.
87:C160   8   8   LDA #$40
87:C162   8   8   STA $0C11         ; Store $40 to player +$69.
87:C165   8   8   LDA #$04
87:C167   8   8   STA $02           ; Enter secondary four and reset its inner offset.
87:C169   8   8   STZ $03
87:C16B   8   8   RTS
```

### 87:C16C

Advance one step.

```asm
; Source    M   X   Instruction       Interpretation
87:C16C   8   8   JSL $82820A       ; Add horizontal 8.8 speed and subtract upward 8.8 speed from the 16.8 coordinates.
87:C170   8   8   RTS
```

### 87:C215

Motion row loader.

```asm
; Source    M   X   Instruction       Interpretation
87:C215   8   8   REP #$20
87:C217  16   8   LDX $35
87:C219  16   8   LDA $D2A8,X       ; Duration word at offset 0, 6, 12 or the negative end word at 18.
87:C21C  16   8   BMI $87:C23F      ; Negative returns with N still set.
87:C21E  16   8   CMP #$0001
87:C221  16   8   BNE $87:C22A      ; None of the three durations equals one.
87:C223  16   8   LDA #$1840
87:C226  16   8   SEC
87:C227  16   8   SBC $0BAD         ; Alternative computes $1840 minus player X.
87:C22A  16   8   STA $33           ; Save a word even though DEC uses one byte.
87:C22C  16   8   LDA $D2AA,X
87:C22F  16   8   STA $1A           ; Horizontal 0, -2, 0 pixels.
87:C231  16   8   LDA $D2AC,X
87:C234  16   8   STA $1C           ; Upward 1, 0, 1 pixels.
87:C236  16   8   SEP #$20
87:C238   8   8   LDA $35
87:C23A   8   8   CLC
87:C23B   8   8   ADC #$06          ; Valid offsets leave N clear after adding six.
87:C23D   8   8   STA $35
87:C23F   8   8   SEP #$20
87:C241   8   8   RTS               ; M8/X8. Caller tests N.
```

### 87:C171

Secondary four.

```asm
; Source    M   X   Instruction       Interpretation
87:C171   8   8   LDX $03
87:C173   8   8   JMP ($C176,X)     ; Five inner phases.
```

### 87:C180

Arrival.

```asm
; Source    M   X   Instruction       Interpretation
87:C180   8   8   LDA #$02
87:C182   8   8   STA $03
87:C184   8   8   LDX #$05
87:C186   8   8   LDY #$02
87:C188   8   8   LDA #$78
87:C18A   8   8   JSL $84A31A       ; Horizontal shake duration 120, amplitude five, period two.
87:C18E   8   8   REP #$20
87:C190  16   8   LDA #$002F
87:C193  16   8   STA $1E68         ; Request both Y limits at 47.
87:C196  16   8   LDA #$002F
87:C199  16   8   STA $1E6E
87:C19C  16   8   SEP #$20
87:C19E   8   8   LDA #$3C
87:C1A0   8   8   STA $33           ; Delay 60.
87:C1A2   8   8   RTS
```

### 87:C1A3

Wait.

```asm
; Source    M   X   Instruction       Interpretation
87:C1A3   8   8   DEC $33
87:C1A5   8   8   BNE $87:C1B1
87:C1A7   8   8   INC $33           ; At zero seed one.
87:C1A9   8   8   LDA #$04
87:C1AB   8   8   STA $03
87:C1AD   8   8   LDA #$0A
87:C1AF   8   8   STA $34           ; First map command ten.
87:C1B1   8   8   RTS
```

### 87:C1B2

Change the map.

```asm
; Source    M   X   Instruction       Interpretation
87:C1B2   8   8   DEC $33
87:C1B4   8   8   BNE $87:C1E4
87:C1B6   8   8   LDA #$06
87:C1B8   8   8   STA $33           ; Reset to six.
87:C1BA   8   8   LDA #$21
87:C1BC   8   8   JSL $8088A2       ; CPU request $21.
87:C1C0   8   8   JSR $C2AA         ; First packet, up to four small effects.
87:C1C3   8   8   JSR $C269         ; Second packet, up to another four even if the first ran out.
87:C1C6   8   8   LDA $34
87:C1C8   8   8   JSL $848000       ; Map command from +$34, no offsets.
87:C1CC   8   8   INC $34
87:C1CE   8   8   LDA $34
87:C1D0   8   8   CMP #$15
87:C1D2   8   8   BNE $87:C1E4      ; Stop after command 20.
87:C1D4   8   8   LDA #$10
87:C1D6   8   8   TSB $0BB9         ; Restore bit four regardless of current player X.
87:C1D9   8   8   STZ $0C0C         ; Clear player +$64.
87:C1DC   8   8   LDA #$06
87:C1DE   8   8   STA $03
87:C1E0   8   8   LDA #$3C
87:C1E2   8   8   STA $33           ; Another delay of 60.
87:C1E4   8   8   RTS
```

### 87:C1E5

Resource handoff.

```asm
; Source    M   X   Instruction       Interpretation
87:C1E5   8   8   DEC $33
87:C1E7   8   8   BNE $87:C1F6
87:C1E9   8   8   LDA #$08
87:C1EB   8   8   STA $03
87:C1ED   8   8   LDA #$07
87:C1EF   8   8   STA $1F08         ; Set group seven.
87:C1F2   8   8   JSL $80B087       ; Submit group using the scheduler wrapper.
87:C1F6   8   8   RTS
```

### 87:C1F7

Wait until $0040 is zero.

```asm
; Source    M   X   Instruction       Interpretation
87:C1F7   8   8   LDA $0040
87:C1FA   8   8   BNE $87:C210
87:C1FC   8   8   LDA #$04
87:C1FE   8   8   STA $01           ; Commit primary four before allocation.
87:C200   8   8   JSL $828321       ; Seek one main slot. Failure spends the request.
```

### 87:C204

Allocator returns M8/X16.

```asm
; Source    M   X   Instruction       Interpretation
87:C204   8  16   BNE $87:C20E
87:C206   8  16   INC $0000,X       ; Activate.
87:C209   8  16   LDA #$52
87:C20B   8  16   STA $000A,X       ; Set ID $52, Storm Eagle as in x1-pool-f793-24. No coordinate stores.
87:C20E   8  16   SEP #$10
```

### 87:C210

Busy or finished.

```asm
; Source    M   X   Instruction       Interpretation
87:C210   8   8   RTS               ; RTS.
```

### 87:C211

Primary four.

```asm
; Source    M   X   Instruction       Interpretation
87:C211   8   8   JML $828398       ; Release even if $52 allocation failed.
```

### 87:C2AA

First packet.

```asm
; Source    M   X   Instruction       Interpretation
87:C2AA   8   8   REP #$10
87:C2AC   8  16   LDY #$0001        ; Indices one then zero.
87:C2AF   8  16   JSL $8282D3       ; Claim a small slot. Stop this packet on failure.
87:C2B3   8  16   BNE $87:C31D
87:C2B5   8  16   INC $0000,X
87:C2B8   8  16   LDA #$2B
87:C2BA   8  16   STA $000A,X
87:C2BD   8  16   JSL $849086       ; One draw per accepted $2B.
87:C2C1   8  16   AND #$07
87:C2C3   8  16   CLC
87:C2C4   8  16   ADC #$3C
87:C2C6   8  16   ORA #$80
87:C2C8   8  16   STA $000B,X       ; Subtype $BC..$C3.
87:C2CB   8  16   LDA #$30
87:C2CD   8  16   STA $0011,X
87:C2D0   8  16   PHY
87:C2D1   8  16   REP #$20
87:C2D3  16  16   LDA #$007F
87:C2D6  16  16   STA $0000
87:C2D9  16  16   STZ $0002
87:C2DC  16  16   LDA #$000F
87:C2DF  16  16   STA $0004
87:C2E2  16  16   JSR $C320         ; Jitter on both axes.
87:C2E5  16  16   SEP #$20
87:C2E7   8  16   PLY
87:C2E8   8  16   DEY
87:C2E9   8  16   BPL $87:C2AF
87:C2EB   8  16   LDY #$0001        ; Start the second pair.
87:C2EE   8  16   JSL $8282D3       ; Repeat allocation.
87:C2F2   8  16   BNE $87:C31D
87:C2F4   8  16   INC $0000,X
87:C2F7   8  16   LDA #$10
87:C2F9   8  16   STA $000A,X
87:C2FC   8  16   ASL A
87:C2FD   8  16   STA $000B,X       ; ID $10, subtype $20.
87:C300   8  16   LDA #$30
87:C302   8  16   STA $0011,X
87:C305   8  16   PHY
87:C306   8  16   REP #$20
87:C308  16  16   STZ $0000
87:C30B  16  16   LDA #$0040
87:C30E  16  16   STA $0002
87:C311  16  16   STZ $0004
87:C314  16  16   JSR $C320         ; Draw twice even with both masks zero. Y is fixed at $B0.
87:C317  16  16   SEP #$20
87:C319   8  16   PLY
87:C31A   8  16   DEY
87:C31B   8  16   BPL $87:C2EE
```

### 87:C31D

Packet exit.

```asm
; Source    M   X   Instruction       Interpretation
87:C31D   8  16   SEP #$10          ; Restore byte indexes.
87:C31F   8   8   RTS
```

### 87:C269

Second packet.

```asm
; Source    M   X   Instruction       Interpretation
87:C269   8   8   REP #$10
87:C26B   8  16   LDA #$04
87:C26D   8  16   STA $7F830A       ; Always set $7F:830A to four.
87:C271   8  16   LDY #$0003        ; Indices three through zero.
87:C274   8  16   JSL $8282D3       ; Try up to four small slots. Exit on first failure.
87:C278   8  16   BNE $87:C2A7
87:C27A   8  16   INC $0000,X
87:C27D   8  16   LDA #$10
87:C27F   8  16   STA $000A,X
87:C282   8  16   LDA #$1C
87:C284   8  16   STA $000B,X       ; ID $10, subtype $1C.
87:C287   8  16   LDA #$30
87:C289   8  16   STA $0011,X
87:C28C   8  16   PHY
87:C28D   8  16   REP #$20
87:C28F  16  16   LDA #$007F
87:C292  16  16   STA $0000
87:C295  16  16   STZ $0002
87:C298  16  16   LDA #$000F
87:C29B  16  16   STA $0004
87:C29E  16  16   JSR $C320         ; Jitter on both axes.
87:C2A1  16  16   SEP #$20
87:C2A3   8  16   PLY
87:C2A4   8  16   DEY
87:C2A5   8  16   BPL $87:C274
87:C2A7   8  16   SEP #$10          ; Normalize index width.
87:C2A9   8   8   RTS
```

### 87:C320

Small slot X, descending packet index Y, two draws per success.

```asm
; Source    M   X   Instruction       Interpretation
87:C320  16  16   JSL $849086       ; Vertical draw.
87:C324  16  16   AND $0000
87:C327  16  16   CLC
87:C328  16  16   ADC #$0070
87:C32B  16  16   CLC
87:C32C  16  16   ADC $0002
87:C32F  16  16   STA $0008,X       ; Y = $70 + masked draw + vertical bias.
87:C332  16  16   JSL $849086       ; Horizontal draw.
87:C336  16  16   AND $0004
87:C339  16  16   STA $0000
87:C33C  16  16   TYA
87:C33D  16  16   AND #$0001
87:C340  16  16   ASL A
87:C341  16  16   STA $0002         ; Word offset for side. Odd chooses the right column.
87:C344  16  16   LDA $34
87:C346  16  16   AND #$00FF
87:C349  16  16   SEC
87:C34A  16  16   SBC #$000A        ; Command ten through twenty becomes row zero through ten.
87:C34D  16  16   ASL A
87:C34E  16  16   ASL A
87:C34F  16  16   CLC
87:C350  16  16   ADC $0002
87:C353  16  16   TAY               ; Y = four times row plus side offset.
87:C354  16  16   LDA $D2BC,Y       ; Word X base.
87:C357  16  16   CLC
87:C358  16  16   ADC $0000
87:C35B  16  16   STA $0005,X       ; Add zero through fifteen, or zero on subtype $20. Leave both fractional position bytes intact.
87:C35E  16  16   RTS               ; Word A and indexes.
```

## Sources

- `docs/parity/native-code/x1/x1-checkpoint-loader.md`
- `docs/parity/native-code/x1/x1-shared-849ff2.md`
- `docs/parity/native-code/x1/x1-shared-84a2a7.md`
- `docs/parity/native-code/x1/x1-service-84a333.md`
- `docs/parity/native-code/x1/x1-camera-scroll.md`
- `docs/parity/native-code/x1/x1-service-848000.md`
- `docs/parity/native-code/x1/x1-service-80b087.md`
- `docs/parity/native-code/x1/x1-pool-f793-24.md`
- `XSharp/Engine/BaseEngine.cs`
- `tools/parity/test_x1_banks07_08.py`

## Open questions

- Regression case. Count subsequent active visits from one after checkpoint contact. Visit 16 loads the first motion row. Visits 17..79 move upward, 80..159 move left, 160..227 move upward. At 228 the actor is at ($17A0, $00DD) and enters arrival. Map calls occur at 290, 296, ..., 350, then group seven at 410. Even a full small pool cannot suppress the map command. Check $0040 busy, then clear with and without room for $52.
- BaseEngine routes the adjacent X1 IDs $47, $49, $51 and $53 explicitly. That switch has no $48 or $52 entry. The type-two room factory for Storm Eagle is a separate route. A checkpoint restored directly from the physical record cannot test this actor's player bits, animation, occupancy-dependent RNG usage, motion timing or group handoff.
- The visit test substitutes contact, map and scheduler services after the initial checkpoint branch. Measure actual player carry, camera response, $0040 lifetime, placement and child behavior in stage five. Durations count handler visits, not measured video frames. No X2 or X3 equivalent established.

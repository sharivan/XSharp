# X1 — Options repeat delay, opposing directions and paired row redraws

X1 USA v1.0, $80:EE49 at headerless file offset $006E49. The options loop takes new Down before new Up and bypasses the repeat state on either edge. Otherwise the helper arms on a held vertical bit, then looks for a vertical bit shared with the previous sample. On expiry it checks current Up first. A fresh uninterrupted hold moves on loop visits 1, 42, 46 and every fourth visit thereafter. This counts navigation visits, which can be separated by different numbers of waits.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $00A7 | 2 | Raw held word. The navigation helper uses high byte $A8. | `80:81AB`, `80:81BB`, `80:EE55`, `80:EE68`, `80:EE7E` |
| Low WRAM | $00A9 | 2 | Previous raw sample, including high byte $AA. | `80:81AD`, `80:81BE`, `80:EE6A` |
| Low WRAM | $00AB | 2 | Newly pressed raw bits. Vertical mask $0C00, horizontal mask $0300. | `80:81C2`, `80:EAB9`, `80:EBEF`, `80:ECDA`, `80:ECE0` |
| WRAM $7E | $FF80 | 1 | Current row zero through nine after normalization. | `80:EAA2`, `80:EAC4`, `80:EAD3`, `80:EAE4`, `80:EAF0`, `80:EE90` |
| WRAM $7E | $FF81 | 1 | Previous row, used for the normal label. | `80:EAAA`, `80:EAF4`, `80:EAFE` |
| WRAM $7E | $FF84 | 1 | Repeat phase zero or two. | `80:EA37`, `80:EE49`, `80:EE5D`, `80:EE72` |
| WRAM $7E | $FF85 | 1 | Predecrementing repeat timer. Release preserves it. | `80:EA3B`, `80:EE63`, `80:EE77`, `80:EE96` |
| WRAM $7E | $FF86 | 1 | Separate selector cooldown. It advances even on a navigation edge. | `80:EA3F`, `80:EAAE`, `80:EAB5` |
| WRAM $7E | $FFCA | 1 | Mode used to choose one of two normal and selected pairs. | `80:EB0A`, `80:EB28`, `80:EBFB`, `80:EC10`, `80:EC2A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:EE51` | `55 EE` | `80` | `80:EE55` | `80:EE4E` | Offset $00. Arm on a held direction. |
| `80:EE53` | `68 EE` | `80` | `80:EE68` | `80:EE4E` | Offset $02. Continue or disarm. |
| `80:EB54` | `EF EB` | `80` | `80:EBEF` | `80:EB45` | Slot six, mode. |
| `80:EB5A` | `DA EC` | `80` | `80:ECDA` | `80:EB45` | Slot nine, exit. |
| `80:EADA` | `49 EE` | `80` | `80:EE49` | `80:EAD9` | Short call after both raw edge tests. |
| `80:EB19` | `E1 89` | `80` | `80:89E1` | `80:EB18` | Normal label. |
| `80:EB37` | `E1 89` | `80` | `80:89E1` | `80:EB36` | Selected label. |
| `80:EB3A` | `00 81` | `80` | `80:8100` | `80:EB39` | Cooperative wait. |
| `80:EC06` | `E1 89` | `80` | `80:89E1` | `80:EC05` | Selected mode label. |
| `80:EC20` | `E1 89` | `80` | `80:89E1` | `80:EC1F` | Other mode label. |
| `80:ECF3` | `95 89` | `80` | `80:8995` | `80:ECF2` | Display transition. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:BCDB` | `033CDB` | `80:EB03` | 10 | 1 | 1 | 10 | One normal stream selector per previous row. The selected path reads the same table at $80:EB20. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:81A1

First-pad sampling with D zero. This is the upstream producer in the interrupt path.

```asm
; Source    M   X   Instruction       Interpretation
80:81A1   8   8   REP #$30
80:81A3  16  16   LDA $1F48
80:81A6  16  16   AND #$00FF
80:81A9  16  16   BNE $80:81C4      ; When enabled, the gate skips all three updates.
80:81AB  16  16   LDA $A7
80:81AD  16  16   STA $A9           ; Save the last word before sampling.
80:81AF  16  16   LDA $4218
80:81B2  16  16   TAX
80:81B3  16  16   AND #$000F        ; Reject a sample with nonzero low nibble.
80:81B6  16  16   BEQ $80:81BB
80:81B8  16  16   LDX #$0000
80:81BB  16  16   STX $A7           ; Publish held bits.
80:81BD  16  16   TXA
80:81BE  16  16   EOR $A9
80:81C0  16  16   AND $A7
80:81C2  16  16   STA $AB           ; Publish changed bits that are currently set.
```

### 80:EA33

The options initialization in x1-shared-80ecfb supplies A zero, M8/X8, DBR $86 and D zero.

```asm
; Source    M   X   Instruction       Interpretation
80:EA33   8   8   STA $7EFFC9
80:EA37   8   8   STA $7EFF84       ; Start at offset zero.
80:EA3B   8   8   STA $7EFF85       ; Clear both repeat and command timers.
80:EA3F   8   8   STA $7EFF86
```

### 80:EAA0

Existing navigation call site from x1-service-80e596. The bottom of the loop jumps to $EAA6.

```asm
; Source    M   X   Instruction       Interpretation
80:EAA0   8   8   LDA #$00
80:EAA2   8   8   STA $7EFF80       ; Initialize row zero on entry.
80:EAA6   8   8   LDA $7EFF80
80:EAAA   8   8   STA $7EFF81       ; Snapshot the previous row on every visit.
80:EAAE   8   8   LDA $7EFF86
80:EAB2   8   8   BEQ $80:EAB9
80:EAB4   8   8   DEC A             ; Independent selector cooldown saturates at zero.
80:EAB5   8   8   STA $7EFF86
80:EAB9   8   8   LDA $AC
80:EABB   8   8   BIT #$04          ; Down edge takes priority.
80:EABD   8   8   BEQ $80:EACA
80:EABF   8   8   LDA $7EFF80
80:EAC3   8   8   INC A
80:EAC4   8   8   STA $7EFF80
80:EAC8   8   8   BRA $80:EADC      ; Skip both repeat phases without resetting either byte.
```

### 80:EACA

Up edge.

```asm
; Source    M   X   Instruction       Interpretation
80:EACA   8   8   BIT #$08
80:EACC   8   8   BEQ $80:EAD9      ; Only the no-edge path calls the helper.
80:EACE   8   8   LDA $7EFF80
80:EAD2   8   8   DEC A             ; Row zero wraps via $FF.
80:EAD3   8   8   STA $7EFF80
80:EAD7   8   8   BRA $80:EADC
```

### 80:EAD9

Repeat call and negative wrap.

```asm
; Source    M   X   Instruction       Interpretation
80:EAD9   8   8   JSR $EE49         ; No register arguments.
80:EADC   8   8   LDA $7EFF80
80:EAE0   8   8   BPL $80:EAEA
80:EAE2   8   8   LDA #$09          ; Any signed-negative byte becomes nine.
80:EAE4   8   8   STA $7EFF80
80:EAE8   8   8   BRA $80:EAF4
```

### 80:EAEA

Upper wrap and previous label.

```asm
; Source    M   X   Instruction       Interpretation
80:EAEA   8   8   CMP #$0A
80:EAEC   8   8   BCC $80:EAF4      ; Zero through nine keep their value.
80:EAEE   8   8   LDA #$00
80:EAF0   8   8   STA $7EFF80
80:EAF4   8   8   LDA $7EFF81
80:EAF8   8   8   CMP $7EFF80       ; Compare the saved row with the post-wrap cursor.
80:EAFC   8   8   BEQ $80:EB3F      ; An unchanged cursor dispatches its editor.
80:EAFE   8   8   LDA $7EFF81
80:EB02   8   8   TAX
80:EB03   8   8   LDA $BCDB,X       ; Index the previous normal label via DBR $86.
80:EB06   8   8   CPX #$06          ; Only row six depends on $7E:FFCA.
80:EB08   8   8   BNE $80:EB18
80:EB0A   8   8   LDA $7EFFCA
80:EB0E   8   8   CMP #$F7
80:EB10   8   8   BEQ $80:EB16
80:EB12   8   8   LDA #$42          ; Use $42 unless the state is $F7.
80:EB14   8   8   BRA $80:EB18
```

### 80:EB16

Publish the previous row then compute the new label.

```asm
; Source    M   X   Instruction       Interpretation
80:EB16   8   8   LDA #$40
80:EB18   8   8   JSR $89E1         ; First append the previous normal label.
80:EB1B   8   8   LDA $7EFF80
80:EB1F   8   8   TAX
80:EB20   8   8   LDA $BCDB,X
80:EB23   8   8   INC A             ; The selected label is normally the next stream.
80:EB24   8   8   CPX #$06
80:EB26   8   8   BNE $80:EB36
80:EB28   8   8   LDA $7EFFCA
80:EB2C   8   8   CMP #$F7
80:EB2E   8   8   BEQ $80:EB34
80:EB30   8   8   LDA #$43          ; Row six exception for a state other than $F7.
80:EB32   8   8   BRA $80:EB36
```

### 80:EB34

Selection redraw completes instead of executing a row action.

```asm
; Source    M   X   Instruction       Interpretation
80:EB34   8   8   LDA #$41
80:EB36   8   8   JSR $89E1         ; Append the new selected label.
80:EB39   8   8   JSR $8100         ; Suspend after both packets.
80:EB3C   8   8   JMP $EAA6         ; Return to navigation with no repeat reset.
```

### 80:EE49

Repeat helper. M8/X8, DBR $86 and D zero. Two program-bank words.

```asm
; Source    M   X   Instruction       Interpretation
80:EE49   8   8   LDA $7EFF84
80:EE4D   8   8   TAX               ; X receives the current phase as a byte offset.
80:EE4E   8   8   JMP ($EE51,X)     ; Unchecked indexed jump. No local return frame is pushed.
```

### 80:EE55

Phase zero.

```asm
; Source    M   X   Instruction       Interpretation
80:EE55   8   8   LDA $A8
80:EE57   8   8   AND #$0C
80:EE59   8   8   BEQ $80:EE67      ; Without a held vertical bit, leave the timer alone and return with Z set.
80:EE5B   8   8   LDA #$02
80:EE5D   8   8   STA $7EFF84       ; Activate offset two.
80:EE61   8   8   LDA #$28
80:EE63   8   8   STA $7EFF85       ; Seed 40 and return with A = 40 and N/Z clear. No cursor change.
80:EE67   8   8   RTS
```

### 80:EE68

Phase two, continuity gate.

```asm
; Source    M   X   Instruction       Interpretation
80:EE68   8   8   LDA $A8
80:EE6A   8   8   AND $AA           ; Any vertical bit held in both samples qualifies.
80:EE6C   8   8   AND #$0C
80:EE6E   8   8   BNE $80:EE77
80:EE70   8   8   LDA #$00
80:EE72   8   8   STA $7EFF84       ; Disarm on release or a disjoint direction, preserving the stale timer. A = 0 and Z set.
80:EE76   8   8   RTS
```

### 80:EE77

Active countdown.

```asm
; Source    M   X   Instruction       Interpretation
80:EE77   8   8   LDA $7EFF85
80:EE7B   8   8   DEC A             ; Decrement before checking zero. An initial zero produces 255.
80:EE7C   8   8   BNE $80:EE96      ; A nonzero value only updates the timer.
80:EE7E   8   8   LDA $A8
80:EE80   8   8   AND #$08          ; Up in the current sample wins if both directions are held.
80:EE82   8   8   BEQ $80:EE8B
80:EE84   8   8   LDA $7EFF80
80:EE88   8   8   DEC A             ; Decrement modulo 256. Wrapping belongs to the caller.
80:EE89   8   8   BRA $80:EE90
```

### 80:EE8B

Down movement and common return.

```asm
; Source    M   X   Instruction       Interpretation
80:EE8B   8   8   LDA $7EFF80
80:EE8F   8   8   INC A             ; Increment modulo 256.
80:EE90   8   8   STA $7EFF80       ; Commit the cursor only on timer expiry.
80:EE94   8   8   LDA #$04          ; Reload four on either move.
80:EE96   8   8   STA $7EFF85
80:EE9A   8   8   RTS               ; A and N/Z describe the stored timer. Every helper path preserves B, Y, C/V, widths, DBR and D. X is the phase on entry.
```

### 80:EB3F

Stable cursor dispatch in x1-service-80e596. Slots seven and eight are reviewed with the counter writers in x1-shared-80ecfb.

```asm
; Source    M   X   Instruction       Interpretation
80:EB3F   8   8   LDA $7EFF80
80:EB43   8   8   ASL A
80:EB44   8   8   TAX
80:EB45   8   8   JMP ($EB48,X)     ; The remaining slots six and nine complete the ten-row menu.
```

### 80:EBEF

Slot six idle path.

```asm
; Source    M   X   Instruction       Interpretation
80:EBEF   8   8   LDA $AC
80:EBF1   8   8   AND #$03
80:EBF3   8   8   BNE $80:EBFB      ; A horizontal press toggles the mode.
80:EBF5   8   8   JSR $8100         ; Wait without redrawing.
80:EBF8   8   8   JMP $EAA6
```

### 80:EBFB

Slot six, select $F7.

```asm
; Source    M   X   Instruction       Interpretation
80:EBFB   8   8   LDA $7EFFCA
80:EBFF   8   8   CMP #$F7
80:EC01   8   8   BEQ $80:EC1D
80:EC03   8   8   LDA #$41
80:EC05   8   8   JSR $89E1         ; Append selected stream $41 before the transition.
80:EC08   8   8   JSR $8879         ; Submit the prefix through the CPU queue.
80:EC0B   8   8   JSR $8100
80:EC0E   8   8   LDA #$F7
80:EC10   8   8   STA $7EFFCA       ; Change mode after the first wait.
80:EC14   8   8   JSR $888B         ; Submit that byte and wait a second time.
80:EC17   8   8   JSR $8100
80:EC1A   8   8   JMP $EAA6
```

### 80:EC1D

Slot six, select $F8.

```asm
; Source    M   X   Instruction       Interpretation
80:EC1D   8   8   LDA #$43
80:EC1F   8   8   JSR $89E1         ; Append stream $43.
80:EC22   8   8   JSR $8879
80:EC25   8   8   JSR $8100
80:EC28   8   8   LDA #$F8
80:EC2A   8   8   STA $7EFFCA       ; Switch only after yielding.
80:EC2E   8   8   JSR $888B
80:EC31   8   8   JSR $8100
80:EC34   8   8   JMP $EAA6
```

### 80:ECDA

Slot nine. Exit on $5000 or $0080 bits in the raw edge word.

```asm
; Source    M   X   Instruction       Interpretation
80:ECDA   8   8   LDA $AC
80:ECDC   8   8   AND #$50
80:ECDE   8   8   BNE $80:ECE6
80:ECE0   8   8   LDA $AB
80:ECE2   8   8   AND #$80
80:ECE4   8   8   BEQ $80:ECF5      ; No relevant edge keeps the menu open.
80:ECE6   8   8   LDY #$04
80:ECE8   8   8   JSR $8873         ; First CPU queue request uses Y = 4.
80:ECEB   8   8   LDA #$F1
80:ECED   8   8   JSR $888B         ; Second request takes the zero-auxiliary entry.
80:ECF0   8   8   PLD               ; Restore D before restoring status.
80:ECF1   8   8   PLP               ; The short caller at $80:934F enters in byte mode.
```

### 80:ECF2

Exit tail.

```asm
; Source    M   X   Instruction       Interpretation
80:ECF2   8   8   JMP $8995         ; Continue through the display transition using the original caller's return frame.
```

### 80:ECF5

Slot nine idle path.

```asm
; Source    M   X   Instruction       Interpretation
80:ECF5   8   8   JSR $8100         ; Yield before returning to navigation.
80:ECF8   8   8   JMP $EAA6
```

## Sources

- `docs/parity/native-code/x1/x1-service-80e596.md`
- `docs/parity/native-code/x1/x1-shared-8089e1.md`
- `docs/parity/native-code/x1/x1-shared-808bcb.md`
- `docs/parity/native-code/x1/x1-interrupts.md`
- `tools/parity/native_notes/x1-shared-80ecfb.json`
- `XSharp/Engine/Input/JoystickInputMapper.cs`
- `XSharp/Engine/PauseSettings.cs`
- `XSharp/Engine/PauseEquipmentMenu.cs`
- `tools/parity/test_x1_control_transfers.py`

## Open questions

- Regression case. Hold Down from row nine through 46 visits, then compare simultaneous Up and Down on a fresh edge and on repeat expiry. A direction reversal with a new edge retains the old active timer. Check the redraw order and the $F7 and $F8 stream pairs across row six.
- JoystickInputMapper can report both vertical directions. PauseSettings.UpdatePauseSettings tests Up before Down on the supplied pressed mask and receives no previous raw sample or repeat timer there. This is a separate host settings path. Check title-options navigation independently, including the case of simultaneous raw edges that chooses Down here.
- X2 $00:ED33 and X3 $00:ECAA use $A9 and $AB for the two high bytes. Both retain the 40-visit delay, four-visit repeat and the same phase and timer addresses under the tested inputs. The comparison concerns the helper, without inferring the caller's draw order.
- Pending checks include real scheduler spacing, the interrupt gate at $1F48 and whether opposite directions can reach these branches on particular controllers. The probes simulate CPU command submissions only.

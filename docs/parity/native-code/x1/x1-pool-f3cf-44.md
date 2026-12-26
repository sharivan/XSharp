# X1 — Stage-zero window controller and delayed completion signal

X1 USA type-1 ID $44 has zero placements in the 1,147-record stage directory. A special branch for $1F7B equal to four sets $1F7F to one and selects stage zero. Player initialization selects action $44, whose final ramp dynamically requests a separate type-1 $44 record. On success it creates a two-boundary curtain. Treat setup as update zero. With a fresh substate, update 96 finishes contraction, 97 notices no remaining changes, 127 finishes the short delay and 151 issues text request $96. The first later dispatch with $0060 clear loads 600. Exactly 600 more updates set $1F7F to $80. The enclosing controller checks this sign bit on its nonzero player-counter path and selects step $0C.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low RAM | +$1F17 | 1 | Zero selects the full update scan. A nonzero gate selects a sign-filtered pass. | `80:D293`, `80:D296`, `80:D298`, `80:D29D` |
| Type-1 record | +$00 | 1 | Activity byte. The producer increments a fresh slot to one. Only the regular scan dispatches a positive record. | `80:D363`, `80:D388`, `80:D38C`, `82:82D8`, `81:A123` |
| Type-1 record | +$01 | 1 | State byte. Allocator tests this and activity as a single zero word. A nonzero value bypasses the initialization branch. | `82:82D8`, `83:F781`, `83:F785` |
| Type-1 record | +$0A | 1 | Pool-local selector, doubled for the $80:F3CF table. | `80:D36B`, `80:D392`, `81:A128` |
| Type-1 record | +$0E | 1 | Status bit 7 is cleared before full updates. A positive active slot in the alternate scan only receives the range service if this bit was set. | `80:D369`, `80:D390`, `80:D39B`, `80:D39F` |
| Type-1 record | +$02 | 1 | Byte offset $00 through $08, step two. Assumed initially zero, as neither this producer nor the entry clears it. | `83:F7D4`, `83:F813`, `83:F823`, `83:F84A`, `83:F85D` |
| Type-1 record | +$07 | 1 | Half-width decreases from 127 to 48. The two bounds are 128 minus and plus this byte. | `83:F7B3`, `83:F801`, `83:F80A`, `83:F8AF`, `83:F91A` |
| Type-1 record | +$08 | 1 | Upper boundary starts at 1, rises to 96, then falls to 72. | `83:F7B7`, `83:F7EF`, `83:F839`, `83:F87C`, `83:F896` |
| Type-1 record | +$11 | 2 | Lower boundary starts at 256, falls to 160, then to 136. The run writer clamps values at or above 224 to 223 for the middle span. | `83:F7BF`, `83:F7FD`, `83:F83D`, `83:F88A`, `83:F8BC` |
| Type-1 record | +$14 | 2 | Both bytes are cleared by each rebuild. No dependent read appears in the controller. | `83:F878`, `83:F87A` |
| Type-1 record | +$16 | 2 | One-byte 30-update wait in $02. A later low/high pair sets a 600-update word for $08. | `83:F817`, `83:F81D`, `83:F861`, `83:F865`, `83:F86A` |
| Player $0BA8 | +$02 | 1 | Action $44 when $1F7F is nonzero. The later type-1 ID $44 is a separate selection. | `81:81CB`, `81:81D2`, `81:829C`, `81:829E` |
| Player $0BA8 | +$03 | 1 | Substate $08 hands off to $0A before attempting a type-1 allocation. | `81:9051`, `81:9143`, `81:9152`, `81:9169` |
| Low RAM | +$00CB | 3 | Three byte counters increment on odd ticks, then decrement on odd ticks. The next visit after the first reaches zero performs allocation. | `81:910C`, `81:9131`, `81:913D`, `81:914B`, `81:9172` |
| Low RAM | +$1F2C | 1 | The successful producer sets bit 7. This controller does not clear it. | `81:A12B`, `81:A12D` |
| Low RAM | +$0060 | 1 | External busy byte. Text request $96 sets it to $30 and the text task has a clear path. | `83:F84E`, `80:EA0F`, `80:E83C`, `83:F856` |
| Low RAM | +$1F7F | 1 | One selects the special player start. The completion write replaces the byte with $80 and the outer controller checks the sign. | `80:9C94`, `81:81CB`, `83:F872`, `80:9AE2`, `80:9AE5` |
| Low RAM | +$1E68 | 2 | First $0318 word set on the delay expiration. | `83:F82A` |
| Low RAM | +$1E6E | 2 | Second $0318 word. | `83:F82D` |
| Low RAM | +$1E52 | 2 | Another word receives one alongside the paired values. | `83:F833` |
| Low RAM | +$0AA1 | 14 | Two seven-byte descriptors copied from $86:E017. Each has an enable byte, control, register, address word, bank and final parameter. | `83:F7C1`, `83:F7C4`, `83:F7CA`, `80:8289`, `80:8291`, `80:82BA` |
| Low RAM | +$0AAB | 2 | Second descriptor address initially $0AD9. Replaced by $0AD2 plus the first list byte length including its terminator. | `83:F8D8`, `83:F8DB`, `83:F8DF`, `83:F8E2` |
| Low RAM | +$0B22 | 80 | Working buffer for count and value pairs and zero terminators. The conditional bank-zero block move copies it to $0AD2. | `83:F87E`, `83:F8A9`, `83:F8E9`, `83:F941`, `80:8413`, `80:8416`, `80:841C` |
| Low RAM | +$00C3 | 1 | Channel enable mask assembled from descriptor activity. | `80:8283`, `80:82B6`, `80:840A`, `80:840C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F457` | `9F F5` | `80` | `80:F59F` | `80:D36F` | Type-1 $44 slot at $F3CF + $88, program bank $80. |
| `80:F457` | `9F F5` | `80` | `80:F59F` | `80:D396` | The same word in the alternate scan. |
| `83:F7D9` | `E3 F7` | `83` | `83:F7E3` | `83:F7D6` | Bank $83, offset $00 contracts the three bounds. |
| `83:F7DB` | `1D F8` | `83` | `83:F81D` | `83:F7D6` | Offset $02 short delay. |
| `83:F7DD` | `39 F8` | `83` | `83:F839` | `83:F7D6` | Offset $04 upward shift and text request. |
| `83:F7DF` | `56 F8` | `83` | `83:F856` | `83:F7D6` | Offset $06 wait for the text task. |
| `83:F7E1` | `68 F8` | `83` | `83:F868` | `83:F7D6` | Offset $08 long countdown. |
| `83:F7C2` | `17 E0` | `86` | `86:E017` | `83:F7C1` | Source offset from LDX. The MVN at $83:F7CA supplies bank $86. |
| `81:819A` | `9E 81` | `81` | `81:819E` | `81:8162` | Player phase zero initialization. |
| `81:819C` | `58 82` | `81` | `81:8258` | `81:8162` | Player phase two update. |
| `81:82E5` | `51 90` | `81` | `81:9051` | `81:829E` | Player action $44 at $82A1 + $44 in bank $81. |
| `81:9056` | `62 90` | `81` | `81:9062` | `81:9053` | Player substate $00. |
| `81:9058` | `93 90` | `81` | `81:9093` | `81:9053` | Player substate $02 first text gate. |
| `81:905A` | `DE 90` | `81` | `81:90DE` | `81:9053` | Player substate $04 horizontal gate. |
| `81:905C` | `2B 91` | `81` | `81:912B` | `81:9053` | Player substate $06 increasing ramp. |
| `81:905E` | `4B 91` | `81` | `81:914B` | `81:9053` | Player substate $08 descending ramp and single attempt. |
| `81:9060` | `7B 91` | `81` | `81:917B` | `81:9053` | Player substate $0A returns immediately. |
| `80:EA13` | `C7 E6` | `80` | `80:E6C7` | `80:EA12` | Immediate bank-local service address handed to $80:813B. |
| `80:D299` | `80 D3` | `80` | `80:D380` | `80:D298` | Nonzero selects the alternate scan. |
| `80:D29E` | `5B D3` | `80` | `80:D35B` | `80:D29D` | Call the normal type-1 scanner. |
| `80:D3A0` | `B4 80 82` | encoded | `82:80B4` | `80:D39F` | Only run the common range service when bit 7 is set. |
| `80:F5A0` | `81 F7 83` | encoded | `83:F781` | `80:F59F` | Transfer by a full three-byte operand to bank $83. |
| `83:F7D1` | `76 F8` | `83` | `83:F876` | `83:F7D0` | Generate the first pair of control lists. |
| `83:F81A` | `76 F8` | `83` | `83:F876` | `83:F819` | Rebuild on every visit, including the transition. |
| `83:F84F` | `EE E9 80` | encoded | `80:E9EE` | `83:F84E` | Request service $96 through $80:E9EE. |
| `83:F853` | `76 F8` | `83` | `83:F876` | `83:F852` | Rebuild once more on the transition. |
| `83:F8A7` | `37 F7` | `83` | `83:F737` | `83:F8A6` | Emit a leading run of 127 for a long span. |
| `83:F8CC` | `37 F7` | `83` | `83:F737` | `83:F8CB` | Split another long run if necessary. |
| `83:F912` | `37 F7` | `83` | `83:F737` | `83:F911` | Split a long middle run. |
| `83:F935` | `37 F7` | `83` | `83:F737` | `83:F934` | Split a long bottom run if required. |
| `80:9C90` | `3E A0` | `80` | `80:A03E` | `80:9C8F` | Set the nonzero mode flag for the stage-zero path. |
| `80:D22D` | `2E 81 81` | encoded | `81:812E` | `80:D22C` | Call the player pass in bank $81. |
| `81:8137` | `CD 9A 84` | encoded | `84:9ACD` | `81:8136` | Enter the first service with that base. |
| `81:9084` | `07 8F 84` | encoded | `84:8F07` | `81:9083` | Prepare player substate $02. |
| `81:908A` | `EE E9 80` | encoded | `80:E9EE` | `81:9089` | Start service $DF. |
| `81:90B4` | `CD 88 80` | encoded | `80:88CD` | `81:90B3` | Issue one command. |
| `81:90BA` | `07 8F 84` | encoded | `84:8F07` | `81:90B9` | Select sequence $35. |
| `81:90CA` | `7F 88 80` | encoded | `80:887F` | `81:90C9` | Issue the conditional request. |
| `81:90D6` | `3E 82 82` | encoded | `82:823E` | `81:90D5` | Apply horizontal motion. |
| `81:90DA` | `EA 8E 84` | encoded | `84:8EEA` | `81:90D9` | Advance the sequence. |
| `81:90FB` | `07 8F 84` | encoded | `84:8F07` | `81:90FA` | Wait for X to reach or pass camera X plus 136 moving left. |
| `81:9101` | `CD 88 80` | encoded | `80:88CD` | `81:9100` | Issue one command. |
| `81:9117` | `0B 9C` | `81` | `81:9C0B` | `81:9116` | Continue moving before the threshold. |
| `81:911A` | `3E 82 82` | encoded | `82:823E` | `81:9119` | Apply horizontal motion. |
| `81:9124` | `66 9C` | `81` | `81:9C66` | `81:9123` | Continue moving before the threshold. |
| `81:9127` | `EA 8E 84` | encoded | `84:8EEA` | `81:9126` | Advance the sequence. |
| `81:916A` | `1D A1` | `81` | `81:A11D` | `81:9169` | Tail-jump to the constructor with the short return frame intact. |
| `81:A11E` | `D3 82 82` | encoded | `82:82D3` | `81:A11D` | Allocator returns X16 and M8. |
| `80:EA16` | `3B 81` | `80` | `80:813B` | `80:EA15` | Schedule through $813B. |
| `80:E848` | `F8 80` | `80` | `80:80F8` | `80:E847` | Rejoin scheduling. |
| `80:9C1B` | `8F 9C` | `80` | `80:9C8F` | `80:9C1A` | Jump to the $1F7F writer. |
| `80:9A97` | `86 90 84` | encoded | `84:9086` | `80:9A96` | Call the main object scheduler unless $1F24 intervenes. |
| `80:9A9B` | `03 D2` | `80` | `80:D203` | `80:9A9A` | Run the phase that includes player and type-1 records. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D293

Choose which scan runs during this controller pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D293   8   8   LDX $1F17         ; Read the type-1 update gate.
80:D296   8   8   BEQ $80:D29D      ; Zero selects the ordinary scan.
80:D298   8   8   JSR $D380         ; Nonzero selects the alternate scan.
```

### 80:D29B

Rejoin after the alternate pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D29B   8   8   BRA $80:D2A0      ; Skip the ordinary call.
```

### 80:D29D

Run the ordinary pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D29D   8   8   JSR $D35B         ; Call the normal type-1 scanner.
```

### 80:D35B

Walk type-1 records in increments of $20.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928        ; Start at $1928.
80:D360  16   8   TCD               ; Set D to the current record.
80:D361  16   8   SEP #$30          ; Use byte A and indexes for each slot.
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip inactive records.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear status bit 7.
80:D36B   8   8   LDA $0A           ; Read the pool-local ID.
80:D36D   8   8   ASL A             ; Double for a word offset.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Read a word from $80:F3CF + X and call it in bank $80.
80:D372   8   8   REP #$21          ; Clear carry and widen A after each call.
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020        ; Advance one record.
80:D378  16   8   CMP #$1D08
80:D37B  16   8   BCC $80:D360      ; Continue while the next address is below $1D08.
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:D380

Alternate scan gates updates on the sign of activity.

```asm
; Source    M   X   Instruction       Interpretation
80:D380   8   8   REP #$20
80:D382  16   8   LDA #$1928
80:D385  16   8   TCD               ; Select the current record as D.
80:D386  16   8   SEP #$30
80:D388   8   8   LDA $00
80:D38A   8   8   BEQ $80:D3A3      ; Skip inactive slots.
80:D38C   8   8   BPL $80:D39B      ; Positive activity bypasses the controller.
80:D38E   8   8   LDA #$80
80:D390   8   8   TRB $0E           ; Clear status bit 7 before a full update.
80:D392   8   8   LDA $0A           ; Read ID.
80:D394   8   8   ASL A
80:D395   8   8   TAX
80:D396   8   8   JSR ($F3CF,X)     ; Call the same word table in bank $80.
80:D399   8   8   BRA $80:D3A3      ; Rejoin the increment.
```

### 80:D39B

Handle positive active records in the alternate scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D39B   8   8   LDA $0E           ; Inspect previous status.
80:D39D   8   8   BPL $80:D3A3      ; Skip a clear sign bit.
80:D39F   8   8   JSL $8280B4       ; Only run the common range service when bit 7 is set.
80:D3A3   8   8   REP #$21
80:D3A5  16   8   TDC
80:D3A6  16   8   ADC #$0020        ; Advance by $20.
80:D3A9  16   8   CMP #$1D08
80:D3AC  16   8   BCC $80:D385      ; Continue to the exclusive end $1D08.
80:D3AE  16   8   SEP #$30
80:D3B0   8   8   RTS
```

### 80:801B

Establish the ordinary high-ROM data bank at startup.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86          ; Load $86 in byte mode.
80:801D   8   8   PHA
80:801E   8   8   PLB               ; Pull that value into DB.
```

### 80:F59F

Bridge for type-1 ID $44.

```asm
; Source    M   X   Instruction       Interpretation
80:F59F   8   8   JSL $83F781       ; Transfer by a full three-byte operand to bank $83.
80:F5A3   8   8   RTS               ; Return to the type-1 scan.
```

### 83:F781

Initialize the window controller once per fresh record.

```asm
; Source    M   X   Instruction       Interpretation
83:F781   8   8   LDX $01
83:F783   8   8   BNE $83:F7D4      ; A nonzero state selects the substate table.
83:F785   8   8   INC $01           ; Mark the record initialized.
83:F787   8   8   LDA #$33
83:F789   8   8   STA $2123         ; Configure window selection.
83:F78C   8   8   STA $00C6         ; Update the low-RAM copy.
83:F78F   8   8   STZ $2124         ; Clear the two subsequent selectors and their copies.
83:F792   8   8   STZ $00C7
83:F795   8   8   STZ $2125
83:F798   8   8   STZ $00C8
83:F79B   8   8   STZ $212A         ; Clear both window logic registers.
83:F79E   8   8   STZ $212B
83:F7A1   8   8   STZ $2126         ; Initialize horizontal bounds to zero and $FF.
83:F7A4   8   8   LDA #$FF
83:F7A6   8   8   STA $2127
83:F7A9   8   8   LDA #$03
83:F7AB   8   8   STA $212E         ; Set the mask register to $03.
83:F7AE   8   8   STA $00CE         ; Mirror this value in RAM.
83:F7B1   8   8   LDA #$7F
83:F7B3   8   8   STA $07           ; Set half-width to 127.
83:F7B5   8   8   LDA #$01
83:F7B7   8   8   STA $08           ; Set the upper boundary to 1.
83:F7B9   8   8   PHB               ; Preserve data bank across the block move.
83:F7BA   8   8   REP #$30
83:F7BC  16  16   LDA #$0100
83:F7BF  16  16   STA $11           ; Write lower boundary 256 as a word.
83:F7C1  16  16   LDX #$E017        ; Source offset in bank $86.
83:F7C4  16  16   LDY #$0AA1        ; Destination offset in bank $00.
83:F7C7  16  16   LDA #$000D        ; Count minus one for fourteen bytes.
83:F7CA  16  16   MVN $86,$00       ; Copy two seven-byte control records from $86:E017 to $00:0AA1.
83:F7CD  16  16   SEP #$30
83:F7CF   8   8   PLB               ; Restore the original data bank.
83:F7D0   8   8   JSR $F876         ; Generate the first pair of control lists.
83:F7D3   8   8   RTL
```

### 83:F7D4

Use the even substate as a byte offset.

```asm
; Source    M   X   Instruction       Interpretation
83:F7D4   8   8   LDX $02           ; Read +$02.
83:F7D6   8   8   JMP ($F7D9,X)     ; Jump through the five words in program bank $83.
```

### 83:F7E3

Substate $00 contracts three independent boundaries.

```asm
; Source    M   X   Instruction       Interpretation
83:F7E3   8   8   STZ $0000         ; Clear the change count in scratch RAM.
83:F7E6   8   8   LDA $08
83:F7E8   8   8   CMP #$60
83:F7EA   8   8   BEQ $83:F7F1      ; Stop increasing the upper boundary at 96.
83:F7EC   8   8   INC $0000
83:F7EF   8   8   INC $08           ; Increment by one.
83:F7F1   8   8   REP #$20
83:F7F3  16   8   LDA $11
83:F7F5  16   8   CMP #$00A0
83:F7F8  16   8   BEQ $83:F7FF      ; Stop decreasing the lower boundary at 160.
83:F7FA  16   8   INC $0000         ; The change count is incremented in word mode here.
83:F7FD  16   8   DEC $11           ; Decrease the lower word by one.
83:F7FF  16   8   SEP #$20
83:F801   8   8   LDA $07
83:F803   8   8   CMP #$30
83:F805   8   8   BEQ $83:F80C      ; Hold half-width at 48.
83:F807   8   8   INC $0000
83:F80A   8   8   DEC $07           ; Decrease half-width by one.
83:F80C   8   8   LDA $0000
83:F80F   8   8   BNE $83:F819      ; A change postpones the transition even when all targets have just been reached.
83:F811   8   8   LDA #$02
83:F813   8   8   STA $02           ; Move to $02 on the first visit with no changes.
83:F815   8   8   LDA #$1E
83:F817   8   8   STA $16           ; Load 30.
83:F819   8   8   JSR $F876         ; Rebuild on every visit, including the transition.
83:F81C   8   8   RTL
```

### 83:F81D

Substate $02 waits 30 updates before setting three global words.

```asm
; Source    M   X   Instruction       Interpretation
83:F81D   8   8   DEC $16
83:F81F   8   8   BNE $83:F838      ; A nonzero result returns without rebuilding the lists.
83:F821   8   8   LDA #$04
83:F823   8   8   STA $02           ; Select $04.
83:F825   8   8   REP #$20
83:F827  16   8   LDA #$0318
83:F82A  16   8   STA $1E68         ; Set $1E68 to $0318.
83:F82D  16   8   STA $1E6E         ; Duplicate that word at $1E6E.
83:F830  16   8   LDA #$0001
83:F833  16   8   STA $1E52         ; Set $1E52 to one.
83:F836  16   8   SEP #$20
83:F838   8   8   RTL
```

### 83:F839

Substate $04 decreases both vertical boundaries in lockstep.

```asm
; Source    M   X   Instruction       Interpretation
83:F839   8   8   DEC $08           ; Decrease the upper byte.
83:F83B   8   8   REP #$20
83:F83D  16   8   DEC $11           ; Decrease the lower word.
83:F83F  16   8   LDA $11
83:F841  16   8   CMP #$0088
83:F844  16   8   SEP #$20
83:F846   8   8   BNE $83:F852      ; Rebuild and return unless the new lower word equals 136.
83:F848   8   8   LDA #$06
83:F84A   8   8   STA $02           ; Select $06 on the 24th move.
83:F84C   8   8   LDA #$96
83:F84E   8   8   JSL $80E9EE       ; Request service $96 through $80:E9EE.
83:F852   8   8   JSR $F876         ; Rebuild once more on the transition.
83:F855   8   8   RTL
```

### 83:F856

Substate $06 waits on an external busy byte.

```asm
; Source    M   X   Instruction       Interpretation
83:F856   8   8   LDA $0060
83:F859   8   8   BNE $83:F867      ; Stay here while $0060 is nonzero.
83:F85B   8   8   LDA #$08
83:F85D   8   8   STA $02           ; Select $08.
83:F85F   8   8   LDA #$58
83:F861   8   8   STA $16           ; Set the low timer byte to $58.
83:F863   8   8   LDA #$02
83:F865   8   8   STA $17           ; Set the high timer byte to $02. The first decrement is on the next visit.
83:F867   8   8   RTL
```

### 83:F868

Substate $08 counts 600 updates to signal completion.

```asm
; Source    M   X   Instruction       Interpretation
83:F868   8   8   REP #$20
83:F86A  16   8   DEC $16           ; Decrement +$16 as a word.
83:F86C  16   8   SEP #$20
83:F86E   8   8   BNE $83:F875      ; Branch on the word result even though A is now narrow.
83:F870   8   8   LDA #$80
83:F872   8   8   STA $1F7F         ; Replace $1F7F with $80.
83:F875   8   8   RTL               ; The state and activity byte are unchanged.
```

### 83:F876

Build a terminated list of left boundary runs.

```asm
; Source    M   X   Instruction       Interpretation
83:F876   8   8   LDX #$00          ; X is a byte offset.
83:F878   8   8   STZ $14           ; Clear both scratch fields in the record.
83:F87A   8   8   STZ $15
83:F87C   8   8   LDA $08
83:F87E   8   8   STA $0B22,X       ; Top run length comes from +$08.
83:F881   8   8   LDA #$FF
83:F883   8   8   STA $0B23,X       ; Write $FF for the outside region.
83:F886   8   8   INX
83:F887   8   8   INX
83:F888   8   8   REP #$20
83:F88A  16   8   LDA $11
83:F88C  16   8   CMP #$00E0        ; Test the lower boundary against 224.
83:F88F  16   8   SEP #$20
83:F891   8   8   BCC $83:F895
83:F893   8   8   LDA #$DF          ; Use 223 if the lower boundary is at least 224.
83:F895   8   8   SEC
83:F896   8   8   SBC $08           ; Subtract the upper boundary.
83:F898   8   8   CMP #$80
83:F89A   8   8   BCC $83:F8A9      ; Directly encode lengths below 128.
83:F89C   8   8   PHA
83:F89D   8   8   LDA #$80
83:F89F   8   8   SEC
83:F8A0   8   8   SBC $07           ; Compute 128 minus half-width.
83:F8A2   8   8   STA $0000
83:F8A5   8   8   PLA
83:F8A6   8   8   JSR $F737         ; Emit a leading run of 127 for a long span.
83:F8A9   8   8   STA $0B22,X       ; Store the remaining count.
83:F8AC   8   8   LDA #$80
83:F8AE   8   8   SEC
83:F8AF   8   8   SBC $07
83:F8B1   8   8   STA $0B23,X       ; Store the left boundary.
83:F8B4   8   8   INX
83:F8B5   8   8   INX
83:F8B6   8   8   REP #$20
83:F8B8  16   8   LDA #$00E0
83:F8BB  16   8   SEC
83:F8BC  16   8   SBC $11           ; Compute 224 minus the lower boundary.
83:F8BE  16   8   SEP #$20
83:F8C0   8   8   BCC $83:F8D8      ; Skip a negative bottom span.
83:F8C2   8   8   CMP #$80
83:F8C4   8   8   BCC $83:F8CE
83:F8C6   8   8   LDY #$FF
83:F8C8   8   8   STY $0000
83:F8CB   8   8   JSR $F737         ; Split another long run if necessary.
83:F8CE   8   8   STA $0B22,X       ; Write the bottom count, including zero when lower equals 224.
83:F8D1   8   8   LDA #$FF
83:F8D3   8   8   STA $0B23,X
83:F8D6   8   8   INX
83:F8D7   8   8   INX
83:F8D8   8   8   STZ $0B22,X       ; Append a terminator.
83:F8DB   8   8   INX               ; Advance X past the terminator.
```

### 83:F8DC

Point to the second list and encode right boundary runs.

```asm
; Source    M   X   Instruction       Interpretation
83:F8DC   8   8   REP #$21          ; Clear carry and widen A.
83:F8DE  16   8   TXA
83:F8DF  16   8   ADC #$0AD2        ; Add the first list length to $0AD2.
83:F8E2  16   8   STA $0AAB         ; Patch the stored second address at $0AAB.
83:F8E5  16   8   SEP #$20
83:F8E7   8   8   LDA $08
83:F8E9   8   8   STA $0B22,X       ; The working buffer itself is based at $0B22.
83:F8EC   8   8   LDA #$00
83:F8EE   8   8   STA $0B23,X       ; The right list uses zero for the outside region.
83:F8F1   8   8   INX
83:F8F2   8   8   INX
83:F8F3   8   8   REP #$20
83:F8F5  16   8   LDA $11
83:F8F7  16   8   CMP #$00E0
83:F8FA  16   8   SEP #$20
83:F8FC   8   8   BCC $83:F900      ; Test the same lower boundary cutoff.
83:F8FE   8   8   LDA #$DF
83:F900   8   8   SEC
83:F901   8   8   SBC $08           ; Subtract the upper boundary.
83:F903   8   8   CMP #$80
83:F905   8   8   BCC $83:F914      ; Bypass the long-run helper if below 128.
83:F907   8   8   PHA
83:F908   8   8   LDA #$80
83:F90A   8   8   CLC
83:F90B   8   8   ADC $07           ; Compute 128 plus half-width.
83:F90D   8   8   STA $0000
83:F910   8   8   PLA
83:F911   8   8   JSR $F737         ; Split a long middle run.
83:F914   8   8   STA $0B22,X       ; Store its remaining length.
83:F917   8   8   LDA #$80
83:F919   8   8   CLC
83:F91A   8   8   ADC $07
83:F91C   8   8   STA $0B23,X       ; Store the right boundary.
83:F91F   8   8   INX
83:F920   8   8   INX
83:F921   8   8   REP #$20
83:F923  16   8   LDA #$00E0
83:F926  16   8   SEC
83:F927  16   8   SBC $11           ; Compute the bottom length.
83:F929  16   8   SEP #$20
83:F92B   8   8   BCC $83:F941      ; Skip on borrow.
83:F92D   8   8   CMP #$80
83:F92F   8   8   BCC $83:F937
83:F931   8   8   STZ $0000
83:F934   8   8   JSR $F737         ; Split a long bottom run if required.
83:F937   8   8   STA $0B22,X       ; Write the remaining length.
83:F93A   8   8   LDA #$00
83:F93C   8   8   STA $0B23,X       ; Use zero outside.
83:F93F   8   8   INX
83:F940   8   8   INX
83:F941   8   8   STZ $0B22,X       ; Terminate the second list.
83:F944   8   8   RTS
```

### 83:F737

Split a long run once.

```asm
; Source    M   X   Instruction       Interpretation
83:F737   8   8   PHA               ; Save the original count.
83:F738   8   8   LDA #$7F
83:F73A   8   8   STA $0B22,X       ; Write count 127.
83:F73D   8   8   LDA $0000
83:F740   8   8   STA $0B23,X       ; Pair it with the scratch value.
83:F743   8   8   INX
83:F744   8   8   INX               ; X has advanced two bytes.
83:F745   8   8   PLA
83:F746   8   8   SEC
83:F747   8   8   SBC #$7F          ; Return the residual length in A.
83:F749   8   8   RTS
```

### 80:9C8F

Set the nonzero mode flag for the stage-zero path.

```asm
; Source    M   X   Instruction       Interpretation
80:9C8F   8   8   JSR $A03E
80:9C92   8   8   LDA #$01
80:9C94   8   8   STA $1F7F         ; Store $01 in $1F7F.
80:9C97   8   8   STZ $1F7A         ; Clear the stage selector.
80:9C9A   8   8   LDA #$02
80:9C9C   8   8   STA $D2           ; Set the enclosing mode to $02.
80:9C9E   8   8   LDA #$16
80:9CA0   8   8   STA $D3           ; Choose step $16.
80:9CA2   8   8   RTS
```

### 80:D22C

Reach the player before the type-1 scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D22C   8   8   JSL $81812E       ; Call the player pass in bank $81.
```

### 81:812E

Set D to the player record.

```asm
; Source    M   X   Instruction       Interpretation
81:812E   8   8   PHP
81:812F   8   8   PHD
81:8130   8   8   SEP #$30          ; Select byte widths.
81:8132   8   8   PEA $0BA8         ; Push $0BA8.
81:8135   8   8   PLD               ; Install it as direct page.
81:8136   8   8   JSL $849ACD       ; Enter the first service with that base.
```

### 81:8160

Select player initialization or update.

```asm
; Source    M   X   Instruction       Interpretation
81:8160   8   8   LDX $01           ; Fetch the phase offset.
81:8162   8   8   JSR ($819A,X)     ; Short indirect call uses bank $81.
```

### 81:81C3

Choose the player action during initialization.

```asm
; Source    M   X   Instruction       Interpretation
81:81C3   8   8   LDA #$02
81:81C5   8   8   STA $01           ; Enter phase $02.
81:81C7   8   8   LDA #$22
81:81C9   8   8   STA $02           ; Default to action $22.
81:81CB   8   8   LDA $1F7F
81:81CE   8   8   BEQ $81:81D4      ; Retain that default when $1F7F is zero.
81:81D0   8   8   LDA #$44
81:81D2   8   8   STA $02           ; Nonzero selects player action $44.
```

### 81:829C

Select the player action by an even byte offset.

```asm
; Source    M   X   Instruction       Interpretation
81:829C   8   8   LDX $02           ; Read +$02.
81:829E   8   8   JMP ($82A1,X)     ; Use the bank $81 word table at $82A1.
```

### 81:9051

Choose a substate of player action $44.

```asm
; Source    M   X   Instruction       Interpretation
81:9051   8   8   LDX $03           ; Load +$03.
81:9053   8   8   JMP ($9056,X)     ; Read a program-bank word from $81:9056 + X.
```

### 81:9062

Prepare player substate $02.

```asm
; Source    M   X   Instruction       Interpretation
81:9062   8   8   LDA #$02
81:9064   8   8   STA $03           ; Advance to the first wait.
81:9066   8   8   REP #$20
81:9068  16   8   STZ $36           ; Clear three control words.
81:906A  16   8   STZ $38
81:906C  16   8   STZ $3A
81:906E  16   8   LDA #$00C0
81:9071  16   8   STA $1E74         ; Set both bounds to $00C0.
81:9074  16   8   LDA #$00C0
81:9077  16   8   STA $1E76
81:907A  16   8   LDA #$FED0
81:907D  16   8   STA $1A           ; Set a negative horizontal velocity.
81:907F  16   8   SEP #$20
81:9081   8   8   LDA #$2B
81:9083   8   8   JSL $848F07
81:9087   8   8   LDA #$DF
81:9089   8   8   JSL $80E9EE       ; Start service $DF.
81:908D   8   8   LDA #$01
81:908F   8   8   STA $1F34         ; Write $01 over its usual $1F34 mode.
81:9092   8   8   RTS
```

### 81:9093

Wait for the first service to release its busy byte.

```asm
; Source    M   X   Instruction       Interpretation
81:9093   8   8   LDA $0060
81:9096   8   8   BNE $81:90BE      ; A busy service takes the motion branch.
81:9098   8   8   REP #$20
81:909A  16   8   LDA $1E4D
81:909D  16   8   STA $1E5E         ; Copy the camera bound.
81:90A0  16   8   LDA #$FC8B
81:90A3  16   8   STA $1A           ; Change horizontal velocity.
81:90A5  16   8   SEP #$20
81:90A7   8   8   LDA #$04
81:90A9   8   8   STA $03           ; Enter substate $04.
81:90AB   8   8   LDA #$40
81:90AD   8   8   STA $8C
81:90AF   8   8   STZ $75
81:90B1   8   8   LDA #$08
81:90B3   8   8   JSL $8088CD       ; Issue one command.
81:90B7   8   8   LDA #$35
81:90B9   8   8   JSL $848F07       ; Select sequence $35.
81:90BD   8   8   RTS
```

### 81:90BE

Keep moving while busy.

```asm
; Source    M   X   Instruction       Interpretation
81:90BE   8   8   LDA $1F3C
81:90C1   8   8   CMP #$0C
81:90C3   8   8   BNE $81:90CD      ; Skip the special request unless $1F3C is $0C.
81:90C5   8   8   LDY #$01
81:90C7   8   8   LDA #$F6
81:90C9   8   8   JSL $80887F       ; Issue the conditional request.
81:90CD   8   8   CMP #$0D
81:90CF   8   8   BNE $81:90D5      ; Skip the flag write unless A is $0D.
81:90D1   8   8   LDA #$40
81:90D3   8   8   STA $8C
81:90D5   8   8   JSL $82823E       ; Apply horizontal motion.
81:90D9   8   8   JSL $848EEA       ; Advance the sequence.
81:90DD   8   8   RTS
```

### 81:90DE

Wait for X to reach or pass camera X plus 136 moving left.

```asm
; Source    M   X   Instruction       Interpretation
81:90DE   8   8   LDA #$40
81:90E0   8   8   STA $8C
81:90E2   8   8   REP #$21
81:90E4  16   8   LDA $1E4D
81:90E7  16   8   ADC #$0088        ; Add 136.
81:90EA  16   8   CMP $05
81:90EC  16   8   SEP #$20
81:90EE   8   8   BCC $81:9116      ; If player X is greater, continue moving.
81:90F0   8   8   LDA #$06
81:90F2   8   8   STA $03           ; Enter substate $06.
81:90F4   8   8   STZ $8C
81:90F6   8   8   STZ $37
81:90F8   8   8   LDA #$15
81:90FA   8   8   JSL $848F07
81:90FE   8   8   LDA #$05
81:9100   8   8   JSL $8088CD       ; Issue one command.
81:9104   8   8   STZ $00C9
81:9107   8   8   LDA #$2F
81:9109   8   8   STA $00CA
81:910C   8   8   STZ $00CB         ; Clear the first of three ramp bytes.
81:910F   8   8   STZ $00CC
81:9112   8   8   STZ $00CD
81:9115   8   8   RTS
```

### 81:9116

Continue moving before the threshold.

```asm
; Source    M   X   Instruction       Interpretation
81:9116   8   8   JSR $9C0B
81:9119   8   8   JSL $82823E       ; Apply horizontal motion.
81:911D   8   8   BIT $0F
81:911F   8   8   BVC $81:9126      ; Skip the extra local call if bit 6 is clear.
81:9121   8   8   LDA #$01
81:9123   8   8   JSR $9C66
81:9126   8   8   JSL $848EEA       ; Advance the sequence.
81:912A   8   8   RTS
```

### 81:912B

Raise three ramp bytes on odd counter values.

```asm
; Source    M   X   Instruction       Interpretation
81:912B   8   8   LDA $0B9C
81:912E   8   8   LSR A
81:912F   8   8   BCC $81:914A      ; Skip even values.
81:9131   8   8   INC $00CB         ; Increment all three bytes.
81:9134   8   8   INC $00CC
81:9137   8   8   INC $00CD
81:913A   8   8   LDA $00CD
81:913D   8   8   CMP #$1F
81:913F   8   8   BNE $81:914A      ; Require the third to equal 31.
81:9141   8   8   LDA #$08
81:9143   8   8   STA $03           ; Enter substate $08.
81:9145   8   8   LDA #$04
81:9147   8   8   TSB $00A2         ; Set bit 2 of $00A2.
81:914A   8   8   RTS
```

### 81:914B

At the end of the descending ramp attempt a single allocation.

```asm
; Source    M   X   Instruction       Interpretation
81:914B   8   8   LDA $00CB
81:914E   8   8   BNE $81:916C      ; If $00CB is nonzero, run the decrement branch.
81:9150   8   8   LDA #$0A
81:9152   8   8   STA $03           ; Advance to $0A before testing capacity.
81:9154   8   8   LDA #$80
81:9156   8   8   STA $00C9
81:9159   8   8   LDA #$A0
81:915B   8   8   STA $00CA
81:915E   8   8   LDA #$1F
81:9160   8   8   STA $00CB         ; Reload the three ramp bytes with 31.
81:9163   8   8   STA $00CC
81:9166   8   8   STA $00CD
81:9169   8   8   JMP $A11D         ; Tail-jump to the constructor with the short return frame intact.
```

### 81:916C

One decrement on each odd counter value.

```asm
; Source    M   X   Instruction       Interpretation
81:916C   8   8   LDA $0B9C
81:916F   8   8   LSR A
81:9170   8   8   BCC $81:917B      ; Skip even values.
81:9172   8   8   DEC $00CB         ; Decrement each ramp byte.
81:9175   8   8   DEC $00CC
81:9178   8   8   DEC $00CD
81:917B   8   8   RTS               ; This is also the target of the final player substate.
```

### 81:A11D

Request the type-1 window record.

```asm
; Source    M   X   Instruction       Interpretation
81:A11D   8   8   JSL $8282D3       ; Allocator returns X16 and M8.
81:A121   8   8   BNE $81:A130      ; Failure bypasses all writes and cannot retry in substate $0A.
81:A123   8   8   INC $0000,X       ; Increment fresh activity to one.
81:A126   8   8   LDA #$44
81:A128   8   8   STA $000A,X       ; Assign the distinct pool-local ID $44.
81:A12B   8   8   LDA #$80
81:A12D   8   8   TSB $1F2C         ; Set bit 7 in $1F2C only on success.
81:A130   8   8   SEP #$10          ; Restore index width.
81:A132   8   8   RTS
```

### 82:82D3

Allocate from the same pool used by the two scans.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8   8   REP #$30
82:82D5  16  16   LDX #$1928        ; Begin at $1928.
82:82D8  16  16   LDA $0000,X       ; Inspect activity and state together.
82:82DB  16  16   BEQ $82:833B      ; A clear word returns success with X intact.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Advance by $20 bytes.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08
82:82E6  16  16   BCC $82:82D8      ; Check all 31 slots ending at $1CE8.
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; Failure returns nonzero and X16.
82:82EC   8  16   RTL
```

### 82:833B

Return a slot address in X16.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set Z and select M8.
82:833D   8  16   RTL
```

### 80:E9EE

Start the busy service used by the player and the window controller.

```asm
; Source    M   X   Instruction       Interpretation
80:E9EE   8   8   PHX
80:E9EF   8   8   PHY
80:E9F0   8   8   PHP
80:E9F1   8   8   PHD
80:E9F2   8   8   SEP #$30
80:E9F4   8   8   STA $1F32         ; Store the request byte at $1F32.
80:E9F7   8   8   STZ $1F35
80:E9FA   8   8   STZ $1F37
80:E9FD   8   8   LDA #$01
80:E9FF   8   8   STA $1F33         ; Set $1F33 to one.
80:EA02   8   8   LDA #$02
80:EA04   8   8   STA $1F34         ; Default to mode two.
80:EA07   8   8   REP #$20
80:EA09  16   8   LDA #$0000
80:EA0C  16   8   TCD               ; Temporarily install D = zero.
80:EA0D  16   8   LDX #$30
80:EA0F  16   8   STX $0060         ; Set $0060 to $30.
80:EA12  16   8   LDA #$E6C7        ; Pass the bank-local service address.
80:EA15  16   8   JSR $813B         ; Schedule through $813B.
80:EA18  16   8   PLD               ; Restore D.
80:EA19  16   8   PLP               ; Restore caller status.
```

### 80:EA1A

Complete the busy-service return.

```asm
; Source    M   X   Instruction       Interpretation
80:EA1A   8   8   PLY
80:EA1B   8   8   PLX
80:EA1C   8   8   RTL               ; Resume the caller.
```

### 80:E83C

One release path clears the busy gate.

```asm
; Source    M   X   Instruction       Interpretation
80:E83C   8   8   STZ $0060         ; Clear $0060.
80:E83F   8   8   STZ $1F3C         ; Reset $1F3C.
80:E842   8   8   LDA #$01
80:E844   8   8   STA $1F3D         ; Set $1F3D.
80:E847   8   8   JMP $80F8         ; Rejoin scheduling.
```

### 80:9AE2

Consume the negative completion flag.

```asm
; Source    M   X   Instruction       Interpretation
80:9AE2   8   8   LDA $1F7F
80:9AE5   8   8   BPL $80:9AEE      ; Values with a clear sign bit skip this transition.
80:9AE7   8   8   LDA #$0C
80:9AE9   8   8   STA $D3           ; Select step $0C.
80:9AEB   8   8   STZ $D4           ; Clear its substep.
80:9AED   8   8   RTS
```

### 80:9C13

Identify the special progression branch.

```asm
; Source    M   X   Instruction       Interpretation
80:9C13   8   8   LDA $1F7B
80:9C16   8   8   CMP #$04          ; Test $1F7B against four.
80:9C18   8   8   BNE $80:9C1D      ; Other values bypass the setup.
80:9C1A   8   8   JMP $9C8F         ; Jump to the $1F7F writer.
```

### 80:9A91

Call the main object scheduler unless $1F24 intervenes.

```asm
; Source    M   X   Instruction       Interpretation
80:9A91   8   8   LDA $1F24
80:9A94   8   8   BNE $80:9B05      ; A set gate skips this path.
80:9A96   8   8   JSL $849086
80:9A9A   8   8   JSR $D203         ; Run the phase that includes player and type-1 records.
```

### 80:9AC2

Gate the completion check.

```asm
; Source    M   X   Instruction       Interpretation
80:9AC2   8   8   LDA $0BCF         ; Read the player counter.
80:9AC5   8   8   BNE $80:9AE2      ; A nonzero value takes the $1F7F test.
```

### 80:8281

Read the enable byte of a seven-byte transfer descriptor.

```asm
; Source    M   X   Instruction       Interpretation
80:8281   8   8   SEP #$30
80:8283   8   8   STZ $C3           ; Clear the channel mask.
80:8285   8   8   LDX #$00
80:8287   8   8   LDY #$70          ; First channel register offset is $70.
80:8289   8   8   LDA $0AA1,X       ; Check the enable byte at $0AA1 + X.
80:828C   8   8   BNE $80:8291      ; Populated records configure that channel.
80:828E   8   8   CLC
80:828F   8   8   BRA $80:82B6      ; Empty records contribute a clear carry.
```

### 80:8291

Transfer the six remaining descriptor bytes to channel registers.

```asm
; Source    M   X   Instruction       Interpretation
80:8291   8   8   LDA $0AA2,X       ; Read the transfer mode.
80:8294   8   8   STA $4300,Y
80:8297   8   8   LDA $0AA3,X       ; Read the register selector.
80:829A   8   8   STA $4301,Y
80:829D   8   8   LDA $0AA4,X       ; Load the low address byte.
80:82A0   8   8   STA $4302,Y
80:82A3   8   8   LDA $0AA5,X       ; Load the high address byte.
80:82A6   8   8   STA $4303,Y
80:82A9   8   8   LDA $0AA6,X       ; Read the source bank.
80:82AC   8   8   STA $4304,Y
80:82AF   8   8   LDA $0AA7,X       ; Read the final descriptor byte.
80:82B2   8   8   STA $4307,Y
80:82B5   8   8   SEC               ; Mark the active channel by setting carry.
```

### 80:82B6

Shift the activity bit into the channel mask.

```asm
; Source    M   X   Instruction       Interpretation
80:82B6   8   8   ROL $C3           ; Rotate in carry.
80:82B8   8   8   TXA
80:82B9   8   8   CLC
80:82BA   8   8   ADC #$07          ; Advance by the seven-byte descriptor stride.
```

### 80:840A

Publish the working lists to the addresses named by the descriptors.

```asm
; Source    M   X   Instruction       Interpretation
80:840A   8   8   LDA $C3           ; Read the transfer mask.
80:840C   8   8   STA $420C         ; Write the channel enables.
80:840F   8   8   BEQ $80:8421      ; No copy if the mask is zero.
80:8411   8   8   REP #$30
80:8413  16  16   LDX #$0B22        ; Source starts at $0B22.
80:8416  16  16   LDY #$0AD2        ; Destination starts at $0AD2.
80:8419  16  16   LDA #$004F        ; Count minus one gives 80 bytes.
80:841C  16  16   MVN $00,$00       ; Copy within bank zero.
80:841F  16  16   SEP #$30          ; Restore byte widths.
```

## Sources

- `tools/parity/native_dispatch.py`
- `docs/parity/x1-capsule-acquisition.md`
- `tools/parity/extract_x1_capsule_dialogue.py`
- `tools/parity/extract_secret_techniques.py`

## Open questions

- The substate timings count eligible full dispatches and exclude the variable text wait. The type-1 controller never clears its activity byte or advances past substate $08 after signaling. Another dispatch would decrement zero to $FFFF. Subsequent cleanup depends on external control.
- A full pool skips the $1F2C write after the player has already advanced to its return-only substate. No retry occurs on this player path. The allocator checks the first word alone, so a stale +$02 would change the schedule. Other indirect producers and recovery paths have not been excluded.
- The dynamic path and its control buffers were checked statically. The assignment does not establish the exact scene seen by a player, the duration of message processing or hardware timing. The similarly described type-1 dialogue record $2A has its own $83:F51A entry and lifecycle.

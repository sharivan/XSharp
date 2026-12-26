# X1 — Stage 09 actor $69, post-attack damage and release inside the level

X1 USA v1.0, $88:DC97 at headerless file offset $045C97. The combat selector at $88:DC8E runs its action before testing incoming weapons. This study resumes at the HP gate, then follows the private defeat table at $88:E0F3 (file $0460F3). The actor requests a meter hide and changes the camera bound before retiring. The tested route never raises the stage-clear byte. D points to the actor, DBR is $86 and both register widths are eight bits at the dispatcher. The same-bank near helpers return with RTS. Tail calls to the actor presenter, burst service and slot release return to the bank $80 bridge.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor $69 direct page | +$01 | 1 | Outer phase. Four runs combat and six selects the private defeat table. | `88:DAD3`, `88:DCC2` |
| Actor $69 direct page | +$02 | 1 | Even byte offset in the seven-entry defeat table. | `88:DCC4`, `88:E0F3`, `88:E12B`, `88:E14A`, `88:E16C`, `88:E197`, `88:E1F4`, `88:E22B` |
| Actor $69 direct page | +$03 | 1 | Attack substate cleared on lethal entry. | `88:DCC6` |
| Actor $69 direct page | +$0C | 1 | Byte timer holding 20, 120, 255 and 192 in successive phases. | `88:DCD2`, `88:E106`, `88:E10F`, `88:E134`, `88:E140`, `88:E146`, `88:E14F`, `88:E166`, `88:E1CB`, `88:E1E0`, `88:E1EC` |
| Actor $69 direct page | +$11 | 1 | Palette bits one through three. Surviving damage clears them. A failed test ORs the saved bits back in. | `88:DCE8`, `88:DCFD` |
| Actor $69 direct page | +$27 | 1 | HP including bit seven as the dirty bit. Check raw zero before, then masked zero after the scan. | `88:DC93`, `88:DCAD` |
| Actor $69 direct page | +$28 | 1 | Damage selector three normally and five on the protected path. | `88:DCA0`, `88:DCF6` |
| Actor $69 direct page | +$34 | 1 | Saved presentation bits captured at $88:DAE8. | `88:DCFB` |
| Actor $69 direct page | +$3A | 1 | Protection duration. One becomes zero while the old row remains selected. | `88:DC97`, `88:DCA5`, `88:DCF2` |
| Actor $69 direct page | +$3B | 1 | Current fixed-color level. Transfer values OR in $E0 for all three components. | `88:E1C4`, `88:E1D8`, `88:E1DE`, `88:E269`, `88:E290` |
| Low WRAM | $0000 | 4 | Two signed offsets from actor X and Y before the shared burst service. | `88:E173`, `88:E176` |
| Low WRAM | $0004 | 4 | Two unsigned masks applied to separate coordinate draws. | `88:E17C`, `88:E17F` |
| Low WRAM | $0008 | 1 | Gate mask three permits a slot attempt every fourth clock tick. | `88:E186` |
| Low WRAM | $00CA | 1 | CGADSUB shadow, $3F during the flash. | `88:E1BC` |
| Low WRAM | $00CB | 3 | Fixed color intensities. All three equal 31 when HDMA ends. | `88:E1BF`, `88:E1F8`, `88:E1FB`, `88:E1FE`, `88:E21E`, `88:E221`, `88:E224` |
| Low WRAM | $0AA1 | 7 | Channel 7 descriptor, with a separate first-byte enable. | `88:E19F`, `88:E1A5`, `88:E201` |
| Low WRAM | $0B22 | 10 | Staged indirect list. The ordinary display path copies it to $0AD2. | `88:E1AB`, `88:E1B1` |
| Low WRAM | $0B9C | 1 | Global clock. The tremor mask is 31, level and fade mask one. | `88:E159`, `88:E1D1`, `88:E217` |
| Low WRAM | $0BB9 | 1 | Player presentation accumulator. OR $30 at age 21. | `88:E12F` |
| Low WRAM | $0BCF | 1 | Player health. Mask with $7F before entering defeat. | `88:DCB3` |
| Low WRAM | $0BD8 | 1 | Player hold byte set on accepted lethal damage and cleared at release. | `88:DCCA`, `88:E23D` |
| Low WRAM | $1E60 | 2 | Requested right camera limit. Release writes $0F00. | `88:E238` |
| Low WRAM | $1F0C | 1 | Shared hold byte paired with $0BD8. | `88:DCCD`, `88:E240` |
| Low WRAM | $1F10 | 1 | Gauge display selector. Four schedules owner release. | `88:E230` |
| Low WRAM | $1F13 | 2 | Two short locks cleared after the initial hold. | `88:DCD6`, `88:DCD9`, `88:E10C`, `88:E114`, `88:E117` |
| Low WRAM | $1F17 | 1 | Small-slot dispatch gate cleared with the other short locks. | `88:DCDC`, `88:E11A` |
| WRAM bank $7F | $D000 | 224 | Indirect COLDATA inputs. A zero byte changes no color component. | `88:E257`, `88:E263`, `88:E26D`, `88:E27E`, `88:E28A`, `88:E294`, `88:E2B0`, `88:E2BB` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `88:DADC` | `8E DC` | `88` | `88:DC8E` | `88:DAD5` | Run the action and enter the shared post-attack gate. |
| `88:DADE` | `F3 E0` | `88` | `88:E0F3` | `88:DAD5` | Use the private defeat dispatcher. |
| `88:E0F8` | `06 E1` | `88` | `88:E106` | `88:E0F5` | Hold the initial player state. |
| `88:E0FA` | `59 E1` | `88` | `88:E159` | `88:E0F5` | Advance the burst. |
| `88:E0FC` | `95 E1` | `88` | `88:E195` | `88:E0F5` | Set up indirect color data. |
| `88:E0FE` | `D1 E1` | `88` | `88:E1D1` | `88:E0F5` | Run 192 flash updates. |
| `88:E100` | `17 E2` | `88` | `88:E217` | `88:E0F5` | Wait for 31 even clock ticks. |
| `88:E102` | `2E E2` | `88` | `88:E22E` | `88:E0F5` | Release inside stage 09. |
| `88:E104` | `40 E1` | `88` | `88:E140` | `88:E0F5` | Long pose before the burst. |
| `88:DC9C` | `A5 DC` | `88` | `88:DCA5` | `88:DC9B` | Consume one protected update without restoring the row. |
| `88:DCA3` | `A7 DC` | `88` | `88:DCA7` | `88:DCA2` | Skip the decrement. |
| `88:DCA8` | `43 9B 84` | encoded | `84:9B43` | `88:DCA7` | Scan incoming weapons against the post-action rectangle. |
| `88:DCBD` | `A2 88 80` | encoded | `80:88A2` | `88:DCBC` | Publish a positional CPU request. |
| `88:DCE0` | `85 9F 84` | encoded | `84:9F85` | `88:DCDF` | Request player action $18 through the common transition. |
| `88:DCE4` | `03 DD` | `88` | `88:DD03` | `88:DCE3` | Skip body contact and present the last combat pose. |
| `88:DCED` | `A2 88 80` | encoded | `80:88A2` | `88:DCEC` | Publish the same positional request as the lethal path. |
| `88:DCF9` | `FF DC` | `88` | `88:DCFF` | `88:DCF8` | Run the body contact check. |
| `88:DD00` | `03 9B 84` | encoded | `84:9B03` | `88:DCFF` | Try body contact after a miss or a nonterminal reaction. |
| `88:DD04` | `B4 80 82` | encoded | `82:80B4` | `88:DD03` | Submit the actor to its ordinary presentation queue. |
| `88:E112` | `3C E1` | `88` | `88:E13C` | `88:E111` | Present without advancing the script. |
| `88:E122` | `7F 88 80` | encoded | `80:887F` | `88:E121` | Append the command and parameter. |
| `88:E126` | `E6 9F 84` | encoded | `84:9FE6` | `88:E125` | Set player action and pending state to $1E. |
| `88:E139` | `07 8F 84` | encoded | `84:8F07` | `88:E138` | Select sequence $0C. The actor cursor is $E7D4. |
| `88:E13D` | `B4 80 82` | encoded | `82:80B4` | `88:E13C` | Submit the pose, also used by the first 20 waits. |
| `88:E14D` | `51 E1` | `88` | `88:E151` | `88:E14C` | Skip the first burst decrement on this visit. |
| `88:E152` | `EA 8E 84` | encoded | `84:8EEA` | `88:E151` | Advance the actor sequence on both paths. |
| `88:E156` | `B4 80 82` | encoded | `82:80B4` | `88:E155` | Submit the resulting pose. |
| `88:E163` | `33 A3 84` | encoded | `84:A333` | `88:E162` | Request a duration-32 vertical tremor. |
| `88:E18A` | `EA 8E 84` | encoded | `84:8EEA` | `88:E189` | Advance the script even on a skipped effect. |
| `88:E18E` | `B4 80 82` | encoded | `82:80B4` | `88:E18D` | Submit the actor before trying a new effect. |
| `88:E192` | `C6 A4 84` | encoded | `84:A4C6` | `88:E191` | Dispatch the shared burst. An eligible update consumes three draws before the slot lookup. |
| `88:E1B5` | `B5 E2` | `88` | `88:E2B5` | `88:E1B4` | Clear the 224 transfer values with word registers. |
| `88:E1C7` | `4B E2` | `88` | `88:E24B` | `88:E1C6` | Insert the first encoded level at position 112. |
| `88:E1CE` | `B4 80 82` | encoded | `82:80B4` | `88:E1CD` | Submit the stationary pose. |
| `88:E1E9` | `CD 88 80` | encoded | `80:88CD` | `88:E1E8` | Send the sole neutral-parameter CPU request at age 415. |
| `88:E20A` | `4B E2` | `88` | `88:E24B` | `88:E209` | Use the narrow step while count is 191 down through 176. |
| `88:E20D` | `B4 80 82` | encoded | `82:80B4` | `88:E20C` | Present after the narrow update. |
| `88:E211` | `72 E2` | `88` | `88:E272` | `88:E210` | Insert eight encoded bytes after the asymmetric shifts. |
| `88:E214` | `B4 80 82` | encoded | `82:80B4` | `88:E213` | Present after the wider update. |
| `88:E244` | `FE 9F 84` | encoded | `84:9FFE` | `88:E243` | Release the player action through the common service. |
| `88:E248` | `98 83 82` | encoded | `82:8398` | `88:E247` | Retire this actor by clearing the words at +$00, +$02 and +$0E. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:D848` | `035848` | `88:E1A5` | 7 | 1 | 1 | 7 | Copy the channel 7 mode $40 descriptor for indirect COLDATA writes. |
| `86:D84F` | `03584F` | `88:E1B1` | 10 | 1 | 1 | 10 | Two 112-byte runs and a one-byte tail. The last run points outside the initialized 224-byte span. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 88:DAD3

Shared outer selector from x1-pool-f793-2e. Use an even byte offset.

```asm
; Source    M   X   Instruction       Interpretation
88:DAD3   8   8   LDX $01           ; Load phase. Combat is four. Defeat is six.
88:DAD5   8   8   JMP ($DAD8,X)     ; Select a bank $88 address without shifting the index.
```

### 88:DC93

Return from the current attack. Raw zero HP bypasses both collision tests.

```asm
; Source    M   X   Instruction       Interpretation
88:DC93   8   8   LDA $27           ; Read all eight bits before deciding whether a weapon scan is allowed.
88:DC95   8   8   BEQ $88:DD03      ; A literal zero goes straight to presentation. $80 is nonzero here.
88:DC97   8   8   LDA $3A           ; Read the protected-hit countdown at entry.
88:DC99   8   8   BEQ $88:DC9E      ; Only an entry value of zero restores row three.
88:DC9B   8   8   JMP $DCA5         ; Consume one protected update without restoring the row.
```

### 88:DC9E

Unprotected entry.

```asm
; Source    M   X   Instruction       Interpretation
88:DC9E   8   8   LDA #$03
88:DCA0   8   8   STA $28           ; Set damage row three for this scan.
88:DCA2   8   8   JMP $DCA7         ; Skip the decrement.
```

### 88:DCA5

Protected entry, including one.

```asm
; Source    M   X   Instruction       Interpretation
88:DCA5   8   8   DEC $3A           ; Leave +$28 unchanged even when DEC reaches zero.
```

### 88:DCA7

Accept a terminal weapon result only while the player still has masked HP.

```asm
; Source    M   X   Instruction       Interpretation
88:DCA7   8   8   JSL $849B43       ; Scan incoming weapons against the post-action rectangle.
88:DCAB   8   8   BEQ $88:DCFB      ; Z set selects palette restoration and the body contact path.
88:DCAD   8   8   LDA $27
88:DCAF   8   8   AND #$7F          ; Remove the health dirty flag from the post-hit value.
88:DCB1   8   8   BNE $88:DCE6      ; The actor survived. Clear the three palette bits before the reaction.
88:DCB3   8   8   LDA $0BCF         ; Read the player HP only after a terminal hit.
88:DCB6   8   8   AND #$7F          ; Exclude the player dirty bit too.
88:DCB8   8   8   BEQ $88:DCEA      ; Masked zero skips defeat and skips the palette clear. Still arm the reaction countdown.
88:DCBA   8   8   LDA #$13
88:DCBC   8   8   JSL $8088A2       ; Publish a positional CPU request.
88:DCC0   8   8   LDA #$06
88:DCC2   8   8   STA $01           ; Enter defeat on the next visit.
88:DCC4   8   8   STZ $02           ; Reset the defeat substate.
88:DCC6   8   8   STZ $03           ; Clear the former attack substate.
88:DCC8   8   8   LDA #$01
88:DCCA   8   8   STA $0BD8         ; Set the player hold byte.
88:DCCD   8   8   STA $1F0C         ; Set the shared hold latch.
88:DCD0   8   8   LDA #$14
88:DCD2   8   8   STA $0C           ; Load 20. The first decrement is next visit.
88:DCD4   8   8   LDA #$01
88:DCD6   8   8   STA $1F13         ; Arm the first dispatch lock.
88:DCD9   8   8   STA $1F14         ; Arm the second lock.
88:DCDC   8   8   STA $1F17         ; Select the restricted small-effect pass.
88:DCDF   8   8   JSL $849F85       ; Request player action $18 through the common transition.
88:DCE3   8   8   JMP $DD03         ; Skip body contact and present the last combat pose.
```

### 88:DCE6

Surviving hit, simultaneous knockout and no accepted damage.

```asm
; Source    M   X   Instruction       Interpretation
88:DCE6   8   8   LDA #$0E
88:DCE8   8   8   TRB $11           ; TRB removes bits one through three. Simultaneous knockout bypasses this store.
88:DCEA   8   8   LDA #$13          ; Shared reaction entry.
88:DCEC   8   8   JSL $8088A2       ; Publish the same positional request as the lethal path.
88:DCF0   8   8   LDA #$18
88:DCF2   8   8   STA $3A           ; Start 24 protected visits.
88:DCF4   8   8   LDA #$05
88:DCF6   8   8   STA $28           ; Use damage row five during the delay.
88:DCF8   8   8   JMP $DCFF         ; Run the body contact check.
```

### 88:DCFB

No accepted damage.

```asm
; Source    M   X   Instruction       Interpretation
88:DCFB   8   8   LDA $34           ; Read the saved presentation bits on Z set.
88:DCFD   8   8   TSB $11           ; TSB merges them without clearing other bits.
```

### 88:DCFF

Contact or direct presentation. The last jump is shared with x1-pool-f793-2e.

```asm
; Source    M   X   Instruction       Interpretation
88:DCFF   8   8   JSL $849B03       ; Try body contact after a miss or a nonterminal reaction.
88:DD03   8   8   JML $8280B4       ; Submit the actor to its ordinary presentation queue.
```

### 88:E0F3

Seven defeat offsets. The long pose wait uses the last directory word first.

```asm
; Source    M   X   Instruction       Interpretation
88:E0F3   8   8   LDX $02           ; Load +$02 after the phase-six tail.
88:E0F5   8   8   JMP ($E0F8,X)     ; Use even byte offsets $00, $0C, $02, $04, $06, $08 and $0A in execution order.
```

### 88:E106

Offset zero. Count 20 visits before a separate zero-entry transition.

```asm
; Source    M   X   Instruction       Interpretation
88:E106   8   8   LDA $0C
88:E108   8   8   BEQ $88:E114      ; Zero at entry selects the next action.
88:E10A   8   8   LDA #$01
88:E10C   8   8   STA $1F13         ; Refresh this lock on every held visit.
88:E10F   8   8   DEC $0C           ; Consume the delay.
88:E111   8   8   JMP $E13C         ; Present without advancing the script.
```

### 88:E114

Age 21 after impact. Clear the short locks, switch the player and install the long pose.

```asm
; Source    M   X   Instruction       Interpretation
88:E114   8   8   STZ $1F13         ; Clear $1F13, $1F14 and $1F17 together.
88:E117   8   8   STZ $1F14
88:E11A   8   8   STZ $1F17
88:E11D   8   8   LDY #$02          ; Select parameter two for the CPU transition request.
88:E11F   8   8   LDA #$F6
88:E121   8   8   JSL $80887F       ; Append the command and parameter.
88:E125   8   8   JSL $849FE6       ; Set player action and pending state to $1E.
88:E129   8   8   LDA #$0C
88:E12B   8   8   STA $02           ; Use the last defeat pointer next.
88:E12D   8   8   LDA #$30
88:E12F   8   8   TSB $0BB9         ; OR $30 into player +$11. The fixture begins at $40 and observes $70.
88:E132   8   8   LDA #$78
88:E134   8   8   STA $0C           ; Set the pose hold to 120.
88:E136   8   8   LDA #$0C
88:E138   8   8   JSL $848F07       ; Select sequence $0C. The actor cursor is $E7D4.
88:E13C   8   8   JML $8280B4       ; Submit the pose, also used by the first 20 waits.
```

### 88:E140

Offset $0C. Wait for zero at entry.

```asm
; Source    M   X   Instruction       Interpretation
88:E140   8   8   LDA $0C
88:E142   8   8   BNE $88:E14F      ; Nonzero consumes one update and still ticks the pose.
88:E144   8   8   LDA #$FF
88:E146   8   8   STA $0C           ; Seed 255 for the next burst.
88:E148   8   8   LDA #$02
88:E14A   8   8   STA $02           ; Select offset two at age 142.
88:E14C   8   8   JMP $E151         ; Skip the first burst decrement on this visit.
```

### 88:E14F

Timed pose continuation.

```asm
; Source    M   X   Instruction       Interpretation
88:E14F   8   8   DEC $0C           ; Decrement the hold byte only.
88:E151   8   8   JSL $848EEA       ; Advance the actor sequence on both paths.
88:E155   8   8   JML $8280B4       ; Submit the resulting pose.
```

### 88:E159

Offset two. Ages 143 through 397, including a final burst service after reaching zero.

```asm
; Source    M   X   Instruction       Interpretation
88:E159   8   8   LDA $0B9C         ; Use the global clock, independent of +$0C.
88:E15C   8   8   AND #$1F          ; Once per 32 updates.
88:E15E   8   8   BNE $88:E166
88:E160   8   8   LDA #$20
88:E162   8   8   JSL $84A333       ; Request a duration-32 vertical tremor.
88:E166   8   8   DEC $0C           ; Consume a burst visit before preparing its arguments.
88:E168   8   8   BNE $88:E16E
88:E16A   8   8   LDA #$04
88:E16C   8   8   STA $02           ; Arm offset four on the terminal visit.
88:E16E   8   8   REP #$20
88:E170  16   8   LDA #$FFE1        ; Set both origin displacements to -31.
88:E173  16   8   STA $0000
88:E176  16   8   STA $0002
88:E179  16   8   LDA #$002F        ; Both coordinate masks are $2F. Bit four is always cleared.
88:E17C  16   8   STA $0004
88:E17F  16   8   STA $0006
88:E182  16   8   SEP #$20
88:E184   8   8   LDA #$03
88:E186   8   8   STA $0008         ; The allocation gate uses the low two global clock bits.
88:E189   8   8   JSL $848EEA       ; Advance the script even on a skipped effect.
88:E18D   8   8   JSL $8280B4       ; Submit the actor before trying a new effect.
88:E191   8   8   JML $84A4C6       ; Dispatch the shared burst. An eligible update consumes three draws before the slot lookup.
```

### 88:E195

Offset four. Stage an indirect HDMA list and prepare the initial single-position update.

```asm
; Source    M   X   Instruction       Interpretation
88:E195   8   8   LDA #$06
88:E197   8   8   STA $02           ; Select offset six.
88:E199   8   8   PHB               ; Save DBR before both block moves.
88:E19A   8   8   REP #$30
88:E19C  16  16   LDX #$D848
88:E19F  16  16   LDY #$0AA1
88:E1A2  16  16   LDA #$0006
88:E1A5  16  16   MVN $86,$00       ; Copy the seven-byte descriptor to $00:0AA1.
88:E1A8  16  16   LDX #$D84F
88:E1AB  16  16   LDY #$0B22
88:E1AE  16  16   LDA #$0009
88:E1B1  16  16   MVN $86,$00       ; Stage ten list bytes at $00:0B22.
88:E1B4  16  16   JSR $E2B5         ; Clear the 224 transfer values with word registers.
88:E1B7  16  16   SEP #$30
88:E1B9   8   8   PLB               ; Restore DBR after setting both widths to eight bits.
88:E1BA   8   8   LDA #$3F
88:E1BC   8   8   STA $00CA         ; Set CGADSUB to $3F. Selection of the second operand still depends on $00C9.
88:E1BF   8   8   STZ $00CB         ; Clear only the red fixed-color shadow here.
88:E1C2   8   8   LDA #$01
88:E1C4   8   8   STA $3B           ; Initialize this actor’s flash level to one at +$3B.
88:E1C6   8   8   JSR $E24B         ; Insert the first encoded level at position 112.
88:E1C9   8   8   LDA #$C0
88:E1CB   8   8   STA $0C           ; Seed 192 for the flash.
88:E1CD   8   8   JML $8280B4       ; Submit the stationary pose.
```

### 88:E1D1

Offset six. Brighten on even global ticks. Exit on a zero result after the decrement.

```asm
; Source    M   X   Instruction       Interpretation
88:E1D1   8   8   LDA $0B9C
88:E1D4   8   8   AND #$01
88:E1D6   8   8   BNE $88:E1E0      ; Odd ticks skip only the increment.
88:E1D8   8   8   LDA $3B
88:E1DA   8   8   CMP #$1F          ; Stop incrementing at 31.
88:E1DC   8   8   BEQ $88:E1E0
88:E1DE   8   8   INC $3B
88:E1E0   8   8   LDA $0C
88:E1E2   8   8   CMP #$B0          ; Compare the old count with 176.
88:E1E4   8   8   BNE $88:E1EC
88:E1E6   8   8   LDA #$21
88:E1E8   8   8   JSL $8088CD       ; Send the sole neutral-parameter CPU request at age 415.
88:E1EC   8   8   DEC $0C           ; Use the new count for both remaining tests.
88:E1EE   8   8   LDA $0C
88:E1F0   8   8   BNE $88:E205      ; Nonzero still presents the pose.
88:E1F2   8   8   LDA #$08
88:E1F4   8   8   STA $02           ; Select the separate fade.
88:E1F6   8   8   LDA #$1F
88:E1F8   8   8   STA $00CB         ; Set all three fixed-color shadows to 31.
88:E1FB   8   8   STA $00CC
88:E1FE   8   8   STA $00CD
88:E201   8   8   STZ $0AA1         ; Disable the channel by clearing the descriptor’s enable byte.
88:E204   8   8   RTL               ; Return without presenting the actor from age 590 onward.
```

### 88:E205

Post-decrement count at least 176.

```asm
; Source    M   X   Instruction       Interpretation
88:E205   8   8   CMP #$B0
88:E207   8   8   BCC $88:E210      ; A strictly lower count uses the wider insertion.
88:E209   8   8   JSR $E24B         ; Use the narrow step while count is 191 down through 176.
88:E20C   8   8   JML $8280B4       ; Present after the narrow update.
```

### 88:E210

Post-decrement count from 175 down to one.

```asm
; Source    M   X   Instruction       Interpretation
88:E210   8   8   JSR $E272         ; Insert eight encoded bytes after the asymmetric shifts.
88:E213   8   8   JML $8280B4       ; Present after the wider update.
```

### 88:E217

Offset eight. The blue decrement supplies the zero test.

```asm
; Source    M   X   Instruction       Interpretation
88:E217   8   8   LDA $0B9C
88:E21A   8   8   AND #$01
88:E21C   8   8   BNE $88:E22D      ; An odd global tick returns without fading.
88:E21E   8   8   DEC $00CB         ; Decrement red, green and blue once each.
88:E221   8   8   DEC $00CC
88:E224   8   8   DEC $00CD
88:E227   8   8   BNE $88:E22D      ; BNE consumes Z from blue only. The three channels start equal.
88:E229   8   8   LDA #$0A
88:E22B   8   8   STA $02           ; Select release on the next visit.
88:E22D   8   8   RTL
```

### 88:E22E

Offset $0A. Return control and open the room without a stage-clear request.

```asm
; Source    M   X   Instruction       Interpretation
88:E22E   8   8   LDA #$04
88:E230   8   8   STA $1F10         ; Request gauge hide and owner release on the next HUD pass.
88:E233   8   8   REP #$20
88:E235  16   8   LDA #$0F00
88:E238  16   8   STA $1E60         ; Set the right camera target to 3840 with word A.
88:E23B  16   8   SEP #$20
88:E23D   8   8   STZ $0BD8         ; Clear the player hold.
88:E240   8   8   STZ $1F0C         ; Clear the shared latch.
88:E243   8   8   JSL $849FFE       ; Release the player action through the common service.
88:E247   8   8   JML $828398       ; Retire this actor by clearing the words at +$00, +$02 and +$0E.
```

### 88:E24B

Narrow COLDATA update. One encoded byte after two overlapping moves.

```asm
; Source    M   X   Instruction       Interpretation
88:E24B   8   8   PHB               ; Save the actor data bank.
88:E24C   8   8   REP #$30
88:E24E  16  16   LDX #$D001
88:E251  16  16   LDY #$D000
88:E254  16  16   LDA #$006F
88:E257  16  16   MVN $7F,$7F       ; Move 112 bytes from positions 1..112 to 0..111.
88:E25A  16  16   LDX #$D0DE
88:E25D  16  16   LDY #$D0DF
88:E260  16  16   LDA #$006E
88:E263  16  16   MVP $7F,$7F       ; Move 111 bytes backward from positions 112..222 to 113..223.
88:E266  16  16   SEP #$30
88:E268   8   8   PLB               ; Restore DBR.
88:E269   8   8   LDA $3B
88:E26B   8   8   ORA #$E0          ; Enable red, green and blue in the COLDATA byte.
88:E26D   8   8   STA $7FD070       ; Replace position 112.
88:E271   8   8   RTS               ; Near return with byte registers.
```

### 88:E272

Wide COLDATA update. The second move consumes the output of the first.

```asm
; Source    M   X   Instruction       Interpretation
88:E272   8   8   PHB
88:E273   8   8   REP #$30
88:E275  16  16   LDX #$D008
88:E278  16  16   LDY #$D000
88:E27B  16  16   LDA #$006C
88:E27E  16  16   MVN $7F,$7F       ; Move 109 bytes from positions 8..116 to 0..108.
88:E281  16  16   LDX #$D0D5
88:E284  16  16   LDY #$D0DF
88:E287  16  16   LDA #$006C
88:E28A  16  16   MVP $7F,$7F       ; Move 109 bytes from 105..213 to 115..223 in reverse order.
88:E28D  16  16   SEP #$30
88:E28F   8   8   PLB               ; Restore the actor data bank.
88:E290   8   8   LDA $3B
88:E292   8   8   ORA #$E0          ; Enable all three color components.
88:E294   8   8   STA $7FD06C       ; Write positions 108 through 115 inclusive.
88:E298   8   8   STA $7FD06D
88:E29C   8   8   STA $7FD06E
88:E2A0   8   8   STA $7FD06F
88:E2A4   8   8   STA $7FD070
88:E2A8   8   8   STA $7FD071
88:E2AC   8   8   STA $7FD072
88:E2B0   8   8   STA $7FD073       ; End the central run. Positions 116..118 retain shifted values from the first copy.
88:E2B4   8   8   RTS               ; Near return with byte registers.
```

### 88:E2B5

Clear 224 bytes, excluding the trailing indirect pointer at $7F:D0E0.

```asm
; Source    M   X   Instruction       Interpretation
88:E2B5  16  16   LDX #$00DE        ; Start at even byte offset 222 with X16.
88:E2B8  16  16   LDA #$0000
88:E2BB  16  16   STA $7FD000,X     ; Clear two bytes at each offset.
88:E2BF  16  16   DEX
88:E2C0  16  16   DEX
88:E2C1  16  16   BPL $88:E2BB      ; After offset zero, DEX twice produces $FFFE with N set.
88:E2C3  16  16   RTS               ; Return to $88:E1B7 with word registers.
```

## Sources

- `docs/parity/native-code/x1/x1-shared-88db7e.md`
- `docs/parity/native-code/x1/x1-pool-f793-2e.md`
- `docs/parity/native-code/x1/x1-service-849b03.md`
- `docs/parity/native-code/x1/x1-shared-849f97.md`
- `docs/parity/native-code/x1/x1-service-84a4ab.md`
- `docs/parity/native-code/x1/x1-shared-80da31.md`
- `docs/parity/native-code/x1/x1-actor-5d.md`
- `docs/parity/native-code/x1/x1-actor-61.md`
- `docs/parity/native-code/x1/x1-camera-scroll.md`
- `docs/parity/native-code/x1/x1-service-8280b4.md`
- `tools/parity/test_x1_banks07_08.py`
- `tools/parity/test_x1_boss_victory.py`
- `tools/parity/test_x1_fortress_victory.py`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Vile/Vile.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Vile/RideArmorVile.cs`
- `tools/parity/test_x1_fortress_69.py`

## Open questions

- Regression case in test_x1_fortress_69.py. Stage 09, actor created by $88:D808, $1F7D=2, supplied grounded flag and camera gates both at $0B00. Visit 130 completes re-entry. A controlled ordinary pellet at (2862,1427) hits the $86:D820 rectangle after the next jump step moves the actor from (2864,1435) to (2862,1429). With actor HP one and player HP sixteen the dirty result is $80. Age zero is this impact. The first 20 subsequent actor visits count down, age 21 sets the long hold, age 142 starts the burst timer and ages 143..397 run 255 burst visits. The +$14 script cursor changes from $E77B to $E7D4 at age 21 and reaches $E7DA with marker $80 and fresh pose byte $96 at age 145.
- Starting the impact clock at 131 produces 64 slot requests at ages 145..397 in steps of four. Both axis deltas use -31 plus a draw AND $2F. The possible ranges are -31..-16 and 1..16, excluding zero and the entire interval -15..-1. With seed $1357 and all 31 effect slots occupied, the 192 RNG calls finish at $FD5A. The first request is (2831,1411). One free slot produces the same request, but execution stops before a device operation at $84:A46D. The tests do not establish its later outcome.
- The 17 control bytes at $86:D848 equal the corresponding $86:D526 Rangda and D-Rex data. The owner instead uses +$3B and the private shift code. Channel 7 runs in the isolated test from ages 398 through 589. The first wide insertion occurs at age 415. At 590 the actor stops submitting and selects a fixed fade. At 651 the fade reaches zero. At 652 $1E60 changes from $0B00 to $0F00, $1F10 becomes four and the slot retires. Calling $80:DA24 then hides seven gauge entries and clears $1F0E. With the clock shifted to 130, 63 requests instead consume 189 draws, the RNG ends at $5EED and release is one visit later. No stage-clear or progression increment occurs on either path.
- A miss at X offset -78 tests palette restoration. The simultaneous knockout control changes player HP to zero or $80 immediately after weapon launch. Neither admits the defeat branch. An actor starting with 32 HP instead reaches $9F, clears palette bits and sets the delay to 24. Both body-contact paths stop before device access at $84:9D07. The actor-only timeline omits player motion, other enemy slots, HUD updates until release, NMI and raster timing. A full encounter or a final on-screen frame cannot be inferred.
- BaseEngine maps stage actor identifiers $66 and $67 to Vile and RideArmorVile. It has no $69 entry in the same switch. The two reviewed subclasses contain no matching post-hit dispatcher. Since the actor is created dynamically, inspect the runtime spawn and encounter controller before concluding that every path lacks support. A managed comparison should check the camera target, HUD ownership and absence of a stage-clear request at release.

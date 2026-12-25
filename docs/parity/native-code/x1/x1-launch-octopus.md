# X1 — Launch Octopus attack selection and projectile allocation

The X1 USA actor 07 chooses an even attack offset from six rows of 32 bytes. Absolute horizontal distance orders the rows as near, far, then middle in each arm state. The first jump and homing releases accept any nonzero marker. Later jumping and standing shots require a new pose with a positive marker. Homing requests its cue before trying four enemy slots. A torpedo batch uses the separate projectile pool and requests its cue only after a successful reservation. These branches describe attempts, including partial batches. They do not determine which slot is free in a particular encounter. The normal enemy scan establishes 8-bit A and indexes at $80:D506. Calls to the allocators return with 8-bit A and 16-bit indexes. The bank-$86 data mapping follows the startup DBR load at $80:801B and the reviewed X1 table layout.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Launch Octopus direct page | +$02 | 1 | Even attack offset. Selection emits $00 jump volley, $02 whirlpool, $04 homing or $06 standing volley. Recovery can enter other offsets separately. | `81:C534`, `81:CA30` |
| Launch Octopus direct page | +$03 | 1 | Step in bytes into the selected attack word table. Reset on every attack decision. | `81:CA32`, `81:C5E3`, `81:C8B6`, `81:C92E` |
| Launch Octopus direct page | +$05 | 2 | Integer world X in pixels for distance and both projectile origins. | `81:C9F9`, `81:C90B`, `81:CA84` |
| Launch Octopus direct page | +$08 | 2 | Integer world Y in pixels for both projectile origins. | `81:C914`, `81:CA89` |
| Launch Octopus direct page | +$0B | 1 | Descending homing index. Starts at 3 and decrements once per allocation, stopping on failure or underflow. | `81:C8DA`, `81:C8F4`, `81:C8FF`, `81:C91B` |
| Launch Octopus direct page | +$0F | 1 | Script marker. A nonzero first release differs from later signed marker gates. Bit 0 selects the torpedo muzzle displacement. | `81:C627`, `81:C651`, `81:C8D4`, `81:C926`, `81:C953`, `81:CA4D` |
| Launch Octopus direct page | +$11 | 1 | Bit 6 indicates right-facing when set. It controls the sign of horizontal launch velocity and torpedo displacement. | `81:C5FE`, `81:CA70` |
| Launch Octopus direct page | +$17 | 1 | The new-pose latch is bit 7. Jump continuation and standing consume it before looking at the marker. | `81:C636`, `81:C649`, `81:C64F`, `81:C94B`, `81:C951` |
| Launch Octopus direct page | +$34 | 1 | Post-landing or standing cooldown in actor updates, initially 30. | `81:C681`, `81:C68C`, `81:C967`, `81:C96E` |
| Launch Octopus direct page | +$36 | 1 | Any nonzero value selects the disarmed half of the decision and body selector tables. | `81:CA1A`, `81:CA35` |
| Launch Octopus direct page | +$37 | 2 | Scratch reused across paths. Attack choice uses the low byte only for the row offset. Torpedo creation replaces both bytes with a signed X displacement. | `81:CA21`, `81:CA2A`, `81:CA5A`, `81:CA7B` |
| Low WRAM | $0000 | 2 | Global torpedo subtype counter. Initial word 2, decrement as a word, then compare its low byte to 2 to detect total failure. | `81:CA47`, `81:CA4A`, `81:CA6A`, `81:CA92`, `81:CA99` |
| Low WRAM | $0BAD | 2 | Player integer world X in pixels. Unsigned subtraction with borrow correction yields the absolute distance. | `81:C9FC` |
| Allocated slot at X | +$00 | 2 | The allocator tests the whole word for zero. After success the boss increments the low byte only, changing the word from 0 to 1. | `82:8326`, `82:835D`, `81:C8EC`, `81:CA62` |
| Allocated slot at X | +$0A | 1 | Actor ID $08 in the enemy pool or $1E in the projectile pool. | `81:C8F1`, `81:CA67` |
| Allocated slot at X | +$0B | 1 | Subtype copied from the descending counter before it is decremented. | `81:C8F6`, `81:CA6D` |
| Allocated slot at X | +$0C | 2 | For homing only, owner direct-page address in low WRAM. TDC supplies the address, not the contents of the owner slot. | `81:C8FB`, `81:C8FC` |
| Allocated slot at X | +$05 | 2 | Integer X word. The adjacent fraction at +$04 is not overwritten by these origin stores. | `81:C90D`, `81:CA86` |
| Allocated slot at X | +$08 | 2 | Integer Y word. The adjacent fraction at +$07 is not overwritten by these origin stores. | `81:C916`, `81:CA8F` |
| ROM data bank $86 | $C61B | 10 | Two five-byte selector lists for intact and severed arms. The standing attack takes index 3 of the chosen list. | `81:CA3D` |
| ROM data bank $86 | $C625 | 192 | Six contiguous 32-byte rows. In order of offsets $00, $20, $40, $60, $80, $A0 they map to near, far, middle, then the same three ranges disarmed. Counts for choices $00/$02/$04/$06 in ascending roll order are 6/4/14/8, 6/14/6/6, 14/6/8/4, 11/0/0/21, 14/0/0/18 and 21/0/0/11. | `81:CA2D` |
| ROM data bank $86 | $C6E5 | 16 | Four signed word pairs (X,Y) in pixels. Ascending subtype order yields (-54,-2), (53,-2), (-34,13), (35,13). Allocation reads them in reverse. | `81:C907`, `81:C910` |
| ROM data bank $86 | $C6F5 | 8 | Four positive 16-bit upward speeds in subpixels per update, indexed by twice the low two random bits. Values are 1222, 1365, 1493 and 1611. | `81:C60E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F901` | `EA F9` | `80` | `80:F9EA` | `80:D55A` | Enemy ID $07 uses the word at $F8F3 plus twice the ID in program bank $80. |
| `81:C432` | `30 C5` | `81` | `81:C530` | `81:C42B` | Phase $04 selects combat in the table at $C42E. |
| `81:C5D7` | `E3 C5` | `81` | `81:C5E3` | `81:C536` | Attack $00 enters the jumping volley. |
| `81:C5D9` | `94 C6` | `81` | `81:C694` | `81:C536` | Attack $02 enters the whirlpool branch outside the firing handlers. |
| `81:C5DB` | `B6 C8` | `81` | `81:C8B6` | `81:C536` | Attack $04 enters the homing salvo. |
| `81:C5DD` | `2E C9` | `81` | `81:C92E` | `81:C536` | Attack $06 enters the standing volley. |
| `81:C5E8` | `F2 C5` | `81` | `81:C5F2` | `81:C5E5` | Step $00 selects jump velocity. |
| `81:C5EA` | `1F C6` | `81` | `81:C61F` | `81:C5E5` | Step $02 waits for the first nonzero marker. |
| `81:C5EC` | `39 C6` | `81` | `81:C639` | `81:C5E5` | Step $04 checks airborne poses. |
| `81:C5EE` | `64 C6` | `81` | `81:C664` | `81:C5E5` | Step $06 waits for floor contact. |
| `81:C5F0` | `84 C6` | `81` | `81:C684` | `81:C5E5` | Step $08 counts down to the next attack choice. |
| `81:C8BB` | `C1 C8` | `81` | `81:C8C1` | `81:C8B8` | Step $00 selects the homing pose. |
| `81:C8BD` | `CC C8` | `81` | `81:C8CC` | `81:C8B8` | Step $02 tries to create the homing children. |
| `81:C8BF` | `22 C9` | `81` | `81:C922` | `81:C8B8` | Step $04 waits for the end marker. |
| `81:C933` | `39 C9` | `81` | `81:C939` | `81:C930` | Step $00 sets facing and loads the pose. |
| `81:C935` | `47 C9` | `81` | `81:C947` | `81:C930` | Step $02 checks fresh standing markers. |
| `81:C937` | `6A C9` | `81` | `81:C96A` | `81:C930` | Step $04 waits for the next roll. |
| `80:F9EB` | `29 C4 81` | encoded | `81:C429` | `80:F9EA` | Actor 07 wrapper calls the long phase entry. |
| `81:CA24` | `86 90 84` | encoded | `84:9086` | `81:CA23` | Obtain a fresh decision value. |
| `81:C8E7` | `21 83 82` | encoded | `82:8321` | `81:C8E6` | Search the enemy pool for one homing child. |
| `81:CA5D` | `58 83 82` | encoded | `82:8358` | `81:CA5C` | Search the projectile pool for one torpedo. |
| `81:C62C` | `45 CA` | `81` | `81:CA45` | `81:C62B` | Call the shared torpedo routine and resume jump setup. |
| `81:C658` | `45 CA` | `81` | `81:CA45` | `81:C657` | Jumping repetitions tail-call the shared routine. |
| `81:C95A` | `45 CA` | `81` | `81:CA45` | `81:C959` | Standing shots tail-call the shared routine. |
| `81:C92B` | `F7 C9` | `81` | `81:C9F7` | `81:C92A` | The homing end marker selects another attack immediately. |
| `81:C973` | `F7 C9` | `81` | `81:C9F7` | `81:C972` | Standing cooldown expiry enters the selector. |
| `81:C691` | `F7 C9` | `81` | `81:C9F7` | `81:C690` | Jump cooldown expiry enters the selector. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D506

Enter an occupied enemy slot.

```asm
; Source    M   X   Instruction       Interpretation
80:D506  16   8   SEP #$30          ; REP at $80:D500 selected a 16-bit accumulator for the slot address. SEP now sets both widths to eight before the active-byte test.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Skip an empty slot.
80:D50C   8   8   JSR $D546         ; Save the previous position and enter the ID dispatch.
```

### 80:D550

Select a same-bank actor wrapper.

```asm
; Source    M   X   Instruction       Interpretation
80:D550  16   8   SEP #$20          ; The $80:D546 entry uses 16-bit A to save position. The alternate call at $80:D52B enters here directly with 8-bit A. SEP leaves both paths with 8-bit A.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear flag $80 on the slot before entering the handler.
80:D556   8   8   LDA $0A           ; Actor 07 becomes byte offset $0E after ASL.
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; The word at $80:F901 sends 07 to $80:F9EA.
```

### 80:F9EA

Call the boss through its long entry.

```asm
; Source    M   X   Instruction       Interpretation
80:F9EA   8   8   JSL $81C429       ; The wrapper keeps the slot in D and both operand widths at eight.
80:F9EE   8   8   RTS
```

### 81:C429

Dispatch the current boss phase.

```asm
; Source    M   X   Instruction       Interpretation
81:C429   8   8   LDX $01           ; Phase $04 enters combat.
81:C42B   8   8   JMP ($C42E,X)     ; The phase already measures bytes into the word table.
```

### 81:C530

Run the attack before processing damage.

```asm
; Source    M   X   Instruction       Interpretation
81:C530   8   8   LDA $33
81:C532   8   8   TSB $11           ; Merge the saved flag mask into the body flags.
81:C534   8   8   LDX $02           ; Read the even byte offset written by the selector.
81:C536   8   8   JSR ($C5D7,X)     ; The child dispatches tail-jump and eventually return here at $81:C539.
```

### 81:C9F7

Compute unsigned distance and select the near row.

```asm
; Source    M   X   Instruction       Interpretation
81:C9F7   8   8   REP #$20          ; Use word coordinates and leave the index registers at eight bits.
81:C9F9  16   8   LDA $05
81:C9FB  16   8   SEC
81:C9FC  16   8   SBC $0BAD         ; Subtract player X from body X after SEC.
81:C9FF  16   8   BCS $81:CA05      ; A borrow requires negating the word at $81:CA01 to obtain the magnitude.
81:CA01  16   8   EOR #$FFFF
81:CA04  16   8   INC A
81:CA05  16   8   CMP #$0080        ; Compare the full magnitude with 128 before narrowing A.
81:CA08  16   8   SEP #$20
81:CA0A   8   8   BCS $81:CA14      ; SEP preserved carry. Values of 128 or more take row $20, including values above 255.
81:CA0C   8   8   CMP #$50
81:CA0E   8   8   BCS $81:CA18      ; The remaining values 80 through 127 take row $40.
81:CA10   8   8   LDA #$00
81:CA12   8   8   BRA $81:CA1A      ; Distances 0 through 79 keep row $00.
```

### 81:CA14

Select the far row.

```asm
; Source    M   X   Instruction       Interpretation
81:CA14   8   8   LDA #$20          ; The second physical row holds the far choices.
81:CA16   8   8   BRA $81:CA1A      ; Skip the middle-distance constant.
```

### 81:CA18

Map arm state and a five-bit roll to an attack.

```asm
; Source    M   X   Instruction       Interpretation
81:CA18   8   8   LDA #$40          ; Only the middle range loads $40.
81:CA1A   8   8   LDX $36
81:CA1C   8   8   BEQ $81:CA21      ; With arms intact use the selected row unchanged.
81:CA1E   8   8   CLC
81:CA1F   8   8   ADC #$60          ; Add three rows for any nonzero arm-loss byte.
81:CA21   8   8   STA $37           ; Save the row base across the random call.
81:CA23   8   8   JSL $849086       ; The RNG restores the caller status at $84:909E.
81:CA27   8   8   AND #$1F          ; Keep a zero-based index from 0 through 31.
81:CA29   8   8   CLC
81:CA2A   8   8   ADC $37
81:CA2C   8   8   TAX
81:CA2D   8   8   LDA $C625,X       ; The largest index is $BF. The next byte, $86:C6E5, belongs to the homing offset table.
81:CA30   8   8   STA $02           ; Write an even byte offset for the next attack dispatch.
81:CA32   8   8   STZ $03           ; Reset the step even if the same attack was selected.
81:CA34   8   8   RTS
```

### 81:CA35

Select the corresponding body animation.

```asm
; Source    M   X   Instruction       Interpretation
81:CA35   8   8   LDX $36
81:CA37   8   8   BEQ $81:CA3C      ; An intact body uses selectors 0 through 4 as table indexes.
81:CA39   8   8   CLC
81:CA3A   8   8   ADC #$05          ; When disarmed, advance by five entries.
81:CA3C   8   8   TAX
81:CA3D   8   8   LDA $C61B,X       ; Read one selector byte from $86:C61B plus X.
81:CA40   8   8   JSL $848F07       ; Initialize the pose script. The helper saves and restores P and DBR.
81:CA44   8   8   RTS
```

### 81:C5E3

Dispatch the jumping volley.

```asm
; Source    M   X   Instruction       Interpretation
81:C5E3   8   8   LDX $03
81:C5E5   8   8   JMP ($C5E8,X)     ; Step offsets 0, 2, 4, 6 and 8 select setup, first release, airborne markers, landing, and cooldown.
```

### 81:C5F2

Choose launch velocity independently from the attack roll.

```asm
; Source    M   X   Instruction       Interpretation
81:C5F2   8   8   LDA #$02
81:C5F4   8   8   STA $03           ; Arm the first-release step.
81:C5F6   8   8   JSL $849086       ; Draw a fresh value for jump speed.
81:C5FA   8   8   AND #$03          ; Use two low bits doubled to index four words.
81:C5FC   8   8   ASL A
81:C5FD   8   8   TAX
81:C5FE   8   8   LDA $11
81:C600   8   8   ASL A
81:C601   8   8   ASL A
81:C602   8   8   REP #$20
81:C604  16   8   LDA #$0180
81:C607  16   8   BCS $81:C60C      ; The second ASL moved facing bit 6 into carry. Set means positive horizontal speed.
81:C609  16   8   LDA #$FE80
81:C60C  16   8   STA $1A           ; Latch +384 or -384 subpixels per update before later facing refreshes.
81:C60E  16   8   LDA $C6F5,X       ; Read upward speed from $86:C6F5 plus 0, 2, 4 or 6.
81:C611  16   8   STA $1C           ; Store the selected 16-bit launch speed.
81:C613  16   8   SEP #$20
81:C615   8   8   LDA #$2C
81:C617   8   8   STA $1E           ; Store the vertical speed decrement of 44.
81:C619   8   8   LDA #$02
81:C61B   8   8   JSR $CA35         ; Apply body animation index 2.
81:C61E   8   8   RTS
```

### 81:C61F

Fire the first jumping batch.

```asm
; Source    M   X   Instruction       Interpretation
81:C61F   8   8   JSL $84AC9B       ; Refresh facing from player X without changing launch velocity.
81:C623   8   8   JSL $848EEA       ; Advance the animation before testing its marker.
81:C627   8   8   LDA $0F
81:C629   8   8   BEQ $81:C638      ; Only zero waits. No sign or new-pose test gates this first release.
81:C62B   8   8   JSR $CA45         ; Attempt a torpedo batch and return to this handler.
81:C62E   8   8   LDA #$04
81:C630   8   8   STA $03           ; Advance even if all projectile slots were occupied.
81:C632   8   8   LDA $17
81:C634   8   8   AND #$7F
81:C636   8   8   STA $17           ; Consume the new-pose bit to prevent another release on the same pose.
81:C638   8   8   RTS
```

### 81:C639

Gate subsequent jumping batches.

```asm
; Source    M   X   Instruction       Interpretation
81:C639   8   8   JSL $84AC9B       ; Refresh facing before movement.
81:C63D   8   8   JSL $8281E8       ; Integrate the motion with the vertical decrement.
81:C641   8   8   JSL $8491BE       ; Apply terrain handling before the pose check.
81:C645   8   8   JSL $848EEA       ; Advance the animation.
81:C649   8   8   LDA $17
81:C64B   8   8   BPL $81:C663      ; Skip the marker entirely if pose bit 7 is clear.
81:C64D   8   8   AND #$7F
81:C64F   8   8   STA $17           ; Consume the bit even for a zero marker.
81:C651   8   8   LDA $0F
81:C653   8   8   BEQ $81:C663      ; A fresh zero marker produces no shot.
81:C655   8   8   BMI $81:C65A      ; A negative marker ends this firing step.
81:C657   8   8   JMP $CA45         ; A positive marker tail-calls the same torpedo batch as the first release.
```

### 81:C65A

Switch from firing to landing.

```asm
; Source    M   X   Instruction       Interpretation
81:C65A   8   8   LDA #$06
81:C65C   8   8   STA $03           ; Step 6 stops checking volley markers.
81:C65E   8   8   LDA #$01
81:C660   8   8   JSR $CA35         ; Load the landing animation through index 1.
81:C663   8   8   RTS               ; Shared return for no new firing pose.
```

### 81:C664

Start the cooldown on floor contact.

```asm
; Source    M   X   Instruction       Interpretation
81:C664   8   8   JSL $84AC9B       ; Refresh facing.
81:C668   8   8   JSL $8281E8       ; Continue the jump motion.
81:C66C   8   8   JSL $8491BE       ; Refresh collision flags.
81:C670   8   8   LDA $2B
81:C672   8   8   AND #$04
81:C674   8   8   BEQ $81:C683      ; Wait for floor bit 2.
81:C676   8   8   LDA #$08
81:C678   8   8   STA $03           ; Enter step 8.
81:C67A   8   8   LDA #$00
81:C67C   8   8   JSR $CA35         ; Select the idle animation.
81:C67F   8   8   LDA #$1E
81:C681   8   8   STA $34           ; Store 30 for subsequent cooldown updates.
81:C683   8   8   RTS
```

### 81:C684

Choose the next attack after landing.

```asm
; Source    M   X   Instruction       Interpretation
81:C684   8   8   JSL $84AC9B       ; Refresh facing during the wait.
81:C688   8   8   JSL $848EEA       ; Advance the idle animation.
81:C68C   8   8   DEC $34           ; Decrement the byte counter once per call.
81:C68E   8   8   BNE $81:C693      ; Keep waiting while nonzero.
81:C690   8   8   JMP $C9F7         ; Tail-call the distance selector on expiry.
```

### 81:C693

Return during the jump cooldown.

```asm
; Source    M   X   Instruction       Interpretation
81:C693   8   8   RTS               ; BNE at $81:C68E skips the next roll.
```

### 81:C8B6

Dispatch the homing attack.

```asm
; Source    M   X   Instruction       Interpretation
81:C8B6   8   8   LDX $03
81:C8B8   8   8   JMP ($C8BB,X)     ; The three word entries use step offsets 0, 2 and 4.
```

### 81:C8C1

Initialize the homing pose.

```asm
; Source    M   X   Instruction       Interpretation
81:C8C1   8   8   LDA #$02
81:C8C3   8   8   STA $03           ; Enter the marker wait.
81:C8C5   8   8   LDA #$03
81:C8C7   8   8   JSL $848F07       ; Start selector 3 directly without the arm-dependent table.
81:C8CB   8   8   RTS
```

### 81:C8CC

Request the homing batch on any nonzero marker.

```asm
; Source    M   X   Instruction       Interpretation
81:C8CC   8   8   JSL $84AC9B       ; Refresh the body facing while waiting.
81:C8D0   8   8   JSL $848EEA       ; Advance the animation.
81:C8D4   8   8   LDA $0F
81:C8D6   8   8   BEQ $81:C921      ; A zero marker waits. This gate has no new-pose or sign check.
81:C8D8   8   8   LDA #$03
81:C8DA   8   8   STA $0B           ; Start at child index 3.
81:C8DC   8   8   LDA #$04
81:C8DE   8   8   STA $03           ; Commit to recovery before attempting any allocation.
81:C8E0   8   8   LDA #$1E
81:C8E2   8   8   JSL $8088A2       ; Request cue $1E once even if no enemy slot is available.
81:C8E6   8   8   JSL $828321       ; Search the enemy pool. Re-entry has 16-bit indexes and the first call has 8-bit indexes. The callee establishes its own widths.
```

### 81:C8EA

Allocate independent homing children in descending order.

```asm
; Source    M   X   Instruction       Interpretation
81:C8EA   8  16   BNE $81:C91F      ; Nonzero ends the batch immediately. The allocator returns A8 and X16 on both paths.
81:C8EC   8  16   INC $0000,X       ; Increment the selected free slot active byte.
81:C8EF   8  16   LDA #$08
81:C8F1   8  16   STA $000A,X       ; Assign enemy actor $08.
81:C8F4   8  16   LDA $0B
81:C8F6   8  16   STA $000B,X       ; Copy the current body counter into the child subtype.
81:C8F9   8  16   REP #$20
81:C8FB  16  16   TDC
81:C8FC  16  16   STA $000C,X       ; Save D as the 16-bit owner slot address.
81:C8FF  16  16   LDA $0B
81:C901  16  16   AND #$0003        ; Mask out the neighboring byte before multiplying the child index by four.
81:C904  16  16   ASL A
81:C905  16  16   ASL A
81:C906  16  16   TAY
81:C907  16  16   LDA $C6E5,Y       ; Read signed X offset from record 3, 2, 1 or 0. No facing mirror is applied.
81:C90A  16  16   CLC
81:C90B  16  16   ADC $05
81:C90D  16  16   STA $0005,X       ; Write only the integer X word.
81:C910  16  16   LDA $C6E7,Y       ; Read Y from the second word of the same record.
81:C913  16  16   CLC
81:C914  16  16   ADC $08
81:C916  16  16   STA $0008,X       ; Write only the integer Y word.
81:C919  16  16   SEP #$20
81:C91B   8  16   DEC $0B           ; Decrement the byte counter after a successful child.
81:C91D   8  16   BPL $81:C8E6      ; Retry while nonnegative. Four successes leave $FF.
81:C91F   8  16   SEP #$30          ; Restore both widths to eight on either allocation exit.
81:C921   8   8   RTS               ; The zero-marker path returns here with both widths already eight.
```

### 81:C922

Wait for the homing end marker.

```asm
; Source    M   X   Instruction       Interpretation
81:C922   8   8   JSL $848EEA       ; Advance the script after the batch attempt.
81:C926   8   8   LDA $0F
81:C928   8   8   BPL $81:C92D      ; Zero and positive markers keep waiting.
81:C92A   8   8   JMP $C9F7         ; Any negative marker tail-calls the next attack roll.
```

### 81:C92D

Keep homing recovery active.

```asm
; Source    M   X   Instruction       Interpretation
81:C92D   8   8   RTS               ; Return without another allocation.
```

### 81:C92E

Dispatch the standing volley.

```asm
; Source    M   X   Instruction       Interpretation
81:C92E   8   8   LDX $03
81:C930   8   8   JMP ($C933,X)     ; The step selects setup, fresh-pose gate or cooldown.
```

### 81:C939

Initialize the standing firing animation.

```asm
; Source    M   X   Instruction       Interpretation
81:C939   8   8   JSL $84AC9B       ; Set facing on entry to this attack.
81:C93D   8   8   LDA #$02
81:C93F   8   8   STA $03           ; Enter step 2.
81:C941   8   8   LDA #$03
81:C943   8   8   JSR $CA35         ; Index 3 selects $04 with arms or $0C without them.
81:C946   8   8   RTS
```

### 81:C947

Consume only newly loaded standing markers.

```asm
; Source    M   X   Instruction       Interpretation
81:C947   8   8   JSL $848EEA       ; Advance the script.
81:C94B   8   8   LDA $17
81:C94D   8   8   BPL $81:C969      ; Bit 7 clear skips even a nonzero marker.
81:C94F   8   8   AND #$7F
81:C951   8   8   STA $17           ; Consume bit 7 while retaining the low seven pose bits.
81:C953   8   8   LDA $0F
81:C955   8   8   BEQ $81:C969      ; Zero returns without a batch.
81:C957   8   8   BMI $81:C95C      ; A negative marker starts cooldown.
81:C959   8   8   JMP $CA45         ; Positive values tail-call the torpedo batch.
```

### 81:C95C

Begin the standing cooldown.

```asm
; Source    M   X   Instruction       Interpretation
81:C95C   8   8   LDA #$04
81:C95E   8   8   STA $03           ; Step 4 handles the wait.
81:C960   8   8   LDA #$00
81:C962   8   8   JSR $CA35         ; Start the arm-dependent idle selector.
81:C965   8   8   LDA #$1E
81:C967   8   8   STA $34           ; Set the delay to 30 updates.
81:C969   8   8   RTS               ; Also reached for zero or stale markers.
```

### 81:C96A

Roll once on standing cooldown expiry.

```asm
; Source    M   X   Instruction       Interpretation
81:C96A   8   8   JSL $848EEA       ; Advance idle.
81:C96E   8   8   DEC $34           ; Decrement the cooldown.
81:C970   8   8   BNE $81:C975      ; Nonzero skips the selector.
81:C972   8   8   JMP $C9F7         ; Select the next attack when the counter reaches zero.
```

### 81:C975

Keep waiting after the standing volley.

```asm
; Source    M   X   Instruction       Interpretation
81:C975   8   8   RTS               ; Exit without consuming a random value.
```

### 81:CA45

Initialize shared torpedo batch state.

```asm
; Source    M   X   Instruction       Interpretation
81:CA45   8   8   LDA #$02
81:CA47   8   8   STA $0000         ; Start the descending subtype counter at 2.
81:CA4A   8   8   STZ $0001         ; Zero its high byte for the later 16-bit decrement.
81:CA4D   8   8   LDA $0F
81:CA4F   8   8   LSR A             ; Move marker parity into carry. REP changes only M.
81:CA50   8   8   REP #$20
81:CA52  16   8   LDA #$FFF5
81:CA55  16   8   BCS $81:CA5A      ; An odd marker retains -11. An even marker substitutes +6.
81:CA57  16   8   LDA #$0006
81:CA5A  16   8   STA $37           ; Save this signed word over the old decision row scratch.
81:CA5C  16   8   JSL $828358       ; Try a projectile slot. The first call has A16/X8 and retries have A16/X16. Both enter REP #$30.
```

### 81:CA60

Populate the projectile slot and test for a retry.

```asm
; Source    M   X   Instruction       Interpretation
81:CA60   8  16   BNE $81:CA97      ; On failure skip all child writes and preserve the counter.
81:CA62   8  16   INC $0000,X       ; Activate the slot returned in 16-bit X.
81:CA65   8  16   LDA #$1E
81:CA67   8  16   STA $000A,X       ; Assign projectile $1E.
81:CA6A   8  16   LDA $0000
81:CA6D   8  16   STA $000B,X       ; Copy descending subtype 2, 1 or 0.
81:CA70   8  16   LDA $11
81:CA72   8  16   AND #$40
81:CA74   8  16   STA $0011,X       ; Store only facing bit 6 in the child.
81:CA77   8  16   ASL A
81:CA78   8  16   ASL A             ; The second shift sends facing bit 6 to carry.
81:CA79   8  16   REP #$20
81:CA7B  16  16   LDA $37
81:CA7D  16  16   BCC $81:CA83      ; Clear uses the saved displacement directly. Set negates it.
81:CA7F  16  16   EOR #$FFFF
81:CA82  16  16   INC A
81:CA83  16  16   CLC
81:CA84  16  16   ADC $05
81:CA86  16  16   STA $0005,X       ; Store body X plus the signed adjusted displacement.
81:CA89  16  16   LDA $08
81:CA8B  16  16   SEC
81:CA8C  16  16   SBC #$0007
81:CA8F  16  16   STA $0008,X       ; Store body Y minus seven pixels. Both coordinates leave fractional bytes untouched.
81:CA92  16  16   DEC $0000         ; This is a word decrement. It goes from $0000 to $FFFF after the third success.
81:CA95  16  16   BPL $81:CA5C      ; Retry only while the decremented word is nonnegative.
```

### 81:CA97

Request one cue for a nonempty torpedo batch.

```asm
; Source    M   X   Instruction       Interpretation
81:CA97   8  16   SEP #$30          ; Normalize both widths from either A8/X16 failure or A16/X16 completion.
81:CA99   8   8   LDA $0000
81:CA9C   8   8   CMP #$02          ; The low counter byte remains 2 only when the very first request failed.
81:CA9E   8   8   BEQ $81:CAA6      ; Skip the cue if the batch is empty.
81:CAA0   8   8   LDA #$1E
81:CAA2   8   8   JSL $8088A2       ; Request $1E once for one, two or three successes.
81:CAA6   8   8   RTS
```

### 82:8321

Find a free enemy slot for a homing missile.

```asm
; Source    M   X   Instruction       Interpretation
82:8321   8   8   REP #$30          ; Both widths become sixteen regardless of caller widths.
82:8323  16  16   LDX #$0E68        ; Start at $0E68.
82:8326  16  16   LDA $0000,X       ; Read the whole first word of the candidate slot.
82:8329  16  16   BEQ $82:833B      ; A zero word takes the shared success return.
82:832B  16  16   TXA
82:832C  16  16   CLC
82:832D  16  16   ADC #$0040        ; Advance by the $40-byte slot stride.
82:8330  16  16   TAX
82:8331  16  16   CPX #$1228
82:8334  16  16   BCC $82:8326      ; Try the next slot below the exclusive end $1228, giving 15 candidates.
82:8336  16  16   SEP #$20
82:8338   8  16   LDA #$01          ; Exhaustion returns A=1 with Z clear and the indexes still wide.
82:833A   8  16   RTL
```

### 82:833B

Shared allocation success return.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; SEP sets M and Z while leaving the index width at sixteen. X still points at the free slot.
82:833D   8  16   RTL               ; The caller checks Z immediately and claims the slot itself.
```

### 82:8358

Find a free projectile slot for a torpedo.

```asm
; Source    M   X   Instruction       Interpretation
82:8358  16   8   REP #$30          ; Force both widths to sixteen. This entry is also valid on a retry with both already wide.
82:835A  16  16   LDX #$1428        ; Start at $1428.
82:835D  16  16   LDA $0000,X       ; A free slot must have a zero word at offset 0.
82:8360  16  16   BEQ $82:833B      ; The same success return is shared with the enemy scan.
82:8362  16  16   TXA
82:8363  16  16   CLC
82:8364  16  16   ADC #$0040        ; Advance one $40-byte slot.
82:8367  16  16   TAX
82:8368  16  16   CPX #$1628
82:836B  16  16   BCC $82:835D      ; Stop at $1628 exclusive after at most eight candidates.
82:836D  16  16   SEP #$20
82:836F   8  16   LDA #$01          ; Failure returns A=1 with Z clear, A8 and X16.
82:8371   8  16   RTL
```

## Sources

- `docs/bosses/review/X1-LaunchOctopus.md`
- `docs/bosses/encounters/X1-LaunchOctopus.md`
- `MegaEDXCore/Research/mmx1-launch-octopus.json`
- `XSharp.Tests/X1LaunchOctopusControlTests.cs`

## Open questions

- Static review of the pinned X1 USA revision. No live execution or paired recording measured marker timing, slot occupancy, the update order of newborn children or simultaneous hits.
- The choice counts describe all 32 possible masked values. They do not establish how often a roll occurs during play. The global RNG history and the data bank at every possible caller were not traced.
- The whirlpool target, recoil handling, child steering, collisions and the internals of the sound request lie outside this selection and spawn path.

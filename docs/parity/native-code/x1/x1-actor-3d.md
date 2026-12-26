# X1 — Boomer Kuwanger elevator contact and ascent

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. The X1 module registers $3D as BoomerKuwangerElevator. The type 3 placement list has exactly one, in stage $07. Parsing its 33 columns and 82 events places index 31 at $85:98A1 in column $28 with ID $3D, subtype zero, X 1280, Y 4416 and flags four. The packaged native event and original_object entity agree. This is a spawn marker. The first call replaces the integer position with (1408,4480). The slot keeps its fractions. The normal $80:F96D word points to $80:FAF8 and that bridge calls $87:ADD8. The routine uses M8 and X8 on entry, reads the velocity table with DBR $86, and uses program bank $87 for both indexed routine tables. At $82:827D the common initializer uses twice (ID minus one) for the type record and clears the velocity words. Active processing pauses outside camera-relative X -64 through 319 or Y -64 through 287. The final $82:808F pass uses wider ranges of -96 through 351 and -80 through 303. It clears +$0E when outside or sets $81 and hands off to presentation when inside. Each eligible control call corrects the rider first, updates the phase, then transfers integer displacement only if contact was accepted. Once started, the lift can continue without a rider. No child allocation, local release or phase reset was found. Boarding issues map command zero. Its stage $07 script at $84:C866 has header one and two vertical strips of four cells at X $0500 and $0510, both starting at Y $1120, followed by the terminator at $84:C875. The interpreter updates the map and separately filters its transfer work by camera position. The lift changes camera bounds and focus thresholds, then requests independent vertical shakes on ascent and arrival. Both use duration sixteen, first with amplitude three and period one, later amplitude one and period four. Counting boarding as eligible update zero, updates 1 through 60 wait. Closed-form arithmetic for all 256 initial Y fractions gives 321, 128, 384 and 433 moving updates in the four nonzero bands. The first motion occurs at +61 and the 1266th at +1326, reaching $0ACE with the starting fraction. Zero speed at +1327 only selects phase four. At +1328 the one-time arrival handler sets integer Y to $0ACF and can carry a supported player down one pixel. The motor request occurs 76 times at motion calls 64, 80 and every sixteen through 1264. These are static control counts, excluding skipped calls and delays in other systems.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Elevator direct page | +$00 | 1 | Active marker. The initial value one qualifies for the normal sweep and is skipped in the restricted pass. | `80:DDA0`, `80:D50A`, `80:D529` |
| Elevator direct page | +$01 | 1 | Primary entry selector. The common initializer writes two for an active record. | `87:ADD8`, `87:ADDC` |
| Elevator direct page | +$02 | 1 | Even phase offsets zero, two and four select boarding, ascent and settlement. | `87:AE0A`, `87:AE27`, `87:AE99` |
| Elevator direct page | +$03 | 1 | Movement table offset zero, two or four during ascent. In phase four this becomes the zero or nonzero arrival latch. | `87:AE62`, `87:AE73`, `87:AE78`, `87:AE9B`, `87:AEA2`, `87:AEA6` |
| Elevator direct page | +$04 | 1 | X fraction. The route initializer replaces only the adjacent integer word. | `87:ADF1` |
| Elevator direct page | +$05 | 2 | Integer X in pixels. The spawn marker is $0500 and the fixed route center is $0580. | `80:DD96`, `80:DD9D`, `87:ADF1`, `82:C711` |
| Elevator direct page | +$07 | 1 | Y fraction. The ascent subtracts 8.8 velocities from the packed coordinate and both endpoint writes retain this byte. | `87:ADF6`, `87:AE9D`, `87:AEBD` |
| Elevator direct page | +$08 | 2 | Integer Y in pixels, forced initially to $1180 and on arrival to $0ACF. | `80:DD7E`, `80:DD84`, `87:ADF6`, `87:AEE0`, `87:AEBD`, `87:AF26`, `82:C71D` |
| Elevator direct page | +$0A | 1 | Type ID $3D produces byte offset $7A in the regular actor table. | `80:DD8A`, `80:D556` |
| Elevator direct page | +$0B | 1 | Placement parameter zero, unused by this controller's branch logic. | `80:DD90` |
| Elevator direct page | +$0C | 2 | Admission record pointer. Placement index 31 corresponds to $7E:FA9D in the five-byte record pool. | `80:DDA7` |
| Elevator direct page | +$0E | 1 | Presentation flag. The sweep clears the high bit before dispatch and the broader visibility helper updates the byte after the phase. | `80:D554`, `87:AE17` |
| Elevator direct page | +$12 | 1 | Presentation selector zero, separate from the two state selectors. | `87:ADE0`, `87:AE17` |
| Elevator direct page | +$1C | 2 | Upward-positive 8.8 Y speed. The five choices are $0100, $0180, $0200, $0100 and zero. | `87:AF09`, `87:AE91`, `87:AE93`, `87:AE9D` |
| Elevator direct page | +$20 | 2 | Shape pointer $D19E. Bank $86 holds zero offsets and half-extents 80 and 19. The rider check uses its own absolute X limits. | `87:ADFB`, `87:AF1C`, `87:AF34` |
| Elevator direct page | +$22 | 2 | Previous integer X copied by the normal sweep before dispatch. | `80:D54A`, `82:C714` |
| Elevator direct page | +$24 | 2 | Previous integer Y for the post-phase carry. | `80:D54E`, `82:C720` |
| Elevator direct page | +$2C | 2 | Contact scratch. Byte tests and clear use +$2C. On acceptance a word write sets +$2C to four and +$2D to zero. | `87:AE05`, `87:AF58`, `87:AE21`, `87:AE0F` |
| Elevator direct page | +$30 | 1 | Common slot parameter cleared during setup and then set to one by this actor. No local reader determines its wider effect. | `87:ADDC`, `87:ADEA` |
| Elevator direct page | +$33 | 1 | Sixty eligible updates of pre-motion delay. | `87:AE37`, `87:AE6D` |
| Elevator direct page | +$34 | 1 | Countdown to the next motor request. Starts at 64 and reloads on reaching zero. | `87:AE3D`, `87:AE80`, `87:AE86` |
| Elevator direct page | +$35 | 1 | Initial reload 64 overwritten with 16 by every speed lookup, including the first. | `87:AE3B`, `87:AE84`, `87:AF0B` |
| Low WRAM | $0000 | 2 | Integer support surface Y computed as platform Y minus nineteen. | `87:AF37`, `87:AF42` |
| Low WRAM | $0BAD | 2 | Player integer X. Test against [$0520,$05DF), then add the platform's integer displacement on contact. | `87:AF19`, `82:C717`, `82:C71A` |
| Low WRAM | $0BB0 | 2 | Player integer Y. Qualification spans platform Y minus 32 through platform Y plus 45 inclusive in this route. Correct first, then carry. | `87:AF2C`, `87:AF3A`, `87:AF4F`, `82:C723`, `82:C726` |
| Low WRAM | $0BCF | 1 | Any low-seven-bit flag enables this geometric contact test. Bit seven alone is insufficient. | `87:AF10`, `87:AF13` |
| Low WRAM | $0BD4 | 2 | Set support bit $0004 via a word TSB. Other bits are preserved. There is no corresponding clear in the elevator. | `87:AF55` |
| Low WRAM | $1E4D | 2 | Camera X integer used for the pre-phase gate. | `82:8073` |
| Low WRAM | $1E50 | 2 | Camera Y integer used for the pre-phase gate. | `82:8082` |
| Low WRAM | $1E5E | 2 | Minimum camera X becomes $0500 on boarding. | `87:AE50` |
| Low WRAM | $1E60 | 2 | Maximum camera X is $0500 during ascent and $0600 at the endpoint. | `87:AE56`, `87:AECE` |
| Low WRAM | $1E68 | 2 | Minimum camera Y becomes $0A00 on boarding. | `87:AE5C` |
| Low WRAM | $1E6E | 2 | Maximum camera Y becomes $0A00 at arrival. | `87:AED4` |
| Low WRAM | $1E70 | 2 | Upper vertical focus threshold in screen pixels changes to $0080 during ascent and $0060 at settlement. | `87:AE44`, `87:AEC2` |
| Low WRAM | $1E72 | 2 | Lower vertical focus threshold in screen pixels changes to $00A0 during ascent and $0080 at settlement. | `87:AE4A`, `87:AEC8` |
| Low WRAM | $1F7A | 1 | Stage $07 selects both the placement stream and the command-zero row. | `80:DB96`, `84:8025` |
| Low WRAM | $1F15 | 1 | Nonzero selects the restricted actor sweep, which skips control for positive active markers. | `80:D267`, `80:D26A` |
| ROM bank $86 | $D1A2 | 10 | Five consecutive little-endian words, indexed by even byte offset from zero through eight. The crossing test is unsigned and inclusive. | `87:AF06` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `85:82D0` | `B6 97` | `85` | `85:97B6` | `80:DB9D` | The stage $07 stream starts at $85:97B6 and reaches the next stream at $85:9A16 after its repeated-column terminator. |
| `80:F96D` | `F8 FA` | `80` | `80:FAF8` | `80:D55A` | Type $3D selects the word at $80:F96D in the ordinary actor directory. |
| `80:FAF9` | `D8 AD 87` | encoded | `87:ADD8` | `80:FAF8` | The bridge contains a 24-bit little-endian operand targeting the elevator entry. |
| `87:AE1B` | `21 AE` | `87` | `87:AE21` | `87:AE0C` | Wait for the first qualifying rider at phase offset $00. |
| `87:AE1D` | `62 AE` | `87` | `87:AE62` | `87:AE0C` | Delay and ascend at phase offset $02. |
| `87:AE1F` | `A2 AE` | `87` | `87:AEA2` | `87:AE0C` | Settle once, then stay active at phase offset $04. |
| `87:ADDD` | `7D 82 82` | encoded | `82:827D` | `87:ADDC` | Shared type initializer. |
| `87:ADFF` | `6E 80 82` | encoded | `82:806E` | `87:ADFE` | Expanded pre-dispatch camera bounds. |
| `87:AE08` | `10 AF` | `87` | `87:AF10` | `87:AE07` | Local contact correction before movement. |
| `87:AE14` | `0E C7 82` | encoded | `82:C70E` | `87:AE13` | Transfer integer displacement to a supported player. |
| `87:AE18` | `8F 80 82` | encoded | `82:808F` | `87:AE17` | Tail-call the broader presentation check. |
| `87:AE2C` | `00 80 84` | encoded | `84:8000` | `87:AE2B` | Map command zero on first contact. |
| `87:AE32` | `A2 88 80` | encoded | `80:88A2` | `87:AE31` | Boarding request. |
| `87:AE67` | `6D AE` | `87` | `87:AE6D` | `87:AE64` | Count down at subphase offset $00. |
| `87:AE69` | `76 AE` | `87` | `87:AE76` | `87:AE64` | Begin ascent and fall through at subphase offset $02. |
| `87:AE6B` | `80 AE` | `87` | `87:AE80` | `87:AE64` | Continue ascent at subphase offset $04. |
| `87:AE7D` | `33 A3 84` | encoded | `84:A333` | `87:AE7C` | Default vertical shake on the first ascent step. |
| `87:AE8B` | `A2 88 80` | encoded | `80:88A2` | `87:AE8A` | Repeated motor request. |
| `87:AE8F` | `DA AE` | `87` | `87:AEDA` | `87:AE8E` | Choose the vertical velocity and refresh the interval. |
| `87:AE9E` | `5D 82 82` | encoded | `82:825D` | `87:AE9D` | Subtract the 8.8 speed from the packed Y coordinate. |
| `87:AEAF` | `3C A3 84` | encoded | `84:A33C` | `87:AEAE` | Custom vertical shake on arrival. |
| `87:AEB5` | `A2 88 80` | encoded | `80:88A2` | `87:AEB4` | Arrival request. |
| `84:B949` | `66 C8` | `84` | `84:C866` | `84:802C` | Stage $07 command zero selects a map update script via the stage offset byte $A7. |
| `80:D26D` | `1D D5` | `80` | `80:D51D` | `80:D26C` | Restricted scheduler branch. |
| `80:D272` | `00 D5` | `80` | `80:D500` | `80:D271` | Ordinary scheduler branch. |
| `80:D50D` | `46 D5` | `80` | `80:D546` | `80:D50C` | Position snapshots before regular actor dispatch. |
| `80:D52C` | `50 D5` | `80` | `80:D550` | `80:D52B` | Dispatch without snapshots for negative markers only. |
| `80:D535` | `8F 80 82` | encoded | `82:808F` | `80:D534` | Restricted presentation pass. |
| `87:ADE5` | `07 8F 84` | encoded | `84:8F07` | `87:ADE4` | Select the initial sequence with command byte zero. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DB90

Locate the stage $07 stream using the stage index.

```asm
; Source    M   X   Instruction       Interpretation
80:DB90  16   8   SEP #$30          ; Set byte widths before multiplying the stage number.
80:DB92   8   8   LDA #$85
80:DB94   8   8   PHA
80:DB95   8   8   PLB               ; Read stream addresses in bank $85.
80:DB96   8   8   LDA $1F7A
80:DB99   8   8   ASL A             ; The directory has two bytes per stage.
80:DB9A   8   8   TAX
80:DB9B   8   8   REP #$20
80:DB9D  16   8   LDA $82C2,X       ; Stage $07 selects $85:82D0 and resolves to $85:97B6.
80:DBA0  16   8   STA $10           ; Set the stage stream cursor.
80:DBA2  16   8   LDA #$F800
80:DBA5  16   8   STA $14
80:DBA7  16   8   LDA #$FA02
80:DBAA  16   8   STA $18           ; The five-byte placement records begin at $7E:FA02.
```

### 80:DD6E

Populate an admitted type 3 slot from a seven-byte placement.

```asm
; Source    M   X   Instruction       Interpretation
80:DD6E   8  16   PHB
80:DD6F   8  16   LDA #$7E
80:DD71   8  16   PHA
80:DD72   8  16   PLB
80:DD73   8  16   LDA #$01
80:DD75   8  16   STA ($14)         ; Mark the placement admitted in bank $7E.
80:DD77   8  16   PLB               ; Restore the source bank before fetching marker coordinates.
80:DD78   8  16   LDY #$0001
80:DD7B   8  16   LDA ($18),Y
80:DD7D   8  16   INY
80:DD7E   8  16   STA $0008,X       ; Store the low byte of Y.
80:DD81   8  16   LDA ($18),Y
80:DD83   8  16   INY
80:DD84   8  16   STA $0009,X       ; Complete the original Y word $1140 (4416).
80:DD87   8  16   LDA ($18),Y       ; Y now addresses source offset three. The stage $07 event at $85:98A1 has ID $3D.
80:DD89   8  16   INY
80:DD8A   8  16   STA $000A,X       ; Publish the ID in the slot.
80:DD8D   8  16   LDA ($18),Y
80:DD8F   8  16   INY
80:DD90   8  16   STA $000B,X       ; Store the zero parameter. No branch in this elevator's controller reads it.
80:DD93   8  16   LDA ($18),Y
80:DD95   8  16   INY
80:DD96   8  16   STA $0005,X       ; Write the low X byte.
80:DD99   8  16   LDA ($18),Y
80:DD9B   8  16   AND #$1F          ; Discard the three packed flag bits.
80:DD9D   8  16   STA $0006,X       ; The initial placement X is $0500. The elevator replaces this word on its first dispatch.
80:DDA0   8  16   INC $0000,X       ; The newly occupied slot has active byte one, which requires the ordinary sweep.
80:DDA3   8  16   REP #$20
80:DDA5  16  16   LDA $14
80:DDA7  16  16   STA $000C,X       ; Store the WRAM placement pointer at +$0C.
```

### 80:D500

Ordinary sweep visits fifteen regular enemy slots.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68        ; Start with slot $0E68.
80:D505  16   8   TCD               ; Transfer each base to D.
80:D506  16   8   SEP #$30          ; Establish M8 and X8 before reading the active byte.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Skip inactive records.
80:D50C   8   8   JSR $D546         ; Save both position words, then dispatch by type.
80:D50F   8   8   REP #$21          ; Restore M16 and clear carry before the stride calculation. The elevator initializer can return with M16 already set.
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; Advance by $40 bytes.
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505      ; Stop before $1228.
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D51D

Restricted sweep skips the normal positive elevator record.

```asm
; Source    M   X   Instruction       Interpretation
80:D51D   8   8   REP #$20
80:D51F  16   8   LDA #$0E68        ; Use the same pool.
80:D522  16   8   TCD               ; Install the current record as D.
80:D523  16   8   SEP #$30
80:D525   8   8   LDA $00
80:D527   8   8   BEQ $80:D538      ; Skip an empty record.
80:D529   8   8   BPL $80:D530      ; A positive active byte bypasses type dispatch.
80:D52B   8   8   JSR $D550         ; Only a negative active byte takes the short path without position snapshots.
80:D52E   8   8   BRA $80:D538      ; Rejoin the loop tail.
```

### 80:D546

Snapshot integer position before dispatching ID $3D.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Save the current integer X at +$22.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Save the current integer Y at +$24.
80:D550  16   8   SEP #$20          ; Narrow A again. The restricted exceptional path joins at this point.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear the presentation high bit.
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A             ; Double the ID in byte mode, giving offset $7A.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Use a word in program bank $80 at $F8F3 + $7A = $F96D.
```

### 80:FAF8

Type $3D bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FAF8   8   8   JSL $87ADD8       ; The long call enters the elevator with M8, X8 and D pointing to its record.
80:FAFC   8   8   RTS               ; Return to the original sweep. This RTS has no width-dependent operand.
```

### 87:ADD8

Initialize the fixed route once, regardless of the placement coordinates.

```asm
; Source    M   X   Instruction       Interpretation
87:ADD8   8   8   LDX $01           ; Read the primary byte. It is a zero versus nonzero test here.
87:ADDA   8   8   BNE $87:ADFE      ; Any nonzero value selects active processing.
87:ADDC   8   8   JSL $82827D       ; Common setup sets +$01 to two, loads type data and resets velocity.
87:ADE0   8   8   STZ $12           ; Select presentation offset zero.
87:ADE2   8   8   LDA #$00
87:ADE4   8   8   JSL $848F07       ; Initialize sequence zero.
87:ADE8   8   8   LDA #$01
87:ADEA   8   8   STA $30           ; Set the common slot parameter to one.
87:ADEC   8   8   REP #$20
87:ADEE  16   8   LDA #$0580
87:ADF1  16   8   STA $05           ; Write integer X = $0580 (1408), retaining the fraction at +$04.
87:ADF3  16   8   LDA #$1180
87:ADF6  16   8   STA $08           ; Write integer Y = $1180 (4480), retaining the fraction at +$07.
87:ADF8  16   8   LDA #$D19E
87:ADFB  16   8   STA $20           ; Install the shape word $D19E. The manual player test below uses its own thresholds.
87:ADFD  16   8   RTL               ; Initialization returns with M16. No contact or motion occurs during this dispatch.
```

### 87:ADFE

Pause the controller outside the expanded camera rectangle.

```asm
; Source    M   X   Instruction       Interpretation
87:ADFE   8   8   JSL $82806E       ; Check the current position before clearing contact or dispatching a phase.
87:AE02   8   8   BCC $87:AE05      ; Carry clear enters the contact and phase logic.
87:AE04   8   8   RTL               ; Carry set returns without releasing the slot or advancing any timer. Even the previous contact field is left intact.
```

### 87:AE05

Resolve support before motion, carry after motion.

```asm
; Source    M   X   Instruction       Interpretation
87:AE05   8   8   STZ $2C           ; Clear the low contact byte each eligible update.
87:AE07   8   8   JSR $AF10         ; Resolve player contact using the platform's current integer position.
87:AE0A   8   8   LDX $02           ; Read the phase as a byte offset into three words.
87:AE0C   8   8   JSR ($AE1B,X)     ; Select the waiting, moving or settled phase in program bank $87.
87:AE0F   8   8   LDA $2C           ; Test the earlier support decision again after the phase handler.
87:AE11   8   8   BEQ $87:AE17      ; No support bypasses delta transfer, without cancelling the ascent.
87:AE13   8   8   JSL $82C70E       ; Add current-minus-saved platform integer deltas to the player.
87:AE17   8   8   JML $82808F       ; Tail-call presentation even after arrival. This branch has no local retirement.
```

### 87:AE21

Phase 0 waits for contact. Boarding starts the delay, changes the map and locks horizontal camera travel.

```asm
; Source    M   X   Instruction       Interpretation
87:AE21   8   8   LDA $2C           ; The test sees the result of this update's contact pass.
87:AE23   8   8   BEQ $87:AE61      ; Without support return directly to the common phase tail.
87:AE25   8   8   LDA #$02
87:AE27   8   8   STA $02           ; Contact latches phase two. Later contact loss does not reset this state.
87:AE29   8   8   LDA #$00
87:AE2B   8   8   JSL $848000       ; Run map command zero for stage seven. The shared service uses absolute scratch $002C, distinct from this slot's +$2C.
87:AE2F   8   8   LDA #$5E
87:AE31   8   8   JSL $8088A2       ; Issue request $5E once on boarding.
87:AE35   8   8   LDA #$3C
87:AE37   8   8   STA $33           ; Initialize a sixty-update wait.
87:AE39   8   8   LDA #$40
87:AE3B   8   8   STA $35           ; Seed the reload byte with 64.
87:AE3D   8   8   STA $34           ; The first countdown also starts at 64.
87:AE3F   8   8   REP #$20
87:AE41  16   8   LDA #$0080
87:AE44  16   8   STA $1E70         ; Change the camera parameter pair to $0080 and $00A0.
87:AE47  16   8   LDA #$00A0
87:AE4A  16   8   STA $1E72
87:AE4D  16   8   LDA #$0500
87:AE50  16   8   STA $1E5E         ; Constrain the minimum and maximum camera X to $0500.
87:AE53  16   8   LDA #$0500
87:AE56  16   8   STA $1E60         ; Set the right bound equal to the left bound.
87:AE59  16   8   LDA #$0A00
87:AE5C  16   8   STA $1E68         ; Set the vertical lower numerical bound to $0A00. The upper numerical bound is untouched here.
87:AE5F  16   8   SEP #$20          ; Return to byte operations.
87:AE61   8   8   RTS
```

### 87:AE62

Phase 2 indexes the movement subphase table.

```asm
; Source    M   X   Instruction       Interpretation
87:AE62   8   8   LDX $03           ; The subphase is already an even byte offset. No multiplication occurs.
87:AE64   8   8   JMP ($AE67,X)     ; A tail jump reuses the caller's indexed JSR return address.
```

### 87:AE6D

Movement subphase 0 consumes the complete wait.

```asm
; Source    M   X   Instruction       Interpretation
87:AE6D   8   8   DEC $33           ; The first decrement occurs on the next eligible update after boarding.
87:AE6F   8   8   BNE $87:AE75      ; Nonzero values finish the update.
87:AE71   8   8   LDA #$02
87:AE73   8   8   STA $03           ; At zero set subphase two. This update still has no motion.
87:AE75   8   8   RTS
```

### 87:AE76

Movement subphase 2 requests a shake and immediately begins moving.

```asm
; Source    M   X   Instruction       Interpretation
87:AE76   8   8   LDA #$04
87:AE78   8   8   STA $03           ; Subsequent calls go straight to subphase four.
87:AE7A   8   8   LDA #$10
87:AE7C   8   8   JSL $84A333       ; Request duration $10 with the service defaults and continue into the countdown.
```

### 87:AE80

Movement subphase 4 handles cadence, velocity choice and displacement in that order.

```asm
; Source    M   X   Instruction       Interpretation
87:AE80   8   8   DEC $34           ; Decrement the current interval even on the final zero-speed selection.
87:AE82   8   8   BNE $87:AE8E      ; A nonzero counter skips the reload and request.
87:AE84   8   8   LDA $35
87:AE86   8   8   STA $34           ; Copy the previous reload byte. After the first lookup it is always sixteen.
87:AE88   8   8   LDA #$5F
87:AE8A   8   8   JSL $8088A2       ; Request $5F first at motion call 64, then every sixteen calls.
87:AE8E   8   8   JSR $AEDA         ; Resolve unsigned Y bands before applying displacement.
87:AE91   8   8   LDA $1C
87:AE93   8   8   ORA $1D           ; Check both bytes of the chosen 8.8 velocity.
87:AE95   8   8   BNE $87:AE9D      ; A nonzero speed leaves the phase unchanged.
87:AE97   8   8   LDA #$04
87:AE99   8   8   STA $02           ; Zero speed selects phase four. The endpoint snap waits for the next eligible dispatch.
87:AE9B   8   8   STZ $03           ; Clear the arrival latch.
87:AE9D   8   8   JSL $82825D       ; Subtract the selected velocity even when zero.
87:AEA1   8   8   RTS
```

### 87:AEA2

Phase 4 corrects the endpoint once and keeps supporting the player.

```asm
; Source    M   X   Instruction       Interpretation
87:AEA2   8   8   LDX $03
87:AEA4   8   8   BNE $87:AED9      ; A nonzero subphase suppresses repeated arrival effects. The outer contact pass still runs.
87:AEA6   8   8   INC $03           ; Set subphase one as a latch, no longer a table offset.
87:AEA8   8   8   LDA #$10
87:AEAA   8   8   LDX #$01
87:AEAC   8   8   LDY #$04
87:AEAE   8   8   JSL $84A33C       ; Request a sixteen-tick shake with X = one and Y = four.
87:AEB2   8   8   LDA #$5D
87:AEB4   8   8   JSL $8088A2       ; Issue request $5D once.
87:AEB8   8   8   REP #$20
87:AEBA  16   8   LDA #$0ACF
87:AEBD  16   8   STA $08           ; Correct integer Y from $0ACE to $0ACF for the normal route, retaining the fractional byte. A rider receives the positive one-pixel delta.
87:AEBF  16   8   LDA #$0060
87:AEC2  16   8   STA $1E70         ; Restore the parameter pair to $0060 and $0080.
87:AEC5  16   8   LDA #$0080
87:AEC8  16   8   STA $1E72
87:AECB  16   8   LDA #$0600
87:AECE  16   8   STA $1E60         ; Open the right camera bound to $0600. The left remains $0500.
87:AED1  16   8   LDA #$0A00
87:AED4  16   8   STA $1E6E         ; Fix the vertical upper numerical bound at $0A00, matching the earlier lower bound.
87:AED7  16   8   SEP #$20          ; Restore byte A. There is no slot release.
87:AED9   8   8   RTS
```

### 87:AEDA

Choose one of five unsigned Y bands with M16, X8 and Y8.

```asm
; Source    M   X   Instruction       Interpretation
87:AEDA   8   8   REP #$20
87:AEDC  16   8   LDX #$00          ; Start at word offset zero. Y is the reload constant $10 in every band.
87:AEDE  16   8   LDY #$10
87:AEE0  16   8   LDA $08           ; Compare only the integer coordinate.
87:AEE2  16   8   CMP #$1040
87:AEE5  16   8   BCS $87:AF06      ; At or above $1040 choose $0100.
87:AEE7  16   8   INX
87:AEE8  16   8   INX
87:AEE9  16   8   LDY #$10
87:AEEB  16   8   CMP #$0F80
87:AEEE  16   8   BCS $87:AF06      ; From $0F80 through $103F choose $0180.
87:AEF0  16   8   INX
87:AEF1  16   8   INX
87:AEF2  16   8   LDY #$10
87:AEF4  16   8   CMP #$0C80
87:AEF7  16   8   BCS $87:AF06      ; From $0C80 through $0F7F choose $0200.
87:AEF9  16   8   INX
87:AEFA  16   8   INX
87:AEFB  16   8   LDY #$10
87:AEFD  16   8   CMP #$0ACF
87:AF00  16   8   BCS $87:AF06      ; From $0ACF through $0C7F choose $0100. Equality still moves one more pixel.
87:AF02  16   8   INX
87:AF03  16   8   INX
87:AF04  16   8   LDY #$10          ; Below $0ACF select offset eight and retain the same reload value.
87:AF06  16   8   LDA $D1A2,X       ; DBR $86 supplies five speed words at $86:D1A2, with offsets zero, two, four, six and eight.
87:AF09  16   8   STA $1C           ; Store the complete 8.8 speed.
87:AF0B  16   8   STY $35           ; STY writes one byte despite M16.
87:AF0D  16   8   SEP #$20          ; Restore M8 before the caller tests both velocity bytes.
87:AF0F   8   8   RTS
```

### 87:AF10

Qualify the player and correct the integer anchor before any motion.

```asm
; Source    M   X   Instruction       Interpretation
87:AF10   8   8   LDA $0BCF
87:AF13   8   8   AND #$7F          ; Mask out bit seven of $0BCF. Any surviving bit permits the geometric tests.
87:AF15   8   8   BEQ $87:AF5C      ; With no qualifying bits, return in byte mode.
87:AF17   8   8   REP #$20          ; All bounds and the final contact store use M16.
87:AF19  16   8   LDA $0BAD
87:AF1C  16   8   CMP #$0520        ; The X limits are hard-coded world coordinates.
87:AF1F  16   8   BCC $87:AF5A      ; Reject X below $0520.
87:AF21  16   8   CMP #$05DF
87:AF24  16   8   BCS $87:AF5A      ; Reject X at or above $05DF. Accepted X is 1312 through 1502, inclusive.
87:AF26  16   8   LDA $08
87:AF28  16   8   CLC
87:AF29  16   8   ADC #$002D        ; Add 45 to the platform's integer Y.
87:AF2C  16   8   CMP $0BB0
87:AF2F  16   8   BCC $87:AF5A      ; Reject the player if integer Y exceeds the result.
87:AF31  16   8   LDA $08
87:AF33  16   8   CLC
87:AF34  16   8   ADC #$FFED        ; Subtract nineteen to get the top surface.
87:AF37  16   8   STA $0000         ; Save that value in absolute scratch $0000.
87:AF3A  16   8   LDA $0BB0
87:AF3D  16   8   CLC
87:AF3E  16   8   ADC #$000D        ; Use player integer Y plus thirteen as the lower contact point.
87:AF41  16   8   SEC
87:AF42  16   8   SBC $0000         ; Subtract the saved surface.
87:AF45  16   8   BCC $87:AF5A      ; A borrow rejects player Y below elevator Y minus 32 in this route's coordinate range.
87:AF47  16   8   EOR #$FFFF        ; Negate penetration and add it back to player integer Y. No velocity or direction test occurs here.
87:AF4A  16   8   INC A
87:AF4B  16   8   CLC
87:AF4C  16   8   ADC $0BB0
87:AF4F  16   8   STA $0BB0         ; Place the integer anchor at elevator Y minus 32. The fractional byte at $0BAF survives.
87:AF52  16   8   LDA #$0004
87:AF55  16   8   TSB $0BD4         ; Set bit two in the player word without clearing other bits.
87:AF58  16   8   STA $2C           ; Store word $0004 at +$2C, also zeroing +$2D. The earlier clear and later tests only use the low byte.
87:AF5A  16   8   SEP #$20          ; Return from every word-width branch with M8.
87:AF5C   8   8   RTS
```

### 82:C70E

Apply only integer platform deltas when contact survived.

```asm
; Source    M   X   Instruction       Interpretation
82:C70E   8   8   PHP               ; Save processor status.
82:C70F   8   8   REP #$20
82:C711  16   8   LDA $05
82:C713  16   8   SEC
82:C714  16   8   SBC $22           ; Subtract the pre-dispatch X snapshot.
82:C716  16   8   CLC
82:C717  16   8   ADC $0BAD
82:C71A  16   8   STA $0BAD         ; The route keeps X fixed, so this normally adds zero.
82:C71D  16   8   LDA $08
82:C71F  16   8   SEC
82:C720  16   8   SBC $24           ; Subtract the earlier integer Y, allowing one- or two-pixel displacement even at fractional speed.
82:C722  16   8   CLC
82:C723  16   8   ADC $0BB0
82:C726  16   8   STA $0BB0         ; Apply the result to the already corrected player anchor.
82:C729  16   8   SEP #$20
82:C72B   8   8   PLP               ; Restore caller widths.
```

### 82:C72C

Return to the elevator's presentation tail.

```asm
; Source    M   X   Instruction       Interpretation
82:C72C   8   8   RTL               ; The elevator entered this helper with M8 and X8.
```

### 82:806E

Expanded camera test used before every active phase.

```asm
; Source    M   X   Instruction       Interpretation
82:806E   8   8   REP #$20
82:8070  16   8   SEC
82:8071  16   8   LDA $05
82:8073  16   8   SBC $1E4D         ; Use the horizontal camera word.
82:8076  16   8   CLC
82:8077  16   8   ADC #$0040
82:807A  16   8   CMP #$0180        ; Require unsigned X minus camera X plus 64 below 384.
82:807D  16   8   BCS $82:808C      ; Carry set short-circuits the vertical check.
82:807F  16   8   SEC
82:8080  16   8   LDA $08
82:8082  16   8   SBC $1E50         ; Use the vertical camera word.
82:8085  16   8   CLC
82:8086  16   8   ADC #$0040
82:8089  16   8   CMP #$0160        ; Require unsigned Y minus camera Y plus 64 below 352.
82:808C  16   8   SEP #$20          ; Restore byte A without changing the carry returned to $87:AE02.
82:808E   8   8   RTL
```

### 84:8014

Resolve the elevator's stage-local command after the shared absolute-offset clear.

```asm
; Source    M   X   Instruction       Interpretation
84:8014   8   8   XBA
84:8015   8   8   LDA #$00
84:8017   8   8   XBA
84:8018   8   8   ASL A             ; Double the command byte. Command zero supplies zero with carry clear.
84:8019   8   8   TAY
84:801A   8   8   PHD
84:801B   8   8   PHB
84:801C   8   8   LDA #$84
84:801E   8   8   PHA
84:801F   8   8   PLB               ; Install bank $84 as DBR, saving the old register.
84:8020   8   8   PEA $0000
84:8023   8   8   PLD               ; Use a zero direct page while resolving the map command.
84:8024   8   8   TYA
84:8025   8   8   LDX $1F7A         ; For stage $07 the directory offset byte is $A7 at $84:B8A9.
84:8028   8   8   ADC $B8A2,X       ; Add the doubled command to the stage offset.
84:802B   8   8   TAX
84:802C   8   8   LDA $B8A2,X       ; Read the low byte of the word at $84:B949.
84:802F   8   8   STA $20
84:8031   8   8   LDA $B8A3,X
84:8034   8   8   STA $21           ; The completed pointer in $20..$21 addresses $84:C866.
```

### 80:D267

Select the restricted actor sweep when $1F15 is nonzero.

```asm
; Source    M   X   Instruction       Interpretation
80:D267   8   8   LDX $1F15         ; Inspect the actor scheduling flag.
80:D26A   8   8   BEQ $80:D271      ; Zero takes the ordinary sweep.
80:D26C   8   8   JSR $D51D         ; The restricted sweep does not advance a positive slot.
80:D26F   8   8   BRA $80:D274      ; Skip the ordinary sweep.
```

### 80:D271

Normal scheduler call.

```asm
; Source    M   X   Instruction       Interpretation
80:D271   8   8   JSR $D500         ; Process the regular actor bank.
```

### 80:D530

Restricted positive records can still receive a presentation pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D530   8   8   LDA $0E           ; Check the previous presentation flag.
80:D532   8   8   BPL $80:D538      ; Skip the call when bit seven is clear.
80:D534   8   8   JSL $82808F       ; Only the presentation helper runs here.
80:D538   8   8   REP #$21
80:D53A  16   8   TDC
80:D53B  16   8   ADC #$0040        ; Advance by one regular slot.
80:D53E  16   8   CMP #$1228
80:D541  16   8   BCC $80:D522
80:D543  16   8   SEP #$30
80:D545   8   8   RTS
```

### 80:801B

Default data bank on startup.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86          ; Load the bank for ordinary absolute data reads.
80:801D   8   8   PHA
80:801E   8   8   PLB               ; DBR becomes $86. The elevator's world-data reads rely on this bank.
```

## Sources

- `XSharp.Objects.X1/Module.cs`
- `XSharp.Objects.X1/BoomerKuwangerElevator.cs`
- `XSharp.Tests/X1SavedPlacementTests.cs`
- `XSharp.Tests/X1ObjectAliasTests.cs`
- `docs/objects/README.md`
- `docs/objects/x1-moving-support-source.json`
- `docs/physics-moving-support.md`
- `XSharp.LevelSandbox/Assets/Levels/X1/07.xlevel`
- `docs/parity/native-code/x1/x1-camera-scroll.md`
- `docs/parity/native-code/x1/x1-service-848000.md`
- `docs/parity/native-code/x1/x1-service-84a333.md`

## Open questions

- The module's HasRider checks a live, non-dying player with nonnegative vertical velocity, moving hitbox overlap and a one-pixel bottom tolerance. The native helper instead gates on $0BCF low bits and fixed integer windows. Its accepted Y range is 78 values wide. Engine-wide collision ordering and upstream player flags need a trace to determine which boundary cases are reachable.
- Managed OnThink follows the delay and speed bands, but on the zero-speed call it assigns DestinationY immediately. With the default integer destination this discards any Y fraction and snaps one eligible call earlier than $87:AEBD. The managed arrival request still waits until the following call. Compare calls +1326 through +1328 with a nonzero starting fraction and a supported player.
- The reviewed managed OnThink has no explicit equivalents of the native expanded camera gate, command-zero map update, focus and bound changes or two shake calls. Other engine services may supply parts of these behaviors. No whole-engine absence is inferred.
- TryImport accepts a single stage-seven idle (0,0) or settled (4,1) record with primary two, matching placement and endpoint, zero velocity and no rider. It restores fractions. Saved-placement tests do not establish running ascent parity. The source comment about release on settlement is not a local native release condition. Contact continues to be recomputed in phase four.
- The packaged row and three matching support source spans establish static provenance. They do not prove admission, runtime DBR under every caller, controller-only reachability, actual camera motion or rendered outcomes. No gameplay or engine execution was performed.

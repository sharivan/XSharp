# X1 — Metall C-15 chase gate and aimed shot

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. ID $2E maps to Metall C-15 in both the local catalog and the X1 branch of BaseEngine. The ROM gives pursuit priority when the vertical separation, two forward terrain samples and facing test all pass. Otherwise the hidden timer counts down toward a strict rectangular shooting gate. The chase and shooting paths use separate animation-driven substates. A single shot attempt allocates from the $1428 bank and selects a quantized direction. The projectile moves immediately on its own first dispatch. The 20 type 3 source records below all use ID 46, subtype 0 and match 0. Each tuple lists decimal source index, X, Y and flags. Stage numbers are hexadecimal. Stage 03 has (61, 3003, 922, 4), (67, 3310, 954, 0), (76, 3760, 954, 0), (95, 4373, 987, 4), (98, 4501, 1097, 0), (117, 5273, 1194, 4), (120, 5488, 1162, 4). Stage 04 has (27, 3244, 570, 4), (29, 3363, 570, 4). Stage 05 has (74, 3913, 90, 4), (78, 4091, 90, 4), (79, 4143, 186, 4), (82, 4248, 186, 4). Stage 09 has (97, 4656, 395, 4), (98, 4730, 363, 4), (100, 4940, 411, 4), (102, 4970, 395, 4), (104, 5004, 379, 4), (106, 5172, 443, 4), (111, 5342, 427, 4).

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Enemy D=$0E68 + $40 * i, 0 <= i < 15 | +$01 | 1 | Even main state. Zero initializes, two hides, four chases and six shoots. | `83:C38B`, `83:C407`, `83:C43A`, `83:C4AC`, `83:C552` |
| Enemy D=$0E68 + $40 * i, 0 <= i < 15 | +$02 | 1 | One-time latch while hidden, even byte offset in chase and shot states. | `83:C3EE`, `83:C3F2`, `83:C445`, `83:C4B5`, `83:C4D8`, `83:C554` |
| Enemy D=$0E68 + $40 * i, 0 <= i < 15 | +$05 | 2 | Integer actor X used for firing distance, facing and muzzle offset. | `83:C414`, `84:ACA8`, `83:C537` |
| Enemy D=$0E68 + $40 * i, 0 <= i < 15 | +$08 | 2 | Integer actor Y for both strict vertical gates and the child origin. | `83:C425`, `83:C55D`, `83:C540` |
| Enemy D=$0E68 + $40 * i, 0 <= i < 15 | +$0F | 1 | Bit 7 gates animation transitions. The low nibble indexes descriptor bytes. | `83:C392`, `83:C394`, `83:C464`, `83:C4A6`, `83:C4D2`, `83:C54C` |
| Enemy D=$0E68 + $40 * i, 0 <= i < 15 | +$11 | 1 | Bit 6 indicates the rightward branch when set. Bits 1 through 3 are restored from +$33 each dispatch. | `83:C389`, `83:C3BB`, `84:ACB0`, `83:C473`, `83:C4E5`, `83:C59E` |
| Enemy D=$0E68 + $40 * i, 0 <= i < 15 | +$1A | 2 | Signed chase VX in units of 1/256 pixel, either +448 or -448. | `83:C481` |
| Enemy D=$0E68 + $40 * i, 0 <= i < 15 | +$20 | 2 | Descriptor pointer relative to DB=$86. The computed byte offset is 0 through 15. The set of actual animation flag values was not enumerated. | `83:C398`, `83:C39B` |
| Enemy D=$0E68 + $40 * i, 0 <= i < 15 | +$26 | 2 | Two separate bytes of contact damage and health, each initialized to two. | `83:C3DB`, `83:C3DF` |
| Enemy D=$0E68 + $40 * i, 0 <= i < 15 | +$28 | 1 | Combat selector. Hidden preparation writes zero and both opening states write three. | `83:C3FA`, `83:C45E`, `83:C4CC` |
| Enemy D=$0E68 + $40 * i, 0 <= i < 15 | +$29 | 2 | Signed pixel displacements of the two terrain samples. X is -11 or +11. Y changes from zero to +11. | `83:C57A`, `83:C57C`, `83:C588` |
| Enemy D=$0E68 + $40 * i, 0 <= i < 15 | +$33 | 1 | Saved flag mask $0E for the next entry. | `83:C387`, `83:C3D7` |
| Enemy D=$0E68 + $40 * i, 0 <= i < 15 | +$34 | 1 | Eligible hidden-visit countdown. Initialized and reloaded after shooting at 120, then held at one when out of range. | `83:C3EB`, `83:C40C`, `83:C410`, `83:C558` |
| Low WRAM | $0BB9 | 1 | Player facing at player D=$0BA8 plus $11. Equal bit 6 permits the chase if terrain tests pass. | `83:C5A0`, `83:C5A3` |
| Projectile D=$1428 + $40 * i, 0 <= i < 8 | +$00 | 2 | A zero leading word admits the slot. Claim writes the low byte and first child dispatch increments its own phase byte. | `82:835D`, `83:C50F`, `83:A605`, `83:A609` |
| Projectile D=$1428 + $40 * i, 0 <= i < 8 | +$05 | 2 | Integer muzzle X displaced by three pixels in the facing direction. | `83:C539` |
| Projectile D=$1428 + $40 * i, 0 <= i < 8 | +$08 | 2 | Integer muzzle Y one pixel below the actor origin. | `83:C542` |
| Projectile D=$1428 + $40 * i, 0 <= i < 8 | +$0A | 2 | ID $10 and direction byte, either 6..10 or 22..26. The shot dispatcher uses the ID, and the velocity lookup uses the second byte. | `83:C514`, `83:C522`, `80:D4F9`, `83:A60F` |
| Projectile D=$1428 + $40 * i, 0 <= i < 8 | +$1A | 4 | Signed VX and upward VY in units of 1/256 pixel. No normalization is performed by the child. | `83:A619`, `83:A61E`, `83:A637` |
| Projectile D=$1428 + $40 * i, 0 <= i < 8 | +$37 | 1 | Lifetime set to 128, decremented on the first successful movement and visibility check. | `83:A635`, `83:A649` |
| DB:$EE37 + 4 * direction, DB=$86 | +$00 | 4 | One velocity pair per direction, little-endian words. Codes 6..10 select (457,228), (496,124), (512,0), (496,-124), (457,-228). Codes 22..26 negate both components of those five pairs in order. | `83:A616`, `83:A61B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F94F` | `AD FA` | `80` | `80:FAAD` | `80:D55A` | Enemy ID $2E indexes the program-bank directory at $F8F3 using byte offset $5C. |
| `80:FAAE` | `87 C3 83` | encoded | `83:C387` | `80:FAAD` | Three-byte JSL operand linking the enemy bridge to the Metall body. |
| `83:C3C7` | `CF C3` | `83` | `83:C3CF` | `83:C38D` | Bank $83 table at 83C3C7, byte offset 0 of 8 bytes. Selects the initialize path. |
| `83:C3C9` | `EE C3` | `83` | `83:C3EE` | `83:C38D` | Bank $83 table at 83C3C7, byte offset 2 of 8 bytes. Selects the hidden path. |
| `83:C3CB` | `41 C4` | `83` | `83:C441` | `83:C38D` | Bank $83 table at 83C3C7, byte offset 4 of 8 bytes. Selects the chase path. |
| `83:C3CD` | `B1 C4` | `83` | `83:C4B1` | `83:C38D` | Bank $83 table at 83C3C7, byte offset 6 of 8 bytes. Selects the shoot path. |
| `83:C44A` | `52 C4` | `83` | `83:C452` | `83:C447` | Bank $83 table at 83C44A, byte offset 0 of 8 bytes. Selects the open for chase path. |
| `83:C44C` | `60 C4` | `83` | `83:C460` | `83:C447` | Bank $83 table at 83C44A, byte offset 2 of 8 bytes. Selects the wait for opening path. |
| `83:C44E` | `73 C4` | `83` | `83:C473` | `83:C447` | Bank $83 table at 83C44A, byte offset 4 of 8 bytes. Selects the check and move path. |
| `83:C450` | `A2 C4` | `83` | `83:C4A2` | `83:C447` | Bank $83 table at 83C44A, byte offset 6 of 8 bytes. Selects the finish chase path. |
| `83:C4BA` | `C0 C4` | `83` | `83:C4C0` | `83:C4B7` | Bank $83 table at 83C4BA, byte offset 0 of 6 bytes. Selects the open for shot path. |
| `83:C4BC` | `CE C4` | `83` | `83:C4CE` | `83:C4B7` | Bank $83 table at 83C4BA, byte offset 2 of 6 bytes. Selects the wait and attempt shot path. |
| `83:C4BE` | `48 C5` | `83` | `83:C548` | `83:C4B7` | Bank $83 table at 83C4BA, byte offset 4 of 6 bytes. Selects the finish shooting path. |
| `83:C3D0` | `7D 82 82` | encoded | `82:827D` | `83:C3CF` | Shared enemy initialization selects state two. |
| `83:C3FD` | `9B AC 84` | encoded | `84:AC9B` | `83:C3FC` | Facing refresh during hiding. |
| `83:C401` | `5B C5` | `83` | `83:C55B` | `83:C400` | Hidden pursuit gate. |
| `83:C486` | `5B C5` | `83` | `83:C55B` | `83:C485` | Active chase continuation uses the identical gate. |
| `83:C57F` | `A0 90 84` | encoded | `84:90A0` | `83:C57E` | Forward sample at origin height. |
| `83:C58B` | `A0 90 84` | encoded | `84:90A0` | `83:C58A` | Lower supporting sample. |
| `83:C4E1` | `7C A0 84` | encoded | `84:A07C` | `83:C4E0` | Compute the aim index from the two integer origins. |
| `83:C50A` | `58 83 82` | encoded | `82:8358` | `83:C509` | Ask for a free child slot in the $1428 bank. |
| `80:F7B3` | `44 F8` | `80` | `80:F844` | `80:D4FD` | Child ID $10 uses the $F793 table at byte offset $20. |
| `80:F845` | `05 A6 83` | encoded | `83:A605` | `80:F844` | Child bridge resolves the projectile controller. |
| `83:A638` | `0A 82 82` | encoded | `82:820A` | `83:A637` | Integrate signed horizontal and vertical velocity. |
| `83:A64F` | `A3 83 82` | encoded | `82:83A3` | `83:A64E` | Projectiles use their own release tail. |
| `83:C399` | `23 CF` | `86` | `86:CF23` | `83:C398` | Immediate descriptor base. Add the nibble in A before storing the DB-relative pointer at +$20. |
| `84:A104` | `5A BB` | `86` | `86:BB5A` | `84:A103` | Aim table base in DB=$86. Index is one of eight group offsets plus zero to four. |
| `83:A617` | `37 EE` | `86` | `86:EE37` | `83:A616` | Horizontal velocity column of the 4-byte record in DB=$86. |
| `83:A61C` | `39 EE` | `86` | `86:EE39` | `83:A61B` | Upward velocity column of the same record, two bytes after VX. |
| `83:A621` | `AF C2` | `86` | `86:C2AF` | `83:A620` | Immediate projectile descriptor stored into +$20 in DB=$86. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:801B

Establish the data-bank convention.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86          ; Load the literal $86 with byte A.
80:801D   8   8   PHA
80:801E   8   8   PLB               ; PLB consumes the pushed byte. The absolute indexed data reads below use this bank convention.
```

### 80:D500

The normal enemy pass binds a record as direct page.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68        ; Begin at $0E68.
80:D505  16   8   TCD               ; Make the selected enemy record the current direct page.
80:D506  16   8   SEP #$30          ; Force byte A and indexes for each visit.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Skip an inactive leading byte.
80:D50C   8   8   JSR $D546         ; The normal dispatch saves previous coordinates before entering the ID lookup.
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; Advance by $40 bytes regardless of the called state.
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505      ; Stop below the exclusive $1228 limit. This gives 15 records.
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D550

Use the enemy ID as a word-table index.

```asm
; Source    M   X   Instruction       Interpretation
80:D550   8   8   SEP #$20          ; Select byte A. X is already a byte in the normal loop.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear the high activity bit on the selected record.
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A             ; Double ID $2E to byte offset $5C.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Read $80:F94F in the program bank, reaching the $80:FAAD bridge.
```

### 80:FAAD

Bridge from the bank $80 enemy table to the body.

```asm
; Source    M   X   Instruction       Interpretation
80:FAAD   8   8   JSL $83C387       ; JSL uses the full bank $83 destination while retaining the current D.
80:FAB1   8   8   RTS               ; After the selected long return, RTS goes back to the enemy pass. No operand depends on the returned register widths.
```

### 83:C387

Run a state, select the contact descriptor and handle combat results.

```asm
; Source    M   X   Instruction       Interpretation
83:C387   8   8   LDA $33
83:C389   8   8   TSB $11           ; Restore saved flag bits with OR semantics before dispatch.
83:C38B   8   8   LDX $01
83:C38D   8   8   JSR ($C3C7,X)     ; The four-word table starts at $C3C7. +$01 is already an even byte offset.
83:C390   8   8   REP #$20
83:C392  16   8   LDA $0F
83:C394  16   8   AND #$000F        ; Keep only the low nibble of the current animation flags.
83:C397  16   8   CLC
83:C398  16   8   ADC #$CF23        ; Add that nibble as a byte offset to DB:$CF23. There is no multiply here.
83:C39B  16   8   STA $20           ; Store the computed two-byte descriptor pointer.
83:C39D  16   8   SEP #$20
83:C39F   8   8   JSL $849B03       ; Run player contact with the current shape.
83:C3A3   8   8   JSL $849B43       ; Run the shared weapon check. Its return flags select the three branches below.
83:C3A7   8   8   BEQ $83:C3BD      ; Z set skips both defeat and flag clearing.
83:C3A9   8   8   BPL $83:C3B9      ; A nonzero, nonnegative result clears mask $0E at +$11.
83:C3AB   8   8   JSL $84A4AB       ; A negative result calls the effect service.
83:C3AF   8   8   LDA #$01
83:C3B1   8   8   JSL $84A37F       ; Pass argument one to the second service before release.
83:C3B5   8   8   JML $828387       ; Tail release is also used by the lifetime rejection path.
```

### 83:C3B9

Apply transient flag changes and test camera lifetime.

```asm
; Source    M   X   Instruction       Interpretation
83:C3B9   8   8   LDA #$0E
83:C3BB   8   8   TRB $11           ; Clear only bits 1 through 3. The next entry uses the saved copy in +$33.
83:C3BD   8   8   JSL $82806E       ; Test the wider camera-relative lifetime window.
83:C3C1   8   8   BCS $83:C3B5      ; Set carry joins the release tail without running the two defeat calls.
83:C3C3   8   8   JML $8280B4       ; A retained actor tail-calls the visibility service.
```

### 83:C3CF

Initialize health, contact damage, hidden selector and timer.

```asm
; Source    M   X   Instruction       Interpretation
83:C3CF   8   8   JSL $82827D       ; The common initializer sets main state $02 and default +$28=$03.
83:C3D3   8   8   LDA $11
83:C3D5   8   8   AND #$0E
83:C3D7   8   8   STA $33           ; Preserve original flag mask $0E for the next body entry.
83:C3D9   8   8   LDA #$02
83:C3DB   8   8   STA $27           ; Health starts at two.
83:C3DD   8   8   LDA #$02
83:C3DF   8   8   STA $26           ; Contact damage is two.
83:C3E1   8   8   STZ $2F           ; Clear actor byte +$2F.
83:C3E3   8   8   LDA #$00
83:C3E5   8   8   JSL $848F07       ; Request selector zero.
83:C3E9   8   8   LDA #$78
83:C3EB   8   8   STA $34           ; Begin with 120 wait ticks. No proximity check runs in this initializer.
83:C3ED   8   8   RTS
```

### 83:C3EE

Hidden state gives pursuit precedence over the shot countdown.

```asm
; Source    M   X   Instruction       Interpretation
83:C3EE   8   8   LDA $02
83:C3F0   8   8   BNE $83:C3FC      ; Skip one-time preparation when the hidden latch is nonzero.
83:C3F2   8   8   INC $02           ; The hidden latch becomes one. It is not a table offset in this state.
83:C3F4   8   8   LDA #$00
83:C3F6   8   8   JSL $848F07       ; Select the hidden animation.
83:C3FA   8   8   STZ $28           ; Set combat selector zero during hiding.
83:C3FC   8   8   JSL $84AC9B       ; Refresh facing toward the player before the two probes.
83:C400   8   8   JSR $C55B         ; The local test returns zero only for qualifying terrain and matching facing.
83:C403   8   8   BNE $83:C40C      ; A failed pursuit test reaches the only decrement of +$34.
83:C405   8   8   LDA #$04
83:C407   8   8   STA $01           ; On success request main state four immediately.
83:C409   8   8   STZ $02           ; Reset its substate. The timer remains untouched.
83:C40B   8   8   RTS
```

### 83:C40C

Count eligible hidden visits, then test the firing rectangle.

```asm
; Source    M   X   Instruction       Interpretation
83:C40C   8   8   DEC $34
83:C40E   8   8   BNE $83:C43E      ; If the count remains nonzero, skip the range gates.
83:C410   8   8   INC $34           ; Restore an expired count to one so an unsuccessful range test retries on the next eligible visit.
83:C412   8   8   REP #$20
83:C414  16   8   LDA $05
83:C416  16   8   SEC
83:C417  16   8   SBC $0BAD         ; Subtract integer player X. A borrow triggers word negation.
83:C41A  16   8   BCS $83:C420      ; Use carry to obtain ordinary unsigned coordinate distance.
83:C41C  16   8   EOR #$FFFF
83:C41F  16   8   INC A
83:C420  16   8   CMP #$0050
83:C423  16   8   BCS $83:C43E      ; Reject X separation 80 or above.
83:C425  16   8   LDA $08
83:C427  16   8   SEC
83:C428  16   8   SBC $0BB0
83:C42B  16   8   BCS $83:C431      ; Apply the same magnitude rule to Y.
83:C42D  16   8   EOR #$FFFF
83:C430  16   8   INC A
83:C431  16   8   CMP #$0020
83:C434  16   8   BCS $83:C43E      ; Reject Y separation 32 or above.
83:C436  16   8   SEP #$20
83:C438   8   8   LDA #$06
83:C43A   8   8   STA $01           ; Select the firing path only after both strict tests pass.
83:C43C   8   8   STZ $02           ; Reset the firing substate.
83:C43E   8   8   SEP #$20          ; All exits normalize A to a byte.
83:C440   8   8   RTS
```

### 83:C441

Refresh facing and select one of four chase substates.

```asm
; Source    M   X   Instruction       Interpretation
83:C441   8   8   JSL $84AC9B       ; Run the facing helper even during opening and closing.
83:C445   8   8   LDX $02
83:C447   8   8   JMP ($C44A,X)     ; The chase table has words for offsets zero, two, four and six.
```

### 83:C452

Start opening and immediately advance the chase animation.

```asm
; Source    M   X   Instruction       Interpretation
83:C452   8   8   LDA #$02
83:C454   8   8   STA $02           ; Next visit enters the shared advance path at $C460.
83:C456   8   8   LDA #$01
83:C458   8   8   JSL $848F07       ; Request selector one.
83:C45C   8   8   LDA #$03
83:C45E   8   8   STA $28           ; Use combat selector three while exposed.
83:C460   8   8   JSL $848EEA       ; The initializer falls through here on this visit.
83:C464   8   8   LDA $0F
83:C466   8   8   BPL $83:C472      ; Wait for bit 7 of +$0F.
83:C468   8   8   LDA #$04
83:C46A   8   8   STA $02           ; Select active chase for the next visit.
83:C46C   8   8   LDA #$02
83:C46E   8   8   JSL $848F07       ; Request selector two.
83:C472   8   8   RTS
```

### 83:C473

Compute chase velocity and recheck the gates before moving.

```asm
; Source    M   X   Instruction       Interpretation
83:C473   8   8   LDA $11
83:C475   8   8   ASL A
83:C476   8   8   ASL A             ; The second byte shift puts facing bit 6 into carry.
83:C477   8   8   REP #$20
83:C479  16   8   LDA #$01C0
83:C47C  16   8   BCS $83:C481      ; Keep +448 when facing right, otherwise use -448.
83:C47E  16   8   LDA #$FE40
83:C481  16   8   STA $1A           ; Write signed VX, 1.75 pixels per active movement.
83:C483  16   8   SEP #$20
83:C485   8   8   JSR $C55B         ; Test current height, forward terrain and player orientation again.
83:C488   8   8   BEQ $83:C495      ; A zero result admits integration.
83:C48A   8   8   LDA #$03
83:C48C   8   8   JSL $848F07       ; Otherwise request closing selector three without moving.
83:C490   8   8   LDA #$06
83:C492   8   8   STA $02           ; Substate six waits for closing completion.
83:C494   8   8   RTS
```

### 83:C495

Integrate chase movement only after the gates pass.

```asm
; Source    M   X   Instruction       Interpretation
83:C495   8   8   JSL $82823E       ; Add signed VX to fractional and integer X.
83:C499   8   8   JSL $848EEA       ; Advance animation before resolving terrain.
83:C49D   8   8   JSL $8491BE       ; Call the common terrain solver with the descriptor already installed on entry.
83:C4A1   8   8   RTS
```

### 83:C4A2

Finish the chase without reloading the shooting clock.

```asm
; Source    M   X   Instruction       Interpretation
83:C4A2   8   8   JSL $848EEA       ; Advance the closing animation.
83:C4A6   8   8   LDA $0F
83:C4A8   8   8   BPL $83:C4B0      ; Remain here while bit 7 is clear.
83:C4AA   8   8   LDA #$02
83:C4AC   8   8   STA $01           ; Return to hidden state two.
83:C4AE   8   8   STZ $02           ; Reset the hidden latch. No write to +$34 occurs here.
83:C4B0   8   8   RTS
```

### 83:C4B1

Refresh facing and select one of three firing substates.

```asm
; Source    M   X   Instruction       Interpretation
83:C4B1   8   8   JSL $84AC9B       ; Face the current player before resolving aim.
83:C4B5   8   8   LDX $02
83:C4B7   8   8   JMP ($C4BA,X)     ; The firing table accepts observed offsets zero, two and four.
```

### 83:C4C0

Open for firing and obtain the aim code on the animation event.

```asm
; Source    M   X   Instruction       Interpretation
83:C4C0   8   8   LDA #$02
83:C4C2   8   8   STA $02           ; Store substate two before requesting selector one.
83:C4C4   8   8   LDA #$01
83:C4C6   8   8   JSL $848F07       ; Select the same opening as chase.
83:C4CA   8   8   LDA #$03
83:C4CC   8   8   STA $28           ; Set combat selector three.
83:C4CE   8   8   JSL $848EEA       ; Advance even on the initialization visit.
83:C4D2   8   8   LDA $0F
83:C4D4   8   8   BPL $83:C547      ; Return while bit 7 is clear. No allocation has occurred yet.
83:C4D6   8   8   LDA #$04
83:C4D8   8   8   STA $02           ; Commit to substate four before attempting to allocate. Failure cannot repeat this release automatically.
83:C4DA   8   8   LDA #$03
83:C4DC   8   8   JSL $848F07       ; Start the closing animation before the shot attempt.
83:C4E0   8   8   JSL $84A07C       ; Obtain a direction code from integer actor and player coordinates.
83:C4E4   8   8   TAY
83:C4E5   8   8   LDA $11
83:C4E7   8   8   BIT #$40
83:C4E9   8   8   BNE $83:C4FB      ; Bit 6 set selects the rightward interval.
83:C4EB   8   8   CPY #$1B
83:C4ED   8   8   BCC $83:C4F3      ; For left, keep values below 27 for the lower-bound check.
83:C4EF   8   8   LDY #$1A          ; Clamp larger values to 26.
83:C4F1   8   8   BRA $83:C509
```

### 83:C4F3

Apply the lower bound for a leftward shot.

```asm
; Source    M   X   Instruction       Interpretation
83:C4F3   8   8   CPY #$16
83:C4F5   8   8   BCS $83:C509      ; Keep codes 22 through 26.
83:C4F7   8   8   LDY #$16          ; Raise smaller values to 22.
83:C4F9   8   8   BRA $83:C509
```

### 83:C4FB

Apply the rightward upper bound.

```asm
; Source    M   X   Instruction       Interpretation
83:C4FB   8   8   CPY #$0B
83:C4FD   8   8   BCC $83:C503      ; Values below 11 still need a lower bound.
83:C4FF   8   8   LDY #$0A          ; Clamp larger values to ten.
83:C501   8   8   BRA $83:C509
```

### 83:C503

Finish rightward clamping and attempt a single allocation.

```asm
; Source    M   X   Instruction       Interpretation
83:C503   8   8   CPY #$06
83:C505   8   8   BCS $83:C509      ; Keep codes six through ten.
83:C507   8   8   LDY #$06          ; Clamp smaller values to six.
83:C509   8   8   JSL $828358       ; Both arcs join the same eight-slot allocator. The saved code in byte Y remains available after it widens the indexes.
```

### 83:C50D

Populate the selected child record, or skip all writes on exhaustion.

```asm
; Source    M   X   Instruction       Interpretation
83:C50D   8  16   BNE $83:C545      ; The allocator returns M=8 and X=16. Z clear jumps to width normalization.
83:C50F   8  16   INC $0000,X       ; Claim the low byte of the free leading word. The adjacent phase byte stays zero.
83:C512   8  16   LDA #$10
83:C514   8  16   STA $000A,X       ; Set projectile ID $10 in this separate bank.
83:C517   8  16   LDA $18
83:C519   8  16   STA $0018,X       ; Copy actor +$18.
83:C51C   8  16   LDA $16
83:C51E   8  16   STA $0016,X       ; Copy actor +$16.
83:C521   8  16   TYA
83:C522   8  16   STA $000B,X       ; Write the clamped direction byte to child +$0B.
83:C525   8  16   LDA $11
83:C527   8  16   STA $0011,X       ; Copy current flags to the projectile.
83:C52A   8  16   ASL A
83:C52B   8  16   ASL A             ; Shift the copied facing bit into carry.
83:C52C   8  16   REP #$20
83:C52E  16  16   LDA #$0003
83:C531  16  16   BCS $83:C536      ; Set carry retains +3. Clear carry selects -3.
83:C533  16  16   LDA #$FFFD
83:C536  16  16   CLC
83:C537  16  16   ADC $05
83:C539  16  16   STA $0005,X       ; Write integer actor X plus the signed muzzle offset.
83:C53C  16  16   LDA #$0001
83:C53F  16  16   CLC
83:C540  16  16   ADC $08
83:C542  16  16   STA $0008,X       ; Write integer actor Y plus one. Neither fractional coordinate nor an owner pointer is assigned here.
83:C545  16  16   SEP #$30          ; Normalize byte widths on success or failure.
83:C547   8   8   RTS
```

### 83:C548

Finish the shot cycle independently of allocation success.

```asm
; Source    M   X   Instruction       Interpretation
83:C548   8   8   JSL $848EEA       ; Advance the closing animation.
83:C54C   8   8   LDA $0F
83:C54E   8   8   BPL $83:C55A      ; Wait for bit 7.
83:C550   8   8   LDA #$02
83:C552   8   8   STA $01           ; Return to hidden state and clear its latch.
83:C554   8   8   STZ $02
83:C556   8   8   LDA #$78
83:C558   8   8   STA $34           ; Reload the full 120-count gate. The chase exit does not do this.
83:C55A   8   8   RTS
```

### 83:C55B

Require a nearby player, a clear forward cell, support below and equal facing.

```asm
; Source    M   X   Instruction       Interpretation
83:C55B   8   8   REP #$20
83:C55D  16   8   LDA $08
83:C55F  16   8   SEC
83:C560  16   8   SBC $0BB0         ; Compare integer Y coordinates.
83:C563  16   8   BCS $83:C569      ; Use the subtraction carry to form the unsigned magnitude.
83:C565  16   8   EOR #$FFFF
83:C568  16   8   INC A
83:C569  16   8   CMP #$0030
83:C56C  16   8   BCS $83:C5A6      ; Reject vertical separation at least 48. This test has no horizontal player distance limit.
83:C56E  16   8   SEP #$20
83:C570   8   8   LDA $11
83:C572   8   8   ASL A
83:C573   8   8   ASL A
83:C574   8   8   LDA #$0B
83:C576   8   8   BCS $83:C57A      ; Facing bit 6 selects +11 or -11 pixels.
83:C578   8   8   LDA #$F5
83:C57A   8   8   STA $29           ; Keep this X displacement for both samples.
83:C57C   8   8   STZ $2A           ; Start at the actor Y coordinate.
83:C57E   8   8   JSL $8490A0       ; Read a terrain code. The comparisons here use the byte without an AND #$3F.
83:C582   8   8   CMP #$34
83:C584   8   8   BCS $83:C5A6      ; A first sample at least $34 blocks movement.
83:C586   8   8   LDA #$0B
83:C588   8   8   STA $2A           ; Move the second point eleven pixels lower.
83:C58A   8   8   JSL $8490A0       ; Read the lower terrain code.
83:C58E   8   8   CMP #$34
83:C590   8   8   BCS $83:C59E      ; Accept codes $34 and above as support.
83:C592   8   8   CMP #$13
83:C594   8   8   BEQ $83:C59E      ; Also accept $13.
83:C596   8   8   CMP #$0D
83:C598   8   8   BCS $83:C5A6      ; Reject the other codes from $0D through $33.
83:C59A   8   8   CMP #$01
83:C59C   8   8   BCC $83:C5A6      ; Reject zero. The remaining accepted interval is $01 through $0C.
83:C59E   8   8   LDA $11
83:C5A0   8   8   EOR $0BB9         ; XOR actor flags with the player flags.
83:C5A3   8   8   AND #$40          ; Return zero for matching bit 6 and $40 otherwise. Both callers test Z.
83:C5A5   8   8   RTS
```

### 83:C5A6

Return a nonzero failure for a rejected terrain or height test.

```asm
; Source    M   X   Instruction       Interpretation
83:C5A6   8   8   SEP #$20          ; Narrow A even if the rejection came from a word height comparison.
83:C5A8   8   8   LDA #$01          ; Return one, distinct from the orientation failure $40.
83:C5AA   8   8   RTS
```

### 84:AC9B

Convert unsigned player-versus-actor X order to facing bit 6.

```asm
; Source    M   X   Instruction       Interpretation
84:AC9B   8   8   PHP               ; Preserve entry widths.
84:AC9C   8   8   SEP #$20
84:AC9E   8   8   LDA #$40
84:ACA0   8   8   TRB $11           ; Clear the old facing bit.
84:ACA2   8   8   REP #$20
84:ACA4  16   8   LDA $0BAD
84:ACA7  16   8   SEC
84:ACA8  16   8   SBC $05           ; Subtract actor X from player X with carry set. Equal coordinates produce carry set.
84:ACAA  16   8   SEP #$20
84:ACAC   8   8   LDA #$00
84:ACAE   8   8   ROR A             ; Rotate the carry into bit 7 of a cleared byte, then shift it to bit 6.
84:ACAF   8   8   LSR A
84:ACB0   8   8   TSB $11           ; Merge the selected facing, preserving the other bits.
84:ACB2   8   8   PLP               ; Restore caller status.
```

### 84:ACB3

Return with the original byte widths.

```asm
; Source    M   X   Instruction       Interpretation
84:ACB3   8   8   RTL               ; Only the facing flag in the actor record was updated.
```

### 84:A07C

Build the aiming inputs from the actor origin, before applying muzzle offsets.

```asm
; Source    M   X   Instruction       Interpretation
84:A07C   8   8   PHP               ; Save the incoming status.
84:A07D   8   8   REP #$20
84:A07F  16   8   LDA $05
84:A081  16   8   STA $0000         ; Source X is the integer actor origin.
84:A084  16   8   LDA $08
84:A086  16   8   STA $0002         ; Source Y is also the actor origin.
84:A089  16   8   LDA $0BAD
84:A08C  16   8   STA $0004         ; Copy player integer X as target X.
84:A08F  16   8   LDA $0BB0
84:A092  16   8   STA $0006         ; Copy player integer Y as target Y.
84:A095  16   8   BRA $84:A09A      ; Skip the alternate entry and use the shared direction calculation.
```

### 84:A09A

Select a direction from a quadrant, a dominant axis and at most four increments.

```asm
; Source    M   X   Instruction       Interpretation
84:A09A  16   8   SEP #$10          ; Use byte indexes while keeping the accumulator wide.
84:A09C  16   8   PHD
84:A09D  16   8   LDA #$0000
84:A0A0  16   8   TCD               ; Set D to zero for the scratch coordinate words.
84:A0A1  16   8   LDX #$00
84:A0A3  16   8   LDA $04
84:A0A5  16   8   SEC
84:A0A6  16   8   SBC $00
84:A0A8  16   8   STA $08           ; Store target X minus source X.
84:A0AA  16   8   BPL $84:A0B8      ; A negative X delta adds $20 to the table index and is negated.
84:A0AC  16   8   EOR #$FFFF
84:A0AF  16   8   INC A
84:A0B0  16   8   STA $08
84:A0B2  16   8   TXA
84:A0B3  16   8   CLC
84:A0B4  16   8   ADC #$0020
84:A0B7  16   8   TAX
84:A0B8  16   8   LDA $02
84:A0BA  16   8   SEC
84:A0BB  16   8   SBC $06
84:A0BD  16   8   STA $0A           ; Store source Y minus target Y, so positive is upward.
84:A0BF  16   8   BPL $84:A0CD      ; A negative vertical delta adds $10 and is negated.
84:A0C1  16   8   EOR #$FFFF
84:A0C4  16   8   INC A
84:A0C5  16   8   STA $0A
84:A0C7  16   8   TXA
84:A0C8  16   8   CLC
84:A0C9  16   8   ADC #$0010
84:A0CC  16   8   TAX
84:A0CD  16   8   LDA $0A
84:A0CF  16   8   CMP $08
84:A0D1  16   8   BCS $84:A0E1      ; If absolute Y is smaller, exchange the magnitudes and add eight. Equal components keep the vertical group.
84:A0D3  16   8   PHA
84:A0D4  16   8   LDA $08
84:A0D6  16   8   STA $0A
84:A0D8  16   8   PLA
84:A0D9  16   8   STA $08
84:A0DB  16   8   TXA
84:A0DC  16   8   CLC
84:A0DD  16   8   ADC #$0008
84:A0E0  16   8   TAX
84:A0E1  16   8   LDA $08
84:A0E3  16   8   ASL A
84:A0E4  16   8   ASL A
84:A0E5  16   8   ASL A
84:A0E6  16   8   STA $08           ; Store eight times the smaller magnitude using word arithmetic.
84:A0E8  16   8   LDA $0A
84:A0EA  16   8   ASL A
84:A0EB  16   8   STA $0C           ; Store twice the larger component as the step.
84:A0ED  16   8   LDY #$04          ; At most four iterations.
84:A0EF  16   8   LDA $0A
84:A0F1  16   8   CMP $08
84:A0F3  16   8   BCS $84:A100      ; Finish when the odd multiple of the larger magnitude is at least eight times the smaller.
84:A0F5  16   8   LDA $0A
84:A0F7  16   8   CLC
84:A0F8  16   8   ADC $0C
84:A0FA  16   8   STA $0A           ; Advance to the next odd multiple.
84:A0FC  16   8   INX               ; Increment the within-group index.
84:A0FD  16   8   DEY
84:A0FE  16   8   BNE $84:A0EF      ; The eight possible base offsets are multiples of eight from zero through $38. Only offsets zero through four inside each group are selected.
84:A100  16   8   PLD               ; Restore actor D.
84:A101  16   8   SEP #$20
84:A103   8   8   LDA $BB5A,X       ; Load one code from DB:$BB5A plus the bounded index.
84:A106   8   8   PLP               ; Restore the caller widths. The shot path copies A into Y.
```

### 84:A107

Return a byte direction code.

```asm
; Source    M   X   Instruction       Interpretation
84:A107   8   8   RTL               ; The actor clamps this result before allocating.
```

### 82:8358

Find a free projectile record without changing the selected Y code.

```asm
; Source    M   X   Instruction       Interpretation
82:8358   8   8   REP #$30          ; Expand A and indexes.
82:835A  16  16   LDX #$1428        ; Start the eight-slot search at $1428.
82:835D  16  16   LDA $0000,X
82:8360  16  16   BEQ $82:833B      ; A zero leading word branches to the shared Z-set exit.
82:8362  16  16   TXA
82:8363  16  16   CLC
82:8364  16  16   ADC #$0040        ; Advance by $40 bytes.
82:8367  16  16   TAX
82:8368  16  16   CPX #$1628
82:836B  16  16   BCC $82:835D      ; Stop at $1628 exclusive.
82:836D  16  16   SEP #$20
82:836F   8  16   LDA #$01          ; A=1 with Z clear signals exhaustion. Return with byte A and word X.
82:8371   8  16   RTL
```

### 82:833B

Report an available record in X.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z. X stays wide and no record byte has yet changed.
82:833D   8  16   RTL
```

### 80:D4A3

The normal projectile pass scans the same bank.

```asm
; Source    M   X   Instruction       Interpretation
80:D4A3   8   8   REP #$20
80:D4A5  16   8   LDA #$1428        ; Start at the first allocator address.
80:D4A8  16   8   TCD
80:D4A9  16   8   SEP #$30          ; Byte registers select occupied slots.
80:D4AB   8   8   LDA $00
80:D4AD   8   8   BEQ $80:D4B2      ; Skip zero activity.
80:D4AF   8   8   JSR $D4E9         ; Call the projectile dispatcher.
80:D4B2   8   8   REP #$21
80:D4B4  16   8   TDC
80:D4B5  16   8   ADC #$0040        ; Match the $40-byte allocation stride.
80:D4B8  16   8   CMP #$1628
80:D4BB  16   8   BCC $80:D4A8      ; Stop before $1628.
80:D4BD  16   8   SEP #$30
80:D4BF   8   8   RTS
```

### 80:D4E9

Use the projectile ID in its own bank $80 word table.

```asm
; Source    M   X   Instruction       Interpretation
80:D4E9   8   8   REP #$20
80:D4EB  16   8   LDA $05
80:D4ED  16   8   STA $22           ; Store previous integer X.
80:D4EF  16   8   LDA $08
80:D4F1  16   8   STA $24           ; Store previous integer Y.
80:D4F3  16   8   SEP #$20
80:D4F5   8   8   LDA #$80
80:D4F7   8   8   TRB $0E           ; Clear activity bit 7.
80:D4F9   8   8   LDA $0A
80:D4FB   8   8   ASL A             ; Double projectile ID $10.
80:D4FC   8   8   TAX
80:D4FD   8   8   JMP ($F793,X)     ; Entry at $80:F793+$20 points to $80:F844. The parent uses a different directory.
```

### 80:F844

Enter the child through its own long-call bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F844   8   8   JSL $83A605       ; Reach $83:A605 with the child as direct page.
80:F848   8   8   RTS               ; Return to the projectile loop after the long return.
```

### 83:A605

Load the selected velocity once and move on the first child visit.

```asm
; Source    M   X   Instruction       Interpretation
83:A605   8   8   LDA $01
83:A607   8   8   BNE $83:A637      ; A nonzero child phase bypasses all initialization.
83:A609   8   8   INC $01           ; Set phase one on first dispatch.
83:A60B   8   8   LDA #$01
83:A60D   8   8   STA $28           ; Set combat selector one.
83:A60F   8   8   LDA $0B
83:A611   8   8   ASL A
83:A612   8   8   ASL A             ; Multiply the direction code by four with two byte shifts.
83:A613   8   8   TAX
83:A614   8   8   REP #$20
83:A616  16   8   LDA $EE37,X       ; Load signed horizontal velocity from DB:$EE37 plus the byte offset.
83:A619  16   8   STA $1A
83:A61B  16   8   LDA $EE39,X       ; Load signed upward velocity two bytes later.
83:A61E  16   8   STA $1C
83:A620  16   8   LDA #$C2AF
83:A623  16   8   STA $20           ; Set descriptor $C2AF, center (0,0) and half extents (3,3) in DB=$86.
83:A625  16   8   SEP #$20
83:A627   8   8   LDA #$01
83:A629   8   8   STA $27           ; Initialize health and damage to one.
83:A62B   8   8   STA $26
83:A62D   8   8   LDA #$04
83:A62F   8   8   JSL $848F07       ; Request selector four.
83:A633   8   8   LDA #$80
83:A635   8   8   STA $37           ; Initialize a 128-visit lifetime.
83:A637   8   8   JSL $82820A       ; Integrate both signed velocities immediately. The common helper adds VX and subtracts upward VY.
83:A63B   8   8   JSL $849B03       ; Check player contact at the new position.
83:A63F   8   8   BNE $83:A64E      ; A nonzero result retires the shot.
83:A641   8   8   JSL $8280B4       ; Update the visibility flag.
83:A645   8   8   LDA $0E
83:A647   8   8   BEQ $83:A64E      ; A zero activity result also retires it.
83:A649   8   8   DEC $37           ; Consume one lifetime count on this same visit.
83:A64B   8   8   BEQ $83:A64E      ; Expire when the decrement reaches zero.
83:A64D   8   8   RTL
```

### 83:A64E

Release the projectile record.

```asm
; Source    M   X   Instruction       Interpretation
83:A64E   8   8   JML $8283A3       ; Tail-call the shared clearing service. The reviewed path contains no notification back to a parent.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `EnemyExtractor/Data/catalog.json`
- `docs/enemies/common-enemy-inventory.json`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Entities/Enemies/MetallC15/MetallC15.cs`
- `XSharp/Engine/Entities/Enemies/MetallC15/MetallC15Shot.cs`
- `XSharp.Tests/X1EnemyCombatTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X1/03.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X1/04.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X1/05.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X1/09.xlevel`

## Open questions

- Static review only. Packaged source rows have matching original_object records and the host resolves ID $2E, but placement does not prove admission, persistence on screen, or parity at any movie frame. No emulator or managed tests were run.
- The legacy OnHidden method waits for a frame counter of at least four when directions match. Its alternative uses a live-shot flag, a 120-frame counter and maximum-axis distance <= 80. Native pursuit can be requested on the first wait visit. The native firing gate uses |dx| < 80 and |dy| < 32 after a failed pursuit test. It can also run for equal directions if the forward probes fail.
- The legacy OnChasing and OnShooting use fixed frame thresholds, including a shot at counter 25. Here transitions depend on +$0F bit 7 after animation updates. Animation resources, exact frame durations and exceptional weapon outcomes are outside this pass.
- The managed Shoot method normalizes a delta from the muzzle. The native aim service starts at the actor origin, then limits the table index before offsetting the child. The host links Shooter and NotifyShotDeath. No owner link or live-shot guard appears in this native producer. The pool can independently reject an attempt. These source differences are not measured trajectory errors.
- DB=$86 is supported by the boot bank load and the local data layout. The enemy and projectile dispatchers enter with byte indexes and byte A, and local REP/SEP instructions control word operations. The two shared combat calls are interpreted by their caller branches. No full audit of every exceptional service return is claimed.

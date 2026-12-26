# X1 — Hover Platform travel limits, rider contact and Turn Cannon linkage

X1 USA 1.0, SHA-1 449a00631208fbcc8d58209e66d0d488674b7fb1. The $16 common actor resolves through $80:F91F and $80:FA35 to $87:9794. BaseEngine.AddObjectEvent binds this selector to HoverPlatform. Subtype bit 7 initializes left travel and enables a directional 48-pixel test from a saved integer X. Bit 0 requests a linked $17 Turn Cannon. All nine packaged placements request the cannon, but an exhausted common pool leaves an unmounted platform. A mounted turn changes facing and reverses immediately. An unmounted turn already writes the opposite speed and waits 64 controller visits before the next translation. REP #$21 at $87:991A clears carry, so the child Y subtraction of $0010 actually positions it 17 pixels above the platform. The nine type 3 tuples below use (stage hex, stream index decimal, ID hex, subtype hex, X, Y) with decimal pixel positions. ($07, 33, $16, $01, 1342, 892), ($07, 38, $16, $01, 1382, 323), ($07, 39, $16, $81, 1388, 545), ($07, 47, $16, $01, 1446, 255), ($07, 48, $16, $81, 1448, 435), ($07, 49, $16, $01, 1462, 749), ($0A, 41, $16, $01, 3384, 744), ($0A, 43, $16, $01, 3416, 824), ($0A, 44, $16, $01, 3400, 1056). Stage $0A is package 10.xlevel. In a controlled pass through $80:D546, the dispatch to $87:9794 (file $039794) receives D=$0E68, M8/X8, DBR $86. For every one of the nine markers, an empty pool accepts the child in $0EA8. Its constructor preserves injected fractional bytes while copying only parent integer X and integer Y minus 17. At stage $07 marker 39 the child already enters its 48-count state on the parent's creation pass. The platform starts at X=1388, reverses at X=1340 on call 33 and moves to X=1367 before the cannon first asserts pause on call 51. It remains there through 119 when the child clears pause. The next pause starts at X=1427 on 159. Video timing is outside these controlled calls. The first 191 cannon records including the parent pause match the corresponding stored intro-stage fixture even though the test uses the actual platform marker.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Hover Platform slot at D | +$01 | 1 | Even byte offset into three words. Zero initializes, 2 travels and 4 waits after an unmounted turn. | `87:9794`, `87:97F1`, `87:986B`, `87:98A4`, `87:98C4` |
| Hover Platform slot at D | +$04 | 1 | Fractional X. The horizontal motion helper adds the velocity to a word starting here and propagates carry with sign extension into +$06. | `87:9801` |
| Hover Platform slot at D | +$05 | 2 | Integer world X. Used for anchor tests and child positioning, separate from the preceding fractional byte. | `87:97D8`, `87:9840`, `87:9851`, `87:988D`, `87:9924` |
| Hover Platform slot at D | +$08 | 2 | Integer world Y copied to the mount with a 17-pixel upward offset. | `87:991C`, `87:991E` |
| Hover Platform slot at D | +$0A | 1 | Actor selector $16. The common dispatcher doubles it to select the word at $80:F91F. | `80:D556`, `80:D558`, `80:D55A` |
| Hover Platform slot at D | +$0B | 1 | Subtype. Bit 0 requests a cannon and bit 7 selects initial left movement plus the anchor tests. Only these two bits are tested here. | `87:97C6`, `87:984B`, `87:9884`, `87:98E7`, `87:98E9` |
| Hover Platform slot at D | +$11 | 1 | Platform attributes copied into the mounted child at allocation. | `87:990B`, `87:990D` |
| Hover Platform slot at D | +$1A | 2 | Signed 8.8 horizontal velocity. Values $0180 and $FE80 are +384 and -384 subpixels. The sign of the high byte selects the directional limit. | `87:97CF`, `87:97D6`, `87:9801`, `87:9847`, `87:9880`, `87:98B9` |
| Hover Platform slot at D | +$1C | 2 | Vertical motion word cleared on initialization. | `87:97DC` |
| Hover Platform slot at D | +$20 | 2 | Data-bank-relative descriptor. $CA3F is restored after each temporary switch to $CA49. | `87:97E1`, `87:9816`, `87:9823`, `87:98D3`, `87:98E0` |
| Hover Platform slot at D | +$22 | 4 | Previous integer X and Y, two words saved by $80:D54A and $80:D54E. The rider service adds integer position differences to the player. | `87:980D`, `87:98CA` |
| Hover Platform slot at D | +$2B | 1 | Directional terrain contact. Mask $01 is checked when traveling right, $02 when traveling left. The collision call is skipped while paused. | `87:9805`, `87:985F`, `87:9861`, `87:9898`, `87:989A` |
| Hover Platform slot at D | +$2C | 1 | Prior rider contact read by $84:AB7A. If nonzero and neither $0BD3 nor $0BD4 has bit 2, $84:AB88..ABA2 applies integer displacement. $84:ABA4 then clears this byte before renewing overlap. Initialization here does not clear it. | `87:980D`, `87:98CA` |
| Hover Platform slot at D | +$33 | 2 | Child address from the common actor pool. A stale word is ignored when +$35 is zero. | `87:98F5`, `87:9825`, `87:9873`, `87:98AC`, `87:9936` |
| Hover Platform slot at D | +$35 | 1 | Zero means unmounted. One means linked. The mounted child writes $FF at $87:9979 to request removal, consumed on the next parent travel update. | `87:97C2`, `87:97F7`, `87:9827`, `87:982B`, `87:983A`, `87:98F3`, `87:9930` |
| Hover Platform slot at D | +$36 | 1 | Pause request. The mounted cannon clears this byte through its parent pointer at $87:9A05 and increments it at $87:9A18 for a nonzero nonnegative script flag. The unmounted platform clears it itself. | `87:97C4`, `87:97FB`, `87:97FD`, `87:97FF` |
| Hover Platform slot at D | +$37 | 2 | Saved integer X only for bit-7 subtypes. Travel uses a directed difference, with equality to 48 sufficient to turn. | `87:97DA`, `87:9854`, `87:988A` |
| Hover Platform slot at D | +$39 | 1 | Unsigned wait timer initialized to $40. The transition after decrement to zero does not itself integrate position. | `87:986F`, `87:98A8`, `87:98BE`, `87:98C4` |
| Turn Cannon slot at X | +$00 | 2 | The two-byte status and phase must both be zero for allocation. Status becomes 1 and phase becomes 2. Either removal path clears both. | `87:98ED`, `87:98F7`, `87:9917`, `87:982F`, `87:9938` |
| Turn Cannon slot at X | +$05 | 2 | Mounted X is copied at creation and during positive-link updates. Integer copies preserve the child fraction. | `87:9926`, `87:9842` |
| Turn Cannon slot at X | +$08 | 2 | Mounted integer Y is initialized to the parent's Y minus 17. The active link update writes only X. | `87:9921` |
| Turn Cannon slot at X | +$0A | 1 | Actor ID $17. Its own dispatch word at $80:F921 points to $80:FA3A. | `87:98FC` |
| Turn Cannon slot at X | +$0B | 1 | Subtype $80 makes the child communicate with the parent instead of using the free-standing path. | `87:9912` |
| Turn Cannon slot at X | +$11 | 1 | Copy of the initial parent attributes. A right-edge reversal sets bit 6, a left-edge reversal clears it. | `87:990D`, `87:987A`, `87:98B3` |
| Turn Cannon slot at X | +$33 | 2 | Reciprocal pointer back to the platform record for pause and removal notifications. | `87:9929`, `87:992A` |
| ROM data bank $86 | $CA3F | 4 | Regular overlap box. Center offsets are zero and radii are 16 by 11 pixels. World probes can use additional bytes beyond this overlap prefix. | `87:97DE`, `87:9820`, `87:98DD` |
| ROM data bank $86 | $CA49 | 4 | Second overlap box. Center offsets are zero and radii are 24 by 11 pixels. | `87:9813`, `87:98D0` |
| ROM data bank $86 | $CA44 | 5 | Terrain fields at base $CA3F plus five. The controlled movement reads signed X/Y offsets zero, horizontal extent 16, vertical extent four and the final zero probe byte. | `87:97DE`, `87:9805`, `87:9820` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F91F` | `35 FA` | `80` | `80:FA35` | `80:D55A` | Two-byte word at $F8F3 plus twice ID $16. Program bank $80. |
| `80:FA36` | `94 97 87` | encoded | `87:9794` | `80:FA35` | The bridge carries the complete 24-bit platform entry address. |
| `87:97AA` | `B0 97` | `87` | `87:97B0` | `87:9796` | Initialization, phase byte zero. |
| `87:97AC` | `F7 97` | `87` | `87:97F7` | `87:9796` | Travel, phase byte 2. |
| `87:97AE` | `BE 98` | `87` | `87:98BE` | `87:9796` | Turn countdown, phase byte 4. |
| `87:979A` | `6E 80 82` | encoded | `82:806E` | `87:9799` | Carry reports retirement outside the padded camera rectangle. |
| `87:97A0` | `30 99` | `87` | `87:9930` | `87:979F` | Clear an attached cannon before retiring the platform. |
| `87:97A3` | `87 83 82` | encoded | `82:8387` | `87:97A2` | Tail transfer to common slot cleanup. |
| `87:97A7` | `B4 80 82` | encoded | `82:80B4` | `87:97A6` | Tail transfer to visibility and queue processing. |
| `87:97B1` | `7D 82 82` | encoded | `82:827D` | `87:97B0` | Common actor setup. |
| `87:97EC` | `07 8F 84` | encoded | `84:8F07` | `87:97EB` | Initialize the selected animation state. |
| `87:97F4` | `E5 98` | `87` | `87:98E5` | `87:97F3` | Attempt mounted child setup at initialization. |
| `87:9802` | `3E 82 82` | encoded | `82:823E` | `87:9801` | Horizontal integration preserving fractional X. |
| `87:9806` | `BE 91 84` | encoded | `84:91BE` | `87:9805` | Terrain probe and contact update. |
| `87:980A` | `EA 8E 84` | encoded | `84:8EEA` | `87:9809` | Advance the active script while traveling or paused. |
| `87:980E` | `77 AB 84` | encoded | `84:AB77` | `87:980D` | Normal rider support and displacement. |
| `87:981B` | `4C AB 84` | encoded | `84:AB4C` | `87:981A` | Secondary player overlap with the wider descriptor. |
| `87:98C7` | `EA 8E 84` | encoded | `84:8EEA` | `87:98C6` | Advance the active script during a timed turn. |
| `87:98CB` | `77 AB 84` | encoded | `84:AB77` | `87:98CA` | Process rider support during the turn. |
| `87:98D8` | `4C AB 84` | encoded | `84:AB4C` | `87:98D7` | Test the wider descriptor during the turn. |
| `87:98EE` | `21 83 82` | encoded | `82:8321` | `87:98ED` | Search the shared fifteen-slot common actor pool. |
| `87:97DF` | `3F CA` | `86` | `86:CA3F` | `87:97E1` | Regular terrain and rider base at initialization. |
| `87:9814` | `49 CA` | `86` | `86:CA49` | `87:9816` | Use the wider rider contact during travel. |
| `87:9821` | `3F CA` | `86` | `86:CA3F` | `87:9823` | Restore the regular descriptor before processing the child. |
| `87:98D1` | `49 CA` | `86` | `86:CA49` | `87:98D3` | Use the wider rider contact during the 64-visit wait. |
| `87:98DE` | `3F CA` | `86` | `86:CA3F` | `87:98E0` | Restore the regular descriptor at the end of a wait visit. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D556

Common enemy dispatch tail. The $80:D500 pass installs each 64-byte slot as D and sets both widths to eight bits.

```asm
; Source    M   X   Instruction       Interpretation
80:D556   8   8   LDA $0A           ; Read the type 3 actor ID after the dispatcher snapshots integer X and Y at +$22 and +$24.
80:D558   8   8   ASL A             ; Double the ID for the word table.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; For $16 the byte offset is $2C, selecting the little-endian word at $80:F91F.
```

### 80:FA35

The selector $16 bridge preserves the dispatcher return address.

```asm
; Source    M   X   Instruction       Interpretation
80:FA35   8   8   JSL $879794       ; Enter the platform controller in bank $87 with byte widths.
80:FA39   8   8   RTS               ; Return to the slot walker after either long-tail service. RTS is independent of the returned register widths.
```

### 87:9794

Dispatch a behavior before testing retirement.

```asm
; Source    M   X   Instruction       Interpretation
87:9794   8   8   LDX $01           ; The slot phase is already an even byte offset.
87:9796   8   8   JSR ($97AA,X)     ; Three bank-$87 words at $97AA select initialization, travel or the turn timer. The code does not bounds-check the offset.
87:9799   8   8   JSL $82806E       ; The viewport helper begins with REP #$20 and returns M8. This also handles the M16 early exits from travel.
87:979D   8   8   BCC $87:97A6      ; Carry clear retains an origin inside the padded rectangle. Relative X runs from -64 through 319 and Y from -64 through 287 in ordinary world coordinates.
87:979F   8   8   JSR $9930         ; Outside that range, release a linked cannon first.
87:97A2   8   8   JML $828387       ; Release the parent through the common marker and slot cleanup. The long return reaches the bridge.
```

### 87:97A6

Surviving actors follow the common visibility path.

```asm
; Source    M   X   Instruction       Interpretation
87:97A6   8   8   JML $8280B4       ; The tighter $82:80B4 check refreshes +$0E and queues visible actors. It is distinct from the preceding retirement check.
```

### 87:97B0

Initialization handles subtype flags independently.

```asm
; Source    M   X   Instruction       Interpretation
87:97B0   8   8   JSL $82827D       ; Common initialization sets phase 2, clears motion and prepares actor attributes.
87:97B4   8   8   LDA #$01
87:97B6   8   8   STA $27           ; Initialize the health byte to one.
87:97B8   8   8   STA $30           ; Set the interaction gate at +$30 to one.
87:97BA   8   8   LDA #$04
87:97BC   8   8   STA $12           ; Select visibility queue offset four.
87:97BE   8   8   STA $2F           ; Also write four to +$2F.
87:97C0   8   8   STZ $28           ; Clear +$28.
87:97C2   8   8   STZ $35           ; No child is linked yet.
87:97C4   8   8   STZ $36           ; Start unpaused.
87:97C6   8   8   LDA $0B           ; Read the subtype as one byte.
87:97C8   8   8   REP #$20
87:97CA  16   8   BMI $87:97D3      ; REP #$20 preserves N from the preceding byte load. Bit 7 selects a left start.
87:97CC  16   8   LDA #$0180
87:97CF  16   8   STA $1A           ; Store positive $0180, or 1.5 pixels per movement update.
87:97D1  16   8   BRA $87:97DC      ; The positive variant skips the anchor write.
```

### 87:97D3

Only subtype bit 7 set records an anchor.

```asm
; Source    M   X   Instruction       Interpretation
87:97D3  16   8   LDA #$FE80
87:97D6  16   8   STA $1A           ; Store signed $FE80, or -1.5 pixels per movement update.
87:97D8  16   8   LDA $05
87:97DA  16   8   STA $37           ; Save the integer launch X for the later directional limit.
```

### 87:97DC

Finish setup without translating the platform.

```asm
; Source    M   X   Instruction       Interpretation
87:97DC  16   8   STZ $1C           ; Zero vertical velocity as a word.
87:97DE  16   8   LDA #$CA3F
87:97E1  16   8   STA $20           ; Install the regular contact descriptor at $CA3F.
87:97E3  16   8   SEP #$20
87:97E5   8   8   STZ $1F           ; Clear the high byte of the adjacent motion word.
87:97E7   8   8   STZ $1E           ; Clear its low byte.
87:97E9   8   8   LDA #$00
87:97EB   8   8   JSL $848F07       ; Start animation selector zero.
87:97EF   8   8   LDA #$02
87:97F1   8   8   STA $01           ; Make the next dispatch a travel update.
87:97F3   8   8   JSR $98E5         ; Attempt child allocation once. Failure does not prevent motion.
87:97F6   8   8   RTS
```

### 87:97F7

Travel handles the pause gate, rider interaction and mounted-child status in that order.

```asm
; Source    M   X   Instruction       Interpretation
87:97F7   8   8   LDA $35
87:97F9   8   8   BNE $87:97FD      ; A linked or pending-removal child keeps the current pause byte for this visit.
87:97FB   8   8   STZ $36           ; An unmounted platform clears any stale pause request.
87:97FD   8   8   LDA $36
87:97FF   8   8   BNE $87:9809      ; A nonzero pause skips the next two calls only.
87:9801   8   8   JSL $82823E       ; Add signed 8.8 velocity to the X fraction and integer bytes via $82:823E.
87:9805   8   8   JSL $8491BE       ; Resolve world contact. $84:91D3 clears +$2B while preserving +$2C before the probes.
87:9809   8   8   JSL $848EEA       ; Advance animation even when paused.
87:980D   8   8   JSL $84AB77       ; Use the standard descriptor for rider displacement and renewed contact. Previous +$2C is consumed before it is cleared.
87:9811   8   8   REP #$10
87:9813   8  16   LDX #$CA49
87:9816   8  16   STX $20           ; Temporarily install the wider descriptor for the second player probe.
87:9818   8  16   SEP #$10
87:981A   8   8   JSL $84AB4C       ; The secondary test can set player flag $80 and choose the side bit $40 in $0BD4.
87:981E   8   8   REP #$10
87:9820   8  16   LDX #$CA3F
87:9823   8  16   STX $20           ; Restore the normal descriptor before processing the mount.
87:9825   8  16   LDX $33           ; Read the child pointer as a word. It is not dereferenced until +$35 is tested.
87:9827   8  16   LDA $35
87:9829   8  16   BEQ $87:9847      ; No child skips synchronization.
87:982B   8  16   BPL $87:983E      ; A positive child status copies the parent's current X. A negative status enters cleanup.
```

### 87:982D

Consume the mounted cannon removal notification.

```asm
; Source    M   X   Instruction       Interpretation
87:982D   8  16   REP #$20
87:982F  16  16   STZ $0000,X       ; Zero both child status and phase.
87:9832  16  16   STZ $000E,X       ; Clear its visibility and adjacent byte.
87:9835  16  16   STZ $0002,X       ; Clear the word at child +$02.
87:9838  16  16   SEP #$20
87:983A   8  16   STZ $35           ; Remove the linked flag. The pointer itself is left untouched.
87:983C   8  16   BRA $87:9847      ; Evaluate reversal immediately as an unmounted platform.
```

### 87:983E

Synchronize an active mount.

```asm
; Source    M   X   Instruction       Interpretation
87:983E   8  16   REP #$20
87:9840  16  16   LDA $05
87:9842  16  16   STA $0005,X       ; Copy integer X only. No fraction or Y rewrite occurs here.
87:9845  16  16   SEP #$20
```

### 87:9847

Rightward branch. Check the anchor only for a negative subtype.

```asm
; Source    M   X   Instruction       Interpretation
87:9847   8  16   LDA $1B
87:9849   8  16   BMI $87:9884      ; The velocity high byte chooses the leftward branch if negative.
87:984B   8  16   LDA $0B
87:984D   8  16   BPL $87:985F      ; A nonnegative subtype proceeds directly to the right-contact test.
87:984F   8  16   REP #$20
87:9851  16  16   LDA $05
87:9853  16  16   SEC
87:9854  16  16   SBC $37           ; Compute current integer X minus anchor.
87:9856  16  16   BMI $87:98BB      ; If still left of the anchor, exit before checking the wall. This branch reaches $98BB with M16.
87:9858  16  16   CMP #$0030
87:985B  16  16   SEP #$20
87:985D   8  16   BCS $87:9865      ; For a nonnegative difference at least 48, reverse without a contact test. SEP preserved carry.
87:985F   8  16   LDA $2B
87:9861   8  16   BIT #$01
87:9863   8  16   BEQ $87:98BB      ; When below the limit or on a subtype without the limit, require +$2B bit 0 to reverse.
87:9865   8  16   LDA $35
87:9867   8  16   BNE $87:9873      ; An attached child takes the immediate facing path.
87:9869   8  16   LDA #$04
87:986B   8  16   STA $01           ; An empty platform selects phase 4.
87:986D   8  16   LDA #$40
87:986F   8  16   STA $39           ; Initialize the turn delay to 64 calls.
87:9871   8  16   BRA $87:987D      ; Commit the negative speed immediately, before the timed wait.
```

### 87:9873

Right boundary reverses to the left.

```asm
; Source    M   X   Instruction       Interpretation
87:9873   8  16   LDX $33           ; Only the mounted path needs the child address.
87:9875   8  16   LDA $0011,X
87:9878   8  16   ORA #$40
87:987A   8  16   STA $0011,X       ; Set bit 6 of the cannon attribute while preserving the other bits.
87:987D   8  16   LDX #$FE80        ; Both mounted and empty paths select -384 subpixels.
87:9880   8  16   STX $1A           ; Write velocity with a 16-bit index register.
87:9882   8  16   BRA $87:98BB      ; Return without evaluating the left boundary.
```

### 87:9884

Leftward branch uses the opposite signed difference and contact bit.

```asm
; Source    M   X   Instruction       Interpretation
87:9884   8  16   LDA $0B
87:9886   8  16   BPL $87:9898      ; A nonnegative subtype bypasses the anchor.
87:9888   8  16   REP #$20
87:988A  16  16   LDA $37
87:988C  16  16   SEC
87:988D  16  16   SBC $05           ; Compute anchor minus current integer X.
87:988F  16  16   BMI $87:98BB      ; If still right of the anchor, skip even the left wall test. This exit also retains M16.
87:9891  16  16   CMP #$0030
87:9894  16  16   SEP #$20
87:9896   8  16   BCS $87:989E      ; At 48 pixels or more to the left, reverse immediately.
87:9898   8  16   LDA $2B
87:989A   8  16   BIT #$02
87:989C   8  16   BEQ $87:98BB      ; Otherwise require +$2B bit 1 for the wall turn.
87:989E   8  16   LDA $35
87:98A0   8  16   BNE $87:98AC      ; A linked cannon skips the timer setup.
87:98A2   8  16   LDA #$04
87:98A4   8  16   STA $01           ; An empty platform switches to phase 4.
87:98A6   8  16   LDA #$40
87:98A8   8  16   STA $39           ; Store the same 64-call delay as on a right wall.
87:98AA   8  16   BRA $87:98B6      ; Select the positive speed without touching a cannon.
```

### 87:98AC

Left boundary reverses to the right.

```asm
; Source    M   X   Instruction       Interpretation
87:98AC   8  16   LDX $33           ; Get the mounted child address.
87:98AE   8  16   LDA $0011,X
87:98B1   8  16   AND #$BF
87:98B3   8  16   STA $0011,X       ; Clear its attribute bit 6 while preserving the other bits.
87:98B6   8  16   LDX #$0180        ; Both paths select +384 subpixels.
87:98B9   8  16   STX $1A           ; Store the new speed before returning.
```

### 87:98BB

Travel return. The usual path arrives M8, while negative-distance exits arrive M16.

```asm
; Source    M   X   Instruction       Interpretation
87:98BB   8  16   SEP #$10          ; SEP #$10 narrows just the indexes. Neither this instruction nor RTS depends on M. The next viewport helper explicitly widens A.
87:98BD   8   8   RTS
```

### 87:98BE

Unlinked turn delay. Contact processing continues without translation.

```asm
; Source    M   X   Instruction       Interpretation
87:98BE   8   8   DEC $39           ; Decrement the byte once per phase-4 dispatch.
87:98C0   8   8   BNE $87:98C6      ; Nonzero leaves the wait active.
87:98C2   8   8   LDA #$02
87:98C4   8   8   STA $01           ; Zero selects phase 2 for the next visit. This one still omits motion.
87:98C6   8   8   JSL $848EEA       ; Advance animation.
87:98CA   8   8   JSL $84AB77       ; Run the rider service with the regular descriptor.
87:98CE   8   8   REP #$10
87:98D0   8  16   LDX #$CA49
87:98D3   8  16   STX $20           ; Install the wider descriptor for the secondary test.
87:98D5   8  16   SEP #$10
87:98D7   8   8   JSL $84AB4C       ; Run the secondary player probe.
87:98DB   8   8   REP #$10
87:98DD   8  16   LDX #$CA3F
87:98E0   8  16   STX $20           ; Restore the regular descriptor.
87:98E2   8  16   SEP #$10          ; Return in byte index mode.
87:98E4   8   8   RTS
```

### 87:98E5

Allocate a cannon only if subtype bit 0 is set.

```asm
; Source    M   X   Instruction       Interpretation
87:98E5   8   8   REP #$10          ; The common pool returns a 16-bit slot address in X.
87:98E7   8  16   LDA $0B
87:98E9   8  16   BIT #$01
87:98EB   8  16   BEQ $87:992D      ; A clear low subtype bit exits without searching.
87:98ED   8  16   JSL $828321       ; Scan the fifteen $40-byte slots from $0E68 up to but excluding $1228 for a zero status and phase word.
87:98F1   8  16   BNE $87:992D      ; The allocator sets Z on success at $82:833B. On failure leave +$35 zero.
87:98F3   8  16   INC $35           ; The link flag goes from zero to one.
87:98F5   8  16   STX $33           ; Save the allocated child address.
87:98F7   8  16   INC $0000,X       ; Increment the child's zero status byte.
87:98FA   8  16   LDA #$17
87:98FC   8  16   STA $000A,X       ; Assign common actor $17, whose bridge $80:FA3A reaches $87:9944.
87:98FF   8  16   LDA $7F8287
87:9903   8  16   STA $0018,X       ; Copy the live resource byte from $7F8287.
87:9906   8  16   LDA #$8D
87:9908   8  16   STA $0016,X       ; Initialize child selector +$16 to $8D.
87:990B   8  16   LDA $11
87:990D   8  16   STA $0011,X       ; Copy the platform's current attribute byte.
87:9910   8  16   LDA #$80
87:9912   8  16   STA $000B,X       ; Subtype $80 selects mounted behavior in the child.
87:9915   8  16   LDA #$02
87:9917   8  16   STA $0001,X       ; Start the child in phase 2 rather than phase 0.
87:991A   8  16   REP #$21          ; Widen A and clear carry. The following LDA leaves it clear.
87:991C  16  16   LDA $08
87:991E  16  16   SBC #$0010        ; With carry clear, SBC subtracts $10 and a borrow of one.
87:9921  16  16   STA $0008,X       ; Store the platform's integer Y minus 17, preserving the child's existing fraction.
87:9924  16  16   LDA $05
87:9926  16  16   STA $0005,X       ; Copy integer X only.
87:9929  16  16   TDC               ; Read the parent address from D.
87:992A  16  16   STA $0033,X       ; Write the reciprocal parent address into child +$33.
87:992D  16  16   SEP #$30          ; Restore byte widths for both success and failure.
87:992F   8   8   RTS
```

### 87:9930

Outside the padded range, clear any linked child before releasing the parent.

```asm
; Source    M   X   Instruction       Interpretation
87:9930   8   8   LDA $35
87:9932   8   8   BEQ $87:9943      ; Skip the child pointer when the link flag is zero.
87:9934   8   8   REP #$30
87:9936  16  16   LDX $33           ; Load the child slot address with both register groups wide.
87:9938  16  16   STZ $0000,X       ; Clear child status and phase.
87:993B  16  16   STZ $000E,X       ; Clear its word at +$0E.
87:993E  16  16   STZ $0002,X       ; Clear its word at +$02.
87:9941  16  16   SEP #$30          ; Return in byte mode. The parent caller then jumps to the common release.
87:9943   8   8   RTS
```

## Sources

- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Entities/Objects/HoverPlatform.cs`
- `XSharp/Engine/Entities/Enemies/TurnCannon/TurnCannon.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp.Tests/X1HoverPlatformTests.cs`
- `XSharp.Tests/ImportedFacingTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X1/07.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X1/10.xlevel`
- `docs/parity/native-code/x1/x1-water-surface.md`
- `docs/parity/native-code/x1/x1-wall-contact.md`
- `tools/parity/test_x1_platform_tables.py`
- `tools/parity/native_x1_platform_tables.py`

## Open questions

- Pool control. Occupy the 14 slots after $0E68 only on admission. The mount allocation fails and remains absent after freeing the next slot. Stage $07 marker 39 reaches X=1340 on call 33, stores +384/256 horizontal speed and waits through 97. Both rider services run on all 64 stationary visits. Call 98 reaches X=1341.5.
- Synthetic wall controls. With subtype $81 and +$36 nonzero, leave the current direction's wall bit set. At signed progress -1 the branch bypasses the wall. At zero it reverses. With a clear bit it reverses at 48 but not 47. Both directions were tested. HoverPlatform.DoPhysics checks a block or absolute distance from ProximitySpawnOrigin.X and returns early for pausedAtDispatch. A natural stale contact or a blocking tile on the return side has not been established.
- The dispatcher snapshots +$22 and +$24 before the controller runs. In the paused control this replaces a stale injected X difference of two, so $84:AB77 consumes the old support flag without transporting the player. A negative +$35 clears child words at +$00, +$02, +$0E on that visit. The next unmounted call clears the stale pause and resumes motion. The flag was injected without requiring a natural killing hit.
- The ordinary and secondary overlap services read $86:CA3F..CA42 and $86:CA49..CA4C. The terrain service reads $86:CA44..CA48. No reader was observed for $86:CA43. The test loads metadata for set eight in stage $07 and set four in stage $0A and does not reproduce the intervening resource transfers or every camera crossing. The entire 29-byte platform, cannon and shot descriptor area has no exact copy in the reviewed X2 and X3 images.

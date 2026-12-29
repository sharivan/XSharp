# X1 — Stage 12 periodic source and falling patrol

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. Two regular $68 placements in stage $0C use parameters $40 and $00. Each active source counts down 100 scheduled updates after initialization, counts occupied $6A slots across all 15 regular records, and attempts one child only below three. The same timer reload follows success, a full pool or the population cap. The source checks camera retention after its state call. A child inherits flags and integer position without an owner link. Its five steps cover initialization, a sequence marker, vertical descent, accelerated motion and horizontal patrol. The X1 registry assigns this pair to FortressEmitter and FortressPatrol. The native $1E and $68 directory words, code entries, population tests and child protocols differ despite using the same sprite assembly. The numeric IDs identify the routines without relying on a character name.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Regular slot | +$00 | 2 | Activity at +$00 and phase at +$01. The population test uses the full word. Activation increments the low byte of a free zero word, preserving phase zero. | `80:D508`, `88:D8E8`, `88:D911` |
| Regular slot | +$0A | 1 | Type ID. Read with byte A for the population test. The directory dispatch doubles it for a two-byte word. | `80:D556`, `88:D8EF`, `88:D916` |
| Source $68 at D | +$01 | 1 | Even phase offset 0 or 2 for setup and periodic requests. | `88:D8A2`, `88:D8CF` |
| Source $68 at D | +$0B | 1 | Placement parameter $40 at (94,1064) or $00 at (162,1384). Source records begin at $85:A56E and $85:A58C, indices 0 and 4 in stage 12. | `88:D8C9`, `88:D8CB` |
| Source $68 at D | +$11 | 1 | Flags from common setup OR the full parameter. This operation can set facing bit 6 and cannot clear it. Copied to the child. | `88:D8CB`, `88:D923`, `88:D925` |
| Source $68 at D | +$16 | 1 | Sequence set populated by common setup. The default type table entry at $86:A6B2 begins with $2C. The child inherits this field. | `88:D8B9`, `88:D91E`, `88:D920` |
| Source $68 at D | +$18 | 1 | Additional shared attribute copied to each fresh child. | `88:D919`, `88:D91B` |
| Source $68 at D | +$27 | 1 | Initial source health 1. No local weapon or player contact pass follows the source state call. | `88:D8BF` |
| Source $68 at D | +$30 | 1 | Set to 1 in setup. The child separately clears its own corresponding receiver gate. | `88:D8C1` |
| Source $68 at D | +$33 | 1 | Unsigned countdown. Initialization and all due paths reload 100. It takes 100 phase-2 calls to reach the first attempt, irrespective of the number of existing children. | `88:D8D3`, `88:D8DC`, `88:D938` |
| Child $6A at D | +$01 | 1 | Even step byte, 0 setup, 2 marker, 4 vertical, 6 accelerated, 8 patrol. No owner acknowledgment or return-to-source state was found. | `88:D93B`, `88:D9D9`, `88:DA13`, `88:DA51`, `88:DA97` |
| Child $6A at D | +$02 | 1 | Auxiliary byte used to choose ten versus six pixels for a drop on the negative weapon result. No local state writes it. Common slot release clears this byte. | `88:D956`, `88:D972` |
| Child $6A at D | +$05 | 2 | Integer X. Birth writes two bytes only, preserving the fraction at +$04. Marker completion shifts the integer by four. A destruction branch later adjusts the drop origin separately. | `88:D92C`, `88:D9F9`, `88:DA03`, `88:D964`, `88:D96E`, `88:D980`, `88:D98A` |
| Child $6A at D | +$08 | 2 | Integer Y. Birth preserves the old fractional byte at +$07. With a starting fraction 0 through 127, phase 4 reaches the 128-pixel threshold on move 171. Fractions 128 through 255 reach it on move 170, assuming uninterrupted vertical updates. | `88:D931`, `88:D9CC`, `88:DA26`, `88:DA68` |
| Child $6A at D | +$0F | 1 | The sequence reader provides a signed marker. Phase 2 advances before testing bit 7. | `88:D9E2`, `88:D9E6`, `88:D9E8` |
| Child $6A at D | +$11 | 1 | Inherited flags. Bit 6 controls horizontal direction and drop adjustment. Wall turns set or clear it. Weapon response can clear the smaller $0E mask. | `88:D925`, `88:D942`, `88:D950`, `88:D99A`, `88:D9EA`, `88:DA32`, `88:DA7A`, `88:DAB9`, `88:DAC7` |
| Child $6A at D | +$1A | 2 | Signed 8.8 horizontal speed. Initial accelerated motion uses plus or minus 256 subpixels per call. Patrol sets plus or minus 192. | `88:DA42`, `88:DA85`, `88:DA8C`, `88:DAC0`, `88:DACE`, `82:8191` |
| Child $6A at D | +$1C | 2 | Upward-positive signed 8.8 speed. $FF40 yields a downward displacement of 192 subpixels per vertical call. Subsequent acceleration further reduces the upward value. | `88:DA08`, `88:DA1C`, `82:8183` |
| Child $6A at D | +$1E | 1 | Unsigned vertical speed decrement 64 applied on each phase-6 call. | `88:DA4D`, `82:8178`, `82:817A` |
| Child $6A at D | +$1F | 1 | Unsigned horizontal speed decrement for the same helper. A zero value gives constant horizontal velocity before terrain correction. Its value is not established by this emitter. | `82:8186`, `82:8188`, `82:8191` |
| Child $6A at D | +$20 | 2 | Descriptor address in data bank $86. Switches from $D802 to $D80C, back to $D802, then to $D816. | `88:D9D3`, `88:DA0D`, `88:DA47`, `88:DA91` |
| Child $6A at D | +$26 | 1 | Contact damage 2. Player contact is processed after state and weapon response on surviving branches. | `88:D9BE`, `88:D99C` |
| Child $6A at D | +$27 | 1 | Initial child health 2. A negative result from the weapon service enters the destruction branch. | `88:D9BC`, `88:D944`, `88:D94A` |
| Child $6A at D | +$28 | 1 | Weapon response row 3. Relative word $00A0 from $86:EF37 resolves to $86:EFD7 before adding the weapon column. | `88:D9C2` |
| Child $6A at D | +$2B | 1 | Collision result. Bit 2 is required for entering patrol. Bit 1 forces rightward movement before bit 0 can force leftward movement. | `88:DA74`, `88:DA76`, `88:DAAC`, `88:DAAE`, `88:DAB2` |
| Child $6A at D | +$30 | 1 | Receiver gate cleared by child setup. The common scanner skips a nonzero value. | `88:D9C8`, `88:D944` |
| Child $6A at D | +$34 | 1 | Backup of inherited flag bits 1 through 3, applied with TSB before each child weapon pass. | `88:D9B8`, `88:D940`, `88:D942` |
| Child $6A at D | +$35 | 2 | Initial integer Y in pixels. Both travel tests use unsigned 16-bit subtraction, first against 128 and then against 192 after terrain resolution. | `88:D9CE`, `88:DA29`, `88:DA2B`, `88:DA6B`, `88:DA6D` |
| Data bank $86 | $D802 | 10 | Two five-byte descriptors, both centered with half extents 6 by 6. The second is used by terrain resolution. | `88:D9D3`, `88:DA47` |
| Data bank $86 | $D80C | 10 | Two centered descriptors with half extents 5 by 9 during the vertical state. This state does not invoke terrain correction. | `88:DA0D` |
| Data bank $86 | $D816 | 10 | Ground descriptors have contact half extents 9 by 5 and terrain half extents 7 by 6. Both have zero center offsets. | `88:DA91` |
| Data bank $86 | $BBC7 | 8 | Row 5 starts at $BB9F plus 40 bytes. Weights in index order are 0,60,60,60,60,16,0,0. Their sum is 256. Item creation still depends on free slots. | `84:A38A`, `84:A38D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D50D` | `46 D5` | `80` | `80:D546` | `80:D50C` | Save the previous coordinates before dispatch. |
| `80:F9C3` | `CF FB` | `80` | `80:FBCF` | `80:D55A` | Selector $68 resolves to $80:FBCF. |
| `80:F9C7` | `D9 FB` | `80` | `80:FBD9` | `80:D55A` | Selector $6A resolves to $80:FBD9. |
| `80:F92F` | `5D FA` | `80` | `80:FA5D` | `80:D55A` | For comparison $1E takes the separate Mad Pecker wrapper at $80:FA5D. |
| `80:F931` | `62 FA` | `80` | `80:FA62` | `80:D55A` | The documented Creeper selector $1F also has a different wrapper. |
| `80:FBD0` | `A2 D8 88` | encoded | `88:D8A2` | `80:FBCF` | Long-call the $68 source with A8/X8 and D at its regular slot. |
| `88:D8A8` | `6E 80 82` | encoded | `82:806E` | `88:D8A7` | Test integer X and Y against the wide camera bounds after the state call. |
| `88:D8AE` | `87 83 82` | encoded | `82:8387` | `88:D8AD` | On rejection tail-call placement rearming and clear the source slot. There is no child scan in this exit. |
| `88:D8B2` | `B4 80 82` | encoded | `82:80B4` | `88:D8B1` | The common display service uses narrower bounds than the lifetime check. It returns through the outer long call. |
| `88:D8B5` | `B9 D8` | `88` | `88:D8B9` | `88:D8A4` | Offset 0 initializes the source. |
| `88:D8B7` | `DC D8` | `88` | `88:D8DC` | `88:D8A4` | Offset 2 decrements the emission timer. |
| `88:D8BA` | `7D 82 82` | encoded | `82:827D` | `88:D8B9` | The common setup selects type metadata and clears motion. For $68 the bank-$86 pair at $A6B2 is $2C and $2A. |
| `88:D8D8` | `07 8F 84` | encoded | `84:8F07` | `88:D8D7` | Start sequence 6. The periodic state makes no sequence advance call. |
| `88:D90C` | `21 83 82` | encoded | `82:8321` | `88:D90B` | Call the first-free regular allocator. Z set returns the slot in 16-bit X with byte A. |
| `80:FBDA` | `3B D9 88` | encoded | `88:D93B` | `80:FBD9` | Call the $6A controller with the new regular slot in D. |
| `88:D945` | `43 9B 84` | encoded | `84:9B43` | `88:D944` | Run the common weapon receiver. Its result distinguishes no hit, a positive response and a negative result. |
| `88:D94D` | `AB A4 84` | encoded | `84:A4AB` | `88:D94C` | On a negative result request the common destruction effect at the unadjusted position. |
| `88:D9AA` | `B4 D9` | `88` | `88:D9B4` | `88:D93D` | Step 0 initializes the child directly. |
| `88:D9AC` | `E2 D9` | `88` | `88:D9E2` | `88:D93D` | Step 2 waits for a negative marker. |
| `88:D9AE` | `1C DA` | `88` | `88:DA1C` | `88:D93D` | Step 4 moves vertically until 128 pixels below the start. |
| `88:D9B0` | `5A DA` | `88` | `88:DA5A` | `88:D93D` | Step 6 applies acceleration and checks descent plus floor contact. |
| `88:D9B2` | `A0 DA` | `88` | `88:DAA0` | `88:D93D` | Step 8 patrols horizontally. |
| `88:D991` | `7F A3 84` | encoded | `84:A37F` | `88:D990` | Call the indexed drop service with row 5. This use of RNG is separate from source spawning. |
| `88:D995` | `98 83 82` | encoded | `82:8398` | `88:D994` | Release the slot without touching placement state. Camera rejection also jumps directly here. |
| `88:D99D` | `03 9B 84` | encoded | `84:9B03` | `88:D99C` | Request player contact after the state handler. |
| `88:D9A1` | `6E 80 82` | encoded | `82:806E` | `88:D9A0` | Test the same wide retirement bounds as the source. |
| `88:D9A7` | `B4 80 82` | encoded | `82:80B4` | `88:D9A6` | Refresh display status for a retained child. |
| `88:D9DE` | `07 8F 84` | encoded | `84:8F07` | `88:D9DD` | Start sequence 7, using the inherited sequence set. |
| `88:D9E3` | `EA 8E 84` | encoded | `84:8EEA` | `88:D9E2` | Advance before testing the marker. |
| `88:DA18` | `07 8F 84` | encoded | `84:8F07` | `88:DA17` | Select sequence 5. Vertical motion begins on a later dispatch. |
| `88:DA1D` | `5D 82 82` | encoded | `82:825D` | `88:DA1C` | Apply upward-positive vertical velocity only. |
| `88:DA21` | `EA 8E 84` | encoded | `84:8EEA` | `88:DA20` | Advance the active sequence. |
| `88:DA56` | `07 8F 84` | encoded | `84:8F07` | `88:DA55` | Select sequence 3. |
| `88:DA5B` | `74 81 82` | encoded | `82:8174` | `88:DA5A` | Subtract the low byte at +$1E from upward speed and the byte at +$1F from horizontal speed before integrating. |
| `88:DA5F` | `BE 91 84` | encoded | `84:91BE` | `88:DA5E` | Correct terrain after both axes move. |
| `88:DA63` | `EA 8E 84` | encoded | `84:8EEA` | `88:DA62` | Advance the sequence. |
| `88:DA9C` | `07 8F 84` | encoded | `84:8F07` | `88:DA9B` | Start sequence 4. |
| `88:DAA1` | `3E 82 82` | encoded | `82:823E` | `88:DAA0` | Integrate X alone. |
| `88:DAA5` | `BE 91 84` | encoded | `84:91BE` | `88:DAA4` | Refresh collision flags at the new position. |
| `88:DAA9` | `EA 8E 84` | encoded | `84:8EEA` | `88:DAA8` | Advance the sequence before testing flags. |
| `84:A385` | `86 90 84` | encoded | `84:9086` | `84:A384` | Read one random byte for drop selection. |
| `84:A399` | `B4 A3` | `84` | `84:A3B4` | `84:A394` | Choice 1, roll 0 through 59. Request item type 2 with subtype 2. |
| `84:A39B` | `B0 A3` | `84` | `84:A3B0` | `84:A394` | Choice 2, roll 60 through 119. Request item type 2 with subtype 0. |
| `84:A39D` | `AB A3` | `84` | `84:A3AB` | `84:A394` | Choice 3, roll 120 through 179. Request item type 1 with subtype 1. |
| `84:A39F` | `A7 A3` | `84` | `84:A3A7` | `84:A394` | Choice 4, roll 180 through 239. Request item type 1 with subtype 0. |
| `84:A3A1` | `B9 A3` | `84` | `84:A3B9` | `84:A394` | Choice 5, roll 240 through 255. Request item type 4. |
| `88:D9D1` | `02 D8` | `86` | `86:D802` | `88:D9D0` | Initial and accelerated motion descriptor. Immediate word installed at +$20 under DBR $86. |
| `88:DA0B` | `0C D8` | `86` | `86:D80C` | `88:DA0A` | Vertical descent descriptor. Immediate word installed at +$20 under DBR $86. |
| `88:DA45` | `02 D8` | `86` | `86:D802` | `88:DA44` | Restore the first descriptor after the 128-pixel threshold. Immediate word installed at +$20 under DBR $86. |
| `88:DA8F` | `16 D8` | `86` | `86:D816` | `88:DA8E` | Ground patrol descriptor. Immediate word installed at +$20 under DBR $86. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D506

Reach a nonempty regular slot.

```asm
; Source    M   X   Instruction       Interpretation
80:D506  16   8   SEP #$30          ; The regular loop has already loaded D from $0E68 or a subsequent $40-byte slot. SEP selects byte A and indexes before dispatch.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Skip inactive bytes.
80:D50C   8   8   JSR $D546         ; Save the previous coordinates before dispatch.
```

### 80:D550

Index the regular word directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D550  16   8   SEP #$20          ; Ordinary entry through $80:D546 selects A16 for previous coordinates. A direct alternate pass can enter here with A8.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear bit 7 of the visibility byte.
80:D556   8   8   LDA $0A           ; Read the regular ID.
80:D558   8   8   ASL A             ; Double it for a program-bank word offset.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Directory $80:F8F3 selects byte offset $D0 for the source and $D4 for its child.
```

### 80:FBCF

Enter the stage source.

```asm
; Source    M   X   Instruction       Interpretation
80:FBCF   8   8   JSL $88D8A2       ; Long-call the $68 source with A8/X8 and D at its regular slot.
80:FBD3   8   8   RTS               ; Return to the regular slot loop.
```

### 88:D8A2

Perform the source state before camera retirement.

```asm
; Source    M   X   Instruction       Interpretation
88:D8A2   8   8   LDX $01           ; Phase is already an even byte offset.
88:D8A4   8   8   JSR ($D8B5,X)     ; Select setup or periodic emission from the two words at $88:D8B5.
88:D8A7   8   8   JSL $82806E       ; The retention service compares (X minus camera left plus 64) against 384 and (Y minus camera top plus 64) against 352 as unsigned words. This runs after a possible request.
88:D8AB   8   8   BCC $88:D8B1      ; Carry clear retains the source.
88:D8AD   8   8   JML $828387       ; On rejection tail-call placement rearming and clear the source slot. There is no child scan in this exit.
```

### 88:D8B1

Refresh the retained source.

```asm
; Source    M   X   Instruction       Interpretation
88:D8B1   8   8   JML $8280B4       ; The display test uses X relative to camera left from -32 through 287 and Y relative to camera top from -16 through 239. Outside this smaller rectangle the source can remain active.
```

### 88:D8B9

Apply the placement parameter and set the first period.

```asm
; Source    M   X   Instruction       Interpretation
88:D8B9   8   8   JSL $82827D       ; The common setup selects type metadata and clears motion. For $68 the bank-$86 pair at $A6B2 is $2C and $2A.
88:D8BD   8   8   LDA #$01
88:D8BF   8   8   STA $27           ; Initialize HP to 1.
88:D8C1   8   8   STA $30           ; Store 1 in the receiver suppression byte.
88:D8C3   8   8   LDA #$06
88:D8C5   8   8   STA $12           ; Set display dispatch offset 6.
88:D8C7   8   8   STZ $28           ; Clear the response row.
88:D8C9   8   8   LDA $0B           ; Read the entire placement parameter.
88:D8CB   8   8   TSB $11           ; OR the byte into the existing flags. The first placement sets bit 6. The second preserves the existing bits.
88:D8CD   8   8   LDA #$02
88:D8CF   8   8   STA $01           ; Enter phase 2.
88:D8D1   8   8   LDA #$64
88:D8D3   8   8   STA $33           ; Store 100. Setup does not decrement on this call.
88:D8D5   8   8   LDA #$06
88:D8D7   8   8   JSL $848F07       ; Start sequence 6. The periodic state makes no sequence advance call.
88:D8DB   8   8   RTS
```

### 88:D8DC

Count matching occupants globally on a zero crossing.

```asm
; Source    M   X   Instruction       Interpretation
88:D8DC   8   8   DEC $33           ; Decrement the period once per source invocation.
88:D8DE   8   8   BNE $88:D93A      ; Nonzero returns directly without scanning or reloading.
88:D8E0   8   8   REP #$30          ; Use word indexes and a word accumulator for occupancy.
88:D8E2  16  16   LDY #$0000        ; Clear the 16-bit match count.
88:D8E5  16  16   LDX #$0E68        ; Begin at the first regular slot.
88:D8E8  16  16   LDA $0000,X
88:D8EB  16  16   BEQ $88:D8F9      ; Skip a zero activity and phase word.
88:D8ED  16  16   SEP #$20
88:D8EF   8  16   LDA $000A,X
88:D8F2   8  16   CMP #$6A          ; Compare only the ID byte with $6A.
88:D8F4   8  16   REP #$20
88:D8F6  16  16   BNE $88:D8F9      ; REP changed the accumulator width but preserved the compare result. Skip nonmatches.
88:D8F8  16  16   INY               ; Increment Y once per match, independent of proximity and origin.
88:D8F9  16  16   TXA
88:D8FA  16  16   CLC
88:D8FB  16  16   ADC #$0040        ; Step by $40 bytes.
88:D8FE  16  16   TAX
88:D8FF  16  16   CMP #$1228
88:D902  16  16   BCC $88:D8E8      ; Stop at $1228 exclusive after 15 slots.
88:D904  16  16   SEP #$20
88:D906   8  16   CPY #$0003        ; Compare the full count with three.
88:D909   8  16   BCS $88:D934      ; At least three skips allocation but still reloads the timer.
88:D90B   8  16   JSL $828321       ; Call the first-free regular allocator. Z set returns the slot in 16-bit X with byte A.
```

### 88:D90F

Copy an independent child and reset the period on every due path.

```asm
; Source    M   X   Instruction       Interpretation
88:D90F   8  16   BNE $88:D934      ; Allocation failure takes the same reload as the population cap.
88:D911   8  16   INC $0000,X       ; Increment the low activity byte of a free zero word. Phase stays zero. A slot above the current D may run later in this regular pass, while an earlier slot has already been scanned.
88:D914   8  16   LDA #$6A
88:D916   8  16   STA $000A,X       ; Assign regular ID $6A.
88:D919   8  16   LDA $18
88:D91B   8  16   STA $0018,X       ; Copy source +$18.
88:D91E   8  16   LDA $16
88:D920   8  16   STA $0016,X       ; Inherit the sequence set instead of looking up a new one by $6A.
88:D923   8  16   LDA $11
88:D925   8  16   STA $0011,X       ; Copy live flags, including facing bit 6. No subtype or owner is assigned.
88:D928   8  16   REP #$20
88:D92A  16  16   LDA $05
88:D92C  16  16   STA $0005,X       ; Copy integer X without the fraction at +$04.
88:D92F  16  16   LDA $08
88:D931  16  16   STA $0008,X       ; Copy integer Y without the fraction at +$07.
88:D934  16  16   SEP #$30          ; Success arrives A16/X16. A capped or full pool arrives A8/X16. Restore both widths to eight.
88:D936   8   8   LDA #$64
88:D938   8   8   STA $33           ; Reload decimal 100 even if no child was created.
88:D93A   8   8   RTS               ; Earlier nonzero countdowns branch directly here.
```

### 80:FBD9

Dispatch the independent child.

```asm
; Source    M   X   Instruction       Interpretation
80:FBD9   8   8   JSL $88D93B       ; Call the $6A controller with the new regular slot in D.
80:FBDD   8   8   RTS               ; Return to the enemy loop.
```

### 88:D93B

Run child state and inspect weapon results.

```asm
; Source    M   X   Instruction       Interpretation
88:D93B   8   8   LDX $01
88:D93D   8   8   JSR ($D9AA,X)     ; Five bank-local words select the motion handler.
88:D940   8   8   LDA $34
88:D942   8   8   TSB $11           ; Restore saved attribute bits before processing weapons.
88:D944   8   8   JSL $849B43       ; Run the common weapon receiver. Its result distinguishes no hit, a positive response and a negative result.
88:D948   8   8   BEQ $88:D99C      ; Zero goes straight to player contact.
88:D94A   8   8   BPL $88:D998      ; A positive response clears the low attribute mask before contact.
88:D94C   8   8   JSL $84A4AB       ; On a negative result request the common destruction effect at the unadjusted position.
88:D950   8   8   LDA $11
88:D952   8   8   AND #$40
88:D954   8   8   BNE $88:D972      ; Bit 6 set selects positive X for the drop correction.
88:D956   8   8   LDA $02
88:D958   8   8   CMP #$02          ; Test the auxiliary byte at +$02, distinct from the motion step.
88:D95A   8   8   REP #$20
88:D95C  16   8   BCS $88:D968      ; At least 2 uses six pixels. REP retained comparison carry.
88:D95E  16   8   LDA $05
88:D960  16   8   SEC
88:D961  16   8   SBC #$000A
88:D964  16   8   STA $05           ; For clear facing and +$02 below 2 subtract ten pixels.
88:D966  16   8   BRA $88:D98C      ; Join the drop request.
```

### 88:D968

Use the shorter negative drop offset.

```asm
; Source    M   X   Instruction       Interpretation
88:D968  16   8   LDA $05
88:D96A  16   8   SEC
88:D96B  16   8   SBC #$0006
88:D96E  16   8   STA $05           ; Subtract six integer pixels.
88:D970  16   8   BRA $88:D98C      ; Join the drop request.
```

### 88:D972

Choose the positive drop offset.

```asm
; Source    M   X   Instruction       Interpretation
88:D972   8   8   LDA $02
88:D974   8   8   CMP #$02
88:D976   8   8   REP #$20
88:D978  16   8   BCS $88:D984      ; A value at least 2 takes the short offset.
88:D97A  16   8   LDA $05
88:D97C  16   8   CLC
88:D97D  16   8   ADC #$000A
88:D980  16   8   STA $05           ; Otherwise add ten pixels.
88:D982  16   8   BRA $88:D98C      ; Join the common request.
```

### 88:D984

Select drop row 5 and retire the child.

```asm
; Source    M   X   Instruction       Interpretation
88:D984  16   8   LDA $05
88:D986  16   8   CLC
88:D987  16   8   ADC #$0006
88:D98A  16   8   STA $05           ; Add six pixels in the short positive case.
88:D98C  16   8   SEP #$20          ; Restore byte A on all four paths.
88:D98E   8   8   LDA #$05
88:D990   8   8   JSL $84A37F       ; Call the indexed drop service with row 5. This use of RNG is separate from source spawning.
88:D994   8   8   JML $828398       ; Release the slot without touching placement state. Camera rejection also jumps directly here.
```

### 88:D998

Process surviving contact and culling.

```asm
; Source    M   X   Instruction       Interpretation
88:D998   8   8   LDA #$0E
88:D99A   8   8   TRB $11           ; A positive hit result clears flag mask $0E.
88:D99C   8   8   JSL $849B03       ; Request player contact after the state handler.
88:D9A0   8   8   JSL $82806E       ; Test the same wide retirement bounds as the source.
88:D9A4   8   8   BCS $88:D994      ; Out of range skips drop and placement rearming.
88:D9A6   8   8   JML $8280B4       ; Refresh display status for a retained child.
```

### 88:D9B4

Initialize the child without the common type-setup call.

```asm
; Source    M   X   Instruction       Interpretation
88:D9B4   8   8   LDA $11
88:D9B6   8   8   AND #$0E
88:D9B8   8   8   STA $34           ; Save inherited flag mask $0E.
88:D9BA   8   8   LDA #$02
88:D9BC   8   8   STA $27           ; Set HP to 2.
88:D9BE   8   8   STA $26           ; Set contact damage to 2.
88:D9C0   8   8   LDA #$03
88:D9C2   8   8   STA $28           ; Select response row 3, relative displacement $00A0 at $86:EF3D from base $86:EF37.
88:D9C4   8   8   LDA #$04
88:D9C6   8   8   STA $12           ; Choose display offset 4.
88:D9C8   8   8   STZ $30           ; Enable the weapon check by clearing +$30.
88:D9CA   8   8   REP #$20
88:D9CC  16   8   LDA $08
88:D9CE  16   8   STA $35           ; Save integer starting Y for both distance tests.
88:D9D0  16   8   LDA #$D802
88:D9D3  16   8   STA $20           ; Install the first contact descriptor.
88:D9D5  16   8   SEP #$20
88:D9D7   8   8   LDA #$02
88:D9D9   8   8   STA $01           ; Select phase 2.
88:D9DB   8   8   LDA #$07
88:D9DD   8   8   JSL $848F07       ; Start sequence 7, using the inherited sequence set.
88:D9E1   8   8   RTS
```

### 88:D9E2

Wait for the marker and shift four pixels left if bit 6 is clear.

```asm
; Source    M   X   Instruction       Interpretation
88:D9E2   8   8   JSL $848EEA       ; Advance before testing the marker.
88:D9E6   8   8   LDA $0F
88:D9E8   8   8   BPL $88:DA1B      ; Nonnegative markers wait another call.
88:D9EA   8   8   LDA $11
88:D9EC   8   8   REP #$20
88:D9EE  16   8   AND #$0040        ; Isolate bit 6 after widening the accumulator.
88:D9F1  16   8   BNE $88:D9FD      ; A set bit selects the rightward shift.
88:D9F3  16   8   LDA $05
88:D9F5  16   8   SEC
88:D9F6  16   8   SBC #$0004
88:D9F9  16   8   STA $05           ; Subtract four from integer X.
88:D9FB  16   8   BRA $88:DA05      ; Join the descent setup.
```

### 88:D9FD

Shift right or begin vertical descent.

```asm
; Source    M   X   Instruction       Interpretation
88:D9FD  16   8   LDA $05
88:D9FF  16   8   CLC
88:DA00  16   8   ADC #$0004
88:DA03  16   8   STA $05           ; Add four pixels when bit 6 is set.
88:DA05  16   8   LDA #$FF40
88:DA08  16   8   STA $1C           ; Store upward velocity -192 subpixels. Subtraction increases Y by 0.75 pixel per update.
88:DA0A  16   8   LDA #$D80C
88:DA0D  16   8   STA $20           ; Switch the descriptor to $D80C.
88:DA0F  16   8   SEP #$20
88:DA11   8   8   LDA #$04
88:DA13   8   8   STA $01           ; Enter phase 4.
88:DA15   8   8   LDA #$05
88:DA17   8   8   JSL $848F07       ; Select sequence 5. Vertical motion begins on a later dispatch.
88:DA1B   8   8   RTS
```

### 88:DA1C

Descend to the first unsigned displacement threshold.

```asm
; Source    M   X   Instruction       Interpretation
88:DA1C   8   8   JSL $82825D       ; Apply upward-positive vertical velocity only.
88:DA20   8   8   JSL $848EEA       ; Advance the active sequence.
88:DA24   8   8   REP #$20
88:DA26  16   8   LDA $08
88:DA28  16   8   SEC
88:DA29  16   8   SBC $35           ; Subtract the stored integer starting Y with word wrap.
88:DA2B  16   8   CMP #$0080
88:DA2E  16   8   SEP #$20
88:DA30   8   8   BCC $88:DA59      ; Values below 128 continue. No terrain test runs in this phase.
88:DA32   8   8   LDA $11
88:DA34   8   8   BIT #$40          ; Test facing bit 6.
88:DA36   8   8   REP #$20
88:DA38  16   8   BNE $88:DA3F      ; REP preserves Z. A set bit chooses +256.
88:DA3A  16   8   LDA #$FF00        ; Clear selects signed -256 for X velocity.
88:DA3D  16   8   BRA $88:DA42      ; Join the common transition.
```

### 88:DA3F

Begin accelerated motion.

```asm
; Source    M   X   Instruction       Interpretation
88:DA3F  16   8   LDA #$0100
88:DA42  16   8   STA $1A           ; Write signed horizontal velocity of one pixel per update in the selected direction.
88:DA44  16   8   LDA #$D802
88:DA47  16   8   STA $20           ; Return to the original descriptor at $D802.
88:DA49  16   8   SEP #$20
88:DA4B   8   8   LDA #$40
88:DA4D   8   8   STA $1E           ; Set the vertical speed decrement to 64. This branch does not initialize the adjacent X decrement.
88:DA4F   8   8   LDA #$06
88:DA51   8   8   STA $01           ; Enter phase 6.
88:DA53   8   8   LDA #$03
88:DA55   8   8   JSL $848F07       ; Select sequence 3.
88:DA59   8   8   RTS
```

### 88:DA5A

Require both the second threshold and floor contact.

```asm
; Source    M   X   Instruction       Interpretation
88:DA5A   8   8   JSL $828174       ; Subtract the low byte at +$1E from upward speed and the byte at +$1F from horizontal speed before integrating.
88:DA5E   8   8   JSL $8491BE       ; Correct terrain after both axes move.
88:DA62   8   8   JSL $848EEA       ; Advance the sequence.
88:DA66   8   8   REP #$20
88:DA68  16   8   LDA $08
88:DA6A  16   8   SEC
88:DA6B  16   8   SBC $35           ; Compute unsigned Y minus initial integer Y after correction.
88:DA6D  16   8   CMP #$00C0
88:DA70  16   8   SEP #$20
88:DA72   8   8   BCC $88:DA9F      ; Values below 192 keep the child airborne even if the floor bit is set.
88:DA74   8   8   LDA $2B
88:DA76   8   8   BIT #$04
88:DA78   8   8   BEQ $88:DA9F      ; Distance alone is insufficient. Require contact bit 2 as well.
88:DA7A   8   8   LDA $11
88:DA7C   8   8   AND #$40
88:DA7E   8   8   REP #$20
88:DA80  16   8   BNE $88:DA89      ; Bit 6 selects the positive patrol speed.
88:DA82  16   8   LDA #$FF40
88:DA85  16   8   STA $1A           ; Otherwise store horizontal velocity -192 subpixels.
88:DA87  16   8   BRA $88:DA8E      ; Join the patrol setup.
```

### 88:DA89

Enter horizontal patrol.

```asm
; Source    M   X   Instruction       Interpretation
88:DA89  16   8   LDA #$00C0
88:DA8C  16   8   STA $1A           ; Store +192 subpixels for right-facing motion.
88:DA8E  16   8   LDA #$D816
88:DA91  16   8   STA $20           ; Switch to $D816 with different contact and terrain radii.
88:DA93  16   8   SEP #$20
88:DA95   8   8   LDA #$08
88:DA97   8   8   STA $01           ; Enter phase 8.
88:DA99   8   8   LDA #$04
88:DA9B   8   8   JSL $848F07       ; Start sequence 4.
88:DA9F   8   8   RTS
```

### 88:DAA0

Move horizontally before testing wall bits.

```asm
; Source    M   X   Instruction       Interpretation
88:DAA0   8   8   JSL $82823E       ; Integrate X alone.
88:DAA4   8   8   JSL $8491BE       ; Refresh collision flags at the new position.
88:DAA8   8   8   JSL $848EEA       ; Advance the sequence before testing flags.
88:DAAC   8   8   LDA $2B
88:DAAE   8   8   BIT #$02
88:DAB0   8   8   BNE $88:DAB7      ; Bit 1 has priority and selects rightward travel, even if bit 0 is also set.
88:DAB2   8   8   BIT #$01
88:DAB4   8   8   BNE $88:DAC5      ; Bit 0 alone selects leftward travel.
88:DAB6   8   8   RTS               ; Neither wall bit leaves both direction and phase unchanged.
```

### 88:DAB7

Turn right.

```asm
; Source    M   X   Instruction       Interpretation
88:DAB7   8   8   LDA #$40
88:DAB9   8   8   TSB $11           ; Set bit 6 without replacing the other flags.
88:DABB   8   8   REP #$20
88:DABD  16   8   LDA #$00C0
88:DAC0  16   8   STA $1A           ; Set the next X velocity to +192 subpixels.
88:DAC2  16   8   SEP #$20
88:DAC4   8   8   RTS
```

### 88:DAC5

Turn left.

```asm
; Source    M   X   Instruction       Interpretation
88:DAC5   8   8   LDA #$40
88:DAC7   8   8   TRB $11           ; Clear bit 6.
88:DAC9   8   8   REP #$20
88:DACB  16   8   LDA #$FF40
88:DACE  16   8   STA $1A           ; Set the next X velocity to -192 subpixels.
88:DAD0  16   8   SEP #$20
88:DAD2   8   8   RTS
```

### 82:8174

Resolve the two acceleration bytes used in phase 6.

```asm
; Source    M   X   Instruction       Interpretation
82:8174   8   8   PHP               ; Preserve the caller status across word arithmetic and integration.
82:8175   8   8   REP #$20
82:8177  16   8   SEC
82:8178  16   8   LDA $1E
82:817A  16   8   AND #$00FF        ; Discard the high byte of the first load.
82:817D  16   8   SBC $1C
82:817F  16   8   EOR #$FFFF
82:8182  16   8   INC A
82:8183  16   8   STA $1C           ; Store old upward speed minus unsigned +$1E.
82:8185  16   8   SEC
82:8186  16   8   LDA $1F
82:8188  16   8   AND #$00FF        ; Isolate +$1F independently of the adjacent descriptor byte.
82:818B  16   8   SBC $1A
82:818D  16   8   EOR #$FFFF
82:8190  16   8   INC A
82:8191  16   8   STA $1A           ; Store old horizontal speed minus unsigned +$1F.
82:8193  16   8   BRA $82:820B      ; The shared integrator adds X velocity and subtracts upward Y velocity, then restores the saved status.
```

### 84:A37F

Decode row 5 of the shared drop selector.

```asm
; Source    M   X   Instruction       Interpretation
84:A37F   8   8   ASL A             ; Three shifts convert index 5 into byte offset $28.
84:A380   8   8   ASL A
84:A381   8   8   ASL A
84:A382   8   8   DEC A             ; Start one byte before the row because INX precedes subtraction.
84:A383   8   8   TAX
84:A384   8   8   JSL $849086       ; Read one random byte for drop selection.
84:A388   8   8   INX
84:A389   8   8   SEC
84:A38A   8   8   SBC $BB9F,X       ; Subtract successive weights at $86:BBC7 onward under the usual data bank.
84:A38D   8   8   BCS $84:A388      ; Keep subtracting while the roll covers the full current weight.
84:A38F   8   8   TXA
84:A390   8   8   AND #$07          ; Keep the low three bits of the first index that borrowed.
84:A392   8   8   ASL A
84:A393   8   8   TAX
84:A394   8   8   JMP ($A397,X)     ; Use twice the chosen index in the bank-$84 word table. Only choices 1 through 5 have positive weight in row 5.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `XSharp.LevelSandbox/Assets/Levels/X1/12.xlevel`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp/Engine/StageProgress.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Content/EnemyContentRegistry.cs`
- `XSharp.Enemies.Common/ContentEnemyRegistration.cs`
- `XSharp.Enemies.X1/Roster.cs`
- `XSharp.Enemies.X1/Enemies/Functional/MadPecker.cs`
- `XSharp.Enemies.X1/Enemies/Functional/MadPeckerControl.cs`
- `docs/parity/native-code/x1/x1-actor-mad-pecker.md`
- `docs/parity/native-code/x1/x1-actor-creeper.md`
- `docs/parity/native-code/x1/x1-proximity.md`
- `docs/parity/native-code/x1/x1-drop-motion.md`
- `docs/parity/native-code/x1/x1-actor-missile.md`
- `XSharp.Enemies.X1/Enemies/Functional/FortressEmitter.cs`
- `XSharp.Enemies.X1/Enemies/Functional/FortressPatrolControl.cs`
- `XSharp/Engine/Entities/SnesObjectPoolController.X1Enemies.cs`
- `XSharp.Tests/X1FortressSourceTests.cs`
- `tools/parity/test_x1_fortress_emitter.py`

## Managed dispatch and local controls

The two original_object records in stage 12 use decimal ID 104. The loader calls AddObjectEvent. With enemies enabled the default factory preserves the event origin, applies the facing bit from the subtype and selects group $2C image 16. The $1E factory retains its own 14-pixel shift, player range test, six-child limit and random retry.

The $68 period starts at 100 after initialization. A pending $6A consumes one of the three places shared among sources. All regular slots participate in first-free allocation, with the inherited fractions and horizontal decrement read from the selected record. A higher slot can initialize in this sweep. A lower slot waits for the next sweep. The source can leave after a successful emission and the child runs independently.

At the first animation marker the integer X moves four pixels. The next visit starts vertical motion. An initial Y fraction below $80 takes 171 visits to reach the 128-pixel boundary. At or above $80 it takes 170. The accelerated phase subtracts retained +$1F from horizontal speed, then applies gravity before terrain correction. The patrol transition needs a corrected distance of at least 192 and bit 2 of the terrain result. In patrol bit 1 wins if both walls report contact.

The CPU controls execute $88:D8A2, $88:D93B and $88:D94C in the USA 1.0 image. Patrol tests inject the result of the common terrain call to isolate the state machine. The managed cases exercise terrain resolution with synthetic maps, the packaged event rows, slot exhaustion and adjacent bounds. These tests do not measure a full live stage.

## Open questions

- No live Snes9x run established simultaneous camera admission, the full combat sequence, the rendered sprite order or continuous slot reuse in stage 12. A fixed camera top from 1097 through 1128 inclusive retains both source origins, but this does not establish that the camera admits both on one pass.
- An alternate graphics lookup can supply bit 6 before the subtype is applied. The managed source uses the stage 12 load with that bit clear. Parameter zero cannot clear a bit already set in another load.
- The accelerated phase reads the previous horizontal decrement. Synthetic controls cover inherited values and fractions. The complete write history of other regular actor types reaching the same slot remains unmeasured.

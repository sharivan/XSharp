# X1 — Launch Octopus homing missiles in the enemy pool

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. The 13 stage streams include 581 type 3 records and no ID $08. Parent $07 has two direct records, stage $01 index 66 at $85:87B3 (7616,512) and stage $0B index 52 at $85:A44F (2496,768), both with parameter zero. The native event packages agree. The SHA-256 receipts for the body entry, homing attack and missile match the local image. In combat the parent requests enemy slots for ordinals 3,2,1,0 until the first failure. Each successful child rechecks only the low seven bits of the owner's HP before dispatch. After initialization it moves before testing steering parity. Equal bearing changes the phase without accelerating until the next call. This is a one-way transition into one of four signed acceleration paths. Weapon response precedes body contact, which precedes visibility refresh. The caller and family are established even though this missile has no direct event.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Launch Octopus D, enemy $07 | +$01 | 1 | Parent phase. Offset 4 selects combat in the $C42E word table. | `81:C429` |
| Launch Octopus D, enemy $07 | +$02 | 1 | Attack offset 4 selects the homing attack in the $C5D7 word table. | `81:C534` |
| Launch Octopus D, enemy $07 | +$03 | 1 | Homing step 0 selects the sequence, 2 waits for a nonzero marker and 4 waits for the final negative marker. | `81:C8B6`, `81:C8C3`, `81:C8DE` |
| Launch Octopus D, enemy $07 | +$05 | 2 | Parent integer X used for all four launch positions. | `81:C90B` |
| Launch Octopus D, enemy $07 | +$08 | 2 | Parent integer Y used for all four launch positions. | `81:C914` |
| Launch Octopus D, enemy $07 | +$0B | 1 | Parent parameter reused as an ordinal countdown. A full batch leaves $FF. A failed reservation leaves the first unallocated ordinal. | `81:C8DA`, `81:C8F4`, `81:C8FF`, `81:C91B` |
| Launch Octopus D, enemy $07 | +$0F | 1 | Current marker after sequence advancement. Any nonzero value releases the volley. Only bit 7 completes the attack. | `81:C8D4`, `81:C926` |
| Launch Octopus D, enemy $07 | +$27 | 1 | Owner HP seen through the child link. Both $00 and $80 are treated as owner loss. No owner field is written by the missile. | `81:CAF6`, `81:CAF8`, `81:CAFA` |
| Homing missile D, enemy $08 | +$00 | 1 | Occupied byte. The allocator searches a zero first word and the parent increments only its low byte. | `82:8326`, `81:C8EC`, `80:D508`, `82:839A` |
| Homing missile D, enemy $08 | +$01 | 1 | Even phase byte. Zero initializes, 2 steers and 4,6,8,10 retain the locked quadrant. Cleared with occupancy on retirement. | `81:CB02`, `82:827F`, `81:CBCC`, `82:839A` |
| Homing missile D, enemy $08 | +$04 | 3 | X in 16.8 units. Allocation writes only the integer at +$05. Addition includes the retained fraction and sign extension. | `81:C90D`, `82:820D`, `82:8211`, `82:821E` |
| Homing missile D, enemy $08 | +$07 | 3 | Y in 16.8 units. Allocation writes only the integer at +$08. Upward velocity is subtracted during integration. | `81:C916`, `82:8223`, `82:8227`, `82:823A` |
| Homing missile D, enemy $08 | +$0A | 1 | Enemy selector $08 in the $F8F3 family. The similarly numbered IDs in other tables have independent meanings. | `81:C8F1`, `80:D556`, `82:8285` |
| Homing missile D, enemy $08 | +$0B | 1 | Ordinal 3,2,1 or 0. Bit 0 chooses the initial side and selects which clock parity permits steering. | `81:C8F6`, `81:CB26`, `81:CB61` |
| Homing missile D, enemy $08 | +$0C | 2 | Raw owner direct-page address within $0E68..$11E8, stride $40. Indirect + Y in DBR $86 reads a low-WRAM mirror. No generational identity is stored. | `81:C8FC`, `81:CAF8` |
| Homing missile D, enemy $08 | +$0E | 1 | Incoming visibility gates both hit paths. Refresh writes $81 or zero. A zero immediately retires the missile only after an active flight update. | `80:D554`, `84:9B51`, `84:9B09`, `82:80DD`, `82:80D6`, `81:CBF6` |
| Homing missile D, enemy $08 | +$11 | 1 | Common cached attribute byte plus two with 8-bit wrap. The missile chooses its heading from the ordinal independently. | `82:829D`, `81:CB1F`, `81:CB24` |
| Homing missile D, enemy $08 | +$16 | 1 | Common set number $76 from $86:A5F2 for ID 8. | `82:828A`, `82:828D` |
| Homing missile D, enemy $08 | +$18 | 1 | Cached value from $7F8200 plus index $6A read from $86:A5F3. | `82:828F`, `82:8293`, `82:8297` |
| Homing missile D, enemy $08 | +$1A | 2 | Signed 8.8 VX. A turn replaces it after movement. A locked update applies AX before movement. | `81:CB4B`, `81:CB8A`, `81:CBA4`, `82:81E4`, `82:820F` |
| Homing missile D, enemy $08 | +$1C | 2 | Signed 8.8 upward speed VY. Positive values reduce screen Y. | `81:CB50`, `81:CB8F`, `81:CBB3`, `82:81A4`, `82:8225` |
| Homing missile D, enemy $08 | +$1E | 1 | AY magnitude is floor(abs(VY)/16) at lock. Phase chooses the sign. Helpers read a word then mask to one byte. | `82:82A7`, `81:CBC1`, `82:81D3`, `82:81D5` |
| Homing missile D, enemy $08 | +$1F | 1 | AX magnitude is floor(abs(VX)/16) at lock, range 0..32. STX is byte-sized even though A is wide. | `81:CBB0`, `81:CBB1`, `82:81DD`, `82:81DF` |
| Homing missile D, enemy $08 | +$20 | 2 | Word pointer $C6FD to the collision descriptor in DBR $86. Both offsets and both radii are four pixels. | `81:CB52`, `81:CB55` |
| Homing missile D, enemy $08 | +$22 | 2 | Previous integer X preserved by the ordinary enemy dispatcher. | `80:D54A` |
| Homing missile D, enemy $08 | +$24 | 2 | Previous integer Y preserved by the ordinary enemy dispatcher. | `80:D54E` |
| Homing missile D, enemy $08 | +$26 | 1 | Contact amount 2 before the shared target rules. | `81:CB1D` |
| Homing missile D, enemy $08 | +$27 | 1 | The missile has one HP. The weapon scan clears the high status bit first. This is distinct from the owner HP read via +$0C. | `81:CB19`, `84:9B45`, `84:9B49`, `84:9B05` |
| Homing missile D, enemy $08 | +$28 | 1 | Common weapon resistance selector 3 remains installed after initialization. | `82:8283` |
| Homing missile D, enemy $08 | +$30 | 1 | Incoming weapon cooldown. Starts clear, checked before looking up player weapons. | `82:829F`, `84:9B4D` |
| Homing missile D, enemy $08 | +$33 | 1 | Heading modulo 32. Start at 8 for right or 24 for left. Once locked the stored heading no longer changes. | `81:CB2D`, `81:CB39`, `81:CB6E`, `81:CB76`, `81:CB7A`, `81:CB80`, `81:CBC3` |
| WRAM | $0B9C | 1 | Low clock byte. Steering uses its low bit only. Odd ordinals steer on clear parity and even ordinals on set parity. | `81:CB63`, `81:CB66`, `81:CB67` |
| WRAM | $0BAD | 2 | Player integer X read after movement for the bearing. | `84:A089` |
| WRAM | $0BB0 | 2 | Player integer Y read after movement for the bearing. | `84:A08F` |
| Bearing scratch, D = 0 | +$08 | 2 | Starts as the magnitude of horizontal displacement. After sorting, holds eight times the minor displacement modulo 65536. | `84:A0A8`, `84:A0B0`, `84:A0D9`, `84:A0E6` |
| Bearing scratch, D = 0 | +$0A | 2 | Starts as the vertical magnitude, then holds successive odd multiples of the larger magnitude. | `84:A0BD`, `84:A0D6`, `84:A0FA` |
| Bearing scratch, D = 0 | +$0C | 2 | Twice the larger magnitude modulo 65536, added after each strict shortfall. | `84:A0EB`, `84:A0F8` |
| ROM, DBR $86 | $86:C6E5 | 4 | Four signed offset pairs with four-byte stride, read from the highest index down. X is the first word and Y the second. | `81:C901`, `81:C907`, `81:C910` |
| ROM, DBR $86 | $86:EE37 | 4 | Thirty-two signed horizontal and upward speed pairs. Each record occupies four bytes. Heading 0 is up, 8 right, 16 down and 24 left. | `81:CB48`, `81:CB4D`, `81:CB87`, `81:CB8C` |
| ROM, DBR $86 | $86:BB5A | 1 | Direction bytes in eight rows, stride 8. The loop permits five entries per row. Coincident positions return heading zero. | `84:A0ED`, `84:A0FC`, `84:A103` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F901` | `EA F9` | `80` | `80:F9EA` | `80:D55A` | Enemy $07. Table $F8F3 + $0E in bank $80. |
| `80:F903` | `EF F9` | `80` | `80:F9EF` | `80:D55A` | Enemy $08. Table $F8F3 + $10 in bank $80. |
| `80:F9EB` | `29 C4 81` | encoded | `81:C429` | `80:F9EA` | Boss entry for the two placed $07 records. |
| `80:F9F0` | `F6 CA 81` | encoded | `81:CAF6` | `80:F9EF` | Long operand for dynamically allocated enemy $08. |
| `81:C432` | `30 C5` | `81` | `81:C530` | `81:C42B` | Phase 4 of the parent table at $C42E. |
| `81:C5DB` | `B6 C8` | `81` | `81:C8B6` | `81:C536` | Attack 4 of the parent table at $C5D7. |
| `81:C8BB` | `C1 C8` | `81` | `81:C8C1` | `81:C8B8` | Homing step 0. Select sequence 3. |
| `81:C8BD` | `CC C8` | `81` | `81:C8CC` | `81:C8B8` | Homing step 2. Wait for a release marker. |
| `81:C8BF` | `22 C9` | `81` | `81:C922` | `81:C8B8` | Homing step 4. Wait for the end marker. |
| `81:C8CD` | `9B AC 84` | encoded | `84:AC9B` | `81:C8CC` | Face the player for the release pose. |
| `81:C8E7` | `21 83 82` | encoded | `82:8321` | `81:C8E6` | Reserve an ordinary enemy record. |
| `81:C92B` | `F7 C9` | `81` | `81:C9F7` | `81:C92A` | Resume attack selection. |
| `81:CB07` | `13 CB` | `81` | `81:CB13` | `81:CB04` | Missile phase 0. Initialize. |
| `81:CB09` | `5D CB` | `81` | `81:CB5D` | `81:CB04` | Missile phase 2. Move and steer. |
| `81:CB0B` | `D0 CB` | `81` | `81:CBD0` | `81:CB04` | Missile phase 4. Accelerate X positive, upward positive. |
| `81:CB0D` | `D6 CB` | `81` | `81:CBD6` | `81:CB04` | Missile phase 6. Accelerate X positive, upward negative. |
| `81:CB0F` | `DC CB` | `81` | `81:CBDC` | `81:CB04` | Missile phase 8. Accelerate X negative, upward negative. |
| `81:CB11` | `E2 CB` | `81` | `81:CBE2` | `81:CB04` | Missile phase 10. Accelerate X negative, upward positive. |
| `81:CAFF` | `98 83 82` | encoded | `82:8398` | `81:CAFE` | Clear only slot status words after loss of the owner. |
| `81:CB14` | `7D 82 82` | encoded | `82:827D` | `81:CB13` | Initialize ordinary enemy state and metadata. |
| `81:CB53` | `FD C6` | `86` | `86:C6FD` | `81:CB52` | Immediate word stored at +$20. Common collision code resolves it in DBR $86. |
| `81:CB5A` | `B4 80 82` | encoded | `82:80B4` | `81:CB59` | Seed visibility and return to the bridge. |
| `81:CB5E` | `0A 82 82` | encoded | `82:820A` | `81:CB5D` | Move once at the current speed. |
| `81:CB6A` | `7C A0 84` | encoded | `84:A07C` | `81:CB69` | Read a 32-direction player bearing. |
| `81:CB9C` | `07 8F 84` | encoded | `84:8F07` | `81:CB9B` | Install the requested selector after a turn. |
| `81:CBA0` | `E6 CB` | `81` | `81:CBE6` | `81:CB9F` | Join the common flight tail. |
| `81:CBD1` | `CF 81 82` | encoded | `82:81CF` | `81:CBD0` | Positive X and positive upward acceleration. |
| `81:CBD7` | `95 81 82` | encoded | `82:8195` | `81:CBD6` | Positive X and negative upward acceleration. |
| `81:CBDD` | `74 81 82` | encoded | `82:8174` | `81:CBDC` | Negative X and negative upward acceleration. |
| `81:CBE3` | `B2 81 82` | encoded | `82:81B2` | `81:CBE2` | Negative X and positive upward acceleration. |
| `81:CBE7` | `43 9B 84` | encoded | `84:9B43` | `81:CBE6` | Scan player weapons. |
| `81:CBED` | `03 9B 84` | encoded | `84:9B03` | `81:CBEC` | Check contact after a weapon miss. |
| `81:CBF3` | `B4 80 82` | encoded | `82:80B4` | `81:CBF2` | Update the visibility byte. |
| `81:CBFC` | `AB A4 84` | encoded | `84:A4AB` | `81:CBFB` | Request an impact on a nonzero weapon result. |
| `81:CC00` | `98 83 82` | encoded | `82:8398` | `81:CBFF` | Clear the missile status without chasing the parent link. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:801B

Set up the ordinary data bank.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86          ; DBR $86 supplies the absolute data tables below and mirrors low WRAM. Indexed control transfers resolve code words in the program bank.
80:801D   8   8   PHA
80:801E   8   8   PLB
```

### 80:D500

Scan the 15 enemy records in ascending address order.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68        ; First slot is $0E68.
80:D505  16   8   TCD
80:D506  16   8   SEP #$30          ; Byte accumulator and indices on dispatch.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F
80:D50C   8   8   JSR $D546         ; Only an active slot is dispatched. A child in a later slot can still initialize on this pass.
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; The direct page advances by 64 bytes.
80:D515  16   8   CMP #$1228        ; The player weapon pool begins at the exclusive upper bound.
80:D518  16   8   BCC $80:D505
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D51D

Distinguish the restricted scheduler.

```asm
; Source    M   X   Instruction       Interpretation
80:D51D   8   8   REP #$20
80:D51F  16   8   LDA #$0E68
80:D522  16   8   TCD
80:D523  16   8   SEP #$30          ; Select byte registers again.
80:D525   8   8   LDA $00
80:D527   8   8   BEQ $80:D538
80:D529   8   8   BPL $80:D530      ; Positive occupied records, including newly written 1, skip normal logic in this mode.
80:D52B   8   8   JSR $D550         ; Negative records can still enter the dispatch tail.
80:D52E   8   8   BRA $80:D538
```

### 80:D546

Dispatch both the boss and missile through the enemy table.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Store pre-update integer position before the handler runs.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24
80:D550  16   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear bit 7 of +$0E for the new pass, preserving its low visibility bit.
80:D556   8   8   LDA $0A           ; The doubled ID is the byte index.
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Read a word in program bank $80. Boss $07 and missile $08 occupy adjacent entries.
```

### 80:F9EA

Call the Launch Octopus body.

```asm
; Source    M   X   Instruction       Interpretation
80:F9EA   8   8   JSL $81C429       ; The earlier enemy ID $07 reaches the recorded boss entry.
80:F9EE   8   8   RTS
```

### 80:F9EF

Call the homing child.

```asm
; Source    M   X   Instruction       Interpretation
80:F9EF   8   8   JSL $81CAF6       ; JSL leaves the missile record in D.
80:F9F3   8   8   RTS               ; The handler or its long tail returns here before RTS resumes the slot scan.
```

### 81:C429

Select the main body phase.

```asm
; Source    M   X   Instruction       Interpretation
81:C429   8   8   LDX $01           ; The controller uses byte offsets rather than ordinal entries.
81:C42B   8   8   JMP ($C42E,X)     ; Phase 4 selects the combat handler.
```

### 81:C530

Reach the homing attack from combat.

```asm
; Source    M   X   Instruction       Interpretation
81:C530   8   8   LDA $33
81:C532   8   8   TSB $11           ; Restore the body attribute mask.
81:C534   8   8   LDX $02           ; Read the separate attack selector.
81:C536   8   8   JSR ($C5D7,X)     ; Offset 4 calls the homing branch before the body checks for weapon damage.
```

### 81:C8B6

Dispatch three homing preparation steps.

```asm
; Source    M   X   Instruction       Interpretation
81:C8B6   8   8   LDX $03           ; Read the third independent selector at +$03.
81:C8B8   8   8   JMP ($C8BB,X)     ; Use one of three words in bank $81.
```

### 81:C8C1

Select the release sequence.

```asm
; Source    M   X   Instruction       Interpretation
81:C8C1   8   8   LDA #$02
81:C8C3   8   8   STA $03           ; Arm step 2.
81:C8C5   8   8   LDA #$03
81:C8C7   8   8   JSL $848F07       ; Select sequence 3 and return without checking its marker yet.
81:C8CB   8   8   RTS
```

### 81:C8CC

Commit to a single volley on any nonzero marker.

```asm
; Source    M   X   Instruction       Interpretation
81:C8CC   8   8   JSL $84AC9B       ; Update facing. The four origins below use fixed signed offsets independently of this direction.
81:C8D0   8   8   JSL $848EEA       ; Advance before sampling the marker.
81:C8D4   8   8   LDA $0F
81:C8D6   8   8   BEQ $81:C921      ; An exact zero waits. Bit 7 alone also qualifies for release.
81:C8D8   8   8   LDA #$03
81:C8DA   8   8   STA $0B           ; Repurpose the parent parameter as a descending ordinal starting at three.
81:C8DC   8   8   LDA #$04
81:C8DE   8   8   STA $03           ; Enter the finishing step before any allocation, so failure does not cause a retry.
81:C8E0   8   8   LDA #$1E
81:C8E2   8   8   JSL $8088A2       ; Make one cue request before testing the pool.
```

### 81:C8E6

Reserve one slot at a time.

```asm
; Source    M   X   Instruction       Interpretation
81:C8E6   8   8   JSL $828321       ; First call has byte indices. A repeat may have word indices. The allocator forces both registers wide, then returns byte A and word X.
```

### 81:C8EA

Populate the missile and retain the successful prefix.

```asm
; Source    M   X   Instruction       Interpretation
81:C8EA   8  16   BNE $81:C91F      ; Nonzero means full. Leave earlier children in place and skip all remaining ordinals.
81:C8EC   8  16   INC $0000,X       ; Increment the low active byte. The zero word test also ensures phase +$01 is zero.
81:C8EF   8  16   LDA #$08
81:C8F1   8  16   STA $000A,X       ; Publish enemy ID $08 in the same pool as the boss.
81:C8F4   8  16   LDA $0B
81:C8F6   8  16   STA $000B,X       ; Copy the ordinal before decrementing it.
81:C8F9   8  16   REP #$20
81:C8FB  16  16   TDC               ; D still points to the boss. Transfer its low WRAM base as a word.
81:C8FC  16  16   STA $000C,X       ; Install the child-to-boss link. The boss keeps no reciprocal slot pointer here.
81:C8FF  16  16   LDA $0B
81:C901  16  16   AND #$0003        ; The word load includes the next parent field. Mask to the ordinal before scaling.
81:C904  16  16   ASL A
81:C905  16  16   ASL A
81:C906  16  16   TAY               ; Y is 12,8,4,0 on successive successful requests.
81:C907  16  16   LDA $C6E5,Y       ; Read signed X adjustment from the four-byte record in DBR $86.
81:C90A  16  16   CLC
81:C90B  16  16   ADC $05
81:C90D  16  16   STA $0005,X       ; Write integer X only, preserving the old fractional byte.
81:C910  16  16   LDA $C6E7,Y
81:C913  16  16   CLC
81:C914  16  16   ADC $08
81:C916  16  16   STA $0008,X       ; Write integer Y only. In order the offset pairs are (+35,+13), (-34,+13), (+53,-2), (-54,-2).
81:C919  16  16   SEP #$20
81:C91B   8  16   DEC $0B           ; Only a success consumes an ordinal.
81:C91D   8  16   BPL $81:C8E6      ; Continue through zero before decrement wraps to $FF.
```

### 81:C91F

End the allocation loop.

```asm
; Source    M   X   Instruction       Interpretation
81:C91F   8  16   SEP #$30          ; Success and failure restore both widths. The earlier zero-marker branch joins at RTS.
81:C921   8   8   RTS
```

### 81:C922

Wait for the final marker.

```asm
; Source    M   X   Instruction       Interpretation
81:C922   8   8   JSL $848EEA
81:C926   8   8   LDA $0F           ; The finishing test checks bit 7 rather than any nonzero value.
81:C928   8   8   BPL $81:C92D
81:C92A   8   8   JMP $C9F7         ; A negative marker transfers to the shared attack chooser.
```

### 81:C92D

Remain in step 4.

```asm
; Source    M   X   Instruction       Interpretation
81:C92D   8   8   RTS               ; A nonnegative marker returns without another attempt.
```

### 82:8321

Find the first free enemy word.

```asm
; Source    M   X   Instruction       Interpretation
82:8321   8   8   REP #$30
82:8323  16  16   LDX #$0E68        ; Search from the first enemy on each request.
82:8326  16  16   LDA $0000,X       ; Require both activity and phase to be zero.
82:8329  16  16   BEQ $82:833B      ; The common success path sets Z and byte A, retaining X as the destination.
82:832B  16  16   TXA
82:832C  16  16   CLC
82:832D  16  16   ADC #$0040        ; Advance by $40.
82:8330  16  16   TAX
82:8331  16  16   CPX #$1228        ; The last candidate is $11E8.
82:8334  16  16   BCC $82:8326
82:8336  16  16   SEP #$20
82:8338   8  16   LDA #$01          ; Signal failure with A=1. The caller branches before any child store.
82:833A   8  16   RTL
```

### 82:833B

Signal success with X preserved.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z together.
82:833D   8  16   RTL
```

### 81:CAF6

Test owner health before every phase, including initialization.

```asm
; Source    M   X   Instruction       Interpretation
81:CAF6   8   8   LDY #$27          ; Use a byte index of $27.
81:CAF8   8   8   LDA ($0C),Y       ; Read the word pointer in missile +$0C and add Y in DBR $86, which mirrors the boss record.
81:CAFA   8   8   AND #$7F          ; Ignore the damage status bit.
81:CAFC   8   8   BNE $81:CB02      ; No test of owner ID, generation, occupancy or phase accompanies this health gate.
81:CAFE   8   8   JML $828398       ; Zero masked HP retires the child without contact, motion or an impact request.
```

### 81:CB02

Select a missile phase.

```asm
; Source    M   X   Instruction       Interpretation
81:CB02   8   8   LDX $01           ; The byte offset comes straight from +$01.
81:CB04   8   8   JMP ($CB07,X)     ; The six bank $81 words stop before $CB13.
```

### 81:CB13

Initialize HP, contact and the odd ordinal heading.

```asm
; Source    M   X   Instruction       Interpretation
81:CB13   8   8   JSL $82827D       ; The common routine writes state 2 and resistance selector 3, and clears both velocities and acceleration bytes.
81:CB17   8   8   LDA #$01
81:CB19   8   8   STA $27           ; Set HP to one.
81:CB1B   8   8   LDA #$02
81:CB1D   8   8   STA $26           ; Set contact amount to two.
81:CB1F   8   8   LDA $11
81:CB21   8   8   CLC
81:CB22   8   8   ADC #$02          ; Add two to the initial attribute byte with carry clear.
81:CB24   8   8   STA $11
81:CB26   8   8   LDA $0B
81:CB28   8   8   LSR A             ; The ordinal low bit is the only side selector.
81:CB29   8   8   BCC $81:CB37      ; Even ordinals go to the left branch at $CB37.
81:CB2B   8   8   LDA #$08
81:CB2D   8   8   STA $33           ; Odd ordinals start at heading 8, due right.
81:CB2F   8   8   LDA #$21
81:CB31   8   8   BRA $81:CB3D      ; Jump to the common selector with A=$21. Neither side enters the four bytes at $CB33.
```

### 81:CB37

Choose the even ordinal heading.

```asm
; Source    M   X   Instruction       Interpretation
81:CB37   8   8   LDA #$18
81:CB39   8   8   STA $33           ; Heading $18 points left.
81:CB3B   8   8   LDA #$19          ; Select sequence $19.
```

### 81:CB3D

Set the starting vector and collision descriptor.

```asm
; Source    M   X   Instruction       Interpretation
81:CB3D   8   8   JSL $848F07       ; Install sequence $21 or $19 before movement begins.
81:CB41   8   8   LDA $33
81:CB43   8   8   ASL A
81:CB44   8   8   ASL A
81:CB45   8   8   TAX               ; Heading times four selects two signed words in bank $86.
81:CB46   8   8   REP #$20
81:CB48  16   8   LDA $EE37,X
81:CB4B  16   8   STA $1A           ; Initial horizontal speed is +512 or -512 subpixels per call.
81:CB4D  16   8   LDA $EE39,X
81:CB50  16   8   STA $1C           ; Initial upward speed is zero.
81:CB52  16   8   LDA #$C6FD
81:CB55  16   8   STA $20           ; Point to $86:C6FD, with offsets (4,4) and radii (4,4).
81:CB57  16   8   SEP #$20
81:CB59   8   8   JML $8280B4       ; Tail-call visibility. There is no first-call motion, contact test or immediate outside retirement.
```

### 81:CB5D

Move first and steer only on opposite parity.

```asm
; Source    M   X   Instruction       Interpretation
81:CB5D   8   8   JSL $82820A       ; Integrate the previous vector before reading the post-move position for aim.
81:CB61   8   8   LDA $0B
81:CB63   8   8   EOR $0B9C         ; XOR the ordinal with the low clock byte.
81:CB66   8   8   LSR A
81:CB67   8   8   BCC $81:CBCE      ; Equal low bits skip steering but still reach weapon and body checks.
81:CB69   8   8   JSL $84A07C       ; Get the player bearing from integer coordinates at the new position.
81:CB6D   8   8   SEC
81:CB6E   8   8   SBC $33           ; Subtract the current heading in byte mode.
81:CB70   8   8   BEQ $81:CBA2      ; Only exact equality locks the angle.
81:CB72   8   8   AND #$10          ; Use bit 4 of the wrapped difference, including a difference of exactly 16.
81:CB74   8   8   BEQ $81:CB7A
81:CB76   8   8   DEC $33           ; Step down by one when bit 4 is set.
81:CB78   8   8   BRA $81:CB7C      ; Both turns rejoin before masking.
```

### 81:CB7A

Replace the next velocity after one heading step.

```asm
; Source    M   X   Instruction       Interpretation
81:CB7A   8   8   INC $33           ; Step up by one when bit 4 is clear.
81:CB7C   8   8   LDA $33
81:CB7E   8   8   AND #$1F          ; Wrap to headings 0..31. A decrement from zero becomes 31.
81:CB80   8   8   STA $33
81:CB82   8   8   ASL A
81:CB83   8   8   ASL A
81:CB84   8   8   TAX               ; Four bytes per vector in bank $86.
81:CB85   8   8   REP #$20
81:CB87  16   8   LDA $EE37,X
81:CB8A  16   8   STA $1A           ; Store the horizontal component for the next movement.
81:CB8C  16   8   LDA $EE39,X
81:CB8F  16   8   STA $1C           ; Store the upward component.
81:CB91  16   8   SEP #$20
81:CB93   8   8   LDA $33
81:CB95   8   8   EOR #$1F          ; Invert the 5-bit index. Adjacent pairs share a selector.
81:CB97   8   8   LSR A
81:CB98   8   8   CLC
81:CB99   8   8   ADC #$15          ; The resulting selector is 21 + floor((31 - heading) / 2).
81:CB9B   8   8   JSL $848F07       ; Every turn requests selection, even when the numeric selector repeats.
81:CB9F   8   8   JMP $CBE6         ; Bypass the lock branch.
```

### 81:CBA2

Commit to fixed acceleration when aim matches.

```asm
; Source    M   X   Instruction       Interpretation
81:CBA2   8   8   REP #$20
81:CBA4  16   8   LDA $1A
81:CBA6  16   8   BPL $81:CBAC      ; Take the absolute value of the horizontal component.
81:CBA8  16   8   EOR #$FFFF
81:CBAB  16   8   INC A
81:CBAC  16   8   LSR A             ; Four shifts divide the magnitude by 16, rounding down.
81:CBAD  16   8   LSR A
81:CBAE  16   8   LSR A
81:CBAF  16   8   LSR A
81:CBB0  16   8   TAX               ; X is still a byte register. The largest result is 32.
81:CBB1  16   8   STX $1F           ; Store one horizontal magnitude byte at +$1F.
81:CBB3  16   8   LDA $1C
81:CBB5  16   8   BPL $81:CBBB      ; Take the absolute value of the upward component separately.
81:CBB7  16   8   EOR #$FFFF
81:CBBA  16   8   INC A
81:CBBB  16   8   LSR A
81:CBBC  16   8   LSR A
81:CBBD  16   8   LSR A
81:CBBE  16   8   LSR A
81:CBBF  16   8   SEP #$20
81:CBC1   8   8   STA $1E           ; Store one vertical magnitude byte at +$1E.
81:CBC3   8   8   LDA $33
81:CBC5   8   8   LSR A
81:CBC6   8   8   LSR A
81:CBC7   8   8   AND #$06          ; (heading >> 2) & 6 chooses one of four even increments.
81:CBC9   8   8   CLC
81:CBCA   8   8   ADC #$04
81:CBCC   8   8   STA $01           ; Set the phase to 4,6,8 or 10. Acceleration begins next dispatch. The current heading and vector remain in place.
```

### 81:CBCE

Join contact without changing velocity again.

```asm
; Source    M   X   Instruction       Interpretation
81:CBCE   8   8   BRA $81:CBE6      ; A skipped steering call and a new lock both continue here.
```

### 81:CBD0

Headings 0 through 7 after lock.

```asm
; Source    M   X   Instruction       Interpretation
81:CBD0   8   8   JSL $8281CF       ; Increase both horizontal and upward velocity before moving.
81:CBD4   8   8   BRA $81:CBE6
```

### 81:CBD6

Headings 8 through 15 after lock.

```asm
; Source    M   X   Instruction       Interpretation
81:CBD6   8   8   JSL $828195       ; Increase horizontal and reduce upward velocity. Heading 8 has zero vertical acceleration.
81:CBDA   8   8   BRA $81:CBE6
```

### 81:CBDC

Headings 16 through 23 after lock.

```asm
; Source    M   X   Instruction       Interpretation
81:CBDC   8   8   JSL $828174       ; Reduce both velocities. Heading 16 has zero horizontal acceleration.
81:CBE0   8   8   BRA $81:CBE6
```

### 81:CBE2

Headings 24 through 31 after lock.

```asm
; Source    M   X   Instruction       Interpretation
81:CBE2   8   8   JSL $8281B2       ; Reduce horizontal and increase upward velocity. Heading 24 accelerates left only.
```

### 81:CBE6

Resolve contacts before testing the new visibility.

```asm
; Source    M   X   Instruction       Interpretation
81:CBE6   8   8   JSL $849B43       ; The common weapon scan runs before body contact.
81:CBEA   8   8   BNE $81:CBFB      ; A nonzero result requests an impact and preempts all later checks.
81:CBEC   8   8   JSL $849B03       ; Body contact can resolve against the player or an eligible vehicle.
81:CBF0   8   8   BNE $81:CBFF      ; A successful contact silently retires the missile.
81:CBF2   8   8   JSL $8280B4       ; Refresh visibility only for survivors.
81:CBF6   8   8   LDA $0E
81:CBF8   8   8   BEQ $81:CBFF      ; Zero now retires the shot. No call to the wider camera-range helper occurs.
81:CBFA   8   8   RTL               ; A surviving active shot returns without a lifetime decrement.
```

### 81:CBFB

Retire with an impact only on the weapon branch.

```asm
; Source    M   X   Instruction       Interpretation
81:CBFB   8   8   JSL $84A4AB       ; Request the common impact effect.
81:CBFF   8   8   JML $828398       ; Body contact and visibility loss enter at the clear itself. The parent link is not a stage-placement pointer.
```

### 82:827D

Prepare shared enemy state and slot metadata.

```asm
; Source    M   X   Instruction       Interpretation
82:827D   8   8   LDA #$02
82:827F   8   8   STA $01           ; Phase 2 becomes the first movement phase.
82:8281   8   8   LDA #$03
82:8283   8   8   STA $28           ; Write resistance selector 3. This missile does not override it.
82:8285   8   8   LDA $0A
82:8287   8   8   DEC A             ; ID 8 maps to record byte offset 14.
82:8288   8   8   ASL A
82:8289   8   8   TAX
82:828A   8   8   LDA $A5E4,X       ; $86:A5F2 contains set $76.
82:828D   8   8   STA $16
82:828F   8   8   LDA $A5E5,X       ; $86:A5F3 contains cache index $6A.
82:8292   8   8   TAX
82:8293   8   8   LDA $7F8200,X
82:8297   8   8   STA $18
82:8299   8   8   LDA $7F8300,X
82:829D   8   8   STA $11           ; The missile later adds two to this attribute byte.
82:829F   8   8   STZ $30           ; Clear the local hit timer.
82:82A1   8   8   REP #$20
82:82A3  16   8   STZ $1A
82:82A5  16   8   STZ $1C
82:82A7  16   8   STZ $1E           ; This word clear resets both future acceleration bytes.
82:82A9  16   8   SEP #$20
82:82AB   8   8   RTL
```

### 84:A07C

Sample integer positions for a bearing.

```asm
; Source    M   X   Instruction       Interpretation
84:A07C   8   8   PHP               ; Preserve caller width flags for the byte result.
84:A07D   8   8   REP #$20
84:A07F  16   8   LDA $05           ; Use integer missile X and Y after the last movement.
84:A081  16   8   STA $0000
84:A084  16   8   LDA $08
84:A086  16   8   STA $0002
84:A089  16   8   LDA $0BAD         ; Use player X and Y even if body contact would route to a vehicle.
84:A08C  16   8   STA $0004
84:A08F  16   8   LDA $0BB0
84:A092  16   8   STA $0006
84:A095  16   8   BRA $84:A09A      ; The following helper begins with word A.
```

### 84:A09A

Construct the octant and slope index.

```asm
; Source    M   X   Instruction       Interpretation
84:A09A  16   8   SEP #$10
84:A09C  16   8   PHD
84:A09D  16   8   LDA #$0000
84:A0A0  16   8   TCD               ; Switch direct page to scratch at $0000.
84:A0A1  16   8   LDX #$00
84:A0A3  16   8   LDA $04
84:A0A5  16   8   SEC
84:A0A6  16   8   SBC $00           ; Subtract missile X from player X, retaining a signed word.
84:A0A8  16   8   STA $08
84:A0AA  16   8   BPL $84:A0B8
84:A0AC  16   8   EOR #$FFFF
84:A0AF  16   8   INC A
84:A0B0  16   8   STA $08
84:A0B2  16   8   TXA
84:A0B3  16   8   CLC
84:A0B4  16   8   ADC #$0020        ; A negative X displacement contributes $20 to the lookup index.
84:A0B7  16   8   TAX
84:A0B8  16   8   LDA $02
84:A0BA  16   8   SEC
84:A0BB  16   8   SBC $06           ; Compute missile Y minus player Y, positive upward.
84:A0BD  16   8   STA $0A
84:A0BF  16   8   BPL $84:A0CD
84:A0C1  16   8   EOR #$FFFF
84:A0C4  16   8   INC A
84:A0C5  16   8   STA $0A
84:A0C7  16   8   TXA
84:A0C8  16   8   CLC
84:A0C9  16   8   ADC #$0010        ; A negative upward displacement contributes $10.
84:A0CC  16   8   TAX
84:A0CD  16   8   LDA $0A
84:A0CF  16   8   CMP $08
84:A0D1  16   8   BCS $84:A0E1      ; Keep the vertical-major case on equal magnitudes.
84:A0D3  16   8   PHA
84:A0D4  16   8   LDA $08
84:A0D6  16   8   STA $0A
84:A0D8  16   8   PLA
84:A0D9  16   8   STA $08
84:A0DB  16   8   TXA
84:A0DC  16   8   CLC
84:A0DD  16   8   ADC #$0008        ; Horizontal dominance contributes $08 after swapping magnitudes.
84:A0E0  16   8   TAX
84:A0E1  16   8   LDA $08
84:A0E3  16   8   ASL A
84:A0E4  16   8   ASL A
84:A0E5  16   8   ASL A
84:A0E6  16   8   STA $08           ; Compare against eight times the smaller magnitude, using word arithmetic.
84:A0E8  16   8   LDA $0A
84:A0EA  16   8   ASL A
84:A0EB  16   8   STA $0C           ; Store twice the larger magnitude as the interval.
84:A0ED  16   8   LDY #$04          ; At most four increments occur.
84:A0EF  16   8   LDA $0A
84:A0F1  16   8   CMP $08
84:A0F3  16   8   BCS $84:A100      ; Equality stops the loop. Test successive odd multiples of the major magnitude.
84:A0F5  16   8   LDA $0A
84:A0F7  16   8   CLC
84:A0F8  16   8   ADC $0C
84:A0FA  16   8   STA $0A
84:A0FC  16   8   INX               ; Add one to the index for a strict shortfall.
84:A0FD  16   8   DEY
84:A0FE  16   8   BNE $84:A0EF
84:A100  16   8   PLD               ; Restore D before reading the direction byte.
84:A101  16   8   SEP #$20
84:A103   8   8   LDA $BB5A,X       ; DBR $86 table $BB5A has eight rows at stride 8. Only columns 0..4 are selected.
84:A106   8   8   PLP               ; Restore caller flags. The missile explicitly sets carry before subtracting the heading.
```

### 84:A107

Return the bearing.

```asm
; Source    M   X   Instruction       Interpretation
84:A107   8   8   RTL               ; For this caller A and indices are back in byte mode.
```

### 82:81CF

Apply both positive magnitudes.

```asm
; Source    M   X   Instruction       Interpretation
82:81CF   8   8   PHP
82:81D0   8   8   REP #$20
82:81D2  16   8   CLC
82:81D3  16   8   LDA $1E
82:81D5  16   8   AND #$00FF        ; Mask the next field away after a word read.
82:81D8  16   8   ADC $1C
82:81DA  16   8   STA $1C           ; Store VY + AY.
82:81DC  16   8   CLC
82:81DD  16   8   LDA $1F
82:81DF  16   8   AND #$00FF        ; This word read overlaps the collision pointer. Keep only the acceleration byte.
82:81E2  16   8   ADC $1A
82:81E4  16   8   STA $1A           ; Store VX + AX.
82:81E6  16   8   BRA $82:820B      ; Continue with word A into common movement.
```

### 82:8195

Apply positive X and negative upward acceleration.

```asm
; Source    M   X   Instruction       Interpretation
82:8195   8   8   PHP
82:8196   8   8   REP #$20
82:8198  16   8   SEC
82:8199  16   8   LDA $1E
82:819B  16   8   AND #$00FF
82:819E  16   8   SBC $1C           ; Subtract old VY from AY, then negate.
82:81A0  16   8   EOR #$FFFF
82:81A3  16   8   INC A
82:81A4  16   8   STA $1C           ; Result is VY - AY.
82:81A6  16   8   CLC
82:81A7  16   8   LDA $1F
82:81A9  16   8   AND #$00FF
82:81AC  16   8   ADC $1A
82:81AE  16   8   STA $1A           ; Store VX + AX.
82:81B0  16   8   BRA $82:820B
```

### 82:8174

Apply both negative magnitudes.

```asm
; Source    M   X   Instruction       Interpretation
82:8174   8   8   PHP
82:8175   8   8   REP #$20
82:8177  16   8   SEC
82:8178  16   8   LDA $1E
82:817A  16   8   AND #$00FF
82:817D  16   8   SBC $1C           ; Subtract old VY before negation.
82:817F  16   8   EOR #$FFFF
82:8182  16   8   INC A
82:8183  16   8   STA $1C           ; Store VY - AY.
82:8185  16   8   SEC
82:8186  16   8   LDA $1F
82:8188  16   8   AND #$00FF
82:818B  16   8   SBC $1A
82:818D  16   8   EOR #$FFFF
82:8190  16   8   INC A
82:8191  16   8   STA $1A           ; Store VX - AX.
82:8193  16   8   BRA $82:820B
```

### 82:81B2

Apply negative X and positive upward acceleration.

```asm
; Source    M   X   Instruction       Interpretation
82:81B2   8   8   PHP
82:81B3   8   8   REP #$20
82:81B5  16   8   CLC
82:81B6  16   8   LDA $1E
82:81B8  16   8   AND #$00FF
82:81BB  16   8   ADC $1C
82:81BD  16   8   STA $1C           ; Store VY + AY.
82:81BF  16   8   SEC
82:81C0  16   8   LDA $1F
82:81C2  16   8   AND #$00FF
82:81C5  16   8   SBC $1A           ; Subtract old VX before negation.
82:81C7  16   8   EOR #$FFFF
82:81CA  16   8   INC A
82:81CB  16   8   STA $1A           ; Store VX - AX.
82:81CD  16   8   BRA $82:820B
```

### 82:820A

Enter plain movement without changing velocity.

```asm
; Source    M   X   Instruction       Interpretation
82:820A   8   8   PHP               ; Push status so the four accelerated paths and this path share the same return.
```

### 82:820B

Integrate signed 8.8 speeds into 16.8 positions.

```asm
; Source    M   X   Instruction       Interpretation
82:820B  16   8   REP #$21          ; The steering path enters with byte A. Accelerated paths enter with word A. Clear carry and force word A in either case.
82:820D  16   8   LDA $04           ; Load X fraction and low integer byte.
82:820F  16   8   ADC $1A
82:8211  16   8   STA $04
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B           ; Use the speed sign and previous carry to update the high byte.
82:8219   8   8   BPL $82:821C
82:821B   8   8   DEC A
82:821C   8   8   ADC $06
82:821E   8   8   STA $06
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract the upward component from screen Y.
82:8227  16   8   STA $07
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000         ; Transfer sign and borrow into the upper Y byte.
82:823A   8   8   STA $09
82:823C   8   8   PLP               ; Each entry saved P before this common tail.
```

### 82:823D

Return with caller status.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; Missile movement starts and ends in byte mode.
```

### 84:9B43

Check the weapon scan gates.

```asm
; Source    M   X   Instruction       Interpretation
84:9B43   8   8   REP #$10
84:9B45   8  16   LDA $27
84:9B47   8  16   AND #$7F          ; Clear HP bit 7 before testing the remaining value.
84:9B49   8  16   STA $27
84:9B4B   8  16   BEQ $84:9B79
84:9B4D   8  16   LDA $30
84:9B4F   8  16   BNE $84:9B79      ; A nonzero hit timer skips the scan.
84:9B51   8  16   LDA $0E
84:9B53   8  16   BEQ $84:9B79      ; Require incoming visibility, before the new post-move visibility is calculated.
84:9B55   8  16   LDX #$1228        ; Start at the first player weapon slot.
```

### 84:9B03

Choose the body-contact target.

```asm
; Source    M   X   Instruction       Interpretation
84:9B03   8   8   REP #$10
84:9B05   8  16   LDA $27
84:9B07   8  16   BEQ $84:9B79      ; The full HP byte must be nonzero.
84:9B09   8  16   LDA $0E
84:9B0B   8  16   BEQ $84:9B3E      ; Use the incoming visibility marker.
84:9B0D   8  16   LDA $1F0C
84:9B10   8  16   BNE $84:9B3E      ; The global gate can suppress both targets.
84:9B12   8  16   LDA $0C32
84:9B15   8  16   BNE $84:9B28      ; Either nonzero player gate redirects the attempt to the vehicle path.
84:9B17   8  16   LDA $0C30
84:9B1A   8  16   BNE $84:9B28
84:9B1C   8  16   LDX #$0BA8        ; Test the player record when both gates are zero.
84:9B1F   8  16   JSL $849C0E
84:9B23   8  16   BCC $84:9B3E
84:9B25   8  16   JMP $9D07
```

### 84:9B28

Route vehicle contact.

```asm
; Source    M   X   Instruction       Interpretation
84:9B28   8  16   LDA $0E18
84:9B2B   8  16   BEQ $84:9B3E      ; Require an active vehicle.
84:9B2D   8  16   LDA $0E48
84:9B30   8  16   BNE $84:9B3E      ; Require zero vehicle cooldown.
84:9B32   8  16   LDX #$0E18
84:9B35   8  16   JSL $849C0E       ; Test the vehicle hitbox with no player retry.
84:9B39   8  16   BCC $84:9B3E
84:9B3B   8  16   JMP $9D7E
```

### 82:80B4

Compute the camera rectangle used by the missile.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020        ; Horizontal interval is -32 through 287 relative to the camera, with 16-bit wrap.
82:80C0  16   8   CMP #$0140
82:80C3  16   8   BCS $82:80D4
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010        ; Vertical interval is -16 through 239.
82:80CF  16   8   CMP #$0100
82:80D2  16   8   BCC $82:80D9      ; Both unsigned comparisons must be strictly below their limits.
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; Clear the visibility byte on failure.
82:80D8   8   8   RTL
```

### 82:80D9

Write the accepted visibility status.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20
82:80DB   8   8   LDA #$81          ; The next ordinary enemy dispatch clears the high bit, leaving one.
82:80DD   8   8   STA $0E           ; Write $81 before queue selection.
82:80DF   8   8   SEP #$30
```

### 82:8398

Clear a dynamically allocated record.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Word clear removes both occupancy and phase.
82:839C  16   8   STZ $02           ; Clear the two subordinate state bytes.
82:839E  16   8   STZ $0E           ; Clear visibility and marker. Leave +$0C, position fractions and HP untouched.
82:83A0  16   8   SEP #$20
82:83A2   8   8   RTL
```

## Sources

- `MegaEDXCore/Research/mmx1-launch-octopus.json`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `EnemyExtractor/RomImage.cs`
- `XSharp.LevelSandbox/Assets/Levels/X1/01.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X1/11.xlevel`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp.Bosses.X1/Controllers/LaunchOctopusControl.cs`
- `XSharp.Bosses.X1/Octopus.cs`
- `XSharp.Bosses.X1/OctopusShot.cs`
- `XSharp.Tests/X1LaunchOctopusControlTests.cs`
- `docs/bosses/encounters/X1-LaunchOctopus.md`
- `docs/bosses/review/X1-LaunchOctopus.md`
- `tools/parity/native_notes/x1-launch-octopus.json`

## Open questions

- The parent must enter combat, choose this attack and reach a nonzero release marker with free enemy slots. A first-free search can initialize a higher slot later in the current ordinary scan. A lower slot has already been visited. These conditions do not establish an observed four-missile encounter or the relative phase of $0B9C and Engine.FrameCounter.
- All 32 native vector pairs, their signed post-lock increments and all 1024 heading-to-bearing turn decisions agree with a static transcription of LaunchOctopusControl.Projectile. The bearing lookup also matched 19044 displacement pairs covering both axes from -64 through 64 and signed word boundary samples. No C# execution, trace replay or frame comparison was performed.
- For ordinal 3 at integer (200,120) with target (240,120), a set parity bit moves X to 202 without steering. Clear parity moves to 204 and locks. The next update adds 32 to VX before motion, yielding X 206 + 32/256 from a zero fraction. This explains the existing test after initialization. Both calculations assume no hit or cull.
- OctopusShot.OnThink requires a live, non-exploding EntityReference and positive control health. The ROM reads only owner +$27 & $7F. A recycled slot with residual HP may therefore behave differently. No live owner-reuse test was found. Both contact services also depend on the prior native visibility bit. The managed Contact body test uses the current overlap, and applies the view bounds afterward.
- The native turn path calls the selector service even when two headings share a selector, such as 10 to 11. The managed host sets the animation only when its numeric selector changes and otherwise advances it. A locked missile has no explicit sequence tick in this controller. Timing or visible differences require a separate observation.
- The four bytes at $81:CB33..CB36 are bypassed by both established initialization branches. They are excluded from decoded instructions. No path through these bytes or additional direct caller is asserted.

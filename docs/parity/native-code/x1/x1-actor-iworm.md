# X1 — Iworm emergence, terrain probes and life requests

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. Planty writes an enemy-projectile ID and stores its address at +$3A. The controller tests camera range before movement, checks weapons after movement, then refreshes terrain after player contact. Supported crawl can reverse on a side flag and step on the same tick. The floor probe extends by zero, four or six pixels depending on +$2F and $1F1C. The rare variant requests a life directly. An exhaustive arithmetic check of all 256 ordinary drop bytes also found two life outcomes, $FE and $FF. The native pickup attempt can still fail for lack of capacity. All findings are static.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Iworm projectile direct page | +$00 | 1 | Projectile active byte. The directory pass visits eight records from $1428 to $15E8 inclusive in $40-byte strides. | `81:C39B`, `80:D4AB`, `82:83A5` |
| Iworm projectile direct page | +$01 | 1 | Outer byte offset 0 initializes, 2 updates, 4 clears. Entering retirement and freeing the slot occur on distinct dispatches. | `81:ABFC`, `81:AC0A`, `81:AC62`, `81:AC8C`, `82:83A5` |
| Iworm projectile direct page | +$02 | 1 | Movement offsets 0 emergence, 2 launch, 4 fall, 6 crawl. | `81:AC67`, `81:ACE5`, `81:AD01`, `81:AD68`, `81:AD97`, `81:ADEE` |
| Iworm projectile direct page | +$03 | 1 | One-time entry latch. Each transition clears this byte before the next dispatch. | `81:ACB3`, `81:ACB7`, `81:ACE7`, `81:AD03`, `81:AD1E`, `81:AD6A`, `81:AD7F`, `81:AD99`, `81:ADB5`, `81:ADF0` |
| Iworm projectile direct page | +$04 | 3 | Fractional X at +$04 and integer pixels at +$05. The parent replaces only the integer portion. | `81:C3AC`, `80:D4EB`, `81:AD27`, `81:ADBE`, `82:8211`, `82:821E` |
| Iworm projectile direct page | +$07 | 3 | Fractional Y at +$07 and integer pixels at +$08. The emergence jump subtracts eight integer pixels before the last fractional step. | `81:C3B5`, `81:ACF6`, `81:ACFB`, `82:8227`, `82:823A` |
| Iworm projectile direct page | +$0A | 1 | Projectile ID five, distinct from the Planty enemy ID. | `81:C3A0`, `80:D4F9` |
| Iworm projectile direct page | +$11 | 1 | Bit 6 mirrors the X center. Spin toggles it independently of velocity. Crawl resets it from player position then toggles it on side contact. | `81:AC23`, `81:AC78`, `81:AD13`, `81:AD78`, `81:ADAE`, `81:ADDA`, `81:AE0C`, `84:92BE` |
| Iworm projectile direct page | +$12 | 1 | Initialized to six. On the eighth launch motion it becomes two. The crawl word XOR preserves this byte. Its downstream display meaning is unresolved. | `81:AC27`, `81:AD5C`, `81:AE0C` |
| Iworm projectile direct page | +$1A | 2 | Signed horizontal subpixels per update. Launch writes +/-512, crawl writes +/-128 and a side hit negates the word. | `81:ACE9`, `81:AD39`, `81:ADD0`, `81:AE05`, `82:8191` |
| Iworm projectile direct page | +$1C | 2 | Signed upward velocity in 1/256 pixels per update. Emergence +32, launch +768, fall entry zero. Crawl integrates X alone. | `81:ACC8`, `81:AD3E`, `81:AD81`, `81:AD83`, `82:8183`, `84:91E5` |
| Iworm projectile direct page | +$1E | 1 | Unsigned downward acceleration 64 subpixels per movement update squared. | `81:AC2F`, `82:8178` |
| Iworm projectile direct page | +$1F | 1 | Unsigned horizontal subtraction applied by the airborne helper. Launch explicitly zeros it. Early parent loss bypasses that store. | `81:AD4A`, `82:8186` |
| Iworm projectile direct page | +$20 | 2 | Data-bank descriptor offset $C0B2. Combat center (-2,-1) with radii (7,7). Terrain uses separate bytes beginning at descriptor +5. | `81:AC36`, `84:91C2`, `84:92B9`, `84:925B` |
| Iworm projectile direct page | +$22 | 4 | Pre-dispatch integer X and Y words. Actual integer displacement participates in wall and vertical probe selection. | `80:D4ED`, `80:D4F1`, `84:92B1`, `84:91EF` |
| Iworm projectile direct page | +$27 | 1 | Two initial health points in the low seven bits. Weapon resolution strips the high bit before checking health. | `81:AC0E`, `81:AC84`, `84:9B49` |
| Iworm projectile direct page | +$28 | 1 | Weapon receiver row one or five selected once from the sign bit of $0C2B. | `81:AC14`, `81:AC1D` |
| Iworm projectile direct page | +$2B | 1 | Prior terrain flags. Bit 2 means support. Bits 0 and 1 form a combined reversal test after support has been confirmed. | `81:AD8F`, `81:ADE6`, `81:ADF9`, `84:91D3` |
| Iworm projectile direct page | +$2F | 1 | Nonzero disables the floor extension. Zero on landing allows four or six additional pixels. Leaving the floor stores four. | `81:AC29`, `81:AD9B`, `81:ADF2`, `84:924F` |
| Iworm projectile direct page | +$30 | 1 | Weapon suppression, set to 33 on emergence entry, explicitly cleared on either exit. The independent countdown is at +$39. | `81:AC2B`, `81:ACBD`, `81:ACED`, `81:AD05`, `84:9B4D` |
| Iworm projectile direct page | +$37 | 1 | Eight-tick spin countdown in air. Temporarily a facing mask during launch setup and retained as that mask in crawl. Word BIT at +$36 tests its bit 6. | `81:ACC1`, `81:AD07`, `81:AD2D`, `81:AD32`, `81:AD44`, `81:AD6C`, `81:ADA2`, `81:ADC4`, `81:ADC9`, `81:ADF6` |
| Iworm projectile direct page | +$38 | 1 | Variant offset zero or three. A low RNG byte of ten selects three and makes death request a life without the normal row draw. | `81:AC3A`, `81:AC46`, `81:AC92`, `81:ACCF`, `81:AD4F`, `81:AD88`, `81:ADDF` |
| Iworm projectile direct page | +$39 | 1 | Emergence countdown of 33, later a separate launch countdown of eight. Native decrement continues through zero while ascending. | `81:ACBB`, `81:ACF0`, `81:AD48`, `81:AD56` |
| Iworm projectile direct page | +$3A | 2 | Parent address in the low WRAM mirror. Planty stores its own D. The child reads only low-seven-bit health at that address plus $27 during emergence. | `81:C3B9`, `81:ACD8`, `81:ACDA` |
| ROM data bank $86 | $C0B2 | 10 | Two groups of five bytes. The terrain group contains signed center (-2,-1), radii (7,7) and side inset 4. The terrain half is a distinct read from the combat coordinates. | `81:AC33`, `84:92BB`, `84:92CA`, `84:92D5`, `84:92E9`, `84:9261` |
| ROM data bank $86 | $BBA7 | 8 | Row one weights 158, 32, 32, 16, 16, 2, 0, 0. The last two buckets are unreachable for this row. | `84:A38A`, `84:A38D`, `84:A394` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:C396` | `58 83 82` | encoded | `82:8358` | `81:C395` | Projectile pool, eight 64-byte records. |
| `80:D4B0` | `E9 D4` | `80` | `80:D4E9` | `80:D4AF` | Normal projectile dispatch wrapper. |
| `80:F79D` | `0D F8` | `80` | `80:F80D` | `80:D4FD` | ID 5 indexes $F793 + 10. |
| `80:F80E` | `FC AB 81` | encoded | `81:ABFC` | `80:F80D` | Long call to the Iworm controller. |
| `81:AC02` | `08 AC` | `81` | `81:AC08` | `81:ABFE` | Phase 0. Initialize. |
| `81:AC04` | `5A AC` | `81` | `81:AC5A` | `81:ABFE` | Phase 2. Run and test contacts. |
| `81:AC06` | `19 AE` | `81` | `81:AE19` | `81:ABFE` | Phase 4. Clear the projectile slot. |
| `81:AC3D` | `86 90 84` | encoded | `84:9086` | `81:AC3C` | Single variant draw, independent of a later normal death roll. |
| `81:AC5B` | `6E 80 82` | encoded | `82:806E` | `81:AC5A` | Camera margin test. |
| `81:AC7B` | `43 9B 84` | encoded | `84:9B43` | `81:AC7A` | Weapon scan before player contact and terrain refresh. |
| `81:AC8F` | `AB A4 84` | encoded | `84:A4AB` | `81:AC8E` | Explosion request precedes both drop choices. |
| `81:AC97` | `F7 A3 84` | encoded | `84:A3F7` | `81:AC96` | Direct life attempt on the rare branch. |
| `81:AC9E` | `7F A3 84` | encoded | `84:A37F` | `81:AC9D` | Weighted drop row one for the ordinary variant. |
| `81:ACA3` | `03 9B 84` | encoded | `84:9B03` | `81:ACA2` | Player contact is separate from weapon eligibility. |
| `81:ACA7` | `BE 91 84` | encoded | `84:91BE` | `81:ACA6` | Refresh the terrain mask using the actor descriptor. |
| `81:ACAB` | `B3 AC` | `81` | `81:ACB3` | `81:AC69` | Movement offset 0. Emergence, selected by an even byte offset in bank $81. |
| `81:ACAD` | `1A AD` | `81` | `81:AD1A` | `81:AC69` | Movement offset 2. Aimed launch, selected by an even byte offset in bank $81. |
| `81:ACAF` | `7B AD` | `81` | `81:AD7B` | `81:AC69` | Movement offset 4. Fall, selected by an even byte offset in bank $81. |
| `81:ACB1` | `B1 AD` | `81` | `81:ADB1` | `81:AC69` | Movement offset 6. Crawl, selected by an even byte offset in bank $81. |
| `81:AD16` | `5D 82 82` | encoded | `82:825D` | `81:AD15` | Y-only integrator on every successful emergence tick. |
| `81:AD5F` | `74 81 82` | encoded | `82:8174` | `81:AD5E` | Two-axis acceleration and movement during launch. |
| `81:AD9F` | `74 81 82` | encoded | `82:8174` | `81:AD9E` | Unsupported fall update. |
| `81:AE11` | `3E 82 82` | encoded | `82:823E` | `81:AE10` | Horizontal-only crawl integration. |
| `81:AE1A` | `A3 83 82` | encoded | `82:83A3` | `81:AE19` | Shared projectile release. |
| `84:91D6` | `AC 92` | `84` | `84:92AC` | `84:91D5` | Horizontal displacement and descriptor probes. |
| `84:91D9` | `ED 91` | `84` | `84:91ED` | `84:91D8` | Vertical comparison with the pre-movement snapshot. |
| `84:9273` | `C4 95` | `84` | `84:95C4` | `84:9272` | The first floor probe consumes the low seven scratch bits. |
| `84:A385` | `86 90 84` | encoded | `84:9086` | `84:A384` | Normal deaths advance the RNG here. The rare path skips this draw. |
| `84:A397` | `BF A3` | `84` | `84:A3BF` | `84:A394` | Row one unsigned samples 0..157, no item. |
| `84:A399` | `B4 A3` | `84` | `84:A3B4` | `84:A394` | Row one unsigned samples 158..189, kind 2 subtype 2. |
| `84:A39B` | `B0 A3` | `84` | `84:A3B0` | `84:A394` | Row one unsigned samples 190..221, kind 2 subtype 0. |
| `84:A39D` | `AB A3` | `84` | `84:A3AB` | `84:A394` | Row one unsigned samples 222..237, kind 1 subtype 1. |
| `84:A39F` | `A7 A3` | `84` | `84:A3A7` | `84:A394` | Row one unsigned samples 238..253, kind 1 subtype 0. |
| `84:A3A1` | `B9 A3` | `84` | `84:A3B9` | `84:A394` | Row one unsigned samples 254..255, life request. |
| `84:A3BA` | `F7 A3` | `84` | `84:A3F7` | `84:A3B9` | Near jump to the life allocation attempt. |
| `84:A3F8` | `B9 82 82` | encoded | `82:82B9` | `84:A3F7` | Pickup allocation scans 16 records at $1628 with stride $30. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:C395

Locate the Planty reservation call.

```asm
; Source    M   X   Instruction       Interpretation
81:C395   8   8   JSL $828358       ; The parent requests a projectile. The allocator returns byte A and a word slot index with Z set for success.
```

### 81:C399

Establish the child ID, integer spawn position and parent link.

```asm
; Source    M   X   Instruction       Interpretation
81:C399   8  16   BNE $81:C3BE      ; A nonzero allocator result skips initialization.
81:C39B   8  16   INC $0000,X       ; Increment the free record active byte.
81:C39E   8  16   LDA #$05
81:C3A0   8  16   STA $000A,X       ; Set enemy-projectile ID 5.
81:C3A3   8  16   LDA $18
81:C3A5   8  16   STA $0018,X       ; Copy the parent parameter at +$18.
81:C3A8   8  16   REP #$20
81:C3AA  16  16   LDA $05
81:C3AC  16  16   STA $0005,X       ; Write integer X only. The slot fraction is not replaced.
81:C3AF  16  16   LDA $08
81:C3B1  16  16   SEC
81:C3B2  16  16   SBC #$0006
81:C3B5  16  16   STA $0008,X       ; Write integer Y six pixels above Planty.
81:C3B8  16  16   TDC               ; Transfer the parent direct-page base as a word.
81:C3B9  16  16   STA $003A,X       ; Save the address at child +$3A, distinct from the common +$0C link.
81:C3BC  16  16   SEP #$20
81:C3BE   8  16   SEP #$20          ; A returns to byte width on either path. The parent still has word indices.
81:C3C0   8  16   RTS
```

### 80:D4A3

Visit the enemy-projectile records.

```asm
; Source    M   X   Instruction       Interpretation
80:D4A3   8   8   REP #$20
80:D4A5  16   8   LDA #$1428        ; The first slot starts at $1428.
80:D4A8  16   8   TCD               ; Select the current record as D.
80:D4A9  16   8   SEP #$30          ; Each dispatch begins with byte A and indices.
80:D4AB   8   8   LDA $00
80:D4AD   8   8   BEQ $80:D4B2      ; Skip zero occupancy.
80:D4AF   8   8   JSR $D4E9         ; Call the position snapshot and ID dispatcher.
80:D4B2   8   8   REP #$21          ; Clear carry and normalize the accumulator width.
80:D4B4  16   8   TDC
80:D4B5  16   8   ADC #$0040        ; Each slot uses $40 bytes.
80:D4B8  16   8   CMP #$1628
80:D4BB  16   8   BCC $80:D4A8      ; Stop before $1628, so the last record starts at $15E8.
80:D4BD  16   8   SEP #$30
80:D4BF   8   8   RTS
```

### 80:D4E9

Save the previous integer position, then route by ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D4E9   8   8   REP #$20
80:D4EB  16   8   LDA $05
80:D4ED  16   8   STA $22           ; Snapshot integer X in +$22.
80:D4EF  16   8   LDA $08
80:D4F1  16   8   STA $24           ; Snapshot integer Y in +$24.
80:D4F3  16   8   SEP #$20          ; Restore byte A.
80:D4F5   8   8   LDA #$80
80:D4F7   8   8   TRB $0E           ; Clear bit 7 of the display state.
80:D4F9   8   8   LDA $0A           ; Read the child ID set by Planty.
80:D4FB   8   8   ASL A
80:D4FC   8   8   TAX
80:D4FD   8   8   JMP ($F793,X)     ; Index little-endian words with twice the byte ID. The directory and destination are in program bank $80.
```

### 80:F80D

Call Iworm across banks.

```asm
; Source    M   X   Instruction       Interpretation
80:F80D   8   8   JSL $81ABFC       ; The child direct page and byte widths survive this bridge.
80:F811   8   8   RTS               ; Return to the projectile loop.
```

### 81:ABFC

Dispatch the lifetime phase.

```asm
; Source    M   X   Instruction       Interpretation
81:ABFC   8   8   LDX $01           ; Read even byte offsets 0, 2 or 4.
81:ABFE   8   8   JSR ($AC02,X)     ; Call one of three word targets in program bank $81.
81:AC01   8   8   RTL               ; Return to the bank $80 veneer.
```

### 81:AC08

Choose the variant and install the body before any movement dispatch.

```asm
; Source    M   X   Instruction       Interpretation
81:AC08   8   8   LDA #$02
81:AC0A   8   8   STA $01           ; Select active phase 2 for the next dispatch.
81:AC0C   8   8   LDA #$02
81:AC0E   8   8   STA $27           ; Set health to two.
81:AC10   8   8   LDA #$01
81:AC12   8   8   STA $26           ; Initialize contact damage to one.
81:AC14   8   8   STA $28           ; Initial weapon receiver row is one.
81:AC16   8   8   LDA $0C2B
81:AC19   8   8   BPL $81:AC1F      ; Keep row one if bit 7 of $0C2B is clear.
81:AC1B   8   8   LDA #$05
81:AC1D   8   8   STA $28           ; A set sign bit substitutes row five.
81:AC1F   8   8   LDA $7F8304
81:AC23   8   8   STA $11           ; Load actor flags from the bank $7F parameter.
81:AC25   8   8   LDA #$06
81:AC27   8   8   STA $12           ; Set +$12 to six. Flight changes this byte on its eighth movement update.
81:AC29   8   8   STA $2F           ; Set the floor probe control byte to six.
81:AC2B   8   8   STZ $30           ; Clear weapon suppression before emergence entry.
81:AC2D   8   8   LDA #$40
81:AC2F   8   8   STA $1E           ; Install downward acceleration $40.
81:AC31   8   8   REP #$10          ; Widen X for the descriptor offset only.
81:AC33   8  16   LDX #$C0B2
81:AC36   8  16   STX $20           ; Write $C0B2 at +$20. With DBR $86 this addresses both combat and terrain data.
81:AC38   8  16   SEP #$10          ; Return to byte indices.
81:AC3A   8   8   STZ $38           ; Normal variant contributes zero to all selectors.
81:AC3C   8   8   JSL $849086       ; Advance the shared generator once.
81:AC40   8   8   CMP #$0A
81:AC42   8   8   BNE $81:AC48      ; Only a low byte exactly equal to decimal ten takes the alternate branch.
81:AC44   8   8   LDA #$03
81:AC46   8   8   STA $38           ; Variant three changes the selectors and the lethal drop path.
81:AC48   8   8   JSL $8280B4       ; Request the common display update.
81:AC4C   8   8   LDA #$0B
81:AC4E   8   8   STA $16           ; Set the local script group to $0B.
81:AC50   8   8   LDA #$02
81:AC52   8   8   CLC
81:AC53   8   8   ADC $38
81:AC55   8   8   JSL $848F07       ; Select script 2 or 5. This dispatch returns before the movement entry latch is set.
81:AC59   8   8   RTS
```

### 81:AC5A

Retire outside the camera margin without a kill reward.

```asm
; Source    M   X   Instruction       Interpretation
81:AC5A   8   8   JSL $82806E       ; Check current coordinates before movement.
81:AC5E   8   8   BCC $81:AC67      ; Carry clear enters movement. Carry set bypasses movement, contact, explosion and drop.
81:AC60   8   8   LDA #$04
81:AC62   8   8   STA $01           ; Select retirement phase four.
81:AC64   8   8   STZ $02           ; Clear movement offset. Occupancy is cleared only on the next dispatch.
81:AC66   8   8   RTS
```

### 81:AC67

Dispatch movement before the weapon scan, then resolve a lethal alternate variant.

```asm
; Source    M   X   Instruction       Interpretation
81:AC67   8   8   LDX $02           ; Read movement offset 0, 2, 4 or 6.
81:AC69   8   8   JSR ($ACAB,X)     ; The movement return always resumes at the display update, including entry ticks with no integration.
81:AC6C   8   8   JSL $8280B4       ; Refresh the display state before checking weapons.
81:AC70   8   8   LDA $11
81:AC72   8   8   AND #$C0          ; Keep bits 6 and 7, then OR in the loaded parameter.
81:AC74   8   8   ORA $7F8304
81:AC78   8   8   STA $11           ; Write the merged flags.
81:AC7A   8   8   JSL $849B43       ; Scan eligible player attacks. Emergence can suppress this scan using +$30.
81:AC7E   8   8   BEQ $81:ACA2      ; A zero result proceeds directly to player contact and terrain.
81:AC80   8   8   LDA #$0E
81:AC82   8   8   TRB $11           ; Clear bits 1 through 3 after a reported hit.
81:AC84   8   8   LDA $27
81:AC86   8   8   AND #$7F
81:AC88   8   8   BNE $81:ACA2      ; Any remaining low-seven-bit health still runs contact and terrain.
81:AC8A   8   8   LDA #$04
81:AC8C   8   8   STA $01           ; Select delayed retirement before the death requests.
81:AC8E   8   8   JSL $84A4AB       ; Request the common centered explosion first.
81:AC92   8   8   LDX $38
81:AC94   8   8   BEQ $81:AC9B      ; Variant zero takes the normal weighted drop.
81:AC96   8   8   JSL $84A3F7       ; Variant three requests the life slot directly, bypassing row selection.
81:AC9A   8   8   RTS
```

### 81:AC9B

Roll a fresh byte for a normal Iworm death.

```asm
; Source    M   X   Instruction       Interpretation
81:AC9B   8   8   LDA #$01          ; Pass drop row one.
81:AC9D   8   8   JSL $84A37F       ; Row one can also request a life, for low bytes $FE and $FF only.
81:ACA1   8   8   RTS
```

### 81:ACA2

Run the surviving contact and terrain passes in order.

```asm
; Source    M   X   Instruction       Interpretation
81:ACA2   8   8   JSL $849B03       ; The player contact service follows the weapon test, even when the suppression byte excluded weapon hits.
81:ACA6   8   8   JSL $8491BE       ; Refresh the terrain flags after movement. The next movement update tests the previous result.
81:ACAA   8   8   RTS
```

### 81:ACB3

Initialize emergence without checking parent health yet.

```asm
; Source    M   X   Instruction       Interpretation
81:ACB3   8   8   LDX $03
81:ACB5   8   8   BNE $81:ACD6      ; A nonzero latch resumes the parent-dependent phase.
81:ACB7   8   8   INC $03           ; Mark the state entered.
81:ACB9   8   8   LDA #$21
81:ACBB   8   8   STA $39           ; Load a 33-update countdown.
81:ACBD   8   8   STA $30           ; Copy 33 to the suppression byte. This routine decrements +$39 only.
81:ACBF   8   8   LDA #$08
81:ACC1   8   8   STA $37           ; Load eight for the spin cadence.
81:ACC3   8   8   REP #$20
81:ACC5  16   8   LDA #$0020
81:ACC8  16   8   STA $1C           ; Set signed upward velocity +32 subpixels. No horizontal speed write occurs here.
81:ACCA  16   8   SEP #$20
81:ACCC   8   8   LDA #$02
81:ACCE   8   8   CLC
81:ACCF   8   8   ADC $38
81:ACD1   8   8   JSL $848F07       ; Restart script 2 or 5 and return without movement.
81:ACD5   8   8   RTS
```

### 81:ACD6

Check only the low seven health bits through the Planty address.

```asm
; Source    M   X   Instruction       Interpretation
81:ACD6   8   8   REP #$10
81:ACD8   8  16   LDX $3A           ; Read the saved address in word X.
81:ACDA   8  16   LDA $0027,X       ; Read parent +$27 without checking parent occupancy, type or identity.
81:ACDD   8  16   AND #$7F
81:ACDF   8  16   SEP #$10          ; Shrink X. The previous AND still supplies the zero flag.
81:ACE1   8   8   BNE $81:ACF0      ; Any remaining health allows the normal emergence step.
81:ACE3   8   8   LDA #$04
81:ACE5   8   8   STA $02           ; Zero health chooses fall, bypassing the aimed launch.
81:ACE7   8   8   STZ $03           ; Reset the entry latch.
81:ACE9   8   8   STZ $1A           ; Clear the low horizontal speed byte.
81:ACEB   8   8   STZ $1B           ; Clear the high byte as well.
81:ACED   8   8   STZ $30           ; Allow weapon scans immediately. This exit performs no spin, motion or countdown decrement.
81:ACEF   8   8   RTS
```

### 81:ACF0

The final emergence step applies both a pixel offset and a fractional move.

```asm
; Source    M   X   Instruction       Interpretation
81:ACF0   8   8   DEC $39           ; Only the live-parent path decrements the 33 counter.
81:ACF2   8   8   BNE $81:AD07      ; Every nonfinal tick still spins and moves.
81:ACF4   8   8   REP #$21          ; Clear carry and widen A.
81:ACF6  16   8   LDA $08
81:ACF8  16   8   ADC #$FFF8
81:ACFB  16   8   STA $08           ; Add -8 to the integer Y word only, preserving the fraction.
81:ACFD  16   8   SEP #$20
81:ACFF   8   8   LDA #$02
81:AD01   8   8   STA $02           ; Select the launch on a future update.
81:AD03   8   8   STZ $03           ; Clear the entry latch.
81:AD05   8   8   STZ $30           ; Remove weapon suppression before this tick reaches the outer scan.
81:AD07   8   8   DEC $37
81:AD09   8   8   BNE $81:AD15      ; Only every eighth spin tick changes facing.
81:AD0B   8   8   LDA #$08
81:AD0D   8   8   STA $37           ; Reload eight after expiry.
81:AD0F   8   8   LDA $11
81:AD11   8   8   EOR #$40
81:AD13   8   8   STA $11           ; Toggle flag bit 6 without changing velocity.
81:AD15   8   8   JSL $82825D       ; Subtract upward speed from Y, including the transition tick. With no corrections the total rise is 33*32/256 + 8 = 12.125 pixels.
81:AD19   8   8   RTS
```

### 81:AD1A

Aim using integer X and reset the flight clocks.

```asm
; Source    M   X   Instruction       Interpretation
81:AD1A   8   8   LDX $03
81:AD1C   8   8   BNE $81:AD56      ; Subsequent updates enter the movement path.
81:AD1E   8   8   INC $03           ; Latch this entry.
81:AD20   8   8   REP #$20
81:AD22  16   8   LDX #$00          ; X stays eight bits even after A widens.
81:AD24  16   8   LDA $0BAD
81:AD27  16   8   CMP $05
81:AD29  16   8   BCC $81:AD2D      ; Only player X smaller than worm X keeps the left choice. Equal X chooses right.
81:AD2B  16   8   LDX #$40
81:AD2D  16   8   STX $37           ; Store the temporary facing mask at +$37.
81:AD2F  16   8   LDA #$0200
81:AD32  16   8   BIT $36           ; Word BIT at +$36 tests bit 14, which is bit 6 of the temporary high byte +$37.
81:AD34  16   8   BVS $81:AD39      ; A set V flag keeps +512. Otherwise load -512.
81:AD36  16   8   LDA #$FE00
81:AD39  16   8   STA $1A           ; Commit horizontal speed, without forcing the current spin-facing bit.
81:AD3B  16   8   LDA #$0300
81:AD3E  16   8   STA $1C           ; Set upward speed +768.
81:AD40  16   8   SEP #$20
81:AD42   8   8   LDA #$08
81:AD44   8   8   STA $37           ; Reuse +$37 as the eight-tick spin counter.
81:AD46   8   8   LDA #$08
81:AD48   8   8   STA $39           ; Set an independent eight-tick countdown.
81:AD4A   8   8   STZ $1F           ; Zero the unsigned horizontal deceleration used by the two-axis helper.
81:AD4C   8   8   LDA #$02
81:AD4E   8   8   CLC
81:AD4F   8   8   ADC $38
81:AD51   8   8   JSL $848F07       ; Restart the airborne script. Motion waits until the next dispatch.
81:AD55   8   8   RTS
```

### 81:AD56

Update the launch timer, then integrate before testing descent.

```asm
; Source    M   X   Instruction       Interpretation
81:AD56   8   8   DEC $39           ; This byte continues decrementing after zero and wraps to $FF on the ninth flight movement.
81:AD58   8   8   BNE $81:AD5E      ; Only the zero result changes +$12.
81:AD5A   8   8   LDA #$02
81:AD5C   8   8   STA $12           ; At movement eight set +$12 to two.
81:AD5E   8   8   JSL $828174       ; Apply both velocity changes, then integrate. With no corrections, upward speed is zero at movement 12 and -64 at 13.
81:AD62   8   8   LDA $1D
81:AD64   8   8   BPL $81:AD6C      ; Zero remains in launch. Only the sign bit selects fall.
81:AD66   8   8   LDA #$04
81:AD68   8   8   STA $02           ; Request the fall phase after movement.
81:AD6A   8   8   STZ $03           ; Clear its entry latch.
81:AD6C   8   8   DEC $37
81:AD6E   8   8   BNE $81:AD7A      ; Continue the spin cadence even on the transition.
81:AD70   8   8   LDA #$08
81:AD72   8   8   STA $37           ; Reload eight.
81:AD74   8   8   LDA $11
81:AD76   8   8   EOR #$40
81:AD78   8   8   STA $11           ; Flip bit 6.
81:AD7A   8   8   RTS
```

### 81:AD7B

Enter fall without an integration step.

```asm
; Source    M   X   Instruction       Interpretation
81:AD7B   8   8   LDX $03
81:AD7D   8   8   BNE $81:AD8F      ; Later updates test terrain.
81:AD7F   8   8   INC $03           ; Set the entry latch.
81:AD81   8   8   STZ $1C           ; Clear the low upward speed byte.
81:AD83   8   8   STZ $1D           ; Clear the high byte, retaining horizontal speed and the prior spin counter.
81:AD85   8   8   LDA #$02
81:AD87   8   8   CLC
81:AD88   8   8   ADC $38
81:AD8A   8   8   JSL $848F07       ; Restart script 2 or 5.
81:AD8E   8   8   RTS
```

### 81:AD8F

Consume the previous ground flag.

```asm
; Source    M   X   Instruction       Interpretation
81:AD8F   8   8   LDA $2B
81:AD91   8   8   BIT #$04
81:AD93   8   8   BEQ $81:AD9E      ; If bit 2 is clear, stay in flight.
81:AD95   8   8   LDA #$06
81:AD97   8   8   STA $02           ; Ground support selects crawl without another move.
81:AD99   8   8   STZ $03           ; Reset the entry latch.
81:AD9B   8   8   STZ $2F           ; Zero the floor probe control before the outer terrain refresh.
81:AD9D   8   8   RTS
```

### 81:AD9E

Advance unsupported fall.

```asm
; Source    M   X   Instruction       Interpretation
81:AD9E   8   8   JSL $828174       ; Apply the same helper used by launch. This path also reads +$1F when fall was entered before launch.
81:ADA2   8   8   DEC $37
81:ADA4   8   8   BNE $81:ADB0      ; A nonzero countdown preserves facing.
81:ADA6   8   8   LDA #$08
81:ADA8   8   8   STA $37           ; Reload eight.
81:ADAA   8   8   LDA $11
81:ADAC   8   8   EOR #$40
81:ADAE   8   8   STA $11           ; Toggle bit 6.
81:ADB0   8   8   RTS
```

### 81:ADB1

Aim crawl speed and facing independently of the launch direction.

```asm
; Source    M   X   Instruction       Interpretation
81:ADB1   8   8   LDX $03
81:ADB3   8   8   BNE $81:ADE6      ; A nonzero latch skips the aim step.
81:ADB5   8   8   INC $03           ; Set the entry latch.
81:ADB7   8   8   REP #$20
81:ADB9  16   8   LDX #$00
81:ADBB  16   8   LDA $0BAD
81:ADBE  16   8   CMP $05
81:ADC0  16   8   BCC $81:ADC4      ; Strictly smaller player X chooses left.
81:ADC2  16   8   LDX #$40
81:ADC4  16   8   STX $37           ; Store $00 or $40 at +$37, now a facing mask instead of a countdown.
81:ADC6  16   8   LDA #$0080
81:ADC9  16   8   BIT $36           ; Word BIT uses bit 6 of +$37 for V.
81:ADCB  16   8   BVS $81:ADD0      ; Set V selects +128 subpixels, otherwise -128.
81:ADCD  16   8   LDA #$FF80
81:ADD0  16   8   STA $1A           ; Only the horizontal velocity word is explicitly assigned here.
81:ADD2  16   8   SEP #$20
81:ADD4   8   8   LDA $11
81:ADD6   8   8   AND #$3F          ; Discard both high flag bits before adding the new facing mask.
81:ADD8   8   8   ORA $37
81:ADDA   8   8   STA $11           ; Set facing to match crawl velocity.
81:ADDC   8   8   LDA #$03
81:ADDE   8   8   CLC
81:ADDF   8   8   ADC $38
81:ADE1   8   8   JSL $848F07       ; Select crawl script 3 or 6 without moving.
81:ADE5   8   8   RTS
```

### 81:ADE6

Give a lost floor priority over a side collision.

```asm
; Source    M   X   Instruction       Interpretation
81:ADE6   8   8   LDA $2B
81:ADE8   8   8   BIT #$04
81:ADEA   8   8   BNE $81:ADF9      ; Only a supported worm checks wall bits.
81:ADEC   8   8   LDA #$04
81:ADEE   8   8   STA $02           ; Select fall with no horizontal step this tick.
81:ADF0   8   8   STZ $03           ; Reset the entry latch.
81:ADF2   8   8   STA $2F           ; A still holds four. Restore nonzero floor probe control.
81:ADF4   8   8   LDA #$08
81:ADF6   8   8   STA $37           ; Reinitialize spin to eight on this route to fall.
81:ADF8   8   8   RTS
```

### 81:ADF9

Reverse once on either wall and take the crawl step immediately.

```asm
; Source    M   X   Instruction       Interpretation
81:ADF9   8   8   BIT #$03
81:ADFB   8   8   BEQ $81:AE10      ; A clear low two-bit mask keeps the current direction.
81:ADFD   8   8   REP #$20          ; Use word A for the signed negation.
81:ADFF  16   8   LDA $1A
81:AE01  16   8   EOR #$FFFF
81:AE04  16   8   INC A
81:AE05  16   8   STA $1A           ; Complement and increment horizontal velocity, including when both side bits are set.
81:AE07  16   8   LDA $11
81:AE09  16   8   EOR #$0040        ; XOR word $0040 only changes bit 6 of +$11.
81:AE0C  16   8   STA $11           ; The accompanying high byte +$12 remains unchanged.
81:AE0E  16   8   SEP #$20
81:AE10   8   8   JSL $82823E       ; Integrate X only. Crawl does not consume the stored upward word.
81:AE14   8   8   JSL $848EEA       ; Advance the crawl script after the step.
81:AE18   8   8   RTS
```

### 81:AE19

Free the projectile on the dispatch after retirement was selected.

```asm
; Source    M   X   Instruction       Interpretation
81:AE19   8   8   JSL $8283A3       ; Clear occupancy and controller words without clearing the entire 64-byte record.
81:AE1D   8   8   RTS
```

### 82:806E

Check the camera-relative lifetime window.

```asm
; Source    M   X   Instruction       Interpretation
82:806E   8   8   REP #$20
82:8070  16   8   SEC
82:8071  16   8   LDA $05
82:8073  16   8   SBC $1E4D         ; Use current integer X minus camera X.
82:8076  16   8   CLC
82:8077  16   8   ADC #$0040
82:807A  16   8   CMP #$0180        ; After adding 64, compare as an unsigned word against 384.
82:807D  16   8   BCS $82:808C      ; Outside X returns carry set before checking Y.
82:807F  16   8   SEC
82:8080  16   8   LDA $08
82:8082  16   8   SBC $1E50         ; Compute the equivalent Y difference.
82:8085  16   8   CLC
82:8086  16   8   ADC #$0040
82:8089  16   8   CMP #$0160        ; Compare Y plus 64 against 352. In local signed coordinates X -64..319 and Y -64..287 pass.
82:808C  16   8   SEP #$20          ; Preserve comparison carry when restoring byte A.
82:808E   8   8   RTL
```

### 82:8174

Update signed speeds with unsigned byte accelerations.

```asm
; Source    M   X   Instruction       Interpretation
82:8174   8   8   PHP               ; Save the byte-mode status of either movement caller.
82:8175   8   8   REP #$20
82:8177  16   8   SEC
82:8178  16   8   LDA $1E
82:817A  16   8   AND #$00FF        ; Use only the low byte of the word at +$1E.
82:817D  16   8   SBC $1C
82:817F  16   8   EOR #$FFFF
82:8182  16   8   INC A
82:8183  16   8   STA $1C           ; The complement and increment implement upward velocity minus downward acceleration modulo 65536.
82:8185  16   8   SEC
82:8186  16   8   LDA $1F
82:8188  16   8   AND #$00FF        ; Use only +$1F, not the low byte of the descriptor.
82:818B  16   8   SBC $1A
82:818D  16   8   EOR #$FFFF
82:8190  16   8   INC A
82:8191  16   8   STA $1A           ; The same construction subtracts this unsigned quantity from signed horizontal speed.
82:8193  16   8   BRA $82:820B      ; Enter shared position integration with word A.
```

### 82:820B

Accumulate both coordinates at 1/256 pixel precision.

```asm
; Source    M   X   Instruction       Interpretation
82:820B  16   8   REP #$21          ; Clear carry before the fractional and low integer addition.
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A
82:8211  16   8   STA $04           ; Store the low 16 bits of X.
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B
82:8219   8   8   BPL $82:821C      ; A nonnegative speed needs a zero extension. Negative uses $FF.
82:821B   8   8   DEC A
82:821C   8   8   ADC $06
82:821E   8   8   STA $06           ; Commit high X with propagated carry.
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract upward velocity from Y.
82:8227  16   8   STA $07           ; Store the low 16 bits of Y.
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235      ; Use zero or $FF for the high-byte extension.
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000
82:823A   8   8   STA $09           ; Commit high Y with borrow.
82:823C   8   8   PLP               ; Restore the original caller status.
```

### 82:823D

Return after both axes.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; Launch and fall resume in byte mode.
```

### 82:83A3

Identify which projectile fields survive release.

```asm
; Source    M   X   Instruction       Interpretation
82:83A3   8   8   REP #$20
82:83A5  16   8   STZ $00           ; Zero the occupancy and phase word.
82:83A7  16   8   STZ $02           ; Zero movement and entry latch.
82:83A9  16   8   STZ $0E           ; Zero the display and script marker word.
82:83AB  16   8   STZ $2C           ; Clear +$2C and +$2D. This helper leaves the velocity words and +$1F untouched.
82:83AD  16   8   SEP #$20          ; Restore byte A.
82:83AF   8   8   RTL
```

### 84:9B43

Check the weapon suppression latch before scanning.

```asm
; Source    M   X   Instruction       Interpretation
84:9B43   8   8   REP #$10
84:9B45   8  16   LDA $27
84:9B47   8  16   AND #$7F
84:9B49   8  16   STA $27           ; Strip the high health bit.
84:9B4B   8  16   BEQ $84:9B79      ; Zero remaining health returns a zero result.
84:9B4D   8  16   LDA $30
84:9B4F   8  16   BNE $84:9B79      ; Any nonzero +$30 skips the weapon scan. This gate does not decrement the byte.
84:9B51   8  16   LDA $0E
84:9B53   8  16   BEQ $84:9B79      ; The display-state byte must also be nonzero.
```

### 84:9B79

Shared empty result for skipped weapon scans.

```asm
; Source    M   X   Instruction       Interpretation
84:9B79   8  16   SEP #$30          ; Force byte widths before loading zero.
84:9B7B   8   8   LDA #$00          ; The caller branches on the returned Z flag.
84:9B7D   8   8   RTL
```

### 84:9B03

Contrast the player contact gate used by the same worm.

```asm
; Source    M   X   Instruction       Interpretation
84:9B03   8   8   REP #$10
84:9B05   8  16   LDA $27
84:9B07   8  16   BEQ $84:9B79      ; Zero health exits.
84:9B09   8  16   LDA $0E
84:9B0B   8  16   BEQ $84:9B3E      ; An inactive display byte skips contact.
84:9B0D   8  16   LDA $1F0C
84:9B10   8  16   BNE $84:9B3E      ; The global contact lock can also skip this pass.
84:9B12   8  16   LDA $0C32
84:9B15   8  16   BNE $84:9B28      ; An alternate player state redirects to a separate path.
84:9B17   8  16   LDA $0C30
84:9B1A   8  16   BNE $84:9B28      ; A second status check uses the same alternate path.
84:9B1C   8  16   LDX #$0BA8
84:9B1F   8  16   JSL $849C0E       ; The ordinary path tests the player at $0BA8 without applying the weapon suppression byte.
84:9B23   8  16   BCC $84:9B3E      ; Carry clear means no overlap.
84:9B25   8  16   JMP $9D07         ; Carry set enters player contact processing.
```

### 84:91BE

Reset the terrain result and evaluate horizontal probes first.

```asm
; Source    M   X   Instruction       Interpretation
84:91BE   8   8   PHP
84:91BF   8   8   PHD
84:91C0   8   8   REP #$30          ; Widen A and X before indirect record access.
84:91C2  16  16   LDA $20
84:91C4  16  16   BEQ $84:91DB      ; A null descriptor exits without running terrain probes.
84:91C6  16  16   TDC
84:91C7  16  16   TAX               ; X now holds the worm direct-page base.
84:91C8  16  16   LDA #$0000
84:91CB  16  16   TCD               ; Switch D to scratch page zero.
84:91CC  16  16   STZ $14           ; Clear a scratch word used by the stationary vertical branch.
84:91CE  16  16   LDA $2B,X
84:91D0  16  16   AND #$FF00
84:91D3  16  16   STA $2B,X         ; Clear the low terrain byte while preserving +$2C.
84:91D5  16  16   JSR $92AC         ; Horizontal probes run first.
84:91D8  16  16   JSR $91ED         ; Vertical selection follows with word A and indices.
84:91DB  16  16   PLD               ; Restore the worm direct page.
84:91DC  16  16   PLP               ; Restore the original status.
```

### 84:91DD

Return after terrain refresh.

```asm
; Source    M   X   Instruction       Interpretation
84:91DD   8   8   RTL               ; Iworm returns to the outer dispatcher in byte mode.
```

### 84:92AC

Select the wall side from actual integer movement.

```asm
; Source    M   X   Instruction       Interpretation
84:92AC  16  16   REP #$30
84:92AE  16  16   LDA $05,X
84:92B0  16  16   SEC
84:92B1  16  16   SBC $22,X         ; Subtract the saved pre-movement integer X from current X.
84:92B3  16  16   STA $00
84:92B5  16  16   SEP #$20
84:92B7   8  16   BEQ $84:9305      ; No integer change skips side checks. A half-pixel crawl can therefore skip them on one of two uncorrected steps.
84:92B9   8  16   LDY $20,X         ; Load the word terrain descriptor pointer from +$20.
84:92BB   8  16   LDA $0005,Y       ; Descriptor byte five is -2 for Iworm.
84:92BE   8  16   BIT $11,X
84:92C0   8  16   BVC $84:92C5      ; Bit 6 of +$11 controls whether the signed center is negated.
84:92C2   8  16   EOR #$FF
84:92C4   8  16   INC A
84:92C5   8  16   BIT $00
84:92C7   8  16   BPL $84:92CF      ; Use the sign bit of the low displacement byte to select the side.
84:92C9   8  16   SEC
84:92CA   8  16   SBC $0007,Y       ; Leftward probe subtracts radius seven from the mirrored center.
84:92CD   8  16   BRA $84:92D3      ; Join the rightward calculation at the common store.
```

### 84:92CF

Check the side center and two inset samples.

```asm
; Source    M   X   Instruction       Interpretation
84:92CF   8  16   CLC
84:92D0   8  16   ADC $0007,Y       ; Rightward probe adds radius seven.
84:92D3   8  16   STA $29,X         ; Store the horizontal test offset.
84:92D5   8  16   LDA $0006,Y
84:92D8   8  16   STA $2A,X         ; Use Y center -1 for the first test.
84:92DA   8  16   JSR $9315         ; Call the wall probe.
84:92DD   8  16   BNE $84:9305      ; A hit skips the other samples.
84:92DF   8  16   LDY $20,X
84:92E1   8  16   LDA $0006,Y
84:92E4   8  16   SEC
84:92E5   8  16   SBC $0008,Y
84:92E8   8  16   CLC
84:92E9   8  16   ADC $0009,Y       ; Subtract seven then add inset four to get Y offset -4.
84:92EC   8  16   STA $2A,X
84:92EE   8  16   JSR $9315         ; Test the upper inset point.
84:92F1   8  16   BNE $84:9305      ; A hit ends the pass.
84:92F3   8  16   LDY $20,X
84:92F5   8  16   LDA $0006,Y
84:92F8   8  16   CLC
84:92F9   8  16   ADC $0008,Y
84:92FC   8  16   SEC
84:92FD   8  16   SBC $0009,Y       ; The lower point has offset -1 + 7 - 4 = +2.
84:9300   8  16   STA $2A,X
84:9302   8  16   JSR $9315         ; Test the final inset point.
84:9305   8  16   REP #$30          ; Return to word A and indices.
84:9307  16  16   RTS
```

### 84:91ED

Select a vertical branch using the saved integer position.

```asm
; Source    M   X   Instruction       Interpretation
84:91ED  16  16   LDA $08,X
84:91EF  16  16   CMP $24,X         ; Compare current integer Y with +$24.
84:91F1  16  16   BEQ $84:91E5      ; A tie delegates to a stored-velocity test.
84:91F3  16  16   BPL $84:9242      ; A nonnegative, nonzero difference takes the floor branch. The opposite sign enters the ceiling path outside this slice.
```

### 84:91E5

Select floor or ceiling when integer Y has not changed.

```asm
; Source    M   X   Instruction       Interpretation
84:91E5  16  16   LDA $1C,X
84:91E7  16  16   BEQ $84:91DE      ; Zero upward speed delegates to the scratch test at $91DE.
84:91E9  16  16   BPL $84:91F5      ; Positive upward speed selects ceiling checks.
84:91EB  16  16   BRA $84:9242      ; A negative stored speed selects the floor.
```

### 84:9242

Trace the three floor probes and the effect of +$2F.

```asm
; Source    M   X   Instruction       Interpretation
84:9242  16  16   SEP #$20
84:9244   8  16   LDY #$0004        ; Start with four extra vertical pixels.
84:9247   8  16   LDA $1F1C
84:924A   8  16   BEQ $84:924F      ; A zero global $1F1C retains four. Nonzero selects six.
84:924C   8  16   LDY #$0006
84:924F   8  16   LDA $2F,X
84:9251   8  16   BEQ $84:9256      ; When +$2F is zero, keep that extension.
84:9253   8  16   LDY #$0000        ; A nonzero value forces zero extension. Iworm sets it to six initially and four on leaving ground.
84:9256   8  16   TYA
84:9257   8  16   ORA #$80
84:9259   8  16   STA $08           ; Mark the first probe in scratch bit 7 while retaining the extension.
84:925B   8  16   LDY $20,X
84:925D   8  16   LDA $0006,Y
84:9260   8  16   CLC
84:9261   8  16   ADC $0008,Y       ; Descriptor Y center -1 plus radius seven gives a base offset of +6.
84:9264   8  16   STA $2A,X         ; Write the base before temporarily extending it.
84:9266   8  16   LDA $0005,Y
84:9269   8  16   BIT $11,X
84:926B   8  16   BVC $84:9270      ; Mirror the X center on flag bit 6.
84:926D   8  16   EOR #$FF
84:926F   8  16   INC A
84:9270   8  16   STA $29,X         ; Store the first X offset, -2 or +2.
84:9272   8  16   JSR $95C4         ; Test the bottom center first.
84:9275   8  16   BNE $84:92A9      ; A positive finding ends the floor pass.
84:9277   8  16   LDA $08
84:9279   8  16   AND #$7F
84:927B   8  16   STA $08           ; Clear the first-probe flag for the two side samples.
84:927D   8  16   LDY $20,X
84:927F   8  16   LDA $0005,Y
84:9282   8  16   BIT $11,X
84:9284   8  16   BVC $84:9289      ; Apply the same horizontal mirroring.
84:9286   8  16   EOR #$FF
84:9288   8  16   INC A
84:9289   8  16   SEC
84:928A   8  16   SBC $0007,Y
84:928D   8  16   STA $29,X         ; Use mirrored center minus seven.
84:928F   8  16   JSR $95C4         ; Probe the left bottom point.
84:9292   8  16   BNE $84:92A9      ; Success avoids the last sample.
84:9294   8  16   LDY $20,X
84:9296   8  16   LDA $0005,Y
84:9299   8  16   BIT $11,X
84:929B   8  16   BVC $84:92A0      ; Repeat mirroring for the other side.
84:929D   8  16   EOR #$FF
84:929F   8  16   INC A
84:92A0   8  16   CLC
84:92A1   8  16   ADC $0007,Y
84:92A4   8  16   STA $29,X         ; Use mirrored center plus seven.
84:92A6   8  16   JSR $95C4         ; Test the right bottom point.
84:92A9   8  16   REP #$30          ; Restore word A and indices for the calling sweep.
84:92AB  16  16   RTS
```

### 84:95C4

Apply the extension only while reading terrain.

```asm
; Source    M   X   Instruction       Interpretation
84:95C4   8  16   LDA $2A,X
84:95C6   8  16   PHA               ; Preserve the base Y test offset.
84:95C7   8  16   LDA $08
84:95C9   8  16   AND #$7F          ; Strip the first-probe bit.
84:95CB   8  16   CLC
84:95CC   8  16   ADC $2A,X         ; Add 0, 4 or 6 to the base +6 for sample offsets +6, +10 or +12.
84:95CE   8  16   STA $2A,X         ; Install that temporary offset.
84:95D0   8  16   JSR $90B3         ; Read the map result using the displaced probe.
84:95D3   8  16   STA $2E,X         ; Record the raw collision byte.
84:95D5   8  16   STA $18
84:95D7   8  16   AND #$3F          ; The low six bits select a terrain handler after doubling.
84:95D9   8  16   ASL A
84:95DA   8  16   XBA
84:95DB   8  16   LDA #$00
84:95DD   8  16   XBA
84:95DE   8  16   TAY
84:95DF   8  16   STY $28           ; Cache the word table index.
84:95E1   8  16   STX $2C           ; Save the actor base before restoring the original test offset.
84:95E3   8  16   PLA
84:95E4   8  16   STA $2A,X         ; Return +$2A to its base value.
84:95E6   8  16   LDX $2C
```

### 84:A37F

Resolve the normal variant drop row at death.

```asm
; Source    M   X   Instruction       Interpretation
84:A37F   8   8   ASL A             ; The incoming row is one. Three byte shifts multiply it by eight.
84:A380   8   8   ASL A
84:A381   8   8   ASL A
84:A382   8   8   DEC A             ; Predecrement the starting index to seven.
84:A383   8   8   TAX
84:A384   8   8   JSL $849086       ; Advance the shared RNG before comparing weights.
84:A388   8   8   INX               ; Start at eight. The first effective read is $86:BBA7.
84:A389   8   8   SEC
84:A38A   8   8   SBC $BB9F,X       ; Subtract weights 158, 32, 32, 16, 16 and 2 in order. These already sum to 256.
84:A38D   8   8   BCS $84:A388      ; A nonnegative unsigned remainder advances. Borrow accepts the current result.
84:A38F   8   8   TXA
84:A390   8   8   AND #$07          ; Limit the bucket to three bits.
84:A392   8   8   ASL A
84:A393   8   8   TAX
84:A394   8   8   JMP ($A397,X)     ; The six reachable outcomes dispatch through even word offsets $00..$0A in bank $84.
```

### 84:A3B9

Unify both life paths.

```asm
; Source    M   X   Instruction       Interpretation
84:A3B9   8   8   JMP $A3F7         ; Normal rolls $FE and $FF reach the same allocator as the rare variant.
```

### 84:A3F7

Reserve a life pickup independently of the projectile pool.

```asm
; Source    M   X   Instruction       Interpretation
84:A3F7   8   8   JSL $8282B9       ; Request a 48-byte record. Success is conditional on capacity and returns word X.
```

### 84:A3FB

Populate the life record only on success.

```asm
; Source    M   X   Instruction       Interpretation
84:A3FB   8  16   BNE $84:A420      ; Failure bypasses all item writes.
84:A3FD   8  16   INC $0000,X       ; Increment occupancy at the new record.
84:A400   8  16   LDA #$04
84:A402   8  16   STA $000A,X       ; Pickup kind four represents an extra life.
84:A405   8  16   REP #$20
84:A407  16  16   LDA $05
84:A409  16  16   STA $0005,X       ; Copy integer X from the dying worm.
84:A40C  16  16   LDA $08
84:A40E  16  16   STA $0008,X       ; Copy integer Y without overwriting the fraction.
84:A411  16  16   SEP #$20          ; Restore byte A. The later housekeeping is outside this review.
```

## Sources

- `docs/enemies/native/review/X1-Iworm.md`
- `docs/enemies/native/review/X1-Planty.md`
- `XSharp.Enemies.X1/Enemies/Functional/Iworm.cs`
- `XSharp.Enemies.X1/Enemies/Functional/Planty.cs`
- `XSharp.Enemies.Common/Native/OriginalAnimatedEnemy.cs`
- `XSharp.Enemies.Common/ContentEnemy.cs`
- `XSharp/Engine/Entities/Enemies/Enemy.cs`
- `XSharp.Tests/X1IwormReviewTests.cs`
- `XSharp.Tests/X1PlantyReviewTests.cs`
- `docs/parity/native-code/x1/x1-drop-motion.md`

## Open questions

- The C# Iworm inherits ContentEnemy weights of 5 small health, 5 small ammo and 90 nothing on an ordinary fresh spawn. It sets LifeUpDropOdd to zero. Enemy.DropItems reads the existing 16-bit RNG value as a fraction, whereas the native normal branch advances the generator and uses all six reachable row-one buckets. This difference is visible in source without a live drop test.
- The C# parent check also requires a live, unmarked Planty reference. The native branch tests only the current health byte at the stored address. A stale or reused slot was not reproduced. Planty.cs gates creation by the engine entity count, independently of the eight native projectile slots.
- The C# launch countdown stops at zero, while the native byte wraps on the ninth motion and has already changed +$12. The purpose of that field and any visible consequence remain unresolved. C# explicitly zeros vertical speed on crawl entry. The native entry writes only horizontal speed. Earlier terrain corrections may already have changed the upward word.
- The early parent-loss path bypasses the explicit +$1F clear. Neither the reviewed spawn nor projectile cleanup clears +$1F. Its actual prior value is unknown. No residual speed effect is claimed.
- DBR $86 is assumed from startup at $80:801B. The exact terrain responses after the sample points, overlap ordering in XSharp, slot reuse, item collection and live frame parity have not been tested.

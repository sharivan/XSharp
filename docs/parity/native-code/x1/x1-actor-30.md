# X1 — Dig Labour pickaxe timing, owner feedback and exhausted shot slots

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. BaseEngine maps type 3 ID $30 to DigLabour. The bank $85 streams and four native event packages agree on all 36 placements. Stages $03, $04, $0A and $0B have 16, 13, 3 and 4 respectively. All use subtype and match zero. Twenty-nine terminate their block and seven do not. Examples include stage $03 index 30 at $85:8AF5 (2020,2412) and stage $0B index 32 at $85:A3B2 (1232,684). Counting initialization as call 0, uninterrupted state dispatch attempts throws on calls 65 and 187. A hit reported by a linked hostile shot $14 replaces the current state with an 80-call wait using sequence 3. It can also follow a Ride Armor hit. A full hostile pool leaves X at $1628. Even that branch stores the owner's direct page at $1634 in the next pool and consumes the attack. These are static paths, conditional on scheduling, visibility and survival.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Enemy D = $0E68 + $40*n | +$00 | 1 | Active byte. Dispatch requires nonzero, as does the child callback to its recorded owner. | `80:D508`, `83:A731` |
| Enemy D = $0E68 + $40*n | +$01 | 1 | Even offsets 0, 2, 4 and 6 select initialization, wait, preparation and follow-through. Laughing uses 2. | `83:CE03`, `82:827F`, `83:CE50`, `83:CEA3`, `83:CEC4`, `83:CEDA` |
| Enemy D = $0E68 + $40*n | +$05 | 2 | Stationary integer X used both by the post-dispatch facing check and the earlier throw. | `87:9EDA`, `83:CF08`, `83:CF19` |
| Enemy D = $0E68 + $40*n | +$08 | 2 | Integer Y. Throw origin is twelve pixels above this value. | `83:CF27` |
| Enemy D = $0E68 + $40*n | +$0A | 1 | Type $30. Child impact checks the ID after following the link. | `80:D556`, `83:A72A` |
| Enemy D = $0E68 + $40*n | +$0B | 1 | Input subtype zero here. Initialization clears it. $FF is a pending impact signal from a linked shot. | `83:CE87`, `83:A738`, `83:CE40`, `83:CE46` |
| Enemy D = $0E68 + $40*n | +$0E | 1 | Prior visibility. The dispatcher clears bit 7 before the shared contact test checks the remaining byte. | `80:D554`, `84:9B09`, `83:CE56` |
| Enemy D = $0E68 + $40*n | +$11 | 1 | Bit 6 selects the side of the next throw. Bits 1..3 are hidden on the nonlethal weapon path and restored on a miss. | `83:CE71`, `83:CE32`, `83:CE3A`, `83:CEFD`, `87:9EE4`, `87:9EEF` |
| Enemy D = $0E68 + $40*n | +$12 | 1 | Body queue selector 4, distinct from the shot selector 2. | `83:CE85` |
| Enemy D = $0E68 + $40*n | +$16 | 1 | Set number $50 from the pair indexed by the enemy ID. | `82:828D` |
| Enemy D = $0E68 + $40*n | +$20 | 2 | Collision word $CF71 in DBR $86. Signed offsets 0,+1 and half sizes 11,17 agree with DigLabour.HITBOX. | `83:CE8E` |
| Enemy D = $0E68 + $40*n | +$26 | 1 | Contact amount 3 before common player or armor processing. | `83:CE81` |
| Enemy D = $0E68 + $40*n | +$27 | 1 | Initial HP 8. Weapon survival and the child owner check use bits 0..6. | `83:CE79`, `83:CE0C`, `83:CE16`, `83:A6F2` |
| Enemy D = $0E68 + $40*n | +$28 | 1 | Weapon resistance selector. The actor overrides common value 3 with 1. | `82:8283`, `83:CE7D` |
| Enemy D = $0E68 + $40*n | +$33 | 1 | State 2 predecrements this wait. Seeds are 1 at admission, 40 on a throw attempt and 80 after feedback. | `83:CE94`, `83:CE9D`, `83:CF52`, `83:CE54` |
| Enemy D = $0E68 + $40*n | +$34 | 1 | Saved original mask $0E. Restored to the actor on a miss and merged into outgoing child attributes. | `83:CE75`, `83:CE36`, `83:CEFB` |
| Enemy D = $0E68 + $40*n | +$35 | 1 | State 4 and 6 predecrement the same byte. Values are 64 and 18 calls respectively. | `83:CEAD`, `83:CEB7`, `83:CEC0`, `83:CECE` |
| Pickaxe D = $1428 + $40*n | +$00 | 1 | A free first word must be zero. Incrementing the low byte activates the slot while keeping the phase zero. | `82:835D`, `83:CEEC`, `80:D4AB`, `82:83A5` |
| Pickaxe D = $1428 + $40*n | +$01 | 1 | Phase 0 initializes and phase 2 flies. A newly launched shot has no movement in the first phase. | `83:A6B4`, `83:A6C0` |
| Pickaxe D = $1428 + $40*n | +$04 | 3 | Fraction byte then integer X. Throw setup writes the integer word at +$05 only. The adder includes the existing fraction. | `83:CF0E`, `83:CF1F`, `82:820D`, `82:8211`, `82:821E` |
| Pickaxe D = $1428 + $40*n | +$07 | 3 | Fraction byte then integer Y. Only +$08..09 are assigned at launch. | `83:CF2D`, `82:8223`, `82:8227`, `82:823A` |
| Pickaxe D = $1428 + $40*n | +$0A | 1 | Hostile ID $14, handled through the separate bank $80 projectile directory. | `83:CEF1`, `80:D4F9` |
| Pickaxe D = $1428 + $40*n | +$0C | 2 | Low WRAM address of the parent, copied from D. Survives hostile header clearing. The callback checks activity and ID without a generation number. | `83:CF4B`, `83:A6F0`, `83:A728` |
| Pickaxe D = $1428 + $40*n | +$0E | 1 | Visibility tested before motion. Initialization calls the writer once and flight updates it after motion. | `80:D4F7`, `83:A6E9`, `84:9B09`, `83:A70D` |
| Pickaxe D = $1428 + $40*n | +$11 | 1 | Copy of the parent attributes after restoring the saved low bits. | `83:CEFF` |
| Pickaxe D = $1428 + $40*n | +$12 | 1 | Queue selector 2. | `83:A6CE` |
| Pickaxe D = $1428 + $40*n | +$16 | 1 | Set number $50, with sequence 2 selected on initialization. | `83:A6E1`, `83:A6E5` |
| Pickaxe D = $1428 + $40*n | +$18 | 1 | Cached entry from $7F824E, matching the body metadata index. | `83:CEF4`, `83:CEF8` |
| Pickaxe D = $1428 + $40*n | +$1A | 2 | Signed 8.8 horizontal speed added to X. | `83:CF3F`, `82:820F` |
| Pickaxe D = $1428 + $40*n | +$1C | 2 | Signed 8.8 upward velocity. Gravity is applied before subtraction from Y. | `83:CF45`, `82:81F1`, `82:81F7`, `82:8225` |
| Pickaxe D = $1428 + $40*n | +$1E | 1 | Gravity $40 equals one quarter pixel per update squared. Although loaded as a word, the next instruction masks the high byte. | `83:A6D2`, `82:81EC`, `82:81EE` |
| Pickaxe D = $1428 + $40*n | +$20 | 2 | Collision shape word $C2C9 in bank $86. Zero offsets and half sizes 11,12. | `83:A6DB` |
| Pickaxe D = $1428 + $40*n | +$26 | 1 | Contact amount 2 before target defenses. | `83:A6CA` |
| Pickaxe D = $1428 + $40*n | +$27 | 1 | Initialized to 2 for the contact gate. Flight has no incoming weapon scan. | `83:A6C2`, `84:9B05` |
| Pickaxe D = $1428 + $40*n | +$28 | 1 | Initialized to resistance class 1, without a local weapon-processing call. | `83:A6C6` |
| Pickaxe D = $1428 + $40*n | +$37 | 1 | Sticky no-feedback flag. Set when owner masked HP is zero, never cleared during flight or by impact cleanup. | `83:A6D4`, `83:A6FB`, `83:A722` |
| Low WRAM item region | $1634 | 2 | First item slot +$0C. A failed pickaxe search ends at X=$1628 and the joined owner write still stores D here. | `82:8368`, `83:CEEA`, `83:CF4B`, `82:82BB` |
| Aim scratch with D = 0 | $0000 | 4 | Target X,Y words replaced by signed VX,VY words. | `83:CF5A`, `83:CF60`, `84:AE12`, `84:AE33`, `83:CF3C`, `83:CF42` |
| Aim scratch with D = 0 | $0004 | 4 | Launch X,Y integer words. Caller stores via absolute addressing while D still points to the enemy. | `83:CF11`, `83:CF22`, `83:CF30`, `84:ACC8`, `84:ACD4` |
| Aim scratch with D = 0 | $0008 | 2 | Initial speed $0600. Solver divides it by 32 to supply multiplier $30. | `83:CF66`, `84:ACF8`, `84:AE04` |
| Aim scratch with D = 0 | $0010 | 1 | Trial index before increment. Starts at $FF, then the search begins at $20. The adjacent high byte of the original word seed is ignored. | `84:ACC3`, `84:AD11`, `84:AD2E`, `84:ADEB` |
| Aim scratch with D = 0 | $0014 | 2 | Flight count estimate. Its low byte scales the candidate horizontal speed. | `84:AD70`, `84:AD84`, `84:ADCF`, `84:AD54` |
| Bank $86 launch table | $86:BBD7 | 4 | Per-index horizontal and vertical scale words. The fallback uses index 0. Five signed updates starting at 32 plus the final increment bound all refined accesses within 2..64. | `84:ADF8`, `84:ADFE`, `84:AE19`, `84:AE1F` |
| Bank $86 drop table | $86:BBA7 | 8 | Row one covers all 256 inputs with weights 158,32,32,16,16,2,0,0. No spill into another row. | `83:CE26`, `84:A38A` |
| Enemy D = $0E68 + $40*n | +$0C | 2 | Placement link interpreted in bank $7E on death or range exit. The child uses this offset for a different link. | `82:838B`, `82:8394` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F953` | `B7 FA` | `80` | `80:FAB7` | `80:D55A` | Enemy directory $F8F3 + 2*$30 in PBR $80. |
| `80:FAB8` | `03 CE 83` | encoded | `83:CE03` | `80:FAB7` | Absolute long address of Dig Labour. |
| `83:CE65` | `6D CE` | `83` | `83:CE6D` | `83:CE05` | Body state 0. Initialize. |
| `83:CE67` | `9D CE` | `83` | `83:CE9D` | `83:CE05` | Body state 2. Wait or laugh. |
| `83:CE69` | `B7 CE` | `83` | `83:CEB7` | `83:CE05` | Body state 4. Prepare to throw. |
| `83:CE6B` | `CE CE` | `83` | `83:CECE` | `83:CE05` | Body state 6. Follow through. |
| `83:CE09` | `D4 9E 87` | encoded | `87:9ED4` | `83:CE08` | Face the player after dispatch. |
| `83:CE11` | `43 9B 84` | encoded | `84:9B43` | `83:CE10` | Test player weapons. |
| `83:CE21` | `87 83 82` | encoded | `82:8387` | `83:CE20` | Clear the linked placement and actor header. |
| `83:CE29` | `7F A3 84` | encoded | `84:A37F` | `83:CE28` | Select a drop using row one. |
| `83:CE3D` | `03 9B 84` | encoded | `84:9B03` | `83:CE3C` | Resolve body contact. |
| `83:CE6E` | `7D 82 82` | encoded | `82:827D` | `83:CE6D` | Initialize the enemy record. |
| `83:CE8C` | `71 CF` | `86` | `86:CF71` | `83:CE8B` | Bank $86 collision descriptor. The four bytes encode offsets 0,+1 and half sizes 11,17. |
| `83:CEBC` | `E4 CE` | `83` | `83:CEE4` | `83:CEBB` | Attempt to spawn a hostile pickaxe. |
| `83:CEE7` | `58 83 82` | encoded | `82:8358` | `83:CEE6` | Search the eight hostile records. |
| `83:CF37` | `55 CF` | `83` | `83:CF55` | `83:CF36` | Build the aim inputs. |
| `83:CF6C` | `B4 AC 84` | encoded | `84:ACB4` | `83:CF6B` | Search for a discrete launch vector with the staged origin and speed. |
| `80:F7BB` | `58 F8` | `80` | `80:F858` | `80:D4FD` | Hostile directory $F793 + 2*$14 in PBR $80. |
| `80:F859` | `B4 A6 83` | encoded | `83:A6B4` | `80:F858` | Long call to the pickaxe. |
| `83:A6BA` | `BE A6` | `83` | `83:A6BE` | `83:A6B6` | Hostile state zero initializes the record. |
| `83:A6BC` | `EE A6` | `83` | `83:A6EE` | `83:A6B6` | Hostile state two handles movement and contact. |
| `83:A6D9` | `C9 C2` | `86` | `86:C2C9` | `83:A6D8` | With DBR $86 the collision descriptor has offsets 0,0 and half sizes 11,12. |
| `83:A700` | `03 9B 84` | encoded | `84:9B03` | `83:A6FF` | Route contact by the current player gates. |
| `83:A706` | `E8 81 82` | encoded | `82:81E8` | `83:A705` | Apply gravity then integrate. |
| `83:A70E` | `B4 80 82` | encoded | `82:80B4` | `83:A70D` | Refresh visibility. |
| `83:A712` | `6E 80 82` | encoded | `82:806E` | `83:A711` | Evaluate the larger camera bounds. |
| `83:A71F` | `A3 83 82` | encoded | `82:83A3` | `83:A71E` | Clear the shot before owner validation. |
| `84:ACFD` | `EB AD` | `84` | `84:ADEB` | `84:ACFC` | Generate the fallback vector. |
| `84:AD00` | `6B AD` | `84` | `84:AD6B` | `84:ACFF` | Estimate the initial flight count. |
| `84:AD07` | `4A AD` | `84` | `84:AD4A` | `84:AD06` | Compare predicted integer travel. |
| `84:AD14` | `EB AD` | `84` | `84:ADEB` | `84:AD13` | Generate each refined candidate. |
| `84:AD17` | `6B AD` | `84` | `84:AD6B` | `84:AD16` | Estimate each refined flight count. |
| `84:AD1E` | `4A AD` | `84` | `84:AD4A` | `84:AD1D` | Compare the refined prediction. |
| `84:AD37` | `EB AD` | `84` | `84:ADEB` | `84:AD36` | Generate the final vector. |
| `84:A397` | `BF A3` | `84` | `84:A3BF` | `84:A394` | Row one, column 0. 158 inputs select no pickup. |
| `84:A399` | `B4 A3` | `84` | `84:A3B4` | `84:A394` | Row one, column 1. 32 inputs request ID 2, parameter 2. |
| `84:A39B` | `B0 A3` | `84` | `84:A3B0` | `84:A394` | Row one, column 2. 32 inputs request ID 2, parameter 0. |
| `84:A39D` | `AB A3` | `84` | `84:A3AB` | `84:A394` | Row one, column 3. 16 inputs request ID 1, parameter 1. |
| `84:A39F` | `A7 A3` | `84` | `84:A3A7` | `84:A394` | Row one, column 4. 16 inputs request ID 1, parameter 0. |
| `84:A3A1` | `B9 A3` | `84` | `84:A3B9` | `84:A394` | Row one, column 5. 2 inputs request ID 4. |
| `84:A35B` | `B9 82 82` | encoded | `82:82B9` | `84:A35A` | Check the 16 item slots starting at $1628. |
| `83:CE61` | `87 83 82` | encoded | `82:8387` | `83:CE60` | Retire the body on camera exit. |
| `83:A718` | `A3 83 82` | encoded | `82:83A3` | `83:A717` | Retire the child on camera exit without sending feedback. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:801B

Establish the ordinary data bank.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86          ; DBR $86 supplies the actor shape words and drop weights below. Indexed indirect code dispatch instead uses the program bank.
80:801D   8   8   PHA
80:801E   8   8   PLB
```

### 80:D24D

Select the hostile update mode.

```asm
; Source    M   X   Instruction       Interpretation
80:D24D   8   8   LDX $1F14         ; Read this gate before sampling the enemy gate.
80:D250   8   8   BEQ $80:D257      ; Zero calls the ordinary hostile sweep.
80:D252   8   8   JSR $D4C0         ; The alternate path applies a separate active sign test.
80:D255   8   8   BRA $80:D25A
```

### 80:D257

Visit hostile slots before new throws.

```asm
; Source    M   X   Instruction       Interpretation
80:D257   8   8   JSR $D4A3         ; A child allocated in the following enemy sweep has missed this pass.
```

### 80:D267

Check the enemy gate.

```asm
; Source    M   X   Instruction       Interpretation
80:D267   8   8   LDX $1F15
80:D26A   8   8   BEQ $80:D271      ; Zero permits the full enemy sweep.
80:D26C   8   8   JSR $D51D         ; Restricted scheduling can delay positive slots.
80:D26F   8   8   BRA $80:D274
```

### 80:D271

Run the ordinary enemy sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:D271   8   8   JSR $D500         ; The thrower updates here, after its existing pickaxes.
```

### 80:D500

Scan fifteen actor records.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68        ; The first enemy starts at $0E68.
80:D505  16   8   TCD
80:D506  16   8   SEP #$30          ; Select byte A and indices before testing occupancy.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F
80:D50C   8   8   JSR $D546         ; A nonzero active byte dispatches the record.
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; Advance 64 bytes.
80:D515  16   8   CMP #$1228        ; Stop before the player weapon pool.
80:D518  16   8   BCC $80:D505
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D546

Resolve enemy $30.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Save the previous integer position in the slot.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24
80:D550  16   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear bit 7 without discarding the low visibility marker.
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A             ; Twice $30 gives byte index $60.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Read the bridge word from program bank $80.
```

### 80:FAB7

Enter the bank $83 thrower.

```asm
; Source    M   X   Instruction       Interpretation
80:FAB7   8   8   JSL $83CE03       ; JSL invokes the body with D still pointing to the enemy.
80:FABB   8   8   RTS               ; Return to the scanner that called $D546.
```

### 83:CE03

Dispatch first, then face and test damage.

```asm
; Source    M   X   Instruction       Interpretation
83:CE03   8   8   LDX $01           ; Load the even state as a byte. The four following table words use PBR $83.
83:CE05   8   8   JSR ($CE65,X)     ; The selected handler completes before facing is refreshed.
83:CE08   8   8   JSL $879ED4       ; $879ED4 sets +$11 bit 6 for player X at or right of the actor and clears it for left. A throw thus uses the incoming direction.
83:CE0C   8   8   LDA $27
83:CE0E   8   8   BEQ $83:CE56      ; Zero health skips both contact passes and the feedback test.
83:CE10   8   8   JSL $849B43       ; The common weapon service strips the HP high bit and checks the actor cooldown and incoming visibility.
83:CE14   8   8   BEQ $83:CE36      ; A zero result restores the saved attribute bits.
83:CE16   8   8   LDA $27
83:CE18   8   8   AND #$7F
83:CE1A   8   8   BNE $83:CE2E      ; Remaining low-seven HP selects a nonlethal flash.
83:CE1C   8   8   JSL $84A4AB       ; Request the death effect.
83:CE20   8   8   JSL $828387       ; Clear the placement and retire the body. +$05 and +$08 remain available to the drop request.
```

### 83:CE2E

Hide the saved attribute bits on a surviving hit.

```asm
; Source    M   X   Instruction       Interpretation
83:CE2E   8   8   LDA #$F1
83:CE30   8   8   AND $11           ; $F1 clears only bits 1 through 3.
83:CE32   8   8   STA $11
83:CE34   8   8   BRA $83:CE3C      ; Continue to body contact without restoring those bits.
```

### 83:CE36

Restore attributes and read feedback after contact.

```asm
; Source    M   X   Instruction       Interpretation
83:CE36   8   8   LDA $34
83:CE38   8   8   ORA $11           ; Merge the initialization mask into the current attributes.
83:CE3A   8   8   STA $11
83:CE3C   8   8   JSL $849B03       ; Body contact uses the incoming visibility byte. Its result does not itself trigger the laugh.
83:CE40   8   8   LDA $0B           ; Read the subtype byte repurposed by the pickaxe.
```

### 83:CE42

Consume the $FF hit marker.

```asm
; Source    M   X   Instruction       Interpretation
83:CE42   8   8   CMP #$FF
83:CE44   8   8   BNE $83:CE56      ; Ordinary updates proceed directly to visibility.
83:CE46   8   8   STZ $0B           ; Clear the one-byte mailbox.
83:CE48   8   8   LDA #$03
83:CE4A   8   8   JSL $848F07       ; Select the laughing sequence.
83:CE4E   8   8   LDA #$02
83:CE50   8   8   STA $01           ; State 2 is shared with ordinary waiting.
83:CE52   8   8   LDA #$50
83:CE54   8   8   STA $33           ; The delay is 80 calls before attack preparation. There is no separate laugh state.
```

### 83:CE56

Refresh visibility, then retire out-of-range actors.

```asm
; Source    M   X   Instruction       Interpretation
83:CE56   8   8   JSL $8280B4       ; $8280B4 updates +$0E for the next contact test.
83:CE5A   8   8   JSL $82806E       ; $82806E returns carry set outside the wider camera bounds.
83:CE5E   8   8   BCC $83:CE64
83:CE60   8   8   JSL $828387       ; Release the event and reset the slot header.
```

### 83:CE64

Finish the body call.

```asm
; Source    M   X   Instruction       Interpretation
83:CE64   8   8   RTL               ; Rejoin the bank $80 bridge. The caller resets both widths before the next slot.
```

### 83:CE6D

Initialize and arm a one-call wait.

```asm
; Source    M   X   Instruction       Interpretation
83:CE6D   8   8   JSL $82827D       ; Shared initialization supplies state 2, actor metadata and cleared movement words.
83:CE71   8   8   LDA $11
83:CE73   8   8   AND #$0E
83:CE75   8   8   STA $34           ; Preserve only bits 1 through 3 from the original attributes.
83:CE77   8   8   LDA #$08
83:CE79   8   8   STA $27           ; Initialize eight HP.
83:CE7B   8   8   LDA #$01
83:CE7D   8   8   STA $28           ; Overwrite the common resistance selector with one.
83:CE7F   8   8   LDA #$03
83:CE81   8   8   STA $26           ; Three units of body damage.
83:CE83   8   8   LDA #$04
83:CE85   8   8   STA $12
83:CE87   8   8   STZ $0B           ; Clear any former source parameter.
83:CE89   8   8   REP #$20
83:CE8B  16   8   LDA #$CF71
83:CE8E  16   8   STA $20           ; Store the bank $86 collision descriptor word.
83:CE90  16   8   SEP #$20
83:CE92   8   8   LDA #$01
83:CE94   8   8   STA $33           ; The first wait lasts one dispatch, unlike a subsequent recovery.
83:CE96   8   8   LDA #$00
83:CE98   8   8   JSL $848F07       ; Start sequence zero.
83:CE9C   8   8   RTS
```

### 83:CE9D

Count down the shared wait.

```asm
; Source    M   X   Instruction       Interpretation
83:CE9D   8   8   DEC $33           ; Predecrement once per state-2 call.
83:CE9F   8   8   BNE $83:CEB2      ; If nonzero, advance the current sequence.
83:CEA1   8   8   LDA #$04
83:CEA3   8   8   STA $01           ; State 4 starts before the next dispatch.
83:CEA5   8   8   LDA #$01
83:CEA7   8   8   JSL $848F07       ; Select attack sequence one.
83:CEAB   8   8   LDA #$40
83:CEAD   8   8   STA $35           ; Seed 64 attack calls before one throw attempt.
83:CEAF   8   8   JMP $CEB6         ; This transition skips the usual advance.
```

### 83:CEB2

Continue idle or laugh.

```asm
; Source    M   X   Instruction       Interpretation
83:CEB2   8   8   JSL $848EEA       ; Tick the already selected sequence.
83:CEB6   8   8   RTS               ; Return to the common body tail.
```

### 83:CEB7

Attempt the throw exactly once.

```asm
; Source    M   X   Instruction       Interpretation
83:CEB7   8   8   DEC $35
83:CEB9   8   8   BNE $83:CEC9      ; Only counter expiry calls the allocator.
83:CEBB   8   8   JSR $CEE4         ; Returns even on a full pool.
83:CEBE   8   8   LDA #$12
83:CEC0   8   8   STA $35           ; Seed an 18-call follow-through.
83:CEC2   8   8   LDA #$06
83:CEC4   8   8   STA $01           ; State 6 waits for recovery with or without a spawned child.
83:CEC6   8   8   JMP $CECD
```

### 83:CEC9

Continue preparation.

```asm
; Source    M   X   Instruction       Interpretation
83:CEC9   8   8   JSL $848EEA       ; Advance unless this update entered follow-through.
83:CECD   8   8   RTS
```

### 83:CECE

Finish the follow-through.

```asm
; Source    M   X   Instruction       Interpretation
83:CECE   8   8   DEC $35           ; Count down only in state 6.
83:CED0   8   8   BNE $83:CEDF
83:CED2   8   8   LDA #$00
83:CED4   8   8   JSL $848F07       ; Return to sequence zero.
83:CED8   8   8   LDA #$02
83:CEDA   8   8   STA $01           ; Re-enter state 2 with the 40-call wait prepared by the throw helper.
83:CEDC   8   8   JMP $CEE3
```

### 83:CEDF

Continue follow-through.

```asm
; Source    M   X   Instruction       Interpretation
83:CEDF   8   8   JSL $848EEA       ; Tick the sequence without an additional allocation.
83:CEE3   8   8   RTS
```

### 83:CE24

Normalize indices and roll the drop.

```asm
; Source    M   X   Instruction       Interpretation
83:CE24   8  16   SEP #$10          ; The retire service can leave 16-bit indices. Force byte indices before selecting the row.
83:CE26   8   8   LDA #$01
83:CE28   8   8   JSL $84A37F       ; Use drop argument one even when no free item slot exists.
83:CE2C   8   8   BRA $83:CE64      ; Skip the contact and visibility paths on death.
```

### 83:CEE4

Allocate a pickaxe and handle the left origin.

```asm
; Source    M   X   Instruction       Interpretation
83:CEE4   8   8   REP #$10          ; Use 16-bit X to address WRAM records.
83:CEE6   8  16   JSL $828358       ; $828358 returns byte A, word X and Z set on success.
83:CEEA   8  16   BNE $83:CF48      ; Failure jumps directly to the owner write with X equal to $1628.
83:CEEC   8  16   INC $0000,X       ; Mark the free hostile slot active.
83:CEEF   8  16   LDA #$14
83:CEF1   8  16   STA $000A,X       ; Object ID $14 belongs to the hostile directory.
83:CEF4   8  16   LDA $7F824E       ; Read the cached entry selected by the same $4E index as body metadata.
83:CEF8   8  16   STA $0018,X
83:CEFB   8  16   LDA $34
83:CEFD   8  16   ORA $11           ; Use saved bits even when the previous body update removed them.
83:CEFF   8  16   STA $0011,X
83:CF02   8  16   AND #$40          ; The inherited bit 6 chooses the integer X offset before this call refreshes facing.
83:CF04   8  16   BNE $83:CF17
83:CF06   8  16   REP #$20
83:CF08  16  16   LDA $05
83:CF0A  16  16   SEC
83:CF0B  16  16   SBC #$0014
83:CF0E  16  16   STA $0005,X       ; Left origin is actor X minus 20.
83:CF11  16  16   STA $0004         ; Stage launch X in absolute scratch, distinct from actor direct page +$04.
83:CF14  16  16   JMP $CF25
```

### 83:CF17

Handle the right origin.

```asm
; Source    M   X   Instruction       Interpretation
83:CF17   8  16   REP #$20
83:CF19  16  16   LDA $05
83:CF1B  16  16   CLC
83:CF1C  16  16   ADC #$0014        ; Add exactly 20 to the actor's integer X.
83:CF1F  16  16   STA $0005,X
83:CF22  16  16   STA $0004         ; Supply the computed origin to the launch routine.
```

### 83:CF25

Compute and install the velocity pair.

```asm
; Source    M   X   Instruction       Interpretation
83:CF25  16  16   REP #$20
83:CF27  16  16   LDA $08
83:CF29  16  16   SEC
83:CF2A  16  16   SBC #$000C        ; Both facings subtract twelve from integer Y.
83:CF2D  16  16   STA $0008,X
83:CF30  16  16   STA $0006         ; Store launch Y in absolute scratch.
83:CF33  16  16   PHX               ; Save word X while the solver claims the index registers.
83:CF34  16  16   SEP #$30
83:CF36   8   8   JSR $CF55         ; The local wrapper stages player X/Y and initial speed.
83:CF39   8   8   REP #$30
83:CF3B  16  16   PLX               ; Restore the destination slot with word indices.
83:CF3C  16  16   LDA $0000
83:CF3F  16  16   STA $001A,X       ; Copy the signed horizontal component.
83:CF42  16  16   LDA $0002
83:CF45  16  16   STA $001C,X       ; Copy vertical velocity. The motion service later subtracts it from Y.
```

### 83:CF48

Join both allocator outcomes and write the owner.

```asm
; Source    M   X   Instruction       Interpretation
83:CF48  16  16   REP #$20          ; A is already wide on success. Failure enters with byte A and word X.
83:CF4A  16  16   TDC               ; Transfer the current direct-page base, not a generation identifier.
83:CF4B  16  16   STA $000C,X       ; On success write the pickaxe owner link. On failure $1628 + $0C is $1634 in the first item record.
83:CF4E  16  16   SEP #$30          ; Restore byte registers before touching the countdown.
83:CF50   8   8   LDA #$28
83:CF52   8   8   STA $33           ; Arm a 40-call post-attack wait unconditionally.
83:CF54   8   8   RTS
```

### 83:CF55

Prepare the integer launch request.

```asm
; Source    M   X   Instruction       Interpretation
83:CF55   8   8   REP #$20
83:CF57  16   8   LDA $0BAD         ; Player X goes to absolute $0000.
83:CF5A  16   8   STA $0000
83:CF5D  16   8   LDA $0BB0         ; Player Y goes to absolute $0002.
83:CF60  16   8   STA $0002
83:CF63  16   8   LDA #$0600        ; The nominal launch speed is $0600, or 6 pixels per update in 8.8 units.
83:CF66  16   8   STA $0008
83:CF69  16   8   SEP #$20
83:CF6B   8   8   JSL $84ACB4       ; $84ACB4 temporarily sets D to zero. The result overwrites both input coordinates.
83:CF6F   8   8   RTS
```

### 82:8358

Return the first free shot or the end address.

```asm
; Source    M   X   Instruction       Interpretation
82:8358   8  16   REP #$30
82:835A  16  16   LDX #$1428        ; Start at $1428 with both registers wide.
82:835D  16  16   LDA $0000,X       ; Test the entire first word, including the phase byte.
82:8360  16  16   BEQ $82:833B      ; A zero word branches to the shared success return.
82:8362  16  16   TXA
82:8363  16  16   CLC
82:8364  16  16   ADC #$0040        ; Eight 64-byte records end at $1628.
82:8367  16  16   TAX
82:8368  16  16   CPX #$1628        ; The final comparison leaves X at the exclusive end when all records are busy.
82:836B  16  16   BCC $82:835D
82:836D  16  16   SEP #$20
82:836F   8  16   LDA #$01          ; Return byte A=1, Z clear and X still 16 bits.
82:8371   8  16   RTL
```

### 82:833B

Report a free record.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z. X retains the word address of the first free slot.
82:833D   8  16   RTL
```

### 82:82B9

Identify the adjacent item records.

```asm
; Source    M   X   Instruction       Interpretation
82:82B9   8  16   REP #$30
82:82BB  16  16   LDX #$1628        ; The pickup allocator starts exactly at the failed hostile search end.
82:82BE  16  16   LDA $0000,X
82:82C1  16  16   BEQ $82:833B
82:82C3  16  16   TXA
82:82C4  16  16   CLC
82:82C5  16  16   ADC #$0030        ; The item stride is 48 bytes.
82:82C8  16  16   TAX
82:82C9  16  16   CPX #$1928        ; The region ends before small effects at $1928.
82:82CC  16  16   BCC $82:82BE
82:82CE  16  16   SEP #$20
82:82D0   8  16   LDA #$01
82:82D2   8  16   RTL
```

### 80:D4A3

Dispatch active hostile records.

```asm
; Source    M   X   Instruction       Interpretation
80:D4A3   8   8   REP #$20
80:D4A5  16   8   LDA #$1428        ; This pass starts at the same address as the allocator.
80:D4A8  16   8   TCD
80:D4A9  16   8   SEP #$30          ; Force byte registers before dispatch.
80:D4AB   8   8   LDA $00
80:D4AD   8   8   BEQ $80:D4B2
80:D4AF   8   8   JSR $D4E9         ; Call only when +$00 is nonzero.
80:D4B2   8   8   REP #$21
80:D4B4  16   8   TDC
80:D4B5  16   8   ADC #$0040        ; Use a 64-byte stride.
80:D4B8  16   8   CMP #$1628        ; $1628 is outside the dispatch range.
80:D4BB  16   8   BCC $80:D4A8
80:D4BD  16   8   SEP #$30
80:D4BF   8   8   RTS
```

### 80:D4E9

Resolve hostile ID $14.

```asm
; Source    M   X   Instruction       Interpretation
80:D4E9   8   8   REP #$20
80:D4EB  16   8   LDA $05
80:D4ED  16   8   STA $22           ; Cache the pre-update integer X.
80:D4EF  16   8   LDA $08
80:D4F1  16   8   STA $24
80:D4F3  16   8   SEP #$20
80:D4F5   8   8   LDA #$80
80:D4F7   8   8   TRB $0E           ; Remove the high visibility bit while leaving the low bit available for contact.
80:D4F9   8   8   LDA $0A
80:D4FB   8   8   ASL A             ; The doubled ID selects byte offset $28.
80:D4FC   8   8   TAX
80:D4FD   8   8   JMP ($F793,X)     ; Read the word in program bank $80.
```

### 80:F858

Enter the hostile child.

```asm
; Source    M   X   Instruction       Interpretation
80:F858   8   8   JSL $83A6B4       ; The pickaxe uses a different directory and slot layout from its thrower.
80:F85C   8   8   RTS               ; Return to the hostile loop.
```

### 83:A6B4

Dispatch the pickaxe by its own phase.

```asm
; Source    M   X   Instruction       Interpretation
83:A6B4   8   8   LDX $01           ; The first word was free before +$00 was incremented, so ordinary admission starts at phase zero.
83:A6B6   8   8   JSR ($A6BA,X)     ; Two program-bank words select initialization or flight.
83:A6B9   8   8   RTL
```

### 83:A6BE

Initialize without moving or testing contact.

```asm
; Source    M   X   Instruction       Interpretation
83:A6BE   8   8   LDA #$02
83:A6C0   8   8   STA $01           ; Switch to flight on the next dispatch.
83:A6C2   8   8   STA $27           ; Store HP 2. This controller never calls the common weapon test.
83:A6C4   8   8   LDA #$01
83:A6C6   8   8   STA $28
83:A6C8   8   8   LDA #$02
83:A6CA   8   8   STA $26           ; Contact damage is 2.
83:A6CC   8   8   LDA #$02
83:A6CE   8   8   STA $12
83:A6D0   8   8   LDA #$40
83:A6D2   8   8   STA $1E           ; Subtract $40 per update from the vertical velocity.
83:A6D4   8   8   STZ $37           ; Start with owner feedback permitted.
83:A6D6   8   8   REP #$20
83:A6D8  16   8   LDA #$C2C9
83:A6DB  16   8   STA $20           ; Install the bank $86 pickaxe shape.
83:A6DD  16   8   SEP #$20
83:A6DF   8   8   LDA #$50
83:A6E1   8   8   STA $16
83:A6E3   8   8   LDA #$02
83:A6E5   8   8   JSL $848F07       ; Choose sequence two from set $50.
83:A6E9   8   8   JSL $8280B4       ; Refresh visibility and return. The full outside test starts in flight.
83:A6ED   8   8   RTS
```

### 83:A6EE

Check owner health and contact before motion.

```asm
; Source    M   X   Instruction       Interpretation
83:A6EE   8   8   REP #$10
83:A6F0   8  16   LDX $0C           ; Reload the raw owner address from the child.
83:A6F2   8  16   LDA $0027,X
83:A6F5   8  16   AND #$7F          ; Mask out the owner's HP status bit.
83:A6F7   8  16   BNE $83:A6FD
83:A6F9   8  16   LDA #$01
83:A6FB   8  16   STA $37           ; Latch loss of owner health. This does not despawn the shot.
83:A6FD   8  16   SEP #$10
83:A6FF   8   8   JSL $849B03       ; A nonzero body-contact result can mean a player or vehicle hit.
83:A703   8   8   BNE $83:A71E      ; Any accepted target skips motion and goes straight to retirement.
83:A705   8   8   JSL $8281E8       ; $8281E8 subtracts byte gravity from signed VY before adding VX to X and subtracting VY from Y.
83:A709   8   8   JSL $848EEA
83:A70D   8   8   JSL $8280B4       ; Update the visible marker after motion.
83:A711   8   8   JSL $82806E       ; The wider camera test can now retire the child.
83:A715   8   8   BCC $83:A73B
83:A717   8   8   JSL $8283A3       ; Use the hostile clear routine. This path never writes the owner's mailbox.
83:A71B   8   8   JMP $A73B
```

### 83:A71E

Retire on impact before testing the callback.

```asm
; Source    M   X   Instruction       Interpretation
83:A71E   8   8   JSL $8283A3       ; Clear the header but retain +$0C and +$37.
83:A722   8   8   LDA $37
83:A724   8   8   BNE $83:A73B      ; Once the owner was seen with zero masked HP, do not notify it.
83:A726   8   8   REP #$10
83:A728   8  16   LDX $0C
83:A72A   8  16   LDA $000A,X       ; The recorded slot must still contain ID $30.
83:A72D   8  16   CMP #$30
83:A72F   8  16   BNE $83:A73B
83:A731   8  16   LDA $0000,X
83:A734   8  16   BEQ $83:A73B      ; It must also be active. No generation is compared.
83:A736   8  16   LDA #$FF
83:A738   8  16   STA $000B,X       ; Write $FF into the body parameter so its next surviving tail can consume it.
```

### 83:A73B

Restore the index width for every return.

```asm
; Source    M   X   Instruction       Interpretation
83:A73B   8  16   SEP #$10          ; Paths that read the owner arrive with word X. Others can still have byte X.
83:A73D   8   8   RTS
```

### 82:83A3

Retire the child without erasing its callback fields.

```asm
; Source    M   X   Instruction       Interpretation
82:83A3   8   8   REP #$20          ; The four word clears leave both +$0C and +$37 intact.
82:83A5  16   8   STZ $00
82:83A7  16   8   STZ $02
82:83A9  16   8   STZ $0E
82:83AB  16   8   STZ $2C
82:83AD  16   8   SEP #$20          ; Return to byte accumulator mode.
82:83AF   8   8   RTL
```

### 84:9B03

Choose the player or vehicle before overlap testing.

```asm
; Source    M   X   Instruction       Interpretation
84:9B03   8   8   REP #$10
84:9B05   8  16   LDA $27
84:9B07   8  16   BEQ $84:9B79
84:9B09   8  16   LDA $0E           ; Actor +$0E must still be nonzero.
84:9B0B   8  16   BEQ $84:9B3E
84:9B0D   8  16   LDA $1F0C         ; The global gate must be zero.
84:9B10   8  16   BNE $84:9B3E
84:9B12   8  16   LDA $0C32
84:9B15   8  16   BNE $84:9B28      ; Either nonzero player gate selects the vehicle path.
84:9B17   8  16   LDA $0C30
84:9B1A   8  16   BNE $84:9B28
84:9B1C   8  16   LDX #$0BA8        ; Otherwise test the player record.
84:9B1F   8  16   JSL $849C0E
84:9B23   8  16   BCC $84:9B3E      ; A miss returns zero without trying the second target.
84:9B25   8  16   JMP $9D07
```

### 84:9B28

Accept a vehicle hit independently of a player hit.

```asm
; Source    M   X   Instruction       Interpretation
84:9B28   8  16   LDA $0E18
84:9B2B   8  16   BEQ $84:9B3E      ; Require an active Ride Armor record.
84:9B2D   8  16   LDA $0E48
84:9B30   8  16   BNE $84:9B3E      ; Require a clear vehicle cooldown.
84:9B32   8  16   LDX #$0E18
84:9B35   8  16   JSL $849C0E       ; Check the shot against the vehicle shape.
84:9B39   8  16   BCC $84:9B3E
84:9B3B   8  16   JMP $9D7E         ; The accepted damage path reaches $849DC0 with a nonzero return.
```

### 84:9DC0

Return success after vehicle damage.

```asm
; Source    M   X   Instruction       Interpretation
84:9DC0   8  16   SEP #$10
84:9DC2   8   8   LDA #$01          ; The same nonzero result can trigger feedback without direct damage to the player.
84:9DC4   8   8   RTL
```

### 84:ACB4

Transform the aim inputs and test a first velocity.

```asm
; Source    M   X   Instruction       Interpretation
84:ACB4   8   8   PHP
84:ACB5   8   8   PHD               ; Save the caller's actor direct page.
84:ACB6   8   8   REP #$20
84:ACB8  16   8   SEP #$10
84:ACBA  16   8   LDA #$0000
84:ACBD  16   8   TCD               ; Set D to zero. All following direct offsets are scratch, separate from slot fields.
84:ACBE  16   8   STZ $12
84:ACC0  16   8   LDA #$FFFF
84:ACC3  16   8   STA $10           ; $FFFF seeds the first candidate. Byte increment wraps its low byte to zero.
84:ACC5  16   8   LDA $00
84:ACC7  16   8   SEC
84:ACC8  16   8   SBC $04           ; Target X minus launch X. Preserve its sign separately.
84:ACCA  16   8   BPL $84:ACD2
84:ACCC  16   8   INC $12
84:ACCE  16   8   EOR #$FFFF
84:ACD1  16   8   INC A
84:ACD2  16   8   STA $0A           ; Store absolute horizontal distance.
84:ACD4  16   8   LDA $06
84:ACD6  16   8   SEC
84:ACD7  16   8   SBC $02           ; Launch Y minus target Y.
84:ACD9  16   8   CMP #$0100
84:ACDC  16   8   BMI $84:ACE1      ; BMI uses the subtraction sign bit. Ordinary positive rises of 256 or more take the $FF cap.
84:ACDE  16   8   LDA #$00FF
84:ACE1  16   8   CMP #$0000
84:ACE4  16   8   BPL $84:ACEC
84:ACE6  16   8   INC $13           ; Mark a target below the origin before taking the magnitude.
84:ACE8  16   8   EOR #$FFFF
84:ACEB  16   8   INC A
84:ACEC  16   8   STA $0C
84:ACEE  16   8   XBA               ; Byte swap the magnitude for the trajectory comparison.
84:ACEF  16   8   STA $0E
84:ACF1  16   8   LDA $08
84:ACF3  16   8   LSR A
84:ACF4  16   8   LSR A
84:ACF5  16   8   LSR A
84:ACF6  16   8   LSR A
84:ACF7  16   8   LSR A
84:ACF8  16   8   STA $08           ; Divide $0600 by 32 to get multiplier $30.
84:ACFA  16   8   SEP #$20
84:ACFC   8   8   JSR $ADEB         ; Read the first pair of signed scale values.
84:ACFF   8   8   JSR $AD6B         ; Estimate flight count for this vertical component.
84:AD02   8   8   LDA $1A
84:AD04   8   8   BNE $84:AD0B      ; A flagged calculation starts refinement.
84:AD06   8   8   JSR $AD4A
84:AD09   8   8   BCC $84:AD39      ; An unflagged candidate short of the target returns directly. The initial curve is the long-distance fallback.
84:AD0B   8   8   LDA #$10
84:AD0D   8   8   STA $18           ; First adjustment is sixteen indices.
84:AD0F   8   8   LDA #$20
84:AD11   8   8   STA $10           ; Seed $20 before evaluating the next pair.
84:AD13   8   8   JSR $ADEB
84:AD16   8   8   JSR $AD6B
84:AD19   8   8   LDA $1A
84:AD1B   8   8   BNE $84:AD29      ; A flagged estimate and sufficient horizontal travel both increase the index.
84:AD1D   8   8   JSR $AD4A
84:AD20   8   8   BCS $84:AD29      ; Carry clear instead selects subtraction.
```

### 84:AD22

Decrease the trial angle index.

```asm
; Source    M   X   Instruction       Interpretation
84:AD22   8   8   LDA $10
84:AD24   8   8   SEC
84:AD25   8   8   SBC $18           ; Subtract the current step when predicted travel is too short.
84:AD27   8   8   BRA $84:AD2E
```

### 84:AD29

Halve the step and restore the horizontal sign.

```asm
; Source    M   X   Instruction       Interpretation
84:AD29   8   8   LDA $10
84:AD2B   8   8   CLC
84:AD2C   8   8   ADC $18           ; Add the current step.
84:AD2E   8   8   STA $10
84:AD30   8   8   LSR $18           ; Five adjustments use 16, 8, 4, 2 and 1.
84:AD32   8   8   LDA $18
84:AD34   8   8   BNE $84:AD13
84:AD36   8   8   JSR $ADEB         ; Compute a final pair at the adjusted index without testing it again.
84:AD39   8   8   LDA $12
84:AD3B   8   8   BEQ $84:AD47      ; Only negative horizontal displacement negates the result.
84:AD3D   8   8   REP #$20
84:AD3F  16   8   LDA $00
84:AD41  16   8   EOR #$FFFF
84:AD44  16   8   INC A
84:AD45  16   8   STA $00           ; Return the signed horizontal component.
84:AD47  16   8   PLD               ; PLD restores the caller's direct page with either byte A on a nonnegative result or word A after negation. PLP then restores M and X.
84:AD48  16   8   PLP               ; Restore caller widths. Both early and refined paths restore the same saved status.
```

### 84:AD49

Return the velocity through scratch.

```asm
; Source    M   X   Instruction       Interpretation
84:AD49   8   8   RTL               ; The throw wrapper entered with byte registers.
```

### 84:AD4A

Compare the estimated horizontal distance.

```asm
; Source    M   X   Instruction       Interpretation
84:AD4A   8   8   LDA $00
84:AD4C   8   8   STA $211B         ; Load the two Mode 7 multiplier bytes in sequence.
84:AD4F   8   8   LDA $01
84:AD51   8   8   STA $211B
84:AD54   8   8   LDA $14
84:AD56   8   8   STZ $211C
84:AD59   8   8   STA $211C         ; Use the low flight-count byte as the multiplier.
84:AD5C   8   8   LDA $2134
84:AD5F   8   8   REP #$20
84:AD61  16   8   LDA $2135         ; Read the product with eight fraction bits removed.
84:AD64  16   8   CMP $0A           ; Carry set means the projected integer travel reaches or exceeds the requested gap.
84:AD66  16   8   BCC $84:AD68
84:AD68  16   8   SEP #$20
84:AD6A   8   8   RTS
```

### 84:AD6B

Step the simulated height toward the target.

```asm
; Source    M   X   Instruction       Interpretation
84:AD6B   8   8   PHP
84:AD6C   8   8   REP #$20
84:AD6E  16   8   SEP #$10
84:AD70  16   8   STZ $14           ; Clear both the count and failure word.
84:AD72  16   8   STZ $1A
84:AD74  16   8   LDA $02
84:AD76  16   8   STA $16           ; Start with the candidate upward speed.
84:AD78  16   8   LDA #$0000
84:AD7B  16   8   CLC
84:AD7C  16   8   ADC $16
84:AD7E  16   8   BCS $84:ADAB      ; Overflow also ends this accumulation.
84:AD80  16   8   CMP $0E
84:AD82  16   8   BCS $84:ADAB      ; A level target reaches this branch on the first iteration with count zero.
84:AD84  16   8   INC $14
84:AD86  16   8   PHA
84:AD87  16   8   LDX $13           ; A negative rise switches the sign of the acceleration used in this auxiliary loop.
84:AD89  16   8   BEQ $84:AD9B
84:AD8B  16   8   LDA $16
84:AD8D  16   8   CLC
84:AD8E  16   8   ADC #$0040
84:AD91  16   8   CMP #$2000        ; The increasing branch stops on reaching $2000.
84:AD94  16   8   BCS $84:ADAA
84:AD96  16   8   STA $16
84:AD98  16   8   PLA
84:AD99  16   8   BRA $84:AD7B      ; Repeat with the updated trial speed.
```

### 84:AD9B

Reduce the upward trial speed.

```asm
; Source    M   X   Instruction       Interpretation
84:AD9B  16   8   LDA $16
84:AD9D  16   8   SEC
84:AD9E  16   8   SBC #$0040        ; Use the same $40 acceleration quantum as the child.
84:ADA1  16   8   BCC $84:ADA8      ; A borrow increments the failure word.
84:ADA3  16   8   STA $16
84:ADA5  16   8   PLA               ; Pop the partial height before another iteration.
84:ADA6  16   8   BRA $84:AD7B
```

### 84:ADA8

Combine a gravity quotient with the height count.

```asm
; Source    M   X   Instruction       Interpretation
84:ADA8  16   8   INC $1A           ; Entered only on the subtraction borrow. Other paths enter at $ADAA or $ADAB.
84:ADAA  16   8   PLA               ; Balance the vertical trial's temporary stack push.
84:ADAB  16   8   LDA $02
84:ADAD  16   8   STA $4204         ; Use the original vertical speed as the hardware dividend.
84:ADB0  16   8   LDX #$40
84:ADB2  16   8   STX $4206         ; Divide by $40.
84:ADB5  16   8   NOP
84:ADB6  16   8   NOP
84:ADB7  16   8   NOP
84:ADB8  16   8   NOP
84:ADB9  16   8   NOP
84:ADBA  16   8   NOP
84:ADBB  16   8   NOP
84:ADBC  16   8   NOP
84:ADBD  16   8   LDA $4214         ; Read the quotient after the delay.
84:ADC0  16   8   ASL A             ; Double the quotient.
84:ADC1  16   8   LDX $13
84:ADC3  16   8   BEQ $84:ADCC      ; Nonnegative rise subtracts the height count.
84:ADC5  16   8   CLC
84:ADC6  16   8   ADC $14           ; A target below the origin adds the count.
84:ADC8  16   8   STA $14
84:ADCA  16   8   PLP               ; Restore the caller status.
```

### 84:ADCB

Return the longer estimate.

```asm
; Source    M   X   Instruction       Interpretation
84:ADCB   8   8   RTS               ; The solver calls this helper with byte registers.
```

### 84:ADCC

Compute the nonnegative-rise estimate.

```asm
; Source    M   X   Instruction       Interpretation
84:ADCC  16   8   SEC
84:ADCD  16   8   SBC $14           ; Subtract the height count from twice the integer quotient.
84:ADCF  16   8   STA $14           ; For level targets this is twice floor(VY / $40).
84:ADD1  16   8   PLP
```

### 84:ADD2

Return the shorter estimate.

```asm
; Source    M   X   Instruction       Interpretation
84:ADD2   8   8   RTS               ; The result is in absolute scratch $0014.
```

### 84:ADEB

Generate a quantized 8.8 velocity pair.

```asm
; Source    M   X   Instruction       Interpretation
84:ADEB   8   8   LDA $10
84:ADED   8   8   INC A             ; Increment in byte mode before widening, so the first index wraps from $FF to zero.
84:ADEE   8   8   REP #$30
84:ADF0  16  16   AND #$00FF
84:ADF3  16  16   ASL A
84:ADF4  16  16   ASL A
84:ADF5  16  16   TAX               ; The doubled shifts produce a four-byte stride in bank $86.
84:ADF6  16  16   SEP #$20
84:ADF8   8  16   LDA $BBD7,X       ; Read the horizontal scale word from $BBD7 + 4*index.
84:ADFB   8  16   STA $211B
84:ADFE   8  16   LDA $BBD8,X
84:AE01   8  16   STA $211B
84:AE04   8  16   LDA $08
84:AE06   8  16   STZ $211C
84:AE09   8  16   STA $211C         ; Write the staged speed multiplier.
84:AE0C   8  16   LDA $2134
84:AE0F   8  16   LDA $2135         ; Retain the upper sixteen product bits in two byte reads.
84:AE12   8  16   STA $00
84:AE14   8  16   LDA $2136
84:AE17   8  16   STA $01
84:AE19   8  16   LDA $BBD9,X       ; Read the vertical scale word two bytes later.
84:AE1C   8  16   STA $211B
84:AE1F   8  16   LDA $BBDA,X
84:AE22   8  16   STA $211B
84:AE25   8  16   LDA $08
84:AE27   8  16   STZ $211C
84:AE2A   8  16   STA $211C
84:AE2D   8  16   LDA $2134
84:AE30   8  16   LDA $2135
84:AE33   8  16   STA $02           ; Store the vertical low byte.
84:AE35   8  16   LDA $2136
84:AE38   8  16   STA $03           ; Store the high byte and restore byte indices.
84:AE3A   8  16   SEP #$10
84:AE3C   8   8   RTS
```

### 84:A37F

Select an outcome from row one.

```asm
; Source    M   X   Instruction       Interpretation
84:A37F   8   8   ASL A
84:A380   8   8   ASL A
84:A381   8   8   ASL A
84:A382   8   8   DEC A             ; The actor passes 1. The first INX therefore selects column zero at $86:BBA7.
84:A383   8   8   TAX
84:A384   8   8   JSL $849086       ; $849086 supplies one byte of random input.
84:A388   8   8   INX
84:A389   8   8   SEC
84:A38A   8   8   SBC $BB9F,X       ; Subtract the current weight from the unassigned input range.
84:A38D   8   8   BCS $84:A388      ; Carry set moves to the following column, retaining the remainder.
84:A38F   8   8   TXA
84:A390   8   8   AND #$07          ; Use only the column within the row.
84:A392   8   8   ASL A
84:A393   8   8   TAX
84:A394   8   8   JMP ($A397,X)     ; Read the outcome word from program bank $84.
```

### 84:A3A7

Request parameter zero for item 1.

```asm
; Source    M   X   Instruction       Interpretation
84:A3A7   8   8   LDA #$00
84:A3A9   8   8   BRA $84:A3AD      ; Share the item 1 tail.
```

### 84:A3AB

Request parameter one for item 1.

```asm
; Source    M   X   Instruction       Interpretation
84:A3AB   8   8   LDA #$01
84:A3AD   8   8   JMP $A355         ; Consume A as the parameter.
```

### 84:A3B0

Request parameter zero for item 2.

```asm
; Source    M   X   Instruction       Interpretation
84:A3B0   8   8   LDA #$00
84:A3B2   8   8   BRA $84:A3B6      ; Share the item 2 tail.
```

### 84:A3B4

Request parameter two for item 2.

```asm
; Source    M   X   Instruction       Interpretation
84:A3B4   8   8   LDA #$02
84:A3B6   8   8   JMP $A3CD         ; Consume A as the parameter.
```

### 84:A3B9

Request a life.

```asm
; Source    M   X   Instruction       Interpretation
84:A3B9   8   8   JMP $A3F7         ; This branch is reached only for $FE and $FF in row one.
```

### 84:A355

Try to admit a type 1 pickup.

```asm
; Source    M   X   Instruction       Interpretation
84:A355   8   8   REP #$10
84:A357   8  16   STA $0000
84:A35A   8  16   JSL $8282B9       ; The same $1628 allocator identifies the pool following the pickaxes.
84:A35E   8  16   BNE $84:A37C      ; A full item pool discards the request.
84:A360   8  16   INC $0000,X
84:A363   8  16   LDA #$01
84:A365   8  16   STA $000A,X       ; Store item ID 1.
84:A368   8  16   LDA $0000
84:A36B   8  16   STA $000B,X       ; Copy the selected parameter.
84:A36E   8  16   REP #$20
84:A370  16  16   LDA $05
84:A372  16  16   STA $0005,X
84:A375  16  16   LDA $08
84:A377  16  16   STA $0008,X
84:A37A  16  16   SEP #$20
84:A37C   8  16   SEP #$10
84:A37E   8   8   RTL
```

### 84:A3CD

Try to admit a type 2 pickup.

```asm
; Source    M   X   Instruction       Interpretation
84:A3CD   8   8   REP #$10
84:A3CF   8  16   STA $0000
84:A3D2   8  16   JSL $8282B9       ; Search 48-byte item records.
84:A3D6   8  16   BNE $84:A3F4      ; Return if full.
84:A3D8   8  16   INC $0000,X
84:A3DB   8  16   LDA #$02
84:A3DD   8  16   STA $000A,X       ; Store item ID 2.
84:A3E0   8  16   LDA $0000
84:A3E3   8  16   STA $000B,X       ; Store parameter 0 or 2.
84:A3E6   8  16   REP #$20
84:A3E8  16  16   LDA $05
84:A3EA  16  16   STA $0005,X
84:A3ED  16  16   LDA $08
84:A3EF  16  16   STA $0008,X
84:A3F2  16  16   SEP #$20
84:A3F4   8  16   SEP #$10
84:A3F6   8   8   RTL
```

### 84:A3F7

Admit a life only if space exists.

```asm
; Source    M   X   Instruction       Interpretation
84:A3F7   8   8   JSL $8282B9       ; The life shares the same item capacity.
```

### 84:A3FB

Mark an allocated life slot.

```asm
; Source    M   X   Instruction       Interpretation
84:A3FB   8  16   BNE $84:A420      ; The allocator returns with word X. Failure skips initialization.
84:A3FD   8  16   INC $0000,X
84:A400   8  16   LDA #$04
84:A402   8  16   STA $000A,X       ; Store item ID 4.
```

### 84:A3BF

Return without allocating a pickup.

```asm
; Source    M   X   Instruction       Interpretation
84:A3BF   8   8   LDA $84A475
84:A3C3   8   8   CMP $84A3C7
84:A3C7   8   8   BEQ $84:A3CC      ; Both paths finish without a call to the item allocator.
84:A3C9   8   8   INC $1F9D
84:A3CC   8   8   RTL
```

### 87:9ED4

Refresh facing after each body handler.

```asm
; Source    M   X   Instruction       Interpretation
87:9ED4   8   8   REP #$20
87:9ED6  16   8   LDA $0BAD
87:9ED9  16   8   SEC               ; Subtract actor X from player X as unsigned integer words.
87:9EDA  16   8   SBC $05
87:9EDC  16   8   BCC $87:9EE9      ; Only strictly smaller player X takes the clear path.
87:9EDE  16   8   SEP #$20
87:9EE0   8   8   LDA #$40
87:9EE2   8   8   ORA $11           ; Set bit 6 on equality as well as on the right.
87:9EE4   8   8   STA $11
87:9EE6   8   8   JMP $9EF1
```

### 87:9EE9

Clear facing for a player to the left.

```asm
; Source    M   X   Instruction       Interpretation
87:9EE9  16   8   SEP #$20
87:9EEB   8   8   LDA #$BF          ; Clear only bit 6.
87:9EED   8   8   AND $11
87:9EEF   8   8   STA $11
87:9EF1   8   8   RTL               ; Both facing paths finish in byte mode.
```

### 82:827D

Initialize common enemy fields for type $30.

```asm
; Source    M   X   Instruction       Interpretation
82:827D   8   8   LDA #$02
82:827F   8   8   STA $01           ; Write state 2 before actor-specific overrides.
82:8281   8   8   LDA #$03
82:8283   8   8   STA $28
82:8285   8   8   LDA $0A
82:8287   8   8   DEC A             ; ($30 - 1)*2 gives metadata byte offset $5E.
82:8288   8   8   ASL A
82:8289   8   8   TAX
82:828A   8   8   LDA $A5E4,X       ; $86:A642 supplies set $50.
82:828D   8   8   STA $16
82:828F   8   8   LDA $A5E5,X       ; $86:A643 supplies lookup index $4E, also hard-coded by the pickaxe allocator.
82:8292   8   8   TAX
82:8293   8   8   LDA $7F8200,X
82:8297   8   8   STA $18
82:8299   8   8   LDA $7F8300,X
82:829D   8   8   STA $11           ; The actor saves three bits from these initial attributes.
82:829F   8   8   STZ $30
82:82A1   8   8   REP #$20
82:82A3  16   8   STZ $1A           ; Zero movement before the thrower sets its own stats.
82:82A5  16   8   STZ $1C
82:82A7  16   8   STZ $1E
82:82A9  16   8   SEP #$20
82:82AB   8   8   RTL
```

### 82:81E8

Subtract gravity before movement.

```asm
; Source    M   X   Instruction       Interpretation
82:81E8   8   8   PHP
82:81E9   8   8   REP #$20
82:81EB  16   8   SEC
82:81EC  16   8   LDA $1E           ; Read the child's acceleration low byte only.
82:81EE  16   8   AND #$00FF
82:81F1  16   8   SBC $1C           ; Compute acceleration minus vertical velocity.
82:81F3  16   8   EOR #$FFFF
82:81F6  16   8   INC A
82:81F7  16   8   STA $1C           ; Negation yields old VY minus acceleration.
82:81F9  16   8   BRA $82:820B      ; Continue into the shared fixed-point adder.
```

### 82:820B

Integrate signed velocities into 16.8 positions.

```asm
; Source    M   X   Instruction       Interpretation
82:820B  16   8   REP #$21
82:820D  16   8   LDA $04           ; Load the fractional X byte and low integer byte.
82:820F  16   8   ADC $1A
82:8211  16   8   STA $04
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B           ; Propagate the signed horizontal extension to the top byte.
82:8219   8   8   BPL $82:821C
82:821B   8   8   DEC A
82:821C   8   8   ADC $06
82:821E   8   8   STA $06
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract upward-positive VY from screen Y.
82:8227  16   8   STA $07
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000         ; Transfer borrow and sign into the top Y byte.
82:823A   8   8   STA $09
82:823C   8   8   PLP               ; Restore caller widths.
```

### 82:823D

Return to the flight handler.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; Byte A and X for this caller.
```

### 82:8387

Release a placed enemy without clearing all its data.

```asm
; Source    M   X   Instruction       Interpretation
82:8387   8   8   SEP #$20
82:8389   8   8   REP #$10
82:838B   8  16   LDX $0C           ; Read a word link while D still denotes the enemy.
82:838D   8  16   BEQ $82:8398      ; Zero skips event clearing.
82:838F   8  16   PHB
82:8390   8  16   LDA #$7E
82:8392   8  16   PHA
82:8393   8  16   PLB
82:8394   8  16   STZ $0000,X       ; Store zero through the slot link in DBR $7E and restore the old bank.
82:8397   8  16   PLB
82:8398   8  16   REP #$20
82:839A  16  16   STZ $00           ; Clear the first two words and visibility word. Position and HP remain readable.
82:839C  16  16   STZ $02
82:839E  16  16   STZ $0E
82:83A0  16  16   SEP #$20          ; Return with byte A and word X.
82:83A2   8  16   RTL
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Entities/Enemies/DigLabour/DigLabour.cs`
- `XSharp/Engine/Entities/Enemies/DigLabour/DigLabourPickaxe.cs`
- `XSharpShared/Math/Fixed/Physics/MovementUtil.cs`
- `XSharp.LevelSandbox/Assets/Levels/X1/03.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X1/04.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X1/10.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X1/11.xlevel`

## Open questions

- DigLabour.cs starts with a 90-count idle, calls ThrowPickaxe at attack counter 18 and leaves attack at 38. The native first wait is one call, preparation 64, follow-through 18 and repeat wait 40. The native 80-call laugh delay proceeds straight into preparation. The managed 80-count laugh instead schedules a 50-count idle. These are code counters. Matching displayed frames requires the actual scheduling and animation trace.
- The native release uses the prior facing but samples the current player position for aim. Crossing the actor on release can put the shot origin on the opposite side from its velocity. The C# spawn uses Direction and MovementUtil.GetObliqueLaunchVelocity. For a level target 100 pixels to the right of launch, the native table indices are 0,33,17,25,29,31,32. The final velocity words are +587 and +1419 (upward). At 200 pixels the first estimate is 135, so +1086,+1086 is retained. With gravity 0.25 the continuous C# formula gives horizontal speeds about 2.247 and 4.869 respectively before FixedSingle conversion. Actual managed gravity, fractions and movement order require runtime checks.
- The native $37 latch checks owner HP before contact. The callback additionally checks ID and activity but cannot distinguish a same-ID slot reuse between visits. The managed pickaxe uses an EntityReference and calls NotifyPlayerDamagedByPickaxe from OnContactDamage(Player). Ride Armor contact and owner reuse need separate comparisons. A child can survive its owner.
- Bank $86 row one gives 158 of 256 inputs to no request and two to an extra life. The managed configured weights are 9000 and 25 of 10000 respectively. Selection counts do not establish observed drop rates or guarantee a free pickup slot.
- The failed hostile allocation store reaches $1634 even when no child is activated. No later read of that item word or gameplay consequence is established here. The managed ThrowPickaxe has no equivalent write. Restricted scheduling, offscreen removal, prior slot fractions and live pool saturation were not traced.

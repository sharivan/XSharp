# X1 — Family 1 selector $41 in stage $09, player trigger and delayed actor creation

X1 USA SHA1 449A00631208FBCC8D58209E66D0D488674B7FB1. The supplied 1,147 event tuples contain one family 1 selector $41 at stage $09 index 37 with parameter zero and integer position (2251,1301). The code waits for an exact player height and contact mask, briefly substitutes ID $69 on the same record, starts a falling sequence, requests type 3 ID $66 subtype 0 at (2178,1268) and waits on a shared flag. Each state returns to a guard which checks global progress and then the actor X coordinate. The shared initializer writes two bytes beyond the small record, and the creation call ignores allocation failure. Preserve the state update before removal, zero-on-entry timer tests and the final decrement from zero to $FF in a comparison model. The failure address is the first slot of the separate $1228 pool. The stage also places a subtype 6 instance of ID $66 at index 45, distinct from the subtype 0 request. On its own first dispatch, the requested body rewrites its coordinates to (2176,1280).

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Family 1 record in D | +$00 | 1 | Nonzero activates the ordinary scan. Only negative flags receive the full update in the alternate scan. | `80:D363`, `80:D388`, `80:D38C` |
| Family 1 record in D | +$01 | 1 | Even byte offset into eight program-bank words, from zero through $0E. Each state advances through an explicit store. | `88:E3DE`, `88:E430`, `88:E448`, `88:E479`, `88:E49F`, `88:E4E3`, `88:E4F5`, `88:E519` |
| Family 1 record in D | +$04 | 3 | X fraction followed by the two-byte integer. Entry checks only integer X after the current state returns. | `88:E3EA`, `82:8241`, `82:8245`, `82:8251` |
| Family 1 record in D | +$07 | 3 | Y fraction followed by integer Y. The threshold and correction operate on the integer only. | `88:E469`, `88:E473` |
| Family 1 record in D | +$0A | 1 | Family-local selector $41. Substitution of $69 during initialization supplies a lookup key, with no dispatch to a second handler in between. | `80:D36B`, `80:D392`, `88:E424`, `82:8285`, `88:E42C` |
| Family 1 record in D | +$0C | 1 | Countdown values 4, 60, 60 and 60. State $0A can wait at zero. State $0C decrements again on transition to $0E. | `88:E47D`, `88:E4A8`, `88:E4A3`, `88:E4B7`, `88:E4DF`, `88:E50C`, `88:E507`, `88:E527` |
| Family 1 record in D | +$0E | 1 | Bit 7 is cleared before a full update. The alternate pass can call presentation alone for a positive active flag and negative status. | `80:D369`, `80:D390`, `80:D39B`, `80:D39D` |
| Family 1 record in D | +$11 | 1 | Attributes come from the second table lookup during initialization. The transition to travel forces mask $40. | `82:829D`, `88:E523`, `88:E525` |
| Family 1 record in D | +$16 | 1 | Group byte selected from the temporary ID row. The sequence setter uses it for a three-byte directory entry at $AF:A000 plus three times the group. | `82:828A`, `82:828D`, `88:E458`, `88:E481`, `88:E499`, `88:E51D` |
| Family 1 record in D | +$18 | 1 | Parameter loaded at $7F:8200 plus the companion row index. | `82:828F`, `82:8293`, `82:8297` |
| Family 1 record in D | +$1A | 2 | Horizontal speed in units of 1/256 pixel per integration. $0400 adds four pixels on each state-$0E call. | `82:82A3`, `88:E44E`, `88:E501`, `82:8243` |
| Family 1 record in D | +$1C | 2 | Vertical velocity cleared before falling. The accelerated movement helper subtracts +$1E from this word before the position update. | `82:82A5`, `88:E44C`, `88:E463` |
| Family 1 record in D | +$1E | 2 | Acceleration word cleared in setup. The falling state uses its low byte at $40, one quarter pixel per update squared. | `82:82A7`, `88:E454`, `88:E463` |
| Caller direct page D | +$28 | 1 | The shared initializer writes 3 here. With this pool stride that aliases offset +$08 in the following record address, even if it is inactive. | `88:E426`, `82:8283` |
| Caller direct page D | +$30 | 1 | The same call clears the byte at the next record address plus $10. In the final slot both extra writes pass the end of the pool. | `88:E426`, `82:829F` |
| Player $0BA8 | +$08 | 2 | Integer Y at $0BB0 must equal $059F, decimal 1439. | `88:E411`, `88:E414`, `88:E417` |
| Player $0BA8 | +$2B | 1 | Contact byte at $0BD3. The height check is followed by a nonzero test of mask $04. | `88:E41B`, `88:E41E`, `88:E420` |
| Player $0BA8 | +$02 | 2 | The trigger calls the shared state setter which writes $1E then zero to these two bytes. | `88:E432`, `84:9FE8`, `84:9FEB` |
| Low RAM | $0C11 | 1 | Set to $40 after selecting the player state. | `88:E43D` |
| Low RAM | $0C16 | 1 | The shared player state setter stores $1E here as well. | `84:9FEE` |
| Low RAM | $1F49 | 1 | Set to one on a successful trigger and cleared in state 2 on the next actual call. | `88:E438`, `88:E443` |
| Low RAM | $1F7D | 1 | Encounter progress. Any nonzero value both inhibits initial setup and forces release after state processing. | `88:E3E3`, `88:E3E6`, `88:E40A`, `88:E40D` |
| Low RAM | $1F2C | 1 | A negative value blocks state $0A from advancing even after the timer expires. | `88:E4EE`, `88:E4F1` |
| Low RAM | $1F3F | 1 | The satisfied gate writes one here before assigning horizontal velocity. | `88:E4F9` |
| Record returned in X | +$00 | 1 | Activation is incremented even when X is the exclusive end address $1228. | `82:8331`, `82:8338`, `88:E4C2` |
| Record returned in X | +$0A | 2 | Type 3 ID $66 and subtype $00. No direct parent pointer is written in this call. | `88:E4C7`, `88:E4CA` |
| Record returned in X | +$05 | 2 | Fixed integer X $0882, decimal 2178. | `88:E4D2` |
| Record returned in X | +$08 | 2 | Fixed integer Y $04F4, decimal 1268. | `88:E4D8` |
| Type 3 child in D | +$01 | 1 | Primary byte offset into the child state table. The allocator success test includes this byte in the required zero word. | `82:8326`, `88:D1B1`, `88:D1B3` |
| Type 3 child in D | +$33 | 1 | Attribute bits ORed with the low six bits of child +$11. This offset belongs to the body pool. | `88:D1BE`, `88:D1C0` |
| Type 3 child in D | +$02 | 1 | Active action selector inherits the subtype unless $1F7D equals 2. Then it starts at $0E. | `88:D204`, `88:D206`, `88:D20D`, `88:D211`, `88:D214`, `88:D277` |
| Type 3 child in D | +$03 | 1 | Action-zero phase byte. The request and shown initialization leave it untouched, so fresh phase zero depends on slot state. | `88:D238`, `88:D245`, `88:D264`, `88:D279` |
| Type 3 child in D | +$05 | 2 | The first initialization replaces the request coordinates with integer X 2176. | `88:D1FB` |
| Type 3 child in D | +$08 | 2 | The first initialization writes integer Y 1280. | `88:D200` |
| Type 3 child in D | +$1C | 2 | The phase-zero handler writes vertical speed $F800 in two byte stores. | `88:D249`, `88:D24D` |
| Type 3 child in D | +$2B | 1 | Contact mask 4 advances the first action to phase 4. | `88:D25C`, `88:D25E` |
| Type 3 child in D | +$3B | 1 | Cleared in setup. Bit 5 suppresses the post-action service when set. | `88:D1E3`, `88:D219`, `88:D21D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F451` | `90 F5` | `80` | `80:F590` | `80:D36F` | Selector $41 gives byte offset $82 into bank $80 table $F3CF. |
| `80:F591` | `DE E3 88` | encoded | `88:E3DE` | `80:F590` | Long call to the family 1 controller. |
| `88:E3F4` | `98 83 82` | encoded | `82:8398` | `88:E3F3` | Short release after state processing. |
| `88:E3FA` | `0A E4` | `88` | `88:E40A` | `88:E3E0` | Check the player trigger. |
| `88:E3FC` | `43 E4` | `88` | `88:E443` | `88:E3E0` | Initialize the fall. |
| `88:E3FE` | `63 E4` | `88` | `88:E463` | `88:E3E0` | Update and land. |
| `88:E400` | `93 E4` | `88` | `88:E493` | `88:E3E0` | Delay four decrements. |
| `88:E402` | `B3 E4` | `88` | `88:E4B3` | `88:E3E0` | Delay then allocate a record. |
| `88:E404` | `EA E4` | `88` | `88:E4EA` | `88:E3E0` | Wait on the counter and shared sign gate. |
| `88:E406` | `13 E5` | `88` | `88:E513` | `88:E3E0` | Delay before motion. |
| `88:E408` | `32 E5` | `88` | `88:E532` | `88:E3E0` | Travel until released. |
| `88:E427` | `7D 82 82` | encoded | `82:827D` | `88:E426` | Shared initializer called with the local ID temporarily set to $69. |
| `88:E433` | `E6 9F 84` | encoded | `84:9FE6` | `88:E432` | Player state setter. |
| `88:E459` | `07 8F 84` | encoded | `84:8F07` | `88:E458` | Sequence setter called with sequence 3. |
| `88:E45F` | `B4 80 82` | encoded | `82:80B4` | `88:E45E` | Camera-relative presentation checks X in -32 through 287 and Y in -16 through 239. |
| `88:E464` | `E8 81 82` | encoded | `82:81E8` | `88:E463` | Apply vertical acceleration and integrate. |
| `88:E48B` | `EA 8E 84` | encoded | `84:8EEA` | `88:E48A` | Advance the sequence on delay expiry. |
| `88:E4BF` | `21 83 82` | encoded | `82:8321` | `88:E4BE` | Request a type 3 record in the main pool. |
| `88:E533` | `3E 82 82` | encoded | `82:823E` | `88:E532` | Integrate the X coordinate only. |
| `80:F9BF` | `C5 FB` | `80` | `80:FBC5` | `80:D55A` | Type 3 ID $66 has byte offset $CC. |
| `80:FBC6` | `B1 D1 88` | encoded | `88:D1B1` | `80:FBC5` | Separate long call for the requested type 3 body. |
| `88:D1C3` | `C9 D1` | `88` | `88:D1C9` | `88:D1B3` | Initial state of the requested body. |
| `88:D1C5` | `14 D2` | `88` | `88:D214` | `88:D1B3` | Child state 2. |
| `88:D1C7` | `03 D8` | `88` | `88:D803` | `88:D1B3` | Child state 4. |
| `82:828B` | `E4 A5` | `86` | `86:A5E4` | `82:828A` | DB $86 supplies the two-byte initialization table base. The caller temporarily uses offset $D0. |
| `88:D228` | `38 D2` | `88` | `88:D238` | `88:D216` | Subtype zero enters the first action. |
| `88:D22A` | `80 D2` | `88` | `88:D280` | `88:D216` | Action 2 follows the first phase chain. |
| `88:D22C` | `01 D3` | `88` | `88:D301` | `88:D216` | Action 4. |
| `88:D22E` | `52 D3` | `88` | `88:D352` | `88:D216` | Action 6 is selected by the separately placed subtype 6 unless progress overrides it. |
| `88:D230` | `C7 D3` | `88` | `88:D3C7` | `88:D216` | Action 8. |
| `88:D232` | `24 D4` | `88` | `88:D424` | `88:D216` | Action $0A. |
| `88:D234` | `31 D5` | `88` | `88:D531` | `88:D216` | Action $0C. |
| `88:D236` | `72 D6` | `88` | `88:D672` | `88:D216` | Action $0E is forced when $1F7D equals 2. |
| `88:D23D` | `43 D2` | `88` | `88:D243` | `88:D23A` | Initialize the phase. |
| `88:D23F` | `5C D2` | `88` | `88:D25C` | `88:D23A` | Test contact. |
| `88:D241` | `71 D2` | `88` | `88:D271` | `88:D23A` | Test sequence status. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D35B

Scan active records in the $1928 family.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928        ; Start at $1928.
80:D360  16   8   TCD               ; Point the direct page at the selected record.
80:D361  16   8   SEP #$30
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip inactive slots.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear bit 7 of +$0E before dispatch.
80:D36B   8   8   LDA $0A           ; Read the local family selector.
80:D36D   8   8   ASL A             ; Double the byte for a word table.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Index $F3CF in program bank $80.
80:D372   8   8   REP #$21
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020        ; Advance by $20 bytes.
80:D378  16   8   CMP #$1D08        ; Stop at $1D08 exclusive after 31 slots.
80:D37B  16   8   BCC $80:D360
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:D380

Alternate scan restricts full dispatch to negative active flags.

```asm
; Source    M   X   Instruction       Interpretation
80:D380   8   8   REP #$20
80:D382  16   8   LDA #$1928        ; Use the same slot base.
80:D385  16   8   TCD
80:D386  16   8   SEP #$30
80:D388   8   8   LDA $00
80:D38A   8   8   BEQ $80:D3A3      ; An inactive slot gets no processing.
80:D38C   8   8   BPL $80:D39B      ; Positive active flags bypass the controller.
80:D38E   8   8   LDA #$80
80:D390   8   8   TRB $0E           ; Clear status bit 7 for full dispatch.
80:D392   8   8   LDA $0A
80:D394   8   8   ASL A
80:D395   8   8   TAX
80:D396   8   8   JSR ($F3CF,X)     ; Use the same $F3CF word for $41.
80:D399   8   8   BRA $80:D3A3      ; Continue at the stride logic.
```

### 80:D39B

Handle the positive-flag case and advance the alternate loop.

```asm
; Source    M   X   Instruction       Interpretation
80:D39B   8   8   LDA $0E
80:D39D   8   8   BPL $80:D3A3      ; Skip presentation unless +$0E has its sign bit set.
80:D39F   8   8   JSL $8280B4       ; Present the existing record without calling the state controller.
80:D3A3   8   8   REP #$21
80:D3A5  16   8   TDC
80:D3A6  16   8   ADC #$0020        ; Advance by $20.
80:D3A9  16   8   CMP #$1D08        ; Compare with the same exclusive limit.
80:D3AC  16   8   BCC $80:D385
80:D3AE  16   8   SEP #$30
80:D3B0   8   8   RTS
```

### 80:F590

Family 1 selector $41 long call bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F590   8   8   JSL $88E3DE       ; Call bank $88 with the selected record in D.
80:F594   8   8   RTS               ; Resume the dispatch loop.
```

### 88:E3DE

Call the current state first and then decide whether to release the record.

```asm
; Source    M   X   Instruction       Interpretation
88:E3DE   8   8   LDX $01           ; Use the current state byte directly as a word-table offset.
88:E3E0   8   8   JSR ($E3FA,X)     ; Eight local subroutines return to the common guard.
88:E3E3   8   8   LDA $1F7D         ; Recheck $1F7D even after a state changed data.
88:E3E6   8   8   BNE $88:E3F3      ; Any nonzero value releases immediately.
88:E3E8   8   8   REP #$20
88:E3EA  16   8   LDA $05           ; Read integer X from this record.
88:E3EC  16   8   CMP #$0900
88:E3EF  16   8   BMI $88:E3F7      ; Retain when the 16-bit subtraction X minus $0900 has its sign bit set.
88:E3F1  16   8   SEP #$20
88:E3F3   8   8   JML $828398       ; Tail-call the short release path.
```

### 88:E3F7

Retain this record after the coordinate test.

```asm
; Source    M   X   Instruction       Interpretation
88:E3F7  16   8   SEP #$20          ; Restore byte A.
88:E3F9   8   8   RTL               ; Return to the bank $80 bridge.
```

### 88:E40A

State $00 checks player position and contact before a temporary selector substitution.

```asm
; Source    M   X   Instruction       Interpretation
88:E40A   8   8   LDA $1F7D
88:E40D   8   8   BNE $88:E440      ; Suppress setup if progress is nonzero.
88:E40F   8   8   REP #$20
88:E411  16   8   LDA $0BB0         ; Read integer player Y.
88:E414  16   8   CMP #$059F
88:E417  16   8   BNE $88:E440      ; Require exact equality to $059F.
88:E419  16   8   SEP #$20
88:E41B   8   8   LDA $0BD3
88:E41E   8   8   AND #$04          ; Isolate player contact mask 4.
88:E420   8   8   BEQ $88:E440      ; Remain in state 0 on a clear bit.
88:E422   8   8   LDA #$69
88:E424   8   8   STA $0A           ; Temporarily change the local ID to $69.
88:E426   8   8   JSL $82827D       ; Invoke the common routine while the temporary ID is active.
88:E42A   8   8   LDA #$41
88:E42C   8   8   STA $0A           ; Restore ID $41 before returning to the directory.
88:E42E   8   8   LDA #$02
88:E430   8   8   STA $01           ; Select state 2.
88:E432   8   8   JSL $849FE6       ; Call a shared service after restoring the ID.
88:E436   8   8   LDA #$01
88:E438   8   8   STA $1F49         ; Set $1F49 to one.
88:E43B   8   8   LDA #$40
88:E43D   8   8   STA $0C11         ; Set $0C11 to $40.
```

### 88:E440

Merge state-zero returns from both accumulator widths.

```asm
; Source    M   X   Instruction       Interpretation
88:E440   8   8   SEP #$20          ; Restore byte A on all paths.
88:E442   8   8   RTS               ; Return to the post-state guard.
```

### 88:E443

State $02 starts a fall from rest.

```asm
; Source    M   X   Instruction       Interpretation
88:E443   8   8   STZ $1F49         ; Clear $1F49 on this next controller invocation.
88:E446   8   8   LDA #$04
88:E448   8   8   STA $01           ; Advance to state 4.
88:E44A   8   8   REP #$20
88:E44C  16   8   STZ $1C           ; Zero both vertical velocity bytes.
88:E44E  16   8   STZ $1A           ; Zero both horizontal velocity bytes.
88:E450  16   8   SEP #$20
88:E452   8   8   LDA #$40
88:E454   8   8   STA $1E           ; Write the low acceleration byte only.
88:E456   8   8   LDA #$03
88:E458   8   8   JSL $848F07       ; Request sequence 3.
88:E45C   8   8   SEP #$20
88:E45E   8   8   JSL $8280B4       ; Present the initial pose without integrating.
88:E462   8   8   RTS
```

### 88:E463

State $04 integrates first, then tests the integer height.

```asm
; Source    M   X   Instruction       Interpretation
88:E463   8   8   JSL $8281E8       ; Apply the accelerated movement routine.
88:E467   8   8   REP #$20
88:E469  16   8   LDA $08
88:E46B  16   8   CMP #$059F        ; Compare integer Y to $059F.
88:E46E  16   8   BMI $88:E488      ; Keep falling if the difference is negative.
88:E470  16   8   LDA #$059B
88:E473  16   8   STA $08           ; On reaching the threshold, write integer Y $059B and preserve the position fraction.
88:E475  16   8   SEP #$20
88:E477   8   8   LDA #$06
88:E479   8   8   STA $01           ; Advance to state 6.
88:E47B   8   8   LDA #$04
88:E47D   8   8   STA $0C           ; Seed the counter with four.
88:E47F   8   8   LDA #$01
88:E481   8   8   JSL $848F07       ; Select sequence 1.
88:E485   8   8   JMP $E48E         ; Skip the separate advance call on this update.
```

### 88:E488

Advance the falling sequence and present either branch.

```asm
; Source    M   X   Instruction       Interpretation
88:E488  16   8   SEP #$20          ; Restore byte A for the falling branch.
88:E48A   8   8   JSL $848EEA       ; Advance the existing sequence.
88:E48E   8   8   JSL $8280B4       ; Present either the new landing pose or the advanced falling one.
88:E492   8   8   RTS
```

### 88:E493

State $06 tests the counter before any decrement.

```asm
; Source    M   X   Instruction       Interpretation
88:E493   8   8   LDA $0C
88:E495   8   8   BNE $88:E4A8      ; A nonzero counter takes the countdown path.
88:E497   8   8   LDA #$00
88:E499   8   8   JSL $848F07       ; Zero selects sequence 0.
88:E49D   8   8   LDA #$08
88:E49F   8   8   STA $01           ; Select state 8.
88:E4A1   8   8   LDA #$3C
88:E4A3   8   8   STA $0C           ; Seed 60. This transition is the fifth state-6 call from a seed of four.
88:E4A5   8   8   JMP $E4AE         ; Present without advancing the new sequence.
```

### 88:E4A8

State $06 countdown and common presentation.

```asm
; Source    M   X   Instruction       Interpretation
88:E4A8   8   8   DEC $0C           ; Decrement even when the result will be zero.
88:E4AA   8   8   JSL $848EEA       ; Advance the existing sequence.
88:E4AE   8   8   JSL $8280B4       ; Present the current record.
88:E4B2   8   8   RTS
```

### 88:E4B3

State $08 holds for 60 decrements before creation.

```asm
; Source    M   X   Instruction       Interpretation
88:E4B3   8   8   LDA $0C
88:E4B5   8   8   BEQ $88:E4BC      ; Only an initially zero value reaches the request.
88:E4B7   8   8   DEC $0C           ; Consume one update.
88:E4B9   8   8   JMP $E4E5         ; Skip creation and present.
```

### 88:E4EA

State $0A waits for counter expiry and the sign gate.

```asm
; Source    M   X   Instruction       Interpretation
88:E4EA   8   8   LDA $0C
88:E4EC   8   8   BNE $88:E50C      ; Check the counter before inspecting the global byte.
88:E4EE   8   8   LDA $1F2C
88:E4F1   8   8   BMI $88:E50E      ; If $1F2C is negative remain at zero without decrementing.
88:E4F3   8   8   LDA #$0C
88:E4F5   8   8   STA $01           ; Enter state $0C when allowed.
88:E4F7   8   8   LDA #$01
88:E4F9   8   8   STA $1F3F         ; Write 1 to $1F3F.
88:E4FC   8   8   REP #$20
88:E4FE  16   8   LDA #$0400
88:E501  16   8   STA $1A           ; Set horizontal speed to $0400.
88:E503  16   8   SEP #$20
88:E505   8   8   LDA #$3C
88:E507   8   8   STA $0C           ; Set a fresh 60 count.
88:E509   8   8   JMP $E50E         ; Present without moving.
```

### 88:E50C

State $0A countdown and shared presentation.

```asm
; Source    M   X   Instruction       Interpretation
88:E50C   8   8   DEC $0C           ; Decrement only when the counter was nonzero.
88:E50E   8   8   JSL $8280B4       ; Present on countdown, blocked or successful updates.
88:E512   8   8   RTS
```

### 88:E513

State $0C changes pose on the sixty-first call and still decrements.

```asm
; Source    M   X   Instruction       Interpretation
88:E513   8   8   LDA $0C
88:E515   8   8   BNE $88:E527      ; Nonzero values skip the transition.
88:E517   8   8   LDA #$0E
88:E519   8   8   STA $01           ; Select state $0E.
88:E51B   8   8   LDA #$06
88:E51D   8   8   JSL $848F07       ; Request sequence 6.
88:E521   8   8   LDA #$40
88:E523   8   8   ORA $11           ; Set mask $40 without disturbing the other attributes.
88:E525   8   8   STA $11
88:E527   8   8   DEC $0C           ; The transition reaches this decrement with zero, so +$0C becomes $FF.
88:E529   8   8   JSL $848EEA       ; Advance the current sequence even on the transition update.
88:E52D   8   8   JSL $8280B4       ; Present before the outer guard.
88:E531   8   8   RTS
```

### 88:E532

State $0E moves until the guard releases the record.

```asm
; Source    M   X   Instruction       Interpretation
88:E532   8   8   JSL $82823E       ; Integrate position.
88:E536   8   8   JSL $848EEA       ; Advance the sequence.
88:E53A   8   8   JSL $8280B4       ; Present even on a final update that reaches the release threshold.
88:E53E   8   8   RTS
```

### 82:8398

Short release called by the post-state guard.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Clear the activation and primary state word.
82:839C  16   8   STZ $02           ; Clear the next two state bytes.
82:839E  16   8   STZ $0E           ; Clear the status word. The remaining record is not wiped here.
82:83A0  16   8   SEP #$20
82:83A2   8   8   RTL
```

### 88:E4BC

State $08 creates a type 3 record on the sixty-first call.

```asm
; Source    M   X   Instruction       Interpretation
88:E4BC   8   8   REP #$10          ; Widen both indexes.
88:E4BE   8  16   JSL $828321       ; Request a type 3 record. No conditional branch checks the return code.
88:E4C2   8  16   INC $0000,X       ; Increment the byte at the returned X address even on exhaustion.
88:E4C5   8  16   LDA #$66
88:E4C7   8  16   STA $000A,X       ; Set the new ID to $66.
88:E4CA   8  16   STZ $000B,X       ; Set subtype zero, distinct from the placed $66 subtype 6.
88:E4CD   8  16   REP #$20
88:E4CF  16  16   LDA #$0882
88:E4D2  16  16   STA $0005,X       ; Use fixed X $0882, independent of this controller position.
88:E4D5  16  16   LDA #$04F4
88:E4D8  16  16   STA $0008,X       ; Use fixed Y $04F4.
88:E4DB  16  16   SEP #$30          ; Restore byte indexes and accumulator.
88:E4DD   8   8   LDA #$3C
88:E4DF   8   8   STA $0C           ; Load a new 60 count.
88:E4E1   8   8   LDA #$0A
88:E4E3   8   8   STA $01           ; Advance to $0A even if the allocator reported failure.
88:E4E5   8   8   JSL $8280B4       ; Both the delay and creation paths present the controller.
88:E4E9   8   8   RTS
```

### 82:8321

Determine the allocation result on a full type 3 pool.

```asm
; Source    M   X   Instruction       Interpretation
82:8321   8  16   REP #$30
82:8323  16  16   LDX #$0E68        ; Scan from $0E68 with wide registers.
82:8326  16  16   LDA $0000,X       ; Test activation and primary state together as a word.
82:8329  16  16   BEQ $82:833B      ; A zero word returns a free slot.
82:832B  16  16   TXA
82:832C  16  16   CLC
82:832D  16  16   ADC #$0040        ; Each record occupies $40 bytes.
82:8330  16  16   TAX
82:8331  16  16   CPX #$1228        ; Stop at $1228 exclusive after 15 possible slots.
82:8334  16  16   BCC $82:8326
82:8336  16  16   SEP #$20
82:8338   8  16   LDA #$01          ; On exhaustion return A equal to 1 and leave X at $1228.
82:833A   8  16   RTL               ; The caller uses X without checking Z.
```

### 82:833B

Successful type 3 allocator return.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set both the M and Z flags. X still holds the free slot.
82:833D   8  16   RTL
```

### 82:827D

Inspect the shared initialization performed under temporary selector $69.

```asm
; Source    M   X   Instruction       Interpretation
82:827D   8   8   LDA #$02
82:827F   8   8   STA $01           ; Write primary state 2.
82:8281   8   8   LDA #$03
82:8283   8   8   STA $28           ; Write 3 at D+$28, beyond the $20-byte family 1 record.
82:8285   8   8   LDA $0A
82:8287   8   8   DEC A             ; Convert ID $69 to zero-based index $68.
82:8288   8   8   ASL A             ; Double to byte offset $D0.
82:8289   8   8   TAX
82:828A   8   8   LDA $A5E4,X       ; Read the group byte from DB:$A6B4, $A8 with assumed DB $86.
82:828D   8   8   STA $16           ; Store the group at +$16.
82:828F   8   8   LDA $A5E5,X       ; Read its companion lookup index from DB:$A6B5, $9B with the same bank.
82:8292   8   8   TAX
82:8293   8   8   LDA $7F8200,X     ; Fetch a parameter through the long table $7F:8200.
82:8297   8   8   STA $18
82:8299   8   8   LDA $7F8300,X     ; Fetch the attribute byte through $7F:8300.
82:829D   8   8   STA $11
82:829F   8   8   STZ $30           ; Clear D+$30, also outside this record.
82:82A1   8   8   REP #$20
82:82A3  16   8   STZ $1A           ; Clear horizontal velocity.
82:82A5  16   8   STZ $1C           ; Clear vertical velocity.
82:82A7  16   8   STZ $1E           ; Clear the full acceleration word before the later low-byte write.
82:82A9  16   8   SEP #$20
82:82AB   8   8   RTL
```

### 84:9FE6

Verify player-side writes when the trigger first succeeds.

```asm
; Source    M   X   Instruction       Interpretation
84:9FE6   8   8   LDA #$1E
84:9FE8   8   8   STA $0BAA         ; Store $1E at player +$02.
84:9FEB   8   8   STZ $0BAB         ; Clear player +$03.
84:9FEE   8   8   STA $0C16         ; Copy $1E to $0C16.
84:9FF1   8   8   RTL
```

### 82:823E

Verify the positive horizontal branch used by state $0E.

```asm
; Source    M   X   Instruction       Interpretation
82:823E   8   8   PHP
82:823F   8   8   REP #$21          ; Widen A and clear carry.
82:8241  16   8   LDA $04
82:8243  16   8   ADC $1A           ; Add velocity to X fraction and integer low byte.
82:8245  16   8   STA $04
82:8247  16   8   SEP #$20
82:8249   8   8   BIT $1B
82:824B   8   8   BMI $82:8255      ; A negative horizontal speed would take the other branch.
82:824D   8   8   LDA $06
82:824F   8   8   ADC #$00          ; Propagate the carry into integer X high byte.
82:8251   8   8   STA $06
82:8253   8   8   PLP               ; Restore the entry status.
```

### 80:D3F3

Identify the separate slot range starting at the allocation failure address.

```asm
; Source    M   X   Instruction       Interpretation
80:D3F3   8   8   REP #$20
80:D3F5  16   8   LDA #$1228        ; The type 3 failure address $1228 is the first slot here.
80:D3F8  16   8   TCD
80:D3F9  16   8   SEP #$30
80:D3FB   8   8   LDA $00
80:D3FD   8   8   BEQ $80:D402
80:D3FF   8   8   JSR $D439         ; This loop calls a different directory prelude.
80:D402   8   8   REP #$21
80:D404  16   8   TDC
80:D405  16   8   ADC #$0040        ; Its own stride is $40.
80:D408  16   8   CMP #$1428        ; The next pool starts at $1428.
80:D40B  16   8   BCC $80:D3F8
80:D40D  16   8   SEP #$30
80:D40F   8   8   RTS
```

### 80:D500

Identify the pool for the successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68        ; Start at $0E68.
80:D505  16   8   TCD
80:D506  16   8   SEP #$30
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F
80:D50C   8   8   JSR $D546         ; Dispatch an active body with D pointing to it.
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; Step one $40-byte record.
80:D515  16   8   CMP #$1228        ; Stop before $1228.
80:D518  16   8   BCC $80:D505
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D546

Follow the requested type 3 selector on a later dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Snapshot integer X.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Snapshot integer Y.
80:D550  16   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear the high visibility bit.
80:D556   8   8   LDA $0A           ; Read the body selector.
80:D558   8   8   ASL A             ; Double the ID.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Type 3 ID $66 uses $F8F3 plus $CC in program bank $80.
```

### 80:FBC5

Type 3 actor $66 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FBC5   8   8   JSL $88D1B1       ; The new actor enters bank $88 through its own bridge.
80:FBC9   8   8   RTS               ; Return to the body scan.
```

### 88:D1B1

Confirm that the new body uses a separate primary state machine.

```asm
; Source    M   X   Instruction       Interpretation
88:D1B1   8   8   LDX $01           ; This +$01 belongs to the new $40-byte body.
88:D1B3   8   8   JSR ($D1C3,X)     ; Select the body state.
88:D1B6   8   8   JSL $848FCA       ; Invoke the shared post-state service.
88:D1BA   8   8   LDA $11
88:D1BC   8   8   AND #$3F          ; Keep the low six attribute bits.
88:D1BE   8   8   ORA $33           ; Merge the local +$33 byte.
88:D1C0   8   8   STA $11           ; Write the attributes back.
88:D1C2   8   8   RTL
```

### 82:81E8

Vertical acceleration used by the falling state.

```asm
; Source    M   X   Instruction       Interpretation
82:81E8   8   8   PHP
82:81E9   8   8   REP #$20
82:81EB  16   8   SEC
82:81EC  16   8   LDA $1E           ; Read the acceleration word.
82:81EE  16   8   AND #$00FF        ; Use just the low byte.
82:81F1  16   8   SBC $1C           ; Subtract the old vertical speed then negate to obtain old speed minus acceleration.
82:81F3  16   8   EOR #$FFFF
82:81F6  16   8   INC A
82:81F7  16   8   STA $1C           ; Store the new signed speed.
82:81F9  16   8   BRA $82:820B      ; Continue to the shared integrator.
```

### 82:820B

Integrate signed X and subtract signed vertical speed from the position.

```asm
; Source    M   X   Instruction       Interpretation
82:820B  16   8   REP #$21
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A           ; Add horizontal speed to the fractional and low integer bytes.
82:8211  16   8   STA $04
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B           ; Test the sign byte.
82:8219   8   8   BPL $82:821C
82:821B   8   8   DEC A
82:821C   8   8   ADC $06
82:821E   8   8   STA $06           ; Store the adjusted X high byte.
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract the vertical speed, so negative speeds move downward.
82:8227  16   8   STA $07           ; Store the fraction and integer low byte.
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000
82:822E   8   8   BIT $1D           ; Check the speed sign.
82:8230   8   8   BPL $82:8235
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000         ; Subtract the sign extension with borrow.
82:823A   8   8   STA $09           ; Save integer Y high byte.
82:823C   8   8   PLP               ; Restore incoming processor state.
```

### 88:D1C9

The requested body overwrites both integer coordinates and chooses an action.

```asm
; Source    M   X   Instruction       Interpretation
88:D1C9   8   8   JSL $82827D       ; Initialize with the real body ID $66. This record has room for +$28 and +$30.
88:D1CD   8   8   LDA #$51
88:D1CF   8   8   STA $10           ; Set +$10 to $51.
88:D1D1   8   8   STZ $18           ; Clear the lookup parameter.
88:D1D3   8   8   LDA #$06
88:D1D5   8   8   STA $12           ; Set +$12 to 6.
88:D1D7   8   8   STA $30           ; Copy 6 to +$30.
88:D1D9   8   8   LDA #$40
88:D1DB   8   8   STA $33           ; Select attribute mask $40.
88:D1DD   8   8   STZ $2F
88:D1DF   8   8   LDA #$7F
88:D1E1   8   8   STA $27           ; Set +$27 to $7F.
88:D1E3   8   8   STZ $3B           ; Clear the local gate byte.
88:D1E5   8   8   STZ $17
88:D1E7   8   8   REP #$20
88:D1E9  16   8   LDA #$D7BD
88:D1EC  16   8   STA $20           ; Set +$20 to word $D7BD.
88:D1EE  16   8   LDA #$A96E
88:D1F1  16   8   STA $31           ; Store word $A96E at +$31.
88:D1F3  16   8   LDA #$0040
88:D1F6  16   8   STA $1E           ; Write acceleration word $0040.
88:D1F8  16   8   LDA #$0880
88:D1FB  16   8   STA $05           ; Replace the requested X with $0880.
88:D1FD  16   8   LDA #$0500
88:D200  16   8   STA $08           ; Replace the requested Y with $0500.
88:D202  16   8   SEP #$20
88:D204   8   8   LDA $0B
88:D206   8   8   STA $02           ; Use the subtype as the initial action offset.
88:D208   8   8   LDA $1F7D
88:D20B   8   8   CMP #$02
88:D20D   8   8   BNE $88:D213      ; Preserve that choice unless progress equals 2.
88:D20F   8   8   LDA #$0E
88:D211   8   8   STA $02           ; In that case override the action with $0E.
88:D213   8   8   RTS
```

### 88:D214

Dispatch the active body and check its local service gate.

```asm
; Source    M   X   Instruction       Interpretation
88:D214   8   8   LDX $02           ; The newly requested subtype starts with offset zero unless overridden.
88:D216   8   8   JSR ($D228,X)     ; Call the selected action.
88:D219   8   8   LDA $3B
88:D21B   8   8   BIT #$20
88:D21D   8   8   BNE $88:D223      ; Skip $84:91BE when bit 5 of +$3B is set.
88:D21F   8   8   JSL $8491BE
88:D223   8   8   JSL $8280B4       ; Present after the local action.
88:D227   8   8   RTS
```

### 88:D238

Follow the requested subtype-zero action.

```asm
; Source    M   X   Instruction       Interpretation
88:D238   8   8   LDX $03           ; Read the phase in the new body.
88:D23A   8   8   JMP ($D23D,X)     ; Zero, 2 and 4 select three short phases.
```

### 88:D243

Initialize the first phase when +$03 is zero.

```asm
; Source    M   X   Instruction       Interpretation
88:D243   8   8   LDA #$02
88:D245   8   8   STA $03           ; Set phase 2.
88:D247   8   8   LDA #$00
88:D249   8   8   STA $1C           ; Clear the low vertical speed byte.
88:D24B   8   8   LDA #$F8
88:D24D   8   8   STA $1D           ; Set the high byte to $F8, yielding $F800.
88:D24F   8   8   LDA #$0E
88:D251   8   8   JSL $8088A2       ; Issue command $0E.
88:D255   8   8   LDA #$0E
88:D257   8   8   JSL $848F07       ; Request sequence $0E.
88:D25B   8   8   RTS
```

### 88:D25C

Wait for body contact mask 4.

```asm
; Source    M   X   Instruction       Interpretation
88:D25C   8   8   LDA $2B
88:D25E   8   8   BIT #$04          ; Test bit 2 of the child contact byte.
88:D260   8   8   BEQ $88:D26C      ; A clear bit skips the phase change.
88:D262   8   8   LDA #$04
88:D264   8   8   STA $03           ; Advance to phase 4.
88:D266   8   8   LDA #$0D
88:D268   8   8   JSL $848F07       ; Set sequence $0D.
88:D26C   8   8   JSL $82825D       ; Both paths call the same movement service.
88:D270   8   8   RTS
```

### 88:D271

Transition on the sign of sequence status.

```asm
; Source    M   X   Instruction       Interpretation
88:D271   8   8   LDA $0F
88:D273   8   8   BPL $88:D27B      ; Continue advancing while the value is nonnegative.
88:D275   8   8   LDA #$02
88:D277   8   8   STA $02           ; Set action 2 when negative.
88:D279   8   8   STZ $03           ; Clear the phase for that next action.
88:D27B   8   8   JSL $848EEA       ; Advance the sequence on either path.
88:D27F   8   8   RTS
```

### 88:D803

Body state 4 releases the main slot.

```asm
; Source    M   X   Instruction       Interpretation
88:D803   8   8   JSL $828398       ; Invoke the shared short clear.
88:D807   8   8   RTS               ; Return to this body wrapper.
```

## Sources

- `docs/parity/native-code/x1/x1-actor-scrap.md`
- `docs/parity/native-code/x1/x1-actor-compressor.md`
- `docs/parity/native-code/x1/x1-actor-death-rogumer-cannon.md`
- `docs/parity/native-code/x1/x1-event-0c.md`
- `docs/bosses/X1.md`
- `docs/parity/native-code/x1/x1-actor-amenhopper.md`

## Open questions

- A static placement and controller path do not establish the update at which the player meets the trigger. The timing described counts calls to this record, excluding updates where the alternate scan skips it.
- With the supplied coordinates, initially zero fractional Y, uninterrupted calls, cleared $1F7D and an open $1F2C gate, the fall reaches the threshold on integration 33. The four timer states last 5, 61, 61 and 61 calls. The final 14 X additions take 2251 to 2307. This implies release on call 237 counting the successful trigger as call 1, before considering any external changes.
- The main pool exhaustion path statically targets $1228, $1232, $1233, $122D and $1230. Whether this specific encounter can actually exhaust the pool is unresolved. The two writes beyond D+$1F during setup likewise depend on the allocated record and its neighbors.
- The local boss inventory identifies the placed $66/06 row as Vile on foot. This listing distinguishes the dynamically requested $66/00 subtype and leaves the family 1 $41 display identity unassigned.
- The linked body listing follows its initialization and first action. Later actions and the full shared-flag lifecycle remain outside this review. The layout of the common initializer assumes data bank $86.

# X1 — X1 semi-charged Buster, muzzle attachment, flight and retirement

US revision zero. No placement family feeds the $80:F6A5 weapon pool. The Buster charge release at level three writes player request two. The mapper halves it to index one and selects projectile $01 at $86:BA77. Successful admission owns one total slot immediately. Initialization acquires charged ownership only on the first weapon update. The launch handler tracks current player integer X at the muzzle while retaining the initialized Y and both position fractions. The status byte is tested before sequence advance but the launch descriptor uses the status after advance. Free flight moves before the display check. A visibility failure schedules release for a later weapon visit. A depleted receiver chooses phase six, which restores phase two without reinitializing the shot. The timing bytes in the matching basic Buster research record give a concrete comparison with BusterSemiCharged.cs. Numbering setup as visit zero, the attached sequence reaches status $8C after visit eight. Visit nine schedules flight and visit ten integrates the first free-flight step. With uninterrupted updates from response setup, sequence two retires on visit ten and sequence three on visit fourteen.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player weapon slot $1228 + $40 times index | +$00 | 1 | Active byte incremented from zero on admission. Alternate scan only updates negative activity. | `81:93E8`, `80:D3FB`, `80:D41C`, `82:83A5` |
| Player weapon slot $1228 + $40 times index | +$01 | 1 | Even primary phase offset. Zero initializes. Two advances the projectile. Four and eight handle responses. Six restores phase two. | `81:A2C8`, `81:A54E`, `81:A322`, `81:A333`, `81:A3B8`, `82:83A5` |
| Player weapon slot $1228 + $40 times index | +$02 | 1 | Secondary byte offset into a phase-specific word table. Four is an immediate release only under phase eight. | `81:A324`, `81:A337`, `81:A352`, `81:A38B`, `81:A3A7`, `81:A3BC`, `81:A3C4`, `81:A3DF`, `81:A3F2` |
| Player weapon slot $1228 + $40 times index | +$03 | 1 | Entry latch preventing repeated launch and free-flight setup. | `81:A340`, `81:A344`, `81:A354`, `81:A36D`, `81:A371`, `82:83A7` |
| Player weapon slot $1228 + $40 times index | +$04 | 3 | X with eight fractional bits. Muzzle and saved-contact writes replace integer +$05 only. Flight updates all three bytes. | `81:A598`, `81:A39D`, `81:A3D3`, `82:820D`, `82:8211`, `82:821E` |
| Player weapon slot $1228 + $40 times index | +$07 | 3 | Y with eight fractional bits. Set the integer once at initialization and retain it while attached. | `81:A2EE`, `81:A59E`, `81:A3A1`, `81:A3D7`, `82:8225`, `82:8227`, `82:823A` |
| Player weapon slot $1228 + $40 times index | +$0A | 1 | Projectile selector one, mapped before activation. Shared positioning treats it specially. | `81:94BC`, `80:D449`, `81:A554`, `81:A59A`, `81:A59C` |
| Player weapon slot $1228 + $40 times index | +$0E | 1 | Display status cleared outside the window. Zero after flight or attachment schedules deferred retirement. | `80:D447`, `81:A32D`, `81:A32F`, `82:80D6`, `82:80DD` |
| Player weapon slot $1228 + $40 times index | +$0F | 1 | Bit seven tested before animation advance. The low seven bits after launch advance index the current descriptor by bytes. | `81:A34C`, `81:A35F`, `81:A361`, `81:A3B2`, `81:A3EC` |
| Player weapon slot $1228 + $40 times index | +$10 | 1 | Initialized to $FF. Word BIT at +$10 actually tests bit six of neighboring +$11 via V. | `81:A2E4`, `81:A2FD`, `81:A58C` |
| Player weapon slot $1228 + $40 times index | +$11 | 1 | Bits four through six copied from the player, ORed with six for this selector. Bit six signs both X displacement and launch velocity. | `81:A55A`, `81:A562`, `81:A565`, `81:A567`, `81:A56A`, `81:A2FD`, `81:A58C` |
| Player weapon slot $1228 + $40 times index | +$16 | 1 | Resource selector $0E used for the four sequence selections. | `81:A317`, `81:A31B`, `81:A37E`, `81:A3AD`, `81:A3E7` |
| Player weapon slot $1228 + $40 times index | +$1A | 2 | Signed 8.8 horizontal speed, normally six pixels per update in the chosen direction. | `81:A304`, `81:A30D`, `82:820F` |
| Player weapon slot $1228 + $40 times index | +$1C | 2 | Signed 8.8 vertical speed, initialized to zero. Positive speeds would move upward. | `81:A306`, `82:8225` |
| Player weapon slot $1228 + $40 times index | +$20 | 2 | Short descriptor word. Starts at $BE21 and follows launch status until fixed to $BE31 in flight. | `81:A2F3`, `81:A365`, `81:A368`, `81:A378` |
| Player weapon slot $1228 + $40 times index | +$22 | 2 | Previous integer X saved before normal dispatch. | `80:D43B`, `80:D43D` |
| Player weapon slot $1228 + $40 times index | +$24 | 2 | Previous integer Y saved before normal dispatch. | `80:D43F`, `80:D441` |
| Player weapon slot $1228 + $40 times index | +$30 | 1 | Nonzero excludes a shot from the receiver scan. Set to four for a visibility exit and incremented during response setup. | `81:A56C`, `81:A339`, `81:A3A9`, `81:A3DB`, `84:9B5F`, `84:9B62` |
| Player weapon slot $1228 + $40 times index | +$31 | 2 | Literal $AAF3 stored as a word. Its consumer and data bank are unresolved here. | `81:A2F5`, `81:A2F8` |
| Player weapon slot $1228 + $40 times index | +$33 | 2 | Saved contact X consumed by responses four and eight. | `81:A39B`, `81:A39D`, `81:A3D1`, `81:A3D3`, `84:9ED3` |
| Player weapon slot $1228 + $40 times index | +$35 | 2 | Saved contact Y consumed by responses four and eight. | `81:A39F`, `81:A3A1`, `81:A3D5`, `81:A3D7`, `84:9ED9` |
| Player weapon slot $1228 + $40 times index | +$3C | 1 | Byte displacement into muzzle offset pairs in bank $86. Both shown producer paths double the pose. | `81:941E`, `81:9496`, `81:A56E`, `81:A570`, `81:A57C` |
| Player direct page $0BA8 | +$35 | 1 | Total ownership at $0BDD. Increased on activation and decreased on retirement. | `81:93AB`, `81:93E6`, `81:A3FD` |
| Player direct page $0BA8 | +$59 | 1 | Pending shot request. Level three maps to two, then the mapper shifts it once to select projectile one. | `81:98A2`, `81:94A5`, `81:94B5`, `81:94B7`, `81:93E0`, `81:9428` |
| Player direct page $0BA8 | +$5B | 1 | Charge level used to index the release table. | `81:9877`, `81:989D`, `81:98A9` |
| Player direct page $0BA8 | +$7D | 1 | Charged ownership at $0C25. Incremented later than total ownership, during initialization. Prevents charging while nonzero. | `81:94AD`, `81:9895`, `81:A2DF`, `81:A400` |
| Low WRAM | $1F0D | 1 | Attempt marker is one plus the selected ID. Set before the final activation gate. | `81:93B1`, `81:93CC`, `81:93F1` |
| Low WRAM | $1F9F | 1 | Bit seven suppresses initial horizontal speed. This fragment does not establish which conditions can set it. | `81:A308`, `81:A30B`, `81:A30D` |
| Player weapon slot $1228 + $40 times index | +$13 | 1 | Sequence delay in weapon service visits. A decrement to zero moves to the next control record. | `84:8EEE`, `84:8EF0`, `84:8F3E` |
| Player weapon slot $1228 + $40 times index | +$14 | 2 | Current sequence control pointer. The advance path steps by three and may apply a relative displacement. | `84:8EF8`, `84:8EFA`, `84:8F01`, `84:8F03`, `84:8F38` |
| Receiver direct page | +$28 | 1 | Receiver category used as a doubled offset to read the response row. | `84:9E1E`, `84:9E23`, `84:9E25` |
| Low WRAM | $1F13 | 1 | Selects the ordinary or restricted player weapon scan. | `80:D233`, `80:D236` |
| Player direct page $0BA8 | +$37 | 1 | Held input bit six controls whether the level-three shot is released or continues charging. | `81:9880`, `81:9882`, `81:9884` |
| Player direct page $0BA8 | +$3B | 1 | Action paths test edge bit six when no pending release request exists. | `81:8429`, `81:842B`, `81:832B`, `81:832D` |
| Receiver table, DB $86 | $86EF37 | 2 | Category zero uses row displacement $82. Adding selector one yields $86:EFBA where response $80 selects the phase four handler. | `84:9E25`, `84:9E29`, `84:9E40`, `84:9E4B`, `84:9EEE` |
| Receiver table, DB $86 | $86EF39 | 2 | Category one uses displacement $46. Selector one reads direct damage four at $86:EF7E. Health above four leads to phase eight. Positive health up to four selects phase six. | `84:9E25`, `84:9E40`, `84:9E6E`, `84:9E7F`, `84:9E9D` |
| Receiver table, DB $86 | $86EF41 | 2 | Category five uses displacement $64. Selector one reads zero at $86:EF9C. The surviving-target path still consumes the shot with phase eight. | `84:9E25`, `84:9E40`, `84:9E55`, `84:9E7F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F6A7` | `E6 F6` | `80` | `80:F6E6` | `80:D44D` | Selector $01 chooses the second 16-bit word at $80:F6A5. |
| `80:F6E7` | `C8 A2 81` | encoded | `81:A2C8` | `80:F6E6` | Long operand includes bank $81. |
| `81:93C1` | `3E 83 82` | encoded | `82:833E` | `81:93C0` | Weapon pool search. |
| `81:93C7` | `A5 94` | `81` | `81:94A5` | `81:93C6` | Translate the pending request before activation. |
| `81:98A0` | `71 BA` | `86` | `86:BA71` | `81:989F` | Charge level to request byte table with DB=$86. Level three reads two. |
| `81:94BA` | `76 BA` | `86` | `86:BA76` | `81:94B9` | Halved request to pool selector table with DB=$86. Index one reads one. |
| `81:9453` | `3E 83 82` | encoded | `82:833E` | `81:9452` | Alternate caller searches the same weapon pool. |
| `81:9459` | `A5 94` | `81` | `81:94A5` | `81:9458` | Alternate caller uses the same request mapping. |
| `84:9EE5` | `E9 9E` | `84` | `84:9EE9` | `84:9E4B` | Special response zero selects phase four. Offset $00 in a program-bank word table. |
| `84:9EE7` | `0B 9F` | `84` | `84:9F0B` | `84:9E4B` | Special response two selects phase eight without resetting the secondary byte. Offset $02 in a program-bank word table. |
| `84:9ECA` | `44 A5 84` | encoded | `84:A544` | `84:9EC9` | Same-bank JSL still encodes a three-byte operand including $84. |
| `84:9E26` | `37 EF` | `86` | `86:EF37` | `84:9E25` | Word offsets indexed by twice the receiver category, with DB=$86. |
| `84:9E41` | `37 EF` | `86` | `86:EF37` | `84:9E40` | Byte response table using the same base plus row displacement and shot selector. |
| `81:8432` | `A8 93` | `81` | `81:93A8` | `81:8431` | One action passes pose nine through the status-based path. |
| `81:8337` | `2B 94` | `81` | `81:942B` | `81:8336` | One action chooses the alternate pose path. |
| `81:A2D2` | `DC A2` | `81` | `81:A2DC` | `81:A2CA` | Initialize and acquire the charge count. Offset $00 in a program-bank word table. |
| `81:A2D4` | `24 A3` | `81` | `81:A324` | `81:A2CA` | Launch or free flight. Offset $02 in a program-bank word table. |
| `81:A2D6` | `8B A3` | `81` | `81:A38B` | `81:A2CA` | Stationary response at the saved contact location. Offset $04 in a program-bank word table. |
| `81:A2D8` | `20 A3` | `81` | `81:A320` | `81:A2CA` | Rejoin phase two. Offset $06 in a program-bank word table. |
| `81:A2DA` | `C4 A3` | `81` | `81:A3C4` | `81:A2CA` | Terminal response or immediate release. Offset $08 in a program-bank word table. |
| `81:A2CE` | `CA 8F 84` | encoded | `84:8FCA` | `81:A2CD` | Common post-update service. |
| `81:A33C` | `40 A3` | `81` | `81:A340` | `81:A326` | Muzzle attachment. Offset $00 in a program-bank word table. |
| `81:A33E` | `6D A3` | `81` | `81:A36D` | `81:A326` | Free flight. Offset $02 in a program-bank word table. |
| `81:A395` | `99 A3` | `81` | `81:A399` | `81:A38D` | Move to the saved contact and start sequence three. Offset $00 in a program-bank word table. |
| `81:A397` | `B2 A3` | `81` | `81:A3B2` | `81:A38D` | Wait for the sequence flag and request release. Offset $02 in a program-bank word table. |
| `81:A3C9` | `CF A3` | `81` | `81:A3CF` | `81:A3C6` | Initialize terminal effect. Offset $00 in a program-bank word table. |
| `81:A3CB` | `EC A3` | `81` | `81:A3EC` | `81:A3C6` | Wait for the terminal flag. Offset $02 in a program-bank word table. |
| `81:A3CD` | `FD A3` | `81` | `81:A3FD` | `81:A3C6` | Decrement both ownership counters and retire. Offset $04 in a program-bank word table. |
| `81:A2DD` | `4C A5` | `81` | `81:A54C` | `81:A2DC` | Common initialization with fallthrough into positioning. |
| `81:A35B` | `6E A5` | `81` | `81:A56E` | `81:A35A` | Recompute attached X only for this selector. |
| `81:A312` | `B4 80 82` | encoded | `82:80B4` | `81:A311` | Initial presentation. |
| `81:A32A` | `B4 80 82` | encoded | `82:80B4` | `81:A329` | Flight visibility gate. |
| `81:A383` | `0A 82 82` | encoded | `82:820A` | `81:A382` | Two-axis position update. |
| `81:A357` | `EA 8E 84` | encoded | `84:8EEA` | `81:A356` | Advance the launch sequence. |
| `81:A31C` | `07 8F 84` | encoded | `84:8F07` | `81:A31B` | Initial sequence selection. |
| `81:A404` | `A3 83 82` | encoded | `82:83A3` | `81:A403` | Clear the active, phase, display and contact words. |
| `81:A2F1` | `21 BE` | `86` | `86:BE21` | `81:A2F0` | Initial contact descriptor short word. Default DB is $86. |
| `81:A366` | `21 BE` | `86` | `86:BE21` | `81:A365` | Base added to the low seven status bits at byte stride. |
| `81:A376` | `31 BE` | `86` | `86:BE31` | `81:A375` | Fixed contact descriptor during free flight. |
| `81:A571` | `39 BE` | `86` | `86:BE39` | `81:A570` | Absolute X-indexed first byte of each muzzle pair. DB $86 and even byte offset +$3C. |
| `81:A57D` | `3A BE` | `86` | `86:BE3A` | `81:A57C` | Second byte of the muzzle pair, interpreted as signed Y. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:801B

Data bank setup

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86
80:801D   8   8   PHA
80:801E   8   8   PLB               ; Load $86 as default DB for absolute data operands.
```

### 80:D3F3

Player weapon scan

```asm
; Source    M   X   Instruction       Interpretation
80:D3F3   8   8   REP #$20
80:D3F5  16   8   LDA #$1228
80:D3F8  16   8   TCD               ; Begin at $1228.
80:D3F9  16   8   SEP #$30
80:D3FB   8   8   LDA $00
80:D3FD   8   8   BEQ $80:D402      ; Skip inactive records.
80:D3FF   8   8   JSR $D439         ; Snapshot and update the weapon.
80:D402   8   8   REP #$21
80:D404  16   8   TDC
80:D405  16   8   ADC #$0040        ; Step $40 bytes.
80:D408  16   8   CMP #$1428
80:D40B  16   8   BCC $80:D3F8      ; Stop at $1428, after eight slots ending at $13E8.
80:D40D  16   8   SEP #$30
80:D40F   8   8   RTS
```

### 80:D410

Restricted scan

```asm
; Source    M   X   Instruction       Interpretation
80:D410   8   8   REP #$20
80:D412  16   8   LDA #$1228
80:D415  16   8   TCD
80:D416  16   8   SEP #$30
80:D418   8   8   LDA $00
80:D41A   8   8   BEQ $80:D42B      ; Skip inactive slots.
80:D41C   8   8   BPL $80:D423      ; Positive active records bypass weapon logic.
80:D41E   8   8   JSR $D443         ; Negative active records enter the dispatcher after the coordinate snapshot instructions.
80:D421   8   8   BRA $80:D42B
```

### 80:D423

Restricted presentation and next slot

```asm
; Source    M   X   Instruction       Interpretation
80:D423   8   8   LDA $0E
80:D425   8   8   BPL $80:D42B      ; Skip records without display bit seven.
80:D427   8   8   JSL $8280B4       ; Process presentation without running the weapon phase.
80:D42B   8   8   REP #$21
80:D42D  16   8   TDC
80:D42E  16   8   ADC #$0040        ; Same $40 stride and upper bound.
80:D431  16   8   CMP #$1428
80:D434  16   8   BCC $80:D415
80:D436  16   8   SEP #$30
80:D438   8   8   RTS
```

### 80:D439

Dispatch selector one

```asm
; Source    M   X   Instruction       Interpretation
80:D439   8   8   REP #$20
80:D43B  16   8   LDA $05
80:D43D  16   8   STA $22           ; Record previous integer X.
80:D43F  16   8   LDA $08
80:D441  16   8   STA $24           ; Record previous integer Y.
80:D443  16   8   SEP #$20
80:D445   8   8   LDA #$80
80:D447   8   8   TRB $0E           ; Clear display bit seven.
80:D449   8   8   LDA $0A           ; Read the projectile ID.
80:D44B   8   8   ASL A             ; Double the byte.
80:D44C   8   8   TAX
80:D44D   8   8   JMP ($F6A5,X)     ; Tail jump through a program-bank word, retaining the scanner return address.
```

### 80:F6E6

Semi-charged projectile bridge

```asm
; Source    M   X   Instruction       Interpretation
80:F6E6   8   8   JSL $81A2C8       ; Execute the long call to bank $81.
80:F6EA   8   8   RTS               ; Return to the weapon scan.
```

### 81:9875

Prepare and release the semi charge request

```asm
; Source    M   X   Instruction       Interpretation
81:9875   8   8   LDA #$03
81:9877   8   8   STA $5B           ; Set player charge level three.
81:9879   8   8   STA $5A
81:987B   8   8   STZ $82
81:987D   8   8   JSR $9E34
81:9880   8   8   LDA $37
81:9882   8   8   BIT #$40
81:9884   8   8   BNE $81:98AE      ; Held shot bit $40 takes the continued charge path.
81:9886   8   8   LDA #$40
81:9888   8   8   TRB $87
81:988A   8   8   LDA #$17
81:988C   8   8   JSL $8088CD
81:9890   8   8   JSR $98D5
81:9893   8   8   BEQ $81:98A4      ; A disallowed action skips request creation.
81:9895   8   8   LDA $7D
81:9897   8   8   BEQ $81:989D      ; With no charged ownership, use the current level.
81:9899   8   8   LDA #$04
81:989B   8   8   STA $5B
81:989D   8   8   LDX $5B           ; Index the charge mapping by level.
81:989F   8   8   LDA $BA71,X       ; Level three reads $02 at $86:BA74.
81:98A2   8   8   STA $59           ; Save request two for the admission path.
81:98A4   8   8   STZ $58           ; Clear charging state on release.
81:98A6   8   8   JSR $9E85
81:98A9   8   8   STZ $5B           ; Clear the level after preserving the request.
81:98AB   8   8   STZ $5A
81:98AD   8   8   RTS
```

### 81:93AB

Projectile admission before the slot search

```asm
; Source    M   X   Instruction       Interpretation
81:93AB   8   8   LDA $35
81:93AD   8   8   CMP $67
81:93AF   8   8   BCS $81:9426      ; Reject total ownership at or above the cap.
81:93B1   8   8   LDA $1F0D
81:93B4   8   8   BNE $81:9426      ; Reject when the attempt marker is occupied.
81:93B6   8   8   LDA $33
81:93B8   8   8   CMP #$08
81:93BA   8   8   BNE $81:93C0      ; The Buster skips the selector-eight gate.
81:93BC   8   8   LDA $7D
81:93BE   8   8   BNE $81:9426
81:93C0   8   8   JSL $82833E       ; Request a weapon slot, returning X16.
```

### 82:833E

Player weapon allocator

```asm
; Source    M   X   Instruction       Interpretation
82:833E   8   8   REP #$30
82:8340  16  16   LDX #$1228
82:8343  16  16   LDA $0000,X       ; Test activity and primary phase together as a zero word.
82:8346  16  16   BEQ $82:833B      ; Success shares the Z-set exit.
82:8348  16  16   TXA
82:8349  16  16   CLC
82:834A  16  16   ADC #$0040        ; Advance $40 bytes.
82:834D  16  16   TAX
82:834E  16  16   CPX #$1428        ; Eight records before $1428.
82:8351  16  16   BCC $82:8343
82:8353  16  16   SEP #$20
82:8355   8  16   LDA #$01          ; Return one with Z clear on failure.
82:8357   8  16   RTL
```

### 82:833B

Free weapon slot

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set Z, restore byte A and retain X16.
82:833D   8  16   RTL
```

### 81:93C4

Candidate mapping and activation

```asm
; Source    M   X   Instruction       Interpretation
81:93C4   8  16   BNE $81:9426      ; Full pool leaves without taking ownership.
81:93C6   8  16   JSR $94A5         ; Map player request through $94A5.
81:93C9   8  16   BEQ $81:9426      ; Rejection skips activation.
81:93CB   8  16   INC A
81:93CC   8  16   STA $1F0D         ; Record selector plus one before checking the final gate.
81:93CF   8  16   JSR $9FFA
81:93D2   8  16   BIT $87
81:93D4   8  16   BVC $81:93E0
81:93D6   8  16   LDA #$40
81:93D8   8  16   TRB $87
81:93DA   8  16   LDA #$17
81:93DC   8  16   JSL $8088CD
81:93E0   8  16   STZ $59           ; Consume player request.
81:93E2   8  16   LDA $3D
81:93E4   8  16   BNE $81:9426      ; Nonzero player +$3D cancels before either increment.
81:93E6   8  16   INC $35           ; Increment total projectile count at admission.
81:93E8   8  16   INC $0000,X       ; Activate the candidate.
81:93EB   8  16   STZ $000B,X       ; Clear its parameter.
81:93EE   8  16   JSR $9D3D         ; Auxiliary creation runs after admission.
```

### 81:9426

Admission exit

```asm
; Source    M   X   Instruction       Interpretation
81:9426   8  16   SEP #$10          ; Normalize X on early and successful exits.
81:9428   8   8   STZ $59           ; Consume any pending request even on rejection.
81:942A   8   8   RTS
```

### 81:94A5

Charged ownership guard

```asm
; Source    M   X   Instruction       Interpretation
81:94A5   8  16   LDA $59
81:94A7   8  16   BEQ $81:94B4
81:94A9   8  16   CMP #$01
81:94AB   8  16   BEQ $81:94B4      ; Requests zero and one bypass this guard.
81:94AD   8  16   LDA $7D           ; Request two needs zero charged ownership.
81:94AF   8  16   BEQ $81:94B4
81:94B1   8  16   LDA #$00          ; Reject with A and Z indicating zero.
81:94B3   8  16   RTS
```

### 81:94B4

Map request to selector

```asm
; Source    M   X   Instruction       Interpretation
81:94B4   8  16   TXY               ; Save free slot address in Y.
81:94B5   8  16   LDA $59
81:94B7   8  16   LSR A             ; Shift the request, taking two to index one.
81:94B8   8  16   TAX
81:94B9   8  16   LDA $BA76,X       ; This index gives $01 at $86:BA77.
81:94BC   8  16   STA $000A,Y       ; Write the ID before activation.
81:94BF   8  16   BNE $81:94CE      ; ID one bypasses the normal-shot substitution.
81:94C1   8  16   LDA $55
81:94C3   8  16   BEQ $81:94CE
81:94C5   8  16   LDA $63
81:94C7   8  16   BNE $81:94CE
81:94C9   8  16   LDA #$06
81:94CB   8  16   STA $000A,Y
81:94CE   8  16   LDA $33
81:94D0   8  16   BEQ $81:952F      ; Buster selection zero goes to the successful return.
```

### 81:952F

Return mapped candidate

```asm
; Source    M   X   Instruction       Interpretation
81:952F   8  16   LDA $000A,Y       ; Return the selector in byte A.
81:9532   8  16   TYX               ; Restore the nonzero slot address and leave Z clear.
81:9533   8  16   SEP #$20
81:9535   8  16   RTS
```

### 81:93F1

Muzzle pair from action and status

```asm
; Source    M   X   Instruction       Interpretation
81:93F1   8  16   LDA $1F0D
81:93F4   8  16   AND #$FF
81:93F6   8  16   TAY
81:93F7   8  16   LDA $BB1F,Y       ; Test the marker byte in the player action table.
81:93FA   8  16   BEQ $81:9426      ; Zero bypasses the pose write after activation.
81:93FC   8  16   LDA #$10
81:93FE   8  16   STA $50
81:9400   8  16   STZ $6F
81:9402   8  16   LDA $13
81:9404   8  16   STA $0001
81:9407   8  16   PHX               ; Preserve the candidate address around selection.
81:9408   8  16   LDA $0F
81:940A   8  16   AND #$0F
81:940C   8  16   CLC
81:940D   8  16   ADC $0000
81:9410   8  16   JSL $848F07
81:9414   8  16   PLX
81:9415   8  16   LDA $0F
81:9417   8  16   AND #$0F          ; Use the updated low status nibble.
81:9419   8  16   CLC
81:941A   8  16   ADC $0000         ; Add the saved pose base.
81:941D   8  16   ASL A             ; Double it into a byte offset.
81:941E   8  16   STA $003C,X       ; Store in weapon +$3C.
81:9421   8  16   LDA $0001
81:9424   8  16   STA $13
```

### 81:943D

Alternate admission path

```asm
; Source    M   X   Instruction       Interpretation
81:943D   8   8   LDA $35
81:943F   8   8   CMP $67
81:9441   8   8   BCS $81:94A0      ; Same total-count limit.
81:9443   8   8   LDA $1F0D
81:9446   8   8   BNE $81:94A0      ; Same attempt marker gate.
81:9448   8   8   LDA $33
81:944A   8   8   CMP #$08
81:944C   8   8   BNE $81:9452
81:944E   8   8   LDA $7D
81:9450   8   8   BNE $81:94A0
81:9452   8   8   JSL $82833E       ; Request one of the same eight records.
```

### 84:9B43

Weapon scan from the receiver

```asm
; Source    M   X   Instruction       Interpretation
84:9B43   8   8   REP #$10
84:9B45   8  16   LDA $27
84:9B47   8  16   AND #$7F
84:9B49   8  16   STA $27
84:9B4B   8  16   BEQ $84:9B79      ; Skip an already depleted target.
84:9B4D   8  16   LDA $30
84:9B4F   8  16   BNE $84:9B79      ; Skip a nonzero receiver +$30.
84:9B51   8  16   LDA $0E
84:9B53   8  16   BEQ $84:9B79      ; Require a visible receiver.
84:9B55   8  16   LDX #$1228        ; Search $1228 first.
84:9B58   8  16   SEP #$20
84:9B5A   8  16   LDA $0000,X
84:9B5D   8  16   BEQ $84:9B6D      ; Skip inactive shots.
84:9B5F   8  16   LDA $0030,X
84:9B62   8  16   BNE $84:9B6D      ; Nonzero weapon +$30 also disqualifies it.
84:9B64   8  16   JSL $849C0E       ; Test contact.
84:9B68   8  16   BCC $84:9B6D      ; Advance to the next slot on carry clear.
84:9B6A   8  16   JMP $9E10         ; Enter damage selection with X16 pointing to the weapon.
```

### 84:9B6D

Continue receiver scan

```asm
; Source    M   X   Instruction       Interpretation
84:9B6D   8  16   REP #$21
84:9B6F  16  16   TXA
84:9B70  16  16   ADC #$0040        ; Step by $40.
84:9B73  16  16   TAX
84:9B74  16  16   CMP #$1428
84:9B77  16  16   BCC $84:9B58      ; Stop before $1428.
84:9B79  16  16   SEP #$30
84:9B7B   8   8   LDA #$00          ; Return zero when no candidate matched.
84:9B7D   8   8   RTL
```

### 84:9E10

Receiver-dependent response

```asm
; Source    M   X   Instruction       Interpretation
84:9E10   8  16   REP #$20
84:9E12  16  16   STX $1F1E         ; Preserve weapon address.
84:9E15  16  16   LDA $000A,X
84:9E18  16  16   AND #$00FF        ; Keep the ID only.
84:9E1B  16  16   STA $0000
84:9E1E  16  16   LDA $28
84:9E20  16  16   AND #$00FF
84:9E23  16  16   ASL A             ; Double the receiver category at +$28.
84:9E24  16  16   TAY
84:9E25  16  16   LDA $EF37,Y       ; Fetch a row displacement in DB $86.
84:9E28  16  16   CLC
84:9E29  16  16   ADC $0000         ; Add the weapon selector and index the same base.
84:9E2C  16  16   TAY
84:9E2D  16  16   SEP #$20
84:9E2F   8  16   STZ $0005
84:9E32   8  16   LDA $0000
84:9E35   8  16   STA $1F1D
84:9E38   8  16   LDA #$01
84:9E3A   8  16   STA $0004
84:9E3D   8  16   LDA #$00
84:9E3F   8  16   XBA
84:9E40   8  16   LDA $EF37,Y       ; Read one signed response byte.
84:9E43   8  16   BPL $84:9E53      ; Nonnegative routes to direct damage.
```

### 80:D233

Weapon mode

```asm
; Source    M   X   Instruction       Interpretation
80:D233   8   8   LDX $1F13         ; Load scan mode.
80:D236   8   8   BEQ $80:D23D
80:D238   8   8   JSR $D410         ; Nonzero runs the restricted weapon scan.
80:D23B   8   8   BRA $80:D240
```

### 80:D23D

Full weapon scan

```asm
; Source    M   X   Instruction       Interpretation
80:D23D   8   8   JSR $D3F3         ; Zero selects normal updates.
```

### 81:93A8

Save pose base

```asm
; Source    M   X   Instruction       Interpretation
81:93A8   8   8   STA $0000         ; Incoming A supplies the pose base for the first admission path.
```

### 81:9456

Alternate pose writer

```asm
; Source    M   X   Instruction       Interpretation
81:9456   8  16   BNE $81:94A0      ; Free slot required.
81:9458   8  16   JSR $94A5         ; Translate the same player request.
81:945B   8  16   BEQ $81:94A0
81:945D   8  16   INC A
81:945E   8  16   STA $1F0D         ; Set attempt marker before final gate.
81:9461   8  16   JSR $9FFA
81:9464   8  16   BIT $87
81:9466   8  16   BVC $81:9472
81:9468   8  16   LDA #$40
81:946A   8  16   TRB $87
81:946C   8  16   LDA #$17
81:946E   8  16   JSL $8088CD
81:9472   8  16   LDA $3D
81:9474   8  16   BNE $81:94A0      ; Inhibit activation on nonzero +$3D.
81:9476   8  16   INC $35           ; Increment total count.
81:9478   8  16   INC $0000,X       ; Activate chosen slot.
81:947B   8  16   STZ $000B,X
81:947E   8  16   JSR $9D3D
81:9481   8  16   LDA $1F0D
81:9484   8  16   AND #$FF
81:9486   8  16   TAY
81:9487   8  16   LDA $BB1F,Y
81:948A   8  16   BEQ $81:94A0      ; Zero skips the pose write.
81:948C   8  16   LDA #$10
81:948E   8  16   STA $50
81:9490   8  16   STZ $6F
81:9492   8  16   LDA $0000
81:9495   8  16   ASL A             ; Double the saved pose directly, independent of the player status nibble.
81:9496   8  16   STA $003C,X       ; Store even muzzle byte offset.
81:9499   8  16   LDA $0000
81:949C   8  16   JSL $848F07
81:94A0   8  16   SEP #$10          ; Always narrow indices on exit.
81:94A2   8   8   STZ $59
81:94A4   8   8   RTS
```

### 81:9D3D

Check optional secondary

```asm
; Source    M   X   Instruction       Interpretation
81:9D3D   8  16   LDA $33
81:9D3F   8  16   BNE $81:9D58
81:9D41   8  16   LDA $000A,X
81:9D44   8  16   CMP #$02          ; Compare the selected projectile with two.
81:9D46   8  16   BNE $81:9D58      ; Selector one exits without allocating a secondary.
```

### 81:9D58

Secondary check return

```asm
; Source    M   X   Instruction       Interpretation
81:9D58   8  16   RTS               ; Primary X remains intact on the semi-charged path.
```

### 84:9E45

Special response dispatch

```asm
; Source    M   X   Instruction       Interpretation
84:9E45   8  16   STX $0000         ; Save the projectile address.
84:9E48   8  16   AND #$7F          ; Use response low seven bits as an unscaled word offset.
84:9E4A   8  16   TAX
84:9E4B   8  16   JSR ($9EE5,X)     ; Special responses index two handlers in program bank $84.
84:9E4E   8  16   LDX $0000         ; Restore the weapon address.
84:9E51   8  16   BRA $84:9EA4
```

### 84:9E53

Nonnegative damage response

```asm
; Source    M   X   Instruction       Interpretation
84:9E53   8  16   BNE $84:9E58
84:9E55   8  16   STZ $0004         ; Zero response clears result scratch but still reaches subtraction.
84:9E58   8  16   LDA $1F1D
84:9E5B   8  16   CMP #$19
84:9E5D   8  16   BEQ $84:9E63
84:9E5F   8  16   CMP #$1A
84:9E61   8  16   BNE $84:9E69
84:9E63   8  16   LDA #$3C
84:9E65   8  16   JSL $8088A2
84:9E69   8  16   LDA $27
84:9E6B   8  16   AND #$7F
84:9E6D   8  16   SEC
84:9E6E   8  16   SBC $EF37,Y       ; Subtract the response from low seven receiver health bits.
84:9E71   8  16   BMI $84:9E94      ; Negative or zero result branches to the depleted path.
84:9E73   8  16   BEQ $84:9E94
84:9E75   8  16   STA $27           ; Save remaining health.
84:9E77   8  16   LDA #$11
84:9E79   8  16   JSL $8088A2
84:9E7D   8  16   LDA #$08
84:9E7F   8  16   STA $0001,X       ; A surviving receiver selects projectile phase eight.
84:9E82   8  16   STZ $0002,X       ; Clear the secondary byte and entry latch.
84:9E85   8  16   STZ $0003,X
84:9E88   8  16   LDA $000A,X
84:9E8B   8  16   CMP #$1D
84:9E8D   8  16   BEQ $84:9EA0      ; Only $1D avoids the next increment here.
84:9E8F   8  16   INC $0030,X       ; Increment projectile +$30 to block additional contacts.
84:9E92   8  16   BRA $84:9EA0
```

### 84:9E94

Depleted receiver and direction

```asm
; Source    M   X   Instruction       Interpretation
84:9E94   8  16   STZ $27           ; Clear receiver health.
84:9E96   8  16   LDA #$FF
84:9E98   8  16   STA $0004
84:9E9B   8  16   LDA #$06
84:9E9D   8  16   STA $0001,X       ; Set phase six on the projectile. Leave its subphase intact for the return through $81:A320.
84:9EA0   8  16   LDA #$80
84:9EA2   8  16   TSB $27           ; Mark receiver hit.
84:9EA4   8  16   LDA #$00
84:9EA6   8  16   STA $1F1B
84:9EA9   8  16   LDY $001A,X       ; Read projectile signed velocity.
84:9EAC   8  16   BEQ $84:9EB7
84:9EAE   8  16   BPL $84:9EC0
84:9EB0   8  16   LDA #$40
84:9EB2   8  16   STA $1F1B         ; Negative speed sets direction mask $40.
84:9EB5   8  16   BRA $84:9EC0
```

### 84:9EB7

Stationary direction

```asm
; Source    M   X   Instruction       Interpretation
84:9EB7   8  16   LDY $0005,X       ; Zero velocity compares integer positions.
84:9EBA   8  16   CPY $05
84:9EBC   8  16   BCC $84:9EC0      ; Projectile left of receiver retains zero direction.
84:9EBE   8  16   BRA $84:9EB0
```

### 84:9EC0

Store contact for a later weapon visit

```asm
; Source    M   X   Instruction       Interpretation
84:9EC0   8  16   LDA $0004
84:9EC3   8  16   PHA
84:9EC4   8  16   LDA $0005
84:9EC7   8  16   PHA
84:9EC8   8  16   PHX               ; Preserve the weapon address.
84:9EC9   8  16   JSL $84A544       ; Call the contact calculation with X16.
84:9ECD   8  16   PLX               ; Restore the projectile slot.
84:9ECE   8  16   REP #$20
84:9ED0  16  16   LDA $0000
84:9ED3  16  16   STA $0033,X       ; Save X as a word at +$33.
84:9ED6  16  16   LDA $0002
84:9ED9  16  16   STA $0035,X       ; Save Y as a word at +$35.
84:9EDC  16  16   SEP #$30          ; Restore byte widths and retrieve saved result flags.
84:9EDE   8   8   PLA
84:9EDF   8   8   BEQ $84:9EE3
84:9EE1   8   8   SEP #$40
84:9EE3   8   8   PLA
84:9EE4   8   8   RTL
```

### 84:9EE9

Special response zero

```asm
; Source    M   X   Instruction       Interpretation
84:9EE9   8  16   LDX $0000
84:9EEC   8  16   LDA #$04
84:9EEE   8  16   STA $0001,X       ; Set weapon phase four.
84:9EF1   8  16   STZ $0002,X       ; Clear subphase.
84:9EF4   8  16   LDA $000A,X
84:9EF7   8  16   CMP #$1D
84:9EF9   8  16   BEQ $84:9EFE
84:9EFB   8  16   INC $0030,X       ; Increment the contact gate on selector one.
84:9EFE   8  16   STZ $0004
84:9F01   8  16   INC $0005         ; Increment result flag.
84:9F04   8  16   LDA #$10
84:9F06   8  16   JSL $8088A2
84:9F0A   8  16   RTS
```

### 84:9F0B

Special response two

```asm
; Source    M   X   Instruction       Interpretation
84:9F0B   8  16   LDX $0000
84:9F0E   8  16   LDA #$08
84:9F10   8  16   STA $0001,X       ; Write phase eight alone. The prior subphase affects what runs next.
84:9F13   8  16   RTS
```

### 81:8425

One pose-dependent admission caller

```asm
; Source    M   X   Instruction       Interpretation
81:8425   8   8   LDA $59           ; A pending request bypasses the input edge test.
81:8427   8   8   BNE $81:842F
81:8429   8   8   LDA $3B
81:842B   8   8   BIT #$40          ; With no request require edge bit $40.
81:842D   8   8   BEQ $81:8434
81:842F   8   8   LDA #$09          ; Pass pose base nine.
81:8431   8   8   JSR $93A8         ; Call the status-dependent admission routine.
```

### 81:8327

One fixed-pose admission caller

```asm
; Source    M   X   Instruction       Interpretation
81:8327   8   8   LDA $59           ; Test the pending request before the edge bits.
81:8329   8   8   BNE $81:8331
81:832B   8   8   LDA $3B
81:832D   8   8   BIT #$40
81:832F   8   8   BEQ $81:8339
81:8331   8   8   LDA #$00
81:8333   8   8   CLC
81:8334   8   8   ADC $73           ; Add player +$73 to the pose base.
81:8336   8   8   JSR $942B         ; Use the alternate admission routine.
```

### 81:942B

Alternate pose base

```asm
; Source    M   X   Instruction       Interpretation
81:942B   8   8   STA $0000         ; Save caller pose byte for the doubled offset at $9495.
```

### 81:A2C8

Weapon update

```asm
; Source    M   X   Instruction       Interpretation
81:A2C8   8   8   LDX $01           ; Read the primary phase as a byte offset.
81:A2CA   8   8   JSR ($A2D2,X)     ; Indexed call through the bank $81 word table.
81:A2CD   8   8   JSL $848FCA       ; Every returning phase runs the shared post-update service, including retirement.
81:A2D1   8   8   RTL               ; Return long to the bank $80 bridge.
```

### 81:A2DC

Initialize the semi-charged projectile

```asm
; Source    M   X   Instruction       Interpretation
81:A2DC   8   8   JSR $A54C         ; Shared setup also computes X and leaves a signed Y offset in scratch.
81:A2DF   8   8   INC $0C25         ; Increment the shared charged-shot count here, after allocation.
81:A2E2   8   8   LDA #$FF
81:A2E4   8   8   STA $10           ; Set +$10 to $FF.
81:A2E6   8   8   REP #$21
81:A2E8  16   8   LDA $0BB0
81:A2EB  16   8   ADC $0002         ; Add the signed muzzle Y offset to current player integer Y.
81:A2EE  16   8   STA $08           ; Only initialization writes Y for this selector in the muzzle attachment path.
81:A2F0  16   8   LDA #$BE21
81:A2F3  16   8   STA $20           ; Initial contact descriptor.
81:A2F5  16   8   LDA #$AAF3
81:A2F8  16   8   STA $31           ; Store a second short reference.
81:A2FA  16   8   LDA #$0600
81:A2FD  16   8   BIT $10           ; BIT in A16 tests bit six of +$11 through the overflow flag.
81:A2FF  16   8   BVS $81:A304      ; Face right for +$0600, otherwise use -$0600.
81:A301  16   8   LDA #$FA00
81:A304  16   8   STA $1A           ; Write signed 8.8 horizontal velocity.
81:A306  16   8   STZ $1C           ; Clear vertical velocity.
81:A308  16   8   LDX $1F9F         ; The index register remains eight bits.
81:A30B  16   8   BPL $81:A30F
81:A30D  16   8   STZ $1A           ; Clear horizontal velocity if bit seven of $1F9F was set.
81:A30F  16   8   SEP #$20
81:A311   8   8   JSL $8280B4       ; Process the initial presentation before sequence selection.
81:A315   8   8   LDA #$0E
81:A317   8   8   STA $16           ; Set resource $0E.
81:A319   8   8   LDA #$00
81:A31B   8   8   JSL $848F07       ; Select sequence zero.
81:A31F   8   8   RTS
```

### 81:A320

Resume and advance the launch or flight state

```asm
; Source    M   X   Instruction       Interpretation
81:A320   8   8   LDA #$02
81:A322   8   8   STA $01           ; Phase six first restores phase two, keeping +$02.
81:A324   8   8   LDX $02
81:A326   8   8   JSR ($A33C,X)     ; Phase two enters at $A324 and indexes the secondary word table.
81:A329   8   8   JSL $8280B4       ; Process presentation after motion or attachment.
81:A32D   8   8   LDA $0E
81:A32F   8   8   BNE $81:A33B      ; Nonzero display status retains the chosen subphase.
81:A331   8   8   LDA #$08
81:A333   8   8   STA $01           ; Zero schedules phase eight.
81:A335   8   8   LDA #$04
81:A337   8   8   STA $02           ; Select its direct release subphase four.
81:A339   8   8   STA $30           ; Also store four in the response byte.
81:A33B   8   8   RTS
```

### 81:A340

Attached launch

```asm
; Source    M   X   Instruction       Interpretation
81:A340   8   8   LDX $03
81:A342   8   8   BNE $81:A34C      ; Skip setup once +$03 is nonzero.
81:A344   8   8   INC $03           ; Increment entry latch.
81:A346   8   8   LDA #$00
81:A348   8   8   JSL $848F07       ; Select sequence zero. Durations 2,2,2,2 load the negative status after eight advances.
81:A34C   8   8   LDA $0F
81:A34E   8   8   BPL $81:A356      ; Test the old sequence status before advancing.
81:A350   8   8   LDA #$02
81:A352   8   8   STA $02           ; Negative status schedules free flight on the next visit.
81:A354   8   8   STZ $03           ; Reopen its initialization latch.
81:A356   8   8   JSL $848EEA       ; Even a transition visit advances the current sequence.
81:A35A   8   8   JSR $A56E         ; Refresh integer X at the muzzle and preserve this shot Y.
81:A35D   8   8   REP #$20
81:A35F  16   8   LDA $0F
81:A361  16   8   AND #$007F        ; Mask updated status to seven bits.
81:A364  16   8   CLC
81:A365  16   8   ADC #$BE21        ; Add this byte offset to the contact descriptor base without scaling.
81:A368  16   8   STA $20           ; Update the active descriptor.
81:A36A  16   8   SEP #$20
81:A36C   8   8   RTS
```

### 81:A36D

Free flight

```asm
; Source    M   X   Instruction       Interpretation
81:A36D   8   8   LDX $03
81:A36F   8   8   BNE $81:A382      ; A nonzero entry latch skips both descriptor and sequence setup.
81:A371   8   8   INC $03           ; Mark setup complete.
81:A373   8   8   REP #$20
81:A375  16   8   LDA #$BE31
81:A378  16   8   STA $20           ; Use the fixed flight descriptor.
81:A37A  16   8   SEP #$20
81:A37C   8   8   LDA #$01
81:A37E   8   8   JSL $848F07       ; Select sequence one.
81:A382   8   8   JSL $82820A       ; Integrate signed velocities without applying gravity.
81:A386   8   8   JSL $848EEA       ; Advance animation after movement.
81:A38A   8   8   RTS
```

### 81:A38B

Primary phase four

```asm
; Source    M   X   Instruction       Interpretation
81:A38B   8   8   LDX $02
81:A38D   8   8   JSR ($A395,X)     ; Dispatch via the response subphase.
81:A390   8   8   JSL $8280B4       ; Run presentation after each local return.
81:A394   8   8   RTS
```

### 81:A399

Response setup

```asm
; Source    M   X   Instruction       Interpretation
81:A399   8   8   REP #$31
81:A39B  16  16   LDA $33
81:A39D  16  16   STA $05           ; Restore saved integer X.
81:A39F  16  16   LDA $35
81:A3A1  16  16   STA $08           ; Restore saved integer Y.
81:A3A3  16  16   SEP #$30
81:A3A5   8   8   LDA #$02
81:A3A7   8   8   STA $02           ; Set response subphase two.
81:A3A9   8   8   INC $30           ; Increment +$30.
81:A3AB   8   8   LDA #$03
81:A3AD   8   8   JSL $848F07       ; Select sequence three. Six two-visit delays precede the negative status.
81:A3B1   8   8   RTS
```

### 81:A3B2

Response completion

```asm
; Source    M   X   Instruction       Interpretation
81:A3B2   8   8   LDA $0F
81:A3B4   8   8   BPL $81:A3BF      ; Positive or zero status branches to the animation advance.
81:A3B6   8   8   LDA #$08
81:A3B8   8   8   STA $01           ; Negative status schedules phase eight.
81:A3BA   8   8   LDA #$04
81:A3BC   8   8   STA $02           ; Select the direct release entry without advancing this sequence.
81:A3BE   8   8   RTS
```

### 81:A3BF

Response still active

```asm
; Source    M   X   Instruction       Interpretation
81:A3BF   8   8   JSL $848EEA       ; Advance the current sequence.
81:A3C3   8   8   RTS
```

### 81:A3C4

Phase eight

```asm
; Source    M   X   Instruction       Interpretation
81:A3C4   8   8   LDX $02
81:A3C6   8   8   JMP ($A3C9,X)     ; Tail jump through three words, preserving the primary phase call return.
```

### 81:A54C

Shared projectile setup

```asm
; Source    M   X   Instruction       Interpretation
81:A54C   8   8   LDA #$02
81:A54E   8   8   STA $01           ; Set primary phase two.
81:A550   8   8   STZ $18           ; Clear +$18.
81:A552   8   8   LDY #$04
81:A554   8   8   LDA $0A
81:A556   8   8   CMP #$01          ; Compare pool selector with one.
81:A558   8   8   BNE $81:A55C
81:A55A   8   8   LDY #$06          ; This selector chooses low flags six, other callers get four.
81:A55C   8   8   STY $0000
81:A55F   8   8   LDX $1F7A
81:A562   8   8   LDA $0BB9
81:A565   8   8   AND #$70          ; Keep player flag bits four through six.
81:A567   8   8   ORA $0000
81:A56A   8   8   STA $11           ; Apply selected low flags to the projectile.
81:A56C   8   8   STZ $30           ; Clear response byte and fall through to positioning.
```

### 81:A56E

Common muzzle positioning

```asm
; Source    M   X   Instruction       Interpretation
81:A56E   8   8   LDX $3C           ; Index the muzzle displacement data by projectile +$3C.
81:A570   8   8   LDA $BE39,X       ; Fetch horizontal magnitude.
81:A573   8   8   STA $0000
81:A576   8   8   STZ $0001         ; Zero extend X.
81:A579   8   8   STZ $0003
81:A57C   8   8   LDA $BE3A,X       ; Read signed vertical displacement.
81:A57F   8   8   STA $0002
81:A582   8   8   BPL $81:A587
81:A584   8   8   DEC $0003         ; Extend negative Y into the high byte.
81:A587   8   8   REP #$20          ; Widen A only.
81:A589  16   8   LDA $0000
81:A58C  16   8   BIT $10
81:A58E  16   8   BVS $81:A594      ; Keep the positive magnitude for bit six of +$11 set.
81:A590  16   8   EOR #$FFFF
81:A593  16   8   INC A             ; Otherwise finish negating the displacement.
81:A594  16   8   CLC
81:A595  16   8   ADC $0BAD
81:A598  16   8   STA $05           ; Add signed displacement to player integer X and store it without changing the fraction.
81:A59A  16   8   LDX $0A
81:A59C  16   8   CPX #$01
81:A59E  16   8   BEQ $81:A5A9      ; Selector one skips the common player-Y update on every call.
81:A5A0  16   8   LDA $0BB0
81:A5A3  16   8   CLC
81:A5A4  16   8   ADC $0002
81:A5A7  16   8   STA $08           ; Other users also receive player Y plus signed offset.
81:A5A9  16   8   SEP #$20
81:A5AB   8   8   RTS
```

### 81:A3CF

Terminal setup

```asm
; Source    M   X   Instruction       Interpretation
81:A3CF   8   8   REP #$31
81:A3D1  16  16   LDA $33
81:A3D3  16  16   STA $05           ; Restore contact X.
81:A3D5  16  16   LDA $35
81:A3D7  16  16   STA $08           ; Restore contact Y.
81:A3D9  16  16   SEP #$30
81:A3DB   8   8   INC $30           ; Increment the response byte.
81:A3DD   8   8   LDA #$02
81:A3DF   8   8   STA $02           ; Select terminal subphase two.
81:A3E1   8   8   JSL $8280B4       ; Process display before selecting sequence two. Delays 2,4,2 precede the negative status.
81:A3E5   8   8   LDA #$02
81:A3E7   8   8   JSL $848F07
81:A3EB   8   8   RTS
```

### 81:A3EC

Terminal wait

```asm
; Source    M   X   Instruction       Interpretation
81:A3EC   8   8   LDA $0F
81:A3EE   8   8   BPL $81:A3F4      ; Nonnegative status leaves subphase two running.
81:A3F0   8   8   LDA #$04
81:A3F2   8   8   STA $02           ; Negative schedules release on the next visit.
81:A3F4   8   8   JSL $8280B4
81:A3F8   8   8   JSL $848EEA       ; Advance even on this final wait visit.
81:A3FC   8   8   RTS
```

### 81:A3FD

Balanced retirement

```asm
; Source    M   X   Instruction       Interpretation
81:A3FD   8   8   DEC $0BDD         ; Decrement total projectiles.
81:A400   8   8   DEC $0C25         ; Decrement charged ownership.
81:A403   8   8   JSL $8283A3       ; Clear the slot and return through the main phase service.
81:A407   8   8   RTS
```

### 82:83A3

Clear the released slot

```asm
; Source    M   X   Instruction       Interpretation
82:83A3   8   8   REP #$20
82:83A5  16   8   STZ $00           ; Clear +$00 through +$03 in words.
82:83A7  16   8   STZ $02
82:83A9  16   8   STZ $0E           ; Clear display and status.
82:83AB  16   8   STZ $2C           ; Clear the contact word. Coordinate fractions are not touched.
82:83AD  16   8   SEP #$20
82:83AF   8   8   RTL
```

### 82:80B4

Visibility test affecting ownership

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020
82:80C0  16   8   CMP #$0140
82:80C3  16   8   BCS $82:80D4      ; Camera-relative integer X outside [-32,288) fails for ordinary differences.
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010
82:80CF  16   8   CMP #$0100
82:80D2  16   8   BCC $82:80D9      ; Camera-relative integer Y in [-16,240) passes.
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; Clear the full display byte on failure. The phase two caller tests this result.
82:80D8   8   8   RTL
```

### 82:80D9

Inside display bounds

```asm
; Source    M   X   Instruction       Interpretation
82:80D9   8   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Mark +$0E with $81 before further presentation processing.
```

### 82:820A

No-acceleration motion path

```asm
; Source    M   X   Instruction       Interpretation
82:820A   8   8   PHP               ; Save caller status.
82:820B   8   8   REP #$21
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A           ; Add 8.8 velocity to low X word including fraction.
82:8211  16   8   STA $04
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B
82:8219   8   8   BPL $82:821C
82:821B   8   8   DEC A
82:821C   8   8   ADC $06           ; Propagate sign and carry to X high byte.
82:821E   8   8   STA $06
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract vertical velocity from low Y word.
82:8227  16   8   STA $07
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000         ; Propagate sign and borrow to Y high byte.
82:823A   8   8   STA $09
82:823C   8   8   PLP               ; Restore byte widths for the caller.
```

### 82:823D

Motion return

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; Return long to the sequence update.
```

### 84:8EEA

Sequence control clock

```asm
; Source    M   X   Instruction       Interpretation
84:8EEA   8   8   PHP
84:8EEB   8   8   PHB
84:8EEC   8   8   SEP #$30
84:8EEE   8   8   DEC $13           ; Decrement the one-byte delay first.
84:8EF0   8   8   BNE $84:8F4F      ; Skip transition while nonzero.
84:8EF2   8   8   LDA #$AF
84:8EF4   8   8   PHA
84:8EF5   8   8   PLB
84:8EF6   8   8   REP #$21
84:8EF8  16   8   LDA $14
84:8EFA  16   8   ADC #$0003        ; Advance three bytes.
84:8EFD  16   8   LDY $0F
84:8EFF  16   8   BPL $84:8F38      ; A nonnegative old status follows the next entry.
84:8F01  16   8   STA $14
84:8F03  16   8   ADC ($14)         ; With a negative old status apply the relative displacement.
84:8F05  16   8   BRA $84:8F38      ; Join the common state loader.
```

### 84:8F38

Sequence control outputs

```asm
; Source    M   X   Instruction       Interpretation
84:8F38  16  16   STA $14           ; Store the new record address.
84:8F3A  16  16   SEP #$30
84:8F3C   8   8   LDA ($14)
84:8F3E   8   8   STA $13           ; Reload its delay.
84:8F40   8   8   LDY #$01
84:8F42   8   8   LDA ($14),Y
84:8F44   8   8   STA $0F           ; Install status byte at +$0F.
84:8F46   8   8   INY
84:8F47   8   8   LDA ($14),Y
84:8F49   8   8   STA $17
84:8F4B   8   8   LDA #$80
84:8F4D   8   8   TSB $17           ; Set the pending update bit in +$17.
84:8F4F   8   8   PLB
84:8F50   8   8   PLP               ; Restore caller status.
```

### 84:8F51

Sequence service return

```asm
; Source    M   X   Instruction       Interpretation
84:8F51   8   8   RTL               ; Return long in the restored width mode.
```

## Sources

- `docs/parity/native-code/x1/x1-buster-charge.md`
- `tools/parity/extract_x1_basic_buster.py`
- `tools/parity/extract_x1_charge_admission.py`
- `XSharp/Engine/Entities/Weapons/BusterSemiCharged.cs`
- `XSharp.Tests/Mmx1BasicBusterResearchTests.cs`
- `MegaEDXCore/Research/mmx1-basic-buster.json`

## Open questions

- This is a static reading of the supplied US image. The two projects carry matching basic Buster research records. No emulator or managed execution was used. The actor identity comes from the charge tables and player code, independently of stage IDs.
- The entry, all phase tables and the common receiver path are covered. Other receivers may bypass that path. Phase four and the alternative phase eight entry are conditional on response data, with no claim that every special response is reachable for this selector.
- The word $AAF3 in +$31 has no proven consumer in this review. A negative $1F9F freezes initial horizontal velocity, with its gameplay conditions unresolved. Display status after priority processing, exact screen output and the shared post-update internals remain outside this controller trace.

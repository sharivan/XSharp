# X1 — Ordinary full-charge buster, admission and contact responses

The X1 USA 1.0 player-weapon pool has no placement family. Level $02 of the charge controller maps to request $08. Both player firing paths halve that request and assign $03 through $86:BA7A. State zero acquires charged ownership and captures both integer gun coordinates. Preparation follows only integer X. With uninterrupted updates, launch on age six sets speed to eight pixels per tick and age seven first moves. Contact depends on the receiver. A surviving ordinary target selects impact at the saved point, while defeat selects $06 and resumes the interrupted preparation or flight on the next visit. Offscreen release skips impact.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player $0BA8 | +$33 | 1 | Base weapon is zero. It bypasses special energy accounting. | `81:93B6`, `81:94CE`, `81:9D3D` |
| Player $0BA8 | +$35 | 1 | Total shot ownership at $0BDD, counted on activation and released at disposal. | `81:93AB`, `81:93E6`, `81:9476`, `83:8D29` |
| Player $0BA8 | +$59 | 1 | Request $08 from charge stage two selects weapon $03 after halving. | `81:98A2`, `81:94A5`, `81:94B5`, `81:94B7`, `81:94B9` |
| Player $0BA8 | +$7D | 1 | Charged ownership at $0C25, acquired on initialization and tested before new charge processing. | `81:97C8`, `81:94AD`, `83:8C54`, `83:8D2C` |
| Weapon | +$00 | 1 | Activity becomes one in a claimed record. A positive value bypasses alternate dispatch. | `81:93E8`, `81:9478`, `80:D41C`, `82:83A5` |
| Weapon | +$01 | 1 | Even state offset. Contact logic can assign $04, $06 or $08. | `83:8C3E`, `83:8C50`, `84:9EEE`, `84:9E9D`, `84:9E7F` |
| Weapon | +$02 | 1 | Substate selects preparation or flight in $02 and the terminal path in $08. | `83:8C7F`, `83:8CB5`, `83:8CE8`, `83:8D1A` |
| Weapon | +$03 | 1 | Once-per-substate latch. Entering flight and a surviving target impact clear it. | `83:8CA1`, `83:8CA5`, `83:8CB7`, `83:8CC0`, `84:9E85` |
| Weapon | +$04 | 3 | Horizontal position with a low fractional byte and integer word at +$05. | `83:9542`, `83:8DAC`, `82:8241`, `82:8245`, `82:8251`, `83:8CF7` |
| Weapon | +$07 | 3 | Y fraction and integer word. Preparation retains both. Contact replaces the integer part. | `83:954B`, `83:8CFB`, `83:8D4E` |
| Weapon | +$0A | 1 | ID $03 in the player-weapon pool, independent of placement IDs. | `81:94BC`, `80:D449`, `84:9E15` |
| Weapon | +$0E | 1 | Range status. Zero during active processing selects delayed release. | `80:D447`, `82:80D6`, `83:8C8C` |
| Weapon | +$0F | 1 | Bit 7 marks sequence completion. The low nibble indexes the contact descriptor. | `84:8F44`, `83:8CAF`, `83:8D14`, `83:8D5F`, `83:8D73` |
| Weapon | +$11 | 1 | Bit 6 chooses positive X through word BIT at +$10. Facing is captured once. | `83:8C66`, `83:9536`, `83:8DA0`, `83:8CCD` |
| Weapon | +$13 | 1 | Sequence countdown advances only at the explicit step calls. | `84:8EEE`, `84:8F3E` |
| Weapon | +$14 | 2 | Cursor within DB $AF. Selector words 0, 1, 2 and 3 are relative to $AF:E4E7 and point to three-byte records. | `84:8EF8`, `84:8F38` |
| Weapon | +$16 | 1 | Sequence group $9E selects the directory entry at $AF:A1DA. | `83:8C76`, `84:8F0E`, `84:8F1C` |
| Weapon | +$1A | 2 | Signed 8.8 X velocity. Recycled values survive setup until replaced by $0800 or $F800. | `83:8CD4`, `82:8243`, `84:9EA9` |
| Weapon | +$20 | 2 | Contact word in DB $86. Nibbles 0, 1, 2, 3 select $BE9C, $BEA0, $BEA4, $BEA8. | `83:8D75`, `83:8D7A`, `83:8D7D`, `84:9B64` |
| Weapon | +$30 | 1 | Contact inhibit. Two at birth, zero in preparation and flight, nonzero during impact or disposal. | `83:8C52`, `83:8CA7`, `83:8CC6`, `84:9B5F`, `84:9E8F`, `83:8C98` |
| Weapon | +$31 | 2 | Local base $AB9A used through an indirect read in DB $85. | `83:8C6E`, `83:8C72`, `84:8FFE`, `84:9000` |
| Weapon | +$33 | 4 | Two saved integer contact words X then Y. Restored only by the two contact entries. | `84:9ED3`, `84:9ED9`, `83:8CF5`, `83:8CF9`, `83:8D48`, `83:8D4C` |
| Weapon | +$3C | 1 | Captured even byte offset into the gun coordinate pairs. | `81:941E`, `81:9496`, `83:9518`, `83:8D82` |
| Receiver | +$27 | 1 | Low seven health bits enter the subtraction. Ordinary result marks bit 7. | `84:9E69`, `84:9E6B`, `84:9E75`, `84:9E94`, `84:9EA2` |
| Receiver | +$28 | 1 | Response row index. A row word is relative to DB:$EF37. | `84:9E1E`, `84:9E25`, `84:9E40` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F6AB` | `F0 F6` | `80` | `80:F6F0` | `80:D44D` | Program bank $80, $F6A5 plus twice the player-weapon ID $03. |
| `83:8C44` | `4E 8C` | `83` | `83:8C4E` | `83:8C40` | Bank $83 state $00 initialization. |
| `83:8C46` | `7F 8C` | `83` | `83:8C7F` | `83:8C40` | State $02 active path. |
| `83:8C48` | `34 8D` | `83` | `83:8D34` | `83:8C40` | State $04 alternate contact path. |
| `83:8C4A` | `79 8C` | `83` | `83:8C79` | `83:8C40` | State $06 return to active processing. |
| `83:8C4C` | `E8 8C` | `83` | `83:8CE8` | `83:8C40` | State $08 terminal path. |
| `83:8C9D` | `A1 8C` | `83` | `83:8CA1` | `83:8C81` | Active substate $00 preparation. |
| `83:8C9F` | `C0 8C` | `83` | `83:8CC0` | `83:8C81` | Active substate $02 flight. |
| `83:8CED` | `F3 8C` | `83` | `83:8CF3` | `83:8CEA` | Terminal substate $00 begin impact. |
| `83:8CEF` | `14 8D` | `83` | `83:8D14` | `83:8CEA` | Terminal substate $02 wait. |
| `83:8CF1` | `29 8D` | `83` | `83:8D29` | `83:8CEA` | Terminal substate $04 dispose. |
| `83:8D42` | `46 8D` | `83` | `83:8D46` | `83:8D36` | Alternate substate $00 restore the contact point. |
| `83:8D44` | `5F 8D` | `83` | `83:8D5F` | `83:8D36` | Alternate substate $02 wait. |
| `83:951B` | `39 BE` | `86` | `86:BE39` | `83:951A` | Unsigned muzzle X at DB $86 plus the captured byte-pair index. |
| `83:9527` | `3A BE` | `86` | `86:BE3A` | `83:9526` | Signed muzzle Y at the adjacent byte. |
| `83:8D85` | `39 BE` | `86` | `86:BE39` | `83:8D84` | Preparation reuses the same X lookup. |
| `83:8D91` | `3A BE` | `86` | `86:BE3A` | `83:8D90` | The Y read feeds only scratch storage during preparation. |
| `81:98A0` | `71 BA` | `86` | `86:BA71` | `81:989F` | Charge stage $02 indexes byte $BA73 for request $08. |
| `81:94BA` | `76 BA` | `86` | `86:BA76` | `81:94B9` | Half-request index four selects byte $BA7A, value $03. |
| `83:8D7B` | `9C BE` | `86` | `86:BE9C` | `83:8D7A` | Immediate base word for the contact descriptor calculation. DB $86 supplies the table bank. |
| `84:9E26` | `37 EF` | `86` | `86:EF37` | `84:9E25` | DB $86 response row offsets. Receiver +$28 is doubled. |
| `84:9E41` | `37 EF` | `86` | `86:EF37` | `84:9E40` | Byte response at base plus row displacement plus ID $03. |
| `84:9EE5` | `E9 9E` | `84` | `84:9EE9` | `84:9E4B` | Special byte $80 selects the first bank $84 word. |
| `84:9EE7` | `0B 9F` | `84` | `84:9F0B` | `84:9E4B` | Special byte $82 selects the second word. Reachability for this weapon remains open. |
| `AF:A1DA` | `E7 E4 AF` | encoded | `AF:E4E7` | `84:8F1C` | Sequence group $9E at $AF:A000 + 3 times the group. The third byte read at $84:8F24 selects bank $AF. |
| `80:D239` | `10 D4` | `80` | `80:D410` | `80:D238` | Otherwise run the sign-filtered scan. |
| `80:D23E` | `F3 D3` | `80` | `80:D3F3` | `80:D23D` | Process all active player weapons. |
| `80:D400` | `39 D4` | `80` | `80:D439` | `80:D3FF` | Normal processing includes the position snapshot. |
| `80:D41F` | `43 D4` | `80` | `80:D443` | `80:D41E` | Enter after the previous-position stores. |
| `80:D428` | `B4 80 82` | encoded | `82:80B4` | `80:D427` | Only perform the range service. |
| `80:F6F1` | `3E 8C 83` | encoded | `83:8C3E` | `80:F6F0` | Long call uses the complete $83:8C3E operand. |
| `83:8C69` | `18 95 83` | encoded | `83:9518` | `83:8C68` | Sample the initial muzzle. |
| `83:8D3A` | `CA 8F 84` | encoded | `84:8FCA` | `83:8D39` | Service the pending request. |
| `83:8D3E` | `B4 80 82` | encoded | `82:80B4` | `83:8D3D` | Update range with no immediate state change here. |
| `83:8C85` | `CA 8F 84` | encoded | `84:8FCA` | `83:8C84` | The shared service saves P before selecting byte mode and restores it on return. |
| `83:8C89` | `B4 80 82` | encoded | `82:80B4` | `83:8C88` | The range entry forces M16 and returns M8. |
| `83:8C9B` | `71 8D` | `83` | `83:8D71` | `83:8C9A` | Both branches recompute the contact descriptor. |
| `83:8CAC` | `07 8F 84` | encoded | `84:8F07` | `83:8CAB` | Start sequence zero. |
| `83:8CBA` | `EA 8E 84` | encoded | `84:8EEA` | `83:8CB9` | Advance the sequence on either outcome. |
| `83:8CBE` | `82 8D` | `83` | `83:8D82` | `83:8CBD` | Even the transition visit ends by updating muzzle X. |
| `83:8CDB` | `07 8F 84` | encoded | `84:8F07` | `83:8CDA` | Begin sequence one. |
| `83:8D06` | `B4 80 82` | encoded | `82:80B4` | `83:8D05` | Refresh range. |
| `83:8D0C` | `07 8F 84` | encoded | `84:8F07` | `83:8D0B` | Start sequence two. |
| `83:8D10` | `CA 8F 84` | encoded | `84:8FCA` | `83:8D0F` | Process the pending request. |
| `83:8D1D` | `B4 80 82` | encoded | `82:80B4` | `83:8D1C` | Refresh range even after selecting disposal. |
| `83:8D21` | `CA 8F 84` | encoded | `84:8FCA` | `83:8D20` | Process pending work. |
| `83:8D25` | `EA 8E 84` | encoded | `84:8EEA` | `83:8D24` | Advance the sequence last. |
| `83:8D30` | `A3 83 82` | encoded | `82:83A3` | `83:8D2F` | Clear the record through the weapon release helper. |
| `83:8D5B` | `07 8F 84` | encoded | `84:8F07` | `83:8D5A` | Select sequence three. |
| `80:D22D` | `2E 81 81` | encoded | `81:812E` | `80:D22C` | Call player logic in bank $81. |
| `81:93C1` | `3E 83 82` | encoded | `82:833E` | `81:93C0` | Request a slot. |
| `81:93C7` | `A5 94` | `81` | `81:94A5` | `81:93C6` | Verify the request and populate its ID. |
| `81:93D0` | `FA 9F` | `81` | `81:9FFA` | `81:93CF` | Issue the request-dependent command. |
| `81:93DD` | `CD 88 80` | encoded | `80:88CD` | `81:93DC` | Map a request and capture the pose after sequence selection. |
| `81:93EF` | `3D 9D` | `81` | `81:9D3D` | `81:93EE` | Only the separate ID $02 can request the extra record here. |
| `81:9411` | `07 8F 84` | encoded | `84:8F07` | `81:9410` | Map a request and capture the pose after sequence selection. |
| `81:9453` | `3E 83 82` | encoded | `82:833E` | `81:9452` | Allocate from the same pool. |
| `81:9459` | `A5 94` | `81` | `81:94A5` | `81:9458` | Map the request. |
| `81:9462` | `FA 9F` | `81` | `81:9FFA` | `81:9461` | Capture the alternate firing pose without the low-nibble addition. |
| `81:946F` | `CD 88 80` | encoded | `80:88CD` | `81:946E` | Capture the alternate firing pose without the low-nibble addition. |
| `81:947F` | `3D 9D` | `81` | `81:9D3D` | `81:947E` | Capture the alternate firing pose without the low-nibble addition. |
| `81:949D` | `07 8F 84` | encoded | `84:8F07` | `81:949C` | Set the parent sequence. |
| `81:8337` | `2B 94` | `81` | `81:942B` | `81:8336` | Pass the direct pose to $942B. |
| `81:8432` | `A8 93` | `81` | `81:93A8` | `81:8431` | Pass pose nine to $93A8. |
| `84:9E66` | `A2 88 80` | encoded | `80:88A2` | `84:9E65` | A receiver that survives ordinary subtraction sends the shot into impact. |
| `84:9E7A` | `A2 88 80` | encoded | `80:88A2` | `84:9E79` | A receiver that survives ordinary subtraction sends the shot into impact. |
| `84:9ECA` | `44 A5 84` | encoded | `84:A544` | `84:9EC9` | Compute the contact point using the two boxes. |
| `84:9F07` | `A2 88 80` | encoded | `80:88A2` | `84:9F06` | Issue one command. |
| `83:8CE0` | `3E 82 82` | encoded | `82:823E` | `83:8CDF` | Add signed horizontal speed to the full coordinate. |
| `83:8CE4` | `EA 8E 84` | encoded | `84:8EEA` | `83:8CE3` | Advance the sequence. |
| `83:8D6D` | `EA 8E 84` | encoded | `84:8EEA` | `83:8D6C` | Step only when the previous completion flag is clear. |
| `81:9891` | `D5 98` | `81` | `81:98D5` | `81:9890` | Translate the charge stage to a pending request. |
| `81:98A7` | `85 9E` | `81` | `81:9E85` | `81:98A6` | Translate the charge stage to a pending request. |
| `84:9B65` | `0E 9C 84` | encoded | `84:9C0E` | `84:9B64` | Test the two contact descriptors. |
| `84:9B6B` | `10 9E` | `84` | `84:9E10` | `84:9B6A` | A hit tail-jumps to the response service. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D233

Select the player-weapon pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D233   8   8   LDX $1F13         ; Read the weapon gate.
80:D236   8   8   BEQ $80:D23D      ; Zero selects the normal pass.
80:D238   8   8   JSR $D410         ; Otherwise run the sign-filtered scan.
```

### 80:D23B

Rejoin after the alternate pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D23B   8   8   BRA $80:D240      ; Skip the normal scan.
```

### 80:D23D

Call the normal scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D23D   8   8   JSR $D3F3         ; Process all active player weapons.
```

### 80:D3F3

Visit the eight $40-byte player-weapon records in order.

```asm
; Source    M   X   Instruction       Interpretation
80:D3F3   8   8   REP #$20
80:D3F5  16   8   LDA #$1228        ; Begin at $1228.
80:D3F8  16   8   TCD               ; Set D to this weapon.
80:D3F9  16   8   SEP #$30
80:D3FB   8   8   LDA $00
80:D3FD   8   8   BEQ $80:D402      ; Skip inactive records.
80:D3FF   8   8   JSR $D439         ; Normal processing includes the position snapshot.
80:D402   8   8   REP #$21
80:D404  16   8   TDC
80:D405  16   8   ADC #$0040        ; Advance by $40.
80:D408  16   8   CMP #$1428
80:D40B  16   8   BCC $80:D3F8      ; Continue up to $13E8.
80:D40D  16   8   SEP #$30
80:D40F   8   8   RTS
```

### 80:D410

The alternate pass dispatches only negative activity values.

```asm
; Source    M   X   Instruction       Interpretation
80:D410   8   8   REP #$20
80:D412  16   8   LDA #$1228
80:D415  16   8   TCD
80:D416  16   8   SEP #$30
80:D418   8   8   LDA $00
80:D41A   8   8   BEQ $80:D42B      ; Skip inactive records.
80:D41C   8   8   BPL $80:D423      ; Positive activity bypasses the controller.
80:D41E   8   8   JSR $D443         ; Enter after the previous-position stores.
80:D421   8   8   BRA $80:D42B      ; Rejoin the increment.
```

### 80:D423

Preserve an existing range entry if needed.

```asm
; Source    M   X   Instruction       Interpretation
80:D423   8   8   LDA $0E
80:D425   8   8   BPL $80:D42B      ; Skip when status bit 7 is clear.
80:D427   8   8   JSL $8280B4       ; Only perform the range service.
80:D42B   8   8   REP #$21
80:D42D  16   8   TDC
80:D42E  16   8   ADC #$0040        ; Advance by $40.
80:D431  16   8   CMP #$1428
80:D434  16   8   BCC $80:D415      ; Repeat below $1428.
80:D436  16   8   SEP #$30
80:D438   8   8   RTS
```

### 80:D439

Dispatch by weapon ID after the optional position snapshot.

```asm
; Source    M   X   Instruction       Interpretation
80:D439   8   8   REP #$20
80:D43B  16   8   LDA $05
80:D43D  16   8   STA $22           ; Save previous integer X.
80:D43F  16   8   LDA $08
80:D441  16   8   STA $24           ; Save previous integer Y.
80:D443  16   8   SEP #$20
80:D445   8   8   LDA #$80
80:D447   8   8   TRB $0E           ; Clear range bit 7.
80:D449   8   8   LDA $0A           ; Read weapon ID.
80:D44B   8   8   ASL A             ; Double for a word offset.
80:D44C   8   8   TAX
80:D44D   8   8   JMP ($F6A5,X)     ; Bank $80 supplies the table and the short destination. ID $03 indexes $F6AB.
```

### 80:F6F0

Enter ordinary full charge in bank $83.

```asm
; Source    M   X   Instruction       Interpretation
80:F6F0   8   8   JSL $838C3E       ; Long call uses the complete $83:8C3E operand.
80:F6F4   8   8   RTS               ; Return to the scanner.
```

### 82:833E

Allocate from the player-weapon records.

```asm
; Source    M   X   Instruction       Interpretation
82:833E   8   8   REP #$30
82:8340  16  16   LDX #$1228        ; Begin with $1228.
82:8343  16  16   LDA $0000,X       ; Test activity and state together.
82:8346  16  16   BEQ $82:833B      ; Return success for a zero header word.
82:8348  16  16   TXA
82:8349  16  16   CLC
82:834A  16  16   ADC #$0040        ; Advance by $40.
82:834D  16  16   TAX
82:834E  16  16   CPX #$1428
82:8351  16  16   BCC $82:8343      ; Test all eight slots below $1428.
82:8353  16  16   SEP #$20
82:8355   8  16   LDA #$01          ; Failure returns a nonzero byte and wide indexes.
82:8357   8  16   RTL
```

### 82:833B

Return the free address in X16.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Force Z set and M8.
82:833D   8  16   RTL
```

### 83:8C3E

Dispatch the ordinary full-charge controller.

```asm
; Source    M   X   Instruction       Interpretation
83:8C3E   8   8   LDX $01           ; Read the even state offset.
83:8C40   8   8   JSR ($8C44,X)     ; Select a local subroutine through the five program-bank words at $8C44.
```

### 83:8C43

Return through the long bridge.

```asm
; Source    M   X   Instruction       Interpretation
83:8C43   8   8   RTL               ; After the selected subroutine returns, resume bank $80.
```

### 83:8C4E

Initialize charged ownership and the initial muzzle position.

```asm
; Source    M   X   Instruction       Interpretation
83:8C4E   8   8   LDA #$02
83:8C50   8   8   STA $01           ; Enter state $02.
83:8C52   8   8   STA $30           ; Inhibit contact during the otherwise uninitialized first visit.
83:8C54   8   8   INC $0C25         ; Increment the charged-weapon count.
83:8C57   8   8   LDA #$FF
83:8C59   8   8   STA $10           ; Initialize +$10 to $FF.
83:8C5B   8   8   STZ $18
83:8C5D   8   8   STZ $12           ; Clear the queue offset.
83:8C5F   8   8   LDA $0BB9
83:8C62   8   8   AND #$70
83:8C64   8   8   ORA #$06
83:8C66   8   8   STA $11           ; Combine bits 4 through 6 of player +$11 with $06.
83:8C68   8   8   JSL $839518       ; Sample the initial muzzle.
83:8C6C   8   8   LDA #$9A
83:8C6E   8   8   STA $31           ; Store the low byte of $AB9A.
83:8C70   8   8   LDA #$AB
83:8C72   8   8   STA $32           ; Store the high byte.
83:8C74   8   8   LDA #$9E
83:8C76   8   8   STA $16           ; Set sequence group $9E.
83:8C78   8   8   RTS               ; No range or motion call on this update.
```

### 83:8C79

State $06 resumes active processing on the same update.

```asm
; Source    M   X   Instruction       Interpretation
83:8C79   8   8   LDA #$02
83:8C7B   8   8   STA $01           ; Reset state to $02.
83:8C7D   8   8   STZ $30           ; Clear +$30 and fall through.
```

### 83:8C7F

Active substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
83:8C7F   8   8   LDX $02
83:8C81   8   8   JSR ($8C9D,X)     ; Run preparation or flight. Preparation returns M16 and flight returns M8.
```

### 83:8CE8

State $08 terminal dispatch.

```asm
; Source    M   X   Instruction       Interpretation
83:8CE8   8   8   LDX $02           ; Fetch the terminal substate.
83:8CEA   8   8   JMP ($8CED,X)     ; Jump into the bank $83 cleanup table.
```

### 83:8D34

State $04 has its own local substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
83:8D34   8   8   LDX $02
83:8D36   8   8   JSR ($8D42,X)     ; Invoke a bank $83 routine indexed by +$02.
83:8D39   8   8   JSL $848FCA       ; Service the pending request.
83:8D3D   8   8   JSL $8280B4       ; Update range with no immediate state change here.
83:8D41   8   8   RTS
```

### 83:8C84

Both paths process pending work and refresh range. The listed M16 is the preparation path.

```asm
; Source    M   X   Instruction       Interpretation
83:8C84  16   8   JSL $848FCA       ; The shared service saves P before selecting byte mode and restores it on return.
83:8C88  16   8   JSL $8280B4       ; The range entry forces M16 and returns M8.
```

### 83:8C8C

After the common range call both paths have byte widths.

```asm
; Source    M   X   Instruction       Interpretation
83:8C8C   8   8   LDA $0E
83:8C8E   8   8   BNE $83:8C9A      ; Nonzero status keeps the active state.
83:8C90   8   8   LDA #$08
83:8C92   8   8   STA $01           ; Offscreen selects state $08.
83:8C94   8   8   LDA #$04
83:8C96   8   8   STA $02           ; Select direct retirement substate $04.
83:8C98   8   8   STA $30           ; Mark +$30 as $04.
83:8C9A   8   8   JMP $8D71         ; Both branches recompute the contact descriptor.
```

### 83:8CA1

Preparation samples the old completion flag before stepping.

```asm
; Source    M   X   Instruction       Interpretation
83:8CA1   8   8   LDX $03
83:8CA3   8   8   BNE $83:8CAF      ; A set local step skips initialization.
83:8CA5   8   8   INC $03           ; Latch the preparation step.
83:8CA7   8   8   STZ $30           ; Clear status.
83:8CA9   8   8   LDA #$00
83:8CAB   8   8   JSL $848F07       ; Start sequence zero.
83:8CAF   8   8   LDA $0F
83:8CB1   8   8   BPL $83:8CB9      ; A clear sign bit keeps preparation active.
83:8CB3   8   8   LDA #$02
83:8CB5   8   8   STA $02           ; Select flight for the next visit.
83:8CB7   8   8   STZ $03           ; Clear the local step for flight setup.
83:8CB9   8   8   JSL $848EEA       ; Advance the sequence on either outcome.
83:8CBD   8   8   JMP $8D82         ; Even the transition visit ends by updating muzzle X.
```

### 83:8CC0

First flight visit sets speed without displacement.

```asm
; Source    M   X   Instruction       Interpretation
83:8CC0   8   8   LDX $03
83:8CC2   8   8   BNE $83:8CDF      ; Later visits branch into motion.
83:8CC4   8   8   INC $03           ; Latch that flight has started.
83:8CC6   8   8   STZ $30
83:8CC8   8   8   REP #$21          ; Enter word mode.
83:8CCA  16   8   LDA #$0800        ; Default to +8 in signed 8.8.
83:8CCD  16   8   BIT $10           ; Word BIT at +$10 reads bit 6 of +$11 as V.
83:8CCF  16   8   BVS $83:8CD4      ; A set bit keeps positive speed.
83:8CD1  16   8   LDA #$F800        ; Otherwise choose minus eight.
83:8CD4  16   8   STA $1A           ; Store horizontal velocity.
83:8CD6  16   8   SEP #$20
83:8CD8   8   8   LDA #$01
83:8CDA   8   8   JSL $848F07       ; Begin sequence one.
83:8CDE   8   8   RTS               ; No movement on this visit.
```

### 83:8CF3

State $08 substate $00 starts the impact sequence at the saved point.

```asm
; Source    M   X   Instruction       Interpretation
83:8CF3   8   8   REP #$30
83:8CF5  16  16   LDA $33           ; Read saved integer X.
83:8CF7  16  16   STA $05           ; Replace live integer X.
83:8CF9  16  16   LDA $35
83:8CFB  16  16   STA $08           ; Replace live integer Y from +$35.
83:8CFD  16  16   SEP #$30
83:8CFF   8   8   INC $30           ; Increment status.
83:8D01   8   8   LDA #$02
83:8D03   8   8   STA $02           ; Select substate $02.
83:8D05   8   8   JSL $8280B4       ; Refresh range.
83:8D09   8   8   LDA #$02
83:8D0B   8   8   JSL $848F07       ; Start sequence two.
83:8D0F   8   8   JSL $848FCA       ; Process the pending request.
83:8D13   8   8   RTS
```

### 83:8D14

State $08 substate $02 waits for the impact sequence.

```asm
; Source    M   X   Instruction       Interpretation
83:8D14   8   8   LDA $0F
83:8D16   8   8   BPL $83:8D1C      ; Inspect bit 7 before advancing.
83:8D18   8   8   LDA #$04
83:8D1A   8   8   STA $02           ; A set bit selects disposal on the next visit.
83:8D1C   8   8   JSL $8280B4       ; Refresh range even after selecting disposal.
83:8D20   8   8   JSL $848FCA       ; Process pending work.
83:8D24   8   8   JSL $848EEA       ; Advance the sequence last.
83:8D28   8   8   RTS
```

### 83:8D29

State $08 substate $04 releases both forms of ownership.

```asm
; Source    M   X   Instruction       Interpretation
83:8D29   8   8   DEC $0BDD         ; Decrement all-shot count.
83:8D2C   8   8   DEC $0C25         ; Release charged ownership.
83:8D2F   8   8   JSL $8283A3       ; Clear the record through the weapon release helper.
83:8D33   8   8   RTS
```

### 83:8D46

State $04 substate $00 restores the saved contact point.

```asm
; Source    M   X   Instruction       Interpretation
83:8D46   8   8   REP #$30
83:8D48  16  16   LDA $33
83:8D4A  16  16   STA $05           ; Restore X from +$33.
83:8D4C  16  16   LDA $35
83:8D4E  16  16   STA $08           ; Restore Y from +$35.
83:8D50  16  16   SEP #$30
83:8D52   8   8   LDA #$02
83:8D54   8   8   STA $02           ; Switch to substate $02.
83:8D56   8   8   INC $30           ; Increment +$30.
83:8D58   8   8   LDA #$03
83:8D5A   8   8   JSL $848F07       ; Select sequence three.
83:8D5E   8   8   RTS
```

### 83:8D5F

State $04 substate $02 waits before selecting direct disposal.

```asm
; Source    M   X   Instruction       Interpretation
83:8D5F   8   8   LDA $0F
83:8D61   8   8   BPL $83:8D6C      ; If the completion bit is clear, advance the sequence.
83:8D63   8   8   LDA #$08
83:8D65   8   8   STA $01           ; Otherwise set state $08.
83:8D67   8   8   LDA #$04
83:8D69   8   8   STA $02           ; Choose its release substate $04.
83:8D6B   8   8   RTS               ; Return to the state $04 shared tail.
```

### 83:8D71

Derive a contact pointer on every active visit.

```asm
; Source    M   X   Instruction       Interpretation
83:8D71   8   8   REP #$21
83:8D73  16   8   LDA $0F           ; Read the status word.
83:8D75  16   8   AND #$000F        ; Isolate the low nibble.
83:8D78  16   8   ASL A
83:8D79  16   8   ASL A             ; Scale by four bytes per descriptor.
83:8D7A  16   8   ADC #$BE9C        ; Add $BE9C. The first four raw signed horizontal offsets are 0, -4, 4 and 1 with paired radii (9,11), (13,11), (18,17), (21,17).
83:8D7D  16   8   STA $20           ; Store the low word of the descriptor address.
83:8D7F  16   8   SEP #$20          ; Restore byte A.
83:8D81   8   8   RTS
```

### 83:8D82

Refresh only the integer horizontal gun coordinate.

```asm
; Source    M   X   Instruction       Interpretation
83:8D82   8   8   LDX $3C           ; Use the captured byte-pair offset.
83:8D84   8   8   LDA $BE39,X       ; Read unsigned horizontal displacement.
83:8D87   8   8   STA $0000
83:8D8A   8   8   STZ $0001
83:8D8D   8   8   STZ $0003
83:8D90   8   8   LDA $BE3A,X       ; Read vertical displacement into scratch as well.
83:8D93   8   8   STA $0002
83:8D96   8   8   BPL $83:8D9B      ; Skip sign fill for a nonnegative byte.
83:8D98   8   8   DEC $0003         ; Supply the negative high byte.
83:8D9B   8   8   REP #$20
83:8D9D  16   8   LDA $0000
83:8DA0  16   8   BIT $10           ; Test +$11 bit 6 through the word at +$10.
83:8DA2  16   8   BVS $83:8DA8      ; Forward displacement when set.
83:8DA4  16   8   EOR #$FFFF
83:8DA7  16   8   INC A             ; Complete the negation otherwise.
83:8DA8  16   8   CLC
83:8DA9  16   8   ADC $0BAD         ; Add player integer X.
83:8DAC  16   8   STA $05           ; Replace only +$05.
83:8DAE  16   8   RTS               ; Return with M16. There is no Y write.
```

### 83:9518

Initialize both integer coordinates once from the player and captured gun offset.

```asm
; Source    M   X   Instruction       Interpretation
83:9518   8   8   LDX $3C           ; Index by +$3C.
83:951A   8   8   LDA $BE39,X       ; Read the horizontal byte.
83:951D   8   8   STA $0000
83:9520   8   8   STZ $0001         ; Zero extend it.
83:9523   8   8   STZ $0003
83:9526   8   8   LDA $BE3A,X       ; Read the vertical byte.
83:9529   8   8   STA $0002
83:952C   8   8   BPL $83:9531      ; Nonnegative Y needs no sign fill.
83:952E   8   8   DEC $0003         ; Sign extend a negative displacement.
83:9531   8   8   REP #$20
83:9533  16   8   LDA $0000
83:9536  16   8   BIT $10           ; The high byte of the tested word contains the direction bit.
83:9538  16   8   BVS $83:953E      ; A set V flag retains the X displacement.
83:953A  16   8   EOR #$FFFF
83:953D  16   8   INC A             ; Otherwise negate the X displacement.
83:953E  16   8   CLC
83:953F  16   8   ADC $0BAD         ; Add player X.
83:9542  16   8   STA $05           ; Set integer X.
83:9544  16   8   LDA $0BB0         ; Load player Y.
83:9547  16   8   CLC
83:9548  16   8   ADC $0002         ; Add signed Y displacement.
83:954B  16   8   STA $08           ; Set integer Y without touching either fraction.
83:954D  16   8   SEP #$20          ; Return M8.
83:954F   8   8   RTL
```

### 80:D22C

Run the player before the weapon pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D22C   8   8   JSL $81812E       ; Call player logic in bank $81.
```

### 81:812E

Select the player record.

```asm
; Source    M   X   Instruction       Interpretation
81:812E   8   8   PHP
81:812F   8   8   PHD
81:8130   8   8   SEP #$30          ; Byte accumulator and indexes.
81:8132   8   8   PEA $0BA8         ; Push $0BA8.
81:8135   8   8   PLD               ; Use it as D.
```

### 81:97C8

Charged ownership gates the charge update.

```asm
; Source    M   X   Instruction       Interpretation
81:97C8   8   8   LDA $7D
81:97CA   8   8   BNE $81:97F8      ; Return before checking health if any charged weapon remains.
81:97CC   8   8   LDA $27
81:97CE   8   8   BEQ $81:97F8      ; Zero health also exits.
```

### 81:93A8

Pose-dependent shooting admission.

```asm
; Source    M   X   Instruction       Interpretation
81:93A8   8   8   STA $0000         ; Save the base pose.
81:93AB   8   8   LDA $35
81:93AD   8   8   CMP $67
81:93AF   8   8   BCS $81:9426      ; Reject at the total-shot limit.
81:93B1   8   8   LDA $1F0D
81:93B4   8   8   BNE $81:9426      ; Reject another pending request.
81:93B6   8   8   LDA $33
81:93B8   8   8   CMP #$08
81:93BA   8   8   BNE $81:93C0      ; Only category $08 takes the extra ownership check.
81:93BC   8   8   LDA $7D
81:93BE   8   8   BNE $81:9426      ; Block it if charged ownership is nonzero.
81:93C0   8   8   JSL $82833E       ; Request a slot.
```

### 81:93C4

Map a request and capture the pose after sequence selection.

```asm
; Source    M   X   Instruction       Interpretation
81:93C4   8  16   BNE $81:9426      ; Skip on allocation failure.
81:93C6   8  16   JSR $94A5         ; Verify the request and populate its ID.
81:93C9   8  16   BEQ $81:9426      ; A rejected request leaves the header inactive.
81:93CB   8  16   INC A
81:93CC   8  16   STA $1F0D         ; Latch the returned selector plus one.
81:93CF   8  16   JSR $9FFA         ; Issue the request-dependent command.
81:93D2   8  16   BIT $87
81:93D4   8  16   BVC $81:93E0      ; Skip the extra command unless bit 6 is set.
81:93D6   8  16   LDA #$40
81:93D8   8  16   TRB $87
81:93DA   8  16   LDA #$17
81:93DC   8  16   JSL $8088CD
81:93E0   8  16   STZ $59
81:93E2   8  16   LDA $3D
81:93E4   8  16   BNE $81:9426      ; Inhibit activation if +$3D is set.
81:93E6   8  16   INC $35           ; Count a shot.
81:93E8   8  16   INC $0000,X       ; Claim the slot.
81:93EB   8  16   STZ $000B,X       ; Clear parameter.
81:93EE   8  16   JSR $9D3D         ; Only the separate ID $02 can request the extra record here.
81:93F1   8  16   LDA $1F0D
81:93F4   8  16   AND #$FF
81:93F6   8  16   TAY
81:93F7   8  16   LDA $BB1F,Y
81:93FA   8  16   BEQ $81:9426      ; Skip pose capture on a zero control byte.
81:93FC   8  16   LDA #$10
81:93FE   8  16   STA $50
81:9400   8  16   STZ $6F
81:9402   8  16   LDA $13
81:9404   8  16   STA $0001
81:9407   8  16   PHX               ; Save the slot address across sequence selection.
81:9408   8  16   LDA $0F
81:940A   8  16   AND #$0F
81:940C   8  16   CLC
81:940D   8  16   ADC $0000
81:9410   8  16   JSL $848F07
81:9414   8  16   PLX
81:9415   8  16   LDA $0F           ; Read the resulting low nibble.
81:9417   8  16   AND #$0F
81:9419   8  16   CLC
81:941A   8  16   ADC $0000
81:941D   8  16   ASL A             ; Convert to a byte-pair offset.
81:941E   8  16   STA $003C,X       ; Store it at child +$3C.
81:9421   8  16   LDA $0001
81:9424   8  16   STA $13           ; Restore the parent delay.
```

### 81:9426

Common return from the pose-dependent path.

```asm
; Source    M   X   Instruction       Interpretation
81:9426   8  16   SEP #$10          ; Normalize indexes.
81:9428   8   8   STZ $59           ; Clear the pending request.
81:942A   8   8   RTS
```

### 81:943D

The other path shares the capacity and category checks.

```asm
; Source    M   X   Instruction       Interpretation
81:943D   8   8   LDA $35
81:943F   8   8   CMP $67
81:9441   8   8   BCS $81:94A0      ; Reject a full allotment.
81:9443   8   8   LDA $1F0D
81:9446   8   8   BNE $81:94A0      ; Reject a pending selector.
81:9448   8   8   LDA $33
81:944A   8   8   CMP #$08
81:944C   8   8   BNE $81:9452      ; Skip the extra check outside category $08.
81:944E   8   8   LDA $7D
81:9450   8   8   BNE $81:94A0      ; Reject existing charged ownership.
81:9452   8   8   JSL $82833E       ; Allocate from the same pool.
```

### 81:9456

Capture the alternate firing pose without the low-nibble addition.

```asm
; Source    M   X   Instruction       Interpretation
81:9456   8  16   BNE $81:94A0      ; Skip a failed allocation.
81:9458   8  16   JSR $94A5         ; Map the request.
81:945B   8  16   BEQ $81:94A0      ; Reject a blocked request.
81:945D   8  16   INC A
81:945E   8  16   STA $1F0D         ; Latch the selector plus one.
81:9461   8  16   JSR $9FFA
81:9464   8  16   BIT $87
81:9466   8  16   BVC $81:9472      ; Test the extra command flag.
81:9468   8  16   LDA #$40
81:946A   8  16   TRB $87
81:946C   8  16   LDA #$17
81:946E   8  16   JSL $8088CD
81:9472   8  16   LDA $3D
81:9474   8  16   BNE $81:94A0      ; A nonzero inhibit byte blocks activation.
81:9476   8  16   INC $35           ; Count the shot.
81:9478   8  16   INC $0000,X       ; Activate the slot.
81:947B   8  16   STZ $000B,X       ; Clear the parameter.
81:947E   8  16   JSR $9D3D
81:9481   8  16   LDA $1F0D
81:9484   8  16   AND #$FF
81:9486   8  16   TAY
81:9487   8  16   LDA $BB1F,Y
81:948A   8  16   BEQ $81:94A0      ; A zero control byte skips pose capture.
81:948C   8  16   LDA #$10
81:948E   8  16   STA $50
81:9490   8  16   STZ $6F
81:9492   8  16   LDA $0000
81:9495   8  16   ASL A
81:9496   8  16   STA $003C,X       ; Capture the doubled base pose.
81:9499   8  16   LDA $0000
81:949C   8  16   JSL $848F07       ; Set the parent sequence.
81:94A0   8  16   SEP #$10          ; Normalize indexes.
81:94A2   8   8   STZ $59           ; Clear the request.
81:94A4   8   8   RTS
```

### 81:94A5

Charged requests must pass a separate ownership gate.

```asm
; Source    M   X   Instruction       Interpretation
81:94A5   8  16   LDA $59
81:94A7   8  16   BEQ $81:94B4      ; Request zero bypasses the gate.
81:94A9   8  16   CMP #$01
81:94AB   8  16   BEQ $81:94B4      ; One also bypasses.
81:94AD   8  16   LDA $7D
81:94AF   8  16   BEQ $81:94B4      ; Larger requests require +$7D zero.
81:94B1   8  16   LDA #$00          ; Return zero on rejection.
81:94B3   8  16   RTS
```

### 81:94B4

Resolve the ID dynamically while the free slot is in Y.

```asm
; Source    M   X   Instruction       Interpretation
81:94B4   8  16   TXY               ; Save the 16-bit address.
81:94B5   8  16   LDA $59
81:94B7   8  16   LSR A             ; Halve the request.
81:94B8   8  16   TAX               ; The allocator left the hidden high byte clear after a successful word test, so TAX yields a small index in X16.
81:94B9   8  16   LDA $BA76,X       ; DB $86 maps request $08 through $BA7A to ID $03.
81:94BC   8  16   STA $000A,Y       ; Write the ID before activation.
81:94BF   8  16   BNE $81:94CE      ; The nonzero ID $03 skips the alternate substitution for ID zero.
```

### 81:94CE

Follow the ordinary base-weapon return.

```asm
; Source    M   X   Instruction       Interpretation
81:94CE   8  16   LDA $33
81:94D0   8  16   BEQ $81:952F      ; Base weapon zero bypasses special-weapon energy accounting.
```

### 81:9D3D

Distinguish the upgraded wave.

```asm
; Source    M   X   Instruction       Interpretation
81:9D3D   8  16   LDA $33
81:9D3F   8  16   BNE $81:9D58      ; Skip for nonbase weapons.
81:9D41   8  16   LDA $000A,X
81:9D44   8  16   CMP #$02
81:9D46   8  16   BNE $81:9D58      ; Ordinary $03 returns without the $02-only allocation.
```

### 81:9D58

Return without an additional record.

```asm
; Source    M   X   Instruction       Interpretation
81:9D58   8  16   RTS               ; The original slot remains in X.
```

### 82:8255

Negative velocity adds the sign byte plus carry.

```asm
; Source    M   X   Instruction       Interpretation
82:8255   8   8   LDA $06
82:8257   8   8   ADC #$FF          ; Add $FF to high X with the previous carry.
82:8259   8   8   STA $06
82:825B   8   8   PLP               ; Restore caller flags.
```

### 82:825C

Return after leftward movement.

```asm
; Source    M   X   Instruction       Interpretation
82:825C   8   8   RTL               ; Resume the caller.
```

### 81:952F

Return the assigned ID in A and the selected address in X16.

```asm
; Source    M   X   Instruction       Interpretation
81:952F   8  16   LDA $000A,Y       ; Load the assigned selector.
81:9532   8  16   TYX               ; Restore X from Y. TYX sets Z from the slot address, which is nonzero.
81:9533   8  16   SEP #$20          ; Ensure M8.
81:9535   8  16   RTS
```

### 81:8327

One direct-pose input path.

```asm
; Source    M   X   Instruction       Interpretation
81:8327   8   8   LDA $59
81:8329   8   8   BNE $81:8331      ; A pending request suffices.
81:832B   8   8   LDA $3B
81:832D   8   8   BIT #$40
81:832F   8   8   BEQ $81:8339      ; Without it, require bit 6 of +$3B.
81:8331   8   8   LDA #$00
81:8333   8   8   CLC
81:8334   8   8   ADC $73
81:8336   8   8   JSR $942B         ; Pass the direct pose to $942B.
```

### 81:8425

One pose-adjusted input path.

```asm
; Source    M   X   Instruction       Interpretation
81:8425   8   8   LDA $59
81:8427   8   8   BNE $81:842F      ; A pending request suffices.
81:8429   8   8   LDA $3B
81:842B   8   8   BIT #$40
81:842D   8   8   BEQ $81:8434      ; Otherwise require bit 6 of +$3B.
81:842F   8   8   LDA #$09
81:8431   8   8   JSR $93A8         ; Pass pose nine to $93A8.
```

### 81:942B

Capture the direct pose before the admission gates.

```asm
; Source    M   X   Instruction       Interpretation
81:942B   8   8   STA $0000         ; Save A in scratch.
81:942E   8   8   LDA $809E75
81:9432   8   8   CMP $81853A
81:9436   8   8   BEQ $81:943D      ; Equal values bypass the flag write.
81:9438   8   8   LDA #$80
81:943A   8   8   TSB $1F9E         ; Set bit 7 of $1F9E on the alternate path.
```

### 84:9E10

Choose the response from receiver +$28 and weapon ID.

```asm
; Source    M   X   Instruction       Interpretation
84:9E10   8  16   REP #$20
84:9E12  16  16   STX $1F1E         ; Save the X16 weapon address.
84:9E15  16  16   LDA $000A,X
84:9E18  16  16   AND #$00FF
84:9E1B  16  16   STA $0000         ; Cache the masked ID.
84:9E1E  16  16   LDA $28
84:9E20  16  16   AND #$00FF
84:9E23  16  16   ASL A
84:9E24  16  16   TAY
84:9E25  16  16   LDA $EF37,Y       ; Fetch the receiver row displacement at DB:$EF37 plus twice its index.
84:9E28  16  16   CLC
84:9E29  16  16   ADC $0000         ; Add the weapon ID as a byte offset.
84:9E2C  16  16   TAY
84:9E2D  16  16   SEP #$20
84:9E2F   8  16   STZ $0005
84:9E32   8  16   LDA $0000
84:9E35   8  16   STA $1F1D
84:9E38   8  16   LDA #$01
84:9E3A   8  16   STA $0004
84:9E3D   8  16   LDA #$00
84:9E3F   8  16   XBA
84:9E40   8  16   LDA $EF37,Y       ; Read the response byte.
84:9E43   8  16   BPL $84:9E53      ; Nonnegative responses use ordinary subtraction.
84:9E45   8  16   STX $0000         ; Save the weapon across an exceptional response.
84:9E48   8  16   AND #$7F
84:9E4A   8  16   TAX
84:9E4B   8  16   JSR ($9EE5,X)     ; Use low seven bits as an even program-bank offset.
84:9E4E   8  16   LDX $0000
84:9E51   8  16   BRA $84:9EA4      ; Continue to contact coordinates.
```

### 84:9E53

A receiver that survives ordinary subtraction sends the shot into impact.

```asm
; Source    M   X   Instruction       Interpretation
84:9E53   8  16   BNE $84:9E58
84:9E55   8  16   STZ $0004         ; Zero response clears the result byte.
84:9E58   8  16   LDA $1F1D
84:9E5B   8  16   CMP #$19
84:9E5D   8  16   BEQ $84:9E63
84:9E5F   8  16   CMP #$1A
84:9E61   8  16   BNE $84:9E69      ; ID $03 skips this command.
84:9E63   8  16   LDA #$3C
84:9E65   8  16   JSL $8088A2
84:9E69   8  16   LDA $27
84:9E6B   8  16   AND #$7F          ; Mask receiver health.
84:9E6D   8  16   SEC
84:9E6E   8  16   SBC $EF37,Y       ; Subtract the table byte.
84:9E71   8  16   BMI $84:9E94      ; Negative branches to defeat.
84:9E73   8  16   BEQ $84:9E94      ; Zero also defeats.
84:9E75   8  16   STA $27           ; Store remaining health.
84:9E77   8  16   LDA #$11
84:9E79   8  16   JSL $8088A2
84:9E7D   8  16   LDA #$08
84:9E7F   8  16   STA $0001,X       ; Select weapon state $08.
84:9E82   8  16   STZ $0002,X       ; Clear both substate and step.
84:9E85   8  16   STZ $0003,X
84:9E88   8  16   LDA $000A,X
84:9E8B   8  16   CMP #$1D
84:9E8D   8  16   BEQ $84:9EA0      ; Only $1D skips the increment.
84:9E8F   8  16   INC $0030,X       ; Block further contacts for $03.
84:9E92   8  16   BRA $84:9EA0      ; Continue to the common path.
```

### 84:9E94

Defeat selects state $06 and leaves the current weapon substate intact.

```asm
; Source    M   X   Instruction       Interpretation
84:9E94   8  16   STZ $27           ; Clear receiver health.
84:9E96   8  16   LDA #$FF
84:9E98   8  16   STA $0004         ; Set the result byte to $FF.
84:9E9B   8  16   LDA #$06
84:9E9D   8  16   STA $0001,X       ; Select state $06 without clearing weapon +$02 or +$03.
84:9EA0   8  16   LDA #$80
84:9EA2   8  16   TSB $27           ; Mark the receiver high bit.
84:9EA4   8  16   LDA #$00
84:9EA6   8  16   STA $1F1B
84:9EA9   8  16   LDY $001A,X       ; Read current weapon velocity, which can be residual during preparation.
84:9EAC   8  16   BEQ $84:9EB7      ; If zero, use relative X.
84:9EAE   8  16   BPL $84:9EC0      ; Positive leaves the direction flag clear.
84:9EB0   8  16   LDA #$40
84:9EB2   8  16   STA $1F1B         ; Negative sets it.
84:9EB5   8  16   BRA $84:9EC0
```

### 84:9EB7

Stationary direction fallback.

```asm
; Source    M   X   Instruction       Interpretation
84:9EB7   8  16   LDY $0005,X
84:9EBA   8  16   CPY $05
84:9EBC   8  16   BCC $84:9EC0      ; A smaller shot X keeps the flag clear.
84:9EBE   8  16   BRA $84:9EB0      ; Otherwise set it.
```

### 84:9EC0

Preserve the response and save integer contact coordinates for the weapon.

```asm
; Source    M   X   Instruction       Interpretation
84:9EC0   8  16   LDA $0004
84:9EC3   8  16   PHA
84:9EC4   8  16   LDA $0005
84:9EC7   8  16   PHA
84:9EC8   8  16   PHX
84:9EC9   8  16   JSL $84A544       ; Compute the contact point using the two boxes.
84:9ECD   8  16   PLX
84:9ECE   8  16   REP #$20
84:9ED0  16  16   LDA $0000
84:9ED3  16  16   STA $0033,X       ; Write weapon +$33.
84:9ED6  16  16   LDA $0002
84:9ED9  16  16   STA $0035,X       ; Write weapon +$35.
84:9EDC  16  16   SEP #$30          ; Restore byte widths.
84:9EDE   8   8   PLA
84:9EDF   8   8   BEQ $84:9EE3
84:9EE1   8   8   SEP #$40          ; A special result can set V.
84:9EE3   8   8   PLA               ; Return the response code.
84:9EE4   8   8   RTL
```

### 84:9EE9

Special response $80 selects the state $04 sequence.

```asm
; Source    M   X   Instruction       Interpretation
84:9EE9   8  16   LDX $0000         ; Recover the weapon slot address.
84:9EEC   8  16   LDA #$04
84:9EEE   8  16   STA $0001,X       ; Write state $04.
84:9EF1   8  16   STZ $0002,X       ; Clear substate.
84:9EF4   8  16   LDA $000A,X
84:9EF7   8  16   CMP #$1D
84:9EF9   8  16   BEQ $84:9EFE
84:9EFB   8  16   INC $0030,X       ; Suppress contact for $03.
84:9EFE   8  16   STZ $0004
84:9F01   8  16   INC $0005         ; Mark the special response.
84:9F04   8  16   LDA #$10
84:9F06   8  16   JSL $8088A2       ; Issue one command.
84:9F0A   8  16   RTS
```

### 84:9F0B

Special response $82 selects state $08 alone.

```asm
; Source    M   X   Instruction       Interpretation
84:9F0B   8  16   LDX $0000         ; Recover the weapon address.
84:9F0E   8  16   LDA #$08
84:9F10   8  16   STA $0001,X       ; This path does not clear substate or step.
84:9F13   8  16   RTS
```

### 83:8CDF

Later flight visits move before advancing the sequence.

```asm
; Source    M   X   Instruction       Interpretation
83:8CDF   8   8   JSL $82823E       ; Add signed horizontal speed to the full coordinate.
83:8CE3   8   8   JSL $848EEA       ; Advance the sequence.
83:8CE7   8   8   RTS
```

### 83:8D6C

Advance during the alternate wait.

```asm
; Source    M   X   Instruction       Interpretation
83:8D6C   8   8   JSL $848EEA       ; Step only when the previous completion flag is clear.
83:8D70   8   8   RTS
```

### 82:83A3

Release the slot while retaining coordinates and old speed.

```asm
; Source    M   X   Instruction       Interpretation
82:83A3   8   8   REP #$20
82:83A5  16   8   STZ $00           ; Clear activity and state.
82:83A7  16   8   STZ $02           ; Clear substate and step.
82:83A9  16   8   STZ $0E           ; Clear range and sequence flags.
82:83AB  16   8   STZ $2C           ; Clear one more word at +$2C.
82:83AD  16   8   SEP #$20
82:83AF   8   8   RTL
```

### 82:823E

Add signed horizontal speed to the three-byte coordinate.

```asm
; Source    M   X   Instruction       Interpretation
82:823E   8   8   PHP
82:823F   8   8   REP #$21          ; Clear carry and widen A.
82:8241  16   8   LDA $04           ; Load the fraction and low integer byte.
82:8243  16   8   ADC $1A           ; Add the 8.8 speed.
82:8245  16   8   STA $04           ; Store the low result.
82:8247  16   8   SEP #$20
82:8249   8   8   BIT $1B
82:824B   8   8   BMI $82:8255      ; Branch if the speed high byte is negative.
82:824D   8   8   LDA $06
82:824F   8   8   ADC #$00          ; Carry into the high integer byte.
82:8251   8   8   STA $06
82:8253   8   8   PLP               ; Restore the entry flags.
```

### 82:8254

Return from nonnegative motion.

```asm
; Source    M   X   Instruction       Interpretation
82:8254   8   8   RTL               ; Resume flight.
```

### 82:80B4

Range check shared by active and impact updates.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020
82:80C0  16   8   CMP #$0140
82:80C3  16   8   BCS $82:80D4      ; Require X minus camera X plus 32 below 320.
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010
82:80CF  16   8   CMP #$0100
82:80D2  16   8   BCC $82:80D9      ; Require Y minus camera Y plus 16 below 256.
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; Outside either range, clear the status and keep the record alive.
82:80D8   8   8   RTL
```

### 80:801B

Establish the ordinary high-ROM data bank at startup.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86          ; Load $86 in byte mode.
80:801D   8   8   PHA
80:801E   8   8   PLB               ; Pull that value into DB.
```

### 81:9890

Translate the charge stage to a pending request.

```asm
; Source    M   X   Instruction       Interpretation
81:9890   8   8   JSR $98D5
81:9893   8   8   BEQ $81:98A4      ; Skip a disallowed action.
81:9895   8   8   LDA $7D
81:9897   8   8   BEQ $81:989D      ; With no charged owner, retain the current stage.
81:9899   8   8   LDA #$04
81:989B   8   8   STA $5B           ; Otherwise force stage four.
81:989D   8   8   LDX $5B
81:989F   8   8   LDA $BA71,X       ; Stage two indexes byte $86:BA73, value $08.
81:98A2   8   8   STA $59           ; Record the request.
81:98A4   8   8   STZ $58
81:98A6   8   8   JSR $9E85
81:98A9   8   8   STZ $5B           ; Clear the stage.
81:98AB   8   8   STZ $5A
81:98AD   8   8   RTS
```

### 84:9B55

A receiver scans active weapon records with a clear inhibit byte.

```asm
; Source    M   X   Instruction       Interpretation
84:9B55   8  16   LDX #$1228        ; Start at $1228 with X16.
84:9B58   8  16   SEP #$20
84:9B5A   8  16   LDA $0000,X
84:9B5D   8  16   BEQ $84:9B6D      ; Ignore free records.
84:9B5F   8  16   LDA $0030,X
84:9B62   8  16   BNE $84:9B6D      ; Any nonzero +$30 excludes the shot.
84:9B64   8  16   JSL $849C0E       ; Test the two contact descriptors.
84:9B68   8  16   BCC $84:9B6D      ; Continue on carry clear.
84:9B6A   8  16   JMP $9E10         ; A hit tail-jumps to the response service.
```

### 84:9B6D

Move to the next weapon.

```asm
; Source    M   X   Instruction       Interpretation
84:9B6D   8  16   REP #$21
84:9B6F  16  16   TXA
84:9B70  16  16   ADC #$0040        ; Advance one record.
84:9B73  16  16   TAX
84:9B74  16  16   CMP #$1428
84:9B77  16  16   BCC $84:9B58      ; Continue below $1428.
84:9B79  16  16   SEP #$30
84:9B7B   8   8   LDA #$00          ; Return zero after exhaustion.
84:9B7D   8   8   RTL
```

### 84:8FCA

Preserve incoming flags before the shared service.

```asm
; Source    M   X   Instruction       Interpretation
84:8FCA   8   8   PHP               ; Save the actual caller widths.
84:8FCB   8   8   SEP #$30          ; Normalize both to eight.
```

### 84:8FDA

A pending update selects a separate data bank.

```asm
; Source    M   X   Instruction       Interpretation
84:8FDA   8   8   LDA $17
84:8FDC   8   8   BPL $84:8FC8      ; Skip processing if bit 7 is clear.
84:8FDE   8   8   AND #$7F
84:8FE0   8   8   STA $17           ; Clear the request flag.
84:8FE2   8   8   PEA $8685         ; Stack bank $86 for restoration and $85 for the local read.
84:8FE5   8   8   PLB               ; Select DB $85.
84:8FE6   8   8   REP #$30          ; Widen A and indexes.
```

### 84:8FF6

Resolve the local table at the word in +$31.

```asm
; Source    M   X   Instruction       Interpretation
84:8FF6  16  16   LDA $17
84:8FF8  16  16   AND #$00FF        ; Keep only the request byte.
84:8FFB  16  16   ASL A             ; Convert to a word offset.
84:8FFC  16  16   TAY
84:8FFD  16  16   CLC
84:8FFE  16  16   LDA ($31),Y       ; Read the relative word via DB $85.
84:9000  16  16   ADC $31           ; Add the local base at +$31.
84:9002  16  16   TAX
84:9003  16  16   LDA $00A3
84:9006  16  16   AND #$00FF
84:9009  16  16   TAY
```

### 84:8FC8

Fast return restores caller flags.

```asm
; Source    M   X   Instruction       Interpretation
84:8FC8   8   8   PLP               ; Restore P.
```

### 84:8FC9

Resume the caller.

```asm
; Source    M   X   Instruction       Interpretation
84:8FC9   8   8   RTL               ; Byte-width caller shown.
```

### 84:9083

The longer path also restores the caller status.

```asm
; Source    M   X   Instruction       Interpretation
84:9083   8  16   PLB               ; Restore DB $86.
84:9084   8  16   PLP               ; Restore P.
```

### 84:9085

Return after pending work.

```asm
; Source    M   X   Instruction       Interpretation
84:9085   8   8   RTL               ; Widths again match the caller.
```

### 84:8EEA

Step the delay, advancing only at zero.

```asm
; Source    M   X   Instruction       Interpretation
84:8EEA   8   8   PHP
84:8EEB   8   8   PHB
84:8EEC   8   8   SEP #$30
84:8EEE   8   8   DEC $13           ; Decrement the current delay.
84:8EF0   8   8   BNE $84:8F4F      ; Skip the record update until expiry.
84:8EF2   8   8   LDA #$AF
84:8EF4   8   8   PHA
84:8EF5   8   8   PLB               ; Set data bank $AF.
84:8EF6   8   8   REP #$21
84:8EF8  16   8   LDA $14
84:8EFA  16   8   ADC #$0003        ; Advance by three.
84:8EFD  16   8   LDY $0F
84:8EFF  16   8   BPL $84:8F38      ; A nonnegative previous flag selects the sequential address.
84:8F01  16   8   STA $14
84:8F03  16   8   ADC ($14)         ; Otherwise add the indirect displacement.
84:8F05  16   8   BRA $84:8F38      ; Rejoin the record reader.
```

### 84:8F07

Initialize a sequence from its group and selector.

```asm
; Source    M   X   Instruction       Interpretation
84:8F07   8   8   PHP
84:8F08   8   8   PHB
84:8F09   8   8   REP #$30
84:8F0B  16  16   STA $000E         ; Save the selector.
84:8F0E  16  16   LDA $16
84:8F10  16  16   AND #$00FF        ; Mask the group to a byte.
84:8F13  16  16   STA $000C
84:8F16  16  16   ASL A
84:8F17  16  16   CLC
84:8F18  16  16   ADC $000C
84:8F1B  16  16   TAX
84:8F1C  16  16   LDA $AFA000,X     ; Base word is at $AF:A000 plus three times the group.
84:8F20  16  16   STA $14
84:8F22  16  16   SEP #$20
84:8F24   8  16   LDA $AFA002,X
84:8F28   8  16   PHA
84:8F29   8  16   PLB               ; Use the third byte as data bank.
84:8F2A   8  16   REP #$20
84:8F2C  16  16   LDA $000E
84:8F2F  16  16   AND #$00FF
84:8F32  16  16   ASL A             ; Double the masked selector.
84:8F33  16  16   TAY
84:8F34  16  16   LDA ($14),Y       ; Load the corresponding relative word.
84:8F36  16  16   ADC $14           ; Add it to the group base.
```

### 84:8F38

Read the delay and flags. Sequence selection may also enter here with X16 until SEP.

```asm
; Source    M   X   Instruction       Interpretation
84:8F38  16   8   STA $14           ; Store the cursor.
84:8F3A  16   8   SEP #$30
84:8F3C   8   8   LDA ($14)
84:8F3E   8   8   STA $13           ; Install countdown.
84:8F40   8   8   LDY #$01
84:8F42   8   8   LDA ($14),Y
84:8F44   8   8   STA $0F           ; Store the flags consumed by the weapon controller.
84:8F46   8   8   INY
84:8F47   8   8   LDA ($14),Y
84:8F49   8   8   STA $17
84:8F4B   8   8   LDA #$80
84:8F4D   8   8   TSB $17
84:8F4F   8   8   PLB               ; Restore caller data bank.
84:8F50   8   8   PLP               ; Restore status.
```

### 84:8F51

Return to the weapon controller.

```asm
; Source    M   X   Instruction       Interpretation
84:8F51   8   8   RTL               ; Return with saved caller widths.
```

## Sources

- `docs/parity/x1-basic-buster.md`
- `docs/parity/x1-charge-admission.md`
- `docs/parity/x1-intro/README.md`
- `docs/parity/x1-intro/delivery-shots.csv`
- `tools/parity/extract_x1_basic_buster.py`
- `tools/parity/extract_x1_arm_buster.py`
- `XSharp/Engine/Entities/Weapons/X1FullCharge.cs`
- `XSharp.Tests/X1FullChargeMotionTests.cs`

## Open questions

- The clock tests bit 7 before stepping. Five preparation visits follow setup. Their contact nibbles are 0,1,1,1,1. The repeating flight pattern is 2,2,2,3,3,2. Impact sequence two has eight live visits and releases on visit nine. Alternate sequence three selects disposal on visit fourteen and releases on fifteen. Counts assume uninterrupted full updates and no intervening writes.
- All nine ID $03 rows of delivery-shots.csv support retained speed. Slot $1228 carries +6 at 152 through 156, launches at -8 on 157 without moving and first displaces on 158. At 416 it carries -6. The older basic-buster note describes a zero-speed adapter, while the current original-slot test expects retention. These are fixture and source checks only.
- DB $86 is the normal startup bank for the absolute table reads. Response rows zero and three give $80 and four respectively for weapon $03. Which receivers use special $82 for this ID, exceptional record reuse and end-to-end managed parity remain unverified.

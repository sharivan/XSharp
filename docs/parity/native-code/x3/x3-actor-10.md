# X3 — Fixed screen and palette controller at $0D58

The X3 type 3 ID $10 bridge and a direct long call in the $0D18 sequence both enter $07:B440. It saves D, switches to $0D58 and indexes local states independently of the incoming actor. The direct caller waits on $08A7. The controller saves three palette words, queues two requests, updates an eight-byte record and restores the palette on exit. This supports the RayTrapper exclusion in Roster.cs. Zero type 3 ID $10 records occur in 1,637 stage tuples. The lone type 2 ID $10 belongs to a different table.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Incoming actor direct page | +$0A | 1 | Selector doubled by the type 3 dispatcher before D changes. | `80:DD20` |
| Parent $0D18 | +$01 | 1 | Even state. $0C enters the timed sequence unless overridden. | `80:A5CC`, `80:A5DD`, `80:A5DF` |
| Parent $0D18 | +$02 | 1 | Parent substate 4 times movement, 6 polls the controller, 8 follows acknowledgement. | `80:A8A0`, `80:A8F3`, `80:A925`, `80:A97F` |
| Parent $0D18 | +$35 | 1 | Counts $40 down to zero, then $1F through zero to $FF. The signed test enables repeated calls. | `80:A8EF`, `80:A904`, `80:A910`, `80:A928`, `80:A935` |
| Fixed direct page $0D58 | +$01 | 1 | Even primary selector. Setup = 0, active = 2, cleanup = 4. Offsets 6, 8 and $0A alias the active path. Cleared with +$00 on exit. | `07:B449`, `07:B518`, `07:B5C4`, `07:B5ED` |
| Fixed direct page $0D58 | +$02 | 1 | Even initialization displacement, then zero for the sole active function word. | `07:B45F`, `07:B47B`, `07:B505`, `07:B510`, `07:B51A`, `07:B51F` |
| Fixed direct page $0D58 | +$03 | 1 | Phase 0 rises, 2, 4 and 6 step one channel each and 8 releases. | `07:B51C`, `07:B530`, `07:B54A`, `07:B56A`, `07:B585`, `07:B5A0` |
| Fixed direct page $0D58 | +$05 | 2 | Position X. Setup sets only the low byte to $40. The range helper reads a whole word. | `07:B480`, `02:DAF0`, `02:DB0D` |
| Fixed direct page $0D58 | +$08 | 2 | Position Y with the same low-byte initialization. | `07:B487`, `02:DB02`, `02:DB1E` |
| Fixed direct page $0D58 | +$0E | 2 | Set the first byte to one at setup. Clear both bytes at cleanup. | `07:B493`, `07:B5F1` |
| Fixed direct page $0D58 | +$3A | 1 | Delay in calls. Setup writes $3C but the rise installs $1E before the first countdown. | `07:B501`, `07:B54E`, `07:B556`, `07:B56E`, `07:B589`, `07:B5A4`, `07:B5AB` |
| Fixed direct page $0D58 | +$3C | 1 | Nonzero enables the position helper after publication. | `07:B4FD`, `07:B680` |
| Fixed direct page $0D58 | +$3D | 1 | Channel 1 accumulator with a +3 step, optional correction and byte output. | `07:B4F2`, `07:B560`, `07:B5CC`, `07:B61E`, `07:B64A` |
| Fixed direct page $0D58 | +$3E | 1 | Channel 2 accumulator with a +3 step, optional correction and byte output. | `07:B4F4`, `07:B57B`, `07:B5D4`, `07:B62E`, `07:B64F` |
| Fixed direct page $0D58 | +$3F | 1 | Channel 3 accumulator with a +3 step, optional correction and byte output. | `07:B4F6`, `07:B596`, `07:B5DC`, `07:B63E`, `07:B654` |
| Low WRAM | $0D4F | 1 | Parent copy of $1FAE. Raw byte index into two DB-relative maps. | `80:A6A2`, `07:B495`, `07:B4CC`, `07:B641` |
| Low WRAM | $0880 | 1 | Rise and release magnitude. The initial clear starts one byte higher, so a zero starting value requires earlier initialization. | `07:B53F`, `07:B552`, `07:B5AE`, `07:B5B5`, `07:B659` |
| Low WRAM | $0881 | 40 | Twenty unaligned word clears through $08A8. Includes the optional counters and completion byte. | `07:B470` |
| Low WRAM | $0888 | 3 | Countdown bytes for independent corrections. | `07:B610`, `07:B620`, `07:B630` |
| Low WRAM | $088B | 3 | Paired byte additions after each active phase. | `07:B61B`, `07:B62B`, `07:B63B` |
| Low WRAM | $08A7 | 1 | Completion latch cleared as part of setup. Cleanup increments it and the caller proceeds on nonzero. | `07:B470`, `07:B5E8`, `80:A93C` |
| Low WRAM | $0302 | 6 | Three working palette words replaced during setup and restored during cleanup. | `07:B49E`, `07:B4B6`, `07:B4C2`, `07:B5F7`, `07:B605` |
| Low WRAM | $00A1 | 1 | Request byte set to one after either group of palette writes. | `07:B4C9`, `07:B60C` |
| Low WRAM | $00BD | 4 | Two 16-bit display offsets written only inside both bounds. | `02:DB1B`, `02:DB2C` |
| Low WRAM | $00C1 | 1 | Control value $13 or $17. Cleanup forces $17. | `07:B48E`, `07:B5E5`, `02:DB33`, `02:DB3B` |
| Low WRAM | $1E28 | 8 | Mapped header, three channels, $0880, $0881, constant $10 and $0883. | `07:B647`, `07:B64C`, `07:B65C`, `07:B667`, `07:B66D` |
| Low WRAM | $1F69 | 1 | Advances by eight per publication with byte wrap. | `07:B676`, `07:B67C` |
| WRAM bank $7F | $C942 | 6 | Backup of the three original words. | `07:B4A1`, `07:B4A8`, `07:B4AF`, `07:B5F3`, `07:B5FA`, `07:B601` |
| ROM bank $06 | $BD83 | 8 | Header displacements for saved values 1 through 8. Both accesses are indexed relative to $BD82. | `07:B4CF`, `07:B644` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FA4F` | `57 FB` | `80` | `80:FB57` | `80:DD24` | ID $10 in the type 3 bank $80 word table. |
| `80:FB58` | `40 B4 07` | encoded | `07:B440` | `80:FB57` | Bridge target stored in the long operand. |
| `80:9DD3` | `C5 A5` | `80` | `80:A5C5` | `80:9DD2` | Alternate parent entry. |
| `80:A60A` | `1C A6` | `80` | `80:A61C` | `80:A5E1` | State 0 contains the selector save at $A69F. |
| `80:A616` | `A0 A8` | `80` | `80:A8A0` | `80:A5E1` | Parent state $0C. |
| `80:A8A9` | `F6 A8` | `80` | `80:A8F6` | `80:A8A2` | Timed motion in substate 4. |
| `80:A8AB` | `28 A9` | `80` | `80:A928` | `80:A8A2` | Wait and fixed controller in substate 6. |
| `80:A939` | `40 B4 07` | encoded | `07:B440` | `80:A938` | Independent direct call from the timed sequence. |
| `07:B450` | `5F B4` | `07` | `07:B45F` | `07:B44B` | Primary offset 0 selects initialization. |
| `07:B452` | `1F B5` | `07` | `07:B51F` | `07:B44B` | Primary offset 2 selects the active handler. |
| `07:B454` | `DF B5` | `07` | `07:B5DF` | `07:B44B` | Primary offset 4 selects cleanup. |
| `07:B456` | `1F B5` | `07` | `07:B51F` | `07:B44B` | Primary offset 6 selects the active handler. |
| `07:B458` | `1F B5` | `07` | `07:B51F` | `07:B44B` | Primary offset 8 selects the active handler. |
| `07:B45A` | `1F B5` | `07` | `07:B51F` | `07:B44B` | Primary offset 10 selects the active handler. |
| `07:B464` | `6C B4` | `07` | `07:B46C` | `07:B461` | Initialization phase 0. |
| `07:B466` | `7E B4` | `07` | `07:B47E` | `07:B461` | Initialization phase 2. |
| `07:B468` | `08 B5` | `07` | `07:B508` | `07:B461` | Initialization phase 4. |
| `07:B46A` | `13 B5` | `07` | `07:B513` | `07:B461` | Initialization phase 6. |
| `07:B4E0` | `2F 87 00` | encoded | `00:872F` | `07:B4DF` | First request, Y = $A2. |
| `07:B50B` | `2F 87 00` | encoded | `00:872F` | `07:B50A` | Second request, Y = $A4. |
| `07:B514` | `41 B6` | `07` | `07:B641` | `07:B513` | First publication. |
| `07:B52E` | `30 B5` | `07` | `07:B530` | `07:B521` | Active +$02 zero leads to a nested selector. |
| `07:B525` | `10 B6` | `07` | `07:B610` | `07:B524` | Apply independent corrections. |
| `07:B528` | `41 B6` | `07` | `07:B641` | `07:B527` | Publish updated parameters. |
| `07:B52B` | `80 B6` | `07` | `07:B680` | `07:B52A` | Test the control flag. |
| `07:B535` | `3F B5` | `07` | `07:B53F` | `07:B532` | Phase 0 selects rise. |
| `07:B537` | `56 B5` | `07` | `07:B556` | `07:B532` | Phase 2 selects channel one. |
| `07:B539` | `71 B5` | `07` | `07:B571` | `07:B532` | Phase 4 selects channel two. |
| `07:B53B` | `8C B5` | `07` | `07:B58C` | `07:B532` | Phase 6 selects channel three. |
| `07:B53D` | `A7 B5` | `07` | `07:B5A7` | `07:B532` | Phase 8 selects release. |
| `07:B55E` | `C7 B5` | `07` | `07:B5C7` | `07:B55D` | Channel 1 step during rise. |
| `07:B579` | `CF B5` | `07` | `07:B5CF` | `07:B578` | Channel 2 step during rise. |
| `07:B594` | `D7 B5` | `07` | `07:B5D7` | `07:B593` | Channel 3 step during rise. |
| `07:B5B9` | `C7 B5` | `07` | `07:B5C7` | `07:B5B8` | Channel 1 step during release. |
| `07:B5BC` | `CF B5` | `07` | `07:B5CF` | `07:B5BB` | Channel 2 step during release. |
| `07:B5BF` | `D7 B5` | `07` | `07:B5D7` | `07:B5BE` | Channel 3 step during release. |
| `07:B5E0` | `E7 DA 02` | encoded | `02:DAE7` | `07:B5DF` | Exit position check. |
| `07:B685` | `E7 DA 02` | encoded | `02:DAE7` | `07:B684` | Active position check. |
| `00:8737` | `3B 87` | `00` | `00:873B` | `00:8736` | Request processing in bank zero. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DD20

Type 3 dispatch by doubled actor ID.

```asm
; Source    M   X   Instruction       Interpretation
80:DD20   8   8   LDA $0A
80:DD22   8   8   ASL A
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; The program-bank word at $FA2F + $20 selects the bridge.
```

### 80:FB57

Bridge for actor ID $10.

```asm
; Source    M   X   Instruction       Interpretation
80:FB57   8   8   JSL $07B440       ; Direct call to bank $07. No slot or parameter is passed explicitly.
80:FB5B   8   8   RTS
```

### 80:9DC8

Guard the separate sequence.

```asm
; Source    M   X   Instruction       Interpretation
80:9DC8   8   8   LDA $1FD5
80:9DCB   8   8   BNE $80:9DD5      ; Bypass when $1FD5 is nonzero.
80:9DCD   8   8   LDA $1FAE
80:9DD0   8   8   BEQ $80:9DD5      ; Also bypass on zero $1FAE.
80:9DD2   8   8   JSR $A5C5         ; Call the fixed parent sequence.
```

### 80:A5C5

Parent state selection.

```asm
; Source    M   X   Instruction       Interpretation
80:A5C5   8   8   INC $09CC
80:A5C8   8   8   PEA $0D18
80:A5CB   8   8   PLD               ; Use $0D18 as the parent direct page.
80:A5CC   8   8   LDX $01
80:A5CE   8   8   BEQ $80:A5DF
80:A5D0   8   8   CPX #$0E
80:A5D2   8   8   BEQ $80:A5DF      ; States zero and $0E skip the override.
80:A5D4   8   8   LDA $00A9
80:A5D7   8   8   BIT #$D0
80:A5D9   8   8   BEQ $80:A5DF      ; A set bit in mask $D0 forces state $10 for other states.
80:A5DB   8   8   LDX #$10
80:A5DD   8   8   STX $01
80:A5DF   8   8   LDX $01
80:A5E1   8   8   JSR ($A60A,X)     ; Dispatch the even parent state as a byte displacement.
```

### 80:A69D

Preserve the selector early in parent state zero.

```asm
; Source    M   X   Instruction       Interpretation
80:A69D  16  16   SEP #$30
80:A69F   8   8   LDA $1FAE
80:A6A2   8   8   STA $0D4F         ; Save the old $1FAE before putting $10 in its place.
80:A6A5   8   8   LDA #$10
80:A6A7   8   8   STA $1FAE
```

### 80:A8A0

Parent state $0C dispatches its substate.

```asm
; Source    M   X   Instruction       Interpretation
80:A8A0   8   8   LDX $02
80:A8A2   8   8   JMP ($A8A5,X)     ; The eight table words start at $A8A5.
```

### 80:A8ED

Enter the timed phase.

```asm
; Source    M   X   Instruction       Interpretation
80:A8ED   8   8   LDA #$40
80:A8EF   8   8   STA $35           ; Arm 64 calls for substate $04.
80:A8F1   8   8   LDA #$04
80:A8F3   8   8   STA $02
80:A8F5   8   8   RTS
```

### 80:A8F6

Select a word for the offset.

```asm
; Source    M   X   Instruction       Interpretation
80:A8F6   8   8   REP #$20          ; The countdown remains a byte.
```

### 80:A8F8

Move by four for each call.

```asm
; Source    M   X   Instruction       Interpretation
80:A8F8  16   8   LDA $00B9
80:A8FB  16   8   SEC
80:A8FC  16   8   SBC #$0004
80:A8FF  16   8   STA $00B9         ; Subtract four modulo 65536.
80:A902  16   8   SEP #$20
```

### 80:A904

Advance on the decrement that reaches zero.

```asm
; Source    M   X   Instruction       Interpretation
80:A904   8   8   DEC $35
80:A906   8   8   BNE $80:A927      ; A nonzero result returns immediately.
80:A908   8   8   LDA #$1D
80:A90A   8   8   JSL $018000       ; Issue control request $1D on expiry.
80:A90E   8   8   LDA #$1F
80:A910   8   8   STA $35           ; Arm the following countdown with $1F.
80:A912   8   8   STA $00CB
80:A915   8   8   STA $00CC
80:A918   8   8   STA $00CD
80:A91B   8   8   STZ $00C9
80:A91E   8   8   LDA #$3F
80:A920   8   8   STA $00CA
80:A923   8   8   LDA #$06
80:A925   8   8   STA $02           ; Switch to substate $06.
80:A927   8   8   RTS
```

### 80:A928

Parent state $0C, substate $06.

```asm
; Source    M   X   Instruction       Interpretation
80:A928   8   8   LDA $35
80:A92A   8   8   BMI $80:A938      ; After 32 calls writing $1F down to zero, the next entry sees $FF.
80:A92C   8   8   STA $00CB
80:A92F   8   8   STA $00CC
80:A932   8   8   STA $00CD
80:A935   8   8   DEC $35           ; The zero write precedes the underflow.
80:A937   8   8   RTS
```

### 80:A938

Call the fixed controller until completion.

```asm
; Source    M   X   Instruction       Interpretation
80:A938   8   8   JSL $07B440       ; This call bypasses the type 3 table entirely.
80:A93C   8   8   LDA $08A7
80:A93F   8   8   BNE $80:A942      ; Zero returns to the parent loop. Nonzero continues immediately.
80:A941   8   8   RTS
```

### 80:A942

Acknowledge completion and call a service with D zero.

```asm
; Source    M   X   Instruction       Interpretation
80:A942   8   8   LDA #$04
80:A944   8   8   TSB $00A3         ; Set bit 2 of $00A3.
80:A947   8   8   LDA #$20
80:A949   8   8   STA $00F2
80:A94C   8   8   PHD
80:A94D   8   8   PEA $0000
80:A950   8   8   PLD               ; Stack-load direct page zero around the service.
80:A951   8   8   JSL $00B4FF
80:A955   8   8   PLD               ; Restore the parent direct page.
```

### 80:A97D

End of the parent completion path.

```asm
; Source    M   X   Instruction       Interpretation
80:A97D   8   8   LDA #$08
80:A97F   8   8   STA $02           ; After additional work the parent installs substate $08.
80:A981   8   8   RTS
```

### 07:B440

Enter the fixed controller.

```asm
; Source    M   X   Instruction       Interpretation
07:B440   8   8   REP #$20          ; Only the accumulator changes width.
```

### 07:B442

Select a fixed direct page.

```asm
; Source    M   X   Instruction       Interpretation
07:B442  16   8   PHD               ; Preserve the caller page.
07:B443  16   8   LDA #$0D58
07:B446  16   8   TCD               ; D becomes $0D58 even on direct calls from $0D18.
07:B447  16   8   SEP #$20
```

### 07:B449

Primary state table and shared return.

```asm
; Source    M   X   Instruction       Interpretation
07:B449   8   8   LDX $01
07:B44B   8   8   JSR ($B450,X)     ; Use +$01 as an unscaled byte offset into six bank $07 words.
07:B44E   8   8   PLD               ; Restore D before returning to either long caller.
07:B44F   8   8   RTL
```

### 07:B45F

Initialization table.

```asm
; Source    M   X   Instruction       Interpretation
07:B45F   8   8   LDX $02
07:B461   8   8   JMP ($B464,X)     ; Four words for +$02 values 0, 2, 4 and 6.
```

### 07:B46C

Enter word clear.

```asm
; Source    M   X   Instruction       Interpretation
07:B46C   8   8   REP #$20          ; X remains eight bits.
```

### 07:B46E

Clear twenty adjacent words starting from the high end.

```asm
; Source    M   X   Instruction       Interpretation
07:B46E  16   8   LDX #$27
07:B470  16   8   STZ $0880,X       ; Offsets $27, $25, ... $01 clear $0881 through $08A8 inclusive. This excludes $0880 and includes $08A7.
07:B473  16   8   DEX
07:B474  16   8   DEX
07:B475  16   8   BPL $07:B470      ; Stop at X = $FF.
07:B477  16   8   SEP #$20
```

### 07:B479

Schedule the second initialization call.

```asm
; Source    M   X   Instruction       Interpretation
07:B479   8   8   LDA #$02
07:B47B   8   8   STA $02           ; Advance only the secondary state.
07:B47D   8   8   RTS
```

### 07:B47E

Set screen controls and select a word group.

```asm
; Source    M   X   Instruction       Interpretation
07:B47E   8   8   LDA #$40
07:B480   8   8   STA $05
07:B482   8   8   STA $08A2         ; Mirror the low X byte to $08A2.
07:B485   8   8   LDA #$40
07:B487   8   8   STA $08
07:B489   8   8   STA $08A3         ; Likewise mirror the low Y byte to $08A3.
07:B48C   8   8   LDA #$13
07:B48E   8   8   STA $00C1
07:B491   8   8   LDA #$01
07:B493   8   8   STA $0E           ; Set +$0E to one.
07:B495   8   8   LDX $0D4F
07:B498   8   8   LDA $BD8A,X       ; Translate the saved selector to a byte displacement using DB:$BD8A.
07:B49B   8   8   TAX
07:B49C   8   8   REP #$20
```

### 07:B49E

Exchange exactly three words.

```asm
; Source    M   X   Instruction       Interpretation
07:B49E  16   8   LDA $0302
07:B4A1  16   8   STA $7FC942       ; Save the old $0302 through $0307 at $7F:C942 through $7F:C947.
07:B4A5  16   8   LDA $0304
07:B4A8  16   8   STA $7FC944
07:B4AC  16   8   LDA $0306
07:B4AF  16   8   STA $7FC946
07:B4B3  16   8   LDA $BD93,X       ; Load three consecutive words beginning at DB:$BD93 plus the translated displacement.
07:B4B6  16   8   STA $0302
07:B4B9  16   8   LDA $BD95,X
07:B4BC  16   8   STA $0304
07:B4BF  16   8   LDA $BD97,X
07:B4C2  16   8   STA $0306
07:B4C5  16   8   SEP #$20
```

### 07:B4C7

Prepare the request and reset the three channels.

```asm
; Source    M   X   Instruction       Interpretation
07:B4C7   8   8   LDA #$01
07:B4C9   8   8   STA $00A1         ; Mark the changed palette.
07:B4CC   8   8   LDX $0D4F
07:B4CF   8   8   LDA $BD82,X
07:B4D2   8   8   TAX
07:B4D3   8   8   LDA $08E002,X     ; Use a second mapping via DB:$BD82 for this long indexed read.
07:B4D7   8   8   STA $0882
07:B4DA   8   8   STA $0883
07:B4DD   8   8   LDY #$A2
07:B4DF   8   8   JSL $00872F       ; First request with Y = $A2.
07:B4E3   8   8   LDA #$09
07:B4E5   8   8   STA $00CF
07:B4E8   8   8   LDA #$09
07:B4EA   8   8   STA $00CE
07:B4ED   8   8   LDA #$13
07:B4EF   8   8   STA $00C1
07:B4F2   8   8   STZ $3D           ; Clear the three byte accumulators.
07:B4F4   8   8   STZ $3E
07:B4F6   8   8   STZ $3F
07:B4F8   8   8   STZ $0012
07:B4FB   8   8   LDA #$01
07:B4FD   8   8   STA $3C
07:B4FF   8   8   LDA #$3C
07:B501   8   8   STA $3A           ; The initial $3C is overwritten at the end of the rise.
07:B503   8   8   LDA #$04
07:B505   8   8   STA $02           ; Schedule request $A4.
07:B507   8   8   RTS
```

### 07:B508

Submit the next request.

```asm
; Source    M   X   Instruction       Interpretation
07:B508   8   8   LDY #$A4
07:B50A   8   8   JSL $00872F       ; Both calls use the same routine. No success branch precedes the state change.
07:B50E   8   8   LDA #$06
07:B510   8   8   STA $02
07:B512   8   8   RTS
```

### 07:B513

Publish once before the active phase.

```asm
; Source    M   X   Instruction       Interpretation
07:B513   8   8   JSR $B641         ; This call occurs before clearing the two nested selectors.
07:B516   8   8   LDA #$02
07:B518   8   8   STA $01           ; Install primary state 2.
07:B51A   8   8   STZ $02
07:B51C   8   8   STZ $03
07:B51E   8   8   RTS
```

### 07:B51F

Active update shared by four primary selectors.

```asm
; Source    M   X   Instruction       Interpretation
07:B51F   8   8   LDX $02
07:B521   8   8   JSR ($B52E,X)     ; Only offset zero is evidenced at $B52E.
07:B524   8   8   JSR $B610         ; Apply any independent corrections after the phase handler.
07:B527   8   8   JSR $B641         ; Publish the result, even on the transition to cleanup.
07:B52A   8   8   JSR $B680         ; Finally update display controls.
07:B52D   8   8   RTS
```

### 07:B530

Select one of five active phases.

```asm
; Source    M   X   Instruction       Interpretation
07:B530   8   8   LDX $03
07:B532   8   8   JMP ($B535,X)     ; Index by +$03 without scaling.
```

### 80:9DD5

Rejoin after the optional sequence.

```asm
; Source    M   X   Instruction       Interpretation
80:9DD5   8   8   JSR $A52B         ; The bypass branches converge here.
```

### 80:A956

Widen the parent offset.

```asm
; Source    M   X   Instruction       Interpretation
80:A956   8   8   REP #$20          ; Enter a synchronous adjustment loop.
```

### 80:A958

Wait and decrement the horizontal offset.

```asm
; Source    M   X   Instruction       Interpretation
80:A958  16   8   JSR $AA6B         ; Call the parent wait helper.
80:A95B  16   8   LDA $00B7
80:A95E  16   8   SEC
80:A95F  16   8   SBC #$0004
80:A962  16   8   STA $00B7
80:A965  16   8   BNE $80:A958      ; Repeat until the offset reaches zero. This presumes a multiple of four.
80:A967  16   8   SEP #$20
```

### 80:A969

Finish parent processing before substate 8.

```asm
; Source    M   X   Instruction       Interpretation
80:A969   8   8   LDA #$02
80:A96B   8   8   TSB $1FE1         ; Set bit 1.
80:A96E   8   8   JSR $AA6B
80:A971   8   8   JSR $AA7B
80:A974   8   8   JSR $AA6B
80:A977   8   8   LDA #$82
80:A979   8   8   JSL $00E97B       ; Issue a request with A = $82.
```

### 07:B53F

Rise toward $50 by two per call.

```asm
; Source    M   X   Instruction       Interpretation
07:B53F   8   8   LDA $0880
07:B542   8   8   INC A
07:B543   8   8   INC A
07:B544   8   8   CMP #$50
07:B546   8   8   BCC $07:B552      ; Compare the eight-bit result before storing. From zero this takes 40 calls.
07:B548   8   8   LDA #$02
07:B54A   8   8   STA $03           ; On reaching the threshold select the first channel.
07:B54C   8   8   LDA #$1E
07:B54E   8   8   STA $3A           ; Arm 30 subsequent delay calls.
07:B550   8   8   LDA #$50
07:B552   8   8   STA $0880
07:B555   8   8   RTS
```

### 07:B556

Wait before channel 1.

```asm
; Source    M   X   Instruction       Interpretation
07:B556   8   8   LDA $3A           ; Test before decrement. A call which reduces one to zero still returns from this phase without taking a step.
07:B558   8   8   BEQ $07:B55D
07:B55A   8   8   DEC $3A
07:B55C   8   8   RTS
```

### 07:B571

Wait before channel 2.

```asm
; Source    M   X   Instruction       Interpretation
07:B571   8   8   LDA $3A           ; Test before decrement. A call which reduces one to zero still returns from this phase without taking a step.
07:B573   8   8   BEQ $07:B578
07:B575   8   8   DEC $3A
07:B577   8   8   RTS
```

### 07:B58C

Wait before channel 3.

```asm
; Source    M   X   Instruction       Interpretation
07:B58C   8   8   LDA $3A           ; Test before decrement. A call which reduces one to zero still returns from this phase without taking a step.
07:B58E   8   8   BEQ $07:B593
07:B590   8   8   DEC $3A
07:B592   8   8   RTS
```

### 07:B5A7

Wait before release.

```asm
; Source    M   X   Instruction       Interpretation
07:B5A7   8   8   LDA $3A           ; Test before decrement. A call which reduces one to zero still returns from this phase without taking a step.
07:B5A9   8   8   BEQ $07:B5AE
07:B5AB   8   8   DEC $3A
07:B5AD   8   8   RTS
```

### 07:B55D

First channel threshold.

```asm
; Source    M   X   Instruction       Interpretation
07:B55D   8   8   JSR $B5C7         ; Add three to +$3D.
07:B560   8   8   LDA $3D
07:B562   8   8   CMP #$80
07:B564   8   8   BCC $07:B570      ; Below $80 keep accumulating. Otherwise clear this channel, advance and rearm the delay.
07:B566   8   8   STZ $3D
07:B568   8   8   LDA #$04
07:B56A   8   8   STA $03
07:B56C   8   8   LDA #$1E
07:B56E   8   8   STA $3A
07:B570   8   8   RTS
```

### 07:B578

Second channel threshold.

```asm
; Source    M   X   Instruction       Interpretation
07:B578   8   8   JSR $B5CF
07:B57B   8   8   LDA $3E
07:B57D   8   8   CMP #$80
07:B57F   8   8   BCC $07:B58B      ; After adding three to +$3E, reaching $80 or higher clears it and arms phase 6.
07:B581   8   8   STZ $3E
07:B583   8   8   LDA #$06
07:B585   8   8   STA $03
07:B587   8   8   LDA #$1E
07:B589   8   8   STA $3A
07:B58B   8   8   RTS
```

### 07:B593

Third channel threshold.

```asm
; Source    M   X   Instruction       Interpretation
07:B593   8   8   JSR $B5D7
07:B596   8   8   LDA $3F
07:B598   8   8   CMP #$80
07:B59A   8   8   BCC $07:B5A6      ; The first unadjusted crossing from zero is $81 on step 43. Reset and arm release.
07:B59C   8   8   STZ $3F
07:B59E   8   8   LDA #$08
07:B5A0   8   8   STA $03
07:B5A2   8   8   LDA #$1E
07:B5A4   8   8   STA $3A
07:B5A6   8   8   RTS
```

### 07:B5AE

Release all three channels together.

```asm
; Source    M   X   Instruction       Interpretation
07:B5AE   8   8   LDA $0880
07:B5B1   8   8   BEQ $07:B5C2      ; Test before subtraction. Starting from $50, the 40th step stores zero and the next call advances.
07:B5B3   8   8   DEC A
07:B5B4   8   8   DEC A
07:B5B5   8   8   STA $0880
07:B5B8   8   8   JSR $B5C7         ; Add three to each channel after the subtraction.
07:B5BB   8   8   JSR $B5CF
07:B5BE   8   8   JSR $B5D7
07:B5C1   8   8   RTS
```

### 07:B5C2

Request cleanup.

```asm
; Source    M   X   Instruction       Interpretation
07:B5C2   8   8   LDA #$04
07:B5C4   8   8   STA $01           ; Only changes +$01. Control still returns through the post-phase calls this time.
07:B5C6   8   8   RTS
```

### 07:B5C7

Step channel 1.

```asm
; Source    M   X   Instruction       Interpretation
07:B5C7   8   8   LDA $3D           ; This helper adds three modulo 256. Its caller owns any threshold check.
07:B5C9   8   8   CLC
07:B5CA   8   8   ADC #$03
07:B5CC   8   8   STA $3D
07:B5CE   8   8   RTS
```

### 07:B5CF

Step channel 2.

```asm
; Source    M   X   Instruction       Interpretation
07:B5CF   8   8   LDA $3E           ; This helper adds three modulo 256. Its caller owns any threshold check.
07:B5D1   8   8   CLC
07:B5D2   8   8   ADC #$03
07:B5D4   8   8   STA $3E
07:B5D6   8   8   RTS
```

### 07:B5D7

Step channel 3.

```asm
; Source    M   X   Instruction       Interpretation
07:B5D7   8   8   LDA $3F           ; This helper adds three modulo 256. Its caller owns any threshold check.
07:B5D9   8   8   CLC
07:B5DA   8   8   ADC #$03
07:B5DC   8   8   STA $3F
07:B5DE   8   8   RTS
```

### 07:B5DF

Cleanup on the next primary dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:B5DF   8   8   JSL $02DAE7       ; Run the position check once more.
07:B5E3   8   8   LDA #$17
07:B5E5   8   8   STA $00C1         ; Force $17 regardless of the range outcome.
07:B5E8   8   8   INC $08A7         ; Signal the parent before clearing the header.
07:B5EB   8   8   REP #$20
```

### 07:B5ED

Clear three words and restore the saved palette.

```asm
; Source    M   X   Instruction       Interpretation
07:B5ED  16   8   STZ $00           ; Word stores clear +$00 through +$03 and +$0E through +$0F.
07:B5EF  16   8   STZ $02
07:B5F1  16   8   STZ $0E
07:B5F3  16   8   LDA $7FC942       ; Read back the same six bytes saved during setup.
07:B5F7  16   8   STA $0302
07:B5FA  16   8   LDA $7FC944
07:B5FE  16   8   STA $0304
07:B601  16   8   LDA $7FC946
07:B605  16   8   STA $0306
07:B608  16   8   SEP #$20
```

### 07:B60A

Mark the restoration.

```asm
; Source    M   X   Instruction       Interpretation
07:B60A   8   8   LDA #$01
07:B60C   8   8   STA $00A1         ; Set the same request byte as on entry.
07:B60F   8   8   RTS
```

### 07:B610

Apply three optional adjustments in order.

```asm
; Source    M   X   Instruction       Interpretation
07:B610   8   8   LDA $0888
07:B613   8   8   BEQ $07:B620      ; Skip each zero counter independently.
07:B615   8   8   DEC $0888
07:B618   8   8   LDA $3D
07:B61A   8   8   CLC
07:B61B   8   8   ADC $088B         ; A live counter consumes one tick and adds its paired delta, even on the last tick.
07:B61E   8   8   STA $3D
07:B620   8   8   LDA $0889
07:B623   8   8   BEQ $07:B630
07:B625   8   8   DEC $0889
07:B628   8   8   LDA $3E
07:B62A   8   8   CLC
07:B62B   8   8   ADC $088C         ; The second addition affects +$3E.
07:B62E   8   8   STA $3E
07:B630   8   8   LDA $088A
07:B633   8   8   BEQ $07:B640
07:B635   8   8   DEC $088A
07:B638   8   8   LDA $3F
07:B63A   8   8   CLC
07:B63B   8   8   ADC $088D         ; The third addition affects +$3F.
07:B63E   8   8   STA $3F
07:B640   8   8   RTS
```

### 07:B641

Write one fixed eight-byte record.

```asm
; Source    M   X   Instruction       Interpretation
07:B641   8   8   LDX $0D4F
07:B644   8   8   LDA $BD82,X       ; Reuse the saved selector for the header.
07:B647   8   8   STA $1E28
07:B64A   8   8   LDA $3D
07:B64C   8   8   STA $1E29         ; Write channels in +$3D, +$3E, +$3F order.
07:B64F   8   8   LDA $3E
07:B651   8   8   STA $1E2A
07:B654   8   8   LDA $3F
07:B656   8   8   STA $1E2B
07:B659   8   8   LDA $0880
07:B65C   8   8   STA $1E2C         ; Offsets four and five of the record copy $0880 and $0881.
07:B65F   8   8   LDA $0881
07:B662   8   8   STA $1E2D
07:B665   8   8   LDA #$10
07:B667   8   8   STA $1E2E         ; Byte six is constant $10.
07:B66A   8   8   LDA $0883
07:B66D   8   8   STA $1E2F
07:B670   8   8   STZ $1F73
07:B673   8   8   STZ $1F74
07:B676   8   8   LDA $1F69
07:B679   8   8   CLC
07:B67A   8   8   ADC #$08
07:B67C   8   8   STA $1F69         ; Add eight to $1F69 as a byte. The write addresses themselves stay fixed.
07:B67F   8   8   RTS
```

### 07:B680

Gate the position helper.

```asm
; Source    M   X   Instruction       Interpretation
07:B680   8   8   LDA $3C
07:B682   8   8   BEQ $07:B689      ; When +$3C is zero force $13 directly.
07:B684   8   8   JSL $02DAE7
07:B688   8   8   RTS
```

### 07:B689

Inactive path.

```asm
; Source    M   X   Instruction       Interpretation
07:B689   8   8   LDA #$13
07:B68B   8   8   STA $00C1         ; No position write occurs.
07:B68E   8   8   RTS
```

### 02:DAE7

Use unsigned word comparisons.

```asm
; Source    M   X   Instruction       Interpretation
02:DAE7   8   8   REP #$21          ; Clear carry for the first addition.
```

### 02:DAE9

Check both axes, then derive display offsets.

```asm
; Source    M   X   Instruction       Interpretation
02:DAE9  16   8   LDA $1E5D
02:DAEC  16   8   ADC #$0080
02:DAEF  16   8   SEC
02:DAF0  16   8   SBC $05
02:DAF2  16   8   CLC
02:DAF3  16   8   ADC #$00E0
02:DAF6  16   8   CMP #$01C0
02:DAF9  16   8   BCS $02:DB37      ; Reject if ($1E5D + $160 - X) modulo 65536 is at least $1C0. The accepted path carries zero into the Y addition.
02:DAFB  16   8   LDA $1E60
02:DAFE  16   8   ADC #$0080
02:DB01  16   8   SEC
02:DB02  16   8   SBC $08
02:DB04  16   8   CLC
02:DB05  16   8   ADC #$00E0
02:DB08  16   8   CMP #$01C0
02:DB0B  16   8   BCS $02:DB37      ; Apply the same test with $1E60 and Y.
02:DB0D  16   8   LDA $05
02:DB0F  16   8   SEC
02:DB10  16   8   SBC $1E5D
02:DB13  16   8   EOR #$FFFF
02:DB16  16   8   INC A
02:DB17  16   8   CLC
02:DB18  16   8   ADC #$0030
02:DB1B  16   8   STA $00BD         ; Write $1E5D - X + $30 modulo 65536.
02:DB1E  16   8   LDA $08
02:DB20  16   8   SEC
02:DB21  16   8   SBC $1E60
02:DB24  16   8   EOR #$FFFF
02:DB27  16   8   INC A
02:DB28  16   8   CLC
02:DB29  16   8   ADC #$0030
02:DB2C  16   8   STA $00BF         ; Write the matching Y value.
02:DB2F  16   8   SEP #$30
```

### 02:DB31

Both axes passed.

```asm
; Source    M   X   Instruction       Interpretation
02:DB31   8   8   LDA #$17
02:DB33   8   8   STA $00C1         ; Select $17.
02:DB36   8   8   RTL
```

### 02:DB37

Reject either axis.

```asm
; Source    M   X   Instruction       Interpretation
02:DB37  16   8   SEP #$30          ; Restore byte widths without changing the offsets.
```

### 02:DB39

Outside the two-axis window.

```asm
; Source    M   X   Instruction       Interpretation
02:DB39   8   8   LDA #$13
02:DB3B   8   8   STA $00C1         ; Select $13.
02:DB3E   8   8   RTL
```

### 00:872F

Request wrapper.

```asm
; Source    M   X   Instruction       Interpretation
00:872F   8   8   REP #$20          ; Widen A before saving D.
```

### 00:8731

Temporarily switch to direct page zero.

```asm
; Source    M   X   Instruction       Interpretation
00:8731  16   8   PHD
00:8732  16   8   LDA #$0000
00:8735  16   8   TCD               ; The selector in Y survives this D switch.
00:8736  16   8   JSR $873B         ; The request path exits through SEP #$30 at $8799.
```

### 00:8739

Return to fixed page.

```asm
; Source    M   X   Instruction       Interpretation
00:8739   8   8   PLD               ; Restore the controller page.
00:873A   8   8   RTL
```

### 00:873B

Request table width.

```asm
; Source    M   X   Instruction       Interpretation
00:873B  16   8   REP #$20          ; The wrapper has already selected a word accumulator.
```

### 00:873D

Read a request pointer.

```asm
; Source    M   X   Instruction       Interpretation
00:873D  16   8   LDA $97AD,Y       ; Use Y as a byte displacement from DB:$97AD.
00:8740  16   8   STA $10           ; Save the word in page-zero scratch for indirect reads.
00:8742  16   8   LDY #$00
00:8744  16   8   LDX $A4
```

### 00:8799

Request loop exit.

```asm
; Source    M   X   Instruction       Interpretation
00:8799  16   8   SEP #$30          ; Return both registers to byte widths.
```

### 00:879B

Store queue cursor.

```asm
; Source    M   X   Instruction       Interpretation
00:879B   8   8   STX $A4           ; On exit X is written to page-zero $A4.
00:879D   8   8   RTS
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `XSharp.Enemies.X3/Roster.cs`
- `docs/enemies/projectile-review.md`
- `docs/enemies/common-enemy-roster.md`
- `tools/parity/native_cx4_inputs.py`
- `tools/parity/test_native_cx4_inputs.py`
- `docs/parity/native-cx4-inputs/README.md`

## Open questions

- No dynamic type 3 spawn was established. The static direct caller proves a separate route. The number of calls can differ from elapsed frames, especially if $00A9 redirects the parent.
- Absolute indexed loads at $BD82, $BD8A and $BD93 depend on the incoming data bank. Bank $06 is a candidate from the selector layout. JSL alone does not select the data bank. No asset values or visible output were inferred.
- The CX4 probes link $07:B4CC and $07:B641 to $04:DA7E with DBR $06. Saved values 1 through 8 select displacements $10,$24,$20,$0C,$14,$18,$28,$1C. The command count comes from $0883. The tests use consecutive isolated fragments with no intervening game updates. The source of nonzero adjustment counters, runtime bank selection and rendered output remain open.

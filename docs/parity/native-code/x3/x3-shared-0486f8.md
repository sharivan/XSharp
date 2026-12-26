# X3 — Conditional player action $74, horizontal input latch and two release paths

$04:86F8 (headerless file offset $0206F8). The action table is real. The tested request $F4 at $0A7B is injected. No placement or enemy has been shown to post it. Two immediate loads in this handler matter for the timer and exit. Several enemies already test player action $74 separately.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player DP $09D8 | +$02 | 1 | Action byte. $74 indexes $04:82BF. | `04:823F` |
| Player DP $09D8 | +$03 | 1 | Substate 00, 02 or 04. | `04:86F8`, `04:8705`, `04:877C` |
| Player DP $09D8 | +$0F | 1 | Animation marker. Bit 7 drives the selection change, bit 0 is shifted into carry on the alternate exit. | `04:876D`, `04:8789` |
| Player DP $09D8 | +$1C | 2 | Vertical velocity in signed 1/256 pixel units. Negative is down. | `04:8759`, `04:875D`, `04:8769`, `04:876B` |
| Player DP $09D8 | +$3B | 1 | Fresh control high byte, only low two bits tested while the latch is empty. | `04:87D1`, `04:87D7` |
| Player DP $09D8 | +$4E | 1 | Main countdown, initially 240. Consume one or eight units per nonzero visit. | `04:8719`, `04:8799`, `04:879D`, `04:87B4`, `04:87B8`, `04:87BD` |
| Player DP $09D8 | +$5E | 1 | Bit 2 is the current floor snapshot. | `04:8761`, `04:8774` |
| Player DP $09D8 | +$6B | 1 | Independent flashing timer initialized to 60. | `04:8725` |
| Player DP $09D8 | +$7C | 1 | Charge gate incremented by entry and decremented on the step 04 exit only within this action. | `04:8712`, `04:8794` |
| Player DP $09D8 | +$AC | 1 | Set bit 4, also read at $04:8648 on the separate damage path. | `04:872D` |
| Player DP $09D8 | +$B9 | 1 | Window counter 16 down to zero. | `04:874B`, `04:87C3`, `04:87C9`, `04:87EC`, `04:87F2` |
| Player DP $09D8 | +$BA | 1 | Pending latch values 0, 1, 2. A reset discards even a valid latch. | `04:87CB`, `04:87CD`, `04:87E0`, `04:87E6`, `04:87EE` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:82BF` | `F8 86` | `04` | `04:86F8` | `04:8241` | Action $74 after removing the request bit. |
| `04:86FD` | `03 87` | `04` | `04:8703` | `04:86FA` | 00 initialize, no timer consumption. |
| `04:86FF` | `4E 87` | `04` | `04:874E` | `04:86FA` | 02 update until the marker and floor coincide, or expire. |
| `04:8701` | `8F 87` | `04` | `04:878F` | `04:86FA` | 04 tick while waiting for expiry. |
| `04:8708` | `F7 9C` | `04` | `04:9CF7` | `04:8707` | Clear the prior flag. |
| `04:870B` | `C9 D4 04` | encoded | `04:D4C9` | `04:870A` | Clear active shots. |
| `04:870F` | `81 8E 04` | encoded | `04:8E81` | `04:870E` | Reset weapon state. |
| `04:8715` | `D6 B6` | `04` | `04:B6D6` | `04:8714` | Refresh palette. |
| `04:8738` | `72 AF` | `04` | `04:AF72` | `04:8737` | Read motion row. |
| `04:873B` | `45 B6` | `04` | `04:B645` | `04:873A` | Set player descriptor. |
| `04:8744` | `8A A6` | `04` | `04:A68A` | `04:8743` | Special assembly setup. |
| `04:8749` | `F4 B8` | `04` | `04:B8F4` | `04:8748` | Initial selection. |
| `04:874F` | `99 87` | `04` | `04:8799` | `04:874E` | Step 02 timer service. |
| `04:8772` | `FA 87` | `04` | `04:87FA` | `04:8771` | Marker-driven shield update. |
| `04:8781` | `F4 B8` | `04` | `04:B8F4` | `04:8780` | Second sequence selection. |
| `04:8784` | `FB B8` | `04` | `04:B8FB` | `04:8783` | Tick the first sequence. |
| `04:8787` | `6C B8` | `04` | `04:B86C` | `04:8786` | Apply gravity then integrate. |
| `04:8790` | `99 87` | `04` | `04:8799` | `04:878F` | Step 04 timer service. |
| `04:8797` | `FB B8` | `04` | `04:B8FB` | `04:8796` | Tick the second sequence. |
| `04:87A6` | `EA A6` | `04` | `04:A6EA` | `04:87A5` | Idle setter. |
| `04:87AB` | `5B A7` | `04` | `04:A75B` | `04:87AA` | Statically present alternate fall setter. |
| `04:87B0` | `C3 87` | `04` | `04:87C3` | `04:87AF` | Horizontal latch. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:823F

Dispatcher edge

```asm
; Source    M   X   Instruction       Interpretation
04:823F   8   8   LDX $02           ; M=X=8, D=$09D8 and DBR=$06. $04:8213 has just processed the pending request if allowed by $04:A6D4.
04:8241   8   8   JSR ($824B,X)     ; An even action index of $74 selects the word at $82BF. JSR supplies the return address for the phase handler.
```

### 04:86F8

Select one of three steps

```asm
; Source    M   X   Instruction       Interpretation
04:86F8   8   8   LDX $03           ; Read +$03 as a byte offset directly. The main dispatcher has already consumed the request.
04:86FA   8   8   JMP ($86FD,X)
```

### 04:8703

Initialize

```asm
; Source    M   X   Instruction       Interpretation
04:8703   8   8   LDA #$02
04:8705   8   8   STA $03
04:8707   8   8   JSR $9CF7         ; Clear bit zero of +$7E.
04:870A   8   8   JSL $04D4C9       ; Reset the active weapon pool and selected effect records.
04:870E   8   8   JSL $048E81       ; Clear player weapon and sequence fields through the shared service.
04:8712   8   8   INC $7C           ; Increment the same counter that gates charge checks at $04:AB82.
04:8714   8   8   JSR $B6D6         ; Refresh the character and weapon palette.
04:8717   8   8   LDA #$F0
04:8719   8   8   STA $4E           ; Seed the 240-unit countdown. The 60-visit timer below is independent.
04:871B   8   8   LDA #$08
04:871D   8   8   STA $2F
04:871F   8   8   STA $30
04:8721   8   8   STZ $88
04:8723   8   8   LDA #$3C
04:8725   8   8   STA $6B           ; The player pre-dispatch service decrements +$6B before later action visits.
04:8727   8   8   LDA #$80
04:8729   8   8   TRB $87
04:872B   8   8   LDA #$10
04:872D   8   8   TSB $AC           ; Set bit four of +$AC. The separate damage entry also tests and clears this bit.
04:872F   8   8   STZ $6E
04:8731   8   8   STZ $64
04:8733   8   8   STZ $50
04:8735   8   8   LDX #$2A
04:8737   8   8   JSR $AF72         ; Use row $06:B29C through $04:AF72. It supplies X=$FF76 before facing, Y=$0200 and gravity $40.
04:873A   8   8   JSR $B645         ; Choose descriptor $B404 or $B40E from character +$B6.
04:873D   8   8   REP #$20
04:873F  16   8   STZ $79           ; Word clear. The following SEP returns to byte A.
04:8741  16   8   SEP #$20
04:8743   8   8   JSR $A68A         ; Select the special equipment family through the routine shared with other actions.
04:8746   8   8   LDA #$1D
04:8748   8   8   JSR $B8F4         ; Select $1D without animation advancement on this visit.
04:874B   8   8   STZ $B9           ; Only clear the window byte. The first input check then initializes the latch.
04:874D   8   8   RTS
```

### 04:874E

Early exit from step 02

```asm
; Source    M   X   Instruction       Interpretation
04:874E   8   8   JSR $8799         ; Carry set means the action was changed to idle.
04:8751   8   8   BCC $04:8754
04:8753   8   8   RTS               ; This path skips the +$7C decrement used in step 04.
```

### 04:8754

Constrain velocity and wait for a marker on the floor

```asm
; Source    M   X   Instruction       Interpretation
04:8754   8   8   REP #$20
04:8756  16   8   LDA #$FA80
04:8759  16   8   CMP $1C           ; Use N from the raw word subtraction to choose the −1408 cap before gravity.
04:875B  16   8   BMI $04:875F
04:875D  16   8   STA $1C
04:875F  16   8   SEP #$20
04:8761   8   8   LDA $5E
04:8763   8   8   BIT #$04          ; Floor bit 2 zeros the vertical speed. The integration path below can apply gravity on this same visit.
04:8765   8   8   BEQ $04:876D
04:8767   8   8   STZ $2F
04:8769   8   8   STZ $1C
04:876B   8   8   STZ $1D
04:876D   8   8   BIT $0F           ; BIT direct copies bit 7 of +$0F to N. The old marker is tested before the animation tick.
04:876F   8   8   BPL $04:8783
04:8771   8   8   JSR $87FA         ; The shield service can run regardless of the floor.
04:8774   8   8   LDA $5E
04:8776   8   8   BIT #$04
04:8778   8   8   BEQ $04:8783      ; Only a floor and a negative marker together select the second sequence.
04:877A   8   8   LDA #$04
04:877C   8   8   STA $03
04:877E   8   8   LDA #$1C
04:8780   8   8   JMP $B8F4         ; Tail-select sequence $1C, preserving the ongoing limit and input history.
```

### 04:8783

Remain in step 02

```asm
; Source    M   X   Instruction       Interpretation
04:8783   8   8   JSR $B8FB         ; Tick sequence $1D.
04:8786   8   8   JSR $B86C         ; Integrate after acceleration. The downward limit after subtraction is −1472.
04:8789   8   8   LDA $0F
04:878B   8   8   LSR A
04:878C   8   8   BCC $04:878E      ; Carry comes from the low marker bit, but both branch outcomes reach the same RTS.
04:878E   8   8   RTS
```

### 04:878F

Step 04

```asm
; Source    M   X   Instruction       Interpretation
04:878F   8   8   JSR $8799
04:8792   8   8   BCC $04:8796      ; Only release decrements +$7C.
04:8794   8   8   DEC $7C
04:8796   8   8   JMP $B8FB         ; Advance the current animation even on the exit visit.
```

### 04:8799

Shared expiry service

```asm
; Source    M   X   Instruction       Interpretation
04:8799   8   8   LDA $4E
04:879B   8   8   BNE $04:87AF      ; A zero timer on entry releases without reading any input.
04:879D   8   8   STZ $4E
04:879F   8   8   LDA #$2B          ; Immediate $2B. This does not load the contact field at +$2B.
04:87A1   8   8   BIT #$04          ; $2B AND $04 is always zero. Z=1 and BNE cannot take the alternate path in this revision.
04:87A3   8   8   BNE $04:87AA
04:87A5   8   8   JSR $A6EA         ; Clear the action word, +$55 and +$2F via the ordinary idle setter.
04:87A8   8   8   SEC               ; Report release in carry to either caller.
04:87A9   8   8   RTS
```

### 04:87AA

Unobserved fall alternative

```asm
; Source    M   X   Instruction       Interpretation
04:87AA   8   8   JSR $A75B         ; A jump directly here would set action 08. The preceding immediate operand rules out this edge from $879F.
04:87AD   8   8   SEC
04:87AE   8   8   RTS
```

### 04:87AF

Ordinary step

```asm
; Source    M   X   Instruction       Interpretation
04:87AF   8   8   JSR $87C3         ; Input helper returns carry set for a matched latch.
04:87B2   8   8   BCS $04:87B8
04:87B4   8   8   DEC $4E           ; Otherwise decrement by one. A resulting zero waits for the next visit.
04:87B6   8   8   CLC               ; Both ordinary progress and a matched subtraction without borrow report carry clear.
04:87B7   8   8   RTS
```

### 04:87B8

Fast step

```asm
; Source    M   X   Instruction       Interpretation
04:87B8   8   8   LDA $4E
04:87BA   8   8   SEC
04:87BB   8   8   SBC #$08          ; Subtract eight rather than one.
04:87BD   8   8   STA $4E
04:87BF   8   8   BCS $04:87B6      ; An exact zero has carry set here and takes the non-release return at $87B6.
04:87C1   8   8   BRA $04:879D      ; A borrow clears the timer again and releases immediately.
```

### 04:87C3

Input latch setup

```asm
; Source    M   X   Instruction       Interpretation
04:87C3   8   8   LDA $B9
04:87C5   8   8   BNE $04:87CD      ; Only zero on entry starts a new window and discards the old latch.
04:87C7   8   8   LDA #$10
04:87C9   8   8   STA $B9
04:87CB   8   8   STZ $BA
04:87CD   8   8   LDA $BA
04:87CF   8   8   BNE $04:87E4      ; A nonzero latch skips all reads of the fresh-input byte.
04:87D1   8   8   LDA $3B           ; Test fresh horizontal bits 0 and 1.
04:87D3   8   8   BIT #$03
04:87D5   8   8   BEQ $04:87F2
04:87D7   8   8   LDA $3B
04:87D9   8   8   AND #$03
04:87DB   8   8   DEC A             ; Map 1 to 2, 2 to 1 and 3 to 2.
04:87DC   8   8   BNE $04:87E0
04:87DE   8   8   LDA #$02
04:87E0   8   8   STA $BA
04:87E2   8   8   BRA $04:87F2      ; A newly stored latch still consumes a window count and returns carry clear.
```

### 04:87E4

Pending latch path

```asm
; Source    M   X   Instruction       Interpretation
04:87E4   8   8   LDA #$3B          ; Immediate $3B. This is a constant mask, not a second read of +$3B.
04:87E6   8   8   BIT $BA           ; Both possible nonzero latches intersect the mask, even if no new key is pressed.
04:87E8   8   8   BEQ $04:87F2
04:87EA   8   8   LDA #$10
04:87EC   8   8   STA $B9           ; Reset to sixteen, clear the latch and return carry set without decrementing the window.
04:87EE   8   8   STZ $BA
04:87F0   8   8   SEC
04:87F1   8   8   RTS
```

### 04:87F2

Unmatched path

```asm
; Source    M   X   Instruction       Interpretation
04:87F2   8   8   DEC $B9           ; A first edge on the last window unit is forgotten at the next zero-window reset.
04:87F4   8   8   CLC
04:87F5   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-player-states.md`
- `docs/parity/native-code/x3/x3-armor-shield.md`
- `docs/parity/native-code/x3/x3-shared-009b44.md`
- `docs/parity/native-code/x3/x3-service-04d4c9.md`
- `docs/parity/native-code/x3/x3-service-04b6d6.md`
- `docs/parity/native-code/x3/x3-service-04b6d0.md`
- `docs/parity/native-code/x3/x3-pool-f8a4-01.md`
- `docs/parity/native-code/x3/x3-blizzard-buffalo.md`
- `docs/parity/native-code/x3/x3-pool-f527-1b.md`
- `docs/parity/native-code/x3/x3-service-3feb94.md`
- `docs/parity/native-code/x3/x3-volt-catfish.md`
- `docs/parity/native-code/x3/x3-z-saber.md`
- `XSharp.Bosses.X3/Controllers/TunnelRhinoControl.cs`
- `XSharp.Bosses.X3/TunnelRhino.cs`
- `XSharp.Bosses.X3/Controllers/VoltCatfishControl.cs`
- `XSharp.Bosses.X3/Controllers/BlizzardBeamControl.cs`
- `XSharp.Tests/X3TunnelRhinoControlTests.cs`

## Open questions

- Regression. test_x3_player_escape.py injects $F4 through the pending request gate. Starting from action zero, the player enters $74 on visit zero. Actions $0C and $58 defer this request. A supplied floor on each visit moves X into step four at 35, the nonzero +$B6 control at 5. Both release at 241 with no edges. Pulses on odd visits consume 1 then 8 and release at 54. An isolated first edge also qualifies without a second press, except at the window reset boundary.
- Air control. With no floor and the same pulses, release at 54 leaves +$7C=1 and +$AC bit 4 set. $04:AB82 then clears charge fields. The separately invoked $04:8646 damage edge consumes this counter. Whether a live encounter permits an airborne timeout without any intervening state change is unknown.
- XSharp. TunnelRhinoControl and VoltCatfishControl test player state $74. The reviewed TunnelRhino adapter supplies other states. A direct Blizzard Buffalo idle visit after each pulse test update keeps the boss countdown at five until the release visit, then decrements it to four. This is a consumer, with no evidence that it posted the request.
- Provenance remains open. The $01:D082 ice branch actually posts $9E via $04:D1CA for action $1E, consistent with its own timer and button path. Neither this test nor a matching constant in a script justifies assigning $74 to that effect. The two six-byte immediate-mask sequences are each unique in X3 and absent as exact sequences in X1 and X2, without a claim about functionally similar code.

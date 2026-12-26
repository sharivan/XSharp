# X3 — Press Disposer changes the main screen after the flash countdown and before checking cargo

$13:D299 (headerless file offset $09D299). Active core $5A uses D at its enemy record and DBR=$06, M8/X8 with binary arithmetic. The flash tick precedes the main layer decision. A surviving hit clears bit 1 now, the next 59 core visits toggle it and the 60th forces it on. The same update path chooses a warning, requests cancellation or waits for the flood projectile. Timers below count scheduled visits, independent of rendering.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Core | +$37 | 1 | Flash counter set to 60 on hit and decremented before layer selection. | `13:C853`, `02:DF7C`, `13:D299` |
| Core | +$28 | 1 | Temporary receiver. Restored from $1F57. | `13:C857`, `02:DF87` |
| Low WRAM | $00C1 | 1 | Main screen bit 1, toggled from its own prior value. | `13:C85B`, `13:D2A2`, `13:D2A8` |
| Core | +$03 | 1 | Even state byte. $02 warns, $06 holds and $0A waits for the projectile. | `13:C7E0`, `13:C876`, `13:C927`, `13:C978` |
| Core | +$39 | 1 | Idle timer or phase duration. | `13:C87A`, `13:C889`, `13:C895`, `13:C96F` |
| Bank $7F | $CD90 | 1 | Shared request. Nonzero freezes normal idle time. | `13:C87D`, `13:CECA`, `13:CF33`, `13:CF3C`, `13:CF44` |
| Bank $7F | $CD92 | 2 | Offset to cargo whose integer X is at +5. | `13:CEF6`, `13:CEFB` |
| Bank $7F | $CD96 | 1 | Latched nozzle destruction. | `13:CEDE`, `13:CEE4`, `13:C90F` |
| Bank $7F | $CD97 | 1 | Acknowledgement set by the flood projectile. | `13:C909`, `13:C967`, `08:D21B` |
| Projectile | +$34 | 1 | 96-visit pour timer. | `08:D206` |
| Bank $7F | $CD9A | 2 | Rising water scroll, mirrored to $00BF. | `08:D42E`, `08:D438`, `08:D43C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `13:C863` | `6F C8` | `13` | `13:C86F` | `13:C7E2` | Idle. |
| `13:C865` | `A7 C8` | `13` | `13:C8A7` | `13:C7E2` | Warning. |
| `13:C867` | `DC C8` | `13` | `13:C8DC` | `13:C7E2` | Descending. |
| `13:C869` | `2A C9` | `13` | `13:C92A` | `13:C7E2` | Hold. |
| `13:C86B` | `37 C9` | `13` | `13:C937` | `13:C7E2` | Rising. |
| `13:C86D` | `67 C9` | `13` | `13:C967` | `13:C7E2` | Flood wait. |
| `13:C7DA` | `64 DF 02` | encoded | `02:DF64` | `13:C7D9` | Tick flash. |
| `13:C7DE` | `99 D2` | `13` | `13:D299` | `13:C7DD` | Set layer. |
| `13:C7E6` | `36 D6 02` | encoded | `02:D636` | `13:C7E5` | Submit core. |
| `13:C7EA` | `31 CB 04` | encoded | `04:CB31` | `13:C7E9` | Player contact. |
| `13:C7EE` | `74 CB 04` | encoded | `04:CB74` | `13:C7ED` | Attack contact. |
| `13:C84E` | `00 80 01` | encoded | `01:8000` | `13:C84D` | CPU request. |
| `13:C870` | `C4 CE` | `13` | `13:CEC4` | `13:C86F` | Request decision. |
| `13:C923` | `11 CE` | `13` | `13:CE11` | `13:C922` | Create the projectile. |
| `13:CE12` | `DE D8 02` | encoded | `02:D8DE` | `13:CE11` | Projectile allocation. |
| `13:C974` | `6B CF` | `13` | `13:CF6B` | `13:C973` | Conveyor patch. |
| `08:D1FE` | `2C D4` | `08` | `08:D42C` | `08:D1FD` | Scroll helper. |
| `08:D203` | `2B 80 01` | encoded | `01:802B` | `08:D202` | CPU request. |
| `08:D20D` | `67 B9 04` | encoded | `04:B967` | `08:D20C` | Finish animation. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 13:C7D5

Order of one active core update.

```asm
; Source    M   X   Instruction       Interpretation
13:C7D5   8   8   JSL $04D8D5
13:C7D9   8   8   JSL $02DF64       ; Decrement +$37 here if nonzero, before the layer test.
13:C7DD   8   8   JSR $D299         ; Read the post-decrement count.
13:C7E0   8   8   LDX $03
13:C7E2   8   8   JSR ($C863,X)     ; Dispatch using the even byte offset. Submission and contacts follow the state work.
13:C7E5   8   8   JSL $02D636
13:C7E9   8   8   JSL $04CB31
13:C7ED   8   8   JSL $04CB74
13:C7F1   8   8   BMI $13:C81A      ; Negative selects defeat. Other nonzero results branch to the new flash after this state update.
13:C7F3   8   8   BNE $13:C84B
```

### 13:C84B

Surviving hit.

```asm
; Source    M   X   Instruction       Interpretation
13:C84B   8   8   LDA #$21
13:C84D   8   8   JSL $018000
13:C851   8   8   LDA #$3C
13:C853   8   8   STA $37           ; Set or restart 60 visits.
13:C855   8   8   LDA #$01
13:C857   8   8   STA $28           ; Install temporary receiver 1.
13:C859   8   8   LDA #$02
13:C85B   8   8   TRB $00C1         ; Clear bit 1 immediately. There is no simultaneous write to $00C2.
13:C85E   8   8   LDA #$0E
13:C860   8   8   TRB $11           ; Clear palette bits 1..3 independently.
13:C862   8   8   RTS
```

### 02:DF64

No previous flash.

```asm
; Source    M   X   Instruction       Interpretation
02:DF64   8   8   LDA $37           ; Reapply the saved attribute bits if the counter is zero.
02:DF66   8   8   BNE $02:DF6D
02:DF68   8   8   LDA $38
02:DF6A   8   8   TSB $11
02:DF6C   8   8   RTL
```

### 02:DF6D

Active flash maintenance.

```asm
; Source    M   X   Instruction       Interpretation
02:DF6D   8   8   LDA #$0E
02:DF6F   8   8   TRB $11
02:DF71   8   8   LDA $09CC         ; Use bit 1 of the global counter for palette flicker.
02:DF74   8   8   LSR A
02:DF75   8   8   LSR A
02:DF76   8   8   BCC $02:DF7C
02:DF78   8   8   LDA $38
02:DF7A   8   8   TSB $11
02:DF7C   8   8   DEC $37           ; Decrement locally on every visit regardless of that bit.
02:DF7E   8   8   BNE $02:DF89
02:DF80   8   8   LDA $38
02:DF82   8   8   TSB $11
02:DF84   8   8   LDA $1F57
02:DF87   8   8   STA $28           ; On expiry restore the saved receiver before the layer flag is computed.
02:DF89   8   8   RTL
```

### 13:D299

Toggle only while the countdown survives.

```asm
; Source    M   X   Instruction       Interpretation
13:D299   8   8   LDA $37
13:D29B   8   8   BEQ $13:D2A6      ; When the prior count was one take the force-on branch immediately.
13:D29D   8   8   LDA $00C1
13:D2A0   8   8   EOR #$02          ; Toggle only main bit 1. N/Z describe the entire resulting byte.
13:D2A2   8   8   STA $00C1
13:D2A5   8   8   RTS               ; A low holds the new value. Both paths preserve B, X, Y, D, DBR, C, V and widths.
```

### 13:D2A6

No flash left.

```asm
; Source    M   X   Instruction       Interpretation
13:D2A6   8   8   LDA #$02
13:D2A8   8   8   TSB $00C1         ; A low=2. TSB reports Z from the previous masked value and leaves N clear from LDA.
13:D2AB   8   8   RTS
```

### 13:C86F

Idle state warning test.

```asm
; Source    M   X   Instruction       Interpretation
13:C86F   8   8   JSR $CEC4         ; A nonzero result is already accompanied by request 4.
13:C872   8   8   BEQ $13:C87D
13:C874   8   8   LDA #$02
13:C876   8   8   STA $03
13:C878   8   8   LDA #$30
13:C87A   8   8   STA $39           ; Install 48 for the newly selected warning. No decrement on this visit.
13:C87C   8   8   RTS
```

### 13:C87D

Normal idle path.

```asm
; Source    M   X   Instruction       Interpretation
13:C87D   8   8   LDA $7FCD90
13:C881   8   8   BNE $13:C897      ; Any outstanding request freezes +$39.
13:C883   8   8   LDA $7FCD97
13:C887   8   8   BNE $13:C898      ; Flooded idle requests a different child.
13:C889   8   8   DEC $39           ; The first active idle pass inherits two from the HP sequence.
13:C88B   8   8   BNE $13:C897
13:C88D   8   8   LDA #$02
13:C88F   8   8   STA $7FCD90       ; Request 2 when the timer reaches zero.
13:C893   8   8   LDA #$3C
13:C895   8   8   STA $39
13:C897   8   8   RTS
```

### 13:C898

Flooded idle.

```asm
; Source    M   X   Instruction       Interpretation
13:C898   8   8   DEC $39           ; Use request 1 on expiry. Both timer paths reset to 60.
13:C89A   8   8   BNE $13:C8A6
13:C89C   8   8   LDA #$01
13:C89E   8   8   STA $7FCD90
13:C8A2   8   8   LDA #$3C
13:C8A4   8   8   STA $39
13:C8A6   8   8   RTS
```

### 13:CEC4

Priorities for starting a warning.

```asm
; Source    M   X   Instruction       Interpretation
13:CEC4   8   8   LDA $7FCD97
13:CEC8   8   8   BNE $13:CF48      ; A completed flood blocks this decision.
13:CECA   8   8   LDA $7FCD90
13:CECE   8   8   BEQ $13:CEE4
13:CED0   8   8   CMP #$05          ; Requests 5 or 6 are already cancellations.
13:CED2   8   8   BEQ $13:CF48
13:CED4   8   8   CMP #$06
13:CED6   8   8   BEQ $13:CF48
13:CED8   8   8   CMP #$03
13:CEDA   8   8   BNE $13:CEE4
13:CEDC   8   8   LDA #$01
13:CEDE   8   8   STA $7FCD96       ; Request 3 sets the broken latch and forces cancellation 6 before any warning.
13:CEE2   8   8   BRA $13:CF3A
```

### 13:CEE4

Below the X threshold.

```asm
; Source    M   X   Instruction       Interpretation
13:CEE4   8   8   LDA $7FCD96
13:CEE8   8   8   BNE $13:CF31      ; A prior broken latch bypasses the position tests.
13:CEEA   8   8   REP #$20
13:CEEC  16   8   LDA $09DD
13:CEEF  16   8   CMP #$16D0        ; Compare absolute player X to 5840. BPL tests the wrapped subtraction sign. Room-local 208 branches to Y.
13:CEF2  16   8   BPL $13:CF07
13:CEF4  16   8   REP #$10
13:CEF6  16  16   LDA $7FCD92       ; Only the lower X case loads the saved cargo address. There is no local activity test.
13:CEFA  16  16   TAX
13:CEFB  16  16   LDA $0005,X
13:CEFE  16  16   SEP #$10
13:CF00  16   8   CMP #$16C0        ; Cargo X threshold 5824, local 192. The boundary fixtures avoid signed overflow.
13:CF03  16   8   BPL $13:CF11
13:CF05  16   8   BRA $13:CF48
```

### 13:CF07

X at or beyond the threshold.

```asm
; Source    M   X   Instruction       Interpretation
13:CF07  16   8   LDA $09E0
13:CF0A  16   8   CMP #$0680        ; Compare absolute player Y to 1664, local 128. The lower Y branch never reads cargo.
13:CF0D  16   8   BPL $13:CF11
13:CF0F  16   8   BRA $13:CF48
```

### 13:CF11

Positive position or broken-latch route.

```asm
; Source    M   X   Instruction       Interpretation
13:CF11  16   8   SEP #$20
13:CF13   8   8   LDA $7FCD90
13:CF17   8   8   CMP #$01          ; Request 1 becomes 6.
13:CF19   8   8   BEQ $13:CF3A
13:CF1B   8   8   CMP #$06
13:CF1D   8   8   BEQ $13:CF48
13:CF1F   8   8   LDA $7FCD97
13:CF23   8   8   BNE $13:CF31
13:CF25   8   8   LDA $7FCD90
13:CF29   8   8   CMP #$02          ; Request 2 becomes 5.
13:CF2B   8   8   BEQ $13:CF42
13:CF2D   8   8   CMP #$05
13:CF2F   8   8   BEQ $13:CF48
13:CF31   8   8   LDA #$04
13:CF33   8   8   STA $7FCD90       ; Commit warning request 4 and return A low=1.
13:CF37   8   8   LDA #$01
13:CF39   8   8   RTS
```

### 13:CF3A

Tether cancellation.

```asm
; Source    M   X   Instruction       Interpretation
13:CF3A   8   8   LDA #$06          ; Store 6 and return false through the common path.
13:CF3C   8   8   STA $7FCD90
13:CF40   8   8   BRA $13:CF48
```

### 13:CF42

Nozzle cancellation and shared rejection.

```asm
; Source    M   X   Instruction       Interpretation
13:CF42   8   8   LDA #$05
13:CF44   8   8   STA $7FCD90       ; Store 5.
13:CF48   8   8   SEP #$20          ; Entry may still have a 16-bit accumulator on a failed position test. Both widths decode SEP identically.
13:CF4A   8   8   LDA #$00          ; Return A low=0, Z set.
13:CF4C   8   8   RTS
```

### 13:C909

End of descent.

```asm
; Source    M   X   Instruction       Interpretation
13:C909   8   8   LDA $7FCD97       ; A completed flood or an intact nozzle chooses the ordinary 120-count hold.
13:C90D   8   8   BNE $13:C915
13:C90F   8   8   LDA $7FCD96
13:C913   8   8   BNE $13:C922      ; Only a broken nozzle with no completion byte attempts the projectile.
13:C915   8   8   LDA #$06
13:C917   8   8   STA $03
13:C919   8   8   LDA #$78
13:C91B   8   8   STA $39
13:C91D   8   8   RTS
```

### 13:C922

Enter the wait unconditionally.

```asm
; Source    M   X   Instruction       Interpretation
13:C922   8   8   JSR $CE11         ; Try to create family $1B, subtype 4.
13:C925   8   8   LDA #$0A          ; The LDY width hazard of the introduction is absent here. These instructions only depend on accumulator width.
13:C927   8   8   STA $03           ; Select phase $0A even with an exhausted pool and 16-bit indices.
13:C929   8   8   RTS
```

### 13:CE11

Projectile search.

```asm
; Source    M   X   Instruction       Interpretation
13:CE11   8   8   JSL $02D8DE       ; Eight 64-byte records starting at $1318.
13:CE15   8   8   BNE $13:CE4D      ; The exhausted branch skips the local width reset with X=$1518.
```

### 13:CE17

Successful projectile request.

```asm
; Source    M   X   Instruction       Interpretation
13:CE17   8  16   REP #$10
13:CE19   8  16   INC $0000,X
13:CE1C   8  16   LDA #$1B
13:CE1E   8  16   STA $000A,X
13:CE21   8  16   LDA $18
13:CE23   8  16   STA $0018,X
13:CE26   8  16   LDA $16
13:CE28   8  16   STA $0016,X
13:CE2B   8  16   LDA $38
13:CE2D   8  16   INC A
13:CE2E   8  16   INC A
13:CE2F   8  16   ORA #$30
13:CE31   8  16   STA $0011,X       ; Attributes derive from the saved core value plus two, with bits 4 and 5 set.
13:CE34   8  16   LDA #$04
13:CE36   8  16   STA $000B,X       ; Parameter 4 selects flood.
13:CE39   8  16   REP #$20
13:CE3B  16  16   LDA #$16B5
13:CE3E  16  16   STA $0005,X       ; Place at absolute (5813,1684) or local (181,148).
13:CE41  16  16   LDA #$0694
13:CE44  16  16   STA $0008,X
13:CE47  16  16   TDC
13:CE48  16  16   STA $003E,X       ; Publish the owner pointer.
13:CE4B  16  16   SEP #$30
13:CE4D   8   8   RTS               ; M8/X8 on success. The subsequent contact and submission path returns the tested full-pool case to byte indices as well.
```

### 13:C967

Poll the completion byte.

```asm
; Source    M   X   Instruction       Interpretation
13:C967   8   8   LDA $7FCD97
13:C96B   8   8   BEQ $13:C97A      ; No countdown or allocation retry in the unacknowledged branch.
13:C96D   8   8   LDA #$32
13:C96F   8   8   STA $39           ; After acknowledgement set 50, patch the conveyor and enter the ordinary hold.
13:C971   8   8   LDY #$0D
13:C973   8   8   JSR $CF6B
13:C976   8   8   LDA #$06
13:C978   8   8   STA $03
13:C97A   8   8   RTS
```

### 08:D1FD

Projectile pour phase.

```asm
; Source    M   X   Instruction       Interpretation
08:D1FD   8   8   JSR $D42C         ; Visit the vertical scroll helper before each decrement.
08:D200   8   8   LDA #$42
08:D202   8   8   JSL $01802B
08:D206   8   8   DEC $34           ; 96 decrements include the last visit.
08:D208   8   8   BNE $08:D214
08:D20A   8   8   LDA #$11
08:D20C   8   8   JSL $04B967
08:D210   8   8   LDA #$04
08:D212   8   8   STA $03           ; Phase 4 waits for the final animation marker.
08:D214   8   8   RTS
```

### 08:D42C

Flood surface.

```asm
; Source    M   X   Instruction       Interpretation
08:D42C   8   8   REP #$20
08:D42E  16   8   LDA $7FCD9A
08:D432  16   8   CMP #$0150        ; Start at $0138. BPL holds the value at $0150 in the measured range.
08:D435  16   8   BPL $08:D43F
08:D437  16   8   INC A
08:D438  16   8   STA $7FCD9A
08:D43C  16   8   STA $00BF         ; Mirror each of the first 24 increments into BG3 vertical scroll.
08:D43F  16   8   SEP #$20
08:D441   8   8   RTS
```

### 08:D215

Acknowledgement.

```asm
; Source    M   X   Instruction       Interpretation
08:D215   8   8   LDA $0F
08:D217   8   8   BPL $08:D246      ; Wait for bit seven of the animation marker.
08:D219   8   8   LDA #$01
08:D21B   8   8   STA $7FCD97       ; The owner can proceed on its next scheduled visit.
08:D21F   8   8   LDA #$0C
08:D221   8   8   STA $12
08:D223   8   8   REP #$20
08:D225  16   8   LDA $1E5D
08:D228  16   8   CLC
08:D229  16   8   ADC #$0080
08:D22C  16   8   STA $05           ; Reposition to (camera X+128, camera Y+184).
08:D22E  16   8   LDA $1E60
08:D231  16   8   CLC
08:D232  16   8   ADC #$00B8
08:D235  16   8   STA $08
08:D237  16   8   LDA #$D49B
08:D23A  16   8   STA $20
08:D23C  16   8   SEP #$20
08:D23E   8   8   LDA #$02
08:D240   8   8   STA $3B
08:D242   8   8   LDA #$06
08:D244   8   8   STA $03           ; Select stationary state 6.
08:D246   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-actor-5a.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-pool-f8d8-1b.md`
- `docs/parity/native-code/x3/x3-shared-13cfe6.md`
- `XSharp.Bosses.X3/PressDisposer.cs`
- `XSharp.Bosses.X3/PressDisposerShot.cs`
- `XSharp.Bosses.X3/Controllers/PressDisposerControl.cs`
- `XSharp.Tests/PressDisposerTests.cs`

## Open questions

- Regression. test_x3_banks13_3f.py runs two setup visits and 94 fill visits, intercepting the CPU command at $00:84BC. press_waiting_cases then schedules only the core, with synthetic cargo and player coordinates. At (208,127,192) it stays idle with timer 1. At (207,127,192) and (208,128,100) it warns for 48. At (207,128,191) it remains idle. PressDisposerControl.Advance admits the first tuple via the independent cargo OR, decrements its timer during pending work and can issue a warning directly on request 3. Measure reachable child order separately.
- A new hit always starts with bit 1 clear. PressDisposer.BackgroundVisible uses global frame parity while invincible. Compare hits on both frame parities. Neither final rendering nor contact onset is verified.
- For a staged last descent visit and an available projectile, dispatch $00:DC59 before the core. Projectile visits 34, 130 and 163 start pouring, enter finish wait and publish completion. Visits 35..58 increment scroll. The core accepts the signal on visit 163. PressDisposerShot uses the same 96 and 24 thresholds. No other children or interrupts were scheduled.
- With eight occupied projectile headers the same impact enters wait and stays there for 164 further isolated core updates after a vacancy returns. Injecting completion then releases it. PressDisposer.OnThink calls FinishFlood on failed creation. Pool occupancy and recovery by other actors in a live stage remain unverified.

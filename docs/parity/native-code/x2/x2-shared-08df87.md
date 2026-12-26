# X2 — Horizontal camera shake requests and expiration

X2 USA $08:DF87 is a direct long-call service. Its low A byte supplies a horizontal shake countdown. The default path sets X to 3 and Y to 1 before a common writer shared with $08:DF90. Every call replaces the current horizontal parameters, resets phase and sets bit 0 of the global camera flags. Bit 1 and the interleaved vertical state survive. The nine requested sites pass byte arguments, ranging from $10 through $78. All fifteen direct JSL operands found for $08:DF87 and a JML tail are listed. PHP and PLP preserve the incoming status including carry and both width flags, while low A returns 1 and the default path leaves X=3 and Y=1. Callers rely on the memory effect. Camera +$31 expires before the phase test. With the default divider, only even-numbered updates strictly below the duration add 3 to the integer X calculated by that camera pass. A duration of 16 gives seven additions. The other phase and expiration leave X alone. XSharp uses magnitude 2 for the corresponding Morph Moth signals, one pixel below this routine's default.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low RAM | $1E88 | 1 | Camera control byte. Bit 0 enables horizontal shake and bit 1 enables vertical shake. Each writer uses TSB to preserve other bits. | `08:DFA4`, `08:DFC6`, `00:DDE9`, `00:DDF3`, `00:E130`, `00:E161` |
| Low RAM | $1E89 | 1 | Horizontal counter, initialized from the low byte of A. A new request overwrites the old value. | `08:DF93`, `00:E106` |
| Low RAM | $1E8A | 1 | Independent vertical countdown. | `08:DFB5`, `00:E137` |
| Low RAM | $1E8E | 1 | Horizontal divider reload, default 1. | `08:DF99`, `00:E114` |
| Low RAM | $1E90 | 1 | Current horizontal divider, predecremented independently of duration. | `08:DF9C`, `00:E10A`, `00:E116` |
| Low RAM | $1E92 | 1 | Horizontal increment in integer pixels, zero extended. Default 3. | `08:DF96`, `00:E11C` |
| Low RAM | $1E94 | 1 | Horizontal phase, reset on every request. Bit 7 toggles on divider expiry. Set inhibits the addition. | `08:DF9F`, `00:E10E`, `00:E112`, `00:E11A` |
| Camera D=$1E58 | +$01 | 1 | Even camera mode displacement used before the shake flags are consumed. | `00:DDE4`, `00:DDE6` |
| Camera D=$1E58 | +$05 | 2 | Integer foreground X at $1E5D. The horizontal step writes this word, leaving its fractional byte alone. | `00:E126`, `00:E12B`, `00:DE07` |
| Camera D=$1E58 | +$08 | 2 | Integer Y at $1E60, written by the vertical partner. | `00:E157`, `00:E15C`, `00:DE0C` |
| Low RAM | $0000 | 2 | Transient unsigned increment. The high byte is cleared before ADC. Both axes reuse this scratch. | `00:E11E`, `00:E121`, `00:E128`, `00:E14F`, `00:E152`, `00:E159` |
| Low RAM | $00B5 | 2 | Published X scroll word after the camera update. | `00:DE09` |
| Low RAM | $00B7 | 2 | Published Y scroll word after the camera update. | `00:DE0E` |
| Low RAM | $1E8F | 1 | Vertical divider reload. | `08:DFBB`, `00:E145` |
| Low RAM | $1E91 | 1 | Vertical divider counter. | `08:DFBE`, `00:E13B`, `00:E147` |
| Low RAM | $1E93 | 1 | Unsigned step added to camera Y on the enabled phase. | `08:DFB8`, `00:E14D` |
| Low RAM | $1E95 | 1 | Vertical phase. Bit 7 changes on divider expiry. | `08:DFC1`, `00:E13F`, `00:E143` |
| Low RAM | $1F2B | 1 | A nonzero value bypasses this foreground pass. Other call sites can invoke the same camera routine. | `00:CF21`, `00:CF24` |
| Beetron slot | +$2B | 1 | Bit 0 selects the 60-count request. | `07:D390` |
| Cocoon slot | +$2B | 1 | Side bits 0 and 1 request horizontal shake. Independent bit 2 requests vertical shake. | `03:B0B5`, `03:B0B7`, `03:B0CD` |
| Actor $46 | +$34 | 1 | Local sequence timer, distinct from camera +$31 even when both are initialized to $78. | `08:F70A`, `08:F714`, `08:F71A` |
| Actor $51 | +$0B | 1 | Zero enables the optional burst and its additional request. | `05:93EC` |
| Flyer side | +$33 | 1 | Local four-update countdown before the endpoint check. | `15:F69A`, `15:F6A0` |
| Actor $51 | +$34 | 1 | Current command displacement. Reloaded into X after the shake then advanced by three. | `05:9369`, `05:9380` |
| Actor $51 | +$35 | 2 | Little-endian target for the movement comparison preceding the request. | `05:9372`, `05:9377`, `05:9264`, `05:92A3` |
| Actor $4D | +$03 | 1 | One-shot gate for the duration-$40 request. | `29:93E2`, `29:93E6` |
| Flyer body | +$1A | 2 | Signed horizontal speed reversed after the shake call using a fresh word load. | `15:F3A7`, `15:F3AD` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:D3AB` | `87 DF 08` | encoded | `08:DF87` | `07:D3AA` | Beetron requests $3C. |
| `02:DCC1` | `87 DF 08` | encoded | `08:DF87` | `02:DCC0` | Crystal Snail requests $1E. |
| `03:B0BE` | `87 DF 08` | encoded | `08:DF87` | `03:B0BD` | Morph Moth requests $10. |
| `08:F711` | `87 DF 08` | encoded | `08:DF87` | `08:F710` | Actor $46 requests $78. |
| `29:93F9` | `87 DF 08` | encoded | `08:DF87` | `29:93F8` | Actor $4D requests $40. |
| `05:93CE` | `87 DF 08` | encoded | `08:DF87` | `05:93CD` | First actor $51 request of $1E. |
| `05:9446` | `87 DF 08` | encoded | `08:DF87` | `05:9445` | Second actor $51 request of $1E. |
| `15:F39C` | `87 DF 08` | encoded | `08:DF87` | `15:F39B` | Agile Flyer charge requests $1E. |
| `15:F6C9` | `87 DF 08` | encoded | `08:DF87` | `15:F6C8` | Agile Flyer side endpoint requests $1E. |
| `00:DDF1` | `04 E1` | `00` | `00:E104` | `00:DDF0` | Horizontal post-camera step. |
| `00:DDFB` | `35 E1` | `00` | `00:E135` | `00:DDFA` | Vertical post-camera step. |
| `00:DDFE` | `66 E1` | `00` | `00:E166` | `00:DDFD` | Advance limits after both axes. |
| `00:CF27` | `DC DD` | `00` | `00:DDDC` | `00:CF26` | Main-loop camera call. |
| `00:DE14` | `1A DE` | `00` | `00:DE1A` | `00:DDE6` | Offset $00. Initialize camera. |
| `00:DE16` | `41 DE` | `00` | `00:DE41` | `00:DDE6` | Offset $02. Follow. |
| `00:DE18` | `40 DE` | `00` | `00:DE40` | `00:DDE6` | Offset $04. Return immediately. |
| `03:B0D4` | `A9 DF 08` | encoded | `08:DFA9` | `03:B0D3` | Same-call vertical request on landing. |
| `05:926F` | `EC 93` | `05` | `05:93EC` | `05:926E` | Optional burst. |
| `05:9272` | `CB 93` | `05` | `05:93CB` | `05:9271` | Unconditional impact call after the burst. |
| `05:92AE` | `CB 93` | `05` | `05:93CB` | `05:92AD` | Alternate impact path. |
| `02:A285` | `87 DF 08` | encoded | `08:DF87` | `02:A284` | Long jump supplying duration 30. |
| `02:E035` | `87 DF 08` | encoded | `08:DF87` | `02:E034` | Variable duration from local position. |
| `03:ACD3` | `87 DF 08` | encoded | `08:DF87` | `03:ACD2` | Additional horizontal cocoon impact. |
| `03:ACE6` | `A9 DF 08` | encoded | `08:DFA9` | `03:ACE5` | Ground impact on Y. |
| `07:BBC0` | `87 DF 08` | encoded | `08:DF87` | `07:BBBF` | Alternate side collision. |
| `29:AD06` | `87 DF 08` | encoded | `08:DF87` | `29:AD05` | Choose horizontal impulse. |
| `29:AD0E` | `A9 DF 08` | encoded | `08:DFA9` | `29:AD0D` | Choose vertical impulse. |
| `29:B67F` | `87 DF 08` | encoded | `08:DF87` | `29:B67E` | Sixty-update request. |
| `2A:EEB8` | `87 DF 08` | encoded | `08:DF87` | `2A:EEB7` | Thirty-update request. |
| `03:EABB` | `90 DF 08` | encoded | `08:DF90` | `03:EABA` | Custom X magnitude of two and interval of one. |
| `80:FC1A` | `B8 FD` | `80` | `80:FDB8` | `80:D225` | Actor $46. |
| `80:FDB9` | `CE F6 08` | encoded | `08:F6CE` | `80:FDB8` | Actor $46 lifetime. |
| `08:F6D3` | `DB F6` | `08` | `08:F6DB` | `08:F6D0` | Offset $00. Setup. |
| `08:F6D5` | `F5 F6` | `08` | `08:F6F5` | `08:F6D0` | Offset $02. Monitor. |
| `08:F6D7` | `02 F7` | `08` | `08:F702` | `08:F6D0` | Offset $04. Timed sequence. |
| `08:F6D9` | `8C F7` | `08` | `08:F78C` | `08:F6D0` | Offset $06. Final action. |
| `80:FC28` | `DB FD` | `80` | `80:FDDB` | `80:D225` | Actor $4D. |
| `80:FDDC` | `00 93 29` | encoded | `29:9300` | `80:FDDB` | Actor $4D lifetime. |
| `29:9307` | `8E 93` | `29` | `29:938E` | `29:9302` | Active routine. |
| `29:93D8` | `E2 93` | `29` | `29:93E2` | `29:93CD` | Initial movement action. |
| `80:FC30` | `EF FD` | `80` | `80:FDEF` | `80:D225` | Actor $51. |
| `80:FDF0` | `BF 91 05` | encoded | `05:91BF` | `80:FDEF` | Actor $51 lifetime. |
| `05:91C6` | `FC 91` | `05` | `05:91FC` | `05:91C1` | Active action dispatch. |
| `05:921C` | `4F 92` | `05` | `05:924F` | `05:920A` | First movement branch. |
| `05:921E` | `90 92` | `05` | `05:9290` | `05:920A` | Second movement branch. |
| `05:9275` | `69 93` | `05` | `05:9369` | `05:9274` | Advance after the paired request path. |
| `05:92B1` | `69 93` | `05` | `05:9369` | `05:92B0` | Advance after the single request path. |
| `05:936C` | `25 D8` | `06` | `06:D825` | `05:936B` | Action byte and two following target bytes, stride three. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:DF87

Default horizontal request.

```asm
; Source    M   X   Instruction       Interpretation
08:DF87   8   8   PHP               ; Save the caller status before forcing byte operation.
08:DF88   8   8   SEP #$30          ; SEP narrows A and both indexes. With a wide incoming X or Y this clears the upper index bytes.
08:DF8A   8   8   LDX #$03          ; Default X is 3.
08:DF8C   8   8   LDY #$01          ; Default Y is 1.
08:DF8E   8   8   BRA $08:DF93      ; Branch past the alternate entry so only one status byte is pushed.
```

### 08:DF90

Custom horizontal parameters.

```asm
; Source    M   X   Instruction       Interpretation
08:DF90   8   8   PHP               ; This entry saves status itself and uses the supplied low bytes of X and Y.
08:DF91   8   8   SEP #$30
```

### 08:DF93

Common horizontal writer.

```asm
; Source    M   X   Instruction       Interpretation
08:DF93   8   8   STA $1E89         ; Store low A, even while bit 0 is already set. Stores use DBR and low WRAM addresses independently of the actor direct page.
08:DF96   8   8   STX $1E92         ; Store X.
08:DF99   8   8   STY $1E8E         ; Copy Y into both timer fields.
08:DF9C   8   8   STY $1E90
08:DF9F   8   8   STZ $1E94         ; Reset the phase byte.
08:DFA2   8   8   LDA #$01
08:DFA4   8   8   TSB $1E88         ; TSB sets bit 0 without clearing other axes. The zero result is discarded.
08:DFA7   8   8   PLP               ; Restore the saved flags. There is no carry success result.
```

### 08:DFA8

Long return.

```asm
; Source    M   X   Instruction       Interpretation
08:DFA8   8   8   RTL               ; The reviewed callers resume in byte A and X with low A equal to 1. Neither direct page nor data bank changes.
```

### 08:DFA9

Vertical companion.

```asm
; Source    M   X   Instruction       Interpretation
08:DFA9   8   8   PHP
08:DFAA   8   8   SEP #$30
08:DFAC   8   8   LDX #$03          ; This separate entry supplies the same defaults.
08:DFAE   8   8   LDY #$01
08:DFB0   8   8   BRA $08:DFB5
```

### 08:DFB2

Custom vertical parameters.

```asm
; Source    M   X   Instruction       Interpretation
08:DFB2   8   8   PHP               ; Use the caller's X and Y low bytes.
08:DFB3   8   8   SEP #$30
```

### 08:DFB5

Vertical writer.

```asm
; Source    M   X   Instruction       Interpretation
08:DFB5   8   8   STA $1E8A         ; Use the next byte of each horizontal field.
08:DFB8   8   8   STX $1E93
08:DFBB   8   8   STY $1E8F
08:DFBE   8   8   STY $1E91
08:DFC1   8   8   STZ $1E95
08:DFC4   8   8   LDA #$02
08:DFC6   8   8   TSB $1E88         ; Set bit 1 without disturbing an earlier horizontal request.
08:DFC9   8   8   PLP               ; Restore caller status.
```

### 08:DFCA

Vertical return.

```asm
; Source    M   X   Instruction       Interpretation
08:DFCA   8   8   RTL               ; The corresponding low A result is 2.
```

### 00:DDDC

Foreground camera dispatch and publication.

```asm
; Source    M   X   Instruction       Interpretation
00:DDDC   8   8   PHP
00:DDDD   8   8   PHD
00:DDDE   8   8   REP #$20
00:DDE0  16   8   LDA #$1E58
00:DDE3  16   8   TCD               ; D becomes $1E58. The absolute stores made by the request routine now appear at direct-page offsets $30 through $3D.
00:DDE4  16   8   LDX $01
00:DDE6  16   8   JSR ($DE14,X)     ; First call the selected camera mode.
00:DDE9  16   8   LDA $30
00:DDEB  16   8   BIT #$0001        ; Mask horizontal bit 0 in word A. The adjacent countdown byte cannot affect this test.
00:DDEE  16   8   BEQ $00:DDF3
00:DDF0  16   8   JSR $E104         ; Call the horizontal consumer before testing the vertical flag.
00:DDF3  16   8   LDA $30
00:DDF5  16   8   BIT #$0002
00:DDF8  16   8   BEQ $00:DDFD
00:DDFA  16   8   JSR $E135         ; Both axes may run.
00:DDFD  16   8   JSR $E166         ; The limit update follows the shake passes.
00:DE00  16   8   LDX $00
00:DE02  16   8   BEQ $00:DE07
00:DE04  16   8   JSR $B3A9         ; A nonzero camera header can invoke a further service before publication.
00:DE07  16   8   LDA $05
00:DE09  16   8   STA $00B5         ; Publish camera X to $00B5 after these steps.
00:DE0C  16   8   LDA $08
00:DE0E  16   8   STA $00B7
00:DE11  16   8   PLD
00:DE12  16   8   PLP               ; Restore incoming processor status.
```

### 00:DE13

Camera routine return.

```asm
; Source    M   X   Instruction       Interpretation
00:DE13   8   8   RTS               ; Return to the enclosing short-call site.
```

### 00:E104

Horizontal consumer.

```asm
; Source    M   X   Instruction       Interpretation
00:E104  16   8   SEP #$20
00:E106   8   8   DEC $31           ; Predecrement the duration. A result of zero expires before processing phase, interval or X. An initial zero wraps and takes 256 calls to expire.
00:E108   8   8   BEQ $00:E12E
00:E10A   8   8   DEC $38           ; Predecrement the current divider on nonterminal updates only.
00:E10C   8   8   BNE $00:E118
00:E10E   8   8   LDA $3C
00:E110   8   8   EOR #$80          ; Toggle bit 7 when the divider reaches zero.
00:E112   8   8   STA $3C
00:E114   8   8   LDA $36
00:E116   8   8   STA $38           ; Reload from the saved period. A zero period yields a 256-call interval.
00:E118   8   8   LDA $3C
00:E11A   8   8   BMI $00:E132      ; Negative phase skips the addition. For a default request the first camera pass toggles into this phase.
00:E11C   8   8   LDA $3A           ; Read the configured unsigned magnitude.
00:E11E   8   8   STA $0000
00:E121   8   8   STZ $0001         ; Clear the high scratch byte.
00:E124   8   8   REP #$21          ; Force word A and clear carry for the independent sum.
00:E126  16   8   LDA $05
00:E128  16   8   ADC $0000
00:E12B  16   8   STA $05           ; Add to integer camera X without a matching subtraction here.
00:E12D  16   8   RTS
```

### 00:E12E

Horizontal expiration and no-add tail.

```asm
; Source    M   X   Instruction       Interpretation
00:E12E   8   8   LDA #$01
00:E130   8   8   TRB $30           ; TRB clears only bit 0. The phase-skip path enters at $00:E132 with the bit still active.
00:E132   8   8   REP #$20          ; Both short returns leave word A.
00:E134  16   8   RTS
```

### 00:E135

Parallel vertical consumer.

```asm
; Source    M   X   Instruction       Interpretation
00:E135  16   8   SEP #$20
00:E137   8   8   DEC $32           ; Predecrement the independent vertical byte.
00:E139   8   8   BEQ $00:E15F
00:E13B   8   8   DEC $39
00:E13D   8   8   BNE $00:E149
00:E13F   8   8   LDA $3D
00:E141   8   8   EOR #$80          ; Toggle its phase at divider expiry.
00:E143   8   8   STA $3D
00:E145   8   8   LDA $37
00:E147   8   8   STA $39
00:E149   8   8   LDA $3D
00:E14B   8   8   BMI $00:E163
00:E14D   8   8   LDA $3B
00:E14F   8   8   STA $0000
00:E152   8   8   STZ $0001
00:E155   8   8   REP #$21
00:E157  16   8   LDA $08
00:E159  16   8   ADC $0000
00:E15C  16   8   STA $08           ; Add the unsigned step to integer Y only on nonnegative phase.
00:E15E  16   8   RTS
```

### 00:E15F

Vertical expiration.

```asm
; Source    M   X   Instruction       Interpretation
00:E15F   8   8   LDA #$02
00:E161   8   8   TRB $30           ; Clear bit 1, preserving any horizontal request.
00:E163   8   8   REP #$20          ; The negative phase bypasses the clear and returns with word A.
00:E165  16   8   RTS
```

### 00:CF21

Ordinary camera gate.

```asm
; Source    M   X   Instruction       Interpretation
00:CF21   8   8   LDX $1F2B
00:CF24   8   8   BNE $00:CF2F      ; Nonzero $1F2B skips this camera call and thus both decrements here.
00:CF26   8   8   JSR $DDDC         ; Invoke the foreground camera with byte indexes.
00:CF29   8   8   JSR $D228
00:CF2C   8   8   JSR $DEDC
```

### 00:DE40

No-op camera mode.

```asm
; Source    M   X   Instruction       Interpretation
00:DE40  16   8   RTS               ; This mode immediately returns. The independent post-mode shake check still runs.
```

### 07:D38A

Beetron terrain branch.

```asm
; Source    M   X   Instruction       Interpretation
07:D38A   8   8   JSL $08CD5E
07:D38E   8   8   LDA $2B
07:D390   8   8   BIT #$01          ; Bit 0 of +$2B selects impact. Otherwise clamp speed and return.
07:D392   8   8   BNE $07:D3A2
07:D394   8   8   REP #$20
07:D396  16   8   LDA #$0400
07:D399  16   8   CMP $1A
07:D39B  16   8   BCS $07:D39F
07:D39D  16   8   STA $1A
07:D39F  16   8   SEP #$20
07:D3A1   8   8   RTS
```

### 07:D3A2

Beetron impact continuation.

```asm
; Source    M   X   Instruction       Interpretation
07:D3A2   8   8   LDA #$22
07:D3A4   8   8   JSL $00851E
07:D3A8   8   8   LDA #$3C          ; Pass 60.
07:D3AA   8   8   JSL $08DF87
07:D3AE   8   8   LDA #$06          ; Load script 6 immediately after the call.
07:D3B0   8   8   JSL $08C690
07:D3B4   8   8   LDA $2D
07:D3B6   8   8   CMP #$33
07:D3B8   8   8   BEQ $07:D403      ; The comparison with $33 controls the reversal bypass. No result from the shake is tested.
07:D3BA   8   8   REP #$20
07:D3BC  16   8   LDA $1A
07:D3BE  16   8   EOR #$FFFF
07:D3C1  16   8   INC A
07:D3C2  16   8   STA $1A
07:D3C4  16   8   SEP #$20
```

### 02:DCAA

Shell side contact.

```asm
; Source    M   X   Instruction       Interpretation
02:DCAA   8   8   LDA $2B
02:DCAC   8   8   BIT #$03          ; Either horizontal contact bit enters the response.
02:DCAE   8   8   BEQ $02:DCD9
02:DCB0   8   8   LDA #$02
02:DCB2   8   8   STA $02
02:DCB4   8   8   LDA #$73
02:DCB6   8   8   JSL $00851E
02:DCBA   8   8   LDA #$03
02:DCBC   8   8   STA $38
02:DCBE   8   8   LDA #$1E          ; Pass 30.
02:DCC0   8   8   JSL $08DF87
02:DCC4   8   8   REP #$20          ; Restore word A for a direction choice independent of the low-byte return.
02:DCC6  16   8   LDA #$FF00
02:DCC9  16   8   BIT $1A
02:DCCB  16   8   BPL $02:DCD0
02:DCCD  16   8   LDA #$0100
02:DCD0  16   8   STA $1A
02:DCD2  16   8   LDA #$0400
02:DCD5  16   8   STA $1C
02:DCD7  16   8   SEP #$20
02:DCD9   8   8   JSL $00D9E3
02:DCDD   8   8   RTS
```

### 03:B0AD

Cocoon transformation collision.

```asm
; Source    M   X   Instruction       Interpretation
03:B0AD   8   8   JSL $00D919
03:B0B1   8   8   JSL $08CD5E
03:B0B5   8   8   LDA $2B
03:B0B7   8   8   BIT #$03          ; Either horizontal bit requests X shake.
03:B0B9   8   8   BEQ $03:B0CB
03:B0BB   8   8   LDA #$10          ; Pass 16.
03:B0BD   8   8   JSL $08DF87
03:B0C1   8   8   LDA #$22
03:B0C3   8   8   JSL $00851E
03:B0C7   8   8   STZ $1A           ; Clear horizontal speed and then examine the ground bit independently.
03:B0C9   8   8   STZ $1B
03:B0CB   8   8   LDA $2B
03:B0CD   8   8   BIT #$04
03:B0CF   8   8   BEQ $03:B109
03:B0D1   8   8   LDA #$10
03:B0D3   8   8   JSL $08DFA9       ; A simultaneous landing requests 16 on Y too, preserving the horizontal request.
03:B0D7   8   8   LDA #$22
03:B0D9   8   8   JSL $00851E
```

### 08:F702

Actor $46 sequence.

```asm
; Source    M   X   Instruction       Interpretation
08:F702   8   8   LDX $02
08:F704   8   8   BNE $08:F714      ; Only first entry initializes both clocks.
08:F706   8   8   INC $02
08:F708   8   8   LDA #$78
08:F70A   8   8   STA $34           ; Load the local countdown with 120.
08:F70C   8   8   STZ $33
08:F70E   8   8   LDA #$78
08:F710   8   8   JSL $08DF87       ; Also request duration 120 on the global camera.
08:F714   8   8   DEC $34           ; Decrement local +$34 immediately. This is separate from the global camera countdown.
08:F716   8   8   BNE $08:F740
08:F718   8   8   LDA #$02
08:F71A   8   8   STA $34           ; Reload the local countdown with 2 on expiry.
08:F71C   8   8   LDA $33
08:F71E   8   8   JSL $2AA800
08:F722   8   8   INC $33
08:F724   8   8   LDA $33
08:F726   8   8   CMP #$07
08:F728   8   8   BCC $08:F740
08:F72A   8   8   LDA #$06
08:F72C   8   8   STA $01
```

### 29:93E2

Actor $4D phase entry.

```asm
; Source    M   X   Instruction       Interpretation
29:93E2   8   8   LDX $03
29:93E4   8   8   BNE $29:9402      ; A nonzero +$03 skips setup.
29:93E6   8   8   INC $03
29:93E8   8   8   REP #$20
29:93EA  16   8   LDA #$0200
29:93ED  16   8   STA $1C
29:93EF  16   8   LDA #$2C00
29:93F2  16   8   STA $29
29:93F4  16   8   SEP #$20          ; Restore byte A before passing 64.
29:93F6   8   8   LDA #$40
29:93F8   8   8   JSL $08DF87
29:93FC   8   8   LDA #$00          ; Load script zero. The subsequent threshold test uses another service's result.
29:93FE   8   8   JSL $08C690
29:9402   8   8   JSL $08CB5C
29:9406   8   8   CMP #$33
29:9408   8   8   BCS $29:9410
29:940A   8   8   LDA #$02
29:940C   8   8   STA $02
29:940E   8   8   STZ $03
```

### 05:9262

Actor $51 compound impact.

```asm
; Source    M   X   Instruction       Interpretation
05:9262   8   8   REP #$20
05:9264  16   8   LDA $35
05:9266  16   8   CMP $05
05:9268  16   8   BCC $05:9277
05:926A  16   8   STA $05
05:926C  16   8   SEP #$20
05:926E   8   8   JSR $93EC         ; Invoke the optional burst before the generic request.
05:9271   8   8   JSR $93CB         ; This request runs even when the burst path already called the horizontal service.
05:9274   8   8   JMP $9369
```

### 05:92A1

Second impact path.

```asm
; Source    M   X   Instruction       Interpretation
05:92A1   8   8   REP #$20
05:92A3  16   8   LDA $35
05:92A5  16   8   CMP $05
05:92A7  16   8   BCS $05:92B3
05:92A9  16   8   STA $05
05:92AB  16   8   SEP #$20
05:92AD   8   8   JSR $93CB         ; Call the same generic request without the burst.
05:92B0   8   8   JMP $9369
```

### 05:93CB

Generic request from actor $51.

```asm
; Source    M   X   Instruction       Interpretation
05:93CB   8   8   LDA #$1E          ; Pass 30.
05:93CD   8   8   JSL $08DF87
05:93D1   8   8   RTS               ; Return with the restored status from the call. Both callers jump directly to their local continuation.
```

### 05:93EB

Skipped burst return.

```asm
; Source    M   X   Instruction       Interpretation
05:93EB   8   8   RTS               ; A nonzero parameter at $05:93EC returns here.
```

### 05:93EC

Optional burst from actor $51.

```asm
; Source    M   X   Instruction       Interpretation
05:93EC   8   8   LDA $0B
05:93EE   8   8   BNE $05:93EB      ; A nonzero parameter skips this second request.
05:93F0   8   8   LDA #$08
05:93F2   8   8   JSL $2AA800
05:93F6   8   8   REP #$10
05:93F8   8  16   LDX #$0628
05:93FB   8  16   STX $0000
05:93FE   8  16   LDX #$0518
05:9401   8  16   STX $0002
05:9404   8  16   LDY #$0008        ; Start the descending loop at eight with word indexes.
05:9407   8  16   JSL $00DA97
05:940B   8  16   BNE $05:943B      ; Allocation failure branches directly to the request tail.
05:940D   8  16   INC $0000,X
05:9410   8  16   LDA #$37
05:9412   8  16   STA $000A,X
05:9415   8  16   JSL $08CB42
05:9419   8  16   AND #$03
05:941B   8  16   CLC
05:941C   8  16   ADC #$05
05:941E   8  16   ORA #$80
05:9420   8  16   STA $000B,X
05:9423   8  16   LDA #$30
05:9425   8  16   STA $0011,X
05:9428   8  16   REP #$20
05:942A  16  16   LDA $0000
05:942D  16  16   STA $0005,X
05:9430  16  16   LDA $0002
05:9433  16  16   STA $0008,X
05:9436  16  16   SEP #$20
05:9438   8  16   DEY               ; On success, decrement Y and loop through zero.
05:9439   8  16   BPL $05:9407
```

### 05:943B

Burst request tail.

```asm
; Source    M   X   Instruction       Interpretation
05:943B   8  16   SEP #$10          ; Restore byte indexes before the service calls.
05:943D   8   8   LDA #$2C
05:943F   8   8   JSL $00851E
05:9443   8   8   LDA #$1E          ; Pass 30 regardless of allocation success.
05:9445   8   8   JSL $08DF87
05:9449   8   8   RTS               ; Return through the caller at $05:9271, which can restart the same counter before any camera update.
```

### 15:F38F

Agile Flyer wall impact.

```asm
; Source    M   X   Instruction       Interpretation
15:F38F   8   8   JSL $08CD5E
15:F393   8   8   LDA $2B
15:F395   8   8   BIT #$03          ; Either side bit can request horizontal shake.
15:F397   8   8   BEQ $15:F3B9
15:F399   8   8   LDA #$1E          ; Pass 30.
15:F39B   8   8   JSL $08DF87
15:F39F   8   8   LDA #$22          ; Replace low A immediately.
15:F3A1   8   8   JSL $00851E
15:F3A5   8   8   REP #$20
15:F3A7  16   8   LDA $1A
15:F3A9  16   8   EOR #$FFFF
15:F3AC  16   8   INC A
15:F3AD  16   8   STA $1A           ; Reverse word velocity after the call.
15:F3AF  16   8   SEP #$20
15:F3B1   8   8   LDA #$20
15:F3B3   8   8   STA $1F
15:F3B5   8   8   LDA #$06
15:F3B7   8   8   STA $03
15:F3B9   8   8   RTS
```

### 15:F696

Agile Flyer endpoint test.

```asm
; Source    M   X   Instruction       Interpretation
15:F696   8   8   JSL $00D9AF
15:F69A   8   8   DEC $33
15:F69C   8   8   BNE $15:F6E3      ; Only the four-update boundary compares X.
15:F69E   8   8   LDA #$04
15:F6A0   8   8   STA $33
15:F6A2   8   8   REP #$20
15:F6A4  16   8   LDA #$0C18
15:F6A7  16   8   LDX $0B
15:F6A9  16   8   CPX #$02
15:F6AB  16   8   BEQ $15:F6B0
15:F6AD  16   8   LDA #$0CE8
15:F6B0  16   8   CMP $05
15:F6B2  16   8   SEP #$20
15:F6B4   8   8   BEQ $15:F6BF      ; Exact equality enters the endpoint response.
15:F6B6   8   8   INC $35
15:F6B8   8   8   LDA $35
15:F6BA   8   8   JSL $08C690
15:F6BE   8   8   RTS
```

### 15:F6BF

Endpoint preparation.

```asm
; Source    M   X   Instruction       Interpretation
15:F6BF   8   8   LDA #$00
15:F6C1   8   8   JSR $F830         ; Attempt a projectile allocation first. This helper returns with word X.
```

### 15:F6C4

Endpoint response.

```asm
; Source    M   X   Instruction       Interpretation
15:F6C4   8  16   SEP #$10          ; Restore byte indexes before passing 30.
15:F6C6   8   8   LDA #$1E
15:F6C8   8   8   JSL $08DF87
15:F6CC   8   8   LDA #$22
15:F6CE   8   8   JSL $00851E       ; Issue the next command unconditionally.
15:F6D2   8   8   STZ $02
15:F6D4   8   8   LDA #$04
15:F6D6   8   8   LDX $0B
15:F6D8   8   8   CPX #$02          ; The later role test chooses the command byte.
15:F6DA   8   8   BEQ $15:F6E0
15:F6DC   8   8   STA $1F54
15:F6DF   8   8   RTS
```

### 15:F6E0

Left side completion.

```asm
; Source    M   X   Instruction       Interpretation
15:F6E0   8   8   STA $1F53         ; Store the same new command for the other side.
15:F6E3   8   8   RTS
```

### 02:A280

Long tail entry.

```asm
; Source    M   X   Instruction       Interpretation
02:A280   8   8   LDA #$1E
02:A282   8   8   STA $35           ; Save local duration 30 before the tail jump.
02:A284   8   8   JML $08DF87       ; The caller supplies the long return frame. There is no extra JSL here.
```

### 02:E01A

Position-derived duration.

```asm
; Source    M   X   Instruction       Interpretation
02:E01A   8   8   REP #$20
02:E01C  16   8   STZ $1A
02:E01E  16   8   LDA #$FF00
02:E021  16   8   STA $1C
02:E023  16   8   LDA #$06B0        ; Compute $06B0 minus the actor Y, add $60, then retain its low byte.
02:E026  16   8   SEC
02:E027  16   8   SBC $08
02:E029  16   8   CLC
02:E02A  16   8   ADC #$0060
02:E02D  16   8   AND #$00FF
02:E030  16   8   SEP #$20
02:E032   8   8   STA $2D           ; Save the argument locally before the call.
02:E034   8   8   JSL $08DF87
02:E038   8   8   LDA #$04          ; The immediate 4 replaces the low-byte result.
02:E03A   8   8   STA $02
02:E03C   8   8   RTS
```

### 03:ACC2

Another dual-axis collision branch.

```asm
; Source    M   X   Instruction       Interpretation
03:ACC2   8   8   JSL $08CD5E
03:ACC6   8   8   LDA $2B
03:ACC8   8   8   BIT #$03
03:ACCA   8   8   BEQ $03:ACDC
03:ACCC   8   8   STZ $1A
03:ACCE   8   8   STZ $1B
03:ACD0   8   8   LDA #$10
03:ACD2   8   8   JSL $08DF87       ; Side contact requests 16 on X.
03:ACD6   8   8   LDA #$22
03:ACD8   8   8   JSL $00851E
03:ACDC   8   8   LDA $2B
03:ACDE   8   8   BIT #$04          ; Test the ground bit again for Y.
03:ACE0   8   8   BNE $03:ACE3
03:ACE2   8   8   RTS
```

### 03:ACE3

Ground response.

```asm
; Source    M   X   Instruction       Interpretation
03:ACE3   8   8   LDA #$10
03:ACE5   8   8   JSL $08DFA9       ; The Y request can follow the X request without replacing it.
03:ACE9   8   8   LDA #$22
03:ACEB   8   8   JSL $00851E
03:ACEF   8   8   LDA #$02
03:ACF1   8   8   STA $02
03:ACF3   8   8   STZ $03
03:ACF5   8   8   RTS
```

### 07:BBAF

Additional horizontal impact.

```asm
; Source    M   X   Instruction       Interpretation
07:BBAF   8   8   LDA $2B
07:BBB1   8   8   BIT #$03          ; Either horizontal bit requests the response.
07:BBB3   8   8   BEQ $07:BBD8
07:BBB5   8   8   LDA #$08
07:BBB7   8   8   STA $03
07:BBB9   8   8   LDA #$02
07:BBBB   8   8   TSB $3A
07:BBBD   8   8   LDA #$1E
07:BBBF   8   8   JSL $08DF87       ; Pass 30 before switching back to word arithmetic.
07:BBC3   8   8   REP #$20
07:BBC5  16   8   LDA #$FF00
07:BBC8  16   8   BIT $1A
07:BBCA  16   8   BPL $07:BBCF
07:BBCC  16   8   LDA #$0100
07:BBCF  16   8   STA $1A
07:BBD1  16   8   LDA #$0400
07:BBD4  16   8   STA $1C
07:BBD6  16   8   SEP #$20
07:BBD8   8   8   JSL $00D9E3
07:BBDC   8   8   RTS
```

### 29:AD03

Horizontal branch of axis choice.

```asm
; Source    M   X   Instruction       Interpretation
29:AD03   8   8   LDA #$1E
29:AD05   8   8   JSL $08DF87       ; Request 30.
29:AD09   8   8   BRA $29:AD11      ; Skip the corresponding Y call.
```

### 29:AD0B

Vertical branch of axis choice.

```asm
; Source    M   X   Instruction       Interpretation
29:AD0B   8   8   LDA #$1E
29:AD0D   8   8   JSL $08DFA9       ; Same duration on the other axis.
```

### 29:B674

Additional impact.

```asm
; Source    M   X   Instruction       Interpretation
29:B674   8   8   JSL $29B754
29:B678   8   8   LDA $33
29:B67A   8   8   BNE $29:B696      ; A nonzero local byte bypasses the request.
29:B67C   8   8   LDA #$3C
29:B67E   8   8   JSL $08DF87       ; Pass 60 then replace A with a local flag mask.
29:B682   8   8   LDA #$30
29:B684   8   8   TSB $11
29:B686   8   8   LDA #$10
29:B688   8   8   STA $1F
29:B68A   8   8   STA $1E
29:B68C   8   8   LDA #$73
29:B68E   8   8   JSL $00851E
29:B692   8   8   LDA #$04
29:B694   8   8   STA $03
29:B696   8   8   RTS
```

### 2A:EEA7

Conditional request with explicit result.

```asm
; Source    M   X   Instruction       Interpretation
2A:EEA7   8   8   LDA $0A36
2A:EEAA   8   8   BEQ $2A:EEBD      ; Zero skips the request.
2A:EEAC   8   8   LDA #$02
2A:EEAE   8   8   STA $09FE
2A:EEB1   8   8   JSL $08DBE4
2A:EEB5   8   8   LDA #$1E
2A:EEB7   8   8   JSL $08DF87       ; Request 30.
2A:EEBB   8   8   LDA #$01          ; The caller itself returns 1 on this path.
2A:EEBD   8   8   RTS
```

### 03:EA9C

Concrete alternate horizontal caller.

```asm
; Source    M   X   Instruction       Interpretation
03:EA9C  16   8   LDA $09DD
03:EA9F  16   8   CMP #$0F00        ; Require player X below $0F00.
03:EAA2  16   8   SEP #$20
03:EAA4   8   8   BCS $03:EABE
03:EAA6   8   8   LDA $09CC
03:EAA9   8   8   AND #$3F          ; Test global frame phase modulo 64.
03:EAAB   8   8   BNE $03:EABE
03:EAAD   8   8   JSL $08CB42
03:EAB1   8   8   AND #$1F
03:EAB3   8   8   CLC
03:EAB4   8   8   ADC #$20          ; Duration 32 through 63 from the low five draw bits plus 32.
03:EAB6   8   8   LDX #$02          ; Pass X=2 and Y=1 to the custom entry, unlike the ordinary X=3 setup.
03:EAB8   8   8   LDY #$01
03:EABA   8   8   JSL $08DF90       ; Call the parameterized writer and return.
03:EABE   8   8   RTL
```

### 80:D221

Resolve the actor IDs for additional direct callers.

```asm
; Source    M   X   Instruction       Interpretation
80:D221   8   8   LDA $0A
80:D223   8   8   ASL A
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; Byte X equals twice the type 3 ID. This program-bank table selects the actor, not the shake action.
```

### 80:FDB8

Actor $46 wrapper.

```asm
; Source    M   X   Instruction       Interpretation
80:FDB8   8   8   JSL $08F6CE       ; Long call to the local lifetime dispatcher.
80:FDBC   8   8   RTS
```

### 08:F6CE

Actor $46 lifetime.

```asm
; Source    M   X   Instruction       Interpretation
08:F6CE   8   8   LDX $01
08:F6D0   8   8   JMP ($F6D3,X)     ; Lifetime 4 selects the timed sequence.
```

### 08:F6F5

Actor $46 transition.

```asm
; Source    M   X   Instruction       Interpretation
08:F6F5   8   8   JSL $08D79A
08:F6F9   8   8   BEQ $08:F701      ; A zero result returns directly.
08:F6FB   8   8   LDA #$04
08:F6FD   8   8   STA $01           ; Otherwise set lifetime 4 and clear the one-shot gate.
08:F6FF   8   8   STZ $02
08:F701   8   8   RTL
```

### 80:FDDB

Actor $4D wrapper.

```asm
; Source    M   X   Instruction       Interpretation
80:FDDB   8   8   JSL $299300       ; Enter the independent bank-$29 controller.
80:FDDF   8   8   RTS
```

### 29:9300

Actor $4D lifetime.

```asm
; Source    M   X   Instruction       Interpretation
29:9300   8   8   LDX $01
29:9302   8   8   JMP ($9305,X)     ; Indexed lifetime word at offset 2 enters the active routine.
```

### 29:93C9

Actor $4D action selection.

```asm
; Source    M   X   Instruction       Interpretation
29:93C9  16   8   SEP #$20
29:93CB   8   8   LDX $02
29:93CD   8   8   JSR ($93D8,X)     ; The first local action selects the caller at $29:93E2.
29:93D0   8   8   JSL $08C9B8
29:93D4   8   8   JML $00D834
```

### 80:FDEF

Actor $51 wrapper.

```asm
; Source    M   X   Instruction       Interpretation
80:FDEF   8   8   JSL $0591BF       ; Enter bank $05.
80:FDF3   8   8   RTS
```

### 05:91BF

Actor $51 lifetime.

```asm
; Source    M   X   Instruction       Interpretation
05:91BF   8   8   LDX $01
05:91C1   8   8   JMP ($91C4,X)     ; Offset 2 enters the action dispatcher.
```

### 05:91FC

Actor $51 action table.

```asm
; Source    M   X   Instruction       Interpretation
05:91FC   8   8   LDA #$80
05:91FE   8   8   STA $2C
05:9200   8   8   JSL $08CC7F
05:9204   8   8   JSL $08D651
05:9208   8   8   LDX $02
05:920A   8   8   JSR ($921A,X)     ; The two movement actions at offsets 2 and 4 can reach the request helper.
05:920D   8   8   LDA $2C
05:920F   8   8   LSR A
05:9210   8   8   BCC $05:9216
05:9212   8   8   JSL $08CD2E
05:9216   8   8   JML $00D834
```

### 05:9369

Next actor $51 command.

```asm
; Source    M   X   Instruction       Interpretation
05:9369   8   8   LDX $34           ; Reload X from local state, discarding X=3 from the request.
05:936B   8   8   LDA $D825,X       ; Read the next state and a target word from a three-byte row.
05:936E   8   8   STA $02
05:9370   8   8   STZ $03
05:9372   8   8   LDA $D826,X
05:9375   8   8   STA $35
05:9377   8   8   LDA $D827,X
05:937A   8   8   STA $36
05:937C   8   8   TXA
05:937D   8   8   CLC
05:937E   8   8   ADC #$03          ; Advance the byte offset by three.
05:9380   8   8   STA $34
05:9382   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-camera-scroll.md`
- `docs/parity/native-code/x2/x2-actor-beetron.md`
- `docs/parity/native-code/x2/x2-crystal-snail.md`
- `docs/parity/native-code/x2/x2-morph-moth.md`
- `XSharp.Bosses.X2/OverdriveRocket.cs`
- `XSharpShared/Engine/Levels/SteppedShakeControl.cs`
- `XSharp.Bosses.X2/MorphMoth.cs`
- `XSharp.Bosses.X2/Controllers/MorphMothControl.cs`
- `XSharp.Bosses.X2/CrystalSnailShell.cs`
- `XSharp/Engine/NativeX1Terrain.cs`
- `XSharp.Tests/CameraShakeSourceTests.cs`
- `XSharp.Tests/NativeLevelAnimationTests.cs`
- `docs/parity/native-code/x2/x2-gator-scroll.md`
- `docs/parity/native-level-animation/gator-presentation.csv`

## Open questions

- Static instruction and data-flow review. Counts are eligible camera updates. No measurement of rendered frames, scheduling interruptions or overlapping events was performed.
- The local MorphMothControl emits 16 for the two collision requests. MorphMoth.cs gives both clocks strength 2, while the ordinary native X and Y entries use 3. CrystalSnailShell.cs supplies 30, 3 and 1, matching the shell arguments. Confirm actual world offsets separately because event and camera update order can change the first sampled phase.
- SteppedShakeControl treats zero duration as inactive and rejects a zero period. The native byte counters wrap to 255 on the first decrement from zero. This is an input boundary, with no observed zero argument assumed.
- RefreshEntityCameraShake adds offsets from independent sources. The native routine rewrites one global record per axis, so a later request on the same axis replaces the earlier duration and phase. Cross-entity simultaneous triggering and camera-mode correction require a separate trace.
- As a timing cross-check, applying the divider and expiry rules to 1,058 retained Gator rows reproduced the duration and active phase for all 16 requests. This trace exercises the $08:DF90 custom entry with magnitude 2. It contains no lagged samples and provides no direct rendering evidence for the default magnitude of 3.

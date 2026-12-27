# X1 — Scaled integer distance and the different timers derived from it

Static X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. Both assigned calls enter with 16-bit A and byte X/Y. With D temporarily zero, $80:CEB0 consumes four integer coordinate words and returns the distance in $0000. It restores D and P including carry, clobbers A and returns X zero. A paired right shift precedes two unsigned byte squares. The search advances at least one candidate, continues only while strictly below the wrapped sum, subtracts one from the length and undoes the scaling. Rangda uses two half-distance words. Actor $6B takes the low byte of a quarter-distance. A target scan compares the full word while Sting Chameleon increments only its low byte.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Scratch with D zero | $0000 | 2 | Input X0, then the normalized major magnitude, trial length and final distance. Always reload here after return. | `80:CEB8`, `80:CEEE`, `80:CF27`, `80:CF2D`, `80:CF39`, `88:AF12`, `88:E657` |
| Scratch with D zero | $0002 | 2 | Input Y0 then the normalized minor magnitude. | `80:CEC7`, `80:CED2`, `80:CEE8`, `80:CF09` |
| Scratch with D zero | $0004 | 2 | Input X1, horizontal magnitude and finally the unsigned major square. | `80:CEBB`, `80:CEC5`, `80:CF05` |
| Scratch with D zero | $0006 | 2 | Input Y1 then wrapped sum of the two squares. For (250,250) the sum becomes 59464 and the first trial already stops, returning 250. | `80:CECA`, `80:CF1D`, `80:CF29` |
| Scratch with D zero | $0008 | 2 | Common right-shift count restored into X for final rescaling. | `80:CEF0`, `80:CF2F` |
| CPU I/O | $4202 | 2 | Unsigned byte multiplier inputs. Writing the second factor starts each product. | `80:CEF6`, `80:CEF9`, `80:CF0B`, `80:CF0E` |
| CPU I/O | $4216 | 2 | Product word read after the two delay sequences. | `80:CF02`, `80:CF17` |
| Player | $0BAD | 2 | Integer X supplied to both assigned calls. | `88:AF02`, `88:E639` |
| Player | $0BB0 | 2 | Integer Y supplied to both assigned calls. | `88:AF08`, `88:E641` |
| Rangda eye at caller D | +$03 | 1 | Chase step. Offsets two, four and eight sample, move out and move back. | `88:AEAD`, `88:AEDF`, `88:AF3C` |
| Rangda eye at caller D | +$1A | 4 | Horizontal and upward velocity words, reversed together after the wait. | `88:AEF1`, `88:AEF6`, `88:B15A`, `88:B162` |
| Rangda eye at caller D | +$34 | 2 | Half-distance, consumed after outbound motion. | `88:AF16`, `88:AF27` |
| Rangda eye at caller D | +$36 | 2 | Separate half-distance word, consumed before return motion. | `88:AF18`, `88:AF44` |
| Rangda eye at caller D | +$38 | 1 | Wait initialized to sixty. | `88:AF33`, `88:AF36` |
| Actor $6B at caller D | +$01 | 1 | Lifecycle offset. Two and four alias the orbit handler. Six uses the sampled distance. | `88:E53F`, `88:E5C9`, `88:E6FC` |
| Actor $6B at caller D | +$02 | 1 | Action step. Four is outbound, six waits and eight returns by position. | `88:E5F8`, `88:E622`, `88:E66D`, `88:E67C` |
| Actor $6B at caller D | +$0B | 1 | Side flag selects the horizontal center and direction of rotation. | `88:CAB6`, `88:CAC9`, `88:E59F` |
| Actor $6B at caller D | +$1A | 4 | Velocity words doubled on departure and replaced by an undoubled heading every return step. | `88:E631`, `88:E637`, `88:E69E`, `88:E6A3` |
| Actor $6B at caller D | +$35 | 2 | Saved horizontal center for the orbit, independent of the player sample. | `88:E569`, `88:E85D` |
| Actor $6B at caller D | +$37 | 1 | Five-bit orbit phase. | `88:E574`, `88:E5AB`, `88:E841` |
| Actor $6B at caller D | +$38 | 1 | Low quarter-distance byte, then a countdown of sixty. | `88:E65E`, `88:E667`, `88:E671`, `88:E676` |
| Actor $6B at caller D | +$39 | 4 | Target X and Y snapshot. The return instead recomputes the orbit point. | `88:E63C`, `88:E644` |
| Shared WRAM | $1F40 | 2 | Side request bytes for the paired actors. Completion clears only the selected side. | `88:E5C2`, `88:E5D0`, `88:E70A`, `88:E710` |
| Target scan caller D | +$39 | 2 | Best unsigned distance so far. Equal distances keep the earlier pointer at +$0C. | `83:904C`, `83:908F`, `83:9093`, `83:9095` |
| Sting Chameleon at caller D | +$34 | 1 | Low byte of distance plus one, modulo 256. | `88:89D0`, `88:89D4` |
| ROM bank $86 | $EE37 | 128 | 32 velocity pairs used by Chameleon and the paired actor. | `88:89C0`, `88:E62D`, `88:E69B` |
| ROM bank $86 | $EEB7 | 128 | Four-byte velocity pairs used for the eye and the orbit calculation. | `88:AEEE`, `88:AEF3`, `88:E848`, `88:E862` |
| Direct page, adjacent routine | $00 | 2 | The returned n satisfies n(n−1) ≤ u < n(n+1). Its range is 1 through 256. The caller must allow a two-byte clobber at its own D. The main distance routine above uses a different contract. | `80:CF40`, `80:CF43`, `80:CF47`, `80:CF4B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `88:AF0F` | `B0 CE 80` | encoded | `80:CEB0` | `88:AF0E` | Rangda eye chase, M16/X8. |
| `88:E654` | `B0 CE 80` | encoded | `80:CEB0` | `88:E653` | Actor $6B outbound timer, M16/X8. |
| `83:9088` | `B0 CE 80` | encoded | `80:CEB0` | `83:9087` | Nearest eligible target comparison, M16/X16. |
| `88:89CB` | `B0 CE 80` | encoded | `80:CEB0` | `88:89CA` | Sting Chameleon travel timer, M16/X8. |
| `88:AEB2` | `BE AE` | `88` | `88:AEBE` | `88:AEAF` | Eye chase offset 00. Begin opening. |
| `88:AEB4` | `D9 AE` | `88` | `88:AED9` | `88:AEAF` | Eye chase offset 02. Wait for opening and sample the player. |
| `88:AEB6` | `21 AF` | `88` | `88:AF21` | `88:AEAF` | Eye chase offset 04. Integrate outbound. |
| `88:AEB8` | `36 AF` | `88` | `88:AF36` | `88:AEAF` | Eye chase offset 06. Wait and reverse. |
| `88:AEBA` | `42 AF` | `88` | `88:AF42` | `88:AEAF` | Eye chase offset 08. Count down the return. |
| `88:AEBC` | `61 AF` | `88` | `88:AF61` | `88:AEAF` | Eye chase offset 0A. Finish closing. |
| `88:AEE6` | `7C A0 84` | encoded | `84:A07C` | `88:AEE5` | Eye heading toward the player. |
| `88:AF22` | `0A 82 82` | encoded | `82:820A` | `88:AF21` | Outbound translation. |
| `88:AF3F` | `52 B1` | `88` | `88:B152` | `88:AF3E` | Reverse both velocities. |
| `88:AF53` | `67 B1` | `88` | `88:B167` | `88:AF52` | Reset integer position. |
| `88:AF5D` | `0A 82 82` | encoded | `82:820A` | `88:AF5C` | Return translation. |
| `80:F9AF` | `9D FB` | `80` | `80:FB9D` | `80:D55A` | Rangda eye $5E. |
| `80:FB9E` | `0B AE 88` | encoded | `88:AE0B` | `80:FB9D` | Rangda eye $5E. |
| `80:F9C9` | `DE FB` | `80` | `80:FBDE` | `80:D55A` | Paired actor $6B. |
| `80:FBDF` | `3F E5 88` | encoded | `88:E53F` | `80:FBDE` | Paired actor $6B. |
| `88:AE12` | `3D AE` | `88` | `88:AE3D` | `88:AE0D` | Active eye phase. |
| `88:AE8D` | `AD AE` | `88` | `88:AEAD` | `88:AE43` | Chase command at byte offset four. |
| `88:AED7` | `C8 B1` | `88` | `88:B1C8` | `88:AED6` | Publish the eye status during opening. |
| `88:CAA9` | `21 83 82` | encoded | `82:8321` | `88:CAA8` | First attempt to claim a $6B actor slot. |
| `88:CABA` | `21 83 82` | encoded | `82:8321` | `88:CAB9` | Second side of the pair. |
| `88:E544` | `50 E5` | `88` | `88:E550` | `88:E541` | Actor $6B phase offset 00. Setup. |
| `88:E546` | `98 E5` | `88` | `88:E598` | `88:E541` | Actor $6B phase offset 02. Orbit. |
| `88:E548` | `98 E5` | `88` | `88:E598` | `88:E541` | Actor $6B phase offset 04. Same orbit routine. |
| `88:E54A` | `F8 E5` | `88` | `88:E5F8` | `88:E541` | Actor $6B phase offset 06. Outbound action. |
| `88:E54C` | `16 E7` | `88` | `88:E716` | `88:E541` | Actor $6B phase offset 08. Alternate action. |
| `88:E54E` | `74 E7` | `88` | `88:E774` | `88:E541` | Actor $6B phase offset 0A. Shared flag transition. |
| `88:E5FD` | `0B E6` | `88` | `88:E60B` | `88:E5FA` | Actor $6B action offset 00. Start. |
| `88:E5FF` | `18 E6` | `88` | `88:E618` | `88:E5FA` | Actor $6B action offset 02. Sample the player. |
| `88:E601` | `63 E6` | `88` | `88:E663` | `88:E5FA` | Actor $6B action offset 04. Move outbound. |
| `88:E603` | `76 E6` | `88` | `88:E676` | `88:E5FA` | Actor $6B action offset 06. Pause. |
| `88:E605` | `81 E6` | `88` | `88:E681` | `88:E5FA` | Actor $6B action offset 08. Home toward the orbit point. |
| `88:E607` | `DA E6` | `88` | `88:E6DA` | `88:E5FA` | Actor $6B action offset 0A. Wait for the next marker. |
| `88:E609` | `F2 E6` | `88` | `88:E6F2` | `88:E5FA` | Actor $6B action offset 0C. Rejoin orbit. |
| `88:E5AE` | `41 E8` | `88` | `88:E841` | `88:E5AD` | Orbit coordinates. |
| `88:E625` | `7C A0 84` | encoded | `84:A07C` | `88:E624` | Player-facing heading. |
| `88:E664` | `0A 82 82` | encoded | `82:820A` | `88:E663` | Outbound movement. |
| `88:E682` | `41 E8` | `88` | `88:E841` | `88:E681` | Return target. |
| `88:E693` | `97 A0 84` | encoded | `84:A097` | `88:E692` | Heading to the current orbit point. |
| `88:E6A6` | `0A 82 82` | encoded | `82:820A` | `88:E6A5` | Return movement. |
| `88:E6ED` | `80 E8` | `88` | `88:E880` | `88:E6EC` | Post-return projectile attempt. |
| `88:E881` | `58 83 82` | encoded | `82:8358` | `88:E880` | Find a free projectile record. |
| `88:89B7` | `97 A0 84` | encoded | `84:A097` | `88:89B6` | Heading between the preloaded coordinates. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:CEB0

Save caller state, compute the two magnitudes and scale the larger into a byte.

```asm
; Source    M   X   Instruction       Interpretation
80:CEB0  16   8   PHP               ; Save all status flags before changing widths. The eventual PLP restores the incoming carry.
80:CEB1  16   8   PHD               ; Save the actor direct page. The four coordinates are absolute low-memory words.
80:CEB2  16   8   REP #$30
80:CEB4  16  16   LDA #$0000
80:CEB7  16  16   TCD               ; D is now zero. Scratch $00 through $09 may be overwritten.
80:CEB8  16  16   LDA $00
80:CEBA  16  16   SEC
80:CEBB  16  16   SBC $04           ; Compute X0 minus X1 modulo 65536.
80:CEBD  16  16   BPL $80:CEC3      ; A negative word takes the complement-plus-one path. $8000 remains $8000.
80:CEBF  16  16   EOR #$FFFF
80:CEC2  16  16   INC A
80:CEC3  16  16   STA $00
80:CEC5  16  16   STA $04           ; Keep a second copy of the horizontal magnitude for ordering.
80:CEC7  16  16   LDA $02
80:CEC9  16  16   SEC
80:CECA  16  16   SBC $06           ; Compute Y0 minus Y1 independently, with a fresh SEC.
80:CECC  16  16   BPL $80:CED2
80:CECE  16  16   EOR #$FFFF
80:CED1  16  16   INC A
80:CED2  16  16   STA $02
80:CED4  16  16   CMP $04
80:CED6  16  16   BMI $80:CEDE      ; Test the sign of the comparison result. For ordinary magnitudes, skip swapping when Y is smaller.
80:CED8  16  16   STA $00           ; Put the larger magnitude in $00 and the smaller in $02.
80:CEDA  16  16   LDA $04
80:CEDC  16  16   STA $02
80:CEDE  16  16   LDX #$0000        ; X counts the common scale exponent from zero.
80:CEE1  16  16   LDA $00
80:CEE3  16  16   BIT #$FF00
80:CEE6  16  16   BEQ $80:CEEE      ; Once the major axis fits an unsigned byte, retain the scaled pair.
80:CEE8  16  16   LSR $02           ; Shift the other axis at the same time. Both low bits are discarded.
80:CEEA  16  16   LSR A
80:CEEB  16  16   INX
80:CEEC  16  16   BRA $80:CEE3      ; Repeat for every remaining high bit.
```

### 80:CEEE

Square both normalized axes, advance the trial length and undo the common scaling.

```asm
; Source    M   X   Instruction       Interpretation
80:CEEE  16  16   STA $00
80:CEF0  16  16   STX $08           ; Save the exponent before the multiplier operations.
80:CEF2  16  16   SEP #$20
80:CEF4   8  16   LDA $00
80:CEF6   8  16   STA $4202         ; Write the same major-axis byte to both hardware factors.
80:CEF9   8  16   STA $4203         ; The second write starts multiplication. Four NOPs and the width change precede the read.
80:CEFC   8  16   NOP
80:CEFD   8  16   NOP
80:CEFE   8  16   NOP
80:CEFF   8  16   NOP
80:CF00   8  16   REP #$20
80:CF02  16  16   LDA $4216
80:CF05  16  16   STA $04           ; Replace the temporary X difference with the major-axis square.
80:CF07  16  16   SEP #$20
80:CF09   8  16   LDA $02
80:CF0B   8  16   STA $4202
80:CF0E   8  16   STA $4203         ; Repeat for the second axis.
80:CF11   8  16   NOP
80:CF12   8  16   NOP
80:CF13   8  16   NOP
80:CF14   8  16   NOP
80:CF15   8  16   REP #$20
80:CF17  16  16   LDA $4216
80:CF1A  16  16   CLC
80:CF1B  16  16   ADC $04           ; Add the two 16-bit products and retain only the low word in $06.
80:CF1D  16  16   STA $06
80:CF1F  16  16   LDA $04           ; Start A at the major-axis square and $00 at the major-axis length.
80:CF21  16  16   CLC               ; Clear carry once for each trial.
80:CF22  16  16   ADC $00
80:CF24  16  16   ADC $00           ; The second ADC includes carry from the first ADC, using the same old length.
80:CF26  16  16   INC A             ; Increment the trial square modulo 65536.
80:CF27  16  16   INC $00           ; Increment the length independently. The first trial is mandatory.
80:CF29  16  16   CMP $06
80:CF2B  16  16   BCC $80:CF21      ; Unsigned carry clear continues. Equality stops, so (3,4) returns four while (0,10) returns ten.
80:CF2D  16  16   DEC $00           ; Back up one length on the first successful comparison. For (0,255), the first trial wraps to zero and trial length 362 eventually succeeds, returning 361.
80:CF2F  16  16   LDX $08
80:CF31  16  16   BEQ $80:CF3B      ; When scale is zero, A still contains the trial square. Callers must read $0000.
80:CF33  16  16   LDA $00
80:CF35  16  16   ASL A             ; Restore one bit per prior normalization step. For (300,400), the scaled pair (150,200) returns 249, doubled to 498.
80:CF36  16  16   DEX
80:CF37  16  16   BNE $80:CF35
80:CF39  16  16   STA $00           ; Store the restored low word. X is zero on either exit.
80:CF3B  16  16   PLD               ; Restore caller D before restoring P, including M, X and carry.
80:CF3C  16  16   PLP
```

### 80:CF3D

Return to the long caller with its original register widths.

```asm
; Source    M   X   Instruction       Interpretation
80:CF3D  16   8   RTL               ; Both assigned sites resume with 16-bit A and byte indices. The scan at $83:9087 instead resumes with wide indices.
```

### 88:AEAD

Dispatch the six chase steps for the Rangda eye.

```asm
; Source    M   X   Instruction       Interpretation
88:AEAD   8   8   LDX $03
88:AEAF   8   8   JMP ($AEB2,X)     ; The step byte is already an even offset into program-bank words.
```

### 88:AEBE

Begin the eye opening step.

```asm
; Source    M   X   Instruction       Interpretation
88:AEBE   8   8   LDA #$02
88:AEC0   8   8   STA $03           ; Select the marker wait at step two.
88:AEC2   8   8   LDA #$04
88:AEC4   8   8   STA $12
88:AEC6   8   8   LDA $11
88:AEC8   8   8   AND #$F1
88:AECA   8   8   ORA #$0A
88:AECC   8   8   STA $11
88:AECE   8   8   STA $3B           ; Keep a copy of the adjusted flags.
88:AED0   8   8   LDA #$01
88:AED2   8   8   JSL $848F07
88:AED6   8   8   JMP $B1C8         ; Transfer to shared eye bookkeeping.
```

### 88:AED9

Sample the player only when the eye opens, then store two equal word timers.

```asm
; Source    M   X   Instruction       Interpretation
88:AED9   8   8   LDA $0F
88:AEDB   8   8   BPL $88:AF1C      ; A clear marker sign skips aiming and distance calculation.
88:AEDD   8   8   LDA #$04
88:AEDF   8   8   STA $03           ; Enter step four before computing the timer.
88:AEE1   8   8   LDA #$40
88:AEE3   8   8   TRB $33           ; Clear bit 6 of the contact flags.
88:AEE5   8   8   JSL $84A07C       ; Obtain the player-facing heading. Two shifts produce a four-byte vector index.
88:AEE9   8   8   ASL A
88:AEEA   8   8   ASL A
88:AEEB   8   8   TAX
88:AEEC   8   8   REP #$20          ; Widen only A. X and Y remain bytes at the distance call.
88:AEEE  16   8   LDA $EEB7,X       ; Choose a horizontal and upward speed pair from DBR $86.
88:AEF1  16   8   STA $1A
88:AEF3  16   8   LDA $EEB9,X
88:AEF6  16   8   STA $1C
88:AEF8  16   8   LDA $05
88:AEFA  16   8   STA $0000         ; Stage source X and Y as integer words.
88:AEFD  16   8   LDA $08
88:AEFF  16   8   STA $0002
88:AF02  16   8   LDA $0BAD
88:AF05  16   8   STA $0004         ; Player integer X goes in $0004. Player integer Y follows at $0006.
88:AF08  16   8   LDA $0BB0
88:AF0B  16   8   STA $0006
88:AF0E  16   8   JSL $80CEB0       ; Call the shared service with 16-bit A and 8-bit indices.
88:AF12  16   8   LDA $0000         ; Read the word from scratch regardless of the returned A or carry.
88:AF15  16   8   LSR A             ; Divide by two with truncation. No minimum duration check follows.
88:AF16  16   8   STA $34           ; Store the outbound count.
88:AF18  16   8   STA $36           ; Keep an independent return count, unaffected by outbound decrements.
88:AF1A  16   8   SEP #$20
88:AF1C   8   8   JSL $848EEA       ; Advance the sequence whether or not the marker was set.
88:AF20   8   8   RTS
```

### 88:AF21

Apply the first counter after each outbound translation.

```asm
; Source    M   X   Instruction       Interpretation
88:AF21   8   8   JSL $82820A       ; Move before consuming the countdown, including the last step.
88:AF25   8   8   REP #$20
88:AF27  16   8   DEC $34           ; A zero seed becomes $FFFF. A positive seed N gives N outbound translations.
88:AF29  16   8   SEP #$20
88:AF2B   8   8   BNE $88:AF35      ; SEP restores byte A while preserving the zero result of DEC.
88:AF2D   8   8   LDA #$06
88:AF2F   8   8   STA $03
88:AF31   8   8   LDA #$3C
88:AF33   8   8   STA $38           ; Seed a separate 60-update wait.
88:AF35   8   8   RTS
```

### 88:AF36

Wait for the pause to expire before reversing.

```asm
; Source    M   X   Instruction       Interpretation
88:AF36   8   8   DEC $38
88:AF38   8   8   BNE $88:AF41      ; Return without motion while the wait remains nonzero.
88:AF3A   8   8   LDA #$08
88:AF3C   8   8   STA $03
88:AF3E   8   8   JMP $B152         ; Negate the velocities after setting step eight.
```

### 88:AF41

Return from a nonfinal wait update.

```asm
; Source    M   X   Instruction       Interpretation
88:AF41   8   8   RTS               ; The return distance word is still intact.
```

### 88:AF42

Consume the second word before deciding whether to move.

```asm
; Source    M   X   Instruction       Interpretation
88:AF42   8   8   REP #$20
88:AF44  16   8   DEC $36           ; A positive seed N produces only N minus one return translations.
88:AF46  16   8   SEP #$20
88:AF48   8   8   BNE $88:AF5C      ; A nonzero count takes the movement path.
88:AF4A   8   8   LDA #$0A
88:AF4C   8   8   STA $03
88:AF4E   8   8   LDA #$40
88:AF50   8   8   TSB $33           ; On zero, suppress contact before restoring the integer socket position.
88:AF52   8   8   JSR $B167         ; The socket restore does not use the returned distance again.
88:AF55   8   8   LDA #$10
88:AF57   8   8   JSL $848F07
88:AF5B   8   8   RTS
```

### 88:AF5C

Translate on nonfinal return calls.

```asm
; Source    M   X   Instruction       Interpretation
88:AF5C   8   8   JSL $82820A       ; Use the reversed motion words.
88:AF60   8   8   RTS
```

### 88:AF61

Close the eye and reset the command when the marker sign appears.

```asm
; Source    M   X   Instruction       Interpretation
88:AF61   8   8   LDA $0F
88:AF63   8   8   BPL $88:AF69      ; Before completion retain both command and step.
88:AF65   8   8   STZ $02           ; Clear both bytes at the end.
88:AF67   8   8   STZ $03
88:AF69   8   8   JSL $848EEA
88:AF6D   8   8   RTS
```

### 88:B152

Negate both signed velocity words.

```asm
; Source    M   X   Instruction       Interpretation
88:B152   8   8   REP #$20
88:B154  16   8   LDA $1A
88:B156  16   8   EOR #$FFFF        ; Take the negative of the signed horizontal component.
88:B159  16   8   INC A
88:B15A  16   8   STA $1A
88:B15C  16   8   LDA $1C
88:B15E  16   8   EOR #$FFFF        ; Do the same to upward velocity.
88:B161  16   8   INC A
88:B162  16   8   STA $1C
88:B164  16   8   SEP #$20
88:B166   8   8   RTS
```

### 88:B167

Reset the two integer coordinates from the side-indexed socket table.

```asm
; Source    M   X   Instruction       Interpretation
88:B167   8   8   REP #$20
88:B169  16   8   LDA $0B
88:B16B  16   8   AND #$00FF
88:B16E  16   8   ASL A             ; Multiply side by four to choose a pair of words.
88:B16F  16   8   ASL A
88:B170  16   8   TAX
88:B171  16   8   LDA $D4EC,X
88:B174  16   8   STA $05           ; Set only integer X.
88:B176  16   8   LDA $D4EE,X
88:B179  16   8   STA $08           ; Set only integer Y. Neither fractional byte is cleared.
88:B17B  16   8   SEP #$20
88:B17D   8   8   RTS
```

### 80:D556

Locate the two enemy controllers through the family-three directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Double the enemy ID before indexing the program-bank word directory.
```

### 80:FB9D

Enter the enemy controller and return to the dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
80:FB9D   8   8   JSL $88AE0B       ; Rangda eye $5E.
80:FBA1   8   8   RTS
```

### 80:FBDE

Enter the enemy controller and return to the dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
80:FBDE   8   8   JSL $88E53F       ; Paired actor $6B.
80:FBE2   8   8   RTS
```

### 88:AE0B

Select the eye lifecycle by phase offset.

```asm
; Source    M   X   Instruction       Interpretation
88:AE0B   8   8   LDX $01
88:AE0D   8   8   JMP ($AE10,X)     ; Phase two runs the current room command.
```

### 88:AE3D

Dispatch the active eye command.

```asm
; Source    M   X   Instruction       Interpretation
88:AE3D   8   8   LDA $3B
88:AE3F   8   8   STA $11
88:AE41   8   8   LDX $02
88:AE43   8   8   JSR ($AE89,X)     ; Command four selects the chase step directory.
```

### 88:B1C8

Mark the selected eye busy.

```asm
; Source    M   X   Instruction       Interpretation
88:B1C8   8   8   LDX $0B
88:B1CA   8   8   LDA #$01
88:B1CC   8   8   STA $1F3F,X       ; Publish one to the side-specific byte.
88:B1CF   8   8   RTS
```

### 88:CA99

Initialize control words before requesting the paired actors.

```asm
; Source    M   X   Instruction       Interpretation
88:CA99   8  16   REP #$20
88:CA9B  16  16   TDC
88:CA9C  16  16   STA $000C,X       ; Save D in the preceding allocated record.
88:CA9F  16  16   STZ $1F3F         ; Clear the shared control bytes, including both side requests.
88:CAA2  16  16   STZ $1F41
88:CAA5  16  16   STZ $1F43
88:CAA8  16  16   JSL $828321       ; The enemy allocator takes wide registers and returns byte A, wide X.
```

### 88:CAAC

Allocate actor $6B twice with opposite side flags.

```asm
; Source    M   X   Instruction       Interpretation
88:CAAC   8  16   BNE $88:CACC      ; Failure to claim the first slot skips the pair.
88:CAAE   8  16   INC $0000,X
88:CAB1   8  16   LDA #$6B
88:CAB3   8  16   STA $000A,X       ; First slot receives ID $6B and a clear subtype sign.
88:CAB6   8  16   STZ $000B,X
88:CAB9   8  16   JSL $828321
88:CABD   8  16   BNE $88:CACC      ; Failure to claim the second leaves the first active.
88:CABF   8  16   INC $0000,X
88:CAC2   8  16   LDA #$6B
88:CAC4   8  16   STA $000A,X
88:CAC7   8  16   LDA #$80
88:CAC9   8  16   STA $000B,X       ; Second subtype has bit 7 set.
88:CACC   8  16   RTL
```

### 82:8321

Find a zero leading word in the enemy pool.

```asm
; Source    M   X   Instruction       Interpretation
82:8321  16  16   REP #$30
82:8323  16  16   LDX #$0E68
82:8326  16  16   LDA $0000,X       ; Inspect both status and phase.
82:8329  16  16   BEQ $82:833B      ; Branch to the shared success return on a free record.
82:832B  16  16   TXA
82:832C  16  16   CLC
82:832D  16  16   ADC #$0040
82:8330  16  16   TAX
82:8331  16  16   CPX #$1228        ; Stop before $1228 with a $40-byte stride.
82:8334  16  16   BCC $82:8326
82:8336  16  16   SEP #$20
82:8338   8  16   LDA #$01          ; Return nonzero on exhaustion.
82:833A   8  16   RTL
```

### 82:833B

Return a free record in X.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set Z and byte accumulator mode.
82:833D   8  16   RTL
```

### 88:E53F

Select the main phase for actor $6B.

```asm
; Source    M   X   Instruction       Interpretation
88:E53F   8   8   LDX $01
88:E541   8   8   JMP ($E544,X)     ; Phase six enters the distance-based action.
```

### 88:E550

Initialize the side-dependent center and orbit phase.

```asm
; Source    M   X   Instruction       Interpretation
88:E550   8   8   LDA #$2D
88:E552   8   8   STA $11
88:E554   8   8   STZ $18
88:E556   8   8   REP #$20
88:E558  16   8   LDA $0A
88:E55A  16   8   ASL A             ; Shift the word at +$0A to place subtype bit 7 into carry.
88:E55B  16   8   LDA #$002A
88:E55E  16   8   LDX #$0C
88:E560  16   8   BCS $88:E567      ; A set bit keeps X coordinate 42, a clear bit substitutes 214.
88:E562  16   8   LDA #$00D6
88:E565  16   8   LDX #$00
88:E567  16   8   STA $05
88:E569  16   8   STA $35           ; Save the center separately from the current X.
88:E56B  16   8   STX $33
88:E56D  16   8   LDA #$0070
88:E570  16   8   STA $08           ; Initial Y is 112.
88:E572  16   8   SEP #$20
88:E574   8   8   STZ $37           ; Reset the angular offset.
88:E576   8   8   STZ $2C
88:E578   8   8   LDA #$3E
88:E57A   8   8   STA $16
88:E57C   8   8   LDA #$04
88:E57E   8   8   JSL $848F07
88:E582   8   8   LDA #$02
88:E584   8   8   STA $01           ; Start in orbit phase two.
88:E586   8   8   LDA #$04
88:E588   8   8   STA $12
88:E58A   8   8   STZ $04
88:E58C   8   8   LDA #$08
88:E58E   8   8   STA $27
88:E590   8   8   STA $26
88:E592   8   8   STA $30
88:E594   8   8   JML $8280B4
```

### 88:E598

Advance the orbit on even shared counter values.

```asm
; Source    M   X   Instruction       Interpretation
88:E598   8   8   LDA $0B9C
88:E59B   8   8   AND #$01
88:E59D   8   8   BNE $88:E5A9      ; On an odd tick use the previous offset.
88:E59F   8   8   LDA $0B
88:E5A1   8   8   BPL $88:E5A7      ; The subtype sign determines the rotation direction.
88:E5A3   8   8   DEC $37
88:E5A5   8   8   BRA $88:E5A9
```

### 88:E5A7

Place the actor on its orbit and check the negative side request.

```asm
; Source    M   X   Instruction       Interpretation
88:E5A7   8   8   INC $37
88:E5A9   8   8   LDA #$E0
88:E5AB   8   8   TRB $37           ; Keep the low five bits only.
88:E5AD   8   8   JSR $E841         ; Compute the orbit point used again by the return step.
88:E5B0   8   8   REP #$20
88:E5B2  16   8   LDA $0004
88:E5B5  16   8   STA $05
88:E5B7  16   8   LDA $0006
88:E5BA  16   8   STA $08
88:E5BC  16   8   SEP #$20
88:E5BE   8   8   LDA $0B
88:E5C0   8   8   BPL $88:E5D0      ; Nonnegative subtypes test the other request.
88:E5C2   8   8   LDA $1F41
88:E5C5   8   8   BEQ $88:E5DE      ; With no side request, check for the alternate action.
88:E5C7   8   8   LDA #$06
88:E5C9   8   8   STA $01           ; A pending request enters phase six with step zero.
88:E5CB   8   8   STZ $02
88:E5CD   8   8   JMP $E807
```

### 88:E5D0

Test the nonnegative side request.

```asm
; Source    M   X   Instruction       Interpretation
88:E5D0   8   8   LDA $1F40
88:E5D3   8   8   BEQ $88:E5DE      ; A nonzero request enters the same phase-six directory.
88:E5D5   8   8   LDA #$06
88:E5D7   8   8   STA $01
88:E5D9   8   8   STZ $02
88:E5DB   8   8   JMP $E807
```

### 88:E5DE

Keep the alternate action separate from the distance-based branch.

```asm
; Source    M   X   Instruction       Interpretation
88:E5DE   8   8   LDA $1F43
88:E5E1   8   8   BEQ $88:E5F5      ; With no request, use the common tail.
88:E5E3   8   8   JSL $849086
88:E5E7   8   8   CMP #$3A
88:E5E9   8   8   BEQ $88:E5EF      ; Only $3A or $7F select this alternate phase.
88:E5EB   8   8   CMP #$7F
88:E5ED   8   8   BNE $88:E5F5
88:E5EF   8   8   LDA #$08
88:E5F1   8   8   STA $01           ; Phase eight bypasses the distance call.
88:E5F3   8   8   STZ $02
88:E5F5   8   8   JMP $E807
```

### 88:E5F8

Select the outbound action step for actor $6B.

```asm
; Source    M   X   Instruction       Interpretation
88:E5F8   8   8   LDX $02
88:E5FA   8   8   JMP ($E5FD,X)     ; The seven word entries use raw byte offsets.
```

### 88:E60B

Arm the sampling step.

```asm
; Source    M   X   Instruction       Interpretation
88:E60B   8   8   LDA #$02
88:E60D   8   8   STA $02           ; Select step two without computing distance yet.
88:E60F   8   8   LDA #$04
88:E611   8   8   JSL $848F07
88:E615   8   8   JMP $E807
```

### 88:E618

Take a single outbound distance sample and reduce it to a byte.

```asm
; Source    M   X   Instruction       Interpretation
88:E618   8   8   JSL $848EEA       ; Advance the sequence before testing its marker. The eye caller tests before advancing.
88:E61C   8   8   LDA $0F
88:E61E   8   8   BPL $88:E660      ; A clear sign bypasses velocity and distance setup.
88:E620   8   8   LDA #$04
88:E622   8   8   STA $02           ; Set the movement step once.
88:E624   8   8   JSL $84A07C       ; Use the shared heading to index four-byte velocity pairs.
88:E628   8   8   ASL A
88:E629   8   8   ASL A
88:E62A   8   8   TAX
88:E62B   8   8   REP #$20          ; Only A widens here.
88:E62D  16   8   LDA $EE37,X
88:E630  16   8   ASL A             ; Double horizontal speed in the word register. Double upward speed separately.
88:E631  16   8   STA $1A
88:E633  16   8   LDA $EE39,X
88:E636  16   8   ASL A
88:E637  16   8   STA $1C
88:E639  16   8   LDA $0BAD
88:E63C  16   8   STA $39           ; Keep the target X in the actor as well as in scratch.
88:E63E  16   8   STA $0004
88:E641  16   8   LDA $0BB0
88:E644  16   8   STA $3B           ; Likewise keep the sampled Y.
88:E646  16   8   STA $0006
88:E649  16   8   LDA $05
88:E64B  16   8   STA $0000         ; Use the actor integer coordinates as the source point.
88:E64E  16   8   LDA $08
88:E650  16   8   STA $0002
88:E653  16   8   JSL $80CEB0       ; Long call enters $80:CEB0 with M16/X8. All four coordinate words can be overwritten.
88:E657  16   8   LDA $0000         ; Fetch the result while A is still wide.
88:E65A  16   8   LSR A
88:E65B  16   8   LSR A             ; Two logical shifts truncate to one quarter of the distance.
88:E65C  16   8   SEP #$20
88:E65E   8   8   STA $38           ; Only the low byte is retained. Distances zero through three all give a zero seed.
88:E660   8   8   JMP $E807         ; Run the common tail after either branch.
```

### 88:E663

Move once before each outbound byte decrement.

```asm
; Source    M   X   Instruction       Interpretation
88:E663   8   8   JSL $82820A       ; The first motion occurs on the call after sampling.
88:E667   8   8   DEC $38           ; Decrement modulo 256. Zero wraps to $FF.
88:E669   8   8   BNE $88:E673
88:E66B   8   8   LDA #$06
88:E66D   8   8   STA $02
88:E66F   8   8   LDA #$3C
88:E671   8   8   STA $38           ; When the decremented byte reaches zero replace it with 60 for the pause.
88:E673   8   8   JMP $E807
```

### 88:E676

Pause before the untimed return.

```asm
; Source    M   X   Instruction       Interpretation
88:E676   8   8   DEC $38
88:E678   8   8   BNE $88:E67E      ; Nonzero keeps step six.
88:E67A   8   8   LDA #$08
88:E67C   8   8   STA $02           ; After 60 decrements, arm step eight.
88:E67E   8   8   JMP $E807
```

### 88:E681

Re-aim at the orbit point each return update without reading the old distance.

```asm
; Source    M   X   Instruction       Interpretation
88:E681   8   8   JSR $E841         ; Write the return target at $0004 and $0006.
88:E684   8   8   REP #$20
88:E686  16   8   LDA $05
88:E688  16   8   STA $0000
88:E68B  16   8   LDA $08
88:E68D  16   8   STA $0002
88:E690  16   8   SEP #$20
88:E692   8   8   JSL $84A097       ; Use caller-supplied coordinates. This heading helper leaves all four input words intact.
88:E696   8   8   ASL A
88:E697   8   8   ASL A
88:E698   8   8   TAX
88:E699   8   8   REP #$20
88:E69B  16   8   LDA $EE37,X       ; Return velocity uses the undoubled vector.
88:E69E  16   8   STA $1A
88:E6A0  16   8   LDA $EE39,X
88:E6A3  16   8   STA $1C
88:E6A5  16   8   JSL $82820A       ; Translate before testing the remaining separations.
88:E6A9  16   8   LDA $08
88:E6AB  16   8   SEC
88:E6AC  16   8   SBC $0006
88:E6AF  16   8   BCS $88:E6B5
88:E6B1  16   8   EOR #$FFFF
88:E6B4  16   8   INC A
88:E6B5  16   8   CMP #$0002
88:E6B8  16   8   BCS $88:E6D7      ; Y separation at least two keeps the return step.
88:E6BA  16   8   LDA $05
88:E6BC  16   8   SEC
88:E6BD  16   8   SBC $0004
88:E6C0  16   8   BCS $88:E6C6
88:E6C2  16   8   EOR #$FFFF
88:E6C5  16   8   INC A
88:E6C6  16   8   CMP #$0002
88:E6C9  16   8   SEP #$20
88:E6CB   8   8   BCS $88:E713      ; X separation at least two also keeps this step.
88:E6CD   8   8   LDA #$0A
88:E6CF   8   8   STA $02           ; Only when both separations are below two does step ten begin.
88:E6D1   8   8   LDA #$05
88:E6D3   8   8   JSL $848F07
88:E6D7   8   8   JMP $E807
```

### 88:E6DA

Wait for a marker before attempting a projectile.

```asm
; Source    M   X   Instruction       Interpretation
88:E6DA   8   8   JSL $848EEA
88:E6DE   8   8   LDA $0F
88:E6E0   8   8   BPL $88:E6EF      ; Continue waiting if the marker sign remains clear.
88:E6E2   8   8   LDA #$0A
88:E6E4   8   8   JSL $848F07
88:E6E8   8   8   LDA #$0C
88:E6EA   8   8   STA $02           ; Commit the last step before allocation, so a full pool cannot repeat the attempt.
88:E6EC   8   8   JSR $E880
88:E6EF   8   8   JMP $E807
```

### 88:E6F2

Finish the action and clear the negative-side request.

```asm
; Source    M   X   Instruction       Interpretation
88:E6F2   8   8   JSL $848EEA
88:E6F6   8   8   LDA $0F
88:E6F8   8   8   BPL $88:E713      ; Stay here until the terminal marker.
88:E6FA   8   8   LDA #$04
88:E6FC   8   8   STA $01           ; Return through the phase-four alias of the orbit routine.
88:E6FE   8   8   STZ $02
88:E700   8   8   LDA #$04
88:E702   8   8   JSL $848F07
88:E706   8   8   LDA $0B
88:E708   8   8   BPL $88:E710      ; Subtype sign selects which request to clear.
88:E70A   8   8   STZ $1F41
88:E70D   8   8   JMP $E807
```

### 88:E710

Clear the other request and rejoin the common tail.

```asm
; Source    M   X   Instruction       Interpretation
88:E710   8   8   STZ $1F40         ; Nonnegative subtype clears $1F40.
88:E713   8   8   JMP $E807
```

### 88:E807

Apply the shared post-action checks.

```asm
; Source    M   X   Instruction       Interpretation
88:E807   8   8   REP #$20
88:E809  16   8   LDA #$D859
88:E80C  16   8   STA $20           ; Select three descriptors in turn.
88:E80E  16   8   JSL $84AB77
88:E812  16   8   LDA #$D867
88:E815  16   8   STA $20
88:E817  16   8   JSL $84AB4C
88:E81B  16   8   LDA #$D863
88:E81E  16   8   STA $20
88:E820  16   8   SEP #$20
88:E822   8   8   LDA $1F3F
88:E825   8   8   BMI $88:E82F      ; The sign of the shared byte can override the action after a movement or countdown.
88:E827   8   8   JSL $849B03       ; Otherwise run contact and visibility services.
88:E82B   8   8   JML $8280B4
```

### 88:E82F

Override the current phase on a negative shared byte.

```asm
; Source    M   X   Instruction       Interpretation
88:E82F   8   8   LDA #$0A
88:E831   8   8   STA $01           ; Set phase ten.
88:E833   8   8   STZ $02           ; Forget both subordinate steps.
88:E835   8   8   STZ $03
88:E837   8   8   LDA #$04
88:E839   8   8   JSL $848F07
88:E83D   8   8   JML $8280B4
```

### 88:E841

Derive the horizontal orbit offset.

```asm
; Source    M   X   Instruction       Interpretation
88:E841   8   8   LDA $37
88:E843   8   8   ASL A
88:E844   8   8   ASL A
88:E845   8   8   TAX               ; Index the four-byte vector by the saved angular phase.
88:E846   8   8   REP #$20
88:E848  16   8   LDA $EEB7,X
88:E84B  16   8   ASL A
88:E84C  16   8   ASL A
88:E84D  16   8   ASL A
88:E84E  16   8   XBA               ; After multiplying by eight use the high byte as a signed integer offset.
88:E84F  16   8   BIT #$0080
88:E852  16   8   BEQ $88:E859
88:E854  16   8   ORA #$FF00        ; Sign-extend a negative result.
88:E857  16   8   BRA $88:E85C
```

### 88:E859

Add the signed displacement to the stored center, then prepare Y.

```asm
; Source    M   X   Instruction       Interpretation
88:E859  16   8   AND #$00FF
88:E85C  16   8   CLC
88:E85D  16   8   ADC $35           ; Use the original side-dependent X center.
88:E85F  16   8   STA $0004         ; Publish the return target X rather than the earlier player sample.
88:E862  16   8   LDA $EEB9,X
88:E865  16   8   ASL A
88:E866  16   8   ASL A
88:E867  16   8   ASL A
88:E868  16   8   XBA
88:E869  16   8   BIT #$0080        ; Sign-extend the vertical component in the same way.
88:E86C  16   8   BEQ $88:E873
88:E86E  16   8   ORA #$FF00
88:E871  16   8   BRA $88:E876
```

### 88:E873

Complete the Y target.

```asm
; Source    M   X   Instruction       Interpretation
88:E873  16   8   AND #$00FF
88:E876  16   8   CLC
88:E877  16   8   ADC #$0070        ; Add the signed offset to 112.
88:E87A  16   8   STA $0006         ; Publish the second return coordinate.
88:E87D  16   8   SEP #$20
88:E87F   8   8   RTS
```

### 88:E880

Attempt the post-return projectile.

```asm
; Source    M   X   Instruction       Interpretation
88:E880   8   8   JSL $828358       ; Request a slot. X returns wide.
```

### 88:E884

Initialize only on allocation success.

```asm
; Source    M   X   Instruction       Interpretation
88:E884   8  16   BNE $88:E89B      ; An allocation failure skips initialization.
88:E886   8  16   INC $0000,X
88:E889   8  16   LDA #$30
88:E88B   8  16   STA $000A,X       ; Successful records use projectile ID $30.
88:E88E   8  16   REP #$20
88:E890  16  16   LDA #$0070
88:E893  16  16   STA $0008,X       ; The new projectile Y is 112, with X copied from the actor.
88:E896  16  16   LDA $05
88:E898  16  16   STA $0005,X
88:E89B  16  16   SEP #$30
88:E89D   8   8   RTS
```

### 83:9047

Use the full distance word to select the first nearest eligible enemy.

```asm
; Source    M   X   Instruction       Interpretation
83:9047   8   8   REP #$10
83:9049   8  16   LDX #$FFFF        ; Seed the best distance with $FFFF and scan from $0E68.
83:904C   8  16   STX $39
83:904E   8  16   LDX #$0E68
83:9051   8  16   SEP #$20
83:9053   8  16   LDA $0000,X
83:9056   8  16   BEQ $83:9097      ; Skip inactive entries. Later gates require a request, nonzero masked health, a receiver and a clear +$30.
83:9058   8  16   LDA $000E,X
83:905B   8  16   BEQ $83:9097
83:905D   8  16   LDA $0027,X
83:9060   8  16   AND #$7F
83:9062   8  16   BEQ $83:9097
83:9064   8  16   LDA $0028,X
83:9067   8  16   BEQ $83:9097
83:9069   8  16   LDA $0030,X
83:906C   8  16   BNE $83:9097
83:906E   8  16   REP #$20          ; A and both indices are wide when measuring.
83:9070  16  16   LDA $05
83:9072  16  16   STA $0000
83:9075  16  16   LDA $08
83:9077  16  16   STA $0002
83:907A  16  16   LDA $0005,X       ; The indexed enemy supplies the second point.
83:907D  16  16   STA $0004
83:9080  16  16   LDA $0008,X
83:9083  16  16   STA $0006
83:9086  16  16   PHX               ; Preserve the candidate slot pointer because the distance helper leaves X zero.
83:9087  16  16   JSL $80CEB0
83:908B  16  16   PLX               ; Recover that same pointer before storing a winner.
83:908C  16  16   LDA $0000
83:908F  16  16   CMP $39
83:9091  16  16   BCS $83:9097      ; Unsigned greater or equal keeps the earlier record on a tie.
83:9093  16  16   STA $39
83:9095  16  16   STX $0C           ; Remember the improving candidate as a word pointer.
83:9097  16  16   REP #$20
83:9099  16  16   TXA
83:909A  16  16   CLC
83:909B  16  16   ADC #$0040
83:909E  16  16   TAX
83:909F  16  16   CPX #$1228        ; Advance by $40 until the exclusive bound $1228.
83:90A2  16  16   BCC $83:9051
83:90A4  16  16   SEP #$30
83:90A6   8   8   LDA $0D
83:90A8   8   8   BNE $83:90AE      ; If the saved pointer high byte is clear, use the fallback value.
83:90AA   8   8   LDA $37
83:90AC   8   8   STA $3B
83:90AE   8   8   RTS
```

### 88:8984

Increment only the low distance byte for Sting Chameleon travel.

```asm
; Source    M   X   Instruction       Interpretation
88:8984   8   8   LDA #$02
88:8986   8   8   STA $03
88:8988   8   8   REP #$20          ; Widen A and keep byte indices.
88:898A  16   8   LDA $1E4D
88:898D  16   8   CLC
88:898E  16   8   ADC #$0080
88:8991  16   8   CMP $05
88:8993  16   8   LDA #$0030
88:8996  16   8   BCC $88:899B      ; When camera X plus 128 is below the actor, keep offset 48. Otherwise use 208.
88:8998  16   8   LDA #$00D0
88:899B  16   8   CLC
88:899C  16   8   ADC $1E4D
88:899F  16   8   STA $0004
88:89A2  16   8   LDA $1E50
88:89A5  16   8   CLC
88:89A6  16   8   ADC #$0030
88:89A9  16   8   STA $0006         ; The vertical goal is 48 below the camera top.
88:89AC  16   8   LDA $05
88:89AE  16   8   STA $0000
88:89B1  16   8   LDA $08
88:89B3  16   8   STA $0002
88:89B6  16   8   JSL $84A097       ; This heading variant reads the staged points without overwriting them.
88:89BA  16   8   AND #$00FF
88:89BD  16   8   ASL A
88:89BE  16   8   ASL A
88:89BF  16   8   TAX
88:89C0  16   8   LDA $EE37,X
88:89C3  16   8   STA $1A
88:89C5  16   8   LDA $EE39,X
88:89C8  16   8   STA $1C
88:89CA  16   8   JSL $80CEB0       ; Re-use the same input words in the distance call.
88:89CE  16   8   SEP #$20          ; Narrow A before reading the answer.
88:89D0   8   8   LDA $0000
88:89D3   8   8   INC A             ; Add one modulo 256. Distance 361 gives timer 106.
88:89D4   8   8   STA $34
88:89D6   8   8   LDA #$40
88:89D8   8   8   TRB $11
88:89DA   8   8   LDX $1B
88:89DC   8   8   BMI $88:89E0      ; Horizontal velocity sign determines the facing bit.
88:89DE   8   8   TSB $11
88:89E0   8   8   RTS
```

### 84:A07C

Prepare a heading toward the player with the current actor as source.

```asm
; Source    M   X   Instruction       Interpretation
84:A07C   8   8   PHP
84:A07D   8   8   REP #$20
84:A07F  16   8   LDA $05
84:A081  16   8   STA $0000         ; Store the actor integer position at $0000 and $0002.
84:A084  16   8   LDA $08
84:A086  16   8   STA $0002
84:A089  16   8   LDA $0BAD
84:A08C  16   8   STA $0004         ; Store the player position in the second pair.
84:A08F  16   8   LDA $0BB0
84:A092  16   8   STA $0006
84:A095  16   8   BRA $84:A09A      ; Join below the separate flag save used by the preloaded form.
```

### 84:A097

Enter with both coordinates already supplied.

```asm
; Source    M   X   Instruction       Interpretation
84:A097   8   8   PHP               ; Save caller flags independently. The two actor paths use this with different A widths.
84:A098   8   8   REP #$20
```

### 84:A09A

Derive the heading while retaining all four coordinate words.

```asm
; Source    M   X   Instruction       Interpretation
84:A09A  16   8   SEP #$10
84:A09C  16   8   PHD
84:A09D  16   8   LDA #$0000
84:A0A0  16   8   TCD               ; Use the same zero direct page as the distance routine.
84:A0A1  16   8   LDX #$00
84:A0A3  16   8   LDA $04
84:A0A5  16   8   SEC
84:A0A6  16   8   SBC $00
84:A0A8  16   8   STA $08           ; Write horizontal magnitude scratch from offset eight onward, outside the coordinate words.
84:A0AA  16   8   BPL $84:A0B8
84:A0AC  16   8   EOR #$FFFF
84:A0AF  16   8   INC A
84:A0B0  16   8   STA $08
84:A0B2  16   8   TXA
84:A0B3  16   8   CLC
84:A0B4  16   8   ADC #$0020
84:A0B7  16   8   TAX
84:A0B8  16   8   LDA $02
84:A0BA  16   8   SEC
84:A0BB  16   8   SBC $06
84:A0BD  16   8   STA $0A           ; Use reversed vertical subtraction to work in positive-up coordinates.
84:A0BF  16   8   BPL $84:A0CD
84:A0C1  16   8   EOR #$FFFF
84:A0C4  16   8   INC A
84:A0C5  16   8   STA $0A
84:A0C7  16   8   TXA
84:A0C8  16   8   CLC
84:A0C9  16   8   ADC #$0010
84:A0CC  16   8   TAX
84:A0CD  16   8   LDA $0A
84:A0CF  16   8   CMP $08
84:A0D1  16   8   BCS $84:A0E1      ; Reorder these magnitudes for the octant decision.
84:A0D3  16   8   PHA
84:A0D4  16   8   LDA $08
84:A0D6  16   8   STA $0A
84:A0D8  16   8   PLA
84:A0D9  16   8   STA $08
84:A0DB  16   8   TXA
84:A0DC  16   8   CLC
84:A0DD  16   8   ADC #$0008
84:A0E0  16   8   TAX
84:A0E1  16   8   LDA $08
84:A0E3  16   8   ASL A
84:A0E4  16   8   ASL A
84:A0E5  16   8   ASL A
84:A0E6  16   8   STA $08
84:A0E8  16   8   LDA $0A
84:A0EA  16   8   ASL A
84:A0EB  16   8   STA $0C
84:A0ED  16   8   LDY #$04          ; Limit the sector search to four increments.
84:A0EF  16   8   LDA $0A
84:A0F1  16   8   CMP $08
84:A0F3  16   8   BCS $84:A100
84:A0F5  16   8   LDA $0A
84:A0F7  16   8   CLC
84:A0F8  16   8   ADC $0C
84:A0FA  16   8   STA $0A
84:A0FC  16   8   INX
84:A0FD  16   8   DEY
84:A0FE  16   8   BNE $84:A0EF
84:A100  16   8   PLD
84:A101  16   8   SEP #$20
84:A103   8   8   LDA $BB5A,X       ; Return the direction byte indexed by the sector and reflection bits.
84:A106   8   8   PLP               ; Restore caller width before the long return.
```

### 84:A107

Return the low direction byte.

```asm
; Source    M   X   Instruction       Interpretation
84:A107   8   8   RTL               ; The actor callers multiply this index by four for velocity selection.
```

### 80:CF3E

Independent entry $80:CF3E, headerless file $004F3E. The preceding RTL prevents fall-through. Enter in native mode with decimal clear, B:A = unsigned word u and two writable bytes at D+0. No device reads or pointer inputs. The displayed widths are those of the direct test.

```asm
; Source    M   X   Instruction       Interpretation
80:CF3E   8   8   REP #$20          ; REP selects word arithmetic, including the previously hidden B byte.
80:CF40  16   8   STZ $00           ; Start the direct-page output n at zero. X, Y, D and DBR are untouched.
80:CF42  16   8   SEC               ; Before trial n the remainder is u minus n(n−1). Start without borrow.
80:CF43  16   8   SBC $00           ; Subtract n once. If it fails, A contains the wrapped negative remainder.
80:CF45  16   8   BCC $80:CF4F      ; A failed first subtraction skips the second and keeps n.
80:CF47  16   8   SBC $00           ; A successful first subtraction left carry set. Subtract n once more.
80:CF49  16   8   BCC $80:CF4F      ; The second failure also leaves n unchanged.
80:CF4B  16   8   INC $00           ; Only a completed pair costs 2n. The n=0 pair succeeds even for u=0.
80:CF4D  16   8   BRA $80:CF42      ; Advance to the next trial. For u=65535 the failing n is 256.
```

### 80:CF4F

Both borrow exits return here. This is a same-bank subroutine.

```asm
; Source    M   X   Instruction       Interpretation
80:CF4F  16   8   RTS               ; RTS leaves M16, N=1, Z=C=V=0 and an unchanged index width. Use D+0 for the count, not the failed subtraction in A.
```

## Sources

- `XSharp.Bosses.X1/Controllers/X1BossCombat.cs`
- `XSharp.Bosses.X1/Controllers/StingChameleonControl.cs`
- `XSharp.Bosses.X1/RangdaPart.cs`
- `XSharp.Tests/X1StingChameleonControlTests.cs`
- `docs/bosses/encounters/X1-Rangda.md`
- `docs/bosses/review/X1-StingChameleon.md`
- `docs/parity/native-dispatch/x1.md`
- `docs/bosses/X1.md`
- `XSharp/Engine/Entities/Enemies/Bosses/Sigma/WolfSigma.cs`
- `EnemyExtractor/RomImage.cs`
- `tools/parity/test_x1_tile_viewer.py`

## Open questions

- Static instruction and arithmetic checks only. No emulator or managed tests ran. The timer wrap examples establish the local branch result. Reachability in ordinary gameplay and interruption by other states remain unverified.
- X1BossCombat.Distance reproduces the two additions with propagated carry and the wrapped comparison for ordinary coordinate ranges. It takes absolute int differences and returns an int. The ROM takes wrapped 16-bit differences, orders via the sign of a word comparison and shifts the final word in place. Extreme coordinate wrap is outside the demonstrated agreement.
- RangdaPart clamps its half-distance to at least one. Native zero seeds decrement to $FFFF outbound and on return. Actor $6B also has no local clamp. Its byte seed of zero lasts 256 uninterrupted movement calls.
- The paired $6B objects are identified by their runtime ID and producer. The dispatch catalog has no direct placement for them. The empty WolfSigma subclass and the boss coverage inventory do not establish a separate managed identity for this component.
- The independent 18 bytes at $80:CF3E also occur at X2 $00:CCDF. The pinned X3 image lacks that exact sequence. In X3, $00:CCDF belongs to a selector reader. Equal offsets would misidentify this helper.
- The tests for $80:CF3E enter it explicitly. No same-bank JSR/JMP operand or JSL/JML to the bank 00/80 aliases was found in the pinned image. An indirect caller is possible. No evidence connects this count to the distance, a boss, or a particular XSharp helper.

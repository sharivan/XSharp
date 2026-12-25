# X3 — Wall slide, kick preparation and airborne pose handoff

Static X3 USA review. The player entry at $04:8002 selects 8-bit A and indices, then loads D=$09D8. The byte at +$02 indexes a bank-$04 word table at $824B via $04:8241. Offsets $10 and $12 point to $8837 and $8958. Each reads +$03 as an even byte offset with no local bounds check. Local REP/SEP pairs cover 16-bit speed arithmetic. A slide request returns to the falling update, while an active slide tests fresh Jump before floor or side loss. Animation flag $40 changes facing without overwriting the stored wall side. Kick entry falls through to its first countdown. The underflow update assigns velocity without moving and the next phase can request another kick before integration. A held Jump at phase expiry resumes action $06 at substate $02 with a new pose. These distinctions matter when comparing XSharp action, pose, stored velocity and displacement on successive updates.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page (D=$09D8) | +$02 | 1 | Player action, also a byte offset in the main action table. $10 is wall kick, $12 slide and $06 airborne continuation. | `04:892E`, `04:A78A`, `04:A797` |
| Player direct page (D=$09D8) | +$03 | 1 | Even substate displacement. Kick uses $00,$02,$04,$06 and slide uses $00,$02. | `04:8837`, `04:8846`, `04:8898`, `04:8932`, `04:894E`, `04:8958`, `04:8963` |
| Player direct page (D=$09D8) | +$0F | 1 | Pose flags. Low nibble carries the phase used on pose fallback, bit 6 reverses slide facing and bit 7 selects relative advancement. | `04:89A6`, `04:A5ED`, `04:B95D`, `04:B9A4` |
| Player direct page (D=$09D8) | +$11 | 1 | Orientation and other flags. Both wall paths retain bits 0 through 5 and combine the result with current facing. | `04:886B`, `04:8871`, `04:89B4`, `04:89BA` |
| Player direct page (D=$09D8) | +$13 | 1 | Pose duration in animation ticks. The moving fallback path preserves its remainder, while a new entry reloads it. | `04:A5E8`, `04:A5FB`, `04:B94E`, `04:B99E` |
| Player direct page (D=$09D8) | +$14 | 2 | Little-endian animation pointer, first the set base and then the selected entry. DB supplies the bank. The advance routine uses bank $3F. | `04:B958`, `04:B961`, `04:B980`, `04:B994`, `04:B998` |
| Player direct page (D=$09D8) | +$16 | 1 | Animation set index. Three bytes per pointer at $3F:8000. The player set helper selects $00, $18 or $4A on the reviewed paths. | `04:B96E`, `04:B97C`, `04:B984` |
| Player direct page (D=$09D8) | +$17 | 1 | Current pose image with bit 7 set after loading the row. | `04:B9A9`, `04:B9AD` |
| Player direct page (D=$09D8) | +$1A | 2 | Signed horizontal velocity in Q8 pixels per movement update. The stored wall direction is temporarily reversed when signing the kick impulse. | `04:88C2` |
| Player direct page (D=$09D8) | +$1C | 2 | Signed positive-up Q8 vertical velocity. The slide entry saves it and ordinary continued ticks restore both bytes before applying the delay. | `04:897F`, `04:8A13`, `04:8A17`, `04:8A1F`, `04:8A21` |
| Player direct page (D=$09D8) | +$26 | 1 | Response byte set to two for an enabled $3E contact. | `04:8914`, `04:8A03` |
| Player direct page (D=$09D8) | +$2C | 1 | Secondary contact flags. Active kick uses sign and direction bit 6, while slide checks the low two bits after probing. | `04:88E7`, `04:89CA` |
| Player direct page (D=$09D8) | +$2D | 1 | Contact code. Value $36 suppresses both slide admission and continued side support. | `04:857F`, `04:89ED` |
| Player direct page (D=$09D8) | +$36 | 1 | Bit 7 seeds the +$56 fast-kick counter at entry. The existing counter survives when the bit is clear. | `04:885A`, `04:885C` |
| Player direct page (D=$09D8) | +$37 | 1 | Held controls. Bits 0 and 1 overlap the side contact bits. Bit 7 distinguishes held Jump from release at kick expiry. | `04:8577`, `04:8926`, `04:89E5` |
| Player direct page (D=$09D8) | +$3B | 1 | New button edges. Bit 6 is Shot and bit 7 is Jump. Preparation reads the Shot bit only. | `04:8886`, `04:88CD`, `04:88E1`, `04:8996`, `04:89BC` |
| Player direct page (D=$09D8) | +$4E | 1 | Action-local byte. Slide stores the fixed wall side. Kick repurposes it for a four-to-underflow preparation count and then eight-to-zero active count. | `04:884E`, `04:887E`, `04:889C`, `04:8922`, `04:8978`, `04:89AD`, `04:89D4` |
| Player direct page (D=$09D8) | +$4F | 1 | Retained wall direction with bit 6 encoding the side. The kick request writes Y XOR $40 and initialization copies it to +$69. | `04:8856`, `04:89C4`, `04:A786` |
| Player direct page (D=$09D8) | +$50 | 1 | Signed pose countdown. Negative values bypass decrement. Crossing from zero to $FF triggers the alternate selector path. | `04:A5DC`, `04:A5E0`, `04:A617`, `04:A61B` |
| Player direct page (D=$09D8) | +$55 | 1 | Cleared by both wall requests. The fast launch path writes $10 with an 8-bit index register. | `04:88B3`, `04:A77F`, `04:A78F` |
| Player direct page (D=$09D8) | +$56 | 1 | Nonzero enables the faster $0375 impulse when +$6C is also zero. The general controller decrements nonzero values at $04:81FE. | `04:8862`, `04:88A9` |
| Player direct page (D=$09D8) | +$59 | 1 | A nonzero value also enters the shot helper without requiring a new Shot edge. Further checks remain inside that helper. | `04:8882`, `04:88C9`, `04:8992` |
| Player direct page (D=$09D8) | +$5C | 2 | Unsigned horizontal speed magnitude used before direction is applied. | `04:88B8` |
| Player direct page (D=$09D8) | +$5E | 1 | Combined contact mask. The player entry combines +$2B and +$2C at $04:800E. Bits 0 and 1 encode sides, bit 2 floor and bit 3 ceiling. | `04:857B`, `04:88D8`, `04:89DC`, `04:89E9` |
| Player direct page (D=$09D8) | +$61 | 2 | Saved slide Y speed, the word $FE00 on the reviewed action $12 path under DB=$06. | `04:8981`, `04:8A11`, `04:8A15` |
| Player direct page (D=$09D8) | +$69 | 1 | Current direction. Bit 6 is also the overflow bit when testing a 16-bit word at +$68. | `04:8858`, `04:88BA`, `04:8951`, `04:8955`, `04:8976`, `04:89B2` |
| Player direct page (D=$09D8) | +$6C | 1 | A nonzero value inhibits the fast kick launch. Both wall entry requests clear it. | `04:88AD`, `04:A781`, `04:A793` |
| Player direct page (D=$09D8) | +$6F | 1 | Pose-family selector bias. The $50 fallback maps slide base $1F to $6F and kick base $22 to $72. | `04:8879`, `04:8937`, `04:898D`, `04:A5E6`, `04:A624` |
| Player direct page (D=$09D8) | +$77 | 1 | Vertical slide hold counter initialized to eight. Nonzero on entry suppresses vertical motion for this visit, including the one reaching zero. | `04:8974`, `04:8A19`, `04:8A1D` |
| Player direct page (D=$09D8) | +$79 | 2 | Two adjacent bytes cleared by separate byte stores on kick and a single word store on slide. Their wider role is unresolved. | `04:8864`, `04:8866`, `04:8983` |
| Player direct page (D=$09D8) | +$81 | 1 | Set to one on specific contact-assisted kick paths. No normalization on the other paths is implied. | `04:88EE`, `04:88F0`, `04:89D2` |
| Player direct page (D=$09D8) | +$84 | 1 | Delay in kick substate $06, decremented until zero. | `04:8948` |
| Player direct page (D=$09D8) | +$8A | 1 | Nonzero bypasses exceptional wall code responses on the reviewed paths. | `04:890E`, `04:891B`, `04:89F6` |
| Player direct page (D=$09D8) | +$AD | 1 | Last selector submitted to the initializer, separate from the current script row. | `04:B8F4` |
| Player direct page (D=$09D8) | +$B8 | 1 | A nonzero value prevents ordinary fall from requesting a wall slide here. | `04:8573` |
| Player direct page (D=$09D8) | +$C2 | 1 | Bit 0 is set on both wall action initializations. Other bits are preserved by TSB. | `04:884A`, `04:8967` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:883C` | `44 88` | `04` | `04:8844` | `04:8839` | Kick displacement $00 selects initialization, then falls through into preparation. |
| `04:883E` | `7E 88` | `04` | `04:887E` | `04:8839` | Kick displacement $02 selects countdown and preparation pose service. |
| `04:8840` | `C9 88` | `04` | `04:88C9` | `04:8839` | Kick displacement $04 selects the active phase with ceiling and Jump checks. |
| `04:8842` | `48 89` | `04` | `04:8948` | `04:8839` | Kick displacement $06 selects the optional delay handler. |
| `04:895D` | `61 89` | `04` | `04:8961` | `04:895A` | Slide displacement $00 selects initialization and the first normal visit. |
| `04:895F` | `92 89` | `04` | `04:8992` | `04:895A` | Slide displacement $02 selects continued slide processing. |
| `04:8586` | `8D A7` | `04` | `04:A78D` | `04:8585` | Returning call to request a slide from the ordinary falling handler. |
| `04:889F` | `51 89` | `04` | `04:8951` | `04:889E` | First direction toggle before motion initialization. |
| `04:88C7` | `51 89` | `04` | `04:8951` | `04:88C6` | Tail transfer to the matching direction toggle after storing signed velocity. |
| `04:89A4` | `D9 A5` | `04` | `04:A5D9` | `04:89A3` | Service the moving pose before reading slide marker bit 6. |
| `04:89DA` | `7D A7` | `04` | `04:A77D` | `04:89D9` | Slide-to-kick request passes the opposite side in Y. |
| `04:A78B` | `00 B9` | `04` | `04:B900` | `04:A78A` | Common action setter for a kick request. |
| `04:A798` | `00 B9` | `04` | `04:B900` | `04:A797` | Same action setter for a slide request. |
| `04:B8F7` | `67 B9 04` | encoded | `04:B967` | `04:B8F6` | Long call to the selector initializer. |
| `04:B8FC` | `4A B9 04` | encoded | `04:B94A` | `04:B8FB` | Long call to the pose tick service. |
| `3F:8000` | `64 CB 3F` | encoded | `3F:CB64` | `04:B97C` | Animation set $00, first three-byte entry. The word is read at +0 and the bank byte separately at +2 by $04:B984. |
| `3F:8048` | `64 CB 3F` | encoded | `3F:CB64` | `04:B97C` | Animation set $18 has the same set base as $00. The index stride is three bytes. |
| `3F:80DE` | `74 CC 3F` | encoded | `3F:CC74` | `04:B97C` | Animation set $4A uses another base. Its relative selectors $1F, $22, $6F and $72 still reach the same wall rows as set $00. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:8573

Admit wall slide during ordinary fall.

```asm
; Source    M   X   Instruction       Interpretation
04:8573   8   8   LDA $B8           ; Nonzero +$B8 skips the request.
04:8575   8   8   BNE $04:8588
04:8577   8   8   LDA $37
04:8579   8   8   AND #$03          ; Keep held horizontal bits. BIT requires overlap with the contact mask.
04:857B   8   8   BIT $5E
04:857D   8   8   BEQ $04:8588      ; No matching side goes straight to the remainder of the fall update.
04:857F   8   8   LDA $2D
04:8581   8   8   CMP #$36          ; Contact code $36 excludes sliding even with a matching side.
04:8583   8   8   BEQ $04:8588
04:8585   8   8   JSR $A78D         ; Request action $12 through a returning call. Execution continues at $8588 in the same fall update.
```

### 04:8837

Dispatch action $10 by kick substate.

```asm
; Source    M   X   Instruction       Interpretation
04:8837   8   8   LDX $03           ; Use +$03 as a byte displacement, with four word entries at offsets $00,$02,$04,$06.
04:8839   8   8   JMP ($883C,X)     ; The indirect jump stays in the program bank.
```

### 04:8844

Latch the kick direction and establish the first pose.

```asm
; Source    M   X   Instruction       Interpretation
04:8844   8   8   LDA #$02
04:8846   8   8   STA $03           ; Select preparation phase $02.
04:8848   8   8   LDA #$01
04:884A   8   8   TSB $C2           ; Set bit 0 without clearing other bits in +$C2.
04:884C   8   8   LDA #$04
04:884E   8   8   STA $4E           ; Start the countdown at four. This same update reaches DEC at $887E.
04:8850   8   8   LDA #$08
04:8852   8   8   JSL $01802B       ; Call the shared service with command $08.
04:8856   8   8   LDA $4F
04:8858   8   8   STA $69           ; Copy the retained wall side into current facing.
04:885A   8   8   LDA $36
04:885C   8   8   BIT #$80
04:885E   8   8   BEQ $04:8864      ; If +$36 bit 7 is clear, preserve the existing +$56 counter.
04:8860   8   8   LDA #$10
04:8862   8   8   STA $56           ; Seed the fast-kick eligibility counter with $10 when the bit was set.
04:8864   8   8   STZ $79           ; Clear the two adjacent bytes +$79 and +$7A.
04:8866   8   8   STZ $7A
04:8868   8   8   JSR $A63C         ; Prepare the player animation set using the current variant.
04:886B   8   8   LDA $11
04:886D   8   8   AND #$3F
04:886F   8   8   ORA $69           ; Rebuild the upper orientation bits from +$69 while preserving the low six bits.
04:8871   8   8   STA $11
04:8873   8   8   JSR $B5FB         ; Try the secondary slot setup. Its return path restores 8-bit registers.
04:8876   8   8   LDA #$22
04:8878   8   8   CLC
04:8879   8   8   ADC $6F           ; Add the pose-family bias to $22.
04:887B   8   8   JSR $B8F4         ; Select the kick script, then fall through into its preparation tick.
```

### 04:887E

Count down preparation and service the kick pose.

```asm
; Source    M   X   Instruction       Interpretation
04:887E   8   8   DEC $4E           ; Decrement first. Values 3,2,1,0 stay here, then $FF launches.
04:8880   8   8   BMI $04:8896      ; Underflow bypasses both the shot and pose servicing below.
04:8882   8   8   LDA $59
04:8884   8   8   BNE $04:888C      ; Nonzero +$59 also enters the shot helper.
04:8886   8   8   LDA $3B
04:8888   8   8   BIT #$40          ; Only the $40 shot bit of +$3B is checked in this phase.
04:888A   8   8   BEQ $04:8891
04:888C   8   8   LDA #$22
04:888E   8   8   JSR $A407         ; Use the preparation-specific shot routine with base $22.
04:8891   8   8   LDA #$72
04:8893   8   8   JMP $A617         ; Tail-call the pose service with fallback $72. This phase never probes Jump or calls the motion integrator.
```

### 04:8896

Install launch speed with a temporary reversal of facing.

```asm
; Source    M   X   Instruction       Interpretation
04:8896   8   8   LDA #$04
04:8898   8   8   STA $03           ; Select active kick phase $04.
04:889A   8   8   LDA #$08
04:889C   8   8   STA $4E           ; Initialize eight active visits.
04:889E   8   8   JSR $8951         ; Toggle +$69 bit 6 so the horizontal impulse points away from the wall.
04:88A1   8   8   JSR $AF67         ; Load the action $10 motion record. Under DB=$06, $B272 + 3*$10 = $B2A2 supplies X=$0178, Y=$0553 and gravity $40.
04:88A4   8   8   REP #$20          ; Widen A only. The following LDX and STX are byte operations.
04:88A6  16   8   LDA #$0178
04:88A9  16   8   LDX $56
04:88AB  16   8   BEQ $04:88B8      ; A zero +$56 keeps the ordinary $0178 magnitude.
04:88AD  16   8   LDX $6C
04:88AF  16   8   BNE $04:88B8      ; Nonzero +$6C also suppresses the faster impulse.
04:88B1  16   8   LDX #$10
04:88B3  16   8   STX $55           ; On the fast branch, write byte $10 to +$55 and choose $0375.
04:88B5  16   8   LDA #$0375
04:88B8  16   8   STA $5C           ; Store unsigned magnitude before applying direction.
04:88BA  16   8   BIT $68           ; 16-bit BIT uses bit 14 of +$68..+$69, namely bit 6 of +$69.
04:88BC  16   8   BVS $04:88C2      ; Set V keeps the positive value. Otherwise complement and increment to negate.
04:88BE  16   8   EOR #$FFFF
04:88C1  16   8   INC A
04:88C2  16   8   STA $1A           ; Commit signed Q8 horizontal velocity.
04:88C4  16   8   SEP #$20
04:88C6   8   8   JMP $8951         ; Restore facing via the same toggle and return without integration.
```

### 04:88C9

Check shot and ceiling before another kick.

```asm
; Source    M   X   Instruction       Interpretation
04:88C9   8   8   LDA $59
04:88CB   8   8   BNE $04:88D3      ; Retained shot state also enters the shot path.
04:88CD   8   8   LDA $3B
04:88CF   8   8   BIT #$40
04:88D1   8   8   BEQ $04:88D8      ; Skip shooting if neither +$59 nor fresh Shot is present.
04:88D3   8   8   LDA #$22
04:88D5   8   8   JSR $A32F         ; Use the active-shot helper with base $22.
04:88D8   8   8   LDA $5E
04:88DA   8   8   BIT #$08          ; Test ceiling bit $08 of the combined contact byte.
04:88DC   8   8   BEQ $04:88E1
04:88DE   8   8   JMP $A75B         ; Ceiling contact requests fall before any fresh Jump test.
```

### 04:88E1

Handle a fresh Jump against a latched contact.

```asm
; Source    M   X   Instruction       Interpretation
04:88E1   8   8   LDA $3B
04:88E3   8   8   BIT #$80          ; Fresh Jump is tested only in active phase $04 here.
04:88E5   8   8   BEQ $04:8922      ; Without an edge, proceed to the active countdown.
04:88E7   8   8   LDA $2C
04:88E9   8   8   BPL $04:88F5      ; A clear sign bit routes through the geometric probes.
04:88EB   8   8   AND #$40          ; Otherwise isolate the direction bit into Y.
04:88ED   8   8   TAY
04:88EE   8   8   STZ $81           ; Clear then increment +$81 to one.
04:88F0   8   8   INC $81
04:88F2   8   8   JMP $A77D         ; Request another kick without decrementing +$4E.
```

### 04:88F5

Resolve headroom, side contact and exceptional tile results.

```asm
; Source    M   X   Instruction       Interpretation
04:88F5   8   8   JSL $04C988       ; Check headroom. Carry set skips the side probe.
04:88F9   8   8   BCS $04:8922
04:88FB   8   8   JSL $04CA52       ; Probe the two sides. Carry clear keeps the current kick running.
04:88FF   8   8   BCC $04:8922
04:8901   8   8   CMP #$3E
04:8903   8   8   BEQ $04:890E      ; Code $3E has its own response when +$8A is zero.
04:8905   8   8   CMP #$3F
04:8907   8   8   BEQ $04:891B      ; Code $3F has a second exceptional response.
04:8909   8   8   BVC $04:890B      ; The branch displacement is zero. Either overflow result reaches the same JMP.
04:890B   8   8   JMP $A77D         ; Accept the probe direction in Y and request another kick.
```

### 04:890E

Route active kick contact $3E.

```asm
; Source    M   X   Instruction       Interpretation
04:890E   8   8   LDA $8A
04:8910   8   8   BNE $04:890B      ; Nonzero +$8A falls back to the ordinary kick request.
04:8912   8   8   LDA #$02
04:8914   8   8   STA $26           ; Write response value $02 before calling the special handler.
04:8916   8   8   JSL $04D06F       ; Run the $3E handler and return without the normal kick tick.
04:891A   8   8   RTS
```

### 04:891B

Route active kick contact $3F.

```asm
; Source    M   X   Instruction       Interpretation
04:891B   8   8   LDA $8A
04:891D   8   8   BNE $04:890B      ; Nonzero +$8A again selects the ordinary kick request.
04:891F   8   8   JMP $A85D         ; Otherwise transfer to the branch selecting action $0C.
```

### 04:8922

Expire the active kick or continue airborne with held Jump.

```asm
; Source    M   X   Instruction       Interpretation
04:8922   8   8   DEC $4E           ; Only the ordinary path consumes an active tick.
04:8924   8   8   BNE $04:8940      ; Nonzero remainder selects movement at $8940.
04:8926   8   8   LDA $37
04:8928   8   8   BIT #$80          ; Check held Jump, distinct from the fresh edge at $88E1.
04:892A   8   8   BEQ $04:893D      ; A released Jump exits to fall.
04:892C   8   8   LDA #$06
04:892E   8   8   STA $02           ; Write action $06 directly, bypassing the usual substate reset.
04:8930   8   8   LDA #$02
04:8932   8   8   STA $03           ; Enter substate $02, skipping the air action initializer.
04:8934   8   8   LDA #$03
04:8936   8   8   CLC
04:8937   8   8   ADC $6F           ; Choose selector $03 plus the current pose-family bias.
04:8939   8   8   JSR $B8F4         ; Install the new airborne script. This expiry path returns without integration.
04:893C   8   8   RTS
```

### 04:893D

Release into falling action.

```asm
; Source    M   X   Instruction       Interpretation
04:893D   8   8   JMP $A75B         ; The fall helper selects action $08, clears +$03 and sets +$2F to $08.
```

### 04:8940

Advance an uninterrupted active kick.

```asm
; Source    M   X   Instruction       Interpretation
04:8940   8   8   JSR $B86C         ; Integrate through the gravity-aware motion wrapper. From a timer of eight, only remainders seven through one reach this call.
04:8943   8   8   LDA #$72
04:8945   8   8   JMP $A5D9         ; Service the pose with fallback base $72 after moving.
```

### 04:8948

Handle optional kick delay phase $06.

```asm
; Source    M   X   Instruction       Interpretation
04:8948   8   8   DEC $84           ; Decrement the separate +$84 countdown.
04:894A   8   8   BNE $04:8950      ; Stay in phase $06 until the result is zero.
04:894C   8   8   LDA #$04
04:894E   8   8   STA $03           ; Return to active phase $04 on zero without moving here.
04:8950   8   8   RTS
```

### 04:8951

Toggle the direction bit used to sign the launch velocity.

```asm
; Source    M   X   Instruction       Interpretation
04:8951   8   8   LDA $69
04:8953   8   8   EOR #$40          ; Invert only bit 6.
04:8955   8   8   STA $69           ; Two invocations around the speed setup restore the original +$69.
04:8957   8   8   RTS
```

### 04:8958

Dispatch action $12 by slide substate.

```asm
; Source    M   X   Instruction       Interpretation
04:8958   8   8   LDX $03           ; Load +$03. The table has two word entries at displacements $00 and $02.
04:895A   8   8   JMP ($895D,X)     ; Jump within bank $04 to setup or continued contact.
```

### 04:8961

Cache slide speed and select the first slide pose.

```asm
; Source    M   X   Instruction       Interpretation
04:8961   8   8   LDA #$02
04:8963   8   8   STA $03           ; Set continued slide phase $02.
04:8965   8   8   LDA #$01
04:8967   8   8   TSB $C2           ; Set bit 0 of +$C2, also set on kick entry.
04:8969   8   8   LDA #$12
04:896B   8   8   JSL $01802B       ; Call the shared service with command $12.
04:896F   8   8   JSR $AF67         ; The action $12 record at DB=$06, $B272+3*$12=$B2A8 supplies X magnitude $0100, Y=$FE00 and gravity zero.
04:8972   8   8   LDA #$08
04:8974   8   8   STA $77           ; Arm eight visits with suppressed vertical speed.
04:8976   8   8   LDA $69
04:8978   8   8   STA $4E           ; Store the original wall side in +$4E before animation can change facing.
04:897A   8   8   JSR $B905         ; Restore the ordinary $0178 magnitude at +$5C.
04:897D   8   8   REP #$20          ; The speed copy and the following zero store both span two bytes.
04:897F  16   8   LDA $1C
04:8981  16   8   STA $61           ; Save signed vertical velocity at +$61..+$62.
04:8983  16   8   STZ $79           ; Clear +$79..+$7A together.
04:8985  16   8   SEP #$20
04:8987   8   8   JSR $A63C         ; Prepare the player animation set.
04:898A   8   8   LDA #$1F
04:898C   8   8   CLC
04:898D   8   8   ADC $6F           ; Add the pose-family bias to base $1F.
04:898F   8   8   JSR $B8F4         ; Install the slide script, then immediately run its first continued tick.
```

### 04:8992

Advance slide animation before deriving facing and evaluating Jump.

```asm
; Source    M   X   Instruction       Interpretation
04:8992   8   8   LDA $59
04:8994   8   8   BNE $04:899C      ; A retained shot request also selects the shooting path.
04:8996   8   8   LDA $3B
04:8998   8   8   BIT #$40
04:899A   8   8   BEQ $04:89A1      ; Otherwise require the fresh Shot bit.
04:899C   8   8   LDA #$1F
04:899E   8   8   JSR $A32F         ; Offer the slide base $1F to the active-shot helper.
04:89A1   8   8   LDA #$6F
04:89A3   8   8   JSR $A5D9         ; Service the animation first with fallback base $6F.
04:89A6   8   8   LDA $0F
04:89A8   8   8   AND #$40          ; Extract only bit 6 of the updated animation flags.
04:89AA   8   8   STA $0000         ; Save the marker temporarily in absolute scratch $0000.
04:89AD   8   8   LDA $4E
04:89AF   8   8   EOR $0000         ; XOR the marker with the retained wall side, independent of previous facing.
04:89B2   8   8   STA $69           ; Write the new logical facing without changing +$4E.
04:89B4   8   8   LDA $11
04:89B6   8   8   AND #$3F
04:89B8   8   8   ORA $69
04:89BA   8   8   STA $11           ; Mirror it into the orientation bits while retaining the lower six bits.
04:89BC   8   8   LDA $3B
04:89BE   8   8   BIT #$80          ; Fresh Jump has priority over floor and side-loss checks below.
04:89C0   8   8   BEQ $04:89DC      ; Without Jump, proceed to ordinary contact checks.
04:89C2   8   8   LDA $4E
04:89C4   8   8   STA $4F           ; Write the original side before calling the side probe.
04:89C6   8   8   JSL $04CA52       ; Probe contact. This path does not branch on its returned carry.
04:89CA   8   8   LDA $2C
04:89CC   8   8   BIT #$03
04:89CE   8   8   BEQ $04:89D4      ; If neither low contact bit is present, leave +$81 untouched.
04:89D0   8   8   LDA #$01
04:89D2   8   8   STA $81           ; Otherwise set +$81 to one.
04:89D4   8   8   LDA $4E
04:89D6   8   8   EOR #$40          ; Prepare Y as stored side XOR $40. The receiving helper inverts it again.
04:89D8   8   8   TAY
04:89D9   8   8   JMP $A77D         ; Request kick action $10 without running the slide movement tail.
```

### 04:89DC

Exit on floor contact when Jump did not intervene.

```asm
; Source    M   X   Instruction       Interpretation
04:89DC   8   8   LDA $5E
04:89DE   8   8   BIT #$04          ; Floor bit $04 precedes the horizontal contact test.
04:89E0   8   8   BEQ $04:89E5
04:89E2   8   8   JMP $A6EA         ; Route to the grounded reset path.
```

### 04:89E5

Require sustained side contact.

```asm
; Source    M   X   Instruction       Interpretation
04:89E5   8   8   LDA $37
04:89E7   8   8   AND #$03          ; Keep held horizontal bits only.
04:89E9   8   8   BIT $5E
04:89EB   8   8   BEQ $04:89F3      ; No overlap with contact bits requests fall.
04:89ED   8   8   LDA $2D
04:89EF   8   8   CMP #$36
04:89F1   8   8   BNE $04:89F6      ; A matching side still fails for contact code $36.
04:89F3   8   8   JMP $A75B         ; Exit via the falling action helper.
```

### 04:89F6

Check special wall material $3E.

```asm
; Source    M   X   Instruction       Interpretation
04:89F6   8   8   LDA $8A
04:89F8   8   8   BNE $04:8A11      ; Nonzero +$8A bypasses both special material checks.
04:89FA   8   8   JSR $B513         ; Sample the wall-side location using the +$4F direction test.
04:89FD   8   8   CMP #$3E
04:89FF   8   8   BNE $04:8A0A      ; Other results continue to the $3F comparison.
04:8A01   8   8   LDA #$02
04:8A03   8   8   STA $26           ; Set response byte $26 to $02.
04:8A05   8   8   JSL $04D06F       ; Call the special response and return without normal integration.
04:8A09   8   8   RTS
```

### 04:8A0A

Check special wall material $3F.

```asm
; Source    M   X   Instruction       Interpretation
04:8A0A   8   8   CMP #$3F
04:8A0C   8   8   BNE $04:8A11      ; Any other result proceeds to ordinary movement.
04:8A0E   8   8   JMP $A85D         ; Transfer to the special action $0C request.
```

### 04:8A11

Restore the cached vertical speed and impose the initial slide delay.

```asm
; Source    M   X   Instruction       Interpretation
04:8A11   8   8   LDA $61
04:8A13   8   8   STA $1C           ; Restore low velocity byte.
04:8A15   8   8   LDA $62
04:8A17   8   8   STA $1D           ; Restore high velocity byte.
04:8A19   8   8   LDA $77
04:8A1B   8   8   BEQ $04:8A23      ; A zero counter keeps the restored velocity.
04:8A1D   8   8   DEC $77           ; If positive on entry, consume a tick and clear both velocity bytes even when the decrement reaches zero.
04:8A1F   8   8   STZ $1C
04:8A21   8   8   STZ $1D           ; The ninth uninterrupted normal slide visit is the first retaining $FE00, or two pixels downward in positive-up Q8.
04:8A23   8   8   JSR $B871         ; Integrate stored velocity through $02:D78E. Only the vertical component was suppressed.
04:8A26   8   8   JMP $B3C4         ; Transfer to the secondary effect checks after integration.
```

### 04:A5D9

Return a moving slide or active kick to the matching fallback frame.

```asm
; Source    M   X   Instruction       Interpretation
04:A5D9   8   8   STA $0000         ; Save the fallback selector base, $6F for slide or $72 for kick.
04:A5DC   8   8   LDA $50
04:A5DE   8   8   BMI $04:A5FD      ; Negative +$50 skips the countdown and keeps the current script.
04:A5E0   8   8   DEC $50
04:A5E2   8   8   BPL $04:A5FD      ; Skip replacement while the decremented value remains nonnegative.
04:A5E4   8   8   LDA #$50
04:A5E6   8   8   STA $6F           ; On underflow, restore the default pose-family bias $50.
04:A5E8   8   8   LDA $13
04:A5EA   8   8   STA $0001         ; Save the current duration counter.
04:A5ED   8   8   LDA $0F
04:A5EF   8   8   AND #$0F          ; Use the low four marker bits as the phase within the pose sequence.
04:A5F1   8   8   CLC
04:A5F2   8   8   ADC $0000         ; Add that phase to the saved fallback selector base.
04:A5F5   8   8   JSR $B8F4         ; Install the matching fallback script entry.
04:A5F8   8   8   LDA $0001
04:A5FB   8   8   STA $13           ; Restore the old duration, avoiding a restart of this frame.
04:A5FD   8   8   JMP $B8FB         ; Advance once after preserving or replacing the active script.
```

### 04:A617

Handle kick preparation pose expiry separately.

```asm
; Source    M   X   Instruction       Interpretation
04:A617   8   8   LDX $50
04:A619   8   8   BMI $04:A627      ; A negative counter goes to the ordinary tick path.
04:A61B   8   8   DEC $50
04:A61D   8   8   BPL $04:A627      ; A nonnegative result after decrement also goes to that path.
04:A61F   8   8   JSR $B8F4         ; On underflow use the supplied selector $72 directly, without adding a phase.
04:A622   8   8   LDA #$50
04:A624   8   8   STA $6F           ; Restore the $50 bias, then return without the ordinary animation tick.
04:A626   8   8   RTS
```

### 04:A627

Continue the usual preparation pose tick.

```asm
; Source    M   X   Instruction       Interpretation
04:A627   8   8   JMP $B8FB         ; All other preparation visits advance through the shared animation tick.
```

### 04:A77D

Request a kick and retain its direction.

```asm
; Source    M   X   Instruction       Interpretation
04:A77D   8   8   SEP #$30          ; Normalize A and indices to eight bits.
04:A77F   8   8   STZ $55           ; Clear +$55 and +$6C before setting the next action.
04:A781   8   8   STZ $6C
04:A783   8   8   TYA
04:A784   8   8   EOR #$40          ; Convert the low byte of Y to the stored wall direction by toggling bit 6.
04:A786   8   8   STA $4F           ; Retain that direction in +$4F.
04:A788   8   8   LDA #$10
04:A78A   8   8   JMP $B900         ; The common setter writes $10 to +$02, zeroes +$03 and returns.
```

### 04:A78D

Request a wall slide.

```asm
; Source    M   X   Instruction       Interpretation
04:A78D   8   8   SEP #$30          ; Normalize A and indices to eight bits.
04:A78F   8   8   STZ $55           ; Clear +$55, +$2F and +$6C.
04:A791   8   8   STZ $2F
04:A793   8   8   STZ $6C
04:A795   8   8   LDA #$12
04:A797   8   8   JMP $B900         ; The common setter writes action $12 and substate zero, returning to the caller.
```

### 04:B8F4

Record and initialize a selector.

```asm
; Source    M   X   Instruction       Interpretation
04:B8F4   8   8   STA $AD           ; Keep the chosen selector in +$AD.
04:B8F6   8   8   JSL $04B967       ; Initialize its pose pointer, duration, marker and image.
04:B8FA   8   8   RTS
```

### 04:B8FB

Advance the selected script.

```asm
; Source    M   X   Instruction       Interpretation
04:B8FB   8   8   JSL $04B94A       ; Use the player animation countdown service.
04:B8FF   8   8   RTS
```

### 04:B94A

Tick the current pose and follow the end marker when present.

```asm
; Source    M   X   Instruction       Interpretation
04:B94A   8   8   PHP               ; Save status and DB for the common epilogue.
04:B94B   8   8   PHB
04:B94C   8   8   SEP #$30
04:B94E   8   8   DEC $13           ; Decrement the byte duration before testing it.
04:B950   8   8   BNE $04:B9AF      ; A nonzero result leaves the marker and image unchanged.
04:B952   8   8   LDA #$3F
04:B954   8   8   PHA
04:B955   8   8   PLB               ; Use bank $3F for subsequent indirect reads.
04:B956   8   8   REP #$21          ; Set 16-bit A and clear carry. The index registers remain 8-bit.
04:B958  16   8   LDA $14
04:B95A  16   8   ADC #$0003        ; A normal entry is three bytes long.
04:B95D  16   8   LDY $0F
04:B95F  16   8   BPL $04:B998      ; If bit 7 of the old flags is clear, read the next entry directly.
04:B961  16   8   STA $14           ; Otherwise store the address immediately after the entry.
04:B963  16   8   ADC ($14)         ; Add the little-endian relative displacement found there, with the carry from the preceding addition. The reviewed rows do not wrap before this read.
04:B965  16   8   BRA $04:B998      ; Rejoin the common entry loader with the resolved address in A.
```

### 04:B967

Resolve the pose-family pointer and load a duration, marker and image.

```asm
; Source    M   X   Instruction       Interpretation
04:B967   8   8   PHP
04:B968   8   8   PHB
04:B969   8   8   REP #$30          ; Set A and index widths to 16 bits for the table arithmetic.
04:B96B  16  16   STA $000E         ; Preserve the selector. Only its low byte is used below.
04:B96E  16  16   LDA $16
04:B970  16  16   AND #$00FF        ; Use the low byte of +$16 as a zero-extended animation set index.
04:B973  16  16   STA $000C
04:B976  16  16   ASL A
04:B977  16  16   CLC
04:B978  16  16   ADC $000C         ; Form three times the set index for a table of 24-bit pointers.
04:B97B  16  16   TAX
04:B97C  16  16   LDA $3F8000,X     ; Read the word of the selected set pointer. Sets $00 and $18 share $3F:CB64, while set $4A uses $3F:CC74.
04:B980  16  16   STA $14           ; Temporarily store that set base in +$14.
04:B982  16  16   SEP #$20
04:B984   8  16   LDA $3F8002,X     ; Load the separate bank byte from the same three-byte entry.
04:B988   8  16   PHA
04:B989   8  16   PLB               ; Install that bank as DB for the indirect reads.
04:B98A   8  16   REP #$20
04:B98C  16  16   LDA $000E
04:B98F  16  16   AND #$00FF        ; The low selector byte is doubled for a little-endian displacement table.
04:B992  16  16   ASL A
04:B993  16  16   TAY
04:B994  16  16   LDA ($14),Y       ; Fetch the relative displacement. At $3F:CB64, selectors $1F and $22 resolve to $3F:D033 and $3F:D02B. Selectors $6F and $72 resolve to $3F:D020 and $3F:D018.
04:B996  16  16   ADC $14           ; Add the set base. ASL of a zero-extended byte left carry clear.
04:B998  16  16   STA $14           ; Commit the resolved script address. The tick path also enters here with 16-bit A but 8-bit indices.
04:B99A  16  16   SEP #$30          ; Normalize both register widths before reading a row.
04:B99C   8   8   LDA ($14)
04:B99E   8   8   STA $13           ; Row byte zero supplies the duration countdown.
04:B9A0   8   8   LDY #$01
04:B9A2   8   8   LDA ($14),Y
04:B9A4   8   8   STA $0F           ; Row byte one supplies the marker. Both slide families carry $00, $41, $C2, changing facing after the first entry.
04:B9A6   8   8   INY
04:B9A7   8   8   LDA ($14),Y
04:B9A9   8   8   STA $17           ; Row byte two supplies the image index.
04:B9AB   8   8   LDA #$80
04:B9AD   8   8   TSB $17           ; Mark the image by setting its high bit.
04:B9AF   8   8   PLB               ; Restore the saved DB, then the caller's status.
04:B9B0   8   8   PLP
```

### 04:B9B1

Return to the pose service wrapper.

```asm
; Source    M   X   Instruction       Interpretation
04:B9B1   8   8   RTL               ; After PLP, the two byte-mode wrappers resume with their incoming widths.
```

## Sources

- `docs/parity/x3-presentation-checks.md`
- `docs/parity/x3-player-wait.md`
- `docs/parity/x3-player-wait-source.json`
- `docs/development/player-armors.md`

## Open questions

- Static control flow on the SHA-checked USA revision only. No new emulator trace, frame timing measurement or XSharp runtime comparison. Counts refer to uninterrupted visits to the indicated handler, excluding pauses and external state changes.
- The motion records use the player data-bank convention DB=$06 from the X3 wait receipt. This note does not trace every caller setting DB, all collision probe geometry, effects, shot eligibility, the special $3E/$3F responses or every writer of the flags.
- The handler for substate $06 is in the dispatch table. Its external activation and the reason for its delay remain open. The two stored wall directions have bit $40 clear or set on the traced path. No general contract for other bits or input remapping is assumed.

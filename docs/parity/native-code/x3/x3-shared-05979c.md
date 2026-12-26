# X3 — Sigma phase changes, the odd palette boundary and the virus handoff

$05:979C (headerless file offset $02979C). The first death reaches a separate 128-color fade whose first target retains one old byte. The second takes its exit at the first positive marker. Neither is the ordinary stage victory. test_x3_sigma_defeat follows the two lethal hits independently through the next actor ID. This extends x3-event-20 and x3-actor-44 with queue, color, capacity and timing evidence.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| First body | +$1A | 4 | Signed velocity words, both zeroed on lethal contact. | `05:955B`, `05:955D`, `05:955F`, `05:9561` |
| First body | +$1E | 1 | Jump acceleration survives contact. The sample uses $40. | `05:9646`, `05:9665` |
| First body | +$2F | 1 | Nonzero integrates and tests the floor after the hit. Jumping alone left this byte zero. | `05:973B`, `05:9750` |
| First body | +$3B | 1 | Death table byte offset. Writes two then four in one visit. Later values $0A and $0C select colors. | `05:9726`, `05:9762`, `05:9766`, `05:9795`, `05:97C6` |
| Both bodies | +$39 | 1 | Lead delay, 30 or 90. In form one the second seed of 30 survives the transition unchanged. | `05:975A`, `05:9799`, `05:9DC8`, `05:9E0D`, `05:9E38` |
| Both bodies | +$34 | 1 | First form needs a negative value. Kaiser advances at any nonzero value. | `05:978F`, `05:9DFE` |
| WRAM bank $7F | $CB40 | 256 | Saved BG colors. Copied to $C940 later when the resource job has retired. | `05:97A2`, `05:97A8`, `05:999D` |
| WRAM bank $7F | $C940 | 1 | Old low target byte preserved by the odd clear. It determines the first color together with a cleared high byte. | `05:97AC`, `05:97B2`, `05:97D4` |
| WRAM bank $7F | $C941 | 256 | Word stores at odd offsets clear through $CA40, including one byte beyond the 128-word target. | `05:97B2`, `05:97B8` |
| Shared WRAM | $0008 | 2 | 128 target words for $02:E016. C reports at least one mismatch on entry. | `05:97CE`, `05:97D4`, `05:97DA` |
| Shared WRAM | $0440 | 32 | Palette row loaded by $01:804A with X=$A0 and Y=$1C. Outside $0300..03FF and $0480..04FF. | `05:97E4`, `05:9E2A` |
| Kaiser | +$3A | 1 | Even death phases. The final phase retries until an enemy slot is available. | `05:9DAD`, `05:9E4E`, `05:9E58`, `05:9E75` |
| Shared WRAM | $0D08 | 3 | Three animation commands observed by the linked actors on the hit visit. | `05:9BD1`, `05:9BD6`, `05:9BDB` |
| Linked actor $44 | +$3E | 2 | Parent direct page. Positive marker suppresses drawing without clearing this record. | `07:8F2F`, `07:8F31`, `07:8F3A` |
| Shared WRAM | $00C1 | 1 | TM shadow. Kaiser writes $11 on leaving the sequence, even with the background override clear. | `05:9E04` |
| Shared WRAM | $1EA2 | 4 | Two BG2 displacement words forced to $8000 after 30 visits. | `05:9E1E`, `05:9E21` |
| Shared WRAM | $1F3F | 1 | Window bit seven blocks the release call. A full small pool leaves this bit clear in the supplied control. | `05:9E48`, `05:9E51`, `05:9E54` |
| Shared WRAM | $1F60 | 1 | Set by the newly created actor during the same scan when allocated above the old slot. | `05:9FBD` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `05:972B` | `3B 97` | `05` | `05:973B` | `05:9728` | Landing gate |
| `05:972D` | `64 97` | `05` | `05:9764` | `05:9728` | Intermediate assignment shared by fallthrough |
| `05:972F` | `6A 97` | `05` | `05:976A` | `05:9728` | Advance selector |
| `05:9731` | `70 97` | `05` | `05:9770` | `05:9728` | Clear three color bytes |
| `05:9733` | `83 97` | `05` | `05:9783` | `05:9728` | Wait then run the common sequence |
| `05:9735` | `9C 97` | `05` | `05:979C` | `05:9728` | Save colors and initialize target |
| `05:9737` | `C9 97` | `05` | `05:97C9` | `05:9728` | Converge and test for equality |
| `05:9739` | `EF 97` | `05` | `05:97EF` | `05:9728` | Replace ID in the same slot |
| `05:9DB2` | `C0 9D` | `05` | `05:9DC0` | `05:9DAF` | Set countdown |
| `05:9DB4` | `DA 9D` | `05` | `05:9DDA` | `05:9DAF` | Prepare color state |
| `05:9DB6` | `F2 9D` | `05` | `05:9DF2` | `05:9DAF` | Poll until marker one |
| `05:9DB8` | `10 9E` | `05` | `05:9E10` | `05:9DAF` | Move BG2 after 30 |
| `05:9DBA` | `3F 9E` | `05` | `05:9E3F` | `05:9DAF` | Request a message after 30 more |
| `05:9DBC` | `51 9E` | `05` | `05:9E51` | `05:9DAF` | Wait for release |
| `05:9DBE` | `5F 9E` | `05` | `05:9E5F` | `05:9DAF` | Create $60 or retry |
| `05:9526` | `36 D6 02` | encoded | `02:D636` | `05:9525` | Submit before contact. |
| `05:952A` | `74 CB 04` | encoded | `04:CB74` | `05:9529` | Test the first body. |
| `05:9570` | `CA D1 04` | encoded | `04:D1CA` | `05:956F` | Request player hold. |
| `05:9576` | `67 B9 04` | encoded | `04:B967` | `05:9575` | Install script zero. |
| `05:9589` | `4A B9 04` | encoded | `04:B94A` | `05:9588` | Tick the resulting image. |
| `05:9666` | `F8 D6 02` | encoded | `02:D6F8` | `05:9665` | Jump integration. |
| `05:9744` | `F7 C0 04` | encoded | `04:C0F7` | `05:9743` | Test the floor only on the gated path. |
| `05:978C` | `C9 E1 3F` | encoded | `3F:E1C9` | `05:978B` | Wait for a negative marker. |
| `05:97D5` | `16 E0 02` | encoded | `02:E016` | `05:97D4` | Use 128 color words. |
| `05:97E5` | `4A 80 01` | encoded | `01:804A` | `05:97E4` | Install the final row before the ID swap. |
| `05:9B5E` | `74 CB 04` | encoded | `04:CB74` | `05:9B5D` | Test the second body. |
| `05:9BA0` | `36 D6 02` | encoded | `02:D636` | `05:9B9F` | Submit after contact. |
| `05:9BE5` | `67 B9 04` | encoded | `04:B967` | `05:9BE4` | Install a combat script before damage. |
| `05:9DFB` | `C9 E1 3F` | encoded | `3F:E1C9` | `05:9DFA` | Leave on marker one. |
| `05:9E2B` | `4A 80 01` | encoded | `01:804A` | `05:9E2A` | Write the row before the task completes. |
| `05:9E49` | `B1 FC 02` | encoded | `02:FCB1` | `05:9E48` | Try to open the message. |
| `05:9E5B` | `EF D1 04` | encoded | `04:D1EF` | `05:9E5A` | Release player control. |
| `05:9E62` | `A7 D8 02` | encoded | `02:D8A7` | `05:9E61` | Check enemy capacity. |
| `05:9E72` | `28 D9 02` | encoded | `02:D928` | `05:9E71` | Clear old owner after allocation. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 05:9518

First form. The ordinary stage-13 slot starts combat with byte A and indexes, direct page at the body and DBR $06.

```asm
; Source    M   X   Instruction       Interpretation
05:9518   8   8   JSL $04D8D5
05:951C   8   8   JSL $02DF64
05:9520   8   8   LDX $02
05:9522   8   8   JSR ($958C,X)     ; The stationary test takes action zero. A separate control supplies action four and lets it move before the shot.
05:9525   8   8   JSL $02D636       ; Queue the slot address before examining the projectile.
05:9529   8   8   JSL $04CB74       ; Row $1F, column zero at one HP. $04:CF5C returns the lethal result with N set.
05:952D   8   8   BMI $05:954F
05:952F   8   8   BNE $05:953B
05:9531   8   8   LDA $27
05:9533   8   8   BEQ $05:954F      ; HP already zero can also take this path after a miss. The test requires a real overlap.
05:9535   8   8   JSL $04CB31
05:9539   8   8   BRA $05:9579
```

### 05:954F

First form, lethal path at t=0.

```asm
; Source    M   X   Instruction       Interpretation
05:954F   8   8   LDA #$04
05:9551   8   8   STA $01
05:9553   8   8   STZ $02
05:9555   8   8   STZ $03
05:9557   8   8   STZ $3B           ; Set the phase selector to zero independently of the two inner sequence bytes.
05:9559   8   8   STZ $34
05:955B   8   8   STZ $1A           ; Both velocity words become zero. Gravity and +$2F are left alone.
05:955D   8   8   STZ $1B
05:955F   8   8   STZ $1C
05:9561   8   8   STZ $1D
05:9563   8   8   LDA $38
05:9565   8   8   TSB $11
05:9567   8   8   LDY #$01
05:9569   8   8   LDA #$F6
05:956B   8   8   JSL $00856D
05:956F   8   8   JSL $04D1CA       ; Post $9E when the player is alive and not in the alternate equipment case.
05:9573   8   8   LDA #$00
05:9575   8   8   JSL $04B967       ; Select script zero on the already queued body.
05:9579   8   8   LDA $01
05:957B   8   8   STA $1F54
05:957E   8   8   LDA $02
05:9580   8   8   STA $1F55
05:9583   8   8   LDA $03
05:9585   8   8   STA $1F56
05:9588   8   8   JML $04B94A       ; One tick later the stationary fixture has group $B1, image zero, cursor $C8B3, marker $80 and timer $FE. The queue reader emits $12:C6F0.
```

### 05:9594

Idle on the left half of the supplied room.

```asm
; Source    M   X   Instruction       Interpretation
05:9594   8   8   LDA $05           ; Test only the sign of the low X byte. The left half sets bit six.
05:9596   8   8   BMI $05:959E
05:9598   8   8   LDA #$40
05:959A   8   8   TSB $11
05:959C   8   8   BRA $05:95A2
```

### 05:959E

Idle on the right, including the common countdown.

```asm
; Source    M   X   Instruction       Interpretation
05:959E   8   8   LDA #$40
05:95A0   8   8   TRB $11           ; X=$07D0 clears bit six before the fixture queues the body.
05:95A2   8   8   LDA $03
05:95A4   8   8   BNE $05:95AE
05:95A6   8   8   LDA #$3C
05:95A8   8   8   STA $39           ; The first visit seeds 60 and consumes one immediately.
05:95AA   8   8   INC $03
05:95AC   8   8   STZ $3B
05:95AE   8   8   LDA $3B
05:95B0   8   8   BNE $05:95B7
05:95B2   8   8   LDA $0A0D
05:95B5   8   8   BEQ $05:95B7      ; Both outcomes reach the same decrement.
05:95B7   8   8   DEC $39
05:95B9   8   8   BNE $05:95C1
05:95BB   8   8   LDA $36
05:95BD   8   8   STA $02           ; Only zero after decrement selects the next action.
05:95BF   8   8   STZ $03
05:95C1   8   8   RTS
```

### 05:962A

Controlled jumping action, first direction.

```asm
; Source    M   X   Instruction       Interpretation
05:962A   8   8   LDA #$02
05:962C   8   8   STA $03
05:962E   8   8   LDA #$06
05:9630   8   8   STA $1D           ; Seed upward speed $0600.
05:9632   8   8   STZ $1C
05:9634   8   8   LDA $11
05:9636   8   8   BIT #$40          ; Facing flag selects signed horizontal speed +4 or -4 pixels per update.
05:9638   8   8   BEQ $05:963E
05:963A   8   8   LDA #$04
05:963C   8   8   BRA $05:9640
```

### 05:963E

Other direction and gravity.

```asm
; Source    M   X   Instruction       Interpretation
05:963E   8   8   LDA #$FC
05:9640   8   8   STA $1B
05:9642   8   8   STZ $1A
05:9644   8   8   LDA #$40          ; Keep $40 in the low acceleration byte. This survives the lethal clear of both velocities.
05:9646   8   8   STA $1E
05:9648   8   8   STZ $1F
05:964A   8   8   STZ $3B
05:964C   8   8   LDA #$02
05:964E   8   8   JSL $04B967       ; Script two is selected without setting +$2F.
05:9652   8   8   RTS
```

### 05:9653

Advance the jump after the animation marker.

```asm
; Source    M   X   Instruction       Interpretation
05:9653   8   8   LDA $3B
05:9655   8   8   BNE $05:9665
05:9657   8   8   LDA $0F
05:9659   8   8   BPL $05:9682      ; The first marker restarts script two and increments +$3B.
05:965B   8   8   INC $3B
05:965D   8   8   STZ $3C
05:965F   8   8   LDA #$02
05:9661   8   8   JSL $04B967
05:9665   8   8   JSL $02D6F8       ; The fixture reaches X=1964, Y=2677 on its hit after nine earlier action visits.
05:9669   8   8   LDA $1D
05:966B   8   8   BPL $05:9682      ; The rising side bypasses the horizontal proximity test.
05:966D   8   8   LDY #$60
05:966F   8   8   JSL $02DA99
05:9673   8   8   BCS $05:967E
05:9675   8   8   LDA #$04
```

### 05:9726

Outer death dispatcher after the ordinary hit.

```asm
; Source    M   X   Instruction       Interpretation
05:9726   8   8   LDX $3B           ; Index by the byte in +$3B. These are even byte offsets in bank $05.
05:9728   8   8   JMP ($972B,X)
```

### 05:973B

The landing gate differs from being physically in the air.

```asm
; Source    M   X   Instruction       Interpretation
05:973B   8   8   LDA $2F
05:973D   8   8   BEQ $05:9752      ; The jumping example leaves +$2F zero and selects phase four at the same altitude on t=1.
05:973F   8   8   JSL $02D6F8
05:9743   8   8   JSL $04C0F7       ; A forced +$2F=1 runs collision each time. On t=18 it reaches the actual floor at Y=2719.
05:9747   8   8   LDA $2B
05:9749   8   8   BIT #$04          ; Only bit two authorizes progression.
05:974B   8   8   BNE $05:9750
05:974D   8   8   JMP $977F
```

### 05:9750

End of the landing gate and common 30-count setup.

```asm
; Source    M   X   Instruction       Interpretation
05:9750   8   8   STZ $2F           ; Clear the supplied gate on floor contact.
05:9752   8   8   LDA #$00
05:9754   8   8   JSL $04B967
05:9758   8   8   LDA #$1E
05:975A   8   8   STA $39           ; No count is spent yet.
05:975C   8   8   LDA $38
05:975E   8   8   TSB $11
05:9760   8   8   LDA #$02
05:9762   8   8   STA $3B
05:9764   8   8   LDA #$04
05:9766   8   8   STA $3B           ; Overwrite two with four before returning.
05:9768   8   8   BRA $05:977F
```

### 05:976A

Stationary t=2.

```asm
; Source    M   X   Instruction       Interpretation
05:976A   8   8   LDA #$06          ; Advance one phase with no countdown.
05:976C   8   8   STA $3B
05:976E   8   8   BRA $05:977F
```

### 05:9770

Stationary t=3.

```asm
; Source    M   X   Instruction       Interpretation
05:9770   8   8   STZ $00CB         ; Clear the three color bytes.
05:9773   8   8   STZ $00CC
05:9776   8   8   STZ $00CD
05:9779   8   8   LDA #$08
05:977B   8   8   STA $3B
05:977D   8   8   STA $0B           ; Keep the variant nonzero for completion of the shared sequence.
05:977F   8   8   JML $02D636
```

### 05:9783

Stationary t=4 through t=33.

```asm
; Source    M   X   Instruction       Interpretation
05:9783   8   8   LDA $39           ; The decrement to zero still returns through visibility.
05:9785   8   8   BEQ $05:978B
05:9787   8   8   DEC $39
05:9789   8   8   BRA $05:977F
```

### 05:978B

Wait through both positive and negative marker updates.

```asm
; Source    M   X   Instruction       Interpretation
05:978B   8   8   JSL $3FE1C9       ; First common update t=34, release t=94, task post t=95. With clock zero at contact the first moving smoke and burst are both t=96.
05:978F   8   8   LDA $34
05:9791   8   8   BPL $05:979B      ; At t=584 the slot leaves the image queue but marker one is nonnegative. The worker finishes after t=615. The actor observes $FF in $58 at t=616.
05:9793   8   8   LDA #$0A
05:9795   8   8   STA $3B           ; The value $FF in +$34 on t=676 finally selects the transition.
05:9797   8   8   LDA #$1E
05:9799   8   8   STA $39           ; This 30 is not spent by the palette phases.
05:979B   8   8   RTL
```

### 05:979C

Save the low 256 bytes of palette WRAM, then initialize an unaligned target.

```asm
; Source    M   X   Instruction       Interpretation
05:979C   8   8   REP #$30          ; At t=677 widen both operands. Preserve DBR around MVN.
05:979E  16  16   PHB
05:979F  16  16   LDX #$0300
05:97A2  16  16   LDY #$CB40
05:97A5  16  16   LDA #$00FF
05:97A8  16  16   MVN $00,$7F       ; A=$00FF copies 256 bytes from $00:0300 to $7F:CB40. MVN leaves DBR=$7F.
05:97AB  16  16   PLB               ; Restore $06 before later absolute accesses.
05:97AC  16  16   LDX #$00FF        ; X starts at $00FF, an odd offset.
05:97AF  16  16   LDA #$0000
05:97B2  16  16   STA $7FC940,X     ; Word stores cover $7F:C941..CA40 inclusive. The low byte at $7F:C940 survives. The low byte of the following row at $7F:CA40 is cleared.
05:97B6  16  16   DEX
05:97B7  16  16   DEX
05:97B8  16  16   BPL $05:97B2      ; On the final pair of decrements X wraps to $FFFF, N=1.
05:97BA  16  16   SEP #$30
05:97BC   8   8   LDA #$50
05:97BE   8   8   TSB $1F5F         ; Set mask $50 then clear the saved row byte. The timer remains 30.
05:97C1   8   8   STZ $1F57
05:97C4   8   8   LDA #$0C
05:97C6   8   8   STA $3B
05:97C8   8   8   RTL
```

### 05:97C9

Advance all three BGR555 components by one toward each target, once per update.

```asm
; Source    M   X   Instruction       Interpretation
05:97C9   8   8   REP #$30
05:97CB  16  16   LDA #$0080
05:97CE  16  16   STA $0008         ; 128 words from displacement zero.
05:97D1  16  16   LDX #$0000
05:97D4  16  16   JSL $02E016       ; $02:E016 counts equal words before writing. Any initial mismatch returns C=1 even if the last step reaches the target.
05:97D8  16  16   SEP #$30
05:97DA   8   8   BCS $05:97EE      ; Keep phase $0C until a whole visit starts equal.
05:97DC   8   8   REP #$10
05:97DE   8  16   LDX #$00A0
05:97E1   8  16   LDY #$001C
05:97E4   8  16   JSL $01804A       ; Byte A, word X=$00A0 and Y=$001C. The loader writes $0440..045F. This is outside both ranges restored by task $20.
05:97E8   8  16   SEP #$10
05:97EA   8   8   LDA #$0E
05:97EC   8   8   STA $3B           ; The fixture reaches black at t=696. The confirmation visit is t=697.
05:97EE   8   8   RTL
```

### 05:97EF

Convert in place on the next visit.

```asm
; Source    M   X   Instruction       Interpretation
05:97EF   8   8   LDA #$5F
05:97F1   8   8   STA $0A           ; With synthetic $0300=$4CA5, zero elsewhere in the low range and zero retained byte, the same active $0D18 becomes $5F on t=698.
05:97F3   8   8   STZ $01
05:97F5   8   8   STZ $02
05:97F7   8   8   STZ $03
05:97F9   8   8   STZ $0E           ; Clear visibility as well as the three primary dispatch bytes.
05:97FB   8   8   RTL
```

### 05:9986

Later Kaiser setup after resource completion. The original saved colors become the next targets.

```asm
; Source    M   X   Instruction       Interpretation
05:9986   8   8   LDA $0040
05:9989   8   8   BEQ $05:998C      ; Wait for slot $10 to retire. The test enters this phase directly with a completed job.
05:998B   8   8   RTL
```

### 05:998C

Prepare Kaiser target colors after slot completion.

```asm
; Source    M   X   Instruction       Interpretation
05:998C   8   8   LDA #$80
05:998E   8   8   TSB $1F5F
05:9991   8   8   REP #$30
05:9993  16  16   PHB
05:9994  16  16   LDX #$CB40
05:9997  16  16   LDY #$C940
05:999A  16  16   LDA #$00FF
05:999D  16  16   MVN $7F,$7F       ; Overwrite all of $7F:C940..CA3F, including the previously retained first byte.
05:99A0  16  16   LDX #$0480
05:99A3  16  16   LDY #$CAC0
05:99A6  16  16   LDA #$003F
05:99A9  16  16   MVN $00,$7F       ; Also save 64 bytes starting at $0480.
05:99AC  16  16   PLB
05:99AD  16  16   LDX #$001E
05:99B0  16  16   LDA $0480,X
05:99B3  16  16   STA $04A0,X       ; Duplicate the first of the two rows at $04A0.
05:99B6  16  16   DEX
05:99B7  16  16   DEX
05:99B8  16  16   BPL $05:99B0
05:99BA  16  16   SEP #$30
05:99BC   8   8   LDA #$01
05:99BE   8   8   STA $00A1
05:99C1   8   8   LDA #$04
05:99C3   8   8   STA $02
05:99C5   8   8   RTL
```

### 05:9ADA

Kaiser after the opening dialogue.

```asm
; Source    M   X   Instruction       Interpretation
05:9ADA   8   8   DEC $39
05:9ADC   8   8   BPL $05:9AF5
05:9ADE   8   8   LDA #$06
05:9AE0   8   8   STA $03
05:9AE2   8   8   LDA #$01
05:9AE4   8   8   TRB $36           ; Clear the child suppression bit.
05:9AE6   8   8   LDA #$06
05:9AE8   8   8   STA $12           ; Replace the setup queue selector $0C with six. The parent now queues a real pointer as well as all three linked records.
05:9AEA   8   8   LDA #$00
05:9AEC   8   8   STA $1F57
05:9AEF   8   8   LDA #$17
05:9AF1   8   8   JSL $04B967
05:9AF5   8   8   RTS
```

### 05:9B4D

Second form contact after the action and the clock-dependent shot check.

```asm
; Source    M   X   Instruction       Interpretation
05:9B4D   8   8   JSL $04D8D5
05:9B51   8   8   JSL $02DF64
05:9B55   8   8   LDX $02
05:9B57   8   8   JSR ($9BB6,X)     ; Dispatch the sampled action zero with its initial command triplet.
05:9B5A   8   8   JSR $9F10
05:9B5D   8   8   JSL $04CB74       ; Row $20, column one takes the lethal branch. Column zero takes the alternate $04:CF19 handler and leaves the body alive in the same setup.
05:9B61   8   8   BMI $05:9B83
05:9B63   8   8   BNE $05:9B6F
05:9B65   8   8   LDA $27
05:9B67   8   8   BEQ $05:9B83
05:9B69   8   8   JSL $04CB31       ; The miss path alone reaches the player-contact service here.
05:9B6D   8   8   BRA $05:9B9F
```

### 05:9BCF

Start the linked animation before scanning.

```asm
; Source    M   X   Instruction       Interpretation
05:9BCF   8   8   LDA #$08
05:9BD1   8   8   STA $0D08         ; Write commands 8, 12 and 1. The $44 records use offsets 4, 0 and 2 in allocation order.
05:9BD4   8   8   LDA #$0C
05:9BD6   8   8   STA $0D09
05:9BD9   8   8   LDA #$01
05:9BDB   8   8   STA $0D0A
05:9BDE   8   8   LDA #$02
05:9BE0   8   8   STA $03
05:9BE2   8   8   LDA #$18
05:9BE4   8   8   JSL $04B967       ; Script $18. There is no separate script selection in the following death branch.
05:9BE8   8   8   RTS
```

### 05:9B83

Second form, lethal path at t=0.

```asm
; Source    M   X   Instruction       Interpretation
05:9B83   8   8   LDA #$04
05:9B85   8   8   STA $01
05:9B87   8   8   STZ $02
05:9B89   8   8   STZ $03
05:9B8B   8   8   STZ $3A           ; Kaiser uses +$3A, unlike the first form.
05:9B8D   8   8   STZ $34
05:9B8F   8   8   LDA $38
05:9B91   8   8   TSB $11
05:9B93   8   8   LDY #$01
05:9B95   8   8   LDA #$F6
05:9B97   8   8   JSL $00856D
05:9B9B   8   8   JSL $04D1CA       ; Request player hold on this path too.
05:9B9F   8   8   JSL $02D636       ; Publish the slot after contact. The three later records see the new primary value four on the same pass.
05:9BA3   8   8   LDA $01
05:9BA5   8   8   STA $1F54
05:9BA8   8   8   LDA $02
05:9BAA   8   8   STA $1F55
05:9BAD   8   8   LDA $03
05:9BAF   8   8   STA $1F56
05:9BB2   8   8   JML $04B94A       ; Group $B3, image $28, cursor $CB30, marker zero and timer five after the tick. Four packed pointers are $12:D994, $12:D091, $12:D580 and $12:D613.
```

### 07:8F12

Linked record after copying the body position. X is the word-sized parent direct page.

```asm
; Source    M   X   Instruction       Interpretation
07:8F12   8  16   LDA $0001,X
07:8F15   8  16   CMP #$04
07:8F17   8  16   BNE $07:8F1B
07:8F19   8  16   STA $01           ; Each of the three $44 records inherits phase four after the hit.
07:8F1B   8  16   LDA #$39
07:8F1D   8  16   STA $11
07:8F1F   8  16   LDA $0036,X
07:8F22   8  16   BIT #$01          ; Bit zero in parent +$36 controls submission on this pass.
07:8F24   8  16   SEP #$10
07:8F26   8   8   BNE $07:8F2C
07:8F28   8   8   JSL $02D636
07:8F2C   8   8   RTS
```

### 07:8F2D

Linked record on further visits.

```asm
; Source    M   X   Instruction       Interpretation
07:8F2D   8   8   REP #$10
07:8F2F   8  16   LDX $3E
07:8F31   8  16   LDA $0034,X       ; Read the marker in the parent slot even on the pass when it is released.
07:8F34   8  16   REP #$10
07:8F36   8  16   BEQ $07:8F3B
07:8F38   8  16   BMI $07:8F3F      ; Marker one suppresses the image. These records remain allocated in the measured handoff.
07:8F3A   8  16   RTL
```

### 07:8F3B

Marker zero.

```asm
; Source    M   X   Instruction       Interpretation
07:8F3B   8  16   JML $02D636       ; Submit the linked record.
```

### 07:8F3F

Negative marker.

```asm
; Source    M   X   Instruction       Interpretation
07:8F3F   8  16   JML $02D928       ; Only a negative marker takes the cleanup path here.
```

### 05:9DAD

Death table indexed by +$3A.

```asm
; Source    M   X   Instruction       Interpretation
05:9DAD   8   8   LDX $3A           ; Every transition advances this byte independently from the shared sequence at +$02 and +$03.
05:9DAF   8   8   JMP ($9DB2,X)
```

### 05:9DC0

Kaiser t=1.

```asm
; Source    M   X   Instruction       Interpretation
05:9DC0   8   8   LDA #$F1
05:9DC2   8   8   JSL $00856D
05:9DC6   8   8   LDA #$5A
05:9DC8   8   8   STA $39           ; Set the 90-count delay.
05:9DCA   8   8   LDA $38
05:9DCC   8   8   TSB $11
05:9DCE   8   8   LDA #$02
05:9DD0   8   8   STA $3A
05:9DD2   8   8   STZ $1F1F         ; Clear both bytes of the boss pointer now. The first form retains it.
05:9DD5   8   8   STZ $1F20
05:9DD8   8   8   BRA $05:9DEE
```

### 05:9DDA

Kaiser t=2.

```asm
; Source    M   X   Instruction       Interpretation
05:9DDA   8   8   STZ $00CB         ; Clear the color components, set phase and variant four and set bit zero of $1F5D.
05:9DDD   8   8   STZ $00CC
05:9DE0   8   8   STZ $00CD
05:9DE3   8   8   LDA #$04
05:9DE5   8   8   STA $3A
05:9DE7   8   8   STA $0B
05:9DE9   8   8   LDA #$01
05:9DEB   8   8   TSB $1F5D
05:9DEE   8   8   JML $02D636
```

### 05:9DF2

Kaiser t=3..92.

```asm
; Source    M   X   Instruction       Interpretation
05:9DF2   8   8   LDA $39           ; Wait for zero on entry.
05:9DF4   8   8   BEQ $05:9DFA
05:9DF6   8   8   DEC $39
05:9DF8   8   8   BRA $05:9DEE
```

### 05:9DFA

Kaiser reacts to a positive marker without waiting for the shared sequence to finish.

```asm
; Source    M   X   Instruction       Interpretation
05:9DFA   8   8   JSL $3FE1C9       ; First common update t=93. Release t=153. Post t=154. The first burst is t=155 and the first moving smoke t=156 at the selected clock.
05:9DFE   8   8   LDA $34
05:9E00   8   8   BEQ $05:9E0F      ; Only zero keeps polling. On t=643 the common sequence sets marker one and stops normal submission.
05:9E02   8   8   LDA #$11
05:9E04   8   8   STA $00C1         ; Set TM shadow to $11. BG2 is disabled independently of the shared $1EAA test.
05:9E07   8   8   LDA #$06
05:9E09   8   8   STA $3A
05:9E0B   8   8   LDA #$1E
05:9E0D   8   8   STA $39           ; Start the first of two delays of 30.
05:9E0F   8   8   RTL
```

### 05:9E10

Kaiser moves both offsets before task $20 restores its colors.

```asm
; Source    M   X   Instruction       Interpretation
05:9E10   8   8   DEC $39
05:9E12   8   8   BNE $05:9E0F      ; Decrement before testing. The change occurs at t=673.
05:9E14   8   8   LDA #$01
05:9E16   8   8   TRB $1F5D
05:9E19   8   8   REP #$10
05:9E1B   8  16   LDX #$8000
05:9E1E   8  16   STX $1EA2         ; Write $8000 to both secondary offsets.
05:9E21   8  16   STX $1EA4
05:9E24   8  16   LDX #$00A0
05:9E27   8  16   LDY #$001C
05:9E2A   8  16   JSL $01804A       ; Write $0440..045F. Worker status is still five. Its restore follows t=674, before the t=675 actor pass.
05:9E2E   8  16   SEP #$10
05:9E30   8   8   LDA #$1B
05:9E32   8   8   JSL $0084BC       ; Only the command request is relevant. The fixture suppresses the transfer.
05:9E36   8   8   LDA #$1E
05:9E38   8   8   STA $39           ; Start the next 30.
05:9E3A   8   8   LDA #$08
05:9E3C   8   8   STA $3A
05:9E3E   8   8   RTL
```

### 05:9E3F

Message request t=703.

```asm
; Source    M   X   Instruction       Interpretation
05:9E3F   8   8   DEC $39
05:9E41   8   8   BNE $05:9E50
05:9E43   8   8   LDA #$1F
05:9E45   8   8   STA $0008
05:9E48   8   8   JSL $02FCB1       ; Request $1F from the small pool. A successful request sets $1F3F bit seven.
05:9E4C   8   8   LDA #$0A
05:9E4E   8   8   STA $3A           ; Advance even when the pool is full.
05:9E50   8   8   RTL
```

### 05:9E51

Await window release.

```asm
; Source    M   X   Instruction       Interpretation
05:9E51   8   8   LDA $1F3F
05:9E54   8   8   BMI $05:9E5E      ; A held mapped $80 and a grant each pass give 229 text admissions t=794..1022. The window clears bit seven after the actor at t=1072.
05:9E56   8   8   LDA #$0C
05:9E58   8   8   STA $3A
05:9E5A   8   8   JSL $04D1EF       ; At t=1073 request player release. The following player pass sees $80, with no victory action.
05:9E5E   8   8   RTL
```

### 05:9E5F

Reserve the virus actor before giving up the Kaiser slot.

```asm
; Source    M   X   Instruction       Interpretation
05:9E5F   8   8   REP #$10
05:9E61   8  16   JSL $02D8A7       ; Search 15 enemy records with word X. Z=1 selects the free slot.
05:9E65   8  16   BNE $05:9E75
05:9E67   8  16   INC $0000,X       ; Reserve $0E18 in the supplied order on t=1074, after the three linked records.
05:9E6A   8  16   LDA #$60
05:9E6C   8  16   STA $000A,X       ; Set ID $60 with the old parent still active.
05:9E6F   8  16   SEP #$10
05:9E71   8   8   JML $02D928       ; Clear parent header, inner states and visibility. Marker one in +$34 survives.
```

### 05:9E75

Full enemy pool.

```asm
; Source    M   X   Instruction       Interpretation
05:9E75   8  16   SEP #$10          ; Return in byte widths with +$3A=$0C. Retry allocation, not the dialogue.
05:9E77   8   8   RTL
```

### 05:9FAE

First virus visit on the same scan because the new slot is later.

```asm
; Source    M   X   Instruction       Interpretation
05:9FAE   8   8   REP #$20
05:9FB0  16   8   LDX #$3E
05:9FB2  16   8   STZ $0880,X       ; Clear 32 word entries.
05:9FB5  16   8   DEX
05:9FB6  16   8   DEX
05:9FB7  16   8   BPL $05:9FB2
05:9FB9  16   8   SEP #$20
05:9FBB   8   8   LDA #$FF
05:9FBD   8   8   STA $1F60         ; Set $1F60 to $FF.
05:9FC0   8   8   STZ $1F45
05:9FC3   8   8   STZ $1F4F
05:9FC6   8   8   LDA #$02
05:9FC8   8   8   STA $02           ; Advance to setup offset two, seen on t=1075. The next phase restores TM shadow $13 and sets offsets $80 and $48.
05:9FCA   8   8   RTL
```

## Sources

- `docs/parity/native-code/x3/x3-event-20.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-actor-44.md`
- `docs/parity/native-code/x3/x3-actor-4a.md`
- `docs/parity/native-code/x3/x3-boss-victory.md`
- `docs/parity/native-code/x3/x3-buster-hit.md`
- `docs/parity/native-code/x3/x3-pool-f527-2a.md`
- `docs/parity/native-code/x3/x3-service-02e016.md`
- `docs/parity/native-code/x3/x3-service-04c0f7.md`
- `docs/parity/native-code/x3/x3-shared-13e3bf.md`
- `docs/parity/native-code/x3/x3-shared-0096f6.md`
- `docs/parity/native-code/x3/x3-shared-3fe34a.md`
- `docs/parity/native-code/x3/x3-shared-3fe2fc.md`
- `docs/parity/native-code/x3/x3-shared-05a216.md`
- `docs/parity/native-code/x3/x3-service-00b1dc.md`
- `docs/bosses/X3.md`
- `XSharp.Bosses.X3/Module.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Sigma/CapSigma.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Sigma/KaiserSigma.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Sigma/SigmaVirus.cs`

## Open questions

- Regression. Run test_x3_sigma_defeat on the X3 USA image. The stage-13 foreground, camera (1792,2560), one remaining HP and clock zero are fixed. The two attacks share a supplied pellet rectangle, aimed at the center of each vulnerable box. The combat entry skips the opening dialogue, resource jobs and intermediate HP ticks. The tests use the ordinary hit service, enemy walkers and, for Kaiser, the effect pool. The text worker receives a grant on every visit. Slot $20 statuses are supplied from the independently exercised test_x3_banks3c_3f schedule.
- The first form queues through t=583. If retained $C940 is zero, each BGR555 channel of all 128 colors decrements toward black. For a maximum starting component m, the palette row is loaded at t=678+m and the ID changes at t=679+m. With $0300 zero and $C940=$45 the first color instead rises through $21,$42,$43,$44,$45. The same odd clear occurs in the Volt sequence at $3C:B641. Verify the incoming byte and live palette in a full stage-13 capture before assigning a universal frame count.
- The second form and all three $44 records queue through t=642. The final slot-$20 restore after t=674 concerns the common sequence only. The dialogue later touches palette RAM again. With held mapped $80 the request at t=703 leads to the first $60 visit at t=1074. With all 40 small records occupied at that request, the controlled tail reaches $60 on t=705. A full enemy pool instead keeps the parent alive. Test both pools independently.
- XSharp. docs/bosses/X3.md lists the Kaiser ID as unconfirmed. The observed CPU path connects the only placed $5E to a $5F with three linked $44 records, then to $60 with fixed CX4 preparation. The Sigma classes are shells in this checkout. Compare the pointer and timer boundaries before assigning an engine controller. The tests do not identify a rendered sprite from pixels, assert the untouched game clock at either hit, or time the final pursuit, escape or ending.

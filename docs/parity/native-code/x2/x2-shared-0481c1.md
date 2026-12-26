# X2 — Discrete launch solver at $04:81C1 and three velocity consumers

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. The three direct long calls use magnitudes $0680 for Scrambler, $0600 for Wire Sponge seeds and $0580 for Aclanda long head shots. The service replaces two target words with horizontal and vertical components, restores D and P and returns no success flag. The first angle byte $FF wraps to coefficient row zero. On a search, $04:82E2 increments each angle before indexing, so the first trial is row 33 and the final row is even, 2 through 64. The final direction is evaluated without a reachability test. A separate integer calculation matched all 50 Aclanda fixture rows but differed from 3 of 7 Scrambler and 7 of 8 Wire Sponge inline expectations. The latter two helpers use the angle itself instead of angle plus one after the fallback trial.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Solver scratch, D=$0000 | +$00 | 2 | Input target integer X. Replaced by trial X speed, then signed horizontal launch velocity in units of 1/256 pixel per update. Reload it after RTL. | `02:B301`, `03:DA64`, `29:B2BE`, `04:81D2`, `04:8307`, `04:830C`, `04:8252`, `02:B31E`, `03:DA81`, `29:B2F3` |
| Solver scratch, D=$0000 | +$02 | 2 | Input target integer Y. Replaced by the vertical coefficient product shifted right eight. The two projectiles treat the result as upward speed. The dive negates it. | `02:B307`, `03:DA6A`, `29:B2C4`, `04:81E4`, `04:8328`, `04:832D`, `02:B323`, `03:DA86`, `29:B2F9` |
| Solver scratch, D=$0000 | +$04 | 2 | Source integer X. Aclanda uses the displaced projectile position and the others use their own current X. | `02:B30C`, `03:DA6F`, `29:B2D8`, `04:81D5` |
| Solver scratch, D=$0000 | +$06 | 2 | Source integer Y. The head subtracts 51 pixels from its own coordinate before passing it. | `02:B311`, `03:DA74`, `29:B2E4`, `04:81E1` |
| Solver scratch, D=$0000 | +$08 | 2 | Launch magnitude in 8.8 units. The solver replaces it with an unsigned word shifted right five, then uses the low byte as the signed hardware scale. | `02:B317`, `03:DA7A`, `29:B2EA`, `04:81FE`, `04:8205`, `04:82F9`, `04:831A` |
| Solver scratch, D=$0000 | +$0A | 2 | Unsigned magnitude of the wrapped target X minus source X. Compared against the upper sixteen bits of the horizontal projection. | `04:81DF`, `04:8271` |
| Solver scratch, D=$0000 | +$0C | 2 | Magnitude of the adjusted signed vertical difference before XBA. The comparison with $0100 uses N, so the clamp includes the wrap behavior of a word subtraction. | `04:81E6`, `04:81E9`, `04:81EB`, `04:81F9` |
| Solver scratch, D=$0000 | +$0E | 2 | Byte-swapped vertical threshold. For magnitude $0100 the threshold is $0001. Equality ends the vertical count without an increment. | `04:81FB`, `04:81FC`, `04:828D`, `04:828F` |
| Solver scratch, D=$0000 | +$10 | 2 | Initial $FFFF. Only the low angle byte is subsequently read or written. Row = (angle + 1) & $FF. The fallback uses byte $FF, and five signed adjustments to 32 give an odd final byte from 1 to 63. | `04:81D0`, `04:821E`, `04:823B`, `04:82E0`, `04:82E2`, `04:82E5` |
| Solver scratch, D=$0000 | +$12 | 1 | Horizontal reversal flag. Only a negative target-minus-source X increments it. The final sign pass reads this byte at M8. | `04:81CB`, `04:81D9`, `04:8246`, `04:8248` |
| Solver scratch, D=$0000 | +$13 | 1 | Negative vertical-difference flag. The word increment overlaps +$14, but the low byte began at zero and each new flight trial clears +$14. | `04:81CB`, `04:81F3`, `04:8294`, `04:82CE` |
| Solver scratch, D=$0000 | +$14 | 2 | Count of steps strictly below threshold, replaced by twice floor(vertical speed / 64) plus the count for lower targets or minus it otherwise. Projection reads the signed low byte only. | `04:827D`, `04:8291`, `04:82D3`, `04:82D5`, `04:82DA`, `04:82DC`, `04:8261` |
| Solver scratch, D=$0000 | +$16 | 2 | Changing trial vertical speed. It starts at the pair value and changes by 64 per counted step. The original vertical component remains in +$02 for division. | `04:8283`, `04:8289`, `04:82A3`, `04:82B0`, `04:82B8` |
| Solver scratch, D=$0000 | +$18 | 1 | Search adjustment. Sixteen is shifted to eight, four, two, one and finally zero. A fallback bypass can leave this byte uninitialized. | `04:821A`, `04:8232`, `04:8239`, `04:823D`, `04:8241` |
| Solver scratch, D=$0000 | +$1A | 2 | Vertical impossibility marker cleared on every time trial. An upward subtraction borrow increments the word. The caller tests only the low byte before deciding whether to compare range. | `04:827F`, `04:82B5`, `04:820F`, `04:8226` |
| ROM bank $06 | $B332 | 260 | Sixty-five rows of four bytes, each holding little-endian horizontal and vertical Q13 words. The absolute indexed reads use DBR. No ROM pointer is stored in the table itself. | `00:803B`, `04:82E9`, `04:82ED`, `04:82F3`, `04:830E`, `04:8314` |
| Hardware registers | $211B | 2 | Signed word input at $211B supplied by two byte writes, then a signed byte multiplier through the final $211C write. Both velocity generation and the horizontal comparison use this sequence. | `04:8259`, `04:825E`, `04:8266`, `04:82F0`, `04:82F6`, `04:82FE`, `04:8311`, `04:8317`, `04:831F` |
| Hardware registers | $2134 | 3 | Read low product byte then retain bits 8 through 23. The reach test reads the upper two bytes together. The component writer reads them separately. | `04:8269`, `04:826E`, `04:8301`, `04:8304`, `04:8309`, `04:8322`, `04:8325`, `04:832A` |
| Hardware registers | $4204 | 3 | Write the unsigned vertical speed word to $4204 and the byte divisor $40 to $4206. Eight NOPs precede the quotient read at $4214. | `04:82BA`, `04:82BF`, `04:82C2`, `04:82CA` |
| Low WRAM | $09DD | 2 | Player integer X. All three paths copy it before computing the horizontal difference. The head also uses it earlier to decide whether to calculate a trajectory. | `02:B2FE`, `03:DA61`, `29:B2BB`, `29:B21B` |
| Low WRAM | $09E0 | 2 | Player integer Y sampled as the target for all three calls. | `02:B304`, `03:DA67`, `29:B2C1` |
| Actor or projectile at D | +$04 | 3 | Horizontal fixed-point position with fraction first. The solver sees only the integer word at +$05. The motion code propagates carry to +$06. | `02:B30A`, `03:DA6D`, `29:B2D5`, `00:D9B2`, `00:D9B6`, `00:D9C3` |
| Actor or projectile at D | +$07 | 3 | Vertical fixed-point position with fraction first and integer word at +$08. Positive upward speed decreases the stored coordinate. | `02:B30F`, `03:DA72`, `29:B2E1`, `00:D9C8`, `00:D9CC`, `00:D9DF` |
| Actor or projectile at D | +$1A | 2 | Signed horizontal velocity. The head writes through the allocated X pointer. The dive can reverse the word immediately after solving. This field is separate from the solver marker at absolute $001A. | `02:B321`, `03:DA84`, `29:B2F6`, `02:B5CB`, `00:D9B4` |
| Actor or projectile at D | +$1C | 2 | Upward velocity in signed subpixels per update. The head and seed retain the positive component. Scrambler negates it before adding acceleration on the following motion visit. | `02:B32A`, `03:DA89`, `29:B2FC`, `00:D99C`, `00:D9AB`, `00:D9CA` |
| Actor or projectile at D | +$1E | 1 | Unsigned acceleration of 64 for all three consumers. This runtime field is separate from the solver constants. | `02:B335`, `03:DA9E`, `29:CCB0`, `00:D993`, `00:D9A6` |
| Scrambler | +$31 | 2 | Horizontal tether anchor. Outside the half-open range [-384,384) only outward velocities reverse. An offset of exactly -384 still permits leftward motion. | `02:B5AD`, `02:B5B1`, `02:B5B4`, `02:B5BC`, `02:B5BF`, `02:B5CB` |
| Aclanda head | +$03 | 1 | Attack substep. Four requests a fixed shot and six a calculated shot. Both progress to eight after the marker even when no projectile slot is free. | `29:B1F5`, `29:B22D`, `29:B239`, `29:B290`, `29:B30B` |
| Projectile at X=$1318+$40*i, i=0..7 | +$0A | 2 | Adjacent ID and subtype bytes. Both Aclanda launch paths write $29 and $04. The allocation path sets initial speeds, and the shared initial routine preserves them. | `29:B255`, `29:B25A`, `29:B2AC`, `29:B2B1`, `80:D1BA`, `29:CA69`, `29:CCBC` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:820A` | `E0 82` | `04` | `04:82E0` | `04:8209` | Initial direction. |
| `04:820D` | `78 82` | `04` | `04:8278` | `04:820C` | Initial vertical count. |
| `04:8214` | `57 82` | `04` | `04:8257` | `04:8213` | Initial reach comparison. |
| `04:8221` | `E0 82` | `04` | `04:82E0` | `04:8220` | Search trial pair. |
| `04:8224` | `78 82` | `04` | `04:8278` | `04:8223` | Search vertical count. |
| `04:822B` | `57 82` | `04` | `04:8257` | `04:822A` | Search reach comparison. |
| `04:8244` | `E0 82` | `04` | `04:82E0` | `04:8243` | Final pair only. |
| `02:B2DF` | `E5 B2` | `02` | `02:B2E5` | `02:B2DC` | Prepare. |
| `02:B2E1` | `F4 B2` | `02` | `02:B2F4` | `02:B2DC` | Hover and aim. |
| `02:B2E3` | `3E B3` | `02` | `02:B33E` | `02:B2DC` | Integrate and test. |
| `02:B564` | `68 B5` | `02` | `02:B568` | `02:B55F` | Initialize the hover. |
| `02:B566` | `7A B5` | `02` | `02:B57A` | `02:B55F` | Continuing hover. |
| `02:B2F5` | `58 B5` | `02` | `02:B558` | `02:B2F4` | Save widths through hover. |
| `02:B31B` | `C1 81 04` | encoded | `04:81C1` | `02:B31A` | Scrambler launch, M16/X8. |
| `02:B32F` | `A8 B5` | `02` | `02:B5A8` | `02:B32E` | Apply tether before motion. |
| `02:B341` | `A0 D9 00` | encoded | `00:D9A0` | `02:B340` | Add acceleration before integrating. |
| `02:B5A4` | `AF D9 00` | encoded | `00:D9AF` | `02:B5A3` | Hover velocity only. |
| `29:B1FA` | `04 B2` | `29` | `29:B204` | `29:B1F7` | Begin attack. |
| `29:B1FC` | `0E B2` | `29` | `29:B20E` | `29:B1F7` | Classify range. |
| `29:B1FE` | `46 B2` | `29` | `29:B246` | `29:B1F7` | Short shot. |
| `29:B200` | `9D B2` | `29` | `29:B29D` | `29:B1F7` | Long shot. |
| `29:B24B` | `1C DB 00` | encoded | `00:DB1C` | `29:B24A` | Free slot for the fixed-speed shot. |
| `29:B2A2` | `1C DB 00` | encoded | `00:DB1C` | `29:B2A1` | Free slot for the calculated shot. |
| `29:B2EF` | `C1 81 04` | encoded | `04:81C1` | `29:B2EE` | Aclanda long shot, M16/X16. |
| `80:FA57` | `E8 FA` | `80` | `80:FAE8` | `80:D1BE` | Projectile ID $10 in the bank $80 directory. |
| `80:FAE9` | `C9 D5 03` | encoded | `03:D5C9` | `80:FAE8` | Projectile $10 subtype handler. |
| `80:FA89` | `65 FB` | `80` | `80:FB65` | `80:D1BE` | Projectile ID $29 in the bank $80 directory. |
| `80:FB66` | `69 CA 29` | encoded | `29:CA69` | `80:FB65` | Projectile $29 subtype handler. |
| `29:CA72` | `70 CC` | `29` | `29:CC70` | `29:CA6B` | Both short and long head shots use parameter four. |
| `29:CC7B` | `7F CC` | `29` | `29:CC7F` | `29:CC72` | Initialize without overwriting velocity. |
| `29:CC7D` | `BC CC` | `29` | `29:CCBC` | `29:CC72` | Active head shot. |
| `29:CCBD` | `8D D9 00` | encoded | `00:D98D` | `29:CCBC` | Subtract acceleration before integrating. |
| `03:D5D7` | `27 DA` | `03` | `03:DA27` | `03:D5CB` | Seed subtype eight. |
| `03:DA33` | `3B DA` | `03` | `03:DA3B` | `03:DA2D` | Seed initialization. |
| `03:DA35` | `A6 DA` | `03` | `03:DAA6` | `03:DA2D` | Seed flight. |
| `03:DA7E` | `C1 81 04` | encoded | `04:81C1` | `03:DA7D` | Wire Sponge seed, M16/X8. |
| `03:DAAB` | `8D D9 00` | encoded | `00:D98D` | `03:DAAA` | Subtract acceleration before the first move. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8036

Normal data bank setup.

```asm
; Source    M   X   Instruction       Interpretation
00:8036  16  16   SEP #$30          ; Set byte accumulator and indexes before the push.
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Install DBR $06. The solver retains it, so its absolute table reads and bank-local JSRs use different banks.
```

### 00:D98D

Upward launch gravity for the seed and head shot.

```asm
; Source    M   X   Instruction       Interpretation
00:D98D   8   8   PHP               ; Save the M8/X8 caller status.
00:D98E   8   8   REP #$20
00:D990  16   8   SEC
00:D991  16   8   LDA $1E
00:D993  16   8   AND #$00FF        ; Use only the low acceleration byte.
00:D996  16   8   SBC $1C           ; Compute acceleration minus upward speed, then negate it.
00:D998  16   8   EOR #$FFFF
00:D99B  16   8   INC A
00:D99C  16   8   STA $1C           ; Store upward speed minus acceleration.
00:D99E  16   8   BRA $00:D9B0      ; Skip the velocity-only PHP because the status is already saved.
```

### 00:D9A0

Opposite acceleration for the dive.

```asm
; Source    M   X   Instruction       Interpretation
00:D9A0   8   8   PHP               ; Save the byte-width caller status.
00:D9A1   8   8   REP #$20
00:D9A3  16   8   CLC
00:D9A4  16   8   LDA $1E
00:D9A6  16   8   AND #$00FF        ; Mask acceleration to the low byte.
00:D9A9  16   8   ADC $1C           ; Add it to the upward velocity, initially negative for this dive.
00:D9AB  16   8   STA $1C
00:D9AD  16   8   BRA $00:D9B0      ; Join the same integration code.
```

### 00:D9AF

Hover velocity without acceleration.

```asm
; Source    M   X   Instruction       Interpretation
00:D9AF  16   8   PHP               ; The hover caller enters M16/X8. This PHP supplies the same stack item as each acceleration entry.
```

### 00:D9B0

Integrate two 24-bit fixed-point positions.

```asm
; Source    M   X   Instruction       Interpretation
00:D9B0  16   8   REP #$21
00:D9B2  16   8   LDA $04
00:D9B4  16   8   ADC $1A           ; Add horizontal velocity to fraction and low pixel byte.
00:D9B6  16   8   STA $04
00:D9B8  16   8   SEP #$20
00:D9BA   8   8   LDA #$00
00:D9BC   8   8   BIT $1B
00:D9BE   8   8   BPL $00:D9C1      ; Build a sign-extension byte without changing the addition carry.
00:D9C0   8   8   DEC A
00:D9C1   8   8   ADC $06           ; Add sign and carry into the high X byte.
00:D9C3   8   8   STA $06
00:D9C5   8   8   REP #$20
00:D9C7  16   8   SEC
00:D9C8  16   8   LDA $07
00:D9CA  16   8   SBC $1C           ; Subtract upward velocity from the low Y word.
00:D9CC  16   8   STA $07
00:D9CE  16   8   SEP #$20
00:D9D0   8   8   STZ $0000         ; Reuse low scratch $0000 after the actor has consumed the aiming result.
00:D9D3   8   8   BIT $1D
00:D9D5   8   8   BPL $00:D9DA      ; For a negative velocity construct $FF as the sign extension.
00:D9D7   8   8   DEC $0000
00:D9DA   8   8   LDA $09
00:D9DC   8   8   SBC $0000         ; Propagate borrow to the high Y byte.
00:D9DF   8   8   STA $09
00:D9E1   8   8   PLP               ; Restore the incoming flags and widths.
```

### 00:D9E2

Return from movement.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E2   8   8   RTL               ; The dive and two projectiles return M8/X8. The continuing hover visit returns M16/X8.
```

### 00:DAFF

Allocator success.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set Z and M, keeping the candidate address in wide X.
00:DB01   8  16   RTL
```

### 00:DB1C

Search for a free projectile slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8   8   REP #$30          ; Set both widths to sixteen.
00:DB1E  16  16   LDX #$1318
00:DB21  16  16   LDA $0000,X
00:DB24  16  16   BEQ $00:DAFF      ; A zero header word selects this candidate.
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518
00:DB2F  16  16   BCC $00:DB21      ; Step by $40 across eight records at $1318 through $14D8.
00:DB31  16  16   SEP #$20
00:DB33   8  16   LDA #$01          ; Exhaustion returns one and Z clear at M8/X16.
00:DB35   8  16   RTL
```

### 02:B2DA

Scrambler dive substeps.

```asm
; Source    M   X   Instruction       Interpretation
02:B2DA   8   8   LDX $03           ; Use a byte offset from the actor, not the placement parameter.
02:B2DC   8   8   JMP ($B2DF,X)     ; The marker and motion phases occupy separate words.
```

### 02:B2E5

Arm dive preparation.

```asm
; Source    M   X   Instruction       Interpretation
02:B2E5   8   8   STZ $37
02:B2E7   8   8   LDA #$01
02:B2E9   8   8   JSL $08C690       ; Set script one. The selector restores caller status.
02:B2ED   8   8   STZ $3C           ; Reset the hover state.
02:B2EF   8   8   LDA #$02
02:B2F1   8   8   STA $03           ; Select substep two and return.
02:B2F3   8   8   RTS
```

### 02:B2F4

Hover before checking the marker.

```asm
; Source    M   X   Instruction       Interpretation
02:B2F4   8   8   JSR $B558         ; The hover wrapper restores M8/X8.
02:B2F7   8   8   LDA $0F
02:B2F9   8   8   BMI $02:B2FC      ; The sign of +$0F gates launch. If clear, keep hovering.
02:B2FB   8   8   RTS
```

### 02:B2FC

Scrambler launches downward and checks the horizontal tether.

```asm
; Source    M   X   Instruction       Interpretation
02:B2FC   8   8   REP #$20          ; Widen A and leave byte indexes.
02:B2FE  16   8   LDA $09DD
02:B301  16   8   STA $0000         ; Write player integer X and Y as target words at $0000/$0002.
02:B304  16   8   LDA $09E0
02:B307  16   8   STA $0002
02:B30A  16   8   LDA $05
02:B30C  16   8   STA $0004         ; Supply post-hover integer origin X and Y at $0004/$0006.
02:B30F  16   8   LDA $08
02:B311  16   8   STA $0006
02:B314  16   8   LDA #$0680
02:B317  16   8   STA $0008         ; Magnitude $0680 gives scale 52.
02:B31A  16   8   JSL $0481C1       ; JSL enters the solver at M16/X8. The restored D still addresses the actor.
02:B31E  16   8   LDA $0000
02:B321  16   8   STA $1A           ; Install signed horizontal velocity.
02:B323  16   8   LDA $0002
02:B326  16   8   EOR #$FFFF        ; Negate the second result before storing it as native upward velocity.
02:B329  16   8   INC A
02:B32A  16   8   STA $1C
02:B32C  16   8   SEP #$20
02:B32E   8   8   JSR $B5A8         ; Apply the horizontal tether after restoring byte A.
02:B331   8   8   INC $39           ; Enable the extended receiver.
02:B333   8   8   LDA #$40
02:B335   8   8   STA $1E           ; Set acceleration $40 and clear its neighboring byte.
02:B337   8   8   STZ $1F
02:B339   8   8   LDA #$04
02:B33B   8   8   STA $03           ; Select the next routine. The new launch speed is not integrated on this visit.
02:B33D   8   8   RTS
```

### 02:B33E

Integrate the dive on a later visit.

```asm
; Source    M   X   Instruction       Interpretation
02:B33E   8   8   SEP #$20
02:B340   8   8   JSL $00D9A0       ; Add 64 to upward velocity before movement.
02:B344   8   8   JSR $B52D         ; Apply terrain correction after integration.
02:B347   8   8   LDA $2B
02:B349   8   8   BIT #$03
02:B34B   8   8   BEQ $02:B351      ; If either low side-contact bit is set, clear the horizontal word.
02:B34D   8   8   STZ $1A
02:B34F   8   8   STZ $1B
```

### 02:B558

Hover wrapper saves P around width-changing substeps.

```asm
; Source    M   X   Instruction       Interpretation
02:B558   8   8   PHP               ; Save M8/X8 from the marker path.
02:B559   8   8   REP #$20
02:B55B  16   8   SEP #$10
02:B55D  16   8   LDX $3C
02:B55F  16   8   JSR ($B564,X)     ; Call by +$3C. Initial setup returns narrow A and continuing hover returns wide A.
02:B562  16   8   PLP               ; Restore the original status on either path.
```

### 02:B563

Return to the marker test.

```asm
; Source    M   X   Instruction       Interpretation
02:B563   8   8   RTS               ; Caller reads a byte from +$0F.
```

### 02:B568

Initialize the hover anchor.

```asm
; Source    M   X   Instruction       Interpretation
02:B568  16   8   LDA $08
02:B56A  16   8   STA $3A           ; Copy actor integer Y to +$3A.
02:B56C  16   8   LDA #$0180
02:B56F  16   8   STA $1C           ; Seed upward velocity $0180 and clear horizontal velocity.
02:B571  16   8   STZ $1A
02:B573  16   8   SEP #$20
02:B575   8   8   LDA #$02
02:B577   8   8   STA $3C           ; Select the continuing hover routine.
02:B579   8   8   RTS
```

### 02:B57A

Adjust the hover anchor for bit 3.

```asm
; Source    M   X   Instruction       Interpretation
02:B57A  16   8   LDA $2B
02:B57C  16   8   BIT #$0008
02:B57F  16   8   BEQ $02:B585      ; Without bit 3 check bit 2 instead.
02:B581  16   8   INC $3A           ; Increment the saved Y word.
02:B583  16   8   BRA $02:B58C      ; Skip the other correction.
```

### 02:B585

Compare the hover anchor to actor Y.

```asm
; Source    M   X   Instruction       Interpretation
02:B585  16   8   BIT #$0004
02:B588  16   8   BEQ $02:B58C      ; If bit 2 is clear, keep the anchor.
02:B58A  16   8   DEC $3A           ; Otherwise decrement its Y word.
02:B58C  16   8   LDA $3A
02:B58E  16   8   SEC
02:B58F  16   8   SBC $08
02:B591  16   8   BMI $02:B59B      ; Negative anchor minus current Y selects the addition path.
02:B593  16   8   LDA $1C
02:B595  16   8   SEC
02:B596  16   8   SBC #$0020        ; Subtract $20 from upward velocity.
02:B599  16   8   BRA $02:B5A1      ; Join the store.
```

### 02:B59B

Finish the post-hover origin before aiming.

```asm
; Source    M   X   Instruction       Interpretation
02:B59B  16   8   LDA $1C
02:B59D  16   8   CLC
02:B59E  16   8   ADC #$0020        ; Add $20 when the anchor is above the actor.
02:B5A1  16   8   STA $1C           ; Replace upward velocity.
02:B5A3  16   8   JSL $00D9AF       ; Integrate without gravity. The velocity-only entry preserves M16/X8 here.
02:B5A7  16   8   RTS
```

### 02:B5A8

Check the negative side of the tether.

```asm
; Source    M   X   Instruction       Interpretation
02:B5A8   8   8   REP #$20
02:B5AA  16   8   LDA $05
02:B5AC  16   8   SEC
02:B5AD  16   8   SBC $31           ; Compute current integer X minus anchor +$31.
02:B5AF  16   8   BPL $02:B5BC      ; Nonnegative goes to the opposite limit.
02:B5B1  16   8   CMP #$FE80
02:B5B4  16   8   BCS $02:B5CD      ; At exactly -384 carry is set and no reversal occurs.
02:B5B6  16   8   LDA $1A
02:B5B8  16   8   BMI $02:B5C5      ; Further left, reverse only a negative velocity.
02:B5BA  16   8   BRA $02:B5CD      ; Keep an inward speed.
```

### 02:B5BC

Check the positive side and optionally reverse.

```asm
; Source    M   X   Instruction       Interpretation
02:B5BC  16   8   CMP #$0180
02:B5BF  16   8   BCC $02:B5CD      ; Only offsets below +384 skip the positive limit test.
02:B5C1  16   8   LDA $1A
02:B5C3  16   8   BMI $02:B5CD      ; An inward negative speed remains unchanged.
02:B5C5  16   8   LDA $1A
02:B5C7  16   8   EOR #$FFFF
02:B5CA  16   8   INC A
02:B5CB  16   8   STA $1A           ; Negate outward horizontal velocity.
02:B5CD  16   8   SEP #$20          ; Restore M8 before returning.
02:B5CF   8   8   RTS
```

### 03:D5C9

Wire Sponge projectile parameter dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:D5C9   8   8   LDX $0B
03:D5CB   8   8   JSR ($D5CF,X)     ; Call by +$0B. Parameter eight selects the seed.
03:D5CE   8   8   RTL               ; Return to the bridge.
```

### 03:DA27

Seed state dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:DA27   8   8   LDA #$03
03:DA29   8   8   STA $28           ; Set the temporary interaction byte.
03:DA2B   8   8   LDX $01
03:DA2D   8   8   JSR ($DA33,X)     ; Call the routine selected by +$01.
03:DA30   8   8   STZ $28           ; Clear the temporary byte after the call.
03:DA32   8   8   RTS
```

### 03:DA3B

Compute the initial seed velocity.

```asm
; Source    M   X   Instruction       Interpretation
03:DA3B   8   8   LDA #$02
03:DA3D   8   8   STA $01           ; Schedule routine two, then initialize the script.
03:DA3F   8   8   LDA #$3E
03:DA41   8   8   STA $16
03:DA43   8   8   LDA #$26
03:DA45   8   8   JSL $08C690
03:DA49   8   8   LDA #$06
03:DA4B   8   8   STA $12
03:DA4D   8   8   STZ $30           ; Clear the scan inhibit.
03:DA4F   8   8   LDA $11
03:DA51   8   8   AND #$C0
03:DA53   8   8   ORA $7F8345
03:DA57   8   8   STA $11
03:DA59   8   8   LDA $11
03:DA5B   8   8   AND #$0E
03:DA5D   8   8   STA $3B           ; Save masked attribute bits for restoration during motion.
03:DA5F   8   8   REP #$20          ; Select M16 while keeping X8.
03:DA61  16   8   LDA $09DD
03:DA64  16   8   STA $0000         ; Use player X and Y as target.
03:DA67  16   8   LDA $09E0
03:DA6A  16   8   STA $0002
03:DA6D  16   8   LDA $05
03:DA6F  16   8   STA $0004         ; Supply the seed integer position as origin.
03:DA72  16   8   LDA $08
03:DA74  16   8   STA $0006
03:DA77  16   8   LDA #$0600
03:DA7A  16   8   STA $0008         ; Magnitude $0600 gives scale 48.
03:DA7D  16   8   JSL $0481C1       ; Call the shared solver and return M16/X8.
03:DA81  16   8   LDA $0000
03:DA84  16   8   STA $1A           ; Store the signed horizontal component.
03:DA86  16   8   LDA $0002
03:DA89  16   8   STA $1C           ; Keep the second component unchanged as upward speed.
03:DA8B  16   8   LDA #$DF3D
03:DA8E  16   8   STA $20           ; Set collision word $DF3D.
03:DA90  16   8   SEP #$20
03:DA92   8   8   LDA #$02
03:DA94   8   8   STA $26
03:DA96   8   8   LDA #$05
03:DA98   8   8   STA $27
03:DA9A   8   8   STZ $1F           ; Clear the high acceleration byte.
03:DA9C   8   8   LDA #$40
03:DA9E   8   8   STA $1E           ; Set acceleration $40.
03:DAA0   8   8   LDA #$73
03:DAA2   8   8   JSL $00851E       ; Submit request $73 and continue to first motion.
```

### 03:DAA6

Seed motion falls through on the launch visit.

```asm
; Source    M   X   Instruction       Interpretation
03:DAA6   8   8   LDA $3B
03:DAA8   8   8   TSB $11           ; Restore saved attribute bits.
03:DAAA   8   8   JSL $00D98D       ; Subtract acceleration before movement.
03:DAAE   8   8   REP #$20
03:DAB0  16   8   LDA $1C
03:DAB2  16   8   CMP #$F800
03:DAB5  16   8   BPL $03:DABC      ; After movement, test N from velocity minus $F800.
03:DAB7  16   8   LDA #$F800
03:DABA  16   8   STA $1C           ; Clamp excessive descent for the following visit.
03:DABC  16   8   SEP #$20
03:DABE   8   8   JSL $08CD5E       ; Refresh terrain contacts.
03:DAC2   8   8   LDA $2B
03:DAC4   8   8   AND #$08
03:DAC6   8   8   BEQ $03:DACE      ; Without bit 3, continue to the next contact check.
03:DAC8   8   8   STZ $1C           ; When bit 3 is set, zero both bytes at +$1C and +$1D.
03:DACA   8   8   STZ $1D
03:DACC   8   8   BRA $03:DAFA      ; Join the later contact response.
```

### 04:81C1

Save the actor context and normalize five input words.

```asm
; Source    M   X   Instruction       Interpretation
04:81C1  16   8   PHP               ; All callers enter M16. Scrambler and the seed enter X8, the Aclanda head enters X16. Save P including caller carry.
04:81C2  16   8   PHD               ; Push the caller direct page separately.
04:81C3  16   8   REP #$20
04:81C5  16   8   SEP #$10          ; Force byte indexes. This discards the high bytes of X and Y even for the wide caller.
04:81C7  16   8   LDA #$0000
04:81CA  16   8   TCD               ; Set D to zero. Every following direct-page operand in the service is low WRAM scratch.
04:81CB  16   8   STZ $12           ; Clear the X and Y sign bytes together.
04:81CD  16   8   LDA #$FFFF
04:81D0  16   8   STA $10           ; Seed the two bytes at $10 with $FFFF. Subsequent angle writes use only the low byte.
04:81D2  16   8   LDA $00
04:81D4  16   8   SEC
04:81D5  16   8   SBC $04           ; Compute target X minus source X modulo 65536.
04:81D7  16   8   BPL $04:81DF      ; Use N directly. A negative difference records reversal and takes the two's complement magnitude.
04:81D9  16   8   INC $12
04:81DB  16   8   EOR #$FFFF
04:81DE  16   8   INC A
04:81DF  16   8   STA $0A           ; Store the unsigned horizontal distance.
04:81E1  16   8   LDA $06
04:81E3  16   8   SEC
04:81E4  16   8   SBC $02           ; Compute source Y minus target Y. Negative normally means the target is below.
04:81E6  16   8   CMP #$0100
04:81E9  16   8   BMI $04:81EE      ; BMI tests the sign of the wrapped comparison result, not unsigned carry.
04:81EB  16   8   LDA #$00FF        ; When N is clear replace the delta with +255. Downward distances are normally left intact.
04:81EE  16   8   CMP #$0000
04:81F1  16   8   BPL $04:81F9      ; Only a negative result after that clamp takes the lower-target branch.
04:81F3  16   8   INC $13           ; Increment the word at $13. Its low byte was zero and becomes one. The high byte overlaps the later counter.
04:81F5  16   8   EOR #$FFFF
04:81F8  16   8   INC A
04:81F9  16   8   STA $0C           ; Keep the magnitude before swapping.
04:81FB  16   8   XBA
04:81FC  16   8   STA $0E           ; XBA exchanges bytes. A magnitude of 256 becomes 1, unlike a shift by eight.
04:81FE  16   8   LDA $08
04:8200  16   8   LSR A
04:8201  16   8   LSR A
04:8202  16   8   LSR A
04:8203  16   8   LSR A
04:8204  16   8   LSR A
04:8205  16   8   STA $08           ; Five logical shifts divide the launch magnitude by 32 and replace the input.
```

### 04:8207

Try row zero, then refine the angle.

```asm
; Source    M   X   Instruction       Interpretation
04:8207  16   8   SEP #$20          ; Use M8/X8 for the search state and helper entries.
04:8209   8   8   JSR $82E0         ; For angle $FF the helper increments the byte and wraps to row zero. It writes both result words.
04:820C   8   8   JSR $8278         ; Compute the trial flight time and the vertical failure word.
04:820F   8   8   LDA $1A
04:8211   8   8   BNE $04:8218      ; Failure always enters refinement, without comparing horizontal range.
04:8213   8   8   JSR $8257         ; Otherwise compare projected horizontal travel with required distance.
04:8216   8   8   BCC $04:8246      ; If carry is clear, row zero falls short. Retain its components and skip the entire search.
04:8218   8   8   LDA #$10
04:821A   8   8   STA $18           ; Initial step is sixteen.
04:821C   8   8   LDA #$20
04:821E   8   8   STA $10           ; Initial angle is 32. The trial therefore reads row 33.
04:8220   8   8   JSR $82E0         ; Recalculate both trial components.
04:8223   8   8   JSR $8278         ; Recalculate the flight counter and vertical failure marker.
04:8226   8   8   LDA $1A
04:8228   8   8   BNE $04:8236      ; An impossible upward trial follows the addition branch.
04:822A   8   8   JSR $8257         ; Only possible trials perform the horizontal comparison.
04:822D   8   8   BCS $04:8236      ; Equality counts as reaching and takes the addition path.
04:822F   8   8   LDA $10
04:8231   8   8   SEC
04:8232   8   8   SBC $18           ; Carry clear from the comparison means reduce the angle by this step.
04:8234   8   8   BRA $04:823B      ; Join the common write.
```

### 04:8236

Halve the adjustment and apply the X sign.

```asm
; Source    M   X   Instruction       Interpretation
04:8236   8   8   LDA $10
04:8238   8   8   CLC
04:8239   8   8   ADC $18           ; Add the step when the trial reaches or the upward simulation underflows.
04:823B   8   8   STA $10           ; Store the updated angle byte.
04:823D   8   8   LSR $18           ; Halve the step. The five adjustments are 16, 8, 4, 2 and 1.
04:823F   8   8   LDA $18
04:8241   8   8   BNE $04:8220      ; Continue until the step reaches zero.
04:8243   8   8   JSR $82E0         ; Evaluate the final angle without recomputing time or testing range. The remaining trial scratch may describe the previous angle.
04:8246   8   8   LDA $12
04:8248   8   8   BEQ $04:8254      ; A nonnegative horizontal delta skips the negation with M8.
04:824A   8   8   REP #$20          ; For negative X use M16.
04:824C  16   8   LDA $00
04:824E  16   8   EOR #$FFFF
04:8251  16   8   INC A
04:8252  16   8   STA $00           ; Negate the horizontal component only. The caller decides how to interpret the vertical word.
```

### 04:8254

Restore direct page and caller flags.

```asm
; Source    M   X   Instruction       Interpretation
04:8254   8   8   PLD               ; PLD is width independent. Its two incoming paths have M8 and M16.
04:8255   8   8   PLP               ; Restore saved P, including the incoming carry and both width bits. This does not restore index contents.
```

### 04:8256

Long return after restoring P.

```asm
; Source    M   X   Instruction       Interpretation
04:8256  16   8   RTL               ; Return M16/X8 for the dive and seed, M16/X16 for the head. Callers reload result words from scratch.
```

### 04:8257

Horizontal reach test, returning carry.

```asm
; Source    M   X   Instruction       Interpretation
04:8257   8   8   LDA $00
04:8259   8   8   STA $211B         ; Write the low then high byte of trial X speed to the signed 16-bit multiplier input at $211B.
04:825C   8   8   LDA $01
04:825E   8   8   STA $211B
04:8261   8   8   LDA $14
04:8263   8   8   STZ $211C         ; Zero the first $211C write. The next byte supplies the signed multiplier.
04:8266   8   8   STA $211C         ; Only the low byte of the time word participates.
04:8269   8   8   LDA $2134         ; Read and discard product bits 0..7.
04:826C   8   8   REP #$20
04:826E  16   8   LDA $2135         ; Read product bits 8..23 as a word.
04:8271  16   8   CMP $0A           ; Set carry for unsigned projection greater than or equal to the required horizontal distance.
04:8273  16   8   BCC $04:8275      ; Zero branch displacement. Either condition continues at $04:8275.
04:8275  16   8   SEP #$20          ; SEP #$20 and RTS preserve comparison carry.
04:8277   8   8   RTS
```

### 04:8278

Count vertical steps strictly short of the byte-swapped height.

```asm
; Source    M   X   Instruction       Interpretation
04:8278   8   8   PHP               ; Save P. The caller uses the scratch result after return.
04:8279   8   8   REP #$20
04:827B  16   8   SEP #$10
04:827D  16   8   STZ $14           ; Clear the word step counter and the separate impossible marker.
04:827F  16   8   STZ $1A
04:8281  16   8   LDA $02
04:8283  16   8   STA $16           ; Initialize changing speed from the original trial vertical word.
04:8285  16   8   LDA #$0000
04:8288  16   8   CLC
04:8289  16   8   ADC $16           ; Add the current speed to accumulated distance, starting from zero.
04:828B  16   8   BCS $04:82B8      ; Unsigned overflow terminates before counting the step.
04:828D  16   8   CMP $0E
04:828F  16   8   BCS $04:82B8      ; Equality or crossing also terminates before increment.
04:8291  16   8   INC $14           ; Count one more strictly short step.
04:8293  16   8   PHA               ; Save accumulated distance while changing the speed.
04:8294  16   8   LDX $13
04:8296  16   8   BEQ $04:82A8      ; Zero Y sign selects deceleration.
04:8298  16   8   LDA $16
04:829A  16   8   CLC
04:829B  16   8   ADC #$0040        ; For a lower target add 64 subpixels per update.
04:829E  16   8   CMP #$2000
04:82A1  16   8   BCS $04:82B7      ; Stop at or above $2000, balancing the push and leaving the impossible word clear.
04:82A3  16   8   STA $16
04:82A5  16   8   PLA               ; Restore the partial distance for the loop.
04:82A6  16   8   BRA $04:8288      ; Repeat from the carry clear.
```

### 04:82A8

Decelerating trial for a level or higher target.

```asm
; Source    M   X   Instruction       Interpretation
04:82A8  16   8   LDA $16
04:82AA  16   8   SEC
04:82AB  16   8   SBC #$0040        ; Subtract 64 from trial speed.
04:82AE  16   8   BCC $04:82B5      ; Borrow marks the vertical trial impossible. Exact zero remains valid for another iteration.
04:82B0  16   8   STA $16           ; Keep the changed speed.
04:82B2  16   8   PLA
04:82B3  16   8   BRA $04:8288      ; Restore accumulated distance and repeat.
```

### 04:82B5

Finish the count and compute the lower-target time.

```asm
; Source    M   X   Instruction       Interpretation
04:82B5  16   8   INC $1A           ; Only the subtract-underflow path increments this word.
04:82B7  16   8   PLA               ; Discard the pushed distance on either speed-limit exit. A direct crossing enters at $82B8 without a push.
04:82B8  16   8   LDA $02
04:82BA  16   8   STA $4204         ; Supply original vertical speed as the unsigned dividend at $4204.
04:82BD  16   8   LDX #$40
04:82BF  16   8   STX $4206         ; Write the divisor 64 to $4206.
04:82C2  16   8   NOP               ; Eight NOPs precede reading the quotient.
04:82C3  16   8   NOP
04:82C4  16   8   NOP
04:82C5  16   8   NOP
04:82C6  16   8   NOP
04:82C7  16   8   NOP
04:82C8  16   8   NOP
04:82C9  16   8   NOP
04:82CA  16   8   LDA $4214         ; Read the quotient word at $4214.
04:82CD  16   8   ASL A             ; Double the truncated quotient.
04:82CE  16   8   LDX $13
04:82D0  16   8   BEQ $04:82D9      ; A level or higher target subtracts the count instead.
04:82D2  16   8   CLC
04:82D3  16   8   ADC $14           ; For a lower target add the count to twice the quotient.
04:82D5  16   8   STA $14           ; Replace the counter with the computed time.
04:82D7  16   8   PLP               ; Restore helper-entry M8/X8 and flags.
```

### 04:82D8

Return from the adding path.

```asm
; Source    M   X   Instruction       Interpretation
04:82D8   8   8   RTS               ; The main loop reloads $1A rather than using this return carry.
```

### 04:82D9

Compute the level or higher target time.

```asm
; Source    M   X   Instruction       Interpretation
04:82D9  16   8   SEC
04:82DA  16   8   SBC $14           ; Subtract the short-step count from twice the quotient modulo 65536.
04:82DC  16   8   STA $14           ; Store the resulting time even when the trial is marked impossible.
04:82DE  16   8   PLP               ; Restore P.
```

### 04:82DF

Return from the subtracting path.

```asm
; Source    M   X   Instruction       Interpretation
04:82DF   8   8   RTS               ; Return with M8/X8.
```

### 04:82E0

Convert an angle byte to two trial velocity components.

```asm
; Source    M   X   Instruction       Interpretation
04:82E0   8   8   LDA $10           ; Read only the low angle byte.
04:82E2   8   8   INC A             ; Increment A while still narrow. The initial $FF wraps to zero. Every search angle is biased by one row.
04:82E3   8   8   REP #$30          ; Widen A and indexes only after that increment.
04:82E5  16  16   AND #$00FF        ; Discard the hidden high byte. Two shifts convert the row number to a four-byte displacement.
04:82E8  16  16   ASL A
04:82E9  16  16   ASL A
04:82EA  16  16   TAX               ; X now holds the table displacement, up to $0100.
04:82EB  16  16   SEP #$20
04:82ED   8  16   LDA $B332,X       ; At normal DBR $06 fetch the first little-endian Q13 coefficient from $06:B332,X.
04:82F0   8  16   STA $211B         ; Write low and high bytes to $211B in order.
04:82F3   8  16   LDA $B333,X
04:82F6   8  16   STA $211B
04:82F9   8  16   LDA $08           ; Load only the low scale byte. The three callers give 52, 48 and 44.
04:82FB   8  16   STZ $211C
04:82FE   8  16   STA $211C         ; Second write to $211C supplies the signed eight-bit multiplier.
04:8301   8  16   LDA $2134         ; Discard product low byte.
04:8304   8  16   LDA $2135
04:8307   8  16   STA $00           ; Store product bits 8..15 at $00 and 16..23 at $01.
04:8309   8  16   LDA $2136
04:830C   8  16   STA $01
04:830E   8  16   LDA $B334,X       ; Fetch the second word from the same four-byte row.
04:8311   8  16   STA $211B
04:8314   8  16   LDA $B335,X
04:8317   8  16   STA $211B         ; Complete the second signed word input.
04:831A   8  16   LDA $08
04:831C   8  16   STZ $211C
04:831F   8  16   STA $211C         ; Multiply by the same scale.
04:8322   8  16   LDA $2134         ; Discard the low eight bits again.
04:8325   8  16   LDA $2135
04:8328   8  16   STA $02           ; Store the second component in $02 and $03.
04:832A   8  16   LDA $2136
04:832D   8  16   STA $03
04:832F   8  16   SEP #$10          ; Return M8/X8. X is scratch and row 64 loses its high index byte here.
04:8331   8   8   RTS
```

### 29:B1F5

Aclanda head attack dispatch.

```asm
; Source    M   X   Instruction       Interpretation
29:B1F5   8   8   LDX $03
29:B1F7   8   8   JMP ($B1FA,X)     ; Use substep +$03 to choose a bank $29 table word.
```

### 29:B204

Separate short and calculated shots by horizontal distance.

```asm
; Source    M   X   Instruction       Interpretation
29:B204   8   8   LDA #$02
29:B206   8   8   STA $03           ; Install step two.
29:B208   8   8   LDA #$0D
29:B20A   8   8   JSL $08C690       ; Initialize a script.
29:B20E   8   8   BIT $0F
29:B210   8   8   BPL $29:B241      ; If +$0F is nonnegative, wait for another marker.
29:B212   8   8   LDA #$04
29:B214   8   8   STA $03
29:B216   8   8   REP #$20
29:B218  16   8   LDA $05
29:B21A  16   8   SEC
29:B21B  16   8   SBC $09DD         ; Subtract player X from head X and take the word magnitude.
29:B21E  16   8   BPL $29:B224
29:B220  16   8   EOR #$FFFF
29:B223  16   8   INC A
29:B224  16   8   CMP #$0040        ; Compare against 64 pixels. The following SEP preserves N.
29:B227  16   8   SEP #$20
29:B229   8   8   BPL $29:B237      ; A nonnegative difference selects step six, including equality.
29:B22B   8   8   LDA #$04
29:B22D   8   8   STA $03           ; Closer targets take step four.
29:B22F   8   8   LDA #$0E
29:B231   8   8   JSL $08C690
29:B235   8   8   BRA $29:B241      ; Join the animation advance.
```

### 29:B237

Select the calculated shot.

```asm
; Source    M   X   Instruction       Interpretation
29:B237   8   8   LDA #$06
29:B239   8   8   STA $03           ; Install step six and select script $0F.
29:B23B   8   8   LDA #$0F
29:B23D   8   8   JSL $08C690
29:B241   8   8   JSL $08C673       ; Advance the head script.
29:B245   8   8   RTS
```

### 29:B246

Short shot allocation.

```asm
; Source    M   X   Instruction       Interpretation
29:B246   8   8   BIT $0F
29:B248   8   8   BPL $29:B298      ; Wait on the marker.
29:B24A   8   8   JSL $00DB1C       ; Either allocator exit returns at M8/X16.
```

### 29:B24E

Same projectile subtype with no solver.

```asm
; Source    M   X   Instruction       Interpretation
29:B24E   8  16   BNE $29:B28C      ; On failure skip all record writes.
29:B250   8  16   INC $0000,X
29:B253   8  16   LDA #$29
29:B255   8  16   STA $000A,X       ; Set projectile ID $29 and parameter four.
29:B258   8  16   LDA #$04
29:B25A   8  16   STA $000B,X
29:B25D   8  16   LDA $11
29:B25F   8  16   STA $0011,X
29:B262   8  16   REP #$20
29:B264  16  16   LDA #$FC00
29:B267  16  16   LDY #$0007
29:B26A  16  16   BIT $10
29:B26C  16  16   BVC $29:B274      ; Bit 6 of +$11 chooses a fixed -$0400 with X offset +7 or +$0400 with offset -7.
29:B26E  16  16   LDA #$0400
29:B271  16  16   LDY #$FFF9
29:B274  16  16   STA $001A,X       ; Write the fixed speed directly.
29:B277  16  16   STZ $001C,X       ; Clear the upward velocity word.
29:B27A  16  16   TYA
29:B27B  16  16   CLC
29:B27C  16  16   ADC $05
29:B27E  16  16   STA $0005,X
29:B281  16  16   LDA #$FFD4
29:B284  16  16   CLC
29:B285  16  16   ADC $08
29:B287  16  16   STA $0008,X       ; Place the child 44 pixels above the head.
29:B28A  16  16   SEP #$20
29:B28C   8  16   SEP #$10          ; Both success and failure restore byte indexes.
29:B28E   8   8   LDA #$08
29:B290   8   8   STA $03           ; Advance to step eight.
29:B292   8   8   LDA #$0B
29:B294   8   8   JSL $08C690
29:B298   8   8   JSL $08C673       ; Advance the script.
29:B29C   8   8   RTS
```

### 29:B29D

Long shot requires both a marker and a free record.

```asm
; Source    M   X   Instruction       Interpretation
29:B29D   8   8   BIT $0F
29:B29F   8   8   BPL $29:B313      ; Skip allocation unless the +$0F sign bit is set.
29:B2A1   8   8   JSL $00DB1C       ; Allocate a projectile. Either result returns with byte A and word indexes.
```

### 29:B2A5

Aclanda long shot saves the 16-bit child address across the solver.

```asm
; Source    M   X   Instruction       Interpretation
29:B2A5   8  16   BNE $29:B307      ; On failure skip the call, child writes and control request.
29:B2A7   8  16   INC $0000,X       ; Activate the free record and write ID $29, subtype four.
29:B2AA   8  16   LDA #$29
29:B2AC   8  16   STA $000A,X
29:B2AF   8  16   LDA #$04
29:B2B1   8  16   STA $000B,X
29:B2B4   8  16   LDA $11
29:B2B6   8  16   STA $0011,X       ; Copy parent attributes.
29:B2B9   8  16   REP #$20          ; Widen A. The allocator already widened X and Y.
29:B2BB  16  16   LDA $09DD
29:B2BE  16  16   STA $0000         ; Set target X and Y from the player.
29:B2C1  16  16   LDA $09E0
29:B2C4  16  16   STA $0002
29:B2C7  16  16   LDY #$000A
29:B2CA  16  16   BIT $10
29:B2CC  16  16   BVC $29:B2D1      ; BIT on the word at +$10 uses +$11 bit 6 for V. Clear uses +10, set uses -10.
29:B2CE  16  16   LDY #$FFF6
29:B2D1  16  16   TYA
29:B2D2  16  16   CLC
29:B2D3  16  16   ADC $05
29:B2D5  16  16   STA $0005,X       ; Use the same integer X for the child and solver origin.
29:B2D8  16  16   STA $0004
29:B2DB  16  16   LDA #$FFCD
29:B2DE  16  16   CLC
29:B2DF  16  16   ADC $08
29:B2E1  16  16   STA $0008,X       ; Do likewise for parent Y minus 51.
29:B2E4  16  16   STA $0006
29:B2E7  16  16   LDA #$0580
29:B2EA  16  16   STA $0008         ; Magnitude $0580 gives scale 44.
29:B2ED  16  16   PHX               ; Save the word pointer. The solver can truncate and replace X.
29:B2EE  16  16   JSL $0481C1       ; Call at M16/X16. PLP restores widths before PLX.
29:B2F2  16  16   PLX               ; Recover the allocated record.
29:B2F3  16  16   LDA $0000
29:B2F6  16  16   STA $001A,X       ; Store signed horizontal velocity.
29:B2F9  16  16   LDA $0002
29:B2FC  16  16   STA $001C,X       ; Store the second component unchanged as upward velocity.
29:B2FF  16  16   SEP #$20
29:B301   8  16   LDA #$13
29:B303   8  16   JSL $00851E       ; Submit control request $13 only after a successful spawn.
29:B307   8  16   SEP #$10          ; Restore byte indexes on the failed and successful paths.
29:B309   8   8   LDA #$08
29:B30B   8   8   STA $03           ; Both select completion step eight.
29:B30D   8   8   LDA #$0C
29:B30F   8   8   JSL $08C690
29:B313   8   8   JSL $08C673       ; Advance the head script.
29:B317   8   8   RTS
```

### 29:CA69

Aclanda projectile parameter dispatch.

```asm
; Source    M   X   Instruction       Interpretation
29:CA69   8   8   LDX $0B
29:CA6B   8   8   JMP ($CA6E,X)     ; Use +$0B as an unscaled byte offset. Both head shots select four.
```

### 29:CC70

Head shot routine dispatch.

```asm
; Source    M   X   Instruction       Interpretation
29:CC70   8   8   LDX $01
29:CC72   8   8   JMP ($CC7B,X)     ; Choose initialization or movement by the independent state byte at +$01.
```

### 29:CC7F

Preserve both incoming velocities.

```asm
; Source    M   X   Instruction       Interpretation
29:CC7F   8   8   LDA #$02
29:CC81   8   8   STA $01           ; Select routine two. Neither incoming velocity is initialized again here.
29:CC83   8   8   LDA $7F823B
29:CC87   8   8   STA $18
29:CC89   8   8   LDA $11
29:CC8B   8   8   AND #$C0
29:CC8D   8   8   ORA $7F833B
29:CC91   8   8   STA $11           ; Retain the upper two attribute bits.
29:CC93   8   8   LDA #$3B
29:CC95   8   8   STA $10
29:CC97   8   8   LDA #$02
29:CC99   8   8   STA $12
29:CC9B   8   8   LDA #$02
29:CC9D   8   8   STA $26           ; Initialize damage and the receiver byte to two.
29:CC9F   8   8   STA $27
29:CCA1   8   8   LDA #$03
29:CCA3   8   8   STA $28
29:CCA5   8   8   REP #$20
29:CCA7  16   8   LDA #$E189
29:CCAA  16   8   STA $20           ; Install the collision word.
29:CCAC  16   8   SEP #$20
29:CCAE   8   8   LDA #$40
29:CCB0   8   8   STA $1E           ; Set acceleration $40.
29:CCB2   8   8   LDA #$98
29:CCB4   8   8   STA $16
29:CCB6   8   8   LDA #$10
29:CCB8   8   8   JSL $08C690       ; Initialize the script and fall through immediately.
```

### 29:CCBC

Apply gravity on the first admitted projectile visit.

```asm
; Source    M   X   Instruction       Interpretation
29:CCBC   8   8   JSL $00D98D       ; Subtract 64 from upward velocity before moving.
29:CCC0   8   8   JSL $08D752       ; Check contact, then advance the script.
29:CCC4   8   8   JSL $08C673
29:CCC8   8   8   JSL $00D813       ; Test the retention window.
29:CCCC   8   8   BCS $29:CCD2      ; Carry set selects release.
29:CCCE   8   8   JML $00D859       ; Otherwise delegate presentation.
```

### 29:CCD2

Release the projectile.

```asm
; Source    M   X   Instruction       Interpretation
29:CCD2   8   8   JML $00DB67       ; Tail jump to the common cleanup.
```

### 80:D1AA

Common projectile dispatch in the bank $80 mirror.

```asm
; Source    M   X   Instruction       Interpretation
80:D1AA   8   8   REP #$20
80:D1AC  16   8   LDA $05
80:D1AE  16   8   STA $22           ; Save the prior coordinate words on ordinary passes.
80:D1B0  16   8   LDA $08
80:D1B2  16   8   STA $24
80:D1B4  16   8   SEP #$20          ; The status-qualified restricted entry skips that snapshot. Both use M8/X8 for dispatch.
80:D1B6   8   8   LDA #$80
80:D1B8   8   8   TRB $0E
80:D1BA   8   8   LDA $0A           ; Read the projectile ID and double it.
80:D1BC   8   8   ASL A
80:D1BD   8   8   TAX
80:D1BE   8   8   JMP ($FA37,X)     ; Jump through the program-bank directory. Bank $00 maps the same ROM here.
```

### 80:FAE8

Projectile $10 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FAE8   8   8   JSL $03D5C9       ; Long call at M8/X8 with D selecting the allocated record.
80:FAEC   8   8   RTS               ; Resume the projectile loop after RTL.
```

### 80:FB65

Projectile $29 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FB65   8   8   JSL $29CA69       ; Long call at M8/X8 with D selecting the allocated record.
80:FB69   8   8   RTS               ; Resume the projectile loop after RTL.
```

## Sources

- `docs/parity/native-code/x2/x2-actor-scrambler.md`
- `docs/parity/native-code/x2/x2-wire-sponge.md`
- `docs/parity/native-code/x2/x2-service-00d98d.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `XSharpShared/Math/Fixed/Physics/MovementUtil.Discrete.cs`
- `XSharp.Enemies.X2/Enemies/AclandaAimData.cs`
- `XSharp.Enemies.X2/Enemies/Aclanda.cs`
- `XSharp.Enemies.X2/Enemies/AclandaHead.cs`
- `XSharp.Enemies.X2/Enemies/AclandaProjectileControl.cs`
- `XSharp.Enemies.X2/Enemies/Functional/ScramblerMotion.cs`
- `XSharp.Bosses.X2/Controllers/WireSpongeProjectile.cs`
- `XSharp.Tests/AclandaHeadTests.cs`
- `XSharp.Tests/Fixtures/X2/aclanda-aim.csv`
- `XSharp.Tests/X2ScramblerReviewTests.cs`
- `XSharp.Tests/X2WireSpongeProjectileTests.cs`

## Open questions

- The comparisons used independent integer arithmetic on the supplied ROM words and existing fixture inputs. They did not execute the console, build XSharp or run its tests. The reviewed 369 solver bytes and 260 coefficient bytes matched the two SHA-256 checks in X2WireSpongeProjectileTests. The comparisons assume the ordinary DBR $06, binary arithmetic and valid hardware multiply/divide results.
- At zero horizontal and vertical distance the checked rows are 0, 33, 49, 57, 61 and 63 before the final row 64. Native arithmetic returns (0,1536) for the seed and (0,1664) for the untethered dive in subpixels per update before acceleration. The two inline tests expect (18,1535) and (20,1663). At seed displacement (100,90), native row 40 gives (445,1469), versus the host expectation (463,1464). Keeping the fallback at zero but omitting the increment on all search and final lookups reproduces all fifteen inline expectations.
- All 130 coefficient words agreed with AclandaAimData and the two other helpers truncated trigonometric pairs. MovementUtil.GetObliqueLaunchVelocity uses the incremented index, returns engine Y downward and is converted back by AclandaProjectileControl. The two local Aim functions also use wider host arithmetic for some distance operations. Extreme wrapping, terrain interactions and visual trajectory consequences were not tested.

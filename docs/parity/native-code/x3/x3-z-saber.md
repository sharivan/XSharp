# X3 — Z-Saber stock, action dispatch and marker timing

A fresh Shot edge can consume nonzero +B7 after weapon and stock checks. The dispatcher consumes it before classifying +02, including an unmatched return. The +7D or +AA conflict instead sets +AC bit 5 and preserves the stock. Count the first action entry as update 1. On continuous ground contact with no Jump and selection zero or $12, the ground entry already decrements the first duration. Allocation is attempted on update 7 and the old terminal flag ends the action on update 53 for X or 44 for the +B6 nonzero path. Air entry returns without decrementing, shifting uninterrupted air allocation to update 8 and termination to 54 or 45 respectively. These are static results from the pinned X3 USA image. Normal player code uses byte registers as shown by adjacent byte immediate loads, +02 and +03 indexing and the SEP at the action setters. The weapon search returns M8 X16. Animation helpers save and restore caller status. The blocks below use the normal X8 path at joins with the failed search.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page | +$02 | 1 | Action byte offset in the $824B word table. $5C selects ground and $5E air. | `04:823F`, `04:ADEB`, `04:B900` |
| Player direct page | +$03 | 1 | Substate offset. Zero selects entry, then two selects the running handler. | `04:B902`, `04:94EA`, `04:94F7`, `04:9B2F`, `04:9B3C` |
| Player direct page | +$0F | 1 | Current flags. Low nibble is the resume phase, bit 6 requests a blade, bit 7 ends the action. All are tested before ticking. | `04:950C`, `04:9539`, `04:9550`, `04:9B76`, `04:9BF9`, `04:9C10`, `04:B9A4` |
| Player direct page | +$13 | 1 | Remaining script updates. Reloaded when the countdown reaches zero and also on selection, including resume. | `04:B94E`, `04:B99E` |
| Player direct page | +$14 | 2 | Little-endian table base while looking up a selector, then the record address in bank $3F. | `04:B980`, `04:B994`, `04:B996`, `04:B998`, `04:B99C` |
| Player direct page | +$16 | 1 | Assembly ID. $33 and $34 share the X clock, $4B selects Zero's shorter script. | `04:A69A`, `04:A6BD`, `04:B96E` |
| Player direct page | +$33 | 1 | Weapon selection. $00 and $12 permit the slash. The X stock writers shown require zero. | `04:AC66`, `04:AD12`, `04:AEE0`, `04:9545`, `04:9BEE` |
| Player direct page | +$37 | 1 | Held input. Bit 6 distinguishes charging from release. | `04:AC46`, `04:ACB8` |
| Player direct page | +$3B | 1 | Newly pressed buttons. $40 is Shot and $80 is Jump. | `04:AED8`, `04:9513` |
| Player direct page | +$57 | 1 | Charge count. The high phase compares the incremented byte to decimal 200. | `04:ACFC`, `04:ACFE` |
| Player direct page | +$58 | 1 | Charge phase. $0A at maximum and $0C when the ordinary release stores the saber. | `04:AD06`, `04:AC84`, `04:AC87` |
| Player direct page | +$59 | 1 | Weapon request. Nonzero blocks activation. $20 is a deferred support request, separate from the blade weapon ID. | `04:AECE`, `04:AF02`, `04:A369`, `04:A441` |
| Player direct page | +$5A | 2 | Two byte fields for the blink countdown and its enable state. Both are set to one by ordinary storage and cleared together by the reset helper. | `04:AC7A`, `04:AC7C`, `04:ADA2`, `04:ADA4` |
| Player direct page | +$5E | 1 | Contact flags. Bit 2 retains the grounded action and triggers resumption from air. | `04:9519`, `04:9B70` |
| Player direct page | +$6E | 1 | Nonzero denies admission before reading the Shot edge. | `04:AED2` |
| Player direct page | +$7D | 1 | First lock. Its OR with +AA determines whether to latch the blocked press. | `04:AEE8` |
| Player direct page | +$8F | 1 | Pending second stock. Set to two at maximum charge and tested before saber consumption. | `04:AD0C`, `04:AECC` |
| Player direct page | +$90 | 1 | Saved phase. The transition skips the old clock. Entry reloads the full phase duration instead of carrying +13 across. A supported ground entry tests that marker immediately. Air entry returns first. With the transition itself numbered 1, a saved phase two therefore requests the blade on 2 after landing or 3 after jumping, absent further interruptions. | `04:953D`, `04:9502`, `04:9507`, `04:9B7A`, `04:9B63`, `04:9B68` |
| Player direct page | +$AA | 1 | Second lock, combined with +7D. A conflict leaves +B7 intact. | `04:AEEA` |
| Player direct page | +$AC | 1 | Bit 5 blocks another request in the current check and is among the bits cleared after dispatch. Bit 7 suppresses the palette reset. | `04:AEC6`, `04:AEF0`, `04:8246`, `04:AD9E` |
| Player direct page | +$B6 | 1 | Character selector. Zero denotes X. A nonzero value bypasses ownership and is copied to the weapon subtype. | `04:AEBD`, `04:AD0E`, `04:A68A`, `04:9CEB` |
| Player direct page | +$B7 | 1 | Stored saber availability is a nonzero test. The ordinary path writes one and the maximum X path stores the unmasked ownership byte. | `04:AC78`, `04:AD1B`, `04:AEDC`, `04:AEF4`, `04:9CF0` |
| Player direct page | +$B8 | 1 | Deferred action. Value eight minus two gives word offset six at $A60E. | `04:A36D`, `04:A445`, `04:A600`, `04:A609` |
| Global WRAM | $1FB2 | 1 | Bit 7 grants X the saber. The maximum stock writer preserves the full byte when owned. | `04:AC6A`, `04:AD16`, `04:AEC1` |
| Global WRAM | $1FD1 | 1 | Bit 1 gates the ordinary release storage path. Bit 0 selects the alternate X assembly. | `04:AC6F`, `04:A6B4` |
| Global WRAM | $1F44 | 1 | Current family, zero for ground and seven for air. The slot receives the corresponding value on allocation. | `04:9509`, `04:9562`, `04:9B6C`, `04:9C0B` |
| Weapon slot at $10D8 + $40 times index 0 through 8 | +$00 | 2 | Pool search checks a zero word. The initializer increments just the low byte. | `02:D8C9`, `04:9CD6` |
| Weapon slot indexed by X | +$0A | 2 | Two byte fields. Weapon ID $02 and the character subtype copied from +B6. | `04:9CE8`, `04:9CED` |
| Weapon slot indexed by X | +$3C | 1 | Blade family stored as zero or seven. | `04:955F`, `04:9C08` |
| Selector table at $3F:D09E or $3F:D0E8 | +$00 | 2 | Relative word at table base plus twice the selector, added to the table base. Selectors 0 through 13 are ground and 14 through 27 are air for X. Each valid resume points directly at its three-byte record. | `04:B992`, `04:B994`, `04:B996` |
| Selected script record | +$00 | 3 | Duration, flags and image byte. X starts at $3F:D128 or $3F:D177. Phase two has flags $42 for one tick after two three-tick phases. Phase 13 has flags $8D after 52 ticks. Zero starts at $3F:D154 or $3F:D1A3, with terminal $8A after 43 ticks. A marker following N completed ticks is tested on ground action update N+1 or airborne action update N+2. Only air entry defers the first tick. | `04:B99C`, `04:B9A2`, `04:B9A7`, `04:B95A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:AB65` | `BD AE` | `04` | `04:AEBD` | `04:AB64` | Admission call between the arm stock and palette checks. |
| `04:AEFA` | `EB AD` | `04` | `04:ADEB` | `04:AEF9` | Action classifier returning Z and V. |
| `04:AF0B` | `1F AE` | `04` | `04:AE1F` | `04:AF0A` | Second classifier for air states. |
| `04:A614` | `81 A8` | `04` | `04:A881` | `04:A60B` | Fourth little-endian word, selected by deferred request eight after subtracting two. |
| `04:82A7` | `EA 94` | `04` | `04:94EA` | `04:8241` | Program-bank action word at $824B plus $5C. |
| `04:82A9` | `2F 9B` | `04` | `04:9B2F` | `04:8241` | Program-bank action word at $824B plus $5E. |
| `04:94EF` | `F5 94` | `04` | `04:94F5` | `04:94EC` | First ground word, initialize and fall through. |
| `04:94F1` | `0C 95` | `04` | `04:950C` | `04:94EC` | Ground offset two begins with the terminal check. |
| `04:9B34` | `3A 9B` | `04` | `04:9B3A` | `04:9B31` | First airborne word, initialize and return. |
| `04:9B36` | `70 9B` | `04` | `04:9B70` | `04:9B31` | Air offset two begins with the landing test. |
| `04:9555` | `C4 D8 02` | encoded | `02:D8C4` | `04:9554` | Long call to the shared weapon pool search on ground. |
| `04:9BFE` | `C4 D8 02` | encoded | `02:D8C4` | `04:9BFD` | Same search on the air marker. |
| `04:955B` | `DC 9C` | `04` | `04:9CDC` | `04:955A` | Ground blade initializer. |
| `04:9C04` | `DC 9C` | `04` | `04:9CDC` | `04:9C03` | Air blade initializer. |
| `04:B8F7` | `67 B9 04` | encoded | `04:B967` | `04:B8F6` | Select a script and load its first record. |
| `04:B8FC` | `4A B9 04` | encoded | `04:B94A` | `04:B8FB` | Decrement the duration of the current record. |
| `3F:8099` | `9E D0 3F` | encoded | `3F:D09E` | `04:B97C` | Three-byte pointer for X assembly $33. Read as a word here plus a bank byte at $04:B984. |
| `3F:809C` | `9E D0 3F` | encoded | `3F:D09E` | `04:B97C` | Assembly $34 aliases the same selector table. The bank is read at $04:B984. |
| `3F:80E1` | `E8 D0 3F` | encoded | `3F:D0E8` | `04:B97C` | Assembly $4B selects the other character's table. The bank is read at $04:B984. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:AC46

Release from the ordinary full charge phase.

```asm
; Source    M   X   Instruction       Interpretation
04:AC46   8   8   LDA $37
04:AC48   8   8   BIT #$40
04:AC4A   8   8   BNE $04:AC8A      ; Held Shot branches into continued charging.
04:AC4C   8   8   JSR $AD76         ; Run the charge release helper.
04:AC4F   8   8   LDA $8F
04:AC51   8   8   BNE $04:AC57      ; Preserve the current blink counters if +8F is already set.
04:AC53   8   8   STZ $5B
04:AC55   8   8   STZ $5A
04:AC57   8   8   JSR $ADCA         ; Check the current action against the release exclusions.
04:AC5A   8   8   BEQ $04:AC87      ; A matching exclusion exits through phase clear.
04:AC5C   8   8   LDA #$08
04:AC5E   8   8   STA $59           ; Queue request $08 before testing whether to store a saber.
04:AC60   8   8   STZ $A9           ; Clear the request modifier.
04:AC62   8   8   LDX $B6
04:AC64   8   8   BNE $04:AC87      ; Restrict this storage path to X.
04:AC66   8   8   LDA $33
04:AC68   8   8   BNE $04:AC87      ; Require selection zero here.
04:AC6A   8   8   LDA $1FB2
04:AC6D   8   8   BPL $04:AC87      ; Require ownership bit 7.
04:AC6F   8   8   LDA $1FD1
04:AC72   8   8   BIT #$02
04:AC74   8   8   BNE $04:AC87      ; The arm upgrade bypasses the ordinary storage path.
04:AC76   8   8   LDA #$01
04:AC78   8   8   STA $B7           ; Store the literal value 1.
04:AC7A   8   8   STA $5B           ; Enable blinking and seed its countdown with the same byte.
04:AC7C   8   8   STA $5A
04:AC7E   8   8   LDA #$08
04:AC80   8   8   STA $82           ; Select the saber palette pair beginning at $08.
04:AC82   8   8   LDA #$0C
04:AC84   8   8   STA $58           ; Set the stored charge phase to $0C.
04:AC86   8   8   RTS
```

### 04:AC87

Exit without entering the stored phase.

```asm
; Source    M   X   Instruction       Interpretation
04:AC87   8   8   STZ $58           ; Clear +58 only. This instruction does not clear an existing +B7.
04:AC89   8   8   RTS
```

### 04:ACB8

Test held Shot in the higher charge phase.

```asm
; Source    M   X   Instruction       Interpretation
04:ACB8   8   8   LDA $37
04:ACBA   8   8   BIT #$40
04:ACBC   8   8   BNE $04:ACF8      ; Continue toward maximum charge only while Shot remains down.
```

### 04:ACF8

Maximum charge sets two stocks and conditionally stores the saber.

```asm
; Source    M   X   Instruction       Interpretation
04:ACF8   8   8   LDA #$20
04:ACFA   8   8   TSB $AC           ; Set the held input latch.
04:ACFC   8   8   INC $57           ; Increment the byte charge count before comparing it.
04:ACFE   8   8   LDA $57
04:AD00   8   8   CMP #$C8
04:AD02   8   8   BCC $04:AD27      ; Below $C8 (200), return without updating the stocks.
04:AD04   8   8   LDA #$0A
04:AD06   8   8   STA $58           ; Enter phase $0A.
04:AD08   8   8   LDA #$02
04:AD0A   8   8   STA $8E           ; Set both +8E and +8F to 2.
04:AD0C   8   8   STA $8F
04:AD0E   8   8   LDA $B6
04:AD10   8   8   BNE $04:AD1B      ; For the other character, branch directly to the store with +B6 in A.
04:AD12   8   8   LDA $33
04:AD14   8   8   BNE $04:AD27      ; For X, reject a nonzero selection.
04:AD16   8   8   LDA $1FB2
04:AD19   8   8   BPL $04:AD23      ; The ownership byte must have its high bit set.
04:AD1B   8   8   STA $B7           ; Copy the entire byte in A into +B7. In particular, X retains any lower bits of $1FB2.
04:AD1D   8   8   LDA #$08
04:AD1F   8   8   STA $82           ; Select the saber blink pair.
04:AD21   8   8   BRA $04:AD27      ; Skip the alternate palette index.
```

### 04:AD23

Maximum charge exit.

```asm
; Source    M   X   Instruction       Interpretation
04:AD23   8   8   LDA #$04
04:AD25   8   8   STA $82           ; X without the saber selects palette index $04.
04:AD27   8   8   RTS               ; Common return, also taken by the below-threshold branch.
```

### 04:AB61

Order of stock and palette checks in the charge dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
04:AB61   8   8   JSR $AE38         ; Process the stored arm shot first.
04:AB64   8   8   JSR $AEBD         ; Check the saber stock next.
04:AB67   8   8   JSR $AF13         ; Update the palette program after admission.
```

### 04:AEBD

Reject invalid input before stock consumption.

```asm
; Source    M   X   Instruction       Interpretation
04:AEBD   8   8   LDA $B6
04:AEBF   8   8   BNE $04:AEC6      ; The nonzero character selector skips the X ownership test.
04:AEC1   8   8   LDA $1FB2
04:AEC4   8   8   BPL $04:AF12      ; X requires bit 7 of $1FB2.
04:AEC6   8   8   LDA $AC
04:AEC8   8   8   BIT #$20
04:AECA   8   8   BNE $04:AF12      ; An existing bit 5 latch blocks the request.
04:AECC   8   8   LDA $8F
04:AECE   8   8   ORA $59
04:AED0   8   8   BNE $04:AF12      ; An outstanding second stock or weapon request blocks the saber.
04:AED2   8   8   LDA $6E
04:AED4   8   8   BNE $04:AF12      ; Reject a nonzero +6E.
04:AED6   8   8   LDA #$40
04:AED8   8   8   BIT $3B
04:AEDA   8   8   BEQ $04:AF12      ; Require a fresh Shot edge, mask $40 in +3B.
04:AEDC   8   8   LDA $B7
04:AEDE   8   8   BEQ $04:AF12      ; Zero means there is no stored saber.
04:AEE0   8   8   LDA $33
04:AEE2   8   8   BEQ $04:AEE8      ; Selection zero is accepted.
04:AEE4   8   8   CMP #$12
04:AEE6   8   8   BNE $04:AF12      ; Only $12 is also accepted.
04:AEE8   8   8   LDA $7D
04:AEEA   8   8   ORA $AA
04:AEEC   8   8   BEQ $04:AEF4      ; Both lock bytes must be zero to consume the saber.
04:AEEE   8   8   LDA #$20
04:AEF0   8   8   TSB $AC           ; When blocked, set bit 5 without modifying +B7.
04:AEF2   8   8   BRA $04:AF12      ; Skip all action changes.
```

### 04:AEF4

Consume before choosing a ground, support or air route.

```asm
; Source    M   X   Instruction       Interpretation
04:AEF4   8   8   STZ $B7           ; Clear the saber stock before any action classification.
04:AEF6   8   8   JSR $AD9C         ; Call the palette reset helper, which can skip the reset if +AC bit 7 is set.
04:AEF9   8   8   JSR $ADEB         ; Classify +02 using both Z and V as return values.
04:AEFC   8   8   BNE $04:AF0A      ; When Z is clear, try the separate air classifier.
04:AEFE   8   8   BVC $04:AF07      ; Z set and V clear requests ground $5C.
04:AF00   8   8   LDA #$20
04:AF02   8   8   STA $59           ; Z and V set queue $20 for the support handlers.
04:AF04   8   8   STZ $A9           ; Clear the modifier without spawning the weapon.
04:AF06   8   8   RTS
```

### 04:AF07

Ground action tail call.

```asm
; Source    M   X   Instruction       Interpretation
04:AF07   8   8   JMP $A881         ; Enter the $5C setter, including dash classifications.
```

### 04:AF0A

Air action classification.

```asm
; Source    M   X   Instruction       Interpretation
04:AF0A   8   8   JSR $AE1F         ; Test for one of six air actions.
04:AF0D   8   8   BNE $04:AF12      ; If no state matched, return with +B7 already consumed.
04:AF0F   8   8   JMP $A896         ; Request action $5E.
```

### 04:AF12

Admission return.

```asm
; Source    M   X   Instruction       Interpretation
04:AF12   8   8   RTS               ; Both early rejection and post-consumption classification failure can reach this return.
```

### 04:ADEB

Classify actions by Z and V without testing floor contact.

```asm
; Source    M   X   Instruction       Interpretation
04:ADEB   8   8   LDA $02           ; Test the current action byte. Equality branches preserve Z.
04:ADED   8   8   BEQ $04:AE19
04:ADEF   8   8   CMP #$02
04:ADF1   8   8   BEQ $04:AE19
04:ADF3   8   8   CMP #$04
04:ADF5   8   8   BEQ $04:AE19
04:ADF7   8   8   CMP #$0A
04:ADF9   8   8   BEQ $04:AE19      ; $00, $02, $04 and $0A share the V-clear exit.
04:ADFB   8   8   CMP #$10
04:ADFD   8   8   BEQ $04:AE1C      ; $10 and $12 use the V-set exit.
04:ADFF   8   8   CMP #$12
04:AE01   8   8   BEQ $04:AE1C
04:AE03   8   8   CMP #$14
04:AE05   8   8   BEQ $04:AE19      ; $14 also selects the ground route.
04:AE07   8   8   CMP #$68
04:AE09   8   8   BEQ $04:AE19
04:AE0B   8   8   CMP #$6A
04:AE0D   8   8   BEQ $04:AE19      ; $68 and $6A are classified with ground actions.
04:AE0F   8   8   CMP #$20
04:AE11   8   8   BEQ $04:AE19      ; $20 matches the same route.
04:AE13   8   8   CMP #$54
04:AE15   8   8   BEQ $04:AE19      ; $54 matches before the final comparison.
04:AE17   8   8   CMP #$56          ; The final compare sets Z for $56 and clears it for unmatched actions.
04:AE19   8   8   REP #$40          ; Clear V while preserving the prior Z value.
04:AE1B   8   8   RTS
```

### 04:AE1C

Support route.

```asm
; Source    M   X   Instruction       Interpretation
04:AE1C   8   8   SEP #$40          ; Set V and retain Z from the action match.
04:AE1E   8   8   RTS
```

### 04:AE1F

Air classifier.

```asm
; Source    M   X   Instruction       Interpretation
04:AE1F   8   8   LDA $02           ; Test $06, $08, $24, $26, $28 and $2A in order.
04:AE21   8   8   CMP #$06
04:AE23   8   8   BEQ $04:AE37
04:AE25   8   8   CMP #$08
04:AE27   8   8   BEQ $04:AE37
04:AE29   8   8   CMP #$24
04:AE2B   8   8   BEQ $04:AE37
04:AE2D   8   8   CMP #$26
04:AE2F   8   8   BEQ $04:AE37
04:AE31   8   8   CMP #$28
04:AE33   8   8   BEQ $04:AE37      ; A match returns with Z set.
04:AE35   8   8   CMP #$2A          ; The final comparison supplies Z on fallthrough.
04:AE37   8   8   RTS
```

### 04:A363

First support request consumer.

```asm
; Source    M   X   Instruction       Interpretation
04:A363   8   8   LDA $59
04:A365   8   8   CMP #$20
04:A367   8   8   BNE $04:A371      ; Any request except $20 takes the ordinary path.
04:A369   8   8   STZ $59           ; Consume $20.
04:A36B   8   8   LDA #$08
04:A36D   8   8   STA $B8           ; Defer action code $08.
04:A36F   8   8   BRA $04:A32A      ; Rejoin the support handler.
```

### 04:A43B

Second support request consumer.

```asm
; Source    M   X   Instruction       Interpretation
04:A43B   8   8   LDA $59
04:A43D   8   8   CMP #$20
04:A43F   8   8   BNE $04:A44A      ; Bypass this special case for other requests.
04:A441   8   8   STZ $59           ; Consume $20.
04:A443   8   8   LDA #$08
04:A445   8   8   STA $B8           ; Select the same deferred code.
04:A447   8   8   JMP $A4C5         ; Continue at the second handler exit.
```

### 04:823F

Action table and post-action dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:823F   8   8   LDX $02           ; Use +02 as a byte offset into program-bank words.
04:8241   8   8   JSR ($824B,X)     ; Call the selected player action.
04:8244   8   8   LDA #$29
04:8246   8   8   TRB $AC           ; Clear bits $29 of +AC after returning from the action.
04:8248   8   8   JMP $A600         ; Process a deferred request after the main action.
```

### 04:A600

Deferred dispatch guard.

```asm
; Source    M   X   Instruction       Interpretation
04:A600   8   8   LDA $B8
04:A602   8   8   BNE $04:A605      ; A zero request returns without indexing the table.
04:A604   8   8   RTS
```

### 04:A605

Deferred dispatch offset.

```asm
; Source    M   X   Instruction       Interpretation
04:A605   8   8   SEC
04:A606   8   8   SBC #$02          ; Subtract two from the even request. $08 selects byte offset six.
04:A608   8   8   TAX
04:A609   8   8   STZ $B8           ; Clear the request before the indirect jump.
04:A60B   8   8   JMP ($A60E,X)     ; Use the fourth word at $04:A614 for the saber.
```

### 04:A881

Select grounded saber.

```asm
; Source    M   X   Instruction       Interpretation
04:A881   8   8   SEP #$30          ; Force byte accumulator and indices.
04:A883   8   8   LDA #$5C
04:A885   8   8   JMP $B900         ; Install action $5C.
```

### 04:A896

Select airborne saber.

```asm
; Source    M   X   Instruction       Interpretation
04:A896   8   8   SEP #$30          ; Force byte accumulator and indices.
04:A898   8   8   LDA #$5E
04:A89A   8   8   JMP $B900         ; Install action $5E.
```

### 04:B900

Common action setter.

```asm
; Source    M   X   Instruction       Interpretation
04:B900   8   8   STA $02           ; Set +02 without modifying either velocity.
04:B902   8   8   STZ $03           ; Reset the substate to entry zero.
04:B904   8   8   RTS
```

### 04:94EA

Ground substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:94EA   8   8   LDX $03
04:94EC   8   8   JMP ($94EF,X)     ; Index $94EF by the even substate. Offsets 0, 2 and 4 address entry, running and return.
```

### 04:94F5

Initialize ground action and immediately test the current marker.

```asm
; Source    M   X   Instruction       Interpretation
04:94F5   8   8   LDA #$02
04:94F7   8   8   STA $03           ; Subsequent updates begin at $950C.
04:94F9   8   8   JSR $A68A         ; Choose the character and equipment assembly.
04:94FC   8   8   JSR $B645         ; Set the character-dependent player collision pointer.
04:94FF   8   8   LDA #$00
04:9501   8   8   CLC
04:9502   8   8   ADC $90           ; Add the saved phase to the ground selector base zero.
04:9504   8   8   JSR $B8F4         ; The selector load itself leaves the full duration in +13. Ground entry continues to the handler on this same update.
04:9507   8   8   STZ $90           ; Consume the saved phase.
04:9509   8   8   STZ $1F44         ; Set the ground family and fall straight through to $950C. There is no return here.
04:950C   8   8   LDA $0F           ; Test the flags just loaded on entry, or retained from the previous tick on subsequent calls.
04:950E   8   8   BPL $04:9513      ; Nonterminal entries continue immediately to input and floor checks.
04:9510   8   8   JMP $A6EA         ; Bit 7 ends the action before the duration counter decrements.
```

### 04:9513

Fresh Jump or missing floor can transition to air.

```asm
; Source    M   X   Instruction       Interpretation
04:9513   8   8   LDA $3B
04:9515   8   8   BIT #$80
04:9517   8   8   BNE $04:952E      ; Fresh Jump goes directly to the transition test.
04:9519   8   8   LDA $5E
04:951B   8   8   BIT #$04
04:951D   8   8   BNE $04:9545      ; Ground contact without Jump leads to the emission gate.
04:951F   8   8   STZ $1C           ; Loss of support first clears both bytes of vertical speed.
04:9521   8   8   STZ $1D
04:9523   8   8   LDA $33
04:9525   8   8   BEQ $04:952E      ; Selection zero can transition to the airborne slash.
04:9527   8   8   CMP #$12
04:9529   8   8   BEQ $04:952E      ; Selection $12 can do the same.
04:952B   8   8   JMP $A75B         ; Other selections take the fall path.
```

### 04:952E

Jump selection test.

```asm
; Source    M   X   Instruction       Interpretation
04:952E   8   8   LDA $33
04:9530   8   8   BEQ $04:9539      ; Zero preserves the slash.
04:9532   8   8   CMP #$12
04:9534   8   8   BEQ $04:9539      ; $12 also preserves it.
04:9536   8   8   JMP $A6FE         ; Other selections take the ordinary jump route.
```

### 04:9539

Carry the old phase into an airborne action.

```asm
; Source    M   X   Instruction       Interpretation
04:9539   8   8   LDA $0F
04:953B   8   8   AND #$0F
04:953D   8   8   STA $90           ; Save only the phase nibble. Jump or support loss precedes emission and skips the current countdown.
04:953F   8   8   JSR $9871         ; Apply the jump impulse even on qualifying support loss.
04:9542   8   8   JMP $A896         ; Request $5E. The next action call loads the air phase and returns. A saved phase two emits on the following uninterrupted air step.
```

### 04:9545

Grounded selection test.

```asm
; Source    M   X   Instruction       Interpretation
04:9545   8   8   LDA $33
04:9547   8   8   BEQ $04:9550      ; Selection zero may emit.
04:9549   8   8   CMP #$12
04:954B   8   8   BEQ $04:9550      ; $12 may also emit.
04:954D   8   8   JMP $A6EA         ; Otherwise clear the action.
```

### 04:9550

Ground marker and search.

```asm
; Source    M   X   Instruction       Interpretation
04:9550   8   8   BIT $0F
04:9552   8   8   BVC $04:94DC      ; When bit 6 is clear, branch to $94DC. This includes phase zero on the very first grounded update.
04:9554   8   8   JSL $02D8C4       ; Look for a free slot. The search returns with 16-bit indices.
```

### 04:9558

Ground slot result.

```asm
; Source    M   X   Instruction       Interpretation
04:9558   8  16   BNE $04:9567      ; A failed allocation skips creation but still advances the script. X stays 16-bit on that branch.
04:955A   8  16   JSR $9CDC         ; Initialize the blade in the free slot.
04:955D   8  16   LDA #$00
04:955F   8  16   STA $003C,X       ; Store the ground family in the weapon.
04:9562   8  16   STA $1F44         ; Mirror that value globally.
04:9565   8  16   SEP #$10          ; Restore byte indices on success.
04:9567   8   8   JMP $B8FB         ; Advance even on failure. This JMP has no width-dependent operand.
```

### 04:94DC

Shared old marker test.

```asm
; Source    M   X   Instruction       Interpretation
04:94DC   8   8   LDA $0F
04:94DE   8   8   BPL $04:94E6      ; For the initial flags $00, bit 7 is clear. Branch to $94E6 on the entry update.
04:94E0   8   8   JSR $9CF7         ; The other branch invokes the shared cleanup helper.
04:94E3   8   8   JMP $A6EA         ; Leave the action.
```

### 04:94E6

Ground clock tail call.

```asm
; Source    M   X   Instruction       Interpretation
04:94E6   8   8   JMP $B8FB         ; Tail-call the advance wrapper even on ground entry. The first three-tick record has two ticks left after update 1.
```

### 04:9B2F

Air substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:9B2F   8   8   LDX $03
04:9B31   8   8   JMP ($9B34,X)     ; Index the three program-bank words at $9B34 by +03.
```

### 04:9B3A

Air action setup.

```asm
; Source    M   X   Instruction       Interpretation
04:9B3A   8   8   LDA #$02
04:9B3C   8   8   STA $03           ; Substate two begins next update.
04:9B3E   8   8   STZ $64           ; Clear +64.
04:9B40   8   8   LDA #$40
04:9B42   8   8   STA $1E           ; Set the vertical acceleration byte to $40.
04:9B44   8   8   JSR $A68A         ; Set the saber assembly.
04:9B47   8   8   JSR $B645         ; Set the player collision pointer.
04:9B4A   8   8   LDA $B6
04:9B4C   8   8   BEQ $04:9B58      ; X uses the setup at $9B58.
04:9B4E   8   8   LDA #$47
04:9B50   8   8   STA $31           ; The nonzero character writes the pair $47 and $DB.
04:9B52   8   8   LDA #$DB
04:9B54   8   8   STA $32
04:9B56   8   8   BRA $04:9B60      ; Continue at the common selector load.
```

### 04:9B58

Air entry returns before moving or advancing the clock.

```asm
; Source    M   X   Instruction       Interpretation
04:9B58   8   8   LDA #$34
04:9B5A   8   8   STA $31           ; X writes the pair $34 and $D3.
04:9B5C   8   8   LDA #$D3
04:9B5E   8   8   STA $32
04:9B60   8   8   LDA #$0E
04:9B62   8   8   CLC
04:9B63   8   8   ADC $90           ; Use $0E plus the saved phase.
04:9B65   8   8   JSR $B8F4         ; Select the corresponding airborne record.
04:9B68   8   8   STZ $90           ; Clear the consumed phase.
04:9B6A   8   8   LDA #$07
04:9B6C   8   8   STA $1F44         ; Set the global family to seven.
04:9B6F   8   8   RTS               ; Return without testing an emission marker or decrementing the selected duration, including on a resumed phase.
```

### 04:9B70

Landing takes priority over the airborne emission gate.

```asm
; Source    M   X   Instruction       Interpretation
04:9B70   8   8   LDA $5E
04:9B72   8   8   BIT #$04
04:9B74   8   8   BEQ $04:9B8C      ; No floor contact continues to the air movement path.
04:9B76   8   8   LDA $0F
04:9B78   8   8   AND #$0F
04:9B7A   8   8   STA $90           ; Preserve the current phase, excluding high flag bits.
04:9B7C   8   8   STZ $2F           ; Clear +2F before selecting the landing route.
04:9B7E   8   8   LDA $33
04:9B80   8   8   BEQ $04:9B89      ; Selection zero resumes on the ground.
04:9B82   8   8   CMP #$12
04:9B84   8   8   BEQ $04:9B89      ; $12 does too.
04:9B86   8   8   JMP $A6EA         ; Other selections exit the action.
```

### 04:9B89

Landing tail call.

```asm
; Source    M   X   Instruction       Interpretation
04:9B89   8   8   JMP $A881         ; Set $5C without advancing the air clock. The next grounded action call immediately tests the reloaded phase, including any pending emission or terminal flag.
```

### 04:9BEE

Air selection after movement checks.

```asm
; Source    M   X   Instruction       Interpretation
04:9BEE   8   8   LDA $33
04:9BF0   8   8   BEQ $04:9BF9      ; Zero reaches the emission test.
04:9BF2   8   8   CMP #$12
04:9BF4   8   8   BEQ $04:9BF9      ; $12 reaches it too.
04:9BF6   8   8   JMP $A75B         ; Other selections exit via the fall route.
```

### 04:9BF9

Air marker and search.

```asm
; Source    M   X   Instruction       Interpretation
04:9BF9   8   8   BIT $0F
04:9BFB   8   8   BVC $04:9C10      ; Without bit 6, go straight to the terminal test.
04:9BFD   8   8   JSL $02D8C4       ; Use the same slot search as on the ground.
```

### 04:9C01

Air slot result.

```asm
; Source    M   X   Instruction       Interpretation
04:9C01   8  16   BNE $04:9C10      ; Failure skips the slot writes. The terminal test then has X16 instead of X8.
04:9C03   8  16   JSR $9CDC         ; Initialize the same blade type.
04:9C06   8  16   LDA #$07
04:9C08   8  16   STA $003C,X       ; Use family seven in the blade.
04:9C0B   8  16   STA $1F44         ; Mirror the family globally.
04:9C0E   8  16   SEP #$10          ; Restore byte indices after success.
```

### 04:9C10

Air terminal test.

```asm
; Source    M   X   Instruction       Interpretation
04:9C10   8   8   LDA $0F
04:9C12   8   8   BPL $04:9C1B      ; Advance only if bit 7 of the old flags is clear.
04:9C14   8   8   LDA #$04
04:9C16   8   8   TSB $87           ; Set bit 2 in +87.
04:9C18   8   8   JMP $A75B         ; Exit through the ordinary fall setter.
```

### 04:9C1B

Air clock advance.

```asm
; Source    M   X   Instruction       Interpretation
04:9C1B   8   8   JSR $B8FB         ; Decrement the old duration before the remaining air motion code. A full weapon pool does not retry a one-tick marker.
```

### 04:9CDC

Initialize the chosen blade slot with 16-bit X.

```asm
; Source    M   X   Instruction       Interpretation
04:9CDC   8  16   STZ $0018,X       ; Clear the slot byte at +18.
04:9CDF   8  16   STZ $90           ; Clear the saved phase.
04:9CE1   8  16   LDA #$04
04:9CE3   8  16   STA $0012,X       ; Write $04 at slot +12.
04:9CE6   8  16   LDA #$02
04:9CE8   8  16   STA $000A,X       ; Install weapon $02.
04:9CEB   8  16   LDA $B6
04:9CED   8  16   STA $000B,X       ; Copy the character selector into the subtype.
04:9CF0   8  16   STZ $B7           ; Clear any remaining saber stock.
04:9CF2   8  16   JSR $AD9C         ; Reset palette state with caller width preserved by PHP and PLP.
04:9CF5   8  16   BRA $04:9CD6      ; Rejoin the slot activation tail.
```

### 04:9CD6

Activate the slot.

```asm
; Source    M   X   Instruction       Interpretation
04:9CD6   8  16   INC $0000,X       ; Increment the first byte of the free slot.
04:9CD9   8  16   INC $35           ; Increment the player weapon count.
04:9CDB   8  16   RTS
```

### 04:A68A

Choose the alternate character assembly.

```asm
; Source    M   X   Instruction       Interpretation
04:A68A   8   8   LDA $B6
04:A68C   8   8   BEQ $04:A6A8      ; X takes the equipment-dependent route.
04:A68E   8   8   LDA $B26E
04:A691   8   8   STA $31           ; Copy the alternate pair into +31 and +32.
04:A693   8   8   LDA $B26F
04:A696   8   8   STA $32
04:A698   8   8   LDA #$4B
04:A69A   8   8   STA $16           ; Choose assembly $4B.
04:A69C   8   8   LDA #$FF
04:A69E   8   8   STA $0AE9         ; Write $FF to the three companion records.
04:A6A1   8   8   STA $0B09
04:A6A4   8   8   STA $0B29
04:A6A7   8   8   RTS
```

### 04:A6A8

Choose the X assembly.

```asm
; Source    M   X   Instruction       Interpretation
04:A6A8   8   8   LDA $B26C
04:A6AB   8   8   STA $31           ; Copy the X pair into +31 and +32.
04:A6AD   8   8   LDA $B26D
04:A6B0   8   8   STA $32
04:A6B2   8   8   LDX #$33          ; Default to $33.
04:A6B4   8   8   LDA $1FD1
04:A6B7   8   8   BIT #$01
04:A6B9   8   8   BEQ $04:A6BD      ; Keep $33 unless the low equipment bit selects $34.
04:A6BB   8   8   LDX #$34
04:A6BD   8   8   STX $16           ; Store the assembly index used by the script loader.
```

### 04:B8F4

Record the selector and load a script.

```asm
; Source    M   X   Instruction       Interpretation
04:B8F4   8   8   STA $AD           ; Remember the selected start phase.
04:B8F6   8   8   JSL $04B967       ; Read the first entry without ticking.
04:B8FA   8   8   RTS
```

### 04:B8FB

Advance wrapper.

```asm
; Source    M   X   Instruction       Interpretation
04:B8FB   8   8   JSL $04B94A       ; Call the duration and marker reader.
04:B8FF   8   8   RTS
```

### 04:B967

Resolve an assembly and its selector in two indexing stages.

```asm
; Source    M   X   Instruction       Interpretation
04:B967   8   8   PHP
04:B968   8   8   PHB
04:B969   8   8   REP #$30          ; Use 16-bit accumulator and indices.
04:B96B  16  16   STA $000E         ; Save A including its hidden high byte.
04:B96E  16  16   LDA $16
04:B970  16  16   AND #$00FF        ; Use only the assembly byte at +16.
04:B973  16  16   STA $000C
04:B976  16  16   ASL A
04:B977  16  16   CLC
04:B978  16  16   ADC $000C         ; Build 3 times the assembly index.
04:B97B  16  16   TAX
04:B97C  16  16   LDA $3F8000,X     ; Load the low word of the long table pointer.
04:B980  16  16   STA $14           ; Temporarily use +14 as the selector table base.
04:B982  16  16   SEP #$20
04:B984   8  16   LDA $3F8002,X     ; Load its bank byte separately.
04:B988   8  16   PHA
04:B989   8  16   PLB               ; Select the table bank for indirect reads.
04:B98A   8  16   REP #$20
04:B98C  16  16   LDA $000E
04:B98F  16  16   AND #$00FF        ; Recover only the selector byte.
04:B992  16  16   ASL A             ; Scale by two. This shift also clears carry for any byte value.
04:B993  16  16   TAY
04:B994  16  16   LDA ($14),Y       ; Read a little-endian relative offset at the selected word.
04:B996  16  16   ADC $14           ; Add the base, producing the first script record.
```

### 04:B94A

Advance one tick, falling through to the next record only at zero.

```asm
; Source    M   X   Instruction       Interpretation
04:B94A   8   8   PHP
04:B94B   8   8   PHB
04:B94C   8   8   SEP #$30          ; Force byte registers after saving caller state.
04:B94E   8   8   DEC $13           ; On a supported ground start this runs on update 1. On an uninterrupted air start it first runs on update 2.
04:B950   8   8   BNE $04:B9AF      ; A nonzero duration leaves flags and the record pointer unchanged.
04:B952   8   8   LDA #$3F
04:B954   8   8   PHA
04:B955   8   8   PLB               ; Set the data bank to $3F.
04:B956   8   8   REP #$21          ; Select 16-bit A and clear carry.
04:B958  16   8   LDA $14
04:B95A  16   8   ADC #$0003        ; Step over a three-byte record.
04:B95D  16   8   LDY $0F
04:B95F  16   8   BPL $04:B998      ; For ordinary entries the next address is already resolved.
04:B961  16   8   STA $14           ; For bit 7, first point to the loop displacement word.
04:B963  16   8   ADC ($14)         ; Add that displacement. The saber action normally exits before this branch.
04:B965  16   8   BRA $04:B998      ; Use the same record loader as a fresh selection.
```

### 04:B998

Install the record and restore the saved bank and flags.

```asm
; Source    M   X   Instruction       Interpretation
04:B998  16  16   STA $14           ; The shared entry receives M16 and either index width. The direct-page store uses no index.
04:B99A  16  16   SEP #$30          ; Select byte loads.
04:B99C   8   8   LDA ($14)
04:B99E   8   8   STA $13           ; Install duration from record byte zero.
04:B9A0   8   8   LDY #$01
04:B9A2   8   8   LDA ($14),Y
04:B9A4   8   8   STA $0F           ; Install flags from byte one for the next action test.
04:B9A6   8   8   INY
04:B9A7   8   8   LDA ($14),Y
04:B9A9   8   8   STA $17           ; Store the final record byte.
04:B9AB   8   8   LDA #$80
04:B9AD   8   8   TSB $17           ; Set its high bit.
04:B9AF   8   8   PLB               ; Restore the caller data bank.
04:B9B0   8   8   PLP               ; Restore caller widths as well as condition codes.
```

### 04:B9B1

Return from animation operation.

```asm
; Source    M   X   Instruction       Interpretation
04:B9B1   8   8   RTL               ; The normal saber caller resumes with byte registers. A failed pool search may retain wide indices.
```

### 02:D8C4

Shared weapon pool search.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C4   8   8   REP #$30          ; Widen both accumulator and indices.
02:D8C6  16  16   LDX #$10D8        ; Start at $10D8.
02:D8C9  16  16   LDA $0000,X
02:D8CC  16  16   BEQ $02:D8C1      ; A zero word branches to the successful return.
02:D8CE  16  16   TXA
02:D8CF  16  16   CLC
02:D8D0  16  16   ADC #$0040        ; Advance by one 64-byte record.
02:D8D3  16  16   TAX
02:D8D4  16  16   CPX #$1318
02:D8D7  16  16   BCC $02:D8C9      ; Scan below the exclusive limit $1318 for nine records total.
02:D8D9  16  16   SEP #$20          ; Restore byte accumulator but keep X wide.
02:D8DB   8  16   LDA #$01          ; Return A equal to one with Z clear on exhaustion.
02:D8DD   8  16   RTL
```

### 02:D8C1

Free slot return.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set M and Z together, leaving X wide and pointing at the free record.
02:D8C3   8  16   RTL
```

### 04:AD9C

Blink reset on consumption.

```asm
; Source    M   X   Instruction       Interpretation
04:AD9C   8   8   PHX               ; Preserve X at its incoming width. The weapon initializer also calls this with X16.
04:AD9D   8   8   PHP
04:AD9E   8   8   LDA $AC
04:ADA0   8   8   BMI $04:ADA9      ; Skip both counter clears and the palette update for +AC bit 7.
04:ADA2   8   8   STZ $5B           ; Clear +5B and +5A.
04:ADA4   8   8   STZ $5A
04:ADA6   8   8   JSR $B6D6         ; Run the shared palette helper.
04:ADA9   8   8   PLP               ; Restore caller width before popping X.
```

### 04:ADAA

Return to the stock or slot handler.

```asm
; Source    M   X   Instruction       Interpretation
04:ADAA   8   8   PLX               ; Restore the same number of bytes saved by PHX.
04:ADAB   8   8   RTS
```

## Sources

- `docs/parity/secret-techniques.md`
- `tools/parity/extract_secret_techniques.py`
- `XSharp/Engine/Players/X3SaberActionControl.cs`
- `XSharp/Engine/Players/X3SaberAnimation.cs`
- `XSharp/Engine/Players/X3SaberData.g.cs`
- `XSharp.Tests/SaberControlTests.cs`

## Open questions

- Static discrepancy. In XSharp/Engine/Players/X3SaberActionControl.cs, X3SaberActionControl.Step defers both an air entry and a supported no-Jump ground entry. In XSharp.Tests/SaberControlTests.cs, SourceGroundAndAirSaberEmitOnUpdateEightAndCompleteOnOldTerminalMarker expects 8 and 54 for both. The ROM yields 7 and 53 for grounded X counted from action entry. Caller timing and the alignment of request, action entry and host frames remain unproven. Confirm with an original trace before changing gameplay.
- Calculated action updates exclude prior buster retirement and request dispatch. No emulator, controller traces or runtime tests were run here. Pauses, collisions, interruptions and repeated ground or air transitions can change elapsed time.
- Shared charge selection, dash and movement helpers, recipient damage, the later blade and wave lifetimes, story ownership and graphics upload timing are outside this review.
- The nonzero +B6 path uses the Zero resource. Its distinct duration is a ROM comparison, not a claim of Zero gameplay support in XSharp. Reachability of every rejected or unmatched input combination was not established.

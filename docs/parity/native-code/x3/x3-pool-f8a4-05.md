# X3 — Player effects with a Hyper Charge latch or helmet recovery marker

X3 USA effects $05, $06 and $07 share the $80:F8CE bridge in the twelve-slot $0B48 pool. The controller branches on subtype. Both confirmed constructors use ID seven. Subtype zero tracks the Hyper Charge selection and player latch. Subtype one announces successful helmet-chip recovery and expires on a pre-existing terminal marker. Allocation failure neither restores a spent recovery interval nor clears the newly set Hyper Charge latch. The separate bulk clear preserves seven but clears five and six. These pool-local IDs have no direct stage-placement family.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player effect direct page | +$00 | 1 | Status. Zero is free. Bit seven permits updates during the alternate scan. | `80:DC0E`, `80:DC2B`, `01:8874` |
| Player effect direct page | +$01 | 1 | Initialization latch. Zero becomes one and every nonzero value uses the active path. | `01:886C`, `01:8870` |
| Player effect direct page | +$05 | 2 | Player integer X copied on active calls. | `01:88A0` |
| Player effect direct page | +$08 | 2 | Player integer Y copied on active calls. | `01:88A5` |
| Player effect direct page | +$0A | 1 | ID byte used only by the common dispatcher for the three assigned aliases. | `80:DC52` |
| Player effect direct page | +$0B | 1 | Subtype. Controls the directory index and chooses persistent zero versus marker-limited nonzero. | `01:8885`, `01:88A9` |
| Player effect direct page | +$0F | 1 | Script flags. Bit seven is tested before advancement only for nonzero subtype. | `01:88C2` |
| Player effect direct page | +$11 | 1 | Attribute byte. The initial value uses mask $70 and bit two. Following updates copy all four upper bits from the player. | `01:8881`, `01:8894`, `01:8899` |
| Player effect direct page | +$16 | 1 | Directory selector derived from subtype plus $63. | `01:888A` |
| Low WRAM | $0A84 | 1 | Bit two gates subtype zero and can be cleared by a mismatched $0A0B. | `01:88AD`, `01:88BD` |
| Low WRAM | $0A0B | 1 | Value $12 sustains subtype zero while the flag remains set. | `01:88B4` |
| Low WRAM | $0A8E | 1 | Nonzero unconditionally cancels both paths before initialization. | `01:8851` |
| Low WRAM | $09DA | 1 | Values $2C and $76 force removal. | `01:8856` |
| Low WRAM | $09FF | 1 | Health tested in bits zero through six. | `01:8861` |
| Player direct page $09D8 | +$BF | 2 | Recovery period in eligible calls. Starts at 308 and reloads 180. Disqualification clears both bytes. | `04:A9F7`, `04:A9F9`, `04:AA07`, `04:AA0B`, `04:AA12` |
| Player direct page $09D8 | +$C1 | 1 | Recovery start latch. One skips the initial reload. | `04:A9F5`, `04:A9FC`, `04:AA00` |
| Low WRAM | $1FB7 | 4 | Four reserve bytes examined in increasing order when health is full. | `04:AA25`, `04:AA2E` |
| Low WRAM | $0000 | 1 | Constructor scratch holding subtype zero or one, copied only on allocation success. | `04:B6A2`, `04:B6A9`, `04:B6BA` |
| Player direct page $09D8 | +$AC | 1 | Hyper Charge flags at absolute $0A84. Bit two suppresses duplicate allocation, independently of the active bit seven. | `04:AA7B`, `04:AA98`, `04:AAA1` |
| Player direct page $09D8 | +$33 | 1 | Selected weapon at absolute $0A0B. Hyper Charge uses offset $12. | `04:AA62`, `01:88B4` |
| Effect slot indexed by X | +$0A | 1 | Independent of subtype, the bulk clear preserves IDs one, four and seven. Five and six are cleared. | `04:D4E8`, `04:D4EB`, `04:D4F3`, `04:D4FD` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:DC13` | `4C DC` | `80` | `80:DC4C` | `80:DC12` | Resolve the active effect. |
| `80:DC32` | `4C DC` | `80` | `80:DC4C` | `80:DC31` | Resolve a negative status on the alternate pass. |
| `80:F8AE` | `CE F8` | `80` | `80:F8CE` | `80:DC56` | Effect ID five. |
| `80:F8B0` | `CE F8` | `80` | `80:F8CE` | `80:DC56` | Effect ID six. |
| `80:F8B2` | `CE F8` | `80` | `80:F8CE` | `80:DC56` | Effect ID seven. |
| `80:F8CF` | `51 88 01` | encoded | `01:8851` | `80:F8CE` | Shared player effect controller. |
| `01:8869` | `28 D9 02` | encoded | `02:D928` | `01:8868` | Clear a canceled effect. |
| `01:888F` | `67 B9 04` | encoded | `04:B967` | `01:888E` | Initialize selector zero. |
| `01:88C7` | `4A B9 04` | encoded | `04:B94A` | `01:88C6` | Advance the effect. |
| `01:88CB` | `36 D6 02` | encoded | `02:D636` | `01:88CA` | Submit the advanced state. |
| `01:88CF` | `28 D9 02` | encoded | `02:D928` | `01:88CE` | Clear a completed effect. |
| `04:B6AD` | `73 D8 02` | encoded | `02:D873` | `04:B6AC` | Search the twelve-slot effect pool. |
| `04:AA41` | `A7 B6` | `04` | `04:B6A7` | `04:AA40` | Request one helmet recovery flash after incrementing. |
| `04:823D` | `E0 A9` | `04` | `04:A9E0` | `04:823C` | Run the recovery eligibility and countdown service. |
| `04:AA54` | `5C AA` | `04` | `04:AA5C` | `04:AA51` | Hyper Charge phase zero. |
| `04:AA9D` | `A2 B6` | `04` | `04:B6A2` | `04:AA9C` | Request persistent Hyper Charge effect. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DC06

Walk twelve 32-byte records in the player effect pool.

```asm
; Source    M   X   Instruction       Interpretation
80:DC06   8   8   REP #$20
80:DC08  16   8   LDA #$0B48        ; First direct page is $0B48.
80:DC0B  16   8   TCD
80:DC0C  16   8   SEP #$30          ; Use byte A and indexes for the record.
80:DC0E   8   8   LDA $00
80:DC10   8   8   BEQ $80:DC15      ; Skip only zero status in this pass.
80:DC12   8   8   JSR $DC4C         ; Enter the common ID resolver.
80:DC15   8   8   REP #$21
80:DC17  16   8   TDC
80:DC18  16   8   ADC #$0020        ; Advance by 32 with 16-bit A.
80:DC1B  16   8   CMP #$0CC8
80:DC1E  16   8   BCC $80:DC0B      ; Continue while the next direct page is below $0CC8.
80:DC20  16   8   SEP #$30
80:DC22   8   8   RTS
```

### 80:DC23

Use sign-gated dispatch on the alternate pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DC23   8   8   REP #$20
80:DC25  16   8   LDA #$0B48        ; Use the same pool.
80:DC28  16   8   TCD
80:DC29  16   8   SEP #$30
80:DC2B   8   8   LDA $00
80:DC2D   8   8   BEQ $80:DC3E      ; Skip empty records.
80:DC2F   8   8   BPL $80:DC36      ; Positive records can be submitted without running their controller.
80:DC31   8   8   JSR $DC4C         ; A negative status runs the same resolver as the ordinary pass.
80:DC34   8   8   BRA $80:DC3E
```

### 80:DC36

Check a retained submission on positive status.

```asm
; Source    M   X   Instruction       Interpretation
80:DC36   8   8   LDA $0E
80:DC38   8   8   BPL $80:DC3E      ; A clear +$0E high bit skips the entry.
80:DC3A   8   8   JSL $02D636       ; Submit without advancing the controller.
```

### 80:DC3E

Advance through the same twelve-record interval.

```asm
; Source    M   X   Instruction       Interpretation
80:DC3E   8   8   REP #$21
80:DC40  16   8   TDC
80:DC41  16   8   ADC #$0020        ; Use a $20-byte stride.
80:DC44  16   8   CMP #$0CC8
80:DC47  16   8   BCC $80:DC28      ; Dispatch ends before $0CC8.
80:DC49  16   8   SEP #$30
80:DC4B   8   8   RTS
```

### 80:DC4C

Resolve a pool-local ID using a program-bank word.

```asm
; Source    M   X   Instruction       Interpretation
80:DC4C   8   8   SEP #$20
80:DC4E   8   8   LDA #$80
80:DC50   8   8   TRB $0E           ; Clear the retained submission bit before invoking a controller.
80:DC52   8   8   LDA $0A           ; Read +$0A as a byte.
80:DC54   8   8   ASL A             ; Double the ID for a two-byte stride.
80:DC55   8   8   TAX
80:DC56   8   8   JMP ($F8A4,X)     ; Three adjacent words have the same target.
```

### 80:F8CE

Run the shared controller and return to the pool scan.

```asm
; Source    M   X   Instruction       Interpretation
80:F8CE   8   8   JSL $018851       ; One three-byte target is shared by IDs five, six and seven.
80:F8D2   8   8   RTS               ; Return to the caller of the resolver.
```

### 01:8851

Check cancellation before either setup or tracking.

```asm
; Source    M   X   Instruction       Interpretation
01:8851   8   8   LDA $0A8E
01:8854   8   8   BNE $01:8868      ; Any nonzero $0A8E immediately clears the record.
01:8856   8   8   LDA $09DA
01:8859   8   8   CMP #$2C
01:885B   8   8   BEQ $01:8868      ; Player state $2C cancels.
01:885D   8   8   CMP #$76
01:885F   8   8   BEQ $01:8868      ; Player state $76 also cancels.
01:8861   8   8   LDA $09FF
01:8864   8   8   AND #$7F          ; Ignore the top HP bit.
01:8866   8   8   BNE $01:886C      ; Only nonzero effective health continues.
01:8868   8   8   JML $02D928       ; These exits do not perform the conditional bit clear at $01:88BD.
```

### 01:886C

Initialize once, using the subtype and no further test of the ID.

```asm
; Source    M   X   Instruction       Interpretation
01:886C   8   8   LDA $01
01:886E   8   8   BNE $01:8892      ; Any nonzero mode uses the tracking path.
01:8870   8   8   INC $01           ; Increment mode zero to one.
01:8872   8   8   LDA #$80
01:8874   8   8   TSB $00           ; Set the negative status bit without losing previous status bits. This enables the alternate dispatch.
01:8876   8   8   LDA #$02
01:8878   8   8   STA $12           ; Select group two.
01:887A   8   8   LDA $09E9
01:887D   8   8   AND #$70
01:887F   8   8   ORA #$04
01:8881   8   8   STA $11           ; Initial attributes use player bits four through six and set bit two.
01:8883   8   8   STZ $18           ; Clear +$18.
01:8885   8   8   LDA $0B
01:8887   8   8   CLC
01:8888   8   8   ADC #$63          ; The directory is subtype plus $63 in byte arithmetic. No mask or bounds check appears.
01:888A   8   8   STA $16
01:888C   8   8   LDA #$00
01:888E   8   8   JML $04B967       ; Select script zero and return. No position copy, advance or submission occurs on this call.
```

### 01:8892

Track the player before evaluating subtype-specific lifetime.

```asm
; Source    M   X   Instruction       Interpretation
01:8892   8   8   LDA #$F0
01:8894   8   8   TRB $11           ; Clear the effect high nibble without changing its low nibble.
01:8896   8   8   AND $09E9         ; AND still uses $F0 because TRB left A unchanged.
01:8899   8   8   TSB $11           ; Merge the high nibble of player flags, including bit seven on this path.
01:889B   8   8   REP #$20
01:889D  16   8   LDA $09DD
01:88A0  16   8   STA $05           ; Copy the player integer X word without a fraction.
01:88A2  16   8   LDA $09E0
01:88A5  16   8   STA $08           ; Copy the player integer Y word.
01:88A7  16   8   SEP #$20
01:88A9   8   8   LDA $0B
01:88AB   8   8   BNE $01:88C2      ; All nonzero subtypes share the marker gate.
01:88AD   8   8   LDA $0A84
01:88B0   8   8   BIT #$04          ; Subtype zero requires bit two in $0A84.
01:88B2   8   8   BEQ $01:88CE      ; A clear bit goes straight to slot removal.
01:88B4   8   8   LDA $0A0B
01:88B7   8   8   CMP #$12
01:88B9   8   8   BEQ $01:88C6      ; When $0A0B equals $12, continue without testing the terminal flag.
01:88BB   8   8   LDA #$04
01:88BD   8   8   TRB $0A84         ; With the bit set and value different from $12, clear only bit two.
01:88C0   8   8   BRA $01:88CE      ; Retire without another advance or submit.
```

### 01:88C2

Decide whether to advance and submit.

```asm
; Source    M   X   Instruction       Interpretation
01:88C2   8   8   LDA $0F
01:88C4   8   8   BMI $01:88CE      ; For nonzero subtypes the pre-advance terminal bit ends the effect.
01:88C6   8   8   JSL $04B94A       ; Subtype zero can reach this point directly. Advance before submission.
01:88CA   8   8   JML $02D636       ; A terminal flag set by this advance still allows this submission. A nonzero subtype will remove on the next accepted call.
```

### 01:88CE

Retire a record after the local gate.

```asm
; Source    M   X   Instruction       Interpretation
01:88CE   8   8   JML $02D928       ; Shared header clear is the same service used by early cancellation.
```

### 04:B6A2

Prepare a persistent Hyper Charge notification.

```asm
; Source    M   X   Instruction       Interpretation
04:B6A2   8   8   STZ $0000         ; Subtype zero goes in absolute scratch $0000.
04:B6A5   8   8   BRA $04:B6AC      ; Use the shared ID seven allocator.
```

### 04:B6A7

Prepare the helmet recovery flash.

```asm
; Source    M   X   Instruction       Interpretation
04:B6A7   8   8   LDA #$01
04:B6A9   8   8   STA $0000         ; Store subtype one for the same ID seven.
```

### 04:B6AC

Search the small-effect pool.

```asm
; Source    M   X   Instruction       Interpretation
04:B6AC   8   8   JSL $02D873       ; The service returns byte A, 16-bit indexes and Z indicating an available record.
```

### 04:B6B0

Write type and subtype only on successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
04:B6B0   8  16   BNE $04:B6C0      ; Z clear skips the entire constructor.
04:B6B2   8  16   DEC $0000,X       ; Decrement the zero status byte to $FF, allowing both scans to run this record.
04:B6B5   8  16   LDA #$07
04:B6B7   8  16   STA $000A,X       ; Both request sites write ID seven.
04:B6BA   8  16   LDA $0000
04:B6BD   8  16   STA $000B,X       ; Copy only the selected subtype from scratch.
04:B6C0   8  16   SEP #$10          ; Return with byte indexes even after a failed request.
04:B6C2   8   8   RTS
```

### 02:D873

Probe headers in the same range as the effect scans.

```asm
; Source    M   X   Instruction       Interpretation
02:D873   8   8   REP #$30
02:D875  16  16   LDX #$0B48        ; Start at $0B48 with 16-bit A and X.
02:D878  16  16   LDA $0000,X       ; Read the two-byte status and initialization latch together.
02:D87B  16  16   BEQ $02:D8C1      ; A zero word selects the free-slot exit.
02:D87D  16  16   TXA
02:D87E  16  16   CLC
02:D87F  16  16   ADC #$0020        ; Probe every $20 bytes.
02:D882  16  16   TAX
02:D883  16  16   CPX #$0CC8
02:D886  16  16   BCC $02:D878      ; Stop at the exclusive bound $0CC8.
02:D888  16  16   SEP #$20
02:D88A   8  16   LDA #$01          ; Return byte one with Z clear and X still wide on failure.
02:D88C   8  16   RTL
```

### 02:D8C1

Return a free slot in X.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Force Z set and byte A while leaving 16-bit X intact.
02:D8C3   8  16   RTL
```

### 02:D928

Clear the effect header and marker words.

```asm
; Source    M   X   Instruction       Interpretation
02:D928   8   8   REP #$20
02:D92A  16   8   STZ $00           ; Zero the status and initialization latch as one word.
02:D92C  16   8   STZ $02           ; Clear the adjacent +$02 word.
02:D92E  16   8   STZ $0E           ; Clear +$0E and +$0F without clearing the entire record.
02:D930  16   8   SEP #$20
02:D932   8   8   RTL
```

### 04:A9E0

Qualify a helmet-chip recovery interval.

```asm
; Source    M   X   Instruction       Interpretation
04:A9E0   8   8   LDA $B6
04:A9E2   8   8   BNE $04:A9F5      ; A nonzero player +$B6 resets progress.
04:A9E4   8   8   LDA $1FD7
04:A9E7   8   8   BIT #$10
04:A9E9   8   8   BEQ $04:A9F5      ; Require helmet-chip ownership bit four.
04:A9EB   8   8   LDA $36
04:A9ED   8   8   ORA $37
04:A9EF   8   8   BNE $04:A9F5      ; Either held-input byte resets the timer.
04:A9F1   8   8   LDA $02
04:A9F3   8   8   BEQ $04:A9FC      ; Only idle player state zero advances.
04:A9F5   8   8   STZ $C1           ; Reset the start latch.
04:A9F7   8   8   STZ $BF
04:A9F9   8   8   STZ $C0           ; Both timer bytes clear.
04:A9FB   8   8   RTS
```

### 04:A9FC

Start or continue the recovery clock.

```asm
; Source    M   X   Instruction       Interpretation
04:A9FC   8   8   LDA $C1
04:A9FE   8   8   BNE $04:AA09      ; An existing latch skips the first reload.
04:AA00   8   8   INC $C1
04:AA02   8   8   REP #$20
04:AA04  16   8   LDA #$0134
04:AA07  16   8   STA $BF           ; Store 308 before decrementing on this same call.
04:AA09  16   8   REP #$20          ; Both the byte and word accumulator paths converge through a fixed-length REP.
04:AA0B  16   8   DEC $BF           ; Decrement the complete 16-bit timer.
```

### 04:AA0D

Reload before attempting either health or reserve recovery.

```asm
; Source    M   X   Instruction       Interpretation
04:AA0D  16   8   BNE $04:AA43      ; A nonzero remainder returns through the width restore.
04:AA0F  16   8   LDA #$00B4
04:AA12  16   8   STA $BF           ; Subsequent periods are 180 calls even when no resource can be filled.
04:AA14  16   8   SEP #$20
04:AA16   8   8   LDA $27
04:AA18   8   8   AND #$7F          ; Use only seven HP bits for comparison.
04:AA1A   8   8   CMP $1FD2
04:AA1D   8   8   BPL $04:AA23      ; When current health reaches the maximum in the normal range, examine reserves.
04:AA1F   8   8   INC $27           ; Otherwise increment the health byte before requesting a flash.
04:AA21   8   8   BRA $04:AA3A
```

### 04:AA23

Choose the first eligible reserve.

```asm
; Source    M   X   Instruction       Interpretation
04:AA23   8   8   LDX #$00
04:AA25   8   8   LDA $1FB7,X
04:AA28   8   8   BPL $04:AA33      ; Require the high bit.
04:AA2A   8   8   CMP #$8E
04:AA2C   8   8   BCS $04:AA33      ; Accept only $80 through $8D.
04:AA2E   8   8   INC $1FB7,X       ; Increment that reserve, then request the same notification as health recovery.
04:AA31   8   8   BRA $04:AA3A
```

### 04:AA33

Advance through four reserve bytes.

```asm
; Source    M   X   Instruction       Interpretation
04:AA33   8   8   INX
04:AA34   8   8   CPX #$04
04:AA36   8   8   BCC $04:AA25      ; Continue until all four have been tested.
04:AA38   8   8   BRA $04:AA43      ; With no eligible reserve, return without requesting an effect.
```

### 04:AA3A

Notify after a successful increment.

```asm
; Source    M   X   Instruction       Interpretation
04:AA3A   8   8   LDA #$16
04:AA3C   8   8   JSL $01802B       ; Issue the command before trying to allocate.
04:AA40   8   8   JSR $B6A7         ; Call the subtype-one wrapper. Exhaustion does not undo the earlier resource write.
```

### 04:AA43

Restore byte A before returning.

```asm
; Source    M   X   Instruction       Interpretation
04:AA43  16   8   SEP #$20          ; The timer branch can enter with 16-bit A. The other paths already have byte A.
04:AA45   8   8   RTS
```

### 04:823C

Attempt helmet recovery before player-state dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:823C   8   8   JSR $A9E0         ; The player direct page at $09D8 was installed by $04:8004 and $04:8007.
```

### 04:AA46

Dispatch the player Hyper Charge phases.

```asm
; Source    M   X   Instruction       Interpretation
04:AA46   8   8   LDA $1FCC
04:AA49   8   8   AND #$3F          ; Retain the six resource bits.
04:AA4B   8   8   BNE $04:AA4F
04:AA4D   8   8   STZ $BE           ; A zero amount resets the phase byte.
04:AA4F   8   8   LDX $BE
04:AA51   8   8   JMP ($AA54,X)     ; The phase-zero word selects the ready check described here.
```

### 04:AA5C

Qualify the Hyper Charge ready latch.

```asm
; Source    M   X   Instruction       Interpretation
04:AA5C   8   8   LDA $02
04:AA5E   8   8   CMP #$2C
04:AA60   8   8   BEQ $04:AABE      ; State $2C exits this phase.
04:AA62   8   8   LDA $33
04:AA64   8   8   CMP #$12
04:AA66   8   8   BNE $04:AABE      ; Require the selected weapon offset $12.
04:AA68   8   8   LDA $1FCC
04:AA6B   8   8   AND #$7F
04:AA6D   8   8   CMP #$5C
04:AA6F   8   8   BEQ $04:AA8E      ; After masking bit seven, exactly $5C permits the ready transition.
04:AA71   8   8   LDA #$20
04:AA73   8   8   TSB $AC           ; Block firing on a mismatch.
04:AA75   8   8   LDA #$80
04:AA77   8   8   TRB $AC           ; Clear the active bit.
04:AA79   8   8   LDA #$04
04:AA7B   8   8   TRB $AC           ; Test and clear bit two of player +$AC, the absolute $0A84 checked by the effect.
04:AA7D   8   8   BEQ $04:AABE      ; A previously clear latch avoids the cleanup.
04:AA7F   8   8   STZ $8E
04:AA81   8   8   STZ $8F
04:AA83   8   8   STZ $B7
04:AA85   8   8   STZ $5B
04:AA87   8   8   STZ $5A
04:AA89   8   8   STZ $82
04:AA8B   8   8   JMP $B6D6         ; Restore the normal selector after clearing the stock and timing fields.
```

### 04:AA8E

Request a persistent effect only when the latch changes from clear to set.

```asm
; Source    M   X   Instruction       Interpretation
04:AA8E   8   8   LDA #$02
04:AA90   8   8   STA $BE           ; Enter phase two.
04:AA92   8   8   LDA #$02
04:AA94   8   8   TSB $AC
04:AA96   8   8   LDA #$04
04:AA98   8   8   TSB $AC           ; Set bit two, with Z reporting whether it was previously clear.
04:AA9A   8   8   BNE $04:AA9F      ; A set latch suppresses another allocation.
04:AA9C   8   8   JSR $B6A2         ; Call the zero-subtype wrapper. A full pool leaves the latch set.
04:AA9F   8   8   LDA #$80
04:AAA1   8   8   TSB $AC           ; Set the active bit regardless of allocation success.
04:AAA3   8   8   STZ $57           ; Reset charge progress.
04:AAA5   8   8   LDA #$04
04:AAA7   8   8   STA $5B
04:AAA9   8   8   STA $5A
04:AAAB   8   8   BIT $1FB2
04:AAAE   8   8   BPL $04:AAB4      ; Select four or eight according to the sign bit of $1FB2.
04:AAB0   8   8   LDA #$08
04:AAB2   8   8   BRA $04:AAB6
```

### 04:AAB4

Complete the ready transition.

```asm
; Source    M   X   Instruction       Interpretation
04:AAB4   8   8   LDA #$04
04:AAB6   8   8   STA $82           ; Store the selected byte.
04:AAB8   8   8   LDA #$02
04:AABA   8   8   JSL $01802B       ; Issue the command independently of effect allocation.
04:AABE   8   8   RTS               ; The phase-zero rejection branches also return here.
```

### 04:D4E5

Compare the three aliases under the separate bulk clear.

```asm
; Source    M   X   Instruction       Interpretation
04:D4E5  16  16   LDX #$0B48        ; The surrounding loop entered word widths via REP #$30 at $04:D4C9.
04:D4E8  16  16   LDA $000A,X
04:D4EB  16  16   AND #$00FF        ; Isolate the ID, discarding the adjacent subtype.
04:D4EE  16  16   CMP #$0001
04:D4F1  16  16   BEQ $04:D506      ; Preserve ID one.
04:D4F3  16  16   CMP #$0007
04:D4F6  16  16   BEQ $04:D506      ; Preserve ID seven independently of its subtype.
04:D4F8  16  16   CMP #$0004
04:D4FB  16  16   BEQ $04:D506      ; Preserve ID four.
04:D4FD  16  16   STZ $0000,X       ; IDs five and six follow the clearing path despite sharing a controller with seven.
04:D500  16  16   STZ $0002,X
04:D503  16  16   STZ $000E,X       ; The three cleared words match the common header-clear offsets.
04:D506  16  16   TXA
04:D507  16  16   CLC
04:D508  16  16   ADC #$0020
04:D50B  16  16   TAX
04:D50C  16  16   CMP #$0CC8
04:D50F  16  16   BCC $04:D4E8      ; Process twelve records, then continue the larger cleanup in a different pool.
```

## Sources

- `docs/parity/native-dispatch/x3.md`
- `docs/parity/native-code/x3/x3-hyper-charge.md`
- `docs/parity/native-code/x3/x3-armor-shield.md`
- `tools/parity/extract_armor_source.py`
- `XSharp/Engine/Players/X3HelmetRecoveryFlashControl.cs`
- `XSharp/Engine/Entities/Effects/X3HelmetRecoveryFlashEffect.cs`
- `XSharp.Tests/PlayerHelmetRecoveryTests.cs`

## Open questions

- No writer allocating ID five or six into this pool was established. The three directory words prove common dispatch only. Matching numbers in a weapon, scene or projectile constructor are insufficient. The larger bulk-clear entry conditions were outside this review.
- X3HelmetRecoveryFlashControl models the subtype-one pre-advance marker and hidden initialization. Its host checks player object state. The one-to-one mapping of those conditions to $0A8E and the native state bytes, and the dispatch order on a moving player, need live verification.
- Subtype zero relies on the parent latch. A full pool or an early cancellation can leave it set without an effect. The local request site then skips another attempt until the latch clears. No frequency, recovery frame or runtime failure was measured.

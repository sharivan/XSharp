# X3 — Charge release and stored-shot blink preservation

The player dispatches seven charge phases by even byte offset. Release in phases $04, $06, $08 and $0A calls $04:AD76. Bit 7 of +AC suppresses the command and palette reset in that helper only. Each caller still decides which stocks and timers to clear and whether to queue a shot. A separate helper at $04:AD88 retains the blink when a stored saber remains or +AC bit 7 is set. It saves the weapon index even for the wide-index caller. These are static results for X3 USA. Code and indexed jump words are in program bank $04. The player initializes direct page $09D8 and byte registers at $04:8002. Immediate byte operands and the dispatch steps confirm this width on the ordinary path. The allocation branch supplies M8 X16. The command queue restores status at $01:8046 and the palette routine restores byte widths at $04:B71A.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page | +$02 | 1 | Action byte. The exclusion predicate returns Z set for $0E, $16, $18, $1C, $22, $2E, $36 or $42. | `04:ADCA`, `04:ADE8` |
| Player direct page | +$33 | 1 | Weapon selection. Zero admits the buster stock path. Selection $12 exits the ordinary phase dispatcher and has a separate reset. | `04:ABA0`, `04:ADAC`, `04:B0A5` |
| Player direct page | +$37 | 1 | Held buttons. Mask $40 distinguishes continued charge from release. | `04:ABC5`, `04:AC10`, `04:AC46`, `04:ACB8`, `04:AD2C` |
| Player direct page | +$57 | 1 | Unsigned charge count. Thresholds shown are 20, 80 and 140 updates. The subsequent threshold of 200 is in the saber review. Maximum phase writes 201 even on release. | `04:ABD3`, `04:ABE3`, `04:AC33`, `04:AC8E`, `04:AD2A` |
| Player direct page | +$58 | 1 | Even byte offset in the seven-word charge table. Zero is idle, two begins counting, four and six handle ordinary releases, eight and ten handle stored shots, and twelve retains the saber. | `04:ABB0`, `04:ABD1`, `04:ABFB`, `04:AC43`, `04:ACA3`, `04:AD6C`, `04:AD73` |
| Player direct page | +$59 | 1 | Queued request. Values in these release paths include $02 for phase four, $04 for a diverted high charge, and $06 for a support shot. | `04:AC28`, `04:ADBF`, `04:AD49`, `04:9C66` |
| Player direct page | +$5A | 1 | Blink countdown byte. A secondary shot followed by a saber can preserve its current remaining value. | `04:AC1F`, `04:AC55`, `04:ACA9`, `04:AD94`, `04:ADB2`, `04:B0BB` |
| Player direct page | +$5B | 1 | Blink level byte. Thresholds set 4, 2 and 1. Clearing the level is a caller or $AD88 decision, independent of the command call. | `04:ABF3`, `04:AC3D`, `04:ACA7`, `04:AD92`, `04:ADB0`, `04:B0B9` |
| Player direct page | +$82 | 1 | Palette program index, zero on an unstocked first threshold and $0C at the two-stock threshold. | `04:ABF7`, `04:ACAD` |
| Player direct page | +$87 | 1 | Bit 0 guards the first threshold request. The common cleanup clears only bit 6 and does not branch on its old value. | `04:ABFD`, `04:AD7D` |
| Player direct page | +$8E | 1 | First arm stock. Queued support shots and unmatched high-phase releases clear it. A pending stock suppresses the four clears at $B050. | `04:ACB1`, `04:ACF3`, `04:AD60`, `04:ADC3`, `04:B049` |
| Player direct page | +$8F | 1 | Secondary arm stock. A nonzero byte protects the current blink in early release handlers. A queued or initialized secondary shot clears this before testing the saber. | `04:AC19`, `04:AC4F`, `04:ACB3`, `04:9C68`, `04:9CC6` |
| Player direct page | +$A5 | 1 | Bit 3 suppresses duplicate secondary requests and is set after successful slot initialization. | `04:9C51`, `04:9AFF` |
| Player direct page | +$A9 | 1 | Request modifier. The support route sets $08. Ordinary and diverted requests clear the byte. | `04:AC2A`, `04:ACE0`, `04:AD4D`, `04:ADC1` |
| Player direct page | +$AC | 1 | Bit 7 bypasses the common release cleanup and the secondary blink reset. Bit 5 is set by continued Shot input. Hyper Charge exit clears bits 7, 2 and 1. | `04:AD76`, `04:AD8A`, `04:AD34`, `04:B0AF` |
| Player direct page | +$B6 | 1 | Character byte. Zero identifies X. The slot ID index combines twice this value and the secondary stock. | `04:AC96`, `04:9C5B`, `04:9CB3`, `04:9CCB` |
| Player direct page | +$B7 | 1 | Nonzero saber stock preserves the blink during secondary consumption and selects phase $0C after a maximum buster release. | `04:ABCB`, `04:AD62`, `04:AD6F`, `04:AD8E`, `04:ADB6`, `04:B0B5` |
| Allocated weapon record at 16-bit X | +$0A | 2 | Adjacent bytes for weapon ID and character subtype. X is the absolute slot address, retained through the conditional cleanup. | `04:9CBF`, `04:9CCD` |
| DB:$B332 request bytes | +$00 | 3 | Under the standard DB assumption, offsets zero through two contain $00, $02 and $08. Stock values one and two select the two nonzero requests by byte index. | `04:9C5F`, `04:ACD9` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:ABB5` | `C3 AB` | `04` | `04:ABC3` | `04:ABB2` | Program bank $04, phase offset $00 selects idle. |
| `04:ABB7` | `D6 AB` | `04` | `04:ABD6` | `04:ABB2` | Program bank $04, phase offset $02 selects early charging. |
| `04:ABB9` | `10 AC` | `04` | `04:AC10` | `04:ABB2` | Program bank $04, phase offset $04 selects first threshold. |
| `04:ABBB` | `46 AC` | `04` | `04:AC46` | `04:ABB2` | Program bank $04, phase offset $06 selects ordinary full charge. |
| `04:ABBD` | `B8 AC` | `04` | `04:ACB8` | `04:ABB2` | Program bank $04, phase offset $08 selects stored arm shots. |
| `04:ABBF` | `28 AD` | `04` | `04:AD28` | `04:ABB2` | Program bank $04, phase offset $0A selects maximum charge. |
| `04:ABC1` | `6F AD` | `04` | `04:AD6F` | `04:ABB2` | Program bank $04, phase offset $0C selects stored saber. |
| `04:AC17` | `76 AD` | `04` | `04:AD76` | `04:AC16` | Common release cleanup from phase four. |
| `04:AC4D` | `76 AD` | `04` | `04:AD76` | `04:AC4C` | Common release cleanup from phase six. |
| `04:ACBF` | `76 AD` | `04` | `04:AD76` | `04:ACBE` | Common release cleanup from phase eight. |
| `04:AD39` | `76 AD` | `04` | `04:AD76` | `04:AD38` | Common release cleanup from maximum charge. |
| `04:B04E` | `76 AD` | `04` | `04:AD76` | `04:B04D` | Common release cleanup from weapon selection with no first stock. |
| `04:B0C0` | `76 AD` | `04` | `04:AD76` | `04:B0BF` | Common release cleanup from Hyper Charge exit. |
| `04:AD82` | `2B 80 01` | encoded | `01:802B` | `04:AD81` | Long CPU command call. The status register is saved and restored by the producer. |
| `04:AD86` | `D6 B6` | `04` | `04:B6D6` | `04:AD85` | Palette service tail call. The service returns directly to the original caller. |
| `04:AD97` | `D6 B6` | `04` | `04:B6D6` | `04:AD96` | Palette service call inside the register-saving wrapper. |
| `04:9C6D` | `88 AD` | `04` | `04:AD88` | `04:9C6C` | Tail call after a queued secondary stock request with byte indices. |
| `04:9CC9` | `88 AD` | `04` | `04:AD88` | `04:9CC8` | Call during secondary slot setup with a 16-bit weapon index. |
| `04:9AF5` | `C4 D8 02` | encoded | `02:D8C4` | `04:9AF4` | The shared slot search returns M8 X16. |
| `04:9AFB` | `A6 9C` | `04` | `04:9CA6` | `04:9AFA` | Initialize the allocated secondary weapon. |
| `04:ACC2` | `AC AD` | `04` | `04:ADAC` | `04:ACC1` | Nonzero selection diversion for phase eight. |
| `04:AD3C` | `AC AD` | `04` | `04:ADAC` | `04:AD3B` | Same diversion for maximum charge. |
| `04:AC22` | `CA AD` | `04` | `04:ADCA` | `04:AC21` | Check action exclusions after the first threshold release. |
| `04:ADB9` | `CA AD` | `04` | `04:ADCA` | `04:ADB8` | Check action exclusions after discarding the stocks for a nonzero selection. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:ABA0

Guard and dispatch by the charge phase.

```asm
; Source    M   X   Instruction       Interpretation
04:ABA0   8   8   LDA $33
04:ABA2   8   8   CMP #$12
04:ABA4   8   8   BEQ $04:AB60      ; Selection $12 takes the return at $AB60.
04:ABA6   8   8   LDA $A3
04:ABA8   8   8   CMP #$8E
04:ABAA   8   8   BEQ $04:AB60      ; A deferred code of $8E takes the same return.
04:ABAC   8   8   LDA $6E
04:ABAE   8   8   BNE $04:AB60      ; A nonzero control lock suppresses this dispatch.
04:ABB0   8   8   LDX $58           ; Read +58 as a byte index. The normal values are even from zero through $0C.
04:ABB2   8   8   JMP ($ABB5,X)     ; Use a little-endian program-bank word at $04:ABB5 plus the byte index. No additional scaling.
```

### 04:ABC3

Phase zero refuses a new charge while stock remains.

```asm
; Source    M   X   Instruction       Interpretation
04:ABC3   8   8   LDA #$40
04:ABC5   8   8   BIT $37
04:ABC7   8   8   BEQ $04:ABD3      ; Without held Shot, go directly to counter reset.
04:ABC9   8   8   LDA $8F
04:ABCB   8   8   ORA $B7
04:ABCD   8   8   BNE $04:ABD3      ; Either a secondary stock or a stored saber prevents the phase change.
04:ABCF   8   8   LDA #$02
04:ABD1   8   8   STA $58           ; Enter phase two.
04:ABD3   8   8   STZ $57           ; Reset the charge count on all phase-zero paths.
04:ABD5   8   8   RTS
```

### 04:ABD6

Phase two release precedes common cleanup.

```asm
; Source    M   X   Instruction       Interpretation
04:ABD6   8   8   LDA $37
04:ABD8   8   8   BIT #$40
04:ABDA   8   8   BNE $04:ABDF      ; Held Shot continues to the count.
04:ABDC   8   8   STZ $58           ; Early release simply clears the phase.
04:ABDE   8   8   RTS
```

### 04:ABDF

First threshold and blink setup.

```asm
; Source    M   X   Instruction       Interpretation
04:ABDF   8   8   LDA #$20
04:ABE1   8   8   TSB $AC           ; Set +AC bit 5 for the held input.
04:ABE3   8   8   INC $57           ; Increment before comparing against decimal 20.
04:ABE5   8   8   LDA $57
04:ABE7   8   8   CMP #$14
04:ABE9   8   8   BCC $04:AC0F      ; Below threshold, return.
04:ABEB   8   8   LDA $8F
04:ABED   8   8   ORA $B7
04:ABEF   8   8   BNE $04:ABF9      ; Retain existing blink state if +8F or +B7 is nonzero.
04:ABF1   8   8   LDA #$04
04:ABF3   8   8   STA $5B           ; Write four to both the level and countdown.
04:ABF5   8   8   STA $5A
04:ABF7   8   8   STZ $82           ; Reset the palette program index.
04:ABF9   8   8   LDA #$04
04:ABFB   8   8   STA $58           ; Set phase four even when blink setup was skipped.
04:ABFD   8   8   LDA $87
04:ABFF   8   8   LSR A
04:AC00   8   8   BCS $04:AC0F      ; The carry is old bit 0 of +87. When set, skip the command and effect request.
04:AC02   8   8   LDA #$02
04:AC04   8   8   JSL $01802B       ; Invoke the CPU command producer with byte widths restored on return.
04:AC08   8   8   LDA #$01
04:AC0A   8   8   TSB $A5           ; Latch bit 0 of +A5.
04:AC0C   8   8   JMP $B691         ; Tail-call the effect helper.
```

### 04:AC0F

Threshold return.

```asm
; Source    M   X   Instruction       Interpretation
04:AC0F   8   8   RTS               ; Return without additional phase updates.
```

### 04:AC10

Phase four release separates cleanup from admission.

```asm
; Source    M   X   Instruction       Interpretation
04:AC10   8   8   LDA $37
04:AC12   8   8   BIT #$40
04:AC14   8   8   BNE $04:AC2F      ; Continue charging while Shot remains held.
04:AC16   8   8   JSR $AD76         ; Run the common helper before testing the remaining stock.
04:AC19   8   8   LDA $8F
04:AC1B   8   8   BNE $04:AC21      ; A pending +8F skips both blink clears, regardless of the +AC guard.
04:AC1D   8   8   STZ $5B           ; Clear the level, then the timer at +5A.
04:AC1F   8   8   STZ $5A
04:AC21   8   8   JSR $ADCA         ; Get the action exclusion result in Z.
04:AC24   8   8   BEQ $04:AC2C      ; An excluded action skips queuing the shot but still clears the phase.
04:AC26   8   8   LDA #$02
04:AC28   8   8   STA $59           ; Queue request $02.
04:AC2A   8   8   STZ $A9           ; Clear its modifier.
04:AC2C   8   8   STZ $58           ; Return the charge phase to zero.
04:AC2E   8   8   RTS
```

### 04:AC2F

Phase four held path.

```asm
; Source    M   X   Instruction       Interpretation
04:AC2F   8   8   LDA #$20
04:AC31   8   8   TSB $AC           ; Set the held latch.
04:AC33   8   8   INC $57           ; Advance the byte count.
04:AC35   8   8   LDA $57
04:AC37   8   8   CMP #$50
04:AC39   8   8   BCC $04:AC45      ; Return before promotion if the count is below decimal 80.
04:AC3B   8   8   LDA #$02
04:AC3D   8   8   STA $5B           ; Set level and timer to two.
04:AC3F   8   8   STA $5A
04:AC41   8   8   LDA #$06
04:AC43   8   8   STA $58           ; Promote to phase six.
04:AC45   8   8   RTS
```

### 04:AC46

Phase six release uses the same stock exception.

```asm
; Source    M   X   Instruction       Interpretation
04:AC46   8   8   LDA $37
04:AC48   8   8   BIT #$40
04:AC4A   8   8   BNE $04:AC8A      ; Held Shot branches to the 140-count test.
04:AC4C   8   8   JSR $AD76         ; Run common cleanup on release.
04:AC4F   8   8   LDA $8F
04:AC51   8   8   BNE $04:AC57      ; With +8F nonzero, preserve both blink fields at this point.
04:AC53   8   8   STZ $5B           ; Otherwise clear +5B and +5A. The subsequent request and optional saber storage are documented with the Z-Saber.
04:AC55   8   8   STZ $5A
```

### 04:AC8A

Phase six held path can create the first two stocks.

```asm
; Source    M   X   Instruction       Interpretation
04:AC8A   8   8   LDA #$20
04:AC8C   8   8   TSB $AC           ; Set the held latch.
04:AC8E   8   8   INC $57           ; Increment the byte count.
04:AC90   8   8   LDA $57
04:AC92   8   8   CMP #$8C
04:AC94   8   8   BCC $04:ACB7      ; Remain here below decimal 140.
04:AC96   8   8   LDA $B6
04:AC98   8   8   BNE $04:ACA1      ; Nonzero +B6 bypasses the equipment check.
04:AC9A   8   8   LDA $1FD1
04:AC9D   8   8   BIT #$02
04:AC9F   8   8   BEQ $04:ACB7      ; For X, require bit 1 of the equipment flags.
04:ACA1   8   8   LDA #$08
04:ACA3   8   8   STA $58           ; Promote to phase eight.
04:ACA5   8   8   LDA #$01
04:ACA7   8   8   STA $5B           ; Write one to +5B and +5A.
04:ACA9   8   8   STA $5A
04:ACAB   8   8   LDA #$0C
04:ACAD   8   8   STA $82           ; Select palette program index $0C.
04:ACAF   8   8   LDA #$01
04:ACB1   8   8   STA $8E           ; Write one to both +8E and +8F.
04:ACB3   8   8   STA $8F
04:ACB5   8   8   STZ $B7           ; Discard an old saber stock.
04:ACB7   8   8   RTS
```

### 04:ACB8

Phase eight release before maximum charge.

```asm
; Source    M   X   Instruction       Interpretation
04:ACB8   8   8   LDA $37
04:ACBA   8   8   BIT #$40
04:ACBC   8   8   BNE $04:ACF8      ; Held Shot continues to the maximum threshold at $ACF8.
04:ACBE   8   8   JSR $AD76         ; Run common cleanup before choosing the request.
04:ACC1   8   8   JSR $ADAC         ; Nonzero weapon selection can fully consume this path.
04:ACC4   8   8   BNE $04:AD27      ; Return via $AD27 if that helper handled it.
04:ACC6   8   8   JSR $ADEB         ; Get the action match in Z and the support distinction in V.
04:ACC9   8   8   BNE $04:ACE9      ; An unmatched primary action goes to the airborne test.
04:ACCB   8   8   BVC $04:ACE4      ; A primary match with V clear selects the ground setter.
04:ACCD   8   8   LDA $B6
04:ACCF   8   8   BNE $04:ACD7      ; The alternate character uses the indexed request.
04:ACD1   8   8   LDA #$06
04:ACD3   8   8   STA $59           ; For X, queue $06 on the support route.
04:ACD5   8   8   BRA $04:ACDE      ; Join the modifier write.
```

### 04:ACD7

Phase eight alternate support selection and common modifier.

```asm
; Source    M   X   Instruction       Interpretation
04:ACD7   8   8   LDX $8F           ; Use the secondary stock directly as a byte index.
04:ACD9   8   8   LDA $B332,X       ; Read DB:$B332 plus that index. No doubling.
04:ACDC   8   8   STA $59           ; Queue the result.
04:ACDE   8   8   LDA #$08
04:ACE0   8   8   STA $A9           ; Both support paths set the modifier to $08.
04:ACE2   8   8   BRA $04:ACF3      ; Clear the first stock before clearing the phase.
```

### 04:ACE4

Ground request from phase eight.

```asm
; Source    M   X   Instruction       Interpretation
04:ACE4   8   8   JSR $A873         ; The setter requests player action $4A.
04:ACE7   8   8   BRA $04:ACF5      ; Skip the first-stock clear.
```

### 04:ACE9

Air request from phase eight.

```asm
; Source    M   X   Instruction       Interpretation
04:ACE9   8   8   JSR $AE1F         ; Classify the remaining air actions.
04:ACEC   8   8   BNE $04:ACF3      ; On no match, discard the first stock.
04:ACEE   8   8   JSR $A888         ; The setter requests player action $4E.
04:ACF1   8   8   BRA $04:ACF5      ; Retain the first stock on this recognized route.
```

### 04:ACF3

Phase eight release exit.

```asm
; Source    M   X   Instruction       Interpretation
04:ACF3   8   8   STZ $8E           ; Support and unmatched routes clear the first stock.
04:ACF5   8   8   STZ $58           ; All normal release routes leave phase eight.
04:ACF7   8   8   RTS
```

### 04:AD28

Maximum-charge hold saturates the counter.

```asm
; Source    M   X   Instruction       Interpretation
04:AD28   8   8   LDA #$C9
04:AD2A   8   8   STA $57           ; Store decimal 201 before testing the button, including on release.
04:AD2C   8   8   LDA $37
04:AD2E   8   8   BIT #$40
04:AD30   8   8   BEQ $04:AD38      ; Released Shot enters the common cleanup.
04:AD32   8   8   LDA #$20
04:AD34   8   8   TSB $AC           ; Held Shot sets bit 5.
04:AD36   8   8   BRA $04:AD6E      ; Return without changing the existing maximum phase.
```

### 04:AD38

Phase $0A release checks the same weapon diversion.

```asm
; Source    M   X   Instruction       Interpretation
04:AD38   8   8   JSR $AD76         ; Run common cleanup.
04:AD3B   8   8   JSR $ADAC         ; Process a nonzero selection if present.
04:AD3E   8   8   BNE $04:AD6E      ; The diversion already reset stocks and phase.
04:AD40   8   8   JSR $ADEB         ; Classify the action.
04:AD43   8   8   BNE $04:AD56      ; Unmatched actions need the air test.
04:AD45   8   8   BVC $04:AD51      ; Primary match with V clear requests ground action.
04:AD47   8   8   LDA #$06
04:AD49   8   8   STA $59           ; The support route always queues $06 here.
04:AD4B   8   8   LDA #$08
04:AD4D   8   8   STA $A9           ; Write modifier $08.
04:AD4F   8   8   BRA $04:AD60      ; Clear the first stock before testing the saber.
```

### 04:AD51

Ground request at maximum charge.

```asm
; Source    M   X   Instruction       Interpretation
04:AD51   8   8   JSR $A873         ; Install action $4A.
04:AD54   8   8   BRA $04:AD62      ; Retain +8E and check the saber.
```

### 04:AD56

Air request at maximum charge.

```asm
; Source    M   X   Instruction       Interpretation
04:AD56   8   8   JSR $AE1F         ; Test the air action group.
04:AD59   8   8   BNE $04:AD60      ; Failure clears +8E.
04:AD5B   8   8   JSR $A888         ; Install action $4E.
04:AD5E   8   8   BRA $04:AD62      ; Retain +8E and check the saber.
```

### 04:AD60

Choose the post-release phase.

```asm
; Source    M   X   Instruction       Interpretation
04:AD60   8   8   STZ $8E           ; Support and unmatched paths clear the first stock.
04:AD62   8   8   LDA $B7
04:AD64   8   8   BNE $04:AD6A      ; A nonzero saber byte selects the stored phase.
04:AD66   8   8   STZ $58           ; Clear the phase if there is no saber.
04:AD68   8   8   BRA $04:AD6E      ; Skip the stored phase write.
```

### 04:AD6A

Enter the stored saber phase.

```asm
; Source    M   X   Instruction       Interpretation
04:AD6A   8   8   LDA #$0C
04:AD6C   8   8   STA $58           ; Write phase $0C without restarting the blink.
04:AD6E   8   8   RTS               ; Common maximum charge return.
```

### 04:AD6F

Phase $0C is retained only while the saber remains.

```asm
; Source    M   X   Instruction       Interpretation
04:AD6F   8   8   LDA $B7
04:AD71   8   8   BNE $04:AD75      ; Return immediately with +B7 nonzero.
04:AD73   8   8   STZ $58           ; Otherwise clear the phase.
04:AD75   8   8   RTS
```

### 04:AD76

Shared release helper tests only +AC bit 7.

```asm
; Source    M   X   Instruction       Interpretation
04:AD76   8   8   LDA $AC           ; Load the byte. The sign test is independent of the held-input bit 5.
04:AD78   8   8   BPL $04:AD7B      ; A clear high bit admits the cleanup body.
04:AD7A   8   8   RTS               ; Otherwise return directly to the caller. The caller can still clear the stock or blink.
```

### 04:AD7B

Clear a flag, issue the CPU command and tail-call the palette service.

```asm
; Source    M   X   Instruction       Interpretation
04:AD7B   8   8   LDA #$40
04:AD7D   8   8   TRB $87           ; Clear only bit 6 of +87. The Z result is not used as a condition.
04:AD7F   8   8   LDA #$03
04:AD81   8   8   JSL $01802B       ; Call the CPU command producer regardless of the bit's previous value.
04:AD85   8   8   JMP $B6D6         ; The palette helper returns directly to the release caller. No stock, phase or blink stores occur in $AD76 through $AD85.
```

### 04:AD88

Secondary-stock cleanup preserves the caller index and conditional blink.

```asm
; Source    M   X   Instruction       Interpretation
04:AD88   8   8   PHX               ; Save the incoming X before the status byte. Shown for the $9C6C byte-index caller. At $9CC8 the same opcode pushes a word.
04:AD89   8   8   PHP               ; Save the width flags so a palette helper that narrows X cannot corrupt the return stack.
04:AD8A   8   8   LDA $AC
04:AD8C   8   8   BMI $04:AD99      ; A set +AC bit 7 bypasses the entire reset.
04:AD8E   8   8   LDA $B7
04:AD90   8   8   BNE $04:AD99      ; Any nonzero saber stock also skips both timer writes and the palette call.
04:AD92   8   8   STZ $5B           ; Clear the blink level.
04:AD94   8   8   STZ $5A           ; Clear its countdown.
04:AD96   8   8   JSR $B6D6         ; Run the shared palette service. The service returns M8 X8.
04:AD99   8   8   PLP               ; Restore status before PLX. A skipped reset retains the incoming width throughout.
```

### 04:AD9A

Recover the saved index.

```asm
; Source    M   X   Instruction       Interpretation
04:AD9A   8   8   PLX               ; PLX restores one or two bytes according to the caller width. It sets N and Z from X after PLP, so callers cannot use Z as the prior saber test.
04:AD9B   8   8   RTS
```

### 04:ADAC

Nonzero weapon selection intercepts a high-phase release.

```asm
; Source    M   X   Instruction       Interpretation
04:ADAC   8   8   LDA $33
04:ADAE   8   8   BEQ $04:ADC9      ; Selection zero leaves Z set, returns immediately and preserves the stocks.
04:ADB0   8   8   STZ $5B           ; Clear the blink level and timer.
04:ADB2   8   8   STZ $5A
04:ADB4   8   8   STZ $8F           ; Clear the secondary stock.
04:ADB6   8   8   STZ $B7           ; Clear the stored saber before checking shot eligibility.
04:ADB8   8   8   JSR $ADCA         ; Call the action exclusion predicate.
04:ADBB   8   8   BEQ $04:ADC3      ; An excluded action skips the new request only.
04:ADBD   8   8   LDA #$04
04:ADBF   8   8   STA $59           ; Queue request $04 for an allowed action.
04:ADC1   8   8   STZ $A9           ; Clear the request modifier.
04:ADC3   8   8   STZ $8E           ; Clear the first stock on both allowed and excluded actions.
04:ADC5   8   8   STZ $58           ; Clear the charge phase.
04:ADC7   8   8   LDA #$01          ; Return A equal to one with Z clear to indicate that this helper handled the release.
04:ADC9   8   8   RTS
```

### 04:ADCA

Return Z set for an excluded player action.

```asm
; Source    M   X   Instruction       Interpretation
04:ADCA   8   8   LDA $02           ; Read the action as one byte.
04:ADCC   8   8   CMP #$0E
04:ADCE   8   8   BEQ $04:ADEA      ; Action $0E returns with Z set.
04:ADD0   8   8   CMP #$16
04:ADD2   8   8   BEQ $04:ADEA      ; Exclude $16.
04:ADD4   8   8   CMP #$18
04:ADD6   8   8   BEQ $04:ADEA      ; Exclude $18.
04:ADD8   8   8   CMP #$1C
04:ADDA   8   8   BEQ $04:ADEA      ; Exclude $1C.
04:ADDC   8   8   CMP #$22
04:ADDE   8   8   BEQ $04:ADEA      ; Exclude $22.
04:ADE0   8   8   CMP #$2E
04:ADE2   8   8   BEQ $04:ADEA      ; Exclude $2E.
04:ADE4   8   8   CMP #$36
04:ADE6   8   8   BEQ $04:ADEA      ; Exclude $36.
04:ADE8   8   8   CMP #$42          ; The last compare excludes $42. Any other remaining value returns Z clear.
04:ADEA   8   8   RTS
```

### 04:9C51

Byte-index secondary-stock request.

```asm
; Source    M   X   Instruction       Interpretation
04:9C51   8   8   LDA $A5
04:9C53   8   8   BIT #$08
04:9C55   8   8   BNE $04:9C6F      ; Bit 3 of +A5 blocks another request.
04:9C57   8   8   LDX $8F
04:9C59   8   8   BEQ $04:9C6F      ; No secondary stock returns without touching blink state.
04:9C5B   8   8   LDA $B6
04:9C5D   8   8   BNE $04:9C64      ; Nonzero character uses the literal request.
04:9C5F   8   8   LDA $B332,X       ; X indexes the request table with +8F. Under DB $06, values one and two select $02 and $08.
04:9C62   8   8   BRA $04:9C66      ; Join the request store.
```

### 04:9C64

Consume the queued secondary shot before conditional blink cleanup.

```asm
; Source    M   X   Instruction       Interpretation
04:9C64   8   8   LDA #$08          ; The other character selects $08 directly.
04:9C66   8   8   STA $59           ; Write the selected request.
04:9C68   8   8   STZ $8F           ; Clear the pending secondary stock, leaving +B7 intact.
04:9C6A   8   8   STZ $A9           ; Clear the request modifier.
04:9C6C   8   8   JMP $AD88         ; Tail-call the conditional helper with byte indices.
```

### 04:9C6F

No request.

```asm
; Source    M   X   Instruction       Interpretation
04:9C6F   8   8   RTS               ; Blocked or absent stock returns directly.
```

### 04:9AF0

Wide-index caller setup.

```asm
; Source    M   X   Instruction       Interpretation
04:9AF0   8   8   BIT $0F
04:9AF2   8   8   BVC $04:9B0B      ; The current animation flags must have bit 6 set to try allocating.
04:9AF4   8   8   JSL $02D8C4       ; The pool search leaves M8 X16 and returns Z set for a free slot.
```

### 04:9AF8

Preserve a live slot address across conditional cleanup.

```asm
; Source    M   X   Instruction       Interpretation
04:9AF8   8  16   BNE $04:9B0B      ; Allocation failure skips initialization.
04:9AFA   8  16   JSR $9CA6         ; Pass the absolute slot offset in 16-bit X.
04:9AFD   8  16   LDA #$08
04:9AFF   8  16   TSB $A5           ; Mark bit 3 of +A5 to suppress a duplicate secondary request.
04:9B01   8  16   LDA #$92
04:9B03   8  16   STA $003C,X       ; Write the slot-specific value via the recovered wide X.
04:9B06   8  16   STA $1F44         ; Mirror the byte globally.
04:9B09   8  16   SEP #$10          ; Only now restore byte indices.
```

### 04:9CA6

Secondary shot initialization uses X16 before and after the helper.

```asm
; Source    M   X   Instruction       Interpretation
04:9CA6   8  16   STZ $0018,X       ; Clear slot byte +18.
04:9CA9   8  16   STZ $90           ; Clear the player resume phase.
04:9CAB   8  16   LDA #$04
04:9CAD   8  16   STA $0012,X       ; Set slot byte +12 to four.
04:9CB0   8  16   LDA #$00
04:9CB2   8  16   XBA               ; Move the preceding zero to the hidden accumulator high byte.
04:9CB3   8  16   LDA $B6
04:9CB5   8  16   ASL A
04:9CB6   8  16   CLC
04:9CB7   8  16   ADC $8F           ; Add secondary stock to twice the character selector using byte arithmetic.
04:9CB9   8  16   AND #$FF
04:9CBB   8  16   TAY               ; Transfer the zero-extended byte sum to Y16.
04:9CBC   8  16   LDA $B3FC,Y       ; Read DB:$B3FC plus Y. This is an indexed byte read, not a pointer dereference.
04:9CBF   8  16   STA $000A,X       ; Store the selected weapon ID at slot +0A.
04:9CC2   8  16   INC A
04:9CC3   8  16   STA $1F1E         ; Write ID plus one to the global byte.
04:9CC6   8  16   STZ $8F           ; Consume the secondary stock.
04:9CC8   8  16   JSR $AD88         ; $AD88 must save the full X slot word here, including when $B6D6 resets the index width.
04:9CCB   8  16   LDA $B6
04:9CCD   8  16   STA $000B,X       ; Store the character selector at slot +0B after returning.
04:9CD0   8  16   LDA #$05
04:9CD2   8  16   JSL $01802B       ; Issue the CPU command. The shared activation tail begins at $9CD6.
```

### 04:B045

Weapon selection can clear remaining stocks independently of $AD76.

```asm
; Source    M   X   Instruction       Interpretation
04:B045   8   8   LDA #$02
04:B047   8   8   STA $11           ; Write two to +11 after the selection scan.
04:B049   8   8   LDA $8E
04:B04B   8   8   BNE $04:B058      ; A pending first stock skips the helper and the following four clears.
04:B04D   8   8   JSR $AD76         ; Attempt common cleanup.
04:B050   8   8   STZ $5B           ; Clear both blink fields even if the helper returned early.
04:B052   8   8   STZ $5A
04:B054   8   8   STZ $8F           ; Drop the second stock.
04:B056   8   8   STZ $B7           ; Drop the saber stock.
```

### 04:B0A5

Hyper Charge exit explicitly enables the common cleanup body.

```asm
; Source    M   X   Instruction       Interpretation
04:B0A5   8   8   LDA $33
04:B0A7   8   8   CMP #$12
04:B0A9   8   8   BNE $04:B0C4      ; Any selection other than $12 returns through $B0C4.
04:B0AB   8   8   STZ $BE           ; Clear +BE.
04:B0AD   8   8   LDA #$86
04:B0AF   8   8   TRB $AC           ; Clear mask $86, including the protective bit 7.
04:B0B1   8   8   STZ $8E           ; Clear both arm stocks.
04:B0B3   8   8   STZ $8F
04:B0B5   8   8   STZ $B7           ; Clear stored saber.
04:B0B7   8   8   STZ $58           ; Clear phase, blink level, blink timer and counter before calling.
04:B0B9   8   8   STZ $5B
04:B0BB   8   8   STZ $5A
04:B0BD   8   8   STZ $57
04:B0BF   8   8   JSR $AD76         ; The just-cleared high bit admits the normal cleanup path.
04:B0C2   8   8   BRA $04:B0C4      ; Branch to the immediate return.
```

### 04:B0C4

Hyper Charge helper return.

```asm
; Source    M   X   Instruction       Interpretation
04:B0C4   8   8   RTS               ; Return to the weapon-selection code.
```

## Sources

- `XSharp/Engine/Players/SnesBusterChargeControl.cs`
- `XSharp/Engine/Players/X3BusterChargeControl.cs`
- `XSharp.Tests/SaberControlTests.cs`
- `docs/parity/secret-techniques.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-hyper-charge.md`
- `docs/parity/native-code/x3/x3-z-saber.md`

## Open questions

- Static comparison with SnesBusterChargeControl.Step. Its phase 4 and 6 release clears PaletteLevel and PaletteTimer unconditionally before possible saber storage. The ROM skips that clear for nonzero +8F. Step also checks the second stock but omits the direct +B7 check in phase zero. Reachability of these combinations through normal gameplay and host-side guards was not established.
- SnesBusterChargeControl.ConsumeStored(true) preserves both timers for a stored saber, matching one branch of $AD88. It has no +AC bit 7 parameter. How Hyper Charge and other host logic enforce that guard remains open.
- Table reads at $B332 and $B3FC assume the ordinary data bank $06 installed at $00:8038. The reviewed subroutines do not establish DB themselves. Reaching them with every possible caller bank was not verified. Dispatch bounds describe the observed phase and stock writers, with no masking of invalid phase indices.
- Only the CPU command call and register preservation are considered. Palette contents, audio data, frame alignment, collision outcomes and actual in-game behavior were not tested.

# X3 — Auxiliary IDs $02 and $03 and the Parasitic Bomb attachment

USA X3 SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Two words in the $80:F8A4 pool share one body. A verified creator in weapon $1E requests ID $03, saves the reaction separately and links the child to the weapon slot. The child samples the live parent every visit. Only reaction $04 switches once to selector $07 below 60 remaining ticks. Both aliases use an auxiliary pool outside the stage placement families.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Auxiliary slot DP, $20-byte stride | +$00 | 1 | Activity. The creator increments zero to one. The ordinary pass accepts any nonzero value and the alternate pass dispatches only negative values. Allocation tests the whole two-byte header. | `80:DC0E`, `80:DC2F`, `01:97C8`, `02:D878`, `02:D92A` |
| Auxiliary slot DP, $20-byte stride | +$01 | 1 | One-time initialization phase. A nonzero byte bypasses all initial copies. Release clears it together with activity. | `01:85FC`, `01:8602`, `02:D92A` |
| Auxiliary slot DP, $20-byte stride | +$02 | 1 | Latch for the stationary selector change, reset at entry and set exactly once when the parent sample is below 60. | `01:8604`, `01:8654`, `01:865F` |
| Auxiliary slot DP, $20-byte stride | +$05 | 2 | Integer X copied each valid visit. The fractional byte at +$04 is outside the store. | `01:8642`, `01:8645` |
| Auxiliary slot DP, $20-byte stride | +$08 | 2 | Integer Y copied each valid visit. The fractional byte at +$07 is outside the store. | `01:8647`, `01:864A` |
| Auxiliary slot DP, $20-byte stride | +$0A | 1 | Auxiliary directory ID. $02 and $03 resolve to the same handler. Only $03 is confirmed for this creator. | `80:DC52`, `01:97CD` |
| Auxiliary slot DP, $20-byte stride | +$0B | 1 | Reaction copied once. Half the byte plus two chooses the initial selector, and only $04 permits selector seven. | `01:97D2`, `01:861D`, `01:864E` |
| Auxiliary slot DP, $20-byte stride | +$0C | 2 | Little-endian parent RAM address from TDC. Loaded into X16 for absolute indexed slot reads. No bank byte is stored. | `01:97E4`, `01:97E5`, `01:8606`, `01:8629` |
| Auxiliary slot DP, $20-byte stride | +$0E | 2 | Presentation bytes. The dispatcher clears bit 7 of the low byte, while release clears both bytes. | `80:DC36`, `80:DC50`, `02:D92E` |
| Auxiliary slot DP, $20-byte stride | +$10 | 1 | Fixed $FF value written on setup. Its separate interpretation remains unresolved. | `01:8616` |
| Auxiliary slot DP, $20-byte stride | +$11 | 1 | Inherit parent +$11 once before setting the selector. | `01:8618`, `01:861B` |
| Auxiliary slot DP, $20-byte stride | +$12 | 1 | Zeroed on setup. The shown child never tests it. | `01:8612` |
| Auxiliary slot DP, $20-byte stride | +$16 | 1 | Inherit the parent animation family before the call to the selector service. | `01:860D`, `01:8610`, `01:8623` |
| Auxiliary slot DP, $20-byte stride | +$18 | 1 | Separate single-byte property copied from the parent on initialization. | `01:8608`, `01:860B` |
| Carrier weapon DP | +$00 | 1 | Activity. The transition sets bit 6. A zero byte invalidates the attachment. | `01:976B`, `01:862B` |
| Carrier weapon DP | +$01 | 1 | Outer phase uses even byte offsets. $00 requests the child, $02 runs substates and $0A invalidates the child. | `01:976D`, `01:97AB`, `01:97BC`, `01:97BE`, `01:8630`, `01:99F3` |
| Carrier weapon DP | +$02 | 1 | Projectile result tested at capture, then cleared for wrap. Later becomes the reaction offset into the carrier substate table. | `01:9761`, `01:976F`, `01:97EA`, `01:9803` |
| Carrier weapon DP | +$03 | 1 | Incoming reaction copied to child +$0B, then reused by the parent as a stationary initialization marker. | `01:97D0`, `01:9801`, `01:9805`, `01:98C4`, `01:98C8` |
| Carrier weapon DP | +$0A | 1 | Weapon ID changes to $1E. The weapon dispatcher uses a different word table from that of the child. | `01:9767`, `80:DBFF` |
| Carrier weapon DP | +$0E | 1 | Nonzero presentation state is required by the child and independently tested by the parent. | `01:8637`, `01:979E` |
| Carrier weapon DP | +$0F | 1 | Bit 7 ends the wrap wait. | `01:97FB`, `01:97FD` |
| Carrier weapon DP | +$20 | 2 | Word assembled low byte first as $B92F at wrap completion and stationary entry. The rolling path conditionally copies the receiver word. | `01:9821`, `01:9825`, `01:98CC`, `01:98D0`, `01:98F0`, `01:98F5` |
| Carrier weapon DP | +$37 | 1 | Unsigned reaction timer. Seek counts up to 180, stationary and rolling count down from 240 on successful setup. The child only samples the stationary countdown. | `01:97DE`, `01:8658`, `01:982A`, `01:98D9`, `01:98F7` |
| Carrier weapon DP | +$38 | 2 | Word index of the linked receiver used for recentering and rolling checks. Distinct from the attachment link. | `01:9783`, `01:98E9` |
| Carrier weapon DP | +$3E | 1 | Additional carrier state reset only if allocation succeeds. | `01:97E0` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F8A8` | `C4 F8` | `80` | `80:F8C4` | `80:DC56` | Auxiliary ID $02, index $04. |
| `80:F8AA` | `C4 F8` | `80` | `80:F8C4` | `80:DC56` | Auxiliary ID $03, index $06, written by weapon $1E. |
| `80:F8C5` | `FC 85 01` | encoded | `01:85FC` | `80:F8C4` | Shared long-call operand for both aliases. |
| `80:F7E4` | `8A F8` | `80` | `80:F88A` | `80:DC03` | Weapon $1E uses index $3C. |
| `80:F88B` | `AB 97 01` | encoded | `01:97AB` | `80:F88A` | Long-call operand for the carrier controller. |
| `01:97B0` | `BC 97` | `01` | `01:97BC` | `01:97AD` | Phase $00 attempts the auxiliary allocation once. |
| `01:97B2` | `EA 97` | `01` | `01:97EA` | `01:97AD` | Phase $02 rejoins directly at the substate switch. |
| `01:97B4` | `EF 99` | `01` | `01:99EF` | `01:97AD` | Phase $04 routes to the termination marker. |
| `01:97B6` | `EF 99` | `01` | `01:99EF` | `01:97AD` | Phase $06 routes to the termination marker. |
| `01:97B8` | `EF 99` | `01` | `01:99EF` | `01:97AD` | Phase $08 routes to the termination marker. |
| `01:97BA` | `FA 99` | `01` | `01:99FA` | `01:97AD` | Phase $0A selects the follow-up handler. The attachment already treats this phase as terminal. |
| `01:97EF` | `F7 97` | `01` | `01:97F7` | `01:97EC` | Substate zero waits for wrap completion. |
| `01:97F1` | `2A 98` | `01` | `01:982A` | `01:97EC` | Reaction $02 becomes the seek substate. |
| `01:97F3` | `C2 98` | `01` | `01:98C2` | `01:97EC` | Reaction $04 becomes the stationary countdown substate. |
| `01:97F5` | `E7 98` | `01` | `01:98E7` | `01:97EC` | Reaction $06 becomes the rolling substate. |
| `01:96F5` | `61 97` | `01` | `01:9761` | `01:96EC` | Normal projectile phase $06 reaches the capture gate. |
| `01:96F7` | `61 97` | `01` | `01:9761` | `01:96EC` | Phase $08 reaches the same gate. |
| `01:8624` | `67 B9 04` | encoded | `04:B967` | `01:8623` | Initial selector service. |
| `01:863D` | `28 D9 02` | encoded | `02:D928` | `01:863C` | Release this auxiliary record. |
| `01:8664` | `67 B9 04` | encoded | `04:B967` | `01:8663` | Change the stationary selector. |
| `01:866A` | `4A B9 04` | encoded | `04:B94A` | `01:8669` | Ordinary sequence advance. |
| `01:866E` | `36 D6 02` | encoded | `02:D636` | `01:866D` | Shared presentation tail. |
| `01:97C3` | `73 D8 02` | encoded | `02:D873` | `01:97C2` | Allocate a $20-byte auxiliary slot. |
| `01:97DC` | `39 B9` | `06` | `06:B939` | `01:97DB` | One-byte timer seeds indexed by (reaction - 2) >> 1 under the documented DB=$06 assumption. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DC06

Ordinary auxiliary pass over twelve $20-byte slots.

```asm
; Source    M   X   Instruction       Interpretation
80:DC06   8   8   REP #$20
80:DC08  16   8   LDA #$0B48        ; Set DP to the first auxiliary record.
80:DC0B  16   8   TCD
80:DC0C  16   8   SEP #$30          ; Narrow both registers again for each visit.
80:DC0E   8   8   LDA $00
80:DC10   8   8   BEQ $80:DC15      ; Skip a zero activity byte. A freshly allocated $01 qualifies.
80:DC12   8   8   JSR $DC4C
80:DC15   8   8   REP #$21          ; Clear carry before adding the stride to the current DP.
80:DC17  16   8   TDC
80:DC18  16   8   ADC #$0020
80:DC1B  16   8   CMP #$0CC8        ; The next base must be below $0CC8, making $0CA8 the last base.
80:DC1E  16   8   BCC $80:DC0B
80:DC20  16   8   SEP #$30
80:DC22   8   8   RTS
```

### 80:DC23

Alternate pass distinguishes signed activity before dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:DC23   8   8   REP #$20
80:DC25  16   8   LDA #$0B48
80:DC28  16   8   TCD
80:DC29  16   8   SEP #$30
80:DC2B   8   8   LDA $00
80:DC2D   8   8   BEQ $80:DC3E      ; Empty slots go directly to the stride update.
80:DC2F   8   8   BPL $80:DC36      ; Nonzero positive activity bypasses the ID switch.
80:DC31   8   8   JSR $DC4C         ; Negative activity uses the same shared dispatcher as the ordinary pass.
80:DC34   8   8   BRA $80:DC3E
```

### 80:DC36

Alternate refresh for nonnegative active slots.

```asm
; Source    M   X   Instruction       Interpretation
80:DC36   8   8   LDA $0E
80:DC38   8   8   BPL $80:DC3E      ; Only bit 7 of the presentation byte permits this refresh.
80:DC3A   8   8   JSL $02D636       ; This call bypasses $01:85FC entirely.
```

### 80:DC3E

Advance the alternate scan with the same stride and bound.

```asm
; Source    M   X   Instruction       Interpretation
80:DC3E   8   8   REP #$21
80:DC40  16   8   TDC               ; Read the current DP so the next record starts $20 bytes later.
80:DC41  16   8   ADC #$0020
80:DC44  16   8   CMP #$0CC8
80:DC47  16   8   BCC $80:DC28
80:DC49  16   8   SEP #$30
80:DC4B   8   8   RTS
```

### 80:DC4C

Clear the presentation high bit and index the auxiliary ID table.

```asm
; Source    M   X   Instruction       Interpretation
80:DC4C   8   8   SEP #$20
80:DC4E   8   8   LDA #$80
80:DC50   8   8   TRB $0E           ; TRB clears bit 7 before running the handler.
80:DC52   8   8   LDA $0A           ; This is the local ID, distinct from the reaction stored at +$0B.
80:DC54   8   8   ASL A
80:DC55   8   8   TAX
80:DC56   8   8   JMP ($F8A4,X)     ; Use a doubled byte index and read a bank-$80 word.
```

### 80:F8C4

Common long-call bridge for auxiliary IDs $02 and $03.

```asm
; Source    M   X   Instruction       Interpretation
80:F8C4   8   8   JSL $0185FC       ; Both table words land on the same JSL. Its RTL return reaches this bridge RTS.
80:F8C8   8   8   RTS
```

### 01:85FC

Dispatch by zero versus nonzero phase.

```asm
; Source    M   X   Instruction       Interpretation
01:85FC   8   8   LDX $01           ; The scheduler supplied byte index registers. Read only +$01.
01:85FE   8   8   BNE $01:8627      ; Any nonzero phase skips initialization and rejoins at REP #$10.
```

### 01:8600

First visit initializes the attachment from its linked parent.

```asm
; Source    M   X   Instruction       Interpretation
01:8600   8   8   REP #$10          ; Widen the index for a 16-bit parent slot address.
01:8602   8  16   INC $01           ; Advance to phase one. Clear the alternate selector latch once.
01:8604   8  16   STZ $02
01:8606   8  16   LDX $0C           ; Dereference +$0C before the later lifetime checks.
01:8608   8  16   LDA $0018,X
01:860B   8  16   STA $18           ; Copy the parent byte at +$18.
01:860D   8  16   LDA $0016,X
01:8610   8  16   STA $16           ; Copy the animation family.
01:8612   8  16   STZ $12
01:8614   8  16   LDA #$FF
01:8616   8  16   STA $10           ; Store $FF at +$10 without modifying +$11.
01:8618   8  16   LDA $0011,X
01:861B   8  16   STA $11           ; Copy parent +$11 separately.
01:861D   8  16   LDA $0B           ; Use the saved reaction, independent of the current parent substate.
01:861F   8  16   LSR A
01:8620   8  16   CLC
01:8621   8  16   ADC #$02          ; The initial selector is 2 + floor(reaction / 2). Values $02, $04 and $06 give 3, 4 and 5.
01:8623   8  16   JSL $04B967       ; Set the initial selector, then continue directly to the checks on the same visit.
```

### 01:8627

Guard the parent link and tail-release the attachment on failure.

```asm
; Source    M   X   Instruction       Interpretation
01:8627   8   8   REP #$10          ; Repeat visits arrive with X8. First-visit fallthrough already has X16. REP unifies both paths.
01:8629   8  16   LDX $0C           ; Reload the parent after the animation helper.
01:862B   8  16   LDA $0000,X
01:862E   8  16   BEQ $01:863C      ; Zero parent activity releases immediately.
01:8630   8  16   LDA $0001,X
01:8633   8  16   CMP #$0A          ; Parent phase $0A also ends the link even with nonzero activity.
01:8635   8  16   BEQ $01:863C
01:8637   8  16   LDA $000E,X
01:863A   8  16   BNE $01:8640      ; Only a nonzero parent +$0E reaches coordinate copying.
01:863C   8  16   JML $02D928       ; Tail-release clears the child header and presentation words.
```

### 01:8640

Follow the parent integer coordinates.

```asm
; Source    M   X   Instruction       Interpretation
01:8640   8  16   REP #$20
01:8642  16  16   LDA $0005,X       ; Read two bytes for X without the fraction at +$04.
01:8645  16  16   STA $05
01:8647  16  16   LDA $0008,X       ; Read two bytes for Y without the fraction at +$07.
01:864A  16  16   STA $08
01:864C  16  16   SEP #$20          ; Return to byte tests while retaining the word parent index.
```

### 01:864E

Switch the stationary reaction once below the countdown threshold.

```asm
; Source    M   X   Instruction       Interpretation
01:864E   8  16   LDA $0B
01:8650   8  16   CMP #$04          ; Subtype $04 alone is eligible.
01:8652   8  16   BNE $01:8669
01:8654   8  16   LDA $02
01:8656   8  16   BNE $01:8669      ; The alternate selector can fire only while the latch remains zero.
01:8658   8  16   LDA $0037,X       ; Sample the parent countdown directly. This child never decrements it.
01:865B   8  16   CMP #$3C
01:865D   8  16   BCS $01:8669      ; Unsigned values $3C through $FF still use normal advancement. $3B is the first qualifying value counting down.
01:865F   8  16   INC $02           ; Latch before entering the setter.
01:8661   8  16   LDA #$07
01:8663   8  16   JSL $04B967       ; Select $07.
01:8667   8  16   BRA $01:866D      ; Skip the ordinary advance on this change, while still reaching the presentation helper.
```

### 01:8669

Advance ordinary visits and converge on the shared presentation tail.

```asm
; Source    M   X   Instruction       Interpretation
01:8669   8  16   JSL $04B94A       ; The initial selector may advance on its first visit too.
01:866D   8  16   JML $02D636       ; The special case enters here directly, bypassing the JSL.
```

### 02:D928

Release only the current auxiliary record.

```asm
; Source    M   X   Instruction       Interpretation
02:D928   8  16   REP #$20
02:D92A  16  16   STZ $00           ; Clear activity and phase together in word mode.
02:D92C  16  16   STZ $02           ; Clear the latch and adjacent byte.
02:D92E  16  16   STZ $0E           ; Clear both presentation bytes, leaving +$0C untouched.
02:D930  16  16   SEP #$20
02:D932   8  16   RTL
```

### 80:DBFF

Separate weapon table that leads to the verified creator.

```asm
; Source    M   X   Instruction       Interpretation
80:DBFF   8   8   LDA $0A           ; The carrier uses the weapon slot ID, independent of the auxiliary table.
80:DC01   8   8   ASL A
80:DC02   8   8   TAX
80:DC03   8   8   JMP ($F7A8,X)     ; The doubled ID selects a bank-$80 word.
```

### 80:F88A

Weapon $1E long-call bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F88A   8   8   JSL $0197AB       ; Pass the carrier direct page to bank $01.
80:F88E   8   8   RTS
```

### 01:97AB

Dispatch the carrier by an even phase byte.

```asm
; Source    M   X   Instruction       Interpretation
01:97AB   8   8   LDX $01
01:97AD   8   8   JMP ($97B0,X)     ; Use +$01 as a byte offset with no extra doubling.
```

### 01:97BC

Advance the carrier before requesting one auxiliary record.

```asm
; Source    M   X   Instruction       Interpretation
01:97BC   8   8   INC $01           ; Increment twice, moving to the next word offset even on failure.
01:97BE   8   8   INC $01
01:97C0   8   8   REP #$10
01:97C2   8  16   JSL $02D873       ; Request a vacant $20-byte record. The allocator returns M8 and X16.
```

### 02:D873

Scan the same twelve records for a zero header word.

```asm
; Source    M   X   Instruction       Interpretation
02:D873   8  16   REP #$30
02:D875  16  16   LDX #$0B48        ; Start at the first auxiliary base.
02:D878  16  16   LDA $0000,X       ; Both +$00 and +$01 must be zero, a stricter test than the scheduler byte.
02:D87B  16  16   BEQ $02:D8C1      ; On a match X still identifies the free slot.
02:D87D  16  16   TXA
02:D87E  16  16   CLC
02:D87F  16  16   ADC #$0020
02:D882  16  16   TAX
02:D883  16  16   CPX #$0CC8        ; Check the exclusive end.
02:D886  16  16   BCC $02:D878
02:D888  16  16   SEP #$20
02:D88A   8  16   LDA #$01          ; A nonzero byte clears Z to signal exhaustion.
02:D88C   8  16   RTL
```

### 02:D8C1

Free slot result.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set M and Z without narrowing X. The zero header also supplied a zero accumulator high byte.
02:D8C3   8  16   RTL
```

### 01:97C6

Populate the child ID, copied reaction and parent link only on success.

```asm
; Source    M   X   Instruction       Interpretation
01:97C6   8  16   BNE $01:97E8      ; Failure skips all child writes, the parent timer seed and the +$3E clear. No return to phase zero here.
01:97C8   8  16   INC $0000,X       ; Set the free header activity byte to one.
01:97CB   8  16   LDA #$03
01:97CD   8  16   STA $000A,X       ; The auxiliary ID is $03 for all reactions from this creator.
01:97D0   8  16   LDA $03
01:97D2   8  16   STA $000B,X       ; Save a separate reaction before the parent changes +$03.
01:97D5   8  16   LDA $03
01:97D7   8  16   DEC A
01:97D8   8  16   DEC A
01:97D9   8  16   LSR A
01:97DA   8  16   TAY               ; Compute (reaction - 2) >> 1 for $02, $04 or $06. The zero high byte from allocation keeps Y in range for those cases.
01:97DB   8  16   LDA $B939,Y       ; Read one byte via DB:$B939,Y. The $06:B939 values are $00, $F0, $F0.
01:97DE   8  16   STA $37           ; Initialize the carrier timer, separate from the auxiliary latch.
01:97E0   8  16   STZ $3E           ; Clear the additional carrier byte on success only.
01:97E2   8  16   REP #$20
01:97E4  16  16   TDC               ; Copy the full DP address of this weapon record.
01:97E5  16  16   STA $000C,X       ; The child uses this RAM word as the parent index.
```

### 01:97E8

Restore narrow mode on either allocation outcome.

```asm
; Source    M   X   Instruction       Interpretation
01:97E8  16  16   SEP #$30          ; M16 on the shown success path and M8 after the failure branch. SEP forces both paths to M8 X8.
```

### 01:97EA

Dispatch the weapon substate immediately after allocation or on a later phase-two visit.

```asm
; Source    M   X   Instruction       Interpretation
01:97EA   8   8   LDX $02
01:97EC   8   8   JMP ($97EF,X)     ; The even +$02 value indexes words directly.
```

### 01:97F7

Wait for the parent animation flag, move the reaction to +$02 and clear +$03.

```asm
; Source    M   X   Instruction       Interpretation
01:97F7   8   8   JSL $04B94A       ; Advance the carrier animation.
01:97FB   8   8   LDA $0F
01:97FD   8   8   BPL $01:9827      ; If flag bit 7 remains clear, jump straight to the common lifetime check.
01:97FF   8   8   STZ $30
01:9801   8   8   LDA $03
01:9803   8   8   STA $02           ; Move the reaction into the carrier substate byte.
01:9805   8   8   STZ $03           ; The child retains +$0B while the parent reuses +$03.
01:9807   8   8   STZ $1F
01:9809   8   8   STZ $1E
01:980B   8   8   STZ $1C
01:980D   8   8   STZ $1D
01:980F   8   8   LDA $02
01:9811   8   8   CMP #$06
01:9813   8   8   BEQ $01:9819      ; Only reaction $06 keeps the +$1A word.
01:9815   8   8   STZ $1A
01:9817   8   8   STZ $1B
01:9819   8   8   LDA #$02
01:981B   8   8   JSL $04B967       ; Select carrier sequence 2.
01:981F   8   8   LDA #$2F
01:9821   8   8   STA $20
01:9823   8   8   LDA #$B9
01:9825   8   8   STA $21           ; The two byte writes form the $B92F word.
01:9827   8   8   JMP $979C         ; Both waiting and completed paths check +$0E.
```

### 01:98C2

Start stationary carry without decrementing on its first visit.

```asm
; Source    M   X   Instruction       Interpretation
01:98C2   8   8   REP #$10
01:98C4   8  16   LDA $03
01:98C6   8  16   BNE $01:98D9      ; Once the marker is nonzero enter the decrement path.
01:98C8   8  16   INC $03           ; Mark the stationary phase as started.
01:98CA   8  16   LDA #$2F
01:98CC   8  16   STA $20
01:98CE   8  16   LDA #$B9
01:98D0   8  16   STA $21           ; Reassert the $B92F word.
01:98D2   8  16   JSL $04B94A       ; Advance the carrier and leave its timer unchanged.
01:98D6   8  16   JMP $979C
```

### 01:98D9

Decrease the remaining time on subsequent stationary visits.

```asm
; Source    M   X   Instruction       Interpretation
01:98D9   8  16   DEC $37           ; For a $F0 seed, the 180th decrement leaves $3C. The 181st leaves $3B, qualifying the child on its next sample.
01:98DB   8  16   BEQ $01:98E4      ; A zero result bypasses advancement and enters termination.
01:98DD   8  16   JSL $04B94A
01:98E1   8  16   JMP $979C         ; While positive, use the same lifetime test as the wrap phase.
```

### 01:98E4

Stationary countdown expired.

```asm
; Source    M   X   Instruction       Interpretation
01:98E4   8  16   JMP $99EF         ; Tail-transfer to the carrier phase-$0A write.
```

### 01:99EF

Publish a terminal phase that the attachment checks independently.

```asm
; Source    M   X   Instruction       Interpretation
01:99EF   8  16   SEP #$20
01:99F1   8  16   LDA #$0A
01:99F3   8  16   STA $01           ; Set phase $0A, which is sufficient for the child to release.
01:99F5   8  16   INC $30
01:99F7   8  16   STZ $02           ; Reset the substate before returning.
01:99F9   8  16   RTL
```

### 01:979C

Common carrier presentation gate.

```asm
; Source    M   X   Instruction       Interpretation
01:979C   8   8   SEP #$30          ; Shown from wrap with narrow registers. The initial coordinate copy enters with M16 X16 and stationary carry with M8 X16. SEP normalizes all cases.
01:979E   8   8   LDA $0E
01:97A0   8   8   BNE $01:97A7      ; Nonzero +$0E reaches the presentation service.
01:97A2   8   8   LDA #$0A
01:97A4   8   8   STA $01           ; Zero writes the same phase that invalidates the child.
01:97A6   8   8   RTL
```

### 01:97A7

Tail call after the carrier presentation test.

```asm
; Source    M   X   Instruction       Interpretation
01:97A7   8   8   JML $02D636       ; Both parent and child use this service with their own DP records.
```

### 01:96EA

Trace the parent back to the normal Parasitic Bomb projectile.

```asm
; Source    M   X   Instruction       Interpretation
01:96EA   8   8   LDX $01
01:96EC   8   8   JMP ($96EF,X)     ; Two offsets in the projectile table converge at the decision to become weapon $1E.
```

### 01:9761

Convert a nonzero result into weapon $1E before the next dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:9761   8   8   LDA $02
01:9763   8   8   BEQ $01:9791      ; A zero result takes a separate termination path.
01:9765   8   8   LDA #$1E
01:9767   8   8   STA $0A           ; Replace the current weapon ID with the carrier ID.
01:9769   8   8   LDA #$40
01:976B   8   8   TSB $00           ; Set activity bit 6 without replacing other bits.
01:976D   8   8   STZ $01           ; Reset the outer phase and +$02, retaining the reaction at +$03.
01:976F   8   8   STZ $02
01:9771   8   8   LDA #$02
01:9773   8   8   STA $12
01:9775   8   8   LDA #$01
01:9777   8   8   JSL $04B967       ; Select wrapping sequence 1.
01:977B   8   8   LDA #$3B
01:977D   8   8   JSL $01802B       ; Send a command to the shared service before positioning.
```

### 01:9781

Recenter the carrier on the linked receiver.

```asm
; Source    M   X   Instruction       Interpretation
01:9781   8   8   REP #$30          ; Force wide registers before dereferencing the receiver word.
01:9783  16  16   LDX $38           ; This link points from parent to receiver. The child points instead to the parent.
01:9785  16  16   LDA $0005,X
01:9788  16  16   STA $05           ; Store the integer X word.
01:978A  16  16   LDA $0008,X
01:978D  16  16   STA $08           ; Store the integer Y word.
01:978F  16  16   BRA $01:979C      ; Enter the shared SEP at $979C with M16 X16.
```

### 01:9791

A zero capture result avoids the new carrier ID.

```asm
; Source    M   X   Instruction       Interpretation
01:9791   8   8   SEP #$30
01:9793   8   8   LDA #$0A
01:9795   8   8   STA $01           ; Select phase $0A.
01:9797   8   8   JSL $04D6E0       ; Call the alternate termination helper before returning.
01:979B   8   8   RTL
```

### 01:982A

Contrast reaction $02 with the stationary countdown.

```asm
; Source    M   X   Instruction       Interpretation
01:982A   8   8   INC $37           ; Seek increments from zero.
01:982C   8   8   LDA $37
01:982E   8   8   CMP #$B4
01:9830   8   8   BCC $01:9835      ; Values below $B4 continue into targeting.
01:9832   8   8   JMP $99EF         ; At 180 enter termination. The child never applies the $3C threshold to this reaction.
```

### 01:98E7

Reaction $06 also counts down but is excluded by the child subtype gate.

```asm
; Source    M   X   Instruction       Interpretation
01:98E7   8   8   REP #$10
01:98E9   8  16   LDX $38           ; Reload the receiver.
01:98EB   8  16   LDA $0021,X
01:98EE   8  16   BPL $01:98F7      ; A clear sign bit skips copying its +$20 word.
01:98F0   8  16   STA $21
01:98F2   8  16   LDA $0020,X
01:98F5   8  16   STA $20
01:98F7   8  16   DEC $37           ; Decrease the carrier timer on this visit.
01:98F9   8  16   BNE $01:98FE      ; A positive or wrapped nonzero count branches into rolling motion.
01:98FB   8  16   JMP $99EF         ; A zero count uses the common termination path.
```

## Sources

- `tools/parity/native_dispatch.py`
- `docs/parity/x3-parasitic-bomb/README.md`
- `XSharp/Engine/Entities/Weapons/X3ParasiticBombWeapon.cs`
- `XSharp.Tests/ParasiticBombTests.cs`

## Open questions

- The parent writer at $01:97CD proves ID $03. I checked the other direct JSL $02:D873 sites at $04:8820, $04:B691 and $04:B6AC, which select $04, $01 and $07 respectively. A writer of ID $02 remains unverified. An alias alone does not establish the same parent or gameplay use.
- This is static code analysis. Exact ordering versus the parent under every scheduler condition, slot reuse and presentation timing need runtime traces. The child checks no parent ID or generation.
- X3ParasiticBombWeapon.OnThink supplies the managed wrap and carry comparison. A complete match for the independent auxiliary slot, especially exhaustion during initialization and the one-shot selector change, remains unverified.
- The $06 data bank for $01:97DB follows the existing X3 weapon reference and the ROM assertion in ParasiticBombTests.cs. The three table bytes were checked independently. DB setup, the upstream collision response calculation and the full seek and roll paths lie outside this listing.

# X2 — Placed and dropped extra lives

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. Type 0 selector $04 indexes a bank-$80 word and calls $01:D90E. All 19 matching records decoded from the thirteen stage streams at the $29:D3D1 directory have parameter $80. Stages $01, $02, $03, $04, $06, $07, $08, $09, $0A and $0B contribute 3, 1, 1, 3, 2, 1, 1, 2, 1 and 4 respectively. A separate item allocator can emit the same ID without setting the parameter. Bit 7 suppresses launch velocity and supported aging and selects event-aware cleanup outside the camera margin. Collection increments the life byte below nine and consumes the pickup even at the cap. It also repairs a value above nine. XSharp exports life_up and LifeUp.OnCollecting increments only below MAX_LIVES. The native over-cap store has no counterpart in that method.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Item direct page | +$00 | 1 | Activity byte. The restricted loop dispatches only negative slots. | `80:CFA9`, `80:CFCB` |
| Item direct page | +$01 | 1 | Even lifetime offset, zero for setup, two for active behavior and four for release. | `01:D90E`, `01:D91F`, `01:D956`, `01:DA40`, `01:DA86` |
| Item direct page | +$02 | 1 | Even movement offset for launch, descent and support. | `01:D959`, `01:D996`, `01:D9C7`, `01:DA23` |
| Item direct page | +$03 | 1 | One-time launch marker. | `01:D964`, `01:D968` |
| Item direct page | +$0A | 1 | Item ID doubled for the program-bank directory. | `80:D001`, `80:D003` |
| Item direct page | +$0B | 1 | Bit 7 suppresses the launch, prevents supported expiration and selects linked cleanup outside the wider camera margin. | `01:D94B`, `01:D973`, `01:DA2E` |
| Item direct page | +$11 | 1 | Player flags masked by $30, with bit one set. | `01:D932` |
| Item direct page | +$1A | 2 | Horizontal speed word initialized to zero. | `01:D96C` |
| Item direct page | +$1C | 2 | Signed upward speed in 1/256 pixels per update. Zeroed on entry to descent. | `01:D971`, `01:D977`, `01:D990`, `01:D998`, `01:D99A`, `01:D9D9`, `01:D9E3`, `01:DA25`, `01:DA27` |
| Item direct page | +$1E | 2 | Separate byte acceleration magnitudes, 55 vertical and zero horizontal. | `01:D97D`, `01:D97F` |
| Item direct page | +$20 | 2 | Data-bank descriptor word selected after lifetime dispatch, including after release. | `01:DA92`, `01:DA99` |
| Item direct page | +$22 | 4 | Saved integer X and Y words for the ordinary pass. | `80:CFF5`, `80:CFF9` |
| Item direct page | +$26 | 1 | Remaining lifetime in qualifying supported updates. Starts at $FF and normally becomes $F0 at landing. | `01:D929`, `01:D9C9`, `01:D9CF`, `01:D9E7`, `01:DA32`, `01:DA3A` |
| Item direct page | +$27 | 1 | Blink parity counter reset on landing, decremented below the pre-decrement threshold of 60. | `01:D9D1`, `01:DA38`, `01:DA43` |
| Item direct page | +$28 | 1 | Nonzero selects a wider descriptor, skips the terrain refresh and bypasses supported aging. | `01:D925`, `01:D386`, `01:DA2A`, `01:DA8B` |
| Item direct page | +$2B | 1 | Terrain result byte. Bit 3 indicates a ceiling and bit 2 indicates floor support. | `01:D982`, `01:D9BD`, `01:DA1B` |
| Item direct page | +$2F | 1 | Initial attribute copy affecting the terrain lookahead, cleared on landing. | `01:D934`, `01:D9C3` |
| Item direct page | +$30 | 1 | Neighboring scratch byte saved across the item terrain call. This lies one byte beyond the nominal $30-byte row. | `01:D38A`, `01:D38D`, `01:D394` |
| WRAM low mirror | $1FB3 | 1 | Life count saturated to nine by collection. | `01:DA6F`, `01:DA76`, `01:DA81` |
| WRAM low mirror | $09FF | 1 | The low seven bits of player health must be nonzero for collection. | `01:D9A1`, `01:D9FB`, `01:DA4D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F5A2` | `E0 F5` | `80` | `80:F5E0` | `80:D005` | Word at $F59A + 2*$04 in the executing bank. |
| `80:F5E1` | `0E D9 01` | encoded | `01:D90E` | `80:F5E0` | Long-call bridge for type zero ID four. |
| `01:D917` | `1D D9` | `01` | `01:D91D` | `01:D910` | Initialize. |
| `01:D919` | `45 D9` | `01` | `01:D945` | `01:D910` | Active camera and movement handling. |
| `01:D91B` | `68 DA` | `01` | `01:DA68` | `01:D910` | Delayed release. |
| `01:D95E` | `64 D9` | `01` | `01:D964` | `01:D95B` | Launch. |
| `01:D960` | `BD D9` | `01` | `01:D9BD` | `01:D95B` | Descent. |
| `01:D962` | `17 DA` | `01` | `01:DA17` | `01:D95B` | Supported pickup. |
| `80:CFAE` | `F1 CF` | `80` | `80:CFF1` | `80:CFAD` | Save position and index. |
| `80:CFD2` | `FB CF` | `80` | `80:CFFB` | `80:CFD1` | Restricted entry. |
| `01:D914` | `89 DA` | `01` | `01:DA89` | `01:D913` | Descriptor postpass. |
| `01:D946` | `13 D8 00` | encoded | `00:D813` | `01:D945` | Wider retention test. |
| `01:D950` | `4B DB 00` | encoded | `00:DB4B` | `01:D94F` | Linked event-aware release. |
| `01:D989` | `19 D9 00` | encoded | `00:D919` | `01:D988` | Integrate launch motion. |
| `01:D99E` | `86 D3 01` | encoded | `01:D386` | `01:D99D` | Refresh terrain. |
| `01:D9AE` | `65 D8 08` | encoded | `08:D865` | `01:D9AD` | Player overlap. |
| `01:D9B6` | `6D DA` | `01` | `01:DA6D` | `01:D9B5` | Collect while rising. |
| `01:D9D4` | `19 D9 00` | encoded | `00:D919` | `01:D9D3` | Move before speed limiting. |
| `01:D9F8` | `86 D3 01` | encoded | `01:D386` | `01:D9F7` | Descent terrain. |
| `01:DA08` | `65 D8 08` | encoded | `08:D865` | `01:DA07` | Descent player test. |
| `01:DA10` | `6D DA` | `01` | `01:DA6D` | `01:DA0F` | Collect during descent. |
| `01:DA18` | `86 D3 01` | encoded | `01:D386` | `01:DA17` | Refresh support. |
| `01:DA5A` | `65 D8 08` | encoded | `08:D865` | `01:DA59` | Supported player test. |
| `01:DA69` | `5C DB 00` | encoded | `00:DB5C` | `01:DA68` | Unlinked release. |
| `01:D390` | `5E CD 08` | encoded | `08:CD5E` | `01:D38F` | Terrain service. |
| `08:E061` | `7D DA 00` | encoded | `00:DA7D` | `08:E060` | Allocate a dynamic item. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:CFA7

Step over sixteen $30-byte slots starting at $1518.

```asm
; Source    M   X   Instruction       Interpretation
80:CFA7  16   8   SEP #$30          ; The loop narrows both widths before each activity test.
80:CFA9   8   8   LDA $00
80:CFAB   8   8   BEQ $80:CFB0      ; Skip an inactive slot.
80:CFAD   8   8   JSR $CFF1         ; Save previous coordinates before dispatch.
80:CFB0   8   8   LDA $1F28
80:CFB3   8   8   BNE $80:CFDE      ; A changed gate can divert into the restricted loop.
80:CFB5   8   8   REP #$21
80:CFB7  16   8   TDC
80:CFB8  16   8   ADC #$0030        ; Move D forward by $30 bytes.
80:CFBB  16   8   CMP #$1818
80:CFBE  16   8   BCC $80:CFA6      ; Stop before $1818.
80:CFC0  16   8   SEP #$30
80:CFC2   8   8   RTS
```

### 80:CFC9

Restricted loop through the same pool.

```asm
; Source    M   X   Instruction       Interpretation
80:CFC9  16   8   SEP #$30          ; Use byte registers again.
80:CFCB   8   8   LDA $00
80:CFCD   8   8   BEQ $80:CFDE      ; Skip zero activity.
80:CFCF   8   8   BPL $80:CFD6      ; Positive activity uses separate submission logic.
80:CFD1   8   8   JSR $CFFB         ; A negative header dispatches without a new position snapshot.
80:CFD4   8   8   BRA $80:CFDE      ; Continue the restricted loop.
```

### 80:CFF1

Index the family-zero table.

```asm
; Source    M   X   Instruction       Interpretation
80:CFF1   8   8   REP #$20
80:CFF3  16   8   LDA $05
80:CFF5  16   8   STA $22           ; Save integer X.
80:CFF7  16   8   LDA $08
80:CFF9  16   8   STA $24           ; Save integer Y.
80:CFFB  16   8   SEP #$20          ; The two loops converge with X narrow.
80:CFFD   8   8   LDA #$80
80:CFFF   8   8   TRB $0E           ; Clear bit 7 of the submission marker.
80:D001   8   8   LDA $0A           ; Load the selector from +$0A.
80:D003   8   8   ASL A             ; Double ID four to byte offset eight.
80:D004   8   8   TAX
80:D005   8   8   JMP ($F59A,X)     ; Program-bank word $F5A2 points at the $F5E0 bridge.
```

### 80:F5E0

Call the extra-life controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F5E0   8   8   JSL $01D90E       ; The long operand supplies bank $01. D still refers to the item.
80:F5E4   8   8   RTS               ; Return to the originating slot loop.
```

### 01:D90E

Dispatch lifetime, then select the descriptor after every state.

```asm
; Source    M   X   Instruction       Interpretation
01:D90E   8   8   LDX $01           ; The lifetime is already a byte offset.
01:D910   8   8   JSR ($D917,X)     ; Read a bank-$01 word at $D917 plus X.
01:D913   8   8   JSR $DA89         ; All state exits reach descriptor setup. The offscreen $00:DB4B path can return X=16 rather than the usual X=8. $DA89 forces word indexes before using them.
01:D916   8   8   RTL               ; The descriptor helper returns with both widths narrow.
```

### 01:D91D

Initialize the collectible.

```asm
; Source    M   X   Instruction       Interpretation
01:D91D   8   8   LDA #$02
01:D91F   8   8   STA $01           ; Enter lifetime two for the following update.
01:D921   8   8   STZ $12           ; Use submission queue zero.
01:D923   8   8   STZ $18           ; Clear the per-item byte at +$18.
01:D925   8   8   STZ $28           ; Clear the alternate descriptor and support gate.
01:D927   8   8   LDA #$FF
01:D929   8   8   STA $26           ; Initialize the remaining lifetime byte to $FF.
01:D92B   8   8   LDA $09E9
01:D92E   8   8   AND #$30
01:D930   8   8   ORA #$02
01:D932   8   8   STA $11           ; Keep player attribute bits 4 and 5 and set bit one.
01:D934   8   8   STA $2F           ; Keep the same value in +$2F until a floor contact.
01:D936   8   8   JSL $00D859       ; Call the narrow visibility and queue helper.
01:D93A   8   8   LDA #$11
01:D93C   8   8   STA $16           ; Set the animation resource selector to $11.
01:D93E   8   8   LDA #$00
01:D940   8   8   JSL $08C690       ; Start sequence zero with processor status preserved.
01:D944   8   8   RTS
```

### 01:D945

Check the wider camera retention margin.

```asm
; Source    M   X   Instruction       Interpretation
01:D945   8   8   JSL $00D813       ; $00:D813 returns carry set for unsigned X relative to scroll plus 64 at least 384, or Y plus 64 at least 352.
01:D949   8   8   BCC $01:D959      ; Stay active when both pass.
01:D94B   8   8   LDA $0B
01:D94D   8   8   BPL $01:D954      ; Nonnegative subtype schedules ordinary release.
01:D94F   8   8   JSL $00DB4B       ; Negative subtype uses the linked release, clearing $7E:[+$0C] when the link is nonzero. This service returns M=8 and X=16.
```

### 01:D953

Return after linked release.

```asm
; Source    M   X   Instruction       Interpretation
01:D953   8  16   RTS               ; RTS goes back to the descriptor call even though the slot was cleared.
```

### 01:D954

Schedule unlinked release.

```asm
; Source    M   X   Instruction       Interpretation
01:D954   8   8   LDA #$04
01:D956   8   8   STA $01           ; Store state four and wait for another slot visit.
01:D958   8   8   RTS
```

### 01:D959

Select launch, descent or support.

```asm
; Source    M   X   Instruction       Interpretation
01:D959   8   8   LDX $02
01:D95B   8   8   JMP ($D95E,X)     ; Use the even offset +$02 in a second three-word table.
```

### 01:D964

Initialize launch once.

```asm
; Source    M   X   Instruction       Interpretation
01:D964   8   8   LDX $03
01:D966   8   8   BNE $01:D982      ; An initialized substep jumps directly to motion.
01:D968   8   8   INC $03           ; Raise the setup marker.
01:D96A   8   8   REP #$20
01:D96C  16   8   STZ $1A           ; Clear horizontal speed.
01:D96E  16   8   LDA #$02F5
01:D971  16   8   STA $1C           ; Initialize upward speed to 757 subpixels per update.
01:D973  16   8   LDY $0B           ; Y is an eight-bit index, so the sign test observes only the subtype.
01:D975  16   8   BPL $01:D979      ; Keep launch speed when bit 7 is clear.
01:D977  16   8   STZ $1C           ; Placed pickups start with zero upward velocity.
01:D979  16   8   SEP #$20
01:D97B   8   8   LDA #$37
01:D97D   8   8   STA $1E           ; Set downward acceleration magnitude to 55 subpixels per update squared.
01:D97F   8   8   STZ $1F           ; Zero horizontal acceleration. Setup returns before integrating.
01:D981   8   8   RTS
```

### 01:D982

Advance launch or switch to descent.

```asm
; Source    M   X   Instruction       Interpretation
01:D982   8   8   LDA $2B
01:D984   8   8   BIT #$08
01:D986   8   8   BNE $01:D994      ; A previous ceiling bit bypasses integration and immediately selects descent.
01:D988   8   8   JSL $00D919       ; $00:D919 subtracts acceleration from stored speed before moving. It saves P and uses the common return at $00:D9E1.
01:D98C   8   8   JSL $00D859       ; Try narrow camera submission.
01:D990   8   8   LDA $1D
01:D992   8   8   BPL $01:D99D      ; Continue collision checks for nonnegative upward speed.
01:D994   8   8   LDA #$02
01:D996   8   8   STA $02           ; Choose descent. A negative speed transitions before this update can run the player test.
01:D998   8   8   STZ $1C           ; Zero the low speed byte.
01:D99A   8   8   STZ $1D           ; Zero its high byte.
01:D99C   8   8   RTS
```

### 01:D99D

Check player overlap on the rising branch.

```asm
; Source    M   X   Instruction       Interpretation
01:D99D   8   8   JSL $01D386       ; Refresh terrain contact unless +$28 disables this probe.
01:D9A1   8   8   LDA $09FF
01:D9A4   8   8   AND #$7F
01:D9A6   8   8   BEQ $01:D9B8      ; Skip pickup when the low seven player health bits are zero.
01:D9A8   8   8   REP #$10
01:D9AA   8  16   LDX #$09D8        ; Select the player base with word indexes.
01:D9AD   8  16   JSL $08D865       ; Overlap uses byte A and word indexes. SEP after the call preserves carry.
01:D9B1   8  16   SEP #$10
01:D9B3   8   8   BCC $01:D9B8      ; No contact leaves only animation.
01:D9B5   8   8   JMP $DA6D         ; Transfer to the shared collection handler.
```

### 01:D9B8

Advance the uncollected rising pickup.

```asm
; Source    M   X   Instruction       Interpretation
01:D9B8   8   8   JSL $08C673       ; Advance animation with caller status restored.
01:D9BC   8   8   RTS
```

### 01:D9BD

Process floor latching, post-motion speed limiting and descent pickup.

```asm
; Source    M   X   Instruction       Interpretation
01:D9BD   8   8   LDA $2B
01:D9BF   8   8   BIT #$04
01:D9C1   8   8   BEQ $01:D9D3      ; Without prior floor contact, skip landing setup.
01:D9C3   8   8   STZ $2F           ; Clear the extra depth suppression byte.
01:D9C5   8   8   LDA #$04
01:D9C7   8   8   STA $02           ; Select support for the next call. This update still integrates.
01:D9C9   8   8   LDA $26
01:D9CB   8   8   BPL $01:D9D1      ; Keep a remaining counter below $80.
01:D9CD   8   8   LDA #$F0
01:D9CF   8   8   STA $26           ; Otherwise initialize the supported timer to 240.
01:D9D1   8   8   STZ $27           ; Clear the blink counter.
01:D9D3   8   8   JSL $00D919       ; Integrate before checking the terminal speed.
01:D9D7   8   8   REP #$20
01:D9D9  16   8   LDA $1C
01:D9DB  16   8   CMP #$FB00
01:D9DE  16   8   BPL $01:D9E5      ; A nonnegative comparison result keeps the stored speed.
01:D9E0  16   8   LDA #$FB00
01:D9E3  16   8   STA $1C           ; Clamp stored upward speed at -1280 subpixels after this move.
01:D9E5  16   8   SEP #$20
01:D9E7   8   8   LDA $26
01:D9E9   8   8   CMP #$3C
01:D9EB   8   8   BCS $01:D9F3      ; At least 60 ticks remaining bypasses the alternate-frame display check.
01:D9ED   8   8   LDA $09CC
01:D9F0   8   8   LSR A
01:D9F1   8   8   BCC $01:D9F7      ; Below 60, skip submission on even $09CC values.
01:D9F3   8   8   JSL $00D859       ; Submit if visible.
01:D9F7   8   8   JSL $01D386       ; Refresh terrain before the player test.
01:D9FB   8   8   LDA $09FF
01:D9FE   8   8   AND #$7F
01:DA00   8   8   BEQ $01:DA12      ; A zero low-seven-bit health value bypasses overlap.
01:DA02   8   8   REP #$10
01:DA04   8  16   LDX #$09D8
01:DA07   8  16   JSL $08D865       ; Check the player with word indexes.
01:DA0B   8  16   SEP #$10
01:DA0D   8   8   BCC $01:DA12      ; Carry clear misses.
01:DA0F   8   8   JMP $DA6D         ; Use the common pickup handler.
```

### 01:DA12

Advance descent animation.

```asm
; Source    M   X   Instruction       Interpretation
01:DA12   8   8   JSL $08C673       ; The miss path still advances the animation.
01:DA16   8   8   RTS
```

### 01:DA17

Check support before aging.

```asm
; Source    M   X   Instruction       Interpretation
01:DA17   8   8   JSL $01D386       ; Probe terrain first, subject to +$28.
01:DA1B   8   8   LDA $2B
01:DA1D   8   8   BIT #$04
01:DA1F   8   8   BNE $01:DA2A      ; A set floor bit permits supported behavior.
01:DA21   8   8   LDA #$02
01:DA23   8   8   STA $02           ; Losing support selects descent.
01:DA25   8   8   STZ $1C           ; Clear vertical speed and return without decrementing the lifetime or testing player contact.
01:DA27   8   8   STZ $1D           ; Clear the other speed byte.
01:DA29   8   8   RTS
```

### 01:DA2A

Age only supported, unattached, nonnegative-subtype drops.

```asm
; Source    M   X   Instruction       Interpretation
01:DA2A   8   8   LDA $28
01:DA2C   8   8   BNE $01:DA49      ; Nonzero attachment gate skips both counters.
01:DA2E   8   8   LDA $0B
01:DA30   8   8   BMI $01:DA49      ; Bit 7 of the subtype bypasses expiration.
01:DA32   8   8   LDA $26
01:DA34   8   8   CMP #$3C
01:DA36   8   8   BCS $01:DA3A      ; The pre-decrement remaining value must be below 60 to change the blink counter.
01:DA38   8   8   DEC $27           ; Decrement the blink counter modulo 256.
01:DA3A   8   8   DEC $26           ; Age the item on this qualifying call only.
01:DA3C   8   8   BNE $01:DA43      ; Nonzero remaining time reaches the display test.
01:DA3E   8   8   LDA #$04
01:DA40   8   8   STA $01           ; At zero select release before testing the player.
01:DA42   8   8   RTS
```

### 01:DA43

Gate display independently of pickup.

```asm
; Source    M   X   Instruction       Interpretation
01:DA43   8   8   LDA $27
01:DA45   8   8   BIT #$01
01:DA47   8   8   BNE $01:DA4D      ; Odd blink parity suppresses submission only.
01:DA49   8   8   JSL $00D859       ; Submit the visible item.
01:DA4D   8   8   LDA $09FF
01:DA50   8   8   AND #$7F
01:DA52   8   8   BEQ $01:DA63      ; Skip the player test if health bits are clear.
01:DA54   8   8   REP #$10
01:DA56   8  16   LDX #$09D8
01:DA59   8  16   JSL $08D865       ; Run the inclusive overlap check.
01:DA5D   8  16   SEP #$10
01:DA5F   8   8   BCC $01:DA63      ; On a miss advance animation.
01:DA61   8   8   BRA $01:DA6D      ; On a hit grant the pickup even when the blink hid this update.
```

### 01:DA63

Advance support animation.

```asm
; Source    M   X   Instruction       Interpretation
01:DA63   8   8   JSL $08C673       ; The supported miss path advances the animation.
01:DA67   8   8   RTS
```

### 01:DA68

Retire without clearing the linked marker.

```asm
; Source    M   X   Instruction       Interpretation
01:DA68   8   8   JSL $00DB5C       ; $00:DB5C zeros words +$00, +$02 and +$0E. Unlike $00:DB4B this entry skips the link.
01:DA6C   8   8   RTS
```

### 01:DA6D

Clamp or increment the life counter.

```asm
; Source    M   X   Instruction       Interpretation
01:DA6D   8   8   LDA #$09
01:DA6F   8   8   CMP $1FB3         ; Compare the immediate nine against the current count.
01:DA72   8   8   BEQ $01:DA84      ; Equality consumes the pickup without increment.
01:DA74   8   8   BCS $01:DA7B      ; After excluding equality, carry set means that lives are below nine.
01:DA76   8   8   STA $1FB3         ; Repair a count above nine by storing nine.
01:DA79   8   8   BRA $01:DA84      ; Bypass the below-cap request.
```

### 01:DA7B

Apply the below-cap branch and schedule removal.

```asm
; Source    M   X   Instruction       Interpretation
01:DA7B   8   8   LDA #$1A
01:DA7D   8   8   JSL $008549       ; Send a one-shot request only on the below-cap path. This service preserves incoming widths.
01:DA81   8   8   INC $1FB3         ; Add one to the player life count.
01:DA84   8   8   LDA #$04
01:DA86   8   8   STA $01           ; Schedule removal on all three outcomes.
01:DA88   8   8   RTS
```

### 01:DA89

Install the alternate contact descriptor when attached.

```asm
; Source    M   X   Instruction       Interpretation
01:DA89   8   8   REP #$10          ; Force 16-bit indexes including on the linked-release exit.
01:DA8B   8  16   LDA $28
01:DA8D   8  16   BEQ $01:DA96      ; Zero selects the ordinary descriptor.
01:DA8F   8  16   LDX #$E282
01:DA92   8  16   STX $20           ; Store $E282. With DBR=$06 the first four bytes give a centered 16 by 6 half-size.
01:DA94   8  16   BRA $01:DA9B      ; Join the common index-width restore.
```

### 01:DA96

Install the ordinary descriptor and restore byte indexes.

```asm
; Source    M   X   Instruction       Interpretation
01:DA96   8  16   LDX #$E34D
01:DA99   8  16   STX $20           ; Store $E34D. Assuming DBR=$06 the signed center bytes are +1 and -2 and half extents are 6 and 9.
01:DA9B   8  16   SEP #$10          ; Return to byte indexes.
01:DA9D   8   8   RTS
```

### 01:D386

Refresh item contact unless attachment bypasses it.

```asm
; Source    M   X   Instruction       Interpretation
01:D386   8   8   LDA $28
01:D388   8   8   BNE $01:D396      ; If +$28 is nonzero, leave stored contact untouched.
01:D38A   8   8   LDA $30
01:D38C   8   8   PHA
01:D38D   8   8   STZ $30           ; Temporarily zero +$30.
01:D38F   8   8   JSL $08CD5E       ; Invoke terrain collision with the slot in D. The service restores D and P.
01:D393   8   8   PLA
01:D394   8   8   STA $30           ; Restore the saved byte.
01:D396   8   8   RTL
```

### 08:E060

Request an additional item from the same pool.

```asm
; Source    M   X   Instruction       Interpretation
08:E060   8   8   JSL $00DA7D       ; The allocator scans 16 rows of $30 bytes. It returns M=8 and X=16 on either exit.
```

### 08:E064

Initialize a dynamic ID four slot only on successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
08:E064   8  16   BNE $08:E07C      ; A full pool bypasses writes.
08:E066   8  16   INC $0000,X       ; Activate the zero-header slot.
08:E069   8  16   LDA #$04
08:E06B   8  16   STA $000A,X       ; Set type-local ID $04. There is no +$0B assignment in this path.
08:E06E   8  16   REP #$20
08:E070  16  16   LDA $05
08:E072  16  16   STA $0005,X       ; Copy source integer X.
08:E075  16  16   LDA $08
08:E077  16  16   STA $0008,X       ; Copy source integer Y.
08:E07A  16  16   SEP #$20
08:E07C   8  16   SEP #$10          ; Restore byte indexes even after failure.
08:E07E   8   8   RTL
```

## Sources

- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `XSharp/Engine/Entities/Items/LifeUp.cs`
- `XSharp/Engine/Entities/Items/Item.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/01.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/11.xlevel`

## Open questions

- The dynamic creator does not establish the initial subtype, launch marker or cleared state of every reused slot. The normal nonnegative path should be tested independently of the 19 placed records. The spatial admission schedule and actual drop rate are unverified.
- The descriptor interpretation assumes data bank $06, normally installed at $00:8038..803B. The location of the external attachment writer and the exact contact bits retained during attachment require separate verification. Item.GetHitbox models the 16 by 6 attached half-size. Normal flight, age and collection cadence were not compared live.
- At +$30 the helper temporarily writes the next row header for contiguous items. The observed save and restore do not establish a side effect on another controller. No emulator or gameplay was run.

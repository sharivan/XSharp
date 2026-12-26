# X1 — Family 1 effect $0B, player-state filters and asymmetric tracking

Family 1 ID $0B has no static event tuples in the X1 placement set. Four player-code sites call $81:9C66 on marker bits. A successful slot starts at occupancy one, ineligible for a filtered pass until its first normal update sets bit 7. Variant zero refreshes integer player coordinates and requires $0BAA = $0E. Variant one holds its initial position and requires $0BAA = $14. Both test the previous marker before advancing. Counting initialization as pass one and holding the state constant, the four nonterminal durations of variant zero sum to 16 updates, so it loads a terminal marker on pass 17 and releases on 18. Variant one has six such durations totaling 14, reaches terminal on 15 and releases on 16. The terminal duration itself is never counted down by this actor. The bank $81 player table maps $0E to $8651 and $14 to $8904. The XSharp wall analysis and the separate $31 dash dust emitter provide context. The $0B effect uses its own timing and does not apply the dust emitter offset. The direct engine counterpart for subtype zero is X1HurtPulse and its trigger in Player.cs. test_x1_effect_tables executes all four marker sites, the short helper at $81:9C66, ordinary birth and both ordinary and restricted follow-up passes. With D=$0BA8 and DBR $86, M8 and X8, CMP at $81:F108 reads $86:DC64..DC65 (file $035C64..035C65). Stable $0E and $14 produce terminal markers at ages 16 and 14 respectively, counting birth as zero. Submission starts at age one and includes the marker visit. The next visit releases. A switch to $2E on the second visit instead releases before queueing or advancing. Only variant zero copies the latest integer position even on that visit. Both preserve seeded fractions.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Child direct page | +$00 | 1 | Occupancy. The spawner increments a free byte. Initialization sets bit 7 to enable the filtered pass. | `81:9C6F`, `81:F0CF`, `80:D363`, `80:D388`, `82:839A` |
| Child direct page | +$01 | 1 | Initialization latch set to one once. Cleared on release. | `81:F0C7`, `81:F0CB`, `82:839A` |
| Child direct page | +$05 | 2 | Horizontal integer coordinate. Variant zero updates it from the player, variant one keeps the original sample. | `81:F0E0`, `81:F0FC`, `82:80B7` |
| Child direct page | +$08 | 2 | Vertical integer coordinate, subject to the same sample rule. | `81:F0E5`, `81:F101`, `82:80C6` |
| Child direct page | +$0A | 1 | ID $0B in the $F3CF dispatch pool. | `81:9C74`, `80:D36B`, `80:D392` |
| Child direct page | +$0B | 1 | One variant controls both the sequence and the required player-state byte. Any nonzero value suppresses tracking. | `81:9C7F`, `81:F0ED`, `81:F0F3`, `81:F108` |
| Child direct page | +$0E | 1 | Visibility byte. Bit 7 participates in the restricted pass independently of +$00 bit 7. | `80:D369`, `80:D390`, `80:D39B`, `82:80D6`, `82:80DD`, `82:839E` |
| Child direct page | +$0F | 1 | Sequence marker. A set bit 7 at the start of active logic causes immediate release. | `81:F10D`, `84:8F44`, `82:839E` |
| Child direct page | +$11 | 1 | Caller attributes reduced to (value & $70) \| $02 during initialization. | `81:9C79`, `81:F0D3`, `81:F0D9` |
| Child direct page | +$13 | 1 | Entry duration decremented once per active update that passes both release tests. | `84:8F3E`, `84:8EEE` |
| Child direct page | +$14 | 2 | Current timing pointer in bank $AF. The normal path advances three bytes per expired entry. | `84:8F20`, `84:8F38`, `84:8EF8` |
| Child direct page | +$16 | 1 | Fixed selector $60, multiplied by three to select a long pointer. | `81:F0EB`, `84:8F0E` |
| Child direct page | +$18 | 1 | Cleared on initialization. | `81:F0D1` |
| Low WRAM | $0000 | 1 | Absolute scratch for the variant on either side of the slot search. | `81:9C66`, `81:9C7C` |
| Low WRAM | $0BAA | 1 | Current player state required to match the variant byte table. | `81:F105`, `81:F108` |
| Low WRAM | $0BAD | 2 | Integer player X. | `81:F0DD`, `81:F0F9` |
| Low WRAM | $0BB0 | 2 | Integer player Y. | `81:F0E2`, `81:F0FE` |
| ROM bank $86 | $DC64 | 2 | Expected states $0E and $14 at byte indexes zero and one, assuming the normal startup DBR. | `81:F108` |
| Low WRAM | $1F17 | 1 | Main scheduler filter byte. Nonzero sends family 1 to the restricted pass. | `80:D293` |
| Caller direct page | +$0F | 1 | Caller markers tested before spawning. Two sites test bit zero for variant zero. Two others test bit six for variant one. | `81:8703`, `81:8F1E`, `81:8992`, `81:911D` |
| Caller direct page | +$11 | 1 | Attribute source before the child applies its own mask. | `81:9C77` |
| Player direct page | +$02 | 1 | State byte at $0BAA when D is $0BA8. The player dispatcher indexes this byte directly. | `81:829C`, `81:9682`, `81:96BD` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F3E5` | `8E F4` | `80` | `80:F48E` | `80:D36F` | Normal pass, indexed by twice ID $0B. |
| `80:F3E5` | `8E F4` | `80` | `80:F48E` | `80:D396` | Restricted pass uses the same dispatch word. |
| `80:F48F` | `C7 F0 81` | encoded | `81:F0C7` | `80:F48E` | Long operand of the family 1 bridge. |
| `81:F0F0` | `07 8F 84` | encoded | `84:8F07` | `81:F0EF` | Initialize the timing sequence. |
| `81:F112` | `98 83 82` | encoded | `82:8398` | `81:F111` | Common release. |
| `81:F116` | `B4 80 82` | encoded | `82:80B4` | `81:F115` | Position check. |
| `81:F11A` | `EA 8E 84` | encoded | `84:8EEA` | `81:F119` | Advance the timing sequence. |
| `81:9C6A` | `D3 82 82` | encoded | `82:82D3` | `81:9C69` | Pool search returning a slot address in wide X. |
| `AF:A120` | `60 CB AF` | encoded | `AF:CB60` | `84:8F1C` | Sequence base read as a word plus the bank loaded by $84:8F24. |
| `80:D299` | `80 D3` | `80` | `80:D380` | `80:D298` | Filtered family 1 pass. |
| `80:D29E` | `5B D3` | `80` | `80:D35B` | `80:D29D` | Ordinary family 1 pass. |
| `81:870B` | `66 9C` | `81` | `81:9C66` | `81:870A` | Tail request for variant zero. |
| `81:8F26` | `66 9C` | `81` | `81:9C66` | `81:8F25` | Second variant zero tail request. |
| `81:8999` | `66 9C` | `81` | `81:9C66` | `81:8998` | Variant one request. |
| `81:9124` | `66 9C` | `81` | `81:9C66` | `81:9123` | Second variant one request. |
| `82:A03E` | `58 83 82` | encoded | `82:8358` | `82:A03D` | Separate allocator, excluded from family 1. |
| `81:82AF` | `51 86` | `81` | `81:8651` | `81:829E` | Player state $0E handler. |
| `81:82B5` | `04 89` | `81` | `81:8904` | `81:829E` | Player state $14 handler. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:DC64` | `035C64` | `81:F108` | 2 | 1 | 1 | 2 | Expected player action bytes for tracking and stationary variants, compared with $0BAA before consuming the previous marker. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:801B

Install the normal data bank.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86          ; Prepare bank $86.
80:801D   8   8   PHA
80:801E   8   8   PLB               ; PLB establishes the normal data bank. The indirect calls use program bank $80.
```

### 80:D35B

Walk family 1 slots from $1928 up to $1D08 exclusive.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928
80:D360  16   8   TCD               ; Set D to the current record.
80:D361  16   8   SEP #$30          ; Select narrow registers before dispatch.
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip empty records.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Reset bit 7 of +$0E before the handler.
80:D36B   8   8   LDA $0A           ; Read +$0A and double the byte for the $F3CF table.
80:D36D   8   8   ASL A
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Call the bank $80 bridge through the indexed word.
80:D372   8   8   REP #$21
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020        ; Advance D by $20 for each of the 31 slots.
80:D378  16   8   CMP #$1D08
80:D37B  16   8   BCC $80:D360
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:D380

Alternative pass with a high-bit activity filter.

```asm
; Source    M   X   Instruction       Interpretation
80:D380   8   8   REP #$20
80:D382  16   8   LDA #$1928
80:D385  16   8   TCD
80:D386  16   8   SEP #$30          ; Force M8 and X8.
80:D388   8   8   LDA $00
80:D38A   8   8   BEQ $80:D3A3      ; Empty slots skip both actions.
80:D38C   8   8   BPL $80:D39B      ; Nonzero slots with bit 7 clear skip the actor call.
80:D38E   8   8   LDA #$80
80:D390   8   8   TRB $0E           ; Clear bit 7 of +$0E before the call.
80:D392   8   8   LDA $0A
80:D394   8   8   ASL A
80:D395   8   8   TAX
80:D396   8   8   JSR ($F3CF,X)     ; Use the same word as the normal pass for this ID.
80:D399   8   8   BRA $80:D3A3      ; Continue at the common slot increment.
```

### 80:D39B

Conditional position check and slot increment.

```asm
; Source    M   X   Instruction       Interpretation
80:D39B   8   8   LDA $0E
80:D39D   8   8   BPL $80:D3A3      ; Skip the position check unless +$0E bit 7 was set.
80:D39F   8   8   JSL $8280B4       ; Call the common camera-relative check.
80:D3A3   8   8   REP #$21
80:D3A5  16   8   TDC
80:D3A6  16   8   ADC #$0020        ; Advance to the next $20-byte slot.
80:D3A9  16   8   CMP #$1D08
80:D3AC  16   8   BCC $80:D385      ; Re-enter while below the end address.
80:D3AE  16   8   SEP #$30
80:D3B0   8   8   RTS
```

### 80:F48E

Bridge for family 1 ID $0B.

```asm
; Source    M   X   Instruction       Interpretation
80:F48E   8   8   JSL $81F0C7       ; Long call with the selected slot in D.
80:F492   8   8   RTS               ; Return to the calling slot loop.
```

### 81:F0C7

Initialize once and select a sequence.

```asm
; Source    M   X   Instruction       Interpretation
81:F0C7   8   8   LDA $01
81:F0C9   8   8   BNE $81:F0F3      ; Any nonzero phase skips initialization.
81:F0CB   8   8   INC $01           ; Advance zero to one.
81:F0CD   8   8   LDA #$80
81:F0CF   8   8   TSB $00           ; Keep occupancy bits and allow the restricted pass to update this slot.
81:F0D1   8   8   STZ $18           ; Clear +$18.
81:F0D3   8   8   LDA $11
81:F0D5   8   8   AND #$70
81:F0D7   8   8   ORA #$02
81:F0D9   8   8   STA $11           ; Preserve bits 4 through 6 and set only bit 1 outside that mask.
81:F0DB   8   8   REP #$20
81:F0DD  16   8   LDA $0BAD
81:F0E0  16   8   STA $05           ; Copy the player X word.
81:F0E2  16   8   LDA $0BB0
81:F0E5  16   8   STA $08           ; Copy the player Y word.
81:F0E7  16   8   SEP #$20
81:F0E9   8   8   LDA #$60
81:F0EB   8   8   STA $16           ; Use selector $60 regardless of variant.
81:F0ED   8   8   LDA $0B
81:F0EF   8   8   JML $848F07       ; Tail-call the sequence selector with +$0B in A. No state check runs this pass.
```

### 81:F0F3

Run the active state and test the old marker.

```asm
; Source    M   X   Instruction       Interpretation
81:F0F3   8   8   LDX $0B           ; Read the variant into X. No range check.
81:F0F5   8   8   BNE $81:F105      ; Nonzero keeps the original coordinates.
81:F0F7   8   8   REP #$20
81:F0F9  16   8   LDA $0BAD
81:F0FC  16   8   STA $05           ; Refresh X on variant zero.
81:F0FE  16   8   LDA $0BB0
81:F101  16   8   STA $08           ; Refresh Y on variant zero.
81:F103  16   8   SEP #$20
81:F105   8   8   LDA $0BAA
81:F108   8   8   CMP $DC64,X       ; Compare $0BAA with $86:DC64,X. Variant zero needs $0E and variant one needs $14.
81:F10B   8   8   BNE $81:F111      ; Mismatch immediately releases the effect.
81:F10D   8   8   LDA $0F
81:F10F   8   8   BPL $81:F115      ; The old marker must be nonnegative to continue.
81:F111   8   8   JML $828398       ; Release through the common word clears.
```

### 81:F115

Survive this update.

```asm
; Source    M   X   Instruction       Interpretation
81:F115   8   8   JSL $8280B4       ; Call the position check before advancing the sequence.
81:F119   8   8   JML $848EEA       ; A newly loaded terminal marker is observed by the actor on the following update.
```

### 82:8398

Release a slot.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Clear occupancy and phase together.
82:839C  16   8   STZ $02           ; Clear the next two bytes.
82:839E  16   8   STZ $0E           ; Reset the position and marker flags. ID and variant remain until another writer updates them.
82:83A0  16   8   SEP #$20
82:83A2   8   8   RTL
```

### 81:9C66

Request an effect from the shared family 1 pool.

```asm
; Source    M   X   Instruction       Interpretation
81:9C66   8   8   STA $0000         ; Preserve the variant byte in absolute scratch.
81:9C69   8   8   JSL $8282D3       ; Search for an unused slot. Result X is wide.
```

### 81:9C6D

Install ID, attributes and variant on success.

```asm
; Source    M   X   Instruction       Interpretation
81:9C6D   8  16   BNE $81:9C82      ; Allocation failure jumps past all slot writes.
81:9C6F   8  16   INC $0000,X       ; Set the new occupancy byte to one.
81:9C72   8  16   LDA #$0B
81:9C74   8  16   STA $000A,X       ; Set the slot ID to $0B.
81:9C77   8  16   LDA $11
81:9C79   8  16   STA $0011,X       ; Copy attributes from the caller direct page.
81:9C7C   8  16   LDA $0000
81:9C7F   8  16   STA $000B,X       ; Write the selector from scratch into +$0B.
81:9C82   8  16   SEP #$10          ; Return narrow indexes on both paths.
81:9C84   8   8   RTS
```

### 84:8F07

Resolve duration data for the selected variant.

```asm
; Source    M   X   Instruction       Interpretation
84:8F07   8   8   PHP
84:8F08   8   8   PHB
84:8F09   8   8   REP #$30
84:8F0B  16  16   STA $000E         ; Save A. Only the low byte is used as a variant.
84:8F0E  16  16   LDA $16
84:8F10  16  16   AND #$00FF
84:8F13  16  16   STA $000C
84:8F16  16  16   ASL A             ; Double the +$16 selector then add it once more.
84:8F17  16  16   CLC
84:8F18  16  16   ADC $000C
84:8F1B  16  16   TAX
84:8F1C  16  16   LDA $AFA000,X     ; Selector $60 selects the 24-bit pointer at $AF:A120.
84:8F20  16  16   STA $14
84:8F22  16  16   SEP #$20
84:8F24   8  16   LDA $AFA002,X
84:8F28   8  16   PHA
84:8F29   8  16   PLB               ; Load bank $AF from the high byte of the pointer.
84:8F2A   8  16   REP #$20
84:8F2C  16  16   LDA $000E
84:8F2F  16  16   AND #$00FF
84:8F32  16  16   ASL A             ; Multiply the variant byte by two.
84:8F33  16  16   TAY
84:8F34  16  16   LDA ($14),Y       ; Relative offsets $0004 and $0015 lead to $AF:CB64 and $AF:CB75.
84:8F36  16  16   ADC $14
84:8F38  16  16   STA $14           ; Commit the new cursor after adding the base. The advance path enters with X8 instead of X16.
```

### 84:8F3A

Read a duration and the associated control bits.

```asm
; Source    M   X   Instruction       Interpretation
84:8F3A  16  16   SEP #$30          ; Both index widths converge here.
84:8F3C   8   8   LDA ($14)
84:8F3E   8   8   STA $13           ; Load the countdown.
84:8F40   8   8   LDY #$01
84:8F42   8   8   LDA ($14),Y
84:8F44   8   8   STA $0F           ; Store the second byte as the marker.
84:8F46   8   8   INY
84:8F47   8   8   LDA ($14),Y
84:8F49   8   8   STA $17
84:8F4B   8   8   LDA #$80
84:8F4D   8   8   TSB $17
84:8F4F   8   8   PLB               ; Restore the caller bank.
84:8F50   8   8   PLP               ; Restore the status saved on the stack.
```

### 84:8F51

Return directly to the bridge.

```asm
; Source    M   X   Instruction       Interpretation
84:8F51   8   8   RTL               ; Both tail calls inherit the long-call return address and restore M8 and X8.
```

### 84:8EEA

Advance the countdown on a surviving pass.

```asm
; Source    M   X   Instruction       Interpretation
84:8EEA   8   8   PHP
84:8EEB   8   8   PHB
84:8EEC   8   8   SEP #$30
84:8EEE   8   8   DEC $13           ; Decrement the duration.
84:8EF0   8   8   BNE $84:8F4F      ; A positive remainder keeps the current marker.
84:8EF2   8   8   LDA #$AF
84:8EF4   8   8   PHA
84:8EF5   8   8   PLB               ; Reload the timing bank.
84:8EF6   8   8   REP #$21
84:8EF8  16   8   LDA $14
84:8EFA  16   8   ADC #$0003        ; Advance by three bytes on expiry.
84:8EFD  16   8   LDY $0F
84:8EFF  16   8   BPL $84:8F38      ; The actor already rejected negative markers, so its normal path takes this branch.
84:8F01  16   8   STA $14
84:8F03  16   8   ADC ($14)         ; The generic loop displacement is unreachable if the actor marker remained nonnegative.
84:8F05  16   8   BRA $84:8F38
```

### 82:80B4

Position check on active records only.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020
82:80C0  16   8   CMP #$0140
82:80C3  16   8   BCS $82:80D4      ; Horizontal offsets outside [-32,287] fail.
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010
82:80CF  16   8   CMP #$0100
82:80D2  16   8   BCC $82:80D9      ; Within the horizontal range, vertical offsets [-16,239] pass.
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; Offscreen simply clears +$0E. The timing call still follows.
82:80D8   8   8   RTL
```

### 82:80D9

In-range continuation.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Set +$0E to $81.
82:80DF   8   8   SEP #$30
82:80E1   8   8   LDX $12
82:80E3   8   8   BPL $82:80E7
82:80E5   8   8   LDX #$0A          ; Negative +$12 selects offset ten.
82:80E7   8   8   JMP ($80EA,X)     ; Dispatch an in-range record through the common bank $82 table.
```

### 80:D293

Choose the pass in the main scheduler.

```asm
; Source    M   X   Instruction       Interpretation
80:D293   8   8   LDX $1F17         ; Read the family 1 filter byte.
80:D296   8   8   BEQ $80:D29D      ; Zero selects the ordinary pass.
80:D298   8   8   JSR $D380         ; Otherwise update high-bit slots only.
80:D29B   8   8   BRA $80:D2A0      ; Skip the other call.
```

### 80:D29D

Unfiltered path.

```asm
; Source    M   X   Instruction       Interpretation
80:D29D   8   8   JSR $D35B         ; Run the ordinary pass.
```

### 82:82D3

Find the first unused family 1 slot.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8   8   REP #$30
82:82D5  16  16   LDX #$1928        ; Start at the first direct page.
82:82D8  16  16   LDA $0000,X       ; Read occupancy and phase as one word.
82:82DB  16  16   BEQ $82:833B      ; Both bytes must be zero.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08        ; Stop before the next pool.
82:82E6  16  16   BCC $82:82D8
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; No slot returns A8 = 1 and Z clear, with indexes still wide.
82:82EC   8  16   RTL
```

### 82:833B

Return the slot in X.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z, leaving both indexes wide.
82:833D   8  16   RTL
```

### 81:8703

First tracking request site.

```asm
; Source    M   X   Instruction       Interpretation
81:8703   8   8   LDA $0F           ; Read the caller marker byte.
81:8705   8   8   LSR A
81:8706   8   8   BCC $81:870D      ; Bit zero clear skips the request.
81:8708   8   8   LDA #$00
81:870A   8   8   JMP $9C66         ; Tail-call the helper with variant zero.
```

### 81:870D

No tracking request.

```asm
; Source    M   X   Instruction       Interpretation
81:870D   8   8   RTS               ; Return to the calling player routine.
```

### 81:8F1E

Second tracking request site.

```asm
; Source    M   X   Instruction       Interpretation
81:8F1E   8   8   LDA $0F           ; Test the caller marker low bit.
81:8F20   8   8   LSR A
81:8F21   8   8   BCC $81:8F28      ; Skip when clear.
81:8F23   8   8   LDA #$00
81:8F25   8   8   JMP $9C66         ; Tail-call with variant zero.
```

### 81:8F28

Second no-request return.

```asm
; Source    M   X   Instruction       Interpretation
81:8F28   8   8   RTS               ; Return without allocation.
```

### 81:8992

First stationary request site.

```asm
; Source    M   X   Instruction       Interpretation
81:8992   8   8   BIT $0F           ; BIT transfers marker bit 6 to V.
81:8994   8   8   BVC $81:899B      ; Skip allocation when clear.
81:8996   8   8   LDA #$01
81:8998   8   8   JSR $9C66         ; Call the helper with variant one.
81:899B   8   8   LDA #$35
81:899D   8   8   JMP $9536         ; Continue with the same tail on either path.
```

### 81:911D

Second stationary request site.

```asm
; Source    M   X   Instruction       Interpretation
81:911D   8   8   BIT $0F           ; Test marker bit 6.
81:911F   8   8   BVC $81:9126      ; Skip the helper when clear.
81:9121   8   8   LDA #$01
81:9123   8   8   JSR $9C66         ; Request variant one.
81:9126   8   8   JSL $848EEA       ; Advance the caller sequence after the optional request.
81:912A   8   8   RTS
```

### 82:A03D

Disambiguate another store of ID $0B.

```asm
; Source    M   X   Instruction       Interpretation
82:A03D   8   8   JSL $828358       ; The store at $82:A04F follows a different allocator.
```

### 82:8358

Different search range.

```asm
; Source    M   X   Instruction       Interpretation
82:8358   8   8   REP #$30
82:835A  16  16   LDX #$1428        ; This search starts at $1428, outside the $1928 family 1 pool.
82:835D  16  16   LDA $0000,X
```

### 82:A041

Different ID namespace.

```asm
; Source    M   X   Instruction       Interpretation
82:A041   8  16   BNE $82:A07D      ; Skip indexed writes on allocation failure.
82:A043   8  16   INC $0000,X
82:A046   8  16   LDA $39
82:A048   8  16   ORA $02
82:A04A   8  16   STA $000B,X
82:A04D   8  16   LDA #$0B
82:A04F   8  16   STA $000A,X       ; This $0B goes to a separate pool.
```

### 81:829C

Resolve the required player states independently of the effect pool.

```asm
; Source    M   X   Instruction       Interpretation
81:829C   8   8   LDX $02           ; Player +$02 is already an even byte offset.
81:829E   8   8   JMP ($82A1,X)     ; Index the bank $81 player state table.
```

### 81:9680

Enter player state $0E.

```asm
; Source    M   X   Instruction       Interpretation
81:9680   8   8   LDA #$0E
81:9682   8   8   STA $02           ; Choose the state required by effect variant zero.
81:9684   8   8   STZ $03           ; Reset the player substate.
81:9686   8   8   RTS
```

### 81:96BB

Enter player state $14.

```asm
; Source    M   X   Instruction       Interpretation
81:96BB   8   8   LDA #$14
81:96BD   8   8   STA $02           ; Choose the state required by variant one.
81:96BF   8   8   STZ $03           ; Reset the player substate.
81:96C1   8   8   RTS
```

### 81:9D5D

Corroborate the player direct page.

```asm
; Source    M   X   Instruction       Interpretation
81:9D5D   8   8   PHD
81:9D5E   8   8   REP #$20
81:9D60  16   8   LDA #$0BA8        ; Load $0BA8, placing +$02 at $0BAA.
81:9D63  16   8   TCD               ; Select that direct page in a player helper.
81:9D64  16   8   SEP #$20
81:9D66   8   8   LDA $64
81:9D68   8   8   BNE $81:9D6E
81:9D6A   8   8   JSL $8491BE
81:9D6E   8   8   PLD               ; Restore D.
81:9D6F   8   8   RTL
```

## Sources

- `MegaEDXCore/Research/mmx1-boomer-kuwanger.json`
- `docs/parity/x1-capsule-acquisition.md`
- `tools/parity/extract_x1_wall_source.py`
- `XSharp/Engine/Entities/Effects/X1DashDust.cs`
- `XSharp/Engine/Entities/Effects/X1HurtPulse.cs`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp.Tests/X1HurtPulseTests.cs`
- `tools/parity/test_x1_effect_tables.py`

## Open questions

- The indexed compare assumes the usual startup DBR $86. The two observed variants do not establish valid behavior for any other caller-supplied byte.
- The caller markers are level tests. These paths do not retry allocation on failure, but a later update could independently request another slot. Timing totals assume uninterrupted dispatch, stable player state and no outside writes.
- The tests cover CPU activity, cursors, position and list submission. The state bytes and caller markers are fixture inputs. Compare the stationary variant and composited player pose independently in a live trace.
- The two player vectors and four request sites establish state-dependent tracking. Specific visual naming and indirect entry paths remain open.

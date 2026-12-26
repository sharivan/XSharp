# X1 — Shared boss defeat countdown, component changes and late smoke

X1 USA v1.0, $84:A76D at headerless file offset $02276D. The 13-entry table at $84:A672 links the initial hold in x1-pool-f3cf-43 to the award in x1-boss-victory. In the measured zero-HP player case, dispatch visit 0 arms 60, visit 60 starts the effects and visit 503 returns $80. With the first effect visit numbered tick 0, scatter is still called on 313. The smoke test also runs on odd ticks 133 through 191. Its four-tick clock can therefore select 15 additional attempts.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D = boss record | +$03 | 1 | Defeat step as an even byte displacement, $00 through $18. | `84:A66D`, `84:A779`, `84:A7B1`, `84:A7E3`, `84:A81A`, `84:A910`, `84:A956` |
| D = boss record | +$05 | 2 | Integer X for small smoke. | `84:AAB7` |
| D = boss record | +$08 | 2 | Integer Y for small smoke. | `84:AACB` |
| D = boss record | +$11 | 1 | Only bit 6 is copied. | `84:AA9F` |
| Low WRAM | $00A1 | 1 | Publication request. Early steps set a bit, later steps write the whole byte. | `84:A739`, `84:A7B7`, `84:A8FB`, `84:A93C`, `84:A9CA` |
| Low WRAM | $0B9C | 1 | Independent four-visit clock input. | `84:AA85` |
| Low WRAM | $0BCF | 1 | Low seven bits determine the player branch. | `84:A751` |
| Low WRAM | $1F49 | 1 | Incremented after taking the second snapshot. | `84:A73C` |
| Low WRAM | $0300 | 512 | Working words. The two special subranges are $0400..047F and $0480..049F. | `84:A6F1`, `84:A70D`, `84:A7A5`, `84:A7D7`, `84:A897`, `84:A8EC`, `84:A931`, `84:A9BB` |
| Low WRAM | $0000 | 8 | Temporary components during color updates, then two integer bases and two masks during scatter. | `84:A85C`, `84:A862`, `84:A868`, `84:A878`, `84:AA6D`, `84:AA70`, `84:AA76`, `84:AA79` |
| Low WRAM | $0008 | 1 | Scatter gate mask. | `84:AA65` |
| WRAM $7F | $E000 | 1 | Primary byte countdown. | `84:A6D0`, `84:A76F`, `84:A7AD`, `84:A83E`, `84:A906`, `84:A94C`, `84:A96D` |
| WRAM $7F | $E001 | 1 | 31 changes per sweep. | `84:A775`, `84:A847`, `84:A90C`, `84:A944`, `84:A952` |
| WRAM $7F | $E200 | 512 | Original working words. | `84:A6E5`, `84:A97B` |
| WRAM $7F | $E400 | 512 | Biased working words. | `84:A731`, `84:A7D7` |
| Small slot at $1928 + 32 × index | +$00 | 1 | Active byte. | `84:AA92` |
| Small slot at $1928 + 32 × index | +$05 | 2 | Integer X. | `84:AAB9` |
| Small slot at $1928 + 32 × index | +$08 | 2 | Integer Y. | `84:AACD` |
| Small slot at $1928 + 32 × index | +$0A | 1 | Kind nine. | `84:AA97` |
| Small slot at $1928 + 32 × index | +$0B | 1 | Parameter $80. | `84:AA9C` |
| Small slot at $1928 + 32 × index | +$0C | 1 | Direction bit. | `84:AAA3` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `84:A672` | `8C A6` | `84` | `84:A68C` | `84:A66F` | Offset $00. Initial hold. See x1-pool-f3cf-43. |
| `84:A674` | `CB A6` | `84` | `84:A6CB` | `84:A66F` | Offset $02. 60 visits to the effect setup. |
| `84:A676` | `89 A7` | `84` | `84:A789` | `84:A66F` | Offset $04. 120 visits to the first flash. |
| `84:A678` | `C0 A7` | `84` | `84:A7C0` | `84:A66F` | Offset $06. First restoration after two visits. |
| `84:A67A` | `F2 A7` | `84` | `84:A7F2` | `84:A66F` | Offset $08. Second flash after two visits. |
| `84:A67C` | `C0 A7` | `84` | `84:A7C0` | `84:A66F` | Offset $0A. Second restoration after two visits. |
| `84:A67E` | `F2 A7` | `84` | `84:A7F2` | `84:A66F` | Offset $0C. Third flash after two visits. |
| `84:A680` | `C0 A7` | `84` | `84:A7C0` | `84:A66F` | Offset $0E. Third restoration after two visits. |
| `84:A682` | `29 A8` | `84` | `84:A829` | `84:A66F` | Offset $10. 31 brightness changes in 62 visits. |
| `84:A684` | `17 A9` | `84` | `84:A917` | `84:A66F` | Offset $12. Hold for 90, then 31 additions. |
| `84:A686` | `5D A9` | `84` | `84:A95D` | `84:A66F` | Offset $14. Wait 40 and restore over 31 changes. |
| `84:A688` | `E5 A9` | `84` | `84:A9E5` | `84:A66F` | Offset $16. Final 30 visits and stage branch in x1-boss-victory. |
| `84:A68A` | `3B AA` | `84` | `84:AA3B` | `84:A66F` | Offset $18. Idle zero return. |
| `84:A759` | `AD 9F 84` | encoded | `84:9FAD` | `84:A758` | A surviving player uses x1-shared-849f97. That trace ends before the bank $40 read. |
| `84:A780` | `A2 88 80` | encoded | `80:88A2` | `84:A77F` | Submit the positional CPU request. |
| `84:A784` | `85 AA` | `84` | `84:AA85` | `84:A783` | Short smoke attempt. |
| `84:A787` | `63 AA` | `84` | `84:AA63` | `84:A786` | Tail-call the scatter wrapper. |
| `84:A7BB` | `85 AA` | `84` | `84:AA85` | `84:A7BA` | Smoke test on both paths. |
| `84:A7BE` | `63 AA` | `84` | `84:AA63` | `84:A7BD` | Scatter on both paths. |
| `84:A7ED` | `85 AA` | `84` | `84:AA85` | `84:A7EC` | Smoke test. |
| `84:A7F0` | `63 AA` | `84` | `84:AA63` | `84:A7EF` | Scatter. |
| `84:A824` | `85 AA` | `84` | `84:AA85` | `84:A823` | Smoke test. |
| `84:A827` | `63 AA` | `84` | `84:AA63` | `84:A826` | Scatter. |
| `84:A837` | `85 AA` | `84` | `84:AA85` | `84:A836` | Smoke test on every intervening wait. |
| `84:A83A` | `63 AA` | `84` | `84:AA63` | `84:A839` | Scatter. |
| `84:A915` | `63 AA` | `84` | `84:AA63` | `84:A914` | Scatter even on the last change. |
| `84:A923` | `63 AA` | `84` | `84:AA63` | `84:A922` | Keep the scatter wrapper active. |
| `84:A95B` | `63 AA` | `84` | `84:AA63` | `84:A95A` | Last scatter call includes tick 313. |
| `84:AA7F` | `C6 A4 84` | encoded | `84:A4C6` | `84:AA7E` | Choose request, X and Y before trying the 31-slot pool. |
| `84:AA8D` | `D3 82 82` | encoded | `82:82D3` | `84:AA8C` | Search for a free $20-byte record. M8/X16 on return. |
| `84:AAA9` | `86 90 84` | encoded | `84:9086` | `84:AAA8` | Horizontal draw. |
| `84:AABD` | `86 90 84` | encoded | `84:9086` | `84:AABC` | Vertical draw. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 84:A66D

Shared defeat entry, M8/X8, actor direct page, DBR $86 and binary arithmetic. The table performs a tail jump, so each long return goes directly to the caller.

```asm
; Source    M   X   Instruction       Interpretation
84:A66D   8   8   LDX $03           ; Already doubled byte offset.
84:A66F   8   8   JMP ($A672,X)     ; No range check. The last legal offset is $18.
```

### 84:A6CB

Step 2 decrements the timer armed by step zero. That step set the actor status to $FF, incremented the update gates and requested the $18 hold for a player with HP.

```asm
; Source    M   X   Instruction       Interpretation
84:A6CB   8   8   LDA $7FE000
84:A6CF   8   8   DEC A             ; Predecrement byte. An initial zero would wrap.
84:A6D0   8   8   STA $7FE000
84:A6D4   8   8   BEQ $84:A6D9      ; Continue in this visit on expiry.
84:A6D6   8   8   LDA #$00          ; Earlier visits return zero.
84:A6D8   8   8   RTL
```

### 84:A6D9

Take a 512-byte snapshot before the first modification. MVN changes DBR, so PLB precedes the absolute reads.

```asm
; Source    M   X   Instruction       Interpretation
84:A6D9   8   8   PHB
84:A6DA   8   8   REP #$30
84:A6DC  16  16   LDX #$0300
84:A6DF  16  16   LDY #$E200
84:A6E2  16  16   LDA #$01FF        ; Move count minus one.
84:A6E5  16  16   MVN $00,$7F       ; $00:0300..04FF to $7F:E200..E3FF.
84:A6E8  16  16   PLB               ; Recover DBR.
84:A6E9  16  16   PHD
84:A6EA  16  16   LDA #$0000
84:A6ED  16  16   TCD               ; Use scratch at D = 0.
```

### 84:A6EE

Increase just the low five bits of 192 words. Process $0300..03FF and $0480..04FF, skipping the 64 middle words.

```asm
; Source    M   X   Instruction       Interpretation
84:A6EE  16  16   LDX #$0000
84:A6F1  16  16   LDA $0300,X
84:A6F4  16  16   AND #$001F        ; Separate red.
84:A6F7  16  16   CLC
84:A6F8  16  16   ADC #$0007        ; Add seven.
84:A6FB  16  16   CMP #$0020
84:A6FE  16  16   BCC $84:A703
84:A700  16  16   LDA #$001F        ; Clamp to 31.
84:A703  16  16   STA $00
84:A705  16  16   LDA $0300,X
84:A708  16  16   AND #$FFE0        ; Keep all other bits unchanged.
84:A70B  16  16   ORA $00
84:A70D  16  16   STA $0300,X       ; Replace the low component.
84:A710  16  16   INX
84:A711  16  16   INX
84:A712  16  16   CPX #$0100
84:A715  16  16   BCC $84:A6F1      ; First 128 words.
84:A717  16  16   CPX #$0200
84:A71A  16  16   BCS $84:A726      ; Finish after byte displacement $1FE.
84:A71C  16  16   CPX #$0180
84:A71F  16  16   BCS $84:A6F1
84:A721  16  16   LDX #$0180        ; Resume at displacement $180.
84:A724  16  16   BRA $84:A6F1
```

### 84:A726

Save the biased version for the three flash restorations. Rejoin the six clears documented in x1-pool-f3cf-43.

```asm
; Source    M   X   Instruction       Interpretation
84:A726  16  16   PLD               ; Restore the actor's direct page.
84:A727  16  16   PHB
84:A728  16  16   LDX #$0300
84:A72B  16  16   LDY #$E400
84:A72E  16  16   LDA #$01FF
84:A731  16  16   MVN $00,$7F       ; $00:0300..04FF to $7F:E400..E5FF.
84:A734  16  16   PLB
84:A735  16  16   SEP #$30
84:A737   8   8   LDA #$01
84:A739   8   8   TSB $00A1         ; Set bit zero, keep the other bits.
84:A73C   8   8   INC $1F49         ; Increment the lock that x1-boss-victory shows being cleared for a surviving player.
```

### 84:A751

The branch from x1-shared-84a041 decides which path can be followed through the available buses.

```asm
; Source    M   X   Instruction       Interpretation
84:A751   8   8   LDA $0BCF
84:A754   8   8   AND #$7F          ; Ignore the refresh bit.
84:A756   8   8   BEQ $84:A76D      ; Zero jumps directly to effect setup, without a player restoration draw.
84:A758   8   8   JSL $849FAD       ; A surviving player uses x1-shared-849f97. That trace ends before the bank $40 read.
```

### 84:A76D

Effect tick zero. The first update of the 120 timer is on the next dispatch.

```asm
; Source    M   X   Instruction       Interpretation
84:A76D   8   8   LDA #$78
84:A76F   8   8   STA $7FE000       ; Arm 120.
84:A773   8   8   LDA #$1F
84:A775   8   8   STA $7FE001       ; Separate count of component changes.
84:A779   8   8   INC $03           ; Advance to offset four.
84:A77B   8   8   INC $03
84:A77D   8   8   LDA #$21
84:A77F   8   8   JSL $8088A2       ; Submit the positional CPU request.
84:A783   8   8   JSR $AA85         ; Short smoke attempt.
84:A786   8   8   JMP $AA63         ; Tail-call the scatter wrapper.
```

### 84:A789

Step four. Effect tick 120 fills the working span with $FF on timer expiry. The overlapping forward move repeats the byte just written.

```asm
; Source    M   X   Instruction       Interpretation
84:A789   8   8   LDA $7FE000
84:A78D   8   8   DEC A             ; One countdown per visit.
84:A78E   8   8   STA $7FE000
84:A792   8   8   BNE $84:A7BA      ; Skip the fill until zero.
84:A794   8   8   LDA #$FF
84:A796   8   8   STA $0300         ; Seed byte.
84:A799   8   8   PHB
84:A79A   8   8   REP #$30
84:A79C  16  16   LDX #$0300
84:A79F  16  16   LDY #$0301
84:A7A2  16  16   LDA #$01FE
84:A7A5  16  16   MVN $00,$00       ; Copy 511 bytes from $0300 to $0301.
84:A7A8  16  16   PLB               ; Recover DBR.
84:A7A9  16  16   SEP #$30
84:A7AB   8   8   LDA #$02
84:A7AD   8   8   STA $7FE000       ; Start a two-visit step.
84:A7B1   8   8   INC $03
84:A7B3   8   8   INC $03
84:A7B5   8   8   LDA #$01          ; Set update bit.
84:A7B7   8   8   TSB $00A1
84:A7BA   8   8   JSR $AA85         ; Smoke test on both paths.
84:A7BD   8   8   JMP $AA63         ; Scatter on both paths.
```

### 84:A7C0

Steps six, ten and fourteen restore the biased words on ticks 122, 126 and 130.

```asm
; Source    M   X   Instruction       Interpretation
84:A7C0   8   8   LDA $7FE000
84:A7C4   8   8   DEC A
84:A7C5   8   8   STA $7FE000
84:A7C9   8   8   BNE $84:A7EC      ; Wait one visit.
84:A7CB   8   8   PHB
84:A7CC   8   8   REP #$30
84:A7CE  16  16   LDX #$E400
84:A7D1  16  16   LDY #$0300
84:A7D4  16  16   LDA #$01FF
84:A7D7  16  16   MVN $7F,$00       ; Copy 512 bytes from $7F:E400 to $00:0300.
84:A7DA  16  16   PLB
84:A7DB  16  16   SEP #$30
84:A7DD   8   8   LDA #$02
84:A7DF   8   8   STA $7FE000       ; Reset interval.
84:A7E3   8   8   INC $03           ; Advance two.
84:A7E5   8   8   INC $03
84:A7E7   8   8   LDA #$01
84:A7E9   8   8   TSB $00A1
84:A7EC   8   8   JSR $AA85         ; Smoke test.
84:A7EF   8   8   JMP $AA63         ; Scatter.
```

### 84:A7F2

Steps eight and twelve repeat the fill on ticks 124 and 128.

```asm
; Source    M   X   Instruction       Interpretation
84:A7F2   8   8   LDA $7FE000
84:A7F6   8   8   DEC A
84:A7F7   8   8   STA $7FE000
84:A7FB   8   8   BNE $84:A823      ; Wait one visit.
84:A7FD   8   8   PHB
84:A7FE   8   8   LDA #$FF
84:A800   8   8   STA $0300         ; Seed $FF.
84:A803   8   8   REP #$30
84:A805  16  16   LDX #$0300
84:A808  16  16   LDY #$0301
84:A80B  16  16   LDA #$01FE
84:A80E  16  16   MVN $00,$00       ; Forward overlap again.
84:A811  16  16   SEP #$30
84:A813   8   8   PLB
84:A814   8   8   LDA #$02
84:A816   8   8   STA $7FE000       ; Reset interval.
84:A81A   8   8   INC $03           ; Advance two.
84:A81C   8   8   INC $03
84:A81E   8   8   LDA #$01
84:A820   8   8   TSB $00A1
84:A823   8   8   JSR $AA85         ; Smoke test.
84:A826   8   8   JMP $AA63         ; Scatter.
```

### 84:A829

Step $10. On odd ticks 131..191 the countdown remains one. The smoke service still sees the independent low two bits of $0B9C.

```asm
; Source    M   X   Instruction       Interpretation
84:A829   8   8   LDA $7FE000
84:A82D   8   8   DEC A
84:A82E   8   8   STA $7FE000
84:A832   8   8   BEQ $84:A83C      ; Even ticks skip the smoke service.
84:A834   8   8   LDA #$00
84:A836   8   8   JSR $AA85         ; Smoke test on every intervening wait.
84:A839   8   8   JMP $AA63         ; Scatter.
```

### 84:A83C

Even ticks 132..192 apply 31 changes. Save actor D while using words in low scratch.

```asm
; Source    M   X   Instruction       Interpretation
84:A83C   8   8   LDA #$02
84:A83E   8   8   STA $7FE000       ; Reload two before touching the component counter.
84:A842   8   8   LDA $7FE001
84:A846   8   8   DEC A
84:A847   8   8   STA $7FE001       ; Consume one change.
84:A84B   8   8   REP #$30
84:A84D  16  16   PHD
84:A84E  16  16   LDA #$0000
84:A851  16  16   TCD               ; D = 0.
84:A852  16  16   LDX #$0000        ; Start byte displacement zero.
```

### 84:A855

Brighten $0300..03FF and $04A0..04FF by one per component. Each field saturates independently at 31. The reconstructed word has bit 15 clear.

```asm
; Source    M   X   Instruction       Interpretation
84:A855  16  16   LDA $0300,X
84:A858  16  16   TAY
84:A859  16  16   AND #$7C00        ; Blue mask.
84:A85C  16  16   STA $00
84:A85E  16  16   TYA
84:A85F  16  16   AND #$03E0        ; Green mask.
84:A862  16  16   STA $02
84:A864  16  16   TYA
84:A865  16  16   AND #$001F        ; Red mask.
84:A868  16  16   STA $04
84:A86A  16  16   LDA $00
84:A86C  16  16   CLC
84:A86D  16  16   ADC #$0400
84:A870  16  16   CMP #$8000
84:A873  16  16   BCC $84:A878
84:A875  16  16   LDA #$7C00        ; Blue ceiling.
84:A878  16  16   STA $06
84:A87A  16  16   LDA $02
84:A87C  16  16   CLC
84:A87D  16  16   ADC #$0020
84:A880  16  16   CMP #$03E0
84:A883  16  16   BCC $84:A888
84:A885  16  16   LDA #$03E0        ; Green ceiling.
84:A888  16  16   TSB $06           ; Merge into scratch $06.
84:A88A  16  16   LDA $04
84:A88C  16  16   INC A
84:A88D  16  16   CMP #$001F
84:A890  16  16   BCC $84:A895
84:A892  16  16   LDA #$001F        ; Red ceiling.
84:A895  16  16   ORA $06
84:A897  16  16   STA $0300,X       ; Publish all three components.
84:A89A  16  16   INX
84:A89B  16  16   INX
84:A89C  16  16   CPX #$0100
84:A89F  16  16   BCC $84:A855      ; First 128 words.
84:A8A1  16  16   CPX #$0200
84:A8A4  16  16   BCS $84:A8B0      ; End at 512 bytes.
84:A8A6  16  16   CPX #$01A0
84:A8A9  16  16   BCS $84:A855
84:A8AB  16  16   LDX #$01A0        ; Skip the 64 untouched words and 16 words reserved for darkening.
84:A8AE  16  16   BRA $84:A855
```

### 84:A8B0

Darken $0480..049F by one per component. The 64 words at $0400..047F are unchanged throughout these 31 updates.

```asm
; Source    M   X   Instruction       Interpretation
84:A8B0  16  16   LDX #$0000
84:A8B3  16  16   LDA $0480,X       ; Read one of sixteen words.
84:A8B6  16  16   TAY
84:A8B7  16  16   AND #$7C00
84:A8BA  16  16   STA $00
84:A8BC  16  16   TYA
84:A8BD  16  16   AND #$03E0
84:A8C0  16  16   STA $02
84:A8C2  16  16   TYA
84:A8C3  16  16   AND #$001F
84:A8C6  16  16   STA $04
84:A8C8  16  16   LDA $00
84:A8CA  16  16   SEC
84:A8CB  16  16   SBC #$0400        ; Subtract one from masked blue.
84:A8CE  16  16   BPL $84:A8D3
84:A8D0  16  16   LDA #$0000        ; Negative clamps to zero.
84:A8D3  16  16   STA $06
84:A8D5  16  16   LDA $02
84:A8D7  16  16   SEC
84:A8D8  16  16   SBC #$0020        ; Repeat for green.
84:A8DB  16  16   BPL $84:A8E0
84:A8DD  16  16   LDA #$0000
84:A8E0  16  16   TSB $06
84:A8E2  16  16   LDA $04
84:A8E4  16  16   DEC A             ; Decrement red.
84:A8E5  16  16   BPL $84:A8EA
84:A8E7  16  16   LDA #$0000
84:A8EA  16  16   ORA $06
84:A8EC  16  16   STA $0480,X       ; Publish the recombined word.
84:A8EF  16  16   INX
84:A8F0  16  16   INX
84:A8F1  16  16   CPX #$0020
84:A8F4  16  16   BCC $84:A8B3      ; Stride two until $20.
84:A8F6  16  16   PLD               ; Restore D.
84:A8F7  16  16   SEP #$30
84:A8F9   8   8   LDA #$01
84:A8FB   8   8   STA $00A1         ; Replace the whole update byte with one.
84:A8FE   8   8   LDA $7FE001
84:A902   8   8   BNE $84:A914      ; If changes remain, keep this step.
84:A904   8   8   LDA #$5A
84:A906   8   8   STA $7FE000       ; Arm 90.
84:A90A   8   8   LDA #$1F
84:A90C   8   8   STA $7FE001       ; Reset count to 31.
84:A910   8   8   INC $03
84:A912   8   8   INC $03
84:A914   8   8   JMP $AA63         ; Scatter even on the last change.
```

### 84:A917

Step $12 checks before decrementing. Ticks 193..282 consume exactly 90 visits.

```asm
; Source    M   X   Instruction       Interpretation
84:A917   8   8   LDA $7FE000
84:A91B   8   8   BEQ $84:A925      ; Zero at entry advances the middle strip on this visit.
84:A91D   8   8   DEC A
84:A91E   8   8   STA $7FE000       ; Decrement to zero without changing the strip yet.
84:A922   8   8   JMP $AA63         ; Keep the scatter wrapper active.
```

### 84:A925

Ticks 283..313 add the packed increment to the 16 darkened words. The preceding 31 decrements guarantee a zero start for the regular path. This loop has no saturation checks.

```asm
; Source    M   X   Instruction       Interpretation
84:A925   8   8   REP #$30
84:A927  16  16   LDX #$001E        ; Start at the final word.
84:A92A  16  16   LDA $0480,X
84:A92D  16  16   CLC
84:A92E  16  16   ADC #$0421        ; One packed step.
84:A931  16  16   STA $0480,X
84:A934  16  16   DEX
84:A935  16  16   DEX
84:A936  16  16   BPL $84:A92A      ; Reverse order.
84:A938  16  16   SEP #$30
84:A93A   8   8   LDA #$01
84:A93C   8   8   STA $00A1         ; Request publication.
84:A93F   8   8   LDA $7FE001
84:A943   8   8   DEC A
84:A944   8   8   STA $7FE001
84:A948   8   8   BNE $84:A95A      ; Hold this step until all 31 changes complete.
84:A94A   8   8   LDA #$28
84:A94C   8   8   STA $7FE000       ; Next countdown is 40.
84:A950   8   8   LDA #$1F
84:A952   8   8   STA $7FE001       ; Reset to 31.
84:A956   8   8   INC $03
84:A958   8   8   INC $03
84:A95A   8   8   JMP $AA63         ; Last scatter call includes tick 313.
```

### 84:A95D

Step $14. The first restore occurs on tick 353, then every other tick through 413.

```asm
; Source    M   X   Instruction       Interpretation
84:A95D   8   8   LDA $7FE000
84:A961   8   8   DEC A             ; Predecrement.
84:A962   8   8   STA $7FE000
84:A966   8   8   BEQ $84:A96B      ; Zero restores immediately.
84:A968   8   8   LDA #$00
84:A96A   8   8   RTL               ; No scatter on this phase.
```

### 84:A96B

Restore all 256 words toward the original low 15 bits. Every component unequal to the saved target is decremented by one. This depends on the preceding brightening sequence.

```asm
; Source    M   X   Instruction       Interpretation
84:A96B   8   8   LDA #$02
84:A96D   8   8   STA $7FE000       ; Continue at two-visit intervals.
84:A971   8   8   REP #$30
84:A973  16  16   PHD
84:A974  16  16   LDA #$0000
84:A977  16  16   TCD               ; Save actor context and use low scratch.
84:A978  16  16   LDX #$0000
84:A97B  16  16   LDA $7FE200,X     ; Original word at the same displacement.
84:A97F  16  16   TAY
84:A980  16  16   AND #$7C00
84:A983  16  16   STA $00
84:A985  16  16   TYA
84:A986  16  16   AND #$03E0
84:A989  16  16   STA $02
84:A98B  16  16   TYA
84:A98C  16  16   AND #$001F
84:A98F  16  16   STA $04
84:A991  16  16   LDA $0300,X       ; Current word.
84:A994  16  16   TAY
84:A995  16  16   AND #$7C00
84:A998  16  16   CMP $00
84:A99A  16  16   BEQ $84:A9A0      ; Equal blue stays unchanged.
84:A99C  16  16   SEC
84:A99D  16  16   SBC #$0400        ; Otherwise subtract one.
84:A9A0  16  16   STA $06
84:A9A2  16  16   TYA
84:A9A3  16  16   AND #$03E0
84:A9A6  16  16   CMP $02
84:A9A8  16  16   BEQ $84:A9AE      ; Equal green stays unchanged.
84:A9AA  16  16   SEC
84:A9AB  16  16   SBC #$0020
84:A9AE  16  16   TSB $06
84:A9B0  16  16   TYA
84:A9B1  16  16   AND #$001F
84:A9B4  16  16   CMP $04           ; Compare red.
84:A9B6  16  16   BEQ $84:A9B9
84:A9B8  16  16   DEC A             ; Subtract one if unequal.
84:A9B9  16  16   ORA $06
84:A9BB  16  16   STA $0300,X       ; Write the rebuilt word.
84:A9BE  16  16   INX
84:A9BF  16  16   INX
84:A9C0  16  16   CPX #$0200
84:A9C3  16  16   BCC $84:A97B      ; Repeat for 512 bytes.
84:A9C5  16  16   PLD               ; Restore D.
84:A9C6  16  16   SEP #$30
84:A9C8   8   8   LDA #$01
84:A9CA   8   8   STA $00A1         ; Publish. The count and final 30-visit handoff are in x1-boss-victory.
```

### 84:AA63

Primary scatter. x1-service-84a4ab covers the three draws and allocation. No device response is assumed on successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
84:AA63   8   8   LDA #$03
84:AA65   8   8   STA $0008         ; Clock mask three.
84:AA68   8   8   REP #$20
84:AA6A  16   8   LDA #$FFE1
84:AA6D  16   8   STA $0000         ; X base −31.
84:AA70  16   8   STA $0002         ; Y base −31.
84:AA73  16   8   LDA #$003F
84:AA76  16   8   STA $0004         ; X mask 63.
84:AA79  16   8   STA $0006         ; Y mask 63.
84:AA7C  16   8   SEP #$20
84:AA7E   8   8   JSL $84A4C6       ; Choose request, X and Y before trying the 31-slot pool.
84:AA82   8   8   LDA #$00          ; Low A reports incomplete.
84:AA84   8   8   RTL               ; Return directly to the caller.
```

### 84:AA85

Optional smoke. Admission precedes the random offsets.

```asm
; Source    M   X   Instruction       Interpretation
84:AA85   8   8   LDA $0B9C
84:AA88   8   8   AND #$03          ; Low two gameplay counter bits.
84:AA8A   8   8   BNE $84:AAD0      ; Return immediately on a nonzero residue.
84:AA8C   8   8   JSL $8282D3       ; Search for a free $20-byte record. M8/X16 on return.
```

### 84:AA90

The flag from the allocation determines whether the two offset draws are made. With just one available slot this smoke can leave the following scatter with no capacity.

```asm
; Source    M   X   Instruction       Interpretation
84:AA90   8  16   BNE $84:AAD0      ; Z clear skips all writes and both draws.
84:AA92   8  16   INC $0000,X       ; Activate.
84:AA95   8  16   LDA #$09
84:AA97   8  16   STA $000A,X       ; Kind nine.
84:AA9A   8  16   LDA #$80
84:AA9C   8  16   STA $000B,X       ; Parameter $80.
84:AA9F   8  16   LDA $11
84:AAA1   8  16   AND #$40
84:AAA3   8  16   STA $000C,X       ; Only bit 6 from the actor.
84:AAA6   8  16   REP #$20
84:AAA8  16  16   JSL $849086       ; Horizontal draw.
84:AAAC  16  16   AND #$001F
84:AAAF  16  16   LSR A             ; Bit zero goes to C. Magnitude 0..15 after shifting.
84:AAB0  16  16   BCC $84:AAB6
84:AAB2  16  16   EOR #$FFFF        ; Negate when the discarded bit was one.
84:AAB5  16  16   INC A
84:AAB6  16  16   CLC
84:AAB7  16  16   ADC $05
84:AAB9  16  16   STA $0005,X       ; Copy only integer X.
84:AABC  16  16   JSL $849086       ; Vertical draw.
84:AAC0  16  16   AND #$000F
84:AAC3  16  16   LSR A             ; Magnitude 0..7.
84:AAC4  16  16   BCC $84:AACA
84:AAC6  16  16   EOR #$FFFF
84:AAC9  16  16   INC A
84:AACA  16  16   CLC
84:AACB  16  16   ADC $08
84:AACD  16  16   STA $0008,X       ; Copy only integer Y.
84:AAD0  16  16   SEP #$30          ; All exits M8/X8.
84:AAD2   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-pool-f3cf-43.md`
- `docs/parity/native-code/x1/x1-boss-victory.md`
- `docs/parity/native-code/x1/x1-shared-84a041.md`
- `docs/parity/native-code/x1/x1-service-84a4ab.md`
- `tools/parity/native_notes/x1-shared-849f97.json`
- `docs/bosses/review/X1-LaunchOctopus.md`
- `docs/bosses/review/X1-StingChameleon.md`
- `XSharp/Engine/Entities/Enemies/Bosses/Boss.cs`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp/Engine/Entities/PlayerX1Victory.cs`
- `XSharp/Engine/Games/GameManager.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/RNG.cs`
- `XSharp.Tests/BossVictoryTests.cs`
- `tools/parity/test_x1_bank84_suffixes.py`

## Open questions

- Regression case. Run stage four with masked player HP zero and 31 occupied effects. The phase changes occur on visits 0, 60, 180, 182, 184, 186, 188, 190, 252, 373, 473 and 503. The synthetic 15-bit words return to their original values. Visit 503 sets $1F8E bit 6 and returns $80 while $1F23 stays zero and $1F49 remains one. Visit 504 returns zero.
- The effect clock is an explicit input, incremented by one per dispatch in that sweep. Give tick 133 an aligned clock and one free slot, origin (150,70), seed $1234. Smoke receives (155,64), then the scatter attempt uses (170,83), exhausting five draws and leaving seed $39EC. With no slot the three remaining draws leave $E9F6 and attempted position (132,93).
- Boss.cs uses the same 60-update freeze and effect-tick threshold of 443 for completion. AdvanceX1Explosions only tries smoke before 132 and cuts off all scatter after 312. If the clock on tick zero is odd, the native tests admit 15 later smoke opportunities. Initial phase three also admits scatter on 313. Free capacity and clock alignment still determine which differences affect actual RNG state.
- The managed fade uses separate controller levels. Compare per-component timing and the 64-word exclusion before assuming visual parity. GameManager.OnBossDefeated records a clear and invokes the victory path. Measure whether a dead player can enter that managed handoff. The native trace follows admitted CPU dispatches, without assuming the outer scheduler keeps a dead player's stage active.
- The surviving-player check stops before the unsupported bank $40 access in x1-shared-849f97. A successful scatter allocation stops before the bank $70 access. No device behavior, interrupt timing, display rendering or playback is simulated.

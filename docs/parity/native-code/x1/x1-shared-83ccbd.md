# X1 — Eight armor chips, descending subtypes and the retained bounce word

X1 USA v1.0, $83:CCBD at headerless file offset $01CCBD. The final breakup group tries eight small effect allocations in sequence. It repeats subtypes $11, $10, $0F, $0E twice. Those rows yield selectors $17 through $14. The producer copies the owner's +$11, keeps both fractional positions and leaves the old +$0C threshold intact. The common release routine also leaves it intact. A reused slot with a nonzero threshold below the new integer Y can therefore bounce on the first movement visit. The frequency of that condition in play is unknown.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$11 | 1 | Parent presentation flags copied unchanged at creation. | `83:CCD9` |
| Chip at $1928 + $20*n | +$00 | 2 | Status and first-update latch. Release clears both. | `83:CCC8`, `82:839A`, `83:F945`, `83:F949` |
| Chip at $1928 + $20*n | +$05 | 2 | Integer X. Retain the old fractional byte below it. | `83:CCEA` |
| Chip at $1928 + $20*n | +$08 | 2 | Integer Y, clamped on bounce without replacing its fractional byte. | `83:CCEF`, `83:F9BB`, `83:F9BF` |
| Chip at $1928 + $20*n | +$0A | 1 | Small effect ID $2B. | `83:CCCD` |
| Chip at $1928 + $20*n | +$0B | 1 | Subtype $0E + (countdown & 3) on creation. | `83:CCD6` |
| Chip at $1928 + $20*n | +$0C | 2 | Optional unsigned bounce threshold. Only the earlier groups initialize it in this burst. | `83:CC8A`, `83:F9B7`, `83:F9C1` |
| Chip at $1928 + $20*n | +$11 | 1 | Parent flags as copied before descriptor selection. | `83:CCDB` |
| Chip at $1928 + $20*n | +$1A | 2 | Signed horizontal speed. | `83:CCFE` |
| Chip at $1928 + $20*n | +$1C | 2 | Upward velocity before any one-shot reflection. | `83:CD0C`, `83:F9C3`, `83:F9CA` |
| Chip at $1928 + $20*n | +$1E | 2 | Gravity $30 and horizontal acceleration zero. | `83:CCDE`, `83:CCE3` |
| Low WRAM | $0BA6 | 2 | Seed advanced exactly twice per successful allocation. No draw on failure. | `84:9089`, `84:9094`, `84:909B` |
| DBR $86 | $CF61 | 8 | Signed VX words in subpixels, 704, 512, -352, -544. | `83:CCFB` |
| DBR $86 | $CF69 | 8 | Upward VY words, 768, 1216, 896, 960. | `83:CD09` |
| DBR $86 | $E05D | 16 | Four $2B rows starting at subtype $0E. Selector is column two counting from zero. | `83:F9AE` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `83:CAC4` | `BD CC` | `83` | `83:CCBD` | `83:CAC3` | Soldier chips. |
| `83:8880` | `BD CC` | `83` | `83:CCBD` | `83:887F` | Vehicle chips. |
| `83:CCC3` | `D3 82 82` | encoded | `82:82D3` | `83:CCC2` | Find a vacant effect slot. |
| `83:CCF4` | `86 90 84` | encoded | `84:9086` | `83:CCF3` | VX draw. |
| `83:CD02` | `86 90 84` | encoded | `84:9086` | `83:CD01` | VY draw. |
| `83:F9B2` | `07 8F 84` | encoded | `84:8F07` | `83:F9B1` | Animation selector. |
| `83:F9D1` | `6E 80 82` | encoded | `82:806E` | `83:F9D0` | Culling boundary. |
| `83:F9D7` | `98 83 82` | encoded | `82:8398` | `83:F9D6` | Generic release. |
| `83:F9DB` | `74 81 82` | encoded | `82:8174` | `83:F9DA` | Motion. |
| `83:F9DF` | `EA 8E 84` | encoded | `84:8EEA` | `83:F9DE` | Animation. |
| `83:CCFC` | `61 CF` | `86` | `86:CF61` | `83:CCFB` | Chip VX words. |
| `83:CD0A` | `69 CF` | `86` | `86:CF69` | `83:CD09` | Chip VY words. |
| `83:F9AF` | `27 E0` | `86` | `86:E027` | `83:F9AE` | Descriptor selector column before indexing. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 83:CABD

Armored defeat with D on the soldier, DBR $86, M8/X8.

```asm
; Source    M   X   Instruction       Interpretation
83:CABD   8   8   JSR $CC52         ; First allocate up to ten fragments and issue the positional command.
83:CAC0   8   8   JSR $CC46         ; Run the two halves next.
83:CAC3   8   8   JSR $CCBD         ; Try chips regardless of the two preceding return flags.
83:CAC6   8   8   RTL               ; No caller test of the returned registers.
```

### 83:887C

Fixed vehicle D = $0E18.

```asm
; Source    M   X   Instruction       Interpretation
83:887C   8   8   JSR $CC52         ; Ten-fragment group.
83:887F   8   8   JMP $CCBD         ; Tail-call chips. This path bypasses the halves.
```

### 83:CCBD

M8/X8 on both calls. D stays on the owner. Incoming A, index values and arithmetic flags are ignored.

```asm
; Source    M   X   Instruction       Interpretation
83:CCBD   8   8   REP #$10          ; Switch both indices to words.
83:CCBF   8  16   LDY #$0007        ; Countdown seven through zero.
83:CCC2   8  16   JSL $8282D3       ; First free word at $1928 + $20*n for n = 0..30. Search again from the start for each chip.
83:CCC6   8  16   BNE $83:CD15      ; Allocation failure returns immediately. No subtype, speed or RNG updates for this or later iterations.
83:CCC8   8  16   INC $0000,X       ; Claim the slot by incrementing only its status byte.
83:CCCB   8  16   LDA #$2B
83:CCCD   8  16   STA $000A,X       ; Choose effect $2B.
83:CCD0   8  16   TYA               ; Use the low byte of Y.
83:CCD1   8  16   AND #$03
83:CCD3   8  16   CLC
83:CCD4   8  16   ADC #$0E          ; With fresh C, add $0E to Y & 3. The result is always in $0E..$11. C and V clear.
83:CCD6   8  16   STA $000B,X       ; Store the descriptor subtype. Slot order within each set of four is descending.
83:CCD9   8  16   LDA $11
83:CCDB   8  16   STA $0011,X       ; Copy owner flags directly. This path has no OR with +$33 or $30.
83:CCDE   8  16   STZ $001F,X       ; Zero horizontal acceleration.
83:CCE1   8  16   LDA #$30
83:CCE3   8  16   STA $001E,X       ; Gravity 48.
83:CCE6   8  16   REP #$20
83:CCE8  16  16   LDA $05
83:CCEA  16  16   STA $0005,X       ; Copy integer X without initializing fraction +$04 or threshold +$0C.
83:CCED  16  16   LDA $08
83:CCEF  16  16   STA $0008,X       ; Copy integer Y without initializing fraction +$07.
83:CCF2  16  16   PHY               ; Preserve the loop counter while using Y for signed word lookups.
83:CCF3  16  16   JSL $849086       ; First random draw after allocation.
83:CCF7  16  16   AND #$0006
83:CCFA  16  16   TAY
83:CCFB  16  16   LDA $CF61,Y       ; Signed VX at DBR:$CF61 plus even byte offset 0..6.
83:CCFE  16  16   STA $001A,X
83:CD01  16  16   JSL $849086       ; Second independent draw. Both RNG calls preserve the caller's status.
83:CD05  16  16   AND #$0006
83:CD08  16  16   TAY
83:CD09  16  16   LDA $CF69,Y       ; Positive upward VY at DBR:$CF69 plus even byte offset 0..6.
83:CD0C  16  16   STA $001C,X
83:CD0F  16  16   PLY               ; Restore the counter.
83:CD10  16  16   SEP #$20
83:CD12   8  16   DEY
83:CD13   8  16   BPL $83:CCC2      ; Y = $FFFF exits the completed loop with N set, C, V and Z clear.
83:CD15   8  16   SEP #$10          ; Return with byte indices, D and DBR preserved. Full success leaves X low from the last slot, Y = $FF and B:A = its VY.
83:CD17   8   8   RTS               ; Early exit leaves X = $08, Y = number still wanted minus one, A low = 1, C set and N/Z/V clear.
```

### 84:9086

Shared RNG as called with word A and Y. Arithmetic here assumes binary mode.

```asm
; Source    M   X   Instruction       Interpretation
84:9086  16  16   PHP               ; Preserve all flags including the accumulator width.
84:9087  16  16   REP #$20
84:9089  16  16   LDA $0BA6
84:908C  16  16   ASL A
84:908D  16  16   CLC
84:908E  16  16   ADC $0BA6         ; Compute three times the seed modulo 65536. The double's carry was explicitly discarded.
84:9091  16  16   XBA               ; Move the product high byte to A low.
84:9092  16  16   SEP #$20
84:9094   8  16   STA $0BA7         ; Write that byte as the new seed high.
84:9097   8  16   CLC
84:9098   8  16   ADC $0BA6         ; Add the old low byte modulo 256 with fresh carry.
84:909B   8  16   STA $0BA6         ; The new low byte supplies the velocity index bits.
84:909E   8  16   PLP               ; Restore P. B still contains the product low byte.
```

### 84:909F

RNG return.

```asm
; Source    M   X   Instruction       Interpretation
84:909F  16  16   RTL               ; Word mask $0006 at the caller discards hidden B.
```

### 82:8398

Generic small-effect release. A released slot can pass the next allocation test.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Clear status and initialization latch.
82:839C  16   8   STZ $02           ; Clear two phase bytes.
82:839E  16   8   STZ $0E           ; Clear activity and marker, leaving +$04, +$07 and +$0C untouched.
82:83A0  16   8   SEP #$20
82:83A2   8   8   RTL
```

### 83:CC88

Compare the two earlier fragment groups.

```asm
; Source    M   X   Instruction       Interpretation
83:CC88   8  16   REP #$20
83:CC8A  16  16   STZ $000C,X       ; Both the ten-piece and two-piece paths explicitly disable bounce here.
```

### 83:F945

Shared $2B controller, now with D on the child. See x1-shared-84b791 for the complete setup and live update.

```asm
; Source    M   X   Instruction       Interpretation
83:F945   8   8   LDA $01
83:F947   8   8   BNE $83:F9B5      ; After the first visit enter the threshold check.
83:F949   8   8   INC $01           ; The first visit instead initializes the descriptor and leaves +$0C alone.
```

### 83:F9AE

Descriptor lookup ends without integration.

```asm
; Source    M   X   Instruction       Interpretation
83:F9AE   8  16   LDA $E027,Y       ; Y is four times the masked subtype. Selectors $17,$16,$15,$14 repeat.
83:F9B1   8  16   JML $848F07       ; The low-subtype path keeps the producer's velocity pair.
```

### 83:F9B5

Threshold check before culling or movement.

```asm
; Source    M   X   Instruction       Interpretation
83:F9B5   8   8   REP #$20
83:F9B7  16   8   LDA $0C
83:F9B9  16   8   BEQ $83:F9CC      ; Zero disables bounce.
83:F9BB  16   8   CMP $08
83:F9BD  16   8   BCS $83:F9CC      ; Unsigned threshold >= current integer Y defers it. Equality keeps the threshold.
83:F9BF  16   8   STA $08           ; Clamp only the integer Y bytes.
83:F9C1  16   8   STZ $0C           ; Clear the word so this can fire only once unless another writer intervenes.
83:F9C3  16   8   LDA $1C
83:F9C5  16   8   EOR #$FFFF
83:F9C8  16   8   INC A
83:F9C9  16   8   LSR A             ; Logical right shift of negated VY. For positive VY this differs from signed division.
83:F9CA  16   8   STA $1C           ; Store the unsigned half before the gravity update.
83:F9CC  16   8   SEP #$20
83:F9CE   8   8   INC $10           ; Increment the presentation counter.
83:F9D0   8   8   JSL $82806E
83:F9D4   8   8   BCC $83:F9DA      ; Carry clear continues to integration.
83:F9D6   8   8   JML $828398       ; Out-of-bounds releases through the same partial clear.
```

### 83:F9DA

Surviving chip.

```asm
; Source    M   X   Instruction       Interpretation
83:F9DA   8   8   JSL $828174       ; Subtract $30 from upward speed and integrate both axes.
83:F9DE   8   8   JSL $848EEA       ; Advance animation before the alternating visibility test.
```

## Sources

- `docs/parity/native-code/x1/x1-actor-armor-soldier.md`
- `docs/parity/native-code/x1/x1-ride-armor.md`
- `docs/parity/native-code/x1/x1-shared-84b791.md`
- `docs/parity/native-code/x1/x1-actor-64.md`
- `docs/parity/native-code/x1/x1-actor-62.md`
- `XSharp.Objects.X1/Assets/Objects/RideArmor.control.json`
- `XSharp.Objects.X1/NativeRideArmorData.cs`
- `XSharp.Enemies.X1/Enemies/Functional/ArmorSoldier.cs`
- `XSharp.Enemies.X1/Enemies/Functional/ArmorSoldierDebris.cs`
- `XSharp.Tests/ArmorSoldierCombatRegressionTests.cs`
- `tools/parity/test_x1_shared_queue.py`

## Open questions

- Regression case. Seed $1234 and eight vacancies yield a first chip with VX 512 and VY 896. Reuse a released slot at threshold 99 with new Y 100. The next live threshold pass clamps Y to 99, clears the word and computes $7E40 before gravity. Equality or zero bypasses that change.
- NativeRideArmorData and ArmorSoldier.SpawnDestructionDebris agree on the indexed speed tables, two draws per emitted piece and selector order. ArmorSoldierDebris initializes at whole coordinates and applies gravity. Its reviewed update has no retained-slot threshold check. Global capacity and slot parity also require separate comparisons.
- The release, allocation and branch can be reproduced with synthetic WRAM. Establish which former owners leave a nonzero threshold, the actual allocation order and any intervening pool clear in X1 play. No equivalent sequence was established in X2 or X3.

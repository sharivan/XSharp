# X3 — Slope bases resample an upper cell and can recurse through several rows

$04:C7FF (headerless file offset $0247FF). Both base codes $39 and $3A first move Y by extra reach minus sixteen and resample the material. Center probes repeat the regular floor dispatch with a forced local depth of $80. Corner probes restore Y without recursion. The corner ice gate comes from the upper material, direction from the original base. Real X3 stages contain stacks up to three bases deep. Enter through $04:C537 in binary M8 X16 with DBR=$06, D=0, the actor index saved in $2C and the doubled low six material bits in X. The player late terrain pass sets $1F2E to $80. The handler returns byte A with Z set for a miss or clear for support. The caller publishes bit two after the return. The tests use the X3 USA image and separate forced material inputs from ordinary foregrounds.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Scratch | $08 | 1 | Center marker in bit seven and extra probe depth in the lower bits. | `04:C7FF`, `04:C82C`, `04:C8A6` |
| Scratch | $0E | 1 | One-based vertical sample. Center recursion supplies $80 before each redispatch. | `04:C894`, `04:C89E` |
| Scratch | $18 | 1 | Upper material after the resample. Bit seven enables ice in the corner path. | `04:C820`, `04:C848` |
| Scratch | $1A | 1 | Original material before the resample. A deeper recursive probe overwrites it. | `04:C819`, `04:C851`, `04:C87D` |
| Scratch | $28 | 2 | Doubled low six upper material bits, indexing the regular floor table. | `04:C82A`, `04:C535` |
| Actor | +$08 | 2 | Integer Y under a temporary one-row displacement. Only the corner path explicitly undoes it. | `04:C813`, `04:C844`, `04:C8B1` |
| Actor | +$2E | 1 | Replaced with the upper material at each level. | `04:C81E` |
| Actor | +$A7 | 2 | Corner drift adjustment of ±64 on an icy upper sample. | `04:C85B`, `04:C86A`, `04:C877` |
| Actor | +$B4 | 2 | Flat drift cleared on an icy corner update, subject to the subsequent optional belt handler. | `04:C879` |
| Actor | +$2B | 1 | Contact bits. The caller publishes bit two after a successful return. | `04:C51F`, `04:C542` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:C5C5` | `FF C7` | `04` | `04:C7FF` | `04:C537` | $39. Leftward base effects. |
| `04:C5C7` | `FF C7` | `04` | `04:C7FF` | `04:C537` | $3A. Rightward base effects. |
| `04:C81C` | `62 BE` | `04` | `04:BE62` | `04:C81B` | Read the upper map word and its raw material. |
| `04:C88A` | `2A C9` | `04` | `04:C92A` | `04:C889` | Flat rightward belt. |
| `04:C88D` | `38 C9` | `04` | `04:C938` | `04:C88C` | Flat leftward belt. |
| `04:C890` | `9C C8` | `04` | `04:C89C` | `04:C88F` | Resolve the base without a belt. |
| `04:C897` | `19 C5` | `04` | `04:C519` | `04:C896` | Re-enter the common floor handler using the already decoded upper material. |
| `04:C545` | `7C C9` | `04` | `04:C97C` | `04:C544` | Clear the pair of player bytes under the negative context byte. |
| `04:C548` | `41 C2` | `04` | `04:C241` | `04:C547` | Restore coordinates if the scratch override is nonzero. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:C535

Resolve the original floor call.

```asm
; Source    M   X   Instruction       Interpretation
04:C535   8  16   LDX $28           ; Load a word index, even and at most $007E.
04:C537   8  16   JSR ($C553,X)     ; Program-bank table. High material bits survive at $18.
04:C53A   8  16   BEQ $04:C54D      ; Zero skips the support write.
```

### 04:C7FF

Move the sample up one cell and choose center or corner.

```asm
; Source    M   X   Instruction       Interpretation
04:C7FF   8  16   LDA $08
04:C801   8  16   AND #$7F          ; Strip the center marker and zero-extend the reach.
04:C803   8  16   STA $00
04:C805   8  16   STZ $01
04:C807   8  16   REP #$21          ; Word A, C clear.
04:C809  16  16   LDX $2C           ; Restore the actor address from $2C.
04:C80B  16  16   LDA $08,X
04:C80D  16  16   ADC $00
04:C80F  16  16   SEC
04:C810  16  16   SBC #$0010
04:C813  16  16   STA $08,X         ; Y becomes original Y + reach − 16. The nominal foot offset remains unchanged.
04:C815  16  16   SEP #$20
04:C817   8  16   LDA $18
04:C819   8  16   STA $1A           ; Retain the raw lower material for direction and belt flags.
04:C81B   8  16   JSR $BE62         ; Use the displaced Y with the original foot offset to sample one tile above. Refresh local coordinates and aligned tile top.
04:C81E   8  16   STA $2E,X         ; The upper material replaces the lower one in the actor.
04:C820   8  16   STA $18
04:C822   8  16   AND #$3F          ; Select by its low six bits.
04:C824   8  16   ASL A
04:C825   8  16   XBA               ; Clear hidden B through the load between two swaps.
04:C826   8  16   LDA #$00
04:C828   8  16   XBA
04:C829   8  16   TAY
04:C82A   8  16   STY $28           ; Save the new word offset even when the corner path will not redispatch.
04:C82C   8  16   LDA $08
04:C82E   8  16   BMI $04:C892      ; The first probe has bit seven set.
04:C830   8  16   LDA $08
04:C832   8  16   AND #$7F
04:C834   8  16   STA $00
04:C836   8  16   STZ $01
04:C838   8  16   REP #$21          ; Unmarked corner. Restore the old integer Y before applying the ordinary snap.
04:C83A  16  16   LDX $2C
04:C83C  16  16   LDA $08,X
04:C83E  16  16   ADC #$0010
04:C841  16  16   SEC
04:C842  16  16   SBC $00
04:C844  16  16   STA $08,X
04:C846  16  16   SEP #$20
04:C848   8  16   BIT $18           ; Byte BIT reads N from the upper material.
04:C84A   8  16   BPL $04:C87D
04:C84C   8  16   LDA $1F2E
04:C84F   8  16   BEQ $04:C87D      ; Skip drift if player-specific processing is disabled.
04:C851   8  16   LDA $1A           ; Direction uses the saved lower material regardless of its ice bit.
04:C853   8  16   AND #$3F
04:C855   8  16   CMP #$3A
04:C857   8  16   REP #$21          ; Word accumulator and clear carry without losing the equality test.
04:C859  16  16   BNE $04:C86A
04:C85B  16  16   LDA $A7,X
04:C85D  16  16   ADC #$0040        ; Base $3A adds 64, limited above at 1024 in the ordinary range.
04:C860  16  16   CMP #$0400
04:C863  16  16   BMI $04:C877
04:C865  16  16   LDA #$0400
04:C868  16  16   BRA $04:C877      ; Commit the result and clear the flat term.
```

### 04:C86A

Leftward ice and belt selection.

```asm
; Source    M   X   Instruction       Interpretation
04:C86A  16  16   LDA $A7,X
04:C86C  16  16   ADC #$FFC0        ; Base $39 adds minus 64 with the matching lower bound.
04:C86F  16  16   CMP #$FC00
04:C872  16  16   BPL $04:C877
04:C874  16  16   LDA #$FC00
04:C877  16  16   STA $A7,X         ; Commit only for an icy upper cell with player effects enabled.
04:C879  16  16   STZ $B4,X         ; Clear flat drift before any belt processing.
04:C87B  16  16   SEP #$20
04:C87D   8  16   BIT $1A           ; V is bit six of the original lower cell. This branch does not use the upper belt bit.
04:C87F   8  16   BVC $04:C88F
04:C881   8  16   LDA $1A
04:C883   8  16   AND #$3F
04:C885   8  16   CMP #$3A
04:C887   8  16   BNE $04:C88C
04:C889   8  16   JMP $C92A         ; For $3A with bit six, the ordinary flat handler can move the slope term back into flat drift before shifting X.
```

### 04:C88C

Optional negative belt.

```asm
; Source    M   X   Instruction       Interpretation
04:C88C   8  16   JMP $C938         ; Base $39 with bit six selects a half-pixel leftward belt.
```

### 04:C88F

Ordinary corner.

```asm
; Source    M   X   Instruction       Interpretation
04:C88F   8  16   JMP $C89C         ; No belt. Keep the two drift terms as set by the corner path.
```

### 04:C892

Marked first probe.

```asm
; Source    M   X   Instruction       Interpretation
04:C892   8  16   LDA #$80          ; Replace the real depth with 128. Every ordinary slope height passes.
04:C894   8  16   STA $0E
04:C896   8  16   JSR $C519         ; Use the updated $28 but the same $2C. A second base recursively repeats this path with no explicit depth check.
04:C899   8  16   LDA #$01          ; Force success even if the inner handler returned zero. The outer caller will publish support.
04:C89B   8  16   RTS
```

### 04:C89C

Corner support using the upper sample.

```asm
; Source    M   X   Instruction       Interpretation
04:C89C   8  16   LDX $2C
04:C89E   8  16   LDA $0E           ; Upper local Y equals the original local Y one tile lower.
04:C8A0   8  16   STA $00
04:C8A2   8  16   STZ $01
04:C8A4   8  16   REP #$21
04:C8A6  16  16   LDA $08           ; Recover reach even if the marker was present.
04:C8A8  16  16   AND #$007F
04:C8AB  16  16   CLC
04:C8AC  16  16   ADC $08,X
04:C8AE  16  16   SEC
04:C8AF  16  16   SBC $00           ; Subtract one-based local Y after adding reach. This snaps to the top of the base row in ordinary coordinates.
04:C8B1  16  16   STA $08,X
04:C8B3  16  16   SEP #$20
04:C8B5   8  16   STZ $2F,X         ; Clear the zero-reach override.
04:C8B7   8  16   LDA #$01          ; Return A one and Z clear.
04:C8B9   8  16   RTS
```

### 04:C519

Shared redispatch restored from the material search.

```asm
; Source    M   X   Instruction       Interpretation
04:C519   8  16   LDX $2C           ; Restore X from the actor saved by the original dispatcher.
04:C51B   8  16   LDA #$FB
04:C51D   8  16   AND $2B,X
04:C51F   8  16   STA $2B,X         ; Clear floor support before asking the upper handler.
04:C521   8  16   STZ $01
04:C523   8  16   STZ $03
04:C525   8  16   LDA $2A,X
04:C527   8  16   STA $02
04:C529   8  16   BPL $04:C52D
04:C52B   8  16   DEC $03           ; Extend a negative nominal offset to a word.
04:C52D   8  16   LDY $05,X
04:C52F   8  16   STY $10
04:C531   8  16   LDY $08,X
04:C533   8  16   STY $12           ; Save the displaced integer Y for the common exit.
```

### 04:C53C

Publish support at each successful level.

```asm
; Source    M   X   Instruction       Interpretation
04:C53C   8  16   LDX $2C
04:C53E   8  16   LDA #$04
04:C540   8  16   ORA $2B,X
04:C542   8  16   STA $2B,X         ; Bit two can be set repeatedly as the calls unwind.
04:C544   8  16   JSR $C97C         ; Clear the designated player state pair if the context is negative.
04:C547   8  16   JSR $C241         ; The separate $14 override can restore saved coordinates. These probes use it clear.
04:C54A   8  16   LDA #$01
04:C54C   8  16   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-terrain-motion.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-service-04c0f7.md`
- `docs/parity/native-code/x3/x3-shared-04c469.md`
- `docs/parity/native-code/x3/x3-shared-3cb069.md`
- `docs/parity/native-materials/x3.md`
- `docs/parity/native-code/x1/x1-terrain-slopes.md`
- `docs/parity/native-code/x2/x2-terrain-slopes.md`
- `XSharpShared/Engine/Collision/SnesSlopeSurface.cs`
- `XSharpShared/Engine/Collision/CollisionData.cs`
- `XSharp/Engine/Entities/PlayerTerrainMotion.cs`
- `XSharp/Engine/Entities/PlayerSlopeContact.cs`
- `XSharp.Tests/PlayerTerrainMotionTests.cs`

## Open questions

- Regression. test_x3_slope_motion.py walks the fourteen original stage foregrounds in directory order, before gameplay map changes and excluding alternate directory rows. Among 427 placed bases, 410 have one level, 15 have two and two have three. The first non-base above the chain is a ramp in 401 cases and a flat $3B or $BB in 26. These counts include buried cells. They do not establish ordinary access to every base.
- The scheduled stage 2 ice cases in ice_slope_runs encounter center bases on both sides before the flat seam. Separate probes force precise penetration of deeper cells. At (3272,1552) the material sequence is $B9,$B9,$85 and Y resolves to 1517. At stage 3 (3112,2448) three $39 entries lead to $01 and Y=2395. The corner controls stop after a single upper lookup.
- Forced center contact under a flat cell passes the same synthetic depth to the flat handler. At stage 2 (824,688), $BA then $BB returns integer Y=534 from supplied Y=666. At stage 3 (3560,2176), $39,$39,$3B returns 2012 from 2154. These are forced starting overlaps. No normal trajectory into the buried flat cases is established.
- A separate two-cell WRAM fixture confirms the upper ice gate independently of the lower direction and belt bits. With lower $BA and an empty upper cell the inner call returns zero but the outer path sets floor support. The artificial belt and empty-upper combinations are separate from the counted stage layouts.
- XSharp. PlayerSlopeContact.TrySampleSlope follows one base upward and requires an eligible height and correction range. It cannot represent repeated redispatch or an unconditional success after an empty inner return through that branch alone. Preserve the distinction between single-base gameplay motions and forced buried starts when comparing behavior.

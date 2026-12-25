# X2 — Solid actor push, floor squeeze and platform carry

Static X2 USA code in ROM bank $08. With DP at the solid actor, $CC7F tests the player against that actor, not against the terrain map. Inclusive overlap from $D865 supplies the displacements. Vertical depth of at least eight pixels selects a horizontal push, even when the horizontal depth is just one. Shallower contact selects vertical correction, with different rounding above and below. Only the lower-player branch can request floor squeeze damage. $CD2E is a separate caller-controlled addition of the platform integer delta. No velocity or fractional coordinate store is part of either movement calculation. The decoded callers use byte A and indexes. PHP and PLP preserve caller status, with explicit width changes inside both helpers. Arithmetic assumes binary mode and absolute low RAM mirrors.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor DP | +$20 | 2 | Little-endian collision descriptor address. The overlap helper reads the actor and player words in their respective +$20 fields, rejects null values and uses the active data bank for the descriptor bytes. | `08:CC98` |
| Actor DP | +$2C | 1 | Bit 7 inhibits the optional floor squeeze damage. Bit 0 records support and can authorize carry. $CCE7 performs a word TSB with mask $0001, preserving all other bits. | `08:CCE7`, `08:CD00` |
| Actor DP | +$05 | 2 | Current integer X in pixels. The carry helper excludes the fraction at +$04. | `08:CD31` |
| Actor DP | +$08 | 2 | Current integer Y in pixels, positive downward. The carry helper excludes +$07. | `08:CD3D` |
| Actor DP | +$22 | 2 | Saved integer actor X used as the subtrahend in the carry delta. | `08:CD34` |
| Actor DP | +$24 | 2 | Saved integer actor Y used as the subtrahend in the carry delta. | `08:CD40` |
| WRAM scratch | $0000 | 2 | Signed inclusive X overlap from $D865. Negative selects decreasing X, including equal centers. The damage helper later reuses only the low byte for the effective request. | `08:CCC3`, `08:DBFE`, `08:DA15`, `08:DA24`, `08:DC11` |
| WRAM scratch | $0002 | 2 | Signed inclusive Y overlap. A negative word selects support. Nonnegative selects the downward branch. | `08:CCDF` |
| WRAM scratch | $0004 | 2 | Unsigned horizontal depth in pixels, equal to the sum of X radii minus absolute center separation plus one on a successful test. | `08:CCB7` |
| WRAM scratch | $0006 | 2 | Unsigned vertical depth computed inclusively. Values 1..7 use Y. Values from 8 select X. | `08:CCAC`, `08:CCEC`, `08:CD16` |
| WRAM scratch | $0008 | 2 | Current minus previous player integer X modulo 65536, stored before correction. | `08:CCA9` |
| WRAM | $0CD8 | 1 | Bit 6 blocks the displacement helper before rectangle processing. | `08:CC84` |
| Player $09D8 | +$64 | 1 | A nonzero gate byte at $0A3C suppresses correction. | `08:CC89` |
| Player $09D8 | +$05 | 2 | Integer portion of the 24-bit fixed-point player X at $09DC..$09DE. Stored as a word at $09DD. | `08:CCA2`, `08:CCD3`, `08:CD3A` |
| Player $09D8 | +$08 | 2 | Integer portion of the 24-bit fixed-point player Y at $09DF..$09E1. Stored as a word at $09E0. | `08:CD22`, `08:CD25`, `08:CD46` |
| Player $09D8 | +$22 | 2 | Previous integer X at $09FA. Used only to prepare the pre-correction delta here. | `08:CCA6` |
| Player $09D8 | +$26 | 1 | Requested damage at $09FE. This path writes $7F before invoking the shared handler. | `08:CD0D`, `08:DBF9` |
| Player $09D8 | +$27 | 1 | Raw HP/status at $09FF. Admission checks the low seven bits. Both final damage paths set the high bit. | `08:CC8E`, `08:DC0B`, `08:DC14`, `08:DC1B`, `08:DC2A`, `08:DC31` |
| Player $09D8 | +$2B | 1 | Resolved terrain flags at $0A03. Bit $04 means floor support and is required for the squeeze request. | `08:CD04`, `08:CD07` |
| Player $09D8 | +$2C | 2 | Actor-contact accumulator at $0A04. A word TSB adds $01 for leftward separation, $02 for rightward, $04 for support or $08 for downward separation. The high byte is preserved. | `08:CCD7`, `08:CD29` |
| WRAM | $1FD0 | 1 | Bit $04 enables damage reduction for a nonzero request. | `08:DC01`, `08:DC04` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:CC99` | `65 D8 08` | encoded | `08:D865` | `08:CC98` | Long call to the inclusive overlap routine with X=$09D8 and actor DP. |
| `08:CD11` | `E4 DB 08` | encoded | `08:DBE4` | `08:CD10` | Long call for the optional damage request. |
| `08:DC09` | `15 DA` | `08` | `08:DA15` | `08:DC08` | Near call in program bank $08. A nonzero scratch amount is the input. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:CC7F

Gate a player-versus-actor overlap test.

```asm
; Source    M   X   Instruction       Interpretation
08:CC7F   8   8   PHP               ; Save the processor flags including widths. The Crystal Hunter call at $01:8F8E and Crystal Snail shell call at $02:DC8B both use byte A and indexes, with +$2C initialized to $80.
08:CC80   8   8   SEP #$20          ; Set byte A before BIT and the player status checks.
08:CC82   8   8   REP #$10          ; Use word indexes for the player base and signed overlap tests.
08:CC84   8  16   BIT $0CD8
08:CC87   8  16   BVS $08:CC9E      ; BIT maps bit 6 of $0CD8 to V. Set means exit.
08:CC89   8  16   LDA $0A3C
08:CC8C   8  16   BNE $08:CC9E      ; A nonzero player +$64 blocks the test.
08:CC8E   8  16   LDA $09FF
08:CC91   8  16   AND #$7F
08:CC93   8  16   BEQ $08:CC9E      ; An empty low seven-bit HP field also exits. Bit 7 alone is insufficient.
08:CC95   8  16   LDX #$09D8        ; X addresses the player. DP still addresses the other actor.
08:CC98   8  16   JSL $08D865       ; $D865 checks both +$20 pointers and calculates inclusive rectangle depths. Its successful epilogue at $D958 returns M8/X16 and restores DP.
08:CC9C   8  16   BCS $08:CCA0      ; Carry set admits correction. A missing rectangle or separation leaves carry clear.
08:CC9E   8  16   PLP               ; Restore caller P on every rejected path.
```

### 08:CC9F

Return on rejection.

```asm
; Source    M   X   Instruction       Interpretation
08:CC9F   8   8   RTL               ; The caller receives its original status, not the overlap carry.
```

### 08:CCA0

Use vertical depth to select the axis, then cap horizontal separation.

```asm
; Source    M   X   Instruction       Interpretation
08:CCA0   8  16   REP #$20          ; Widen A. X and Y are still word-sized.
08:CCA2  16  16   LDA $09DD
08:CCA5  16  16   SEC
08:CCA6  16  16   SBC $09FA         ; Subtract the previous integer X from the current integer X.
08:CCA9  16  16   STA $0008         ; Save this pre-correction delta. The axis decision does not read it.
08:CCAC  16  16   LDA $0006         ; Read inclusive vertical overlap in pixels.
08:CCAF  16  16   CMP #$0008
08:CCB2  16  16   BCC $08:CCDC      ; Depth below eight enters vertical handling. Equality stays on the horizontal path.
08:CCB4  16  16   LDX #$0002        ; Start with player contact mask $0002 for a nonnegative signed X depth.
08:CCB7  16  16   LDA $0004         ; Take horizontal magnitude independently of the chosen axis.
08:CCBA  16  16   CMP #$0008
08:CCBD  16  16   BCC $08:CCC2      ; Values below eight already fit the cap.
08:CCBF  16  16   LDA #$0007        ; Saturate the magnitude to seven.
08:CCC2  16  16   DEC A             ; Subtract one after saturation. A one-pixel inclusive overlap has zero displacement.
08:CCC3  16  16   LDY $0000         ; Read the signed X overlap word. $D865 makes it negative when the player center is at or left of the actor center.
08:CCC6  16  16   BPL $08:CCCF      ; Nonnegative applies the amount toward increasing X.
08:CCC8  16  16   LDX #$0001        ; Negative changes the mask to $0001.
08:CCCB  16  16   EOR #$FFFF        ; Complement and increment to negate the capped displacement.
08:CCCE  16  16   INC A
08:CCCF  16  16   CLC
08:CCD0  16  16   ADC $09DD         ; Add the signed correction with 16-bit wrap.
08:CCD3  16  16   STA $09DD         ; Store only the integer part, leaving $09DC untouched.
08:CCD6  16  16   TXA
08:CCD7  16  16   TSB $0A04         ; OR the mask into the player contact word, even when displacement was zero.
08:CCDA  16  16   BRA $08:CD2C      ; Skip all vertical handling and restore status.
```

### 08:CCDC

Handle an inclusive vertical depth from one through seven.

```asm
; Source    M   X   Instruction       Interpretation
08:CCDC  16  16   LDX #$0008        ; Default to mask $0008 when the player is below.
08:CCDF  16  16   LDY $0002         ; The signed Y depth is negative when the player center is at or above the actor center.
08:CCE2  16  16   BPL $08:CCFE      ; A nonnegative value selects the downward and optional damage path.
08:CCE4  16  16   LDA #$0001
08:CCE7  16  16   TSB $2C           ; Set bit 0 in the actor word at +$2C. This records support without altering the upper byte.
08:CCE9  16  16   LDX #$0004        ; Use player mask $0004 for the supporting surface.
08:CCEC  16  16   LDA $0006         ; Read raw depth again.
08:CCEF  16  16   CMP #$0004
08:CCF2  16  16   BCC $08:CCF7      ; Depths one to three pass through unchanged.
08:CCF4  16  16   LDA #$0003        ; Clamp larger depths to three.
08:CCF7  16  16   DEC A             ; Subtract one before negating. Upward corrections are 0, -1 or -2 pixels.
08:CCF8  16  16   EOR #$FFFF
08:CCFB  16  16   INC A
08:CCFC  16  16   BRA $08:CD21      ; Share the final integer Y addition and contact write.
```

### 08:CCFE

Check the actor opt-out and the player's resolved floor bit before pushing down.

```asm
; Source    M   X   Instruction       Interpretation
08:CCFE  16  16   SEP #$20          ; Read actor and player flags as bytes. The mask remains in 16-bit X.
08:CD00   8  16   LDA $2C
08:CD02   8  16   BMI $08:CD14      ; A negative +$2C suppresses only the damage request. Correction still occurs.
08:CD04   8  16   LDA $0A03         ; Read the resolved terrain byte at player +$2B, separate from the accumulated actor masks.
08:CD07   8  16   BIT #$04
08:CD09   8  16   BEQ $08:CD14      ; Without floor bit $04 skip the damage path.
08:CD0B   8  16   LDA #$7F
08:CD0D   8  16   STA $09FE         ; Set the requested damage byte to $7F.
08:CD10   8  16   JSL $08DBE4       ; Apply the request. $DBE4 restores M8/X16 here. The live mask $0008 survives narrowing X because its high byte was already zero.
```

### 08:CD14

Cap downward movement and publish either vertical correction.

```asm
; Source    M   X   Instruction       Interpretation
08:CD14   8  16   REP #$20          ; Return to word arithmetic.
08:CD16  16  16   LDA $0006         ; Read the original Y depth. The damage helper uses $0000, leaving $0006 intact.
08:CD19  16  16   CMP #$0004
08:CD1C  16  16   BCC $08:CD21      ; Keep one to three pixels without subtracting one on this path.
08:CD1E  16  16   LDA #$0003        ; Limit downward movement to three pixels.
08:CD21  16  16   CLC               ; The negative path joins with a signed value already in A.
08:CD22  16  16   ADC $09E0
08:CD25  16  16   STA $09E0         ; Update only the integer player Y word. Increasing Y points down.
08:CD28  16  16   TXA
08:CD29  16  16   TSB $0A04         ; OR mask $0004 or $0008 into the player contact word.
08:CD2C  16  16   PLP               ; Both axes restore the caller's processor flags.
```

### 08:CD2D

Return after an admitted overlap.

```asm
; Source    M   X   Instruction       Interpretation
08:CD2D   8   8   RTL               ; Original caller widths shown for the byte-mode examples.
```

### 08:CD2E

Apply an actor's integer displacement independently of overlap resolution.

```asm
; Source    M   X   Instruction       Interpretation
08:CD2E   8   8   PHP               ; The caller decides whether to carry. Crystal Hunter at $01:8F99 skips this call when actor +$2C bit 0 is clear.
08:CD2F   8   8   REP #$20          ; Widen A for coordinate words.
08:CD31  16   8   LDA $05
08:CD33  16   8   SEC
08:CD34  16   8   SBC $22           ; Compute current actor X minus the saved X at +$22.
08:CD36  16   8   CLC               ; Drop subtraction carry before adding to the player.
08:CD37  16   8   ADC $09DD
08:CD3A  16   8   STA $09DD         ; Write the player's new integer X modulo 65536.
08:CD3D  16   8   LDA $08
08:CD3F  16   8   SEC
08:CD40  16   8   SBC $24           ; Compute current actor Y minus the saved Y at +$24.
08:CD42  16   8   CLC               ; Clear carry independently for this axis.
08:CD43  16   8   ADC $09E0
08:CD46  16   8   STA $09E0         ; Apply the integer Y delta without changing fractional Y.
08:CD49  16   8   SEP #$20
08:CD4B   8   8   PLP               ; Restore caller status. There was no depth cap, velocity write or new test.
```

### 08:CD4C

Return from platform carry.

```asm
; Source    M   X   Instruction       Interpretation
08:CD4C   8   8   RTL               ; Return to the calling actor.
```

### 08:DBE4

Apply the requested damage with a conditional reduction and a separate zero-HP exit.

```asm
; Source    M   X   Instruction       Interpretation
08:DBE4   8  16   PHP               ; Shown with the $CD10 caller's widths.
08:DBE5   8  16   SEP #$30          ; Force byte A and indexes for this helper.
08:DBE7   8   8   INC $0A08         ; Increment the player's +$30 byte before inspecting damage.
08:DBEA   8   8   LDA #$08
08:DBEC   8   8   STA $0A07         ; Initialize player +$2F to eight.
08:DBEF   8   8   LDA #$8E
08:DBF1   8   8   STA $0A7B         ; Set the first status value at $0A7B.
08:DBF4   8   8   LDA #$80
08:DBF6   8   8   TRB $0A7D         ; Clear bit 7 at $0A7D.
08:DBF9   8   8   LDA $09FE
08:DBFC   8   8   BEQ $08:DC2F      ; A zero request from other callers goes to the common status path without subtraction.
08:DBFE   8   8   STA $0000         ; Reuse the low byte of the overlap scratch after direction was selected.
08:DC01   8   8   LDA $1FD0
08:DC04   8   8   BIT #$04
08:DC06   8   8   BEQ $08:DC0B      ; Skip reduction unless bit 2 of $1FD0 is set.
08:DC08   8   8   JSR $DA15         ; Reduce the nonzero request in scratch. For $7F the result is $7D.
08:DC0B   8   8   LDA $09FF
08:DC0E   8   8   AND #$7F          ; Discard status bit 7 before the subtraction.
08:DC10   8   8   SEC
08:DC11   8   8   SBC $0000         ; Subtract the effective byte from the low seven HP bits.
08:DC14   8   8   STA $09FF         ; Store the raw wrapped result before checking flags.
08:DC17   8   8   BEQ $08:DC1B      ; Exact zero takes the same path as a negative result.
08:DC19   8   8   BPL $08:DC2F      ; A nonzero result with bit 7 clear retains the remaining HP.
08:DC1B   8   8   STZ $09FF         ; Clear HP for the zero or negative branch.
08:DC1E   8   8   LDA #$8C
08:DC20   8   8   STA $0A7B         ; Replace the earlier $8E status with $8C.
08:DC23   8   8   LDA #$80
08:DC25   8   8   TRB $0A7D         ; Clear the other status byte's high bit again.
08:DC28   8   8   LDA #$80
08:DC2A   8   8   TSB $09FF         ; Set bit 7, leaving raw HP/status $80 on this branch.
08:DC2D   8   8   PLP               ; Restore the caller widths.
```

### 08:DC2E

Return from the zero-HP path.

```asm
; Source    M   X   Instruction       Interpretation
08:DC2E   8  16   RTL               ; The caller still performs downward displacement.
```

### 08:DC2F

Mark a zero request or positive remainder.

```asm
; Source    M   X   Instruction       Interpretation
08:DC2F   8   8   LDA #$80
08:DC31   8   8   TSB $09FF         ; Set status bit 7 while preserving the low seven bits.
08:DC34   8   8   LDA #$0D
08:DC36   8   8   JSL $008549       ; Send a system request. Its register save and restore preserve the low X byte used by $CD28.
08:DC3A   8   8   PLP               ; Restore the processor flags saved at $DBE4.
```

### 08:DC3B

Return to the downward correction.

```asm
; Source    M   X   Instruction       Interpretation
08:DC3B   8  16   RTL               ; The $CD10 caller resumes at $CD14.
```

### 08:DA15

Reduce a nonzero damage request in place.

```asm
; Source    M   X   Instruction       Interpretation
08:DA15   8   8   LDA $0000         ; Read the byte copied to scratch by $DBFE.
08:DA18   8   8   DEC A             ; Subtract one.
08:DA19   8   8   CMP #$01
08:DA1B   8   8   BCS $08:DA1F      ; The decremented amount must be at least one.
08:DA1D   8   8   LDA #$01          ; Clamp the original input of one to a result of one.
08:DA1F   8   8   CMP #$05
08:DA21   8   8   BCC $08:DA24      ; Skip the second decrement when the intermediate amount is below five.
08:DA23   8   8   DEC A             ; Original inputs of six or more lose two in total.
08:DA24   8   8   STA $0000         ; Replace scratch only. The original request in $09FE remains unchanged.
08:DA27   8   8   RTS
```

## Sources

- `MegaEDXCore/Research/mmx2-usa-runtime.json`
- `docs/parity/x2-crystal-hunter/README.md`
- `XSharp.Bosses.X2/Controllers/CrystalSnailShellControl.cs`
- `XSharp.Tests/X2CrystalSnailShellTests.cs`
- `docs/parity/native-code/x2/x2-crystal-hunter.md`
- `docs/parity/native-code/x2/x2-crystal-snail.md`

## Open questions

- Static analysis only. The existing Crystal Hunter sample at 439 is prior evidence. No emulator replay or managed test was run for this review.
- CrystalSnailShellControl.Displacement implements the same positive-depth thresholds and sign choices for its shell geometry. Its Push result describes translation only. The WRAM admission gates, actor flags, accumulated contacts and optional carry need separate host checks. The shell itself sets +$2C to $80 at $02:DC89, bypassing squeeze damage.
- The $0CD8 and $0A3C admission flags, status bytes touched by damage and downstream consumers of scratch $0008 are not given gameplay identities here. The paired caller clears +$2C at $01:CB15 before the calls at $01:CB20 and $01:CB39, so floor squeeze is not globally masked. Whether these contacts occur in a given scene remains unverified.

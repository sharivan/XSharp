# X2 — Sea Canthller exit selects four weapon-energy drops before the final signal

Entry `$07:DC0B` at file offset `$03DC0B` in the unheadered image. The body calls this service at $07:DAA2 with D on event $29, DBR=$06 and byte registers. Four independent attempts temporarily offset the saved integer position by X in [-32,31] and Y in [-16,15]. Each uses two random draws in word mode followed by a third draw inside byte selector $08:DFF5. Input five reads weights at $06:B0BE. Among the 256 possible low bytes, 178 request nothing, 48 request type-zero ID 1 parameter 1 and 30 request ID 1 parameter 0. The owner position is restored before the caller writes $FF to $1F5A. Allocation failure still consumes all draws.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Sea Canthller at D | +$05 | 2 | Integer X temporarily shifted during each call. | `07:DC11`, `07:DC2C`, `07:DC50` |
| Sea Canthller at D | +$08 | 2 | Integer Y temporarily shifted during each call. | `07:DC16`, `07:DC3D`, `07:DC55` |
| Sea Canthller at D | +$34 | 1 | Four attempts, then reused as gate index on the early exit. | `07:DC0D`, `07:DC47`, `07:DABB` |
| Sea Canthller at D | +$35 | 2 | Unsigned route cursor. The early branch includes $003D. | `07:DAAE` |
| Sea Canthller at D | +$33 | 1 | Sixty-count early-exit delay. | `07:DABF` |
| Sea Canthller at D | +$02 | 1 | Step four or six after the final signal. | `07:DAC7` |
| Low WRAM | $1F53 | 4 | Pair of unshifted integer body coordinates. | `07:DC13`, `07:DC18`, `07:DC29`, `07:DC3A`, `07:DC4D`, `07:DC52` |
| Low WRAM | $1F5A | 1 | Negative exit signal follows the four attempts. | `07:DAA9` |
| Item at X | +$0A | 2 | Type-zero item ID one and argument one or zero. | `08:DFDB`, `08:DFE1` |
| Item at D during collection | +$27 | 1 | Requested weapon-energy units before any cap or fallback. | `01:D2C1` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:E00D` | `35 E0` | `08` | `08:E035` | `08:E00A` | No request. |
| `08:E013` | `21 E0` | `08` | `08:E021` | `08:E00A` | Parameter one. |
| `08:E015` | `1D E0` | `08` | `08:E01D` | `08:E00A` | Parameter zero. |
| `07:DAA3` | `0B DC` | `07` | `07:DC0B` | `07:DAA2` | Complete all four attempts before publishing the negative signal. |
| `07:DC1E` | `42 CB 08` | encoded | `08:CB42` | `07:DC1D` | First draw supplies six X bits. |
| `07:DC2F` | `42 CB 08` | encoded | `08:CB42` | `07:DC2E` | Second draw supplies five Y bits. |
| `07:DC44` | `F5 DF 08` | encoded | `08:DFF5` | `07:DC43` | Consume a third draw and possibly allocate an item. |
| `08:DFFB` | `42 CB 08` | encoded | `08:CB42` | `08:DFFA` | Draw one byte for the weighted choice. |
| `08:E024` | `CB DF` | `08` | `08:DFCB` | `08:E023` | Tail-call the ID-one allocation routine. |
| `08:DFD1` | `7D DA 00` | encoded | `00:DA7D` | `08:DFD0` | Search sixteen word headers beginning at $1518 with stride $30. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:B0BE` | `0330BE` | `08:E000` | 5 | 1 | 1 | 5 | Operand `06:B096`, first byte index 40. Reachable prefix of row five. The first five bytes consume the entire 256-value selector domain. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:DAA2

Exit attempts and early gate restoration.

```asm
; Source    M   X   Instruction       Interpretation
07:DAA2   8   8   JSR $DC0B         ; Complete all four attempts before publishing the negative signal.
07:DAA5   8   8   SEP #$20
07:DAA7   8   8   LDA #$FF
07:DAA9   8   8   STA $1F5A         ; Set the shared exit byte to $FF.
07:DAAC   8   8   REP #$20
07:DAAE  16   8   LDA $35
07:DAB0  16   8   CMP #$003D
07:DAB3  16   8   SEP #$20
07:DAB5   8   8   BEQ $07:DAB9      ; Cursor $003D still takes the early branch.
07:DAB7   8   8   BCS $07:DAC5      ; Strictly greater skips the delayed gate restoration.
07:DAB9   8   8   LDA #$0D
07:DABB   8   8   STA $34           ; Reuse the exhausted attempt counter as gate index thirteen.
07:DABD   8   8   LDA #$3C
07:DABF   8   8   STA $33           ; Start a sixty-count delay.
07:DAC1   8   8   LDA #$04
07:DAC3   8   8   BRA $07:DAC7      ; Select step four.
```

### 07:DAC5

Late route and common step write.

```asm
; Source    M   X   Instruction       Interpretation
07:DAC5   8   8   LDA #$06          ; Later cursors take step six.
07:DAC7   8   8   STA $02           ; Store the next step and return.
07:DAC9   8   8   RTL
```

### 07:DC0B

Save the true body coordinates.

```asm
; Source    M   X   Instruction       Interpretation
07:DC0B   8   8   LDA #$04
07:DC0D   8   8   STA $34           ; Four attempts independent of successful births.
07:DC0F   8   8   REP #$20
07:DC11  16   8   LDA $05
07:DC13  16   8   STA $1F53         ; Preserve integer X outside the body.
07:DC16  16   8   LDA $08
07:DC18  16   8   STA $1F55         ; Preserve integer Y alongside it.
```

### 07:DC1B

Offset from the saved point on every attempt.

```asm
; Source    M   X   Instruction       Interpretation
07:DC1B   8   8   REP #$20          ; Reassert word A on each pass.
07:DC1D  16   8   JSL $08CB42       ; First draw supplies six X bits.
07:DC21  16   8   AND #$003F
07:DC24  16   8   SEC
07:DC25  16   8   SBC #$0020        ; Center X by subtracting 32.
07:DC28  16   8   CLC
07:DC29  16   8   ADC $1F53
07:DC2C  16   8   STA $05           ; Temporarily replace only the integer X.
07:DC2E  16   8   JSL $08CB42       ; Second draw supplies five Y bits.
07:DC32  16   8   AND #$001F
07:DC35  16   8   SEC
07:DC36  16   8   SBC #$0010        ; Center Y by subtracting 16.
07:DC39  16   8   CLC
07:DC3A  16   8   ADC $1F55
07:DC3D  16   8   STA $08           ; Temporarily replace only the integer Y.
07:DC3F  16   8   SEP #$20
07:DC41   8   8   LDA #$05          ; The immediate selector is five.
07:DC43   8   8   JSL $08DFF5       ; Consume a third draw and possibly allocate an item.
07:DC47   8   8   DEC $34
07:DC49   8   8   BNE $07:DC1B      ; Repeat even on a missed or blocked request.
07:DC4B   8   8   REP #$20
07:DC4D  16   8   LDA $1F53
07:DC50  16   8   STA $05           ; Restore the original X.
07:DC52  16   8   LDA $1F55
07:DC55  16   8   STA $08           ; Restore the original Y before returning with byte A.
07:DC57  16   8   SEP #$20
07:DC59   8   8   RTS
```

### 08:DFF5

Shared weighted selector restricted here to input five.

```asm
; Source    M   X   Instruction       Interpretation
08:DFF5   8   8   ASL A             ; Three shifts multiply five by eight.
08:DFF6   8   8   ASL A
08:DFF7   8   8   ASL A
08:DFF8   8   8   DEC A             ; Bias X to $27 before the first increment.
08:DFF9   8   8   TAX
08:DFFA   8   8   JSL $08CB42       ; Draw one byte for the weighted choice.
08:DFFE   8   8   INX               ; Advance the index before reading the weight.
08:DFFF   8   8   SEC
08:E000   8   8   SBC $B096,X       ; With DBR=$06, X=$28 first reads $06:B0BE.
08:E003   8   8   BCS $08:DFFE      ; Continue while the remaining byte covers the current weight.
08:E005   8   8   TXA
08:E006   8   8   AND #$07          ; Keep the selected bucket modulo eight.
08:E008   8   8   ASL A
08:E009   8   8   TAX
08:E00A   8   8   JMP ($E00D,X)     ; Reach local words at offsets zero, six or eight for this row.
```

### 08:E01D

Bucket four.

```asm
; Source    M   X   Instruction       Interpretation
08:E01D   8   8   LDA #$00          ; Pass parameter zero for the larger weapon pickup.
08:E01F   8   8   BRA $08:E023
```

### 08:E021

Bucket three and shared item dispatch.

```asm
; Source    M   X   Instruction       Interpretation
08:E021   8   8   LDA #$01          ; Pass parameter one.
08:E023   8   8   JMP $DFCB         ; Tail-call the ID-one allocation routine.
```

### 08:E035

Bucket zero.

```asm
; Source    M   X   Instruction       Interpretation
08:E035   8   8   RTL               ; Return without an allocation attempt.
```

### 08:DFCB

Item allocation and coordinate handoff.

```asm
; Source    M   X   Instruction       Interpretation
08:DFCB   8   8   REP #$10
08:DFCD   8  16   STA $0000         ; Save the chosen parameter while X widens.
08:DFD0   8  16   JSL $00DA7D       ; Search sixteen word headers beginning at $1518 with stride $30.
08:DFD4   8  16   BNE $08:DFF2      ; A full pool suppresses the chosen pickup.
08:DFD6   8  16   INC $0000,X
08:DFD9   8  16   LDA #$01
08:DFDB   8  16   STA $000A,X       ; Store item ID one.
08:DFDE   8  16   LDA $0000
08:DFE1   8  16   STA $000B,X       ; Store the saved subtype.
08:DFE4   8  16   REP #$20
08:DFE6  16  16   LDA $05
08:DFE8  16  16   STA $0005,X       ; Use the temporarily shifted integer X.
08:DFEB  16  16   LDA $08
08:DFED  16  16   STA $0008,X       ; Use the temporarily shifted integer Y.
08:DFF0  16  16   SEP #$20
08:DFF2   8  16   SEP #$10          ; Narrow X and Y before returning.
08:DFF4   8   8   RTL
```

### 01:D2B7

Separate downstream check after collection eligibility.

```asm
; Source    M   X   Instruction       Interpretation
01:D2B7   8   8   LDX #$08          ; Default to eight weapon-energy units.
01:D2B9   8   8   LDA $0B
01:D2BB   8   8   AND #$7F          ; Ignore bit seven in the item argument.
01:D2BD   8   8   BEQ $01:D2C1
01:D2BF   8   8   LDX #$02          ; A nonzero low argument selects two.
01:D2C1   8   8   STX $27           ; Record the amount before distribution.
```

## Sources

- `docs/parity/native-code/x2/x2-sea-canthller.md`
- `docs/parity/native-code/x2/x2-actor-sea-canthller.md`
- `XSharp.Enemies.X2/Enemies/Functional/SeaCanthllerRoute.cs`
- `XSharp.Tests/SeaCanthllerRouteTests.cs`
- `docs/parity/native-code/x2/x2-actor-garakuta-robot.md`
- `docs/parity/native-code/x2/x2-actor-barrier-attacker.md`
- `docs/parity/native-code/x2/x2-shared-01d3ed.md`
- `XSharp.Enemies.X2/Enemies/Functional/SeaCanthller.cs`
- `XSharp.Tests/Fixtures/Enemies/sea-canthller-exit.csv`
- `docs/enemies/native/sea-canthller-source.json`
- `docs/enemies/native/review/X2-SeaCanthller.md`
- `tools/parity/package_sea_canthller_capture.py`
- `tools/parity/test_x2_banks04_07.py`

## Open questions

- SeaCanthllerRoute constructs HealthDrop objects with cutoffs 220 and 244. SeaCanthller turns them into health pickups. The CPU sets A=5, multiplies by eight and addresses $B096+$28. Its first five weights are 178, zero, zero, 48 and 30. Their sum is 256. The older interval beginning at $06:B094 with length 31 ends at $06:B0B2 and cannot verify this row. Item ID 1 enters $01:D15E through $00:F5D1. As established in x2-actor-garakuta-robot, $01:D2B7 chooses eight weapon units for subtype zero and two for subtype one.
- Replay the twelve inputs from EarlyExitRollsHealthDropsAndRestoresTheSecondGateBeforeRemoval in triplets (0,0,219), (63,31,220), (2,16,243), (32,0,244). With four free slots the CPU requests two weapon units at (-32,-16) and (31,15), then eight at (-30,0) and (0,-16), relative to the body. The host test expects three health items and skips the first position. The regression also forces every header full, checks all 256 selectors and executes the amount lookup on the two sides of each boundary.
- Frame 5447 of sea-canthller-exit.csv seeds the native generator with 230. Its four selection bytes are 10, 4, 107 and 91. All miss under both cutoffs, so the recorded empty result cannot distinguish the formulas. The capture packager stores whether the branch index is six. That index selects parameter one here. Confirm actual collection and available slots in a live replay with a successful request. The amount probe begins after the player-health gate and measures requested units before capping or fallback.

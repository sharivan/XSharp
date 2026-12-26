# X2 — Serges, three projection phases before a projectile attempt

Entry `$29:A0E3` at file offset `$14A0E3` in the unheadered image. Actor ID $56, role zero, body state two and action $0A. With byte registers, D on the body and DBR=$06, $29:9D75 integrates motion, $29:9D79 calls $29:A0DF and $29:9D7C then tries the shot. After $08:CA5C processes the upload list from $05:A4C9, this fallthrough writes eight complete 24-bit arguments and calls the relocated bridge. The phase is still the old one. $29:A150 selects $08:E39B with $19 plus the phase. Only the third phase publishes six VRAM queue rows, subtracts 32 from the angle modulo 512 and permits a shot with the updated angle. The ID $26 projectile path in x2-pool-fa37-26 consumes it on the next projectile scan.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor at D | +$3A | 1 | Phase before increment. Used both for the final command argument and for the later move selector. | `29:A13E` |
| Actor at D | +$3B | 2 | Body angle, little-endian. The command sees the old value. The later shot inherits the updated angle on a wrap. | `29:A0E3`, `29:A0E8` |
| CX4 port window | $7F80 | 3 | Angle zero-extended from two bytes. | `29:A0E5`, `29:A0EA`, `29:A0ED` |
| CX4 port window | $7F83 | 12 | Four 24-bit values (24,24,48,48), consistent with the center and extents of a 48 by 48 area. Geometry interpretation remains conditional. | `29:A0F2`, `29:A0FD`, `29:A108`, `29:A113` |
| CX4 port window | $7F8F | 6 | Two identical 24-bit scale arguments. Their units require a page 07 execution study. | `29:A11E`, `29:A123`, `29:A126`, `29:A12B`, `29:A130`, `29:A133` |
| CX4 port window | $7F95 | 3 | Last argument. The phase-dependent byte is the final parameter write before the request. | `29:A138`, `29:A13B`, `29:A143` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `29:A141` | `2C C6` | `06` | `06:C62C` | `29:A140` | Three pre-increment phase offsets in bank $06. |
| `29:A14D` | `80 26 7E` | encoded | `7E:2680` | `29:A14C` | Start the page via $7E:2680. Execution resumes at $29:A150 with byte widths. The following ADC clears carry itself. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:C62C` | `03462C` | `29:A140` | 3 | 1 | 1 | 3 | One low byte per phase, increasing in steps of sixteen. No wrapped phase three reaches the read. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 29:A0E3

Write the current projection angle, center, extent and first scale

```asm
; Source    M   X   Instruction       Interpretation
29:A0E3   8   8   LDA $3B           ; Read the body angle low byte before any phase increment.
29:A0E5   8   8   STA $7F80         ; First argument, low byte.
29:A0E8   8   8   LDA $3C           ; Copy the angle high byte as stored. The update at $29:A170 already masks to nine bits.
29:A0EA   8   8   STA $7F81         ; Preserve the high byte here.
29:A0ED   8   8   STZ $7F82         ; Zero-extend the angle to 24 bits.
29:A0F0   8   8   LDA #$18          ; Half of 48.
29:A0F2   8   8   STA $7F83         ; First 24-unit argument.
29:A0F5   8   8   STZ $7F84         ; Clear its middle byte.
29:A0F8   8   8   STZ $7F85         ; Clear its high byte.
29:A0FB   8   8   LDA #$18          ; Use the same value on the second axis.
29:A0FD   8   8   STA $7F86         ; Second 24-unit argument.
29:A100   8   8   STZ $7F87         ; Clear its middle byte.
29:A103   8   8   STZ $7F88         ; Clear its high byte.
29:A106   8   8   LDA #$30          ; First extent, 48.
29:A108   8   8   STA $7F89         ; Store its low byte.
29:A10B   8   8   STZ $7F8A         ; Clear its middle byte.
29:A10E   8   8   STZ $7F8B         ; Clear its high byte.
29:A111   8   8   LDA #$30          ; Repeat 48 for the other axis.
29:A113   8   8   STA $7F8C         ; Store the second extent.
29:A116   8   8   STZ $7F8D         ; Clear its middle byte.
29:A119   8   8   STZ $7F8E         ; Clear its high byte.
29:A11C   8   8   LDA #$00          ; Load the low byte of $001000.
29:A11E   8   8   STA $7F8F         ; First scale low byte.
29:A121   8   8   LDA #$10          ; First scale middle byte.
29:A123   8   8   STA $7F90         ; Store $10 in the middle byte.
```

### 29:A126

Finish the request and select the pre-increment phase

```asm
; Source    M   X   Instruction       Interpretation
29:A126   8   8   STZ $7F91         ; Complete $001000.
29:A129   8   8   LDA #$00          ; Load zero for the low byte.
29:A12B   8   8   STA $7F92         ; Begin the second scale.
29:A12E   8   8   LDA #$10          ; Set its middle byte to $10.
29:A130   8   8   STA $7F93         ; Store the middle byte.
29:A133   8   8   STZ $7F94         ; Complete the second $001000.
29:A136   8   8   LDA #$10          ; The last argument is also anchored at $001000.
29:A138   8   8   STA $7F96         ; Set its middle byte before the variable low byte.
29:A13B   8   8   STZ $7F97         ; Clear the high byte.
29:A13E   8   8   LDX $3A           ; Byte phase zero, one or two from $29:9D3C and $29:A159..A161.
29:A140   8   8   LDA $C62C,X       ; Read the low-byte adjustment from the three-entry DBR=$06 table.
29:A143   8   8   STA $7F95         ; Finish the last argument as $1000 plus 16 times the phase.
29:A146   8   8   LDA #$07          ; Request page seven with byte A.
29:A148   8   8   LDX #$01          ; Select cache input one.
29:A14A   8   8   LDY #$00          ; Request entry zero. LDY sets Z on the way into the WRAM bridge.
29:A14C   8   8   JSL $7E2680       ; Start the page via $7E:2680. Execution resumes at $29:A150 with byte widths. The following ADC clears carry itself.
```

## Sources

- `docs/parity/native-code/x2/x2-fortress-boss.md`
- `docs/parity/native-code/x2/x2-pool-fa37-25.md`
- `docs/parity/native-code/x2/x2-pool-fa37-26.md`
- `docs/parity/native-code/x2/x2-pool-fa37-27.md`
- `docs/parity/native-code/x2/x2-pause-return.md`
- `XSharp.Bosses.X2/Module.cs`
- `tools/parity/native_placements.py`
- `tools/parity/test_x2_bank01_pickups.py`
- `docs/parity/native-code/x2/x2-shared-08ca5c.md`
- `docs/parity/native-code/x2/x2-shared-04b740.md`
- `tools/parity/native_cx4_bridge.py`
- `tools/parity/native_cx4_polar.py`
- `tools/parity/native_cx4_segments.py`
- `tools/parity/test_x2_bank29_serges.py`

## Open questions

- Regression uses the real stage 01 foreground, type 3 row 116 at $29:D989, D=$0D18, $1FD7=$21 with the other two Hunter bytes clear, camera (3840,512), fixed player (4004,688), RNG $634B and initial $09CC=0. $04:B793 selects resource $11. After a modeled load boundary with $0040 clear, the dispatcher allocates $0D58. Run $29:9B04 through initialization before sound requests, then count from one using $00:CE8C through $00:CEF1. Hold player logic, clear the two transfer counters each visit and retain the game's projectile-before-body order. The $0C wait ends at visit 198. Visit 199 selects $0A and 200 starts it.
- The page 07 start uses entry zero and cache selector one. The three $0200-byte moves read $00:6000, $6200, $6400 into $7F:C040, $C240, $C440. Selector $40 for $08:E303 queues six $00C0-byte spans from $7F:C040 at stride $100 to VRAM words $7000 through $7500 at the same numeric stride. Their total advances $1F38 by 36 units. Marker-filled device reads establish the copy geometry. Page 07 output, uploads, transfer completion and pixel appearance remain unmeasured.
- The first 30 visits to the action exhaust +$33. With camera Y=512, integer body Y=608 is admitted and 609 rejected. Attempts occur at visits 232 through 280 every three. Sixteen succeed. At 280 all eight slots are occupied. The floor bit appears on 294. On 295 the old floor flag ends the action but it still publishes the third phase and updates the angle. This is a controlled CPU route, with no player hits, emulator timing or proof of the earlier Hunter selection history.
- The first shot takes angle 160 and integer position (4015,559) on 232. Starting clock zero versus one changes the last camera test for introductory shot $27 to visit 219 versus 218. Slot $1318 is freed on the following visit. ID $26 inherits its previous Y fraction 16 versus 160 on 232, even though the body fraction is 88. Its first initialization on 233 issues page 02 command $10 with arguments (32,1536). Both runs yield signed X and upward velocity (-1411,-587), movement first on 234, and different integer positions (4003,563) versus (4003,564) on 235. Preserve vacant-slot fractions in any future X2 controller.
- SynchronousMath checks all sixteen angles in both facings against the mathematical component model. With XSHARP_TEST_CX4 set it repeats those checks using the private data source. The historical X2BossesModule lacks a $56 registration. Recheck the full sequence against a managed implementation when available. This room and actor are X2-specific.

# X2 — Overdrive Ostrich return runner and delayed player alignment

Entry `$08:F0C3` at file offset `$0470C3` in the unheadered image. X2 USA. D selects type 3 ID $35 and DBR=$06. Decimal clear. The live body dispatcher $08:E98B takes action $0C via $08:EA5E to $08:F0B8. The first step copies the departing integer coordinates to a fresh role 4 before parking the primary at camera (+128,−128). Role 4 has opening flag zero. Step 2 merely latches readiness into step 4. Step 4 then samples the current player X, uses the saved child Y and resumes action $0A step $0A with downward velocity 5 pixels per update. This is a different read path from the opening at $08:E851.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $35 at D | +$02 | 1 | Action displacement $0C → $0A. | `08:F141` |
| Type 3 ID $35 at D | +$03 | 1 | Step displacement 0 → 2 → 4 → $0A. | `08:F0B8`, `08:F106`, `08:F110`, `08:F143` |
| Type 3 ID $35 at D | +$05 | 2 | Departure X, then parking X and new player X. | `08:F0E4`, `08:F0F7`, `08:F11E` |
| Type 3 ID $35 at D | +$08 | 2 | Departure Y, then parking Y and saved child Y. | `08:F0E9`, `08:F100`, `08:F124` |
| Type 3 ID $35 at D | +$11 | 1 | Presentation and direction bit 6. | `08:F0D4`, `08:F131`, `08:F139`, `08:F14B`, `08:F14F` |
| Type 3 ID $35 at D | +$1A | 2 | Horizontal rate. | `08:F12B` |
| Type 3 ID $35 at D | +$1C | 2 | Signed upward rate. | `08:F129` |
| Type 3 ID $35 at D | +$1E | 1 | Gravity. | `08:F13D` |
| New slot at X | +$00 | 1 | Activation byte. | `08:F0C7` |
| New slot at X | +$0A | 2 | ID, then role. | `08:F0CC`, `08:F0D1` |
| New slot at X | +$33 | 1 | Zero for the return. | `08:F0D9` |
| Low WRAM | $1E5D | 2 | Camera left. | `08:F0F0` |
| Low WRAM | $1E60 | 2 | Camera top. | `08:F0F9` |
| Low WRAM | $09DD | 2 | Current player X. | `08:F11B` |
| Long WRAM | $7F:CD90 | 1 | Ready byte. | `08:F0DE`, `08:F108` |
| Long WRAM | $7F:CD93 | 2 | Saved jump height. | `08:F120` |
| Long WRAM | $7F:CD95 | 1 | Saved flags. | `08:F133` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:F0BD` | `C3 F0` | `08` | `08:F0C3` | `08:F0BA` | Step 0 requests the returning runner. |
| `08:F0BF` | `08 F1` | `08` | `08:F108` | `08:F0BA` | Step 2 tests readiness. |
| `08:F0C1` | `13 F1` | `08` | `08:F113` | `08:F0BA` | Step 4 resumes over the player. |
| `08:F0C4` | `E5 DA 00` | encoded | `00:DAE5` | `08:F0C3` | Return M8 X16 from the slot scan and fall straight into activation. |
| `08:F116` | `90 C6 08` | encoded | `08:C690` | `08:F115` | Select pose $11. |
| `08:F146` | `25 F6 08` | encoded | `08:F625` | `08:F145` | Compare body and player with direction. The copied X guarantees equality here. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:F0B8

Action $0C uses the current step

```asm
; Source    M   X   Instruction       Interpretation
08:F0B8   8   8   LDX $03           ; X gets a byte displacement.
08:F0BA   8   8   JMP ($F0BD,X)     ; Tail dispatch. Each step returns to the live body after $08:E98B.
```

### 08:F0C3

Allocate the returning actor

```asm
; Source    M   X   Instruction       Interpretation
08:F0C3   8   8   JSL $00DAE5       ; Return M8 X16 from the slot scan and fall straight into activation.
```

### 08:F0C7

Copy departure before moving the primary off screen

```asm
; Source    M   X   Instruction       Interpretation
08:F0C7   8  16   INC $0000,X       ; Activate even if the scan reported exhaustion.
08:F0CA   8  16   LDA #$35
08:F0CC   8  16   STA $000A,X       ; Repeat ID $35.
08:F0CF   8  16   LDA #$04
08:F0D1   8  16   STA $000B,X       ; Use role 4 for the running actor.
08:F0D4   8  16   LDA $11
08:F0D6   8  16   STA $0011,X       ; Pass facing and presentation bits.
08:F0D9   8  16   STZ $0033,X       ; Zero selects the long delay at $08:F1CD.
08:F0DC   8  16   LDA #$00
08:F0DE   8  16   STA $7FCD90       ; Clear the completion signal.
08:F0E2   8  16   REP #$20
08:F0E4  16  16   LDA $05
08:F0E6  16  16   STA $0005,X       ; Copy integer X to the new record.
08:F0E9  16  16   LDA $08
08:F0EB  16  16   STA $0008,X       ; Copy integer Y before parking the primary.
08:F0EE  16  16   SEP #$10          ; Restore X8 with M still 16.
08:F0F0  16   8   LDA $1E5D
08:F0F3  16   8   CLC
08:F0F4  16   8   ADC #$0080
08:F0F7  16   8   STA $05           ; Park at camera left plus 128.
08:F0F9  16   8   LDA $1E60
08:F0FC  16   8   SEC
08:F0FD  16   8   SBC #$0080
08:F100  16   8   STA $08           ; Park at camera top minus 128.
08:F102  16   8   SEP #$20
08:F104   8   8   LDA #$02
08:F106   8   8   STA $03           ; Enter the wait step and poll once immediately.
```

### 08:F108

Latch the signal for the next turn

```asm
; Source    M   X   Instruction       Interpretation
08:F108   8   8   LDA $7FCD90       ; Check the same byte as the opening.
08:F10C   8   8   BEQ $08:F112      ; Z retains step 2.
08:F10E   8   8   LDA #$04
08:F110   8   8   STA $03           ; Nonzero advances the step only.
08:F112   8   8   RTS               ; Both routes go through the live body epilogue.
```

### 08:F113

Place the body over the player and enter the downward volley step

```asm
; Source    M   X   Instruction       Interpretation
08:F113   8   8   LDA #$11
08:F115   8   8   JSL $08C690       ; Select pose $11.
08:F119   8   8   REP #$20
08:F11B  16   8   LDA $09DD         ; Read the player integer X at this visit.
08:F11E  16   8   STA $05
08:F120  16   8   LDA $7FCD93       ; Read only the child’s Y coordinate.
08:F124  16   8   STA $08
08:F126  16   8   LDA #$FB00
08:F129  16   8   STA $1C           ; Signed upward rate −$0500.
08:F12B  16   8   STZ $1A           ; Clear the horizontal rate.
08:F12D  16   8   SEP #$20
08:F12F   8   8   LDA #$40
08:F131   8   8   TRB $11           ; Replace only bit 6.
08:F133   8   8   LDA $7FCD95
08:F137   8   8   AND #$40
08:F139   8   8   TSB $11           ; Install the saved direction as an intermediate value.
08:F13B   8   8   LDA #$40
08:F13D   8   8   STA $1E           ; Gravity $40.
08:F13F   8   8   LDA #$0A
08:F141   8   8   STA $02           ; Enter action $0A.
08:F143   8   8   STA $03           ; Reuse $0A as its step.
08:F145   8   8   JSL $08F625       ; Compare body and player with direction. The copied X guarantees equality here.
08:F149   8   8   BCS $08:F151      ; C set already faces left. C clear means right at equality.
08:F14B   8   8   LDA $11
08:F14D   8   8   EOR #$40          ; Toggle only that right-facing case.
08:F14F   8   8   STA $11
08:F151   8   8   RTS               ; Leave M8 X8 and rejoin the body epilogue.
```

## Sources

- `docs/parity/native-code/x2/x2-overdrive-ostrich.md`
- `docs/parity/native-code/x2/x2-shared-08e9e9.md`
- `docs/parity/native-code/x2/x2-actor-tiranos.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-07.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/bosses/review/X2-OverdriveOstrich.md`
- `XSharp.Bosses.X2/OverdriveOstrich.cs`
- `XSharp.Bosses.X2/Controllers/OverdriveOstrichControl.cs`
- `XSharp.Tests/X2OverdriveOstrichControlTests.cs`
- `docs/parity/native-code/x2/x2-shared-08ca5c.md`
- `docs/parity/native-code/x2/x2-pool-f653-24.md`
- `docs/parity/native-code/x2/x2-service-00d98d.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `XSharp.Bosses.X2/Controllers/OverdriveRunnerControl.cs`
- `XSharp.Tests/X2OverdriveRunnerControlTests.cs`
- `XSharp.Bosses.X2/OverdriveAtlas.cs`
- `tools/parity/test_x2_boss_victory.py`
- `tools/parity/test_x2_bank08_ostrich_runner.py`

## Open questions

- Regression starts with body, runner and jumper at $0D18, $0D58 and $0D98 and a fixed player X=6176. Departures at X=6000 and 6368 first move on t120 and cross on t179 and t180. Signals arrive on t262 and t263. The body latches on t263 and t264, then resumes at (6176,775) facing left on t264 and t265. The crossing X and latest child X differ on both paths.
- OverdriveOstrichControl.Leave saves returnY when a result arrives and Return reads the current input one turn later. Its Face rule agrees at equality. Compare the actual delivery tick in the scene because OverdriveOstrich.OnThink steps an existing runner before testing the body. The adjacent byte at $7F:CD96 is also rewritten by $08:EA24 on a live body submission. Only the low flags byte at $7F:CD95 is consumed here.
- The allocator scans 15 words at $0040-byte intervals from $0D18. A directed capacity check reaches both edge slots and, with all 15 busy, X=$10D8 and Z clear. The caller still increments the next family’s first byte and copies the role there. Normal room occupancy at that boundary is unproven.

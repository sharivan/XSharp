# X2 — Opening point five clears 32 VRAM words and defers display release

Entry `$00:8A5D` at file offset `$000A5D` in the unheadered image. The opening task calls this short helper once after selecting stage $00 checkpoint $05. The earlier $87AF pair targets words $1000 and $0000. This additional pass targets $2000 through $201F by alternating low and high CPU stores. NMI is masked, the display is forced blank and HDMA is disabled before the first address write. Only the display shadow loses its blank bit at the end. The observed caller has D=0, DBR=$06, M8/X8. The helper uses absolute addresses only. Its immediate operands require byte A and indexes.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D=0 | +$3A | 1 | Opening scene byte offset. $18 selects the pass and $1A is published immediately. | `00:88C4`, `00:89FA` |
| WRAM | $1FAD | 1 | Opening stage number. | `00:8A20` |
| WRAM | $1FB4 | 1 | Checkpoint five before the scheduler yield. | `00:8A2A` |
| WRAM | $00B4 | 1 | Display shadow forced high by the helper, then masked to seven bits and published at the later interrupt continuation. | `00:8A61`, `00:8A80`, `00:8A85`, `08:832B`, `08:832D` |
| WRAM | $00C3 | 1 | Control source, read twice by distinct calls. | `00:8A5D`, `00:8A88` |
| CPU registers | $420C | 1 | HDMAEN cleared independently of $C4. | `00:8A65` |
| PPU registers | $2115 | 1 | VMAIN, step one after high byte. | `00:8A6A` |
| PPU registers | $2116 | 2 | Word address, low then high. | `00:8A6D`, `00:8A72` |
| PPU registers | $2118 | 2 | Alternating zero stores to low and high data ports. | `00:8A77`, `00:8A7A`, `00:8A7E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:88E1` | `F8 89` | `00` | `00:89F8` | `00:88C6` | Stage zero point five setup. |
| `00:8A26` | `B6 AF` | `00` | `00:AFB6` | `00:8A25` | Request resource group four. |
| `00:8A2E` | `5F 81` | `00` | `00:815F` | `00:8A2D` | Yield before the dedicated CPU clear. |
| `00:8A31` | `5D 8A` | `00` | `00:8A5D` | `00:8A30` | Only direct caller found for $8A5D in this image. |
| `00:8A34` | `51 A1 00` | encoded | `00:A151` | `00:8A33` | Build the $7F:D000 buffer through the long entry. |
| `00:8A38` | `8D 8A` | `00` | `00:8A8D` | `00:8A37` | Install the three direct HDMA descriptors. |
| `00:8A3B` | `F0 A1` | `00` | `00:A1F0` | `00:8A3A` | Proceed to checkpoint preload. |
| `00:8A5E` | `84 E4 08` | encoded | `08:E484` | `00:8A5D` | $08:E484 writes $00C3 AND 1 to $4200 without updating the shadow. |
| `00:8A62` | `61 E4 08` | encoded | `08:E461` | `00:8A61` | $08:E461 reads $4210 once, twice if initially negative. Set bit 7 in both $2100 and $00B4. |
| `00:8A89` | `7B E4 08` | encoded | `08:E47B` | `00:8A88` | Write current $00C3 OR $80 to $4200. The saved control shadow itself is unchanged. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:88C4

Inner scene dispatch detailed in the checkpoint study.

```asm
; Source    M   X   Instruction       Interpretation
00:88C4   8   8   LDX $3A           ; Load an even byte offset in D=0.
00:88C6   8   8   JMP ($88C9,X)     ; Offset $18 selects the fourth setup pass.
```

### 00:89F8

Beginning of the selected handler.

```asm
; Source    M   X   Instruction       Interpretation
00:89F8   8   8   LDA #$1A
00:89FA   8   8   STA $3A           ; Set the next offset before any of the setup calls.
```

### 00:8A20

After the opening reset and group $20 load, continue into point five.

```asm
; Source    M   X   Instruction       Interpretation
00:8A20   8   8   STZ $1FAD         ; Stage zero.
00:8A23   8   8   LDY #$04
00:8A25   8   8   JSR $AFB6         ; Request resource group four.
00:8A28   8   8   LDA #$05
00:8A2A   8   8   STA $1FB4         ; Select point five.
00:8A2D   8   8   JSR $815F         ; Yield before the dedicated CPU clear.
00:8A30   8   8   JSR $8A5D         ; Only direct caller found for $8A5D in this image.
00:8A33   8   8   JSL $00A151       ; Build the $7F:D000 buffer through the long entry.
00:8A37   8   8   JSR $8A8D         ; Install the three direct HDMA descriptors.
00:8A3A   8   8   JSR $A1F0         ; Proceed to checkpoint preload.
```

### 00:8A5D

The three long helpers are decoded in x2-shared-0087af. Here they bracket a different clear.

```asm
; Source    M   X   Instruction       Interpretation
00:8A5D   8   8   JSL $08E484       ; $08:E484 writes $00C3 AND 1 to $4200 without updating the shadow.
00:8A61   8   8   JSL $08E461       ; $08:E461 reads $4210 once, twice if initially negative. Set bit 7 in both $2100 and $00B4.
00:8A65   8   8   STZ $420C         ; Write zero to HDMAEN. No matching write to the shadow $C4.
00:8A68   8   8   LDA #$80
00:8A6A   8   8   STA $2115         ; VMAIN=$80 requests a one-word step after the high data port.
00:8A6D   8   8   STZ $2116         ; Low address byte zero.
00:8A70   8   8   LDA #$20
00:8A72   8   8   STA $2117         ; High address byte $20 gives word $2000.
00:8A75   8   8   LDX #$20          ; 32 iterations, one word each.
00:8A77   8   8   STZ $2118         ; Zero the low byte without a step.
00:8A7A   8   8   STZ $2119         ; Zero the high byte and advance the VRAM address.
00:8A7D   8   8   DEX
00:8A7E   8   8   BNE $00:8A77      ; X reaches zero after the high write for word $201F.
00:8A80   8   8   LDA $00B4
00:8A83   8   8   AND #$7F          ; Keep all seven low bits even if bits four through six are set.
00:8A85   8   8   STA $00B4         ; Release forced blank in WRAM only.
00:8A88   8   8   JSL $08E47B       ; Write current $00C3 OR $80 to $4200. The saved control shadow itself is unchanged.
00:8A8C   8   8   RTS               ; A low equals that hardware value. N set, Z clear, C and V unchanged. B and Y survive. X=0 and M8/X8 remain active.
```

### 08:832B

Ordinary interrupt continuation. Either work gate at $7E:2303 can bypass uploads and reach this point.

Executed from `7E:232B` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:832B  7E:232B   8   8   LDA $B4           ; Read the current display byte through D=0.
08:832D  7E:232D   8   8   STA $2100         ; Write the then-current value to the hardware display port.
08:8330  7E:2330   8   8   BRA $08:8334      ; Continue to layer-mask publication.
```

## Sources

- `docs/parity/native-code/x2/x2-additional-checkpoints-00.md`
- `docs/parity/native-code/x2/x2-shared-0087af.md`
- `docs/parity/native-code/x2/x2-shared-0087fc.md`
- `docs/parity/native-code/x2/x2-interrupts.md`
- `XSharp.Gameplay.X2/X2SpriteGraphicsControl.cs`
- `XSharp.Gameplay.X2/X2NormalNmiWorkPlanner.cs`
- `tools/parity/test_x2_scene_services.py`

## Open questions

- X2SpriteGraphicsControl emits cached player transfer requests with a source address and a byte count. This opening clear instead consists of 64 CPU data writes without a source buffer or a DMA trigger. X2NormalNmiWorkPlanner models ordinary interrupt work. Neither interface specifies this task-side interval of forced blank.
- Regression varies $4210 bit seven and two independent shadows. It checks every port write and runs the copied interrupt branch with each work gate set. Both skipped-work cases still publish $B4 to $2100. The probe supplies fixed status reads without simulating register side effects.
- The word interval follows the VMAIN increment rule. Capture the VRAM contents and the first visible scanline on real hardware or a revision-matched emulator. An intervening mode switch or another $B4 write could alter display timing.

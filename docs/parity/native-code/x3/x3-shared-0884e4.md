# X3 — Odd opening IRQ, two channel-zero requests and scroll publication

$08:84E4 (headerless file offset $0404E4). Runtime $7E:24E4 continues the odd path from $7E:24AE after forced blank, M8/X8, D zero, DBR=$06. The boot copy at $08:8000 maps through $08:8623. Three independent near calls at runtime $7E:25A1, $7E:253A and $7E:2564 read the pending VRAM byte, the palette byte and the six scroll words. Each request coalesces every nonzero count into a single trigger. Only the even path raises $09CE. Both schedule the next compare.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1FDC | 1 | Low bit selects the current path, then the next vertical compare after increment. | `08:84C3`, `08:84C8`, `08:8520`, `08:8528` |
| Low WRAM | $1FDD | 1 | Pending VRAM request, cleared before the trigger. | `08:85A1`, `08:85A6`, `08:85D2` |
| Direct page zero | +$A1 | 1 | Pending palette request, cleared after the trigger. | `08:853A`, `08:855C`, `08:855F` |
| Direct page zero | +$B5 | 12 | Independent scroll bytes written twice per port in ascending order. | `08:8564`, `08:856E`, `08:8578`, `08:8582`, `08:858C`, `08:8596`, `08:859B` |
| WRAM bank $7E | $B000 | 10240 | A-bus range for the first request. No transfer data is read by the CPU probe. | `08:85BF`, `08:85C5`, `08:85CB` |
| Low WRAM | $0300 | 512 | A-bus range for the second request. | `08:854E`, `08:8551`, `08:8557` |
| I/O mirror | $4300 | 7 | Channel zero reused. The transfer length low byte receives two writes in the VRAM setup. | `08:85B9`, `08:85BF`, `08:85C5`, `08:85CB`, `08:8543`, `08:8548`, `08:854E`, `08:8551`, `08:8557` |
| I/O mirror | $420B | 1 | Exactly one write per nonzero request. | `08:85D2`, `08:855C` |
| I/O mirror | $210D | 6 | BG1 through BG3, horizontal then vertical, low byte then high byte. | `08:8566`, `08:856B`, `08:8570`, `08:857A`, `08:8584`, `08:858E`, `08:8598`, `08:859D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:8509` | `DC 25` | `7E` | `7E:25DC` | `08:8508` | Read controllers. |
| `08:850E` | `A1 25` | `7E` | `7E:25A1` | `08:850D` | Pending VRAM. |
| `08:8511` | `3A 25` | `7E` | `7E:253A` | `08:8510` | Palette. |
| `08:8514` | `64 25` | `7E` | `7E:2564` | `08:8513` | Scroll. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:84C0

Existing even path at $7E:24C0.

Executed from `7E:24C0` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:84C0  7E:24C0   8   8   LDA $4211
08:84C3  7E:24C3   8   8   LDA $1FDC
08:84C6  7E:24C6   8   8   AND #$01
08:84C8  7E:24C8   8   8   BNE $08:84DA      ; Odd jumps into a second poll, bypassing brightness and the scheduler-ready increment.
08:84CA  7E:24CA   8   8   BIT $4212
08:84CD  7E:24CD   8   8   BVC $08:84CA
08:84CF  7E:24CF   8   8   LDA $00B4
08:84D2  7E:24D2   8   8   STA $2100
08:84D5  7E:24D5   8   8   INC $09CE         ; Only this path increments the ready byte.
08:84D8  7E:24D8   8   8   BRA $08:8516      ; Both paths share the compare epilogue.
```

### 08:84DA

Forced blank and immediate shadows.

Executed from `7E:24DA` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:84DA  7E:24DA   8   8   BIT $4212
08:84DD  7E:24DD   8   8   BVC $08:84DA      ; Wait for bit six of HVBJOY.
08:84DF  7E:24DF   8   8   LDA #$80
08:84E1  7E:24E1   8   8   STA $2100         ; Force blank without modifying the brightness shadow.
08:84E4  7E:24E4   8   8   LDA $00C1
08:84E7  7E:24E7   8   8   STA $212C         ; Main mask.
08:84EA  7E:24EA   8   8   LDA $00C2
08:84ED  7E:24ED   8   8   STA $212D         ; Sub mask.
08:84F0  7E:24F0   8   8   LDA $00CF
08:84F3  7E:24F3   8   8   STA $2105         ; Mode shadow.
08:84F6  7E:24F6   8   8   LDA $00CB
08:84F9  7E:24F9   8   8   STA $2132         ; One raw fixed-color write. No component-select bits are forced here.
08:84FC  7E:24FC   8   8   LDA $00CE
08:84FF  7E:24FF   8   8   STA $2109         ; BG3 screen base and size.
08:8502  7E:2502   8   8   LDA $00C7
08:8505  7E:2505   8   8   STA $210C         ; BG3/BG4 character base.
08:8508  7E:2508   8   8   JSR $25DC         ; Poll controllers. The helper returns both widths at sixteen.
```

### 08:850B

Restore byte widths and issue three short calls in WRAM.

Executed from `7E:250B` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:850B  7E:250B  16  16   SEP #$30          ; Narrow A and both indexes after input.
08:850D  7E:250D   8   8   JSR $25A1         ; Consume a pending VRAM request.
08:8510  7E:2510   8   8   JSR $253A         ; Consume a palette request even when no VRAM transfer ran.
08:8513  7E:2513   8   8   JSR $2564         ; Always publish six scroll words.
```

### 08:8516

Existing compare and context restoration.

Executed from `7E:2516` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8516  7E:2516   8   8   LDA #$80
08:8518  7E:2518   8   8   STA $4207
08:851B  7E:251B   8   8   STZ $4208
08:851E  7E:251E   8   8   LDX #$0E
08:8520  7E:2520   8   8   INC $1FDC         ; Increment the counter with byte wrap.
08:8523  7E:2523   8   8   LDA $1FDC
08:8526  7E:2526   8   8   AND #$01
08:8528  7E:2528   8   8   BEQ $08:852C      ; Even after increment selects $000E. Odd selects $00BE.
08:852A  7E:252A   8   8   LDX #$BE
08:852C  7E:252C   8   8   STX $4209
08:852F  7E:252F   8   8   STZ $420A
08:8532  7E:2532   8   8   REP #$30          ; Restore saved registers at word widths.
08:8534  7E:2534  16  16   PLY
08:8535  7E:2535  16  16   PLX
08:8536  7E:2536  16  16   PLD
08:8537  7E:2537  16  16   PLB
08:8538  7E:2538  16  16   PLA
08:8539  7E:2539  16  16   RTI               ; RTI would restore interrupted P and PC. The probe stops immediately before this instruction.
```

### 08:85A1

Runtime $7E:25A1, source file $0405A1.

Executed from `7E:25A1` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:85A1  7E:25A1   8   8   LDA $1FDD
08:85A4  7E:25A4   8   8   BEQ $08:85D5      ; When zero, return with Z set, no stores.
08:85A6  7E:25A6   8   8   STZ $1FDD         ; Clear the entire byte before programming the transfer.
08:85A9  7E:25A9   8   8   LDA #$84
08:85AB  7E:25AB   8   8   STA $2115         ; VMAIN=$84, increment after the high byte and use address remapping.
08:85AE  7E:25AE   8   8   REP #$20
08:85B0  7E:25B0  16   8   LDA #$6000
08:85B3  7E:25B3  16   8   STA $2116         ; VRAM word address $6000.
08:85B6  7E:25B6  16   8   LDA #$1801
08:85B9  7E:25B9  16   8   STA $4300         ; Mode one alternates the two ports beginning at $2118.
08:85BC  7E:25BC  16   8   LDA #$B000
08:85BF  7E:25BF  16   8   STA $4302         ; Source offset $B000.
08:85C2  7E:25C2  16   8   LDA #$007E
08:85C5  7E:25C5  16   8   STA $4304         ; Word write spans bank and length low. It also writes zero to $4305.
08:85C8  7E:25C8  16   8   LDA #$2800
08:85CB  7E:25CB  16   8   STA $4305         ; Write both length bytes, $2800.
08:85CE  7E:25CE  16   8   SEP #$20
08:85D0  7E:25D0   8   8   LDA #$01
08:85D2  7E:25D2   8   8   STA $420B         ; Trigger channel zero.
08:85D5  7E:25D5   8   8   RTS               ; On trigger B:A=$2801, N/Z clear. M8, X/Y, D, DBR and C/V preserved.
```

### 08:853A

Runtime $7E:253A, source file $04053A.

Executed from `7E:253A` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:853A  7E:253A   8   8   LDA $A1
08:853C  7E:253C   8   8   BEQ $08:8563      ; Return immediately for zero with Z set. This helper never reads or clears $A2.
08:853E  7E:253E   8   8   REP #$10
08:8540  7E:2540   8  16   STZ $2121         ; CGRAM address zero.
08:8543  7E:2543   8  16   STZ $4300         ; Mode zero.
08:8546  7E:2546   8  16   LDA #$22
08:8548  7E:2548   8  16   STA $4301         ; One port at $2122.
08:854B  7E:254B   8  16   LDY #$0300
08:854E  7E:254E   8  16   STY $4302         ; Source $00:0300.
08:8551  7E:2551   8  16   STZ $4304
08:8554  7E:2554   8  16   LDY #$0200
08:8557  7E:2557   8  16   STY $4305         ; Length $0200 bytes.
08:855A  7E:255A   8  16   LDA #$01
08:855C  7E:255C   8  16   STA $420B         ; Trigger channel zero.
08:855F  7E:255F   8  16   STZ $A1           ; Clear only $A1, after the trigger.
08:8561  7E:2561   8  16   SEP #$10
08:8563  7E:2563   8   8   RTS               ; On trigger A low=1, N/Z clear, Y truncated to zero by SEP. X, B, D, DBR and C/V preserved.
```

### 08:8564

Runtime $7E:2564, source file $040564.

Executed from `7E:2564` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8564  7E:2564   8   8   LDA $B5           ; No request gate. Low byte first.
08:8566  7E:2566   8   8   STA $210D
08:8569  7E:2569   8   8   LDA $B6
08:856B  7E:256B   8   8   STA $210D         ; High byte to the same port.
08:856E  7E:256E   8   8   LDA $B7
08:8570  7E:2570   8   8   STA $210E         ; BG1 vertical.
08:8573  7E:2573   8   8   LDA $B8
08:8575  7E:2575   8   8   STA $210E
08:8578  7E:2578   8   8   LDA $B9
08:857A  7E:257A   8   8   STA $210F         ; BG2 horizontal.
08:857D  7E:257D   8   8   LDA $BA
08:857F  7E:257F   8   8   STA $210F
08:8582  7E:2582   8   8   LDA $BB
08:8584  7E:2584   8   8   STA $2110         ; BG2 vertical.
08:8587  7E:2587   8   8   LDA $BC
08:8589  7E:2589   8   8   STA $2110
08:858C  7E:258C   8   8   LDA $BD
08:858E  7E:258E   8   8   STA $2111         ; BG3 horizontal.
08:8591  7E:2591   8   8   LDA $BE
08:8593  7E:2593   8   8   STA $2111
08:8596  7E:2596   8   8   LDA $BF
08:8598  7E:2598   8   8   STA $2112         ; BG3 vertical.
08:859B  7E:259B   8   8   LDA $C0
08:859D  7E:259D   8   8   STA $2112
08:85A0  7E:25A0   8   8   RTS               ; A low and N/Z reflect the high byte of BG3 Y. B, indexes, widths, D, DBR, C and V survive.
```

## Sources

- `docs/parity/native-code/x3/x3-shared-008669.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-0088a2.md`
- `docs/parity/native-code/x3/x3-service-7e2043.md`
- `XSharp/Engine/Demos/X3StageOpening.cs`
- `XSharp/Engine/Demos/PairedMovieClock.cs`

## Open questions

- Regression. Execute the real boot copy, input reader and alternate IRQ through the restore preceding RTI. Exercise all request combinations, both parity paths including wrap from $FF, stale $A2 and distinct values for every scroll byte. Check every channel write, request clear order, restored context and timer pair.
- PairedMovieClock and X3StageOpening count admitted inputs and transition work. A wait on $1FDD requires an odd IRQ or explicit software clear. An even IRQ raises the scheduler-ready byte while leaving both transfers pending. No fixed equivalence to one imported input is established.
- The probes do not emulate DMA, display blanking windows, interrupt preemption or the RTI frame. Capture those separately to test timing and actual pixels.

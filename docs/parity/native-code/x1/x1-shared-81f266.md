# X1 — RT-55J claw and ten live links before and during defeat

X1 USA v1.0, $81:F266 at headerless file offset $00F266. Each of the ten small objects holds both the claw address and the enemy address. The same slots request 480 divisions across 48 visits. On the second hit they abandon interpolation before the claw enters its own release phase.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Link direct page | +$0B | 1 | One-based ordinal. | `81:F238` |
| Link direct page | +$0C | 2 | Claw address. | `81:F1DD`, `81:F211`, `81:F21B`, `81:F225` |
| Link direct page | +$1A | 2 | Enemy address until defeat, then horizontal velocity. | `81:F20B`, `81:F290` |
| Link direct page | +$1C | 2 | Span and placement scratch, then vertical velocity. | `81:F234`, `81:F260`, `81:F26E`, `81:F299` |
| Link direct page | +$05 | 2 | Link X. | `81:F278` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:F1E6` | `EC F1` | `81` | `81:F1EC` | `81:F1E3` | Initialize. |
| `81:F1E8` | `09 F2` | `81` | `81:F209` | `81:F1E3` | Linked. |
| `81:F1EA` | `A9 F2` | `81` | `81:F2A9` | `81:F1E3` | Free motion. |
| `81:CDE5` | `58 83 82` | encoded | `82:8358` | `81:CDE4` | Find a claw slot. |
| `81:B116` | `D3 82 82` | encoded | `82:82D3` | `81:B115` | Find a link slot. |
| `81:F283` | `86 90 84` | encoded | `84:9086` | `81:F282` | Horizontal draw. |
| `81:F293` | `86 90 84` | encoded | `84:9086` | `81:F292` | Vertical draw. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:CDE4

Claw request on 1057, X already a word.

```asm
; Source    M   X   Instruction       Interpretation
81:CDE4   8  16   JSL $828358
81:CDE8   8  16   BNE $81:CE14      ; The first slot succeeds.
81:CDEA   8  16   INC $0000,X
81:CDED   8  16   LDA #$07
81:CDEF   8  16   STA $000A,X       ; Selector seven.
81:CDF2   8  16   STZ $000B,X
81:CDF5   8  16   STZ $0028,X
81:CDF8   8  16   JSR $CF38
81:CDFB   8  16   REP #$20
81:CDFD  16  16   LDA $08
81:CDFF  16  16   CLC
81:CE00  16  16   ADC #$000B        ; Place eleven pixels lower.
81:CE03  16  16   STA $0008,X
81:CE06  16  16   LDA $05
81:CE08  16  16   STA $0005,X
81:CE0B  16  16   TDC
81:CE0C  16  16   STA $000C,X       ; Parent $0E68.
81:CE0F  16  16   SEP #$30
81:CE11   8   8   INC $39           ; Enable the guard skip.
81:CE13   8   8   RTS
```

### 81:B112

First link ordinal.

```asm
; Source    M   X   Instruction       Interpretation
81:B112   8   8   LDA #$01
81:B114   8   8   PHA               ; Preserve the byte across allocation.
```

### 81:B115

Successful link series.

```asm
; Source    M   X   Instruction       Interpretation
81:B115   8  16   JSL $8282D3
81:B119   8  16   BNE $81:B146
81:B11B   8  16   INC $0000,X
81:B11E   8  16   LDA #$0D
81:B120   8  16   STA $000A,X       ; Small selector $0D.
81:B123   8  16   REP #$20
81:B125  16  16   LDA $05
81:B127  16  16   STA $0005,X
81:B12A  16  16   LDA $08
81:B12C  16  16   STA $0008,X
81:B12F  16  16   TDC
81:B130  16  16   STA $000C,X       ; Claw $1428.
81:B133  16  16   LDA $0C
81:B135  16  16   STA $001A,X       ; Enemy $0E68.
81:B138  16  16   SEP #$20
81:B13A   8  16   PLA
81:B13B   8  16   STA $000B,X       ; Ordinal one through ten.
81:B13E   8  16   INC A
81:B13F   8  16   CMP #$0B
81:B141   8  16   BCC $81:B114      ; Use ten successful slots here.
81:B143   8  16   SEP #$10
81:B145   8   8   RTS
```

### 81:F1DB

Read the claw facing and dispatch.

```asm
; Source    M   X   Instruction       Interpretation
81:F1DB   8   8   LDY #$11
81:F1DD   8   8   LDA ($0C),Y       ; Read through the claw pointer.
81:F1DF   8   8   STA $11
81:F1E1   8   8   LDX $01
81:F1E3   8   8   JMP ($F1E6,X)     ; Three phases.
```

### 81:F209

Check enemy defeat before claw existence.

```asm
; Source    M   X   Instruction       Interpretation
81:F209   8   8   LDY #$37
81:F20B   8   8   LDA ($1A),Y       ; Read enemy +$37 through the second pointer.
81:F20D   8   8   BNE $81:F280      ; All ten take this branch on 1106.
81:F20F   8   8   LDY #$00
81:F211   8   8   LDA ($0C),Y       ; Otherwise require a live claw.
81:F213   8   8   BNE $81:F219
```

### 81:F219

Follow a live claw.

```asm
; Source    M   X   Instruction       Interpretation
81:F219   8   8   LDY #$37
81:F21B   8   8   LDA ($0C),Y       ; Test claw +$37.
81:F21D   8   8   BNE $81:F223
81:F21F   8   8   JSL $848EEA
81:F223   8   8   REP #$30
81:F225  16  16   LDX $0C
81:F227  16  16   LDA $0031,X       ; Fixed shoulder coordinate.
81:F22A  16  16   SEC
81:F22B  16  16   SBC $0005,X       ; Subtract current claw X.
81:F22E  16  16   BCS $81:F234      ; The sampled arm extends left.
```

### 81:F234

Form ordinal times span.

```asm
; Source    M   X   Instruction       Interpretation
81:F234  16  16   STA $1C
81:F236  16  16   SEP #$10
81:F238  16   8   LDX $0B           ; Byte index one through ten.
81:F23A  16   8   DEX
81:F23B  16   8   BEQ $81:F242
81:F23D  16   8   CLC
81:F23E  16   8   ADC $1C           ; Repeated word addition.
81:F240  16   8   BRA $81:F23A
```

### 81:F242

Request a quotient and start the left-facing placement.

```asm
; Source    M   X   Instruction       Interpretation
81:F242  16   8   STA $4204         ; Dividend is a word.
81:F245  16   8   LDX #$0A
81:F247  16   8   STX $4206         ; Divisor is a byte.
81:F24A  16   8   REP #$10
81:F24C  16  16   LDX $0C
81:F24E  16  16   LDA $10
81:F250  16  16   ASL A
81:F251  16  16   ASL A
81:F252  16  16   BCS $81:F259      ; Carry from the facing bit.
81:F254  16  16   LDA #$000A        ; Positive ten on this side.
81:F257  16  16   BRA $81:F25C
```

### 81:F25C

Read the quotient as a word.

```asm
; Source    M   X   Instruction       Interpretation
81:F25C  16  16   CLC
81:F25D  16  16   ADC $0031,X       ; Base equals 1630 plus ten.
81:F260  16  16   STA $1C
81:F262  16  16   LDA $10
81:F264  16  16   ASL A
81:F265  16  16   ASL A
81:F266  16  16   LDA $4214         ; Read the unsigned quotient. LDA preserves the facing carry.
81:F269  16  16   BCS $81:F275
81:F26B  16  16   TAX
81:F26C  16  16   LDA $1C
81:F26E  16  16   STX $1C
81:F270  16  16   SEC
81:F271  16  16   SBC $1C           ; Subtract the quotient from the base.
81:F273  16  16   BRA $81:F278
```

### 81:F278

Commit X.

```asm
; Source    M   X   Instruction       Interpretation
81:F278  16  16   STA $05           ; Retain Y 426.
81:F27A  16  16   SEP #$30
81:F27C   8   8   JML $8280B4
```

### 81:F280

Switch each link into free motion.

```asm
; Source    M   X   Instruction       Interpretation
81:F280   8   8   REP #$20
81:F282  16   8   JSL $849086       ; Roll the horizontal component.
81:F286  16   8   AND #$07FF
81:F289  16   8   LSR A
81:F28A  16   8   BCC $81:F290      ; Choose its sign from bit zero.
81:F28C  16   8   EOR #$FFFF
81:F28F  16   8   INC A
81:F290  16   8   STA $1A           ; Replace the old enemy pointer.
81:F292  16   8   JSL $849086
81:F296  16   8   AND #$07FF
81:F299  16   8   STA $1C           ; Vertical speed from the low eleven bits.
81:F29B  16   8   SEP #$20
81:F29D   8   8   LDA #$40
81:F29F   8   8   STA $1E           ; Vertical decrement 64.
81:F2A1   8   8   LDA #$04
81:F2A3   8   8   STA $01           ; Phase four.
81:F2A5   8   8   JML $8280B4
```

## Sources

- `docs/parity/native-code/x1/x1-event-1d.md`
- `docs/parity/native-code/x1/x1-shared-81cc0c.md`
- `docs/parity/native-code/x1/x1-shared-81cd5c.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-0d.md`
- `docs/parity/native-code/x1/x1-pool-f6a5-04.md`
- `docs/parity/native-code/x1/x1-service-84a4ab.md`
- `docs/parity/native-code/x1/x1-life-cycle.md`
- `docs/parity/native-code/x1/x1-actor-18.md`
- `docs/parity/native-code/x1/x1-pool-f336-0d.md`
- `tools/parity/test_x1_chameleon_axemax.py`
- `tools/parity/test_x1_sky_claw_capture.py`
- `tools/parity/test_x1_rt55j.py`
- `tools/parity/native_x1_cave.py`
- `docs/levels/x1-chameleon-arena.md`
- `tools/parity/test_x1_cave_body.py`

## Open questions

- Use stage 02 checkpoint zero with Body already owned, maximum health 32, the full-health command enabled and one spare. Use the foreground, READY and player windows from test_x1_chameleon_axemax. Execute the reset seed store. Hold right from visit 175 through 250, then align once in the upper corridor with player (1510,431) and camera (1278,256), before marker 23. The route to this alignment and acquisition are open. Visit numbers count scheduler calls. Omit cartridge operations, interrupts, concurrent uploads and presentation.
- Right through 369, idle through 769, right through 828, left through 879, right through 882. Start the four-visit attack commands on 883 and 1085. Jump from 1038 through 1082, adding right through 1060. Otherwise idle until 1858. Use the separate fall suffix at $81:8542 after stopping at $81:8526 on visit 1061, retaining WRAM and the CPU return stack.
- For all ten links, supply only each quotient requested at $81:F266, with no timing model. For allocated effects stop at $84:A46D and enter $84:A484 independently with the same WRAM and CPU return stack. Do not supply the external read or counter update. The probe rejects any reader of that effect counter. Group requests from $87:FC19 and $83:FE15 are recorded and the loading work omitted.
- The claw is admitted at (1666,426). On 1059 the player is at (1627,376) and claw at (1624,426). For each slot from $1968 through $1A88 in steps of 32, X equals 1640 minus the integer quotient of ordinal times (1630 minus claw X) over ten. The span holds at 54 from 1069 through 1105. No quotient requests on 1106. All ten links enter phase four on that visit. Claw phase sixteen follows on 1107 and the slot is clear on 1128.
- Only the leftward extension and this particular allocation pressure are measured. Hardware division latency and the opposite orientation remain open.

# X1 — A scan starts between two consecutive pellet checks

X1 USA v1.0, $82:B1F2 at headerless file offset $0131F2. The proposal reserves bit six on visit 690. Setup and a two-HP loss occur on 691 before the next scan substep on 692. The cleanup on 784 restores the original staging word seven scheduler visits before defeat.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$03 | 1 | Scan substep. | `82:B146`, `82:B1B6`, `82:B221` |
| Actor direct page | +$12 | 2 | Vertical extent. | `82:B1CE`, `82:B1DB` |
| Low WRAM | $0300 | 2 | Request staging before, during and after the scan. | `82:B1EA`, `82:B401`, `82:B406` |
| Low WRAM | $1F2C | 1 | Scan reservation. | `82:B3F7` |
| Low WRAM | $0BCF | 1 | Player HP byte at setup and cleanup. | `82:B1DF`, `82:B3FA` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `82:B1A6` | `B4 B1` | `82` | `82:B1B4` | `82:B148` | Initial setup. |
| `82:B1A8` | `F5 B1` | `82` | `82:B1F5` | `82:B148` | Second substep. |
| `82:B1AA` | `24 B2` | `82` | `82:B224` | `82:B148` | Extend the scan. |
| `82:B1F3` | `19 B4` | `82` | `82:B419` | `82:B1F2` | Build edges after setup. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 82:B13B

The middle component is still present.

```asm
; Source    M   X   Instruction       Interpretation
82:B13B   8   8   LDA $29
82:B13D   8   8   BNE $82:B146      ; Follow the nonzero gate on this run.
```

### 82:B146

Run the substep before choosing an edge buffer.

```asm
; Source    M   X   Instruction       Interpretation
82:B146   8   8   LDX $03
82:B148   8   8   JSR ($B1A6,X)     ; Even byte offsets index the substep table.
82:B14B   8   8   PHB
82:B14C   8   8   REP #$30          ; Widen the accumulator and both indices.
82:B14E  16  16   LDA $17           ; Test the whole selector word.
82:B150  16  16   BNE $82:B178
```

### 82:B1B4

First substep while player HP is nonzero.

```asm
; Source    M   X   Instruction       Interpretation
82:B1B4   8   8   LDA #$02
82:B1B6   8   8   STA $03           ; Choose the second substep for the next scheduler visit.
82:B1B8   8   8   INC $0AA1         ; Activate first descriptor.
82:B1BB   8   8   INC $0AA8         ; Activate second descriptor.
82:B1BE   8   8   STZ $17           ; Only the low selector byte is cleared here.
82:B1C0   8   8   STZ $3A
82:B1C2   8   8   REP #$20
82:B1C4  16   8   LDA #$FF80
82:B1C7  16   8   STA $1A           ; Both slopes start at negative 128.
82:B1C9  16   8   STA $1C
82:B1CB  16   8   LDA #$0002
82:B1CE  16   8   STA $12           ; Initial extent two.
82:B1D0  16   8   LDA $08
82:B1D2  16   8   SEC
82:B1D3  16   8   SBC #$0020
82:B1D6  16   8   SEC
82:B1D7  16   8   SBC $1E50         ; Subtract the camera top.
82:B1DA  16   8   CLC
82:B1DB  16   8   ADC $12
82:B1DD  16   8   STA $0F           ; 633 minus 32 minus 505 plus two gives 98.
82:B1DF  16   8   LDA $0BCF
82:B1E2  16   8   AND #$007F        ; Low seven player HP bits are 16.
82:B1E5  16   8   BEQ $82:B1ED
82:B1E7  16   8   LDA #$231D
82:B1EA  16   8   STA $0300         ; Set word $231D before testing the pellet.
82:B1ED  16   8   SEP #$20
82:B1EF   8   8   INC $00A1
82:B1F2   8   8   JMP $B419         ; Enter the edge calculations. The next substep has a separate dispatch.
```

### 82:B1F5

The following scheduler call reaches the control writes.

```asm
; Source    M   X   Instruction       Interpretation
82:B1F5   8   8   LDA #$88
82:B1F7   8   8   STA $2123         ; First control write on 692. This address is absent on 691.
82:B1FA   8   8   STA $00C6         ; Matching shadow.
82:B1FD   8   8   LDA #$08
82:B1FF   8   8   STA $2124
82:B202   8   8   STA $00C7         ; Second shadow.
82:B205   8   8   STZ $2125
82:B208   8   8   STZ $00C8
82:B20B   8   8   STZ $212A
82:B20E   8   8   STZ $212B
82:B211   8   8   LDA #$07
82:B213   8   8   STA $212E
82:B216   8   8   STA $00CE         ; Record the mask.
82:B219   8   8   STZ $212F
82:B21C   8   8   STZ $00CF
82:B21F   8   8   LDA #$04
82:B221   8   8   STA $03           ; Next substep four.
82:B223   8   8   RTS
```

### 82:B3E3

Clear the reservation before the last pellet arrives.

```asm
; Source    M   X   Instruction       Interpretation
82:B3E3   8   8   STZ $0AA1         ; Disable the first descriptor.
82:B3E6   8   8   STZ $0AA8         ; Disable the second descriptor.
82:B3E9   8   8   STZ $2123
82:B3EC   8   8   STZ $00C6
82:B3EF   8   8   STZ $2124
82:B3F2   8   8   STZ $00C7
82:B3F5   8   8   LDA #$40
82:B3F7   8   8   TRB $1F2C         ; Clear bit six on 784.
82:B3FA   8   8   LDA $0BCF
82:B3FD   8   8   AND #$7F
82:B3FF   8   8   BEQ $82:B40C      ; A live player permits the staging reset.
82:B401   8   8   STZ $0300         ; Low byte zero.
82:B404   8   8   LDA #$28
82:B406   8   8   STA $0301         ; High byte $28.
82:B409   8   8   INC $00A1         ; Advance the request count.
82:B40C   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-actor-21.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-16.md`
- `docs/parity/native-code/x1/x1-pool-f336-0c.md`
- `docs/parity/native-code/x1/x1-actor-28.md`
- `docs/parity/native-code/x1/x1-actor-4b.md`
- `docs/parity/native-code/x1/x1-shared-82e3ff.md`
- `docs/parity/native-code/x1/x1-service-84a4ab.md`
- `tools/parity/test_x1_chameleon_axemax.py`
- `tools/parity/test_x1_sky_claw_capture.py`
- `tools/parity/test_x1_cave_path.py`
- `tools/parity/test_x1_anglerge.py`
- `tools/parity/test_x1_anglerge_window.py`
- `tools/parity/native_x1_stage01_columns.py`
- `tools/parity/test_x1_launch_course.py`

## Open questions

- Stage 01 checkpoint one. Use the foreground, player and READY setup of test_x1_chameleon_axemax. Execute the reset seed store. Starting on visit 175, supply controller words and consume the queues. Retain the camera, terrain, scan cursor, HP, inventory, actors and draws through visit 2419. There is no real-time interrupt, device feedback, concurrent transfer, scanline or display model.
- Walk right through 329 with jump from 288 through 325. Press shot on 357, 364 and 371. From 376 through 925 press right only with integer X below 4322 and shoot every tenth visit with remainder two. Leave the miniboss with sixteen player HP.
- Use the action and facing windows from the Sky Claw test and the fall suffix at $81:8542 on the listed falls. Retain the stack and WRAM over independent contact and effect suffixes at $84:9D23 and $84:A484. Omit the external reads and local counter updates. Four contacts and sixteen effects cannot set the sign bit from zero. Only $80:9A75 and $82:E416 may consult the respective counters.
- A11 and A12 in docs/parity/cloud-reviews/field-reports-2026-12-27.md. Source comparison to XSharp master 999a448e642383ac27becbd99b747a622864db12 under XSharp.Objects.X1. X1Anglerge.Attacks.cs Scan models the phase changes. Only CPU writes, shadow values and their order are at issue here. Detection with a different player path, transfer timing and interrupt concurrency remain separate.

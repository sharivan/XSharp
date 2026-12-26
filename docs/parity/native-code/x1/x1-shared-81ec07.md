# X1 — Stage 09 timed door command order and stack on closure

X1 USA v1.0, $81:EC07 at headerless file offset $00EC07. Both argument loads missing between the reviewed branches in x1-pool-f336-15 feed the same CPU queue service. With the signal already high, opening submits once on visit 44 and closing once on visit 118. The final return on visit 202 discards the local state call and leaves the bank $80 long return intact. These counts include initialization.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D = current type-zero slot, $1628 in the probes | +$01 | 1 | Door state byte, distinct from the co-located selector seven. | `81:EC1D` |
| D = current type-zero slot, $1628 in the probes | +$02 | 1 | Remaining eligible hold visits. | `81:EC17` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F360` | `C5 F3` | `80` | `80:F3C5` | `80:D358` | Selector $15. |
| `80:F3C6` | `A8 EB 81` | encoded | `81:EBA8` | `80:F3C5` | Enter the handler with D unchanged. |
| `81:EC0A` | `CD 88 80` | encoded | `80:88CD` | `81:EC09` | Queue with zero auxiliary byte. Resume at $81:EC0D, which reloads +$0F. |
| `81:EC22` | `CD 88 80` | encoded | `80:88CD` | `81:EC21` | Publish the second request. |
| `81:EC37` | `2C E8` | `81` | `81:E82C` | `81:EC36` | Write six closed map words and request six corresponding transfers. |
| `81:EC3A` | `98 83 82` | encoded | `82:8398` | `81:EC39` | Release without touching the latch. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D358

Type zero, at the tail of $80:D344. D is the $30-byte slot, DBR $86, binary mode and byte registers. X is twice the selector.

```asm
; Source    M   X   Instruction       Interpretation
80:D358   8   8   JMP ($F336,X)     ; Program bank $80, local bridge table.
```

### 80:F3C5

The selected long call returns to this RTS.

```asm
; Source    M   X   Instruction       Interpretation
80:F3C5   8   8   JSL $81EBA8       ; Enter the handler with D unchanged.
80:F3C9   8   8   RTS
```

### 81:EC05

Opening, inside the $81:EBAA short call. After $84:8EEA the marker was negative and its high bit was consumed. A holds +$0F AND $7F.

```asm
; Source    M   X   Instruction       Interpretation
81:EC05   8   8   BEQ $81:EC0D      ; Z set skips the request. Either route still tests the independent end bit.
81:EC07   8   8   LDA #$40          ; Byte payload $40. The value is independent of the nonzero opening flag.
81:EC09   8   8   JSL $8088CD       ; Queue with zero auxiliary byte. Resume at $81:EC0D, which reloads +$0F.
```

### 81:EC17

Hold, the second argument load. The 63 nonzero results repeatedly restart selector one without advancing it.

```asm
; Source    M   X   Instruction       Interpretation
81:EC17   8   8   DEC $02           ; Byte countdown starts at 64.
81:EC19   8   8   BNE $81:EC26      ; Branch on Z clear to $81:EC26. Only the zero result selects closing.
81:EC1B   8   8   LDA #$08
81:EC1D   8   8   STA $01           ; Select state eight before publishing.
81:EC1F   8   8   LDA #$40          ; Load the same byte as opening without a marker test.
81:EC21   8   8   JSL $8088CD       ; Publish the second request.
81:EC25   8   8   RTS               ; RTS resumes the $81:EBAD presentation tail.
```

### 81:EC36

Final closure in x1-pool-f336-15, repeated to explain the observed stack.

```asm
; Source    M   X   Instruction       Interpretation
81:EC36   8   8   JSR $E82C         ; Write six closed map words and request six corresponding transfers.
81:EC39   8   8   JSL $828398       ; Release without touching the latch.
81:EC3D   8   8   PLA               ; Discard the two-byte return to the presentation tail, low byte first.
81:EC3E   8   8   PLA
81:EC3F   8   8   RTL               ; The next stacked address is $80:F3C8. RTL would resume at $80:F3C9.
```

## Sources

- `docs/parity/native-code/x1/x1-pool-f336-15.md`
- `docs/parity/native-code/x1/x1-boss-door.md`
- `docs/parity/native-code/x1/x1-service-8088cd.md`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp/Engine/Entities/Objects/BossDoor.cs`
- `docs/levels/x1-09-event-writer.md`
- `tools/parity/native_placements.py`
- `tools/parity/native_layouts.py`
- `tools/parity/test_x1_bank81_effects.py`

## Open questions

- Regression case. Load the original $85:9E2C placement and foreground. Pre-set $1F3F, then count dispatches from admission. Opening edits the left column before the right on visit 2. The CPU producer runs on 44 and 118. The hold is entered on 54. Closed map pairs are written by row on 202. At $81:EC3F the stack pointer is $01FC and the three-byte return frame remains intact.
- MMXCoreLoader exports the ordinary type-zero $07 door. Its overlapping placement alone does not verify the separate $15 hold, two command sites and asymmetric map write order. Compare the host room script and door as two potential event owners before adding another entity.
- The test supplies the nonzero latch and omits competing slots. The actual writer's timing and transfer delivery remain open. Only the CPU-side command records are examined. The probe stops before the nonlocal RTL and makes no claim about X2 or X3 door protocols.

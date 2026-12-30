# X1 — Return through the lower cave with a live release flag

X1 USA v1.0, $83:EF38 at headerless file offset $01EF38. Walking left after the room release reaches the lower scanner and producer through camera follow. One marker activates before the other. The producer then retires without rolling, and both markers remain claimed while the scanner survives. The same player reaches the pit death test.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1F3F | 1 | Per-life suppression, tested before the camera. | `83:EF35` |
| Low WRAM | $1E50 | 2 | Camera top. | `83:EF52` |
| Low WRAM | $0BCF | 1 | Player health. | `80:9AC2` |
| Low WRAM | $00D3 | 1 | Scheduler phase. | `80:9AC9` |
| Producer direct page | +$0B | 1 | Previous offset. | `83:EF77`, `83:EFBC`, `83:EFC0` |
| Producer direct page | +$1A | 1 | Thirty-visit timer. | `83:EF7B`, `83:EFAE`, `83:EFB4` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `83:EF69` | `6D EF` | `83` | `83:EF6D` | `83:EF5E` | Producer initialization. |
| `83:EF6B` | `AE EF` | `83` | `83:EFAE` | `83:EF5E` | Producer update. |
| `83:EF66` | `98 83 82` | encoded | `82:8398` | `83:EF65` | Remove the active slot. |
| `83:EF72` | `86 90 84` | encoded | `84:9086` | `83:EF71` | Initialize offset. |
| `83:EFB7` | `86 90 84` | encoded | `84:9086` | `83:EFB6` | Draw a new offset. |
| `83:EFC9` | `A0 90 84` | encoded | `84:90A0` | `83:EFC8` | Sample material. |
| `83:EFD1` | `21 83 82` | encoded | `82:8321` | `83:EFD0` | Find a regular actor. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 83:EF35

Producer first checks the room flag. A retry control reaches the following camera tests.

```asm
; Source    M   X   Instruction       Interpretation
83:EF35   8   8   LDA $1F3F
83:EF38   8   8   BNE $83:EF65      ; Any nonzero value goes directly to removal.
83:EF3A   8   8   REP #$20
83:EF3C  16   8   LDA $1E4D
83:EF3F  16   8   CMP #$0440        ; Left bound 1088.
83:EF42  16   8   BCC $83:EF61
83:EF44  16   8   CMP #$0CA0        ; Right bound 3232 is exclusive.
83:EF47  16   8   BCS $83:EF61
83:EF49  16   8   AND #$FFF0
83:EF4C  16   8   CLC
83:EF4D  16   8   ADC #$0088        ; Use camera X rounded down to 16, plus 136.
83:EF50  16   8   STA $05
83:EF52  16   8   LDA $1E50
83:EF55  16   8   CMP #$0140        ; Camera top must reach 320.
83:EF58  16   8   BCC $83:EF61
83:EF5A  16   8   SEP #$20
83:EF5C   8   8   LDX $01
83:EF5E   8   8   JMP ($EF69,X)     ; Only a surviving producer dispatches.
```

### 83:EF65

Return from the upper room.

```asm
; Source    M   X   Instruction       Interpretation
83:EF65   8   8   JML $828398       ; Drop the slot with no marker release.
```

### 83:EF6D

Unrestricted first visit after retry.

```asm
; Source    M   X   Instruction       Interpretation
83:EF6D   8   8   LDA #$02
83:EF6F   8   8   STA $01
83:EF71   8   8   JSL $849086       ; Initial draw.
83:EF75   8   8   AND #$F0
83:EF77   8   8   STA $0B           ; Keep only the high nibble.
83:EF79   8   8   LDA #$1E
83:EF7B   8   8   STA $1A           ; Thirty includes the first update.
83:EF7D   8   8   REP #$10
```

### 83:EFAE

Periodic draw after the retry control.

```asm
; Source    M   X   Instruction       Interpretation
83:EFAE   8   8   DEC $1A
83:EFB0   8   8   BNE $83:EFFD      ; First visit returns with 29.
83:EFB2   8   8   LDA #$1E
83:EFB4   8   8   STA $1A
83:EFB6   8   8   JSL $849086
83:EFBA   8   8   AND #$F0
83:EFBC   8   8   CMP $0B
83:EFBE   8   8   BEQ $83:EFB6      ; Repeat the draw on equality.
83:EFC0   8   8   STA $0B
83:EFC2   8   8   STA $29
83:EFC4   8   8   LDA #$20
83:EFC6   8   8   STA $2A
83:EFC8   8   8   JSL $8490A0       ; Inspect the selected position.
83:EFCC   8   8   CMP #$34
83:EFCE   8   8   BCS $83:EFFD
83:EFD0   8   8   JSL $828321       ; Only then ask for a regular slot.
```

### 80:9AC2

The same player falls out of the lower cave.

```asm
; Source    M   X   Instruction       Interpretation
80:9AC2   8   8   LDA $0BCF         ; Test the full health byte.
80:9AC5   8   8   BNE $80:9AE2
80:9AC7   8   8   LDA #$06
80:9AC9   8   8   STA $D3           ; Switch to the death wait.
80:9ACB   8   8   REP #$20
80:9ACD  16   8   STZ $0BDE
80:9AD0  16   8   STZ $0BE0
80:9AD3  16   8   STZ $0BE2         ; Last store before the unmodeled external access.
```

### 80:9ADF

Independent scheduler return.

```asm
; Source    M   X   Instruction       Interpretation
80:9ADF  16   8   SEP #$20          ; Return to byte accumulator.
80:9AE1   8   8   RTS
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
- After the release, hold left through 2051 and then idle. Separate fall suffixes occur on visits 1972, 2027 and 2053. No further position or camera alignment until the independent scanner control after the second READY sequence.
- The scanner activates in $0E68 on 1983 and advances to phase six. On 1985 item $1628 carries selector thirteen with marker $FA66. On 1986 the camera is (1313,349), the item is clear and $7E:FA66 is still one. The producer never reaches the periodic draw before death. The player falls from (1351,1020) to (1351,1026), health zero with action twelve on visit 2109. Stop at $80:9AD6 and observe the separate return at $80:9ADF without an external read or increment.
- A08 in docs/parity/cloud-reviews/field-reports-2026-12-27.md. Source comparison to XSharp master 999a448e642383ac27becbd99b747a622864db12, XSharp.Objects.X1/X1CaveControllers.cs and XSharp.Tests/X1CaveTests.cs. X1CaveGenerator.CanSpawnFromProximity checks suppression before spawning. The native marker claim and brief live slot are observable even though both approaches prevent falling rocks. This does not establish a visible difference on screen.

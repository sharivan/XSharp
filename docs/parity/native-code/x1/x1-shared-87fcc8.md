# X1 — Six exit rows and the actual per-life release point

X1 USA v1.0, $87:FCC8 at headerless file offset $03FCC8. The 535-visit delay begins after the deferred ownership check. Each row first issues a foreground command, then requests a centered effect and up to eight small fragments. Two rows fail to get all eight in the live pool. The room keeps its final delay and sets the suppression flag only on expiration.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1F3F | 1 | Bit zero suppresses the cave producer. | `87:FCC8` |
| Low WRAM | $1E6E | 2 | Restored bottom target. | `87:FCDF` |
| Room direct page | +$04 | 1 | Remaining row count and command. | `87:FC68`, `87:FC85` |
| Room direct page | +$07 | 1 | Delay for each row and the final countdown. | `87:FC64`, `87:FC83`, `87:FC8F`, `87:FCC2` |
| Room direct page | +$08 | 2 | Current effect Y. | `87:FC77`, `87:FC7D`, `87:FCB5` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `87:FC6B` | `00 80 84` | encoded | `84:8000` | `87:FC6A` | Exit row. |
| `87:FC6F` | `AB A4 84` | encoded | `84:A4AB` | `87:FC6E` | Centered request. |
| `87:FC73` | `92 FC` | `87` | `87:FC92` | `87:FC72` | Fragment series. |
| `87:FC95` | `D3 82 82` | encoded | `82:82D3` | `87:FC94` | Find a small slot. |
| `87:FCA3` | `86 90 84` | encoded | `84:9086` | `87:FCA2` | Draw only on success. |
| `87:FCE3` | `98 83 82` | encoded | `82:8398` | `87:FCE2` | Clear active room. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 87:FC64

Room phase twelve.

```asm
; Source    M   X   Instruction       Interpretation
87:FC64   8   8   DEC $07
87:FC66   8   8   BNE $87:FC91
87:FC68   8   8   LDA $04           ; Remaining row count is the command.
87:FC6A   8   8   JSL $848000       ; Apply the foreground operation first.
87:FC6E   8   8   JSL $84A4AB       ; Request the centered effect.
87:FC72   8   8   JSR $FC92         ; Try eight fragments.
87:FC75   8   8   REP #$20
87:FC77  16   8   LDA $08
87:FC79  16   8   CLC
87:FC7A  16   8   ADC #$0020        ; Next row is 32 pixels below.
87:FC7D  16   8   STA $08
87:FC7F  16   8   SEP #$20
87:FC81   8   8   LDA #$14
87:FC83   8   8   STA $07           ; Twenty-visit interval.
87:FC85   8   8   DEC $04
87:FC87   8   8   BNE $87:FC91      ; Continue while any rows remain.
87:FC89   8   8   LDA #$0E
87:FC8B   8   8   STA $01
87:FC8D   8   8   LDA #$FF
87:FC8F   8   8   STA $07           ; Replace the last interval with 255.
87:FC91   8   8   RTL
```

### 87:FC92

Fragment loop initializer.

```asm
; Source    M   X   Instruction       Interpretation
87:FC92   8   8   LDY #$07          ; Byte Y starts at seven.
```

### 87:FC94

Fragment allocation. Later iterations use word indices.

```asm
; Source    M   X   Instruction       Interpretation
87:FC94   8  16   JSL $8282D3
87:FC98   8  16   BNE $87:FCBF      ; Nonzero ends the loop early on rows five and six.
87:FC9A   8  16   INC $0000,X       ; Only successful allocations reach this instruction.
87:FC9D   8  16   LDA #$2B
87:FC9F   8  16   STA $000A,X       ; Small selector $2B.
87:FCA2   8  16   JSL $849086
87:FCA6   8  16   AND #$03
87:FCA8   8  16   CLC
87:FCA9   8  16   ADC #$C4          ; Choose $C4 through $C7.
87:FCAB   8  16   STA $000B,X
87:FCAE   8  16   REP #$20
87:FCB0  16  16   LDA $05
87:FCB2  16  16   STA $0005,X
87:FCB5  16  16   LDA $08
87:FCB7  16  16   STA $0008,X       ; Publish at the current row before advancing Y.
87:FCBA  16  16   SEP #$20
87:FCBC   8  16   DEY
87:FCBD   8  16   BPL $87:FC94      ; Successful countdown from seven through zero.
87:FCBF   8  16   SEP #$10
87:FCC1   8   8   RTS
```

### 84:A4AB

Centered effect request.

```asm
; Source    M   X   Instruction       Interpretation
84:A4AB   8   8   PHP
84:A4AC   8   8   LDA #$23
84:A4AE   8   8   JSL $8088A2
84:A4B2   8   8   REP #$20
84:A4B4  16   8   LDA $05           ; Room X.
84:A4B6  16   8   STA $0000
84:A4B9  16   8   LDA $08           ; Room Y.
84:A4BB  16   8   STA $0002
84:A4BE  16   8   LDA #$0508
84:A4C1  16   8   STA $0004
84:A4C4  16   8   BRA $84:A463      ; Join the common allocation.
```

### 84:8000

Foreground command entry for the exit.

```asm
; Source    M   X   Instruction       Interpretation
84:8000   8   8   PHP
84:8001   8   8   SEP #$30
84:8003   8   8   STZ $002C         ; Clear the offset unlike the incoming piece path.
84:8006   8   8   STZ $002D
84:8009   8   8   STZ $002E
84:800C   8   8   STZ $002F
84:800F   8   8   BRA $84:8014      ; Common command lookup.
```

### 87:FCC2

Room phase fourteen.

```asm
; Source    M   X   Instruction       Interpretation
87:FCC2   8   8   DEC $07
87:FCC4   8   8   BNE $87:FCE6      ; Keep the previous camera targets until zero.
87:FCC6   8   8   LDA #$01
87:FCC8   8   8   TSB $1F3F         ; Set bit zero while preserving any other bits.
87:FCCB   8   8   REP #$20
87:FCCD  16   8   STZ $1E5E         ; Horizontal range begins at zero.
87:FCD0  16   8   LDA #$1D00
87:FCD3  16   8   STA $1E60         ; Horizontal end 7424.
87:FCD6  16   8   LDA #$0100
87:FCD9  16   8   STA $1E68         ; Vertical start 256.
87:FCDC  16   8   LDA #$021F
87:FCDF  16   8   STA $1E6E         ; Vertical end 543.
87:FCE2  16   8   JML $828398       ; Retire without clearing marker 23.
```

### 87:FCE6

Waiting return.

```asm
; Source    M   X   Instruction       Interpretation
87:FCE6   8   8   RTL               ; Byte widths on this path.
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
- Visits 1503, 1523, 1543, 1563, 1583 and 1603 allocate eight, eight, eight, eight, six and seven fragments. The centered requests alternate between $1968 and $1988. Release occurs at 1858, exactly 535 visits after the ownership check and 1558 after the player reaches 1584. The marker at $7E:FA75 stays set.
- A08 in docs/parity/cloud-reviews/field-reports-2026-12-27.md. Source comparison to XSharp master 999a448e642383ac27becbd99b747a622864db12, XSharp.Objects.X1/X1CaveControllers.cs and XSharp.Tests/X1CaveTests.cs. X1CaveRoom.OnThink and X1CaveRoomReleaseIsPerLifeAndSeparateFromBodyOwnership(true) count 535 visits from the owned check upon entry. On this native route 535 visits after entrance is 835. RT-55J is then at (1744,415) with all 64 HP and the room still in phase six. The same interval applies later after the actual encounter. No managed execution is inferred.

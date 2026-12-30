# X1 — Death completion, bounded retry clear and cave marker reuse

X1 USA v1.0, $80:DB65 at headerless file offset $005B65. One spare pays for a retry after 191 death-wait visits. The cave flag remains set through that wait. The low-WRAM clear reaches the flag but leaves Body intact. A later READY step clears the separate marker array. A controlled camera crossing then admits both records and a new falling rock despite the retained ownership.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1F0B | 1 | Death completion observed in the same scheduler visit. | `81:8B27`, `80:9B45` |
| Low WRAM | $1F80 | 1 | Spare lives. | `80:9B54`, `80:9B59` |
| Player direct page | +$8B | 1 | Player death timer. | `81:8A77`, `81:8A92`, `81:8AC8`, `81:8B1F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:9B3D` | `03 D2` | `80` | `80:D203` | `80:9B3C` | Run scheduler actors. |
| `80:9B75` | `55 DB` | `80` | `80:DB55` | `80:9B74` | Bounded clear. |
| `80:9B78` | `CB 8B` | `80` | `80:8BCB` | `80:9B77` | Next reset helper. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:8A75

Death action initialization on wait visit one.

```asm
; Source    M   X   Instruction       Interpretation
81:8A75   8   8   LDA #$1E
81:8A77   8   8   STA $8B           ; Timer 30.
81:8A79   8   8   STA $64           ; Copy the same count.
81:8A7B   8   8   JSR $9E0E
81:8A7E   8   8   JSR $9588
81:8A81   8   8   LDA #$44
81:8A83   8   8   JSL $848F07
81:8A87   8   8   RTS
```

### 81:8A88

Initial wait.

```asm
; Source    M   X   Instruction       Interpretation
81:8A88   8   8   LDA $8B
81:8A8A   8   8   CMP #$02          ; Compare with two before decrement.
81:8A8C   8   8   BNE $81:8A92
81:8A8E   8   8   LDA #$0E
81:8A90   8   8   TRB $11
81:8A92   8   8   DEC $8B           ; Count 30 updates after initialization.
81:8A94   8   8   BNE $81:8A87
81:8A96   8   8   LDA #$04
81:8A98   8   8   STA $03           ; Switch subphase.
```

### 81:8AC2

Second wait on visit 31.

```asm
; Source    M   X   Instruction       Interpretation
81:8AC2   8   8   LDA #$3C
81:8AC4   8   8   STA $4F           ; Separate 60-visit timer.
81:8AC6   8   8   LDA #$A0
81:8AC8   8   8   STA $8B           ; Replace the death timer with 160.
```

### 81:8B0D

Final countdown.

```asm
; Source    M   X   Instruction       Interpretation
81:8B0D   8   8   LDA $8B
81:8B0F   8   8   CMP #$01
81:8B11   8   8   BCC $81:8B1F
81:8B13   8   8   AND #$1F          ; Test a multiple of 32 before decrement.
81:8B15   8   8   BNE $81:8B1F
81:8B17   8   8   LDA #$08
81:8B19   8   8   STA $0000
81:8B1C   8   8   JSR $8AD3
81:8B1F   8   8   DEC $8B           ; Zero on 191.
81:8B21   8   8   BNE $81:8B30
81:8B23   8   8   LDA #$06
81:8B25   8   8   STA $03
81:8B27   8   8   INC $1F0B         ; Publish completion.
81:8B2A   8   8   STZ $1F0E
81:8B2D   8   8   STZ $1F0F
81:8B30   8   8   RTS
```

### 80:9B39

Advance the scheduler until death completion.

```asm
; Source    M   X   Instruction       Interpretation
80:9B39   8   8   INC $0B9C
80:9B3C   8   8   JSR $D203         ; Run the relevant actor windows.
80:9B3F   8   8   JSR $DC4C
80:9B42   8   8   JSR $D585
80:9B45   8   8   LDA $1F0B         ; Read the player signal.
80:9B48   8   8   BEQ $80:9B85      ; Wait while zero.
80:9B4A   8   8   LDY #$04
80:9B4C   8   8   JSR $8873
80:9B4F   8   8   LDA #$F1
80:9B51   8   8   JSR $888B
```

### 80:9B54

Separate spare-life branch.

```asm
; Source    M   X   Instruction       Interpretation
80:9B54   8   8   LDA $1F80
80:9B57   8   8   BEQ $80:9B7D      ; One spare allows this route.
80:9B59   8   8   DEC $1F80         ; Spend the last spare.
80:9B5C   8   8   LDA #$04
80:9B5E   8   8   STA $D2           ; Schedule the restart.
80:9B60   8   8   STZ $D3
80:9B62   8   8   STZ $D4
80:9B64   8   8   JSR $8995
80:9B67   8   8   LDX #$00
80:9B69   8   8   JSR $8B90
80:9B6C   8   8   LDX #$01
80:9B6E   8   8   JSR $8B90
80:9B71   8   8   JSR $891B
80:9B74   8   8   JSR $DB55         ; Clear actor and stage WRAM.
80:9B77   8   8   JSR $8BCB
80:9B7A   8   8   JMP $8A45         ; Probe stops at the display transfer boundary.
```

### 80:DB55

Set DBR zero and clear words.

```asm
; Source    M   X   Instruction       Interpretation
80:DB55   8   8   PHB
80:DB56   8   8   PHP
80:DB57   8   8   SEP #$30
80:DB59   8   8   LDA #$00
80:DB5B   8   8   PHA
80:DB5C   8   8   PLB
80:DB5D   8   8   REP #$30
80:DB5F  16  16   LDX #$0BA8        ; Begin at player $0BA8.
80:DB62  16  16   LDY #$09D1        ; 2513 iterations.
80:DB65  16  16   STZ $0000,X       ; Last word at $1F48. Body at $1F99 is outside.
80:DB68  16  16   INX
80:DB69  16  16   INX
80:DB6A  16  16   DEY
80:DB6B  16  16   BNE $80:DB65
80:DB6D  16  16   PLP               ; Restore status.
```

### 80:DB6E

Return with the original DBR.

```asm
; Source    M   X   Instruction       Interpretation
80:DB6E   8   8   PLB               ; Restore the bank.
80:DB6F   8   8   RTS
```

### 80:DB70

Separate marker clear during the next initialization.

```asm
; Source    M   X   Instruction       Interpretation
80:DB70   8   8   PHB
80:DB71   8   8   PHD
80:DB72   8   8   LDA #$7E          ; Use bank $7E.
80:DB74   8   8   PHA
80:DB75   8   8   PLB
80:DB76   8   8   REP #$30
80:DB78  16  16   LDX #$03FE        ; Start at the end of the 1024-byte span.
80:DB7B  16  16   STZ $FA02,X       ; Clear the pair containing each marker.
80:DB7E  16  16   DEX
80:DB7F  16  16   DEX
80:DB80  16  16   BPL $80:DB7B      ; Finish after offset zero.
80:DB82  16  16   SEP #$30
80:DB84   8   8   PLD
80:DB85   8   8   PLB
80:DB86   8   8   RTS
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
- The pit death stops before $80:9AD6. Use $80:9ADF for the separate return. The next 191 scheduler calls retain Body and $1F3F. Then use $80:9B54, omitting fade and display calls $80:8995 and $80:8B90 and stopping at $80:8A45. All three markers $FA61, $FA66 and $FA75 remain one across that low-WRAM reset. They are clear from the first resumed READY visit. After 175 visits the new player has 32 HP and Body remains owned.
- The post-retry control uses an independent camera crossing, as in native_x1_cave. Start at (1216,512) with player X 1344. After the first pass, use (1536,512) and player (1792,630) through pass 30. The producer chooses $40 then $70 and the new rock appears at (1784,616). The route back from the checkpoint to this crossing is outside this control.

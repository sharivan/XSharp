# X2 — X-Hunter departure, reward message, room unlock and exit map writes

Entry `$04:BB64` at file offset `$023B64` in the unheadered image. X2 USA, DBR=$06, binary arithmetic and M8/X8 at dispatch. D selects the type 3 ID $36 body or its indicated companion. Following the ascent, $04:BB64 enters the reward message after 32 countdown visits. A roaming Serges or Violen parent can also enter through step ten with one remaining. Each choice reuses the assignment low nibble. The already reviewed message poll restores the earlier resource selector. A second independent wait reads $0040. On zero, restore player control, publish four limits and execute the stage-specific foreground program before the next visit retires the parent.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $36 role 0 | +$01 | 1 | Next phase six releases the owner record. | `04:BBA0` |
| Type 3 ID $36 role 0 | +$02 | 1 | Reward dialogue poll step twelve. | `04:BB66` |
| Low WRAM | $0040 | 1 | Resource task pending until zero. | `04:BB99` |
| Low WRAM | $0A08 | 1 | Cleared at the same release boundary as the combat flag. | `04:BBB5` |
| Low WRAM | $1E6E | 4 | Restored pair of horizontal word limits. | `04:BBC9`, `04:BBCF` |
| Low WRAM | $1E78 | 2 | First restored vertical word limit. | `04:BBD5` |
| Low WRAM | $1E7E | 2 | Second restored vertical word limit. | `04:BBDB` |
| Low WRAM | $1F1D | 1 | Combat gate cleared after requesting player release. | `04:BBB8` |
| Low WRAM | $1F21 | 1 | Room flag set to four. | `04:BBAE` |
| Low WRAM | $1FAD | 1 | Stage number, scaled by four only for the limit pairs. | `04:BBA2`, `04:BBBD`, `04:BDFE` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:BB6D` | `FB 84 00` | encoded | `00:84FB` | `04:BB6C` | Request the transition at the command boundary. |
| `04:BB71` | `69 BE 04` | encoded | `04:BE69` | `04:BB70` | Re-read the three assignment low nibbles in priority order. |
| `04:BB79` | `B4 E7 02` | encoded | `02:E7B4` | `04:BB78` | Request the dialogue before setting bit zero of $1F3F. |
| `04:BBA9` | `57 84 00` | encoded | `00:8457` | `04:BBA8` | Submit the stage command. |
| `04:BBB2` | `02 DD 08` | encoded | `08:DD02` | `04:BBB1` | Issue player release. |
| `04:BBE1` | `FE BD` | `04` | `04:BDFE` | `04:BBE0` | Tail-call the map selector. |
| `04:BBE5` | `5C DB 00` | encoded | `00:DB5C` | `04:BBE4` | Retire the full actor through the common release service. |
| `04:BE07` | `00 A8 2A` | encoded | `2A:A800` | `04:BE06` | Run the map program at zero origin before returning to the phase dispatcher. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:D01F` | `03501F` | `04:BB75` | 3 | 1 | 1 | 3 | Reward dialogue selectors $2F, $2D, $2E for Agile, Serges and Violen. |
| `06:CF9D` | `034F9D` | `04:BBC6`, `04:BBCC` | 2 | 4 | 2 + 2 | 8 | Operand `06:CF99`, first byte index 4. Horizontal limit pairs for stages 01 to 02. |
| `06:CFC1` | `034FC1` | `04:BBD2`, `04:BBD8` | 2 | 4 | 2 + 2 | 8 | Operand `06:CFBD`, first byte index 4. Vertical limit pairs for stages 01 to 02. |
| `06:D008` | `035008` | `04:BE01` | 2 | 1 | 1 | 2 | Operand `06:D007`, first byte index 1. Post-fight foreground selectors for stages 01 to 02. |
| `06:CFA9` | `034FA9` | `04:BBC6`, `04:BBCC` | 5 | 4 | 2 + 2 | 20 | Operand `06:CF99`, first byte index 16. Horizontal limit pairs for stages 04 to 08. |
| `06:CFCD` | `034FCD` | `04:BBD2`, `04:BBD8` | 5 | 4 | 2 + 2 | 20 | Operand `06:CFBD`, first byte index 16. Vertical limit pairs for stages 04 to 08. |
| `06:D00B` | `03500B` | `04:BE01` | 5 | 1 | 1 | 5 | Operand `06:D007`, first byte index 4. Post-fight foreground selectors for stages 04 to 08. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:BB64

Reward request and existing message lookup.

```asm
; Source    M   X   Instruction       Interpretation
04:BB64   8   8   LDA #$0C          ; Select step twelve before issuing commands.
04:BB66   8   8   STA $02
04:BB68   8   8   LDY #$02          ; Supply the command parameter.
04:BB6A   8   8   LDA #$F6
04:BB6C   8   8   JSL $0084FB       ; Request the transition at the command boundary.
04:BB70   8   8   JSL $04BE69       ; Re-read the three assignment low nibbles in priority order.
04:BB74   8   8   TAX               ; Use the matching Hunter index without scaling.
04:BB75   8   8   LDA $D01F,X       ; Read the corresponding selector.
04:BB78   8   8   JSL $02E7B4       ; Request the dialogue before setting bit zero of $1F3F.
```

### 04:BB99

Wait for the loader, then restore player and room limits.

```asm
; Source    M   X   Instruction       Interpretation
04:BB99   8   8   LDA $0040         ; Read the resource task byte.
04:BB9C   8   8   BNE $04:BBE3      ; Any nonzero value postpones the entire release.
04:BB9E   8   8   LDA #$06
04:BBA0   8   8   STA $01           ; Advance to phase six for removal on a later visit.
04:BBA2   8   8   LDX $1FAD         ; Use the stage byte for the next CPU command.
04:BBA5   8   8   LDA $883A,X
04:BBA8   8   8   JSL $008457       ; Submit the stage command.
04:BBAC   8   8   LDA #$04
04:BBAE   8   8   STA $1F21         ; Set the room flag to four.
04:BBB1   8   8   JSL $08DD02       ; Issue player release.
04:BBB5   8   8   STZ $0A08         ; Clear the player-side gate.
04:BBB8   8   8   STZ $1F1D         ; Clear the combat gate.
04:BBBB   8   8   REP #$20          ; Widen A, leaving the index byte-sized.
04:BBBD  16   8   LDA $1FAD
04:BBC0  16   8   AND #$00FF        ; Mask out the adjacent progress byte.
04:BBC3  16   8   ASL A             ; Multiply the stage by four.
04:BBC4  16   8   ASL A
04:BBC5  16   8   TAX
04:BBC6  16   8   LDA $CF99,X       ; Fetch the first horizontal limit.
04:BBC9  16   8   STA $1E6E
04:BBCC  16   8   LDA $CF9B,X       ; Fetch the second horizontal limit.
04:BBCF  16   8   STA $1E70
04:BBD2  16   8   LDA $CFBD,X       ; Read the first vertical limit in a separate table.
04:BBD5  16   8   STA $1E78
04:BBD8  16   8   LDA $CFBF,X       ; Read the second vertical limit.
04:BBDB  16   8   STA $1E7E
04:BBDE  16   8   SEP #$20          ; Restore M8.
04:BBE0   8   8   JMP $BDFE         ; Tail-call the map selector.
```

### 04:BBE3

Busy return.

```asm
; Source    M   X   Instruction       Interpretation
04:BBE3   8   8   RTS               ; Keep phase four, step fourteen.
```

### 04:BBE4

Following owner visit.

```asm
; Source    M   X   Instruction       Interpretation
04:BBE4   8   8   JML $00DB5C       ; Retire the full actor through the common release service.
```

### 04:BDFE

Stage-specific foreground edit.

```asm
; Source    M   X   Instruction       Interpretation
04:BDFE   8   8   LDX $1FAD         ; Index by the unscaled stage.
04:BE01   8   8   LDA $D007,X       ; Fetch the stage selector.
04:BE04   8   8   BMI $04:BE0A      ; Negative skips editing.
04:BE06   8   8   JSL $2AA800       ; Run the map program at zero origin before returning to the phase dispatcher.
04:BE0A   8   8   RTS               ; Return short.
```

## Sources

- `docs/parity/native-code/x2/x2-fortress-boss.md`
- `docs/parity/native-code/x2/x2-hunter-rotation.md`
- `docs/parity/native-code/x2/x2-shared-04bc6b.md`
- `docs/parity/native-code/x2/x2-shared-04bbe8.md`
- `docs/parity/native-code/x2/x2-shared-04bc3c.md`
- `docs/parity/native-code/x2/x2-shared-02e7b4.md`
- `docs/parity/native-code/x2/x2-service-08dc3c.md`
- `docs/bosses/X2.md`
- `XSharp.Bosses.X2/Module.cs`
- `docs/parity/native-code/x2/x2-event-1b.md`
- `tools/parity/native_map_programs.py`
- `MegaEDXCore/MegaEDX/Mmx2MapRecipes.cs`
- `tools/parity/test_x2_bank04_hunters.py`

## Open questions

- The ascent reads the previous visibility flag, subtracts eight pixels while nonzero and writes a $FFFF history sentinel on the first zero observation. On the stage 01 Buster regression, with the hit at t0 and the last dialogue step supplied after each request, t62 launches, t85 clears visibility and t86 plants the sentinel. No body submission occurs on t86. The reward request is t118, selector $2F. At t119 +$37 restores three to $1F18. With a supplied loader clear on t120, the room unlocks then. At t121 the player consumes command $80 and the body retires. The stage 05 raised control reaches those last four points on t124 through t127 with a prior selector seven.
- For the linked choices, the $36 owner polls the child occupancy byte. Simulated child removal changes the owner to phase four step ten with one visit remaining. The next visit yields selectors $2D and $2E. The actual linked fights, occupation by a different actor and conversation length remain separate dependencies. No command playback is simulated.
- For stages 01,02,04,05,06,07,08 the selected foreground pointers in bank four are E168,E1CA,E273,E331,E869,E543,E8EF. The probe compares all 57 ordered cell writes against native_map_programs.project using the unmodified layouts. An isolated stage-zero control returns before the map worker. Stage three has no surveyed placement, so the table receipts below omit that index.
- Mmx2MapRecipes.ReadForeground can decode these commands with zero offsets. The X2 boss module lacks a roaming Hunter owner to issue them at this boundary. The test observes CPU writes and player requests. It leaves display drain, actual resource latency and subsequent movement unmeasured.

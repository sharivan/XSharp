# X2 — Crystal Snail restores the exposed body before the optional second animation

Entry `$07:BE83` at file offset `$03BE83` in the unheadered image. Four paths reach this helper with D on the $1D body, DBR=$06 and byte A and indexes. The routine selects assembly $2E, loads script eight through $08:C690, restores +$18 from +$36 and selects contact descriptor $06:C61E. The two tail jumps finish there. The return at $07:BA0E can replace script eight in the air. The return at $07:BB0D always replaces it with nine. Final B:A is $C61E at the helper return, followed by byte A mode. The animation loader may change X and Y.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Snail body at D | +$16 | 1 | Assembly $2E for the exposed body. | `07:BE85` |
| Snail body at D | +$36 | 1 | Saved resource selector. | `07:BE8D` |
| Snail body at D | +$18 | 1 | Restored resource byte. | `07:BE8F` |
| Snail body at D | +$20 | 2 | Body descriptor pointer in DBR $06. | `07:BE96` |
| Snail body at D | +$2B | 1 | Bit two suppresses a second animation at the ordinary caller. | `07:BA0E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:BE94` | `1E C6` | `06` | `06:C61E` | `07:BE93` | Exposed terrain and contact descriptor. |
| `07:B556` | `83 BE` | `07` | `07:BE83` | `07:B555` | Return through the descriptor reset. |
| `07:B77E` | `83 BE` | `07` | `07:BE83` | `07:B77D` | Finish with the exposed descriptor. |
| `07:BA0C` | `83 BE` | `07` | `07:BE83` | `07:BA0B` | Restore the standard pose first. |
| `07:BA17` | `90 C6 08` | encoded | `08:C690` | `07:BA16` | Airborne replaces it with nine. |
| `07:BB0B` | `83 BE` | `07` | `07:BE83` | `07:BB0A` | Restore the standard body. |
| `07:BB10` | `90 C6 08` | encoded | `08:C690` | `07:BB0F` | Always replace its pose with script nine. |
| `07:BE8A` | `90 C6 08` | encoded | `08:C690` | `07:BE89` | Load script eight. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:B555

Introduction tail.

```asm
; Source    M   X   Instruction       Interpretation
07:B555   8   8   JMP $BE83         ; Return through the descriptor reset.
```

### 07:B775

Hide exit.

```asm
; Source    M   X   Instruction       Interpretation
07:B775   8   8   LDA #$08
07:B777   8   8   STA $03
07:B779   8   8   LDA #$40
07:B77B   8   8   TRB $3A           ; Clear shelter.
07:B77D   8   8   JMP $BE83         ; Finish with the exposed descriptor.
```

### 07:BA03

Ordinary opening.

```asm
; Source    M   X   Instruction       Interpretation
07:BA03   8   8   LDA #$04
07:BA05   8   8   STA $03
07:BA07   8   8   LDA #$40
07:BA09   8   8   TRB $3A           ; Clear shelter before selecting the body.
07:BA0B   8   8   JSR $BE83         ; Restore the standard pose first.
07:BA0E   8   8   LDA $2B
07:BA10   8   8   BIT #$04
07:BA12   8   8   BNE $07:BA1A      ; Grounded retains eight.
07:BA14   8   8   LDA #$09
07:BA16   8   8   JSL $08C690       ; Airborne replaces it with nine.
07:BA1A   8   8   RTS
```

### 07:BB02

Special attack opening.

```asm
; Source    M   X   Instruction       Interpretation
07:BB02   8   8   LDA #$08
07:BB04   8   8   STA $03
07:BB06   8   8   LDA #$40
07:BB08   8   8   TRB $3A           ; Clear shelter.
07:BB0A   8   8   JSR $BE83         ; Restore the standard body.
07:BB0D   8   8   LDA #$09
07:BB0F   8   8   JSL $08C690       ; Always replace its pose with script nine.
07:BB13   8   8   RTS
```

### 07:BE83

Restore assembly, script, resource byte and descriptor.

```asm
; Source    M   X   Instruction       Interpretation
07:BE83   8   8   LDA #$2E
07:BE85   8   8   STA $16           ; Select the body assembly before the animation call.
07:BE87   8   8   LDA #$08
07:BE89   8   8   JSL $08C690       ; Load script eight.
07:BE8D   8   8   LDA $36
07:BE8F   8   8   STA $18           ; Restore the saved graphics selector.
07:BE91   8   8   REP #$20          ; Widen A only.
07:BE93  16   8   LDA #$C61E        ; Load the exposed shape pointer.
07:BE96  16   8   STA $20
07:BE98  16   8   SEP #$20          ; Narrow A without changing the word flags.
07:BE9A   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-crystal-snail.md`
- `docs/bosses/review/crystal-snail/Contact.md`
- `XSharp.Bosses.X2/Controllers/CrystalSnailControl.cs`
- `XSharp.Bosses.X2/CrystalSnail.cs`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `XSharp.Tests/X2CrystalSnailTerrainTests.cs`
- `tools/parity/test_x2_bank07_scene_bosses.py`

## Open questions

- CrystalSnailControl selects the final script from Grounded when opening. The CPU writes the script-eight pointer even if the caller immediately installs nine. A host collapsing the intermediate assignment should compare pending uploads and the frame marker before assuming the same observable result.
- Use real animation loads on both tail callers and both returning paths. Inspect the selector writes in absolute scratch, the final timer and pointer and the restored descriptor. With DBR=$06 at the caller, the observed script pointer words are $CA77 and $CA91. The test does not model VRAM transfer completion.

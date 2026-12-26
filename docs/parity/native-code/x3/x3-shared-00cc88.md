# X3 — Pause close, background DMA, worker waits and optional restore lists

$00:CC88 (headerless file offset $004C88). The close path switches from menu D=$1ED8 to zero, requests forced blank and restores a background tilemap through $00:D5F7 (file $0055F7). It queues the foreground, waits on three independent busy bytes and starts a fixed list before the 16-count delay. A retained $1F60 value of $FF replaces the normal stage resource with two requests. Ordinary nonzero selectors add work before and after the stage choice. Stage zero checkpoint two omits its stage list. Two independent bits control tilemap register rewrites. The last block restores a 512-byte shadow before applying three palette lists. Reviewed inputs use DBR=$06 and binary M8/X8.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Menu D=$1ED8 | +$3A | 1 | Selector restored at $1F22 before reconstruction. | `00:CB1D`, `00:CB1F` |
| Menu D=$1ED8 | +$3C | 1 | Restored to $00C1 after reconstruction. | `00:CB2B`, `00:CB2D` |
| Menu D=$1ED8 | +$3E | 1 | Restored to $00CE. | `00:CB30`, `00:CB32` |
| D zero | $F5 | 1 | Initial decode gate. Unlike the worker-internal word test, this caller checks one byte. | `00:CCA7`, `00:CCA9` |
| Low WRAM | $0040 | 1 | First task state. Nonzero repeats the wait. | `00:CCBF`, `00:CCC5`, `00:CCC8` |
| Low WRAM | $0050 | 1 | Second task state, polled independently. | `00:CCCA`, `00:CCD0`, `00:CCD3` |
| Low WRAM | $1FAE | 1 | Stage byte for palette and resource selection. | `00:CCB3`, `00:CCFC`, `00:CD08` |
| Low WRAM | $1FB5 | 1 | Checkpoint byte, used here only for the stage-zero exception. | `00:CD01`, `00:CD04` |
| ROM bank $06 | $8943 | 15 | Stage resource displacements. Stages 0 and 3 read $66, 2 reads $32, 4, 10 and 11 read $74. Other reviewed stages read zero. | `00:CD08`, `00:CD0B` |
| Low WRAM | $1F60 | 1 | Extra list, replacement sentinel or zero. This supplies a downstream consumer for event $03 value $3C and event $1E value $64. Actor $2C can set $FF. | `00:CCDF`, `00:CCE2`, `00:CCE4`, `00:CCE8`, `00:CCF2`, `00:CCF7` |
| Low WRAM | $1F61 | 1 | Second extra list, including value $68 from event $05. | `00:CD13`, `00:CD16`, `00:CD18` |
| Low WRAM | $1F62 | 1 | Two three-bit groups control BG tilemap sizes and whether to write each register. | `00:CD1E`, `00:CD21`, `00:CD29`, `00:CD2C`, `00:CD2F`, `00:CD3A` |
| Low WRAM | $0A0B | 1 | Equipped offset for the first post-copy list. | `00:CD51`, `00:CD55`, `00:CD58` |
| WRAM bank $7F | $A400 | 4096 | DMA source programmed for the background restore. | `00:D605`, `00:D60A`, `00:D617`, `00:D61D`, `00:D623`, `00:D62A` |
| WRAM bank $7F | $BC00 | 512 | Saved full palette shadow copied to low RAM before list patches. | `00:CD40`, `00:CD43`, `00:CD46`, `00:CD49` |
| Low WRAM | $00C3 | 1 | Shared $4200 control shadow. Both wrappers read it anew. | `04:DA6B`, `04:DA70`, `04:DA74`, `04:DA79` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:CB29` | `88 CC` | `00` | `00:CC88` | `00:CB28` | Near restore coordinator. |
| `00:CC99` | `F7 D5` | `00` | `00:D5F7` | `00:CC98` | Restore saved tilemap. |
| `00:CC9F` | `62 81` | `00` | `00:8162` | `00:CC9E` | First yield. |
| `00:CCA2` | `19 B8` | `00` | `00:B819` | `00:CCA1` | Rebuild foreground. |
| `00:CCA5` | `62 81` | `00` | `00:8162` | `00:CCA4` | Decode polling. |
| `00:CCAE` | `3B 87` | `00` | `00:873B` | `00:CCAD` | Standard list. |
| `00:CCB1` | `62 81` | `00` | `00:8162` | `00:CCB0` | Queue yield. |
| `00:CCBC` | `5B 80 01` | encoded | `01:805B` | `00:CCBB` | Stage palette. |
| `00:CCC0` | `E0 B1` | `00` | `00:B1E0` | `00:CCBF` | First worker. |
| `00:CCC3` | `62 81` | `00` | `00:8162` | `00:CCC2` | First busy loop. |
| `00:CCCB` | `A9 B5` | `00` | `00:B5A9` | `00:CCCA` | Second worker. |
| `00:CCCE` | `62 81` | `00` | `00:8162` | `00:CCCD` | Second busy loop. |
| `00:CCD8` | `7A B4` | `00` | `00:B47A` | `00:CCD7` | Fixed load. |
| `00:CCDD` | `6E 81` | `00` | `00:816E` | `00:CCDC` | Sixteen-count delay. |
| `00:CCE9` | `7A B4` | `00` | `00:B47A` | `00:CCE8` | First optional load. |
| `00:CCF3` | `3B 87` | `00` | `00:873B` | `00:CCF2` | Replacement one. |
| `00:CCF8` | `3B 87` | `00` | `00:873B` | `00:CCF7` | Replacement two. |
| `00:CD0E` | `7A B4` | `00` | `00:B47A` | `00:CD0D` | Stage load. |
| `00:CD19` | `7A B4` | `00` | `00:B47A` | `00:CD18` | Second optional load. |
| `00:CD59` | `4A 80 01` | encoded | `01:804A` | `00:CD58` | First biased patch. |
| `00:CD61` | `4A 80 01` | encoded | `01:804A` | `00:CD60` | Second biased patch. |
| `00:CD67` | `5B 80 01` | encoded | `01:805B` | `00:CD66` | Final unbiased patch. |
| `00:D5F8` | `74 DA 04` | encoded | `04:DA74` | `00:D5F7` | Mask NMI. |
| `00:D62E` | `6B DA 04` | encoded | `04:DA6B` | `00:D62D` | Enable NMI. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:8943` | `030943` | `00:CD08` | 15 | 1 | 1 | 15 | One byte for each stage zero through fourteen. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:CB1D

Existing closing context.

```asm
; Source    M   X   Instruction       Interpretation
00:CB1D   8   8   LDA $3A
00:CB1F   8   8   STA $1F22         ; Restore the saved first HUD selector and reset other state before the call.
00:CB22   8   8   STZ $1F23
00:CB25   8   8   STZ $1F21
00:CB28   8   8   JSR $CC88         ; The pause record is still at D=$1ED8.
00:CB2B   8   8   LDA $3C           ; Use the restored direct page for the display shadows.
00:CB2D   8   8   STA $00C1
00:CB30   8   8   LDA $3E
00:CB32   8   8   STA $00CE
00:CB35   8   8   LDA $27
00:CB37   8   8   ORA #$80
00:CB39   8   8   STA $1F37         ; Publish $80 OR the saved exit request.
00:CB3C   8   8   STZ $01
00:CB3E   8   8   STZ $02
00:CB40   8   8   STZ $03           ; Finish clearing the lifecycle, page and submode.
```

### 00:CC88

Force blank, rebuild the scene and wait for the primary work.

```asm
; Source    M   X   Instruction       Interpretation
00:CC88   8   8   PHB               ; Save DBR, D and P in this order.
00:CC89   8   8   PHD
00:CC8A   8   8   PHP
00:CC8B   8   8   REP #$20
00:CC8D  16   8   LDA #$0000
00:CC90  16   8   TCD               ; Use absolute low RAM as direct page.
00:CC91  16   8   SEP #$30
00:CC93   8   8   LDA #$80
00:CC95   8   8   STA $2100         ; Request forced blank.
00:CC98   8   8   JSR $D5F7         ; Transfer the saved background via channel zero.
00:CC9B   8   8   STZ $00B4         ; Clear the brightness shadow after the transfer request.
00:CC9E   8   8   JSR $8162         ; Yield before foreground reconstruction.
00:CCA1   8   8   JSR $B819         ; Sixteen foreground rows, including seven internal yields.
00:CCA4   8   8   JSR $8162         ; Yield at least once even if $F5 is already zero. The last pair of rows has been submitted.
00:CCA7   8   8   LDA $F5
00:CCA9   8   8   BNE $00:CCA4      ; This gate reads only the low byte of $F5.
00:CCAB   8   8   LDY #$00
00:CCAD   8   8   JSR $873B         ; Queue the standard selector zero using the $873B list path.
00:CCB0   8   8   JSR $8162         ; Separate yield after that queue.
00:CCB3   8   8   LDA $1FAE
00:CCB6   8   8   ASL A
00:CCB7   8   8   CLC
00:CCB8   8   8   ADC #$60          ; Palette selector = $60 plus twice the stage in byte A.
00:CCBA   8   8   TAY
00:CCBB   8   8   JSL $01805B       ; Unbiased palette list.
00:CCBF   8   8   JSR $B1E0         ; Launch the $B1FC worker in the slot at $0040.
00:CCC2   8   8   JSR $8162         ; Yield, then check the first worker byte.
00:CCC5   8   8   LDA $0040
00:CCC8   8   8   BNE $00:CCC2
00:CCCA   8   8   JSR $B5A9         ; Launch the $B5CC worker in slot $0050 and set bit two at $1F5D.
00:CCCD   8   8   JSR $8162         ; Again yield before checking the worker byte.
00:CCD0   8   8   LDA $0050
00:CCD3   8   8   BNE $00:CCCD
00:CCD5   8   8   LDY #$5A
00:CCD7   8   8   JSR $B47A         ; Always run $B47A with Y=$5A. Its own decode waits precede this caller’s delay.
00:CCDA   8   8   LDA #$10
00:CCDC   8   8   JSR $816E         ; Sixteen scheduler countdown steps, separate from the worker waits.
00:CCDF   8   8   LDY $1F60
00:CCE2   8   8   BEQ $00:CCFC      ; Zero bypasses the extra request while retaining the stage lookup.
00:CCE4   8   8   CPY #$FF
00:CCE6   8   8   BEQ $00:CCF0      ; $FF bypasses the ordinary resource and the stage lookup.
00:CCE8   8   8   JSR $B47A         ; Any other nonzero value is a raw byte displacement for $B47A.
00:CCEB   8   8   JSR $8162         ; One extra yield follows this list.
00:CCEE   8   8   BRA $00:CCFC
```

### 00:CCF0

Special $FF replacement.

```asm
; Source    M   X   Instruction       Interpretation
00:CCF0   8   8   LDY #$A2
00:CCF2   8   8   JSR $873B         ; Submit raw selector $A2.
00:CCF5   8   8   LDY #$A4
00:CCF7   8   8   JSR $873B         ; Then $A4 through the same helper without an intervening caller yield.
00:CCFA   8   8   BRA $00:CD13      ; Skip stage checks. The second retained selector still applies.
```

### 00:CCFC

Stage and second retained selector.

```asm
; Source    M   X   Instruction       Interpretation
00:CCFC   8   8   LDX $1FAE
00:CCFF   8   8   BNE $00:CD08      ; Only stage zero examines the checkpoint byte.
00:CD01   8   8   LDA $1FB5
00:CD04   8   8   CMP #$02
00:CD06   8   8   BEQ $00:CD13      ; Checkpoint two skips the ordinary stage list.
00:CD08   8   8   LDY $8943,X       ; Read one byte at $06:8943 plus stage, with no doubling.
00:CD0B   8   8   BEQ $00:CD13      ; No request or yield for zero.
00:CD0D   8   8   JSR $B47A
00:CD10   8   8   JSR $8162         ; Yield after a nonempty stage choice.
00:CD13   8   8   LDY $1F61         ; All three $1F60 cases meet here.
00:CD16   8   8   BEQ $00:CD1E
00:CD18   8   8   JSR $B47A         ; $1F61 is another raw list displacement. No local $FF exception here.
00:CD1B   8   8   JSR $8162         ; Yield after this optional list too.
```

### 00:CD1E

Independent BG1SC and BG2SC rewrites.

```asm
; Source    M   X   Instruction       Interpretation
00:CD1E   8   8   LDA $1F62
00:CD21   8   8   BIT #$04          ; Bit two gates BG1.
00:CD23   8   8   BEQ $00:CD2C
00:CD25   8   8   AND #$03
00:CD27   8   8   ORA #$50
00:CD29   8   8   STA $2107         ; Write $50 plus bits zero and one.
00:CD2C   8   8   LDA $1F62
00:CD2F   8   8   BIT #$20          ; Bit five gates BG2.
00:CD31   8   8   BEQ $00:CD3D
00:CD33   8   8   AND #$18
00:CD35   8   8   LSR A
00:CD36   8   8   LSR A
00:CD37   8   8   LSR A
00:CD38   8   8   ORA #$58
00:CD3A   8   8   STA $2108         ; Write $58 plus bits three and four shifted down.
```

### 00:CD3D

Restore palette shadow, then patch it.

```asm
; Source    M   X   Instruction       Interpretation
00:CD3D   8   8   REP #$30
00:CD3F  16  16   PHB               ; Save DBR across MVN.
00:CD40  16  16   LDX #$BC00
00:CD43  16  16   LDY #$0300
00:CD46  16  16   LDA #$01FF
00:CD49  16  16   MVN $7F,$00       ; Copy $7F:BC00..BDFF to $00:0300..04FF. The count is A plus one. DBR becomes zero.
00:CD4C  16  16   PLB               ; Restore the bank for the palette directories.
00:CD4D  16  16   SEP #$30
00:CD4F   8   8   LDX #$10
00:CD51   8   8   LDA $0A0B
00:CD54   8   8   CLC
00:CD55   8   8   ADC #$40          ; Use the current $0A0B offset, plus $40 modulo 256.
00:CD57   8   8   TAY
00:CD58   8   8   JSL $01804A       ; $01:804A applies bias 2*X=$20 to the destination byte displacement.
00:CD5C   8   8   LDX #$20
00:CD5E   8   8   LDY #$1C
00:CD60   8   8   JSL $01804A       ; Selector $1C with destination bias $40.
00:CD64   8   8   LDY #$A0
00:CD66   8   8   JSL $01805B       ; Selector $A0 with zero bias, after both earlier lists.
00:CD6A   8   8   PLP               ; Restore incoming P first.
```

### 00:CD6B

Restore menu context.

```asm
; Source    M   X   Instruction       Interpretation
00:CD6B   8   8   PLD               ; D returns to the menu record.
00:CD6C   8   8   PLB               ; PLB sets N/Z last. C, V and both widths retain the saved state. The caller does not consume A, X or Y.
00:CD6D   8   8   RTS
```

### 00:D5F7

Near background restore helper.

```asm
; Source    M   X   Instruction       Interpretation
00:D5F7   8   8   JSL $04DA74       ; Write $00C3 AND 1 to $4200.
00:D5FB   8   8   STZ $420C         ; Disable HDMA. No local restoration of $420C.
00:D5FE   8   8   LDA #$80
00:D600   8   8   STA $2115         ; VMAIN=$80.
00:D603   8   8   LDA #$18
00:D605   8   8   STA $4301         ; B-bus destination starts at $2118.
00:D608   8   8   LDA #$7F
00:D60A   8   8   STA $4304         ; Source bank $7F.
00:D60D   8   8   LDA #$01
00:D60F   8   8   STA $4300         ; Channel zero alternates $2118 and $2119.
00:D612   8   8   REP #$20
00:D614  16   8   LDA #$A400
00:D617  16   8   STA $4302         ; Read from offset $A400.
00:D61A  16   8   LDA #$1000
00:D61D  16   8   STA $4305         ; Transfer $1000 bytes.
00:D620  16   8   LDA #$5800
00:D623  16   8   STA $2116         ; Start at VRAM word $5800.
00:D626  16   8   SEP #$20
00:D628   8   8   LDA #$01
00:D62A   8   8   STA $420B         ; Issue channel zero request.
00:D62D   8   8   JSL $04DA6B       ; Write $00C3 OR $80 to $4200. This can set bit seven even if the incoming shadow had it clear.
00:D631   8   8   RTS               ; N set, Z clear from ORA. C and V unchanged. X/Y untouched, M8/X8.
```

### 04:DA6B

Reviewed interrupt helper, enable.

```asm
; Source    M   X   Instruction       Interpretation
04:DA6B   8   8   LDA $00C3
04:DA6E   8   8   ORA #$80          ; Set bit seven regardless of its previous shadow value.
04:DA70   8   8   STA $4200
04:DA73   8   8   RTL
```

### 04:DA74

Reviewed interrupt helper, mask.

```asm
; Source    M   X   Instruction       Interpretation
04:DA74   8   8   LDA $00C3
04:DA77   8   8   AND #$01          ; Keep only bit zero.
04:DA79   8   8   STA $4200
04:DA7C   8   8   RTL
```

## Sources

- `docs/parity/native-code/x3/x3-shared-00cd6e.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-00816e.md`
- `docs/parity/native-code/x3/x3-shared-009043.md`
- `docs/parity/native-code/x3/x3-service-00b1dc.md`
- `docs/parity/native-code/x3/x3-service-00872f.md`
- `docs/parity/native-code/x3/x3-event-03.md`
- `docs/parity/native-code/x3/x3-event-05.md`
- `docs/parity/native-code/x3/x3-event-1e.md`
- `docs/parity/native-code/x3/x3-actor-2c.md`
- `XSharp/Engine/NativePauseMenu.cs`
- `tools/PauseMenuExtractor/Program.cs`

## Open questions

- Regression. Compare all 15 stages at checkpoints zero and two with first selector zero, $3C or $FF. Sweep all 256 mode bytes. Run the close caller with stage two and retained $3C/$68, delaying each gate once. The four actual list elements launch decoder IDs $0A, $51, $35 and $55 in that order. Hooks model task completion and queue drains, with the setup code and palette lists executed.
- NativePauseMenu.EnsureNativePauseClock selects a captured workload by stage, object tile and background tile. PauseMenuExtractor groups repeated captures by those three keys. The tested native restore also branches on checkpoint, both retained selectors and busy durations. Compare those states within each captured group before treating a single timing as sufficient.
- No interrupt or DMA device ran. Record the retained bytes before and after event cleanup, task-completion delays, real queue occupancy and the observed brightness transition. The simultaneous $3C/$68 fixture checks ordering without assuming these events coexist during ordinary play.

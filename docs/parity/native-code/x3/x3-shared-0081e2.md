# X3 — Cold task continuation and the first stage-zero DMA source

$00:81E2 (headerless file offset $0001E2). The continuation after the first graphics request selects another list, runs device setup and inspects a settings signature. The first stage-zero request then depends on the diversion at $00:88C4. Both routes leave 96 bytes of the final DMA source as they found them in the bounded CPU test. D=0, DBR=$06, native binary M8 X8 from task zero. $00:8103 admits each pass and $00:8159 resumes the saved stack. This continuation does not itself return to reset.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $0039 | 1 | Secondary dispatcher selector. The interruption read requires a nonzero selector. | `00:88C0` |
| Low WRAM | $00AD | 1 | Start mask $10 on the scripted sequence route. | `00:88C4` |
| Low WRAM | $00F9 | 2 | Worker start and end offset in bank $7F. The suspended direct caller rewinds after success. | `00:B47C`, `00:B812`, `00:B4B2` |
| Low WRAM | $1FAE | 1 | Stage zero on both routes. | `00:9149`, `00:A28E`, `00:9ABC` |
| Low WRAM | $1FB5 | 1 | Physical checkpoint, five on first unskipped request. | `00:9151`, `00:A29B` |
| Bank $7E | $FFA0 | 32 | Prior header mirror. Compare before overwriting each byte. | `00:8289`, `00:828D` |
| Bank $7E | $FFC8 | 3 | Two setting bytes checked by OR followed by one allowed-command byte. | `00:829A`, `00:829E`, `00:82A8` |
| Bank $7E | $FFFF | 1 | Cold initialization latch. This address is unrelated to the staging bank. | `00:820D` |
| Bank $7F | $8000 | 2 | Start displacement for resource zero. Two bytes per resource. | `00:B4AC` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:81DD` | `7A B4` | `00` | `00:B47A` | `00:81DC` | Initial list. |
| `00:81E0` | `62 81` | `00` | `00:8162` | `00:81DF` | Suspend once. |
| `00:81E5` | `7A B4` | `00` | `00:B47A` | `00:81E4` | Second list. |
| `00:81E8` | `62 81` | `00` | `00:8162` | `00:81E7` | Suspend once. |
| `00:81ED` | `5B 80 01` | encoded | `01:805B` | `00:81EC` | Palette setup. |
| `00:81F3` | `D7 87` | `00` | `00:87D7` | `00:81F2` | First display range. |
| `00:81F8` | `D7 87` | `00` | `00:87D7` | `00:81F7` | Second display range. |
| `00:81FF` | `F5 86` | `00` | `00:86F5` | `00:81FE` | Display reset. |
| `00:8202` | `62 81` | `00` | `00:8162` | `00:8201` | Suspend once. |
| `00:8207` | `5B 80 01` | encoded | `01:805B` | `00:8206` | Palette request. |
| `00:820B` | `D2 D8` | `00` | `00:D8D2` | `00:820A` | CX4 startup preparation. |
| `00:8214` | `F5 86` | `00` | `00:86F5` | `00:8213` | Reset the display state again. |
| `00:8217` | `62 81` | `00` | `00:8162` | `00:8216` | Next suspension. |
| `00:821C` | `91 86` | `00` | `00:8691` | `00:821B` | Paired-byte queue. |
| `00:821F` | `1F 86` | `00` | `00:861F` | `00:821E` | Brightness loop. |
| `00:8224` | `6E 81` | `00` | `00:816E` | `00:8223` | Multi-count suspension. |
| `00:827F` | `91 86` | `00` | `00:8691` | `00:827E` | Paired-byte queue. |
| `00:9155` | `4F A5` | `00` | `00:A54F` | `00:9154` | Load checkpoint five. |
| `00:A296` | `7A B4` | `00` | `00:B47A` | `00:A295` | Direct request after checkpoint setup. |
| `00:A299` | `62 81` | `00` | `00:8162` | `00:A298` | Suspend after posting. |
| `00:9ACB` | `7A B4` | `00` | `00:B47A` | `00:9ACA` | Direct request on stage entry. |
| `00:B817` | `5A 81` | `00` | `00:815A` | `00:B816` | Worker task retirement. |
| `06:F3EF` | `23 F5` | `06` | `06:F523` | `00:B47E` | Second startup list with resource $24. |
| `06:F3C7` | `B1 F4` | `06` | `06:F4B1` | `00:B47E` | Stage-zero list with resource $1B. Both caller paths use this pointer. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `00:FFC0` | `007FC0` | `00:8285` | 32 | 1 | 1 | 32 | Header signature, refreshed in WRAM before deciding whether to reload defaults. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:81DA

Resume task zero after the first list.

```asm
; Source    M   X   Instruction       Interpretation
00:81DA   8   8   LDY #$20
00:81DC   8   8   JSR $B47A         ; The reset review traces the $20 request and worker posting.
00:81DF   8   8   JSR $8162         ; The continuation after this one-count suspension is $81E2.
00:81E2   8   8   LDY #$2C          ; Displacement $2C reads the list word at $06:F3EF.
00:81E4   8   8   JSR $B47A         ; Resource $24 expands 1152 bytes at displacement zero.
00:81E7   8   8   JSR $8162
00:81EA   8   8   LDY #$5E          ; Palette setup argument $5E.
00:81EC   8   8   JSL $01805B
00:81F0   8   8   LDX #$00
00:81F2   8   8   JSR $87D7         ; Process the two display ranges before allowing the first device tests.
00:81F5   8   8   LDX #$01
00:81F7   8   8   JSR $87D7
00:81FA   8   8   LDA #$17
00:81FC   8   8   STA $C1           ; Main-screen shadow $17.
00:81FE   8   8   JSR $86F5
00:8201   8   8   JSR $8162
00:8204   8   8   LDY #$12          ; A second palette request uses Y=$12.
00:8206   8   8   JSL $01805B
00:820A   8   8   JSR $D8D2         ; Run the diagnostic and its waits on the same task stack.
00:820D   8   8   LDA $7EFFFF       ; Read bank $7E explicitly. Reset wrote zero here at $00:800E.
00:8211   8   8   BNE $00:8226      ; Skip the extra setup when this byte already holds a nonzero value.
00:8213   8   8   JSR $86F5
00:8216   8   8   JSR $8162
00:8219   8   8   LDA #$06
00:821B   8   8   JSR $8691         ; Selector six for the separate paired-byte queue.
00:821E   8   8   JSR $861F
00:8221   8   8   LDA #$78
00:8223   8   8   JSR $816E         ; Ask for 120 scheduler counts. The following routine decides the command gate.
```

### 00:827C

Compare and replace the 32-byte header mirror.

```asm
; Source    M   X   Instruction       Interpretation
00:827C   8   8   LDA #$05
00:827E   8   8   JSR $8691         ; Return from selector five in byte widths.
00:8281   8   8   LDX #$1F
00:8283   8   8   LDY #$00
00:8285   8   8   LDA $00FFC0,X     ; Read $00:FFC0..FFDF in descending order, independent of DBR.
00:8289   8   8   CMP $7EFFA0,X
00:828D   8   8   STA $7EFFA0,X     ; Always rewrite the mirror. STA leaves the preceding equality flags intact.
00:8291   8   8   BEQ $00:8294
00:8293   8   8   INY               ; Only mismatches increase Y.
00:8294   8   8   DEX
00:8295   8   8   BPL $00:8285
00:8297   8   8   DEY               ; Zero mismatches wrap to $FF. Counts 1 through 32 give nonnegative results.
00:8298   8   8   BPL $00:82FA      ; Any difference selects the existing defaults copy before the binding checks.
00:829A   8   8   LDA $7EFFC8       ; Otherwise accept a bitwise union of zero or $11.
00:829E   8   8   ORA $7EFFC9
00:82A2   8   8   BEQ $00:82A8
00:82A4   8   8   CMP #$11
00:82A6   8   8   BNE $00:82FA
00:82A8   8   8   LDA $7EFFCA
00:82AC   8   8   CMP #$F7          ; The next setting must be $F7 or $F8. The six-slot checks follow at $82B4.
00:82AE   8   8   BEQ $00:82B4
00:82B0   8   8   CMP #$F8
00:82B2   8   8   BNE $00:82FA
```

### 00:88C0

First interruption point after secondary state two is installed.

```asm
; Source    M   X   Instruction       Interpretation
00:88C0   8   8   LDX $39           ; The original dispatch table is reviewed in x3-additional-checkpoints-00.
00:88C2   8   8   BEQ $00:88E0
00:88C4   8   8   LDA $AD           ; The Start variant supplies $10 at this read. Without it the next dispatch reaches the checkpoint path.
00:88C6   8   8   BIT #$10
00:88C8   8   8   BEQ $00:88E0
00:88CA   8   8   LDA #$01
00:88CC   8   8   TRB $1FB2         ; Taking the interruption resets the progression via the existing $88CF sequence.
```

### 00:9149

Scripted checkpoint route.

```asm
; Source    M   X   Instruction       Interpretation
00:9149   8   8   STZ $1FAE         ; The first $911B record selected $9133, which already ran $A52B.
00:914C   8   8   STZ $1FD1
00:914F   8   8   LDA #$05
00:9151   8   8   STA $1FB5         ; Write checkpoint five, before entering the checkpoint loader.
00:9154   8   8   JSR $A54F
```

### 00:A28E

Stage-zero branch of that loader.

```asm
; Source    M   X   Instruction       Interpretation
00:A28E   8   8   LDA $1FAE
00:A291   8   8   BNE $00:A2AA
00:A293   8   8   LDY #$04          ; Select list $04 even though the checkpoint is five.
00:A295   8   8   JSR $B47A         ; First resource $1B in the unskipped test.
00:A298   8   8   JSR $8162
00:A29B   8   8   LDA $1FB5
00:A29E   8   8   CMP #$03          ; Only checkpoint three would require another direct request here.
00:A2A0   8   8   BNE $00:A2AA
```

### 00:9ABC

Alternate path through New Game.

```asm
; Source    M   X   Instruction       Interpretation
00:9ABC   8   8   LDA $1FAE         ; The two supplied Start reads lead to stage zero, checkpoint zero.
00:9ABF   8   8   CMP #$0E
00:9AC1   8   8   BNE $00:9AC5
00:9AC3   8   8   LDA #$0B
00:9AC5   8   8   ASL A             ; The selected stage contributes twice its index after the $0E alias.
00:9AC6   8   8   CLC
00:9AC7   8   8   ADC #$04          ; Stage zero selects the same $04 list.
00:9AC9   8   8   TAY
00:9ACA   8   8   JSR $B47A         ; First $1B when the scripted sequence was skipped.
```

### 00:B47A

Direct loader prefix.

```asm
; Source    M   X   Instruction       Interpretation
00:B47A   8   8   REP #$20
00:B47C  16   8   STZ $F9           ; Reset the staging displacement for a direct request.
00:B47E  16   8   LDA $F3C3,Y       ; Byte Y holds the word displacement. Read in bank $06.
00:B481  16   8   STA $10
```

### 00:B80C

Worker cursor before retirement.

```asm
; Source    M   X   Instruction       Interpretation
00:B80C   8  16   PLB               ; Recover DBR=$06. M8, X16 at the end of decoding.
00:B80D   8  16   CPX #$8001
00:B810   8  16   BCS $00:B810
00:B812   8  16   STX $F9           ; After $1B this is $7DA0, the exclusive end of the output.
00:B814   8  16   STZ $F5           ; Clear the low waiting byte.
00:B816   8  16   JMP $815A
```

### 00:B4A2

Direct caller restores the original starting offset.

```asm
; Source    M   X   Instruction       Interpretation
00:B4A2  16   8   PHX               ; Save the narrow queue displacement.
00:B4A3  16   8   REP #$10
00:B4A5  16  16   LDA $98
00:B4A7  16  16   AND #$00FF
00:B4AA  16  16   ASL A
00:B4AB  16  16   TAX
00:B4AC  16  16   LDA $7F8000,X     ; Resource $1B reads $7F:8036. The worker stored its initial offset here.
00:B4B0  16  16   STA $06
00:B4B2  16  16   STA $F9           ; Overwrite $7DA0 with zero before emitting the queue record.
00:B4B4  16  16   SEP #$10
00:B4B6  16   8   PLX               ; Restore byte X. The transfer count comes from the list at $06:F4B2, independent of the output end.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-additional-checkpoints-00.md`
- `docs/parity/native-code/x3/x3-shared-0087d7.md`
- `docs/parity/native-code/x3/x3-shared-0084ca.md`
- `docs/parity/native-code/x3/x3-shared-00e49e.md`
- `docs/parity/native-code/x3/x3-shared-00b297.md`
- `docs/parity/native-code/x3/x3-shared-00a52b.md`
- `docs/parity/native-code/x3/x3-resource-worker.md`
- `docs/parity/native-code/x3/x3-service-00b1dc.md`
- `docs/parity/native-stage-tails/README.md`
- `EnemyExtractor/GraphicsDecoder.cs`
- `XSharp/Engine/Demos/X3StageOpening.cs`

## Open questions

- Regression. test_x3_boot_tail.py starts with the widths and carry after XCE at $00:8003. Without input the first stage-zero transfer follows $00:890E, $00:9133, $00:A54F and $00:A295. Worker resources in order are $0F, $24, $0F, $0F, $83 and $1B. The first transfer in question belongs to checkpoint five, before ordinary New Game.
- Supply $AD=$10 at the reads $00:88C4 and $00:8F6D only. The route through the title to $00:9ACA requests $0F, $24, $0F, $01, $13, $14, $0F, $13, $0F and $1B. The large clear at $00:90F6 writes $7E:A5FE down to $7E:2800 in words. The separate graphics clear starts at $7F:8000. Neither intersects the 96 bytes.
- Every observed worker starts at displacement zero. The test checks every store below $7F:8000 and the ordered $0500 queue via $7E:2239. The final request covers 32256 bytes starting at $7F:0000 for VRAM word $1100, after 32160 worker writes. Only this descriptor reads the supplied tail $7F:7DA0..7DFF. That covers VRAM words $4FD0..4FFF. No CPU store or WMDATA request establishes a value there on either tested path.
- Bounds. The probe grants the scheduler immediately, serializes the slot $10 and $40 tasks over shared WRAM, supplies ready CX4 diagnostics and intercepts calls to $00:83D5 and $00:84CA. Only the queue portion of NMI is executed. The observations stop at $420B. Check the cold WRAM pattern and possible intervening writers independently on a complete system.
- XSharp. GraphicsDecoder.Decompress produces only the requested output size. X3StageOpening.ReadRemaining recognizes a separate Catfish handoff and cannot establish these stage-zero staging bytes. Retain known WRAM history when comparing the transfer. The X2 stage-select path in docs/parity/native-stage-tails/README.md has a different result because an earlier resource $37 reaches its entire tail.
- Independent capture. In the no-Start BSNESv115+ run described in docs/parity/cloud-reviews/engine-replies.md, frame 636 reached $00:890E and all six list and resource pairs matched. The last store at $7F:7D9F occurred on frame 724 with no callback in the next 96 bytes. Frame 726 still showed the old VRAM at $7E:226D and $7E:2270. The first sampled equality with the startup WRAM tail was at $7E:2271. Those frame numbers describe one emulator run. They do not follow from the CPU grant counts.

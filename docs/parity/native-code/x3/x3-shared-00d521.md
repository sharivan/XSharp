# X3 — Pause health bar, four-point segments and the short final cell

$00:D521 (headerless file offset $005521). Both callers use A=$30, byte indexes, DBR=$06 and binary arithmetic. Reserve transfer has D=$1ED8, opening setup has D zero. Absolute addressing makes the queue producer independent of D. For an ordinary even capacity of 16 through 32 let q be capacity divided by four with the remainder discarded. One inline request targets VRAM word $5953 and carries q plus two words. The cursor grows by 2q plus eight bytes. This extends the reserve and label reviews through the health request and the order of the three outgoing records on a one-tank update.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $0000 | 1 | Capacity bit one, either zero or two. | `00:D547`, `00:D592` |
| Low WRAM | $0002 | 1 | Remaining full-width segment positions. | `00:D54F`, `00:D58D` |
| Low WRAM | $0004 | 1 | Remaining health after each segment. The short end reads it without further decrement. | `00:D562`, `00:D56E`, `00:D57D`, `00:D5A7` |
| Low WRAM | $0006 | 2 | Zero low byte and attribute high byte. | `00:D521`, `00:D524`, `00:D53A`, `00:D585` |
| Low WRAM | $00A5 | 1 | Committed queue end and next starting offset. | `00:D527`, `00:D5B5`, `08:827F`, `08:82CA` |
| Record at $0600 plus old cursor | +$00 | 4 | Mode, little-endian VRAM destination, then payload length in bytes. | `00:D52C`, `00:D534`, `00:D556`, `08:8290`, `08:8296`, `08:82A2` |
| Record at $0600 plus old cursor | +$04 | 2 | Leading word, followed by q segment words and one final word. | `00:D53D`, `00:D582`, `00:D599`, `00:D5AA` |
| Low WRAM | $09FF | 1 | Raw current health. The writer never changes it. | `00:C90F`, `00:C918`, `00:D55F` |
| Low WRAM | $1FD2 | 1 | Maximum health. The producer does no range check. | `00:C912`, `00:D542`, `00:D54A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:C930` | `AC CE` | `00` | `00:CEAC` | `00:C92F` | Completion repack. |
| `00:C939` | `21 D5` | `00` | `00:D521` | `00:C938` | Health after reserve spending. |
| `00:C93C` | `85 D4` | `00` | `00:D485` | `00:C93B` | Reserve refresh. |
| `00:CC6F` | `85 D4` | `00` | `00:D485` | `00:CC6E` | Opening reserve refresh. |
| `00:CC72` | `62 81` | `00` | `00:8162` | `00:CC71` | Boundary before health. |
| `00:CC77` | `21 D5` | `00` | `00:D521` | `00:CC76` | Opening health request. |
| `00:CC7A` | `62 81` | `00` | `00:8162` | `00:CC79` | Boundary after health. |
| `00:CC7F` | `15 D4` | `00` | `00:D415` | `00:CC7E` | Opening label. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D521

Header, count, current health and a partial segment.

```asm
; Source    M   X   Instruction       Interpretation
00:D521   8   8   STA $0007         ; Remember the attribute byte at absolute $0007.
00:D524   8   8   STZ $0006         ; Prepare the word $3000.
00:D527   8   8   LDX $00A5         ; Read the committed end as an eight-bit index.
00:D52A   8   8   LDA #$80
00:D52C   8   8   STA $0600,X       ; Mode $80 increments the destination after the high byte.
00:D52F   8   8   REP #$20
00:D531  16   8   LDA #$5953
00:D534  16   8   STA $0601,X       ; Destination word $5953.
00:D537  16   8   LDA #$0010
00:D53A  16   8   ORA $0006
00:D53D  16   8   STA $0604,X       ; Leading word $3010. B remains the attribute after narrowing.
00:D540  16   8   SEP #$20
00:D542   8   8   LDA $1FD2
00:D545   8   8   AND #$02          ; Keep bit one for the short final cell. Bit zero has no effect.
00:D547   8   8   STA $0000
00:D54A   8   8   LDA $1FD2
00:D54D   8   8   LSR A
00:D54E   8   8   LSR A
00:D54F   8   8   STA $0002         ; q is the number of full-width segment positions.
00:D552   8   8   ASL A
00:D553   8   8   CLC
00:D554   8   8   ADC #$04
00:D556   8   8   STA $0603,X       ; Byte count 2q + 4 includes both end words and excludes the four-byte header.
00:D559   8   8   INX
00:D55A   8   8   INX
00:D55B   8   8   INX
00:D55C   8   8   INX
00:D55D   8   8   INX
00:D55E   8   8   INX               ; Six increments skip the header and leading word.
00:D55F   8   8   LDA $09FF         ; Use the complete health byte, without the admission mask from $00:C8AB.
00:D562   8   8   STA $0004
00:D565   8   8   LDA $0004
00:D568   8   8   BEQ $00:D576      ; Zero takes the empty segment path.
00:D56A   8   8   CMP #$04
00:D56C   8   8   BCS $00:D57A      ; Four or more permits a full segment.
00:D56E   8   8   STZ $0004         ; For one through three clear the residual but keep A unchanged.
00:D571   8   8   CLC
00:D572   8   8   ADC #$11          ; Produce $12, $13 or $14.
00:D574   8   8   BRA $00:D582
```

### 00:D576

Empty segment.

```asm
; Source    M   X   Instruction       Interpretation
00:D576   8   8   LDA #$11          ; No further reduction is needed.
00:D578   8   8   BRA $00:D582
```

### 00:D57A

Full segment, common store and ordinary end.

```asm
; Source    M   X   Instruction       Interpretation
00:D57A   8   8   SEC
00:D57B   8   8   SBC #$04          ; Spend four points.
00:D57D   8   8   STA $0004
00:D580   8   8   LDA #$15          ; Full segment index $15.
00:D582   8   8   STA $0600,X       ; Write the segment index and then the saved attribute.
00:D585   8   8   LDA $0007
00:D588   8   8   STA $0601,X
00:D58B   8   8   INX
00:D58C   8   8   INX
00:D58D   8   8   DEC $0002         ; The loop tests only after emitting a word. A zero initial count would take 256 iterations.
00:D590   8   8   BNE $00:D565
00:D592   8   8   LDA $0000
00:D595   8   8   BNE $00:D5A4      ; Bit one of capacity chooses the alternate end.
00:D597   8   8   LDA #$16          ; A multiple-of-four capacity ends in $3016 even when the last segment is full.
00:D599   8   8   STA $0600,X
00:D59C   8   8   LDA $0007
00:D59F   8   8   STA $0601,X
00:D5A2   8   8   BRA $00:D5B3
```

### 00:D5A4

Short end and common publication.

```asm
; Source    M   X   Instruction       Interpretation
00:D5A4   8   8   LDA #$17
00:D5A6   8   8   CLC
00:D5A7   8   8   ADC $0004         ; For valid even capacities with two extra points, add zero through two. No clamp prevents a larger synthetic remainder.
00:D5AA   8   8   STA $0600,X
00:D5AD   8   8   LDA $0007
00:D5B0   8   8   STA $0601,X
00:D5B3   8   8   INX               ; Advance over the last word.
00:D5B4   8   8   INX
00:D5B5   8   8   STX $00A5         ; Publish only after all payload stores. X wraps independently of absolute indexed addresses.
00:D5B8   8   8   RTS               ; M8/X8, B:A=$3030 at both callers. D, DBR and Y survive. X is the new cursor and sets N/Z. For the 225 valid capacity and health pairs V clears. C is set only for a multiple-of-four capacity and a positive multiple-of-four health.
```

### 00:C90F

Reserve transfer from the earlier pause review.

```asm
; Source    M   X   Instruction       Interpretation
00:C90F   8   8   LDA $09FF
00:C912   8   8   CMP $1FD2
00:C915   8   8   BEQ $00:C91B      ; Equality skips only the health increment.
00:C917   8   8   INC A
00:C918   8   8   STA $09FF         ; Commit new health before scheduling its bar.
00:C91B   8   8   DEC $2B           ; Consume a budget step even when health is full.
00:C91D   8   8   LDA $2D
00:C91F   8   8   BEQ $00:C926
00:C921   8   8   LDA $2B
00:C923   8   8   LSR A
00:C924   8   8   BCC $00:C92B
00:C926   8   8   LDX $2C
00:C928   8   8   DEC $1FB7,X
00:C92B   8   8   LDA $2B
00:C92D   8   8   BNE $00:C936
00:C92F   8   8   JSR $CEAC         ; Repack first on the last visit.
00:C932   8   8   STZ $34
00:C934   8   8   STZ $03
00:C936   8   8   LDA #$30
00:C938   8   8   JSR $D521         ; Health first, using the post-transfer byte.
00:C93B   8   8   JSR $D485         ; Follow with the pair of reserve records for each owned slot in the prefix.
00:C93E   8   8   RTS
```

### 00:CC6E

Opening setup from the label review.

```asm
; Source    M   X   Instruction       Interpretation
00:CC6E   8   8   JSR $D485         ; Refresh reserves before the health request on this route.
00:CC71   8   8   JSR $8162         ; Scheduler boundary.
00:CC74   8   8   LDA #$30
00:CC76   8   8   JSR $D521         ; Same attribute and health service.
00:CC79   8   8   JSR $8162         ; Another boundary before the label.
00:CC7C   8   8   LDA #$3C
00:CC7E   8   8   JSR $D415         ; Set the inactive label.
00:CC81   8   8   JSR $8162
```

### 08:827F

Consumer shared with the reserve queue.

Executed from `7E:227F` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:827F  7E:227F   8   8   LDA $A5
08:8281  7E:2281   8   8   BEQ $08:82CC      ; A zero end cursor suppresses the entire list.
08:8283  7E:2283   8   8   LDA #$01
08:8285  7E:2285   8   8   STA $4300
08:8288  7E:2288   8   8   LDA #$18
08:828A  7E:228A   8   8   STA $4301
08:828D  7E:228D   8   8   CLC
08:828E  7E:228E   8   8   LDX #$00
08:8290  7E:2290   8   8   LDA $0600,X       ; Read mode $80 for the health request.
08:8293  7E:2293   8   8   STA $2115
08:8296  7E:2296   8   8   LDA $0601,X       ; Destination low then high.
08:8299  7E:2299   8   8   STA $2116
08:829C  7E:229C   8   8   LDA $0602,X
08:829F  7E:229F   8   8   STA $2117
08:82A2  7E:22A2   8   8   LDA $0603,X       ; Read the byte count, excluding header.
08:82A5  7E:22A5   8   8   STA $4305
08:82A8  7E:22A8   8   8   STZ $4306
08:82AB  7E:22AB   8   8   INX
08:82AC  7E:22AC   8   8   INX
08:82AD  7E:22AD   8   8   INX
08:82AE  7E:22AE   8   8   INX
08:82AF  7E:22AF   8   8   STX $4302         ; Channel zero starts at the inline payload.
08:82B2  7E:22B2   8   8   LDA #$06
08:82B4  7E:22B4   8   8   STA $4303
08:82B7  7E:22B7   8   8   STZ $4304
08:82BA  7E:22BA   8   8   LDA #$01
08:82BC  7E:22BC   8   8   STA $420B         ; Issue the request before advancing to the reserve records.
08:82BF  7E:22BF   8   8   TXA
08:82C0  7E:22C0   8   8   ADC $05FF,X
08:82C3  7E:22C3   8   8   BCS $08:82C3      ; A carry here loops locally. There is no producer capacity check.
08:82C5  7E:22C5   8   8   TAX
08:82C6  7E:22C6   8   8   CPX $A5
08:82C8  7E:22C8   8   8   BNE $08:8290
08:82CA  7E:22CA   8   8   STZ $A5           ; Clear the cursor after the last record.
```

## Sources

- `docs/parity/native-code/x3/x3-pause-open.md`
- `docs/parity/native-code/x3/x3-shared-00c8e9.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-00d415.md`
- `XSharp/Engine/NativePauseMenu.cs`
- `XSharpShared/Engine/Menus/X3PauseMenuRaster.cs`
- `XSharp.Tests/X3PauseMenuTests.cs`

## Open questions

- Regression. Sweep all 225 valid capacity and health pairs. Check the 18-point end at health 16, 17 and 18. Execute the relocated consumer on a health update plus the two records for one reserve. Verify the last-step repack, nonterminal order, cursor wrap and a synthetic zero segment count separately.
- X3PauseMenuRaster uses the same leading word, per-segment clamp and final-word split on the accepted domain. GetNativePauseView bounds health and forces an even capacity within 16 through 32. The CPU accepts malformed inputs, including a raw $FF health byte. At capacity 18 that yields final word $3006 through byte wrap. Establish reachability before treating any malformed case as a gameplay divergence.
- The consumer test checks programmed DMA registers only. The maximum simultaneous queue size and display timing in a running menu remain unmeasured.

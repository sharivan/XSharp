# X3 — Pause load groups, the stage $0E alias and the delayed restore source

The X3 USA menu helper runs at $00:CB7B. These two intervals at $00:CB9A (file $004B9A) and $00:CC00 (file $004C00) complete the path between the saved background, the existing player-form decision and the final menu setup. Both take D zero, DBR $06, M8/X8 and binary arithmetic. Program bank zero supplies the short calls. The opening dispatcher had already saved menu D=$1ED8. The output of the second interval at $00:CC2A is a pending task, byte Y, restored X and M16. A is $0101 from the installation. The next SEP narrows A. The outer routine restores status, direct page and DBR before RTS at $00:CC87.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1FAE | 1 | Stage byte. The adjacent byte is masked off. | `00:CC05`, `00:CC08` |
| Low WRAM | $10 | 2 | Little-endian offset of the selected list in bank six. | `00:CC1B`, `00:CC1D` |
| Low WRAM | $98 | 1 | Expansion ID, independent of the low transfer-length byte in the high half of A. | `00:CC21` |
| Low WRAM | $F9 | 2 | Initial output index and later the number of expanded bytes for this job. | `00:CC25`, `00:CC27` |
| Low WRAM | $F5 | 1 | Busy until the slot retires. The standard group service waits on a word at this address. | `00:CB9C`, `00:CC27` |
| Low WRAM | $90 | 4 | Control word $0101 then continuation $B730 installed for the last task. | `00:CC27` |
| Low WRAM | $A4 | 1 | End of the eight-byte descriptor list from the immediate groups. | `00:CB9C`, `00:CBA4`, `00:CBAC`, `00:CC00` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:CB9D` | `7A B4` | `00` | `00:B47A` | `00:CB9C` | Request resource $4C. The service also waits internally for the worker. |
| `00:CBA0` | `62 81` | `00` | `00:8162` | `00:CB9F` | Yield again after queuing 7,584 bytes for VRAM word $1000. |
| `00:CBA5` | `7A B4` | `00` | `00:B47A` | `00:CBA4` | The entry uses the same staging area. |
| `00:CBA8` | `62 81` | `00` | `00:8162` | `00:CBA7` | Separate the 2,048-byte request to word $5000 from the next expansion. |
| `00:CBAD` | `7A B4` | `00` | `00:B47A` | `00:CBAC` | Request 2,048 bytes at word $5800. |
| `00:CBB0` | `62 81` | `00` | `00:8162` | `00:CBAF` | Next run the existing $CBB2 decision. Its fourth call at $CBFD returns to $CC00. |
| `00:CC01` | `62 81` | `00` | `00:8162` | `00:CC00` | Separate the request to word $6800 from the stage expansion. This wait is outside $B47A. |
| `00:CC28` | `11 B7` | `00` | `00:B711` | `00:CC27` | Post to slot $60 with busy byte $F5 set. Return to the existing SEP at $CC2A without polling. |
| `00:CC19` | `C3 F3` | `06` | `06:F3C3` | `00:CC18` | Directory base before adding Y. |
| `06:F3C7` | `B1 F4` | `06` | `06:F4B1` | `00:CC18` | Stage $00. Y=$04. The indirect word $001B supplies ID $1B. |
| `06:F3C9` | `B7 F4` | `06` | `06:F4B7` | `00:CC18` | Stage $01. Y=$06. The indirect word $0027 supplies ID $27. |
| `06:F3CB` | `BD F4` | `06` | `06:F4BD` | `00:CC18` | Stage $02. Y=$08. The indirect word $600C supplies ID $0C. |
| `06:F3CD` | `C3 F4` | `06` | `06:F4C3` | `00:CC18` | Stage $03. Y=$0A. The indirect word $E01C supplies ID $1C. |
| `06:F3CF` | `C9 F4` | `06` | `06:F4C9` | `00:CC18` | Stage $04. Y=$0C. The indirect word $0010 supplies ID $10. |
| `06:F3D1` | `CF F4` | `06` | `06:F4CF` | `00:CC18` | Stage $05. Y=$0E. The indirect word $000E supplies ID $0E. |
| `06:F3D3` | `D5 F4` | `06` | `06:F4D5` | `00:CC18` | Stage $06. Y=$10. The indirect word $C00D supplies ID $0D. |
| `06:F3D5` | `DB F4` | `06` | `06:F4DB` | `00:CC18` | Stage $07. Y=$12. The indirect word $A06C supplies ID $6C. |
| `06:F3D7` | `E1 F4` | `06` | `06:F4E1` | `00:CC18` | Stage $08. Y=$14. The indirect word $C080 supplies ID $80. |
| `06:F3D9` | `E7 F4` | `06` | `06:F4E7` | `00:CC18` | Stage $09. Y=$16. The indirect word $8084 supplies ID $84. |
| `06:F3DB` | `ED F4` | `06` | `06:F4ED` | `00:CC18` | Stage $0A. Y=$18. The indirect word $6079 supplies ID $79. |
| `06:F3DD` | `F3 F4` | `06` | `06:F4F3` | `00:CC18` | Stages $0B and $0E. Y=$1A. The indirect word $207A supplies ID $7A. |
| `06:F3DF` | `F9 F4` | `06` | `06:F4F9` | `00:CC18` | Stage $0C. Y=$1C. The indirect word $C07B supplies ID $7B. |
| `06:F3E1` | `FF F4` | `06` | `06:F4FF` | `00:CC18` | Stage $0D. Y=$1E. The indirect word $407C supplies ID $7C. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:F3C7` | `0373C7` | `00:CC18` | 14 | 2 | 2 | 28 | Operand `06:F3C3`, first byte index 4. Fourteen distinct near pointers. The reader sees the same entry twice in the fifteen-stage sweep. It never reaches offset $20 for stage fourteen. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:CB9A

Start the first menu group after the saved-map yield.

```asm
; Source    M   X   Instruction       Interpretation
00:CB9A   8   8   LDY #$7C          ; Use a byte displacement into the bank-six transfer directory.
00:CB9C   8   8   JSR $B47A         ; Request resource $4C. The service also waits internally for the worker.
00:CB9F   8   8   JSR $8162         ; Yield again after queuing 7,584 bytes for VRAM word $1000.
```

### 00:CBA2

Prepare the second menu group.

```asm
; Source    M   X   Instruction       Interpretation
00:CBA2   8   8   LDY #$84          ; Slot $84 selects resource $4D.
00:CBA4   8   8   JSR $B47A         ; The entry uses the same staging area.
00:CBA7   8   8   JSR $8162         ; Separate the 2,048-byte request to word $5000 from the next expansion.
```

### 00:CBAA

Request the third group before evaluating the player and stage.

```asm
; Source    M   X   Instruction       Interpretation
00:CBAA   8   8   LDY #$7E          ; Slot $7E selects resource $52.
00:CBAC   8   8   JSR $B47A         ; Request 2,048 bytes at word $5800.
00:CBAF   8   8   JSR $8162         ; Next run the existing $CBB2 decision. Its fourth call at $CBFD returns to $CC00.
```

### 00:CC00

Yield after the conditional fourth group.

```asm
; Source    M   X   Instruction       Interpretation
00:CC00   8   8   JSR $8162         ; Separate the request to word $6800 from the stage expansion. This wait is outside $B47A.
```

### 00:CC03

Read only the low stage byte and handle the last stage specially.

```asm
; Source    M   X   Instruction       Interpretation
00:CC03   8   8   REP #$21          ; M becomes 16, carry clears and both indices remain bytes.
00:CC05  16   8   LDA $1FAE         ; Read the adjacent byte too.
00:CC08  16   8   AND #$00FF        ; Remove the high byte before testing the stage.
00:CC0B  16   8   CMP #$000E        ; Compare the word with decimal 14. The later ASL replaces carry.
00:CC0E  16   8   BNE $00:CC13      ; Every other value uses the stage unchanged. No range check here.
```

### 00:CC10

Stage $0E reuses $0B.

```asm
; Source    M   X   Instruction       Interpretation
00:CC10  16   8   LDA #$000B        ; Substitute eleven without changing the actual stage in memory.
```

### 00:CC13

Read a bank-six near pointer and the first word of its program.

```asm
; Source    M   X   Instruction       Interpretation
00:CC13  16   8   ASL A             ; Scale by two. The masked stage makes carry zero.
00:CC14  16   8   ADC #$0004        ; Add two directory words in binary, with a zero carry from ASL.
00:CC17  16   8   TAY               ; Transfer only the low byte. The tested stage range gives Y=$04 through $1E.
00:CC18  16   8   LDA $F3C3,Y       ; Use DBR=$06 and the byte index. Stage $0E selects $06:F3DD, the same entry as $0B.
00:CC1B  16   8   STA $10           ; Store the offset on direct page zero.
00:CC1D  16   8   LDA ($10)         ; Dereference through DBR. Only the low byte identifies the resource. The upper byte is the low length byte.
```

### 00:CC1F

Install the expansion task without queuing its list.

```asm
; Source    M   X   Instruction       Interpretation
00:CC1F  16   8   SEP #$20          ; Keep the upper half of A while narrowing.
00:CC21   8   8   STA $98           ; Store only the ID. The adjacent byte $99 must already be zero when the worker runs.
00:CC23   8   8   REP #$20          ; Return to word A and keep byte indices.
00:CC25  16   8   STZ $F9           ; Reset both destination bytes. The worker will start at $7F:0000.
00:CC27  16   8   JSR $B711         ; Post to slot $60 with busy byte $F5 set. Return to the existing SEP at $CC2A without polling.
```

## Sources

- `docs/parity/native-code/x3/x3-pause-open.md`
- `docs/parity/native-code/x3/x3-shared-00cd6e.md`
- `docs/parity/native-code/x3/x3-shared-00d5b9.md`
- `docs/parity/native-code/x3/x3-shared-00d415.md`
- `docs/parity/native-code/x3/x3-shared-00cc88.md`
- `docs/parity/native-code/x3/x3-shared-00a52b.md`
- `docs/parity/native-code/x3/x3-service-00872f.md`
- `docs/parity/native-code/x3/x3-resource-worker.md`
- `docs/parity/native-code/x3/x3-shared-00b819.md`
- `docs/parity/native-stage-jobs/x3.md`
- `tools/parity/test_x3_pause_staging.py`
- `tools/parity/test_x3_gauntlet_rooms.py`
- `tools/PauseMenuExtractor/Program.cs`
- `XSharpShared/Engine/Menus/X3PauseMenuController.cs`
- `XSharpShared/Engine/Menus/NativePauseMenuClock.cs`

## Open questions

- On stage $0E, $00:CC10 substitutes $0B and indexes $06:F3DD (file $0373DD). This points to $06:F4F3. The first word is $207A. The worker starts resource $7A and writes 23,584 bytes from $7F:0000. The direct stage row at displacement $20 instead points at $06:F505, ID $0F with 2,560 bytes. That is the editor's direct-row control in native-stage-jobs. It would not cover the later restore. No write changes the stage byte.
- In the X3 pause test count the first main-task grant as one. Use 32 capacity, 16 HP, ordinary player action, a clear busy byte and the initial foreground at camera (0,0). Force a close dispatch with brightness 15 after the opening returns. The immediate groups expand on grants 2, 4, 6 and 8, then submit at the boundaries after grants 3, 5, 7 and 9. The fourth group uses $94 for page zero, $92 for page two or $96 for page four. The next worker starts on grant 10. It has already retired at $00:CC4F on grant 11. The caller requests a separate descriptor with Y=$92 on grant 10. Its directory is $06:97AD, so this is independent of the $92 group selected for page two.
- The closing helper uses $00:CCAD with Y zero. At the boundary after grant 33, the copied $7E:2239 consumer requests 11,776 bytes from $7F:0000 to VRAM word $1100. Every byte of that prefix was written in order by the stage worker. The first subsequent write to the interval arrives on grant 34 in this setup. The open and close calls both return with D=$1ED8, DBR=$06 and byte widths. All fifteen tested stages preserve the complete prefix through the request. Grant totals at the second return depend on stage.
- Use python -B tools/parity/test_x3_pause_staging.py --complete for all fifteen opening and closing paths. The normal test exercises the $0E path and checks all fifteen pointer selections separately. The isolated wrap test stops before the table read for out-of-domain stages. No selector above fourteen is claimed reachable.
- This scheduler grants the worker to completion and drains the two command lists between passes. It supplies the discarded port read at $213A and leaves the actual saved video data unmodelled. It omits menu navigation, display output, the gameplay tail and the time spent paused. The measured grants cannot be used as emulator frame numbers.
- PauseMenuExtractor requires $1F11=4 on its X3 base capture. X3PauseMenuController deliberately disables switching characters. NativePauseMenuClock uses sampled timing. These do not establish the source or lifetime of the staged bytes in the renderer. No managed image difference is inferred here.
- X1 and X2 use independent staging directories. The $0E substitution and the prefix bound above apply only to this X3 caller.

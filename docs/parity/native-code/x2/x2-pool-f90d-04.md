# X2 — Shoryuken weapon $04 and independently scheduled trail $09

Player action $42 requests weapon $04 once after preparation. The weapon follows integer player position while masked HP is nonzero, the action persists and player VY is nonnegative. Its suppression byte equals $09CC bit zero. Odd samples request a separate $09 trail instead of permitting the receiver scan. Only trail initialization consumes the two random draws. The weapon delays release by one dispatch, while each trail tests player latch $0A7D bit four and its own 32-count lifetime.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player, D=$09D8 | +$02 | 1 | Action $42 installed after command admission, checked by the weapon at $09DA. | `08:C5AD`, `08:C664`, `08:962F`, `01:8C75`, `01:8C78` |
| Player, D=$09D8 | +$03 | 1 | Even byte offsets zero through ten for preparation, launch, diagonal travel, rise, descent and landing. | `08:C666`, `08:B43A`, `08:B44D`, `08:B460`, `08:B4AD`, `08:B4C0`, `08:B4D0` |
| Player, D=$09D8 | +$1D | 1 | High signed VY byte at $09F5. A negative value suppresses the weapon before the following release. | `08:B4BA`, `01:8C7C`, `01:8C7F` |
| Player, D=$09D8 | +$27 | 1 | Raw HP must be $20 at admission. Weapon follow requires only nonzero low seven bits at $09FF. | `08:C5C5`, `08:C5C7`, `01:8C6E`, `01:8C71` |
| Player, D=$09D8 | +$7D | 1 | Shared weapon count at $0A55. Must be zero for admission. Incremented by weapon initialization, decremented in its final state. | `08:C5BD`, `01:8C4B`, `01:8CAA` |
| Player, D=$09D8 | +$A5 | 1 | Action latch at $0A7D. Bit four is set on preparation and cleared on landing completion. Trail tests this independently of weapon health and speed. | `08:B451`, `08:B4FB`, `01:8D05`, `01:8D08` |
| Shared low WRAM | $09CC | 1 | Low bit gates trail generation and weapon suppression. Mapping it to a host frame counter is a timing assumption. | `01:8C96`, `01:8C99`, `01:8C9B` |
| Shared low WRAM | $09D6 | 2 | Shared random state touched twice by each newly initialized trail. | `08:CB45`, `08:CB50`, `08:CB57`, `01:8CDC`, `01:8CFA` |
| Weapon $04, D at $10D8 + $40 times slot | +$00 | 1 | Active byte incremented on allocation. | `08:B517`, `80:D0A8`, `00:DB69` |
| Weapon $04, D at $10D8 + $40 times slot | +$01 | 1 | Even byte offset. Two, four, six and eight share follow code. Only two is assigned by initialization. Ten releases. | `01:8C34`, `01:8C47`, `01:8C83` |
| Weapon $04, D at $10D8 + $40 times slot | +$05 | 2 | Player integer X from $09DD, leaving the weapon fraction untouched. | `01:8C8A`, `01:8C8D` |
| Weapon $04, D at $10D8 + $40 times slot | +$08 | 2 | Player integer Y from $09E0. | `01:8C8F`, `01:8C92` |
| Weapon $04, D at $10D8 + $40 times slot | +$0A | 1 | ID four in $F90D. No direct stage family. | `08:B51C`, `80:D100` |
| Weapon $04, D at $10D8 + $40 times slot | +$11 | 1 | Flags sampled once as player flags AND $70 OR $06. Bit six controls mirrored hit offset and trail direction. | `01:8C52`, `01:8C59`, `08:E2C9`, `08:D890` |
| Weapon $04, D at $10D8 + $40 times slot | +$12 | 1 | Zero chooses the $0740 queue. | `01:8C50`, `00:D886`, `00:D8BC` |
| Weapon $04, D at $10D8 + $40 times slot | +$16 | 1 | Group $40, sequence zero. Three records two advances each with a -9 loop displacement. | `01:8C66`, `01:8C6A`, `01:8CA2`, `08:C68C` |
| Weapon $04, D at $10D8 + $40 times slot | +$20 | 2 | Near pointer $06:B690. Signed center offset (-6,-8) before mirroring, radii (12,23). | `01:8C60`, `08:D86D`, `08:D8BD`, `08:D8A9`, `08:D8B4`, `08:D913` |
| Weapon $04, D at $10D8 + $40 times slot | +$30 | 1 | Receiver skip byte. Zero eligible, one requests a trail, $0A pending release. | `01:8C49`, `01:8C85`, `01:8C9B`, `08:D7B6`, `08:D7B9` |
| Trail $09, D at $0B48 + $20 times slot | +$00 | 1 | Activation byte. Cleared with state by the short release helper. | `01:8CB7`, `80:D10F`, `00:DB5E` |
| Trail $09, D at $0B48 + $20 times slot | +$01 | 1 | Zero initializes and increments once. Any nonzero dispatch checks the latch. | `01:8CCC`, `01:8CCE`, `01:8CD0` |
| Trail $09, D at $0B48 + $20 times slot | +$04 | 3 | X position in 1/256 pixels. Integer copied from weapon, low fraction retained. | `08:E2D6`, `00:D9B6`, `00:D9C3` |
| Trail $09, D at $0B48 + $20 times slot | +$07 | 3 | Y position with retained fraction. Integration subtracts signed VY. | `08:E2DB`, `00:D9CC`, `00:D9DF` |
| Trail $09, D at $0B48 + $20 times slot | +$0A | 1 | ID nine in the independent $F9EA pool. | `01:8CBC`, `80:D153` |
| Trail $09, D at $0B48 + $20 times slot | +$10 | 1 | 32-count lifetime. Up to 31 motion and queue requests. | `01:8CD8`, `01:8D10`, `01:8D12` |
| Trail $09, D at $0B48 + $20 times slot | +$11 | 1 | Inherited facing bit six becomes V via word BIT on +$10. Set means negate VX. | `08:E2CB`, `01:8CE7`, `01:8CE9` |
| Trail $09, D at $0B48 + $20 times slot | +$16 | 1 | Group $40 sequences one and two each start with duration sixteen and bit seven set. Trail updates never call the animation advance helper. | `01:8CD4`, `01:8D00`, `01:8D01` |
| Trail $09, D at $0B48 + $20 times slot | +$1A | 2 | Signed VX magnitude 256..511 subpixels per update. No horizontal acceleration. | `01:8CE4`, `01:8CEF`, `00:D936` |
| Trail $09, D at $0B48 + $20 times slot | +$1C | 2 | VY zero initially, then decreases by eight subpixels per motion update. | `01:8CF1`, `00:D928` |
| Trail $09, D at $0B48 + $20 times slot | +$1E | 2 | Two magnitude bytes ordered vertical eight and horizontal zero. | `01:8CF6`, `00:D91D`, `00:D92B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:D88F` | `B0 D8` | `00` | `00:D8B0` | `00:D88C` | Weapon queue zero. Trail queue offset depends on slot state. |
| `01:8C39` | `45 8C` | `01` | `01:8C45` | `01:8C36` | Weapon state +$00, program-bank word. |
| `01:8C3B` | `6E 8C` | `01` | `01:8C6E` | `01:8C36` | Weapon state +$02, program-bank word. |
| `01:8C3D` | `6E 8C` | `01` | `01:8C6E` | `01:8C36` | Weapon state +$04, program-bank word. |
| `01:8C3F` | `6E 8C` | `01` | `01:8C6E` | `01:8C36` | Weapon state +$06, program-bank word. |
| `01:8C41` | `6E 8C` | `01` | `01:8C6E` | `01:8C36` | Weapon state +$08, program-bank word. |
| `01:8C43` | `AA 8C` | `01` | `01:8CAA` | `01:8C36` | Weapon state +$0A, program-bank word. |
| `01:8C5E` | `90 B6` | `06` | `06:B690` | `01:8C5D` | Immediate near descriptor word stored at +$20. The collision helper indexes the signed offsets and radii in DB $06. |
| `01:8C6B` | `90 C6 08` | encoded | `08:C690` | `01:8C6A` | Initialize sequence zero. The next instruction runs on this same dispatch. |
| `01:8CA0` | `B1 8C` | `01` | `01:8CB1` | `01:8C9F` | Odd requests one trail. |
| `01:8CA3` | `73 C6 08` | encoded | `08:C673` | `01:8CA2` | Advance the sequence on both paths, even on the first dispatch. |
| `01:8CA7` | `59 D8 00` | encoded | `00:D859` | `01:8CA6` | Queue the weapon. |
| `01:8CAE` | `67 DB 00` | encoded | `00:DB67` | `01:8CAD` | Release extended record. |
| `01:8CB2` | `B1 DA 00` | encoded | `00:DAB1` | `01:8CB1` | The $0B48 allocator returns byte A with word indexes. |
| `01:8CC0` | `C9 E2 08` | encoded | `08:E2C9` | `01:8CBF` | Copy flags and +$18 with byte A. |
| `01:8CC6` | `D4 E2 08` | encoded | `08:E2D4` | `01:8CC5` | Copy integer position only. |
| `01:8CDD` | `42 CB 08` | encoded | `08:CB42` | `01:8CDC` | First RNG call with word A. |
| `01:8CFB` | `42 CB 08` | encoded | `08:CB42` | `01:8CFA` | Second RNG call with byte A. |
| `01:8D02` | `90 C6 08` | encoded | `08:C690` | `01:8D01` | Tail-call initialization only. No initial movement or queue. |
| `01:8D0D` | `5C DB 00` | encoded | `00:DB5C` | `01:8D0C` | Release immediately if clear or timer reaches zero. |
| `01:8D15` | `19 D9 00` | encoded | `00:D919` | `01:8D14` | Apply acceleration before integrating. |
| `01:8D19` | `59 D8 00` | encoded | `00:D859` | `01:8D18` | Try the visibility queue. No animation advance or local offscreen retirement. |
| `08:9676` | `3A B4` | `08` | `08:B43A` | `08:9631` | Player offset $42 selects Shoryuken. |
| `08:B43F` | `4B B4` | `08` | `08:B44B` | `08:B43C` | Player action $42 +$00, program-bank word. |
| `08:B441` | `5A B4` | `08` | `08:B45A` | `08:B43C` | Player action $42 +$02, program-bank word. |
| `08:B443` | `95 B4` | `08` | `08:B495` | `08:B43C` | Player action $42 +$04, program-bank word. |
| `08:B445` | `B6 B4` | `08` | `08:B4B6` | `08:B43C` | Player action $42 +$06, program-bank word. |
| `08:B447` | `C8 B4` | `08` | `08:B4C8` | `08:B43C` | Player action $42 +$08, program-bank word. |
| `08:B449` | `E4 B4` | `08` | `08:B4E4` | `08:B43C` | Player action $42 +$0A, program-bank word. |
| `08:B458` | `5A C6` | `08` | `08:C65A` | `08:B457` | Select preparation sequence. |
| `08:B467` | `00 80 01` | encoded | `01:8000` | `08:B466` | Apply shared setup. |
| `08:B46D` | `07 87 00` | encoded | `00:8707` | `08:B46C` | Issue shared command. |
| `08:B471` | `11 B5` | `08` | `08:B511` | `08:B470` | Request one ID $04. Either result reaches the velocity setup. |
| `08:B490` | `5A C6` | `08` | `08:C65A` | `08:B48F` | Enter sequence $82. |
| `08:B493` | `5F C6` | `08` | `08:C65F` | `08:B492` | Tail jump to the sequence advance wrapper. |
| `08:B49A` | `19 D9 00` | encoded | `00:D919` | `08:B499` | Subtract horizontal acceleration and integrate. |
| `08:B4A4` | `3A D9 00` | encoded | `00:D93A` | `08:B4A3` | Increase VX while reducing VY. |
| `08:B4B7` | `19 D9 00` | encoded | `00:D919` | `08:B4B6` | Apply acceleration and displacement. |
| `08:B4C5` | `5A C6` | `08` | `08:C65A` | `08:B4C4` | Select falling sequence. |
| `08:B4D5` | `5A C6` | `08` | `08:C65A` | `08:B4D4` | Select landing sequence. |
| `08:B4D8` | `19 D9 00` | encoded | `00:D919` | `08:B4D7` | Integrate before clamping. |
| `08:B4E9` | `B4 B9` | `08` | `08:B9B4` | `08:B4E8` | Invoke player reset. |
| `08:B4F6` | `00 80 01` | encoded | `01:8000` | `08:B4F5` | Release the player latch after landing. |
| `08:B50F` | `5F C6` | `08` | `08:C65F` | `08:B50E` | Advance its sequence. |
| `08:B512` | `02 DB 00` | encoded | `00:DB02` | `08:B511` | Probe $10D8. Allocator returns A8 X16. |
| `08:C5A9` | `B9 C5` | `08` | `08:C5B9` | `08:C5A8` | Check player and progression conditions. |
| `08:C5B0` | `64 C6` | `08` | `08:C664` | `08:C5AF` | Set action $42 and clear phase. |
| `08:C65B` | `90 C6 08` | encoded | `08:C690` | `08:C65A` | Initialize requested sequence. |
| `08:C660` | `73 C6 08` | encoded | `08:C673` | `08:C65F` | Advance current sequence. |
| `08:D7BC` | `65 D8 08` | encoded | `08:D865` | `08:D7BB` | Test the pair. |
| `08:D7C2` | `9B DA` | `08` | `08:DA9B` | `08:D7C1` | Hit enters shared response. |
| `2F:A0C0` | `6C BC 2F` | encoded | `2F:BC6C` | `08:C6A5` | Group $40 indexed by three. The bank is separately loaded by $08:C6AD. |
| `80:D0AD` | `F0 D0` | `80` | `80:D0F0` | `80:D0AC` | Save previous coordinates and dispatch. |
| `80:D0D1` | `FA D0` | `80` | `80:D0FA` | `80:D0D0` | Negative active entries skip the previous-coordinate copy. |
| `80:D0DA` | `59 D8 00` | encoded | `00:D859` | `80:D0D9` | Requeue without advancing the controller. |
| `80:D114` | `4D D1` | `80` | `80:D14D` | `80:D113` | Run the selected small controller. |
| `80:D133` | `4D D1` | `80` | `80:D14D` | `80:D132` | Negative active records still run. |
| `80:D13C` | `59 D8 00` | encoded | `00:D859` | `80:D13B` | Refresh visibility. |
| `80:F915` | `6D F9` | `80` | `80:F96D` | `80:D104` | Selector four doubled to offset eight from $80:F90D. |
| `80:F96E` | `34 8C 01` | encoded | `01:8C34` | `80:F96D` | Long call to $01:8C34 for ID four. |
| `80:F9FC` | `2D FA` | `80` | `80:FA2D` | `80:D157` | Selector nine doubled to offset $12 from $80:F9EA. |
| `80:FA2E` | `CC 8C 01` | encoded | `01:8CCC` | `80:FA2D` | Long call to the separate child controller. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D859

Check the tighter draw window.

```asm
; Source    M   X   Instruction       Interpretation
00:D859   8   8   REP #$20
00:D85B  16   8   SEC
00:D85C  16   8   LDA $05
00:D85E  16   8   SBC $1E5D         ; Subtract camera X.
00:D861  16   8   CLC
00:D862  16   8   ADC #$0020
00:D865  16   8   CMP #$0140
00:D868  16   8   BCS $00:D879      ; Outside -32 through 287 horizontally skips the queue.
00:D86A  16   8   SEC
00:D86B  16   8   LDA $08
00:D86D  16   8   SBC $1E60         ; Subtract camera Y.
00:D870  16   8   CLC
00:D871  16   8   ADC #$0010
00:D874  16   8   CMP #$0100
00:D877  16   8   BCC $00:D87E      ; Within -16 through 239 vertically continues.
00:D879  16   8   SEP #$20
00:D87B   8   8   STZ $0E           ; Clear visibility only. The controller remains allocated.
00:D87D   8   8   RTL
```

### 00:D87E

Select a queue from the record.

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; Set visibility flags $81 before the capacity check.
00:D884   8   8   SEP #$30
00:D886   8   8   LDX $12           ; Use +$12 as a byte offset.
00:D888   8   8   BPL $00:D88C      ; Negative selectors fall back to $0A.
00:D88A   8   8   LDX #$0A
00:D88C   8   8   JMP ($D88F,X)     ; Indirect jump using the program bank.
```

### 00:D8B0

Queue offset $00.

```asm
; Source    M   X   Instruction       Interpretation
00:D8B0   8   8   LDA $00E9
00:D8B3   8   8   CMP #$20
00:D8B5   8   8   BCS $00:D8C4      ; Ignore requests when the count reaches $20.
00:D8B7   8   8   ASL A
00:D8B8   8   8   TAX
00:D8B9   8   8   REP #$20
00:D8BB  16   8   TDC
00:D8BC  16   8   STA $0740,X       ; Append the direct page address at $0740 plus twice the old count.
00:D8BF  16   8   SEP #$20
00:D8C1   8   8   INC $00E9         ; Advance the queue count.
00:D8C4   8   8   RTL
```

### 00:D919

Negative horizontal acceleration.

```asm
; Source    M   X   Instruction       Interpretation
00:D919   8   8   PHP               ; Save widths.
00:D91A   8   8   REP #$20
00:D91C  16   8   SEC
00:D91D  16   8   LDA $1E
00:D91F  16   8   AND #$00FF        ; Use unsigned vertical magnitude.
00:D922  16   8   SBC $1C
00:D924  16   8   EOR #$FFFF
00:D927  16   8   INC A
00:D928  16   8   STA $1C           ; VY becomes old VY minus +$1E.
00:D92A  16   8   SEC
00:D92B  16   8   LDA $1F
00:D92D  16   8   AND #$00FF
00:D930  16   8   SBC $1A
00:D932  16   8   EOR #$FFFF
00:D935  16   8   INC A
00:D936  16   8   STA $1A           ; VX becomes old VX minus +$1F.
00:D938  16   8   BRA $00:D9B0      ; Continue into the common integration tail.
```

### 00:D93A

Positive horizontal acceleration.

```asm
; Source    M   X   Instruction       Interpretation
00:D93A   8   8   PHP
00:D93B   8   8   REP #$20
00:D93D  16   8   SEC
00:D93E  16   8   LDA $1E
00:D940  16   8   AND #$00FF
00:D943  16   8   SBC $1C
00:D945  16   8   EOR #$FFFF
00:D948  16   8   INC A
00:D949  16   8   STA $1C           ; Subtract vertical magnitude.
00:D94B  16   8   CLC
00:D94C  16   8   LDA $1F
00:D94E  16   8   AND #$00FF
00:D951  16   8   ADC $1A
00:D953  16   8   STA $1A           ; Add unsigned horizontal magnitude.
00:D955  16   8   BRA $00:D9B0      ; Share the same integration tail.
```

### 00:D9B0

Apply signed speeds to 24-bit positions.

```asm
; Source    M   X   Instruction       Interpretation
00:D9B0  16   8   REP #$21
00:D9B2  16   8   LDA $04
00:D9B4  16   8   ADC $1A           ; Add VX to X fraction and low integer byte.
00:D9B6  16   8   STA $04
00:D9B8  16   8   SEP #$20
00:D9BA   8   8   LDA #$00
00:D9BC   8   8   BIT $1B
00:D9BE   8   8   BPL $00:D9C1
00:D9C0   8   8   DEC A
00:D9C1   8   8   ADC $06           ; Include carry and sign extension.
00:D9C3   8   8   STA $06
00:D9C5   8   8   REP #$20
00:D9C7  16   8   SEC
00:D9C8  16   8   LDA $07
00:D9CA  16   8   SBC $1C           ; Subtract VY from Y fraction and low integer byte.
00:D9CC  16   8   STA $07
00:D9CE  16   8   SEP #$20
00:D9D0   8   8   STZ $0000
00:D9D3   8   8   BIT $1D
00:D9D5   8   8   BPL $00:D9DA
00:D9D7   8   8   DEC $0000
00:D9DA   8   8   LDA $09
00:D9DC   8   8   SBC $0000         ; Include borrow and sign extension.
00:D9DF   8   8   STA $09
00:D9E1   8   8   PLP               ; Restore the entry status saved by the acceleration helper.
```

### 00:D9E2

Return from the motion helper.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E2   8   8   RTL               ; Both examined callers use byte registers.
```

### 00:DAB1

Look for a free trail slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DAB1   8   8   REP #$30
00:DAB3  16  16   LDX #$0B48        ; Begin at $0B48.
00:DAB6  16  16   LDA $0000,X
00:DAB9  16  16   BEQ $00:DAFF      ; Free header takes common success.
00:DABB  16  16   TXA
00:DABC  16  16   CLC
00:DABD  16  16   ADC #$0020        ; Stride $20.
00:DAC0  16  16   TAX
00:DAC1  16  16   CPX #$0CC8
00:DAC4  16  16   BCC $00:DAB6      ; Limit $0CC8.
00:DAC6  16  16   SEP #$20
00:DAC8   8  16   LDA #$01          ; Failure returns one, X remains wide.
00:DACA   8  16   RTL
```

### 00:DAFF

Common allocation success.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set M and Z, retaining a word index X.
00:DB01   8  16   RTL
```

### 00:DB02

Look for a free weapon slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DB02   8   8   REP #$30
00:DB04  16  16   LDX #$10D8        ; Begin at $10D8.
00:DB07  16  16   LDA $0000,X
00:DB0A  16  16   BEQ $00:DAFF      ; Free header returns through $DAFF.
00:DB0C  16  16   TXA
00:DB0D  16  16   CLC
00:DB0E  16  16   ADC #$0040
00:DB11  16  16   TAX               ; Advance by $40.
00:DB12  16  16   CPX #$1318
00:DB15  16  16   BCC $00:DB07      ; Exclusive end $1318.
00:DB17  16  16   SEP #$20
00:DB19   8  16   LDA #$01          ; Failure returns one and X remains wide.
00:DB1B   8  16   RTL
```

### 00:DB5C

Release the attack.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20
00:DB5E  16   8   STZ $00           ; Clear active and state bytes.
00:DB60  16   8   STZ $02           ; Clear both substate bytes.
00:DB62  16   8   STZ $0E           ; Clear the flag pair.
00:DB64  16   8   SEP #$20          ; Restore byte A.
00:DB66   8   8   RTL
```

### 00:DB67

Release the companion.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Clear active and state bytes.
00:DB6B  16   8   STZ $02
00:DB6D  16   8   STZ $0E
00:DB6F  16   8   STZ $2C           ; Also clear +$2C..2D.
00:DB71  16   8   SEP #$20
00:DB73   8   8   RTL
```

### 01:8C34

Weapon state selector.

```asm
; Source    M   X   Instruction       Interpretation
01:8C34   8   8   LDX $01           ; Use +$01 directly as a byte offset.
01:8C36   8   8   JMP ($8C39,X)     ; Offsets two through eight are aliases.
```

### 01:8C45

Initialize once and fall through into the active test.

```asm
; Source    M   X   Instruction       Interpretation
01:8C45   8   8   LDA #$02
01:8C47   8   8   STA $01           ; State two.
01:8C49   8   8   STZ $30           ; Clear hit suppression.
01:8C4B   8   8   INC $0A55         ; Increment the shared counter.
01:8C4E   8   8   STZ $18
01:8C50   8   8   STZ $12           ; Set queue offset zero.
01:8C52   8   8   LDA $09E9
01:8C55   8   8   AND #$70          ; Preserve bits $70 from player flags.
01:8C57   8   8   ORA #$06
01:8C59   8   8   STA $11           ; OR $06 into the copied flags.
01:8C5B   8   8   REP #$20
01:8C5D  16   8   LDA #$B690
01:8C60  16   8   STA $20           ; Set near hit descriptor $06:B690.
01:8C62  16   8   SEP #$20
01:8C64   8   8   LDA #$40
01:8C66   8   8   STA $16           ; Use group $40.
01:8C68   8   8   LDA #$00
01:8C6A   8   8   JSL $08C690       ; Initialize sequence zero. The next instruction runs on this same dispatch.
```

### 01:8C6E

Follow only during the upward action.

```asm
; Source    M   X   Instruction       Interpretation
01:8C6E   8   8   LDA $09FF
01:8C71   8   8   AND #$7F
01:8C73   8   8   BEQ $01:8C81      ; Masked player HP zero schedules removal.
01:8C75   8   8   LDA $09DA
01:8C78   8   8   CMP #$42
01:8C7A   8   8   BNE $01:8C81      ; Require player action $42.
01:8C7C   8   8   LDA $09F5
01:8C7F   8   8   BPL $01:8C88      ; Continue for nonnegative high byte of player VY, including zero.
01:8C81   8   8   LDA #$0A
01:8C83   8   8   STA $01           ; Otherwise schedule state $0A.
01:8C85   8   8   STA $30           ; Suppress hits immediately.
01:8C87   8   8   RTL               ; Defer the counter decrement and record release.
```

### 01:8C88

Follow player and alternate the weapon and trail phases.

```asm
; Source    M   X   Instruction       Interpretation
01:8C88   8   8   REP #$20
01:8C8A  16   8   LDA $09DD
01:8C8D  16   8   STA $05           ; Copy integer X.
01:8C8F  16   8   LDA $09E0
01:8C92  16   8   STA $08           ; Copy integer Y.
01:8C94  16   8   SEP #$20
01:8C96   8   8   LDA $09CC
01:8C99   8   8   AND #$01          ; Sample bit zero of $09CC.
01:8C9B   8   8   STA $30           ; Nonzero suppresses the weapon in the receiver scan.
01:8C9D   8   8   BEQ $01:8CA2      ; Even skips trail allocation.
01:8C9F   8   8   JSR $8CB1         ; Odd requests one trail.
01:8CA2   8   8   JSL $08C673       ; Advance the sequence on both paths, even on the first dispatch.
01:8CA6   8   8   JML $00D859       ; Queue the weapon.
```

### 01:8CAA

Release on a later dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:8CAA   8   8   DEC $0A55         ; Balance the initial counter increment.
01:8CAD   8   8   JML $00DB67       ; Release extended record.
```

### 01:8CB1

Request a trail slot.

```asm
; Source    M   X   Instruction       Interpretation
01:8CB1   8   8   JSL $00DAB1       ; The $0B48 allocator returns byte A with word indexes.
```

### 01:8CB5

Activate and copy context only if allocated.

```asm
; Source    M   X   Instruction       Interpretation
01:8CB5   8  16   BNE $01:8CC9      ; On failure restore widths without writing a slot or drawing RNG.
01:8CB7   8  16   INC $0000,X       ; Activate.
01:8CBA   8  16   LDA #$09
01:8CBC   8  16   STA $000A,X       ; ID nine in the $F9EA directory.
01:8CBF   8  16   JSL $08E2C9       ; Copy flags and +$18 with byte A.
01:8CC3   8  16   REP #$20          ; Widen A.
01:8CC5  16  16   JSL $08E2D4       ; Copy integer position only.
01:8CC9  16  16   SEP #$30          ; Both exits return byte registers.
01:8CCB   8   8   RTS
```

### 01:8CCC

Initialize a trail on its own first dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:8CCC   8   8   LDX $01
01:8CCE   8   8   BNE $01:8D05      ; Any nonzero state runs the update.
01:8CD0   8   8   INC $01           ; Set state one with INC.
01:8CD2   8   8   LDA #$40
01:8CD4   8   8   STA $16           ; Use the same group $40.
01:8CD6   8   8   LDA #$20
01:8CD8   8   8   STA $10           ; Set lifetime 32.
01:8CDA   8   8   REP #$20
01:8CDC  16   8   JSL $08CB42       ; First RNG call with word A.
01:8CE0  16   8   AND #$00FF
01:8CE3  16   8   CLC
01:8CE4  16   8   ADC #$0100        ; Magnitude $0100 through $01FF in subpixels.
01:8CE7  16   8   BIT $10           ; BIT is word-wide. V reads bit six of +$11, the upper byte of this operand.
01:8CE9  16   8   BVC $01:8CEF      ; If clear keep positive velocity. Otherwise negate.
01:8CEB  16   8   EOR #$FFFF
01:8CEE  16   8   INC A
01:8CEF  16   8   STA $1A           ; Save horizontal speed.
01:8CF1  16   8   STZ $1C           ; Start with zero vertical velocity.
01:8CF3  16   8   LDA #$0008
01:8CF6  16   8   STA $1E           ; Store eight to vertical acceleration and zero to horizontal.
01:8CF8  16   8   SEP #$20
01:8CFA   8   8   JSL $08CB42       ; Second RNG call with byte A.
01:8CFE   8   8   AND #$01
01:8D00   8   8   INC A             ; Pick sequence one or two.
01:8D01   8   8   JML $08C690       ; Tail-call initialization only. No initial movement or queue.
```

### 01:8D05

Test owner latch before decrement.

```asm
; Source    M   X   Instruction       Interpretation
01:8D05   8   8   LDA $0A7D
01:8D08   8   8   BIT #$10          ; Test player +$A5 bit four.
01:8D0A   8   8   BNE $01:8D10      ; While set continue to the countdown.
01:8D0C   8   8   JML $00DB5C       ; Release immediately if clear or timer reaches zero.
```

### 01:8D10

Move and queue on survivor updates.

```asm
; Source    M   X   Instruction       Interpretation
01:8D10   8   8   DEC $10           ; Decrement before motion.
01:8D12   8   8   BEQ $01:8D0C      ; From 32, the 32nd update after initialization releases without moving.
01:8D14   8   8   JSL $00D919       ; Apply acceleration before integrating.
01:8D18   8   8   JML $00D859       ; Try the visibility queue. No animation advance or local offscreen retirement.
```

### 08:962F

Player selector.

```asm
; Source    M   X   Instruction       Interpretation
08:962F   8   8   LDX $02           ; Use player +$02 as byte offset.
08:9631   8   8   JMP ($9634,X)     ; Action $42 reads $08:9676.
```

### 08:B43A

Shoryuken player action.

```asm
; Source    M   X   Instruction       Interpretation
08:B43A   8   8   LDX $03
08:B43C   8   8   JMP ($B43F,X)     ; Six player phases addressed by +$03.
```

### 08:B44B

Arm the player latch.

```asm
; Source    M   X   Instruction       Interpretation
08:B44B   8   8   LDA #$02
08:B44D   8   8   STA $03           ; Choose preparation.
08:B44F   8   8   LDA #$10
08:B451   8   8   TSB $A5           ; Set bit four of player +$A5, absolute $0A7D.
08:B453   8   8   STA $88           ; Set local +$88.
08:B455   8   8   LDA #$81
08:B457   8   8   JMP $C65A         ; Select preparation sequence.
```

### 08:B45A

Finish preparation and request a weapon once.

```asm
; Source    M   X   Instruction       Interpretation
08:B45A   8   8   LDA $0F
08:B45C   8   8   BPL $08:B492      ; Until the old sequence flag becomes negative, advance preparation.
08:B45E   8   8   LDA #$04
08:B460   8   8   STA $03           ; Move player to diagonal step before requesting the weapon.
08:B462   8   8   LDY #$50
08:B464   8   8   LDX #$30
08:B466   8   8   JSL $018000       ; Apply shared setup.
08:B46A   8   8   LDY #$1A
08:B46C   8   8   JSL $008707       ; Issue shared command.
08:B470   8   8   JSR $B511         ; Request one ID $04. Either result reaches the velocity setup.
08:B473   8   8   REP #$20
08:B475  16   8   LDA #$0661
08:B478  16   8   BIT $68
08:B47A  16   8   BVS $08:B47F      ; Use player +$69 bit six to choose signed VX.
08:B47C  16   8   LDA #$F99F
08:B47F  16   8   STA $1A           ; Set VX to plus or minus $0661.
08:B481  16   8   LDA #$08B3
08:B484  16   8   STA $1C           ; Set VY to $08B3.
08:B486  16   8   LDA #$4A54
08:B489  16   8   STA $1E           ; Pair $54 vertical and $4A horizontal deceleration.
08:B48B  16   8   SEP #$20
08:B48D   8   8   LDA #$82
08:B48F   8   8   JMP $C65A         ; Enter sequence $82.
```

### 08:B492

Continue preparation.

```asm
; Source    M   X   Instruction       Interpretation
08:B492   8   8   JMP $C65F         ; Tail jump to the sequence advance wrapper.
```

### 08:B495

Diagonal movement, first direction.

```asm
; Source    M   X   Instruction       Interpretation
08:B495   8   8   BIT $69
08:B497   8   8   BVC $08:B4A3      ; Facing bit clear takes the additive helper.
08:B499   8   8   JSL $00D919       ; Subtract horizontal acceleration and integrate.
08:B49D   8   8   LDA $1B
08:B49F   8   8   BMI $08:B4AB      ; Stop horizontal movement after a negative sign.
08:B4A1   8   8   BRA $08:B4B5      ; Otherwise retain this step.
```

### 08:B4A3

Second direction and sign-crossing transition.

```asm
; Source    M   X   Instruction       Interpretation
08:B4A3   8   8   JSL $00D93A       ; Increase VX while reducing VY.
08:B4A7   8   8   LDA $1B
08:B4A9   8   8   BMI $08:B4B5      ; Negative VX remains in diagonal step.
08:B4AB   8   8   LDA #$06
08:B4AD   8   8   STA $03           ; Enter rise after the final displacement.
08:B4AF   8   8   STZ $1A           ; Clear horizontal velocity low byte.
08:B4B1   8   8   STZ $1B           ; Clear high byte.
08:B4B3   8   8   STZ $1F           ; Clear horizontal acceleration.
08:B4B5   8   8   RTS
```

### 08:B4B6

Rise and cross the apex.

```asm
; Source    M   X   Instruction       Interpretation
08:B4B6   8   8   JSL $00D919       ; Apply acceleration and displacement.
08:B4BA   8   8   LDA $1D
08:B4BC   8   8   BPL $08:B4C7      ; Nonnegative VY continues rise.
08:B4BE   8   8   LDA #$08
08:B4C0   8   8   STA $03           ; Negative enters fall, also terminating the weapon on its next test.
08:B4C2   8   8   LDA #$83
08:B4C4   8   8   JMP $C65A         ; Select falling sequence.
```

### 08:B4C7

Stay in rise.

```asm
; Source    M   X   Instruction       Interpretation
08:B4C7   8   8   RTS               ; Return to the player caller.
```

### 08:B4C8

Test for landing.

```asm
; Source    M   X   Instruction       Interpretation
08:B4C8   8   8   LDA $5E
08:B4CA   8   8   BIT #$04
08:B4CC   8   8   BEQ $08:B4D7      ; If mask $04 is clear, continue motion.
08:B4CE   8   8   LDA #$0A
08:B4D0   8   8   STA $03           ; Enter action step ten.
08:B4D2   8   8   LDA #$84
08:B4D4   8   8   JMP $C65A         ; Select landing sequence.
```

### 08:B4D7

Continue descent.

```asm
; Source    M   X   Instruction       Interpretation
08:B4D7   8   8   JSL $00D919       ; Integrate before clamping.
08:B4DB   8   8   LDA $60
08:B4DD   8   8   CMP $1D
08:B4DF   8   8   BMI $08:B4E3      ; Skip clamp when comparison is negative.
08:B4E1   8   8   STA $1D           ; Write only the high byte of vertical speed.
08:B4E3   8   8   RTS
```

### 08:B4E4

Release the player latch after landing.

```asm
; Source    M   X   Instruction       Interpretation
08:B4E4   8   8   LDA $0F
08:B4E6   8   8   BPL $08:B50E      ; Wait for the landing end marker.
08:B4E8   8   8   JSR $B9B4         ; Invoke player reset.
08:B4EB   8   8   LDA #$01
08:B4ED   8   8   TRB $7E
08:B4EF   8   8   STZ $88           ; Clear +$88.
08:B4F1   8   8   LDX #$30
08:B4F3   8   8   LDY #$40
08:B4F5   8   8   JSL $018000
08:B4F9   8   8   LDA #$10
08:B4FB   8   8   TRB $A5           ; Clear bit $10 at $0A7D. Remaining trails test it on their next update.
08:B4FD   8   8   LDA $A5
08:B4FF   8   8   BIT #$20
08:B501   8   8   BEQ $08:B50D      ; Bit $20 clear finishes here.
08:B503   8   8   LDA #$20
08:B505   8   8   TRB $A5           ; Clear pending bit.
08:B507   8   8   LDA #$1E
08:B509   8   8   STA $02           ; Install action $1E.
08:B50B   8   8   STA $6E           ; Copy it to +$6E.
08:B50D   8   8   RTS
```

### 08:B50E

Continue landing.

```asm
; Source    M   X   Instruction       Interpretation
08:B50E   8   8   JMP $C65F         ; Advance its sequence.
```

### 08:B511

Request the weapon record.

```asm
; Source    M   X   Instruction       Interpretation
08:B511   8   8   JSL $00DB02       ; Probe $10D8. Allocator returns A8 X16.
```

### 08:B515

Commit or abandon the weapon request.

```asm
; Source    M   X   Instruction       Interpretation
08:B515   8  16   BNE $08:B51F      ; On failure no activation and no retry in this player phase.
08:B517   8  16   INC $0000,X       ; Activate one slot.
08:B51A   8  16   LDA #$04
08:B51C   8  16   STA $000A,X       ; ID four. Player coordinates are first copied by the weapon.
08:B51F   8  16   SEP #$10          ; Restore byte indexes.
08:B521   8   8   RTS
```

### 08:C592

Last command step and admission.

```asm
; Source    M   X   Instruction       Interpretation
08:C592   8   8   DEC $80
08:C594   8   8   BNE $08:C598      ; On expiry reset the command step before sampling.
08:C596   8   8   STZ $7F
08:C598   8   8   LDA $39
08:C59A   8   8   EOR $37
08:C59C   8   8   AND $39           ; Check bits of +$39 absent from +$37.
08:C59E   8   8   BIT #$40
08:C5A0   8   8   BNE $08:C5A8      ; Bit six set proceeds to admission.
08:C5A2   8   8   LDA $3B
08:C5A4   8   8   BIT #$40
08:C5A6   8   8   BEQ $08:C5B8      ; Otherwise require bit six of +$3B.
08:C5A8   8   8   JSR $C5B9         ; Check player and progression conditions.
08:C5AB   8   8   BNE $08:C5B8      ; Return on nonzero.
08:C5AD   8   8   LDA #$42
08:C5AF   8   8   JSR $C664         ; Set action $42 and clear phase.
08:C5B2   8   8   LDA #$01
08:C5B4   8   8   TSB $7E           ; Set mode bit zero.
08:C5B6   8   8   STZ $7F           ; Reset command step.
08:C5B8   8   8   RTS
```

### 08:C5B9

Shoryuken admission predicate.

```asm
; Source    M   X   Instruction       Interpretation
08:C5B9   8   8   LDA $8D
08:C5BB   8   8   BNE $08:C5E6      ; Require +$8D zero.
08:C5BD   8   8   LDA $7D
08:C5BF   8   8   BNE $08:C5E6      ; Require +$7D zero. This is $0A55, the same counter as the weapon updates.
08:C5C1   8   8   LDA $33
08:C5C3   8   8   BNE $08:C5E6      ; Require +$33 zero.
08:C5C5   8   8   LDA $27
08:C5C7   8   8   CMP #$20
08:C5C9   8   8   BNE $08:C5E6      ; Require raw HP $20.
08:C5CB   8   8   LDA $1FB1
08:C5CE   8   8   AND #$80
08:C5D0   8   8   CMP #$80
08:C5D2   8   8   BNE $08:C5E6      ; Require $1FB1 bit seven.
08:C5D4   8   8   LDA $02
08:C5D6   8   8   BEQ $08:C5E6      ; Accept action zero.
08:C5D8   8   8   CMP #$02
08:C5DA   8   8   BEQ $08:C5E6      ; Accept two.
08:C5DC   8   8   CMP #$04
08:C5DE   8   8   BEQ $08:C5E6      ; Accept four.
08:C5E0   8   8   CMP #$0A
08:C5E2   8   8   BEQ $08:C5E6      ; Accept ten.
08:C5E4   8   8   CMP #$14          ; Last accepted action $14.
08:C5E6   8   8   RTS               ; Return Z to caller.
```

### 08:C65A

Player sequence wrapper.

```asm
; Source    M   X   Instruction       Interpretation
08:C65A   8   8   JSL $08C690       ; Initialize requested sequence.
08:C65E   8   8   RTS
```

### 08:C65F

Player advance wrapper.

```asm
; Source    M   X   Instruction       Interpretation
08:C65F   8   8   JSL $08C673       ; Advance current sequence.
08:C663   8   8   RTS
```

### 08:C664

Player action setter.

```asm
; Source    M   X   Instruction       Interpretation
08:C664   8   8   STA $02           ; Write action.
08:C666   8   8   STZ $03           ; Start at phase zero.
08:C668   8   8   RTS
```

### 08:C673

Decrement and advance sequence.

```asm
; Source    M   X   Instruction       Interpretation
08:C673   8   8   PHP               ; Preserve caller widths.
08:C674   8   8   PHB
08:C675   8   8   SEP #$30
08:C677   8   8   DEC $13           ; Decrement the duration once.
08:C679   8   8   BNE $08:C6D8      ; Return early if it remains nonzero.
08:C67B   8   8   LDA #$2F
08:C67D   8   8   PHA
08:C67E   8   8   PLB               ; Select DB $2F.
08:C67F   8   8   REP #$21
08:C681  16   8   LDA $14
08:C683  16   8   ADC #$0003        ; Advance by a three-byte record.
08:C686  16   8   LDY $0F
08:C688  16   8   BPL $08:C6C1      ; A clear sign bit advances linearly.
08:C68A  16   8   STA $14
08:C68C  16   8   ADC ($14)         ; A set sign bit adds a relative word after the record.
08:C68E  16   8   BRA $08:C6C1      ; Continue in the common record loader.
```

### 08:C690

Resolve a group and sequence and load one record.

```asm
; Source    M   X   Instruction       Interpretation
08:C690   8   8   PHP               ; Save caller widths.
08:C691   8   8   PHB
08:C692   8   8   REP #$30
08:C694  16  16   STA $000E         ; Save requested selector. Only its low byte is used.
08:C697  16  16   LDA $16
08:C699  16  16   AND #$00FF
08:C69C  16  16   STA $000C         ; Save group as a zero-extended byte.
08:C69F  16  16   ASL A
08:C6A0  16  16   CLC
08:C6A1  16  16   ADC $000C         ; Group times three.
08:C6A4  16  16   TAX
08:C6A5  16  16   LDA $2FA000,X     ; Load low word of a long group pointer.
08:C6A9  16  16   STA $14
08:C6AB  16  16   SEP #$20
08:C6AD   8  16   LDA $2FA002,X     ; Read the bank from the same three-byte entry.
08:C6B1   8  16   PHA
08:C6B2   8  16   PLB               ; Install the bank temporarily.
08:C6B3   8  16   REP #$20
08:C6B5  16  16   LDA $000E
08:C6B8  16  16   AND #$00FF
08:C6BB  16  16   ASL A             ; Use twice the sequence selector.
08:C6BC  16  16   TAY
08:C6BD  16  16   LDA ($14),Y       ; At $2F:BC6C offsets +0, +2 and +4 hold relative words $0006, $0011 and $0016. Scripts begin at $BC72, $BC7D and $BC82.
08:C6BF  16  16   ADC $14           ; Add the group base.
08:C6C1  16  16   STA $14           ; Set the script cursor.
08:C6C3  16  16   SEP #$30
08:C6C5   8   8   LDA ($14)
08:C6C7   8   8   STA $13           ; Install duration.
08:C6C9   8   8   LDY #$01
08:C6CB   8   8   LDA ($14),Y
08:C6CD   8   8   STA $0F           ; Install flags.
08:C6CF   8   8   INY
08:C6D0   8   8   LDA ($14),Y
08:C6D2   8   8   STA $17           ; Install the third byte.
08:C6D4   8   8   LDA #$80
08:C6D6   8   8   TSB $17           ; Set its high bit.
08:C6D8   8   8   PLB               ; Restore caller data bank.
08:C6D9   8   8   PLP               ; Restore original widths.
```

### 08:C6DA

Return to byte-width callers.

```asm
; Source    M   X   Instruction       Interpretation
08:C6DA   8   8   RTL               ; Long return.
```

### 08:CB42

Shared random state update.

```asm
; Source    M   X   Instruction       Interpretation
08:CB42  16   8   PHP               ; Preserve caller widths. The first trail call uses A16, the second uses A8.
08:CB43  16   8   REP #$20
08:CB45  16   8   LDA $09D6         ; Read the current two-byte state.
08:CB48  16   8   ASL A
08:CB49  16   8   CLC
08:CB4A  16   8   ADC $09D6         ; Add the original state after doubling.
08:CB4D  16   8   XBA
08:CB4E  16   8   SEP #$20
08:CB50   8   8   STA $09D7         ; Replace high byte.
08:CB53   8   8   CLC
08:CB54   8   8   ADC $09D6
08:CB57   8   8   STA $09D6         ; Replace low byte.
08:CB5A   8   8   PLP               ; Restore caller status.
```

### 08:CB5B

Return the draw.

```asm
; Source    M   X   Instruction       Interpretation
08:CB5B  16   8   RTL               ; First trail call restores word A, second restores byte A. Both use only low bits.
```

### 08:D79A

Receiver-side weapon scan.

```asm
; Source    M   X   Instruction       Interpretation
08:D79A   8   8   REP #$50
08:D79C   8  16   LDA $27
08:D79E   8  16   AND #$7F
08:D7A0   8  16   STA $27
08:D7A2   8  16   BEQ $08:D7D0      ; Skip a receiver with no masked HP.
08:D7A4   8  16   LDA $30
08:D7A6   8  16   BNE $08:D7D0      ; Skip a disabled receiver.
08:D7A8   8  16   LDA $0E
08:D7AA   8  16   BEQ $08:D7D0      ; Require its visibility.
08:D7AC   8  16   LDX #$10D8        ; Start at weapon pool base.
08:D7AF   8  16   SEP #$20
08:D7B1   8  16   LDA $0000,X
08:D7B4   8  16   BEQ $08:D7C4      ; Skip inactive weapon.
08:D7B6   8  16   LDA $0030,X
08:D7B9   8  16   BNE $08:D7C4      ; Any nonzero weapon +$30 skips intersection, including odd ticks and terminal entry.
08:D7BB   8  16   JSL $08D865       ; Test the pair.
08:D7BF   8  16   BCC $08:D7C4      ; No intersection continues the scan.
08:D7C1   8  16   JMP $DA9B         ; Hit enters shared response.
```

### 08:D7C4

Next weapon or empty result.

```asm
; Source    M   X   Instruction       Interpretation
08:D7C4   8  16   REP #$21
08:D7C6  16  16   TXA
08:D7C7  16  16   ADC #$0040        ; Advance one $40-byte weapon record.
08:D7CA  16  16   TAX
08:D7CB  16  16   CMP #$1318
08:D7CE  16  16   BCC $08:D7AF      ; Stop at $1318.
08:D7D0  16  16   SEP #$30          ; Return to byte registers.
08:D7D2   8   8   LDA #$00          ; Zero result.
08:D7D4   8   8   RTL
```

### 08:D865

Receiver descriptor check.

```asm
; Source    M   X   Instruction       Interpretation
08:D865   8  16   PHY
08:D866   8  16   LDY $20
08:D868   8  16   BNE $08:D86D      ; Only nonzero enables intersection.
08:D86A   8  16   PLY
08:D86B   8  16   CLC               ; Clear carry for missing descriptor.
08:D86C   8  16   RTL
```

### 08:D86D

Weapon descriptor check.

```asm
; Source    M   X   Instruction       Interpretation
08:D86D   8  16   LDY $0020,X       ; Read the near word.
08:D870   8  16   BNE $08:D875      ; Nonzero continues.
08:D872   8  16   PLY
08:D873   8  16   CLC               ; Clear carry if absent.
08:D874   8  16   RTL
```

### 08:D875

Stage geometry in shared scratch.

```asm
; Source    M   X   Instruction       Interpretation
08:D875   8  16   REP #$20
08:D877  16  16   PHX
08:D878  16  16   LDA $0005,X
08:D87B  16  16   STA $0004         ; Copy integer weapon X.
08:D87E  16  16   LDA $0008,X
08:D881  16  16   STA $0006         ; Copy integer weapon Y.
08:D884  16  16   LDA $05
08:D886  16  16   STA $000C
08:D889  16  16   LDA $08
08:D88B  16  16   STA $000E
08:D88E  16  16   SEP #$20
08:D890   8  16   LDA $0011,X
08:D893   8  16   STA $0008         ; Copy weapon flags.
08:D896   8  16   LDA $11
08:D898   8  16   STA $0009
08:D89B   8  16   LDY $0020,X       ; Y indexes the weapon descriptor.
08:D89E   8  16   LDX $20           ; X indexes the receiver descriptor.
08:D8A0   8  16   PHD
08:D8A1   8  16   PEA $0000
08:D8A4   8  16   PLD               ; Switch direct page to zero.
08:D8A5   8  16   LDA $0002,X
08:D8A8   8  16   CLC
08:D8A9   8  16   ADC $0002,Y
08:D8AC   8  16   STA $00           ; Sum horizontal radii.
08:D8AE   8  16   STZ $01
08:D8B0   8  16   LDA $0003,X
08:D8B3   8  16   CLC
08:D8B4   8  16   ADC $0003,Y
08:D8B7   8  16   STA $02           ; Sum vertical radii.
08:D8B9   8  16   STZ $03
```

### 08:D8BB

Mirror offsets and compare horizontal separation.

```asm
; Source    M   X   Instruction       Interpretation
08:D8BB   8  16   REP #$21
08:D8BD  16  16   LDA $0000,Y       ; Load signed weapon center displacement.
08:D8C0  16  16   AND #$00FF
08:D8C3  16  16   BIT #$0080
08:D8C6  16  16   BEQ $08:D8CB
08:D8C8  16  16   ORA #$FF00
08:D8CB  16  16   BIT $07           ; Word BIT reads V from scratch $08 bit six.
08:D8CD  16  16   BVC $08:D8D3      ; If set negate the displacement, making -6 become +6.
08:D8CF  16  16   EOR #$FFFF
08:D8D2  16  16   INC A
08:D8D3  16  16   STA $0A
08:D8D5  16  16   STZ $10
08:D8D7  16  16   LDA $0000,X
08:D8DA  16  16   AND #$00FF
08:D8DD  16  16   BIT #$0080
08:D8E0  16  16   BEQ $08:D8E5
08:D8E2  16  16   ORA #$FF00
08:D8E5  16  16   BIT $08           ; Apply receiver orientation independently.
08:D8E7  16  16   BVC $08:D8ED
08:D8E9  16  16   EOR #$FFFF
08:D8EC  16  16   INC A
08:D8ED  16  16   ADC $0C
08:D8EF  16  16   SEC
08:D8F0  16  16   SBC $04
08:D8F2  16  16   SEC
08:D8F3  16  16   SBC $0A           ; Subtract displaced weapon center.
08:D8F5  16  16   BPL $08:D8FD
08:D8F7  16  16   DEC $10
08:D8F9  16  16   EOR #$FFFF
08:D8FC  16  16   INC A
08:D8FD  16  16   STA $04
08:D8FF  16  16   LDA $00
08:D901  16  16   SEC
08:D902  16  16   SBC $04           ; Compare the absolute difference against the summed radii.
08:D904  16  16   INC A
08:D905  16  16   STA $04
08:D907  16  16   BIT $0F
08:D909  16  16   BMI $08:D90F
08:D90B  16  16   EOR #$FFFF
08:D90E  16  16   INC A
08:D90F  16  16   STA $00
08:D911  16  16   BCC $08:D958      ; Strictly larger misses. Equality continues.
```

### 08:D913

Vertical comparison and carry return.

```asm
; Source    M   X   Instruction       Interpretation
08:D913  16  16   LDA $0001,Y       ; Sign-extend the second descriptor byte, here -8.
08:D916  16  16   AND #$00FF
08:D919  16  16   BIT #$0080
08:D91C  16  16   BEQ $08:D921
08:D91E  16  16   ORA #$FF00
08:D921  16  16   STA $0A
08:D923  16  16   STZ $10
08:D925  16  16   LDA $0001,X
08:D928  16  16   AND #$00FF
08:D92B  16  16   BIT #$0080
08:D92E  16  16   BEQ $08:D933
08:D930  16  16   ORA #$FF00
08:D933  16  16   CLC
08:D934  16  16   ADC $0E
08:D936  16  16   SEC
08:D937  16  16   SBC $06
08:D939  16  16   SEC
08:D93A  16  16   SBC $0A           ; Subtract the vertical center displacement.
08:D93C  16  16   BPL $08:D944
08:D93E  16  16   DEC $10
08:D940  16  16   EOR #$FFFF
08:D943  16  16   INC A
08:D944  16  16   STA $06
08:D946  16  16   LDA $02
08:D948  16  16   SEC
08:D949  16  16   SBC $06           ; Subtract absolute distance from summed radii. Carry includes equality.
08:D94B  16  16   INC A
08:D94C  16  16   STA $06
08:D94E  16  16   BIT $0F
08:D950  16  16   BMI $08:D956
08:D952  16  16   EOR #$FFFF
08:D955  16  16   INC A
08:D956  16  16   STA $02
08:D958  16  16   SEP #$20          ; Restore byte A without disturbing carry.
08:D95A   8  16   PLD               ; Restore direct page.
08:D95B   8  16   PLX
08:D95C   8  16   PLY
08:D95D   8  16   RTL               ; Return carry to scan.
```

### 08:E2C9

Copy two context bytes.

```asm
; Source    M   X   Instruction       Interpretation
08:E2C9   8  16   LDA $11
08:E2CB   8  16   STA $0011,X       ; Copy weapon flags, including the facing bit.
08:E2CE   8  16   LDA $18
08:E2D0   8  16   STA $0018,X       ; Copy +$18.
08:E2D3   8  16   RTL
```

### 08:E2D4

Copy two position words.

```asm
; Source    M   X   Instruction       Interpretation
08:E2D4  16  16   LDA $05
08:E2D6  16  16   STA $0005,X       ; Integer X.
08:E2D9  16  16   LDA $08
08:E2DB  16  16   STA $0008,X       ; Integer Y. Both fraction bytes survive slot reuse.
08:E2DE  16  16   RTL
```

### 80:D0A0

Regular weapon scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D0A0   8   8   REP #$20
80:D0A2  16   8   LDA #$10D8        ; Start at $10D8.
80:D0A5  16   8   TCD               ; Make the record the direct page.
80:D0A6  16   8   SEP #$30
80:D0A8   8   8   LDA $00
80:D0AA   8   8   BEQ $80:D0AF      ; Skip zero active byte.
80:D0AC   8   8   JSR $D0F0         ; Save previous coordinates and dispatch.
80:D0AF   8   8   LDA $1F25
80:D0B2   8   8   BNE $80:D0DD      ; A nonzero pass gate changes the next scan mode.
80:D0B4   8   8   REP #$21
80:D0B6  16   8   TDC
80:D0B7  16   8   ADC #$0040        ; Advance by $40.
80:D0BA  16   8   CMP #$1318
80:D0BD  16   8   BCC $80:D0A5      ; Stop at $1318 after nine slots.
80:D0BF  16   8   SEP #$30
80:D0C1   8   8   RTS
```

### 80:D0C2

Restricted weapon scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D0C2   8   8   REP #$20
80:D0C4  16   8   LDA #$10D8
80:D0C7  16   8   TCD
80:D0C8  16   8   SEP #$30
80:D0CA   8   8   LDA $00
80:D0CC   8   8   BEQ $80:D0DD
80:D0CE   8   8   BPL $80:D0D5      ; Positive active bytes get only a visibility check.
80:D0D0   8   8   JSR $D0FA         ; Negative active entries skip the previous-coordinate copy.
80:D0D3   8   8   BRA $80:D0DD      ; Proceed to pass gate.
```

### 80:D0D5

Refresh visibility and continue scanning.

```asm
; Source    M   X   Instruction       Interpretation
80:D0D5   8   8   LDA $0E
80:D0D7   8   8   BPL $80:D0DD      ; Previously invisible entries bypass queueing.
80:D0D9   8   8   JSL $00D859       ; Requeue without advancing the controller.
80:D0DD   8   8   LDA $1F25
80:D0E0   8   8   BEQ $80:D0AF      ; A zero gate returns to the normal scan.
80:D0E2   8   8   REP #$21
80:D0E4  16   8   TDC
80:D0E5  16   8   ADC #$0040
80:D0E8  16   8   CMP #$1318
80:D0EB  16   8   BCC $80:D0C7      ; Otherwise continue restricted.
80:D0ED  16   8   SEP #$30
80:D0EF   8   8   RTS
```

### 80:D0F0

Weapon table dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D0F0   8   8   REP #$20
80:D0F2  16   8   LDA $05
80:D0F4  16   8   STA $22           ; Save integer X.
80:D0F6  16   8   LDA $08
80:D0F8  16   8   STA $24           ; Save integer Y.
80:D0FA  16   8   SEP #$20
80:D0FC   8   8   LDA #$80
80:D0FE   8   8   TRB $0E           ; Clear bit seven in visibility.
80:D100   8   8   LDA $0A           ; Load the pool-local selector.
80:D102   8   8   ASL A             ; Double the byte.
80:D103   8   8   TAX
80:D104   8   8   JMP ($F90D,X)     ; Index $F90D by that offset.
```

### 80:D107

Regular trail pool scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D107   8   8   REP #$20
80:D109  16   8   LDA #$0B48        ; Begin at $0B48.
80:D10C  16   8   TCD
80:D10D  16   8   SEP #$30
80:D10F   8   8   LDA $00
80:D111   8   8   BEQ $80:D116      ; Skip inactive.
80:D113   8   8   JSR $D14D         ; Run the selected small controller.
80:D116   8   8   REP #$21
80:D118  16   8   TDC
80:D119  16   8   ADC #$0020        ; Stride $20.
80:D11C  16   8   CMP #$0CC8
80:D11F  16   8   BCC $80:D10C      ; Twelve records up to exclusive $0CC8.
80:D121  16   8   SEP #$30
80:D123   8   8   RTS
```

### 80:D124

Restricted trail scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D124   8   8   REP #$20
80:D126  16   8   LDA #$0B48
80:D129  16   8   TCD
80:D12A  16   8   SEP #$30
80:D12C   8   8   LDA $00
80:D12E   8   8   BEQ $80:D13F
80:D130   8   8   BPL $80:D137      ; A positive active entry cannot advance on this pass.
80:D132   8   8   JSR $D14D         ; Negative active records still run.
80:D135   8   8   BRA $80:D13F      ; Proceed to the next record.
```

### 80:D137

Restricted trail refresh.

```asm
; Source    M   X   Instruction       Interpretation
80:D137   8   8   LDA $0E
80:D139   8   8   BPL $80:D13F      ; Only previously visible positives requeue.
80:D13B   8   8   JSL $00D859       ; Refresh visibility.
80:D13F   8   8   REP #$21
80:D141  16   8   TDC
80:D142  16   8   ADC #$0020
80:D145  16   8   CMP #$0CC8
80:D148  16   8   BCC $80:D129      ; Continue through the same twelve slots.
80:D14A  16   8   SEP #$30
80:D14C   8   8   RTS
```

### 80:D14D

Dispatch small actors.

```asm
; Source    M   X   Instruction       Interpretation
80:D14D   8   8   SEP #$20
80:D14F   8   8   LDA #$80
80:D151   8   8   TRB $0E           ; Clear the visibility sign bit.
80:D153   8   8   LDA $0A           ; Read ID.
80:D155   8   8   ASL A             ; Byte offset is twice this ID.
80:D156   8   8   TAX
80:D157   8   8   JMP ($F9EA,X)     ; Use words in bank $80.
```

### 80:F96D

Weapon bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F96D   8   8   JSL $018C34       ; Long call to $01:8C34 for ID four.
80:F971   8   8   RTS               ; Return to scan.
```

### 80:FA2D

Trail bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FA2D   8   8   JSL $018CCC       ; Long call to the separate child controller.
80:FA31   8   8   RTS               ; Return to small pool scan.
```

## Sources

- `XSharp/Engine/PlayerTechniques.cs`
- `XSharp/Engine/Entities/PlayerShoryuken.cs`
- `XSharp/Engine/Players/X2ShoryukenActionControl.cs`
- `XSharp/Engine/Players/X2ShoryukenFlameControl.cs`
- `XSharp/Engine/Players/X2ShoryukenData.g.cs`
- `XSharp/Engine/Entities/Weapons/X2ShoryukenWeapon.cs`
- `XSharp/Engine/Entities/Effects/X2ShoryukenTrailEffect.cs`
- `XSharp/Engine/NativeGigaCrush.cs`
- `XSharp/Engine/Entities/Entity.cs`

## Open questions

- The weapon and trail pools use direct allocation. Neither has a placement family or an owner pointer in this setup. A second ID four store at $08:C5F4 follows another $00:DB02 probe, but no bank-$08 direct JSR to $C5E7 was found. Its reachability remains unresolved. The command analysis covers the final check and subsequent action.
- XSharp X2ShoryukenFlameControl uses Engine.FrameCounter through the weapon wrapper. ROM samples $09CC. X2ShoryukenWeapon.OnThink calls Kill on the update the owner predicate fails. ROM sets suppression immediately and decrements $0A55 on the next weapon dispatch. Host removal scheduling and frame alignment were not tested.
- The managed trail sets KillOnOffscreen true. Entity has a separate out-of-live-area retirement test after its minimum interval. The ROM trail only checks the latch and counter, with $00:D859 clearing visibility outside the draw window. Whether a reachable trajectory produces earlier host removal is untested.
- FireShoryuken checks CanAllocateGigaWeapon, using a count of live or spawning player weapons below nine when original slots are enabled. ROM probes a free header in $10D8..$1317. Managed trail allocation simulates twelve slots only with UseOriginalObjectSlots enabled. Both factories also check the entity limit.
- The HunterBaseStudio Mmx2Profile USA image hash matches the local image. No specific Shoryuken entry was located in the reviewed MMX2 symbol catalogs. No execution or damage parity is established.

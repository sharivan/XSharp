# X3 — Pause window HDMA staging and the two widths of the page selector

Static X3 USA, SHA1 B226F7EC59283B05C1E276E2F433893F45027CAC. The pause continuation at $00:CF2E publishes 13 bytes from one WRAM buffer and rebuilds the other from a DB-relative word table. One opening JSR and eight page-tail JMPs reach it. Seven sites arrive with A8. The slides at $00:C9C3 and $00:C9EC arrive with A16, so the initial zero test includes the adjacent saved $1FAD byte. If it is nonzero those updates keep publishing $7F:C740 regardless of the low toggle. Every return flips only the low bit of the low byte. XSharp's optional page slide uses the same 115-pixel distance and three-pixel step. Its built-in X3 controller disables page keys, so this trace does not establish default page availability or a timing regression.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Pause direct page $1ED8 | +$01 | 1 | Lifecycle offset 0, 2 or 4, selecting prepare, active or restore logic. | `00:C5D6`, `00:C6B7`, `00:CA7C`, `00:CB3C` |
| Pause direct page $1ED8 | +$02 | 1 | Page dispatch offset. The inbound slide restores a word beginning here. | `00:C710`, `00:C742`, `00:C9B5`, `00:C9DB`, `00:CA12` |
| Pause direct page $1ED8 | +$03 | 1 | Nested reserve selector or slide initialization flag. This is the high byte of the inbound state restore. | `00:C73C`, `00:C830`, `00:C99A`, `00:C9CA`, `00:C9DB` |
| Pause direct page $1ED8 | +$2E | 1 | Phase byte at $1F06. Reset once before priming. Zero publishes $7F:C640, nonzero publishes $7F:C740, subject to the entry-width distinction. | `00:C659`, `00:CF2E`, `00:CF60`, `00:CF64` |
| Pause direct page $1ED8 | +$2F | 1 | Saved $2106 shadow at $1F07. The high byte joins the initial read at $C9C3 and $C9EC only. The final EOR and store are always byte-sized. | `00:CFFC`, `00:C9C3`, `00:C9EC`, `00:CF2E`, `00:D0CA` |
| Pause direct page $1ED8 | +$34 | 1 | Nonzero inhibits direct close during transitions. Both slide completions clear it. | `00:C6DC`, `00:C740`, `00:C9B9`, `00:C9E2` |
| Pause direct page $1ED8 | +$37 | 1 | Remembered page, low byte of the inbound state pair. | `00:C73A`, `00:C9D9` |
| Pause direct page $1ED8 | +$38 | 1 | Saved nested byte also used as source word-table offset 0 or 2 at $1F10. The filler masks the adjacent +$39 out of its 16-bit load. | `00:C657`, `00:C73E`, `00:C6CD`, `00:C9B1`, `00:C9CC`, `00:CF6A`, `00:CF6C` |
| Pause direct page $1ED8 | +$39 | 1 | Byte at $1F11. Value 4 blocks the page-eight request. It is independent of the source selection. | `00:C9F6`, `00:C9FA`, `00:CF6A` |
| Pause direct page $1ED8 | +$3D | 1 | Alternate route and close countdown. Predecrement 60 through 1 before triggering the zero branch. | `00:C6D1`, `00:CA2E`, `00:CA4C`, `00:CA61` |
| Low RAM | $00B5 | 2 | Horizontal slide word. Initialized to zero, steps by three toward -115 or back to zero. | `00:C61B`, `00:C9A1`, `00:C9C0`, `00:C9D0`, `00:C9E9` |
| Low RAM | $1FAD | 1 | Display shadow sent to $2106. Preserve, zero, then restore on close. | `00:CFF9`, `00:D058`, `00:D0CC`, `08:8137` |
| Low RAM scratch | $0000 | 2 | Zero-extended source-table byte offset, transferred to X after temporarily setting D to zero. | `00:CF6F`, `00:CF77` |
| Low RAM scratch | $0010 | 2 | Source word read from DB:$9F70 + X, dereferenced in the same bank by ordinary indirect indexed addressing. | `00:CF79`, `00:CF7C`, `00:CF89` |
| Low RAM scratch | $0014 | 4 | Low word from input A, bank $7F and a zero pad. The long indirect indexed store uses the first three bytes. | `00:CF67`, `00:CF84`, `00:CF8B` |
| Bank $7F buffers | $C640 | 17 | First fill footprint. The 16 word copies overlap at stride one. Publication reads only bytes zero through twelve. | `00:CF1F`, `00:CF35`, `00:CF3E`, `00:CF58`, `00:CF8B` |
| Bank $7F buffers | $C740 | 17 | Second footprint at displacement $100. A newly filled buffer normally waits for the next selector choice. | `00:CF25`, `00:CF42`, `00:CF4B`, `00:CF54`, `00:CF8B` |
| Low RAM | $08D1 | 49 | Seven descriptors at stride seven. First is live with direct mode 1, target $26 and table $00:0902. Live bits build the channel mask. | `00:C66D`, `00:CFAF`, `00:CFD8`, `08:815E`, `08:8169`, `08:818B` |
| Low RAM | $0952 | 80 | Staged list backed up and restored as a whole. The pause producer overwrites only the first thirteen bytes. | `00:CF3E`, `00:CF54`, `00:CFAB`, `00:CFE4`, `08:831D` |
| Low RAM | $0902 | 80 | Active channel table copied from staging only when display transfers and the channel mask allow it. | `08:8320`, `08:8326` |
| NMI direct page $0000 | +$C4 | 1 | Channel mask. A lone live first descriptor results in $80 after seven descriptor shifts and the final clear-bit shift. | `08:8158`, `08:818B`, `08:819A`, `08:8314`, `08:8316` |
| Bank $7F backup | $B600 | 49 | Preserved channel descriptor block. | `00:CF99`, `00:CF9F`, `00:CFCF`, `00:CFD8` |
| Bank $7F backup | $B680 | 80 | Preserved staging area. Separate from the changing pause buffers. | `00:CFA5`, `00:CFAB`, `00:CFDB`, `00:CFE4` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:CF23` | `67 CF` | `00` | `00:CF67` | `00:CF22` | Fill A during the opening pass. |
| `00:CF29` | `67 CF` | `00` | `00:CF67` | `00:CF28` | Fill B during the opening pass. |
| `00:CF46` | `67 CF` | `00` | `00:CF67` | `00:CF45` | Rebuild B after publishing A. |
| `00:CF5C` | `67 CF` | `00` | `00:CF67` | `00:CF5B` | Rebuild A after publishing B. |
| `06:9F70` | `7B 9F` | `06` | `06:9F7B` | `00:CF79` | DB-relative source for offset 0. The next source starts 16 bytes later. |
| `06:9F72` | `8B 9F` | `06` | `06:9F8B` | `00:CF79` | DB-relative source for offset 2. No scaling or bounds check occurs here. |
| `06:9F77` | `02 09 00` | encoded | `00:0902` | `00:C66D` | Three little-endian address bytes in the descriptor copied by MVN. The HDMA reader consumes $00:0902. |
| `00:C5E0` | `E6 C5` | `00` | `00:C5E6` | `00:C5D8` | Lifecycle zero opens the pause display. |
| `00:C5E2` | `D6 C6` | `00` | `00:C6D6` | `00:C5D8` | Lifecycle two runs active page handling. |
| `00:C5E4` | `D1 CA` | `00` | `00:CAD1` | `00:C5D8` | Lifecycle four closes the display. |
| `00:C5EB` | `EF C5` | `00` | `00:C5EF` | `00:C5E8` | Prepare the pause display. |
| `00:C5ED` | `A8 C6` | `00` | `00:C6A8` | `00:C5E8` | Activate and choose the page. |
| `00:C634` | `92 CF` | `00` | `00:CF92` | `00:C633` | Save channel state and staging bytes. |
| `00:C637` | `EA CF` | `00` | `00:CFEA` | `00:C636` | Save the display shadows. |
| `00:C65C` | `1D CF` | `00` | `00:CF1D` | `00:C65B` | Prime both pages. |
| `00:C6DA` | `2B C7` | `00` | `00:C72B` | `00:C6D9` | Apply page inputs before the active jump. |
| `00:C838` | `3C C8` | `00` | `00:C83C` | `00:C832` | Reserve offset zero is the input path. |
| `00:C83A` | `01 C9` | `00` | `00:C901` | `00:C832` | Reserve offset two is the timed transfer. |
| `00:CB43` | `CB CF` | `00` | `00:CFCB` | `00:CB42` | Restore both HDMA arrays. |
| `00:CB46` | `A5 D0` | `00` | `00:D0A5` | `00:CB45` | Restore saved display shadows. |
| `08:830C` | `43 20` | `7E` | `7E:2043` | `08:830B` | Relocated setup call, ROM source $08:8043. |
| `08:830F` | `9D 21` | `7E` | `7E:219D` | `08:830E` | Relocated transfer call, ROM source $08:819D. |
| `08:8312` | `88 23` | `7E` | `7E:2388` | `08:8311` | Relocated conditional call, ROM source $08:8388. |
| `00:C715` | `5E C7` | `00` | `00:C75E` | `00:C712` | Active offset $00 in the program-bank page table. |
| `00:C717` | `30 C8` | `00` | `00:C830` | `00:C712` | Active offset $02 in the program-bank page table. |
| `00:C719` | `3F C9` | `00` | `00:C93F` | `00:C712` | Active offset $04 in the program-bank page table. |
| `00:C71B` | `96 C9` | `00` | `00:C996` | `00:C712` | Active offset $06 in the program-bank page table. |
| `00:C71D` | `EF C9` | `00` | `00:C9EF` | `00:C712` | Active offset $08 in the program-bank page table. |
| `00:C71F` | `3F CA` | `00` | `00:CA3F` | `00:C712` | Active offset $0A in the program-bank page table. |
| `00:C721` | `61 CA` | `00` | `00:CA61` | `00:C712` | Active offset $0C in the program-bank page table. |
| `00:C723` | `C6 C9` | `00` | `00:C9C6` | `00:C712` | Active offset $0E in the program-bank page table. |
| `00:C725` | `2E CA` | `00` | `00:CA2E` | `00:C712` | Active offset $10 in the program-bank page table. |
| `00:C727` | `3F CA` | `00` | `00:CA3F` | `00:C712` | Active offset $12 in the program-bank page table. |
| `00:C729` | `61 CA` | `00` | `00:CA61` | `00:C712` | Active offset $14 in the program-bank page table. |
| `00:C65F` | `2E CF` | `00` | `00:CF2E` | `00:C65E` | Opening JSR returns to $C661. |
| `00:C7E6` | `2E CF` | `00` | `00:CF2E` | `00:C7E5` | Weapon selection tail. |
| `00:C836` | `2E CF` | `00` | `00:CF2E` | `00:C835` | Reserve input or transfer tail. |
| `00:C976` | `2E CF` | `00` | `00:CF2E` | `00:C975` | Exit selection tail. |
| `00:C9C4` | `2E CF` | `00` | `00:CF2E` | `00:C9C3` | Wide phase read during outbound slide. |
| `00:C9ED` | `2E CF` | `00` | `00:CF2E` | `00:C9EC` | Wide phase read during inbound slide. |
| `00:CA2C` | `2E CF` | `00` | `00:CF2E` | `00:CA2B` | Shared page eight and $10 tail. |
| `00:CA5F` | `2E CF` | `00` | `00:CF2E` | `00:CA5E` | Wait or advance tail. |
| `00:CA7F` | `2E CF` | `00` | `00:CF2E` | `00:CA7E` | Final countdown tail. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:CF2E

Read the current phase and publish buffer A.

```asm
; Source    M   X   Instruction       Interpretation
00:CF2E   8   8   LDA $2E           ; Shown for the seven A8 callers. With A16 at the two slide tails the same instruction reads +$2E and +$2F together.
00:CF30   8   8   REP #$30          ; REP changes widths while retaining the load's Z and incoming C.
00:CF32  16  16   BNE $00:CF4A      ; Any nonzero tested value selects buffer B.
00:CF34  16  16   PHB               ; Save DB before MVN changes it.
00:CF35  16  16   LDX #$C640
00:CF38  16  16   LDY #$0952
00:CF3B  16  16   LDA #$000C        ; The count is one less than 13 bytes.
00:CF3E  16  16   MVN $7F,$00       ; Raw operand 00 7F gives destination bank $00, source bank $7F. Copy $7F:C640..C64C to $00:0952..095E.
00:CF41  16  16   PLB               ; Restore DB for the source pointer table.
00:CF42  16  16   LDA #$C740
00:CF45  16  16   JSR $CF67         ; Fill the opposite buffer at $7F:C740.
00:CF48  16  16   BRA $00:CF5E
```

### 00:CF4A

Publish buffer B and rebuild A.

```asm
; Source    M   X   Instruction       Interpretation
00:CF4A  16  16   PHB
00:CF4B  16  16   LDX #$C740
00:CF4E  16  16   LDY #$0952
00:CF51  16  16   LDA #$000C
00:CF54  16  16   MVN $7F,$00       ; Same 13-byte transfer, this time from $7F:C740.
00:CF57  16  16   PLB
00:CF58  16  16   LDA #$C640
00:CF5B  16  16   JSR $CF67         ; The new source is chosen using the current menu +$38.
```

### 00:CF5E

Advance and return.

```asm
; Source    M   X   Instruction       Interpretation
00:CF5E  16  16   SEP #$30          ; Narrow both widths. X retains the selected byte offset and Y truncates to $FF.
00:CF60   8   8   LDA $2E           ; Re-read only the low phase byte even on a wide entry.
00:CF62   8   8   EOR #$01          ; A, N and Z describe the toggled byte. Carry is unchanged throughout the helper and both move paths.
00:CF64   8   8   STA $2E
00:CF66   8   8   RTS               ; RTS resumes $C661 on opening. Page tails return through the lifecycle call to $C5DB.
```

### 00:CF1D

Initialize both buffers before the first publication.

```asm
; Source    M   X   Instruction       Interpretation
00:CF1D   8   8   REP #$30
00:CF1F  16  16   LDA #$C640
00:CF22  16  16   JSR $CF67         ; First destination $7F:C640.
00:CF25  16  16   LDA #$C740
00:CF28  16  16   JSR $CF67         ; Second destination $7F:C740 uses the same selected source.
00:CF2B  16  16   SEP #$30          ; Narrow both widths before returning.
00:CF2D   8   8   RTS
```

### 00:CF67

Build the next table using overlapping word stores.

```asm
; Source    M   X   Instruction       Interpretation
00:CF67  16  16   STA $0014         ; Input A is the destination's low word in bank $7F. Save it through absolute low RAM before changing D.
00:CF6A  16  16   LDA $38           ; Read the page-selector pair with menu D. AND removes the neighboring byte.
00:CF6C  16  16   AND #$00FF
00:CF6F  16  16   STA $0000
00:CF72  16  16   PHD
00:CF73  16  16   LDA #$0000
00:CF76  16  16   TCD               ; Save then temporarily zero D for scratch addressing.
00:CF77  16  16   LDX $00
00:CF79  16  16   LDA $9F70,X       ; X is an unscaled byte offset. With DB $06, offsets 0 and 2 read $9F7B and $9F8B.
00:CF7C  16  16   STA $10
00:CF7E  16  16   LDA #$007F
00:CF81  16  16   AND #$00FF
00:CF84  16  16   STA $16           ; Complete the long destination at $0014..$0016 and clear $0017.
00:CF86  16  16   LDY #$000F
00:CF89  16  16   LDA ($10),Y       ; Read a 16-bit word in DB, starting at source plus 15.
00:CF8B  16  16   STA [$14],Y       ; Store through the long pointer. Sixteen overlapping word writes cover 17 bytes. Source zero's final extra byte is also the next source's first byte.
00:CF8D  16  16   DEY
00:CF8E  16  16   BPL $00:CF89      ; DEY from zero gives $FFFF. BPL stops on that sign change.
00:CF90  16  16   PLD               ; Restore menu D. This helper leaves widths wide and does not modify carry.
00:CF91  16  16   RTS
```

### 00:8038

Normal data bank setup.

```asm
; Source    M   X   Instruction       Interpretation
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Install DB $06, independent of the bank-zero program tables.
```

### 00:C5CE

Pause lifecycle call site.

```asm
; Source    M   X   Instruction       Interpretation
00:C5CE   8   8   PHP
00:C5CF   8   8   PHD
00:C5D0   8   8   SEP #$30
00:C5D2   8   8   PEA $1ED8
00:C5D5   8   8   PLD               ; D = $1ED8.
00:C5D6   8   8   LDX $01
00:C5D8   8   8   JSR ($C5E0,X)     ; JSR pushes the return used by the eight page tails.
00:C5DB   8   8   PLD               ; Restore original D and status after the lifecycle routine returns.
00:C5DC   8   8   PLP
```

### 00:C5E6

Opening dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
00:C5E6   8   8   LDX $02
00:C5E8   8   8   JMP ($C5EB,X)     ; Opening step is a byte offset into the program-bank word table.
```

### 00:C61B

Set up scroll and preserve the running display configuration.

```asm
; Source    M   X   Instruction       Interpretation
00:C61B  16  16   STZ $00B5         ; Clear horizontal scroll before a possible outbound transition.
00:C61E  16  16   STZ $00B9
00:C621  16  16   STZ $00B7
00:C624  16  16   STZ $00BB
00:C627  16  16   SEP #$30
00:C629   8   8   LDA $00C1
00:C62C   8   8   STA $3C
00:C62E   8   8   LDA $00CE
00:C631   8   8   STA $3E
00:C633   8   8   JSR $CF92         ; Save the descriptors and staged list, then disable the active channels.
00:C636   8   8   JSR $CFEA         ; Save the display shadows including $1FAD.
```

### 00:C64E

First publication and channel installation.

```asm
; Source    M   X   Instruction       Interpretation
00:C64E   8   8   LDA $0A0B
00:C651   8   8   STA $0A
00:C653   8   8   STA $35
00:C655   8   8   STZ $34
00:C657   8   8   STZ $38           ; Select source zero.
00:C659   8   8   STZ $2E           ; Phase zero ensures that the opening call publishes A.
00:C65B   8   8   JSR $CF1D         ; Initialize both buffers first.
00:C65E   8   8   JSR $CF2E         ; The only direct JSR into the shared continuation. It returns here with M8/X8.
00:C661   8   8   REP #$30          ; The caller widens again without consuming A or C.
00:C663  16  16   PHB
00:C664  16  16   LDX #$9F74
00:C667  16  16   LDY #$08D1
00:C66A  16  16   LDA #$0006
00:C66D  16  16   MVN $06,$00       ; Copy seven descriptor bytes from $06:9F74 to $00:08D1. MVN uses a count of six.
00:C670  16  16   LDX #$1818
00:C673  16  16   LDY #$C840
00:C676  16  16   LDA #$00DF
00:C679  16  16   MVN $00,$7F       ; The next move saves $E0 bytes from $00:1818 to $7F:C840 before restoring DB.
00:C67C  16  16   PLB
00:C67D  16  16   SEP #$30
```

### 00:C6B5

Activate the normal page.

```asm
; Source    M   X   Instruction       Interpretation
00:C6B5   8   8   LDA #$02
00:C6B7   8   8   STA $01
00:C6B9   8   8   STZ $03
00:C6BB   8   8   BIT $1F5D
00:C6BE   8   8   BVS $00:C6C5      ; Test bit 6 of $1F5D for the alternate initial route.
00:C6C0   8   8   STZ $02
00:C6C2   8   8   JMP $CD6E
```

### 00:C6C5

Alternate activation.

```asm
; Source    M   X   Instruction       Interpretation
00:C6C5   8   8   LDA #$10
00:C6C7   8   8   STA $02           ; Start page offset $10.
00:C6C9   8   8   INC $34
00:C6CB   8   8   LDA #$02
00:C6CD   8   8   STA $38           ; Select the second source.
00:C6CF   8   8   LDA #$3C
00:C6D1   8   8   STA $3D           ; Initialize 60 updates.
00:C6D3   8   8   JMP $CD6E
```

### 00:C6D6

Active lifecycle, including the bypass.

```asm
; Source    M   X   Instruction       Interpretation
00:C6D6   8   8   JSR $CD6E
00:C6D9   8   8   JSR $C72B         ; Update page requests before dispatch.
00:C6DC   8   8   LDA $34
00:C6DE   8   8   BNE $00:C710      ; A transition inhibits the direct Start action.
00:C6E0   8   8   LDA $0A13
00:C6E3   8   8   BIT #$10
00:C6E5   8   8   BEQ $00:C710
00:C6E7   8   8   LDA $02
00:C6E9   8   8   CMP #$06
00:C6EB   8   8   BPL $00:C710      ; From offset 6 upward on this state range, continue page handling.
00:C6ED   8   8   LDA $02
00:C6EF   8   8   CMP #$04
00:C6F1   8   8   BNE $00:C70B
00:C6F3   8   8   JSR $CEF4
00:C6F6   8   8   BEQ $00:C70F
00:C6F8   8   8   INC $27
00:C6FA   8   8   LDA #$1D
00:C6FC   8   8   JSL $01802B
00:C700   8   8   PHD
00:C701   8   8   PEA $0000
00:C704   8   8   PLD
00:C705   8   8   LDA #$3C
00:C707   8   8   JSR $816E
00:C70A   8   8   PLD
00:C70B   8   8   LDA #$04
00:C70D   8   8   STA $01           ; Direct close sets lifecycle 4 and returns without calling the common publisher.
00:C70F   8   8   RTS
```

### 00:C710

Active page table.

```asm
; Source    M   X   Instruction       Interpretation
00:C710   8   8   LDX $02
00:C712   8   8   JMP ($C715,X)     ; Eleven word slots indexed by byte offsets 0 through $14. Two pairs share handlers.
```

### 00:C72B

Request the outbound slide.

```asm
; Source    M   X   Instruction       Interpretation
00:C72B   8   8   LDA $02
00:C72D   8   8   CMP #$06
00:C72F   8   8   BPL $00:C74A
00:C731   8   8   LDA $0A12
00:C734   8   8   BIT #$10
00:C736   8   8   BEQ $00:C74A      ; Require the input bit after the page-range check.
00:C738   8   8   LDA $02
00:C73A   8   8   STA $37           ; Preserve the page and copy its nested state into the adjacent selector byte.
00:C73C   8   8   LDA $03
00:C73E   8   8   STA $38
00:C740   8   8   INC $34
00:C742   8   8   LDA #$06          ; Select offset 6 for the outbound slide.
00:C744   8   8   STA $02
00:C746   8   8   STZ $03
00:C748   8   8   BRA $00:C75D
```

### 00:C74A

Request the return slide.

```asm
; Source    M   X   Instruction       Interpretation
00:C74A   8   8   CMP #$08
00:C74C   8   8   BNE $00:C75D      ; Only page 8 qualifies.
00:C74E   8   8   LDA $0A12
00:C751   8   8   BIT #$20
00:C753   8   8   BEQ $00:C75D      ; Test input bit 5.
00:C755   8   8   INC $34
00:C757   8   8   LDA #$0E
00:C759   8   8   STA $02           ; Offset $0E selects the inbound handler.
00:C75B   8   8   STZ $03
00:C75D   8   8   RTS
```

### 00:C75E

Weapon page, incrementing search.

```asm
; Source    M   X   Instruction       Interpretation
00:C75E   8   8   LDX $0A
00:C760   8   8   STX $36
00:C762   8   8   LDA $0A13
00:C765   8   8   BIT #$04          ; Mapped press bit 2 selects this direction.
00:C767   8   8   BEQ $00:C783
00:C769   8   8   INX
00:C76A   8   8   INX
00:C76B   8   8   CPX #$16
00:C76D   8   8   BNE $00:C771
00:C76F   8   8   LDX #$00
00:C771   8   8   CPX $0A
00:C773   8   8   BNE $00:C778
00:C775   8   8   JMP $C7E5         ; A full loop without change still reaches the publisher.
```

### 00:C778

Continue forward search.

```asm
; Source    M   X   Instruction       Interpretation
00:C778   8   8   CPX #$00
00:C77A   8   8   BEQ $00:C79D
00:C77C   8   8   BIT $1FBA,X
00:C77F   8   8   BVS $00:C79D      ; Accept an owned weapon by V from BIT. Zero slot is unconditional.
00:C781   8   8   BRA $00:C769
```

### 00:C783

Weapon page, decrementing search.

```asm
; Source    M   X   Instruction       Interpretation
00:C783   8   8   BIT #$08
00:C785   8   8   BEQ $00:C7AE      ; Test bit 3 before crossing to horizontal navigation.
00:C787   8   8   DEX
00:C788   8   8   DEX
00:C789   8   8   BPL $00:C78D
00:C78B   8   8   LDX #$14
00:C78D   8   8   CPX $0A
00:C78F   8   8   BNE $00:C794
00:C791   8   8   JMP $C7E5         ; Exhaustion rejoins the same unchanged path.
```

### 00:C794

Apply a weapon change.

```asm
; Source    M   X   Instruction       Interpretation
00:C794   8   8   CPX #$00
00:C796   8   8   BEQ $00:C79D
00:C798   8   8   BIT $1FBA,X
00:C79B   8   8   BVC $00:C787      ; Repeat while the ownership bit is clear.
00:C79D   8   8   STX $0A
00:C79F   8   8   TXA
00:C7A0   8   8   JSL $04B6C3
00:C7A4   8   8   SEP #$30
00:C7A6   8   8   JSR $C7E8
00:C7A9   8   8   JSR $C80C
00:C7AC   8   8   BRA $00:C7DF      ; The change path rejoins feedback before publication.
```

### 00:C7AE

Enter reserves or skip to exit.

```asm
; Source    M   X   Instruction       Interpretation
00:C7AE   8   8   BIT #$01
00:C7B0   8   8   BEQ $00:C7C9
00:C7B2   8   8   LDA $1FB7
00:C7B5   8   8   BPL $00:C7CD      ; A nonnegative first reserve byte bypasses the reserve page.
00:C7B7   8   8   STX $28
00:C7B9   8   8   LDA #$30
00:C7BB   8   8   JSR $D415
00:C7BE   8   8   LDX #$16
00:C7C0   8   8   STX $0A
00:C7C2   8   8   JSR $C8E9
00:C7C5   8   8   LDA #$02
00:C7C7   8   8   BRA $00:C7D8
```

### 00:C7C9

Weapon caller.

```asm
; Source    M   X   Instruction       Interpretation
00:C7C9   8   8   BIT #$02
00:C7CB   8   8   BEQ $00:C7E5      ; With no change skip directly to publication.
00:C7CD   8   8   STX $28
00:C7CF   8   8   LDX #$1E
00:C7D1   8   8   STX $0A
00:C7D3   8   8   JSR $C987
00:C7D6   8   8   LDA #$04
00:C7D8   8   8   STA $02           ; Update the page offset and clear the nested state on a change.
00:C7DA   8   8   STZ $03
00:C7DC   8   8   JSR $C7E8
00:C7DF   8   8   LDA #$1C
00:C7E1   8   8   JSL $01802B
00:C7E5   8   8   JMP $CF2E         ; Tail jump with A8. Neither direction has to change the cursor for this call.
```

### 00:C830

Reserve caller.

```asm
; Source    M   X   Instruction       Interpretation
00:C830   8   8   LDX $03
00:C832   8   8   JSR ($C838,X)     ; Nested selector 0 or 2 chooses input or transfer.
00:C835   8   8   JMP $CF2E         ; Either local return leads to one publication with A8.
```

### 00:C93F

Exit page, first direction.

```asm
; Source    M   X   Instruction       Interpretation
00:C93F   8   8   LDA $0A13
00:C942   8   8   BIT #$01
00:C944   8   8   BEQ $00:C951
00:C946   8   8   LDA $28           ; Restore the saved weapon selection.
00:C948   8   8   STA $0A
00:C94A   8   8   JSR $C80C
00:C94D   8   8   LDA #$00
00:C94F   8   8   BRA $00:C968
```

### 00:C951

Exit caller.

```asm
; Source    M   X   Instruction       Interpretation
00:C951   8   8   BIT #$02
00:C953   8   8   BEQ $00:C975      ; Unchanged selection still publishes.
00:C955   8   8   LDA $1FB7
00:C958   8   8   BPL $00:C946      ; No owned first reserve returns to weapon handling.
00:C95A   8   8   LDA #$16
00:C95C   8   8   STA $0A
00:C95E   8   8   JSR $C8E9
00:C961   8   8   LDA #$30
00:C963   8   8   JSR $D415
00:C966   8   8   LDA #$02
00:C968   8   8   STA $02
00:C96A   8   8   STZ $03
00:C96C   8   8   JSR $C978
00:C96F   8   8   LDA #$1C
00:C971   8   8   JSL $01802B
00:C975   8   8   JMP $CF2E         ; Tail jump with A8.
```

### 00:C996

Outbound slide caller.

```asm
; Source    M   X   Instruction       Interpretation
00:C996   8   8   LDA $03
00:C998   8   8   BNE $00:C99F      ; Skip the one-time setup on later updates.
00:C99A   8   8   INC $03
00:C99C   8   8   JSR $CAA9
00:C99F   8   8   REP #$20
00:C9A1  16   8   LDA $00B5
00:C9A4  16   8   SEC
00:C9A5  16   8   SBC #$0003        ; Subtract three from the word initialized at zero.
00:C9A8  16   8   CMP #$FF8D
00:C9AB  16   8   BPL $00:C9C0      ; BPL tests bit 15 of the difference from -115. Equality still takes the store-only path.
00:C9AD  16   8   SEP #$20
00:C9AF   8   8   LDA #$02
00:C9B1   8   8   STA $38           ; Crossing below -115 selects the second source on update 39 from zero.
00:C9B3   8   8   LDA #$08
00:C9B5   8   8   STA $02
00:C9B7   8   8   STZ $03
00:C9B9   8   8   STZ $34
00:C9BB   8   8   REP #$20
00:C9BD  16   8   LDA #$FF8D
00:C9C0  16   8   STA $00B5         ; Store the clamped or intermediate word.
00:C9C3  16   8   JMP $CF2E         ; A16/X8 makes the initial phase load include +$2F on every slide update.
```

### 00:C9C6

Inbound slide caller.

```asm
; Source    M   X   Instruction       Interpretation
00:C9C6   8   8   LDA $03
00:C9C8   8   8   BNE $00:C9CE
00:C9CA   8   8   INC $03
00:C9CC   8   8   STZ $38           ; Clear source selector once, also clearing the saved high byte of the pair.
00:C9CE   8   8   REP #$20
00:C9D0  16   8   LDA $00B5
00:C9D3  16   8   CLC
00:C9D4  16   8   ADC #$0003
00:C9D7  16   8   BMI $00:C9E9      ; Keep a negative word. The first nonnegative result clamps to zero, update 39 from -115.
00:C9D9  16   8   LDA $37           ; Restore page and nested state together from +$37..+$38, now with zero high byte.
00:C9DB  16   8   STA $02
00:C9DD  16   8   SEP #$20
00:C9DF   8   8   JSR $CA81
00:C9E2   8   8   STZ $34
00:C9E4   8   8   REP #$20
00:C9E6  16   8   LDA #$0000
00:C9E9  16   8   STA $00B5
00:C9EC  16   8   JMP $CF2E         ; A16/X8 tests the same two phase bytes as the outbound path.
```

### 00:C9EF

Page eight caller and common tail for page $10.

```asm
; Source    M   X   Instruction       Interpretation
00:C9EF   8   8   LDA $0A13
00:C9F2   8   8   BIT #$10
00:C9F4   8   8   BEQ $00:CA2B      ; No qualifying press rejoins publication immediately.
00:C9F6   8   8   LDA $39
00:C9F8   8   8   CMP #$04
00:C9FA   8   8   BEQ $00:CA2B      ; Selector 4 also suppresses the transition.
00:C9FC   8   8   LDA #$1D
00:C9FE   8   8   JSL $01802B
00:CA02   8   8   LDA #$40
00:CA04   8   8   TSB $1F5E
00:CA07   8   8   LDA $0A8E
00:CA0A   8   8   LSR A
00:CA0B   8   8   CLC
00:CA0C   8   8   ADC #$2D
00:CA0E   8   8   JSL $00E97B
00:CA12   8   8   INC $02           ; Advance the page by two.
00:CA14   8   8   INC $02
00:CA16   8   8   STZ $0A0E
00:CA19   8   8   STZ $0A0F
00:CA1C   8   8   PHD
00:CA1D   8   8   PEA $1898
00:CA20   8   8   PLD               ; Temporarily switch to slot D = $1898.
00:CA21   8   8   LDA $0B
00:CA23   8   8   CLC
00:CA24   8   8   ADC #$02
00:CA26   8   8   JSL $04B967
00:CA2A   8   8   PLD               ; Restore menu D before the common continuation.
00:CA2B   8   8   JMP $CF2E         ; Tail with A8 for either condition and for page $10.
```

### 00:CA2E

Page $10 timer.

```asm
; Source    M   X   Instruction       Interpretation
00:CA2E   8   8   DEC $3D
00:CA30   8   8   BNE $00:CA2B      ; Predecrement and tail directly to the shared JMP while nonzero.
00:CA32   8   8   LDA #$40
00:CA34   8   8   TSB $1F5E
00:CA37   8   8   LDA #$2F
00:CA39   8   8   JSL $00E97B
00:CA3D   8   8   BRA $00:CA12      ; At zero join the advancing page-eight path.
```

### 00:CA3F

Pages $0A and $12.

```asm
; Source    M   X   Instruction       Interpretation
00:CA3F   8   8   STZ $0A0E
00:CA42   8   8   STZ $0A0F
00:CA45   8   8   LDA $0060
00:CA48   8   8   BNE $00:CA5E      ; A nonzero global gate skips the timer setup but still publishes.
00:CA4A   8   8   LDA #$3C
00:CA4C   8   8   STA $3D           ; Set a fresh 60-step timer.
00:CA4E   8   8   PHD
00:CA4F   8   8   PEA $1898
00:CA52   8   8   PLD
00:CA53   8   8   LDA $0B
00:CA55   8   8   JSL $04B967
00:CA59   8   8   PLD               ; Restore menu D before incrementing the state.
00:CA5A   8   8   INC $02
00:CA5C   8   8   INC $02
00:CA5E   8   8   JMP $CF2E         ; Tail with A8.
```

### 00:CA61

Pages $0C and $14.

```asm
; Source    M   X   Instruction       Interpretation
00:CA61   8   8   DEC $3D
00:CA63   8   8   BNE $00:CA7E      ; All 60 updates reach the same tail, including expiration.
00:CA65   8   8   LDA $1FFF
00:CA68   8   8   EOR #$02          ; Toggle bit 1 and request player action $76.
00:CA6A   8   8   STA $1FFF
00:CA6D   8   8   STZ $0A
00:CA6F   8   8   LDA #$76
00:CA71   8   8   STA $09DA
00:CA74   8   8   STZ $09DB
00:CA77   8   8   STZ $0A7B
00:CA7A   8   8   LDA #$04
00:CA7C   8   8   STA $01           ; The next lifecycle call closes the display.
00:CA7E   8   8   JMP $CF2E         ; Publish once more on the expiration call, entering with A8.
```

### 00:CB35

Close and restore.

```asm
; Source    M   X   Instruction       Interpretation
00:CB35   8   8   LDA $27
00:CB37   8   8   ORA #$80
00:CB39   8   8   STA $1F37
00:CB3C   8   8   STZ $01           ; Clear all three state bytes.
00:CB3E   8   8   STZ $02
00:CB40   8   8   STZ $03
00:CB42   8   8   JSR $CFCB         ; Restore the original descriptors and staged list.
00:CB45   8   8   JSR $D0A5         ; Restore the saved display shadows.
```

### 00:CFEA

Preserve the neighbor of the phase byte.

```asm
; Source    M   X   Instruction       Interpretation
00:CFEA   8   8   LDA $00B4
00:CFED   8   8   STA $14
00:CFEF   8   8   LDA $00C1
00:CFF2   8   8   STA $15
00:CFF4   8   8   LDA $00C2
00:CFF7   8   8   STA $16
00:CFF9   8   8   LDA $1FAD         ; Read the display shadow before clearing it.
00:CFFC   8   8   STA $2F           ; Write the saved value into menu +$2F, high byte of the wide phase test.
```

### 00:D04F

Opening reset.

```asm
; Source    M   X   Instruction       Interpretation
00:D04F   8   8   STZ $09D1
00:D052   8   8   STZ $212E
00:D055   8   8   STZ $212F
00:D058   8   8   STZ $1FAD         ; Clearing the live shadow leaves the saved byte at +$2F unchanged.
```

### 00:D0CA

Closing restore.

```asm
; Source    M   X   Instruction       Interpretation
00:D0CA   8   8   LDA $2F
00:D0CC   8   8   STA $1FAD         ; Reinstate the saved byte.
```

### 00:CF92

Backup before first publication.

```asm
; Source    M   X   Instruction       Interpretation
00:CF92   8   8   PHP
00:CF93   8   8   REP #$30
00:CF95  16  16   PHB
00:CF96  16  16   LDX #$08D1
00:CF99  16  16   LDY #$B600
00:CF9C  16  16   LDA #$0030
00:CF9F  16  16   MVN $00,$7F       ; Save 49 descriptor bytes at $7F:B600.
00:CFA2  16  16   LDX #$0952
00:CFA5  16  16   LDY #$B680
00:CFA8  16  16   LDA #$004F
00:CFAB  16  16   MVN $00,$7F       ; Save 80 staging bytes at $7F:B680.
00:CFAE  16  16   PLB
00:CFAF  16  16   STZ $08D1         ; Clear a word at the start of each seven-byte descriptor.
00:CFB2  16  16   STZ $08D8
00:CFB5  16  16   STZ $08DF
00:CFB8  16  16   STZ $08E6
00:CFBB  16  16   STZ $08ED
00:CFBE  16  16   STZ $08F4
00:CFC1  16  16   STZ $08FB
00:CFC4  16  16   SEP #$20
00:CFC6   8  16   STZ $420C         ; Disable HDMA before restoring status.
00:CFC9   8  16   PLP
```

### 00:CFCA

Return after backup.

```asm
; Source    M   X   Instruction       Interpretation
00:CFCA   8   8   RTS               ; Restore the opening flow.
```

### 00:CFCB

Restore both areas on close.

```asm
; Source    M   X   Instruction       Interpretation
00:CFCB   8   8   PHP
00:CFCC   8   8   REP #$30
00:CFCE  16  16   PHB
00:CFCF  16  16   LDX #$B600
00:CFD2  16  16   LDY #$08D1
00:CFD5  16  16   LDA #$0030
00:CFD8  16  16   MVN $7F,$00       ; Move 49 bytes back to the descriptor block.
00:CFDB  16  16   LDX #$B680
00:CFDE  16  16   LDY #$0952
00:CFE1  16  16   LDA #$004F
00:CFE4  16  16   MVN $7F,$00       ; Restore all 80 staging bytes, including the portion the publisher never overwrites.
00:CFE7  16  16   PLB
00:CFE8  16  16   PLP
```

### 00:CFE9

Return after restoration.

```asm
; Source    M   X   Instruction       Interpretation
00:CFE9   8   8   RTS               ; Resume at $CB45.
```

### 08:8137

NMI shadow consumer, executed at $7E:2137.

Executed from `7E:2137` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8137  7E:2137   8   8   LDA $1FAD
08:813A  7E:213A   8   8   STA $2106         ; The shadow stored next to phase is the value sent to $2106.
```

### 08:8156

Descriptor loop, executed at $7E:2156.

Executed from `7E:2156` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8156  7E:2156   8   8   SEP #$30          ; Normalize both widths before channel assignment.
08:8158  7E:2158   8   8   STZ $C4
08:815A  7E:215A   8   8   LDX #$00
08:815C  7E:215C   8   8   LDY #$70          ; Start at channel 7.
08:815E  7E:215E   8   8   LDA $08D1,X
08:8161  7E:2161   8   8   BNE $08:8166      ; A live descriptor supplies all six register bytes.
08:8163  7E:2163   8   8   CLC               ; An inactive record shifts in a zero.
08:8164  7E:2164   8   8   BRA $08:818B
```

### 08:8166

Assemble channel mask, executed at $7E:2166.

Executed from `7E:2166` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8166  7E:2166   8   8   LDA $08D2,X
08:8169  7E:2169   8   8   STA $4300,Y       ; The opening descriptor sets direct mode 1.
08:816C  7E:216C   8   8   LDA $08D3,X
08:816F  7E:216F   8   8   STA $4301,Y       ; The first target is $2126, with the adjacent register selected by mode 1.
08:8172  7E:2172   8   8   LDA $08D4,X
08:8175  7E:2175   8   8   STA $4302,Y       ; The next three writes install $00:0902.
08:8178  7E:2178   8   8   LDA $08D5,X
08:817B  7E:217B   8   8   STA $4303,Y
08:817E  7E:217E   8   8   LDA $08D6,X
08:8181  7E:2181   8   8   STA $4304,Y
08:8184  7E:2184   8   8   LDA $08D7,X
08:8187  7E:2187   8   8   STA $4307,Y       ; The final bank byte is for indirect mode, unused here.
08:818A  7E:218A   8   8   SEC
08:818B  7E:218B   8   8   ROL $C4           ; Rotate the live bit into the mask.
08:818D  7E:218D   8   8   TXA
08:818E  7E:218E   8   8   CLC
08:818F  7E:218F   8   8   ADC #$07          ; Descriptor stride is seven.
08:8191  7E:2191   8   8   TAX
08:8192  7E:2192   8   8   TYA
08:8193  7E:2193   8   8   SEC
08:8194  7E:2194   8   8   SBC #$10          ; Step down one channel and stop before channel 0.
08:8196  7E:2196   8   8   TAY
08:8197  7E:2197   8   8   BNE $08:815E
08:8199  7E:2199   8   8   CLC
08:819A  7E:219A   8   8   ROL $C4           ; Final shift leaves bit 0 clear.
08:819C  7E:219C   8   8   RTS
```

### 08:8303

NMI staging transfer, executed at $7E:2303.

Executed from `7E:2303` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8303  7E:2303   8   8   LDA $09CE
08:8306  7E:2306   8   8   ORA $09D0
08:8309  7E:2309   8   8   BNE $08:832B      ; Nonzero inhibit bytes bypass the work.
08:830B  7E:230B   8   8   JSR $2043         ; Short targets are in bank $7E where this code executes.
08:830E  7E:230E   8   8   JSR $219D
08:8311  7E:2311   8   8   JSR $2388
08:8314  7E:2314   8   8   LDA $C4
08:8316  7E:2316   8   8   STA $420C         ; Enable the assembled channel mask.
08:8319  7E:2319   8   8   BEQ $08:832B      ; Zero mask bypasses this copy.
08:831B  7E:231B   8   8   REP #$30
08:831D  7E:231D  16  16   LDX #$0952
08:8320  7E:2320  16  16   LDY #$0902
08:8323  7E:2323  16  16   LDA #$004F
08:8326  7E:2326  16  16   MVN $00,$00       ; Copy 80 bytes from $00:0952 to $00:0902, including the 13-byte prefix published by the pause code.
08:8329  7E:2329  16  16   SEP #$30
```

## Sources

- `docs/parity/native-code/x3/x3-pause-open.md`
- `docs/parity/native-code/x3/x3-sub-tanks.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-event-07.md`
- `docs/parity/native-code/x3/x3-interrupts.md`
- `XSharpShared/Engine/Menus/X3PauseMenuController.cs`
- `XSharp/Engine/Players/PauseMenuProfile.cs`
- `XSharp/Engine/Players/PauseMenuPageFlow.cs`
- `XSharp.Tests/X3PauseMenuTests.cs`

## Open questions

- This records static control and memory traffic. The reachable values of the saved $1FAD byte at specific stage pauses and actual timing relative to NMI remain unmeasured.
- The first source has five direct line controls and a terminator. The 13-byte publish includes its fifth control but leaves the following two payload bytes and terminator outside the write. Their live values depend on the prior staging contents.
- The ordinary data bank is $06 per boot setup, the explicit opening descriptor copy and adjacent page pointer words. Interrupt addresses are listed at their ROM source and identified separately where execution is relocated.

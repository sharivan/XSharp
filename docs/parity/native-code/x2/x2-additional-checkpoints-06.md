# X2 — Crystal Snail checkpoint 4 and player state $18

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. Stage $06 has five physical records. Its last record resolves to $06:A99A. Player initialization explicitly recognizes the pair $06/$04, sets action $18 and clears the substate. The corresponding action entry is a bare RTS. This proves a consumer of the pair, not a normal route that selects it. The stage stream at $29:E920 contains 126 events. The only type 2 respawn markers are $29:EB4E, $29:EB8A and $29:ECB7 with parameters 1, 2 and 3. No type 2 ID $02 is present. MMXCore.LoadCheckpoints sizes an unexpanded X2 list from the maximum low nibble on these two IDs plus one. The default 06.xlevel therefore contains IDs 0 through 3. No alternate event or checkpoint list was found in this package. Event $6D at $29:E94D is the only event origin within the record's 256 by 224 initial viewport. Its own initializer replaces its coordinates relative to the camera. Its presence supports a connection to this isolated room, without proving activation or a checkpoint write.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Shared RAM | $1FAD | 1 | Stage index. Header writers supply the byte and initialization checks it against six. | `00:8C72`, `00:E3A1`, `00:E69C`, `08:951F` |
| Shared RAM | $1FB4 | 1 | Stage-local checkpoint index. All comparisons shown are byte comparisons. The resolver masks its wider read to one byte. | `00:976C`, `00:9776`, `01:FCA0`, `00:8E3B`, `00:E3A8`, `00:E692`, `00:E695`, `08:9526` |
| Shared RAM | $1FB2 | 1 | Nonzero selects checkpoint three on the examined setup path. Zero retains checkpoint zero. | `00:976F`, `00:9772`, `00:9776` |
| Header WRAM | $7F:840B | 2 | Adjacent stage and checkpoint bytes at offsets five and six of the header loaded at $7F:8406. The table-selected source is $0C:E000 for indices zero through two. | `00:8C45`, `00:8C6E`, `00:8E37`, `00:E39E`, `00:E3A5` |
| Header WRAM | $7F:8400 | 1 | Byte offset in the local restoration table. Zero dispatches to the initial field copy and advances to two. | `00:8E33`, `00:E379`, `00:E37C`, `00:E391` |
| Header selector | $7E:FFC7 | 1 | Index doubled for the two three-word source tables. The next value wraps to zero at three. | `00:8C2F`, `00:8C33`, `00:8C36`, `00:8C50`, `00:8C56` |
| Checkpoint directory | $06:A4D1 | 2 | Stage six list at relative offset $0058. The next list at $0062 leaves ten bytes for five little-endian words. | `00:E6A4`, `00:E6A8` |
| Stage six list | $06:A525 | 2 | The fifth entry at $06:A51D plus eight is relative offset $04D5. Add to $06:A4C5 to obtain the record. | `00:E6AC`, `00:E6AF` |
| Record at $06:A99A | +$00 | 4 | Object, tile, palette and fourth selector are all zero. The corresponding stores target $1F18 through $1F1B. | `00:9D7B`, `00:9D81`, `00:9D87`, `00:9D8D` |
| Record at $06:A99A | +$04 | 4 | Integer spawn X and Y, $0080 and $0480. | `00:E66F`, `00:E674` |
| Record at $06:A99A | +$08 | 4 | Initial camera X and Y, $0000 and $0500. | `00:E5F1`, `00:E5FD` |
| Record at $06:A99A | +$0C | 4 | Background origin X and Y, $0000 and $0280. | `00:E60F`, `00:E61B` |
| Record at $06:A99A | +$10 | 4 | Camera left and right origins are both zero. | `00:E627`, `00:E630` |
| Record at $06:A99A | +$16 | 2 | Maximum camera Y is $0500. The deferred minimum word at +$14 also equals $0500. | `00:E639`, `00:E63C` |
| Record at $06:A99A | +$18 | 4 | Both signed background parameters are zero. | `00:E642`, `00:E648` |
| Record at $06:A99A | +$1C | 1 | Optional program offset zero. The first list byte at $06:A435 is zero. | `00:E64E`, `00:E651`, `00:E655` |
| Record at $06:A99A | +$1D | 2 | The last two record bytes are $10 for the collision delay and $40 for player +$69. | `00:E663`, `00:E666`, `00:E668`, `00:E66B` |
| Player at $09D8 | +$01 | 1 | Major phase, initialized to two before the stage-specific action test. | `08:9479`, `08:94E6` |
| Player at $09D8 | +$02 | 1 | Action byte offset. The $06/$04 override selects $18 instead of the provisional $22. | `08:94EA`, `08:952B`, `08:BA88`, `08:C664`, `08:962F` |
| Player at $09D8 | +$03 | 1 | Substate reset by the common action setter. | `08:C666` |
| Type 3 event slot | +$0A | 1 | ID doubled for the word dispatch. The stage-six placement has ID $6D and variant zero. | `00:D221`, `00:D223`, `00:D225` |
| Actor $6D direct page | +$04 | 3 | Fractional X byte followed by a little-endian integer. Initialization replaces the integer and the reviewed motion step subtracts one pixel. | `02:D506`, `02:D568`, `02:D56E`, `02:D574` |
| Actor $6D direct page | +$07 | 3 | Fractional Y byte followed by the integer. The step adds $C0 in 1/256-pixel units. | `02:D50F`, `02:D57B`, `02:D581`, `02:D587` |
| Actor $6D direct page | +$3C | 2 | Word timer initialized to 128 and consumed by the first motion phase. | `02:D558`, `02:D55C`, `02:D58E`, `02:D596` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:8899` | `4D 8B` | `00` | `00:8B4D` | `00:8876` | Outer state four calls the inner selector. |
| `00:889B` | `21 8E` | `00` | `00:8E21` | `00:8876` | Outer state six reads the loaded checkpoint byte on phase zero. |
| `00:8B56` | `18 8C` | `00` | `00:8C18` | `00:8B4F` | Inner phase four enters at the decrement, after the loop helper. |
| `06:8745` | `00 E0` | `0C` | `0C:E000` | `00:8C38` | Word from the parallel header-source table. MVN at $00:8C45 supplies bank $0C after the stack transfer to X. |
| `06:8747` | `00 E0` | `0C` | `0C:E000` | `00:8C38` | Word from the parallel header-source table. MVN at $00:8C45 supplies bank $0C after the stack transfer to X. |
| `06:8749` | `00 E0` | `0C` | `0C:E000` | `00:8C38` | Word from the parallel header-source table. MVN at $00:8C45 supplies bank $0C after the stack transfer to X. |
| `00:8EAE` | `67 9D` | `00` | `00:9D67` | `00:8EAD` | Resolve resource selectors using the active stage and point. |
| `00:E298` | `70 E3` | `00` | `00:E370` | `00:E297` | Program-bank header state dispatch. |
| `00:E383` | `89 E3` | `00` | `00:E389` | `00:E37C` | Header state zero restores the stage and checkpoint bytes. |
| `00:9D79` | `90 E6` | `00` | `00:E690` | `00:9D78` | Resource-selector lookup. |
| `00:E5ED` | `90 E6` | `00` | `00:E690` | `00:E5EC` | Camera lookup. |
| `00:E661` | `90 E6` | `00` | `00:E690` | `00:E660` | Player spawn lookup. |
| `00:9CC7` | `5B E6 00` | encoded | `00:E65B` | `00:9CC6` | Long call after binding the player direct page. |
| `08:94C6` | `CA 94` | `08` | `08:94CA` | `08:947B` | First player routine selected by phase zero. |
| `08:94C8` | `CB 95` | `08` | `08:95CB` | `08:947B` | Second player routine selected by phase two. |
| `08:953C` | `86 BA` | `08` | `08:BA86` | `08:953B` | Tail call shared by stage six point four and stage five point six. |
| `08:BA8B` | `64 C6` | `08` | `08:C664` | `08:BA8A` | Action setter resets the player substate. |
| `08:964C` | `34 A7` | `08` | `08:A734` | `08:9631` | Entry at $9634 plus $18 selects a single return instruction. |
| `00:FC68` | `72 FE` | `00` | `00:FE72` | `00:D225` | Type 3 program-bank word at $FB8E plus twice $6D. |
| `00:FE73` | `B4 D4 02` | encoded | `02:D4B4` | `00:FE72` | Long-call operand for actor $6D. |
| `02:D4B9` | `BF D4` | `02` | `02:D4BF` | `02:D4B6` | First major entry selects the setup table. |
| `02:D4BB` | `31 D5` | `02` | `02:D531` | `02:D4B6` | Second major entry selects the processing table. |
| `02:D4C4` | `CA D4` | `02` | `02:D4CA` | `02:D4C1` | First setup phase. Position writes in its later part start at $02:D4FF. |
| `02:D4C6` | `1B D5` | `02` | `02:D51B` | `02:D4C1` | Second setup phase. |
| `02:D4C8` | `26 D5` | `02` | `02:D526` | `02:D4C1` | Third setup phase. |
| `02:D53F` | `51 D5` | `02` | `02:D551` | `02:D533` | First processing phase initializes the timer. |
| `02:D541` | `63 D5` | `02` | `02:D563` | `02:D533` | Second processing phase moves the actor. |
| `02:D58A` | `1C D6` | `02` | `02:D61C` | `02:D589` | Separate accumulator update. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:9761

Check the ordinary stage-setup selector.

```asm
; Source    M   X   Instruction       Interpretation
00:9761   8   8   LDA $1FAD         ; Read the selected stage. The following doubled value plus four becomes a separate request index in Y.
00:9764   8   8   ASL A
00:9765   8   8   CLC
00:9766   8   8   ADC #$04
00:9768   8   8   TAY
00:9769   8   8   JSR $AFB6         ; Submit the stage-dependent request before writing the checkpoint.
00:976C   8   8   STZ $1FB4         ; Initialize checkpoint zero.
00:976F   8   8   LDA $1FB2
00:9772   8   8   BEQ $00:9779      ; With $1FB2 clear, retain zero.
00:9774   8   8   LDA #$03
00:9776   8   8   STA $1FB4         ; The nonzero path selects three, never four.
00:9779   8   8   JSR $9FE9         ; Continue setup after this selection.
00:977C   8   8   LDA #$04
00:977E   8   8   STA $D1           ; Set $D1 to four. This is a process state, distinct from checkpoint $1FB4.
00:9780   8   8   STZ $D2           ; Reset the two nested process bytes.
00:9782   8   8   STZ $D3
00:9784   8   8   RTS
```

### 01:FC9C

Isolate the successful marker write after the side test.

```asm
; Source    M   X   Instruction       Interpretation
01:FC9C   8   8   LDA $0B           ; The parameter comes from the active type 2 event slot. Stage $06 markers have values 1, 2 and 3.
01:FC9E   8   8   AND #$3F          ; The native destination uses six bits. The package sizing code uses four. The values coincide for these three placements.
01:FCA0   8   8   STA $1FB4         ; Store only the masked byte in the checkpoint slot.
01:FCA3   8   8   JML $00DB4B       ; Leave via the shared retirement path.
```

### 00:8874

Resolve the stage-header sequence through byte selector $39.

```asm
; Source    M   X   Instruction       Interpretation
00:8874   8   8   LDX $39           ; The selected byte indexes program-bank words at $8895.
00:8876   8   8   JSR ($8895,X)     ; Offset four enters the second-level selector. Offset six enters the header setup.
```

### 00:8B4D

Select a subroutine through byte $3A.

```asm
; Source    M   X   Instruction       Interpretation
00:8B4D   8   8   LDX $3A
00:8B4F   8   8   JMP ($8B52,X)     ; The third word at $8B56 sends offset four to the countdown test at $8C18.
```

### 00:8C15

Load a header from the three-entry source table.

```asm
; Source    M   X   Instruction       Interpretation
00:8C15   8   8   JSR $815F         ; Subsequent nonzero countdown iterations call this helper before decrementing.
00:8C18   8   8   DEC $D6
00:8C1A   8   8   BNE $00:8C15      ; Repeat until the byte reaches zero.
00:8C1C   8   8   LDA #$06
00:8C1E   8   8   STA $39           ; Choose outer selector six, a process state distinct from the stage ID.
00:8C20   8   8   STZ $3A           ; Reset the inner phase so the next outer dispatch takes the header initialization path.
00:8C22   8   8   JSR $84F5         ; Call the first setup service.
00:8C25   8   8   JSR $8619         ; Call the next setup service.
00:8C28   8   8   LDA $7EFFC6       ; This load is superseded by the following word load. No branch here tests $7E:FFC6.
00:8C2C   8   8   PHB
00:8C2D   8   8   REP #$30          ; Use 16-bit A and indexes for the table reads and block move.
00:8C2F  16  16   LDA $7EFFC7
00:8C33  16  16   AND #$00FF        ; Use only the low byte from $7E:FFC7. No clamp precedes the reads.
00:8C36  16  16   ASL A             ; Double for two parallel word tables.
00:8C37  16  16   TAX
00:8C38  16  16   LDA $068745,X     ; The offsets 0, 2 and 4 all yield source word $E000.
00:8C3C  16  16   PHA
00:8C3D  16  16   LDA $06874B,X     ; Each matching count word is $03FF, meaning 1024 bytes for MVN.
00:8C41  16  16   PLX               ; Pop the saved source word into X.
00:8C42  16  16   LDY #$8406
00:8C45  16  16   MVN $0C,$7F       ; The encoded banks copy $0C:E000 to $7F:8406. Source bytes +5 and +6 are $00 and $02.
00:8C48  16  16   PLB               ; Restore the saved data bank after MVN.
00:8C49  16  16   SEP #$30
00:8C4B   8   8   LDA $7EFFC7
00:8C4F   8   8   INC A
00:8C50   8   8   CMP #$03
00:8C52   8   8   BCC $00:8C56      ; The next selector remains below three or is reset to zero.
00:8C54   8   8   LDA #$00
00:8C56   8   8   STA $7EFFC7       ; Store the next selector for a later pass.
00:8C5A   8   8   BRA $00:8C6E      ; Skip the following alternate block and read the stage from this header.
```

### 00:8C6E

Take the stage from the loaded header.

```asm
; Source    M   X   Instruction       Interpretation
00:8C6E   8   8   LDA $7F840B       ; Header byte +5 becomes the stage selector.
00:8C72   8   8   STA $1FAD         ; For each of the three checked table entries this is zero.
00:8C75   8   8   LDA $1FAD
00:8C78   8   8   ASL A
00:8C79   8   8   CLC
00:8C7A   8   8   ADC #$04
00:8C7C   8   8   TAY
00:8C7D   8   8   JMP $AFB6         ; Tail-call the request service with Y equal to twice the stage plus four.
```

### 00:8E21

Read the corresponding checkpoint at the next outer state.

```asm
; Source    M   X   Instruction       Interpretation
00:8E21   8   8   LDX $3A
00:8E23   8   8   BNE $00:8E57      ; The already initialized path dispatches on another byte.
00:8E25   8   8   LDA #$02
00:8E27   8   8   STA $3A           ; Advance the setup phase to two.
00:8E29   8   8   STZ $1FD0         ; Clear $1FD0 and seed $1FD1 with $10.
00:8E2C   8   8   LDA #$10
00:8E2E   8   8   STA $1FD1
00:8E31   8   8   LDA #$00
00:8E33   8   8   STA $7F8400       ; Select header state zero.
00:8E37   8   8   LDA $7F840C       ; Read header byte +6. The three checked source entries contain two here.
00:8E3B   8   8   STA $1FB4         ; Copy the byte to $1FB4. This store alone does not select point four.
```

### 00:8EA5

Check a later header-path load and camera adjustment.

```asm
; Source    M   X   Instruction       Interpretation
00:8EA5   8   8   LDA $1FB5
00:8EA8   8   8   BNE $00:8EAD      ; A nonzero $1FB5 bypasses the optional helper.
00:8EAA   8   8   JSR $DB74         ; Call the conditional setup helper before resolving the checkpoint.
00:8EAD   8   8   JSR $9D67         ; Enter the stage loader using the current stage and checkpoint bytes.
00:8EB0   8   8   REP #$20
00:8EB2  16   8   LDA $1E60
00:8EB5  16   8   STA $D6           ; Preserve the returned camera Y in a word.
00:8EB7  16   8   SEC
00:8EB8  16   8   SBC #$0100
00:8EBB  16   8   STA $1E60         ; Replace $1E60 with the returned Y minus 256.
00:8EBE  16   8   SEC
00:8EBF  16   8   SBC #$0020
00:8EC2  16   8   STA $1E7C         ; Set $1E7C to the returned Y minus a total of 288. Do not infer a permanent camera lock from the record alone.
00:8EC5  16   8   SEP #$20
00:8EC7   8   8   RTS
```

### 00:E28B

Follow the independent header restoration entry.

```asm
; Source    M   X   Instruction       Interpretation
00:E28B   8   8   LDA $0A0E
00:E28E   8   8   STA $0A10         ; Copy the first input byte into the previous-input pair.
00:E291   8   8   LDA $0A0F
00:E294   8   8   STA $0A11         ; Copy the adjacent byte.
00:E297   8   8   JMP $E370         ; Tail-call the header state dispatcher.
```

### 00:E370

Select a header routine using data bank $7F.

```asm
; Source    M   X   Instruction       Interpretation
00:E370   8   8   PHB
00:E371   8   8   PHD
00:E372   8   8   PHP
00:E373   8   8   SEP #$30          ; Force byte A and index registers while saving the entry status.
00:E375   8   8   LDA #$7F
00:E377   8   8   PHA
00:E378   8   8   PLB               ; Set DBR to $7F for absolute header accesses.
00:E379   8   8   LDX $8400         ; Read the state as a byte offset.
00:E37C   8   8   JSR ($E383,X)     ; The first of three program-bank words routes state zero to $00:E389.
00:E37F   8   8   PLP               ; Restore the saved status on return. Later cleanup lies outside the excerpt.
```

### 00:E389

Restore the pair from variable header contents.

```asm
; Source    M   X   Instruction       Interpretation
00:E389   8   8   LDA #$00
00:E38B   8   8   STA $001F39       ; Clear the shared byte through an explicit bank-zero address.
00:E38F   8   8   LDA #$02
00:E391   8   8   STA $8400         ; Advance header state to two.
00:E394   8   8   JSR $E4D5         ; Restore additional fields. This subroutine returns with byte A and indexes.
00:E397   8   8   LDA $840A
00:E39A   8   8   STA $0009CC       ; Copy the header clock to $09CC.
00:E39E   8   8   LDA $840B         ; Use DBR $7F to read the stage byte.
00:E3A1   8   8   STA $001FAD       ; Write the stage via a long bank-zero store.
00:E3A5   8   8   LDA $840C         ; Read the adjacent checkpoint byte.
00:E3A8   8   8   STA $001FB4       ; Write the checkpoint without comparing it to the number of package entries.
```

### 00:9D67

Load the four stage selectors.

```asm
; Source    M   X   Instruction       Interpretation
00:9D67   8   8   REP #$10          ; The caller uses byte A. Widen only indexes.
00:9D69   8  16   LDA #$A0
00:9D6B   8  16   STA $09FF         ; Seed player HP state before resource selection.
00:9D6E   8  16   REP #$10
00:9D70   8  16   LDA #$09
00:9D72   8  16   STA $00CF         ; Write the initial mode mirror.
00:9D75   8  16   STZ $09D1         ; Clear the frame routine selector.
00:9D78   8  16   JSR $E690         ; The resolver returns a word displacement in X and byte A.
00:9D7B   8  16   LDA $A4C5,X
00:9D7E   8  16   STA $1F18         ; Object selector for 06/4 is zero.
00:9D81   8  16   LDA $A4C6,X
00:9D84   8  16   STA $1F19         ; Tile selector is zero.
00:9D87   8  16   LDA $A4C7,X
00:9D8A   8  16   STA $1F1A         ; Palette selector is zero.
00:9D8D   8  16   LDA $A4C8,X
00:9D90   8  16   STA $1F1B         ; Fourth selector is zero. The other four stage $06 records instead have $04 here.
00:9D93   8  16   SEP #$10          ; Narrow index registers.
```

### 00:E690

Resolve stage 6 and checkpoint 4 using relative words.

```asm
; Source    M   X   Instruction       Interpretation
00:E690   8  16   REP #$20
00:E692  16  16   LDA $1FB4         ; Use the low byte of the checkpoint word. The caller has selected 16-bit indexes.
00:E695  16  16   AND #$00FF
00:E698  16  16   ASL A
00:E699  16  16   STA $0000         ; Store eight for point four.
00:E69C  16  16   LDA $1FAD         ; Mask the stage independently.
00:E69F  16  16   AND #$00FF
00:E6A2  16  16   ASL A
00:E6A3  16  16   TAX
00:E6A4  16  16   LDA $A4C5,X       ; DBR $06 and X = $000C address $06:A4D1. The word is $0058. The next list starts at $0062, giving five entries.
00:E6A7  16  16   CLC
00:E6A8  16  16   ADC $0000         ; Add the saved eight to obtain list element displacement $0060.
00:E6AB  16  16   TAX
00:E6AC  16  16   LDA $A4C5,X       ; Read $04D5 at $06:A525. This is relative to $06:A4C5, giving $06:A99A.
00:E6AF  16  16   TAX               ; Return X = $04D5, rather than an absolute address.
00:E6B0  16  16   SEP #$20          ; Narrow only A.
00:E6B2   8  16   RTS
```

### 00:E5E2

Read initial geometry and the optional camera list selector.

```asm
; Source    M   X   Instruction       Interpretation
00:E5E2   8   8   PHP
00:E5E3   8   8   SEP #$20
00:E5E5   8   8   REP #$10
00:E5E7   8  16   LDA #$02
00:E5E9   8  16   STA $1E99         ; Seed camera control $1E99 with two.
00:E5EC   8  16   JSR $E690         ; Resolve the current checkpoint before word copies.
00:E5EF   8  16   REP #$20
00:E5F1  16  16   LDA $A4CD,X
00:E5F4  16  16   STA $1E5D         ; Initial X is zero, mirrored at $1E7A and $00B5.
00:E5F7  16  16   STA $1E7A
00:E5FA  16  16   STA $00B5
00:E5FD  16  16   LDA $A4CF,X
00:E600  16  16   STA $1E60         ; Initial Y is $0500, mirrored at $1E7C and $00B7.
00:E603  16  16   STA $1E7C
00:E606  16  16   STA $00B7
00:E609  16  16   STA $1E6A         ; Seed both minimum Y values with this same $0500.
00:E60C  16  16   STA $1E78
00:E60F  16  16   LDA $A4D1,X
00:E612  16  16   STA $1E9D         ; Background X starts at zero.
00:E615  16  16   STA $1EBA
00:E618  16  16   STA $00B9
00:E61B  16  16   LDA $A4D3,X
00:E61E  16  16   STA $1EA0         ; Background Y starts at $0280.
00:E621  16  16   STA $1EBC
00:E624  16  16   STA $00BB
00:E627  16  16   LDA $A4D5,X
00:E62A  16  16   STA $1E66         ; Set the left limit pair to zero.
00:E62D  16  16   STA $1E6E
00:E630  16  16   LDA $A4D7,X
00:E633  16  16   STA $1E68         ; Set the right limit pair to zero.
00:E636  16  16   STA $1E70
00:E639  16  16   LDA $A4DB,X
00:E63C  16  16   STA $1E6C         ; The maximum Y pair is $0500.
00:E63F  16  16   STA $1E7E
00:E642  16  16   LDA $A4DD,X
00:E645  16  16   STA $1EA2         ; The first parameter word is zero.
00:E648  16  16   LDA $A4DF,X
00:E64B  16  16   STA $1EA4         ; The second parameter word is also zero.
00:E64E  16  16   LDA $A4E1,X
00:E651  16  16   AND #$00FF        ; Keep only the list selector at record +$1C.
00:E654  16  16   TAY
00:E655  16  16   JSL $01820B       ; Selector zero resolves to an empty program via $06:A423, leaving control at two.
00:E659  16  16   PLP               ; Restore the caller status.
```

### 00:9CBF

Bind the player direct page for the checkpoint spawn call.

```asm
; Source    M   X   Instruction       Interpretation
00:9CBF  16   8   SEP #$20          ; Narrow A before the call.
00:9CC1   8   8   PHD
00:9CC2   8   8   PEA $09D8
00:9CC5   8   8   PLD               ; The pushed word sets D to $09D8.
00:9CC6   8   8   JSL $00E65B       ; Run the player copy with the current checkpoint.
00:9CCA   8   8   PLD               ; Restore the previous direct page.
```

### 00:E65B

Read the conditional spawn coordinates and player bytes.

```asm
; Source    M   X   Instruction       Interpretation
00:E65B   8   8   PHP
00:E65C   8   8   SEP #$20
00:E65E   8   8   REP #$10
00:E660   8  16   JSR $E690         ; Resolve with 16-bit indexes.
00:E663   8  16   LDA $A4E2,X
00:E666   8  16   STA $64           ; Copy the guard value $10 to player +$64.
00:E668   8  16   LDA $A4E3,X
00:E66B   8  16   STA $69           ; Copy $40 to player +$69.
00:E66D   8  16   REP #$20
00:E66F  16  16   LDA $A4C9,X
00:E672  16  16   STA $05           ; Integer player X is 128 pixels.
00:E674  16  16   LDA $A4CB,X
00:E677  16  16   STA $08           ; Integer player Y is 1152, initially 128 pixels above the record camera origin.
00:E679  16  16   PLP               ; Restore status before the long return.
```

### 08:942A

Establish the player direct page in the player service.

```asm
; Source    M   X   Instruction       Interpretation
08:942A   8   8   SEP #$30          ; Force byte register widths.
08:942C   8   8   PEA $09D8
08:942F   8   8   PLD               ; Pull $09D8 into D for the player fields.
```

### 08:9479

Dispatch initialization or the active player path.

```asm
; Source    M   X   Instruction       Interpretation
08:9479   8   8   LDX $01           ; Use the byte at +$01 without further scaling.
08:947B   8   8   JSR ($94C6,X)     ; Two program-bank words select phase zero or two.
```

### 08:94CA

Establish the default action before the special stage tests.

```asm
; Source    M   X   Instruction       Interpretation
08:94CA   8   8   LDA #$FF
08:94CC   8   8   STA $10           ; Initialize +$10 and clear +$18 and +$73.
08:94CE   8   8   STZ $18
08:94D0   8   8   STZ $73
08:94D2   8   8   LDA #$FF
08:94D4   8   8   STA $10
08:94D6   8   8   STZ $64           ; Clear +$64 if this player initializer executes. The spawn copy also writes this field.
08:94D8   8   8   LDA #$04
08:94DA   8   8   STA $78           ; Set +$78 to four.
08:94DC   8   8   STZ $04           ; Clear both position fractions.
08:94DE   8   8   STZ $07
08:94E0   8   8   LDA #$49
08:94E2   8   8   STA $6F           ; Initialize +$6F to $49.
08:94E4   8   8   LDA #$02
08:94E6   8   8   STA $01           ; Select phase two for later player calls.
08:94E8   8   8   LDA #$22
08:94EA   8   8   STA $02           ; Set the provisional action to $22.
08:94EC   8   8   LDA #$6F
08:94EE   8   8   JSR $C65A         ; Call the selector wrapper with A = $6F.
08:94F1   8   8   LDA $1FAD
08:94F4   8   8   CMP #$07
08:94F6   8   8   BNE $08:950E      ; Stage six skips the stage-seven case and branches to $08:950E.
```

### 08:950E

Recognize the exact stage and checkpoint pair in player initialization.

```asm
; Source    M   X   Instruction       Interpretation
08:950E   8   8   LDA $1FAE
08:9511   8   8   CMP #$05
08:9513   8   8   BNE $08:951F      ; The separate $1FAE check can skip the two requests, but both paths reach $08:951F.
08:9515   8   8   LDA #$44
08:9517   8   8   JSR $C664         ; When $1FAE is five, request action $44 before the stage test.
08:951A   8   8   LDA #$52
08:951C   8   8   JSR $C65A         ; Request selector $52 on the same path.
08:951F   8   8   LDA $1FAD
08:9522   8   8   CMP #$06
08:9524   8   8   BNE $08:952D      ; Only stage six reads the checkpoint at $08:9526.
08:9526   8   8   LDA $1FB4
08:9529   8   8   CMP #$04          ; Compare the checkpoint byte to four.
08:952B   8   8   BEQ $08:953B      ; Equality goes straight to the common action override.
08:952D   8   8   LDA $1FAD
08:9530   8   8   CMP #$05
08:9532   8   8   BNE $08:954C      ; Stage six with any other checkpoint continues at $08:954C.
08:9534   8   8   LDA $1FB4
08:9537   8   8   CMP #$06
08:9539   8   8   BNE $08:953E      ; Stage five checkpoint six also enters the same override.
08:953B   8   8   JMP $BA86         ; Tail-jump to the action-$18 setter, bypassing the rest of this initialization branch.
```

### 08:BA86

Set action $18 and return to the player service.

```asm
; Source    M   X   Instruction       Interpretation
08:BA86   8   8   SEP #$30          ; Force both registers narrow on entry.
08:BA88   8   8   LDA #$18
08:BA8A   8   8   JSR $C664         ; The helper receives decimal 24 and clears the substate.
08:BA8D   8   8   RTS               ; The preceding jump was a tail call.
```

### 08:C664

Write the requested action and reset its substate.

```asm
; Source    M   X   Instruction       Interpretation
08:C664   8   8   STA $02           ; Store A as the new action.
08:C666   8   8   STZ $03           ; Always restart at substate zero.
08:C668   8   8   RTS
```

### 08:962F

Resolve the resulting player action on a later call.

```asm
; Source    M   X   Instruction       Interpretation
08:962F   8   8   LDX $02           ; Use the action still present after the earlier player checks.
08:9631   8   8   JMP ($9634,X)     ; At offset $18 the word at $08:964C selects $08:A734.
```

### 08:A734

Observe the action-specific return.

```asm
; Source    M   X   Instruction       Interpretation
08:A734   8   8   RTS               ; This action entry consists solely of RTS. It leaves the surrounding player processing intact.
```

### 00:D221

Resolve the type 3 actor in the 06/4 viewport.

```asm
; Source    M   X   Instruction       Interpretation
00:D221   8   8   LDA $0A           ; Event origin $29:E94D has type 3 and ID $6D. Its point is (128,1312), within X = 0..255 and Y = 1280..1503.
00:D223   8   8   ASL A
00:D224   8   8   TAX
00:D225   8   8   JMP ($FB8E,X)     ; Doubling ID $6D gives $DA, selecting the word at $00:FC68.
```

### 00:FE72

Bridge event $6D to its bank-two controller.

```asm
; Source    M   X   Instruction       Interpretation
00:FE72   8   8   JSL $02D4B4       ; The long target is $02:D4B4. Its caller returns with RTS after the controller returns long.
00:FE76   8   8   RTS
```

### 02:D4B4

Select an actor lifetime phase.

```asm
; Source    M   X   Instruction       Interpretation
02:D4B4   8   8   LDX $01
02:D4B6   8   8   JMP ($D4B9,X)     ; Three program-bank words at $D4B9 select setup, processing and cleanup by even byte offset.
```

### 02:D4BF

Dispatch actor setup.

```asm
; Source    M   X   Instruction       Interpretation
02:D4BF   8   8   LDX $02
02:D4C1   8   8   JMP ($D4C4,X)     ; The first entry at $D4C4 is $D4CA. Its later position calculations are shown separately.
```

### 02:D4FF

Replace the authored actor position with camera-relative coordinates.

```asm
; Source    M   X   Instruction       Interpretation
02:D4FF  16   8   CLC               ; REP #$20 at $02:D4EB widened A before the intervening word writes.
02:D500  16   8   LDA $1E5D
02:D503  16   8   ADC #$0100        ; Add one screen width to the live camera X.
02:D506  16   8   STA $05           ; Replace actor integer X with that result. For the record origin it would be 256.
02:D508  16   8   CLC
02:D509  16   8   LDA $1E60
02:D50C  16   8   ADC #$0000
02:D50F  16   8   STA $08           ; The Y calculation adds zero to the live camera Y. With the record origin it would be 1280.
02:D511  16   8   SEP #$20
02:D513   8   8   INC $00A1         ; Increment the shared update request byte.
02:D516   8   8   LDA #$02
02:D518   8   8   STA $02           ; Select the next actor setup substate. The code here does not select the checkpoint.
02:D51A   8   8   RTL
```

### 02:D51B

Advance the second setup substate.

```asm
; Source    M   X   Instruction       Interpretation
02:D51B   8   8   LDY #$A8
02:D51D   8   8   JSL $008707       ; Call the shared service with Y = $A8.
02:D521   8   8   LDA #$04
02:D523   8   8   STA $02           ; Set the final setup substate to four.
02:D525   8   8   RTL
```

### 02:D526

Switch to the active actor table.

```asm
; Source    M   X   Instruction       Interpretation
02:D526   8   8   JSL $04CB8E       ; Call the shared actor routine.
02:D52A   8   8   LDA #$02
02:D52C   8   8   STA $01           ; Enter major phase two.
02:D52E   8   8   STZ $02           ; Start at offset zero in the active table.
02:D530   8   8   RTL
```

### 02:D531

Run the actor substate and two common services.

```asm
; Source    M   X   Instruction       Interpretation
02:D531   8   8   LDX $02
02:D533   8   8   JSR ($D53F,X)     ; Select one of nine words at $D53F using the current even byte offset.
02:D536   8   8   JSL $04CB8E       ; Call a common actor service after the selected state returns.
02:D53A   8   8   JSL $04CBE8       ; Call the second common service before the long return.
02:D53E   8   8   RTL
```

### 02:D551

Seed the actor motion interval.

```asm
; Source    M   X   Instruction       Interpretation
02:D551   8   8   LDA #$04
02:D553   8   8   STA $00C1         ; Replace the main-screen mirror with $04.
02:D556   8   8   LDA #$80
02:D558   8   8   STA $3C           ; Write $0080 as the two-byte countdown at +$3C.
02:D55A   8   8   LDA #$00
02:D55C   8   8   STA $3D
02:D55E   8   8   INC $02           ; Advance twice to select byte offset two.
02:D560   8   8   INC $02
02:D562   8   8   RTS
```

### 02:D563

Apply 128 scheduled increments of fixed-point motion.

```asm
; Source    M   X   Instruction       Interpretation
02:D563   8   8   CLC
02:D564   8   8   LDA $04
02:D566   8   8   ADC #$00
02:D568   8   8   STA $04           ; Start the three-byte X addition with the fractional byte.
02:D56A   8   8   LDA $05
02:D56C   8   8   ADC #$FF
02:D56E   8   8   STA $05
02:D570   8   8   LDA $06
02:D572   8   8   ADC #$FF
02:D574   8   8   STA $06           ; The complete addend $FFFF00 represents minus one pixel.
02:D576   8   8   CLC
02:D577   8   8   LDA $07
02:D579   8   8   ADC #$C0
02:D57B   8   8   STA $07           ; Start the Y addition with fractional byte $C0.
02:D57D   8   8   LDA $08
02:D57F   8   8   ADC #$00
02:D581   8   8   STA $08
02:D583   8   8   LDA $09
02:D585   8   8   ADC #$00
02:D587   8   8   STA $09           ; The complete addend $0000C0 represents three quarters of a pixel.
02:D589   8   8   JSR $D61C         ; Call the helper for a separate accumulator at +$39.
02:D58C   8   8   REP #$20
02:D58E  16   8   DEC $3C           ; Decrement the word timer once per call.
02:D590  16   8   SEP #$20
02:D592   8   8   BNE $02:D59C      ; SEP preserved the result of the word decrement. On nonzero, retain this phase.
02:D594   8   8   LDA #$30
02:D596   8   8   STA $3C           ; After 128 calls the net displacement is (-128,+96) pixels. Set the next timer to 48.
02:D598   8   8   INC $02           ; Advance to the following actor phase.
02:D59A   8   8   INC $02
02:D59C   8   8   RTS
```

### 02:D61C

Separate the actor counter from actual position.

```asm
; Source    M   X   Instruction       Interpretation
02:D61C   8   8   CLC
02:D61D   8   8   LDA $39
02:D61F   8   8   ADC #$00
02:D621   8   8   STA $39           ; Add zero to the low byte.
02:D623   8   8   LDA $3A
02:D625   8   8   ADC #$01
02:D627   8   8   STA $3A           ; Increment the middle byte through the same carry chain.
02:D629   8   8   LDA $3B
02:D62B   8   8   ADC #$00
02:D62D   8   8   STA $3B           ; Propagate any carry into the high byte.
02:D62F   8   8   LDA #$7A
02:D631   8   8   CMP $3A
02:D633   8   8   BCS $02:D637      ; Leave values up to $7A unchanged.
02:D635   8   8   STA $3A           ; Clamp the middle byte alone to $7A.
02:D637   8   8   RTS
```

## Sources

- `docs/parity/native-checkpoints/README.md`
- `docs/parity/native-code/x2/x2-checkpoint-loader.md`
- `docs/parity/native-code/x2/x2-crystal-snail.md`
- `docs/levels/native-spatial-triggers.md`
- `docs/levels/native-stage-variants.md`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/06.xlevel`

## Open questions

- No verified producer of stage $06 with checkpoint $04 was located. The examined startup selector writes zero or three. The three indexed header entries all copy the same record containing stage zero and checkpoint two. A generic writer can restore whatever bytes are already in $7F:840B/C. This is insufficient evidence for a reachable $06/$04 header. Untraced transitions, alternate inputs and dynamically generated events remain open.
- The exact five-byte sequence A9 04 8D B4 1F (8-bit LDA #$04 followed by STA $1FB4) occurs four times in this image. The surrounding code selects stage $00 at the $00:89B1 occurrence, stage $03 at $00:9BF7 and $00:A21E, and stage $07 at $00:A56D. None of those four sites establishes a route to 06/4. This exact-pattern search does not exclude computed values, indirect writes or other instruction sequences.
- The first package event has type 0 and ID $0B. MMXCore.LoadEvents translates its native parameter $10 to $04 for an item. It is not a type 2 respawn marker. No other stage $06 event differed from events/native.json in type, ID, subtype or integer coordinates.
- The camera rectangle is the initial record geometry. A separate header-driven loader can subsequently subtract from camera Y. The spatial observation is not a trace of streaming, activation or actual actor scheduling. Another type 3 $6D variant zero lies inside checkpoint 00/5 at $29:D438, which also does not establish a selector for 06/4.
- The action at $08:A734 returns immediately when reached. Other player services, including pre-dispatch action replacement and post-dispatch updates, can still run. No gameplay capture or emulator test was performed.

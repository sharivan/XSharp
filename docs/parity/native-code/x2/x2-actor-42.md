# X2 — Wheel Gator stage barrier and four-column demolition

Static X2 USA headerless SHA-1 637079014421563283CDED6AEAA0604597B2E33C. The single packaged type 3 ID $42 placement is stage $08 index 9, subtype $00 at (512,1696), matching the seven-byte event at $29F0F7. The type 1 item-tracer target at the same position is a separate record. This solid actor has 32 HP and a selective response row. A lethal hit immediately requests stage edit 0. Four descending columns follow on demolition visits 1, 5, 9 and 13. Each requests four fixed-position effects and two one-cell map edits. The fourth changes the requested camera bounds and moves the actor to a new effect origin for 240 further updates before retirement. No proper name is established.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Barrier DP, $0D18 plus $40 times slot | +$00 | 1 | Nonzero status admits the ordinary scan, with fifteen possible records in the pool. | `80:D1C9` |
| Barrier DP, $0D18 plus $40 times slot | +$01 | 1 | Even mode offset. Zero initializes and 2 selects the active phase table. | `03:CF68`, `03:CF95` |
| Barrier DP, $0D18 plus $40 times slot | +$02 | 1 | Byte offsets 0, 2 and 4 select intact, four-column demolition and the timed effect bands. | `03:CF97`, `03:CF9C`, `03:CFFE`, `03:D083` |
| Barrier DP, $0D18 plus $40 times slot | +$05 | 2 | Integer X in pixels. Starts at the event point 512 and becomes 288 before phase 4. | `80:D213`, `03:D074`, `08:E137` |
| Barrier DP, $0D18 plus $40 times slot | +$08 | 2 | Integer Y in pixels. Starts at 1696 and becomes 1568 before phase 4. | `80:D217`, `03:D079`, `08:E14E` |
| Barrier DP, $0D18 plus $40 times slot | +$0A | 1 | Type 3 ID $42. The dispatcher doubles this byte for its local word lookup. The handler does not branch on subtype +$0B. | `80:D221` |
| Barrier DP, $0D18 plus $40 times slot | +$0E | 1 | The normal dispatcher clears bit 7. A zero value prevents the shot scan for that update. | `80:D21F`, `08:D7A8` |
| Barrier DP, $0D18 plus $40 times slot | +$11 | 1 | Display attribute. Refresh from the saved mask before contact. Positive shot results clear bits 1 through 3. | `03:CF75`, `03:CFB3`, `03:CFEA` |
| Barrier DP, $0D18 plus $40 times slot | +$20 | 2 | Contact descriptor at $06D545 with signed offsets zero and radii 33 and 32 pixels. The low and high bytes are written separately. | `03:CF87`, `03:CF8B` |
| Barrier DP, $0D18 plus $40 times slot | +$22 | 4 | Two snapshot words for previous integer X and Y. The contact carry helper uses these to compute the actor displacement. | `80:D215`, `80:D219`, `03:CFC3` |
| Barrier DP, $0D18 plus $40 times slot | +$26 | 1 | Contact value initialized to one. This alone does not establish damage to the player. | `03:CF83` |
| Barrier DP, $0D18 plus $40 times slot | +$27 | 1 | Low seven bits hold HP. Starts at 32, hit feedback sets bit 7 and the next shot scan masks it off. | `03:CF7B`, `08:D79C`, `08:D7A0`, `08:DB09`, `08:DB28`, `08:DB36` |
| Barrier DP, $0D18 plus $40 times slot | +$28 | 1 | Weapon response row $15. The code doubles it to read an offset from data bank $06. | `03:CF7F`, `08:DAB2` |
| Barrier DP, $0D18 plus $40 times slot | +$2C | 1 | Solid result byte initialized to $80 each intact update. Any low-seven-bit result selects player carry over vehicle rollback. | `03:CFB7`, `03:CFBD` |
| Barrier DP, $0D18 plus $40 times slot | +$33 | 1 | Latched attribute bits restored by TSB on every in-range intact visit. | `03:CF77`, `03:CFB1` |
| Barrier DP, $0D18 plus $40 times slot | +$34 | 1 | Phase countdown. Initially 1, reloaded with 4 for each column, then reused for the 240-update effect lifetime. | `03:CFFA`, `03:D004`, `03:D00B`, `03:D07F`, `03:D0C5` |
| Barrier DP, $0D18 plus $40 times slot | +$35 | 1 | Descending column 3 through 0. Underflow to $FF ends demolition. Used for both effect X and patch-pair order. | `03:CFF6`, `03:D013`, `03:D049`, `03:D058` |
| Barrier DP, $0D18 plus $40 times slot | +$36 | 1 | Descending row 3 through 0, reinitialized every column. Underflow exits the inner loop. | `03:D00F`, `03:D023`, `03:D03F` |
| Vehicle record at $0CC8 | +$05 | 2 | Current vehicle X word, replaced by the previous X on overlap when no low player-result bit was set. | `03:CFD9` |
| Vehicle record at $0CC8 | +$22 | 2 | Previous integer vehicle X at $0CEA, copied without fractional or vertical correction. | `03:CFD6` |
| WRAM | $1E6E | 2 | Requested minimum scroll X in pixels, set to 256. | `03:D062` |
| WRAM | $1E70 | 2 | Requested maximum scroll X in pixels, set to 512. | `03:D068` |
| WRAM | $1E7E | 2 | Requested maximum scroll Y in pixels, set to 1792. | `03:D06E` |
| WRAM | $09CC | 1 | Low logic-counter byte. Bit mask 1 gates the first effect band and 3 gates the second, independently of +$34. | `08:E10E`, `08:E123` |
| Effect scratch | $0000 | 10 | Five little-endian words for X offset, Y offset, X mask, Y mask and counter mask. Each helper destructively converts the offsets to absolute positions and reuses the X mask for effect arguments. | `03:D088`, `03:D08B`, `03:D091`, `03:D097`, `03:D09D`, `08:E141`, `08:E158`, `08:E15E` |
| ROM data bank $06 | $F3CE | 2 | Relative row offset $0311 from $F3A4. Adding the shot ID addresses the response byte beginning at $06F6B5. | `08:DAB9`, `08:DABD` |
| ROM data bank $06 | $F6B5 | 38 | The next row offset is $0337. Within this 38-byte interval the direct entries by hexadecimal shot ID are 04 = 16 damage, 19 = 1, 1A = 2, 23 = 1, 24 = 7 and 25 = 127. The remaining entries are $80. The lookup has no per-row bounds check. | `08:DAD4`, `08:DB02` |
| ROM data bank $04 | $DE34 | 2 | Stage $08 directory word $00C2 relative to $DE24. The next stage word is $00D6, leaving ten two-byte entries in this interval. This actor uses selectors 0 through 8. | `2A:A82F`, `2A:A833` |
| Stage-edit scratch, DP zero | +$20 | 2 | Record address in bank $04. The nine selected records have a one-byte header, one seven-byte command and a terminator at offset 8. | `2A:A836`, `2A:A847`, `2A:A873`, `2A:A8A8` |
| Stage-edit scratch, DP zero | +$24 | 2 | Record address plus the relative source displacement at record offset 6. Used for the WRAM cell write. | `2A:A8AA`, `2A:A8C2` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FC12` | `A4 FD` | `80` | `80:FDA4` | `80:D225` | Bank 80 table $FB8E plus twice the type 3 ID $42. |
| `80:FDA5` | `68 CF 03` | encoded | `03:CF68` | `80:FDA4` | Long call in the assigned ID $42 bridge. |
| `03:CF6D` | `71 CF` | `03` | `03:CF71` | `03:CF6A` | Bank 03 local table $CF6D, even byte offset 0 to initialize. |
| `03:CF6F` | `9C CF` | `03` | `03:CF9C` | `03:CF6A` | Bank 03 local table $CF6D, even byte offset 2 to dispatch active phase. |
| `03:CFA1` | `A7 CF` | `03` | `03:CFA7` | `03:CF9E` | Bank 03 local table $CFA1, even byte offset 0 to check contact. |
| `03:CFA3` | `04 D0` | `03` | `03:D004` | `03:CF9E` | Bank 03 local table $CFA1, even byte offset 2 to demolish columns. |
| `03:CFA5` | `86 D0` | `03` | `03:D086` | `03:CF9E` | Bank 03 local table $CFA1, even byte offset 4 to emit final effects. |
| `03:CF72` | `22 DA 00` | encoded | `00:DA22` | `03:CF71` | Initialize the actor. |
| `03:CF90` | `90 C6 08` | encoded | `08:C690` | `03:CF8F` | Set script zero. |
| `03:CFA8` | `13 D8 00` | encoded | `00:D813` | `03:CFA7` | Residency test. |
| `03:CFAE` | `4B DB 00` | encoded | `00:DB4B` | `03:CFAD` | Out-of-range unlink and release. |
| `03:CFBA` | `7F CC 08` | encoded | `08:CC7F` | `03:CFB9` | Player solid-body correction. |
| `03:CFC4` | `2E CD 08` | encoded | `08:CD2E` | `03:CFC3` | Player displacement. |
| `03:CFCF` | `65 D8 08` | encoded | `08:D865` | `03:CFCE` | Vehicle overlap with X = $0CC8. |
| `03:CFE1` | `9A D7 08` | encoded | `08:D79A` | `03:CFE0` | Shot receiver. |
| `03:CFF1` | `00 A8 2A` | encoded | `2A:A800` | `03:CFF0` | Initial stage edit. |
| `03:D001` | `34 D8 00` | encoded | `00:D834` | `03:D000` | Intact display tail. |
| `03:D03C` | `BE E0 08` | encoded | `08:E0BE` | `03:D03B` | Fixed-column effect. |
| `03:D04F` | `00 A8 2A` | encoded | `2A:A800` | `03:D04E` | Odd stage selector. |
| `03:D055` | `00 A8 2A` | encoded | `2A:A800` | `03:D054` | Even stage selector. |
| `03:D0A1` | `0B E1 08` | encoded | `08:E10B` | `03:D0A0` | First effect band. |
| `03:D0C0` | `0B E1 08` | encoded | `08:E10B` | `03:D0BF` | Second effect band. |
| `03:D0CB` | `5C DB 00` | encoded | `00:DB5C` | `03:D0CA` | Final slot release. |
| `08:E162` | `BE E0 08` | encoded | `08:E0BE` | `08:E161` | Allocate an effect at the gated coordinates. |
| `08:E0C4` | `97 DA 00` | encoded | `00:DA97` | `08:E0C3` | First-free effect pool. |
| `08:DB79` | `7D DB` | `08` | `08:DB7D` | `08:DADF` | Bank 08 response table, index zero after masking bit 7 of $80. |
| `04:DEE6` | `92 E8` | `04` | `04:E892` | `2A:A833` | Bank 04 stage 8 selector 0 addresses a single edit at (552,1736). |
| `04:DEE8` | `9B E8` | `04` | `04:E89B` | `2A:A833` | Bank 04 stage 8 selector 1 addresses a single edit at (488,1736). |
| `04:DEEA` | `A4 E8` | `04` | `04:E8A4` | `2A:A833` | Bank 04 stage 8 selector 2 addresses a single edit at (488,1656). |
| `04:DEEC` | `AD E8` | `04` | `04:E8AD` | `2A:A833` | Bank 04 stage 8 selector 3 addresses a single edit at (504,1736). |
| `04:DEEE` | `B6 E8` | `04` | `04:E8B6` | `2A:A833` | Bank 04 stage 8 selector 4 addresses a single edit at (504,1656). |
| `04:DEF0` | `BF E8` | `04` | `04:E8BF` | `2A:A833` | Bank 04 stage 8 selector 5 addresses a single edit at (520,1736). |
| `04:DEF2` | `C8 E8` | `04` | `04:E8C8` | `2A:A833` | Bank 04 stage 8 selector 6 addresses a single edit at (520,1656). |
| `04:DEF4` | `D1 E8` | `04` | `04:E8D1` | `2A:A833` | Bank 04 stage 8 selector 7 addresses a single edit at (536,1736). |
| `04:DEF6` | `DA E8` | `04` | `04:E8DA` | `2A:A833` | Bank 04 stage 8 selector 8 addresses a single edit at (536,1656). |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D1C1

Ordinary enemy scan in the bank 80 mirror.

```asm
; Source    M   X   Instruction       Interpretation
80:D1C1   8   8   REP #$20
80:D1C3  16   8   LDA #$0D18        ; First of fifteen actor slots at $0D18.
80:D1C6  16   8   TCD               ; Set direct page to the current actor.
80:D1C7  16   8   SEP #$30          ; Force byte A and byte indexes before each visit.
80:D1C9   8   8   LDA $00
80:D1CB   8   8   BEQ $80:D1D0      ; Only nonzero status reaches the normal handler.
80:D1CD   8   8   JSR $D211         ; Call the snapshot and ID dispatcher.
80:D1D0   8   8   LDA $1F27
80:D1D3   8   8   BNE $80:D1FE      ; A hold can transfer remaining slots to the restricted scan.
80:D1D5   8   8   REP #$21
80:D1D7  16   8   TDC
80:D1D8  16   8   ADC #$0040        ; Advance DP by $40 bytes.
80:D1DB  16   8   CMP #$10D8
80:D1DE  16   8   BCC $80:D1C6      ; Stop before $10D8.
80:D1E0  16   8   SEP #$30
80:D1E2   8   8   RTS
```

### 80:D211

Snapshot and word-table dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D211   8   8   REP #$20
80:D213  16   8   LDA $05
80:D215  16   8   STA $22           ; Save integer X at +$22 before this action.
80:D217  16   8   LDA $08
80:D219  16   8   STA $24           ; Save integer Y at +$24.
80:D21B  16   8   SEP #$20
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E           ; Clear bit 7 of the display status while preserving its other bits.
80:D221   8   8   LDA $0A
80:D223   8   8   ASL A             ; Double ID $42 for byte index $84.
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; Read the local word at $80FC12 from table $FB8E.
```

### 80:FDA4

ID $42 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FDA4   8   8   JSL $03CF68       ; Call $03CF68 with actor DP and byte A, X and Y.
80:FDA8   8   8   RTS               ; Return to the local scan after the long return.
```

### 03:CF68

Outer state dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:CF68   8   8   LDX $01           ; Read +$01 as a byte offset, already even.
03:CF6A   8   8   JMP ($CF6D,X)     ; Two bank 03 words select initialization or active dispatch. There is no local bounds check.
```

### 03:CF71

Initialize a stationary solid actor.

```asm
; Source    M   X   Instruction       Interpretation
03:CF71   8   8   JSL $00DA22       ; The common routine selects mode 2, clears motion and returns with A8 and the incoming byte indexes.
03:CF75   8   8   LDA $11
03:CF77   8   8   STA $33           ; Retain the original attribute bits for later refresh.
03:CF79   8   8   LDA #$20
03:CF7B   8   8   STA $27           ; Initialize health to 32.
03:CF7D   8   8   LDA #$15
03:CF7F   8   8   STA $28           ; Select weapon response row $15.
03:CF81   8   8   LDA #$01
03:CF83   8   8   STA $26           ; Store 1 in the contact value field. The active path uses a solid-player service.
03:CF85   8   8   LDA #$45
03:CF87   8   8   STA $20           ; Write the low byte of the contact descriptor.
03:CF89   8   8   LDA #$D5
03:CF8B   8   8   STA $21           ; The high byte completes $D545. In data bank $06 this describes center (0,0) and radii (33,32).
03:CF8D   8   8   LDA #$00
03:CF8F   8   8   JSL $08C690       ; Set script zero. The setter restores bank and status at $08C6D8 and $08C6D9.
03:CF93   8   8   LDA #$02
03:CF95   8   8   STA $01           ; Select active mode 2.
03:CF97   8   8   STZ $02           ; Start at the intact phase.
03:CF99   8   8   STZ $03           ; Clear the subordinate state byte.
03:CF9B   8   8   RTL
```

### 03:CF9C

Active phase table.

```asm
; Source    M   X   Instruction       Interpretation
03:CF9C   8   8   LDX $02
03:CF9E   8   8   JMP ($CFA1,X)     ; Use +$02 directly as an even byte offset into three bank 03 words.
```

### 03:CFA7

Only the intact phase tests residency.

```asm
; Source    M   X   Instruction       Interpretation
03:CFA7   8   8   JSL $00D813       ; $00D813 returns carry clear inside scroll-relative X [-64,320) and Y [-64,288).
03:CFAB   8   8   BCC $03:CFB1      ; Keep the actor inside this rectangle.
03:CFAD   8   8   JML $00DB4B       ; Otherwise $00DB4B clears a nonzero linked event status via +$0C before clearing the slot. The final demolition exit skips that linked clear.
```

### 03:CFB1

Solid player contact precedes shot processing.

```asm
; Source    M   X   Instruction       Interpretation
03:CFB1   8   8   LDA $33
03:CFB3   8   8   TSB $11           ; Refresh the saved bits in +$11.
03:CFB5   8   8   LDA #$80
03:CFB7   8   8   STA $2C           ; Seed +$2C with bit 7 only. This suppresses the optional underside damage branch in the solid helper.
03:CFB9   8   8   JSL $08CC7F       ; The player service saves and restores status. Its shallow top path sets bit 0 of +$2C.
03:CFBD   8   8   LDA $2C
03:CFBF   8   8   AND #$7F
03:CFC1   8   8   BEQ $03:CFC9      ; With no low result bit, probe the separate vehicle instead.
03:CFC3   8   8   JSL $08CD2E       ; Carry the player by the integer deltas +$05 minus +$22 and +$08 minus +$24. Ordinary stationary updates have zero delta.
03:CFC7   8   8   BRA $03:CFE0      ; Skip vehicle rollback after a positive top-contact result.
```

### 03:CFC9

Vehicle overlap fallback.

```asm
; Source    M   X   Instruction       Interpretation
03:CFC9   8   8   REP #$10          ; Use a word X for the vehicle address.
03:CFCB   8  16   LDX #$0CC8
03:CFCE   8  16   JSL $08D865       ; Test the current actor against $0CC8. The overlap service returns carry with byte A and word indexes.
03:CFD2   8  16   BCC $03:CFDE      ; No overlap skips correction.
03:CFD4   8  16   REP #$20
03:CFD6  16  16   LDA $0CEA         ; Read vehicle +$22, the previous integer X.
03:CFD9  16  16   STA $0CCD         ; Restore only vehicle +$05. No vehicle Y or fractional byte is written.
03:CFDC  16  16   SEP #$20
```

### 03:CFDE

Restore byte indexes on the vehicle path.

```asm
; Source    M   X   Instruction       Interpretation
03:CFDE   8  16   SEP #$10          ; Both overlap outcomes rejoin the player path at $03CFE0 with A8 and X8.
```

### 03:CFE0

Classify the shot result.

```asm
; Source    M   X   Instruction       Interpretation
03:CFE0   8   8   JSL $08D79A       ; $08D79A scans eligible player shots. Its no-hit and hit exits return byte A and indexes.
03:CFE4   8   8   BEQ $03:D000      ; Zero goes directly to the display tail. This includes the reflected response.
03:CFE6   8   8   BMI $03:CFEE      ; Negative response selects demolition.
03:CFE8   8   8   LDA #$0E
03:CFEA   8   8   TRB $11           ; A positive result clears attribute bits 1 through 3.
03:CFEC   8   8   BRA $03:D000      ; Retain the intact phase after a nonlethal hit.
```

### 03:CFEE

Lethal transition and last intact display.

```asm
; Source    M   X   Instruction       Interpretation
03:CFEE   8   8   LDA #$00
03:CFF0   8   8   JSL $2AA800       ; Request stage selector 0 immediately. This single-cell edit is at (552,1736).
03:CFF4   8   8   LDA #$03
03:CFF6   8   8   STA $35           ; Begin with column index 3.
03:CFF8   8   8   LDA #$01
03:CFFA   8   8   STA $34           ; Set delay 1 so the next active visit emits the first column.
03:CFFC   8   8   LDA #$02
03:CFFE   8   8   STA $02           ; Switch to phase 2. Neither later phase checks player contact or shots.
03:D000   8   8   JML $00D834       ; Tail-call display service $00D834 on all in-range intact paths, including the trigger update.
```

### 03:D004

Demolition countdown.

```asm
; Source    M   X   Instruction       Interpretation
03:D004   8   8   DEC $34           ; Predecrement the byte delay.
03:D006   8   8   BEQ $03:D009      ; Only zero enters the column loop. Delay 1 followed by reloads of 4 produces visits 1, 5, 9 and 13.
03:D008   8   8   RTL
```

### 03:D009

Emit one four-row column and apply its two patch selectors.

```asm
; Source    M   X   Instruction       Interpretation
03:D009   8   8   LDA #$04
03:D00B   8   8   STA $34           ; Reload the delay to four updates.
03:D00D   8   8   LDA #$03
03:D00F   8   8   STA $36           ; Begin row index at 3 for every column.
03:D011   8   8   REP #$20
03:D013  16   8   LDA $35
03:D015  16   8   AND #$00FF        ; Mask out the adjacent row byte before multiplying the column by 16.
03:D018  16   8   ASL A
03:D019  16   8   ASL A
03:D01A  16   8   ASL A
03:D01B  16   8   ASL A
03:D01C  16   8   CLC
03:D01D  16   8   ADC #$01E8
03:D020  16   8   STA $0000         ; Set effect X = 488 + 16 times the column. This is absolute, independent of the spawn X.
03:D023  16   8   LDA $36
03:D025  16   8   AND #$00FF        ; Mask to a single row index.
03:D028  16   8   ASL A
03:D029  16   8   ASL A
03:D02A  16   8   ASL A
03:D02B  16   8   ASL A
03:D02C  16   8   CLC
03:D02D  16   8   ADC #$0690
03:D030  16   8   STA $0002         ; Set effect Y = 1680 + 16 times the row, descending from 1728 to 1680.
03:D033  16   8   LDA #$0508
03:D036  16   8   STA $0004         ; Supply packed effect arguments $0508.
03:D039  16   8   SEP #$20
03:D03B   8   8   JSL $08E0BE       ; Attempt one effect. PHP and PLP preserve byte caller widths even if no effect slot is free.
03:D03F   8   8   DEC $36
03:D041   8   8   BPL $03:D011      ; Positive or zero repeats for rows 2, 1 and 0. Underflow ends this column.
03:D043   8   8   LDA #$23
03:D045   8   8   JSL $00851E       ; Submit one CPU-side command for this column. The service preserves incoming widths.
03:D049   8   8   LDA $35
03:D04B   8   8   ASL A
03:D04C   8   8   INC A             ; Compute the odd selector 2 times column plus 1.
03:D04D   8   8   PHA               ; Save the byte because the patch routine may change A.
03:D04E   8   8   JSL $2AA800       ; First patch uses the lower point at Y 1736.
03:D052   8   8   PLA               ; Restore the odd selector and increment once.
03:D053   8   8   INC A
03:D054   8   8   JSL $2AA800       ; Second patch uses Y 1656 at the same X. Selector pairs are 7/8, 5/6, 3/4 and 1/2.
03:D058   8   8   DEC $35           ; Decrement the column after both patches.
03:D05A   8   8   BMI $03:D05D      ; Only underflow from zero takes the camera handoff, on this same visit.
03:D05C   8   8   RTL
```

### 03:D05D

Request camera limits and relocate the effect origin.

```asm
; Source    M   X   Instruction       Interpretation
03:D05D   8   8   REP #$20
03:D05F  16   8   LDA #$0100
03:D062  16   8   STA $1E6E         ; Request minimum scroll X = 256.
03:D065  16   8   LDA #$0200
03:D068  16   8   STA $1E70         ; Request maximum scroll X = 512.
03:D06B  16   8   LDA #$0700
03:D06E  16   8   STA $1E7E         ; Request maximum scroll Y = 1792. The minimum Y is untouched.
03:D071  16   8   LDA #$0120
03:D074  16   8   STA $05           ; Move this actor integer X to 288.
03:D076  16   8   LDA #$0620
03:D079  16   8   STA $08           ; Move integer Y to 1568. The next phase samples these coordinates.
03:D07B  16   8   SEP #$20
03:D07D   8   8   LDA #$F0
03:D07F   8   8   STA $34           ; Load a new countdown of 240 visits.
03:D081   8   8   LDA #$04
03:D083   8   8   STA $02           ; Phase 4 begins on the following visit.
03:D085   8   8   RTL
```

### 03:D086

Two independently gated effect bands per visit.

```asm
; Source    M   X   Instruction       Interpretation
03:D086   8   8   REP #$20
03:D088  16   8   STZ $0000         ; First band has X and Y offsets zero.
03:D08B  16   8   STZ $0002
03:D08E  16   8   LDA #$007F
03:D091  16   8   STA $0004         ; Mask random X by 127 for positions 288 through 415.
03:D094  16   8   LDA #$00FF
03:D097  16   8   STA $0006         ; Mask Y by 255 for positions 1568 through 1823.
03:D09A  16   8   LDA #$0001
03:D09D  16   8   STA $0008         ; Counter mask 1 admits even logic counts.
03:D0A0  16   8   JSL $08E10B       ; Enter with A16 X8. $08E165 restores this status, allowing the following word immediates.
03:D0A4  16   8   LDA #$0080
03:D0A7  16   8   STA $0000         ; Second band starts 128 pixels to the right.
03:D0AA  16   8   STZ $0002         ; Zero the second Y offset.
03:D0AD  16   8   LDA #$003F
03:D0B0  16   8   STA $0004         ; Mask X by 63 for positions 416 through 479.
03:D0B3  16   8   LDA #$00FF
03:D0B6  16   8   STA $0006         ; Use the same 256-pixel Y range.
03:D0B9  16   8   LDA #$0003
03:D0BC  16   8   STA $0008         ; Counter mask 3 admits counts divisible by four.
03:D0BF  16   8   JSL $08E10B       ; Call again before decrementing the lifetime. Both calls may attempt effects on the same visit.
03:D0C3  16   8   SEP #$20
03:D0C5   8   8   DEC $34           ; Decrement once regardless of either gate or pool failure.
03:D0C7   8   8   BEQ $03:D0CA      ; Visit 240 still attempts both bands before retirement.
03:D0C9   8   8   RTL
```

### 03:D0CA

Final retirement.

```asm
; Source    M   X   Instruction       Interpretation
03:D0CA   8   8   JML $00DB5C       ; $00DB5C clears the current record header and display word. It does not follow the event link or restore the camera limits.
```

### 08:D79A

Shot gating for the intact actor.

```asm
; Source    M   X   Instruction       Interpretation
08:D79A   8   8   REP #$50          ; Use word indexes with byte A.
08:D79C   8  16   LDA $27
08:D79E   8  16   AND #$7F
08:D7A0   8  16   STA $27           ; Strip bit 7 from HP before checking for a live receiver.
08:D7A2   8  16   BEQ $08:D7D0
08:D7A4   8  16   LDA $30
08:D7A6   8  16   BNE $08:D7D0      ; A nonzero reaction gate prevents admission.
08:D7A8   8  16   LDA $0E
08:D7AA   8  16   BEQ $08:D7D0      ; No shot processing when +$0E is zero. The normal scan has already cleared its high bit.
08:D7AC   8  16   LDX #$10D8        ; First player shot slot at $10D8.
08:D7AF   8  16   SEP #$20
08:D7B1   8  16   LDA $0000,X
08:D7B4   8  16   BEQ $08:D7C4      ; Skip empty shots.
08:D7B6   8  16   LDA $0030,X
08:D7B9   8  16   BNE $08:D7C4      ; Skip disabled shots.
08:D7BB   8  16   JSL $08D865       ; Test the shot descriptor against the solid body.
08:D7BF   8  16   BCC $08:D7C4      ; Continue on no overlap.
08:D7C1   8  16   JMP $DA9B         ; An overlapping shot transfers directly to the response table.
```

### 08:D7C4

Next shot or zero response.

```asm
; Source    M   X   Instruction       Interpretation
08:D7C4   8  16   REP #$21
08:D7C6  16  16   TXA
08:D7C7  16  16   ADC #$0040        ; Step $40 bytes.
08:D7CA  16  16   TAX
08:D7CB  16  16   CMP #$1318
08:D7CE  16  16   BCC $08:D7AF      ; Nine slots below $1318.
08:D7D0  16  16   SEP #$30          ; All no-hit paths force byte A and indexes.
08:D7D2   8   8   LDA #$00          ; Return result zero.
08:D7D4   8   8   RTL
```

### 08:DA9B

Resolve weapon row $15 and high-bit outcomes.

```asm
; Source    M   X   Instruction       Interpretation
08:DA9B   8  16   REP #$20
08:DA9D  16  16   STX $1F30         ; Retain the overlapping shot address.
08:DAA0  16  16   LDA $000A,X
08:DAA3  16  16   AND #$00FF
08:DAA6  16  16   STA $0000         ; Save the zero-extended shot ID.
08:DAA9  16  16   CMP #$0007
08:DAAC  16  16   BNE $08:DAB2      ; Only shot ID 7 takes the owner-link write.
08:DAAE  16  16   TDC
08:DAAF  16  16   STA $0038,X       ; Save the actor address in shot +$38.
08:DAB2  16  16   LDA $28           ; Read response row +$28 and mask out the adjacent byte.
08:DAB4  16  16   AND #$00FF
08:DAB7  16  16   ASL A
08:DAB8  16  16   TAY
08:DAB9  16  16   LDA $F3A4,Y       ; With DBR $06 and row $15, $06F3CE supplies relative offset $0311.
08:DABC  16  16   CLC
08:DABD  16  16   ADC $0000         ; Add the shot ID to the relative offset.
08:DAC0  16  16   TAY
08:DAC1  16  16   SEP #$20
08:DAC3   8  16   STZ $0005
08:DAC6   8  16   LDA $0000
08:DAC9   8  16   STA $1F2F         ; Save the current shot ID separately.
08:DACC   8  16   LDA #$01
08:DACE   8  16   STA $0004         ; Default result byte to 1.
08:DAD1   8  16   LDA #$00
08:DAD3   8  16   XBA
08:DAD4   8  16   LDA $F3A4,Y       ; Effective table base for this row is $06F6B5. Neighboring row offsets differ by 38 bytes.
08:DAD7   8  16   BPL $08:DAE7      ; Bit 7 clear continues to the direct damage path.
08:DAD9   8  16   STX $0000         ; Keep the shot pointer while selecting a special response.
08:DADC   8  16   AND #$7F          ; The high-bit entries within the observed row are all $80, selecting local offset zero.
08:DADE   8  16   TAX
08:DADF   8  16   JSR ($DB79,X)     ; Word $DB79 dispatches this special response to $08DB7D.
08:DAE2   8  16   LDX $0000
08:DAE5   8  16   BRA $08:DB38      ; Skip direct HP subtraction and join result handling.
```

### 08:DAE7

Direct damage and nonlethal outcome.

```asm
; Source    M   X   Instruction       Interpretation
08:DAE7   8  16   BNE $08:DAEC      ; A nonzero table value retains the default positive result.
08:DAE9   8  16   STZ $0004         ; A zero value would suppress feedback. No zero occurs in the 38-byte row reviewed.
08:DAEC   8  16   LDA $1F2F
08:DAEF   8  16   CMP #$19
08:DAF1   8  16   BEQ $08:DAF7      ; Shot $19 takes the extra command path.
08:DAF3   8  16   CMP #$1A
08:DAF5   8  16   BNE $08:DAFD      ; Shot $1A shares that path. Other IDs skip to subtraction.
08:DAF7   8  16   LDA #$34
08:DAF9   8  16   JSL $00851E       ; The command helper preserves the word shot index.
08:DAFD   8  16   LDA $27
08:DAFF   8  16   AND #$7F
08:DB01   8  16   SEC
08:DB02   8  16   SBC $F3A4,Y       ; Subtract the same table byte from low-seven-bit HP.
08:DB05   8  16   BMI $08:DB28      ; A negative result takes the lethal path.
08:DB07   8  16   BEQ $08:DB28      ; Exactly zero also takes it.
08:DB09   8  16   STA $27           ; Otherwise retain the reduced HP.
08:DB0B   8  16   LDA #$20
08:DB0D   8  16   JSL $00851E       ; Issue the nonlethal feedback command.
08:DB11   8  16   LDA #$08
08:DB13   8  16   STA $0001,X       ; Set the shot mode to 8 and clear its next two states.
08:DB16   8  16   STZ $0002,X
08:DB19   8  16   STZ $0003,X
08:DB1C   8  16   LDA $000A,X
08:DB1F   8  16   CMP #$0F
08:DB21   8  16   BEQ $08:DB34      ; Shot $0F skips the response-gate increment.
08:DB23   8  16   INC $0030,X       ; Otherwise increment the shot response gate.
08:DB26   8  16   BRA $08:DB34      ; Join the common hit path.
```

### 08:DB28

Lethal return value.

```asm
; Source    M   X   Instruction       Interpretation
08:DB28   8  16   STZ $27           ; Clear low HP.
08:DB2A   8  16   LDA #$FF
08:DB2C   8  16   STA $0004         ; Write $FF to the result byte later returned to the barrier.
08:DB2F   8  16   LDA #$06
08:DB31   8  16   STA $0001,X       ; Select shot mode 6.
08:DB34   8  16   LDA #$80
08:DB36   8  16   TSB $27           ; Mark HP bit 7 for both direct damage outcomes.
```

### 08:DB54

Deliver the result to the caller.

```asm
; Source    M   X   Instruction       Interpretation
08:DB54   8  16   LDA $0004
08:DB57   8  16   PHA               ; Preserve the result on the stack while computing contact feedback.
08:DB58   8  16   LDA $0005
08:DB5B   8  16   PHA               ; Save the auxiliary response byte separately.
08:DB5C   8  16   PHX
08:DB5D   8  16   JSL $08E191       ; Compute feedback offsets for the shot.
08:DB61   8  16   PLX
08:DB62   8  16   REP #$20
08:DB64  16  16   LDA $0000
08:DB67  16  16   STA $0033,X       ; Copy the first word back to the shot.
08:DB6A  16  16   LDA $0002
08:DB6D  16  16   STA $0035,X       ; Copy the second word.
08:DB70  16  16   SEP #$30          ; Restore byte widths explicitly.
08:DB72   8   8   PLA
08:DB73   8   8   BEQ $08:DB77      ; A zero auxiliary byte skips setting overflow.
08:DB75   8   8   SEP #$40
08:DB77   8   8   PLA               ; The final PLA returns the result in A and sets Z and N for $03CFE4 and $03CFE6.
08:DB78   8   8   RTL
```

### 08:DB7D

Row entry $80 changes the shot instead of damaging the actor.

```asm
; Source    M   X   Instruction       Interpretation
08:DB7D   8  16   LDX $0000         ; Recover the saved shot address.
08:DB80   8  16   LDA #$04
08:DB82   8  16   STA $0001,X       ; Select reflected shot mode 4.
08:DB85   8  16   STZ $0002,X       ; Clear shot substate.
08:DB88   8  16   LDA $000A,X
08:DB8B   8  16   CMP #$04
08:DB8D   8  16   BEQ $08:DB96      ; ID 4 would skip the gate increment. Its row $15 entry actually takes direct damage.
08:DB8F   8  16   CMP #$0F
08:DB91   8  16   BEQ $08:DB96      ; ID $0F also skips that increment.
08:DB93   8  16   INC $0030,X       ; Increment the other shots response gate.
08:DB96   8  16   STZ $0004         ; Return a zero combat result.
08:DB99   8  16   INC $0005         ; Increment the auxiliary byte.
08:DB9C   8  16   LDA #$2A
08:DB9E   8  16   JSL $00851E       ; Request feedback then return to the shared path.
08:DBA2   8  16   RTS
```

### 2A:A800

Stage-edit call with zero coordinate offsets.

```asm
; Source    M   X   Instruction       Interpretation
2A:A800   8   8   PHP               ; Save caller flags before forcing byte widths.
2A:A801   8   8   SEP #$30
2A:A803   8   8   STZ $002C         ; Clear both word offsets in absolute scratch $002C through $002F.
2A:A806   8   8   STZ $002D
2A:A809   8   8   STZ $002E
2A:A80C   8   8   STZ $002F
2A:A80F   8   8   BRA $2A:A814      ; Skip the alternate entry that keeps caller offsets.
```

### 2A:A814

Decode this stage and selector in bank 04.

```asm
; Source    M   X   Instruction       Interpretation
2A:A814   8   8   XBA               ; XBA, zero and XBA clear the hidden accumulator high byte.
2A:A815   8   8   LDA #$00
2A:A817   8   8   XBA
2A:A818   8   8   ASL A             ; Double the selector for the second word table.
2A:A819   8   8   TAY
2A:A81A   8   8   PHD
2A:A81B   8   8   PHB
2A:A81C   8   8   LDA #$04
2A:A81E   8   8   PHA
2A:A81F   8   8   PLB               ; Load DBR $04 explicitly. The program remains in bank $2A.
2A:A820   8   8   PEA $0000
2A:A823   8   8   PLD               ; Use direct page zero for scratch.
2A:A824   8   8   REP #$31          ; Select word A and indexes and clear carry.
2A:A826  16  16   LDA $1FAD
2A:A829  16  16   AND #$00FF
2A:A82C  16  16   ASL A             ; Double the low byte of stage $1FAD.
2A:A82D  16  16   TAX
2A:A82E  16  16   TYA
2A:A82F  16  16   ADC $DE24,X       ; For stage 8 the word at $04DE34 is $00C2. Add twice the selector.
2A:A832  16  16   TAX
2A:A833  16  16   LDA $DE24,X       ; Read the bank 04 pointer at $04DEE6 plus twice the selector.
2A:A836  16  16   STA $20           ; Publish the local record pointer in scratch +$20.
2A:A838  16  16   LDX #$5000
2A:A83B  16  16   STX $1FDE         ; Initialize the default destination setting.
2A:A83E  16  16   LDX $09C5
2A:A841  16  16   STX $1FEA         ; Capture its associated word.
2A:A844  16  16   LDX #$0000
2A:A847  16  16   LDA ($20)         ; Load the first word. The nine reviewed records begin with $8201.
2A:A849  16  16   BNE $2A:A84E      ; Nonzero continues to layer selection.
2A:A84B  16  16   JMP $A8EB         ; Empty records would exit through the restore path.
```

### 2A:A84E

Layer bit for the reviewed records.

```asm
; Source    M   X   Instruction       Interpretation
2A:A84E  16  16   LSR A
2A:A84F  16  16   BCS $2A:A860      ; Bit zero is set, retaining the default path with X zero.
```

### 2A:A860

One-cell strip count.

```asm
; Source    M   X   Instruction       Interpretation
2A:A860  16  16   STX $28           ; Store the zero destination offset for these records.
2A:A862  16  16   LDY #$0001        ; Start strip decoding at record offset 1.
2A:A865  16  16   REP #$20
2A:A867  16  16   STZ $1FE2         ; Clear per-strip admission counters.
2A:A86A  16  16   STZ $1FE0
2A:A86D  16  16   LDX #$0020
2A:A870  16  16   STZ $1FE6         ; Initialize the coordinate index to zero.
2A:A873  16  16   LDA ($20),Y
2A:A875  16  16   AND #$007F        ; The command byte $82 becomes 2 under mask $7F.
2A:A878  16  16   BEQ $2A:A8EB      ; Zero ends the list. The byte at offset 8 terminates each of these nine records.
2A:A87A  16  16   LSR A
2A:A87B  16  16   BCC $2A:A886      ; Shifting 2 right yields count 1 and carry clear, selecting the default axis.
```

### 2A:A886

Resolve map coordinates and relative source.

```asm
; Source    M   X   Instruction       Interpretation
2A:A886  16  16   STX $08           ; Keep the strip increment selected by the command.
2A:A888  16  16   STA $0A           ; One cell in each of the nine referenced commands.
2A:A88A  16  16   LDA ($20),Y
2A:A88C  16  16   AND #$0081
2A:A88F  16  16   STA $1FE4         ; Retain command flags $80.
2A:A892  16  16   INY
2A:A893  16  16   LDA ($20),Y
2A:A895  16  16   CLC
2A:A896  16  16   ADC $2C
2A:A898  16  16   STA $00           ; Store X from record +2 after adding the cleared offset.
2A:A89A  16  16   INY
2A:A89B  16  16   INY
2A:A89C  16  16   LDA ($20),Y
2A:A89E  16  16   CLC
2A:A89F  16  16   ADC $2E
2A:A8A1  16  16   STA $02           ; Store Y from record +4 in the same way.
2A:A8A3  16  16   INY
2A:A8A4  16  16   INY
2A:A8A5  16  16   LDA ($20),Y
2A:A8A7  16  16   CLC
2A:A8A8  16  16   ADC $20           ; Add the word at record +6 to the record base, not to the command cursor.
2A:A8AA  16  16   STA $24           ; Keep the computed bank 04 source pointer at scratch +$24.
2A:A8AC  16  16   INY
2A:A8AD  16  16   INY
2A:A8AE  16  16   PHY
2A:A8AF  16  16   LDA $28
2A:A8B1  16  16   BNE $2A:A8B9      ; The retained zero layer offset takes the first lookup.
2A:A8B3  16  16   JSL $08CC28       ; Resolve the destination from the two coordinates.
2A:A8B7  16  16   BRA $2A:A8BD      ; Continue at the common cell store.
```

### 2A:A8BD

Write the cell before testing downstream admission.

```asm
; Source    M   X   Instruction       Interpretation
2A:A8BD  16  16   PLY
2A:A8BE  16  16   CLC
2A:A8BF  16  16   ADC $28           ; Add the selected layer offset.
2A:A8C1  16  16   TAX
2A:A8C2  16  16   LDA ($24)         ; Read the map word through the bank 04 relative pointer.
2A:A8C4  16  16   STA $7E2800,X     ; Update WRAM even if later display admission fails.
2A:A8C8  16  16   JSR $A8EF         ; Run the camera-dependent admission helper.
```

### 2A:A8EB

Restore stage-edit caller.

```asm
; Source    M   X   Instruction       Interpretation
2A:A8EB  16  16   PLB               ; Restore the prior data bank.
2A:A8EC  16  16   PLD               ; Recover actor DP.
2A:A8ED  16  16   PLP               ; Restore the original byte widths and flags.
```

### 2A:A8EE

Return to the barrier.

```asm
; Source    M   X   Instruction       Interpretation
2A:A8EE   8   8   RTL               ; The caller can pull the previously saved selector as a byte.
```

### 08:E10B

Effect counter gate and masked coordinates for both final bands.

```asm
; Source    M   X   Instruction       Interpretation
08:E10B  16   8   PHP               ; Save A16 and X8 from the barrier.
08:E10C  16   8   SEP #$30
08:E10E   8   8   LDA $09CC
08:E111   8   8   BIT #$0F
08:E113   8   8   BNE $08:E123      ; The low-nibble gate controls an extra command before testing the band mask.
08:E115   8   8   JSL $08CB42       ; Consume one random draw for that optional branch.
08:E119   8   8   AND #$01
08:E11B   8   8   TAX
08:E11C   8   8   LDA $B094,X
08:E11F   8   8   JSL $00851E       ; Submit the CPU-side command.
08:E123   8   8   LDA $09CC
08:E126   8   8   BIT $0008         ; Test logic counter $09CC against the caller mask at $0008.
08:E129   8   8   BNE $08:E165      ; A nonzero intersection skips the positional draws and allocation attempt.
08:E12B   8   8   REP #$20
08:E12D  16   8   JSL $08CB42       ; The random service restores its incoming word A status.
08:E131  16   8   AND $0004
08:E134  16   8   STA $0004         ; Keep a masked X offset.
08:E137  16   8   LDA $05
08:E139  16   8   CLC
08:E13A  16   8   ADC $0000
08:E13D  16   8   CLC
08:E13E  16   8   ADC $0004
08:E141  16   8   STA $0000         ; Compute actor X plus base offset plus masked draw.
08:E144  16   8   JSL $08CB42       ; Draw independently for Y.
08:E148  16   8   AND $0006
08:E14B  16   8   STA $0006         ; Mask the Y draw.
08:E14E  16   8   LDA $08
08:E150  16   8   CLC
08:E151  16   8   ADC $0002
08:E154  16   8   CLC
08:E155  16   8   ADC $0006
08:E158  16   8   STA $0002         ; Compute the absolute Y in scratch.
08:E15B  16   8   LDA #$0508
08:E15E  16   8   STA $0004         ; Overwrite the consumed X mask with effect arguments $0508.
08:E161  16   8   JSL $08E0BE       ; Call the same effect allocator used for the fixed columns.
08:E165  16   8   PLP               ; Restore A16 X8 for either of the two barrier calls.
```

### 08:E166

Effect band return.

```asm
; Source    M   X   Instruction       Interpretation
08:E166  16   8   RTL               ; Return with caller status restored.
```

### 08:E0BE

One effect request, shown with byte A for the fixed columns.

```asm
; Source    M   X   Instruction       Interpretation
08:E0BE   8   8   PHP               ; Preserve status. The band helper can also enter with word A.
08:E0BF   8   8   REP #$10
08:E0C1   8  16   SEP #$20
08:E0C3   8  16   JSL $00DA97       ; The first-free type 1 service returns X16 and byte A.
08:E0C7   8  16   BNE $08:E0EE      ; Failure restores caller status without initializing a child.
08:E0C9   8  16   INC $0000,X       ; Mark the allocated effect active.
08:E0CC   8  16   LDA #$02
08:E0CE   8  16   STA $000A,X       ; Set its ID to 2.
08:E0D1   8  16   LDA $0004
08:E0D4   8  16   STA $0016,X       ; Use packed low byte 8 for +$16.
08:E0D7   8  16   LDA $0005
08:E0DA   8  16   STA $000B,X       ; Use packed high byte 5 for +$0B.
08:E0DD   8  16   STZ $0018,X       ; Zero child +$18.
08:E0E0   8  16   REP #$20
08:E0E2  16  16   LDA $0000
08:E0E5  16  16   STA $0005,X       ; Copy integer X.
08:E0E8  16  16   LDA $0002
08:E0EB  16  16   STA $0008,X       ; Copy integer Y.
08:E0EE  16  16   PLP               ; Restore entry status on success or exhaustion.
```

### 08:E0EF

Effect request return.

```asm
; Source    M   X   Instruction       Interpretation
08:E0EF   8   8   RTL               ; The fixed-column caller resumes at byte width. No child pointer is kept by the barrier.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/08.xlevel`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `docs/parity/native-code/x2/x2-actor-rideroid-g.md`
- `docs/parity/native-code/x2/x2-service-08cc7f.md`
- `docs/parity/native-code/x2/x2-event-1b.md`
- `docs/parity/native-code/x2/x2-actor-chop-register.md`
- `docs/parity/native-code/x2/x2-service-00851e.md`
- `docs/bosses/review/wheel-gator/README.md`

## Open questions

- The stage package exports original_object with ID 66 and subid 0. The reviewed loader routes this through StageObjectEnabled and AddObjectEvent. That record alone does not prove a matching enabled controller, a specific identity or runtime parity.
- The camera admission frame, actual attack IDs available at this location, slot exhaustion and visible update timing are unmeasured. The effect requests depend on the logic counter and a shared pool. No actual spawn count or immediate camera snap is implied.
- Data-bank reads assume the usual bank $06 setup. The map helper explicitly selects bank $04 and restores it. Only the nine requested edit records and their control fields are interpreted. No map artwork, cue contents or unrelated selector semantics are included.

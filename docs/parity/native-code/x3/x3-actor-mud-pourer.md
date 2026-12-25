# X3 — Mud Pourer ownership and vehicle contact

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Type 3 ID $3F reaches $07:F989. Across the 15 stage streams the only seven placements are in stage 07, matching package indices 13, 14, 24, 31, 33, 36 and 39. The two first markers at (1680,1144) and (1664,1400) share a 32-pixel column. All six warning attempts select child phase 2 immediately. Each successful allocation replaces the same $7F:CD90 word. Existing drips consult the latest referenced slot for occupancy without checking ID. Puddles instead keep a private slot address and sample +$3B after draw submission. The controller can also displace the player after a successful vehicle overlap, even with damage zero. These paths give separate regression cases for shared ownership, early retirement and contact.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Body D | +$01 | 1 | Outer state, including delayed retirement at 4. | `07:F989`, `07:F9A9`, `07:F9F6`, `07:FAC8` |
| Body D | +$02 | 1 | Even phase byte for the active cycle. | `07:F9AB`, `07:F9F9`, `07:FA1A`, `07:FA27`, `07:FA54`, `07:FA78`, `07:FAA3` |
| Body D | +$05 | 2 | Integer X in pixels. | `07:F9C3`, `07:FB14`, `07:FB82`, `07:FAB7` |
| Body D | +$08 | 2 | Integer Y in pixels. Temporarily advanced by 32 for fragment construction. | `07:F9BD`, `07:FB76`, `07:FBB8`, `07:FBD6` |
| Body D | +$0B | 1 | Unsigned lifetime table index, 0 through 6 in the stage records. | `07:FAFA`, `07:FAFD` |
| Body D | +$0E | 1 | Draw status gates active processing and contact. | `07:F9F0`, `04:CB3A` |
| Body D | +$0F | 1 | Bit 7 indicates the animation transition. | `07:FA4E`, `07:FA99` |
| Body D | +$10 | 1 | Attribute snapshot copied to warning children. | `07:F9A5`, `07:FAE5` |
| Body D | +$1C | 2 | Vertical speed in signed 8.8 units, subtracted from Y. | `07:F9CA`, `07:FA65` |
| Body D | +$20 | 2 | Offset of a pair of five-byte collision records under DBR $06. | `07:F9CF`, `07:FA8B` |
| Body D | +$26 | 1 | Contact damage. Zero selects success on foot and still enters the alternate response. | `07:F9B7`, `04:CD6E`, `04:CE8F` |
| Body D | +$27 | 1 | HP, set to 16 after common setup. | `07:F9B5`, `04:CB33` |
| Body D | +$35 | 1 | Toggle set before every warning attempt. | `07:FA16`, `07:FA3A`, `07:FA40`, `07:FB09` |
| Body D | +$36 | 1 | Delay. Sign-tested after decrement for warnings and zero-tested during recovery. | `07:FA1D`, `07:FA32`, `07:FAA7`, `07:FAC4` |
| Body D | +$37 | 1 | Warnings remaining, later fragment delay. A start of 6 then reloads of 16 yield pair attempts at spread visits 7, 24 and 41 if spread lasts 42 visits. | `07:FA14`, `07:FA21`, `07:FA7C`, `07:FBA6`, `07:FBAC` |
| Body D | +$38 | 1 | Warning selector, alternating 5 and 6. | `07:FA44`, `07:FAED` |
| Body D | +$39 | 2 | Previous integer Y during descent, temporary Y backup during fragment emission. | `07:F9BF`, `07:FB79`, `07:FB8D`, `07:FBB2` |
| Body D | +$3B | 1 | Puddle retirement signal. Initialized to 0 and set to 2 on spread completion. | `07:F9B9`, `07:FA9F`, `02:F721` |
| Body D | +$3C | 2 | Original integer X. | `07:F9C5`, `07:FAB5` |
| Body D | +$3E | 2 | Original integer Y, final word of the 64-byte primary record. | `07:F9C1`, `07:FAB1` |
| Secondary slot D | +$02 | 1 | Warning phase forced to 2. | `07:FAF4`, `02:F699` |
| Secondary slot D | +$03 | 1 | Warning duration in effect updates. Nonzero decrements move. | `07:FB00`, `02:F6D9` |
| Secondary slot D | +$0B | 1 | Zero for a warning owner index or four as a puddle selector. | `07:FAEA`, `02:F684`, `07:FB58`, `02:F710` |
| Secondary slot D | +$19 | 1 | Warning animation request. | `07:FAEF`, `02:F66F` |
| Secondary slot D | +$1E | 1 | Warning vertical acceleration, $40 per visit. | `02:F67F`, `02:F6EC` |
| Secondary slot D | +$1E | 2 | Puddle owner address. These bytes have a different role on a warning. | `07:FB68`, `02:F71F` |
| Bank $06 | $C6CB | 10 | Tall pair. Both five-byte records have center (+1,0) and half extents (13,34). | `07:F9CF` |
| Bank $06 | $C6D5 | 10 | Spread pair. Both records have center (0,+26) and half extents (18,10). | `07:FA8B` |
| Bank $06 | $C6DF | 4 | Signed words +8 and -8. The same word offsets both axes. | `07:FB17`, `07:FB24` |
| Bank $06 | $C6E3 | 7 | Seven observed warning durations in index order, 36, 36, 36, 28, 56, 48 and 44. C# falls back to 36 for unknown placements. Native code uses an unchecked byte index. | `07:FAFD` |
| WRAM bank $7F | $CD90 | 2 | First word of the shared slot-address table. All warnings from this producer use index zero. | `07:FB2E`, `02:F68B`, `02:F6BB` |
| Low WRAM | $09DD | 2 | Player integer X written after descent contact. | `07:FB84` |
| Low WRAM | $09E0 | 2 | Player integer Y written after descent or spread contact. | `07:FB7F`, `07:FBA0` |
| Low WRAM | $0A60 | 1 | Second gate selecting the alternate target. | `04:CB48` |
| Low WRAM | $0A62 | 1 | First gate selecting the alternate target. | `04:CB43` |
| Low WRAM | $0CC8 | 1 | Active vehicle marker. | `04:CB59` |
| Low WRAM | $0CEE | 1 | Vehicle response byte written with $79. | `04:CE98` |
| Low WRAM | $0CEF | 1 | Vehicle health byte masked to seven bits. | `04:CEBF`, `04:CEC7` |
| Low WRAM | $0CF8 | 1 | Vehicle guard. Must be zero and is then incremented. | `04:CB5E`, `04:CE93` |
| Low WRAM | $0CFB | 1 | Vehicle bit 6 set according to unsigned relative X. | `04:CEA4`, `04:CEA9`, `04:CEB4` |
| Low WRAM | $0D07 | 1 | Signed response magnitude, zero for this controller. | `04:CEBC` |
| Low WRAM | $0D14 | 1 | Absolute response flag byte, bit 5 set. | `04:CED1` |
| Fragment D | +$0B | 1 | Initially the request, later slot parity bit $20. | `02:D9F1`, `02:FD92`, `02:FDE4` |
| Fragment D | +$0C | 2 | Optional integer Y limit. Whether it can be nonzero after slot reuse is unresolved. | `02:DA00`, `02:FDAD`, `02:FDB7` |
| Bank $06 | $DAE6 | 16 | Eight signed 8.8 X speeds. | `02:FD73`, `02:FD77` |
| Bank $06 | $DAF6 | 16 | Eight signed 8.8 Y speeds. | `02:FD80`, `02:FD84` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:FAAD` | `42 FC` | `00` | `00:FC42` | `00:DD24` | Body ID $3F. |
| `00:F551` | `18 F6` | `00` | `00:F618` | `00:DB1B` | Warning ID $15. |
| `00:F553` | `1D F6` | `00` | `00:F61D` | `00:DB1B` | Puddle ID $16. |
| `00:F57D` | `7C F6` | `00` | `00:F67C` | `00:DB1B` | Fragment ID $2B. |
| `07:F98F` | `9B F9` | `07` | `07:F99B` | `07:F98B` | Offset 0 selects init. |
| `07:F991` | `EC F9` | `07` | `07:F9EC` | `07:F98B` | Offset 2 selects active. |
| `07:F993` | `0B FA` | `07` | `07:FA0B` | `07:F98B` | Offset 4 selects retire. |
| `07:F995` | `D4 F9` | `07` | `07:F9D4` | `07:F98B` | Offset 6 selects response. |
| `07:F997` | `E1 F9` | `07` | `07:F9E1` | `07:F98B` | Offset 8 selects resume. |
| `07:F999` | `E7 F9` | `07` | `07:F9E7` | `07:F98B` | Offset 10 selects auxiliary. |
| `07:F9FF` | `10 FA` | `07` | `07:FA10` | `07:F9FB` | Offset 0 selects arm. |
| `07:FA01` | `1D FA` | `07` | `07:FA1D` | `07:F9FB` | Offset 2 selects warn. |
| `07:FA03` | `4A FA` | `07` | `07:FA4A` | `07:F9FB` | Offset 4 selects grow. |
| `07:FA05` | `61 FA` | `07` | `07:FA61` | `07:F9FB` | Offset 6 selects descend. |
| `07:FA07` | `93 FA` | `07` | `07:FA93` | `07:F9FB` | Offset 8 selects spread. |
| `07:FA09` | `C2 FA` | `07` | `07:FAC2` | `07:F9FB` | Offset 10 selects recover. |
| `02:F661` | `67 F6` | `02` | `02:F667` | `02:F65D` | Offset 0 selects init. |
| `02:F663` | `82 F6` | `02` | `02:F682` | `02:F65D` | Offset 2 selects active. |
| `02:F665` | `F1 F6` | `02` | `02:F6F1` | `02:F65D` | Offset 4 selects retire. |
| `02:F6AA` | `AE F6` | `02` | `02:F6AE` | `02:F69B` | Offset 0 selects alternate. |
| `02:F6AC` | `D9 F6` | `02` | `02:F6D9` | `02:F69B` | Offset 2 selects fall. |
| `02:F6FC` | `02 F7` | `02` | `02:F702` | `02:F6F8` | Offset 0 selects init. |
| `02:F6FE` | `17 F7` | `02` | `02:F717` | `02:F6F8` | Offset 2 selects active. |
| `02:F700` | `2B F7` | `02` | `02:F72B` | `02:F6F8` | Offset 4 selects retire. |
| `00:DCCD` | `10 DD` | `00` | `00:DD10` | `00:DCCC` | Dispatch the occupied slot. |
| `00:FC43` | `89 F9 07` | encoded | `07:F989` | `00:FC42` | Long call to the body controller. The veneer returns via RTS. |
| `00:F619` | `5B F6 02` | encoded | `02:F65B` | `00:F618` | Long call to the warning controller. The veneer returns via RTS. |
| `00:F61E` | `F6 F6 02` | encoded | `02:F6F6` | `00:F61D` | Long call to the puddle controller. The veneer returns via RTS. |
| `00:F67D` | `2B FD 02` | encoded | `02:FD2B` | `00:F67C` | Long call to the fragment controller. The veneer returns via RTS. |
| `07:F99C` | `5C E1 02` | encoded | `02:E15C` | `07:F99B` | The common initializer uses 5 times (ID minus 1) plus $E28E. ID $3F gives $06:E3C4 and returns byte widths. |
| `07:F9B0` | `67 B9 04` | encoded | `04:B967` | `07:F9AF` | Initialize selector zero. The selector service saves and restores P. |
| `07:F9DD` | `3F DB 02` | encoded | `02:DB3F` | `07:F9DC` | Otherwise delegate the reaction to the common service. |
| `07:F9E8` | `F6 DD 02` | encoded | `02:DDF6` | `07:F9E7` | Call the shared service. Normal cycle transitions below do not select this state. |
| `07:F9ED` | `36 D6 02` | encoded | `02:D636` | `07:F9EC` | Update draw eligibility before any movement. |
| `07:FA0C` | `17 D9 02` | encoded | `02:D917` | `07:FA0B` | The rearming helper clears a linked WRAM marker, then clears the slot header and draw words. It leaves +$3B unchanged. |
| `07:FA2C` | `67 B9 04` | encoded | `04:B967` | `07:FA2B` | Request selector 1 only after the final empty interval. |
| `07:FA47` | `CB FA` | `07` | `07:FACB` | `07:FA46` | Pool exhaustion does not roll back the timer, count or alternation. |
| `07:FA4B` | `4A B9 04` | encoded | `04:B94A` | `07:FA4A` | Advance the current animation. |
| `07:FA5D` | `67 B9 04` | encoded | `04:B967` | `07:FA5C` | Select the falling loop. |
| `07:FA62` | `4A B9 04` | encoded | `04:B94A` | `07:FA61` | Advance the falling loop. |
| `07:FA66` | `12 D8 02` | encoded | `02:D812` | `07:FA65` | Subtract the signed vertical speed from the fractional position. |
| `07:FA6A` | `F7 C0 04` | encoded | `04:C0F7` | `07:FA69` | Resolve terrain before checking the floor bit. |
| `07:FA74` | `37 FB` | `07` | `07:FB37` | `07:FA73` | Attempt a puddle at the resolved location. Failure does not prevent spread. |
| `07:FA83` | `67 B9 04` | encoded | `04:B967` | `07:FA82` | Select spread animation. |
| `07:FA90` | `6E FB` | `07` | `07:FB6E` | `07:FA8F` | Apply the resolved integer Y difference even on the impact visit. |
| `07:FA96` | `4A B9 04` | encoded | `04:B94A` | `07:FA95` | Advance the spread animation. |
| `07:FAAC` | `67 B9 04` | encoded | `04:B967` | `07:FAAB` | Restore selector zero. |
| `07:FABC` | `92 FB` | `07` | `07:FB92` | `07:FABB` | Even after reset, use the short descriptor with the now-restored position. |
| `07:FABF` | `A6 FB` | `07` | `07:FBA6` | `07:FABE` | Check the fragment timer after player contact. |
| `07:FACE` | `59 D8 02` | encoded | `02:D859` | `07:FACD` | The secondary allocator returns X16 and A8. Z set means success. |
| `07:FB3A` | `59 D8 02` | encoded | `02:D859` | `07:FB39` | Request a secondary record. |
| `07:FB6F` | `31 CB 04` | encoded | `04:CB31` | `07:FB6E` | Contact returns zero on rejection or one on the reviewed zero-damage successes. |
| `07:FB93` | `31 CB 04` | encoded | `04:CB31` | `07:FB92` | Test contact using the short body descriptor. |
| `07:FBC9` | `C0 D9 02` | encoded | `02:D9C0` | `07:FBC8` | Try subtype 5. The allocator restores P before returning its carry result. |
| `07:FBCF` | `C0 D9 02` | encoded | `02:D9C0` | `07:FBCE` | Try subtype 6 regardless of the first result. A single free slot can produce only the first fragment. |
| `02:F672` | `67 B9 04` | encoded | `04:B967` | `02:F671` | Use the selector copied into +$19. |
| `02:F69F` | `8A D5 02` | encoded | `02:D58A` | `02:F69E` | Run the 64-pixel margin check even after lifetime expiry. |
| `02:F6AF` | `36 D6 02` | encoded | `02:D636` | `02:F6AE` | Request display before consulting owner phase. |
| `02:F6E9` | `36 D6 02` | encoded | `02:D636` | `02:F6E8` | Even counts submit at the position before integration. |
| `02:F6ED` | `C2 D7 02` | encoded | `02:D7C2` | `02:F6EC` | Subtract the signed acceleration bytes from the respective speed words, then integrate. The first Y displacement is +0.25 pixels. |
| `02:F6F2` | `28 D9 02` | encoded | `02:D928` | `02:F6F1` | Use slot-only retirement without clearing a placement marker. |
| `02:F713` | `67 B9 04` | encoded | `04:B967` | `02:F712` | Load the selector from +$0B, set to 4 by the producer. |
| `02:F71A` | `36 D6 02` | encoded | `02:D636` | `02:F719` | The draw call precedes the release decision. |
| `02:F72C` | `28 D9 02` | encoded | `02:D928` | `02:F72B` | The same cleanup is reachable by outer state 4 or by a signal on state 2. |
| `04:CB51` | `5C CC 04` | encoded | `04:CC5C` | `04:CB50` | The geometric overlap routine uses the two descriptor pointers, restores indices and returns carry. |
| `04:CB67` | `5C CC 04` | encoded | `04:CC5C` | `04:CB66` | Run the same signed-offset and inclusive-extent overlap test. |
| `02:D9CE` | `59 D8 02` | encoded | `02:D859` | `02:D9CD` | Request a record with X16. |
| `02:FD5F` | `67 B9 04` | encoded | `04:B967` | `02:FD5E` | Request selector 5 or 6. The service restores X16. |
| `02:FD70` | `35 BE 04` | encoded | `04:BE35` | `02:FD6F` | First independent random result. |
| `02:FD7D` | `35 BE 04` | encoded | `04:BE35` | `02:FD7C` | Second random result. |
| `02:FDC7` | `8A D5 02` | encoded | `02:D58A` | `02:FDC6` | Check the 64-pixel margin before integration. |
| `02:FDD6` | `28 D9 02` | encoded | `02:D928` | `02:FDD5` | Retire the fragment without a source write. |
| `02:FDDA` | `F8 D6 02` | encoded | `02:D6F8` | `02:FDD9` | Apply acceleration and integrate. |
| `02:FDDE` | `4A B9 04` | encoded | `04:B94A` | `02:FDDD` | Advance animation. |
| `02:FDEF` | `36 D6 02` | encoded | `02:D636` | `02:FDEE` | Tail-call the draw check. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DCC0

Regular primary slot scan.

```asm
; Source    M   X   Instruction       Interpretation
00:DCC0   8   8   REP #$20          ; Force word A for the first address.
00:DCC2  16   8   LDA #$0D18
00:DCC5  16   8   TCD               ; Install the current slot in D and normalize A and indices to eight bits.
00:DCC6  16   8   SEP #$30
00:DCC8   8   8   LDA $00
00:DCCA   8   8   BEQ $00:DCCF      ; Skip empty slots.
00:DCCC   8   8   JSR $DD10         ; Dispatch the occupied slot.
00:DCCF   8   8   LDA $1F27
00:DCD2   8   8   BNE $00:DCFD      ; A nonzero interruption flag leaves the regular loop.
00:DCD4   8   8   REP #$21
00:DCD6  16   8   TDC
00:DCD7  16   8   ADC #$0040        ; Advance by 64 bytes. REP at $DCD4 cleared carry.
00:DCDA  16   8   CMP #$10D8
00:DCDD  16   8   BCC $00:DCC5      ; Continue below $10D8, giving fifteen slots from $0D18.
00:DCDF  16   8   SEP #$30
00:DCE1   8   8   RTS
```

### 00:DD10

Preserve the starting position and select the body veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:DD10   8   8   REP #$20
00:DD12  16   8   LDA $05
00:DD14  16   8   STA $22           ; Cache integer X.
00:DD16  16   8   LDA $08
00:DD18  16   8   STA $24           ; Cache integer Y.
00:DD1A  16   8   SEP #$20
00:DD1C   8   8   LDA #$80
00:DD1E   8   8   TRB $0E           ; Clear draw bit 7 before the controller.
00:DD20   8   8   LDA $0A
00:DD22   8   8   ASL A             ; Double the byte ID in A8.
00:DD23   8   8   TAX
00:DD24   8   8   JMP ($FA2F,X)     ; Program-bank table $FA2F plus $7E selects the ID $3F veneer.
```

### 00:DB07

Secondary slot scan for all three effect IDs.

```asm
; Source    M   X   Instruction       Interpretation
00:DB07   8   8   REP #$20
00:DB09  16   8   LDA #$1818
00:DB0C  16   8   TCD               ; Set D to the current record and force byte widths.
00:DB0D  16   8   SEP #$30
00:DB0F   8   8   LDA $00
00:DB11   8   8   BEQ $00:DB1E      ; Zero occupancy skips dispatch.
00:DB13   8   8   LDA #$80
00:DB15   8   8   TRB $0E           ; Clear draw bit 7.
00:DB17   8   8   LDA $0A
00:DB19   8   8   ASL A             ; Double the effect ID.
00:DB1A   8   8   TAX
00:DB1B   8   8   JSR ($F527,X)     ; Read a word from the program-bank table at $F527 plus the byte index.
00:DB1E   8   8   REP #$21
00:DB20  16   8   TDC
00:DB21  16   8   ADC #$0020        ; Add the 32-byte stride with carry cleared by REP.
00:DB24  16   8   CMP #$1D18
00:DB27  16   8   BCC $00:DB0C      ; Scan forty records at $1818 through $1CF8.
00:DB29  16   8   SEP #$30
00:DB2B   8   8   RTS
```

### 00:FC42

Dispatch the body.

```asm
; Source    M   X   Instruction       Interpretation
00:FC42   8   8   JSL $07F989       ; Long call to the body controller. The veneer returns via RTS.
00:FC46   8   8   RTS
```

### 00:F618

Dispatch the warning.

```asm
; Source    M   X   Instruction       Interpretation
00:F618   8   8   JSL $02F65B       ; Long call to the warning controller. The veneer returns via RTS.
00:F61C   8   8   RTS
```

### 00:F61D

Dispatch the puddle.

```asm
; Source    M   X   Instruction       Interpretation
00:F61D   8   8   JSL $02F6F6       ; Long call to the puddle controller. The veneer returns via RTS.
00:F621   8   8   RTS
```

### 00:F67C

Dispatch the fragment.

```asm
; Source    M   X   Instruction       Interpretation
00:F67C   8   8   JSL $02FD2B       ; Long call to the fragment controller. The veneer returns via RTS.
00:F680   8   8   RTS
```

### 07:F989

Select the outer state.

```asm
; Source    M   X   Instruction       Interpretation
07:F989   8   8   LDX $01           ; Use +1 as a byte offset.
07:F98B   8   8   JSR ($F98F,X)     ; Six program-bank words cover even offsets 0 through $0A. No range check.
07:F98E   8   8   RTL
```

### 07:F99B

Initialize the body and retain the source coordinates.

```asm
; Source    M   X   Instruction       Interpretation
07:F99B   8   8   JSL $02E15C       ; The common initializer uses 5 times (ID minus 1) plus $E28E. ID $3F gives $06:E3C4 and returns byte widths.
07:F99F   8   8   LDA #$04
07:F9A1   8   8   STA $12           ; Select draw mode 4.
07:F9A3   8   8   LDA $11
07:F9A5   8   8   STA $10           ; Snapshot the initial attribute byte for warnings.
07:F9A7   8   8   LDA #$02
07:F9A9   8   8   STA $01           ; Set outer state 2.
07:F9AB   8   8   STZ $02           ; Select arm phase zero.
07:F9AD   8   8   LDA #$00
07:F9AF   8   8   JSL $04B967       ; Initialize selector zero. The selector service saves and restores P.
07:F9B3   8   8   LDA #$10
07:F9B5   8   8   STA $27           ; Override the initial HP byte with 16.
07:F9B7   8   8   STZ $26           ; Override contact damage with zero.
07:F9B9   8   8   STZ $3B           ; Clear the puddle release signal.
07:F9BB   8   8   REP #$20
07:F9BD  16   8   LDA $08
07:F9BF  16   8   STA $39           ; Start the previous-Y cache at source Y.
07:F9C1  16   8   STA $3E           ; Retain source Y separately.
07:F9C3  16   8   LDA $05
07:F9C5  16   8   STA $3C           ; Retain source X.
07:F9C7  16   8   LDA #$FC00
07:F9CA  16   8   STA $1C           ; Store signed $FC00. The motion helper subtracts this 8.8 value, yielding four pixels down.
07:F9CC  16   8   LDA #$C6CB
07:F9CF  16   8   STA $20           ; Install the tall contact and terrain descriptor.
07:F9D1  16   8   SEP #$20
07:F9D3   8   8   RTS               ; Return without arming on this initialization call.
```

### 07:F9D4

Handle auxiliary outer state 6.

```asm
; Source    M   X   Instruction       Interpretation
07:F9D4   8   8   LDA $33
07:F9D6   8   8   BMI $07:F9DC      ; Bit 7 set skips the timer.
07:F9D8   8   8   DEC $30
07:F9DA   8   8   BNE $07:F9EC      ; A nonzero decremented timer enters the active draw check.
07:F9DC   8   8   JSL $02DB3F       ; Otherwise delegate the reaction to the common service.
07:F9E0   8   8   RTS
```

### 07:F9E1

Resume the active state.

```asm
; Source    M   X   Instruction       Interpretation
07:F9E1   8   8   LDA #$02
07:F9E3   8   8   STA $01           ; Store outer state 2.
07:F9E5   8   8   BRA $07:F9EC      ; Enter the draw check immediately.
```

### 07:F9E7

Delegate auxiliary state $0A.

```asm
; Source    M   X   Instruction       Interpretation
07:F9E7   8   8   JSL $02DDF6       ; Call the shared service. Normal cycle transitions below do not select this state.
07:F9EB   8   8   RTS
```

### 07:F9EC

Gate active processing on the current draw result.

```asm
; Source    M   X   Instruction       Interpretation
07:F9EC   8   8   JSL $02D636       ; Update draw eligibility before any movement.
07:F9F0   8   8   LDA $0E
07:F9F2   8   8   BNE $07:F9F9      ; Any nonzero +$0E reaches phase dispatch.
07:F9F4   8   8   LDA #$04
07:F9F6   8   8   STA $01           ; A miss selects outer state 4 without executing its retirement yet.
07:F9F8   8   8   RTS
```

### 07:F9F9

Select the active phase.

```asm
; Source    M   X   Instruction       Interpretation
07:F9F9   8   8   LDX $02           ; Index with +2, independent of the outer state.
07:F9FB   8   8   JSR ($F9FF,X)     ; The six words at $F9FF cover the ordinary cycle.
07:F9FE   8   8   RTS
```

### 07:FA0B

Release the event marker and body slot.

```asm
; Source    M   X   Instruction       Interpretation
07:FA0B   8   8   JSL $02D917       ; The rearming helper clears a linked WRAM marker, then clears the slot header and draw words. It leaves +$3B unchanged.
07:FA0F   8   8   RTS
```

### 07:FA10

Arm the six warning attempts.

```asm
; Source    M   X   Instruction       Interpretation
07:FA10   8   8   STZ $36           ; Zero delay makes the first predecrement negative.
07:FA12   8   8   LDA #$06
07:FA14   8   8   STA $37           ; Six successful countdown values precede the negative result.
07:FA16   8   8   STZ $35           ; Start the alternation byte at zero.
07:FA18   8   8   LDA #$02
07:FA1A   8   8   STA $02           ; Enter warning phase 2.
07:FA1C   8   8   RTS
```

### 07:FA1D

Run signed-byte countdowns.

```asm
; Source    M   X   Instruction       Interpretation
07:FA1D   8   8   DEC $36
07:FA1F   8   8   BPL $07:FA49      ; Return while bit 7 of the decremented delay is clear, including zero.
07:FA21   8   8   DEC $37
07:FA23   8   8   BPL $07:FA30      ; The second decrement permits counts 5 down to 0. A negative count exits the sequence.
07:FA25   8   8   LDA #$04
07:FA27   8   8   STA $02           ; Select growth.
07:FA29   8   8   LDA #$01
07:FA2B   8   8   JSL $04B967       ; Request selector 1 only after the final empty interval.
07:FA2F   8   8   RTS
```

### 07:FA30

Prepare the negative-offset warning.

```asm
; Source    M   X   Instruction       Interpretation
07:FA30   8   8   LDA #$0A
07:FA32   8   8   STA $36           ; Reload ten before the allocation attempt. The next underflow takes eleven visits.
07:FA34   8   8   LDA $35
07:FA36   8   8   BNE $07:FA40      ; A nonzero toggle selects the alternate branch.
07:FA38   8   8   LDA #$01
07:FA3A   8   8   STA $35           ; Index 1 gives the signed -8 offset.
07:FA3C   8   8   LDA #$05
07:FA3E   8   8   BRA $07:FA44      ; Join the common allocation with selector 5.
```

### 07:FA40

Prepare the positive-offset warning and join the shared call.

```asm
; Source    M   X   Instruction       Interpretation
07:FA40   8   8   STZ $35           ; Index 0 gives +8 and selector 6.
07:FA42   8   8   LDA #$06
07:FA44   8   8   STA $38           ; Retain this selector before calling the allocator.
07:FA46   8   8   JSR $FACB         ; Pool exhaustion does not roll back the timer, count or alternation.
07:FA49   8   8   RTS
```

### 07:FA4A

Wait for the growth terminal flag.

```asm
; Source    M   X   Instruction       Interpretation
07:FA4A   8   8   JSL $04B94A       ; Advance the current animation.
07:FA4E   8   8   LDA $0F
07:FA50   8   8   BPL $07:FA60      ; Bit 7 clear keeps growing.
07:FA52   8   8   LDA #$06
07:FA54   8   8   STA $02           ; Select descent for the next update.
07:FA56   8   8   LDA #$02
07:FA58   8   8   STA $12           ; Change draw mode to 2.
07:FA5A   8   8   LDA #$02
07:FA5C   8   8   JSL $04B967       ; Select the falling loop.
07:FA60   8   8   RTS
```

### 07:FA61

Move, resolve terrain, then apply contact.

```asm
; Source    M   X   Instruction       Interpretation
07:FA61   8   8   JSL $04B94A       ; Advance the falling loop.
07:FA65   8   8   JSL $02D812       ; Subtract the signed vertical speed from the fractional position.
07:FA69   8   8   JSL $04C0F7       ; Resolve terrain before checking the floor bit.
07:FA6D   8   8   LDA $2B
07:FA6F   8   8   BIT #$04
07:FA71   8   8   BEQ $07:FA8F      ; A clear bit 2 skips impact setup but still executes the displacement helper.
07:FA73   8   8   JSR $FB37         ; Attempt a puddle at the resolved location. Failure does not prevent spread.
07:FA76   8   8   LDA #$08
07:FA78   8   8   STA $02           ; Select spread.
07:FA7A   8   8   LDA #$06
07:FA7C   8   8   STA $37           ; First fragment pair follows seven spread visits.
07:FA7E   8   8   STZ $35           ; Clear the warning alternation byte.
07:FA80   8   8   LDA #$03
07:FA82   8   8   JSL $04B967       ; Select spread animation.
07:FA86   8   8   REP #$20
07:FA88  16   8   LDA #$C6D5
07:FA8B  16   8   STA $20           ; Install the short descriptor before this same visit checks overlap.
07:FA8D  16   8   SEP #$20
07:FA8F   8   8   JSR $FB6E         ; Apply the resolved integer Y difference even on the impact visit.
07:FA92   8   8   RTS
```

### 07:FA93

Signal release and restore the source before the final spread checks.

```asm
; Source    M   X   Instruction       Interpretation
07:FA93   8   8   SEP #$20
07:FA95   8   8   JSL $04B94A       ; Advance the spread animation.
07:FA99   8   8   LDA $0F
07:FA9B   8   8   BPL $07:FABB      ; A nonterminal image skips restoration.
07:FA9D   8   8   LDA #$02
07:FA9F   8   8   STA $3B           ; Write 2 for the linked puddle to observe.
07:FAA1   8   8   LDA #$0A
07:FAA3   8   8   STA $02           ; Set phase $0A.
07:FAA5   8   8   LDA #$60
07:FAA7   8   8   STA $36           ; Load 96 for the zero-tested recovery countdown.
07:FAA9   8   8   LDA #$00
07:FAAB   8   8   JSL $04B967       ; Restore selector zero.
07:FAAF   8   8   REP #$20
07:FAB1  16   8   LDA $3E
07:FAB3  16   8   STA $08           ; Restore source integer Y.
07:FAB5  16   8   LDA $3C
07:FAB7  16   8   STA $05           ; Restore source integer X.
07:FAB9  16   8   SEP #$20
07:FABB   8   8   JSR $FB92         ; Even after reset, use the short descriptor with the now-restored position.
07:FABE   8   8   JSR $FBA6         ; Check the fragment timer after player contact.
07:FAC1   8   8   RTS
```

### 07:FAC2

Finish recovery.

```asm
; Source    M   X   Instruction       Interpretation
07:FAC2   8   8   SEP #$20
07:FAC4   8   8   DEC $36
07:FAC6   8   8   BNE $07:FACA      ; A nonzero decremented byte continues recovery.
07:FAC8   8   8   STZ $01           ; Reset the outer state. The next dispatch performs initialization.
07:FACA   8   8   RTS
```

### 07:FACB

Build a warning record and publish the shared owner last.

```asm
; Source    M   X   Instruction       Interpretation
07:FACB   8   8   REP #$10
07:FACD   8  16   JSL $02D859       ; The secondary allocator returns X16 and A8. Z set means success.
07:FAD1   8  16   BNE $07:FB34      ; No slot means no shared-pointer replacement.
07:FAD3   8  16   INC $0000,X       ; Claim the free record.
07:FAD6   8  16   LDA #$15
07:FAD8   8  16   STA $000A,X       ; Set effect ID $15.
07:FADB   8  16   LDA $18
07:FADD   8  16   STA $0018,X       ; Copy the owner resource byte.
07:FAE0   8  16   LDA $16
07:FAE2   8  16   STA $0016,X       ; Copy the selector family.
07:FAE5   8  16   LDA $10
07:FAE7   8  16   STA $0011,X       ; Use the saved attribute byte for this child.
07:FAEA   8  16   STZ $000B,X       ; Force owner-table index zero on every warning.
07:FAED   8  16   LDA $38
07:FAEF   8  16   STA $0019,X       ; Copy selector 5 or 6.
07:FAF2   8  16   LDA #$02
07:FAF4   8  16   STA $0002,X       ; Set phase 2 immediately. Phase 0 owner animation checks are bypassed.
07:FAF7   8  16   LDA #$00
07:FAF9   8  16   XBA               ; Clear the hidden high accumulator byte for the transfer to Y16.
07:FAFA   8  16   LDA $0B
07:FAFC   8  16   TAY
07:FAFD   8  16   LDA $C6E3,Y       ; Read the lifetime by full unsigned subtype with no clamp.
07:FB00   8  16   STA $0003,X       ; Store it in the warning timer.
07:FB03   8  16   STZ $001F,X       ; Clear horizontal acceleration.
07:FB06   8  16   LDA #$00
07:FB08   8  16   XBA               ; Zero the hidden high byte again.
07:FB09   8  16   LDA $35
07:FB0B   8  16   TAY
07:FB0C   8  16   REP #$20
07:FB0E  16  16   TYA
07:FB0F  16  16   ASL A
07:FB10  16  16   AND #$000F        ; Use twice the toggle masked to four bits. The normal offsets are 0 and 2.
07:FB13  16  16   TAY
07:FB14  16  16   LDA $05
07:FB16  16  16   CLC
07:FB17  16  16   ADC $C6DF,Y       ; Add the signed offset from the two-word table.
07:FB1A  16  16   STA $0005,X       ; Write integer X only.
07:FB1D  16  16   LDA $08
07:FB1F  16  16   SEC
07:FB20  16  16   SBC #$0020        ; Start Y 32 pixels above the source.
07:FB23  16  16   CLC
07:FB24  16  16   ADC $C6DF,Y       ; Add the same signed offset to Y.
07:FB27  16  16   STA $0008,X       ; The two offsets are (-8,-40) and (+8,-24).
07:FB2A  16  16   STZ $001A,X       ; Clear horizontal speed.
07:FB2D  16  16   TDC
07:FB2E  16  16   STA $7FCD90       ; Publish D at one fixed long address after filling the child. No owner pointer is written into this warning slot.
07:FB32  16  16   SEP #$20
07:FB34   8  16   SEP #$10          ; Restore byte indices on either path.
07:FB36   8   8   RTS
```

### 07:FB37

Build the privately linked puddle.

```asm
; Source    M   X   Instruction       Interpretation
07:FB37   8   8   REP #$10
07:FB39   8  16   JSL $02D859       ; Request a secondary record.
07:FB3D   8  16   BNE $07:FB6B      ; Skip all writes on failure.
07:FB3F   8  16   INC $0000,X       ; Claim the slot.
07:FB42   8  16   LDA #$16
07:FB44   8  16   STA $000A,X       ; Use ID $16.
07:FB47   8  16   LDA $18
07:FB49   8  16   STA $0018,X       ; Copy the owner resource byte.
07:FB4C   8  16   LDA $16
07:FB4E   8  16   STA $0016,X       ; Copy the selector family.
07:FB51   8  16   LDA $11
07:FB53   8  16   STA $0011,X       ; Use the current attribute byte, unlike the warning snapshot.
07:FB56   8  16   LDA #$04
07:FB58   8  16   STA $000B,X       ; Set selector 4.
07:FB5B   8  16   REP #$20
07:FB5D  16  16   LDA $05
07:FB5F  16  16   STA $0005,X       ; Copy resolved integer X.
07:FB62  16  16   LDA $08
07:FB64  16  16   STA $0008,X       ; Copy resolved integer Y.
07:FB67  16  16   TDC
07:FB68  16  16   STA $001E,X       ; Store the owner direct-page address in the final two bytes of this 32-byte record.
07:FB6B  16  16   SEP #$30          ; Both paths restore A8 and X8.
07:FB6D   8   8   RTS
```

### 07:FB6E

Use the same displacement after either successful contact path.

```asm
; Source    M   X   Instruction       Interpretation
07:FB6E   8   8   JSL $04CB31       ; Contact returns zero on rejection or one on the reviewed zero-damage successes.
07:FB72   8   8   BEQ $07:FB89      ; A miss still refreshes previous Y.
07:FB74   8   8   REP #$20
07:FB76  16   8   LDA $08
07:FB78  16   8   SEC
07:FB79  16   8   SBC $39           ; Subtract the cached integer Y from the resolved Y.
07:FB7B  16   8   CLC
07:FB7C  16   8   ADC $09E0
07:FB7F  16   8   STA $09E0         ; Add the delta to player Y. No fractional byte is written.
07:FB82  16   8   LDA $05
07:FB84  16   8   STA $09DD         ; Replace player X with the body integer X. This destination is fixed even when the other tested object was the vehicle.
07:FB87  16   8   SEP #$20
07:FB89   8   8   REP #$20
07:FB8B  16   8   LDA $08
07:FB8D  16   8   STA $39           ; Cache the actual resolved Y for the next visit.
07:FB8F  16   8   SEP #$20
07:FB91   8   8   RTS
```

### 07:FB92

Pin player Y on spread contact.

```asm
; Source    M   X   Instruction       Interpretation
07:FB92   8   8   JSL $04CB31       ; Test contact using the short body descriptor.
07:FB96   8   8   BEQ $07:FBA5      ; A miss leaves the player untouched.
07:FB98   8   8   REP #$20
07:FB9A  16   8   LDA $08
07:FB9C  16   8   CLC
07:FB9D  16   8   ADC #$0014        ; Add twenty pixels, with word wraparound.
07:FBA0  16   8   STA $09E0         ; Write only integer player Y. Player X is unchanged.
07:FBA3  16   8   SEP #$20
07:FBA5   8   8   RTS
```

### 07:FBA6

Attempt two independent fragment allocations.

```asm
; Source    M   X   Instruction       Interpretation
07:FBA6   8   8   DEC $37
07:FBA8   8   8   BPL $07:FBDA      ; A nonnegative decremented count skips both attempts.
07:FBAA   8   8   LDA #$10
07:FBAC   8   8   STA $37           ; Reload 16, giving 17 visits between attempts.
07:FBAE   8   8   REP #$20
07:FBB0  16   8   LDA $08
07:FBB2  16   8   STA $39           ; Reuse the descent Y cache as a temporary backup.
07:FBB4  16   8   CLC
07:FBB5  16   8   ADC #$0020
07:FBB8  16   8   STA $08           ; Move down 32 pixels for the two allocations.
07:FBBA  16   8   SEP #$20
07:FBBC   8   8   LDA #$02
07:FBBE   8   8   STA $0000         ; Stage draw mode 2.
07:FBC1   8   8   LDA #$2B
07:FBC3   8   8   STA $0001         ; Stage $2B in scratch. The called entry also fixes the spawned ID at $2B.
07:FBC6   8   8   LDA #$05
07:FBC8   8   8   JSL $02D9C0       ; Try subtype 5. The allocator restores P before returning its carry result.
07:FBCC   8   8   LDA #$06
07:FBCE   8   8   JSL $02D9C0       ; Try subtype 6 regardless of the first result. A single free slot can produce only the first fragment.
07:FBD2   8   8   REP #$20
07:FBD4  16   8   LDA $39
07:FBD6  16   8   STA $08           ; Restore the body Y regardless of allocation results.
07:FBD8  16   8   SEP #$20
07:FBDA   8   8   RTS
```

### 02:F65B

Dispatch the warning effect.

```asm
; Source    M   X   Instruction       Interpretation
02:F65B   8   8   LDX $01           ; Read the outer effect state.
02:F65D   8   8   JSR ($F661,X)     ; Three words at $F661 cover initialization, update and retirement.
02:F660   8   8   RTL
```

### 02:F667

Initialize without moving.

```asm
; Source    M   X   Instruction       Interpretation
02:F667   8   8   LDA #$02
02:F669   8   8   STA $01           ; Enter active state 2.
02:F66B   8   8   LDA #$02
02:F66D   8   8   STA $12           ; Set draw mode 2.
02:F66F   8   8   LDA $19
02:F671   8   8   JSL $04B967       ; Use the selector copied into +$19.
02:F675   8   8   REP #$20
02:F677  16   8   STZ $1A           ; Clear X speed.
02:F679  16   8   STZ $1C           ; Clear Y speed.
02:F67B  16   8   SEP #$20
02:F67D   8   8   LDA #$40
02:F67F   8   8   STA $1E           ; Set vertical acceleration to $40 in 8.8 subpixel units. +2 remains the phase selected by the spawner.
02:F681   8   8   RTS
```

### 02:F682

Resolve the shared owner afresh on every update.

```asm
; Source    M   X   Instruction       Interpretation
02:F682   8   8   REP #$30
02:F684  16  16   LDA $0B
02:F686  16  16   AND #$00FF        ; Use only the low subtype byte.
02:F689  16  16   ASL A             ; Double the owner index for a word table.
02:F68A  16  16   TAX
02:F68B  16  16   LDA $7FCD90,X     ; Mud Pourer always reads $7F:CD90. A later successful emission can replace the address for older effects.
02:F68F  16  16   TAX
02:F690  16  16   SEP #$20
02:F692   8  16   LDA $0000,X       ; Test only the low occupancy byte in the referenced slot. No identity, generation or ID check.
02:F695   8  16   SEP #$10
02:F697   8   8   BEQ $02:F6A5      ; Zero selects delayed retirement before any timer decrement.
02:F699   8   8   LDX $02
02:F69B   8   8   JSR ($F6AA,X)     ; Use +2 as an even offset. The ordinary spawned phase chooses $F6D9.
02:F69E   8   8   JSL $02D58A       ; Run the 64-pixel margin check even after lifetime expiry.
02:F6A2   8   8   BCS $02:F6A5      ; Carry set selects delayed retirement.
02:F6A4   8   8   RTS
```

### 02:F6A5

Defer slot release.

```asm
; Source    M   X   Instruction       Interpretation
02:F6A5   8   8   LDA #$04
02:F6A7   8   8   STA $01           ; State 4 releases the slot on the next effect dispatch.
02:F6A9   8   8   RTS
```

### 02:F6AE

Alternate warning phase zero, bypassed by the reviewed producer.

```asm
; Source    M   X   Instruction       Interpretation
02:F6AE   8   8   JSL $02D636       ; Request display before consulting owner phase.
02:F6B2   8   8   REP #$30
02:F6B4  16  16   LDA $0B
02:F6B6  16  16   AND #$00FF
02:F6B9  16  16   ASL A
02:F6BA  16  16   TAX
02:F6BB  16  16   LDA $7FCD90,X     ; Reread the shared table using the doubled index.
02:F6BF  16  16   TAX
02:F6C0  16  16   SEP #$20
02:F6C2   8  16   LDA $0002,X       ; Fetch owner phase, not occupancy.
02:F6C5   8  16   SEP #$10
02:F6C7   8   8   BEQ $02:F6D1      ; Owner phase zero returns immediately.
02:F6C9   8   8   CMP #$02
02:F6CB   8   8   BEQ $02:F6D2      ; Owner phase 2 takes a Y toggle.
02:F6CD   8   8   LDA #$02
02:F6CF   8   8   STA $02           ; Otherwise select falling phase 2.
02:F6D1   8   8   RTS
```

### 02:F6D2

Toggle Y in the alternate phase.

```asm
; Source    M   X   Instruction       Interpretation
02:F6D2   8   8   LDA $08
02:F6D4   8   8   EOR #$02          ; Flip integer Y bit 1.
02:F6D6   8   8   STA $08           ; Store the toggled byte.
02:F6D8   8   8   RTS
```

### 02:F6D9

Consume the lifetime before drawing or moving.

```asm
; Source    M   X   Instruction       Interpretation
02:F6D9   8   8   DEC $03
02:F6DB   8   8   BNE $02:F6E2      ; Any nonzero result continues. Unlike the body countdown, this is not a sign test.
02:F6DD   8   8   LDA #$04
02:F6DF   8   8   STA $01           ; Zero selects state 4 without movement.
02:F6E1   8   8   RTS
```

### 02:F6E2

Alternate presentation before integration.

```asm
; Source    M   X   Instruction       Interpretation
02:F6E2   8   8   LDA $03
02:F6E4   8   8   AND #$01
02:F6E6   8   8   BNE $02:F6EC      ; Odd remaining counts skip drawing but still move.
02:F6E8   8   8   JSL $02D636       ; Even counts submit at the position before integration.
02:F6EC   8   8   JSL $02D7C2       ; Subtract the signed acceleration bytes from the respective speed words, then integrate. The first Y displacement is +0.25 pixels.
02:F6F0   8   8   RTS
```

### 02:F6F1

Release the warning slot.

```asm
; Source    M   X   Instruction       Interpretation
02:F6F1   8   8   JSL $02D928       ; Use slot-only retirement without clearing a placement marker.
02:F6F5   8   8   RTS
```

### 02:F6F6

Dispatch the puddle effect.

```asm
; Source    M   X   Instruction       Interpretation
02:F6F6   8   8   LDX $01
02:F6F8   8   8   JSR ($F6FC,X)     ; Three program-bank words dispatch by the outer byte.
02:F6FB   8   8   RTL
```

### 02:F702

Initialize the puddle.

```asm
; Source    M   X   Instruction       Interpretation
02:F702   8   8   SEP #$30
02:F704   8   8   STZ $12           ; Use draw mode zero.
02:F706   8   8   LDA #$02
02:F708   8   8   STA $01           ; Select update state 2.
02:F70A   8   8   LDA $11
02:F70C   8   8   AND #$CF
02:F70E   8   8   STA $11           ; Clear attribute bits 4 and 5.
02:F710   8   8   LDA $0B
02:F712   8   8   JSL $04B967       ; Load the selector from +$0B, set to 4 by the producer.
02:F716   8   8   RTS
```

### 02:F717

Submit before testing the private owner signal.

```asm
; Source    M   X   Instruction       Interpretation
02:F717   8   8   SEP #$20
02:F719   8   8   JSL $02D636       ; The draw call precedes the release decision.
02:F71D   8   8   REP #$10
02:F71F   8  16   LDX $1E           ; Read the private owner pointer with X16.
02:F721   8  16   LDA $003B,X       ; Read only +$3B from that slot, without checking its occupancy.
02:F724   8  16   SEP #$10
02:F726   8   8   CMP #$02
02:F728   8   8   BEQ $02:F72B      ; Exactly 2 branches directly into same-pass release. All other values retain the effect.
02:F72A   8   8   RTS
```

### 02:F72B

Retire a puddle immediately.

```asm
; Source    M   X   Instruction       Interpretation
02:F72B   8   8   JSL $02D928       ; The same cleanup is reachable by outer state 4 or by a signal on state 2.
02:F72F   8   8   RTS
```

### 04:CB31

Check controller HP before selecting a contact target.

```asm
; Source    M   X   Instruction       Interpretation
04:CB31   8   8   REP #$10          ; Use sixteen-bit indices.
04:CB33   8  16   LDA $27
04:CB35   8  16   BNE $04:CB3A      ; Nonzero HP permits the draw and global tests.
04:CB37   8  16   JMP $CBBF         ; A zero HP byte returns through the shared zero-result path.
```

### 04:CB3A

Route body contact to player or vehicle.

```asm
; Source    M   X   Instruction       Interpretation
04:CB3A   8  16   LDA $0E
04:CB3C   8  16   BEQ $04:CB6F      ; A zero draw status rejects both tests.
04:CB3E   8  16   LDA $1F1D
04:CB41   8  16   BNE $04:CB6F      ; A nonzero global gate also rejects both.
04:CB43   8  16   LDA $0A62
04:CB46   8  16   BNE $04:CB59      ; Nonzero $0A62 selects the alternate target.
04:CB48   8  16   LDA $0A60
04:CB4B   8  16   BNE $04:CB59      ; Nonzero $0A60 has the same effect. Neither byte alone proves mount status.
04:CB4D   8  16   LDX #$09D8        ; Choose the player slot.
04:CB50   8  16   JSL $04CC5C       ; The geometric overlap routine uses the two descriptor pointers, restores indices and returns carry.
04:CB54   8  16   BCC $04:CB6F      ; No player overlap returns zero.
04:CB56   8  16   JMP $CD6A         ; Direct contact goes to the player damage gate.
```

### 04:CB59

Require an active, unguarded vehicle and a real overlap.

```asm
; Source    M   X   Instruction       Interpretation
04:CB59   8  16   LDA $0CC8
04:CB5C   8  16   BEQ $04:CB6F      ; An empty vehicle slot returns zero.
04:CB5E   8  16   LDA $0CF8
04:CB61   8  16   BNE $04:CB6F      ; Nonzero vehicle +$30 rejects the contact.
04:CB63   8  16   LDX #$0CC8        ; Use target slot $0CC8, not the player address.
04:CB66   8  16   JSL $04CC5C       ; Run the same signed-offset and inclusive-extent overlap test.
04:CB6A   8  16   BCC $04:CB6F      ; Carry clear rejects contact.
04:CB6C   8  16   JMP $CE8F         ; Carry set selects the alternate response even though the body damage is zero.
```

### 04:CB6F

Reject the contact request.

```asm
; Source    M   X   Instruction       Interpretation
04:CB6F   8  16   SEP #$10          ; Restore byte indices.
04:CB71   8   8   LDA #$00          ; Return zero to the original body caller.
04:CB73   8   8   RTL
```

### 04:CD6A

Resolve the zero-damage player path.

```asm
; Source    M   X   Instruction       Interpretation
04:CD6A   8  16   SEP #$20
04:CD6C   8  16   REP #$10
04:CD6E   8  16   LDA $26           ; Read body +$26, cleared by the controller.
04:CD70   8  16   BEQ $04:CD65      ; Zero branches to success before player damage side effects.
```

### 04:CD65

Return player contact success.

```asm
; Source    M   X   Instruction       Interpretation
04:CD65   8  16   SEP #$10          ; Restore byte indices.
04:CD67   8   8   LDA #$01          ; Return one. The body branches on Z.
04:CD69   8   8   RTL
```

### 04:CE8F

Apply the vehicle response even at zero damage.

```asm
; Source    M   X   Instruction       Interpretation
04:CE8F   8  16   LDA $26
04:CE91   8  16   BMI $04:CED9      ; Only bit 7 bypasses the response. Zero continues.
04:CE93   8  16   INC $0CF8         ; The tested guard was zero. Increment it to one before returning.
04:CE96   8  16   LDA #$79
04:CE98   8  16   STA $0CEE         ; Write $79 to vehicle +$26.
04:CE9B   8  16   LDA #$40
04:CE9D   8  16   LDY $05           ; Read the integer body X with Y16.
04:CE9F   8  16   CPY $0CCD
04:CEA2   8  16   BCC $04:CEA9      ; Unsigned body X below vehicle X clears bit 6. Equality takes the set path.
04:CEA4   8  16   TSB $0CFB         ; Set vehicle +$33 bit 6.
04:CEA7   8  16   BRA $04:CEAC      ; Join the magnitude computation.
```

### 04:CEA9

Return successful vehicle contact to the player-writing caller.

```asm
; Source    M   X   Instruction       Interpretation
04:CEA9   8  16   TRB $0CFB         ; Clear vehicle +$33 bit 6 on the lower-X branch.
04:CEAC   8  16   LDA $26
04:CEAE   8  16   CMP #$08
04:CEB0   8  16   BCC $04:CEB4      ; Values below eight are retained. Larger nonnegative damage uses seven for the signed response only.
04:CEB2   8  16   LDA #$07
04:CEB4   8  16   BIT $0CFB
04:CEB7   8  16   BVC $04:CEBC      ; If bit 6 is set, negate the magnitude. Both signs yield zero here.
04:CEB9   8  16   EOR #$FF
04:CEBB   8  16   INC A
04:CEBC   8  16   STA $0D07         ; Store zero at vehicle +$3F for Mud Pourer.
04:CEBF   8  16   LDA $0CEF
04:CEC2   8  16   AND #$7F          ; Discard the high bit of the vehicle HP byte before subtraction.
04:CEC4   8  16   SEC
04:CEC5   8  16   SBC $26           ; Subtract the original damage, zero for this body.
04:CEC7   8  16   STA $0CEF         ; Write the masked low seven bits.
04:CECA   8  16   BPL $04:CECF      ; The zero-damage result cannot be negative.
04:CECC   8  16   STZ $0CEF         ; Other callers can saturate a negative result to zero.
04:CECF   8  16   LDA #$20
04:CED1   8  16   TSB $0D14         ; Set bit 5 in the absolute byte $0D14. This lies beyond a 64-byte record.
04:CED4   8  16   SEP #$10          ; Restore byte indices.
04:CED6   8   8   LDA #$01          ; Return one. The body next modifies the player coordinates, not the tested vehicle coordinates.
04:CED8   8   8   RTL
```

### 04:CED9

Return on a negative damage byte.

```asm
; Source    M   X   Instruction       Interpretation
04:CED9   8  16   SEP #$90          ; Set the negative flag and byte indices. The ordinary initialization here supplies zero and bypasses this exit.
04:CEDB   8   8   RTL
```

### 02:D9C0

Construct a fragment in a free secondary slot.

```asm
; Source    M   X   Instruction       Interpretation
02:D9C0   8   8   PHP
02:D9C1   8   8   SEP #$20
02:D9C3   8   8   REP #$10
02:D9C5   8  16   STA $0002         ; Store input subtype in absolute scratch.
02:D9C8   8  16   LDA #$2B
02:D9CA   8  16   STA $0003         ; Set scratch ID $2B.
02:D9CD   8  16   JSL $02D859       ; Request a record with X16.
02:D9D1   8  16   BNE $02:DA18      ; Z clear selects the failure return.
02:D9D3   8  16   LDA #$01
02:D9D5   8  16   STA $0000,X       ; Activate the record.
02:D9D8   8  16   LDA $16
02:D9DA   8  16   STA $0016,X       ; Copy the resource family.
02:D9DD   8  16   LDA $18
02:D9DF   8  16   STA $0018,X       ; Copy the resource byte.
02:D9E2   8  16   LDA $0000
02:D9E5   8  16   STA $0012,X       ; Store draw mode 2.
02:D9E8   8  16   LDA $0003
02:D9EB   8  16   STA $000A,X       ; Store ID $2B.
02:D9EE   8  16   LDA $0002
02:D9F1   8  16   STA $000B,X       ; Store subtype 5 or 6.
02:D9F4   8  16   LDA $0001
02:D9F7   8  16   AND #$C0
02:D9F9   8  16   EOR $11
02:D9FB   8  16   STA $0011,X       ; The staged $2B contributes no bits to mask $C0, so this copies owner attributes.
02:D9FE   8  16   REP #$20
02:DA00  16  16   STZ $000C         ; Clear absolute scratch $000C. This instruction has no X index and does not itself clear child +$0C.
02:DA03  16  16   LDA $05
02:DA05  16  16   STA $0005,X       ; Copy integer X.
02:DA08  16  16   LDA $08
02:DA0A  16  16   STA $0008,X       ; Copy the temporarily displaced Y.
02:DA0D  16  16   SEP #$20
02:DA0F   8  16   LDA $0002
02:DA12   8  16   STX $0002         ; Publish the slot address in absolute scratch.
02:DA15   8  16   PLP               ; Restore caller status.
```

### 02:DA16

Report fragment success.

```asm
; Source    M   X   Instruction       Interpretation
02:DA16   8   8   CLC               ; Clear carry after restoring the byte-width caller status.
02:DA17   8   8   RTL
```

### 02:DA18

Recover the original fragment call status.

```asm
; Source    M   X   Instruction       Interpretation
02:DA18   8  16   PLP               ; Restore P after allocation failure.
```

### 02:DA19

Report allocation failure.

```asm
; Source    M   X   Instruction       Interpretation
02:DA19   8   8   SEC               ; The Mud Pourer caller ignores carry set.
02:DA1A   8   8   RTL
```

### 02:FD2B

Select fragment initialization or update.

```asm
; Source    M   X   Instruction       Interpretation
02:FD2B   8   8   LDA $01
02:FD2D   8   8   BEQ $02:FD32      ; Zero outer state initializes.
02:FD2F   8   8   JMP $FD95         ; All nonzero states jump to the update.
```

### 02:FD32

Choose two independent velocities and reuse the subtype byte.

```asm
; Source    M   X   Instruction       Interpretation
02:FD32   8   8   INC $01           ; Advance outer state.
02:FD34   8   8   LDA $0A
02:FD36   8   8   CMP #$37
02:FD38   8   8   BNE $02:FD3E      ; ID $2B skips the other family flag write.
02:FD3A   8   8   LDA #$88
02:FD3C   8   8   STA $00
02:FD3E   8   8   REP #$30
02:FD40  16  16   LDA $0B
02:FD42  16  16   AND #$007F        ; Low seven subtype bits select the request.
02:FD45  16  16   TAY
02:FD46  16  16   SEP #$20
02:FD48   8  16   LDA #$00
02:FD4A   8  16   XBA
02:FD4B   8  16   LDA $11
02:FD4D   8  16   BIT #$0F
02:FD4F   8  16   BNE $02:FD5D      ; A nonzero low nibble bypasses the attribute lookup.
02:FD51   8  16   AND #$71
02:FD53   8  16   STA $11
02:FD55   8  16   LDA $7F8300,X
02:FD59   8  16   AND #$0F
02:FD5B   8  16   TSB $11           ; Merge the resource nibble.
02:FD5D   8  16   TYA
02:FD5E   8  16   JSL $04B967       ; Request selector 5 or 6. The service restores X16.
02:FD62   8  16   STZ $10           ; Reset the flicker counter.
02:FD64   8  16   REP #$20
02:FD66  16  16   BIT $0A
02:FD68  16  16   BMI $02:FD89      ; Word BIT tests bit 7 of subtype at +$0B. Both emitted values continue.
02:FD6A  16  16   LDA #$0030
02:FD6D  16  16   STA $1E           ; Set acceleration to $0030.
02:FD6F  16  16   JSL $04BE35       ; First independent random result.
02:FD73  16  16   AND #$000E        ; Mask to eight even offsets 0 through 14.
02:FD76  16  16   TAX
02:FD77  16  16   LDA $DAE6,X
02:FD7A  16  16   STA $1A           ; Save the selected signed X speed.
02:FD7C  16  16   JSL $04BE35       ; Second random result.
02:FD80  16  16   AND #$000E
02:FD83  16  16   TAX
02:FD84  16  16   LDA $DAF6,X
02:FD87  16  16   STA $1C           ; Save the selected signed Y speed.
02:FD89  16  16   TDC
02:FD8A  16  16   SEC
02:FD8B  16  16   SBC #$1818        ; Subtract the first secondary slot address.
02:FD8E  16  16   SEP #$20
02:FD90   8  16   AND #$20
02:FD92   8  16   STA $0B           ; Replace the subtype with the slot offset bit $20. Indices remain wide on this return.
02:FD94   8  16   RTL
```

### 02:FD95

Evaluate fragment flags and retirement before motion.

```asm
; Source    M   X   Instruction       Interpretation
02:FD95   8   8   LDA $1E
02:FD97   8   8   BEQ $02:FDA1      ; Zero acceleration low byte selects the flag path.
02:FD99   8   8   LDA $1D
02:FD9B   8   8   BMI $02:FDA1      ; Negative vertical speed selects it too.
02:FD9D   8   8   ORA $1C
02:FD9F   8   8   BNE $02:FDAB      ; Positive nonzero speed bypasses the flag write.
02:FDA1   8   8   LDA $0A
02:FDA3   8   8   CMP #$37
02:FDA5   8   8   BEQ $02:FDAB      ; ID $37 bypasses this write.
02:FDA7   8   8   LDA #$40
02:FDA9   8   8   TSB $00           ; Set bit 6 on ID $2B.
02:FDAB   8   8   REP #$20
02:FDAD  16   8   LDA $0C
02:FDAF  16   8   BEQ $02:FDC2      ; Zero +$0C disables the Y clamp. The producer itself does not initialize that slot word.
02:FDB1  16   8   CMP $08
02:FDB3  16   8   BCS $02:FDC2      ; Unsigned limit at least current Y skips the clamp.
02:FDB5  16   8   STA $08           ; Replace Y with the limit.
02:FDB7  16   8   STZ $0C           ; Consume the limit.
02:FDB9  16   8   LDA $1C
02:FDBB  16   8   EOR #$FFFF
02:FDBE  16   8   INC A
02:FDBF  16   8   LSR A
02:FDC0  16   8   STA $1C           ; Store a logical right shift of the negated speed.
02:FDC2  16   8   SEP #$20
02:FDC4   8   8   INC $10           ; Advance the flicker counter.
02:FDC6   8   8   JSL $02D58A       ; Check the 64-pixel margin before integration.
02:FDCA   8   8   BCC $02:FDD9      ; Carry clear continues.
02:FDCC   8   8   LDA $0A
02:FDCE   8   8   CMP #$37
02:FDD0   8   8   BNE $02:FDD5      ; ID $2B skips the separate family counter.
02:FDD2   8   8   DEC $0A82
02:FDD5   8   8   JML $02D928       ; Retire the fragment without a source write.
```

### 02:FDD9

Move surviving fragments and alternate by slot.

```asm
; Source    M   X   Instruction       Interpretation
02:FDD9   8   8   JSL $02D6F8       ; Apply acceleration and integrate.
02:FDDD   8   8   JSL $04B94A       ; Advance animation.
02:FDE1   8   8   LDA $10
02:FDE3   8   8   LSR A             ; Shift counter bit 0 into carry.
02:FDE4   8   8   LDX $0B
02:FDE6   8   8   BEQ $02:FDEC      ; Even slot indices use the opposite parity branch.
02:FDE8   8   8   BCS $02:FDF2      ; Odd slot indices skip odd counts.
02:FDEA   8   8   BRA $02:FDEE      ; Submit on even counts for odd slots.
```

### 02:FDEC

Alternate even slots.

```asm
; Source    M   X   Instruction       Interpretation
02:FDEC   8   8   BCC $02:FDF2      ; Even slots skip even counts.
```

### 02:FDEE

Submit a surviving fragment.

```asm
; Source    M   X   Instruction       Interpretation
02:FDEE   8   8   JML $02D636       ; Tail-call the draw check.
```

### 02:FDF2

Skip presentation only.

```asm
; Source    M   X   Instruction       Interpretation
02:FDF2   8   8   RTL               ; Motion and animation already ran.
```

## Sources

- `docs/enemies/native/review/X3-MudPourer.md`
- `XSharp.Enemies.X3/Enemies/Functional/MudPourer.cs`
- `XSharp.Enemies.X3/Enemies/Functional/MudPourerEffect.cs`
- `XSharp.Tests/X3MudPourerReviewTests.cs`
- `XSharp/Engine/Players/X3BusterControl.cs`
- `docs/levels/native-spatial-triggers.md`
- `XSharp/Engine/Entities/Objects/RideArmorStation.cs`
- `docs/levels/entity-proximity-activation.md`
- `XSharp.LevelSandbox/Assets/Levels/X3/07.xlevel`

## Open questions

- Static code and placement review only. No live execution, frame rendering, save or gameplay parity was tested. The bank-$06 data reads use the inherited DBR. The controller does not establish that bank itself.
- The stage 07 pair fits one horizontal admission band, for example camera Y = 1160 admits Y in [1128,1416). Camera access to that configuration, simultaneous activation and pointer replacement in a live run remain unverified. The shared word has other writers. Slot reuse can change which occupant is tested.
- MudPourerEffect keeps one managed owner for each drip and kills a puddle when its body disappears or stops spreading. Native puddle code checks only the retained slot byte +$3B for value 2. Early body retirement via $02:D917 clears +0, +2 and +$0E words, leaving +$3B untouched. Later slot reuse and other cleanup need runtime verification.
- The ordinary cycle never directly selects the shared outer reaction services. Fragment slot reuse and unrelated ID $37 behavior remain outside the conclusions. No hostile projectile launch was found in the reviewed cycle.
- The two shared outer service states and the shared fragment motion beyond its setup are not treated as ordinary Mud Pourer transitions. No hostile projectile launch was found in the reviewed cycle.

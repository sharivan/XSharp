# X3 — Gravity Beetle stage falling platform segments

X3 USA, SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Family 3 ID $25 creates a sequence in the $80:F8D8 pool, ID $10. The two parent tuples in decimal (stage, index, type, ID, parameter, X, Y) are (3,92,3,37,6,5008,1472) and (3,94,3,37,6,5264,1504). Each requests six segments one at a time, 32 pixels apart, at Y minus one. The first waits for the player to move strictly beyond its X coordinate. Later segments wait 48 active updates. Each signals the parent at launch and requests one map patch on the next falling update. Contact can carry both coordinate pairs. The controller tests an 80-pixel drop before integration and clears the slot on a later visit. This platform interpretation follows movement, map and contact code. The pool alone does not establish a damaging attack.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Regular $25 direct page | +$01 | 1 | Even primary state. Common initialization sets two before allocation. A request after the last spawn selects four. | `07:E322`, `02:E17D`, `07:E34D`, `07:E38A` |
| Regular $25 direct page | +$02 | 1 | Request byte. A child stores two via its owner link at launch. The parent consumes this even if allocation fails. | `07:E338`, `07:E36E`, `07:E385`, `05:CCFE` |
| Regular $25 direct page | +$0B | 1 | Unmasked original count copied into each child. Six at both stage 03 placements. | `07:E33A`, `07:E3AC` |
| Regular $25 direct page | +$34 | 2 | Unsigned horizontal placement offset. Successful spawns use offsets 0, 32, 64, 96, 128 and 160 pixels. | `07:E340`, `07:E3BB`, `07:E3D3` |
| Regular $25 direct page | +$36 | 1 | Remaining count. Passed to the child before the decrement on success. | `07:E33C`, `07:E37E`, `07:E3B1`, `07:E3D7` |
| Pool $10 direct page | +$00 | 1 | Claimed by incrementing the free byte. Initialization sets bit six. Ordinary scanning requires a nonzero byte. | `07:E395`, `05:CC60`, `80:DC61`, `02:D935` |
| Pool $10 direct page | +$01 | 1 | Even primary offset. Normal progression is zero, two, four. | `05:CC42`, `05:CC64`, `05:CD21` |
| Pool $10 direct page | +$02 | 1 | Even falling sequence offset. Zero waits on X, two waits on timer, four falls. | `05:CC66`, `05:CC8B`, `05:CCAC`, `05:CD09` |
| Pool $10 direct page | +$04 | 3 | Fraction and integer X word. Constructor writes only the integer word. The first trigger compares it with $09DD. | `07:E3BD`, `05:CCE9`, `02:D795`, `02:D7A2` |
| Pool $10 direct page | +$07 | 3 | Fraction and integer Y word. Starts one pixel above the parent. The constructor does not initialize the fraction. | `07:E3C6`, `05:CC70`, `05:CD2B`, `02:D7AB`, `02:D7BE` |
| Pool $10 direct page | +$0A | 1 | Selector local to $80:F8D8. The parent creates $10 here. | `07:E39A`, `80:DCB9` |
| Pool $10 direct page | +$0B | 1 | Total count. Equality with +$36 identifies the leading segment. | `07:E3AE`, `05:CC85`, `05:CD59` |
| Pool $10 direct page | +$12 | 1 | Queue selector four. Falling updates can append this slot to the $07C0 list. | `05:CC58`, `02:D663`, `02:D6C5` |
| Pool $10 direct page | +$1A | 6 | Signed 8.8 horizontal and upward velocity words followed by signed vertical and horizontal acceleration bytes. The launch subtracts $40 from upward velocity each step. | `05:CC74`, `05:CC76`, `05:CC7F`, `05:CC81`, `05:CD05`, `02:D7D9`, `02:D7EF` |
| Pool $10 direct page | +$22 | 4 | Two old integer coordinate words captured on the ordinary scan and consumed by both carry routines. | `80:DCAD`, `80:DCB1`, `04:C085`, `04:C091`, `04:C0A4`, `04:C0B0` |
| Pool $10 direct page | +$2C | 2 | Contact word. Each pass initializes only the low byte to $80. A vertical response sets bit zero by word TSB. | `05:CCB3`, `05:CCBF`, `04:C021`, `05:CCC9`, `02:D93B` |
| Pool $10 direct page | +$30 | 1 | Separate exceptional countdown initialized to one. | `05:CC5C`, `05:CC98` |
| Pool $10 direct page | +$34 | 1 | Successor delay. Predecrement from $30 releases the segment on update 48. | `05:CC6A`, `05:CCF4` |
| Pool $10 direct page | +$35 | 1 | Saved low contact byte from the first pass. Either pass can authorize both transfers. | `05:CCBB`, `05:CCCE` |
| Pool $10 direct page | +$36 | 1 | Remaining count including this segment. In a complete six-piece sequence, counts six through one choose patch IDs 0, 1, 1, 1, 1, 2. | `07:E3B3`, `05:CC83`, `05:CD57` |
| Pool $10 direct page | +$37 | 2 | Initial integer Y word retained for the displacement test. | `05:CC72`, `05:CD28` |
| Pool $10 direct page | +$39 | 1 | Patch latch set once on the first falling substate visit. | `05:CC6C`, `05:CD10`, `05:CD14` |
| Pool $10 direct page | +$3E | 2 | Parent direct-page address copied from D. Used as an absolute indexed WRAM base with a word index. | `07:E3CA`, `05:CCFA`, `05:CCFE` |
| Low WRAM scratch | $002C | 4 | Integer patch X and Y words. The absolute addresses are distinct from segment direct-page contact flags. | `05:CD46`, `05:CD4F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F8F8` | `89 F9` | `80` | `80:F989` | `80:DCBD` | Bridge selected by the two-byte entry in bank $80. |
| `80:F98A` | `42 CC 05` | encoded | `05:CC42` | `80:F989` | Long operand of the bridge JSL. |
| `80:FA79` | `C0 FB` | `80` | `80:FBC0` | `80:DD24` | Family 3 selector $25 in the $FA2F word directory. |
| `80:FBC1` | `22 E3 07` | encoded | `07:E322` | `80:FBC0` | Parent controller address. |
| `07:E328` | `34 E3` | `07` | `07:E334` | `07:E324` | Byte offset $00. Start the sequence. |
| `07:E32A` | `6E E3` | `07` | `07:E36E` | `07:E324` | Byte offset $02. Wait for the next request. |
| `07:E32C` | `78 E3` | `07` | `07:E378` | `07:E324` | Byte offset $04. Remove the parent. |
| `07:E32E` | `50 E3` | `07` | `07:E350` | `07:E324` | Byte offset $06. Resume normal state. |
| `07:E330` | `63 E3` | `07` | `07:E363` | `07:E324` | Byte offset $08. Second resume path. |
| `07:E332` | `69 E3` | `07` | `07:E369` | `07:E324` | Byte offset $0A. Shared exceptional handler. |
| `07:E335` | `5C E1 02` | encoded | `02:E15C` | `07:E334` | Common regular actor initialization before the first request. |
| `07:E374` | `7D E3` | `07` | `07:E37D` | `07:E370` | Byte offset $00. Wait without polling the pool. |
| `07:E376` | `7E E3` | `07` | `07:E37E` | `07:E370` | Byte offset $02. Consume one child request. |
| `07:E347` | `8D E3` | `07` | `07:E38D` | `07:E346` | Initial allocation. |
| `07:E383` | `8D E3` | `07` | `07:E38D` | `07:E382` | Requested follow-up allocation. |
| `07:E390` | `DE D8 02` | encoded | `02:D8DE` | `07:E38F` | Eight-slot allocator with a 16-bit result index. |
| `05:CC48` | `54 CC` | `05` | `05:CC54` | `05:CC44` | Byte offset $00. Initialize a segment. |
| `05:CC4A` | `AC CC` | `05` | `05:CCAC` | `05:CC44` | Byte offset $02. Process substate, contacts and motion. |
| `05:CC4C` | `E2 CC` | `05` | `05:CCE2` | `05:CC44` | Byte offset $04. Release slot. |
| `05:CC4E` | `94 CC` | `05` | `05:CC94` | `05:CC44` | Byte offset $06. Exceptional countdown. |
| `05:CC50` | `A1 CC` | `05` | `05:CCA1` | `05:CC44` | Byte offset $08. Resume processing. |
| `05:CC52` | `A7 CC` | `05` | `05:CCA7` | `05:CC44` | Byte offset $0A. Common exceptional service. |
| `05:CCDC` | `E7 CC` | `05` | `05:CCE7` | `05:CCAE` | Byte offset $00. First segment position gate. |
| `05:CCDE` | `F4 CC` | `05` | `05:CCF4` | `05:CCAE` | Byte offset $02. Successor timer gate. |
| `05:CCE0` | `0C CD` | `05` | `05:CD0C` | `05:CCAE` | Byte offset $04. Falling segment. |
| `05:CC90` | `67 B9 04` | encoded | `04:B967` | `05:CC8F` | Initialize selector zero. |
| `05:CCB6` | `AE BF 04` | encoded | `04:BFAE` | `05:CCB5` | First contact pass. |
| `05:CCC2` | `72 BF 04` | encoded | `04:BF72` | `05:CCC1` | Second contact pass. |
| `05:CCC6` | `C2 D7 02` | encoded | `02:D7C2` | `05:CCC5` | Motion step. |
| `05:CCD4` | `7F C0 04` | encoded | `04:C07F` | `05:CCD3` | Carry $09D8. |
| `05:CCD8` | `9E C0 04` | encoded | `04:C09E` | `05:CCD7` | Carry $0CC8. |
| `05:CCE3` | `33 D9 02` | encoded | `02:D933` | `05:CCE2` | Release this segment. |
| `05:CD0D` | `36 D6 02` | encoded | `02:D636` | `05:CD0C` | Check the viewport. |
| `05:CD17` | `3E CD` | `05` | `05:CD3E` | `05:CD16` | Select a patch. |
| `05:CD1A` | `26 CD` | `05` | `05:CD26` | `05:CD19` | Check displacement. |
| `05:CD6C` | `11 C4 02` | encoded | `02:C411` | `05:CD6B` | Resolve the map patch. |
| `05:E77B` | `D5 EA` | `05` | `05:EAD5` | `02:C433` | Stage 03 patch selector 0. The lookup and indirect read use data bank $05. |
| `05:E77D` | `E5 EA` | `05` | `05:EAE5` | `02:C433` | Stage 03 patch selector 1. The lookup and indirect read use data bank $05. |
| `05:E77F` | `F5 EA` | `05` | `05:EAF5` | `02:C433` | Stage 03 patch selector 2. The lookup and indirect read use data bank $05. |
| `02:D670` | `B9 D6` | `02` | `02:D6B9` | `02:D669` | Queue offset four in the $D66C directory. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DCB9

Dispatch with byte A and X using the local record ID.

```asm
; Source    M   X   Instruction       Interpretation
80:DCB9   8   8   LDA $0A           ; Read the selector from actor direct page.
80:DCBB   8   8   ASL A             ; Double the byte for the word directory.
80:DCBC   8   8   TAX
80:DCBD   8   8   JMP ($F8D8,X)     ; ID $10 selects the program-bank word at $80:F8F8.
```

### 80:F989

Bridge from the bank $80 scan.

```asm
; Source    M   X   Instruction       Interpretation
80:F989   8   8   JSL $05CC42       ; Call the assigned long controller address with D at the actor.
80:F98D   8   8   RTS               ; Return to the scanner. RTS does not depend on widths left by the controller.
```

### 80:DC59

Ordinary pool pass over eight $40-byte records.

```asm
; Source    M   X   Instruction       Interpretation
80:DC59   8   8   REP #$20
80:DC5B  16   8   LDA #$1318        ; First record at $1318.
80:DC5E  16   8   TCD               ; D selects the current slot.
80:DC5F  16   8   SEP #$30          ; The dispatch path uses byte A and X.
80:DC61   8   8   LDA $00
80:DC63   8   8   BEQ $80:DC68      ; Skip idle records.
80:DC65   8   8   JSR $DCA9         ; Capture integer coordinates before calling the controller.
80:DC68   8   8   LDA $1F26
80:DC6B   8   8   BNE $80:DC96      ; A nonzero mode byte switches to the alternate advance logic.
80:DC6D   8   8   REP #$21
80:DC6F  16   8   TDC
80:DC70  16   8   ADC #$0040
80:DC73  16   8   CMP #$1518
80:DC76  16   8   BCC $80:DC5E      ; Stop before $1518.
80:DC78  16   8   SEP #$30
80:DC7A   8   8   RTS
```

### 80:DC7B

Alternate pass for records flagged in bit 7.

```asm
; Source    M   X   Instruction       Interpretation
80:DC7B   8   8   REP #$20
80:DC7D  16   8   LDA #$1318
80:DC80  16   8   TCD
80:DC81  16   8   SEP #$30
80:DC83   8   8   LDA $00
80:DC85   8   8   BEQ $80:DC96      ; Skip empty records.
80:DC87   8   8   BPL $80:DC8E      ; A positive active byte bypasses the controller.
80:DC89   8   8   JSR $DCB3         ; Negative records dispatch without the ordinary coordinate snapshot.
80:DC8C   8   8   BRA $80:DC96
```

### 80:DC8E

Conditional queue pass and mode check.

```asm
; Source    M   X   Instruction       Interpretation
80:DC8E   8   8   LDA $0E
80:DC90   8   8   BPL $80:DC96      ; Only a negative queue byte requests this service.
80:DC92   8   8   JSL $02D636
80:DC96   8   8   LDA $1F26
80:DC99   8   8   BEQ $80:DC68      ; Return to ordinary advance if the mode cleared.
80:DC9B   8   8   REP #$21
80:DC9D  16   8   TDC
80:DC9E  16   8   ADC #$0040
80:DCA1  16   8   CMP #$1518
80:DCA4  16   8   BCC $80:DC80      ; Otherwise continue in alternate mode.
80:DCA6  16   8   SEP #$30
80:DCA8   8   8   RTS
```

### 80:DCA9

Ordinary entry saves two words. The common entry clears bit 7 of +$0E.

```asm
; Source    M   X   Instruction       Interpretation
80:DCA9   8   8   REP #$20
80:DCAB  16   8   LDA $05
80:DCAD  16   8   STA $22           ; Keep old integer X.
80:DCAF  16   8   LDA $08
80:DCB1  16   8   STA $24           ; Keep old integer Y.
80:DCB3  16   8   SEP #$20
80:DCB5   8   8   LDA #$80
80:DCB7   8   8   TRB $0E           ; Fall through to the local ID dispatch.
```

### 80:DD20

Regular parent directory uses family 3 and a different base.

```asm
; Source    M   X   Instruction       Interpretation
80:DD20   8   8   LDA $0A
80:DD22   8   8   ASL A             ; Double the local ID.
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; ID $25 selects $80:FA79.
```

### 80:FBC0

Parent bridge for the two stage 03 records.

```asm
; Source    M   X   Instruction       Interpretation
80:FBC0   8   8   JSL $07E322       ; Enter the regular actor with byte A and X.
80:FBC4   8   8   RTS               ; Return to the regular scanner.
```

### 07:E322

Parent primary dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:E322   8   8   LDX $01           ; Read the even state offset.
07:E324   8   8   JSR ($E328,X)     ; Call through six bank $07 words.
07:E327   8   8   RTL
```

### 07:E334

Set up the first segment. The common initializer already sets +$01 to two.

```asm
; Source    M   X   Instruction       Interpretation
07:E334   8   8   JSL $02E15C       ; Initialize the regular slot. This call returns in byte mode.
07:E338   8   8   STZ $02           ; Start with no request.
07:E33A   8   8   LDA $0B
07:E33C   8   8   STA $36           ; Copy the placement parameter verbatim. Both observed values are six.
07:E33E   8   8   REP #$20
07:E340  16   8   STZ $34           ; Initial horizontal offset is zero.
07:E342  16   8   STZ $3E           ; Clear the link word on the parent.
07:E344  16   8   SEP #$20
07:E346   8   8   JSR $E38D         ; Attempt one immediate allocation.
07:E349   8   8   BNE $07:E34F      ; Failure skips the redundant write of state two. It does not restore state zero.
07:E34B   8   8   LDA #$02
07:E34D   8   8   STA $01           ; The success path keeps the active state.
07:E34F   8   8   RTS
```

### 02:E15C

Regular initialization also determines the failure state.

```asm
; Source    M   X   Instruction       Interpretation
02:E15C   8   8   REP #$30
02:E15E  16  16   STZ $30
02:E160  16  16   LDA $0A
02:E162  16  16   AND #$00FF        ; Mask the ID, decrement and multiply by five.
02:E165  16  16   DEC A
02:E166  16  16   STA $0000
02:E169  16  16   ASL A
02:E16A  16  16   ASL A
02:E16B  16  16   CLC
02:E16C  16  16   ADC $0000
02:E16F  16  16   STA $0000
02:E172  16  16   TAX
02:E173  16  16   STZ $1A           ; Zero both speed words and the two acceleration bytes.
02:E175  16  16   STZ $1C
02:E177  16  16   STZ $1E
02:E179  16  16   SEP #$20
02:E17B   8  16   LDA #$02
02:E17D   8  16   STA $01           ; Active state is set before the caller can fail.
02:E17F   8  16   LDA $E290,X
02:E182   8  16   STA $26
02:E184   8  16   LDA $E291,X
02:E187   8  16   STA $27
02:E189   8  16   LDA $E292,X
02:E18C   8  16   STA $28
02:E18E   8  16   LDA $E28E,X
02:E191   8  16   STA $16           ; Copy the definition selector.
02:E193   8  16   LDA $E28F,X
02:E196   8  16   XBA
02:E197   8  16   LDA #$00
02:E199   8  16   XBA
02:E19A   8  16   TAX
02:E19B   8  16   LDA $7F8200,X
02:E19F   8  16   STA $18           ; Set the first inherited attribute.
02:E1A1   8  16   LDA $7F8300,X
02:E1A5   8  16   STA $11           ; Set the other inherited attribute.
02:E1A7   8  16   STZ $10
02:E1A9   8  16   SEP #$30          ; Return A and indexes to byte width.
02:E1AB   8   8   RTL
```

### 07:E350

First resume path.

```asm
; Source    M   X   Instruction       Interpretation
07:E350   8   8   LDA #$02
07:E352   8   8   STA $01           ; Restore normal state.
07:E354   8   8   BRA $07:E36E      ; Share the request dispatch.
```

### 07:E363

Second resume path.

```asm
; Source    M   X   Instruction       Interpretation
07:E363   8   8   LDA #$02
07:E365   8   8   STA $01           ; Restore normal state.
07:E367   8   8   BRA $07:E36E      ; Continue on this update.
```

### 07:E369

Exceptional parent route.

```asm
; Source    M   X   Instruction       Interpretation
07:E369   8   8   JSL $02DDF6       ; Delegate to shared handling.
07:E36D   8   8   RTS
```

### 07:E36E

Parent request dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:E36E   8   8   LDX $02
07:E370   8   8   JSR ($E374,X)     ; Use the byte offset written by the last child.
07:E373   8   8   RTS
```

### 07:E378

Parent removal.

```asm
; Source    M   X   Instruction       Interpretation
07:E378   8   8   JSL $02D928       ; Common regular cleanup.
07:E37C   8   8   RTS
```

### 07:E37D

Idle parent.

```asm
; Source    M   X   Instruction       Interpretation
07:E37D   8   8   RTS               ; No automatic spawn attempt.
```

### 07:E37E

Spawn another segment if any remain.

```asm
; Source    M   X   Instruction       Interpretation
07:E37E   8   8   LDA $36
07:E380   8   8   BEQ $07:E388      ; Zero means the last child has signalled.
07:E382   8   8   JSR $E38D         ; Otherwise try once.
07:E385   8   8   STZ $02           ; Clear the request even after failure.
07:E387   8   8   RTS
```

### 07:E388

Schedule parent cleanup.

```asm
; Source    M   X   Instruction       Interpretation
07:E388   8   8   LDA #$04
07:E38A   8   8   STA $01           ; State four will release the parent on the next dispatch.
07:E38C   8   8   RTS
```

### 07:E38D

Create one segment and advance the parent cursor only on success.

```asm
; Source    M   X   Instruction       Interpretation
07:E38D   8   8   REP #$10          ; Use a word index for the new slot.
07:E38F   8  16   JSL $02D8DE       ; Search the $1318 pool.
07:E393   8  16   BNE $07:E3DB      ; Nonzero result returns immediately with the failure flags intact.
07:E395   8  16   INC $0000,X       ; Claim the empty record.
07:E398   8  16   LDA #$10
07:E39A   8  16   STA $000A,X       ; Set local selector $10.
07:E39D   8  16   LDA $18
07:E39F   8  16   STA $0018,X       ; Inherit +$18, +$16 and +$11.
07:E3A2   8  16   LDA $16
07:E3A4   8  16   STA $0016,X
07:E3A7   8  16   LDA $11
07:E3A9   8  16   STA $0011,X
07:E3AC   8  16   LDA $0B
07:E3AE   8  16   STA $000B,X       ; Preserve the total count.
07:E3B1   8  16   LDA $36
07:E3B3   8  16   STA $0036,X       ; Also pass the count before decrement.
07:E3B6   8  16   REP #$20
07:E3B8  16  16   LDA $05
07:E3BA  16  16   CLC
07:E3BB  16  16   ADC $34
07:E3BD  16  16   STA $0005,X       ; Parent X plus the current horizontal offset.
07:E3C0  16  16   LDA $08
07:E3C2  16  16   SEC
07:E3C3  16  16   SBC #$0001
07:E3C6  16  16   STA $0008,X       ; One pixel above parent Y.
07:E3C9  16  16   TDC
07:E3CA  16  16   STA $003E,X       ; The parent direct page becomes a 16-bit link.
07:E3CD  16  16   LDA $34
07:E3CF  16  16   CLC
07:E3D0  16  16   ADC #$0020
07:E3D3  16  16   STA $34           ; Advance the horizontal offset by 32 pixels.
07:E3D5  16  16   SEP #$30
07:E3D7   8   8   DEC $36           ; One fewer segment remains.
07:E3D9   8   8   LDA #$00          ; Return success with Z set.
07:E3DB   8   8   SEP #$10          ; Restore byte indexes on both exits.
07:E3DD   8   8   RTS
```

### 02:D8DE

Allocation search.

```asm
; Source    M   X   Instruction       Interpretation
02:D8DE   8  16   REP #$30
02:D8E0  16  16   LDX #$1318
02:D8E3  16  16   LDA $0000,X       ; Require the whole status and state word to be zero.
02:D8E6  16  16   BEQ $02:D8F8      ; Use the first free entry.
02:D8E8  16  16   TXA
02:D8E9  16  16   CLC
02:D8EA  16  16   ADC #$0040        ; Skip $40 bytes.
02:D8ED  16  16   TAX
02:D8EE  16  16   CPX #$1518
02:D8F1  16  16   BCC $02:D8E3      ; End before $1518.
02:D8F3  16  16   SEP #$20
02:D8F5   8  16   LDA #$01          ; Return one on exhaustion.
02:D8F7   8  16   RTL
```

### 02:D8F8

Allocation success leaves X wide.

```asm
; Source    M   X   Instruction       Interpretation
02:D8F8  16  16   SEP #$20
02:D8FA   8  16   LDA #$03
02:D8FC   8  16   STA $0028,X       ; Seed +$28 with three.
02:D8FF   8  16   SEP #$22          ; Set Z explicitly for the caller.
02:D901   8  16   RTL
```

### 02:D928

Parent cleanup service.

```asm
; Source    M   X   Instruction       Interpretation
02:D928   8   8   REP #$20
02:D92A  16   8   STZ $00           ; Release the record and reset the state word.
02:D92C  16   8   STZ $02
02:D92E  16   8   STZ $0E           ; Reset queue flags.
02:D930  16   8   SEP #$20
02:D932   8   8   RTL
```

### 05:CC42

Segment primary dispatch. The bridge enters with byte registers.

```asm
; Source    M   X   Instruction       Interpretation
05:CC42   8   8   LDX $01           ; Use +$01 directly as an even offset.
05:CC44   8   8   JSR ($CC48,X)     ; Call a bank $05 handler.
05:CC47   8   8   RTL               ; Return to the bridge.
```

### 05:CC54

First segment and successors use the same constructor.

```asm
; Source    M   X   Instruction       Interpretation
05:CC54   8   8   SEP #$20
05:CC56   8   8   LDA #$04
05:CC58   8   8   STA $12           ; Use queue offset four.
05:CC5A   8   8   LDA #$01
05:CC5C   8   8   STA $30           ; Seed the exceptional countdown with one.
05:CC5E   8   8   LDA #$40
05:CC60   8   8   TSB $00           ; Set status bit 6 without clearing the allocation bit.
05:CC62   8   8   LDA #$02
05:CC64   8   8   STA $01           ; Next primary state is two.
05:CC66   8   8   STZ $02           ; Default to the X threshold.
05:CC68   8   8   LDA #$30
05:CC6A   8   8   STA $34           ; Load a separate 48-update delay.
05:CC6C   8   8   STZ $39           ; Permit one map request.
05:CC6E   8   8   REP #$20
05:CC70  16   8   LDA $08
05:CC72  16   8   STA $37           ; Remember initial integer Y.
05:CC74  16   8   STZ $1A           ; Clear both motion words.
05:CC76  16   8   STZ $1C
05:CC78  16   8   LDA #$D2BD
05:CC7B  16   8   STA $20           ; Install the common $D2BD descriptor value.
05:CC7D  16   8   SEP #$20
05:CC7F   8   8   STZ $1F
05:CC81   8   8   STZ $1E           ; Clear vertical acceleration after horizontal acceleration.
05:CC83   8   8   LDA $36
05:CC85   8   8   CMP $0B
05:CC87   8   8   BEQ $05:CC8D      ; Only the first allocation sees remaining count equal to total.
05:CC89   8   8   LDA #$02
05:CC8B   8   8   STA $02           ; Later allocations start at the countdown.
05:CC8D   8   8   LDA #$00
05:CC8F   8   8   JSL $04B967       ; Initialize selector zero. No movement on this visit.
05:CC93   8   8   RTS
```

### 05:CC94

Exceptional countdown path.

```asm
; Source    M   X   Instruction       Interpretation
05:CC94   8   8   LDA $33
05:CC96   8   8   BMI $05:CC9C      ; A negative +$33 bypasses the timer.
05:CC98   8   8   DEC $30
05:CC9A   8   8   BNE $05:CCAC      ; If still counting, run ordinary logic without changing +$01.
05:CC9C   8   8   JSL $02DB3F       ; Delegate at zero or on the negative branch.
05:CCA0   8   8   RTS
```

### 05:CCA1

Resume normal operation.

```asm
; Source    M   X   Instruction       Interpretation
05:CCA1   8   8   LDA #$02
05:CCA3   8   8   STA $01           ; Store primary state two.
05:CCA5   8   8   BRA $05:CCAC      ; Continue immediately.
```

### 05:CCA7

Other exceptional state.

```asm
; Source    M   X   Instruction       Interpretation
05:CCA7   8   8   JSL $02DDF6       ; Delegate without ordinary motion here.
05:CCAB   8   8   RTS
```

### 05:CCAC

Active substate runs before two contact tests and unconditional integration.

```asm
; Source    M   X   Instruction       Interpretation
05:CCAC   8   8   LDX $02
05:CCAE   8   8   JSR ($CCDC,X)     ; Select by the even offset at +$02.
05:CCB1   8   8   LDA #$80
05:CCB3   8   8   STA $2C           ; Start the first contact latch at $80.
05:CCB5   8   8   JSL $04BFAE       ; Test the $09D8 record.
05:CCB9   8   8   LDA $2C
05:CCBB   8   8   STA $35           ; Keep the first result.
05:CCBD   8   8   LDA #$80
05:CCBF   8   8   STA $2C           ; Reset the second latch to $80.
05:CCC1   8   8   JSL $04BF72       ; Test the $0CC8 record.
05:CCC5   8   8   JSL $02D7C2       ; Step motion even on launch or when removal was just scheduled.
05:CCC9   8   8   LDA $2C
05:CCCB   8   8   LSR A
05:CCCC   8   8   BCS $05:CCD3      ; Second result bit zero set is sufficient.
05:CCCE   8   8   LDA $35
05:CCD0   8   8   LSR A
05:CCD1   8   8   BCC $05:CCDB      ; Skip both transfers only if both bit-zero tests failed.
05:CCD3   8   8   JSL $04C07F       ; Apply the integer movement delta to the first coordinate pair.
05:CCD7   8   8   JSL $04C09E       ; Apply the same delta to the second pair.
05:CCDB   8   8   RTS
```

### 05:CCE2

Removal entry.

```asm
; Source    M   X   Instruction       Interpretation
05:CCE2   8   8   JSL $02D933       ; Clear this pool record and its contact word.
05:CCE6   8   8   RTS
```

### 05:CCE7

First segment waits independently of contact.

```asm
; Source    M   X   Instruction       Interpretation
05:CCE7   8   8   REP #$20
05:CCE9  16   8   LDA $05
05:CCEB  16   8   SEC
05:CCEC  16   8   SBC $09DD         ; Subtract player integer X from segment integer X.
05:CCEF  16   8   SEP #$20
05:CCF1   8   8   BMI $05:CCF8      ; Use bit 15 of the difference. At ordinary stage positions only a strictly greater player X starts the fall. Equality waits.
05:CCF3   8   8   RTS
```

### 05:CCF4

Timed segments and common launch.

```asm
; Source    M   X   Instruction       Interpretation
05:CCF4   8   8   DEC $34           ; Decrement once per countdown update.
05:CCF6   8   8   BNE $05:CD0B      ; Wait until $30 reaches zero.
05:CCF8   8   8   REP #$10          ; Both launch paths widen indexes.
05:CCFA   8  16   LDX $3E           ; Fetch parent slot address.
05:CCFC   8  16   LDA #$02
05:CCFE   8  16   STA $0002,X       ; Signal the next allocation or termination through parent +$02.
05:CD01   8  16   SEP #$10
05:CD03   8   8   LDA #$40
05:CD05   8   8   STA $1E           ; Set acceleration $40 before this update integrates motion.
05:CD07   8   8   LDA #$04
05:CD09   8   8   STA $02           ; Select falling behavior for the next active dispatch.
05:CD0B   8   8   RTS
```

### 05:CD0C

Check visibility, map latch and distance in that order.

```asm
; Source    M   X   Instruction       Interpretation
05:CD0C   8   8   JSL $02D636       ; Queue before the motion step. Offscreen return does not end the fall.
05:CD10   8   8   LDA $39
05:CD12   8   8   BNE $05:CD19      ; Skip repeated patch requests.
05:CD14   8   8   INC $39           ; Latch before calling the map helper.
05:CD16   8   8   JSR $CD3E         ; Request one stage patch.
05:CD19   8   8   JSR $CD26         ; Test integer displacement before the next integration.
05:CD1C   8   8   BNE $05:CD1F      ; Nonzero schedules cleanup.
05:CD1E   8   8   RTS
```

### 05:CD1F

Mark terminal state and return to the active tail.

```asm
; Source    M   X   Instruction       Interpretation
05:CD1F   8   8   LDA #$04
05:CD21   8   8   STA $01           ; Set primary offset four.
05:CD23   8   8   STA $02           ; Leave the secondary offset at four.
05:CD25   8   8   RTS
```

### 05:CD26

Distance test uses a wrapping word.

```asm
; Source    M   X   Instruction       Interpretation
05:CD26   8   8   REP #$20
05:CD28  16   8   LDA $37
05:CD2A  16   8   SEC
05:CD2B  16   8   SBC $08           ; Origin minus current integer Y.
05:CD2D  16   8   EOR #$FFFF        ; Complement and increment to obtain current Y minus origin.
05:CD30  16   8   INC A
05:CD31  16   8   CMP #$0050        ; Threshold is 80 pixels.
05:CD34  16   8   SEP #$20
05:CD36   8   8   BPL $05:CD3B      ; Take the nonnegative subtraction result, including equality. No overflow correction is applied.
05:CD38   8   8   LDA #$00          ; Return zero below the threshold.
05:CD3A   8   8   RTS
```

### 05:CD3B

Terminal displacement.

```asm
; Source    M   X   Instruction       Interpretation
05:CD3B   8   8   LDA #$01          ; Return one to the caller.
05:CD3D   8   8   RTS
```

### 05:CD3E

Patch coordinates and default interior selection.

```asm
; Source    M   X   Instruction       Interpretation
05:CD3E   8   8   REP #$21
05:CD40  16   8   LDA $05
05:CD42  16   8   CLC
05:CD43  16   8   ADC #$FFF8
05:CD46  16   8   STA $002C         ; Absolute scratch X is segment X minus eight.
05:CD49  16   8   LDA $08
05:CD4B  16   8   CLC
05:CD4C  16   8   ADC #$FFE8
05:CD4F  16   8   STA $002E         ; Absolute scratch Y is current Y minus 24.
05:CD52  16   8   AND #$00FF
05:CD55  16   8   SEP #$20
05:CD57   8   8   LDA $36
05:CD59   8   8   CMP $0B
05:CD5B   8   8   BEQ $05:CD69      ; Remaining equals total on the leading segment.
05:CD5D   8   8   CMP #$01
05:CD5F   8   8   BEQ $05:CD65      ; Remaining equals one on the final segment.
05:CD61   8   8   LDA #$01          ; Interior pieces request selector one.
05:CD63   8   8   BRA $05:CD6B      ; Join the map service call.
```

### 05:CD65

Final piece.

```asm
; Source    M   X   Instruction       Interpretation
05:CD65   8   8   LDA #$02          ; Request selector two.
05:CD67   8   8   BRA $05:CD6B
```

### 05:CD69

Leading piece and common patch submission.

```asm
; Source    M   X   Instruction       Interpretation
05:CD69   8   8   LDA #$00          ; Request selector zero.
05:CD6B   8   8   JSL $02C411       ; Pass the selector to the stage map service.
05:CD6F   8   8   RTS
```

### 02:D933

Segment cleanup service.

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20
02:D935  16   8   STZ $00           ; Zero status and primary state.
02:D937  16   8   STZ $02           ; Reset both secondary state bytes.
02:D939  16   8   STZ $0E           ; Clear queue flags.
02:D93B  16   8   STZ $2C           ; Clear the contact word. Link and origin are not reset here.
02:D93D  16   8   SEP #$20
02:D93F   8   8   RTL
```

### 02:C411

Map service directory lookup for the observed stage.

```asm
; Source    M   X   Instruction       Interpretation
02:C411   8   8   PHP
02:C412   8   8   SEP #$30
02:C414   8   8   XBA
02:C415   8   8   LDA #$00
02:C417   8   8   XBA
02:C418   8   8   ASL A             ; Convert the patch selector into a byte offset in Y.
02:C419   8   8   TAY
02:C41A   8   8   PHD
02:C41B   8   8   PHB
02:C41C   8   8   LDA #$05
02:C41E   8   8   PHA
02:C41F   8   8   PLB               ; Data bank becomes $05.
02:C420   8   8   PEA $0000
02:C423   8   8   PLD               ; Use D zero for scratch words.
02:C424   8   8   REP #$31
02:C426  16  16   LDA $1FAE         ; Read the event stage, mask to a byte and double.
02:C429  16  16   AND #$00FF
02:C42C  16  16   ASL A
02:C42D  16  16   TAX
02:C42E  16  16   TYA
02:C42F  16  16   ADC $E739,X       ; Stage 03 uses the relative offset $0042 at $05:E73F.
02:C432  16  16   TAX
02:C433  16  16   LDA $E739,X       ; The second lookup uses $05:E739 plus $0042 plus twice the selector.
02:C436  16  16   STA $20           ; Store the patch word in scratch $20 for indirect access.
```

### 02:C438

Dereference the chosen patch through the bank $05 data register.

```asm
; Source    M   X   Instruction       Interpretation
02:C438  16  16   LDX #$5000
02:C43B  16  16   STX $1FE2
02:C43E  16  16   LDX $09C5
02:C441  16  16   STX $1FEE
02:C444  16  16   LDX #$0000
02:C447  16  16   LDA ($20)         ; Read the first word of the chosen patch.
02:C449  16  16   BNE $02:C44E      ; A nonzero word continues into patch processing.
02:C44B  16  16   JMP $C4EB         ; Skip processing for zero.
```

### 02:D636

Viewport test for the falling segment.

```asm
; Source    M   X   Instruction       Interpretation
02:D636   8   8   REP #$20
02:D638  16   8   SEC
02:D639  16   8   LDA $05
02:D63B  16   8   SBC $1E5D
02:D63E  16   8   CLC
02:D63F  16   8   ADC #$0020
02:D642  16   8   CMP #$0140
02:D645  16   8   BCS $02:D656      ; Reject an unsigned X difference biased by 32 at $0140 or above.
02:D647  16   8   SEC
02:D648  16   8   LDA $08
02:D64A  16   8   SBC $1E60
02:D64D  16   8   CLC
02:D64E  16   8   ADC #$0020
02:D651  16   8   CMP #$0120
02:D654  16   8   BCC $02:D65B      ; Accept a similarly biased Y difference below $0120.
02:D656  16   8   SEP #$20
02:D658   8   8   STZ $0E           ; Clear the queue byte outside the window.
02:D65A   8   8   RTL
```

### 02:D65B

Inside viewport.

```asm
; Source    M   X   Instruction       Interpretation
02:D65B  16   8   SEP #$20
02:D65D   8   8   LDA #$81
02:D65F   8   8   STA $0E           ; Set queue byte $81.
02:D661   8   8   SEP #$30
02:D663   8   8   LDX $12
02:D665   8   8   BPL $02:D669      ; Use nonnegative offsets directly. Negative selectors use $0A.
02:D667   8   8   LDX #$0A
02:D669   8   8   JMP ($D66C,X)     ; Segment +$12 equals four.
```

### 02:D6B9

Queue slot addresses at $07C0.

```asm
; Source    M   X   Instruction       Interpretation
02:D6B9   8   8   LDA $00EB
02:D6BC   8   8   CMP #$20
02:D6BE   8   8   BCS $02:D6CD      ; Do not append once 32 entries are queued.
02:D6C0   8   8   ASL A
02:D6C1   8   8   TAX
02:D6C2   8   8   REP #$20
02:D6C4  16   8   TDC
02:D6C5  16   8   STA $07C0,X       ; Store D at twice the count.
02:D6C8  16   8   SEP #$20
02:D6CA   8   8   INC $00EB         ; Advance count.
02:D6CD   8   8   RTL
```

### 04:BFAE

First contact test.

```asm
; Source    M   X   Instruction       Interpretation
04:BFAE   8   8   PHP
04:BFAF   8   8   SEP #$20
04:BFB1   8   8   REP #$10
04:BFB3   8  16   BIT $0CD3
04:BFB6   8  16   BVS $04:BFCD      ; Skip for $0CD3 bit 6.
04:BFB8   8  16   LDA $0A3C
04:BFBB   8  16   BNE $04:BFCD      ; Skip while $0A3C is nonzero.
04:BFBD   8  16   LDA $09FF
04:BFC0   8  16   AND #$7F
04:BFC2   8  16   BEQ $04:BFCD      ; Require nonzero low seven bits of $09FF.
04:BFC4   8  16   LDX #$09D8        ; Select record $09D8.
04:BFC7   8  16   JSL $04CC5C       ; Check for overlap.
04:BFCB   8  16   BCS $04:BFD0      ; On carry enter the common response after its PHP, reusing this saved status.
04:BFCD   8  16   PLP
```

### 04:BFCE

Return after restoring caller widths.

```asm
; Source    M   X   Instruction       Interpretation
04:BFCE   8   8   RTL               ; Return without the shared response.
```

### 04:BF72

Second contact test.

```asm
; Source    M   X   Instruction       Interpretation
04:BF72   8   8   PHP
04:BF73   8   8   SEP #$20
04:BF75   8   8   REP #$10
04:BF77   8  16   LDA $0CC8
04:BF7A   8  16   AND #$FF
04:BF7C   8  16   BEQ $04:BFAC      ; Require an active $0CC8 record.
04:BF7E   8  16   LDA $0CEF
04:BF81   8  16   AND #$7F
04:BF83   8  16   BEQ $04:BFAC      ; Require nonzero low seven bits of $0CEF.
04:BF85   8  16   LDX #$0CC8
04:BF88   8  16   REP #$20
04:BF8A  16  16   LDA $0CE8
04:BF8D  16  16   CLC
04:BF8E  16  16   ADC #$0005
04:BF91  16  16   STA $0CE8         ; Bias its +$20 word by five.
04:BF94  16  16   SEP #$20
04:BF96   8  16   JSL $04CC5C       ; Test overlap.
04:BF9A   8  16   BCC $04:BFA0      ; Bypass the response if carry is clear.
04:BF9C   8  16   JSL $04BFCF       ; Enter with a fresh saved status.
04:BFA0   8  16   REP #$20
04:BFA2  16  16   LDA $0CE8
04:BFA5  16  16   SEC
04:BFA6  16  16   SBC #$0005
04:BFA9  16  16   STA $0CE8         ; Undo the temporary bias.
04:BFAC  16  16   PLP
```

### 04:BFAD

Return with caller widths.

```asm
; Source    M   X   Instruction       Interpretation
04:BFAD   8   8   RTL               ; Continue to the motion step.
```

### 04:BFCF

Contact response for both passes. First pass arrives at $BFD0.

```asm
; Source    M   X   Instruction       Interpretation
04:BFCF   8  16   PHP
04:BFD0   8  16   REP #$20
04:BFD2  16  16   STX $0010         ; Keep the target address.
04:BFD5  16  16   TXY
04:BFD6  16  16   LDA $0005,Y
04:BFD9  16  16   SEC
04:BFDA  16  16   SBC $0022,Y
04:BFDD  16  16   STA $0008
04:BFE0  16  16   LDA $0006
04:BFE3  16  16   CMP #$0008
04:BFE6  16  16   BCC $04:C016      ; Unsigned scratch depth below eight selects the vertical response.
04:BFE8  16  16   LDX #$0002
04:BFEB  16  16   LDA $0004
04:BFEE  16  16   CMP #$0008
04:BFF1  16  16   BCC $04:BFF6      ; Clamp larger values to seven before decrementing.
04:BFF3  16  16   LDA #$0007
04:BFF6  16  16   DEC A
04:BFF7  16  16   LDY $0000
04:BFFA  16  16   BPL $04:C003      ; Use the sign of scratch $0000 to choose horizontal response direction.
04:BFFC  16  16   LDX #$0001
04:BFFF  16  16   EOR #$FFFF
04:C002  16  16   INC A
04:C003  16  16   LDY $0010
04:C006  16  16   CLC
04:C007  16  16   ADC $0005,Y
04:C00A  16  16   STA $0005,Y       ; Adjust target integer X.
04:C00D  16  16   TXA
04:C00E  16  16   ORA $002C,Y
04:C011  16  16   STA $002C,Y       ; Set target flag one or two. This path does not set bit zero of segment +$2C.
04:C014  16  16   BRA $04:C07D      ; Finish without a vertical adjustment.
```

### 04:C016

Vertical response with a negative relative Y word.

```asm
; Source    M   X   Instruction       Interpretation
04:C016  16  16   LDX #$0008
04:C019  16  16   LDY $0002
04:C01C  16  16   BPL $04:C046      ; Nonnegative scratch $0002 goes to the opposite side.
04:C01E  16  16   LDA #$0001
04:C021  16  16   TSB $2C           ; Set bit zero in the segment contact word. This enables both carry helpers.
04:C023  16  16   LDA $0010
04:C026  16  16   CMP #$09D8
04:C029  16  16   BNE $04:C031      ; The two extra resets apply only to $09D8.
04:C02B  16  16   STZ $0A7F
04:C02E  16  16   STZ $0A8C
04:C031  16  16   LDX #$0004        ; Mark target with bit two.
04:C034  16  16   LDA $0006
04:C037  16  16   CMP #$0004
04:C03A  16  16   BCC $04:C03F      ; Clamp the depth at three.
04:C03C  16  16   LDA #$0003
04:C03F  16  16   DEC A
04:C040  16  16   EOR #$FFFF
04:C043  16  16   INC A
04:C044  16  16   BRA $04:C06C      ; Share target Y adjustment.
```

### 04:C046

Opposite side and shared vertical adjustment.

```asm
; Source    M   X   Instruction       Interpretation
04:C046  16  16   SEP #$20
04:C048   8  16   LDA $2C
04:C04A   8  16   BMI $04:C05F      ; Both calls from this segment start with bit seven set, bypassing the special response.
04:C04C   8  16   LDY $0010
04:C04F   8  16   LDA $002B,Y
04:C052   8  16   BIT #$04
04:C054   8  16   BEQ $04:C05F      ; Otherwise require target +$2B bit two.
04:C056   8  16   LDA #$7F
04:C058   8  16   STA $09FE
04:C05B   8  16   JSL $04D06F       ; Special response for that additional condition.
04:C05F   8  16   REP #$20
04:C061  16  16   LDA $0006
04:C064  16  16   CMP #$0004
04:C067  16  16   BCC $04:C06C      ; Use at most three.
04:C069  16  16   LDA #$0003
04:C06C  16  16   LDY $0010
04:C06F  16  16   CLC
04:C070  16  16   ADC $0008,Y
04:C073  16  16   STA $0008,Y       ; Apply the signed correction to the selected target Y.
04:C076  16  16   TXA
04:C077  16  16   ORA $002C,Y
04:C07A  16  16   STA $002C,Y       ; Set target contact bits.
04:C07D  16  16   PLP
```

### 04:C07E

Exit contact response after PLP.

```asm
; Source    M   X   Instruction       Interpretation
04:C07E   8  16   RTL               ; Secondary response restores a word index. The direct first-pass route restores byte indexes. RTL works under either width.
```

### 02:D7C2

Acceleration step before position integration.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C2   8   8   PHP
02:D7C3   8   8   REP #$20
02:D7C5  16   8   SEC
02:D7C6  16   8   LDA $1E
02:D7C8  16   8   AND #$00FF
02:D7CB  16   8   BIT #$0080
02:D7CE  16   8   BEQ $02:D7D3      ; Sign-extend vertical acceleration.
02:D7D0  16   8   ORA #$FF00
02:D7D3  16   8   SBC $1C           ; Subtract the old velocity then negate. The new upward velocity is the old value minus signed +$1E.
02:D7D5  16   8   EOR #$FFFF
02:D7D8  16   8   INC A
02:D7D9  16   8   STA $1C           ; At launch this becomes $FFC0 from zero.
02:D7DB  16   8   SEC
02:D7DC  16   8   LDA $1F
02:D7DE  16   8   AND #$00FF
02:D7E1  16   8   BIT #$0080
02:D7E4  16   8   BEQ $02:D7E9      ; Sign-extend horizontal acceleration.
02:D7E6  16   8   ORA #$FF00
02:D7E9  16   8   SBC $1A
02:D7EB  16   8   EOR #$FFFF
02:D7EE  16   8   INC A
02:D7EF  16   8   STA $1A           ; Store horizontal velocity after the same subtraction rule.
02:D7F1  16   8   BRA $02:D78F      ; Join the integrator with status already saved.
```

### 02:D78F

Signed 8.8 velocities applied to 16.8 coordinates.

```asm
; Source    M   X   Instruction       Interpretation
02:D78F  16   8   REP #$21
02:D791  16   8   LDA $04
02:D793  16   8   ADC $1A
02:D795  16   8   STA $04           ; Add X velocity to the fraction and low integer byte.
02:D797  16   8   SEP #$20
02:D799   8   8   LDA #$00
02:D79B   8   8   BIT $1B
02:D79D   8   8   BPL $02:D7A0      ; Extend the sign through the upper integer byte with carry.
02:D79F   8   8   DEC A
02:D7A0   8   8   ADC $06
02:D7A2   8   8   STA $06
02:D7A4   8   8   REP #$20
02:D7A6  16   8   SEC
02:D7A7  16   8   LDA $07
02:D7A9  16   8   SBC $1C
02:D7AB  16   8   STA $07           ; Subtract upward velocity. A negative value increases Y.
02:D7AD  16   8   SEP #$20
02:D7AF   8   8   STZ $0000
02:D7B2   8   8   BIT $1D
02:D7B4   8   8   BPL $02:D7B9      ; Propagate sign and borrow to the top byte.
02:D7B6   8   8   DEC $0000
02:D7B9   8   8   LDA $09
02:D7BB   8   8   SBC $0000
02:D7BE   8   8   STA $09           ; For zero initial fraction and uninterrupted normal updates, n integrations displace Y by n times (n plus one) divided by eight pixels. Step 24 gives 75 and step 25 gives 81.25. The next pre-step check marks removal.
02:D7C0   8   8   PLP
```

### 02:D7C1

Return after restoring the segment widths.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C1   8   8   RTL               ; The caller next reads contact flags.
```

### 04:C07F

Carry the first target.

```asm
; Source    M   X   Instruction       Interpretation
04:C07F   8   8   PHP
04:C080   8   8   REP #$20
04:C082  16   8   LDA $05
04:C084  16   8   SEC
04:C085  16   8   SBC $22
04:C087  16   8   CLC
04:C088  16   8   ADC $09DD
04:C08B  16   8   STA $09DD         ; Add current segment X minus prior X to $09DD.
04:C08E  16   8   LDA $08
04:C090  16   8   SEC
04:C091  16   8   SBC $24
04:C093  16   8   CLC
04:C094  16   8   ADC $09E0
04:C097  16   8   STA $09E0         ; Add integer Y delta to $09E0.
04:C09A  16   8   SEP #$20
04:C09C   8   8   PLP
```

### 04:C09D

Return from first transfer.

```asm
; Source    M   X   Instruction       Interpretation
04:C09D   8   8   RTL               ; Second transfer follows.
```

### 04:C09E

Carry the second target.

```asm
; Source    M   X   Instruction       Interpretation
04:C09E   8   8   PHP
04:C09F   8   8   REP #$20
04:C0A1  16   8   LDA $05
04:C0A3  16   8   SEC
04:C0A4  16   8   SBC $22
04:C0A6  16   8   CLC
04:C0A7  16   8   ADC $0CCD
04:C0AA  16   8   STA $0CCD         ; Add the same X delta to $0CCD.
04:C0AD  16   8   LDA $08
04:C0AF  16   8   SEC
04:C0B0  16   8   SBC $24
04:C0B2  16   8   CLC
04:C0B3  16   8   ADC $0CD0
04:C0B6  16   8   STA $0CD0         ; Add the same Y delta to $0CD0.
04:C0B9  16   8   SEP #$20
04:C0BB   8   8   PLP
```

### 04:C0BC

Return from second transfer.

```asm
; Source    M   X   Instruction       Interpretation
04:C0BC   8   8   RTL               ; Resume the active tail.
```

## Sources

- `tools/parity/native_dispatch.py`
- `docs/parity/native-dispatch/x3.md`
- `docs/levels/x3-event-review.md`
- `docs/parity/native-code/x3/x3-stage-variant.md`
- `docs/parity/native-code/x3/x3-event-0c.md`
- `EnemyExtractor/RomImage.cs`

## Open questions

- This is a static reconstruction. Actor scheduling, slot exhaustion, exact contact timing and whether the remapped stage layout affects traversal need a live trace. The six positions describe successful allocations.
- The chain has no observed retry after a failed allocation. An external write could still wake the parent. Child +$3E is dereferenced without validating that the original owner still occupies the slot.
- The patch directory and arguments are identified. The changed cells, rendering, names of individual platform pieces and semantics of shared exceptional states are outside this trace. No data beyond the map pointers was interpreted.

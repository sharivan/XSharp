# X3 — Actor $64 alternate contact, tracking and the clear-bit checkpoint route

$03:B80E (headerless file offset $01B80E). The branch selected at $03:B5F9 (file $01B5F9) tests two animation ends before moving into the partner. Its eighth moving visit in the staged comparison is exactly on the horizontal collision boundary. Contact clears bit one at $1F53, and the later dialogue clears bit zero. The fixed owner then requires bit zero clear to start 240 visits. This polarity differs from the ordinary wait at $03:B6D1.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Fixed D=$0CC8 | +$02 | 1 | Even offset in the mode $12 table. | `03:B53D`, `03:B5FB`, `03:B77E`, `03:B78A`, `03:B7AE`, `03:B7CA`, `03:B7F3`, `03:B7FF`, `03:B833`, `03:B842`, `03:B852` |
| Fixed D=$0CC8 | +$0C | 2 | Peer address, $0D18 in these tests. | `03:B7C0` |
| Fixed D=$0CC8 | +$0F | 1 | Signed marker on the two starts and before dialogue. Zero has a separate role during dialogue. | `03:B786`, `03:B7AA`, `03:B7FB`, `03:B827` |
| Fixed D=$0CC8 | +$11 | 1 | Palette cache value OR $40. | `03:B603`, `03:B609` |
| Fixed D=$0CC8 | +$16 | 1 | Alternate display family $BA. | `03:B619` |
| Fixed D=$0CC8 | +$18 | 1 | Tile cache value. | `03:B5FD`, `03:B601` |
| Fixed D=$0CC8 | +$1A | 4 | Signed 8.8 velocity pair. Zero all four bytes together only on contact. | `03:B799`, `03:B79E`, `03:B7D3`, `03:B7D5`, `03:B7D7`, `03:B7D9` |
| Fixed D=$0CC8 | +$20 | 2 | Local descriptor $06:B54D. Signed center (0,-6), half-extents (8,30). | `03:B611`, `03:B615`, `03:B7C2` |
| Fixed D=$0CC8 | +$2B | 1 | Test floor bit two on both descents. | `03:B778`, `03:B7ED` |
| Fixed D=$0CC8 | +$3C | 1 | 240-visit terminal delay. | `03:B848`, `03:B84E` |
| Body at X | +$20 | 2 | Body descriptor $06:CF0D. Center (0,0), half-extents (11,12). | `03:B7C2` |
| WRAM | +$1F3F | 1 | Negative while the window is active. | `03:B816` |
| WRAM | +$1F50 | 2 | Visibility signal and mouth byte. | `03:B81B`, `03:B820` |
| WRAM | +$1F53 | 1 | Clear bit one on contact. Gate the final wait on bit zero clear. | `03:B7D0`, `03:B83B` |
| WRAM | +$1F5F | 1 | Bit five set at timer expiry. | `03:B858` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:B55C` | `6D B7` | `03` | `03:B76D` | `03:B53F` | Drop. |
| `03:B55E` | `86 B7` | `03` | `03:B786` | `03:B53F` | First animation. |
| `03:B560` | `AA B7` | `03` | `03:B7AA` | `03:B53F` | Second animation. |
| `03:B562` | `BA B7` | `03` | `03:B7BA` | `03:B53F` | Peer collision. |
| `03:B564` | `E5 B7` | `03` | `03:B7E5` | `03:B53F` | Second landing. |
| `03:B566` | `FB B7` | `03` | `03:B7FB` | `03:B53F` | Window entry. |
| `03:B568` | `16 B8` | `03` | `03:B816` | `03:B53F` | Window active. |
| `03:B56A` | `3B B8` | `03` | `03:B83B` | `03:B53F` | Wait for clear. |
| `03:B56C` | `4E B8` | `03` | `03:B84E` | `03:B53F` | Final timer. |
| `03:B622` | `36 D6 02` | encoded | `02:D636` | `03:B621` | Submit and return. |
| `03:B783` | `36 D6 02` | encoded | `02:D636` | `03:B782` | Submit and return. |
| `03:B7A7` | `36 D6 02` | encoded | `02:D636` | `03:B7A6` | Submit and return. |
| `03:B7B7` | `36 D6 02` | encoded | `02:D636` | `03:B7B6` | Submit and return. |
| `03:B7E2` | `36 D6 02` | encoded | `02:D636` | `03:B7E1` | Submit and return. |
| `03:B7F8` | `36 D6 02` | encoded | `02:D636` | `03:B7F7` | Submit and return. |
| `03:B813` | `36 D6 02` | encoded | `02:D636` | `03:B812` | Submit and return. |
| `03:B830` | `36 D6 02` | encoded | `02:D636` | `03:B82F` | Submit and return. |
| `03:B838` | `36 D6 02` | encoded | `02:D636` | `03:B837` | Submit and return. |
| `03:B84B` | `36 D6 02` | encoded | `02:D636` | `03:B84A` | Submit and return. |
| `03:B860` | `36 D6 02` | encoded | `02:D636` | `03:B85F` | Submit and return. |
| `03:B7A3` | `4A B9 04` | encoded | `04:B94A` | `03:B7A2` | Advance animation. |
| `03:B7B3` | `4A B9 04` | encoded | `04:B94A` | `03:B7B2` | Advance animation. |
| `03:B80F` | `4A B9 04` | encoded | `04:B94A` | `03:B80E` | Advance animation. |
| `03:B82C` | `4A B9 04` | encoded | `04:B94A` | `03:B82B` | Advance animation. |
| `03:B61E` | `67 B9 04` | encoded | `04:B967` | `03:B61D` | First selection. |
| `03:B76E` | `F6 BA` | `03` | `03:BAF6` | `03:B76D` | Vertical limit. |
| `03:B771` | `F8 D6 02` | encoded | `02:D6F8` | `03:B770` | Move. |
| `03:B775` | `F7 C0 04` | encoded | `04:C0F7` | `03:B774` | Floor. |
| `03:B791` | `67 B9 04` | encoded | `04:B967` | `03:B790` | Launch preparation. |
| `03:B7BB` | `F8 D6 02` | encoded | `02:D6F8` | `03:B7BA` | Approach. |
| `03:B7C3` | `5C CC 04` | encoded | `04:CC5C` | `03:B7C2` | Body contact. |
| `03:B7DE` | `67 B9 04` | encoded | `04:B967` | `03:B7DD` | Contact animation. |
| `03:B7E6` | `F8 D6 02` | encoded | `02:D6F8` | `03:B7E5` | Fall. |
| `03:B7EA` | `F7 C0 04` | encoded | `04:C0F7` | `03:B7E9` | Second floor. |
| `03:B85C` | `D6 D2 04` | encoded | `04:D2D6` | `03:B85B` | Player action request. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:B53D

Reuse the owner dispatch to verify alternate offsets $1A through $2A.

```asm
; Source    M   X   Instruction       Interpretation
03:B53D   8   8   LDX $02           ; Owner D=$0CC8, M8/X8 and DBR=$06. Use the actual byte offset.
03:B53F   8   8   JMP ($B542,X)     ; The fixed owner mode is $12. The final word at offset $2C already belongs to x3-additional-checkpoints-00.
```

### 03:B5F9

Bit 6 set at offset four selects family $BA and jumps to $1A.

```asm
; Source    M   X   Instruction       Interpretation
03:B5F9   8   8   LDA #$1A
03:B5FB   8   8   STA $02           ; Direct write rather than the ordinary two-byte increment.
03:B5FD   8   8   LDA $7F82D9       ; Read the dynamic tile value for index $D9.
03:B601   8   8   STA $18
03:B603   8   8   LDA $7F83D9
03:B607   8   8   ORA #$40          ; Force bit six in the second cache value.
03:B609   8   8   STA $11
03:B60B   8   8   LDA #$04
03:B60D   8   8   STA $12           ; Store four in the display record.
03:B60F   8   8   LDA #$4D
03:B611   8   8   STA $20           ; Two byte writes install the contact descriptor $B54D, read under DBR=$06.
03:B613   8   8   LDA #$B5
03:B615   8   8   STA $21
03:B617   8   8   LDA #$BA
03:B619   8   8   STA $16           ; Separate animation family from the ordinary path.
03:B61B   8   8   LDA #$00
03:B61D   8   8   JSL $04B967       ; Select animation zero.
03:B621   8   8   JML $02D636       ; Submit without a same-visit movement step.
```

### 03:B76D

Offset $1A. Drop to terrain without advancing the animation.

```asm
; Source    M   X   Instruction       Interpretation
03:B76D   8   8   JSR $BAF6         ; Apply the shared downward limit.
03:B770   8   8   JSL $02D6F8       ; Gravity and movement follow the clamp.
03:B774   8   8   JSL $04C0F7       ; Resolve the new contact.
03:B778   8   8   LDA $2B
03:B77A   8   8   AND #$04
03:B77C   8   8   BEQ $03:B782      ; Only bit 2 advances the action. Both paths submit directly.
03:B77E   8   8   INC $02
03:B780   8   8   INC $02
03:B782   8   8   JML $02D636
```

### 03:B786

Offset $1C. Inspect the previous marker, then advance the animation.

```asm
; Source    M   X   Instruction       Interpretation
03:B786   8   8   LDA $0F
03:B788   8   8   BPL $03:B7A2      ; BPL holds before the marker becomes negative.
03:B78A   8   8   INC $02
03:B78C   8   8   INC $02
03:B78E   8   8   LDA #$01
03:B790   8   8   JSL $04B967       ; A negative old marker selects animation one.
03:B794   8   8   REP #$20
03:B796  16   8   LDA #$0178
03:B799  16   8   STA $1A           ; Set +376/256 on X.
03:B79B  16   8   LDA #$0553
03:B79E  16   8   STA $1C           ; Set +1363/256 upward. No integration in this state.
03:B7A0  16   8   SEP #$20
03:B7A2   8   8   JSL $04B94A       ; Tick even immediately after selection.
03:B7A6   8   8   JML $02D636
```

### 03:B7AA

Offset $1E. A second negative marker admits motion on the following visit.

```asm
; Source    M   X   Instruction       Interpretation
03:B7AA   8   8   LDA $0F
03:B7AC   8   8   BPL $03:B7B2      ; Nonnegative holds the state.
03:B7AE   8   8   INC $02
03:B7B0   8   8   INC $02
03:B7B2   8   8   JSL $04B94A       ; Both outcomes tick.
03:B7B6   8   8   JML $02D636
```

### 03:B7BA

Offset $20. Integrate before comparing the peer.

```asm
; Source    M   X   Instruction       Interpretation
03:B7BA   8   8   JSL $02D6F8       ; Move before any contact test. There is no terrain call in this substate.
03:B7BE   8   8   REP #$10
03:B7C0   8  16   LDX $0C           ; Read the 16-bit body address written by $3F:EE0C.
03:B7C2   8  16   JSL $04CC5C       ; Use the owner and peer +$20 descriptors with X16. C=1 includes a touching edge.
03:B7C6   8  16   SEP #$30          ; Restore byte indexes without changing carry.
03:B7C8   8   8   BCC $03:B7E1      ; A miss keeps moving. No animation update on the miss path.
03:B7CA   8   8   INC $02
03:B7CC   8   8   INC $02
03:B7CE   8   8   LDA #$02
03:B7D0   8   8   TRB $1F53         ; Clear only bit one. The body can see this in the same game pass at $3F:EE3C.
03:B7D3   8   8   STZ $1A           ; Clear all four speed bytes. Position fractions and acceleration survive.
03:B7D5   8   8   STZ $1B
03:B7D7   8   8   STZ $1C
03:B7D9   8   8   STZ $1D
03:B7DB   8   8   LDA #$03
03:B7DD   8   8   JSL $04B967       ; Select animation three on contact.
03:B7E1   8   8   JML $02D636       ; Submit without a gravity or terrain call after contact.
```

### 03:B7E5

Offset $22. Renew the terrain test while falling.

```asm
; Source    M   X   Instruction       Interpretation
03:B7E5   8   8   JSL $02D6F8       ; Integrate using the retained acceleration.
03:B7E9   8   8   JSL $04C0F7       ; Resolve contact with the foreground.
03:B7ED   8   8   LDA $2B
03:B7EF   8   8   BIT #$04
03:B7F1   8   8   BEQ $03:B7F7      ; A set floor bit advances to $24. No marker consumed.
03:B7F3   8   8   INC $02
03:B7F5   8   8   INC $02
03:B7F7   8   8   JML $02D636
```

### 03:B7FB

Offset $24. A negative marker posts the alternate window.

```asm
; Source    M   X   Instruction       Interpretation
03:B7FB   8   8   LDA $0F
03:B7FD   8   8   BPL $03:B80E      ; A nonnegative marker skips the request directly to $B80E.
03:B7FF   8   8   INC $02           ; Advance to $26. The next four instructions at $B803..$B80B in x3-shared-03afba request message one and clear $1F53 bit zero.
03:B801   8   8   INC $02
```

### 03:B80E

Tick on either outcome of the marker test.

```asm
; Source    M   X   Instruction       Interpretation
03:B80E   8   8   JSL $04B94A       ; Also reached through the successful request path.
03:B812   8   8   JML $02D636       ; Tail to visibility and return.
```

### 03:B816

Offset $26 while the window remains active.

```asm
; Source    M   X   Instruction       Interpretation
03:B816   8   8   LDA $1F3F
03:B819   8   8   BPL $03:B833      ; If the sign clears, skip the animation tests entirely.
03:B81B   8   8   LDA $1F51
03:B81E   8   8   BNE $03:B827      ; A nonzero mouth byte falls through the marker check.
03:B820   8   8   LDA $1F50
03:B823   8   8   CMP #$03
03:B825   8   8   BEQ $03:B82B      ; With $1F51=0, signal three allows a tick even for marker zero.
03:B827   8   8   LDA $0F
03:B829   8   8   BEQ $03:B82F      ; Otherwise suppress the tick for a zero marker only.
03:B82B   8   8   JSL $04B94A       ; Animation tick.
03:B82F   8   8   JML $02D636       ; Always submit.
```

### 03:B833

On window close, advance without polling the signal until the next visit.

```asm
; Source    M   X   Instruction       Interpretation
03:B833   8   8   INC $02           ; Select offset $28.
03:B835   8   8   INC $02
03:B837   8   8   JML $02D636       ; No animation tick here.
```

### 03:B83B

Offset $28. Bit zero must remain clear.

```asm
; Source    M   X   Instruction       Interpretation
03:B83B   8   8   LDA $1F53
03:B83E   8   8   BIT #$01
03:B840   8   8   BNE $03:B84A      ; Hold on one. The ordinary departure instead waits for one.
03:B842   8   8   INC $02
03:B844   8   8   INC $02
03:B846   8   8   LDA #$F0
03:B848   8   8   STA $3C           ; 240 on transition to $2A. Do not decrement yet.
03:B84A   8   8   JML $02D636
```

### 03:B84E

Offset $2A, countdown then unconditional player request.

```asm
; Source    M   X   Instruction       Interpretation
03:B84E   8   8   DEC $3C           ; Decrement as a byte and test Z. Entry zero would wrap.
03:B850   8   8   BNE $03:B85F
03:B852   8   8   INC $02           ; Select $2C, which calls the display routine once more before $B867.
03:B854   8   8   INC $02
03:B856   8   8   LDA #$20
03:B858   8   8   TSB $1F5F         ; OR in bit five before the player request.
03:B85B   8   8   JSL $04D2D6       ; Request $B4 without the ordinary $66/$08 guard.
03:B85F   8   8   JML $02D636       ; Leave via the display routine on every visit.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-pool-f527-30.md`
- `docs/parity/native-code/x3/x3-actor-64.md`
- `docs/parity/native-code/x3/x3-shared-03bb11.md`
- `docs/parity/native-code/x3/x3-shared-03afba.md`
- `docs/parity/native-code/x3/x3-shared-00e66f.md`
- `docs/parity/native-code/x3/x3-additional-checkpoints-00.md`
- `tools/parity/test_x1_contact_comparator.py`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp.Enemies.X3/Roster.cs`

## Open questions

- Regression. test_x3_final_intervention supplies the pre-publication body timer and branches at $1FB2 bit 6. The alternate jump begins moving at tick 157, after markers at 128 and 156. At 163 the centers differ by 20 pixels horizontally. At 164 the owner reaches (2683,1653), the peer is still (2702,1651) and the centers differ by 19 and 4. This is inclusive contact. The body starts its tracking state in the same pass but copies the owner on a later visit.
- The second landing occurs at 180, the window-one request at 223. A separate closed-window control holds bit zero high, then clears it on tick three. It issues $B4 at 243 and reaches $B867 at 244. These last two are control ticks, not the actual window duration.
- Optional --complete changes only $1FB2 bit 6 immediately before the fork at 1344. The player and body approach is shared with x3-shared-03b6c8. Contact on 1508 precedes the window request at 1567. Its 676 grants run from 1666 through 2341. The fixed owner advances on 2376, sets 240 on 2377 and requests $B4 on 2617. The player consumes that request in the same pass and reaches $34/$02. The probe stops before the common checkpoint dispatcher on 2618. This controlled fork does not establish the earlier history of the route bit.
- Cross-title scope. test_x1_contact_comparator checks X1 $84:9C0E, X2 $08:D865 and X3 $04:CC5C with synthetic rectangles. Only X3 adds the vertical center mirrors for bit seven. Here the two ROM descriptor centers and X3 control flow are checked directly.
- XSharp. A stage event 19 import and a generic body collider alone do not prove this sequence. Preserve the peer pointer, the comparison after motion, the alternating use of bit zero and the independent $B4 path. Compare the display step with the separately reviewed checkpoint controller. No rendered or interactive parity is assumed.

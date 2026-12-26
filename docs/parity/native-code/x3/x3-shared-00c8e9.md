# X3 — Selected reserve slot, previous selection and pause transfer queue

X3 USA, SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. All three short calls enter $00:C8E9 with byte A, X and Y, D=$1ED8 and normal DBR $06. The current pause cursor is +$0A, an even offset from $16 through $1C for the four reserves. Subtract $16 and halve to obtain slot 0 through 3. The caller has already checked ownership. The helper masks the raw byte to four bits and maps 15 to 14. It then tail-jumps to $00:D4AF with X=slot, Y=display amount and A=$2C. Its sibling at $00:C8D1 reads previous cursor +$36 and sends $38 instead. Neither changes inventory or starts healing. The common writer appends two eight-byte inline requests to the queue at $0600. It returns directly to the original caller with byte widths, X=2*slot, Y=old queue cursor, A=new cursor=(old+$10) modulo 256. N, Z, V and C follow the final byte addition under ordinary binary arithmetic. D and DBR remain unchanged. No caller consumes those flags. The label writer adds 14 bytes separately. Entering from weapons appends the label first, then the selected pair. Entering from Exit reverses those calls. Switching reserves instead appends the previous and current pair in that order, advancing 32 bytes. Other page and weapon work can issue further requests. The amount split and attributes agree with X3PauseMenuRaster for all 15 normal levels in each slot. X3PauseMenuController uses cursor 11 through 14 and treats nonnegative tank energy as ownership. The display masks the raw value to its low nibble. Consumption uses five bits and doubles only exact 14. For example $8F would display 14 while scheduling 15 steps. The host raster rejects energy above 14. This is a representation boundary, with no evidence of an ordinary pickup producing $8F. During transfer, $00:D485 refreshes the owned prefix on every call, even on an intervening countdown visit. It stops at the first sign-clear byte. The host raster can independently process a later owned slot. The native pooling loop also stops summing at the first gap and subsequently clears every payload. XSharp GetNativePauseView fills a contiguous prefix using OrderedSubTanks and clamps stored values to 0 through 14. A raw ownership gap is therefore a representation boundary. The level split and two attributes were cross-checked arithmetically for 120 slot, energy and selection combinations. Applying the reserve branches to the 270 navigation fixture rows predicts 20 calls from $C7C2, 36 from $C895 and four from $C95E. All corresponding destinations agree with the stored cursor. The previous-slot helper would also run on 72 transitions, including 24 forced starting cursors in the no-tanks layout. It lacks an ownership guard, whereas the host raster skips missing slots. These are derived call counts, not observed queue writes.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Pause direct page $1ED8 | +$01 | 1 | Lifecycle dispatcher offset. Two is the active menu. | `00:C5D6`, `00:C70D` |
| Pause direct page $1ED8 | +$02 | 1 | Page offset. Weapon zero, reserve two and Exit four. | `00:C710`, `00:C7D8`, `00:C878`, `00:C968` |
| Pause direct page $1ED8 | +$03 | 1 | Reserve navigation zero or transfer two. | `00:C830`, `00:C8CE`, `00:C934` |
| Pause direct page $1ED8 | +$0A | 1 | Current cursor. The four tank positions are $16, $18, $1A and $1C. | `00:C7C0`, `00:C890`, `00:C95C`, `00:C8E9`, `00:D49B` |
| Pause direct page $1ED8 | +$28 | 1 | Return weapon cursor. | `00:C7B7`, `00:C7CD`, `00:C85B`, `00:C946` |
| Pause direct page $1ED8 | +$2A | 1 | Two-visit transfer divider. | `00:C8C8`, `00:C901`, `00:C907` |
| Pause direct page $1ED8 | +$2B | 1 | Remaining transfer steps. | `00:C8C4`, `00:C91B`, `00:C92B` |
| Pause direct page $1ED8 | +$2C | 1 | Independently retained slot for inventory decrement. | `00:C8BB`, `00:C926` |
| Pause direct page $1ED8 | +$2D | 1 | Full transfer flag, set for exactly fourteen units. | `00:C8C1`, `00:C91D` |
| Pause direct page $1ED8 | +$34 | 1 | Input lock during transfer. | `00:C6DC`, `00:C8CA`, `00:C932` |
| Pause direct page $1ED8 | +$36 | 1 | Previous cursor used by the unselected variant. | `00:C83E`, `00:C8D1` |
| Low RAM via DBR $06 | $0000 | 1 | Saved display amount. Absolute addressing keeps this outside the pause record. | `00:D4B2`, `00:D4F0`, `00:D504` |
| Low RAM via DBR $06 | $0001 | 1 | Label attribute scratch. | `00:D415`, `00:D44D` |
| Low RAM via DBR $06 | $0006 | 1 | Pair attribute scratch, $2C for the selected slot or $38 otherwise. | `00:D4AF`, `00:D4DC`, `00:D4E5` |
| Low RAM via DBR $06 | $00A5 | 1 | Inline queue end offset, also the next producer's starting byte. | `00:D4B8`, `00:D51D`, `08:827F`, `08:82C6`, `08:82CA` |
| Low RAM via DBR $06 | $09FF | 1 | Current health. | `00:C8A8`, `00:C90F`, `00:C918` |
| Low RAM via DBR $06 | $0A13 | 1 | High mapped press byte. | `00:C6E0`, `00:C762`, `00:C845`, `00:C93F` |
| Low RAM via DBR $06 | $1FB7 | 4 | Four consecutive raw reserves, one byte per slot. Sign is ownership, low nibble is the basis for display, low five bits are the transfer amount. | `00:C7B2`, `00:C886`, `00:C8D8`, `00:C8F0`, `00:C8B4`, `00:C928`, `00:D487` |
| Low RAM via DBR $06 | $1FD2 | 1 | Health capacity. | `00:C8AD`, `00:C912` |
| Pair at $0600 plus old queue cursor | +$00 | 1 | First transfer mode. | `00:D4BD`, `08:8290` |
| Pair at $0600 plus old queue cursor | +$01 | 2 | First VRAM destination in words. | `00:D4C8`, `08:8296`, `08:829C` |
| Pair at $0600 plus old queue cursor | +$03 | 1 | Payload length in bytes, four. | `00:D4D6`, `08:82A2` |
| Pair at $0600 plus old queue cursor | +$04 | 4 | Two upper words. Only the second has the horizontal flip attribute. | `00:D513`, `00:D4DF`, `00:D516`, `00:D4EA` |
| Pair at $0600 plus old queue cursor | +$08 | 1 | Next transfer mode, same as the first. | `00:D4C0` |
| Pair at $0600 plus old queue cursor | +$09 | 2 | Second destination, 32 VRAM words below the first. | `00:D4CF` |
| Pair at $0600 plus old queue cursor | +$0B | 1 | Second payload length, four. | `00:D4D9` |
| Pair at $0600 plus old queue cursor | +$0C | 4 | Two lower words with the same attribute ordering. | `00:D4FE`, `00:D4E2`, `00:D501`, `00:D4ED` |
| ROM metadata in bank $06 | $9FA2 | 8 | Four little-endian VRAM word addresses $59D2, $59D5, $5A32 and $5A35. Index by twice the zero-based slot. | `00:D4C5` |
| ROM metadata in bank $06 | $A07D | 2 | Separate label destination $5A72 in VRAM words. | `00:D422` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:C5E0` | `E6 C5` | `00` | `00:C5E6` | `00:C5D8` | Offset $00. Prepare. |
| `00:C5E2` | `D6 C6` | `00` | `00:C6D6` | `00:C5D8` | Offset $02. Active. |
| `00:C5E4` | `D1 CA` | `00` | `00:CAD1` | `00:C5D8` | Offset $04. Close. |
| `00:C5EB` | `EF C5` | `00` | `00:C5EF` | `00:C5E8` | Offset $00. Initial setup. |
| `00:C5ED` | `A8 C6` | `00` | `00:C6A8` | `00:C5E8` | Offset $02. Opening transition. |
| `00:C715` | `5E C7` | `00` | `00:C75E` | `00:C712` | Offset $00. Weapon page. |
| `00:C717` | `30 C8` | `00` | `00:C830` | `00:C712` | Offset $02. Reserves. |
| `00:C719` | `3F C9` | `00` | `00:C93F` | `00:C712` | Offset $04. Exit. |
| `00:C71B` | `96 C9` | `00` | `00:C996` | `00:C712` | Offset $06. Page transition. |
| `00:C71D` | `EF C9` | `00` | `00:C9EF` | `00:C712` | Offset $08. Other page. |
| `00:C71F` | `3F CA` | `00` | `00:CA3F` | `00:C712` | Offset $0A. Transition continuation. |
| `00:C721` | `61 CA` | `00` | `00:CA61` | `00:C712` | Offset $0C. Transition continuation. |
| `00:C723` | `C6 C9` | `00` | `00:C9C6` | `00:C712` | Offset $0E. Reverse slide. |
| `00:C725` | `2E CA` | `00` | `00:CA2E` | `00:C712` | Offset $10. Transition continuation. |
| `00:C727` | `3F CA` | `00` | `00:CA3F` | `00:C712` | Offset $12. Repeat continuation. |
| `00:C729` | `61 CA` | `00` | `00:CA61` | `00:C712` | Offset $14. Repeat continuation. |
| `00:C838` | `3C C8` | `00` | `00:C83C` | `00:C832` | Offset $00. Reserve navigation. |
| `00:C83A` | `01 C9` | `00` | `00:C901` | `00:C832` | Offset $02. Reserve use. |
| `00:C64C` | `7B CB` | `00` | `00:CB7B` | `00:C64B` | Run panel setup before recording the initial cursor. |
| `00:C6DA` | `2B C7` | `00` | `00:C72B` | `00:C6D9` | Test page change before Start. |
| `00:C6F4` | `F4 CE` | `00` | `00:CEF4` | `00:C6F3` | Test permission for the Exit page. |
| `00:C776` | `E5 C7` | `00` | `00:C7E5` | `00:C775` | No available change, skip the feedback path. |
| `00:C792` | `E5 C7` | `00` | `00:C7E5` | `00:C791` | No available change in reverse. |
| `00:C7A7` | `E8 C7` | `00` | `00:C7E8` | `00:C7A6` | Update the previous weapon. |
| `00:C7AA` | `0C C8` | `00` | `00:C80C` | `00:C7A9` | Update the current weapon. |
| `00:C7BC` | `15 D4` | `00` | `00:D415` | `00:C7BB` | Append the selected reserve label with attribute $30. |
| `00:C7C3` | `E9 C8` | `00` | `00:C8E9` | `00:C7C2` | Refresh that tank. The next load replaces the returned queue cursor. |
| `00:C7D4` | `87 C9` | `00` | `00:C987` | `00:C7D3` | Activate Exit when left or when the first reserve is absent. |
| `00:C7DD` | `E8 C7` | `00` | `00:C7E8` | `00:C7DC` | Deactivate the former weapon entry. |
| `00:C7E6` | `2E CF` | `00` | `00:CF2E` | `00:C7E5` | Continue through the common pause update. |
| `00:C836` | `2E CF` | `00` | `00:CF2E` | `00:C835` | Continue through the common update. |
| `00:C860` | `0C C8` | `00` | `00:C80C` | `00:C85F` | Reactivate that weapon. |
| `00:C874` | `87 C9` | `00` | `00:C987` | `00:C873` | Activate Exit. |
| `00:C87D` | `D1 C8` | `00` | `00:C8D1` | `00:C87C` | Deactivate the previous reserve with +$36. |
| `00:C882` | `15 D4` | `00` | `00:D415` | `00:C881` | Deactivate the reserve label with attribute $3C. |
| `00:C893` | `D1 C8` | `00` | `00:C8D1` | `00:C892` | Restore the former reserve appearance first. |
| `00:C896` | `E9 C8` | `00` | `00:C8E9` | `00:C895` | Refresh the new reserve from +$0A. No register result from the prior call selects the slot. |
| `00:C8E7` | `AF D4` | `00` | `00:D4AF` | `00:C8E6` | Tail-call the same pair writer. |
| `00:C8FF` | `AF D4` | `00` | `00:D4AF` | `00:C8FE` | Jump to the writer without pushing another return address. |
| `00:C930` | `AC CE` | `00` | `00:CEAC` | `00:C92F` | On completion repack before refreshing. |
| `00:C939` | `21 D5` | `00` | `00:D521` | `00:C938` | Refresh health on every visit. |
| `00:C93C` | `85 D4` | `00` | `00:D485` | `00:C93B` | Refresh the owned reserve prefix even when energy did not change. |
| `00:C94B` | `0C C8` | `00` | `00:C80C` | `00:C94A` | Activate the saved weapon. |
| `00:C95F` | `E9 C8` | `00` | `00:C8E9` | `00:C95E` | Refresh the tank before the label on this path. |
| `00:C964` | `15 D4` | `00` | `00:D415` | `00:C963` | Append the selected label. |
| `00:C96D` | `78 C9` | `00` | `00:C978` | `00:C96C` | Deactivate Exit. |
| `00:C976` | `2E CF` | `00` | `00:CF2E` | `00:C975` | Continue through the common update. |
| `00:CC6B` | `6B DA 04` | encoded | `04:DA6B` | `00:CC6A` | Enable the interrupt gate before scheduling work. |
| `00:CC6F` | `85 D4` | `00` | `00:D485` | `00:CC6E` | Bulk reserve update precedes the initial cursor assignment. |
| `00:CC72` | `62 81` | `00` | `00:8162` | `00:CC71` | Separate requests with the scheduling helper. |
| `00:CC77` | `21 D5` | `00` | `00:D521` | `00:CC76` | Queue health. |
| `00:CC7F` | `15 D4` | `00` | `00:D415` | `00:CC7E` | Use the inactive label variant at setup. |
| `00:D4A6` | `AF D4` | `00` | `00:D4AF` | `00:D4A5` | Append the same pair used by both cursor helpers. |
| `08:8025` | `E0 22` | `7E` | `7E:22E0` | `08:8024` | Short call stays in runtime bank $7E. |
| `08:81A2` | `36 22` | `7E` | `7E:2236` | `08:81A1` | Zero jumps straight to the queue stage at $7E:2236. |
| `08:8237` | `D6 25` | `7E` | `7E:25D6` | `08:8236` | The zero-mask shortcut enters here with byte registers. |
| `08:82CD` | `4E 24` | `7E` | `7E:244E` | `08:82CC` | Continue to the separate stage at $7E:244E. |
| `08:830F` | `9D 21` | `7E` | `7E:219D` | `08:830E` | Enter the transfer consumer at $7E:219D. |
| `08:8312` | `88 23` | `7E` | `7E:2388` | `08:8311` | Continue with the separate guarded update. |
| `08:8343` | `9D 21` | `7E` | `7E:219D` | `08:8342` | The alternate path also invokes the queue consumer. |
| `08:82F2` | `F8 22` | `7E` | `7E:22F8` | `08:82EF` | Dispatch word copied to $7E:22F2 plus 0, executing in bank $7E. |
| `08:82F4` | `32 23` | `7E` | `7E:2332` | `08:82EF` | Dispatch word copied to $7E:22F2 plus 2, executing in bank $7E. |
| `08:82F6` | `3F 23` | `7E` | `7E:233F` | `08:82EF` | Dispatch word copied to $7E:22F2 plus 4, executing in bank $7E. |
| `00:D4C6` | `A2 9F` | `06` | `06:9FA2` | `00:D4C5` | Read one little-endian VRAM word address from bank six. |
| `00:D423` | `7D A0` | `06` | `06:A07D` | `00:D422` | Load the destination metadata word. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:C5CE

Pause task entry

```asm
; Source    M   X   Instruction       Interpretation
00:C5CE   8   8   PHP               ; Save flags before any state dispatch.
00:C5CF   8   8   PHD
00:C5D0   8   8   SEP #$30          ; Normalize A and indexes to bytes.
00:C5D2   8   8   PEA $1ED8
00:C5D5   8   8   PLD               ; Install pause direct page $1ED8.
00:C5D6   8   8   LDX $01
00:C5D8   8   8   JSR ($C5E0,X)     ; Call the lifecycle table with a raw byte displacement.
00:C5DB   8   8   PLD               ; Restore D and P when the selected action returns.
00:C5DC   8   8   PLP
```

### 00:C5E6

Opening action selection

```asm
; Source    M   X   Instruction       Interpretation
00:C5E6   8   8   LDX $02
00:C5E8   8   8   JMP ($C5EB,X)     ; Reuse the page byte during opening.
```

### 00:C64B

Selection setup

```asm
; Source    M   X   Instruction       Interpretation
00:C64B   8   8   JSR $CB7B         ; Run panel setup before recording the initial cursor.
00:C64E   8   8   LDA $0A0B
00:C651   8   8   STA $0A           ; Set current cursor from the equipped weapon.
00:C653   8   8   STA $35
00:C655   8   8   STZ $34           ; Clear the navigation lock.
00:C657   8   8   STZ $38
00:C659   8   8   STZ $2E
```

### 00:C6D6

Active pause control

```asm
; Source    M   X   Instruction       Interpretation
00:C6D6   8   8   JSR $CD6E
00:C6D9   8   8   JSR $C72B         ; Test page change before Start.
00:C6DC   8   8   LDA $34
00:C6DE   8   8   BNE $00:C710      ; A lock skips the Start handling, but still dispatches the page.
00:C6E0   8   8   LDA $0A13
00:C6E3   8   8   BIT #$10          ; Test Start in mapped high input.
00:C6E5   8   8   BEQ $00:C710
00:C6E7   8   8   LDA $02
00:C6E9   8   8   CMP #$06
00:C6EB   8   8   BPL $00:C710      ; Later page states have their own behavior.
00:C6ED   8   8   LDA $02
00:C6EF   8   8   CMP #$04
00:C6F1   8   8   BNE $00:C70B      ; Closing from a non-Exit page bypasses stage permission.
00:C6F3   8   8   JSR $CEF4         ; Test permission for the Exit page.
00:C6F6   8   8   BEQ $00:C70F      ; A denied request returns here.
00:C6F8   8   8   INC $27
00:C6FA   8   8   LDA #$1D
00:C6FC   8   8   JSL $01802B
00:C700   8   8   PHD
00:C701   8   8   PEA $0000
00:C704   8   8   PLD               ; Use scratch direct page for this one control request.
00:C705   8   8   LDA #$3C
00:C707   8   8   JSR $816E
00:C70A   8   8   PLD               ; Restore pause D.
00:C70B   8   8   LDA #$04
00:C70D   8   8   STA $01           ; Lifecycle four closes the menu.
00:C70F   8   8   RTS
```

### 00:C710

Dispatch by page offset before any reserve navigation.

```asm
; Source    M   X   Instruction       Interpretation
00:C710   8   8   LDX $02           ; Dispatch by page offset before any reserve navigation.
00:C712   8   8   JMP ($C715,X)     ; Eleven words include equipment, reserves, Exit and transitions.
```

### 00:C72B

Page change precedence

```asm
; Source    M   X   Instruction       Interpretation
00:C72B   8   8   LDA $02
00:C72D   8   8   CMP #$06
00:C72F   8   8   BPL $00:C74A      ; Pages six and above take the alternate test.
00:C731   8   8   LDA $0A12
00:C734   8   8   BIT #$10          ; A mapped low-byte request can preempt equipment navigation.
00:C736   8   8   BEQ $00:C74A
00:C738   8   8   LDA $02
00:C73A   8   8   STA $37           ; Save the previous page and nested action.
00:C73C   8   8   LDA $03
00:C73E   8   8   STA $38
00:C740   8   8   INC $34           ; Increment the lock.
00:C742   8   8   LDA #$06
00:C744   8   8   STA $02           ; Start the first slide.
00:C746   8   8   STZ $03
00:C748   8   8   BRA $00:C75D
```

### 00:C74A

The reverse change requires page eight.

```asm
; Source    M   X   Instruction       Interpretation
00:C74A   8   8   CMP #$08          ; The reverse change requires page eight.
00:C74C   8   8   BNE $00:C75D
00:C74E   8   8   LDA $0A12
00:C751   8   8   BIT #$20          ; Test its mapped request.
00:C753   8   8   BEQ $00:C75D
00:C755   8   8   INC $34
00:C757   8   8   LDA #$0E
00:C759   8   8   STA $02           ; Start the reverse slide.
00:C75B   8   8   STZ $03
00:C75D   8   8   RTS               ; Return to the lock check.
```

### 00:C75E

Weapon page including entry through the first tank

```asm
; Source    M   X   Instruction       Interpretation
00:C75E   8   8   LDX $0A
00:C760   8   8   STX $36           ; Save the previous weapon offset.
00:C762   8   8   LDA $0A13
00:C765   8   8   BIT #$04          ; Vertical input has priority over the horizontal paths.
00:C767   8   8   BEQ $00:C783
00:C769   8   8   INX
00:C76A   8   8   INX
00:C76B   8   8   CPX #$16          ; Forward search wraps at reserve offset $16.
00:C76D   8   8   BNE $00:C771
00:C76F   8   8   LDX #$00
00:C771   8   8   CPX $0A
00:C773   8   8   BNE $00:C778
00:C775   8   8   JMP $C7E5         ; No available change, skip the feedback path.
```

### 00:C778

Weapon page including entry through the first tank

```asm
; Source    M   X   Instruction       Interpretation
00:C778   8   8   CPX #$00
00:C77A   8   8   BEQ $00:C79D
00:C77C   8   8   BIT $1FBA,X       ; Test weapon availability with V.
00:C77F   8   8   BVS $00:C79D
00:C781   8   8   BRA $00:C769
```

### 00:C783

Check reverse movement before the horizontal paths.

```asm
; Source    M   X   Instruction       Interpretation
00:C783   8   8   BIT #$08          ; Check reverse movement before the horizontal paths.
00:C785   8   8   BEQ $00:C7AE
00:C787   8   8   DEX
00:C788   8   8   DEX
00:C789   8   8   BPL $00:C78D
00:C78B   8   8   LDX #$14
00:C78D   8   8   CPX $0A
00:C78F   8   8   BNE $00:C794
00:C791   8   8   JMP $C7E5         ; No available change in reverse.
```

### 00:C794

Weapon page including entry through the first tank

```asm
; Source    M   X   Instruction       Interpretation
00:C794   8   8   CPX #$00
00:C796   8   8   BEQ $00:C79D
00:C798   8   8   BIT $1FBA,X
00:C79B   8   8   BVC $00:C787
00:C79D   8   8   STX $0A           ; Store a newly selected weapon.
00:C79F   8   8   TXA
00:C7A0   8   8   JSL $04B6C3
00:C7A4   8   8   SEP #$30
00:C7A6   8   8   JSR $C7E8         ; Update the previous weapon.
00:C7A9   8   8   JSR $C80C         ; Update the current weapon.
00:C7AC   8   8   BRA $00:C7DF
```

### 00:C7AE

Test right.

```asm
; Source    M   X   Instruction       Interpretation
00:C7AE   8   8   BIT #$01          ; Test right.
00:C7B0   8   8   BEQ $00:C7C9
00:C7B2   8   8   LDA $1FB7         ; Test ownership on the first byte only. An owned empty reserve still qualifies.
00:C7B5   8   8   BPL $00:C7CD      ; A clear sign skips the reserve page.
00:C7B7   8   8   STX $28           ; Remember the weapon for later return before X is reused.
00:C7B9   8   8   LDA #$30
00:C7BB   8   8   JSR $D415         ; Append the selected reserve label with attribute $30.
00:C7BE   8   8   LDX #$16
00:C7C0   8   8   STX $0A           ; Set cursor $16, the first tank.
00:C7C2   8   8   JSR $C8E9         ; Refresh that tank. The next load replaces the returned queue cursor.
00:C7C5   8   8   LDA #$02          ; Select reserve page two.
00:C7C7   8   8   BRA $00:C7D8
```

### 00:C7C9

Test left on the weapon page.

```asm
; Source    M   X   Instruction       Interpretation
00:C7C9   8   8   BIT #$02          ; Test left on the weapon page.
00:C7CB   8   8   BEQ $00:C7E5
00:C7CD   8   8   STX $28
00:C7CF   8   8   LDX #$1E
00:C7D1   8   8   STX $0A
00:C7D3   8   8   JSR $C987         ; Activate Exit when left or when the first reserve is absent.
00:C7D6   8   8   LDA #$04
00:C7D8   8   8   STA $02           ; Commit the selected page.
00:C7DA   8   8   STZ $03
00:C7DC   8   8   JSR $C7E8         ; Deactivate the former weapon entry.
00:C7DF   8   8   LDA #$1C
00:C7E1   8   8   JSL $01802B
00:C7E5   8   8   JMP $CF2E         ; Continue through the common pause update.
```

### 00:C830

Nested reserve dispatch

```asm
; Source    M   X   Instruction       Interpretation
00:C830   8   8   LDX $03           ; Phase zero is navigation. Phase two is transfer.
00:C832   8   8   JSR ($C838,X)     ; Call through the two-word table.
00:C835   8   8   JMP $CF2E         ; Continue through the common update.
```

### 00:C83C

Owned reserve navigation and transfer start

```asm
; Source    M   X   Instruction       Interpretation
00:C83C   8   8   LDA $0A
00:C83E   8   8   STA $36           ; Copy current cursor before looking at the input.
00:C840   8   8   SEC
00:C841   8   8   SBC #$16          ; Subtract the first tank offset.
00:C843   8   8   LSR A             ; Convert to a slot number.
00:C844   8   8   TAX
00:C845   8   8   LDA $0A13
00:C848   8   8   BIT #$0C          ; Either vertical key wins over both horizontal keys and activation.
00:C84A   8   8   BEQ $00:C852
00:C84C   8   8   TXA
00:C84D   8   8   EOR #$02          ; Toggle bit one to swap rows while keeping the column.
00:C84F   8   8   TAX
00:C850   8   8   BRA $00:C886
```

### 00:C852

Test left next.

```asm
; Source    M   X   Instruction       Interpretation
00:C852   8   8   BIT #$02          ; Test left next.
00:C854   8   8   BEQ $00:C866
00:C856   8   8   DEX               ; Decrement before checking the new column.
00:C857   8   8   TXA
00:C858   8   8   LSR A
00:C859   8   8   BCC $00:C886      ; Even candidate slots use the ownership check.
00:C85B   8   8   LDA $28           ; From the left column restore the saved weapon.
00:C85D   8   8   STA $0A
00:C85F   8   8   JSR $C80C         ; Reactivate that weapon.
00:C862   8   8   LDA #$00
00:C864   8   8   BRA $00:C878
```

### 00:C866

Test right.

```asm
; Source    M   X   Instruction       Interpretation
00:C866   8   8   BIT #$01          ; Test right.
00:C868   8   8   BEQ $00:C89F
00:C86A   8   8   INX               ; Increment before checking the column.
00:C86B   8   8   TXA
00:C86C   8   8   LSR A
00:C86D   8   8   BCS $00:C886      ; Odd candidates use the ownership check.
00:C86F   8   8   LDA #$1E          ; Fall back to Exit for a missing target or the right edge.
00:C871   8   8   STA $0A
00:C873   8   8   JSR $C987         ; Activate Exit.
00:C876   8   8   LDA #$04
00:C878   8   8   STA $02           ; Commit a non-reserve page.
00:C87A   8   8   STZ $03
00:C87C   8   8   JSR $C8D1         ; Deactivate the previous reserve with +$36.
00:C87F   8   8   LDA #$3C
00:C881   8   8   JSR $D415         ; Deactivate the reserve label with attribute $3C.
00:C884   8   8   BRA $00:C898
```

### 00:C886

Test the requested slot, which may be past an ownership gap.

```asm
; Source    M   X   Instruction       Interpretation
00:C886   8   8   LDA $1FB7,X       ; Test the requested slot, which may be past an ownership gap.
00:C889   8   8   BPL $00:C86F      ; Missing slots go to Exit.
00:C88B   8   8   TXA
00:C88C   8   8   ASL A
00:C88D   8   8   CLC
00:C88E   8   8   ADC #$16          ; Rebuild the cursor as $16 plus twice the slot.
00:C890   8   8   STA $0A           ; Commit new cursor before both calls.
00:C892   8   8   JSR $C8D1         ; Restore the former reserve appearance first.
00:C895   8   8   JSR $C8E9         ; Refresh the new reserve from +$0A. No register result from the prior call selects the slot.
00:C898   8   8   LDA #$1C          ; Replace returned A before issuing feedback.
00:C89A   8   8   JSL $01802B
00:C89E   8   8   RTS
```

### 00:C89F

Only after navigation does bit six request a transfer.

```asm
; Source    M   X   Instruction       Interpretation
00:C89F   8   8   BIT #$40          ; Only after navigation does bit six request a transfer.
00:C8A1   8   8   BEQ $00:C8D0
00:C8A3   8   8   LDA $0A8E
00:C8A6   8   8   BNE $00:C8D0      ; An external player gate can reject the request.
00:C8A8   8   8   LDA $09FF
00:C8AB   8   8   AND #$7F
00:C8AD   8   8   CMP $1FD2         ; Compare the masked current HP with capacity.
00:C8B0   8   8   BEQ $00:C8D0
00:C8B2   8   8   STZ $2D
00:C8B4   8   8   LDA $1FB7,X
00:C8B7   8   8   AND #$1F          ; Take five bits for use, unlike the display helper.
00:C8B9   8   8   BEQ $00:C8D0      ; An owned empty reserve remains selectable but cannot transfer.
00:C8BB   8   8   STX $2C           ; Save the slot separately from the cursor.
00:C8BD   8   8   CMP #$0E          ; Only exactly fourteen units set the full flag.
00:C8BF   8   8   BNE $00:C8C4
00:C8C1   8   8   INC $2D
00:C8C3   8   8   ASL A             ; Double the number of transfer steps in that case.
00:C8C4   8   8   STA $2B           ; Save remaining steps.
00:C8C6   8   8   LDA #$02
00:C8C8   8   8   STA $2A           ; Two visits before the first transfer step.
00:C8CA   8   8   STA $34           ; Lock navigation.
00:C8CC   8   8   LDA #$02
00:C8CE   8   8   STA $03           ; Select nested phase two.
00:C8D0   8   8   RTS
```

### 00:C8D1

Former reserve variant

```asm
; Source    M   X   Instruction       Interpretation
00:C8D1   8   8   LDA $36           ; Load the saved cursor instead of the new one.
00:C8D3   8   8   SEC
00:C8D4   8   8   SBC #$16
00:C8D6   8   8   LSR A             ; Convert the even byte offset to a slot.
00:C8D7   8   8   TAX
00:C8D8   8   8   LDA $1FB7,X       ; Fetch the old slot in the same four-byte inventory.
00:C8DB   8   8   AND #$0F          ; Ignore ownership and all bits above the low nibble here.
00:C8DD   8   8   TAY
00:C8DE   8   8   CMP #$0F
00:C8E0   8   8   BCC $00:C8E4
00:C8E2   8   8   LDY #$0E          ; Saturate fifteen to fourteen.
00:C8E4   8   8   LDA #$38          ; Attribute $38 is unselected.
00:C8E6   8   8   JMP $D4AF         ; Tail-call the same pair writer.
```

### 00:C8E9

Selected reserve service

```asm
; Source    M   X   Instruction       Interpretation
00:C8E9   8   8   LDA $0A           ; Use +$0A at $1EE2. Incoming X and A do not select the slot.
00:C8EB   8   8   SEC
00:C8EC   8   8   SBC #$16          ; Subtract $16 with carry explicitly set.
00:C8EE   8   8   LSR A             ; Divide the even displacement by two.
00:C8EF   8   8   TAX               ; X now indexes single bytes.
00:C8F0   8   8   LDA $1FB7,X       ; Read one of the four raw reserve bytes.
00:C8F3   8   8   AND #$0F          ; Display amount uses only bits zero through three.
00:C8F5   8   8   TAY               ; Pass the amount in Y.
00:C8F6   8   8   CMP #$0F
00:C8F8   8   8   BCC $00:C8FC      ; Values below fifteen already fit.
00:C8FA   8   8   LDY #$0E          ; Replace fifteen with fourteen. Do not alter the raw byte.
00:C8FC   8   8   LDA #$2C          ; Attribute $2C is selected.
00:C8FE   8   8   JMP $D4AF         ; Jump to the writer without pushing another return address.
```

### 00:C901

Transfer refresh path

```asm
; Source    M   X   Instruction       Interpretation
00:C901   8   8   DEC $2A           ; Decrement on every transfer visit.
00:C903   8   8   BNE $00:C936      ; Even the intervening visit reaches both queue writers.
00:C905   8   8   LDA #$02
00:C907   8   8   STA $2A           ; Reload two on expiration.
00:C909   8   8   LDA #$15
00:C90B   8   8   JSL $01802B
00:C90F   8   8   LDA $09FF
00:C912   8   8   CMP $1FD2
00:C915   8   8   BEQ $00:C91B      ; Full HP skips the increment, not the reserve countdown.
00:C917   8   8   INC A
00:C918   8   8   STA $09FF
00:C91B   8   8   DEC $2B           ; Spend a step regardless of the HP result.
00:C91D   8   8   LDA $2D
00:C91F   8   8   BEQ $00:C926      ; A partial reserve decrements on every step.
00:C921   8   8   LDA $2B
00:C923   8   8   LSR A
00:C924   8   8   BCC $00:C92B      ; A full reserve decrements only for odd post-decrement counts.
00:C926   8   8   LDX $2C
00:C928   8   8   DEC $1FB7,X       ; Change the selected raw byte.
00:C92B   8   8   LDA $2B
00:C92D   8   8   BNE $00:C936
00:C92F   8   8   JSR $CEAC         ; On completion repack before refreshing.
00:C932   8   8   STZ $34           ; Clear lock and return to navigation.
00:C934   8   8   STZ $03
00:C936   8   8   LDA #$30
00:C938   8   8   JSR $D521         ; Refresh health on every visit.
00:C93B   8   8   JSR $D485         ; Refresh the owned reserve prefix even when energy did not change.
00:C93E   8   8   RTS
```

### 00:C93F

Exit page return

```asm
; Source    M   X   Instruction       Interpretation
00:C93F   8   8   LDA $0A13
00:C942   8   8   BIT #$01          ; Right returns to the saved weapon before the left test.
00:C944   8   8   BEQ $00:C951
00:C946   8   8   LDA $28
00:C948   8   8   STA $0A
00:C94A   8   8   JSR $C80C         ; Activate the saved weapon.
00:C94D   8   8   LDA #$00
00:C94F   8   8   BRA $00:C968
```

### 00:C951

Test left.

```asm
; Source    M   X   Instruction       Interpretation
00:C951   8   8   BIT #$02          ; Test left.
00:C953   8   8   BEQ $00:C975
00:C955   8   8   LDA $1FB7         ; Again require the first reserve to be owned.
00:C958   8   8   BPL $00:C946      ; If absent, restore the weapon.
00:C95A   8   8   LDA #$16
00:C95C   8   8   STA $0A           ; Select the first reserve.
00:C95E   8   8   JSR $C8E9         ; Refresh the tank before the label on this path.
00:C961   8   8   LDA #$30          ; Replace the queue cursor with the label attribute.
00:C963   8   8   JSR $D415         ; Append the selected label.
00:C966   8   8   LDA #$02
00:C968   8   8   STA $02           ; Commit the page and clear phase.
00:C96A   8   8   STZ $03
00:C96C   8   8   JSR $C978         ; Deactivate Exit.
00:C96F   8   8   LDA #$1C
00:C971   8   8   JSL $01802B
00:C975   8   8   JMP $CF2E         ; Continue through the common update.
```

### 00:CB7B

Opening context

```asm
; Source    M   X   Instruction       Interpretation
00:CB7B   8   8   PHB
00:CB7C   8   8   PHD               ; Preserve the incoming pause direct page.
00:CB7D   8   8   PHP
00:CB7E   8   8   REP #$20
00:CB80  16   8   LDA #$0000
00:CB83  16   8   TCD               ; Set D to zero for setup work.
00:CB84  16   8   SEP #$20          ; Use byte A again.
```

### 00:CC6A

Setup calls the bulk path

```asm
; Source    M   X   Instruction       Interpretation
00:CC6A   8   8   JSL $04DA6B       ; Enable the interrupt gate before scheduling work.
00:CC6E   8   8   JSR $D485         ; Bulk reserve update precedes the initial cursor assignment.
00:CC71   8   8   JSR $8162         ; Separate requests with the scheduling helper.
00:CC74   8   8   LDA #$30
00:CC76   8   8   JSR $D521         ; Queue health.
00:CC79   8   8   JSR $8162
00:CC7C   8   8   LDA #$3C
00:CC7E   8   8   JSR $D415         ; Use the inactive label variant at setup.
00:CC81   8   8   JSR $8162
00:CC84   8   8   PLP               ; Restore the saved status.
```

### 00:CC85

Setup return to pause

```asm
; Source    M   X   Instruction       Interpretation
00:CC85   8   8   PLD               ; Restore pause D, then DBR.
00:CC86   8   8   PLB
00:CC87   8   8   RTS
```

### 00:CEAC

Repack when the reserve transfer finishes

```asm
; Source    M   X   Instruction       Interpretation
00:CEAC   8   8   STZ $0000         ; Clear the one-byte sum.
00:CEAF   8   8   LDX #$00
00:CEB1   8   8   LDA $1FB7,X       ; Read ownership from the sign bit.
00:CEB4   8   8   BPL $00:CEC4      ; A gap ends accumulation.
00:CEB6   8   8   AND #$1F          ; The sum uses five energy bits.
00:CEB8   8   8   CLC
00:CEB9   8   8   ADC $0000
00:CEBC   8   8   STA $0000         ; Accumulate the owned prefix.
00:CEBF   8   8   INX
00:CEC0   8   8   CPX #$04
00:CEC2   8   8   BNE $00:CEB1
00:CEC4   8   8   LDX #$00          ; Restart at slot zero for clearing.
00:CEC6   8   8   LDA #$80
00:CEC8   8   8   AND $1FB7,X       ; Preserve ownership only.
00:CECB   8   8   STA $1FB7,X       ; Clear all four payloads, including those beyond a gap.
00:CECE   8   8   INX
00:CECF   8   8   CPX #$04
00:CED1   8   8   BNE $00:CEC6
00:CED3   8   8   LDX #$00
00:CED5   8   8   LDA $0000         ; Read the remaining sum.
00:CED8   8   8   BEQ $00:CEF3      ; Zero needs no further store.
00:CEDA   8   8   CMP #$0E
00:CEDC   8   8   BCS $00:CEE5      ; Fourteen or more fills another complete slot.
00:CEDE   8   8   ORA #$80
00:CEE0   8   8   STA $1FB7,X       ; Store the final partial charge with ownership set.
00:CEE3   8   8   BRA $00:CEF3
```

### 00:CEE5

Subtract one capacity.

```asm
; Source    M   X   Instruction       Interpretation
00:CEE5   8   8   SEC               ; Subtract one capacity.
00:CEE6   8   8   SBC #$0E
00:CEE8   8   8   STA $0000
00:CEEB   8   8   LDA #$8E
00:CEED   8   8   STA $1FB7,X       ; Store the full byte $8E.
00:CEF0   8   8   INX
00:CEF1   8   8   BRA $00:CED5
```

### 00:CEF3

Return before the next refresh.

```asm
; Source    M   X   Instruction       Interpretation
00:CEF3   8   8   RTS               ; Return before the next refresh.
```

### 00:D415

Separate reserve-label record

```asm
; Source    M   X   Instruction       Interpretation
00:D415   8   8   STA $0001         ; Save the caller attribute outside the pause record.
00:D418   8   8   LDY $00A5         ; Read the same queue cursor.
00:D41B   8   8   LDA #$80
00:D41D   8   8   STA $0600,Y
00:D420   8   8   REP #$20
00:D422  16   8   LDA $A07D         ; Load the destination metadata word.
00:D425  16   8   STA $0601,Y
00:D428  16   8   SEP #$20
00:D42A   8   8   LDA #$0A
00:D42C   8   8   STA $0603,Y       ; Header length is ten bytes.
00:D42F   8   8   LDX #$00
00:D431   8   8   INY
00:D432   8   8   INY
00:D433   8   8   INY
00:D434   8   8   INY
00:D435   8   8   LDA $A07F,X       ; Scan until the terminator, five entries in this revision.
00:D438   8   8   BEQ $00:D448      ; A zero control byte ends the record.
00:D43A   8   8   STA $0600,Y
00:D43D   8   8   LDA $0001
00:D440   8   8   STA $0601,Y
00:D443   8   8   INX
00:D444   8   8   INY
00:D445   8   8   INY
00:D446   8   8   BRA $00:D435      ; Iterate once per two payload bytes.
```

### 00:D448

Separate reserve-label record

```asm
; Source    M   X   Instruction       Interpretation
00:D448   8   8   SEP #$20
00:D44A   8   8   STY $00A5         ; Publish the advanced cursor.
00:D44D   8   8   LDA $0001         ; Return the label attribute. This differs from the pair writer return.
00:D450   8   8   RTS
```

### 00:D485

Bulk reserve writer

```asm
; Source    M   X   Instruction       Interpretation
00:D485   8   8   LDX #$00          ; Start at slot zero.
00:D487   8   8   LDA $1FB7,X       ; Load a raw entry and use its sign for ownership.
00:D48A   8   8   BPL $00:D4AE      ; Stop at the first gap.
00:D48C   8   8   AND #$0F          ; Extract the same low nibble.
00:D48E   8   8   TAY
00:D48F   8   8   CMP #$0F
00:D491   8   8   BCC $00:D495
00:D493   8   8   LDY #$0E          ; Clamp fifteen to fourteen.
00:D495   8   8   PHX               ; Save the slot across a writer that doubles X.
00:D496   8   8   TXA
00:D497   8   8   ASL A
00:D498   8   8   CLC
00:D499   8   8   ADC #$16
00:D49B   8   8   CMP $0A           ; Compare its even cursor value with the current direct page at +$0A.
00:D49D   8   8   BNE $00:D4A3
00:D49F   8   8   LDA #$2C          ; Choose the selected attribute on equality.
00:D4A1   8   8   BRA $00:D4A5
```

### 00:D4A3

Otherwise choose the inactive attribute.

```asm
; Source    M   X   Instruction       Interpretation
00:D4A3   8   8   LDA #$38          ; Otherwise choose the inactive attribute.
00:D4A5   8   8   JSR $D4AF         ; Append the same pair used by both cursor helpers.
00:D4A8   8   8   PLX               ; Restore the undoubled slot.
00:D4A9   8   8   INX
00:D4AA   8   8   CPX #$04          ; Stop after at most four pairs.
00:D4AC   8   8   BNE $00:D487
00:D4AE   8   8   RTS               ; Return after appending sixteen bytes per visited slot.
```

### 00:D4AF

Common two-record writer

```asm
; Source    M   X   Instruction       Interpretation
00:D4AF   8   8   STA $0006         ; Save the attribute at absolute $0006.
00:D4B2   8   8   STY $0000         ; Save the incoming display amount at absolute $0000.
00:D4B5   8   8   TXA
00:D4B6   8   8   ASL A
00:D4B7   8   8   TAX               ; Double the slot into a word-table displacement.
00:D4B8   8   8   LDY $00A5         ; Load the old queue byte cursor into Y and retain it until return.
00:D4BB   8   8   LDA #$80
00:D4BD   8   8   STA $0600,Y       ; Store the first transfer mode.
00:D4C0   8   8   STA $0608,Y       ; Start the next header eight bytes later.
00:D4C3   8   8   REP #$20          ; Widen A for addresses. Indexes remain bytes.
00:D4C5  16   8   LDA $9FA2,X       ; Read one little-endian VRAM word address from bank six.
00:D4C8  16   8   STA $0601,Y       ; Install the upper destination.
00:D4CB  16   8   CLC
00:D4CC  16   8   ADC #$0020        ; Add 32 words to address the lower row.
00:D4CF  16   8   STA $0609,Y       ; Install that destination in the second header.
00:D4D2  16   8   SEP #$20          ; Restore byte A.
00:D4D4   8   8   LDA #$04
00:D4D6   8   8   STA $0603,Y       ; First payload length is four.
00:D4D9   8   8   STA $060B,Y       ; Second payload length is also four.
00:D4DC   8   8   LDA $0006
00:D4DF   8   8   STA $0605,Y       ; Copy the requested attribute into the left word of each pair.
00:D4E2   8   8   STA $060D,Y
00:D4E5   8   8   LDA $0006
00:D4E8   8   8   ORA #$40          ; Set bit six only for the right column.
00:D4EA   8   8   STA $0607,Y
00:D4ED   8   8   STA $060F,Y       ; Finish the second right-side attribute.
00:D4F0   8   8   LDA $0000
00:D4F3   8   8   CMP #$06          ; Split the displayed fill at six.
00:D4F5   8   8   BCC $00:D4FB      ; Lower values contribute directly to the bottom row.
00:D4F7   8   8   LDA #$26          ; Amounts six and above use the saturated bottom row.
00:D4F9   8   8   BRA $00:D4FE
```

### 00:D4FB

Form the unsaturated lower value.

```asm
; Source    M   X   Instruction       Interpretation
00:D4FB   8   8   CLC               ; Form the unsaturated lower value.
00:D4FC   8   8   ADC #$20
00:D4FE   8   8   STA $060C,Y       ; Lower left uses the capped amount.
00:D501   8   8   STA $060E,Y       ; Lower right shares that amount.
00:D504   8   8   LDA $0000
00:D507   8   8   SEC
00:D508   8   8   SBC #$06          ; Compute excess above six.
00:D50A   8   8   BMI $00:D511      ; Negative excess is clamped to zero.
00:D50C   8   8   CLC
00:D50D   8   8   ADC #$27          ; Add nonnegative excess to the upper base.
00:D50F   8   8   BRA $00:D513
```

### 00:D511

Zero excess uses the base unchanged.

```asm
; Source    M   X   Instruction       Interpretation
00:D511   8   8   LDA #$27          ; Zero excess uses the base unchanged.
00:D513   8   8   STA $0604,Y       ; Upper left receives this amount.
00:D516   8   8   STA $0606,Y       ; Upper right shares that amount.
00:D519   8   8   TYA               ; Reload the old byte cursor from Y.
00:D51A   8   8   CLC
00:D51B   8   8   ADC #$10          ; Add sixteen with carry explicitly clear.
00:D51D   8   8   STA $00A5         ; Publish only after both records have been filled.
00:D520   8   8   RTS               ; Return straight to the caller of the selected or former helper, or to the bulk loop.
```

### 00:801A

Interrupt copy and default bank

```asm
; Source    M   X   Instruction       Interpretation
00:801A   8   8   LDA #$08
00:801C   8   8   PHA
00:801D   8   8   PLB               ; Select source data bank $08.
00:801E   8   8   REP #$30
00:8020  16  16   LDA #$8623
00:8023  16  16   SEC
00:8024  16  16   SBC #$8000
00:8027  16  16   AND #$FFFE        ; Round the last displacement down to an even offset.
00:802A  16  16   TAX
00:802B  16  16   LDA $8000,X       ; Read words from the source in reverse order.
00:802E  16  16   STA $7E2000,X     ; Copy into $7E:2000 plus the same displacement.
00:8032  16  16   DEX
00:8033  16  16   DEX
00:8034  16  16   BPL $00:802B      ; Stop after the word at offset zero.
00:8036  16  16   SEP #$30
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Set the ordinary DBR to $06.
```

### 08:8000

NMI source, executing from $7E:2000

Executed from `7E:2000` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8000  7E:2000   8   8   REP #$38          ; Select word registers and binary arithmetic.
08:8002  7E:2002  16  16   PHA
08:8003  7E:2003  16  16   PHX
08:8004  7E:2004  16  16   PHY
08:8005  7E:2005  16  16   PHD
08:8006  7E:2006  16  16   PHB
08:8007  7E:2007  16  16   LDA #$0000
08:800A  7E:200A  16  16   TCD               ; Use direct page zero.
08:800B  7E:200B  16  16   SEP #$30          ; Return to byte widths.
08:800D  7E:200D   8   8   LDA #$06
08:800F  7E:200F   8   8   PHA
08:8010  7E:2010   8   8   PLB               ; Set DBR six for the low RAM mirrors.
08:8011  7E:2011   8   8   STZ $1E18
08:8014  7E:2014   8   8   INC $09CF
08:8017  7E:2017   8   8   LDA $4210
08:801A  7E:201A   8   8   LDA #$01
08:801C  7E:201C   8   8   STA $4200
08:801F  7E:201F   8   8   LDA #$80
08:8021  7E:2021   8   8   STA $2100         ; Force blank before the display update.
08:8024  7E:2024   8   8   JSR $22E0         ; Short call stays in runtime bank $7E.
```

### 08:82E0

Display dispatcher at $7E:22E0

Executed from `7E:22E0` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:82E0  7E:22E0   8   8   LDX #$04          ; Default to entry four.
08:82E2  7E:22E2   8   8   LDA $09D5
08:82E5  7E:22E5   8   8   BNE $08:82EF      ; A nonzero override leaves that selection intact.
08:82E7  7E:22E7   8   8   LDA $C3
08:82E9  7E:22E9   8   8   STA $4200
08:82EC  7E:22EC   8   8   LDX $09D1         ; Otherwise use the current route byte.
08:82EF  7E:22EF   8   8   JMP ($22F2,X)     ; The runtime word table at $7E:22F2 is copied from $08:82F2.
```

### 08:82F8

Ordinary queue route

Executed from `7E:22F8` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:82F8  7E:22F8   8   8   STZ $09D2         ; Clear the pending byte on route zero.
08:82FB  7E:22FB   8   8   LDA #$60
08:82FD  7E:22FD   8   8   STA $4207
08:8300  7E:2300   8   8   STA $4209
08:8303  7E:2303   8   8   LDA $09CE         ; Inspect both guards.
08:8306  7E:2306   8   8   ORA $09D0
08:8309  7E:2309   8   8   BNE $08:832B      ; A set guard skips the queue call here.
08:830B  7E:230B   8   8   JSR $2043
08:830E  7E:230E   8   8   JSR $219D         ; Enter the transfer consumer at $7E:219D.
08:8311  7E:2311   8   8   JSR $2388         ; Continue with the separate guarded update.
```

### 08:8332

Route two

Executed from `7E:2332` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8332  7E:2332   8   8   BRA $08:8303      ; Reuse the guard check without repeating route-zero initialization.
```

### 08:833F

Alternate route

Executed from `7E:233F` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:833F  7E:233F   8   8   JSR $2043
08:8342  7E:2342   8   8   JSR $219D         ; The alternate path also invokes the queue consumer.
```

### 08:819D

Transfer consumer selector

Executed from `7E:219D` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:819D  7E:219D   8   8   LDA $A3           ; Read the fixed transfer request mask.
08:819F  7E:219F   8   8   BNE $08:81A4      ; A nonzero mask takes the earlier transfer path.
08:81A1  7E:21A1   8   8   JMP $2236         ; Zero jumps straight to the queue stage at $7E:2236.
```

### 08:8234

Inline queue consumer in the copied interrupt handler

Executed from `7E:2234` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8234  7E:2234   8   8   SEP #$30          ; Normalize widths after the fixed requests.
08:8236  7E:2236   8   8   JSR $25D6         ; The zero-mask shortcut enters here with byte registers.
08:8239  7E:2239   8   8   LDA $A4           ; Check the separate fixed-stride list first.
08:823B  7E:223B   8   8   BEQ $08:827F      ; A zero cursor skips directly to the inline list.
08:823D  7E:223D   8   8   LDA #$18
08:823F  7E:223F   8   8   STA $4301
08:8242  7E:2242   8   8   LDA #$01
08:8244  7E:2244   8   8   STA $4300
08:8247  7E:2247   8   8   LDX #$00
08:8249  7E:2249   8   8   LDA $0500,X       ; Read the first list at its own base.
08:824C  7E:224C   8   8   STA $2115
08:824F  7E:224F   8   8   REP #$21
08:8251  7E:2251  16   8   LDA $0501,X
08:8254  7E:2254  16   8   STA $2116
08:8257  7E:2257  16   8   LDA $0503,X
08:825A  7E:225A  16   8   STA $4305
08:825D  7E:225D  16   8   LDA $0505,X       ; It has an explicit source pointer.
08:8260  7E:2260  16   8   STA $4302
08:8263  7E:2263  16   8   SEP #$20
08:8265  7E:2265   8   8   LDA $0507,X
08:8268  7E:2268   8   8   STA $4304
08:826B  7E:226B   8   8   LDA #$01
08:826D  7E:226D   8   8   STA $420B
08:8270  7E:2270   8   8   TXA
08:8271  7E:2271   8   8   ADC #$08          ; Advance by eight bytes per entry of that list.
08:8273  7E:2273   8   8   BCS $08:8273      ; Carry branches to the same instruction. Ordinary lengths stay below wrap.
08:8275  7E:2275   8   8   TAX
08:8276  7E:2276   8   8   CPX $A4
08:8278  7E:2278   8   8   BNE $08:8249
08:827A  7E:227A   8   8   STZ $A4           ; Clear the first cursor.
08:827C  7E:227C   8   8   STZ $1F38
08:827F  7E:227F   8   8   LDA $A5           ; Read the inline end offset published by the pause helper.
08:8281  7E:2281   8   8   BEQ $08:82CC      ; Skip the inline list when empty.
08:8283  7E:2283   8   8   LDA #$01
08:8285  7E:2285   8   8   STA $4300         ; Select a two-port transfer.
08:8288  7E:2288   8   8   LDA #$18
08:828A  7E:228A   8   8   STA $4301         ; Direct it to the VRAM data ports.
08:828D  7E:228D   8   8   CLC               ; Clear carry before the first offset calculation.
08:828E  7E:228E   8   8   LDX #$00          ; Start at byte zero of the list.
08:8290  7E:2290   8   8   LDA $0600,X       ; Copy the record mode to $2115.
08:8293  7E:2293   8   8   STA $2115
08:8296  7E:2296   8   8   LDA $0601,X       ; Read the destination word in two byte accesses.
08:8299  7E:2299   8   8   STA $2116
08:829C  7E:229C   8   8   LDA $0602,X
08:829F  7E:229F   8   8   STA $2117
08:82A2  7E:22A2   8   8   LDA $0603,X       ; Read the one-byte payload length.
08:82A5  7E:22A5   8   8   STA $4305
08:82A8  7E:22A8   8   8   STZ $4306         ; Clear the high byte of the transfer count.
08:82AB  7E:22AB   8   8   INX               ; Advance past the four-byte header.
08:82AC  7E:22AC   8   8   INX
08:82AD  7E:22AD   8   8   INX
08:82AE  7E:22AE   8   8   INX
08:82AF  7E:22AF   8   8   STX $4302         ; Install the offset of the inline payload.
08:82B2  7E:22B2   8   8   LDA #$06
08:82B4  7E:22B4   8   8   STA $4303         ; Source high byte six makes the base $0600.
08:82B7  7E:22B7   8   8   STZ $4304         ; The DMA source bank is zero.
08:82BA  7E:22BA   8   8   LDA #$01
08:82BC  7E:22BC   8   8   STA $420B         ; Trigger this record.
08:82BF  7E:22BF   8   8   TXA
08:82C0  7E:22C0   8   8   ADC $05FF,X       ; Add the saved length to the payload offset.
08:82C3  7E:22C3   8   8   BCS $08:82C3      ; Carry takes a self-branch. This is not an alternate record type.
08:82C5  7E:22C5   8   8   TAX
08:82C6  7E:22C6   8   8   CPX $A5           ; Compare the next header offset with the published end.
08:82C8  7E:22C8   8   8   BNE $08:8290      ; A valid earlier offset leaves carry clear for the next addition.
08:82CA  7E:22CA   8   8   STZ $A5           ; Clear the cursor only after the complete list.
08:82CC  7E:22CC   8   8   JMP $244E         ; Continue to the separate stage at $7E:244E.
```

## Sources

- `docs/parity/native-code/x3/x3-pause-open.md`
- `docs/parity/native-code/x3/x3-sub-tanks.md`
- `XSharpShared/Engine/Menus/X3PauseMenuController.cs`
- `XSharpShared/Engine/Menus/X3PauseMenuRaster.cs`
- `XSharp/Engine/SubTanks.cs`
- `XSharp/Engine/Games/GameManager.cs`
- `XSharp/Engine/NativePauseMenu.cs`
- `XSharp.Tests/PauseNavigationCapture.cs`
- `docs/parity/pause-menus/x3-navigation.csv`
- `XSharp.Tests/X3PauseMenuTests.cs`
- `XSharp.Tests/NativeReserveTransferTests.cs`

## Open questions

- Static review of control flow and transfer metadata only. No artwork or display payload is reproduced. No game, frame capture, emulator, build or test executable was run. Interrupt timing, actual display state and queue occupancy were not measured.
- Cursor-to-slot conversion assumes one of the four even reserve offsets selected by these callers. The writer relies on valid input and available queue space. No normal wrap is demonstrated.
- The setup path installs D=0 earlier than its bulk refresh. The live selection comparison in that context depends on the then-current direct page and scratch state. The active pause path explicitly installs $1ED8. No setup-time selection is inferred.
- The XSharp transfer test initializes all four ownership slots. Forced reserve cursors in the navigation fixture do not establish ordinary reachability of an unowned former slot.

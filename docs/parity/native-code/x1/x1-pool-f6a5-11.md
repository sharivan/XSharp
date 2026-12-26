# X1 — Charged Chameleon Sting admission, protection and delayed release

Static X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. The player weapon pool has no direct stage placement family. Selector $04 and request $04 map to weapon ID $11. A normal request for the same selector maps to $08. Only $11 among the 30 directory words reaches $83:9B7D. The child sets two protection bytes at setup, runs 480 active updates and frees its record on the next controller dispatch. The timer transitions at 360 and 120 remaining change the blink pair. On expiry both later helpers still run. Retirement clears $0C31 but leaves the combined gate $0C32 for the player to recompute.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Weapon at D | +$00 | 1 | Active byte. The allocation scan tests this plus the phase as a single word. | `82:8343`, `81:93E8`, `81:9478`, `82:83A5` |
| Weapon at D | +$01 | 1 | Even phase offset zero, two or four, independent of the actor ID. | `83:9B7D`, `83:9B8A`, `83:9BE8` |
| Weapon at D | +$0A | 1 | The mapper replaces the provisional result with the final weapon ID. | `81:94BC`, `81:952C`, `80:D449` |
| Weapon at D | +$0E | 1 | Request sign cleared before dispatch. This controller toggles the separate player byte instead. | `80:D423`, `80:D447`, `82:83A9` |
| Weapon at D | +$22 | 4 | Integer position backup made only on the normal pass. | `80:D43D`, `80:D441` |
| Weapon at D | +$30 | 1 | Set to two during setup. No local countdown reads it. | `83:9B8C` |
| Weapon at D | +$37 | 2 | Little-endian remaining duration. This word counts down regardless of player health. | `83:9B9C`, `83:9BA0`, `83:9BE0`, `83:9BEB` |
| Weapon at D | +$39 | 1 | Even request selector from zero through fourteen. Held updates leave the index unchanged. | `83:9BA2`, `83:9C2F`, `83:9C35` |
| Weapon at D | +$3A | 1 | Six-update divider for both normal and held requests. | `83:9BA6`, `83:9C22`, `83:9C28` |
| Weapon at D | +$3B | 1 | Blink index zero to five. Word increments at the two thresholds preserve the adjacent countdown for valid indices. | `83:9BA8`, `83:9BF2`, `83:9BFB`, `83:9C11` |
| Weapon at D | +$3C | 1 | Blink countdown. It only advances on nonzero masked health. | `83:9BAC`, `83:9C09`, `83:9C17` |
| Player at $0BA8 | +$0E | 1 | Player request $0BB6. Bit zero is toggled during the cloak. Healthy retirement assigns one to the full byte. | `83:9C19`, `83:9C1E`, `83:9BCE` |
| Player at $0BA8 | +$27 | 1 | Player health at $0BCF. Mask out bit 7 before blink and retirement checks. | `83:9BC5`, `83:9C02` |
| Player at $0BA8 | +$30 | 1 | Additional source in the combined player gate, independent of the cloak. | `81:8145` |
| Player at $0BA8 | +$33 | 1 | Even weapon selector. Four indexes Sting. The energy code loads a word starting here. | `81:9A3F`, `81:94CE`, `81:94D4`, `81:951A` |
| Player at $0BA8 | +$35 | 1 | Total player projectiles at $0BDD. Acquired before controller initialization and returned on retirement. | `81:93AB`, `81:93E6`, `81:9476`, `83:9BBC` |
| Player at $0BA8 | +$3D | 1 | Late suppression byte. Both admission paths check it after spending energy. | `81:93E2`, `81:9472` |
| Player at $0BA8 | +$59 | 1 | Pending request. Only value four adds the special charged surcharge and ID adjustment. | `81:98A2`, `81:94A5`, `81:94F3`, `81:9428` |
| Player at $0BA8 | +$5B | 1 | Release level indexing the request table. | `81:989B`, `81:989D` |
| Player at $0BA8 | +$67 | 1 | Player quota $0C0F. A table refresh supplies one for Sting, setup increments it and retirement decrements it. | `81:9A46`, `81:93AD`, `83:9B97`, `83:9BC2` |
| Player at $0BA8 | +$7D | 1 | Charged ownership at $0C25. Nonzero changes charge release and blocks the expensive mapper path. | `81:9895`, `81:94AD`, `83:9B94`, `83:9BBF` |
| Player at $0BA8 | +$89 | 1 | Cloak source $0C31. Initialized to two and cleared on retirement. | `83:9B8E`, `81:8147`, `83:9BB9` |
| Player at $0BA8 | +$8A | 1 | Combined gate $0C32. Recomputed from $1F0C, +$30 and +$89. Shared by contact selection and wall handling. | `83:9B91`, `81:8149`, `84:9B12`, `81:88D6` |
| Low WRAM | $1F0D | 1 | One-based firing marker. ID $11 publishes $12 before the late activation test. | `81:93B1`, `81:93CC`, `81:945E` |
| Low WRAM | $1F1A | 1 | Shared hold flag. Nonzero substitutes the default selector once every six updates. | `83:9C2A`, `83:9C49` |
| Low WRAM | $1F89 | 2 | Sting energy word at $1F85 plus four. Bits 8 to 13 test availability. Arithmetic clamps both debits to zero and sets the high two flags. | `81:94D6`, `81:94ED`, `81:94FD`, `81:950F` |
| ROM bank $86 | $BA71 | 5 | Level to pending request. Entry one contains four. | `81:989F` |
| ROM bank $86 | $BA96 | 2 | Sting ordinary cost $0080 at selector offset four. | `81:94E2` |
| ROM bank $86 | $BAA8 | 2 | Charged extra cost $0380. The two debits sum to $0400 when sufficient energy is present. | `81:9504` |
| ROM bank $86 | $BABA | 1 | Sting quota one, indexed by half the weapon selector. | `81:9A43` |
| ROM bank $86 | $BB31 | 1 | Zero at one-based marker $12 skips optional pose setup in both firing paths. | `81:93F7`, `81:9487` |
| ROM bank $86 | $BFA8 | 6 | Blink countdown pairs (2,1), (1,1), (4,1). A healthy uninterrupted count gives 40, 120 and 24 hidden pre-update samples respectively. | `83:9C14` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F6C7` | `36 F7` | `80` | `80:F736` | `80:D44D` | ID 11 selects the bank $80 word at 80F6C7. |
| `80:F737` | `7D 9B 83` | encoded | `83:9B7D` | `80:F736` | Three-byte controller address for ID 11 selects the bank $80 word at 80F6C7. |
| `80:D400` | `39 D4` | `80` | `80:D439` | `80:D3FF` | Normal entry with coordinate backup. |
| `80:D41F` | `43 D4` | `80` | `80:D443` | `80:D41E` | Restricted entry without backup. |
| `80:D428` | `B4 80 82` | encoded | `82:80B4` | `80:D427` | Service the previous request without advancing the slot. |
| `83:9B82` | `88 9B` | `83` | `83:9B88` | `83:9B7F` | Cloak phase offset 00. Initialize protection. |
| `83:9B84` | `AF 9B` | `83` | `83:9BAF` | `83:9B7F` | Cloak phase offset 02. Run three ordered helpers. |
| `83:9B86` | `B9 9B` | `83` | `83:9BB9` | `83:9B7F` | Cloak phase offset 04. Release the player and slot. |
| `83:9BB0` | `DE 9B` | `83` | `83:9BDE` | `83:9BAF` | Check duration. |
| `83:9BB3` | `02 9C` | `83` | `83:9C02` | `83:9BB2` | Advance blink. |
| `83:9BB6` | `22 9C` | `83` | `83:9C22` | `83:9BB5` | Check six-update divider. |
| `83:9BD7` | `11 80 82` | encoded | `82:8011` | `83:9BD6` | Retirement selector. |
| `83:9BDB` | `A3 83 82` | encoded | `82:83A3` | `83:9BDA` | Release record. |
| `83:9C41` | `11 80 82` | encoded | `82:8011` | `83:9C40` | Ordinary periodic selector. |
| `83:9C4D` | `11 80 82` | encoded | `82:8011` | `83:9C4C` | Held periodic selector. |
| `81:93C1` | `3E 83 82` | encoded | `82:833E` | `81:93C0` | Main weapon slot search. |
| `81:9453` | `3E 83 82` | encoded | `82:833E` | `81:9452` | Alternate weapon slot search. |
| `81:93C7` | `A5 94` | `81` | `81:94A5` | `81:93C6` | Map main request. |
| `81:9459` | `A5 94` | `81` | `81:94A5` | `81:9458` | Map alternate request. |
| `81:93EF` | `3D 9D` | `81` | `81:9D3D` | `81:93EE` | Skip the secondary allocation for Sting. |
| `81:947F` | `3D 9D` | `81` | `81:9D3D` | `81:947E` | Same secondary guard on the alternate path. |
| `84:9B20` | `0E 9C 84` | encoded | `84:9C0E` | `84:9B1F` | Test direct player overlap. |
| `84:9B36` | `0E 9C 84` | encoded | `84:9C0E` | `84:9B35` | Test alternate vehicle overlap. |
| `81:8432` | `A8 93` | `81` | `81:93A8` | `81:8431` | Walk action calls normal player weapon admission. |
| `81:83C2` | `2B 94` | `81` | `81:942B` | `81:83C1` | Alternate firing action passes its own pose argument. |
| `81:88DB` | `D3 9C` | `81` | `81:9CD3` | `81:88DA` | Wall descriptor probe suppressed by the combined gate. |
| `81:88E2` | `7C 96` | `81` | `81:967C` | `81:88E1` | Wall descriptor $3E response. |
| `81:88E9` | `CB 96` | `81` | `81:96CB` | `81:88E8` | Wall descriptor $3F response. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D3F3

Walk the normal player weapon pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D3F3   8   8   REP #$20
80:D3F5  16   8   LDA #$1228        ; The first direct page is $1228.
80:D3F8  16   8   TCD
80:D3F9  16   8   SEP #$30
80:D3FB   8   8   LDA $00
80:D3FD   8   8   BEQ $80:D402      ; Skip zero status even if the rest of the record contains old data.
80:D3FF   8   8   JSR $D439         ; Back up integer coordinates and dispatch the weapon.
80:D402   8   8   REP #$21
80:D404  16   8   TDC
80:D405  16   8   ADC #$0040        ; Stride $40 gives eight candidates before $1428.
80:D408  16   8   CMP #$1428
80:D40B  16   8   BCC $80:D3F8
80:D40D  16   8   SEP #$30
80:D40F   8   8   RTS
```

### 80:D410

Only dispatch sign-set records in the restricted pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D410   8   8   REP #$20
80:D412  16   8   LDA #$1228
80:D415  16   8   TCD
80:D416  16   8   SEP #$30
80:D418   8   8   LDA $00
80:D41A   8   8   BEQ $80:D42B
80:D41C   8   8   BPL $80:D423      ; New status one takes the positive branch, so its duration does not advance here.
80:D41E   8   8   JSR $D443         ; Negative records enter after coordinate backup.
80:D421   8   8   BRA $80:D42B      ; Skip the old-request check.
```

### 80:D423

Check an existing request for positive status and advance.

```asm
; Source    M   X   Instruction       Interpretation
80:D423   8   8   LDA $0E
80:D425   8   8   BPL $80:D42B      ; No request sign means no service.
80:D427   8   8   JSL $8280B4       ; Check the previous request without calling the controller.
80:D42B   8   8   REP #$21
80:D42D  16   8   TDC
80:D42E  16   8   ADC #$0040
80:D431  16   8   CMP #$1428        ; Use the same eight records as the normal pass.
80:D434  16   8   BCC $80:D415
80:D436  16   8   SEP #$30
80:D438   8   8   RTS
```

### 80:D439

Back up the integer coordinate words for the normal pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D439   8   8   REP #$20
80:D43B  16   8   LDA $05
80:D43D  16   8   STA $22           ; Save X at +$22.
80:D43F  16   8   LDA $08
80:D441  16   8   STA $24           ; Save Y at +$24.
```

### 80:D443

Index the weapon directory from both passes.

```asm
; Source    M   X   Instruction       Interpretation
80:D443   8   8   SEP #$20
80:D445   8   8   LDA #$80
80:D447   8   8   TRB $0E           ; Clear the request sign before dispatch.
80:D449   8   8   LDA $0A           ; ID $11 becomes a byte offset of $22.
80:D44B   8   8   ASL A
80:D44C   8   8   TAX
80:D44D   8   8   JMP ($F6A5,X)     ; The indexed jump uses a program-bank word. The caller supplied the return address.
```

### 80:F736

Bridge the local table to the long controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F736   8   8   JSL $839B7D       ; Long call with D on the current slot. ID 11 selects the bank $80 word at 80F6C7.
80:F73A   8   8   RTS               ; Return to the slot sweep after the long return.
```

### 83:9B7D

Dispatch three phases with an already doubled byte.

```asm
; Source    M   X   Instruction       Interpretation
83:9B7D   8   8   LDX $01           ; Read the raw phase offset from the current slot.
83:9B7F   8   8   JMP ($9B82,X)     ; Use words in the current program bank. The phase table precedes the initializer.
```

### 83:9B88

Acquire protection and seed the timers without moving the weapon.

```asm
; Source    M   X   Instruction       Interpretation
83:9B88   8   8   LDA #$02
83:9B8A   8   8   STA $01           ; Set the next phase to two. Setup itself does not consume a duration tick.
83:9B8C   8   8   STA $30           ; Store two in the weapon record at +$30.
83:9B8E   8   8   STA $0C31         ; Publish two to player +$89.
83:9B91   8   8   STA $0C32         ; Write the combined gate immediately, before its next normal rebuild.
83:9B94   8   8   INC $0C25         ; Acquire one charged ownership count.
83:9B97   8   8   INC $0C0F         ; Increment the player projectile quota while active.
83:9B9A   8   8   LDA #$E0
83:9B9C   8   8   STA $37           ; The low and high bytes form the little-endian duration $01E0.
83:9B9E   8   8   LDA #$01
83:9BA0   8   8   STA $38
83:9BA2   8   8   STZ $39           ; Start the periodic selector at offset zero.
83:9BA4   8   8   LDA #$06
83:9BA6   8   8   STA $3A           ; The first periodic request comes six active calls later.
83:9BA8   8   8   STZ $3B           ; Start the blink index at zero with two updates until the first toggle.
83:9BAA   8   8   LDA #$02
83:9BAC   8   8   STA $3C
83:9BAE   8   8   RTL
```

### 83:9BAF

Run the duration, blink and periodic handlers in order.

```asm
; Source    M   X   Instruction       Interpretation
83:9BAF   8   8   JSR $9BDE         ; The duration helper can select phase four. There is no phase recheck here.
83:9BB2   8   8   JSR $9C02         ; The blink gate observes any newly selected pair on this same update.
83:9BB5   8   8   JSR $9C22         ; The sixth-update service runs even on the update reaching zero.
83:9BB8   8   8   RTL
```

### 83:9BB9

Drop ownership on a separate dispatch and reset the record.

```asm
; Source    M   X   Instruction       Interpretation
83:9BB9   8   8   STZ $0C31         ; Clear player +$89. The player recomputes +$8A independently.
83:9BBC   8   8   DEC $0BDD         ; Return the owner count acquired by player admission.
83:9BBF   8   8   DEC $0C25         ; Release the charged ownership added by this initializer.
83:9BC2   8   8   DEC $0C0F         ; Undo the temporary quota increment.
83:9BC5   8   8   LDA $0BCF
83:9BC8   8   8   AND #$7F          ; Mask the upper health flag before checking for zero.
83:9BCA   8   8   BEQ $83:9BD1
83:9BCC   8   8   LDA #$01
83:9BCE   8   8   STA $0BB6         ; Write one to the entire request byte only for nonzero masked health.
83:9BD1   8   8   REP #$10
83:9BD3   8  16   LDY #$0104        ; Issue selector $0104 even on the zero-health path.
83:9BD6   8  16   JSL $828011
83:9BDA   8  16   JML $8283A3       ; Tail transfer to the general projectile reset with X still wide.
```

### 83:9BDE

Predecrement the 16-bit duration and schedule release at zero.

```asm
; Source    M   X   Instruction       Interpretation
83:9BDE   8   8   REP #$20
83:9BE0  16   8   DEC $37           ; Starting from 480, reach zero on active call 480.
83:9BE2  16   8   BNE $83:9BEB
83:9BE4  16   8   SEP #$20
83:9BE6   8   8   LDA #$04
83:9BE8   8   8   STA $01           ; Schedule phase four without freeing the record yet.
83:9BEA   8   8   RTS               ; Return to the blink helper on this same update.
```

### 83:9BEB

Move to the next cadence pair at exact remaining durations.

```asm
; Source    M   X   Instruction       Interpretation
83:9BEB  16   8   LDA $37
83:9BED  16   8   CMP #$0168        ; 360 remaining occurs on active call 120.
83:9BF0  16   8   BNE $83:9BF6
83:9BF2  16   8   INC $3B           ; Both INC operations use 16-bit A. They change the low index byte by two without resetting the adjacent countdown for valid indices.
83:9BF4  16   8   INC $3B
83:9BF6  16   8   CMP #$0078        ; 120 remaining occurs on active call 360.
83:9BF9  16   8   BNE $83:9BFF
83:9BFB  16   8   INC $3B           ; Advance to the final pair, preserving parity and current time to toggle.
83:9BFD  16   8   INC $3B
83:9BFF  16   8   SEP #$20
83:9C01   8   8   RTS
```

### 83:9C02

Gate blinking on player health and alternate durations by index parity.

```asm
; Source    M   X   Instruction       Interpretation
83:9C02   8   8   LDA $0BCF
83:9C05   8   8   AND #$7F
83:9C07   8   8   BEQ $83:9C21      ; Zero masked health freezes only this blink helper.
83:9C09   8   8   DEC $3C           ; Count eligible updates. A new pair does not force an immediate toggle.
83:9C0B   8   8   BNE $83:9C21
83:9C0D   8   8   LDA $3B
83:9C0F   8   8   EOR #$01          ; Flip only bit zero, keeping the cadence pair selected by the duration.
83:9C11   8   8   STA $3B
83:9C13   8   8   TAX
83:9C14   8   8   LDA $BFA8,X       ; Read one of six bytes at DBR $86.
83:9C17   8   8   STA $3C
83:9C19   8   8   LDA $0BB6
83:9C1C   8   8   EOR #$01          ; Toggle the low bit of the player request, preserving the upper bits.
83:9C1E   8   8   STA $0BB6
83:9C21   8   8   RTS
```

### 83:9C22

Run the periodic selector every sixth active call.

```asm
; Source    M   X   Instruction       Interpretation
83:9C22   8   8   DEC $3A
83:9C24   8   8   BNE $83:9C46      ; A nonzero divider returns without consulting the global gate.
83:9C26   8   8   LDA #$06
83:9C28   8   8   STA $3A           ; Reload before checking the gate, including on the fallback path.
83:9C2A   8   8   LDA $1F1A
83:9C2D   8   8   BNE $83:9C47      ; A nonzero gate leaves the saved selector unchanged.
83:9C2F   8   8   LDA $39
83:9C31   8   8   INC A
83:9C32   8   8   INC A
83:9C33   8   8   AND #$0E          ; Advance by two and wrap to even offsets zero through fourteen.
83:9C35   8   8   STA $39
83:9C37   8   8   REP #$31
83:9C39  16  16   AND #$00FF
83:9C3C  16  16   ADC #$01A0        ; Add the offset to $01A0. The first ordinary request uses $01A2.
83:9C3F  16  16   TAY
83:9C40  16  16   JSL $828011       ; With no holds there are eighty requests, the last at $01A0 on expiry.
83:9C44  16  16   SEP #$30
83:9C46   8   8   RTS
```

### 83:9C47

Substitute a fixed request when the shared gate is set.

```asm
; Source    M   X   Instruction       Interpretation
83:9C47   8   8   REP #$10
83:9C49   8  16   LDY #$0104        ; Use the same selector as retirement without modifying +$39.
83:9C4C   8  16   JSL $828011
83:9C50   8  16   SEP #$10          ; Return to byte index width for subsequent dispatch.
83:9C52   8   8   RTS
```

### 82:83A3

Clear four words and return directly to the bridge.

```asm
; Source    M   X   Instruction       Interpretation
82:83A3   8  16   REP #$20
82:83A5  16  16   STZ $00           ; Clear the status and phase word tested by allocation.
82:83A7  16  16   STZ $02
82:83A9  16  16   STZ $0E           ; Clear request and marker together.
82:83AB  16  16   STZ $2C           ; Clear the word at +$2C. The old timers survive until setup overwrites them.
82:83AD  16  16   SEP #$20
82:83AF   8  16   RTL
```

### 81:9A3F

Refresh projectile quota from the current weapon index.

```asm
; Source    M   X   Instruction       Interpretation
81:9A3F   8   8   LDA $33
81:9A41   8   8   LSR A             ; Halve the even selector for the one-byte entries.
81:9A42   8   8   TAX
81:9A43   8   8   LDA $BAB8,X       ; Selector four reads $86BABA, whose byte is one.
81:9A46   8   8   STA $67           ; The charged initializer later increments this byte.
```

### 81:93A8

Check player admission before requesting the first free slot.

```asm
; Source    M   X   Instruction       Interpretation
81:93A8   8   8   STA $0000
81:93AB   8   8   LDA $35           ; Compare total active player shots with the current quota.
81:93AD   8   8   CMP $67
81:93AF   8   8   BCS $81:9426
81:93B1   8   8   LDA $1F0D
81:93B4   8   8   BNE $81:9426      ; Another nonzero firing marker prevents a second admission.
81:93B6   8   8   LDA $33
81:93B8   8   8   CMP #$08
81:93BA   8   8   BNE $81:93C0      ; Sting uses selector four, bypassing the special selector-eight test.
81:93BC   8   8   LDA $7D
81:93BE   8   8   BNE $81:9426
81:93C0   8   8   JSL $82833E       ; The allocator returns with eight-bit A and a sixteen-bit slot address in X.
```

### 81:93C4

Map and activate the main projectile after a successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
81:93C4   8  16   BNE $81:9426      ; A full pool skips the mapper and therefore both ammunition debits.
81:93C6   8  16   JSR $94A5
81:93C9   8  16   BEQ $81:9426      ; A mapper rejection also skips activation.
81:93CB   8  16   INC A
81:93CC   8  16   STA $1F0D         ; Actor $11 plus one gives marker $12.
81:93CF   8  16   JSR $9FFA
81:93D2   8  16   BIT $87
81:93D4   8  16   BVC $81:93E0
81:93D6   8  16   LDA #$40
81:93D8   8  16   TRB $87
81:93DA   8  16   LDA #$17
81:93DC   8  16   JSL $8088CD
81:93E0   8  16   STZ $59
81:93E2   8  16   LDA $3D
81:93E4   8  16   BNE $81:9426      ; A late suppression byte can skip activation after charging the cost.
81:93E6   8  16   INC $35           ; Acquire player ownership before the weapon controller begins.
81:93E8   8  16   INC $0000,X       ; Activate the zero record by incrementing its status byte.
81:93EB   8  16   STZ $000B,X
81:93EE   8  16   JSR $9D3D         ; The secondary allocator returns immediately for nonzero weapon selectors.
81:93F1   8  16   LDA $1F0D
81:93F4   8  16   AND #$FF
81:93F6   8  16   TAY
81:93F7   8  16   LDA $BB1F,Y       ; For marker $12 the table entry at $86BB31 is zero.
81:93FA   8  16   BEQ $81:9426      ; Sting bypasses the following pose-specific setup.
81:93FC   8  16   LDA #$10
81:93FE   8  16   STA $50
81:9400   8  16   STZ $6F
81:9402   8  16   LDA $13
81:9404   8  16   STA $0001
81:9407   8  16   PHX
81:9408   8  16   LDA $0F
81:940A   8  16   AND #$0F
81:940C   8  16   CLC
81:940D   8  16   ADC $0000
81:9410   8  16   JSL $848F07
81:9414   8  16   PLX
81:9415   8  16   LDA $0F
81:9417   8  16   AND #$0F
81:9419   8  16   CLC
81:941A   8  16   ADC $0000
81:941D   8  16   ASL A
81:941E   8  16   STA $003C,X       ; Other marker values can store an offset here. Cloak setup writes its own timer.
81:9421   8  16   LDA $0001
81:9424   8  16   STA $13
```

### 81:9426

Consume the pending request on either outcome.

```asm
; Source    M   X   Instruction       Interpretation
81:9426   8  16   SEP #$10          ; Restore byte index width on all exits.
81:9428   8   8   STZ $59           ; Clear the request even if there was no available slot.
81:942A   8   8   RTS
```

### 81:943D

Use the same admission conditions from the alternate player action path.

```asm
; Source    M   X   Instruction       Interpretation
81:943D   8   8   LDA $35
81:943F   8   8   CMP $67
81:9441   8   8   BCS $81:94A0      ; A full player quota skips allocation.
81:9443   8   8   LDA $1F0D
81:9446   8   8   BNE $81:94A0      ; Check the same one-based per-update marker.
81:9448   8   8   LDA $33
81:944A   8   8   CMP #$08
81:944C   8   8   BNE $81:9452
81:944E   8   8   LDA $7D
81:9450   8   8   BNE $81:94A0
81:9452   8   8   JSL $82833E       ; Scan the same eight slots before mapping.
```

### 81:9456

Activate the alternate path using the same typed mapper.

```asm
; Source    M   X   Instruction       Interpretation
81:9456   8  16   BNE $81:94A0      ; Allocation failure skips mapping.
81:9458   8  16   JSR $94A5         ; Selector four and request four map to ID $11 here too.
81:945B   8  16   BEQ $81:94A0
81:945D   8  16   INC A
81:945E   8  16   STA $1F0D         ; Publish the one-based ID before the remaining gate.
81:9461   8  16   JSR $9FFA
81:9464   8  16   BIT $87
81:9466   8  16   BVC $81:9472
81:9468   8  16   LDA #$40
81:946A   8  16   TRB $87
81:946C   8  16   LDA #$17
81:946E   8  16   JSL $8088CD
81:9472   8  16   LDA $3D
81:9474   8  16   BNE $81:94A0      ; The same late suppression test follows the cost debit.
81:9476   8  16   INC $35           ; Increment ownership before status activation.
81:9478   8  16   INC $0000,X
81:947B   8  16   STZ $000B,X
81:947E   8  16   JSR $9D3D         ; A selected special weapon skips the secondary allocation.
81:9481   8  16   LDA $1F0D
81:9484   8  16   AND #$FF
81:9486   8  16   TAY
81:9487   8  16   LDA $BB1F,Y
81:948A   8  16   BEQ $81:94A0      ; Marker $12 bypasses the optional pose setup.
81:948C   8  16   LDA #$10
81:948E   8  16   STA $50
81:9490   8  16   STZ $6F
81:9492   8  16   LDA $0000
81:9495   8  16   ASL A
81:9496   8  16   STA $003C,X
81:9499   8  16   LDA $0000
81:949C   8  16   JSL $848F07
81:94A0   8  16   SEP #$10
81:94A2   8   8   STZ $59           ; Consume the pending request on success or failure.
81:94A4   8   8   RTS
```

### 81:9D3D

Exclude special weapons from the optional secondary allocation.

```asm
; Source    M   X   Instruction       Interpretation
81:9D3D   8  16   LDA $33
81:9D3F   8  16   BNE $81:9D58      ; Selector four returns immediately at $81:9D58.
```

### 81:9D58

Return without a secondary shot.

```asm
; Source    M   X   Instruction       Interpretation
81:9D58   8  16   RTS               ; Keep X on the main slot.
```

### 82:833E

Find the first available weapon record.

```asm
; Source    M   X   Instruction       Interpretation
82:833E   8   8   REP #$30
82:8340  16  16   LDX #$1228        ; The scan starts at $1228, the same base as the dispatch pass.
82:8343  16  16   LDA $0000,X       ; Test a word covering both the active byte and phase.
82:8346  16  16   BEQ $82:833B      ; A zero word enters the shared success return.
82:8348  16  16   TXA
82:8349  16  16   CLC
82:834A  16  16   ADC #$0040
82:834D  16  16   TAX
82:834E  16  16   CPX #$1428        ; The last valid address is $13E8.
82:8351  16  16   BCC $82:8343
82:8353  16  16   SEP #$20
82:8355   8  16   LDA #$01          ; Exhaustion returns one with Z clear and X still sixteen bits.
82:8357   8  16   RTL
```

### 82:833B

Force the allocation success flag.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set Z and byte accumulator mode while keeping the wide slot pointer.
82:833D   8  16   RTL
```

### 81:94A5

Reject charged requests when a charged owner is present.

```asm
; Source    M   X   Instruction       Interpretation
81:94A5   8  16   LDA $59
81:94A7   8  16   BEQ $81:94B4      ; Zero and one bypass this specific gate.
81:94A9   8  16   CMP #$01
81:94AB   8  16   BEQ $81:94B4
81:94AD   8  16   LDA $7D           ; Request four checks charged ownership before any debit.
81:94AF   8  16   BEQ $81:94B4
81:94B1   8  16   LDA #$00          ; Return zero with Z set when occupied.
81:94B3   8  16   RTS
```

### 81:94B4

Map the special weapon and debit normal and extra costs before activation.

```asm
; Source    M   X   Instruction       Interpretation
81:94B4   8  16   TXY               ; Preserve the allocated slot address in Y.
81:94B5   8  16   LDA $59
81:94B7   8  16   LSR A
81:94B8   8  16   TAX
81:94B9   8  16   LDA $BA76,X
81:94BC   8  16   STA $000A,Y       ; Write a provisional Buster result. For request four this first result is two.
81:94BF   8  16   BNE $81:94CE
81:94C1   8  16   LDA $55
81:94C3   8  16   BEQ $81:94CE
81:94C5   8  16   LDA $63
81:94C7   8  16   BNE $81:94CE
81:94C9   8  16   LDA #$06
81:94CB   8  16   STA $000A,Y
81:94CE   8  16   LDA $33
81:94D0   8  16   BEQ $81:952F      ; Selector zero keeps the provisional mapping. A special weapon continues.
81:94D2   8  16   REP #$20
81:94D4  16  16   LDX $33           ; Use the wide selector as a byte offset into word tables.
81:94D6  16  16   LDA $1F85,X
81:94D9  16  16   BIT #$3F00        ; Require a nonzero amount in bits 8 through 13. A fractional balance alone fails.
81:94DC  16  16   BEQ $81:9533      ; A failed energy test returns with Z set. The slot remains inactive.
81:94DE  16  16   AND #$3FFF
81:94E1  16  16   SEC
81:94E2  16  16   SBC $BA92,X       ; For selector four subtract $0080 first. Underflow is clamped to zero.
81:94E5  16  16   BPL $81:94EA
81:94E7  16  16   LDA #$0000
81:94EA  16  16   ORA #$C000        ; Preserve the low amount and set both high flags.
81:94ED  16  16   STA $1F85,X
81:94F0  16  16   STZ $0004         ; Initialize the charged ID adjustment to zero.
81:94F3  16  16   LDA $59
81:94F5  16  16   AND #$00FF
81:94F8  16  16   CMP #$0004        ; Only request four selects the second debit and alternate ID range.
81:94FB  16  16   BNE $81:9518
81:94FD  16  16   LDA $1F85,X
81:9500  16  16   AND #$3FFF
81:9503  16  16   SEC
81:9504  16  16   SBC $BAA4,X       ; For Sting this extra debit is $0380. Saturation permits a charged use even below the total $0400 cost if the earlier gate passed.
81:9507  16  16   BPL $81:950C
81:9509  16  16   LDA #$0000
81:950C  16  16   ORA #$C000
81:950F  16  16   STA $1F85,X
81:9512  16  16   LDA #$0009
81:9515  16  16   STA $0004         ; Store a nine-ID adjustment for the charged variant.
81:9518  16  16   SEP #$20
81:951A   8  16   LDA $33
81:951C   8  16   CMP #$02
81:951E   8  16   BNE $81:9524
81:9520   8  16   TYX
81:9521   8  16   STZ $000B,X
81:9524   8  16   LSR A             ; Selector four becomes two after shifting.
81:9525   8  16   CLC
81:9526   8  16   ADC #$06
81:9528   8  16   CLC
81:9529   8  16   ADC $0004         ; Add the adjustment to the base result eight to produce $11.
81:952C   8  16   STA $000A,Y       ; Replace the provisional actor ID in the free slot.
81:952F   8  16   LDA $000A,Y
81:9532   8  16   TYX               ; Restoring X from nonzero Y clears Z, signaling success to the admission caller.
81:9533   8  16   SEP #$20
81:9535   8  16   RTS
```

### 81:8130

Rebuild combined protection at player entry.

```asm
; Source    M   X   Instruction       Interpretation
81:8130   8   8   SEP #$30
81:8132   8   8   PEA $0BA8         ; The player direct page is $0BA8.
81:8135   8   8   PLD
81:8136   8   8   JSL $849ACD
81:813A   8   8   STA $65
81:813C   8   8   LDA $2B
81:813E   8   8   ORA $2C
81:8140   8   8   STA $5E
81:8142   8   8   LDA $1F0C         ; Begin with the global gate and OR in the player timer.
81:8145   8   8   ORA $30
81:8147   8   8   ORA $89           ; Include the cloak source byte at $0C31.
81:8149   8   8   STA $8A           ; Overwrite $0C32. Other sources can keep this combined gate nonzero after cloak retirement.
```

### 84:9B03

Redirect ordinary contact checks away from the player when protected.

```asm
; Source    M   X   Instruction       Interpretation
84:9B03   8   8   REP #$10
84:9B05   8  16   LDA $27           ; A zero health byte on the attacking record skips the normal contact path.
84:9B07   8  16   BEQ $84:9B79
84:9B09   8  16   LDA $0E
84:9B0B   8  16   BEQ $84:9B3E
84:9B0D   8  16   LDA $1F0C
84:9B10   8  16   BNE $84:9B3E      ; A nonzero global gate skips the target selection.
84:9B12   8  16   LDA $0C32
84:9B15   8  16   BNE $84:9B28      ; A nonzero combined player gate branches to the vehicle check.
84:9B17   8  16   LDA $0C30
84:9B1A   8  16   BNE $84:9B28
84:9B1C   8  16   LDX #$0BA8        ; Only unblocked direct contact selects player address $0BA8.
84:9B1F   8  16   JSL $849C0E
84:9B23   8  16   BCC $84:9B3E      ; A failed overlap leaves this direct-damage path.
84:9B25   8  16   JMP $9D07
```

### 84:9B28

Check the vehicle candidate separately.

```asm
; Source    M   X   Instruction       Interpretation
84:9B28   8  16   LDA $0E18
84:9B2B   8  16   BEQ $84:9B3E      ; No active vehicle skips the alternate contact.
84:9B2D   8  16   LDA $0E48
84:9B30   8  16   BNE $84:9B3E      ; A vehicle-specific gate also prevents the attempt.
84:9B32   8  16   LDX #$0E18        ; Select the vehicle at $0E18 in place of the protected player.
84:9B35   8  16   JSL $849C0E
84:9B39   8  16   BCC $84:9B3E
84:9B3B   8  16   JMP $9D7E         ; A successful vehicle overlap uses its own response.
```

### 81:9880

Turn a released charge level into a pending weapon request.

```asm
; Source    M   X   Instruction       Interpretation
81:9880   8   8   LDA $37
81:9882   8   8   BIT #$40
81:9884   8   8   BNE $81:98AE      ; Held input bypasses this release path.
81:9886   8   8   LDA #$40
81:9888   8   8   TRB $87
81:988A   8   8   LDA #$17
81:988C   8   8   JSL $8088CD
81:9890   8   8   JSR $98D5
81:9893   8   8   BEQ $81:98A4      ; A failed release check skips request creation but still resets the charge state.
81:9895   8   8   LDA $7D
81:9897   8   8   BEQ $81:989D      ; Without an existing charged owner the recorded level is retained.
81:9899   8   8   LDA #$04
81:989B   8   8   STA $5B           ; An existing charged owner instead forces level four, which maps to request one.
81:989D   8   8   LDX $5B
81:989F   8   8   LDA $BA71,X       ; A recorded level of one selects request four from the five-byte table.
81:98A2   8   8   STA $59           ; The pending value is a player request. Actor mapping occurs later.
81:98A4   8   8   STZ $58
81:98A6   8   8   JSR $9E85
81:98A9   8   8   STZ $5B
81:98AB   8   8   STZ $5A
81:98AD   8   8   RTS
```

### 81:8425

Call the normal admission path from walk continuation.

```asm
; Source    M   X   Instruction       Interpretation
81:8425   8   8   LDA $59
81:8427   8   8   BNE $81:842F      ; A pending release can trigger admission without a new button edge.
81:8429   8   8   LDA $3B
81:842B   8   8   BIT #$40
81:842D   8   8   BEQ $81:8434
81:842F   8   8   LDA #$09
81:8431   8   8   JSR $93A8         ; The action supplies a pose argument. Mapping selects the actual weapon ID.
```

### 81:83B5

Pass a pending release into the alternate firing routine.

```asm
; Source    M   X   Instruction       Interpretation
81:83B5   8   8   LDA $59
81:83B7   8   8   BNE $81:83BF      ; A pending request bypasses the edge check.
81:83B9   8   8   LDA $3B
81:83BB   8   8   BIT #$40
81:83BD   8   8   BEQ $81:83C4
81:83BF   8   8   LDA #$1C
81:83C1   8   8   JSR $942B         ; The alternate admission checks begin at $81:943D within this routine.
```

### 84:9B3E

Return no accepted contact on rejected target paths.

```asm
; Source    M   X   Instruction       Interpretation
84:9B3E   8  16   SEP #$10
84:9B40   8   8   LDA #$00          ; Return zero with byte index registers.
84:9B42   8   8   RTL
```

### 81:88D6

Share the combined protection byte with wall-slide handling.

```asm
; Source    M   X   Instruction       Interpretation
81:88D6   8   8   LDA $8A
81:88D8   8   8   BNE $81:88EB      ; When protected, skip the two descriptor tests and resume at $81:88EB.
81:88DA   8   8   JSR $9CD3
81:88DD   8   8   CMP #$3E          ; Otherwise compare the probe result with $3E.
81:88DF   8   8   BNE $81:88E4
81:88E1   8   8   JMP $967C         ; A match takes a separate action path.
```

### 81:88E4

Test the second descriptor when unprotected.

```asm
; Source    M   X   Instruction       Interpretation
81:88E4   8   8   CMP #$3F          ; A result of $3F takes the second special action.
81:88E6   8   8   BNE $81:88EB      ; Other results rejoin the same continuation as a protected player.
81:88E8   8   8   JMP $96CB
```

## Sources

- `docs/parity/native-code/x1/x1-buster-charge.md`
- `docs/parity/native-code/x1/x1-player-states.md`
- `docs/parity/native-code/x1/x1-wall-contact.md`
- `docs/parity/native-code/x1/x1-service-849b03.md`
- `docs/parity/native-code/x1/x1-map-animation.md`
- `XSharp/Engine/NativeChameleonSting.cs`
- `XSharp/Engine/Players/X1ChameleonStingControl.cs`
- `XSharp/Engine/Players/X1ChameleonStingData.g.cs`
- `XSharp/Engine/Entities/Weapons/X1ChameleonStingWeapon.cs`
- `XSharp/Engine/Entities/PlayerCheats.cs`
- `XSharp.Tests/ChameleonStingTests.cs`
- `EnemyExtractor/RomImage.cs`

## Open questions

- Static analysis only. No emulator or managed test run. The number of controller calls is known. Exact overlap with an enemy hit on the last protected frame depends on pass order.
- X1ChameleonStingControl.Step marks Finished and returns when Remaining reaches zero. X1ChameleonStingWeapon then requests removal and PlayerCheats.Camouflaged requires a positive remaining time. The ROM instead runs the two remaining helpers on the zero update and needs another dispatch to release ownership. The subsequent player update reconstructs $0C32.
- The managed weapon also checks that its owner is alive and not dying. The native child tests masked player health only in the blink and visibility restoration branches. A separate global cleanup could intervene.
- Table calculations use the standard data bank $86 and a zero high byte for the wide weapon index. The $828011 service is traced only as a control transfer with a selector. No contents of its resources are needed.

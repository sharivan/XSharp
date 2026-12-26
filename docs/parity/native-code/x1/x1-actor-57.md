# X1 — Igloo spawner, resistance columns and deferred destruction

X1 USA 1.0, SHA-1 449a00631208fbcc8d58209e66d0d488674b7fb1. Type 3 selector $57 resolves to Igloo. Stage $08 records 62, 65 and 70 at $85:9BFD, $85:9C15 and $85:9C3C have subtype zero and coordinates (4816,890), (5264,682) and (5648,602). The ROM subtracts four HP for weapon column $13 and sends $14 to a non-damaging response. The C# switch and test assign four to $14. Destruction runs after a phase change and consumes up to 25 random draws for small effects before the map edit and two explosion requests.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Igloo direct page | +$01 | 1 | Even byte offsets 0, 2, 4, 6 and 8 for initialization, delay, active, cooldown and destruction. | `87:E354`, `82:827F`, `87:E3D7`, `87:E3F4`, `87:E36F` |
| Igloo direct page | +$05 | 2 | Integer X, shifted left by 32 for the final explosion after the map edit. | `87:E424`, `87:E474`, `87:E4A0`, `87:E519` |
| Igloo direct page | +$08 | 2 | Integer Y for child generation, the map command and destruction effects. | `87:E429`, `87:E47D`, `87:E4ED`, `87:E51E` |
| Igloo direct page | +$0A | 1 | ID $57 temporarily replaced by $3A as the population match key. | `87:E3FD`, `84:A1E2`, `87:E405` |
| Igloo direct page | +$0B | 1 | Placed subtype zero, ignored when generating the child and cleared on destruction. | `87:E43C`, `87:E43E`, `87:E48A` |
| Igloo direct page | +$11 | 1 | Status bits 1..3 are cleared and restored on hits. Destruction children copy the whole byte. | `87:E377`, `87:E37F`, `87:E39B`, `87:E4FB`, `87:E53C` |
| Igloo direct page | +$20 | 2 | Bank $86 descriptor $D465. Center (0,0), half extents (48,24) pixels. | `87:E3BD`, `87:E361` |
| Igloo direct page | +$27 | 1 | 16 HP at setup, low seven bits tested after a weapon response. | `87:E3A5`, `87:E35D`, `87:E367`, `87:E369` |
| Igloo direct page | +$28 | 1 | Receiver row $11 reasserted at cooldown expiry. | `87:E3A9`, `87:E459`, `84:9E1E` |
| Igloo direct page | +$33 | 2 | Phase countdown. Initial delay 60, first burst and cooldown 288, later bursts 384. | `87:E3B8`, `87:E3CA`, `87:E3D1`, `87:E3E5`, `87:E3EE`, `87:E448`, `87:E44F` |
| Igloo direct page | +$35 | 1 | Spawn interval 96, reset before allocation. Neither expiry nor the population cap decrements it. | `87:E3DB`, `87:E412`, `87:E418`, `87:E45D` |
| Igloo direct page | +$37 | 1 | Cached mask $0E. | `87:E39F`, `87:E37B` |
| Igloo direct page | +$3A | 1 | Release latch set after the foreground edit. | `87:E3A1`, `87:E492`, `87:E359` |
| Igloo direct page | +$3B | 1 | Setup value $CB. No subsequent read inside the body span. | `87:E3B1` |
| New regular slot indexed by X | +$0B | 1 | Constant $12 selects immediate takeoff and the later facing comparison. | `87:E440`, `83:E45C`, `83:E477`, `83:E4D4` |
| Small-effect slot indexed by X | +$0B | 1 | $D3 on the left, $D4 on the right, low-nibble random lookup for centered effects. | `87:E4DF`, `87:E4CD`, `87:E538` |
| Small-effect slot indexed by X | +$0C | 2 | Both generation loops clear this word rather than storing an owner pointer. | `87:E4F6`, `87:E523` |
| Low WRAM mirror | $0000 | 2 | Start of the count list. Reused for a comparison byte and for signed horizontal displacement. | `84:A1E9`, `87:E409`, `87:E4D8`, `87:E4C6`, `87:E4E7` |
| Low WRAM mirror | $002C | 4 | Pixel offsets X minus 48 and Y minus 32. The count helper earlier used the first word to compare with D. | `84:A1ED`, `87:E47A`, `87:E483`, `87:E48C` |
| ROM bank $86 | $D46A | 16 | One-byte subtype entries selected with RNG bits zero through three. Multiplicities for $CC through $D2 are 1, 1, 2, 5, 3, 3 and 1. | `87:E529`, `87:E52F`, `87:E535` |
| ROM bank $86 | $F15D | 30 | Numeric columns $04, $0A, $13, $19 and $1A give 32, 3, 4, 5 and 10. All remaining checked entries are $80. | `84:9E25`, `84:9E40`, `84:9E6E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F9A1` | `7A FB` | `80` | `80:FB7A` | `80:D55A` | Regular table $80:F8F3 plus $AE for $57. |
| `80:F967` | `E9 FA` | `80` | `80:FAE9` | `80:D55A` | Regular selector $3A, Tombot. |
| `80:F425` | `22 F5` | `80` | `80:F522` | `80:D36F` | Effect $2B at offset $56 in the small-effect table. |
| `83:E444` | `50 E4` | `83` | `83:E450` | `83:E406` | Initial Tombot phase. |
| `84:9EE5` | `E9 9E` | `84` | `84:9EE9` | `84:9E4B` | Weapon special response for the $80 table value with low seven bits zero. |
| `84:B94B` | `78 C0` | `84` | `84:C078` | `84:802C` | Stage $08 command zero. Four horizontal runs of six cells. The first three use six zeros at $84:C096 and the last reads $029A through $029F at $84:C0A2. |
| `87:E38D` | `97 E3` | `87` | `87:E397` | `87:E356` | Setup. |
| `87:E38F` | `C8 E3` | `87` | `87:E3C8` | `87:E356` | Initial wait. |
| `87:E391` | `E3 E3` | `87` | `87:E3E3` | `87:E356` | Population and spawning. |
| `87:E393` | `46 E4` | `87` | `87:E446` | `87:E356` | Cooldown. |
| `87:E395` | `62 E4` | `87` | `87:E462` | `87:E356` | Deferred destruction. |
| `80:D50D` | `46 D5` | `80` | `80:D546` | `80:D50C` | Call the regular switch. |
| `80:FB7B` | `54 E3 87` | encoded | `87:E354` | `80:FB7A` | Long-call the Igloo controller with the active slot as D. |
| `87:E362` | `43 9B 84` | encoded | `84:9B43` | `87:E361` | Scan weapons against this slot. |
| `87:E382` | `B4 80 82` | encoded | `82:80B4` | `87:E381` | Present without a local offscreen release test. |
| `87:E386` | `8C E3` | `87` | `87:E38C` | `87:E385` | Skip retirement. |
| `87:E389` | `98 83 82` | encoded | `82:8398` | `87:E388` | Release the record after the destruction requests. |
| `87:E398` | `7D 82 82` | encoded | `82:827D` | `87:E397` | Shared setup sets phase two. |
| `87:E3C4` | `07 8F 84` | encoded | `84:8F07` | `87:E3C3` | Select animation six. |
| `87:E3DE` | `E2 E3` | `87` | `87:E3E2` | `87:E3DD` | Do not spend a spawn tick yet. |
| `87:E3F7` | `43 E4` | `87` | `87:E443` | `87:E3F6` | Skip decrementing the spawn interval. |
| `87:E400` | `D0 A1 84` | encoded | `84:A1D0` | `87:E3FF` | Count matching other regular slots. Y returns twice their number in byte mode. |
| `87:E41D` | `21 83 82` | encoded | `82:8321` | `87:E41C` | First-free regular slot search returns M8/X16, Z set on success. |
| `87:E469` | `1A A3 84` | encoded | `84:A31A` | `87:E468` | Request camera shake with A=$10, X=3, Y=1. |
| `87:E46D` | `A9 E4` | `87` | `87:E4A9` | `87:E46C` | Try two fixed small effects. The helper returns with 16-bit indexes. |
| `87:E470` | `04 E5` | `87` | `87:E504` | `87:E46F` | Request up to 25 further effects. The helper restores byte indexes. |
| `87:E48D` | `11 80 84` | encoded | `84:8011` | `87:E48C` | Translated entry keeps both offsets. Stage $08 command zero resolves to $84:C078. |
| `87:E495` | `AB A4 84` | encoded | `84:A4AB` | `87:E494` | Request an explosion at the original position. |
| `87:E4A5` | `AB A4 84` | encoded | `84:A4AB` | `87:E4A4` | Request another explosion at shifted X. The body does not restore X before retirement. |
| `87:E4AF` | `D3 82 82` | encoded | `82:82D3` | `87:E4AE` | Allocate a small-effect record, preserving Y. |
| `87:E4D1` | `E2 E4` | `87` | `87:E4E2` | `87:E4D0` | Join position writes. |
| `87:E50A` | `D3 82 82` | encoded | `82:82D3` | `87:E509` | Request a slot before drawing. |
| `87:E52A` | `86 90 84` | encoded | `84:9086` | `87:E529` | Draw once from the shared generator. It preserves the incoming widths. |
| `80:FAEA` | `04 E4 83` | encoded | `83:E404` | `80:FAE9` | Resolve the generated selector to the Tombot controller. |
| `83:E451` | `7D 82 82` | encoded | `82:827D` | `83:E450` | Install regular defaults. |
| `83:E490` | `9A E4` | `83` | `83:E49A` | `83:E48F` | Join the facing test. |
| `83:E4E3` | `E9 E4` | `83` | `83:E4E9` | `83:E4E2` | Join the animation setup. |
| `84:9E66` | `A2 88 80` | encoded | `80:88A2` | `84:9E65` | Invoke the shared command service. |
| `84:9F07` | `A2 88 80` | encoded | `80:88A2` | `84:9F06` | Request response feedback. No actor HP store occurs on this branch. |
| `80:F523` | `45 F9 83` | encoded | `83:F945` | `80:F522` | The fixed pair and centered effects share this handler. |
| `84:A4AF` | `A2 88 80` | encoded | `80:88A2` | `84:A4AE` | Submit a command before allocation. |
| `84:A468` | `D3 82 82` | encoded | `82:82D3` | `84:A467` | Request a small-effect slot. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D500

Regular actor pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68
80:D505  16   8   TCD               ; Set D to the current record, starting at $0E68.
80:D506  16   8   SEP #$30          ; Set M8/X8 for dispatch.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Zero activity skips the slot.
80:D50C   8   8   JSR $D546         ; Call the regular switch.
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; Advance by $40 bytes.
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505      ; The exclusive end $1228 gives fifteen slots.
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D546

Regular actor selector.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Save previous X.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Save previous Y.
80:D550  16   8   SEP #$20          ; Restore byte A.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear status bit seven.
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Double ID $57 to index the word at $80:F9A1.
```

### 80:FB7A

Igloo bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FB7A   8   8   JSL $87E354       ; Long-call the Igloo controller with the active slot as D.
80:FB7E   8   8   RTS               ; Return through the regular dispatcher.
```

### 87:E354

Run the phase before checking damage.

```asm
; Source    M   X   Instruction       Interpretation
87:E354   8   8   LDX $01           ; Use the phase as a byte displacement.
87:E356   8   8   JSR ($E38D,X)     ; Select one of five words in the program bank.
87:E359   8   8   LDA $3A
87:E35B   8   8   BNE $87:E388      ; The release flag bypasses combat and presentation.
87:E35D   8   8   LDA $27
87:E35F   8   8   BEQ $87:E381      ; With a zero HP byte skip the weapon receiver.
87:E361   8   8   JSL $849B43       ; Scan weapons against this slot.
87:E365   8   8   BEQ $87:E37B      ; No hit restores the cached status mask.
87:E367   8   8   LDA $27
87:E369   8   8   AND #$7F          ; Check the low seven HP bits.
87:E36B   8   8   BNE $87:E373      ; A surviving hit takes the flash path.
87:E36D   8   8   LDA #$08
87:E36F   8   8   STA $01           ; Select destruction for the next admitted update.
87:E371   8   8   BRA $87:E38C      ; Return without presenting or releasing yet.
```

### 87:E373

Surviving hit.

```asm
; Source    M   X   Instruction       Interpretation
87:E373   8   8   LDA #$F1
87:E375   8   8   AND $11
87:E377   8   8   STA $11           ; Clear status bits 1..3.
87:E379   8   8   BRA $87:E381      ; Continue to presentation.
```

### 87:E37B

Normal presentation.

```asm
; Source    M   X   Instruction       Interpretation
87:E37B   8   8   LDA $37
87:E37D   8   8   ORA $11
87:E37F   8   8   STA $11           ; Restore cached status bits.
87:E381   8   8   JSL $8280B4       ; Present without a local offscreen release test.
87:E385   8   8   JMP $E38C         ; Skip retirement.
```

### 87:E388

Destruction exit.

```asm
; Source    M   X   Instruction       Interpretation
87:E388   8   8   JSL $828398       ; Release the record after the destruction requests.
87:E38C   8   8   RTL               ; The lethal hit also reaches this long return directly.
```

### 87:E397

Initialize the placed generator.

```asm
; Source    M   X   Instruction       Interpretation
87:E397   8   8   JSL $82827D       ; Shared setup sets phase two.
87:E39B   8   8   LDA $11
87:E39D   8   8   AND #$0E
87:E39F   8   8   STA $37           ; Cache status mask $0E.
87:E3A1   8   8   STZ $3A           ; Clear the release latch.
87:E3A3   8   8   LDA #$10
87:E3A5   8   8   STA $27           ; Start at 16 HP.
87:E3A7   8   8   LDA #$11
87:E3A9   8   8   STA $28           ; Select row $11.
87:E3AB   8   8   LDA #$08
87:E3AD   8   8   STA $12           ; Store eight at offset $12.
87:E3AF   8   8   LDA #$CB
87:E3B1   8   8   STA $3B           ; Store $CB at $3B. Its consumer is outside this body.
87:E3B3   8   8   REP #$20
87:E3B5  16   8   LDA #$003C
87:E3B8  16   8   STA $33           ; Initialize a 60-update word timer without decrementing it here.
87:E3BA  16   8   LDA #$D465
87:E3BD  16   8   STA $20           ; Set the combat descriptor to $D465.
87:E3BF  16   8   SEP #$20
87:E3C1   8   8   LDA #$06
87:E3C3   8   8   JSL $848F07       ; Select animation six.
87:E3C7   8   8   RTS
```

### 87:E3C8

Initial delay.

```asm
; Source    M   X   Instruction       Interpretation
87:E3C8   8   8   REP #$20
87:E3CA  16   8   DEC $33           ; Predecrement the word.
87:E3CC  16   8   BNE $87:E3E0      ; Return if time remains.
87:E3CE  16   8   LDA #$0120
87:E3D1  16   8   STA $33           ; Load 288 active updates.
87:E3D3  16   8   SEP #$20
87:E3D5   8   8   LDA #$04
87:E3D7   8   8   STA $01           ; Enter phase four.
87:E3D9   8   8   LDA #$60
87:E3DB   8   8   STA $35           ; Initialize the interval byte to 96.
87:E3DD   8   8   JMP $E3E2         ; Do not spend a spawn tick yet.
```

### 87:E3E0

Delay return.

```asm
; Source    M   X   Instruction       Interpretation
87:E3E0  16   8   SEP #$20          ; Narrow A after the nonzero path.
87:E3E2   8   8   RTS               ; Expiry already restored M8.
```

### 87:E3E3

Active interval and cooldown entry.

```asm
; Source    M   X   Instruction       Interpretation
87:E3E3   8   8   REP #$20
87:E3E5  16   8   DEC $33           ; Decrement the word before testing population.
87:E3E7  16   8   BNE $87:E3F9      ; Nonzero permits a count.
87:E3E9  16   8   REP #$20          ; Join expiry in M16 and the population cutoff in M8.
87:E3EB  16   8   LDA #$0120
87:E3EE  16   8   STA $33           ; Set 288 cooldown updates.
87:E3F0  16   8   SEP #$20
87:E3F2   8   8   LDA #$06
87:E3F4   8   8   STA $01           ; Enter phase six.
87:E3F6   8   8   JMP $E443         ; Skip decrementing the spawn interval.
```

### 87:E3F9

Count Tombots through temporary selector substitution.

```asm
; Source    M   X   Instruction       Interpretation
87:E3F9  16   8   SEP #$20          ; Restore byte A.
87:E3FB   8   8   LDA #$3A
87:E3FD   8   8   STA $0A           ; Temporarily give the Igloo selector $3A.
87:E3FF   8   8   JSL $84A1D0       ; Count matching other regular slots. Y returns twice their number in byte mode.
87:E403   8   8   LDA #$57
87:E405   8   8   STA $0A           ; Restore ID $57.
87:E407   8   8   LDA #$0C
87:E409   8   8   STA $0000         ; Overwrite scratch byte zero with threshold $0C.
87:E40C   8   8   TYA
87:E40D   8   8   CMP $0000         ; Compare the list length to twelve.
87:E410   8   8   BPL $87:E3E9      ; BPL tests the sign of the subtraction. With Y from zero to 28 this means at least six other matches.
87:E412   8   8   DEC $35           ; Decrement only below the cap.
87:E414   8   8   BNE $87:E443      ; Skip allocation while nonzero.
87:E416   8   8   LDA #$60
87:E418   8   8   STA $35           ; Reset to 96 before testing capacity, so a failed request consumes this attempt.
87:E41A   8   8   SEP #$20
87:E41C   8   8   JSL $828321       ; First-free regular slot search returns M8/X16, Z set on success.
```

### 87:E420

Install the new Tombot.

```asm
; Source    M   X   Instruction       Interpretation
87:E420   8  16   BNE $87:E443      ; Failure skips every child write.
87:E422   8  16   REP #$20
87:E424  16  16   LDA $05
87:E426  16  16   STA $0005,X       ; Copy the integer X word only.
87:E429  16  16   LDA $08
87:E42B  16  16   CLC
87:E42C  16  16   ADC #$0026        ; Add 38 pixels to integer Y.
87:E42F  16  16   STA $0008,X       ; Write the adjusted word. Both child fraction bytes remain untouched.
87:E432  16  16   SEP #$20
87:E434   8  16   LDA #$3A
87:E436   8  16   STA $000A,X       ; Store child ID $3A.
87:E439   8  16   INC $0000,X       ; Activate the slot.
87:E43C   8  16   LDA $0B           ; Load the parent parameter, immediately discarded.
87:E43E   8  16   LDA #$12          ; Force $12 regardless of placement subtype.
87:E440   8  16   STA $000B,X       ; Commit the constant. There is no parent pointer store here.
87:E443   8  16   SEP #$30          ; Restore both widths on all paths, including earlier M8/X8 exits.
87:E445   8   8   RTS
```

### 87:E446

Cooldown and later bursts.

```asm
; Source    M   X   Instruction       Interpretation
87:E446   8   8   REP #$20
87:E448  16   8   DEC $33           ; Predecrement the timer word.
87:E44A  16   8   BNE $87:E45F      ; Return through SEP while waiting.
87:E44C  16   8   LDA #$0180
87:E44F  16   8   STA $33           ; Later bursts last 384 updates.
87:E451  16   8   SEP #$20
87:E453   8   8   LDA #$04
87:E455   8   8   STA $01           ; Return to phase four.
87:E457   8   8   LDA #$11
87:E459   8   8   STA $28           ; Reassert receiver row $11.
87:E45B   8   8   LDA #$60
87:E45D   8   8   STA $35           ; Start another 96-update interval.
87:E45F   8   8   SEP #$20          ; Normalize the word countdown and byte transition paths.
87:E461   8   8   RTS
```

### 87:E462

Begin deferred destruction.

```asm
; Source    M   X   Instruction       Interpretation
87:E462   8   8   LDA #$10
87:E464   8   8   LDX #$03
87:E466   8   8   LDY #$01
87:E468   8   8   JSL $84A31A       ; Request camera shake with A=$10, X=3, Y=1.
87:E46C   8   8   JSR $E4A9         ; Try two fixed small effects. The helper returns with 16-bit indexes.
```

### 87:E46F

Randomized destruction loop call.

```asm
; Source    M   X   Instruction       Interpretation
87:E46F   8  16   JSR $E504         ; Request up to 25 further effects. The helper restores byte indexes.
```

### 87:E472

Translate the map command and request two explosions.

```asm
; Source    M   X   Instruction       Interpretation
87:E472   8   8   REP #$20
87:E474  16   8   LDA $05
87:E476  16   8   SEC
87:E477  16   8   SBC #$0030
87:E47A  16   8   STA $002C         ; Set horizontal translation to X minus 48.
87:E47D  16   8   LDA $08
87:E47F  16   8   SEC
87:E480  16   8   SBC #$0020
87:E483  16   8   STA $002E         ; Set vertical translation to Y minus 32.
87:E486  16   8   SEP #$20
87:E488   8   8   LDA #$00
87:E48A   8   8   STA $0B           ; Clear the subtype. A remains zero for the command.
87:E48C   8   8   JSL $848011       ; Translated entry keeps both offsets. Stage $08 command zero resolves to $84:C078.
87:E490   8   8   LDA #$01
87:E492   8   8   STA $3A           ; Mark the slot for release.
87:E494   8   8   JSL $84A4AB       ; Request an explosion at the original position.
87:E498   8   8   REP #$20
87:E49A  16   8   LDA $05
87:E49C  16   8   SEC
87:E49D  16   8   SBC #$0020
87:E4A0  16   8   STA $05           ; Replace integer X with X minus 32 after the map edit.
87:E4A2  16   8   SEP #$20
87:E4A4   8   8   JSL $84A4AB       ; Request another explosion at shifted X. The body does not restore X before retirement.
87:E4A8   8   8   RTS
```

### 87:E4A9

Fixed pair allocation.

```asm
; Source    M   X   Instruction       Interpretation
87:E4A9   8   8   REP #$10          ; Select word indexes only.
87:E4AB   8  16   LDY #$0002        ; Start Y at two.
87:E4AE   8  16   JSL $8282D3       ; Allocate a small-effect record, preserving Y.
87:E4B2   8  16   BNE $87:E503      ; Failure returns without the remaining fixed requests.
87:E4B4   8  16   INC $0000,X       ; Activate the first free slot.
87:E4B7   8  16   LDA #$2B
87:E4B9   8  16   STA $000A,X       ; Set ID $2B.
87:E4BC   8  16   CPY #$0002
87:E4BF   8  16   BEQ $87:E4D3      ; First pass uses the negative offset branch.
87:E4C1   8  16   REP #$20
87:E4C3  16  16   LDA #$0024
87:E4C6  16  16   STA $0000         ; Second pass uses positive 36.
87:E4C9  16  16   SEP #$20
87:E4CB   8  16   LDA #$D4
87:E4CD   8  16   STA $000B,X       ; Right side uses subtype $D4.
87:E4D0   8  16   JMP $E4E2         ; Join position writes.
```

### 87:E4D3

Place and advance the fixed effects.

```asm
; Source    M   X   Instruction       Interpretation
87:E4D3   8  16   REP #$20
87:E4D5  16  16   LDA #$FFDC
87:E4D8  16  16   STA $0000         ; Set displacement to -36 pixels.
87:E4DB  16  16   SEP #$20
87:E4DD   8  16   LDA #$D3
87:E4DF   8  16   STA $000B,X       ; Left side uses subtype $D3.
87:E4E2   8  16   REP #$20
87:E4E4  16  16   LDA $05
87:E4E6  16  16   CLC
87:E4E7  16  16   ADC $0000
87:E4EA  16  16   STA $0005,X       ; Store integer X plus the signed offset.
87:E4ED  16  16   LDA $08
87:E4EF  16  16   SEC
87:E4F0  16  16   SBC #$0012
87:E4F3  16  16   STA $0008,X       ; Store Y minus 18 for both effects.
87:E4F6  16  16   STZ $000C,X       ; Zero the word at offset $0C.
87:E4F9  16  16   SEP #$20
87:E4FB   8  16   LDA $11
87:E4FD   8  16   STA $0011,X       ; Copy parent status.
87:E500   8  16   DEY
87:E501   8  16   BNE $87:E4AE      ; Continue to the right side after the first success.
87:E503   8  16   RTS               ; Return with M8/X16 even on failure.
```

### 87:E504

Up to 25 centered small effects with one draw per success.

```asm
; Source    M   X   Instruction       Interpretation
87:E504   8  16   REP #$10
87:E506   8  16   LDY #$0019        ; Load the word loop count $0019.
87:E509   8  16   JSL $8282D3       ; Request a slot before drawing.
87:E50D   8  16   BNE $87:E544      ; A failed attempt exits without a draw.
87:E50F   8  16   INC $0000,X       ; Activate the effect.
87:E512   8  16   LDA #$2B
87:E514   8  16   STA $000A,X       ; Set ID $2B.
87:E517   8  16   REP #$20
87:E519  16  16   LDA $05
87:E51B  16  16   STA $0005,X       ; Copy integer X.
87:E51E  16  16   LDA $08
87:E520  16  16   STA $0008,X       ; Copy integer Y.
87:E523  16  16   STZ $000C,X       ; Clear the word at offset $0C.
87:E526  16  16   SEP #$20
87:E528   8  16   PHY               ; Preserve the word loop counter.
87:E529   8  16   JSL $849086       ; Draw once from the shared generator. It preserves the incoming widths.
87:E52D   8  16   REP #$20
87:E52F  16  16   AND #$000F        ; Keep only the low nibble.
87:E532  16  16   TAY               ; Use the bounded result as Y.
87:E533  16  16   SEP #$20
87:E535   8  16   LDA $D46A,Y       ; Index the 16-byte list at $86:D46A under the normal data bank.
87:E538   8  16   STA $000B,X       ; Commit the selected subtype.
87:E53B   8  16   PLY               ; Restore the loop counter.
87:E53C   8  16   LDA $11
87:E53E   8  16   STA $0011,X       ; Copy parent status.
87:E541   8  16   DEY
87:E542   8  16   BNE $87:E509      ; Loop while attempts remain.
87:E544   8  16   SEP #$10          ; Restore byte indexes.
87:E546   8   8   RTS
```

### 84:A1D0

Population scan excludes its own temporarily substituted selector.

```asm
; Source    M   X   Instruction       Interpretation
84:A1D0   8   8   REP #$30          ; Select word widths.
84:A1D2  16  16   LDY #$0000        ; Set Y to zero for a list of word addresses.
84:A1D5  16  16   LDX #$0E68
84:A1D8  16  16   LDA $0000,X       ; Test the initial word, including phase, unlike the dispatcher's single activity byte.
84:A1DB  16  16   BEQ $84:A1F7      ; Skip a free record.
84:A1DD  16  16   SEP #$20
84:A1DF   8  16   LDA $000A,X       ; Load the candidate ID with byte A.
84:A1E2   8  16   CMP $0A           ; Compare to the caller's temporary ID.
84:A1E4   8  16   REP #$20
84:A1E6  16  16   BNE $84:A1F7      ; REP preserves the comparison flags. Skip unequal IDs.
84:A1E8  16  16   TXA
84:A1E9  16  16   STA $0000,Y       ; Write the candidate address even for the calling slot.
84:A1EC  16  16   TDC
84:A1ED  16  16   STA $002C         ; Save D in scratch.
84:A1F0  16  16   CPX $002C
84:A1F3  16  16   BEQ $84:A1F7      ; For the caller, leave Y unchanged so a later match overwrites this address.
84:A1F5  16  16   INY
84:A1F6  16  16   INY               ; Count two bytes per other match.
84:A1F7  16  16   TXA
84:A1F8  16  16   CLC
84:A1F9  16  16   ADC #$0040        ; Advance by 64 bytes.
84:A1FC  16  16   TAX
84:A1FD  16  16   CMP #$1228
84:A200  16  16   BCC $84:A1D8      ; Stop before $1228.
84:A202  16  16   SEP #$30          ; Return byte indexes with at most fourteen other records counted.
84:A204   8   8   RTL
```

### 82:8321

First-free Tombot reservation.

```asm
; Source    M   X   Instruction       Interpretation
82:8321   8   8   REP #$30          ; Widen A and indexes.
82:8323  16  16   LDX #$0E68        ; Search from $0E68 regardless of parent address.
82:8326  16  16   LDA $0000,X       ; Test activity and phase as a word.
82:8329  16  16   BEQ $82:833B      ; A zero word selects the success exit.
82:832B  16  16   TXA
82:832C  16  16   CLC
82:832D  16  16   ADC #$0040        ; Advance by 64 bytes.
82:8330  16  16   TAX
82:8331  16  16   CPX #$1228
82:8334  16  16   BCC $82:8326      ; Stop before $1228.
82:8336  16  16   SEP #$20
82:8338   8  16   LDA #$01          ; Failure returns byte one with Z clear and X16.
82:833A   8  16   RTL
```

### 82:82D3

Small-effect reservation for both destruction loops.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8  16   REP #$30          ; Widen A and indexes.
82:82D5  16  16   LDX #$1928        ; Begin at $1928.
82:82D8  16  16   LDA $0000,X
82:82DB  16  16   BEQ $82:833B      ; Return the first zero header word.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Advance by 32 bytes.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08
82:82E6  16  16   BCC $82:82D8      ; Exclusive end $1D08 gives 31 records, preserving Y.
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; Failure clears Z and retains word indexes.
82:82EC   8  16   RTL
```

### 82:833B

Shared success exit.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z while preserving the word slot address in X.
82:833D   8  16   RTL
```

### 80:FAE9

Regular selector $3A bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FAE9   8   8   JSL $83E404       ; Resolve the generated selector to the Tombot controller.
80:FAED   8   8   RTS
```

### 83:E404

Spawned child dispatch.

```asm
; Source    M   X   Instruction       Interpretation
83:E404   8   8   LDX $01           ; The newly reserved slot starts at phase zero.
83:E406   8   8   JSR ($E444,X)     ; First word selects initialization.
```

### 83:E450

Decode the forced child parameter.

```asm
; Source    M   X   Instruction       Interpretation
83:E450   8   8   JSL $82827D       ; Install regular defaults.
83:E454   8   8   LDA $0B
83:E456   8   8   CMP #$80
83:E458   8   8   BNE $83:E45C      ; $12 differs from exact $80 and preserves Y high.
83:E45A   8   8   STZ $09
83:E45C   8   8   LDA $0B
83:E45E   8   8   AND #$02
83:E460   8   8   CMP #$02
83:E462   8   8   BEQ $83:E471      ; Bit one is set, skipping the alternative status adjustment.
```

### 83:E471

Evaluate direction when the child initializes.

```asm
; Source    M   X   Instruction       Interpretation
83:E471   8   8   LDA $11
83:E473   8   8   AND #$0E
83:E475   8   8   STA $33           ; Cache status bits.
83:E477   8   8   LDA $0B
83:E479   8   8   AND #$10
83:E47B   8   8   BEQ $83:E49A      ; Subtype bit four admits comparison with player X.
83:E47D   8   8   REP #$20
83:E47F  16   8   LDA $0BAD
83:E482  16   8   SEC
83:E483  16   8   SBC $05           ; Subtract the child integer position from player X.
83:E485  16   8   BCC $83:E492      ; Borrow takes the left branch.
83:E487  16   8   SEP #$20
83:E489   8   8   LDA $0B
83:E48B   8   8   ORA #$01
83:E48D   8   8   STA $0B           ; Player at or right sets bit zero, changing $12 to $13.
83:E48F   8   8   JMP $E49A         ; Join the facing test.
```

### 83:E492

Left and right child flags.

```asm
; Source    M   X   Instruction       Interpretation
83:E492  16   8   SEP #$20          ; Restore byte A.
83:E494   8   8   LDA $0B
83:E496   8   8   ORA #$00
83:E498   8   8   STA $0B           ; OR with zero keeps $12 unchanged on the left branch.
83:E49A   8   8   LDA $0B
83:E49C   8   8   AND #$01
83:E49E   8   8   BEQ $83:E4A6      ; Clear bit zero skips setting facing.
83:E4A0   8   8   LDA #$40
83:E4A2   8   8   ORA $11
83:E4A4   8   8   STA $11           ; Set facing bit six on the right branch.
```

### 83:E4C5

Tombot immediate takeoff fields.

```asm
; Source    M   X   Instruction       Interpretation
83:E4C5  16   8   LDA #$0180
83:E4C8  16   8   STA $1C           ; Set upward speed $0180.
83:E4CA  16   8   LDA $05
83:E4CC  16   8   STA $3C           ; Save home X.
83:E4CE  16   8   SEP #$20          ; Return to byte stores.
83:E4D0   8   8   LDA $0B
83:E4D2   8   8   AND #$10
83:E4D4   8   8   BEQ $83:E4E5      ; The generated child's bit four selects the immediate path.
83:E4D6   8   8   LDA #$02
83:E4D8   8   8   STA $34           ; Start a two-update timer.
83:E4DA   8   8   LDA #$04
83:E4DC   8   8   STA $01           ; Select phase four.
83:E4DE   8   8   STZ $1A           ; Clear only the low horizontal byte.
83:E4E0   8   8   STZ $1C           ; Clear only upward velocity low, retaining $0100.
83:E4E2   8   8   JMP $E4E9         ; Join the animation setup.
```

### 84:8011

Stage command pointer resolution.

```asm
; Source    M   X   Instruction       Interpretation
84:8011   8   8   PHP               ; Save status while retaining displacements.
84:8012   8   8   SEP #$30          ; Use byte widths.
84:8014   8   8   XBA
84:8015   8   8   LDA #$00
84:8017   8   8   XBA
84:8018   8   8   ASL A             ; Doubling command zero clears carry.
84:8019   8   8   TAY
84:801A   8   8   PHD               ; Save the actor direct page.
84:801B   8   8   PHB               ; Save DBR.
84:801C   8   8   LDA #$84
84:801E   8   8   PHA
84:801F   8   8   PLB               ; Make $84 the data bank.
84:8020   8   8   PEA $0000
84:8023   8   8   PLD               ; Install scratch direct page zero.
84:8024   8   8   TYA
84:8025   8   8   LDX $1F7A         ; Read stage ID.
84:8028   8   8   ADC $B8A2,X       ; Add stage-eight displacement $A9 to the doubled command.
84:802B   8   8   TAX
84:802C   8   8   LDA $B8A2,X       ; Read low pointer byte at $84:B94B.
84:802F   8   8   STA $20           ; Save its low byte.
84:8031   8   8   LDA $B8A3,X       ; Read the adjacent high byte.
84:8034   8   8   STA $21           ; Complete the script pointer.
```

### 84:9E10

Igloo receiver column calculation and high-bit branch.

```asm
; Source    M   X   Instruction       Interpretation
84:9E10   8  16   REP #$20
84:9E12  16  16   STX $1F1E         ; Save the weapon slot.
84:9E15  16  16   LDA $000A,X       ; Use the weapon object's selector at offset $0A.
84:9E18  16  16   AND #$00FF
84:9E1B  16  16   STA $0000         ; Save the zero-extended byte without subtracting one.
84:9E1E  16  16   LDA $28
84:9E20  16  16   AND #$00FF
84:9E23  16  16   ASL A             ; Double the actor's row $11 to $22.
84:9E24  16  16   TAY
84:9E25  16  16   LDA $EF37,Y       ; The relative word at $86:EF59 is $0226.
84:9E28  16  16   CLC
84:9E29  16  16   ADC $0000         ; Add the weapon column directly, indexing from $86:F15D.
84:9E2C  16  16   TAY
84:9E2D  16  16   SEP #$20
84:9E2F   8  16   STZ $0005         ; Initialize response scratch.
84:9E32   8  16   LDA $0000
84:9E35   8  16   STA $1F1D         ; Remember the weapon ID.
84:9E38   8  16   LDA #$01
84:9E3A   8  16   STA $0004         ; Initialize result one.
84:9E3D   8  16   LDA #$00
84:9E3F   8  16   XBA
84:9E40   8  16   LDA $EF37,Y       ; Column $13 reads $04 at $86:F170. Column $14 reads $80 at $86:F171.
84:9E43   8  16   BPL $84:9E53      ; A positive numeric response enters the HP path.
84:9E45   8  16   STX $0000         ; Save the weapon address for special handling.
84:9E48   8  16   AND #$7F
84:9E4A   8  16   TAX
84:9E4B   8  16   JSR ($9EE5,X)     ; For $80, mask to offset zero and dispatch via $84:9EE5.
84:9E4E   8  16   LDX $0000
84:9E51   8  16   BRA $84:9EA4      ; Bypass subtraction after the special response.
```

### 84:9E53

Numeric damage path.

```asm
; Source    M   X   Instruction       Interpretation
84:9E53   8  16   BNE $84:9E58      ; Nonzero entries leave the hit result set.
84:9E55   8  16   STZ $0004         ; Zero clears the scratch result.
84:9E58   8  16   LDA $1F1D
84:9E5B   8  16   CMP #$19
84:9E5D   8  16   BEQ $84:9E63      ; Handle the first fist column.
84:9E5F   8  16   CMP #$1A
84:9E61   8  16   BNE $84:9E69      ; Other than the second fist, skip its command.
84:9E63   8  16   LDA #$3C
84:9E65   8  16   JSL $8088A2       ; Invoke the shared command service.
84:9E69   8  16   LDA $27
84:9E6B   8  16   AND #$7F          ; Ignore HP bit seven.
84:9E6D   8  16   SEC
84:9E6E   8  16   SBC $EF37,Y       ; Subtract the actual table byte. On a fresh Igloo, $13 changes 16 to 12.
84:9E71   8  16   BMI $84:9E94      ; Negative result enters lethal handling.
84:9E73   8  16   BEQ $84:9E94      ; Zero also enters lethal handling.
84:9E75   8  16   STA $27           ; Store positive remaining HP.
```

### 84:9EE9

Special response for column $14 and other $80 entries.

```asm
; Source    M   X   Instruction       Interpretation
84:9EE9   8  16   LDX $0000         ; Restore weapon slot address.
84:9EEC   8  16   LDA #$04
84:9EEE   8  16   STA $0001,X       ; Set weapon phase four.
84:9EF1   8  16   STZ $0002,X       ; Clear its substate.
84:9EF4   8  16   LDA $000A,X
84:9EF7   8  16   CMP #$1D
84:9EF9   8  16   BEQ $84:9EFE      ; Skip increment only for weapon ID $1D.
84:9EFB   8  16   INC $0030,X       ; Increment the weapon response byte.
84:9EFE   8  16   STZ $0004         ; Clear the ordinary result.
84:9F01   8  16   INC $0005         ; Increment the special result.
84:9F04   8  16   LDA #$10
84:9F06   8  16   JSL $8088A2       ; Request response feedback. No actor HP store occurs on this branch.
84:9F0A   8  16   RTS
```

### 80:D36B

Small-effect selector in the ordinary effect pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D36B   8   8   LDA $0A           ; Read the small-effect ID.
80:D36D   8   8   ASL A
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Double $2B to select $80:F425.
```

### 80:F522

Small effect $2B bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F522   8   8   JSL $83F945       ; The fixed pair and centered effects share this handler.
80:F526   8   8   RTS
```

### 83:F945

First use of the effect subtype.

```asm
; Source    M   X   Instruction       Interpretation
83:F945   8   8   LDA $01
83:F947   8   8   BNE $83:F9B5      ; Nonzero phase skips initialization.
83:F949   8   8   INC $01           ; Mark initialization.
83:F94B   8   8   REP #$30
83:F94D  16  16   LDA $0B
83:F94F  16  16   AND #$007F        ; Keep subtype bits zero through six.
83:F952  16  16   ASL A
83:F953  16  16   ASL A
83:F954  16  16   TAY               ; Multiply by four for a record offset.
```

### 82:827D

First phase assignment in common initialization.

```asm
; Source    M   X   Instruction       Interpretation
82:827D   8   8   LDA #$02
82:827F   8   8   STA $01           ; Set phase two.
82:8281   8   8   LDA #$03
82:8283   8   8   STA $28           ; Set default receiver row before the Igloo overrides it.
```

### 84:A4AB

Shared explosion request parameters.

```asm
; Source    M   X   Instruction       Interpretation
84:A4AB   8   8   PHP               ; Preserve the caller's status.
84:A4AC   8   8   LDA #$23
84:A4AE   8   8   JSL $8088A2       ; Submit a command before allocation.
84:A4B2   8   8   REP #$20
84:A4B4  16   8   LDA $05
84:A4B6  16   8   STA $0000         ; Copy current integer X.
84:A4B9  16   8   LDA $08
84:A4BB  16   8   STA $0002         ; Copy current integer Y.
84:A4BE  16   8   LDA #$0508
84:A4C1  16   8   STA $0004         ; Set request parameters $08 and $05.
84:A4C4  16   8   BRA $84:A463      ; Continue to shared effect allocation.
```

### 84:A463

Explosion capacity gate.

```asm
; Source    M   X   Instruction       Interpretation
84:A463  16   8   REP #$10          ; Widen indexes.
84:A465  16  16   SEP #$20          ; Restore byte A.
84:A467   8  16   JSL $8282D3       ; Request a small-effect slot.
84:A46B   8  16   BNE $84:A4A9      ; Failure skips initialization and restores caller status. Neither explosion has a reserved slot.
```

## Sources

- `docs/enemies/native/igloo-spawner-controller.md`
- `docs/enemies/native/tombot-source.json`
- `docs/enemies/native/tombot-controller.md`
- `tools/parity/extract_x1_tombot_source.py`
- `tools/parity/extract_breakable_source.py`
- `EnemyExtractor/Data/catalog.json`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `XSharpShared/Engine/Enemies/X1/X1IglooSpawnerControl.cs`
- `XSharpShared/Engine/Enemies/X1/X1TombotControl.cs`
- `XSharp/Engine/Entities/Enemies/Igloo.cs`
- `XSharp/Engine/Entities/Enemies/Enemy.cs`
- `XSharp/Engine/Entities/Enemies/Tombot/Tombot.cs`
- `XSharp/Engine/Entities/INativeWeaponAttack.cs`
- `XSharp.Tests/X1IglooSpawnerControlTests.cs`
- `XSharp.Tests/IglooWeaponPolicyTests.cs`
- `tools/parity/audit_x1_penguin_ending.py`

## Open questions

- Igloo.OnTakeDamage assigns four to native column $14 and omits $13. IglooWeaponPolicyTests expects 12 HP for $14. The extract_breakable_source.py description repeats that mismatch. For a fresh receiver and raw native selectors this revision instead gives 12 HP for $13 and preserves 16 for $14. The mapping from equipped weapon names to these columns was not traced here.
- Static placements were decoded independently from all 13 unexpanded X1 streams. The stage-eight pointer at $85:82D2 selects $85:9A16. Placement does not establish activation times, offscreen admission or room cleanup.
- For f free small-effect slots at destruction with no intervening changes, the centered loop draws min(25, max(0, f - 2)) times. The two explosions compete for remaining capacity. Igloo.OnBroke delegates to a single inherited explosion and applies the matching foreground edit. The reviewed C# path lacks the fixed pair, randomized loop and shifted explosion. Total host RNG differences were not measured.
- X1IglooSpawnerControl preserves countdown ordering and the cutoff. The host counts queued or living Tombots and checks general entity capacity. The ROM tests slot header words in a fixed pool. The ROM resolves child facing on its setup dispatch while the adapter supplies an earlier preset as well. A player crossing between the two calls is a potential timing difference.
- Absolute reads assume the usual $86 data bank and low WRAM mirror. Shared secondary effect behavior, complete child flight and presentation were outside this static review. No emulator or managed tests were run.

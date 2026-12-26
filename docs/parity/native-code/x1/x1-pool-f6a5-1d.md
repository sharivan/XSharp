# X1 — Upgraded Buster muzzle, repeated contact and the separate $1D selectors

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. Player weapon $1D has no direct placement family. Once Buster $02 owns an active slot, either firing path can reserve one more slot for the muzzle without incrementing the player counter again. The muzzle captures direction once and follows integer player coordinates on every active call. Its first update already selects collision offset four. Eleven active updates precede release on the twelfth. State two skips the local hit-byte clear. States four, six and eight clear the byte without changing state or restarting the clock. The archived point-blank trajectory shows state eight on all eleven recorded ticks, including five ticks after the final muzzle contact.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page | +$33 | 1 | Weapon family. Zero is necessary for the secondary attempt. | `81:94CE`, `81:9D3D` |
| Player direct page | +$35 | 1 | Count of primary shots. Both activation paths increment once before calling the helper. | `81:93AB`, `81:93E6`, `81:943D`, `81:9476` |
| Player direct page | +$59 | 1 | Selector used to choose the primary. Cleared when the firing path returns. | `81:94A5`, `81:94B5`, `81:9428`, `81:94A2` |
| Low WRAM scratch | +$04 | 2 | Weapon integer X followed by its absolute center separation. | `84:9C24`, `84:9C99`, `84:9CA6` |
| Low WRAM scratch | +$06 | 2 | Weapon integer Y followed by its absolute center separation. | `84:9C2A`, `84:9CE0`, `84:9CED` |
| Low WRAM scratch | +$08 | 2 | Weapon and receiver flags consumed via overlapping word BIT tests. | `84:9C3C`, `84:9C41`, `84:9C74`, `84:9C8E` |
| Low WRAM scratch | +$00 | 2 | Horizontal extent sum, then signed inclusive overlap, later repurposed by the response. | `84:9C55`, `84:9C57`, `84:9CAB`, `84:9CB8`, `84:9E1B` |
| Low WRAM scratch | +$02 | 2 | Vertical extent sum and signed inclusive overlap. | `84:9C60`, `84:9C62`, `84:9CF2`, `84:9CFF` |
| Muzzle direct page or indexed player weapon record | +$00 | 1 | Activity. Allocation tests both this byte and +$01 but the sweep tests this byte alone. The secondary increments zero to one. | `82:8343`, `81:9D4F`, `80:D3FB`, `80:D41C`, `82:83A5` |
| Muzzle direct page or indexed player weapon record | +$01 | 1 | Unscaled byte index into five words. Zero initializes, two follows, four through eight clear the hit byte and then follow. No automatic reset to two. | `83:A59B`, `83:A5AC`, `84:9E7F`, `84:9E9D`, `82:83A5` |
| Muzzle direct page or indexed player weapon record | +$02 | 2 | Secondary states cleared on a nonlethal hit and on retirement. Neither changes the muzzle phase lookup. | `84:9E82`, `84:9E85`, `82:83A7` |
| Muzzle direct page or indexed player weapon record | +$04 | 3 | X fraction then integer word. Only the integer follows the player and only that word enters the contact calculation. | `83:A5DD`, `84:9C21`, `80:D43B` |
| Muzzle direct page or indexed player weapon record | +$07 | 3 | Y fraction then integer word. Both the initializer and subsequent ticks share this store. | `83:A5E2`, `84:9C27`, `80:D43F` |
| Muzzle direct page or indexed player weapon record | +$0A | 1 | Player table ID. $02 is the primary and $1D is the muzzle. The receiver also uses this same byte as an unscaled damage column. | `81:9D41`, `81:9D54`, `80:D449`, `84:9E15`, `84:9E88` |
| Muzzle direct page or indexed player weapon record | +$0E | 1 | The visibility test writes zero or $81 before the capacity check. The standard weapon search checks activity and +$30 instead. | `80:D447`, `82:80D6`, `82:80DD`, `84:9B5A`, `84:9B5F` |
| Muzzle direct page or indexed player weapon record | +$0F | 1 | Bits zero through six give a collider byte displacement. Bit seven terminates this weapon immediately after writing the last pointer. | `84:8F44`, `83:A5E8`, `83:A5F5`, `82:83A9` |
| Muzzle direct page or indexed player weapon record | +$10 | 1 | Set to $FF. The word mask after reading +$0F removes this adjacent byte from the pointer calculation. | `83:A5B0`, `83:A5E8`, `83:A5EA` |
| Muzzle direct page or indexed player weapon record | +$11 | 1 | Direction is bit six. Initialization saves the player bits $70 with bits $06 forced. The receiver uses the saved weapon direction even if the player turns. | `83:A5BB`, `83:A5BE`, `83:A5C2`, `84:9C39`, `84:9C74` |
| Muzzle direct page or indexed player weapon record | +$12 | 1 | Unscaled queue offset, read only after visibility succeeds. The muzzle initializer does not set it. | `82:80E1`, `82:80E7` |
| Muzzle direct page or indexed player weapon record | +$13 | 1 | Unsigned remaining calls in a control entry. Predecrement on every active tick includes the first call. | `84:8F3E`, `84:8EEE`, `84:8EF0` |
| Muzzle direct page or indexed player weapon record | +$14 | 2 | In-bank control pointer. Group $54 selects $AF:C93F. The relative word two selects $AF:C941. Timing advances by three bytes. | `84:8F20`, `84:8F34`, `84:8F38`, `84:8EF8`, `84:8EFA` |
| Muzzle direct page or indexed player weapon record | +$16 | 1 | Group number multiplied by three to index a far-pointer directory. | `83:A5CE`, `84:8F0E`, `84:8F18` |
| Muzzle direct page or indexed player weapon record | +$18 | 1 | Constant eight installed once. No local transition depends on this value. | `83:A5B4` |
| Muzzle direct page or indexed player weapon record | +$1A | 2 | Signed speed word considered for receiver reaction side, even though this muzzle follows player X directly. All 55 archived muzzle rows have zero horizontal velocity. | `84:9EA9`, `84:9EAC`, `84:9EB7` |
| Muzzle direct page or indexed player weapon record | +$20 | 2 | Pointer in bank $86. Base $C04E plus offsets $04, $08, $0C, $10, $14 or $18 selects a four-byte collision record. | `83:A5EE`, `83:A5F1`, `84:9C16`, `84:9C44` |
| Muzzle direct page or indexed player weapon record | +$22 | 4 | Prior integer coordinates at +$22 and +$24 on normal player weapon traversal. The follow code ignores them. | `80:D43D`, `80:D441`, `83:A5DA`, `83:A5DF` |
| Muzzle direct page or indexed player weapon record | +$30 | 1 | Nonzero excludes a weapon from the scan. State two bypasses the local clear. ID $1D is the exception to the ordinary nonlethal increment. | `83:A5B6`, `83:A5D6`, `84:9B5F`, `84:9E8D`, `84:9E8F` |
| Muzzle direct page or indexed player weapon record | +$31 | 2 | Constant $AB50 stored low byte first. No interpretation as a pointer is required for this controller. | `83:A5C6`, `83:A5CA` |
| Muzzle direct page or indexed player weapon record | +$33 | 4 | Shared damage tail writes contact X and Y words, independent of the player coordinates copied on the next tick. | `84:9ED3`, `84:9ED9` |
| Gun Volt receiver in D | +$0E | 1 | Prior visibility survives the high-bit clear as a low bit. Zero suppresses the weapon scan before the current visibility is refreshed. | `80:D554`, `84:9B51`, `82:DA1D` |
| Gun Volt receiver in D | +$20 | 2 | Gun Volt sets $CDF2. Its center offset is (0,1) and extents are (16,29), confirmed against the managed hitbox. | `82:DA54`, `84:9C0F`, `84:9C47` |
| Gun Volt receiver in D | +$27 | 1 | Initial health sixteen. The previous response flag is stripped before the scan and restored on an ordinary hit. | `82:DA43`, `84:9B49`, `84:9E75`, `84:9EA2`, `82:D9FD` |
| Gun Volt receiver in D | +$28 | 1 | Index three points to a relative word $00A0, making the row base $86:EFD7. | `82:8283`, `84:9E1E`, `84:9E25` |
| Gun Volt receiver in D | +$30 | 1 | Independent receiver gate. A nonzero value suppresses the whole weapon scan. | `82:829F`, `84:9B4D`, `84:9B4F` |
| Low WRAM | $0BAD | 2 | Player X integer. Copied each dispatch including the terminal tick. | `83:A5DA`, `83:A5DD` |
| Low WRAM | $0BB0 | 2 | Player Y integer. Neither velocity nor launch offset is added. | `83:A5DF`, `83:A5E2` |
| Low WRAM | $0BB9 | 1 | Player attributes sampled only on initialization. | `83:A5BB`, `83:A5C2` |
| Low WRAM | $1F0D | 1 | Pending shot selector. Primary ID plus one, independent of the secondary request. | `81:93B1`, `81:93CC`, `81:945E` |
| Low WRAM | $1F13 | 1 | Choose the player sweep. Nonzero can skip positive-status muzzle updates. | `80:D233`, `80:D236` |
| Low WRAM | $1F14 | 1 | Choose the second sweep independently. Its restricted range overlaps this weapon pool. | `80:D24D`, `80:D250` |
| Low WRAM | $1F1B | 1 | Reaction side zero or $40 from weapon speed, then X comparison when the speed is zero. | `84:9EA6`, `84:9EB2`, `84:9EBA` |
| Low WRAM | $1F1D | 1 | Selected unscaled weapon ID during ordinary damage handling. | `84:9E35`, `84:9E58` |
| Low WRAM | $1F1E | 2 | Address of the first qualifying player weapon. | `84:9E12` |
| Collision box at DBR $86, X receiver or Y weapon | +$00 | 1 | Signed center X offset mirrored if the corresponding bit six is set. | `84:9C66`, `84:9C74`, `84:9C80`, `84:9C8E` |
| Collision box at DBR $86, X receiver or Y weapon | +$01 | 1 | Signed Y offset used directly. | `84:9CBC`, `84:9CCE` |
| Collision box at DBR $86, X receiver or Y weapon | +$02 | 1 | Unsigned horizontal extent. | `84:9C4E`, `84:9C52` |
| Collision box at DBR $86, X receiver or Y weapon | +$03 | 1 | Unsigned vertical extent. | `84:9C59`, `84:9C5D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D239` | `10 D4` | `80` | `80:D410` | `80:D238` | Restricted player weapon sweep. |
| `80:D23E` | `F3 D3` | `80` | `80:D3F3` | `80:D23D` | Ordinary player weapon sweep. |
| `80:D253` | `C0 D4` | `80` | `80:D4C0` | `80:D252` | Restricted projectile sweep. |
| `80:D258` | `A3 D4` | `80` | `80:D4A3` | `80:D257` | Ordinary projectile sweep. |
| `80:D400` | `39 D4` | `80` | `80:D439` | `80:D3FF` | Normal snapshots and dispatch. |
| `80:D41F` | `43 D4` | `80` | `80:D443` | `80:D41E` | Restricted dispatch without snapshots. |
| `80:D428` | `B4 80 82` | encoded | `82:80B4` | `80:D427` | Visibility and queue check on previously submitted positive records. |
| `80:F6DF` | `72 F7` | `80` | `80:F772` | `80:D44D` | Last word before the first bridge at $F6E1, local $1D. |
| `80:F773` | `9B A5 83` | encoded | `83:A59B` | `80:F772` | Player muzzle controller. |
| `83:A5A0` | `AA A5` | `83` | `83:A5AA` | `83:A59D` | 00 initializes and advances. |
| `83:A5A2` | `D8 A5` | `83` | `83:A5D8` | `83:A59D` | 02 follows without clearing +$30 here. |
| `83:A5A4` | `D6 A5` | `83` | `83:A5D6` | `83:A59D` | 04 clears +$30 first. Its producer is outside this review. |
| `83:A5A6` | `D6 A5` | `83` | `83:A5D6` | `83:A59D` | 06 uses the same clear after lethal damage. |
| `83:A5A8` | `D6 A5` | `83` | `83:A5D6` | `83:A59D` | 08 uses the same clear after nonlethal damage. |
| `83:A5D3` | `07 8F 84` | encoded | `84:8F07` | `83:A5D2` | Choose a control sequence. |
| `83:A5E5` | `EA 8E 84` | encoded | `84:8EEA` | `83:A5E4` | Decrement the selected control timer. |
| `83:A5EF` | `4E C0` | `86` | `86:C04E` | `83:A5EE` | Base operand for the collision pointer. The collision reader uses the ordinary data bank $86. |
| `83:A5FA` | `A3 83 82` | encoded | `82:83A3` | `83:A5F9` | Clear this weapon record. |
| `83:A5FE` | `CA 8F 84` | encoded | `84:8FCA` | `83:A5FD` | Shared live-weapon call, outside the clock analysis. |
| `83:A602` | `B4 80 82` | encoded | `82:80B4` | `83:A601` | Visibility test and queue dispatch. |
| `81:93C1` | `3E 83 82` | encoded | `82:833E` | `81:93C0` | Initial free-word search. |
| `81:9453` | `3E 83 82` | encoded | `82:833E` | `81:9452` | Initial free-word search. |
| `81:93C7` | `A5 94` | `81` | `81:94A5` | `81:93C6` | Map the charge selection to an ID. |
| `81:9459` | `A5 94` | `81` | `81:94A5` | `81:9458` | Map the charge selection to an ID. |
| `81:93EF` | `3D 9D` | `81` | `81:9D3D` | `81:93EE` | Conditionally reserve the additional muzzle. |
| `81:947F` | `3D 9D` | `81` | `81:9D3D` | `81:947E` | Conditionally reserve the additional muzzle. |
| `81:9D4A` | `3E 83 82` | encoded | `82:833E` | `81:9D49` | Rescan the player records after occupying the primary. |
| `81:C71E` | `58 83 82` | encoded | `82:8358` | `81:C71D` | Separate projectile scan. |
| `80:D4B0` | `E9 D4` | `80` | `80:D4E9` | `80:D4AF` | Normal second dispatch. |
| `80:D4CF` | `F3 D4` | `80` | `80:D4F3` | `80:D4CE` | Restricted second dispatch. |
| `80:F7CD` | `85 F8` | `80` | `80:F885` | `80:D4FD` | Other $1D word at $F793 plus $3A. |
| `80:F886` | `FF 83 87` | encoded | `87:83FF` | `80:F885` | Independent projectile handler. |
| `AF:A0FC` | `3F C9 AF` | encoded | `AF:C93F` | `84:8F1C` | Group $54 directory record. The low word is read here and the bank separately at $84:8F24. |
| `80:D272` | `00 D5` | `80` | `80:D500` | `80:D271` | Regular receiver scan. |
| `80:D50D` | `46 D5` | `80` | `80:D546` | `80:D50C` | Regular snapshots and dispatch. |
| `80:F945` | `94 FA` | `80` | `80:FA94` | `80:D55A` | Actor $29 at $F8F3 plus $52. |
| `80:FA95` | `E8 D9 82` | encoded | `82:D9E8` | `80:FA94` | Gun Volt receiver. |
| `82:D9F6` | `43 9B 84` | encoded | `84:9B43` | `82:D9F5` | First eligible overlapping player weapon wins. |
| `82:DA1E` | `B4 80 82` | encoded | `82:80B4` | `82:DA1D` | Refresh the receiver visibility byte after collision. |
| `82:DA25` | `2D DA` | `82` | `82:DA2D` | `82:D9EE` | Initialize the receiver. |
| `82:DA27` | `6D DA` | `82` | `82:DA6D` | `82:D9EE` | Live action two. |
| `82:DA29` | `A6 DA` | `82` | `82:DAA6` | `82:D9EE` | Live action four. |
| `82:DA2B` | `D8 DA` | `82` | `82:DAD8` | `82:D9EE` | Live action six. |
| `82:DA2E` | `7D 82 82` | encoded | `82:827D` | `82:DA2D` | Set the common receiver row. |
| `82:DA52` | `F2 CD` | `86` | `86:CDF2` | `82:DA51` | Gun Volt collision record with center offset (0,1) and extents (16,29). |
| `84:9B65` | `0E 9C 84` | encoded | `84:9C0E` | `84:9B64` | Inclusive box test. |
| `84:9B6B` | `10 9E` | `84` | `84:9E10` | `84:9B6A` | Resolve the first overlap. |
| `84:9E26` | `37 EF` | `86` | `86:EF37` | `84:9E25` | Base of the relative receiver table in the normal data bank. |
| `84:9E41` | `37 EF` | `86` | `86:EF37` | `84:9E40` | The same base plus the selected row offset and ID. |
| `84:9E6F` | `37 EF` | `86` | `86:EF37` | `84:9E6E` | Reread the same byte during subtraction. |
| `84:9ECA` | `44 A5 84` | encoded | `84:A544` | `84:9EC9` | Common contact coordinate helper. |
| `82:80EA` | `0B 81` | `82` | `82:810B` | `82:80E7` | Displacement 0 uses counter $E8 and list $0960. |
| `82:80EC` | `20 81` | `82` | `82:8120` | `82:80E7` | Displacement 2 uses counter $E9 and list $09A0. |
| `82:80EE` | `35 81` | `82` | `82:8135` | `82:80E7` | Displacement 4 uses counter $EA and list $09E0. |
| `82:80F0` | `4A 81` | `82` | `82:814A` | `82:80E7` | Displacement 6 uses counter $EB and list $0A20. |
| `82:80F2` | `5F 81` | `82` | `82:815F` | `82:80E7` | Displacement 8 uses counter $EC and list $0A60. |
| `82:80F4` | `F6 80` | `82` | `82:80F6` | `82:80E7` | Displacement 10 uses counter $E7 and list $0920. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:801B

Establish the regular data bank.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86
80:801D   8   8   PHA
80:801E   8   8   PLB               ; The early bank setup and the archived collision records agree on $86.
```

### 80:D22C

Choose a player weapon pass after the player controller.

```asm
; Source    M   X   Instruction       Interpretation
80:D22C   8   8   JSL $81812E
80:D230   8   8   STZ $0BD4         ; Clear the separate player byte at $0BD4.
80:D233   8   8   LDX $1F13
80:D236   8   8   BEQ $80:D23D      ; Zero selects the normal pass.
80:D238   8   8   JSR $D410         ; Nonzero calls the restricted pass.
```

### 80:D23B

Skip the normal pass after the restricted one.

```asm
; Source    M   X   Instruction       Interpretation
80:D23B   8   8   BRA $80:D240      ; Both paths continue with a separate record class.
```

### 80:D23D

Call the normal pass and test the next class.

```asm
; Source    M   X   Instruction       Interpretation
80:D23D   8   8   JSR $D3F3         ; The first eight weapons use the same range as the muzzle allocator.
80:D240   8   8   LDX $1F13
80:D243   8   8   BEQ $80:D24A      ; The following class uses a different stride and directory.
80:D245   8   8   JSR $D46D
```

### 80:D248

Continue after the other restricted class.

```asm
; Source    M   X   Instruction       Interpretation
80:D248   8   8   BRA $80:D24D      ; The following gate uses $1F14.
```

### 80:D24A

Disambiguate the following weapon selector.

```asm
; Source    M   X   Instruction       Interpretation
80:D24A   8   8   JSR $D450
80:D24D   8   8   LDX $1F14
80:D250   8   8   BEQ $80:D257      ; Zero selects the separate normal projectile sweep.
80:D252   8   8   JSR $D4C0         ; The restricted version spans both ranges.
80:D255   8   8   BRA $80:D25A
```

### 80:D257

The ordinary second weapon sweep starts at $1428.

```asm
; Source    M   X   Instruction       Interpretation
80:D257   8   8   JSR $D4A3         ; Its separate dispatch cannot supply the normal muzzle path.
80:D25A   8   8   LDX $1F16         ; Next class follows.
```

### 80:D25D

Choose the intervening pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D25D   8   8   BEQ $80:D264      ; Both paths continue toward the regular enemy sweep.
80:D25F   8   8   JSR $D316
80:D262   8   8   BRA $80:D267
```

### 80:D264

Choose which regular enemy pass follows the weapon passes.

```asm
; Source    M   X   Instruction       Interpretation
80:D264   8   8   JSR $D2F4
80:D267   8   8   LDX $1F15
80:D26A   8   8   BEQ $80:D271      ; Zero allows the ordinary receiver sweep.
80:D26C   8   8   JSR $D51D
80:D26F   8   8   BRA $80:D274      ; Other mode skips the ordinary sweep.
```

### 80:D271

Visit regular enemies later in the ordinary update.

```asm
; Source    M   X   Instruction       Interpretation
80:D271   8   8   JSR $D500         ; Gun Volt can see the weapon positions already updated in this pass.
80:D274   8   8   LDA #$80          ; Later processing follows the regular sweep.
```

### 80:D3F3

Run eight player weapon slots in ascending order.

```asm
; Source    M   X   Instruction       Interpretation
80:D3F3   8   8   REP #$20
80:D3F5  16   8   LDA #$1228
80:D3F8  16   8   TCD
80:D3F9  16   8   SEP #$30          ; Narrow both accumulator and indices after installing D.
80:D3FB   8   8   LDA $00
80:D3FD   8   8   BEQ $80:D402      ; A zero activity byte bypasses the record.
80:D3FF   8   8   JSR $D439         ; Save the pre-update coordinates on this path.
80:D402   8   8   REP #$21
80:D404  16   8   TDC
80:D405  16   8   ADC #$0040
80:D408  16   8   CMP #$1428        ; The upper bound $1428 is exclusive.
80:D40B  16   8   BCC $80:D3F8
80:D40D  16   8   SEP #$30
80:D40F   8   8   RTS
```

### 80:D410

Only a negative status dispatches during the restricted sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:D410   8   8   REP #$20
80:D412  16   8   LDA #$1228
80:D415  16   8   TCD
80:D416  16   8   SEP #$30
80:D418   8   8   LDA $00
80:D41A   8   8   BEQ $80:D42B
80:D41C   8   8   BPL $80:D423      ; A fresh muzzle starts positive and bypasses motion here.
80:D41E   8   8   JSR $D443         ; A negative record enters after the normal position saves.
80:D421   8   8   BRA $80:D42B
```

### 80:D423

Conditionally submit an existing record without advancing it.

```asm
; Source    M   X   Instruction       Interpretation
80:D423   8   8   LDA $0E
80:D425   8   8   BPL $80:D42B      ; Only a previously negative +$0E takes this call.
80:D427   8   8   JSL $8280B4
80:D42B   8   8   REP #$21
80:D42D  16   8   TDC
80:D42E  16   8   ADC #$0040
80:D431  16   8   CMP #$1428        ; Use the same eight records.
80:D434  16   8   BCC $80:D415
80:D436  16   8   SEP #$30
80:D438   8   8   RTS
```

### 80:D439

Save both integer coordinates.

```asm
; Source    M   X   Instruction       Interpretation
80:D439   8   8   REP #$20
80:D43B  16   8   LDA $05
80:D43D  16   8   STA $22           ; The muzzle will replace X and Y from the player.
80:D43F  16   8   LDA $08
80:D441  16   8   STA $24           ; Continue with the shared ID lookup.
```

### 80:D443

Jump through the player weapon directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D443   8   8   SEP #$20
80:D445   8   8   LDA #$80
80:D447   8   8   TRB $0E           ; Clear bit seven before the controller runs.
80:D449   8   8   LDA $0A
80:D44B   8   8   ASL A             ; Double local ID $1D to byte offset $3A.
80:D44C   8   8   TAX
80:D44D   8   8   JMP ($F6A5,X)     ; The program bank supplies both the pointer word and bridge.
```

### 80:D4A3

The other normal pass uses this higher pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D4A3   8   8   REP #$20
80:D4A5  16   8   LDA #$1428
80:D4A8  16   8   TCD
80:D4A9  16   8   SEP #$30
80:D4AB   8   8   LDA $00
80:D4AD   8   8   BEQ $80:D4B2
80:D4AF   8   8   JSR $D4E9         ; Normal snapshots go to the second dispatcher.
80:D4B2   8   8   REP #$21
80:D4B4  16   8   TDC
80:D4B5  16   8   ADC #$0040
80:D4B8  16   8   CMP #$1628        ; Matches the second allocator.
80:D4BB  16   8   BCC $80:D4A8
80:D4BD  16   8   SEP #$30
80:D4BF   8   8   RTS
```

### 80:D4C0

Restricted second pass overlaps the player range.

```asm
; Source    M   X   Instruction       Interpretation
80:D4C0   8   8   REP #$20
80:D4C2  16   8   LDA #$1228        ; This time the lower bound is $1228.
80:D4C5  16   8   TCD
80:D4C6  16   8   SEP #$30
80:D4C8   8   8   LDA $00
80:D4CA   8   8   BEQ $80:D4DB
80:D4CC   8   8   BPL $80:D4D3      ; A positive ordinary muzzle bypasses this second dispatch.
80:D4CE   8   8   JSR $D4F3         ; Negative entries use the other directory even in the lower range.
80:D4D1   8   8   BRA $80:D4DB
```

### 80:D4D3

Advance the wider restricted sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:D4D3   8   8   LDA $0E
80:D4D5   8   8   BPL $80:D4DB      ; Only the sign of the previous visibility byte admits the shared queue call.
80:D4D7   8   8   JSL $8280B4
80:D4DB   8   8   REP #$21
80:D4DD  16   8   TDC
80:D4DE  16   8   ADC #$0040
80:D4E1  16   8   CMP #$1628        ; The full restricted sweep spans sixteen slots.
80:D4E4  16   8   BCC $80:D4C5
80:D4E6  16   8   SEP #$30
80:D4E8   8   8   RTS
```

### 80:D4E9

Other directory and its snapshot bypass.

```asm
; Source    M   X   Instruction       Interpretation
80:D4E9   8   8   REP #$20
80:D4EB  16   8   LDA $05
80:D4ED  16   8   STA $22
80:D4EF  16   8   LDA $08
80:D4F1  16   8   STA $24
80:D4F3  16   8   SEP #$20          ; Restricted dispatch enters here.
80:D4F5   8   8   LDA #$80
80:D4F7   8   8   TRB $0E
80:D4F9   8   8   LDA $0A
80:D4FB   8   8   ASL A
80:D4FC   8   8   TAX
80:D4FD   8   8   JMP ($F793,X)     ; Local ID $1D now indexes $F7CD.
```

### 80:D500

Run regular records from $0E68 through $11E8.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68
80:D505  16   8   TCD
80:D506  16   8   SEP #$30
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F
80:D50C   8   8   JSR $D546         ; Use the regular dispatch only for occupied slots.
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040
80:D515  16   8   CMP #$1228        ; The exclusive upper bound is the weapon pool start.
80:D518  16   8   BCC $80:D505
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D546

Enter the regular actor directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24
80:D550  16   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear only bit seven of +$0E before checking the surviving low bits.
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Regular ID $29 selects Gun Volt.
```

### 80:F772

Far call to the muzzle followed by the sweep return.

```asm
; Source    M   X   Instruction       Interpretation
80:F772   8   8   JSL $83A59B       ; The full operand is $83:A59B.
80:F776   8   8   RTS               ; The eventual RTL reaches this RTS.
```

### 80:F885

The non-player $1D bridge goes to bank $87.

```asm
; Source    M   X   Instruction       Interpretation
80:F885   8   8   JSL $8783FF       ; This is a different entry from the muzzle.
80:F889   8   8   RTS
```

### 80:FA94

Gun Volt bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FA94   8   8   JSL $82D9E8       ; The full address includes bank $82.
80:FA98   8   8   RTS
```

### 81:93A8

First player firing path checks the current limit and pending selector.

```asm
; Source    M   X   Instruction       Interpretation
81:93A8   8   8   STA $0000
81:93AB   8   8   LDA $35
81:93AD   8   8   CMP $67
81:93AF   8   8   BCS $81:9426      ; A full shot count rejects the primary before any scan.
81:93B1   8   8   LDA $1F0D
81:93B4   8   8   BNE $81:9426      ; A nonzero pending byte blocks this attempt.
81:93B6   8   8   LDA $33
81:93B8   8   8   CMP #$08
81:93BA   8   8   BNE $81:93C0
81:93BC   8   8   LDA $7D
81:93BE   8   8   BNE $81:9426
81:93C0   8   8   JSL $82833E       ; The primary lookup returns a wide slot in X.
```

### 81:93C4

Activate the primary only after selecting it.

```asm
; Source    M   X   Instruction       Interpretation
81:93C4   8  16   BNE $81:9426      ; Nonzero means the primary pool is full.
81:93C6   8  16   JSR $94A5
81:93C9   8  16   BEQ $81:9426      ; Z set means failure. A mapped ID of zero is valid when TYX cleared Z.
81:93CB   8  16   INC A
81:93CC   8  16   STA $1F0D         ; The pending field stores one more than the selected ID.
81:93CF   8  16   JSR $9FFA
81:93D2   8  16   BIT $87
81:93D4   8  16   BVC $81:93E0
81:93D6   8  16   LDA #$40
81:93D8   8  16   TRB $87
81:93DA   8  16   LDA #$17
81:93DC   8  16   JSL $8088CD
81:93E0   8  16   STZ $59
81:93E2   8  16   LDA $3D
81:93E4   8  16   BNE $81:9426      ; The pending selector alone does not prove activation.
81:93E6   8  16   INC $35           ; One player count increment for this pair.
81:93E8   8  16   INC $0000,X
81:93EB   8  16   STZ $000B,X
81:93EE   8  16   JSR $9D3D         ; The primary is occupied before the independent request.
```

### 81:93F1

Finish primary pose handling with the original slot restored.

```asm
; Source    M   X   Instruction       Interpretation
81:93F1   8  16   LDA $1F0D
81:93F4   8  16   AND #$FF
81:93F6   8  16   TAY
81:93F7   8  16   LDA $BB1F,Y
81:93FA   8  16   BEQ $81:9426      ; Zero metadata skips this phase.
81:93FC   8  16   LDA #$10
81:93FE   8  16   STA $50
81:9400   8  16   STZ $6F
81:9402   8  16   LDA $13
81:9404   8  16   STA $0001
81:9407   8  16   PHX               ; Save X across sequence setup.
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
81:941E   8  16   STA $003C,X       ; The offset belongs to the primary slot only.
81:9421   8  16   LDA $0001
81:9424   8  16   STA $13
81:9426   8  16   SEP #$10
```

### 81:9428

End the first firing path.

```asm
; Source    M   X   Instruction       Interpretation
81:9428   8   8   STZ $59           ; Clear the charge selection after success or early exit.
81:942A   8   8   RTS
```

### 81:943D

Second firing path has equivalent capacity and selector gates.

```asm
; Source    M   X   Instruction       Interpretation
81:943D   8   8   LDA $35
81:943F   8   8   CMP $67
81:9441   8   8   BCS $81:94A0      ; The count comparison precedes the scan.
81:9443   8   8   LDA $1F0D
81:9446   8   8   BNE $81:94A0
81:9448   8   8   LDA $33
81:944A   8   8   CMP #$08
81:944C   8   8   BNE $81:9452
81:944E   8   8   LDA $7D
81:9450   8   8   BNE $81:94A0
81:9452   8   8   JSL $82833E       ; The second entry uses the same allocator.
```

### 81:9456

Second path also passes an occupied primary to the optional helper.

```asm
; Source    M   X   Instruction       Interpretation
81:9456   8  16   BNE $81:94A0
81:9458   8  16   JSR $94A5
81:945B   8  16   BEQ $81:94A0      ; Mapping failure skips activation.
81:945D   8  16   INC A
81:945E   8  16   STA $1F0D
81:9461   8  16   JSR $9FFA
81:9464   8  16   BIT $87
81:9466   8  16   BVC $81:9472
81:9468   8  16   LDA #$40
81:946A   8  16   TRB $87
81:946C   8  16   LDA #$17
81:946E   8  16   JSL $8088CD
81:9472   8  16   LDA $3D
81:9474   8  16   BNE $81:94A0
81:9476   8  16   INC $35           ; Count the primary once.
81:9478   8  16   INC $0000,X
81:947B   8  16   STZ $000B,X
81:947E   8  16   JSR $9D3D         ; No additional player counter increment in this helper.
```

### 81:9481

The second path computes the pose offset directly.

```asm
; Source    M   X   Instruction       Interpretation
81:9481   8  16   LDA $1F0D
81:9484   8  16   AND #$FF
81:9486   8  16   TAY
81:9487   8  16   LDA $BB1F,Y
81:948A   8  16   BEQ $81:94A0      ; A zero row skips the pose stores.
81:948C   8  16   LDA #$10
81:948E   8  16   STA $50
81:9490   8  16   STZ $6F
81:9492   8  16   LDA $0000
81:9495   8  16   ASL A
81:9496   8  16   STA $003C,X       ; X again identifies the primary even if a secondary could not be reserved.
81:9499   8  16   LDA $0000
81:949C   8  16   JSL $848F07
81:94A0   8  16   SEP #$10
```

### 81:94A2

Return with byte indices.

```asm
; Source    M   X   Instruction       Interpretation
81:94A2   8   8   STZ $59           ; Both paths clear the same player selector.
81:94A4   8   8   RTS
```

### 81:94A5

Guard a charged selection.

```asm
; Source    M   X   Instruction       Interpretation
81:94A5   8  16   LDA $59
81:94A7   8  16   BEQ $81:94B4
81:94A9   8  16   CMP #$01          ; Values zero and one bypass the gate.
81:94AB   8  16   BEQ $81:94B4
81:94AD   8  16   LDA $7D
81:94AF   8  16   BEQ $81:94B4
81:94B1   8  16   LDA #$00          ; Reject a blocked charged attempt with zero.
81:94B3   8  16   RTS
```

### 81:94B4

Select the candidate in Y and retain the Buster mapping when player +$33 is zero.

```asm
; Source    M   X   Instruction       Interpretation
81:94B4   8  16   TXY
81:94B5   8  16   LDA $59
81:94B7   8  16   LSR A             ; Use the selector divided by two.
81:94B8   8  16   TAX
81:94B9   8  16   LDA $BA76,X       ; The verified $86:BA76 row has value two at indices two and three.
81:94BC   8  16   STA $000A,Y
81:94BF   8  16   BNE $81:94CE      ; Only candidate zero can take the substitution.
81:94C1   8  16   LDA $55
81:94C3   8  16   BEQ $81:94CE
81:94C5   8  16   LDA $63
81:94C7   8  16   BNE $81:94CE
81:94C9   8  16   LDA #$06
81:94CB   8  16   STA $000A,Y
81:94CE   8  16   LDA $33
81:94D0   8  16   BEQ $81:952F      ; Buster goes straight to the result.
```

### 81:94D2

Other selections debit weapon energy.

```asm
; Source    M   X   Instruction       Interpretation
81:94D2   8  16   REP #$20
81:94D4  16  16   LDX $33
81:94D6  16  16   LDA $1F85,X
81:94D9  16  16   BIT #$3F00
81:94DC  16  16   BEQ $81:9533      ; A zero energy mask bypasses the write.
81:94DE  16  16   AND #$3FFF
81:94E1  16  16   SEC
81:94E2  16  16   SBC $BA92,X
81:94E5  16  16   BPL $81:94EA
81:94E7  16  16   LDA #$0000
81:94EA  16  16   ORA #$C000        ; Mark the clamped result.
81:94ED  16  16   STA $1F85,X
81:94F0  16  16   STZ $0004
81:94F3  16  16   LDA $59
81:94F5  16  16   AND #$00FF
81:94F8  16  16   CMP #$0004
81:94FB  16  16   BNE $81:9518
81:94FD  16  16   LDA $1F85,X
81:9500  16  16   AND #$3FFF
81:9503  16  16   SEC
81:9504  16  16   SBC $BAA4,X       ; Selection four also subtracts the secondary cost.
81:9507  16  16   BPL $81:950C
81:9509  16  16   LDA #$0000
81:950C  16  16   ORA #$C000
81:950F  16  16   STA $1F85,X
81:9512  16  16   LDA #$0009
81:9515  16  16   STA $0004         ; Record the variant offset nine.
81:9518  16  16   SEP #$20
```

### 81:951A

Return the chosen ID with the primary slot in X.

```asm
; Source    M   X   Instruction       Interpretation
81:951A   8  16   LDA $33
81:951C   8  16   CMP #$02
81:951E   8  16   BNE $81:9524
81:9520   8  16   TYX
81:9521   8  16   STZ $000B,X
81:9524   8  16   LSR A             ; Non-Buster choices are derived separately.
81:9525   8  16   CLC
81:9526   8  16   ADC #$06
81:9528   8  16   CLC
81:9529   8  16   ADC $0004
81:952C   8  16   STA $000A,Y
81:952F   8  16   LDA $000A,Y       ; The ID is in A, but the transfer that follows supplies Z.
81:9532   8  16   TYX               ; TYX sets N and Z from the nonzero slot address.
81:9533   8  16   SEP #$20
81:9535   8  16   RTS
```

### 81:9D3D

Request a second player record only for an upgraded Buster root.

```asm
; Source    M   X   Instruction       Interpretation
81:9D3D   8  16   LDA $33
81:9D3F   8  16   BNE $81:9D58      ; Reject any other player weapon family.
81:9D41   8  16   LDA $000A,X
81:9D44   8  16   CMP #$02
81:9D46   8  16   BNE $81:9D58      ; A primary other than $02 never reaches the extra search.
81:9D48   8  16   PHX               ; Save the word X identifying the active primary.
81:9D49   8  16   JSL $82833E
81:9D4D   8  16   BNE $81:9D57      ; On exhaustion restore X and leave the primary intact.
81:9D4F   8  16   INC $0000,X       ; Increment the low status byte of the vacant word.
81:9D52   8  16   LDA #$1D
81:9D54   8  16   STA $000A,X       ; Write only the new ID after activation. No owner pointer or reset of velocity is performed here.
81:9D57   8  16   PLX               ; Both outcomes recover the primary index.
81:9D58   8  16   RTS
```

### 81:C71D

A separate producer has the same literal $1D.

```asm
; Source    M   X   Instruction       Interpretation
81:C71D   8   8   JSL $828358       ; Its allocator starts at $1428.
```

### 81:C721

Distinguish the other producer by its allocation and construction.

```asm
; Source    M   X   Instruction       Interpretation
81:C721   8  16   BNE $81:C73D      ; Failure bypasses the child writes.
81:C723   8  16   INC $0000,X
81:C726   8  16   LDA #$1D
81:C728   8  16   STA $000A,X       ; The shared literal does not imply the player controller.
81:C72B   8  16   LDA $11
81:C72D   8  16   AND #$40
81:C72F   8  16   STA $0011,X
81:C732   8  16   REP #$20
81:C734  16  16   LDA $05
81:C736  16  16   STA $0005,X
81:C739  16  16   TDC
81:C73A  16  16   STA $000C,X       ; Here a parent word is explicitly supplied at +$0C.
81:C73D  16  16   SEP #$30
```

### 81:C73F

Return to the other producer.

```asm
; Source    M   X   Instruction       Interpretation
81:C73F   8   8   RTS               ; Both widths restored to eight.
```

### 82:80B4

Classify the current integer position against the padded viewport.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020
82:80C0  16   8   CMP #$0140
82:80C3  16   8   BCS $82:80D4      ; Unsigned comparison accepts X minus camera in [-32,288).
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010
82:80CF  16   8   CMP #$0100
82:80D2  16   8   BCC $82:80D9      ; Y minus camera must be in [-16,240).
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; Clear the visibility byte without releasing the weapon.
82:80D8   8   8   RTL
```

### 82:80D9

Set the visibility byte before attempting queue insertion.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Even a full queue retains $81.
82:80DF   8   8   SEP #$30
82:80E1   8   8   LDX $12           ; Use the priority byte directly. A negative value maps to displacement ten.
82:80E3   8   8   BPL $82:80E7
82:80E5   8   8   LDX #$0A
82:80E7   8   8   JMP ($80EA,X)     ; Six word pointers index separate queues.
```

### 82:80F6

Submit D to list $0920 if space remains.

```asm
; Source    M   X   Instruction       Interpretation
82:80F6   8   8   LDA $00E7
82:80F9   8   8   CMP #$20
82:80FB   8   8   BCS $82:810A      ; Reject an existing count of 32 or greater.
82:80FD   8   8   ASL A
82:80FE   8   8   TAX
82:80FF   8   8   REP #$20
82:8101  16   8   TDC
82:8102  16   8   STA $0920,X       ; Store a word direct-page address. Increment only on success.
82:8105  16   8   SEP #$20
82:8107   8   8   INC $00E7
82:810A   8   8   RTL
```

### 82:810B

Submit D to list $0960 if space remains.

```asm
; Source    M   X   Instruction       Interpretation
82:810B   8   8   LDA $00E8
82:810E   8   8   CMP #$20
82:8110   8   8   BCS $82:811F      ; Reject an existing count of 32 or greater.
82:8112   8   8   ASL A
82:8113   8   8   TAX
82:8114   8   8   REP #$20
82:8116  16   8   TDC
82:8117  16   8   STA $0960,X       ; Store a word direct-page address. Increment only on success.
82:811A  16   8   SEP #$20
82:811C   8   8   INC $00E8
82:811F   8   8   RTL
```

### 82:8120

Submit D to list $09A0 if space remains.

```asm
; Source    M   X   Instruction       Interpretation
82:8120   8   8   LDA $00E9
82:8123   8   8   CMP #$20
82:8125   8   8   BCS $82:8134      ; Reject an existing count of 32 or greater.
82:8127   8   8   ASL A
82:8128   8   8   TAX
82:8129   8   8   REP #$20
82:812B  16   8   TDC
82:812C  16   8   STA $09A0,X       ; Store a word direct-page address. Increment only on success.
82:812F  16   8   SEP #$20
82:8131   8   8   INC $00E9
82:8134   8   8   RTL
```

### 82:8135

Submit D to list $09E0 if space remains.

```asm
; Source    M   X   Instruction       Interpretation
82:8135   8   8   LDA $00EA
82:8138   8   8   CMP #$20
82:813A   8   8   BCS $82:8149      ; Reject an existing count of 32 or greater.
82:813C   8   8   ASL A
82:813D   8   8   TAX
82:813E   8   8   REP #$20
82:8140  16   8   TDC
82:8141  16   8   STA $09E0,X       ; Store a word direct-page address. Increment only on success.
82:8144  16   8   SEP #$20
82:8146   8   8   INC $00EA
82:8149   8   8   RTL
```

### 82:814A

Submit D to list $0A20 if space remains.

```asm
; Source    M   X   Instruction       Interpretation
82:814A   8   8   LDA $00EB
82:814D   8   8   CMP #$20
82:814F   8   8   BCS $82:815E      ; Reject an existing count of 32 or greater.
82:8151   8   8   ASL A
82:8152   8   8   TAX
82:8153   8   8   REP #$20
82:8155  16   8   TDC
82:8156  16   8   STA $0A20,X       ; Store a word direct-page address. Increment only on success.
82:8159  16   8   SEP #$20
82:815B   8   8   INC $00EB
82:815E   8   8   RTL
```

### 82:815F

Submit D to list $0A60 if space remains.

```asm
; Source    M   X   Instruction       Interpretation
82:815F   8   8   LDA $00EC
82:8162   8   8   CMP #$20
82:8164   8   8   BCS $82:8173      ; Reject an existing count of 32 or greater.
82:8166   8   8   ASL A
82:8167   8   8   TAX
82:8168   8   8   REP #$20
82:816A  16   8   TDC
82:816B  16   8   STA $0A60,X       ; Store a word direct-page address. Increment only on success.
82:816E  16   8   SEP #$20
82:8170   8   8   INC $00EC
82:8173   8   8   RTL
```

### 82:827D

Common regular actor initializer.

```asm
; Source    M   X   Instruction       Interpretation
82:827D   8   8   LDA #$02
82:827F   8   8   STA $01
82:8281   8   8   LDA #$03
82:8283   8   8   STA $28           ; Store three at +$28. The dedicated Gun Volt path leaves it intact.
82:8285   8   8   LDA $0A
82:8287   8   8   DEC A
82:8288   8   8   ASL A             ; The byte offset is 2 times (ID minus 1).
82:8289   8   8   TAX
82:828A   8   8   LDA $A5E4,X
82:828D   8   8   STA $16
82:828F   8   8   LDA $A5E5,X
82:8292   8   8   TAX
82:8293   8   8   LDA $7F8200,X
82:8297   8   8   STA $18
82:8299   8   8   LDA $7F8300,X
82:829D   8   8   STA $11
82:829F   8   8   STZ $30           ; Clear the receiver hit byte.
82:82A1   8   8   REP #$20
82:82A3  16   8   STZ $1A           ; The regular initializer clears velocity, unlike the separate muzzle constructor.
82:82A5  16   8   STZ $1C
82:82A7  16   8   STZ $1E
82:82A9  16   8   SEP #$20
82:82AB   8   8   RTL
```

### 82:833B

Free record result.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set Z explicitly, narrow A and retain wide X.
82:833D   8  16   RTL
```

### 82:833E

Scan exactly eight record headers.

```asm
; Source    M   X   Instruction       Interpretation
82:833E   8  16   REP #$30
82:8340  16  16   LDX #$1228
82:8343  16  16   LDA $0000,X       ; The activity and phase bytes must both be zero.
82:8346  16  16   BEQ $82:833B
82:8348  16  16   TXA
82:8349  16  16   CLC
82:834A  16  16   ADC #$0040
82:834D  16  16   TAX               ; Stride $40. The last candidate is $13E8.
82:834E  16  16   CPX #$1428
82:8351  16  16   BCC $82:8343      ; Loop until X reaches the exclusive $1428 bound.
82:8353  16  16   SEP #$20
```

### 82:8355

Exhaustion result.

```asm
; Source    M   X   Instruction       Interpretation
82:8355   8  16   LDA #$01          ; One in A clears Z without narrowing X.
82:8357   8  16   RTL
```

### 82:8358

Second pool with the same stride.

```asm
; Source    M   X   Instruction       Interpretation
82:8358   8   8   REP #$30
82:835A  16  16   LDX #$1428        ; Eight records begin at $1428.
82:835D  16  16   LDA $0000,X
82:8360  16  16   BEQ $82:833B      ; Use the same free-word return.
82:8362  16  16   TXA
82:8363  16  16   CLC
82:8364  16  16   ADC #$0040
82:8367  16  16   TAX
82:8368  16  16   CPX #$1628        ; The exclusive upper bound is now $1628.
82:836B  16  16   BCC $82:835D
82:836D  16  16   SEP #$20
82:836F   8  16   LDA #$01
82:8371   8  16   RTL
```

### 82:83A3

Release by clearing four words.

```asm
; Source    M   X   Instruction       Interpretation
82:83A3   8   8   REP #$20
82:83A5  16   8   STZ $00           ; Both activity and state must be clear for future allocation.
82:83A7  16   8   STZ $02
82:83A9  16   8   STZ $0E           ; Clear +$0E and the terminal flag byte.
82:83AB  16   8   STZ $2C           ; The last word cleared is +$2C. No general clear of inherited position fractions, velocity or queue selector.
82:83AD  16   8   SEP #$20
82:83AF   8   8   RTL
```

### 82:D9E8

Process the receiver action before the two contact checks.

```asm
; Source    M   X   Instruction       Interpretation
82:D9E8   8   8   LDA $33
82:D9EA   8   8   TSB $11
82:D9EC   8   8   LDX $01
82:D9EE   8   8   JSR ($DA25,X)     ; The action can return to the following contact calls.
82:D9F1   8   8   JSL $849B03
82:D9F5   8   8   JSL $849B43       ; Scan the player weapons before refreshing this receiver visibility.
82:D9F9   8   8   BEQ $82:DA13      ; A zero result skips this response.
82:D9FB   8   8   LDA $27
82:D9FD   8   8   AND #$7F
82:D9FF   8   8   BNE $82:DA0F      ; Nonzero low HP selects the nonlethal path.
82:DA01   8   8   JSL $84A4AB
82:DA05   8   8   LDA #$01
82:DA07   8   8   JSL $84A37F
82:DA0B   8   8   JML $828398       ; Retire this actor on defeat.
```

### 82:DA0F

Check actor retention after damage.

```asm
; Source    M   X   Instruction       Interpretation
82:DA0F   8   8   LDA #$0E
82:DA11   8   8   TRB $11           ; Clear the low attribute mask on survival.
82:DA13   8   8   LDA $0B
82:DA15   8   8   BMI $82:DA1D      ; A negative variant bypasses retention testing.
82:DA17   8   8   JSL $82806E
82:DA1B   8   8   BCS $82:DA21
82:DA1D   8   8   JML $8280B4       ; This is where the next visibility byte is produced.
```

### 82:DA21

Other retirement path.

```asm
; Source    M   X   Instruction       Interpretation
82:DA21   8   8   JML $828387       ; Ordinary out-of-range removal.
```

### 82:DA2D

Gun Volt initialization sets a collision record and health.

```asm
; Source    M   X   Instruction       Interpretation
82:DA2D   8   8   JSL $82827D       ; Common code supplies receiver three.
82:DA31   8   8   STZ $37
82:DA33   8   8   LDA $11
82:DA35   8   8   AND #$0E
82:DA37   8   8   STA $33
82:DA39   8   8   LDA #$04
82:DA3B   8   8   STA $12
82:DA3D   8   8   LDA #$03
82:DA3F   8   8   STA $26
82:DA41   8   8   LDA #$10
82:DA43   8   8   STA $27           ; Initial low health is sixteen.
82:DA45   8   8   LDA #$00
82:DA47   8   8   JSL $848F07
82:DA4B   8   8   LDA #$3C
82:DA4D   8   8   STA $34
82:DA4F   8   8   REP #$20
82:DA51  16   8   LDA #$CDF2
82:DA54  16   8   STA $20           ; Collision pointer $CDF2 uses the ordinary data bank.
82:DA56  16   8   SEP #$20
```

### 82:DA58

Check the initial placement side.

```asm
; Source    M   X   Instruction       Interpretation
82:DA58   8   8   LDA $0B
82:DA5A   8   8   BMI $82:DA67      ; A negative variant is exempt.
82:DA5C   8   8   REP #$20
82:DA5E  16   8   LDA $05
82:DA60  16   8   CMP $0BAD
82:DA63  16   8   BCC $82:DA68      ; Actor X below player X leaves the short action by discarding its return.
82:DA65  16   8   SEP #$20
82:DA67   8   8   RTS
```

### 82:DA68

Abandon the short action and remove the receiver.

```asm
; Source    M   X   Instruction       Interpretation
82:DA68  16   8   PLA               ; PLA is a word here. The following long jump returns to the bridge.
82:DA69  16   8   JML $828387
```

### 83:A59B

Select an already scaled phase.

```asm
; Source    M   X   Instruction       Interpretation
83:A59B   8   8   LDX $01           ; The byte at +$01 is used directly. No local bounds guard.
83:A59D   8   8   JMP ($A5A0,X)
```

### 83:A5AA

Initialize once and latch player attributes.

```asm
; Source    M   X   Instruction       Interpretation
83:A5AA   8   8   LDA #$02
83:A5AC   8   8   STA $01           ; Set normal state two.
83:A5AE   8   8   LDA #$FF
83:A5B0   8   8   STA $10
83:A5B2   8   8   LDA #$08
83:A5B4   8   8   STA $18
83:A5B6   8   8   STZ $30           ; Clear the hit byte here and again by fall-through.
83:A5B8   8   8   LDX $1F7A         ; The loaded index does not index the next player read.
83:A5BB   8   8   LDA $0BB9
83:A5BE   8   8   AND #$70          ; Keep bits four through six, including direction.
83:A5C0   8   8   ORA #$06
83:A5C2   8   8   STA $11           ; Force bits one and two in the saved byte.
83:A5C4   8   8   LDA #$50
83:A5C6   8   8   STA $31           ; The adjacent constants form $AB50 in little-endian order.
83:A5C8   8   8   LDA #$AB
83:A5CA   8   8   STA $32
83:A5CC   8   8   LDA #$54
83:A5CE   8   8   STA $16           ; Group $54 supplies the timing stream.
83:A5D0   8   8   LDA #$00
83:A5D2   8   8   JSL $848F07       ; Start sequence zero. The same call consumes the first duration.
```

### 83:A5D6

Clear the hit byte for three alternate selectors.

```asm
; Source    M   X   Instruction       Interpretation
83:A5D6   8   8   STZ $30           ; There is no write back to state two. State two enters after this instruction.
```

### 83:A5D8

Follow integer player X and Y before advancing the timer.

```asm
; Source    M   X   Instruction       Interpretation
83:A5D8   8   8   REP #$20
83:A5DA  16   8   LDA $0BAD         ; No gun-offset table or speed is used here.
83:A5DD  16   8   STA $05
83:A5DF  16   8   LDA $0BB0
83:A5E2  16   8   STA $08           ; The fractional bytes at +$04 and +$07 stay untouched.
83:A5E4  16   8   JSL $848EEA       ; The helper preserves M16 and X8 for this caller.
```

### 83:A5E8

Derive a collision row from the new low seven flag bits.

```asm
; Source    M   X   Instruction       Interpretation
83:A5E8  16   8   LDA $0F
83:A5EA  16   8   AND #$007F        ; The word read also spans +$10, discarded by the mask.
83:A5ED  16   8   CLC
83:A5EE  16   8   ADC #$C04E        ; Flags encode byte displacements into four-byte boxes. No second scaling.
83:A5F1  16   8   STA $20           ; Write a pointer even for the terminal marker.
83:A5F3  16   8   SEP #$20
```

### 83:A5F5

Retire immediately on a negative sequence flag.

```asm
; Source    M   X   Instruction       Interpretation
83:A5F5   8   8   LDA $0F
83:A5F7   8   8   BPL $83:A5FD      ; The terminal $98 shares the previous collider displacement but never reaches the next submission.
83:A5F9   8   8   JML $8283A3       ; Release does not wait for an extra state-four visit.
```

### 83:A5FD

Continue to the shared live-weapon services.

```asm
; Source    M   X   Instruction       Interpretation
83:A5FD   8   8   JSL $848FCA       ; Only the nonterminal path calls this service.
83:A601   8   8   JML $8280B4       ; The visibility tail returns to the player weapon bridge.
```

### 84:8EEA

Consume one timer unit with byte arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
84:8EEA  16   8   PHP
84:8EEB  16   8   PHB
84:8EEC  16   8   SEP #$30          ; Preserve caller status and data bank before narrowing.
84:8EEE   8   8   DEC $13           ; An initial one expires immediately. Zero would wrap to $FF.
84:8EF0   8   8   BNE $84:8F4F      ; Nonzero retains the same flags and collision pointer offset.
84:8EF2   8   8   LDA #$AF
84:8EF4   8   8   PHA               ; Select bank $AF for the next entry.
84:8EF5   8   8   PLB
84:8EF6   8   8   REP #$21
84:8EF8  16   8   LDA $14
84:8EFA  16   8   ADC #$0003        ; Advance by three bytes per control entry.
84:8EFD  16   8   LDY $0F
84:8EFF  16   8   BPL $84:8F38      ; The old flags are nonnegative on every advancing muzzle call.
84:8F01  16   8   STA $14
84:8F03  16   8   ADC ($14)         ; A negative old flag would use a relative link, but the muzzle retires before that call.
84:8F05  16   8   BRA $84:8F38
```

### 84:8F07

Resolve the first group and sequence pointer.

```asm
; Source    M   X   Instruction       Interpretation
84:8F07   8   8   PHP
84:8F08   8   8   PHB
84:8F09   8   8   REP #$30
84:8F0B  16  16   STA $000E
84:8F0E  16  16   LDA $16
84:8F10  16  16   AND #$00FF        ; Keep group $54 only.
84:8F13  16  16   STA $000C
84:8F16  16  16   ASL A
84:8F17  16  16   CLC
84:8F18  16  16   ADC $000C         ; Form a three-byte directory offset $FC by tripling the group.
84:8F1B  16  16   TAX
84:8F1C  16  16   LDA $AFA000,X     ; The word and later bank byte at $AF:A0FC select $AF:C93F.
84:8F20  16  16   STA $14
84:8F22  16  16   SEP #$20
84:8F24   8  16   LDA $AFA002,X
84:8F28   8  16   PHA
84:8F29   8  16   PLB               ; Install the bank for the indirect word read.
84:8F2A   8  16   REP #$20
84:8F2C  16  16   LDA $000E
84:8F2F  16  16   AND #$00FF
84:8F32  16  16   ASL A             ; Double the masked sequence ID. Sequence zero selects the first word and clears carry.
84:8F33  16  16   TAY
84:8F34  16  16   LDA ($14),Y
84:8F36  16  16   ADC $14           ; Add the relative value two to the base. The first entry is $AF:C941.
84:8F38  16  16   STA $14
```

### 84:8F3A

Load duration and control flags, then restore the caller.

```asm
; Source    M   X   Instruction       Interpretation
84:8F3A  16  16   SEP #$30
84:8F3C   8   8   LDA ($14)
84:8F3E   8   8   STA $13           ; Store the byte timer from offset zero.
84:8F40   8   8   LDY #$01
84:8F42   8   8   LDA ($14),Y
84:8F44   8   8   STA $0F           ; Offset one supplies the collision offset and terminal bit.
84:8F46   8   8   INY
84:8F47   8   8   LDA ($14),Y
84:8F49   8   8   STA $17
84:8F4B   8   8   LDA #$80
84:8F4D   8   8   TSB $17
84:8F4F   8   8   PLB               ; Also reached with no advance.
84:8F50   8   8   PLP               ; PLP restores the original M and X. The shared tail can run with either word or byte indices before SEP.
```

### 84:8F51

Return to both muzzle call sites.

```asm
; Source    M   X   Instruction       Interpretation
84:8F51   8   8   RTL               ; Shown for sequence initialization. The timing call instead resumes with a word accumulator.
```

### 84:9B43

Gate the receiver and stop at the first eligible overlap.

```asm
; Source    M   X   Instruction       Interpretation
84:9B43   8   8   REP #$10
84:9B45   8  16   LDA $27
84:9B47   8  16   AND #$7F
84:9B49   8  16   STA $27           ; Strip the previous response bit.
84:9B4B   8  16   BEQ $84:9B79
84:9B4D   8  16   LDA $30
84:9B4F   8  16   BNE $84:9B79      ; Reject a blocked receiver.
84:9B51   8  16   LDA $0E
84:9B53   8  16   BEQ $84:9B79      ; Check the remaining prior visibility byte.
84:9B55   8  16   LDX #$1228        ; Search the player pool in ascending order.
84:9B58   8  16   SEP #$20
84:9B5A   8  16   LDA $0000,X
84:9B5D   8  16   BEQ $84:9B6D
84:9B5F   8  16   LDA $0030,X       ; Read the hit byte in the weapon record. Routine eight is not itself a rejection.
84:9B62   8  16   BNE $84:9B6D
84:9B64   8  16   JSL $849C0E       ; The geometry result is in carry.
84:9B68   8  16   BCC $84:9B6D
84:9B6A   8  16   JMP $9E10         ; A jump exits the search immediately.
```

### 84:9B6D

Try the next player weapon.

```asm
; Source    M   X   Instruction       Interpretation
84:9B6D   8  16   REP #$21
84:9B6F  16  16   TXA
84:9B70  16  16   ADC #$0040
84:9B73  16  16   TAX
84:9B74  16  16   CMP #$1428        ; The upper bound is exclusive.
84:9B77  16  16   BCC $84:9B58
84:9B79  16  16   SEP #$30          ; All misses restore narrow registers.
```

### 84:9B7B

No eligible hit.

```asm
; Source    M   X   Instruction       Interpretation
84:9B7B   8   8   LDA #$00          ; A zero result sets Z for Gun Volt.
84:9B7D   8   8   RTL
```

### 84:9C0E

Reject a missing receiver collision pointer.

```asm
; Source    M   X   Instruction       Interpretation
84:9C0E   8  16   PHY
84:9C0F   8  16   LDY $20           ; A word pointer is required at +$20.
84:9C11   8  16   BNE $84:9C16
84:9C13   8  16   PLY
84:9C14   8  16   CLC               ; Clear carry on failure.
84:9C15   8  16   RTL
```

### 84:9C16

Reject a missing weapon collision pointer.

```asm
; Source    M   X   Instruction       Interpretation
84:9C16   8  16   LDY $0020,X       ; For an active muzzle this points at one of the six noninitial boxes.
84:9C19   8  16   BNE $84:9C1E
84:9C1B   8  16   PLY
84:9C1C   8  16   CLC
84:9C1D   8  16   RTL
```

### 84:9C1E

Prepare integer centers and facing bytes.

```asm
; Source    M   X   Instruction       Interpretation
84:9C1E   8  16   REP #$20
84:9C20  16  16   PHX
84:9C21  16  16   LDA $0005,X       ; The position read starts at +$05, ignoring fractions.
84:9C24  16  16   STA $0004
84:9C27  16  16   LDA $0008,X
84:9C2A  16  16   STA $0006
84:9C2D  16  16   LDA $05
84:9C2F  16  16   STA $000C
84:9C32  16  16   LDA $08           ; Save receiver Y in absolute scratch.
84:9C34  16  16   STA $000E
84:9C37  16  16   SEP #$20
84:9C39   8  16   LDA $0011,X
84:9C3C   8  16   STA $0008         ; Save weapon flags at $08.
84:9C3F   8  16   LDA $11
84:9C41   8  16   STA $0009         ; Save receiver flags at $09.
84:9C44   8  16   LDY $0020,X
84:9C47   8  16   LDX $20           ; X now indexes the receiver box and Y indexes the weapon box.
84:9C49   8  16   PHD
84:9C4A   8  16   PEA $0000
84:9C4D   8  16   PLD               ; Switch D to zero until the overlap test returns.
```

### 84:9C4E

Add positive half-extents as bytes.

```asm
; Source    M   X   Instruction       Interpretation
84:9C4E   8  16   LDA $0002,X
84:9C51   8  16   CLC
84:9C52   8  16   ADC $0002,Y       ; Add horizontal extents at offset two.
84:9C55   8  16   STA $00
84:9C57   8  16   STZ $01
84:9C59   8  16   LDA $0003,X
84:9C5C   8  16   CLC
84:9C5D   8  16   ADC $0003,Y       ; Add vertical extents at offset three.
84:9C60   8  16   STA $02
84:9C62   8  16   STZ $03
84:9C64   8  16   REP #$21          ; Clear carry and widen A. Each sum has already been narrowed to a byte.
```

### 84:9C66

Sign-extend offsets, mirror each by its own facing, and compare X.

```asm
; Source    M   X   Instruction       Interpretation
84:9C66  16  16   LDA $0000,Y
84:9C69  16  16   AND #$00FF
84:9C6C  16  16   BIT #$0080
84:9C6F  16  16   BEQ $84:9C74
84:9C71  16  16   ORA #$FF00        ; Sign-extend the eight-bit weapon offset.
84:9C74  16  16   BIT $07           ; Word BIT at $07 takes V from bit six of $08, the weapon flags.
84:9C76  16  16   BVC $84:9C7C
84:9C78  16  16   EOR #$FFFF
84:9C7B  16  16   INC A             ; Negate the offset for the right-facing case.
84:9C7C  16  16   STA $0A
84:9C7E  16  16   STZ $10
84:9C80  16  16   LDA $0000,X
84:9C83  16  16   AND #$00FF
84:9C86  16  16   BIT #$0080
84:9C89  16  16   BEQ $84:9C8E
84:9C8B  16  16   ORA #$FF00
84:9C8E  16  16   BIT $08           ; Word BIT at $08 now samples bit six of $09, the receiver flags.
84:9C90  16  16   BVC $84:9C96
84:9C92  16  16   EOR #$FFFF
84:9C95  16  16   INC A
84:9C96  16  16   ADC $0C           ; Carry is still clear from $9C64.
84:9C98  16  16   SEC
84:9C99  16  16   SBC $04
84:9C9B  16  16   SEC
84:9C9C  16  16   SBC $0A           ; Subtract the mirrored weapon offset from the center difference.
84:9C9E  16  16   BPL $84:9CA6
84:9CA0  16  16   DEC $10           ; Mark the negative sign and form the magnitude.
84:9CA2  16  16   EOR #$FFFF
84:9CA5  16  16   INC A
84:9CA6  16  16   STA $04
84:9CA8  16  16   LDA $00
84:9CAA  16  16   SEC
84:9CAB  16  16   SBC $04           ; Carry set includes equality. Increment and sign restoration leave it unchanged.
84:9CAD  16  16   INC A
84:9CAE  16  16   STA $04
84:9CB0  16  16   BIT $0F
84:9CB2  16  16   BMI $84:9CB8
84:9CB4  16  16   EOR #$FFFF
84:9CB7  16  16   INC A
84:9CB8  16  16   STA $00           ; Store signed inclusive overlap in the first word.
```

### 84:9CBA

Skip Y after an X miss. Otherwise compare the vertical centers.

```asm
; Source    M   X   Instruction       Interpretation
84:9CBA  16  16   BCC $84:9D01      ; Carry clear skips all Y work.
84:9CBC  16  16   LDA $0001,Y       ; Vertical offsets also sign-extend but are never mirrored.
84:9CBF  16  16   AND #$00FF
84:9CC2  16  16   BIT #$0080
84:9CC5  16  16   BEQ $84:9CCA
84:9CC7  16  16   ORA #$FF00
84:9CCA  16  16   STA $0A
84:9CCC  16  16   STZ $10
84:9CCE  16  16   LDA $0001,X
84:9CD1  16  16   AND #$00FF
84:9CD4  16  16   BIT #$0080
84:9CD7  16  16   BEQ $84:9CDC
84:9CD9  16  16   ORA #$FF00
84:9CDC  16  16   CLC
84:9CDD  16  16   ADC $0E
84:9CDF  16  16   SEC
84:9CE0  16  16   SBC $06
84:9CE2  16  16   SEC
84:9CE3  16  16   SBC $0A           ; Subtract the weapon offset last.
84:9CE5  16  16   BPL $84:9CED
84:9CE7  16  16   DEC $10
84:9CE9  16  16   EOR #$FFFF
84:9CEC  16  16   INC A
84:9CED  16  16   STA $06
84:9CEF  16  16   LDA $02
84:9CF1  16  16   SEC
84:9CF2  16  16   SBC $06           ; Equality still counts as contact.
84:9CF4  16  16   INC A
84:9CF5  16  16   STA $06
84:9CF7  16  16   BIT $0F
84:9CF9  16  16   BMI $84:9CFF
84:9CFB  16  16   EOR #$FFFF
84:9CFE  16  16   INC A
84:9CFF  16  16   STA $02           ; The stored sign serves the later contact-point calculation.
```

### 84:9D01

Restore the receiver and index registers without disturbing carry.

```asm
; Source    M   X   Instruction       Interpretation
84:9D01  16  16   SEP #$20
84:9D03   8  16   PLD               ; Restore D before the caller consumes carry.
84:9D04   8  16   PLX
84:9D05   8  16   PLY
84:9D06   8  16   RTL               ; A horizontal miss returns clear. Otherwise carry is the Y result.
```

### 84:9E10

Select a resistance row and add the full weapon ID.

```asm
; Source    M   X   Instruction       Interpretation
84:9E10   8  16   REP #$20
84:9E12  16  16   STX $1F1E         ; Preserve the winning weapon address.
84:9E15  16  16   LDA $000A,X
84:9E18  16  16   AND #$00FF
84:9E1B  16  16   STA $0000         ; Mask to an unsigned one-byte ID and save it as a word.
84:9E1E  16  16   LDA $28
84:9E20  16  16   AND #$00FF
84:9E23  16  16   ASL A             ; Double the receiver selector for a relative word.
84:9E24  16  16   TAY
84:9E25  16  16   LDA $EF37,Y       ; Receiver three reads $00A0 at $86:EF3D.
84:9E28  16  16   CLC
84:9E29  16  16   ADC $0000         ; Adding $1D gives $00BD. Both lookup and subtraction then use $86:EFF4.
84:9E2C  16  16   TAY
84:9E2D  16  16   SEP #$20
```

### 84:9E2F

Read a response byte and separate any special handler.

```asm
; Source    M   X   Instruction       Interpretation
84:9E2F   8  16   STZ $0005
84:9E32   8  16   LDA $0000
84:9E35   8  16   STA $1F1D         ; Publish the winning ID to $1F1D.
84:9E38   8  16   LDA #$01
84:9E3A   8  16   STA $0004
84:9E3D   8  16   LDA #$00
84:9E3F   8  16   XBA
84:9E40   8  16   LDA $EF37,Y       ; Gun Volt reads one for the muzzle and four at $86:EFD9 for primary $02.
84:9E43   8  16   BPL $84:9E53      ; Both use the nonnegative path.
84:9E45   8  16   STX $0000
84:9E48   8  16   AND #$7F
84:9E4A   8  16   TAX
84:9E4B   8  16   JSR ($9EE5,X)     ; Only negative table entries invoke this separate dispatcher.
84:9E4E   8  16   LDX $0000
84:9E51   8  16   BRA $84:9EA4
```

### 84:9E53

Subtract ordinary damage and preserve repeat eligibility for the muzzle.

```asm
; Source    M   X   Instruction       Interpretation
84:9E53   8  16   BNE $84:9E58
84:9E55   8  16   STZ $0004         ; Zero damage clears the response byte.
84:9E58   8  16   LDA $1F1D
84:9E5B   8  16   CMP #$19
84:9E5D   8  16   BEQ $84:9E63
84:9E5F   8  16   CMP #$1A
84:9E61   8  16   BNE $84:9E69      ; The muzzle bypasses the two exceptional selectors.
84:9E63   8  16   LDA #$3C
84:9E65   8  16   JSL $8088A2
84:9E69   8  16   LDA $27
84:9E6B   8  16   AND #$7F
84:9E6D   8  16   SEC
84:9E6E   8  16   SBC $EF37,Y       ; Subtract the value from the same row, excluding the previous response bit.
84:9E71   8  16   BMI $84:9E94
84:9E73   8  16   BEQ $84:9E94
84:9E75   8  16   STA $27           ; This is the HP store. A hook on its opcode still observes the previous value.
84:9E77   8  16   LDA #$11
84:9E79   8  16   JSL $8088A2
84:9E7D   8  16   LDA #$08
84:9E7F   8  16   STA $0001,X       ; A surviving target selects weapon phase eight.
84:9E82   8  16   STZ $0002,X
84:9E85   8  16   STZ $0003,X       ; Clear secondary states.
84:9E88   8  16   LDA $000A,X
84:9E8B   8  16   CMP #$1D
84:9E8D   8  16   BEQ $84:9EA0      ; Only $1D skips the following hit-byte increment.
84:9E8F   8  16   INC $0030,X       ; Other ordinary nonlethal hits increment +$30.
84:9E92   8  16   BRA $84:9EA0
```

### 84:9E94

Handle lethal damage and set the common response bit.

```asm
; Source    M   X   Instruction       Interpretation
84:9E94   8  16   STZ $27           ; Zero HP for a lethal or negative subtraction.
84:9E96   8  16   LDA #$FF
84:9E98   8  16   STA $0004
84:9E9B   8  16   LDA #$06
84:9E9D   8  16   STA $0001,X       ; Write phase six to the weapon on lethal damage.
84:9EA0   8  16   LDA #$80
84:9EA2   8  16   TSB $27           ; Both ordinary paths set bit seven on the receiver.
```

### 84:9EA4

Select the reaction side using the weapon speed first.

```asm
; Source    M   X   Instruction       Interpretation
84:9EA4   8  16   LDA #$00
84:9EA6   8  16   STA $1F1B
84:9EA9   8  16   LDY $001A,X       ; Z selects the integer X fallback. The muzzle does not set this word.
84:9EAC   8  16   BEQ $84:9EB7
84:9EAE   8  16   BPL $84:9EC0      ; A positive speed leaves zero.
84:9EB0   8  16   LDA #$40
84:9EB2   8  16   STA $1F1B         ; Negative selects $40.
84:9EB5   8  16   BRA $84:9EC0
```

### 84:9EB7

Fall back to integer X for a stationary weapon.

```asm
; Source    M   X   Instruction       Interpretation
84:9EB7   8  16   LDY $0005,X
84:9EBA   8  16   CPY $05           ; Equal or greater weapon X selects $40.
84:9EBC   8  16   BCC $84:9EC0      ; A weapon to the left leaves zero.
84:9EBE   8  16   BRA $84:9EB0
```

### 84:9EC0

Publish a contact point in the weapon.

```asm
; Source    M   X   Instruction       Interpretation
84:9EC0   8  16   LDA $0004
84:9EC3   8  16   PHA
84:9EC4   8  16   LDA $0005
84:9EC7   8  16   PHA
84:9EC8   8  16   PHX
84:9EC9   8  16   JSL $84A544       ; Compute coordinates from the overlap scratch.
84:9ECD   8  16   PLX
84:9ECE   8  16   REP #$20
84:9ED0  16  16   LDA $0000
84:9ED3  16  16   STA $0033,X       ; Write integer contact X at +$33.
84:9ED6  16  16   LDA $0002
84:9ED9  16  16   STA $0035,X       ; Contact Y follows at +$35.
84:9EDC  16  16   SEP #$30
```

### 84:9EDE

Return the response code.

```asm
; Source    M   X   Instruction       Interpretation
84:9EDE   8   8   PLA
84:9EDF   8   8   BEQ $84:9EE3      ; A zero extra byte skips the explicit overflow flag set.
84:9EE1   8   8   SEP #$40
84:9EE3   8   8   PLA               ; The primary result is now in A and determines Z.
84:9EE4   8   8   RTL
```

## Sources

- `docs/parity/x1-gunvolt/README.md`
- `docs/parity/x1-gunvolt/gunvolt-frames.csv`
- `docs/parity/x1-gunvolt/gunvolt-weapons.csv`
- `docs/parity/x1-gunvolt/gunvolt-hits.csv`
- `docs/parity/native-code/x1/x1-buster-charge.md`
- `docs/parity/native-code/x1/x1-service-81942b.md`
- `docs/parity/native-code/x1/x1-service-80d2c1.md`
- `XSharpShared/Engine/Players/X1/X1ArmMuzzleControl.cs`
- `XSharpShared/Engine/Players/X1/X1ArmBusterData.g.cs`
- `XSharp/Engine/Entities/Weapons/X1ArmMuzzleWeapon.cs`
- `XSharp/Engine/PlayerX1ArmBuster.cs`
- `XSharp.Tests/X1ArmMuzzleTests.cs`
- `XSharp/Engine/Entities/Enemies/GunVolt/GunVolt.cs`
- `XSharpShared/Engine/Players/X2/X2BusterControl.cs`

## Open questions

- A static recomputation used the five archived trajectories in docs/parity/x1-gunvolt. It matched all 55 integer coordinate pairs, flags, countdowns and collider words. For right-facing offsets the inclusive overlap test selected exactly the six recorded $84:9E10 muzzle contacts. No emulator or build ran in this review.
- In the archived point-blank case the horizontal extent sum minus center separation is 30, 25, 25, 16, 16, 16 and then -1 on step six. Steps seven and eight also miss by one pixel. On step six the primary at $1228 is checked before the muzzle at $1268. On steps seven and eight, later slots $12A8 and $12E8 supply the hits despite the earlier muzzle slot. The geometry already excludes the muzzle in all three cases.
- The $84:9E75 hook precedes the store. The archived post-update HP values are 15 through 10 on steps zero through five, then 6, 2 and 0 from the three wave contacts (variants zero, four, two). All muzzle rows from the four other trajectories retain state two. The earlier summary saying that the muzzle clears its hit byte every update needs qualification for state two.
- X1ArmMuzzleControl.Step and X1ArmMuzzleWeapon.OnSpawn advance the first tick immediately. BaseEngine.FireX1ArmShot also keeps the primary on secondary failure. Managed admission counts weapon objects when original slots are enabled. Native admission tests each two-byte header. A partially cleared header can therefore distinguish the policies.
- The native release and secondary constructor leave several fields untouched. A retained +$1A can select a reaction side despite stationary following. X1ArmMuzzleWeapon.Sync explicitly zeros velocity. Nonzero stale speeds, full queues, the source of state four, mixed restricted sweeps and multiple simultaneous targets are outside the archived cases.
- The ordinary game data bank is inferred from the early $86 load and the matching collision and damage tables. The timing reader temporarily selects $AF and restores DBR. This does not prove bank preservation across every possible caller. No rendering data or driver contents are required.

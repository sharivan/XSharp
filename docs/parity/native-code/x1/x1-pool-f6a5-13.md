# X1 — Charged Fire Wave, propagating source, flame children and receiver column

On X1 USA SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1 this is a dynamic weapon slot without a stage family. XSharp menu slot 4 identifies Fire Wave. In the normal DBR $86 context established at $80:801B, weapon offset 8 and request 4 select ID $13 via 8/2 + 6 + 9. Its one-based pending value $14 indexes $86:BB33, not the damage row. The parent launches, falls and becomes a ground source on support. Its first child is attempted immediately on the first propagation call and every tenth call thereafter, before moving. Parent and children share the ID, but parameter $80 routes children straight to the stationary sequence. Both own separate increments of $0BDD and $0C25. Main states 4, 6 and 8 restore saved selectors after reflection, lethal and surviving hit responses. The Igloo comparison finds a specific native-column discrepancy. The row word at $86:EF59 yields $86:F15D, and $84:9E15 uses the actual weapon ID. Thus $13 selects 4 damage at $86:F170 and $14 selects $80 at $86:F171. Igloo.cs and IglooWeaponPolicyTests instead give native column $14 four damage and omit $13. The named charged fallback gives four. The raw bytes checked in extract_breakable_source.py match the ROM despite its $14 description.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Projectile DP | +$00 | 1 | Activation header. A zero header suppresses phase saving after cleanup. | `81:93E8`, `81:9478`, `83:9E3D`, `83:9F41` |
| Projectile DP | +$01 | 1 | Main 0 setup, 2 active, 4/6/8 restore saved selectors immediately. | `83:9DD4`, `83:9DE6`, `83:9E2C`, `84:9EEE`, `84:9E9D`, `84:9E7F` |
| Projectile DP | +$02 | 1 | Phase 0 airborne parent, 2 child, 4 teardown, 6 ground source. | `83:9DFD`, `83:9E38`, `83:9E59`, `83:9E9C`, `83:9ED7`, `83:9F27`, `83:9F80` |
| Projectile DP | +$03 | 1 | Per-phase setup latch, reset at landing. | `83:9E01`, `83:9E6E`, `83:9E9E`, `83:9EBE`, `83:9EF1` |
| Projectile DP | +$05 | 2 | Integer X from player pose or copied from the moving source before stepping. | `83:9542`, `83:9F58`, `83:9F5A` |
| Projectile DP | +$08 | 2 | Integer Y from player pose or the child spawn location. | `83:954B`, `83:9F5D`, `83:9F5F` |
| Projectile DP | +$0A | 1 | Pool-local weapon ID $13 is also the native damage column. | `80:D449`, `81:952C`, `83:9F49`, `84:9E15` |
| Projectile DP | +$0B | 1 | Player writes zero. Ground source writes $80 to route its children to phase 2. | `81:93EB`, `81:947B`, `83:9DF7`, `83:9F53` |
| Projectile DP | +$0E | 1 | Admission status. A zero byte after the ordinary visibility call requests release. | `80:D447`, `83:9E53` |
| Projectile DP | +$0F | 1 | Child sequence end flag in bit 7 and descriptor index in bits 0 through 3. | `83:9ED1`, `83:9F2C` |
| Projectile DP | +$11 | 1 | Facing in bit 6, tested as overflow with a word BIT at +$10 and copied to children. | `83:9E0C`, `83:9536`, `83:9E77`, `83:9F4C`, `83:9F4E` |
| Projectile DP | +$1A | 2 | Signed 8.8 horizontal velocity retained through ground propagation. | `83:9E7E`, `82:8191` |
| Projectile DP | +$1C | 2 | Upward 8.8 speed. Gravity is applied before position, terminal clamp afterward. | `83:9E80`, `83:9EA9`, `83:9EAD` |
| Projectile DP | +$1E | 2 | Vertical and horizontal acceleration bytes initialized together to $40 and zero. | `83:9E85`, `82:8178`, `82:8186` |
| Projectile DP | +$20 | 2 | Collision descriptor in DBR $86, fixed $BFCA or dynamic $BFB6 + 4*n. | `83:9E14`, `83:9E18`, `83:9F36` |
| Projectile DP | +$29 | 2 | Signed environment offsets. X always zero here. Y is -16 at setup and during propagation, zero after flight integration. | `83:9E1C`, `83:9EB5`, `83:9EFD`, `83:9F65` |
| Projectile DP | +$2B | 1 | Terrain mask. Bit 2 indicates support. Bits 0 and 1 end ground propagation. | `83:9E94`, `83:9F1B` |
| Projectile DP | +$30 | 1 | Nonzero blocks the weapon scan. Bit zero toggles after ordinary admission, skipped in phase 6. | `83:9DEF`, `83:9E36`, `83:9E5F`, `83:9E70`, `83:9EC0`, `83:9EF3`, `84:9B5F`, `84:9E8F` |
| Projectile DP | +$37 | 1 | Predecremented propagation timer, first attempt on call one then every ten calls. | `83:9EF9`, `83:9F02`, `83:9F08` |
| Projectile DP | +$38 | 2 | Saved phase and local marker. Restored after weapon responses. | `83:9DF3`, `83:9DF5`, `83:9DFF`, `83:9E2E`, `83:9E32`, `83:9E43`, `83:9E47` |
| Projectile DP | +$3C | 1 | Even index of the pose displacement pair. | `81:941E`, `81:9496`, `83:9518` |
| Player DP $0BA8 | +$33 | 2 | Weapon offset. Slot 4 at word offset $0008 selects Fire Wave. Selector math uses its low byte. | `81:93B6`, `81:94D4`, `81:951A` |
| Player DP $0BA8 | +$35 | 1 | $0BDD active projectile count. Ordinary admission and child allocation increment it. Every retirement decrements it. | `81:93AB`, `81:93E6`, `81:9476`, `83:9F44`, `83:9EE2` |
| Player DP $0BA8 | +$59 | 1 | Request code 4 triggers the extra energy debit and +9 ID adjustment. | `81:94A5`, `81:94F3` |
| Player DP $0BA8 | +$7D | 1 | $0C25 charged ownership. Each form increments at setup, separate from slot allocation. | `81:93BC`, `81:94AD`, `83:9DE8`, `83:9EE5` |
| Low WRAM | $1F0D | 1 | Pending shot value is one-based. For projectile $13 this is $14. | `81:93B1`, `81:93CC`, `81:945E` |
| Low WRAM | $0C18 | 1 | Additional gate for codes $34 through $3F. | `83:9F79` |
| Data bank $86 | $BFB6 | 20 | Five four-byte descriptor entries precede the fixed parent descriptor at $BFCA. Nibble bounds depend on the selected sequence. | `83:9F33`, `83:9F36` |
| Data bank $86 | $BE39 | 2 | Base of position offset pairs at a byte stride of two. Unsigned X distance and signed Y displacement. | `83:951A`, `83:9526` |
| Igloo DP | +$28 | 1 | Receiver row $11 indexes a relative word at $86:EF59. | `87:E3A9`, `84:9E1E` |
| Bank $86 | $EF59 | 2 | Relative row displacement $0226. Adding it to $EF37 yields $F15D. | `84:9E25` |
| Bank $86 | $F15D | 30 | Row $11. Column $0A is 3, $13 is 4 and $14 is special response $80. | `84:9E40`, `84:9E6E` |
| Bank $86 | $BA9A | 2 | Slot 4 first debit $0010. | `81:94E2` |
| Bank $86 | $BAAC | 2 | Slot 4 additional request-4 debit $02F0. Each subtraction clamps separately. | `81:9504` |
| Low WRAM | $1F13 | 1 | Nonzero selects the restricted weapon pass. | `80:D233` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F6CB` | `40 F7` | `80` | `80:F740` | `80:D44D` | Word for ID $13 at table offset $26. |
| `80:F741` | `D4 9D 83` | encoded | `83:9DD4` | `80:F740` | Long target for ID $13. |
| `83:9DDA` | `E4 9D` | `83` | `83:9DE4` | `83:9DD6` | Main selector offset 0. |
| `83:9DDC` | `38 9E` | `83` | `83:9E38` | `83:9DD6` | Main selector offset 2. |
| `83:9DDE` | `2A 9E` | `83` | `83:9E2A` | `83:9DD6` | Main selector offset 4. |
| `83:9DE0` | `2A 9E` | `83` | `83:9E2A` | `83:9DD6` | Main selector offset 6. |
| `83:9DE2` | `2A 9E` | `83` | `83:9E2A` | `83:9DD6` | Main selector offset 8. |
| `83:9E62` | `6A 9E` | `83` | `83:9E6A` | `83:9E3A` | Phase selector offset 0. |
| `83:9E64` | `BA 9E` | `83` | `83:9EBA` | `83:9E3A` | Phase selector offset 2. |
| `83:9E66` | `E0 9E` | `83` | `83:9EE0` | `83:9E3A` | Phase selector offset 4. |
| `83:9E68` | `ED 9E` | `83` | `83:9EED` | `83:9E3A` | Phase selector offset 6. |
| `83:9E0F` | `18 95 83` | encoded | `83:9518` | `83:9E0E` | Compute player-relative launch. |
| `83:9E1F` | `65 9F` | `83` | `83:9F65` | `83:9E1E` | Initial material check. |
| `83:9E50` | `B4 80 82` | encoded | `82:80B4` | `83:9E4F` | Ordinary visibility. |
| `83:9E91` | `BE 91 84` | encoded | `84:91BE` | `83:9E90` | Flight terrain. |
| `83:9EA1` | `74 81 82` | encoded | `82:8174` | `83:9EA0` | Accelerated XY integration. |
| `83:9EB8` | `65 9F` | `83` | `83:9F65` | `83:9EB7` | Flight environment check. |
| `83:9ECF` | `2A 9F` | `83` | `83:9F2A` | `83:9ECE` | Initial child box. |
| `83:9EDE` | `2A 9F` | `83` | `83:9F2A` | `83:9EDD` | Updated child box. |
| `83:9EE9` | `A3 83 82` | encoded | `82:83A3` | `83:9EE8` | Shared release. |
| `83:9F00` | `65 9F` | `83` | `83:9F65` | `83:9EFF` | Ground environment check. |
| `83:9F0B` | `3B 9F` | `83` | `83:9F3B` | `83:9F0A` | Child construction. |
| `83:9F0E` | `3E 82 82` | encoded | `82:823E` | `83:9F0D` | Ground X integration. |
| `83:9F16` | `6E 80 82` | encoded | `82:806E` | `83:9F15` | Wider propagation bounds. |
| `83:9F3C` | `3E 83 82` | encoded | `82:833E` | `83:9F3B` | Allocate child in weapon pool. |
| `83:9F68` | `A0 90 84` | encoded | `84:90A0` | `83:9F67` | Read environment. |
| `83:9F86` | `D3 82 82` | encoded | `82:82D3` | `83:9F85` | Small slot for rejection effect. |
| `80:D400` | `39 D4` | `80` | `80:D439` | `80:D3FF` | Ordinary snapshot and dispatch. |
| `80:D41F` | `43 D4` | `80` | `80:D443` | `80:D41E` | Selective dispatch. |
| `80:D239` | `10 D4` | `80` | `80:D410` | `80:D238` | Selective sweep. |
| `80:D23E` | `F3 D3` | `80` | `80:D3F3` | `80:D23D` | Ordinary sweep. |
| `81:93C1` | `3E 83 82` | encoded | `82:833E` | `81:93C0` | First allocation. |
| `81:9453` | `3E 83 82` | encoded | `82:833E` | `81:9452` | Alternative allocation. |
| `81:93C7` | `A5 94` | `81` | `81:94A5` | `81:93C6` | Pose-dependent ID selection. |
| `81:9459` | `A5 94` | `81` | `81:94A5` | `81:9458` | Pose-independent ID selection. |
| `80:F431` | `40 F5` | `80` | `80:F540` | `80:D36F` | Small object $31 word at offset $62. |
| `80:F541` | `FE F8 82` | encoded | `82:F8FE` | `80:F540` | Long target for the environment effect. |
| `87:E38D` | `97 E3` | `87` | `87:E397` | `87:E356` | Igloo setup at offset zero. |
| `87:E362` | `43 9B 84` | encoded | `84:9B43` | `87:E361` | Projectile scan from this receiver. |
| `84:9B6B` | `10 9E` | `84` | `84:9E10` | `84:9B6A` | Select response using actual overlapping slot. |
| `84:9EE5` | `E9 9E` | `84` | `84:9EE9` | `84:9E4B` | Response $80 after masking the high bit. |
| `84:9EE7` | `0B 9F` | `84` | `84:9F0B` | `84:9E4B` | Response $82 at offset 2. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D233

Choose a weapon sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:D233   8   8   LDX $1F13
80:D236   8   8   BEQ $80:D23D      ; Zero $1F13 chooses the ordinary sweep. Otherwise dispatch selectively.
80:D238   8   8   JSR $D410
80:D23B   8   8   BRA $80:D240
```

### 80:D23D

Ordinary gameplay call.

```asm
; Source    M   X   Instruction       Interpretation
80:D23D   8   8   JSR $D3F3         ; All occupied weapon slots participate.
```

### 80:D36B

Small pool effect dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D36B   8   8   LDA $0A
80:D36D   8   8   ASL A
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; The environment effect uses the independent small-object directory.
```

### 80:D3F3

Ordinary player weapon sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:D3F3   8   8   REP #$20
80:D3F5  16   8   LDA #$1228        ; Begin at DP $1228.
80:D3F8  16   8   TCD
80:D3F9  16   8   SEP #$30
80:D3FB   8   8   LDA $00
80:D3FD   8   8   BEQ $80:D402
80:D3FF   8   8   JSR $D439         ; Each occupied slot calls the snapshot and dispatch path.
80:D402   8   8   REP #$21
80:D404  16   8   TDC
80:D405  16   8   ADC #$0040        ; Advance $40 bytes until $1428 exclusive. A new child in a later slot can run within the same sweep.
80:D408  16   8   CMP #$1428
80:D40B  16   8   BCC $80:D3F8
80:D40D  16   8   SEP #$30
80:D40F   8   8   RTS
```

### 80:D410

Selective player weapon sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:D410   8   8   REP #$20
80:D412  16   8   LDA #$1228
80:D415  16   8   TCD
80:D416  16   8   SEP #$30
80:D418   8   8   LDA $00
80:D41A   8   8   BEQ $80:D42B
80:D41C   8   8   BPL $80:D423      ; Only headers with bit 7 set call the local handler. Ordinary positive headers skip it.
80:D41E   8   8   JSR $D443
80:D421   8   8   BRA $80:D42B
```

### 80:D423

Selective admission and next slot.

```asm
; Source    M   X   Instruction       Interpretation
80:D423   8   8   LDA $0E
80:D425   8   8   BPL $80:D42B      ; For a positive header refresh admission only if +$0E has bit 7.
80:D427   8   8   JSL $8280B4
80:D42B   8   8   REP #$21
80:D42D  16   8   TDC
80:D42E  16   8   ADC #$0040
80:D431  16   8   CMP #$1428
80:D434  16   8   BCC $80:D415
80:D436  16   8   SEP #$30
80:D438   8   8   RTS
```

### 80:D439

Save prior coordinates and mask admission bit.

```asm
; Source    M   X   Instruction       Interpretation
80:D439   8   8   REP #$20
80:D43B  16   8   LDA $05
80:D43D  16   8   STA $22           ; Ordinary pass copies X and Y. Selective calls enter at $D443 with M8 and skip the copy.
80:D43F  16   8   LDA $08
80:D441  16   8   STA $24
80:D443  16   8   SEP #$20          ; Normalize both incoming accumulator widths.
80:D445   8   8   LDA #$80
80:D447   8   8   TRB $0E           ; Retain the previous low seven status bits.
```

### 80:D449

Dispatch from the current direct page with M8/X8.

```asm
; Source    M   X   Instruction       Interpretation
80:D449   8   8   LDA $0A           ; Double the local ID in a byte and transfer to X.
80:D44B   8   8   ASL A
80:D44C   8   8   TAX
80:D44D   8   8   JMP ($F6A5,X)     ; The indexed word address resolves in program bank $80.
```

### 80:F540

Bridge for the small effect.

```asm
; Source    M   X   Instruction       Interpretation
80:F540   8   8   JSL $82F8FE       ; Call ID $31, then return to its sweep.
80:F544   8   8   RTS
```

### 80:F740

Enter the selected controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F740   8   8   JSL $839DD4       ; JSL uses a 24-bit address. RTL returns to the bridge RTS.
80:F744   8   8   RTS
```

### 81:93A8

Player firing admission with a pose offset.

```asm
; Source    M   X   Instruction       Interpretation
81:93A8   8   8   STA $0000         ; A supplies a pose base, not a projectile ID.
81:93AB   8   8   LDA $35
81:93AD   8   8   CMP $67
81:93AF   8   8   BCS $81:9426      ; Stop at the live projectile limit. Require $1F0D clear.
81:93B1   8   8   LDA $1F0D
81:93B4   8   8   BNE $81:9426
81:93B6   8   8   LDA $33
81:93B8   8   8   CMP #$08
81:93BA   8   8   BNE $81:93C0
81:93BC   8   8   LDA $7D
81:93BE   8   8   BNE $81:9426      ; Weapon offset $08 also requires no charged owner.
81:93C0   8   8   JSL $82833E       ; Allocator returns X16 even when full.
```

### 81:93C4

Choose an ID and commit the player slot.

```asm
; Source    M   X   Instruction       Interpretation
81:93C4   8  16   BNE $81:9426      ; No object on pool exhaustion.
81:93C6   8  16   JSR $94A5
81:93C9   8  16   BEQ $81:9426      ; Check the returned zero flag before incrementing A.
81:93CB   8  16   INC A
81:93CC   8  16   STA $1F0D         ; Store ID plus one at $1F0D. The object ID itself is unchanged.
81:93CF   8  16   JSR $9FFA
81:93D2   8  16   BIT $87
81:93D4   8  16   BVC $81:93E0
81:93D6   8  16   LDA #$40
81:93D8   8  16   TRB $87
81:93DA   8  16   LDA #$17
81:93DC   8  16   JSL $8088CD
81:93E0   8  16   STZ $59
81:93E2   8  16   LDA $3D
81:93E4   8  16   BNE $81:9426      ; An additional player gate can still prevent activation.
81:93E6   8  16   INC $35           ; Count one projectile, activate and set +$0B to zero.
81:93E8   8  16   INC $0000,X
81:93EB   8  16   STZ $000B,X
81:93EE   8  16   JSR $9D3D
81:93F1   8  16   LDA $1F0D
81:93F4   8  16   AND #$FF
81:93F6   8  16   TAY
81:93F7   8  16   LDA $BB1F,Y       ; This secondary check indexes with ID plus one.
81:93FA   8  16   BEQ $81:9426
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
81:941E   8  16   STA $003C,X       ; The pose-dependent path stores twice the base plus the low pose nibble, with the addition before doubling.
81:9421   8  16   LDA $0001
81:9424   8  16   STA $13
```

### 81:9426

Exit the pose-dependent firing path.

```asm
; Source    M   X   Instruction       Interpretation
81:9426   8   8   SEP #$10          ; Both X8 early rejection and X16 selection paths restore byte indices and clear the request.
81:9428   8   8   STZ $59
81:942A   8   8   RTS
```

### 81:942B

Alternate pose-independent firing entry.

```asm
; Source    M   X   Instruction       Interpretation
81:942B   8   8   STA $0000
81:942E   8   8   LDA $809E75
81:9432   8   8   CMP $81853A
81:9436   8   8   BEQ $81:943D
81:9438   8   8   LDA #$80
81:943A   8   8   TSB $1F9E
81:943D   8   8   LDA $35           ; Same count, pending-shot and weapon $08 ownership gates.
81:943F   8   8   CMP $67
81:9441   8   8   BCS $81:94A0
81:9443   8   8   LDA $1F0D
81:9446   8   8   BNE $81:94A0
81:9448   8   8   LDA $33
81:944A   8   8   CMP #$08
81:944C   8   8   BNE $81:9452
81:944E   8   8   LDA $7D
81:9450   8   8   BNE $81:94A0
81:9452   8   8   JSL $82833E       ; Allocate from the same player weapon pool.
```

### 81:9456

Commit the alternative player slot.

```asm
; Source    M   X   Instruction       Interpretation
81:9456   8  16   BNE $81:94A0
81:9458   8  16   JSR $94A5         ; Reuse the ID and energy selector.
81:945B   8  16   BEQ $81:94A0
81:945D   8  16   INC A
81:945E   8  16   STA $1F0D         ; Keep one-based pending ID separate from the slot ID.
81:9461   8  16   JSR $9FFA
81:9464   8  16   BIT $87
81:9466   8  16   BVC $81:9472
81:9468   8  16   LDA #$40
81:946A   8  16   TRB $87
81:946C   8  16   LDA #$17
81:946E   8  16   JSL $8088CD
81:9472   8  16   LDA $3D
81:9474   8  16   BNE $81:94A0
81:9476   8  16   INC $35           ; Increment the player count before activation with parameter zero.
81:9478   8  16   INC $0000,X
81:947B   8  16   STZ $000B,X
81:947E   8  16   JSR $9D3D
81:9481   8  16   LDA $1F0D
81:9484   8  16   AND #$FF
81:9486   8  16   TAY
81:9487   8  16   LDA $BB1F,Y
81:948A   8  16   BEQ $81:94A0
81:948C   8  16   LDA #$10
81:948E   8  16   STA $50
81:9490   8  16   STZ $6F
81:9492   8  16   LDA $0000
81:9495   8  16   ASL A
81:9496   8  16   STA $003C,X       ; This path doubles the base directly.
81:9499   8  16   LDA $0000
81:949C   8  16   JSL $848F07
```

### 81:94A0

Exit the alternative entry.

```asm
; Source    M   X   Instruction       Interpretation
81:94A0   8   8   SEP #$10          ; Normalize X8 and X16 return paths and clear the request.
81:94A2   8   8   STZ $59
81:94A4   8   8   RTS
```

### 81:94A5

Check charged ownership.

```asm
; Source    M   X   Instruction       Interpretation
81:94A5   8  16   LDA $59
81:94A7   8  16   BEQ $81:94B4
81:94A9   8  16   CMP #$01
81:94AB   8  16   BEQ $81:94B4      ; Request 0 or 1 bypasses this check. Higher requests require +$7D zero.
81:94AD   8  16   LDA $7D
81:94AF   8  16   BEQ $81:94B4
81:94B1   8  16   LDA #$00
81:94B3   8  16   RTS
```

### 81:94B4

Map weapon and request to projectile ID.

```asm
; Source    M   X   Instruction       Interpretation
81:94B4   8  16   TXY               ; Y retains the free slot address.
81:94B5   8  16   LDA $59
81:94B7   8  16   LSR A
81:94B8   8  16   TAX
81:94B9   8  16   LDA $BA76,X
81:94BC   8  16   STA $000A,Y       ; Initial request-derived ID may be replaced for a special weapon.
81:94BF   8  16   BNE $81:94CE
81:94C1   8  16   LDA $55
81:94C3   8  16   BEQ $81:94CE
81:94C5   8  16   LDA $63
81:94C7   8  16   BNE $81:94CE
81:94C9   8  16   LDA #$06
81:94CB   8  16   STA $000A,Y
81:94CE   8  16   LDA $33
81:94D0   8  16   BEQ $81:952F
81:94D2   8  16   REP #$20
81:94D4  16  16   LDX $33           ; Use the weapon offset word in X.
81:94D6  16  16   LDA $1F85,X
81:94D9  16  16   BIT #$3F00
81:94DC  16  16   BEQ $81:9533      ; Zero masked high energy bits branch to the return with Z set.
81:94DE  16  16   AND #$3FFF
81:94E1  16  16   SEC
81:94E2  16  16   SBC $BA92,X       ; Deduct first cost, clamping negative to zero.
81:94E5  16  16   BPL $81:94EA
81:94E7  16  16   LDA #$0000
81:94EA  16  16   ORA #$C000
81:94ED  16  16   STA $1F85,X
81:94F0  16  16   STZ $0004
81:94F3  16  16   LDA $59
81:94F5  16  16   AND #$00FF
81:94F8  16  16   CMP #$0004
81:94FB  16  16   BNE $81:9518      ; Only request 4 applies the second debit and +9 adjustment.
81:94FD  16  16   LDA $1F85,X
81:9500  16  16   AND #$3FFF
81:9503  16  16   SEC
81:9504  16  16   SBC $BAA4,X
81:9507  16  16   BPL $81:950C
81:9509  16  16   LDA #$0000
81:950C  16  16   ORA #$C000
81:950F  16  16   STA $1F85,X       ; Write the second clamped energy with high status bits set.
81:9512  16  16   LDA #$0009
81:9515  16  16   STA $0004
81:9518  16  16   SEP #$20
81:951A   8  16   LDA $33
81:951C   8  16   CMP #$02
81:951E   8  16   BNE $81:9524
81:9520   8  16   TYX
81:9521   8  16   STZ $000B,X
81:9524   8  16   LSR A
81:9525   8  16   CLC
81:9526   8  16   ADC #$06          ; Weapon offset 8 gives 4 + 6 = $0A.
81:9528   8  16   CLC
81:9529   8  16   ADC $0004         ; Adding 9 for request 4 yields $13.
81:952C   8  16   STA $000A,Y       ; Store zero-based ID in the actual slot. TYX then restores its address and updates Z.
81:952F   8  16   LDA $000A,Y
81:9532   8  16   TYX
```

### 81:9533

Return the selection result.

```asm
; Source    M   X   Instruction       Interpretation
81:9533   8  16   SEP #$20          ; Insufficient energy enters with A16 and Z set. Success enters with A8. SEP affects neither Z nor X.
81:9535   8  16   RTS
```

### 82:806E

Wide propagation bounds.

```asm
; Source    M   X   Instruction       Interpretation
82:806E   8   8   REP #$20
82:8070  16   8   SEC
82:8071  16   8   LDA $05
82:8073  16   8   SBC $1E4D
82:8076  16   8   CLC
82:8077  16   8   ADC #$0040
82:807A  16   8   CMP #$0180
82:807D  16   8   BCS $82:808C      ; Carry set rejects integer X relative to camera outside [-64,320).
82:807F  16   8   SEC
82:8080  16   8   LDA $08
82:8082  16   8   SBC $1E50
82:8085  16   8   CLC
82:8086  16   8   ADC #$0040
82:8089  16   8   CMP #$0160        ; Otherwise return carry set for relative Y outside [-64,288). SEP preserves carry.
82:808C  16   8   SEP #$20
82:808E   8   8   RTL
```

### 82:8174

Airborne acceleration before shared position step.

```asm
; Source    M   X   Instruction       Interpretation
82:8174   8   8   PHP
82:8175   8   8   REP #$20
82:8177  16   8   SEC
82:8178  16   8   LDA $1E
82:817A  16   8   AND #$00FF
82:817D  16   8   SBC $1C
82:817F  16   8   EOR #$FFFF
82:8182  16   8   INC A
82:8183  16   8   STA $1C           ; Negate acceleration minus vertical speed.
82:8185  16   8   SEC
82:8186  16   8   LDA $1F
82:8188  16   8   AND #$00FF
82:818B  16   8   SBC $1A
82:818D  16   8   EOR #$FFFF
82:8190  16   8   INC A
82:8191  16   8   STA $1A           ; Apply the corresponding horizontal byte. This projectile sets it to zero.
82:8193  16   8   BRA $82:820B      ; The shared $820B step adds X speed and subtracts Y speed with the saved status restored at exit.
```

### 82:833B

Shared allocation success.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Return M8/X16, Z=1, with the direct-page address in X.
82:833D   8  16   RTL
```

### 82:833E

Find a free weapon slot.

```asm
; Source    M   X   Instruction       Interpretation
82:833E   8   8   REP #$30
82:8340  16  16   LDX #$1228
82:8343  16  16   LDA $0000,X       ; Test the 16-bit header of each of eight slots.
82:8346  16  16   BEQ $82:833B
82:8348  16  16   TXA
82:8349  16  16   CLC
82:834A  16  16   ADC #$0040
82:834D  16  16   TAX
82:834E  16  16   CPX #$1428        ; Stride $40 to exclusive $1428. On exhaustion return A=1 and Z clear.
82:8351  16  16   BCC $82:8343
82:8353  16  16   SEP #$20
82:8355   8  16   LDA #$01
82:8357   8  16   RTL
```

### 82:83A3

Release the weapon slot.

```asm
; Source    M   X   Instruction       Interpretation
82:83A3   8   8   REP #$20
82:83A5  16   8   STZ $00           ; Clear only words +$00,+$02,+$0E and +$2C.
82:83A7  16   8   STZ $02
82:83A9  16   8   STZ $0E
82:83AB  16   8   STZ $2C
82:83AD  16   8   SEP #$20
82:83AF   8   8   RTL
```

### 82:F8FE

Initialize the small effect.

```asm
; Source    M   X   Instruction       Interpretation
82:F8FE   8   8   LDA $01
82:F900   8   8   BNE $82:F92E      ; After the first call branch to status handling.
82:F902   8   8   INC $01
82:F904   8   8   STZ $18
82:F906   8   8   LDA $11
82:F908   8   8   AND #$70
82:F90A   8   8   ORA #$04
82:F90C   8   8   STA $11
82:F90E   8   8   STZ $12
82:F910   8   8   REP #$20
82:F912  16   8   STZ $1A           ; Zero both speeds.
82:F914  16   8   STZ $1C
82:F916  16   8   LDA #$0010
82:F919  16   8   LDX $0B
82:F91B  16   8   BEQ $82:F920      ; Parameter zero keeps acceleration $0010.
82:F91D  16   8   LDA #$0008
82:F920  16   8   STA $1E
82:F922  16   8   SEP #$20
82:F924   8   8   LDA #$17
82:F926   8   8   STA $16
82:F928   8   8   LDA $0B
82:F92A   8   8   JML $848F07       ; Start the sequence selected by the parameter.
```

### 82:F92E

Retire the small effect.

```asm
; Source    M   X   Instruction       Interpretation
82:F92E   8   8   LDA $0F
82:F930   8   8   BPL $82:F936      ; Negative prior status takes the release tail.
82:F932   8   8   JML $828398
```

### 82:F936

Update the effect.

```asm
; Source    M   X   Instruction       Interpretation
82:F936   8   8   JSL $848EEA
82:F93A   8   8   JSL $8281B2       ; Tick first, then apply movement and refresh admission.
82:F93E   8   8   JML $8280B4
```

### 83:9518

Player pose to launch position.

```asm
; Source    M   X   Instruction       Interpretation
83:9518   8   8   LDX $3C           ; Use the supplied even pose offset as an index into pairs in bank $86.
83:951A   8   8   LDA $BE39,X
83:951D   8   8   STA $0000
83:9520   8   8   STZ $0001
83:9523   8   8   STZ $0003
83:9526   8   8   LDA $BE3A,X       ; Sign-extend vertical displacement. X magnitude is unsigned.
83:9529   8   8   STA $0002
83:952C   8   8   BPL $83:9531
83:952E   8   8   DEC $0003
83:9531   8   8   REP #$20
83:9533  16   8   LDA $0000
83:9536  16   8   BIT $10
83:9538  16   8   BVS $83:953E      ; Test bit 6 of the high byte +$11. Clear negates X.
83:953A  16   8   EOR #$FFFF
83:953D  16   8   INC A
83:953E  16   8   CLC
83:953F  16   8   ADC $0BAD         ; Add to player integer X and Y. The slot fractions are not overwritten.
83:9542  16   8   STA $05
83:9544  16   8   LDA $0BB0
83:9547  16   8   CLC
83:9548  16   8   ADC $0002
83:954B  16   8   STA $08
83:954D  16   8   SEP #$20
83:954F   8   8   RTL
```

### 83:9DD4

Call a main state, then return through the bridge.

```asm
; Source    M   X   Instruction       Interpretation
83:9DD4   8   8   LDX $01
83:9DD6   8   8   JSR ($9DDA,X)     ; Use the even byte offset directly. The last three words alias one recovery path.
83:9DD9   8   8   RTL
```

### 83:9DE4

Initialize both forms.

```asm
; Source    M   X   Instruction       Interpretation
83:9DE4   8   8   LDA #$02
83:9DE6   8   8   STA $01
83:9DE8   8   8   INC $0C25         ; Count this instance on its first dispatch.
83:9DEB   8   8   LDA #$08
83:9DED   8   8   STA $18
83:9DEF   8   8   STA $30           ; Set the collision gate to 8 before clearing both saved selectors.
83:9DF1   8   8   STZ $12
83:9DF3   8   8   STZ $38
83:9DF5   8   8   STZ $39
83:9DF7   8   8   LDA $0B
83:9DF9   8   8   BPL $83:9E05      ; A nonnegative parameter takes the launch path. Negative selects phase 2 and keeps the supplied position.
83:9DFB   8   8   LDA #$02
83:9DFD   8   8   STA $02
83:9DFF   8   8   STA $38           ; Store child phase 2 as the recovery phase too.
83:9E01   8   8   STZ $03
83:9E03   8   8   BRA $83:9E1A
```

### 83:9E05

Launch setup and common admission.

```asm
; Source    M   X   Instruction       Interpretation
83:9E05   8   8   LDA $0BB9
83:9E08   8   8   AND #$70
83:9E0A   8   8   ORA #$06
83:9E0C   8   8   STA $11           ; Use player attribute bits 4 to 6 and force low bits $06.
83:9E0E   8   8   JSL $839518       ; Compute the launch point from the stored player pose offset.
83:9E12   8   8   LDA #$CA
83:9E14   8   8   STA $20           ; Install near descriptor $BFCA for the moving parent.
83:9E16   8   8   LDA #$BF
83:9E18   8   8   STA $21
83:9E1A   8   8   LDA #$F0
83:9E1C   8   8   STA $2A           ; Both forms sample 16 pixels above their initial position.
83:9E1E   8   8   JSR $9F65         ; This check can set phase 4 before any motion or child setup.
83:9E21   8   8   LDA #$8C
83:9E23   8   8   STA $16           ; Use group $8C and mark +$17 with bit 7.
83:9E25   8   8   LDA #$80
83:9E27   8   8   STA $17
```

### 83:9E29

Return from setup or active processing.

```asm
; Source    M   X   Instruction       Interpretation
83:9E29   8   8   RTS               ; Shared RTS for initialization, empty slot and ground propagation.
```

### 83:9E2A

Restore interrupted phase.

```asm
; Source    M   X   Instruction       Interpretation
83:9E2A   8   8   LDA #$02
83:9E2C   8   8   STA $01           ; All three main aliases reset main to 2.
83:9E2E   8   8   LDA $38
83:9E30   8   8   STA $02           ; Reload phase and local marker from +$38/+39.
83:9E32   8   8   LDA $39
83:9E34   8   8   STA $03
83:9E36   8   8   STZ $30           ; Clear collision gate and immediately resume the phase.
```

### 83:9E38

Phase call and post-processing.

```asm
; Source    M   X   Instruction       Interpretation
83:9E38   8   8   LDX $02
83:9E3A   8   8   JSR ($9E62,X)     ; Use +$02 as an even byte offset.
83:9E3D   8   8   LDA $00
83:9E3F   8   8   BEQ $83:9E29      ; After release do not restore fields in the free slot.
83:9E41   8   8   LDA $02
83:9E43   8   8   STA $38           ; Save phase and marker before the visibility check.
83:9E45   8   8   LDA $03
83:9E47   8   8   STA $39
83:9E49   8   8   LDA $02
83:9E4B   8   8   CMP #$06
83:9E4D   8   8   BEQ $83:9E29      ; Propagation phase 6 skips ordinary admission and the gate toggle.
83:9E4F   8   8   JSL $8280B4
83:9E53   8   8   LDA $0E
83:9E55   8   8   BNE $83:9E5B      ; Zero visibility schedules phase 4 without changing the just-saved phase.
83:9E57   8   8   LDA #$04
83:9E59   8   8   STA $02
83:9E5B   8   8   LDA $30
83:9E5D   8   8   EOR #$01          ; Toggle bit 0 even after ordinary range rejection.
83:9E5F   8   8   STA $30
83:9E61   8   8   RTS
```

### 83:9E6A

Start the airborne parent.

```asm
; Source    M   X   Instruction       Interpretation
83:9E6A   8   8   LDX $03
83:9E6C   8   8   BNE $83:9E90      ; Skip setup after the first phase call.
83:9E6E   8   8   INC $03
83:9E70   8   8   STZ $30
83:9E72   8   8   REP #$20
83:9E74  16   8   LDA #$0180
83:9E77  16   8   BIT $10           ; With A16 the overflow flag comes from bit 6 of +$11.
83:9E79  16   8   BVS $83:9E7E
83:9E7B  16   8   LDA #$FE80
83:9E7E  16   8   STA $1A           ; Store signed horizontal velocity +$0180 or -$0180.
83:9E80  16   8   STZ $1C
83:9E82  16   8   LDA #$0040
83:9E85  16   8   STA $1E           ; The word sets vertical acceleration to $40 and horizontal acceleration to zero.
83:9E87  16   8   SEP #$20
83:9E89   8   8   LDA #$01
83:9E8B   8   8   JSL $848F07       ; Start sequence 1. No position update on this call.
83:9E8F   8   8   RTS
```

### 83:9E90

Airborne update.

```asm
; Source    M   X   Instruction       Interpretation
83:9E90   8   8   JSL $8491BE       ; Probe terrain before advancing motion.
83:9E94   8   8   LDA $2B
83:9E96   8   8   BIT #$04
83:9E98   8   8   BEQ $83:9EA0
83:9E9A   8   8   LDA #$06
83:9E9C   8   8   STA $02           ; Floor bit 2 selects phase 6 for the next call, unless the later environment check overrides it.
83:9E9E   8   8   STZ $03
83:9EA0   8   8   JSL $828174       ; Subtract acceleration and integrate both axes even on floor detection.
83:9EA4   8   8   REP #$20
83:9EA6  16   8   LDA #$FE00
83:9EA9  16   8   CMP $1C
83:9EAB  16   8   BMI $83:9EAF      ; Test the sign of $FE00 minus upward speed. In the normal fall range this caps speed at -2 pixels after movement.
83:9EAD  16   8   STA $1C
83:9EAF  16   8   SEP #$20
83:9EB1   8   8   JSL $848EEA
83:9EB5   8   8   STZ $2A           ; Read the environment at the current position after the tick.
83:9EB7   8   8   JMP $9F65
```

### 83:9EBA

Start a stationary child.

```asm
; Source    M   X   Instruction       Interpretation
83:9EBA   8   8   LDX $03
83:9EBC   8   8   BNE $83:9ED1
83:9EBE   8   8   INC $03           ; Initialize once and clear the collision gate.
83:9EC0   8   8   STZ $30
83:9EC2   8   8   LDA #$61
83:9EC4   8   8   JSL $8088A2       ; Request feedback on the first active call.
83:9EC8   8   8   LDA #$00
83:9ECA   8   8   JSL $848F07       ; Start sequence zero and derive the collision descriptor immediately.
83:9ECE   8   8   JMP $9F2A
```

### 83:9ED1

Child lifetime.

```asm
; Source    M   X   Instruction       Interpretation
83:9ED1   8   8   LDA $0F
83:9ED3   8   8   BPL $83:9ED9      ; A negative incoming sequence status schedules phase 4.
83:9ED5   8   8   LDA #$04
83:9ED7   8   8   STA $02
83:9ED9   8   8   JSL $848EEA       ; Advance even on terminal status. Recompute the descriptor from the resulting flags.
83:9EDD   8   8   JMP $9F2A
```

### 83:9EE0

Retire either form.

```asm
; Source    M   X   Instruction       Interpretation
83:9EE0   8   8   INC $30
83:9EE2   8   8   DEC $0BDD         ; Decrement both counters once and release the slot.
83:9EE5   8   8   DEC $0C25
83:9EE8   8   8   JSL $8283A3       ; Shared release leaves coordinates, velocities and +$30 intact.
83:9EEC   8   8   RTS
```

### 83:9EED

Propagate along the floor.

```asm
; Source    M   X   Instruction       Interpretation
83:9EED   8   8   LDX $03
83:9EEF   8   8   BNE $83:9EFB
83:9EF1   8   8   INC $03
83:9EF3   8   8   INC $30           ; Raise the collision gate and clear +$2F once.
83:9EF5   8   8   STZ $2F
83:9EF7   8   8   LDA #$01
83:9EF9   8   8   STA $37           ; Seed timer 1 for an immediate child attempt.
83:9EFB   8   8   LDA #$F0
83:9EFD   8   8   STA $2A
83:9EFF   8   8   JSR $9F65         ; A forbidden environment schedules cleanup, but does not bypass this update.
83:9F02   8   8   DEC $37           ; Predecrement. On zero reload 10 before attempting allocation.
83:9F04   8   8   BNE $83:9F0D
83:9F06   8   8   LDA #$0A
83:9F08   8   8   STA $37
83:9F0A   8   8   JSR $9F3B         ; Use the current integer position before movement. Failure still consumes the interval.
83:9F0D   8   8   JSL $82823E       ; Move only along X, then resolve terrain.
83:9F11   8   8   JSL $8491BE
83:9F15   8   8   JSL $82806E
83:9F19   8   8   BCS $83:9F25      ; Carry set from the wide camera bounds requests cleanup.
83:9F1B   8   8   LDA $2B
83:9F1D   8   8   BIT #$04
83:9F1F   8   8   BEQ $83:9F25
83:9F21   8   8   BIT #$03
83:9F23   8   8   BEQ $83:9F29      ; Continue only with floor present and both side bits clear. No branch here restores a phase already changed by the environment test.
83:9F25   8   8   LDA #$04
83:9F27   8   8   STA $02
83:9F29   8   8   RTS
```

### 83:9F2A

Compute a child descriptor address.

```asm
; Source    M   X   Instruction       Interpretation
83:9F2A   8   8   REP #$21
83:9F2C  16   8   LDA $0F
83:9F2E  16   8   AND #$000F        ; Low nibble of the sequence status, multiplied by four without a range check.
83:9F31  16   8   ASL A
83:9F32  16   8   ASL A
83:9F33  16   8   ADC #$BFB6
83:9F36  16   8   STA $20           ; Store $BFB6 + 4*n in +$20/21.
83:9F38  16   8   SEP #$20
83:9F3A   8   8   RTS
```

### 83:9F3B

Request a projectile slot for a child.

```asm
; Source    M   X   Instruction       Interpretation
83:9F3B   8   8   JSL $82833E       ; Return M8/X16 with Z set on a free slot.
```

### 83:9F3F

Spawn another $13 with the negative parameter.

```asm
; Source    M   X   Instruction       Interpretation
83:9F3F   8  16   BNE $83:9F62      ; On failure skip all child writes and the active count increment.
83:9F41   8  16   INC $0000,X
83:9F44   8  16   INC $0BDD         ; Increment the projectile count before the child first runs.
83:9F47   8  16   LDA #$13
83:9F49   8  16   STA $000A,X       ; Install the same ID in this same pool.
83:9F4C   8  16   LDA $11
83:9F4E   8  16   STA $0011,X
83:9F51   8  16   LDA #$80
83:9F53   8  16   STA $000B,X       ; Parameter $80 selects the non-propagating phase.
83:9F56   8  16   REP #$21
83:9F58  16  16   LDA $05
83:9F5A  16  16   STA $0005,X       ; Copy integer X,Y only. There is no persistent owner pointer in this constructor.
83:9F5D  16  16   LDA $08
83:9F5F  16  16   STA $0008,X
```

### 83:9F62

Restore caller widths.

```asm
; Source    M   X   Instruction       Interpretation
83:9F62   8  16   SEP #$30          ; Both M8 failure and M16 success normalize here.
83:9F64   8   8   RTS
```

### 83:9F65

Sample a six-bit environment code.

```asm
; Source    M   X   Instruction       Interpretation
83:9F65   8   8   STZ $29           ; Clear X offset. The caller supplies the Y offset.
83:9F67   8   8   JSL $8490A0
83:9F6B   8   8   AND #$3F
83:9F6D   8   8   CMP #$0E
83:9F6F   8   8   BEQ $83:9F7E      ; Codes $0E and $0D always reject.
83:9F71   8   8   CMP #$0D
83:9F73   8   8   BEQ $83:9F7E
83:9F75   8   8   CMP #$34
83:9F77   8   8   BCC $83:9F84      ; Below $34 all other codes pass. At or above $34 reject only with nonzero $0C18.
83:9F79   8   8   LDA $0C18
83:9F7C   8   8   BEQ $83:9F84
83:9F7E   8   8   LDA #$04
83:9F80   8   8   STA $02           ; Write phase 4 and try the small effect.
83:9F82   8   8   BRA $83:9F85
```

### 83:9F84

Allowed environment.

```asm
; Source    M   X   Instruction       Interpretation
83:9F84   8   8   RTS               ; Leave the phase unchanged.
```

### 83:9F85

Attempt an environment effect.

```asm
; Source    M   X   Instruction       Interpretation
83:9F85   8   8   JSL $8282D3       ; Small pool allocation returns X16.
```

### 83:9F89

Create the rejection effect.

```asm
; Source    M   X   Instruction       Interpretation
83:9F89   8  16   BNE $83:9FA7      ; Failure skips all writes. The requested phase 4 remains.
83:9F8B   8  16   INC $0000,X
83:9F8E   8  16   LDA #$31
83:9F90   8  16   STA $000A,X       ; Small pool ID $31, parameter zero, copied attributes and integer position.
83:9F93   8  16   STZ $000B,X
83:9F96   8  16   LDA $11
83:9F98   8  16   STA $0011,X
83:9F9B   8  16   REP #$21
83:9F9D  16  16   LDA $05
83:9F9F  16  16   STA $0005,X
83:9FA2  16  16   LDA $08
83:9FA4  16  16   STA $0008,X
```

### 83:9FA7

Return to the environment caller.

```asm
; Source    M   X   Instruction       Interpretation
83:9FA7   8  16   SEP #$30          ; Both M8 failure and M16 success restore byte widths.
83:9FA9   8   8   RTS
```

### 84:9B43

Find the first eligible weapon overlap.

```asm
; Source    M   X   Instruction       Interpretation
84:9B43   8   8   REP #$10
84:9B45   8  16   LDA $27
84:9B47   8  16   AND #$7F
84:9B49   8  16   STA $27
84:9B4B   8  16   BEQ $84:9B79
84:9B4D   8  16   LDA $30           ; Require receiver collision enabled and a prior admission byte.
84:9B4F   8  16   BNE $84:9B79
84:9B51   8  16   LDA $0E
84:9B53   8  16   BEQ $84:9B79
84:9B55   8  16   LDX #$1228        ; Search the same eight projectile slots.
84:9B58   8  16   SEP #$20
84:9B5A   8  16   LDA $0000,X
84:9B5D   8  16   BEQ $84:9B6D
84:9B5F   8  16   LDA $0030,X       ; An active projectile with nonzero +$30 cannot be selected.
84:9B62   8  16   BNE $84:9B6D
84:9B64   8  16   JSL $849C0E
84:9B68   8  16   BCC $84:9B6D
84:9B6A   8  16   JMP $9E10         ; Tail to column selection with X identifying the overlapping weapon.
```

### 84:9B6D

Advance on ineligible or missed slots.

```asm
; Source    M   X   Instruction       Interpretation
84:9B6D   8  16   REP #$21
84:9B6F  16  16   TXA
84:9B70  16  16   ADC #$0040        ; Next $40-byte slot, stopping at $1428.
84:9B73  16  16   TAX
84:9B74  16  16   CMP #$1428
84:9B77  16  16   BCC $84:9B58
```

### 84:9B79

No overlap.

```asm
; Source    M   X   Instruction       Interpretation
84:9B79   8  16   SEP #$30          ; Both accumulator widths converge at SEP. Return zero.
84:9B7B   8   8   LDA #$00
84:9B7D   8   8   RTL
```

### 84:9E10

Resolve an enemy weapon response from the actual slot ID.

```asm
; Source    M   X   Instruction       Interpretation
84:9E10   8  16   REP #$20
84:9E12  16  16   STX $1F1E
84:9E15  16  16   LDA $000A,X       ; Read the overlapping weapon ID directly. This is $13 for both forms, not the one-based $1F0D value.
84:9E18  16  16   AND #$00FF
84:9E1B  16  16   STA $0000
84:9E1E  16  16   LDA $28
84:9E20  16  16   AND #$00FF
84:9E23  16  16   ASL A
84:9E24  16  16   TAY
84:9E25  16  16   LDA $EF37,Y       ; Row $11 uses the word $0226 at $86:EF59 relative to $EF37.
84:9E28  16  16   CLC
84:9E29  16  16   ADC $0000         ; Add the zero-based weapon column without incrementing it.
84:9E2C  16  16   TAY
84:9E2D  16  16   SEP #$20
84:9E2F   8  16   STZ $0005
84:9E32   8  16   LDA $0000
84:9E35   8  16   STA $1F1D
84:9E38   8  16   LDA #$01
84:9E3A   8  16   STA $0004
84:9E3D   8  16   LDA #$00
84:9E3F   8  16   XBA
84:9E40   8  16   LDA $EF37,Y       ; Row $11 gives $04 at $86:F170 for ID $13 and $80 at $86:F171 for ID $14.
84:9E43   8  16   BPL $84:9E53
84:9E45   8  16   STX $0000
84:9E48   8  16   AND #$7F
84:9E4A   8  16   TAX
84:9E4B   8  16   JSR ($9EE5,X)     ; Negative response $80 selects special handler offset zero.
84:9E4E   8  16   LDX $0000
84:9E51   8  16   BRA $84:9EA4
```

### 84:9E53

Damage and surviving receiver.

```asm
; Source    M   X   Instruction       Interpretation
84:9E53   8  16   BNE $84:9E58
84:9E55   8  16   STZ $0004
84:9E58   8  16   LDA $1F1D
84:9E5B   8  16   CMP #$19
84:9E5D   8  16   BEQ $84:9E63
84:9E5F   8  16   CMP #$1A
84:9E61   8  16   BNE $84:9E69
84:9E63   8  16   LDA #$3C
84:9E65   8  16   JSL $8088A2
84:9E69   8  16   LDA $27
84:9E6B   8  16   AND #$7F
84:9E6D   8  16   SEC
84:9E6E   8  16   SBC $EF37,Y       ; Subtract the selected table byte from the low seven HP bits.
84:9E71   8  16   BMI $84:9E94      ; Zero or negative result selects the lethal route.
84:9E73   8  16   BEQ $84:9E94
84:9E75   8  16   STA $27
84:9E77   8  16   LDA #$11
84:9E79   8  16   JSL $8088A2
84:9E7D   8  16   LDA #$08
84:9E7F   8  16   STA $0001,X       ; Set incoming projectile main state 8, clear phase and marker and increment +$30 for ID $13.
84:9E82   8  16   STZ $0002,X
84:9E85   8  16   STZ $0003,X
84:9E88   8  16   LDA $000A,X
84:9E8B   8  16   CMP #$1D
84:9E8D   8  16   BEQ $84:9EA0
84:9E8F   8  16   INC $0030,X
84:9E92   8  16   BRA $84:9EA0
```

### 84:9E94

Lethal result and shared HP marker.

```asm
; Source    M   X   Instruction       Interpretation
84:9E94   8  16   STZ $27
84:9E96   8  16   LDA #$FF
84:9E98   8  16   STA $0004
84:9E9B   8  16   LDA #$06
84:9E9D   8  16   STA $0001,X       ; Weapon main state 6 also resumes from the saved selectors.
84:9EA0   8  16   LDA #$80
84:9EA2   8  16   TSB $27           ; Mark the receiver HP byte on both damage paths.
```

### 84:9EE9

Special response $80.

```asm
; Source    M   X   Instruction       Interpretation
84:9EE9   8  16   LDX $0000
84:9EEC   8  16   LDA #$04
84:9EEE   8  16   STA $0001,X       ; Set main 4 and clear phase. ID $13 treats this as restoration on its next update.
84:9EF1   8  16   STZ $0002,X
84:9EF4   8  16   LDA $000A,X
84:9EF7   8  16   CMP #$1D
84:9EF9   8  16   BEQ $84:9EFE
84:9EFB   8  16   INC $0030,X       ; Increase the collision gate for all but $1D.
84:9EFE   8  16   STZ $0004
84:9F01   8  16   INC $0005
84:9F04   8  16   LDA #$10
84:9F06   8  16   JSL $8088A2
84:9F0A   8  16   RTS
```

### 84:9F0B

Special response $82.

```asm
; Source    M   X   Instruction       Interpretation
84:9F0B   8  16   LDX $0000
84:9F0E   8  16   LDA #$08
84:9F10   8  16   STA $0001,X       ; Set main 8 using the saved weapon address.
84:9F13   8  16   RTS
```

### 87:E354

Igloo example receiver.

```asm
; Source    M   X   Instruction       Interpretation
87:E354   8   8   LDX $01
87:E356   8   8   JSR ($E38D,X)     ; Dispatch by its own main selector before scanning for a hit.
87:E359   8   8   LDA $3A
87:E35B   8   8   BNE $87:E388
87:E35D   8   8   LDA $27
87:E35F   8   8   BEQ $87:E381
87:E361   8   8   JSL $849B43       ; A live receiver without the +$3A gate calls the weapon sweep.
87:E365   8   8   BEQ $87:E37B
87:E367   8   8   LDA $27
87:E369   8   8   AND #$7F          ; Use remaining low seven HP bits to choose a response.
87:E36B   8   8   BNE $87:E373
87:E36D   8   8   LDA #$08
87:E36F   8   8   STA $01
87:E371   8   8   BRA $87:E38C
```

### 87:E397

Identify the Igloo response row.

```asm
; Source    M   X   Instruction       Interpretation
87:E397   8   8   JSL $82827D
87:E39B   8   8   LDA $11
87:E39D   8   8   AND #$0E
87:E39F   8   8   STA $37
87:E3A1   8   8   STZ $3A
87:E3A3   8   8   LDA #$10
87:E3A5   8   8   STA $27           ; Initialize HP to 16.
87:E3A7   8   8   LDA #$11
87:E3A9   8   8   STA $28           ; Initialize receiver row to $11.
```

## Sources

- `XSharp/Engine/NativePauseMenu.cs`
- `docs/parity/x1-charge-admission.md`
- `tools/parity/extract_x1_charge_admission.py`
- `tools/parity/native_dispatch.py`
- `docs/parity/native-code/x1/x1-armored-armadillo.md`
- `tools/parity/extract_breakable_source.py`
- `docs/parity/x2-spin-wheel/drillable-blocks.md`
- `XSharp/Engine/Entities/Enemies/Igloo.cs`
- `XSharp.Tests/IglooWeaponPolicyTests.cs`

## Open questions

- No live input, controller replay or managed execution. The Fire Wave name follows the slot mapping and selector arithmetic. No stage placement is inferred from the shared number $13 in other pools.
- The Igloo difference concerns the native-index path. The named attack path is independent. A useful comparison would pass native indexes $13 and $14 separately to a fresh 16 HP receiver and check 12 and 16 respectively.
- Child scheduling depends on which free slot is found. The code checks sequence markers, not a fixed child lifetime. Tile semantics for the rejected material codes and the complete player request-generation path remain outside this review.

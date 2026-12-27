# X3 — Cap Sigma shield interception and both throw paths

$04:E5C6 (headerless file offset $0265C6). Follow the opening $2C/00 from a real $05:94A4 reservation to the throw. On a combat pass it runs before the body. In front of an idle Cap it reflects a real Saber wave at t24 or pellet at t18. The pose sampled on t65 opens the lane. In the one-shot route a t42 wave hits the body on t66, leads to 12 HP, then action 6 sends the shield on a 52-position path. A second 112-position path is selected below eight HP. X=0 in the path table means return to follow mode during the same visit.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Cap (body D) | +$02..03 | 2 | Action and step for script 8. | `05:96FF`, `05:970A`, `05:971B` |
| Cap (body D) | +$0F | 1 | Body marker. Bit 6 is sampled before the body sees bit 7. | `05:9713`, `04:E5BD` |
| Shield (D) | +$02 | 1 | Even byte offset for follow (0) or path (2). | `04:E580`, `04:E5D3`, `04:E621` |
| Shield (D) | +$05..06 | 2 | X high byte copied from owner. Follow and path replace the low byte. | `04:E5A6`, `04:E695`, `04:E647` |
| Shield (D) | +$08..09 | 2 | Y word with independent low-byte update. | `04:E5B1`, `04:E69E`, `04:E650` |
| Shield (D) | +$11 | 1 | Bit 6 mirrors X offsets. Set from the owner on follow and launch. | `04:E5CF`, `04:E67F`, `04:E631` |
| Shield (D) | +$12 | 1 | Follow value from the pose table. | `04:E666` |
| Shield (D) | +$34 | 1 | Variant latch. The throw can set 1 and the terminator preserves it. | `04:E5D5`, `04:E5E2`, `04:E5F4`, `04:E625` |
| Shield (D) | +$36 | 1 | Path cursor, no increment on the X terminator. | `04:E5F2`, `04:E617`, `04:E623` |
| Shield (D) | +$38 | 2 | 16-bit address of Cap's body. | `04:E59B` |
| WRAM | $1F55 | 1 | Previously published body action. | `04:E5B6` |
| WRAM | $1F58..59 | 2 | Two low-byte anchors. The trajectory does not integrate increments. | `04:E5A0`, `04:E5AB`, `04:E644`, `04:E64D` |
| Long WRAM | $7F:CD91 | 1 | Shield path active. The grounded controller consults it after its sixth successful launch. | `04:E5C6`, `04:E61D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `05:9704` | `08 97` | `05` | `05:9708` | `05:9701` | Start script 8. |
| `05:9706` | `13 97` | `05` | `05:9713` | `05:9701` | Wait for the negative end marker. |
| `04:E595` | `99 E5` | `04` | `04:E599` | `04:E582` | Follow and test owner marker. |
| `04:E597` | `F2 E5` | `04` | `04:E5F2` | `04:E582` | Step the selected path. |
| `05:970F` | `67 B9 04` | encoded | `04:B967` | `05:970E` | Select throw script. |
| `05:9722` | `67 B9 04` | encoded | `04:B967` | `05:9721` | Restore idle. |
| `04:E586` | `36 D6 02` | encoded | `02:D636` | `04:E585` | Queue this part. |
| `04:E58A` | `74 CB 04` | encoded | `04:CB74` | `04:E589` | Weapon contact. |
| `04:E58E` | `31 CB 04` | encoded | `04:CB31` | `04:E58D` | Player contact. |
| `04:E592` | `4A B9 04` | encoded | `04:B94A` | `04:E591` | Script step. |
| `04:E5B4` | `53 E6` | `04` | `04:E653` | `04:E5B3` | Apply follow offsets. |
| `04:E5EC` | `67 B9 04` | encoded | `04:B967` | `04:E5EB` | Start throw path animation. |
| `04:E62B` | `67 B9 04` | encoded | `04:B967` | `04:E62A` | End path animation. |
| `04:E62F` | `99 E5` | `04` | `04:E599` | `04:E62E` | Refresh owner and placement. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:F19B` | `03719B` | `04:E5F8` | 53 | 1 | 1 | 53 | Short X including terminator. Verified by the paired throw controls. |
| `06:F1D0` | `0371D0` | `04:E600` | 52 | 1 | 1 | 52 | Short Y excluding skipped entry. Verified by the paired throw controls. |
| `06:F205` | `037205` | `04:E608` | 113 | 1 | 1 | 113 | Long X including terminator. Verified by the paired throw controls. |
| `06:F276` | `037276` | `04:E610` | 112 | 1 | 1 | 112 | Long Y excluding skipped entry. Verified by the paired throw controls. |
| `06:F187` | `037187` | `04:E663` | 1 | 1 | 1 | 1 | Follow value for pose 0 in the guarded route. |
| `06:F15F` | `03715F` | `04:E66E`, `04:E674` | 1 | 2 | 1 + 1 | 2 | X and Y offsets for follow pose 0. |
| `06:F194` | `037194` | `04:E663` | 1 | 1 | 1 | 1 | Operand `06:F187`, first byte index 13. Follow value for pose 13 in the guarded route. |
| `06:F179` | `037179` | `04:E66E`, `04:E674` | 1 | 2 | 1 + 1 | 2 | Operand `06:F15F`, first byte index 26. X and Y offsets for follow pose 13. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 05:96FF

Body action six. D=$0D18, DBR=$06, M/X=8.

```asm
; Source    M   X   Instruction       Interpretation
05:96FF   8   8   LDX $03
05:9701   8   8   JMP ($9704,X)     ; Indirect JMP uses an even substate in X. Both RTS paths go back to the body caller at $05:9525.
```

### 05:9708

Enter the throw animation.

```asm
; Source    M   X   Instruction       Interpretation
05:9708   8   8   LDA #$02
05:970A   8   8   STA $03
05:970C   8   8   LDA #$08          ; Script 8. The owner selects no slot here. An existing shield must see its marker.
05:970E   8   8   JSL $04B967
05:9712   8   8   RTS
```

### 05:9713

Resume idle on bit 7.

```asm
; Source    M   X   Instruction       Interpretation
05:9713   8   8   LDA $0F
05:9715   8   8   BPL $05:9725      ; The shield has already had a chance to see bit 6 of the same marker.
05:9717   8   8   LDA #$02
05:9719   8   8   STA $36           ; Request action 2 after the next idle.
05:971B   8   8   STZ $02           ; The new action byte will be zero in $1F55 by the end of this body pass.
05:971D   8   8   STZ $03
05:971F   8   8   LDA #$00
05:9721   8   8   JSL $04B967
05:9725   8   8   RTS
```

### 04:E580

Live shield D=$1318 in this setup. Same DBR and byte widths.

```asm
; Source    M   X   Instruction       Interpretation
04:E580   8   8   LDX $02
04:E582   8   8   JSR ($E595,X)     ; Use +$02 to choose a follow visit or one path sample.
04:E585   8   8   JSL $02D636
04:E589   8   8   JSL $04CB74       ; The shield's own row $0D sees weapons before Cap's $1F row.
04:E58D   8   8   JSL $04CB31
04:E591   8   8   JML $04B94A       ; Advance its script after contacts.
```

### 04:E599

Snapshot the anchor, place the guard, then test the published action.

```asm
; Source    M   X   Instruction       Interpretation
04:E599   8   8   REP #$10
04:E59B   8  16   LDX $38           ; X receives the 16-bit owner pointer from the projectile.
04:E59D   8  16   LDA $0005,X
04:E5A0   8  16   STA $1F58         ; Cache the owner's low coordinate bytes at $1F58..59 and copy their high bytes locally.
04:E5A3   8  16   LDA $0006,X
04:E5A6   8  16   STA $06
04:E5A8   8  16   LDA $0008,X
04:E5AB   8  16   STA $1F59
04:E5AE   8  16   LDA $0009,X
04:E5B1   8  16   STA $09
04:E5B3   8  16   JSR $E653         ; Use the preceding body pose for position and +$12.
04:E5B6   8  16   LDA $1F55         ; The preceding body pass published +$02 at $1F55.
04:E5B9   8  16   CMP #$06
04:E5BB   8  16   BNE $04:E5EF
04:E5BD   8  16   LDA $000F,X
04:E5C0   8  16   BIT #$40          ; Require marker bit 6. In the guarded route $D2 has both bits 6 and 7 set.
04:E5C2   8  16   BEQ $04:E5EF
04:E5C4   8  16   LDA #$01
04:E5C6   8  16   STA $7FCD91       ; The long active latch is already set when the owner later exits action six.
04:E5CA   8  16   LDA $0011,X
04:E5CD   8  16   ORA #$2B
04:E5CF   8  16   STA $11
04:E5D1   8  16   LDA #$02
04:E5D3   8  16   STA $02           ; Arm step 2, leaving the path index unconsumed until next visit.
04:E5D5   8  16   LDA $34
04:E5D7   8  16   BNE $04:E5E4      ; Preserve any nonzero variant latch.
04:E5D9   8  16   LDA $0027,X
04:E5DC   8  16   CMP #$08          ; The N test after CMP #$08 selects the longer path on ordinary HP 1..7.
04:E5DE   8  16   BPL $04:E5E4
04:E5E0   8  16   LDA #$01
04:E5E2   8  16   STA $34
04:E5E4   8  16   REP #$10
04:E5E6   8  16   LDA $34
04:E5E8   8  16   CLC
04:E5E9   8  16   ADC #$11          ; Begin script $11 or $12.
04:E5EB   8  16   JSL $04B967
04:E5EF   8  16   SEP #$10          ; Return with byte indexes.
04:E5F1   8   8   RTS
```

### 04:E653

Pose-dependent follow offsets.

```asm
; Source    M   X   Instruction       Interpretation
04:E653   8  16   REP #$10
04:E655   8  16   STZ $0001
04:E658   8  16   LDA $000F,X
04:E65B   8  16   AND #$3F          ; Only the marker's low six bits index this table.
04:E65D   8  16   STA $0000
04:E660   8  16   LDY $0000
04:E663   8  16   LDA $F187,Y       ; On the opening route index 0 gives 4 and index 13 gives 8.
04:E666   8  16   STA $12
04:E668   8  16   ASL $0000
04:E66B   8  16   LDY $0000
04:E66E   8  16   LDA $F15F,Y       ; Read a packed X and Y pair using twice the pose number.
04:E671   8  16   STA $0002
04:E674   8  16   LDA $F160,Y
04:E677   8  16   STA $0004
04:E67A   8  16   LDA $0011,X       ; Copy owner flags plus two.
04:E67D   8  16   INC A
04:E67E   8  16   INC A
04:E67F   8  16   STA $11
04:E681   8  16   BIT #$40
04:E683   8  16   BEQ $04:E68E
04:E685   8  16   LDA $0002
04:E688   8  16   EOR #$FF          ; Negate only the X offset when facing right.
04:E68A   8  16   INC A
04:E68B   8  16   STA $0002
04:E68E   8  16   LDA $0002
04:E691   8  16   CLC
04:E692   8  16   ADC $0005,X       ; Sum low coordinate bytes. The high bytes are retained.
04:E695   8  16   STA $05
04:E697   8  16   LDA $0004
04:E69A   8  16   CLC
04:E69B   8  16   ADC $0008,X
04:E69E   8  16   STA $08
04:E6A0   8  16   RTS
```

### 04:E5F2

Variant zero, cursor in byte X.

```asm
; Source    M   X   Instruction       Interpretation
04:E5F2   8   8   LDX $36
04:E5F4   8   8   LDA $34
04:E5F6   8   8   BNE $04:E608
04:E5F8   8   8   LDA $F19B,X       ; 52 X values plus a terminator.
04:E5FB   8   8   BEQ $04:E61B      ; A zero X omits the matching Y read.
04:E5FD   8   8   STA $0002
04:E600   8   8   LDA $F1D0,X       ; The first path has only 52 observed Y reads.
04:E603   8   8   STA $0004
04:E606   8   8   BRA $04:E616
```

### 04:E608

Variant one, then the shared advance.

```asm
; Source    M   X   Instruction       Interpretation
04:E608   8   8   LDA $F205,X       ; 112 X values plus a terminator.
04:E60B   8   8   BEQ $04:E61B
04:E60D   8   8   STA $0002
04:E610   8   8   LDA $F276,X       ; 112 corresponding Y reads.
04:E613   8   8   STA $0004
04:E616   8   8   INX
04:E617   8   8   STX $36           ; Increment only for a nonzero X.
04:E619   8   8   BRA $04:E631
```

### 04:E61B

Leave the path and reacquire the owner immediately.

```asm
; Source    M   X   Instruction       Interpretation
04:E61B   8   8   LDA #$00
04:E61D   8   8   STA $7FCD91       ; Clear the active latch.
04:E621   8   8   STZ $02
04:E623   8   8   STZ $36           ; Clear index and step without clearing the variant.
04:E625   8   8   LDA $34
04:E627   8   8   CLC
04:E628   8   8   ADC #$0F
04:E62A   8   8   JSL $04B967       ; Select $0F or $10.
04:E62E   8   8   JMP $E599         ; Return to the owner query in the same visit, replacing the prior path position.
```

### 04:E631

Project a pair from the fixed low-byte anchor.

```asm
; Source    M   X   Instruction       Interpretation
04:E631   8   8   LDA $11
04:E633   8   8   BIT #$40
04:E635   8   8   BEQ $04:E640
04:E637   8   8   LDA $0002         ; When bit 6 is set negate the horizontal displacement modulo 256.
04:E63A   8   8   EOR #$FF
04:E63C   8   8   INC A
04:E63D   8   8   STA $0002
04:E640   8   8   LDA $0002
04:E643   8   8   CLC
04:E644   8   8   ADC $1F58         ; X uses the launch anchor, not the owner's current low X.
04:E647   8   8   STA $05
04:E649   8   8   LDA $0004
04:E64C   8   8   CLC
04:E64D   8   8   ADC $1F59         ; Y has its own CLC, so no carry propagates from X.
04:E650   8   8   STA $08
04:E652   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-0593d1.md`
- `docs/parity/native-code/x3/x3-shared-05979c.md`
- `docs/parity/native-code/x3/x3-pool-f8d8-2c.md`
- `docs/parity/native-code/x3/x3-buster-hit.md`
- `XSharp.Bosses.X3/Module.cs`
- `XSharp.Enemies.X3/Roster.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Sigma/CapSigma.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Boss.cs`
- `XSharp/Engine/Entities/Weapons/X3SaberWeapon.cs`
- `XSharp/Engine/Entities/Weapons/NativeX3Buster.cs`

## Open questions

- Regression. test_x3_cap_attacks.py combines the stage 13 terrain with the existing supplied-camera opening. It grants text and transfer services, starts the projectile pass only on combat visit 1 after opening visit 569, supplies X at (1856,2735) facing right with arm and body equipment, 32 HP, and an optional ready stock. The opening's part allocation is retained. These are CPU visits with cleared frame queues, no drawing or hardware timing.
- On t64 the shield still uses pose 0 at (1980,2720). The body ends with marker $0D. The next shield visit samples it and moves to (1996,2716). With stock, Shot t41 reflects the wave at t64, while Shot t42 hits Cap at t66. Without stock the corresponding pellet edges are t47 and t48. Pressing on t1 instead reflects the pellet at t18 or wave at t24. The separate exposed-body comparison in test_x3_sigma_hits.py omits this blocker.
- In the continuous t42-only route the real wave and its four terminals leave 24, 20, 16, 12 and 12 HP. The landing selects action 6. At t487 the published action is 6 and marker $D2. On t488 the shield launches before the body returns to idle. The first pair is consumed on t489, the last on t540. At t541 the X terminator restores follow position (1852,2719). X has 17 HP at the next volley opportunity on t560.
- Independent controls force action 6 and compare HP 7 vs 8, both facings and a retained latch at HP 9. The short and long paths reset on visits 68 and 128 from the forced start. A nonzero preexisting latch selects the long path even at HP 9. No natural recovery to that HP is claimed.
- XSharp. Solitary CapSigma damage handling cannot represent a separate shield tested first. Keep ownership, order, the one-visit pose delay and the nonintegrating anchor distinct. The measured module lookup does not bind this boss. A live PPU and complete input route through the opening remain unverified.

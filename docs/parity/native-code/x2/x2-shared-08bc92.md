# X2 — Pararoid S-38 release shot from a continuous charge

X2 USA, $08:BC92 at headerless file offset $043C92. A held Buster during the dismantling interval can meet the parasite on the very visit that restores its receiver. The weapon passes from index four of the player table to ID three, then publishes two successive collision records. A four-visit advance in release time loses the eight-point hit.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page | +$37 | 1 | High mapped pad byte. | `08:BC8C` |
| Player direct page | +$59 | 1 | Request eight. | `08:BCA4`, `08:B73D`, `08:B797`, `08:B863` |
| Weapon indexed by X | +$3C | 1 | Pose-adjusted launch offset. | `08:B78A` |
| Weapon indexed by Y | +$0A | 1 | Weapon ID three. | `08:B86A`, `08:B929` |
| Projectile direct page | +$30 | 1 | Temporary scan gate. | `01:8ADB`, `01:8B2C` |
| Projectile direct page | +$20 | 2 | Published descriptor. | `01:8C02` |
| Low WRAM | $0A55 | 1 | Extra ownership byte. | `01:8ADD` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:BC93` | `44 BD` | `08` | `08:BD44` | `08:BC92` | Charge release service. |
| `08:BC9E` | `79 BD` | `08` | `08:BD79` | `08:BC9D` | Check the release. |
| `08:B712` | `02 DB 00` | encoded | `00:DB02` | `08:B711` | Weapon allocator. |
| `08:B718` | `37 B8` | `08` | `08:B837` | `08:B717` | Resolve the pending request. |
| `01:8ACD` | `D7 8A` | `01` | `01:8AD7` | `01:8AC9` | Charged weapon initialization. |
| `01:8B65` | `E3 D9 00` | encoded | `00:D9E3` | `01:8B64` | Projectile movement. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:AF26` | `032F26` | `08:B867` | 1 | 1 | 1 | 1 | Operand `06:AF22`, first byte index 4. Release maps to ID three. |
| `06:AF22` | `032F22` | `08:B867` | 1 | 1 | 1 | 1 | Plain shot maps to zero. |
| `06:AFDF` | `032FDF` | `08:B764` | 1 | 1 | 1 | 1 | Operand `06:AFDB`, first byte index 4. Charged launch allowed. |
| `06:AFDC` | `032FDC` | `08:B764` | 1 | 1 | 1 | 1 | Operand `06:AFDB`, first byte index 1. Ordinary launch allowed. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:BC8C

Release with D=$09D8 and the charge dispatch already active.

```asm
; Source    M   X   Instruction       Interpretation
08:BC8C   8   8   LDA $37
08:BC8E   8   8   BIT #$40          ; Test the high pad byte for $4000.
08:BC90   8   8   BNE $08:BCAB
08:BC92   8   8   JSR $BD44         ; The first unheld visit runs the release service.
08:BC95   8   8   LDA $8F
08:BC97   8   8   BNE $08:BC9D
08:BC99   8   8   STZ $5B
08:BC9B   8   8   STZ $5A
08:BC9D   8   8   JSR $BD79         ; The current charge is accepted.
08:BCA0   8   8   BEQ $08:BCA8
08:BCA2   8   8   LDA #$08
08:BCA4   8   8   STA $59           ; Post request eight.
08:BCA6   8   8   STZ $A9
08:BCA8   8   8   STZ $58           ; Clear the charge state before returning.
08:BCAA   8   8   RTS
```

### 08:BCAB

While fire stays held in this state.

```asm
; Source    M   X   Instruction       Interpretation
08:BCAB   8   8   INC $57           ; Count another visit.
08:BCAD   8   8   LDA $57
08:BCAF   8   8   CMP #$8C          ; The observed tail remains below $8C.
08:BCB1   8   8   BCC $08:BCCE
```

### 08:B6E7

Pose-dependent launch.

```asm
; Source    M   X   Instruction       Interpretation
08:B6E7   8   8   STA $0000
08:B6EA   8   8   LDA $35
08:B6EC   8   8   CMP $67           ; Check the quota again.
08:B6EE   8   8   BCS $08:B6E2
08:B6F0   8   8   LDA $1F1E
08:B6F3   8   8   BNE $08:B6E2
08:B6F5   8   8   LDA $33
08:B6F7   8   8   BEQ $08:B711      ; Weapon selection zero uses the ordinary pool.
```

### 08:B711

Get the slot.

```asm
; Source    M   X   Instruction       Interpretation
08:B711   8   8   JSL $00DB02       ; Returns X=$10D8 on this release.
```

### 08:B715

Resume with X sixteen.

```asm
; Source    M   X   Instruction       Interpretation
08:B715   8  16   BNE $08:B795
08:B717   8  16   JSR $B837         ; Map eight to three in the weapon slot.
08:B71A   8  16   BEQ $08:B795
08:B71C   8  16   INC A
08:B71D   8  16   STA $1F1E         ; Post the incremented index.
08:B720   8  16   JSR $C4E9
08:B723   8  16   BIT $87
08:B725   8  16   BVC $08:B731      ; Bit six remains clear here.
```

### 08:B731

Advance player and weapon ownership.

```asm
; Source    M   X   Instruction       Interpretation
08:B731   8  16   LDA $3D
08:B733   8  16   BNE $08:B795
08:B735   8  16   INC $35           ; Increment player count.
08:B737   8  16   INC $0000,X       ; Claim the slot.
08:B73A   8  16   STZ $0018,X
08:B73D   8  16   LDA $59
08:B73F   8  16   BEQ $08:B746      ; The request is nonzero here. Regular airborne shots use the other edge.
08:B741   8  16   LDA $A9
08:B743   8  16   STA $0018,X
08:B746   8  16   LDY #$0000
08:B749   8  16   LDA $33
08:B74B   8  16   CMP #$0C
08:B74D   8  16   BNE $08:B75A
```

### 08:B75A

Account for the player pose in this launch index.

```asm
; Source    M   X   Instruction       Interpretation
08:B75A   8  16   TYA
08:B75B   8  16   STA $000B,X
08:B75E   8  16   LDA $1F1E
08:B761   8  16   AND #$FF
08:B763   8  16   TAY
08:B764   8  16   LDA $AFDB,Y       ; Gate index four for the release and one for the regular rounds.
08:B767   8  16   BEQ $08:B795
08:B769   8  16   LDA #$10
08:B76B   8  16   STA $50
08:B76D   8  16   STZ $6F
08:B76F   8  16   LDA $13
08:B771   8  16   STA $0001
08:B774   8  16   PHX
08:B775   8  16   LDA $0F
08:B777   8  16   AND #$0F
08:B779   8  16   CLC
08:B77A   8  16   ADC $0000
08:B77D   8  16   JSR $C65A         ; Update the player pose from scratch plus the low action nibble.
08:B780   8  16   PLX
08:B781   8  16   LDA $0F
08:B783   8  16   AND #$0F
08:B785   8  16   CLC
08:B786   8  16   ADC $0000
08:B789   8  16   ASL A
08:B78A   8  16   STA $003C,X       ; Write $1E on this release.
08:B78D   8  16   STA $1F44
08:B790   8  16   LDA $0001
08:B793   8  16   STA $13
08:B795   8  16   SEP #$10          ; Reduce X to eight before dropping the request.
08:B797   8   8   STZ $59
08:B799   8   8   RTS
```

### 08:B837

Shared selector, X still holds the slot.

```asm
; Source    M   X   Instruction       Interpretation
08:B837   8  16   LDA $59
08:B839   8  16   BEQ $08:B856      ; Normal request zero branches immediately.
08:B83B   8  16   CMP #$01
08:B83D   8  16   BEQ $08:B856
08:B83F   8  16   LDA $33
08:B841   8  16   BEQ $08:B856      ; Request eight with equipment zero also reaches the common selector.
```

### 08:B856

Equipment check.

```asm
; Source    M   X   Instruction       Interpretation
08:B856   8  16   LDA $33
08:B858   8  16   CMP #$02
08:B85A   8  16   BNE $08:B862      ; Equipment zero bypasses the alternate path.
```

### 08:B862

DBR=$06. Map request to weapon.

```asm
; Source    M   X   Instruction       Interpretation
08:B862   8  16   TXY               ; Save the sixteen-bit slot address in Y.
08:B863   8  16   LDA $59
08:B865   8  16   LSR A             ; Divide the byte request by two.
08:B866   8  16   TAX
08:B867   8  16   LDA $AF22,X       ; Read three or zero.
08:B86A   8  16   STA $000A,Y       ; Install the ID before the slot header is claimed.
08:B86D   8  16   BNE $08:B87C
08:B86F   8  16   LDA $55
08:B871   8  16   BEQ $08:B87C
```

### 08:B87C

Initialize the chosen slot.

```asm
; Source    M   X   Instruction       Interpretation
08:B87C   8  16   LDA #$00
08:B87E   8  16   STA $0012,Y       ; Y still addresses the projectile.
08:B881   8  16   LDA $33
08:B883   8  16   BNE $08:B888
08:B885   8  16   JMP $B926         ; Take the common return.
```

### 08:B926

Return the ID and restore the slot index.

```asm
; Source    M   X   Instruction       Interpretation
08:B926   8  16   STZ $0012,X       ; X still holds the small table index on this clear.
08:B929   8  16   LDA $000A,Y
08:B92C   8  16   TYX               ; TYX sets flags from the nonzero slot address.
08:B92D   8  16   SEP #$20
08:B92F   8  16   RTS
```

### 01:8AC7

Charge projectile at D=$10D8.

```asm
; Source    M   X   Instruction       Interpretation
01:8AC7   8   8   LDX $01
01:8AC9   8   8   JSR ($8ACD,X)     ; Major state zero enters $8AD7.
01:8ACC   8   8   RTL
```

### 01:8AD7

F minus ten, on the launch visit.

```asm
; Source    M   X   Instruction       Interpretation
01:8AD7   8   8   LDA #$02
01:8AD9   8   8   STA $01
01:8ADB   8   8   STA $30           ; Temporarily gate collisions with two.
01:8ADD   8   8   INC $0A55         ; Increment the extra ownership counter.
01:8AE0   8   8   LDA #$FF
01:8AE2   8   8   STA $10
01:8AE4   8   8   LDA $09E9
01:8AE7   8   8   AND #$70
01:8AE9   8   8   ORA #$06
01:8AEB   8   8   STA $11
01:8AED   8   8   JSL $01892B       ; Initialize placement. The prior $B5DA record remains at the end of this visit.
01:8AF1   8   8   LDA #$C1
01:8AF3   8   8   STA $31
01:8AF5   8   8   LDA #$9C
01:8AF7   8   8   STA $32
01:8AF9   8   8   LDA #$9E
01:8AFB   8   8   STA $16
01:8AFD   8   8   RTS
```

### 01:8B26

F minus nine onward. Select the next movement phase.

```asm
; Source    M   X   Instruction       Interpretation
01:8B26   8   8   LDX $03
01:8B28   8   8   BNE $01:8B34
01:8B2A   8   8   INC $03
01:8B2C   8   8   STZ $30           ; Open the collision gate.
01:8B2E   8   8   LDA #$00
01:8B30   8   8   JSL $08C690
01:8B34   8   8   LDA $0F
01:8B36   8   8   BPL $01:8B3E      ; The marker sets the next phase.
01:8B38   8   8   LDA #$02
01:8B3A   8   8   STA $02
01:8B3C   8   8   STZ $03
01:8B3E   8   8   JSL $08C673
01:8B42   8   8   JMP $8C07         ; Use the player-relative launch offsets.
```

### 01:8B45

F minus four, right-facing launch.

```asm
; Source    M   X   Instruction       Interpretation
01:8B45   8   8   LDX $03
01:8B47   8   8   BNE $01:8B64
01:8B49   8   8   INC $03
01:8B4B   8   8   STZ $30
01:8B4D   8   8   REP #$21
01:8B4F  16   8   LDA #$0800        ; Load raw speed $0800.
01:8B52  16   8   BIT $10
01:8B54  16   8   BVS $01:8B59      ; Bit fourteen selects the positive word.
```

### 01:8B59

Start the second pose.

```asm
; Source    M   X   Instruction       Interpretation
01:8B59  16   8   STA $1A           ; Install positive horizontal speed.
01:8B5B  16   8   SEP #$20
01:8B5D   8   8   LDA #$01
01:8B5F   8   8   JSL $08C690
01:8B63   8   8   RTS
```

### 01:8B64

Subsequent movement.

```asm
; Source    M   X   Instruction       Interpretation
01:8B64   8   8   JSL $00D9E3       ; Integrate the slot.
01:8B68   8   8   JSL $08C673
01:8B6C   8   8   RTS
```

### 01:8BF6

Publish collision geometry.

```asm
; Source    M   X   Instruction       Interpretation
01:8BF6   8   8   REP #$21
01:8BF8  16   8   LDA $0F
01:8BFA  16   8   AND #$000F        ; Pose nibble zero or one.
01:8BFD  16   8   ASL A
01:8BFE  16   8   ASL A
01:8BFF  16   8   ADC #$B688        ; Offset the base by four per selection.
01:8C02  16   8   STA $20           ; Publish $B688 then $B68C.
01:8C04  16   8   SEP #$20
01:8C06   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-actor-pararoid-s38.md`
- `docs/parity/native-code/x2/x2-shared-01c918.md`
- `docs/parity/native-code/x2/x2-shared-01c9b1.md`
- `docs/parity/native-code/x2/x2-shared-018b09.md`
- `docs/parity/native-code/x2/x2-weapon-slots.md`
- `docs/parity/native-code/x2/x2-buster-storage.md`
- `tools/parity/test_x2_pararoid_teardown.py`
- `tools/parity/test_x2_pararoid_receivers.py`
- `tools/parity/test_x2_pararoid_tube.py`
- `tools/parity/test_x2_bank01_buster.py`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Arena.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Armor.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38FreeMotion.cs`
- `tools/parity/test_x2_pararoid_full_hp.py`

## Open questions

- Stage 01, independent marker 62 and 118 tests. Start at visit 2197 in the aligned room fixture from test_x2_pararoid_tube. Supply only pad, clock and queue reset thereafter. The scheduler, camera, floor, projectile motion, contacts, ownership and cleanup run continuously. Both deployments start the fight with X at 16, center at 30 and parasite at 36. These tests exclude other room events, the approach through the whole stage and display hardware.
- For markers 62 and 118 respectively, T is the tenth center hit on 2775 and 2541. F is the first free body visit on 3054 and 2821. D is the lethal body hit at F+19.
- Hold fire from F−147 through F−11. Walk right from F−31 through F+1 or F−6 respectively. Release at F−10. The body remains at 36 HP through F−1. On F the body restores $C320 and response row two. ID three reads $06:F4A5 and takes eight HP. The surviving body holds $9C and the projectile enters phase eight.
- Move the release to F−14 with all other input unchanged. Only ten regular hits remain through F+19. The body has six HP. The charge level, facing and displacement controls are specific to these two approaches.
- XSharp master 999a448e642383ac27becbd99b747a622864db12, docs/parity/cloud-reviews/field-reports-2026-12-27.md B94–B98. Source comparison only. The observed overlap depends on both projectile startup and the first visit with the restored record. This bounds the timing to compare with PararoidS38Arena.

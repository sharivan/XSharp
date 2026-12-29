# X1 — Thunder Slimer admits four shots during camera convergence at full HP

X1 USA v1.0, $84:B64D at headerless file offset $02364D. At 48 HP the first sample skips the launch. The second has a zero low pair and reaches the allocator before the room is sealed. It populates four linked slots in descending variant order. Each shot first moves on the next scheduler visit.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$36 | 1 | Previous HP sample. | `84:B63F`, `84:B654` |
| Actor direct page | +$37 | 1 | Outstanding shots. | `84:B649`, `84:B665` |
| Actor direct page | +$27 | 1 | Current parent HP. | `84:B638`, `84:B650` |
| Goo | +$0C | 2 | Parent direct page. | `84:B689` |
| Goo | +$1A | 2 | Horizontal rate. | `83:A907` |
| Goo | +$1C | 2 | Upward rate. | `83:A90C` |
| Low WRAM | $0BAA | 1 | Player action. | `84:9FE8`, `84:9FFE` |
| Low WRAM | $0C16 | 1 | Encounter action request. | `84:9FEE`, `84:A004` |
| Low WRAM | $0B9C | 1 | Clock. | `84:B629` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `84:B1EF` | `F5 B1` | `84` | `84:B1F5` | `84:B1EC` | Arrival. |
| `84:B1F1` | `1E B2` | `84` | `84:B21E` | `84:B1EC` | Camera. |
| `84:B1F3` | `3B B2` | `84` | `84:B23B` | `84:B1EC` | Seal. |
| `83:A8C2` | `C8 A8` | `83` | `83:A8C8` | `83:A8BF` | Constructor. |
| `83:A8C4` | `21 A9` | `83` | `83:A921` | `83:A8BF` | Update. |
| `83:A8C6` | `0F AB` | `83` | `83:AB0F` | `83:A8BF` | Release. |
| `84:B218` | `E6 9F 84` | encoded | `84:9FE6` | `84:B217` | Hold. |
| `84:B237` | `00 80 84` | encoded | `84:8000` | `84:B236` | First patch. |
| `84:B254` | `FE 9F 84` | encoded | `84:9FFE` | `84:B253` | Release. |
| `84:B25D` | `00 80 84` | encoded | `84:8000` | `84:B25C` | Next patch. |
| `84:B631` | `86 90 84` | encoded | `84:9086` | `84:B630` | Sample draw. |
| `84:B64E` | `57 B6` | `84` | `84:B657` | `84:B64D` | Burst. |
| `84:B65D` | `58 83 82` | encoded | `82:8358` | `84:B65C` | Allocator. |
| `83:A8CD` | `A0 90 84` | encoded | `84:90A0` | `83:A8CC` | Initial material. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:C537` | `034537` | `84:B679`, `84:B682` | 4 | 4 | 2 + 2 | 16 | Signed X and Y displacements. |
| `86:C311` | `034311` | `83:A904` | 4 | 2 | 2 | 8 | Horizontal rates. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 84:B1EA

Approach, camera and seal table.

```asm
; Source    M   X   Instruction       Interpretation
84:B1EA   8   8   LDX $03
84:B1EC   8   8   JMP ($B1EF,X)     ; Even byte offsets zero, two and four.
```

### 84:B1F5

Start room hold at X 3104.

```asm
; Source    M   X   Instruction       Interpretation
84:B1F5   8   8   REP #$20
84:B1F7  16   8   LDA $0BAD
84:B1FA  16   8   CMP #$0C20
84:B1FD  16   8   BCC $84:B21B      ; The last miss is X 3103 on visit 681.
84:B1FF  16   8   LDA #$0C00
84:B202  16   8   STA $1E5E         ; Request horizontal limits 3072.
84:B205  16   8   STA $1E60
84:B208  16   8   LDA #$0300
84:B20B  16   8   STA $1E68         ; Request vertical limits 768.
84:B20E  16   8   STA $1E6E
84:B211  16   8   SEP #$20
84:B213   8   8   LDA #$02
84:B215   8   8   STA $03
84:B217   8   8   JSL $849FE6       ; Hold the player after its action pass.
84:B21B   8   8   SEP #$20
84:B21D   8   8   RTS
```

### 84:9FE6

Player hold request.

```asm
; Source    M   X   Instruction       Interpretation
84:9FE6   8   8   LDA #$1E
84:9FE8   8   8   STA $0BAA         ; Action $1E.
84:9FEB   8   8   STZ $0BAB
84:9FEE   8   8   STA $0C16         ; Keep a second copy.
84:9FF1   8   8   RTL
```

### 84:B21E

Wait for equality before sealing.

```asm
; Source    M   X   Instruction       Interpretation
84:B21E   8   8   REP #$20
84:B220  16   8   LDA $1E4D
84:B223  16   8   CMP $1E56
84:B226  16   8   SEP #$20
84:B228   8   8   BNE $84:B21D      ; Camera reaches the target after the body on visit 730.
84:B22A   8   8   LDA #$04
84:B22C   8   8   STA $03
84:B22E   8   8   STZ $16
84:B230   8   8   LDA #$08
84:B232   8   8   STA $17           ; Eight visits between patches.
84:B234   8   8   LDA #$00
84:B236   8   8   JSL $848000       ; First patch on visit 731.
84:B23A   8   8   RTS
```

### 84:B23B

Subsequent seal updates.

```asm
; Source    M   X   Instruction       Interpretation
84:B23B   8   8   DEC $17
84:B23D   8   8   BNE $84:B260
84:B23F   8   8   LDA #$08
84:B241   8   8   STA $17
84:B243   8   8   INC $16           ; Advance every eighth visit.
84:B245   8   8   LDA $16
84:B247   8   8   CMP #$03
84:B249   8   8   BCC $84:B25C      ; Indices one and two request patches.
84:B24B   8   8   STZ $30           ; Clear weapon inhibit at three.
84:B24D   8   8   LDA #$20
84:B24F   8   8   JSL $8088CD
84:B253   8   8   JSL $849FFE       ; Release room hold on 755.
84:B257   8   8   LDA #$06
84:B259   8   8   JMP $B772
```

### 84:B25C

Map patch and common wait return.

```asm
; Source    M   X   Instruction       Interpretation
84:B25C   8   8   JSL $848000       ; Programs one and two on 739 and 747.
84:B260   8   8   RTS
```

### 84:9FFE

Room release.

```asm
; Source    M   X   Instruction       Interpretation
84:9FFE   8   8   STZ $0BAA         ; Reset the player action.
84:A001   8   8   STZ $0BAB
84:A004   8   8   STZ $0C16         ; Clear the extra request field.
84:A007   8   8   RTL
```

### 84:B629

Slime sample after the selected body action.

```asm
; Source    M   X   Instruction       Interpretation
84:B629   8   8   LDA $0B9C
84:B62C   8   8   AND #$3F          ; Sample on multiples of 64.
84:B62E   8   8   BNE $84:B656
84:B630   8   8   JSL $849086       ; Consume a draw even when siblings remain.
84:B634   8   8   AND #$03
84:B636   8   8   BEQ $84:B649      ; A zero result bypasses HP subtraction.
84:B638   8   8   LDA $27
84:B63A   8   8   AND #$7F
84:B63C   8   8   STA $0000
84:B63F   8   8   LDA $36
84:B641   8   8   SEC
84:B642   8   8   SBC $0000         ; Otherwise subtract masked current HP from the prior sample.
84:B645   8   8   CMP #$03
84:B647   8   8   BCC $84:B650      ; No loss on the first and third samples.
84:B649   8   8   LDA $37
84:B64B   8   8   BNE $84:B650      ; The count is zero on the second.
84:B64D   8   8   JSR $B657         ; Try four shots.
84:B650   8   8   LDA $27
84:B652   8   8   AND #$7F
84:B654   8   8   STA $36           ; Refresh the snapshot.
84:B656   8   8   RTS
```

### 84:B657

The allocator keeps Y as the variant.

```asm
; Source    M   X   Instruction       Interpretation
84:B657   8   8   REP #$10
84:B659   8  16   LDY #$0003
84:B65C   8  16   JSL $828358       ; Search the projectile pool.
84:B660   8  16   BNE $84:B692
84:B662   8  16   INC $0000,X
84:B665   8  16   INC $37           ; Count only successful slots.
84:B667   8  16   LDA #$19
84:B669   8  16   STA $000A,X
84:B66C   8  16   TYA
84:B66D   8  16   STA $000B,X       ; Write variant three first.
84:B670   8  16   PHY
84:B671   8  16   REP #$21
84:B673  16  16   TYA
84:B674  16  16   ASL A
84:B675  16  16   ASL A
84:B676  16  16   TAY               ; Four bytes per displacement pair.
84:B677  16  16   LDA $05
84:B679  16  16   ADC $C537,Y
84:B67C  16  16   STA $0005,X       ; Store integer X.
84:B67F  16  16   LDA $08
84:B681  16  16   CLC
84:B682  16  16   ADC $C539,Y
84:B685  16  16   STA $0008,X       ; Store integer Y.
84:B688  16  16   TDC
84:B689  16  16   STA $000C,X       ; Link child to parent direct page.
84:B68C  16  16   SEP #$20
84:B68E   8  16   PLY
84:B68F   8  16   DEY
84:B690   8  16   BPL $84:B65C      ; Count down through variant zero.
84:B692   8  16   SEP #$10
84:B694   8   8   RTS
```

### 83:A8BD

Each projectile on its own pass.

```asm
; Source    M   X   Instruction       Interpretation
83:A8BD   8   8   LDX $01
83:A8BF   8   8   JMP ($A8C2,X)     ; Dispatch by the current primary offset.
```

### 83:A8C8

Check the spawn position.

```asm
; Source    M   X   Instruction       Interpretation
83:A8C8   8   8   STZ $29
83:A8CA   8   8   STZ $2A
83:A8CC   8   8   JSL $8490A0
83:A8D0   8   8   CMP #$34
83:A8D2   8   8   BCC $83:A8D9      ; All four starts pass the material test.
```

### 83:A8D9

Initialize and continue directly into the first action.

```asm
; Source    M   X   Instruction       Interpretation
83:A8D9   8   8   LDA #$02
83:A8DB   8   8   STA $01
83:A8DD   8   8   STZ $30
83:A8DF   8   8   LDA $7F825C
83:A8E3   8   8   STA $18
83:A8E5   8   8   STZ $12
83:A8E7   8   8   STZ $2F
83:A8E9   8   8   STZ $26           ; Zero damage still allows a later overlap.
83:A8EB   8   8   STZ $34
83:A8ED   8   8   STZ $33
83:A8EF   8   8   STZ $10
83:A8F1   8   8   LDA #$04
83:A8F3   8   8   STA $27           ; Four HP.
83:A8F5   8   8   LDA #$03
83:A8F7   8   8   STA $28
83:A8F9   8   8   REP #$20
83:A8FB  16   8   LDA #$C2FD
83:A8FE  16   8   STA $20           ; Initial descriptor $C2FD.
83:A900  16   8   LDA $0B
83:A902  16   8   ASL A
83:A903  16   8   TAY               ; Byte Y keeps only twice the child variant.
83:A904  16   8   LDA $C311,Y       ; Read signed horizontal velocity.
83:A907  16   8   STA $1A
83:A909  16   8   LDA #$02F5
83:A90C  16   8   STA $1C           ; Initial upward speed 757.
83:A90E  16   8   LDA #$0040
83:A911  16   8   STA $1E           ; Gravity 64.
83:A913  16   8   SEP #$20
83:A915   8   8   LDA $1A
83:A917   8   8   AND #$40
83:A919   8   8   EOR #$40
83:A91B   8   8   TSB $11
83:A91D   8   8   LDA #$65
83:A91F   8   8   STA $16
```

## Sources

- `docs/parity/native-code/x1/x1-actor-03.md`
- `docs/parity/native-code/x1/x1-pool-f793-19.md`
- `docs/parity/native-code/x1/x1-pool-f793-18.md`
- `docs/parity/native-code/x1/x1-event-00.md`
- `docs/parity/native-code/x1/x1-event-0d.md`
- `docs/parity/native-code/x1/x1-shared-818167.md`
- `docs/parity/native-code/x1/x1-airborne-movement.md`
- `tools/parity/test_x1_chameleon_axemax.py`
- `tools/parity/test_x1_sky_claw_capture.py`
- `tools/parity/test_x1_slimer_anchor.py`
- `XSharp/Engine/Entities/Enemies/Minibosses/ThunderSlimer/SlimerProjectile.cs`
- `XSharp/Engine/Entities/Enemies/Minibosses/ThunderSlimer/ThunderSlimer.cs`
- `XSharpShared/Engine/Enemies/X1/ThunderSlimerControl.cs`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp/Engine/Entities/PlayerCaptureDamage.cs`
- `tools/parity/test_x1_slimer_goo.py`

## Open questions

- Stage 06, checkpoint zero. Use the foreground and READY sequence from test_x1_chameleon_axemax and right through visit 215. Run the reset seed store and align once on the upper corridor at (2846,591), camera (2718,512) with horizontal bounds 0 and 2816 and vertical bounds 512. Only raw input and queue consumption follow. Visit numbers count scheduler calls. The route to that starting alignment, cartridge checks, device responses, interrupts and presentation remain outside the probes.
- Use right through 333, down through 425, left through 523, right through 727 and no input through 747. The shared action and facing windows keep WRAM. Fall entry stops at $81:8526 and a separate suffix starts at $81:8542 with the CPU return stack intact. This occurs on visits 223, 268, 313, 418, 514 and 537 during the approach.
- Visits 622, 686 and 750 have clock bytes 192, 0 and 64. The corresponding generator words after sampling are $C3FB, $A328 and $BDB1. The zero low pair on visit 686 takes $84:B649 with no HP loss and no live siblings. At the time the player is already in room hold and the camera is still converging.
- Slots $1428, $1468, $14A8 and $14E8 start at (3220,812), (3229,809), (3171,809) and (3180,812). The projectile pass precedes the parent, so no child dispatch occurs on 686. On 687 all four have upward speed 693 and horizontal speeds 512, 256, −256 and −512. The two inner starts reach Y 807 as terrain correction follows integration.
- A04 in docs/parity/cloud-reviews/field-reports-2026-12-27.md. Source comparison to XSharp master 999a448e642383ac27becbd99b747a622864db12. ThunderSlimer.OnThink at this revision allows the zero-roll bypass and updates previousHealth. This resolves the earlier static gate concern for this revision. The zero-roll branch with a live count and a partially occupied allocation failure remain outside the first wave.

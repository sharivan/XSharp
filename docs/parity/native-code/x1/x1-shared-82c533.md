# X1 — Segment contact before delayed motion, curved support and player displacement

X1 USA v1.0, $82:C533 at headerless file offset $014533. Event $14's $24 followers first test overlap at their old coordinates. The resolver can apply a one-pixel side correction, a lower-face correction and curved top support in that order. Only the top path sets local carry bit two at +$2C. The next history sample moves the segment, then the caller carries the supported player by the actual integer displacement. The $25 tail has its own active controller.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$05 | 2 | Segment integer X, replaced by history. | `82:C5B5`, `82:C5F3`, `82:C6D2`, `82:C711` |
| Actor direct page | +$08 | 2 | Segment integer Y, replaced by history. | `82:C54E`, `82:C610`, `82:C6D8`, `82:C71D` |
| Actor direct page | +$0C | 2 | Head pointer. | `82:C3C1`, `82:C6C1` |
| Actor direct page | +$20 | 2 | Collision offset. $CCCC for the player and $CCC2 for the weapon probe. | `82:C3D7`, `82:C3F4`, `82:C3F8` |
| Actor direct page | +$22 | 4 | Saved integer coordinates used for transport. | `82:C714`, `82:C720` |
| Actor direct page | +$2C | 2 | Low byte cleared and tested before transport. Word TSB preserves the high byte. | `82:C3B7`, `82:C643`, `82:C3EA` |
| Low WRAM | $0BAD | 2 | Player integer X. | `82:C53D`, `82:C599`, `82:C71A` |
| Low WRAM | $0BB0 | 2 | Player integer Y. | `82:C5D5`, `82:C63A`, `82:C726` |
| Low WRAM | $0BC4 | 2 | Upward-positive player velocity. | `82:C5AC` |
| Low WRAM | $0BCA | 4 | Saved player X and Y. | `82:C541`, `82:C5A3` |
| Low WRAM | $0BD4 | 2 | Contact word. OR one, two, four or eight, preserving the adjacent byte. | `82:C59D`, `82:C5DB`, `82:C640` |
| Low WRAM | $0BD7 | 1 | Player +$2F. Zero permits four extra units of support reach. | `82:C5E1` |
| Low WRAM | $0008 | 2 | Current minus saved player X. | `82:C544`, `82:C55D` |
| Low WRAM | $000A | 2 | Side correction sign, then surface Y. | `82:C560`, `82:C57C`, `82:C612` |
| Low WRAM | $0000 | 2 | Foot test Y. Reused by the history reader. | `82:C620`, `82:C6FA` |
| DBR $86 | $CCCC | 4 | Player contact rectangle. Zero offsets with extents 16 and 19. | `82:C3D4`, `82:C3DC` |
| DBR $86 | $CCD1 | 31 | The 30 selected low bytes run through $CCEE. The final word also fetches $CCEF. Index zero is never selected. | `82:C609` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `82:C3DD` | `0E 9C 84` | encoded | `84:9C0E` | `82:C3DC` | Player overlap. |
| `82:C3E5` | `33 C5` | `82` | `82:C533` | `82:C3E4` | Resolver. |
| `82:C3E8` | `B9 C6` | `82` | `82:C6B9` | `82:C3E7` | Delayed position. |
| `82:C3EF` | `0E C7 82` | encoded | `82:C70E` | `82:C3EE` | Transport. |
| `82:C3FB` | `43 9B 84` | encoded | `84:9B43` | `82:C3FA` | Weapon collision. |
| `82:C566` | `9F C6` | `82` | `82:C69F` | `82:C565` | Left edge. |
| `82:C56E` | `85 C6` | `82` | `82:C685` | `82:C56D` | Fallback right. |
| `82:C575` | `85 C6` | `82` | `82:C685` | `82:C574` | Right edge. |
| `82:C580` | `9F C6` | `82` | `82:C69F` | `82:C57F` | Fallback left. |
| `82:C708` | `07 8F 84` | encoded | `84:8F07` | `82:C707` | Pose. |
| `82:C3D5` | `CC CC` | `86` | `86:CCCC` | `82:C3D4` | Overlap descriptor. |
| `82:C60A` | `D0 CC` | `86` | `86:CCD0` | `82:C609` | Table base. Only indexes one through 30 are selected. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:CCD1` | `034CD1` | `82:C609` | 30 | 1 | 2 | 31 | Operand `86:CCD0`, first byte index 1. Post-side dx plus 16 selects one through 30. The word fetch includes the next byte, discarded by ORA. |
| `86:CCF0` | `034CF0` | `82:C6C7` | 7 | 2 | 2 | 14 | Delay in bytes by even subtype. The last entry belongs to the $25 tail that shares the history reader. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 82:C3B7

Follower from x1-event-14. D is the actor slot, M8/X8, DBR $86 and binary arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
82:C3B7   8   8   STZ $2C           ; Reset the low byte of the carry flag.
82:C3B9   8   8   LDA $7F832E
82:C3BD   8   8   STA $11
82:C3BF   8   8   REP #$10
82:C3C1   8  16   LDX $0C           ; X is the saved head address.
82:C3C3   8  16   LDA $0027,X
82:C3C6   8  16   AND #$7F
82:C3C8   8  16   BNE $82:C3CF      ; Require head health in the low seven bits.
82:C3CA   8  16   LDA #$04
82:C3CC   8  16   STA $01           ; On zero, enter defeat instead.
82:C3CE   8  16   RTL
```

### 82:C3CF

Player contact uses the pre-history position.

```asm
; Source    M   X   Instruction       Interpretation
82:C3CF   8  16   LDA $003C,X
82:C3D2   8  16   BEQ $82:C3D4      ; Both outcomes lead to $C3D4.
82:C3D4   8  16   LDX #$CCCC
82:C3D7   8  16   STX $20           ; Install the player overlap descriptor.
82:C3D9   8  16   LDX #$0BA8
82:C3DC   8  16   JSL $849C0E       ; Carry indicates overlap.
82:C3E0   8  16   SEP #$10
82:C3E2   8   8   BCC $82:C3E7
82:C3E4   8   8   JSR $C533         ; Only a hit invokes the resolver.
82:C3E7   8   8   JSR $C6B9         ; Reload the delayed sample after resolution.
82:C3EA   8   8   LDA $2C
82:C3EC   8   8   BEQ $82:C3F2      ; Check the low byte of the local flag.
82:C3EE   8   8   JSL $82C70E       ; Apply integer displacement to the player.
82:C3F2   8   8   LDA #$C2
82:C3F4   8   8   STA $20
82:C3F6   8   8   LDA #$CC
82:C3F8   8   8   STA $21           ; Select the separate weapon descriptor $CCC2.
82:C3FA   8   8   JSL $849B43       ; Weapon overlap sees the updated position.
82:C3FE   8   8   JML $8280B4
```

### 82:C533

No register arguments.

```asm
; Source    M   X   Instruction       Interpretation
82:C533   8   8   LDA $0BCF
82:C536   8   8   AND #$7F          ; Ignore the pending HUD bit.
82:C538   8   8   BNE $82:C53B
82:C53A   8   8   RTS               ; Zero HP returns with A low zero and Z set.
```

### 82:C53B

Word arithmetic. In the following ranges dx and dy are player minus segment before the stated correction. Assume ordinary coordinates without wrap.

```asm
; Source    M   X   Instruction       Interpretation
82:C53B   8   8   REP #$30
82:C53D  16  16   LDA $0BAD
82:C540  16  16   SEC
82:C541  16  16   SBC $0BCA         ; Use the sign of player X minus saved player X to select the first probe.
82:C544  16  16   STA $0008         ; Save the displacement outside D.
82:C547  16  16   LDA $0BB0
82:C54A  16  16   CLC
82:C54B  16  16   ADC #$0009
82:C54E  16  16   CMP $08
82:C550  16  16   BCC $82:C5A0      ; Skip side correction if player Y plus nine is below the segment's numerical Y.
82:C552  16  16   LDA $0BB0
82:C555  16  16   CLC
82:C556  16  16   ADC #$FFE5
82:C559  16  16   CMP $08
82:C55B  16  16   BCS $82:C5A0      ; Also skip if player Y minus 27 is at least segment Y. Together these admit dy from minus nine to 26.
82:C55D  16  16   LDA $0008
82:C560  16  16   STA $000A
82:C563  16  16   BPL $82:C574      ; Stationary or rightward movement tries the right edge first.
82:C565  16  16   JSR $C69F         ; Leftward movement tries the left edge first.
82:C568  16  16   BEQ $82:C584
82:C56A  16  16   STZ $000A         ; On a miss select the opposite correction sign.
82:C56D  16  16   JSR $C685         ; Then test the right edge.
82:C570  16  16   BEQ $82:C584
82:C572  16  16   BRA $82:C5A0
```

### 82:C574

Nonnegative displacement, shared side correction and start of the vertical decision.

```asm
; Source    M   X   Instruction       Interpretation
82:C574  16  16   JSR $C685         ; Test player X plus ten.
82:C577  16  16   BEQ $82:C584
82:C579  16  16   LDA #$FFFF
82:C57C  16  16   STA $000A         ; On a miss force a negative correction selector.
82:C57F  16  16   JSR $C69F         ; Test player X minus ten.
82:C582  16  16   BNE $82:C5A0
82:C584  16  16   LDX #$0002        ; A negative selector adds one to player X and sets bit one.
82:C587  16  16   LDA #$0001
82:C58A  16  16   LDY $000A
82:C58D  16  16   BMI $82:C595
82:C58F  16  16   LDA #$FFFF        ; A nonnegative selector subtracts one and sets bit zero.
82:C592  16  16   LDX #$0001
82:C595  16  16   CLC
82:C596  16  16   ADC $0BAD
82:C599  16  16   STA $0BAD
82:C59C  16  16   TXA
82:C59D  16  16   TSB $0BD4         ; Word TSB preserves the adjacent byte. Several contacts may survive.
82:C5A0  16  16   LDA $0BB0
82:C5A3  16  16   CMP $0BCC
82:C5A6  16  16   BEQ $82:C5AC      ; Equal integer Y needs a speed test.
82:C5A8  16  16   BPL $82:C5DE      ; A nonzero difference with N clear skips the lower face. The code uses N without correcting overflow.
82:C5AA  16  16   BRA $82:C5B5
```

### 82:C5AC

Equal current and saved player Y.

```asm
; Source    M   X   Instruction       Interpretation
82:C5AC  16  16   LDA $0BC4
82:C5AF  16  16   BEQ $82:C5DE      ; Stationary speed skips.
82:C5B1  16  16   BPL $82:C5B5      ; Only strictly positive upward speed proceeds.
82:C5B3  16  16   BRA $82:C5DE
```

### 82:C5B5

Lower face and curved top. Comparisons here are unsigned after word arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
82:C5B5  16  16   LDA $05
82:C5B7  16  16   SEC
82:C5B8  16  16   SBC $0BAD
82:C5BB  16  16   CLC
82:C5BC  16  16   ADC #$0017
82:C5BF  16  16   CMP #$002E
82:C5C2  16  16   BCS $82:C5DE      ; Post-side dx must be from minus 22 through 23.
82:C5C4  16  16   LDA $0BB0
82:C5C7  16  16   CLC
82:C5C8  16  16   ADC #$FFEE
82:C5CB  16  16   CMP $08
82:C5CD  16  16   BCC $82:C5DE      ; Require player Y minus 18 at least segment Y.
82:C5CF  16  16   LDA $08
82:C5D1  16  16   CLC
82:C5D2  16  16   ADC #$0010
82:C5D5  16  16   STA $0BB0         ; Place the player at segment Y plus 16.
82:C5D8  16  16   LDA #$0008
82:C5DB  16  16   TSB $0BD4         ; Set contact bit three without setting the local carry flag.
82:C5DE  16  16   LDX #$0004
82:C5E1  16  16   LDA $0BD7
82:C5E4  16  16   AND #$00FF        ; Inspect the low byte only.
82:C5E7  16  16   BEQ $82:C5EC
82:C5E9  16  16   LDX #$0000
82:C5EC  16  16   STX $000E         ; Use an extra four units only for a zero player +$2F.
82:C5EF  16  16   LDA $0BAD
82:C5F2  16  16   SEC
82:C5F3  16  16   SBC $05
82:C5F5  16  16   CLC
82:C5F6  16  16   ADC #$000F
82:C5F9  16  16   CMP #$001E
82:C5FC  16  16   BCS $82:C645      ; Top support accepts post-side dx from minus 15 through 14.
82:C5FE  16  16   LDA $0BAD
82:C601  16  16   SEC
82:C602  16  16   SBC $05
82:C604  16  16   CLC
82:C605  16  16   ADC #$0010
82:C608  16  16   TAX               ; X = dx plus 16, giving one through 30 inclusive.
82:C609  16  16   LDA $CCD0,X       ; Unaligned word load. High byte is always overwritten.
82:C60C  16  16   ORA #$FF00        ; Force $FF in the high byte. Every used low byte is negative as a signed byte.
82:C60F  16  16   CLC
82:C610  16  16   ADC $08
82:C612  16  16   STA $000A         ; Surface Y = segment Y plus the negative table value.
82:C615  16  16   LDA $0BB0
82:C618  16  16   CLC
82:C619  16  16   ADC #$0010
82:C61C  16  16   CLC
82:C61D  16  16   ADC $000E
82:C620  16  16   STA $0000         ; Foot test Y = player Y plus 16 plus the optional four.
82:C623  16  16   CMP $000A
82:C626  16  16   BCC $82:C645      ; Reject a foot above the surface.
82:C628  16  16   LDA $08
82:C62A  16  16   CLC
82:C62B  16  16   ADC #$0010
82:C62E  16  16   CMP $0000
82:C631  16  16   BCC $82:C645      ; Reject a foot below segment Y plus 16.
82:C633  16  16   LDA $000A
82:C636  16  16   SEC
82:C637  16  16   SBC #$000F
82:C63A  16  16   STA $0BB0         ; Snap to surface minus 15.
82:C63D  16  16   LDA #$0004
82:C640  16  16   TSB $0BD4         ; Set player contact bit two.
82:C643  16  16   TSB $2C           ; Mark support using word TSB. Z reports the previous bit's absence.
82:C645  16  16   SEP #$30          ; Every live path restores M8/X8. On support A low four and C set from the final subtraction for ordinary coordinates.
82:C647   8   8   RTS
```

### 82:C685

Right edge test.

```asm
; Source    M   X   Instruction       Interpretation
82:C685  16  16   LDA #$000A
82:C688  16  16   CLC
82:C689  16  16   ADC $0BAD         ; Player X plus ten.
82:C68C  16  16   SEC
82:C68D  16  16   SBC $05
82:C68F  16  16   CLC
82:C690  16  16   ADC #$0010
82:C693  16  16   CMP #$0020        ; Require dx plus 26 in the closed interval zero through 32.
82:C696  16  16   BEQ $82:C69B
82:C698  16  16   BCC $82:C69B
82:C69A  16  16   RTS               ; Outside, return the nonzero transformed coordinate.
```

### 82:C69B

Right edge accepted.

```asm
; Source    M   X   Instruction       Interpretation
82:C69B  16  16   LDA #$0000        ; Return Z set for dx from minus 26 through six.
82:C69E  16  16   RTS
```

### 82:C69F

Left edge test.

```asm
; Source    M   X   Instruction       Interpretation
82:C69F  16  16   LDA #$FFF6
82:C6A2  16  16   CLC
82:C6A3  16  16   ADC $0BAD         ; Player X minus ten.
82:C6A6  16  16   SEC
82:C6A7  16  16   SBC $05
82:C6A9  16  16   CLC
82:C6AA  16  16   ADC #$0010
82:C6AD  16  16   CMP #$0020        ; Require dx plus six in the same closed interval.
82:C6B0  16  16   BEQ $82:C6B5
82:C6B2  16  16   BCC $82:C6B5
82:C6B4  16  16   RTS               ; Outside, return Z clear.
```

### 82:C6B5

Left edge accepted.

```asm
; Source    M   X   Instruction       Interpretation
82:C6B5  16  16   LDA #$0000        ; Return Z set for dx from minus six through 26.
82:C6B8  16  16   RTS
```

### 82:C6B9

History reader in x1-event-14. The local flag survives these writes.

```asm
; Source    M   X   Instruction       Interpretation
82:C6B9   8   8   REP #$30
82:C6BB  16  16   LDA $0B
82:C6BD  16  16   AND #$00FF
82:C6C0  16  16   TAY
82:C6C1  16  16   LDX $0C
82:C6C3  16  16   LDA $0034,X
82:C6C6  16  16   SEC
82:C6C7  16  16   SBC $CCF0,Y       ; Subtract 80 through 560 bytes, selected by seven even subtype offsets.
82:C6CA  16  16   AND #$03FF        ; Mask the starting offset to ten bits.
82:C6CD  16  16   TAX
82:C6CE  16  16   LDA $7FD200,X
82:C6D2  16  16   STA $05           ; Replace current integer X.
82:C6D4  16  16   LDA $7FD202,X
82:C6D8  16  16   STA $08           ; Replace current integer Y.
82:C6DA  16  16   SEP #$20
82:C6DC   8  16   LDA $7FD204,X
82:C6E0   8  16   AND #$40
82:C6E2   8  16   STA $0000
82:C6E5   8  16   LDA $11
82:C6E7   8  16   AND #$3F
82:C6E9   8  16   ORA $0000
82:C6EC   8  16   STA $11           ; Apply sampled facing.
82:C6EE   8  16   LDY #$0012
82:C6F1   8  16   LDA $0B
82:C6F3   8  16   CMP #$0C
82:C6F5   8  16   BEQ $82:C6FA      ; Only the tail uses the larger selector base.
82:C6F7   8  16   LDY #$0009
82:C6FA   8  16   STY $0000
82:C6FD   8  16   LDA $7FD204,X
82:C701   8  16   AND #$3F
82:C703   8  16   CLC
82:C704   8  16   ADC $0000
82:C707   8  16   JSL $848F07       ; Select pose before moving a supported player.
82:C70B   8  16   SEP #$10
82:C70D   8   8   RTS
```

### 82:C70E

Shared integer displacement service in x1-actor-3d.

```asm
; Source    M   X   Instruction       Interpretation
82:C70E   8   8   PHP
82:C70F   8   8   REP #$20
82:C711  16   8   LDA $05
82:C713  16   8   SEC
82:C714  16   8   SBC $22           ; New X minus saved segment X.
82:C716  16   8   CLC
82:C717  16   8   ADC $0BAD
82:C71A  16   8   STA $0BAD         ; Apply after side correction.
82:C71D  16   8   LDA $08
82:C71F  16   8   SEC
82:C720  16   8   SBC $24           ; New Y minus saved segment Y.
82:C722  16   8   CLC
82:C723  16   8   ADC $0BB0
82:C726  16   8   STA $0BB0         ; Apply after the support snap.
82:C729  16   8   SEP #$20
82:C72B   8   8   PLP               ; Restore status.
```

### 82:C72C

Return to weapon descriptor setup.

```asm
; Source    M   X   Instruction       Interpretation
82:C72C   8   8   RTL               ; D and DBR unchanged.
```

## Sources

- `docs/parity/native-code/x1/x1-event-14.md`
- `docs/parity/native-code/x1/x1-actor-3d.md`
- `docs/parity/native-code/x1/x1-actor-lift-cannon.md`
- `docs/parity/native-code/x1/x1-service-849a24.md`
- `XSharp/Engine/Entities/PlayerSolidContacts.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `tools/parity/test_x1_control_transfers.py`

## Open questions

- Regression case. At equal X and stationary player Y five units above the segment, the right edge probe shifts the player one unit left. The top test then snaps to segment Y minus 31 and sets contact mask five. A history displacement of (+4,+3) moves the player to relative (+3,-28) from the old segment position. Compare zero HP and an unsupported side hit.
- PlayerSolidContacts.RefreshSolidContacts projects blocking sides and ignored sprites. That interface alone cannot describe the two ordered X probes, a position-dependent support surface and a carry by the newly sampled trajectory. The event-specific route is still unconfirmed in the X1 level loader reviewed by x1-event-14.
- Boundary tests call the resolver directly as well as through the follower. Some direct side and top limits fall outside the initial overlap rectangle for particular poses. Record actual player descriptors and map coordinates before assigning live reachability. This table and the event IDs are specific to X1.

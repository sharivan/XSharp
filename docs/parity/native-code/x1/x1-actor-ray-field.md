# X1 — Ray Field parent, beam and contact routing

The X1 USA 1.0 enemy directory selects ID $42 for the field and $43 for the allocated beam. The thirteen default stage streams contain thirteen type 3 parent rows and no child rows. Stage 7 has five, stage 9 four and stage 11 four. The beam collision helper accepts exact equality on both axes. A linked trip resets the parent. With bit 5 set it suppresses trap activation and attempts to spawn enemy $01 at (+48,-64) only if no other occupied enemy slot has that ID.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Parent ID $42 direct page | +$01 | 1 | Even byte offsets 0, 2, 4 and 6 select initialization, delay, charge and cooldown. Contact sends the parent back to phase 2. | `87:B808`, `87:B838`, `87:B882`, `87:B8A7`, `87:B8D5`, `87:B9B7` |
| Parent ID $42 direct page | +$03 | 1 | Unsigned countdown. Delay is 1 or 20, charge is 32 or 60 and cooldown is 50. A linked hit forcibly sets 1. | `87:B869`, `87:B870`, `87:B873`, `87:B88A`, `87:B891`, `87:B89D`, `87:B8A3`, `87:B8CF`, `87:B9BC` |
| Parent ID $42 direct page | +$0B | 1 | Placement flags. Bits 1 through 3 select the pattern, bit 4 extends the ordinary delay and bit 5 switches the child response. Bit 0 does not select a pattern. | `87:B846`, `87:B848`, `87:B84A`, `87:B863`, `87:B8D9`, `87:B8FD` |
| Parent ID $42 direct page | +$1A | 1 | One-shot extended charge request, consumed when entering charge after a trip. | `87:B842`, `87:B884`, `87:B893`, `87:B9BF` |
| Parent ID $42 direct page | +$1B | 1 | Adjacent trip byte, initialized to zero and set to one on a linked hit. No consumer established here. | `87:B844`, `87:B9C4` |
| Parent ID $42 direct page | +$1D | 1 | Current child kind, toggled between zero and one for pattern 4 before allocation. | `87:B84E`, `87:B858`, `87:B8BB`, `87:B902` |
| Parent ID $42 direct page | +$1E | 1 | Stable pattern index used for the two selector tables at $86:D205 and $86:D20A. | `87:B84C`, `87:B877`, `87:B8A9` |
| Parent ID $42 direct page | +$1F | 1 | Nonzero only for the alternating pattern among the reviewed initialization paths. | `87:B840`, `87:B856`, `87:B8B3` |
| Beam ID $43 direct page | +$01 | 1 | Even phase offsets 0 for initialization, 4 for growth and 2 for active contact. | `87:B91C`, `87:B97B`, `87:BA08` |
| Beam ID $43 direct page | +$0A | 1 | Normally ID $43. For bit 5 contact it temporarily becomes $01 and is restored before the count branch. | `87:B8F7`, `87:B9CF`, `84:A1E2`, `87:B9D7` |
| Beam ID $43 direct page | +$0B | 1 | Whole subtype copied at creation. Bit 5 selects an ID $01 enemy instead of broadcasting to traps. | `87:B8FF`, `87:B9C7`, `87:B9C9` |
| Beam ID $43 direct page | +$20 | 2 | Active bank $86 collision descriptor. Kind 2 switches this pointer for the horizontal-first probe. | `87:B953`, `87:B960`, `87:B968`, `87:B990`, `87:B9A1`, `84:9C0F` |
| Beam ID $43 direct page | +$33 | 1 | Child kind copied from parent +$1D, independent of the original pattern flags. | `87:B904`, `87:B948`, `87:B96C`, `87:B988` |
| Beam ID $43 direct page | +$34 | 1 | Lifetime loaded with 50. Its decrement precedes contact, so only the first 49 active updates can trigger. | `87:B977`, `87:B982` |
| Beam ID $43 direct page | +$35 | 2 | Raw parent slot address captured from D. A hit checks the current ID at that address, without an occupancy or generation check. | `87:B913`, `87:B914`, `87:B9AC`, `87:B9AE` |
| Beam ID $43 direct page | +$38 | 2 | New ID $01 slot address on successful special allocation. No later use by this beam was identified. | `87:BA41` |
| Beam ID $43 direct page | +$3A | 1 | Set on expiration or contact to skip the wrapper lifetime test after release. | `87:B940`, `87:B921`, `87:B9FB` |
| Beam ID $43 direct page | +$3B | 2 | Secondary horizontal descriptor pointer. Initialized for kind 2 and higher but read only for kind 2. | `87:B958`, `87:B98E` |
| Beam ID $43 direct page | +$3D | 1 | Growth countdown loaded with eight, reloaded on entering the active state. | `87:B97F`, `87:BA02`, `87:BA0C` |
| Bank $86 strip descriptors | $D20F and $D214 | 4 | The tested bytes are signed center offsets X and Y, then unsigned X and Y extents. Vertical is (0,0,3,40), horizontal (0,0,40,3). The fifth byte is not read by this comparison. | `87:B950`, `87:B955`, `84:9C4E`, `84:9C59`, `84:9C80`, `84:9CCE` |
| Enemy pool | $0E68 + 64 * index | 2 | Fifteen header words, ending at slot $11E8. Zero is free. The matching-ID search also suppresses self by comparing each slot with D. | `82:8323`, `82:8326`, `82:832D`, `82:8331`, `84:A1D8`, `84:A1F0`, `84:A1FD` |
| Absolute low WRAM | $0000 + Y | 2 | Scratch slot-address list. Y advances by two only for another occupied matching ID. The special creation helper reuses $0000 as a 48-pixel offset. | `84:A1E9`, `84:A1F3`, `84:A1F5`, `87:BA2A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D50D` | `46 D5` | `80` | `80:D546` | `80:D50C` | Prepare and dispatch each occupied slot. |
| `80:F977` | `11 FB` | `80` | `80:FB11` | `80:D55A` | ID $42 at $F8F3 plus twice its value resolves to the parent veneer. |
| `80:F979` | `16 FB` | `80` | `80:FB16` | `80:D55A` | ID $43 at $F8F3 plus twice its value resolves to the beam veneer. |
| `80:FB12` | `08 B8 87` | encoded | `87:B808` | `80:FB11` | Enter the parent in bank $87. |
| `80:FB17` | `1C B9 87` | encoded | `87:B91C` | `80:FB16` | Enter the beam in bank $87. |
| `87:B80E` | `B4 80 82` | encoded | `82:80B4` | `87:B80D` | Submit the parent for presentation. |
| `87:B812` | `6E 80 82` | encoded | `82:806E` | `87:B811` | Test the parent lifetime window. |
| `87:B818` | `87 83 82` | encoded | `82:8387` | `87:B817` | Rearm the original event and release the parent. |
| `87:B81C` | `24 B8` | `87` | `87:B824` | `87:B80A` | Parent phase 0 initializes the field. |
| `87:B81E` | `73 B8` | `87` | `87:B873` | `87:B80A` | Parent phase 2 counts the delay. |
| `87:B820` | `9D B8` | `87` | `87:B89D` | `87:B80A` | Parent phase 4 counts charge and attempts beam allocation. |
| `87:B822` | `CF B8` | `87` | `87:B8CF` | `87:B80A` | Parent phase 6 counts the cooldown. |
| `87:B85E` | `07 8F 84` | encoded | `84:8F07` | `87:B85D` | Initialize the parent presentation. |
| `87:B86C` | `72 B8` | `87` | `87:B872` | `87:B86B` | Return directly after choosing twenty updates. |
| `87:B87D` | `07 8F 84` | encoded | `84:8F07` | `87:B87C` | Select the charging animation. |
| `87:B88D` | `9C B8` | `87` | `87:B89C` | `87:B88C` | Return with a full 32-count charge. |
| `87:B896` | `9C B8` | `87` | `87:B89C` | `87:B895` | Return with a full 60-count charge. |
| `87:B899` | `EA 8E 84` | encoded | `84:8EEA` | `87:B898` | Advance an unchanged delay state. |
| `87:B8C1` | `07 8F 84` | encoded | `84:8F07` | `87:B8C0` | Restore parent idle animation. |
| `87:B8C5` | `ED B8` | `87` | `87:B8ED` | `87:B8C4` | Spawn a beam if an enemy slot is available. |
| `87:B8C8` | `CE B8` | `87` | `87:B8CE` | `87:B8C7` | Return without advancing the new cooldown. |
| `87:B8CB` | `EA 8E 84` | encoded | `84:8EEA` | `87:B8CA` | Advance an unchanged charging state. |
| `87:B8E2` | `E8 B8` | `87` | `87:B8E8` | `87:B8E1` | Advance after reloading the long delay. |
| `87:B8E9` | `EA 8E 84` | encoded | `84:8EEA` | `87:B8E8` | Advance parent animation in cooldown. |
| `87:B8F0` | `21 83 82` | encoded | `82:8321` | `87:B8EF` | Allocate the child in the same pool as ordinary enemies. |
| `87:B926` | `6E 80 82` | encoded | `82:806E` | `87:B925` | Test the beam lifetime window. |
| `87:B92C` | `98 83 82` | encoded | `82:8398` | `87:B92B` | Remove an out-of-range beam. |
| `87:B930` | `36 B9` | `87` | `87:B936` | `87:B91E` | Beam phase 0 initializes the beam. |
| `87:B932` | `82 B9` | `87` | `87:B982` | `87:B91E` | Beam phase 2 checks lifetime and contact. |
| `87:B934` | `02 BA` | `87` | `87:BA02` | `87:B91E` | Beam phase 4 handles growth. |
| `87:B937` | `7D 82 82` | encoded | `82:827D` | `87:B936` | Common initialization for a new beam. |
| `87:B95B` | `6A B9` | `87` | `87:B96A` | `87:B95A` | Continue after installing both pointers. |
| `87:B963` | `6A B9` | `87` | `87:B96A` | `87:B962` | Single vertical probe joins the shared tail. |
| `87:B972` | `07 8F 84` | encoded | `84:8F07` | `87:B971` | Apply the kind-specific selection. |
| `87:B996` | `0E 9C 84` | encoded | `84:9C0E` | `87:B995` | Probe the horizontal strip first for kind 2. |
| `87:B99C` | `AC B9` | `87` | `87:B9AC` | `87:B99B` | Proceed with a single hit even if both strips overlap. |
| `87:B9A7` | `0E 9C 84` | encoded | `84:9C0E` | `87:B9A6` | Probe the primary strip against the player. |
| `87:B9D2` | `D0 A1 84` | encoded | `84:A1D0` | `87:B9D1` | Count candidates after temporarily changing the beam ID. |
| `87:B9DF` | `17 BA` | `87` | `87:BA17` | `87:B9DE` | Attempt the bit-5 response. |
| `87:B9E2` | `E7 B9` | `87` | `87:B9E7` | `87:B9E1` | Join beam cleanup after the special response. |
| `87:B9E5` | `44 BA` | `87` | `87:BA44` | `87:B9E4` | Notify the Ray Trap controller family after ordinary contact. |
| `87:B9EA` | `F9 B9` | `87` | `87:B9F9` | `87:B9E9` | Release a triggered beam. |
| `87:B9EF` | `EA 8E 84` | encoded | `84:8EEA` | `87:B9EE` | Advance the active beam animation. |
| `87:B9F3` | `B4 80 82` | encoded | `82:80B4` | `87:B9F2` | Submit a surviving active beam. |
| `87:B9F7` | `01 BA` | `87` | `87:BA01` | `87:B9F6` | Skip the release on a miss. |
| `87:B9FE` | `98 83 82` | encoded | `82:8398` | `87:B9FD` | Release the child without rearming an event link. |
| `87:BA0F` | `EA 8E 84` | encoded | `84:8EEA` | `87:BA0E` | Advance the growing beam animation. |
| `87:BA13` | `B4 80 82` | encoded | `82:80B4` | `87:BA12` | Present the beam while it grows. |
| `87:BA18` | `21 83 82` | encoded | `82:8321` | `87:BA17` | Find a free record within the same fifteen enemy slots. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D500

Traverse the normal enemy pool in ascending address order.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20          ; The incoming widths do not affect decoding before REP sets word A and SEP sets both to byte mode.
80:D502  16   8   LDA #$0E68
80:D505  16   8   TCD               ; Start with slot $0E68 as direct page.
80:D506  16   8   SEP #$30
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; An empty status byte skips dispatch.
80:D50C   8   8   JSR $D546         ; The test occurs per slot as the loop advances. A new child placed later in the pool can initialize in this same normal pass. A lower slot has already been visited.
80:D50F   8   8   REP #$21          ; Widen A and clear carry before stepping from the current direct page.
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505      ; Visit every $40-byte slot below $1228.
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D546

Save the current integer position for the ordinary update.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Copy X from +5 to +$22.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Copy Y from +8 to +$24.
80:D550  16   8   SEP #$20          ; Return to byte A. The loop already selected byte indexes.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear bit 7 at +$0E before the indexed jump.
```

### 80:D556

Dispatch by the normal enemy ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D556   8   8   LDA $0A           ; Read ID as a byte from the actor direct page.
80:D558   8   8   ASL A             ; Double the ID to select a two-byte directory entry.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Jump within bank $80 through the indexed word.
```

### 80:FB11

Enter the parent controller.

```asm
; Source    M   X   Instruction       Interpretation
80:FB11   8   8   JSL $87B808       ; Keep the actor direct page and DB while switching program bank. RTS after the long call is width independent.
80:FB15   8   8   RTS
```

### 80:FB16

Enter the beam controller.

```asm
; Source    M   X   Instruction       Interpretation
80:FB16   8   8   JSL $87B91C       ; Keep the actor direct page and DB while switching program bank. RTS after the long call is width independent.
80:FB1A   8   8   RTS
```

### 82:8321

Scan for the first free enemy slot.

```asm
; Source    M   X   Instruction       Interpretation
82:8321   8   8   REP #$30          ; Force word registers independently of the incoming widths.
82:8323  16  16   LDX #$0E68
82:8326  16  16   LDA $0000,X
82:8329  16  16   BEQ $82:833B      ; A zero header word selects the current address.
82:832B  16  16   TXA
82:832C  16  16   CLC
82:832D  16  16   ADC #$0040        ; Advance by one 64-byte record.
82:8330  16  16   TAX
82:8331  16  16   CPX #$1228
82:8334  16  16   BCC $82:8326      ; Stop before $1228.
82:8336  16  16   SEP #$20
82:8338   8  16   LDA #$01          ; A failed search sets A to 1 and clears Z.
82:833A   8  16   RTL
```

### 82:833B

Report allocation success.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z while retaining 16-bit X. The caller initializes this free header.
82:833D   8  16   RTL
```

### 84:9C0E

Require a beam hitbox pointer.

```asm
; Source    M   X   Instruction       Interpretation
84:9C0E   8  16   PHY
84:9C0F   8  16   LDY $20           ; Y reads the active strip pointer selected by the beam.
84:9C11   8  16   BNE $84:9C16      ; Skip the carry-clear exit only for a nonzero pointer.
84:9C13   8  16   PLY
84:9C14   8  16   CLC               ; Missing strip means no hit.
84:9C15   8  16   RTL
```

### 84:9C16

Require a player hitbox pointer.

```asm
; Source    M   X   Instruction       Interpretation
84:9C16   8  16   LDY $0020,X       ; X is the supplied player base $0BA8.
84:9C19   8  16   BNE $84:9C1E      ; A nonzero player descriptor permits the geometric test.
84:9C1B   8  16   PLY
84:9C1C   8  16   CLC               ; Missing player descriptor also returns carry clear.
84:9C1D   8  16   RTL
```

### 84:9C1E

Test horizontal separation using inclusive integer extents.

```asm
; Source    M   X   Instruction       Interpretation
84:9C1E   8  16   REP #$20
84:9C20  16  16   PHX
84:9C21  16  16   LDA $0005,X
84:9C24  16  16   STA $0004         ; Save player integer X at absolute $0004.
84:9C27  16  16   LDA $0008,X
84:9C2A  16  16   STA $0006         ; Save player integer Y at $0006.
84:9C2D  16  16   LDA $05
84:9C2F  16  16   STA $000C         ; Save beam integer X at $000C.
84:9C32  16  16   LDA $08
84:9C34  16  16   STA $000E         ; Save beam integer Y at $000E.
84:9C37  16  16   SEP #$20
84:9C39   8  16   LDA $0011,X
84:9C3C   8  16   STA $0008         ; Save the player flags at $0008 for the X offset sign.
84:9C3F   8  16   LDA $11
84:9C41   8  16   STA $0009         ; Save beam flags at $0009.
84:9C44   8  16   LDY $0020,X
84:9C47   8  16   LDX $20           ; X now indexes the beam descriptor, Y the player descriptor.
84:9C49   8  16   PHD
84:9C4A   8  16   PEA $0000
84:9C4D   8  16   PLD               ; Use direct page zero for collision scratch.
84:9C4E   8  16   LDA $0002,X
84:9C51   8  16   CLC
84:9C52   8  16   ADC $0002,Y
84:9C55   8  16   STA $00           ; Sum the two byte horizontal extents at descriptor +2. The following clear zero-extends their byte sum.
84:9C57   8  16   STZ $01
84:9C59   8  16   LDA $0003,X
84:9C5C   8  16   CLC
84:9C5D   8  16   ADC $0003,Y
84:9C60   8  16   STA $02           ; Build the vertical extent sum from descriptor +3 in the same way.
84:9C62   8  16   STZ $03
84:9C64   8  16   REP #$21          ; Select word A and clear carry for the upcoming horizontal offset addition.
84:9C66  16  16   LDA $0000,Y
84:9C69  16  16   AND #$00FF
84:9C6C  16  16   BIT #$0080
84:9C6F  16  16   BEQ $84:9C74      ; Sign-extend the player X offset byte.
84:9C71  16  16   ORA #$FF00
84:9C74  16  16   BIT $07
84:9C76  16  16   BVC $84:9C7C      ; The word BIT at $07 puts player flag bit 6 into V. If set, negate the signed X offset.
84:9C78  16  16   EOR #$FFFF
84:9C7B  16  16   INC A
84:9C7C  16  16   STA $0A           ; Keep this adjusted player offset at scratch +$0A.
84:9C7E  16  16   STZ $10
84:9C80  16  16   LDA $0000,X
84:9C83  16  16   AND #$00FF
84:9C86  16  16   BIT #$0080
84:9C89  16  16   BEQ $84:9C8E      ; Sign-extend the beam X offset, zero for either field strip.
84:9C8B  16  16   ORA #$FF00
84:9C8E  16  16   BIT $08
84:9C90  16  16   BVC $84:9C96      ; Apply the matching bit 6 test to the beam flags.
84:9C92  16  16   EOR #$FFFF
84:9C95  16  16   INC A
84:9C96  16  16   ADC $0C           ; Add the beam X coordinate, then subtract player X and its adjusted offset.
84:9C98  16  16   SEC
84:9C99  16  16   SBC $04
84:9C9B  16  16   SEC
84:9C9C  16  16   SBC $0A
84:9C9E  16  16   BPL $84:9CA6      ; Keep a nonnegative difference. A negative difference sets a direction marker and is negated.
84:9CA0  16  16   DEC $10
84:9CA2  16  16   EOR #$FFFF
84:9CA5  16  16   INC A
84:9CA6  16  16   STA $04           ; Save absolute horizontal separation.
84:9CA8  16  16   LDA $00
84:9CAA  16  16   SEC
84:9CAB  16  16   SBC $04           ; Carry is set when summed horizontal extents are at least this separation, including equality.
84:9CAD  16  16   INC A             ; Increment the returned penetration without changing carry.
84:9CAE  16  16   STA $04
84:9CB0  16  16   BIT $0F
84:9CB2  16  16   BMI $84:9CB8      ; Choose the sign of the returned penetration from the saved direction.
84:9CB4  16  16   EOR #$FFFF
84:9CB7  16  16   INC A
84:9CB8  16  16   STA $00
84:9CBA  16  16   BCC $84:9D01      ; The carry from $84:9CAB survives the sign conversion. A gap on X skips the vertical test.
```

### 84:9CBC

Use the same inclusive test on Y and return its carry.

```asm
; Source    M   X   Instruction       Interpretation
84:9CBC  16  16   LDA $0001,Y
84:9CBF  16  16   AND #$00FF
84:9CC2  16  16   BIT #$0080
84:9CC5  16  16   BEQ $84:9CCA      ; Sign-extend the player vertical offset without the X facing adjustment.
84:9CC7  16  16   ORA #$FF00
84:9CCA  16  16   STA $0A           ; Save it at scratch +$0A.
84:9CCC  16  16   STZ $10
84:9CCE  16  16   LDA $0001,X
84:9CD1  16  16   AND #$00FF
84:9CD4  16  16   BIT #$0080
84:9CD7  16  16   BEQ $84:9CDC      ; Sign-extend the beam vertical offset.
84:9CD9  16  16   ORA #$FF00
84:9CDC  16  16   CLC
84:9CDD  16  16   ADC $0E           ; Add the beam Y coordinate and subtract player Y and its vertical offset.
84:9CDF  16  16   SEC
84:9CE0  16  16   SBC $06
84:9CE2  16  16   SEC
84:9CE3  16  16   SBC $0A
84:9CE5  16  16   BPL $84:9CED      ; If negative, mark the direction and take the absolute value.
84:9CE7  16  16   DEC $10
84:9CE9  16  16   EOR #$FFFF
84:9CEC  16  16   INC A
84:9CED  16  16   STA $06           ; Save absolute vertical separation.
84:9CEF  16  16   LDA $02
84:9CF1  16  16   SEC
84:9CF2  16  16   SBC $06           ; A separation equal to summed vertical extents succeeds. Subsequent instructions preserve carry.
84:9CF4  16  16   INC A
84:9CF5  16  16   STA $06
84:9CF7  16  16   BIT $0F
84:9CF9  16  16   BMI $84:9CFF      ; Choose the sign of the reported penetration using the direction marker.
84:9CFB  16  16   EOR #$FFFF
84:9CFE  16  16   INC A
84:9CFF  16  16   STA $02           ; Store signed vertical penetration. The field controller branches on carry alone.
84:9D01  16  16   SEP #$20          ; A horizontal miss also joins here with carry clear. Restore byte A without changing carry.
```

### 84:9D03

Return the contact result with original pointers.

```asm
; Source    M   X   Instruction       Interpretation
84:9D03   8  16   PLD               ; Restore the beam direct page and both word indexes. Carry still identifies overlap.
84:9D04   8  16   PLX
84:9D05   8  16   PLY
84:9D06   8  16   RTL
```

### 84:A1D0

Build a list of occupied enemy slots sharing the temporary ID.

```asm
; Source    M   X   Instruction       Interpretation
84:A1D0   8  16   REP #$30
84:A1D2  16  16   LDY #$0000        ; Clear Y as a word byte offset.
84:A1D5  16  16   LDX #$0E68        ; Begin at enemy slot $0E68.
84:A1D8  16  16   LDA $0000,X
84:A1DB  16  16   BEQ $84:A1F7      ; Skip a zero first word.
84:A1DD  16  16   SEP #$20
84:A1DF   8  16   LDA $000A,X
84:A1E2   8  16   CMP $0A           ; Compare candidate ID with the current beam ID, temporarily $01.
84:A1E4   8  16   REP #$20
84:A1E6  16  16   BNE $84:A1F7      ; Discard nonmatching slots. REP before this branch leaves Z intact.
84:A1E8  16  16   TXA
84:A1E9  16  16   STA $0000,Y       ; Write the candidate address to absolute scratch at offset Y, including a possible self-match.
84:A1EC  16  16   TDC
84:A1ED  16  16   STA $002C         ; Keep the current direct-page base at $002C for self exclusion.
84:A1F0  16  16   CPX $002C
84:A1F3  16  16   BEQ $84:A1F7      ; Self does not advance the cursor, so it cannot suppress the special response.
84:A1F5  16  16   INY               ; Two increments count a word per other matching slot.
84:A1F6  16  16   INY
84:A1F7  16  16   TXA
84:A1F8  16  16   CLC
84:A1F9  16  16   ADC #$0040        ; Advance $40 bytes.
84:A1FC  16  16   TAX
84:A1FD  16  16   CMP #$1228
84:A200  16  16   BCC $84:A1D8      ; Repeat for the fifteen headers through $11E8.
```

### 84:A202

Return the match-list size in byte Y.

```asm
; Source    M   X   Instruction       Interpretation
84:A202  16  16   SEP #$30          ; SEP narrows A and both indexes. The count fits in a byte for this pool.
84:A204   8   8   RTL
```

### 87:B808

Update the field before presentation and distance retirement.

```asm
; Source    M   X   Instruction       Interpretation
87:B808   8   8   LDX $01           ; Phase is already an even byte offset.
87:B80A   8   8   JSR ($B81C,X)     ; Dispatch by the four bank $87 handler words.
87:B80D   8   8   JSL $8280B4       ; Submit the parent after its state transition.
87:B811   8   8   JSL $82806E       ; Keep the marker within [scroll X - 64, scroll X + 320) and [scroll Y - 64, scroll Y + 288).
87:B815   8   8   BCC $87:B81B      ; Keep the parent on carry clear.
87:B817   8   8   JML $828387       ; Otherwise rearm its event and release the parent slot.
```

### 87:B81B

Keep an in-range parent.

```asm
; Source    M   X   Instruction       Interpretation
87:B81B   8   8   RTL               ; Return without modifying the linked placement.
```

### 87:B824

Initialize the field and choose the initial delay.

```asm
; Source    M   X   Instruction       Interpretation
87:B824   8   8   LDA #$73
87:B826   8   8   STA $16           ; Initialize the parent presentation selector directly.
87:B828   8   8   LDX #$67
87:B82A   8   8   LDA $7F8200,X
87:B82E   8   8   STA $18           ; Read the shared placement bytes for resource $67.
87:B830   8   8   LDA $7F8300,X
87:B834   8   8   STA $11           ; Store the matching flags.
87:B836   8   8   LDA #$02
87:B838   8   8   STA $01           ; Start in phase 2.
87:B83A   8   8   LDA #$06
87:B83C   8   8   STA $12
87:B83E   8   8   INC $30
87:B840   8   8   STZ $1F           ; Clear the alternation flag.
87:B842   8   8   STZ $1A           ; Clear the one-shot long-charge request.
87:B844   8   8   STZ $1B           ; Clear the neighboring trip flag.
87:B846   8   8   LDA $0B
87:B848   8   8   AND #$0F
87:B84A   8   8   LSR A             ; Use bits 1 through 3 of the low nibble. Bit 0 drops out.
87:B84B   8   8   TAX
87:B84C   8   8   STX $1E           ; Keep the original pattern index.
87:B84E   8   8   STX $1D           ; Use the same value as the first candidate beam kind.
87:B850   8   8   CPX #$04
87:B852   8   8   BNE $87:B85A      ; Pattern 4 alone enables alternation.
87:B854   8   8   LDA #$01
87:B856   8   8   STA $1F           ; Mark alternating mode and seed kind 1. The toggle occurs before allocation, so the first attempted kind is 0.
87:B858   8   8   STA $1D
87:B85A   8   8   LDA $D205,X       ; Select the idle animation byte from DB=$86 using the pattern rather than the toggled kind.
87:B85D   8   8   JSL $848F07       ; Install the idle selection.
87:B861   8   8   LDA $0B
87:B863   8   8   AND #$10
87:B865   8   8   BEQ $87:B86E      ; Subtype bit 4 clear selects one update.
87:B867   8   8   LDA #$14
87:B869   8   8   STA $03           ; A set bit selects twenty updates.
87:B86B   8   8   JMP $B872         ; Return before any countdown decrement.
```

### 87:B86E

Initialize the short delay.

```asm
; Source    M   X   Instruction       Interpretation
87:B86E   8   8   LDA #$01
87:B870   8   8   STA $03           ; Wait one dispatch before entering the charge phase.
87:B872   8   8   RTS
```

### 87:B873

Enter the charge phase after the delay.

```asm
; Source    M   X   Instruction       Interpretation
87:B873   8   8   DEC $03
87:B875   8   8   BNE $87:B898      ; While nonzero, advance the current animation only.
87:B877   8   8   LDX $1E
87:B879   8   8   LDA $D20A,X       ; Use the unchanged pattern to select from the charge table.
87:B87C   8   8   JSL $848F07       ; Install the charge selection.
87:B880   8   8   LDA #$04
87:B882   8   8   STA $01           ; Advance to phase 4.
87:B884   8   8   LDA $1A
87:B886   8   8   BNE $87:B88F      ; A successful contact requested an extended cycle.
87:B888   8   8   LDA #$20
87:B88A   8   8   STA $03           ; Standard charge takes 32 subsequent parent dispatches.
87:B88C   8   8   JMP $B89C         ; Skip animation advancement on this transition.
```

### 87:B88F

Consume a one-shot extended charge.

```asm
; Source    M   X   Instruction       Interpretation
87:B88F   8   8   LDA #$3C
87:B891   8   8   STA $03           ; Set the countdown to 60.
87:B893   8   8   STZ $1A           ; Consume the flag before returning.
87:B895   8   8   JMP $B89C         ; No charge decrement on the transition update.
```

### 87:B898

Continue the delay.

```asm
; Source    M   X   Instruction       Interpretation
87:B898   8   8   JSL $848EEA       ; Advance the animation while waiting.
87:B89C   8   8   RTS
```

### 87:B89D

Commit the cooldown and attempt a beam spawn.

```asm
; Source    M   X   Instruction       Interpretation
87:B89D   8   8   DEC $03
87:B89F   8   8   BNE $87:B8CA      ; A remaining charge advances the animation and returns.
87:B8A1   8   8   LDA #$32
87:B8A3   8   8   STA $03           ; Load 50 before trying to find a child slot.
87:B8A5   8   8   LDA #$06
87:B8A7   8   8   STA $01           ; Enter cooldown even if the allocation fails.
87:B8A9   8   8   LDX $1E
87:B8AB   8   8   CPX #$02
87:B8AD   8   8   BNE $87:B8B3      ; Pattern 2 alone writes 1 to +$02. No use of that byte was found in this controller.
87:B8AF   8   8   LDA #$01
87:B8B1   8   8   STA $02
87:B8B3   8   8   LDA $1F
87:B8B5   8   8   BEQ $87:B8BD      ; A nonalternating pattern keeps the initialized beam kind.
87:B8B7   8   8   LDA $1D
87:B8B9   8   8   EOR #$01
87:B8BB   8   8   STA $1D           ; Toggle kind 0 or 1 even if a full pool will prevent creation.
87:B8BD   8   8   LDA $D205,X       ; Select the idle byte by original pattern.
87:B8C0   8   8   JSL $848F07       ; Install the idle selection.
87:B8C4   8   8   JSR $B8ED         ; Try to allocate using the toggled kind.
87:B8C7   8   8   JMP $B8CE         ; Do not decrement the cooldown on this dispatch.
```

### 87:B8CA

Continue charging.

```asm
; Source    M   X   Instruction       Interpretation
87:B8CA   8   8   JSL $848EEA       ; Advance the animation while the charge countdown is nonzero.
87:B8CE   8   8   RTS
```

### 87:B8CF

End the cooldown and reapply the subtype delay.

```asm
; Source    M   X   Instruction       Interpretation
87:B8CF   8   8   DEC $03
87:B8D1   8   8   BNE $87:B8E8      ; A nonzero countdown jumps directly to animation advancement.
87:B8D3   8   8   LDA #$02
87:B8D5   8   8   STA $01           ; Return to phase 2.
87:B8D7   8   8   LDA $0B
87:B8D9   8   8   AND #$10
87:B8DB   8   8   BEQ $87:B8E4      ; If bit 4 is clear, load one again.
87:B8DD   8   8   LDA #$14
87:B8DF   8   8   STA $03           ; Otherwise wait twenty updates before the next charge.
87:B8E1   8   8   JMP $B8E8         ; Unlike entry to charge and cooldown, this transition still advances the animation.
```

### 87:B8E4

Finish a cooldown update.

```asm
; Source    M   X   Instruction       Interpretation
87:B8E4   8   8   LDA #$01
87:B8E6   8   8   STA $03           ; Reload the short delay.
87:B8E8   8   8   JSL $848EEA       ; Advance animation on every cooldown dispatch.
87:B8EC   8   8   RTS
```

### 87:B8ED

Allocate and link the beam in the enemy pool.

```asm
; Source    M   X   Instruction       Interpretation
87:B8ED   8   8   REP #$10
87:B8EF   8  16   JSL $828321       ; Search for the first free 64-byte enemy record.
87:B8F3   8  16   BNE $87:B919      ; On failure restore byte indexes and return with no child.
87:B8F5   8  16   LDA #$43
87:B8F7   8  16   STA $000A,X       ; Write child ID $43.
87:B8FA   8  16   INC $0000,X       ; Activate the free header.
87:B8FD   8  16   LDA $0B
87:B8FF   8  16   STA $000B,X       ; Copy the entire subtype, including the bit 5 response selector.
87:B902   8  16   LDA $1D
87:B904   8  16   STA $0033,X       ; Copy the current beam kind independently of the subtype.
87:B907   8  16   REP #$20
87:B909  16  16   LDA $05
87:B90B  16  16   STA $0005,X       ; Copy integer X without copying the fractional byte.
87:B90E  16  16   LDA $08
87:B910  16  16   STA $0008,X       ; Copy integer Y.
87:B913  16  16   TDC
87:B914  16  16   STA $0035,X       ; Save the parent direct-page base as a word in the child. No reciprocal child pointer is installed here.
87:B917  16  16   SEP #$20
87:B919   8  16   SEP #$10          ; Restore byte indexes for either outcome.
87:B91B   8   8   RTS
```

### 87:B91C

Check beam completion before distance retirement.

```asm
; Source    M   X   Instruction       Interpretation
87:B91C   8   8   LDX $01           ; Read the phase offset from the child slot.
87:B91E   8   8   JSR ($B930,X)     ; Dispatch through three words in program bank $87. The beam has a different phase order from its parent.
87:B921   8   8   LDA $3A
87:B923   8   8   BNE $87:B92F      ; When the child was already released, bypass the distance check.
87:B925   8   8   JSL $82806E       ; Apply the same distance window to this beam, independently of parent retirement.
87:B929   8   8   BCC $87:B92F      ; Carry clear keeps the beam.
87:B92B   8   8   JSL $828398       ; An outside beam is released without signaling a trip or rearming a placement.
```

### 87:B92F

Return to the beam veneer.

```asm
; Source    M   X   Instruction       Interpretation
87:B92F   8   8   RTL               ; Return to the beam veneer after either survival or removal.
```

### 87:B936

Initialize the beam and choose its probe pointers.

```asm
; Source    M   X   Instruction       Interpretation
87:B936   8   8   JSL $82827D       ; Initialize the newly allocated actor.
87:B93A   8   8   LDA #$01
87:B93C   8   8   STA $27           ; Write one to the local byte at +$27.
87:B93E   8   8   INC $30
87:B940   8   8   STZ $3A           ; Clear the completion byte checked by the wrapper.
87:B942   8   8   LDA #$06
87:B944   8   8   STA $12           ; Set the local control byte to $06.
87:B946   8   8   REP #$10
87:B948   8  16   LDA $33
87:B94A   8  16   BEQ $87:B95D      ; Kind 0 gets only the vertical probe.
87:B94C   8  16   CMP #$01
87:B94E   8  16   BEQ $87:B965      ; Kind 1 gets only the horizontal probe.
87:B950   8  16   LDX #$D20F
87:B953   8  16   STX $20           ; For all other kinds use vertical as the primary probe.
87:B955   8  16   LDX #$D214
87:B958   8  16   STX $3B           ; Save a second horizontal pointer. Only kind 2 will test it in the active routine.
87:B95A   8  16   JMP $B96A         ; Continue with the shared initialization tail.
```

### 87:B95D

Install the single vertical strip.

```asm
; Source    M   X   Instruction       Interpretation
87:B95D   8  16   LDX #$D20F
87:B960   8  16   STX $20           ; Store the $D20F pointer in the primary collision field.
87:B962   8  16   JMP $B96A         ; Join the initialization tail.
```

### 87:B965

Install the single horizontal strip.

```asm
; Source    M   X   Instruction       Interpretation
87:B965   8  16   LDX #$D214
87:B968   8  16   STX $20           ; Store $D214 directly in the primary collision field.
```

### 87:B96A

Start the beam in its growth phase.

```asm
; Source    M   X   Instruction       Interpretation
87:B96A   8  16   SEP #$10          ; Narrow indexes before using the byte kind and calling the selector service.
87:B96C   8   8   LDX $33
87:B96E   8   8   LDA $D21E,X       ; Select a byte from the bank $86 table by kind.
87:B971   8   8   JSL $848F07       ; Apply the selected animation.
87:B975   8   8   LDA #$32
87:B977   8   8   STA $34           ; Initialize the active lifetime to 50. Growth does not decrement it.
87:B979   8   8   LDA #$04
87:B97B   8   8   STA $01           ; Phase 4 is growth.
87:B97D   8   8   LDA #$08
87:B97F   8   8   STA $3D           ; Load eight growth updates.
87:B981   8   8   RTS
```

### 87:B982

Expire before testing the player and probe kind 2 horizontally first.

```asm
; Source    M   X   Instruction       Interpretation
87:B982   8   8   DEC $34
87:B984   8   8   BEQ $87:B9F9      ; A zero result after decrement goes directly to completion. Starting from 50 leaves 49 potential probe updates.
87:B986   8   8   REP #$10
87:B988   8  16   LDA $33
87:B98A   8  16   CMP #$02
87:B98C   8  16   BNE $87:B9A3      ; Every kind except exactly 2 goes straight to the primary probe. Kind 3 keeps its vertical primary despite having a secondary pointer.
87:B98E   8  16   LDX $3B
87:B990   8  16   STX $20           ; Temporarily make the horizontal pointer primary.
87:B992   8  16   LDX #$0BA8
87:B995   8  16   JSL $849C0E       ; Test against the player slot at $0BA8.
87:B999   8  16   BCC $87:B99E      ; An unsuccessful horizontal test must restore the vertical pointer before probing again.
87:B99B   8  16   JMP $B9AC         ; A successful horizontal test skips the vertical test and enters the shared hit path.
```

### 87:B99E

Test the primary strip.

```asm
; Source    M   X   Instruction       Interpretation
87:B99E   8  16   LDX #$D20F
87:B9A1   8  16   STX $20           ; Restore the vertical probe after a kind 2 horizontal miss.
87:B9A3   8  16   LDX #$0BA8        ; Single-strip kinds enter here with their initialized primary pointer.
87:B9A6   8  16   JSL $849C0E       ; Compare the active strip with the player.
87:B9AA   8  16   BCC $87:B9EC      ; Carry clear retains the beam and advances presentation, subject to the wrapper distance test.
```

### 87:B9AC

Validate the linked parent and route a successful contact.

```asm
; Source    M   X   Instruction       Interpretation
87:B9AC   8  16   LDX $35           ; Read the parent slot pointer from the beam.
87:B9AE   8  16   LDA $000A,X
87:B9B1   8  16   CMP #$42
87:B9B3   8  16   BNE $87:B9E7      ; Require the actor ID at parent +$0A to be $42. A mismatch still removes the beam. No slot generation is compared here.
87:B9B5   8  16   LDA #$02
87:B9B7   8  16   STA $0001,X       ; Reset the parent to phase 2.
87:B9BA   8  16   LDA #$01
87:B9BC   8  16   STA $0003,X       ; Set its countdown to one.
87:B9BF   8  16   STA $001A,X       ; Request the extended charge.
87:B9C2   8  16   LDA #$01
87:B9C4   8  16   STA $001B,X       ; Set the neighboring parent flag before selecting either contact response.
87:B9C7   8  16   LDA $0B
87:B9C9   8  16   AND #$20          ; Mask subtype bit 5 of the beam.
87:B9CB   8  16   BEQ $87:B9E4      ; A clear bit follows the trap broadcast call.
87:B9CD   8  16   LDA #$01
87:B9CF   8  16   STA $0A           ; Temporarily replace the beam ID with $01 for the count helper.
87:B9D1   8  16   JSL $84A1D0       ; Collect other slots matching the temporary ID. The helper returns with byte indexes.
```

### 87:B9D5

Create an ID $01 enemy only when no other matching slot exists.

```asm
; Source    M   X   Instruction       Interpretation
87:B9D5   8   8   LDA #$43
87:B9D7   8   8   STA $0A           ; Restore $43 before testing the count.
87:B9D9   8   8   TYA               ; The helper narrows both registers before returning. Y counts bytes, two for each other active ID $01.
87:B9DA   8   8   CMP #$02
87:B9DC   8   8   BPL $87:B9E7      ; Y ranges from 0 to 28 for a linked beam. CMP #2 followed by BPL skips allocation if there is at least one other match.
87:B9DE   8   8   JSR $BA17         ; Try the special creation path.
```

### 87:B9E1

Join cleanup after the allocator returns.

```asm
; Source    M   X   Instruction       Interpretation
87:B9E1   8  16   JMP $B9E7         ; A successful allocation and a full pool both bypass the ordinary trap broadcast. The allocator leaves word indexes.
```

### 87:B9E4

Route ordinary contact to the trap broadcast.

```asm
; Source    M   X   Instruction       Interpretation
87:B9E4   8  16   JSR $BA44         ; Call the trap activation loop only with bit 5 clear and a matching parent.
87:B9E7   8  16   SEP #$10          ; All contact paths force byte indexes before release. The existing-ID shortcut can arrive with byte indexes already.
87:B9E9   8   8   JMP $B9F9         ; Use the same completion path as lifetime expiration.
```

### 87:B9EC

Keep the beam active after a miss.

```asm
; Source    M   X   Instruction       Interpretation
87:B9EC   8  16   SEP #$10
87:B9EE   8   8   JSL $848EEA       ; Advance animation only when the active test misses.
87:B9F2   8   8   JSL $8280B4       ; Submit the active beam for presentation.
87:B9F6   8   8   JMP $BA01         ; Return without setting the completion flag.
```

### 87:B9F9

Retire the beam after a hit or expiration.

```asm
; Source    M   X   Instruction       Interpretation
87:B9F9   8   8   LDA #$01
87:B9FB   8   8   STA $3A           ; Mark the dispatch complete so the wrapper skips the distance check.
87:B9FD   8   8   JSL $828398       ; Direct release clears words +0, +2, +$0E without touching the event link or completion byte.
```

### 87:BA01

Return from the active phase.

```asm
; Source    M   X   Instruction       Interpretation
87:BA01   8   8   RTS               ; The direct $82:8398 path leaves the byte indexes unchanged. It skips the index-widening setup of $82:8387.
```

### 87:BA02

Count eight growth updates before allowing probes.

```asm
; Source    M   X   Instruction       Interpretation
87:BA02   8   8   DEC $3D
87:BA04   8   8   BNE $87:BA0E      ; While the countdown is nonzero, skip the transition.
87:BA06   8   8   LDA #$02
87:BA08   8   8   STA $01           ; Switch to phase 2 without calling the active test in this update.
87:BA0A   8   8   LDA #$08
87:BA0C   8   8   STA $3D           ; Reload +$3D to eight. The active routine uses a different byte.
87:BA0E   8   8   JSL $848EEA       ; Advance animation even on the transition update.
87:BA12   8   8   JSL $8280B4       ; Submit the presentation request.
87:BA16   8   8   RTS
```

### 87:BA17

Try to reserve an ordinary enemy slot.

```asm
; Source    M   X   Instruction       Interpretation
87:BA17   8   8   JSL $828321       ; The allocator returns X16 with the slot address and sets Z for success.
```

### 87:BA1B

Create an ID $01 enemy offset from the beam.

```asm
; Source    M   X   Instruction       Interpretation
87:BA1B   8  16   BNE $87:BA43      ; An exhausted pool returns immediately. The beam is still removed.
87:BA1D   8  16   LDA #$01
87:BA1F   8  16   STA $000A,X       ; Set ID $01 without explicitly assigning a subtype here.
87:BA22   8  16   INC $0000,X       ; Increment the empty slot status to 1.
87:BA25   8  16   REP #$20
87:BA27  16  16   LDA #$0030
87:BA2A  16  16   STA $0000         ; Store a horizontal offset of 48 in absolute scratch.
87:BA2D  16  16   LDA $05
87:BA2F  16  16   CLC
87:BA30  16  16   ADC $0000
87:BA33  16  16   STA $0005,X       ; Write the new integer X at beam X plus 48.
87:BA36  16  16   LDA $08
87:BA38  16  16   SEC
87:BA39  16  16   SBC #$0040
87:BA3C  16  16   STA $0008,X       ; Write the new integer Y at beam Y minus 64.
87:BA3F  16  16   SEP #$20
87:BA41   8  16   STX $38           ; Store the child address in the beam at +$38, just before the caller retires that beam.
87:BA43   8  16   RTS
```

## Sources

- `docs/enemies/native/review/X1-RayField.md`
- `XSharp.Enemies.X1/Enemies/Functional/RayField.cs`
- `XSharp.Tests/X1RayFieldReviewTests.cs`
- `XSharp.Enemies.X1/Roster.cs`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `XSharpShared/Math/Fixed/Geometry/Box.cs`
- `XSharpShared/Math/Fixed/Interval.cs`

## Open questions

- Static X1 USA 1.0 LoROM review, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. No gameplay, emulator, build or test execution. Stage presence alone does not prove allocation or activation.
- The seven-byte streams reached from $85:82C2 contain parent parameter values $01, $08, $11 and $12 only. None sets bit 5 or selects cross or kind 3. Those branches are verified code paths without a matching placement in this scan. The identity and subsequent behavior of ID $01 were not traced.
- RayField.Trip suppresses traps for the special flag but has no ID $01 creation. The managed beam allocator uses a global entity threshold. The ROM searches fifteen enemy slots. The parent ID check is weaker than the managed live entity reference. Effects of slot reuse have not been tested.
- For equal integer centers and extents, native carry accepts an edge-only touch. RayFieldBeam.IntersectsBeam uses Box.IsOverlaping with left and top included and right and bottom excluded. The interval intersection therefore excludes edge-only contact. Exact player descriptor equivalence, live timing and the engine Alive and NoClip gates were not tested.
- The two adjacent five-byte selector tables begin at $86:D205 and $86:D20A. The controller masks a three-bit index without rejecting values 5 to 7. XSharp rejects unsupported patterns. These values are absent from the surveyed streams.

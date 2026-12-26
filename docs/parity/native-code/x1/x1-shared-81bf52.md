# X1 — Chill Penguin paired sculpture requests and projectile slot contention

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. The actor $02 placements are stage $08 record 91 and stage $0A record 25. The two JSRs at $81:BA74 and $81:BA7F execute in bank $81, the high mirror of $01. Each asks for one sculpture. The helper leaves D on the boss, returns M8/X8 and supplies no success flag used by the caller. On success A retains the low byte of D after TDC and X the low slot byte. On failure A is one and X low is $28. The pending snow puff gets first choice of the eight projectile records, followed by the near and far sculptures. With a puff due, one vacancy yields only a puff, two yield a puff and the near sculpture, and three suffice for all. The boss advances to step six even if every request fails. No slot is reserved at the initial veto. The two sculpture calls use boss integer X plus or minus 48 and 80, Y minus 16, and retain each destination fraction. Separate evidence comes from the stored USA Rev 1 low-WRAM scene. At fight samples 1144 and 1769 the three requests fill every remaining slot in that order. Different retained Y fractions move the first integer descent one update earlier on the second pair.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Chill Penguin direct page | +$01 | 1 | Main phase four selects combat. | `81:B50C`, `81:B50E` |
| Chill Penguin direct page | +$02 | 1 | Action eight enters breath. An existing active sculpture clears this back to zero. | `81:B62C`, `81:B62E`, `81:BA21` |
| Chill Penguin direct page | +$03 | 1 | Even step offset. Zero scans for sculptures, two waits, four emits snow and the pair, six continues snow, eight recovers. | `81:B9F2`, `81:BA23`, `81:BA41`, `81:BA4E`, `81:BA84`, `81:BA98` |
| Chill Penguin direct page | +$05 | 2 | Unsigned integer X. Actor facing compares this word to player X. Constructor addition wraps modulo 65536. | `84:ACA8`, `81:BF7A`, `81:BF3D` |
| Chill Penguin direct page | +$08 | 2 | Integer Y. Both sculptures spawn 16 pixels above this word, puffs two pixels above. | `81:BF7F`, `81:BF82`, `81:BF42`, `81:BF45` |
| Chill Penguin direct page | +$0F | 1 | A nonzero value exits the opening wait. A negative value permits a puff only when +$17 bit seven is also set. | `81:BA48`, `81:BA4A`, `81:BF14`, `81:BF16` |
| Chill Penguin direct page | +$11 | 1 | Bit six selects positive X. The constructor forwards that bit alone and shifts it into carry before widening A. | `84:ACA0`, `84:ACB0`, `81:BF65`, `81:BF67`, `81:BF6D`, `81:BF73` |
| Chill Penguin direct page | +$17 | 1 | Pending program record in bit seven. Consume it before the puff flag and allocation checks. | `81:BF0C`, `81:BF0E`, `81:BF12` |
| Chill Penguin direct page | +$27 | 1 | Only the low seven HP bits at the saved address are required by the child. | `81:BC7B`, `81:BC7D`, `81:BC7F` |
| Chill Penguin direct page | +$34 | 1 | Byte countdown. A load of $3C lasts 60 calls to each active step, $1E lasts 30 recovery calls. A zero decrement wraps to $FF. | `81:BA58`, `81:BA68`, `81:BA88`, `81:BA92`, `81:BA9C`, `81:BAAD` |
| Chill Penguin direct page | +$38 | 1 | Local flag cleared at attack entry, set on a veto or on entry to recovery. | `81:BA05`, `81:BA27`, `81:BAA6` |
| Absolute low RAM | $0000 | 2 | Near and far horizontal distance, little-endian. Each caller clears $0001 explicitly. The constructor reads the full word without changing it. | `81:BA6E`, `81:BA71`, `81:BA79`, `81:BA7C`, `81:BF70` |
| Absolute low RAM | $0BAD | 2 | Player integer X supplies the facing comparison. An unsigned tie sets the positive direction. | `84:ACA4`, `84:ACA8`, `84:ACB0` |
| Projectile at $1428 + $40 * index | +$00 | 1 | Activity. Allocation requires a zero word covering activity and phase. The veto scan checks only activity before ID and subtype. | `81:BA0E`, `81:BA11`, `82:835D`, `81:BF58`, `82:83A5` |
| Projectile at $1428 + $40 * index | +$01 | 1 | Projectile phase starts at zero. The subtype-one initializer selects four for growth. A clear transition selects six. | `81:BC87`, `81:BC89`, `81:BCF8`, `81:BD63` |
| Projectile at $1428 + $40 * index | +$04 | 3 | 16.8 X. Only +$05..+$06 are replaced when publishing. +$04 is the prior occupant fraction. | `81:BF7C`, `81:BF3F`, `80:D4EB` |
| Projectile at $1428 + $40 * index | +$07 | 3 | 16.8 Y. Only +$08..+$09 are replaced when publishing. +$07 survives independently. | `81:BF85`, `81:BF48`, `80:D4EF` |
| Projectile at $1428 + $40 * index | +$0A | 1 | Projectile-table ID $1A for both puffs and sculptures. | `81:BA13`, `81:BF23`, `81:BF5D`, `80:D4F9` |
| Projectile at $1428 + $40 * index | +$0B | 1 | Subtype zero selects a puff. Both constructor calls write one, selecting sculpture growth on the next ordinary dispatch. | `81:BA1A`, `81:BF26`, `81:BF62`, `81:BC98`, `81:BC9A` |
| Projectile at $1428 + $40 * index | +$0C | 2 | Owner D at publication, used as the indirect base of the HP byte at displacement $27. There is no parent ID or generation check. | `81:BF88`, `81:BF89`, `81:BC7D`, `81:BD3F` |
| Projectile at $1428 + $40 * index | +$11 | 1 | Only direction bit six is present at publication. The first sculpture update ORs runtime attributes into this byte. | `81:BF69`, `81:BCE1` |
| Projectile at $1428 + $40 * index | +$16 | 1 | Group $68 for sculptures, $67 for puffs. | `81:BCE5`, `81:BCB0` |
| Projectile at $1428 + $40 * index | +$1A | 2 | Puff rate +/-$0200 in signed 8.8. Growing sculptures clear this when entering the falling phase. | `81:BCC6`, `81:BD0C`, `81:BD67` |
| Projectile at $1428 + $40 * index | +$1C | 2 | Vertical rate cleared on the transition out of growth. | `81:BD69` |
| Projectile at $1428 + $40 * index | +$1E | 1 | Vertical step $40 at the transition. | `81:BD6F` |
| Projectile at $1428 + $40 * index | +$20 | 2 | Descriptor address $C451 for a sculpture or $C447 for a puff under the normal data bank $86. | `81:BCF2`, `81:BCCB` |
| Projectile at $1428 + $40 * index | +$22 | 4 | Two previous integer position words recorded in the ordinary projectile dispatcher. | `80:D4ED`, `80:D4F1` |
| Projectile at $1428 + $40 * index | +$26 | 1 | Sculpture contact damage parameter four. | `81:BD04` |
| Projectile at $1428 + $40 * index | +$27 | 1 | Sculpture HP eight, distinct from the owner HP reached via +$0C. | `81:BD00` |
| Projectile at $1428 + $40 * index | +$28 | 1 | Sculpture weapon response row three. | `81:BCFC` |
| Projectile at $1428 + $40 * index | +$30 | 1 | Weapon gate cleared at sculpture initialization. | `81:BD06` |
| Projectile at $1428 + $40 * index | +$34 | 1 | Puff lifetime loaded with 40. Its value in a fresh sculpture slot is not a sculpture timer. | `81:BCD1`, `81:BD14`, `81:BD16` |
| Projectile at $1428 + $40 * index | +$2B | 1 | Terrain result. Any contact at the growth transition breaks the sculpture. In motion bit two advances the phase and bits zero or one request breakage. | `81:BD56`, `81:BD58`, `81:BD94`, `81:BD96`, `81:BDA6` |
| Rev 1 fight trace, 8192-byte samples | $0E68 | 64 | Boss at samples 1144 and 1769. Integer (X,Y) is (7840,428) and (7853,428), direction bit clear in both. Fractions (X,Y) are ($D0,$18) and ($10,$E6). The boss goes from step four with counter one to step six with counter 60. | `81:BA68`, `81:BA84`, `81:BA88`, `81:BF88` |
| Rev 1 fight trace, 8192-byte samples | $1468 | 64 | Lowest vacant record at both boundaries. The puff appears here at (7814,426) and (7827,426) with fractions ($80,$40), phase zero and owner $0E68. Both allocations leave just two slots for the pair. | `81:BA65`, `81:BF18`, `81:BF26`, `81:BF3F`, `81:BF48` |
| Rev 1 fight trace, 8192-byte samples | $15A8 | 64 | Near sculpture at integer X 7792 and 7805. The pair starts at Y 412 with fractions ($00,$00) at 1144 and ($00,$40) at 1769, matching the vacant records immediately before each request. | `81:BA74`, `81:BF7C`, `81:BF85`, `81:BF89` |
| Rev 1 fight trace, 8192-byte samples | $15E8 | 64 | Far sculpture at X 7760 and 7773. Both sculptures advance to phase four on the next sample, phase six at 1199 and 1824, then first gain $40 Y subpixels at 1200 and 1825. At 1201 the first pair is still at 412 + $C0/256. At 1826 the second pair has reached 413 exactly. The first pair reaches integer 413 on 1202. | `81:BA7F`, `81:BCF8`, `81:BD63`, `81:BD79`, `82:8225`, `82:8227` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:BF53` | `58 83 82` | encoded | `82:8358` | `81:BF52` | Long call to the eight-slot enemy projectile allocator. |
| `81:B9F7` | `01 BA` | `81` | `81:BA01` | `81:B9F4` | Offset zero checks for existing sculptures. |
| `81:B9F9` | `44 BA` | `81` | `81:BA44` | `81:B9F4` | Offset two waits for the program cue. |
| `81:B9FB` | `61 BA` | `81` | `81:BA61` | `81:B9F4` | Offset four includes the two sculpture calls. |
| `81:B9FD` | `8B BA` | `81` | `81:BA8B` | `81:B9F4` | Offset six continues breath with puffs only. |
| `81:B9FF` | `A9 BA` | `81` | `81:BAA9` | `81:B9F4` | Offset eight recovers and draws the next action. |
| `81:BA02` | `9B AC 84` | encoded | `84:AC9B` | `81:BA01` | Attack preparation. |
| `81:BA3C` | `07 8F 84` | encoded | `84:8F07` | `81:BA3B` | Start the opening program. |
| `81:BA45` | `EA 8E 84` | encoded | `84:8EEA` | `81:BA44` | Program update before testing the flag. |
| `81:BA53` | `07 8F 84` | encoded | `84:8F07` | `81:BA52` | Start the breath program. |
| `81:BA62` | `EA 8E 84` | encoded | `84:8EEA` | `81:BA61` | Advance the breath program. |
| `81:BA66` | `0C BF` | `81` | `81:BF0C` | `81:BA65` | Puff gate precedes both allocations. |
| `81:BA75` | `52 BF` | `81` | `81:BF52` | `81:BA74` | Near call. The two operand bytes $52,$BF address $BF52 in the current program bank $81. |
| `81:BA80` | `52 BF` | `81` | `81:BF52` | `81:BA7F` | Far call. Same bank-relative target after replacing the full scratch word. |
| `81:BA8C` | `EA 8E 84` | encoded | `84:8EEA` | `81:BA8B` | Advance the active program. |
| `81:BA90` | `0C BF` | `81` | `81:BF0C` | `81:BA8F` | Puff gate after the pair. |
| `81:BAA1` | `07 8F 84` | encoded | `84:8F07` | `81:BAA0` | Recovery program. |
| `81:BAAA` | `EA 8E 84` | encoded | `84:8EEA` | `81:BAA9` | Advance recovery. |
| `81:BAB2` | `0F C0` | `81` | `81:C00F` | `81:BAB1` | Boss action draw. |
| `81:BF19` | `58 83 82` | encoded | `82:8358` | `81:BF18` | Puffs compete for the same eight records. |
| `80:D253` | `C0 D4` | `80` | `80:D4C0` | `80:D252` | Restricted projectile scan. |
| `80:D258` | `A3 D4` | `80` | `80:D4A3` | `80:D257` | Ordinary projectile scan. |
| `80:D26D` | `1D D5` | `80` | `80:D51D` | `80:D26C` | Restricted actors. |
| `80:D272` | `00 D5` | `80` | `80:D500` | `80:D271` | Ordinary actors. |
| `80:F8F7` | `D1 F9` | `80` | `80:F9D1` | `80:D55A` | Family 3 actor $02 selects $80:F8F3 + 4. |
| `80:F9D2` | `0C B5 81` | encoded | `81:B50C` | `80:F9D1` | Boss controller. This long operand fixes the program bank for the two later short calls. |
| `81:B515` | `1F B6` | `81` | `81:B61F` | `81:B50E` | Phase four enters combat. |
| `81:B6F1` | `F2 B9` | `81` | `81:B9F2` | `81:B62E` | Breath is action $08 at $81:B6E9 + 8. |
| `80:D4B0` | `E9 D4` | `80` | `80:D4E9` | `80:D4AF` | Ordinary projectile dispatch. |
| `80:D4CF` | `F3 D4` | `80` | `80:D4F3` | `80:D4CE` | Restricted entry. |
| `80:D4D8` | `B4 80 82` | encoded | `82:80B4` | `80:D4D7` | Visibility refresh. |
| `80:F7C7` | `76 F8` | `80` | `80:F876` | `80:D4FD` | Projectile ID $1A uses $80:F793 + $34. |
| `80:F877` | `7B BC 81` | encoded | `81:BC7B` | `80:F876` | Enemy projectile entry for both subtypes. |
| `81:BC84` | `A3 83 82` | encoded | `82:83A3` | `81:BC83` | Release when the owner HP test fails. |
| `81:BC8C` | `98 BC` | `81` | `81:BC98` | `81:BC89` | Initialize by subtype. |
| `81:BC8E` | `0C BD` | `81` | `81:BD0C` | `81:BC89` | Advance a puff. |
| `81:BC90` | `4A BD` | `81` | `81:BD4A` | `81:BC89` | Sculpture growth. |
| `81:BC92` | `79 BD` | `81` | `81:BD79` | `81:BC89` | Sculpture motion and terrain. |
| `81:BC94` | `79 BD` | `81` | `81:BD79` | `81:BC89` | Same motion target as phase six. |
| `81:BC96` | `BB BD` | `81` | `81:BDBB` | `81:BC89` | Settled sculpture. |
| `81:BCB5` | `07 8F 84` | encoded | `84:8F07` | `81:BCB4` | Puff program. |
| `81:BCD4` | `B4 80 82` | encoded | `82:80B4` | `81:BCD3` | Puff submission. |
| `81:BCEA` | `07 8F 84` | encoded | `84:8F07` | `81:BCE9` | Sculpture program. |
| `81:BD09` | `B4 80 82` | encoded | `82:80B4` | `81:BD08` | Sculpture submission. |
| `81:BD0D` | `3E 82 82` | encoded | `82:823E` | `81:BD0C` | Move the puff. |
| `81:BD11` | `EA 8E 84` | encoded | `84:8EEA` | `81:BD10` | Advance its program. |
| `81:BD19` | `A3 83 82` | encoded | `82:83A3` | `81:BD18` | Release expired puff. |
| `81:BD27` | `0E 9C 84` | encoded | `84:9C0E` | `81:BD26` | Overlap with player. |
| `81:BD2D` | `D3 82 82` | encoded | `82:82D3` | `81:BD2C` | Allocate a freeze request in the small pool. |
| `81:BD47` | `B4 80 82` | encoded | `82:80B4` | `81:BD46` | Puff visibility. |
| `81:BD4B` | `EA 8E 84` | encoded | `84:8EEA` | `81:BD4A` | Sculpture program update. |
| `81:BD53` | `BE 91 84` | encoded | `84:91BE` | `81:BD52` | Growth transition terrain check. |
| `81:BD5E` | `A3 83 82` | encoded | `82:83A3` | `81:BD5D` | Release blocked sculpture. |
| `81:BD76` | `B4 80 82` | encoded | `82:80B4` | `81:BD75` | Sculpture visibility. |
| `81:BD5B` | `8F BF` | `81` | `81:BF8F` | `81:BD5A` | Attempt fragment creation in the small pool. |
| `81:BD7A` | `E8 81 82` | encoded | `82:81E8` | `81:BD79` | Apply the vertical step and integrate. |
| `81:BD7E` | `BE 91 84` | encoded | `84:91BE` | `81:BD7D` | Terrain resolution. |
| `81:BD82` | `03 9B 84` | encoded | `84:9B03` | `81:BD81` | Body contact. |
| `81:BD86` | `43 9B 84` | encoded | `84:9B43` | `81:BD85` | Weapon contact. |
| `81:BD91` | `A3 83 82` | encoded | `82:83A3` | `81:BD90` | Release after a lethal result. |
| `81:BDB4` | `A3 83 82` | encoded | `82:83A3` | `81:BDB3` | Release on wall collision. |
| `81:BDB8` | `B4 80 82` | encoded | `82:80B4` | `81:BDB7` | Visibility. |
| `81:BD8E` | `8F BF` | `81` | `81:BF8F` | `81:BD8D` | Shared fragment request. |
| `81:BDB1` | `8F BF` | `81` | `81:BF8F` | `81:BDB0` | Shared fragment request. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:BF52

Both bank $81 callers enter with M8/X8 and D on Chill Penguin. This service tries one projectile slot per call.

```asm
; Source    M   X   Instruction       Interpretation
81:BF52   8   8   JSL $828358       ; Allocator returns X16, M8 and Z set when a slot is found. D remains the boss direct page.
```

### 81:BF56

Check Z before any writes. X is a full low-RAM slot address.

```asm
; Source    M   X   Instruction       Interpretation
81:BF56   8  16   BNE $81:BF8C      ; Exhaustion branches directly to the shared width reset.
81:BF58   8  16   INC $0000,X       ; Activate the zero activity byte. The phase byte remains zero.
81:BF5B   8  16   LDA #$1A
81:BF5D   8  16   STA $000A,X       ; Write ID $1A in the enemy projectile directory.
81:BF60   8  16   LDA #$01
81:BF62   8  16   STA $000B,X       ; Subtype one selects the sculpture route.
81:BF65   8  16   LDA $11
81:BF67   8  16   AND #$40          ; Retain the owner direction bit alone.
81:BF69   8  16   STA $0011,X       ; Set projectile attributes to zero or $40.
81:BF6C   8  16   ASL A             ; Shift bit six into bit seven.
81:BF6D   8  16   ASL A             ; A second byte shift places original bit six in carry.
```

### 81:BF6E

Use the caller-supplied word at absolute $0000 as a horizontal distance. REP and LDA both preserve carry.

```asm
; Source    M   X   Instruction       Interpretation
81:BF6E   8  16   REP #$20
81:BF70  16  16   LDA $0000         ; Load the unsigned 48 or 80 supplied by the attack.
81:BF73  16  16   BCS $81:BF79      ; Carry set uses the positive distance.
81:BF75  16  16   EOR #$FFFF
81:BF78  16  16   INC A             ; Complement then increment gives the negative displacement.
81:BF79  16  16   CLC               ; Clear carry before adding integer X.
81:BF7A  16  16   ADC $05           ; Use the current owner X word.
81:BF7C  16  16   STA $0005,X       ; Write child integer X. Leave +$04, the fraction, untouched.
81:BF7F  16  16   LDA $08
81:BF81  16  16   SEC
81:BF82  16  16   SBC #$0010        ; Subtract 16 from owner integer Y with incoming carry set.
81:BF85  16  16   STA $0008,X       ; Write child integer Y without changing +$07.
81:BF88  16  16   TDC               ; Transfer the owner direct page into the 16-bit accumulator.
81:BF89  16  16   STA $000C,X       ; Publish this raw owner address at child +$0C.
```

### 81:BF8C

Shared return. Success reaches SEP with M16/X16, exhaustion with M8/X16.

```asm
; Source    M   X   Instruction       Interpretation
81:BF8C  16  16   SEP #$30          ; Restore byte widths, discarding the high index bytes. Carry survives.
81:BF8E   8   8   RTS               ; Both exits have Z clear here. Carry is the Y subtraction no-borrow flag on success and one on exhaustion. Neither caller tests it.
```

### 82:833B

Allocator success exit used by both constructors.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Force M8 and Z set. X still names the free record.
82:833D   8  16   RTL
```

### 82:8358

Search the first zero activity and phase word in increasing address order.

```asm
; Source    M   X   Instruction       Interpretation
82:8358   8   8   REP #$30
82:835A  16  16   LDX #$1428        ; X starts at $1428.
82:835D  16  16   LDA $0000,X       ; Read two bytes. A zero activity byte with nonzero phase fails this test.
82:8360  16  16   BEQ $82:833B      ; Both bytes zero returns through the Z-set exit.
82:8362  16  16   TXA
82:8363  16  16   CLC
82:8364  16  16   ADC #$0040        ; Advance $40 bytes.
82:8367  16  16   TAX
82:8368  16  16   CPX #$1628        ; Compare to the exclusive limit $1628.
82:836B  16  16   BCC $82:835D      ; Slot seven at $15E8 is the last candidate.
82:836D  16  16   SEP #$20          ; On exhaustion restore M8 alone.
82:836F   8  16   LDA #$01          ; Return one with Z clear, carry still set by the final CPX and X equal to $1628.
82:8371   8  16   RTL
```

### 81:B9F2

Combat action eight uses an unscaled even step offset in X8.

```asm
; Source    M   X   Instruction       Interpretation
81:B9F2   8   8   LDX $03           ; Load boss +$03.
81:B9F4   8   8   JMP ($B9F7,X)     ; Jump through five bank $81 words. Each selected path returns to the action caller.
```

### 81:BA01

Entry veto scans all eight enemy projectile slots. It does not require two available records.

```asm
; Source    M   X   Instruction       Interpretation
81:BA01   8   8   JSL $84AC9B       ; Run the shared preparation helper.
81:BA05   8   8   STZ $38           ; Reset the local attack flag.
81:BA07   8   8   REP #$30
81:BA09  16  16   LDX #$1428        ; Use X16 for the first enemy projectile.
81:BA0C  16  16   SEP #$20          ; Select A8 to test individual fields.
81:BA0E   8  16   LDA $0000,X
81:BA11   8  16   BEQ $81:BA2A      ; Ignore an inactive byte, even if the phase is nonzero.
81:BA13   8  16   LDA $000A,X
81:BA16   8  16   CMP #$1A
81:BA18   8  16   BNE $81:BA2A      ; Other projectile IDs do not veto the attack.
81:BA1A   8  16   LDA $000B,X
81:BA1D   8  16   BEQ $81:BA2A      ; Subtype zero is a puff and does not veto. A nonzero subtype vetoes regardless of owner.
81:BA1F   8  16   SEP #$10          ; Restore byte indexes on a match.
81:BA21   8   8   STZ $02           ; Cancel the attack by clearing the action.
81:BA23   8   8   STZ $03           ; Also clear its step.
81:BA25   8   8   LDA #$01
81:BA27   8   8   STA $38           ; Set the attack flag and return without starting the windup.
81:BA29   8   8   RTS
```

### 81:BA2A

Continue the veto scan. An unblocked attack begins the first program.

```asm
; Source    M   X   Instruction       Interpretation
81:BA2A   8  16   REP #$20
81:BA2C  16  16   TXA
81:BA2D  16  16   CLC
81:BA2E  16  16   ADC #$0040        ; Advance $40 bytes in word mode.
81:BA31  16  16   TAX
81:BA32  16  16   CMP #$1628
81:BA35  16  16   BCC $81:BA0C      ; Repeat through $15E8, excluding $1628.
81:BA37  16  16   SEP #$30          ; Narrow A and indexes.
81:BA39   8   8   LDA #$01
81:BA3B   8   8   JSL $848F07       ; Start program one.
81:BA3F   8   8   LDA #$02
81:BA41   8   8   STA $03           ; Select step two.
81:BA43   8   8   RTS
```

### 81:BA44

Step two arms the first 60-update interval only after a nonzero flag byte.

```asm
; Source    M   X   Instruction       Interpretation
81:BA44   8   8   JSL $848EEA       ; Advance the current program.
81:BA48   8   8   LDA $0F
81:BA4A   8   8   BEQ $81:BA60      ; Return on zero. This is a full-byte check, unlike the puff sign test.
81:BA4C   8   8   LDA #$04
81:BA4E   8   8   STA $03           ; Advance to step four.
81:BA50   8   8   LDA #$0E
81:BA52   8   8   JSL $848F07       ; Select program $0E.
81:BA56   8   8   LDA #$3C
81:BA58   8   8   STA $34           ; Set the byte counter to $3C. Its first decrement is on a subsequent step-four call.
81:BA5A   8   8   LDA #$72
81:BA5C   8   8   JSL $8088A2       ; Submit a control request when the interval starts.
81:BA60   8   8   RTS
```

### 81:BA61

Step four. The puff request is processed before the countdown, and the two sculpture requests run back to back on expiry.

```asm
; Source    M   X   Instruction       Interpretation
81:BA61   8   8   JSL $848EEA       ; Step the program before the puff check.
81:BA65   8   8   JSR $BF0C         ; Try a subtype-zero puff first. It competes for the same slots as both sculptures.
81:BA68   8   8   DEC $34           ; Decrement +$34 as a byte. Starting at 60, the sixtieth step-four call reaches zero.
81:BA6A   8   8   BNE $81:BA8A      ; Any nonzero result skips both constructors.
81:BA6C   8   8   LDA #$30
81:BA6E   8   8   STA $0000         ; Set absolute $0000 to $30.
81:BA71   8   8   STZ $0001         ; Zero the high byte, giving distance 48.
81:BA74   8   8   JSR $BF52         ; Try one near sculpture. The following load ignores returned A and flags.
81:BA77   8   8   LDA #$50
81:BA79   8   8   STA $0000         ; Replace the low byte with $50.
81:BA7C   8   8   STZ $0001         ; Clear the high byte again, giving distance 80.
81:BA7F   8   8   JSR $BF52         ; Try the far sculpture even if the first search failed.
81:BA82   8   8   LDA #$06
81:BA84   8   8   STA $03           ; Always enter step six, regardless of how many were published.
81:BA86   8   8   LDA #$3C
81:BA88   8   8   STA $34           ; Reload 60. There is no retry or reservation of a later pair.
81:BA8A   8   8   RTS
```

### 81:BA8B

Step six gives the puff path another 60 calls.

```asm
; Source    M   X   Instruction       Interpretation
81:BA8B   8   8   JSL $848EEA       ; Advance the program.
81:BA8F   8   8   JSR $BF0C         ; Process a puff, including on the final countdown call.
81:BA92   8   8   DEC $34           ; Decrement the new interval.
81:BA94   8   8   BNE $81:BAA8      ; Return until the counter reaches zero.
81:BA96   8   8   LDA #$08
81:BA98   8   8   STA $03           ; Select step eight.
81:BA9A   8   8   LDA #$1E
81:BA9C   8   8   STA $34           ; Start a 30-update recovery.
81:BA9E   8   8   LDA #$00
81:BAA0   8   8   JSL $848F07       ; Select program zero.
81:BAA4   8   8   LDA #$01
81:BAA6   8   8   STA $38           ; Set the local attack flag.
81:BAA8   8   8   RTS
```

### 81:BAA9

Step eight exits through the action selector.

```asm
; Source    M   X   Instruction       Interpretation
81:BAA9   8   8   JSL $848EEA       ; Advance the recovery program.
81:BAAD   8   8   DEC $34           ; Decrement +$34.
81:BAAF   8   8   BNE $81:BAB4      ; Return while nonzero.
81:BAB1   8   8   JSR $C00F         ; Choose the next action only on expiry.
81:BAB4   8   8   RTS
```

### 81:BF0C

Adjacent constructor variant. A new program record and a negative program flag are both required for a puff.

```asm
; Source    M   X   Instruction       Interpretation
81:BF0C   8   8   LDA $17
81:BF0E   8   8   BPL $81:BF51      ; Return without allocation if +$17 bit seven is clear.
81:BF10   8   8   AND #$7F
81:BF12   8   8   STA $17           ; Consume bit seven before checking the second condition.
81:BF14   8   8   LDA $0F
81:BF16   8   8   BPL $81:BF51      ; A nonnegative +$0F skips spawning. The pending bit has already been cleared.
81:BF18   8   8   JSL $828358       ; Use the same first-free search as the sculpture calls.
```

### 81:BF1C

A puff has subtype zero and fixed 26-pixel horizontal displacement.

```asm
; Source    M   X   Instruction       Interpretation
81:BF1C   8  16   BNE $81:BF4F      ; Exhaustion drops this puff without undoing marker consumption.
81:BF1E   8  16   INC $0000,X       ; Activate one slot.
81:BF21   8  16   LDA #$1A
81:BF23   8  16   STA $000A,X       ; Select the same projectile ID $1A.
81:BF26   8  16   STZ $000B,X       ; Set subtype zero.
81:BF29   8  16   LDA $11
81:BF2B   8  16   AND #$40
81:BF2D   8  16   STA $0011,X       ; Forward only attribute bit six.
81:BF30   8  16   ASL A
81:BF31   8  16   ASL A             ; The two shifts place the direction bit in carry.
81:BF32   8  16   REP #$20
81:BF34  16  16   LDA #$001A
81:BF37  16  16   BCS $81:BF3C      ; Use +26 if set, otherwise -26.
81:BF39  16  16   LDA #$FFE6
81:BF3C  16  16   CLC
81:BF3D  16  16   ADC $05
81:BF3F  16  16   STA $0005,X       ; Publish displaced integer X.
81:BF42  16  16   LDA $08
81:BF44  16  16   SEC
81:BF45  16  16   SBC #$0002
81:BF48  16  16   STA $0008,X       ; Publish integer Y minus two.
81:BF4B  16  16   TDC
81:BF4C  16  16   STA $000C,X       ; Copy the boss direct page to the owner field.
```

### 81:BF4F

Normalize after a puff attempt. Both early flag failures skip SEP and reach RTS already narrow.

```asm
; Source    M   X   Instruction       Interpretation
81:BF4F  16  16   SEP #$30          ; Return to M8/X8 whether or not allocation succeeded.
81:BF51   8   8   RTS               ; Resume at the countdown decrement.
```

### 80:D24D

The scheduler visits the projectile pass before the actor pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D24D   8   8   LDX $1F14
80:D250   8   8   BEQ $80:D257      ; Zero selects the ordinary projectile pass.
80:D252   8   8   JSR $D4C0         ; Call the restricted pass when nonzero.
80:D255   8   8   BRA $80:D25A      ; Join the intervening pass.
```

### 80:D257

Normal projectile pass and next selector.

```asm
; Source    M   X   Instruction       Interpretation
80:D257   8   8   JSR $D4A3         ; Update existing enemy projectiles before Chill Penguin can spawn new ones.
80:D25A   8   8   LDX $1F16
80:D25D   8   8   BEQ $80:D264      ; Zero selects the ordinary intervening pass.
80:D25F   8   8   JSR $D316         ; Use the restricted variant.
80:D262   8   8   BRA $80:D267      ; Proceed to actor selection.
```

### 80:D264

Select the actor pass after the intervening call.

```asm
; Source    M   X   Instruction       Interpretation
80:D264   8   8   JSR $D2F4         ; Ordinary intervening pass.
80:D267   8   8   LDX $1F15
80:D26A   8   8   BEQ $80:D271      ; Zero selects ordinary actors.
80:D26C   8   8   JSR $D51D         ; Otherwise call restricted actors.
80:D26F   8   8   BRA $80:D274      ; Return to later scheduler work.
```

### 80:D271

Ordinary actor processing.

```asm
; Source    M   X   Instruction       Interpretation
80:D271   8   8   JSR $D500         ; The boss can publish here. The earlier projectile sweep has already finished.
```

### 80:D546

Ordinary actor dispatcher. D is an actor direct page at $0E68 + $40 times its slot.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Save previous X.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Save previous Y.
80:D550  16   8   SEP #$20          ; Set M8. The actor pass enters with X8.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear the high visibility bit.
80:D556   8   8   LDA $0A           ; Read the actor ID.
80:D558   8   8   ASL A             ; Double in A8.
80:D559   8   8   TAX               ; Transfer the byte offset.
80:D55A   8   8   JMP ($F8F3,X)     ; Select the bank $80 actor word.
```

### 80:F9D1

Chill Penguin actor bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F9D1   8   8   JSL $81B50C       ; Call the boss in bank $81.
80:F9D5   8   8   RTS               ; Return to the actor scan.
```

### 81:B50C

Boss main phase selects combat.

```asm
; Source    M   X   Instruction       Interpretation
81:B50C   8   8   LDX $01           ; Load the phase offset.
81:B50E   8   8   JMP ($B511,X)     ; Use a program-bank word and retain the bank $81 execution context.
```

### 81:B61F

Boss combat selects an action after restoring attributes and descriptor.

```asm
; Source    M   X   Instruction       Interpretation
81:B61F   8   8   LDA $33
81:B621   8   8   TSB $11           ; Merge saved bits into +$11.
81:B623   8   8   REP #$20
81:B625  16   8   LDA #$C42D
81:B628  16   8   STA $20           ; Install the $C42D descriptor.
81:B62A  16   8   SEP #$20          ; Restore A8. X remains eight bits.
81:B62C   8   8   LDX $02           ; Load the unscaled even action byte.
81:B62E   8   8   JSR ($B6E9,X)     ; Action eight reaches the breath subtable.
```

### 80:D4A3

Ordinary projectile sweep. The eight bases match the allocator.

```asm
; Source    M   X   Instruction       Interpretation
80:D4A3   8   8   REP #$20
80:D4A5  16   8   LDA #$1428        ; Set the first base to $1428.
80:D4A8  16   8   TCD               ; Change D for this slot.
80:D4A9  16   8   SEP #$30          ; Select byte widths.
80:D4AB   8   8   LDA $00
80:D4AD   8   8   BEQ $80:D4B2      ; Skip an empty activity byte.
80:D4AF   8   8   JSR $D4E9         ; Call the dispatcher for occupied slots.
80:D4B2   8   8   REP #$21          ; Widen A and clear carry.
80:D4B4  16   8   TDC
80:D4B5  16   8   ADC #$0040        ; Advance by $40.
80:D4B8  16   8   CMP #$1628
80:D4BB  16   8   BCC $80:D4A8      ; Loop through $15E8.
80:D4BD  16   8   SEP #$30          ; Reset to M8/X8.
80:D4BF   8   8   RTS
```

### 80:D4C0

Restricted scan begins at $1228 and crosses the $1428 boundary.

```asm
; Source    M   X   Instruction       Interpretation
80:D4C0   8   8   REP #$20
80:D4C2  16   8   LDA #$1228        ; Use the broader scan range.
80:D4C5  16   8   TCD               ; Set D to the record.
80:D4C6  16   8   SEP #$30          ; Use byte widths.
80:D4C8   8   8   LDA $00
80:D4CA   8   8   BEQ $80:D4DB      ; Zero activity skips the record.
80:D4CC   8   8   BPL $80:D4D3      ; Positive activity, including newly created sculptures, bypasses the controller.
80:D4CE   8   8   JSR $D4F3         ; High-bit activity enters after the snapshots.
80:D4D1   8   8   BRA $80:D4DB      ; Advance.
```

### 80:D4D3

Restricted positive activity can only refresh submission.

```asm
; Source    M   X   Instruction       Interpretation
80:D4D3   8   8   LDA $0E
80:D4D5   8   8   BPL $80:D4DB      ; Skip if the prior visibility byte lacks bit seven.
80:D4D7   8   8   JSL $8280B4       ; Refresh presentation without executing the controller.
80:D4DB   8   8   REP #$21          ; Widen A and clear carry.
80:D4DD  16   8   TDC
80:D4DE  16   8   ADC #$0040        ; Advance $40.
80:D4E1  16   8   CMP #$1628
80:D4E4  16   8   BCC $80:D4C5      ; Use $1628 as the exclusive limit.
80:D4E6  16   8   SEP #$30          ; Narrow both registers.
80:D4E8   8   8   RTS
```

### 80:D4E9

Projectile directory. D now names the child record.

```asm
; Source    M   X   Instruction       Interpretation
80:D4E9   8   8   REP #$20
80:D4EB  16   8   LDA $05
80:D4ED  16   8   STA $22           ; Save previous X.
80:D4EF  16   8   LDA $08
80:D4F1  16   8   STA $24           ; Save previous Y.
80:D4F3  16   8   SEP #$20          ; Restore A8.
80:D4F5   8   8   LDA #$80
80:D4F7   8   8   TRB $0E           ; Clear the high visibility bit.
80:D4F9   8   8   LDA $0A           ; Read the pool-local projectile ID.
80:D4FB   8   8   ASL A             ; Double ID $1A to $34.
80:D4FC   8   8   TAX               ; Transfer the displacement.
80:D4FD   8   8   JMP ($F793,X)     ; Jump via the bank $80 word.
```

### 80:F876

Shared projectile bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F876   8   8   JSL $81BC7B       ; Call the puff and sculpture controller.
80:F87A   8   8   RTS               ; Return to the projectile loop.
```

### 81:BC7B

The first child operation checks the saved boss direct page, even before initialization.

```asm
; Source    M   X   Instruction       Interpretation
81:BC7B   8   8   LDY #$27
81:BC7D   8   8   LDA ($0C),Y       ; Read owner HP indirectly at +$27.
81:BC7F   8   8   AND #$7F          ; Ignore the HP marker bit.
81:BC81   8   8   BNE $81:BC87      ; Low seven bits nonzero allow dispatch.
81:BC83   8   8   JML $8283A3       ; Otherwise release the child without further processing.
```

### 81:BC87

Projectile phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
81:BC87   8   8   LDX $01           ; Load phase from the child direct page.
81:BC89   8   8   JMP ($BC8C,X)     ; Jump through six bank $81 words.
```

### 81:BC98

Subtype zero is a puff. Its first ordinary visit initializes but does not move it.

```asm
; Source    M   X   Instruction       Interpretation
81:BC98   8   8   LDA $0B
81:BC9A   8   8   BNE $81:BCD7      ; Nonzero subtype selects the sculpture initializer.
81:BC9C   8   8   LDA #$02
81:BC9E   8   8   STA $01           ; Select phase two.
81:BCA0   8   8   LDA $7F8261
81:BCA4   8   8   STA $18           ; Copy the runtime slot property.
81:BCA6   8   8   LDA $7F8362
81:BCAA   8   8   ORA #$01
81:BCAC   8   8   TSB $11           ; Merge flags, including bit zero.
81:BCAE   8   8   LDA #$67
81:BCB0   8   8   STA $16           ; Set program group $67.
81:BCB2   8   8   LDA #$0F
81:BCB4   8   8   JSL $848F07       ; Select program $0F.
81:BCB8   8   8   LDA $11
81:BCBA   8   8   ASL A
81:BCBB   8   8   ASL A             ; Shift direction bit six into carry.
81:BCBC   8   8   REP #$20
81:BCBE  16   8   LDA #$0200
81:BCC1  16   8   BCS $81:BCC6      ; Set selects positive two pixels per update.
81:BCC3  16   8   LDA #$FE00
81:BCC6  16   8   STA $1A           ; Store signed X velocity.
81:BCC8  16   8   LDA #$C447
81:BCCB  16   8   STA $20           ; Install the $C447 descriptor.
81:BCCD  16   8   SEP #$20
81:BCCF   8   8   LDA #$28
81:BCD1   8   8   STA $34           ; Count 40 subsequent motion calls.
81:BCD3   8   8   JML $8280B4       ; Submit visibility.
```

### 81:BCD7

The two $81:BF52 children take the nonzero subtype path.

```asm
; Source    M   X   Instruction       Interpretation
81:BCD7   8   8   LDA $7F8262
81:BCDB   8   8   STA $18           ; Set the runtime property from a different index.
81:BCDD   8   8   LDA $7F8362
81:BCE1   8   8   TSB $11           ; Merge the resolved attributes with the inherited direction.
81:BCE3   8   8   LDA #$68
81:BCE5   8   8   STA $16           ; Set program group $68.
81:BCE7   8   8   LDA #$00
81:BCE9   8   8   JSL $848F07       ; Start program zero.
81:BCED   8   8   REP #$20
81:BCEF  16   8   LDA #$C451
81:BCF2  16   8   STA $20           ; Install the $C451 descriptor.
81:BCF4  16   8   SEP #$20
81:BCF6   8   8   LDA #$04
81:BCF8   8   8   STA $01           ; Select phase four for growth.
81:BCFA   8   8   LDA #$03
81:BCFC   8   8   STA $28           ; Set weapon response row three.
81:BCFE   8   8   LDA #$08
81:BD00   8   8   STA $27           ; HP eight.
81:BD02   8   8   LDA #$04
81:BD04   8   8   STA $26           ; Contact damage four.
81:BD06   8   8   STZ $30           ; Clear the interaction gate.
81:BD08   8   8   JML $8280B4       ; Submit after initialization. The spawn coordinates are still the published integer words plus retained slot fractions.
```

### 84:AC9B

Attack entry direction helper. Facing is set once here and each constructor samples the current saved bit later.

```asm
; Source    M   X   Instruction       Interpretation
84:AC9B   8   8   PHP
84:AC9C   8   8   SEP #$20
84:AC9E   8   8   LDA #$40
84:ACA0   8   8   TRB $11           ; Clear bit six in the boss attribute byte.
84:ACA2   8   8   REP #$20
84:ACA4  16   8   LDA $0BAD
84:ACA7  16   8   SEC
84:ACA8  16   8   SBC $05           ; Compute player X minus actor X in 16-bit arithmetic.
84:ACAA  16   8   SEP #$20
84:ACAC   8   8   LDA #$00
84:ACAE   8   8   ROR A             ; Rotate the unsigned comparison carry into bit seven.
84:ACAF   8   8   LSR A             ; Shift it to bit six.
84:ACB0   8   8   TSB $11           ; Set the bit for player X greater than or equal to the actor X.
84:ACB2   8   8   PLP               ; Restore the input widths and status.
```

### 84:ACB3

Return with byte registers at this call site.

```asm
; Source    M   X   Instruction       Interpretation
84:ACB3   8   8   RTL               ; Return to the entry veto code.
```

### 81:BD0C

A puff holds an occupied slot through initialization and 40 motion calls. The last motion skips the player check.

```asm
; Source    M   X   Instruction       Interpretation
81:BD0C   8   8   JSL $82823E       ; Integrate horizontal velocity.
81:BD10   8   8   JSL $848EEA       ; Step the program.
81:BD14   8   8   DEC $34           ; Decrement the lifetime.
81:BD16   8   8   BNE $81:BD1C      ; Nonzero tests player overlap.
81:BD18   8   8   JML $8283A3       ; Zero releases this slot before the next actor pass.
```

### 81:BD1C

The puff can create a separate small record. Neither overlap nor failed allocation frees its projectile slot here.

```asm
; Source    M   X   Instruction       Interpretation
81:BD1C   8   8   LDA $0C16
81:BD1F   8   8   BNE $81:BD46      ; A nonzero player gate skips the overlap check.
81:BD21   8   8   REP #$10
81:BD23   8  16   LDX #$0BA8        ; Use X16 for the player base.
81:BD26   8  16   JSL $849C0E       ; Test overlap.
81:BD2A   8  16   BCC $81:BD44      ; A miss goes to submission after the width reset.
81:BD2C   8  16   JSL $8282D3       ; Search the separate small-record pool at $1928.
81:BD30   8  16   BNE $81:BD44      ; Exhaustion does not retire the puff.
81:BD32   8  16   INC $0000,X       ; Activate the new small record.
81:BD35   8  16   LDA #$08
81:BD37   8  16   STA $000A,X       ; Set its local ID to eight.
81:BD3A   8  16   STZ $000B,X       ; Use subtype zero.
81:BD3D   8  16   REP #$20
81:BD3F  16  16   LDA $0C
81:BD41  16  16   STA $000C,X       ; Forward the same boss pointer to the small record.
```

### 81:BD44

The successful copy enters with M16. Miss and exhaustion enter with M8.

```asm
; Source    M   X   Instruction       Interpretation
81:BD44  16  16   SEP #$30          ; Normalize A and indexes.
```

### 81:BD46

Puff visibility tail.

```asm
; Source    M   X   Instruction       Interpretation
81:BD46   8   8   JML $8280B4       ; Submit without a local offscreen release.
```

### 81:BD4A

The paired sculptures wait for a program flag before the first terrain decision.

```asm
; Source    M   X   Instruction       Interpretation
81:BD4A   8   8   JSL $848EEA       ; Advance the growth program.
81:BD4E   8   8   LDA $0F
81:BD50   8   8   BPL $81:BD75      ; While bit seven is clear go directly to submission.
81:BD52   8   8   JSL $8491BE       ; Resolve terrain on the transition.
81:BD56   8   8   LDA $2B
81:BD58   8   8   BEQ $81:BD61      ; No contact initializes the falling phase.
81:BD5A   8   8   JSR $BF8F         ; Any contact here requests fragments.
81:BD5D   8   8   JML $8283A3       ; Release immediately on this blocked transition.
```

### 81:BD61

Unblocked transition from growth to falling.

```asm
; Source    M   X   Instruction       Interpretation
81:BD61   8   8   LDA #$06
81:BD63   8   8   STA $01           ; Set phase six.
81:BD65   8   8   REP #$20
81:BD67  16   8   STZ $1A           ; Clear X velocity.
81:BD69  16   8   STZ $1C           ; Clear Y velocity.
81:BD6B  16   8   SEP #$20
81:BD6D   8   8   LDA #$40
81:BD6F   8   8   STA $1E           ; Set the vertical step to $40.
81:BD71   8   8   LDA #$FF
81:BD73   8   8   STA $2F           ; Set the local terrain option to $FF.
81:BD75   8   8   JML $8280B4       ; Submit. The next motion phase will integrate.
```

### 82:83A3

Release the projectile without clearing the stored position or fraction bytes.

```asm
; Source    M   X   Instruction       Interpretation
82:83A3   8   8   REP #$20
82:83A5  16   8   STZ $00           ; Clear activity and phase together.
82:83A7  16   8   STZ $02           ; Clear the next word.
82:83A9  16   8   STZ $0E           ; Clear visibility and flags.
82:83AB  16   8   STZ $2C           ; Clear the +$2C word.
82:83AD  16   8   SEP #$20          ; Restore byte accumulator.
82:83AF   8   8   RTL
```

### 81:BD79

Sculpture phases six and eight apply gravity before terrain, contact and the player-weapon scan.

```asm
; Source    M   X   Instruction       Interpretation
81:BD79   8   8   JSL $8281E8       ; Subtract the unsigned step from the vertical rate and integrate before the probes.
81:BD7D   8   8   JSL $8491BE       ; Resolve terrain and write contact bits.
81:BD81   8   8   JSL $849B03       ; Check body contact.
81:BD85   8   8   JSL $849B43       ; Check weapons.
81:BD89   8   8   BEQ $81:BD94      ; Zero result proceeds to terrain flags.
81:BD8B   8   8   BPL $81:BD94      ; A positive hit also proceeds.
81:BD8D   8   8   JSR $BF8F         ; A negative result requests fragments.
81:BD90   8   8   JML $8283A3       ; Clear this projectile.
```

### 81:BD94

A floor flag advances phase by two. A side flag can still retire the same record.

```asm
; Source    M   X   Instruction       Interpretation
81:BD94   8   8   LDA $2B
81:BD96   8   8   AND #$04
81:BD98   8   8   BEQ $81:BDA4      ; When ground bit two is clear, skip phase adjustment.
81:BD9A   8   8   INC $01
81:BD9C   8   8   INC $01           ; Two byte increments advance six to eight or eight to ten.
81:BD9E   8   8   LDA #$02
81:BDA0   8   8   STA $1D           ; Store the high byte of upward rate $0200.
81:BDA2   8   8   STZ $1C           ; Clear the low byte.
81:BDA4   8   8   LDA $2B
81:BDA6   8   8   AND #$03
81:BDA8   8   8   BEQ $81:BDB7      ; Without either side bit, submit normally.
81:BDAA   8   8   LDA #$4C
81:BDAC   8   8   JSL $8088A2       ; Issue the collision control request.
81:BDB0   8   8   JSR $BF8F         ; Spawn fragments if space is available.
81:BDB3   8   8   JML $8283A3       ; Release on a side collision.
```

### 81:BDB7

Sculpture submission after motion.

```asm
; Source    M   X   Instruction       Interpretation
81:BDB7   8   8   JML $8280B4       ; Refresh visibility.
```

### 82:81E8

The first motion call begins with zero vertical rate and step $40.

```asm
; Source    M   X   Instruction       Interpretation
82:81E8   8   8   PHP
82:81E9   8   8   REP #$20
82:81EB  16   8   SEC
82:81EC  16   8   LDA $1E           ; Read the vertical step and its adjacent byte.
82:81EE  16   8   AND #$00FF        ; Keep only the unsigned low byte.
82:81F1  16   8   SBC $1C           ; Subtract the old signed vertical rate.
82:81F3  16   8   EOR #$FFFF
82:81F6  16   8   INC A             ; Complement then increment to obtain old rate minus step.
82:81F7  16   8   STA $1C           ; The first three unobstructed rates are -64, -128 and -192 subpixels.
82:81F9  16   8   BRA $82:820B      ; Join the common integrator. It adds horizontal rate to X and subtracts vertical rate from Y.
```

### 82:820B

Update both 16.8 coordinates, preserving sign extension and the caller status.

```asm
; Source    M   X   Instruction       Interpretation
82:820B  16   8   REP #$21
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A           ; Add the signed X rate to the lower position word.
82:8211  16   8   STA $04           ; Store fraction and low X byte.
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B
82:8219   8   8   BPL $82:821C      ; Skip sign extension for nonnegative X rate.
82:821B   8   8   DEC A             ; Use $FF for the negative extension.
82:821C   8   8   ADC $06
82:821E   8   8   STA $06           ; Store high X with carry.
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract the vertical rate from the low Y word, including the retained fraction.
82:8227  16   8   STA $07           ; Commit the Y fraction and low integer byte.
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000         ; Prepare zero extension.
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235      ; A nonnegative rate keeps zero.
82:8232   8   8   DEC $0000         ; Use $FF for negative extension.
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000
82:823A   8   8   STA $09           ; Write high Y with borrow.
82:823C   8   8   PLP               ; Restore entry widths and flags.
```

### 82:823D

Return from the integrator under the caller status.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; Return to the terrain call.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/parity/native-code/x1/x1-chill-penguin.md`
- `docs/parity/penguin-fight/README.md`
- `XSharp/Engine/Entities/Enemies/Bosses/ChillPenguin/ChillPenguin.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/ChillPenguin/PenguinSnow.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/ChillPenguin/PenguinSculpture.cs`
- `XSharp.Tests/ChillPenguinAttackTests.cs`
- `XSharp/Engine/Entities/SnesObjectPoolController.cs`
- `XSharpShared/Engine/Parity/ContentObjectSlotPool.cs`
- `tools/parity/audit_x1_penguin_fight.py`
- `docs/parity/penguin-fight/native/metadata.json`
- `docs/parity/penguin-fight/native/scene.bin.gz`

## Open questions

- Revision boundary. The listing comes from USA 1.0. The checked-in Penguin Fight trace is BSNESv115+ USA Rev 1, ROM SHA-1 C65216760BA99178100A10D98457CF11496C2097. Its indices and observations below are evidence for that trace only. No new emulator playback or managed replay was run.
- Both observed pairs face left and have three free records before the puff. Right-facing placement, one- and two-slot starvation and a stale nonzero phase on an inactive record follow from the branches. They were not observed in those two attacks. The first-word tests were checked separately for all 256 vacancy masks with and without a pending puff.
- ChillPenguin.OnBlowing uses offsets (48,-16) and (80,-16) at callback tick 104. It calls the sculpture spawns before ShootSnow on that tick, when (104 - 44) modulo eight equals four. The native path attempts snow first. RejectBreath tests two managed references on entry. The ROM scans all eight records for any active nonzero-subtype $1A, without testing owner identity. The inspected spawn methods do not show a shared first-free reservation or an application of retained slot fractions. The engine has those capabilities in SnesObjectPoolController and ContentObjectSlotPool. Actual managed scheduling and slot contention need a separate comparison.
- The managed 56-update gravity constant matches the interval from publication to first fractional descent in both stored attacks. This alone does not prove identical callback scheduling. The existing check_breath audit compares spawning counts by subtype and live puff integer positions during the first breath. It does not compare this three-way slot order, both sculpture fractions or second-breath descent. Later motion and fragment behavior are outside the constructor review.

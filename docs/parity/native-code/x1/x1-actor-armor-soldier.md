# X1 — Armor Soldier boarding, pursuit and pilot fire

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. Enemy $2F dispatches through $80:F951 to $80:FAB2 and $83:C5AB. A same-ID scan precedes most subtype routing. The vacant vehicle path writes actor X + 32 for a player strictly to the left and X - 31 otherwise because CPX carry survives through TSB into ADC. Mounted pursuit moves before testing distances of 112 and 53 pixels. The stolen-vehicle pilot runs state $14 in the same actor slot. Its $15 shot requests one of eight separate slots and skips allocation on exhaustion without skipping animation processing. The 13 original stage streams contain ten type 3 placements of $2F. Stages 2 and 8 have three and two respectively, and decimal stage 10 has five. Two use subtype $01 and eight use $00. No high-bit subtype was found in those streams.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Enemy direct page, stride $40 | +$01 | 1 | Outer phase byte offset 0, 2 or 4. | `83:C5AB`, `82:827F`, `83:C680` |
| Enemy direct page, stride $40 | +$02 | 1 | Even action offset $00 through $1A. Reused as the death latch. | `83:C667`, `83:86F1`, `83:C921`, `83:C682`, `83:CAAF` |
| Enemy direct page, stride $40 | +$03 | 1 | Entry latch or subtable offset. The direct air-punch exit preserves this byte. | `83:86F3`, `83:C6EC`, `83:C9E6`, `83:C9F7`, `83:CA45` |
| Enemy direct page, stride $40 | +$05 | 2 | Unsigned integer X. Actor +$04 holds the fractional byte. | `83:C610`, `83:C61D`, `83:CB0C`, `83:CB34`, `83:CA2E` |
| Enemy direct page, stride $40 | +$08 | 2 | Integer Y. Boarding subtracts eight, initial occupied setup subtracts sixteen. | `83:C650`, `83:C79D`, `83:CA1B` |
| Enemy direct page, stride $40 | +$0A | 1 | Enemy ID $2F. Matching actors are counted independently of subtype. | `80:D556`, `84:A1E2`, `83:CB82` |
| Enemy direct page, stride $40 | +$0B | 1 | Subtype $01 bypasses duplicate rejection. Zero permits a pilot. Bit 7 selects occupied armor. | `83:C5B6`, `83:C5BA`, `83:C5F9`, `83:C633`, `83:C63B` |
| Enemy direct page, stride $40 | +$0F | 1 | Bit 7 ends scripts, bit 6 gates punch or shot, bits 4..5 select the punch box. | `83:CB6C`, `83:CB74`, `83:CA02`, `83:CA35` |
| Enemy direct page, stride $40 | +$10 | 1 | Bit 6 indicates occupied armor. Bit 7 suppresses the jump reversal roll once. | `83:C784`, `83:C7DE`, `83:C86B`, `83:C89A`, `83:C8B2`, `83:CAB5` |
| Enemy direct page, stride $40 | +$1A | 2 | Signed horizontal velocity in units of 1/256 pixel per update. | `83:C764`, `83:CB26`, `83:C8AC`, `83:C942` |
| Enemy direct page, stride $40 | +$1C | 2 | Signed vertical velocity in 8.8 units. | `83:C769`, `83:C8B6`, `83:C8BA`, `83:CA70` |
| Enemy direct page, stride $40 | +$20 | 2 | Collision selector temporarily changed during a punch. | `83:C5EC`, `83:C7A2`, `83:CB7C`, `83:CB9E` |
| Enemy direct page, stride $40 | +$26 | 1 | Contact damage, restored to one after the punch helper. | `83:C5D5`, `83:CB8A`, `83:CBA2` |
| Enemy direct page, stride $40 | +$27 | 1 | Low seven bits contain health. | `83:C5D9`, `83:C647`, `83:C73A`, `83:C788` |
| Enemy direct page, stride $40 | +$2B | 1 | Two side bits, floor $04, ceiling $08. | `83:C76F`, `83:C779`, `83:C865`, `83:C8D7`, `83:C90A`, `83:C9B7` |
| Enemy direct page, stride $40 | +$31 | 1 | Count of successful dash effects, limited to four. | `83:C946`, `83:CDB8`, `83:CDCB` |
| Enemy direct page, stride $40 | +$33 | 1 | Facing $40 right, zero left, tested by word BIT at +$32. | `83:CB12`, `83:CB1F`, `83:CA14`, `83:CA26` |
| Enemy direct page, stride $40 | +$34 | 1 | Byte countdown shared by alert, idle, dash and dash punch, gunner recovery and death. | `83:C71D`, `83:C7F7`, `83:C950`, `83:C9A4`, `83:C9F1`, `83:CA3B`, `83:CABB` |
| Low WRAM | $0E18 | 1 | Fixed neutral vehicle active byte. | `83:C5FD`, `83:C602`, `83:C78A` |
| Low WRAM | $0E1D | 2 | Vehicle integer X. Incoming carry adjusts the -32 immediate to -31. | `83:C61F`, `83:C755` |
| Low WRAM | $0E22 | 1 | Vehicle bit 6 changes the existing soldier to state $14. | `83:CAF8`, `83:CAFB` |
| Secondary record in X, stride $20 | +$0C | 2 | Parent direct page copied from TDC on successful ID $2C creation. | `83:CD38`, `83:CD39` |
| Projectile $15, stride $40 | +$10 | 1 | Lifetime initialized to 42, decremented only on later calls. | `81:B3B2`, `81:B3BF` |
| Projectile $15, stride $40 | +$11 | 1 | Bit $40 copied from the pilot before speed selection. | `83:CA16`, `81:B389`, `81:B3A0` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F951` | `B2 FA` | `80` | `80:FAB2` | `80:D55A` | Enemy directory $F8F3 + 2 * $2F. |
| `80:F7BD` | `5D F8` | `80` | `80:F85D` | `80:D4FD` | Projectile directory $F793 + 2 * $15. |
| `83:C5B0` | `B6 C5` | `83` | `83:C5B6` | `83:C5AD` | Bank $83 word at byte offset $00 selects setup. |
| `83:C5B2` | `55 C6` | `83` | `83:C655` | `83:C5AD` | Bank $83 word at byte offset $02 selects active. |
| `83:C5B4` | `AB CA` | `83` | `83:CAAB` | `83:C5AD` | Bank $83 word at byte offset $04 selects death. |
| `83:C6D0` | `EC C6` | `83` | `83:C6EC` | `83:C669` | Bank $83 word at byte offset $00 selects wait. |
| `83:C6D2` | `46 C7` | `83` | `83:C746` | `83:C669` | Bank $83 word at byte offset $02 selects board. |
| `83:C6D4` | `B0 C7` | `83` | `83:C7B0` | `83:C669` | Bank $83 word at byte offset $04 selects settle. |
| `83:C6D6` | `D6 C7` | `83` | `83:C7D6` | `83:C669` | Bank $83 word at byte offset $06 selects idle. |
| `83:C6D8` | `10 C8` | `83` | `83:C810` | `83:C669` | Bank $83 word at byte offset $08 selects punch. |
| `83:C6DA` | `2D C8` | `83` | `83:C82D` | `83:C669` | Bank $83 word at byte offset $0A selects pursuit. |
| `83:C6DC` | `92 C8` | `83` | `83:C892` | `83:C669` | Bank $83 word at byte offset $0C selects jump. |
| `83:C6DE` | `F4 C8` | `83` | `83:C8F4` | `83:C669` | Bank $83 word at byte offset $0E selects air-punch. |
| `83:C6E0` | `30 C9` | `83` | `83:C930` | `83:C669` | Bank $83 word at byte offset $10 selects dash. |
| `83:C6E2` | `98 C9` | `83` | `83:C998` | `83:C669` | Bank $83 word at byte offset $12 selects dash-punch. |
| `83:C6E4` | `E6 C9` | `83` | `83:C9E6` | `83:C669` | Bank $83 word at byte offset $14 selects gunner. |
| `83:C6E6` | `4C CA` | `83` | `83:CA4C` | `83:C669` | Bank $83 word at byte offset $16 selects fall. |
| `83:C6E8` | `79 CA` | `83` | `83:CA79` | `83:C669` | Bank $83 word at byte offset $18 selects land. |
| `83:C6EA` | `CC C9` | `83` | `83:C9CC` | `83:C669` | Bank $83 word at byte offset $1A selects recover. |
| `83:C6F4` | `FA C6` | `83` | `83:C6FA` | `83:C6EE` | Bank $83 word at byte offset $00 selects setup. |
| `83:C6F6` | `04 C7` | `83` | `83:C704` | `83:C6EE` | Bank $83 word at byte offset $02 selects range. |
| `83:C6F8` | `27 C7` | `83` | `83:C727` | `83:C6EE` | Bank $83 word at byte offset $04 selects countdown. |
| `83:C9EB` | `F5 C9` | `83` | `83:C9F5` | `83:C9E8` | Bank $83 word at byte offset $00 selects setup. |
| `83:C9ED` | `02 CA` | `83` | `83:CA02` | `83:C9E8` | Bank $83 word at byte offset $02 selects fire. |
| `83:C9EF` | `F1 C9` | `83` | `83:C9F1` | `83:C9E8` | Bank $83 word at byte offset $04 selects recovery. |
| `80:FAB3` | `AB C5 83` | encoded | `83:C5AB` | `80:FAB2` | Enemy controller. |
| `80:F85E` | `79 B3 81` | encoded | `81:B379` | `80:F85D` | Projectile controller. |
| `83:C5BD` | `D0 A1 84` | encoded | `84:A1D0` | `83:C5BC` | Same-ID scan. |
| `83:C5C8` | `7D 82 82` | encoded | `82:827D` | `83:C5C7` | Shared initializer. |
| `83:C77E` | `F8 CA` | `83` | `83:CAF8` | `83:C77D` | Vehicle check. |
| `83:C849` | `17 CB` | `83` | `83:CB17` | `83:C848` | Pursuit setup. |
| `83:C855` | `2B CB` | `83` | `83:CB2B` | `83:C854` | Distance gate. |
| `83:C85F` | `42 CB` | `83` | `83:CB42` | `83:C85E` | Threat gate. |
| `83:CA00` | `05 CB` | `83` | `83:CB05` | `83:C9FF` | Facing update. |
| `83:CA07` | `58 83 82` | encoded | `82:8358` | `83:CA06` | Shot pool search. |
| `83:CD1C` | `D3 82 82` | encoded | `82:82D3` | `83:CD1B` | Secondary pool search. |
| `83:C8C9` | `18 CD` | `83` | `83:CD18` | `83:C8C8` | Linked child setup. |
| `83:C959` | `B3 CD` | `83` | `83:CDB3` | `83:C958` | Dash effects. |
| `81:B3CA` | `A3 83 82` | encoded | `82:83A3` | `81:B3C9` | Shot retirement. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D24D

Projectile pass selection before the enemy pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D24D   8   8   LDX $1F14         ; Test $1F14.
80:D250   8   8   BEQ $80:D257      ; Zero selects the ordinary projectile range.
80:D252   8   8   JSR $D4C0         ; Alternate pass when set.
80:D255   8   8   BRA $80:D25A      ; Rejoin at the intervening object pass.
```

### 80:D257

Normal projectile pass and intervening object selection.

```asm
; Source    M   X   Instruction       Interpretation
80:D257   8   8   JSR $D4A3         ; Call the $1428 pool before checking $1F15.
80:D25A   8   8   LDX $1F16
80:D25D   8   8   BEQ $80:D264      ; Zero chooses $D2F4.
80:D25F   8   8   JSR $D316         ; Alternate object pass.
80:D262   8   8   BRA $80:D267      ; Continue to the enemy selector.
```

### 80:D264

Ordinary object path and enemy selection.

```asm
; Source    M   X   Instruction       Interpretation
80:D264   8   8   JSR $D2F4         ; Run the intervening pass.
80:D267   8   8   LDX $1F15
80:D26A   8   8   BEQ $80:D271      ; Zero selects the ordinary enemy range.
80:D26C   8   8   JSR $D51D         ; Alternate pass when set.
80:D26F   8   8   BRA $80:D274      ; Skip the ordinary call.
```

### 80:D271

Ordinary enemy call.

```asm
; Source    M   X   Instruction       Interpretation
80:D271   8   8   JSR $D500         ; The earlier projectile pass has already run on this path.
```

### 80:D500

Fifteen enemy records at stride $40. SEP restores byte widths for each dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68
80:D505  16   8   TCD               ; Install D from the current address.
80:D506  16   8   SEP #$30
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Skip a zero active byte.
80:D50C   8   8   JSR $D546         ; Dispatch the active enemy.
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; Step one record.
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505      ; Stop before $1228.
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D546

Enemy ID directory in the program bank.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Snapshot integer X at +$22.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Snapshot Y at +$24.
80:D550  16   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear bit 7 of +$0E.
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A             ; Double ID $2F into byte offset $5E.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Read the program-bank word at $80:F951.
```

### 80:FAB2

Enemy $2F veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:FAB2   8   8   JSL $83C5AB       ; Long call to the controller.
80:FAB6   8   8   RTS               ; Return to the enemy loop.
```

### 83:C5AB

Three phase words indexed by unsigned byte offset.

```asm
; Source    M   X   Instruction       Interpretation
83:C5AB   8   8   LDX $01           ; Load +$01.
83:C5AD   8   8   JMP ($C5B0,X)     ; Offsets 0, 2 and 4 select setup, active and death.
```

### 83:C5B6

Check other occupied records before assigning the fixed vehicle.

```asm
; Source    M   X   Instruction       Interpretation
83:C5B6   8   8   LDA $0B
83:C5B8   8   8   CMP #$01
83:C5BA   8   8   BEQ $83:C5C7      ; Subtype $01 bypasses the duplicate scan.
83:C5BC   8   8   JSL $84A1D0       ; Count bytes of other same-ID records.
83:C5C0   8   8   TYA
83:C5C1   8   8   BEQ $83:C5C7      ; Zero permits setup.
83:C5C3   8   8   JML $828387       ; Any other match sends the current slot to release.
```

### 84:A1D0

Same-ID scan returns twice the count of other matches. Both registers return to byte mode.

```asm
; Source    M   X   Instruction       Interpretation
84:A1D0   8   8   REP #$30
84:A1D2  16  16   LDY #$0000        ; Clear the output byte offset.
84:A1D5  16  16   LDX #$0E68
84:A1D8  16  16   LDA $0000,X       ; Read the active and phase pair together.
84:A1DB  16  16   BEQ $84:A1F7      ; Ignore a zero word.
84:A1DD  16  16   SEP #$20
84:A1DF   8  16   LDA $000A,X
84:A1E2   8  16   CMP $0A           ; Compare candidate ID with caller +$0A.
84:A1E4   8  16   REP #$20
84:A1E6  16  16   BNE $84:A1F7      ; Mismatches skip the candidate.
84:A1E8  16  16   TXA
84:A1E9  16  16   STA $0000,Y       ; Write its address to absolute scratch indexed by Y.
84:A1EC  16  16   TDC
84:A1ED  16  16   STA $002C         ; Save the caller direct page for comparison.
84:A1F0  16  16   CPX $002C
84:A1F3  16  16   BEQ $84:A1F7      ; Self writes scratch but does not advance Y.
84:A1F5  16  16   INY               ; Count a different slot by two bytes.
84:A1F6  16  16   INY
84:A1F7  16  16   TXA
84:A1F8  16  16   CLC
84:A1F9  16  16   ADC #$0040        ; Advance X by $40.
84:A1FC  16  16   TAX
84:A1FD  16  16   CMP #$1228
84:A200  16  16   BCC $84:A1D8      ; Scan through $11E8 inclusive.
84:A202  16  16   SEP #$30          ; Return with byte indexes.
84:A204   8   8   RTL
```

### 83:C5C7

Initialize the soldier and optionally place the fixed neutral vehicle. Entry is byte mode. REP #$31 widens A and indexes and clears carry before CPX sets it again.

```asm
; Source    M   X   Instruction       Interpretation
83:C5C7   8   8   JSL $82827D       ; Shared initializer sets active phase $02.
83:C5CB   8   8   LDA #$04
83:C5CD   8   8   STA $12
83:C5CF   8   8   STZ $33           ; Clear facing.
83:C5D1   8   8   STZ $2F
83:C5D3   8   8   LDA #$02
83:C5D5   8   8   STA $26           ; Start with contact value 2.
83:C5D7   8   8   LDA #$03
83:C5D9   8   8   STA $27           ; Foot health 3.
83:C5DB   8   8   STA $3B
83:C5DD   8   8   LDA #$03
83:C5DF   8   8   STA $28
83:C5E1   8   8   STZ $35
83:C5E3   8   8   STZ $10           ; Clear armor flags.
83:C5E5   8   8   STZ $32
83:C5E7   8   8   REP #$20
83:C5E9  16   8   LDA #$CF31
83:C5EC  16   8   STA $20           ; Initial collision word $CF31.
83:C5EE  16   8   STZ $36
83:C5F0  16   8   STZ $38
83:C5F2  16   8   LDA #$0040
83:C5F5  16   8   STA $1E           ; Set acceleration word $0040.
83:C5F7  16   8   SEP #$20
83:C5F9   8   8   LDA $0B
83:C5FB   8   8   BMI $83:C63B      ; Negative subtype skips the neutral vehicle.
83:C5FD   8   8   LDA $0E18
83:C600   8   8   BNE $83:C63B      ; A busy fixed slot also skips creation.
83:C602   8   8   INC $0E18         ; Activate the vehicle at $0E18.
83:C605   8   8   STZ $0E4B         ; Clear its facing byte.
83:C608   8   8   REP #$31
83:C60A  16  16   LDA #$0020
83:C60D  16  16   LDX $0BAD         ; Read integer player X.
83:C610  16  16   CPX $05           ; CPX sets carry for player X >= actor X.
83:C612  16  16   BCC $83:C61D      ; Player left keeps +32 and carry clear.
83:C614  16  16   LDA #$0040
83:C617  16  16   TSB $0E4B         ; TSB sets facing bit $40 and updates Z. Carry remains set on this path.
83:C61A  16  16   LDA #$FFE0        ; Load -32 without changing carry.
83:C61D  16  16   ADC $05           ; Add actor X plus the surviving carry. Right or equal produces actor X - 31.
83:C61F  16  16   STA $0E1D         ; Write only the integer vehicle X word.
83:C622  16  16   LDA $08
83:C624  16  16   CLC               ; Clear carry explicitly before the Y adjustment.
83:C625  16  16   ADC #$FFF0
83:C628  16  16   STA $0E20         ; Store actor Y - 16.
83:C62B  16  16   STZ $0E19         ; Clear the next four vehicle bytes using two word stores.
83:C62E  16  16   STZ $0E1B
83:C631  16  16   SEP #$30
83:C633   8   8   LDA $0B
83:C635   8   8   BEQ $83:C654      ; Subtype zero keeps the soldier.
83:C637   8   8   JML $828387       ; Release a nonzero unarmored placement after creating the vehicle.
```

### 83:C63B

Non-placement branch distinguishes a busy fixed slot from an occupied subtype.

```asm
; Source    M   X   Instruction       Interpretation
83:C63B   8   8   LDA $0B
83:C63D   8   8   BMI $83:C641      ; Any high-bit subtype enters occupied setup.
83:C63F   8   8   BNE $83:C637      ; A nonzero positive subtype with a busy vehicle releases the actor.
83:C641   8   8   LDA #$06
83:C643   8   8   STA $02           ; Subtype zero with a busy vehicle also reaches state $06.
83:C645   8   8   LDA #$10
83:C647   8   8   STA $27           ; Set health 16.
83:C649   8   8   REP #$21
83:C64B  16   8   LDA $08
83:C64D  16   8   ADC #$FFF0
83:C650  16   8   STA $08           ; Apply the independent Y - 16 correction to the soldier.
83:C652  16   8   SEP #$20
83:C654   8   8   RTL
```

### 82:827D

Common enemy phase initializer. Table reads use the caller data bank.

```asm
; Source    M   X   Instruction       Interpretation
82:827D   8   8   LDA #$02
82:827F   8   8   STA $01           ; Set phase 2.
82:8281   8   8   LDA #$03
82:8283   8   8   STA $28
82:8285   8   8   LDA $0A
82:8287   8   8   DEC A             ; Convert one-based ID to a zero-based index.
82:8288   8   8   ASL A
82:8289   8   8   TAX
82:828A   8   8   LDA $A5E4,X       ; Read the first byte at DB:$A5E4 + 2 * (ID - 1).
82:828D   8   8   STA $16
82:828F   8   8   LDA $A5E5,X       ; The second byte selects the two bank $7F lookup bases.
82:8292   8   8   TAX
82:8293   8   8   LDA $7F8200,X
82:8297   8   8   STA $18
82:8299   8   8   LDA $7F8300,X
82:829D   8   8   STA $11           ; Store actor flags.
82:829F   8   8   STZ $30
82:82A1   8   8   REP #$20
82:82A3  16   8   STZ $1A           ; Clear both velocity words and the acceleration pair.
82:82A5  16   8   STZ $1C
82:82A7  16   8   STZ $1E
82:82A9  16   8   SEP #$20          ; Restore byte A.
82:82AB   8   8   RTL
```

### 83:C655

Retention is checked before AI.

```asm
; Source    M   X   Instruction       Interpretation
83:C655   8   8   JSL $82806E       ; Test the shared camera margin.
83:C659   8   8   BCC $83:C65F      ; Carry clear admits an active update.
83:C65B   8   8   JML $828387       ; Release on a miss.
```

### 83:C65F

Active state selection in bank $83.

```asm
; Source    M   X   Instruction       Interpretation
83:C65F   8   8   LDA $7F8349
83:C663   8   8   ORA $33           ; Merge facing with the shared flag byte.
83:C665   8   8   STA $11
83:C667   8   8   LDX $02           ; Read the even state offset.
83:C669   8   8   JSR ($C6D0,X)     ; Call one of fourteen consecutive state words. No bounds check is visible.
```

### 83:C66C

Post-AI presentation and damage result. Entry indexes vary after gunner allocation. No index-width immediate occurs in this block.

```asm
; Source    M   X   Instruction       Interpretation
83:C66C   8   8   JSL $8280B4       ; Call the presentation gate before recording health.
83:C670   8   8   LDA $27
83:C672   8   8   AND #$7F
83:C674   8   8   STA $3B           ; Snapshot seven health bits.
83:C676   8   8   JSL $849B43       ; Check incoming damage.
83:C67A   8   8   BEQ $83:C6BA      ; Zero result skips the hit response.
83:C67C   8   8   BPL $83:C685      ; Positive result processes a hit.
83:C67E   8   8   LDA #$04
83:C680   8   8   STA $01           ; Negative result selects death phase 4.
83:C682   8   8   STZ $02           ; Clear +$02 for its first visit.
83:C684   8   8   RTL
```

### 83:C685

Hit response for the occupied state.

```asm
; Source    M   X   Instruction       Interpretation
83:C685   8   8   LDA #$0E
83:C687   8   8   TRB $11           ; Clear flag bits selected by $0E.
83:C689   8   8   BIT $10
83:C68B   8   8   BVC $83:C6BA      ; Skip armor response when +$10 bit 6 is clear.
83:C68D   8   8   LDA $1F1B
83:C690   8   8   STA $3A           ; Save the hit direction and copy it to +$33.
83:C692   8   8   STA $33
83:C694   8   8   LDA #$0D
83:C696   8   8   JSR $CD18         ; Request a linked $2C child with subtype $0D.
83:C699   8   8   LDA $1F1D
83:C69C   8   8   CMP #$19
83:C69E   8   8   BEQ $83:C6A4      ; Select the shared alternate command for hit class $19.
83:C6A0   8   8   CMP #$1A
83:C6A2   8   8   BNE $83:C6A8      ; Only $1A also takes this alternate value.
83:C6A4   8   8   LDA #$3C
83:C6A6   8   8   BRA $83:C6AA      ; Join the service call.
```

### 83:C6A8

The hit counter and recoil are processed after the selected action.

```asm
; Source    M   X   Instruction       Interpretation
83:C6A8   8   8   LDA #$09
83:C6AA   8   8   JSL $8088A2       ; Issue the service request.
83:C6AE   8   8   LDA #$06
83:C6B0   8   8   STA $35           ; Start the counter at 6.
83:C6B2   8   8   LDA #$05
83:C6B4   8   8   STA $28           ; Set +$28 to 5.
83:C6B6   8   8   LDA #$02
83:C6B8   8   8   STA $32           ; Select recoil offset 2.
83:C6BA   8   8   JSR $CBA5         ; Decrement the new timer on this same path.
83:C6BD   8   8   JSR $CBB2         ; Call recoil dispatch.
83:C6C0   8   8   LDA $11
83:C6C2   8   8   AND #$3F
83:C6C4   8   8   ORA $33
83:C6C6   8   8   STA $11           ; Rebuild orientation bits.
83:C6C8   8   8   JSL $849B03       ; Run contact processing.
83:C6CC   8   8   JML $8491BE       ; Tail transfer to the terrain service.
```

### 83:CBA5

Hit counter.

```asm
; Source    M   X   Instruction       Interpretation
83:CBA5   8   8   LDA $35
83:CBA7   8   8   BEQ $83:CBB1      ; Return if zero.
83:CBA9   8   8   DEC $35
83:CBAB   8   8   BNE $83:CBB1      ; Only the transition to zero restores +$28.
83:CBAD   8   8   LDA #$03
83:CBAF   8   8   STA $28           ; Write 3.
83:CBB1   8   8   RTS
```

### 83:86F1

State-change helper used by tail jumps.

```asm
; Source    M   X   Instruction       Interpretation
83:86F1   8   8   STA $02           ; Store next state from A.
83:86F3   8   8   STZ $03           ; Reset its phase to zero. STZ leaves the prior Z flag unchanged.
83:86F5   8   8   RTS
```

### 83:C6EC

Waiting state dispatch and vehicle check.

```asm
; Source    M   X   Instruction       Interpretation
83:C6EC   8   8   LDX $03
83:C6EE   8   8   JSR ($C6F4,X)     ; Use +$03 as an unscaled byte offset.
83:C6F1   8   8   JMP $CAF8         ; Check ownership after the selected wait action.
```

### 83:C6FA

Alert phase 0 enters the phase 2 distance test immediately.

```asm
; Source    M   X   Instruction       Interpretation
83:C6FA   8   8   LDA #$02
83:C6FC   8   8   STA $03           ; Set phase 2.
83:C6FE   8   8   LDA #$18
83:C700   8   8   JSL $848F07       ; Request sequence $18.
83:C704   8   8   REP #$20
83:C706  16   8   LDA $0BAD
83:C709  16   8   SEC
83:C70A  16   8   SBC $05           ; Subtract integer actor X from player X.
83:C70C  16   8   CLC
83:C70D  16   8   ADC #$0060
83:C710  16   8   CMP #$00C0        ; Compare the biased word with 192.
83:C713  16   8   SEP #$20
83:C715   8   8   BCS $83:C71F      ; Outside [-96,96) skip timer initialization.
83:C717   8   8   LDA #$04
83:C719   8   8   STA $03           ; Select phase 4.
83:C71B   8   8   LDA #$3C
83:C71D   8   8   STA $34           ; Seed 60 updates.
83:C71F   8   8   JSR $C738         ; Check health.
83:C722   8   8   JSL $848EEA       ; Advance the sequence.
83:C726   8   8   RTS
```

### 83:C727

Countdown continues after leaving alert range.

```asm
; Source    M   X   Instruction       Interpretation
83:C727   8   8   JSR $C738         ; Recheck health.
83:C72A   8   8   DEC $34           ; Decrement one byte.
83:C72C   8   8   BNE $83:C733      ; Continue animation if nonzero.
83:C72E   8   8   LDA #$02
83:C730   8   8   JMP $86F1         ; Request state 2 at expiry.
```

### 83:C733

Waiting animation.

```asm
; Source    M   X   Instruction       Interpretation
83:C733   8   8   JSL $848EEA       ; Advance without repeating the range check.
83:C737   8   8   RTS
```

### 83:C738

Foot health test.

```asm
; Source    M   X   Instruction       Interpretation
83:C738   8   8   LDA $27
83:C73A   8   8   AND #$7F          ; Mask the high bit.
83:C73C   8   8   CMP #$03
83:C73E   8   8   BEQ $83:C745      ; Exactly 3 skips the state change.
83:C740   8   8   LDA #$02
83:C742   8   8   JMP $86F1         ; Any other low-seven-bit value requests boarding.
```

### 83:C745

Health unchanged.

```asm
; Source    M   X   Instruction       Interpretation
83:C745   8   8   RTS               ; Return to the waiting caller.
```

### 83:C746

Boarding compares the vehicle X against the soldier, then checks occupancy only on ground contact.

```asm
; Source    M   X   Instruction       Interpretation
83:C746   8   8   LDX $03
83:C748   8   8   BNE $83:C777      ; Nonzero phase skips launch setup.
83:C74A   8   8   INC $03
83:C74C   8   8   LDA #$40
83:C74E   8   8   STA $33           ; Default to right.
83:C750   8   8   REP #$30
83:C752  16  16   LDA #$0100
83:C755  16  16   LDX $0E1D
83:C758  16  16   CPX $05
83:C75A  16  16   BCS $83:C764      ; Equality retains positive velocity.
83:C75C  16  16   LDA #$0040
83:C75F  16  16   TRB $33           ; Otherwise clear the facing bit.
83:C761  16  16   LDA #$FF00
83:C764  16  16   STA $1A           ; Store signed 8.8 X speed of +1 or -1 pixel per update.
83:C766  16  16   LDA #$0500
83:C769  16  16   STA $1C           ; Store vertical speed $0500.
83:C76B  16  16   SEP #$30
83:C76D   8   8   LDA #$04
83:C76F   8   8   TRB $2B           ; Clear floor bit 2.
83:C771   8   8   LDA #$1A
83:C773   8   8   JSL $848F07       ; Start the boarding sequence.
83:C777   8   8   LDA $2B
83:C779   8   8   BIT #$04
83:C77B   8   8   BEQ $83:C7AB      ; Without contact continue motion.
83:C77D   8   8   JSR $CAF8         ; Test rider status only after landing.
83:C780   8   8   BNE $83:C7AB      ; A state change still takes the motion tail on this visit.
83:C782   8   8   LDA #$40
83:C784   8   8   TSB $10           ; Mark the actor armored.
83:C786   8   8   LDA #$10
83:C788   8   8   STA $27           ; Raise health to 16.
83:C78A   8   8   STZ $0E18         ; Clear $0E18..$0E1B, consuming the fixed slot.
83:C78D   8   8   STZ $0E19
83:C790   8   8   STZ $0E1A
83:C793   8   8   STZ $0E1B
83:C796   8   8   REP #$21
83:C798  16   8   LDA $08
83:C79A  16   8   ADC #$FFF8
83:C79D  16   8   STA $08           ; Adjust the soldier Y by -8.
83:C79F  16   8   LDA #$CF3B
83:C7A2  16   8   STA $20           ; Select collision word $CF3B.
83:C7A4  16   8   SEP #$20
83:C7A6   8   8   LDA #$04
83:C7A8   8   8   JMP $86F1         ; Request cockpit state 4.
```

### 83:C7AB

Common motion tail.

```asm
; Source    M   X   Instruction       Interpretation
83:C7AB   8   8   JSL $828174       ; Call vertical and horizontal integration.
83:C7AF   8   8   RTS
```

### 83:CAF8

An occupied vehicle changes this actor into a gunner without allocating another pilot.

```asm
; Source    M   X   Instruction       Interpretation
83:CAF8   8   8   BIT $0E22         ; Sample bit 6 of $0E22 through V.
83:CAFB   8   8   BVC $83:CB02      ; Clear V returns zero.
83:CAFD   8   8   LDA #$14
83:CAFF   8   8   JMP $86F1         ; State $14 is nonzero and the state helper preserves Z through its stores.
```

### 83:CB02

Unoccupied return.

```asm
; Source    M   X   Instruction       Interpretation
83:CB02   8   8   LDA #$00          ; Return with Z set.
83:CB04   8   8   RTS
```

### 83:C7B0

Cockpit entry.

```asm
; Source    M   X   Instruction       Interpretation
83:C7B0   8   8   LDX $03
83:C7B2   8   8   BNE $83:C7C2      ; Skip setup after entry.
83:C7B4   8   8   INC $03
83:C7B6   8   8   LDA $33
83:C7B8   8   8   EOR #$40
83:C7BA   8   8   STA $33           ; Reverse facing once.
83:C7BC   8   8   LDA #$09
83:C7BE   8   8   JSL $848F07       ; Start sequence 9.
83:C7C2   8   8   LDA $0F
83:C7C4   8   8   BPL $83:C7CB      ; A clear end flag takes the active path.
83:C7C6   8   8   LDA #$06
83:C7C8   8   8   JMP $86F1         ; End flag selects occupied idle.
```

### 83:C7CB

Cockpit continuation.

```asm
; Source    M   X   Instruction       Interpretation
83:C7CB   8   8   LSR A
83:C7CC   8   8   BCC $83:C7D1      ; Skip the effect unless bit zero was set.
83:C7CE   8   8   JSR $CD41         ; Request a transient child.
83:C7D1   8   8   JSL $848EEA       ; Advance the sequence.
83:C7D5   8   8   RTS
```

### 83:C7D6

Occupied idle.

```asm
; Source    M   X   Instruction       Interpretation
83:C7D6   8   8   LDX $03
83:C7D8   8   8   BNE $83:C7F7      ; Subsequent visits start at DEC.
83:C7DA   8   8   INC $03
83:C7DC   8   8   LDA #$40
83:C7DE   8   8   TSB $10           ; Set armor bit 6.
83:C7E0   8   8   REP #$20
83:C7E2  16   8   LDA #$CF3B
83:C7E5  16   8   STA $20           ; Set the occupied collision word.
83:C7E7  16   8   SEP #$20
83:C7E9   8   8   JSL $849086       ; Sample RNG.
83:C7ED   8   8   AND #$3F
83:C7EF   8   8   STA $34           ; Store its low six bits.
83:C7F1   8   8   LDA #$00
83:C7F3   8   8   JSL $848F07       ; Start sequence zero.
83:C7F7   8   8   DEC $34           ; Decrement immediately. Initial zero wraps to 255.
83:C7F9   8   8   BNE $83:C800      ; Nonzero checks ground.
83:C7FB   8   8   LDA #$0A
83:C7FD   8   8   JMP $86F1         ; Expiry chooses pursuit before the ground check.
```

### 83:C800

Idle ground check.

```asm
; Source    M   X   Instruction       Interpretation
83:C800   8   8   LDA $2B
83:C802   8   8   BIT #$04
83:C804   8   8   BNE $83:C80F      ; Floor contact keeps idle.
83:C806   8   8   STZ $1C           ; Otherwise clear vertical velocity.
83:C808   8   8   STZ $1D
83:C80A   8   8   LDA #$16
83:C80C   8   8   JMP $86F1         ; Request falling state $16.
```

### 83:C80F

Idle stays active.

```asm
; Source    M   X   Instruction       Interpretation
83:C80F   8   8   RTS               ; Return without changing state.
```

### 83:C810

Stationary punch.

```asm
; Source    M   X   Instruction       Interpretation
83:C810   8   8   LDX $03
83:C812   8   8   BNE $83:C81C      ; Skip initial setup after entry.
83:C814   8   8   INC $03
83:C816   8   8   LDA #$02
83:C818   8   8   JSL $848F07       ; Start sequence 2.
83:C81C   8   8   LDA $0F
83:C81E   8   8   BPL $83:C825      ; Until its end bit appears, process the punch.
83:C820   8   8   LDA #$06
83:C822   8   8   JMP $86F1         ; Return to idle at completion.
```

### 83:C825

Active punch update.

```asm
; Source    M   X   Instruction       Interpretation
83:C825   8   8   JSR $CB6C         ; Test the current hit flag.
83:C828   8   8   JSL $848EEA       ; Advance afterward.
83:C82C   8   8   RTS
```

### 83:C82D

Ground pursuit.

```asm
; Source    M   X   Instruction       Interpretation
83:C82D   8   8   LDX $03
83:C82F   8   8   BNE $83:C839      ; Continue at the contact test.
83:C831   8   8   INC $03
83:C833   8   8   LDA #$01
83:C835   8   8   JSL $848F07       ; Start sequence 1.
83:C839   8   8   LDA $2B
83:C83B   8   8   BIT #$04
83:C83D   8   8   BNE $83:C848      ; Contact permits movement.
83:C83F   8   8   STZ $1C           ; Otherwise clear vertical speed.
83:C841   8   8   STZ $1D
83:C843   8   8   LDA #$16
83:C845   8   8   JMP $86F1         ; Enter falling state $16.
```

### 83:C848

Pursuit moves first, then measures distance.

```asm
; Source    M   X   Instruction       Interpretation
83:C848   8   8   JSR $CB17         ; Face X and load signed speed.
83:C84B   8   8   JSL $82823E       ; Integrate horizontal position before the first comparison.
83:C84F   8   8   LDA #$00
83:C851   8   8   XBA               ; Put zero in the hidden high byte of A.
83:C852   8   8   LDA #$70
83:C854   8   8   JSR $CB2B         ; Test integer distance against 112.
83:C857   8   8   BCC $83:C85E      ; If below 112, test threats.
83:C859   8   8   LDA #$10
83:C85B   8   8   JMP $86F1         ; At least 112 requests dash $10.
```

### 83:C85E

Threat priority.

```asm
; Source    M   X   Instruction       Interpretation
83:C85E   8   8   JSR $CB42         ; Test height and player flags first.
83:C861   8   8   BCS $83:C86D      ; Carry skips the separate side-contact test.
83:C863   8   8   LDA $2B
83:C865   8   8   BIT #$03
83:C867   8   8   BEQ $83:C872      ; Neither side bit set permits the close-range check.
83:C869   8   8   LDA #$80
83:C86B   8   8   TSB $10           ; A side wall sets the forced-jump flag.
83:C86D   8   8   LDA #$0C
83:C86F   8   8   JMP $86F1         ; Request jump $0C.
```

### 83:C872

Pursuit short range.

```asm
; Source    M   X   Instruction       Interpretation
83:C872   8   8   LDA #$00
83:C874   8   8   XBA
83:C875   8   8   LDA #$35
83:C877   8   8   JSR $CB2B         ; Compare against 53.
83:C87A   8   8   BCS $83:C881      ; Equality continues walking.
83:C87C   8   8   LDA #$08
83:C87E   8   8   JMP $86F1         ; Below 53 request state 8.
```

### 83:C881

Walk continuation.

```asm
; Source    M   X   Instruction       Interpretation
83:C881   8   8   JSL $848EEA       ; Advance the sequence.
83:C885   8   8   LDA $0F
83:C887   8   8   AND #$03
83:C889   8   8   BEQ $83:C891      ; Skip the service request when the low two bits are zero.
83:C88B   8   8   ORA #$38
83:C88D   8   8   JSL $8088A2       ; Issue the flag-dependent command.
83:C891   8   8   RTS
```

### 83:CB05

Integer horizontal facing shared by pursuit and the pilot.

```asm
; Source    M   X   Instruction       Interpretation
83:CB05   8   8   REP #$20
83:CB07  16   8   LDX #$40          ; Use byte X for facing while A is wide.
83:CB09  16   8   LDA $0BAD
83:CB0C  16   8   CMP $05
83:CB0E  16   8   BCS $83:CB12      ; Player on the same integer X or to the right keeps $40.
83:CB10  16   8   LDX #$00
83:CB12  16   8   STX $33           ; Store facing once.
83:CB14  16   8   SEP #$20
83:CB16   8   8   RTS
```

### 83:CB17

Pursuit speed.

```asm
; Source    M   X   Instruction       Interpretation
83:CB17   8   8   JSR $CB05         ; Face the player.
83:CB1A   8   8   REP #$20
83:CB1C  16   8   LDA #$0178
83:CB1F  16   8   BIT $32           ; Word BIT uses V from +$33 bit 6.
83:CB21  16   8   BVS $83:CB26      ; Set V retains positive speed.
83:CB23  16   8   LDA #$FE88
83:CB26  16   8   STA $1A           ; Store signed $0178 or $FE88, equivalent to +/-376 subpixels.
83:CB28  16   8   SEP #$20
83:CB2A   8   8   RTS
```

### 83:CB2B

Threshold helper takes the full accumulator prepared by XBA at its callers.

```asm
; Source    M   X   Instruction       Interpretation
83:CB2B   8   8   REP #$20
83:CB2D  16   8   STA $0000         ; Save the threshold in absolute scratch.
83:CB30  16   8   LDA $0BAD
83:CB33  16   8   SEC
83:CB34  16   8   SBC $05           ; Compute player X minus current soldier X.
83:CB36  16   8   BPL $83:CB3C      ; Skip negation for a clear sign.
83:CB38  16   8   EOR #$FFFF
83:CB3B  16   8   INC A             ; Complete two's complement magnitude.
83:CB3C  16   8   CMP $0000         ; Return carry set for magnitude at least the threshold.
83:CB3F  16   8   SEP #$20
83:CB41   8   8   RTS
```

### 83:CB42

Height and opposite-facing trigger.

```asm
; Source    M   X   Instruction       Interpretation
83:CB42   8   8   REP #$20
83:CB44  16   8   LDA $08
83:CB46  16   8   SEC
83:CB47  16   8   SBC $0BB0
83:CB4A  16   8   BCC $83:CB51      ; Borrow skips the unsigned height threshold.
83:CB4C  16   8   CMP #$0018
83:CB4F  16   8   BCS $83:CB65      ; A soldier at least 24 pixels below the player forces a jump.
83:CB51  16   8   SEP #$20
83:CB53   8   8   LDA $1F0D
83:CB56   8   8   BEQ $83:CB63      ; Zero $1F0D returns carry clear.
83:CB58   8   8   LDA $0BB9
83:CB5B   8   8   AND #$40          ; Mask player facing.
83:CB5D   8   8   CMP $33
83:CB5F   8   8   BEQ $83:CB63      ; Matching facing returns carry clear.
83:CB61   8   8   SEC               ; Differing facing returns carry set without setting the force flag.
83:CB62   8   8   RTS
```

### 83:CB63

No threat.

```asm
; Source    M   X   Instruction       Interpretation
83:CB63   8   8   CLC               ; Clear carry.
83:CB64   8   8   RTS
```

### 83:CB65

Height-triggered jump.

```asm
; Source    M   X   Instruction       Interpretation
83:CB65  16   8   SEP #$20          ; Restore byte A while preserving carry from CMP.
83:CB67   8   8   LDA #$80
83:CB69   8   8   TSB $10           ; Set bit 7. TSB leaves carry set.
83:CB6B   8   8   RTS
```

### 83:C892

Jump entry and ascent.

```asm
; Source    M   X   Instruction       Interpretation
83:C892   8   8   LDX $03
83:C894   8   8   BNE $83:C8D1      ; A resumed jump skips initialization.
83:C896   8   8   INC $03
83:C898   8   8   LDA $10
83:C89A   8   8   BMI $83:C8B0      ; Bit 7 suppresses the RNG draw and reversal.
83:C89C   8   8   JSL $849086       ; Otherwise sample RNG.
83:C8A0   8   8   AND #$01
83:C8A2   8   8   BNE $83:C8B0      ; Odd value keeps current speed.
83:C8A4   8   8   REP #$20
83:C8A6  16   8   LDA $1A
83:C8A8  16   8   EOR #$FFFF
83:C8AB  16   8   INC A
83:C8AC  16   8   STA $1A           ; Even value negates the X velocity word.
83:C8AE  16   8   SEP #$20
83:C8B0   8   8   LDA #$80
83:C8B2   8   8   TRB $10           ; Consume the force flag.
83:C8B4   8   8   LDA #$53
83:C8B6   8   8   STA $1C
83:C8B8   8   8   LDA #$05
83:C8BA   8   8   STA $1D           ; Finish writing $0553 to vertical velocity.
83:C8BC   8   8   LDA #$38
83:C8BE   8   8   JSL $8088A2       ; Issue the launch request.
83:C8C2   8   8   LDA #$08
83:C8C4   8   8   STA $2F           ; Write 8 to +$2F.
83:C8C6   8   8   LDA #$0C
83:C8C8   8   8   JSR $CD18         ; Request linked child subtype $0C.
83:C8CB   8   8   LDA #$03
83:C8CD   8   8   JSL $848F07       ; Start sequence 3.
83:C8D1   8   8   LDA $1D
83:C8D3   8   8   BMI $83:C8DB      ; Negative vertical high byte enters fall.
83:C8D5   8   8   LDA $2B
83:C8D7   8   8   BIT #$08
83:C8D9   8   8   BEQ $83:C8E0      ; Clear ceiling bit continues to the range check.
83:C8DB   8   8   LDA #$16
83:C8DD   8   8   JMP $86F1         ; Otherwise request $16.
```

### 83:C8E0

Ascent proximity.

```asm
; Source    M   X   Instruction       Interpretation
83:C8E0   8   8   LDA #$00
83:C8E2   8   8   XBA
83:C8E3   8   8   LDA #$35
83:C8E5   8   8   JSR $CB2B         ; Compare with 53.
83:C8E8   8   8   BCS $83:C8EF      ; Greater or equal continues motion.
83:C8EA   8   8   LDA #$0E
83:C8EC   8   8   JMP $86F1         ; Otherwise request air punch $0E.
```

### 83:C8EF

Ascent motion.

```asm
; Source    M   X   Instruction       Interpretation
83:C8EF   8   8   JSL $828174       ; Integrate when no state switch occurred.
83:C8F3   8   8   RTS
```

### 83:C8F4

Air punch.

```asm
; Source    M   X   Instruction       Interpretation
83:C8F4   8   8   LDX $03
83:C8F6   8   8   BNE $83:C900      ; Skip entry when active.
83:C8F8   8   8   INC $03
83:C8FA   8   8   LDA #$05
83:C8FC   8   8   JSL $848F07       ; Start sequence 5.
83:C900   8   8   LDA $2B
83:C902   8   8   BIT #$08
83:C904   8   8   BEQ $83:C90A      ; With no ceiling skip velocity cancellation.
83:C906   8   8   STZ $1C           ; Clear both vertical bytes on ceiling contact.
83:C908   8   8   STZ $1D
83:C90A   8   8   BIT #$04
83:C90C   8   8   BEQ $83:C913      ; No floor permits the end test.
83:C90E   8   8   LDA #$18
83:C910   8   8   JMP $86F1         ; Ground takes priority and requests landing.
```

### 83:C913

Air punch completion.

```asm
; Source    M   X   Instruction       Interpretation
83:C913   8   8   LDA $0F
83:C915   8   8   BPL $83:C924      ; A running sequence performs its punch and motion.
83:C917   8   8   LDA $1D
83:C919   8   8   BPL $83:C91F      ; Nonnegative vertical speed chooses $16.
83:C91B   8   8   LDA #$0C
83:C91D   8   8   BRA $83:C921      ; Negative speed takes $0C to the direct state store.
```

### 83:C91F

Direct state write preserves +$03.

```asm
; Source    M   X   Instruction       Interpretation
83:C91F   8   8   LDA #$16
83:C921   8   8   STA $02           ; This path bypasses $86F1, so $0C or $16 resumes without entry initialization.
83:C923   8   8   RTS
```

### 83:C924

Active air strike.

```asm
; Source    M   X   Instruction       Interpretation
83:C924   8   8   JSR $CB6C         ; Process punch.
83:C927   8   8   JSL $828174       ; Then move.
83:C92B   8   8   JSL $848EEA       ; Advance last.
83:C92F   8   8   RTS
```

### 83:C930

Dash entry and timeout.

```asm
; Source    M   X   Instruction       Interpretation
83:C930   8   8   LDX $03
83:C932   8   8   BNE $83:C958      ; Continue at the effect check after setup.
83:C934   8   8   INC $03
83:C936   8   8   REP #$20
83:C938  16   8   LDA #$0400
83:C93B  16   8   BIT $32
83:C93D  16   8   BVS $83:C942      ; Keep positive speed for right-facing.
83:C93F  16   8   LDA #$FC00
83:C942  16   8   STA $1A           ; Write signed +/-4 pixels per update.
83:C944  16   8   SEP #$20
83:C946   8   8   STZ $31           ; Reset the effect count.
83:C948   8   8   LDA #$3B
83:C94A   8   8   JSL $8088A2       ; Issue the dash request.
83:C94E   8   8   LDA #$40
83:C950   8   8   STA $34           ; Seed 64 ticks.
83:C952   8   8   LDA #$06
83:C954   8   8   JSL $848F07       ; Start sequence 6.
83:C958   8   8   JSR $CDB3         ; Check for a secondary effect even before expiry.
83:C95B   8   8   DEC $34           ; Decrement on the first update as well.
83:C95D   8   8   BNE $83:C964      ; Nonzero timer permits the floor check.
83:C95F   8   8   LDA #$1A
83:C961   8   8   JMP $86F1         ; Expiry chooses $1A.
```

### 83:C964

Dash footing.

```asm
; Source    M   X   Instruction       Interpretation
83:C964   8   8   LDA $2B
83:C966   8   8   BIT #$04
83:C968   8   8   BNE $83:C973      ; Ground keeps the dash eligible.
83:C96A   8   8   STZ $1C           ; Clear the vertical velocity on loss of contact.
83:C96C   8   8   STZ $1D
83:C96E   8   8   LDA #$16
83:C970   8   8   JMP $86F1         ; Choose $16.
```

### 83:C973

Dash side collision.

```asm
; Source    M   X   Instruction       Interpretation
83:C973   8   8   BIT #$03
83:C975   8   8   BEQ $83:C980      ; Neither side bit set reaches the distance check.
83:C977   8   8   LDA #$80
83:C979   8   8   TSB $10           ; Force the next jump.
83:C97B   8   8   LDA #$0C
83:C97D   8   8   JMP $86F1         ; Request $0C.
```

### 83:C980

Dash tests distance before its motion call.

```asm
; Source    M   X   Instruction       Interpretation
83:C980   8   8   LDA #$00
83:C982   8   8   XBA
83:C983   8   8   LDA #$50
83:C985   8   8   JSR $CB2B         ; Compare against 80.
83:C988   8   8   BCS $83:C98F      ; Equality still moves.
83:C98A   8   8   LDA #$12
83:C98C   8   8   JMP $86F1         ; Below 80 request dash punch $12.
```

### 83:C98F

Dash motion.

```asm
; Source    M   X   Instruction       Interpretation
83:C98F   8   8   JSL $82823E       ; Apply X movement.
83:C993   8   8   JSL $848EEA       ; Then advance animation.
83:C997   8   8   RTS
```

### 83:C998

Dash punch inherits the unexpired +$34 timer.

```asm
; Source    M   X   Instruction       Interpretation
83:C998   8   8   LDX $03
83:C99A   8   8   BNE $83:C9A4      ; Skip entry on continuation.
83:C99C   8   8   INC $03
83:C99E   8   8   LDA #$08
83:C9A0   8   8   JSL $848F07       ; Start sequence 8 without reseeding the timer.
83:C9A4   8   8   DEC $34           ; Decrement the shared timer.
83:C9A6   8   8   BEQ $83:C9BB      ; Expiry wins over all contact tests.
83:C9A8   8   8   LDA $2B
83:C9AA   8   8   BIT #$04
83:C9AC   8   8   BNE $83:C9B7      ; Only grounded updates reach the wall check.
83:C9AE   8   8   STZ $1C           ; Clear both vertical bytes.
83:C9B0   8   8   STZ $1D
83:C9B2   8   8   LDA #$16
83:C9B4   8   8   JMP $86F1         ; Loss of floor selects $16 even with a side bit set.
```

### 83:C9B7

Grounded dash punch.

```asm
; Source    M   X   Instruction       Interpretation
83:C9B7   8   8   BIT #$03
83:C9B9   8   8   BEQ $83:C9C0      ; Clear side flags continue attacking.
83:C9BB   8   8   LDA #$1A
83:C9BD   8   8   JMP $86F1         ; Side contact or timeout ends the dash.
```

### 83:C9C0

Moving strike.

```asm
; Source    M   X   Instruction       Interpretation
83:C9C0   8   8   JSR $CB6C         ; Apply the punch before displacement.
83:C9C3   8   8   JSL $82823E       ; Integrate X.
83:C9C7   8   8   JSL $848EEA       ; Advance the sequence.
83:C9CB   8   8   RTS
```

### 83:C9CC

Dash recovery.

```asm
; Source    M   X   Instruction       Interpretation
83:C9CC   8   8   LDX $03
83:C9CE   8   8   BNE $83:C9D8      ; Continue at the flag check.
83:C9D0   8   8   INC $03
83:C9D2   8   8   LDA #$07
83:C9D4   8   8   JSL $848F07       ; Select sequence 7.
83:C9D8   8   8   LDA $0F
83:C9DA   8   8   BPL $83:C9E1      ; Clear end bit continues.
83:C9DC   8   8   LDA #$0A
83:C9DE   8   8   JMP $86F1         ; Resume pursuit at the end.
```

### 83:C9E1

Shared RTS also used during pilot recovery.

```asm
; Source    M   X   Instruction       Interpretation
83:C9E1   8   8   JSL $848EEA       ; Advance the recovery sequence.
83:C9E5   8   8   RTS               ; Pilot countdown branches directly here, bypassing animation.
```

### 83:C9E6

Foot gunner in enemy state $14.

```asm
; Source    M   X   Instruction       Interpretation
83:C9E6   8   8   LDX $03           ; Read +$03 as an even byte offset.
83:C9E8   8   8   JMP ($C9EB,X)     ; Dispatch setup, attack or recovery in bank $83.
```

### 83:C9F1

Recovery falls into attack setup on the expiry update.

```asm
; Source    M   X   Instruction       Interpretation
83:C9F1   8   8   DEC $34           ; Decrement the recovery timer.
83:C9F3   8   8   BNE $83:C9E5      ; A nonzero value returns via $C9E5.
83:C9F5   8   8   LDA #$02
83:C9F7   8   8   STA $03           ; Set phase 2.
83:C9F9   8   8   LDA #$1B
83:C9FB   8   8   JSL $848F07       ; Request sequence $1B.
83:C9FF   8   8   JSR $CB05         ; Sample facing at entry.
83:CA02   8   8   BIT $0F
83:CA04   8   8   BVC $83:CA35      ; Clear bit 6 bypasses allocation.
83:CA06   8   8   JSL $828358       ; Request a projectile slot. This call widens X on both outcomes.
```

### 83:CA0A

The allocator returns A8 and X16, with Z indicating success.

```asm
; Source    M   X   Instruction       Interpretation
83:CA0A   8  16   BNE $83:CA35      ; Full pool skips the entire child write but reaches the end-flag test.
83:CA0C   8  16   INC $0000,X       ; Activate the selected free record.
83:CA0F   8  16   LDA #$15
83:CA11   8  16   STA $000A,X       ; Assign projectile $15.
83:CA14   8  16   LDA $33
83:CA16   8  16   STA $0011,X       ; Copy the stored facing byte.
83:CA19   8  16   REP #$21
83:CA1B  16  16   LDA $08
83:CA1D  16  16   ADC #$FFF9
83:CA20  16  16   STA $0008,X       ; Store integer Y - 7.
83:CA23  16  16   LDA #$0013
83:CA26  16  16   BIT $32
83:CA28  16  16   BVS $83:CA2D      ; Set V keeps +19, otherwise load -19.
83:CA2A  16  16   LDA #$FFED
83:CA2D  16  16   CLC
83:CA2E  16  16   ADC $05
83:CA30  16  16   STA $0005,X       ; Store only integer X, leaving child +$04 untouched.
83:CA33  16  16   SEP #$20          ; Restore byte A.
```

### 83:CA35

Common pilot tail. Index width shown for the allocator path. The no-fire branch reaches the same opcodes with byte indexes.

```asm
; Source    M   X   Instruction       Interpretation
83:CA35   8  16   LDA $0F
83:CA37   8  16   BPL $83:CA47      ; A clear end flag skips recovery initialization.
83:CA39   8  16   LDA #$3C
83:CA3B   8  16   STA $34           ; Start a 60-update delay.
83:CA3D   8  16   LDA #$18
83:CA3F   8  16   JSL $848F07       ; Select sequence $18.
83:CA43   8  16   LDA #$04
83:CA45   8  16   STA $03           ; Set phase 4.
83:CA47   8  16   JSL $848EEA       ; Advance the current sequence even after a failed shot request.
83:CA4B   8  16   RTS
```

### 83:CA4C

Fall.

```asm
; Source    M   X   Instruction       Interpretation
83:CA4C   8   8   LDX $03
83:CA4E   8   8   BNE $83:CA5C      ; Skip entry if resumed.
83:CA50   8   8   INC $03
83:CA52   8   8   LDA #$08
83:CA54   8   8   STA $2F           ; Set +$2F to 8.
83:CA56   8   8   LDA #$03
83:CA58   8   8   JSL $848F07       ; Request sequence 3.
83:CA5C   8   8   LDA $2B
83:CA5E   8   8   BIT #$04
83:CA60   8   8   BEQ $83:CA67      ; Continue falling without floor contact.
83:CA62   8   8   LDA #$18
83:CA64   8   8   JMP $86F1         ; Otherwise request landing.
```

### 83:CA67

Fall speed test and motion.

```asm
; Source    M   X   Instruction       Interpretation
83:CA67   8   8   REP #$20
83:CA69  16   8   LDA #$FA80
83:CA6C  16   8   CMP $1C           ; Compare $FA80 against vertical speed.
83:CA6E  16   8   BMI $83:CA72      ; A negative subtraction result skips replacement.
83:CA70  16   8   STA $1C           ; Otherwise write $FA80.
83:CA72  16   8   SEP #$20
83:CA74   8   8   JSL $828174       ; Integrate motion.
83:CA78   8   8   RTS
```

### 83:CA79

Landing.

```asm
; Source    M   X   Instruction       Interpretation
83:CA79   8   8   LDX $03
83:CA7B   8   8   BNE $83:CA9D      ; Skip initialization after entry.
83:CA7D   8   8   INC $03
83:CA7F   8   8   LDX #$02
83:CA81   8   8   LDY #$01
83:CA83   8   8   LDA #$0A
83:CA85   8   8   JSL $84A33C       ; Submit shake parameters.
83:CA89   8   8   LDA #$39
83:CA8B   8   8   JSL $8088A2       ; Issue the landing request.
83:CA8F   8   8   STZ $2F           ; Clear +$2F.
83:CA91   8   8   JSR $CD41         ; First effect call.
83:CA94   8   8   JSR $CD6C         ; Second effect call.
83:CA97   8   8   LDA #$04
83:CA99   8   8   JSL $848F07       ; Request sequence 4.
83:CA9D   8   8   LDA $0F
83:CA9F   8   8   BPL $83:CAA6      ; Continue until the end bit.
83:CAA1   8   8   LDA #$0A
83:CAA3   8   8   JMP $86F1         ; Return to pursuit.
```

### 83:CAA6

Landing continuation.

```asm
; Source    M   X   Instruction       Interpretation
83:CAA6   8   8   JSL $848EEA       ; Advance the current sequence.
83:CAAA   8   8   RTS
```

### 83:CAAB

Death uses phase $04 and repurposes +$02 as a latch.

```asm
; Source    M   X   Instruction       Interpretation
83:CAAB   8   8   LDX $02
83:CAAD   8   8   BNE $83:CAC7      ; Reentry goes directly to countdown.
83:CAAF   8   8   INC $02           ; Mark initialized.
83:CAB1   8   8   LDA #$01
83:CAB3   8   8   STA $34           ; Default delay one.
83:CAB5   8   8   BIT $10
83:CAB7   8   8   BVC $83:CAC6      ; Without armor bypass the longer sequence.
83:CAB9   8   8   LDA #$1E
83:CABB   8   8   STA $34           ; Armored delay 30.
83:CABD   8   8   JSR $CC52         ; First fragment group.
83:CAC0   8   8   JSR $CC46         ; Second group.
83:CAC3   8   8   JSR $CCBD         ; Third group.
83:CAC6   8   8   RTL               ; No decrement on this visit.
```

### 83:CAC7

Final retirement.

```asm
; Source    M   X   Instruction       Interpretation
83:CAC7   8   8   DEC $34           ; Decrement once per subsequent call.
83:CAC9   8   8   BNE $83:CAD3      ; A remaining count selects the scattered effect service.
83:CACB   8   8   JSL $84A4AB       ; Submit the final explosion request.
83:CACF   8   8   JML $828387       ; Release the actor. No pilot allocation occurs here.
```

### 83:CAD3

Nonterminal death call.

```asm
; Source    M   X   Instruction       Interpretation
83:CAD3   8   8   REP #$20
83:CAD5  16   8   LDA #$FFF0
83:CAD8  16   8   STA $0000         ; Set X bias -16.
83:CADB  16   8   LDA #$FFE0
83:CADE  16   8   STA $0002         ; Set Y bias -32.
83:CAE1  16   8   LDA #$001F
83:CAE4  16   8   STA $0004         ; Set horizontal mask 31.
83:CAE7  16   8   LDA #$003F
83:CAEA  16   8   STA $0006         ; Set vertical mask 63.
83:CAED  16   8   SEP #$20
83:CAEF   8   8   LDA #$07
83:CAF1   8   8   STA $0008         ; Write cadence mask 7.
83:CAF4   8   8   JML $84A4C6       ; Tail transfer to the effect service.
```

### 83:CB6C

Shared punch.

```asm
; Source    M   X   Instruction       Interpretation
83:CB6C   8   8   BIT $0F
83:CB6E   8   8   BVC $83:CBA4      ; No attack when flag bit 6 is clear.
83:CB70   8   8   REP #$21
83:CB72  16   8   LDA $0F
83:CB74  16   8   AND #$0030
83:CB77  16   8   LSR A
83:CB78  16   8   LSR A
83:CB79  16   8   ADC #$CF45        ; Derive an offset of 0, 4, 8 or 12 from bits 4 and 5.
83:CB7C  16   8   STA $20           ; Write the temporary collision selector.
83:CB7E  16   8   SEP #$20
83:CB80   8   8   LDA #$03
83:CB82   8   8   LDX $0A
83:CB84   8   8   CPX #$67
83:CB86   8   8   BNE $83:CB8A      ; Actor $2F retains 3. The $67 case sets 6.
83:CB88   8   8   LDA #$06
83:CB8A   8   8   STA $26           ; Store temporary damage.
83:CB8C   8   8   JSL $849B03       ; Call contact logic.
83:CB90   8   8   BEQ $83:CB98      ; A zero result skips the command.
83:CB92   8   8   LDA #$3C
83:CB94   8   8   JSL $8088A2       ; Issue impact feedback.
83:CB98   8   8   LDA #$3B
83:CB9A   8   8   STA $20
83:CB9C   8   8   LDA #$CF
83:CB9E   8   8   STA $21           ; Restore $CF3B at +$20.
83:CBA0   8   8   LDA #$01
83:CBA2   8   8   STA $26           ; Restore damage 1.
83:CBA4   8   8   RTS
```

### 83:CD18

Linked effect request.

```asm
; Source    M   X   Instruction       Interpretation
83:CD18   8   8   STA $0000         ; Save requested subtype.
83:CD1B   8   8   JSL $8282D3       ; Allocate from the $20-byte secondary pool.
```

### 83:CD1F

Successful linked effect allocation records its parent.

```asm
; Source    M   X   Instruction       Interpretation
83:CD1F   8  16   BNE $83:CD3E      ; Failure jumps to width restoration.
83:CD21   8  16   INC $0000,X       ; Activate the secondary record.
83:CD24   8  16   LDA #$2C
83:CD26   8  16   STA $000A,X       ; Select ID $2C.
83:CD29   8  16   LDA $0000
83:CD2C   8  16   STA $000B,X       ; Copy subtype.
83:CD2F   8  16   LDA $11
83:CD31   8  16   ORA $33
83:CD33   8  16   STA $0011,X       ; Merge facing into child flags.
83:CD36   8  16   REP #$20
83:CD38  16  16   TDC
83:CD39  16  16   STA $000C,X       ; Copy parent D to child +$0C.
83:CD3C  16  16   SEP #$20
83:CD3E   8  16   SEP #$10          ; Restore byte indexes.
83:CD40   8   8   RTS
```

### 83:CDB3

Dash effect gate.

```asm
; Source    M   X   Instruction       Interpretation
83:CDB3   8   8   JSR $CDEA         ; Sample terrain.
83:CDB6   8   8   BEQ $83:CDE9      ; A result of $11 skips the effect.
83:CDB8   8   8   LDA $31
83:CDBA   8   8   CMP #$04
83:CDBC   8   8   BCS $83:CDE7      ; Stop after four successful requests.
83:CDBE   8   8   LDA $0B9C
83:CDC1   8   8   BIT #$03
83:CDC3   8   8   BNE $83:CDE7      ; Require stage counter divisible by four.
83:CDC5   8   8   JSL $8282D3       ; Request secondary storage.
```

### 83:CDC9

The secondary allocator returns with X wide.

```asm
; Source    M   X   Instruction       Interpretation
83:CDC9   8  16   BNE $83:CDE7      ; Failure leaves the count unchanged.
83:CDCB   8  16   INC $31           ; Count one successful allocation.
83:CDCD   8  16   INC $0000,X
83:CDD0   8  16   LDA #$09
83:CDD2   8  16   STA $000A,X       ; Set ID $09.
83:CDD5   8  16   STZ $000B,X       ; Set subtype zero.
83:CDD8   8  16   REP #$21
83:CDDA  16  16   LDA $08
83:CDDC  16  16   ADC #$0020
83:CDDF  16  16   STA $0008,X       ; Store Y + 32.
83:CDE2  16  16   LDA $05
83:CDE4  16  16   STA $0005,X       ; Store integer X.
83:CDE7  16  16   SEP #$30          ; Restore byte registers.
83:CDE9   8   8   RTS
```

### 83:CDEA

Two terrain probes.

```asm
; Source    M   X   Instruction       Interpretation
83:CDEA   8   8   STZ $29           ; Zero horizontal offset.
83:CDEC   8   8   LDA #$22
83:CDEE   8   8   STA $2A           ; Set vertical offset $22.
83:CDF0   8   8   JSL $8490A0       ; First probe.
83:CDF4   8   8   CMP #$11
83:CDF6   8   8   BEQ $83:CE02      ; Return Z set immediately for $11.
83:CDF8   8   8   LDA #$10
83:CDFA   8   8   STA $2A           ; Otherwise change the vertical offset to $10.
83:CDFC   8   8   JSL $8490A0       ; Second probe.
83:CE00   8   8   CMP #$11          ; Return Z from the second comparison.
83:CE02   8   8   RTS
```

### 82:82D3

Secondary pool used by linked and dash effects.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8   8   REP #$30
82:82D5  16  16   LDX #$1928        ; Start at $1928.
82:82D8  16  16   LDA $0000,X
82:82DB  16  16   BEQ $82:833B      ; Zero leading word succeeds.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Step by $20.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08
82:82E6  16  16   BCC $82:82D8      ; Stop before $1D08.
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; Full pool returns one.
82:82EC   8  16   RTL
```

### 82:8358

Gunner projectile allocation scans eight records.

```asm
; Source    M   X   Instruction       Interpretation
82:8358   8   8   REP #$30
82:835A  16  16   LDX #$1428        ; Start at $1428.
82:835D  16  16   LDA $0000,X
82:8360  16  16   BEQ $82:833B      ; An entirely zero leading word selects this slot.
82:8362  16  16   TXA
82:8363  16  16   CLC
82:8364  16  16   ADC #$0040        ; Step by $40.
82:8367  16  16   TAX
82:8368  16  16   CPX #$1628
82:836B  16  16   BCC $82:835D      ; Stop before $1628.
82:836D  16  16   SEP #$20
82:836F   8  16   LDA #$01          ; Exhaustion returns one with Z clear.
82:8371   8  16   RTL
```

### 82:833B

Shared success return.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set Z and byte A while retaining word X.
82:833D   8  16   RTL
```

### 80:D4A3

Projectile pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D4A3   8   8   REP #$20
80:D4A5  16   8   LDA #$1428
80:D4A8  16   8   TCD               ; Install the record direct page.
80:D4A9  16   8   SEP #$30
80:D4AB   8   8   LDA $00
80:D4AD   8   8   BEQ $80:D4B2      ; Skip inactive records.
80:D4AF   8   8   JSR $D4E9         ; Dispatch the projectile.
80:D4B2   8   8   REP #$21
80:D4B4  16   8   TDC
80:D4B5  16   8   ADC #$0040        ; Step $40 bytes.
80:D4B8  16   8   CMP #$1628
80:D4BB  16   8   BCC $80:D4A8      ; Stop before $1628.
80:D4BD  16   8   SEP #$30
80:D4BF   8   8   RTS
```

### 80:D4E9

Projectile directory in bank $80.

```asm
; Source    M   X   Instruction       Interpretation
80:D4E9   8   8   REP #$20
80:D4EB  16   8   LDA $05
80:D4ED  16   8   STA $22           ; Save original X.
80:D4EF  16   8   LDA $08
80:D4F1  16   8   STA $24           ; Save original Y.
80:D4F3  16   8   SEP #$20
80:D4F5   8   8   LDA #$80
80:D4F7   8   8   TRB $0E           ; Clear +$0E bit 7.
80:D4F9   8   8   LDA $0A
80:D4FB   8   8   ASL A             ; Double ID $15.
80:D4FC   8   8   TAX
80:D4FD   8   8   JMP ($F793,X)     ; Read the word at $80:F7BD.
```

### 80:F85D

Projectile veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:F85D   8   8   JSL $81B379       ; Call the shot entry.
80:F861   8   8   RTS
```

### 81:B379

Projectile setup performs no motion.

```asm
; Source    M   X   Instruction       Interpretation
81:B379   8   8   LDX $01
81:B37B   8   8   BNE $81:B3BF      ; Skip initialization after the first visit.
81:B37D   8   8   INC $01           ; Mark initialized.
81:B37F   8   8   STZ $30
81:B381   8   8   LDA $7F8249
81:B385   8   8   STA $18
81:B387   8   8   STZ $28
81:B389   8   8   LDA $11
81:B38B   8   8   AND #$40
81:B38D   8   8   ORA $7F8349
81:B391   8   8   STA $11           ; Merge inherited facing with common flags.
81:B393   8   8   STZ $12
81:B395   8   8   LDA #$01
81:B397   8   8   STA $26
81:B399   8   8   STA $27           ; Set damage and health to one.
81:B39B   8   8   REP #$20
81:B39D  16   8   LDA #$0300
81:B3A0  16   8   BIT $10
81:B3A2  16   8   BVS $81:B3A7      ; Word BIT tests +$11 bit 6. Set keeps positive speed.
81:B3A4  16   8   LDA #$FD00
81:B3A7  16   8   STA $1A           ; Store signed +/-3 pixels per update.
81:B3A9  16   8   LDA #$C2CD
81:B3AC  16   8   STA $20           ; Set collision selector $C2CD.
81:B3AE  16   8   SEP #$20
81:B3B0   8   8   LDA #$2A
81:B3B2   8   8   STA $10           ; Seed 42 ticks.
81:B3B4   8   8   LDA #$4F
81:B3B6   8   8   STA $16           ; Set assembly $4F.
81:B3B8   8   8   LDA #$19
81:B3BA   8   8   JSL $848F07       ; Select sequence $19.
81:B3BE   8   8   RTL               ; Return before integration.
```

### 81:B3BF

Lifetime and retention both precede motion.

```asm
; Source    M   X   Instruction       Interpretation
81:B3BF   8   8   DEC $10           ; Decrement before movement.
81:B3C1   8   8   BEQ $81:B3C9      ; The 42nd active visit releases without moving.
81:B3C3   8   8   JSL $82806E       ; Check camera margins.
81:B3C7   8   8   BCC $81:B3CD      ; Only carry clear permits movement.
81:B3C9   8   8   JML $8283A3       ; Tail release on timeout or camera miss.
```

### 81:B3CD

Retained shot update.

```asm
; Source    M   X   Instruction       Interpretation
81:B3CD   8   8   JSL $82823E       ; Integrate X, at most 41 times before timeout.
81:B3D1   8   8   JSL $8280B4       ; Submit for presentation.
81:B3D5   8   8   JML $849B03       ; Tail transfer to contact processing.
```

### 82:83A3

Projectile release.

```asm
; Source    M   X   Instruction       Interpretation
82:83A3   8   8   REP #$20
82:83A5  16   8   STZ $00           ; Clear bytes 0 through 3 with two word stores.
82:83A7  16   8   STZ $02
82:83A9  16   8   STZ $0E           ; Clear +$0E and +$0F.
82:83AB  16   8   STZ $2C           ; Clear +$2C..$2D. The two position fractions are outside these stores.
82:83AD  16   8   SEP #$20
82:83AF   8   8   RTL
```

## Sources

- `docs/enemies/native/review/X1-ArmorSoldier.md`
- `docs/enemies/native/review/X1-ArmorSoldierPilot.md`
- `docs/objects/x1-ride-armor-source.json`
- `XSharp.Enemies.X1/Enemies/Functional/ArmorSoldier.cs`
- `XSharp.Enemies.X1/Enemies/Functional/ArmorSoldierPilot.cs`
- `XSharp.Enemies.X1/Roster.cs`
- `XSharp.Objects.X1/RideArmor.cs`
- `XSharp.Tests/ArmorSoldierCombatRegressionTests.cs`
- `XSharp.Tests/X1ArmorSoldierReviewTests.cs`
- `XSharp.Tests/X1ArmorSoldierPilotReviewTests.cs`
- `MegaEDXCore/MegaEDX/MMXCore.cs`

## Open questions

- RideArmor.OnSpawn uses +/-32 and compares full origins. For event X = 200 and player X = 320 the regression expects 168. The native integer store at $83:C61F gives 169 before any later motion. The left case still gives 232. No live position trace was taken.
- The XSharp pursuit switch computes distance before MoveOriginal and floors the absolute difference. The ROM checks the updated integer X words. For a stationary player 112 pixels to the right and zero starting fraction, adding $0178 reduces the tested integer separation to 111. The native dash gate then fails.
- XSharp tests side obstruction before lost footing in dash punch $12. The original tests the floor first when the countdown remains nonzero. A simultaneous side bit and missing floor would choose $16 in the ROM and $1A in that switch. Occurrence in live play is unverified.
- FireNativeShot uses a global entity-count guard. Native allocation depends on eight leading slot words. This comparison does not establish equivalent capacity, retained subpixels, hit ordering or live culling.
- The explicit ArmorSoldierPilot class starts as a gunner. The reviewed native path changes an existing enemy to $14. The scan covers static type 3 placements only. Helper-driven spawns, collision services, alternate passes and exact stage timing remain outside this comparison.

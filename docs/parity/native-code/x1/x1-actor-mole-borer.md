# X1 — Mole Borer drill, terrain cache and vertical shake

Actor $2C uses the $80:F94B vector and five bank $83 phase words. Parsing the 13 standard stage streams finds two type 3, subtype 0 records in stage 3, at $85:8A32 and $85:8B7D. They match native event indices 5 and 48 at (416, 2476) and (2592, 872). Each nonempty six-cell cut restarts the vertical camera request once, even on a full effect pool. Given no intervening restart, the actual camera Y additions on its four eligible visits are +2, 0, 0 and 0. The shared camera gate can postpone consumption. All 64 combinations of core successes bound the marked cells to 16 distinct positions and any neighbor lookup to 30 possible indices between 2 and 44. The overlapping move clears 49 bytes, one beyond the 48 managed entries. The 16 edge words and 64 debris selectors match the managed constants. Selector 6 occurs five times and 13 occurs three times before allocation limits. This is a table count, independent of the random draw distribution. For each pose, all candidate indices and all 16 locations within a map cell on each axis, signed offsets and managed center arithmetic select the same cell away from coordinate wrap.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Mole Borer direct page | +$01 | 1 | Even phase displacement. Initial idle, walking, falling, stationary and airborne breakup use 0, 2, 4, 6 and 8. | `83:BF4A`, `83:BF79`, `83:BFB8`, `83:C05B`, `83:C07C`, `83:C0A2` |
| Mole Borer direct page | +$02 | 1 | Initialization gate cleared on wake. | `83:BFD6`, `83:C00A`, `83:C027`, `83:BF7B` |
| Mole Borer direct page | +$05 | 2 | Integer X for map edits and child centers. | `83:C2BA`, `83:C34A` |
| Mole Borer direct page | +$08 | 2 | Integer Y used for wake, edits and child centers. | `83:C010`, `83:C2CD`, `83:C364` |
| Mole Borer direct page | +$0A | 1 | Enemy ID. The normal path doubles $2C to $58. | `80:D556` |
| Mole Borer direct page | +$0B | 1 | Pre-check HP snapshot for the body recovery path. | `83:BF55`, `83:BF69` |
| Mole Borer direct page | +$0F | 1 | The low seven bits select both descriptor and punch origin with different strides. | `83:BF85`, `83:C0DA` |
| Mole Borer direct page | +$11 | 1 | Flags used by both actor and spawned chip. | `83:BF48`, `83:BF63`, `83:BFE0`, `83:C32B` |
| Mole Borer direct page | +$17 | 1 | Entry marker in bit 7, acknowledged on a walking cut. | `83:C036`, `83:C03C`, `83:C041` |
| Mole Borer direct page | +$1A | 2 | Horizontal speed in units of 1/256 pixel. | `83:C002`, `83:C061`, `83:C085` |
| Mole Borer direct page | +$1C | 2 | Vertical speed, cleared at fall start. | `83:C063` |
| Mole Borer direct page | +$1E | 1 | Low byte of the falling acceleration. | `83:C008` |
| Mole Borer direct page | +$20 | 2 | Descriptor word in bank $86. Replaced temporarily for drill contact. | `83:BFFD`, `83:BF8F`, `83:BFC9` |
| Mole Borer direct page | +$26 | 1 | Body contact value saved across the drill override. | `83:BFF2`, `83:BF93`, `83:BF98`, `83:BFA5` |
| Mole Borer direct page | +$27 | 1 | HP with low seven bits used by the breakup latch. | `83:BFEE`, `83:BF53`, `83:BF6B`, `83:BFAB`, `83:C08F` |
| Mole Borer direct page | +$28 | 1 | Weapon response row, nine for the body and zero for the drill. | `83:BF51`, `83:BF9A` |
| Mole Borer direct page | +$29 | 1 | Signed horizontal offset from the actor, before cell alignment. | `83:C113`, `83:C297`, `83:C2AC`, `83:C33C` |
| Mole Borer direct page | +$2A | 1 | Signed vertical offset from the actor. | `83:C11D`, `83:C2A2`, `83:C2BF`, `83:C356` |
| Mole Borer direct page | +$2B | 1 | Contact bits. A normal landing accepts any bit while airborne breakup requires $04. | `83:C055`, `83:C076`, `83:C09A` |
| Mole Borer direct page | +$2C | 1 | Recovery is seeded to six then decremented in the accepting visit. | `83:BF65`, `83:BF71`, `83:BF81` |
| Mole Borer direct page | +$2E | 1 | Material byte checked against $3F. | `83:C089` |
| Mole Borer direct page | +$2F | 1 | Falling marker set to four on support loss and cleared on ordinary landing. | `83:C05D`, `83:C07E` |
| Mole Borer direct page | +$31 | 1 | Scratch column in the punch and descending scan. | `83:C0F3`, `83:C129`, `83:C136`, `83:C1D5` |
| Mole Borer direct page | +$32 | 1 | Scratch row, with byte stride eight. | `83:C0EF`, `83:C12D`, `83:C138`, `83:C155` |
| Mole Borer direct page | +$33 | 1 | Breakup lifetime, decremented on both breakup paths. | `83:BFC2`, `83:C0A4` |
| Mole Borer direct page | +$34 | 1 | Edge mask with weights left 8, right 4, above 2, below 1. | `83:C1D8`, `83:C202`, `83:C22C`, `83:C25B`, `83:C28A` |
| Mole Borer direct page | +$35 | 2 | Pair of signed X and Y offsets for the selected pose. | `83:C0E3`, `83:C0E8`, `83:C13A`, `83:C141` |
| Mole Borer direct page | +$3A | 1 | Scratch byte index, equal to eight times row plus column. | `83:C0FC`, `83:C184`, `83:C1DA` |
| Mole Borer direct page | +$3B | 1 | Descending debris selector cursor. | `83:C318`, `83:C370`, `83:C380` |
| Mole Borer direct page | +$3C | 1 | Debris group base, a multiple of four from 0 to 60. | `83:C320`, `83:C372` |
| Mole Borer direct page | +$3D | 1 | Count of core samples passing the material test, from zero to six. | `83:C132`, `83:C1CC`, `83:C16E` |
| Mole Borer direct page | +$3E | 1 | One-time zero-HP transition latch. | `83:BFE2`, `83:BFA7`, `83:BFB1` |
| WRAM bank $7F | $F200 | 49 | Actual clear extent. Bit 7 means cached, bit 6 means touched and bit 0 means solid. The logical stencil needs indices 2 through 44 at most. | `83:C2E2`, `83:C2F0`, `83:C18D`, `83:C1A5`, `83:C307`, `83:C311` |
| Effect slot at X, stride $20 | +$00 | 1 | Active byte. | `83:C328` |
| Effect slot at X, stride $20 | +$05 | 2 | Aligned X center. | `83:C353` |
| Effect slot at X, stride $20 | +$08 | 2 | Aligned Y center. | `83:C36D` |
| Effect slot at X, stride $20 | +$0A | 1 | Effect ID $23. | `83:C337` |
| Effect slot at X, stride $20 | +$0B | 1 | Full selector including bit 7. | `83:C37D` |
| Effect slot at X, stride $20 | +$11 | 1 | Copied flags. | `83:C32D` |
| Effect slot at X, stride $20 | +$18 | 1 | Copied parent byte. | `83:C332` |
| Camera at $1E48 | +$08 | 2 | Camera Y word. | `80:E1BC`, `80:E1C1` |
| Camera at $1E48 | +$30 | 1 | Axis flags, bit 1 for vertical. | `84:A350`, `80:DE08`, `80:E1C6` |
| Camera at $1E48 | +$32 | 1 | Vertical lifetime. | `84:A33F`, `80:E19C` |
| Camera at $1E48 | +$37 | 1 | Period. | `84:A345`, `80:E1AA` |
| Camera at $1E48 | +$39 | 1 | Phase countdown. | `84:A348`, `80:E1A0`, `80:E1AC` |
| Camera at $1E48 | +$3B | 1 | Unsigned amplitude. | `84:A342`, `80:E1B2` |
| Camera at $1E48 | +$3D | 1 | Phase sign bit. | `84:A34B`, `80:E1A8`, `80:E1AE` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F94B` | `A3 FA` | `80` | `80:FAA3` | `80:D55A` | Actor $2C in the two-byte enemy vector table at $80:F8F3. |
| `80:FAA4` | `44 BF 83` | encoded | `83:BF44` | `80:FAA3` | The long target is in bank $83. The veneer remains in bank $80. |
| `83:BFCC` | `D6 BF` | `83` | `83:BFD6` | `83:BF4C` | Idle or initialize at phase $00. Index is an even byte offset. |
| `83:BFCE` | `2E C0` | `83` | `83:C02E` | `83:BF4C` | Walk at phase $02. Index is an even byte offset. |
| `83:BFD0` | `6A C0` | `83` | `83:C06A` | `83:BF4C` | Fall at phase $04. Index is an even byte offset. |
| `83:BFD2` | `A4 C0` | `83` | `83:C0A4` | `83:BF4C` | Stationary breakup at phase $06. Index is an even byte offset. |
| `83:BFD4` | `92 C0` | `83` | `83:C092` | `83:BF4C` | Airborne breakup at phase $08. Index is an even byte offset. |
| `80:D272` | `00 D5` | `80` | `80:D500` | `80:D271` | Normal enemy pass. |
| `80:D50D` | `46 D5` | `80` | `80:D546` | `80:D50C` | Dispatch a live normal enemy. |
| `80:D28B` | `F1 DD` | `80` | `80:DDF1` | `80:D28A` | Camera update after enemy visits. |
| `80:DE10` | `9A E1` | `80` | `80:E19A` | `80:DE0F` | Vertical shake consumer. |
| `83:BF58` | `03 9B 84` | encoded | `84:9B03` | `83:BF57` | Contact using the body. |
| `83:BF5C` | `43 9B 84` | encoded | `84:9B43` | `83:BF5B` | Weapon check with body row nine. |
| `83:BF9D` | `03 9B 84` | encoded | `84:9B03` | `83:BF9C` | Contact using the drill. |
| `83:BFA1` | `43 9B 84` | encoded | `84:9B43` | `83:BFA0` | Weapon check with drill row zero. |
| `83:BFDB` | `7D 82 82` | encoded | `82:827D` | `83:BFDA` | Initialize a generic enemy. |
| `83:BFE7` | `07 8F 84` | encoded | `84:8F07` | `83:BFE6` | Start the first animation sequence. |
| `83:C02F` | `EA 8E 84` | encoded | `84:8EEA` | `83:C02E` | Advance the sequence only on the walking path. |
| `83:C03F` | `D7 C0` | `83` | `83:C0D7` | `83:C03E` | Cut on a new sequence entry. |
| `83:C04E` | `3E 82 82` | encoded | `82:823E` | `83:C04D` | Integrate horizontal position. |
| `83:C052` | `BE 91 84` | encoded | `84:91BE` | `83:C051` | Refresh walking contact. |
| `83:C068` | `89 C0` | `83` | `83:C089` | `83:C067` | Shared material test. |
| `83:C06B` | `E8 81 82` | encoded | `82:81E8` | `83:C06A` | Integrate falling motion. |
| `83:C06F` | `BE 91 84` | encoded | `84:91BE` | `83:C06E` | Refresh ordinary fall contact. |
| `83:C093` | `E8 81 82` | encoded | `82:81E8` | `83:C092` | Integrate airborne breakup motion. |
| `83:C097` | `BE 91 84` | encoded | `84:91BE` | `83:C096` | Refresh airborne breakup contact. |
| `83:C0CC` | `C6 A4 84` | encoded | `84:A4C6` | `83:C0CB` | Conditional burst with caller-supplied arguments. |
| `83:C0D3` | `98 83 82` | encoded | `82:8398` | `83:C0D2` | Clear the slot header. |
| `83:C0D8` | `DD C2` | `83` | `83:C2DD` | `83:C0D7` | Clear work area. |
| `83:C0EB` | `32 C1` | `83` | `83:C132` | `83:C0EA` | Punch the core cells. |
| `83:C120` | `F7 C2` | `83` | `83:C2F7` | `83:C11F` | Classify a touched entry on demand. |
| `83:C127` | `D8 C1` | `83` | `83:C1D8` | `83:C126` | Calculate the replacement edge. |
| `83:C179` | `3C A3 84` | encoded | `84:A33C` | `83:C178` | Restart vertical shake once per nonempty pass. |
| `83:C192` | `A0 90 84` | encoded | `84:90A0` | `83:C191` | Read the original material. |
| `83:C1CA` | `16 C3` | `83` | `83:C316` | `83:C1C9` | Request independent debris. |
| `83:C1FD` | `F7 C2` | `83` | `83:C2F7` | `83:C1FC` | Classify left. |
| `83:C227` | `F7 C2` | `83` | `83:C2F7` | `83:C226` | Classify right. |
| `83:C256` | `F7 C2` | `83` | `83:C2F7` | `83:C255` | Classify above. |
| `83:C284` | `F7 C2` | `83` | `83:C2F7` | `83:C283` | Classify below. |
| `83:C2D5` | `11 91 84` | encoded | `84:9111` | `83:C2D4` | Write the map word. |
| `83:C2D9` | `D7 B8 80` | encoded | `80:B8D7` | `83:C2D8` | Follow up the local map change. |
| `83:C2F9` | `A0 90 84` | encoded | `84:90A0` | `83:C2F8` | Read a neighbor material. |
| `83:C31B` | `86 90 84` | encoded | `84:9086` | `83:C31A` | Draw the common group selector. |
| `83:C323` | `D3 82 82` | encoded | `82:82D3` | `83:C322` | Allocate a small effect slot. |
| `84:9112` | `15 91` | `84` | `84:9115` | `84:9111` | Select the bank-local map writer. |
| `83:C149` | `7D C1` | `83` | `83:C17D` | `83:C148` | Core sample in row 2, column 2. |
| `83:C14C` | `7D C1` | `83` | `83:C17D` | `83:C14B` | Core sample in row 2, column 3. |
| `83:C14F` | `7D C1` | `83` | `83:C17D` | `83:C14E` | Core sample in row 2, column 4. |
| `83:C166` | `7D C1` | `83` | `83:C17D` | `83:C165` | Core sample in row 3, column 2. |
| `83:C169` | `7D C1` | `83` | `83:C17D` | `83:C168` | Core sample in row 3, column 3. |
| `83:C16C` | `7D C1` | `83` | `83:C17D` | `83:C16B` | Core sample in row 3, column 4. |
| `83:BFC7` | `79 CE` | `86` | `86:CE79` | `83:BFC6` | Body descriptor stored in +$20. The ROM data bank is $86. |
| `83:BFFB` | `79 CE` | `86` | `86:CE79` | `83:BFFA` | Initial body descriptor. The local word also points to the body after a drill check. |
| `83:BF8D` | `83 CE` | `86` | `86:CE83` | `83:BF8C` | Base for the four-byte drill descriptor indexed by pose. The operand supplies the low word. |
| `83:C0E1` | `93 CE` | `86` | `86:CE93` | `83:C0E0` | Signed X at even byte offsets. Absolute indexed addressing uses DBR $86. |
| `83:C0E6` | `94 CE` | `86` | `86:CE94` | `83:C0E5` | Signed Y at even byte offsets from the second byte. Absolute indexed addressing uses DBR $86. |
| `83:C2A7` | `9B CE` | `86` | `86:CE9B` | `83:C2A6` | Sixteen edge word IDs indexed by the doubled neighbor mask. Absolute indexed addressing uses DBR $86. |
| `83:C37B` | `BB CE` | `86` | `86:CEBB` | `83:C37A` | Sixty-four one-byte debris selectors, grouped by fours. Absolute indexed addressing uses DBR $86. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D546

Live enemy path with byte ID and bank-local word dispatch

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05           ; Copy the old integer coordinates to +$22 and +$24 before the controller.
80:D54A  16   8   STA $22
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24
80:D550  16   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E
80:D556   8   8   LDA $0A           ; For actor $2C, doubling the ID produces byte index $58.
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Fetch a little-endian word at $80:F94B in the program bank.
```

### 80:FAA3

Mole Borer long-call veneer

```asm
; Source    M   X   Instruction       Interpretation
80:FAA3   8   8   JSL $83BF44       ; The caller has 8-bit A and indices. The actor returns with a 16-bit A.
```

### 80:FAA7

Normal return to the enemy loop

```asm
; Source    M   X   Instruction       Interpretation
80:FAA7  16   8   RTS               ; The veneer preserves the controller return width.
```

### 83:BF44

Run one phase, then check the body before the drill

```asm
; Source    M   X   Instruction       Interpretation
83:BF44   8   8   LDA $7F8348
83:BF48   8   8   TSB $11           ; Merge the shared flag byte from $7F:8348 into the local flags.
83:BF4A   8   8   LDX $01           ; The phase already contains the byte displacement, so there is no ASL.
83:BF4C   8   8   JSR ($BFCC,X)     ; The bank $83 table has five word entries for offsets 0, 2, 4, 6 and 8.
83:BF4F   8   8   LDA #$09
83:BF51   8   8   STA $28           ; Body uses response row $09.
83:BF53   8   8   LDA $27
83:BF55   8   8   STA $0B           ; Keep the pre-check HP for the recovery branch.
83:BF57   8   8   JSL $849B03       ; Check the body against the player or ride first.
83:BF5B   8   8   JSL $849B43       ; Check the projectile pool at $1228. The next branch tests this return.
83:BF5F   8   8   BEQ $83:BF7D      ; A zero result skips both the hit flag clear and the recovery test.
83:BF61   8   8   LDA #$0E
83:BF63   8   8   TRB $11           ; Clear bits $0E before checking recovery.
83:BF65   8   8   LDA $2C
83:BF67   8   8   BEQ $83:BF6F
83:BF69   8   8   LDA $0B
83:BF6B   8   8   STA $27           ; With recovery active, restore body HP from the snapshot.
83:BF6D   8   8   BRA $83:BF81      ; Recovery suppresses the HP change and still ticks the timer.
```

### 83:BF6F

Accepted body hit and common counter tick

```asm
; Source    M   X   Instruction       Interpretation
83:BF6F   8   8   LDA #$06
83:BF71   8   8   STA $2C           ; Seed six on acceptance. This same visit reaches the decrement.
83:BF73   8   8   LDA $01
83:BF75   8   8   BNE $83:BF7D      ; Only an idle controller changes phase here.
83:BF77   8   8   LDA #$02
83:BF79   8   8   STA $01           ; Set the walking offset even when the height test had left the actor idle.
83:BF7B   8   8   STZ $02
83:BF7D   8   8   LDA $2C
83:BF7F   8   8   BEQ $83:BF83      ; Skip the decrement at zero.
83:BF81   8   8   DEC $2C           ; An accepted hit leaves five. A visit starting with a zero counter can accept another hit.
```

### 83:BF83

Select the drill, restore contact damage, then test HP

```asm
; Source    M   X   Instruction       Interpretation
83:BF83   8   8   REP #$20
83:BF85  16   8   LDA $0F
83:BF87  16   8   AND #$007F        ; The word fetch spans +$0F and +$10. Only the low seven bits survive.
83:BF8A  16   8   ASL A
83:BF8B  16   8   ASL A
83:BF8C  16   8   ADC #$CE83        ; Add four times the pose to the descriptor base. The two shifts clear carry for this input range.
83:BF8F  16   8   STA $20           ; Install the drill descriptor temporarily in +$20.
83:BF91  16   8   SEP #$20
83:BF93   8   8   LDA $26
83:BF95   8   8   PHA               ; Save the previous contact damage on the stack.
83:BF96   8   8   LDA #$7F
83:BF98   8   8   STA $26           ; The drill presents $7F damage.
83:BF9A   8   8   STZ $28           ; Response row zero for the drill.
83:BF9C   8   8   JSL $849B03       ; Check the drill after the body. No body recovery branch surrounds this pair.
83:BFA0   8   8   JSL $849B43
83:BFA4   8   8   PLA
83:BFA5   8   8   STA $26           ; Restore contact damage even when the second check changes HP.
83:BFA7   8   8   LDA $3E
83:BFA9   8   8   BNE $83:BFC4      ; Once latched, skip a second transition.
83:BFAB   8   8   LDA $27
83:BFAD   8   8   AND #$7F          ; The death test ignores the flag bit in HP.
83:BFAF   8   8   BNE $83:BFC4
83:BFB1   8   8   INC $3E           ; Latch the first zero-HP visit.
83:BFB3   8   8   LDA $01
83:BFB5   8   8   CLC
83:BFB6   8   8   ADC #$04          ; Add four to the current phase. Walking selects 6 and falling selects 8.
83:BFB8   8   8   STA $01           ; This is arithmetic. No lookup translates other phase values here.
```

### 83:BFC0

Seed the breakup clock and restore the body descriptor

```asm
; Source    M   X   Instruction       Interpretation
83:BFC0   8   8   LDA #$B4
83:BFC2   8   8   STA $33           ; Set 180 only on the first zero-HP path.
83:BFC4   8   8   REP #$20          ; The other paths join directly here.
83:BFC6  16   8   LDA #$CE79
83:BFC9  16   8   STA $20           ; Restore the body word for the next visit. This does not restore row $09.
83:BFCB  16   8   RTL               ; Return with 16-bit A and byte indices.
```

### 83:BFD6

Initialize once and continue into the idle height test

```asm
; Source    M   X   Instruction       Interpretation
83:BFD6   8   8   LDA $02
83:BFD8   8   8   BNE $83:C00E      ; A nonzero substate bypasses setup.
83:BFDA   8   8   JSL $82827D       ; Run the common enemy initializer before local overrides.
83:BFDE   8   8   LDA #$40
83:BFE0   8   8   TSB $11
83:BFE2   8   8   STZ $3E           ; Clear the breakup latch.
83:BFE4   8   8   LDA #$00
83:BFE6   8   8   JSL $848F07       ; Request sequence zero.
83:BFEA   8   8   STZ $28
83:BFEC   8   8   LDA #$3C
83:BFEE   8   8   STA $27           ; Set body HP to 60.
83:BFF0   8   8   LDA #$02
83:BFF2   8   8   STA $26           ; Default contact damage is two.
83:BFF4   8   8   LDA #$04
83:BFF6   8   8   STA $12
83:BFF8   8   8   REP #$20
83:BFFA  16   8   LDA #$CE79
83:BFFD  16   8   STA $20           ; Install the body descriptor.
83:BFFF  16   8   LDA #$0140
83:C002  16   8   STA $1A           ; Store horizontal speed $0140.
83:C004  16   8   SEP #$20
83:C006   8   8   LDA #$40
83:C008   8   8   STA $1E           ; Set the low acceleration byte to $40.
83:C00A   8   8   INC $02
83:C00C   8   8   STZ $01           ; The common initializer had set +$01 to two. Reset it to idle here.
```

### 83:C00E

Idle vertical comparison with no horizontal threshold

```asm
; Source    M   X   Instruction       Interpretation
83:C00E   8   8   REP #$20
83:C010  16   8   LDA $08
83:C012  16   8   SEC
83:C013  16   8   SBC $0BB0         ; Subtract the player Y word.
83:C016  16   8   BCS $83:C01C
83:C018  16   8   EOR #$FFFF        ; On borrow, invert the difference and add one to recover the magnitude.
83:C01B  16   8   INC A
83:C01C  16   8   CMP #$0020        ; An absolute word difference of exactly 32 leaves the actor idle.
83:C01F  16   8   SEP #$20
83:C021   8   8   BCS $83:C029
83:C023   8   8   LDA #$02
83:C025   8   8   STA $01           ; Inside the threshold, select walking for the next dispatch.
83:C027   8   8   STZ $02
83:C029   8   8   JSL $82808F       ; The current dispatch still runs the idle display call.
83:C02D   8   8   RTS
```

### 83:C02E

Walking sequence and one-shot cut request

```asm
; Source    M   X   Instruction       Interpretation
83:C02E   8   8   JSL $848EEA
83:C032   8   8   JSL $82808F
83:C036   8   8   LDA $17           ; Read the entry flag after sequence and display work.
83:C038   8   8   BPL $83:C04D      ; A clear sign bit skips cutting.
83:C03A   8   8   AND #$7F
83:C03C   8   8   STA $17           ; Acknowledge bit 7 before invoking the cut.
83:C03E   8   8   JSR $C0D7         ; Run one six-sample pass, then rebuild affected edges.
83:C041   8   8   LDA $17
83:C043   8   8   CMP #$03          ; This comparison is after the cut and cannot gate its execution.
83:C045   8   8   BNE $83:C04D
```

### 83:C04D

Walking motion, loss of support and common floor-code test

```asm
; Source    M   X   Instruction       Interpretation
83:C04D   8   8   JSL $82823E       ; Run horizontal movement after cutting.
83:C051   8   8   JSL $8491BE       ; Refresh terrain state.
83:C055   8   8   LDA $2B
83:C057   8   8   BNE $83:C067      ; Any nonzero +$2B keeps walking.
83:C059   8   8   LDA #$04
83:C05B   8   8   STA $01           ; Set phase 4 on loss of support.
83:C05D   8   8   STA $2F           ; Also write the same byte to +$2F.
83:C05F   8   8   REP #$20
83:C061  16   8   STZ $1A           ; Clear both speed words for the start of the fall.
83:C063  16   8   STZ $1C
83:C065  16   8   SEP #$20
83:C067   8   8   JMP $C089         ; Both branches test the material byte at $C089.
```

### 83:C06A

Falling movement and landing

```asm
; Source    M   X   Instruction       Interpretation
83:C06A   8   8   JSL $8281E8       ; Use the falling motion helper before terrain refresh.
83:C06E   8   8   JSL $8491BE
83:C072   8   8   JSL $82808F
83:C076   8   8   LDA $2B
83:C078   8   8   BEQ $83:C089      ; Zero contact keeps the falling state.
83:C07A   8   8   LDA #$02
83:C07C   8   8   STA $01           ; A nonzero contact selects walking.
83:C07E   8   8   STZ $2F           ; Clear the falling flag.
83:C080   8   8   REP #$20
83:C082  16   8   LDA #$0140
83:C085  16   8   STA $1A           ; Restore $0140 to the horizontal word. This branch has no matching vertical store.
83:C087  16   8   SEP #$20
```

### 83:C089

Material test shared by walking and falling

```asm
; Source    M   X   Instruction       Interpretation
83:C089   8   8   LDA $2E
83:C08B   8   8   CMP #$3F          ; Only material $3F takes the HP clear.
83:C08D   8   8   BNE $83:C091
83:C08F   8   8   STZ $27           ; The common postpass will observe zero HP.
83:C091   8   8   RTS
```

### 83:C092

Airborne breakup uses a narrower contact test

```asm
; Source    M   X   Instruction       Interpretation
83:C092   8   8   JSL $8281E8
83:C096   8   8   JSL $8491BE
83:C09A   8   8   LDA $2B
83:C09C   8   8   AND #$04          ; Require contact bit 2 here. Ordinary landing tested any nonzero contact.
83:C09E   8   8   BEQ $83:C0A4
83:C0A0   8   8   LDA #$06
83:C0A2   8   8   STA $01           ; Store phase six and fall through to the same timer tick.
```

### 83:C0A4

Breakup clock and secondary effect arguments

```asm
; Source    M   X   Instruction       Interpretation
83:C0A4   8   8   DEC $33           ; Tick once, including the airborne path.
83:C0A6   8   8   BEQ $83:C0D2      ; Skip the entire effect path at zero.
83:C0A8   8   8   LDA $33
83:C0AA   8   8   LSR A
83:C0AB   8   8   BCC $83:C0B1      ; Only odd remaining values take the display call.
83:C0AD   8   8   JSL $82808F
83:C0B1   8   8   REP #$20
83:C0B3  16   8   LDA #$FFE0
83:C0B6  16   8   STA $0000         ; Write -32 to each coordinate argument.
83:C0B9  16   8   STA $0002
83:C0BC  16   8   LDA #$003F
83:C0BF  16   8   STA $0004         ; Write $003F to each range argument.
83:C0C2  16   8   STA $0006
83:C0C5  16   8   LDA #$0003
83:C0C8  16   8   STA $0008         ; Supply the cadence mask $0003.
83:C0CB  16   8   JSL $84A4C6       ; This service is reached on every surviving tick independently of the display branch.
83:C0CF  16   8   SEP #$20
83:C0D1   8   8   RTS
```

### 83:C0D2

Expiry returns to the ordinary postpass

```asm
; Source    M   X   Instruction       Interpretation
83:C0D2   8   8   JSL $828398       ; Clear the slot header and +$0E word.
83:C0D6   8   8   RTS               ; This RTS returns to $BF4F. The controller still executes the body and drill sequence.
```

### 82:8398

Slot clear reached from the last breakup tick

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Clear bytes 0 through 3 with two word stores.
82:839C  16   8   STZ $02
82:839E  16   8   STZ $0E           ; Clear the word at +$0E. The latch at +$3E is outside all three writes.
82:83A0  16   8   SEP #$20
82:83A2   8   8   RTL               ; Return normally to the phase routine.
```

### 83:C0D7

Cut selected by pose, then visit a five-column by four-row edge region

```asm
; Source    M   X   Instruction       Interpretation
83:C0D7   8   8   JSR $C2DD         ; Clear the work area before reading the pose.
83:C0DA   8   8   LDA $0F
83:C0DC   8   8   AND #$7F          ; Mask out the sequence flag and double the remaining byte to select a pair.
83:C0DE   8   8   ASL A
83:C0DF   8   8   TAX
83:C0E0   8   8   LDA $CE93,X       ; DBR $86 follows the reset setup at $80:801B through $801E. Signed pairs at $CE93 are (8,-30), (8,-46), (0,-78) and (-32,-94).
83:C0E3   8   8   STA $35
83:C0E5   8   8   LDA $CE94,X
83:C0E8   8   8   STA $36
83:C0EA   8   8   JSR $C132         ; The punch completes before any edge replacement.
83:C0ED   8   8   LDA #$04
83:C0EF   8   8   STA $32           ; Start at row 4.
83:C0F1   8   8   LDA #$05
83:C0F3   8   8   STA $31           ; Each row starts at column 5.
83:C0F5   8   8   LDA $32
83:C0F7   8   8   ASL A
83:C0F8   8   8   ASL A
83:C0F9   8   8   ASL A
83:C0FA   8   8   ADC $31
83:C0FC   8   8   STA $3A           ; The scratch index is 8 * row + column.
83:C0FE   8   8   TAX
83:C0FF   8   8   LDA $7FF200,X
83:C103   8   8   BIT #$40          ; Only entries with bit 6 set need attention.
83:C105   8   8   BEQ $83:C129
83:C107   8   8   BIT #$80          ; Bit 7 means a material classification is already cached.
83:C109   8   8   BNE $83:C122
83:C10B   8   8   LDA $31
83:C10D   8   8   ASL A
83:C10E   8   8   ASL A
83:C10F   8   8   ASL A
83:C110   8   8   ASL A
83:C111   8   8   ADC $35
83:C113   8   8   STA $29
83:C115   8   8   LDA $32
83:C117   8   8   ASL A
83:C118   8   8   ASL A
83:C119   8   8   ASL A
83:C11A   8   8   ASL A
83:C11B   8   8   ADC $36
83:C11D   8   8   STA $2A
83:C11F   8   8   JSR $C2F7         ; Uncached entries sample their computed offsets before the bit 0 test.
83:C122   8   8   BIT #$01          ; Bit 0 set leaves the solid neighbor unchanged.
83:C124   8   8   BNE $83:C129
83:C126   8   8   JSR $C1D8         ; Rebuild the open cell using its four cardinal neighbors.
83:C129   8   8   DEC $31
83:C12B   8   8   BNE $83:C0F5      ; Visit columns 5 through 1.
83:C12D   8   8   DEC $32
83:C12F   8   8   BNE $83:C0F1      ; Repeat for rows 4 through 1 even if no cell broke.
83:C131   8   8   RTS
```

### 83:C132

Six samples in two rows and a single conditional vertical shake

```asm
; Source    M   X   Instruction       Interpretation
83:C132   8   8   STZ $3D           ; Reset the per-pass number of successful cuts.
83:C134   8   8   LDA #$02
83:C136   8   8   STA $31
83:C138   8   8   STA $32           ; First cell is column 2, row 2.
83:C13A   8   8   LDA $35
83:C13C   8   8   CLC
83:C13D   8   8   ADC #$20          ; Begin 32 pixels beyond the pose offset in X.
83:C13F   8   8   STA $29
83:C141   8   8   LDA $36
83:C143   8   8   CLC
83:C144   8   8   ADC #$20          ; The same displacement applies in Y.
83:C146   8   8   STA $2A
83:C148   8   8   JSR $C17D         ; The first three calls use indices 18, 19 and 20.
83:C14B   8   8   JSR $C17D
83:C14E   8   8   JSR $C17D
83:C151   8   8   LDA #$02
83:C153   8   8   STA $31           ; Reset the column before moving down.
83:C155   8   8   INC $32
83:C157   8   8   LDA $35
83:C159   8   8   CLC
83:C15A   8   8   ADC #$20
83:C15C   8   8   STA $29
83:C15E   8   8   LDA $2A
83:C160   8   8   CLC
83:C161   8   8   ADC #$10          ; Increase the sampled Y by one 16-pixel cell.
83:C163   8   8   STA $2A
83:C165   8   8   JSR $C17D         ; The second three use indices 26, 27 and 28.
83:C168   8   8   JSR $C17D
83:C16B   8   8   JSR $C17D
83:C16E   8   8   LDA $3D
83:C170   8   8   BEQ $83:C17C      ; A zero count skips the shake. Multiple breaks still issue just one call.
83:C172   8   8   LDA #$04          ; A = four eligible camera visits.
83:C174   8   8   LDX #$02          ; X = unsigned offset of two pixels.
83:C176   8   8   LDY #$02          ; Y = two visits per phase.
83:C178   8   8   JSL $84A33C       ; The direct entry at $84:A33C uses all three explicit arguments.
83:C17C   8   8   RTS
```

### 83:C17D

Punch classification and marks for the edge pass

```asm
; Source    M   X   Instruction       Interpretation
83:C17D   8   8   LDA $32
83:C17F   8   8   ASL A
83:C180   8   8   ASL A
83:C181   8   8   ASL A
83:C182   8   8   ADC $31
83:C184   8   8   STA $3A           ; Cache the stride-eight row and column index.
83:C186   8   8   TAX
83:C187   8   8   LDA $7FF200,X
83:C18B   8   8   ORA #$80          ; Each of the six core cells gets bit 7 with no solid bit, even when the sample will fail.
83:C18D   8   8   STA $7FF200,X
83:C191   8   8   JSL $8490A0       ; Classify the original material using +$29 and +$2A.
83:C195   8   8   CMP #$34
83:C197   8   8   BCC $83:C1CE      ; An unsigned result below $34 skips every mark, the debris request and the count.
83:C199   8   8   PHB
83:C19A   8   8   LDA #$7F
83:C19C   8   8   PHA
83:C19D   8   8   PLB               ; Temporarily address WRAM through bank $7F.
83:C19E   8   8   LDX $3A
83:C1A0   8   8   LDA #$40
83:C1A2   8   8   ORA $F200,X
83:C1A5   8   8   STA $F200,X       ; OR bit 6 into the center.
83:C1A8   8   8   LDA #$40
83:C1AA   8   8   ORA $F1FF,X
83:C1AD   8   8   STA $F1FF,X       ; Mark the left neighbor.
83:C1B0   8   8   LDA #$40
83:C1B2   8   8   ORA $F201,X
83:C1B5   8   8   STA $F201,X       ; Mark the right neighbor.
83:C1B8   8   8   LDA #$40
83:C1BA   8   8   ORA $F1F8,X
83:C1BD   8   8   STA $F1F8,X       ; Mark the previous row.
83:C1C0   8   8   LDA #$40
83:C1C2   8   8   ORA $F208,X
83:C1C5   8   8   STA $F208,X       ; Mark the next row.
83:C1C8   8   8   PLB               ; Restore the caller data bank before the debris routine.
83:C1C9   8   8   JSR $C316         ; Request debris before the count increments.
83:C1CC   8   8   INC $3D           ; Allocation failure does not suppress the cut or its shake.
83:C1CE   8   8   LDA $29
83:C1D0   8   8   CLC
83:C1D1   8   8   ADC #$10
83:C1D3   8   8   STA $29           ; Advance X by one cell even on a failed material test.
83:C1D5   8   8   INC $31           ; Advance the column independently of X.
83:C1D7   8   8   RTS
```

### 83:C1D8

Build the high two neighbor bits from left and right

```asm
; Source    M   X   Instruction       Interpretation
83:C1D8   8   8   STZ $34           ; Start the mask at zero.
83:C1DA   8   8   LDX $3A
83:C1DC   8   8   LDA $7FF1FF,X     ; The left cache entry sits one byte before the current index.
83:C1E0   8   8   BMI $83:C200      ; Skip sampling when the sign bit marks a cached classification.
83:C1E2   8   8   LDA $31
83:C1E4   8   8   ASL A
83:C1E5   8   8   ASL A
83:C1E6   8   8   ASL A
83:C1E7   8   8   ASL A
83:C1E8   8   8   CLC
83:C1E9   8   8   ADC $35
83:C1EB   8   8   SEC
83:C1EC   8   8   SBC #$10          ; Otherwise move the X offset 16 pixels left.
83:C1EE   8   8   STA $29
83:C1F0   8   8   LDA $32
83:C1F2   8   8   ASL A
83:C1F3   8   8   ASL A
83:C1F4   8   8   ASL A
83:C1F5   8   8   ASL A
83:C1F6   8   8   CLC
83:C1F7   8   8   ADC $36
83:C1F9   8   8   STA $2A
83:C1FB   8   8   DEX
83:C1FC   8   8   JSR $C2F7         ; Sample at index minus one, then restore X.
83:C1FF   8   8   INX
83:C200   8   8   AND #$01          ; Only bit 0 enters the neighbor mask.
83:C202   8   8   TSB $34
83:C204   8   8   ASL $34           ; Shift once after inserting left.
83:C206   8   8   LDA $7FF201,X     ; Repeat for the right neighbor.
83:C20A   8   8   BMI $83:C22A
83:C20C   8   8   LDA $31
83:C20E   8   8   ASL A
83:C20F   8   8   ASL A
83:C210   8   8   ASL A
83:C211   8   8   ASL A
83:C212   8   8   CLC
83:C213   8   8   ADC $35
83:C215   8   8   CLC
83:C216   8   8   ADC #$10          ; Move the X offset 16 pixels right.
83:C218   8   8   STA $29
83:C21A   8   8   LDA $32
83:C21C   8   8   ASL A
83:C21D   8   8   ASL A
83:C21E   8   8   ASL A
83:C21F   8   8   ASL A
83:C220   8   8   CLC
83:C221   8   8   ADC $36
83:C223   8   8   STA $2A
83:C225   8   8   INX
83:C226   8   8   JSR $C2F7         ; Sample at index plus one.
83:C229   8   8   DEX
83:C22A   8   8   AND #$01
83:C22C   8   8   TSB $34
83:C22E   8   8   ASL $34           ; Shift again before inserting the upper neighbor.
```

### 83:C230

Finish the mask with up and down and convert it to a word index

```asm
; Source    M   X   Instruction       Interpretation
83:C230   8   8   LDA $7FF1F8,X     ; The upper cache address is eight bytes below the current index.
83:C234   8   8   BMI $83:C259
83:C236   8   8   LDA $31
83:C238   8   8   ASL A
83:C239   8   8   ASL A
83:C23A   8   8   ASL A
83:C23B   8   8   ASL A
83:C23C   8   8   CLC
83:C23D   8   8   ADC $35
83:C23F   8   8   STA $29
83:C241   8   8   LDA $32
83:C243   8   8   ASL A
83:C244   8   8   ASL A
83:C245   8   8   ASL A
83:C246   8   8   ASL A
83:C247   8   8   CLC
83:C248   8   8   ADC $36
83:C24A   8   8   SEC
83:C24B   8   8   SBC #$10          ; Offset Y by minus 16.
83:C24D   8   8   STA $2A
83:C24F   8   8   PHX
83:C250   8   8   TXA
83:C251   8   8   SEC
83:C252   8   8   SBC #$08
83:C254   8   8   TAX
83:C255   8   8   JSR $C2F7         ; Sample at index minus eight. PHX and PLX preserve the center.
83:C258   8   8   PLX
83:C259   8   8   AND #$01
83:C25B   8   8   TSB $34
83:C25D   8   8   ASL $34           ; The last shift leaves left, right and up in bits 3, 2 and 1.
83:C25F   8   8   LDA $7FF208,X     ; Check the lower neighbor at index plus eight.
83:C263   8   8   BMI $83:C286
83:C265   8   8   LDA $31
83:C267   8   8   ASL A
83:C268   8   8   ASL A
83:C269   8   8   ASL A
83:C26A   8   8   ASL A
83:C26B   8   8   CLC
83:C26C   8   8   ADC $35
83:C26E   8   8   STA $29
83:C270   8   8   LDA $32
83:C272   8   8   ASL A
83:C273   8   8   ASL A
83:C274   8   8   ASL A
83:C275   8   8   ASL A
83:C276   8   8   CLC
83:C277   8   8   ADC $36
83:C279   8   8   CLC
83:C27A   8   8   ADC #$10          ; Offset Y by plus 16 if the lower entry still needs a sample.
83:C27C   8   8   STA $2A
83:C27E   8   8   TXA
83:C27F   8   8   CLC
83:C280   8   8   ADC #$08
83:C282   8   8   TAX
83:C283   8   8   JSR $C2F7         ; No index restore is needed because X will be replaced.
83:C286   8   8   AND #$01
83:C288   8   8   ORA $34           ; Combine the lower bit with the three earlier contributions.
83:C28A   8   8   STA $34
83:C28C   8   8   ASL A
83:C28D   8   8   TAX               ; X takes twice the mask in the inclusive range 0 through 30.
```

### 83:C28E

Write a replacement for the center, including zero map IDs

```asm
; Source    M   X   Instruction       Interpretation
83:C28E   8   8   LDA $31
83:C290   8   8   ASL A
83:C291   8   8   ASL A
83:C292   8   8   ASL A
83:C293   8   8   ASL A
83:C294   8   8   CLC
83:C295   8   8   ADC $35
83:C297   8   8   STA $29           ; Restore the center offset after any neighbor probes.
83:C299   8   8   LDA $32
83:C29B   8   8   ASL A
83:C29C   8   8   ASL A
83:C29D   8   8   ASL A
83:C29E   8   8   ASL A
83:C29F   8   8   CLC
83:C2A0   8   8   ADC $36
83:C2A2   8   8   STA $2A           ; Use the center Y, independent of the last neighbor examined.
83:C2A4   8   8   REP #$20
83:C2A6  16   8   LDA $CE9B,X       ; DBR $86 selects the same 16 little-endian words as MoleBorerTerrain.Edges.
83:C2A9  16   8   STA $0008         ; Save the selected word at absolute $0008. No zero check intervenes.
83:C2AC  16   8   LDA $29
83:C2AE  16   8   AND #$00FF
83:C2B1  16   8   BIT #$0080
83:C2B4  16   8   BEQ $83:C2B9
83:C2B6  16   8   ORA #$FF00        ; Sign-extend the low X byte on bit 7.
83:C2B9  16   8   CLC
83:C2BA  16   8   ADC $05
83:C2BC  16   8   STA $0000         ; Store the world X coordinate at scratch $0000. The table poses and stencil bound the signed X offset to -32 through 104.
83:C2BF  16   8   LDA $2A
83:C2C1  16   8   AND #$00FF
83:C2C4  16   8   BIT #$0080
83:C2C7  16   8   BEQ $83:C2CC
83:C2C9  16   8   ORA #$FF00        ; Sign-extend the low Y byte on bit 7.
83:C2CC  16   8   CLC
83:C2CD  16   8   ADC $08
83:C2CF  16   8   STA $0002         ; Store the world Y coordinate at scratch $0002. The equivalent Y bounds are -94 through 50.
83:C2D2  16   8   SEP #$20
83:C2D4   8   8   JSL $849111       ; Write the map word through the terrain service.
83:C2D8   8   8   JSL $80B8D7       ; Invoke the follow-up update with the same caller scratch.
83:C2DC   8   8   RTS
```

### 83:C2DD

Clear one seed plus 48 overlapping forward copies

```asm
; Source    M   X   Instruction       Interpretation
83:C2DD   8   8   PHB
83:C2DE   8   8   LDA #$7F
83:C2E0   8   8   PHA
83:C2E1   8   8   PLB               ; Select bank $7F.
83:C2E2   8   8   STZ $F200         ; With byte A, zero one byte at $7F:F200.
83:C2E5   8   8   REP #$30
83:C2E7  16  16   LDX #$F200        ; The source starts at the zero seed.
83:C2EA  16  16   LDY #$F201        ; The destination is one byte ahead of the source.
83:C2ED  16  16   LDA #$002F        ; MVN transfers A + 1 bytes. $002F means 48 copies.
83:C2F0  16  16   MVN $7F,$7F       ; Propagation clears $7F:F200 through $7F:F230 inclusive, 49 bytes in all.
83:C2F3  16  16   PLB               ; Restore the old data bank after MVN.
83:C2F4  16  16   SEP #$30          ; Both widths return to eight.
83:C2F6   8   8   RTS
```

### 83:C2F7

Lazy material cache for neighbors outside the six core entries

```asm
; Source    M   X   Instruction       Interpretation
83:C2F7   8   8   PHX
83:C2F8   8   8   JSL $8490A0       ; The caller supplies the two signed byte offsets and saves the cache index on the stack.
83:C2FC   8   8   PLX
83:C2FD   8   8   CMP #$34
83:C2FF   8   8   BCC $83:C30B      ; Only material $34 or greater gets the solid bit.
83:C301   8   8   LDA $7FF200,X
83:C305   8   8   ORA #$01
83:C307   8   8   STA $7FF200,X     ; Set bit 0 while preserving the touched bit.
83:C30B   8   8   LDA $7FF200,X
83:C30F   8   8   ORA #$80          ; Set bit 7 on either outcome. A returns the classified byte.
83:C311   8   8   STA $7FF200,X
83:C315   8   8   RTS
```

### 83:C316

One random selection per broken core cell

```asm
; Source    M   X   Instruction       Interpretation
83:C316   8   8   LDA #$03
83:C318   8   8   STA $3B           ; Initialize the descending piece cursor to three.
83:C31A   8   8   JSL $849086       ; Consume the random draw even if the very first allocation fails.
83:C31E   8   8   AND #$3C          ; Select one of 16 aligned four-byte groups.
83:C320   8   8   STA $3C
83:C322   8   8   JSL $8282D3       ; Request an effect slot. The first entry has X8 and a retry has X16. REP #$30 in the callee normalizes both.
```

### 83:C326

Fill one unlinked effect slot and retry until failure or four successes

```asm
; Source    M   X   Instruction       Interpretation
83:C326   8  16   BNE $83:C384      ; A failed allocation skips every store and stops the current burst.
83:C328   8  16   INC $0000,X       ; On success X is a 16-bit slot address. Increment its zero status byte.
83:C32B   8  16   LDA $11
83:C32D   8  16   STA $0011,X       ; Copy the parent flags.
83:C330   8  16   LDA $18
83:C332   8  16   STA $0018,X       ; Copy +$18 rather than installing a parent pointer.
83:C335   8  16   LDA #$23
83:C337   8  16   STA $000A,X       ; Set the small effect ID to $23.
83:C33A   8  16   REP #$20
83:C33C  16  16   LDA $29
83:C33E  16  16   AND #$00FF
83:C341  16  16   BIT #$0080
83:C344  16  16   BEQ $83:C349
83:C346  16  16   ORA #$FF00        ; Sign-extend the X sample offset.
83:C349  16  16   CLC
83:C34A  16  16   ADC $05
83:C34C  16  16   AND #$FFF0        ; Align the sum down to the 16-pixel cell.
83:C34F  16  16   CLC
83:C350  16  16   ADC #$0008
83:C353  16  16   STA $0005,X       ; Store the X center at child +$05.
83:C356  16  16   LDA $2A
83:C358  16  16   AND #$00FF
83:C35B  16  16   BIT #$0080
83:C35E  16  16   BEQ $83:C363
83:C360  16  16   ORA #$FF00        ; Sign-extend the Y sample offset.
83:C363  16  16   CLC
83:C364  16  16   ADC $08
83:C366  16  16   AND #$FFF0
83:C369  16  16   CLC
83:C36A  16  16   ADC #$0008
83:C36D  16  16   STA $0008,X       ; Store the Y center. Adding eight to a word masked by $FFF0 cannot carry.
83:C370  16  16   LDA $3B           ; The word overlaps the base byte. Only the low result will survive.
83:C372  16  16   ADC $3C
83:C374  16  16   AND #$00FF        ; Mask off the high byte after adding base and piece. The largest index is $3F.
83:C377  16  16   TAY
83:C378  16  16   SEP #$20
83:C37A   8  16   LDA $CEBB,Y       ; At DBR $86 the table includes $80 in every selector. Offsets $24 through $27 select $81, $85, $86 and $89.
83:C37D   8  16   STA $000B,X       ; Store the full selector in child +$0B.
83:C380   8  16   DEC $3B
83:C382   8  16   BPL $83:C322      ; Retry with the next lower index. A successful burst consumes offsets 3, 2, 1 and 0.
83:C384   8  16   SEP #$10          ; Both outcomes restore byte indices before returning.
83:C386   8   8   RTS
```

### 82:82D3

Small effect allocation boundary and failure result

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8   8   REP #$30          ; Force both widths to sixteen on first attempt and retries.
82:82D5  16  16   LDX #$1928        ; Begin at absolute $1928.
82:82D8  16  16   LDA $0000,X
82:82DB  16  16   BEQ $82:833B      ; A zero header word branches to the shared success return.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Advance by one $20-byte record.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08        ; Stop before $1D08, after at most 31 records.
82:82E6  16  16   BCC $82:82D8
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; A = 1 leaves Z clear on failure. X remains wide.
82:82EC   8  16   RTL
```

### 82:833B

Small effect allocation success

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z and leave X wide. The caller uses BNE to reject a failed request.
82:833D   8  16   RTL
```

### 84:9111

Long-call gateway to the map writer

```asm
; Source    M   X   Instruction       Interpretation
84:9111   8   8   JSR $9115         ; The local helper takes coordinates in $0000 and $0002 and a map ID in $0008.
84:9114   8   8   RTL
```

### 84:9115

Commit the chosen edge word in WRAM

```asm
; Source    M   X   Instruction       Interpretation
84:9115   8   8   PHP
84:9116   8   8   PHD
84:9117   8   8   REP #$30
84:9119  16  16   LDA #$0000
84:911C  16  16   TCD               ; Use zero as the direct-page base for the global arguments.
84:911D  16  16   JSR $916A         ; Calculate X from the supplied coordinates.
84:9120  16  16   LDA $08           ; Read the map ID as a word.
84:9122  16  16   STA $7E2000,X     ; Write to the map array at $7E:2000 plus X.
84:9126  16  16   PLD
84:9127  16  16   PLP               ; Restore caller widths.
```

### 84:9128

Return from the map writer

```asm
; Source    M   X   Instruction       Interpretation
84:9128   8   8   RTS               ; RTS returns to the long-call gateway.
```

### 80:D267

Choose the active enemy pass before camera work

```asm
; Source    M   X   Instruction       Interpretation
80:D267   8   8   LDX $1F15
80:D26A   8   8   BEQ $80:D271      ; Zero selects the normal enemy loop.
80:D26C   8   8   JSR $D51D         ; The alternate loop uses a restricted set of dispatches.
80:D26F   8   8   BRA $80:D274
```

### 80:D271

Normal enemy pass precedes the gated camera update

```asm
; Source    M   X   Instruction       Interpretation
80:D271   8   8   JSR $D500         ; Process the enemy slots first. The cut may seed the camera state in this call.
80:D274   8   8   LDA #$80
80:D276   8   8   STA $1F1C
80:D279   8   8   LDX $1F19
80:D27C   8   8   BNE $80:D282
80:D27E   8   8   JSL $819D5D
80:D282   8   8   STZ $1F1C
80:D285   8   8   LDX $1F19         ; Read the gate again after the previous service.
80:D288   8   8   BNE $80:D293      ; A nonzero gate skips the camera consumer at this site.
80:D28A   8   8   JSR $DDF1         ; The same update can consume the first visit if the request is still active.
```

### 80:D500

Normal enemy slot iteration starts at $0E68

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68
80:D505  16   8   TCD               ; Install the slot base as direct page.
80:D506  16   8   SEP #$30          ; Force byte accumulator and index registers before each ID test.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; An empty status skips the dispatch.
80:D50C   8   8   JSR $D546         ; A live slot calls the ID dispatcher.
```

### 80:D50F

Normal enemy slot stride

```asm
; Source    M   X   Instruction       Interpretation
80:D50F  16   8   REP #$21          ; A Mole Borer return has M16 and the empty path has M8. REP normalizes both and clears carry.
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; Advance by 64 bytes per enemy.
80:D515  16   8   CMP #$1228        ; The $1228 boundary is exclusive. There are fifteen slots.
80:D518  16   8   BCC $80:D505
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 84:A33C

Install all three explicit vertical shake parameters

```asm
; Source    M   X   Instruction       Interpretation
84:A33C   8   8   PHP
84:A33D   8   8   SEP #$30
84:A33F   8   8   STA $1E7A         ; Replace the previous lifetime, even if the bit is already enabled.
84:A342   8   8   STX $1E83         ; X sets the unsigned amplitude.
84:A345   8   8   STY $1E7F         ; Y sets the period.
84:A348   8   8   STY $1E81         ; Start the countdown at the full period.
84:A34B   8   8   STZ $1E85         ; Restart the phase even on a repeated cut.
84:A34E   8   8   LDA #$02
84:A350   8   8   TSB $1E78         ; Enable bit 1 and preserve the other flags.
84:A353   8   8   PLP               ; Restore the byte widths used by this caller.
```

### 84:A354

Return from the vertical request

```asm
; Source    M   X   Instruction       Interpretation
84:A354   8   8   RTL               ; The caller resumes at $83:C17C.
```

### 80:DDF1

Find the vertical phase consumer after the camera state dispatch

```asm
; Source    M   X   Instruction       Interpretation
80:DDF1   8   8   PHP
80:DDF2   8   8   PHD
80:DDF3   8   8   REP #$20
80:DDF5  16   8   LDA #$1E48
80:DDF8  16   8   TCD               ; D = $1E48. Camera +$30 aliases absolute $1E78.
80:DDF9  16   8   LDX $01
80:DDFB  16   8   JSR ($DE29,X)     ; Invoke the current camera state before processing the enabled axes.
80:DDFE  16   8   LDA $30
80:DE00  16   8   BIT #$0001
80:DE03  16   8   BEQ $80:DE08
80:DE05  16   8   JSR $E169         ; The horizontal request has its own timer.
80:DE08  16   8   LDA $30
80:DE0A  16   8   BIT #$0002        ; Check bit 1 for the vertical request.
80:DE0D  16   8   BEQ $80:DE12
80:DE0F  16   8   JSR $E19A         ; Consume one eligible visit. The called code returns with word A.
```

### 80:E19A

First three eligible visits of a fresh 4, 2, 2 request

```asm
; Source    M   X   Instruction       Interpretation
80:E19A  16   8   SEP #$20
80:E19C   8   8   DEC $32           ; The lifetime is decremented before any movement.
80:E19E   8   8   BEQ $80:E1C4      ; Visit four reaches zero and bypasses the phase clock.
80:E1A0   8   8   DEC $39           ; Visits one through three leave the countdown at 1, 2 after reload, then 1.
80:E1A2   8   8   BNE $80:E1AE
80:E1A4   8   8   LDA $3D
80:E1A6   8   8   EOR #$80          ; Only visit two toggles bit 7 for these inputs.
80:E1A8   8   8   STA $3D
80:E1AA   8   8   LDA $37
80:E1AC   8   8   STA $39
80:E1AE   8   8   LDA $3D
80:E1B0   8   8   BMI $80:E1C8      ; The negative phase skips the addition on visits two and three.
80:E1B2   8   8   LDA $3B           ; Visit one reads amplitude two.
80:E1B4   8   8   STA $0000
80:E1B7   8   8   STZ $0001         ; Zero-extend this amplitude before the 16-bit addition.
80:E1BA   8   8   REP #$21
80:E1BC  16   8   LDA $08
80:E1BE  16   8   ADC $0000
80:E1C1  16   8   STA $08           ; Add two to camera Y on visit one only. The skipped phase never subtracts two.
80:E1C3  16   8   RTS
```

### 80:E1C4

Lifetime expiry and no-add return

```asm
; Source    M   X   Instruction       Interpretation
80:E1C4   8   8   LDA #$02
80:E1C6   8   8   TRB $30           ; Visit four clears bit 1.
80:E1C8   8   8   REP #$20          ; The negative phase branches here without clearing that bit.
80:E1CA  16   8   RTS
```

### 84:A4C6

Breakup cadence uses the shared counter

```asm
; Source    M   X   Instruction       Interpretation
84:A4C6  16   8   PHP
84:A4C7  16   8   SEP #$30
84:A4C9   8   8   LDA $0B9C         ; Read the low byte of the shared counter.
84:A4CC   8   8   AND $0008         ; Mask with the $03 supplied by the caller.
84:A4CF   8   8   BNE $84:A518      ; Skip the burst when either low bit is set. The local breakup clock independently gates display.
```

## Sources

- `docs/enemies/native/review/X1-MoleBorer.md`
- `XSharp.Enemies.X1/Enemies/Functional/MoleBorer.cs`
- `XSharp.Enemies.X1/Enemies/Functional/MoleBorerTerrain.cs`
- `XSharp.Enemies.X1/Enemies/Functional/MoleBorerDebris.cs`
- `XSharp.Tests/X1MoleBorerReviewTests.cs`
- `docs/parity/native-code/x1/x1-camera-scroll.md`
- `XSharp.LevelSandbox/Assets/Levels/X1/03.xlevel`

## Open questions

- The stage records establish placements. Camera activation and entity availability determine which placements run. No live spawn or camera trace was collected.
- MoleBorer.CutTerrain discards the count returned by MoleBorerTerrain.Cut and has no corresponding shake call here. The native additions describe writes to the camera word. Final display movement also depends on other camera updates.
- The native body hit stores six and ticks immediately. Managed OnDamaged stores six while ThinkOriginalControl ticks at entry. Comparing consecutive hits requires the actual host collision schedule.
- The native zero-HP transition adds four to the current phase. The managed OnBreak instead maps every live phase except falling to stationary breakup. Reaching this test while still idle with zero HP has not been established.
- The four signed pose pairs and four drill descriptors agree with managed cases 0 through 3. The native low-seven-bit mask does not enforce that range. No out-of-range pose is inferred.

# X2 — Bubble Crab summons, individual shields and the transition from ascent to pursuit

X2 USA. No placed type 3 ID $25 occurs in the supplied stage index. Bubble Crab, type 3 $1E subtype zero, is placed at $29:E286 in stage $03 event 155 (3968,663) and $29:FD64 in stage $0C event 7 (384,1175). Its special action $08 can request up to three $25 actors. Each successful actor must obtain a separate $09/$06 projectile shield or retire. The shield tracks integer coordinates and protects the actor until cleared or broken. The released actor finishes its current movement before committing to one Cx4 aim on the following visit. Addresses in bank $80 use the high mirror of the bank $00 slot code. The standard data bank is $06 from $00:8038..803B.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 summon | +$01 | 1 | Phase offsets zero for setup, two for live and four for delayed removal. | `04:A9CE`, `04:AA0B`, `04:AA80` |
| Type 3 summon | +$02 | 1 | Motion offsets zero, two, four and six mean rise, cross, hold and release. | `04:AA0D`, `04:AA5D`, `04:AA68`, `04:AAD8`, `04:AAF2` |
| Type 3 summon | +$03 | 1 | Released motion selector. Zero computes the aim and two reuses it. | `04:AA0F`, `04:AB0B`, `04:AB16` |
| Type 3 summon | +$05 | 2 | Integer X above a fraction at +$04. | `04:AA3B`, `04:AAC6`, `04:AB24` |
| Type 3 summon | +$08 | 2 | Integer Y. The surface overwrite preserves the fraction at +$07. | `04:AA40`, `04:AAA6`, `04:AAE8`, `04:AB02`, `04:AB29` |
| Type 3 summon | +$0A | 1 | Type 3 ID $25 assigned by the owner. | `07:C92C`, `80:D221` |
| Type 3 summon | +$0B | 1 | Subtype zero. | `07:C931` |
| Type 3 summon | +$11 | 1 | Owner attributes with bits $0E replaced. Nonzero weapon response clears those bits temporarily. | `04:AA1D`, `04:AA5B`, `04:AA76` |
| Type 3 summon | +$1A | 2 | X velocity in signed 1/256 pixels per step. | `04:AA31`, `04:AACE`, `04:AAF4`, `04:AB41` |
| Type 3 summon | +$1C | 2 | Y velocity in the same units, positive upward. | `04:AA36`, `04:AAAC`, `04:AB46`, `04:AB51` |
| Type 3 summon | +$20 | 2 | Collision descriptor $06:C9F0, offset (0,-1), half extents (8,6). | `04:AA42`, `04:AA45` |
| Type 3 summon | +$26 | 1 | Two contact damage. | `04:AA29`, `04:AA6A` |
| Type 3 summon | +$27 | 1 | Three HP with marker bit 7 ignored by the life test. | `04:AA25`, `04:AA78`, `04:AA7A` |
| Type 3 summon | +$28 | 1 | Response row $08. | `04:AA4D`, `04:AA6E` |
| Type 3 summon | +$30 | 1 | Protection byte incremented by both actor and shield. Any nonzero value inhibits weapon processing. | `04:AA49`, `04:AA62`, `07:E7AE`, `07:E814`, `04:AA6E` |
| Type 3 summon | +$33 | 2 | Boss direct page. | `07:C941`, `04:AA07` |
| Type 3 summon | +$35 | 1 | Saved attribute mask $0C. | `04:AA21`, `04:AA59` |
| Type 3 summon | +$36 | 1 | Pattern zero through three. | `07:C936`, `04:AAB0` |
| Type 3 summon | +$37 | 1 | Ordinal zero through two. Failures can leave gaps. | `07:C93B`, `04:AAB8` |
| Type 3 summon | +$38 | 1 | Surface movement countdown. | `04:AAD4`, `04:AAEC` |
| Bubble Crab owner | +$03 | 1 | Special action $08 for the summon or spread branch. | `07:C76A`, `07:C783`, `07:C8BE` |
| Bubble Crab owner | +$34 | 1 | Attempt counter, then $3C at volley end. | `07:C8F8`, `07:C939`, `07:C948`, `07:C952`, `07:C963` |
| Bubble Crab owner | +$3B | 1 | Current special subphase. | `07:C785`, `07:C8A1`, `07:C8CE`, `07:C8EE`, `07:C95C` |
| Bubble Crab owner | +$3D | 1 | Destination pattern shared by the volley. | `07:C8F6`, `07:C934` |
| Projectile $09 subtype $06 | +$01 | 1 | Phase offset into $07:E79E. | `07:E796`, `07:E7A8` |
| Projectile $09 subtype $06 | +$20 | 2 | Shield descriptor $06:DECA, centered with half extents 12. | `07:E7D9`, `07:E7DC` |
| Projectile $09 subtype $06 | +$27 | 1 | Three initial HP. | `07:E7C1`, `07:E80A` |
| Projectile $09 subtype $06 | +$28 | 1 | Response row three during the call and zero on return. | `07:E794`, `07:E79B` |
| Projectile $09 subtype $06 | +$37 | 2 | 16-bit backlink to the summoned actor. | `04:A9FB`, `07:E7AC`, `07:E7EC`, `07:E812` |
| WRAM bank $7F | $CD90 | 1 | Count of allocated shields, excluding crabs remaining after release. | `07:C12F`, `07:C8B4`, `07:C8E0`, `04:A9EF`, `04:A9F4`, `07:E82A`, `07:E82F` |
| WRAM bank $7F | $CD91 | 1 | Normal group clearing writes one. Defeat writes $FF. | `07:C133`, `07:C350`, `07:C8DC`, `07:C8E8`, `07:E7FA` |
| Low WRAM | $1F40 | 2 | Integer water surface Y. | `04:AAA3`, `04:AAE5`, `04:AAFF` |
| ROM bank $06 | $C9FA | 32 | Four rows with four little-endian pixel targets each. Rows are (36,108,204,204), (52,156,204,220), (60,92,212,212), (44,148,204,188). This owner uses the first three in each row. | `04:AAC2` |
| Cx4 registers | $7F80 | 2 | Horizontal delta. | `04:AB26` |
| Cx4 registers | $7F83 | 2 | Vertical delta, positive up. | `04:AB2F` |
| Cx4 registers | $7F86 | 2 | Requested length $0400. | `04:AB1D` |
| Cx4 registers | $7F89 | 2 | Returned X component. | `04:AB3E` |
| Cx4 registers | $7F8C | 2 | Returned Y component. | `04:AB43` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FBD8` | `17 FD` | `80` | `80:FD17` | `80:D225` | Type 3 directory $FB8E plus 2*$25. |
| `80:FD18` | `CE A9 04` | encoded | `04:A9CE` | `80:FD17` | Enter with M8/X8. The bridge RTS and handler RTL are independent of returned widths. |
| `04:A9D4` | `DA A9` | `04` | `04:A9DA` | `04:A9D0` | Phase zero initializes. |
| `04:A9D6` | `59 AA` | `04` | `04:AA59` | `04:A9D0` | Phase two updates. |
| `04:A9D8` | `5E AB` | `04` | `04:AB5E` | `04:A9D0` | Phase four removes. |
| `04:A9DD` | `1C DB 00` | encoded | `00:DB1C` | `04:A9DC` | Search the eight slots at $1318 through $14D8, stride $40. The result is M8/X16 with Z set for success. |
| `04:AA03` | `5C DB 00` | encoded | `00:DB5C` | `04:AA02` | Clear actor words +$00, +$02 and +$0E. Return with X16, bypassing all motion. |
| `04:AA56` | `90 C6 08` | encoded | `08:C690` | `04:AA55` | Request group $33 sequence $13. The service restores M8/X8 and this pass falls directly into movement. |
| `04:AA6B` | `52 D7 08` | encoded | `08:D752` | `04:AA6A` | Scan player or vehicle overlap. |
| `04:AA6F` | `9A D7 08` | encoded | `08:D79A` | `04:AA6E` | Weapon scan establishes X16 internally and returns M8/X8. Nonzero +$30 or zero +$0E suppresses the scan. |
| `04:AA83` | `13 D8 00` | encoded | `00:D813` | `04:AA82` | Check integer camera bounds even on the phase change. |
| `04:AA89` | `5C DB 00` | encoded | `00:DB5C` | `04:AA88` | Remove immediately on rejection, potentially preempting phase $04. |
| `04:AA8D` | `59 D8 00` | encoded | `00:D859` | `04:AA8C` | Both paths run the display-window check, even after slot clearing. |
| `04:AA91` | `99 AA` | `04` | `04:AA99` | `04:AA5F` | Motion zero rises. |
| `04:AA93` | `DF AA` | `04` | `04:AADF` | `04:AA5F` | Motion two crosses the surface. |
| `04:AA95` | `FD AA` | `04` | `04:AAFD` | `04:AA5F` | Motion four waits. |
| `04:AA97` | `0B AB` | `04` | `04:AB0B` | `04:AA5F` | Motion six uses the release selector. |
| `04:AA9A` | `AF D9 00` | encoded | `00:D9AF` | `04:AA99` | Add X velocity and subtract Y velocity with sign propagation. PHP and PLP preserve caller widths. |
| `04:AADB` | `73 C6 08` | encoded | `08:C673` | `04:AADA` | Advance the sequence once. |
| `04:AAE0` | `AF D9 00` | encoded | `00:D9AF` | `04:AADF` | Integrate first, including the final step. |
| `04:AAF9` | `73 C6 08` | encoded | `08:C673` | `04:AAF8` | Advance once. |
| `04:AB07` | `73 C6 08` | encoded | `08:C673` | `04:AB06` | Advance before the common protection check. |
| `04:AB10` | `14 AB` | `04` | `04:AB14` | `04:AB0D` | Selector zero aims and moves. |
| `04:AB12` | `55 AB` | `04` | `04:AB55` | `04:AB0D` | Selector two moves without retargeting. |
| `04:AB39` | `83 26 7E` | encoded | `7E:2683` | `04:AB38` | Call WRAM with A=$02 and Y=$0D. REP immediately reasserts M16. Byte indexes on the outgoing path follow the service ABI assumed by the caller. |
| `04:AB56` | `AF D9 00` | encoded | `00:D9AF` | `04:AB55` | Integrate on the first aimed visit as well as later visits. |
| `04:AB5A` | `73 C6 08` | encoded | `08:C673` | `04:AB59` | Advance once and return to protection and contact checks. |
| `04:AB5F` | `F0 E0 08` | encoded | `08:E0F0` | `04:AB5E` | Request the effect at integer coordinates. $08:E0F0 stages $0508 and uses the type 1 allocator. Its PLP restores the caller status. |
| `04:AB63` | `5C DB 00` | encoded | `00:DB5C` | `04:AB62` | Clear the slot even if the effect allocation failed. This actor never decrements the shield count. |
| `80:FBCA` | `F4 FC` | `80` | `80:FCF4` | `80:D225` | Type 3 owner $1E. |
| `80:FCF5` | `9D C0 07` | encoded | `07:C09D` | `80:FCF4` | Enter the placed boss controller. |
| `07:C0A5` | `A9 C0` | `07` | `07:C0A9` | `07:C0A2` | Subtype zero selects the boss body. |
| `07:C0B0` | `9F C2` | `07` | `07:C29F` | `07:C0AB` | Combat phase. |
| `07:C2A0` | `E5 E2 08` | encoded | `08:E2E5` | `07:C29F` | Check remaining player HP. |
| `07:C389` | `6A C7` | `07` | `07:C76A` | `07:C2A5` | Combat action $16. |
| `07:C76F` | `79 C7` | `07` | `07:C779` | `07:C76C` | Special zero chooses a new attack. |
| `07:C777` | `A1 C8` | `07` | `07:C8A1` | `07:C76C` | Special eight enters summon or spread. |
| `07:C77A` | `42 CB 08` | encoded | `08:CB42` | `07:C779` | Take a random low nibble. |
| `07:C8A6` | `B4 C8` | `07` | `07:C8B4` | `07:C8A3` | Check capacity. |
| `07:C8A8` | `D6 C8` | `07` | `07:C8D6` | `07:C8A3` | Wait and clear. |
| `07:C8AA` | `FF C8` | `07` | `07:C8FF` | `07:C8A3` | Issue attempts. |
| `07:C8AC` | `63 C9` | `07` | `07:C963` | `07:C8A3` | Finish the volley. |
| `07:C8AE` | `70 C9` | `07` | `07:C970` | `07:C8A3` | Prepare spread. |
| `07:C8B0` | `80 C9` | `07` | `07:C980` | `07:C8A3` | Spread continuation. |
| `07:C8B2` | `DD C9` | `07` | `07:C9DD` | `07:C8A3` | End alternate volley. |
| `07:C8D3` | `90 C6 08` | encoded | `08:C690` | `07:C8D2` | Select sequence $0F. |
| `07:C8F1` | `42 CB 08` | encoded | `08:CB42` | `07:C8F0` | Draw once, retaining two bits as the formation. |
| `07:C8FB` | `73 C6 08` | encoded | `08:C673` | `07:C8FA` | Advance the sequence. |
| `07:C91F` | `94 CA` | `07` | `07:CA94` | `07:C91E` | Request a separate type 1 effect at offsets -4,-16. $07:CAC6 restores X8 even after failure. |
| `07:C922` | `E5 DA 00` | encoded | `00:DAE5` | `07:C921` | Find a free $40-byte type 3 slot from $0D18 to below $10D8. Both returns are M8/X16. |
| `07:C957` | `90 C6 08` | encoded | `08:C690` | `07:C956` | Select the end sequence. |
| `07:C95F` | `73 C6 08` | encoded | `08:C673` | `07:C95E` | Advance once. |
| `07:C96C` | `73 C6 08` | encoded | `08:C673` | `07:C96B` | Advance before returning. |
| `80:FA49` | `C5 FA` | `80` | `80:FAC5` | `80:D1BE` | Projectile ID nine. |
| `80:FAC6` | `D0 E5 07` | encoded | `07:E5D0` | `80:FAC5` | Enter the projectile variant dispatcher. |
| `07:E5DC` | `92 E7` | `07` | `07:E792` | `07:E5D2` | Shield variant six. |
| `07:E79E` | `A4 E7` | `07` | `07:E7A4` | `07:E798` | Initialize. |
| `07:E7A0` | `EA E7` | `07` | `07:E7EA` | `07:E798` | Follow and check hits. |
| `07:E7A2` | `2A E8` | `07` | `07:E82A` | `07:E798` | Retire, also reached by branch. |
| `07:E7E7` | `90 C6 08` | encoded | `08:C690` | `07:E7E6` | Select sequence $14 with M8/X16. Fall through to follow. |
| `07:E801` | `52 D7 08` | encoded | `08:D752` | `07:E800` | Check player or vehicle. |
| `07:E805` | `9A D7 08` | encoded | `08:D79A` | `07:E804` | Check weapon response. |
| `07:E81C` | `13 D8 00` | encoded | `00:D813` | `07:E81B` | Apply the actor camera margin. |
| `07:E822` | `73 C6 08` | encoded | `08:C673` | `07:E821` | Advance on admission. |
| `07:E826` | `59 D8 00` | encoded | `00:D859` | `07:E825` | Apply the display window. |
| `07:E834` | `67 DB 00` | encoded | `00:DB67` | `07:E833` | Clear words +$00, +$02, +$0E and +$2C via $00:DB67. |
| `80:CED0` | `7C D1` | `80` | `80:D17C` | `80:CECF` | Restricted projectile pass. |
| `80:CED5` | `5A D1` | `80` | `80:D15A` | `80:CED4` | Scan the $1318 slots before type 3 on this path. |
| `80:CEEA` | `E3 D1` | `80` | `80:D1E3` | `80:CEE9` | Restricted type 3 pass. |
| `80:CEEF` | `C1 D1` | `80` | `80:D1C1` | `80:CEEE` | Scan fifteen actor slots in ascending address order. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D211

Type 3 dispatch with actor direct page.

```asm
; Source    M   X   Instruction       Interpretation
80:D211   8   8   REP #$20          ; Copy the integer coordinates to the prior-position words on ordinary visits. $80:D1C7 selected M8/X8.
80:D213  16   8   LDA $05
80:D215  16   8   STA $22
80:D217  16   8   LDA $08
80:D219  16   8   STA $24
80:D21B  16   8   SEP #$20          ; The alternate pass joins here.
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E           ; Clear bit 7 of the contact flags.
80:D221   8   8   LDA $0A           ; Double the byte ID for the bank-local word table.
80:D223   8   8   ASL A
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; Offset $4A selects the $25 bridge.
```

### 80:FD17

Summon bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FD17   8   8   JSL $04A9CE       ; Enter with M8/X8. The bridge RTS and handler RTL are independent of returned widths.
80:FD1B   8   8   RTS
```

### 04:A9CE

Summon lifetime selector.

```asm
; Source    M   X   Instruction       Interpretation
04:A9CE   8   8   LDX $01           ; Phase is an even byte offset with no local bounds check.
04:A9D0   8   8   JSR ($A9D4,X)     ; Use a short call in bank $04. The following RTL rejoins the bridge.
04:A9D3   8   8   RTL
```

### 04:A9DA

Reserve a projectile companion.

```asm
; Source    M   X   Instruction       Interpretation
04:A9DA   8   8   REP #$10
04:A9DC   8  16   JSL $00DB1C       ; Search the eight slots at $1318 through $14D8, stride $40. The result is M8/X16 with Z set for success.
04:A9E0   8  16   BNE $04:AA02      ; Failure skips the count and backlink.
04:A9E2   8  16   INC $0000,X       ; Activate the free projectile.
04:A9E5   8  16   LDA #$09
04:A9E7   8  16   STA $000A,X       ; Write projectile ID $09.
04:A9EA   8  16   LDA #$06
04:A9EC   8  16   STA $000B,X       ; Choose subtype $06.
04:A9EF   8  16   LDA $7FCD90
04:A9F3   8  16   INC A
04:A9F4   8  16   STA $7FCD90       ; Increment the shared count once after a successful reservation.
04:A9F8   8  16   REP #$20
04:A9FA  16  16   TDC
04:A9FB  16  16   STA $0037,X       ; Publish this actor direct page as the word at projectile +$37.
04:A9FE  16  16   SEP #$20
04:AA00   8  16   BRA $04:AA07      ; Keep indexes wide on the setup path.
```

### 04:AA02

Projectile pool exhaustion.

```asm
; Source    M   X   Instruction       Interpretation
04:AA02   8  16   JSL $00DB5C       ; Clear actor words +$00, +$02 and +$0E. Return with X16, bypassing all motion.
04:AA06   8  16   RTS
```

### 04:AA07

Initialize the summon from the boss.

```asm
; Source    M   X   Instruction       Interpretation
04:AA07   8  16   LDX $33           ; Read a word address from +$33, without validating owner identity.
04:AA09   8  16   LDA #$02
04:AA0B   8  16   STA $01           ; Set phase $02 and clear both subordinate selectors.
04:AA0D   8  16   STZ $02
04:AA0F   8  16   STZ $03
04:AA11   8  16   LDA $0018,X       ; Copy owner +$18.
04:AA14   8  16   STA $18
04:AA16   8  16   LDA $0011,X
04:AA19   8  16   AND #$F1          ; Retain owner +$11 outside mask $0E and force $0C.
04:AA1B   8  16   ORA #$0C
04:AA1D   8  16   STA $11
04:AA1F   8  16   AND #$0E
04:AA21   8  16   STA $35           ; Save $0C for restoration.
04:AA23   8  16   LDA #$03
04:AA25   8  16   STA $27           ; Three HP.
04:AA27   8  16   LDA #$02
04:AA29   8  16   STA $26           ; Two contact damage.
04:AA2B   8  16   LDA #$08
04:AA2D   8  16   STA $12
04:AA2F   8  16   REP #$20
04:AA31  16  16   STZ $1A           ; Clear horizontal velocity.
04:AA33  16  16   LDA #$0180
04:AA36  16  16   STA $1C           ; Start upward at 384 units per tick.
04:AA38  16  16   LDA $0005,X       ; Copy integer owner X and Y. No fraction reset appears in this setup.
04:AA3B  16  16   STA $05
04:AA3D  16  16   LDA $0008,X
04:AA40  16  16   STA $08
04:AA42  16  16   LDA #$C9F0
04:AA45  16  16   STA $20           ; Use $06:C9F0 for collision.
04:AA47  16  16   SEP #$30          ; Restore M8/X8.
04:AA49   8   8   INC $30           ; Increment the protection gate, without first clearing it.
04:AA4B   8   8   LDA #$08
04:AA4D   8   8   STA $28           ; Set response row $08.
04:AA4F   8   8   LDA #$33
04:AA51   8   8   STA $16
04:AA53   8   8   LDA #$13
04:AA55   8   8   JSL $08C690       ; Request group $33 sequence $13. The service restores M8/X8 and this pass falls directly into movement.
```

### 04:AA59

Live update, protection, contact and camera checks.

```asm
; Source    M   X   Instruction       Interpretation
04:AA59   8   8   LDA $35           ; Restore saved attribute bits.
04:AA5B   8   8   TSB $11
04:AA5D   8   8   LDX $02
04:AA5F   8   8   JSR ($AA91,X)     ; Use +$02 directly as a byte offset.
04:AA62   8   8   LDA $30           ; Check protection only after the movement returns.
04:AA64   8   8   BNE $04:AA6A
04:AA66   8   8   LDA #$06
04:AA68   8   8   STA $02           ; Zero forces motion $06 for the next visit without resetting +$03.
04:AA6A   8   8   JSL $08D752       ; Scan player or vehicle overlap.
04:AA6E   8   8   JSL $08D79A       ; Weapon scan establishes X16 internally and returns M8/X8. Nonzero +$30 or zero +$0E suppresses the scan.
04:AA72   8   8   BEQ $04:AA82      ; A zero result skips the HP branch.
04:AA74   8   8   LDA #$0E
04:AA76   8   8   TRB $11           ; Clear the restored bits on a nonzero response.
04:AA78   8   8   LDA $27
04:AA7A   8   8   AND #$7F          ; Ignore HP bit 7.
04:AA7C   8   8   BNE $04:AA82
04:AA7E   8   8   LDA #$04
04:AA80   8   8   STA $01           ; Zero HP selects phase $04 for a later visit.
04:AA82   8   8   JSL $00D813       ; Check integer camera bounds even on the phase change.
04:AA86   8   8   BCC $04:AA8C
04:AA88   8   8   JSL $00DB5C       ; Remove immediately on rejection, potentially preempting phase $04.
04:AA8C   8   8   JSL $00D859       ; Both paths run the display-window check, even after slot clearing.
04:AA90   8   8   RTS
```

### 04:AA99

Rise and compute the surface velocity once.

```asm
; Source    M   X   Instruction       Interpretation
04:AA99   8   8   JSL $00D9AF       ; Add X velocity and subtract Y velocity with sign propagation. PHP and PLP preserve caller widths.
04:AA9D   8   8   STZ $29           ; Clear +$29 and +$2A.
04:AA9F   8   8   STZ $2A
04:AAA1   8   8   REP #$20
04:AAA3  16   8   LDA $1F40         ; Compare water Y against the updated integer Y.
04:AAA6  16   8   CMP $08
04:AAA8  16   8   SEP #$20
04:AAAA   8   8   BMI $04:AADA      ; Continue rising if bit 15 of the subtraction is set. Equality takes the transition.
04:AAAC   8   8   STZ $1C           ; Clear both Y velocity bytes without snapping to the surface yet.
04:AAAE   8   8   STZ $1D
04:AAB0   8   8   LDA $36           ; Multiply the pattern by eight.
04:AAB2   8   8   ASL A
04:AAB3   8   8   ASL A
04:AAB4   8   8   ASL A
04:AAB5   8   8   STA $0000
04:AAB8   8   8   LDA $37           ; Add twice the attempt index using byte arithmetic.
04:AABA   8   8   ASL A
04:AABB   8   8   CLC
04:AABC   8   8   ADC $0000
04:AABF   8   8   TAX
04:AAC0   8   8   REP #$20
04:AAC2  16   8   LDA $C9FA,X       ; Read one of four words per pattern at $06:C9FA.
04:AAC5  16   8   SEC
04:AAC6  16   8   SBC $05           ; Subtract actor X and add current camera X.
04:AAC8  16   8   CLC
04:AAC9  16   8   ADC $1E5D
04:AACC  16   8   ASL A             ; Multiply the pixel difference by four for 64 steps in 8.8 units.
04:AACD  16   8   ASL A
04:AACE  16   8   STA $1A
04:AAD0  16   8   SEP #$20
04:AAD2   8   8   LDA #$40
04:AAD4   8   8   STA $38           ; Set the count to $40.
04:AAD6   8   8   LDA #$02
04:AAD8   8   8   STA $02           ; Choose motion $02 unless the common release check overrides it.
04:AADA   8   8   JSL $08C673       ; Advance the sequence once.
04:AADE   8   8   RTS
```

### 04:AADF

Surface crossing.

```asm
; Source    M   X   Instruction       Interpretation
04:AADF   8   8   JSL $00D9AF       ; Integrate first, including the final step.
04:AAE3   8   8   REP #$20
04:AAE5  16   8   LDA $1F40
04:AAE8  16   8   STA $08           ; Only overwrite integer Y, preserving fraction +$07.
04:AAEA  16   8   SEP #$20
04:AAEC   8   8   DEC $38           ; Decrement after movement. Normally 64 visits reach zero.
04:AAEE   8   8   BNE $04:AAF8
04:AAF0   8   8   LDA #$04
04:AAF2   8   8   STA $02           ; Enter motion $04 and stop X.
04:AAF4   8   8   STZ $1A
04:AAF6   8   8   STZ $1B
04:AAF8   8   8   JSL $08C673       ; Advance once.
04:AAFC   8   8   RTS
```

### 04:AAFD

Surface hold.

```asm
; Source    M   X   Instruction       Interpretation
04:AAFD   8   8   REP #$20
04:AAFF  16   8   LDA $1F40
04:AB02  16   8   STA $08           ; Track integer water Y without a countdown.
04:AB04  16   8   SEP #$20
04:AB06   8   8   JSL $08C673       ; Advance before the common protection check.
04:AB0A   8   8   RTS
```

### 04:AB0B

Released actor dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:AB0B   8   8   LDX $03
04:AB0D   8   8   JMP ($AB10,X)     ; Tail dispatch shares the return pushed at $04:AA5F.
```

### 04:AB14

Aim once at the player.

```asm
; Source    M   X   Instruction       Interpretation
04:AB14   8   8   LDA #$02
04:AB16   8   8   STA $03           ; Latch +$03=$02 before aiming.
04:AB18   8   8   REP #$20
04:AB1A  16   8   LDA #$0400
04:AB1D  16   8   STA $7F86         ; Request vector length $0400.
04:AB20  16   8   LDA $09DD
04:AB23  16   8   SEC
04:AB24  16   8   SBC $05           ; Horizontal input is player X minus actor X.
04:AB26  16   8   STA $7F80
04:AB29  16   8   LDA $08
04:AB2B  16   8   SEC
04:AB2C  16   8   SBC $09E0         ; Vertical input is actor Y minus player Y.
04:AB2F  16   8   STA $7F83
04:AB32  16   8   SEP #$20
04:AB34   8   8   LDA #$02
04:AB36   8   8   LDY #$0D
04:AB38   8   8   JSL $7E2683       ; Call WRAM with A=$02 and Y=$0D. REP immediately reasserts M16. Byte indexes on the outgoing path follow the service ABI assumed by the caller.
04:AB3C   8   8   REP #$20
04:AB3E  16   8   LDA $7F89         ; Read X then Y from the output registers.
04:AB41  16   8   STA $1A
04:AB43  16   8   LDA $7F8C
04:AB46  16   8   STA $1C
04:AB48  16   8   LDA $1A
04:AB4A  16   8   ORA $1C           ; Only a zero result pair enters the fallback.
04:AB4C  16   8   BNE $04:AB53
04:AB4E  16   8   LDA #$FC00        ; Set Y to $FC00 for four pixels downward per tick.
04:AB51  16   8   STA $1C
04:AB53  16   8   SEP #$20          ; Switch to byte A and fall through to motion.
```

### 04:AB55

Continue the released trajectory.

```asm
; Source    M   X   Instruction       Interpretation
04:AB55   8   8   JSL $00D9AF       ; Integrate on the first aimed visit as well as later visits.
04:AB59   8   8   JSL $08C673       ; Advance once and return to protection and contact checks.
04:AB5D   8   8   RTS
```

### 04:AB5E

Delayed removal.

```asm
; Source    M   X   Instruction       Interpretation
04:AB5E   8   8   JSL $08E0F0       ; Request the effect at integer coordinates. $08:E0F0 stages $0508 and uses the type 1 allocator. Its PLP restores the caller status.
04:AB62   8   8   JSL $00DB5C       ; Clear the slot even if the effect allocation failed. This actor never decrements the shield count.
04:AB66   8   8   RTS
```

### 80:FCF4

Owner bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FCF4   8   8   JSL $07C09D       ; Enter the placed boss controller.
80:FCF8   8   8   RTS
```

### 07:C09D

Owner role selector.

```asm
; Source    M   X   Instruction       Interpretation
07:C09D   8   8   LDA $0B
07:C09F   8   8   AND #$7F          ; Both checked placements give zero after masking bit seven.
07:C0A1   8   8   TAX
07:C0A2   8   8   JMP ($C0A5,X)
```

### 07:C0A9

Owner phase selector.

```asm
; Source    M   X   Instruction       Interpretation
07:C0A9   8   8   LDX $01
07:C0AB   8   8   JMP ($C0AE,X)     ; Offset two leads into combat.
```

### 07:C12D

Initialize encounter state.

```asm
; Source    M   X   Instruction       Interpretation
07:C12D   8   8   LDA #$00
07:C12F   8   8   STA $7FCD90       ; Clear the linked shield count.
07:C133   8   8   STA $7FCD91       ; Clear the group release request.
07:C137   8   8   STA $7FCD92
07:C13B   8   8   STA $7FCD93
```

### 07:C29F

Owner combat dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:C29F   8   8   JSL $08E2E5       ; Check remaining player HP.
07:C2A3   8   8   LDX $02
07:C2A5   8   8   JSR ($C373,X)     ; Owner action $16 routes to special selection.
```

### 07:C350

Defeat signal.

```asm
; Source    M   X   Instruction       Interpretation
07:C350   8   8   LDA #$FF
07:C352   8   8   STA $7FCD91       ; Set the group clear byte to $FF.
```

### 07:C76A

Owner special selector.

```asm
; Source    M   X   Instruction       Interpretation
07:C76A   8   8   LDX $03
07:C76C   8   8   JMP ($C76F,X)     ; Use +$03 as a byte offset.
```

### 07:C779

Choose the special before checking the main barrier.

```asm
; Source    M   X   Instruction       Interpretation
07:C779   8   8   JSL $08CB42       ; Take a random low nibble.
07:C77D   8   8   AND #$0F
07:C77F   8   8   TAX
07:C780   8   8   LDA $C678,X
07:C783   8   8   STA $03           ; The table result $08 can activate summons.
07:C785   8   8   STZ $3B           ; Reset +$3B.
07:C787   8   8   LDA $7FCD92       ; If the main barrier status is zero, override the selection with action $18.
07:C78B   8   8   BNE $07:C793
07:C78D   8   8   LDA #$18
07:C78F   8   8   STA $02
07:C791   8   8   STZ $03
07:C793   8   8   RTS
```

### 07:C8A1

Summon sequence dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:C8A1   8   8   LDX $3B
07:C8A3   8   8   JMP ($C8A6,X)     ; Seven words indexed directly by +$3B.
```

### 07:C8B4

Capacity gate.

```asm
; Source    M   X   Instruction       Interpretation
07:C8B4   8   8   LDA $7FCD90
07:C8B8   8   8   CMP #$03
07:C8BA   8   8   BMI $07:C8C1      ; Branch on N after subtracting three. In normal range counts at least three redirect to shot $02.
07:C8BC   8   8   LDA #$02
07:C8BE   8   8   STA $03
07:C8C0   8   8   RTS
```

### 07:C8C1

Owner HP threshold.

```asm
; Source    M   X   Instruction       Interpretation
07:C8C1   8   8   LDA $27
07:C8C3   8   8   AND #$7F          ; Mask marker bit.
07:C8C5   8   8   CMP #$08
07:C8C7   8   8   BPL $07:C8CC
07:C8C9   8   8   BRL $07:C970      ; Below eight HP switch to the separate spread route.
```

### 07:C8CC

Clear older shields before choosing a formation.

```asm
; Source    M   X   Instruction       Interpretation
07:C8CC   8   8   LDA #$02
07:C8CE   8   8   STA $3B           ; Set subphase two.
07:C8D0   8   8   LDA #$0F
07:C8D2   8   8   JSL $08C690       ; Select sequence $0F.
07:C8D6   8   8   LDA $0F           ; Wait for the sign marker.
07:C8D8   8   8   BPL $07:C8FA
07:C8DA   8   8   LDA #$01
07:C8DC   8   8   STA $7FCD91       ; Set the release request to one.
07:C8E0   8   8   LDA $7FCD90
07:C8E4   8   8   BNE $07:C8FA      ; Wait for count zero.
07:C8E6   8   8   LDA #$00
07:C8E8   8   8   STA $7FCD91       ; Cancel the release request.
07:C8EC   8   8   LDA #$04
07:C8EE   8   8   STA $3B           ; Select subphase four.
07:C8F0   8   8   JSL $08CB42       ; Draw once, retaining two bits as the formation.
07:C8F4   8   8   AND #$03
07:C8F6   8   8   STA $3D
07:C8F8   8   8   STZ $34           ; Start at attempt zero.
07:C8FA   8   8   JSL $08C673       ; Advance the sequence.
07:C8FE   8   8   RTS
```

### 07:C8FF

Attempt one summon on each eligible frame.

```asm
; Source    M   X   Instruction       Interpretation
07:C8FF   8   8   LDA $09CC
07:C902   8   8   AND #$0F          ; Low four bits of $09CC must be zero.
07:C904   8   8   BNE $07:C95E      ; Other frames still advance the sequence.
07:C906   8   8   LDA #$02
07:C908   8   8   STA $0000
07:C90B   8   8   STA $0006
07:C90E   8   8   REP #$20
07:C910  16   8   LDA #$FFFC
07:C913  16   8   STA $0002
07:C916  16   8   LDA #$FFF0
07:C919  16   8   STA $0004
07:C91C  16   8   SEP #$20
07:C91E   8   8   JSR $CA94         ; Request a separate type 1 effect at offsets -4,-16. $07:CAC6 restores X8 even after failure.
07:C921   8   8   JSL $00DAE5       ; Find a free $40-byte type 3 slot from $0D18 to below $10D8. Both returns are M8/X16.
```

### 07:C925

Publish a type 3 actor on success.

```asm
; Source    M   X   Instruction       Interpretation
07:C925   8  16   BNE $07:C946      ; Failure still consumes the attempt.
07:C927   8  16   INC $0000,X       ; Activate the slot.
07:C92A   8  16   LDA #$25
07:C92C   8  16   STA $000A,X       ; Store ID $25, confirming the indirect origin.
07:C92F   8  16   LDA #$00
07:C931   8  16   STA $000B,X       ; Write subtype zero.
07:C934   8  16   LDA $3D
07:C936   8  16   STA $0036,X       ; Copy pattern to actor +$36.
07:C939   8  16   LDA $34
07:C93B   8  16   STA $0037,X       ; Copy ordinal to +$37.
07:C93E   8  16   REP #$20
07:C940  16  16   TDC
07:C941  16  16   STA $0033,X       ; Store the owner direct page at actor +$33.
07:C944  16  16   SEP #$20
07:C946   8  16   SEP #$10          ; Restore byte indexes on both paths.
```

### 07:C948

Count every eligible attempt.

```asm
; Source    M   X   Instruction       Interpretation
07:C948   8   8   INC $34           ; Advance even when no slot was available.
07:C94A   8   8   LDA $34
07:C94C   8   8   CMP #$03          ; Only ordinals 0, 1 and 2 are supplied.
07:C94E   8   8   BNE $07:C95E
07:C950   8   8   LDA #$3C
07:C952   8   8   STA $34           ; Replace the attempt count with $3C.
07:C954   8   8   LDA #$12
07:C956   8   8   JSL $08C690       ; Select the end sequence.
07:C95A   8   8   LDA #$06
07:C95C   8   8   STA $3B           ; Set subphase six.
07:C95E   8   8   JSL $08C673       ; Advance once.
07:C962   8   8   RTS
```

### 07:C963

Finish the ordinary volley.

```asm
; Source    M   X   Instruction       Interpretation
07:C963   8   8   DEC $34           ; Decrement the seeded byte once.
07:C965   8   8   BEQ $07:C967      ; The branch displacement is zero. Both outcomes clear the action immediately, so this path has no 60-tick wait.
07:C967   8   8   STZ $02
07:C969   8   8   STZ $03
07:C96B   8   8   JSL $08C673       ; Advance before returning.
07:C96F   8   8   RTS
```

### 80:D1BA

Separate projectile dispatch from $80:D166.

```asm
; Source    M   X   Instruction       Interpretation
80:D1BA   8   8   LDA $0A           ; Double the projectile ID.
80:D1BC   8   8   ASL A
80:D1BD   8   8   TAX
80:D1BE   8   8   JMP ($FA37,X)     ; Use the projectile directory at $FA37.
```

### 80:FAC5

Projectile bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FAC5   8   8   JSL $07E5D0       ; Enter the projectile variant dispatcher.
80:FAC9   8   8   RTS
```

### 07:E5D0

Projectile subtype selector.

```asm
; Source    M   X   Instruction       Interpretation
07:E5D0   8   8   LDX $0B
07:E5D2   8   8   JSR ($E5D6,X)     ; Index directly by the subtype supplied at $04:A9EC.
07:E5D5   8   8   RTL
```

### 07:E792

Temporary response row and shield phases.

```asm
; Source    M   X   Instruction       Interpretation
07:E792   8   8   LDA #$03
07:E794   8   8   STA $28           ; Use response row $03 during this call.
07:E796   8   8   LDX $01
07:E798   8   8   JSR ($E79E,X)     ; Phase byte directly selects one of three words.
07:E79B   8   8   STZ $28           ; Clear the response row on return.
07:E79D   8   8   RTS
```

### 07:E7A4

Initialize the companion shield.

```asm
; Source    M   X   Instruction       Interpretation
07:E7A4   8   8   REP #$10
07:E7A6   8  16   LDA #$02
07:E7A8   8  16   STA $01           ; Enter phase two.
07:E7AA   8  16   STZ $02
07:E7AC   8  16   LDX $37           ; Read the type 3 backlink as a word.
07:E7AE   8  16   INC $0030,X       ; Increment actor +$30 again. Release clears the full byte.
07:E7B1   8  16   LDA $0018,X       ; Copy actor +$18 and replace attribute bits $0E with $0A.
07:E7B4   8  16   STA $18
07:E7B6   8  16   LDA $0011,X
07:E7B9   8  16   AND #$F1
07:E7BB   8  16   ORA #$0A
07:E7BD   8  16   STA $11
07:E7BF   8  16   LDA #$03
07:E7C1   8  16   STA $27           ; Three HP and two contact damage.
07:E7C3   8  16   LDA #$02
07:E7C5   8  16   STA $26
07:E7C7   8  16   LDA #$06
07:E7C9   8  16   STA $12
07:E7CB   8  16   STZ $30           ; Clear the shield weapon gate.
07:E7CD   8  16   REP #$20
07:E7CF  16  16   LDA $0005,X       ; Copy integer coordinates.
07:E7D2  16  16   STA $05
07:E7D4  16  16   LDA $0008,X
07:E7D7  16  16   STA $08
07:E7D9  16  16   LDA #$DECA
07:E7DC  16  16   STA $20           ; Set descriptor $06:DECA.
07:E7DE  16  16   SEP #$20
07:E7E0   8  16   LDA #$33
07:E7E2   8  16   STA $16
07:E7E4   8  16   LDA #$14
07:E7E6   8  16   JSL $08C690       ; Select sequence $14 with M8/X16. Fall through to follow.
```

### 07:E7EA

Follow and resolve release.

```asm
; Source    M   X   Instruction       Interpretation
07:E7EA   8   8   REP #$30          ; Force M16/X16. The initializer arrives with X16 and later phase calls with X8.
07:E7EC  16  16   LDX $37
07:E7EE  16  16   LDA $0005,X       ; Copy integer X and Y without checking slot identity.
07:E7F1  16  16   STA $05
07:E7F3  16  16   LDA $0008,X
07:E7F6  16  16   STA $08
07:E7F8  16  16   SEP #$30          ; Restore byte widths.
07:E7FA   8   8   LDA $7FCD91
07:E7FE   8   8   BNE $07:E810      ; Any nonzero group clear skips both contact scans.
07:E800   8   8   JSL $08D752       ; Check player or vehicle.
07:E804   8   8   JSL $08D79A       ; Check weapon response.
07:E808   8   8   BEQ $07:E81B      ; Zero skips the HP test.
07:E80A   8   8   LDA $27
07:E80C   8   8   AND #$7F          ; Mask HP bit seven.
07:E80E   8   8   BNE $07:E81B
07:E810   8   8   REP #$10
07:E812   8  16   LDX $37
07:E814   8  16   STZ $0030,X       ; Clear the linked actor protection gate on clear or lethal contact.
07:E817   8  16   SEP #$10
07:E819   8   8   BRA $07:E82A      ; Jump directly to the phase four code.
```

### 07:E81B

Check the shield camera boundary.

```asm
; Source    M   X   Instruction       Interpretation
07:E81B   8   8   JSL $00D813       ; Apply the actor camera margin.
07:E81F   8   8   BCS $07:E82A      ; The camera rejection bypasses the gate clear at $07:E814.
07:E821   8   8   JSL $08C673       ; Advance on admission.
07:E825   8   8   JSL $00D859       ; Apply the display window.
07:E829   8   8   RTS
```

### 07:E82A

Retire the shield reservation.

```asm
; Source    M   X   Instruction       Interpretation
07:E82A   8   8   LDA $7FCD90
07:E82E   8   8   DEC A             ; Decrement count with no zero guard.
07:E82F   8   8   STA $7FCD90
07:E833   8   8   JSL $00DB67       ; Clear words +$00, +$02, +$0E and +$2C via $00:DB67.
07:E837   8   8   RTS
```

### 80:CECA

Projectile scheduling gate.

```asm
; Source    M   X   Instruction       Interpretation
80:CECA   8   8   LDA $1F26
80:CECD   8   8   BEQ $80:CED4      ; Zero selects the ordinary projectile pass.
80:CECF   8   8   JSR $D17C         ; Restricted projectile pass.
80:CED2   8   8   BRA $80:CED7
```

### 80:CED4

Ordinary projectile pass.

```asm
; Source    M   X   Instruction       Interpretation
80:CED4   8   8   JSR $D15A         ; Scan the $1318 slots before type 3 on this path.
```

### 80:CEE4

Type 3 scheduling gate.

```asm
; Source    M   X   Instruction       Interpretation
80:CEE4   8   8   LDA $1F27
80:CEE7   8   8   BEQ $80:CEEE      ; Zero selects the normal actor pass.
80:CEE9   8   8   JSR $D1E3         ; Restricted type 3 pass.
80:CEEC   8   8   BRA $80:CEF1
```

### 80:CEEE

Ordinary type 3 pass.

```asm
; Source    M   X   Instruction       Interpretation
80:CEEE   8   8   JSR $D1C1         ; Scan fifteen actor slots in ascending address order.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/parity/native-code/x2/x2-proximity.md`
- `docs/bosses/review/bubble-crab/Projectiles.md`
- `docs/bosses/encounters/X2-BubbleCrab.md`
- `docs/parity/native-code/x2/x2-bubble-crab.md`
- `XSharp.Bosses.X2/BubbleCrab.cs`
- `XSharp.Bosses.X2/BubbleCrabShot.cs`
- `XSharp.Bosses.X2/Controllers/BubbleCrabControl.cs`
- `XSharp.Bosses.X2/Controllers/BubbleCrabProjectile.cs`
- `XSharp.Bosses.X2/Controllers/BubbleCrabContact.cs`
- `XSharp.Tests/X2BubbleCrabProjectileTests.cs`
- `XSharp/Engine/BaseEngine.cs`

## Open questions

- Instruction boundaries refine Projectiles.md and the AdvanceCrab comment. The owner allocator call begins at $07:C921. $07:C923 lies inside its operand. The post-motion protection test begins at $04:AA62. $04:AA61 is the last operand byte of the indirect call. The two exclusive-end test digests in X2BubbleCrabProjectileTests were independently matched against this image. No C# tests were executed.
- BubbleCrabControl.Summon follows the count, HP, frame and attempt gates. BubbleCrabShot uses the same pool dimensions, counts active shields and kills the summon on failed shield allocation. BubbleCrabProjectile matches the 16 destination words, rise speed, surface timing and retained Y fraction. BubbleCrabContact maps the descriptor bounds and response rows correctly. Only twelve destinations are exercised by the reviewed boss branch.
- Order differs for already active entities on the ordinary scheduler path. $00:CED4 processes shields before $00:CEEE processes the summons. BubbleCrabShot.ControllerPriority returns 1 for the crab and 2 for the shield, and BaseEngine orders ascending. A shield clear can therefore reach the ROM protection test in the same iteration and the managed test in a later one. This is a static scheduling difference. Timings for new slots, freezes and interruptions need a live trace.
- The managed shield calls Release on camera rejection or missing crab. The ROM camera branch $07:E81F skips $07:E814, and the shield follows its backlink without an identity check. The ROM actor also checks contacts before camera retirement, whereas OnThink can return after Advance culls it. Consequences near camera edges remain unmeasured.
- The managed constructor clears fractional position bits, while the ROM copies only integer words. Reused RAM contents and initialization latency could affect a trajectory. Cx4 rounding is unverified. The managed code normalizes using a double while the ROM invokes the WRAM service and tests its returned pair. No standalone claim of encounter reachability or live parity follows from these placements.

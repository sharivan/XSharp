# X1 — Launch Octopus stage, dynamically created sinking platform $28

X1 USA 1.0, header $00, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. The placement inventory has no direct type 3 $28 event. At $8586D5 stage $01 event index 38 is type zero, ID $0C, parameter zero, flags four, X=4912 and Y=464. The level package agrees. This controller reaches $82EBC1, requests type 3 $28 once and retains its address. The child begins at (5472,392), carries the player above, checks for squeeze damage underneath and requests linked effects, a periodic Sky Claw and six independently tracked $4B actors. A negative hit result starts descent with four indexed terrain changes, two rebounds and two final map writes. The last phase can still publish the actor address. Sinking platform describes behavior. The catalog supplied no proper name for the controller.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 $28 slot, $0E68 plus $40 times index | +$01 | 1 | Phase offset. Zero sets up, two carries and tests damage, four descends, six only publishes. | `82:D519`, `82:D528`, `82:D5E4`, `82:D77E` |
| Type 3 $28 slot, $0E68 plus $40 times index | +$02 | 1 | Even descent substate, reset on negative hit. | `82:D5E6`, `82:D62E`, `82:D64B`, `82:D6C7`, `82:D70D`, `82:D731` |
| Type 3 $28 slot, $0E68 plus $40 times index | +$05 | 2 | Integer X. The type 3 wrapper retains previous X at +$22. | `80:D54A`, `82:D549`, `82:D740`, `82:D997` |
| Type 3 $28 slot, $0E68 plus $40 times index | +$08 | 2 | Integer Y. Previous Y is at +$24. | `80:D54E`, `82:D54E`, `82:D748`, `82:D99F` |
| Type 3 $28 slot, $0E68 plus $40 times index | +$0A | 1 | Local ID written by the type zero producer. | `82:EBE9`, `80:D556` |
| Type 3 $28 slot, $0E68 plus $40 times index | +$0B | 1 | Parameter zero from the observed producer. Both four-byte table strides and the pair of map selectors use this byte. | `82:EBEC`, `82:D53E`, `82:D753`, `82:D75D`, `82:D773` |
| Type 3 $28 slot, $0E68 plus $40 times index | +$0F | 1 | 65-update motion timer. Expiry writes the other starting speed before the current step. | `82:D571`, `82:D789`, `82:D78F`, `82:D7A0`, `82:D7A6` |
| Type 3 $28 slot, $0E68 plus $40 times index | +$10 | 1 | Publication latch controlled by the parent. | `82:D52A`, `82:ED6C`, `82:ED76`, `82:D7B7` |
| Type 3 $28 slot, $0E68 plus $40 times index | +$12 | 4 | Two initial words $0B6D and $0020. No meaning assigned to individual bits. | `82:D553`, `82:D558` |
| Type 3 $28 slot, $0E68 plus $40 times index | +$16 | 1 | Motion half. Zero subtracts a Y step, nonzero adds it. | `82:D573`, `82:D785`, `82:D791`, `82:D7A8` |
| Type 3 $28 slot, $0E68 plus $40 times index | +$17 | 1 | Pending restoration after a positive hit. | `82:D53A`, `82:D5CA`, `82:D5CE`, `82:D5EB` |
| Type 3 $28 slot, $0E68 plus $40 times index | +$1A | 4 | Signed 8.8 velocity words. Positive VY moves the actor upward. | `82:D55A`, `82:D55F`, `82:D661`, `82:D675`, `82:D6CF`, `82:D71B` |
| Type 3 $28 slot, $0E68 plus $40 times index | +$1E | 2 | Unsigned Y then X step bytes. Y changes from one to eight to $20. | `82:D569`, `82:D56D`, `82:D651`, `82:D6D3` |
| Type 3 $28 slot, $0E68 plus $40 times index | +$20 | 2 | Collision record in DBR $86. The separate side check saves and restores this pointer. | `82:D58D`, `82:D5D8`, `82:D87E`, `82:D89E`, `82:D973`, `82:D977` |
| Type 3 $28 slot, $0E68 plus $40 times index | +$27 | 1 | Health 64. Linked effects examine the high bit and remaining bits separately. | `82:D52E`, `82:D5E8`, `82:F7A0` |
| Type 3 $28 slot, $0E68 plus $40 times index | +$28 | 1 | Incoming damage response selector eight. | `82:D536`, `82:D5DA` |
| Type 3 $28 slot, $0E68 plus $40 times index | +$2B | 1 | Terrain flags. Mask $04 tests the floor. | `82:D6B9`, `82:D6BB`, `82:D705`, `82:D729` |
| Type 3 $28 slot, $0E68 plus $40 times index | +$2C | 1 | Bit zero transfers the integer body delta to the player. A negative byte skips squeeze damage. | `82:D580`, `82:D5C2`, `82:D5FA`, `82:D636`, `82:D82E`, `82:D847` |
| Type 3 $28 slot, $0E68 plus $40 times index | +$30 | 1 | Out-of-camera damage gate tested in the shared hit service. | `82:D576`, `82:D57E`, `82:D5DA` |
| Type 3 $28 slot, $0E68 plus $40 times index | +$33 | 1 | Terrain index starts at $14. Four floor contacts increment toward $18, then a contact triggers the rebound. | `82:D65B`, `82:D6AC`, `82:D6BF`, `82:D6EA` |
| Type 3 $28 slot, $0E68 plus $40 times index | +$34 | 1 | Unseeded here. After the first expiry, attempt $49 every 120 active updates even on allocation failure. | `82:D97A`, `82:D980`, `82:D982` |
| Type 3 $28 slot, $0E68 plus $40 times index | +$35 | 1 | One-shot counter, 60 decrements in substate two trigger map selector six. | `82:D667`, `82:D697`, `82:D69B`, `82:D6A1` |
| Type zero $0C parent | +$1A | 2 | Pointer to the allocated platform. Null on failure. | `82:EBD2`, `82:EBEF`, `82:ED66`, `82:ED74` |
| Effect $26 slot | +$0C | 2 | Back-pointer to the type 3 body for position and health tracking. | `82:D8FC`, `82:F78B`, `82:F7A0` |
| Low WRAM | $1F3F | 6 | Roster bytes $1F3F through $1F44. Zero is available and $4B is occupied. | `82:D9B0`, `82:D9C3`, `87:C8DF` |
| Low WRAM | $1F2E | 2 | Body direct page published alongside $1EAA and $1EAC while +$10 is set. | `82:D7C0`, `82:D7C6`, `82:D7CA` |
| Data bank $86 | $CD7A | 4 | Offset (0,32), extents (108,20). The scratch-only $CD96 uses (0,32) with extents (116,20). | `82:D58A`, `82:D58D`, `82:D87B` |
| Data bank $86 | $CD8E | 4 | Hit region at offset (8,3) with extents (24,8). Other solid regions $CD92 and $CD9A have (56,3,48,8) and (-32,56,48,16). | `82:D596`, `82:D5A2`, `82:D5AE`, `82:D5D5` |
| Data bank $86 | $CDAE | 8 | Parameter zero reads four words from $CDAE through $CDB5. The same stride at $CDB6 supplies the second final origin. | `82:D546`, `82:D54B`, `82:D550`, `82:D555`, `82:D765`, `82:D76B` |
| Data bank $86 | $CDBA | 32 | Sixteen signed horizontal offsets read backward in two-byte steps. | `82:D909`, `82:D935`, `82:D94A` |
| Data bank $86 | $CDDA | 24 | Six fixed X,Y word pairs, four bytes per $4B roster position. | `82:D9D2`, `82:D9D3`, `82:D9D9` |
| Map writer selectors in bank $84 | $B8A3 | 1 | With stage index one the base byte from $84B8A3 is $25. Doubled selectors one, two, six and $14 through $17 index little-endian words at $84B8C9, $84B8CB, $84B8D3 and $84B8EF through $84B8F5. The writer adds absolute scratch origins and stores map words via $8480C2. | `82:D6A1`, `82:D6E6`, `82:D757`, `82:D778` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F943` | `8F FA` | `80` | `80:FA8F` | `80:D55A` | Type 3 table plus $50. |
| `80:FA90` | `19 D5 82` | encoded | `82:D519` | `80:FA8F` | Long entry of type 3 $28. |
| `82:D51E` | `26 D5` | `82` | `82:D526` | `82:D51B` | Offset 0 selects setup. |
| `82:D520` | `76 D5` | `82` | `82:D576` | `82:D51B` | Offset 2 selects active update. |
| `82:D522` | `F8 D5` | `82` | `82:D5F8` | `82:D51B` | Offset 4 selects descent sequence. |
| `82:D524` | `81 D7` | `82` | `82:D781` | `82:D51B` | Offset 6 selects publication only. |
| `82:D63F` | `49 D6` | `82` | `82:D649` | `82:D630` | Offset 0 selects descent setup. |
| `82:D641` | `6C D6` | `82` | `82:D66C` | `82:D630` | Offset 2 selects terrain crossings. |
| `82:D643` | `FE D6` | `82` | `82:D6FE` | `82:D630` | Offset 4 selects first rebound. |
| `82:D645` | `22 D7` | `82` | `82:D722` | `82:D630` | Offset 6 selects second rebound. |
| `82:D647` | `38 D7` | `82` | `82:D738` | `82:D630` | Offset 8 selects finalization. |
| `82:D564` | `E2 D8` | `82` | `82:D8E2` | `82:D563` | Link two effects. |
| `82:D583` | `7A D9` | `82` | `82:D97A` | `82:D582` | Periodic child request. |
| `82:D586` | `AB D9` | `82` | `82:D9AB` | `82:D585` | Six-position roster. |
| `82:D590` | `D0 D7 82` | encoded | `82:D7D0` | `82:D58F` | Contact resolver. |
| `82:D594` | `75 D8` | `82` | `82:D875` | `82:D593` | Separate region test. |
| `82:D5BD` | `85 D7` | `82` | `82:D785` | `82:D5BC` | Vertical motion cycle. |
| `82:D5C0` | `B7 D7` | `82` | `82:D7B7` | `82:D5BF` | Conditional publication. |
| `82:D5C7` | `0E C7 82` | encoded | `82:C70E` | `82:D5C6` | Transfer body motion. |
| `82:D5DB` | `43 9B 84` | encoded | `84:9B43` | `82:D5DA` | Signed damage result. |
| `82:D6A2` | `00 80 84` | encoded | `84:8000` | `82:D6A1` | Map writer with zero origin. |
| `82:D6A6` | `A2 D8` | `82` | `82:D8A2` | `82:D6A5` | Periodic effect. |
| `82:D6B3` | `71 D9` | `82` | `82:D971` | `82:D6B2` | Terrain record switch. |
| `82:D6E7` | `00 80 84` | encoded | `84:8000` | `82:D6E6` | Map writer for indexed terrain changes. |
| `82:D6FB` | `07 D9` | `82` | `82:D907` | `82:D6FA` | Impact burst. |
| `82:D758` | `11 80 84` | encoded | `84:8011` | `82:D757` | Map writer with supplied origin. |
| `82:D779` | `11 80 84` | encoded | `84:8011` | `82:D778` | Second map operation. |
| `82:D7E0` | `0E 9C 84` | encoded | `84:9C0E` | `82:D7DF` | Player overlap. |
| `82:D858` | `2A 9F 84` | encoded | `84:9F2A` | `82:D857` | Player damage. |
| `82:D8E8` | `D3 82 82` | encoded | `82:82D3` | `82:D8E7` | Effect allocator. |
| `82:D983` | `21 83 82` | encoded | `82:8321` | `82:D982` | Type 3 allocator for $49. |
| `82:D9B6` | `21 83 82` | encoded | `82:8321` | `82:D9B5` | Type 3 allocator for $4B. |
| `80:F34E` | `98 F3` | `80` | `80:F398` | `80:D358` | Type zero producer veneer. |
| `80:F399` | `C1 EB 82` | encoded | `82:EBC1` | `80:F398` | Stage $01 event 38. |
| `82:EBC6` | `CC EB` | `82` | `82:EBCC` | `82:EBC3` | Offset 0 selects parent setup. |
| `82:EBC8` | `F4 EB` | `82` | `82:EBF4` | `82:EBC3` | Offset 2 selects parent update. |
| `82:EBCA` | `1B ED` | `82` | `82:ED1B` | `82:EBC3` | Offset 4 selects parent retirement. |
| `82:EBDF` | `21 83 82` | encoded | `82:8321` | `82:EBDE` | Stage producer request for a type 3 slot. |
| `80:F41B` | `09 F5` | `80` | `80:F509` | `80:D36F` | Effect selector $26. |
| `80:F50A` | `5E F7 82` | encoded | `82:F75E` | `80:F509` | Linked effect callback. |
| `82:F763` | `69 F7` | `82` | `82:F769` | `82:F760` | Offset 0 selects effect setup. |
| `82:F765` | `81 F7` | `82` | `82:F781` | `82:F760` | Offset 2 selects parent tracking. |
| `82:F767` | `BD F7` | `82` | `82:F7BD` | `82:F760` | Offset 4 selects retirement. |
| `80:F989` | `3E FB` | `80` | `80:FB3E` | `80:D55A` | Type 3 $4B, indexed by $96. |
| `80:FB3F` | `5E C7 87` | encoded | `87:C75E` | `80:FB3E` | Roster child long callback. |
| `87:C763` | `69 C7` | `87` | `87:C769` | `87:C760` | Offset 0 selects roster child setup. |
| `87:C765` | `8B C7` | `87` | `87:C78B` | `87:C760` | Offset 2 selects child update. |
| `87:C767` | `DD C8` | `87` | `87:C8DD` | `87:C760` | Offset 4 selects marker release. |
| `80:F985` | `34 FB` | `80` | `80:FB34` | `80:D55A` | Type 3 $49, indexed by $92. |
| `80:FB35` | `87 C3 87` | encoded | `87:C387` | `80:FB34` | Sky Claw callback. |
| `87:C38C` | `92 C3` | `87` | `87:C392` | `87:C389` | Offset 0 selects Sky Claw setup. |
| `87:C38E` | `C5 C3` | `87` | `87:C3C5` | `87:C389` | Offset 2 selects Sky Claw update. |
| `87:C390` | `D9 C5` | `87` | `87:C5D9` | `87:C389` | Offset 4 selects Sky Claw terminal phase. |
| `87:C393` | `D0 A1 84` | encoded | `84:A1D0` | `87:C392` | Count matching records excluding self. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D500

Scan fifteen type 3 records.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68        ; Start at $0E68.
80:D505  16   8   TCD               ; Set D to the slot.
80:D506  16   8   SEP #$30          ; Use M8 X8 for the callback.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Skip inactive slots.
80:D50C   8   8   JSR $D546         ; Call the slot wrapper.
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; Advance by $40 bytes.
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505      ; Stop at $1228 exclusive.
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D546

Save coordinates and dispatch the local ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Save integer X.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Save integer Y.
80:D550  16   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear bit seven of +$0E.
80:D556   8   8   LDA $0A           ; Load the actor ID.
80:D558   8   8   ASL A             ; Double $28 to $50.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Index the bank $80 word table at $F8F3.
```

### 80:FA8F

Call the bank $82 controller.

```asm
; Source    M   X   Instruction       Interpretation
80:FA8F   8   8   JSL $82D519       ; Pass D and byte registers to the child.
80:FA93   8   8   RTS               ; Return to the slot scan.
```

### 82:D519

Dispatch four phases by even byte offset.

```asm
; Source    M   X   Instruction       Interpretation
82:D519   8   8   LDX $01           ; Load +$01 with X8.
82:D51B   8   8   JMP ($D51E,X)     ; Use program bank $82 for all four words.
```

### 82:D526

Set the initial position and vertical cycle.

```asm
; Source    M   X   Instruction       Interpretation
82:D526   8   8   LDA #$02
82:D528   8   8   STA $01           ; Enter phase two.
82:D52A   8   8   STZ $10           ; Clear the publication latch.
82:D52C   8   8   LDA #$40
82:D52E   8   8   STA $27           ; Set 64 health.
82:D530   8   8   LDA #$01
82:D532   8   8   STA $0E           ; Mark +$0E nonzero.
82:D534   8   8   LDA #$08
82:D536   8   8   STA $28           ; Select damage response eight.
82:D538   8   8   STZ $11           ; Clear flags.
82:D53A   8   8   STZ $17           ; Clear pending hit restore.
82:D53C   8   8   REP #$20
82:D53E  16   8   LDA $0B
82:D540  16   8   AND #$00FF
82:D543  16   8   ASL A
82:D544  16   8   ASL A
82:D545  16   8   TAX               ; Use low byte of four times the parameter as the index.
82:D546  16   8   LDA $CDAE,X       ; Read four words starting at $86CDAE plus X.
82:D549  16   8   STA $05           ; Set X to $1560 for parameter zero.
82:D54B  16   8   LDA $CDB0,X
82:D54E  16   8   STA $08           ; Set Y to $0188.
82:D550  16   8   LDA $CDB2,X
82:D553  16   8   STA $12           ; Copy $0B6D.
82:D555  16   8   LDA $CDB4,X
82:D558  16   8   STA $14           ; Copy $0020.
82:D55A  16   8   STZ $1A           ; Clear VX.
82:D55C  16   8   LDA #$0040
82:D55F  16   8   STA $1C           ; Set VY to 64.
82:D561  16   8   SEP #$20
82:D563   8   8   JSR $D8E2         ; Attempt two linked effects.
82:D566   8   8   JSR $B7DB         ; Save a 32-byte range via $82B7DB.
82:D569   8   8   STZ $1F           ; No X acceleration.
82:D56B   8   8   LDA #$01
82:D56D   8   8   STA $1E           ; Y step one.
82:D56F   8   8   LDA #$41
82:D571   8   8   STA $0F           ; Start the countdown at 65.
82:D573   8   8   STZ $16           ; Select the first half.
82:D575   8   8   RTL
```

### 82:D576

Check camera range, spawns, four contact regions, motion and incoming hits in that order.

```asm
; Source    M   X   Instruction       Interpretation
82:D576   8   8   STZ $30           ; Clear the damage gate.
82:D578   8   8   JSL $82806E       ; Compare coordinates to camera with a margin of 64.
82:D57C   8   8   BCC $82:D580      ; Carry clear stays in range.
82:D57E   8   8   INC $30           ; Block incoming damage when outside.
82:D580   8   8   STZ $2C           ; Reset the player carry flag.
82:D582   8   8   JSR $D97A         ; Age the $49 spawn counter.
82:D585   8   8   JSR $D9AB         ; Try empty $4B positions.
82:D588   8   8   REP #$10
82:D58A   8  16   LDX #$CD7A
82:D58D   8  16   STX $20           ; Select $CD7A.
82:D58F   8  16   JSL $82D7D0       ; Resolve player contact with M8 X16 and saved status.
82:D593   8  16   JSR $D875         ; Test $CD96 separately and restore the pointer.
82:D596   8  16   LDX #$CD8E
82:D599   8  16   STX $20           ; Select $CD8E.
82:D59B   8  16   JSL $82D7D0       ; Resolve contact.
82:D59F   8  16   JSR $D875         ; Repeat the separate test.
82:D5A2   8  16   LDX #$CD9A
82:D5A5   8  16   STX $20           ; Select $CD9A.
82:D5A7   8  16   JSL $82D7D0       ; Resolve contact.
82:D5AB   8  16   JSR $D875         ; Repeat the separate test.
82:D5AE   8  16   LDX #$CD92
82:D5B1   8  16   STX $20           ; Select $CD92.
82:D5B3   8  16   JSL $82D7D0       ; Resolve contact.
82:D5B7   8  16   JSR $D875         ; Repeat the separate test.
82:D5BA   8  16   SEP #$10
82:D5BC   8   8   JSR $D785         ; Advance the vertical cycle.
82:D5BF   8   8   JSR $D7B7         ; Publish if enabled.
82:D5C2   8   8   LDA $2C
82:D5C4   8   8   BEQ $82:D5CA      ; No carry skips displacement transfer.
82:D5C6   8   8   JSL $82C70E       ; Add current minus saved integer coordinates to player X and Y.
82:D5CA   8   8   LDA $17
82:D5CC   8   8   BEQ $82:D5D3      ; Skip restore if no prior hit.
82:D5CE   8   8   STZ $17           ; Consume the hit latch.
82:D5D0   8   8   JSR $B7C1         ; Restore the saved range.
82:D5D3   8   8   REP #$10
82:D5D5   8  16   LDX #$CD8E
82:D5D8   8  16   STX $20           ; Select $CD8E for incoming hits.
82:D5DA   8  16   JSL $849B43       ; The hit service accepts M8 X16 and restores M8 X8.
```

### 82:D5DE

Interpret the signed hit result.

```asm
; Source    M   X   Instruction       Interpretation
82:D5DE   8   8   BEQ $82:D5F0      ; Zero skips the hit reactions.
82:D5E0   8   8   BPL $82:D5EB      ; Positive selects the temporary response.
82:D5E2   8   8   LDA #$04
82:D5E4   8   8   STA $01           ; Negative starts phase four. The ordinary lethal path at $849E94 clears health and returns $FF through $849EE3.
82:D5E6   8   8   STZ $02           ; Reset the substate.
82:D5E8   8   8   STZ $27           ; Clear health before returning.
82:D5EA   8   8   RTL
```

### 82:D5EB

Apply a temporary hit response and restore the default record.

```asm
; Source    M   X   Instruction       Interpretation
82:D5EB   8   8   INC $17           ; Latch a restore for next update.
82:D5ED   8   8   JSR $B7A2         ; Temporarily replace words at $0320 from $0400 except offset two when player health is nonzero.
82:D5F0   8   8   REP #$10          ; Zero hit result joins here.
82:D5F2   8  16   LDX #$CD7A
82:D5F5   8  16   STX $20           ; Restore $CD7A.
82:D5F7   8  16   RTL               ; This RTL returns with M8 X16. The scan resets widths for the next slot.
```

### 82:D5F8

Keep checking solid contact during descent.

```asm
; Source    M   X   Instruction       Interpretation
82:D5F8   8   8   REP #$10
82:D5FA   8  16   STZ $2C           ; Clear carry.
82:D5FC   8  16   LDX #$CD7A
82:D5FF   8  16   STX $20           ; Select $CD7A.
82:D601   8  16   JSL $82D7D0       ; Resolve contact.
82:D605   8  16   JSR $D875         ; Check $CD96.
82:D608   8  16   LDX #$CD92
82:D60B   8  16   STX $20           ; Select $CD92.
82:D60D   8  16   JSL $82D7D0       ; Resolve contact.
82:D611   8  16   JSR $D875         ; Check $CD96.
82:D614   8  16   LDX #$CD8E
82:D617   8  16   STX $20           ; Select $CD8E.
82:D619   8  16   JSL $82D7D0       ; Resolve contact.
82:D61D   8  16   JSR $D875         ; Check $CD96.
82:D620   8  16   LDX #$CD9A
82:D623   8  16   STX $20           ; Select $CD9A.
82:D625   8  16   JSL $82D7D0       ; Resolve contact.
82:D629   8  16   JSR $D875         ; Check $CD96.
82:D62C   8  16   SEP #$10
82:D62E   8   8   LDX $02
82:D630   8   8   JSR ($D63F,X)     ; Dispatch +$02 as an even offset with X8.
82:D633   8   8   JSR $D7B7         ; Publish if enabled.
82:D636   8   8   LDA $2C
82:D638   8   8   BEQ $82:D63E      ; Skip transfer without carry.
82:D63A   8   8   JSL $82C70E       ; Move the player by the integer delta.
82:D63E   8   8   RTL
```

### 82:D649

Begin descent from rest.

```asm
; Source    M   X   Instruction       Interpretation
82:D649   8   8   LDA #$02
82:D64B   8   8   STA $02           ; Select substate two.
82:D64D   8   8   STZ $1F           ; No X acceleration.
82:D64F   8   8   LDA #$08
82:D651   8   8   STA $1E           ; Increase downward speed by eight subpixels per update.
82:D653   8   8   LDA #$21
82:D655   8   8   JSL $8088A2       ; Send control $21 to the sound driver.
82:D659   8   8   LDA #$14
82:D65B   8   8   STA $33           ; Start the terrain counter at $14.
82:D65D   8   8   REP #$20
82:D65F  16   8   STZ $1A           ; Clear VX.
82:D661  16   8   STZ $1C           ; Clear VY.
82:D663  16   8   SEP #$20
82:D665   8   8   LDA #$3C
82:D667   8   8   STA $35           ; Start a separate 60-update countdown.
82:D669   8   8   STZ $2F           ; Clear +$2F.
82:D66B   8   8   RTS
```

### 82:D66C

Descend and distinguish the first four floor contacts from the next one.

```asm
; Source    M   X   Instruction       Interpretation
82:D66C   8   8   REP #$20
82:D66E  16   8   LDA #$FC00
82:D671  16   8   CMP $1C
82:D673  16   8   BMI $82:D677      ; Speeds above -$0400 skip the clamp.
82:D675  16   8   STA $1C           ; Set the pre-step lower bound to -$0400.
82:D677  16   8   LDA #$FFA0
82:D67A  16   8   STA $0000         ; Supply -96 in absolute scratch $0000.
82:D67D  16   8   STZ $0002         ; Supply zero in $0002.
82:D680  16   8   LDA #$007F
82:D683  16   8   STA $0004         ; Supply 127 in $0004.
82:D686  16   8   LDA #$003F
82:D689  16   8   STA $0006         ; Supply 63 in $0006.
82:D68C  16   8   SEP #$20
82:D68E   8   8   LDA #$07
82:D690   8   8   STA $0008         ; Supply mask seven.
82:D693   8   8   JSL $84A4C6       ; When $0B9C AND seven is zero the helper adds masked variable offsets to (X-96,Y) and requests an effect.
82:D697   8   8   LDA $35
82:D699   8   8   BEQ $82:D6A5      ; Leave an expired +$35 alone.
82:D69B   8   8   DEC $35           ; Count down only in this substate.
82:D69D   8   8   BNE $82:D6A5      ; Call the timed service only on the one-to-zero transition.
82:D69F   8   8   LDA #$06
82:D6A1   8   8   JSL $848000       ; Call the map writer with index six and cleared coordinate offsets.
82:D6A5   8   8   JSR $D8A2         ; Attempt a periodic effect.
82:D6A8   8   8   JSL $828174       ; Apply the step before integrating. VY can reach -$0408.
82:D6AC   8   8   LDA $33
82:D6AE   8   8   CMP #$18
82:D6B0   8   8   BNE $82:D6B5      ; Use the previous region until +$33 reaches $18.
82:D6B2   8   8   JSR $D971         ; Select $CDA4.
82:D6B5   8   8   JSL $8491BE       ; Resolve terrain.
82:D6B9   8   8   LDA $2B
82:D6BB   8   8   BIT #$04
82:D6BD   8   8   BEQ $82:D6FD      ; No floor bit returns immediately.
82:D6BF   8   8   LDA $33
82:D6C1   8   8   CMP #$18
82:D6C3   8   8   BNE $82:D6E6      ; Before $18 use the indexed impact path.
82:D6C5   8   8   LDA #$04
82:D6C7   8   8   STA $02           ; At $18 select substate four.
82:D6C9   8   8   LDA #$00
82:D6CB   8   8   STA $1C           ; Clear VY low.
82:D6CD   8   8   LDA #$03
82:D6CF   8   8   STA $1D           ; Set VY high to three for a $0300 rebound.
82:D6D1   8   8   LDA #$20
82:D6D3   8   8   STA $1E           ; Increase the step to $20.
82:D6D5   8   8   LDX #$05
82:D6D7   8   8   LDY #$02
82:D6D9   8   8   LDA #$78
82:D6DB   8   8   JSL $84A33C       ; Pass A=$78, X=5 and Y=2 to the impact service.
82:D6DF   8   8   LDA #$25
82:D6E1   8   8   JSL $8088A2       ; Send control $25.
82:D6E5   8   8   RTS
```

### 82:D6E6

Consume a terrain index and emit a burst.

```asm
; Source    M   X   Instruction       Interpretation
82:D6E6   8   8   JSL $848000       ; Pass +$33 to the map writer before incrementing it.
82:D6EA   8   8   INC $33           ; Advance $14 through $17 toward $18.
82:D6EC   8   8   LDA #$25
82:D6EE   8   8   JSL $8088A2       ; Send control $25.
82:D6F2   8   8   STZ $1C           ; Clear VY low.
82:D6F4   8   8   STZ $1D           ; Clear VY high.
82:D6F6   8   8   JSL $84A333       ; The short impact entry supplies X=3 and Y=1.
82:D6FA   8   8   JMP $D907         ; Tail-call the burst helper.
```

### 82:D6FD

Return until floor contact.

```asm
; Source    M   X   Instruction       Interpretation
82:D6FD   8   8   RTS               ; No further work this update.
```

### 82:D6FE

Test the first rebound against terrain before moving.

```asm
; Source    M   X   Instruction       Interpretation
82:D6FE   8   8   JSR $D971         ; Reinstall $CDA4.
82:D701   8   8   JSL $8491BE       ; Resolve terrain.
82:D705   8   8   LDA $2B
82:D707   8   8   BIT #$04
82:D709   8   8   BEQ $82:D71D      ; No floor contact keeps this substate.
82:D70B   8   8   LDA #$06
82:D70D   8   8   STA $02           ; On contact enter substate six.
82:D70F   8   8   LDA #$25
82:D711   8   8   JSL $8088A2       ; Send control $25.
82:D715   8   8   LDA #$00
82:D717   8   8   STA $1C           ; Clear VY low.
82:D719   8   8   LDA #$02
82:D71B   8   8   STA $1D           ; Set VY high to two.
82:D71D   8   8   JSL $828174       ; Integrate even on transition with step $20.
82:D721   8   8   RTS
```

### 82:D722

Test the second rebound.

```asm
; Source    M   X   Instruction       Interpretation
82:D722   8   8   JSR $D971         ; Select $CDA4.
82:D725   8   8   JSL $8491BE       ; Resolve terrain.
82:D729   8   8   LDA $2B
82:D72B   8   8   BIT #$04
82:D72D   8   8   BEQ $82:D733      ; No floor bit keeps this substate.
82:D72F   8   8   LDA #$08
82:D731   8   8   STA $02           ; Schedule finalization on contact.
82:D733   8   8   JSL $828174       ; Integrate once on both paths.
82:D737   8   8   RTS
```

### 82:D738

Pass successive selectors and coordinate pairs to the map service.

```asm
; Source    M   X   Instruction       Interpretation
82:D738   8   8   LDA #$25
82:D73A   8   8   JSL $8088A2       ; Send control $25.
82:D73E   8   8   REP #$21
82:D740  16   8   LDA $05
82:D742  16   8   ADC #$FF98
82:D745  16   8   STA $002C         ; Absolute $002C gets X minus 104, separate from the direct-page carry flag.
82:D748  16   8   LDA $08
82:D74A  16   8   CLC
82:D74B  16   8   ADC #$0008
82:D74E  16   8   STA $002E         ; Absolute $002E gets Y plus eight.
82:D751  16   8   SEP #$20
82:D753   8   8   LDA $0B
82:D755   8   8   ASL A
82:D756   8   8   INC A
82:D757   8   8   JSL $848011       ; Use twice the parameter plus one with this origin.
82:D75B   8   8   REP #$21
82:D75D  16   8   LDA $0B
82:D75F  16   8   AND #$00FF
82:D762  16   8   ASL A
82:D763  16   8   ASL A
82:D764  16   8   TAX               ; Index by four times the parameter, truncated in X8.
82:D765  16   8   LDA $CDB6,X
82:D768  16   8   STA $002C         ; Supply $0B00 from $86CDB6 for parameter zero.
82:D76B  16   8   LDA $CDB8,X
82:D76E  16   8   STA $002E         ; Supply $0010 from $86CDB8.
82:D771  16   8   SEP #$20
82:D773   8   8   LDA $0B
82:D775   8   8   ASL A
82:D776   8   8   INC A
82:D777   8   8   INC A
82:D778   8   8   JSL $848011       ; Use twice the parameter plus two.
82:D77C   8   8   LDA #$06
82:D77E   8   8   STA $01           ; Enter phase six without releasing the slot.
82:D780   8   8   RTS
```

### 82:D781

Run only conditional publication.

```asm
; Source    M   X   Instruction       Interpretation
82:D781   8   8   JSR $D7B7         ; The helper returns without writes if +$10 is clear.
82:D784   8   8   RTL
```

### 82:D785

First half of the active vertical cycle.

```asm
; Source    M   X   Instruction       Interpretation
82:D785   8   8   LDX $16
82:D787   8   8   BNE $82:D7A0      ; Nonzero switches to the opposite step.
82:D789   8   8   DEC $0F           ; Decrement before adjusting velocity.
82:D78B   8   8   BNE $82:D79B      ; Keep current VY while nonzero.
82:D78D   8   8   LDA #$41
82:D78F   8   8   STA $0F           ; Reload 65.
82:D791   8   8   INC $16           ; Switch halves next update.
82:D793   8   8   LDA #$C0
82:D795   8   8   STA $1C           ; Write low byte $C0.
82:D797   8   8   LDA #$FF
82:D799   8   8   STA $1D           ; High $FF makes VY -64.
82:D79B   8   8   JSL $828174       ; Subtract one even on the reset call and subtract VY from Y.
82:D79F   8   8   RTS
```

### 82:D7A0

Second half of the vertical cycle.

```asm
; Source    M   X   Instruction       Interpretation
82:D7A0   8   8   DEC $0F           ; Decrement first.
82:D7A2   8   8   BNE $82:D7B2      ; Keep current VY until expiry.
82:D7A4   8   8   LDA #$41
82:D7A6   8   8   STA $0F           ; Reload 65.
82:D7A8   8   8   STZ $16           ; Select the first half.
82:D7AA   8   8   LDA #$40
82:D7AC   8   8   STA $1C           ; Write $40 low.
82:D7AE   8   8   LDA #$00
82:D7B0   8   8   STA $1D           ; Zero high gives +64.
82:D7B2   8   8   JSL $8281B2       ; Add one even on the reset call and subtract VY from Y.
82:D7B6   8   8   RTS
```

### 82:D7B7

Publish two words and the actor reference.

```asm
; Source    M   X   Instruction       Interpretation
82:D7B7   8   8   LDA $10
82:D7B9   8   8   BEQ $82:D7CF      ; Zero +$10 bypasses all writes.
82:D7BB   8   8   REP #$20
82:D7BD  16   8   LDA $1E8D
82:D7C0  16   8   STA $1EAA         ; Copy $1E8D to $1EAA.
82:D7C3  16   8   LDA $1E90
82:D7C6  16   8   STA $1EAC         ; Copy $1E90 to $1EAC.
82:D7C9  16   8   TDC
82:D7CA  16   8   STA $1F2E         ; Publish the direct page at $1F2E.
82:D7CD  16   8   SEP #$20
82:D7CF   8   8   RTS
```

### 82:D7D0

Test the player against the selected region.

```asm
; Source    M   X   Instruction       Interpretation
82:D7D0   8  16   PHP               ; These eight sites enter with M8 X16. Save P.
82:D7D1   8  16   SEP #$20
82:D7D3   8  16   REP #$10
82:D7D5   8  16   LDA $0BCF
82:D7D8   8  16   AND #$7F
82:D7DA   8  16   BEQ $82:D7E5      ; Skip zero low-seven player health.
82:D7DC   8  16   LDX #$0BA8
82:D7DF   8  16   JSL $849C0E       ; Test the player slot at $0BA8 using +$20.
82:D7E3   8  16   BCS $82:D7E7      ; Carry set resolves signed offsets and overlap in scratch.
82:D7E5   8  16   PLP               ; Restore status.
```

### 82:D7E6

Return after no contact.

```asm
; Source    M   X   Instruction       Interpretation
82:D7E6   8  16   RTL               ; These sites resume with M8 X16.
```

### 82:D7E7

Apply horizontal correction for vertical overlap of at least eight.

```asm
; Source    M   X   Instruction       Interpretation
82:D7E7   8  16   REP #$20
82:D7E9  16  16   LDA $0BAD
82:D7EC  16  16   SEC
82:D7ED  16  16   SBC $0BCA
82:D7F0  16  16   STA $0008         ; Save player X minus previous X in absolute $0008.
82:D7F3  16  16   LDA $0006
82:D7F6  16  16   CMP #$0008
82:D7F9  16  16   BCC $82:D823      ; Smaller vertical overlap uses the Y paths.
82:D7FB  16  16   LDX #$0002
82:D7FE  16  16   LDA $0004
82:D801  16  16   CMP #$0008
82:D804  16  16   BCC $82:D809      ; Cap horizontal overlap at seven.
82:D806  16  16   LDA #$0007
82:D809  16  16   DEC A             ; Reduce magnitude by one.
82:D80A  16  16   LDY $0000
82:D80D  16  16   BPL $82:D816      ; Nonnegative delta keeps mask two and positive correction.
82:D80F  16  16   LDX #$0001        ; Negative delta selects mask one and negates the correction.
82:D812  16  16   EOR #$FFFF
82:D815  16  16   INC A
82:D816  16  16   CLC
82:D817  16  16   ADC $0BAD
82:D81A  16  16   STA $0BAD         ; Update integer player X.
82:D81D  16  16   TXA
82:D81E  16  16   TSB $0BD4         ; OR the mask into $0BD4.
82:D821  16  16   BRA $82:D873      ; Restore status and return.
```

### 82:D823

Latch player carry for top contact.

```asm
; Source    M   X   Instruction       Interpretation
82:D823  16  16   LDX #$0008
82:D826  16  16   LDY $0002
82:D829  16  16   BPL $82:D845      ; Nonnegative vertical delta uses the underside path.
82:D82B  16  16   LDA #$0001
82:D82E  16  16   TSB $2C           ; Set bit zero at +$2C with word A.
82:D830  16  16   LDX #$0004        ; Select player mask four.
82:D833  16  16   LDA $0006
82:D836  16  16   CMP #$0004
82:D839  16  16   BCC $82:D83E      ; Cap vertical overlap at three.
82:D83B  16  16   LDA #$0003
82:D83E  16  16   DEC A             ; Reduce by one and negate.
82:D83F  16  16   EOR #$FFFF
82:D842  16  16   INC A
82:D843  16  16   BRA $82:D868      ; Apply signed correction.
```

### 82:D845

Check for squeeze damage underneath and correct player Y.

```asm
; Source    M   X   Instruction       Interpretation
82:D845  16  16   SEP #$20
82:D847   8  16   LDA $2C
82:D849   8  16   BMI $82:D85B      ; Negative +$2C skips damage.
82:D84B   8  16   LDA $0BD3
82:D84E   8  16   BIT #$04
82:D850   8  16   BEQ $82:D85B      ; No floor bit in player +$2B skips damage.
82:D852   8  16   LDA #$7F
82:D854   8  16   STA $0BCE         ; Supply $7F at player +$26.
82:D857   8  16   JSL $849F2A       ; Call the player damage helper with saved status. It checks $1F99 bit two for reduction.
82:D85B   8  16   REP #$20
82:D85D  16  16   LDA $0006
82:D860  16  16   CMP #$0004
82:D863  16  16   BCC $82:D868      ; Cap the nonnegative correction at three.
82:D865  16  16   LDA #$0003
82:D868  16  16   CLC
82:D869  16  16   ADC $0BB0
82:D86C  16  16   STA $0BB0         ; Update player Y.
82:D86F  16  16   TXA
82:D870  16  16   TSB $0BD4         ; Set mask eight underneath or four above.
82:D873  16  16   PLP               ; Restore saved status.
```

### 82:D874

Return after correction.

```asm
; Source    M   X   Instruction       Interpretation
82:D874   8  16   RTL               ; Resume at these sites with M8 X16.
```

### 82:D875

Test a second region while preserving the original pointer.

```asm
; Source    M   X   Instruction       Interpretation
82:D875   8  16   PHP               ; Save M8 X16 at these sites.
82:D876   8  16   REP #$10
82:D878   8  16   LDX $20           ; Read the pointer for stack backup.
82:D87A   8  16   PHX
82:D87B   8  16   LDX #$CD96
82:D87E   8  16   STX $20           ; Temporarily select $CD96.
82:D880   8  16   LDX #$0BA8
82:D883   8  16   JSL $849C0E       ; Test the player regardless of the previous region result.
82:D887   8  16   BCC $82:D89D      ; No overlap skips flag updates.
82:D889   8  16   LDA #$80
82:D88B   8  16   TSB $0BD4         ; Set player bit seven.
82:D88E   8  16   LDA #$40
82:D890   8  16   TSB $0BD4         ; Set bit six provisionally.
82:D893   8  16   LDY $0000
82:D896   8  16   BPL $82:D89D      ; Retain bit six for a nonnegative X delta.
82:D898   8  16   LDA #$40
82:D89A   8  16   TRB $0BD4         ; Negative delta clears bit six.
82:D89D   8  16   PLX
82:D89E   8  16   STX $20           ; Restore the old region pointer.
82:D8A0   8  16   PLP               ; Restore status.
```

### 82:D8A1

Return from the separate region test.

```asm
; Source    M   X   Instruction       Interpretation
82:D8A1   8  16   RTS               ; Resume with M8 X16.
```

### 82:D8A2

Gate a descent effect by the global counter.

```asm
; Source    M   X   Instruction       Interpretation
82:D8A2   8   8   LDA $0B9C
82:D8A5   8   8   AND #$03
82:D8A7   8   8   BNE $82:D8DF      ; Skip unless both low bits of $0B9C are clear.
82:D8A9   8   8   JSL $8282D3       ; Request an effect slot. Returns M8 X16.
```

### 82:D8AD

Emit an effect below the falling actor.

```asm
; Source    M   X   Instruction       Interpretation
82:D8AD   8  16   BNE $82:D8DF      ; Failure skips this attempt.
82:D8AF   8  16   INC $0000,X       ; Activate the effect.
82:D8B2   8  16   LDA #$0C
82:D8B4   8  16   STA $000A,X       ; Set effect ID $0C.
82:D8B7   8  16   LDA #$03
82:D8B9   8  16   STA $000B,X       ; Set parameter three.
82:D8BC   8  16   REP #$21
82:D8BE  16  16   JSL $849086       ; Get a variable value from the shared generator with P preserved.
82:D8C2  16  16   AND #$007F
82:D8C5  16  16   STA $0000         ; Keep its low seven bits.
82:D8C8  16  16   LDA $05
82:D8CA  16  16   ADC #$FFC0
82:D8CD  16  16   CLC
82:D8CE  16  16   ADC $0000
82:D8D1  16  16   STA $0005,X       ; Set X to current X minus 64 plus the masked value.
82:D8D4  16  16   LDA $08
82:D8D6  16  16   CLC
82:D8D7  16  16   ADC #$0040
82:D8DA  16  16   STA $0008,X       ; Set Y to current Y plus 64.
82:D8DD  16  16   SEP #$20
82:D8DF   8  16   SEP #$10          ; Force short indexes. A skipped attempt enters X8, an allocation attempt X16.
82:D8E1   8   8   RTS
```

### 82:D8E2

Request two effects pointing back to the body.

```asm
; Source    M   X   Instruction       Interpretation
82:D8E2   8   8   REP #$10
82:D8E4   8  16   LDY #$0001
82:D8E7   8  16   JSL $8282D3       ; Search the effect pool at $1928 with stride $20. Y starts at one.
82:D8EB   8  16   BNE $82:D904      ; Failure stops immediately and preserves any earlier effect.
82:D8ED   8  16   INC $0000,X       ; Activate the slot.
82:D8F0   8  16   LDA #$26
82:D8F2   8  16   STA $000A,X       ; Use effect $26.
82:D8F5   8  16   TYA
82:D8F6   8  16   STA $000B,X       ; Supply variant one then zero.
82:D8F9   8  16   REP #$21
82:D8FB  16  16   TDC
82:D8FC  16  16   STA $000C,X       ; Put the body address at effect +$0C.
82:D8FF  16  16   SEP #$20
82:D901   8  16   DEY
82:D902   8  16   BPL $82:D8E7      ; Repeat while Y remains nonnegative.
82:D904   8  16   SEP #$10
82:D906   8   8   RTS
```

### 82:D907

Emit at most sixteen effects in reverse word order.

```asm
; Source    M   X   Instruction       Interpretation
82:D907   8   8   REP #$10
82:D909   8  16   LDY #$001E
82:D90C   8  16   JSL $8282D3       ; Attempt one effect per even Y from $1E through zero.
82:D910   8  16   BNE $82:D96E      ; Failure preserves earlier effects and ends the burst.
82:D912   8  16   INC $0000,X       ; Activate the slot.
82:D915   8  16   LDA #$2B
82:D917   8  16   STA $000A,X       ; Use effect $2B.
82:D91A   8  16   JSL $849086       ; Get a variable byte.
82:D91E   8  16   AND #$0F
82:D920   8  16   STA $0000         ; Store X jitter from zero through fifteen.
82:D923   8  16   STZ $0001         ; Clear its high byte.
82:D926   8  16   AND #$03
82:D928   8  16   CLC
82:D929   8  16   ADC #$2A
82:D92B   8  16   STA $000B,X       ; Select variant $2A through $2D from the low two bits.
82:D92E   8  16   LDA #$30
82:D930   8  16   STA $0011,X       ; Use attribute $30.
82:D933   8  16   REP #$21
82:D935  16  16   LDA $CDBA,Y       ; Read a signed X offset from $86CDBA plus Y.
82:D938  16  16   ADC $05
82:D93A  16  16   CLC
82:D93B  16  16   ADC $0000
82:D93E  16  16   STA $0005,X       ; Add offset and jitter to X.
82:D941  16  16   LDA $08
82:D943  16  16   CLC
82:D944  16  16   ADC #$0040
82:D947  16  16   STA $0008,X       ; Use current Y plus 64.
82:D94A  16  16   LDA $CDBA,Y
82:D94D  16  16   ASL A
82:D94E  16  16   ASL A
82:D94F  16  16   ASL A
82:D950  16  16   STA $001A,X       ; Initial VX is the offset times eight.
82:D953  16  16   JSL $849086       ; Get another variable value.
82:D957  16  16   XBA
82:D958  16  16   AND #$0180
82:D95B  16  16   CLC
82:D95C  16  16   ADC #$0100
82:D95F  16  16   STA $001C,X       ; Choose VY from $0100, $0180, $0200 and $0280.
82:D962  16  16   LDA #$0030
82:D965  16  16   STA $001E,X       ; Set Y step $30 and X step zero with one word write.
82:D968  16  16   SEP #$20
82:D96A   8  16   DEY
82:D96B   8  16   DEY
82:D96C   8  16   BPL $82:D90C      ; Continue with the preceding word.
82:D96E   8  16   SEP #$10
82:D970   8   8   RTS
```

### 82:D971

Switch the late terrain record.

```asm
; Source    M   X   Instruction       Interpretation
82:D971   8   8   LDA #$A4
82:D973   8   8   STA $20           ; Set the low pointer byte to $A4.
82:D975   8   8   LDA #$CD
82:D977   8   8   STA $21           ; Set the high byte to $CD.
82:D979   8   8   RTS
```

### 82:D97A

Age an independent counter before allocating another type 3 slot.

```asm
; Source    M   X   Instruction       Interpretation
82:D97A   8   8   DEC $34           ; A zero start takes 256 decrements through wraparound. The initializer here does not seed +$34.
82:D97C   8   8   BNE $82:D9AA      ; Skip unless the decrement produced zero.
82:D97E   8   8   LDA #$78
82:D980   8   8   STA $34           ; Reload 120 before the allocation attempt, including on failure.
82:D982   8   8   JSL $828321       ; Request a slot. Returns M8 X16.
```

### 82:D986

Spawn type 3 $49 with parameter $81.

```asm
; Source    M   X   Instruction       Interpretation
82:D986   8  16   BNE $82:D9A8      ; Failure leaves the reload intact.
82:D988   8  16   INC $0000,X       ; Activate the slot.
82:D98B   8  16   LDA #$49
82:D98D   8  16   STA $000A,X       ; Set ID $49, Sky Claw in the X1 catalog.
82:D990   8  16   LDA #$81
82:D992   8  16   STA $000B,X       ; Supply $81.
82:D995   8  16   REP #$21
82:D997  16  16   LDA $05
82:D999  16  16   ADC #$0014
82:D99C  16  16   STA $0005,X       ; Set integer X to body X plus 20.
82:D99F  16  16   LDA $08
82:D9A1  16  16   CLC
82:D9A2  16  16   ADC #$0000
82:D9A5  16  16   STA $0008,X       ; Copy integer Y.
82:D9A8  16  16   SEP #$30          ; Force short registers. Success enters M16 X16 and failure M8 X16.
82:D9AA   8   8   RTS               ; Timer skip reaches this return with M8 X8.
```

### 82:D9AB

Fill six roster positions in descending order on active updates.

```asm
; Source    M   X   Instruction       Interpretation
82:D9AB   8   8   REP #$10
82:D9AD   8  16   LDY #$0005
82:D9B0   8  16   LDA $1F3F,Y       ; Start with Y five and index $1F3F through $1F44.
82:D9B3   8  16   BNE $82:D9E2      ; Nonzero skips this position.
82:D9B5   8  16   JSL $828321       ; Request another type 3 slot.
82:D9B9   8  16   BNE $82:D9E5      ; Failure leaves empty positions for later updates.
82:D9BB   8  16   INC $0000,X       ; Activate the record.
82:D9BE   8  16   LDA #$4B
82:D9C0   8  16   STA $000A,X       ; Set ID $4B.
82:D9C3   8  16   STA $1F3F,Y       ; Mark occupancy with $4B. The child clears its marker at $87C8DF.
82:D9C6   8  16   TYA
82:D9C7   8  16   STA $000B,X       ; Supply Y as parameter zero through five.
82:D9CA   8  16   PHY
82:D9CB   8  16   REP #$20
82:D9CD  16  16   AND #$00FF
82:D9D0  16  16   ASL A
82:D9D1  16  16   ASL A
82:D9D2  16  16   TAY
82:D9D3  16  16   LDA $CDDA,Y       ; Use four times the parameter as the table offset.
82:D9D6  16  16   STA $0005,X       ; Set absolute X independent of body X.
82:D9D9  16  16   LDA $CDDC,Y
82:D9DC  16  16   STA $0008,X       ; Use the following absolute Y word.
82:D9DF  16  16   SEP #$20
82:D9E1   8  16   PLY
82:D9E2   8  16   DEY
82:D9E3   8  16   BPL $82:D9B0      ; Continue through position zero.
82:D9E5   8  16   SEP #$10
82:D9E7   8   8   RTS
```

### 80:D354

Identify the separate type zero producer.

```asm
; Source    M   X   Instruction       Interpretation
80:D354   8   8   LDA $0A
80:D356   8   8   ASL A
80:D357   8   8   TAX
80:D358   8   8   JMP ($F336,X)     ; Doubled selector $0C chooses $80F34E.
```

### 80:F398

Bridge the stage producer.

```asm
; Source    M   X   Instruction       Interpretation
80:F398   8   8   JSL $82EBC1       ; Call the auxiliary controller in bank $82.
80:F39C   8   8   RTS
```

### 82:EBC1

Trace parent initialization to the type 3 pool.

```asm
; Source    M   X   Instruction       Interpretation
82:EBC1   8   8   LDX $01
82:EBC3   8   8   JMP ($EBC6,X)     ; Parent +$01 zero selects the first word at $82EBC6.
```

### 82:EBCC

Clear two links before the one-shot allocation.

```asm
; Source    M   X   Instruction       Interpretation
82:EBCC   8   8   LDA #$02
82:EBCE   8   8   STA $01           ; Select active phase before asking for a slot.
82:EBD0   8   8   REP #$20
82:EBD2  16   8   STZ $1A           ; Clear the future +$1A pointer.
82:EBD4  16   8   STZ $1C           ; Clear the adjacent pointer.
82:EBD6  16   8   SEP #$20
82:EBD8   8   8   LDA #$02
82:EBDA   8   8   STA $0F           ; Set parent +$0F to two.
82:EBDC   8   8   STA $10           ; Set parent +$10 to two.
82:EBDE   8   8   JSL $828321       ; Search $0E68 through $11E8 with stride $40. A free leading word returns Z set and M8 X16.
```

### 82:EBE2

Publish type 3 $28 and retain its address.

```asm
; Source    M   X   Instruction       Interpretation
82:EBE2   8  16   BNE $82:EBF1      ; On failure +$1A stays zero with the parent phase already advanced.
82:EBE4   8  16   INC $0000,X       ; Activate the new slot.
82:EBE7   8  16   LDA #$28
82:EBE9   8  16   STA $000A,X       ; Write selector $28 to child +$0A.
82:EBEC   8  16   STZ $000B,X       ; Pass parameter zero at +$0B.
82:EBEF   8  16   STX $1A           ; Retain the 16-bit slot address at parent +$1A.
82:EBF1   8  16   SEP #$10          ; Restore short indexes on both paths.
82:EBF3   8   8   RTL
```

### 82:ED64

Enable publication from the parent.

```asm
; Source    M   X   Instruction       Interpretation
82:ED64   8   8   REP #$10
82:ED66   8  16   LDX $1A           ; Follow the pointer stored at $82EBEF.
82:ED68   8  16   BEQ $82:ED6F      ; A null link skips this write.
82:ED6A   8  16   LDA #$01
82:ED6C   8  16   STA $0010,X       ; Set child +$10 to one. The parent tails at $82EC31 and $82EC84 reach this helper.
82:ED6F   8  16   SEP #$10
82:ED71   8   8   RTS
```

### 82:ED72

Disable publication from the parent.

```asm
; Source    M   X   Instruction       Interpretation
82:ED72   8   8   REP #$10
82:ED74   8  16   LDX $1A           ; Read the same child pointer.
82:ED76   8  16   STZ $0010,X       ; Clear child +$10 without a null check. A zero X would address absolute $0010.
82:ED79   8  16   SEP #$10
82:ED7B   8   8   RTS
```

### 80:D36B

Identify the linked effects by their own table.

```asm
; Source    M   X   Instruction       Interpretation
80:D36B   8   8   LDA $0A
80:D36D   8   8   ASL A
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Twice $26 is $4C. Read the word at $80F41B.
```

### 80:F509

Bridge the linked effect.

```asm
; Source    M   X   Instruction       Interpretation
80:F509   8   8   JSL $82F75E       ; Enter bank $82 with short registers.
80:F50D   8   8   RTS
```

### 82:F75E

Dispatch the linked effect.

```asm
; Source    M   X   Instruction       Interpretation
82:F75E   8   8   LDX $01
82:F760   8   8   JMP ($F763,X)     ; Index three words by +$01.
```

### 82:F769

Initialize one of two variants.

```asm
; Source    M   X   Instruction       Interpretation
82:F769   8   8   LDA #$02
82:F76B   8   8   STA $01           ; Select tracking.
82:F76D   8   8   LDA $7F823F
82:F771   8   8   STA $18           ; Copy a shared attribute.
82:F773   8   8   LDA #$04
82:F775   8   8   STA $12           ; Set +$12 to four.
82:F777   8   8   LDA #$3F
82:F779   8   8   STA $16           ; Set +$16 to $3F.
82:F77B   8   8   LDA $0B
82:F77D   8   8   JML $848F07       ; Tail-call the sequence helper using +$0B.
```

### 82:F781

Track the platform through +$0C.

```asm
; Source    M   X   Instruction       Interpretation
82:F781   8   8   LDA $7F833F
82:F785   8   8   ORA #$30
82:F787   8   8   STA $11           ; Combine global flags with $30.
82:F789   8   8   REP #$31
82:F78B  16  16   LDX $0C           ; Follow the pointer from $82D8FC.
82:F78D  16  16   LDA $0005,X
82:F790  16  16   ADC #$FFF5
82:F793  16  16   STA $05           ; Use parent X minus eleven.
82:F795  16  16   LDA $0008,X
82:F798  16  16   CLC
82:F799  16  16   ADC #$002F
82:F79C  16  16   STA $08           ; Use parent Y plus 47.
82:F79E  16  16   SEP #$20
82:F7A0   8  16   LDA $0027,X
82:F7A3   8  16   BMI $82:F7AF      ; The parent health high bit selects a separate flag change.
82:F7A5   8  16   AND #$7F
82:F7A7   8  16   BNE $82:F7B3      ; Nonzero remaining health keeps the effect active.
82:F7A9   8  16   LDA #$04
82:F7AB   8  16   STA $01           ; Zero selects retirement next update.
82:F7AD   8  16   BRA $82:F7B3      ; Finish this update before retiring.
```

### 82:F7AF

Complete tracking.

```asm
; Source    M   X   Instruction       Interpretation
82:F7AF   8  16   LDA #$0E
82:F7B1   8  16   TRB $11           ; Clear mask $0E on the high-bit path.
82:F7B3   8  16   SEP #$10
82:F7B5   8   8   JSL $8280B4       ; Update visibility after restoring short indexes.
82:F7B9   8   8   JML $848EEA       ; Advance the current sequence.
```

### 82:F7BD

Retire the effect.

```asm
; Source    M   X   Instruction       Interpretation
82:F7BD   8   8   JML $828398       ; Release through the common slot service.
```

### 80:FB3E

Check the type 3 $4B removal link.

```asm
; Source    M   X   Instruction       Interpretation
80:FB3E   8   8   JSL $87C75E       ; The roster child releases its own marker in bank $87.
80:FB42   8   8   RTS
```

### 87:C75E

Locate the roster retirement phase.

```asm
; Source    M   X   Instruction       Interpretation
87:C75E   8   8   LDX $01
87:C760   8   8   JMP ($C763,X)     ; Phase four selects the marker release.
```

### 87:C8DD

Release the roster position.

```asm
; Source    M   X   Instruction       Interpretation
87:C8DD   8   8   LDX $0B           ; Recover the position number from the parameter.
87:C8DF   8   8   STZ $1F3F,X       ; Clear the indexed byte, allowing a later replacement.
87:C8E2   8   8   JML $828398       ; Release the child slot.
```

### 80:FB34

Identify the periodic type 3 $49 child.

```asm
; Source    M   X   Instruction       Interpretation
80:FB34   8   8   JSL $87C387       ; Enter the Sky Claw controller.
80:FB38   8   8   RTS
```

### 87:C387

Locate the admission check.

```asm
; Source    M   X   Instruction       Interpretation
87:C387   8   8   LDX $01
87:C389   8   8   JMP ($C38C,X)     ; The first word selects a same-ID count test.
```

### 87:C392

Limit concurrent Sky Claws independently of free slots.

```asm
; Source    M   X   Instruction       Interpretation
87:C392   8   8   JSL $84A1D0       ; Count other occupied slots of the same ID, adding two to Y per match.
87:C396   8   8   CPY #$04
87:C398   8   8   BCC $87:C39E      ; Admit fewer than two other matches.
87:C39A   8   8   JML $87C6FE       ; Otherwise release the high-bit variant via $87C702.
```

### 87:C39E

Apply the launch variant passed by the platform.

```asm
; Source    M   X   Instruction       Interpretation
87:C39E   8   8   JSL $82827D       ; Standard initializer.
87:C3A2   8   8   LDA #$02
87:C3A4   8   8   STA $12           ; Set +$12 to two.
87:C3A6   8   8   LDA #$02
87:C3A8   8   8   STA $26           ; Set contact damage two.
87:C3AA   8   8   LDA #$02
87:C3AC   8   8   STA $27           ; Set health two.
87:C3AE   8   8   LDA #$03
87:C3B0   8   8   STA $28           ; Use response three.
87:C3B2   8   8   STZ $2F           ; Clear +$2F.
87:C3B4   8   8   LDA $05
87:C3B6   8   8   STA $37           ; Save original X low.
87:C3B8   8   8   LDA $06
87:C3BA   8   8   STA $38           ; Save original X high.
87:C3BC   8   8   LDA $0B
87:C3BE   8   8   BPL $87:C3C4      ; Clear high bit keeps the default action.
87:C3C0   8   8   LDA #$06
87:C3C2   8   8   STA $02           ; The platform supplies $81, selecting action six.
87:C3C4   8   8   RTL
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `EnemyExtractor/Data/catalog.json`
- `docs/enemies/common-enemy-inventory.json`
- `XSharp.LevelSandbox/Assets/Levels/X1/01.xlevel`
- `docs/bosses/X1.md`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp.Enemies.X1/Enemies/Functional/SkyClaw.cs`

## Open questions

- Static review only. No trace confirmed slot availability, first value of +$34 on a reused record, exact contact or elapsed video frames. The immediate ID-store search found $879EFF in the effect pool and $889EAE and $889ED9 in the projectile pool. Their $28 values use different dispatch tables. Computed producers remain possible.
- The legacy AddSkyClaw passes only Origin. The optional X1 module maps bit seven to EmergesFromBelow. The ROM supplies $81 and selects action six on admission. Full host parity and remaining $49 and $4B behavior are outside this review.
- Reset $80801B through $80801E selects DBR $86, mirrored at $06 for the ROM data offsets. Program-bank jump words use $80, $82 or $87 independently. The map writer selects DBR $84. No runtime bank trace was used.

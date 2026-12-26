# X3 — Godkarmachine projectile $1D, wall split, steering pair and attached cannon

Projectile $1D has no direct stage family. The staged introduction [10,127,3,69,0,5808,1920] in decimal reaches enemy $5D, whose attack helpers request three variants. The wave makes two independent child attempts after terrain contact and a sequence marker. The orbs start on opposite sides and each waits 30 updates before moving. The owner clears $7F:CD91 before requesting the pair and then waits for exactly three. Only the final flight path shown here reports each side. Variant four follows the owner by address and reads a globally published step.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Projectile $1D | +$00 | 1 | Status used by both sweeps. Variant zero also sets bit six. | `80:DC61`, `80:DC83`, `05:92CE`, `08:9A4E` |
| Projectile $1D | +$01 | 1 | Even phase offset. The split child starts at two, bypassing setup. | `08:9A28`, `08:9A3B`, `08:9AF3`, `08:9B02`, `08:9C8B` |
| Projectile $1D | +$03 | 1 | Independent step within each variant. Initialized to four on a split. | `08:9A3F`, `08:9B1C`, `08:9BB8`, `08:9C2C`, `08:9C90` |
| Projectile $1D | +$04 | 3 | Fractional X followed by an integer word. The producers write only the integer part. | `05:92ED`, `08:9C9F`, `02:D795` |
| Projectile $1D | +$07 | 3 | Fractional Y then an integer word. Variant four follows only the low integer byte. | `05:92F2`, `08:9C28`, `02:D7AB` |
| Projectile $1D | +$0A | 1 | Table-local ID selected by the owner and split producer. | `05:92D3`, `08:9C79`, `80:DCB9` |
| Projectile $1D | +$0B | 1 | Variant offset zero for the wave, two for a steering orb and four for the attached object. | `05:928C`, `05:92B6`, `05:92C6`, `08:9A41`, `08:9B09` |
| Projectile $1D | +$0E | 1 | Pre-movement visibility status. Final flight checks it after motion. | `02:D658`, `02:D65F`, `08:9C0E` |
| Projectile $1D | +$0F | 1 | Sequence status. Negative allows the wave split or the attached transition. | `08:9B46`, `08:9BAF`, `08:9C58`, `08:9C5F` |
| Projectile $1D | +$11 | 1 | Attributes inherited from the producer with bit seven distinguishing split directions. | `05:92E6`, `08:9B56`, `08:9B69`, `08:9C98` |
| Projectile $1D | +$1A | 2 | Horizontal speed, transferred to vertical speed when splitting. | `08:9ACC`, `08:9B4C`, `08:9B50`, `08:9CC5`, `08:9CDC` |
| Projectile $1D | +$1C | 2 | Vertical speed subtracted from Y, negated for the second attempted split. | `08:9B4E`, `08:9B63`, `08:9CCB`, `08:9CE1`, `02:D7A9` |
| Projectile $1D | +$20 | 2 | Terrain descriptor word, $EE18, $EE22 or $EE27. | `08:9A60`, `08:9AD3`, `08:9B81`, `04:C0FB` |
| Projectile $1D | +$26 | 1 | Contact value cleared by the terrain responses. | `08:9A52`, `08:9A72`, `08:9A92`, `08:9B39`, `08:9BA2` |
| Projectile $1D | +$27 | 1 | Companion value controlling admission to the common contact check. | `08:9A54`, `08:9A74`, `08:9A94`, `08:9B87`, `04:CB33` |
| Projectile $1D | +$28 | 1 | Mode initialized by the allocator then replaced by setup or copied from the source. | `02:D8FC`, `08:9A58`, `08:9A78`, `08:9A98`, `08:9C7E` |
| Projectile $1D | +$2B | 1 | Terrain flags tested with $03 horizontally and $0C vertically. | `04:C10C`, `08:9B33`, `08:9B9C` |
| Projectile $1D | +$30 | 1 | Decremented in phase six unless +$33 is negative. | `08:9AE9` |
| Projectile $1D | +$37 | 1 | Five-bit heading, initialized to 24 or eight. Initial word writes overlap the next byte. | `08:9AA5`, `08:9ABF`, `08:9C01`, `08:9CBA` |
| Projectile $1D | +$38 | 1 | Initial delay 30, then countdown from 60 through zero. | `08:9AD9`, `08:9BC3`, `08:9BC9`, `08:9BD8` |
| Projectile $1D | +$39 | 1 | Divider of two for the heading adjustment. | `08:9BCD`, `08:9BE1`, `08:9BE7` |
| Projectile $1D | +$3A | 1 | Steering side and completion mask, one for the first and two for the second. | `05:9291`, `05:92A4`, `08:9A9A`, `08:9C16` |
| Projectile $1D | +$3E | 2 | Producer slot address. Only the attached path dereferences it in these variants. | `05:92F6`, `08:9C23`, `08:9CB2` |
| WRAM | $1F54 | 1 | Exact value four forces the cleanup phase before normal service. | `08:9AFB` |
| WRAM | $1F56 | 1 | Attached commands eight and fourteen. | `08:9C37` |
| WRAM bank $7F | $CD91 | 1 | Orb completion byte reset before allocation. The owner waits for exactly three. | `05:91E8`, `08:9C12`, `08:9C18`, `05:91F4` |
| WRAM | $1F26 | 1 | Projectile sweep mode, checked after each slot. | `80:DC68`, `80:DC96` |
| Enemy $5D | +$03 | 1 | Attack step copied to the global read by the attached projectile. | `05:9020`, `05:8FE7`, `05:8FE9` |
| Enemy $5D | +$36 | 1 | Firing latch consumed even if no slot is free. | `05:9068`, `05:90B9`, `05:90C3` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `02:D66C` | `8F D6` | `02` | `02:D68F` | `02:D669` | Queue offset offset $00 selects the word in bank $02. |
| `02:D66E` | `A4 D6` | `02` | `02:D6A4` | `02:D669` | Queue offset offset $02 selects the word in bank $02. |
| `02:D670` | `B9 D6` | `02` | `02:D6B9` | `02:D669` | Queue offset offset $04 selects the word in bank $02. |
| `02:D672` | `CE D6` | `02` | `02:D6CE` | `02:D669` | Queue offset offset $06 selects the word in bank $02. |
| `02:D674` | `E3 D6` | `02` | `02:D6E3` | `02:D669` | Queue offset offset $08 selects the word in bank $02. |
| `02:D676` | `7A D6` | `02` | `02:D67A` | `02:D669` | Queue offset offset $0A selects the word in bank $02. |
| `05:8E19` | `47 8E` | `05` | `05:8E47` | `05:8E16` | Owner phase offset $00 selects the word in bank $05. |
| `05:8E1B` | `8E 8F` | `05` | `05:8F8E` | `05:8E16` | Owner phase offset $02 selects the word in bank $05. |
| `05:8E1D` | `09 92` | `05` | `05:9209` | `05:8E16` | Owner phase offset $04 selects the word in bank $05. |
| `05:8E1F` | `25 8E` | `05` | `05:8E25` | `05:8E16` | Owner phase offset $06 selects the word in bank $05. |
| `05:8E21` | `31 8E` | `05` | `05:8E31` | `05:8E16` | Owner phase offset $08 selects the word in bank $05. |
| `05:8E23` | `37 8E` | `05` | `05:8E37` | `05:8E16` | Owner phase offset $0A selects the word in bank $05. |
| `05:8FF4` | `FC 8F` | `05` | `05:8FFC` | `05:8F98` | Owner attack offset $00 selects the word in bank $05. |
| `05:8FF6` | `20 90` | `05` | `05:9020` | `05:8F98` | Owner attack offset $02 selects the word in bank $05. |
| `05:8FF8` | `55 91` | `05` | `05:9155` | `05:8F98` | Owner attack offset $04 selects the word in bank $05. |
| `05:8FFA` | `C8 91` | `05` | `05:91C8` | `05:8F98` | Owner attack offset $06 selects the word in bank $05. |
| `05:9025` | `35 90` | `05` | `05:9035` | `05:9022` | Owner wave step offset $00 selects the word in bank $05. |
| `05:9027` | `50 90` | `05` | `05:9050` | `05:9022` | Owner wave step offset $02 selects the word in bank $05. |
| `05:9029` | `5B 90` | `05` | `05:905B` | `05:9022` | Owner wave step offset $04 selects the word in bank $05. |
| `05:902B` | `90 90` | `05` | `05:9090` | `05:9022` | Owner wave step offset $06 selects the word in bank $05. |
| `05:902D` | `B9 90` | `05` | `05:90B9` | `05:9022` | Owner wave step offset $08 selects the word in bank $05. |
| `05:902F` | `DE 90` | `05` | `05:90DE` | `05:9022` | Owner wave step offset $0A selects the word in bank $05. |
| `05:9031` | `26 91` | `05` | `05:9126` | `05:9022` | Owner wave step offset $0C selects the word in bank $05. |
| `05:9033` | `44 91` | `05` | `05:9144` | `05:9022` | Owner wave step offset $0E selects the word in bank $05. |
| `05:9047` | `A9 92` | `05` | `05:92A9` | `05:9046` | Create the attached projectile. |
| `05:90C6` | `BB 92` | `05` | `05:92BB` | `05:90C5` | Create the horizontal projectile. |
| `05:91CD` | `D3 91` | `05` | `05:91D3` | `05:91CA` | Owner pair step offset $00 selects the word in bank $05. |
| `05:91CF` | `E2 91` | `05` | `05:91E2` | `05:91CA` | Owner pair step offset $02 selects the word in bank $05. |
| `05:91D1` | `F4 91` | `05` | `05:91F4` | `05:91CA` | Owner pair step offset $04 selects the word in bank $05. |
| `05:91ED` | `7F 92` | `05` | `05:927F` | `05:91EC` | Orb pair producer. |
| `05:9282` | `DE D8 02` | encoded | `02:D8DE` | `05:9281` | First paired slot request. |
| `05:9288` | `CC 92` | `05` | `05:92CC` | `05:9287` | Populate first steering record. |
| `05:9295` | `DE D8 02` | encoded | `02:D8DE` | `05:9294` | Second paired slot request. |
| `05:929B` | `CC 92` | `05` | `05:92CC` | `05:929A` | Populate second steering record. |
| `05:92AC` | `DE D8 02` | encoded | `02:D8DE` | `05:92AB` | Attached slot request. |
| `05:92B2` | `CC 92` | `05` | `05:92CC` | `05:92B1` | Populate attached record. |
| `05:92BE` | `DE D8 02` | encoded | `02:D8DE` | `05:92BD` | Horizontal slot request. |
| `05:92C4` | `CC 92` | `05` | `05:92CC` | `05:92C3` | Populate horizontal record. |
| `07:8AA8` | `AE 8A` | `07` | `07:8AAE` | `07:8AA5` | Introduction phase offset $00 selects the word in bank $07. |
| `07:8AAA` | `98 8B` | `07` | `07:8B98` | `07:8AA5` | Introduction phase offset $02 selects the word in bank $07. |
| `07:8AAC` | `A2 8D` | `07` | `07:8DA2` | `07:8AA5` | Introduction phase offset $04 selects the word in bank $07. |
| `07:8C9E` | `A7 D8 02` | encoded | `02:D8A7` | `07:8C9D` | Ordinary enemy allocation. |
| `08:9A2D` | `39 9A` | `08` | `08:9A39` | `08:9A2A` | Projectile phase offset $00 selects the word in bank $08. |
| `08:9A2F` | `FB 9A` | `08` | `08:9AFB` | `08:9A2A` | Projectile phase offset $02 selects the word in bank $08. |
| `08:9A31` | `68 9C` | `08` | `08:9C68` | `08:9A2A` | Projectile phase offset $04 selects the word in bank $08. |
| `08:9A33` | `E5 9A` | `08` | `08:9AE5` | `08:9A2A` | Projectile phase offset $06 selects the word in bank $08. |
| `08:9A35` | `F1 9A` | `08` | `08:9AF1` | `08:9A2A` | Projectile phase offset $08 selects the word in bank $08. |
| `08:9A37` | `F7 9A` | `08` | `08:9AF7` | `08:9A2A` | Projectile phase offset $0A selects the word in bank $08. |
| `08:9A46` | `4C 9A` | `08` | `08:9A4C` | `08:9A43` | Initial variant offset $00 selects the word in bank $08. |
| `08:9A48` | `90 9A` | `08` | `08:9A90` | `08:9A43` | Initial variant offset $02 selects the word in bank $08. |
| `08:9A4A` | `72 9A` | `08` | `08:9A72` | `08:9A43` | Initial variant offset $04 selects the word in bank $08. |
| `08:9A6F` | `67 B9 04` | encoded | `04:B967` | `08:9A6E` | Variant zero sequence request. |
| `08:9A8D` | `67 B9 04` | encoded | `04:B967` | `08:9A8C` | Variant four sequence request. |
| `08:9AE2` | `67 B9 04` | encoded | `04:B967` | `08:9AE1` | Variant two sequence request. |
| `08:9AEE` | `3F DB 02` | encoded | `02:DB3F` | `08:9AED` | Phase six completion service. |
| `08:9AF8` | `F6 DD 02` | encoded | `02:DDF6` | `08:9AF7` | Phase ten service. |
| `08:9B06` | `36 D6 02` | encoded | `02:D636` | `08:9B05` | Current-position service. |
| `08:9B0F` | `31 CB 04` | encoded | `04:CB31` | `08:9B0E` | Post-variant contact service. |
| `08:9B13` | `4A B9 04` | encoded | `04:B94A` | `08:9B12` | Sequence advance. |
| `08:9B16` | `1C 9B` | `08` | `08:9B1C` | `08:9B0B` | Active variant offset $00 selects the word in bank $08. |
| `08:9B18` | `B8 9B` | `08` | `08:9BB8` | `08:9B0B` | Active variant offset $02 selects the word in bank $08. |
| `08:9B1A` | `21 9C` | `08` | `08:9C21` | `08:9B0B` | Active variant offset $04 selects the word in bank $08. |
| `08:9B21` | `2B 9B` | `08` | `08:9B2B` | `08:9B1E` | Variant zero step offset $00 selects the word in bank $08. |
| `08:9B23` | `46 9B` | `08` | `08:9B46` | `08:9B1E` | Variant zero step offset $02 selects the word in bank $08. |
| `08:9B25` | `79 9B` | `08` | `08:9B79` | `08:9B1E` | Variant zero step offset $04 selects the word in bank $08. |
| `08:9B27` | `94 9B` | `08` | `08:9B94` | `08:9B1E` | Variant zero step offset $06 selects the word in bank $08. |
| `08:9B29` | `AF 9B` | `08` | `08:9BAF` | `08:9B1E` | Variant zero step offset $08 selects the word in bank $08. |
| `08:9B2C` | `F3 D7 02` | encoded | `02:D7F3` | `08:9B2B` | Horizontal movement. |
| `08:9B30` | `F7 C0 04` | encoded | `04:C0F7` | `08:9B2F` | Terrain interaction. |
| `08:9B59` | `6C 9C` | `08` | `08:9C6C` | `08:9B58` | First split allocation. |
| `08:9B6C` | `6C 9C` | `08` | `08:9C6C` | `08:9B6B` | Opposite split allocation. |
| `08:9B95` | `12 D8 02` | encoded | `02:D812` | `08:9B94` | Vertical movement. |
| `08:9B99` | `F7 C0 04` | encoded | `04:C0F7` | `08:9B98` | Terrain interaction on the second axis. |
| `08:9BBD` | `C3 9B` | `08` | `08:9BC3` | `08:9BBA` | Variant two step offset $00 selects the word in bank $08. |
| `08:9BBF` | `D4 9B` | `08` | `08:9BD4` | `08:9BBA` | Variant two step offset $02 selects the word in bank $08. |
| `08:9BC1` | `07 9C` | `08` | `08:9C07` | `08:9BBA` | Variant two step offset $04 selects the word in bank $08. |
| `08:9BD5` | `8E D7 02` | encoded | `02:D78E` | `08:9BD4` | Two-axis integration. |
| `08:9BEA` | `08 D3 04` | encoded | `04:D308` | `08:9BE9` | Target direction calculation. |
| `08:9BF2` | `B8 9C` | `08` | `08:9CB8` | `08:9BF1` | Doubled vector at matching heading. |
| `08:9BFE` | `1F E1 02` | encoded | `02:E11F` | `08:9BFD` | Turn computation. |
| `08:9C04` | `D0 9C` | `08` | `08:9CD0` | `08:9C03` | Steering vector helper. |
| `08:9C08` | `B8 9C` | `08` | `08:9CB8` | `08:9C07` | Final velocity scale. |
| `08:9C0B` | `8E D7 02` | encoded | `02:D78E` | `08:9C0A` | Two-axis integration after steering. |
| `08:9C31` | `37 9C` | `08` | `08:9C37` | `08:9C2E` | Variant four step offset $00 selects the word in bank $08. |
| `08:9C33` | `58 9C` | `08` | `08:9C58` | `08:9C2E` | Variant four step offset $02 selects the word in bank $08. |
| `08:9C35` | `5F 9C` | `08` | `08:9C5F` | `08:9C2E` | Variant four step offset $04 selects the word in bank $08. |
| `08:9C69` | `33 D9 02` | encoded | `02:D933` | `08:9C68` | Release the projectile. |
| `08:9C6F` | `DE D8 02` | encoded | `02:D8DE` | `08:9C6E` | Allocate one moving child. |
| `80:DC66` | `A9 DC` | `80` | `80:DCA9` | `80:DC65` | Regular projectile call. |
| `80:DC8A` | `B3 DC` | `80` | `80:DCB3` | `80:DC89` | Restricted control call. |
| `80:DC93` | `36 D6 02` | encoded | `02:D636` | `80:DC92` | Resubmit a flagged positive slot. |
| `80:F912` | `CA F9` | `80` | `80:F9CA` | `80:DCBD` | Selector $1D indexes the bank-$80 table at $F8D8 + 2 * $1D. |
| `80:F9CB` | `28 9A 08` | encoded | `08:9A28` | `80:F9CA` | Long call to the assigned controller. |
| `80:FAB9` | `60 FC` | `80` | `80:FC60` | `80:DD24` | Staged enemy $45 via $FA2F plus $8A. |
| `80:FAE9` | `D8 FC` | `80` | `80:FCD8` | `80:DD24` | Enemy $5D at $FA2F + $BA. |
| `80:FC61` | `A3 8A 07` | encoded | `07:8AA3` | `80:FC60` | Staged introduction target. |
| `80:FCD9` | `14 8E 05` | encoded | `05:8E14` | `80:FCD8` | Owner target. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 02:D636

Pre-movement visibility test.

```asm
; Source    M   X   Instruction       Interpretation
02:D636   8   8   REP #$20
02:D638  16   8   SEC
02:D639  16   8   LDA $05
02:D63B  16   8   SBC $1E5D
02:D63E  16   8   CLC
02:D63F  16   8   ADC #$0020
02:D642  16   8   CMP #$0140
02:D645  16   8   BCS $02:D656      ; Reject unsigned X minus $1E5D plus 32 at or above 320.
02:D647  16   8   SEC
02:D648  16   8   LDA $08
02:D64A  16   8   SBC $1E60
02:D64D  16   8   CLC
02:D64E  16   8   ADC #$0020
02:D651  16   8   CMP #$0120
02:D654  16   8   BCC $02:D65B      ; Accept unsigned Y minus $1E60 plus 32 below 288.
02:D656  16   8   SEP #$20
02:D658   8   8   STZ $0E           ; Otherwise clear +$0E.
02:D65A   8   8   RTL
```

### 02:D65B

Queue visible projectiles.

```asm
; Source    M   X   Instruction       Interpretation
02:D65B   8   8   SEP #$20
02:D65D   8   8   LDA #$81
02:D65F   8   8   STA $0E           ; Set +$0E to $81.
02:D661   8   8   SEP #$30
02:D663   8   8   LDX $12
02:D665   8   8   BPL $02:D669      ; Nonnegative queue offsets are used directly.
02:D667   8   8   LDX #$0A          ; Negative offsets select ten.
02:D669   8   8   JMP ($D66C,X)     ; Dispatch to the queue-specific append path.
```

### 02:D6CE

Queue six append.

```asm
; Source    M   X   Instruction       Interpretation
02:D6CE   8   8   LDA $00EC
02:D6D1   8   8   CMP #$20
02:D6D3   8   8   BCS $02:D6E2      ; Skip the write if 32 entries are already present.
02:D6D5   8   8   ASL A
02:D6D6   8   8   TAX
02:D6D7   8   8   REP #$20
02:D6D9  16   8   TDC
02:D6DA  16   8   STA $0800,X       ; Write the slot address as a word.
02:D6DD  16   8   SEP #$20
02:D6DF   8   8   INC $00EC         ; Count the successful append.
02:D6E2   8   8   RTL
```

### 02:D78E

Signed 8.8 motion into three-byte coordinates.

```asm
; Source    M   X   Instruction       Interpretation
02:D78E   8   8   PHP
02:D78F   8   8   REP #$21
02:D791  16   8   LDA $04
02:D793  16   8   ADC $1A           ; Add horizontal velocity to the fraction and low X byte.
02:D795  16   8   STA $04
02:D797  16   8   SEP #$20
02:D799   8   8   LDA #$00
02:D79B   8   8   BIT $1B
02:D79D   8   8   BPL $02:D7A0
02:D79F   8   8   DEC A             ; Extend the negative velocity before propagating carry.
02:D7A0   8   8   ADC $06
02:D7A2   8   8   STA $06           ; Update the high X byte.
02:D7A4   8   8   REP #$20
02:D7A6  16   8   SEC
02:D7A7  16   8   LDA $07
02:D7A9  16   8   SBC $1C           ; Subtract vertical velocity for the Y convention.
02:D7AB  16   8   STA $07
02:D7AD  16   8   SEP #$20
02:D7AF   8   8   STZ $0000
02:D7B2   8   8   BIT $1D
02:D7B4   8   8   BPL $02:D7B9
02:D7B6   8   8   DEC $0000         ; Prepare the negative extension without changing carry.
02:D7B9   8   8   LDA $09
02:D7BB   8   8   SBC $0000         ; Pass the borrow through to the high byte.
02:D7BE   8   8   STA $09
02:D7C0   8   8   PLP               ; Restore status.
```

### 02:D7C1

Movement return.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C1   8   8   RTL               ; Resume this byte-width caller.
```

### 02:D7F3

Horizontal movement only.

```asm
; Source    M   X   Instruction       Interpretation
02:D7F3   8   8   PHP
02:D7F4   8   8   REP #$21
02:D7F6  16   8   LDA $04
02:D7F8  16   8   ADC $1A           ; Add X velocity.
02:D7FA  16   8   STA $04
02:D7FC  16   8   SEP #$20
02:D7FE   8   8   BIT $1B
02:D800   8   8   BMI $02:D80A      ; Negative velocity selects the $FF extension.
02:D802   8   8   LDA $06
02:D804   8   8   ADC #$00          ; Otherwise propagate carry with zero.
02:D806   8   8   STA $06
02:D808   8   8   PLP
```

### 02:D809

Horizontal return.

```asm
; Source    M   X   Instruction       Interpretation
02:D809   8   8   RTL               ; Return after nonnegative extension.
```

### 02:D80A

Negative horizontal extension.

```asm
; Source    M   X   Instruction       Interpretation
02:D80A   8   8   LDA $06
02:D80C   8   8   ADC #$FF          ; Add minus one and carry.
02:D80E   8   8   STA $06
02:D810   8   8   PLP               ; Restore saved status.
```

### 02:D811

Horizontal return.

```asm
; Source    M   X   Instruction       Interpretation
02:D811   8   8   RTL               ; Return after negative extension.
```

### 02:D812

Vertical movement only.

```asm
; Source    M   X   Instruction       Interpretation
02:D812   8   8   PHP
02:D813   8   8   REP #$20
02:D815  16   8   LDA $07
02:D817  16   8   SEC
02:D818  16   8   SBC $1C           ; Subtract the vertical word.
02:D81A  16   8   STA $07
02:D81C  16   8   SEP #$20
02:D81E   8   8   BIT $1D
02:D820   8   8   BMI $02:D82A      ; Negative speed requires $FF extension.
02:D822   8   8   LDA $09
02:D824   8   8   SBC #$00          ; Otherwise propagate borrow with zero.
02:D826   8   8   STA $09
02:D828   8   8   PLP
```

### 02:D829

Vertical return.

```asm
; Source    M   X   Instruction       Interpretation
02:D829   8   8   RTL               ; Return after nonnegative extension.
```

### 02:D82A

Negative vertical extension.

```asm
; Source    M   X   Instruction       Interpretation
02:D82A   8   8   LDA $09
02:D82C   8   8   SBC #$FF          ; Subtract minus one with the incoming borrow.
02:D82E   8   8   STA $09
02:D830   8   8   PLP               ; Restore saved status.
```

### 02:D831

Vertical return.

```asm
; Source    M   X   Instruction       Interpretation
02:D831   8   8   RTL               ; Return after negative extension.
```

### 02:D8DE

Eight-slot allocator.

```asm
; Source    M   X   Instruction       Interpretation
02:D8DE   8  16   REP #$30
02:D8E0  16  16   LDX #$1318        ; Begin at $1318.
02:D8E3  16  16   LDA $0000,X       ; Check both status and phase bytes for zero.
02:D8E6  16  16   BEQ $02:D8F8
02:D8E8  16  16   TXA
02:D8E9  16  16   CLC
02:D8EA  16  16   ADC #$0040        ; Step by $40.
02:D8ED  16  16   TAX
02:D8EE  16  16   CPX #$1518        ; Stop before $1518.
02:D8F1  16  16   BCC $02:D8E3
02:D8F3  16  16   SEP #$20
02:D8F5   8  16   LDA #$01          ; Return one in A with Z clear when full.
02:D8F7   8  16   RTL
```

### 02:D8F8

Allocation success.

```asm
; Source    M   X   Instruction       Interpretation
02:D8F8  16  16   SEP #$20
02:D8FA   8  16   LDA #$03
02:D8FC   8  16   STA $0028,X       ; Seed +$28 with three.
02:D8FF   8  16   SEP #$22          ; Set Z explicitly and return a word index.
02:D901   8  16   RTL
```

### 02:D933

Partial projectile cleanup.

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20
02:D935  16   8   STZ $00           ; Clear the first four bytes as words.
02:D937  16   8   STZ $02
02:D939  16   8   STZ $0E           ; Clear flags at +$0E and +$0F.
02:D93B  16   8   STZ $2C           ; Clear the interaction word at +$2C. The position, velocity and owner fields are untouched.
02:D93D  16   8   SEP #$20
02:D93F   8   8   RTL
```

### 02:E11F

Turn by one of 32 heading units.

```asm
; Source    M   X   Instruction       Interpretation
02:E11F   8   8   PHP
02:E120   8   8   SEP #$20
02:E122   8   8   LDA $0000
02:E125   8   8   SEC
02:E126   8   8   SBC $0002         ; Subtract current from target modulo 256.
02:E129   8   8   BIT #$0F
02:E12B   8   8   BEQ $02:E137      ; A low nibble of zero chooses increment, including the opposite direction.
02:E12D   8   8   BIT #$10
02:E12F   8   8   BEQ $02:E137      ; Bit four clear also chooses increment.
02:E131   8   8   LDA $0002
02:E134   8   8   DEC A             ; Otherwise decrement, corresponding to differences 17 through 31 modulo 32.
02:E135   8   8   BRA $02:E13B
```

### 02:E137

Positive turn and wrap.

```asm
; Source    M   X   Instruction       Interpretation
02:E137   8   8   LDA $0002
02:E13A   8   8   INC A             ; Increment the current heading.
02:E13B   8   8   AND #$1F          ; Restrict either result to five bits.
02:E13D   8   8   PLP               ; Restore the caller status.
```

### 02:E13E

Return the new heading.

```asm
; Source    M   X   Instruction       Interpretation
02:E13E   8   8   RTL               ; The caller stores A at +$37.
```

### 04:B94A

Sequence tick.

```asm
; Source    M   X   Instruction       Interpretation
04:B94A   8   8   PHP
04:B94B   8   8   PHB
04:B94C   8   8   SEP #$30
04:B94E   8   8   DEC $13           ; Decrement the delay.
04:B950   8   8   BNE $04:B9AF      ; A nonzero delay only requires restoration.
04:B952   8   8   LDA #$3F
04:B954   8   8   PHA
04:B955   8   8   PLB
04:B956   8   8   REP #$21
04:B958  16   8   LDA $14
04:B95A  16   8   ADC #$0003        ; Advance a three-byte record.
04:B95D  16   8   LDY $0F
04:B95F  16   8   BPL $04:B998      ; The status sign selects the relative adjustment path.
04:B961  16   8   STA $14
04:B963  16   8   ADC ($14)         ; Apply the extra displacement.
04:B965  16   8   BRA $04:B998
```

### 04:B967

Sequence setup and common marker fetch.

```asm
; Source    M   X   Instruction       Interpretation
04:B967   8   8   PHP
04:B968   8   8   PHB
04:B969   8   8   REP #$30
04:B96B  16  16   STA $000E         ; Save the argument.
04:B96E  16  16   LDA $16
04:B970  16  16   AND #$00FF
04:B973  16  16   STA $000C
04:B976  16  16   ASL A
04:B977  16  16   CLC
04:B978  16  16   ADC $000C         ; Scale the group by three for the pointer directory.
04:B97B  16  16   TAX
04:B97C  16  16   LDA $3F8000,X
04:B980  16  16   STA $14
04:B982  16  16   SEP #$20
04:B984   8  16   LDA $3F8002,X
04:B988   8  16   PHA
04:B989   8  16   PLB               ; Select its bank.
04:B98A   8  16   REP #$20
04:B98C  16  16   LDA $000E
04:B98F  16  16   AND #$00FF
04:B992  16  16   ASL A             ; Double the sequence argument.
04:B993  16  16   TAY
04:B994  16  16   LDA ($14),Y
04:B996  16  16   ADC $14
04:B998  16  16   STA $14           ; Both the tick and setup install the new cursor here.
04:B99A  16  16   SEP #$30
04:B99C   8   8   LDA ($14)
04:B99E   8   8   STA $13           ; Set the countdown.
04:B9A0   8   8   LDY #$01
04:B9A2   8   8   LDA ($14),Y
04:B9A4   8   8   STA $0F           ; Update the status tested by the variant.
04:B9A6   8   8   INY
04:B9A7   8   8   LDA ($14),Y
04:B9A9   8   8   STA $17
04:B9AB   8   8   LDA #$80
04:B9AD   8   8   TSB $17
04:B9AF   8   8   PLB               ; Restore the caller bank.
04:B9B0   8   8   PLP               ; Restore saved widths.
```

### 04:B9B1

Sequence return.

```asm
; Source    M   X   Instruction       Interpretation
04:B9B1   8   8   RTL               ; Resume the caller.
```

### 04:C0F7

Terrain flag refresh.

```asm
; Source    M   X   Instruction       Interpretation
04:C0F7   8   8   PHP
04:C0F8   8   8   PHD
04:C0F9   8   8   REP #$30
04:C0FB  16  16   LDA $20
04:C0FD  16  16   BEQ $04:C114      ; A zero descriptor skips both probes.
04:C0FF  16  16   TDC
04:C100  16  16   TAX
04:C101  16  16   LDA #$0000
04:C104  16  16   TCD               ; Select scratch as direct page, retaining the projectile address in X.
04:C105  16  16   STZ $14
04:C107  16  16   LDA $2B,X
04:C109  16  16   AND #$FF00
04:C10C  16  16   STA $2B,X         ; Clear only the low byte at +$2B.
04:C10E  16  16   JSR $C1E5         ; Run both local probes before returning.
04:C111  16  16   JSR $C126
04:C114  16  16   PLD               ; Restore D.
04:C115  16  16   PLP
```

### 04:C116

Terrain return.

```asm
; Source    M   X   Instruction       Interpretation
04:C116   8   8   RTL               ; Resume the variant-specific mask test.
```

### 04:CB31

Common contact gate.

```asm
; Source    M   X   Instruction       Interpretation
04:CB31   8   8   REP #$10
04:CB33   8  16   LDA $27
04:CB35   8  16   BNE $04:CB3A      ; A nonzero +$27 permits the contact tests.
04:CB37   8  16   JMP $CBBF         ; Variant four normally has a zero byte here.
```

### 04:CB3A

First contact target.

```asm
; Source    M   X   Instruction       Interpretation
04:CB3A   8  16   LDA $0E
04:CB3C   8  16   BEQ $04:CB6F      ; Reject a zero visibility byte.
04:CB3E   8  16   LDA $1F1D
04:CB41   8  16   BNE $04:CB6F      ; A nonzero global also suppresses the test.
04:CB43   8  16   LDA $0A62
04:CB46   8  16   BNE $04:CB59      ; The two mode bytes can select the other target.
04:CB48   8  16   LDA $0A60
04:CB4B   8  16   BNE $04:CB59
04:CB4D   8  16   LDX #$09D8        ; Use $09D8.
04:CB50   8  16   JSL $04CC5C
04:CB54   8  16   BCC $04:CB6F      ; Carry clear bypasses the response.
04:CB56   8  16   JMP $CD6A
```

### 04:CB59

Alternate contact target.

```asm
; Source    M   X   Instruction       Interpretation
04:CB59   8  16   LDA $0CC8
04:CB5C   8  16   BEQ $04:CB6F      ; Require occupied $0CC8.
04:CB5E   8  16   LDA $0CF8
04:CB61   8  16   BNE $04:CB6F      ; Require zero at $0CF8.
04:CB63   8  16   LDX #$0CC8
04:CB66   8  16   JSL $04CC5C       ; Test the second target.
04:CB6A   8  16   BCC $04:CB6F      ; Carry clear skips response.
04:CB6C   8  16   JMP $CE8F
```

### 04:CB6F

No contact.

```asm
; Source    M   X   Instruction       Interpretation
04:CB6F   8  16   SEP #$10          ; Restore byte indices and return zero.
04:CB71   8   8   LDA #$00
04:CB73   8   8   RTL
```

### 04:CBBF

Disabled contact.

```asm
; Source    M   X   Instruction       Interpretation
04:CBBF   8  16   SEP #$30          ; Normalize both widths and return zero.
04:CBC1   8   8   LDA #$00
04:CBC3   8   8   RTL
```

### 04:D308

Player-relative heading inputs.

```asm
; Source    M   X   Instruction       Interpretation
04:D308   8   8   PHP
04:D309   8   8   REP #$20
04:D30B  16   8   LDA $05
04:D30D  16   8   STA $0000         ; Copy projectile X to scratch.
04:D310  16   8   LDA $08
04:D312  16   8   STA $0002         ; Copy projectile Y.
04:D315  16   8   LDA $09DD         ; Load player X.
04:D318  16   8   STA $0004
04:D31B  16   8   LDA $09E0         ; Load player Y.
04:D31E  16   8   STA $0006
04:D321  16   8   BRA $04:D326      ; Bypass the alternate entry.
```

### 04:D326

Direction selector differences.

```asm
; Source    M   X   Instruction       Interpretation
04:D326  16   8   SEP #$10
04:D328  16   8   PHD
04:D329  16   8   LDA #$0000
04:D32C  16   8   TCD               ; Use scratch as direct page.
04:D32D  16   8   LDX #$00
04:D32F  16   8   LDA $04
04:D331  16   8   SEC
04:D332  16   8   SBC $00           ; Subtract projectile X from player X.
04:D334  16   8   STA $08
04:D336  16   8   BPL $04:D344
04:D338  16   8   EOR #$FFFF
04:D33B  16   8   INC A
04:D33C  16   8   STA $08           ; Store the absolute horizontal distance for a negative result.
04:D33E  16   8   TXA
04:D33F  16   8   CLC
04:D340  16   8   ADC #$0020        ; Include the horizontal sign in the selector.
04:D343  16   8   TAX
04:D344  16   8   LDA $02
04:D346  16   8   SEC
04:D347  16   8   SBC $06           ; Subtract player Y from projectile Y.
04:D349  16   8   STA $0A
```

### 04:D34B

Heading quantization.

```asm
; Source    M   X   Instruction       Interpretation
04:D34B  16   8   BPL $04:D359
04:D34D  16   8   EOR #$FFFF
04:D350  16   8   INC A
04:D351  16   8   STA $0A
04:D353  16   8   TXA
04:D354  16   8   CLC
04:D355  16   8   ADC #$0010        ; Add the Y sign offset.
04:D358  16   8   TAX
04:D359  16   8   LDA $0A
04:D35B  16   8   CMP $08
04:D35D  16   8   BCS $04:D36D      ; Compare magnitudes before ordering the axes.
04:D35F  16   8   PHA
04:D360  16   8   LDA $08
04:D362  16   8   STA $0A
04:D364  16   8   PLA
04:D365  16   8   STA $08
04:D367  16   8   TXA
04:D368  16   8   CLC
04:D369  16   8   ADC #$0008        ; Mark a swap.
04:D36C  16   8   TAX
04:D36D  16   8   LDA $08
04:D36F  16   8   ASL A
04:D370  16   8   ASL A
04:D371  16   8   ASL A
04:D372  16   8   STA $08
04:D374  16   8   LDA $0A
04:D376  16   8   ASL A
04:D377  16   8   STA $0C
04:D379  16   8   LDY #$04          ; Limit refinement to four passes.
04:D37B  16   8   LDA $0A
04:D37D  16   8   CMP $08
04:D37F  16   8   BCS $04:D38C
04:D381  16   8   LDA $0A
04:D383  16   8   CLC
04:D384  16   8   ADC $0C
04:D386  16   8   STA $0A
04:D388  16   8   INX
04:D389  16   8   DEY
04:D38A  16   8   BNE $04:D37B
04:D38C  16   8   PLD
04:D38D  16   8   SEP #$20
04:D38F   8   8   LDA $B42C,X       ; Read the resulting byte heading.
04:D392   8   8   PLP               ; Restore status.
```

### 04:D393

Heading return.

```asm
; Source    M   X   Instruction       Interpretation
04:D393   8   8   RTL               ; Resume with the heading in A.
```

### 05:8E14

Owner phase selector.

```asm
; Source    M   X   Instruction       Interpretation
05:8E14   8   8   LDX $01
05:8E16   8   8   JMP ($8E19,X)     ; Phase two contains the three attack producers.
```

### 05:8F8E

Owner active dispatch and hit gate.

```asm
; Source    M   X   Instruction       Interpretation
05:8F8E   8   8   JSL $04D8D5
05:8F92   8   8   JSL $02DF64
05:8F96   8   8   LDX $02
05:8F98   8   8   JSR ($8FF4,X)     ; Run the attack before the contact checks.
05:8F9B   8   8   JSL $02D636
05:8F9F   8   8   JSL $04CB74
05:8FA3   8   8   BMI $05:8FC5      ; A negative result begins defeat.
05:8FA5   8   8   BNE $05:8FB1      ; A positive result triggers the separate hit delay.
05:8FA7   8   8   LDA $27
05:8FA9   8   8   BEQ $05:8FC5      ; Zero health also begins defeat.
05:8FAB   8   8   JSL $04CB31
05:8FAF   8   8   BRA $05:8FDD
```

### 05:8FB1

Owner hit delay.

```asm
; Source    M   X   Instruction       Interpretation
05:8FB1   8   8   LDA #$21
05:8FB3   8   8   JSL $018000
05:8FB7   8   8   LDA #$3C
05:8FB9   8   8   STA $37           ; Set 60 before publishing current state.
05:8FBB   8   8   LDA #$01
05:8FBD   8   8   STA $28
05:8FBF   8   8   LDA #$0E
05:8FC1   8   8   TRB $11
05:8FC3   8   8   BRA $05:8FDD
```

### 05:8FC5

Publish owner state.

```asm
; Source    M   X   Instruction       Interpretation
05:8FC5   8   8   LDA #$04
05:8FC7   8   8   STA $01           ; Set phase four on defeat.
05:8FC9   8   8   STZ $02
05:8FCB   8   8   STZ $03
05:8FCD   8   8   STZ $3A
05:8FCF   8   8   STZ $34
05:8FD1   8   8   LDY #$01
05:8FD3   8   8   LDA #$F6
05:8FD5   8   8   JSL $00856D
05:8FD9   8   8   JSL $04D1CA
05:8FDD   8   8   LDA $01
05:8FDF   8   8   STA $1F54         ; Publish phase to $1F54.
05:8FE2   8   8   LDA $02
05:8FE4   8   8   STA $1F55         ; Publish action to $1F55.
05:8FE7   8   8   LDA $03
05:8FE9   8   8   STA $1F56         ; Publish step to $1F56.
05:8FEC   8   8   JSL $04B94A       ; Then update the sequence.
05:8FF0   8   8   JML $04BCA2
```

### 05:8FFC

Choose the attack.

```asm
; Source    M   X   Instruction       Interpretation
05:8FFC   8   8   DEC $39
05:8FFE   8   8   BNE $05:900D      ; Hold until the byte reaches zero.
05:9000   8   8   STZ $03
05:9002   8   8   LDA $09DD         ; Read only the low player X byte.
05:9005   8   8   CMP #$A0
05:9007   8   8   BCC $05:900E      ; Below 160 draw a choice bit.
05:9009   8   8   LDA #$06
05:900B   8   8   STA $02           ; At or above 160 select action six for the pair.
05:900D   8   8   RTS
```

### 05:900E

Random branch.

```asm
; Source    M   X   Instruction       Interpretation
05:900E   8   8   JSL $04BE35
05:9012   8   8   AND #$01
05:9014   8   8   BEQ $05:901B      ; A clear bit selects action two.
05:9016   8   8   LDA #$04
05:9018   8   8   STA $02           ; A set bit selects the separate action four.
05:901A   8   8   RTS
```

### 05:901B

Wave choice.

```asm
; Source    M   X   Instruction       Interpretation
05:901B   8   8   LDA #$02
05:901D   8   8   STA $02           ; Set action two.
05:901F   8   8   RTS
```

### 05:9020

Wave switch.

```asm
; Source    M   X   Instruction       Interpretation
05:9020   8   8   LDX $03
05:9022   8   8   JMP ($9025,X)     ; Index by the published step.
```

### 05:9035

Start the volley.

```asm
; Source    M   X   Instruction       Interpretation
05:9035   8   8   JSL $04BE35
05:9039   8   8   AND #$03          ; Mask the generator to two bits.
05:903B   8   8   INC A
05:903C   8   8   STA $35           ; Store a count from one through four.
05:903E   8   8   LDA #$02
05:9040   8   8   STA $03
05:9042   8   8   LDA #$14
05:9044   8   8   STA $39           ; Set the first delay to 20.
05:9046   8   8   JSR $92A9         ; Request the attached variant.
05:9049   8   8   LDA #$02
05:904B   8   8   JSL $04B967
05:904F   8   8   RTS
```

### 05:9050

Volley delay.

```asm
; Source    M   X   Instruction       Interpretation
05:9050   8   8   DEC $39
05:9052   8   8   BNE $05:905A      ; Wait until zero.
05:9054   8   8   LDA #$04
05:9056   8   8   STA $03
05:9058   8   8   STZ $3B           ; Clear the height flag.
05:905A   8   8   RTS
```

### 05:905B

Compare height.

```asm
; Source    M   X   Instruction       Interpretation
05:905B   8   8   LDA $09E0
05:905E   8   8   CMP $08
05:9060   8   8   BCC $05:9077      ; Compare only the low Y bytes.
05:9062   8   8   LDA #$08
05:9064   8   8   STA $03           ; Select step eight if the player byte is at least the owner byte.
05:9066   8   8   STA $3B
05:9068   8   8   STZ $36           ; Clear the shot latch.
05:906A   8   8   LDA #$04
05:906C   8   8   JSL $04B967
05:9070   8   8   LDA #$46
05:9072   8   8   JSL $01802B
05:9076   8   8   RTS
```

### 05:9077

Alternate height setup.

```asm
; Source    M   X   Instruction       Interpretation
05:9077   8   8   LDA #$50
05:9079   8   8   STA $39           ; Load 80 before selecting step six.
05:907B   8   8   LDA #$06
05:907D   8   8   STA $03
05:907F   8   8   REP #$20
05:9081  16   8   STZ $1A           ; Clear three words.
05:9083  16   8   STZ $1C
05:9085  16   8   STZ $1E
05:9087  16   8   SEP #$20
05:9089   8   8   LDA #$40
05:908B   8   8   STA $1E
05:908D   8   8   JMP $9364         ; Delegate the position adjustment.
```

### 05:9090

Alternate height progression.

```asm
; Source    M   X   Instruction       Interpretation
05:9090   8   8   LDY #$20
05:9092   8   8   JSL $02DAB8
05:9096   8   8   BCS $05:90AB      ; Carry set keeps the height correction active.
05:9098   8   8   LDA #$08
05:909A   8   8   STA $03           ; Otherwise move directly to the firing step.
05:909C   8   8   STZ $36           ; Reset the shot latch.
05:909E   8   8   LDA #$04
05:90A0   8   8   JSL $04B967
05:90A4   8   8   LDA #$46
05:90A6   8   8   JSL $01802B
05:90AA   8   8   RTS
```

### 05:90AB

Height correction.

```asm
; Source    M   X   Instruction       Interpretation
05:90AB   8   8   INC $1EA4
05:90AE   8   8   DEC $08           ; Decrement the low Y byte.
05:90B0   8   8   DEC $39
05:90B2   8   8   BNE $05:90B8      ; Continue until expiry.
05:90B4   8   8   LDA #$0A
05:90B6   8   8   STA $03           ; Select step ten.
05:90B8   8   8   RTS
```

### 05:90B9

Fire one horizontal wave per latch.

```asm
; Source    M   X   Instruction       Interpretation
05:90B9   8   8   LDA $36
05:90BB   8   8   BNE $05:90C8      ; A nonzero latch bypasses creation.
05:90BD   8   8   LDA $0F
05:90BF   8   8   BIT #$40
05:90C1   8   8   BEQ $05:90DD      ; A clear marker bit six skips both the spawn and completion check here.
05:90C3   8   8   INC $36           ; Set the latch before trying to allocate.
05:90C5   8   8   JSR $92BB         ; Request variant zero.
05:90C8   8   8   LDA $0F
05:90CA   8   8   BPL $05:90DD      ; A negative marker permits the next step.
05:90CC   8   8   LDA $3B
05:90CE   8   8   BEQ $05:90D9
05:90D0   8   8   LDA #$30
05:90D2   8   8   STA $39           ; The height flag selects a 48-tick branch.
05:90D4   8   8   LDA #$0C
05:90D6   8   8   STA $03
05:90D8   8   8   RTS
```

### 05:90D9

Other volley continuation.

```asm
; Source    M   X   Instruction       Interpretation
05:90D9   8   8   LDA #$0A
05:90DB   8   8   STA $03           ; Proceed to step ten.
05:90DD   8   8   RTS
```

### 05:90DE

Reposition owner.

```asm
; Source    M   X   Instruction       Interpretation
05:90DE   8   8   JSL $02D6F8
05:90E2   8   8   LDA $08
05:90E4   8   8   SEC
05:90E5   8   8   SBC $24
05:90E7   8   8   STA $0000
05:90EA   8   8   LDA $1EA4
05:90ED   8   8   SEC
05:90EE   8   8   SBC $0000
05:90F1   8   8   STA $1EA4
05:90F4   8   8   LDA $08
05:90F6   8   8   CMP #$8A
05:90F8   8   8   BCC $05:9125      ; Wait until low Y reaches $8A.
05:90FA   8   8   REP #$20
05:90FC  16   8   LDA $1E60
05:90FF  16   8   CLC
05:9100  16   8   ADC #$008A
05:9103  16   8   STA $08           ; Clamp using the room reference.
05:9105  16   8   LDA #$0280
05:9108  16   8   STA $1EA4
05:910B  16   8   SEP #$20
05:910D   8   8   LDA #$1E
05:910F   8   8   LDX #$02
05:9111   8   8   LDY #$01
05:9113   8   8   JSL $04D599
05:9117   8   8   LDA #$30
05:9119   8   8   STA $39           ; Load 48.
05:911B   8   8   LDA #$0C
05:911D   8   8   STA $03           ; Select step twelve.
05:911F   8   8   LDA #$48
05:9121   8   8   JSL $01802B
05:9125   8   8   RTS
```

### 05:9126

Count waves.

```asm
; Source    M   X   Instruction       Interpretation
05:9126   8   8   DEC $39
05:9128   8   8   BNE $05:9143      ; Wait for zero.
05:912A   8   8   DEC $35           ; Decrement the volley count.
05:912C   8   8   BEQ $05:9135      ; Zero starts recovery.
05:912E   8   8   LDA #$04
05:9130   8   8   STA $03           ; Otherwise recheck height for another wave.
05:9132   8   8   STZ $3B
05:9134   8   8   RTS
```

### 05:9135

Arm recovery.

```asm
; Source    M   X   Instruction       Interpretation
05:9135   8   8   LDA #$0E
05:9137   8   8   STA $03           ; Publish step fourteen to end the attached variant.
05:9139   8   8   LDA #$1E
05:913B   8   8   STA $39           ; Load 30.
05:913D   8   8   LDA #$03
05:913F   8   8   JSL $04B967
05:9143   8   8   RTS
```

### 05:9144

Recovery.

```asm
; Source    M   X   Instruction       Interpretation
05:9144   8   8   DEC $39
05:9146   8   8   BNE $05:9154      ; Hold until zero.
05:9148   8   8   LDA #$3C
05:914A   8   8   STA $39
05:914C   8   8   STZ $02           ; Return to action zero.
05:914E   8   8   LDA #$00
05:9150   8   8   JSL $04B967
05:9154   8   8   RTS
```

### 05:91C8

Orb pair controller.

```asm
; Source    M   X   Instruction       Interpretation
05:91C8   8   8   LDX $03
05:91CA   8   8   JMP ($91CD,X)     ; Select setup, delay or wait for both completion bits.
```

### 05:91D3

Prepare the pair.

```asm
; Source    M   X   Instruction       Interpretation
05:91D3   8   8   LDA #$1E
05:91D5   8   8   STA $39           ; Set a 30-tick owner delay before the separate orb delays.
05:91D7   8   8   LDA #$02
05:91D9   8   8   STA $03
05:91DB   8   8   LDA #$01
05:91DD   8   8   JSL $04B967       ; Start sequence one.
05:91E1   8   8   RTS
```

### 05:91E2

Launch the pair.

```asm
; Source    M   X   Instruction       Interpretation
05:91E2   8   8   DEC $39
05:91E4   8   8   BNE $05:91F3      ; Wait for zero.
05:91E6   8   8   LDA #$00
05:91E8   8   8   STA $7FCD91       ; Clear the completion byte before attempting allocation.
05:91EC   8   8   JSR $927F         ; Request up to two projectiles.
05:91EF   8   8   LDA #$04
05:91F1   8   8   STA $03           ; Enter the wait even if fewer than two were allocated.
05:91F3   8   8   RTS
```

### 05:91F4

Owner completion test.

```asm
; Source    M   X   Instruction       Interpretation
05:91F4   8   8   LDA $7FCD91
05:91F8   8   8   CMP #$03
05:91FA   8   8   BNE $05:9208      ; Require exactly three, with no timeout or retry here.
05:91FC   8   8   LDA #$3C
05:91FE   8   8   STA $39           ; Load 60.
05:9200   8   8   STZ $02           ; Return to action zero.
05:9202   8   8   LDA #$00
05:9204   8   8   JSL $04B967
05:9208   8   8   RTS
```

### 05:927F

Producer requests two steering variants.

```asm
; Source    M   X   Instruction       Interpretation
05:927F   8   8   REP #$10
05:9281   8  16   JSL $02D8DE
05:9285   8  16   BNE $05:92C9      ; Failure on the first request skips both.
05:9287   8  16   JSR $92CC         ; Fill the first record.
05:928A   8  16   LDA #$02
05:928C   8  16   STA $000B,X       ; Select variant two.
05:928F   8  16   LDA #$01
05:9291   8  16   STA $003A,X       ; Mark the first side with one.
05:9294   8  16   JSL $02D8DE
05:9298   8  16   BNE $05:92C9      ; Failure on the second leaves the first allocated.
05:929A   8  16   JSR $92CC
05:929D   8  16   LDA #$02
05:929F   8  16   STA $000B,X       ; Also select variant two.
05:92A2   8  16   LDA #$02
05:92A4   8  16   STA $003A,X       ; Mark the second side with two.
05:92A7   8  16   BRA $05:92C9
```

### 05:92A9

Producer requests an attached variant.

```asm
; Source    M   X   Instruction       Interpretation
05:92A9   8   8   REP #$10
05:92AB   8  16   JSL $02D8DE
05:92AF   8  16   BNE $05:92C9      ; Full pool returns immediately.
05:92B1   8  16   JSR $92CC         ; Initialize the slot.
05:92B4   8  16   LDA #$04
05:92B6   8  16   STA $000B,X       ; Select variant four.
05:92B9   8  16   BRA $05:92C9
```

### 05:92BB

Producer requests a horizontal variant.

```asm
; Source    M   X   Instruction       Interpretation
05:92BB   8   8   REP #$10
05:92BD   8  16   JSL $02D8DE
05:92C1   8  16   BNE $05:92C9      ; Skip all writes when full.
05:92C3   8  16   JSR $92CC         ; Fill the record.
05:92C6   8  16   STZ $000B,X       ; Set variant zero.
05:92C9   8  16   SEP #$30          ; All three producers restore byte registers.
05:92CB   8   8   RTS
```

### 05:92CC

Shared primary projectile creation.

```asm
; Source    M   X   Instruction       Interpretation
05:92CC   8  16   REP #$10
05:92CE   8  16   INC $0000,X       ; Mark the free slot occupied.
05:92D1   8  16   LDA #$1D
05:92D3   8  16   STA $000A,X       ; Write projectile ID $1D.
05:92D6   8  16   LDA $16
05:92D8   8  16   STA $0016,X       ; Copy +$16.
05:92DB   8  16   STZ $0018,X
05:92DE   8  16   LDA $11
05:92E0   8  16   ORA $38
05:92E2   8  16   ORA #$30
05:92E4   8  16   INC A
05:92E5   8  16   INC A
05:92E6   8  16   STA $0011,X       ; Combine the parent attribute with +$38 and $30, then increment twice.
05:92E9   8  16   REP #$20
05:92EB  16  16   LDA $05
05:92ED  16  16   STA $0005,X       ; Copy integer X.
05:92F0  16  16   LDA $08
05:92F2  16  16   STA $0008,X       ; Copy integer Y.
05:92F5  16  16   TDC
05:92F6  16  16   STA $003E,X       ; Save the direct-page pointer for variant four.
05:92F9  16  16   SEP #$20          ; Restore byte accumulator but retain word X.
05:92FB   8  16   RTS
```

### 07:8AA3

Introduction phase switch.

```asm
; Source    M   X   Instruction       Interpretation
07:8AA3   8   8   LDX $01
07:8AA5   8   8   JMP ($8AA8,X)     ; Three local phase words.
```

### 07:8C93

Introduction handoff.

```asm
; Source    M   X   Instruction       Interpretation
07:8C93   8   8   LDA $7FCD90
07:8C97   8   8   CMP #$03
07:8C99   8   8   BNE $07:8CB1      ; Require three at $7F:CD90, distinct from the later projectile completion byte.
07:8C9B   8   8   REP #$10
07:8C9D   8  16   JSL $02D8A7       ; Request an enemy record.
07:8CA1   8  16   BNE $07:8CB1      ; A failed search leaves the introduction in place.
07:8CA3   8  16   INC $0000,X
07:8CA6   8  16   LDA #$5D
07:8CA8   8  16   STA $000A,X       ; Set enemy $5D.
07:8CAB   8  16   SEP #$10
07:8CAD   8   8   JML $02D928       ; Retire the introduction after success.
```

### 07:8CB1

Introduction wait.

```asm
; Source    M   X   Instruction       Interpretation
07:8CB1   8   8   SEP #$10          ; Restore byte indices on either early return.
07:8CB3   8   8   RTL
```

### 08:9A28

Six projectile phases.

```asm
; Source    M   X   Instruction       Interpretation
08:9A28   8   8   LDX $01           ; Load a byte offset from +$01.
08:9A2A   8   8   JMP ($9A2D,X)     ; Read one local word directly with that offset.
```

### 08:9A39

Initial phase.

```asm
; Source    M   X   Instruction       Interpretation
08:9A39   8   8   LDA #$02
08:9A3B   8   8   STA $01           ; Commit to phase two.
08:9A3D   8   8   STZ $02           ; Reset +$02 and +$03.
08:9A3F   8   8   STZ $03
08:9A41   8   8   LDX $0B           ; Read the variant as an existing byte offset.
08:9A43   8   8   JMP ($9A46,X)     ; Dispatch with no doubling or range check.
```

### 08:9A4C

Variant zero.

```asm
; Source    M   X   Instruction       Interpretation
08:9A4C   8   8   LDA #$40
08:9A4E   8   8   TSB $00           ; Set occupancy bit six.
08:9A50   8   8   LDA #$08
08:9A52   8   8   STA $26           ; Write eight to both contact bytes.
08:9A54   8   8   STA $27
08:9A56   8   8   LDA #$02
08:9A58   8   8   STA $28           ; Select two.
08:9A5A   8   8   LDA #$18
08:9A5C   8   8   STA $20
08:9A5E   8   8   LDA #$EE
08:9A60   8   8   STA $21           ; Complete the word $EE18.
08:9A62   8   8   LDA #$FC
08:9A64   8   8   STA $1B           ; Set horizontal speed high byte to $FC.
08:9A66   8   8   STZ $1A           ; Complete speed -$0400.
08:9A68   8   8   LDA #$06
08:9A6A   8   8   STA $12           ; Select queue offset six.
08:9A6C   8   8   LDA #$0A
08:9A6E   8   8   JML $04B967       ; Tail to sequence initialization with ten.
```

### 08:9A72

Variant four.

```asm
; Source    M   X   Instruction       Interpretation
08:9A72   8   8   STZ $26           ; Clear both contact bytes.
08:9A74   8   8   STZ $27
08:9A76   8   8   LDA #$0D
08:9A78   8   8   STA $28           ; Select $0D.
08:9A7A   8   8   LDA #$30
08:9A7C   8   8   TSB $11           ; Set the attribute mask $30.
08:9A7E   8   8   LDA #$18
08:9A80   8   8   STA $20
08:9A82   8   8   LDA #$EE
08:9A84   8   8   STA $21           ; Complete the word $EE18.
08:9A86   8   8   LDA #$06
08:9A88   8   8   STA $12
08:9A8A   8   8   LDA #$07
08:9A8C   8   8   JML $04B967       ; Tail to sequence initialization with seven.
```

### 08:9A90

Variant two, odd direction.

```asm
; Source    M   X   Instruction       Interpretation
08:9A90   8   8   LDA #$0F
08:9A92   8   8   STA $26           ; Set both contact bytes to 15.
08:9A94   8   8   STA $27
08:9A96   8   8   LDA #$02
08:9A98   8   8   STA $28
08:9A9A   8   8   LDA $3A
08:9A9C   8   8   BIT #$01          ; Test bit zero of +$3A before widening A.
08:9A9E   8   8   REP #$20
08:9AA0  16   8   BEQ $08:9ABC      ; Clear bit selects the alternate offset.
08:9AA2  16   8   LDA #$0018
08:9AA5  16   8   STA $37           ; Write $0018 across +$37 and +$38.
08:9AA7  16   8   LDA $05
08:9AA9  16   8   SEC
08:9AAA  16   8   SBC #$001C
08:9AAD  16   8   STA $05           ; Move X left 28.
08:9AAF  16   8   LDA $08
08:9AB1  16   8   CLC
08:9AB2  16   8   ADC #$0004
08:9AB5  16   8   STA $08           ; Move Y down four.
08:9AB7  16   8   LDA #$FC00
08:9ABA  16   8   BRA $08:9ACC      ; Carry speed -$0400 to the common stores.
```

### 08:9ABC

Variant two, even direction.

```asm
; Source    M   X   Instruction       Interpretation
08:9ABC  16   8   LDA #$0008
08:9ABF  16   8   STA $37           ; Write $0008 at +$37.
08:9AC1  16   8   LDA $05
08:9AC3  16   8   CLC
08:9AC4  16   8   ADC #$0018
08:9AC7  16   8   STA $05           ; Move X right 24, leaving Y alone.
08:9AC9  16   8   LDA #$0400        ; Choose +$0400.
```

### 08:9ACC

Variant two common setup.

```asm
; Source    M   X   Instruction       Interpretation
08:9ACC  16   8   STA $1A           ; Set signed X speed.
08:9ACE  16   8   STZ $1C           ; Zero Y speed.
08:9AD0  16   8   LDA #$EE22
08:9AD3  16   8   STA $20           ; Select $EE22.
08:9AD5  16   8   SEP #$20
08:9AD7   8   8   LDA #$1E
08:9AD9   8   8   STA $38           ; Replace the high byte of the preceding +$37 word with 30.
08:9ADB   8   8   LDA #$06
08:9ADD   8   8   STA $12
08:9ADF   8   8   LDA #$0B
08:9AE1   8   8   JML $04B967       ; Start sequence eleven.
```

### 08:9AE5

Phase six.

```asm
; Source    M   X   Instruction       Interpretation
08:9AE5   8   8   LDA $33
08:9AE7   8   8   BMI $08:9AED      ; Negative +$33 bypasses the countdown.
08:9AE9   8   8   DEC $30           ; Decrement +$30 as a byte, including wrap from zero.
08:9AEB   8   8   BNE $08:9AFB      ; Nonzero runs the active body without rewriting phase six.
08:9AED   8   8   JML $02DB3F       ; Otherwise tail to external service.
```

### 08:9AF1

Phase eight.

```asm
; Source    M   X   Instruction       Interpretation
08:9AF1   8   8   LDA #$02
08:9AF3   8   8   STA $01           ; Set phase two.
08:9AF5   8   8   BRA $08:9AFB      ; Enter active logic immediately.
```

### 08:9AF7

Phase ten.

```asm
; Source    M   X   Instruction       Interpretation
08:9AF7   8   8   JML $02DDF6       ; Delegate to the shared long target.
```

### 08:9AFB

Active precondition.

```asm
; Source    M   X   Instruction       Interpretation
08:9AFB   8   8   LDA $1F54
08:9AFE   8   8   CMP #$04
08:9B00   8   8   BNE $08:9B05      ; Only exact $04 at $1F54 selects the early exit.
08:9B02   8   8   STA $01           ; Store four as the next phase.
08:9B04   8   8   RTL               ; Return without calling the variant.
```

### 08:9B05

Active ordering.

```asm
; Source    M   X   Instruction       Interpretation
08:9B05   8   8   JSL $02D636       ; Service the current position first.
08:9B09   8   8   LDX $0B
08:9B0B   8   8   JSR ($9B16,X)     ; Invoke the variant as a local subroutine.
08:9B0E   8   8   JSL $04CB31       ; Run the common interaction service after it returns.
08:9B12   8   8   JML $04B94A       ; Tail to the common sequence step.
```

### 08:9B1C

Variant zero step table.

```asm
; Source    M   X   Instruction       Interpretation
08:9B1C   8   8   LDX $03
08:9B1E   8   8   JMP ($9B21,X)     ; The step is already a byte displacement.
```

### 08:9B2B

Variant zero step zero, horizontal flight.

```asm
; Source    M   X   Instruction       Interpretation
08:9B2B   8   8   JSL $02D7F3       ; Update X before terrain processing.
08:9B2F   8   8   JSL $04C0F7
08:9B33   8   8   LDA $2B
08:9B35   8   8   BIT #$03
08:9B37   8   8   BEQ $08:9B45      ; Without either low collision bit continue next tick.
08:9B39   8   8   STZ $26           ; On contact clear +$26 only.
08:9B3B   8   8   LDA #$0B
08:9B3D   8   8   JSL $04B967       ; Start sequence eleven.
08:9B41   8   8   LDA #$02
08:9B43   8   8   STA $03           ; Wait in step two.
08:9B45   8   8   RTS
```

### 08:9B46

Variant zero step two, split on the sequence marker.

```asm
; Source    M   X   Instruction       Interpretation
08:9B46   8   8   LDA $0F
08:9B48   8   8   BPL $08:9B78      ; Wait for a negative +$0F.
08:9B4A   8   8   REP #$20
08:9B4C  16   8   LDA $1A
08:9B4E  16   8   STA $1C           ; Transfer the X velocity word into Y velocity.
08:9B50  16   8   STZ $1A           ; Clear horizontal speed.
08:9B52  16   8   SEP #$20
08:9B54   8   8   LDA #$80
08:9B56   8   8   TSB $11           ; Set bit seven for the first child.
08:9B58   8   8   JSR $9C6C         ; Attempt the first spawn.
08:9B5B   8   8   REP #$20
08:9B5D  16   8   LDA $1C
08:9B5F  16   8   EOR #$FFFF
08:9B62  16   8   INC A
08:9B63  16   8   STA $1C           ; Negate the vertical velocity.
08:9B65  16   8   SEP #$20
08:9B67   8   8   LDA #$80
08:9B69   8   8   TRB $11           ; Clear bit seven for the second child.
08:9B6B   8   8   JSR $9C6C         ; Attempt the second spawn even if the first failed.
08:9B6E   8   8   LDA #$04
08:9B70   8   8   STA $01           ; Request cleanup of the current record regardless of success.
08:9B72   8   8   LDA #$4E
08:9B74   8   8   JSL $01802B
08:9B78   8   8   RTS
```

### 08:9B79

Variant zero step four, child initialization.

```asm
; Source    M   X   Instruction       Interpretation
08:9B79   8   8   SEP #$20
08:9B7B   8   8   LDA #$27
08:9B7D   8   8   STA $20
08:9B7F   8   8   LDA #$EE
08:9B81   8   8   STA $21           ; Finish installing $EE27.
08:9B83   8   8   LDA #$06
08:9B85   8   8   STA $26           ; Set both contact bytes to six.
08:9B87   8   8   STA $27
08:9B89   8   8   LDA #$0C
08:9B8B   8   8   JSL $04B967       ; Start sequence twelve.
08:9B8F   8   8   LDA #$06
08:9B91   8   8   STA $03           ; Select vertical flight.
08:9B93   8   8   RTS
```

### 08:9B94

Variant zero step six, vertical flight.

```asm
; Source    M   X   Instruction       Interpretation
08:9B94   8   8   JSL $02D812       ; Update Y first.
08:9B98   8   8   JSL $04C0F7
08:9B9C   8   8   LDA $2B
08:9B9E   8   8   BIT #$0C
08:9BA0   8   8   BEQ $08:9BAE      ; Continue until terrain flags include mask $0C.
08:9BA2   8   8   STZ $26           ; Clear +$26.
08:9BA4   8   8   LDA #$0B
08:9BA6   8   8   JSL $04B967       ; Start sequence eleven.
08:9BAA   8   8   LDA #$08
08:9BAC   8   8   STA $03           ; Wait in step eight.
08:9BAE   8   8   RTS
```

### 08:9BAF

Variant zero step eight.

```asm
; Source    M   X   Instruction       Interpretation
08:9BAF   8   8   LDA $0F
08:9BB1   8   8   BPL $08:9BB7      ; A nonnegative marker holds.
08:9BB3   8   8   LDA #$04
08:9BB5   8   8   STA $01           ; Otherwise select phase four.
08:9BB7   8   8   RTS
```

### 08:9BB8

Variant two switch.

```asm
; Source    M   X   Instruction       Interpretation
08:9BB8   8   8   LDX $03
08:9BBA   8   8   JMP ($9BBD,X)     ; Select delay, steering or final flight.
```

### 08:9BC3

Initial delay.

```asm
; Source    M   X   Instruction       Interpretation
08:9BC3   8   8   DEC $38           ; Decrement the initial 30.
08:9BC5   8   8   BNE $08:9BD3      ; Return until zero.
08:9BC7   8   8   LDA #$3C
08:9BC9   8   8   STA $38           ; Load 60.
08:9BCB   8   8   LDA #$02
08:9BCD   8   8   STA $39           ; Set the steering divider to two.
08:9BCF   8   8   LDA #$02
08:9BD1   8   8   STA $03           ; Select step two.
08:9BD3   8   8   RTS
```

### 08:9BD4

Steering interval.

```asm
; Source    M   X   Instruction       Interpretation
08:9BD4   8   8   JSL $02D78E       ; Move before checking the timer.
08:9BD8   8   8   DEC $38
08:9BDA   8   8   BPL $08:9BE1      ; Continue through a post-decrement value of zero.
08:9BDC   8   8   LDA #$04
08:9BDE   8   8   STA $03           ; The 61st movement decrements zero to $FF and selects step four.
08:9BE0   8   8   RTS
```

### 08:9BE1

Steer on alternate passes.

```asm
; Source    M   X   Instruction       Interpretation
08:9BE1   8   8   DEC $39
08:9BE3   8   8   BNE $08:9C06      ; Skip on the first tick of each pair.
08:9BE5   8   8   LDA #$02
08:9BE7   8   8   STA $39           ; Reload two.
08:9BE9   8   8   JSL $04D308       ; Obtain a target direction.
08:9BED   8   8   CMP $37
08:9BEF   8   8   BNE $08:9BF5      ; Unequal headings use the turn path.
08:9BF1   8   8   JSR $9CB8         ; Equal headings use the doubled vector.
08:9BF4   8   8   RTS
```

### 08:9BF5

Heading correction.

```asm
; Source    M   X   Instruction       Interpretation
08:9BF5   8   8   STA $0000         ; Save the target direction.
08:9BF8   8   8   LDA $37
08:9BFA   8   8   STA $0002         ; Save the current direction in a separate byte.
08:9BFD   8   8   JSL $02E11F       ; Resolve the turn.
08:9C01   8   8   STA $37           ; Keep the returned heading.
08:9C03   8   8   JSR $9CD0         ; Apply the other velocity scale.
08:9C06   8   8   RTS
```

### 08:9C07

Final flight.

```asm
; Source    M   X   Instruction       Interpretation
08:9C07   8   8   JSR $9CB8         ; Refresh the doubled vector.
08:9C0A   8   8   JSL $02D78E       ; Integrate the coordinates.
08:9C0E   8   8   LDA $0E
08:9C10   8   8   BNE $08:9C20      ; The +$0E check uses the pre-movement service result.
08:9C12   8   8   LDA $7FCD91
08:9C16   8   8   ORA $3A
08:9C18   8   8   STA $7FCD91       ; When zero, OR the side mask into $7F:CD91.
08:9C1C   8   8   LDA #$04
08:9C1E   8   8   STA $01           ; Select cleanup.
08:9C20   8   8   RTS
```

### 08:9C21

Variant four follows the producer.

```asm
; Source    M   X   Instruction       Interpretation
08:9C21   8   8   REP #$10
08:9C23   8  16   LDX $3E           ; Select its stored parent pointer.
08:9C25   8  16   LDA $0008,X       ; Read a byte through the word index.
08:9C28   8  16   STA $08           ; Replace only the low integer Y byte. The high byte remains local.
08:9C2A   8  16   SEP #$10
08:9C2C   8   8   LDX $03
08:9C2E   8   8   JMP ($9C31,X)     ; Dispatch on +$03.
```

### 08:9C37

Producer command gate.

```asm
; Source    M   X   Instruction       Interpretation
08:9C37   8   8   LDA $1F56
08:9C3A   8   8   CMP #$08
08:9C3C   8   8   BEQ $08:9C4D      ; Command eight selects the reusable branch.
08:9C3E   8   8   CMP #$0E
08:9C40   8   8   BNE $08:9C57      ; Ignore any remaining command except $0E.
08:9C42   8   8   LDA #$04
08:9C44   8   8   STA $03           ; On $0E select terminal step four.
08:9C46   8   8   LDA #$08
08:9C48   8   8   JSL $04B967       ; Start sequence eight.
08:9C4C   8   8   RTS
```

### 08:9C4D

Reusable branch.

```asm
; Source    M   X   Instruction       Interpretation
08:9C4D   8   8   LDA #$02
08:9C4F   8   8   STA $03           ; Select step two.
08:9C51   8   8   LDA #$09
08:9C53   8   8   JSL $04B967       ; Start sequence nine.
08:9C57   8   8   RTS               ; Also the no-command return.
```

### 08:9C58

Rearm.

```asm
; Source    M   X   Instruction       Interpretation
08:9C58   8   8   LDA $0F
08:9C5A   8   8   BPL $08:9C5E      ; Wait for a negative marker.
08:9C5C   8   8   STZ $03           ; Restore step zero.
08:9C5E   8   8   RTS
```

### 08:9C5F

Finish.

```asm
; Source    M   X   Instruction       Interpretation
08:9C5F   8   8   LDA $0F
08:9C61   8   8   BPL $08:9C67      ; Wait for a negative marker.
08:9C63   8   8   LDA #$04
08:9C65   8   8   STA $01           ; Select phase four.
08:9C67   8   8   RTS
```

### 08:9C68

Phase four.

```asm
; Source    M   X   Instruction       Interpretation
08:9C68   8   8   JML $02D933       ; Tail directly to projectile cleanup.
```

### 08:9C6C

Spawn a split child.

```asm
; Source    M   X   Instruction       Interpretation
08:9C6C   8   8   REP #$10
08:9C6E   8  16   JSL $02D8DE
08:9C72   8  16   BNE $08:9CB5      ; Failure skips every child write.
08:9C74   8  16   INC $0000,X
08:9C77   8  16   LDA #$1D
08:9C79   8  16   STA $000A,X       ; Select the same projectile $1D.
08:9C7C   8  16   LDA $28
08:9C7E   8  16   STA $0028,X       ; Copy the parent mode over the allocator default.
08:9C81   8  16   LDA $16
08:9C83   8  16   STA $0016,X
08:9C86   8  16   STZ $0018,X
08:9C89   8  16   LDA #$02
08:9C8B   8  16   STA $0001,X       ; Start directly in active phase two.
08:9C8E   8  16   LDA #$04
08:9C90   8  16   STA $0003,X       ; Begin at step four, bypassing the horizontal path.
08:9C93   8  16   STZ $000B,X       ; Explicitly set variant zero.
08:9C96   8  16   LDA $11
08:9C98   8  16   STA $0011,X       ; Copy the current attribute including the direction bit.
08:9C9B   8  16   REP #$20
08:9C9D  16  16   LDA $05
08:9C9F  16  16   STA $0005,X       ; Copy integer X and Y.
08:9CA2  16  16   LDA $08
08:9CA4  16  16   STA $0008,X
08:9CA7  16  16   LDA $1A
08:9CA9  16  16   STA $001A,X       ; Copy both velocity words.
08:9CAC  16  16   LDA $1C
08:9CAE  16  16   STA $001C,X
08:9CB1  16  16   TDC
08:9CB2  16  16   STA $003E,X       ; Store the spawning direct page at +$3E.
```

### 08:9CB5

Split return.

```asm
; Source    M   X   Instruction       Interpretation
08:9CB5  16  16   SEP #$30          ; Success and failure normalize both widths before returning.
08:9CB7   8   8   RTS
```

### 08:9CB8

Doubled direction vector.

```asm
; Source    M   X   Instruction       Interpretation
08:9CB8   8   8   SEP #$20
08:9CBA   8   8   LDA $37           ; Read only the heading byte.
08:9CBC   8   8   ASL A
08:9CBD   8   8   ASL A             ; Multiply by four in byte width for a pair of words.
08:9CBE   8   8   TAX
08:9CBF   8   8   REP #$20
08:9CC1  16   8   LDA $E18E,X
08:9CC4  16   8   ASL A
08:9CC5  16   8   STA $1A           ; Store twice the horizontal component.
08:9CC7  16   8   LDA $E190,X
08:9CCA  16   8   ASL A
08:9CCB  16   8   STA $1C           ; Store twice the vertical component.
08:9CCD  16   8   SEP #$20
08:9CCF   8   8   RTS
```

### 08:9CD0

Single-scale steering vector.

```asm
; Source    M   X   Instruction       Interpretation
08:9CD0   8   8   SEP #$20
08:9CD2   8   8   LDA $37           ; Read the corrected heading.
08:9CD4   8   8   ASL A
08:9CD5   8   8   ASL A             ; Select a four-byte entry.
08:9CD6   8   8   TAX
08:9CD7   8   8   REP #$20
08:9CD9  16   8   LDA $E18E,X
08:9CDC  16   8   STA $1A           ; Store X without doubling.
08:9CDE  16   8   LDA $E190,X
08:9CE1  16   8   STA $1C           ; Store Y without doubling.
08:9CE3  16   8   SEP #$20
08:9CE5   8   8   RTS
```

### 80:DC59

Ordinary projectile sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:DC59   8   8   REP #$20
80:DC5B  16   8   LDA #$1318        ; First slot is $1318.
80:DC5E  16   8   TCD               ; Set D before forcing byte registers.
80:DC5F  16   8   SEP #$30
80:DC61   8   8   LDA $00
80:DC63   8   8   BEQ $80:DC68      ; Empty records skip the controller.
80:DC65   8   8   JSR $DCA9         ; Snapshot and dispatch occupied records.
80:DC68   8   8   LDA $1F26
80:DC6B   8   8   BNE $80:DC96      ; Switch stride path when $1F26 becomes nonzero.
80:DC6D   8   8   REP #$21
80:DC6F  16   8   TDC
80:DC70  16   8   ADC #$0040        ; Advance $40.
80:DC73  16   8   CMP #$1518        ; End before $1518.
80:DC76  16   8   BCC $80:DC5E
80:DC78  16   8   SEP #$30
80:DC7A   8   8   RTS
```

### 80:DC7B

Restricted sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:DC7B   8   8   REP #$20
80:DC7D  16   8   LDA #$1318
80:DC80  16   8   TCD
80:DC81  16   8   SEP #$30
80:DC83   8   8   LDA $00
80:DC85   8   8   BEQ $80:DC96      ; Ignore empty records.
80:DC87   8   8   BPL $80:DC8E      ; Positive status bypasses the controller.
80:DC89   8   8   JSR $DCB3         ; Negative status invokes the dispatch without the position snapshot.
80:DC8C   8   8   BRA $80:DC96
```

### 80:DC8E

Restricted service and stride.

```asm
; Source    M   X   Instruction       Interpretation
80:DC8E   8   8   LDA $0E
80:DC90   8   8   BPL $80:DC96      ; A positive slot can reach the visibility helper if +$0E is negative.
80:DC92   8   8   JSL $02D636
80:DC96   8   8   LDA $1F26
80:DC99   8   8   BEQ $80:DC68      ; Recheck the mode before choosing the next scan body.
80:DC9B   8   8   REP #$21
80:DC9D  16   8   TDC
80:DC9E  16   8   ADC #$0040
80:DCA1  16   8   CMP #$1518
80:DCA4  16   8   BCC $80:DC80      ; Continue with the next of eight records.
80:DCA6  16   8   SEP #$30
80:DCA8   8   8   RTS
```

### 80:DCA9

Regular scan snapshots.

```asm
; Source    M   X   Instruction       Interpretation
80:DCA9   8   8   REP #$20
80:DCAB  16   8   LDA $05
80:DCAD  16   8   STA $22           ; Save X at +$22.
80:DCAF  16   8   LDA $08
80:DCB1  16   8   STA $24           ; Save Y at +$24.
80:DCB3  16   8   SEP #$20          ; The restricted scan enters here without refreshing these words.
80:DCB5   8   8   LDA #$80
80:DCB7   8   8   TRB $0E           ; Clear bit seven before the ID dispatch.
```

### 80:DCB9

Byte-indexed dispatcher for this pool.

```asm
; Source    M   X   Instruction       Interpretation
80:DCB9   8   8   LDA $0A           ; Read the slot-local selector.
80:DCBB   8   8   ASL A             ; Double the byte ID for a two-byte program-bank table.
80:DCBC   8   8   TAX
80:DCBD   8   8   JMP ($F8D8,X)     ; Dispatch using a word in bank $80 at $F8D8 plus this displacement.
```

### 80:DD20

Enemy dispatch in its own directory.

```asm
; Source    M   X   Instruction       Interpretation
80:DD20   8   8   LDA $0A           ; Read the owner ID.
80:DD22   8   8   ASL A
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Use twice that ID as a program-bank word offset.
```

### 80:F9CA

Program-bank bridge for the assigned selector.

```asm
; Source    M   X   Instruction       Interpretation
80:F9CA   8   8   JSL $089A28       ; Call the long handler with the corresponding slot selected by D.
80:F9CE   8   8   RTS               ; Return through the original short frame.
```

### 80:FC60

Introduction bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FC60   8   8   JSL $078AA3       ; Call enemy $45.
80:FC64   8   8   RTS               ; Return to the enemy sweep.
```

### 80:FCD8

Godkarmachine owner bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FCD8   8   8   JSL $058E14       ; Call the owner.
80:FCDC   8   8   RTS               ; Unwind the short return.
```

## Sources

- `EnemyExtractor/README.md`
- `docs/parity/native-code/x3/x3-gravity-beetle.md`
- `docs/parity/native-code/x3/x3-blast-hornet.md`
- `docs/parity/native-code/x3/x3-actor-hamma-hamma.md`
- `docs/bosses/encounters/X3-Godkarmachine.md`
- `XSharp.Bosses.X3/GodkarmachineShot.cs`
- `XSharp.Bosses.X3/Godkarmachine.cs`
- `XSharp.Bosses.X3/Controllers/GodkarmachineControl.cs`

## Open questions

- XSharp fires Up before Down. The original copies negative X speed to vertical speed for the first attempt, which increases screen Y, then negates it for the second. The survivor with one free slot is a useful comparison case.
- GodkarmachineShot.OnThink checks its window before variant handling. The original completion mask write occurs only in final orb flight. A partial or failed pair leaves no local retry at $05:91F4. Global interventions and actual reachability under pool pressure remain untested.
- The introduction, unrelated owner actions, external phase handlers, collision responses and full script processing are outside this slice. Static review cannot establish rendered or gameplay parity.

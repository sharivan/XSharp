# X3 — Event $51 patrol, attack branches and timed room companion

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. The local catalog identifies $51 as REX-2000. The single default type-3 placement in stage $0A is record 45, subtype 0, flags 4, at (2688,672) in 10.xlevel. Initialization replaces the integer coordinates with camera X + 288 and Y + 160. The 32 HP body patrols at half a pixel per dispatch and selects different attack sequences according to player X. A separate $3E actor with 48 HP requests three timed records. Each writes the same $1F58 byte, independently counting down from nine in intervals of 300 active calls. Values below four suspend body actions and pose advance. Value two forces defeat on the zero weapon-result path, even with positive body HP. Small effect $29 and projectile $29 use different tables, slots and owner links. No dedicated $51 binding was found in the reviewed X3 module and roster. The $30 movement mask is sampled before advancing the current animation. The approach and patrol use $3C:CD75 (headerless offset $1E4D75). The stage $0A marker at $3C:F34A (file $1E734A) is admitted by the original reader in the controlled enemy sweep below.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Enemy $51 direct page | +$01 | 1 | Primary routine byte offset. | `3C:CA25`, `3C:CA7B`, `3C:CAF5`, `3C:CB76` |
| Enemy $51 direct page | +$02 | 1 | Entrance or combat action offset according to the primary routine. | `3C:CA36`, `3C:CB42`, `3C:CBF9`, `3C:CCC1` |
| Enemy $51 direct page | +$03 | 1 | Patrol or attack substate, even byte offsets. | `3C:CBA5`, `3C:CC08`, `3C:CC43`, `3C:CC4A` |
| Enemy $51 direct page | +$05 | 2 | Integer X in pixels. Initial placement is replaced on setup. | `3C:CA58`, `3C:CABE`, `3C:CBDD`, `3C:CBE8`, `3C:CC37` |
| Enemy $51 direct page | +$08 | 2 | Integer Y overwritten relative to camera Y. | `3C:CA61` |
| Enemy $51 direct page | +$0B | 1 | Parameter copied to the horizontal child then masked to six bits after successful allocation. | `3C:CDF2`, `3C:CDF9` |
| Enemy $51 direct page | +$0F | 1 | Bits 4 and 5 feed movement feedback. Bit 6 admits a shot. Bit 7 marks completion. | `3C:CC1D`, `3C:CC2E`, `3C:CC72`, `3C:CD75` |
| Enemy $51 direct page | +$1A | 2 | Signed X velocity in 1/256 pixel per update. Patrol changes only its high byte. | `3C:CA86`, `3C:CA8A`, `3C:CBBC`, `3C:CBC7` |
| Enemy $51 direct page | +$27 | 1 | Body HP. Common initialization reads 32 from the $51 row. | `3C:CB56` |
| Enemy $51 direct page | +$28 | 1 | Live receiver byte. The original row is 2, the protected row is 1. | `3C:CA6E`, `3C:CB6C` |
| Enemy $51 direct page | +$36 | 1 | Prior masked movement marker. | `3C:CAA7`, `3C:CD79`, `3C:CD93` |
| Enemy $51 direct page | +$37 | 1 | Flash countdown seeded to 60 on a surviving positive result. | `3C:CA7D`, `3C:CB68` |
| Enemy $51 direct page | +$39 | 1 | Reused budget for four cycles, 120 timed calls or 120 defeat counts. | `3C:CC3F`, `3C:CC4E`, `3C:CC6A`, `3C:CCE3`, `3C:CCFF`, `3C:CD09` |
| Enemy $51 direct page | +$3B | 1 | Direction 0 or 1 during patrol. Even defeat table index after reset. | `3C:CAC8`, `3C:CBF5`, `3C:CCEC`, `3C:CCFB`, `3C:CD38` |
| Enemy $51 direct page | +$3C | 1 | Attempt latch. It remains set after allocation failure until cleared by the state logic. | `3C:CC19`, `3C:CC2C`, `3C:CC78`, `3C:CC87`, `3C:CCE1` |
| Low WRAM | $1E70 | 2 | Right camera bound. Combat writes $0A60 and release adds $0100 to the saved value. | `3C:CA4A`, `3C:CB2B`, `3C:CB30`, `3C:CD68` |
| Low WRAM | $1F54 | 3 | Primary, action and substate mirrors, one byte each. The effect and steering projectile watch the primary byte. | `3C:CB84`, `3C:CB89`, `3C:CB8E`, `01:D3A0`, `08:B686` |
| Low WRAM | $1F58 | 1 | Shared room phase. Each timer publishes its own countdown here. | `3C:CB3B`, `3C:CB4F`, `3C:CB95`, `3C:B3CD`, `3C:B4B9`, `01:D3A7` |
| Low WRAM | $1F5F | 1 | Bit 0 belongs to the encounter. The companion checks bit 1 independently. | `3C:CA81`, `3C:CD3C`, `3C:B399`, `3C:B474` |
| Low WRAM | $1FB2 | 1 | Bit 6 selects both the alternate introduction and the delayed release path. | `3C:CAD8`, `3C:CD44` |
| Enemy $3E direct page | +$27 | 1 | Root HP explicitly overwritten with 48. | `3C:B38F` |
| Enemy $3E direct page | +$34 | 2 | Word interval in active timer calls. Initial and reload value 300. | `3C:B3EC`, `3C:B496`, `3C:B49D` |
| Enemy $3E direct page | +$36 | 1 | Remaining stages initially nine. Zero retires without publishing. | `3C:B3CB`, `3C:B4B3`, `3C:B4B7` |
| Enemy $3E direct page | +$3E | 2 | Child points to controlling $3E. Parent points to the most recently allocated child. | `3C:B4E9`, `3C:B4EC`, `3C:B484` |
| Effect $29 direct page | +$1E | 2 | Parent direct-page address used to follow the boss. | `3C:CDDE`, `01:D3B0` |
| Projectile $29 direct page | +$36 | 2 | Owner address used to place both projectile modes. | `3C:CE2F`, `08:B637`, `08:B6C2` |
| Projectile $29 direct page | +$38 | 1 | Steering countdown, initially 30 then 4 or 16. | `08:B6DF`, `08:B739`, `08:B741`, `08:B74D` |
| Projectile $29 direct page | +$39 | 1 | Steering decision budget rather than elapsed frames. | `08:B6E3`, `08:B735`, `08:B73D` |
| Projectile $29 direct page | +$3A | 1 | Mode 0 or 2. Already scaled for a table of words. | `3C:CDFB`, `3C:CE0E`, `08:B5F2` |
| Projectile $29 direct page | +$3B | 1 | Direction modulo 32. | `08:B6AF`, `08:B70C`, `08:B75D` |
| Bank $7F | $CD98 | 4 | Saved left and right camera bound words. | `3C:CA46`, `3C:CA4D`, `3C:CD60` |
| Enemy data bank $06 | $C6C5 | 6 | Three word X coordinates at stride two, indexed by variant minus one. | `3C:B3DF` |
| Enemy data bank $06 | $E18E | 128 | Signed X and positive-up Y speed pairs, four bytes per direction for 32 indices. | `08:B6B6`, `08:B6BB`, `08:B764`, `08:B769` |
| Enemy $51 direct page | +$13 | 1 | Animation budget. The approach starts at eight. The combat tail advances only for $1F58 at least four. | `3C:CAAB`, `3C:CAD4`, `3C:CB9A`, `3C:CB9C` |
| Low WRAM | $09D3 | 1 | Even ring position consumed by $01:802B. The isolated control starts at $1E and wraps to zero on a command. | `3C:CD8B`, `3C:B4A9` |
| Low WRAM | $09DD | 2 | Unsigned player X after the solid contact call. A supplied equal X can move left first. | `3C:CB37`, `3C:CC34`, `3C:CC37` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FAD1` | `9C FC` | `80` | `80:FC9C` | `80:DD24` | Twice ID or variant $51 in the program-bank word table at $80FA2F. |
| `80:FAAB` | `3D FC` | `80` | `80:FC3D` | `80:DD24` | Twice ID or variant $3E in the program-bank word table at $80FA2F. |
| `3C:CA2A` | `36 CA` | `3C` | `3C:CA36` | `3C:CA27` | Byte offset $00 in the program-bank word table at $3CCA2A. |
| `3C:CA2C` | `21 CB` | `3C` | `3C:CB21` | `3C:CA27` | Byte offset $02 in the program-bank word table at $3CCA2A. |
| `3C:CA2E` | `EC CC` | `3C` | `3C:CCEC` | `3C:CA27` | Byte offset $04 in the program-bank word table at $3CCA2A. |
| `3C:CA30` | `00 CB` | `3C` | `3C:CB00` | `3C:CA27` | Byte offset $06 in the program-bank word table at $3CCA2A. |
| `3C:CA32` | `0E CB` | `3C` | `3C:CB0E` | `3C:CA27` | Byte offset $08 in the program-bank word table at $3CCA2A. |
| `3C:CA34` | `14 CB` | `3C` | `3C:CB14` | `3C:CA27` | Byte offset $0A in the program-bank word table at $3CCA2A. |
| `3C:CA3B` | `41 CA` | `3C` | `3C:CA41` | `3C:CA38` | Byte offset $00 in the program-bank word table at $3CCA3B. |
| `3C:CA3D` | `AF CA` | `3C` | `3C:CAAF` | `3C:CA38` | Byte offset $02 in the program-bank word table at $3CCA3B. |
| `3C:CA3F` | `D8 CA` | `3C` | `3C:CAD8` | `3C:CA38` | Byte offset $04 in the program-bank word table at $3CCA3B. |
| `3C:CBA1` | `A5 CB` | `3C` | `3C:CBA5` | `3C:CB44` | Byte offset $00 in the program-bank word table at $3CCBA1. |
| `3C:CBA3` | `08 CC` | `3C` | `3C:CC08` | `3C:CB44` | Byte offset $02 in the program-bank word table at $3CCBA1. |
| `3C:CBAA` | `AE CB` | `3C` | `3C:CBAE` | `3C:CBA7` | Byte offset $00 in the program-bank word table at $3CCBAA. |
| `3C:CBAC` | `D0 CB` | `3C` | `3C:CBD0` | `3C:CBA7` | Byte offset $02 in the program-bank word table at $3CCBAA. |
| `3C:CC0D` | `19 CC` | `3C` | `3C:CC19` | `3C:CC0A` | Byte offset $00 in the program-bank word table at $3CCC0D. |
| `3C:CC0F` | `59 CC` | `3C` | `3C:CC59` | `3C:CC0A` | Byte offset $02 in the program-bank word table at $3CCC0D. |
| `3C:CC11` | `6A CC` | `3C` | `3C:CC6A` | `3C:CC0A` | Byte offset $04 in the program-bank word table at $3CCC0D. |
| `3C:CC13` | `97 CC` | `3C` | `3C:CC97` | `3C:CC0A` | Byte offset $06 in the program-bank word table at $3CCC0D. |
| `3C:CC15` | `A8 CC` | `3C` | `3C:CCA8` | `3C:CC0A` | Byte offset $08 in the program-bank word table at $3CCC0D. |
| `3C:CC17` | `C8 CC` | `3C` | `3C:CCC8` | `3C:CC0A` | Byte offset $0A in the program-bank word table at $3CCC0D. |
| `3C:CCF1` | `F9 CC` | `3C` | `3C:CCF9` | `3C:CCEE` | Byte offset $00 in the program-bank word table at $3CCCF1. |
| `3C:CCF3` | `09 CD` | `3C` | `3C:CD09` | `3C:CCEE` | Byte offset $02 in the program-bank word table at $3CCCF1. |
| `3C:CCF5` | `3F CD` | `3C` | `3C:CD3F` | `3C:CCEE` | Byte offset $04 in the program-bank word table at $3CCCF1. |
| `3C:CCF7` | `58 CD` | `3C` | `3C:CD58` | `3C:CCEE` | Byte offset $06 in the program-bank word table at $3CCCF1. |
| `3C:B35D` | `69 B3` | `3C` | `3C:B369` | `3C:B359` | Byte offset $00 in the program-bank word table at $3CB35D. |
| `3C:B35F` | `06 B4` | `3C` | `3C:B406` | `3C:B359` | Byte offset $02 in the program-bank word table at $3CB35D. |
| `3C:B361` | `36 B4` | `3C` | `3C:B436` | `3C:B359` | Byte offset $04 in the program-bank word table at $3CB35D. |
| `3C:B37F` | `87 B3` | `3C` | `3C:B387` | `3C:B37B` | Twice ID or variant $00 in the program-bank word table at $3CB37F. |
| `3C:B381` | `C5 B3` | `3C` | `3C:B3C5` | `3C:B37B` | Twice ID or variant $01 in the program-bank word table at $3CB37F. |
| `3C:B383` | `C5 B3` | `3C` | `3C:B3C5` | `3C:B37B` | Twice ID or variant $02 in the program-bank word table at $3CB37F. |
| `3C:B385` | `C5 B3` | `3C` | `3C:B3C5` | `3C:B37B` | Twice ID or variant $03 in the program-bank word table at $3CB37F. |
| `3C:B432` | `68 B4` | `3C` | `3C:B468` | `3C:B410` | Byte offset $00 in the program-bank word table at $3CB432. |
| `3C:B434` | `82 B4` | `3C` | `3C:B482` | `3C:B410` | Byte offset $02 in the program-bank word table at $3CB432. |
| `80:F579` | `72 F6` | `80` | `80:F672` | `80:DB1B` | Twice ID or variant $29 in the program-bank word table at $80F527. |
| `01:D38C` | `90 D3` | `01` | `01:D390` | `01:D389` | Byte offset $00 in the program-bank word table at $01D38C. |
| `01:D38E` | `A0 D3` | `01` | `01:D3A0` | `01:D389` | Byte offset $02 in the program-bank word table at $01D38C. |
| `80:F92A` | `06 FA` | `80` | `80:FA06` | `80:DCBD` | Twice ID or variant $29 in the program-bank word table at $80F8D8. |
| `08:B5F7` | `FB B5` | `08` | `08:B5FB` | `08:B5F4` | Byte offset $00 in the program-bank word table at $08B5F7. |
| `08:B5F9` | `86 B6` | `08` | `08:B686` | `08:B5F4` | Byte offset $02 in the program-bank word table at $08B5F7. |
| `08:B600` | `2B B6` | `08` | `08:B62B` | `08:B5FD` | Byte offset $00 in the program-bank word table at $08B600. |
| `08:B602` | `67 B6` | `08` | `08:B667` | `08:B5FD` | Byte offset $02 in the program-bank word table at $08B600. |
| `08:B604` | `7F B6` | `08` | `08:B67F` | `08:B5FD` | Byte offset $04 in the program-bank word table at $08B600. |
| `08:B695` | `A1 B6` | `08` | `08:B6A1` | `08:B692` | Byte offset $00 in the program-bank word table at $08B695. |
| `08:B697` | `01 B7` | `08` | `08:B701` | `08:B692` | Byte offset $02 in the program-bank word table at $08B695. |
| `08:B699` | `AC B7` | `08` | `08:B7AC` | `08:B692` | Byte offset $04 in the program-bank word table at $08B695. |
| `80:FC9D` | `25 CA 3C` | encoded | `3C:CA25` | `80:FC9C` | Direct JSL into the reviewed controller or helper. |
| `80:FC3E` | `57 B3 3C` | encoded | `3C:B357` | `80:FC3D` | Direct JSL into the reviewed controller or helper. |
| `80:F673` | `87 D3 01` | encoded | `01:D387` | `80:F672` | Direct JSL into the reviewed controller or helper. |
| `80:FA07` | `F2 B5 08` | encoded | `08:B5F2` | `80:FA06` | Direct JSL into the reviewed controller or helper. |
| `3C:CA9B` | `96 CD` | `3C` | `3C:CD96` | `3C:CA9A` | Direct JSR into the reviewed controller or helper. |
| `3C:CA9E` | `35 CE` | `3C` | `3C:CE35` | `3C:CA9D` | Direct JSR into the reviewed controller or helper. |
| `3C:CC2A` | `01 CE` | `3C` | `3C:CE01` | `3C:CC29` | Direct JSR into the reviewed controller or helper. |
| `3C:CC81` | `E4 CD` | `3C` | `3C:CDE4` | `3C:CC80` | Direct JMP into the reviewed controller or helper. |
| `3C:CDEA` | `DE D8 02` | encoded | `02:D8DE` | `3C:CDE9` | Direct JSL into the reviewed controller or helper. |
| `3C:CE0A` | `13 CE` | `3C` | `3C:CE13` | `3C:CE09` | Direct JSR into the reviewed controller or helper. |
| `3C:CE38` | `A7 D8 02` | encoded | `02:D8A7` | `3C:CE37` | Direct JSL into the reviewed controller or helper. |
| `3C:B3B8` | `D2 B4` | `3C` | `3C:B4D2` | `3C:B3B7` | Direct JSR into the reviewed controller or helper. |
| `3C:B3BD` | `D2 B4` | `3C` | `3C:B4D2` | `3C:B3BC` | Direct JSR into the reviewed controller or helper. |
| `3C:B3C2` | `D2 B4` | `3C` | `3C:B4D2` | `3C:B3C1` | Direct JSR into the reviewed controller or helper. |
| `3C:B4A2` | `F1 B4` | `3C` | `3C:B4F1` | `3C:B4A1` | Direct JSR into the reviewed controller or helper. |
| `3C:CAB4` | `75 CD` | `3C` | `3C:CD75` | `3C:CAB3` | Approach feedback before checking camera X. |
| `3C:CBD5` | `75 CD` | `3C` | `3C:CD75` | `3C:CBD4` | Patrol feedback before testing the turn boundary. |
| `3C:CD8C` | `2B 80 01` | encoded | `01:802B` | `3C:CD8B` | CPU ring request with zero argument. No device consumption is assumed. |
| `3C:CC26` | `2B 80 01` | encoded | `01:802B` | `3C:CC25` | CPU ring request with zero argument. No device consumption is assumed. |
| `3C:CC7D` | `2B 80 01` | encoded | `01:802B` | `3C:CC7C` | CPU ring request with zero argument. No device consumption is assumed. |
| `3C:CCB5` | `2B 80 01` | encoded | `01:802B` | `3C:CCB4` | CPU ring request with zero argument. No device consumption is assumed. |
| `3C:CCD5` | `2B 80 01` | encoded | `01:802B` | `3C:CCD4` | CPU ring request with zero argument. No device consumption is assumed. |
| `3C:B4AA` | `2B 80 01` | encoded | `01:802B` | `3C:B4A9` | CPU ring request with zero argument. No device consumption is assumed. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:C6C5` | `0346C5` | `3C:B3DF` | 3 | 2 | 2 | 6 | Y is twice child parameter minus two. The timer origins are X=2656, 2816 and 2976 in parameter order. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DD20

Dispatch the byte enemy ID in the program bank. The ordinary slot loop uses byte indices and $80:DD1A selects byte A.

```asm
; Source    M   X   Instruction       Interpretation
80:DD20   8   8   LDA $0A
80:DD22   8   8   ASL A             ; Double $51 for the word offset $A2.
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Read the word at $80:FAD1 and enter $80:FC9C.
```

### 80:FC9C

Enemy $51 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FC9C   8   8   JSL $3CCA25       ; Long call into bank $3C with D still pointing to the enemy record.
80:FCA0   8   8   RTS
```

### 3C:CA25

Select one of the six primary offsets.

```asm
; Source    M   X   Instruction       Interpretation
3C:CA25   8   8   LDX $01           ; Load the routine byte.
3C:CA27   8   8   JMP ($CA2A,X)     ; The table includes entrance, active, defeat and three special modes. There is no local bounds test.
```

### 3C:CA36

Dispatch the entrance.

```asm
; Source    M   X   Instruction       Interpretation
3C:CA36   8   8   LDX $02
3C:CA38   8   8   JMP ($CA3B,X)     ; Offsets 0, 2 and 4 select setup, approach and handoff.
```

### 3C:CA41

Save room bounds and overwrite the placement coordinates.

```asm
; Source    M   X   Instruction       Interpretation
3C:CA41   8   8   REP #$20
3C:CA43  16   8   LDA $1E6E
3C:CA46  16   8   STA $7FCD98       ; Save the left bound in bank $7F.
3C:CA4A  16   8   LDA $1E70
3C:CA4D  16   8   STA $7FCD9A       ; Save the right bound independently.
3C:CA51  16   8   LDA #$0120
3C:CA54  16   8   CLC
3C:CA55  16   8   ADC $1E5D
3C:CA58  16   8   STA $05           ; Start at current camera X plus 288 pixels.
3C:CA5A  16   8   LDA #$00A0
3C:CA5D  16   8   CLC
3C:CA5E  16   8   ADC $1E60
3C:CA61  16   8   STA $08           ; Start at camera Y plus 160.
3C:CA63  16   8   LDA #$EA83
3C:CA66  16   8   STA $20           ; Install the $EA83 contact record before common initialization.
3C:CA68  16   8   SEP #$20
3C:CA6A   8   8   JSL $02E15C       ; The common five-byte table at $86:E28E selects $86:E41E for $51. Its contact, HP and receiver bytes are 8, 32 and 2.
3C:CA6E   8   8   LDA $28
3C:CA70   8   8   STA $1F57         ; Save the normal receiver in the shared flash slot.
3C:CA73   8   8   LDA #$06
3C:CA75   8   8   STA $12
3C:CA77   8   8   LDA #$02
3C:CA79   8   8   STA $02           ; Next entrance substate is approach.
3C:CA7B   8   8   STZ $01           ; Restore primary offset 0 after common initialization.
3C:CA7D   8   8   STZ $37           ; No initial flash.
3C:CA7F   8   8   LDA #$01
3C:CA81   8   8   TSB $1F5F         ; Set room flag bit 0.
3C:CA84   8   8   LDA #$80
3C:CA86   8   8   STA $1A           ; Set low speed byte $80. The following $FF high byte makes -128 subpixels per call.
3C:CA88   8   8   LDA #$FF
3C:CA8A   8   8   STA $1B
3C:CA8C   8   8   LDA #$29
3C:CA8E   8   8   STA $11
3C:CA90   8   8   STA $38           ; Save the same attributes in +$38 for restoration.
3C:CA92   8   8   JSL $02E13F
3C:CA96   8   8   JSL $04D1CA       ; Invoke the player-control gate.
3C:CA9A   8   8   JSR $CD96         ; Try a linked small effect before requesting the room actor.
3C:CA9D   8   8   JSR $CE35         ; Attempt a separate enemy $3E, variant zero.
3C:CAA0   8   8   LDA #$01
3C:CAA2   8   8   TSB $1F5F         ; Reassert bit 0 after the calls.
3C:CAA5   8   8   LDA #$10
3C:CAA7   8   8   STA $36           ; Seed the movement marker cache with $10.
3C:CAA9   8   8   LDA #$00
3C:CAAB   8   8   JML $04B967       ; Tail-select pose zero.
```

### 3C:CAAF

Move left until integer X reaches the current camera center.

```asm
; Source    M   X   Instruction       Interpretation
3C:CAAF   8   8   JSL $02D7F3       ; Add signed horizontal speed to the fixed-point position.
3C:CAB3   8   8   JSR $CD75         ; Compare the current pose marker with the previous one.
3C:CAB6   8   8   REP #$21          ; Widen A and clear carry.
3C:CAB8  16   8   LDA $1E5D
3C:CABB  16   8   ADC #$0080
3C:CABE  16   8   CMP $05           ; Compare camera X plus 128 against the new integer position.
3C:CAC0  16   8   SEP #$20
3C:CAC2   8   8   BCC $3C:CAD0      ; A larger actor X keeps the approach active. Equality ends it.
3C:CAC4   8   8   LDA #$04
3C:CAC6   8   8   STA $02           ; Select handoff.
3C:CAC8   8   8   STZ $3B           ; Clear the patrol direction flag.
3C:CACA   8   8   LDA #$16
3C:CACC   8   8   JSL $04B967       ; Select pose $16.
3C:CAD0   8   8   JSL $02D636       ; Submit the current position.
3C:CAD4   8   8   JML $04B94A       ; Advance the pose.
```

### 3C:CAD8

Choose the ordinary setup handoff.

```asm
; Source    M   X   Instruction       Interpretation
3C:CAD8   8   8   LDA $1FB2
3C:CADB   8   8   BIT #$40
3C:CADD   8   8   BNE $3C:CAEF      ; Bit 6 set skips the ordinary request.
3C:CADF   8   8   LDA #$0C
3C:CAE1   8   8   JSL $04DC97       ; Request setup $0C through the shared service.
3C:CAE5   8   8   REP #$20
3C:CAE7  16   8   TDC
3C:CAE8  16   8   STA $0CD4         ; Store the body direct-page address as a word.
3C:CAEB  16   8   SEP #$20
3C:CAED   8   8   BRA $3C:CAF3      ; Join combat entry.
```

### 3C:CAEF

Alternate handoff and common combat entry.

```asm
; Source    M   X   Instruction       Interpretation
3C:CAEF   8   8   JSL $04D1EF       ; Run the paired player-control helper.
3C:CAF3   8   8   LDA #$02
3C:CAF5   8   8   STA $01           ; Set primary routine 2.
3C:CAF7   8   8   STA $1F54         ; Publish the same value at $1F54.
3C:CAFA   8   8   STZ $02           ; Start the patrol at action and substate zero.
3C:CAFC   8   8   STZ $03
3C:CAFE   8   8   BRA $3C:CAD0      ; Reuse the submission and pose tail.
```

### 3C:CB00

Timed special mode.

```asm
; Source    M   X   Instruction       Interpretation
3C:CB00   8   8   LDA $33
3C:CB02   8   8   BMI $3C:CB08      ; Negative +$33 bypasses the countdown.
3C:CB04   8   8   DEC $30
3C:CB06   8   8   BNE $3C:CB21      ; Nonzero remaining time rejoins the ordinary combat path.
3C:CB08   8   8   JSL $02DB3F       ; Invoke the special handler at expiry.
3C:CB0C   8   8   BRA $3C:CB18      ; Inspect its resulting primary state.
```

### 3C:CB0E

Resume combat.

```asm
; Source    M   X   Instruction       Interpretation
3C:CB0E   8   8   LDA #$02
3C:CB10   8   8   STA $01           ; Restore primary offset 2.
3C:CB12   8   8   BRA $3C:CB21      ; Fall into the shared combat update.
```

### 3C:CB14

Alternate special mode.

```asm
; Source    M   X   Instruction       Interpretation
3C:CB14   8   8   JSL $02DDFE       ; Run the linked-object service.
3C:CB18   8   8   LDA $01
3C:CB1A   8   8   CMP #$04
3C:CB1C   8   8   BNE $3C:CB21      ; Continue combat unless the handler selected defeat.
3C:CB1E   8   8   JMP $CB74         ; Enter the same defeat transition used after a lethal hit.
```

### 3C:CB21

Gate action dispatch separately from weapon and body contact.

```asm
; Source    M   X   Instruction       Interpretation
3C:CB21   8   8   JSL $04D8D5       ; Apply the common pre-scan gate.
3C:CB25   8   8   JSL $02DF64       ; Process flash expiry before the action. The shared helper restores +$28 from $1F57 on the final count.
3C:CB29   8   8   LDA #$60
3C:CB2B   8   8   STA $1E70         ; Set the camera right bound low byte.
3C:CB2E   8   8   LDA #$0A
3C:CB30   8   8   STA $1E71         ; Complete the right bound $0A60.
3C:CB33   8   8   LDA #$80
3C:CB35   8   8   STA $2C           ; Set the local interaction byte to $80.
3C:CB37   8   8   JSL $04BFAE       ; Invoke the player overlap helper.
3C:CB3B   8   8   LDA $1F58
3C:CB3E   8   8   CMP #$04
3C:CB40   8   8   BCC $3C:CB47      ; Values 0 through 3 skip action dispatch but still scan weapons.
3C:CB42   8   8   LDX $02
3C:CB44   8   8   JSR ($CBA1,X)     ; Dispatch patrol or attack by the even action offset.
3C:CB47   8   8   JSL $04CB74       ; Scan weapons after an eligible action.
3C:CB4B   8   8   BMI $3C:CB74      ; Negative result enters defeat.
3C:CB4D   8   8   BNE $3C:CB60      ; Positive result starts flash and bypasses the timed defeat check.
3C:CB4F   8   8   LDA $1F58
3C:CB52   8   8   CMP #$02
3C:CB54   8   8   BEQ $3C:CB74      ; A zero result with $1F58 equal to 2 enters defeat without checking HP.
3C:CB56   8   8   LDA $27
3C:CB58   8   8   BEQ $3C:CB74      ; A zero HP byte is a second defeat route.
3C:CB5A   8   8   JSL $04CB31       ; Otherwise test player contact.
3C:CB5E   8   8   BRA $3C:CB82      ; Publish the final state.
```

### 3C:CB62

Nonlethal feedback.

```asm
; Source    M   X   Instruction       Interpretation
3C:CB62   8   8   JSL $018000
3C:CB66   8   8   LDA #$3C
3C:CB68   8   8   STA $37           ; Start a 60-call flash countdown after this call already processed expiry.
3C:CB6A   8   8   LDA #$01
3C:CB6C   8   8   STA $28           ; Select protected receiver 1.
3C:CB6E   8   8   LDA #$0E
3C:CB70   8   8   TRB $11           ; Clear live attribute bits 1 through 3.
3C:CB72   8   8   BRA $3C:CB82      ; Skip the ordinary body contact test.
```

### 3C:CB74

Clear the defeat selectors and publish the resulting state.

```asm
; Source    M   X   Instruction       Interpretation
3C:CB74   8   8   LDA #$04
3C:CB76   8   8   STA $01           ; Set primary offset 4.
3C:CB78   8   8   STZ $02           ; Clear action and substate.
3C:CB7A   8   8   STZ $03
3C:CB7C   8   8   STZ $3B           ; Reuse the direction byte as defeat offset zero.
3C:CB7E   8   8   JSL $04D1CA       ; Invoke the player-control gate.
3C:CB82   8   8   LDA $01
3C:CB84   8   8   STA $1F54         ; Publish primary routine.
3C:CB87   8   8   LDA $02
3C:CB89   8   8   STA $1F55         ; Publish action.
3C:CB8C   8   8   LDA $03
3C:CB8E   8   8   STA $1F56         ; Publish substate.
3C:CB91   8   8   JSL $02D636       ; Submit before testing the shared phase again.
3C:CB95   8   8   LDA $1F58
3C:CB98   8   8   CMP #$04
3C:CB9A   8   8   BCC $3C:CBA0      ; Values below four skip pose advance too.
3C:CB9C   8   8   JML $04B94A       ; Otherwise advance through the common tail.
```

### 3C:CBA0

Suppressed pose exit.

```asm
; Source    M   X   Instruction       Interpretation
3C:CBA0   8   8   RTL               ; Return to the enemy bridge.
```

### 3C:CBA5

Select patrol setup or movement.

```asm
; Source    M   X   Instruction       Interpretation
3C:CBA5   8   8   LDX $03
3C:CBA7   8   8   JMP ($CBAA,X)     ; Two local entries use offsets zero and two.
```

### 3C:CBAE

Prepare a leftward patrol.

```asm
; Source    M   X   Instruction       Interpretation
3C:CBAE   8   8   LDA #$02
3C:CBB0   8   8   STA $03           ; Select movement for the next action dispatch.
3C:CBB2   8   8   LDA #$10
3C:CBB4   8   8   STA $36           ; Reset the movement marker cache.
3C:CBB6   8   8   LDA $3B
3C:CBB8   8   8   BEQ $3C:CBC5      ; Zero direction selects the rightward setup.
3C:CBBA   8   8   LDA #$FF
3C:CBBC   8   8   STA $1B           ; Keep low byte $80 and set the high byte to $FF for -0.5 pixel per call.
3C:CBBE   8   8   LDA #$00
3C:CBC0   8   8   JSL $04B967       ; Select pose zero.
3C:CBC4   8   8   RTS
```

### 3C:CBC5

Prepare a rightward patrol.

```asm
; Source    M   X   Instruction       Interpretation
3C:CBC5   8   8   LDA #$00
3C:CBC7   8   8   STA $1B           ; A zero high byte with low $80 gives +0.5 pixel per call.
3C:CBC9   8   8   LDA #$17
3C:CBCB   8   8   JSL $04B967       ; Select pose $17.
3C:CBCF   8   8   RTS
```

### 3C:CBD0

Move before testing the left endpoint.

```asm
; Source    M   X   Instruction       Interpretation
3C:CBD0   8   8   JSL $02D7F3       ; Apply the signed half-pixel speed.
3C:CBD4   8   8   JSR $CD75         ; Update the movement marker cache.
3C:CBD7   8   8   LDA $3B
3C:CBD9   8   8   BEQ $3C:CBE6      ; Zero direction chooses the right endpoint.
3C:CBDB   8   8   REP #$20
3C:CBDD  16   8   LDA $05
3C:CBDF  16   8   CMP #$0A80
3C:CBE2  16   8   BCS $3C:CC05      ; Continue left while integer X is at least $0A80. Equality does not turn.
3C:CBE4  16   8   BRA $3C:CBEF      ; A smaller X reaches the turn path.
```

### 3C:CBE6

Test the right endpoint and switch to attack.

```asm
; Source    M   X   Instruction       Interpretation
3C:CBE6   8   8   REP #$20
3C:CBE8  16   8   LDA $05
3C:CBEA  16   8   CMP #$0B20
3C:CBED  16   8   BCC $3C:CC05      ; Continue right only below $0B20. Equality turns here.
3C:CBEF  16   8   SEP #$20          ; Restore byte A after either word comparison.
3C:CBF1   8   8   LDA $3B
3C:CBF3   8   8   EOR #$01
3C:CBF5   8   8   STA $3B           ; Toggle direction for the next patrol.
3C:CBF7   8   8   LDA #$02
3C:CBF9   8   8   STA $02           ; Enter action 2.
3C:CBFB   8   8   STZ $03           ; Clear attack substate and marker latch.
3C:CBFD   8   8   STZ $3C
3C:CBFF   8   8   LDA #$03
3C:CC01   8   8   JSL $04B967       ; Select pose 3.
3C:CC05   8   8   SEP #$20          ; The continue branches arrive with word A. This SEP also accepts the byte path after pose selection.
3C:CC07   8   8   RTS
```

### 3C:CC08

Attack dispatch.

```asm
; Source    M   X   Instruction       Interpretation
3C:CC08   8   8   LDX $03
3C:CC0A   8   8   JMP ($CC0D,X)     ; Six even offsets select marker handling, transitions, a timed attack or a four-cycle attack.
```

### 3C:CC19

Require a marker before the first linked shot.

```asm
; Source    M   X   Instruction       Interpretation
3C:CC19   8   8   LDA $3C
3C:CC1B   8   8   BNE $3C:CC2E      ; A previous attempt skips to the pose-end test.
3C:CC1D   8   8   LDA $0F
3C:CC1F   8   8   BIT #$40
3C:CC21   8   8   BEQ $3C:CC58      ; Without bit 6 return even if the sign bit is set.
```

### 3C:CC25

Choose the attack branch after the marker.

```asm
; Source    M   X   Instruction       Interpretation
3C:CC25   8   8   JSL $01802B
3C:CC29   8   8   JSR $CE01         ; Attempt projectile $29 mode 2.
3C:CC2C   8   8   INC $3C           ; Latch the attempt even if allocation failed.
3C:CC2E   8   8   LDA $0F
3C:CC30   8   8   BPL $3C:CC58      ; Bit 7 must be set to branch on player position.
3C:CC32   8   8   REP #$20
3C:CC34  16   8   LDA $09DD         ; Read integer player X as a word.
3C:CC37  16   8   CMP $05
3C:CC39  16   8   SEP #$20
3C:CC3B   8   8   BCC $3C:CC48      ; Player strictly left selects the timed route.
3C:CC3D   8   8   LDA #$04
3C:CC3F   8   8   STA $39           ; Otherwise start a four-cycle budget, including equality.
3C:CC41   8   8   LDA #$0A
3C:CC43   8   8   STA $03           ; Enter substate $0A.
3C:CC45   8   8   STZ $3C           ; Rearm the marker latch.
3C:CC47   8   8   RTS
```

### 3C:CC48

Start the timed route.

```asm
; Source    M   X   Instruction       Interpretation
3C:CC48   8   8   LDA #$02
3C:CC4A   8   8   STA $03           ; Select substate 2.
3C:CC4C   8   8   LDA #$78
3C:CC4E   8   8   STA $39           ; Load 120. The timer does not decrement until substate 4.
3C:CC50   8   8   STZ $3C           ; Rearm the marker.
3C:CC52   8   8   LDA #$01
3C:CC54   8   8   JSL $04B967       ; Select pose 1.
3C:CC58   8   8   RTS
```

### 3C:CC59

Wait for the transition marker.

```asm
; Source    M   X   Instruction       Interpretation
3C:CC59   8   8   LDA $0F
3C:CC5B   8   8   BPL $3C:CC69      ; A clear sign bit keeps this substate.
3C:CC5D   8   8   LDA #$04
3C:CC5F   8   8   STA $03           ; Select substate 4 and clear the latch.
3C:CC61   8   8   STZ $3C
3C:CC63   8   8   LDA #$02
3C:CC65   8   8   JSL $04B967       ; Select pose 2.
3C:CC69   8   8   RTS
```

### 3C:CC6A

Spend one timed call before testing markers.

```asm
; Source    M   X   Instruction       Interpretation
3C:CC6A   8   8   DEC $39
3C:CC6C   8   8   BEQ $3C:CC8A      ; Zero goes straight to recovery without another shot.
3C:CC6E   8   8   LDA $3C
3C:CC70   8   8   BNE $3C:CC83      ; A latched attempt branches to the end-marker test.
3C:CC72   8   8   LDA $0F
3C:CC74   8   8   BIT #$40
3C:CC76   8   8   BEQ $3C:CC89      ; No bit 6 means no new attempt.
3C:CC78   8   8   INC $3C           ; Latch before allocation.
```

### 3C:CC7C

Issue the timed attack.

```asm
; Source    M   X   Instruction       Interpretation
3C:CC7C   8   8   JSL $01802B
3C:CC80   8   8   JMP $CDE4         ; Tail-call projectile mode zero and the separate effect request.
```

### 3C:CC83

Rearm only at the end marker.

```asm
; Source    M   X   Instruction       Interpretation
3C:CC83   8   8   LDA $0F
3C:CC85   8   8   BPL $3C:CC89      ; A clear sign bit leaves the attempt latched.
3C:CC87   8   8   STZ $3C           ; Clear it for a subsequent marker.
3C:CC89   8   8   RTS
```

### 3C:CC8A

Finish the timed window.

```asm
; Source    M   X   Instruction       Interpretation
3C:CC8A   8   8   STZ $3C           ; Clear the latch.
3C:CC8C   8   8   LDA #$06
3C:CC8E   8   8   STA $03           ; Select substate 6.
3C:CC90   8   8   LDA #$18
3C:CC92   8   8   JSL $04B967       ; Select pose $18.
3C:CC96   8   8   RTS
```

### 3C:CC97

Wait before the last shot.

```asm
; Source    M   X   Instruction       Interpretation
3C:CC97   8   8   LDA $0F
3C:CC99   8   8   BPL $3C:CCA7      ; Require the end marker.
3C:CC9B   8   8   LDA #$08
3C:CC9D   8   8   STA $03           ; Select substate 8.
3C:CC9F   8   8   STZ $3C
3C:CCA1   8   8   LDA #$03
3C:CCA3   8   8   JSL $04B967       ; Return to pose 3.
3C:CCA7   8   8   RTS
```

### 3C:CCA8

Test the final-shot latch.

```asm
; Source    M   X   Instruction       Interpretation
3C:CCA8   8   8   LDA $3C
3C:CCAA   8   8   BNE $3C:CCBD      ; Skip repeated requests.
3C:CCAC   8   8   LDA $0F
3C:CCAE   8   8   BIT #$40
3C:CCB0   8   8   BEQ $3C:CCC7      ; Wait for bit 6 before continuing.
```

### 3C:CCB4

Return to patrol after the final mode-two attempt.

```asm
; Source    M   X   Instruction       Interpretation
3C:CCB4   8   8   JSL $01802B
3C:CCB8   8   8   JSR $CE01         ; Request mode 2.
3C:CCBB   8   8   INC $3C           ; Latch regardless of capacity.
3C:CCBD   8   8   LDA $0F
3C:CCBF   8   8   BPL $3C:CCC7      ; Wait for bit 7.
3C:CCC1   8   8   STZ $02           ; Clear action, substate and latch.
3C:CCC3   8   8   STZ $03
3C:CCC5   8   8   STZ $3C
3C:CCC7   8   8   RTS
```

### 3C:CCC8

Test the four-cycle latch.

```asm
; Source    M   X   Instruction       Interpretation
3C:CCC8   8   8   LDA $3C
3C:CCCA   8   8   BNE $3C:CCDD      ; Skip a repeated request within the same cycle.
3C:CCCC   8   8   LDA $0F
3C:CCCE   8   8   BIT #$40
3C:CCD0   8   8   BEQ $3C:CCEB      ; Wait for the bit 6 marker.
```

### 3C:CCD4

Consume a cycle only after its end marker.

```asm
; Source    M   X   Instruction       Interpretation
3C:CCD4   8   8   JSL $01802B
3C:CCD8   8   8   JSR $CE01         ; Attempt mode 2.
3C:CCDB   8   8   INC $3C           ; Count a failed allocation as an attempt.
3C:CCDD   8   8   LDA $0F
3C:CCDF   8   8   BPL $3C:CCEB      ; Wait for bit 7 before decrementing.
3C:CCE1   8   8   STZ $3C           ; Clear the latch.
3C:CCE3   8   8   DEC $39
3C:CCE5   8   8   BNE $3C:CCEB      ; A remaining count keeps substate $0A.
3C:CCE7   8   8   STZ $02           ; On exhaustion restart patrol at setup.
3C:CCE9   8   8   STZ $03
3C:CCEB   8   8   RTS
```

### 3C:CCEC

Defeat dispatch.

```asm
; Source    M   X   Instruction       Interpretation
3C:CCEC   8   8   LDX $3B
3C:CCEE   8   8   JMP ($CCF1,X)     ; Index by +$3B rather than the former action.
```

### 3C:CCF9

Start the defeat countdown.

```asm
; Source    M   X   Instruction       Interpretation
3C:CCF9   8   8   LDA #$02
3C:CCFB   8   8   STA $3B           ; Select offset 2.
3C:CCFD   8   8   LDA #$78
3C:CCFF   8   8   STA $39           ; Load 120.
3C:CD01   8   8   LDA $38
3C:CD03   8   8   TSB $11           ; Restore saved attribute bits.
3C:CD05   8   8   JML $02D636       ; Submit the first position.
```

### 3C:CD09

Gate bursts and submission on the decremented count.

```asm
; Source    M   X   Instruction       Interpretation
3C:CD09   8   8   DEC $39
3C:CD0B   8   8   LDA $39
3C:CD0D   8   8   BEQ $3C:CD36      ; Zero bypasses both effects and submission.
3C:CD0F   8   8   AND #$07
3C:CD11   8   8   BNE $3C:CD30      ; Only positive multiples of eight reach the burst helper.
3C:CD13   8   8   REP #$20
3C:CD15  16   8   LDA #$FFE1
3C:CD18  16   8   STA $0000         ; Set both signed starting offsets to -31.
3C:CD1B  16   8   STA $0002
3C:CD1E  16   8   LDA #$003F
3C:CD21  16   8   STA $0004         ; Set both masks to $003F.
3C:CD24  16   8   STA $0006
3C:CD27  16   8   SEP #$20
3C:CD29   8   8   STZ $0008         ; Clear the extra selector.
3C:CD2C   8   8   JSL $04D6FB       ; Call the burst helper on 14 eligible counts if uninterrupted.
3C:CD30   8   8   LDA $39
3C:CD32   8   8   LSR A
3C:CD33   8   8   BCC $3C:CD05      ; Only even counts branch to submission.
3C:CD35   8   8   RTL
```

### 3C:CD36

Clear room flags and select the release path.

```asm
; Source    M   X   Instruction       Interpretation
3C:CD36   8   8   LDA #$04
3C:CD38   8   8   STA $3B           ; Select defeat offset 4.
3C:CD3A   8   8   LDA #$01
3C:CD3C   8   8   TRB $1F5F         ; Clear bit 0 of $1F5F.
3C:CD3F   8   8   LDA #$01
3C:CD41   8   8   TRB $1F53         ; Also clear bit 0 of $1F53.
3C:CD44   8   8   LDA $1FB2
3C:CD47   8   8   BIT #$40
3C:CD49   8   8   BEQ $3C:CD5E      ; With bit 6 clear release immediately.
3C:CD4B   8   8   INC $3B           ; Increment the offset twice to select 6.
3C:CD4D   8   8   INC $3B
3C:CD4F   8   8   LDA #$0E
3C:CD51   8   8   STA $1F18         ; Set the setup selector to $0E.
3C:CD54   8   8   JML $00B1DC       ; Tail-call the shared installer.
```

### 3C:CD58

Wait on the alternate release route.

```asm
; Source    M   X   Instruction       Interpretation
3C:CD58   8   8   LDA $0040
3C:CD5B   8   8   BEQ $3C:CD5E      ; A zero $0040 permits final cleanup.
3C:CD5D   8   8   RTL
```

### 3C:CD5E

Release the camera and actor.

```asm
; Source    M   X   Instruction       Interpretation
3C:CD5E   8   8   REP #$20
3C:CD60  16   8   LDA $7FCD9A       ; Read the saved right bound.
3C:CD64  16   8   CLC
3C:CD65  16   8   ADC #$0100        ; Add 256 pixels rather than copying it unchanged.
3C:CD68  16   8   STA $1E70         ; Write the widened right bound.
3C:CD6B  16   8   SEP #$20
3C:CD6D   8   8   JSL $04D1EF       ; Run the player-control helper.
3C:CD71   8   8   JML $02D928       ; Release the actor.
```

### 3C:CD75

Compare the movement marker with its cached value.

```asm
; Source    M   X   Instruction       Interpretation
3C:CD75   8   8   LDA $0F           ; JSR from $CAB3 on approach and $CBD4 during patrol. A, X and Y are bytes on the observed paths.
3C:CD77   8   8   AND #$30
3C:CD79   8   8   CMP $36           ; Compare masked flags against the full saved byte. C records unsigned masked flags >= the prior byte.
3C:CD7B   8   8   BEQ $3C:CD95      ; Unchanged returns immediately.
3C:CD7D   8   8   AND #$30
3C:CD7F   8   8   BEQ $3C:CD93      ; Zero clears the cache without a notification.
3C:CD81   8   8   BIT #$10
3C:CD83   8   8   BNE $3C:CD89      ; Bit 4 selects between the two nonzero notifications.
```

### 3C:CD85

Mask $20 is the only changed nonzero combination without bit 4. D is the $51 slot and DBR=$06 on both measured callers.

```asm
; Source    M   X   Instruction       Interpretation
3C:CD85   8   8   LDA #$32          ; Load command $32. Bits outside $30, including pose completion, do not participate.
3C:CD87   8   8   BRA $3C:CD8B      ; Skip the other selector. The JSL enqueues a CPU command and a zero argument.
```

### 3C:CD89

Any changed mask with bit 4 takes priority.

```asm
; Source    M   X   Instruction       Interpretation
3C:CD89   8   8   LDA #$33          ; Load command $33 for $10 or $30. The combined value is an isolated input in the test.
```

### 3C:CD8B

Cache the marker after notification.

```asm
; Source    M   X   Instruction       Interpretation
3C:CD8B   8   8   JSL $01802B       ; Write a pair at $09A2 plus $09D3. Advance the cursor by two modulo 32. The routine restores X, Y and the original widths.
3C:CD8F   8   8   LDA $0F           ; Sample the flags again.
3C:CD91   8   8   AND #$30
3C:CD93   8   8   STA $36           ; Save the masked result.
3C:CD95   8   8   RTS               ; Return with A=masked flags. Z is set on equality or clearing to zero. Changed nonzero returns Z clear. The comparison carry survives.
```

### 3C:CD96

Reserve a linked small effect.

```asm
; Source    M   X   Instruction       Interpretation
3C:CD96   8   8   REP #$10
3C:CD98   8  16   JSL $02D859       ; The small-slot allocator returns a word X and uses Z for success.
3C:CD9C   8  16   BNE $3C:CDA4      ; Failure returns without a retry.
3C:CD9E   8  16   JSR $CDC2         ; Initialize the attached record.
3C:CDA1   8  16   STZ $000B,X       ; Set its variant to zero.
3C:CDA4   8  16   SEP #$30          ; Restore byte widths.
3C:CDA6   8   8   RTS
```

### 3C:CDA7

Prepare the additional effect for mode zero.

```asm
; Source    M   X   Instruction       Interpretation
3C:CDA7   8   8   REP #$20
3C:CDA9  16   8   LDA #$FFF0
3C:CDAC  16   8   STA $0000         ; X adjustment is -16.
3C:CDAF  16   8   LDA #$0006
3C:CDB2  16   8   STA $0002         ; Y adjustment is +6.
3C:CDB5  16   8   STZ $0004         ; Clear both extra words.
3C:CDB8  16   8   STZ $0006
3C:CDBB  16   8   SEP #$20
3C:CDBD   8   8   JSL $02DF8A       ; The small effect request precedes projectile allocation.
3C:CDC1   8   8   RTS
```

### 3C:CDC2

Initialize small effect $29.

```asm
; Source    M   X   Instruction       Interpretation
3C:CDC2   8  16   REP #$10
3C:CDC4   8  16   INC $0000,X       ; Activate the reserved slot.
3C:CDC7   8  16   LDA #$29
3C:CDC9   8  16   STA $000A,X       ; The small-effect ID uses a separate table from the projectile ID.
3C:CDCC   8  16   LDA $16
3C:CDCE   8  16   STA $0016,X       ; Copy the two source selectors.
3C:CDD1   8  16   LDA $18
3C:CDD3   8  16   STA $0018,X
3C:CDD6   8  16   LDA #$06
3C:CDD8   8  16   STA $0012,X       ; Set local priority 6.
3C:CDDB   8  16   REP #$20
3C:CDDD  16  16   TDC
3C:CDDE  16  16   STA $001E,X       ; Save the owner direct-page word at child +$1E.
3C:CDE1  16  16   SEP #$20          ; Leave word X available to the caller.
3C:CDE3   8  16   RTS
```

### 3C:CDE4

Request the horizontal shot.

```asm
; Source    M   X   Instruction       Interpretation
3C:CDE4   8   8   JSR $CDA7         ; Attempt its separate effect first.
3C:CDE7   8   8   REP #$10
3C:CDE9   8  16   JSL $02D8DE       ; Scan eight $40-byte projectile records beginning at $1318.
3C:CDED   8  16   BNE $3C:CDFE      ; Failure skips the child writes and the owner parameter mask.
3C:CDEF   8  16   JSR $CE13         ; Fill common fields with X still wide.
3C:CDF2   8  16   LDA $0B
3C:CDF4   8  16   STA $000B,X       ; Copy the original owner parameter to the shot.
3C:CDF7   8  16   AND #$3F
3C:CDF9   8  16   STA $0B           ; Clear bits 6 and 7 in the owner only on success.
3C:CDFB   8  16   STZ $003A,X       ; Select mode zero.
3C:CDFE   8  16   SEP #$10          ; Both failure and success restore byte indices.
3C:CE00   8   8   RTS
```

### 3C:CE01

Request the steering shot.

```asm
; Source    M   X   Instruction       Interpretation
3C:CE01   8   8   REP #$10
3C:CE03   8  16   JSL $02D8DE       ; Use the same projectile pool.
3C:CE07   8  16   BNE $3C:CDFE      ; On failure return through the mode-zero exit.
3C:CE09   8  16   JSR $CE13         ; Write the common fields.
3C:CE0C   8  16   LDA #$02
3C:CE0E   8  16   STA $003A,X       ; Set mode 2 without copying +$0B.
3C:CE11   8  16   BRA $3C:CDFE      ; Restore byte indices at the common exit.
```

### 3C:CE13

Link a projectile to the body.

```asm
; Source    M   X   Instruction       Interpretation
3C:CE13   8  16   REP #$10
3C:CE15   8  16   INC $0000,X       ; Activate the child.
3C:CE18   8  16   LDA #$29
3C:CE1A   8  16   STA $000A,X       ; Use projectile ID $29.
3C:CE1D   8  16   LDA $38
3C:CE1F   8  16   STA $0011,X       ; Copy the saved owner attributes.
3C:CE22   8  16   LDA $18
3C:CE24   8  16   STA $0018,X       ; Copy the two source selectors.
3C:CE27   8  16   LDA $16
3C:CE29   8  16   STA $0016,X
3C:CE2C   8  16   REP #$20
3C:CE2E  16  16   TDC
3C:CE2F  16  16   STA $0036,X       ; Store the owner direct-page address at projectile +$36.
3C:CE32  16  16   SEP #$20          ; Return with byte A and word indices.
3C:CE34   8  16   RTS
```

### 3C:CE35

Request a separate room enemy.

```asm
; Source    M   X   Instruction       Interpretation
3C:CE35   8   8   REP #$10
3C:CE37   8  16   JSL $02D8A7       ; Scan the $0D18 to $10D7 enemy area in $40-byte strides.
3C:CE3B   8  16   BNE $3C:CE48      ; No free slot skips initialization. This helper does not retry.
3C:CE3D   8  16   INC $0000,X       ; Mark the slot active.
3C:CE40   8  16   LDA #$3E
3C:CE42   8  16   STA $000A,X       ; Select enemy $3E.
3C:CE45   8  16   STZ $000B,X       ; Variant zero initializes the controlling record. No direct owner pointer is installed here.
3C:CE48   8  16   SEP #$30
3C:CE4A   8   8   RTS
```

### 80:FC3D

Enemy $3E bridge through the same dispatch table.

```asm
; Source    M   X   Instruction       Interpretation
80:FC3D   8   8   JSL $3CB357       ; The room actor is in the boss program bank.
80:FC41   8   8   RTS
```

### 3C:B357

Room actor dispatch.

```asm
; Source    M   X   Instruction       Interpretation
3C:B357   8   8   LDX $01
3C:B359   8   8   JSR ($B35D,X)     ; Primary offsets 0, 2 and 4 select initialization, update and removal.
3C:B35C   8   8   RTL
```

### 3C:B369

Route $3E initialization by variant.

```asm
; Source    M   X   Instruction       Interpretation
3C:B369   8   8   JSL $02E15C       ; Run common initialization before overwriting local HP.
3C:B36D   8   8   LDA #$02
3C:B36F   8   8   STA $01           ; Select the active routine.
3C:B371   8   8   LDA #$29
3C:B373   8   8   STA $11
3C:B375   8   8   STA $10
3C:B377   8   8   LDA $0B
3C:B379   8   8   ASL A             ; Scale the variant by two for the table.
3C:B37A   8   8   TAX
3C:B37B   8   8   JSR ($B37F,X)     ; Variant zero selects the root. Variants 1 through 3 share the timer initializer.
3C:B37E   8   8   RTS
```

### 3C:B387

Initialize a separate target with three timer records.

```asm
; Source    M   X   Instruction       Interpretation
3C:B387   8   8   LDA #$06
3C:B389   8   8   STA $12
3C:B38B   8   8   STZ $02
3C:B38D   8   8   LDA #$30
3C:B38F   8   8   STA $27           ; Set local HP to 48 independently of the body.
3C:B391   8   8   LDA #$03
3C:B393   8   8   STA $26           ; Contact damage is 3.
3C:B395   8   8   STZ $30
3C:B397   8   8   LDA #$02
3C:B399   8   8   TRB $1F5F         ; Clear bit 1 of the shared room flags.
3C:B39C   8   8   REP #$20
3C:B39E  16   8   LDA #$0BD0
3C:B3A1  16   8   STA $05           ; Integer X is $0BD0.
3C:B3A3  16   8   LDA #$02A8
3C:B3A6  16   8   STA $08           ; Integer Y is $02A8.
3C:B3A8  16   8   LDA #$C6B1
3C:B3AB  16   8   STA $20           ; Use the $C6B1 collision record.
3C:B3AD  16   8   SEP #$20
3C:B3AF   8   8   LDA #$00
3C:B3B1   8   8   JSL $04B967
3C:B3B5   8   8   LDY #$01
3C:B3B7   8   8   JSR $B4D2         ; Attempt variant 1.
3C:B3BA   8   8   LDY #$02
3C:B3BC   8   8   JSR $B4D2         ; Attempt variant 2 even if the first reservation failed.
3C:B3BF   8   8   LDY #$03
3C:B3C1   8   8   JSR $B4D2         ; Attempt variant 3.
3C:B3C4   8   8   RTS
```

### 3C:B4D2

Allocate each timer in the same enemy pool.

```asm
; Source    M   X   Instruction       Interpretation
3C:B4D2   8   8   REP #$10
3C:B4D4   8  16   JSL $02D8A7
3C:B4D8   8  16   BNE $3C:B4EE      ; Skip this child on allocation failure.
3C:B4DA   8  16   INC $0000,X
3C:B4DD   8  16   LDA #$3E
3C:B4DF   8  16   STA $000A,X       ; Install $3E again.
3C:B4E2   8  16   TYA
3C:B4E3   8  16   STA $000B,X       ; Store the variant from Y.
3C:B4E6   8  16   REP #$20
3C:B4E8  16  16   TDC
3C:B4E9  16  16   STA $003E,X       ; Child +$3E points to the controlling $3E, not the original $51.
3C:B4EC  16  16   STX $3E           ; The root backlink is overwritten on each success.
3C:B4EE  16  16   SEP #$30          ; Restore both byte widths regardless of allocation outcome.
3C:B4F0   8   8   RTS
```

### 3C:B3C5

Initialize variants 1 to 3.

```asm
; Source    M   X   Instruction       Interpretation
3C:B3C5   8   8   LDA #$0C
3C:B3C7   8   8   STA $12
3C:B3C9   8   8   LDA #$09
3C:B3CB   8   8   STA $36           ; Start each countdown at nine.
3C:B3CD   8   8   STA $1F58         ; Publish the same nine in the shared byte.
3C:B3D0   8   8   LDA #$02
3C:B3D2   8   8   STA $02           ; Select timer action 2.
3C:B3D4   8   8   LDA #$01
3C:B3D6   8   8   STA $30           ; Set the local contact gate.
3C:B3D8   8   8   LDA $0B
3C:B3DA   8   8   DEC A
3C:B3DB   8   8   ASL A             ; Index the X words by twice (variant minus one).
3C:B3DC   8   8   TAY
3C:B3DD   8   8   REP #$20
3C:B3DF  16   8   LDA $C6C5,Y
3C:B3E2  16   8   STA $05           ; The three X values are $0A60, $0B00 and $0BA0.
3C:B3E4  16   8   LDA #$0228
3C:B3E7  16   8   STA $08           ; Y begins at $0228.
3C:B3E9  16   8   LDA #$012C
3C:B3EC  16   8   STA $34           ; Store 300 as a word interval.
3C:B3EE  16   8   SEP #$20
3C:B3F0   8   8   RTS
```

### 3C:B406

Only the controlling record takes this weapon scan.

```asm
; Source    M   X   Instruction       Interpretation
3C:B406   8   8   LDA $10
3C:B408   8   8   TSB $11
3C:B40A   8   8   JSL $02D636
3C:B40E   8   8   LDX $02
3C:B410   8   8   JSR ($B432,X)     ; Select root or timer action.
3C:B413   8   8   LDA $0B
3C:B415   8   8   BNE $3C:B423      ; A nonzero variant bypasses the local weapon scan.
3C:B417   8   8   JSL $04CB74       ; Use the regular receiver on the root.
3C:B41B   8   8   BEQ $3C:B423
3C:B41D   8   8   BMI $3C:B42B      ; A negative result enters the local defeat selector.
3C:B41F   8   8   LDA #$0E
3C:B421   8   8   TRB $11           ; Clear the attribute mask after a surviving hit.
3C:B423   8   8   RTS
```

### 3C:B42B

Schedule independent companion defeat.

```asm
; Source    M   X   Instruction       Interpretation
3C:B42B   8   8   LDA #$04
3C:B42D   8   8   STA $01           ; Set primary routine 4.
3C:B42F   8   8   STZ $02           ; Zero action selects the effect-producing exit.
3C:B431   8   8   RTS
```

### 3C:B468

Check contact and the alternate root exit.

```asm
; Source    M   X   Instruction       Interpretation
3C:B468   8   8   JSL $04B94A
3C:B46C   8   8   LDA #$80
3C:B46E   8   8   STA $2C
3C:B470   8   8   JSL $04BFAE       ; Run the common overlap service.
3C:B474   8   8   LDA $1F5F
3C:B477   8   8   AND #$02
3C:B479   8   8   BEQ $3C:B481      ; Continue unless room flag bit 1 is set.
3C:B47B   8   8   LDA #$04
3C:B47D   8   8   STA $01           ; Set both state bytes to 4 to skip the effect-producing exit.
3C:B47F   8   8   STA $02
3C:B481   8   8   RTS
```

### 3C:B482

Check the timer owner before a word decrement.

```asm
; Source    M   X   Instruction       Interpretation
3C:B482   8   8   REP #$10
3C:B484   8  16   LDX $3E           ; Load the parent address.
3C:B486   8  16   LDA $0000,X
3C:B489   8  16   BEQ $3C:B4C9      ; Missing root selects cleanup.
3C:B48B   8  16   LDA $0001,X
3C:B48E   8  16   CMP #$04
3C:B490   8  16   BEQ $3C:B4C9      ; So does root routine 4.
3C:B492   8  16   SEP #$10
3C:B494   8   8   REP #$20
3C:B496  16   8   DEC $34           ; Decrement a 16-bit counter.
3C:B498  16   8   BNE $3C:B4C6      ; A positive remainder returns via the byte-width restoration.
3C:B49A  16   8   LDA #$012C
3C:B49D  16   8   STA $34           ; Reload 300 on expiry.
3C:B49F  16   8   SEP #$20
3C:B4A1   8   8   JSR $B4F1         ; Call the position-dependent room service.
3C:B4A4   8   8   INC $09FA         ; Increment the shared byte before feedback.
```

### 3C:B4A9

Publish each nonzero phase after the interval.

```asm
; Source    M   X   Instruction       Interpretation
3C:B4A9   8   8   JSL $01802B
3C:B4AD   8   8   LDA #$10
3C:B4AF   8   8   JSL $04D599       ; Request the common shake service.
3C:B4B3   8   8   DEC $36           ; Consume one of nine stages.
3C:B4B5   8   8   BEQ $3C:B4C9      ; Zero exits without writing zero to the shared phase.
3C:B4B7   8   8   LDA $36
3C:B4B9   8   8   STA $1F58         ; Overwrite $1F58 with the new nonzero count.
3C:B4BC   8   8   REP #$20
3C:B4BE  16   8   LDA $08
3C:B4C0  16   8   CLC
3C:B4C1  16   8   ADC #$0010
3C:B4C4  16   8   STA $08           ; Move this record down 16 pixels after publishing.
3C:B4C6  16   8   SEP #$20          ; Return to byte A.
3C:B4C8   8   8   RTS
```

### 3C:B4C9

Retire a timer without publishing another value.

```asm
; Source    M   X   Instruction       Interpretation
3C:B4C9   8  16   SEP #$10          ; Missing-owner paths have word indices. The exhausted path already uses byte indices. SEP normalizes both.
3C:B4CB   8   8   LDA #$04
3C:B4CD   8   8   STA $01           ; Select primary routine 4.
3C:B4CF   8   8   STA $02           ; Nonzero action skips the root effects.
3C:B4D1   8   8   RTS
```

### 3C:B4F1

Submit the position of each timed step.

```asm
; Source    M   X   Instruction       Interpretation
3C:B4F1   8   8   REP #$20
3C:B4F3  16   8   LDA $05
3C:B4F5  16   8   SEC
3C:B4F6  16   8   SBC #$0048
3C:B4F9  16   8   STA $002C         ; Store child X minus 72 in scratch.
3C:B4FC  16   8   LDA $08
3C:B4FE  16   8   SEC
3C:B4FF  16   8   SBC #$0020
3C:B502  16   8   STA $002E         ; Store child Y minus 32.
3C:B505  16   8   AND #$00FF
3C:B508  16   8   SEP #$20
3C:B50A   8   8   LDA #$09
3C:B50C   8   8   JSL $02C411       ; Call the room service with selector 9 before the child moves.
3C:B510   8   8   RTS
```

### 3C:B436

Resolve $3E removal.

```asm
; Source    M   X   Instruction       Interpretation
3C:B436   8   8   LDA $10
3C:B438   8   8   TSB $11
3C:B43A   8   8   LDA $02
3C:B43C   8   8   BNE $3C:B463      ; Nonzero action goes directly to cleanup.
3C:B43E   8   8   LDA #$02
3C:B440   8   8   STA $0000
3C:B443   8   8   LDA #$2B
3C:B445   8   8   STA $0001
3C:B448   8   8   LDA #$00
3C:B44A   8   8   JSL $02D96D       ; First of four effect calls with consecutive selectors.
3C:B44E   8   8   LDA #$01
3C:B450   8   8   JSL $02D96D
3C:B454   8   8   LDA #$02
3C:B456   8   8   JSL $02D96D
3C:B45A   8   8   LDA #$03
3C:B45C   8   8   JSL $02D96D
3C:B460   8   8   JSR $B511         ; Run the additional word-list helper for a defeated root.
3C:B463   8   8   JSL $02D928       ; Remove this record independently of $51.
3C:B467   8   8   RTS
```

### 80:DB17

Small-effect dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:DB17   8   8   LDA $0A
80:DB19   8   8   ASL A             ; Double the effect byte.
80:DB1A   8   8   TAX
80:DB1B   8   8   JSR ($F527,X)     ; Effect $29 uses $80:F579.
```

### 80:F672

Effect $29 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F672   8   8   JSL $01D387       ; Enter the attachment code.
80:F676   8   8   RTS
```

### 01:D387

Select the attachment routine.

```asm
; Source    M   X   Instruction       Interpretation
01:D387   8   8   LDX $01
01:D389   8   8   JMP ($D38C,X)     ; Two words select setup or tracking.
```

### 01:D390

Initialize the attachment.

```asm
; Source    M   X   Instruction       Interpretation
01:D390   8   8   LDA #$86
01:D392   8   8   STA $16
01:D394   8   8   STZ $18
01:D396   8   8   LDA #$02
01:D398   8   8   STA $01           ; Select tracking.
01:D39A   8   8   LDA #$05
01:D39C   8   8   JML $04B967       ; Tail-select pose 5.
```

### 01:D3A0

Track the boss with a separate owner field.

```asm
; Source    M   X   Instruction       Interpretation
01:D3A0   8   8   LDA $1F54
01:D3A3   8   8   CMP #$04
01:D3A5   8   8   BEQ $01:D3E4      ; Published boss state 4 ends the effect.
01:D3A7   8   8   LDA $1F58
01:D3AA   8   8   CMP #$03
01:D3AC   8   8   BEQ $01:D3E4      ; Phase 3 also ends it.
01:D3AE   8   8   REP #$10
01:D3B0   8  16   LDX $1E           ; Use the word address from effect +$1E.
01:D3B2   8  16   LDA $0011,X
01:D3B5   8  16   STA $11           ; Copy the current owner attributes.
01:D3B7   8  16   LDA $1F54
01:D3BA   8  16   CMP #$04
01:D3BC   8  16   BPL $01:D3C2      ; For the earlier primary states increment the attribute byte twice.
01:D3BE   8  16   INC $11
01:D3C0   8  16   INC $11
01:D3C2   8  16   REP #$20
01:D3C4  16  16   LDA $000F,X
01:D3C7  16  16   AND #$0003        ; Keep the low two owner marker bits.
01:D3CA  16  16   ASL A             ; Scale them to word offsets 0, 2, 4 and 6.
01:D3CB  16  16   TAY
01:D3CC  16  16   LDA $0008,X
01:D3CF  16  16   CLC
01:D3D0  16  16   ADC $DAD0,Y       ; Add Y offsets 0, -7, -6 or -5 from the data bank.
01:D3D3  16  16   STA $08
01:D3D5  16  16   LDA $0005,X
01:D3D8  16  16   STA $05           ; Copy the owner X word directly.
01:D3DA  16  16   SEP #$21
01:D3DC   8  16   JSL $02D636       ; Submit the attachment. The final tail call lies outside this block because the submission paths can leave different index widths.
```

### 01:D3E4

Release the attachment on either shared condition.

```asm
; Source    M   X   Instruction       Interpretation
01:D3E4   8   8   JSL $04D6E0       ; Request the common explosion.
01:D3E8   8   8   JML $02D928       ; Release the small record.
```

### 80:DCB9

Projectile dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:DCB9   8   8   LDA $0A
80:DCBB   8   8   ASL A             ; Double the projectile ID.
80:DCBC   8   8   TAX
80:DCBD   8   8   JMP ($F8D8,X)     ; Projectile $29 uses $80:F92A.
```

### 80:FA06

Projectile $29 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FA06   8   8   JSL $08B5F2       ; Enter the two-mode projectile controller.
80:FA0A   8   8   RTS
```

### 08:B5F2

Select projectile mode.

```asm
; Source    M   X   Instruction       Interpretation
08:B5F2   8   8   LDX $3A
08:B5F4   8   8   JMP ($B5F7,X)     ; Offset zero selects the horizontal path. Offset 2 selects the steering path.
```

### 08:B5FB

Horizontal projectile dispatch.

```asm
; Source    M   X   Instruction       Interpretation
08:B5FB   8   8   LDX $01
08:B5FD   8   8   JMP ($B600,X)     ; Routine 0 initializes and falls through into flight.
```

### 08:B62B

Launch a horizontal shot from the left of the body.

```asm
; Source    M   X   Instruction       Interpretation
08:B62B   8   8   LDA #$02
08:B62D   8   8   STA $01
08:B62F   8   8   LDA #$02
08:B631   8   8   STA $26
08:B633   8   8   STA $27           ; Both contact damage and HP are 2.
08:B635   8   8   REP #$30
08:B637  16  16   LDX $36           ; Resolve the word owner link.
08:B639  16  16   LDA $0005,X
08:B63C  16  16   SEC
08:B63D  16  16   SBC #$0010
08:B640  16  16   STA $05           ; Start at owner X minus 16.
08:B642  16  16   LDA $0008,X
08:B645  16  16   CLC
08:B646  16  16   ADC #$0006
08:B649  16  16   STA $08           ; Start at owner Y plus 6.
08:B64B  16  16   LDA #$F098
08:B64E  16  16   STA $20
08:B650  16  16   LDA #$F800
08:B653  16  16   STA $1A           ; Set X speed to -8 pixels per update.
08:B655  16  16   STZ $1C           ; Set Y speed to zero.
08:B657  16  16   SEP #$30
08:B659   8   8   LDA #$04
08:B65B   8   8   STA $12
08:B65D   8   8   LDA #$02
08:B65F   8   8   STA $28           ; Set receiver 2.
08:B661   8   8   LDA #$04
08:B663   8   8   JSL $04B967
08:B667   8   8   JSL $02D78E       ; Move immediately, including on the initialization call.
08:B66B   8   8   JSL $04CB31       ; Check player contact.
08:B66F   8   8   JSL $02D636       ; Submit after moving.
08:B673   8   8   LDA $0E
08:B675   8   8   BNE $08:B67B      ; A nonzero visibility byte keeps the shot active.
08:B677   8   8   LDA #$04
08:B679   8   8   STA $01           ; Otherwise select removal.
08:B67B   8   8   JML $04B94A       ; Tail-advance the pose.
```

### 08:B67F

Horizontal projectile removal.

```asm
; Source    M   X   Instruction       Interpretation
08:B67F   8   8   SEP #$20
08:B681   8   8   JML $02D933       ; Release the projectile slot.
```

### 08:B686

Steering projectile owner gate.

```asm
; Source    M   X   Instruction       Interpretation
08:B686   8   8   LDA $1F54
08:B689   8   8   CMP #$04
08:B68B   8   8   BNE $08:B690      ; A primary state other than 4 permits normal dispatch.
08:B68D   8   8   JMP $B7A8         ; Published defeat forces an explosion and release.
```

### 08:B690

Steering projectile dispatch.

```asm
; Source    M   X   Instruction       Interpretation
08:B690   8   8   LDX $01
08:B692   8   8   JMP ($B695,X)     ; Select initialization, flight or removal using the primary offset.
```

### 08:B6A1

Initialize the steering projectile without an immediate movement call.

```asm
; Source    M   X   Instruction       Interpretation
08:B6A1   8   8   LDA #$02
08:B6A3   8   8   STA $01
08:B6A5   8   8   LDA #$04
08:B6A7   8   8   STA $12
08:B6A9   8   8   LDA #$02
08:B6AB   8   8   STA $28
08:B6AD   8   8   LDA #$04
08:B6AF   8   8   STA $3B           ; Set initial direction 4.
08:B6B1   8   8   ASL A
08:B6B2   8   8   ASL A
08:B6B3   8   8   TAX               ; Use four bytes per direction for a pair of velocity words.
08:B6B4   8   8   REP #$20
08:B6B6  16   8   LDA $E18E,X
08:B6B9  16   8   STA $1A           ; Direction 4 uses $0169 horizontal speed.
08:B6BB  16   8   LDA $E190,X
08:B6BE  16   8   STA $1C           ; Its positive-up vertical speed is also $0169.
08:B6C0  16   8   REP #$10
08:B6C2  16  16   LDX $36           ; Read the owner address.
08:B6C4  16  16   LDA $0005,X
08:B6C7  16  16   CLC
08:B6C8  16  16   ADC #$0020
08:B6CB  16  16   STA $05           ; Begin 32 pixels right of the body.
08:B6CD  16  16   LDA $0008,X
08:B6D0  16  16   SEC
08:B6D1  16  16   SBC #$0028
08:B6D4  16  16   STA $08           ; Begin 40 pixels above it.
08:B6D6  16  16   LDA #$F09C
08:B6D9  16  16   STA $20
08:B6DB  16  16   SEP #$30
08:B6DD   8   8   LDA #$1E
08:B6DF   8   8   STA $38           ; First direction check after 30 calls.
08:B6E1   8   8   LDA #$3C
08:B6E3   8   8   STA $39           ; Budget 60 steering decisions.
08:B6E5   8   8   LDA #$04
08:B6E7   8   8   STA $26           ; Contact damage is 4.
08:B6E9   8   8   LDA #$02
08:B6EB   8   8   STA $27           ; HP is 2.
08:B6ED   8   8   STZ $30
08:B6EF   8   8   LDA $3B
08:B6F1   8   8   LSR A
08:B6F2   8   8   CLC
08:B6F3   8   8   ADC #$06
08:B6F5   8   8   JSL $04B967
08:B6F9   8   8   JSL $02D65B       ; Submit through the direct path.
08:B6FD   8   8   JML $04B94A       ; Tail-advance the pose.
```

### 08:B701

Move and schedule steering decisions.

```asm
; Source    M   X   Instruction       Interpretation
08:B701   8   8   JSL $02D78E       ; Advance before steering.
08:B705   8   8   LDA $09CC
08:B708   8   8   BIT #$07
08:B70A   8   8   BNE $08:B735      ; Skip the auxiliary request unless the global low three bits are zero.
08:B70C   8   8   LDA $3B
08:B70E   8   8   AND #$1E          ; Select a signed offset pair by the even part of the direction.
08:B710   8   8   TAX
08:B711   8   8   STZ $0001
08:B714   8   8   STZ $0003
08:B717   8   8   LDA $F0A9,X
08:B71A   8   8   STA $0000
08:B71D   8   8   BPL $08:B724      ; Extend a negative X offset.
08:B71F   8   8   LDA #$FF
08:B721   8   8   STA $0001
08:B724   8   8   LDA $F0AA,X
08:B727   8   8   STA $0002
08:B72A   8   8   BPL $08:B731      ; Extend a negative Y offset.
08:B72C   8   8   LDA #$FF
08:B72E   8   8   STA $0003
08:B731   8   8   JSL $02E1B6       ; Request the offset effect.
08:B735   8   8   LDA $39
08:B737   8   8   BEQ $08:B77C      ; With no steering decisions left use normal visibility culling.
08:B739   8   8   DEC $38
08:B73B   8   8   BNE $08:B794      ; Otherwise wait for the steering countdown.
08:B73D   8   8   DEC $39           ; Spend one decision even when aligned.
08:B73F   8   8   LDA #$04
08:B741   8   8   STA $38           ; Default next interval to four.
08:B743   8   8   JSL $04D308       ; Query the direction to the player.
08:B747   8   8   CMP $3B
08:B749   8   8   BNE $08:B751      ; A difference requires a turn.
08:B74B   8   8   LDA #$10
08:B74D   8   8   STA $38           ; An exact match waits 16 instead.
08:B74F   8   8   BRA $08:B794      ; Continue to the active contact checks.
```

### 08:B751

Turn one direction step and reload velocity.

```asm
; Source    M   X   Instruction       Interpretation
08:B751   8   8   STA $0000         ; Save the desired direction.
08:B754   8   8   LDA $3B
08:B756   8   8   STA $0002         ; Save the current direction separately.
08:B759   8   8   JSL $02E11F       ; The helper increments or decrements modulo 32. An opposite-direction tie increments.
08:B75D   8   8   STA $3B           ; Store the updated direction.
08:B75F   8   8   ASL A
08:B760   8   8   ASL A
08:B761   8   8   TAX               ; Multiply by four for the velocity pair.
08:B762   8   8   REP #$20
08:B764  16   8   LDA $E18E,X
08:B767  16   8   STA $1A           ; Write the new X speed.
08:B769  16   8   LDA $E190,X
08:B76C  16   8   STA $1C           ; Write the new positive-up Y speed.
08:B76E  16   8   SEP #$20
08:B770   8   8   LDA $3B
08:B772   8   8   LSR A
08:B773   8   8   CLC
08:B774   8   8   ADC #$06
08:B776   8   8   JSL $04B967       ; Use half the direction plus 6 as pose selector.
08:B77A   8   8   BRA $08:B794      ; Keep the active contact path even on the last decision.
```

### 08:B77C

After the steering budget, cull on an empty submission byte.

```asm
; Source    M   X   Instruction       Interpretation
08:B77C   8   8   JSL $04CB31
08:B780   8   8   BNE $08:B7A8      ; Nonzero player contact takes the explosion exit.
08:B782   8   8   JSL $04CB74
08:B786   8   8   BNE $08:B7A8      ; So does a nonzero weapon response.
08:B788   8   8   JSL $02D636
08:B78C   8   8   LDA $0E
08:B78E   8   8   BEQ $08:B7AC      ; A zero visibility byte releases without the explosion.
08:B790   8   8   JML $04B94A       ; Otherwise advance the pose.
```

### 08:B794

During the steering budget, use direct submission.

```asm
; Source    M   X   Instruction       Interpretation
08:B794   8   8   JSL $04CB31
08:B798   8   8   BNE $08:B7A8      ; Nonzero player contact releases with an explosion.
08:B79A   8   8   JSL $04CB74
08:B79E   8   8   BNE $08:B7A8      ; Nonzero weapon response does the same.
08:B7A0   8   8   JSL $02D65B       ; Bypass the ordinary visibility test.
08:B7A4   8   8   JML $04B94A
```

### 08:B7A8

Release the steering shot.

```asm
; Source    M   X   Instruction       Interpretation
08:B7A8   8   8   JSL $04D6E0       ; Request the explosion when entering here.
08:B7AC   8   8   JML $02D933       ; Shared removal also accepts the silent exit.
```

## Sources

- `docs/bosses/X3.md`
- `EnemyExtractor/Data/catalog.json`
- `EnemyExtractor/RomImage.cs`
- `XSharp.LevelSandbox/Assets/Levels/X3/10.xlevel`
- `XSharp.Bosses.X3/Module.cs`
- `XSharp.Enemies.X3/Roster.cs`
- `docs/parity/native-code/x3/x3-camera-scroll.md`
- `docs/parity/native-code/x3/x3-boss-damage.md`
- `docs/parity/native-code/x3/x3-buster-hit.md`
- `docs/parity/native-code/x3/x3-service-00b1dc.md`
- `docs/parity/native-code/x3/x3-actor-3e.md`
- `docs/parity/native-code/x3/x3-service-01802b.md`
- `docs/parity/native-code/x3/x3-shared-13c0b2.md`
- `docs/parity/native-code/x3/x3-shared-03bb11.md`
- `tools/parity/test_x3_rex_events.py`
- `tools/parity/test_x3_bank03_successors.py`

## Open questions

- test_x3_rex_events.py crosses from camera (2431,512) to (2432,512) through $00:DD75 and $00:DE3A. Slot $0D18 has a $FAE3 marker link and the body replaces its position with (2720,672). The parent $3E enters at $0D58 and parameters 1..3 at $0D98, $0DD8 and $0E18 all publish 9 on t0. Reserving only zero or one free slot beyond $51 leaves $1F58 untouched. Releasing slots after the first attempt does not trigger a retry on t1. A synthetic earlier free slot delays initialization of the parent to t1.
- The $3E timer children overwrite a single shared byte. Their writes are not additive. Under uninterrupted service a child publishes three at 1800 calls and two at 2100. Missing slots, early removal or another writer can change what the boss sees. A complete failure to allocate all three leaves this path without an initial nine write.
- The controlled enemy scan advances camera X by one up to 2656 and supplies standing X at (2576,671). The approach marker at the end of t40 is $25. Its first command $32 occurs on t41. The next changes issue $33 on t65 and $32 on t105. On t107 the new X=2666 is below scroll+128=2667. Visit 108 performs the handoff and 109 selects patrol. Only positions, CPU states and command selectors are tested.
- Data at $EA83, $C6C5, $DAD0 and $E18E assumes the ordinary enemy data-bank mapping to $06 or $86. The code stores both original camera bounds but the reviewed release path writes only the saved right bound plus 256. A later restoration of the left bound is unconfirmed.
- The controller, generic contact helpers and linked actors are distinct. The exact scene effect of special weapon modes, the separate setup service and map writes still requires runtime corroboration.
- With --complete, the first shot request is on t480. On t484 the supplied X coordinates 2847, 2848 and 2849 become 2841, 2842 and 2855 before $CC37 with body X=2848. The first two select 120 and the third selects four. The direct substate control retains equality and selects four. In the right-side fork the four attempts are on t496, 512, 528 and 544. The left path attempts seven more between t516 and t612 inclusive, spaced by 16. The later t660 attempt still sets its latch with all eight projectile slots held.
- In the same uninterrupted enemy-only sweep, $51 reads the old count before all three children write 3 on t1800. From 1801 through 2100 it skips both action and pose progression while still checking weapons. The three children write 2 on t2100. On t2101 the zero-result branch enters defeat with 32 HP. The 120-count phase starts on t2102. With $1FB2 bit 6 clear, t2222 releases the body and changes the right camera bound from $0A60 to $0B60 while the companions are still active.
- Use the early countdown intervention in the ordinary test only as a branch control. The longer case keeps the original timer progression. It does not run projectile, effect, player or camera controllers. Capacity pressure and X placement are test conditions. Actual map controls, frame timing, sound and simultaneous spawns remain unverified. No dedicated REX-2000 controller or $51 registration was found in the reviewed XSharp X3 roster and boss module.
- Including the fixed actor changes that clock. See x3-shared-03b0dc and test_x3_rex_window.py --complete. After the same t108 handoff, $1F27 restricts actor processing on t109..581. The three writers reach 3 on t2273. Before they can post 2, the word expiry at $03:B193 signals removal on t2434. They retire on t2435. The linked body stays active with shared count 3 through t2697.
- Control only. Alter the fixed word from one to zero just before the t2434 poll to bypass the transition. The children can publish 2 on t2573, the body enters defeat on t2574 and clears at t2695, exactly 473 visits later than in the earlier enemy-only test. On t2696 the fixed actor observes the inactive link and the player reaches action $66, step 4. The two controls do not establish the timing of a live defeat with weapons.

# X1 — Chill Penguin breath, sculptures, freeze requests and fragments

X1 USA SHA-1 449a00631208fbcc8d58209e66d0d488674b7fb1. The $F793 projectile ID $1A has no placement type. Its parent is type three ID two, stage $08 index 91 and stage $0A index 25. Combat action eight drives both constructors. Puffs and sculptures share eight projectile slots. They pass the boss address to small-object ID eight, which shares 31 slots between the frozen block, fragments and other small objects. The two pools use distinct dispatch tables. All three scans enter their controllers with byte registers. The recorded banks use LoROM high mirrors. Absolute descriptors and response data use the normal $86 data bank. The timer and collision observations are static and counts refer to executed updates.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Boss direct page | +$02 | 1 | Action eight selects breath. A live sculpture returns the boss to action zero. | `81:B62C`, `81:BA21` |
| Boss direct page | +$03 | 1 | Even offsets zero through eight select five breath stages. | `81:B9F2`, `81:BA23`, `81:BA41`, `81:BA4E`, `81:BA84`, `81:BA98` |
| Boss direct page | +$34 | 1 | Two intervals of sixty calls followed by thirty recovery calls. | `81:BA58`, `81:BA68`, `81:BA88`, `81:BA92`, `81:BA9C`, `81:BAAD` |
| Boss direct page | +$17 | 1 | A negative marker is consumed even if +$0F is clear or the projectile pool is full. | `81:BF0C`, `81:BF12`, `81:BF14`, `81:BF18` |
| Boss direct page | +$27 | 1 | Low seven bits gate the projectile and all descendants via their two-byte owner link. | `81:BC7D`, `81:BC7F`, `81:BDFE`, `81:BE13` |
| Low RAM | $1428 | 512 | Eight projectile records at stride $40. An empty leading word is required. | `80:D4A5`, `80:D4B5`, `82:835D`, `82:8368` |
| Low RAM | $1928 | 992 | 31 small records at stride $20, ending before $1D08. | `82:82D5`, `82:82D8`, `82:82DF`, `82:82E3`, `80:D375` |
| Low RAM | $0000 | 2 | Scratch word holds 48 or 80 for sculpture creation. Shatter reuses the low byte as ordinal four through one. | `81:BA6E`, `81:BA79`, `81:BF70`, `81:BF91`, `81:C007` |
| Projectile direct page | +$00 | 1 | Allocation increments activity from zero to one, positive slots skip alternate logic. | `81:BF1E`, `81:BF58`, `80:D4AB`, `80:D4CC` |
| Projectile direct page | +$01 | 1 | Zero initializes. Two moves puffs. Four grows a sculpture. Six and eight integrate its two airborne phases. Ten permits wind motion. | `81:BC87`, `81:BC9E`, `81:BCF8`, `81:BD63`, `81:BD9A`, `81:BD9C` |
| Projectile direct page | +$05 | 2 | Integer X, offset by signed 26 for puffs or 48 and 80 for sculptures. | `81:BF3F`, `81:BF7C`, `80:D4EB`, `84:9C2D` |
| Projectile direct page | +$08 | 2 | Integer Y, boss Y minus two for puffs or sixteen for sculptures. | `81:BF48`, `81:BF85`, `80:D4EF`, `84:9C32` |
| Projectile direct page | +$0A | 1 | Projectile ID $1A in $F793. | `81:BF23`, `81:BF5D`, `80:D4F9`, `81:BA13` |
| Projectile direct page | +$0B | 1 | Zero selects puff, one selects sculpture. Any nonzero subtype blocks a new breath. | `81:BF26`, `81:BF62`, `81:BC98`, `81:BA1A` |
| Projectile direct page | +$0C | 2 | Owner address taken from D. The settled phase also uses it as the collision target. | `81:BF4C`, `81:BF89`, `81:BC7D`, `81:BDFC`, `81:BE05` |
| Projectile direct page | +$0E | 1 | Display byte tested by the shot scan. Alternate processing tests bit seven. | `80:D4F7`, `80:D4D3`, `84:9B51` |
| Projectile direct page | +$0F | 1 | Sign ends sculpture growth after script advancement. | `81:BD4A`, `81:BD4E`, `81:BD50` |
| Projectile direct page | +$11 | 1 | Facing bit six determines signed puff speed. | `81:BF2D`, `81:BF69`, `81:BCB8`, `81:BCBB` |
| Projectile direct page | +$16 | 1 | Script group $67 for puffs and $68 for sculptures. | `81:BCB0`, `81:BCE5` |
| Projectile direct page | +$1A | 2 | Signed X speed in 1/256 pixel units, plus or minus 512 when blowing. | `81:BCC6`, `81:BD67`, `81:BDCF`, `82:8243` |
| Projectile direct page | +$1C | 2 | Upward speed. Both landings set $0200 but phase ten stops integrating Y. | `81:BD69`, `81:BDA0`, `81:BDA2`, `82:81F7`, `82:8225` |
| Projectile direct page | +$1E | 1 | Gravity 64, applied before airborne displacement. | `81:BD6F`, `82:81EC`, `82:81EE` |
| Projectile direct page | +$20 | 2 | Descriptor $C447 for puff or $C451 for sculpture. | `81:BCCB`, `81:BCF2`, `84:9C0F`, `84:9C47` |
| ROM with DBR $86 | $C447 | 4 | Puff box center offsets zero and radii five on both axes. Boundary equality sets carry. | `81:BCC8`, `84:9C4E`, `84:9C59`, `84:9CAB`, `84:9CF2` |
| ROM with DBR $86 | $C451 | 4 | Sculpture center offsets zero and two, radii eight and sixteen. | `81:BCEF`, `84:9C4E`, `84:9C59`, `84:9CCE` |
| Projectile direct page | +$22 | 4 | Snapshot of integer X and Y for ordinary processing. | `80:D4ED`, `80:D4F1`, `80:D4CE` |
| Projectile direct page | +$26 | 1 | Sculpture damage is four. | `81:BD04` |
| Projectile direct page | +$27 | 1 | Sculpture HP starts at eight. Shot resolution marks bit seven after updating low HP. | `81:BD00`, `84:9B49`, `84:9E75`, `84:9E94`, `84:9EA2` |
| Projectile direct page | +$28 | 1 | Response row three for incoming shots. | `81:BCFC`, `84:9E1E`, `84:9E25` |
| ROM with DBR $86 | $EF3D | 2 | Relative word $00A0 selects $EFD7 from $EF37. Add incoming ID to index byte damage. | `84:9E25`, `84:9E29`, `84:9E40`, `84:9E6E` |
| Projectile direct page | +$2B | 1 | Any initial terrain flag breaks a growing sculpture. In air bit two signals floor and bits zero and one can still break it. | `81:BD56`, `81:BD94`, `81:BDA4`, `81:BDF4` |
| Projectile direct page | +$30 | 1 | Contact lock cleared during setup and tested before scanning shots. | `81:BD06`, `84:9B4D` |
| Projectile direct page | +$34 | 1 | Forty movements but 39 possible player tests. The final decrement retires before overlap. | `81:BCD1`, `81:BD14`, `81:BD16`, `81:BD26` |
| Low RAM | $1F3F | 1 | Wind enable. Zero suppresses X movement even with nonzero saved speed. | `81:BDBB`, `81:BDBE`, `81:BDD3` |
| Low RAM | $1F40 | 1 | Wind direction bit six signs the settled speed. | `81:BDC0`, `81:BDC4`, `81:BDCA` |
| Small-object direct page | +$0A | 1 | ID eight in the $F3CF table. | `81:BD37`, `81:BF9F`, `80:D36B`, `80:D392` |
| Small-object direct page | +$0B | 1 | Subtype zero requests a freeze. Four to one identify fragments, lower pair first. | `81:BD3A`, `81:BFA5`, `81:BE2E` |
| Small-object direct page | +$0C | 2 | Boss pointer retained even across frozen-block shatter. | `81:BD41`, `81:BFBC`, `81:BE13` |
| Small-object direct page | +$1A | 2 | Freeze countdown 300 or signed fragment speed with magnitude 128 through 639. | `81:BE6D`, `81:BEDB`, `81:BFDB`, `81:BFEB` |
| Small-object direct page | +$1C | 2 | Fragment upward speed zero through 1023 for lower pair and zero through 511 for upper pair. | `81:BFF2`, `81:BFFF`, `81:C002` |
| Low RAM | $0BA6 | 2 | Seed updated twice per successfully admitted fragment. | `81:BFD3`, `81:BFEE`, `84:9089`, `84:9094`, `84:909B` |
| Low RAM | $0BE2 | 2 | Mapped fresh presses. The low byte is skipped by the freeze timer. | `80:E58D`, `80:E590`, `81:BEC7` |
| Low RAM | $0BE4 | 1 | Adjacent byte also read by the timer. Other code can write one without changing mapped input. | `81:BEC7`, `81:BECA`, `81:F4C6`, `81:F5CF` |
| Low RAM | $0C16 | 1 | Freeze latch $1E, tested at puff overlap and again on block initialization. | `81:BD1C`, `81:BE40`, `84:9FEE`, `81:BEAC`, `84:A004` |
| Low RAM | $0C32 | 1 | Nonzero prevents attachment or inhibits timeout release. | `81:BE45`, `81:BEE1` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F8F7` | `D1 F9` | `80` | `80:F9D1` | `80:D55A` | Chill Penguin boss veneer. Program-bank word at byte offset $04. |
| `81:B515` | `1F B6` | `81` | `81:B61F` | `81:B50E` | Chill Penguin action dispatch. Program-bank word at byte offset $04. |
| `81:B6F1` | `F2 B9` | `81` | `81:B9F2` | `81:B62E` | Dispatch the breath substate. Program-bank word at byte offset $08. |
| `81:B9F7` | `01 BA` | `81` | `81:BA01` | `81:B9F4` | Reject a new breath if any sculpture survives. Program-bank word at byte offset $00. |
| `81:B9F9` | `44 BA` | `81` | `81:BA44` | `81:B9F4` | Wait for the breath startup marker. Program-bank word at byte offset $02. |
| `81:B9FB` | `61 BA` | `81` | `81:BA61` | `81:B9F4` | First active interval. Program-bank word at byte offset $04. |
| `81:B9FD` | `8B BA` | `81` | `81:BA8B` | `81:B9F4` | Second active interval. Program-bank word at byte offset $06. |
| `81:B9FF` | `A9 BA` | `81` | `81:BAA9` | `81:B9F4` | Recover from breath. Program-bank word at byte offset $08. |
| `81:BC8C` | `98 BC` | `81` | `81:BC98` | `81:BC89` | Initialize an exhaled puff when subtype is zero. Program-bank word at byte offset $00. |
| `81:BC8E` | `0C BD` | `81` | `81:BD0C` | `81:BC89` | Advance a puff before testing expiry. Program-bank word at byte offset $02. |
| `81:BC90` | `4A BD` | `81` | `81:BD4A` | `81:BC89` | Wait for sculpture growth to finish. Program-bank word at byte offset $04. |
| `81:BC92` | `79 BD` | `81` | `81:BD79` | `81:BC89` | Handle both airborne phases. Program-bank word at byte offset $06. |
| `81:BC94` | `79 BD` | `81` | `81:BD79` | `81:BC89` | Handle both airborne phases. Program-bank word at byte offset $08. |
| `81:BC96` | `BB BD` | `81` | `81:BDBB` | `81:BC89` | Slide a settled sculpture while the wind flag is set. Program-bank word at byte offset $0A. |
| `80:F3DF` | `7F F4` | `80` | `80:F47F` | `80:D36F` | Small-object ID eight bridge. Program-bank word at byte offset $10. |
| `80:F3DF` | `7F F4` | `80` | `80:F47F` | `80:D396` | Small-object ID eight bridge. Program-bank word at byte offset $10. |
| `81:BE22` | `28 BE` | `81` | `81:BE28` | `81:BE1F` | Admit a new freeze request. Program-bank word at byte offset $00. |
| `81:BE24` | `93 BE` | `81` | `81:BE93` | `81:BE1F` | Follow integer player position and facing. Program-bank word at byte offset $02. |
| `81:BE26` | `FB BE` | `81` | `81:BEFB` | `81:BE1F` | Advance a fragment. Program-bank word at byte offset $04. |
| `80:D4CF` | `F3 D4` | `80` | `80:D4F3` | `80:D4CE` | Alternate scan bypasses the coordinate snapshot. |
| `81:BA66` | `0C BF` | `81` | `81:BF0C` | `81:BA65` | Test both puff markers and request a projectile. |
| `81:BA75` | `52 BF` | `81` | `81:BF52` | `81:BA74` | Request a sculpture slot. |
| `81:BA80` | `52 BF` | `81` | `81:BF52` | `81:BA7F` | Request a sculpture slot. |
| `81:BA90` | `0C BF` | `81` | `81:BF0C` | `81:BA8F` | Test both puff markers and request a projectile. |
| `80:D4B0` | `E9 D4` | `80` | `80:D4E9` | `80:D4AF` | Save previous integer coordinates and dispatch. |
| `80:F877` | `7B BC 81` | encoded | `81:BC7B` | `80:F876` | Test boss HP before every projectile dispatch. |
| `81:BC84` | `A3 83 82` | encoded | `82:83A3` | `81:BC83` | Clear one projectile record. |
| `81:BD0D` | `3E 82 82` | encoded | `82:823E` | `81:BD0C` | Move puff or settled sculpture horizontally. |
| `81:BD19` | `A3 83 82` | encoded | `82:83A3` | `81:BD18` | Clear one projectile record. |
| `81:BD27` | `0E 9C 84` | encoded | `84:9C0E` | `81:BD26` | Inclusive box overlap for a wide X target. |
| `81:BD2D` | `D3 82 82` | encoded | `82:82D3` | `81:BD2C` | Find a free small-object record. |
| `81:BD5B` | `8F BF` | `81` | `81:BF8F` | `81:BD5A` | Attempt four fragment allocations. |
| `81:BD5E` | `A3 83 82` | encoded | `82:83A3` | `81:BD5D` | Clear one projectile record. |
| `81:BD7A` | `E8 81 82` | encoded | `82:81E8` | `81:BD79` | Apply gravity to a sculpture or fragment. |
| `81:BD86` | `43 9B 84` | encoded | `84:9B43` | `81:BD85` | Check sculpture against the player projectile pool. |
| `81:BD8E` | `8F BF` | `81` | `81:BF8F` | `81:BD8D` | Attempt four fragment allocations. |
| `81:BD91` | `A3 83 82` | encoded | `82:83A3` | `81:BD90` | Clear one projectile record. |
| `81:BDB1` | `8F BF` | `81` | `81:BF8F` | `81:BDB0` | Attempt four fragment allocations. |
| `81:BDB4` | `A3 83 82` | encoded | `82:83A3` | `81:BDB3` | Clear one projectile record. |
| `81:BDD4` | `3E 82 82` | encoded | `82:823E` | `81:BDD3` | Move puff or settled sculpture horizontally. |
| `81:BDE0` | `43 9B 84` | encoded | `84:9B43` | `81:BDDF` | Check sculpture against the player projectile pool. |
| `81:BDEE` | `8F BF` | `81` | `81:BF8F` | `81:BDED` | Attempt four fragment allocations. |
| `81:BDF1` | `A3 83 82` | encoded | `82:83A3` | `81:BDF0` | Clear one projectile record. |
| `81:BE06` | `0E 9C 84` | encoded | `84:9C0E` | `81:BE05` | Inclusive box overlap for a wide X target. |
| `81:BF19` | `58 83 82` | encoded | `82:8358` | `81:BF18` | Find a free projectile slot. |
| `81:BF53` | `58 83 82` | encoded | `82:8358` | `81:BF52` | Find a free projectile slot. |
| `80:F480` | `11 BE 81` | encoded | `81:BE11` | `80:F47F` | Test boss HP before each small-object update. |
| `81:BE1A` | `98 83 82` | encoded | `82:8398` | `81:BE19` | Clear a small-object record. |
| `81:BE57` | `98 83 82` | encoded | `82:8398` | `81:BE56` | Clear a small-object record. |
| `81:BE5B` | `E6 9F 84` | encoded | `84:9FE6` | `81:BE5A` | Publish the player freeze. |
| `81:BEBF` | `8F BF` | `81` | `81:BF8F` | `81:BEBE` | Attempt four fragment allocations. |
| `81:BEC2` | `98 83 82` | encoded | `82:8398` | `81:BEC1` | Clear a small-object record. |
| `81:BEE7` | `FE 9F 84` | encoded | `84:9FFE` | `81:BEE6` | Normal freeze release. |
| `81:BEF1` | `8F BF` | `81` | `81:BF8F` | `81:BEF0` | Attempt four fragment allocations. |
| `81:BEF4` | `98 83 82` | encoded | `82:8398` | `81:BEF3` | Clear a small-object record. |
| `81:BEFC` | `E8 81 82` | encoded | `82:81E8` | `81:BEFB` | Apply gravity to a sculpture or fragment. |
| `81:BF08` | `98 83 82` | encoded | `82:8398` | `81:BF07` | Clear a small-object record. |
| `81:BF95` | `D3 82 82` | encoded | `82:82D3` | `81:BF94` | Find a free small-object record. |
| `81:BFD4` | `86 90 84` | encoded | `84:9086` | `81:BFD3` | Generate the full fragment random value. |
| `81:BFEF` | `86 90 84` | encoded | `84:9086` | `81:BFEE` | Generate the full fragment random value. |
| `84:9B65` | `0E 9C 84` | encoded | `84:9C0E` | `84:9B64` | Inclusive box overlap for a wide X target. |
| `84:9B6B` | `10 9E` | `84` | `84:9E10` | `84:9B6A` | Resolve the sculpture response row. |
| `80:F9D2` | `0C B5 81` | encoded | `81:B50C` | `80:F9D1` | Chill Penguin phase dispatch. |
| `80:F7C7` | `76 F8` | `80` | `80:F876` | `80:D4FD` | Projectile $1A bridge. Program-bank word at byte offset $34. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:B61F

Chill Penguin action dispatch.

```asm
; Source    M   X   Instruction       Interpretation
81:B61F   8   8   LDA $33
81:B621   8   8   TSB $11
81:B623   8   8   REP #$20
81:B625  16   8   LDA #$C42D
81:B628  16   8   STA $20
81:B62A  16   8   SEP #$20
81:B62C   8   8   LDX $02           ; Select the boss action, already an even byte offset.
81:B62E   8   8   JSR ($B6E9,X)     ; Action eight calls the breath dispatcher.
```

### 81:B9F2

Dispatch the breath substate.

```asm
; Source    M   X   Instruction       Interpretation
81:B9F2   8   8   LDX $03
81:B9F4   8   8   JMP ($B9F7,X)     ; Five program-bank words select admission, startup, first and second active periods, and recovery.
```

### 81:BA01

Reject a new breath if any sculpture survives.

```asm
; Source    M   X   Instruction       Interpretation
81:BA01   8   8   JSL $84AC9B
81:BA05   8   8   STZ $38           ; Clear the local gate.
81:BA07   8   8   REP #$30
81:BA09  16  16   LDX #$1428        ; Scan the projectile pool from its first slot.
81:BA0C  16  16   SEP #$20
81:BA0E   8  16   LDA $0000,X
81:BA11   8  16   BEQ $81:BA2A      ; Ignore inactive records.
81:BA13   8  16   LDA $000A,X
81:BA16   8  16   CMP #$1A
81:BA18   8  16   BNE $81:BA2A      ; Ignore other IDs.
81:BA1A   8  16   LDA $000B,X
81:BA1D   8  16   BEQ $81:BA2A      ; Ignore puffs, which also use ID $1A.
81:BA1F   8  16   SEP #$10
81:BA21   8   8   STZ $02           ; Clear the boss action and substate for a surviving sculpture. No owner comparison is made.
81:BA23   8   8   STZ $03
81:BA25   8   8   LDA #$01
81:BA27   8   8   STA $38           ; Reopen the local gate.
81:BA29   8   8   RTS
```

### 81:BA2A

Continue scanning or begin startup.

```asm
; Source    M   X   Instruction       Interpretation
81:BA2A   8  16   REP #$20
81:BA2C  16  16   TXA
81:BA2D  16  16   CLC
81:BA2E  16  16   ADC #$0040        ; Advance $40 bytes.
81:BA31  16  16   TAX
81:BA32  16  16   CMP #$1628
81:BA35  16  16   BCC $81:BA0C      ; Continue through eight slots.
81:BA37  16  16   SEP #$30
81:BA39   8   8   LDA #$01
81:BA3B   8   8   JSL $848F07       ; Select script one.
81:BA3F   8   8   LDA #$02
81:BA41   8   8   STA $03           ; Set substate two.
81:BA43   8   8   RTS
```

### 81:BA44

Wait for the breath startup marker.

```asm
; Source    M   X   Instruction       Interpretation
81:BA44   8   8   JSL $848EEA
81:BA48   8   8   LDA $0F
81:BA4A   8   8   BEQ $81:BA60      ; Zero waits.
81:BA4C   8   8   LDA #$04
81:BA4E   8   8   STA $03           ; Enter substate four.
81:BA50   8   8   LDA #$0E
81:BA52   8   8   JSL $848F07       ; Begin script $0E.
81:BA56   8   8   LDA #$3C
81:BA58   8   8   STA $34           ; Arm sixty visits.
81:BA5A   8   8   LDA #$72
81:BA5C   8   8   JSL $8088A2       ; Issue request $72.
81:BA60   8   8   RTS
```

### 81:BA61

First active interval.

```asm
; Source    M   X   Instruction       Interpretation
81:BA61   8   8   JSL $848EEA
81:BA65   8   8   JSR $BF0C         ; Test for a puff before decrementing the timer.
81:BA68   8   8   DEC $34
81:BA6A   8   8   BNE $81:BA8A      ; Wait until the sixtieth visit.
81:BA6C   8   8   LDA #$30
81:BA6E   8   8   STA $0000         ; Prepare a zero-extended displacement of 48 pixels.
81:BA71   8   8   STZ $0001
81:BA74   8   8   JSR $BF52         ; Try the nearer sculpture first.
81:BA77   8   8   LDA #$50
81:BA79   8   8   STA $0000         ; Prepare 80 pixels for the farther one.
81:BA7C   8   8   STZ $0001
81:BA7F   8   8   JSR $BF52         ; Attempt the second independently.
81:BA82   8   8   LDA #$06
81:BA84   8   8   STA $03           ; Continue to substate six regardless of capacity.
81:BA86   8   8   LDA #$3C
81:BA88   8   8   STA $34           ; Restart the sixty-count timer.
81:BA8A   8   8   RTS
```

### 81:BA8B

Second active interval.

```asm
; Source    M   X   Instruction       Interpretation
81:BA8B   8   8   JSL $848EEA
81:BA8F   8   8   JSR $BF0C         ; Continue checking for puffs.
81:BA92   8   8   DEC $34
81:BA94   8   8   BNE $81:BAA8      ; At expiry advance to recovery.
81:BA96   8   8   LDA #$08
81:BA98   8   8   STA $03
81:BA9A   8   8   LDA #$1E
81:BA9C   8   8   STA $34           ; Arm thirty visits.
81:BA9E   8   8   LDA #$00
81:BAA0   8   8   JSL $848F07       ; Select script zero.
81:BAA4   8   8   LDA #$01
81:BAA6   8   8   STA $38           ; Restore the local gate.
81:BAA8   8   8   RTS
```

### 81:BAA9

Recover from breath.

```asm
; Source    M   X   Instruction       Interpretation
81:BAA9   8   8   JSL $848EEA
81:BAAD   8   8   DEC $34           ; Count down after stepping the script.
81:BAAF   8   8   BNE $81:BAB4
81:BAB1   8   8   JSR $C00F         ; Select another action on transition from one to zero.
81:BAB4   8   8   RTS
```

### 80:D4C0

Alternate scan of both projectile pools.

```asm
; Source    M   X   Instruction       Interpretation
80:D4C0   8   8   REP #$20
80:D4C2  16   8   LDA #$1228        ; Start with the player slots at $1228.
80:D4C5  16   8   TCD
80:D4C6  16   8   SEP #$30
80:D4C8   8   8   LDA $00
80:D4CA   8   8   BEQ $80:D4DB      ; Inactive slots skip dispatch.
80:D4CC   8   8   BPL $80:D4D3      ; Positive activity skips phase updates.
80:D4CE   8   8   JSR $D4F3         ; Negative activity uses the common dispatch without the snapshot.
80:D4D1   8   8   BRA $80:D4DB
```

### 80:D4D3

Redisplay eligible positive slots only.

```asm
; Source    M   X   Instruction       Interpretation
80:D4D3   8   8   LDA $0E
80:D4D5   8   8   BPL $80:D4DB      ; A clear high bit skips display.
80:D4D7   8   8   JSL $8280B4
80:D4DB   8   8   REP #$21
80:D4DD  16   8   TDC
80:D4DE  16   8   ADC #$0040        ; Advance by $40.
80:D4E1  16   8   CMP #$1628
80:D4E4  16   8   BCC $80:D4C5      ; Stop at the same $1628 limit.
80:D4E6  16   8   SEP #$30
80:D4E8   8   8   RTS
```

### 80:D35B

Ordinary small-object scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928        ; Begin at $1928.
80:D360  16   8   TCD
80:D361  16   8   SEP #$30          ; Enter with both widths narrow.
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip inactive records.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E
80:D36B   8   8   LDA $0A
80:D36D   8   8   ASL A
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; ID eight indexes $F3DF in program bank $80.
80:D372   8   8   REP #$21
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020        ; Step by $20.
80:D378  16   8   CMP #$1D08
80:D37B  16   8   BCC $80:D360      ; Continue below $1D08.
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:D380

Alternate small-object scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D380   8   8   REP #$20
80:D382  16   8   LDA #$1928
80:D385  16   8   TCD
80:D386  16   8   SEP #$30
80:D388   8   8   LDA $00
80:D38A   8   8   BEQ $80:D3A3
80:D38C   8   8   BPL $80:D39B      ; Only negative activity can run a controller.
80:D38E   8   8   LDA #$80
80:D390   8   8   TRB $0E
80:D392   8   8   LDA $0A
80:D394   8   8   ASL A
80:D395   8   8   TAX
80:D396   8   8   JSR ($F3CF,X)     ; Use the same table and stride.
80:D399   8   8   BRA $80:D3A3
```

### 80:D39B

Alternate small-object display and iteration.

```asm
; Source    M   X   Instruction       Interpretation
80:D39B   8   8   LDA $0E
80:D39D   8   8   BPL $80:D3A3      ; Test bit seven of the range byte.
80:D39F   8   8   JSL $8280B4
80:D3A3   8   8   REP #$21
80:D3A5  16   8   TDC
80:D3A6  16   8   ADC #$0020        ; Advance one record.
80:D3A9  16   8   CMP #$1D08
80:D3AC  16   8   BCC $80:D385      ; Loop through the pool.
80:D3AE  16   8   SEP #$30
80:D3B0   8   8   RTS
```

### 80:D4A3

Ordinary projectile pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D4A3   8   8   REP #$20
80:D4A5  16   8   LDA #$1428        ; Start at $1428.
80:D4A8  16   8   TCD               ; Direct page follows the current record.
80:D4A9  16   8   SEP #$30          ; Force both widths to eight.
80:D4AB   8   8   LDA $00
80:D4AD   8   8   BEQ $80:D4B2      ; Zero activity skips dispatch.
80:D4AF   8   8   JSR $D4E9         ; Snapshot the coordinates and call the ID handler.
80:D4B2   8   8   REP #$21
80:D4B4  16   8   TDC
80:D4B5  16   8   ADC #$0040        ; Advance one $40-byte slot.
80:D4B8  16   8   CMP #$1628
80:D4BB  16   8   BCC $80:D4A8      ; Exit at $1628.
80:D4BD  16   8   SEP #$30
80:D4BF   8   8   RTS
```

### 80:D4E9

Save previous integer coordinates and dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D4E9   8   8   REP #$20
80:D4EB  16   8   LDA $05
80:D4ED  16   8   STA $22           ; Snapshot X.
80:D4EF  16   8   LDA $08
80:D4F1  16   8   STA $24           ; Snapshot Y.
80:D4F3  16   8   SEP #$20          ; The alternate pass skips both snapshots and enters here.
80:D4F5   8   8   LDA #$80
80:D4F7   8   8   TRB $0E           ; Clear bit seven in the display byte.
80:D4F9   8   8   LDA $0A           ; Read the projectile ID.
80:D4FB   8   8   ASL A
80:D4FC   8   8   TAX
80:D4FD   8   8   JMP ($F793,X)     ; ID $1A indexes the bank $80 word at $F7C7.
```

### 80:F876

Projectile $1A bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F876   8   8   JSL $81BC7B       ; Call the owner-checked controller with D still pointing at the projectile.
80:F87A   8   8   RTS               ; Return to the slot scan.
```

### 82:8358

Find a free projectile slot.

```asm
; Source    M   X   Instruction       Interpretation
82:8358   8   8   REP #$30          ; Widen both registers before scanning.
82:835A  16  16   LDX #$1428        ; First record at $1428.
82:835D  16  16   LDA $0000,X       ; Check activity and phase together.
82:8360  16  16   BEQ $82:833B      ; A zero word returns the slot in X.
82:8362  16  16   TXA
82:8363  16  16   CLC
82:8364  16  16   ADC #$0040        ; Step by $40.
82:8367  16  16   TAX
82:8368  16  16   CPX #$1628
82:836B  16  16   BCC $82:835D      ; Try all eight records.
82:836D  16  16   SEP #$20
82:836F   8  16   LDA #$01          ; Failure returns one with Z clear and X still wide.
82:8371   8  16   RTL
```

### 82:833B

Report allocation success.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; SEP sets M and Z, preserving the wide index and the selected slot.
82:833D   8  16   RTL
```

### 81:BC7B

Test boss HP before every projectile dispatch.

```asm
; Source    M   X   Instruction       Interpretation
81:BC7B   8   8   LDY #$27
81:BC7D   8   8   LDA ($0C),Y       ; Indirect Y reads owner +$27 via the word at projectile +$0C.
81:BC7F   8   8   AND #$7F          ; Ignore the high bit.
81:BC81   8   8   BNE $81:BC87      ; Enter the phase table only for nonzero HP.
81:BC83   8   8   JML $8283A3       ; Clear the projectile outright without breaking into pieces.
```

### 81:BC87

Select a phase by even byte offset.

```asm
; Source    M   X   Instruction       Interpretation
81:BC87   8   8   LDX $01
81:BC89   8   8   JMP ($BC8C,X)     ; Six words in program bank $81 cover offsets zero through ten. Six and eight share a handler.
```

### 81:BC98

Initialize an exhaled puff when subtype is zero.

```asm
; Source    M   X   Instruction       Interpretation
81:BC98   8   8   LDA $0B
81:BC9A   8   8   BNE $81:BCD7      ; Any nonzero subtype selects sculpture setup.
81:BC9C   8   8   LDA #$02
81:BC9E   8   8   STA $01
81:BCA0   8   8   LDA $7F8261
81:BCA4   8   8   STA $18           ; Copy selector $7F8261.
81:BCA6   8   8   LDA $7F8362
81:BCAA   8   8   ORA #$01
81:BCAC   8   8   TSB $11           ; Merge global flags and bit zero with facing.
81:BCAE   8   8   LDA #$67
81:BCB0   8   8   STA $16
81:BCB2   8   8   LDA #$0F
81:BCB4   8   8   JSL $848F07       ; Select script $0F in group $67.
81:BCB8   8   8   LDA $11
81:BCBA   8   8   ASL A
81:BCBB   8   8   ASL A             ; Put bit six of +$11 into carry.
81:BCBC   8   8   REP #$20
81:BCBE  16   8   LDA #$0200
81:BCC1  16   8   BCS $81:BCC6      ; Use positive two pixels per update for set facing and negative two otherwise.
81:BCC3  16   8   LDA #$FE00
81:BCC6  16   8   STA $1A
81:BCC8  16   8   LDA #$C447
81:BCCB  16   8   STA $20           ; Store the $C447 descriptor.
81:BCCD  16   8   SEP #$20
81:BCCF   8   8   LDA #$28
81:BCD1   8   8   STA $34           ; Arm forty updates. Initialization does not spend one.
81:BCD3   8   8   JML $8280B4       ; Request display.
```

### 81:BCD7

Initialize a sculpture.

```asm
; Source    M   X   Instruction       Interpretation
81:BCD7   8   8   LDA $7F8262
81:BCDB   8   8   STA $18           ; Use the adjacent global selector.
81:BCDD   8   8   LDA $7F8362
81:BCE1   8   8   TSB $11           ; Merge common flags without forcing bit zero.
81:BCE3   8   8   LDA #$68
81:BCE5   8   8   STA $16
81:BCE7   8   8   LDA #$00
81:BCE9   8   8   JSL $848F07       ; Begin script zero in group $68.
81:BCED   8   8   REP #$20
81:BCEF  16   8   LDA #$C451
81:BCF2  16   8   STA $20           ; Store the $C451 descriptor.
81:BCF4  16   8   SEP #$20
81:BCF6   8   8   LDA #$04
81:BCF8   8   8   STA $01           ; Begin growth phase four.
81:BCFA   8   8   LDA #$03
81:BCFC   8   8   STA $28           ; Set response three.
81:BCFE   8   8   LDA #$08
81:BD00   8   8   STA $27           ; Set HP eight.
81:BD02   8   8   LDA #$04
81:BD04   8   8   STA $26           ; Set damage four.
81:BD06   8   8   STZ $30           ; Clear the contact lock.
81:BD08   8   8   JML $8280B4
```

### 81:BD0C

Advance a puff before testing expiry.

```asm
; Source    M   X   Instruction       Interpretation
81:BD0C   8   8   JSL $82823E       ; Move horizontally.
81:BD10   8   8   JSL $848EEA       ; Step the script.
81:BD14   8   8   DEC $34           ; Spend one count per movement.
81:BD16   8   8   BNE $81:BD1C      ; Only the first 39 updates reach the player checks.
81:BD18   8   8   JML $8283A3       ; Movement forty retires immediately.
```

### 81:BD1C

Try to create a player freeze effect.

```asm
; Source    M   X   Instruction       Interpretation
81:BD1C   8   8   LDA $0C16
81:BD1F   8   8   BNE $81:BD46      ; A nonzero player latch skips the attempt.
81:BD21   8   8   REP #$10
81:BD23   8  16   LDX #$0BA8        ; Select the player record.
81:BD26   8  16   JSL $849C0E       ; Check overlap.
81:BD2A   8  16   BCC $81:BD44      ; Clear carry skips allocation.
81:BD2C   8  16   JSL $8282D3       ; Search the small-object pool.
81:BD30   8  16   BNE $81:BD44      ; Failure leaves the puff alive.
81:BD32   8  16   INC $0000,X
81:BD35   8  16   LDA #$08
81:BD37   8  16   STA $000A,X       ; Set the small-object ID to eight.
81:BD3A   8  16   STZ $000B,X       ; Zero subtype identifies a freeze request.
81:BD3D   8  16   REP #$20
81:BD3F  16  16   LDA $0C
81:BD41  16  16   STA $000C,X       ; Forward the boss pointer rather than the puff address.
81:BD44  16  16   SEP #$30          ; Restore both byte widths.
81:BD46   8   8   JML $8280B4       ; Display the puff even after a successful request.
```

### 81:BD4A

Wait for sculpture growth to finish.

```asm
; Source    M   X   Instruction       Interpretation
81:BD4A   8   8   JSL $848EEA
81:BD4E   8   8   LDA $0F           ; Read the updated marker.
81:BD50   8   8   BPL $81:BD75      ; While nonnegative, request display only.
81:BD52   8   8   JSL $8491BE       ; On completion sample terrain.
81:BD56   8   8   LDA $2B
81:BD58   8   8   BEQ $81:BD61      ; A clear terrain byte enables falling.
81:BD5A   8   8   JSR $BF8F         ; Any contact here requests fragments immediately.
81:BD5D   8   8   JML $8283A3       ; Clear the sculpture.
```

### 81:BD61

Start the first fall.

```asm
; Source    M   X   Instruction       Interpretation
81:BD61   8   8   LDA #$06
81:BD63   8   8   STA $01           ; Select offset six.
81:BD65   8   8   REP #$20
81:BD67  16   8   STZ $1A           ; Clear both velocity words.
81:BD69  16   8   STZ $1C
81:BD6B  16   8   SEP #$20
81:BD6D   8   8   LDA #$40
81:BD6F   8   8   STA $1E           ; Set gravity to 64 subpixels per update squared.
81:BD71   8   8   LDA #$FF
81:BD73   8   8   STA $2F           ; Initialize the auxiliary mask to $FF.
81:BD75   8   8   JML $8280B4       ; Request display without moving this visit.
```

### 81:BD79

Handle both airborne phases.

```asm
; Source    M   X   Instruction       Interpretation
81:BD79   8   8   JSL $8281E8       ; Apply gravity and integrate.
81:BD7D   8   8   JSL $8491BE       ; Refresh terrain flags.
81:BD81   8   8   JSL $849B03       ; Test player contact.
81:BD85   8   8   JSL $849B43       ; The subsequent shot service supplies the tested result.
81:BD89   8   8   BEQ $81:BD94      ; Zero survives.
81:BD8B   8   8   BPL $81:BD94      ; Positive also survives.
81:BD8D   8   8   JSR $BF8F         ; A negative result requests fragments immediately.
81:BD90   8   8   JML $8283A3       ; Clear the sculpture without the wall request.
```

### 81:BD94

Respond to ground and walls independently.

```asm
; Source    M   X   Instruction       Interpretation
81:BD94   8   8   LDA $2B
81:BD96   8   8   AND #$04
81:BD98   8   8   BEQ $81:BDA4      ; Without ground skip the rebound.
81:BD9A   8   8   INC $01           ; Advance two bytes in the phase table.
81:BD9C   8   8   INC $01
81:BD9E   8   8   LDA #$02
81:BDA0   8   8   STA $1D           ; Set vertical speed to positive $0200 on both landings.
81:BDA2   8   8   STZ $1C
81:BDA4   8   8   LDA $2B
81:BDA6   8   8   AND #$03          ; Test both wall bits even on a landing.
81:BDA8   8   8   BEQ $81:BDB7      ; With no wall keep the object.
81:BDAA   8   8   LDA #$4C
81:BDAC   8   8   JSL $8088A2       ; Issue request $4C.
81:BDB0   8   8   JSR $BF8F         ; Try spawning fragments.
81:BDB3   8   8   JML $8283A3       ; Retire even if no fragment slots were available.
```

### 81:BDB7

Display a surviving airborne sculpture.

```asm
; Source    M   X   Instruction       Interpretation
81:BDB7   8   8   JML $8280B4       ; Tail-call the range service.
```

### 81:BDBB

Slide a settled sculpture while the wind flag is set.

```asm
; Source    M   X   Instruction       Interpretation
81:BDBB   8   8   LDA $1F3F
81:BDBE   8   8   BEQ $81:BDD7      ; Zero skips all motion, including gravity.
81:BDC0   8   8   LDA $1F40
81:BDC3   8   8   ASL A
81:BDC4   8   8   ASL A             ; Shift wind direction bit six into carry.
81:BDC5   8   8   REP #$20
81:BDC7  16   8   LDA #$0200
81:BDCA  16   8   BCS $81:BDCF      ; Use +512 for set and -512 for clear.
81:BDCC  16   8   LDA #$FE00
81:BDCF  16   8   STA $1A           ; Store signed horizontal velocity.
81:BDD1  16   8   SEP #$20
81:BDD3   8   8   JSL $82823E       ; Integrate X only.
81:BDD7   8   8   JSL $8491BE       ; Check terrain even without wind.
81:BDDB   8   8   JSL $849B03       ; Evaluate player contact.
81:BDDF   8   8   JSL $849B43       ; Evaluate incoming shots.
81:BDE3   8   8   BEQ $81:BDF4      ; Zero and positive continue to side and owner checks.
81:BDE5   8   8   BPL $81:BDF4
81:BDE7   8   8   LDA #$4C          ; A destructive result reaches the common break path.
81:BDE9   8   8   JSL $8088A2       ; Issue request $4C.
81:BDED   8   8   JSR $BF8F         ; Try fragments.
81:BDF0   8   8   JML $8283A3       ; Delete the sculpture.
```

### 81:BDF4

Check the wall, boss HP and owner overlap in order.

```asm
; Source    M   X   Instruction       Interpretation
81:BDF4   8   8   LDA $2B
81:BDF6   8   8   AND #$03
81:BDF8   8   8   BNE $81:BDE7      ; Either wall breaks the sculpture.
81:BDFA   8   8   REP #$10
81:BDFC   8  16   LDX $0C           ; Load the boss slot address into wide X.
81:BDFE   8  16   LDA $0027,X
81:BE01   8  16   AND #$7F
81:BE03   8  16   BEQ $81:BDE7      ; The owner can be checked again after the contact services.
81:BE05   8  16   JSL $849C0E       ; Test sculpture against its own boss.
81:BE09   8  16   SEP #$10
81:BE0B   8   8   BCS $81:BDE7      ; Set carry breaks it.
81:BE0D   8   8   JML $8280B4       ; Otherwise request display.
```

### 82:83A3

Clear one projectile record.

```asm
; Source    M   X   Instruction       Interpretation
82:83A3   8   8   REP #$20
82:83A5  16   8   STZ $00           ; Zero activity and phase.
82:83A7  16   8   STZ $02           ; Clear local action and substate.
82:83A9  16   8   STZ $0E           ; Clear range and marker.
82:83AB  16   8   STZ $2C           ; Clear the additional pair at +$2C.
82:83AD  16   8   SEP #$20
82:83AF   8   8   RTL
```

### 81:BF0C

Test both puff markers and request a projectile.

```asm
; Source    M   X   Instruction       Interpretation
81:BF0C   8   8   LDA $17
81:BF0E   8   8   BPL $81:BF51      ; Bit seven of the script byte must be set.
81:BF10   8   8   AND #$7F
81:BF12   8   8   STA $17           ; Consume this marker before testing the second one.
81:BF14   8   8   LDA $0F
81:BF16   8   8   BPL $81:BF51      ; A nonnegative +$0F stops the request.
81:BF18   8   8   JSL $828358       ; Call the eight-slot allocator. It leaves X wide.
```

### 81:BF1C

Fill the returned puff slot.

```asm
; Source    M   X   Instruction       Interpretation
81:BF1C   8  16   BNE $81:BF4F      ; Failure restores widths without retrying the same marker.
81:BF1E   8  16   INC $0000,X
81:BF21   8  16   LDA #$1A
81:BF23   8  16   STA $000A,X       ; Set projectile ID $1A.
81:BF26   8  16   STZ $000B,X       ; Zero subtype selects the puff.
81:BF29   8  16   LDA $11
81:BF2B   8  16   AND #$40
81:BF2D   8  16   STA $0011,X       ; Inherit facing bit six only.
81:BF30   8  16   ASL A
81:BF31   8  16   ASL A
81:BF32   8  16   REP #$20
81:BF34  16  16   LDA #$001A
81:BF37  16  16   BCS $81:BF3C      ; Face right for +26, left for -26.
81:BF39  16  16   LDA #$FFE6
81:BF3C  16  16   CLC
81:BF3D  16  16   ADC $05
81:BF3F  16  16   STA $0005,X       ; Store integer X.
81:BF42  16  16   LDA $08
81:BF44  16  16   SEC
81:BF45  16  16   SBC #$0002        ; Subtract two from boss Y.
81:BF48  16  16   STA $0008,X
81:BF4B  16  16   TDC               ; Read the boss direct page.
81:BF4C  16  16   STA $000C,X       ; Publish it as the owner address.
81:BF4F  16  16   SEP #$30          ; Restore both byte widths.
81:BF51   8   8   RTS
```

### 81:BF52

Request a sculpture slot.

```asm
; Source    M   X   Instruction       Interpretation
81:BF52   8   8   JSL $828358       ; Search the same projectile pool as the puffs. X returns wide.
```

### 81:BF56

Fill a sculpture slot.

```asm
; Source    M   X   Instruction       Interpretation
81:BF56   8  16   BNE $81:BF8C      ; Allocation failure does not cancel the other attempt.
81:BF58   8  16   INC $0000,X
81:BF5B   8  16   LDA #$1A
81:BF5D   8  16   STA $000A,X       ; Set the shared projectile ID.
81:BF60   8  16   LDA #$01
81:BF62   8  16   STA $000B,X       ; One selects a sculpture.
81:BF65   8  16   LDA $11
81:BF67   8  16   AND #$40
81:BF69   8  16   STA $0011,X       ; Inherit bit six.
81:BF6C   8  16   ASL A
81:BF6D   8  16   ASL A
81:BF6E   8  16   REP #$20
81:BF70  16  16   LDA $0000         ; Use the caller-supplied word at absolute zero.
81:BF73  16  16   BCS $81:BF79      ; A clear facing bit negates the offset.
81:BF75  16  16   EOR #$FFFF
81:BF78  16  16   INC A
81:BF79  16  16   CLC
81:BF7A  16  16   ADC $05
81:BF7C  16  16   STA $0005,X       ; Write boss X plus signed displacement.
81:BF7F  16  16   LDA $08
81:BF81  16  16   SEC
81:BF82  16  16   SBC #$0010        ; Subtract sixteen from integer Y.
81:BF85  16  16   STA $0008,X
81:BF88  16  16   TDC
81:BF89  16  16   STA $000C,X       ; Forward the boss address from D.
81:BF8C  16  16   SEP #$30          ; Restore byte widths.
81:BF8E   8   8   RTS
```

### 82:82D3

Find a free small-object record.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8  16   REP #$30          ; Both entry index widths are accepted. The puff arrives with wide X and shatter generally starts narrow.
82:82D5  16  16   LDX #$1928        ; Start at $1928.
82:82D8  16  16   LDA $0000,X
82:82DB  16  16   BEQ $82:833B      ; Return the first zero leading word.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Step by $20.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08
82:82E6  16  16   BCC $82:82D8      ; Stop at $1D08 exclusive.
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; Failure returns one with X wide.
82:82EC   8  16   RTL
```

### 80:F47F

Small-object ID eight bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F47F   8   8   JSL $81BE11       ; The secondary controller also checks its original boss owner.
80:F483   8   8   RTS
```

### 81:BE11

Test boss HP before each small-object update.

```asm
; Source    M   X   Instruction       Interpretation
81:BE11   8   8   LDY #$27
81:BE13   8   8   LDA ($0C),Y       ; Read the same boss record as the puff or sculpture.
81:BE15   8   8   AND #$7F
81:BE17   8   8   BNE $81:BE1D      ; Nonzero HP permits dispatch.
81:BE19   8   8   JML $828398       ; Zero retires without the normal release branch.
```

### 81:BE1D

Select small-object state.

```asm
; Source    M   X   Instruction       Interpretation
81:BE1D   8   8   LDX $01
81:BE1F   8   8   JMP ($BE22,X)     ; Three program-bank words select initialization, attachment and fragment travel.
```

### 81:BE28

Admit a new freeze request.

```asm
; Source    M   X   Instruction       Interpretation
81:BE28   8   8   LDA $7F8362
81:BE2C   8   8   STA $11
81:BE2E   8   8   LDA $0B
81:BE30   8   8   BNE $81:BE71      ; A nonzero subtype bypasses all player checks for fragment setup.
81:BE32   8   8   LDA #$02
81:BE34   8   8   STA $12           ; Use display class two for attachment.
81:BE36   8   8   LDA $7F8262
81:BE3A   8   8   STA $18
81:BE3C   8   8   LDA #$02
81:BE3E   8   8   STA $01           ; Prepare the attached phase.
81:BE40   8   8   LDA $0C16
81:BE43   8   8   BNE $81:BE56      ; Reject an already latched player.
81:BE45   8   8   LDA $0C32
81:BE48   8   8   BNE $81:BE56      ; A separate player mode can block attachment.
81:BE4A   8   8   LDA $0BCF
81:BE4D   8   8   AND #$7F
81:BE4F   8   8   BEQ $81:BE56      ; Reject zero player HP after masking bit seven.
81:BE51   8   8   LDA $1F0C
81:BE54   8   8   BEQ $81:BE5A      ; A zero global permits capture.
81:BE56   8   8   JML $828398       ; Clear rejected requests.
```

### 81:BE5A

Freeze the player and start the countdown.

```asm
; Source    M   X   Instruction       Interpretation
81:BE5A   8   8   JSL $849FE6       ; Publish the player state and latch.
81:BE5E   8   8   LDA #$68
81:BE60   8   8   STA $16
81:BE62   8   8   LDA #$01
81:BE64   8   8   JSL $848F07       ; Begin group $68 script one.
81:BE68   8   8   REP #$20
81:BE6A  16   8   LDA #$012C
81:BE6D  16   8   STA $1A           ; Set the timer to 300 in a word normally used for velocity.
81:BE6F  16   8   BRA $81:BE93      ; Join the follow routine immediately with M still wide.
```

### 81:BE71

Initialize a fragment.

```asm
; Source    M   X   Instruction       Interpretation
81:BE71   8   8   LDA $7F8261
81:BE75   8   8   STA $18
81:BE77   8   8   LDA #$01
81:BE79   8   8   TSB $11           ; Force bit zero in the flags.
81:BE7B   8   8   STZ $12
81:BE7D   8   8   LDA #$04          ; Select phase four.
81:BE7F   8   8   STA $01
81:BE81   8   8   LDA #$67
81:BE83   8   8   STA $16
81:BE85   8   8   LDA #$0B
81:BE87   8   8   JSL $848F07       ; Begin group $67 script eleven.
81:BE8B   8   8   LDA #$40
81:BE8D   8   8   STA $1E           ; Initialize gravity. The constructor already supplied both velocity words.
81:BE8F   8   8   JML $8280B4       ; Request display.
```

### 81:BE93

Follow integer player position and facing.

```asm
; Source    M   X   Instruction       Interpretation
81:BE93   8   8   REP #$20          ; Enforce word A on both initialization and later dispatch.
81:BE95  16   8   LDA $0BAD
81:BE98  16   8   STA $05           ; Copy integer X.
81:BE9A  16   8   LDA $0BB0
81:BE9D  16   8   STA $08           ; Copy integer Y.
81:BE9F  16   8   SEP #$20
81:BEA1   8   8   LDA #$40
81:BEA3   8   8   TRB $11           ; Clear the old facing bit.
81:BEA5   8   8   LDA $0BB9
81:BEA8   8   8   AND #$40
81:BEAA   8   8   TSB $11           ; Set the player facing bit.
81:BEAC   8   8   LDA $0C16
81:BEAF   8   8   BEQ $81:BEB8      ; A cleared latch breaks the block.
81:BEB1   8   8   LDA $0BCF
81:BEB4   8   8   AND #$7F
81:BEB6   8   8   BNE $81:BEC5      ; With the latch set, nonzero player HP permits the timer.
81:BEB8   8   8   LDA #$4C
81:BEBA   8   8   JSL $8088A2       ; Issue request $4C.
81:BEBE   8   8   JSR $BF8F         ; Try fragments.
81:BEC1   8   8   JML $828398       ; Retire without the normal timeout release service.
```

### 81:BEC5

Spend the freeze timer, including the setup visit.

```asm
; Source    M   X   Instruction       Interpretation
81:BEC5   8   8   REP #$20
81:BEC7  16   8   LDA $0BE3         ; Read a word spanning $0BE3 and $0BE4.
81:BECA  16   8   BEQ $81:BEDB      ; Zero skips the extra deduction.
81:BECC  16   8   LDA $1A
81:BECE  16   8   SEC
81:BECF  16   8   SBC #$000A        ; A nonzero word subtracts ten once.
81:BED2  16   8   BEQ $81:BED6      ; Exact zero must become one before the ordinary decrement.
81:BED4  16   8   BPL $81:BED9      ; Keep a positive difference.
81:BED6  16   8   LDA #$0001        ; Clamp nonpositive results to one.
81:BED9  16   8   STA $1A
81:BEDB  16   8   DEC $1A           ; Always subtract one more.
81:BEDD  16   8   SEP #$20
81:BEDF   8   8   BNE $81:BEF7      ; SEP leaves the word decrement result in Z. Surviving timers go to display.
81:BEE1   8   8   LDA $0C32
81:BEE4   8   8   BNE $81:BEEA      ; A nonzero player mode suppresses the release helper.
81:BEE6   8   8   JSL $849FFE       ; Clear player state and latch.
81:BEEA   8   8   LDA #$4C
81:BEEC   8   8   JSL $8088A2       ; Issue request $4C.
81:BEF0   8   8   JSR $BF8F         ; Try fragments.
81:BEF3   8   8   JML $828398       ; Retire.
```

### 81:BEF7

Display a surviving frozen block.

```asm
; Source    M   X   Instruction       Interpretation
81:BEF7   8   8   JML $8280B4       ; No release while the count remains nonzero.
```

### 81:BEFB

Advance a fragment.

```asm
; Source    M   X   Instruction       Interpretation
81:BEFB   8   8   JSL $8281E8       ; Accelerate and integrate.
81:BEFF   8   8   JSL $8280B4       ; Test display range.
81:BF03   8   8   LDA $0E
81:BF05   8   8   BNE $81:BF0B      ; A nonzero range byte keeps this slot.
81:BF07   8   8   JML $828398       ; Clear it once out of range.
```

### 81:BF0B

Return with the fragment still active.

```asm
; Source    M   X   Instruction       Interpretation
81:BF0B   8   8   RTL               ; Resume the small-slot pass.
```

### 84:9FE6

Publish the player freeze.

```asm
; Source    M   X   Instruction       Interpretation
84:9FE6   8   8   LDA #$1E
84:9FE8   8   8   STA $0BAA         ; Set state $1E.
84:9FEB   8   8   STZ $0BAB         ; Clear the substate.
84:9FEE   8   8   STA $0C16         ; Set the latch to $1E.
84:9FF1   8   8   RTL
```

### 84:9FFE

Normal freeze release.

```asm
; Source    M   X   Instruction       Interpretation
84:9FFE   8   8   STZ $0BAA         ; Clear state.
84:A001   8   8   STZ $0BAB         ; Clear substate.
84:A004   8   8   STZ $0C16         ; Clear latch.
84:A007   8   8   RTL
```

### 82:8398

Clear a small-object record.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Clear activity and phase.
82:839C  16   8   STZ $02           ; Clear action and substate.
82:839E  16   8   STZ $0E           ; Clear display and marker.
82:83A0  16   8   SEP #$20
82:83A2   8   8   RTL
```

### 81:BF8F

Attempt four fragment allocations.

```asm
; Source    M   X   Instruction       Interpretation
81:BF8F   8   8   LDA #$04
81:BF91   8   8   STA $0000         ; Start at ordinal four.
81:BF94   8   8   JSL $8282D3       ; Return from allocation with X wide. Later iterations enter here with wide X.
```

### 81:BF98

Emit the admitted fragment and step the ordinal.

```asm
; Source    M   X   Instruction       Interpretation
81:BF98   8  16   BNE $81:C00C      ; The first failure ends the loop with no random draws for missing slots.
81:BF9A   8  16   INC $0000,X
81:BF9D   8  16   LDA #$08
81:BF9F   8  16   STA $000A,X       ; Use small-object ID eight.
81:BFA2   8  16   LDA $0000
81:BFA5   8  16   STA $000B,X       ; Ordinals four through one become nonzero subtypes.
81:BFA8   8  16   DEC A
81:BFA9   8  16   LSR A
81:BFAA   8  16   REP #$20
81:BFAC  16  16   LDA #$0008
81:BFAF  16  16   BCS $81:BFB4      ; Even ordinals add eight to X and odd subtract eight.
81:BFB1  16  16   LDA #$FFF8
81:BFB4  16  16   CLC
81:BFB5  16  16   ADC $05
81:BFB7  16  16   STA $0005,X
81:BFBA  16  16   LDA $0C
81:BFBC  16  16   STA $000C,X       ; Forward the boss address.
81:BFBF  16  16   LDA $0000
81:BFC2  16  16   DEC A
81:BFC3  16  16   LSR A
81:BFC4  16  16   LSR A
81:BFC5  16  16   LDA #$0004
81:BFC8  16  16   BCS $81:BFCD      ; Ordinals four and three add four to Y, two and one subtract four.
81:BFCA  16  16   LDA #$FFFC
81:BFCD  16  16   CLC
81:BFCE  16  16   ADC $08
81:BFD0  16  16   STA $0008,X
81:BFD3  16  16   JSL $849086       ; First random word.
81:BFD7  16  16   AND #$01FF
81:BFDA  16  16   CLC
81:BFDB  16  16   ADC #$0080        ; Add 128 to the low nine bits.
81:BFDE  16  16   PHA
81:BFDF  16  16   LDA $0000
81:BFE2  16  16   INC A
81:BFE3  16  16   LSR A
81:BFE4  16  16   PLA
81:BFE5  16  16   BCS $81:BFEB      ; Use positive velocity on the right and negative on the left.
81:BFE7  16  16   EOR #$FFFF
81:BFEA  16  16   INC A
81:BFEB  16  16   STA $001A,X       ; Store signed horizontal velocity.
81:BFEE  16  16   JSL $849086       ; Second random word.
81:BFF2  16  16   AND #$03FF        ; Select ten bits.
81:BFF5  16  16   PHA
81:BFF6  16  16   LDA $0000
81:BFF9  16  16   DEC A
81:BFFA  16  16   LSR A
81:BFFB  16  16   LSR A
81:BFFC  16  16   PLA
81:BFFD  16  16   BCS $81:C002      ; Keep all ten for the lower pair.
81:BFFF  16  16   AND #$01FF        ; Reduce the upper pair to nine bits.
81:C002  16  16   STA $001C,X       ; Store upward velocity.
81:C005  16  16   SEP #$20
81:C007   8  16   DEC $0000         ; Decrement the scratch ordinal as a byte.
81:C00A   8  16   BNE $81:BF94      ; Repeat while nonzero.
81:C00C   8  16   SEP #$30          ; Restore both byte widths on either exit.
81:C00E   8   8   RTS
```

### 84:9086

Generate the full fragment random value.

```asm
; Source    M   X   Instruction       Interpretation
84:9086  16  16   PHP
84:9087  16  16   REP #$20
84:9089  16  16   LDA $0BA6         ; Read seed.
84:908C  16  16   ASL A
84:908D  16  16   CLC
84:908E  16  16   ADC $0BA6         ; Compute three times the seed modulo 65536.
84:9091  16  16   XBA               ; Exchange the result bytes.
84:9092  16  16   SEP #$20
84:9094   8  16   STA $0BA7         ; Write the new seed high byte.
84:9097   8  16   CLC
84:9098   8  16   ADC $0BA6         ; Add the old seed low byte to the product high byte.
84:909B   8  16   STA $0BA6         ; Write the new seed low byte. The accumulator high byte retains the product low byte.
84:909E   8  16   PLP               ; Restore caller widths.
```

### 84:909F

Return the random word in A.

```asm
; Source    M   X   Instruction       Interpretation
84:909F  16  16   RTL               ; Both registers remain wide.
```

### 80:E585

Publish mapped presses.

```asm
; Source    M   X   Instruction       Interpretation
80:E585   8   8   REP #$20
80:E587  16   8   LDA $0BE0
80:E58A  16   8   EOR #$FFFF        ; Complement the previous mapped word.
80:E58D  16   8   AND $0BDE         ; Keep newly set bits.
80:E590  16   8   STA $0BE2         ; Store both bytes at $0BE2. Freeze tests a word one byte later.
80:E593  16   8   SEP #$20
80:E595   8   8   RTS
```

### 82:81E8

Apply gravity to a sculpture or fragment.

```asm
; Source    M   X   Instruction       Interpretation
82:81E8   8   8   PHP
82:81E9   8   8   REP #$20
82:81EB  16   8   SEC
82:81EC  16   8   LDA $1E
82:81EE  16   8   AND #$00FF        ; Isolate unsigned acceleration.
82:81F1  16   8   SBC $1C           ; Negate acceleration minus speed.
82:81F3  16   8   EOR #$FFFF
82:81F6  16   8   INC A
82:81F7  16   8   STA $1C           ; Store the new signed upward velocity.
82:81F9  16   8   BRA $82:820B      ; Continue to integration.
```

### 82:820B

Integrate both signed speeds.

```asm
; Source    M   X   Instruction       Interpretation
82:820B  16   8   REP #$21
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A           ; Add X speed to the fractional position.
82:8211  16   8   STA $04
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B
82:8219   8   8   BPL $82:821C
82:821B   8   8   DEC A
82:821C   8   8   ADC $06           ; Sign-extend into the page byte with carry.
82:821E   8   8   STA $06
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract upward velocity from the Y position.
82:8227  16   8   STA $07
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000         ; Propagate the sign and borrow.
82:823A   8   8   STA $09
82:823C   8   8   PLP               ; Restore caller status.
```

### 82:823D

Return after two-axis integration.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; Resume the caller with byte widths.
```

### 82:823E

Move puff or settled sculpture horizontally.

```asm
; Source    M   X   Instruction       Interpretation
82:823E   8   8   PHP
82:823F   8   8   REP #$21
82:8241  16   8   LDA $04
82:8243  16   8   ADC $1A           ; Add speed to the low word.
82:8245  16   8   STA $04
82:8247  16   8   SEP #$20
82:8249   8   8   BIT $1B
82:824B   8   8   BMI $82:8255      ; Sign-extend negative speed separately.
82:824D   8   8   LDA $06
82:824F   8   8   ADC #$00          ; Carry into the upper byte.
82:8251   8   8   STA $06
82:8253   8   8   PLP
```

### 82:8254

Return after positive X integration.

```asm
; Source    M   X   Instruction       Interpretation
82:8254   8   8   RTL               ; Carry has propagated into the page byte.
```

### 82:8255

Negative X integration.

```asm
; Source    M   X   Instruction       Interpretation
82:8255   8   8   LDA $06
82:8257   8   8   ADC #$FF          ; Add minus one with carry.
82:8259   8   8   STA $06
82:825B   8   8   PLP
```

### 82:825C

Return after negative X integration.

```asm
; Source    M   X   Instruction       Interpretation
82:825C   8   8   RTL               ; The signed X addition is complete.
```

### 84:9C0E

Inclusive box overlap for a wide X target.

```asm
; Source    M   X   Instruction       Interpretation
84:9C0E   8  16   PHY
84:9C0F   8  16   LDY $20           ; Read the caller descriptor pointer.
84:9C11   8  16   BNE $84:9C16
84:9C13   8  16   PLY
84:9C14   8  16   CLC               ; A null pointer returns carry clear.
84:9C15   8  16   RTL
```

### 84:9C16

Test the target descriptor.

```asm
; Source    M   X   Instruction       Interpretation
84:9C16   8  16   LDY $0020,X
84:9C19   8  16   BNE $84:9C1E
84:9C1B   8  16   PLY
84:9C1C   8  16   CLC               ; A null target also returns carry clear.
84:9C1D   8  16   RTL
```

### 84:9C1E

Compare integer centers with signed box offsets.

```asm
; Source    M   X   Instruction       Interpretation
84:9C1E   8  16   REP #$20
84:9C20  16  16   PHX
84:9C21  16  16   LDA $0005,X
84:9C24  16  16   STA $0004         ; Save target X.
84:9C27  16  16   LDA $0008,X
84:9C2A  16  16   STA $0006
84:9C2D  16  16   LDA $05
84:9C2F  16  16   STA $000C         ; Save caller X.
84:9C32  16  16   LDA $08
84:9C34  16  16   STA $000E
84:9C37  16  16   SEP #$20
84:9C39   8  16   LDA $0011,X
84:9C3C   8  16   STA $0008
84:9C3F   8  16   LDA $11
84:9C41   8  16   STA $0009
84:9C44   8  16   LDY $0020,X       ; Y indexes the target box.
84:9C47   8  16   LDX $20           ; X indexes the caller box.
84:9C49   8  16   PHD
84:9C4A   8  16   PEA $0000
84:9C4D   8  16   PLD               ; Switch D to scratch.
84:9C4E   8  16   LDA $0002,X
84:9C51   8  16   CLC
84:9C52   8  16   ADC $0002,Y       ; Sum byte radii on X.
84:9C55   8  16   STA $00
84:9C57   8  16   STZ $01
84:9C59   8  16   LDA $0003,X
84:9C5C   8  16   CLC
84:9C5D   8  16   ADC $0003,Y       ; Sum byte radii on Y.
84:9C60   8  16   STA $02
84:9C62   8  16   STZ $03
84:9C64   8  16   REP #$21
84:9C66  16  16   LDA $0000,Y
84:9C69  16  16   AND #$00FF
84:9C6C  16  16   BIT #$0080
84:9C6F  16  16   BEQ $84:9C74
84:9C71  16  16   ORA #$FF00
84:9C74  16  16   BIT $07
84:9C76  16  16   BVC $84:9C7C      ; Reflect the first signed offset when facing is set.
84:9C78  16  16   EOR #$FFFF
84:9C7B  16  16   INC A
84:9C7C  16  16   STA $0A
84:9C7E  16  16   STZ $10
84:9C80  16  16   LDA $0000,X
84:9C83  16  16   AND #$00FF
84:9C86  16  16   BIT #$0080
84:9C89  16  16   BEQ $84:9C8E
84:9C8B  16  16   ORA #$FF00
84:9C8E  16  16   BIT $08
84:9C90  16  16   BVC $84:9C96      ; Reflect the second offset independently.
84:9C92  16  16   EOR #$FFFF
84:9C95  16  16   INC A
84:9C96  16  16   ADC $0C
84:9C98  16  16   SEC
84:9C99  16  16   SBC $04
84:9C9B  16  16   SEC
84:9C9C  16  16   SBC $0A
84:9C9E  16  16   BPL $84:9CA6      ; Take absolute X separation.
84:9CA0  16  16   DEC $10
84:9CA2  16  16   EOR #$FFFF
84:9CA5  16  16   INC A
84:9CA6  16  16   STA $04
84:9CA8  16  16   LDA $00
84:9CAA  16  16   SEC
84:9CAB  16  16   SBC $04           ; Carry includes equality at the horizontal boundary.
84:9CAD  16  16   INC A
84:9CAE  16  16   STA $04
84:9CB0  16  16   BIT $0F
84:9CB2  16  16   BMI $84:9CB8
84:9CB4  16  16   EOR #$FFFF
84:9CB7  16  16   INC A
84:9CB8  16  16   STA $00
84:9CBA  16  16   BCC $84:9D01      ; Reject if wider than the sum.
84:9CBC  16  16   LDA $0001,Y
84:9CBF  16  16   AND #$00FF
84:9CC2  16  16   BIT #$0080
84:9CC5  16  16   BEQ $84:9CCA
84:9CC7  16  16   ORA #$FF00
84:9CCA  16  16   STA $0A
84:9CCC  16  16   STZ $10
84:9CCE  16  16   LDA $0001,X
84:9CD1  16  16   AND #$00FF
84:9CD4  16  16   BIT #$0080
84:9CD7  16  16   BEQ $84:9CDC
84:9CD9  16  16   ORA #$FF00
84:9CDC  16  16   CLC
84:9CDD  16  16   ADC $0E
84:9CDF  16  16   SEC
84:9CE0  16  16   SBC $06
84:9CE2  16  16   SEC
84:9CE3  16  16   SBC $0A
84:9CE5  16  16   BPL $84:9CED      ; Take absolute Y separation.
84:9CE7  16  16   DEC $10
84:9CE9  16  16   EOR #$FFFF
84:9CEC  16  16   INC A
84:9CED  16  16   STA $06
84:9CEF  16  16   LDA $02
84:9CF1  16  16   SEC
84:9CF2  16  16   SBC $06           ; Carry includes equality at the vertical boundary.
84:9CF4  16  16   INC A
84:9CF5  16  16   STA $06
84:9CF7  16  16   BIT $0F
84:9CF9  16  16   BMI $84:9CFF
84:9CFB  16  16   EOR #$FFFF
84:9CFE  16  16   INC A
84:9CFF  16  16   STA $02
84:9D01  16  16   SEP #$20
84:9D03   8  16   PLD               ; Restore D and both indexes without changing the result carry.
84:9D04   8  16   PLX
84:9D05   8  16   PLY
84:9D06   8  16   RTL
```

### 84:9B43

Check sculpture against the player projectile pool.

```asm
; Source    M   X   Instruction       Interpretation
84:9B43   8   8   REP #$10
84:9B45   8  16   LDA $27
84:9B47   8  16   AND #$7F
84:9B49   8  16   STA $27           ; Strip HP bit seven.
84:9B4B   8  16   BEQ $84:9B79      ; Zero HP returns zero.
84:9B4D   8  16   LDA $30
84:9B4F   8  16   BNE $84:9B79      ; A contact lock skips this scan.
84:9B51   8  16   LDA $0E
84:9B53   8  16   BEQ $84:9B79      ; Skip out of range.
84:9B55   8  16   LDX #$1228        ; Begin at $1228.
84:9B58   8  16   SEP #$20
84:9B5A   8  16   LDA $0000,X
84:9B5D   8  16   BEQ $84:9B6D      ; Skip inactive shots.
84:9B5F   8  16   LDA $0030,X
84:9B62   8  16   BNE $84:9B6D      ; Skip locked shots.
84:9B64   8  16   JSL $849C0E
84:9B68   8  16   BCC $84:9B6D      ; Test the next record on a miss.
84:9B6A   8  16   JMP $9E10         ; Resolve the first overlap.
```

### 84:9B6D

Advance or return no hit.

```asm
; Source    M   X   Instruction       Interpretation
84:9B6D   8  16   REP #$21
84:9B6F  16  16   TXA
84:9B70  16  16   ADC #$0040        ; Stride $40.
84:9B73  16  16   TAX
84:9B74  16  16   CMP #$1428
84:9B77  16  16   BCC $84:9B58      ; Stop before the enemy projectile pool.
84:9B79  16  16   SEP #$30          ; Restore byte widths, including early returns.
84:9B7B   8   8   LDA #$00          ; Return zero.
84:9B7D   8   8   RTL
```

### 84:9E10

Resolve the sculpture response row.

```asm
; Source    M   X   Instruction       Interpretation
84:9E10   8  16   REP #$20
84:9E12  16  16   STX $1F1E
84:9E15  16  16   LDA $000A,X       ; Read the incoming shot ID.
84:9E18  16  16   AND #$00FF
84:9E1B  16  16   STA $0000
84:9E1E  16  16   LDA $28           ; Read sculpture response three.
84:9E20  16  16   AND #$00FF
84:9E23  16  16   ASL A
84:9E24  16  16   TAY
84:9E25  16  16   LDA $EF37,Y       ; Fetch the relative word at $86EF3D.
84:9E28  16  16   CLC
84:9E29  16  16   ADC $0000         ; Add shot ID.
84:9E2C  16  16   TAY
84:9E2D  16  16   SEP #$20
84:9E2F   8  16   STZ $0005
84:9E32   8  16   LDA $0000
84:9E35   8  16   STA $1F1D
84:9E38   8  16   LDA #$01
84:9E3A   8  16   STA $0004
84:9E3D   8  16   LDA #$00
84:9E3F   8  16   XBA
84:9E40   8  16   LDA $EF37,Y       ; Read a byte relative to $86EF37.
84:9E43   8  16   BPL $84:9E53      ; Sculpture row entries zero through 29 take the ordinary branch.
84:9E45   8  16   STX $0000
84:9E48   8  16   AND #$7F
84:9E4A   8  16   TAX
84:9E4B   8  16   JSR ($9EE5,X)     ; Other rows can use a special handler.
84:9E4E   8  16   LDX $0000
84:9E51   8  16   BRA $84:9EA4
```

### 84:9E53

Resolve ordinary damage.

```asm
; Source    M   X   Instruction       Interpretation
84:9E53   8  16   BNE $84:9E58
84:9E55   8  16   STZ $0004         ; Zero damage clears the provisional response.
84:9E58   8  16   LDA $1F1D
84:9E5B   8  16   CMP #$19
84:9E5D   8  16   BEQ $84:9E63
84:9E5F   8  16   CMP #$1A
84:9E61   8  16   BNE $84:9E69
84:9E63   8  16   LDA #$3C
84:9E65   8  16   JSL $8088A2
84:9E69   8  16   LDA $27           ; Read HP.
84:9E6B   8  16   AND #$7F
84:9E6D   8  16   SEC
84:9E6E   8  16   SBC $EF37,Y       ; Subtract the row entry.
84:9E71   8  16   BMI $84:9E94      ; Negative or zero remaining HP takes the destructive path.
84:9E73   8  16   BEQ $84:9E94
84:9E75   8  16   STA $27           ; Store surviving HP.
84:9E77   8  16   LDA #$11
84:9E79   8  16   JSL $8088A2
84:9E7D   8  16   LDA #$08
84:9E7F   8  16   STA $0001,X       ; Set incoming shot phase eight.
84:9E82   8  16   STZ $0002,X
84:9E85   8  16   STZ $0003,X
84:9E88   8  16   LDA $000A,X
84:9E8B   8  16   CMP #$1D
84:9E8D   8  16   BEQ $84:9EA0      ; ID $1D skips incrementing the contact lock.
84:9E8F   8  16   INC $0030,X       ; Otherwise increment it.
84:9E92   8  16   BRA $84:9EA0
```

### 84:9E94

Lethal damage.

```asm
; Source    M   X   Instruction       Interpretation
84:9E94   8  16   STZ $27
84:9E96   8  16   LDA #$FF
84:9E98   8  16   STA $0004         ; Set response $FF.
84:9E9B   8  16   LDA #$06
84:9E9D   8  16   STA $0001,X       ; Set the incoming shot phase to six.
```

### 84:9EA0

Mark contact and derive response direction.

```asm
; Source    M   X   Instruction       Interpretation
84:9EA0   8  16   LDA #$80
84:9EA2   8  16   TSB $27           ; Set HP bit seven.
84:9EA4   8  16   LDA #$00
84:9EA6   8  16   STA $1F1B
84:9EA9   8  16   LDY $001A,X
84:9EAC   8  16   BEQ $84:9EB7      ; Stationary shots need a position comparison.
84:9EAE   8  16   BPL $84:9EC0      ; Positive X speed keeps direction zero.
84:9EB0   8  16   LDA #$40
84:9EB2   8  16   STA $1F1B         ; Negative sets bit six.
84:9EB5   8  16   BRA $84:9EC0
```

### 84:9EB7

Compare positions for a stationary shot.

```asm
; Source    M   X   Instruction       Interpretation
84:9EB7   8  16   LDY $0005,X
84:9EBA   8  16   CPY $05
84:9EBC   8  16   BCC $84:9EC0      ; Left keeps zero.
84:9EBE   8  16   BRA $84:9EB0      ; Otherwise set bit six.
```

### 84:9EC0

Return the saved damage result.

```asm
; Source    M   X   Instruction       Interpretation
84:9EC0   8  16   LDA $0004
84:9EC3   8  16   PHA               ; Save the zero, one or $FF response.
84:9EC4   8  16   LDA $0005
84:9EC7   8  16   PHA
84:9EC8   8  16   PHX
84:9EC9   8  16   JSL $84A544       ; Calculate contact information.
84:9ECD   8  16   PLX
84:9ECE   8  16   REP #$20
84:9ED0  16  16   LDA $0000
84:9ED3  16  16   STA $0033,X       ; Store X on the shot.
84:9ED6  16  16   LDA $0002
84:9ED9  16  16   STA $0035,X       ; Store Y.
84:9EDC  16  16   SEP #$30          ; Restore byte widths.
84:9EDE   8   8   PLA
84:9EDF   8   8   BEQ $84:9EE3
84:9EE1   8   8   SEP #$40
84:9EE3   8   8   PLA               ; Pull the response last, so the calling phase can branch on N and Z.
84:9EE4   8   8   RTL
```

### 81:F4C6

Independent clear of the byte after mapped presses.

```asm
; Source    M   X   Instruction       Interpretation
81:F4C6   8   8   STZ $0BE4         ; This is an absolute write, outside the controller mapper.
```

### 81:F5CB

Independent write to that adjacent byte.

```asm
; Source    M   X   Instruction       Interpretation
81:F5CB  16  16   SEP #$20
81:F5CD   8  16   LDA #$01
81:F5CF   8  16   STA $0BE4         ; A separate contact path can write one to $0BE4.
81:F5D2   8  16   LDA #$08
81:F5D4   8  16   STA $0BD7
```

### 80:D556

Type three boss dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; ID two selects the boss veneer in table $F8F3.
```

### 80:F9D1

Chill Penguin boss veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:F9D1   8   8   JSL $81B50C       ; Enter the boss phase table.
80:F9D5   8   8   RTS
```

### 81:B50C

Chill Penguin phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
81:B50C   8   8   LDX $01
81:B50E   8   8   JMP ($B511,X)     ; Follow the combat entry at offset four.
```

## Sources

- `docs/parity/native-dispatch/x1.md`
- `docs/parity/native-code/x1/x1-chill-penguin.md`
- `docs/parity/penguin-fight/README.md`
- `docs/parity/native-code/x1/x1-interrupts.md`
- `XSharp.Tests/ChillPenguinAttackTests.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/ChillPenguin/PenguinSnow.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/ChillPenguin/PenguinSculpture.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/ChillPenguin/PenguinIce.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/ChillPenguin/PenguinFrozenBlock.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/ChillPenguin/ChillPenguin.cs`

## Open questions

- The existing fight notes and PenguinFrozenBlock.AdvanceTimer describe high-byte input edges. The native word at $0BE3 also includes $0BE4, outside the mapped press word. Separate code clears and sets this neighbor. Whether it is ever set during Penguin capture is unresolved. The first active timer update also tests input immediately, while OnSpawn starts at 299.
- PenguinIce.SpawnFragments requests four objects unconditionally. The ROM takes two random draws per admitted fragment and stops on the first unavailable small slot, so pool pressure could change later attack choices. The fight trace was not rerun.
- Growth ends on a negative script marker. The managed constant of 56 updates was not independently timed. The native settled phase tests its owner after wind movement, while PenguinSculpture has a general boss touch callback. Engine scheduling and reachability of differing cases remain untested.

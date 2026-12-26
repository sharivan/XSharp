# X1 — D-Rex encounter, enemy $61 created by $62 and its linked projectile $2A

No direct family 3 placement selects $61. The D-Rex record [11,88,3,98,0,4576,640] in decimal selects $62. That controller resets its own coordinates, then on the second cleared $1F27 gate tries once to create $61. A successful pair exchanges slot addresses and coordinates a timed attack through $1F40/$1F41. The child runs its action before contact and hit checks, then independently services its hit timer. Its negative hit response schedules action $10, observed directly by $62. The attack emits $2A through a separate table. A shared cancellation signal comes from $61. The paired scan through $88:B689 (file $043689) tests a center hit before the HUD changes its slot pointer. The child releases progression three 552 updates after the last HP is lost with the even clock used here.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Enemy $62 | +$35 | 2 | Child slot address written only after a successful claim. | `88:C31E`, `88:C3A8`, `88:C203` |
| Enemy $61 | +$37 | 2 | Parent direct page, retained as a 16-bit address. | `88:C323`, `88:B9E4`, `88:BCDC`, `88:BD14` |
| Enemy $61 | +$01 | 1 | Phase offset in the three-word table. | `88:B689`, `88:B74F` |
| Enemy $61 | +$02 | 1 | Action, then terminal step in phase four. Also polled by the parent. | `88:B6D9`, `88:B6F7`, `88:C3AA`, `88:B751`, `88:BBBB` |
| Enemy $61 | +$03 | 1 | Action-local latch or even dispatch offset. One increment uses word width. | `88:B7C8`, `88:B7E2`, `88:B8DB`, `88:BA9E`, `88:BB73` |
| Enemy $61 | +$05 | 2 | Integer X copied from parent, checked against run bounds and parent position. | `88:C328`, `88:B93E`, `88:BCE2` |
| Enemy $61 | +$08 | 2 | Integer Y, sometimes corrected with only a low-byte write. | `88:C32D`, `88:B81E`, `88:B998`, `88:BA24` |
| Enemy $61 | +$1A | 2 | Horizontal velocity, doubled below half health for two actions. | `88:B90A`, `88:B918`, `88:B988` |
| Enemy $61 | +$1C | 2 | Vertical velocity subtracted from position by vertical movement. | `88:B835`, `88:B854`, `88:B97A`, `88:BAEB` |
| Enemy $61 | +$26 | 1 | Contact value, temporarily raised during interception. | `88:B6B2`, `88:BA03`, `88:BA4A` |
| Enemy $61 | +$27 | 1 | Health initialized to 32 and masked to seven bits for speed and delay checks. | `88:B6AC`, `88:B90E`, `88:B97E`, `88:BB46` |
| Enemy $61 | +$33 | 1 | Countdown reused by action steps and termination. | `88:B734`, `88:B7CE`, `88:BB2E`, `88:BB50`, `88:BC87` |
| Enemy $61 | +$34 | 1 | Bit six suppresses one post-action service. | `88:B70E`, `88:B800`, `88:B811` |
| Enemy $61 | +$35 | 1 | Independent 60-tick hit countdown. | `88:B780`, `88:B790`, `88:B7A7` |
| Enemy $61 | +$36 | 1 | Saved +$11 attribute byte. | `88:B6C4`, `88:B7A0`, `88:BB52` |
| Enemy $61 | +$39 | 1 | Offset of a 16-byte action row, maximum $50. | `88:B8D1`, `88:B8EA`, `88:B8EE` |
| Enemy $61 | +$3A | 1 | Offset of a 16-byte repeat row, maximum $20. | `88:BACA`, `88:BB6B`, `88:BB82`, `88:BB86` |
| Enemy $61 | +$3B | 1 | Qualifying interception count reset at a run boundary. | `88:B948`, `88:BD02` |
| Enemy $61 | +$3C | 1 | Independent reaction selector. | `88:B705`, `88:B761`, `88:B76E`, `88:B794` |
| Enemy $61 | +$3D | 1 | Terminal ramp from one to 31. | `88:BC5F`, `88:BC79` |
| WRAM | $1F3F | 1 | Release for interception and terminal handling. | `88:B9DF`, `88:BA93`, `88:B747`, `88:BC9F`, `88:C20C` |
| WRAM | $1F40 | 1 | Parent contributes $40 and child $80. Both compare with $C0. | `88:BACC`, `88:BB12`, `88:BB21`, `88:C25F`, `88:C26A` |
| WRAM | $1F41 | 1 | Child reports completion to the parent. | `88:BB95`, `88:BBAC`, `88:C283` |
| WRAM | $1F42 | 1 | Nonzero requests projectile termination after its action. | `88:B74A`, `88:BDE5` |
| Projectile $2A | +$0B | 1 | Zero for the first spawn and one for the secondary. | `88:BD52`, `88:BDD3` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D50D` | `46 D5` | `80` | `80:D546` | `80:D50C` | Save positions before table dispatch. |
| `80:F7E7` | `C6 F8` | `80` | `80:F8C6` | `80:D4FD` | Projectile $2A bridge word. |
| `80:F8C7` | `B4 BD 88` | encoded | `88:BDB4` | `80:F8C6` | Projectile long target. |
| `80:F9B5` | `AC FB` | `80` | `80:FBAC` | `80:D55A` | Selector $61 indexes the bank-$80 table at $F8F3 + 2 * $61. |
| `80:F9B7` | `B1 FB` | `80` | `80:FBB1` | `80:D55A` | Adjacent word for the staged parent at $F8F3 + 2 * $62. |
| `80:FBAD` | `89 B6 88` | encoded | `88:B689` | `80:FBAC` | Long call to the assigned controller. |
| `80:FBB2` | `48 BF 88` | encoded | `88:BF48` | `80:FBB1` | Parent long target. |
| `88:B68E` | `94 B6` | `88` | `88:B694` | `88:B68B` | Child phase offset $00 selects the word in bank $88. |
| `88:B690` | `C7 B6` | `88` | `88:B6C7` | `88:B68B` | Child phase offset $02 selects the word in bank $88. |
| `88:B692` | `BB BB` | `88` | `88:BBBB` | `88:B68B` | Child phase offset $04 selects the word in bank $88. |
| `88:B695` | `7D 82 82` | encoded | `82:827D` | `88:B694` | Common initialization. |
| `88:B6E3` | `D0 D7 82` | encoded | `82:D7D0` | `88:B6E2` | Player contact test. |
| `88:B6EE` | `43 9B 84` | encoded | `84:9B43` | `88:B6ED` | Hit status used for three-way branch. |
| `88:B70C` | `61 B7` | `88` | `88:B761` | `88:B70B` | Reaction switch. |
| `88:B717` | `B4 80 82` | encoded | `82:80B4` | `88:B716` | Common submission tail. |
| `88:B71A` | `BA B7` | `88` | `88:B7BA` | `88:B6DB` | Child action offset $00 selects the word in bank $88. |
| `88:B71C` | `E2 B7` | `88` | `88:B7E2` | `88:B6DB` | Child action offset $02 selects the word in bank $88. |
| `88:B71E` | `6C B8` | `88` | `88:B86C` | `88:B6DB` | Child action offset $04 selects the word in bank $88. |
| `88:B720` | `BB B8` | `88` | `88:B8BB` | `88:B6DB` | Child action offset $06 selects the word in bank $88. |
| `88:B722` | `F5 B8` | `88` | `88:B8F5` | `88:B6DB` | Child action offset $08 selects the word in bank $88. |
| `88:B724` | `57 B9` | `88` | `88:B957` | `88:B6DB` | Child action offset $0A selects the word in bank $88. |
| `88:B726` | `9E BA` | `88` | `88:BA9E` | `88:B6DB` | Child action offset $0C selects the word in bank $88. |
| `88:B728` | `CC B9` | `88` | `88:B9CC` | `88:B6DB` | Child action offset $0E selects the word in bank $88. |
| `88:B72A` | `2C B7` | `88` | `88:B72C` | `88:B6DB` | Child action offset $10 selects the word in bank $88. |
| `88:B766` | `88 B7` | `88` | `88:B788` | `88:B763` | Reaction offset $00 selects the word in bank $88. |
| `88:B768` | `6C B7` | `88` | `88:B76C` | `88:B763` | Reaction offset $02 selects the word in bank $88. |
| `88:B76A` | `89 B7` | `88` | `88:B789` | `88:B763` | Reaction offset $04 selects the word in bank $88. |
| `88:B7E7` | `ED B7` | `88` | `88:B7ED` | `88:B7E4` | Initial bounce step offset $00 selects the word in bank $88. |
| `88:B7E9` | `07 B8` | `88` | `88:B807` | `88:B7E4` | Initial bounce step offset $02 selects the word in bank $88. |
| `88:B7EB` | `59 B8` | `88` | `88:B859` | `88:B7E4` | Initial bounce step offset $04 selects the word in bank $88. |
| `88:B871` | `77 B8` | `88` | `88:B877` | `88:B86E` | Rise step offset $00 selects the word in bank $88. |
| `88:B873` | `8A B8` | `88` | `88:B88A` | `88:B86E` | Rise step offset $02 selects the word in bank $88. |
| `88:B875` | `9D B8` | `88` | `88:B89D` | `88:B86E` | Rise step offset $04 selects the word in bank $88. |
| `88:B91E` | `DA BC` | `88` | `88:BCDA` | `88:B91D` | Two distance checks and a quota. |
| `88:B95C` | `62 B9` | `88` | `88:B962` | `88:B959` | Diagonal step offset $00 selects the word in bank $88. |
| `88:B95E` | `8F B9` | `88` | `88:B98F` | `88:B959` | Diagonal step offset $02 selects the word in bank $88. |
| `88:B960` | `AE B9` | `88` | `88:B9AE` | `88:B959` | Diagonal step offset $04 selects the word in bank $88. |
| `88:B9D1` | `DB B9` | `88` | `88:B9DB` | `88:B9CE` | Interception step offset $00 selects the word in bank $88. |
| `88:B9D3` | `F8 B9` | `88` | `88:B9F8` | `88:B9CE` | Interception step offset $02 selects the word in bank $88. |
| `88:B9D5` | `19 BA` | `88` | `88:BA19` | `88:B9CE` | Interception step offset $04 selects the word in bank $88. |
| `88:B9D7` | `65 BA` | `88` | `88:BA65` | `88:B9CE` | Interception step offset $06 selects the word in bank $88. |
| `88:B9D9` | `80 BA` | `88` | `88:BA80` | `88:B9CE` | Interception step offset $08 selects the word in bank $88. |
| `88:B9F9` | `12 BD` | `88` | `88:BD12` | `88:B9F8` | Measure alignment. |
| `88:BAA3` | `B3 BA` | `88` | `88:BAB3` | `88:BAA0` | Combined attack step offset $00 selects the word in bank $88. |
| `88:BAA5` | `D0 BA` | `88` | `88:BAD0` | `88:BAA0` | Combined attack step offset $02 selects the word in bank $88. |
| `88:BAA7` | `FF BA` | `88` | `88:BAFF` | `88:BAA0` | Combined attack step offset $04 selects the word in bank $88. |
| `88:BAA9` | `21 BB` | `88` | `88:BB21` | `88:BAA0` | Combined attack step offset $06 selects the word in bank $88. |
| `88:BAAB` | `38 BB` | `88` | `88:BB38` | `88:BAA0` | Combined attack step offset $08 selects the word in bank $88. |
| `88:BAAD` | `5C BB` | `88` | `88:BB5C` | `88:BAA0` | Combined attack step offset $0A selects the word in bank $88. |
| `88:BAAF` | `89 BB` | `88` | `88:BB89` | `88:BAA0` | Combined attack step offset $0C selects the word in bank $88. |
| `88:BAB1` | `99 BB` | `88` | `88:BB99` | `88:BAA0` | Combined attack step offset $0E selects the word in bank $88. |
| `88:BB31` | `32 BD` | `88` | `88:BD32` | `88:BB30` | Create primary projectile. |
| `88:BBC0` | `CC BB` | `88` | `88:BBCC` | `88:BBBD` | Terminal step offset $00 selects the word in bank $88. |
| `88:BBC2` | `F2 BB` | `88` | `88:BBF2` | `88:BBBD` | Terminal step offset $02 selects the word in bank $88. |
| `88:BBC4` | `30 BC` | `88` | `88:BC30` | `88:BBBD` | Terminal step offset $04 selects the word in bank $88. |
| `88:BBC6` | `6C BC` | `88` | `88:BC6C` | `88:BBBD` | Terminal step offset $06 selects the word in bank $88. |
| `88:BBC8` | `B5 BC` | `88` | `88:BCB5` | `88:BBBD` | Terminal step offset $08 selects the word in bank $88. |
| `88:BBCA` | `D6 BC` | `88` | `88:BCD6` | `88:BBBD` | Terminal step offset $0A selects the word in bank $88. |
| `88:BCD7` | `98 83 82` | encoded | `82:8398` | `88:BCD6` | Common slot cleanup. |
| `88:BD42` | `58 83 82` | encoded | `82:8358` | `88:BD41` | Eight-slot allocation. |
| `88:BDB9` | `BF BD` | `88` | `88:BDBF` | `88:BDB6` | Projectile phase offset $00 selects the word in bank $88. |
| `88:BDBB` | `E0 BD` | `88` | `88:BDE0` | `88:BDB6` | Projectile phase offset $02 selects the word in bank $88. |
| `88:BDBD` | `44 BF` | `88` | `88:BF44` | `88:BDB6` | Projectile phase offset $04 selects the word in bank $88. |
| `88:BDF6` | `06 BE` | `88` | `88:BE06` | `88:BDE2` | Projectile action offset $00 selects the word in bank $88. |
| `88:BDF8` | `31 BE` | `88` | `88:BE31` | `88:BDE2` | Projectile action offset $02 selects the word in bank $88. |
| `88:BDFA` | `4F BE` | `88` | `88:BE4F` | `88:BDE2` | Projectile action offset $04 selects the word in bank $88. |
| `88:BDFC` | `71 BE` | `88` | `88:BE71` | `88:BDE2` | Projectile action offset $06 selects the word in bank $88. |
| `88:BDFE` | `91 BE` | `88` | `88:BE91` | `88:BDE2` | Projectile action offset $08 selects the word in bank $88. |
| `88:BE00` | `BB BE` | `88` | `88:BEBB` | `88:BDE2` | Projectile action offset $0A selects the word in bank $88. |
| `88:BE02` | `E3 BE` | `88` | `88:BEE3` | `88:BDE2` | Projectile action offset $0C selects the word in bank $88. |
| `88:BE04` | `28 BF` | `88` | `88:BF28` | `88:BDE2` | Projectile action offset $0E selects the word in bank $88. |
| `88:BE2A` | `28 BD` | `88` | `88:BD28` | `88:BE29` | Launch an additional $2A at the current coordinates. |
| `88:BF4D` | `53 BF` | `88` | `88:BF53` | `88:BF4A` | Parent phase offset $00 selects the word in bank $88. |
| `88:BF4F` | `E7 BF` | `88` | `88:BFE7` | `88:BF4A` | Parent phase offset $02 selects the word in bank $88. |
| `88:BF51` | `8F C2` | `88` | `88:C28F` | `88:BF4A` | Parent phase offset $04 selects the word in bank $88. |
| `88:BF58` | `5E BF` | `88` | `88:BF5E` | `88:BF55` | Parent setup offset $00 selects the word in bank $88. |
| `88:BF5A` | `B4 BF` | `88` | `88:BFB4` | `88:BF55` | Parent setup offset $02 selects the word in bank $88. |
| `88:BF5C` | `CC BF` | `88` | `88:BFCC` | `88:BF55` | Parent setup offset $04 selects the word in bank $88. |
| `88:BFDD` | `10 C3` | `88` | `88:C310` | `88:BFDC` | Request the paired actor. |
| `88:BFE8` | `A6 C3` | `88` | `88:C3A6` | `88:BFE7` | Read child action. |
| `88:C01F` | `2D C0` | `88` | `88:C02D` | `88:BFF7` | Parent action offset $00 selects the word in bank $88. |
| `88:C021` | `57 C0` | `88` | `88:C057` | `88:BFF7` | Parent action offset $02 selects the word in bank $88. |
| `88:C023` | `D1 C0` | `88` | `88:C0D1` | `88:BFF7` | Parent action offset $04 selects the word in bank $88. |
| `88:C025` | `1B C1` | `88` | `88:C11B` | `88:BFF7` | Parent action offset $06 selects the word in bank $88. |
| `88:C027` | `31 C1` | `88` | `88:C131` | `88:BFF7` | Parent action offset $08 selects the word in bank $88. |
| `88:C029` | `CE C1` | `88` | `88:C1CE` | `88:BFF7` | Parent action offset $0A selects the word in bank $88. |
| `88:C02B` | `18 C2` | `88` | `88:C218` | `88:BFF7` | Parent action offset $0C selects the word in bank $88. |
| `88:C21D` | `27 C2` | `88` | `88:C227` | `88:C21A` | Parent combination step offset $00 selects the word in bank $88. |
| `88:C21F` | `3F C2` | `88` | `88:C23F` | `88:C21A` | Parent combination step offset $02 selects the word in bank $88. |
| `88:C221` | `6A C2` | `88` | `88:C26A` | `88:C21A` | Parent combination step offset $04 selects the word in bank $88. |
| `88:C223` | `7A C2` | `88` | `88:C27A` | `88:C21A` | Parent combination step offset $06 selects the word in bank $88. |
| `88:C225` | `83 C2` | `88` | `88:C283` | `88:C21A` | Parent combination step offset $08 selects the word in bank $88. |
| `88:C311` | `21 83 82` | encoded | `82:8321` | `88:C310` | Regular enemy pool search. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D4F9

Separate projectile table.

```asm
; Source    M   X   Instruction       Interpretation
80:D4F9   8   8   LDA $0A
80:D4FB   8   8   ASL A
80:D4FC   8   8   TAX
80:D4FD   8   8   JMP ($F793,X)     ; Use $F793 plus twice the projectile selector.
```

### 80:D500

Regular update loop.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68
80:D505  16   8   TCD               ; Use each slot address as direct page.
80:D506  16   8   SEP #$30          ; Force byte accumulator and indices.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F
80:D50C   8   8   JSR $D546         ; Process a nonempty slot.
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040
80:D515  16   8   CMP #$1228        ; Scan in $40 steps to the exclusive end.
80:D518  16   8   BCC $80:D505
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D546

Save integer positions.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Copy X for this update.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Copy Y.
80:D550  16   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear bit seven of +$0E before reading the ID.
```

### 80:D556

Byte-indexed dispatcher for this pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D556   8   8   LDA $0A           ; Read the slot-local selector.
80:D558   8   8   ASL A             ; Double the byte ID for a two-byte program-bank table.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Dispatch using a word in bank $80 at $F8F3 plus this displacement.
```

### 80:F8C6

Projectile bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F8C6   8   8   JSL $88BDB4       ; Enter the associated projectile controller.
80:F8CA   8   8   RTS               ; Return to the pool scan.
```

### 80:FBAC

Program-bank bridge for the assigned selector.

```asm
; Source    M   X   Instruction       Interpretation
80:FBAC   8   8   JSL $88B689       ; Call the long handler with the corresponding slot selected by D.
80:FBB0   8   8   RTS               ; Return through the original short frame.
```

### 80:FBB1

Parent bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FBB1   8   8   JSL $88BF48       ; Enter the controller named by the single stage-11 record.
80:FBB5   8   8   RTS               ; Unwind the local call.
```

### 82:8321

Bounded scan over fifteen $40-byte records.

```asm
; Source    M   X   Instruction       Interpretation
82:8321   8   8   REP #$30
82:8323  16  16   LDX #$0E68        ; First direct page is $0E68.
82:8326  16  16   LDA $0000,X       ; A free slot has a zero leading word.
82:8329  16  16   BEQ $82:833B
82:832B  16  16   TXA
82:832C  16  16   CLC
82:832D  16  16   ADC #$0040        ; Step one record.
82:8330  16  16   TAX
82:8331  16  16   CPX #$1228        ; Stop before $1228.
82:8334  16  16   BCC $82:8326
82:8336  16  16   SEP #$20
82:8338   8  16   LDA #$01          ; Failure clears Z with A = 1.
82:833A   8  16   RTL
```

### 82:833B

Slot found.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Preserve the zero comparison result while shrinking A and leaving X wide.
82:833D   8  16   RTL
```

### 82:8358

Projectile slot scan.

```asm
; Source    M   X   Instruction       Interpretation
82:8358   8   8   REP #$30
82:835A  16  16   LDX #$1428        ; Start at $1428.
82:835D  16  16   LDA $0000,X
82:8360  16  16   BEQ $82:833B      ; Free leading word returns through $82833B.
82:8362  16  16   TXA
82:8363  16  16   CLC
82:8364  16  16   ADC #$0040        ; Advance by $40.
82:8367  16  16   TAX
82:8368  16  16   CPX #$1628        ; Stop before $1628.
82:836B  16  16   BCC $82:835D
82:836D  16  16   SEP #$20
82:836F   8  16   LDA #$01          ; Report failure with one.
82:8371   8  16   RTL
```

### 88:B689

Child entry.

```asm
; Source    M   X   Instruction       Interpretation
88:B689   8   8   LDX $01           ; Read the phase byte.
88:B68B   8   8   JMP ($B68E,X)     ; Use the phase as a byte offset, with no further doubling.
```

### 88:B694

Child setup.

```asm
; Source    M   X   Instruction       Interpretation
88:B694   8   8   JSL $82827D       ; Shared initialization.
88:B698   8   8   LDA #$02
88:B69A   8   8   STA $12
88:B69C   8   8   LDA #$06
88:B69E   8   8   STA $28           ; Set +$28 to six.
88:B6A0   8   8   STZ $35           ; Clear hit timer, reaction, flags and two selection counters.
88:B6A2   8   8   STZ $3C
88:B6A4   8   8   STZ $34
88:B6A6   8   8   STZ $39
88:B6A8   8   8   STZ $3B
88:B6AA   8   8   LDA #$20
88:B6AC   8   8   STA $27           ; Load 32 into the health field.
88:B6AE   8   8   STA $2F
88:B6B0   8   8   LDA #$04
88:B6B2   8   8   STA $26           ; Set contact value four.
88:B6B4   8   8   LDA #$9D
88:B6B6   8   8   STA $20
88:B6B8   8   8   LDA #$D5
88:B6BA   8   8   STA $21           ; Complete the $D59D word.
88:B6BC   8   8   LDA $7F8398
88:B6C0   8   8   ORA #$30
88:B6C2   8   8   STA $11
88:B6C4   8   8   STA $36           ; Preserve the attribute byte for restoration.
88:B6C6   8   8   RTL
```

### 88:B6C7

Active action, contact, then hit classification.

```asm
; Source    M   X   Instruction       Interpretation
88:B6C7   8   8   LDA $0BCF
88:B6CA   8   8   CMP #$80
88:B6CC   8   8   BNE $88:B6D9      ; Only exact $80 at $0BCF requests the preliminary service.
88:B6CE   8   8   REP #$10
88:B6D0   8  16   LDY #$019C
88:B6D3   8  16   JSL $828011
88:B6D7   8  16   SEP #$10
88:B6D9   8   8   LDX $02
88:B6DB   8   8   JSR ($B71A,X)     ; Call one of nine actions before checking contact.
88:B6DE   8   8   LDA #$80
88:B6E0   8   8   STA $2C
88:B6E2   8   8   JSL $82D7D0       ; Test against the player.
88:B6E6   8   8   LDA $0BCF
88:B6E9   8   8   AND #$7F
88:B6EB   8   8   BEQ $88:B70B      ; A zero low-seven-bit health value skips hit handling.
88:B6ED   8   8   JSL $849B43       ; At t246, point (4543,635) overlaps $D59D. HP two selects row five and a sixty-count timer. Player HP zero or $80 suppresses the receiver.
88:B6F1   8   8   BEQ $88:B707      ; Zero bypasses reaction selection.
88:B6F3   8   8   BPL $88:B703      ; Positive arms the independent hit response.
88:B6F5   8   8   LDA #$10
88:B6F7   8   8   STA $02           ; Negative selects action $10 and clears its step. With HP one on the same pellet, the child advances to action $10 immediately. The earlier owner cannot see it until t247.
88:B6F9   8   8   STZ $03
88:B6FB   8   8   LDA #$13
88:B6FD   8   8   JSL $8088A2
88:B701   8   8   BRA $88:B716      ; Skip the rest of the update on that branch.
```

### 88:B703

Hit response and final services.

```asm
; Source    M   X   Instruction       Interpretation
88:B703   8   8   LDA #$02
88:B705   8   8   STA $3C           ; Arm step two only on positive status.
88:B707   8   8   JSL $849B03
88:B70B   8   8   JSR $B761         ; Service the reaction independently of the main action.
88:B70E   8   8   BIT $34
88:B710   8   8   BVS $88:B716      ; Bit six skips $8491BE.
88:B712   8   8   JSL $8491BE
88:B716   8   8   JML $8280B4       ; Finish this tick by long tail transfer.
```

### 88:B72C

Action $10, start delay.

```asm
; Source    M   X   Instruction       Interpretation
88:B72C   8   8   LDX $03
88:B72E   8   8   BNE $88:B743      ; Nonzero skips setup.
88:B730   8   8   INC $03           ; Increment once, with no word dispatch here.
88:B732   8   8   LDA #$28
88:B734   8   8   STA $33           ; Set 40 ticks.
88:B736   8   8   LDA #$01
88:B738   8   8   STA $1F13         ; Raise the two global bytes.
88:B73B   8   8   STA $1F14
88:B73E   8   8   JSL $849F85
88:B742   8   8   RTS
```

### 88:B743

Finish delay.

```asm
; Source    M   X   Instruction       Interpretation
88:B743   8   8   DEC $33
88:B745   8   8   BNE $88:B760      ; Wait for zero.
88:B747   8   8   STZ $1F3F
88:B74A   8   8   INC $1F42         ; Change the cancellation signal sampled by $2A. At t287 the child signals cancellation and the player becomes $1E.
88:B74D   8   8   LDA #$04
88:B74F   8   8   STA $01           ; Enter terminal phase four with action zero.
88:B751   8   8   STZ $02
88:B753   8   8   STA $0BD8
88:B756   8   8   STZ $1F13         ; Clear the two global bytes.
88:B759   8   8   STZ $1F14
88:B75C   8   8   JSL $849FE6
88:B760   8   8   RTS
```

### 88:B761

Reaction switch.

```asm
; Source    M   X   Instruction       Interpretation
88:B761   8   8   LDX $3C
88:B763   8   8   JMP ($B766,X)     ; Inactive maps to the RTS at $B788.
```

### 88:B76C

Start hit response.

```asm
; Source    M   X   Instruction       Interpretation
88:B76C   8   8   LDA #$04
88:B76E   8   8   STA $3C           ; Advance to reaction four.
88:B770   8   8   LDA #$05
88:B772   8   8   STA $28           ; Temporarily select five.
88:B774   8   8   LDA #$0E
88:B776   8   8   TRB $11           ; Clear mask $0E.
88:B778   8   8   LDA #$13
88:B77A   8   8   JSL $8088A2
88:B77E   8   8   LDA #$3C
88:B780   8   8   STA $35           ; Load 60.
88:B782   8   8   LDA #$09
88:B784   8   8   JSL $848F07       ; Select sequence nine.
88:B788   8   8   RTS               ; Also the inactive return.
```

### 88:B789

End reaction on expiry or player health reaching zero.

```asm
; Source    M   X   Instruction       Interpretation
88:B789   8   8   LDA $0BCF
88:B78C   8   8   AND #$7F
88:B78E   8   8   BEQ $88:B794      ; Zero bypasses the decrement.
88:B790   8   8   DEC $35
88:B792   8   8   BNE $88:B7A7      ; A remaining count selects parity handling.
88:B794   8   8   STZ $3C           ; Clear reaction.
88:B796   8   8   LDA #$06
88:B798   8   8   STA $28           ; Restore six.
88:B79A   8   8   LDA #$00
88:B79C   8   8   JSL $848F07
88:B7A0   8   8   LDA $36
88:B7A2   8   8   STA $11           ; Restore the saved attribute byte.
88:B7A4   8   8   JMP $BD71
```

### 88:B7A7

Odd remaining count.

```asm
; Source    M   X   Instruction       Interpretation
88:B7A7   8   8   LDA $35
88:B7A9   8   8   LSR A
88:B7AA   8   8   BCC $88:B7B3      ; Even skips to restoration.
88:B7AC   8   8   LDA #$0E
88:B7AE   8   8   TRB $11           ; Clear mask $0E.
88:B7B0   8   8   JMP $BD90
```

### 88:B7B3

Even remaining count.

```asm
; Source    M   X   Instruction       Interpretation
88:B7B3   8   8   LDA $36
88:B7B5   8   8   STA $11           ; Restore saved flags for this tick.
88:B7B7   8   8   JMP $BD71
```

### 88:B7BA

Action zero, wait for scroll agreement.

```asm
; Source    M   X   Instruction       Interpretation
88:B7BA   8   8   LDX $03
88:B7BC   8   8   BNE $88:B7D7      ; A latched step goes to countdown.
88:B7BE   8   8   REP #$20
88:B7C0  16   8   LDA $1E5E
88:B7C3  16   8   CMP $1E56
88:B7C6  16   8   BNE $88:B7CA      ; Unequal words leave step zero.
88:B7C8  16   8   INC $03           ; Word increment begins at +$03, spanning +$04 as well.
88:B7CA  16   8   SEP #$20
88:B7CC   8   8   LDA #$3C
88:B7CE   8   8   STA $33           ; Reload 60 even on the matching update.
88:B7D0   8   8   LDA #$00
88:B7D2   8   8   JSL $848F07
88:B7D6   8   8   RTS
```

### 88:B7D7

Initial delay.

```asm
; Source    M   X   Instruction       Interpretation
88:B7D7   8   8   DEC $33
88:B7D9   8   8   BNE $88:B7E1      ; Return until expiry.
88:B7DB   8   8   LDA #$02
88:B7DD   8   8   STA $02           ; Start action two.
88:B7DF   8   8   STZ $03
88:B7E1   8   8   RTS
```

### 88:B7E2

Action two switch.

```asm
; Source    M   X   Instruction       Interpretation
88:B7E2   8   8   LDX $03
88:B7E4   8   8   JMP ($B7E7,X)     ; Three steps control the bounce and pause.
```

### 88:B7ED

Initialize bounce.

```asm
; Source    M   X   Instruction       Interpretation
88:B7ED   8   8   LDA #$02
88:B7EF   8   8   STA $03
88:B7F1   8   8   REP #$20
88:B7F3  16   8   STZ $1A           ; Clear both velocities.
88:B7F5  16   8   STZ $1C
88:B7F7  16   8   LDA #$0040
88:B7FA  16   8   STA $1E           ; Install $0040 as the acceleration pair.
88:B7FC  16   8   SEP #$20
88:B7FE   8   8   LDA #$40
88:B800   8   8   TSB $34           ; Suppress a post-action service for 30 ticks.
88:B802   8   8   LDA #$1E
88:B804   8   8   STA $33
88:B806   8   8   RTS
```

### 88:B807

Bounce and settling test.

```asm
; Source    M   X   Instruction       Interpretation
88:B807   8   8   LDA $33
88:B809   8   8   BEQ $88:B813      ; Skip decrement at zero.
88:B80B   8   8   DEC $33
88:B80D   8   8   BNE $88:B813
88:B80F   8   8   LDA #$40
88:B811   8   8   TRB $34           ; Clear the suppression bit when the timer reaches zero.
88:B813   8   8   REP #$20
88:B815  16   8   LDA #$027F
88:B818  16   8   CMP $08
88:B81A  16   8   SEP #$20
88:B81C   8   8   BCS $88:B847      ; Integrate while Y is at most $027F.
88:B81E   8   8   STA $08           ; Only the low byte is overwritten after crossing.
88:B820   8   8   LDA #$1E
88:B822   8   8   JSL $84A333
88:B826   8   8   LDA #$20
88:B828   8   8   JSL $8088A2
88:B82C   8   8   REP #$20
88:B82E  16   8   LDA $1C
88:B830  16   8   EOR #$FFFF
88:B833  16   8   INC A
88:B834  16   8   LSR A             ; Logically halve the negated vertical word.
88:B835  16   8   STA $1C
88:B837  16   8   CMP #$0100
88:B83A  16   8   SEP #$20
88:B83C   8   8   BCS $88:B847      ; Rebound for results at least $0100.
88:B83E   8   8   LDA #$04
88:B840   8   8   STA $03
88:B842   8   8   LDA #$5E
88:B844   8   8   STA $33           ; Otherwise pause for 94 ticks.
88:B846   8   8   RTS
```

### 88:B847

Integrate and limit descent.

```asm
; Source    M   X   Instruction       Interpretation
88:B847   8   8   JSL $828174       ; Apply acceleration and position update.
88:B84B   8   8   REP #$20
88:B84D  16   8   LDA #$FA00
88:B850  16   8   CMP $1C
88:B852  16   8   BMI $88:B856      ; Test N from $FA00 minus the new velocity.
88:B854  16   8   STA $1C           ; Replace the word when N is clear.
88:B856  16   8   SEP #$20
88:B858   8   8   RTS
```

### 88:B859

Complete settling.

```asm
; Source    M   X   Instruction       Interpretation
88:B859   8   8   DEC $33
88:B85B   8   8   BNE $88:B86B      ; Wait until zero.
88:B85D   8   8   LDA #$04
88:B85F   8   8   STA $02           ; Advance to action four.
88:B861   8   8   STZ $03
88:B863   8   8   REP #$20
88:B865  16   8   TDC
88:B866  16   8   STA $1F0E         ; Publish this direct page at $1F0E. Without the shot this gauge handoff runs on t264. The tested early kill preserves the root pointer. A second control hits after publication.
88:B869  16   8   SEP #$20
88:B86B   8   8   RTS
```

### 88:B86C

Action four switch.

```asm
; Source    M   X   Instruction       Interpretation
88:B86C   8   8   LDX $03
88:B86E   8   8   JMP ($B871,X)     ; Three steps start the rise.
```

### 88:B877

Prepare upward movement.

```asm
; Source    M   X   Instruction       Interpretation
88:B877   8   8   LDA #$02
88:B879   8   8   STA $03
88:B87B   8   8   LDA #$00
88:B87D   8   8   STA $1C
88:B87F   8   8   LDA #$01
88:B881   8   8   STA $1D           ; Complete velocity $0100.
88:B883   8   8   LDA #$01
88:B885   8   8   JSL $848F07       ; Start sequence one.
88:B889   8   8   RTS
```

### 88:B88A

Wait for the sequence marker.

```asm
; Source    M   X   Instruction       Interpretation
88:B88A   8   8   LDA $0F
88:B88C   8   8   BPL $88:B898      ; Nonnegative +$0F holds this step.
88:B88E   8   8   LDA #$04
88:B890   8   8   STA $03           ; Negative advances to four.
88:B892   8   8   LDA #$00
88:B894   8   8   JSL $848F07
88:B898   8   8   JSL $848EEA       ; Advance on either path.
88:B89C   8   8   RTS
```

### 88:B89D

Rise to the decision point.

```asm
; Source    M   X   Instruction       Interpretation
88:B89D   8   8   REP #$20
88:B89F  16   8   LDA #$0230
88:B8A2  16   8   CMP $08
88:B8A4  16   8   BCC $88:B8B0      ; Continue while Y exceeds $0230.
88:B8A6  16   8   STA $08           ; Otherwise clamp and select action six.
88:B8A8  16   8   SEP #$20
88:B8AA   8   8   LDA #$06
88:B8AC   8   8   STA $02
88:B8AE   8   8   STZ $03
88:B8B0   8   8   SEP #$20
88:B8B2   8   8   JSL $82825D       ; Vertical integration still follows the clamp.
88:B8B6   8   8   JSL $848EEA
88:B8BA   8   8   RTS
```

### 88:B8BB

Action six, start decision delay.

```asm
; Source    M   X   Instruction       Interpretation
88:B8BB   8   8   LDX $03
88:B8BD   8   8   BNE $88:B8C6      ; The second visit goes straight to the countdown.
88:B8BF   8   8   INC $03
88:B8C1   8   8   LDA #$1E
88:B8C3   8   8   STA $33           ; Load 30 and return.
88:B8C5   8   8   RTS
```

### 88:B8C6

Choose the next action.

```asm
; Source    M   X   Instruction       Interpretation
88:B8C6   8   8   DEC $33
88:B8C8   8   8   BNE $88:B8F0      ; A nonzero count skips selection.
88:B8CA   8   8   JSL $849086
88:B8CE   8   8   AND #$0F
88:B8D0   8   8   CLC
88:B8D1   8   8   ADC $39           ; Add the row offset to the low generator nibble.
88:B8D3   8   8   TAX
88:B8D4   8   8   LDA $D5B3,X       ; At DB $86 the six rows contain counts 8/8/0, 6/6/4, 6/4/6, 4/4/8, 3/3/10 and 0/0/16 for $08/$0A/$0C.
88:B8D7   8   8   CMP #$0C
88:B8D9   8   8   STA $02
88:B8DB   8   8   STZ $03
88:B8DD   8   8   BEQ $88:B8EE      ; The compare with $0C survives STA and STZ.
88:B8DF   8   8   LDA $39
88:B8E1   8   8   CLC
88:B8E2   8   8   ADC #$10
88:B8E4   8   8   CMP #$60
88:B8E6   8   8   BCC $88:B8EA
88:B8E8   8   8   LDA #$50
88:B8EA   8   8   STA $39           ; Advance by $10, saturating at $50.
88:B8EC   8   8   BRA $88:B8F0
```

### 88:B8EE

Reset row on $0C.

```asm
; Source    M   X   Instruction       Interpretation
88:B8EE   8   8   STZ $39           ; Return to row zero.
88:B8F0   8   8   JSL $848EEA       ; Advance the sequence.
88:B8F4   8   8   RTS
```

### 88:B8F5

Action eight, horizontal run.

```asm
; Source    M   X   Instruction       Interpretation
88:B8F5   8   8   LDX $03
88:B8F7   8   8   BNE $88:B91D      ; Nonzero step enters the proximity test.
88:B8F9   8   8   INC $03
88:B8FB   8   8   REP #$30
88:B8FD  16  16   LDX #$0180
88:B900  16  16   LDA $05
88:B902  16  16   CMP #$1180
88:B905  16  16   BCC $88:B90A      ; X below $1180 chooses +$0180, otherwise -$0180.
88:B907  16  16   LDX #$FE80
88:B90A  16  16   STX $1A
88:B90C  16  16   SEP #$30
88:B90E   8   8   LDA $27
88:B910   8   8   AND #$7F
88:B912   8   8   CMP #$10
88:B914   8   8   BCS $88:B91C
88:B916   8   8   REP #$20
88:B918  16   8   ASL $1A           ; Double speed if masked health is below 16.
88:B91A  16   8   SEP #$20
88:B91C   8   8   RTS
```

### 88:B91D

Check for interception before movement.

```asm
; Source    M   X   Instruction       Interpretation
88:B91D   8   8   JSR $BCDA
88:B920   8   8   BNE $88:B929      ; Nonzero continues running.
88:B922   8   8   LDA #$0E
88:B924   8   8   STA $02           ; Zero selects action $0E.
88:B926   8   8   STZ $03
88:B928   8   8   RTS
```

### 88:B929

Move and handle the right edge.

```asm
; Source    M   X   Instruction       Interpretation
88:B929   8   8   JSL $848EEA
88:B92D   8   8   JSL $82823E
88:B931   8   8   LDA $1B
88:B933   8   8   BMI $88:B94B      ; Negative velocity checks the other edge.
88:B935   8   8   REP #$20
88:B937  16   8   LDA #$11C0
88:B93A  16   8   CMP $05
88:B93C  16   8   BCS $88:B954      ; Rightward travel requires X strictly above $11C0 to clamp.
88:B93E  16   8   STA $05           ; Both edges snap using the compared word.
88:B940  16   8   SEP #$20
88:B942   8   8   LDA #$06
88:B944   8   8   STA $02
88:B946   8   8   STZ $03
88:B948   8   8   STZ $3B           ; Clear the interception count.
88:B94A   8   8   RTS
```

### 88:B94B

Left edge.

```asm
; Source    M   X   Instruction       Interpretation
88:B94B   8   8   REP #$20
88:B94D  16   8   LDA #$1140
88:B950  16   8   CMP $05
88:B952  16   8   BCS $88:B93E      ; In this direction equality with $1140 is enough to stop.
88:B954  16   8   SEP #$20
88:B956   8   8   RTS
```

### 88:B957

Action $0A switch.

```asm
; Source    M   X   Instruction       Interpretation
88:B957   8   8   LDX $03
88:B959   8   8   JMP ($B95C,X)     ; Three steps implement diagonal movement and recovery.
```

### 88:B962

Set diagonal speed.

```asm
; Source    M   X   Instruction       Interpretation
88:B962   8   8   LDA #$02
88:B964   8   8   STA $03
88:B966   8   8   REP #$30
88:B968  16  16   LDX #$0199
88:B96B  16  16   LDA $05
88:B96D  16  16   CMP #$1180
88:B970  16  16   BCC $88:B975      ; Choose +$0199 below $1180, else -$0199.
88:B972  16  16   LDX #$FE67
88:B975  16  16   STX $1A
88:B977  16  16   LDA #$FECD
88:B97A  16  16   STA $1C           ; Set vertical speed $FECD.
88:B97C  16  16   SEP #$30
88:B97E   8   8   LDA $27
88:B980   8   8   AND #$7F
88:B982   8   8   CMP #$10
88:B984   8   8   BCS $88:B98E      ; Skip doubling both words for health at least 16.
88:B986   8   8   REP #$20
88:B988  16   8   ASL $1A
88:B98A  16   8   ASL $1C
88:B98C  16   8   SEP #$20
88:B98E   8   8   RTS
```

### 88:B98F

Diagonal approach.

```asm
; Source    M   X   Instruction       Interpretation
88:B98F   8   8   REP #$20
88:B991  16   8   LDA #$027F
88:B994  16   8   CMP $08
88:B996  16   8   BCS $88:B9A3      ; While Y is at most $027F integrate without switching.
88:B998  16   8   STA $08           ; Clamp after crossing.
88:B99A  16   8   LDX #$04
88:B99C  16   8   STX $03
88:B99E  16   8   LDA #$0100
88:B9A1  16   8   STA $1C           ; Replace vertical velocity with $0100.
88:B9A3  16   8   SEP #$20
88:B9A5   8   8   JSL $82820A       ; Integrate both coordinates even on the transition.
88:B9A9   8   8   JSL $848EEA
88:B9AD   8   8   RTS
```

### 88:B9AE

Diagonal recovery.

```asm
; Source    M   X   Instruction       Interpretation
88:B9AE   8   8   REP #$20
88:B9B0  16   8   LDA #$0230
88:B9B3  16   8   CMP $08
88:B9B5  16   8   BCC $88:B9C1      ; Y above $0230 continues.
88:B9B7  16   8   STA $08
88:B9B9  16   8   SEP #$20
88:B9BB   8   8   LDA #$06
88:B9BD   8   8   STA $02           ; Resume decision state.
88:B9BF   8   8   STZ $03
88:B9C1   8   8   SEP #$20
88:B9C3   8   8   JSL $82825D       ; The vertical update occurs on both paths.
88:B9C7   8   8   JSL $848EEA
88:B9CB   8   8   RTS
```

### 88:B9CC

Action $0E switch.

```asm
; Source    M   X   Instruction       Interpretation
88:B9CC   8   8   LDX $03
88:B9CE   8   8   JMP ($B9D1,X)     ; Five steps coordinate a second bounce with the parent.
```

### 88:B9DB

Aim at the parent.

```asm
; Source    M   X   Instruction       Interpretation
88:B9DB   8   8   LDA #$02
88:B9DD   8   8   STA $03
88:B9DF   8   8   STZ $1F3F         ; Clear the release byte.
88:B9E2   8   8   REP #$30
88:B9E4  16  16   LDX $37
88:B9E6  16  16   LDY #$0100
88:B9E9  16  16   LDA $0005,X
88:B9EC  16  16   CMP $05
88:B9EE  16  16   BCS $88:B9F3      ; Choose +$0100 when parent X is greater or equal, else -$0100.
88:B9F0  16  16   LDY #$FF00
88:B9F3  16  16   STY $1A
88:B9F5  16  16   SEP #$30
88:B9F7   8   8   RTS
```

### 88:B9F8

Align horizontally.

```asm
; Source    M   X   Instruction       Interpretation
88:B9F8   8   8   JSR $BD12
88:B9FB   8   8   BCS $88:BA10      ; Continue moving at distance two or more.
88:B9FD   8   8   LDA #$04
88:B9FF   8   8   STA $03
88:BA01   8   8   LDA #$0A
88:BA03   8   8   STA $26           ; Raise contact value to ten.
88:BA05   8   8   REP #$20
88:BA07  16   8   LDA #$0000
88:BA0A  16   8   STA $1C           ; Stop both velocities before integration.
88:BA0C  16   8   STZ $1A
88:BA0E  16   8   SEP #$20
88:BA10   8   8   JSL $82823E
88:BA14   8   8   JSL $848EEA
88:BA18   8   8   RTS
```

### 88:BA19

Bounce with raised contact value.

```asm
; Source    M   X   Instruction       Interpretation
88:BA19   8   8   REP #$20
88:BA1B  16   8   LDA #$027F
88:BA1E  16   8   CMP $08
88:BA20  16   8   SEP #$20
88:BA22   8   8   BCS $88:BA53      ; Integrate until Y exceeds $027F.
88:BA24   8   8   STA $08           ; Replace only the low Y byte.
88:BA26   8   8   LDA #$1E
88:BA28   8   8   JSL $84A333
88:BA2C   8   8   LDA #$20
88:BA2E   8   8   JSL $8088A2
88:BA32   8   8   REP #$20
88:BA34  16   8   LDA $1C
88:BA36  16   8   EOR #$FFFF
88:BA39  16   8   INC A
88:BA3A  16   8   LSR A             ; Halve the negated vertical speed.
88:BA3B  16   8   STA $1C
88:BA3D  16   8   CMP #$0100
88:BA40  16   8   SEP #$20
88:BA42   8   8   BCS $88:BA53      ; Continue bouncing at $0100 or above.
88:BA44   8   8   LDA #$06
88:BA46   8   8   STA $03
88:BA48   8   8   LDA #$04
88:BA4A   8   8   STA $26           ; Restore contact value four on settling.
88:BA4C   8   8   LDA #$01
88:BA4E   8   8   JSL $848F07
88:BA52   8   8   RTS
```

### 88:BA53

Repeat the initial descent limit.

```asm
; Source    M   X   Instruction       Interpretation
88:BA53   8   8   JSL $828174       ; Apply the acceleration helper.
88:BA57   8   8   REP #$20
88:BA59  16   8   LDA #$FA00
88:BA5C  16   8   CMP $1C
88:BA5E  16   8   BMI $88:BA62
88:BA60  16   8   STA $1C           ; Cap at $FA00 if N is clear.
88:BA62  16   8   SEP #$20
88:BA64   8   8   RTS
```

### 88:BA65

Wait for negative sequence status.

```asm
; Source    M   X   Instruction       Interpretation
88:BA65   8   8   LDA $0F
88:BA67   8   8   BPL $88:BA7B      ; Hold on nonnegative values.
88:BA69   8   8   LDA #$08
88:BA6B   8   8   STA $03
88:BA6D   8   8   LDA #$00
88:BA6F   8   8   STA $1C
88:BA71   8   8   LDA #$01
88:BA73   8   8   STA $1D           ; Finish setting speed $0100.
88:BA75   8   8   LDA #$00
88:BA77   8   8   JSL $848F07
88:BA7B   8   8   JSL $848EEA       ; Advance regardless.
88:BA7F   8   8   RTS
```

### 88:BA80

Return from interception.

```asm
; Source    M   X   Instruction       Interpretation
88:BA80   8   8   REP #$20
88:BA82  16   8   LDA #$0230
88:BA85  16   8   CMP $08
88:BA87  16   8   BCC $88:BA97      ; Continue rising if Y exceeds $0230.
88:BA89  16   8   STA $08
88:BA8B  16   8   SEP #$20
88:BA8D   8   8   LDA #$08
88:BA8F   8   8   STA $02           ; Restart the run.
88:BA91   8   8   STZ $03
88:BA93   8   8   STA $1F3F         ; Signal eight to the waiting parent.
88:BA96   8   8   RTS
```

### 88:BA97

Vertical continuation.

```asm
; Source    M   X   Instruction       Interpretation
88:BA97  16   8   SEP #$20
88:BA99   8   8   JSL $82825D       ; Integrate only while the threshold has not been reached.
88:BA9D   8   8   RTS
```

### 88:BA9E

Action $0C switch.

```asm
; Source    M   X   Instruction       Interpretation
88:BA9E   8   8   LDX $03
88:BAA0   8   8   JMP ($BAA3,X)     ; Eight steps cover the approach, combined attack, repeat and release.
```

### 88:BAB3

Begin joint approach.

```asm
; Source    M   X   Instruction       Interpretation
88:BAB3   8   8   LDA #$02
88:BAB5   8   8   STA $03
88:BAB7   8   8   REP #$30
88:BAB9  16  16   LDX #$0180
88:BABC  16  16   LDA #$11C0
88:BABF  16  16   CMP $05
88:BAC1  16  16   BCS $88:BAC6      ; Aim at $11C0 using speed magnitude $0180.
88:BAC3  16  16   LDX #$FE80
88:BAC6  16  16   STX $1A
88:BAC8  16  16   SEP #$30
88:BACA   8   8   STZ $3A           ; Reset repeat row.
88:BACC   8   8   STZ $1F40         ; Clear both readiness bits.
88:BACF   8   8   RTS
```

### 88:BAD0

Horizontal convergence.

```asm
; Source    M   X   Instruction       Interpretation
88:BAD0   8   8   REP #$20
88:BAD2  16   8   LDA $05
88:BAD4  16   8   SEC
88:BAD5  16   8   SBC #$11C0
88:BAD8  16   8   BPL $88:BADE
88:BADA  16   8   EOR #$FFFF
88:BADD  16   8   INC A
88:BADE  16   8   CMP #$0002
88:BAE1  16   8   BCS $88:BAF4      ; Distance at least two keeps moving.
88:BAE3  16   8   LDA #$11C0
88:BAE6  16   8   STA $05           ; Snap X to $11C0.
88:BAE8  16   8   LDA #$FEC0
88:BAEB  16   8   STA $1C           ; Set vertical speed to $FEC0.
88:BAED  16   8   SEP #$20
88:BAEF   8   8   LDA #$04
88:BAF1   8   8   STA $03
88:BAF3   8   8   RTS
```

### 88:BAF4

Horizontal continuation.

```asm
; Source    M   X   Instruction       Interpretation
88:BAF4  16   8   SEP #$20
88:BAF6   8   8   JSL $82823E       ; Move and advance the sequence.
88:BAFA   8   8   JSL $848EEA
88:BAFE   8   8   RTS
```

### 88:BAFF

Vertical convergence.

```asm
; Source    M   X   Instruction       Interpretation
88:BAFF   8   8   REP #$20
88:BB01  16   8   LDA #$025F
88:BB04  16   8   CMP $08
88:BB06  16   8   BCS $88:BB16      ; Continue until Y exceeds $025F.
88:BB08  16   8   STA $08           ; Clamp before advancing.
88:BB0A  16   8   SEP #$20
88:BB0C   8   8   LDA #$06
88:BB0E   8   8   STA $03
88:BB10   8   8   LDA #$80
88:BB12   8   8   TSB $1F40         ; Publish bit seven for this child.
88:BB15   8   8   RTS
```

### 88:BB16

Vertical continuation.

```asm
; Source    M   X   Instruction       Interpretation
88:BB16  16   8   SEP #$20
88:BB18   8   8   JSL $82825D       ; Move and advance the sequence.
88:BB1C   8   8   JSL $848EEA
88:BB20   8   8   RTS
```

### 88:BB21

Both actors ready.

```asm
; Source    M   X   Instruction       Interpretation
88:BB21   8   8   LDA $1F40
88:BB24   8   8   CMP #$C0
88:BB26   8   8   BNE $88:BB33      ; Require exactly $C0, including the bit set at $C25F.
88:BB28   8   8   LDA #$08
88:BB2A   8   8   STA $03
88:BB2C   8   8   LDA #$78
88:BB2E   8   8   STA $33           ; Commit to a 120-tick countdown before allocation.
88:BB30   8   8   JMP $BD32         ; Try one projectile and return through its RTS.
```

### 88:BB33

Still waiting.

```asm
; Source    M   X   Instruction       Interpretation
88:BB33   8   8   JSL $848EEA       ; Advance without consuming the next timer.
88:BB37   8   8   RTS
```

### 88:BB38

Combined attack interval.

```asm
; Source    M   X   Instruction       Interpretation
88:BB38   8   8   JSL $848EEA
88:BB3C   8   8   DEC $33
88:BB3E   8   8   BNE $88:BB59      ; Nonzero remaining count selects alternating attributes.
88:BB40   8   8   LDA #$0A
88:BB42   8   8   STA $03           ; Advance to step $0A.
88:BB44   8   8   LDX #$5E
88:BB46   8   8   LDA $27
88:BB48   8   8   AND #$7F
88:BB4A   8   8   CMP #$10
88:BB4C   8   8   BCS $88:BB50      ; Use 94 for masked health at least 16, otherwise 20.
88:BB4E   8   8   LDX #$14
88:BB50   8   8   STX $33           ; Reload the delay.
88:BB52   8   8   LDA $36
88:BB54   8   8   STA $11           ; Restore the saved byte.
88:BB56   8   8   JMP $BD71
```

### 88:BB59

Alternation tail.

```asm
; Source    M   X   Instruction       Interpretation
88:BB59   8   8   JMP $BD97         ; Transfer without adding a stack frame.
```

### 88:BB5C

Select repeat or exit after the delay.

```asm
; Source    M   X   Instruction       Interpretation
88:BB5C   8   8   JSL $848EEA
88:BB60   8   8   DEC $33
88:BB62   8   8   BNE $88:BB88      ; Hold until zero.
88:BB64   8   8   JSL $849086
88:BB68   8   8   AND #$0F
88:BB6A   8   8   CLC
88:BB6B   8   8   ADC $3A
88:BB6D   8   8   TAX
88:BB6E   8   8   LDA $D613,X       ; With DB $86, counts for step $06 versus $0C in successive 16-entry rows are 10/6, 4/12 and 0/16.
88:BB71   8   8   CMP #$06
88:BB73   8   8   STA $03           ; Write the step, leaving action $0C unchanged.
88:BB75   8   8   BNE $88:BB86
88:BB77   8   8   LDA $3A
88:BB79   8   8   CLC
88:BB7A   8   8   ADC #$10
88:BB7C   8   8   CMP #$30
88:BB7E   8   8   BCC $88:BB82
88:BB80   8   8   LDA #$20
88:BB82   8   8   STA $3A           ; On repeat advance one row up to offset $20.
88:BB84   8   8   BRA $88:BB88
```

### 88:BB86

Exit choice.

```asm
; Source    M   X   Instruction       Interpretation
88:BB86   8   8   STZ $3A           ; Clear the row offset on step $0C.
88:BB88   8   8   RTS
```

### 88:BB89

Begin separation.

```asm
; Source    M   X   Instruction       Interpretation
88:BB89   8   8   LDA #$0E
88:BB8B   8   8   STA $03
88:BB8D   8   8   LDA #$00
88:BB8F   8   8   STA $1C
88:BB91   8   8   LDA #$02
88:BB93   8   8   STA $1D           ; Set vertical speed $0200.
88:BB95   8   8   STZ $1F41         ; Clear the shared exit signal.
88:BB98   8   8   RTS
```

### 88:BB99

Complete separation.

```asm
; Source    M   X   Instruction       Interpretation
88:BB99   8   8   REP #$20
88:BB9B  16   8   LDA #$0230
88:BB9E  16   8   CMP $08
88:BBA0  16   8   BCC $88:BBB0      ; Keep rising while Y exceeds $0230.
88:BBA2  16   8   STA $08
88:BBA4  16   8   SEP #$20
88:BBA6   8   8   LDA #$08
88:BBA8   8   8   STA $02           ; Return to action eight.
88:BBAA   8   8   STZ $03
88:BBAC   8   8   STA $1F41         ; Publish eight for the parent.
88:BBAF   8   8   RTS
```

### 88:BBB0

Separation motion.

```asm
; Source    M   X   Instruction       Interpretation
88:BBB0  16   8   SEP #$20
88:BBB2   8   8   JSL $82825D       ; Move vertically and advance the sequence.
88:BBB6   8   8   JSL $848EEA
88:BBBA   8   8   RTS
```

### 88:BBBB

Terminal switch.

```asm
; Source    M   X   Instruction       Interpretation
88:BBBB   8   8   LDX $02
88:BBBD   8   8   JMP ($BBC0,X)     ; Reuse +$02 for six exit steps.
```

### 88:BBCC

Start termination.

```asm
; Source    M   X   Instruction       Interpretation
88:BBCC   8   8   LDA #$02
88:BBCE   8   8   STA $02
88:BBD0   8   8   LDY #$02
88:BBD2   8   8   LDA #$F6
88:BBD4   8   8   JSL $80887F
88:BBD8   8   8   LDA #$30
88:BBDA   8   8   TSB $0BB9         ; Set mask $30.
88:BBDD   8   8   LDA #$FF
88:BBDF   8   8   STA $33           ; Load 255.
88:BBE1   8   8   JSR $BD71
88:BBE4   8   8   LDA $36
88:BBE6   8   8   STA $11           ; Restore saved attributes.
88:BBE8   8   8   LDA #$0A
88:BBEA   8   8   JSL $848F07       ; Select sequence ten.
88:BBEE   8   8   JML $8280B4
```

### 88:BBF2

First terminal delay.

```asm
; Source    M   X   Instruction       Interpretation
88:BBF2   8   8   LDA $0B9C
88:BBF5   8   8   AND #$1F
88:BBF7   8   8   BNE $88:BBFF      ; Skip the extra service unless the counter is a multiple of 32.
88:BBF9   8   8   LDA #$20
88:BBFB   8   8   JSL $84A333
88:BBFF   8   8   DEC $33           ; Decrement independently of that test.
88:BC01   8   8   BNE $88:BC07
88:BC03   8   8   LDA #$04
88:BC05   8   8   STA $02           ; Advance on expiry.
88:BC07   8   8   REP #$20
88:BC09  16   8   LDA #$FFE0
88:BC0C  16   8   STA $0000         ; Prepare four scratch words and a byte for the common tail.
88:BC0F  16   8   LDA #$FFF0
88:BC12  16   8   STA $0002
88:BC15  16   8   LDA #$003F
88:BC18  16   8   STA $0004
88:BC1B  16   8   LDA #$001F
88:BC1E  16   8   STA $0006
88:BC21  16   8   SEP #$20
88:BC23   8   8   LDA #$03
88:BC25   8   8   STA $0008
88:BC28   8   8   JSL $8280B4
88:BC2C   8   8   JML $84A4C6       ; Transfer after submission. Child burst t289..543 uses mask three. Parent burst t297..551 uses mask seven. There are 94 attempts under this clock alignment.
```

### 88:BC30

Second terminal setup.

```asm
; Source    M   X   Instruction       Interpretation
88:BC30   8   8   LDA #$06
88:BC32   8   8   STA $02           ; Select step six.
88:BC34   8   8   PHB               ; Save DB around the transfers.
88:BC35   8   8   REP #$30
88:BC37  16  16   LDX #$D526
88:BC3A  16  16   LDY #$0AA1
88:BC3D  16  16   LDA #$0006
88:BC40  16  16   MVN $86,$00       ; Transfer seven bytes to $00:0AA1.
88:BC43  16  16   LDX #$D52D
88:BC46  16  16   LDY #$0B22
88:BC49  16  16   LDA #$0009
88:BC4C  16  16   MVN $86,$00       ; Transfer ten bytes to $00:0B22.
88:BC4F  16  16   JSR $ADFC
88:BC52  16  16   SEP #$30
88:BC54   8   8   PLB               ; Restore DB.
88:BC55   8   8   LDA #$3F
88:BC57   8   8   STA $00CA
88:BC5A   8   8   STZ $00CB
88:BC5D   8   8   LDA #$01
88:BC5F   8   8   STA $3D           ; Initialize the ramp to one.
88:BC61   8   8   JSR $AD92
88:BC64   8   8   LDA #$C0
88:BC66   8   8   STA $33           ; Load 192.
88:BC68   8   8   JML $8280B4
```

### 88:BC6C

Terminal countdown and release.

```asm
; Source    M   X   Instruction       Interpretation
88:BC6C   8   8   LDA $0B9C
88:BC6F   8   8   AND #$01
88:BC71   8   8   BNE $88:BC7B      ; Only even global ticks can advance the ramp.
88:BC73   8   8   LDA $3D
88:BC75   8   8   CMP #$1F
88:BC77   8   8   BEQ $88:BC7B      ; Hold at 31.
88:BC79   8   8   INC $3D
88:BC7B   8   8   LDA $33
88:BC7D   8   8   CMP #$B0
88:BC7F   8   8   BNE $88:BC87      ; A single pre-decrement value $B0 selects a request.
88:BC81   8   8   LDA #$21
88:BC83   8   8   JSL $8088A2       ; The one-time comparison precedes the decrement at t561.
88:BC87   8   8   DEC $33
88:BC89   8   8   LDA $33
88:BC8B   8   8   BNE $88:BCA3      ; Continue through a threshold test until zero.
88:BC8D   8   8   LDA #$08
88:BC8F   8   8   STA $02
88:BC91   8   8   LDA #$1F
88:BC93   8   8   STA $00CB         ; Load three counters with 31.
88:BC96   8   8   STA $00CC
88:BC99   8   8   STA $00CD
88:BC9C   8   8   STZ $0AA1
88:BC9F   8   8   INC $1F3F         ; Notify the waiting parent. At t736 the partner has already tested the gate. The parent leaves on t737.
88:BCA2   8   8   RTL
```

### 88:BCA3

First interval.

```asm
; Source    M   X   Instruction       Interpretation
88:BCA3   8   8   CMP #$B0
88:BCA5   8   8   BCC $88:BCAE      ; Switch helpers when the post-decrement count falls below $B0.
88:BCA7   8   8   JSR $AD92
88:BCAA   8   8   JML $8280B4
```

### 88:BCAE

Second interval.

```asm
; Source    M   X   Instruction       Interpretation
88:BCAE   8   8   JSR $ADB9         ; Use the later helper and submit.
88:BCB1   8   8   JML $8280B4
```

### 88:BCB5

Final countdown.

```asm
; Source    M   X   Instruction       Interpretation
88:BCB5   8   8   LDA $0B9C
88:BCB8   8   8   AND #$01
88:BCBA   8   8   BNE $88:BCD5      ; Odd global ticks return.
88:BCBC   8   8   DEC $00CB         ; Decrement three bytes.
88:BCBF   8   8   DEC $00CC
88:BCC2   8   8   DEC $00CD
88:BCC5   8   8   BNE $88:BCD5      ; Test the final decrement only.
88:BCC7   8   8   LDA #$01
88:BCC9   8   8   STA $1F23         ; Set $1F23 to one. The t798 publication survives the first player dispatch through $81:96E4. Its action is now $1A.
88:BCCC   8   8   LDA #$03
88:BCCE   8   8   STA $1F7B         ; Set $1F7B to three.
88:BCD1   8   8   LDA #$0A
88:BCD3   8   8   STA $02           ; Select the final tail.
88:BCD5   8   8   RTL
```

### 88:BCD6

Retire.

```asm
; Source    M   X   Instruction       Interpretation
88:BCD6   8   8   JML $828398       ; Leave through the regular enemy cleanup routine.
```

### 88:BCDA

Test both horizontal distances.

```asm
; Source    M   X   Instruction       Interpretation
88:BCDA   8   8   REP #$30
88:BCDC  16  16   LDX $37           ; Use the saved parent slot.
88:BCDE  16  16   LDA $0005,X
88:BCE1  16  16   SEC
88:BCE2  16  16   SBC $05
88:BCE4  16  16   BPL $88:BCEA
88:BCE6  16  16   EOR #$FFFF
88:BCE9  16  16   INC A
88:BCEA  16  16   CMP #$0020
88:BCED  16  16   BCS $88:BD0D      ; Reject distance at least 32 from the parent.
88:BCEF  16  16   LDA $0BAD
88:BCF2  16  16   SEC
88:BCF3  16  16   SBC $05
88:BCF5  16  16   BPL $88:BCFB
88:BCF7  16  16   EOR #$FFFF
88:BCFA  16  16   INC A
88:BCFB  16  16   CMP #$0020
88:BCFE  16  16   BCS $88:BD0D      ; Apply the same strict window to player X.
88:BD00  16  16   SEP #$30
88:BD02   8   8   INC $3B           ; Increment only after both tests.
88:BD04   8   8   LDA $3B
88:BD06   8   8   CMP #$03
88:BD08   8   8   BCS $88:BD0D      ; Reject counts of three or more.
88:BD0A   8   8   LDA #$00          ; Return zero for acceptance.
88:BD0C   8   8   RTS
```

### 88:BD0D

Reject interception.

```asm
; Source    M   X   Instruction       Interpretation
88:BD0D  16  16   SEP #$30          ; Word and byte paths join at SEP, then return one.
88:BD0F   8   8   LDA #$01
88:BD11   8   8   RTS
```

### 88:BD12

Alignment test.

```asm
; Source    M   X   Instruction       Interpretation
88:BD12   8   8   REP #$30
88:BD14  16  16   LDX $37
88:BD16  16  16   LDA $0005,X       ; Fetch parent X through +$37.
88:BD19  16  16   SEC
88:BD1A  16  16   SBC $05
88:BD1C  16  16   BPL $88:BD22
88:BD1E  16  16   EOR #$FFFF
88:BD21  16  16   INC A
88:BD22  16  16   CMP #$0002        ; Carry clear means less than two units apart.
88:BD25  16  16   SEP #$30
88:BD27   8   8   RTS
```

### 88:BD28

Secondary projectile entry.

```asm
; Source    M   X   Instruction       Interpretation
88:BD28   8   8   STZ $0002         ; Zero both offset bytes.
88:BD2B   8   8   STZ $0003
88:BD2E   8   8   LDA #$01
88:BD30   8   8   BRA $88:BD3E      ; Join the common allocator with subtype one.
```

### 88:BD32

Primary projectile entry.

```asm
; Source    M   X   Instruction       Interpretation
88:BD32   8   8   LDA #$1A
88:BD34   8   8   STA $0002         ; Supply Y offset 26.
88:BD37   8   8   LDA #$00
88:BD39   8   8   STA $0003
88:BD3C   8   8   LDA #$00          ; Select subtype zero.
88:BD3E   8   8   STA $0000         ; Both paths save the subtype before allocation.
88:BD41   8   8   JSL $828358       ; Search the projectile pool.
```

### 88:BD45

Projectile initialization.

```asm
; Source    M   X   Instruction       Interpretation
88:BD45   8  16   BNE $88:BD6E      ; Skip all writes if the scan failed.
88:BD47   8  16   INC $0000,X
88:BD4A   8  16   LDA #$2A
88:BD4C   8  16   STA $000A,X       ; Write $2A to the projectile selector.
88:BD4F   8  16   LDA $0000
88:BD52   8  16   STA $000B,X       ; Recover the subtype.
88:BD55   8  16   LDA $11
88:BD57   8  16   STA $0011,X
88:BD5A   8  16   LDA $18
88:BD5C   8  16   STA $0018,X
88:BD5F   8  16   REP #$21
88:BD61  16  16   LDA $08
88:BD63  16  16   ADC $0002
88:BD66  16  16   STA $0008,X       ; Add the scratch offset to integer Y.
88:BD69  16  16   LDA $05
88:BD6B  16  16   STA $0005,X       ; Copy integer X.
```

### 88:BD6E

Projectile allocation return.

```asm
; Source    M   X   Instruction       Interpretation
88:BD6E  16  16   SEP #$30          ; Both success and failure restore byte widths here.
88:BD70   8   8   RTS
```

### 88:BD71

Conditional attribute service.

```asm
; Source    M   X   Instruction       Interpretation
88:BD71   8   8   LDA $0BCF
88:BD74   8   8   AND #$7F
88:BD76   8   8   BEQ $88:BD83      ; Skip on zero masked player health.
88:BD78   8   8   REP #$10
88:BD7A   8  16   LDY #$019C        ; Use word argument $019C.
88:BD7D   8  16   JSL $828011
88:BD81   8  16   SEP #$10
88:BD83   8   8   RTS
```

### 88:BD84

Alternate word argument.

```asm
; Source    M   X   Instruction       Interpretation
88:BD84   8   8   REP #$10
88:BD86   8  16   LDY #$019E        ; Use $019E.
88:BD89   8  16   JSL $828011
88:BD8D   8  16   SEP #$10
88:BD8F   8   8   RTS
```

### 88:BD90

Alternate byte argument.

```asm
; Source    M   X   Instruction       Interpretation
88:BD90   8   8   LDY #$A4          ; Use $A4 with byte indices.
88:BD92   8   8   JSL $828011
88:BD96   8   8   RTS
```

### 88:BD97

In-progress alternation.

```asm
; Source    M   X   Instruction       Interpretation
88:BD97   8   8   LDA $0BCF
88:BD9A   8   8   AND #$7F
88:BD9C   8   8   BEQ $88:BD96      ; Return if player health is zero.
88:BD9E   8   8   LDA $0B9C
88:BDA1   8   8   LSR A
88:BDA2   8   8   BCC $88:BDAD      ; Even global ticks restore the saved value.
88:BDA4   8   8   LDA $36
88:BDA6   8   8   ORA #$04
88:BDA8   8   8   STA $11           ; On odd ticks set bit two.
88:BDAA   8   8   JMP $BD84
```

### 88:BDAD

Restore base attributes.

```asm
; Source    M   X   Instruction       Interpretation
88:BDAD   8   8   LDA $36
88:BDAF   8   8   STA $11           ; Copy +$36 back to +$11.
88:BDB1   8   8   JMP $BD71
```

### 88:BDB4

Projectile switch.

```asm
; Source    M   X   Instruction       Interpretation
88:BDB4   8   8   LDX $01
88:BDB6   8   8   JMP ($BDB9,X)     ; Three phases include a separate cleanup target.
```

### 88:BDBF

Projectile subtype split.

```asm
; Source    M   X   Instruction       Interpretation
88:BDBF   8   8   LDA #$02
88:BDC1   8   8   STA $01           ; Select active phase.
88:BDC3   8   8   LDA #$04
88:BDC5   8   8   STA $12
88:BDC7   8   8   LDA #$08
88:BDC9   8   8   STA $26
88:BDCB   8   8   STA $27
88:BDCD   8   8   STZ $30
88:BDCF   8   8   LDA #$EB
88:BDD1   8   8   STA $11
88:BDD3   8   8   LDA $0B
88:BDD5   8   8   BEQ $88:BDDB      ; Zero retains the default action.
88:BDD7   8   8   LDA #$04
88:BDD9   8   8   STA $02           ; Nonzero starts at action four.
88:BDDB   8   8   LDA #$A0
88:BDDD   8   8   STA $16
88:BDDF   8   8   RTL
```

### 88:BDE0

Projectile service and cancellation.

```asm
; Source    M   X   Instruction       Interpretation
88:BDE0   8   8   LDX $02
88:BDE2   8   8   JSR ($BDF6,X)     ; Call one action first.
88:BDE5   8   8   LDA $1F42
88:BDE8   8   8   BEQ $88:BDEE      ; If $1F42 is nonzero select terminal phase four.
88:BDEA   8   8   LDA #$04
88:BDEC   8   8   STA $01
88:BDEE   8   8   JSL $849B03       ; Still perform the common service this update.
88:BDF2   8   8   JML $8280B4
```

### 88:BE06

Primary projectile startup.

```asm
; Source    M   X   Instruction       Interpretation
88:BE06   8   8   LDX $03
88:BE08   8   8   BNE $88:BE1F      ; Only initialize on a zero step.
88:BE0A   8   8   INC $03
88:BE0C   8   8   LDA #$1E
88:BE0E   8   8   STA $1F           ; Load 30.
88:BE10   8   8   LDA #$A7
88:BE12   8   8   STA $20
88:BE14   8   8   LDA #$D5
88:BE16   8   8   STA $21
88:BE18   8   8   LDA #$02
88:BE1A   8   8   JSL $848F07       ; Select sequence two.
88:BE1E   8   8   RTS
```

### 88:BE1F

Delayed secondary emission.

```asm
; Source    M   X   Instruction       Interpretation
88:BE1F   8   8   DEC $1F
88:BE21   8   8   BNE $88:BE2C      ; Wait until the countdown expires.
88:BE23   8   8   LDA #$02
88:BE25   8   8   STA $02           ; Commit action two before the attempt.
88:BE27   8   8   STZ $03
88:BE29   8   8   JMP $BD28         ; Reuse the same spawner with subtype one.
```

### 88:BE2C

Projectile waiting path.

```asm
; Source    M   X   Instruction       Interpretation
88:BE2C   8   8   JSL $848EEA       ; Advance the sequence.
88:BE30   8   8   RTS
```

### 88:BF44

Projectile exit.

```asm
; Source    M   X   Instruction       Interpretation
88:BF44   8   8   JML $8283A3       ; Tail to the projectile cleanup routine.
```

### 88:BF48

Parent phase switch.

```asm
; Source    M   X   Instruction       Interpretation
88:BF48   8   8   LDX $01
88:BF4A   8   8   JMP ($BF4D,X)     ; Offsets 0, 2 and 4 identify setup, normal service and termination.
```

### 88:BF53

Parent setup selector.

```asm
; Source    M   X   Instruction       Interpretation
88:BF53   8   8   LDX $02
88:BF55   8   8   JMP ($BF58,X)     ; The two wait steps are distinct.
```

### 88:BF5E

Parent setup replaces the placement coordinates.

```asm
; Source    M   X   Instruction       Interpretation
88:BF5E   8   8   LDA #$02
88:BF60   8   8   STA $02           ; Advance to the first wait.
88:BF62   8   8   STZ $28
88:BF64   8   8   LDA #$01
88:BF66   8   8   STA $0E
88:BF68   8   8   STA $2F
88:BF6A   8   8   REP #$20
88:BF6C  16   8   LDA #$11C0
88:BF6F  16   8   STA $05           ; X becomes $11C0.
88:BF71  16   8   LDA #$01E8
88:BF74  16   8   STA $08           ; Y becomes $01E8.
88:BF76  16   8   LDA #$02D2
88:BF79  16   8   STA $12
88:BF7B  16   8   LDA #$0098
88:BF7E  16   8   STA $14
88:BF80  16   8   LDA #$D643
88:BF83  16   8   STA $20
88:BF85  16   8   LDA #$02D2
88:BF88  16   8   STA $1E8D
88:BF8B  16   8   LDA #$0098
88:BF8E  16   8   STA $1E90
88:BF91  16   8   LDA #$1100
88:BF94  16   8   STA $1E5E         ; Seed the horizontal reference to $1100.
88:BF97  16   8   STA $1E60
88:BF9A  16   8   LDA #$0200
88:BF9D  16   8   STA $1E68
88:BFA0  16   8   STA $1E6E
88:BFA3  16   8   SEP #$20
88:BFA5   8   8   STZ $34
88:BFA7   8   8   LDA #$02
88:BFA9   8   8   TRB $00C0         ; Clear mask $02 before starting the gate sequence.
88:BFAC   8   8   JSL $849FE6
88:BFB0   8   8   JML $80E02E       ; Tail into the common setup service.
```

### 88:BFB4

First gate.

```asm
; Source    M   X   Instruction       Interpretation
88:BFB4   8   8   LDA $1F27
88:BFB7   8   8   BNE $88:BFCB      ; Stay here while $1F27 is nonzero.
88:BFB9   8   8   LDA #$04
88:BFBB   8   8   STA $02           ; Arm the second wait.
88:BFBD   8   8   LDA #$D2
88:BFBF   8   8   STA $1E8D
88:BFC2   8   8   LDA #$03
88:BFC4   8   8   STA $1E8E
88:BFC7   8   8   JSL $80E02E       ; Submit the changed request.
88:BFCB   8   8   RTL
```

### 88:BFCC

Second gate and creation attempt.

```asm
; Source    M   X   Instruction       Interpretation
88:BFCC   8   8   LDA $1F27
88:BFCF   8   8   BNE $88:BFCB      ; Busy returns through $BFCB.
88:BFD1   8   8   LDA #$02
88:BFD3   8   8   STA $01           ; Commit phase two before trying allocation.
88:BFD5   8   8   STZ $02
88:BFD7   8   8   LDA #$02
88:BFD9   8   8   TSB $00C0         ; Restore mask $02.
88:BFDC   8   8   JSR $C310         ; No local retry on failure.
88:BFDF   8   8   JSL $80E01E
88:BFE3   8   8   INC $1E88         ; Increment $1E88 on either outcome.
88:BFE6   8   8   RTL
```

### 88:BFE7

Parent polls the child before selecting its action.

```asm
; Source    M   X   Instruction       Interpretation
88:BFE7   8   8   JSR $C3A6
88:BFEA   8   8   BNE $88:BFF3      ; Mismatch enters the normal update.
88:BFEC   8   8   LDA #$04
88:BFEE   8   8   STA $01           ; Equality selects phase four and resets the action.
88:BFF0   8   8   STZ $02
88:BFF2   8   8   RTL
```

### 88:BFF3

Parent normal update.

```asm
; Source    M   X   Instruction       Interpretation
88:BFF3   8   8   STZ $2C
88:BFF5   8   8   LDX $02
88:BFF7   8   8   JSR ($C01F,X)     ; Dispatch through seven action words.
88:BFFA   8   8   LDA $34
88:BFFC   8   8   BMI $88:C002      ; A negative +$34 bypasses the hit service.
88:BFFE   8   8   JSL $849B43
88:C002   8   8   JSL $82D7D0
88:C006   8   8   JSR $C38E
88:C009   8   8   JSR $C333
88:C00C   8   8   JSR $C2FB
88:C00F   8   8   LDA $2C
88:C011   8   8   BEQ $88:C017      ; Skip the conditional call on zero.
88:C013   8   8   JSL $82C70E
88:C017   8   8   BIT $34
88:C019   8   8   BVS $88:BFE6      ; Bit six exits through $BFE6.
88:C01B   8   8   JML $8491BE
```

### 88:C201

Parent follow and release step.

```asm
; Source    M   X   Instruction       Interpretation
88:C201   8   8   REP #$10
88:C203   8  16   LDX $35
88:C205   8  16   LDA $0005,X       ; Read only the low X byte through the saved child address.
88:C208   8  16   STA $05
88:C20A   8  16   SEP #$10
88:C20C   8   8   LDA $1F3F
88:C20F   8   8   BEQ $88:C217      ; Wait for $1F3F.
88:C211   8   8   LDA #$08
88:C213   8   8   STA $02           ; Reset the parent to action eight.
88:C215   8   8   STZ $03
88:C217   8   8   RTS
```

### 88:C218

Parent action $0C.

```asm
; Source    M   X   Instruction       Interpretation
88:C218   8   8   LDX $03
88:C21A   8   8   JMP ($C21D,X)     ; Five steps implement the other side of the handshake.
```

### 88:C227

Select direction.

```asm
; Source    M   X   Instruction       Interpretation
88:C227   8   8   LDA #$02
88:C229   8   8   STA $03
88:C22B   8   8   REP #$30
88:C22D  16  16   LDX #$0180
88:C230  16  16   LDA #$11C0
88:C233  16  16   CMP $05
88:C235  16  16   BCS $88:C23A      ; Retain +$0180 when X is at most $11C0, else choose -$0180.
88:C237  16  16   LDX #$FE80
88:C23A  16  16   STX $1A           ; Save horizontal velocity.
88:C23C  16  16   SEP #$30
88:C23E   8   8   RTS
```

### 88:C23F

Parent horizontal arrival.

```asm
; Source    M   X   Instruction       Interpretation
88:C23F   8   8   REP #$20
88:C241  16   8   LDA $05
88:C243  16   8   SEC
88:C244  16   8   SBC #$11C0
88:C247  16   8   BPL $88:C24D
88:C249  16   8   EOR #$FFFF
88:C24C  16   8   INC A
88:C24D  16   8   CMP #$0002
88:C250  16   8   BCS $88:C263      ; Continue movement if distance is at least two.
88:C252  16   8   LDA #$11C0
88:C255  16   8   STA $05           ; Snap to $11C0.
88:C257  16   8   SEP #$20
88:C259   8   8   LDA #$04
88:C25B   8   8   STA $03
88:C25D   8   8   LDA #$40
88:C25F   8   8   TSB $1F40         ; Publish bit six in the shared byte.
88:C262   8   8   RTS
```

### 88:C263

Continue approach.

```asm
; Source    M   X   Instruction       Interpretation
88:C263  16   8   SEP #$20
88:C265   8   8   JSL $82823E       ; Move horizontally and return.
88:C269   8   8   RTS
```

### 88:C26A

Parent readiness, countdown and exit.

```asm
; Source    M   X   Instruction       Interpretation
88:C26A   8   8   LDA $1F40
88:C26D   8   8   CMP #$C0
88:C26F   8   8   BNE $88:C279      ; Require the entire byte to be $C0.
88:C271   8   8   LDA #$06
88:C273   8   8   STA $03
88:C275   8   8   LDA #$78
88:C277   8   8   STA $33           ; Load 120.
88:C279   8   8   RTS
```

### 88:C27A

Parent wait.

```asm
; Source    M   X   Instruction       Interpretation
88:C27A   8   8   DEC $33
88:C27C   8   8   BNE $88:C282      ; Count down to zero before moving to step eight.
88:C27E   8   8   LDA #$08
88:C280   8   8   STA $03
88:C282   8   8   RTS
```

### 88:C283

Parent release.

```asm
; Source    M   X   Instruction       Interpretation
88:C283   8   8   LDA $1F41
88:C286   8   8   BEQ $88:C28E      ; Wait for a nonzero $1F41.
88:C288   8   8   LDA #$08
88:C28A   8   8   STA $02           ; Resume action eight.
88:C28C   8   8   STZ $03
88:C28E   8   8   RTS
```

### 88:C310

Find a regular enemy slot.

```asm
; Source    M   X   Instruction       Interpretation
88:C310   8   8   JSL $828321       ; The allocator returns with byte accumulator, word index and Z indicating success.
```

### 88:C314

Claim and cross-link the two actor records.

```asm
; Source    M   X   Instruction       Interpretation
88:C314   8  16   BNE $88:C330      ; Nonzero skips all stores.
88:C316   8  16   INC $0000,X       ; Mark the child active.
88:C319   8  16   LDA #$61
88:C31B   8  16   STA $000A,X       ; Write $61 into its enemy selector.
88:C31E   8  16   STX $35           ; Retain the child address in the parent.
88:C320   8  16   REP #$20
88:C322  16  16   TDC
88:C323  16  16   STA $0037,X       ; Save the parent direct page in the child.
88:C326  16  16   LDA $05
88:C328  16  16   STA $0005,X       ; Copy integer X.
88:C32B  16  16   LDA $08
88:C32D  16  16   STA $0008,X       ; Copy integer Y.
```

### 88:C330

Common return after allocation.

```asm
; Source    M   X   Instruction       Interpretation
88:C330  16  16   SEP #$30          ; Normalize both widths before any width-dependent operand. A was wide on success and narrow on failure.
88:C332   8   8   RTS
```

### 88:C3A6

Poll by retained address.

```asm
; Source    M   X   Instruction       Interpretation
88:C3A6   8   8   REP #$10
88:C3A8   8  16   LDX $35
88:C3AA   8  16   LDA $0002,X       ; Follow parent +$35 to the child action byte. There is no local validity test.
88:C3AD   8  16   CMP #$10          ; Compare against $10, preserving Z through SEP.
88:C3AF   8  16   SEP #$10
88:C3B1   8   8   RTS
```

## Sources

- `docs/bosses/X1.md`
- `XSharp.LevelSandbox/Assets/Levels/X1/11.xlevel`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/DRex/DRex.cs`
- `EnemyExtractor/RomImage.cs`
- `tools/parity/test_x1_fortress_victory.py`
- `docs/parity/native-code/x1/x1-actor-62.md`
- `docs/parity/native-code/x1/x1-actor-5d.md`
- `docs/parity/native-code/x1/x1-service-8196dc.md`

## Open questions

- Identification follows the staged $62 encounter and its allocation path. The slot link alone does not determine which physical part is shown. The XSharp class and level loader establish a name and creation site only.
- The six action rows and three repeat rows assume the normal $86 data bank. Their counts describe table entries. No uniformity or observed timing is assumed for the generator, helper calls or scheduler.
- The controlled shot uses a fresh pellet, synthetic target HP and an exhausted small pool. A separate free slot reaches the first cartridge access at $84:A46D. Confirm live travel time, ordinary effect occupancy, later attack orders and player admission across interrupts.

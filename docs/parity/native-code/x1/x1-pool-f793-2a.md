# X1 — D-Rex projectile $2A, delayed second slot and leftward flight

X1 USA 1.0 uses the eight $40-byte slots at $1428 for this two-part attack. The stage $0B type 3 record at $85:A565 places D-Rex $62 with parameter zero at (4576,640). Its runtime $61 partner synchronizes through $1F40, then requests F793 ID $2A subtype zero at (4544,633). That slot requests subtype one once after 30 countdown visits. The new slot holds for four groups of 31 active visits, samples player Y once, then accelerates upward while travelling left to X $1100. For ordinary nonnegative Y gaps below 1024 and no interruption, 32 position updates cover the 192 pixels. A following visit clamps X and switches phase. Contact precedes submission even on the visit that queues removal. XSharp maps $62 to DRex and its class is empty in the inspected checkout. The original separates the stage record, linked enemy and two independent projectile lifetimes.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| F793 projectile direct page, eight slots at $1428 with stride $40 | +$00 | 1 | Activity becomes one on allocation. The allocator requires this and the next byte to be zero. | `88:BD47`, `80:D4AB`, `82:83A5` |
| F793 projectile direct page, eight slots at $1428 with stride $40 | +$01 | 1 | Even lifecycle offset. Zero initializes, two updates, four frees on the next dispatch. | `88:BDB4`, `88:BDC1`, `88:BDEC`, `88:BE48`, `88:BF3D` |
| F793 projectile direct page, eight slots at $1428 with stride $40 | +$02 | 1 | Even phase. Zero and two belong to the primary, four through $0E to the secondary. | `88:BDD9`, `88:BDE0`, `88:BE25`, `88:BEDA`, `88:BF18` |
| F793 projectile direct page, eight slots at $1428 with stride $40 | +$03 | 1 | Phase arm latch. Setup increments it, transitions clear it. | `88:BE0A`, `88:BE27`, `88:BEE7`, `88:BF1A` |
| F793 projectile direct page, eight slots at $1428 with stride $40 | +$04 | 3 | X with fraction first. Spawn and clamp write only the integer word at +$05. | `88:BD6B`, `80:D4EB`, `82:8211`, `82:821E`, `88:BF12` |
| F793 projectile direct page, eight slots at $1428 with stride $40 | +$07 | 3 | Y with fraction first. Positive vertical speed reduces this position. | `88:BD66`, `80:D4EF`, `82:8227`, `82:823A`, `88:BEF4` |
| F793 projectile direct page, eight slots at $1428 with stride $40 | +$0A | 1 | Local pool selector $2A, doubled before the table lookup. | `88:BD4C`, `80:D4F9` |
| F793 projectile direct page, eight slots at $1428 with stride $40 | +$0B | 1 | Constructor subtype. Zero creates the stationary parent. One selects the delayed moving child. | `88:BD52`, `88:BDD3` |
| F793 projectile direct page, eight slots at $1428 with stride $40 | +$0E | 1 | Previous submission $81 becomes one before contact. Rejection sets zero. | `80:D4F7`, `84:9B09`, `82:80D6`, `82:80DD` |
| F793 projectile direct page, eight slots at $1428 with stride $40 | +$0F | 1 | Sequence status bit seven is sampled before the terminal tick. | `88:BF37` |
| F793 projectile direct page, eight slots at $1428 with stride $40 | +$11 | 1 | Copied initially, overwritten by $EB, later read during overlap setup. | `88:BD57`, `88:BDD1`, `84:9C3F` |
| F793 projectile direct page, eight slots at $1428 with stride $40 | +$12 | 1 | Submission selector four. | `88:BDC5`, `82:80E1` |
| F793 projectile direct page, eight slots at $1428 with stride $40 | +$18 | 1 | Producer byte copied at construction. | `88:BD5C` |
| F793 projectile direct page, eight slots at $1428 with stride $40 | +$1A | 2 | Signed 8.8 X speed, initialized to $FA00 and decremented by unsigned +$1F each flight step. | `88:BEEE`, `82:81C5`, `82:81CB`, `82:820F` |
| F793 projectile direct page, eight slots at $1428 with stride $40 | +$1C | 2 | Signed 8.8 upward speed. For acceleration a, step n gives cumulative upward displacement a*n*(n+1)/512 pixels before wrapping. | `88:BEF0`, `82:81BB`, `82:81BD`, `82:8225` |
| F793 projectile direct page, eight slots at $1428 with stride $40 | +$1E | 1 | Low byte of the nonnegative signed Y difference divided by four, added to upward speed every movement step. | `88:BEF2`, `88:BEFE`, `82:81B6` |
| F793 projectile direct page, eight slots at $1428 with stride $40 | +$1F | 1 | Countdown until flight. The word store at +$1E reuses this as the high quotient byte, zero for gaps below 1024. | `88:BE0E`, `88:BE39`, `88:BEC3`, `88:BEFE`, `82:81C0` |
| F793 projectile direct page, eight slots at $1428 with stride $40 | +$20 | 2 | Bank $86 contact descriptor. A zero pointer rejects contact. The secondary writes none during its first two holds. | `88:BE12`, `88:BE16`, `88:BE9F`, `88:BEC7`, `84:9C0F`, `84:9C47` |
| F793 projectile direct page, eight slots at $1428 with stride $40 | +$22 | 2 | Previous integer X in the ordinary pass. | `80:D4ED` |
| F793 projectile direct page, eight slots at $1428 with stride $40 | +$24 | 2 | Previous integer Y in the ordinary pass. | `80:D4F1` |
| F793 projectile direct page, eight slots at $1428 with stride $40 | +$26 | 1 | Base damage eight for the ordinary player path. | `88:BDC9`, `84:9D37` |
| F793 projectile direct page, eight slots at $1428 with stride $40 | +$27 | 1 | Nonzero permits contact testing. | `88:BDCB`, `84:9B05` |
| F793 projectile direct page, eight slots at $1428 with stride $40 | +$30 | 1 | Set to 30 across phases four and six. The contact entry shown does not gate directly on this field. | `88:BDCD`, `88:BE59`, `88:BE9B`, `88:BF2E` |
| D-Rex linked actor $61 | +$02 | 1 | Action byte offset including $0C firing and $10 terminal wait. | `88:B6D9`, `88:B6F7`, `88:BBA8` |
| D-Rex linked actor $61 | +$03 | 1 | Nested firing step. Six tests readiness and eight waits after a request. | `88:BA9E`, `88:BB2A`, `88:BB73` |
| D-Rex linked actor $61 | +$33 | 1 | 120 after a request, then 94 or 20 according to health. Also used by the terminal wait. | `88:BB2E`, `88:BB3C`, `88:BB50`, `88:BB60`, `88:B734` |
| D-Rex linked actor $61 | +$37 | 2 | Back pointer to the placed actor, written through the returned enemy index. | `88:C323` |
| D-Rex linked actor $61 | +$3A | 1 | Retry table row displacement, zero, $10 or $20. | `88:BACA`, `88:BB6B`, `88:BB82`, `88:BB86` |
| D-Rex placed actor $62 | +$35 | 2 | Forward pointer to the linked enemy slot on success. | `88:C31E`, `88:C3A8` |
| Low WRAM | $0000 | 1 | Temporary requested projectile subtype across allocation. | `88:BD3E`, `88:BD4F` |
| Low WRAM | $0002 | 2 | Temporary integer Y displacement, 26 for the primary and zero for the secondary. | `88:BD28`, `88:BD34`, `88:BD39`, `88:BD63` |
| Low WRAM | $0BB0 | 2 | Integer player Y sampled once when flight arms. | `88:BEF7` |
| Low WRAM | $1F14 | 1 | Special projectile pass selector set during the linked actor terminal wait. | `80:D24D`, `88:B73B`, `88:B759` |
| Low WRAM | $1F40 | 1 | Shared readiness. The linked actor sets $80 and the placed actor sets $40. | `88:BACC`, `88:BB12`, `88:C25F`, `88:BB21` |
| Low WRAM | $1F42 | 1 | Linked terminal wait increments this byte. Active projectiles queue release when it is nonzero. | `88:B74A`, `88:BDE5` |
| Low WRAM | $1F99 | 1 | Bit two selects rounded-up half damage. | `84:9D3C`, `84:9D3F` |
| D-Rex linked actor $61 | +$39 | 1 | Action selection row from zero to $50. This differs from the in-action retry row at +$3A. | `88:B6A6`, `88:B8D1`, `88:B8EA`, `88:B8EE` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F7E7` | `C6 F8` | `80` | `80:F8C6` | `80:D4FD` | Projectile $2A at byte offset 54 hex, one word in the program bank. |
| `80:F9B5` | `AC FB` | `80` | `80:FBAC` | `80:D55A` | Linked and placed enemy dispatch at byte offset C2 hex, one word in the program bank. |
| `80:F9B7` | `B1 FB` | `80` | `80:FBB1` | `80:D55A` | Linked and placed enemy dispatch at byte offset C4 hex, one word in the program bank. |
| `88:BDB9` | `BF BD` | `88` | `88:BDBF` | `88:BDB6` | Projectile lifecycle at byte offset 00 hex, one word in the program bank. |
| `88:BDBB` | `E0 BD` | `88` | `88:BDE0` | `88:BDB6` | Projectile lifecycle at byte offset 02 hex, one word in the program bank. |
| `88:BDBD` | `44 BF` | `88` | `88:BF44` | `88:BDB6` | Projectile lifecycle at byte offset 04 hex, one word in the program bank. |
| `88:BDF6` | `06 BE` | `88` | `88:BE06` | `88:BDE2` | Projectile phase at byte offset 00 hex, one word in the program bank. |
| `88:BDF8` | `31 BE` | `88` | `88:BE31` | `88:BDE2` | Projectile phase at byte offset 02 hex, one word in the program bank. |
| `88:BDFA` | `4F BE` | `88` | `88:BE4F` | `88:BDE2` | Projectile phase at byte offset 04 hex, one word in the program bank. |
| `88:BDFC` | `71 BE` | `88` | `88:BE71` | `88:BDE2` | Projectile phase at byte offset 06 hex, one word in the program bank. |
| `88:BDFE` | `91 BE` | `88` | `88:BE91` | `88:BDE2` | Projectile phase at byte offset 08 hex, one word in the program bank. |
| `88:BE00` | `BB BE` | `88` | `88:BEBB` | `88:BDE2` | Projectile phase at byte offset 0A hex, one word in the program bank. |
| `88:BE02` | `E3 BE` | `88` | `88:BEE3` | `88:BDE2` | Projectile phase at byte offset 0C hex, one word in the program bank. |
| `88:BE04` | `28 BF` | `88` | `88:BF28` | `88:BDE2` | Projectile phase at byte offset 0E hex, one word in the program bank. |
| `88:BF4D` | `53 BF` | `88` | `88:BF53` | `88:BF4A` | Placed actor lifecycle at byte offset 00 hex, one word in the program bank. |
| `88:BF4F` | `E7 BF` | `88` | `88:BFE7` | `88:BF4A` | Placed actor lifecycle at byte offset 02 hex, one word in the program bank. |
| `88:BF51` | `8F C2` | `88` | `88:C28F` | `88:BF4A` | Placed actor lifecycle at byte offset 04 hex, one word in the program bank. |
| `88:BF58` | `5E BF` | `88` | `88:BF5E` | `88:BF55` | Placed actor setup at byte offset 00 hex, one word in the program bank. |
| `88:BF5A` | `B4 BF` | `88` | `88:BFB4` | `88:BF55` | Placed actor setup at byte offset 02 hex, one word in the program bank. |
| `88:BF5C` | `CC BF` | `88` | `88:BFCC` | `88:BF55` | Placed actor setup at byte offset 04 hex, one word in the program bank. |
| `88:B68E` | `94 B6` | `88` | `88:B694` | `88:B68B` | Linked actor lifecycle at byte offset 00 hex, one word in the program bank. |
| `88:B690` | `C7 B6` | `88` | `88:B6C7` | `88:B68B` | Linked actor lifecycle at byte offset 02 hex, one word in the program bank. |
| `88:B692` | `BB BB` | `88` | `88:BBBB` | `88:B68B` | Linked actor lifecycle at byte offset 04 hex, one word in the program bank. |
| `88:B71A` | `BA B7` | `88` | `88:B7BA` | `88:B6DB` | Linked actor action at byte offset 00 hex, one word in the program bank. |
| `88:B71C` | `E2 B7` | `88` | `88:B7E2` | `88:B6DB` | Linked actor action at byte offset 02 hex, one word in the program bank. |
| `88:B71E` | `6C B8` | `88` | `88:B86C` | `88:B6DB` | Linked actor action at byte offset 04 hex, one word in the program bank. |
| `88:B720` | `BB B8` | `88` | `88:B8BB` | `88:B6DB` | Linked actor action at byte offset 06 hex, one word in the program bank. |
| `88:B722` | `F5 B8` | `88` | `88:B8F5` | `88:B6DB` | Linked actor action at byte offset 08 hex, one word in the program bank. |
| `88:B724` | `57 B9` | `88` | `88:B957` | `88:B6DB` | Linked actor action at byte offset 0A hex, one word in the program bank. |
| `88:B726` | `9E BA` | `88` | `88:BA9E` | `88:B6DB` | Linked actor action at byte offset 0C hex, one word in the program bank. |
| `88:B728` | `CC B9` | `88` | `88:B9CC` | `88:B6DB` | Linked actor action at byte offset 0E hex, one word in the program bank. |
| `88:B72A` | `2C B7` | `88` | `88:B72C` | `88:B6DB` | Linked actor action at byte offset 10 hex, one word in the program bank. |
| `88:BAA3` | `B3 BA` | `88` | `88:BAB3` | `88:BAA0` | Linked actor firing step at byte offset 00 hex, one word in the program bank. |
| `88:BAA5` | `D0 BA` | `88` | `88:BAD0` | `88:BAA0` | Linked actor firing step at byte offset 02 hex, one word in the program bank. |
| `88:BAA7` | `FF BA` | `88` | `88:BAFF` | `88:BAA0` | Linked actor firing step at byte offset 04 hex, one word in the program bank. |
| `88:BAA9` | `21 BB` | `88` | `88:BB21` | `88:BAA0` | Linked actor firing step at byte offset 06 hex, one word in the program bank. |
| `88:BAAB` | `38 BB` | `88` | `88:BB38` | `88:BAA0` | Linked actor firing step at byte offset 08 hex, one word in the program bank. |
| `88:BAAD` | `5C BB` | `88` | `88:BB5C` | `88:BAA0` | Linked actor firing step at byte offset 0A hex, one word in the program bank. |
| `88:BAAF` | `89 BB` | `88` | `88:BB89` | `88:BAA0` | Linked actor firing step at byte offset 0C hex, one word in the program bank. |
| `88:BAB1` | `99 BB` | `88` | `88:BB99` | `88:BAA0` | Linked actor firing step at byte offset 0E hex, one word in the program bank. |
| `80:F8C7` | `B4 BD 88` | encoded | `88:BDB4` | `80:F8C6` | Projectile $2A long entry. |
| `80:D258` | `A3 D4` | `80` | `80:D4A3` | `80:D257` | Ordinary projectile pass. |
| `80:D4B0` | `E9 D4` | `80` | `80:D4E9` | `80:D4AF` | Slot prelude. |
| `80:D272` | `00 D5` | `80` | `80:D500` | `80:D271` | Ordinary enemy pass. |
| `80:D50D` | `46 D5` | `80` | `80:D546` | `80:D50C` | Enemy dispatch prelude. |
| `80:FBAD` | `89 B6 88` | encoded | `88:B689` | `80:FBAC` | Linked $61 entry. |
| `80:FBB2` | `48 BF 88` | encoded | `88:BF48` | `80:FBB1` | Placed $62 entry. |
| `88:BFDD` | `10 C3` | `88` | `88:C310` | `88:BFDC` | Linked actor constructor. |
| `88:C311` | `21 83 82` | encoded | `82:8321` | `88:C310` | Enemy allocator. |
| `88:BB31` | `32 BD` | `88` | `88:BD32` | `88:BB30` | Primary allocation setup. |
| `88:BE2A` | `28 BD` | `88` | `88:BD28` | `88:BE29` | Secondary allocation setup. |
| `88:BD42` | `58 83 82` | encoded | `82:8358` | `88:BD41` | Projectile allocator. |
| `88:BDEF` | `03 9B 84` | encoded | `84:9B03` | `88:BDEE` | Player contact before submission. |
| `88:BDF3` | `B4 80 82` | encoded | `82:80B4` | `88:BDF2` | Submission tail call. |
| `88:BF45` | `A3 83 82` | encoded | `82:83A3` | `88:BF44` | Free this slot. |
| `88:BF20` | `B2 81 82` | encoded | `82:81B2` | `88:BF1F` | Velocity and position integration. |
| `84:9B20` | `0E 9C 84` | encoded | `84:9C0E` | `84:9B1F` | Player overlap. |
| `84:9B36` | `0E 9C 84` | encoded | `84:9C0E` | `84:9B35` | Alternate overlap. |
| `84:9B26` | `07 9D` | `84` | `84:9D07` | `84:9B25` | Player response. |
| `84:9B3C` | `7E 9D` | `84` | `84:9D7E` | `84:9B3B` | Alternate response. |
| `88:C02B` | `18 C2` | `88` | `88:C218` | `88:BFF7` | Placed actor firing action at byte offset 0C hex, one word in the program bank. |
| `88:C21D` | `27 C2` | `88` | `88:C227` | `88:C21A` | Placed actor firing step at byte offset 00 hex, one word in the program bank. |
| `88:C21F` | `3F C2` | `88` | `88:C23F` | `88:C21A` | Placed actor firing step at byte offset 02 hex, one word in the program bank. |
| `88:C221` | `6A C2` | `88` | `88:C26A` | `88:C21A` | Placed actor firing step at byte offset 04 hex, one word in the program bank. |
| `88:C223` | `7A C2` | `88` | `88:C27A` | `88:C21A` | Placed actor firing step at byte offset 06 hex, one word in the program bank. |
| `88:C225` | `83 C2` | `88` | `88:C283` | `88:C21A` | Placed actor firing step at byte offset 08 hex, one word in the program bank. |
| `82:80EE` | `35 81` | `82` | `82:8135` | `82:80E7` | Submission selector four at byte offset 04 hex, one word in the program bank. |
| `88:BFE8` | `A6 C3` | `88` | `88:C3A6` | `88:BFE7` | Check the linked actor action. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:801B

Ordinary data bank setup.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86          ; Select bank $86 for absolute ROM data reads including the producer retry table.
80:801D   8   8   PHA
80:801E   8   8   PLB               ; Install DBR.
```

### 80:D24D

Choose slot update mode.

```asm
; Source    M   X   Instruction       Interpretation
80:D24D   8   8   LDX $1F14         ; Check $1F14 before scanning.
80:D250   8   8   BEQ $80:D257
80:D252   8   8   JSR $D4C0         ; Nonzero selects a combined special pass.
80:D255   8   8   BRA $80:D25A
```

### 80:D257

Ordinary projectile pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D257   8   8   JSR $D4A3         ; Call the ascending projectile loop before the enemy loop.
```

### 80:D271

Subsequent enemy pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D271   8   8   JSR $D500         ; A shot allocated here first runs in a later projectile pass.
```

### 80:D4A3

Eight ordinary projectile slots.

```asm
; Source    M   X   Instruction       Interpretation
80:D4A3   8   8   REP #$20
80:D4A5  16   8   LDA #$1428
80:D4A8  16   8   TCD               ; Set direct page to this slot.
80:D4A9  16   8   SEP #$30          ; Force byte registers before each dispatch.
80:D4AB   8   8   LDA $00
80:D4AD   8   8   BEQ $80:D4B2      ; Bypass an inactive entry.
80:D4AF   8   8   JSR $D4E9         ; Call its handler through the saved-position prelude.
80:D4B2   8   8   REP #$21
80:D4B4  16   8   TDC
80:D4B5  16   8   ADC #$0040        ; Add one $40-byte stride. A newly filled higher slot is still ahead.
80:D4B8  16   8   CMP #$1628
80:D4BB  16   8   BCC $80:D4A8      ; Stop at exclusive $1628.
80:D4BD  16   8   SEP #$30
80:D4BF   8   8   RTS
```

### 80:D4C0

Special pass starts one pool earlier at $1228.

```asm
; Source    M   X   Instruction       Interpretation
80:D4C0   8   8   REP #$20
80:D4C2  16   8   LDA #$1228
80:D4C5  16   8   TCD
80:D4C6  16   8   SEP #$30
80:D4C8   8   8   LDA $00
80:D4CA   8   8   BEQ $80:D4DB      ; Skip zero.
80:D4CC   8   8   BPL $80:D4D3      ; Positive active slots such as a fresh $2A bypass state progression.
80:D4CE   8   8   JSR $D4F3         ; A negative slot enters past the position snapshot.
80:D4D1   8   8   BRA $80:D4DB
```

### 80:D4D3

Special-pass submission and advance.

```asm
; Source    M   X   Instruction       Interpretation
80:D4D3   8   8   LDA $0E
80:D4D5   8   8   BPL $80:D4DB      ; Require bit 7 before resubmission.
80:D4D7   8   8   JSL $8280B4       ; Call the ordinary camera test.
80:D4DB   8   8   REP #$21
80:D4DD  16   8   TDC
80:D4DE  16   8   ADC #$0040
80:D4E1  16   8   CMP #$1628
80:D4E4  16   8   BCC $80:D4C5      ; Continue in ascending steps to the same exclusive end.
80:D4E6  16   8   SEP #$30
80:D4E8   8   8   RTS
```

### 80:D4E9

Save integer position and resolve the F793 pool ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D4E9   8   8   REP #$20
80:D4EB  16   8   LDA $05
80:D4ED  16   8   STA $22           ; Snapshot X.
80:D4EF  16   8   LDA $08
80:D4F1  16   8   STA $24           ; Snapshot Y.
80:D4F3  16   8   SEP #$20
80:D4F5   8   8   LDA #$80
80:D4F7   8   8   TRB $0E           ; Clear bit 7 in the previous submission result, preserving its low bits.
80:D4F9   8   8   LDA $0A           ; Load the pool-local ID.
80:D4FB   8   8   ASL A             ; Double $2A to $54.
80:D4FC   8   8   TAX
80:D4FD   8   8   JMP ($F793,X)     ; Read a bank $80 word at $F793+$54.
```

### 80:F8C6

Projectile trampoline, byte registers.

```asm
; Source    M   X   Instruction       Interpretation
80:F8C6   8   8   JSL $88BDB4       ; The complete long operand selects $88:BDB4.
80:F8CA   8   8   RTS               ; Return to the short caller after the bank $88 path returns long.
```

### 88:BDB4

Projectile lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
88:BDB4   8   8   LDX $01           ; Use the outer state as a raw even byte displacement.
88:BDB6   8   8   JMP ($BDB9,X)     ; Three words select setup, active processing or release.
```

### 88:BDBF

First dispatch initializes the slot without contact or submission.

```asm
; Source    M   X   Instruction       Interpretation
88:BDBF   8   8   LDA #$02
88:BDC1   8   8   STA $01           ; Select active state for the next visit.
88:BDC3   8   8   LDA #$04
88:BDC5   8   8   STA $12           ; Set submission selector four.
88:BDC7   8   8   LDA #$08
88:BDC9   8   8   STA $26           ; Install contact damage eight.
88:BDCB   8   8   STA $27           ; Set the contact gate to eight.
88:BDCD   8   8   STZ $30           ; Clear the local flag.
88:BDCF   8   8   LDA #$EB
88:BDD1   8   8   STA $11           ; Replace the producer copy with $EB.
88:BDD3   8   8   LDA $0B
88:BDD5   8   8   BEQ $88:BDDB      ; Subtype zero keeps the fresh phase zero.
88:BDD7   8   8   LDA #$04
88:BDD9   8   8   STA $02           ; Any nonzero subtype starts at phase four.
88:BDDB   8   8   LDA #$A0
88:BDDD   8   8   STA $16           ; Set $16 to $A0.
88:BDDF   8   8   RTL
```

### 88:BDE0

One phase call, global retirement test, then contact and submission.

```asm
; Source    M   X   Instruction       Interpretation
88:BDE0   8   8   LDX $02
88:BDE2   8   8   JSR ($BDF6,X)     ; Eight bank $88 words indexed directly by phase.
88:BDE5   8   8   LDA $1F42         ; Read $1F42 after the phase, allowing even a final allocation attempt.
88:BDE8   8   8   BEQ $88:BDEE
88:BDEA   8   8   LDA #$04
88:BDEC   8   8   STA $01           ; Queue release on any nonzero global value.
88:BDEE   8   8   JSL $849B03       ; Test contact using prior submission status.
88:BDF2   8   8   JML $8280B4       ; Tail-call submission even when release was queued.
```

### 88:BF44

Outer state four.

```asm
; Source    M   X   Instruction       Interpretation
88:BF44   8   8   JML $8283A3       ; Release on this visit and return through the long caller.
```

### 88:BE06

Phase zero starts the primary hold.

```asm
; Source    M   X   Instruction       Interpretation
88:BE06   8   8   LDX $03
88:BE08   8   8   BNE $88:BE1F      ; Branch to countdown if armed.
88:BE0A   8   8   INC $03           ; Arm exactly once.
88:BE0C   8   8   LDA #$1E
88:BE0E   8   8   STA $1F           ; Set 30 without decrementing on this visit.
88:BE10   8   8   LDA #$A7
88:BE12   8   8   STA $20           ; Write the low byte of centered extents (38,20) at $86:D5A7.
88:BE14   8   8   LDA #$D5
88:BE16   8   8   STA $21           ; Complete the descriptor word.
88:BE18   8   8   LDA #$02
88:BE1A   8   8   JSL $848F07       ; Start sequence two.
88:BE1E   8   8   RTS
```

### 88:BE1F

Primary countdown and one-shot handoff.

```asm
; Source    M   X   Instruction       Interpretation
88:BE1F   8   8   DEC $1F
88:BE21   8   8   BNE $88:BE2C      ; Nonzero ticks normally.
88:BE23   8   8   LDA #$02
88:BE25   8   8   STA $02           ; Commit phase two before attempting to allocate.
88:BE27   8   8   STZ $03           ; Reset the arm latch.
88:BE29   8   8   JMP $BD28         ; Tail-call subtype one creation instead of ticking on expiry.
```

### 88:BE2C

Unexpired primary hold.

```asm
; Source    M   X   Instruction       Interpretation
88:BE2C   8   8   JSL $848EEA       ; Advance the current sequence.
88:BE30   8   8   RTS
```

### 88:BE31

Phase two starts the remaining primary lifetime.

```asm
; Source    M   X   Instruction       Interpretation
88:BE31   8   8   LDX $03
88:BE33   8   8   BNE $88:BE42      ; Separate setup and countdown visits.
88:BE35   8   8   INC $03
88:BE37   8   8   LDA #$3C
88:BE39   8   8   STA $1F           ; Set 60.
88:BE3B   8   8   LDA #$03
88:BE3D   8   8   JSL $848F07       ; Select sequence three and retain the descriptor.
88:BE41   8   8   RTS
```

### 88:BE42

Primary retirement.

```asm
; Source    M   X   Instruction       Interpretation
88:BE42   8   8   DEC $1F
88:BE44   8   8   BNE $88:BE4A      ; Until zero, skip the retirement write.
88:BE46   8   8   LDA #$04
88:BE48   8   8   STA $01           ; Queue release on primary visit 93 under uninterrupted updates.
88:BE4A   8   8   JSL $848EEA       ; Tick even on expiry. Visit 94 releases.
88:BE4E   8   8   RTS
```

### 88:BE4F

Phase four starts the first secondary hold.

```asm
; Source    M   X   Instruction       Interpretation
88:BE4F   8   8   LDX $03
88:BE51   8   8   BNE $88:BE62      ; Revisit the countdown if armed.
88:BE53   8   8   INC $03
88:BE55   8   8   LDA #$1E
88:BE57   8   8   STA $1F           ; Store 30.
88:BE59   8   8   STA $30           ; Mirror 30 into $30 without installing a descriptor.
88:BE5B   8   8   LDA #$04
88:BE5D   8   8   JSL $848F07       ; Select sequence four.
88:BE61   8   8   RTS
```

### 88:BE62

Phase four countdown.

```asm
; Source    M   X   Instruction       Interpretation
88:BE62   8   8   DEC $1F
88:BE64   8   8   BNE $88:BE6C      ; A nonzero count skips the transition.
88:BE66   8   8   LDA #$06
88:BE68   8   8   STA $02           ; Advance to six after 30 decrements.
88:BE6A   8   8   STZ $03           ; Clear the arm latch.
88:BE6C   8   8   JSL $848EEA       ; Tick on both paths.
88:BE70   8   8   RTS
```

### 88:BE71

Phase six starts a second stationary hold.

```asm
; Source    M   X   Instruction       Interpretation
88:BE71   8   8   LDX $03
88:BE73   8   8   BNE $88:BE82      ; Bypass setup if armed.
88:BE75   8   8   INC $03
88:BE77   8   8   LDA #$1E
88:BE79   8   8   STA $1F           ; Reset to 30 and leave the descriptor untouched.
88:BE7B   8   8   LDA #$05
88:BE7D   8   8   JSL $848F07       ; Select sequence five.
88:BE81   8   8   RTS
```

### 88:BE82

Phase six countdown.

```asm
; Source    M   X   Instruction       Interpretation
88:BE82   8   8   DEC $1F
88:BE84   8   8   BNE $88:BE8C      ; Tick alone until expiry.
88:BE86   8   8   LDA #$08
88:BE88   8   8   STA $02           ; Advance to eight.
88:BE8A   8   8   STZ $03           ; Clear the arm latch.
88:BE8C   8   8   JSL $848EEA       ; Advance the sequence even when changing phase.
88:BE90   8   8   RTS
```

### 88:BE91

Phase eight first installs an explicit secondary descriptor.

```asm
; Source    M   X   Instruction       Interpretation
88:BE91   8   8   LDX $03
88:BE93   8   8   BNE $88:BEAC      ; Skip setup on subsequent visits.
88:BE95   8   8   INC $03
88:BE97   8   8   LDA #$1E
88:BE99   8   8   STA $1F           ; Start another 30.
88:BE9B   8   8   STZ $30           ; Clear $30 on secondary visit 64.
88:BE9D   8   8   LDA #$AB
88:BE9F   8   8   STA $20           ; Begin the centered (20,20) extents pointer.
88:BEA1   8   8   LDA #$D5
88:BEA3   8   8   STA $21           ; Complete $86:D5AB.
88:BEA5   8   8   LDA #$06
88:BEA7   8   8   JSL $848F07       ; Select sequence six.
88:BEAB   8   8   RTS
```

### 88:BEAC

Phase eight countdown.

```asm
; Source    M   X   Instruction       Interpretation
88:BEAC   8   8   DEC $1F
88:BEAE   8   8   BNE $88:BEB6      ; Continue while nonzero.
88:BEB0   8   8   LDA #$0A
88:BEB2   8   8   STA $02           ; Advance to $0A.
88:BEB4   8   8   STZ $03           ; Reset the latch.
88:BEB6   8   8   JSL $848EEA       ; Tick on both paths.
88:BEBA   8   8   RTS
```

### 88:BEBB

Phase $0A is the last stationary hold.

```asm
; Source    M   X   Instruction       Interpretation
88:BEBB   8   8   LDX $03
88:BEBD   8   8   BNE $88:BED4      ; Branch to countdown if armed.
88:BEBF   8   8   INC $03
88:BEC1   8   8   LDA #$1E
88:BEC3   8   8   STA $1F           ; Set 30.
88:BEC5   8   8   LDA #$AF
88:BEC7   8   8   STA $20           ; Begin the centered (26,26) extents pointer.
88:BEC9   8   8   LDA #$D5
88:BECB   8   8   STA $21           ; Complete $86:D5AF. This descriptor persists into flight.
88:BECD   8   8   LDA #$07
88:BECF   8   8   JSL $848F07       ; Select sequence seven.
88:BED3   8   8   RTS
```

### 88:BED4

Phase $0A countdown.

```asm
; Source    M   X   Instruction       Interpretation
88:BED4   8   8   DEC $1F
88:BED6   8   8   BNE $88:BEDE      ; Skip the phase write while nonzero.
88:BED8   8   8   LDA #$0C
88:BEDA   8   8   STA $02           ; Queue flight after four holds of one setup and 30 decrements each.
88:BEDC   8   8   STZ $03           ; Clear the latch.
88:BEDE   8   8   JSL $848EEA       ; Tick the outgoing sequence.
88:BEE2   8   8   RTS
```

### 88:BEE3

Phase $0C samples the vertical separation once, on secondary visit 126.

```asm
; Source    M   X   Instruction       Interpretation
88:BEE3   8   8   LDX $03
88:BEE5   8   8   BNE $88:BF09      ; Subsequent visits skip initialization.
88:BEE7   8   8   INC $03
88:BEE9   8   8   REP #$20
88:BEEB  16   8   LDA #$FA00
88:BEEE  16   8   STA $1A           ; Set horizontal speed to minus six in 8.8 fixed point.
88:BEF0  16   8   STZ $1C           ; Clear initial upward speed.
88:BEF2  16   8   STZ $1E           ; Clear both acceleration bytes, replacing the expired timer.
88:BEF4  16   8   LDA $08
88:BEF6  16   8   SEC
88:BEF7  16   8   SBC $0BB0         ; Subtract integer player Y from projectile Y in 16 bits.
88:BEFA  16   8   BMI $88:BF00      ; Keep zero if the wrapped difference has its sign bit set.
88:BEFC  16   8   LSR A
88:BEFD  16   8   LSR A
88:BEFE  16   8   STA $1E           ; Store the full quotient after two right shifts. Its high byte can affect horizontal motion.
88:BF00  16   8   SEP #$20
88:BF02   8   8   LDA #$44
88:BF04   8   8   JSL $8088A2       ; Issue a single driver command and return without moving.
88:BF08   8   8   RTS
```

### 88:BF09

Test the left boundary before motion.

```asm
; Source    M   X   Instruction       Interpretation
88:BF09   8   8   REP #$20
88:BF0B  16   8   LDA #$1100
88:BF0E  16   8   CMP $05
88:BF10  16   8   BCC $88:BF1D      ; Unsigned X above $1100 takes another step.
88:BF12  16   8   STA $05           ; Otherwise clamp only integer X.
88:BF14  16   8   SEP #$20
88:BF16   8   8   LDA #$0E
88:BF18   8   8   STA $02           ; Advance to $0E without a motion or sequence tick.
88:BF1A   8   8   STZ $03           ; Reset the latch.
88:BF1C   8   8   RTS
```

### 88:BF1D

Flight step with wide accumulator on branch entry.

```asm
; Source    M   X   Instruction       Interpretation
88:BF1D  16   8   SEP #$20
88:BF1F   8   8   JSL $8281B2       ; Integrate both speeds and positions, normally starting on secondary visit 127.
88:BF23   8   8   JSL $848EEA       ; Tick after motion.
88:BF27   8   8   RTS
```

### 88:BF28

Phase $0E arms the last sequence.

```asm
; Source    M   X   Instruction       Interpretation
88:BF28   8   8   LDX $03
88:BF2A   8   8   BNE $88:BF37      ; Skip setup on later visits.
88:BF2C   8   8   INC $03
88:BF2E   8   8   STZ $30           ; Clear $30 and keep the last descriptor.
88:BF30   8   8   LDA #$05
88:BF32   8   8   JSL $848F07       ; Restart sequence five.
88:BF36   8   8   RTS
```

### 88:BF37

Phase $0E termination test.

```asm
; Source    M   X   Instruction       Interpretation
88:BF37   8   8   LDA $0F
88:BF39   8   8   BPL $88:BF3F      ; Inspect bit 7 of the sequence status before advancing.
88:BF3B   8   8   LDA #$04
88:BF3D   8   8   STA $01           ; A set bit queues outer state four.
88:BF3F   8   8   JSL $848EEA       ; Always tick before returning to contact.
88:BF43   8   8   RTS
```

### 80:D546

Enemy pool dispatch separates the placed and linked actors from F793.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24
80:D550  16   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear previous high status bit.
80:D556   8   8   LDA $0A           ; Read the enemy ID.
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Double indexing selects adjacent words for $61 and $62.
```

### 80:FBAC

Enemy $61 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FBAC   8   8   JSL $88B689       ; Call the linked actor.
80:FBB0   8   8   RTS
```

### 80:FBB1

Enemy $62 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FBB1   8   8   JSL $88BF48       ; Call the stage-placed actor.
80:FBB5   8   8   RTS
```

### 88:BF48

Placed actor lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
88:BF48   8   8   LDX $01
88:BF4A   8   8   JMP ($BF4D,X)     ; Dispatch outer offset zero to setup.
```

### 88:BF53

Setup phases.

```asm
; Source    M   X   Instruction       Interpretation
88:BF53   8   8   LDX $02
88:BF55   8   8   JMP ($BF58,X)     ; Byte offset four selects the creation gate.
```

### 88:BFCC

Partner creation gate.

```asm
; Source    M   X   Instruction       Interpretation
88:BFCC   8   8   LDA $1F27
88:BFCF   8   8   BNE $88:BFCB      ; A nonzero $1F27 delays activation.
88:BFD1   8   8   LDA #$02
88:BFD3   8   8   STA $01           ; Move to active state before the request.
88:BFD5   8   8   STZ $02           ; Clear setup phase.
88:BFD7   8   8   LDA #$02
88:BFD9   8   8   TSB $00C0
88:BFDC   8   8   JSR $C310         ; Request the linked actor once on this transition.
88:BFDF   8   8   JSL $80E01E
88:BFE3   8   8   INC $1E88
88:BFE6   8   8   RTL
```

### 88:C310

Allocate an enemy slot.

```asm
; Source    M   X   Instruction       Interpretation
88:C310   8   8   JSL $828321       ; The short continuation receives a wide slot index.
```

### 88:C314

Establish both links and copy initial coordinates.

```asm
; Source    M   X   Instruction       Interpretation
88:C314   8  16   BNE $88:C330      ; On failure skip all child writes.
88:C316   8  16   INC $0000,X
88:C319   8  16   LDA #$61
88:C31B   8  16   STA $000A,X       ; Install enemy $61.
88:C31E   8  16   STX $35           ; Record the allocated base at parent +$35.
88:C320   8  16   REP #$20
88:C322  16  16   TDC
88:C323  16  16   STA $0037,X       ; Store the parent direct page at child +$37.
88:C326  16  16   LDA $05
88:C328  16  16   STA $0005,X
88:C32B  16  16   LDA $08
88:C32D  16  16   STA $0008,X       ; Complete the position copy.
88:C330  16  16   SEP #$30          ; Both success (M16) and failure (M8) normalize byte registers here.
88:C332   8   8   RTS
```

### 88:B689

Linked actor lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
88:B689   8   8   LDX $01
88:B68B   8   8   JMP ($B68E,X)     ; Outer state two selects the active path.
```

### 88:B6D9

Execute the linked action before testing incoming hits.

```asm
; Source    M   X   Instruction       Interpretation
88:B6D9   8   8   LDX $02
88:B6DB   8   8   JSR ($B71A,X)     ; Action $0C runs the coordinated firing routine.
88:B6DE   8   8   LDA #$80
88:B6E0   8   8   STA $2C
88:B6E2   8   8   JSL $82D7D0
88:B6E6   8   8   LDA $0BCF
88:B6E9   8   8   AND #$7F
88:B6EB   8   8   BEQ $88:B70B
88:B6ED   8   8   JSL $849B43       ; Test incoming player attacks separately from projectile contact.
88:B6F1   8   8   BEQ $88:B707
88:B6F3   8   8   BPL $88:B703      ; Positive results bypass the terminal action.
88:B6F5   8   8   LDA #$10
88:B6F7   8   8   STA $02           ; A negative result selects action $10.
88:B6F9   8   8   STZ $03           ; Reset its step.
88:B6FB   8   8   LDA #$13
88:B6FD   8   8   JSL $8088A2
88:B701   8   8   BRA $88:B716
```

### 88:B703

Linked actor common exit.

```asm
; Source    M   X   Instruction       Interpretation
88:B703   8   8   LDA #$02
88:B705   8   8   STA $3C
88:B707   8   8   JSL $849B03       ; Test player contact when eligible.
88:B70B   8   8   JSR $B761
88:B70E   8   8   BIT $34
88:B710   8   8   BVS $88:B716      ; Skip the extra service if bit six is set.
88:B712   8   8   JSL $8491BE
88:B716   8   8   JML $8280B4       ; Submit.
```

### 88:B72C

Action $10 arms a 40-visit wait.

```asm
; Source    M   X   Instruction       Interpretation
88:B72C   8   8   LDX $03
88:B72E   8   8   BNE $88:B743      ; Skip setup when already armed.
88:B730   8   8   INC $03
88:B732   8   8   LDA #$28
88:B734   8   8   STA $33           ; Set 40.
88:B736   8   8   LDA #$01
88:B738   8   8   STA $1F13
88:B73B   8   8   STA $1F14         ; Set the special-pass selector, suspending ordinary positive projectile slots.
88:B73E   8   8   JSL $849F85
88:B742   8   8   RTS
```

### 88:B743

End of terminal wait.

```asm
; Source    M   X   Instruction       Interpretation
88:B743   8   8   DEC $33
88:B745   8   8   BNE $88:B760      ; Wait for zero.
88:B747   8   8   STZ $1F3F
88:B74A   8   8   INC $1F42         ; Increment the global sampled by active projectiles.
88:B74D   8   8   LDA #$04
88:B74F   8   8   STA $01           ; Queue actor release.
88:B751   8   8   STZ $02
88:B753   8   8   STA $0BD8
88:B756   8   8   STZ $1F13
88:B759   8   8   STZ $1F14         ; Clear the special-pass selector.
88:B75C   8   8   JSL $849FE6
88:B760   8   8   RTS
```

### 88:BA9E

Action $0C uses a second, eight-word step table.

```asm
; Source    M   X   Instruction       Interpretation
88:BA9E   8   8   LDX $03
88:BAA0   8   8   JMP ($BAA3,X)     ; Raw step six is the firing gate.
```

### 88:BAB3

Choose an approach direction.

```asm
; Source    M   X   Instruction       Interpretation
88:BAB3   8   8   LDA #$02
88:BAB5   8   8   STA $03
88:BAB7   8   8   REP #$30
88:BAB9  16  16   LDX #$0180
88:BABC  16  16   LDA #$11C0
88:BABF  16  16   CMP $05
88:BAC1  16  16   BCS $88:BAC6      ; Use positive $0180 at or left of the target, otherwise $FE80.
88:BAC3  16  16   LDX #$FE80
88:BAC6  16  16   STX $1A           ; Commit X speed.
88:BAC8  16  16   SEP #$30
88:BACA   8   8   STZ $3A           ; Start the first retry row.
88:BACC   8   8   STZ $1F40         ; Clear the shared readiness byte.
88:BACF   8   8   RTS
```

### 88:BAD0

Approach X $11C0.

```asm
; Source    M   X   Instruction       Interpretation
88:BAD0   8   8   REP #$20
88:BAD2  16   8   LDA $05
88:BAD4  16   8   SEC
88:BAD5  16   8   SBC #$11C0
88:BAD8  16   8   BPL $88:BADE
88:BADA  16   8   EOR #$FFFF
88:BADD  16   8   INC A
88:BADE  16   8   CMP #$0002        ; Compare absolute integer distance with two.
88:BAE1  16   8   BCS $88:BAF4      ; Keep moving at distance two or more.
88:BAE3  16   8   LDA #$11C0
88:BAE6  16   8   STA $05           ; Snap to target.
88:BAE8  16   8   LDA #$FEC0
88:BAEB  16   8   STA $1C           ; Set downward speed $FEC0.
88:BAED  16   8   SEP #$20
88:BAEF   8   8   LDA #$04
88:BAF1   8   8   STA $03           ; Advance to step four.
88:BAF3   8   8   RTS
```

### 88:BAF4

Continue horizontal approach.

```asm
; Source    M   X   Instruction       Interpretation
88:BAF4  16   8   SEP #$20
88:BAF6   8   8   JSL $82823E       ; Move horizontally and tick.
88:BAFA   8   8   JSL $848EEA
88:BAFE   8   8   RTS
```

### 88:BAFF

Step four aligns Y.

```asm
; Source    M   X   Instruction       Interpretation
88:BAFF   8   8   REP #$20
88:BB01  16   8   LDA #$025F
88:BB04  16   8   CMP $08
88:BB06  16   8   BCS $88:BB16      ; Move again even on equality, until integer Y exceeds $025F.
88:BB08  16   8   STA $08           ; Snap back to $025F.
88:BB0A  16   8   SEP #$20
88:BB0C   8   8   LDA #$06
88:BB0E   8   8   STA $03           ; Select the wait step.
88:BB10   8   8   LDA #$80
88:BB12   8   8   TSB $1F40         ; Set shared bit seven.
88:BB15   8   8   RTS
```

### 88:BB16

Continue the vertical approach.

```asm
; Source    M   X   Instruction       Interpretation
88:BB16  16   8   SEP #$20
88:BB18   8   8   JSL $82825D       ; Move vertically and tick.
88:BB1C   8   8   JSL $848EEA
88:BB20   8   8   RTS
```

### 88:C23F

Placed partner contributes the other bit.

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
88:C250  16   8   BCS $88:C263      ; Continue horizontal motion if absolute distance is at least two.
88:C252  16   8   LDA #$11C0
88:C255  16   8   STA $05           ; Snap to $11C0.
88:C257  16   8   SEP #$20
88:C259   8   8   LDA #$04
88:C25B   8   8   STA $03
88:C25D   8   8   LDA #$40
88:C25F   8   8   TSB $1F40         ; Assert bit six in the shared byte.
88:C262   8   8   RTS
```

### 88:BB21

Step six waits for both partners.

```asm
; Source    M   X   Instruction       Interpretation
88:BB21   8   8   LDA $1F40
88:BB24   8   8   CMP #$C0
88:BB26   8   8   BNE $88:BB33      ; Equality with $C0 is required, including the other six bits.
88:BB28   8   8   LDA #$08
88:BB2A   8   8   STA $03           ; Commit step eight before the allocation.
88:BB2C   8   8   LDA #$78
88:BB2E   8   8   STA $33           ; Set 120.
88:BB30   8   8   JMP $BD32         ; Tail-call the primary projectile request.
```

### 88:BB33

Readiness pending.

```asm
; Source    M   X   Instruction       Interpretation
88:BB33   8   8   JSL $848EEA       ; Tick without firing.
88:BB37   8   8   RTS
```

### 88:BB38

Step eight delay, independent of projectile allocation success.

```asm
; Source    M   X   Instruction       Interpretation
88:BB38   8   8   JSL $848EEA
88:BB3C   8   8   DEC $33
88:BB3E   8   8   BNE $88:BB59      ; Continue the delay path while nonzero.
88:BB40   8   8   LDA #$0A
88:BB42   8   8   STA $03           ; Enter step $0A.
88:BB44   8   8   LDX #$5E
88:BB46   8   8   LDA $27
88:BB48   8   8   AND #$7F
88:BB4A   8   8   CMP #$10
88:BB4C   8   8   BCS $88:BB50      ; Low seven HP bits at least 16 retain 94, else use 20.
88:BB4E   8   8   LDX #$14
88:BB50   8   8   STX $33           ; Install the next delay.
88:BB52   8   8   LDA $36
88:BB54   8   8   STA $11
88:BB56   8   8   JMP $BD71
```

### 88:BB59

Waiting path.

```asm
; Source    M   X   Instruction       Interpretation
88:BB59   8   8   JMP $BD97         ; Tail-call the intermediate update.
```

### 88:BB5C

Step $0A decides whether to repeat the request.

```asm
; Source    M   X   Instruction       Interpretation
88:BB5C   8   8   JSL $848EEA
88:BB60   8   8   DEC $33
88:BB62   8   8   BNE $88:BB88      ; Wait until the second timer expires.
88:BB64   8   8   JSL $849086
88:BB68   8   8   AND #$0F          ; Limit the returned value to a four-bit index.
88:BB6A   8   8   CLC
88:BB6B   8   8   ADC $3A
88:BB6D   8   8   TAX
88:BB6E   8   8   LDA $D613,X       ; Read one of three 16-byte rows from $86:D613.
88:BB71   8   8   CMP #$06
88:BB73   8   8   STA $03           ; Store the selected step directly.
88:BB75   8   8   BNE $88:BB86      ; Values other than six exit the repeat path.
88:BB77   8   8   LDA $3A
88:BB79   8   8   CLC
88:BB7A   8   8   ADC #$10
88:BB7C   8   8   CMP #$30
88:BB7E   8   8   BCC $88:BB82
88:BB80   8   8   LDA #$20
88:BB82   8   8   STA $3A           ; Advance the row by 16, capped at $20.
88:BB84   8   8   BRA $88:BB88
```

### 88:BB86

End the retry decision.

```asm
; Source    M   X   Instruction       Interpretation
88:BB86   8   8   STZ $3A           ; Clear the row on exit. Values $0C occupy 6, 12 and 16 entries respectively, bounding this chain to three attempts.
88:BB88   8   8   RTS               ; Return without another request this visit.
```

### 88:BD28

From the primary projectile at phase-zero expiry.

```asm
; Source    M   X   Instruction       Interpretation
88:BD28   8   8   STZ $0002         ; Zero both displacement bytes.
88:BD2B   8   8   STZ $0003
88:BD2E   8   8   LDA #$01          ; Request subtype one.
88:BD30   8   8   BRA $88:BD3E
```

### 88:BD32

From the linked actor at step six.

```asm
; Source    M   X   Instruction       Interpretation
88:BD32   8   8   LDA #$1A
88:BD34   8   8   STA $0002         ; Store displacement 26.
88:BD37   8   8   LDA #$00
88:BD39   8   8   STA $0003         ; Clear its high byte.
88:BD3C   8   8   LDA #$00          ; Request subtype zero.
```

### 88:BD3E

Common projectile request.

```asm
; Source    M   X   Instruction       Interpretation
88:BD3E   8   8   STA $0000         ; Save subtype in absolute scratch.
88:BD41   8   8   JSL $828358       ; Find a free slot, returning a wide X.
```

### 88:BD45

Materialize the projectile or discard this request.

```asm
; Source    M   X   Instruction       Interpretation
88:BD45   8  16   BNE $88:BD6E      ; Allocation failure skips activation without retrying here.
88:BD47   8  16   INC $0000,X       ; Increment inactive byte to one.
88:BD4A   8  16   LDA #$2A
88:BD4C   8  16   STA $000A,X       ; Install F793 ID $2A.
88:BD4F   8  16   LDA $0000
88:BD52   8  16   STA $000B,X       ; Copy the requested subtype.
88:BD55   8  16   LDA $11
88:BD57   8  16   STA $0011,X       ; Copy a byte later replaced by setup.
88:BD5A   8  16   LDA $18
88:BD5C   8  16   STA $0018,X       ; Also copy +$18.
88:BD5F   8  16   REP #$21
88:BD61  16  16   LDA $08
88:BD63  16  16   ADC $0002         ; Add the displacement to integer Y with carry cleared.
88:BD66  16  16   STA $0008,X       ; Write child integer Y.
88:BD69  16  16   LDA $05
88:BD6B  16  16   STA $0005,X       ; Copy integer X without a fraction or back pointer.
88:BD6E  16  16   SEP #$30          ; Normalize widths after success (M16) or failure (M8).
88:BD70   8   8   RTS
```

### 82:8358

First-free projectile search.

```asm
; Source    M   X   Instruction       Interpretation
82:8358   8   8   REP #$30
82:835A  16  16   LDX #$1428        ; Start at $1428.
82:835D  16  16   LDA $0000,X       ; Test the full activity and state word.
82:8360  16  16   BEQ $82:833B      ; Zero branches to the shared success return.
82:8362  16  16   TXA
82:8363  16  16   CLC
82:8364  16  16   ADC #$0040
82:8367  16  16   TAX
82:8368  16  16   CPX #$1628        ; Compare the next slot with $1628.
82:836B  16  16   BCC $82:835D
82:836D  16  16   SEP #$20
82:836F   8  16   LDA #$01          ; Return nonzero if full.
82:8371   8  16   RTL
```

### 82:833B

Allocation success.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set Z and byte accumulator width while keeping X wide.
82:833D   8  16   RTL
```

### 82:83A3

Release a projectile.

```asm
; Source    M   X   Instruction       Interpretation
82:83A3   8   8   REP #$20
82:83A5  16   8   STZ $00           ; Clear activity and outer state together.
82:83A7  16   8   STZ $02           ; Clear phase and latch.
82:83A9  16   8   STZ $0E           ; Reset status bytes.
82:83AB  16   8   STZ $2C           ; Clear the word at +$2C. Descriptor and position fractions are untouched here.
82:83AD  16   8   SEP #$20
82:83AF   8   8   RTL
```

### 82:81B2

Update the two velocity words before moving.

```asm
; Source    M   X   Instruction       Interpretation
82:81B2   8   8   PHP
82:81B3   8   8   REP #$20
82:81B5  16   8   CLC
82:81B6  16   8   LDA $1E
82:81B8  16   8   AND #$00FF        ; Isolate the low quotient byte.
82:81BB  16   8   ADC $1C
82:81BD  16   8   STA $1C           ; Add it to upward velocity.
82:81BF  16   8   SEC
82:81C0  16   8   LDA $1F
82:81C2  16   8   AND #$00FF        ; Isolate the high byte at +$1F.
82:81C5  16   8   SBC $1A           ; Compute high byte minus old X velocity.
82:81C7  16   8   EOR #$FFFF
82:81CA  16   8   INC A
82:81CB  16   8   STA $1A           ; Negate that result to obtain old velocity minus high byte.
82:81CD  16   8   BRA $82:820B      ; Enter the common position update.
```

### 82:820B

Apply 8.8 velocities to three-byte positions.

```asm
; Source    M   X   Instruction       Interpretation
82:820B  16   8   REP #$21
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A           ; Add horizontal velocity starting at the fraction.
82:8211  16   8   STA $04
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B
82:8219   8   8   BPL $82:821C
82:821B   8   8   DEC A
82:821C   8   8   ADC $06           ; Propagate carry and sign to high X.
82:821E   8   8   STA $06
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract upward velocity starting at the Y fraction.
82:8227  16   8   STA $07
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000         ; Propagate borrow and sign to high Y.
82:823A   8   8   STA $09
82:823C   8   8   PLP               ; Restore the caller flags and widths.
```

### 82:823D

Return to the flight routine.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; The caller entered with byte registers.
```

### 84:9B03

Projectile contact with player or vehicle.

```asm
; Source    M   X   Instruction       Interpretation
84:9B03   8   8   REP #$10
84:9B05   8  16   LDA $27
84:9B07   8  16   BEQ $84:9B79      ; Require nonzero +$27.
84:9B09   8  16   LDA $0E
84:9B0B   8  16   BEQ $84:9B3E      ; Require nonzero previous submission bits.
84:9B0D   8  16   LDA $1F0C
84:9B10   8  16   BNE $84:9B3E      ; Global $1F0C must be clear.
84:9B12   8  16   LDA $0C32
84:9B15   8  16   BNE $84:9B28      ; Route nonzero player mode to the alternate target check.
84:9B17   8  16   LDA $0C30
84:9B1A   8  16   BNE $84:9B28
84:9B1C   8  16   LDX #$0BA8        ; Select player base $0BA8.
84:9B1F   8  16   JSL $849C0E       ; Check overlap using descriptors.
84:9B23   8  16   BCC $84:9B3E      ; Carry clear misses.
84:9B25   8  16   JMP $9D07         ; Continue into player damage processing.
```

### 84:9B28

Alternate contact target.

```asm
; Source    M   X   Instruction       Interpretation
84:9B28   8  16   LDA $0E18
84:9B2B   8  16   BEQ $84:9B3E      ; Require the alternate slot to be active.
84:9B2D   8  16   LDA $0E48
84:9B30   8  16   BNE $84:9B3E      ; Reject nonzero $0E48.
84:9B32   8  16   LDX #$0E18
84:9B35   8  16   JSL $849C0E       ; Test against $0E18.
84:9B39   8  16   BCC $84:9B3E
84:9B3B   8  16   JMP $9D7E         ; A hit takes a separate response.
```

### 84:9B3E

Contact rejected.

```asm
; Source    M   X   Instruction       Interpretation
84:9B3E   8  16   SEP #$10          ; Restore narrow indexes and return zero.
84:9B40   8   8   LDA #$00
84:9B42   8   8   RTL
```

### 84:9B79

Disabled source.

```asm
; Source    M   X   Instruction       Interpretation
84:9B79   8  16   SEP #$30          ; Restore narrow registers before returning zero.
84:9B7B   8   8   LDA #$00
84:9B7D   8   8   RTL
```

### 84:9C0E

Reject missing source descriptor.

```asm
; Source    M   X   Instruction       Interpretation
84:9C0E   8  16   PHY
84:9C0F   8  16   LDY $20
84:9C11   8  16   BNE $84:9C16      ; Nonzero pointer continues.
84:9C13   8  16   PLY
84:9C14   8  16   CLC               ; Report a miss for zero.
84:9C15   8  16   RTL
```

### 84:9C16

Reject missing target descriptor.

```asm
; Source    M   X   Instruction       Interpretation
84:9C16   8  16   LDY $0020,X
84:9C19   8  16   BNE $84:9C1E      ; Both pointers must be present.
84:9C1B   8  16   PLY
84:9C1C   8  16   CLC               ; Clear carry on rejection.
84:9C1D   8  16   RTL
```

### 84:9C1E

Prepare overlap comparison.

```asm
; Source    M   X   Instruction       Interpretation
84:9C1E   8  16   REP #$20
84:9C20  16  16   PHX
84:9C21  16  16   LDA $0005,X
84:9C24  16  16   STA $0004
84:9C27  16  16   LDA $0008,X
84:9C2A  16  16   STA $0006
84:9C2D  16  16   LDA $05
84:9C2F  16  16   STA $000C         ; Capture integer projectile X.
84:9C32  16  16   LDA $08
84:9C34  16  16   STA $000E         ; Capture integer projectile Y.
84:9C37  16  16   SEP #$20
84:9C39   8  16   LDA $0011,X
84:9C3C   8  16   STA $0008
84:9C3F   8  16   LDA $11
84:9C41   8  16   STA $0009
84:9C44   8  16   LDY $0020,X
84:9C47   8  16   LDX $20           ; Load the projectile descriptor address.
84:9C49   8  16   PHD
84:9C4A   8  16   PEA $0000
84:9C4D   8  16   PLD
84:9C4E   8  16   LDA $0002,X
84:9C51   8  16   CLC
84:9C52   8  16   ADC $0002,Y       ; Add the two horizontal extents.
84:9C55   8  16   STA $00
84:9C57   8  16   STZ $01
84:9C59   8  16   LDA $0003,X
84:9C5C   8  16   CLC
84:9C5D   8  16   ADC $0003,Y       ; Add the two vertical extents.
84:9C60   8  16   STA $02
84:9C62   8  16   STZ $03
```

### 84:9D37

Ordinary positive player damage calculation.

```asm
; Source    M   X   Instruction       Interpretation
84:9D37   8  16   LDA $26
84:9D39   8  16   STA $0000         ; Copy the projectile damage byte.
84:9D3C   8  16   LDA $1F99
84:9D3F   8  16   BIT #$04          ; Test bit two of $1F99.
84:9D41   8  16   BEQ $84:9D4B
84:9D43   8  16   LSR $0000         ; Halve damage if set.
84:9D46   8  16   BCC $84:9D4B
84:9D48   8  16   INC $0000         ; Round odd values upward.
84:9D4B   8  16   LDA $0BCF
84:9D4E   8  16   AND #$7F
84:9D50   8  16   SEC
84:9D51   8  16   SBC $0000         ; Subtract eight or four from low-seven-bit player health.
84:9D54   8  16   STA $0BCF
```

### 82:80B4

Post-contact camera test.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020
82:80C0  16   8   CMP #$0140
82:80C3  16   8   BCS $82:80D4      ; Reject wrapped horizontal offsets outside [-32,288).
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010
82:80CF  16   8   CMP #$0100
82:80D2  16   8   BCC $82:80D9      ; Accept vertical offsets in [-16,240).
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; Rejection clears +$0E without freeing the slot.
82:80D8   8   8   RTL
```

### 82:80D9

Accepted submission.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Set $81, leaving one for the next ordinary contact pass after bit seven clears.
82:80DF   8   8   SEP #$30
82:80E1   8   8   LDX $12           ; Load the submission selector.
82:80E3   8   8   BPL $82:80E7
82:80E5   8   8   LDX #$0A
82:80E7   8   8   JMP ($80EA,X)     ; Dispatch by byte offset.
```

### 80:D25A

Intervening pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D25A   8   8   LDX $1F16
80:D25D   8   8   BEQ $80:D264      ; Branch on its mode, separately from projectile and enemy modes.
80:D25F   8   8   JSR $D316
80:D262   8   8   BRA $80:D267
```

### 80:D264

Ordinary intervening pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D264   8   8   JSR $D2F4         ; Complete the update before the enemy mode test.
```

### 80:D267

Enemy mode selection.

```asm
; Source    M   X   Instruction       Interpretation
80:D267   8   8   LDX $1F15
80:D26A   8   8   BEQ $80:D271      ; Use the ordinary enemy pass if $1F15 is zero.
80:D26C   8   8   JSR $D51D         ; Otherwise use its special pass.
80:D26F   8   8   BRA $80:D274
```

### 80:D500

Ordinary enemy slots.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68
80:D505  16   8   TCD               ; Set direct page from the running base.
80:D506  16   8   SEP #$30
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F
80:D50C   8   8   JSR $D546         ; Invoke enemy dispatch for a nonzero activity byte.
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505      ; Continue by $40 until $1228.
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 82:8321

Enemy allocation uses a different pool.

```asm
; Source    M   X   Instruction       Interpretation
82:8321   8   8   REP #$30
82:8323  16  16   LDX #$0E68        ; Begin at $0E68.
82:8326  16  16   LDA $0000,X
82:8329  16  16   BEQ $82:833B      ; A zero activity word shares the projectile success return.
82:832B  16  16   TXA
82:832C  16  16   CLC
82:832D  16  16   ADC #$0040
82:8330  16  16   TAX
82:8331  16  16   CPX #$1228
82:8334  16  16   BCC $82:8326      ; Stop before $1228.
82:8336  16  16   SEP #$20
82:8338   8  16   LDA #$01          ; Return one on exhaustion.
82:833A   8  16   RTL
```

### 88:BF5E

Placed actor initialization overwrites placement coordinates.

```asm
; Source    M   X   Instruction       Interpretation
88:BF5E   8   8   LDA #$02
88:BF60   8   8   STA $02           ; Select phase two.
88:BF62   8   8   STZ $28
88:BF64   8   8   LDA #$01
88:BF66   8   8   STA $0E
88:BF68   8   8   STA $2F
88:BF6A   8   8   REP #$20
88:BF6C  16   8   LDA #$11C0
88:BF6F  16   8   STA $05           ; Set X to $11C0.
88:BF71  16   8   LDA #$01E8
88:BF74  16   8   STA $08           ; Set Y to $01E8.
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
88:BF94  16   8   STA $1E5E         ; Store $1100 as a camera bound, also the eventual projectile stop coordinate.
88:BF97  16   8   STA $1E60
88:BF9A  16   8   LDA #$0200
88:BF9D  16   8   STA $1E68
88:BFA0  16   8   STA $1E6E
88:BFA3  16   8   SEP #$20
88:BFA5   8   8   STZ $34
88:BFA7   8   8   LDA #$02
88:BFA9   8   8   TRB $00C0
88:BFAC   8   8   JSL $849FE6
88:BFB0   8   8   JML $80E02E
```

### 88:BFB4

Intermediate setup gate.

```asm
; Source    M   X   Instruction       Interpretation
88:BFB4   8   8   LDA $1F27
88:BFB7   8   8   BNE $88:BFCB      ; Delay on nonzero $1F27.
88:BFB9   8   8   LDA #$04
88:BFBB   8   8   STA $02           ; Select setup phase four.
88:BFBD   8   8   LDA #$D2
88:BFBF   8   8   STA $1E8D
88:BFC2   8   8   LDA #$03
88:BFC4   8   8   STA $1E8E
88:BFC7   8   8   JSL $80E02E
88:BFCB   8   8   RTL               ; Return while waiting.
```

### 88:B694

Linked actor initialization.

```asm
; Source    M   X   Instruction       Interpretation
88:B694   8   8   JSL $82827D       ; Run the shared setup service.
88:B698   8   8   LDA #$02
88:B69A   8   8   STA $12
88:B69C   8   8   LDA #$06
88:B69E   8   8   STA $28
88:B6A0   8   8   STZ $35
88:B6A2   8   8   STZ $3C
88:B6A4   8   8   STZ $34
88:B6A6   8   8   STZ $39
88:B6A8   8   8   STZ $3B
88:B6AA   8   8   LDA #$20
88:B6AC   8   8   STA $27           ; Initialize the actor health byte to 32.
88:B6AE   8   8   STA $2F
88:B6B0   8   8   LDA #$04
88:B6B2   8   8   STA $26           ; Store its own contact damage four.
88:B6B4   8   8   LDA #$9D
88:B6B6   8   8   STA $20
88:B6B8   8   8   LDA #$D5
88:B6BA   8   8   STA $21
88:B6BC   8   8   LDA $7F8398
88:B6C0   8   8   ORA #$30
88:B6C2   8   8   STA $11
88:B6C4   8   8   STA $36
88:B6C6   8   8   RTL
```

### 88:B6C7

Entry to the linked active routine.

```asm
; Source    M   X   Instruction       Interpretation
88:B6C7   8   8   LDA $0BCF
88:B6CA   8   8   CMP #$80
88:B6CC   8   8   BNE $88:B6D9      ; Normally continue directly to action selection.
88:B6CE   8   8   REP #$10          ; Widen indexes for the exceptional service.
88:B6D0   8  16   LDY #$019C
88:B6D3   8  16   JSL $828011
88:B6D7   8  16   SEP #$10          ; Restore byte indexes.
```

### 88:C263

Partner motion path.

```asm
; Source    M   X   Instruction       Interpretation
88:C263  16   8   SEP #$20
88:C265   8   8   JSL $82823E       ; Keep moving while too far from the alignment point.
88:C269   8   8   RTS
```

### 88:BB89

Step $0C ends the firing loop.

```asm
; Source    M   X   Instruction       Interpretation
88:BB89   8   8   LDA #$0E
88:BB8B   8   8   STA $03           ; Enter step $0E.
88:BB8D   8   8   LDA #$00
88:BB8F   8   8   STA $1C
88:BB91   8   8   LDA #$02
88:BB93   8   8   STA $1D           ; Complete upward speed $0200.
88:BB95   8   8   STZ $1F41         ; Clear the shared return signal.
88:BB98   8   8   RTS
```

### 88:BB99

Step $0E waits to reach the upper position.

```asm
; Source    M   X   Instruction       Interpretation
88:BB99   8   8   REP #$20
88:BB9B  16   8   LDA #$0230
88:BB9E  16   8   CMP $08
88:BBA0  16   8   BCC $88:BBB0      ; Y above $0230 numerically takes another upward step.
88:BBA2  16   8   STA $08           ; Clamp to $0230.
88:BBA4  16   8   SEP #$20
88:BBA6   8   8   LDA #$08
88:BBA8   8   8   STA $02           ; Switch out of this action to eight.
88:BBAA   8   8   STZ $03
88:BBAC   8   8   STA $1F41         ; Signal the partner.
88:BBAF   8   8   RTS
```

### 88:BBB0

Return motion.

```asm
; Source    M   X   Instruction       Interpretation
88:BBB0  16   8   SEP #$20
88:BBB2   8   8   JSL $82825D       ; Apply Y movement and tick.
88:BBB6   8   8   JSL $848EEA
88:BBBA   8   8   RTS
```

### 82:827D

Shared linked actor activation.

```asm
; Source    M   X   Instruction       Interpretation
82:827D   8   8   LDA #$02
82:827F   8   8   STA $01           ; Select outer state two, used by the active dispatcher.
```

### 88:B8BB

Linked action six starts a selection delay.

```asm
; Source    M   X   Instruction       Interpretation
88:B8BB   8   8   LDX $03
88:B8BD   8   8   BNE $88:B8C6      ; Armed visits bypass timer setup.
88:B8BF   8   8   INC $03
88:B8C1   8   8   LDA #$1E
88:B8C3   8   8   STA $33           ; Install 30.
88:B8C5   8   8   RTS
```

### 88:B8C6

Select a linked action after that delay.

```asm
; Source    M   X   Instruction       Interpretation
88:B8C6   8   8   DEC $33
88:B8C8   8   8   BNE $88:B8F0      ; Wait for zero.
88:B8CA   8   8   JSL $849086
88:B8CE   8   8   AND #$0F          ; Use a four-bit column.
88:B8D0   8   8   CLC
88:B8D1   8   8   ADC $39
88:B8D3   8   8   TAX
88:B8D4   8   8   LDA $D5B3,X       ; Rows from $86:D5B3 have 0, 4, 6, 8, 10 and 16 firing entries out of 16.
88:B8D7   8   8   CMP #$0C
88:B8D9   8   8   STA $02           ; Store the raw action offset.
88:B8DB   8   8   STZ $03           ; Reset step without changing Z.
88:B8DD   8   8   BEQ $88:B8EE      ; Selecting $0C resets the selection row.
88:B8DF   8   8   LDA $39
88:B8E1   8   8   CLC
88:B8E2   8   8   ADC #$10
88:B8E4   8   8   CMP #$60
88:B8E6   8   8   BCC $88:B8EA
88:B8E8   8   8   LDA #$50
88:B8EA   8   8   STA $39           ; Otherwise advance it by 16, capped at $50.
88:B8EC   8   8   BRA $88:B8F0
```

### 88:B8EE

Complete the action choice.

```asm
; Source    M   X   Instruction       Interpretation
88:B8EE   8   8   STZ $39           ; Reset the row for the firing action.
88:B8F0   8   8   JSL $848EEA       ; Tick before returning.
88:B8F4   8   8   RTS
```

### 88:BFE7

Placed actor linked-slot check.

```asm
; Source    M   X   Instruction       Interpretation
88:BFE7   8   8   JSR $C3A6
88:BFEA   8   8   BNE $88:BFF3      ; Continue unless the linked action equals $10.
88:BFEC   8   8   LDA #$04
88:BFEE   8   8   STA $01           ; Queue release when it equals $10.
88:BFF0   8   8   STZ $02
88:BFF2   8   8   RTL
```

### 88:BFF3

Placed actor action dispatch.

```asm
; Source    M   X   Instruction       Interpretation
88:BFF3   8   8   STZ $2C
88:BFF5   8   8   LDX $02
88:BFF7   8   8   JSR ($C01F,X)     ; Raw offset $0C selects the parallel alignment routine.
```

### 88:C218

Placed actor firing steps.

```asm
; Source    M   X   Instruction       Interpretation
88:C218   8   8   LDX $03
88:C21A   8   8   JMP ($C21D,X)     ; Five words include the movement and ready paths.
```

### 88:C227

Placed actor starts moving toward X $11C0.

```asm
; Source    M   X   Instruction       Interpretation
88:C227   8   8   LDA #$02
88:C229   8   8   STA $03           ; Select step two.
88:C22B   8   8   REP #$30
88:C22D  16  16   LDX #$0180
88:C230  16  16   LDA #$11C0
88:C233  16  16   CMP $05
88:C235  16  16   BCS $88:C23A
88:C237  16  16   LDX #$FE80
88:C23A  16  16   STX $1A           ; Set horizontal speed toward the target.
88:C23C  16  16   SEP #$30
88:C23E   8   8   RTS
```

### 80:D274

Common continuation after either enemy pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D274   8   8   LDA #$80
80:D276   8   8   STA $1F1C         ; Write $80 once the scan has returned.
```

### 88:C3A6

Read linked action with the saved slot base.

```asm
; Source    M   X   Instruction       Interpretation
88:C3A6   8   8   REP #$10
88:C3A8   8  16   LDX $35           ; Use the forward link without an activity test here.
88:C3AA   8  16   LDA $0002,X
88:C3AD   8  16   CMP #$10          ; Compare the linked action to $10.
88:C3AF   8  16   SEP #$10          ; Restore byte indexes and preserve the comparison result.
88:C3B1   8   8   RTS
```

## Sources

- `docs/bosses/X1.md`
- `EnemyExtractor/RomImage.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/DRex/DRex.cs`
- `EnemyExtractor/Data/catalog.json`

## Open questions

- Static review of the local image. Counts describe controller visits assuming fresh states and no interruption. Ordering within one scan depends on the slot allocated. Freeze conditions and scene changes can alter elapsed frames.
- The local initializer and free routine leave the descriptor and coordinate fractions intact. A live trace would be needed to establish their incoming values for a reused slot and the earliest actual contact.
- The actor attribution follows the placed $62, linked $61 and explicit $2A writer. Other producers, all boss transitions, sequence lengths, ride armor damage and downstream submission internals are outside this trace.

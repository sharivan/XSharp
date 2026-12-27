# X1 — Bee Blader burst rounds and turning missiles

In the reviewed X1 revision, $80:F793 projectile ID $0D runs $82:8E72. Its producer is family 3 ID $22 at the two Intro placements, indices 40 and 48 with parameters zero and one. These identify the ships. Their two projectile forms instead come from writes of $00 and $0D to child +$0B. An uninterrupted burst requests 61 rounds. The other attack requests missiles on updates 1 and 60. Each successful shot initializes without moving. A missile accelerates over twelve movement passes, chooses its path once, then either travels horizontally or changes direction on six evenly spaced updates. The acceleration path calls the weapon scanner twice per pass. Only the subsequent contact result or masked owner HP directly selects the blast in the common tail. All counts describe controller calls, conditional on continued dispatch. The controlled opening placements retain the original shot order through terrain resolution and impact retirement. See test_x1_terrain_rounds and the receipts in native_x1_terrain_boxes. Projectile entry $82:8E72 is at file offset $010E72.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Bee Blader direct page | +$01 | 1 | Body mode offset. Six chooses an attack on expiry, eight emits rounds, ten emits missiles and twelve has a separate actor deployment path. | `82:B899`, `82:B9B3`, `82:BA0A`, `82:BA3C` |
| Bee Blader direct page | +$02 | 1 | Attack initialization latch. The chooser clears it. The first producer pass increments it. | `82:B9B5`, `82:B9C9`, `82:BA1A` |
| Bee Blader direct page | +$34 | 1 | Predecremented timer. The uninterrupted 241-pass burst requests updates 1, 5 and every fourth update through 241. The 60-pass missile attack requests updates 1 and 60. | `82:B9A5`, `82:B9C7`, `82:B9CB`, `82:B9CF`, `82:BA1E`, `82:BA29` |
| Projectile direct page | +$00 | 1 | Active marker. The allocator tests it together with mode. Each producer increments the first free slot. | `82:835D`, `82:B9DF`, `82:BBFC`, `80:D4AB`, `82:83A5` |
| Projectile direct page | +$01 | 1 | Unscaled mode offset. Zero initializes, two is round flight, four is impact, six accelerates, eight flies straight and ten or twelve turn. | `82:8E72`, `82:827F`, `82:8ECA`, `82:8F0C`, `82:8F34`, `82:8F4D` |
| Projectile direct page | +$04 | 3 | X fraction and 16-bit integer. The muzzle writes only the integer. Motion adds signed horizontal speed to the full coordinate. | `82:B9F2`, `82:BC0F`, `82:820D`, `82:8211`, `82:821E` |
| Projectile direct page | +$07 | 3 | Y fraction and 16-bit integer. The muzzle preserves the fraction. Positive upward speed reduces Y. | `82:B9FB`, `82:BC18`, `82:8223`, `82:8225`, `82:823A` |
| Projectile direct page | +$0A | 1 | Pool selector $0D. Temporarily set to $22 only while the shared initializer reads ship defaults. | `82:B9E4`, `82:BC01`, `80:D4F9`, `82:8E87`, `82:8E93` |
| Projectile direct page | +$0B | 1 | Zero selects a burst round. The missile producer stores $0D and the handler accepts any nonzero value. | `82:B9E7`, `82:BC04`, `82:8E99`, `82:8E9B` |
| Projectile direct page | +$0C | 2 | Missile owner pointer. The child uses indirect indexed byte access at offset $27 and ignores the owner HP high bit. No owner generation or ID test is present. | `82:BC1C`, `82:8FE6`, `82:8FE8`, `82:8FEA` |
| Projectile direct page | +$0E | 1 | Current acceptance writes $81. Ordinary dispatch strips bit seven, retaining the previous acceptance bit for contact. A full queue still leaves the status set. | `80:D4F7`, `84:9B51`, `84:9B09`, `82:80D6`, `82:80DD`, `82:8FF2` |
| Projectile direct page | +$0F | 1 | Impact exit bit seven, tested after advancing the control. | `82:8F1A`, `82:8F1C`, `82:83A9` |
| Projectile direct page | +$12 | 1 | Submission queue offset two for both variants. | `82:8E8F`, `82:80E1` |
| Projectile direct page | +$1A | 2 | Signed 8.8 horizontal velocity. The accelerated missile starts at -512 and loses 32 per pass through -896, for -8640 subpixels over twelve updates. | `82:8EB2`, `82:8EDC`, `82:8191`, `82:820F`, `82:8F78`, `82:8FB9` |
| Projectile direct page | +$1C | 2 | Signed 8.8 upward velocity. The round uses -2888 subpixels. Turns end at -914 or +914 after the sixth change. | `82:8EBA`, `82:8183`, `82:8225`, `82:8F7E`, `82:8FBF` |
| Projectile direct page | +$1E | 1 | Unsigned vertical speed decrement, zero in the initial missile path. | `82:82A7`, `82:8178`, `82:817A` |
| Projectile direct page | +$1F | 1 | Unsigned horizontal speed decrement of 32, applied only during mode six. | `82:8EE2`, `82:8186`, `82:8188` |
| Projectile direct page | +$20 | 2 | Under DB=$86 the round descriptor $C141 begins with signed offsets (4,-4) and half extents (5,5). The missile descriptor $C14B begins with (0,0) and (7,3). | `82:8EAA`, `82:8ED7`, `84:91C2` |
| Projectile direct page | +$22 | 4 | Previous integer X and Y words copied by ordinary scheduling. | `80:D4ED`, `80:D4F1` |
| Projectile direct page | +$26 | 1 | Contact damage one for a round and two for a missile. The impact handler omits the contact call. | `82:8E9F`, `82:8ECE` |
| Projectile direct page | +$27 | 1 | HP starts at one. Weapon processing clears bit seven before scanning. The player contact gate reads the full byte. | `82:8E97`, `84:9B49`, `84:9B05`, `84:9E94`, `84:9EA2` |
| Projectile direct page | +$28 | 1 | Common receiver index three becomes zero for missiles. | `82:8283`, `82:8ED0` |
| Projectile direct page | +$2B | 1 | Terrain result byte. Any nonzero value advances a round to impact after the player test. | `84:91CE`, `84:91D3`, `82:8F06`, `82:8F08` |
| Projectile direct page | +$2F | 1 | Terrain flag set to $FF in round setup. The managed round resolver also passes 255. | `82:8EA3` |
| Projectile direct page | +$30 | 1 | Nonzero blocks weapon scans. Cleared during initialization. | `82:829F`, `84:9B4D` |
| Projectile direct page | +$37 | 1 | Initial direction 24. On turns, one step every six moves selects a four-byte signed vector pair. Directions end at 18 or 30. | `82:8EE6`, `82:8F6B`, `82:8F71`, `82:8FAE`, `82:8FB2` |
| Projectile direct page | +$38 | 1 | Six changes available. Reaching zero leaves the missile in its turn handler with a constant vector. | `82:8EEA`, `82:8F5D`, `82:8F65`, `82:8F9B`, `82:8FA3` |
| Projectile direct page | +$39 | 1 | Movement countdown. Aim after update 12. For a turn, change velocity before moving on updates 18, 24, 30, 36, 42 and 48. | `82:8EEE`, `82:8F2A`, `82:8F30`, `82:8F61`, `82:8F69`, `82:8F9F`, `82:8FA7` |
| Projectile direct page | +$3A | 1 | Retained parity byte. Decrement after accepted submission and try an effect on an even result. An initial zero wraps to $FF and skips the first request. | `82:8FF6`, `82:8FF8`, `82:8FFA`, `82:8FFC` |
| Low memory | $00E9 | 1 | Queue count with a capacity of 32 word addresses at $09A0. | `82:8120`, `82:8125`, `82:812C`, `82:8131` |
| Bank $86 | $EE37 | 128 | 32 pairs of signed 16-bit X and upward components. Direction 20 supplies the round vector scaled by eight. Turn updates multiply each component by two. | `82:8EAC`, `82:8EB4`, `82:8F74`, `82:8F7A`, `82:8FB5`, `82:8FBB` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F7AD` | `35 F8` | `80` | `80:F835` | `80:D4FD` | Bank $80 projectile table $F793 plus twice ID $0D. |
| `80:F937` | `71 FA` | `80` | `80:FA71` | `80:D55A` | Bank $80 regular actor table $F8F3 plus twice ID $22. |
| `82:B8D2` | `A5 B9` | `82` | `82:B9A5` | `82:B89B` | Body phase six. Hover decision. |
| `82:B8D4` | `C1 B9` | `82` | `82:B9C1` | `82:B89B` | Body phase eight. Burst producer. |
| `82:B8D6` | `16 BA` | `82` | `82:BA16` | `82:B89B` | Body phase ten. Missile producer. |
| `82:80EC` | `20 81` | `82` | `82:8120` | `82:80E7` | Queue offset two selects the second bank $82 word. |
| `82:8E77` | `85 8E` | `82` | `82:8E85` | `82:8E74` | Offset $00. Initialize. |
| `82:8E79` | `FA 8E` | `82` | `82:8EFA` | `82:8E74` | Offset $02. Round flight. |
| `82:8E7B` | `16 8F` | `82` | `82:8F16` | `82:8E74` | Offset $04. Impact. |
| `82:8E7D` | `26 8F` | `82` | `82:8F26` | `82:8E74` | Offset $06. Accelerate and aim. |
| `82:8E7F` | `56 8F` | `82` | `82:8F56` | `82:8E74` | Offset $08. Straight flight. |
| `82:8E81` | `5D 8F` | `82` | `82:8F5D` | `82:8E74` | Offset $0A. Decrease direction. |
| `82:8E83` | `9B 8F` | `82` | `82:8F9B` | `82:8E74` | Offset $0C. Increase direction. |
| `80:D4B0` | `E9 D4` | `80` | `80:D4E9` | `80:D4AF` | Snapshot and route. |
| `80:D4CF` | `F3 D4` | `80` | `80:D4F3` | `80:D4CE` | Alternate dispatch. |
| `80:F836` | `72 8E 82` | encoded | `82:8E72` | `80:F835` | Projectile bridge. |
| `80:FA72` | `8F B8 82` | encoded | `82:B88F` | `80:FA71` | Ship bridge. |
| `82:B9AA` | `86 90 84` | encoded | `84:9086` | `82:B9A9` | Attack draw. |
| `82:B9DA` | `58 83 82` | encoded | `82:8358` | `82:B9D9` | Round allocation. |
| `82:BA21` | `F6 BB` | `82` | `82:BBF6` | `82:BA20` | First missile. |
| `82:BA2E` | `F6 BB` | `82` | `82:BBF6` | `82:BA2D` | Second missile. |
| `82:BBF7` | `58 83 82` | encoded | `82:8358` | `82:BBF6` | Missile allocation. |
| `82:8E8A` | `7D 82 82` | encoded | `82:827D` | `82:8E89` | Common defaults. |
| `82:8EC5` | `B4 80 82` | encoded | `82:80B4` | `82:8EC4` | Round submission. |
| `82:8EF7` | `B4 80 82` | encoded | `82:80B4` | `82:8EF6` | Missile submission. |
| `82:8EFB` | `0A 82 82` | encoded | `82:820A` | `82:8EFA` | Round motion. |
| `82:8EFF` | `03 9B 84` | encoded | `84:9B03` | `82:8EFE` | Round player check. |
| `82:8F03` | `BE 91 84` | encoded | `84:91BE` | `82:8F02` | Terrain check. |
| `82:8F13` | `B4 80 82` | encoded | `82:80B4` | `82:8F12` | Submit after terrain. |
| `82:8F17` | `EA 8E 84` | encoded | `84:8EEA` | `82:8F16` | Advance impact. |
| `82:8F1F` | `A3 83 82` | encoded | `82:83A3` | `82:8F1E` | Release impact. |
| `82:8F23` | `B4 80 82` | encoded | `82:80B4` | `82:8F22` | Continue impact. |
| `82:8F27` | `74 81 82` | encoded | `82:8174` | `82:8F26` | Accelerate and move. |
| `82:8F37` | `7C A0 84` | encoded | `84:A07C` | `82:8F36` | Aim once. |
| `82:8F50` | `43 9B 84` | encoded | `84:9B43` | `82:8F4F` | First weapon scan. |
| `82:8F54` | `DC 8F` | `82` | `82:8FDC` | `82:8F53` | Enter the second scan. |
| `82:8F57` | `3E 82 82` | encoded | `82:823E` | `82:8F56` | Move X only. |
| `82:8F5B` | `DC 8F` | `82` | `82:8FDC` | `82:8F5A` | Straight path tail. |
| `82:8F95` | `0A 82 82` | encoded | `82:820A` | `82:8F94` | Decreasing vector motion. |
| `82:8F99` | `DC 8F` | `82` | `82:8FDC` | `82:8F98` | Common tail. |
| `82:8FD6` | `0A 82 82` | encoded | `82:820A` | `82:8FD5` | Increasing vector motion. |
| `82:8FDA` | `DC 8F` | `82` | `82:8FDC` | `82:8FD9` | Common tail. |
| `82:8FDD` | `43 9B 84` | encoded | `84:9B43` | `82:8FDC` | Common weapon scan. |
| `82:8FE1` | `03 9B 84` | encoded | `84:9B03` | `82:8FE0` | Missile player check. |
| `82:8FEF` | `B4 80 82` | encoded | `82:80B4` | `82:8FEE` | Camera window. |
| `82:8FFF` | `D3 82 82` | encoded | `82:82D3` | `82:8FFE` | Small effect allocation. |
| `82:9021` | `AB A4 84` | encoded | `84:A4AB` | `82:9020` | Blast request. |
| `82:9025` | `A3 83 82` | encoded | `82:83A3` | `82:9024` | Immediate release. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D4A3

Ordinary scan of the eight enemy projectile slots.

```asm
; Source    M   X   Instruction       Interpretation
80:D4A3   8   8   REP #$20
80:D4A5  16   8   LDA #$1428        ; First direct page $1428.
80:D4A8  16   8   TCD
80:D4A9  16   8   SEP #$30          ; Force A8 and X8 before checking activity.
80:D4AB   8   8   LDA $00
80:D4AD   8   8   BEQ $80:D4B2
80:D4AF   8   8   JSR $D4E9         ; Active records dispatch through the coordinate snapshot routine.
80:D4B2   8   8   REP #$21          ; Clear carry and widen A.
80:D4B4  16   8   TDC
80:D4B5  16   8   ADC #$0040        ; Step by $40 bytes.
80:D4B8  16   8   CMP #$1628        ; Stop before $1628.
80:D4BB  16   8   BCC $80:D4A8
80:D4BD  16   8   SEP #$30
80:D4BF   8   8   RTS
```

### 80:D4C0

Alternate scan also includes the earlier weapon records.

```asm
; Source    M   X   Instruction       Interpretation
80:D4C0   8   8   REP #$20
80:D4C2  16   8   LDA #$1228        ; This pass starts at $1228.
80:D4C5  16   8   TCD
80:D4C6  16   8   SEP #$30
80:D4C8   8   8   LDA $00
80:D4CA   8   8   BEQ $80:D4DB      ; Skip a free record.
80:D4CC   8   8   BPL $80:D4D3      ; Positive activity goes to the resubmission check.
80:D4CE   8   8   JSR $D4F3         ; Negative activity skips the snapshots and dispatches the controller.
80:D4D1   8   8   BRA $80:D4DB
```

### 80:D4D3

Positive records in the alternate pass can resubmit without advancing.

```asm
; Source    M   X   Instruction       Interpretation
80:D4D3   8   8   LDA $0E
80:D4D5   8   8   BPL $80:D4DB      ; Test bit seven of the previous status.
80:D4D7   8   8   JSL $8280B4       ; Resubmit only when set.
80:D4DB   8   8   REP #$21
80:D4DD  16   8   TDC
80:D4DE  16   8   ADC #$0040
80:D4E1  16   8   CMP #$1628        ; Both scan paths end before $1628.
80:D4E4  16   8   BCC $80:D4C5
80:D4E6  16   8   SEP #$30
80:D4E8   8   8   RTS
```

### 80:D4E9

Snapshot integer position and route by doubled projectile ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D4E9   8   8   REP #$20
80:D4EB  16   8   LDA $05
80:D4ED  16   8   STA $22           ; Save previous integer X.
80:D4EF  16   8   LDA $08
80:D4F1  16   8   STA $24           ; Save previous integer Y.
80:D4F3  16   8   SEP #$20          ; Both controller paths use byte A and X.
80:D4F5   8   8   LDA #$80
80:D4F7   8   8   TRB $0E           ; Clear bit seven but preserve bit zero for the contact gates.
80:D4F9   8   8   LDA $0A           ; Read the pool-local selector.
80:D4FB   8   8   ASL A
80:D4FC   8   8   TAX
80:D4FD   8   8   JMP ($F793,X)     ; Program-bank words, two bytes per ID.
```

### 80:F835

Projectile $0D bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F835   8   8   JSL $828E72       ; Long call to the bank $82 projectile dispatcher.
80:F839   8   8   RTS               ; Return to the current scan.
```

### 80:D556

Separate family 3 scheduler for the producer.

```asm
; Source    M   X   Instruction       Interpretation
80:D556   8   8   LDA $0A           ; Read the ship event ID.
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Program-bank words for regular actors.
```

### 80:FA71

Family 3 ID $22 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FA71   8   8   JSL $82B88F       ; Enter the Bee Blader controller.
80:FA75   8   8   RTS               ; Resume actor scheduling.
```

### 82:B88F

Producer phase dispatch on the normal path.

```asm
; Source    M   X   Instruction       Interpretation
82:B88F   8   8   LDA $33
82:B891   8   8   TSB $11
82:B893   8   8   JSL $82806E       ; Call the parent range check.
82:B897   8   8   BCS $82:B89E      ; Carry set routes to the separate outside path.
82:B899   8   8   LDX $01           ; Use the unscaled body mode byte.
82:B89B   8   8   JMP ($B8CC,X)     ; Phases eight and ten request projectile $0D.
```

### 82:B9A5

The hover timer selects the next attack only on expiry.

```asm
; Source    M   X   Instruction       Interpretation
82:B9A5   8   8   DEC $34
82:B9A7   8   8   BNE $82:B9B7      ; Nonzero skips attack selection.
82:B9A9   8   8   JSL $849086
82:B9AD   8   8   AND #$1F          ; Mask the draw to five bits.
82:B9AF   8   8   TAX
82:B9B0   8   8   LDA $CBF8,X       ; With DB=$86, indices 0 through 13 choose eight, 14 through 20 choose ten, and 21 through 31 choose twelve.
82:B9B3   8   8   STA $01           ; Store the next body mode.
82:B9B5   8   8   STZ $02           ; Reset the entry latch.
82:B9B7   8   8   JSR $BBD1         ; Complete the hover pass before running a new attack.
82:B9BA   8   8   JSL $848EEA
82:B9BE   8   8   JMP $BC4A
```

### 82:B9C1

Burst producer decrements its timer on the entry pass.

```asm
; Source    M   X   Instruction       Interpretation
82:B9C1   8   8   LDA $02
82:B9C3   8   8   BNE $82:B9CB      ; Skip initialization once latched.
82:B9C5   8   8   LDA #$F1
82:B9C7   8   8   STA $34           ; Start at 241.
82:B9C9   8   8   INC $02
82:B9CB   8   8   DEC $34           ; The first tested value is 240.
82:B9CD   8   8   LDA $34
82:B9CF   8   8   AND #$03
82:B9D1   8   8   BNE $82:BA0C      ; Request a round at 240, 236 and every fourth value down to zero inclusive.
82:B9D3   8   8   LDA #$1D
82:B9D5   8   8   JSL $8088A2       ; Issue the control request before allocating.
82:B9D9   8   8   JSL $828358       ; Return A8 and X16 with Z set for a free slot.
```

### 82:B9DD

Successful round requests set integer coordinates and a zero subtype.

```asm
; Source    M   X   Instruction       Interpretation
82:B9DD   8  16   BNE $82:B9FE      ; Failure skips the slot writes without delaying the attack.
82:B9DF   8  16   INC $0000,X       ; Claim a free record.
82:B9E2   8  16   LDA #$0D
82:B9E4   8  16   STA $000A,X       ; Set the projectile ID.
82:B9E7   8  16   STZ $000B,X       ; Write subtype zero explicitly.
82:B9EA   8  16   REP #$20
82:B9EC  16  16   LDA $05
82:B9EE  16  16   SEC
82:B9EF  16  16   SBC #$0034
82:B9F2  16  16   STA $0005,X       ; Integer X is ship X minus 52.
82:B9F5  16  16   LDA $08
82:B9F7  16  16   CLC
82:B9F8  16  16   ADC #$001C
82:B9FB  16  16   STA $0008,X       ; Integer Y is ship Y plus 28. Fractions are untouched.
82:B9FE  16  16   SEP #$30          ; Both outcomes restore byte widths.
```

### 82:BA00

Finish the burst even when the last allocation failed.

```asm
; Source    M   X   Instruction       Interpretation
82:BA00   8   8   LDA $34
82:BA02   8   8   BNE $82:BA0C      ; Nonzero timer retains phase eight.
82:BA04   8   8   LDA #$10
82:BA06   8   8   STA $34           ; Reload with sixteen.
82:BA08   8   8   LDA #$06
82:BA0A   8   8   STA $01           ; Return to hover.
82:BA0C   8   8   JSR $BBD1         ; Apply the body update after the muzzle position was read.
82:BA0F   8   8   JSL $848EEA
82:BA13   8   8   JMP $BC4A
```

### 82:BA16

Missile producer makes two independent calls over 60 body updates.

```asm
; Source    M   X   Instruction       Interpretation
82:BA16   8   8   LDA $02
82:BA18   8   8   BNE $82:BA29      ; Subsequent updates skip the initial request.
82:BA1A   8   8   INC $02
82:BA1C   8   8   LDA #$3C
82:BA1E   8   8   STA $34           ; Initialize to sixty.
82:BA20   8   8   JSR $BBF6         ; Attempt the first launch immediately.
82:BA23   8   8   LDA #$1E
82:BA25   8   8   JSL $8088A2       ; Send the control request even if the allocation failed.
82:BA29   8   8   DEC $34           ; Entry immediately decrements the counter to 59.
82:BA2B   8   8   BNE $82:BA3E      ; Skip the second call until zero.
82:BA2D   8   8   JSR $BBF6         ; Second launch on update 60.
82:BA30   8   8   LDA #$1E
82:BA32   8   8   JSL $8088A2       ; Again issue the request regardless of success.
82:BA36   8   8   LDA #$3C
82:BA38   8   8   STA $34           ; Reload hover delay sixty.
82:BA3A   8   8   LDA #$06
82:BA3C   8   8   STA $01           ; Select hover.
82:BA3E   8   8   JSR $BBD1         ; The body continues updating.
82:BA41   8   8   JSL $848EEA
82:BA45   8   8   JMP $BC4A
```

### 82:BBF6

Search the same projectile pool as the burst.

```asm
; Source    M   X   Instruction       Interpretation
82:BBF6   8   8   JSL $828358       ; Allocation returns byte A, wide X and a Z success flag.
```

### 82:BBFA

The missile producer records the ship address as a word.

```asm
; Source    M   X   Instruction       Interpretation
82:BBFA   8  16   BNE $82:BC1F      ; On failure restore widths and return without retrying.
82:BBFC   8  16   INC $0000,X       ; Claim the slot.
82:BBFF   8  16   LDA #$0D
82:BC01   8  16   STA $000A,X       ; Projectile ID $0D.
82:BC04   8  16   STA $000B,X       ; Reuse the same A value for subtype $0D.
82:BC07   8  16   REP #$20
82:BC09  16  16   LDA $05
82:BC0B  16  16   SEC
82:BC0C  16  16   SBC #$0018
82:BC0F  16  16   STA $0005,X       ; Integer X is ship X minus 24.
82:BC12  16  16   LDA $08
82:BC14  16  16   CLC
82:BC15  16  16   ADC #$000B
82:BC18  16  16   STA $0008,X       ; Integer Y is ship Y plus 11.
82:BC1B  16  16   TDC               ; Read the owner direct page with word A.
82:BC1C  16  16   STA $000C,X       ; Store the two-byte owner pointer.
82:BC1F  16  16   SEP #$30          ; Restore A8 and X8 for either outcome.
82:BC21   8   8   RTS
```

### 82:8358

Allocation scans the same eight $40-byte slots as ordinary dispatch.

```asm
; Source    M   X   Instruction       Interpretation
82:8358   8   8   REP #$30
82:835A  16  16   LDX #$1428        ; First possible slot.
82:835D  16  16   LDA $0000,X       ; Test activity and mode as a single word.
82:8360  16  16   BEQ $82:833B      ; First zero word succeeds.
82:8362  16  16   TXA
82:8363  16  16   CLC
82:8364  16  16   ADC #$0040
82:8367  16  16   TAX
82:8368  16  16   CPX #$1628        ; Stop at the exclusive end.
82:836B  16  16   BCC $82:835D
82:836D  16  16   SEP #$20
82:836F   8  16   LDA #$01          ; Return nonzero with X still wide on failure.
82:8371   8  16   RTL
```

### 82:833B

Shared allocator success.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set Z and narrow A, preserving the full slot address in X.
82:833D   8  16   RTL
```

### 82:8E72

Projectile modes are already byte offsets. A8 and X8 come from the outer loop.

```asm
; Source    M   X   Instruction       Interpretation
82:8E72   8   8   LDX $01           ; Read the state directly with byte X.
82:8E74   8   8   JMP ($8E77,X)     ; Bank $82 table has seven words and no local bounds check.
```

### 82:8E85

Mode zero temporarily selects the ship defaults.

```asm
; Source    M   X   Instruction       Interpretation
82:8E85   8   8   LDA #$22
82:8E87   8   8   STA $0A           ; Substitute the body ID for the common initializer.
82:8E89   8   8   JSL $82827D       ; The shared setup sets mode two and clears the motion words.
82:8E8D   8   8   LDA #$02
82:8E8F   8   8   STA $12           ; Both forms choose queue offset two.
82:8E91   8   8   LDA #$0D
82:8E93   8   8   STA $0A           ; Restore projectile ID $0D.
82:8E95   8   8   LDA #$01
82:8E97   8   8   STA $27           ; Start with one HP.
82:8E99   8   8   LDA $0B
82:8E9B   8   8   BNE $82:8EC8      ; Every nonzero subtype takes the missile path.
```

### 82:827D

Shared initializer used under temporary ID $22.

```asm
; Source    M   X   Instruction       Interpretation
82:827D   8   8   LDA #$02
82:827F   8   8   STA $01           ; Set mode two, retained by the round.
82:8281   8   8   LDA #$03
82:8283   8   8   STA $28           ; Default receiver row three.
82:8285   8   8   LDA $0A
82:8287   8   8   DEC A             ; Convert the temporary ID to a zero-based index.
82:8288   8   8   ASL A
82:8289   8   8   TAX
82:828A   8   8   LDA $A5E4,X       ; Read the first byte of the two-byte record.
82:828D   8   8   STA $16
82:828F   8   8   LDA $A5E5,X
82:8292   8   8   TAX               ; The second byte supplies a lookup index.
82:8293   8   8   LDA $7F8200,X
82:8297   8   8   STA $18
82:8299   8   8   LDA $7F8300,X
82:829D   8   8   STA $11
82:829F   8   8   STZ $30           ; Clear the weapon contact delay.
82:82A1   8   8   REP #$20
82:82A3  16   8   STZ $1A           ; Clear horizontal speed.
82:82A5  16   8   STZ $1C           ; Clear upward speed.
82:82A7  16   8   STZ $1E           ; Clear the two acceleration bytes as one word.
82:82A9  16   8   SEP #$20          ; Return A to byte width.
82:82AB   8   8   RTL
```

### 82:8E9D

Round setup uses direction twenty from the signed velocity table.

```asm
; Source    M   X   Instruction       Interpretation
82:8E9D   8   8   LDA #$01
82:8E9F   8   8   STA $26           ; Contact damage one.
82:8EA1   8   8   LDA #$FF
82:8EA3   8   8   STA $2F           ; Set the terrain probe flag to $FF.
82:8EA5   8   8   REP #$20
82:8EA7  16   8   LDA #$C141
82:8EAA  16   8   STA $20           ; Store $C141 at +$20. With DBR $86, the terrain readers use Y=$C141 and +5..9, giving center (4,−4), half-extents (5,5) and zero corner inset. No terrain reader here uses +4.
82:8EAC  16   8   LDA $EE87         ; Under DB=$86 this is the horizontal word at $EE37 + 20 times four.
82:8EAF  16   8   ASL A
82:8EB0  16   8   ASL A
82:8EB1  16   8   ASL A
82:8EB2  16   8   STA $1A           ; Three shifts give -2888 subpixels horizontally.
82:8EB4  16   8   LDA $EE89
82:8EB7  16   8   ASL A
82:8EB8  16   8   ASL A
82:8EB9  16   8   ASL A
82:8EBA  16   8   STA $1C           ; The upward component is also -2888, producing downward travel.
82:8EBC  16   8   SEP #$20
82:8EBE   8   8   LDA #$02
82:8EC0   8   8   JSL $848F07       ; Set control sequence two.
82:8EC4   8   8   JML $8280B4       ; Submit immediately without movement.
```

### 82:8EC8

Missile setup selects acceleration and initializes a single future turn decision.

```asm
; Source    M   X   Instruction       Interpretation
82:8EC8   8   8   LDA #$06
82:8ECA   8   8   STA $01           ; Start in mode six.
82:8ECC   8   8   LDA #$02
82:8ECE   8   8   STA $26           ; Contact damage two.
82:8ED0   8   8   STZ $28           ; Override the common receiver row with zero.
82:8ED2   8   8   REP #$20
82:8ED4  16   8   LDA #$C14B
82:8ED7  16   8   STA $20           ; Store $C14B at +$20. The first twelve acceleration visits call the weapon scan twice each and do not call $84:91BE. The new evidence is restricted to the contact rectangle.
82:8ED9  16   8   LDA #$FE00
82:8EDC  16   8   STA $1A           ; Initial signed horizontal speed -512 subpixels.
82:8EDE  16   8   SEP #$20
82:8EE0   8   8   LDA #$20
82:8EE2   8   8   STA $1F           ; Horizontal decrement 32 per pass.
82:8EE4   8   8   LDA #$18
82:8EE6   8   8   STA $37           ; Direction 24 points left.
82:8EE8   8   8   LDA #$06
82:8EEA   8   8   STA $38           ; Six angular changes remain.
82:8EEC   8   8   LDA #$0C
82:8EEE   8   8   STA $39           ; Twelve accelerated movement passes before aiming.
82:8EF0   8   8   LDA #$04
82:8EF2   8   8   JSL $848F07       ; Set control sequence four.
82:8EF6   8   8   JML $8280B4       ; Submit without moving or writing the trail counter.
```

### 82:8EFA

Round flight moves before contact and terrain correction.

```asm
; Source    M   X   Instruction       Interpretation
82:8EFA   8   8   JSL $82820A       ; Advance both coordinates. The movement JSL starts here. The nearby $82:8F01 mentioned by BeeBladerShot is the bank byte of the following contact JSL.
82:8EFE   8   8   JSL $849B03       ; Test player contact after motion. With launch (2752,357) and zero fractions the first test sees (2740,368) before the contact response. Continue regardless of the return.
82:8F02   8   8   JSL $8491BE       ; Resolve terrain after the player pass. The deck fixture takes both left and floor contact bits. Integer correction preserves fractions X=184 and Y=72.
82:8F06   8   8   LDA $2B
82:8F08   8   8   BEQ $82:8F12      ; A zero contact byte skips impact.
82:8F0A   8   8   INC $01
82:8F0C   8   8   INC $01           ; The two increments change mode two to four.
82:8F0E   8   8   JSL $848EEA       ; Advance the impact control on the contact pass.
82:8F12   8   8   JML $8280B4       ; Submit after resolution. A rejected submission has no local release branch here.
```

### 82:8F16

Impact mode omits movement and contact.

```asm
; Source    M   X   Instruction       Interpretation
82:8F16   8   8   JSL $848EEA       ; Advance the control state.
82:8F1A   8   8   LDA $0F
82:8F1C   8   8   BPL $82:8F22      ; A clear high bit continues submitting.
82:8F1E   8   8   JML $8283A3       ; A set bit releases the record.
```

### 82:8F22

Continuing impact.

```asm
; Source    M   X   Instruction       Interpretation
82:8F22   8   8   JML $8280B4       ; Resubmit without advancing the position.
```

### 82:8F26

Missile acceleration selects its future path after movement twelve.

```asm
; Source    M   X   Instruction       Interpretation
82:8F26   8   8   JSL $828174       ; Apply acceleration before moving. The twelfth step reaches -896 horizontal subpixels.
82:8F2A   8   8   DEC $39           ; Predecrement the timer.
82:8F2C   8   8   BNE $82:8F4F      ; A nonzero result skips aiming but still reaches the first weapon call.
82:8F2E   8   8   LDA #$06
82:8F30   8   8   STA $39           ; Reload with six.
82:8F32   8   8   LDA #$08
82:8F34   8   8   STA $01           ; Provisional straight mode eight.
82:8F36   8   8   JSL $84A07C       ; Quantize toward the player from the moved position.
82:8F3A   8   8   CMP #$18
82:8F3C   8   8   BEQ $82:8F4F      ; Exact direction 24 keeps straight mode.
82:8F3E   8   8   SEC
82:8F3F   8   8   SBC #$08
82:8F41   8   8   AND #$1F          ; Compare the wrapped difference from eight against sixteen.
82:8F43   8   8   CMP #$10
82:8F45   8   8   BCC $82:8F4B      ; Directions eight through 23 select decreasing mode $0A.
82:8F47   8   8   LDA #$0C          ; Directions zero through seven or 25 through 31 select increasing mode $0C.
82:8F49   8   8   BRA $82:8F4D      ; Join the mode store.
```

### 82:8F4B

Acceleration runs a weapon scan before entering a tail that scans again.

```asm
; Source    M   X   Instruction       Interpretation
82:8F4B   8   8   LDA #$0A          ; Choose decreasing mode.
82:8F4D   8   8   STA $01           ; Store the selected mode for the next pass.
82:8F4F   8   8   JSL $849B43       ; First call to $84:9B43. Its result is not branched on here.
82:8F53   8   8   JMP $8FDC         ; The destination immediately calls the same service again.
```

### 82:8F56

Straight path keeps the final horizontal velocity.

```asm
; Source    M   X   Instruction       Interpretation
82:8F56   8   8   JSL $82823E       ; Move X only with no further acceleration.
82:8F5A   8   8   JMP $8FDC         ; Join the shared missile tail.
```

### 82:8F5D

Decreasing turns step through directions 23 to 18.

```asm
; Source    M   X   Instruction       Interpretation
82:8F5D   8   8   LDA $38
82:8F5F   8   8   BEQ $82:8F94      ; Once six changes have been used, do not decrement the timer again.
82:8F61   8   8   DEC $39           ; Predecrement the interval byte.
82:8F63   8   8   BNE $82:8F94      ; Otherwise hold the current velocity until expiry.
82:8F65   8   8   DEC $38           ; Consume one step.
82:8F67   8   8   LDA #$06
82:8F69   8   8   STA $39           ; Reset the interval to six.
82:8F6B   8   8   DEC $37           ; Decrement without a mask. The seeded budget keeps this in range.
82:8F6D   8   8   LDA $37
82:8F6F   8   8   ASL A
82:8F70   8   8   ASL A
82:8F71   8   8   TAX               ; Multiply the direction by four for the vector stride.
82:8F72   8   8   REP #$20
82:8F74  16   8   LDA $EE37,X
82:8F77  16   8   ASL A
82:8F78  16   8   STA $1A           ; Store twice the horizontal component.
82:8F7A  16   8   LDA $EE39,X
82:8F7D  16   8   ASL A
82:8F7E  16   8   STA $1C           ; Store twice the upward component.
82:8F80  16   8   SEP #$20
82:8F82   8   8   CPX #$5C
82:8F84   8   8   BEQ $82:8F94      ; Skip a control change at direction 23.
82:8F86   8   8   CPX #$50
82:8F88   8   8   BCS $82:8F8E      ; Directions 22 through 20 choose eight.
82:8F8A   8   8   LDA #$09          ; Directions 19 and 18 choose nine.
82:8F8C   8   8   BRA $82:8F90
```

### 82:8F8E

Decreasing turns move with the new vector immediately.

```asm
; Source    M   X   Instruction       Interpretation
82:8F8E   8   8   LDA #$08
82:8F90   8   8   JSL $848F07       ; Apply the selected control change.
82:8F94   8   8   JSL $82820A       ; Advance both coordinates even on a hold pass.
82:8F98   8   8   JMP $8FDC         ; Continue to common contact and owner checks.
```

### 82:8F9B

Increasing turns step through directions 25 to 30.

```asm
; Source    M   X   Instruction       Interpretation
82:8F9B   8   8   LDA $38
82:8F9D   8   8   BEQ $82:8FD5      ; A zero budget freezes the final velocity.
82:8F9F   8   8   DEC $39
82:8FA1   8   8   BNE $82:8FD5      ; A nonzero interval also holds the vector.
82:8FA3   8   8   DEC $38           ; Consume one change.
82:8FA5   8   8   LDA #$06
82:8FA7   8   8   STA $39           ; Reload the interval with six.
82:8FA9   8   8   LDA $37
82:8FAB   8   8   INC A
82:8FAC   8   8   AND #$1F          ; Mask the incremented direction to five bits.
82:8FAE   8   8   STA $37
82:8FB0   8   8   ASL A
82:8FB1   8   8   ASL A
82:8FB2   8   8   TAX               ; Four-byte vector stride.
82:8FB3   8   8   REP #$20
82:8FB5  16   8   LDA $EE37,X
82:8FB8  16   8   ASL A
82:8FB9  16   8   STA $1A           ; Double the horizontal component.
82:8FBB  16   8   LDA $EE39,X
82:8FBE  16   8   ASL A
82:8FBF  16   8   STA $1C           ; Double the upward component.
82:8FC1  16   8   SEP #$20
82:8FC3   8   8   CPX #$64
82:8FC5   8   8   BEQ $82:8FD5      ; No control change at direction 25.
82:8FC7   8   8   CPX #$74
82:8FC9   8   8   BCC $82:8FCF      ; Directions 26 through 28 use five.
82:8FCB   8   8   LDA #$06          ; Directions 29 and 30 use six.
82:8FCD   8   8   BRA $82:8FD1
```

### 82:8FCF

Increasing turns also move immediately.

```asm
; Source    M   X   Instruction       Interpretation
82:8FCF   8   8   LDA #$05
82:8FD1   8   8   JSL $848F07       ; Apply the control change.
82:8FD5   8   8   JSL $82820A       ; Move on changes and on holds.
82:8FD9   8   8   JMP $8FDC         ; Continue to common processing.
```

### 82:8FDC

All missile paths scan weapons, check player contact and owner HP, then submit.

```asm
; Source    M   X   Instruction       Interpretation
82:8FDC   8   8   JSL $849B43       ; Second scan for mode six, sole scan for modes eight, ten and twelve.
82:8FE0   8   8   JSL $849B03       ; The player service replaces the flags from the weapon scan.
82:8FE4   8   8   BNE $82:9020      ; Nonzero contact requests a blast.
82:8FE6   8   8   LDY #$27
82:8FE8   8   8   LDA ($0C),Y       ; Read a byte at offset $27 through the owner pointer.
82:8FEA   8   8   AND #$7F          ; Ignore the owner hit marker.
82:8FEC   8   8   BEQ $82:9020      ; No remaining owner HP requests the same blast.
82:8FEE   8   8   JSL $8280B4       ; Submit using the current camera window.
82:8FF2   8   8   LDA $0E
82:8FF4   8   8   BEQ $82:9024      ; Failure jumps directly to release without the blast.
82:8FF6   8   8   DEC $3A           ; Decrement the retained trail counter only after a successful submission.
82:8FF8   8   8   LDA $3A
82:8FFA   8   8   AND #$01
82:8FFC   8   8   BNE $82:901F      ; Odd results skip the effect request.
82:8FFE   8   8   JSL $8282D3       ; Even results try the smaller pool, returning A8 and X16.
```

### 82:9002

Alternate accepted passes attempt one small effect.

```asm
; Source    M   X   Instruction       Interpretation
82:9002   8  16   BNE $82:901D      ; Full pool skips creation and retains the missile.
82:9004   8  16   INC $0000,X       ; Claim the effect slot.
82:9007   8  16   LDA #$10
82:9009   8  16   STA $000A,X       ; Effect ID $10.
82:900C   8  16   LDA #$01
82:900E   8  16   STA $000B,X       ; Effect parameter one.
82:9011   8  16   REP #$20
82:9013  16  16   LDA $05
82:9015  16  16   STA $0005,X       ; Copy integer X.
82:9018  16  16   LDA $08
82:901A  16  16   STA $0008,X       ; Copy integer Y.
82:901D  16  16   SEP #$30          ; Restore byte widths after either allocator outcome.
```

### 82:901F

Ordinary missile return.

```asm
; Source    M   X   Instruction       Interpretation
82:901F   8   8   RTL               ; No local lifetime limit is tested.
```

### 82:9020

Two paths into immediate release.

```asm
; Source    M   X   Instruction       Interpretation
82:9020   8   8   JSL $84A4AB       ; Contact or owner defeat requests a blast.
82:9024   8   8   JML $8283A3       ; Submission failure enters here directly. Release without checking blast success.
```

### 82:8174

Pre-movement acceleration computes speed minus an unsigned byte for each axis.

```asm
; Source    M   X   Instruction       Interpretation
82:8174   8   8   PHP
82:8175   8   8   REP #$20
82:8177  16   8   SEC
82:8178  16   8   LDA $1E
82:817A  16   8   AND #$00FF        ; Retain the vertical acceleration byte.
82:817D  16   8   SBC $1C           ; Form acceleration minus speed.
82:817F  16   8   EOR #$FFFF
82:8182  16   8   INC A
82:8183  16   8   STA $1C           ; Store the negated difference. Here vertical acceleration is zero.
82:8185  16   8   SEC
82:8186  16   8   LDA $1F
82:8188  16   8   AND #$00FF        ; Only the low byte at +$1F participates.
82:818B  16   8   SBC $1A
82:818D  16   8   EOR #$FFFF
82:8190  16   8   INC A
82:8191  16   8   STA $1A           ; Store horizontal speed minus 32 on the missile path.
82:8193  16   8   BRA $82:820B      ; Enter the shared integrator after its PHP, preserving this saved status.
```

### 82:820A

Two-axis motion updates a fraction and two integer bytes per axis.

```asm
; Source    M   X   Instruction       Interpretation
82:820A   8   8   PHP               ; Save flags for the direct entry.
82:820B   8   8   REP #$21          ; The acceleration path joins here with A16. Force word A and clear carry.
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A           ; Add horizontal speed to the fraction and integer low byte.
82:8211  16   8   STA $04
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B           ; Inspect the speed sign while retaining carry.
82:8219   8   8   BPL $82:821C
82:821B   8   8   DEC A
82:821C   8   8   ADC $06           ; Propagate signed carry into the upper byte.
82:821E   8   8   STA $06
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract upward speed from the Y coordinate.
82:8227  16   8   STA $07
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000
82:822E   8   8   BIT $1D           ; Sign-extend the upward word to apply borrow.
82:8230   8   8   BPL $82:8235
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000
82:823A   8   8   STA $09           ; Finish the high Y byte.
82:823C   8   8   PLP               ; Restore the incoming status.
```

### 82:823D

Restored-width motion return.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; Return with the original caller status.
```

### 82:823E

Straight mode integrates only X.

```asm
; Source    M   X   Instruction       Interpretation
82:823E   8   8   PHP
82:823F   8   8   REP #$21
82:8241  16   8   LDA $04
82:8243  16   8   ADC $1A           ; Add the horizontal speed word.
82:8245  16   8   STA $04
82:8247  16   8   SEP #$20
82:8249   8   8   BIT $1B
82:824B   8   8   BMI $82:8255      ; Negative speed takes the sign extension path.
82:824D   8   8   LDA $06
82:824F   8   8   ADC #$00          ; Otherwise add only carry.
82:8251   8   8   STA $06
82:8253   8   8   PLP               ; Restore status.
```

### 82:8254

Nonnegative speed return.

```asm
; Source    M   X   Instruction       Interpretation
82:8254   8   8   RTL               ; Return to the straight mode caller.
```

### 82:8255

Negative horizontal speed extends with $FF.

```asm
; Source    M   X   Instruction       Interpretation
82:8255   8   8   LDA $06
82:8257   8   8   ADC #$FF          ; Propagate signed carry.
82:8259   8   8   STA $06
82:825B   8   8   PLP               ; Restore the caller status.
```

### 82:825C

Negative speed return.

```asm
; Source    M   X   Instruction       Interpretation
82:825C   8   8   RTL               ; Return to the straight path.
```

### 84:A07C

Aim inputs use integer coordinates after the twelfth accelerated movement.

```asm
; Source    M   X   Instruction       Interpretation
84:A07C   8   8   PHP
84:A07D   8   8   REP #$20
84:A07F  16   8   LDA $05
84:A081  16   8   STA $0000         ; Stage projectile X.
84:A084  16   8   LDA $08
84:A086  16   8   STA $0002         ; Stage projectile Y.
84:A089  16   8   LDA $0BAD         ; Player integer X.
84:A08C  16   8   STA $0004
84:A08F  16   8   LDA $0BB0         ; Player integer Y.
84:A092  16   8   STA $0006
84:A095  16   8   BRA $84:A09A      ; Use shared direction quantization.
```

### 84:A09A

Fold into octants and quantize the smaller component relative to the larger one.

```asm
; Source    M   X   Instruction       Interpretation
84:A09A  16   8   SEP #$10          ; Use word A and byte indices.
84:A09C  16   8   PHD
84:A09D  16   8   LDA #$0000
84:A0A0  16   8   TCD               ; Install zero direct page for scratch.
84:A0A1  16   8   LDX #$00
84:A0A3  16   8   LDA $04
84:A0A5  16   8   SEC
84:A0A6  16   8   SBC $00           ; Player X minus projectile X.
84:A0A8  16   8   STA $08
84:A0AA  16   8   BPL $84:A0B8
84:A0AC  16   8   EOR #$FFFF
84:A0AF  16   8   INC A
84:A0B0  16   8   STA $08
84:A0B2  16   8   TXA
84:A0B3  16   8   CLC
84:A0B4  16   8   ADC #$0020        ; A negative X difference contributes $20 to the table index.
84:A0B7  16   8   TAX
84:A0B8  16   8   LDA $02
84:A0BA  16   8   SEC
84:A0BB  16   8   SBC $06           ; Projectile Y minus player Y.
84:A0BD  16   8   STA $0A
84:A0BF  16   8   BPL $84:A0CD
84:A0C1  16   8   EOR #$FFFF
84:A0C4  16   8   INC A
84:A0C5  16   8   STA $0A
84:A0C7  16   8   TXA
84:A0C8  16   8   CLC
84:A0C9  16   8   ADC #$0010        ; A negative Y difference contributes $10.
84:A0CC  16   8   TAX
84:A0CD  16   8   LDA $0A
84:A0CF  16   8   CMP $08
84:A0D1  16   8   BCS $84:A0E1      ; Swap when horizontal magnitude exceeds vertical magnitude.
84:A0D3  16   8   PHA
84:A0D4  16   8   LDA $08
84:A0D6  16   8   STA $0A
84:A0D8  16   8   PLA
84:A0D9  16   8   STA $08
84:A0DB  16   8   TXA
84:A0DC  16   8   CLC
84:A0DD  16   8   ADC #$0008        ; Record the swap with offset eight.
84:A0E0  16   8   TAX
84:A0E1  16   8   LDA $08
84:A0E3  16   8   ASL A
84:A0E4  16   8   ASL A
84:A0E5  16   8   ASL A
84:A0E6  16   8   STA $08           ; Scale the smaller magnitude by eight.
84:A0E8  16   8   LDA $0A
84:A0EA  16   8   ASL A
84:A0EB  16   8   STA $0C           ; Save twice the larger magnitude.
84:A0ED  16   8   LDY #$04          ; At most four index increments.
84:A0EF  16   8   LDA $0A
84:A0F1  16   8   CMP $08
84:A0F3  16   8   BCS $84:A100      ; Stop when the odd multiple of the larger magnitude reaches the scaled smaller one.
84:A0F5  16   8   LDA $0A
84:A0F7  16   8   CLC
84:A0F8  16   8   ADC $0C
84:A0FA  16   8   STA $0A
84:A0FC  16   8   INX               ; Increment the in-octant bin.
84:A0FD  16   8   DEY
84:A0FE  16   8   BNE $84:A0EF
84:A100  16   8   PLD               ; Restore the actor direct page.
84:A101  16   8   SEP #$20
84:A103   8   8   LDA $BB5A,X       ; Under DB=$86, $BB5A plus X maps sign, swap and bin to a direction byte.
84:A106   8   8   PLP               ; Restore the original status.
```

### 84:A107

Aim returns a byte.

```asm
; Source    M   X   Instruction       Interpretation
84:A107   8   8   RTL               ; The caller compares the returned direction with 24.
```

### 84:9B43

Weapon receiver service invoked twice on each accelerated update.

```asm
; Source    M   X   Instruction       Interpretation
84:9B43   8   8   REP #$10          ; Widen X while A remains a byte.
84:9B45   8  16   LDA $27
84:9B47   8  16   AND #$7F
84:9B49   8  16   STA $27           ; Strip the high HP marker and write the result back.
84:9B4B   8  16   BEQ $84:9B79      ; Zero HP skips the scan.
84:9B4D   8  16   LDA $30
84:9B4F   8  16   BNE $84:9B79      ; A nonzero delay also skips it.
84:9B51   8  16   LDA $0E
84:9B53   8  16   BEQ $84:9B79      ; Require a prior submission.
84:9B55   8  16   LDX #$1228        ; First weapon record.
84:9B58   8  16   SEP #$20
84:9B5A   8  16   LDA $0000,X
84:9B5D   8  16   BEQ $84:9B6D      ; Skip an inactive weapon.
84:9B5F   8  16   LDA $0030,X
84:9B62   8  16   BNE $84:9B6D      ; Also skip weapons with nonzero delay.
84:9B64   8  16   JSL $849C0E       ; Test the pair for overlap.
84:9B68   8  16   BCC $84:9B6D      ; Continue after a miss.
84:9B6A   8  16   JMP $9E10         ; Transfer to weapon resolution on the first accepted overlap.
```

### 84:9B6D

Iterate the eight weapon records.

```asm
; Source    M   X   Instruction       Interpretation
84:9B6D   8  16   REP #$21
84:9B6F  16  16   TXA
84:9B70  16  16   ADC #$0040        ; Step one $40-byte slot.
84:9B73  16  16   TAX
84:9B74  16  16   CMP #$1428        ; Stop before the enemy projectile slots.
84:9B77  16  16   BCC $84:9B58      ; Loop through the byte-A reset.
```

### 84:9B79

No eligible weapon or disabled receiver.

```asm
; Source    M   X   Instruction       Interpretation
84:9B79   8  16   SEP #$30          ; Normalize both widths. The exhausted loop can arrive with word A.
84:9B7B   8   8   LDA #$00          ; Return zero.
84:9B7D   8   8   RTL
```

### 84:9E94

Ordinary lethal weapon response marks a zero-HP receiver.

```asm
; Source    M   X   Instruction       Interpretation
84:9E94   8  16   STZ $27           ; Clear the receiver HP.
84:9E96   8  16   LDA #$FF
84:9E98   8  16   STA $0004         ; Set the result byte to $FF.
84:9E9B   8  16   LDA #$06
84:9E9D   8  16   STA $0001,X       ; Set the weapon mode to six.
84:9EA0   8  16   LDA #$80
84:9EA2   8  16   TSB $27           ; Mark the receiver with $80. An immediate second scan can clear this before player contact.
```

### 84:9B03

Player contact uses a raw HP test, unlike the preceding weapon scan.

```asm
; Source    M   X   Instruction       Interpretation
84:9B03   8   8   REP #$10
84:9B05   8  16   LDA $27           ; Test the entire HP byte, including bit seven.
84:9B07   8  16   BEQ $84:9B79      ; A zero value returns zero through $9B79.
84:9B09   8  16   LDA $0E
84:9B0B   8  16   BEQ $84:9B3E      ; Require previous submission.
84:9B0D   8  16   LDA $1F0C
84:9B10   8  16   BNE $84:9B3E      ; Global inhibit returns zero.
84:9B12   8  16   LDA $0C32
84:9B15   8  16   BNE $84:9B28      ; A nonzero player flag chooses the alternate record check.
84:9B17   8  16   LDA $0C30
84:9B1A   8  16   BNE $84:9B28
84:9B1C   8  16   LDX #$0BA8        ; Usual player record.
84:9B1F   8  16   JSL $849C0E
84:9B23   8  16   BCC $84:9B3E      ; No overlap returns zero.
84:9B25   8  16   JMP $9D07         ; Dispatch the contact response.
```

### 84:9B28

Alternate contact record.

```asm
; Source    M   X   Instruction       Interpretation
84:9B28   8  16   LDA $0E18
84:9B2B   8  16   BEQ $84:9B3E      ; An empty alternate record gives no contact.
84:9B2D   8  16   LDA $0E48
84:9B30   8  16   BNE $84:9B3E      ; A nonzero delay also prevents contact.
84:9B32   8  16   LDX #$0E18
84:9B35   8  16   JSL $849C0E
84:9B39   8  16   BCC $84:9B3E      ; A miss goes to the zero return.
84:9B3B   8  16   JMP $9D7E         ; Transfer to the alternate response.
```

### 84:9B3E

No player contact.

```asm
; Source    M   X   Instruction       Interpretation
84:9B3E   8  16   SEP #$10          ; Narrow X before returning.
84:9B40   8   8   LDA #$00          ; A zero result allows the missile to check the owner.
84:9B42   8   8   RTL
```

### 84:9D79

Successful ordinary player response.

```asm
; Source    M   X   Instruction       Interpretation
84:9D79   8  16   SEP #$10          ; Restore byte X.
84:9D7B   8   8   LDA #$01          ; Return one so the missile branches to the blast.
84:9D7D   8   8   RTL
```

### 84:91BE

Round terrain service preserves the direct page and clears the previous low contact byte.

```asm
; Source    M   X   Instruction       Interpretation
84:91BE   8   8   PHP
84:91BF   8   8   PHD
84:91C0   8   8   REP #$30
84:91C2  16  16   LDA $20           ; Load the collision descriptor word.
84:91C4  16  16   BEQ $84:91DB      ; A missing descriptor bypasses processing.
84:91C6  16  16   TDC
84:91C7  16  16   TAX               ; Retain the record address in X.
84:91C8  16  16   LDA #$0000
84:91CB  16  16   TCD               ; Use a zero direct page for terrain scratch.
84:91CC  16  16   STZ $14
84:91CE  16  16   LDA $2B,X
84:91D0  16  16   AND #$FF00        ; Preserve the upper byte and clear the contact byte.
84:91D3  16  16   STA $2B,X
84:91D5  16  16   JSR $92AC         ; First terrain pass.
84:91D8  16  16   JSR $91ED         ; Second terrain pass.
84:91DB  16  16   PLD               ; Restore the projectile direct page.
84:91DC  16  16   PLP
```

### 84:91DD

Return to the round contact test.

```asm
; Source    M   X   Instruction       Interpretation
84:91DD   8   8   RTL               ; The caller reads +$2B.
```

### 82:80B4

Current camera test using word arithmetic and unsigned comparisons.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D         ; Subtract camera X.
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020
82:80C0  16   8   CMP #$0140        ; Adding 32 before comparison admits offsets from -32 through 287.
82:80C3  16   8   BCS $82:80D4      ; Outside skips Y and clears submission.
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50         ; Subtract camera Y.
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010
82:80CF  16   8   CMP #$0100        ; Adding 16 admits offsets from -16 through 239.
82:80D2  16   8   BCC $82:80D9      ; Carry clear admits the projectile.
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; Clear the whole status byte on rejection.
82:80D8   8   8   RTL
```

### 82:80D9

Submission acceptance sets the flag before queue insertion.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Store $81 before any capacity check.
82:80DF   8   8   SEP #$30
82:80E1   8   8   LDX $12           ; Fetch queue offset two for both forms.
82:80E3   8   8   BPL $82:80E7
82:80E5   8   8   LDX #$0A
82:80E7   8   8   JMP ($80EA,X)     ; Indexed program-bank word selects $82:8120.
```

### 82:8120

Queue offset two stores up to 32 direct-page words.

```asm
; Source    M   X   Instruction       Interpretation
82:8120   8   8   LDA $00E9
82:8123   8   8   CMP #$20          ; Compare count against 32.
82:8125   8   8   BCS $82:8134      ; A full queue skips insertion and leaves +$0E unchanged.
82:8127   8   8   ASL A             ; Double the count for a word array.
82:8128   8   8   TAX
82:8129   8   8   REP #$20
82:812B  16   8   TDC
82:812C  16   8   STA $09A0,X       ; Store the direct-page address.
82:812F  16   8   SEP #$20
82:8131   8   8   INC $00E9         ; Count only successful appends.
82:8134   8   8   RTL
```

### 82:82D3

Trail effects use 31 smaller slots.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8   8   REP #$30
82:82D5  16  16   LDX #$1928        ; Start at $1928.
82:82D8  16  16   LDA $0000,X
82:82DB  16  16   BEQ $82:833B      ; First zero word takes the shared success return.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Stride is $20 bytes.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08        ; Exclude $1D08.
82:82E6  16  16   BCC $82:82D8
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; Return nonzero on exhaustion.
82:82EC   8  16   RTL
```

### 82:83A3

Release only the active, state and two auxiliary word pairs.

```asm
; Source    M   X   Instruction       Interpretation
82:83A3   8   8   REP #$20
82:83A5  16   8   STZ $00           ; Clear activity and mode.
82:83A7  16   8   STZ $02           ; Clear the two substate bytes.
82:83A9  16   8   STZ $0E           ; Clear submission and control flags.
82:83AB  16   8   STZ $2C           ; Clear +$2C and +$2D. Coordinate fractions, velocity, owner and +$3A survive these stores.
82:83AD  16   8   SEP #$20
82:83AF   8   8   RTL
```

## Sources

- `docs/parity/native-dispatch/x1.md`
- `docs/parity/native-code/x1/x1-event-1b.md`
- `docs/parity/x1-intro/README.md`
- `XSharp.Bosses.X1/BeeBlader.cs`
- `XSharp.Bosses.X1/BeeBladerMotion.cs`
- `XSharp.Bosses.X1/BeeBladerShot.cs`
- `XSharp.Tests/IntroBeeBladerTests.cs`
- `tools/parity/test_x1_bee_capacity.py`
- `tools/parity/test_x1_terrain_rounds.py`
- `tools/parity/native_x1_terrain_boxes.py`

## Open questions

- BeeBladerShot.OnThink checks owner and player availability before missile movement, uses managed collision handling and limits missile age to 240. The listed missile path moves first, performs explicit scans, then checks owner HP. No equivalent age counter occurs here. Compare the owner defeat tick, the two weapon scans and the prior submission bit during a boundary crossing.
- The round path enters impact on terrain and never calls the player service in that mode. It leaves the damage byte unchanged. The managed path clears damage and uses an impact counter. The ROM exit tests a control flag. No fixed impact duration was derived from asset data.
- The exact first trail pass depends on the retained +$3A byte. The reviewed allocator, projectile setup and release do not clear it. Verify reuse of slot fractions, owner address validity, effect allocation pressure and other writers in a trace. Static analysis does not establish actual shot counts or whole-stage parity.
- In the two controlled openings seed 0 chooses the burst at visits 21 and 29. The first allocations are 22 and 30. The first projectile visits write $C141 one later and leave the muzzle positions (2752,357) and (3392,388) unchanged. The next moves end at integer centers (2753,366) and (3393,398) after hitting material $34. The first slots return to zero at 31 and 39. Seed 14 on the first deck selects a missile instead.
- Separate target controls load the idle player descriptor at $81:82FD and enable contact. On visit 24, player X=2733..2755 at Y=365 and Y=346..384 at X=2744 are inclusive. X=2756 first misses the projectile, then reaches the ship on the same pass if the actor sweep runs. Tests stop before applying damage. The supplied targets are independent of the motion of a live player.
- The controller test reuses the reviewed level, deck and ship entrance with fixed camera and target. BeeBladerShot.AdvanceRound also orders movement, player callback and terrain, using matching collider fields. The managed ordering of a competing ship contact on the very same visit remains unmeasured.

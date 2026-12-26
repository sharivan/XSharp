# X3 — Dr. Doppler from a lethal hit through two local fades and player victory

$13:DA22 (headerless file offset $09DA22). A stage-12 body uses its own trail, color transitions and resource task. The first hit does not start the common $3F:E1C9 path. test_x3_doppler_defeat continues x3-actor-48, x3-shared-08972a and x3-shared-02dff7 with the actual worker handoff, pointer ordering, effect lifetime, window and player requests.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Body | +$20 | 2 | Box pointer interpreted in bank $06. | `13:D655`, `13:D658`, `13:D773` |
| Body | +$31 | 2 | Transfer lookup retained through the initial death script. | `13:D65A`, `13:D65D`, `13:D7CC` |
| Body | +$2F | 1 | Airborne gate established by action four, cleared by the post-hit floor result. | `13:D937`, `13:DA35`, `13:DA4A` |
| Body | +$39 | 1 | The low two bits of the old idle counter phase the first trail request. Later the same field stores both 30-count waits. | `13:D7EB`, `13:DAA6`, `13:DB2B`, `13:DB5A` |
| Body | +$3A | 1 | Even local defeat offsets from zero to $0C. | `13:D7A1`, `13:DA22`, `13:DA76`, `13:DABD`, `13:DB1D`, `13:DB2F`, `13:DB43`, `13:DB5E` |
| Body | +$3B | 1 | Hold reaches zero before any two-bit test. Trail requests continue throughout first color transition. | `13:DA4E`, `13:DAAA`, `13:DAAE` |
| Trail record | +$0F | 1 | Negative on the final queue visit, cleared with the record on the following pass. | `02:F35B`, `02:F35F`, `02:F363` |
| Shared WRAM | $09CB | 1 | Scheduler pass counter. Only low three bits gate $02:E1FD. | `02:E1FD`, `02:E200` |
| Shared WRAM | $1F57 | 1 | Damage row while alive. Separate equality bits for the lower and upper fade ranges on defeat. | `13:D754`, `13:DAA1`, `02:E22E`, `02:E247`, `13:DB18` |
| Shared WRAM | $0320 | 224 | Starts black in the sample. Saved at $7F:CB60, then whitened and finally returned to the saved values. | `13:DA80`, `13:DA8C`, `13:DAF3`, `02:E224` |
| Shared WRAM | $0480 | 64 | Whitened twice. The target of the second transition comes from the new resource set. | `13:DA97`, `13:DAFF`, `13:DB0A`, `02:E23D` |
| Shared WRAM | $0040 | 1 | Resource job state blocks the phase-four body. The measured task retires after five grants. | `13:DAC4`, `13:DAD8` |
| Shared WRAM | $1F3F | 1 | Window sign bit, distinct from text job state at $0060. | `13:DB53`, `13:DB56`, `02:E24B` |
| Shared WRAM | $1F56 | 1 | Mirrored action byte, later dialogue marker. Only zero permits a matched speaker tick. | `13:D7C5`, `13:DB4A`, `13:DB7B`, `02:E270` |
| Shared WRAM | $1FAF | 1 | Fortress progression byte set to three on expiry. | `13:DB8C` |
| Shared WRAM | $1F36 | 1 | Victory signal incremented after the fortress write. The body stays active on that pass. | `13:DB8F`, `13:DB92` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `13:DA27` | `35 DA` | `13` | `13:DA35` | `13:DA24` | Landing gate |
| `13:DA29` | `A6 DA` | `13` | `13:DAA6` | `13:DA24` | Local trail and first fade |
| `13:DA2B` | `D8 DA` | `13` | `13:DAD8` | `13:DA24` | Wait for resources |
| `13:DA2D` | `20 DB` | `13` | `13:DB20` | `13:DA24` | Second fade |
| `13:DA2F` | `3D DB` | `13` | `13:DB3D` | `13:DA24` | Window delay |
| `13:DA31` | `53 DB` | `13` | `13:DB53` | `13:DA24` | Dialogue and exit setup |
| `13:DA33` | `86 DB` | `13` | `13:DB86` | `13:DA24` | Fortress result |
| `02:F2BC` | `5B F3` | `02` | `02:F35B` | `02:F2A9` | Preinitialized trail substate. |
| `13:D656` | `6F EA` | `06` | `06:EA6F` | `13:D655` | Doppler body shape. |
| `13:D65B` | `EB F3` | `06` | `06:F3EB` | `13:D65A` | Transfer lookup. |
| `13:D770` | `36 D6 02` | encoded | `02:D636` | `13:D76F` | Submit the slot pointer. |
| `13:D774` | `74 CB 04` | encoded | `04:CB74` | `13:D773` | Run weapon scan. |
| `13:D7B0` | `CA D1 04` | encoded | `04:D1CA` | `13:D7AF` | Hold the player. |
| `13:D7B6` | `67 B9 04` | encoded | `04:B967` | `13:D7B5` | Select death script. |
| `13:D7C9` | `4A B9 04` | encoded | `04:B94A` | `13:D7C8` | Tick it. |
| `13:D7CD` | `A2 BC 04` | encoded | `04:BCA2` | `13:D7CC` | Check transfer. |
| `13:DA3A` | `F8 D6 02` | encoded | `02:D6F8` | `13:DA39` | Integrate the fall. |
| `13:DA3E` | `F7 C0 04` | encoded | `04:C0F7` | `13:DA3D` | Resolve terrain. |
| `13:DA81` | `F7 DF 02` | encoded | `02:DFF7` | `13:DA80` | Save live colors. |
| `13:DAA7` | `2A 97 08` | encoded | `08:972A` | `13:DAA6` | Advance the local effect phase. |
| `13:DAC5` | `DC B1 00` | encoded | `00:B1DC` | `13:DAC4` | Post stage set $11. |
| `13:DAC9` | `FD E1 02` | encoded | `02:E1FD` | `13:DAC8` | Advance white transition. |
| `02:E225` | `16 E0 02` | encoded | `02:E016` | `02:E224` | Update 112 colors. |
| `02:E23E` | `16 E0 02` | encoded | `02:E016` | `02:E23D` | Update 32 colors. |
| `13:DB36` | `FD E1 02` | encoded | `02:E1FD` | `13:DB35` | Advance replacement colors. |
| `13:DB4E` | `B1 FC 02` | encoded | `02:FCB1` | `13:DB4D` | Request message $1E. |
| `13:DB70` | `4B E2 02` | encoded | `02:E24B` | `13:DB6F` | Detect speaker changes. |
| `13:DB93` | `36 D6 02` | encoded | `02:D636` | `13:DB92` | Submit through the result pass. |
| `02:DF8D` | `59 D8 02` | encoded | `02:D859` | `02:DF8C` | Reserve an effect. |
| `02:F360` | `28 D9 02` | encoded | `02:D928` | `02:F35F` | Release after terminal marker. |
| `02:F368` | `8E D7 02` | encoded | `02:D78E` | `02:F367` | Move to the next position. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 13:D634

Stage 12 body entry after the resource check. Direct page points at the $40-byte record, DBR=$06, A and indexes enter in byte mode.

```asm
; Source    M   X   Instruction       Interpretation
13:D634   8   8   STZ $27
13:D636   8   8   STZ $18
13:D638   8   8   LDA #$06
13:D63A   8   8   STA $12           ; Priority six places a word pointer in the $0800 queue.
13:D63C   8   8   LDA #$29
13:D63E   8   8   STA $11
13:D640   8   8   STA $38
13:D642   8   8   REP #$21
13:D644  16   8   LDA #$00D0
13:D647  16   8   ADC $1E5D
13:D64A  16   8   STA $05           ; Supplied camera (2560,1024) yields encounter position (2768,1192) independently of the placement coordinates.
13:D64C  16   8   LDA #$00A8
13:D64F  16   8   CLC
13:D650  16   8   ADC $1E60
13:D653  16   8   STA $08
13:D655  16   8   LDA #$EA6F
13:D658  16   8   STA $20           ; Vulnerable body shape $06:EA6F.
13:D65A  16   8   LDA #$F3EB
13:D65D  16   8   STA $31           ; Transfer table $06:F3EB.
13:D65F  16   8   TDC
13:D660  16   8   STA $1F1F         ; The owner pointer remains through the hit.
```

### 13:D746

Last refill visit.

```asm
; Source    M   X   Instruction       Interpretation
13:D746   8   8   LDA #$02
13:D748   8   8   STA $3C
13:D74A   8   8   STA $01           ; The fixture skips to the refill completion branch after body setup.
13:D74C   8   8   STZ $02
13:D74E   8   8   STZ $03
13:D750   8   8   LDA #$1E
13:D752   8   8   STA $28           ; Receiver row $1E for body combat.
13:D754   8   8   STA $1F57
13:D757   8   8   JSL $04D1EF
13:D75B   8   8   LDA #$22
13:D75D   8   8   JSL $0084BC       ; The CPU command is suppressed by the supplied $1FB2=1.
13:D761   8   8   RTS
```

### 13:D762

Contact follows action and queue submission.

```asm
; Source    M   X   Instruction       Interpretation
13:D762   8   8   JSL $04D8D5
13:D766   8   8   JSL $02DF64
13:D76A   8   8   LDX $02
13:D76C   8   8   JSR ($D7D0,X)     ; The grounded example uses action zero on its first combat visit. The rising example uses action four.
13:D76F   8   8   JSL $02D636       ; Queue the mutable slot pointer before scanning the pellet.
13:D773   8   8   JSL $04CB74
13:D777   8   8   BMI $13:D799      ; Column zero, one remaining HP. $04:CF5C returns a negative lethal result.
13:D779   8   8   BNE $13:D785
13:D77B   8   8   LDA $27
13:D77D   8   8   BEQ $13:D799      ; The explicit zero-HP fallback is not required for this contact.
13:D77F   8   8   JSL $04CB31
13:D783   8   8   BRA $13:D7B9
```

### 13:D785

Surviving control.

```asm
; Source    M   X   Instruction       Interpretation
13:D785   8   8   LDA #$21
13:D787   8   8   JSL $018000
13:D78B   8   8   LDA #$60
13:D78D   8   8   STA $37           ; The 32-HP body survives with $9F in the HP byte and 96 flash updates.
13:D78F   8   8   LDA #$01
13:D791   8   8   STA $28           ; Temporary row one. The queue reader resolves the first image to $11:E066.
13:D793   8   8   LDA #$0E
13:D795   8   8   TRB $11
13:D797   8   8   BRA $13:D7B9
```

### 13:D799

Lethal control at t=0.

```asm
; Source    M   X   Instruction       Interpretation
13:D799   8   8   LDA #$04
13:D79B   8   8   STA $01
13:D79D   8   8   STZ $02
13:D79F   8   8   STZ $03
13:D7A1   8   8   STZ $3A           ; Reset the death selector. Preserve the airborne gate and the low bits of +$39.
13:D7A3   8   8   STZ $1A           ; Clear the two motion words.
13:D7A5   8   8   STZ $1B
13:D7A7   8   8   STZ $1C
13:D7A9   8   8   STZ $1D
13:D7AB   8   8   LDA #$40
13:D7AD   8   8   STA $1E           ; Acceleration $40 survives into the descent.
13:D7AF   8   8   JSL $04D1CA       ; Request player hold. The fixture consumes $9E on t=1.
13:D7B3   8   8   LDA #$1B
13:D7B5   8   8   JSL $04B967       ; Select script $1B. The queue still points to this body.
13:D7B9   8   8   LDA $01
13:D7BB   8   8   STA $1F54
13:D7BE   8   8   LDA $02
13:D7C0   8   8   STA $1F55
13:D7C3   8   8   LDA $03
13:D7C5   8   8   STA $1F56
13:D7C8   8   8   JSL $04B94A       ; Tick to group $94, image 24, cursor $C682, marker $80 and timer $FE. The packed pointer is $11:E742.
13:D7CC   8   8   JML $04BCA2
```

### 13:D7E5

First action of the grounded example.

```asm
; Source    M   X   Instruction       Interpretation
13:D7E5   8   8   JSL $02E13F
13:D7E9   8   8   LDA #$78
13:D7EB   8   8   STA $39           ; 120 remains in +$39 on lethal contact. It seeds the local modulo-four effect phase.
13:D7ED   8   8   LDA #$02
13:D7EF   8   8   STA $03
13:D7F1   8   8   LDA #$04
13:D7F3   8   8   JSL $04B967       ; This selector is replaced by $1B before final packing.
13:D7F7   8   8   RTS
```

### 13:D924

Separate rising control. Action four, player Y supplied 100 pixels above the body.

```asm
; Source    M   X   Instruction       Interpretation
13:D924   8   8   LDA $0F
13:D926   8   8   BPL $13:D93F
13:D928   8   8   JSR $DC3D
13:D92B   8   8   LDA #$08
13:D92D   8   8   STA $03           ; Movement substep eight.
13:D92F   8   8   LDA #$01
13:D931   8   8   STA $1D
13:D933   8   8   STZ $1C
13:D935   8   8   LDA #$01
13:D937   8   8   STA $2F           ; The actor sets +$2F itself on attack visit 116. This survives the later hit.
13:D939   8   8   LDA #$06
13:D93B   8   8   JSL $04B967
13:D93F   8   8   RTS
```

### 13:D940

Continue the rising attack through visit 134.

```asm
; Source    M   X   Instruction       Interpretation
13:D940   8   8   JSL $02D812       ; The hit visit starts at Y=1150 with upward speed $0300. Movement before contact takes Y to 1147.
13:D944   8   8   JSL $04C0F7
13:D948   8   8   LDA $2B
13:D94A   8   8   BIT #$08          ; Ceiling contact can terminate this step.
13:D94C   8   8   BNE $13:D967
13:D94E   8   8   LDY #$10
13:D950   8   8   JSL $02DAB8       ; A 16-pixel player proximity test can terminate it independently.
13:D954   8   8   BCC $13:D967
13:D956   8   8   REP #$21
13:D958  16   8   LDA $1C
13:D95A  16   8   CMP #$0300
13:D95D  16   8   BEQ $13:D964      ; The observed rise tops out at three pixels per update.
13:D95F  16   8   ADC #$0040
13:D962  16   8   STA $1C
13:D964  16   8   SEP #$20
13:D966   8   8   RTS
```

### 13:DA22

Dedicated death table.

```asm
; Source    M   X   Instruction       Interpretation
13:DA22   8   8   LDX $3A           ; Even byte offsets in +$3A index seven bank-$13 words. Neither the normal room palette task nor its shared burst loop is posted.
13:DA24   8   8   JMP ($DA27,X)
```

### 13:DA35

Gate the setup on floor contact only while +$2F is nonzero.

```asm
; Source    M   X   Instruction       Interpretation
13:DA35   8   8   LDA $2F
13:DA37   8   8   BEQ $13:DA4C      ; A standing hit reaches setup on t=1.
13:DA39   8   8   JSL $02D6F8
13:DA3D   8   8   JSL $04C0F7       ; The rising control falls over actual stage-12 terrain. Bit two first becomes set on t=19, Y=1191.
13:DA41   8   8   LDA $2B
13:DA43   8   8   BIT #$04
13:DA45   8   8   BNE $13:DA4A
13:DA47   8   8   JMP $DB92         ; Submit the body without beginning a palette transition on earlier visits.
```

### 13:DA4A

Set local hold and initialize the white targets.

```asm
; Source    M   X   Instruction       Interpretation
13:DA4A   8   8   STZ $2F           ; Only the gated branch clears this flag.
13:DA4C   8   8   LDA #$3C
13:DA4E   8   8   STA $3B           ; Set a 60-count hold in +$3B. The effect phase is in a different byte.
13:DA50   8   8   LDA #$80
13:DA52   8   8   TSB $1F5F
13:DA55   8   8   LDA $38
13:DA57   8   8   TSB $11
13:DA59   8   8   STZ $1F1F         ; Clear the published boss pointer now, not on the airborne hit.
13:DA5C   8   8   STZ $1F20
13:DA5F   8   8   LDA #$40
13:DA61   8   8   TRB $0A41
13:DA64   8   8   JSL $02E13F
13:DA68   8   8   LDA $11
13:DA6A   8   8   AND #$40
13:DA6C   8   8   EOR #$40
13:DA6E   8   8   ORA $0A41
13:DA71   8   8   STA $0A41         ; Install the opposite facing bit in the player override.
13:DA74   8   8   LDA #$02
13:DA76   8   8   STA $3A
13:DA78   8   8   LDY #$01
13:DA7A   8   8   LDA #$F6
13:DA7C   8   8   JSL $00856D
13:DA80   8   8   JSL $02DFF7       ; Copy $0320..03FF and $0480..04BF into $7F:CB60 and $7F:CCC0.
13:DA84   8   8   REP #$30
13:DA86  16  16   LDX #$00DE
13:DA89  16  16   LDA #$7FFF
13:DA8C  16  16   STA $7FC960,X     ; 112 even word stores set $7F:C960..CA3F to white.
13:DA90  16  16   DEX
13:DA91  16  16   DEX
13:DA92  16  16   BPL $13:DA8C
13:DA94  16  16   LDX #$003E
13:DA97  16  16   STA $7FCAC0,X     ; 32 even word stores set $7F:CAC0..CAFF to white.
13:DA9B  16  16   DEX
13:DA9C  16  16   DEX
13:DA9D  16  16   BPL $13:DA97
13:DA9F  16  16   SEP #$30
13:DAA1   8   8   STZ $1F57         ; $1F57 now holds two completion bits.
13:DAA4   8   8   BRA $13:DACC
```

### 13:DAA6

Spend a local effect phase even when the hold is about to expire.

```asm
; Source    M   X   Instruction       Interpretation
13:DAA6   8   8   JSL $08972A       ; The first visit through this phase is t=2. The first request falls on t=5 and the last on t=313 in the clock-zero, black-palette fixture.
13:DAAA   8   8   LDA $3B
13:DAAC   8   8   BEQ $13:DAB2      ; Test the old count. The subtraction from one to zero does not run a palette update.
13:DAAE   8   8   DEC $3B
13:DAB0   8   8   BRA $13:DACC
```

### 13:DAB2

When both ranges have reported equality, replace the resources.

```asm
; Source    M   X   Instruction       Interpretation
13:DAB2   8   8   LDA $1F57
13:DAB5   8   8   AND #$03
13:DAB7   8   8   CMP #$03
13:DAB9   8   8   BNE $13:DAC8      ; The visit starting with both bits set is t=313, one after the no-write comparison.
13:DABB   8   8   LDA #$04
13:DABD   8   8   STA $3A
13:DABF   8   8   LDA #$11
13:DAC1   8   8   STA $1F18         ; Use set $11 in stage $0C.
13:DAC4   8   8   JML $00B1DC       ; Post $00:B1FC at slot $10. No body submission on this visit.
```

### 13:DAC8

Only the first fade advances the body script while waiting.

```asm
; Source    M   X   Instruction       Interpretation
13:DAC8   8   8   JSL $02E1FD       ; Transitions take place on multiples of eight in the scheduler counter.
13:DACC   8   8   JSL $02D636       ; The original script remains in the queue through t=312.
13:DAD0   8   8   JSL $04B94A
13:DAD4   8   8   JML $04BCA2
```

### 02:E1FD

Palette admission and independent completion flags.

```asm
; Source    M   X   Instruction       Interpretation
02:E1FD   8   8   LDA $09CB         ; Use $09CB. The local smoke phase does not depend on this counter.
02:E200   8   8   AND #$07
02:E202   8   8   BNE $02:E218
02:E204   8   8   LDA $1F57
02:E207   8   8   BIT #$01
02:E209   8   8   BNE $02:E20E
02:E20B   8   8   JSR $E219         ; Bit zero skips the 112-word range when already done.
02:E20E   8   8   LDA $1F57
02:E211   8   8   BIT #$02
02:E213   8   8   BNE $02:E218
02:E215   8   8   JSR $E232         ; Bit one skips the 32-word range independently.
02:E218   8   8   RTL
```

### 02:E219

Lower range, X=$20.

```asm
; Source    M   X   Instruction       Interpretation
02:E219   8   8   REP #$30
02:E21B  16  16   LDA #$0070
02:E21E  16  16   STA $0008
02:E221  16  16   LDX #$0020
02:E224  16  16   JSL $02E016       ; With clock zero and black entries, t=64..304 advances by $0421 every eight visits. The no-write check succeeds on t=312.
02:E228  16  16   SEP #$30
02:E22A   8   8   BCS $02:E231      ; Set C means at least one color differed at entry, even if the step reached the target.
02:E22C   8   8   LDA #$01
02:E22E   8   8   TSB $1F57
02:E231   8   8   RTS
```

### 02:E232

Upper range, X=$180.

```asm
; Source    M   X   Instruction       Interpretation
02:E232   8   8   REP #$30
02:E234  16  16   LDA #$0020
02:E237  16  16   STA $0008
02:E23A  16  16   LDX #$0180
02:E23D  16  16   JSL $02E016       ; The far word $04BE can delay completion by a further eight visits after $1F57 bit zero is set.
02:E241  16  16   SEP #$30
02:E243   8   8   BCS $02:E24A
02:E245   8   8   LDA #$02
02:E247   8   8   TSB $1F57         ; Report completion only on a no-change pass.
02:E24A   8   8   RTS
```

### 13:DAD8

Wait for the new set and prepare the second transition.

```asm
; Source    M   X   Instruction       Interpretation
13:DAD8   8   8   LDA $0040
13:DADB   8   8   BNE $13:DB1F      ; Slot $10 runs for five admissions, t=313..317, including the nested decompression task. No pointer is queued during this phase.
13:DADD   8   8   LDA #$BA
13:DADF   8   8   STA $16           ; Select group $BA and script two on t=318.
13:DAE1   8   8   LDA #$02
13:DAE3   8   8   JSL $04B967
13:DAE7   8   8   REP #$30
13:DAE9  16  16   PHB
13:DAEA  16  16   LDX #$CB60
13:DAED  16  16   LDY #$C960
13:DAF0  16  16   LDA #$00DF
13:DAF3  16  16   MVN $7F,$7F       ; Targets for $0320..03FF come from the saved pre-flash colors.
13:DAF6  16  16   LDX #$0480
13:DAF9  16  16   LDY #$CAC0
13:DAFC  16  16   LDA #$003F
13:DAFF  16  16   MVN $00,$7F       ; The upper targets come from the newly loaded $0480..04BF. They are not the original copy at $7F:CCC0.
13:DB02  16  16   PLB
13:DB03  16  16   SEP #$10
13:DB05  16   8   LDX #$3E
13:DB07  16   8   LDA #$7FFF
13:DB0A  16   8   STA $0480,X       ; Set all 32 live words in that upper range white.
13:DB0D  16   8   DEX
13:DB0E  16   8   DEX
13:DB0F  16   8   BPL $13:DB0A
13:DB11  16   8   SEP #$20
13:DB13   8   8   LDA #$01
13:DB15   8   8   STA $00A1
13:DB18   8   8   STZ $1F57         ; Start a new two-bit completion test.
13:DB1B   8   8   LDA #$06
13:DB1D   8   8   STA $3A
13:DB1F   8   8   RTL
```

### 13:DB20

Completion was already visible at the beginning of this visit.

```asm
; Source    M   X   Instruction       Interpretation
13:DB20   8   8   LDA $1F57
13:DB23   8   8   AND #$03
13:DB25   8   8   CMP #$03
13:DB27   8   8   BNE $13:DB35
13:DB29   8   8   LDA #$1E
13:DB2B   8   8   STA $39           ; Set 30 on t=569. The first decrement is on t=570.
13:DB2D   8   8   LDA #$08
13:DB2F   8   8   STA $3A
13:DB31   8   8   JML $02D636
```

### 13:DB35

Advance the second fade and submit without a script tick.

```asm
; Source    M   X   Instruction       Interpretation
13:DB35   8   8   JSL $02E1FD       ; The first step is t=320. The final changes are at t=560, followed by confirmation at t=568.
13:DB39   8   8   JML $02D636       ; First replacement submission t=319, group $BA, image eight, packed pointer $12:E7D9.
```

### 13:DB3D

Window request t=599.

```asm
; Source    M   X   Instruction       Interpretation
13:DB3D   8   8   DEC $39
13:DB3F   8   8   BNE $13:DB92      ; Zero after decrement takes the request immediately.
13:DB41   8   8   LDA #$0A
13:DB43   8   8   STA $3A
13:DB45   8   8   LDA #$1E
13:DB47   8   8   STA $0008
13:DB4A   8   8   STA $1F56
13:DB4D   8   8   JSL $02FCB1       ; Request $1E. A full small pool skips the window with no retry.
13:DB51   8   8   BRA $13:DB92
```

### 13:DB53

Release on the visit after the window clears its sign bit.

```asm
; Source    M   X   Instruction       Interpretation
13:DB53   8   8   LDA $1F3F
13:DB56   8   8   BMI $13:DB62      ; The worker retires after t=1495 but the window holds bit seven through the actor pass on t=1545.
13:DB58   8   8   LDA #$1E
13:DB5A   8   8   STA $39
13:DB5C   8   8   LDA #$0C
13:DB5E   8   8   STA $3A
13:DB60   8   8   BRA $13:DB86      ; With the bit clear at t=1546 seed 30 and decrement immediately to 29.
```

### 13:DB62

Dialogue animation while waiting.

```asm
; Source    M   X   Instruction       Interpretation
13:DB62   8   8   LDA #$02
13:DB64   8   8   STA $0000
13:DB67   8   8   STA $0001
13:DB6A   8   8   LDA #$01
13:DB6C   8   8   STA $0002
13:DB6F   8   8   JSL $02E24B       ; Supply two copies of script two and speaker one to the change detector.
13:DB73   8   8   LDA $1F50
13:DB76   8   8   CMP $0002
13:DB79   8   8   BNE $13:DB92
13:DB7B   8   8   LDA $1F56
13:DB7E   8   8   BNE $13:DB92
13:DB80   8   8   JSL $04B94A       ; 366 ticks reached this site in the held-input sample. A speaker mismatch or a nonzero $1F56 bypasses it.
13:DB84   8   8   BRA $13:DB92
```

### 02:E24B

Window helper for a waiting text job.

```asm
; Source    M   X   Instruction       Interpretation
02:E24B   8   8   LDA $0060
02:E24E   8   8   CMP #$02          ; Require slot state two.
02:E250   8   8   BNE $02:E27A
02:E252   8   8   LDA $1F50
02:E255   8   8   CMP $0002         ; Require the supplied speaker.
02:E258   8   8   BNE $02:E27A
02:E25A   8   8   LDA $1F51
02:E25D   8   8   CMP $1F56
02:E260   8   8   BEQ $02:E27A      ; A repeated byte does not restart the script.
02:E262   8   8   TAX
02:E263   8   8   LDA $1F56
02:E266   8   8   BNE $02:E270
02:E268   8   8   STX $1F56
02:E26B   8   8   LDA $0000
02:E26E   8   8   BRA $02:E276
```

### 02:E270

Write changed phase.

```asm
; Source    M   X   Instruction       Interpretation
02:E270   8   8   STX $1F56         ; Install the selected script only after a change.
02:E273   8   8   LDA $0001
02:E276   8   8   JML $04B967
```

### 13:DB86

Report the stage result but retain the submitted body.

```asm
; Source    M   X   Instruction       Interpretation
13:DB86   8   8   DEC $39
13:DB88   8   8   BNE $13:DB92
13:DB8A   8   8   LDA #$03
13:DB8C   8   8   STA $1FAF         ; Write three to the fortress field on t=1575.
13:DB8F   8   8   INC $1F36         ; Increment the player victory signal when the countdown reaches zero.
13:DB92   8   8   JML $02D636       ; The owner is still active on the result pass. The next player visit requests $1A and the following one runs $04:9D12.
```

### 02:DF8A

First successful local trail request.

```asm
; Source    M   X   Instruction       Interpretation
02:DF8A   8   8   REP #$10
02:DF8C   8  16   JSL $02D859       ; Search the small pool with word X.
02:DF90   8  16   BNE $02:DFF4
02:DF92   8  16   INC $0000,X       ; In this setup the first request occupies $1818.
02:DF95   8  16   LDA #$10
02:DF97   8  16   STA $000A,X       ; ID $10.
02:DF9A   8  16   LDA #$01
02:DF9C   8  16   STA $0001,X
02:DF9F   8  16   LDA #$10
02:DFA1   8  16   STA $0002,X       ; Preselect dispatch offset $10 with +$01 already one.
02:DFA4   8  16   STZ $0003,X
02:DFA7   8  16   LDA #$24
02:DFA9   8  16   STA $0011,X
02:DFAC   8  16   LDA #$17
02:DFAE   8  16   STA $0016,X
02:DFB1   8  16   LDA #$02
02:DFB3   8  16   STA $0012,X
02:DFB6   8  16   STZ $0018,X
02:DFB9   8  16   LDA $11
02:DFBB   8  16   BIT #$40
02:DFBD   8  16   REP #$20
02:DFBF  16  16   BEQ $02:DFCA
```

### 02:F263

Trail dispatch.

```asm
; Source    M   X   Instruction       Interpretation
02:F263   8   8   LDA $01           ; The preinitialized slot skips the general initialization branch.
02:F265   8   8   BNE $02:F2A7
```

### 02:F2A7

Effect selector.

```asm
; Source    M   X   Instruction       Interpretation
02:F2A7   8   8   LDX $02           ; Offset $10 selects $02:F35B at $02:F2BC.
02:F2A9   8   8   JMP ($F2AC,X)
```

### 02:F35B

Test the previous marker before ticking.

```asm
; Source    M   X   Instruction       Interpretation
02:F35B   8   8   LDA $0F           ; Release on visit 25 of the first request. The terminal marker was already drawn on the previous visit.
02:F35D   8   8   BPL $02:F363
02:F35F   8   8   JML $02D928
```

### 02:F363

Tick, move and queue.

```asm
; Source    M   X   Instruction       Interpretation
02:F363   8   8   JSL $04B94A       ; The first request emits image indices 3,4,5,6,7,31 for 5,5,5,3,3,3 visits.
02:F367   8   8   JSL $02D78E       ; Subtract 192 subpixels from Y each visit. Age one occurs in the same pass as the request.
02:F36B   8   8   JML $02D636       ; Submit through the $0780 queue even when the tick just set the terminal marker.
```

## Sources

- `docs/parity/native-code/x3/x3-actor-48.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-buster-hit.md`
- `docs/parity/native-code/x3/x3-shared-08972a.md`
- `docs/parity/native-code/x3/x3-shared-02dff7.md`
- `docs/parity/native-code/x3/x3-service-02e016.md`
- `docs/parity/native-code/x3/x3-service-04c0f7.md`
- `docs/parity/native-code/x3/x3-pool-f527-2a.md`
- `docs/parity/native-code/x3/x3-shared-00e66f.md`
- `docs/parity/native-code/x3/x3-service-00b1dc.md`
- `docs/parity/native-code/x3/x3-service-03cde0.md`
- `docs/parity/native-code/x3/x3-boss-victory.md`
- `docs/bosses/X3.md`
- `XSharp.Bosses.X3/Module.cs`

## Open questions

- Regression. Run test_x3_doppler_defeat on X3 USA. The body fixture supplies stage 12, camera (2560,1024), one HP and a centered normal pellet. It skips the opening dialogue to the last refill tick. The separate rising control enters action four and runs 133 visits before supplying the hit. There the first request moves to t=23, after landing on t=19. Prior test_x3_banks08_3f coverage checks the trail helper in isolation.
- CPU alignment. With both counters zero at the grounded hit and the tested colors initially zero, the first and last trail requests are t=5 and 313. The actor draws through t=312, then again from t=319. One task admission per scan gives resource set $11 at t=313..317. The second transition changes colors through t=560 and confirms on t=568. Other initial colors, counter phases or worker stalls can move these bounds.
- A separate window affects $0300..031F at t=601 and restores that row at t=1546. Held mapped $80 gives 806 admissions t=690..1495. The CPU signal t=1575 is followed by player request t=1576 and dispatch t=1577. In the supplied full-pool tail a failed t=599 window request is never retried and the result instead appears at t=629. Test actual in-room palette contents, input pacing, scanline output and the fate of the retained owner separately.
- XSharp. docs/bosses/X3.md and the checked X3 boss module have no bound $48 encounter. This route needs a resource replacement, an independently timed local effect pool and a dialogue-dependent handoff. It does not post the standard Maverick burst worker. Compare the replacement pointer and confirmation visits before assigning the shared defeat controller.

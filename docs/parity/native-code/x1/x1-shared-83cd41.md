# X1 — Stationary $10/$0B effect before landing dust or on a boarding marker

X1 USA v1.0, $83:CD41 at headerless file offset $01CD41. Seven local calls allocate a stationary effect at the owner's integer position. Armor Soldier and Ride Armor boarding use a nonterminal odd script marker. Five landing paths call $83:CD41 before $83:CD6C, so the stationary effect wins the last free slot and precedes the material checks. Only successful dust allocations consume random draws. A muddy landing can still issue the stationary effect. Each helper leaves D and DBR unchanged.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$03 | 1 | Entry latch or passenger substep. Boarding can request on multiple scripted visits. | `83:C7B0`, `83:CA7D`, `83:D63B`, `83:D66F` |
| Actor direct page | +$05 | 2 | Owner integer X. | `83:CD5D`, `83:CDA6` |
| Actor direct page | +$08 | 2 | Owner integer Y. | `83:CD62`, `83:CD89` |
| Actor direct page | +$0F | 1 | Boarding script marker with sign as termination and bit zero as request. | `83:C7C2`, `83:C7CB`, `83:84EE`, `83:84FF` |
| Actor direct page | +$11 | 1 | Presentation flags. | `83:CD4F` |
| Actor direct page | +$29 | 2 | Probe offsets. X zero and Y 34 then 16 if needed. | `83:CDEA`, `83:CDEE`, `83:CDFA` |
| Actor direct page | +$2B | 1 | Floor bit 2 gates the passenger landing. | `83:D667`, `83:D669` |
| Actor direct page | +$33 | 1 | Additional direction mask. | `83:C7BA`, `83:CD51` |
| Small effect at $1928 + $20*n | +$00 | 2 | Occupancy then first-visit latch. | `83:CD47`, `83:CD7C`, `82:EDA2` |
| Small effect at $1928 + $20*n | +$05 | 2 | Integer X with prior fractional byte retained. | `83:CD5F`, `83:CDA8` |
| Small effect at $1928 + $20*n | +$08 | 2 | Integer Y. Stationary at owner Y, dust at Y plus 32. | `83:CD64`, `83:CD8E` |
| Small effect at $1928 + $20*n | +$0A | 2 | ID and subtype, $10/$0B or $09/$00. | `83:CD4C`, `83:CD58`, `83:CD81`, `83:CD84` |
| Small effect at $1928 + $20*n | +$11 | 1 | Copied flags, then high mask and new resource nibble for $10. | `83:CD53`, `82:EDB7`, `82:EDBF` |
| DBR $86 | $DD4D | 4 | Resource, group, selector and fourth descriptor byte for subtype $0B. | `82:EDA9`, `82:EDC6`, `82:EDCB`, `82:EDC1` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `83:C7CF` | `41 CD` | `83` | `83:CD41` | `83:C7CE` | Stationary effect. |
| `83:CA92` | `41 CD` | `83` | `83:CD41` | `83:CA91` | Stationary effect. |
| `83:82F4` | `41 CD` | `83` | `83:CD41` | `83:82F3` | Stationary effect. |
| `83:8503` | `41 CD` | `83` | `83:CD41` | `83:8502` | Stationary effect. |
| `83:D3AC` | `41 CD` | `83` | `83:CD41` | `83:D3AB` | Stationary effect. |
| `83:D682` | `41 CD` | `83` | `83:CD41` | `83:D681` | Stationary effect. |
| `83:EC17` | `41 CD` | `83` | `83:CD41` | `83:EC16` | Stationary effect. |
| `83:CA95` | `6C CD` | `83` | `83:CD6C` | `83:CA94` | Dust pair. |
| `83:82F7` | `6C CD` | `83` | `83:CD6C` | `83:82F6` | Dust pair. |
| `83:D3AF` | `6C CD` | `83` | `83:CD6C` | `83:D3AE` | Dust pair. |
| `83:D685` | `6C CD` | `83` | `83:CD6C` | `83:D684` | Dust pair. |
| `83:EC1A` | `6C CD` | `83` | `83:CD6C` | `83:EC19` | Dust pair. |
| `83:C6D4` | `B0 C7` | `83` | `83:C7B0` | `83:C669` | Program-bank handler word. |
| `83:C6E8` | `79 CA` | `83` | `83:CA79` | `83:C669` | Program-bank handler word. |
| `83:8119` | `D9 82` | `83` | `83:82D9` | `83:80E3` | Program-bank handler word. |
| `83:8123` | `DD 84` | `83` | `83:84DD` | `83:80E3` | Program-bank handler word. |
| `83:D052` | `95 D3` | `83` | `83:D395` | `83:CFB6` | Program-bank handler word. |
| `83:D060` | `3B D6` | `83` | `83:D63B` | `83:CFB6` | Program-bank handler word. |
| `83:D642` | `67 D6` | `83` | `83:D667` | `83:D63D` | Program-bank handler word. |
| `83:E8D8` | `00 EC` | `83` | `83:EC00` | `83:E868` | Program-bank handler word. |
| `82:EDD7` | `DF ED` | `82` | `82:EDDF` | `82:EDD4` | Program-bank handler word. |
| `83:CD42` | `D3 82 82` | encoded | `82:82D3` | `83:CD41` | Stationary allocation. |
| `83:CD6D` | `EA CD` | `83` | `83:CDEA` | `83:CD6C` | Dust material gate. |
| `83:CD77` | `D3 82 82` | encoded | `82:82D3` | `83:CD76` | Dust allocation. |
| `83:CD92` | `86 90 84` | encoded | `84:9086` | `83:CD91` | Dust offset draw. |
| `83:CDF1` | `A0 90 84` | encoded | `84:90A0` | `83:CDF0` | Lower probe. |
| `83:CDFD` | `A0 90 84` | encoded | `84:90A0` | `83:CDFC` | Upper probe. |
| `83:D67E` | `3C A3 84` | encoded | `84:A33C` | `83:D67D` | Shake request. |
| `83:CA8C` | `A2 88 80` | encoded | `80:88A2` | `83:CA8B` | Positional pair. |
| `83:82FC` | `CD 88 80` | encoded | `80:88CD` | `83:82FB` | Nonpositional request. |
| `82:EDCF` | `07 8F 84` | encoded | `84:8F07` | `82:EDCE` | Child animation setup. |
| `82:EDE4` | `98 83 82` | encoded | `82:8398` | `82:EDE3` | Child release. |
| `82:EDAA` | `21 DD` | `86` | `86:DD21` | `82:EDA9` | Descriptor base before adding Y = $2C. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 83:C667

Armor Soldier action dispatch with M8/X8, D on the soldier and normal DBR $86.

```asm
; Source    M   X   Instruction       Interpretation
83:C667   8   8   LDX $02
83:C669   8   8   JSR ($C6D0,X)     ; Actions four and $18 select the two assigned paths.
```

### 83:C7B0

Soldier action four, boarding.

```asm
; Source    M   X   Instruction       Interpretation
83:C7B0   8   8   LDX $03
83:C7B2   8   8   BNE $83:C7C2      ; A later visit bypasses the direction flip and selector setup.
83:C7B4   8   8   INC $03
83:C7B6   8   8   LDA $33
83:C7B8   8   8   EOR #$40
83:C7BA   8   8   STA $33           ; Flip direction bit 6 before the first effect can inherit it.
83:C7BC   8   8   LDA #$09
83:C7BE   8   8   JSL $848F07       ; Select animation nine.
83:C7C2   8   8   LDA $0F
83:C7C4   8   8   BPL $83:C7CB      ; Only nonnegative markers can test bit zero.
83:C7C6   8   8   LDA #$06
83:C7C8   8   8   JMP $86F1         ; A terminal marker changes the action, even when bit zero is set.
```

### 83:C7CB

Active boarding script.

```asm
; Source    M   X   Instruction       Interpretation
83:C7CB   8   8   LSR A             ; Move marker bit zero into C.
83:C7CC   8   8   BCC $83:C7D1
83:C7CE   8   8   JSR $CD41         ; Odd markers including $41 request one effect. No dust pass.
83:C7D1   8   8   JSL $848EEA       ; Advance the animation after the decision.
83:C7D5   8   8   RTS
```

### 83:CA79

Soldier action $18, landing.

```asm
; Source    M   X   Instruction       Interpretation
83:CA79   8   8   LDX $03
83:CA7B   8   8   BNE $83:CA9D      ; Only the first visit issues the effects.
83:CA7D   8   8   INC $03           ; Set the latch before either allocation.
83:CA7F   8   8   LDX #$02
83:CA81   8   8   LDY #$01
83:CA83   8   8   LDA #$0A
83:CA85   8   8   JSL $84A33C       ; Request vertical shake with A = 10, X = 2, Y = 1.
83:CA89   8   8   LDA #$39
83:CA8B   8   8   JSL $8088A2       ; Positional command $39 before either effect helper.
83:CA8F   8   8   STZ $2F           ; Clear the airborne flag.
83:CA91   8   8   JSR $CD41         ; First claim for $10/$0B.
83:CA94   8   8   JSR $CD6C         ; Then try up to two $09/$00 children regardless of the preceding result.
83:CA97   8   8   LDA #$04
83:CA99   8   8   JSL $848F07       ; Select animation four.
```

### 83:80E1

Fixed Ride Armor action dispatch, D = $0E18.

```asm
; Source    M   X   Instruction       Interpretation
83:80E1   8   8   LDX $02
83:80E3   8   8   JSR ($810F,X)     ; Offsets $0A and $14.
```

### 83:82D9

Vehicle landing.

```asm
; Source    M   X   Instruction       Interpretation
83:82D9   8   8   LDX $03
83:82DB   8   8   BNE $83:830E      ; A repeat visit bypasses the burst.
83:82DD   8   8   INC $03
83:82DF   8   8   STZ $2F
83:82E1   8   8   LDA #$78
83:82E3   8   8   STA $34
83:82E5   8   8   LDA #$01
83:82E7   8   8   STA $35
83:82E9   8   8   LDX #$02
83:82EB   8   8   LDY #$01
83:82ED   8   8   LDA #$0A
83:82EF   8   8   JSL $84A33C       ; Shake before the allocation pair.
83:82F3   8   8   JSR $CD41         ; Request the stationary child first.
83:82F6   8   8   JSR $CD6C         ; Try dust next.
83:82F9   8   8   LDA #$39
83:82FB   8   8   JSL $8088CD       ; This caller queues $39 after the effects via the nonpositional entry.
```

### 83:84DD

Vehicle boarding.

```asm
; Source    M   X   Instruction       Interpretation
83:84DD   8   8   LDX $03
83:84DF   8   8   BNE $83:84EE
83:84E1   8   8   INC $03
83:84E3   8   8   LDA #$09
83:84E5   8   8   JSR $86EA
83:84E8   8   8   LDA #$09
83:84EA   8   8   JSL $848F07       ; Initialize selector nine on entry.
83:84EE   8   8   LDA $0F
83:84F0   8   8   BPL $83:84FF      ; Nonnegative markers reach the same low-bit test.
83:84F2   8   8   LDA $26
83:84F4   8   8   BNE $83:84F8
83:84F6   8   8   STZ $30
83:84F8   8   8   LDA #$02
83:84FA   8   8   STA $02           ; Terminal markers instead select action two.
83:84FC   8   8   STZ $03
83:84FE   8   8   RTS
```

### 83:84FF

Vehicle active boarding marker.

```asm
; Source    M   X   Instruction       Interpretation
83:84FF   8   8   LSR A
83:8500   8   8   BCC $83:8505      ; Even values skip the stationary effect.
83:8502   8   8   JSR $CD41         ; Odd values call once before advancing animation.
83:8505   8   8   JSL $848EEA
83:8509   8   8   RTS
```

### 83:CFB4

Passenger action dispatch.

```asm
; Source    M   X   Instruction       Interpretation
83:CFB4   8   8   LDX $02
83:CFB6   8   8   JSR ($D03C,X)     ; Two distinct actions reach the pair.
```

### 83:D395

Passenger action $16.

```asm
; Source    M   X   Instruction       Interpretation
83:D395   8   8   LDX $03
83:D397   8   8   BNE $83:D3B7      ; The nonzero latch skips the requests.
83:D399   8   8   INC $03
83:D39B   8   8   LDX #$02
83:D39D   8   8   LDY #$01
83:D39F   8   8   LDA #$0A
83:D3A1   8   8   JSL $84A33C
83:D3A5   8   8   LDA #$39
83:D3A7   8   8   JSL $8088A2       ; Command $39 follows shake.
83:D3AB   8   8   JSR $CD41         ; Stationary effect before the dust pair.
83:D3AE   8   8   JSR $CD6C
83:D3B1   8   8   LDA #$04
83:D3B3   8   8   JSL $848F07
```

### 83:D63B

Passenger action $24.

```asm
; Source    M   X   Instruction       Interpretation
83:D63B   8   8   LDX $03
83:D63D   8   8   JMP ($D640,X)     ; Substep two checks for floor contact.
```

### 83:D667

Floor catch on the Intro passenger path.

```asm
; Source    M   X   Instruction       Interpretation
83:D667   8   8   LDA $2B
83:D669   8   8   BIT #$04
83:D66B   8   8   BEQ $83:D68E      ; No floor defers the requests.
83:D66D   8   8   LDA #$04
83:D66F   8   8   STA $03           ; Switch to step four first.
83:D671   8   8   LDA #$39
83:D673   8   8   JSL $8088A2       ; Command $39 precedes shake on this path.
83:D677   8   8   LDX #$02
83:D679   8   8   LDY #$01
83:D67B   8   8   LDA #$0A
83:D67D   8   8   JSL $84A33C       ; X1 USA v1.0 shake service at $84:A33C.
83:D681   8   8   JSR $CD41         ; Request the stationary effect before dust.
83:D684   8   8   JSR $CD6C
83:D687   8   8   LDA #$04
83:D689   8   8   JSL $848F07
83:D68D   8   8   RTS
```

### 83:E866

Actor $67 action dispatch in x1-actor-64.

```asm
; Source    M   X   Instruction       Interpretation
83:E866   8   8   LDX $02
83:E868   8   8   JSR ($E8C6,X)     ; Offset $12 selects the other landing.
```

### 83:EC00

Actor $67 first landing visit.

```asm
; Source    M   X   Instruction       Interpretation
83:EC00   8   8   LDX $03
83:EC02   8   8   BNE $83:EC22      ; Skip the burst on later visits.
83:EC04   8   8   INC $03
83:EC06   8   8   LDX #$02
83:EC08   8   8   LDY #$01
83:EC0A   8   8   LDA #$0A
83:EC0C   8   8   JSL $84A33C
83:EC10   8   8   LDA #$39
83:EC12   8   8   JSL $8088A2       ; Command $39 after shake.
83:EC16   8   8   JSR $CD41         ; Repeat the same allocation order.
83:EC19   8   8   JSR $CD6C
83:EC1C   8   8   LDA #$04
83:EC1E   8   8   JSL $848F07
```

### 83:CD41

Local entry with byte A and indices. No incoming flag or register value selects the allocation path.

```asm
; Source    M   X   Instruction       Interpretation
83:CD41   8   8   JSL $8282D3       ; Long search for the first zero word at $1928 + $20*n, n = 0..30. Returns M8/X16 with Z set on success.
```

### 83:CD45

Allocate the stationary effect. Absolute indexed writes use the low WRAM mirror in DBR $86.

```asm
; Source    M   X   Instruction       Interpretation
83:CD45   8  16   BNE $83:CD69      ; A full pool leaves A low = 1, C set, N/Z/V clear and X = $1D08. No effect writes.
83:CD47   8  16   INC $0000,X       ; Set status one. Initialization latch +$01 is already zero.
83:CD4A   8  16   LDA #$10
83:CD4C   8  16   STA $000A,X       ; ID $10 uses the common $82:ED9E controller.
83:CD4F   8  16   LDA $11
83:CD51   8  16   ORA $33
83:CD53   8  16   STA $0011,X       ; OR all owner flags +$11 and +$33 before the controller masks them.
83:CD56   8  16   LDA #$0B
83:CD58   8  16   STA $000B,X       ; Subtype $0B selects the stationary descriptor.
83:CD5B   8  16   REP #$20
83:CD5D  16  16   LDA $05
83:CD5F  16  16   STA $0005,X       ; Copy only integer X. Retain the child's prior fraction.
83:CD62  16  16   LDA $08
83:CD64  16  16   STA $0008,X       ; Copy only integer Y. No velocity, parent pointer or lifetime write.
83:CD67  16  16   SEP #$20          ; Success returns integer Y in B:A with N/Z from that word. C/V survive for slot zero, otherwise both clear from the search.
83:CD69   8  16   SEP #$10          ; Both exits restore byte indices. X low is the slot low byte or $08 on failure. Y low is unchanged.
83:CD6B   8   8   RTS               ; No random draw. The callers ignore register results.
```

### 83:CD6C

Companion dust request. Its separate admission and RNG costs matter when only one or two slots remain.

```asm
; Source    M   X   Instruction       Interpretation
83:CD6C   8   8   JSR $CDEA         ; See x1-actor-armor-soldier for the original two-point test.
83:CD6F   8   8   BEQ $83:CDB2      ; Material $11 at either point returns immediately with equality still set.
83:CD71   8   8   REP #$10
83:CD73   8  16   LDY #$0001        ; Otherwise try the right child with word Y = 1, then the left with Y = 0.
83:CD76   8  16   JSL $8282D3
83:CD7A   8  16   BNE $83:CDB0      ; First failure terminates with C set and A low = 1. There is no draw for a failed claim.
83:CD7C   8  16   INC $0000,X
83:CD7F   8  16   LDA #$09
83:CD81   8  16   STA $000A,X       ; Choose $09/$00.
83:CD84   8  16   STZ $000B,X
83:CD87   8  16   REP #$21          ; Widen A and explicitly clear carry.
83:CD89  16  16   LDA $08
83:CD8B  16  16   ADC #$0020
83:CD8E  16  16   STA $0008,X       ; Both children start at owner Y plus 32.
83:CD91  16  16   JSL $849086       ; One independent draw per child.
83:CD95  16  16   AND #$0007
83:CD98  16  16   CLC
83:CD99  16  16   ADC #$0008        ; Magnitude = 8 + (draw & 7).
83:CD9C  16  16   CPY #$0001
83:CD9F  16  16   BEQ $83:CDA5      ; First iteration keeps the positive offset.
83:CDA1  16  16   EOR #$FFFF
83:CDA4  16  16   INC A             ; Second iteration takes the negative offset.
83:CDA5  16  16   CLC
83:CDA6  16  16   ADC $05
83:CDA8  16  16   STA $0005,X       ; Store the wrapping word sum at child integer X.
83:CDAB  16  16   SEP #$20
83:CDAD   8  16   DEY
83:CDAE   8  16   BPL $83:CD76      ; Negative Y ends the completed pair. N set, Z clear, C/V from the last X addition.
83:CDB0   8  16   SEP #$10          ; Restore byte indices after a completed or interrupted pair.
83:CDB2   8   8   RTS               ; On full success Y = $FF, X low from the last slot and B:A = its integer X.
```

### 83:CDEA

Material gate shared with dash and recoil.

```asm
; Source    M   X   Instruction       Interpretation
83:CDEA   8   8   STZ $29           ; Sample at owner X.
83:CDEC   8   8   LDA #$22
83:CDEE   8   8   STA $2A           ; First sample at Y plus 34.
83:CDF0   8   8   JSL $8490A0
83:CDF4   8   8   CMP #$11
83:CDF6   8   8   BEQ $83:CE02      ; Short-circuit on $11, leaving +$2A = 34.
83:CDF8   8   8   LDA #$10
83:CDFA   8   8   STA $2A           ; Second sample at Y plus 16.
83:CDFC   8   8   JSL $8490A0
83:CE00   8   8   CMP #$11          ; Return the second comparison's Z flag.
83:CE02   8   8   RTS
```

### 82:ED9E

Common child setup with D on the new record. See x1-actor-64 for the broader effect lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
82:ED9E   8   8   LDA $01
82:EDA0   8   8   BNE $82:EDD2
82:EDA2   8   8   INC $01           ; Claim the initialization latch.
82:EDA4   8   8   LDA $0B
82:EDA6   8   8   ASL A
82:EDA7   8   8   ASL A
82:EDA8   8   8   TAY               ; Y = $0B times four = $2C.
82:EDA9   8   8   LDA $DD21,Y       ; DBR $86 row $DD4D starts with resource key $49.
82:EDAC   8   8   TAX
82:EDAD   8   8   LDA $7F8200,X
82:EDB1   8   8   STA $18
82:EDB3   8   8   LDA $11
82:EDB5   8   8   AND #$70          ; Keep only bits 4..6 of the copied flags.
82:EDB7   8   8   STA $11
82:EDB9   8   8   LDA $7F8300,X
82:EDBD   8   8   AND #$0F
82:EDBF   8   8   TSB $11           ; Merge the low nibble from $7F:8349.
82:EDC1   8   8   LDA $DD24,Y       ; Fourth byte zero.
82:EDC4   8   8   STA $12
82:EDC6   8   8   LDA $DD22,Y       ; Group $4A.
82:EDC9   8   8   STA $16
82:EDCB   8   8   LDA $DD23,Y       ; Selector $0B.
82:EDCE   8   8   JML $848F07       ; Initialize animation and return to the effect dispatcher.
```

### 82:EDD2

Subsequent visits.

```asm
; Source    M   X   Instruction       Interpretation
82:EDD2   8   8   LDX $02
82:EDD4   8   8   JMP ($EDD7,X)     ; With the normal cleared +$02, use offset zero.
```

### 82:EDDF

Stationary child.

```asm
; Source    M   X   Instruction       Interpretation
82:EDDF   8   8   LDA $0F
82:EDE1   8   8   BPL $82:EDE7      ; Nonnegative marker continues to animation.
82:EDE3   8   8   JML $828398       ; Negative marker releases the effect.
```

### 82:EDE7

Marker still active.

```asm
; Source    M   X   Instruction       Interpretation
82:EDE7   8   8   JSL $848EEA       ; Advance the script without integrating the position.
82:EDEB   8   8   LDA $0B
82:EDED   8   8   CMP #$1D
82:EDEF   8   8   BEQ $82:EDF5
82:EDF1   8   8   JML $8280B4       ; Subtype $0B uses the ordinary visibility test.
```

## Sources

- `docs/parity/native-code/x1/x1-actor-armor-soldier.md`
- `docs/parity/native-code/x1/x1-ride-armor.md`
- `docs/parity/native-code/x1/x1-actor-scrap.md`
- `docs/parity/native-code/x1/x1-actor-64.md`
- `docs/parity/native-code/x1/x1-actor-batton-bone.md`
- `docs/parity/native-code/x1/x1-shared-84b791.md`
- `docs/parity/native-code/x1/x1-terrain-slopes.md`
- `docs/parity/penguin-stage-ride-armor/README.md`
- `docs/parity/x1-intro/README.md`
- `XSharp.Enemies.X1/Enemies/Functional/ArmorSoldier.cs`
- `XSharp.Enemies.X1/Enemies/Functional/IntroArmorEffects.cs`
- `XSharp.Enemies.X1/Enemies/Functional/RoadAttackerCarrier.cs`
- `XSharp.Objects.X1/RideArmor.cs`
- `XSharp.Objects.X1/RideArmorControl.cs`
- `tools/parity/test_x1_shared_queue.py`

## Open questions

- Regression case. With one free slot and dry terrain, land once and expect $10/$0B only and no draw. Two free slots permit the right puff and one draw. With three slots, either material $11 suppresses both puffs without suppressing $10. Boarding markers $00, $01, $41 and $81 admit only the middle two.
- RoadAttackerCarrier calls EmitArmorTrail(false) before RideArmorDust.EmitPair. That trail uses original-slot mode and selector 11. The reviewed playable RideArmor landing calls EmitPair without that preceding claim. With one free slot the difference can shift both effect identity and the next random value. ArmorSoldier's landing case issues $39 without the same pair of helpers.
- The Intro capture in x1-intro uses USA Rev 1. Verify marker duration, retained fractions, slot scheduling and on-screen lifetime in USA v1.0. The five landing paths differ in order around shake and sound, and their exact timing should be compared separately.

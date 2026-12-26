# X3 — Vile's two armor handoffs, finishing hit and three pilot outcomes

$05:A398 (headerless file offset $02A398). test_x3_vile_defeat.py follows the links between the static x3-actor-49, x3-actor-61, x3-actor-63 and x3-doppler-route listings. It resolves the same-pass rider update, two distinct resource waits, the finishing latch inherited from a parent pointer and the actual portal or player release. Only the measured junctions are annotated here. The clock restarts at zero for each controlled lethal hit. Count enemy passes with the stated scheduler admissions. There is no screen or encounter-wide timing claim.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Enemy | +$01 | 1 | Armor phase four, rider phase four or pilot outcome phase four according to ID and subtype. | `07:95EC`, `05:A35A`, `05:AC9F`, `05:A572` |
| Rider | +$02 | 1 | Even offset $00..$0A. Vehicle movement and rider movement advance in separate records. | `05:A387`, `05:A3B8`, `05:A3D3`, `05:A409`, `05:A42C` |
| Armor or rider | +$39 | 1 | Wreck lifetime, wait or withdrawal speed. Each owner writes its own byte. | `07:95F6`, `07:96D2`, `05:AF21`, `05:AFE4`, `05:A8E5`, `05:A916`, `05:A9D2` |
| Rider | +$2B | 1 | Side bit zero, floor bit two. Both set on the measured landing. | `05:A3CB`, `05:A8D2` |
| Second armor | +$3B | 1 | Even offset $00..$08 into the five-step dismantling table. | `05:ACA5`, `05:AEF0`, `05:AF2E`, `05:AF6C`, `05:AFCA`, `05:AFE8` |
| Rider | +$3C | 2 | Parent record address. Its low byte later selects the defeat path. | `07:9772`, `05:A338`, `05:A56A`, `05:A56E`, `05:A895` |
| Pilot | +$3A | 1 | Byte offset into one of two seven-word tables, reset before the initial outcome visit. | `05:A578`, `05:A8A0`, `05:A8A5`, `05:A908`, `05:A912`, `05:A96A`, `05:A983`, `05:AA18` |
| Pilot | +$3B | 2 | Withdrawal distance. Its high byte reuses the low byte of the old parent pointer. | `05:A9B7`, `05:A9DF`, `05:A9E1`, `05:A9ED` |
| Shared WRAM | $1F1F | 2 | Encounter owner. Updated to the pilot slot at refill and cleared on ground setup. | `05:A4C8`, `05:A8EB`, `05:A8EE` |
| Shared WRAM | $1F57 | 1 | Both low bits required at each color gate. Pilot initialization replaces them with the receiver row. | `05:AF51`, `05:AF61`, `05:AFCC`, `05:AFD9`, `05:A49A` |
| Shared WRAM | $1FD8 | 1 | Fortress destruction bit four precedes the gate bit five. Neither is altered on stage $0E. | `05:A965`, `05:AA0B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:9515` | `5C 97` | `07` | `07:975C` | `07:9514` | Allocate one rider. |
| `07:975F` | `A7 D8 02` | encoded | `02:D8A7` | `07:975E` | Search main headers. |
| `07:96F6` | `FB D6 04` | encoded | `04:D6FB` | `07:96F5` | Request wreck smoke. |
| `05:A3C8` | `F7 C0 04` | encoded | `04:C0F7` | `05:A3C7` | Determine side and floor contacts. |
| `05:A434` | `DC B1 00` | encoded | `00:B1DC` | `05:A433` | Admit stage-nine set seven. |
| `05:AF31` | `F7 DF 02` | encoded | `02:DFF7` | `05:AF30` | Preserve original color ranges. |
| `05:AF74` | `DC B1 00` | encoded | `00:B1DC` | `05:AF73` | Start set eight. |
| `05:AF78` | `FD E1 02` | encoded | `02:E1FD` | `05:AF77` | Advance toward white. |
| `05:AFEF` | `FD E1 02` | encoded | `02:E1FD` | `05:AFEE` | Advance toward saved and replacement rows. |
| `05:A52E` | `74 CB 04` | encoded | `04:CB74` | `05:A52D` | Read the weapon result. |
| `05:A5A0` | `36 D6 02` | encoded | `02:D636` | `05:A59F` | Submit the pilot before script advance. |
| `05:A933` | `B1 FC 02` | encoded | `02:FCB1` | `05:A932` | Attempt the farewell window. |
| `05:A979` | `C9 E1 3F` | encoded | `3F:E1C9` | `05:A978` | Drive the long worker. |
| `05:A9AA` | `4A 80 01` | encoded | `01:804A` | `05:A9A9` | Load one row on fortress destruction. |
| `05:AA07` | `D1 AA` | `05` | `05:AAD1` | `05:AA06` | Open the gate. |
| `05:AA20` | `DC B1 00` | encoded | `00:B1DC` | `05:AA1F` | Admit set three. |
| `05:AA30` | `EF D1 04` | encoded | `04:D1EF` | `05:AA2F` | Restore player control in the fortress. |
| `05:A38C` | `98 A3` | `05` | `05:A398` | `05:A389` | Launch. |
| `05:A38E` | `C3 A3` | `05` | `05:A3C3` | `05:A389` | Integrate and collide. |
| `05:A390` | `DE A3` | `05` | `05:A3DE` | `05:A389` | Wait for the sign. |
| `05:A392` | `F2 A3` | `05` | `05:A3F2` | `05:A389` | Change to group $76. |
| `05:A394` | `26 A4` | `05` | `05:A426` | `05:A389` | Delay and post. |
| `05:A396` | `3B A4` | `05` | `05:A43B` | `05:A389` | Install subtype two. |
| `05:AEF5` | `FF AE` | `05` | `05:AEFF` | `05:AEF2` | Ground wait. |
| `05:AEF7` | `56 AF` | `05` | `05:AF56` | `05:AEF2` | First color pair. |
| `05:AEF9` | `87 AF` | `05` | `05:AF87` | `05:AEF2` | Wait for set eight. |
| `05:AEFB` | `D9 AF` | `05` | `05:AFD9` | `05:AEF2` | Second color pair. |
| `05:AEFD` | `F6 AF` | `05` | `05:AFF6` | `05:AEF2` | Final hold and ID change. |
| `05:A8AA` | `C6 A8` | `05` | `05:A8C6` | `05:A8A2` | Ground lock. |
| `05:A8AC` | `0C A9` | `05` | `05:A90C` | `05:A8A2` | 30 visits. |
| `05:A8AE` | `18 A9` | `05` | `05:A918` | `05:A8A2` | 80 visits including the previous expiry. |
| `05:A8B0` | `B2 A9` | `05` | `05:A9B2` | `05:A8A2` | Save origin. |
| `05:A8B2` | `CB A9` | `05` | `05:A9CB` | `05:A8A2` | Oscillate. |
| `05:A8B4` | `06 AA` | `05` | `05:AA06` | `05:A8A2` | Open gate. |
| `05:A8B6` | `23 AA` | `05` | `05:AA23` | `05:A8A2` | Release. |
| `05:A8B8` | `C6 A8` | `05` | `05:A8C6` | `05:A8A7` | Ground lock. |
| `05:A8BA` | `22 A9` | `05` | `05:A922` | `05:A8A7` | Delay and request dialogue. |
| `05:A8BC` | `38 A9` | `05` | `05:A938` | `05:A8A7` | Wait for sign. |
| `05:A8BE` | `53 A9` | `05` | `05:A953` | `05:A8A7` | Set flag on stage nine. |
| `05:A8C0` | `70 A9` | `05` | `05:A970` | `05:A8A7` | Run effects. |
| `05:A8C2` | `8A A9` | `05` | `05:A98A` | `05:A8A7` | Choose stage exit. |
| `05:A8C4` | `23 AA` | `05` | `05:AA23` | `05:A8A7` | Release in fortress. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:9514

Stage nine armor setup, direct page $0D18, DBR=$06. The owner word already names this slot.

```asm
; Source    M   X   Instruction       Interpretation
07:9514   8   8   JSR $975C         ; One search even when only a later slot is free. The first phase after return does not depend on success.
07:9517   8   8   LDA #$00
07:9519   8   8   STA $36
07:951B   8   8   JML $04B967       ; The armor installs its own image in both cases.
```

### 07:975C

The helper scans 15 main records. An occupied high byte alone prevents use.

```asm
; Source    M   X   Instruction       Interpretation
07:975C   8   8   REP #$10
07:975E   8  16   JSL $02D8A7
07:9762   8  16   BNE $07:9775      ; Z clear on exhaustion. Even if the next pass has a free slot, the request has already ended.
07:9764   8  16   INC $0000,X
07:9767   8  16   LDA #$61
07:9769   8  16   STA $000A,X       ; A single free final record at $1098 receives ID $61 and subtype zero.
07:976C   8  16   STZ $000B,X
07:976F   8  16   REP #$20
07:9771  16  16   TDC
07:9772  16  16   STA $003C,X       ; The word $0D18 is still present when the pilot starts combat.
07:9775  16  16   SEP #$30          ; Return to M8/X8 on both outcomes.
07:9777   8   8   RTS
```

### 07:95EA

Stage nine armor hit t=0. The live pass enters here on a negative weapon result.

```asm
; Source    M   X   Instruction       Interpretation
07:95EA   8   8   LDA #$04
07:95EC   8   8   STA $01           ; The later child slot can read mode four in this same pass.
07:95EE   8   8   STZ $3B
07:95F0   8   8   STZ $02
07:95F2   8   8   STZ $03
07:95F4   8   8   LDA #$60
07:95F6   8   8   STA $39           ; 96 on t=0. The wreck is now independent of the rider.
07:95F8   8   8   JSL $04D1CA       ; The next control visit consumes $9E.
```

### 07:96D2

Independent wreck after the lethal pass.

```asm
; Source    M   X   Instruction       Interpretation
07:96D2   8   8   DEC $39
07:96D4   8   8   LDA $39
07:96D6   8   8   BEQ $07:970C      ; Removal wins over the final divisible-by-eight value.
07:96D8   8   8   BIT #$07
07:96DA   8   8   BNE $07:96F9
07:96DC   8   8   REP #$20
07:96DE  16   8   LDA #$FFF9
07:96E1  16   8   STA $0000
07:96E4  16   8   STZ $0002
07:96E7  16   8   LDA #$001F
07:96EA  16   8   STA $0004
07:96ED  16   8   STA $0006
07:96F0  16   8   SEP #$20
07:96F2   8   8   STZ $0008
07:96F5   8   8   JSL $04D6FB       ; Eleven smoke allocations at t=8 through 88 in the available pool.
```

### 07:970C

Normal expiry and the no-rider control.

```asm
; Source    M   X   Instruction       Interpretation
07:970C   8   8   JML $02D928       ; At t=96 no replacement is requested even when the earlier allocation failed.
```

### 05:A336

The successful rider in $0D58 reads the parent before updating its own mode.

```asm
; Source    M   X   Instruction       Interpretation
05:A336   8   8   REP #$30
05:A338  16  16   LDX $3C           ; X=$0D18 here. The single-last-slot test instead stops after the parent writes the link.
05:A33A  16  16   LDA $0005,X
05:A33D  16  16   STA $05
05:A33F  16  16   LDA $0008,X
05:A342  16  16   STA $08           ; Room (192,160). Same integer position through t=1.
05:A344  16  16   SEP #$20
05:A346   8  16   LDA $0011,X
05:A349   8  16   AND #$F9
05:A34B   8  16   BIT #$0E
05:A34D   8  16   BEQ $05:A351
05:A34F   8  16   ORA $38
05:A351   8  16   STA $11
05:A353   8  16   LDA $0001,X
05:A356   8  16   CMP #$04
05:A358   8  16   BNE $05:A370
05:A35A   8  16   STA $01           ; t=0. Weapon cleanup returns M8/X8. The old X16 context ends in this call.
05:A35C   8  16   STZ $02
05:A35E   8  16   INC $1F45
05:A361   8  16   INC $1F4F
05:A364   8  16   JSL $04D4BF
```

### 05:A387

Rider submode dispatch, M8/X8 at the next visit.

```asm
; Source    M   X   Instruction       Interpretation
05:A387   8   8   LDX $02           ; The first movement case does not execute on the setup pass.
05:A389   8   8   JMP ($A38C,X)
```

### 05:A398

The rider faces the supplied player again on t=1.

```asm
; Source    M   X   Instruction       Interpretation
05:A398   8   8   JSL $02E13F       ; With the target at room X=50 the tested path yields bit six clear.
05:A39C   8   8   LDA $11
05:A39E   8   8   BIT #$40
05:A3A0   8   8   BEQ $05:A3A6      ; Branch to the positive velocity. The other direction loads negative one.
05:A3A2   8   8   LDA #$FF
05:A3A4   8   8   BRA $05:A3A8
```

### 05:A3A6

Set velocities and selector before integration.

```asm
; Source    M   X   Instruction       Interpretation
05:A3A6   8   8   LDA #$01
05:A3A8   8   8   STA $1B           ; Initial horizontal step $0100 subpixels.
05:A3AA   8   8   STZ $1A
05:A3AC   8   8   STZ $1C
05:A3AE   8   8   LDA #$06
05:A3B0   8   8   STA $1D           ; Initial vertical velocity $0600 upward. The $40 acceleration applies before each movement.
05:A3B2   8   8   LDA #$40
05:A3B4   8   8   STA $1E
05:A3B6   8   8   LDA #$02
05:A3B8   8   8   STA $02
05:A3BA   8   8   LDA #$11
05:A3BC   8   8   JSL $04B967
05:A3C0   8   8   JMP $A3EA         ; The first displacement waits until t=2.
```

### 05:A3C3

Ground and wall contacts sampled on the original stage-nine foreground.

```asm
; Source    M   X   Instruction       Interpretation
05:A3C3   8   8   JSL $02D6F8       ; The last free horizontal step reaches room X=221 on t=30.
05:A3C7   8   8   JSL $04C0F7       ; t=31..48 return +$2B=1 with $0100 still in +$1A. On 49 the mask is five.
05:A3CB   8   8   LDA $2B
05:A3CD   8   8   BIT #$04
05:A3CF   8   8   BEQ $05:A3DB
05:A3D1   8   8   LDA #$04
05:A3D3   8   8   STA $02           ; Floor Y=167. Selector $12 replaces the airborne pose on this visit.
05:A3D5   8   8   LDA #$12
05:A3D7   8   8   JSL $04B967
05:A3DB   8   8   JMP $A3EA
```

### 05:A3DE

Wait for the sign in the landing script.

```asm
; Source    M   X   Instruction       Interpretation
05:A3DE   8   8   LDA $0F           ; The next group starts on t=54, five passes after contact.
05:A3E0   8   8   BPL $05:A3EA
05:A3E2   8   8   LDA #$06
05:A3E4   8   8   STA $02
05:A3E6   8   8   JML $02D636
```

### 05:A3F2

Transition record remains ID $61, subtype zero.

```asm
; Source    M   X   Instruction       Interpretation
05:A3F2   8   8   REP #$20
05:A3F4  16   8   LDA #$F228
05:A3F7  16   8   STA $31
05:A3F9  16   8   SEP #$20
05:A3FB   8   8   STZ $18
05:A3FD   8   8   LDA #$76
05:A3FF   8   8   STA $16           ; Group $76 replaces group $75.
05:A401   8   8   LDA $11
05:A403   8   8   AND #$F8
05:A405   8   8   STA $11
05:A407   8   8   LDA #$08
05:A409   8   8   STA $02
05:A40B   8   8   LDA #$00
05:A40D   8   8   JSL $04B967
05:A411   8   8   JSL $02D636
05:A415   8   8   JSL $04B94A
05:A419   8   8   JSL $04BCA2
05:A41D   8   8   LDA #$30
05:A41F   8   8   STA $18
05:A421   8   8   LDA #$3C
05:A423   8   8   STA $39           ; The full 60 remain at the end of t=54.
05:A425   8   8   RTL
```

### 05:A426

Set seven after the landing delay.

```asm
; Source    M   X   Instruction       Interpretation
05:A426   8   8   DEC $39           ; At t=114 the job takes the first of eight admissions.
05:A428   8   8   BNE $05:A437
05:A42A   8   8   LDA #$0A
05:A42C   8   8   STA $02
05:A42E   8   8   LDA #$07
05:A430   8   8   STA $1F18
05:A433   8   8   JSL $00B1DC
05:A437   8   8   JML $02D636
```

### 05:A43B

Gate on slot $10.

```asm
; Source    M   X   Instruction       Interpretation
05:A43B   8   8   LDA $0040         ; Last admission after actor 121, first free visit 122.
05:A43E   8   8   BNE $05:A437
05:A440   8   8   STZ $01
05:A442   8   8   STZ $02
05:A444   8   8   STZ $03
05:A446   8   8   LDA #$02
05:A448   8   8   STA $0B           ; Subtype two on the existing record. The refill initializer follows on 123.
05:A44A   8   8   BRA $05:A437
```

### 05:AC73

Stage $0E armor, D=$0D18. Action zero queues before scanning for damage.

```asm
; Source    M   X   Instruction       Interpretation
05:AC73   8   8   JSL $02D636
05:AC77   8   8   JSL $04CB74       ; The controlled pellet costs one HP.
05:AC7B   8   8   BMI $05:AC9D      ; Negative result reaches $AC9D before any player contact call.
05:AC7D   8   8   BNE $05:AC89
05:AC7F   8   8   LDA $27
05:AC81   8   8   BEQ $05:AC9D
05:AC83   8   8   JSL $04CB31
05:AC87   8   8   BRA $05:ACC1
```

### 05:AC9D

The same slot will change ID. No $61 record is allocated here.

```asm
; Source    M   X   Instruction       Interpretation
05:AC9D   8   8   LDA #$04
05:AC9F   8   8   STA $01
05:ACA1   8   8   STZ $02
05:ACA3   8   8   STZ $03
05:ACA5   8   8   STZ $3B           ; Index zero at the first dismantling pass.
05:ACA7   8   8   STZ $34
05:ACA9   8   8   STZ $1A
05:ACAB   8   8   STZ $1B
05:ACAD   8   8   STZ $1C           ; Both velocities cleared. The floor wait is still separately gated by +$2F.
05:ACAF   8   8   STZ $1D
05:ACB1   8   8   LDA $38
05:ACB3   8   8   TSB $11
05:ACB5   8   8   LDY #$01
05:ACB7   8   8   LDA #$F6
05:ACB9   8   8   JSL $00856D
05:ACBD   8   8   JSL $04D1CA       ; Player control request $9E at the hit.
```

### 05:AEF0

Dismantling dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
05:AEF0   8   8   LDX $3B           ; Even offset in the program-bank table, M8/X8 on entry.
05:AEF2   8   8   JMP ($AEF5,X)
```

### 05:AEFF

Airborne gate.

```asm
; Source    M   X   Instruction       Interpretation
05:AEFF   8   8   LDA $2F           ; The supplied armor state is already grounded, so t=1 goes to $AF16.
05:AF01   8   8   BEQ $05:AF16
05:AF03   8   8   JSL $02D6F8
05:AF07   8   8   JSL $04C0F7
05:AF0B   8   8   LDA $2B
05:AF0D   8   8   BIT #$04
05:AF0F   8   8   BNE $05:AF14
05:AF11   8   8   JMP $AF7B
```

### 05:AF16

First color targets and 60-visit hold.

```asm
; Source    M   X   Instruction       Interpretation
05:AF16   8   8   LDA #$00
05:AF18   8   8   STA $1F58
05:AF1B   8   8   JSL $04B967
05:AF1F   8   8   LDA #$3C
05:AF21   8   8   STA $39
05:AF23   8   8   LDA #$80
05:AF25   8   8   TSB $1F5F
05:AF28   8   8   LDA $38
05:AF2A   8   8   TSB $11
05:AF2C   8   8   LDA #$02
05:AF2E   8   8   STA $3B
05:AF30   8   8   JSL $02DFF7       ; Copy the controlled black rows before preparing the white targets.
05:AF34   8   8   REP #$30
05:AF36  16  16   LDX #$00DE
05:AF39  16  16   LDA #$7FFF
05:AF3C  16  16   STA $7FC960,X     ; 112 target words from $7F:C960.
05:AF40  16  16   DEX
05:AF41  16  16   DEX
05:AF42  16  16   BPL $05:AF3C
05:AF44  16  16   LDX #$003E
05:AF47  16  16   STA $7FCAC0,X     ; 32 target words from $7F:CAC0.
05:AF4B  16  16   DEX
05:AF4C  16  16   DEX
05:AF4D  16  16   BPL $05:AF47
05:AF4F  16  16   SEP #$20          ; Only A returns to eight bits. The index width remains 16 at the first $AF7B call.
05:AF51   8  16   STZ $1F57         ; Wait for both color groups.
05:AF54   8  16   BRA $05:AF7B
```

### 05:AF56

First color gate on later passes. Main dispatch reenters in M8/X8.

```asm
; Source    M   X   Instruction       Interpretation
05:AF56   8   8   JSR $B050         ; The periodic smoke helper also runs while waiting for the first color pair.
05:AF59   8   8   LDA $39
05:AF5B   8   8   BEQ $05:AF61
05:AF5D   8   8   DEC $39           ; The last subtraction does not yet call the color worker.
05:AF5F   8   8   BRA $05:AF7B
```

### 05:AF61

Post set eight.

```asm
; Source    M   X   Instruction       Interpretation
05:AF61   8   8   LDA $1F57
05:AF64   8   8   AND #$03
05:AF66   8   8   CMP #$03
05:AF68   8   8   BNE $05:AF77      ; t=312 publishes three after this failed comparison.
05:AF6A   8   8   LDA #$04
05:AF6C   8   8   STA $3B
05:AF6E   8   8   LDA #$08
05:AF70   8   8   STA $1F18
05:AF73   8   8   JML $00B1DC       ; t=313 enters the resource caller instead of submitting the old body.
```

### 05:AF77

First gate color worker followed by the submission tail.

```asm
; Source    M   X   Instruction       Interpretation
05:AF77   8   8   JSL $02E1FD       ; The paired calls are eligible on multiples of eight from t=64 to t=312.
05:AF7B   8   8   JSL $02D636       ; X8 on the waiting passes. The first visit branches here directly in X16.
05:AF7F   8   8   JSL $04B94A
05:AF83   8   8   JML $04BCA2
```

### 05:AF87

Slot $10 retires after actor 320. The standby state switches on visit 321.

```asm
; Source    M   X   Instruction       Interpretation
05:AF87   8   8   LDA $0040
05:AF8A   8   8   BNE $05:AFD8
05:AF8C   8   8   REP #$30
05:AF8E  16  16   PHB
05:AF8F  16  16   LDX #$CB60
05:AF92  16  16   LDY #$C960
05:AF95  16  16   LDA #$00DF
05:AF98  16  16   MVN $7F,$7F       ; Copy 224 bytes from the saved first range to its target. Both indexes and A are words.
05:AF9B  16  16   LDX #$0480
05:AF9E  16  16   LDY #$CAC0
05:AFA1  16  16   LDA #$003F
05:AFA4  16  16   MVN $00,$7F       ; Copy the 64 bytes loaded into $0480 to the second target. PLB restores the caller data bank.
05:AFA7  16  16   PLB
05:AFA8  16  16   SEP #$10
05:AFAA  16   8   LDX #$3E
05:AFAC  16   8   LDA #$7FFF
05:AFAF  16   8   STA $0480,X       ; Offset $3E down to two. Offset zero at $0480 retains the just-loaded color.
05:AFB2  16   8   DEX
05:AFB3  16   8   DEX
05:AFB4  16   8   BNE $05:AFAF
05:AFB6  16   8   SEP #$20
05:AFB8   8   8   LDA #$01
05:AFBA   8   8   STA $00A1
05:AFBD   8   8   LDA $08
05:AFBF   8   8   CLC
05:AFC0   8   8   ADC #$10
05:AFC2   8   8   STA $08           ; Y=152+16 locally. The carry is discarded at this byte store.
05:AFC4   8   8   LDA #$77
05:AFC6   8   8   STA $16           ; First pilot group $77 in ID $63. Refilling is still gated.
05:AFC8   8   8   LDA #$06
05:AFCA   8   8   STA $3B
05:AFCC   8   8   STZ $1F57
05:AFCF   8   8   LDA #$00
05:AFD1   8   8   STA $1F58
05:AFD4   8   8   JSL $04B967
05:AFD8   8   8   RTL
```

### 05:AFD9

Second color check.

```asm
; Source    M   X   Instruction       Interpretation
05:AFD9   8   8   LDA $1F57         ; The low bits first read as three on 577, when the 30-count wait begins.
05:AFDC   8   8   AND #$03
05:AFDE   8   8   CMP #$03
05:AFE0   8   8   BNE $05:AFEE
05:AFE2   8   8   LDA #$1E
05:AFE4   8   8   STA $39
05:AFE6   8   8   LDA #$08
05:AFE8   8   8   STA $3B
05:AFEA   8   8   JML $02D636
```

### 05:AFEE

Second paired worker.

```asm
; Source    M   X   Instruction       Interpretation
05:AFEE   8   8   JSL $02E1FD       ; Eligible calls on t=328..576 by eight. The final call confirms unchanged colors.
05:AFF2   8   8   JML $02D636
```

### 05:AFF6

Identity change on expiration t=607.

```asm
; Source    M   X   Instruction       Interpretation
05:AFF6   8   8   DEC $39
05:AFF8   8   8   BNE $05:B027
05:AFFA   8   8   REP #$10
05:AFFC   8  16   LDX #$00A0
05:AFFF   8  16   LDY #$001C
05:B002   8  16   JSL $01804A       ; Set palette row using 16-bit indexes.
05:B006   8  16   SEP #$10
05:B008   8   8   LDA #$22
05:B00A   8   8   JSL $0084BC
05:B00E   8   8   LDA #$61
05:B010   8   8   STA $0A           ; Write $61 in the same slot.
05:B012   8   8   LDA #$80
05:B014   8   8   TRB $1F5F
05:B017   8   8   LDA #$02
05:B019   8   8   STA $0B           ; The next pass selects subtype two and its initialization branch.
05:B01B   8   8   STZ $01
05:B01D   8   8   STZ $02
05:B01F   8   8   STZ $03
05:B021   8   8   STZ $1F54
05:B024   8   8   STZ $1F55
05:B027   8   8   JML $02D636
```

### 05:A47D

Two entries converge on pilot initialization.

```asm
; Source    M   X   Instruction       Interpretation
05:A47D   8   8   LDA $1FAE
05:A480   8   8   CMP #$09
05:A482   8   8   BNE $05:A494      ; Stage $0E enters $A494 immediately.
05:A484   8   8   LDA $0040
05:A487   8   8   BEQ $05:A48A      ; Stage nine also checks the job before preparing the pilot.
05:A489   8   8   RTL
```

### 05:A48A

Stage nine after the job.

```asm
; Source    M   X   Instruction       Interpretation
05:A48A   8   8   JSL $03BB84       ; Remove the two palette locks before the refill.
05:A48E   8   8   STZ $1F45
05:A491   8   8   STZ $1F4F
```

### 05:A494

Local refill origin F. F=123 on stage nine or 608 in stage $0E.

```asm
; Source    M   X   Instruction       Interpretation
05:A494   8   8   JSL $02E15C
05:A498   8   8   LDA $28
05:A49A   8   8   STA $1F57         ; Pilot receiver replaces the previous color result.
05:A49D   8   8   LDA #$00
05:A49F   8   8   STA $7FCD91
05:A4A3   8   8   STZ $01
05:A4A5   8   8   LDA #$02
05:A4A7   8   8   STA $02
05:A4A9   8   8   LDA #$06
05:A4AB   8   8   STA $12
05:A4AD   8   8   STZ $18
05:A4AF   8   8   STZ $10
05:A4B1   8   8   LDA #$29
05:A4B3   8   8   STA $11
05:A4B5   8   8   STA $38
05:A4B7   8   8   JSL $02E13F
05:A4BB   8   8   REP #$20
05:A4BD  16   8   LDA #$EDBB
05:A4C0  16   8   STA $20
05:A4C2  16   8   LDA #$F1D7
05:A4C5  16   8   STA $31
05:A4C7  16   8   TDC
05:A4C8  16   8   STA $1F1F         ; The encounter owner becomes $0D58 on stage nine, $0D18 in stage $0E.
05:A4CB  16   8   SEP #$20
05:A4CD   8   8   STZ $27           ; Reset HP before the two-pass increments.
05:A4CF   8   8   LDA #$02
05:A4D1   8   8   STA $39
05:A4D3   8   8   STZ $37
05:A4D5   8   8   LDA #$00
05:A4D7   8   8   JSL $04B967
05:A4DB   8   8   BRA $05:A506
```

### 05:A4DD

Timed refill.

```asm
; Source    M   X   Instruction       Interpretation
05:A4DD   8   8   DEC $39
05:A4DF   8   8   BNE $05:A506
05:A4E1   8   8   LDA #$02
05:A4E3   8   8   STA $39
05:A4E5   8   8   LDA $27
05:A4E7   8   8   AND #$7F
05:A4E9   8   8   CMP #$20
05:A4EB   8   8   BEQ $05:A4FA      ; The value is checked before the increment.
05:A4ED   8   8   INC A
05:A4EE   8   8   ORA #$80
05:A4F0   8   8   STA $27           ; $81 on F+2, $A0 on F+64.
05:A4F2   8   8   LDA #$15
05:A4F4   8   8   JSL $01802B
05:A4F8   8   8   BRA $05:A506
```

### 05:A4FA

Completion at F+66.

```asm
; Source    M   X   Instruction       Interpretation
05:A4FA   8   8   LDA #$02          ; Mode two and player release before the next hit. The tests restart their clocks here.
05:A4FC   8   8   STA $01
05:A4FE   8   8   STZ $02
05:A500   8   8   STZ $03
05:A502   8   8   JSL $04D1EF
05:A506   8   8   JSL $02D636
05:A50A   8   8   JSL $04B94A
05:A50E   8   8   JML $04BCA2
```

### 05:A52D

First combat visit after the refill. The supplied pellet is centered at the pilot.

```asm
; Source    M   X   Instruction       Interpretation
05:A52D   8   8   JSL $04CB74
05:A531   8   8   BMI $05:A553      ; Negative on a lethal hit. The positive damage case leaves HP $81 and flash 60.
05:A533   8   8   BNE $05:A53F
05:A535   8   8   LDA $27
05:A537   8   8   BEQ $05:A553
05:A539   8   8   JSL $04CB31       ; Columns $09 and $1B fail the weapon test and reach this contact call instead.
05:A53D   8   8   BRA $05:A590
```

### 05:A553

Finishing column independent of armor damage.

```asm
; Source    M   X   Instruction       Interpretation
05:A553   8   8   LDA $1F2F         ; One-HP controls for the five recognized columns follow the same negative weapon return.
05:A556   8   8   CMP #$0A
05:A558   8   8   BEQ $05:A56E
05:A55A   8   8   CMP #$13
05:A55C   8   8   BEQ $05:A56E
05:A55E   8   8   CMP #$0B
05:A560   8   8   BEQ $05:A56E
05:A562   8   8   CMP #$14
05:A564   8   8   BEQ $05:A56E
05:A566   8   8   CMP #$1C
05:A568   8   8   BEQ $05:A56E
05:A56A   8   8   STZ $3C           ; The ordinary column and $12 clear the former low pointer byte.
05:A56C   8   8   BRA $05:A570
```

### 05:A56E

Entry at $A56E for the five destruction columns, $A570 otherwise.

```asm
; Source    M   X   Instruction       Interpretation
05:A56E   8   8   INC $3C           ; The prior $18 becomes $19 in the separate rider slot. The second armor has zero here so it becomes one.
05:A570   8   8   LDA #$04
05:A572   8   8   STA $01
05:A574   8   8   STZ $02
05:A576   8   8   STZ $03
05:A578   8   8   STZ $3A           ; Both paths enter submode zero. Neither installs a new script yet.
05:A57A   8   8   STZ $34
05:A57C   8   8   REP #$20
05:A57E  16   8   STZ $1A
05:A580  16   8   STZ $1C
05:A582  16   8   SEP #$20
05:A584   8   8   LDY #$01
05:A586   8   8   LDA #$F6
05:A588   8   8   JSL $00856D
05:A58C   8   8   JSL $04D1CA       ; Next player visit observes the hold before the pilot update.
```

### 05:A590

Shared tail after the weapon call.

```asm
; Source    M   X   Instruction       Interpretation
05:A590   8   8   LDA $01
05:A592   8   8   STA $1F54
05:A595   8   8   LDA $02
05:A597   8   8   STA $1F55
05:A59A   8   8   LDA $03
05:A59C   8   8   STA $1F56
05:A59F   8   8   JSL $02D636       ; Pack the queued group $77 body after the actor pass. Pointer $10:E73E on the supplied hit.
05:A5A3   8   8   JSL $04B94A       ; The current script is still $BF09 at the end of this visit.
05:A5A7   8   8   JML $04BCA2
```

### 05:A895

Main mode four reads the selector afresh on every visit.

```asm
; Source    M   X   Instruction       Interpretation
05:A895   8   8   LDA $3C
05:A897   8   8   BNE $05:A8A5      ; In stage nine a recognized hit goes directly to the second table.
05:A899   8   8   LDA $1FAE
05:A89C   8   8   CMP #$09
05:A89E   8   8   BNE $05:A8A5      ; Stage $0E takes the second table even after column zero.
05:A8A0   8   8   LDX $3A
05:A8A2   8   8   JMP ($A8AA,X)     ; Only the stage-nine withdrawal reads this table.
```

### 05:A8A5

Destruction table.

```asm
; Source    M   X   Instruction       Interpretation
05:A8A5   8   8   LDX $3A           ; The shared first entry and shared release entry have different intermediate paths.
05:A8A7   8   8   JMP ($A8B8,X)
```

### 05:A8C6

Conditional floor wait.

```asm
; Source    M   X   Instruction       Interpretation
05:A8C6   8   8   LDA $2F
05:A8C8   8   8   BEQ $05:A8DD      ; Both ordinary visits branch immediately. An injected airborne flag and room Y=136 hold for 15 passes.
05:A8CA   8   8   JSL $02D6F8
05:A8CE   8   8   JSL $04C0F7
05:A8D2   8   8   LDA $2B
05:A8D4   8   8   BIT #$04
05:A8D6   8   8   BNE $05:A8DB      ; At t=16 the injected case gets floor bit two at Y=167.
05:A8D8   8   8   JMP $A96C
```

### 05:A8DB

First grounded visit, t=1 in the stationary results.

```asm
; Source    M   X   Instruction       Interpretation
05:A8DB   8   8   STZ $2F
05:A8DD   8   8   LDA #$00
05:A8DF   8   8   JSL $04B967       ; Install script zero, now $BEFC. Marker $80, initial image pointer still $10:E73E.
05:A8E3   8   8   LDA #$1E
05:A8E5   8   8   STA $39           ; Both tables begin a 30-pass hold.
05:A8E7   8   8   LDA $38
05:A8E9   8   8   TSB $11
05:A8EB   8   8   STZ $1F1F         ; The encounter owner word becomes zero here.
05:A8EE   8   8   STZ $1F20
05:A8F1   8   8   LDA #$40
05:A8F3   8   8   TRB $0A41
05:A8F6   8   8   JSL $02E13F
05:A8FA   8   8   LDA $11
05:A8FC   8   8   AND #$40
05:A8FE   8   8   EOR #$40
05:A900   8   8   ORA $0A41
05:A903   8   8   STA $0A41
05:A906   8   8   LDA #$02
05:A908   8   8   STA $3A
05:A90A   8   8   BRA $05:A96C
```

### 05:A90C

Withdrawal only.

```asm
; Source    M   X   Instruction       Interpretation
05:A90C   8   8   DEC $39
05:A90E   8   8   BNE $05:A96C
05:A910   8   8   LDA #$04
05:A912   8   8   STA $3A
05:A914   8   8   LDA #$50
05:A916   8   8   STA $39           ; Initialize 80 on pass 31.
05:A918   8   8   DEC $39           ; Decrement it on that same pass. The counter reaches zero on 110.
05:A91A   8   8   BNE $05:A96C
05:A91C   8   8   LDA #$06
05:A91E   8   8   STA $3A
05:A920   8   8   BRA $05:A96C
```

### 05:A922

Destruction only. First window request at t=31.

```asm
; Source    M   X   Instruction       Interpretation
05:A922   8   8   DEC $39
05:A924   8   8   BNE $05:A96C
05:A926   8   8   LDA #$04
05:A928   8   8   STA $3A
05:A92A   8   8   STA $1F56
05:A92D   8   8   LDA #$1B
05:A92F   8   8   STA $0008         ; Selector $1B.
05:A932   8   8   JSL $02FCB1       ; The submode has already advanced. A missed allocation is not retried.
05:A936   8   8   BRA $05:A96C
```

### 05:A938

Wait on the window sign.

```asm
; Source    M   X   Instruction       Interpretation
05:A938   8   8   LDA $1F3F         ; With held input the sign clears after pass 249. Without an allocation and with no old sign the wait ends on 32.
05:A93B   8   8   BMI $05:A943
05:A93D   8   8   LDA #$06
05:A93F   8   8   STA $3A
05:A941   8   8   BRA $05:A96C
```

### 05:A953

Advance to shared effects.

```asm
; Source    M   X   Instruction       Interpretation
05:A953   8   8   STZ $00CB
05:A956   8   8   STZ $00CC
05:A959   8   8   STZ $00CD
05:A95C   8   8   LDA $1FAE
05:A95F   8   8   CMP #$09
05:A961   8   8   BNE $05:A968      ; Stage $0E skips the fortress flag.
05:A963   8   8   LDA #$10
05:A965   8   8   TSB $1FD8         ; Bit four on 251, or 33 in the full-pool control.
05:A968   8   8   LDA #$08
05:A96A   8   8   STA $3A
05:A96C   8   8   JML $02D636
```

### 05:A970

An extra delay is possible.

```asm
; Source    M   X   Instruction       Interpretation
05:A970   8   8   LDA $39           ; Both destruction examples have zero on entry.
05:A972   8   8   BEQ $05:A978
05:A974   8   8   DEC $39
05:A976   8   8   BRA $05:A96C
```

### 05:A978

Poll the common worker.

```asm
; Source    M   X   Instruction       Interpretation
05:A978   8   8   JSL $3FE1C9       ; First visit t=252. The worker posts on 313.
05:A97C   8   8   LDA $34
05:A97E   8   8   BMI $05:A981      ; Marker one on 802 is insufficient. Wait until the sign is set on 894.
05:A980   8   8   RTL
```

### 05:A981

Final 30-count wait.

```asm
; Source    M   X   Instruction       Interpretation
05:A981   8   8   LDA #$0A          ; The timer is still 30 after the negative result.
05:A983   8   8   STA $3A
05:A985   8   8   LDA #$1E
05:A987   8   8   STA $39
05:A989   8   8   RTL
```

### 05:A98A

Final stage test.

```asm
; Source    M   X   Instruction       Interpretation
05:A98A   8   8   DEC $39
05:A98C   8   8   BNE $05:A989
05:A98E   8   8   LDA $1FAE
05:A991   8   8   CMP #$09
05:A993   8   8   BEQ $05:A9A1      ; Stage nine takes the palette-and-gate route.
05:A995   8   8   LDA #$02
05:A997   8   8   STA $1FAF
05:A99A   8   8   INC $1F36         ; Stage $0E publishes $1F36 at t=924. The next player pass can choose victory.
05:A99D   8   8   JML $02D928
```

### 05:A9A1

Fortress destruction only.

```asm
; Source    M   X   Instruction       Interpretation
05:A9A1   8   8   REP #$10
05:A9A3   8  16   LDX #$00A0
05:A9A6   8  16   LDY #$001C
05:A9A9   8  16   JSL $01804A       ; The tested $0440 color is $3DF2 after loading row $1C at destination $A0.
05:A9AD   8  16   SEP #$10
05:A9AF   8   8   JMP $AA06         ; The gate runs before the actor retires.
```

### 05:A9B2

Withdrawal entry measured on pass 111.

```asm
; Source    M   X   Instruction       Interpretation
05:A9B2   8   8   REP #$20
05:A9B4  16   8   LDA #$0001
05:A9B7  16   8   STA $3B           ; The 16-bit distance also writes zero into the finishing latch.
05:A9B9  16   8   LDA $08
05:A9BB  16   8   STA $1C           ; The saved room origin is 167.
05:A9BD  16   8   SEP #$20
05:A9BF   8   8   LDA #$01
05:A9C1   8   8   STA $39
05:A9C3   8   8   LDA #$08
05:A9C5   8   8   STA $3A
05:A9C7   8   8   JML $02D636
```

### 05:A9CB

Withdrawal odd branch in the shared Bit and Byte helper.

```asm
; Source    M   X   Instruction       Interpretation
05:A9CB   8   8   LDA $09CC
05:A9CE   8   8   BIT #$07
05:A9D0   8   8   BNE $05:A9D4
05:A9D2   8   8   ASL $39           ; First doubling on visit 112 for clock offset zero.
05:A9D4   8   8   LSR A             ; Carry selects the odd branch. The origin and distance are added only on odd visits.
05:A9D5   8   8   REP #$20
05:A9D7  16   8   BCC $05:A9EA
05:A9D9  16   8   LDA $39
05:A9DB  16   8   AND #$00FF
05:A9DE  16   8   CLC
05:A9DF  16   8   ADC $3B
05:A9E1  16   8   STA $3B           ; The upper byte overlaps the table choice on the next pass.
05:A9E3  16   8   CLC
05:A9E4  16   8   ADC $1C
05:A9E6  16   8   STA $08
05:A9E8  16   8   BRA $05:AA00
```

### 05:A9EA

Withdrawal even branch.

```asm
; Source    M   X   Instruction       Interpretation
05:A9EA  16   8   LDA $1C
05:A9EC  16   8   SEC
05:A9ED  16   8   SBC $3B
05:A9EF  16   8   STA $08           ; Only subtract the existing distance on even visits.
05:A9F1  16   8   CLC
05:A9F2  16   8   ADC #$0030
05:A9F5  16   8   CMP $1E60
05:A9F8  16   8   BCS $05:AA00      ; With a fixed camera the first room Y strictly below -48 ends movement.
05:A9FA  16   8   SEP #$20
05:A9FC   8   8   LDA #$0A
05:A9FE   8   8   STA $3A
05:AA00   8   8   SEP #$20
05:AA02   8   8   JML $02D636
```

### 05:AA06

Both fortress outcomes open the same six map cells.

```asm
; Source    M   X   Instruction       Interpretation
05:AA06   8   8   JSR $AAD1         ; The supplied original map produces 96 queued bytes.
05:AA09   8   8   LDA #$20
05:AA0B   8   8   TSB $1FD8         ; Flags become $20 after withdrawal or $30 after destruction.
05:AA0E   8   8   LDA #$81
05:AA10   8   8   TRB $1F5F
05:AA13   8   8   STZ $1F2C
05:AA16   8   8   LDA #$0C
05:AA18   8   8   STA $3A
05:AA1A   8   8   LDA #$03
05:AA1C   8   8   STA $1F18
05:AA1F   8   8   JML $00B1DC       ; Set three takes eleven admissions.
```

### 05:AA23

Task still live.

```asm
; Source    M   X   Instruction       Interpretation
05:AA23   8   8   LDA $0040         ; The player remains held through the final admission.
05:AA26   8   8   BEQ $05:AA29
05:AA28   8   8   RTL
```

### 05:AA29

Restore control and retire.

```asm
; Source    M   X   Instruction       Interpretation
05:AA29   8   8   LDA #$2C          ; Request $80 in the fortress. No $1F36 signal.
05:AA2B   8   8   JSL $0084BC
05:AA2F   8   8   JSL $04D1EF
05:AA33   8   8   JML $02D928
```

## Sources

- `docs/parity/native-code/x3/x3-actor-49.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-actor-61.md`
- `docs/parity/native-code/x3/x3-actor-63.md`
- `docs/parity/native-code/x3/x3-doppler-route.md`
- `docs/parity/native-code/x3/x3-shared-05a9cb.md`
- `docs/parity/native-code/x3/x3-shared-05aad1.md`
- `docs/parity/native-code/x3/x3-shared-05b050.md`
- `docs/parity/native-code/x3/x3-buster-hit.md`
- `docs/parity/native-code/x3/x3-service-04c0f7.md`
- `docs/parity/native-code/x3/x3-pool-f527-2a.md`
- `docs/parity/native-code/x3/x3-shared-0096f6.md`
- `docs/parity/native-code/x3/x3-shared-3fe2fc.md`
- `docs/parity/native-code/x3/x3-service-00b1dc.md`
- `docs/parity/native-code/x3/x3-boss-victory.md`
- `XSharp.Bosses.X3/Controllers/VileFortressControl.cs`
- `XSharp.Bosses.X3/Controllers/VileMkIIControl.cs`
- `XSharp.Bosses.X3/VileMkII.cs`
- `XSharp.Tests/VileMkIITests.cs`

## Open questions

- Regression. Use original foreground and placement #31 in stage $09 or #90 in stage $0E. Camera (2048,512) or (4864,512), fixed player at local (50,175) or (120,175). Set $1FB2=$11. For stage $0E only, reserve all effect records until the introductory dialogue request, then release them. First combat after 249 or 131 visits. Supply a centered ID-zero pellet and one HP. Supply $09CB=$09CC=t from this hit. No other main actors compete. The armor tests leave successful smoke records allocated. The pilot tests also execute the small records. Queues are treated as consumed on each pass and active resource or text jobs receive a scheduler grant after the pass. Player calls consume pending controls and verify the exit. No real gameplay input, concurrent NMI or display frame is asserted.
- Fortress capacity. With the normal next slot available the rider joins immediately. Holding the other 14 headers nonzero only for the allocation attempt gives no pilot even after all are released. The wreck still retires at t=96. At t=97 all main headers are free but $1F1F still points to $0D18, $1F5F=1 and the last consumed control leaves player $1E/04. This is a controlled allocation failure. Its reachability and subsequent room behavior are unknown.
- Fortress launch. The image remains index 47 through t=48, then 48 on 49, 49 on 50 and 51, 50 on 52 and 53. At t=1+k through 48 the integer X is min(221,192+k) and Y in subpixels is 40960 - 1536*k + 32*k*(k+1). The rider then remains at (221,167). Group $76 begins on 54, pilot group $77 on 123. Combat begins on 189 after the 32 HP increments.
- Stage $0E colors. Start both ranges black. $0320..03FF and $0480..04BF reach white on the 31st eligible step. The next check on 312 publishes both bits. Set eight loads replacement colors before the second fade. The first $0480 word stays $4A0D through the switch, but $0482 goes from $34E6 back to white on 321. The first range reaches black again by 568. The second has its new colors. Confirmation 576, final hold 577, ID $61 on 607, first refill point 610, combat 674. Changing the initial palette or grant schedule can move these dates.
- Pilot. Restart the clock on the next one-HP hit. Hold mapped $0A0E=$80 for the text task. The tests set the weapon column on the centered rectangle, without simulating each weapon. Two HP with column zero produces $81 and a flash. One HP produces $80 and a negative result. The centered column $09 or $1B does not reach the defeat selector. The five recognized columns are $0A, $0B, $13, $14, $1C. The stored word at +$3C is $0D18 before a fortress hit, $0D19 on a recognized hit or $0D00 on an ordinary one. Stage $0E instead starts with zero.
- Withdrawal. From Y=167 and a clock offset of zero the first motion on 112 reaches Y=166, the next 170. With offsets zero through seven at the oscillator the last movement is on 150,157,156,155,154,153,152,151 and the maximum distances are 217,221,220,220,219,219,218,218. No distance overwrites the zero latch in these cases. Complete runs at offsets zero and one open the gate on 151 and 158 and retire on 162 and 169. No common burst task or victory signal.
- Destruction. The fortress column $0A and the stage $0E column zero each show the same first two pilot pointers. A window request on 31 posts text on 122 and uses 78 grants. It releases its sign on 249. Effects start on 252, with task $20 posted on 313. The test replays its independently measured status changes. First periodic burst 314, first moving smoke 316, last body submission 801, hidden 802, restored status observed 834 and terminal sign 894. A separate full-pool control frees one header immediately after the missed request and starts effects on 34. These counts assume no earlier busy sign.
- Release. The stage-nine destruction opens the gate on 924, restores control on 935 and leaves $1F36 zero. Both gate routes write $13C, $12C, $11C at $7E:3E80, $3E60, $3E40 and clear $3C9E, $3C7E, $3C5E. Stage $0E instead writes $1FAF=2 and increments $1F36 on 924. The player selects $1A on 925 and first executes $04:9D12 on 926 with the supplied floor bit.
- XSharp. VileFortressControl sets Y=168 and integrates X on the first ejection advance. The controlled CPU path has Y=167 at contact, a setup visit and a wall clamp at X=221. FinishPilot recognizes the same five columns. Departure uses a local phase and fixed origin 168, unlike the eight tested clock phases. In the second armor path VileMkIIControl assumes fixed 256 and 286 visits before PilotFill, giving 542 rather than the measured 608 in this color and task fixture. VileMkII.OnBreak delegates a non-fortress pilot directly to the base path. Compare its actual window, fade and player timing separately before drawing conclusions about display parity.

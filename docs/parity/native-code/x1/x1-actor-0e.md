# X1 — Flame Mammoth trunk admission, attachment and release

X1 USA v1.0 type 3 ID $0E resolves through $80:F90F and $80:FA0D to the 229-byte FlameMammoth.Trunk span at $82:959D. Its hash matches the local catalog. The 13 stage lists at $85:82C2 contain no direct type 3 $0E. Body $0C instead appears at $85:91A0 (stage 4, event 94, parameter 0, X 7935, Y 672) and $85:A535 (stage 11, event 82, parameter 0, X 3839, Y 672), matching both packages. At $87:91E4 the body selects ID $0E for a newly reserved regular slot and links it back to D. Preserve a runtime child distinct from a stage event in an importer. A cut reaching zero strength still permits one last integer snap and script advance. Falling starts on the following child dispatch. An attached child entering a defeat handler instead frees itself at nested step $14.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Trunk D = $0E68 + $40*n, n from 0 to 14 | +$00 | 1 | Activation. Allocation tests the first word but movement scanning tests only this byte. | `82:8326`, `87:91E1`, `80:D508`, `82:839A` |
| Trunk D = $0E68 + $40*n, n from 0 to 14 | +$01 | 1 | Even phase byte. Zero waits, $02 and $04 follow, $06 and $08 also test the defeat cutoff, $0A falls. | `82:959D`, `82:827F`, `82:9648`, `82:9652` |
| Trunk D = $0E68 + $40*n, n from 0 to 14 | +$02 | 1 | First-visit latch during the delay and detached entry. During attachment this mirrors the body action step. | `82:95AE`, `82:95B2`, `82:95C5`, `82:9657`, `82:964A`, `82:960B`, `82:960F` |
| Trunk D = $0E68 + $40*n, n from 0 to 14 | +$03 | 1 | Nested step copied only with nonzero strength. Incoming defeat handlers compare it unsigned against $14. | `82:965C`, `82:95FD`, `82:95FF` |
| Trunk D = $0E68 + $40*n, n from 0 to 14 | +$04 | 3 | X in 1/256 pixel units. Only +$05 and +$06 receive the parent integer. | `82:966D`, `82:820D`, `82:8211`, `82:821E`, `82:80B7` |
| Trunk D = $0E68 + $40*n, n from 0 to 14 | +$07 | 3 | Y in 1/256 pixel units. Snaps retain +$07. Falling subtracts signed upward velocity. | `82:9672`, `82:8223`, `82:8227`, `82:823A`, `82:80C6` |
| Trunk D = $0E68 + $40*n, n from 0 to 14 | +$0A | 1 | Regular ID $0E. The dispatch and metadata use different index origins. | `87:91E6`, `80:D556`, `82:8285` |
| Trunk D = $0E68 + $40*n, n from 0 to 14 | +$0C | 2 | Body direct-page offset, little-endian. Used as an absolute low WRAM index and as an indirect address for the command byte. No generation test is visible. | `87:91EC`, `82:963F`, `82:9668`, `82:9679` |
| Trunk D = $0E68 + $40*n, n from 0 to 14 | +$0E | 1 | Window marker. A passing check sets $81 before the queue capacity check. A failing check clears it. | `80:D554`, `82:80D6`, `82:80DD`, `82:9634` |
| Trunk D = $0E68 + $40*n, n from 0 to 14 | +$11 | 1 | Full body attribute copy while attached. The zero-strength branch leaves it unchanged. | `82:829D`, `82:9661` |
| Trunk D = $0E68 + $40*n, n from 0 to 14 | +$12 | 1 | Queue table offset $04. The record pointer is enqueued only if fewer than 32 entries are present. | `82:95C3`, `82:80E1`, `82:813A`, `82:8141` |
| Trunk D = $0E68 + $40*n, n from 0 to 14 | +$16 | 1 | Actor metadata byte $06 from the ID row, read with DBR assumed $86. | `82:828A`, `82:828D` |
| Trunk D = $0E68 + $40*n, n from 0 to 14 | +$1A | 2 | Signed horizontal speed. Set to zero on separation. | `82:9613`, `82:820F` |
| Trunk D = $0E68 + $40*n, n from 0 to 14 | +$1C | 2 | Signed upward velocity in 1/256 pixel per update. Starts at $FF00 before the first gravity step. | `82:9618`, `82:81F1`, `82:81F7`, `82:8225` |
| Trunk D = $0E68 + $40*n, n from 0 to 14 | +$1E | 1 | Unsigned gravity. Subtract 16 per update before integration. | `82:961E`, `82:81EC`, `82:81EE` |
| Trunk D = $0E68 + $40*n, n from 0 to 14 | +$33 | 1 | Independent 60-visit countdown including the seed visit. | `82:95B6`, `82:95B8` |
| Body slot addressed by trunk +$0C | +$01 | 1 | Primary body phase read by the attached trunk. | `87:91AB`, `87:9320`, `82:964F` |
| Body slot addressed by trunk +$0C | +$02 | 1 | Admission and current action step. A failed reservation leaves the initial zero unchanged. | `87:91BA`, `87:91F1`, `87:9222`, `82:9654` |
| Body slot addressed by trunk +$0C | +$03 | 1 | Nested step including the defeat byte offset. Both participants test $14. | `87:9324`, `87:9658`, `84:A66D`, `82:9659` |
| Body slot addressed by trunk +$0C | +$05 | 2 | Integer body X copied after any action motion. | `87:925E`, `82:966A` |
| Body slot addressed by trunk +$0C | +$08 | 2 | Integer body Y, read even on the last attached update. | `82:966F` |
| Body slot addressed by trunk +$0C | +$11 | 1 | Body attribute byte with guard-related changes to bits $0E. | `87:937C`, `82:965E` |
| Body slot addressed by trunk +$0C | +$34 | 1 | Independent 60-visit body countdown. Starts on successful reservation. | `87:91CA`, `87:9202` |
| Body slot addressed by trunk +$0C | +$36 | 1 | Strength from three down to zero. Zero schedules detached state on observation. | `87:91CE`, `87:9369`, `87:936D`, `82:9641` |
| Body slot addressed by trunk +$0C | +$37 | 1 | Optional command, reset to $FF every body visit. Bit 7 suppresses selection. | `87:91A9`, `87:9248`, `87:9343`, `82:9677`, `82:9679` |
| Body slot addressed by trunk +$0C | +$39 | 1 | Hit guard countdown suppresses repeated qualifying cuts. | `87:9350`, `87:9356`, `87:9374` |
| Low WRAM | $0B9C | 1 | Bit zero gates only detached submission and release, independently of integration. | `82:962A`, `82:962D`, `82:962E` |
| Low WRAM | $1F1D | 1 | Weapon column. Either $0D or $16 can reduce strength on an accepted nonfatal hit. | `87:935E`, `87:9361`, `87:9365` |
| Low WRAM | $00EA | 1 | Queue count used to index the word array at $09E0. | `82:8135`, `82:8146` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D50D` | `46 D5` | `80` | `80:D546` | `80:D50C` | Process an active record. |
| `80:F90F` | `0D FA` | `80` | `80:FA0D` | `80:D55A` | Type 3 ID $0E uses $80:F8F3 + 2*ID in the program bank. |
| `80:FA0E` | `9D 95 82` | encoded | `82:959D` | `80:FA0D` | Long operand selects the trunk routine in bank $82. |
| `80:F90B` | `03 FA` | `80` | `80:FA03` | `80:D55A` | Type 3 ID $0C uses $80:F8F3 + 2*ID in the program bank. |
| `80:FA04` | `A7 91 87` | encoded | `87:91A7` | `80:FA03` | Long operand selects the body routine in bank $87. |
| `87:91B0` | `BA 91` | `87` | `87:91BA` | `87:91AD` | Body admission at the indicated even byte offset. |
| `87:91B2` | `29 92` | `87` | `87:9229` | `87:91AD` | Body introduction at the indicated even byte offset. |
| `87:91B4` | `03 93` | `87` | `87:9303` | `87:91AD` | Body combat at the indicated even byte offset. |
| `87:91B6` | `39 96` | `87` | `87:9639` | `87:91AD` | Body defeat at the indicated even byte offset. |
| `87:91B8` | `39 96` | `87` | `87:9639` | `87:91AD` | Body same defeat handler at the indicated even byte offset. |
| `87:9232` | `3C 92` | `87` | `87:923C` | `87:922B` | First step of the body introduction. |
| `84:A686` | `5D A9` | `84` | `84:A95D` | `84:A66F` | Defeat handler at the cutoff index $14. |
| `87:91BF` | `D3 AA 84` | encoded | `84:AAD3` | `87:91BE` | Check stage clearance. |
| `87:91C5` | `98 83 82` | encoded | `82:8398` | `87:91C4` | Release a suppressed body. |
| `87:91DB` | `21 83 82` | encoded | `82:8321` | `87:91DA` | Request a regular slot for the trunk. |
| `87:9208` | `7D 82 82` | encoded | `82:827D` | `87:9207` | Activate the body. |
| `87:9317` | `43 9B 84` | encoded | `84:9B43` | `87:9316` | Resolve the hit before testing columns. |
| `87:963A` | `6D A6 84` | encoded | `84:A66D` | `87:9639` | Update the defeat step. |
| `87:9655` | `98 83 82` | encoded | `82:8398` | `87:9654` | Release the body on completion. |
| `82:95A2` | `AE 95` | `82` | `82:95AE` | `82:959F` | Trunk phase $00. Count child visits. |
| `82:95A4` | `CE 95` | `82` | `82:95CE` | `82:959F` | Trunk phase $02. Follow during introduction. |
| `82:95A6` | `DF 95` | `82` | `82:95DF` | `82:959F` | Trunk phase $04. Follow during combat. |
| `82:95A8` | `F0 95` | `82` | `82:95F0` | `82:959F` | Trunk phase $06. Follow and test the defeat step. |
| `82:95AA` | `F0 95` | `82` | `82:95F0` | `82:959F` | Trunk phase $08. Alias of phase $06. |
| `82:95AC` | `0B 96` | `82` | `82:960B` | `82:959F` | Trunk phase $0A. Move independently after separation. |
| `82:95CF` | `77 96` | `82` | `82:9677` | `82:95CE` | Read the body command. |
| `82:95D2` | `3D 96` | `82` | `82:963D` | `82:95D1` | Resolve linked state. |
| `82:95D5` | `66 96` | `82` | `82:9666` | `82:95D4` | Copy position. |
| `82:95D8` | `EA 8E 84` | encoded | `84:8EEA` | `82:95D7` | Tick the script. |
| `82:95DC` | `B4 80 82` | encoded | `82:80B4` | `82:95DB` | Check the submission window. |
| `82:95E0` | `77 96` | `82` | `82:9677` | `82:95DF` | Read the body command. |
| `82:95E3` | `3D 96` | `82` | `82:963D` | `82:95E2` | Resolve linked state. |
| `82:95E6` | `66 96` | `82` | `82:9666` | `82:95E5` | Copy position. |
| `82:95E9` | `EA 8E 84` | encoded | `84:8EEA` | `82:95E8` | Tick the script. |
| `82:95ED` | `B4 80 82` | encoded | `82:80B4` | `82:95EC` | Check the submission window. |
| `82:95F1` | `77 96` | `82` | `82:9677` | `82:95F0` | Read the body command. |
| `82:95F4` | `3D 96` | `82` | `82:963D` | `82:95F3` | Resolve linked state. |
| `82:95F7` | `66 96` | `82` | `82:9666` | `82:95F6` | Copy position. |
| `82:95FA` | `EA 8E 84` | encoded | `84:8EEA` | `82:95F9` | Tick the script. |
| `82:9604` | `B4 80 82` | encoded | `82:80B4` | `82:9603` | Check the submission window. |
| `82:95BE` | `7D 82 82` | encoded | `82:827D` | `82:95BD` | Initialize the trunk. |
| `82:95CA` | `07 8F 84` | encoded | `84:8F07` | `82:95C9` | Set the initial selector. |
| `82:9608` | `98 83 82` | encoded | `82:8398` | `82:9607` | Release at the cutoff. |
| `82:9623` | `07 8F 84` | encoded | `84:8F07` | `82:9622` | Set detached selector. |
| `82:9627` | `E8 81 82` | encoded | `82:81E8` | `82:9626` | Apply gravity and integrate. |
| `82:9631` | `B4 80 82` | encoded | `82:80B4` | `82:9630` | Check both axes on odd ticks. |
| `82:9639` | `98 83 82` | encoded | `82:8398` | `82:9638` | Release outside the window. |
| `82:967E` | `07 8F 84` | encoded | `84:8F07` | `82:967D` | Install the body command. |
| `82:80EE` | `35 81` | `82` | `82:8135` | `82:80E7` | The offset $04 selects the third word in the submission table. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D500

Visit fifteen regular actors in ascending slot order.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68        ; Start at $0E68. A zero activation byte skips the call at $80:D50C.
80:D505  16   8   TCD
80:D506  16   8   SEP #$30          ; Select byte registers on every visit, including after a failed reservation.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F
80:D50C   8   8   JSR $D546
80:D50F   8   8   REP #$21          ; Clear carry and widen A for the stride. Even a failure returning X16 can use this path because no index is consumed before the next SEP.
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040
80:D515  16   8   CMP #$1228        ; The exclusive limit is $1228. Newly allocated higher slots can run this pass. Earlier slots wait.
80:D518  16   8   BCC $80:D505
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D546

Dispatch by the regular actor ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Save old integer X and Y at +$22 and +$24 before the update.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24
80:D550  16   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear bit 7 of the submission marker.
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A             ; Doubling the ID yields $1C for the trunk and $18 for the body.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; The word comes from the program bank. The selected bridge returns directly to the scanner.
```

### 80:FA0D

Regular actor $0E calls the trunk controller.

```asm
; Source    M   X   Instruction       Interpretation
80:FA0D   8   8   JSL $82959D       ; Keep D on the trunk record for the long call.
80:FA11   8   8   RTS               ; Finish the local call from $80:D50C.
```

### 80:FA03

Regular actor $0C calls the body controller.

```asm
; Source    M   X   Instruction       Interpretation
80:FA03   8   8   JSL $8791A7       ; Keep D on the body record for the long call.
80:FA07   8   8   RTS               ; Finish the local call from $80:D50C.
```

### 87:91A7

Reset the command before dispatching the body.

```asm
; Source    M   X   Instruction       Interpretation
87:91A7   8   8   LDA #$FF
87:91A9   8   8   STA $37           ; Set +$37 to $FF each body visit. A later action may override it.
87:91AB   8   8   LDX $01
87:91AD   8   8   JMP ($91B0,X)     ; Body +$01 indexes bank-$87 words by byte offset.
```

### 87:91BA

Admit a fresh encounter if the stage test permits it.

```asm
; Source    M   X   Instruction       Interpretation
87:91BA   8   8   LDA $02
87:91BC   8   8   BNE $87:9202      ; An admitted body skips the stage test and the allocation.
87:91BE   8   8   JSL $84AAD3       ; For stage <9, bit $40 at $1F86 + 2*stage suppresses admission when set. Later stages bypass that test.
87:91C2   8   8   BEQ $87:91C8
87:91C4   8   8   JML $828398       ; A nonzero result removes the body before any child reservation.
```

### 87:91C8

Seed the body fields and request a trunk.

```asm
; Source    M   X   Instruction       Interpretation
87:91C8   8   8   LDA #$3C
87:91CA   8   8   STA $34           ; Reset the delay to 60 on each attempt.
87:91CC   8   8   LDA #$03
87:91CE   8   8   STA $36           ; Set strength to three.
87:91D0   8   8   LDA #$02
87:91D2   8   8   STA $38
87:91D4   8   8   STZ $3A
87:91D6   8   8   STZ $35
87:91D8   8   8   STZ $39
87:91DA   8   8   JSL $828321       ; The allocator returns M8 X16 on both paths.
```

### 82:8321

Find the first free regular actor.

```asm
; Source    M   X   Instruction       Interpretation
82:8321   8   8   REP #$30
82:8323  16  16   LDX #$0E68
82:8326  16  16   LDA $0000,X       ; Test the first word, activation and phase together.
82:8329  16  16   BEQ $82:833B      ; A zero word branches with M16 X16 to the common success exit.
82:832B  16  16   TXA
82:832C  16  16   CLC
82:832D  16  16   ADC #$0040
82:8330  16  16   TAX
82:8331  16  16   CPX #$1228        ; Use stride $40 up to $1228 exclusive.
82:8334  16  16   BCC $82:8326
82:8336  16  16   SEP #$20
82:8338   8  16   LDA #$01          ; Exhaustion returns 1 with Z clear.
82:833A   8  16   RTL
```

### 82:833B

Return the free offset.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z while preserving the full index in X.
82:833D   8  16   RTL
```

### 87:91DE

Stop before committing on exhaustion.

```asm
; Source    M   X   Instruction       Interpretation
87:91DE   8  16   BEQ $87:91E1      ; Z set selects the free slot at $87:91E1.
87:91E0   8  16   RTL               ; The step is still zero. The next eligible body visit retries before either delay advances.
```

### 87:91E1

Activate ID $0E and write the body address.

```asm
; Source    M   X   Instruction       Interpretation
87:91E1   8  16   INC $0000,X       ; Set child activation from zero to one.
87:91E4   8  16   LDA #$0E
87:91E6   8  16   STA $000A,X       ; Store the ID in this regular actor slot.
87:91E9   8  16   REP #$20
87:91EB  16  16   TDC
87:91EC  16  16   STA $000C,X       ; TDC gives the parent offset. This path writes no coordinates or child parameter.
87:91EF  16  16   SEP #$30          ; Restore byte registers.
87:91F1   8   8   INC $02           ; Mark admission complete.
87:91F3   8   8   JSL $849FE6
87:91F7   8   8   LDA $1F26
87:91FA   8   8   BEQ $87:9202      ; Zero skips the optional driver request.
87:91FC   8   8   LDA #$2E
87:91FE   8   8   JSL $8087A2
87:9202   8   8   DEC $34           ; Consume the first of 60 body counts on the successful allocation visit.
87:9204   8   8   BEQ $87:9207      ; Zero enters the common actor initializer. The child keeps its own independent delay.
87:9206   8   8   RTL
```

### 87:9207

Promote the body to its introduction.

```asm
; Source    M   X   Instruction       Interpretation
87:9207   8   8   JSL $82827D       ; The same initializer is called by the trunk.
87:920B   8   8   LDA $11
87:920D   8   8   AND #$0E
87:920F   8   8   STA $33
87:9211   8   8   LDA #$06
87:9213   8   8   STA $12
87:9215   8   8   LDA #$04
87:9217   8   8   STA $26
87:9219   8   8   REP #$20
87:921B  16   8   LDA #$C839
87:921E  16   8   STA $20
87:9220  16   8   SEP #$20
87:9222   8   8   STZ $02           ; Reset body step before the introduction.
87:9224   8   8   STZ $3B
87:9226   8   8   STZ $3C
87:9228   8   8   RTL
```

### 87:9229

Dispatch the body introduction.

```asm
; Source    M   X   Instruction       Interpretation
87:9229   8   8   LDX $02
87:922B   8   8   JSR ($9232,X)     ; Index by the body step cleared at $87:9222.
87:922E   8   8   JML $8280B4
```

### 87:923C

Send the first selector and shift the body.

```asm
; Source    M   X   Instruction       Interpretation
87:923C   8   8   LDA #$02
87:923E   8   8   STA $02
87:9240   8   8   LDA #$00
87:9242   8   8   JSL $848F07
87:9246   8   8   LDA #$06
87:9248   8   8   STA $37           ; Body +$37 carries selector $06 until the next body entry.
87:924A   8   8   STZ $2B
87:924C   8   8   REP #$20
87:924E  16   8   LDA $1E60
87:9251  16   8   CLC
87:9252  16   8   ADC #$0070
87:9255  16   8   STA $1E60
87:9258  16   8   LDA $05
87:925A  16   8   CLC
87:925B  16   8   ADC #$0040
87:925E  16   8   STA $05           ; Increase body X by 64 pixels before the next child snap.
87:9260  16   8   LDA $0BAD
87:9263  16   8   SEC
87:9264  16   8   SBC $1E4D
87:9267  16   8   STA $1E74
87:926A  16   8   STA $1E76
87:926D  16   8   SEP #$20
87:926F   8   8   RTS
```

### 87:9303

Distinguish an accepted nonfatal hit from defeat.

```asm
; Source    M   X   Instruction       Interpretation
87:9303   8   8   LDA $33
87:9305   8   8   TSB $11
87:9307   8   8   LDX $02
87:9309   8   8   JSR ($9394,X)     ; Update the current action before the hurt test.
87:930C   8   8   LDA #$08
87:930E   8   8   LDX $39
87:9310   8   8   BEQ $87:9314
87:9312   8   8   LDA #$05
87:9314   8   8   STA $28
87:9316   8   8   JSL $849B43
87:931A   8   8   BEQ $87:936F      ; Zero skips both hurt paths.
87:931C   8   8   BPL $87:9350      ; A positive result enters the guarded cut test.
87:931E   8   8   LDA #$06
87:9320   8   8   STA $01           ; The negative path sets phase $06 and clears both steps.
87:9322   8   8   STZ $02
87:9324   8   8   STZ $03
87:9326   8   8   LDA #$01
87:9328   8   8   STA $1F0C
87:932B   8   8   STA $0BD8
87:932E   8   8   LDA $1F7A
87:9331   8   8   CMP #$09
87:9333   8   8   BCS $87:933B
87:9335   8   8   LDA #$04
87:9337   8   8   JSL $848000
87:933B   8   8   LDA #$14
87:933D   8   8   JSL $848F07
87:9341   8   8   LDA #$15
87:9343   8   8   STA $37           ; Send selector $15 to an attached trunk. Defeat bypasses the cut decrement.
87:9345   8   8   JSL $84AC9B
87:9349   8   8   LDA #$13
87:934B   8   8   JSL $8088A2
87:934F   8   8   RTL
```

### 87:9350

Apply at most one cut through the unguarded nonfatal path.

```asm
; Source    M   X   Instruction       Interpretation
87:9350   8   8   LDA $39
87:9352   8   8   BNE $87:936F      ; An active guard prevents strength loss.
87:9354   8   8   LDA #$3C
87:9356   8   8   STA $39           ; Seed 60. The shared tail consumes one count immediately.
87:9358   8   8   LDA #$13
87:935A   8   8   JSL $8088A2
87:935E   8   8   LDA $1F1D         ; Read the weapon column. Either $0D or $16 qualifies.
87:9361   8   8   CMP #$0D
87:9363   8   8   BEQ $87:9369
87:9365   8   8   CMP #$16
87:9367   8   8   BNE $87:936F      ; Other columns skip the strength test.
87:9369   8   8   LDA $36
87:936B   8   8   BEQ $87:936F      ; Strength saturates at zero.
87:936D   8   8   DEC $36           ; The third qualifying cut leaves zero for the next observing trunk visit.
87:936F   8   8   LDA $39
87:9371   8   8   BEQ $87:937E
87:9373   8   8   DEC A
87:9374   8   8   STA $39           ; Write the decremented guard counter.
87:9376   8   8   AND #$03
87:9378   8   8   BNE $87:937E
87:937A   8   8   LDA #$0E
87:937C   8   8   TRB $11           ; Clear flag bits $0E on these guard ticks. Attached trunks copy this entire byte.
87:937E   8   8   JSL $849B03
87:9382   8   8   LDA $0BCF
87:9385   8   8   AND #$7F
87:9387   8   8   BNE $87:938D
87:9389   8   8   LDA #$01
87:938B   8   8   STA $30
87:938D   8   8   JSR $971B
87:9390   8   8   JML $8280B4       ; Check the body position for submission.
```

### 87:9639

Advance the body defeat sequence.

```asm
; Source    M   X   Instruction       Interpretation
87:9639   8   8   JSL $84A66D       ; The shared service dispatches on body +$03.
87:963D   8   8   BPL $87:9658      ; A nonnegative return selects the comparison with $14.
87:963F   8   8   LDA $1F7A
87:9642   8   8   CMP #$09
87:9644   8   8   BCC $87:9654      ; Stages below nine skip the extra driver requests.
87:9646   8   8   LDA #$1C
87:9648   8   8   JSL $8087A2
87:964C   8   8   LDA #$F5
87:964E   8   8   LDY #$03
87:9650   8   8   JSL $80887F
87:9654   8   8   JML $828398       ; On service completion release the body itself.
```

### 87:9658

Test the body presentation cutoff.

```asm
; Source    M   X   Instruction       Interpretation
87:9658   8   8   LDA $03
87:965A   8   8   CMP #$14
87:965C   8   8   BCS $87:9662      ; Body +$03 >= $14 skips submission. The linked trunk frees its own slot at that threshold.
87:965E   8   8   JML $8280B4
```

### 87:9662

Keep the body after hiding it.

```asm
; Source    M   X   Instruction       Interpretation
87:9662   8   8   RTL               ; Return without releasing the body while the service continues.
```

### 84:A66D

Interpret the defeat step as a byte offset.

```asm
; Source    M   X   Instruction       Interpretation
84:A66D   8   8   LDX $03
84:A66F   8   8   JMP ($A672,X)     ; The threshold $14 indexes bank-$84 words. It measures progress through a state table, independent of elapsed ticks.
```

### 82:959D

Dispatch on the saved trunk phase.

```asm
; Source    M   X   Instruction       Interpretation
82:959D   8   8   LDX $01           ; Use the old child phase as a byte offset. Parent reads occur inside the selected handler.
82:959F   8   8   JMP ($95A2,X)     ; Resolve the word in program bank $82. Six even offsets precede the first handler. No bounds check appears here.
```

### 82:95AE

Count 60 eligible trunk visits, including the first.

```asm
; Source    M   X   Instruction       Interpretation
82:95AE   8   8   LDA $02
82:95B0   8   8   BNE $82:95B8      ; A nonzero step skips the seed and joins the decrement.
82:95B2   8   8   INC $02           ; Mark the first visit.
82:95B4   8   8   LDA #$3C
82:95B6   8   8   STA $33
82:95B8   8   8   DEC $33           ; Initial $3C becomes $3B immediately. From a clean step byte the branch to activation is taken on visit 60.
82:95BA   8   8   BEQ $82:95BD
82:95BC   8   8   RTL               ; Return without reading the parent.
```

### 82:95BD

Initialize without following yet.

```asm
; Source    M   X   Instruction       Interpretation
82:95BD   8   8   JSL $82827D       ; The common initializer sets phase $02, selects the ID row and zeros the motion words.
82:95C1   8   8   LDA #$04
82:95C3   8   8   STA $12           ; Select submission queue offset $04.
82:95C5   8   8   STZ $02           ; Reset the step.
82:95C7   8   8   LDA #$06
82:95C9   8   8   JSL $848F07       ; Install selector $06 without ticking the script or copying coordinates.
82:95CD   8   8   RTL               ; The first possible follow from a fresh slot is child visit 61.
```

### 82:95CE

Process incoming phase $02.

```asm
; Source    M   X   Instruction       Interpretation
82:95CE   8   8   JSR $9677         ; Apply any nonnegative body command first.
82:95D1   8   8   JSR $963D         ; Copy state if strength remains, else prepare phase $0A.
82:95D4   8   8   JSR $9666         ; Snap integer coordinates even when strength just reached zero.
82:95D7   8   8   JSL $848EEA       ; Advance the script once, including after a selector change.
82:95DB   8   8   JML $8280B4       ; Tail-call the position check.
```

### 82:95DF

Process incoming phase $04.

```asm
; Source    M   X   Instruction       Interpretation
82:95DF   8   8   JSR $9677         ; Apply any nonnegative body command first.
82:95E2   8   8   JSR $963D         ; Copy state if strength remains, else prepare phase $0A.
82:95E5   8   8   JSR $9666         ; Snap integer coordinates even when strength just reached zero.
82:95E8   8   8   JSL $848EEA       ; Advance the script once, including after a selector change.
82:95EC   8   8   JML $8280B4       ; Tail-call the position check.
```

### 82:95F0

Process incoming phase $06 or $08.

```asm
; Source    M   X   Instruction       Interpretation
82:95F0   8   8   JSR $9677         ; Apply any nonnegative body command first.
82:95F3   8   8   JSR $963D         ; Copy state if strength remains, else prepare phase $0A.
82:95F6   8   8   JSR $9666         ; Snap integer coordinates even when strength just reached zero.
82:95F9   8   8   JSL $848EEA       ; Advance the script once, including after a selector change.
82:95FD   8   8   LDA $03           ; Test +$03 after synchronization. Zero strength leaves the previous child step here.
82:95FF   8   8   CMP #$14
82:9601   8   8   BCS $82:9607      ; Unsigned values at least $14 skip submission and release the child.
82:9603   8   8   JML $8280B4       ; Tail-call the position check.
```

### 82:9607

Release at the defeat threshold.

```asm
; Source    M   X   Instruction       Interpretation
82:9607   8   8   JML $828398       ; Free this child record independently of the body.
```

### 82:960B

Move each visit and check bounds on odd ticks.

```asm
; Source    M   X   Instruction       Interpretation
82:960B   8   8   LDA $02
82:960D   8   8   BNE $82:9626      ; Once initialized, jump directly to movement. Detached code never reads the parent.
82:960F   8   8   INC $02           ; Mark entry complete.
82:9611   8   8   REP #$20
82:9613  16   8   STZ $1A           ; Zero the horizontal speed word.
82:9615  16   8   LDA #$FF00
82:9618  16   8   STA $1C           ; Set upward speed to -256 subpixels per visit.
82:961A  16   8   SEP #$20
82:961C   8   8   LDA #$10
82:961E   8   8   STA $1E           ; Gravity uses only the low byte, $10.
82:9620   8   8   LDA #$12
82:9622   8   8   JSL $848F07       ; Install selector $12 once. This path has no script tick.
82:9626   8   8   JSL $8281E8       ; Gravity acts before motion on this very visit. Downward deltas start at 272 and 288 subpixels.
82:962A   8   8   LDA $0B9C
82:962D   8   8   LSR A
82:962E   8   8   BCC $82:963C      ; Even $0B9C skips both submission and removal after motion.
82:9630   8   8   JSL $8280B4       ; On odd ticks test both camera-relative axes.
82:9634   8   8   LDA $0E
82:9636   8   8   BNE $82:963C      ; Keep the slot on a nonzero marker even if the queue was full.
82:9638   8   8   JML $828398       ; An out-of-bounds trunk is released on this odd tick.
```

### 82:963C

Keep the detached slot.

```asm
; Source    M   X   Instruction       Interpretation
82:963C   8   8   RTL               ; Return on even ticks and after a successful odd-tick window test.
```

### 82:963D

Read strength through the body link.

```asm
; Source    M   X   Instruction       Interpretation
82:963D   8   8   REP #$10
82:963F   8  16   LDX $0C           ; Load the full linked offset with A still eight bits wide.
82:9641   8  16   LDA $0036,X
82:9644   8  16   BNE $82:964F      ; Any nonzero strength selects the copy path with X16. No owner ID or activity test precedes the read.
82:9646   8  16   LDA #$0A
82:9648   8  16   STA $01           ; At zero strength schedule phase $0A without overwriting +$03 or +$11.
82:964A   8  16   STZ $02           ; Clear the step to seed detached motion on the next dispatch.
82:964C   8  16   SEP #$10
82:964E   8   8   RTS               ; Return to the integer snap, script tick and any cutoff chosen on entry.
```

### 82:964F

Mirror the live body state and attribute byte.

```asm
; Source    M   X   Instruction       Interpretation
82:964F   8  16   LDA $0001,X
82:9652   8  16   STA $01           ; Set the phase for the next dispatch. This visit stays in its incoming handler.
82:9654   8  16   LDA $0002,X
82:9657   8  16   STA $02           ; Mirror the action step.
82:9659   8  16   LDA $0003,X
82:965C   8  16   STA $03           ; Copy the nested step tested immediately by incoming phases $06 and $08.
82:965E   8  16   LDA $0011,X
82:9661   8  16   STA $11           ; Copy all bits of +$11.
82:9663   8  16   SEP #$30          ; Restore byte registers.
82:9665   8   8   RTS
```

### 82:9666

Copy the body position in whole pixels.

```asm
; Source    M   X   Instruction       Interpretation
82:9666   8   8   REP #$30
82:9668  16  16   LDX $0C           ; Load the same 16-bit low-memory offset.
82:966A  16  16   LDA $0005,X
82:966D  16  16   STA $05           ; Write integer X, leaving child fractional byte +$04 untouched.
82:966F  16  16   LDA $0008,X
82:9672  16  16   STA $08           ; Write integer Y, leaving child fractional byte +$07 untouched.
82:9674  16  16   SEP #$30
82:9676   8   8   RTS
```

### 82:9677

Consume an optional body command.

```asm
; Source    M   X   Instruction       Interpretation
82:9677   8   8   LDY #$37
82:9679   8   8   LDA ($0C),Y       ; Read the byte at the parent offset plus $37 using the current data bank.
82:967B   8   8   BMI $82:9681      ; Every negative byte, including $FF, skips the setter. Zero is a valid command.
82:967D   8   8   JSL $848F07       ; Install this selector before testing strength and advancing the script.
82:9681   8   8   RTS               ; Return without clearing the parent command.
```

### 80:801B

Establish the startup data bank.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86          ; The startup code loads $86, which both supplies actor metadata and mirrors the low WRAM addresses.
80:801D   8   8   PHA
80:801E   8   8   PLB               ; PLB sets DBR. Indexed control tables still use the program bank.
```

### 82:827D

Initialize a regular actor by ID.

```asm
; Source    M   X   Instruction       Interpretation
82:827D   8   8   LDA #$02
82:827F   8   8   STA $01           ; Promote phase to $02.
82:8281   8   8   LDA #$03
82:8283   8   8   STA $28
82:8285   8   8   LDA $0A
82:8287   8   8   DEC A
82:8288   8   8   ASL A
82:8289   8   8   TAX               ; For the trunk X=2*($0E-1)=$1A.
82:828A   8   8   LDA $A5E4,X       ; With DBR $86 the row at $86:A5FE supplies $06 then $01.
82:828D   8   8   STA $16
82:828F   8   8   LDA $A5E5,X
82:8292   8   8   TAX
82:8293   8   8   LDA $7F8200,X     ; Use the second byte for both long-addressed runtime arrays.
82:8297   8   8   STA $18
82:8299   8   8   LDA $7F8300,X
82:829D   8   8   STA $11           ; Seed flags later overwritten by the body copy.
82:829F   8   8   STZ $30
82:82A1   8   8   REP #$20
82:82A3  16   8   STZ $1A           ; Clear the two speed words and the word containing gravity.
82:82A5  16   8   STZ $1C
82:82A7  16   8   STZ $1E
82:82A9  16   8   SEP #$20
82:82AB   8   8   RTL
```

### 82:81E8

Apply gravity before motion.

```asm
; Source    M   X   Instruction       Interpretation
82:81E8   8   8   PHP               ; Save the byte-width caller status.
82:81E9   8   8   REP #$20
82:81EB  16   8   SEC
82:81EC  16   8   LDA $1E
82:81EE  16   8   AND #$00FF        ; Only the low byte of gravity contributes.
82:81F1  16   8   SBC $1C
82:81F3  16   8   EOR #$FFFF
82:81F6  16   8   INC A
82:81F7  16   8   STA $1C           ; Negating gravity minus speed gives prior upward speed minus gravity modulo 65536.
82:81F9  16   8   BRA $82:820B      ; Join the common integrator with M16 X8.
```

### 82:820B

Apply signed speeds to fixed-point position.

```asm
; Source    M   X   Instruction       Interpretation
82:820B  16   8   REP #$21
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A
82:8211  16   8   STA $04           ; Write fractional X and low integer X after addition.
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B
82:8219   8   8   BPL $82:821C
82:821B   8   8   DEC A
82:821C   8   8   ADC $06           ; Propagate the horizontal sign and carry.
82:821E   8   8   STA $06
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract upward speed. Negative values increase screen Y.
82:8227  16   8   STA $07
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000         ; Propagate the sign and borrow to high Y.
82:823A   8   8   STA $09
82:823C   8   8   PLP               ; Restore saved status.
```

### 82:823D

Return to the detached caller.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; Resume at $82:962A with byte registers.
```

### 82:80B4

Test the submission window in whole pixels.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020
82:80C0  16   8   CMP #$0140
82:80C3  16   8   BCS $82:80D4      ; The unsigned biased X comparison accepts relative X from -32 through 287.
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010
82:80CF  16   8   CMP #$0100
82:80D2  16   8   BCC $82:80D9      ; The Y interval is -16 through 239. A pass reaches $82:80D9 in M16.
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; Clear the marker on either failure. Only the detached path immediately uses zero to free the slot.
82:80D8   8   8   RTL
```

### 82:80D9

Mark a passing actor before checking capacity.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Write $81 before the queue handler.
82:80DF   8   8   SEP #$30
82:80E1   8   8   LDX $12
82:80E3   8   8   BPL $82:80E7      ; The trunk uses positive offset $04 and skips the fallback.
82:80E5   8   8   LDX #$0A
82:80E7   8   8   JMP ($80EA,X)     ; Read $82:80EA + $04 in the program bank.
```

### 82:8135

Append to the offset-$04 queue if space remains.

```asm
; Source    M   X   Instruction       Interpretation
82:8135   8   8   LDA $00EA
82:8138   8   8   CMP #$20
82:813A   8   8   BCS $82:8149      ; At 32 entries return without appending. The marker remains $81.
82:813C   8   8   ASL A
82:813D   8   8   TAX
82:813E   8   8   REP #$20
82:8140  16   8   TDC
82:8141  16   8   STA $09E0,X       ; Store the 16-bit direct-page offset at $09E0 + 2*count.
82:8144  16   8   SEP #$20
82:8146   8   8   INC $00EA         ; Count a successful append.
82:8149   8   8   RTL
```

### 82:8398

Free only the selected record.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Clear status and phase together.
82:839C  16   8   STZ $02           ; Clear both substeps.
82:839E  16   8   STZ $0E           ; Clear the marker word. The old +$0C link and fractional bytes survive this routine.
82:83A0  16   8   SEP #$20
82:83A2   8   8   RTL
```

## Sources

- `MegaEDXCore/Research/mmx1-flame-mammoth.json`
- `docs/bosses/encounters/X1-FlameMammoth.md`
- `docs/bosses/review/X1-FlameMammoth.md`
- `XSharp.Bosses.X1/Controllers/FlameMammothControl.cs`
- `XSharp.Bosses.X1/Mammoth.cs`
- `XSharp.Bosses.X1/MammothShot.cs`
- `XSharp.Tests/X1FlameMammothControlTests.cs`
- `XSharp/Engine/BaseEngine.cs`
- `EnemyExtractor/RomImage.cs`

## Open questions

- The exact LDA #$0E then STA $000A,X scan found six sites. Only $87:91E4 follows allocation from $0E68. The sites at $81:8AE1, $81:FAE4, $82:DB2D, $82:DB55 and $83:9939 use pools starting at $1928, $1628, $1428, $1428 and $1228 respectively. The direct-page ID write at $82:903B belongs to the $80:F793 dispatcher via $80:F83A. The bridge is the sole exact JSL to this entry. Computed routes remain possible.
- The startup DBR load supports the bank-$86 metadata and low WRAM interpretation. Live register traces, slot reuse, relative actor order and phase $08 reachability remain unverified. Activation timing assumes an initially cleared step byte.
- MammothTrunk.Follow in MammothShot.cs takes the detach branch immediately and skips its ordinary snap. OnThink uses owner lifetime and a camera Y check beyond 256. The ROM defers falling and tests both axes on odd ticks, already rejecting relative Y 240. Compare a moving parent on the third cut, both slot orders, odd and even ticks, and a full queue before claiming parity.

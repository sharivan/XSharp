# X3 — Background bosses, Maoh and Hotareeca at the defeat handoff

$05:925B (headerless file offset $02925B). Five paths depart from the eight Maverick examples in test_x3_boss_defeat. Press Disposer and Volt Kurageil call the submission routine but post no body. Godkarmachine uses the first positive worker marker and can hand off before the last palette admission. Maoh activates another slot. Hotareeca selects an image after the body pointer has already entered its queue. test_x3_background_defeat starts the ordinary enemy pass with one HP, an overlapping ID zero pellet, D=$0D18 for the body, DBR=$06, M8/X8 and decimal clear. t=0 is the lethal visit. All five reach $04:CF5C and finish contact with HP byte $80 and phase four. These are CPU visits, including request and queue order. NMI and video timing remain separate.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Body D | +$01 | 1 | Primary phase. The lethal scan leads to four for all five fixtures. | `05:8FC7`, `13:C824`, `3C:B971`, `02:E902`, `3D:F9E9` |
| Body D | +$0B | 1 | Zero enables the fortress result on Press and Volt. Godkarmachine uses eight on entry to its worker. Hotareeca uses one. | `05:9243`, `13:CCE1`, `13:CD1C`, `3C:BBD3`, `3C:BC20`, `3D:FBB2` |
| Body D | +$12 | 1 | Byte offset for queue selection. $0C returns without enqueuing. | `02:D663`, `02:D669` |
| Body D | +$34 | 1 | Shared result. Positive is enough for Godkarmachine. Press, Volt and Maoh require the sign bit for their final phase. | `05:925B`, `13:CD04`, `3C:BC08`, `02:EAF9` |
| Body D | +$39 | 1 | Godkarmachine sets 30 twice. Maoh sets 250 after the service. Hotareeca replaces the initial 60 with 30. | `05:921C`, `05:926C`, `02:EB05`, `3D:FBBA` |
| Body D | +$3A | 1 | Godkarmachine byte offset into six words. | `05:8FCD`, `05:9209`, `05:9268` |
| Body D | +$3B | 1 | Outer selector for Press, Volt and Maoh. | `13:CCDB`, `13:CD0A`, `3C:BBD7`, `3C:BC0E`, `02:EAE8`, `02:EB01` |
| Low WRAM | $00C1 | 1 | TM mirror. Bit one controls BG2 and bit two controls BG3. | `05:9263`, `13:C838`, `13:CCE8`, `3C:BBEC`, `08:8334`, `08:8336` |
| Low WRAM | $00C2 | 1 | TS mirror, independent of TM. | `13:C83B`, `13:CCF0`, `3C:BBF4`, `08:8339`, `08:833B` |
| Low WRAM | $0CC8 | 3 | Fixed-slot active flag, phase and action after the Maoh handoff. ID one is at $0CD2. | `02:EB11`, `02:EB16`, `02:EB1B`, `02:EB1E` |
| Low WRAM | $1F36 | 1 | Stage result for the three fortress owners. A separate active-stage check precedes the next player visit. | `05:9278`, `13:CD25`, `3C:BC24` |
| Low WRAM | $1FAF | 1 | Fortress result. One for Press and Godkarmachine, two for Volt. | `05:9275`, `13:CD22`, `3C:BC29` |
| Low WRAM | $1FA9 | 2 | Press clears bit two in each byte on lethal contact. | `13:C830`, `13:C833` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `05:920E` | `1A 92` | `05` | `05:921A` | `05:920B` | Start delay. |
| `05:9210` | `26 92` | `05` | `05:9226` | `05:920B` | Continue delay. |
| `05:9212` | `30 92` | `05` | `05:9230` | `05:920B` | Advance to six. |
| `05:9214` | `36 92` | `05` | `05:9236` | `05:920B` | Release HUD owner. |
| `05:9216` | `4F 92` | `05` | `05:924F` | `05:920B` | Call the worker. |
| `05:9218` | `6F 92` | `05` | `05:926F` | `05:920B` | Signal and retire. |
| `02:D678` | `8E D6` | `02` | `02:D68E` | `02:D669` | No body queue for selector $0C. |
| `05:8F9C` | `36 D6 02` | encoded | `02:D636` | `05:8F9B` | Submit the fusion boss. |
| `05:8FA0` | `74 CB 04` | encoded | `04:CB74` | `05:8F9F` | Scan the available weapons. |
| `05:924C` | `36 D6 02` | encoded | `02:D636` | `05:924B` | Submit through the common helper. |
| `05:9258` | `C9 E1 3F` | encoded | `3F:E1C9` | `05:9257` | Advance the worker until the first nonzero marker. |
| `05:927C` | `28 D9 02` | encoded | `02:D928` | `05:927B` | Release the fusion boss. |
| `13:C7E6` | `36 D6 02` | encoded | `02:D636` | `13:C7E5` | Submission with selector $0C. |
| `13:C7EE` | `74 CB 04` | encoded | `04:CB74` | `13:C7ED` | Scan the primary descriptor. |
| `13:C847` | `CA D1 04` | encoded | `04:D1CA` | `13:C846` | Request player control. |
| `13:CCC8` | `6B CF` | `13` | `13:CF6B` | `13:CCC7` | Foreground replacement program. |
| `13:CCF4` | `36 D6 02` | encoded | `02:D636` | `13:CCF3` | Repeat the range test. |
| `13:CD01` | `C9 E1 3F` | encoded | `3F:E1C9` | `13:CD00` | Worker, waiting through marker one. |
| `13:CD29` | `28 D9 02` | encoded | `02:D928` | `13:CD28` | Release the Press record. |
| `3C:B943` | `80 B9` | `3C` | `3C:B980` | `3C:B942` | Submit the Volt body. |
| `3C:B94A` | `74 CB 04` | encoded | `04:CB74` | `3C:B949` | Scan weapon slots. |
| `3C:B981` | `36 D6 02` | encoded | `02:D636` | `3C:B980` | Submission with selector $0C. |
| `3C:BBF8` | `36 D6 02` | encoded | `02:D636` | `3C:BBF7` | Repeat the range test. |
| `3C:BC05` | `C9 E1 3F` | encoded | `3F:E1C9` | `3C:BC04` | Worker, waiting through marker one. |
| `3C:BC2D` | `28 D9 02` | encoded | `02:D928` | `3C:BC2C` | Release the Volt record. |
| `02:E8CF` | `74 CB 04` | encoded | `04:CB74` | `02:E8CE` | Check Maoh damage. |
| `02:EAF1` | `36 D6 02` | encoded | `02:D636` | `02:EAF0` | Submit before starting the service. |
| `02:EAF6` | `C9 E1 3F` | encoded | `3F:E1C9` | `02:EAF5` | Wait for the negative marker. |
| `02:EB22` | `28 D9 02` | encoded | `02:D928` | `02:EB21` | Release the main body. |
| `3D:F9B2` | `36 D6 02` | encoded | `02:D636` | `3D:F9B1` | Submit Hotareeca before the shot. |
| `3D:F9CC` | `74 CB 04` | encoded | `04:CB74` | `3D:F9CB` | Check lethal damage. |
| `3D:F9E5` | `1E FC` | `3D` | `3D:FC1E` | `3D:F9E4` | Select by relative direction. |
| `3D:FC21` | `08 D3 04` | encoded | `04:D308` | `3D:FC20` | Measure direction. |
| `3D:FC2F` | `67 B9 04` | encoded | `04:B967` | `3D:FC2E` | Replace the selector and image. |
| `3D:FBB5` | `BA E0 02` | encoded | `02:E0BA` | `3D:FBB4` | Common setup. |
| `3D:FBBE` | `E6 E0 02` | encoded | `02:E0E6` | `3D:FBBD` | Common service wrapper. |
| `3D:FBD6` | `4A 80 01` | encoded | `01:804A` | `3D:FBD5` | Apply the room palette request. |
| `3D:FBEE` | `28 D9 02` | encoded | `02:D928` | `3D:FBED` | Release the room body. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 05:8F9B

Godkarmachine, combat after the action.

```asm
; Source    M   X   Instruction       Interpretation
05:8F9B   8   8   JSL $02D636       ; The pointer enters $0800 before the weapon scan.
05:8F9F   8   8   JSL $04CB74
05:8FA3   8   8   BMI $05:8FC5      ; The centered lethal shot takes N=1. No replacement script is loaded by this branch.
05:8FA5   8   8   BNE $05:8FB1
05:8FA7   8   8   LDA $27
05:8FA9   8   8   BEQ $05:8FC5      ; An independent zero-HP path exists on a scan that returns zero.
05:8FAB   8   8   JSL $04CB31
05:8FAF   8   8   BRA $05:8FDD
```

### 05:8FC5

Select defeat.

```asm
; Source    M   X   Instruction       Interpretation
05:8FC5   8   8   LDA #$04
05:8FC7   8   8   STA $01
05:8FC9   8   8   STZ $02
05:8FCB   8   8   STZ $03
05:8FCD   8   8   STZ $3A           ; Clear the outer selector. +$02 and +$03 are available to the nested worker.
05:8FCF   8   8   STZ $34           ; Initialize the marker which the worker later sets to one.
05:8FD1   8   8   LDY #$01
05:8FD3   8   8   LDA #$F6
05:8FD5   8   8   JSL $00856D
```

### 05:9209

Defeat dispatch, X is a byte offset.

```asm
; Source    M   X   Instruction       Interpretation
05:9209   8   8   LDX $3A
05:920B   8   8   JMP ($920E,X)     ; Six words in PB=$05. The caller supplies even values from zero through ten.
```

### 05:921A

First two steps share the first decrement.

```asm
; Source    M   X   Instruction       Interpretation
05:921A   8   8   LDA #$1E
05:921C   8   8   STA $39           ; Load 30 on t=1.
05:921E   8   8   LDA $38
05:9220   8   8   TSB $11
05:9222   8   8   LDA #$02
05:9224   8   8   STA $3A
05:9226   8   8   DEC $39           ; Fall through with +$3A=2. t=1 ends with 29 and t=30 reaches zero.
05:9228   8   8   BNE $05:924B
05:922A   8   8   LDA #$04
05:922C   8   8   STA $3A
05:922E   8   8   BRA $05:924B      ; Return through the body submission.
```

### 05:9230

t=31.

```asm
; Source    M   X   Instruction       Interpretation
05:9230   8   8   LDA #$06          ; An extra visit independent of the initial timer.
05:9232   8   8   STA $3A
05:9234   8   8   BRA $05:924B
```

### 05:9236

t=32.

```asm
; Source    M   X   Instruction       Interpretation
05:9236   8   8   STZ $00CB
05:9239   8   8   STZ $00CC
05:923C   8   8   STZ $00CD
05:923F   8   8   LDA #$08
05:9241   8   8   STA $3A
05:9243   8   8   STA $0B           ; Also set +$0B to eight.
05:9245   8   8   STZ $1F1F         ; Release the two-byte HUD owner.
05:9248   8   8   STZ $1F20
05:924B   8   8   JML $02D636       ; Submit without advancing the current script.
```

### 05:924F

Wait only if any delay remains.

```asm
; Source    M   X   Instruction       Interpretation
05:924F   8   8   LDA $39           ; At t=33 the fixture already has zero here.
05:9251   8   8   BEQ $05:9257
05:9253   8   8   DEC $39
05:9255   8   8   BRA $05:924B
```

### 05:9257

Separate the shared progress results.

```asm
; Source    M   X   Instruction       Interpretation
05:9257   8   8   JSL $3FE1C9       ; Run the common worker. It posts the task at t=94.
05:925B   8   8   LDA $34
05:925D   8   8   BMI $05:9266      ; N=1 starts the final delay directly.
05:925F   8   8   BEQ $05:926E      ; Z=1 returns immediately, leaving the selector at eight.
05:9261   8   8   LDA #$02
05:9263   8   8   TRB $00C1         ; Positive results clear BG2 in TM only. The ordinary path sees one on t=583.
05:9266   8   8   LDA #$0A
05:9268   8   8   STA $3A
05:926A   8   8   LDA #$1E
05:926C   8   8   STA $39           ; Start 30 independent decrements and stop polling the worker.
05:926E   8   8   RTL
```

### 05:926F

Transfer at t=613.

```asm
; Source    M   X   Instruction       Interpretation
05:926F   8   8   DEC $39           ; Decrement before testing. The worker still has +$34=1 when this reaches zero.
05:9271   8   8   BNE $05:926E
05:9273   8   8   LDA #$01
05:9275   8   8   STA $1FAF         ; Publish the same fortress result as Press Disposer.
05:9278   8   8   INC $1F36         ; Signal the live player path. +$34=$FF is unnecessary.
05:927B   8   8   JML $02D928
```

### 02:D65B

In-window submission after the 16-bit coordinate tests.

```asm
; Source    M   X   Instruction       Interpretation
02:D65B  16   8   SEP #$20
02:D65D   8   8   LDA #$81
02:D65F   8   8   STA $0E           ; Mark the record in range. This alone does not establish a draw request.
02:D661   8   8   SEP #$30
02:D663   8   8   LDX $12           ; The two background bodies have +$12=$0C.
02:D665   8   8   BPL $02:D669
02:D667   8   8   LDX #$0A
02:D669   8   8   JMP ($D66C,X)     ; The selector is already a byte displacement into a bank-$02 table.
```

### 02:D68E

Selector $0C.

```asm
; Source    M   X   Instruction       Interpretation
02:D68E   8   8   RTL               ; Return with no pointer or queue count write.
```

### 13:C7E5

Press Disposer, active core.

```asm
; Source    M   X   Instruction       Interpretation
13:C7E5   8   8   JSL $02D636       ; Reach the bare return above.
13:C7E9   8   8   JSL $04CB31
13:C7ED   8   8   JSL $04CB74
13:C7F1   8   8   BMI $13:C81A      ; N=1 skips the second descriptor and the second weapon call at $13:C809.
13:C7F3   8   8   BNE $13:C84B
```

### 13:C81A

Press lethal branch.

```asm
; Source    M   X   Instruction       Interpretation
13:C81A   8   8   LDA #$7F
13:C81C   8   8   STA $1F45
13:C81F   8   8   STA $1F4F
13:C822   8   8   LDA #$04
13:C824   8   8   STA $01           ; Select defeat. +$3B is the outer selector here.
13:C826   8   8   STZ $02
13:C828   8   8   STZ $03
13:C82A   8   8   STZ $3B
13:C82C   8   8   STZ $34
13:C82E   8   8   LDA #$04
13:C830   8   8   TRB $1FA9         ; Clear bit two in both stage masks.
13:C833   8   8   TRB $1FAA
13:C836   8   8   LDA #$04
13:C838   8   8   TRB $00C1         ; Also clear BG3 in both screen mirrors before the BG2 toggles begin.
13:C83B   8   8   TRB $00C2
13:C83E   8   8   LDY #$01
13:C840   8   8   LDA #$F6
13:C842   8   8   JSL $00856D
13:C846   8   8   JSL $04D1CA       ; Install the first player hold request.
13:C84A   8   8   RTS
```

### 13:CCC5

Press t=1 and the shared toggle tail.

```asm
; Source    M   X   Instruction       Interpretation
13:CCC5   8   8   LDY #$0D
13:CCC7   8   8   JSR $CF6B         ; Patch the foreground with program 13. A separate control replays program 12 before contact.
13:CCCA   8   8   STZ $00CB
13:CCCD   8   8   STZ $00CC
13:CCD0   8   8   STZ $00CD
13:CCD3   8   8   STZ $1F1F         ; Release the HUD owner.
13:CCD6   8   8   STZ $1F20
13:CCD9   8   8   LDA #$02
13:CCDB   8   8   STA $3B
13:CCDD   8   8   LDA #$1E
13:CCDF   8   8   STA $39           ; Leave 30 in +$39 without decrementing.
13:CCE1   8   8   STZ $0B
13:CCE3   8   8   LDA $00C1
13:CCE6   8   8   EOR #$02          ; XOR BG2 on the main screen.
13:CCE8   8   8   STA $00C1
13:CCEB   8   8   LDA $00C2
13:CCEE   8   8   EOR #$02          ; XOR BG2 on the sub screen independently.
13:CCF0   8   8   STA $00C2
13:CCF3   8   8   JSL $02D636       ; This call can repeat the service call in one visit. Neither appends a body.
13:CCF7   8   8   RTS
```

### 13:CCF8

Press t=2..31.

```asm
; Source    M   X   Instruction       Interpretation
13:CCF8   8   8   LDA $39           ; The first entry with zero is t=32.
13:CCFA   8   8   BEQ $13:CD00
13:CCFC   8   8   DEC $39
13:CCFE   8   8   BRA $13:CCE3
```

### 13:CD00

Press t=32 onward.

```asm
; Source    M   X   Instruction       Interpretation
13:CD00   8   8   JSL $3FE1C9
13:CD04   8   8   LDA $34           ; The first negative result is t=674.
13:CD06   8   8   BPL $13:CD0D
13:CD08   8   8   LDA #$04
13:CD0A   8   8   STA $3B           ; Only then advance to the final phase.
13:CD0C   8   8   RTS
```

### 13:CD0D

Press intermediate result.

```asm
; Source    M   X   Instruction       Interpretation
13:CD0D   8   8   LDA $34
13:CD0F   8   8   CMP #$01
13:CD11   8   8   BNE $13:CCE3      ; Until the marker is one the tail toggles both screens.
13:CD13   8   8   LDA #$02
13:CD15   8   8   TRB $00C1         ; From t=582 through t=673 both screens exclude BG2.
13:CD18   8   8   TRB $00C2
13:CD1B   8   8   RTS
```

### 13:CD1C

Press t=675.

```asm
; Source    M   X   Instruction       Interpretation
13:CD1C   8   8   LDA $0B           ; Variant zero signals the stage and selects result one before releasing the record.
13:CD1E   8   8   BNE $13:CD28
13:CD20   8   8   LDA #$01
13:CD22   8   8   STA $1FAF
13:CD25   8   8   INC $1F36
13:CD28   8   8   JSL $02D928
13:CD2C   8   8   RTS
```

### 3C:B942

Volt Kurageil, active core.

```asm
; Source    M   X   Instruction       Interpretation
3C:B942   8   8   JSR $B980         ; The helper calls the submission routine before weapon contact.
3C:B945   8   8   JSL $04CB31
3C:B949   8   8   JSL $04CB74
3C:B94D   8   8   BMI $3C:B967      ; N=1 selects the lethal branch.
3C:B94F   8   8   BNE $3C:B953
3C:B951   8   8   BRA $3C:B97F
```

### 3C:B967

Volt lethal branch.

```asm
; Source    M   X   Instruction       Interpretation
3C:B967   8   8   LDA #$7F          ; Reset the same two progress bytes and issue the player request without the Press floor patch.
3C:B969   8   8   STA $1F45
3C:B96C   8   8   STA $1F4F
3C:B96F   8   8   LDA #$04
3C:B971   8   8   STA $01
3C:B973   8   8   STZ $02
3C:B975   8   8   STZ $03
3C:B977   8   8   STZ $3B
3C:B979   8   8   STZ $34
3C:B97B   8   8   JSL $04D1CA
3C:B97F   8   8   RTS
```

### 3C:B980

Volt submission call.

```asm
; Source    M   X   Instruction       Interpretation
3C:B980   8   8   JSL $02D636       ; The supplied in-range body reaches $02:D68E.
```

### 3C:BBCA

Volt t=1 and toggle tail.

```asm
; Source    M   X   Instruction       Interpretation
3C:BBCA   8   8   STZ $00CB
3C:BBCD   8   8   STZ $00CC
3C:BBD0   8   8   STZ $00CD
3C:BBD3   8   8   STZ $0B
3C:BBD5   8   8   LDA #$02
3C:BBD7   8   8   STA $3B
3C:BBD9   8   8   STZ $1F1F         ; Release the HUD owner.
3C:BBDC   8   8   STZ $1F20
3C:BBDF   8   8   LDA #$1E
3C:BBE1   8   8   STA $39           ; Leave 30 for the subsequent visits.
3C:BBE3   8   8   LDA $38
3C:BBE5   8   8   TSB $11
3C:BBE7   8   8   LDA $00C1
3C:BBEA   8   8   EOR #$02          ; Toggle TM bit one. BG3 remains set on this screen.
3C:BBEC   8   8   STA $00C1
3C:BBEF   8   8   LDA $00C2
3C:BBF2   8   8   EOR #$02          ; Toggle TS bit one. BG3 is already clear here.
3C:BBF4   8   8   STA $00C2
3C:BBF7   8   8   JSL $02D636
3C:BBFB   8   8   RTS
```

### 3C:BBFC

Volt t=2..31.

```asm
; Source    M   X   Instruction       Interpretation
3C:BBFC   8   8   LDA $39           ; Return through the toggle while the old timer is positive.
3C:BBFE   8   8   BEQ $3C:BC04
3C:BC00   8   8   DEC $39
3C:BC02   8   8   BRA $3C:BBE7
```

### 3C:BC04

Volt worker.

```asm
; Source    M   X   Instruction       Interpretation
3C:BC04   8   8   JSL $3FE1C9       ; As in Press, a negative result only advances the selector.
3C:BC08   8   8   LDA $34
3C:BC0A   8   8   BPL $3C:BC11
3C:BC0C   8   8   LDA #$04
3C:BC0E   8   8   STA $3B
3C:BC10   8   8   RTS
```

### 3C:BC11

Volt intermediate result.

```asm
; Source    M   X   Instruction       Interpretation
3C:BC11   8   8   LDA $34           ; Marker one clears both BG2 bits starting t=582.
3C:BC13   8   8   CMP #$01
3C:BC15   8   8   BNE $3C:BBE7
3C:BC17   8   8   LDA #$02
3C:BC19   8   8   TRB $00C1
3C:BC1C   8   8   TRB $00C2
3C:BC1F   8   8   RTS
```

### 3C:BC20

Volt t=675.

```asm
; Source    M   X   Instruction       Interpretation
3C:BC20   8   8   LDA $0B           ; Variant zero signals the stage and selects result two.
3C:BC22   8   8   BNE $3C:BC2C
3C:BC24   8   8   INC $1F36
3C:BC27   8   8   LDA #$02
3C:BC29   8   8   STA $1FAF
3C:BC2C   8   8   JSL $02D928
3C:BC30   8   8   RTS
```

### 08:8334

Reset-copied screen mask publisher at $7E:2334, D=0, DBR=$06.

Executed from `7E:2334` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8334  7E:2334   8   8   LDA $C1
08:8336  7E:2336   8   8   STA $212C         ; Main screen. The probe logs the write through the bank-$06 mirror.
08:8339  7E:2339   8   8   LDA $C2
08:833B  7E:233B   8   8   STA $212D         ; Sub screen. The fixture supplies each observed mask pair after an independent reset copy.
08:833E  7E:233E   8   8   RTS
```

### 02:E8CE

Maoh weapon scan on the main body.

```asm
; Source    M   X   Instruction       Interpretation
02:E8CE   8   8   JSL $04CB74       ; A negative nonzero result branches to the defeat entry. A surviving hit installs a 60-count delay.
02:E8D2   8   8   BEQ $02:E8FF
02:E8D4   8   8   BMI $02:E900
02:E8D6   8   8   LDA #$3C
02:E8D8   8   8   STA $37
02:E8DA   8   8   LDA #$01
02:E8DC   8   8   STA $28
02:E8DE   8   8   BRA $02:E8FF
```

### 02:E900

Maoh starts phase four.

```asm
; Source    M   X   Instruction       Interpretation
02:E900   8   8   LDA #$04          ; Retain the script from the action. Reset both selectors used by the shared worker.
02:E902   8   8   STA $01
02:E904   8   8   STZ $02
02:E906   8   8   STZ $03
02:E908   8   8   STZ $3B
02:E90A   8   8   STZ $34
02:E90C   8   8   RTL
```

### 02:EADB

Maoh t=1.

```asm
; Source    M   X   Instruction       Interpretation
02:EADB   8   8   STZ $00CB         ; Drop the HUD owner and submit. Start the worker on the next visit.
02:EADE   8   8   STZ $00CC
02:EAE1   8   8   STZ $00CD
02:EAE4   8   8   STZ $0B
02:EAE6   8   8   LDA #$02
02:EAE8   8   8   STA $3B
02:EAEA   8   8   STZ $1F1F
02:EAED   8   8   STZ $1F20
02:EAF0   8   8   JSL $02D636
02:EAF4   8   8   RTL
```

### 02:EAF5

Maoh t=2..644.

```asm
; Source    M   X   Instruction       Interpretation
02:EAF5   8   8   JSL $3FE1C9       ; Wait through marker one. Only N=1 leaves this loop.
02:EAF9   8   8   LDA $34
02:EAFB   8   8   BMI $02:EAFF
02:EAFD   8   8   RTL
```

### 02:EAFF

Maoh t=644.

```asm
; Source    M   X   Instruction       Interpretation
02:EAFF   8   8   LDA #$04          ; Load 250 after the final service return.
02:EB01   8   8   STA $3B
02:EB03   8   8   LDA #$FA
02:EB05   8   8   STA $39
02:EB07   8   8   RTL
```

### 02:EB08

Maoh t=645..894.

```asm
; Source    M   X   Instruction       Interpretation
02:EB08   8   8   DEC $39
02:EB0A   8   8   BNE $02:EB25
02:EB0C   8   8   LDA #$01          ; Fall through only on the decrement to zero.
02:EB0E   8   8   STA $1FD3
02:EB11   8   8   DEC $0CC8         ; Decrement the prior byte. Zero becomes $FF. One would disable this slot.
02:EB14   8   8   LDA #$01
02:EB16   8   8   STA $0CD2
02:EB19   8   8   LDA #$06
02:EB1B   8   8   STA $0CC9         ; Install phase six for ID one in the fixed slot. No direct victory increment.
02:EB1E   8   8   STZ $0CCA
02:EB21   8   8   JML $02D928
```

### 02:EB25

Maoh has time remaining.

```asm
; Source    M   X   Instruction       Interpretation
02:EB25   8   8   RTL               ; Return without another body submission.
```

### 3D:F9B1

Hotareeca, active body.

```asm
; Source    M   X   Instruction       Interpretation
3D:F9B1   8   8   JSL $02D636       ; Post the pointer before the local state update and weapon scan.
3D:F9B5   8   8   LDA $3C
3D:F9B7   8   8   BEQ $3D:F9C1
3D:F9B9   8   8   JSR $FC0E
3D:F9BC   8   8   JSR $FBF1
3D:F9BF   8   8   BRA $3D:F9C4
```

### 3D:F9C4

Hotareeca, after the local choice.

```asm
; Source    M   X   Instruction       Interpretation
3D:F9C4   8   8   DEC $3D
3D:F9C6   8   8   LDX $03
3D:F9C8   8   8   JSR ($FB5E,X)
3D:F9CB   8   8   JSL $04CB74       ; The overlap returns N=1.
3D:F9CF   8   8   BMI $3D:F9E4      ; The lethal path skips both the script tick and ordinary player contact.
3D:F9D1   8   8   BEQ $3D:F9D5
3D:F9D3   8   8   INC $36
3D:F9D5   8   8   LDA $36
3D:F9D7   8   8   BEQ $3D:F9DC
3D:F9D9   8   8   JSR $FC33
3D:F9DC   8   8   JSL $04B94A
3D:F9E0   8   8   JML $04CB31
```

### 3D:F9E4

Hotareeca on t=0.

```asm
; Source    M   X   Instruction       Interpretation
3D:F9E4   8   8   JSR $FC1E         ; Choose the replacement image after posting the body address.
3D:F9E7   8   8   LDA #$04
3D:F9E9   8   8   STA $01
3D:F9EB   8   8   STA $1F54         ; Publish phase four for other readers.
3D:F9EE   8   8   STZ $02
3D:F9F0   8   8   STZ $1F55
3D:F9F3   8   8   STZ $03
3D:F9F5   8   8   STZ $1F56
3D:F9F8   8   8   RTL
```

### 3D:FC1E

Choose a direction.

```asm
; Source    M   X   Instruction       Interpretation
3D:FC1E   8   8   SEP #$20
3D:FC20   8   8   JSL $04D308
3D:FC24   8   8   CMP #$10          ; The sign of the byte subtraction controls BPL.
3D:FC26   8   8   BPL $3D:FC2C
3D:FC28   8   8   LDA #$05          ; Player 96 pixels to the right, script five.
3D:FC2A   8   8   BRA $3D:FC2E
```

### 3D:FC2C

Opposite choice and shared installer.

```asm
; Source    M   X   Instruction       Interpretation
3D:FC2C   8   8   LDA #$06          ; Player 96 pixels to the left, script six.
3D:FC2E   8   8   JSL $04B967       ; This is the second installer call during the supplied combat visit.
3D:FC32   8   8   RTS
```

### 3D:FBAC

Hotareeca t=1.

```asm
; Source    M   X   Instruction       Interpretation
3D:FBAC   8   8   STZ $3E
3D:FBAE   8   8   STZ $3F
3D:FBB0   8   8   LDA #$01
3D:FBB2   8   8   STA $0B           ; Set the variant to one.
3D:FBB4   8   8   JSL $02E0BA
3D:FBB8   8   8   LDA #$1E
3D:FBBA   8   8   STA $39           ; Overwrite the common delay with 30 after returning from initialization.
3D:FBBC   8   8   RTL
```

### 3D:FBBD

Hotareeca t=2..674.

```asm
; Source    M   X   Instruction       Interpretation
3D:FBBD   8   8   JML $02E0E6       ; The first service dispatch occurs on t=32.
```

### 3D:FBC1

Hotareeca t=675.

```asm
; Source    M   X   Instruction       Interpretation
3D:FBC1   8   8   LDX $1FAE
3D:FBC4   8   8   LDA $890B,X
3D:FBC7   8   8   JSL $0084BC       ; The fixture sets the native command suppression bit before dispatch.
3D:FBCB   8   8   STZ $0B
3D:FBCD   8   8   REP #$10
3D:FBCF   8  16   LDX #$00A0
3D:FBD2   8  16   LDY #$001C
3D:FBD5   8  16   JSL $01804A       ; Pass 16-bit X and Y to the palette helper.
3D:FBD9   8  16   SEP #$10
3D:FBDB   8   8   LDA #$81
3D:FBDD   8   8   TRB $1F5F
3D:FBE0   8   8   STZ $1F2C
3D:FBE3   8   8   LDA #$01
3D:FBE5   8   8   JSL $04D5E5
3D:FBE9   8   8   JSL $04D1EF       ; Release control before retiring. There is no direct stage-completion increment.
3D:FBED   8   8   JML $02D928
```

## Sources

- `docs/parity/native-code/x3/x3-actor-5d.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-actor-50.md`
- `docs/parity/native-code/x3/x3-actor-hotareeca.md`
- `docs/parity/native-code/x3/x3-actor-5a.md`
- `docs/parity/native-code/x3/x3-actor-4a.md`
- `docs/parity/native-code/x3/x3-shared-0096f6.md`
- `docs/parity/native-code/x3/x3-shared-3fe2fc.md`
- `docs/parity/native-code/x3/x3-shared-3fe34a.md`
- `docs/parity/native-code/x3/x3-shared-3fe2d3.md`
- `docs/parity/native-code/x3/x3-shared-00dd55.md`
- `docs/parity/native-code/x3/x3-shared-02d5da.md`
- `docs/parity/native-code/x3/x3-interrupts.md`
- `docs/parity/native-code/x3/x3-boss-victory.md`
- `docs/parity/native-code/x3/x3-buster-hit.md`
- `XSharp.Bosses.X3/PressDisposer.cs`
- `XSharp.Bosses.X3/Godkarmachine.cs`
- `XSharp.Bosses.X3/VoltKurageil.cs`
- `XSharp.Enemies.X3/Enemies/Functional/Hotareeca.cs`
- `XSharp.Enemies.X3/Enemies/Functional/X3RoomDefeat.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Boss.cs`
- `tools/parity/test_x3_banks3c_3f.py`

## Open questions

- Regression. test_x3_background_defeat.py uses initialized bodies in supplied late-combat states, $09CC=t, other main actors disabled, no competing player shots and $1FB2 bit zero set. The Press preparation reuses press_core, whose device command is intercepted. Player execution is limited to pending controls and the first two victory visits. Probe checks actual queue counts, image pointers from $03:8EF9 and the two stores copied to $7E:2334. No child rendering, HDMA override, actual NMI admission or final pixels are inferred.
- Clock. P is the post to task $20. Supply one admission after each actor pass using the worker status transitions verified separately in test_x3_banks3c_3f.py. Across all five fixtures, 43 periodic burst requests span P+1 through P+487. A request need not allocate after the pool fills. Moving requests occur on multiples of four from P+1 through P+246, except in stage zero. Marker one appears at P+489. The standard palette task restores after the actor on P+520 and the next check reads $FF on P+521. Bodies still polling reach marker $FF on P+581.
- Press and Volt. Damage rows $1B and $1A. No image pointer is queued even though the empty-return path runs once per visit through t=31 and twice on 32..581. Initial TM/TS are $13/$13 and $17/$13. Odd visits through t=581 give $11/$11 and $15/$11 respectively. Even visits restore the initial values. Clearing starts t=582 and the final mask write is t=673. P=93, bursts 94..580, moving requests 96..336, last palette restore after 613, final marker 674 and result 675. The player first selects $1A on 676 and executes $04:9D12 on 677.
- Press control. Seed both mirrors with $17. Two HP leaves one HP, +$37=60, $1FA9/$1FAA=$04/$04 and TM/TS=$15/$17. A lethal hit instead clears those flags and gives $13/$13. On t=1 program 13 replaces 14 foreground words at $7E:6D82..6D9D, $2A9/$2AA times twelve/$2AF becoming $2A/$2B times twelve/$2C. The position (5656,1736) generates two 56-byte transfer requests at VRAM words $5302 and $5322.
- Godkarmachine. Row $14. At t=0 the queue points to the existing group $69 image zero, packed address $10:CCC4 in the supplied script. P=94, moving requests 96..340, bursts 95..581, last submission 582. The t=583 marker one only clears BG2 in TM. TM/TS go from $13/$13 to $11/$13. t=613 signals with marker one, task status five and $1F45/$1F4F=$7F/$7F. Player visits 614 and 615 select and dispatch $1A. The original task would restore after t=614 if admissions continue. The body has already retired. A separate test injects marker values zero, one, two, $7F, $80 and $FF.
- Maoh. Row $10. The existing group $45 image six at t=0 packs $0F:B7B1. P=63, bursts 64..550, no moving request, last submission 551, hide 552, last palette restore after 583, final marker 644. At 894 the fixture gives $1FD3=1, fixed slot $FF,6,0 with ID one and $1F36 still zero. This ends the body timeline.
- Hotareeca. Row $1A. At t=0 the second selector install occurs after the weapon hit. Player X minus body X of -96 and +96 select scripts six and five respectively, marker $80 and timer 12. The old pointer now resolves to group $23 images $0B and $0A at $0E:CA2E and $0E:C9A1. With the player on the left the worker dates match Press. The last submission is t=581. Room cleanup on t=675 leaves $1F36 zero.
- XSharp. PressDisposer.BackgroundVisible uses invincibility and global frame parity. VoltKurageil.BackgroundVisible is false and OnDying sets the sprite visible. Godkarmachine.BackgroundVisible uses the fusion phase, invincibility and parity. These switches alone cannot describe independent TM and TS changes or a positive status followed by a 30-visit delay. Compare the full handoff through Boss.Die and its freeze callback before aligning the generic non-X1 counter of 542 to these visits. Hotareeca instead follows X3RoomDefeat. Check its periodic request count and first image separately from room completion.

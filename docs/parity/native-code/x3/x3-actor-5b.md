# X3 — Actor $5B in Doppler II, capture and paired floor hazards

One type 3 ID $5B placement occurs in stage $0B index 40 at $3C:F6EE, subtype 0 and (2752,1920), between ID 7 doors at X 2552 and 3064. The actor waits for scene release, flies in, patrols, then dives or sends a returning child. A dive can hold the player or pick up a floor type. Distinct pairs produce one of three hazards. Zero has an extra pursuit before shared defeat. The later $4A at (4384,384) is the separately registered Volt Kurageil.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor $5B direct page | +$01 | 1 | Main mode, even offset 0 through $0A. | `08:91F2`, `08:92E4`, `08:932B` |
| Actor $5B direct page | +$02 | 1 | Entry or combat action. Combat uses even values through $10. | `08:9226`, `08:92FE`, `08:93E8`, `08:9881` |
| Actor $5B direct page | +$03 | 1 | Launch substep 0, 2, 4 or 6. Floor transition uses 0 and 2. | `08:9483`, `08:9526` |
| Actor $5B direct page | +$05 | 2 | Integer X, offset for the floor probe. | `08:9286`, `08:92C9`, `08:98D3` |
| Actor $5B direct page | +$08 | 2 | World Y used in patrol and pursuit. | `08:928F`, `08:9378`, `08:9515` |
| Actor $5B direct page | +$0B | 1 | Set to 2 on common defeat. | `08:9615` |
| Actor $5B direct page | +$0F | 1 | Animation marker. Bit 6 triggers shot and bit 7 advances sequences. | `08:940A`, `08:94D3`, `08:952A` |
| Actor $5B direct page | +$11 | 1 | Mask $40 indicates facing and $0E clears on hit. | `08:927C`, `08:9325`, `08:961D`, `08:9785` |
| Actor $5B direct page | +$1A | 2 | Signed 8.8 horizontal velocity. | `08:9294`, `08:93BA`, `08:97FF` |
| Actor $5B direct page | +$1C | 2 | Signed 8.8 vertical velocity, subtracted during ascent. | `08:97D5`, `08:9939`, `08:9953` |
| Actor $5B direct page | +$1E | 1 | Signed vertical speed increment. Word XOR preserves adjacent +1F. | `08:9795`, `08:97C3` |
| Actor $5B direct page | +$1F | 1 | Signed horizontal increment of 64 or -64. | `08:9791`, `08:97EF` |
| Actor $5B direct page | +$20 | 2 | Local record address $ED48 in bank $06. | `08:9299` |
| Actor $5B direct page | +$26 | 1 | Contact 8 changes to 4 at capture. | `08:926C`, `08:988D` |
| Actor $5B direct page | +$27 | 1 | HP starts at 32. Zero triggers defeat on the no-hit path. | `08:9270`, `08:930B` |
| Actor $5B direct page | +$28 | 1 | Receiver saved at $1F57 and changed to 1 on hit. | `08:9265`, `08:9321` |
| Actor $5B direct page | +$2B | 1 | Terrain bits 0 and 1 indicate sides, bit 2 floor. | `08:93B4`, `08:96E3` |
| Actor $5B direct page | +$30 | 1 | Mode 6 countdown. | `08:9207` |
| Actor $5B direct page | +$33 | 1 | Sign bit bypasses the mode 6 countdown. | `08:9203` |
| Actor $5B direct page | +$34 | 1 | Negative advances defeat and ends auxiliary tracking. | `08:962F`, `01:FB07` |
| Actor $5B direct page | +$35 | 1 | Patrol phase 0, 2 or 4. | `08:9797`, `08:97D7`, `08:9808` |
| Actor $5B direct page | +$36 | 1 | Animation latch. Child sets $80 on return. | `08:93FC`, `08:94CF`, `08:94E2`, `08:B2DD` |
| Actor $5B direct page | +$37 | 1 | Hit timer cleared on setup and set to 60 on hit. | `08:9272`, `08:931D` |
| Actor $5B direct page | +$38 | 1 | Saved attribute mask $29. | `08:927A`, `08:961B` |
| Actor $5B direct page | +$39 | 2 | Patrol countdown word. Capture reuses bytes as timer and pulse count. Defeat reuses both as counters. | `08:97A6`, `08:936F`, `08:9885`, `08:9889` |
| Actor $5B direct page | +$3B | 1 | Escape sample count cleared on defeat then used for defeat step. | `08:991A`, `08:95E6`, `08:9331` |
| Actor $5B direct page | +$3C | 1 | Escape window of 30 updates. | `08:9891`, `08:991C`, `08:9928` |
| Actor $5B direct page | +$3D | 1 | Stored type 1 to 3, zero if empty. Cleared after pairing. | `08:92EA`, `08:93E4`, `08:95AF`, `08:95D1` |
| WRAM bank $7F | +$CD90 | 4 | Saved player X and Y words. Capture offsets X. Trap stores the original pair. | `08:98AD`, `08:98B4`, `08:9421`, `08:B4D8`, `08:B4DF` |
| WRAM bank $7F | +$CD94 | 1 | Shared steering period. | `08:924D`, `08:B1B7` |
| WRAM bank $7F | +$CD95 | 1 | Latest sampled type, independent of retained +3D. | `08:98E9`, `08:95AB` |
| WRAM bank $7F | +$CD96 | 1 | Last probe index forwarded to hazard. | `08:98E0`, `08:9A13` |
| WRAM bank $7F | +$CDA0 | 15 | Mutable floor cells. Zero means empty. | `08:923F`, `08:98E5`, `08:B234`, `08:B427` |
| WRAM bank $7F | +$CDC0 | 32 | Saved 16-word buffer. | `08:92D2`, `08:9579` |
| WRAM bank $7F | +$CAC0 | 32 | Working buffer restored during pair handling. | `08:92D6`, `08:9902`, `08:957D` |
| Low WRAM | +$00AC | 2 | Newly pressed samples. Body combines both bytes. Trap masks only directions. | `08:9912`, `08:9915`, `08:B583` |
| Low WRAM | +$09FF | 1 | Player HP set to 1 on pursuit floor contact. | `08:96F7` |
| Low WRAM | +$0A8E | 1 | Nonzero selects Zero pursuit and skips X release. | `08:95F7`, `08:965B` |
| Low WRAM | +$1F54 | 3 | Mode, action and substep mirrors. Children detect defeat here. | `08:9339`, `08:933E`, `08:9343`, `08:B273`, `08:B329` |
| Low WRAM | +$1F5F | 1 | Set bit 0 on entry. Clear bit 7 on defeat and mask $81 on X route. | `08:9248`, `08:9655`, `08:9668` |
| Low WRAM | +$1FAE | 1 | Stage data index subject to Vile-dependent substitution. | `00:C4E2`, `00:C4F2` |
| Auxiliary $26 direct page | +$1A | 2 | Parent direct page used as a wide index. | `08:9979`, `01:FAEE` |
| Projectile $28 direct page | +$0B | 1 | Floor cell index or shot ordinal 3 through 0. | `08:9A17`, `08:B423`, `08:B5D0` |
| Projectile $28 direct page | +$36 | 1 | Saved floor byte reused as a latch in subtype 4. | `08:B22E`, `08:B366`, `08:B377`, `08:B425` |
| Projectile $28 direct page | +$37 | 1 | Even subtype. Value 8 enters mode 2 directly. | `08:9999`, `08:99D4`, `08:99E7`, `08:99F9`, `08:B5BC` |
| Projectile $28 direct page | +$38 | 2 | Parent direct page for aimed return. | `08:99C1`, `08:9A22`, `08:B551` |
| Projectile $28 direct page | +$3A | 2 | Third hazard countdown word. Secondary shots reuse bytes as lifetime and escape count. | `08:B3FF`, `08:B40E`, `08:B4A7`, `08:B58A` |
| Projectile $28 direct page | +$3C | 1 | Burst ordinal on emitter and escape window on secondary shots. | `08:B409`, `08:B5EB`, `08:B58C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FAE5` | `CE FC` | `80` | `80:FCCE` | `80:DD24` | Word at byte displacement $B6. Selector $5B. |
| `80:FCCF` | `F2 91 08` | encoded | `08:91F2` | `80:FCCE` | Far transfer to the assigned controller |
| `08:91F7` | `26 92` | `08` | `08:9226` | `08:91F4` | Word at byte displacement $00. Entry. |
| `08:91F9` | `F6 92` | `08` | `08:92F6` | `08:91F4` | Word at byte displacement $02. Active. |
| `08:91FB` | `E6 95` | `08` | `08:95E6` | `08:91F4` | Word at byte displacement $04. Defeat. |
| `08:91FD` | `03 92` | `08` | `08:9203` | `08:91F4` | Word at byte displacement $06. Common countdown. |
| `08:91FF` | `0F 92` | `08` | `08:920F` | `08:91F4` | Word at byte displacement $08. Resume. |
| `08:9201` | `15 92` | `08` | `08:9215` | `08:91F4` | Word at byte displacement $0A. Alternate update. |
| `08:922B` | `31 92` | `08` | `08:9231` | `08:9228` | Word at byte displacement $00. Wait. |
| `08:922D` | `5A 92` | `08` | `08:925A` | `08:9228` | Word at byte displacement $02. Delay and initialize. |
| `08:922F` | `B2 92` | `08` | `08:92B2` | `08:9228` | Word at byte displacement $04. Approach. |
| `08:934E` | `60 93` | `08` | `08:9360` | `08:9300` | Word at byte displacement $00. Patrol. |
| `08:9350` | `93 93` | `08` | `08:9393` | `08:9300` | Word at byte displacement $02. Dive. |
| `08:9352` | `F4 93` | `08` | `08:93F4` | `08:9300` | Word at byte displacement $04. Hold. |
| `08:9354` | `61 94` | `08` | `08:9461` | `08:9300` | Word at byte displacement $06. Release. |
| `08:9356` | `6E 94` | `08` | `08:946E` | `08:9300` | Word at byte displacement $08. Rise. |
| `08:9358` | `83 94` | `08` | `08:9483` | `08:9300` | Word at byte displacement $0A. Launch. |
| `08:935A` | `26 95` | `08` | `08:9526` | `08:9300` | Word at byte displacement $0C. First type. |
| `08:935C` | `65 95` | `08` | `08:9565` | `08:9300` | Word at byte displacement $0E. Paired types. |
| `08:935E` | `DA 95` | `08` | `08:95DA` | `08:9300` | Word at byte displacement $10. Pair while holding. |
| `08:9488` | `90 94` | `08` | `08:9490` | `08:9485` | Word at byte displacement $00. Approach. |
| `08:948A` | `C2 94` | `08` | `08:94C2` | `08:9485` | Word at byte displacement $02. Issue shot. |
| `08:948C` | `E2 94` | `08` | `08:94E2` | `08:9485` | Word at byte displacement $04. Wait for return. |
| `08:948E` | `F3 94` | `08` | `08:94F3` | `08:9485` | Word at byte displacement $06. Recover. |
| `08:95EB` | `F7 95` | `08` | `08:95F7` | `08:95E8` | Word at byte displacement $00. Check player. |
| `08:95ED` | `23 96` | `08` | `08:9623` | `08:95E8` | Word at byte displacement $02. Delay. |
| `08:95EF` | `3D 96` | `08` | `08:963D` | `08:95E8` | Word at byte displacement $04. Finish. |
| `08:95F1` | `71 96` | `08` | `08:9671` | `08:95E8` | Word at byte displacement $06. Remove. |
| `08:95F3` | `75 96` | `08` | `08:9675` | `08:95E8` | Word at byte displacement $08. Zero alignment. |
| `08:95F5` | `B8 96` | `08` | `08:96B8` | `08:95E8` | Word at byte displacement $0A. Zero pursuit. |
| `08:97DC` | `E2 97` | `08` | `08:97E2` | `08:97D9` | Word at byte displacement $00. Accelerate. |
| `08:97DE` | `0B 98` | `08` | `08:980B` | `08:97D9` | Word at byte displacement $02. Coast. |
| `08:97E0` | `32 98` | `08` | `08:9832` | `08:97D9` | Word at byte displacement $04. Brake. |
| `80:F573` | `68 F6` | `80` | `80:F668` | `80:DB1B` | Word at byte displacement $4C. Auxiliary $26. |
| `01:FAB4` | `BA FA` | `01` | `01:FABA` | `01:FAB1` | Word at byte displacement $00. Initialize. |
| `01:FAB6` | `C4 FA` | `01` | `01:FAC4` | `01:FAB1` | Word at byte displacement $02. Follow. |
| `01:FAB8` | `EC FA` | `01` | `01:FAEC` | `01:FAB1` | Word at byte displacement $04. Defeat. |
| `80:F928` | `01 FA` | `80` | `80:FA01` | `80:DCBD` | Word at byte displacement $50. Hostile $28. |
| `08:B19E` | `AA B1` | `08` | `08:B1AA` | `08:B19B` | Word at byte displacement $00. Initialize. |
| `08:B1A0` | `64 B2` | `08` | `08:B264` | `08:B19B` | Word at byte displacement $02. Active. |
| `08:B1A2` | `16 B5` | `08` | `08:B516` | `08:B19B` | Word at byte displacement $04. Remove. |
| `08:B1A4` | `64 B2` | `08` | `08:B264` | `08:B19B` | Word at byte displacement $06. Active. |
| `08:B1A6` | `64 B2` | `08` | `08:B264` | `08:B19B` | Word at byte displacement $08. Active. |
| `08:B1A8` | `64 B2` | `08` | `08:B264` | `08:B19B` | Word at byte displacement $0A. Active. |
| `08:B1AF` | `B7 B1` | `08` | `08:B1B7` | `08:B1AC` | Word at byte displacement $00. Returning shot. |
| `08:B1B1` | `08 B2` | `08` | `08:B208` | `08:B1AC` | Word at byte displacement $02. Sum 3. |
| `08:B1B3` | `12 B2` | `08` | `08:B212` | `08:B1AC` | Word at byte displacement $04. Sum 4. |
| `08:B1B5` | `1C B2` | `08` | `08:B21C` | `08:B1AC` | Word at byte displacement $06. Sum 5. |
| `08:B269` | `73 B2` | `08` | `08:B273` | `08:B266` | Word at byte displacement $00. Returning shot. |
| `08:B26B` | `E7 B2` | `08` | `08:B2E7` | `08:B266` | Word at byte displacement $02. Sum 3. |
| `08:B26D` | `29 B3` | `08` | `08:B329` | `08:B266` | Word at byte displacement $04. Sum 4. |
| `08:B26F` | `BE B3` | `08` | `08:B3BE` | `08:B266` | Word at byte displacement $06. Sum 5. |
| `08:B271` | `30 B4` | `08` | `08:B430` | `08:B266` | Word at byte displacement $08. Secondary trap. |
| `08:B291` | `95 B2` | `08` | `08:B295` | `08:B282` | Word at byte displacement $00. Outbound. |
| `08:B293` | `BF B2` | `08` | `08:B2BF` | `08:B282` | Word at byte displacement $02. Returning. |
| `06:ED73` | `79 ED` | `06` | `06:ED79` | `08:98F8` | Word at byte displacement $00. Type 1. |
| `06:ED75` | `81 ED` | `06` | `06:ED81` | `08:98F8` | Word at byte displacement $02. Type 2. |
| `06:ED77` | `89 ED` | `06` | `06:ED89` | `08:98F8` | Word at byte displacement $04. Type 3. |
| `08:B354` | `5A B3` | `08` | `08:B35A` | `08:B33C` | Word at byte displacement $00. Delay. |
| `08:B356` | `6F B3` | `08` | `08:B36F` | `08:B33C` | Word at byte displacement $02. Pulse. |
| `08:B358` | `9A B3` | `08` | `08:B39A` | `08:B33C` | Word at byte displacement $04. Recovery. |
| `08:B3DE` | `E4 B3` | `08` | `08:B3E4` | `08:B3CF` | Word at byte displacement $00. Delay. |
| `08:B3E0` | `FD B3` | `08` | `08:B3FD` | `08:B3CF` | Word at byte displacement $02. Burst. |
| `08:B3E2` | `1F B4` | `08` | `08:B41F` | `08:B3CF` | Word at byte displacement $04. Release. |
| `08:B447` | `51 B4` | `08` | `08:B451` | `08:B43C` | Word at byte displacement $00. Scatter. |
| `08:B449` | `7C B4` | `08` | `08:B47C` | `08:B43C` | Word at byte displacement $02. Fly. |
| `08:B44B` | `BE B4` | `08` | `08:B4BE` | `08:B43C` | Word at byte displacement $04. Wait. |
| `08:B44D` | `F1 B4` | `08` | `08:B4F1` | `08:B43C` | Word at byte displacement $06. Hold. |
| `08:B44F` | `0D B5` | `08` | `08:B50D` | `08:B43C` | Word at byte displacement $08. Retire. |
| `80:F669` | `AF FA 01` | encoded | `01:FAAF` | `80:F668` | Auxiliary $26 bridge |
| `80:FA02` | `99 B1 08` | encoded | `08:B199` | `80:FA01` | Hostile $28 bridge |
| `08:929E` | `5E 99` | `08` | `08:995E` | `08:929D` | Allocate follower |
| `08:94CD` | `7F 99` | `08` | `08:997F` | `08:94CC` | Attempt a returning projectile |
| `08:944E` | `12 99` | `08` | `08:9912` | `08:944D` | Check escape window |
| `08:93D4` | `C1 98` | `08` | `08:98C1` | `08:93D3` | Read floor cell |
| `08:95BF` | `EC 99` | `08` | `08:99EC` | `08:95BE` | Pair 2 and 3 |
| `08:95C4` | `C7 99` | `08` | `08:99C7` | `08:95C3` | Pair 1 and 2 |
| `08:95C9` | `DA 99` | `08` | `08:99DA` | `08:95C8` | Pair 1 and 3 |
| `08:96FD` | `97 DC 04` | encoded | `04:DC97` | `08:96FC` | Zero pursuit event |
| `08:9961` | `59 D8 02` | encoded | `02:D859` | `08:9960` | Request small actor, X wide |
| `08:9982` | `DE D8 02` | encoded | `02:D8DE` | `08:9981` | Request hostile actor, X wide |
| `08:B40C` | `A0 B5` | `08` | `08:B5A0` | `08:B40B` | Allocate a burst |
| `08:B4F6` | `83 B5` | `08` | `08:B583` | `08:B4F5` | Check directional escape |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DD20

Slot dispatch

```asm
; Source    M   X   Instruction       Interpretation
80:DD20   8   8   LDA $0A
80:DD22   8   8   ASL A
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Double +0A and select the program-bank word.
```

### 80:FCCE

Bank $80 veneer

```asm
; Source    M   X   Instruction       Interpretation
80:FCCE   8   8   JSL $0891F2       ; Return from a long call before the local RTS.
80:FCD2   8   8   RTS
```

### 00:C4E2

Select stage data

```asm
; Source    M   X   Instruction       Interpretation
00:C4E2   8   8   STA $1FAE
00:C4E5   8   8   CMP #$0B
00:C4E7   8   8   BNE $00:C4F5
00:C4E9   8   8   LDA $1FD8
00:C4EC   8   8   BIT #$10          ; Bit $10 set keeps $0B. Clear selects $0E.
00:C4EE   8   8   BNE $00:C4F5
00:C4F0   8   8   LDA #$0E
00:C4F2   8   8   STA $1FAE
```

### 08:91F2

Main mode

```asm
; Source    M   X   Instruction       Interpretation
08:91F2   8   8   LDX $01
08:91F4   8   8   JMP ($91F7,X)     ; Use +01 directly as a byte offset into six words.
```

### 08:9203

Mode 6

```asm
; Source    M   X   Instruction       Interpretation
08:9203   8   8   LDA $33
08:9205   8   8   BMI $08:920B
08:9207   8   8   DEC $30           ; Negative +33 bypasses the decrement and goes to the common handler.
08:9209   8   8   BNE $08:9222
08:920B   8   8   JML $02DB3F
```

### 08:920F

Resume

```asm
; Source    M   X   Instruction       Interpretation
08:920F   8   8   LDA #$02
08:9211   8   8   STA $01           ; Set mode 2.
08:9213   8   8   BRA $08:9222
```

### 08:9215

Alternate update

```asm
; Source    M   X   Instruction       Interpretation
08:9215   8   8   JSL $02DDFE
08:9219   8   8   LDA $01
08:921B   8   8   CMP #$04          ; Resulting mode 4 jumps to local defeat setup.
08:921D   8   8   BNE $08:9222
08:921F   8   8   JMP $9329
```

### 08:9222

Resume active logic

```asm
; Source    M   X   Instruction       Interpretation
08:9222   8   8   JML $0892F6       ; Rejoin mode 2.
```

### 08:9226

Entry phases

```asm
; Source    M   X   Instruction       Interpretation
08:9226   8   8   LDX $02
08:9228   8   8   JMP ($922B,X)     ; Use +02 for wait, initialization or approach.
```

### 08:9231

Seed arena

```asm
; Source    M   X   Instruction       Interpretation
08:9231   8   8   LDA $0040
08:9234   8   8   BNE $08:9259      ; Wait while $0040 is set.
08:9236   8   8   LDA #$02
08:9238   8   8   STA $02
08:923A   8   8   LDX #$0E
08:923C   8   8   LDA $ED5A,X
08:923F   8   8   STA $7FCDA0,X     ; Copy 15 cells in reverse index order from $06:ED5A. The row is 1,2,3 repeated five times.
08:9243   8   8   DEX
08:9244   8   8   BPL $08:923C
08:9246   8   8   LDA #$01
08:9248   8   8   TSB $1F5F
08:924B   8   8   LDA #$08
08:924D   8   8   STA $7FCD94       ; Seed shared steering period at 8.
08:9251   8   8   LDA #$1E
08:9253   8   8   STA $39           ; Begin 30-update wait.
08:9255   8   8   JSL $04D1CA
08:9259   8   8   RTL
```

### 08:925A

Delay

```asm
; Source    M   X   Instruction       Interpretation
08:925A   8   8   LDA $39
08:925C   8   8   BEQ $08:9261      ; Test for zero before decrement.
08:925E   8   8   DEC $39
08:9260   8   8   RTL
```

### 08:9261

Install stats and place actor

```asm
; Source    M   X   Instruction       Interpretation
08:9261   8   8   JSL $02E15C
08:9265   8   8   LDA $28
08:9267   8   8   STA $1F57         ; Save receiver in $1F57.
08:926A   8   8   LDA #$08
08:926C   8   8   STA $26           ; Replace record contact 1 with 8 and set HP to 32.
08:926E   8   8   LDA #$20
08:9270   8   8   STA $27
08:9272   8   8   STZ $37
08:9274   8   8   LDA #$06
08:9276   8   8   STA $12
08:9278   8   8   LDA #$29
08:927A   8   8   STA $38
08:927C   8   8   STA $11
08:927E   8   8   REP #$21
08:9280  16   8   LDA #$0140
08:9283  16   8   ADC $1E5D
08:9286  16   8   STA $05           ; Set position at camera (+320,+64), then speed X to -$0300.
08:9288  16   8   LDA #$0040
08:928B  16   8   CLC
08:928C  16   8   ADC $1E60
08:928F  16   8   STA $08
08:9291  16   8   LDA #$FD00
08:9294  16   8   STA $1A
08:9296  16   8   LDA #$ED48
08:9299  16   8   STA $20           ; Select the $06:ED48 records.
08:929B  16   8   SEP #$20
08:929D   8   8   JSR $995E         ; Follower creation returns with wide indexes.
```

### 08:92A0

Enable approach

```asm
; Source    M   X   Instruction       Interpretation
08:92A0   8  16   LDA #$04
08:92A2   8  16   STA $02           ; Advance +02 to 4 and clear mode and substep.
08:92A4   8  16   STZ $01
08:92A6   8  16   STZ $03
08:92A8   8  16   LDA #$00
08:92AA   8  16   JSL $04B967
08:92AE   8  16   JML $04B94A
```

### 08:92B2

Approach update

```asm
; Source    M   X   Instruction       Interpretation
08:92B2   8   8   JSR $92BD         ; Move before animation and visibility.
08:92B5   8   8   JSL $02D636
08:92B9   8   8   JML $04B94A
```

### 08:92BD

Cross entrance threshold

```asm
; Source    M   X   Instruction       Interpretation
08:92BD   8   8   JSL $02D7F3
08:92C1   8   8   REP #$21
08:92C3  16   8   LDA $1E5D
08:92C6  16   8   ADC #$00C0
08:92C9  16   8   CMP $05
08:92CB  16   8   BMI $08:92F3      ; While X exceeds camera X + 192, skip activation.
08:92CD  16   8   LDX #$00
08:92CF  16   8   LDA $0480,X
08:92D2  16   8   STA $7FCDC0,X
08:92D6  16   8   STA $7FCAC0,X     ; Copy 16 words from $0480 to saved and working buffers.
08:92DA  16   8   INX
08:92DB  16   8   INX
08:92DC  16   8   CPX #$20
08:92DE  16   8   BNE $08:92CF
08:92E0  16   8   SEP #$20
08:92E2   8   8   LDA #$02
08:92E4   8   8   STA $01           ; Enter mode 2 with no stored type.
08:92E6   8   8   STZ $02
08:92E8   8   8   STZ $03
08:92EA   8   8   STZ $3D
08:92EC   8   8   JSL $04D1EF
08:92F0   8   8   JSR $9781         ; Initialize patrol.
08:92F3   8   8   SEP #$20
08:92F5   8   8   RTS
```

### 08:92F6

Main update

```asm
; Source    M   X   Instruction       Interpretation
08:92F6   8   8   JSL $04D8D5
08:92FA   8   8   JSL $02DF64
08:92FE   8   8   LDX $02
08:9300   8   8   JSR ($934E,X)     ; Call one of nine actions.
08:9303   8   8   JSL $04CB74
08:9307   8   8   BMI $08:9329      ; Negative result from $04:CB74 leads to defeat. Zero falls through to the HP check.
08:9309   8   8   BNE $08:9315
08:930B   8   8   LDA $27
08:930D   8   8   BEQ $08:9329
08:930F   8   8   JSL $04CB31       ; Run passive contact on survival.
08:9313   8   8   BRA $08:9337
```

### 08:9315

Positive hit result

```asm
; Source    M   X   Instruction       Interpretation
08:9315   8   8   LDA #$21
08:9317   8   8   JSL $018000
08:931B   8   8   LDA #$3C
08:931D   8   8   STA $37           ; Set flash timer to 60.
08:931F   8   8   LDA #$01
08:9321   8   8   STA $28
08:9323   8   8   LDA #$0E
08:9325   8   8   TRB $11           ; Clear attribute mask $0E.
08:9327   8   8   BRA $08:9337
```

### 08:9329

Defeat setup and shared tail

```asm
; Source    M   X   Instruction       Interpretation
08:9329   8   8   LDA #$04
08:932B   8   8   STA $01           ; Enter mode 4 and clear action, substep and defeat step.
08:932D   8   8   STZ $02
08:932F   8   8   STZ $03
08:9331   8   8   STZ $3B
08:9333   8   8   JSL $04D1CA
08:9337   8   8   LDA $01
08:9339   8   8   STA $1F54         ; Mirror mode, action and substep to $1F54..56 before animation and visibility.
08:933C   8   8   LDA $02
08:933E   8   8   STA $1F55
08:9341   8   8   LDA $03
08:9343   8   8   STA $1F56
08:9346   8   8   JSL $02D636
08:934A   8   8   JML $04B94A
```

### 08:9360

Patrol timer

```asm
; Source    M   X   Instruction       Interpretation
08:9360   8   8   JSL $02D78E
08:9364   8   8   JSR $97AF         ; Steer after moving.
08:9367   8   8   LDA $39
08:9369   8   8   ORA $3A
08:936B   8   8   BEQ $08:9373
08:936D   8   8   REP #$20          ; Decrement +39 as a word. Decisions resume on a later invocation.
08:936F  16   8   DEC $39
08:9371  16   8   BRA $08:9390
```

### 08:9373

Player height

```asm
; Source    M   X   Instruction       Interpretation
08:9373   8   8   REP #$20
08:9375  16   8   LDA $09E0
08:9378  16   8   CMP $08
08:937A  16   8   SEP #$20
08:937C   8   8   BCS $08:9381
08:937E   8   8   JMP $9942         ; A player above the actor selects the aimed launch approach.
```

### 08:9381

Capture corridor

```asm
; Source    M   X   Instruction       Interpretation
08:9381   8   8   LDY #$30
08:9383   8   8   JSL $02DA99       ; Test -48 <= player X minus actor X < 48.
08:9387   8   8   BCS $08:9390
08:9389   8   8   JSL $02E13F
08:938D   8   8   JMP $9858         ; Face the player and check the allowed dive angles.
```

### 08:9390

Patrol exit

```asm
; Source    M   X   Instruction       Interpretation
08:9390  16   8   SEP #$20          ; Normalize accumulator width for either incoming path.
08:9392   8   8   RTS
```

### 08:9393

Dive collision priority

```asm
; Source    M   X   Instruction       Interpretation
08:9393   8   8   JSL $02D78E
08:9397   8   8   LDA $09DA
08:939A   8   8   CMP #$74
08:939C   8   8   BEQ $08:93B0      ; Player state $74 or nonzero $0A43 skips capture.
08:939E   8   8   LDA $0A43
08:93A1   8   8   BNE $08:93B0
08:93A3   8   8   REP #$10
08:93A5   8  16   LDX #$09D8
08:93A8   8  16   JSL $04CC5C       ; Test contact with player slot $09D8 before terrain.
08:93AC   8  16   SEP #$10
08:93AE   8   8   BCS $08:93D0
08:93B0   8   8   JSL $04C0F7
08:93B4   8   8   LDA $2B
08:93B6   8   8   BIT #$03
08:93B8   8   8   BEQ $08:93BE
08:93BA   8   8   STZ $1A           ; Stop at sides.
08:93BC   8   8   STZ $1B
08:93BE   8   8   BIT #$04
08:93C0   8   8   BNE $08:93D3
08:93C2   8   8   REP #$20
08:93C4  16   8   LDA $08
08:93C6  16   8   CMP #$07A0
08:93C9  16   8   SEP #$20
08:93CB   8   8   BCC $08:93F3
08:93CD   8   8   JMP $9930         ; Without a floor hit, Y >= $07A0 forces ascent.
```

### 08:93D0

Begin capture

```asm
; Source    M   X   Instruction       Interpretation
08:93D0   8   8   JMP $987F         ; Transfer to hold setup.
```

### 08:93D3

Read floor

```asm
; Source    M   X   Instruction       Interpretation
08:93D3   8   8   JSR $98C1
08:93D6   8   8   BEQ $08:93CD      ; Empty cells lead to ascent.
08:93D8   8   8   LDA $3D
08:93DA   8   8   BEQ $08:93E0      ; Occupied +3D selects action $0E.
08:93DC   8   8   LDA #$0E
08:93DE   8   8   BRA $08:93E8
```

### 08:93E0

Remember type

```asm
; Source    M   X   Instruction       Interpretation
08:93E0   8   8   LDA $7FCD95
08:93E4   8   8   STA $3D           ; Save first type and select action $0C.
08:93E6   8   8   LDA #$0C
08:93E8   8   8   STA $02
08:93EA   8   8   JSR $98EE         ; Update working buffer from the stored type.
08:93ED   8   8   LDA #$01
08:93EF   8   8   JSL $04B967
08:93F3   8   8   RTS
```

### 08:93F4

First hold marker

```asm
; Source    M   X   Instruction       Interpretation
08:93F4   8   8   LDA $36
08:93F6   8   8   BNE $08:940A
08:93F8   8   8   LDA $0F
08:93FA   8   8   BPL $08:9416      ; Wait for negative marker.
08:93FC   8   8   INC $36
08:93FE   8   8   LDA #$3C
08:9400   8   8   STA $39           ; Reload hold timer to 60 and select script $0D if a type is stored.
08:9402   8   8   LDA $3D
08:9404   8   8   BEQ $08:940A
08:9406   8   8   LDA #$0D
08:9408   8   8   BRA $08:9412
```

### 08:940A

Subsequent markers

```asm
; Source    M   X   Instruction       Interpretation
08:940A   8   8   LDA $0F           ; Test the marker before script $0C.
08:940C   8   8   BPL $08:9416
08:940E   8   8   LDA #$0C
08:9410   8   8   BRA $08:9412
```

### 08:9412

Attach player

```asm
; Source    M   X   Instruction       Interpretation
08:9412   8   8   JSL $04B967
08:9416   8   8   REP #$20
08:9418  16   8   LDA $05
08:941A  16   8   STA $09DD         ; Copy body X and saved Y to player coordinates.
08:941D  16   8   LDA $7FCD92
08:9421  16   8   STA $09E0
08:9424  16   8   SEP #$20
08:9426   8   8   LDA $3D
08:9428   8   8   BEQ $08:9432
08:942A   8   8   LDA #$10
08:942C   8   8   STA $02           ; A stored type redirects to combined hold and pair action $10.
08:942E   8   8   STZ $03
08:9430   8   8   BRA $08:9460
```

### 08:9432

Drain or escape

```asm
; Source    M   X   Instruction       Interpretation
08:9432   8   8   DEC $39
08:9434   8   8   BNE $08:944D
08:9436   8   8   LDA #$5A
08:9438   8   8   STA $39           ; Reload 90 on expiry.
08:943A   8   8   DEC $3A
08:943C   8   8   BEQ $08:9452      ; Release on the last count before applying another damage pulse.
08:943E   8   8   JSL $04D034
08:9442   8   8   JSL $04CD6A
08:9446   8   8   LDA $09FF
08:9449   8   8   AND #$7F
08:944B   8   8   BEQ $08:9452      ; Also release on zero low-seven-bit HP.
08:944D   8   8   JSR $9912         ; Test newly pressed samples.
08:9450   8   8   BCC $08:9460
08:9452   8   8   JSL $04D0C0       ; Release and enter action 6.
08:9456   8   8   LDA #$06
08:9458   8   8   STA $02
08:945A   8   8   LDA #$03
08:945C   8   8   JSL $04B967
08:9460   8   8   RTS
```

### 08:9461

Finish hold

```asm
; Source    M   X   Instruction       Interpretation
08:9461   8   8   LDA $0F
08:9463   8   8   BPL $08:9460      ; Wait for bit 7 before returning upward.
08:9465   8   8   LDA #$00
08:9467   8   8   JSL $04B967
08:946B   8   8   JMP $9930
```

### 08:946E

Rise

```asm
; Source    M   X   Instruction       Interpretation
08:946E   8   8   JSL $02D812
08:9472   8   8   REP #$20
08:9474  16   8   LDA $08
08:9476  16   8   CMP #$0740
08:9479  16   8   SEP #$20
08:947B   8   8   BPL $08:9482      ; Continue while Y >= $0740.
08:947D   8   8   STZ $02
08:947F   8   8   JMP $9781
```

### 08:9482

Continue ascent

```asm
; Source    M   X   Instruction       Interpretation
08:9482   8   8   RTS               ; Leave action intact until next update.
```

### 08:9483

Launch dispatch

```asm
; Source    M   X   Instruction       Interpretation
08:9483   8   8   LDX $03
08:9485   8   8   JMP ($9488,X)     ; Select one of four substeps.
```

### 08:9490

Approach

```asm
; Source    M   X   Instruction       Interpretation
08:9490   8   8   JSL $02E13F
08:9494   8   8   LDY #$A0
08:9496   8   8   JSL $02DA99       ; Test both axes at radius $A0.
08:949A   8   8   BCS $08:94A2
08:949C   8   8   JSL $02DAB8
08:94A0   8   8   BCC $08:94B5
08:94A2   8   8   JSL $02D78E
08:94A6   8   8   JSL $04C0F7
08:94AA   8   8   LDA $2B
08:94AC   8   8   BEQ $08:94B4
08:94AE   8   8   LDA #$06
08:94B0   8   8   STA $03           ; Terrain can skip launch and enter recovery with +36 nonzero.
08:94B2   8   8   STA $36
08:94B4   8   8   RTS
```

### 08:94B5

Prepare launch

```asm
; Source    M   X   Instruction       Interpretation
08:94B5   8   8   LDA #$02          ; Set substep 2, clear latch and start script 4.
08:94B7   8   8   STA $03
08:94B9   8   8   STZ $36
08:94BB   8   8   LDA #$04
08:94BD   8   8   JSL $04B967
08:94C1   8   8   RTS
```

### 08:94C2

Send returning child

```asm
; Source    M   X   Instruction       Interpretation
08:94C2   8   8   LDA $36
08:94C4   8   8   BNE $08:94D3
08:94C6   8   8   LDA $0F
08:94C8   8   8   BIT #$40
08:94CA   8   8   BEQ $08:94E1      ; Check bit 6.
08:94CC   8   8   JSR $997F         ; Attempt to allocate $28.
08:94CF   8   8   INC $36           ; Advance +36 even on allocation failure.
08:94D1   8   8   BRA $08:94E1
```

### 08:94D3

Enter wait

```asm
; Source    M   X   Instruction       Interpretation
08:94D3   8   8   LDA $0F           ; Bit 7 gates entry to substep 4 and script 5.
08:94D5   8   8   BPL $08:94E1
08:94D7   8   8   LDA #$04
08:94D9   8   8   STA $03
08:94DB   8   8   LDA #$05
08:94DD   8   8   JSL $04B967
08:94E1   8   8   RTS
```

### 08:94E2

Await return

```asm
; Source    M   X   Instruction       Interpretation
08:94E2   8   8   LDA $36
08:94E4   8   8   BPL $08:94F2      ; The child sets bit 7 of parent +36 on contact.
08:94E6   8   8   LDA #$06
08:94E8   8   8   STA $03           ; Enter recovery and clear latch.
08:94EA   8   8   STZ $36
08:94EC   8   8   LDA #$06
08:94EE   8   8   JSL $04B967
08:94F2   8   8   RTS
```

### 08:94F3

Start recovery

```asm
; Source    M   X   Instruction       Interpretation
08:94F3   8   8   LDA $36
08:94F5   8   8   BNE $08:9506
08:94F7   8   8   LDA $0F
08:94F9   8   8   BPL $08:9506
08:94FB   8   8   INC $36           ; Latch script 0 on the first negative marker with +36 clear.
08:94FD   8   8   LDA #$00
08:94FF   8   8   JSL $04B967
08:9503   8   8   SEP #$20
08:9505   8   8   RTS
```

### 08:9506

Descend

```asm
; Source    M   X   Instruction       Interpretation
08:9506   8   8   REP #$20
08:9508  16   8   LDA #$0740
08:950B  16   8   CMP $08
08:950D  16   8   BCC $08:9515      ; At Y <= $0740 increment twice, including equality.
08:950F  16   8   INC $08
08:9511  16   8   INC $08
08:9513  16   8   BRA $08:9503
```

### 08:9515

Clamp

```asm
; Source    M   X   Instruction       Interpretation
08:9515  16   8   STA $08           ; Set Y=$0740. Only resume patrol when +36 is set.
08:9517  16   8   SEP #$20
08:9519   8   8   LDA $36
08:951B   8   8   BEQ $08:9503
08:951D   8   8   STZ $02
08:951F   8   8   STZ $03
08:9521   8   8   STZ $36
08:9523   8   8   JMP $9781
```

### 08:9526

First type

```asm
; Source    M   X   Instruction       Interpretation
08:9526   8   8   LDA $03
08:9528   8   8   BNE $08:953D
08:952A   8   8   LDA $0F
08:952C   8   8   BPL $08:953C      ; Wait for marker before substep 2 and timer 4.
08:952E   8   8   LDA #$02
08:9530   8   8   STA $03
08:9532   8   8   LDA #$04
08:9534   8   8   STA $39
08:9536   8   8   LDA #$0C
08:9538   8   8   JSL $04B967
08:953C   8   8   RTS
```

### 08:953D

Poll first buffer change

```asm
; Source    M   X   Instruction       Interpretation
08:953D   8   8   DEC $39
08:953F   8   8   BNE $08:9564
08:9541   8   8   LDA #$04
08:9543   8   8   STA $39
08:9545   8   8   REP #$30
08:9547  16  16   LDA #$0010
08:954A  16  16   STA $0008
08:954D  16  16   LDX #$0180
08:9550  16  16   JSL $02E016       ; Call $02:E016 every four updates with X=$0180 and $0008=16.
08:9554  16  16   SEP #$30
08:9556   8   8   BCS $08:9564      ; Carry set waits. Clear starts script 3 and action 6 retaining +3D.
08:9558   8   8   LDA #$06
08:955A   8   8   STA $02
08:955C   8   8   STZ $03
08:955E   8   8   LDA #$03
08:9560   8   8   JSL $04B967
08:9564   8   8   RTS
```

### 08:9565

Pair transition

```asm
; Source    M   X   Instruction       Interpretation
08:9565   8   8   LDA $03
08:9567   8   8   BNE $08:9590
08:9569   8   8   LDA $0F
08:956B   8   8   BPL $08:953C      ; Wait for marker.
08:956D   8   8   LDA #$02
08:956F   8   8   STA $03
08:9571   8   8   LDA #$04
08:9573   8   8   STA $39
08:9575   8   8   REP #$20
08:9577  16   8   LDX #$00
08:9579  16   8   LDA $7FCDC0,X
08:957D  16   8   STA $7FCAC0,X     ; Restore 16 saved words to the working buffer.
08:9581  16   8   INX
08:9582  16   8   INX
08:9583  16   8   CPX #$20
08:9585  16   8   BNE $08:9579
08:9587  16   8   SEP #$20
08:9589   8   8   LDA #$0D
08:958B   8   8   JSL $04B967
08:958F   8   8   RTS
```

### 08:9590

Classify pair

```asm
; Source    M   X   Instruction       Interpretation
08:9590   8   8   DEC $39
08:9592   8   8   BNE $08:95D9
08:9594   8   8   LDA #$04
08:9596   8   8   STA $39
08:9598   8   8   REP #$30
08:959A  16  16   LDA #$0010
08:959D  16  16   STA $0008
08:95A0  16  16   LDX #$0180
08:95A3  16  16   JSL $02E016       ; Poll the same service every four updates.
08:95A7  16  16   SEP #$30
08:95A9   8   8   BCS $08:95D9
08:95AB   8   8   LDA $7FCD95
08:95AF   8   8   CMP $3D
08:95B1   8   8   BEQ $08:95CB      ; Equal types skip the child. Otherwise add them.
08:95B3   8   8   CLC
08:95B4   8   8   ADC $3D
08:95B6   8   8   CMP #$03
08:95B8   8   8   BEQ $08:95C3
08:95BA   8   8   CMP #$04
08:95BC   8   8   BEQ $08:95C8
08:95BE   8   8   JSR $99EC         ; Sum 5 produces subtype 6.
08:95C1   8   8   BRA $08:95CB
```

### 08:95C3

First combination

```asm
; Source    M   X   Instruction       Interpretation
08:95C3   8   8   JSR $99C7         ; Sum 3 produces subtype 2.
08:95C6   8   8   BRA $08:95CB
```

### 08:95C8

Second combination and shared finish

```asm
; Source    M   X   Instruction       Interpretation
08:95C8   8   8   JSR $99DA         ; Sum 4 produces subtype 4.
08:95CB   8   8   LDA #$06
08:95CD   8   8   STA $02           ; Every branch returns to action 6 and discards the stored type.
08:95CF   8   8   STZ $03
08:95D1   8   8   STZ $3D
08:95D3   8   8   LDA #$03
08:95D5   8   8   JSL $04B967
08:95D9   8   8   RTS
```

### 08:95DA

Pair while holding

```asm
; Source    M   X   Instruction       Interpretation
08:95DA   8   8   JSR $9565
08:95DD   8   8   LDA $3D
08:95DF   8   8   BNE $08:95E5
08:95E1   8   8   JSL $04D0C0       ; Release only once +3D clears.
08:95E5   8   8   RTS
```

### 08:95E6

Defeat dispatch

```asm
; Source    M   X   Instruction       Interpretation
08:95E6   8   8   LDX $3B
08:95E8   8   8   JMP ($95EB,X)     ; Use +3B for six defeat steps.
```

### 08:95F7

Select route

```asm
; Source    M   X   Instruction       Interpretation
08:95F7   8   8   LDA $0A8E
08:95FA   8   8   BEQ $08:9608
08:95FC   8   8   LDA #$08
08:95FE   8   8   STA $3B           ; Nonzero $0A8E selects step 8 for Zero.
08:9600   8   8   LDA #$00
08:9602   8   8   JSL $04B967
08:9606   8   8   BRA $08:961B
```

### 08:9608

Common defeat

```asm
; Source    M   X   Instruction       Interpretation
08:9608   8   8   STZ $00CB
08:960B   8   8   STZ $00CC
08:960E   8   8   STZ $00CD
08:9611   8   8   LDA #$02
08:9613   8   8   STA $3B           ; Set step 2 and +0B to 2 then wait 30.
08:9615   8   8   STA $0B
08:9617   8   8   LDA #$1E
08:9619   8   8   STA $39
08:961B   8   8   LDA $38
08:961D   8   8   TSB $11           ; Merge saved attributes before animation.
08:961F   8   8   JML $02D636
```

### 08:9623

Defeat delay

```asm
; Source    M   X   Instruction       Interpretation
08:9623   8   8   LDA $39
08:9625   8   8   BEQ $08:962B      ; Test for zero before decrement.
08:9627   8   8   DEC $39
08:9629   8   8   BRA $08:961F
```

### 08:962B

Poll effect

```asm
; Source    M   X   Instruction       Interpretation
08:962B   8   8   JSL $3FE1C9
08:962F   8   8   LDA $34
08:9631   8   8   BMI $08:9634      ; Wait for negative +34 after $3F:E1C9.
08:9633   8   8   RTL
```

### 08:9634

Second delay

```asm
; Source    M   X   Instruction       Interpretation
08:9634   8   8   LDA #$04
08:9636   8   8   STA $3B           ; Enter step 4 for 60 updates.
08:9638   8   8   LDA #$3C
08:963A   8   8   STA $39
08:963C   8   8   RTL
```

### 08:963D

Finalization

```asm
; Source    M   X   Instruction       Interpretation
08:963D   8   8   DEC $39
08:963F   8   8   BNE $08:963C
08:9641   8   8   REP #$10
08:9643   8  16   LDX #$00A0
08:9646   8  16   LDY #$001C
08:9649   8  16   JSL $01804A       ; Pass wide indexes to $01:804A.
08:964D   8  16   SEP #$10
08:964F   8   8   LDA #$06
08:9651   8   8   STA $3B
08:9653   8   8   LDA #$80
08:9655   8   8   TRB $1F5F         ; Clear bit 7 of $1F5F.
08:9658   8   8   STZ $1F2C
08:965B   8   8   LDA $0A8E
08:965E   8   8   BEQ $08:9662      ; X receives an extra release.
08:9660   8   8   BRA $08:9671
```

### 08:9662

Release and remove

```asm
; Source    M   X   Instruction       Interpretation
08:9662   8   8   JSL $04D1EF
08:9666   8   8   LDA #$81
08:9668   8   8   TRB $1F5F         ; Clear $81 of $1F5F.
08:966B   8   8   LDA #$17
08:966D   8   8   JSL $0084BC
08:9671   8   8   JML $02D928       ; Shared retirement.
```

### 08:9675

Zero alignment

```asm
; Source    M   X   Instruction       Interpretation
08:9675   8   8   JSR $972E
08:9678   8   8   REP #$20
08:967A  16   8   LDA $08
08:967C  16   8   CMP #$0742
08:967F  16   8   BPL $08:968F      ; For Y >= $0742 choose 0 to -3. For Y below $073E choose 0 to +3.
08:9681  16   8   CMP #$073E
08:9684  16   8   BPL $08:96A3
08:9686  16   8   JSL $04BE35
08:968A  16   8   AND #$0003
08:968D  16   8   BRA $08:969A
```

### 08:968F

Correct overshoot

```asm
; Source    M   X   Instruction       Interpretation
08:968F  16   8   JSL $04BE35       ; Negate a random two-bit value and add to Y.
08:9693  16   8   AND #$0003
08:9696  16   8   EOR #$FFFF
08:9699  16   8   INC A
08:969A  16   8   CLC
08:969B  16   8   ADC $08
08:969D  16   8   STA $08
08:969F  16   8   SEP #$20
08:96A1   8   8   BRA $08:96B0
```

### 08:96A3

Begin pursuit

```asm
; Source    M   X   Instruction       Interpretation
08:96A3  16   8   SEP #$20          ; In band, face and aim then enter the shared visual tail.
08:96A5   8   8   JSL $02E13F
08:96A9   8   8   LDA #$0A
08:96AB   8   8   STA $3B
08:96AD   8   8   JSR $9706
08:96B0   8   8   JSL $04B94A
08:96B4   8   8   JML $02D636
```

### 08:96B8

Pursuit update

```asm
; Source    M   X   Instruction       Interpretation
08:96B8   8   8   JSR $972E
08:96BB   8   8   JSL $02D78E
08:96BF   8   8   LDA $3A
08:96C1   8   8   INC $3A
08:96C3   8   8   AND #$03
08:96C5   8   8   BNE $08:96DF      ; Only every fourth old counter value permits retargeting.
08:96C7   8   8   JSL $04BE35
08:96CB   8   8   STA $0000
08:96CE   8   8   AND #$03
08:96D0   8   8   BNE $08:96DC
08:96D2   8   8   LDA $0000
08:96D5   8   8   AND #$1F
08:96D7   8   8   JSR $970A         ; Random direction when the draw has low two bits clear.
08:96DA   8   8   BRA $08:96DF
```

### 08:96DC

Pursuit ground contact

```asm
; Source    M   X   Instruction       Interpretation
08:96DC   8   8   JSR $9706
08:96DF   8   8   JSL $04C0F7
08:96E3   8   8   LDA $2B
08:96E5   8   8   BEQ $08:9703
08:96E7   8   8   BIT #$03
08:96E9   8   8   BEQ $08:96EF
08:96EB   8   8   STZ $1A           ; Clear X speed on sides.
08:96ED   8   8   STZ $1B
08:96EF   8   8   LDA $2B
08:96F1   8   8   BIT #$04
08:96F3   8   8   BEQ $08:9703
08:96F5   8   8   LDA #$01
08:96F7   8   8   STA $09FF         ; Set player HP to 1 on floor contact.
08:96FA   8   8   LDA #$0E
08:96FC   8   8   JSL $04DC97       ; Invoke $04:DC97 with $0E then jump to common defeat setup.
08:9700   8   8   JMP $9608
```

### 08:9703

Pursuit continues

```asm
; Source    M   X   Instruction       Interpretation
08:9703   8   8   JMP $96B0         ; Keep pursuing until floor contact.
```

### 08:9706

Select vector

```asm
; Source    M   X   Instruction       Interpretation
08:9706   8   8   JSL $04D308
08:970A   8   8   ASL A             ; Direction times four selects a vector.
08:970B   8   8   ASL A
08:970C   8   8   TAX
08:970D   8   8   REP #$20
08:970F  16   8   LDA $E18E,X
08:9712  16   8   BPL $08:9718      ; Preserve sign of negative components by rotating right with carry.
08:9714  16   8   SEC
08:9715  16   8   ROR A
08:9716  16   8   BRA $08:9719
```

### 08:9718

Halve components

```asm
; Source    M   X   Instruction       Interpretation
08:9718  16   8   LSR A             ; Logical shift for nonnegative X.
08:9719  16   8   STA $1A
08:971B  16   8   LDA $E190,X
08:971E  16   8   BPL $08:9724
08:9720  16   8   SEC
08:9721  16   8   ROR A
08:9722  16   8   BRA $08:9725
```

### 08:9724

Vertical component

```asm
; Source    M   X   Instruction       Interpretation
08:9724  16   8   LSR A
08:9725  16   8   STA $1C           ; Store halved Y and restore byte width.
08:9727  16   8   SEP #$20
08:9729   8   8   RTS
```

### 08:972E

Defeat effect

```asm
; Source    M   X   Instruction       Interpretation
08:972E   8   8   LDA $39
08:9730   8   8   INC A
08:9731   8   8   AND #$03
08:9733   8   8   STA $39
08:9735   8   8   BNE $08:9780      ; Issue on counter wrap modulo four.
08:9737   8   8   REP #$20
08:9739  16   8   JSL $04BE35
08:973D  16   8   AND #$001F
08:9740  16   8   STA $0000
08:9743  16   8   JSL $04BE35
08:9747  16   8   AND #$001F
08:974A  16   8   STA $0002
08:974D  16   8   LDA $0000
08:9750  16   8   AND #$0001
08:9753  16   8   BEQ $08:975F
08:9755  16   8   LDA $0000
08:9758  16   8   EOR #$FFFF
08:975B  16   8   INC A
08:975C  16   8   STA $0000
08:975F  16   8   LDA $0002
08:9762  16   8   AND #$0001
08:9765  16   8   BEQ $08:9771
08:9767  16   8   LDA $0002
08:976A  16   8   EOR #$FFFF
08:976D  16   8   INC A
08:976E  16   8   STA $0002
08:9771  16   8   STZ $0004
08:9774  16   8   LDA #$00C0
08:9777  16   8   STA $0006
08:977A  16   8   SEP #$20
08:977C   8   8   JSL $02DF8A       ; Pass randomized signed offsets to $02:DF8A.
08:9780   8   8   RTS
```

### 08:9781

Select heading

```asm
; Source    M   X   Instruction       Interpretation
08:9781   8   8   JSL $02E13F
08:9785   8   8   LDA $11
08:9787   8   8   BIT #$40
08:9789   8   8   BEQ $08:978F      ; Choose signed step by facing.
08:978B   8   8   LDA #$40
08:978D   8   8   BRA $08:9791
```

### 08:978F

Reset patrol

```asm
; Source    M   X   Instruction       Interpretation
08:978F   8   8   LDA #$C0
08:9791   8   8   STA $1F
08:9793   8   8   LDA #$20
08:9795   8   8   STA $1E
08:9797   8   8   STZ $35
08:9799   8   8   JSL $04BE35       ; Choose one word at $06:ED52, giving 30, 60, 90 or 120 updates.
08:979D   8   8   AND #$03
08:979F   8   8   ASL A
08:97A0   8   8   TAX
08:97A1   8   8   REP #$20
08:97A3  16   8   LDA $ED52,X
08:97A6  16   8   STA $39
08:97A8  16   8   STZ $1A
08:97AA  16   8   STZ $1C
08:97AC  16   8   SEP #$20
08:97AE   8   8   RTS
```

### 08:97AF

Vertical oscillation

```asm
; Source    M   X   Instruction       Interpretation
08:97AF   8   8   REP #$20
08:97B1  16   8   LDA $1C
08:97B3  16   8   BPL $08:97B9
08:97B5  16   8   EOR #$FFFF
08:97B8  16   8   INC A
08:97B9  16   8   CMP #$0100
08:97BC  16   8   BCC $08:97C5
08:97BE  16   8   LDA $1E
08:97C0  16   8   EOR #$00C0        ; At speed magnitude >= $0100, XOR $C0 to switch between +32 and -32.
08:97C3  16   8   STA $1E
08:97C5  16   8   LDA $1E
08:97C7  16   8   AND #$00FF
08:97CA  16   8   BIT #$0080
08:97CD  16   8   BEQ $08:97D2
08:97CF  16   8   ORA #$FF00
08:97D2  16   8   CLC
08:97D3  16   8   ADC $1C
08:97D5  16   8   STA $1C
08:97D7  16   8   LDX $35
08:97D9  16   8   JMP ($97DC,X)     ; Dispatch phase +35 with wide accumulator.
```

### 08:97E2

Accelerate

```asm
; Source    M   X   Instruction       Interpretation
08:97E2  16   8   LDA $1A
08:97E4  16   8   BPL $08:97EA
08:97E6  16   8   EOR #$FFFF
08:97E9  16   8   INC A
08:97EA  16   8   CMP #$0200
08:97ED  16   8   BCS $08:9804      ; Switch to coasting at magnitude $0200. Otherwise add the signed step.
08:97EF  16   8   LDA $1F
08:97F1  16   8   AND #$00FF
08:97F4  16   8   BIT #$0080
08:97F7  16   8   BEQ $08:97FC
08:97F9  16   8   ORA #$FF00
08:97FC  16   8   CLC
08:97FD  16   8   ADC $1A
08:97FF  16   8   STA $1A
08:9801  16   8   SEP #$20
08:9803   8   8   RTS
```

### 08:9804

Coast

```asm
; Source    M   X   Instruction       Interpretation
08:9804  16   8   SEP #$20
08:9806   8   8   LDA #$02
08:9808   8   8   STA $35           ; Set phase 2.
08:980A   8   8   RTS
```

### 08:980B

Left bound

```asm
; Source    M   X   Instruction       Interpretation
08:980B  16   8   REP #$20
08:980D  16   8   LDA $1A
08:980F  16   8   BPL $08:981A
08:9811  16   8   LDA $05           ; A leftward patrol turns below X $0A40.
08:9813  16   8   CMP #$0A40
08:9816  16   8   BCC $08:9821
08:9818  16   8   BRA $08:982F
```

### 08:981A

Right bound

```asm
; Source    M   X   Instruction       Interpretation
08:981A  16   8   LDA $05
08:981C  16   8   CMP #$0BC0
08:981F  16   8   BCC $08:982F
08:9821  16   8   LDA $1F
08:9823  16   8   EOR #$0080        ; A rightward patrol turns at X $0BC0. XOR $80 to reverse the step.
08:9826  16   8   STA $1F
08:9828  16   8   SEP #$20
08:982A   8   8   LDA #$04
08:982C   8   8   STA $35
08:982E   8   8   RTS
```

### 08:982F

Continue coasting

```asm
; Source    M   X   Instruction       Interpretation
08:982F  16   8   SEP #$20          ; Return in byte mode.
08:9831   8   8   RTS
```

### 08:9832

Brake

```asm
; Source    M   X   Instruction       Interpretation
08:9832  16   8   REP #$20          ; Add reversed step until horizontal speed reaches zero.
08:9834  16   8   LDA $1A
08:9836  16   8   BEQ $08:984D
08:9838  16   8   LDA $1F
08:983A  16   8   AND #$00FF
08:983D  16   8   BIT #$0080
08:9840  16   8   BEQ $08:9845
08:9842  16   8   ORA #$FF00
08:9845  16   8   CLC
08:9846  16   8   ADC $1A
08:9848  16   8   STA $1A
08:984A  16   8   SEP #$20
08:984C   8   8   RTS
```

### 08:984D

Change heading

```asm
; Source    M   X   Instruction       Interpretation
08:984D  16   8   SEP #$20          ; Flip facing and resume phase zero.
08:984F   8   8   LDA $11
08:9851   8   8   EOR #$40
08:9853   8   8   STA $11
08:9855   8   8   STZ $35
08:9857   8   8   RTS
```

### 08:9858

Dive vector

```asm
; Source    M   X   Instruction       Interpretation
08:9858   8   8   JSL $04D308
08:985C   8   8   TAY
08:985D   8   8   CLC
08:985E   8   8   ADC #$08
08:9860   8   8   AND #$1F
08:9862   8   8   BIT #$10
08:9864   8   8   BEQ $08:987E      ; Reject if bit 4 is clear after rotating by eight modulo 32.
08:9866   8   8   TYA
08:9867   8   8   ASL A
08:9868   8   8   ASL A
08:9869   8   8   TAX
08:986A   8   8   REP #$20
08:986C  16   8   LDA $E18E,X
08:986F  16   8   ASL A
08:9870  16   8   STA $1A
08:9872  16   8   LDA $E190,X
08:9875  16   8   ASL A
08:9876  16   8   STA $1C
08:9878  16   8   SEP #$20
08:987A   8   8   LDA #$02
08:987C   8   8   STA $02           ; Use doubled components for action 2.
08:987E   8   8   RTS
```

### 08:987F

Hold initialization

```asm
; Source    M   X   Instruction       Interpretation
08:987F   8   8   LDA #$04
08:9881   8   8   STA $02           ; Enter action 4 with initial timer 30, pulse count 8 and damage 4.
08:9883   8   8   LDA #$1E
08:9885   8   8   STA $39
08:9887   8   8   LDA #$08
08:9889   8   8   STA $3A
08:988B   8   8   LDA #$04
08:988D   8   8   STA $26
08:988F   8   8   LDA #$1E
08:9891   8   8   STA $3C
08:9893   8   8   STZ $3B
08:9895   8   8   STZ $36
08:9897   8   8   JSL $04D034       ; Reserve player and save offset X and original Y.
08:989B   8   8   LDY #$00
08:989D   8   8   LDA $11
08:989F   8   8   BIT #$40
08:98A1   8   8   BEQ $08:98A5
08:98A3   8   8   LDY #$02
08:98A5   8   8   REP #$21
08:98A7  16   8   LDA $09DD
08:98AA  16   8   ADC $ED6F,Y
08:98AD  16   8   STA $7FCD90
08:98B1  16   8   LDA $09E0
08:98B4  16   8   STA $7FCD92
08:98B8  16   8   SEP #$20
08:98BA   8   8   LDA #$01
08:98BC   8   8   JSL $04B967
08:98C0   8   8   RTS
```

### 08:98C1

Right probe

```asm
; Source    M   X   Instruction       Interpretation
08:98C1   8   8   REP #$20
08:98C3  16   8   LDA $11
08:98C5  16   8   BIT #$0040
08:98C8  16   8   BEQ $08:98CF
08:98CA  16   8   LDA #$0010        ; Offset X by +16.
08:98CD  16   8   BRA $08:98D2
```

### 08:98CF

Left probe and shared lookup

```asm
; Source    M   X   Instruction       Interpretation
08:98CF  16   8   LDA #$FFF0        ; Offset X by -16.
08:98D2  16   8   CLC
08:98D3  16   8   ADC $05
08:98D5  16   8   SEC
08:98D6  16   8   SBC #$0A10        ; Subtract $0A10 then divide by 32 with logical shifts.
08:98D9  16   8   LSR A
08:98DA  16   8   LSR A
08:98DB  16   8   LSR A
08:98DC  16   8   LSR A
08:98DD  16   8   LSR A
08:98DE  16   8   SEP #$20
08:98E0   8   8   STA $7FCD96       ; Save byte index without bounds check.
08:98E4   8   8   TAX
08:98E5   8   8   LDA $7FCDA0,X     ; Return zero flag from cell read.
08:98E9   8   8   STA $7FCD95
08:98ED   8   8   RTS
```

### 08:98EE

Apply stored type

```asm
; Source    M   X   Instruction       Interpretation
08:98EE   8   8   LDA $3D
08:98F0   8   8   REP #$30
08:98F2  16  16   DEC A
08:98F3  16  16   AND #$0003
08:98F6  16  16   ASL A
08:98F7  16  16   TAY
08:98F8  16  16   LDA $ED73,Y       ; Use ((type - 1) AND 3) times two to select a bank $06 pointer.
08:98FB  16  16   TAY
08:98FC  16  16   LDX #$0006
08:98FF  16  16   LDA $0000,Y
08:9902  16  16   STA $7FCAC0,X     ; Copy four words to working offsets 6 through 12.
08:9906  16  16   INY
08:9907  16  16   INY
08:9908  16  16   INX
08:9909  16  16   INX
08:990A  16  16   CPX #$000E
08:990D  16  16   BNE $08:98FF
08:990F  16  16   SEP #$30
08:9911   8   8   RTS
```

### 08:9912

Escape input

```asm
; Source    M   X   Instruction       Interpretation
08:9912   8   8   LDA $00AC         ; OR both new-press bytes. Any nonzero sample counts once.
08:9915   8   8   ORA $00AD
08:9918   8   8   BEQ $08:991C
08:991A   8   8   INC $3B
08:991C   8   8   DEC $3C
08:991E   8   8   BNE $08:992C
08:9920   8   8   LDA $3B
08:9922   8   8   CMP #$08
08:9924   8   8   BPL $08:992E      ; Require eight samples when 30 updates expire. Reset on miss.
08:9926   8   8   LDA #$1E
08:9928   8   8   STA $3C
08:992A   8   8   STZ $3B
08:992C   8   8   CLC
08:992D   8   8   RTS
```

### 08:992E

Escape accepted

```asm
; Source    M   X   Instruction       Interpretation
08:992E   8   8   SEC               ; Set carry.
08:992F   8   8   RTS
```

### 08:9930

Begin ascent

```asm
; Source    M   X   Instruction       Interpretation
08:9930   8   8   LDA #$08          ; Action 8 clears horizontal speed and sets upward speed $0200.
08:9932   8   8   STA $02
08:9934   8   8   REP #$20
08:9936  16   8   LDA #$0200
08:9939  16   8   STA $1C
08:993B  16   8   STZ $1A
08:993D  16   8   SEP #$20
08:993F   8   8   STZ $36
08:9941   8   8   RTS
```

### 08:9942

Start approach

```asm
; Source    M   X   Instruction       Interpretation
08:9942   8   8   JSL $04D308       ; Copy aim vector and select action $0A, substep zero.
08:9946   8   8   ASL A
08:9947   8   8   ASL A
08:9948   8   8   TAX
08:9949   8   8   REP #$20
08:994B  16   8   LDA $E18E,X
08:994E  16   8   STA $1A
08:9950  16   8   LDA $E190,X
08:9953  16   8   STA $1C
08:9955  16   8   SEP #$20
08:9957   8   8   LDA #$0A
08:9959   8   8   STA $02
08:995B   8   8   STZ $03
08:995D   8   8   RTS
```

### 08:995E

Allocate follower

```asm
; Source    M   X   Instruction       Interpretation
08:995E   8   8   REP #$10
08:9960   8  16   JSL $02D859       ; Request small slot with wide indexes.
08:9964   8  16   BNE $08:997E
08:9966   8  16   INC $0000,X
08:9969   8  16   LDA #$26
08:996B   8  16   STA $000A,X       ; Set ID $26.
08:996E   8  16   STZ $0018,X
08:9971   8  16   LDA $16
08:9973   8  16   STA $0016,X
08:9976   8  16   REP #$20
08:9978  16  16   TDC
08:9979  16  16   STA $001A,X       ; Set child +1A to parent direct page. Indexes remain wide.
08:997C  16  16   SEP #$20
08:997E   8  16   RTS
```

### 08:997F

Allocate returning child

```asm
; Source    M   X   Instruction       Interpretation
08:997F   8   8   REP #$10
08:9981   8  16   JSL $02D8DE
08:9985   8  16   BNE $08:99C4      ; Skip on failure.
08:9987   8  16   INC $0000,X
08:998A   8  16   LDA #$28
08:998C   8  16   STA $000A,X       ; Set ID $28 with +37 zero.
08:998F   8  16   LDA $18
08:9991   8  16   STA $0018,X
08:9994   8  16   LDA $16
08:9996   8  16   STA $0016,X
08:9999   8  16   STZ $0037,X
08:999C   8  16   LDY #$0000
08:999F   8  16   LDA $11
08:99A1   8  16   ORA $38
08:99A3   8  16   STA $0011,X
08:99A6   8  16   BIT #$40
08:99A8   8  16   BEQ $08:99AD
08:99AA   8  16   LDY #$0002
08:99AD   8  16   REP #$21
08:99AF  16  16   LDA $05
08:99B1  16  16   ADC $ED69,Y       ; Apply facing offset +24 or -24 and Y+4.
08:99B4  16  16   STA $0005,X
08:99B7  16  16   LDA $08
08:99B9  16  16   CLC
08:99BA  16  16   ADC $ED6D
08:99BD  16  16   STA $0008,X
08:99C0  16  16   TDC
08:99C1  16  16   STA $0038,X       ; Set child +38 to parent direct page.
08:99C4  16  16   SEP #$30
08:99C6   8   8   RTS
```

### 08:99C7

Pair subtype 2

```asm
; Source    M   X   Instruction       Interpretation
08:99C7   8   8   REP #$10
08:99C9   8  16   JSL $02D8DE       ; Request slot for types 1 and 2.
08:99CD   8  16   BNE $08:99D7
08:99CF   8  16   JSR $99FE
08:99D2   8  16   LDA #$02
08:99D4   8  16   STA $0037,X
08:99D7   8  16   SEP #$30
08:99D9   8   8   RTS
```

### 08:99DA

Pair subtype 4

```asm
; Source    M   X   Instruction       Interpretation
08:99DA   8   8   REP #$10
08:99DC   8  16   JSL $02D8DE       ; Request slot for types 1 and 3.
08:99E0   8  16   BNE $08:99D7
08:99E2   8  16   JSR $99FE
08:99E5   8  16   LDA #$04
08:99E7   8  16   STA $0037,X
08:99EA   8  16   BRA $08:99D7
```

### 08:99EC

Pair subtype 6

```asm
; Source    M   X   Instruction       Interpretation
08:99EC   8   8   REP #$10
08:99EE   8  16   JSL $02D8DE       ; Request slot for types 2 and 3.
08:99F2   8  16   BNE $08:99D7
08:99F4   8  16   JSR $99FE
08:99F7   8  16   LDA #$06
08:99F9   8  16   STA $0037,X
08:99FC   8  16   BRA $08:99D7
```

### 08:99FE

Shared hazard setup

```asm
; Source    M   X   Instruction       Interpretation
08:99FE   8  16   REP #$10
08:9A00   8  16   INC $0000,X
08:9A03   8  16   LDA #$28
08:9A05   8  16   STA $000A,X
08:9A08   8  16   LDA #$70
08:9A0A   8  16   STA $0018,X
08:9A0D   8  16   LDA $16
08:9A0F   8  16   INC A
08:9A10   8  16   STA $0016,X
08:9A13   8  16   LDA $7FCD96
08:9A17   8  16   STA $000B,X       ; Pass last floor index as +0B.
08:9A1A   8  16   LDA #$2B
08:9A1C   8  16   STA $0011,X
08:9A1F   8  16   REP #$20
08:9A21  16  16   TDC
08:9A22  16  16   STA $0038,X       ; Set child +38 to parent direct page.
08:9A25  16  16   SEP #$20
08:9A27   8  16   RTS
```

### 80:DB17

Auxiliary dispatch

```asm
; Source    M   X   Instruction       Interpretation
80:DB17   8   8   LDA $0A
80:DB19   8   8   ASL A
80:DB1A   8   8   TAX
80:DB1B   8   8   JSR ($F527,X)     ; Index small slot table by twice the ID.
```

### 80:F668

Auxiliary bridge

```asm
; Source    M   X   Instruction       Interpretation
80:F668   8   8   JSL $01FAAF       ; ID $26 calls $01:FAAF.
80:F66C   8   8   RTS
```

### 01:FAAF

Auxiliary modes

```asm
; Source    M   X   Instruction       Interpretation
01:FAAF   8   8   LDX $01
01:FAB1   8   8   JMP ($FAB4,X)     ; Select setup, follow or defeat.
```

### 01:FABA

Follower startup

```asm
; Source    M   X   Instruction       Interpretation
01:FABA   8   8   LDA #$02          ; Begin mode 2 and script 7.
01:FABC   8   8   STA $01
01:FABE   8   8   LDA #$07
01:FAC0   8   8   JML $04B967
```

### 01:FAC4

Follow

```asm
; Source    M   X   Instruction       Interpretation
01:FAC4   8   8   REP #$10          ; Use +1A to follow parent position and attributes and recognize defeat.
01:FAC6   8  16   LDX $1A
01:FAC8   8  16   LDA $0001,X
01:FACB   8  16   CMP #$04
01:FACD   8  16   BNE $01:FAD1
01:FACF   8  16   STA $01
01:FAD1   8  16   LDA $0011,X
01:FAD4   8  16   STA $11
01:FAD6   8  16   REP #$20
01:FAD8  16  16   LDA $0005,X
01:FADB  16  16   STA $05
01:FADD  16  16   LDA $0008,X
01:FAE0  16  16   STA $08
01:FAE2  16  16   SEP #$30
01:FAE4   8   8   JSL $02D636
01:FAE8   8   8   JML $04B94A
```

### 01:FAEC

Follow during defeat

```asm
; Source    M   X   Instruction       Interpretation
01:FAEC   8   8   REP #$30
01:FAEE  16  16   LDX $1A
01:FAF0  16  16   LDA $0005,X
01:FAF3  16  16   STA $05
01:FAF5  16  16   LDA $0008,X
01:FAF8  16  16   STA $08
01:FAFA  16  16   SEP #$20
01:FAFC   8  16   LDA $0011,X
01:FAFF   8  16   STA $11
01:FB01   8  16   LDA $003B,X
01:FB04   8  16   STA $0000
01:FB07   8  16   LDA $0034,X
01:FB0A   8  16   SEP #$10
01:FB0C   8   8   BMI $01:FB20      ; Negative parent +34 retires the auxiliary.
01:FB0E   8   8   BEQ $01:FB11
01:FB10   8   8   RTL
```

### 01:FB11

Defeat animation

```asm
; Source    M   X   Instruction       Interpretation
01:FB11   8   8   LDA $0000
01:FB14   8   8   CMP #$08          ; Parent step >= 8 also calls the visibility service.
01:FB16   8   8   BMI $01:FB1C
01:FB18   8   8   JSL $04B94A
01:FB1C   8   8   JML $02D636
```

### 01:FB20

End auxiliary

```asm
; Source    M   X   Instruction       Interpretation
01:FB20   8   8   JML $02D928       ; Transfer to shared removal.
```

### 80:DCB9

Hostile dispatch

```asm
; Source    M   X   Instruction       Interpretation
80:DCB9   8   8   LDA $0A
80:DCBB   8   8   ASL A
80:DCBC   8   8   TAX
80:DCBD   8   8   JMP ($F8D8,X)     ; Index by twice the projectile ID.
```

### 80:FA01

Hostile bridge

```asm
; Source    M   X   Instruction       Interpretation
80:FA01   8   8   JSL $08B199       ; ID $28 calls $08:B199.
80:FA05   8   8   RTS
```

### 08:B199

Projectile modes

```asm
; Source    M   X   Instruction       Interpretation
08:B199   8   8   LDX $01
08:B19B   8   8   JMP ($B19E,X)     ; Modes 2, 6, 8 and $0A share one handler.
```

### 08:B1AA

Projectile setup dispatch

```asm
; Source    M   X   Instruction       Interpretation
08:B1AA   8   8   LDX $37
08:B1AC   8   8   JMP ($B1AF,X)     ; Four initial +37 values. Secondary shots skip this dispatch.
```

### 08:B1B7

Returning shot

```asm
; Source    M   X   Instruction       Interpretation
08:B1B7   8   8   LDA $7FCD94
08:B1BB   8   8   CMP #$02
08:B1BD   8   8   BEQ $08:B1C4
08:B1BF   8   8   DEC A
08:B1C0   8   8   STA $7FCD94       ; Decrease shared steering period toward 2.
08:B1C4   8   8   STA $3A
08:B1C6   8   8   STA $3B
08:B1C8   8   8   LDA $11
08:B1CA   8   8   BIT #$40
08:B1CC   8   8   BEQ $08:B1D2
08:B1CE   8   8   LDA #$0C
08:B1D0   8   8   BRA $08:B1D4
```

### 08:B1D2

Initial shot velocity

```asm
; Source    M   X   Instruction       Interpretation
08:B1D2   8   8   LDA #$14          ; Double the direction vector, set contact and HP to 8 and clear +36.
08:B1D4   8   8   STA $3C
08:B1D6   8   8   ASL A
08:B1D7   8   8   ASL A
08:B1D8   8   8   TAX
08:B1D9   8   8   REP #$20
08:B1DB  16   8   LDA #$F037
08:B1DE  16   8   STA $20
08:B1E0  16   8   LDA $E18E,X
08:B1E3  16   8   ASL A
08:B1E4  16   8   STA $1A
08:B1E6  16   8   LDA $E190,X
08:B1E9  16   8   ASL A
08:B1EA  16   8   STA $1C
08:B1EC  16   8   SEP #$20
08:B1EE   8   8   LDA #$40
08:B1F0   8   8   TSB $00
08:B1F2   8   8   LDA #$06
08:B1F4   8   8   STA $12
08:B1F6   8   8   LDA #$08
08:B1F8   8   8   STA $26
08:B1FA   8   8   STA $27
08:B1FC   8   8   LDA #$02
08:B1FE   8   8   STA $01
08:B200   8   8   STZ $36
08:B202   8   8   LDA #$08
08:B204   8   8   JML $04B967
```

### 08:B208

Sum 3

```asm
; Source    M   X   Instruction       Interpretation
08:B208   8   8   JSR $B22A         ; Initialize from consumed cell.
08:B20B   8   8   LDA #$04
08:B20D   8   8   STA $26
08:B20F   8   8   STA $27
08:B211   8   8   RTL
```

### 08:B212

Sum 4

```asm
; Source    M   X   Instruction       Interpretation
08:B212   8   8   JSR $B22A         ; Use the same floor setup.
08:B215   8   8   LDA #$04
08:B217   8   8   STA $26
08:B219   8   8   STA $27
08:B21B   8   8   RTL
```

### 08:B21C

Sum 5

```asm
; Source    M   X   Instruction       Interpretation
08:B21C   8   8   JSR $B22A         ; Initialize the emitter.
08:B21F   8   8   LDA #$B2
08:B221   8   8   STA $08
08:B223   8   8   LDA #$04
08:B225   8   8   STA $26
08:B227   8   8   STA $27
08:B229   8   8   RTL
```

### 08:B22A

Occupy floor

```asm
; Source    M   X   Instruction       Interpretation
08:B22A   8   8   LDA $7FCD95
08:B22E   8   8   STA $36
08:B230   8   8   LDX $0B
08:B232   8   8   LDA #$00
08:B234   8   8   STA $7FCDA0,X     ; Zero the cell selected by +0B.
08:B238   8   8   LDA $0B
08:B23A   8   8   ASL A
08:B23B   8   8   TAX
08:B23C   8   8   REP #$20
08:B23E  16   8   LDA $F079,X       ; Position X at $0A20 plus 32 times index and Y at $07B0.
08:B241  16   8   STA $05
08:B243  16   8   LDA #$07B0
08:B246  16   8   STA $08
08:B248  16   8   LDA #$F041
08:B24B  16   8   STA $20
08:B24D  16   8   SEP #$20
08:B24F   8   8   LDA #$40
08:B251   8   8   TSB $00
08:B253   8   8   LDA #$02
08:B255   8   8   STA $12
08:B257   8   8   LDA #$1E
08:B259   8   8   STA $3A           ; Start delay 30 and cycle count 10.
08:B25B   8   8   LDA #$0A
08:B25D   8   8   STA $3B
08:B25F   8   8   LDA #$02
08:B261   8   8   STA $01
08:B263   8   8   RTS
```

### 08:B264

Active dispatch

```asm
; Source    M   X   Instruction       Interpretation
08:B264   8   8   LDX $37
08:B266   8   8   JMP ($B269,X)     ; Five handlers include secondary subtype 8.
```

### 08:B273

Check parent

```asm
; Source    M   X   Instruction       Interpretation
08:B273   8   8   LDA $1F54         ; Parent mode 4 ends the returning shot.
08:B276   8   8   CMP #$04
08:B278   8   8   BNE $08:B280
08:B27A   8   8   STA $01
08:B27C   8   8   JML $04D6E0
```

### 08:B280

Returning shot dispatch

```asm
; Source    M   X   Instruction       Interpretation
08:B280   8   8   LDX $03
08:B282   8   8   JSR ($B291,X)     ; Select outbound or inbound by +03.
08:B285   8   8   JSL $04CB31
08:B289   8   8   JSL $02D636
08:B28D   8   8   JML $04B94A
```

### 08:B295

Outbound

```asm
; Source    M   X   Instruction       Interpretation
08:B295   8   8   DEC $36
08:B297   8   8   BEQ $08:B2AB
08:B299   8   8   JSL $02D78E
08:B29D   8   8   JSL $04C0F7
08:B2A1   8   8   LDA $2B
08:B2A3   8   8   BNE $08:B2AB
08:B2A5   8   8   JSL $04CC5C
08:B2A9   8   8   BCC $08:B2B7
08:B2AB   8   8   JSR $B54F         ; Terrain or overlap leads to return and aiming for the parent.
08:B2AE   8   8   LDA #$08
08:B2B0   8   8   STA $3A
08:B2B2   8   8   LDA #$02
08:B2B4   8   8   STA $03
08:B2B6   8   8   RTS
```

### 08:B2B7

Continue outbound

```asm
; Source    M   X   Instruction       Interpretation
08:B2B7   8   8   DEC $3A
08:B2B9   8   8   BNE $08:B2BE
08:B2BB   8   8   JSR $B51A         ; Update steering on expiry.
08:B2BE   8   8   RTS
```

### 08:B2BF

Return and signal

```asm
; Source    M   X   Instruction       Interpretation
08:B2BF   8   8   DEC $3A
08:B2C1   8   8   BNE $08:B2CA
08:B2C3   8   8   LDA #$08
08:B2C5   8   8   STA $3A
08:B2C7   8   8   JSR $B54F         ; Reaim every eight updates.
08:B2CA   8   8   JSL $02D78E
08:B2CE   8   8   REP #$10
08:B2D0   8  16   LDX $38           ; Load parent through +38.
08:B2D2   8  16   JSL $04CC5C
08:B2D6   8  16   BCC $08:B2E4
08:B2D8   8  16   LDA $0036,X
08:B2DB   8  16   ORA #$80
08:B2DD   8  16   STA $0036,X       ; Set bit 7 of parent +36 on return to unblock $08:94E4.
08:B2E0   8  16   LDA #$04
08:B2E2   8  16   STA $01
08:B2E4   8  16   SEP #$10
08:B2E6   8   8   RTS
```

### 08:B2E7

First variant parent check

```asm
; Source    M   X   Instruction       Interpretation
08:B2E7   8   8   LDA $1F54
08:B2EA   8   8   CMP #$04
08:B2EC   8   8   BNE $08:B2F1
08:B2EE   8   8   STA $01           ; Retire on mirrored mode 4.
08:B2F0   8   8   RTL
```

### 08:B2F1

Wait to surface

```asm
; Source    M   X   Instruction       Interpretation
08:B2F1   8   8   LDA $02
08:B2F3   8   8   BNE $08:B302
08:B2F5   8   8   DEC $3A           ; Advance to script zero on expiry.
08:B2F7   8   8   BNE $08:B301
08:B2F9   8   8   INC $02
08:B2FB   8   8   LDA #$00
08:B2FD   8   8   JML $04B967
```

### 08:B301

Waiting frame

```asm
; Source    M   X   Instruction       Interpretation
08:B301   8   8   RTL               ; Skip active contact.
```

### 08:B302

First hazard cycles

```asm
; Source    M   X   Instruction       Interpretation
08:B302   8   8   LDA $0F
08:B304   8   8   BPL $08:B310
08:B306   8   8   DEC $3B           ; Count down +3B on markers and reload 30 between cycles.
08:B308   8   8   BEQ $08:B31C
08:B30A   8   8   LDA #$1E
08:B30C   8   8   STA $3A
08:B30E   8   8   STZ $02
08:B310   8   8   JSL $02D636
08:B314   8   8   JSL $04CB31
08:B318   8   8   JML $04B94A
```

### 08:B31C

First completion

```asm
; Source    M   X   Instruction       Interpretation
08:B31C   8   8   LDX $0B           ; Return +36 to indexed cell.
08:B31E   8   8   LDA $36
08:B320   8   8   STA $7FCDA0,X
08:B324   8   8   LDA #$04
08:B326   8   8   STA $01
08:B328   8   8   RTL
```

### 08:B329

Second hazard dispatch

```asm
; Source    M   X   Instruction       Interpretation
08:B329   8   8   LDA $1F54
08:B32C   8   8   CMP #$04
08:B32E   8   8   BNE $08:B33A
08:B330   8   8   STA $01
08:B332   8   8   STZ $3B
08:B334   8   8   LDA #$04
08:B336   8   8   JSL $04B967
08:B33A   8   8   LDX $02
08:B33C   8   8   JSR ($B354,X)     ; Dispatch by +02. Mask marker low bits for contact data.
08:B33F   8   8   LDA $0F
08:B341   8   8   AND #$0F
08:B343   8   8   BEQ $08:B353
08:B345   8   8   TAX
08:B346   8   8   REP #$20
08:B348  16   8   LDA $F069,X
08:B34B  16   8   STA $20
08:B34D  16   8   SEP #$20
08:B34F   8   8   JSL $04CB31
08:B353   8   8   RTL
```

### 08:B35A

Latch reset

```asm
; Source    M   X   Instruction       Interpretation
08:B35A   8   8   DEC $3A
08:B35C   8   8   BNE $08:B36E
08:B35E   8   8   LDA #$02
08:B360   8   8   STA $02
08:B362   8   8   LDA #$78
08:B364   8   8   STA $3A
08:B366   8   8   STZ $36           ; Clear +36, previously the cell byte.
08:B368   8   8   LDA #$01
08:B36A   8   8   JSL $04B967
08:B36E   8   8   RTS
```

### 08:B36F

Marker

```asm
; Source    M   X   Instruction       Interpretation
08:B36F   8   8   LDA $36
08:B371   8   8   BNE $08:B381
08:B373   8   8   LDA $0F
08:B375   8   8   BPL $08:B391
08:B377   8   8   INC $36           ; Increment the reused +36 latch.
08:B379   8   8   LDA #$07
08:B37B   8   8   JSL $04B967
08:B37F   8   8   BRA $08:B391
```

### 08:B381

Pulse ends

```asm
; Source    M   X   Instruction       Interpretation
08:B381   8   8   DEC $3A
08:B383   8   8   BNE $08:B391
08:B385   8   8   DEC $3B           ; Consume one cycle before advancing to step 4.
08:B387   8   8   LDA #$04
08:B389   8   8   STA $02
08:B38B   8   8   LDA #$08
08:B38D   8   8   JSL $04B967
08:B391   8   8   JSL $02D636
08:B395   8   8   JSL $04B94A
08:B399   8   8   RTS
```

### 08:B39A

Restart

```asm
; Source    M   X   Instruction       Interpretation
08:B39A   8   8   LDA $0F
08:B39C   8   8   BPL $08:B3B5
08:B39E   8   8   LDA $3B
08:B3A0   8   8   BEQ $08:B3A9      ; Restore the cell only once cycles expire.
08:B3A2   8   8   LDA #$1E
08:B3A4   8   8   STA $3A
08:B3A6   8   8   STZ $02
08:B3A8   8   8   RTS
```

### 08:B3A9

Second completion

```asm
; Source    M   X   Instruction       Interpretation
08:B3A9   8   8   LDX $0B           ; Return current +36. It can differ from the consumed byte.
08:B3AB   8   8   LDA $36
08:B3AD   8   8   STA $7FCDA0,X
08:B3B1   8   8   LDA #$04
08:B3B3   8   8   STA $01
08:B3B5   8   8   JSL $02D636
08:B3B9   8   8   JSL $04B94A
08:B3BD   8   8   RTS
```

### 08:B3BE

Third dispatch

```asm
; Source    M   X   Instruction       Interpretation
08:B3BE   8   8   LDA $1F54
08:B3C1   8   8   CMP #$04
08:B3C3   8   8   BNE $08:B3CD
08:B3C5   8   8   STA $01
08:B3C7   8   8   LDA #$04
08:B3C9   8   8   JSL $04B967
08:B3CD   8   8   LDX $02
08:B3CF   8   8   JSR ($B3DE,X)     ; Call step by +02 before processing contact.
08:B3D2   8   8   JSL $04CB31
08:B3D6   8   8   JSL $02D636
08:B3DA   8   8   JML $04B94A
```

### 08:B3E4

Emitter timer

```asm
; Source    M   X   Instruction       Interpretation
08:B3E4   8   8   REP #$20
08:B3E6  16   8   LDA #$0190
08:B3E9  16   8   STA $3A           ; Seed a 400-count word.
08:B3EB  16   8   LDA #$F055
08:B3EE  16   8   STA $20
08:B3F0  16   8   SEP #$20
08:B3F2   8   8   LDA #$02
08:B3F4   8   8   STA $02
08:B3F6   8   8   LDA #$02
08:B3F8   8   8   JSL $04B967
08:B3FC   8   8   RTS
```

### 08:B3FD

Bursts

```asm
; Source    M   X   Instruction       Interpretation
08:B3FD   8   8   REP #$20
08:B3FF  16   8   DEC $3A
08:B401  16   8   SEP #$20
08:B403   8   8   LDA $3A
08:B405   8   8   BNE $08:B40E      ; Trigger at low-byte zero, including 256 and 0. Counter 3 requests four shots.
08:B407   8   8   LDA #$03
08:B409   8   8   STA $3C
08:B40B   8   8   JSR $B5A0
08:B40E   8   8   LDA $3A
08:B410   8   8   ORA $3B
08:B412   8   8   BNE $08:B41E
08:B414   8   8   LDA #$04
08:B416   8   8   STA $02
08:B418   8   8   LDA #$04
08:B41A   8   8   JSL $04B967
08:B41E   8   8   RTS
```

### 08:B41F

Third completion

```asm
; Source    M   X   Instruction       Interpretation
08:B41F   8   8   LDA $0F
08:B421   8   8   BPL $08:B42F
08:B423   8   8   LDX $0B
08:B425   8   8   LDA $36
08:B427   8   8   STA $7FCDA0,X     ; Write back the saved cell.
08:B42B   8   8   LDA #$04
08:B42D   8   8   STA $01
08:B42F   8   8   RTS
```

### 08:B430

Secondary parent check

```asm
; Source    M   X   Instruction       Interpretation
08:B430   8   8   LDA $1F54
08:B433   8   8   CMP #$04
08:B435   8   8   BNE $08:B43A
08:B437   8   8   STA $01           ; Retire on parent defeat.
08:B439   8   8   RTL
```

### 08:B43A

Secondary dispatch

```asm
; Source    M   X   Instruction       Interpretation
08:B43A   8   8   LDX $02
08:B43C   8   8   JSR ($B447,X)     ; Use +02 for five trap steps.
08:B43F   8   8   JSL $02D636
08:B443   8   8   JML $04B94A
```

### 08:B451

Scatter

```asm
; Source    M   X   Instruction       Interpretation
08:B451   8   8   LDX $0B
08:B453   8   8   LDA $F071,X       ; Index velocity high bytes by ordinal and share a random low byte.
08:B456   8   8   STA $1B
08:B458   8   8   LDA $F075,X
08:B45B   8   8   STA $1D
08:B45D   8   8   JSL $04BE35
08:B461   8   8   AND #$FF
08:B463   8   8   STA $1A
08:B465   8   8   STA $1C
08:B467   8   8   LDA #$40
08:B469   8   8   STA $1E
08:B46B   8   8   LDA #$02
08:B46D   8   8   STA $02
08:B46F   8   8   LDA #$02
08:B471   8   8   STA $26
08:B473   8   8   STA $27
08:B475   8   8   LDA #$03
08:B477   8   8   JSL $04B967
08:B47B   8   8   RTS
```

### 08:B47C

Land

```asm
; Source    M   X   Instruction       Interpretation
08:B47C   8   8   JSL $02D6F8
08:B480   8   8   JSL $04C0F7
08:B484   8   8   LDA $2B
08:B486   8   8   BIT #$03
08:B488   8   8   BEQ $08:B48E
08:B48A   8   8   STZ $1A
08:B48C   8   8   STZ $1B
08:B48E   8   8   BIT #$04
08:B490   8   8   BEQ $08:B4B9
08:B492   8   8   LDA #$04
08:B494   8   8   STA $02           ; Switch to step 4 on floor contact.
08:B496   8   8   LDA #$64
08:B498   8   8   STA $20
08:B49A   8   8   LDA #$F0
08:B49C   8   8   STA $21
08:B49E   8   8   LDA $08
08:B4A0   8   8   CLC
08:B4A1   8   8   ADC #$08
08:B4A3   8   8   STA $08
08:B4A5   8   8   LDA #$B4
08:B4A7   8   8   STA $3A           ; Budget 180 shared between waiting and holding.
08:B4A9   8   8   LDA #$1E
08:B4AB   8   8   STA $3C
08:B4AD   8   8   STZ $3B
08:B4AF   8   8   STZ $26           ; Clear contact damage.
08:B4B1   8   8   STZ $3D
08:B4B3   8   8   LDA #$05
08:B4B5   8   8   JSL $04B967
08:B4B9   8   8   JSL $04CB31
08:B4BD   8   8   RTS
```

### 08:B4BE

Trap

```asm
; Source    M   X   Instruction       Interpretation
08:B4BE   8   8   DEC $3A
08:B4C0   8   8   BEQ $08:B4E6
08:B4C2   8   8   JSL $04CB31
08:B4C6   8   8   BEQ $08:B4B9
08:B4C8   8   8   LDA $0A03
08:B4CB   8   8   BIT #$04          ; Check player grounded before saving coordinates.
08:B4CD   8   8   BEQ $08:B4B9
08:B4CF   8   8   LDA #$06
08:B4D1   8   8   STA $02
08:B4D3   8   8   REP #$20
08:B4D5  16   8   LDA $09DD
08:B4D8  16   8   STA $7FCD90
08:B4DC  16   8   LDA $09E0
08:B4DF  16   8   STA $7FCD92
08:B4E3  16   8   SEP #$20
08:B4E5   8   8   RTS
```

### 08:B4E6

End trap

```asm
; Source    M   X   Instruction       Interpretation
08:B4E6   8   8   LDA #$08
08:B4E8   8   8   STA $02           ; Step 8 uses script 6.
08:B4EA   8   8   LDA #$06
08:B4EC   8   8   JSL $04B967
08:B4F0   8   8   RTS
```

### 08:B4F1

Trap release test

```asm
; Source    M   X   Instruction       Interpretation
08:B4F1   8   8   DEC $3A
08:B4F3   8   8   BEQ $08:B4E6
08:B4F5   8   8   JSR $B583         ; Test directional escape before enforcing saved position.
08:B4F8   8   8   BCS $08:B4E6
08:B4FA   8   8   REP #$20
08:B4FC  16   8   LDA $7FCD90
08:B500  16   8   STA $09DD
08:B503  16   8   LDA $7FCD92
08:B507  16   8   STA $09E0
08:B50A  16   8   SEP #$20
08:B50C   8   8   RTS
```

### 08:B50D

Final marker

```asm
; Source    M   X   Instruction       Interpretation
08:B50D   8   8   LDA $0F
08:B50F   8   8   BPL $08:B515
08:B511   8   8   LDA #$04
08:B513   8   8   STA $01           ; Select removal mode.
08:B515   8   8   RTS
```

### 08:B516

Retirement

```asm
; Source    M   X   Instruction       Interpretation
08:B516   8   8   JML $02D933       ; Transfer to shared removal.
```

### 08:B51A

Compare aim

```asm
; Source    M   X   Instruction       Interpretation
08:B51A   8   8   LDA $3B
08:B51C   8   8   STA $3A
08:B51E   8   8   JSL $04D308
08:B522   8   8   CMP $3C
08:B524   8   8   BNE $08:B52D
08:B526   8   8   LDA $3B
08:B528   8   8   ASL A
08:B529   8   8   STA $3A           ; Wait twice as long when already aligned.
08:B52B   8   8   BRA $08:B54E
```

### 08:B52D

Correct heading

```asm
; Source    M   X   Instruction       Interpretation
08:B52D   8   8   STA $0000
08:B530   8   8   LDA $3C
08:B532   8   8   STA $0002
08:B535   8   8   JSL $02E11F       ; Select a new direction with doubled components.
08:B539   8   8   STA $3C
08:B53B   8   8   ASL A
08:B53C   8   8   ASL A
08:B53D   8   8   TAX
08:B53E   8   8   REP #$20
08:B540  16   8   LDA $E18E,X
08:B543  16   8   ASL A
08:B544  16   8   STA $1A
08:B546  16   8   LDA $E190,X
08:B549  16   8   ASL A
08:B54A  16   8   STA $1C
08:B54C  16   8   SEP #$20
08:B54E   8   8   RTS
```

### 08:B54F

Home toward parent

```asm
; Source    M   X   Instruction       Interpretation
08:B54F   8   8   REP #$30
08:B551  16  16   LDX $38           ; Aim for parent coordinates and use doubled vector.
08:B553  16  16   LDA $05
08:B555  16  16   STA $0000
08:B558  16  16   LDA $08
08:B55A  16  16   STA $0002
08:B55D  16  16   LDA $0005,X
08:B560  16  16   STA $0004
08:B563  16  16   LDA $0008,X
08:B566  16  16   STA $0006
08:B569  16  16   JSL $04D323
08:B56D  16  16   SEP #$30
08:B56F   8   8   ASL A
08:B570   8   8   ASL A
08:B571   8   8   TAX
08:B572   8   8   REP #$20
08:B574  16   8   LDA $E18E,X
08:B577  16   8   ASL A
08:B578  16   8   STA $1A
08:B57A  16   8   LDA $E190,X
08:B57D  16   8   ASL A
08:B57E  16   8   STA $1C
08:B580  16   8   SEP #$20
08:B582   8   8   RTS
```

### 08:B583

Directional escape

```asm
; Source    M   X   Instruction       Interpretation
08:B583   8   8   LDA $00AD
08:B586   8   8   AND #$0F          ; Only low nibble of $00AD counts. Require eight samples over 30 updates.
08:B588   8   8   BEQ $08:B58C
08:B58A   8   8   INC $3B
08:B58C   8   8   DEC $3C
08:B58E   8   8   BNE $08:B59C
08:B590   8   8   LDA $3B
08:B592   8   8   CMP #$08
08:B594   8   8   BPL $08:B59E
08:B596   8   8   LDA #$1E
08:B598   8   8   STA $3C
08:B59A   8   8   STZ $3B
08:B59C   8   8   CLC
08:B59D   8   8   RTS
```

### 08:B59E

Trap escape accepted

```asm
; Source    M   X   Instruction       Interpretation
08:B59E   8   8   SEC               ; Set carry.
08:B59F   8   8   RTS
```

### 08:B5A0

Secondary allocation

```asm
; Source    M   X   Instruction       Interpretation
08:B5A0   8   8   REP #$10
08:B5A2   8  16   JSL $02D8DE
08:B5A6   8  16   BNE $08:B5EB
08:B5A8   8  16   INC $0000,X
08:B5AB   8  16   LDA #$28
08:B5AD   8  16   STA $000A,X
08:B5B0   8  16   LDA #$02
08:B5B2   8  16   STA $0001,X       ; Mode 2 bypasses initialization.
08:B5B5   8  16   LDA #$04
08:B5B7   8  16   STA $0012,X
08:B5BA   8  16   LDA #$08
08:B5BC   8  16   STA $0037,X       ; Set +37 to 8.
08:B5BF   8  16   LDA $18
08:B5C1   8  16   STA $0018,X
08:B5C4   8  16   LDA $16
08:B5C6   8  16   STA $0016,X
08:B5C9   8  16   LDA $11
08:B5CB   8  16   STA $0011,X
08:B5CE   8  16   LDA $3C
08:B5D0   8  16   STA $000B,X
08:B5D3   8  16   REP #$20
08:B5D5  16  16   LDA $05
08:B5D7  16  16   STA $0005,X
08:B5DA  16  16   LDA $08
08:B5DC  16  16   SEC
08:B5DD  16  16   SBC #$000A
08:B5E0  16  16   STA $0008,X
08:B5E3  16  16   LDA #$F05A
08:B5E6  16  16   STA $0020,X
08:B5E9  16  16   SEP #$20
08:B5EB   8  16   DEC $3C           ; Count down from 3 through 0 even on allocation failure.
08:B5ED   8  16   BPL $08:B5A0
08:B5EF   8  16   SEP #$10
08:B5F1   8   8   RTS
```

## Sources

- `EnemyExtractor/Data/catalog.json`
- `EnemyExtractor/RomImage.cs`
- `docs/bosses/X3.md`
- `docs/levels/native-stage-variants.md`
- `docs/parity/native-code/x3/x3-fortress-boss.md`
- `docs/parity/native-code/x3/x3-service-04b6d6.md`
- `docs/parity/native-code/x3/x3-interrupts.md`
- `docs/bosses/encounters/X3-VoltKurageil.md`
- `XSharp.Bosses.X3/Module.cs`
- `XSharp.Bosses.X3/Controllers/VoltKurageilControl.cs`
- `XSharp.Enemies.X3/Roster.cs`
- `XSharp.LevelSandbox/Assets/Levels/X3/11.xlevel`

## Open questions

- The catalog suggests Mosquitus but marks it unclassified. The boss index also treats this name as a candidate. Checked registrations do not establish a named $5B equivalent.
- The $3C:CE4B table selects streams $3C:F5BE and $3C:FBD2 respectively for stages $0B and $0E. The Vile-alive replacement at $00:C4F2 has no $5B in its 91 records, versus one in the 92-record default. Placement alone does not prove a player reached it.
- The $06:E450 stat record gives contact 1, HP 32 and receiver $10 before overrides. Bank $06 for absolute reads follows the actor calling convention. Floor indexing presumes room bounds. A fourth masked type would exceed the three normal pointers.
- Failed allocation still advances the launch latch. Waiting requires negative +36. No live test establishes a stall, simultaneous child ordering or recovery through shared logic.
- Static review only. Updates may differ from video frames. The Zero path sets player HP and calls an event service. Later story effects, rewards, recovery and complete managed parity remain untested.

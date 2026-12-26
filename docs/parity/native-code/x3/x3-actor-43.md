# X3 — Godkarmachine hands, capture and return signals

X3 USA B226F7EC59283B05C1E276E2F433893F45027CAC. No type 3 stage row has ID $43. The Godkarmachine combat owner $5D at $05:8E14 creates it dynamically through the primary slot allocator. Parameter 0 follows the owner, 2 captures, 4 intercepts and 6 continues the throw. Parameters are even byte indices into separate initialization and update tables. Parts communicate through $7F:CD90 flags and a low X byte at $7F:CD91. After both low bits are set, each returning hand independently signals bit 7 when its low X byte is within eight of the owner. The other hand need not have retired yet.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Part slot | +$01 | 1 | Outer byte offset, including state 4 for deferred removal. | `32:F2E9`, `32:F2FC`, `32:F3E3`, `32:F5B5`, `32:F65E`, `32:F6A2` |
| Part slot | +$03 | 1 | Even byte substate offset interpreted separately by each moving parameter. | `32:F300`, `32:F41C`, `32:F5BA`, `32:F663` |
| Part slot | +$05 | 2 | Integer X in pixels. Several coordination routines read the low byte only. | `32:F34D`, `32:F38A`, `32:F563`, `32:F6EB`, `32:F6FE` |
| Part slot | +$08 | 2 | Integer Y. Only the low byte participates in the $78 test. | `32:F355`, `32:F392`, `32:F6DD`, `32:F6F0` |
| Part slot | +$0B | 1 | Even parameter 0, 2, 4 or 6. Indexed without a bounds check. | `05:9307`, `05:931E`, `05:9330`, `32:F302`, `32:F3E6`, `32:F728` |
| Part slot | +$1A | 2 | Signed 8.8 horizontal speed added to X. | `32:F345`, `32:F382`, `32:F3B4`, `32:F47D`, `32:F6D0` |
| Part slot | +$1C | 2 | Signed 8.8 vertical speed subtracted from Y. | `32:F4A3`, `32:F4E0`, `32:F542`, `32:F6D6` |
| Part slot | +$20 | 2 | Descriptor offset in the inherited data bank. Initialized to $EA1D, $EA21 or $EA2B. | `32:F319`, `32:F31D`, `32:F340`, `32:F379`, `32:F37B`, `32:F3AF` |
| Part slot | +$26 | 1 | Damage byte 8, 6, 6 or 1 in parameter order. | `32:F315`, `32:F333`, `32:F373`, `32:F3A8` |
| Part slot | +$27 | 1 | The first three initializers set HP $7F. Parameter 6 does not repeat the write. | `32:F311`, `32:F32B`, `32:F36B` |
| Part slot | +$2B | 1 | Terrain result. Bit mask $0C tests vertical contact and $03 lateral contact. The throw uses the whole byte. | `32:F45F`, `32:F4C7`, `32:F4F4`, `32:F613`, `32:F678` |
| Part slot | +$38 | 1 | Phase countdown decremented before testing for zero. Durations include 40, 64, 96, 60 and 48 active visits. | `32:F35B`, `32:F398`, `32:F436`, `32:F506`, `32:F518`, `32:F688` |
| Part slot | +$39 | 1 | Latch separating the initial vertical impact from the subsequent hold. | `32:F35D`, `32:F4E8`, `32:F508` |
| Part slot | +$3E | 2 | Parent direct-page address in the last word of the 64-byte slot. Written for 0, 2 and 4. | `05:935E`, `32:F401`, `32:F5A1`, `32:F64A` |
| WRAM bank $7F | $CD90 | 1 | Shared signal bits. Bit 0 announces first-hand readiness. Bit 1 announces second-hand readiness or completed throw. Bit 7 signals a return. | `05:916A`, `05:9183`, `05:91B5`, `32:F474`, `32:F55F`, `32:F5AF`, `32:F628`, `32:F658`, `32:F69C` |
| WRAM bank $7F | $CD91 | 1 | Low integer X byte of a pending intercept. The hook waits for it to become zero. | `32:F337`, `32:F565`, `32:F571`, `32:F602`, `32:F6F8`, `32:F700` |
| Low WRAM | $1F54 | 1 | Value 4 selects retirement for an active part. | `32:F3DC`, `32:F3E3` |
| Low WRAM | $09DD | 2 | Player X integer word, overwritten in capture phases. | `32:F6ED` |
| Low WRAM | $09E0 | 2 | Player Y integer word, overwritten in capture phases. | `32:F6F2` |
| Inherited bank $06 | $E1D6 | 52 | Thirteen four-byte pairs accessed for directions $12..$1E relative to $E18E. Each pair contains signed X then signed Y. Entry $18 gives -512 and 0 before doubling. | `32:F6C7`, `32:F6CC`, `32:F6D2` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FAB5` | `56 FC` | `80` | `80:FC56` | `80:DD24` | Primary ID $43 in bank $80. |
| `80:FAE9` | `D8 FC` | `80` | `80:FCD8` | `80:DD24` | Primary ID $5D in the same table. |
| `05:915A` | `64 91` | `05` | `05:9164` | `05:9157` | Byte offset 0 selects preparation. |
| `05:915C` | `75 91` | `05` | `05:9175` | `05:9157` | Byte offset 2 selects hook-launch. |
| `05:915E` | `83 91` | `05` | `05:9183` | `05:9157` | Byte offset 4 selects wait. |
| `05:9160` | `A7 91` | `05` | `05:91A7` | `05:9157` | Byte offset 6 selects punch-launch. |
| `05:9162` | `B5 91` | `05` | `05:91B5` | `05:9157` | Byte offset 8 selects return. |
| `32:F2EE` | `FA F2` | `32` | `32:F2FA` | `32:F2EB` | Byte offset 0 selects initialize. |
| `32:F2F0` | `DC F3` | `32` | `32:F3DC` | `32:F2EB` | Byte offset 2 selects active. |
| `32:F2F2` | `A5 F6` | `32` | `32:F6A5` | `32:F2EB` | Byte offset 4 selects retire. |
| `32:F2F4` | `C6 F3` | `32` | `32:F3C6` | `32:F2EB` | Byte offset 6 selects response. |
| `32:F2F6` | `D2 F3` | `32` | `32:F3D2` | `32:F2EB` | Byte offset 8 selects resume. |
| `32:F2F8` | `D8 F3` | `32` | `32:F3D8` | `32:F2EB` | Byte offset 10 selects auxiliary. |
| `32:F307` | `0F F3` | `32` | `32:F30F` | `32:F304` | Byte offset 0 selects attachment. |
| `32:F309` | `29 F3` | `32` | `32:F329` | `32:F304` | Byte offset 2 selects hook. |
| `32:F30B` | `69 F3` | `32` | `32:F369` | `32:F304` | Byte offset 4 selects interception. |
| `32:F30D` | `A4 F3` | `32` | `32:F3A4` | `32:F304` | Byte offset 6 selects throw. |
| `32:F3F3` | `FB F3` | `32` | `32:F3FB` | `32:F3E8` | Byte offset 0 selects attachment. |
| `32:F3F5` | `1C F4` | `32` | `32:F41C` | `32:F3E8` | Byte offset 2 selects hook. |
| `32:F3F7` | `BA F5` | `32` | `32:F5BA` | `32:F3E8` | Byte offset 4 selects interceptor. |
| `32:F3F9` | `63 F6` | `32` | `32:F663` | `32:F3E8` | Byte offset 6 selects throw. |
| `32:F422` | `32 F4` | `32` | `32:F432` | `32:F41E` | Byte offset 0 selects approach. |
| `32:F424` | `51 F4` | `32` | `32:F451` | `32:F41E` | Byte offset 2 selects pursuit. |
| `32:F426` | `BC F4` | `32` | `32:F4BC` | `32:F41E` | Byte offset 4 selects capture. |
| `32:F428` | `E5 F4` | `32` | `32:F4E5` | `32:F41E` | Byte offset 6 selects lift. |
| `32:F42A` | `28 F5` | `32` | `32:F528` | `32:F41E` | Byte offset 8 selects pause. |
| `32:F42C` | `47 F5` | `32` | `32:F547` | `32:F41E` | Byte offset 10 selects descend. |
| `32:F42E` | `6E F5` | `32` | `32:F56E` | `32:F41E` | Byte offset 12 selects wait. |
| `32:F430` | `91 F5` | `32` | `32:F591` | `32:F41E` | Byte offset 14 selects return. |
| `32:F5C0` | `C6 F5` | `32` | `32:F5C6` | `32:F5BC` | Byte offset 0 selects approach. |
| `32:F5C2` | `E4 F5` | `32` | `32:F5E4` | `32:F5BC` | Byte offset 2 selects sweep. |
| `32:F5C4` | `3A F6` | `32` | `32:F63A` | `32:F5BC` | Byte offset 4 selects return. |
| `32:F669` | `6D F6` | `32` | `32:F66D` | `32:F665` | Byte offset 0 selects flight. |
| `32:F66B` | `8B F6` | `32` | `32:F68B` | `32:F665` | Byte offset 2 selects hold. |
| `80:FC57` | `E9 F2 32` | encoded | `32:F2E9` | `80:FC56` | Long call to the primary $43 handler, followed by RTS to the pool loop. |
| `80:FCD9` | `14 8E 05` | encoded | `05:8E14` | `80:FCD8` | The $5D veneer enters $05:8E14 as documented by the X3 encounter review. |
| `05:8F81` | `FC 92` | `05` | `05:92FC` | `05:8F80` | Request the parameter-zero part. |
| `05:9171` | `67 B9 04` | encoded | `04:B967` | `05:9170` | Request selector 5. |
| `05:917C` | `11 93` | `05` | `05:9311` | `05:917B` | Attempt parameter 2. |
| `05:9198` | `67 B9 04` | encoded | `04:B967` | `05:9197` | Request the idle selector. |
| `05:91A3` | `67 B9 04` | encoded | `04:B967` | `05:91A2` | Request selector 6. |
| `05:91AE` | `23 93` | `05` | `05:9323` | `05:91AD` | Attempt parameter 4. |
| `05:91C4` | `67 B9 04` | encoded | `04:B967` | `05:91C3` | Request idle. |
| `05:92FF` | `A7 D8 02` | encoded | `02:D8A7` | `05:92FE` | Request a primary 64-byte slot from $0D18 through $1098. The allocator returns A8, X16 and Z set on success. |
| `05:9305` | `36 93` | `05` | `05:9336` | `05:9304` | Populate the child record, returning with X16. |
| `05:9314` | `A7 D8 02` | encoded | `02:D8A7` | `05:9313` | Request a primary 64-byte slot from $0D18 through $1098. The allocator returns A8, X16 and Z set on success. |
| `05:931A` | `36 93` | `05` | `05:9336` | `05:9319` | Populate the child record, returning with X16. |
| `05:9326` | `A7 D8 02` | encoded | `02:D8A7` | `05:9325` | Request a primary 64-byte slot from $0D18 through $1098. The allocator returns A8, X16 and Z set on success. |
| `05:932C` | `36 93` | `05` | `05:9336` | `05:932B` | Populate the child record, returning with X16. |
| `32:F326` | `67 B9 04` | encoded | `04:B967` | `32:F325` | Tail-call selector zero. |
| `32:F366` | `67 B9 04` | encoded | `04:B967` | `32:F365` | Tail-call selector 15. |
| `32:F3A1` | `67 B9 04` | encoded | `04:B967` | `32:F3A0` | Tail-call selector 21. |
| `32:F3BD` | `34 D0 04` | encoded | `04:D034` | `32:F3BC` | Set player control fields through the capture service. |
| `32:F3C3` | `67 B9 04` | encoded | `04:B967` | `32:F3C2` | Tail-call selector 21. |
| `32:F3CF` | `3F DB 02` | encoded | `02:DB3F` | `32:F3CE` | Tail-call the reaction service. |
| `32:F3D9` | `FE DD 02` | encoded | `02:DDFE` | `32:F3D8` | Call the shared service before the fallthrough to the byte gate. |
| `32:F3EC` | `36 D6 02` | encoded | `02:D636` | `32:F3EB` | Request display even if the update just selected state 4. |
| `32:F3F0` | `4A B9 04` | encoded | `04:B94A` | `32:F3EF` | Finish through the animation advance service. |
| `32:F410` | `74 CB 04` | encoded | `04:CB74` | `32:F40F` | Run weapon interaction. |
| `32:F414` | `31 CB 04` | encoded | `04:CB31` | `32:F413` | Run body contact. |
| `32:F418` | `AE BF 04` | encoded | `04:BFAE` | `32:F417` | Resolve physical contact. |
| `32:F433` | `F3 D7 02` | encoded | `02:D7F3` | `32:F432` | Integrate X speed before decrementing. |
| `32:F43F` | `A9 F6` | `32` | `32:F6A9` | `32:F43E` | Choose a constrained velocity pair. |
| `32:F444` | `67 B9 04` | encoded | `04:B967` | `32:F443` | Select 16. |
| `32:F449` | `74 CB 04` | encoded | `04:CB74` | `32:F448` | Run weapon checks. |
| `32:F44D` | `31 CB 04` | encoded | `04:CB31` | `32:F44C` | Run body contact. |
| `32:F452` | `31 CB 04` | encoded | `04:CB31` | `32:F451` | Return a nonzero result for accepted contact. |
| `32:F458` | `8E D7 02` | encoded | `02:D78E` | `32:F457` | Integrate both stored speeds. |
| `32:F45C` | `F7 C0 04` | encoded | `04:C0F7` | `32:F45B` | Resolve terrain. |
| `32:F46A` | `A9 F6` | `32` | `32:F6A9` | `32:F469` | Otherwise recompute aim. |
| `32:F49B` | `34 D0 04` | encoded | `04:D034` | `32:F49A` | Set player control fields and timers. |
| `32:F4B0` | `67 B9 04` | encoded | `04:B967` | `32:F4AF` | Select 17. |
| `32:F4B8` | `74 CB 04` | encoded | `04:CB74` | `32:F4B7` | Run weapon checks even if capture was skipped. |
| `32:F4BD` | `E9 F6` | `32` | `32:F6E9` | `32:F4BC` | Copy hand coordinates before integration. |
| `32:F4C0` | `12 D8 02` | encoded | `02:D812` | `32:F4BF` | Integrate Y. |
| `32:F4C4` | `F7 C0 04` | encoded | `04:C0F7` | `32:F4C3` | Resolve terrain. |
| `32:F4D8` | `67 B9 04` | encoded | `04:B967` | `32:F4D7` | Select 18. |
| `32:F4E6` | `E9 F6` | `32` | `32:F6E9` | `32:F4E5` | Write player coordinates first. |
| `32:F4ED` | `12 D8 02` | encoded | `02:D812` | `32:F4EC` | Subtract four pixels from Y. |
| `32:F4F1` | `F7 C0 04` | encoded | `04:C0F7` | `32:F4F0` | Resolve terrain. |
| `32:F4FD` | `99 D5 04` | encoded | `04:D599` | `32:F4FC` | Start the 60-unit impact request. |
| `32:F501` | `6A CD 04` | encoded | `04:CD6A` | `32:F500` | Call damage handling with the current part. |
| `32:F513` | `67 B9 04` | encoded | `04:B967` | `32:F512` | Select 19. |
| `32:F529` | `E9 F6` | `32` | `32:F6E9` | `32:F528` | Latch integer player position. |
| `32:F52C` | `12 D8 02` | encoded | `02:D812` | `32:F52B` | Update Y. |
| `32:F536` | `67 B9 04` | encoded | `04:B967` | `32:F535` | Select 20. |
| `32:F548` | `E9 F6` | `32` | `32:F6E9` | `32:F547` | Latch the captive before moving. |
| `32:F54B` | `12 D8 02` | encoded | `02:D812` | `32:F54A` | Move Y by the stored speed. |
| `32:F54F` | `DB F6` | `32` | `32:F6DB` | `32:F54E` | Return zero when low Y is at least $78. |
| `32:F556` | `67 B9 04` | encoded | `04:B967` | `32:F555` | Select 19. |
| `32:F56F` | `E9 F6` | `32` | `32:F6E9` | `32:F56E` | Continue copying captive position. |
| `32:F578` | `C0 D0 04` | encoded | `04:D0C0` | `32:F577` | Call the conditional player release service. |
| `32:F57E` | `67 B9 04` | encoded | `04:B967` | `32:F57D` | Select 15. |
| `32:F59C` | `F3 D7 02` | encoded | `02:D7F3` | `32:F59B` | Integrate X before measuring distance. |
| `32:F5A4` | `70 B1 08` | encoded | `08:B170` | `32:F5A3` | The shared helper corrects low Y and returns carry from a low-X distance comparison. |
| `32:F645` | `F3 D7 02` | encoded | `02:D7F3` | `32:F644` | Integrate X before measuring distance. |
| `32:F64D` | `70 B1 08` | encoded | `08:B170` | `32:F64C` | The shared helper corrects low Y and returns carry from a low-X distance comparison. |
| `32:F5C7` | `F3 D7 02` | encoded | `02:D7F3` | `32:F5C6` | Integrate X first. |
| `32:F5E0` | `67 B9 04` | encoded | `04:B967` | `32:F5DF` | Select 22. |
| `32:F5E5` | `F8 F6` | `32` | `32:F6F8` | `32:F5E4` | Check the shared marker before moving. |
| `32:F5EA` | `6A CD 04` | encoded | `04:CD6A` | `32:F5E9` | Attempt the damage response. |
| `32:F5F5` | `0C F7` | `32` | `32:F70C` | `32:F5F4` | Try a new parameter 6 slot. No return flag is tested. |
| `32:F60C` | `F3 D7 02` | encoded | `02:D7F3` | `32:F60B` | Move horizontally. |
| `32:F610` | `F7 C0 04` | encoded | `04:C0F7` | `32:F60F` | Resolve terrain. |
| `32:F632` | `31 CB 04` | encoded | `04:CB31` | `32:F631` | Check player contact. |
| `32:F636` | `74 CB 04` | encoded | `04:CB74` | `32:F635` | Check weapon contacts. |
| `32:F66E` | `E9 F6` | `32` | `32:F6E9` | `32:F66D` | Copy the part position to the player. |
| `32:F671` | `F3 D7 02` | encoded | `02:D7F3` | `32:F670` | Move left. |
| `32:F675` | `F7 C0 04` | encoded | `04:C0F7` | `32:F674` | Resolve terrain. |
| `32:F67F` | `77 D5 04` | encoded | `04:D577` | `32:F67E` | Start a 48-unit impact request. |
| `32:F68C` | `E9 F6` | `32` | `32:F6E9` | `32:F68B` | Keep the player at the current location. |
| `32:F693` | `C0 D0 04` | encoded | `04:D0C0` | `32:F692` | Request player release. |
| `32:F6A6` | `28 D9 02` | encoded | `02:D928` | `32:F6A5` | Tail-call slot-only cleanup. The initial and secondary constructors have no placement marker. |
| `32:F6AC` | `08 D3 04` | encoded | `04:D308` | `32:F6AB` | The direction service stages the part and player integer coordinates and restores caller widths. |
| `32:F70F` | `A7 D8 02` | encoded | `02:D8A7` | `32:F70E` | Allocate in the primary enemy pool with X16. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DD20

Dispatch the primary ID.

```asm
; Source    M   X   Instruction       Interpretation
80:DD20   8   8   LDA $0A           ; The primary actor loop sets byte indices and A before loading the ID.
80:DD22   8   8   ASL A
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Double $43 to $86 for slot $FAB5. The owner $5D uses $FAE9.
```

### 80:FC56

Enter the dynamic part.

```asm
; Source    M   X   Instruction       Interpretation
80:FC56   8   8   JSL $32F2E9       ; Long call to the primary $43 handler, followed by RTS to the pool loop.
80:FC5A   8   8   RTS
```

### 80:FCD8

Identify the combat owner.

```asm
; Source    M   X   Instruction       Interpretation
80:FCD8   8   8   JSL $058E14       ; The $5D veneer enters $05:8E14 as documented by the X3 encounter review.
80:FCDC   8   8   RTS
```

### 05:8F6F

Create the attached part during combat setup.

```asm
; Source    M   X   Instruction       Interpretation
05:8F6F   8   8   LDA #$02
05:8F71   8   8   STA $01           ; Select active owner state.
05:8F73   8   8   STZ $02
05:8F75   8   8   STZ $03
05:8F77   8   8   LDA $28
05:8F79   8   8   STA $1F57         ; Publish the owner receiver byte.
05:8F7C   8   8   LDA #$0A
05:8F7E   8   8   STA $39           ; Set a ten-count owner delay.
05:8F80   8   8   JSR $92FC         ; Request the parameter-zero part.
```

### 05:9155

Dispatch the owner hand sequence.

```asm
; Source    M   X   Instruction       Interpretation
05:9155   8   8   LDX $03
05:9157   8   8   JMP ($915A,X)     ; The byte at owner +3 selects one of five bank-$05 words.
```

### 05:9164

Reset shared signals.

```asm
; Source    M   X   Instruction       Interpretation
05:9164   8   8   LDA #$02
05:9166   8   8   STA $03           ; Enter owner phase 2.
05:9168   8   8   LDA #$00
05:916A   8   8   STA $7FCD90       ; Clear all eight shared result bits before starting the hand pair.
05:916E   8   8   LDA #$05
05:9170   8   8   JSL $04B967       ; Request selector 5.
05:9174   8   8   RTS
```

### 05:9175

Request the first moving hand.

```asm
; Source    M   X   Instruction       Interpretation
05:9175   8   8   LDA $0F
05:9177   8   8   BIT #$40
05:9179   8   8   BEQ $05:9182      ; Wait for animation bit 6.
05:917B   8   8   JSR $9311         ; Attempt parameter 2.
05:917E   8   8   LDA #$04
05:9180   8   8   STA $03           ; Advance to phase 4 even if allocation failed.
05:9182   8   8   RTS
```

### 05:9183

Wait for the first signal.

```asm
; Source    M   X   Instruction       Interpretation
05:9183   8   8   LDA $7FCD90
05:9187   8   8   BIT #$01
05:9189   8   8   BNE $05:919C      ; Bit 0 has priority and starts the second launch sequence.
05:918B   8   8   BIT #$02
05:918D   8   8   BEQ $05:919B      ; Without either low bit, continue waiting.
05:918F   8   8   LDA #$3C
05:9191   8   8   STA $39           ; A lone bit 1 instead starts a 60-count delay.
05:9193   8   8   STZ $02           ; Reset the owner action.
05:9195   8   8   LDA #$00
05:9197   8   8   JSL $04B967       ; Request the idle selector.
05:919B   8   8   RTS
```

### 05:919C

Prepare the second hand.

```asm
; Source    M   X   Instruction       Interpretation
05:919C   8   8   LDA #$06
05:919E   8   8   STA $03           ; Select phase 6.
05:91A0   8   8   LDA #$06
05:91A2   8   8   JSL $04B967       ; Request selector 6.
05:91A6   8   8   RTS
```

### 05:91A7

Request the intercepting hand.

```asm
; Source    M   X   Instruction       Interpretation
05:91A7   8   8   LDA $0F
05:91A9   8   8   BIT #$40
05:91AB   8   8   BEQ $05:91B4      ; Wait for animation bit 6.
05:91AD   8   8   JSR $9323         ; Attempt parameter 4.
05:91B0   8   8   LDA #$08
05:91B2   8   8   STA $03           ; Enter phase 8 without checking allocation success.
05:91B4   8   8   RTS
```

### 05:91B5

Wait for a returning part.

```asm
; Source    M   X   Instruction       Interpretation
05:91B5   8   8   LDA $7FCD90
05:91B9   8   8   BPL $05:91C7      ; Only shared bit 7 ends the wait.
05:91BB   8   8   LDA #$3C
05:91BD   8   8   STA $39           ; Store 60 for recovery.
05:91BF   8   8   STZ $02           ; Reset the action.
05:91C1   8   8   LDA #$00
05:91C3   8   8   JSL $04B967       ; Request idle.
05:91C7   8   8   RTS
```

### 05:92FC

Allocate the attached part.

```asm
; Source    M   X   Instruction       Interpretation
05:92FC   8   8   REP #$10
05:92FE   8  16   JSL $02D8A7       ; Request a primary 64-byte slot from $0D18 through $1098. The allocator returns A8, X16 and Z set on success.
05:9302   8  16   BNE $05:9333      ; A full pool skips construction.
05:9304   8  16   JSR $9336         ; Populate the child record, returning with X16.
05:9307   8  16   STZ $000B,X       ; Parameter zero follows the owner.
05:930A   8  16   LDA $28
05:930C   8  16   STA $0028,X       ; Copy owner +$28.
05:930F   8  16   BRA $05:9333      ; Restore byte widths.
```

### 05:9311

Allocate the hook part.

```asm
; Source    M   X   Instruction       Interpretation
05:9311   8   8   REP #$10
05:9313   8  16   JSL $02D8A7       ; Request a primary 64-byte slot from $0D18 through $1098. The allocator returns A8, X16 and Z set on success.
05:9317   8  16   BNE $05:9333      ; A full pool skips construction.
05:9319   8  16   JSR $9336         ; Populate the child record, returning with X16.
05:931C   8  16   LDA #$02
05:931E   8  16   STA $000B,X       ; Set parameter 2.
05:9321   8  16   BRA $05:9333      ; Restore byte widths.
```

### 05:9323

Allocate the interceptor part.

```asm
; Source    M   X   Instruction       Interpretation
05:9323   8   8   REP #$10
05:9325   8  16   JSL $02D8A7       ; Request a primary 64-byte slot from $0D18 through $1098. The allocator returns A8, X16 and Z set on success.
05:9329   8  16   BNE $05:9333      ; A full pool skips construction.
05:932B   8  16   JSR $9336         ; Populate the child record, returning with X16.
05:932E   8  16   LDA #$04
05:9330   8  16   STA $000B,X       ; Set parameter 4.
05:9333   8  16   SEP #$30          ; All exits restore byte A and indices.
05:9335   8   8   RTS
```

### 05:9336

Fill the linked part record.

```asm
; Source    M   X   Instruction       Interpretation
05:9336   8  16   REP #$10
05:9338   8  16   INC $0000,X       ; Activate the free record.
05:933B   8  16   LDA #$43
05:933D   8  16   STA $000A,X       ; Use primary ID $43.
05:9340   8  16   LDA $16
05:9342   8  16   STA $0016,X       ; Share the owner resource family.
05:9345   8  16   STZ $0018,X       ; Clear the secondary resource byte.
05:9348   8  16   LDA $11
05:934A   8  16   ORA $38
05:934C   8  16   ORA #$30
05:934E   8  16   STA $0011,X       ; Merge owner attributes, owner +$38 and mask $30.
05:9351   8  16   REP #$20
05:9353  16  16   LDA $05
05:9355  16  16   STA $0005,X       ; Copy integer X.
05:9358  16  16   LDA $08
05:935A  16  16   STA $0008,X       ; Copy integer Y.
05:935D  16  16   TDC
05:935E  16  16   STA $003E,X       ; Store owner D in the final word of the child.
05:9361  16  16   SEP #$20          ; Restore byte A while keeping X16 for the subtype write.
05:9363   8  16   RTS
```

### 32:F2E9

Select the part outer state.

```asm
; Source    M   X   Instruction       Interpretation
32:F2E9   8   8   LDX $01           ; Load state as a byte.
32:F2EB   8   8   JMP ($F2EE,X)     ; Six program-bank entries are indexed by even offsets.
```

### 32:F2FA

Initialize by parameter.

```asm
; Source    M   X   Instruction       Interpretation
32:F2FA   8   8   LDA #$02
32:F2FC   8   8   STA $01           ; Enter outer state 2.
32:F2FE   8   8   STZ $02           ; Clear the action.
32:F300   8   8   STZ $03           ; Start substate zero.
32:F302   8   8   LDX $0B
32:F304   8   8   JMP ($F307,X)     ; Use +$0B directly as an even offset without masking or bounds checking.
```

### 32:F30F

Set up the attached contact part.

```asm
; Source    M   X   Instruction       Interpretation
32:F30F   8   8   LDA #$7F
32:F311   8   8   STA $27           ; Set HP $7F.
32:F313   8   8   LDA #$08
32:F315   8   8   STA $26           ; Set contact damage 8.
32:F317   8   8   LDA #$1D
32:F319   8   8   STA $20
32:F31B   8   8   LDA #$EA
32:F31D   8   8   STA $21           ; Finish the $EA1D descriptor offset using separate byte stores.
32:F31F   8   8   LDA #$0C
32:F321   8   8   STA $12           ; Set draw mode $0C.
32:F323   8   8   LDA #$00
32:F325   8   8   JML $04B967       ; Tail-call selector zero.
```

### 32:F329

Set up the capturing hand.

```asm
; Source    M   X   Instruction       Interpretation
32:F329   8   8   LDA #$7F
32:F32B   8   8   STA $27           ; Set HP $7F.
32:F32D   8   8   LDA #$01
32:F32F   8   8   STA $28           ; Set receiver 1.
32:F331   8   8   LDA #$06
32:F333   8   8   STA $26           ; Set damage 6.
32:F335   8   8   LDA #$00
32:F337   8   8   STA $7FCD91       ; Clear the shared low-X handoff.
32:F33B   8   8   REP #$20
32:F33D  16   8   LDA #$EA21
32:F340  16   8   STA $20           ; Use descriptor $EA21.
32:F342  16   8   LDA #$FFC0
32:F345  16   8   STA $1A           ; Horizontal speed is -64 subpixels per visit.
32:F347  16   8   LDA $05
32:F349  16   8   CLC
32:F34A  16   8   ADC #$FFF0
32:F34D  16   8   STA $05           ; Start 16 pixels left of the owner.
32:F34F  16   8   LDA $08
32:F351  16   8   CLC
32:F352  16   8   ADC #$0003
32:F355  16   8   STA $08           ; Move the starting Y down three pixels.
32:F357  16   8   SEP #$20
32:F359   8   8   LDA #$28
32:F35B   8   8   STA $38           ; Begin a 40-visit approach.
32:F35D   8   8   STZ $39           ; Clear the impact latch.
32:F35F   8   8   LDA #$02
32:F361   8   8   STA $12           ; Use draw mode 2.
32:F363   8   8   LDA #$0F
32:F365   8   8   JML $04B967       ; Tail-call selector 15.
```

### 32:F369

Set up the intercepting hand.

```asm
; Source    M   X   Instruction       Interpretation
32:F369   8   8   LDA #$7F
32:F36B   8   8   STA $27           ; Set HP $7F.
32:F36D   8   8   LDA #$01
32:F36F   8   8   STA $28           ; Use receiver 1.
32:F371   8   8   LDA #$06
32:F373   8   8   STA $26           ; Set damage 6.
32:F375   8   8   LDA #$21
32:F377   8   8   STA $20
32:F379   8   8   LDA #$EA
32:F37B   8   8   STA $21           ; Complete descriptor $EA21.
32:F37D   8   8   REP #$20
32:F37F  16   8   LDA #$FFC0
32:F382  16   8   STA $1A           ; Set speed to -64 subpixels.
32:F384  16   8   LDA $05
32:F386  16   8   CLC
32:F387  16   8   ADC #$FFE4
32:F38A  16   8   STA $05           ; Start 28 pixels left of the owner.
32:F38C  16   8   LDA $08
32:F38E  16   8   CLC
32:F38F  16   8   ADC #$0005
32:F392  16   8   STA $08           ; Start five pixels lower.
32:F394  16   8   SEP #$20
32:F396   8   8   LDA #$40
32:F398   8   8   STA $38           ; Delay 64 visits before the fast sweep.
32:F39A   8   8   LDA #$04
32:F39C   8   8   STA $12           ; Use draw mode 4.
32:F39E   8   8   LDA #$15
32:F3A0   8   8   JML $04B967       ; Tail-call selector 21.
```

### 32:F3A4

Initialize the separate throw part.

```asm
; Source    M   X   Instruction       Interpretation
32:F3A4   8   8   LDA #$01
32:F3A6   8   8   STA $28           ; Use receiver 1.
32:F3A8   8   8   STA $26           ; Set damage 1. No HP assignment is present here.
32:F3AA   8   8   REP #$20
32:F3AC  16   8   LDA #$EA2B
32:F3AF  16   8   STA $20           ; Select descriptor $EA2B.
32:F3B1  16   8   LDA #$FC00
32:F3B4  16   8   STA $1A           ; Move left four pixels per visit.
32:F3B6  16   8   SEP #$20
32:F3B8   8   8   LDA #$0C
32:F3BA   8   8   STA $12           ; Use draw mode $0C.
32:F3BC   8   8   JSL $04D034       ; Set player control fields through the capture service.
32:F3C0   8   8   LDA #$15
32:F3C2   8   8   JML $04B967       ; Tail-call selector 21.
```

### 32:F3C6

Handle the temporary reaction state.

```asm
; Source    M   X   Instruction       Interpretation
32:F3C6   8   8   LDA $33
32:F3C8   8   8   BMI $32:F3CE      ; Negative +$33 skips the timer.
32:F3CA   8   8   DEC $30
32:F3CC   8   8   BNE $32:F3DC      ; While the decremented counter is nonzero, run the active path.
32:F3CE   8   8   JML $02DB3F       ; Tail-call the reaction service.
```

### 32:F3D2

Resume the active state.

```asm
; Source    M   X   Instruction       Interpretation
32:F3D2   8   8   LDA #$02
32:F3D4   8   8   STA $01           ; Restore state 2.
32:F3D6   8   8   BRA $32:F3DC      ; Rejoin the global check.
```

### 32:F3D8

Run the alternate service before the active gate.

```asm
; Source    M   X   Instruction       Interpretation
32:F3D8   8   8   JSL $02DDFE       ; Call the shared service before the fallthrough to the byte gate.
```

### 32:F3DC

Honor the global exit condition.

```asm
; Source    M   X   Instruction       Interpretation
32:F3DC   8   8   LDA $1F54
32:F3DF   8   8   CMP #$04
32:F3E1   8   8   BNE $32:F3E6      ; Any value other than 4 continues.
32:F3E3   8   8   STA $01           ; State 4 requests slot cleanup next visit, skipping all active calls now.
32:F3E5   8   8   RTL
```

### 32:F3E6

Run the parameter update, then submit and animate.

```asm
; Source    M   X   Instruction       Interpretation
32:F3E6   8   8   LDX $0B
32:F3E8   8   8   JSR ($F3F3,X)     ; Use +$0B to select the update word.
32:F3EB   8   8   JSL $02D636       ; Request display even if the update just selected state 4.
32:F3EF   8   8   JML $04B94A       ; Finish through the animation advance service.
```

### 32:F3FB

Follow the linked owner with byte copies.

```asm
; Source    M   X   Instruction       Interpretation
32:F3FB   8   8   LDA #$50
32:F3FD   8   8   STA $2C           ; Seed contact flags with $50.
32:F3FF   8   8   REP #$10
32:F401   8  16   LDX $3E           ; Load the owner address as a word. A remains byte-sized.
32:F403   8  16   LDA $0005,X
32:F406   8  16   STA $05           ; Copy only the low integer X byte.
32:F408   8  16   LDA $0008,X
32:F40B   8  16   STA $08           ; Copy only the low integer Y byte.
32:F40D   8  16   SEP #$10
32:F40F   8   8   JSL $04CB74       ; Run weapon interaction.
32:F413   8   8   JSL $04CB31       ; Run body contact.
32:F417   8   8   JSL $04BFAE       ; Resolve physical contact.
32:F41B   8   8   RTS
```

### 32:F41C

Select one of eight hook substates.

```asm
; Source    M   X   Instruction       Interpretation
32:F41C   8   8   LDX $03
32:F41E   8   8   JSR ($F422,X)     ; Use +3 as a byte offset into the hook table.
32:F421   8   8   RTS
```

### 32:F432

Approach for 40 updates.

```asm
; Source    M   X   Instruction       Interpretation
32:F432   8   8   JSL $02D7F3       ; Integrate X speed before decrementing.
32:F436   8   8   DEC $38
32:F438   8   8   BNE $32:F448      ; Nonzero takes the ordinary interaction path.
32:F43A   8   8   INC $03
32:F43C   8   8   INC $03           ; Advance the offset by two.
32:F43E   8   8   JSR $F6A9         ; Choose a constrained velocity pair.
32:F441   8   8   LDA #$10
32:F443   8   8   JSL $04B967       ; Select 16.
32:F447   8   8   RTS
```

### 32:F448

Apply approach interaction.

```asm
; Source    M   X   Instruction       Interpretation
32:F448   8   8   JSL $04CB74       ; Run weapon checks.
32:F44C   8   8   JSL $04CB31       ; Run body contact.
32:F450   8   8   RTS
```

### 32:F451

Pursue, testing contact before moving.

```asm
; Source    M   X   Instruction       Interpretation
32:F451   8   8   JSL $04CB31       ; Return a nonzero result for accepted contact.
32:F455   8   8   BNE $32:F493      ; Branch to the health gate before any movement.
32:F457   8   8   JSL $02D78E       ; Integrate both stored speeds.
32:F45B   8   8   JSL $04C0F7       ; Resolve terrain.
32:F45F   8   8   LDA $2B
32:F461   8   8   BIT #$0C
32:F463   8   8   BNE $32:F486      ; Vertical contact bits take priority.
32:F465   8   8   BIT #$02
32:F467   8   8   BNE $32:F46E      ; Bit 1 selects the return-ready path.
32:F469   8   8   JSR $F6A9         ; Otherwise recompute aim.
32:F46C   8   8   BRA $32:F4B7      ; Continue with weapon checks.
```

### 32:F46E

Signal a missed pursuit.

```asm
; Source    M   X   Instruction       Interpretation
32:F46E   8   8   LDA $7FCD90
32:F472   8   8   ORA #$01
32:F474   8   8   STA $7FCD90       ; Set shared bit 0 without writing a low-X handoff.
32:F478   8   8   REP #$20
32:F47A  16   8   LDA #$0200
32:F47D  16   8   STA $1A           ; Set X speed to +2 pixels per visit.
32:F47F  16   8   SEP #$20
32:F481   8   8   LDA #$0E
32:F483   8   8   STA $03           ; Jump directly to substate $0E.
32:F485   8   8   RTS
```

### 32:F486

Respond to vertical contact.

```asm
; Source    M   X   Instruction       Interpretation
32:F486   8   8   REP #$20
32:F488  16   8   LDA #$FC00
32:F48B  16   8   STA $1A           ; Set X speed to -4.
32:F48D  16   8   STZ $1C           ; Clear vertical speed.
32:F48F  16   8   SEP #$20
32:F491   8   8   BRA $32:F4B7      ; Continue to weapon checks.
```

### 32:F493

Latch the player after a live contact.

```asm
; Source    M   X   Instruction       Interpretation
32:F493   8   8   LDA $09FF
32:F496   8   8   AND #$7F
32:F498   8   8   BEQ $32:F4B7      ; Zero masked player HP skips capture.
32:F49A   8   8   JSL $04D034       ; Set player control fields and timers.
32:F49E   8   8   REP #$20
32:F4A0  16   8   LDA #$FFE0
32:F4A3  16   8   STA $1C           ; Set stored Y speed $FFE0. The Y integrator subtracts it, moving down one eighth pixel.
32:F4A5  16   8   STZ $1A           ; Stop horizontal motion.
32:F4A7  16   8   SEP #$20
32:F4A9   8   8   LDA #$28
32:F4AB   8   8   STA $38           ; Set a 40-count limit.
32:F4AD   8   8   LDA #$11
32:F4AF   8   8   JSL $04B967       ; Select 17.
32:F4B3   8   8   INC $03
32:F4B5   8   8   INC $03           ; Advance to the capture phase.
32:F4B7   8   8   JSL $04CB74       ; Run weapon checks even if capture was skipped.
32:F4BB   8   8   RTS
```

### 32:F4BC

Carry the player through the slow movement phase.

```asm
; Source    M   X   Instruction       Interpretation
32:F4BC   8   8   JSR $F6E9         ; Copy hand coordinates before integration.
32:F4BF   8   8   JSL $02D812       ; Integrate Y.
32:F4C3   8   8   JSL $04C0F7       ; Resolve terrain.
32:F4C7   8   8   LDA $2B
32:F4C9   8   8   BIT #$04
32:F4CB   8   8   BNE $32:F4D1      ; Bit 2 skips the timeout.
32:F4CD   8   8   DEC $38
32:F4CF   8   8   BNE $32:F4E4      ; Continue unless the timer reached zero.
32:F4D1   8   8   INC $03
32:F4D3   8   8   INC $03           ; Enter phase 6.
32:F4D5   8   8   LDA #$12
32:F4D7   8   8   JSL $04B967       ; Select 18.
32:F4DB   8   8   REP #$20
32:F4DD  16   8   LDA #$0400
32:F4E0  16   8   STA $1C           ; Store +$0400 for upward movement.
32:F4E2  16   8   SEP #$20
32:F4E4   8   8   RTS
```

### 32:F4E5

Raise the captured player until an impact.

```asm
; Source    M   X   Instruction       Interpretation
32:F4E5   8   8   JSR $F6E9         ; Write player coordinates first.
32:F4E8   8   8   LDA $39
32:F4EA   8   8   BNE $32:F50C      ; An existing latch selects the countdown instead of moving.
32:F4EC   8   8   JSL $02D812       ; Subtract four pixels from Y.
32:F4F0   8   8   JSL $04C0F7       ; Resolve terrain.
32:F4F4   8   8   LDA $2B
32:F4F6   8   8   BIT #$08
32:F4F8   8   8   BEQ $32:F527      ; Bit 3 clear postpones the impact.
32:F4FA   8   8   LDA #$3C
32:F4FC   8   8   JSL $04D599       ; Start the 60-unit impact request.
32:F500   8   8   JSL $04CD6A       ; Call damage handling with the current part.
32:F504   8   8   LDA #$60
32:F506   8   8   STA $38           ; Load a 96-visit hold.
32:F508   8   8   INC $39           ; Latch the impact.
32:F50A   8   8   BRA $32:F527      ; Return without decrementing on this visit.
```

### 32:F50C

Expire the impact hold.

```asm
; Source    M   X   Instruction       Interpretation
32:F50C   8   8   DEC $38
32:F50E   8   8   BNE $32:F527      ; A nonzero count keeps the player held.
32:F510   8   8   LDA #$13
32:F512   8   8   JSL $04B967       ; Select 19.
32:F516   8   8   LDA #$3C
32:F518   8   8   STA $38           ; Load 60 visits.
32:F51A   8   8   INC $03
32:F51C   8   8   INC $03           ; Advance to phase 8.
32:F51E   8   8   REP #$20
32:F520  16   8   LDA #$FFE0
32:F523  16   8   STA $1C           ; Restore stored Y speed -32 subpixels.
32:F525  16   8   SEP #$20
32:F527   8   8   RTS
```

### 32:F528

Move slowly for 60 visits.

```asm
; Source    M   X   Instruction       Interpretation
32:F528   8   8   JSR $F6E9         ; Latch integer player position.
32:F52B   8   8   JSL $02D812       ; Update Y.
32:F52F   8   8   DEC $38
32:F531   8   8   BNE $32:F546      ; Continue until zero.
32:F533   8   8   LDA #$14
32:F535   8   8   JSL $04B967       ; Select 20.
32:F539   8   8   INC $03
32:F53B   8   8   INC $03           ; Advance to phase $0A.
32:F53D   8   8   REP #$20
32:F53F  16   8   LDA #$FC00
32:F542  16   8   STA $1C           ; Set stored Y speed -$0400 for four pixels downward.
32:F544  16   8   SEP #$20
32:F546   8   8   RTS
```

### 32:F547

Publish the intercept coordinate.

```asm
; Source    M   X   Instruction       Interpretation
32:F547   8   8   JSR $F6E9         ; Latch the captive before moving.
32:F54A   8   8   JSL $02D812       ; Move Y by the stored speed.
32:F54E   8   8   JSR $F6DB         ; Return zero when low Y is at least $78.
32:F551   8   8   BNE $32:F56D      ; Nonzero skips publication.
32:F553   8   8   LDA #$13
32:F555   8   8   JSL $04B967       ; Select 19.
32:F559   8   8   LDA $7FCD90
32:F55D   8   8   ORA #$01
32:F55F   8   8   STA $7FCD90       ; Set shared bit 0.
32:F563   8   8   LDA $05
32:F565   8   8   STA $7FCD91       ; Publish only low integer X. A zero byte cannot act as a pending handoff.
32:F569   8   8   INC $03
32:F56B   8   8   INC $03           ; Advance to phase $0C.
32:F56D   8   8   RTS
```

### 32:F56E

Wait for the interceptor to clear the coordinate.

```asm
; Source    M   X   Instruction       Interpretation
32:F56E   8   8   JSR $F6E9         ; Continue copying captive position.
32:F571   8   8   LDA $7FCD91
32:F575   8   8   BNE $32:F590      ; Nonzero keeps waiting.
32:F577   8   8   JSL $04D0C0       ; Call the conditional player release service.
32:F57B   8   8   LDA #$0F
32:F57D   8   8   JSL $04B967       ; Select 15.
32:F581   8   8   REP #$20
32:F583  16   8   LDA #$0200
32:F586  16   8   STA $1A           ; Return to the right at +2 pixels per visit.
32:F588  16   8   STZ $1C           ; Zero Y speed.
32:F58A  16   8   SEP #$20
32:F58C   8   8   INC $03
32:F58E   8   8   INC $03           ; Advance to phase $0E.
32:F590   8   8   RTS
```

### 32:F591

Wait for both low bits, then converge on the linked owner.

```asm
; Source    M   X   Instruction       Interpretation
32:F591   8   8   LDA $7FCD90
32:F595   8   8   AND #$03
32:F597   8   8   CMP #$03
32:F599   8   8   BNE $32:F5B7      ; Both request bits must be set before return movement.
32:F59B   8   8   JSL $02D7F3       ; Integrate X before measuring distance.
32:F59F   8   8   REP #$10
32:F5A1   8  16   LDX $3E           ; Obtain owner from +$3E as a word.
32:F5A3   8  16   JSL $08B170       ; The shared helper corrects low Y and returns carry from a low-X distance comparison.
32:F5A7   8  16   BCS $32:F5B7      ; Carry set keeps the hand active.
32:F5A9   8  16   LDA $7FCD90
32:F5AD   8  16   ORA #$80
32:F5AF   8  16   STA $7FCD90       ; Publish shared bit 7.
32:F5B3   8  16   LDA #$04
32:F5B5   8  16   STA $01           ; Select cleanup on the next visit.
32:F5B7   8  16   SEP #$10          ; Restore byte indices.
32:F5B9   8   8   RTS
```

### 32:F63A

Wait for both low bits, then converge on the linked owner.

```asm
; Source    M   X   Instruction       Interpretation
32:F63A   8   8   LDA $7FCD90
32:F63E   8   8   AND #$03
32:F640   8   8   CMP #$03
32:F642   8   8   BNE $32:F660      ; Both request bits must be set before return movement.
32:F644   8   8   JSL $02D7F3       ; Integrate X before measuring distance.
32:F648   8   8   REP #$10
32:F64A   8  16   LDX $3E           ; Obtain owner from +$3E as a word.
32:F64C   8  16   JSL $08B170       ; The shared helper corrects low Y and returns carry from a low-X distance comparison.
32:F650   8  16   BCS $32:F660      ; Carry set keeps the hand active.
32:F652   8  16   LDA $7FCD90
32:F656   8  16   ORA #$80
32:F658   8  16   STA $7FCD90       ; Publish shared bit 7.
32:F65C   8  16   LDA #$04
32:F65E   8  16   STA $01           ; Select cleanup on the next visit.
32:F660   8  16   SEP #$10          ; Restore byte indices.
32:F662   8   8   RTS
```

### 32:F5BA

Select the intercepting hand phase.

```asm
; Source    M   X   Instruction       Interpretation
32:F5BA   8   8   LDX $03
32:F5BC   8   8   JSR ($F5C0,X)     ; Use +3 as an even offset into three words.
32:F5BF   8   8   RTS
```

### 32:F5C6

Delay the fast sweep for 64 visits.

```asm
; Source    M   X   Instruction       Interpretation
32:F5C6   8   8   JSL $02D7F3       ; Integrate X first.
32:F5CA   8   8   DEC $38
32:F5CC   8   8   BNE $32:F5E3      ; Nonzero postpones the sweep.
32:F5CE   8   8   INC $03
32:F5D0   8   8   INC $03           ; Advance the offset by two.
32:F5D2   8   8   REP #$20
32:F5D4  16   8   LDA #$FC00
32:F5D7  16   8   STA $1A           ; Set X speed to -4 pixels.
32:F5D9  16   8   STZ $1C           ; Clear Y speed.
32:F5DB  16   8   SEP #$20
32:F5DD   8   8   LDA #$16
32:F5DF   8   8   JSL $04B967       ; Select 22.
32:F5E3   8   8   RTS
```

### 32:F5E4

Handle a low-byte intercept.

```asm
; Source    M   X   Instruction       Interpretation
32:F5E4   8   8   JSR $F6F8         ; Check the shared marker before moving.
32:F5E7   8   8   BEQ $32:F60B      ; A miss continues into terrain processing.
32:F5E9   8   8   JSL $04CD6A       ; Attempt the damage response.
32:F5ED   8   8   LDA $09FF
32:F5F0   8   8   AND #$7F
32:F5F2   8   8   BEQ $32:F635      ; Zero masked player HP skips creation and goes to weapon checks.
32:F5F4   8   8   JSR $F70C         ; Try a new parameter 6 slot. No return flag is tested.
32:F5F7   8   8   REP #$20
32:F5F9  16   8   LDA #$0200
32:F5FC  16   8   STA $1A           ; Set X speed to +2.
32:F5FE  16   8   SEP #$20
32:F600   8   8   LDA #$00
32:F602   8   8   STA $7FCD91       ; Clear the marker even on allocation failure.
32:F606   8   8   INC $03
32:F608   8   8   INC $03           ; Enter the return phase.
32:F60A   8   8   RTS
```

### 32:F60B

Move the interceptor when the marker test fails.

```asm
; Source    M   X   Instruction       Interpretation
32:F60B   8   8   JSL $02D7F3       ; Move horizontally.
32:F60F   8   8   JSL $04C0F7       ; Resolve terrain.
32:F613   8   8   LDA $2B
32:F615   8   8   BIT #$03
32:F617   8   8   BEQ $32:F631      ; Neither lateral bit set continues to interactions.
32:F619   8   8   REP #$20
32:F61B  16   8   LDA #$0200
32:F61E  16   8   STA $1A           ; On contact reverse to +2.
32:F620  16   8   SEP #$20
32:F622   8   8   LDA $7FCD90
32:F626   8   8   ORA #$02
32:F628   8   8   STA $7FCD90       ; Publish bit 1 without a throw.
32:F62C   8   8   INC $03
32:F62E   8   8   INC $03           ; Enter return.
32:F630   8   8   RTS
```

### 32:F631

Run normal contact when the sweep continues.

```asm
; Source    M   X   Instruction       Interpretation
32:F631   8   8   JSL $04CB31       ; Check player contact.
32:F635   8   8   JSL $04CB74       ; Check weapon contacts.
32:F639   8   8   RTS
```

### 32:F663

Select the throw phase.

```asm
; Source    M   X   Instruction       Interpretation
32:F663   8   8   LDX $03
32:F665   8   8   JSR ($F669,X)     ; Read one of two offsets by +3.
32:F668   8   8   RTS
```

### 32:F66D

Move the new throw slot until terrain returns a nonzero byte.

```asm
; Source    M   X   Instruction       Interpretation
32:F66D   8   8   JSR $F6E9         ; Copy the part position to the player.
32:F670   8   8   JSL $02D7F3       ; Move left.
32:F674   8   8   JSL $04C0F7       ; Resolve terrain.
32:F678   8   8   LDA $2B
32:F67A   8   8   BEQ $32:F68A      ; Zero keeps the throw in flight. No particular wall bit is required.
32:F67C   8   8   LDA #$30
32:F67E   8   8   JSL $04D577       ; Start a 48-unit impact request.
32:F682   8   8   INC $03
32:F684   8   8   INC $03           ; Advance to the hold.
32:F686   8   8   LDA #$30
32:F688   8   8   STA $38           ; Load 48.
32:F68A   8   8   RTS
```

### 32:F68B

End the throw after 48 hold visits.

```asm
; Source    M   X   Instruction       Interpretation
32:F68B   8   8   JSR $F6E9         ; Keep the player at the current location.
32:F68E   8   8   DEC $38
32:F690   8   8   BNE $32:F6A4      ; Wait for zero.
32:F692   8   8   JSL $04D0C0       ; Request player release.
32:F696   8   8   LDA $7FCD90
32:F69A   8   8   ORA #$02
32:F69C   8   8   STA $7FCD90       ; Set shared bit 1.
32:F6A0   8   8   LDA #$04
32:F6A2   8   8   STA $01           ; Schedule cleanup.
32:F6A4   8   8   RTS
```

### 32:F6A5

Discard the part.

```asm
; Source    M   X   Instruction       Interpretation
32:F6A5   8   8   JML $02D928       ; Tail-call slot-only cleanup. The initial and secondary constructors have no placement marker.
```

### 32:F6A9

Constrain the player-relative direction.

```asm
; Source    M   X   Instruction       Interpretation
32:F6A9   8   8   SEP #$30
32:F6AB   8   8   JSL $04D308       ; The direction service stages the part and player integer coordinates and restores caller widths.
32:F6AF   8   8   AND #$7F
32:F6B1   8   8   CMP #$1E
32:F6B3   8   8   BCS $32:F6C5      ; Masked values at least $1E become $1E.
32:F6B5   8   8   CMP #$12
32:F6B7   8   8   BCS $32:F6C7      ; Keep values $12 through $1D.
32:F6B9   8   8   CMP #$10
32:F6BB   8   8   BCC $32:F6C1      ; Below $10 selects $18.
32:F6BD   8   8   LDA #$12
32:F6BF   8   8   BRA $32:F6C7      ; Values $10 and $11 become $12.
```

### 32:F6C1

Choose the horizontal direction.

```asm
; Source    M   X   Instruction       Interpretation
32:F6C1   8   8   LDA #$18
32:F6C3   8   8   BRA $32:F6C7      ; Use $18, whose velocity pair has zero Y.
```

### 32:F6C5

Read and double the selected signed velocity pair.

```asm
; Source    M   X   Instruction       Interpretation
32:F6C5   8   8   LDA #$1E          ; Use direction $1E at the upper bound.
32:F6C7   8   8   ASL A             ; Two shifts produce a four-byte stride in byte Y.
32:F6C8   8   8   ASL A
32:F6C9   8   8   TAY
32:F6CA   8   8   REP #$20
32:F6CC  16   8   LDA $E18E,Y       ; Read the signed X word under inherited DBR $06.
32:F6CF  16   8   ASL A
32:F6D0  16   8   STA $1A           ; Store twice the table speed.
32:F6D2  16   8   LDA $E190,Y       ; Read the second word of the same record.
32:F6D5  16   8   ASL A
32:F6D6  16   8   STA $1C           ; Store twice the Y speed for the subtractive integrator.
32:F6D8  16   8   SEP #$20
32:F6DA   8   8   RTS
```

### 32:F6DB

Test low integer Y only.

```asm
; Source    M   X   Instruction       Interpretation
32:F6DB   8   8   SEP #$30
32:F6DD   8   8   LDA $08           ; A8 reads only +8.
32:F6DF   8   8   CMP #$78
32:F6E1   8   8   BCS $32:F6E6      ; Unsigned Y at least 120 returns zero. Lower values return one.
32:F6E3   8   8   LDA #$01
32:F6E5   8   8   RTS
```

### 32:F6E6

Accept the low Y threshold.

```asm
; Source    M   X   Instruction       Interpretation
32:F6E6   8   8   LDA #$00          ; Return zero, setting Z.
32:F6E8   8   8   RTS
```

### 32:F6E9

Copy the captive coordinates.

```asm
; Source    M   X   Instruction       Interpretation
32:F6E9   8   8   REP #$20
32:F6EB  16   8   LDA $05
32:F6ED  16   8   STA $09DD         ; Replace integer player X only.
32:F6F0  16   8   LDA $08
32:F6F2  16   8   STA $09E0         ; Replace integer player Y only. Both fractions survive.
32:F6F5  16   8   SEP #$20
32:F6F7   8   8   RTS
```

### 32:F6F8

Test the pending intercept marker.

```asm
; Source    M   X   Instruction       Interpretation
32:F6F8   8   8   LDA $7FCD91
32:F6FC   8   8   BEQ $32:F706      ; Zero means no pending marker.
32:F6FE   8   8   LDA $05
32:F700   8   8   CMP $7FCD91       ; Compare low part X with the nonzero marker as bytes.
32:F704   8   8   BMI $32:F709      ; The negative flag of the difference is decisive, with no overflow correction. Equality returns zero.
32:F706   8   8   LDA #$00
32:F708   8   8   RTS
```

### 32:F709

Accept the intercept.

```asm
; Source    M   X   Instruction       Interpretation
32:F709   8   8   LDA #$01          ; Return one.
32:F70B   8   8   RTS
```

### 32:F70C

Spawn another primary ID $43 with parameter 6.

```asm
; Source    M   X   Instruction       Interpretation
32:F70C   8   8   REP #$10
32:F70E   8  16   JSL $02D8A7       ; Allocate in the primary enemy pool with X16.
32:F712   8  16   BNE $32:F737      ; A full pool skips construction.
32:F714   8  16   INC $0000,X       ; Claim the free record.
32:F717   8  16   LDA #$43
32:F719   8  16   STA $000A,X       ; Set ID $43.
32:F71C   8  16   LDA $18
32:F71E   8  16   STA $0018,X       ; Copy +$18.
32:F721   8  16   LDA $16
32:F723   8  16   STA $0016,X       ; Copy +$16.
32:F726   8  16   LDA #$06
32:F728   8  16   STA $000B,X       ; Choose the throw initializer.
32:F72B   8  16   REP #$20
32:F72D  16  16   LDA $05
32:F72F  16  16   STA $0005,X       ; Copy integer X.
32:F732  16  16   LDA $08
32:F734  16  16   STA $0008,X       ; Copy integer Y. No owner pointer is stored here.
32:F737  16  16   SEP #$30          ; Restore both byte widths.
32:F739   8   8   RTS
```

### 08:B170

Correct low Y when the unsigned byte distance is at least four.

```asm
; Source    M   X   Instruction       Interpretation
08:B170   8  16   REP #$10
08:B172   8  16   LDA $08           ; A8 loads low Y and X16 addresses the owner.
08:B174   8  16   SEC
08:B175   8  16   SBC $0008,X
08:B178   8  16   TAY
08:B179   8  16   BCS $08:B17E      ; No borrow means the magnitude already fits in A.
08:B17B   8  16   EOR #$FF
08:B17D   8  16   INC A
08:B17E   8  16   CMP #$04
08:B180   8  16   BCC $08:B18B      ; Below four pixels skip vertical correction.
08:B182   8  16   TYA
08:B183   8  16   BPL $08:B189      ; The saved byte difference selects correction direction via its sign bit.
08:B185   8  16   INC $08           ; Increment only the low byte.
08:B187   8  16   BRA $08:B18B      ; Join the X comparison.
```

### 08:B189

Return the result of the horizontal comparison.

```asm
; Source    M   X   Instruction       Interpretation
08:B189   8  16   DEC $08           ; Decrement only the low Y byte on the other sign.
08:B18B   8  16   LDA $05
08:B18D   8  16   SEC
08:B18E   8  16   SBC $0005,X       ; Subtract owner low X.
08:B191   8  16   BCS $08:B196      ; On borrow take the two’s complement magnitude.
08:B193   8  16   EOR #$FF
08:B195   8  16   INC A
08:B196   8  16   CMP #$08          ; Carry clear means absolute difference below eight. No Y threshold participates in this final result.
08:B198   8  16   RTL
```

## Sources

- `docs/bosses/encounters/X3-Godkarmachine.md`
- `XSharp.Bosses.X3/GodkarmachinePart.cs`
- `XSharp.Bosses.X3/Godkarmachine.cs`
- `XSharp.Bosses.X3/Controllers/GodkarmachineControl.cs`
- `EnemyExtractor/RomImage.cs`
- `docs/levels/entity-proximity-activation.md`

## Open questions

- Static control flow only. No frame-by-frame input, damage eligibility, stage routing, presentation or full encounter parity was tested. The regular owner and hand paths are covered. External reaction and defeat services are treated as calls.
- GodkarmachinePart.MoveHand checks room-relative Y below 120 for selector 20. Here the helper returns zero at unsigned low Y at least $78, and only that result advances. The native inter-hand test uses bit 7 of a byte difference and rejects equality. The managed capture branch uses a full-coordinate less-than-or-equal comparison. Coordinate conversion and resulting behavior require a trace.
- MoveHand models the wall throw on the existing part and tests a room edge. The native code requests a separate parameter 6 record and tests the terrain byte. A full pool still clears the low-X handoff byte after this failed allocation. No recovery from a missing signal is assumed.
- The return distance check compares ordinary absolute differences of unsigned low X bytes, not a wrapped shortest distance or full world X. Managed Returning checks Origin.X against body.Origin.X. Screen-boundary behavior and hazards from stale slot addresses remain unverified.

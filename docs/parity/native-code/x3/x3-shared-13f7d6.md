# X3 — Shared 15-word rotation and the separate completion poll

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. The four Tunnel Rhino rush callbacks call $13:F7D6 through full 24-bit operands. Gravity Beetle calls its body $13:F7DA directly at three dash substates. Each visit cyclically shifts live words 1 through 15 by one position, leaves word zero untouched and sets the full update request to one. Carry is preserved. Only the adjacent $13:F7FC or its local $13:F800 body polls for convergence of all 16 words. The 60 ordinary rush hold visits contribute exactly four complete rotations when uninterrupted. The total phase still depends on setup, windup, travel and other writers.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM through absolute DB mirror | $0000 | 2 | Old slot fifteen during rotation. The poll instead uses this as the intermediate packed result. | `13:F7DF`, `13:F7EE`, `02:E01F`, `02:E04E`, `02:E074` |
| Low WRAM through absolute DB mirror | $0002 | 2 | Reference word for one mismatch. | `02:E031`, `02:E051`, `02:E077` |
| Low WRAM through absolute DB mirror | $0004 | 2 | Reference field under the active mask. | `02:E037`, `02:E057`, `02:E07D` |
| Low WRAM through absolute DB mirror | $0006 | 2 | Original live word on the mismatch branch. | `02:E03D`, `02:E05A`, `02:E080` |
| Low WRAM through absolute DB mirror | $0008 | 2 | Requested poll length in words, sixteen on this wrapper. | `13:F805`, `02:E01C`, `02:E0AC` |
| Low WRAM through absolute DB mirror | $000A | 2 | Pre-adjustment matches. The final comparison reads its low byte. | `02:E019`, `02:E02B`, `02:E0AF` |
| Low WRAM through absolute DB mirror | $00A1 | 1 | Full transfer request, assigned one on every rotation, poll and immediate copy. Not an increment. | `13:F7F8`, `02:E0A9`, `13:F770`, `13:F7A3`, `08:8079`, `08:8096` |
| Low WRAM through absolute DB mirror | $00A2 | 1 | Partial transfer request also cleared after the full transfer in this handler. | `08:8098` |
| Low WRAM through absolute DB mirror | $0480 | 2 | Word zero is excluded from rotation. The 16-word restore begins here at offset $0180. | `13:F808`, `02:E026`, `13:F765`, `13:F79B` |
| Low WRAM through absolute DB mirror | $0482 | 30 | Fifteen words in order from $0482 to $049E inclusive. The last wraps to the first, while the other fourteen move forward two bytes. | `13:F7DC`, `13:F7E4`, `13:F7E7`, `13:F7F1` |
| Low WRAM through absolute DB mirror | $1F57 | 1 | Global receiver mirror updated with character-specific values after the wait. | `3F:E95F`, `3F:E9EE`, `3F:EAB8`, `13:F686`, `13:F77B` |
| WRAM bank $7F | $CAC0 | 32 | Saved row at $C940 + $0180. Immediate copies address this range directly. | `13:F808`, `02:E022`, `13:F761`, `13:F797` |
| Tunnel Rhino actor at D | +$01 | 1 | Routine, with two selecting the active body. | `3F:E5E4` |
| Tunnel Rhino actor at D | +$02 | 1 | Even action displacement. Two selects rush, ten interruption and twelve recovery. | `3F:E79B`, `3F:E806`, `3F:E814`, `3F:EB96` |
| Tunnel Rhino actor at D | +$03 | 1 | Rush substate, 0, 2, 4, 6 or 8, already expressed as a table byte offset. | `3F:E926`, `3F:E953`, `3F:E973`, `3F:E9B7`, `3F:E9D0` |
| Tunnel Rhino actor at D | +$0F | 1 | Sign bit signals the windup marker or the marker required in addition to completed restoration. | `3F:E96D`, `3F:E9E2` |
| Tunnel Rhino actor at D | +$11 | 1 | Bit six determines the integer speed sign after facing is updated. | `3F:E93D`, `3F:E93F` |
| Tunnel Rhino actor at D | +$1A | 2 | Signed 8.8 speed set to plus or minus five pixels per step. | `3F:E949`, `3F:E94B` |
| Tunnel Rhino actor at D | +$26 | 1 | Damage becomes five on entry and three after restoration. | `3F:E959`, `3F:E9E8`, `3F:EAB2` |
| Tunnel Rhino actor at D | +$28 | 1 | Receiver $0D in rush, $18 after completion. | `3F:E95D`, `3F:E9EC`, `3F:EAB6` |
| Tunnel Rhino actor at D | +$2B | 1 | Either low wall bit terminates travel after this visit's rotation. | `3F:E99B`, `3F:E99D` |
| Tunnel Rhino actor at D | +$36 | 1 | Restraint latch used during the timed hold and the subsequent wait. | `3F:E9C2`, `3F:E9CC`, `3F:EB66`, `3F:EB81` |
| Tunnel Rhino actor at D | +$39 | 1 | Shared timer. Impact writes sixty, each hold visit rotates then decrements. | `3F:E94F`, `3F:E9A3`, `3F:E9BE` |
| Tunnel Rhino actor at D | +$3B | 1 | Decision latch set to two during rush setup. | `3F:E955` |
| Gravity Beetle actor at D | +$01 | 1 | Routine byte. Two runs actions and four selects terminal behavior. | `13:F23B` |
| Gravity Beetle actor at D | +$02 | 1 | Even action selector. Two enters the dash table, twelve uses immediate restoration. | `13:F3F2` |
| Gravity Beetle actor at D | +$03 | 1 | Dash substate. Offsets zero, two and four rotate. Offset six polls. | `13:F5CB`, `13:F5E1`, `13:F653`, `13:F65F`, `13:F671` |
| Gravity Beetle actor at D | +$0F | 1 | Windup and stop both inspect bit seven after a rotation. | `13:F5DB`, `13:F66B` |
| Gravity Beetle actor at D | +$26 | 1 | Dash contact damage written during the windup transition. | `13:F5E5`, `13:F775` |
| Gravity Beetle actor at D | +$28 | 1 | Receiver returned to $14 at dash recovery. | `13:F684`, `13:F779` |
| Gravity Beetle actor at D | +$2B | 1 | Low two bits choose the wall stop before the overlap test. | `13:F631`, `13:F633` |
| Gravity Beetle actor at D | +$3A | 1 | Terminal substate. Zero admits a complete byte copy. | `13:F78A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FAD9` | `B0 FC` | `80` | `80:FCB0` | `80:DD24` | Family three word $55. |
| `80:FAE1` | `C4 FC` | `80` | `80:FCC4` | `80:DD24` | Family three word $59. |
| `3F:E5E9` | `17 E6` | `3F` | `3F:E617` | `3F:E5E6` | Raw byte offset $00. |
| `3F:E5EB` | `93 E7` | `3F` | `3F:E793` | `3F:E5E6` | Raw byte offset $02. |
| `3F:E5ED` | `E4 EA` | `3F` | `3F:EAE4` | `3F:E5E6` | Raw byte offset $04. |
| `3F:E5EF` | `F5 E5` | `3F` | `3F:E5F5` | `3F:E5E6` | Raw byte offset $06. |
| `3F:E5F1` | `01 E6` | `3F` | `3F:E601` | `3F:E5E6` | Raw byte offset $08. |
| `3F:E5F3` | `07 E6` | `3F` | `3F:E607` | `3F:E5E6` | Raw byte offset $0A. |
| `3F:E84F` | `5D E8` | `3F` | `3F:E85D` | `3F:E79D` | Raw byte offset $00. |
| `3F:E851` | `26 E9` | `3F` | `3F:E926` | `3F:E79D` | Raw byte offset $02. |
| `3F:E853` | `F4 E9` | `3F` | `3F:E9F4` | `3F:E79D` | Raw byte offset $04. |
| `3F:E855` | `62 EA` | `3F` | `3F:EA62` | `3F:E79D` | Raw byte offset $06. |
| `3F:E857` | `9A EA` | `3F` | `3F:EA9A` | `3F:E79D` | Raw byte offset $08. |
| `3F:E859` | `AA EA` | `3F` | `3F:EAAA` | `3F:E79D` | Raw byte offset $0A. |
| `3F:E85B` | `BE EA` | `3F` | `3F:EABE` | `3F:E79D` | Raw byte offset $0C. |
| `3F:E92B` | `35 E9` | `3F` | `3F:E935` | `3F:E928` | Raw byte offset $00. |
| `3F:E92D` | `69 E9` | `3F` | `3F:E969` | `3F:E928` | Raw byte offset $02. |
| `3F:E92F` | `7C E9` | `3F` | `3F:E97C` | `3F:E928` | Raw byte offset $04. |
| `3F:E931` | `BA E9` | `3F` | `3F:E9BA` | `3F:E928` | Raw byte offset $06. |
| `3F:E933` | `DC E9` | `3F` | `3F:E9DC` | `3F:E928` | Raw byte offset $08. |
| `13:F240` | `6E F2` | `13` | `13:F26E` | `13:F23D` | Raw byte offset $00. |
| `13:F242` | `EA F3` | `13` | `13:F3EA` | `13:F23D` | Raw byte offset $02. |
| `13:F244` | `8A F7` | `13` | `13:F78A` | `13:F23D` | Raw byte offset $04. |
| `13:F246` | `4C F2` | `13` | `13:F24C` | `13:F23D` | Raw byte offset $06. |
| `13:F248` | `58 F2` | `13` | `13:F258` | `13:F23D` | Raw byte offset $08. |
| `13:F24A` | `5E F2` | `13` | `13:F25E` | `13:F23D` | Raw byte offset $0A. |
| `13:F495` | `A3 F4` | `13` | `13:F4A3` | `13:F3F4` | Raw byte offset $00. |
| `13:F497` | `CB F5` | `13` | `13:F5CB` | `13:F3F4` | Raw byte offset $02. |
| `13:F499` | `92 F6` | `13` | `13:F692` | `13:F3F4` | Raw byte offset $04. |
| `13:F49B` | `C4 F6` | `13` | `13:F6C4` | `13:F3F4` | Raw byte offset $06. |
| `13:F49D` | `0F F7` | `13` | `13:F70F` | `13:F3F4` | Raw byte offset $08. |
| `13:F49F` | `44 F7` | `13` | `13:F744` | `13:F3F4` | Raw byte offset $0A. |
| `13:F4A1` | `5D F7` | `13` | `13:F75D` | `13:F3F4` | Raw byte offset $0C. |
| `13:F5D0` | `D8 F5` | `13` | `13:F5D8` | `13:F5CD` | Raw byte offset $00. |
| `13:F5D2` | `08 F6` | `13` | `13:F608` | `13:F5CD` | Raw byte offset $02. |
| `13:F5D4` | `68 F6` | `13` | `13:F668` | `13:F5CD` | Raw byte offset $04. |
| `13:F5D6` | `7A F6` | `13` | `13:F67A` | `13:F5CD` | Raw byte offset $06. |
| `13:F78F` | `95 F7` | `13` | `13:F795` | `13:F78C` | Raw byte offset $00. |
| `13:F791` | `B0 F7` | `13` | `13:F7B0` | `13:F78C` | Raw byte offset $02. |
| `13:F793` | `B4 F7` | `13` | `13:F7B4` | `13:F78C` | Raw byte offset $04. |
| `13:F7D7` | `DA F7` | `13` | `13:F7DA` | `13:F7D6` | Local rotation body. |
| `80:FCB1` | `E4 E5 3F` | encoded | `3F:E5E4` | `80:FCB0` | Family three ID $55. JSL to $3FE5E4. |
| `3F:E794` | `D5 D8 04` | encoded | `04:D8D5` | `3F:E793` | First actor active callback. JSL to $04D8D5. |
| `3F:E798` | `64 DF 02` | encoded | `02:DF64` | `3F:E797` | First actor active callback. JSL to $02DF64. |
| `3F:E7A5` | `88 EB` | `3F` | `3F:EB88` | `3F:E7A4` | First actor active callback. JSR to $3FEB88. |
| `3F:E7A8` | `74 CB 04` | encoded | `04:CB74` | `3F:E7A7` | Receiver scan. |
| `3F:E7B0` | `EF E7` | `3F` | `3F:E7EF` | `3F:E7AF` | First actor active callback. JSR to $3FE7EF. |
| `3F:E819` | `67 B9 04` | encoded | `04:B967` | `3F:E818` | Select a control script. |
| `3F:E936` | `D6 F7 13` | encoded | `13:F7D6` | `3F:E935` | Long entry for the rotation. |
| `3F:E93A` | `3F E1 02` | encoded | `02:E13F` | `3F:E939` | Resolve facing. |
| `3F:E965` | `67 B9 04` | encoded | `04:B967` | `3F:E964` | Select a control script. |
| `3F:E96A` | `D6 F7 13` | encoded | `13:F7D6` | `3F:E969` | Long entry for the rotation. |
| `3F:E978` | `67 B9 04` | encoded | `04:B967` | `3F:E977` | Select a control script. |
| `3F:E97D` | `D6 F7 13` | encoded | `13:F7D6` | `3F:E97C` | Long entry for the rotation. |
| `3F:E981` | `F3 D7 02` | encoded | `02:D7F3` | `3F:E980` | Every travel visit rotates, including the impact visit. JSL to $02D7F3. |
| `3F:E985` | `7D EC` | `3F` | `3F:EC7D` | `3F:E984` | Every travel visit rotates, including the impact visit. JSR to $3FEC7D. |
| `3F:E98D` | `5C CC 04` | encoded | `04:CC5C` | `3F:E98C` | Overlap check. |
| `3F:E995` | `E1 EB` | `3F` | `3F:EBE1` | `3F:E994` | Every travel visit rotates, including the impact visit. JSR to $3FEBE1. |
| `3F:E998` | `F7 C0 04` | encoded | `04:C0F7` | `3F:E997` | Every travel visit rotates, including the impact visit. JSL to $04C0F7. |
| `3F:E9AC` | `80 D5 04` | encoded | `04:D580` | `3F:E9AB` | Every travel visit rotates, including the impact visit. JSL to $04D580. |
| `3F:E9B2` | `2B 80 01` | encoded | `01:802B` | `3F:E9B1` | Event request. |
| `3F:E9BB` | `D6 F7 13` | encoded | `13:F7D6` | `3F:E9BA` | Long entry for the rotation. |
| `3F:E9C9` | `EF D1 04` | encoded | `04:D1EF` | `3F:E9C8` | Hold rotates once per visit, before decrement. JSL to $04D1EF. |
| `3F:E9D5` | `67 B9 04` | encoded | `04:B967` | `3F:E9D4` | Select a control script. |
| `3F:E9DA` | `66 EB` | `3F` | `3F:EB66` | `3F:E9D9` | Wait continuation. JMP to $3FEB66. |
| `3F:E9DD` | `FC F7 13` | encoded | `13:F7FC` | `3F:E9DC` | Cross-bank restoration poll. |
| `3F:E9F2` | `94 EB` | `3F` | `3F:EB94` | `3F:E9F1` | Normal rush completion. JMP to $3FEB94. |
| `3F:EAAB` | `FC F7 13` | encoded | `13:F7FC` | `3F:EAAA` | Cross-bank restoration poll. |
| `3F:EABC` | `A1 EB` | `3F` | `3F:EBA1` | `3F:EABB` | Interrupted rush completion. JMP to $3FEBA1. |
| `3F:EB74` | `EF D1 04` | encoded | `04:D1EF` | `3F:EB73` | Existing restraint during a wait. JSL to $04D1EF. |
| `3F:EB84` | `CA D1 04` | encoded | `04:D1CA` | `3F:EB83` | Acquire restraint if eligible. JSL to $04D1CA. |
| `3F:EB9D` | `67 B9 04` | encoded | `04:B967` | `3F:EB9C` | Select a control script. |
| `80:FCC5` | `39 F2 13` | encoded | `13:F239` | `80:FCC4` | Family three ID $59. JSL to $13F239. |
| `13:F3EB` | `D5 D8 04` | encoded | `04:D8D5` | `13:F3EA` | Second actor active callback. JSL to $04D8D5. |
| `13:F3EF` | `64 DF 02` | encoded | `02:DF64` | `13:F3EE` | Second actor active callback. JSL to $02DF64. |
| `13:F3F8` | `74 CB 04` | encoded | `04:CB74` | `13:F3F7` | Receiver scan. |
| `13:F5D9` | `DA F7` | `13` | `13:F7DA` | `13:F5D8` | Local rotation body. |
| `13:F5EA` | `67 B9 04` | encoded | `04:B967` | `13:F5E9` | Select a control script. |
| `13:F609` | `DA F7` | `13` | `13:F7DA` | `13:F608` | Local rotation body. |
| `13:F60C` | `8E D7 02` | encoded | `02:D78E` | `13:F60B` | Dash travel. JSL to $02D78E. |
| `13:F610` | `12 F8` | `13` | `13:F812` | `13:F60F` | Dash travel. JSR to $13F812. |
| `13:F61C` | `00 80 01` | encoded | `01:8000` | `13:F61B` | Event request. |
| `13:F626` | `79 F9` | `13` | `13:F979` | `13:F625` | Dash travel. JSR to $13F979. |
| `13:F62B` | `A0 F9` | `13` | `13:F9A0` | `13:F62A` | Select a stop on wall or overlap. JSR to $13F9A0. |
| `13:F62E` | `F7 C0 04` | encoded | `04:C0F7` | `13:F62D` | Select a stop on wall or overlap. JSL to $04C0F7. |
| `13:F642` | `5C CC 04` | encoded | `04:CC5C` | `13:F641` | Overlap check. |
| `13:F64F` | `7C F8` | `13` | `13:F87C` | `13:F64E` | Select a stop on wall or overlap. JSR to $13F87C. |
| `13:F658` | `67 B9 04` | encoded | `04:B967` | `13:F657` | Select a control script. |
| `13:F664` | `67 B9 04` | encoded | `04:B967` | `13:F663` | Select a control script. |
| `13:F669` | `DA F7` | `13` | `13:F7DA` | `13:F668` | Local rotation body. |
| `13:F676` | `67 B9 04` | encoded | `04:B967` | `13:F675` | Select a control script. |
| `13:F67B` | `00 F8` | `13` | `13:F800` | `13:F67A` | Local restoration setup. |
| `13:F680` | `68 F8` | `13` | `13:F868` | `13:F67F` | Dash restoration. JSR to $13F868. |
| `13:F787` | `68 F8` | `13` | `13:F868` | `13:F786` | Immediate restoration on the interrupted path. JMP to $13F868. |
| `13:F7FD` | `00 F8` | `13` | `13:F800` | `13:F7FC` | Local restoration setup. |
| `13:F80C` | `16 E0 02` | encoded | `02:E016` | `13:F80B` | Compare and adjust. |
| `02:E02F` | `9D E0` | `02` | `02:E09D` | `02:E02E` | Count full-word matches before adjustment. JMP to $02E09D. |
| `02:E0A3` | `1F E0` | `02` | `02:E01F` | `02:E0A2` | Write the rebuilt word and advance. JMP to $02E01F. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 13:F7D6

Long entry for the four cross-bank calls.

```asm
; Source    M   X   Instruction       Interpretation
13:F7D6   8   8   JSR $F7DA         ; JSR uses bank $13. The body returns with RTS. No count, pointer or actor argument is passed.
13:F7D9   8   8   RTL               ; RTL consumes the original long return, preserving the body's status.
```

### 13:F7DA

Rotate words 1 through 15 in place.

```asm
; Source    M   X   Instruction       Interpretation
13:F7DA   8   8   REP #$20          ; Widen only A. All seven reviewed callers enter M8 X8. X8 is required because the following LDX immediate has one operand byte.
```

### 13:F7DC

Rotate words 1 through 15 in place.

```asm
; Source    M   X   Instruction       Interpretation
13:F7DC  16   8   LDA $049E         ; Read the last live word at $049E before the descending copy overwrites it.
13:F7DF  16   8   STA $0000         ; Absolute scratch $0000 and $0001 receive that word, independent of actor D.
13:F7E2  16   8   LDX #$1A          ; X starts at $1A, the byte offset of source word 14 from $0482.
13:F7E4  16   8   LDA $0482,X       ; Read word 14 first, then 13 down to 1. Fourteen source addresses descend from $049C to $0482.
13:F7E7  16   8   STA $0484,X       ; Store two bytes farther forward, descending from $049E to $0484. Reading high to low prevents overwriting a later source.
13:F7EA  16   8   DEX               ; First decrement.
13:F7EB  16   8   DEX               ; Second decrement sets N for the loop. Neither decrement changes carry.
13:F7EC  16   8   BPL $13:F7E4      ; Continue with X = $18 through $00. After the copy with X zero the two decrements leave $FE and terminate.
13:F7EE  16   8   LDA $0000         ; Recover the displaced final word from scratch.
13:F7F1  16   8   STA $0482         ; Wrap old slot 15 to slot 1. Word zero at $0480 is outside all reads and writes.
13:F7F4  16   8   SEP #$20          ; Return A to byte width. The hidden high byte retains the saved word's upper byte.
```

### 13:F7F6

Rotate words 1 through 15 in place.

```asm
; Source    M   X   Instruction       Interpretation
13:F7F6   8   8   LDA #$01          ; A low = one, N = zero, Z = zero. No instruction in this body changes C or V.
13:F7F8   8   8   STA $00A1         ; Overwrite the request with one even if the words were already identical. Repeated calls still rotate.
13:F7FB   8   8   RTS               ; X = $FE. Y, direct page and data bank are unchanged. Return to either a local caller or the wrapper.
```

### 80:DD20

Body dispatch context.

```asm
; Source    M   X   Instruction       Interpretation
80:DD20   8   8   LDA $0A           ; Read an actor byte and double it.
80:DD22   8   8   ASL A
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; The two family three roots use words at $80:FAD9 and $80:FAE1.
```

### 80:FCB0

Family three ID $55.

```asm
; Source    M   X   Instruction       Interpretation
80:FCB0   8   8   JSL $3FE5E4       ; Call the Tunnel Rhino body in bank $3F.
80:FCB4   8   8   RTS
```

### 3F:E5E4

First actor routine.

```asm
; Source    M   X   Instruction       Interpretation
3F:E5E4   8   8   LDX $01
3F:E5E6   8   8   JMP ($E5E9,X)     ; The routine byte at +01 indexes a program-bank word without further scaling.
```

### 3F:E793

First actor active callback.

```asm
; Source    M   X   Instruction       Interpretation
3F:E793   8   8   JSL $04D8D5
3F:E797   8   8   JSL $02DF64
3F:E79B   8   8   LDX $02           ; Load action byte. +03 is a separate substate byte.
3F:E79D   8   8   JSR ($E84F,X)     ; Action two selects rush, ten selects interrupted restoration. The action returns to the contact path.
3F:E7A0   8   8   LDA $36
3F:E7A2   8   8   BNE $3F:E7A7
3F:E7A4   8   8   JSR $EB88
3F:E7A7   8   8   JSL $04CB74       ; Receiver processing follows the action. A change of action here does not cancel an already completed rotation.
3F:E7AB   8   8   BMI $3F:E7C8
3F:E7AD   8   8   BEQ $3F:E7B2
3F:E7AF   8   8   JSR $E7EF         ; Dispatch the reaction for a nonzero, nonnegative result.
```

### 3F:E802

Choose a timed or rush-specific response.

```asm
; Source    M   X   Instruction       Interpretation
3F:E802   8   8   LDA #$1E
3F:E804   8   8   STA $39           ; Store thirty before identifying the current action.
3F:E806   8   8   LDA $02
3F:E808   8   8   CMP #$02
3F:E80A   8   8   BEQ $3F:E812      ; Action two gets the special branch.
3F:E80C   8   8   LDA #$08
3F:E80E   8   8   STA $02           ; Other actions choose eight.
3F:E810   8   8   BRA $3F:E81E
```

### 3F:E812

Select interrupted restoration.

```asm
; Source    M   X   Instruction       Interpretation
3F:E812   8   8   LDA #$0A
3F:E814   8   8   STA $02           ; Action ten later enters $3F:EAAA and checks the poll directly, without decrementing +39 here.
3F:E816   8   8   LDA #$0A
3F:E818   8   8   JSL $04B967
3F:E81C   8   8   SEC               ; Set carry on the reaction return.
3F:E81D   8   8   RTS
```

### 3F:E926

Five rush substates.

```asm
; Source    M   X   Instruction       Interpretation
3F:E926   8   8   LDX $03
3F:E928   8   8   JMP ($E92B,X)     ; Raw even +03 indexes five words. Offsets zero through six each start by rotating. Offset eight polls restoration instead.
```

### 3F:E935

Rush setup rotates once.

```asm
; Source    M   X   Instruction       Interpretation
3F:E935   8   8   JSL $13F7D6       ; Call the rotation wrapper before determining facing.
3F:E939   8   8   JSL $02E13F       ; Recompute facing from the player. The returned rotation value is not a branch input.
3F:E93D   8   8   LDA $11
3F:E93F   8   8   BIT #$40
3F:E941   8   8   BEQ $3F:E947      ; Bit six clear selects a negative speed.
3F:E943   8   8   LDA #$05
3F:E945   8   8   BRA $3F:E949
```

### 3F:E947

Commit the setup state.

```asm
; Source    M   X   Instruction       Interpretation
3F:E947   8   8   LDA #$FB
3F:E949   8   8   STA $1B           ; Store the signed integer speed, plus or minus five.
3F:E94B   8   8   STZ $1A           ; Zero fractional speed.
3F:E94D   8   8   LDA #$1E
3F:E94F   8   8   STA $39           ; Initial thirty is later overwritten by sixty at a wall.
3F:E951   8   8   LDA #$02
3F:E953   8   8   STA $03           ; Enter windup.
3F:E955   8   8   STA $3B           ; Record the same value in the decision latch.
3F:E957   8   8   LDA #$05
3F:E959   8   8   STA $26           ; Contact damage becomes five.
3F:E95B   8   8   LDA #$0D
3F:E95D   8   8   STA $28           ; Use receiver $0D and mirror it.
3F:E95F   8   8   STA $1F57
3F:E962   8   8   LDA #$01
3F:E964   8   8   JSL $04B967       ; Start script one.
3F:E968   8   8   RTS
```

### 3F:E969

Windup rotates before examining the marker.

```asm
; Source    M   X   Instruction       Interpretation
3F:E969   8   8   JSL $13F7D6       ; This includes the last windup callback.
3F:E96D   8   8   LDA $0F
3F:E96F   8   8   BPL $3F:E97B      ; Branch on N from the +0F load, independent of the rotation's exit flags.
3F:E971   8   8   LDA #$04
3F:E973   8   8   STA $03           ; A negative marker selects travel for the next visit.
3F:E975   8   8   LDA #$03
3F:E977   8   8   JSL $04B967       ; Select script three.
3F:E97B   8   8   RTS
```

### 3F:E97C

Every travel visit rotates, including the impact visit.

```asm
; Source    M   X   Instruction       Interpretation
3F:E97C   8   8   JSL $13F7D6       ; Rotate before moving.
3F:E980   8   8   JSL $02D7F3       ; Move horizontally.
3F:E984   8   8   JSR $EC7D         ; Local travel helper.
3F:E987   8   8   REP #$10          ; Widen indices only after the rotation.
```

### 3F:E989

Every travel visit rotates, including the impact visit.

```asm
; Source    M   X   Instruction       Interpretation
3F:E989   8  16   LDX #$09D8
3F:E98C   8  16   JSL $04CC5C       ; Test against player slot $09D8.
3F:E990   8  16   SEP #$10
```

### 3F:E992

Every travel visit rotates, including the impact visit.

```asm
; Source    M   X   Instruction       Interpretation
3F:E992   8   8   BCC $3F:E997      ; This is carry from the overlap service. SEP changed X only.
3F:E994   8   8   JSR $EBE1
3F:E997   8   8   JSL $04C0F7       ; Run terrain processing.
3F:E99B   8   8   LDA $2B
3F:E99D   8   8   BIT #$03
3F:E99F   8   8   BEQ $3F:E9B9      ; Neither low wall bit set keeps travel.
3F:E9A1   8   8   LDA #$3C
3F:E9A3   8   8   STA $39           ; Load the new hold counter with sixty. No decrement occurs here.
3F:E9A5   8   8   LDA #$3C
3F:E9A7   8   8   LDX #$03
3F:E9A9   8   8   LDY #$01
3F:E9AB   8   8   JSL $04D580       ; Request the timed response.
3F:E9AF   8   8   LDA #$49
3F:E9B1   8   8   JSL $01802B       ; Request a separate event.
3F:E9B5   8   8   LDA #$06
3F:E9B7   8   8   STA $03           ; Enter hold.
3F:E9B9   8   8   RTS
```

### 3F:E9BA

Hold rotates once per visit, before decrement.

```asm
; Source    M   X   Instruction       Interpretation
3F:E9BA   8   8   JSL $13F7D6       ; The expiry visit also rotates. Sixty rotations restore the phase at hold entry if no other writer intervenes.
3F:E9BE   8   8   DEC $39           ; Pre-decrement the byte counter. The normal first visit leaves 59.
3F:E9C0   8   8   BNE $3F:E9D9      ; Test Z from DEC, not the service. A zero initial byte would wrap to 255.
3F:E9C2   8   8   LDA $36
3F:E9C4   8   8   BEQ $3F:E9CC      ; No pending restraint skips the release call.
3F:E9C6   8   8   STZ $36
3F:E9C8   8   8   JSL $04D1EF
3F:E9CC   8   8   STZ $36           ; Both expiry paths clear the ownership flag.
3F:E9CE   8   8   LDA #$08
3F:E9D0   8   8   STA $03           ; Advance to the first nonrotating substate.
3F:E9D2   8   8   LDA #$04
3F:E9D4   8   8   JSL $04B967       ; Select script four.
3F:E9D8   8   8   RTS
```

### 3F:E9D9

Wait continuation.

```asm
; Source    M   X   Instruction       Interpretation
3F:E9D9   8   8   JMP $EB66         ; Tail-call the restraint service from an unexpired hold or an incomplete finish.
```

### 3F:E9DC

Normal rush completion.

```asm
; Source    M   X   Instruction       Interpretation
3F:E9DC   8   8   JSL $13F7FC       ; The different operand $13:F7FC requests a convergence poll.
3F:E9E0   8   8   BCS $3F:E9D9      ; Carry set keeps waiting without reading the marker.
3F:E9E2   8   8   LDA $0F
3F:E9E4   8   8   BPL $3F:E9D9      ; Clear carry also requires a negative +0F. A later visit polls again if the marker is absent.
3F:E9E6   8   8   LDA #$03
3F:E9E8   8   8   STA $26           ; Restore damage three.
3F:E9EA   8   8   LDA #$18
3F:E9EC   8   8   STA $28           ; Restore receiver $18 and mirror it.
3F:E9EE   8   8   STA $1F57
3F:E9F1   8   8   JMP $EB94         ; Enter ordinary recovery.
```

### 3F:EAA9

Shared immediate return.

```asm
; Source    M   X   Instruction       Interpretation
3F:EAA9   8   8   RTS               ; Interrupted restoration branches back to this RTS while busy.
```

### 3F:EAAA

Interrupted rush completion.

```asm
; Source    M   X   Instruction       Interpretation
3F:EAAA   8   8   JSL $13F7FC       ; Use the same restore poll.
3F:EAAE   8   8   BCS $3F:EAA9      ; Wait only on carry. No marker gate.
3F:EAB0   8   8   LDA #$03
3F:EAB2   8   8   STA $26
3F:EAB4   8   8   LDA #$18          ; Restore receiver $18 after damage three.
3F:EAB6   8   8   STA $28
3F:EAB8   8   8   STA $1F57
3F:EABB   8   8   JMP $EBA1         ; Go directly to the decision.
```

### 3F:EB66

Existing restraint during a wait.

```asm
; Source    M   X   Instruction       Interpretation
3F:EB66   8   8   LDA $36
3F:EB68   8   8   BEQ $3F:EB78      ; Check acquisition instead if no restraint is held.
3F:EB6A   8   8   LDA $0A03
3F:EB6D   8   8   BIT #$04
3F:EB6F   8   8   BEQ $3F:EB87      ; Wait unless the player condition is present.
3F:EB71   8   8   STZ $36           ; Clear ownership before releasing.
3F:EB73   8   8   JSL $04D1EF
3F:EB77   8   8   RTS
```

### 3F:EB78

Acquire restraint if eligible.

```asm
; Source    M   X   Instruction       Interpretation
3F:EB78   8   8   LDA $09DA
3F:EB7B   8   8   CMP #$12
3F:EB7D   8   8   BNE $3F:EB87      ; Only player state $12 reaches acquisition.
3F:EB7F   8   8   LDA #$01
3F:EB81   8   8   STA $36           ; Set the local latch.
3F:EB83   8   8   JSL $04D1CA
3F:EB87   8   8   RTS
```

### 3F:EB94

Ordinary recovery after the two gates.

```asm
; Source    M   X   Instruction       Interpretation
3F:EB94   8   8   LDA #$0C
3F:EB96   8   8   STA $02           ; Select action twelve.
3F:EB98   8   8   STZ $03           ; Clear its substate.
3F:EB9A   8   8   LDA #$00
3F:EB9C   8   8   JSL $04B967       ; Select script zero.
3F:EBA0   8   8   RTS
```

### 80:FCC4

Family three ID $59.

```asm
; Source    M   X   Instruction       Interpretation
80:FCC4   8   8   JSL $13F239       ; Call the Gravity Beetle body in bank $13.
80:FCC8   8   8   RTS
```

### 13:F239

Second actor routine.

```asm
; Source    M   X   Instruction       Interpretation
13:F239   8   8   SEP #$30          ; Explicitly select byte A and byte indices.
13:F23B   8   8   LDX $01
13:F23D   8   8   JMP ($F240,X)     ; Routine two selects active dispatch. Routine four selects the terminal table.
```

### 13:F3EA

Second actor active callback.

```asm
; Source    M   X   Instruction       Interpretation
13:F3EA   8   8   JSL $04D8D5
13:F3EE   8   8   JSL $02DF64
13:F3F2   8   8   LDX $02           ; Read the byte action.
13:F3F4   8   8   JSR ($F495,X)     ; Action two dispatches to the local dash table. Action twelve copies the saved row immediately.
13:F3F7   8   8   JSL $04CB74       ; Check contact after the action.
```

### 13:F5CB

Four local dash substates.

```asm
; Source    M   X   Instruction       Interpretation
13:F5CB   8   8   LDX $03
13:F5CD   8   8   JMP ($F5D0,X)     ; Use even +03 directly. The first three states call the short entry and the last polls.
```

### 13:F5D8

Windup calls the same rotation body without the long wrapper.

```asm
; Source    M   X   Instruction       Interpretation
13:F5D8   8   8   JSR $F7DA         ; JSR $F7DA uses PBR $13. Its RTS returns directly to the marker load.
13:F5DB   8   8   LDA $0F
13:F5DD   8   8   BPL $13:F607      ; A clear sign bit ends this visit after rotation.
13:F5DF   8   8   LDA #$02
13:F5E1   8   8   STA $03           ; Negative marker switches to travel.
13:F5E3   8   8   LDA #$06
13:F5E5   8   8   STA $26           ; Set contact damage to six.
13:F5E7   8   8   LDA #$09
13:F5E9   8   8   JSL $04B967
13:F5ED   8   8   REP #$20
```

### 13:F5EF

Windup calls the same rotation body without the long wrapper.

```asm
; Source    M   X   Instruction       Interpretation
13:F5EF  16   8   LDA #$ED10
13:F5F2  16   8   STA $20           ; Install the dash box.
13:F5F4  16   8   LDA #$0400
13:F5F7  16   8   STA $1A           ; Start at positive four pixels per step.
13:F5F9  16   8   STZ $1C
13:F5FB  16   8   SEP #$20
```

### 13:F5FD

Windup calls the same rotation body without the long wrapper.

```asm
; Source    M   X   Instruction       Interpretation
13:F5FD   8   8   LDA $11
13:F5FF   8   8   BIT #$40
13:F601   8   8   BNE $13:F607      ; Bit six keeps positive speed, otherwise negate by replacing the high byte.
13:F603   8   8   LDA #$FC
13:F605   8   8   STA $1B
13:F607   8   8   RTS
```

### 13:F608

Dash travel.

```asm
; Source    M   X   Instruction       Interpretation
13:F608   8   8   JSR $F7DA         ; Rotate before movement on every moving visit.
13:F60B   8   8   JSL $02D78E       ; Integrate signed motion.
13:F60F   8   8   JSR $F812
13:F612   8   8   LDA $09CC
13:F615   8   8   AND #$07
13:F617   8   8   BNE $13:F61F      ; Global phase gates an event independently of the rotation.
13:F619   8   8   LDA #$73
13:F61B   8   8   JSL $018000
13:F61F   8   8   LDA $7FCD90
13:F623   8   8   BNE $13:F62A      ; Select one of two local helpers from a long-addressed flag.
13:F625   8   8   JSR $F979
13:F628   8   8   BRA $13:F62D
```

### 13:F62A

Select a stop on wall or overlap.

```asm
; Source    M   X   Instruction       Interpretation
13:F62A   8   8   JSR $F9A0
13:F62D   8   8   JSL $04C0F7       ; Movement helper paths rejoin at the terrain check.
13:F631   8   8   LDA $2B
13:F633   8   8   BIT #$03
13:F635   8   8   BNE $13:F65D      ; Either low wall bit selects the stop directly.
13:F637   8   8   REP #$10          ; Widen indices for the contact box and player slot.
```

### 13:F639

Select a stop on wall or overlap.

```asm
; Source    M   X   Instruction       Interpretation
13:F639   8  16   LDX #$ED1A
13:F63C   8  16   STX $20
13:F63E   8  16   LDX #$09D8
13:F641   8  16   JSL $04CC5C       ; The overlap helper supplies carry.
13:F645   8  16   LDX #$ED10
13:F648   8  16   STX $20
13:F64A   8  16   SEP #$10
```

### 13:F64C

Select a stop on wall or overlap.

```asm
; Source    M   X   Instruction       Interpretation
13:F64C   8   8   BCC $13:F667      ; The intervening LDX, STX and SEP preserve this carry. No overlap ends travel processing for this visit.
13:F64E   8   8   JSR $F87C
13:F651   8   8   LDA #$04
13:F653   8   8   STA $03           ; An overlap changes the substate to four.
13:F655   8   8   LDA #$0A
13:F657   8   8   JSL $04B967
13:F65B   8   8   BRA $13:F667
```

### 13:F65D

Wall stop.

```asm
; Source    M   X   Instruction       Interpretation
13:F65D   8   8   LDA #$04
13:F65F   8   8   STA $03           ; Set substate four.
13:F661   8   8   LDA #$0A
13:F663   8   8   JSL $04B967       ; Select script ten.
13:F667   8   8   RTS
```

### 13:F668

Dash stop.

```asm
; Source    M   X   Instruction       Interpretation
13:F668   8   8   JSR $F7DA         ; The last rotation occurs before reading the stop marker.
13:F66B   8   8   LDA $0F
13:F66D   8   8   BPL $13:F679      ; No marker yet keeps the stop.
13:F66F   8   8   LDA #$06
13:F671   8   8   STA $03           ; Negative marker selects restoration on the next dispatch.
13:F673   8   8   LDA #$00
13:F675   8   8   JSL $04B967
13:F679   8   8   RTS
```

### 13:F67A

Dash restoration.

```asm
; Source    M   X   Instruction       Interpretation
13:F67A   8   8   JSR $F800         ; JSR directly to $13:F800. The body supplies the same carry as the second long wrapper.
13:F67D   8   8   BCS $13:F691      ; Carry set inhibits recovery.
13:F67F   8   8   JSR $F868         ; Clear carry enters the readiness helper without a marker test.
13:F682   8   8   LDA #$14
13:F684   8   8   STA $28           ; Restore receiver $14 and mirror.
13:F686   8   8   STA $1F57
13:F689   8   8   LDA #$06
13:F68B   8   8   STA $20
13:F68D   8   8   LDA #$ED
13:F68F   8   8   STA $21           ; Complete box offset $ED06.
13:F691   8   8   RTS
```

### 13:F75D

Immediate restoration on the interrupted path.

```asm
; Source    M   X   Instruction       Interpretation
13:F75D   8   8   REP #$20          ; Select 16-bit accumulator and 8-bit indices.
```

### 13:F75F

Immediate restoration on the interrupted path.

```asm
; Source    M   X   Instruction       Interpretation
13:F75F  16   8   LDX #$1E          ; Count down from byte offset 30 by two with byte indices and word A.
13:F761  16   8   LDA $7FCAC0,X     ; Read the saved row in bank $7F.
13:F765  16   8   STA $0480,X       ; Copy all sixteen words, including word zero.
13:F768  16   8   DEX
13:F769  16   8   DEX
13:F76A  16   8   BPL $13:F761      ; Stop after X underflows to $FE.
13:F76C  16   8   SEP #$20
```

### 13:F76E

Immediate restoration on the interrupted path.

```asm
; Source    M   X   Instruction       Interpretation
13:F76E   8   8   LDA #$01
13:F770   8   8   STA $00A1         ; Raise the same full request.
13:F773   8   8   LDA #$03
13:F775   8   8   STA $26
13:F777   8   8   LDA #$14
13:F779   8   8   STA $28
13:F77B   8   8   STA $1F57
13:F77E   8   8   LDA #$06
13:F780   8   8   STA $20
13:F782   8   8   LDA #$ED
13:F784   8   8   STA $21
13:F786   8   8   JMP $F868         ; No gradual poll here.
```

### 13:F78A

Terminal dispatch.

```asm
; Source    M   X   Instruction       Interpretation
13:F78A   8   8   LDX $3A
13:F78C   8   8   JMP ($F78F,X)     ; Offset zero chooses an immediate byte copy.
```

### 13:F795

Terminal copy.

```asm
; Source    M   X   Instruction       Interpretation
13:F795   8   8   LDX #$1F          ; Here both A and X are bytes.
13:F797   8   8   LDA $7FCAC0,X
13:F79B   8   8   STA $0480,X       ; Copy all 32 bytes of the saved row.
13:F79E   8   8   DEX
13:F79F   8   8   BPL $13:F797      ; Stop after X underflows to $FF.
13:F7A1   8   8   LDA #$01
13:F7A3   8   8   STA $00A1         ; Request a full update before the remaining terminal logic.
```

### 13:F7FC

Nearby long entry polls instead of rotating.

```asm
; Source    M   X   Instruction       Interpretation
13:F7FC   8   8   JSR $F800         ; Call the 16-word setup.
13:F7FF   8   8   RTL               ; Carry comes through unchanged from that setup.
```

### 13:F800

Set up the shared convergence service.

```asm
; Source    M   X   Instruction       Interpretation
13:F800   8   8   REP #$30          ; Widen A, X and Y.
```

### 13:F802

Set up the shared convergence service.

```asm
; Source    M   X   Instruction       Interpretation
13:F802  16  16   LDA #$0010
13:F805  16  16   STA $0008         ; Write sixteen words to absolute scratch $0008.
13:F808  16  16   LDX #$0180        ; Byte offset $0180 yields live $0480 and saved $7F:CAC0.
13:F80B  16  16   JSL $02E016       ; The helper restores P then returns carry according to the pre-step match count.
13:F80F  16  16   SEP #$30          ; Narrow A and indices without changing C. X $01A0 becomes $A0 and Y is zero.
```

### 13:F811

Set up the shared convergence service.

```asm
; Source    M   X   Instruction       Interpretation
13:F811   8   8   RTS               ; Return to the poll wrapper or the local dash path.
```

### 02:E016

Count full-word matches before adjustment.

```asm
; Source    M   X   Instruction       Interpretation
02:E016  16  16   PHP               ; Preserve entry status. This path enters M16 X16.
02:E017  16  16   REP #$20
02:E019  16  16   STZ $000A
02:E01C  16  16   LDY $0008         ; Word count supplied by the caller.
02:E01F  16  16   STZ $0000
02:E022  16  16   LDA $7FC940,X     ; Read the saved word at bank $7F and the current byte displacement.
02:E026  16  16   CMP $0300,X       ; Compare all sixteen bits before changing any component.
02:E029  16  16   BNE $02:E031      ; Different words take the adjustment path, skipping the match increment.
02:E02B  16  16   INC $000A         ; Increment the count only for an already equal word.
02:E02E  16  16   JMP $E09D
```

### 02:E031

First five-bit field.

```asm
; Source    M   X   Instruction       Interpretation
02:E031  16  16   STA $0002         ; Save the reference word.
02:E034  16  16   AND #$001F
02:E037  16  16   STA $0004
02:E03A  16  16   LDA $0300,X
02:E03D  16  16   STA $0006         ; Save the live word.
02:E040  16  16   AND #$001F
02:E043  16  16   CMP $0004
02:E046  16  16   BEQ $02:E04E      ; Equal low fields stay unchanged.
02:E048  16  16   BCC $02:E04D      ; Lower live field increments. Higher decrements.
02:E04A  16  16   DEC A
02:E04B  16  16   BRA $02:E04E
```

### 02:E04D

Second five-bit field.

```asm
; Source    M   X   Instruction       Interpretation
02:E04D  16  16   INC A
02:E04E  16  16   STA $0000         ; Keep the adjusted low bits.
02:E051  16  16   LDA $0002
02:E054  16  16   AND #$03E0
02:E057  16  16   STA $0004
02:E05A  16  16   LDA $0006
02:E05D  16  16   AND #$03E0
02:E060  16  16   CMP $0004
02:E063  16  16   BEQ $02:E071      ; Middle fields equal need no change.
02:E065  16  16   BCC $02:E06D      ; Lower field adds $20. Higher subtracts $20.
02:E067  16  16   SEC
02:E068  16  16   SBC #$0020
02:E06B  16  16   BRA $02:E071
```

### 02:E06D

Third five-bit field.

```asm
; Source    M   X   Instruction       Interpretation
02:E06D  16  16   CLC
02:E06E  16  16   ADC #$0020
02:E071  16  16   ORA $0000         ; Combine low and middle bits.
02:E074  16  16   STA $0000
02:E077  16  16   LDA $0002
02:E07A  16  16   AND #$7C00
02:E07D  16  16   STA $0004
02:E080  16  16   LDA $0006
02:E083  16  16   AND #$7C00        ; The high mask excludes bit fifteen.
02:E086  16  16   CMP $0004
02:E089  16  16   BEQ $02:E097      ; Equal top fields keep their low fifteen-bit representation.
02:E08B  16  16   BCC $02:E093      ; Lower high field adds $0400. Higher subtracts $0400.
02:E08D  16  16   SEC
02:E08E  16  16   SBC #$0400
02:E091  16  16   BRA $02:E097
```

### 02:E093

Write the rebuilt word and advance.

```asm
; Source    M   X   Instruction       Interpretation
02:E093  16  16   CLC
02:E094  16  16   ADC #$0400
02:E097  16  16   ORA $0000
02:E09A  16  16   STA $0300,X       ; Only mismatched words reach this store. The three masks leave bit fifteen clear.
02:E09D  16  16   INX               ; Two increments per word.
02:E09E  16  16   INX
02:E09F  16  16   DEY               ; One decrement per word.
02:E0A0  16  16   BEQ $02:E0A5      ; Finish after sixteen comparisons for these callers.
02:E0A2  16  16   JMP $E01F
```

### 02:E0A5

Publish and test matches.

```asm
; Source    M   X   Instruction       Interpretation
02:E0A5  16  16   SEP #$20          ; Select 8-bit accumulator and 16-bit indices.
```

### 02:E0A7

Publish and test matches.

```asm
; Source    M   X   Instruction       Interpretation
02:E0A7   8  16   LDA #$01
02:E0A9   8  16   STA $00A1         ; Raise the request even on an already equal pass.
02:E0AC   8  16   LDA $0008
02:E0AF   8  16   CMP $000A         ; Compare only low count bytes. The requested count is sixteen on both boss paths.
02:E0B2   8  16   BEQ $02:E0B7      ; Equal selects the clear carry return.
02:E0B4   8  16   PLP               ; Restore the wide entry status.
```

### 02:E0B5

Still busy.

```asm
; Source    M   X   Instruction       Interpretation
02:E0B5  16  16   SEC               ; Any word that differed on entry keeps carry set even when this step finishes the adjustment.
02:E0B6  16  16   RTL
```

### 02:E0B7

All matched before adjustment.

```asm
; Source    M   X   Instruction       Interpretation
02:E0B7   8  16   PLP               ; Restore entry status.
```

### 02:E0B8

Poll completed.

```asm
; Source    M   X   Instruction       Interpretation
02:E0B8  16  16   CLC               ; For stable 15-bit inputs, completion is poll one plus the maximum component distance, at most poll 32.
02:E0B9  16  16   RTL
```

### 08:8076

Full-request consumer in the interrupt copy.

Executed from `7E:2076` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8076  7E:2076   8  16   STZ $4304         ; ROM $08:8076 corresponds to $7E:2076. The established NMI path uses D zero, DB $06 and M8 X16 here. Reset DMA channel zero's source bank.
08:8079  7E:2079   8  16   LDA $A1           ; Read direct page $A1, aliasing the absolute $00A1 request written by both helpers.
08:807B  7E:207B   8  16   BEQ $08:809A      ; If zero, skip to the separate partial-request test.
08:807D  7E:207D   8  16   STZ $2121
08:8080  7E:2080   8  16   LDA #$22
08:8082  7E:2082   8  16   STA $4301         ; Select B-bus $22.
08:8085  7E:2085   8  16   LDY #$0300
08:8088  7E:2088   8  16   STY $4302         ; Source offset $0300 in bank zero.
08:808B  7E:208B   8  16   LDY #$0200
08:808E  7E:208E   8  16   STY $4305         ; Request $0200 bytes through $04FF, including this row.
08:8091  7E:2091   8  16   LDA #$01
08:8093  7E:2093   8  16   STA $420B         ; Start channel zero.
08:8096  7E:2096   8  16   STZ $A1           ; Consume the full request.
08:8098  7E:2098   8  16   STZ $A2           ; Also clear the partial request on this path.
```

## Sources

- `docs/parity/native-code/x3/x3-service-3feb94.md`
- `docs/parity/native-code/x3/x3-service-02e016.md`
- `docs/parity/native-code/x3/x3-service-7e2043.md`
- `docs/parity/native-dispatch/x3.md`
- `XSharp.Bosses.X3/X3RushPalette.cs`
- `XSharp.Bosses.X3/TunnelRhinoPalette.cs`
- `XSharp.Bosses.X3/TunnelRhino.cs`
- `XSharp.Bosses.X3/Controllers/TunnelRhinoControl.cs`
- `XSharp.Bosses.X3/Controllers/GravityBeetlePalette.cs`
- `XSharp.Bosses.X3/GravityBeetle.cs`
- `XSharp.Bosses.X3/Controllers/GravityBeetleControl.cs`
- `XSharp.Tests/X3TunnelRhinoControlTests.cs`
- `XSharp.Tests/X3GravityBeetlePaletteTests.cs`

## Open questions

- Static comparison finds the same permutation in X3RushPalette.Rotate. TunnelRhino.OnThink passes the prior phase to TunnelRhinoPalette.Advance, which negates the restore match for PaletteBusy. GravityBeetle.OnThink supplies GravityBeetlePalette.Tick's positive match as PaletteRestored. The controls check these opposite conventions before leaving the wait. The matching branches and tests were read only. No live update schedule, rendered result or test run is claimed.
- X3RushPalette.Restore agrees for the intended 15-bit inputs. On a mismatched word the native helper rebuilds only bits 0 through 14, while managed code adjusts three components in the original word, retaining bit 15. A synthetic source $8000 and goal zero would therefore finish on native poll two and remain mismatched in the managed loop. No reviewed caller was shown to supply such a value. This is an input-domain difference, not an observed gameplay fault.
- The rotation assumes a low-WRAM data-bank mirror, byte indices and exclusive use of absolute scratch $0000 during the call. No local serialization prevents simultaneous users of this shared row. A service visit and a hardware transfer need not correspond one to one. The consumer evidence uses the ROM source range of the bank $7E interrupt copy identified by the existing relocation review.

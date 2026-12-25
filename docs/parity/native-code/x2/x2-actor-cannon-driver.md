# X2 — Cannon Driver firing order and projectile slot reuse

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. The type 3 enemy ID is $0C. The thirteen stage streams and matching native event arrays place subtype zero in stage 00 at index 4 (4096,644). Subtype one occurs at stage 01 index 149 (4800,1957), 08 index 126 (3488,1412), 10 index 58 (2248,359) and 11 index 66 (1456,2440). Indices, stages and coordinates are decimal. No placed subtype two was found. Its selector triple exists, but none of the three triples enables light fire or pursuit. The normal projectile pass precedes the enemy pass. Under the controlled light-selector probe, record $1318 retires and is reused on frame 19208. The owner light count stays at two while its delay changes from one to ten. The new child is in mode zero and reaches mode two on 19209. This distinguishes a genuine release plus allocation from no change. Counts reconstructed from successful allocations minus cleanups match both owner counters at every one of 1093 consecutive post-placement snapshots in each of the ordinary and forced-light captures. This checks the supplied fixtures and the static code, not a new live execution.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Enemy direct page $0D18 + $40 * i, i = 0..14 | +$01 | 1 | Even lifecycle displacement zero, two or four. The active initializer writes two. Both cull and lethal reception request four. | `03:8CF7`, `00:DA24`, `03:8D85` |
| Enemy direct page $0D18 + $40 * i, i = 0..14 | +$02 | 1 | Retirement displacement. Zero starts the long sequence, two runs it and four requests immediate drop and cleanup. | `03:8D7B`, `03:8D81`, `03:8FFB`, `03:9012` |
| Enemy direct page $0D18 + $40 * i, i = 0..14 | +$05 | 2 | Integer X. Only these two bytes are copied and adjusted for a launch, so the child keeps its own fractional byte. | `03:8E9F`, `03:8F45`, `03:8F59`, `03:8FA3` |
| Enemy direct page $0D18 + $40 * i, i = 0..14 | +$08 | 2 | Integer Y, read separately for the two heavy muzzles, opening cannon and light shot. | `03:8EAE`, `03:8F2A`, `03:8F35`, `03:8FAC` |
| Enemy direct page $0D18 + $40 * i, i = 0..14 | +$0A | 1 | Enemy type $0C is doubled for the table at $80:FB8E. The resource initializer uses twice the ID minus two. | `80:D221`, `00:DA2A` |
| Enemy direct page $0D18 + $40 * i, i = 0..14 | +$0B | 1 | Subtype selecting a packed three-byte control row. Zero also bypasses the marker release after the drop request. | `03:8D06`, `03:8D0A`, `03:903B` |
| Enemy direct page $0D18 + $40 * i, i = 0..14 | +$0C | 2 | Optional bank-$7E marker offset, checked on the nonzero-subtype finalizer. | `00:DB4F`, `00:DB58` |
| Enemy direct page $0D18 + $40 * i, i = 0..14 | +$0F | 1 | Pose flags sampled before animation advances. Bit $40 requests a stationary heavy launch. Mask $01 selects the lower muzzle. | `03:8EFE`, `03:8F22`, `03:8E89` |
| Enemy direct page $0D18 + $40 * i, i = 0..14 | +$11 | 1 | Resource flags. The body ORs its saved baseline back before firing. Pursuit can then update bit $40 after a shot copies this byte. | `03:8D2E`, `03:8D4C`, `03:8FD3`, `03:8FED`, `03:9084` |
| Enemy direct page $0D18 + $40 * i, i = 0..14 | +$1A | 2 | Signed horizontal velocity in 1/256 pixel units per update. Optional pursuit sets -256 or +256 after the firing controls. | `03:8FDA`, `03:8FEF`, `03:8FF3` |
| Enemy direct page $0D18 + $40 * i, i = 0..14 | +$1E | 1 | Direction in the stationary control, zero for left and nonzero for right. It is gravity in the opening controller. | `00:DA4C`, `03:8E29`, `03:8F3E`, `03:8FCD`, `03:8FE7` |
| Enemy direct page $0D18 + $40 * i, i = 0..14 | +$1F | 1 | Opening piece index and later ground wait, reused for the destruction countdown. | `03:8DCF`, `03:8E0F`, `03:8E5D`, `03:9008`, `03:901A` |
| Enemy direct page $0D18 + $40 * i, i = 0..14 | +$20 | 2 | Bank-$06 descriptor displacement. Body setup selects $C2A6 and the opening state replaces it with $C2B0. | `03:8D3D`, `03:8DB6`, `03:8DBA`, `03:8E21` |
| Enemy direct page $0D18 + $40 * i, i = 0..14 | +$27 | 1 | HP assigned by the selected controller on a later visit. Opening sets ten, stationary entry sets forty. Alternate primary controls write forty every visit. | `03:8DBE`, `03:8ED8`, `03:8F73`, `03:8F78` |
| Enemy direct page $0D18 + $40 * i, i = 0..14 | +$33 | 1 | Baseline resource flags saved at entry. | `03:8D30`, `03:8D4A` |
| Enemy direct page $0D18 + $40 * i, i = 0..14 | +$34 | 1 | Primary selector. Values zero, two, four and six index four adjacent words. Zero also adds a lower-step gate to light fire. | `03:8D10`, `03:8D4E`, `03:8F82` |
| Enemy direct page $0D18 + $40 * i, i = 0..14 | +$35 | 1 | Middle selector. Only four enables light fire. The controlled probe uses decimal offset 53. | `03:8D15`, `03:8D53` |
| Enemy direct page $0D18 + $40 * i, i = 0..14 | +$36 | 1 | Movement selector. Zero returns immediately. Two samples every 64 logic ticks and integrates on every call. | `03:8D1A`, `03:8D58` |
| Enemy direct page $0D18 + $40 * i, i = 0..14 | +$37 | 1 | Live light count capped at three for new launches. Distinct from the child pointer at the same offset in another record. | `03:8D1C`, `03:8F7C`, `03:8F98`, `04:CD02` |
| Enemy direct page $0D18 + $40 * i, i = 0..14 | +$38 | 1 | Light countdown. One initially and ten on successful allocation. Frozen at the live cap. Reused for unsigned fade accumulation during destruction. | `03:8D22`, `03:8F8C`, `03:8F9C`, `03:900E`, `03:9023` |
| Enemy direct page $0D18 + $40 * i, i = 0..14 | +$3B | 1 | Live heavy count. The stationary path requires fewer than six. Opening suppresses shooting at exactly one. The corresponding child release decrements this byte. | `03:8D1E`, `03:8E78`, `03:8EED`, `03:8F20`, `02:D748` |
| Enemy direct page $0D18 + $40 * i, i = 0..14 | +$3C | 1 | Initially one, then twenty for the stationary entry, forty-five for opening fire or sixteen for the initial fade step. | `03:8D24`, `03:8EE0`, `03:8E6E`, `03:8E98`, `03:900C` |
| Enemy direct page $0D18 + $40 * i, i = 0..14 | +$3D | 1 | Even byte index in the primary subtable. The opening uses six entries and the stationary heavy control uses three. | `03:8D45`, `03:8D9F`, `03:8EC9`, `03:8F86` |
| Projectile direct page $1318 + $40 * i, i = 0..7 | +$00 | 2 | Zero word is free. Publication writes activity one and mode zero. Cleanup clears the word before another allocation can succeed. | `00:DB21`, `03:907D`, `03:908E`, `00:DB69` |
| Projectile direct page $1318 + $40 * i, i = 0..7 | +$0A | 1 | Projectile ID one for heavy or two for light. Its table is separate from the enemy table. | `03:9081`, `80:D1BA` |
| Projectile direct page $1318 + $40 * i, i = 0..7 | +$1A | 2 | Signed horizontal speed. A heavy shot receives $FD80 or $0280 from the body. Light steering overwrites the retained word during its own active call. | `03:8EAB`, `03:8F51`, `03:8F65`, `04:CCAE` |
| Projectile direct page $1318 + $40 * i, i = 0..7 | +$37 | 2 | Little-endian address of the enemy slot. Stored from D. Children use this pointer as X at release regardless of the current parent mode. | `03:9094`, `02:D746`, `04:CD00` |
| Projectile direct page $1318 + $40 * i, i = 0..7 | +$39 | 2 | Light heading word initialized to $1000 and stepped by $0040. In a heavy record the low byte is a separate flight countdown set only after trail allocation. | `04:CC4E`, `04:CC50`, `04:CC9E`, `02:D6DF`, `02:D6F4` |
| Projectile direct page $1318 + $40 * i, i = 0..7 | +$3D | 1 | Light lifetime 128, then impact wait twenty. Expiry of the latter decrements the parent and frees the record on that same pass. | `04:CC74`, `04:CCCA`, `04:CCEC`, `04:CCF7` |
| ROM bank $06 | $C29D | 9 | Three triples in order by subtype. The bytes for primary, light and movement are (0,0,0), (2,0,0) and (2,2,0). No built-in row selects light four or movement two. | `03:8D0D`, `03:8D12`, `03:8D17` |
| ROM bank $06 | $F2A4 | 128 | Light steering rows contain two signed 16-bit components each. The masked five-bit heading is multiplied by four for 32 possible rows. | `04:CCA3`, `04:CCAA`, `04:CCB0` |
| Absolute scratch | $0000 | 2 | The allocator stores the child pointer here after writing the parent link. Each successful muzzle routine reads the pointer before another allocation. | `03:9097`, `03:8E9C`, `03:8F1D`, `03:8FA0` |
| Low WRAM | $09CC | 1 | Logic tick. Pursuit resamples when its low six bits are clear. | `03:8FC4`, `03:8FC7` |
| Low WRAM | $1F53 | 1 | An external nonzero signal leaves opening step two. No player position comparison occurs in that step. | `03:8DC5` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:CED5` | `5A D1` | `80` | `80:D15A` | `80:CED4` | Ordinary projectile loop. |
| `80:CEEF` | `C1 D1` | `80` | `80:D1C1` | `80:CEEE` | Ordinary enemy loop. |
| `80:FBA6` | `9E FC` | `80` | `80:FC9E` | `80:D225` | Enemy word at $FB8E + 2 * $0C. |
| `80:FA37` | `9D FA` | `80` | `80:FA9D` | `80:D1BE` | Adjacent index zero aliases the heavy handler. This is not the body request code. |
| `80:FA39` | `9D FA` | `80` | `80:FA9D` | `80:D1BE` | Projectile ID one at $FA37 + 2. |
| `80:FA3B` | `A2 FA` | `80` | `80:FAA2` | `80:D1BE` | Projectile ID two at $FA37 + 4. |
| `80:FC9F` | `F7 8C 03` | encoded | `03:8CF7` | `80:FC9E` | Long call to Cannon Driver. |
| `80:FA9E` | `38 D6 02` | encoded | `02:D638` | `80:FA9D` | Long call to the heavy projectile. |
| `80:FAA3` | `36 CC 04` | encoded | `04:CC36` | `80:FAA2` | Long call to the light projectile. |
| `03:8CFC` | `02 8D` | `03` | `03:8D02` | `03:8CF9` | Initialize body. Byte offset $00. |
| `03:8CFE` | `4A 8D` | `03` | `03:8D4A` | `03:8CF9` | Run controls. Byte offset $02. |
| `03:8D00` | `FB 8F` | `03` | `03:8FFB` | `03:8CF9` | Retire body. Byte offset $04. |
| `03:8D03` | `22 DA 00` | encoded | `00:DA22` | `03:8D02` | Long call to the generic enemy initializer. |
| `03:8D88` | `9C 8D` | `03` | `03:8D9C` | `03:8D50` | Intro. Byte offset $00. |
| `03:8D8A` | `C6 8E` | `03` | `03:8EC6` | `03:8D50` | Stationary heavy. Byte offset $02. |
| `03:8D8C` | `71 8F` | `03` | `03:8F71` | `03:8D50` | Reset HP. Byte offset $04. |
| `03:8D8E` | `76 8F` | `03` | `03:8F76` | `03:8D50` | Alternate reset HP. Byte offset $06. |
| `03:8D90` | `7B 8F` | `03` | `03:8F7B` | `03:8D55` | Idle. Byte offset $00. |
| `03:8D92` | `BE 8F` | `03` | `03:8FBE` | `03:8D55` | Alternate idle. Byte offset $02. |
| `03:8D94` | `7C 8F` | `03` | `03:8F7C` | `03:8D55` | Light control. Byte offset $04. |
| `03:8D96` | `BF 8F` | `03` | `03:8FBF` | `03:8D55` | Idle. Byte offset $06. |
| `03:8D98` | `C0 8F` | `03` | `03:8FC0` | `03:8D5A` | No movement. Byte offset $00. |
| `03:8D9A` | `C1 8F` | `03` | `03:8FC1` | `03:8D5A` | Pursuit. Byte offset $02. |
| `03:8DA6` | `B2 8D` | `03` | `03:8DB2` | `03:8DA1` | Initialize opening. Byte offset $00. |
| `03:8DA8` | `C5 8D` | `03` | `03:8DC5` | `03:8DA1` | Wait for signal. Byte offset $02. |
| `03:8DAA` | `D6 8D` | `03` | `03:8DD6` | `03:8DA1` | Fragment attempts. Byte offset $04. |
| `03:8DAC` | `36 8E` | `03` | `03:8E36` | `03:8DA1` | Airborne. Byte offset $06. |
| `03:8DAE` | `64 8E` | `03` | `03:8E64` | `03:8DA1` | Ground wait. Byte offset $08. |
| `03:8DB0` | `75 8E` | `03` | `03:8E75` | `03:8DA1` | Opening fire. Byte offset $0A. |
| `03:8ED0` | `D6 8E` | `03` | `03:8ED6` | `03:8ECB` | Initialize. Byte offset $00. |
| `03:8ED2` | `ED 8E` | `03` | `03:8EED` | `03:8ECB` | Arm heavy. Byte offset $02. |
| `03:8ED4` | `FE 8E` | `03` | `03:8EFE` | `03:8ECB` | Wait for launch flag. Byte offset $04. |
| `03:9000` | `06 90` | `03` | `03:9006` | `03:8FFD` | Start destruction. Byte offset $00. |
| `03:9002` | `15 90` | `03` | `03:9015` | `03:8FFD` | Run destruction. Byte offset $02. |
| `03:9004` | `35 90` | `03` | `03:9035` | `03:8FFD` | Drop and release. Byte offset $04. |
| `03:8E85` | `68 90` | `03` | `03:9068` | `03:8E84` | Call the shared allocation and parent-link helper. |
| `03:8F0C` | `68 90` | `03` | `03:9068` | `03:8F0B` | Call the shared allocation and parent-link helper. |
| `03:8F93` | `68 90` | `03` | `03:9068` | `03:8F92` | Call the shared allocation and parent-link helper. |
| `03:906F` | `1C DB 00` | encoded | `00:DB1C` | `03:906E` | First-free projectile search. |
| `03:9040` | `5C DB 00` | encoded | `00:DB5C` | `03:903F` | Subtype zero skips camera rearm. |
| `03:9044` | `4B DB 00` | encoded | `00:DB4B` | `03:9043` | Nonzero subtype tests the linked camera marker. |
| `02:D63D` | `43 D6` | `02` | `02:D643` | `02:D63A` | Initialize heavy. Byte offset $00. |
| `02:D63F` | `71 D6` | `02` | `02:D671` | `02:D63A` | Run heavy. Byte offset $02. |
| `02:D641` | `44 D7` | `02` | `02:D744` | `02:D63A` | Release heavy. Byte offset $04. |
| `02:D6A4` | `AA D6` | `02` | `02:D6AA` | `02:D677` | Wait for trail. Byte offset $00. |
| `02:D6A6` | `E8 D6` | `02` | `02:D6E8` | `02:D677` | Fly. Byte offset $02. |
| `02:D6A8` | `00 D7` | `02` | `02:D700` | `02:D677` | Impact. Byte offset $04. |
| `04:CC3B` | `41 CC` | `04` | `04:CC41` | `04:CC38` | Initialize light. Byte offset $00. |
| `04:CC3D` | `7D CC` | `04` | `04:CC7D` | `04:CC38` | Run light. Byte offset $02. |
| `04:CC3F` | `DF CC` | `04` | `04:CCDF` | `04:CC38` | Retire light. Byte offset $04. |
| `04:CCE4` | `EA CC` | `04` | `04:CCEA` | `04:CCE1` | Start impact. Byte offset $00. |
| `04:CCE6` | `F7 CC` | `04` | `04:CCF7` | `04:CCE1` | Wait for expiry. Byte offset $02. |
| `04:CCE8` | `FC CC` | `04` | `04:CCFC` | `04:CCE1` | Release. Byte offset $04. |
| `02:D74C` | `67 DB 00` | encoded | `00:DB67` | `02:D74B` | Heavy cleanup tail transfer. |
| `04:CD06` | `67 DB 00` | encoded | `00:DB67` | `04:CD05` | Light cleanup tail transfer. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:CECA

Projectile pass selection.

```asm
; Source    M   X   Instruction       Interpretation
80:CECA   8   8   LDA $1F26
80:CECD   8   8   BEQ $80:CED4      ; Zero $1F26 permits ordinary projectile dispatch.
80:CECF   8   8   JSR $D17C         ; Nonzero selects the restricted path.
80:CED2   8   8   BRA $80:CED7      ; Rejoin before the next actor class.
```

### 80:CED4

Ordinary projectile dispatch precedes the body.

```asm
; Source    M   X   Instruction       Interpretation
80:CED4   8   8   JSR $D15A         ; Call the normal projectile loop.
80:CED7   8   8   LDX $1F28
80:CEDA   8   8   BEQ $80:CEE1      ; The intervening actor class has its own gate.
80:CEDC   8   8   JSR $CFC3         ; Call its restricted service.
80:CEDF   8   8   BRA $80:CEE4      ; Continue at the enemy gate.
```

### 80:CEE1

Enemy pass selection.

```asm
; Source    M   X   Instruction       Interpretation
80:CEE1   8   8   JSR $CFA1         ; Service the intervening class before testing $1F27.
80:CEE4   8   8   LDA $1F27
80:CEE7   8   8   BEQ $80:CEEE      ; Zero admits the normal enemy pass.
80:CEE9   8   8   JSR $D1E3         ; Nonzero selects restricted processing.
80:CEEC   8   8   BRA $80:CEF1      ; Skip the ordinary pass.
```

### 80:CEEE

Ordinary enemy pass.

```asm
; Source    M   X   Instruction       Interpretation
80:CEEE   8   8   JSR $D1C1         ; A projectile freed earlier in this update may already be available to the body.
```

### 80:D15A

Projectile pool in ascending address order.

```asm
; Source    M   X   Instruction       Interpretation
80:D15A   8   8   REP #$20
80:D15C  16   8   LDA #$1318        ; First slot at $1318.
80:D15F  16   8   TCD               ; Direct page becomes the current record.
80:D160  16   8   SEP #$30          ; Normalize A and indexes to bytes on each visit.
80:D162   8   8   LDA $00
80:D164   8   8   BEQ $80:D169      ; Skip inactive entries.
80:D166   8   8   JSR $D1AA         ; Call the local selector routine.
80:D169   8   8   LDA $1F26
80:D16C   8   8   BNE $80:D197      ; A changed pass gate diverts the loop.
80:D16E   8   8   REP #$21          ; Select word A and clear carry.
80:D170  16   8   TDC
80:D171  16   8   ADC #$0040        ; Advance by 64 bytes.
80:D174  16   8   CMP #$1518        ; Exclusive upper bound $1518.
80:D177  16   8   BCC $80:D15F      ; Repeat below the bound.
80:D179  16   8   SEP #$30          ; Return in byte widths.
80:D17B   8   8   RTS
```

### 80:D1C1

Enemy pool in ascending address order.

```asm
; Source    M   X   Instruction       Interpretation
80:D1C1   8   8   REP #$20
80:D1C3  16   8   LDA #$0D18        ; First slot at $0D18.
80:D1C6  16   8   TCD               ; Direct page becomes the current record.
80:D1C7  16   8   SEP #$30          ; Normalize A and indexes to bytes on each visit.
80:D1C9   8   8   LDA $00
80:D1CB   8   8   BEQ $80:D1D0      ; Skip inactive entries.
80:D1CD   8   8   JSR $D211         ; Call the local selector routine.
80:D1D0   8   8   LDA $1F27
80:D1D3   8   8   BNE $80:D1FE      ; A changed pass gate diverts the loop.
80:D1D5   8   8   REP #$21          ; Select word A and clear carry.
80:D1D7  16   8   TDC
80:D1D8  16   8   ADC #$0040        ; Advance by 64 bytes.
80:D1DB  16   8   CMP #$10D8        ; Exclusive upper bound $10D8.
80:D1DE  16   8   BCC $80:D1C6      ; Repeat below the bound.
80:D1E0  16   8   SEP #$30          ; Return in byte widths.
80:D1E2   8   8   RTS
```

### 80:D1AA

Projectile dispatch with a byte selector.

```asm
; Source    M   X   Instruction       Interpretation
80:D1AA   8   8   REP #$20          ; Use word A to snapshot integer coordinates.
80:D1AC  16   8   LDA $05
80:D1AE  16   8   STA $22           ; Save X at +$22.
80:D1B0  16   8   LDA $08
80:D1B2  16   8   STA $24           ; Save Y at +$24.
80:D1B4  16   8   SEP #$20          ; Return to byte A.
80:D1B6   8   8   LDA #$80
80:D1B8   8   8   TRB $0E           ; Clear bit $80 of +$0E.
80:D1BA   8   8   LDA $0A           ; Read ID at +$0A.
80:D1BC   8   8   ASL A             ; Double ID for a word table.
80:D1BD   8   8   TAX
80:D1BE   8   8   JMP ($FA37,X)     ; Indexed JMP within bank $80. The veneer RTS returns to the slot loop.
```

### 80:D211

Enemy dispatch with a byte selector.

```asm
; Source    M   X   Instruction       Interpretation
80:D211   8   8   REP #$20          ; Use word A to snapshot integer coordinates.
80:D213  16   8   LDA $05
80:D215  16   8   STA $22           ; Save X at +$22.
80:D217  16   8   LDA $08
80:D219  16   8   STA $24           ; Save Y at +$24.
80:D21B  16   8   SEP #$20          ; Return to byte A.
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E           ; Clear bit $80 of +$0E.
80:D221   8   8   LDA $0A           ; Read ID at +$0A.
80:D223   8   8   ASL A             ; Double ID for a word table.
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; Indexed JMP within bank $80. The veneer RTS returns to the slot loop.
```

### 80:FC9E

Enemy $0C veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:FC9E   8   8   JSL $038CF7       ; Call the bank-$03 body with D equal to this enemy slot.
80:FCA2   8   8   RTS
```

### 80:FA9D

Heavy child veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:FA9D   8   8   JSL $02D638       ; The table aliases IDs zero and one here. Cannon Driver requests one.
80:FAA1   8   8   RTS
```

### 80:FAA2

Light child veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:FAA2   8   8   JSL $04CC36       ; The body requests ID two through the optional light control.
80:FAA6   8   8   RTS
```

### 03:8CF7

Body lifecycle directory.

```asm
; Source    M   X   Instruction       Interpretation
03:8CF7   8   8   LDX $01           ; Use +$01 directly as a byte offset.
03:8CF9   8   8   JMP ($8CFC,X)     ; Three program-bank words select entry, active processing or retirement.
```

### 03:8D02

Initialize three selectors and two independent live counters.

```asm
; Source    M   X   Instruction       Interpretation
03:8D02   8   8   JSL $00DA22       ; Activate the enemy and clear the direction byte through the word at +$1E. The helper leaves HP untouched.
03:8D06   8   8   LDA $0B           ; Read the subtype, separate from enemy ID.
03:8D08   8   8   ASL A
03:8D09   8   8   CLC
03:8D0A   8   8   ADC $0B           ; Form three times subtype in byte A.
03:8D0C   8   8   TAX
03:8D0D   8   8   LDA $C29D,X       ; Read the first byte of the bank-$06 triple.
03:8D10   8   8   STA $34           ; Store primary selector.
03:8D12   8   8   LDA $C29E,X
03:8D15   8   8   STA $35           ; Store middle selector.
03:8D17   8   8   LDA $C29F,X
03:8D1A   8   8   STA $36           ; Store movement selector.
03:8D1C   8   8   STZ $37           ; Clear live light count.
03:8D1E   8   8   STZ $3B           ; Clear live heavy count.
03:8D20   8   8   LDA #$01
03:8D22   8   8   STA $38           ; Start light timer at one.
03:8D24   8   8   STA $3C           ; Start heavy timer at one.
03:8D26   8   8   LDA #$02
03:8D28   8   8   STA $26           ; Contact damage starts at two.
03:8D2A   8   8   LDA #$04
03:8D2C   8   8   STA $12           ; Initialize +$12 to four.
03:8D2E   8   8   LDA $11
03:8D30   8   8   STA $33           ; Cache the baseline flags for later OR operations.
03:8D32   8   8   LDA #$00
03:8D34   8   8   JSL $08C690       ; Select the initial pose.
03:8D38   8   8   REP #$20
03:8D3A  16   8   LDA #$C2A6
03:8D3D  16   8   STA $20           ; Write descriptor $C2A6 as a word.
03:8D3F  16   8   SEP #$20
03:8D41   8   8   STZ $39           ; Clear +$39 and +$3A individually.
03:8D43   8   8   STZ $3A
03:8D45   8   8   STZ $3D           ; Clear primary step and the next byte.
03:8D47   8   8   STZ $3E
03:8D49   8   8   RTL               ; Return before running the selected controls.
```

### 00:DA22

Common initialization as called for enemy $0C.

```asm
; Source    M   X   Instruction       Interpretation
00:DA22   8   8   LDA #$02
00:DA24   8   8   STA $01           ; Set lifecycle byte two.
00:DA26   8   8   LDA #$03
00:DA28   8   8   STA $28           ; Set damage class three.
00:DA2A   8   8   LDA $0A
00:DA2C   8   8   DEC A
00:DA2D   8   8   ASL A             ; Double ID minus one. The index here is $16.
00:DA2E   8   8   TAX
00:DA2F   8   8   LDA $A34D,X
00:DA32   8   8   STA $16           ; Store the first lookup byte.
00:DA34   8   8   LDA $A34E,X
00:DA37   8   8   TAX               ; Use the second byte as a resource index.
00:DA38   8   8   LDA $7F8200,X
00:DA3C   8   8   STA $18           ; Copy the first runtime resource byte.
00:DA3E   8   8   LDA $7F8300,X
00:DA42   8   8   STA $11           ; Copy flags at the same index.
00:DA44   8   8   STZ $30           ; Clear the receiver gate.
00:DA46   8   8   REP #$20
00:DA48  16   8   STZ $1A           ; Clear both velocity words and the word at +$1E.
00:DA4A  16   8   STZ $1C
00:DA4C  16   8   STZ $1E
00:DA4E  16   8   SEP #$20          ; Return to byte A without initializing HP.
00:DA50   8   8   RTL
```

### 03:8D4A

Run primary, light and movement controls in order before receivers.

```asm
; Source    M   X   Instruction       Interpretation
03:8D4A   8   8   LDA $33
03:8D4C   8   8   TSB $11           ; OR saved flags into the current byte, preserving any already set bits.
03:8D4E   8   8   LDX $34
03:8D50   8   8   JSR ($8D88,X)     ; Dispatch +$34 first, so a heavy launch sees the previous movement direction.
03:8D53   8   8   LDX $35
03:8D55   8   8   JSR ($8D90,X)     ; Use +$35 for the light control.
03:8D58   8   8   LDX $36
03:8D5A   8   8   JSR ($8D98,X)     ; Only now process +$36 and any retarget.
03:8D5D   8   8   JSL $08C673       ; Advance the pose after the controls consume its flags.
03:8D61   8   8   JSL $08D79A       ; Check weapon reception.
03:8D65   8   8   BEQ $03:8D6D      ; Zero continues to player contact.
03:8D67   8   8   BMI $03:8D7B      ; A negative result selects the destruction entry before the camera test.
03:8D69   8   8   LDA #$0E
03:8D6B   8   8   TRB $11           ; Positive response clears mask $0E.
03:8D6D   8   8   JSL $08D752       ; Evaluate player contact.
03:8D71   8   8   JSL $00D813       ; Test the camera-relative bounds.
03:8D75   8   8   BCS $03:8D7F      ; Carry requests immediate retirement on the next dispatch.
03:8D77   8   8   JML $00D834       ; Otherwise tail-call the large draw service.
```

### 03:8D7B

Damage death selects the long sequence.

```asm
; Source    M   X   Instruction       Interpretation
03:8D7B   8   8   STZ $02           ; Clear +$02 for the initialization of the death countdown.
03:8D7D   8   8   BRA $03:8D83      ; Join the common lifecycle switch.
```

### 03:8D7F

A camera exit skips the destruction wait.

```asm
; Source    M   X   Instruction       Interpretation
03:8D7F   8   8   LDA #$04
03:8D81   8   8   STA $02           ; Set retirement substate four on cull.
03:8D83   8   8   LDA #$04
03:8D85   8   8   STA $01           ; Both paths set lifecycle four for the next visit.
03:8D87   8   8   RTL
```

### 03:8D9C

Opening primary substate dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
03:8D9C   8   8   PHP               ; Preserve the incoming status.
03:8D9D   8   8   SEP #$30          ; Use byte widths to read +$3D.
03:8D9F   8   8   LDX $3D
03:8DA1   8   8   JSR ($8DA6,X)     ; Indexed local call with the raw even step.
03:8DA4   8   8   PLP               ; Restore status after the selected step.
```

### 03:8DA5

Opening control return.

```asm
; Source    M   X   Instruction       Interpretation
03:8DA5   8   8   RTS               ; Return to the middle selector.
```

### 03:8EC6

Stationary primary substate dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
03:8EC6   8   8   PHP               ; Preserve the incoming status.
03:8EC7   8   8   SEP #$30          ; Use byte widths to read +$3D.
03:8EC9   8   8   LDX $3D
03:8ECB   8   8   JSR ($8ED0,X)     ; Indexed local call with the raw even step.
03:8ECE   8   8   PLP               ; Restore status after the selected step.
```

### 03:8ECF

Stationary control return.

```asm
; Source    M   X   Instruction       Interpretation
03:8ECF   8   8   RTS               ; Return to the middle selector.
```

### 03:8DB2

Opening setup.

```asm
; Source    M   X   Instruction       Interpretation
03:8DB2   8   8   SEP #$20
03:8DB4   8   8   LDA #$B0
03:8DB6   8   8   STA $20           ; Replace the body descriptor with $C2B0 in two byte stores.
03:8DB8   8   8   LDA #$C2
03:8DBA   8   8   STA $21
03:8DBC   8   8   LDA #$0A
03:8DBE   8   8   STA $27           ; Set HP to ten.
03:8DC0   8   8   LDA #$02
03:8DC2   8   8   STA $3D           ; Wait at step two.
03:8DC4   8   8   RTS
```

### 03:8DC5

Wait for the external scene signal.

```asm
; Source    M   X   Instruction       Interpretation
03:8DC5   8   8   LDA $1F53
03:8DC8   8   8   BNE $03:8DCB      ; Nonzero $1F53 admits the transition. Zero returns without a position comparison.
03:8DCA   8   8   RTS
```

### 03:8DCB

Latch the start of the opening.

```asm
; Source    M   X   Instruction       Interpretation
03:8DCB   8   8   LDA #$0E
03:8DCD   8   8   TRB $11           ; Clear mask $0E.
03:8DCF   8   8   STZ $1F           ; Start the piece counter at zero.
03:8DD1   8   8   LDA #$04
03:8DD3   8   8   STA $3D           ; Select step four.
03:8DD5   8   8   RTS
```

### 03:8DD6

Request up to eight small pieces.

```asm
; Source    M   X   Instruction       Interpretation
03:8DD6   8   8   SEP #$20
03:8DD8   8   8   REP #$10          ; Widen indexes for the record pointer.
03:8DDA   8  16   JSL $00DA97       ; Request a small slot. The search returns byte A with a wide index.
03:8DDE   8  16   BNE $03:8E0A      ; On failure still advance the piece counter.
03:8DE0   8  16   LDA #$01
03:8DE2   8  16   STA $0000,X       ; Activate the small record.
03:8DE5   8  16   LDA #$2B
03:8DE7   8  16   STA $000A,X       ; Write small ID $2B.
03:8DEA   8  16   LDA $1F
03:8DEC   8  16   CLC
03:8DED   8  16   ADC #$0B
03:8DEF   8  16   ORA #$80          ; Encode piece counter plus $0B with bit 7 set.
03:8DF1   8  16   STA $000B,X       ; Write $8B through $92 on successful attempts.
03:8DF4   8  16   LDA $11
03:8DF6   8  16   AND #$F1
03:8DF8   8  16   STA $0011,X       ; Copy flags after clearing $0E.
03:8DFB   8  16   REP #$20
03:8DFD  16  16   LDA $05
03:8DFF  16  16   STA $0005,X       ; Copy integer X without the fractional byte.
03:8E02  16  16   LDA $08
03:8E04  16  16   STA $0008,X       ; Copy integer Y.
03:8E07  16  16   STZ $000C,X       ; Clear the piece marker link as a word.
```

### 03:8E0A

Consume every attempt and initialize launch.

```asm
; Source    M   X   Instruction       Interpretation
03:8E0A  16  16   SEP #$20          ; Normalize A after either successful word stores or failed byte result.
03:8E0C   8  16   LDA $1F
03:8E0E   8  16   INC A
03:8E0F   8  16   STA $1F           ; Count the attempt even if no record was allocated.
03:8E11   8  16   CMP #$08
03:8E13   8  16   BCC $03:8DDA      ; Repeat in this call until eight attempts.
03:8E15   8  16   REP #$20
03:8E17  16  16   LDA #$0200
03:8E1A  16  16   STA $1A           ; Set both signed velocity words to $0200.
03:8E1C  16  16   STA $1C
03:8E1E  16  16   LDA #$C2B0
03:8E21  16  16   STA $20           ; Keep descriptor $C2B0.
03:8E23  16  16   SEP #$30
03:8E25   8   8   STZ $1F           ; Clear the counter.
03:8E27   8   8   LDA #$40
03:8E29   8   8   STA $1E           ; Set gravity to $40.
03:8E2B   8   8   LDA #$01
03:8E2D   8   8   JSL $08C690       ; Select the airborne pose.
03:8E31   8   8   LDA #$06
03:8E33   8   8   STA $3D           ; Advance to step six.
03:8E35   8   8   RTS
```

### 03:8E36

Opening air movement.

```asm
; Source    M   X   Instruction       Interpretation
03:8E36   8   8   JSR $909E         ; Prepare ambient requests.
03:8E39   8   8   JSR $9047         ; Invoke the burst helper before movement.
03:8E3C   8   8   JSL $00D98D       ; Apply vertical decrement and integrate.
03:8E40   8   8   JSL $08CD5E       ; Run terrain correction.
03:8E44   8   8   LDA $2B
03:8E46   8   8   BIT #$04
03:8E48   8   8   BNE $03:8E4B      ; Landing requires bit $04 at +$2B.
03:8E4A   8   8   RTS
```

### 03:8E4B

Opening touchdown.

```asm
; Source    M   X   Instruction       Interpretation
03:8E4B   8   8   REP #$20
03:8E4D  16   8   STZ $1A           ; Zero both velocities and the gravity word.
03:8E4F  16   8   STZ $1C
03:8E51  16   8   STZ $1E
03:8E53  16   8   SEP #$20
03:8E55   8   8   LDA #$1E
03:8E57   8   8   JSL $08DFA9       ; Request shake with A=$1E.
03:8E5B   8   8   LDA #$78
03:8E5D   8   8   STA $1F           ; Start the 120-visit delay.
03:8E5F   8   8   LDA #$08
03:8E61   8   8   STA $3D           ; Advance to step eight.
03:8E63   8   8   RTS
```

### 03:8E64

Opening delay.

```asm
; Source    M   X   Instruction       Interpretation
03:8E64   8   8   JSR $909E         ; Continue ambient work.
03:8E67   8   8   DEC $1F           ; Predecrement the delay.
03:8E69   8   8   BEQ $03:8E6C      ; Only zero arms the next step.
03:8E6B   8   8   RTS
```

### 03:8E6C

Arm the opening shot.

```asm
; Source    M   X   Instruction       Interpretation
03:8E6C   8   8   LDA #$2D
03:8E6E   8   8   STA $3C           ; Set the shot timer to 45.
03:8E70   8   8   LDA #$0A
03:8E72   8   8   STA $3D           ; Enter step ten on the next call.
03:8E74   8   8   RTS
```

### 03:8E75

Opening heavy-shot rule.

```asm
; Source    M   X   Instruction       Interpretation
03:8E75   8   8   JSR $909E         ; Continue ambient requests.
03:8E78   8   8   LDA $3B
03:8E7A   8   8   CMP #$01
03:8E7C   8   8   BEQ $03:8E89      ; An exact count of one freezes the timer. This comparison is equality, not a greater-than test.
03:8E7E   8   8   DEC $3C           ; A failed attempt leaves zero to wrap on the next eligible decrement.
03:8E80   8   8   BNE $03:8E89      ; Only zero attempts allocation.
03:8E82   8   8   LDA #$01
03:8E84   8   8   JSR $9068         ; Request projectile one.
03:8E87   8   8   BEQ $03:8E94      ; Z set means success.
03:8E89   8   8   LDA $0F
03:8E8B   8   8   BPL $03:8E93      ; A clear terminal flag skips the pose reset.
03:8E8D   8   8   LDA #$01
03:8E8F   8   8   JSL $08C690       ; Reset to the waiting pose.
03:8E93   8   8   RTS
```

### 03:8E94

Opening launch differs from stationary launch.

```asm
; Source    M   X   Instruction       Interpretation
03:8E94   8   8   INC $3B           ; Increment the live heavy count.
03:8E96   8   8   LDA #$2D
03:8E98   8   8   STA $3C           ; Restore the 45-visit timer.
03:8E9A   8   8   REP #$30
03:8E9C  16  16   LDX $0000         ; Read the newly allocated pointer.
03:8E9F  16  16   LDA $05
03:8EA1  16  16   SEC
03:8EA2  16  16   SBC #$0020
03:8EA5  16  16   STA $0005,X       ; Set integer X to owner X minus 32.
03:8EA8  16  16   LDA #$FD80
03:8EAB  16  16   STA $001A,X       ; Write -640 subpixels per update.
03:8EAE  16  16   LDA $08
03:8EB0  16  16   SEC
03:8EB1  16  16   SBC #$000F
03:8EB4  16  16   STA $0008,X       ; Set integer Y to owner Y minus 15.
03:8EB7  16  16   SEP #$30
03:8EB9   8   8   LDA #$02
03:8EBB   8   8   JSL $08C690       ; Select the firing pose.
03:8EBF   8   8   LDA #$24
03:8EC1   8   8   JSL $00851E       ; Post the successful-launch request.
03:8EC5   8   8   RTS
```

### 03:8ED6

Stationary entry.

```asm
; Source    M   X   Instruction       Interpretation
03:8ED6   8   8   LDA #$28
03:8ED8   8   8   STA $27           ; Initialize HP to 40.
03:8EDA   8   8   STZ $2C           ; Clear +$2C.
03:8EDC   8   8   STZ $3B           ; Clear the heavy count.
03:8EDE   8   8   LDA #$14
03:8EE0   8   8   STA $3C           ; Store 20 in +$3C. The following stationary steps do not count it down.
03:8EE2   8   8   LDA #$00
03:8EE4   8   8   JSL $08C690       ; Use initial pose zero.
03:8EE8   8   8   LDA #$02
03:8EEA   8   8   STA $3D           ; Select step two.
03:8EEC   8   8   RTS
```

### 03:8EED

Arm the heavy pose below the live cap.

```asm
; Source    M   X   Instruction       Interpretation
03:8EED   8   8   LDA $3B
03:8EEF   8   8   CMP #$06
03:8EF1   8   8   BCS $03:8EFD      ; Unsigned count of six or more waits here.
03:8EF3   8   8   LDA #$0E
03:8EF5   8   8   JSL $08C690       ; Select pose $0E.
03:8EF9   8   8   LDA #$04
03:8EFB   8   8   STA $3D           ; Switch to event-driven firing step four.
03:8EFD   8   8   RTS
```

### 03:8EFE

Check the event bit.

```asm
; Source    M   X   Instruction       Interpretation
03:8EFE   8   8   BIT $0F           ; Byte BIT puts bit 6 of +$0F into V.
03:8F00   8   8   BVS $03:8F03      ; Set V admits a firing attempt.
03:8F02   8   8   RTS
```

### 03:8F03

Recheck capacity at launch time.

```asm
; Source    M   X   Instruction       Interpretation
03:8F03   8   8   LDA $3B
03:8F05   8   8   CMP #$06
03:8F07   8   8   BCS $03:8F10      ; A full live count takes the same recovery as an allocation failure.
03:8F09   8   8   LDA #$01
03:8F0B   8   8   JSR $9068         ; Request heavy projectile ID one.
03:8F0E   8   8   BEQ $03:8F1B      ; On Z set enter muzzle setup.
03:8F10   8   8   LDA #$00
03:8F12   8   8   JSL $08C690       ; Otherwise reset the pose to zero.
03:8F16   8   8   LDA #$02
03:8F18   8   8   STA $3D           ; Retry through step two.
03:8F1A   8   8   RTS
```

### 03:8F1B

Pick the upper muzzle or branch to the lower one.

```asm
; Source    M   X   Instruction       Interpretation
03:8F1B   8   8   REP #$10
03:8F1D   8  16   LDX $0000         ; Read the candidate pointer using wide X.
03:8F20   8  16   INC $3B           ; Count one new live heavy child.
03:8F22   8  16   LDA $0F
03:8F24   8  16   BIT #$01          ; Test bit zero of the current pose flags.
03:8F26   8  16   REP #$20
03:8F28  16  16   BNE $03:8F35      ; REP preserved Z. Set bit selects the lower muzzle.
03:8F2A  16  16   LDA $08
03:8F2C  16  16   SEC
03:8F2D  16  16   SBC #$0015
03:8F30  16  16   STA $0008,X       ; Upper muzzle Y is integer owner Y minus 21.
03:8F33  16  16   BRA $03:8F3E      ; Join the sign decision.
```

### 03:8F35

Lower muzzle and leftward launch.

```asm
; Source    M   X   Instruction       Interpretation
03:8F35  16  16   LDA $08
03:8F37  16  16   SEC
03:8F38  16  16   SBC #$0009
03:8F3B  16  16   STA $0008,X       ; Lower muzzle Y is owner Y minus nine.
03:8F3E  16  16   LDA $1E
03:8F40  16  16   AND #$00FF        ; Ignore the high byte adjacent to direction.
03:8F43  16  16   BNE $03:8F56      ; A nonzero +$1E selects the rightward version.
03:8F45  16  16   LDA $05
03:8F47  16  16   SEC
03:8F48  16  16   SBC #$001E
03:8F4B  16  16   STA $0005,X       ; Left muzzle X is owner X minus 30.
03:8F4E  16  16   LDA #$FD80
03:8F51  16  16   STA $001A,X       ; Write -640 subpixels per update.
03:8F54  16  16   BRA $03:8F68      ; Join the common success tail.
```

### 03:8F56

Rightward launch and common completion.

```asm
; Source    M   X   Instruction       Interpretation
03:8F56  16  16   LDX $0000         ; Reload the pointer for the rightward branch.
03:8F59  16  16   LDA $05
03:8F5B  16  16   CLC
03:8F5C  16  16   ADC #$001E
03:8F5F  16  16   STA $0005,X       ; Right muzzle X is owner X plus 30.
03:8F62  16  16   LDA #$0280
03:8F65  16  16   STA $001A,X       ; Write +640 subpixels per update.
03:8F68  16  16   SEP #$30          ; Return both widths to bytes.
03:8F6A   8   8   LDA #$24
03:8F6C   8   8   JSL $00851E       ; Post the successful-launch request. The step remains four.
03:8F70   8   8   RTS
```

### 03:8F71

Alternate primary selector.

```asm
; Source    M   X   Instruction       Interpretation
03:8F71   8   8   LDA #$28
03:8F73   8   8   STA $27           ; Rewrite HP to 40 on every call without firing a heavy shot.
03:8F75   8   8   RTS
```

### 03:8F76

Alternate primary selector.

```asm
; Source    M   X   Instruction       Interpretation
03:8F76   8   8   LDA #$28
03:8F78   8   8   STA $27           ; Rewrite HP to 40 on every call without firing a heavy shot.
03:8F7A   8   8   RTS
```

### 03:8F7B

Inactive selector.

```asm
; Source    M   X   Instruction       Interpretation
03:8F7B   8   8   RTS               ; Return with no side effect.
```

### 03:8FBE

Inactive selector.

```asm
; Source    M   X   Instruction       Interpretation
03:8FBE   8   8   RTS               ; Return with no side effect.
```

### 03:8FBF

Inactive selector.

```asm
; Source    M   X   Instruction       Interpretation
03:8FBF   8   8   RTS               ; Return with no side effect.
```

### 03:8FC0

Inactive selector.

```asm
; Source    M   X   Instruction       Interpretation
03:8FC0   8   8   RTS               ; Return with no side effect.
```

### 03:8F7C

Optional light control checks capacity before decrement.

```asm
; Source    M   X   Instruction       Interpretation
03:8F7C   8   8   LDA $37
03:8F7E   8   8   CMP #$03
03:8F80   8   8   BCS $03:8F97      ; Three live light shots freeze the timer.
03:8F82   8   8   LDA $34
03:8F84   8   8   BNE $03:8F8C      ; Nonzero primary selector skips the opening-step restriction.
03:8F86   8   8   LDA $3D
03:8F88   8   8   CMP #$08
03:8F8A   8   8   BCC $03:8F97      ; Primary zero requires step eight or later before light attempts.
03:8F8C   8   8   DEC $38           ; Decrement in byte width. A failed search leaves zero to wrap.
03:8F8E   8   8   BNE $03:8F97      ; Only zero attempts allocation.
03:8F90   8   8   LDA #$02
03:8F92   8   8   JSR $9068         ; Request child ID two.
03:8F95   8   8   BEQ $03:8F98      ; Z set permits the count and reload.
03:8F97   8   8   RTS
```

### 03:8F98

Publish a successful light launch.

```asm
; Source    M   X   Instruction       Interpretation
03:8F98   8   8   INC $37           ; Increment the light count independently of the heavy count.
03:8F9A   8   8   LDA #$0A
03:8F9C   8   8   STA $38           ; Reload the timer to ten.
03:8F9E   8   8   REP #$30
03:8FA0  16  16   LDX $0000         ; Load the allocated record pointer.
03:8FA3  16  16   LDA $05
03:8FA5  16  16   SEC
03:8FA6  16  16   SBC #$0008
03:8FA9  16  16   STA $0005,X       ; Write owner integer X minus eight, independent of facing.
03:8FAC  16  16   LDA $08
03:8FAE  16  16   SEC
03:8FAF  16  16   SBC #$0028
03:8FB2  16  16   STA $0008,X       ; Write owner integer Y minus 40.
03:8FB5  16  16   SEP #$30          ; Restore byte widths.
03:8FB7   8   8   LDA #$01
03:8FB9   8   8   JSL $00851E       ; Post the successful-launch request.
03:8FBD   8   8   RTS
```

### 03:8FC1

Optional pursuit retargets after firing.

```asm
; Source    M   X   Instruction       Interpretation
03:8FC1   8   8   PHP               ; Save processor status.
03:8FC2   8   8   SEP #$20
03:8FC4   8   8   LDA $09CC
03:8FC7   8   8   AND #$3F          ; Mask the low six bits of the logic clock.
03:8FC9   8   8   BNE $03:8FF5      ; Nonzero ticks integrate the previous speed.
03:8FCB   8   8   LDA #$00
03:8FCD   8   8   STA $1E           ; Default direction byte to left.
03:8FCF   8   8   LDA $11
03:8FD1   8   8   AND #$BF
03:8FD3   8   8   STA $11           ; Clear facing bit $40.
03:8FD5   8   8   REP #$20
03:8FD7  16   8   LDA #$FF00
03:8FDA  16   8   STA $1A           ; Default to -256 subpixels.
03:8FDC  16   8   LDA $05
03:8FDE  16   8   CMP $09DD
03:8FE1  16   8   BCS $03:8FF5      ; Unsigned owner X at or right of player X keeps the leftward default, including equality.
03:8FE3  16   8   SEP #$20
03:8FE5   8   8   LDA #$01
03:8FE7   8   8   STA $1E           ; Otherwise choose right.
03:8FE9   8   8   LDA $11
03:8FEB   8   8   ORA #$40
03:8FED   8   8   STA $11           ; Set facing bit $40.
03:8FEF   8   8   STZ $1A           ; Clear the velocity low byte.
03:8FF1   8   8   LDA #$01
03:8FF3   8   8   STA $1B           ; Set the high byte to one for +256 subpixels.
03:8FF5   8   8   JSL $00D9E3       ; Integrate using the shared horizontal routine. The negative branch arrives with word A, while the positive and retained branches use byte A.
03:8FF9   8   8   PLP               ; Restore entry status.
```

### 03:8FFA

Pursuit return.

```asm
; Source    M   X   Instruction       Interpretation
03:8FFA   8   8   RTS               ; Return to the common post-control path.
```

### 03:8FFB

Retirement selector.

```asm
; Source    M   X   Instruction       Interpretation
03:8FFB   8   8   LDX $02           ; Load the even retirement step from +$02.
03:8FFD   8   8   JMP ($9000,X)     ; Dispatch through the adjacent three-word program-bank table.
```

### 03:9006

Initialize destruction.

```asm
; Source    M   X   Instruction       Interpretation
03:9006   8   8   LDA #$AF
03:9008   8   8   STA $1F           ; Set the 175-visit countdown.
03:900A   8   8   LDA #$10
03:900C   8   8   STA $3C           ; Reuse the heavy timer for fade increment 16.
03:900E   8   8   STZ $38           ; Reuse the light timer as a zeroed fade accumulator. Live counters remain separate.
03:9010   8   8   LDA #$02
03:9012   8   8   STA $02           ; Switch to step two.
03:9014   8   8   RTL
```

### 03:9015

Destruction timing and draw carry.

```asm
; Source    M   X   Instruction       Interpretation
03:9015   8   8   SEP #$20
03:9017   8   8   JSR $9047         ; Run the burst helper before decrementing.
03:901A   8   8   DEC $1F           ; Consume one countdown visit.
03:901C   8   8   BEQ $03:9035      ; Zero reaches the common finalizer on this visit.
03:901E   8   8   LDA $38
03:9020   8   8   CLC
03:9021   8   8   ADC $3C
03:9023   8   8   STA $38           ; Store the sum modulo 256.
03:9025   8   8   BCS $03:902D      ; Unsigned carry skips the draw and increases the next step.
03:9027   8   8   JSL $00D834       ; Request the large draw service.
03:902B   8   8   BRA $03:9034      ; Return without changing the fade step.
```

### 03:902D

Increase fade increment.

```asm
; Source    M   X   Instruction       Interpretation
03:902D   8   8   LDA $3C
03:902F   8   8   CLC
03:9030   8   8   ADC #$04          ; Add four in byte width.
03:9032   8   8   STA $3C           ; Retain for the next destruction visit.
03:9034   8   8   RTL
```

### 03:9035

Drop request and subtype-zero cleanup.

```asm
; Source    M   X   Instruction       Interpretation
03:9035   8   8   LDA #$04
03:9037   8   8   JSL $08DFF5       ; Request drop row four for both cull and timed destruction.
03:903B   8   8   LDA $0B
03:903D   8   8   BNE $03:9043      ; Nonzero subtype takes the marker-aware release.
03:903F   8   8   JML $00DB5C       ; Subtype zero enters local cleanup directly, bypassing marker rearm.
```

### 03:9043

Ordinary subtype cleanup.

```asm
; Source    M   X   Instruction       Interpretation
03:9043   8   8   JML $00DB4B       ; Release the linked camera marker before clearing the body.
```

### 00:DB4B

Clear an optional marker and the body header.

```asm
; Source    M   X   Instruction       Interpretation
00:DB4B   8   8   SEP #$20
00:DB4D   8   8   REP #$10          ; Read the optional +$0C pointer with wide X.
00:DB4F   8  16   LDX $0C
00:DB51   8  16   BEQ $00:DB5C      ; A null pointer skips the external byte clear.
00:DB53   8  16   PHB
00:DB54   8  16   LDA #$7E
00:DB56   8  16   PHA
00:DB57   8  16   PLB               ; Select bank $7E.
00:DB58   8  16   STZ $0000,X       ; Clear the marker status.
00:DB5B   8  16   PLB               ; Restore the bank.
00:DB5C   8  16   REP #$20          ; Subtype zero joins here. REP widens A regardless of the incoming index width.
00:DB5E  16  16   STZ $00           ; Clear lifecycle word.
00:DB60  16  16   STZ $02           ; Clear substate word.
00:DB62  16  16   STZ $0E           ; Clear the word at +$0E. No live-child count test occurs.
00:DB64  16  16   SEP #$20          ; Return with byte A.
00:DB66   8  16   RTL
```

### 03:9047

Build the destruction service arguments.

```asm
; Source    M   X   Instruction       Interpretation
03:9047   8   8   PHP
03:9048   8   8   REP #$20
03:904A  16   8   LDA #$FFE1
03:904D  16   8   STA $0000         ; Set the first two word arguments to -31.
03:9050  16   8   STA $0002
03:9053  16   8   LDA #$001F
03:9056  16   8   STA $0004         ; Set the next two to 31.
03:9059  16   8   STA $0006
03:905C  16   8   LDA #$0007
03:905F  16   8   STA $0008         ; The fifth word is seven.
03:9062  16   8   JSL $08E10B       ; Invoke the shared burst service.
03:9066  16   8   PLP               ; Restore entry widths.
```

### 03:9067

Burst helper return.

```asm
; Source    M   X   Instruction       Interpretation
03:9067   8   8   RTS               ; Return to opening or destruction logic.
```

### 03:9068

Allocate a child while preserving the requested ID.

```asm
; Source    M   X   Instruction       Interpretation
03:9068   8   8   PHP               ; Save the caller flags.
03:9069   8   8   SEP #$20
03:906B   8   8   REP #$10          ; The child pointer uses wide indexes.
03:906D   8  16   PHA               ; Save the one-byte ID.
03:906E   8  16   JSL $00DB1C       ; Scan the eight 64-byte projectile records.
03:9072   8  16   BEQ $03:9079      ; Only a free slot enters publication.
03:9074   8  16   PLA               ; Balance the saved byte on failure.
03:9075   8  16   PLP               ; Restore caller status before overriding Z.
```

### 03:9076

Explicit failure result.

```asm
; Source    M   X   Instruction       Interpretation
03:9076   8   8   REP #$02          ; REP #$02 forces Z clear regardless of the saved flags.
03:9078   8   8   RTS
```

### 03:9079

Publish the raw owner link on allocation success.

```asm
; Source    M   X   Instruction       Interpretation
03:9079   8  16   SEP #$20
03:907B   8  16   LDA #$01
03:907D   8  16   STA $0000,X       ; Activate the child with byte one.
03:9080   8  16   PLA
03:9081   8  16   STA $000A,X       ; Transfer the saved ID into +$0A.
03:9084   8  16   LDA $11
03:9086   8  16   STA $0011,X       ; Copy owner flags.
03:9089   8  16   LDA $18
03:908B   8  16   STA $0018,X       ; Copy the owner resource byte.
03:908E   8  16   STZ $0001,X       ; Set child lifecycle +$01 to zero for initialization on its own pass.
03:9091   8  16   REP #$20          ; Use word A for the owner address.
03:9093  16  16   TDC               ; Read D, the enemy slot base, without switching direct pages.
03:9094  16  16   STA $0037,X       ; Write that raw address into child +$37 and +$38. No generation or owner ID accompanies this link.
03:9097  16  16   STX $0000         ; Publish the child slot pointer at absolute scratch zero.
03:909A  16  16   PLP               ; Restore the original byte widths.
```

### 03:909B

Explicit success result.

```asm
; Source    M   X   Instruction       Interpretation
03:909B   8   8   SEP #$02          ; SEP #$02 sets Z even though the stored ID and pointer are nonzero.
03:909D   8   8   RTS
```

### 00:DB1C

First-free projectile scan.

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8  16   REP #$30          ; Use 16-bit header tests and pointer arithmetic.
00:DB1E  16  16   LDX #$1318        ; Lowest slot is $1318.
00:DB21  16  16   LDA $0000,X
00:DB24  16  16   BEQ $00:DAFF      ; A zero header word reaches the shared success exit.
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040        ; Advance 64 bytes.
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518        ; $1518 exclusive leaves $14D8 as the eighth candidate.
00:DB2F  16  16   BCC $00:DB21      ; Repeat below that bound.
00:DB31  16  16   SEP #$20          ; Narrow A but retain wide indexes.
00:DB33   8  16   LDA #$01          ; Nonzero A returns Z clear on failure.
00:DB35   8  16   RTL
```

### 00:DAFF

Shared free-slot exit.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set both M and Z while preserving the wide slot index.
00:DB01   8  16   RTL
```

### 02:D638

Heavy projectile lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
02:D638   8   8   LDX $01           ; Read child +$01.
02:D63A   8   8   JMP ($D63D,X)     ; Use byte displacement into three local words.
```

### 02:D643

Heavy initialization leaves owner and timer intact.

```asm
; Source    M   X   Instruction       Interpretation
02:D643   8   8   REP #$30
02:D645  16  16   LDA #$DDEC
02:D648  16  16   STA $20           ; Install the flight descriptor.
02:D64A  16  16   SEP #$20
02:D64C   8  16   STZ $1F           ; Clear the two acceleration bytes.
02:D64E   8  16   STZ $1E
02:D650   8  16   LDA #$04
02:D652   8  16   STA $26           ; Contact damage starts at four.
02:D654   8  16   LDA #$01
02:D656   8  16   STA $27           ; Initialize HP to one.
02:D658   8  16   STZ $30           ; Clear receiver gate.
02:D65A   8  16   LDA #$04
02:D65C   8  16   STA $12           ; Set +$12 to four.
02:D65E   8  16   LDA #$0B
02:D660   8  16   STA $16           ; Select resource $0B.
02:D662   8  16   LDA #$05
02:D664   8  16   JSL $08C690       ; Initialize the pose.
02:D668   8  16   LDA #$02
02:D66A   8  16   STA $01           ; Enter active lifecycle.
02:D66C   8  16   STZ $02           ; Clear both lower steps in separate byte stores. The timer is first loaded after trail allocation.
02:D66E   8  16   STZ $03
02:D670   8  16   RTL
```

### 02:D671

Heavy update before offscreen retirement.

```asm
; Source    M   X   Instruction       Interpretation
02:D671   8   8   LDA #$14
02:D673   8   8   STA $28           ; Use temporary damage class $14.
02:D675   8   8   LDX $02
02:D677   8   8   JSR ($D6A4,X)     ; Dispatch the child flight step.
02:D67A   8   8   JSL $08C673       ; Advance the child pose.
02:D67E   8   8   JSL $08D79A       ; Run weapon reception before player contact.
02:D682   8   8   BNE $02:D696      ; Nonzero schedules impact.
02:D684   8   8   JSL $08D752       ; Zero still permits player contact.
02:D688   8   8   BNE $02:D696      ; Nonzero again schedules impact.
02:D68A   8   8   JSL $00D813       ; Test camera bounds.
02:D68E   8   8   BCS $02:D69F      ; Outside sets lifecycle four directly.
02:D690   8   8   STZ $28           ; Clear temporary class before drawing.
02:D692   8   8   JML $00D859       ; Transfer to the draw service.
```

### 02:D696

Schedule heavy impact.

```asm
; Source    M   X   Instruction       Interpretation
02:D696   8   8   STZ $28           ; Clear receiver class.
02:D698   8   8   LDA #$04
02:D69A   8   8   STA $02           ; Use step four for impact.
02:D69C   8   8   STZ $03           ; Clear its initialization latch.
02:D69E   8   8   RTL
```

### 02:D69F

Heavy offscreen path.

```asm
; Source    M   X   Instruction       Interpretation
02:D69F   8   8   LDA #$04
02:D6A1   8   8   STA $01           ; Request owner release on the next dispatch.
02:D6A3   8   8   RTL
```

### 02:D6AA

Flight starts only after a trail allocation.

```asm
; Source    M   X   Instruction       Interpretation
02:D6AA   8   8   REP #$10
02:D6AC   8  16   JSL $00DA97       ; Try a small object slot.
02:D6B0   8  16   BNE $02:D6E5      ; Failure leaves step zero, owner link and retained timer unchanged.
02:D6B2   8  16   REP #$20
02:D6B4  16  16   LDA $05
02:D6B6  16  16   STA $0005,X       ; Copy integer X.
02:D6B9  16  16   LDA $08
02:D6BB  16  16   STA $0008,X       ; Copy integer Y.
02:D6BE  16  16   SEP #$20
02:D6C0   8  16   LDA #$01
02:D6C2   8  16   STA $0000,X       ; Activate the small slot.
02:D6C5   8  16   LDA #$0D
02:D6C7   8  16   STA $000A,X       ; Set its ID to $0D.
02:D6CA   8  16   LDA $11
02:D6CC   8  16   STA $0011,X       ; Copy flags.
02:D6CF   8  16   LDA $18
02:D6D1   8  16   STA $0018,X       ; Copy resource byte.
02:D6D4   8  16   STZ $0001,X       ; Clear the trail lifecycle and lower steps.
02:D6D7   8  16   STZ $0002,X
02:D6DA   8  16   STZ $0003,X
02:D6DD   8  16   LDA #$40
02:D6DF   8  16   STA $39           ; Only success writes the 64-update timer.
02:D6E1   8  16   LDA #$02
02:D6E3   8  16   STA $02           ; Select flight for the next visit.
02:D6E5   8  16   SEP #$10          ; Restore byte indexes.
02:D6E7   8   8   RTS
```

### 02:D6E8

Heavy horizontal flight.

```asm
; Source    M   X   Instruction       Interpretation
02:D6E8   8   8   JSL $00D9E3       ; Advance X by the launch velocity.
02:D6EC   8   8   JSL $08CB5C       ; Probe terrain after movement.
02:D6F0   8   8   CMP #$33
02:D6F2   8   8   BCS $02:D6F9      ; Material $33 or above selects impact without decrement.
02:D6F4   8   8   DEC $39           ; Otherwise predecrement the flight timer.
02:D6F6   8   8   BEQ $02:D6F9      ; Expiry also selects impact.
02:D6F8   8   8   RTS
```

### 02:D6F9

Enter impact step.

```asm
; Source    M   X   Instruction       Interpretation
02:D6F9   8   8   LDA #$04
02:D6FB   8   8   STA $02           ; Select step four.
02:D6FD   8   8   STZ $03           ; Clear the impact initialization byte.
02:D6FF   8   8   RTS
```

### 02:D700

Heavy impact setup does not release the owner.

```asm
; Source    M   X   Instruction       Interpretation
02:D700   8   8   LDX $03
02:D702   8   8   BNE $02:D73A      ; Later visits test the terminal flag.
02:D704   8   8   REP #$20
02:D706  16   8   LDA #$DDF6
02:D709  16   8   STA $20           ; Switch descriptor.
02:D70B  16   8   LDA $05
02:D70D  16   8   STA $0000         ; Save integer X.
02:D710  16   8   LDA $08
02:D712  16   8   CLC
02:D713  16   8   ADC #$0008
02:D716  16   8   STA $0002         ; Save Y plus eight for a separate effect.
02:D719  16   8   LDA #$0508
02:D71C  16   8   STA $0004         ; Store the two-byte effect argument.
02:D71F  16   8   SEP #$20
02:D721   8   8   JSL $08E0BE       ; Request the impact effect.
02:D725   8   8   LDA #$23
02:D727   8   8   JSL $00851E       ; Post the associated service request.
02:D72B   8   8   INC $03           ; Mark initialization complete.
02:D72D   8   8   LDA #$02
02:D72F   8   8   STA $26           ; Change contact damage to two without replenishing HP.
02:D731   8   8   LDA #$25
02:D733   8   8   STA $11           ; Write flags $25.
02:D735   8   8   LDA #$01
02:D737   8   8   STA $30           ; Set the weapon receiver gate.
02:D739   8   8   RTS
```

### 02:D73A

Wait for the heavy terminal flag.

```asm
; Source    M   X   Instruction       Interpretation
02:D73A   8   8   LDA $0F
02:D73C   8   8   BMI $02:D73F      ; Bit seven of the pose flags permits retirement.
02:D73E   8   8   RTS
```

### 02:D73F

Request heavy release.

```asm
; Source    M   X   Instruction       Interpretation
02:D73F   8   8   LDA #$04
02:D741   8   8   STA $01           ; The next lifecycle dispatch can release the owner.
02:D743   8   8   RTS
```

### 02:D744

Release the heavy count through the stored address.

```asm
; Source    M   X   Instruction       Interpretation
02:D744   8   8   REP #$10          ; Widen only indexes.
02:D746   8  16   LDX $37           ; Read the owner pointer from the child.
02:D748   8  16   DEC $003B,X       ; Decrement one byte at owner +$3B with no identity test.
02:D74B   8  16   JML $00DB67       ; Tail-call the shared projectile release.
```

### 04:CC36

Light projectile lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
04:CC36   8   8   LDX $01           ; Read child +$01.
04:CC38   8   8   JMP ($CC3B,X)     ; Index three local words by the even displacement.
```

### 04:CC41

Initialize the light child on its first scheduled visit.

```asm
; Source    M   X   Instruction       Interpretation
04:CC41   8   8   SEP #$10
04:CC43   8   8   REP #$20
04:CC45  16   8   LDA #$DE00
04:CC48  16   8   STA $20           ; Install the light descriptor.
04:CC4A  16   8   SEP #$20
04:CC4C   8   8   LDA #$10
04:CC4E   8   8   STA $3A           ; Write heading high byte $10.
04:CC50   8   8   STZ $39           ; Clear heading low byte.
04:CC52   8   8   LDA #$04
04:CC54   8   8   STA $12           ; Set +$12 to four.
04:CC56   8   8   LDA #$02
04:CC58   8   8   STA $26           ; Contact damage two.
04:CC5A   8   8   LDA #$FF
04:CC5C   8   8   STA $27           ; Set HP to $FF.
04:CC5E   8   8   STA $30           ; Also write $FF to the weapon gate.
04:CC60   8   8   STZ $1F           ; Clear the two acceleration bytes.
04:CC62   8   8   STZ $1E
04:CC64   8   8   LDA #$03
04:CC66   8   8   STA $28           ; Damage class three.
04:CC68   8   8   LDA #$0B
04:CC6A   8   8   STA $16           ; Resource $0B.
04:CC6C   8   8   LDA #$05
04:CC6E   8   8   JSL $08C690       ; Select the initial pose.
04:CC72   8   8   LDA #$80
04:CC74   8   8   STA $3D           ; Install lifetime 128. Record $1318 shows this on controlled frame 19209, one visit after reuse.
04:CC76   8   8   LDA #$02
04:CC78   8   8   STA $01           ; Set lifecycle two.
04:CC7A   8   8   STZ $02           ; Start with retirement substate zero.
04:CC7C   8   8   RTL
```

### 04:CC7D

Choose steering or skip straight to cleanup.

```asm
; Source    M   X   Instruction       Interpretation
04:CC7D   8   8   JSL $00D813       ; Cull before steering.
04:CC81   8   8   BCS $04:CCD6      ; Offscreen selects retirement substate four without an impact wait.
04:CC83   8   8   JSL $08DD6A       ; Request a 32-direction aim index.
04:CC87   8   8   SEC
04:CC88   8   8   SBC $3A           ; Subtract the current high heading byte from the target.
04:CC8A   8   8   AND #$10
04:CC8C   8   8   REP #$20
04:CC8E  16   8   BNE $04:CC98      ; Difference bit four selects subtraction.
04:CC90  16   8   LDA $39
04:CC92  16   8   CLC
04:CC93  16   8   ADC #$0040        ; Otherwise advance the word heading by one quarter of a table index.
04:CC96  16   8   BRA $04:CC9E      ; Join the heading store.
```

### 04:CC98

Select a velocity row and advance the light projectile.

```asm
; Source    M   X   Instruction       Interpretation
04:CC98  16   8   LDA $39
04:CC9A  16   8   SEC
04:CC9B  16   8   SBC #$0040        ; Decrement heading by $0040.
04:CC9E  16   8   STA $39           ; Store the complete heading word.
04:CCA0  16   8   SEP #$20
04:CCA2   8   8   XBA               ; After narrowing A, exchange bytes to expose the high heading.
04:CCA3   8   8   AND #$1F          ; Use its low five bits. Two shifts convert 0..31 to byte offsets 0..124.
04:CCA5   8   8   ASL A
04:CCA6   8   8   ASL A
04:CCA7   8   8   TAX
04:CCA8   8   8   REP #$20
04:CCAA  16   8   LDA $06F2A4,X     ; Read the signed horizontal velocity from a four-byte row.
04:CCAE  16   8   STA $1A           ; Replace the retained horizontal word.
04:CCB0  16   8   LDA $06F2A6,X     ; Read signed vertical velocity from row offset two.
04:CCB4  16   8   STA $1C           ; Replace the retained vertical word.
04:CCB6  16   8   SEP #$20
04:CCB8   8   8   JSL $00D9AF       ; Integrate before collision checks.
04:CCBC   8   8   JSL $08CB5C       ; Read terrain.
04:CCC0   8   8   CMP #$00
04:CCC2   8   8   BNE $04:CCD2      ; Any nonzero terrain enters impact.
04:CCC4   8   8   JSL $08D752       ; Otherwise check player contact.
04:CCC8   8   8   BNE $04:CCD2      ; Contact also enters impact.
04:CCCA   8   8   DEC $3D           ; Predecrement lifetime only on the clear path.
04:CCCC   8   8   BEQ $04:CCD2      ; Zero requests impact.
04:CCCE   8   8   JML $00D859       ; Continue to draw on a clear visit.
```

### 04:CCD2

Light impact entry.

```asm
; Source    M   X   Instruction       Interpretation
04:CCD2   8   8   STZ $02           ; Select substate zero for a delayed release.
04:CCD4   8   8   BRA $04:CCDA      ; Join lifecycle four.
```

### 04:CCD6

Offscreen or common retirement request.

```asm
; Source    M   X   Instruction       Interpretation
04:CCD6   8   8   LDA #$04
04:CCD8   8   8   STA $02           ; Offscreen skips the impact effect and timer.
04:CCDA   8   8   LDA #$04
04:CCDC   8   8   STA $01           ; Enter lifecycle four on either path.
04:CCDE   8   8   RTL
```

### 04:CCDF

Light retirement subtable.

```asm
; Source    M   X   Instruction       Interpretation
04:CCDF   8   8   LDX $02           ; Read retirement substate +$02.
04:CCE1   8   8   JMP ($CCE4,X)     ; Use three bank-$04 pointers.
```

### 04:CCEA

Start light impact delay.

```asm
; Source    M   X   Instruction       Interpretation
04:CCEA   8   8   LDA #$14
04:CCEC   8   8   STA $3D           ; Reload +$3D with twenty.
04:CCEE   8   8   JSL $08E0F0       ; Request the separate effect.
04:CCF2   8   8   LDA #$02
04:CCF4   8   8   STA $02           ; Select the decrementing substate.
04:CCF6   8   8   RTL
```

### 04:CCF7

Delay cleanup without decrementing the owner yet.

```asm
; Source    M   X   Instruction       Interpretation
04:CCF7   8   8   DEC $3D           ; Predecrement the timer. At frame 19207 the controlled capture has one remaining at slot $1318.
04:CCF9   8   8   BEQ $04:CCFC      ; A one-to-zero transition reaches release immediately on this visit.
04:CCFB   8   8   RTL
```

### 04:CCFC

Release the light count through the owner address.

```asm
; Source    M   X   Instruction       Interpretation
04:CCFC   8   8   SEP #$20
04:CCFE   8   8   REP #$10          ; Select wide X with byte A.
04:CD00   8  16   LDX $37           ; Load the original enemy direct-page address.
04:CD02   8  16   DEC $0037,X       ; Decrement one byte at owner +$37. The controlled trace shows a release while owner mode is four at frame 19739.
04:CD05   8  16   JML $00DB67       ; Release the child record without rechecking the owner.
```

### 00:DB67

Release the child record for immediate reuse.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8  16   REP #$20          ; Widen A for word clears.
00:DB69  16  16   STZ $00           ; Clear the complete header. The first-free allocator can accept this slot again.
00:DB6B  16  16   STZ $02           ; Clear the lower state word.
00:DB6D  16  16   STZ $0E           ; Clear the status word.
00:DB6F  16  16   STZ $2C           ; Clear the +$2C word. The owner link, timer, velocity and fractions remain in the released record.
00:DB71  16  16   SEP #$20          ; Restore byte A, leaving X wide.
00:DB73   8  16   RTL
```

## Sources

- `docs/enemies/native/review/X2-CannonDriver.md`
- `docs/enemies/native/cannon-driver-source.json`
- `docs/enemies/native/cannon-driver-validation.md`
- `XSharp.Enemies.X2/Enemies/Functional/CannonDriver.cs`
- `XSharp.Enemies.X2/Enemies/Functional/CannonDriverControl.cs`
- `XSharp.Enemies.X2/Enemies/Functional/CannonDriverBodyMotion.cs`
- `XSharp.Enemies.X2/Enemies/Functional/CannonDriverIntroMotion.cs`
- `XSharp.Enemies.X2/Enemies/Functional/CannonDriverDeathMotion.cs`
- `XSharp.Enemies.X2/Enemies/Functional/CannonDriverHeavyProjectile.cs`
- `XSharp.Enemies.X2/Enemies/Functional/CannonDriverLightProjectile.cs`
- `XSharp.Enemies.X2/X2ActorDispatcher.cs`
- `XSharp.Tests/CannonDriverSelectorTests.cs`
- `docs/enemies/native/captures/cannon-driver-actors.csv`
- `docs/enemies/native/captures/cannon-driver-allocations.csv`
- `docs/enemies/native/captures/cannon-driver-cleanup.csv`
- `docs/enemies/native/captures/cannon-driver-light-actors.csv`
- `docs/enemies/native/captures/cannon-driver-light-allocations.csv`
- `docs/enemies/native/captures/cannon-driver-light-cleanup.csv`
- `docs/enemies/native/captures/cannon-driver-light-probe.csv`
- `XSharp.LevelSandbox/Assets/Levels/X2/00.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/01.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/08.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/10.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/11.xlevel`

## Open questions

- Light fire is a deliberate probe. The light-probe CSV changes the selector at decimal offset 53 ($35) from zero to four on frame 18748. The ordinary run has 23 heavy launches and no light launches. The probe has 23 heavy and 32 light launches, with matching release totals. These fixtures do not establish a natural switch to light or pursuit, nor do they demonstrate a spawned subtype two.
- The ROM writes the parent direct-page address to child +$37 and unconditionally decrements the addressed byte on cleanup. Neither cleanup checks the parent ID, active flag or generation. XSharp calls ReleaseProjectile on the supplied owner object. A reused native owner slot could therefore differ, but these captures only show reuse of a child slot. At frame 19739 the final light release still reaches a dying owner in mode four. No post-retirement parent overwrite is established.
- The native ordinary projectile pass precedes the body pass when $1F26 and $1F27 are clear. Both managed projectiles declare priority -100 plus slot index and the body declares 100 plus slot index. The adapter also guards its initialization frame. End-of-frame removal and same-tick pool reuse in a running managed stage have not been independently tested.
- The host enables the introductory behavior only with FollowIntroBike. The native controller itself polls $1F53 after selecting its opening state. The external producer, collision service internals, other scene actors, rendering, timing outside the supplied traces and complete stage parity are outside this review.
- Bank $80 is the program-bank mirror used for engine dispatch here. The ROM placement stream is in bank $29, and the absolute selector triples use the normal DBR=$06. JMP and JSR through indexed tables use the program bank. The native code assumes valid even state offsets without local bounds checks. The managed body rejects unsupported selectors explicitly.

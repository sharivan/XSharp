# X3 — Stage 00 script after checkpoint six, panel waits and effect slot pressure

USA X3 at $00:9115 (file $001115), inner tables at $00:91F7, $00:936E and $00:9405. The earlier checkpoint review establishes the outer dispatcher. This extension follows offsets $08 through $16 and two independent task tails. Entry uses D=0, DBR=$06, M8/X8, native mode and binary arithmetic. The main wrapper expects a long return. Its inner arms return by RTS or jump into a service with the same caller. Short table addresses use the program bank. The unsigned displacement byte is already doubled. An ordinary step returns with byte widths. The raw coordinate helpers in bank seven are different. Their open gate returns M8 and the closed gate M16. The next REP or SEP normalizes both cases.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $0039 | 1 | Parent phase. The last step restores four before resetting. | `00:955B` |
| Low WRAM | $003A | 1 | Outer byte displacement in the twelve-word dispatcher. Only the first four entries were needed for the preceding checkpoint-five study. | `00:9115`, `00:91D6`, `00:92FC`, `00:93A2`, `00:9536`, `00:955F` |
| Low WRAM | $003B | 1 | Inner byte displacement. The three tables in this note contain seven, three and eight words. | `00:91F2`, `00:9369`, `00:9400`, `00:953A` |
| Low WRAM | $0060 | 1 | Sampled task status. An active descriptor at $0070 does not force this byte busy. | `00:92DC`, `00:9383`, `00:9427`, `00:9522` |
| Low WRAM | $0070 | 4 | Transition descriptor. $867B writes $8687 to $0072 and $0101 to $0070 through $81A3. | `00:92EC`, `00:9397` |
| Low WRAM | $00B5 | 2 | Horizontal word. $92C6 clears only its high half. Another task copies both bytes. | `00:923C`, `00:92C6`, `00:96D3` |
| Low WRAM | $00B9 | 2 | Horizontal shadow. Each step $0E visit subtracts eight before checking either timer or the separate task. | `00:935D`, `00:9364` |
| Low WRAM | $00BB | 2 | Companion scroll word. Seed −32 and increment when the first channel is active and tick modulo eight is zero. | `00:9246`, `00:929F` |
| Low WRAM | $00BD | 2 | Saved word. Test the low byte for zero and high byte for $0F or $03 only after suspension. | `00:96D6`, `00:96DE`, `00:96EE` |
| Low WRAM | $00C9 | 2 | Display controls. Later setup calls overwrite the initial pair. Both are cleared on exit. | `00:93BF`, `00:93C4`, `00:954C`, `00:954F`, `00:967E`, `00:9681` |
| Low WRAM | $00CB | 3 | Three component bytes. The selected driver tests the first, second or last value before a group of writes. They can diverge under asymmetric inputs. | `00:9293`, `00:92D3`, `00:95ED`, `00:95F3`, `00:95F9`, `00:9684`, `00:96AB` |
| Low WRAM | $00D8 | 1 | Delay byte. The 48-tick panel timers and the random five-bit wait share this location across distinct phases. | `00:926B`, `00:9374`, `00:9438`, `00:95FC`, `00:9606`, `00:960A` |
| Low WRAM | $00D9 | 1 | Outer delay, falling request timer or phase length. Zero entering $94B5 means 256 decrements. | `00:91D2`, `00:9275`, `00:92EF`, `00:93A0`, `00:94B5`, `00:9532` |
| Low WRAM | $09CB | 1 | Tick input. These gates consume periods 2, 8 and 16. The word load also reads $09CC, discarded by the mask. | `00:928C`, `00:92C8`, `07:FCF1`, `07:FD0F` |
| Low WRAM | $09E0 | 2 | Fixed actor vertical coordinate, initialized to $0480 in the last panel and reduced in steps of four. | `00:94CF`, `00:94DB` |
| Low WRAM | $1E5D | 2 | Horizontal origin for template positions and generated pairs. | `07:FC8F`, `07:FCB5`, `07:FCD9` |
| Low WRAM | $1E60 | 2 | Vertical origin. The earlier panel increments this with the companion scroll word. | `00:92A1`, `07:FC9C`, `07:FCC3`, `07:FCEB` |
| Low WRAM | $1F36 | 1 | The first fade replaces this with $80 on expiry. The second keeps it unchanged. | `00:92F9` |
| Low WRAM | $1F50 | 1 | External signal. A live nonzero value changes the first gate and allows the later two-tick test. | `00:92A6`, `00:92C1` |
| Low WRAM | $1F55 | 1 | Address installed in eight attempted records. The final panel clears the byte at the 256th admission. | `00:9280`, `07:FCA2`, `07:FCA5`, `00:94BD` |
| Low WRAM | $1FAE | 1 | Stage selector for the independent sample task. Eight uses a different upper target byte. | `00:96E5` |
| Low WRAM | $0000 | 6 | Two generated coordinate words and optional request $0508. The second pair replaces the first even on a tick with neither request. | `07:FCB8`, `07:FCCA`, `07:FCE0`, `07:FCEE`, `07:FCFD` |
| Effect pool $1818 | +$00 | 2 | Occupancy word at stride $20. The search accepts only zero. The initializer then increments its low byte. | `07:FC65`, `07:FC6B` |
| Effect pool $1818 | +$02 | 2 | Set the first byte to $1E and increment the second. | `07:FC7B`, `07:FC7E` |
| Effect pool $1818 | +$05 | 2 | Horizontal origin plus unsigned byte zero of the template, wrapping at word width. | `07:FC92` |
| Effect pool $1818 | +$08 | 2 | Vertical origin plus unsigned byte one of the template. | `07:FC9F` |
| Effect pool $1818 | +$0A | 2 | Kind $10 followed by variant byte two. | `07:FC70`, `07:FC76` |
| Effect pool $1818 | +$0C | 2 | Near pointer $1F55, independent of the value stored there. | `07:FCA5` |
| Effect pool $1818 | +$11 | 1 | Fixed byte $3F on success. | `07:FC83` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:911B` | `33 91` | `00` | `00:9133` | `00:9117` | Offset $00. Start the earlier checkpoint-five panel. |
| `00:911D` | `63 91` | `00` | `00:9163` | `00:9117` | Offset $02. Initial subdispatch at $9168. |
| `00:911F` | `D2 91` | `00` | `00:91D2` | `00:9117` | Offset $04. Delay shared with $0A and $10. |
| `00:9121` | `DB 91` | `00` | `00:91DB` | `00:9117` | Offset $06. Load checkpoint six. |
| `00:9123` | `F2 91` | `00` | `00:91F2` | `00:9117` | Offset $08. Run the seven-part display sequence. |
| `00:9125` | `D2 91` | `00` | `00:91D2` | `00:9117` | Offset $0A. Delay for 96 visits from $92F3. |
| `00:9127` | `03 93` | `00` | `00:9303` | `00:9117` | Offset $0C. Stage three lists and two selectors. |
| `00:9129` | `5B 93` | `00` | `00:935B` | `00:9117` | Offset $0E. Subtract eight before each subdispatch. |
| `00:912B` | `D2 91` | `00` | `00:91D2` | `00:9117` | Offset $10. Delay for 32 visits from $939E. |
| `00:912D` | `A9 93` | `00` | `00:93A9` | `00:9117` | Offset $12. Request checkpoint one and establish the last scene. |
| `00:912F` | `00 94` | `00` | `00:9400` | `00:9117` | Offset $14. Run the eight window phases. |
| `00:9131` | `3D 95` | `00` | `00:953D` | `00:9117` | Offset $16. Clear display components and reset. |
| `00:91F7` | `05 92` | `00` | `00:9205` | `00:91F4` | Offset $00. Seed selectors and queue groups. |
| `00:91F9` | `54 92` | `00` | `00:9254` | `00:91F4` | Offset $02. Set a 48-visit timer and start the rising task. |
| `00:91FB` | `6B 92` | `00` | `00:926B` | `00:91F4` | Offset $04. Request eight slots on expiry. |
| `00:91FD` | `8C 92` | `00` | `00:928C` | `00:91F4` | Offset $06. Eight-tick channel gate and external signal. |
| `00:91FF` | `C1 92` | `00` | `00:92C1` | `00:91F4` | Offset $08. Independent two-tick gate. |
| `00:9201` | `DC 92` | `00` | `00:92DC` | `00:91F4` | Offset $0A. Wait for the separate task slot. |
| `00:9203` | `E6 92` | `00` | `00:92E6` | `00:91F4` | Offset $0C. Post the falling task and exit. |
| `00:936E` | `74 93` | `00` | `00:9374` | `00:936B` | Offset $00. Wait for the timer seeded from $9339. |
| `00:9370` | `83 93` | `00` | `00:9383` | `00:936B` | Offset $02. Wait for $0060 to clear. |
| `00:9372` | `91 93` | `00` | `00:9391` | `00:936B` | Offset $04. Countdown with a 32-visit follow-up. |
| `00:9405` | `15 94` | `00` | `00:9415` | `00:9402` | Offset $00. Post the rising task. |
| `00:9407` | `27 94` | `00` | `00:9427` | `00:9402` | Offset $02. Wait for the separate task and set up the strip. |
| `00:9409` | `7B 94` | `00` | `00:947B` | `00:9402` | Offset $04. Expand the strip. |
| `00:940B` | `A6 94` | `00` | `00:94A6` | `00:9402` | Offset $06. Use the full byte countdown. |
| `00:940D` | `C2 94` | `00` | `00:94C2` | `00:9402` | Offset $08. Move the vertical coordinate. |
| `00:940F` | `EE 94` | `00` | `00:94EE` | `00:9402` | Offset $0A. Contract the lower bound. |
| `00:9411` | `17 95` | `00` | `00:9517` | `00:9402` | Offset $0C. Poll $0060 before posting the fall. |
| `00:9413` | `32 95` | `00` | `00:9532` | `00:9402` | Offset $0E. Wait 240 visits. |
| `00:920B` | `5B 80 01` | encoded | `01:805B` | `00:920A` | JSL to the listed service. |
| `00:9212` | `5B 80 01` | encoded | `01:805B` | `00:9211` | JSL to the listed service. |
| `00:921D` | `62 81` | `00` | `00:8162` | `00:921C` | JSR to the listed service. |
| `00:9222` | `7A B4` | `00` | `00:B47A` | `00:9221` | JSR to the listed service. |
| `00:9225` | `62 81` | `00` | `00:8162` | `00:9224` | JSR to the listed service. |
| `00:922A` | `7A B4` | `00` | `00:B47A` | `00:9229` | JSR to the listed service. |
| `00:922D` | `62 81` | `00` | `00:8162` | `00:922C` | JSR to the listed service. |
| `00:9232` | `7A B4` | `00` | `00:B47A` | `00:9231` | JSR to the listed service. |
| `00:9235` | `62 81` | `00` | `00:8162` | `00:9234` | JSR to the listed service. |
| `00:924B` | `64 95` | `00` | `00:9564` | `00:924A` | JSR to the listed service. |
| `00:9252` | `5C 91` | `00` | `00:915C` | `00:9251` | JMP to the listed service. |
| `00:927A` | `7B E9 00` | encoded | `00:E97B` | `00:9279` | JSL to the listed service. |
| `00:9284` | `50 FC 07` | encoded | `07:FC50` | `00:9283` | JSL to the listed service. |
| `00:92BC` | `57 D9` | `00` | `00:D957` | `00:92BB` | JSR to the listed service. |
| `00:92BF` | `59 DD` | `00` | `00:DD59` | `00:92BE` | JMP to the listed service. |
| `00:92ED` | `7B 86` | `00` | `00:867B` | `00:92EC` | JSR to the listed service. |
| `00:931D` | `7A B4` | `00` | `00:B47A` | `00:931C` | JSR to the listed service. |
| `00:9320` | `62 81` | `00` | `00:8162` | `00:931F` | JSR to the listed service. |
| `00:9328` | `5B 80 01` | encoded | `01:805B` | `00:9327` | JSL to the listed service. |
| `00:932F` | `5B 80 01` | encoded | `01:805B` | `00:932E` | JSL to the listed service. |
| `00:937B` | `7B E9 00` | encoded | `00:E97B` | `00:937A` | JSL to the listed service. |
| `00:9398` | `7B 86` | `00` | `00:867B` | `00:9397` | JSR to the listed service. |
| `00:93EB` | `00 80 04` | encoded | `04:8000` | `00:93EA` | JSL to the listed service. |
| `00:93EF` | `64 95` | `00` | `00:9564` | `00:93EE` | JSR to the listed service. |
| `00:93FA` | `5B 80 01` | encoded | `01:805B` | `00:93F9` | JSL to the listed service. |
| `00:9434` | `6E 81` | `00` | `00:816E` | `00:9433` | JSR to the listed service. |
| `00:9448` | `E0 B1` | `00` | `00:B1E0` | `00:9447` | JSR to the listed service. |
| `00:9478` | `57 D9` | `00` | `00:D957` | `00:9477` | JSR to the listed service. |
| `00:94A7` | `ED 95` | `00` | `00:95ED` | `00:94A6` | JSR to the listed service. |
| `00:94AA` | `AB FC 07` | encoded | `07:FCAB` | `00:94A9` | JSL to the listed service. |
| `00:94AE` | `CF FC 07` | encoded | `07:FCCF` | `00:94AD` | JSL to the listed service. |
| `00:94B2` | `0D FD 07` | encoded | `07:FD0D` | `00:94B1` | JSL to the listed service. |
| `00:94C3` | `ED 95` | `00` | `00:95ED` | `00:94C2` | JSR to the listed service. |
| `00:94C6` | `CF FC 07` | encoded | `07:FCCF` | `00:94C5` | JSL to the listed service. |
| `00:94CA` | `0D FD 07` | encoded | `07:FD0D` | `00:94C9` | JSL to the listed service. |
| `00:94E9` | `57 D9` | `00` | `00:D957` | `00:94E8` | JSR to the listed service. |
| `00:94EC` | `59 DD` | `00` | `00:DD59` | `00:94EB` | JMP to the listed service. |
| `00:94EF` | `ED 95` | `00` | `00:95ED` | `00:94EE` | JSR to the listed service. |
| `00:9518` | `ED 95` | `00` | `00:95ED` | `00:9517` | JSR to the listed service. |
| `00:9562` | `2B A5` | `00` | `00:A52B` | `00:9561` | JMP to the listed service. |
| `00:9568` | `34 D0 04` | encoded | `04:D034` | `00:9567` | JSL to the listed service. |
| `00:9601` | `35 BE 04` | encoded | `04:BE35` | `00:9600` | JSL to the listed service. |
| `00:966B` | `00 80 01` | encoded | `01:8000` | `00:966A` | JSL to the listed service. |
| `00:966F` | `62 81` | `00` | `00:8162` | `00:966E` | JSR to the listed service. |
| `00:968E` | `62 81` | `00` | `00:8162` | `00:968D` | JSR to the listed service. |
| `00:969A` | `8D 86 00` | encoded | `00:868D` | `00:9699` | JSL to the listed service. |
| `00:96B5` | `62 81` | `00` | `00:8162` | `00:96B4` | JSR to the listed service. |
| `00:96BD` | `5A 81` | `00` | `00:815A` | `00:96BC` | JMP to the listed service. |
| `00:96DC` | `62 81` | `00` | `00:8162` | `00:96DB` | JSR to the listed service. |
| `00:96F4` | `5A 81` | `00` | `00:815A` | `00:96F3` | JMP to the listed service. |
| `07:FC59` | `65 FC` | `07` | `07:FC65` | `07:FC58` | JSR to the listed service. |
| `07:FC66` | `59 D8 02` | encoded | `02:D859` | `07:FC65` | JSL to the listed service. |
| `07:FCAE` | `35 BE 04` | encoded | `04:BE35` | `07:FCAD` | JSL to the listed service. |
| `07:FCBC` | `35 BE 04` | encoded | `04:BE35` | `07:FCBB` | JSL to the listed service. |
| `07:FCD2` | `35 BE 04` | encoded | `04:BE35` | `07:FCD1` | JSL to the listed service. |
| `07:FCE4` | `35 BE 04` | encoded | `04:BE35` | `07:FCE3` | JSL to the listed service. |
| `07:FD03` | `AE D6 04` | encoded | `04:D6AE` | `07:FD02` | JSL to the listed service. |
| `07:FD09` | `00 80 01` | encoded | `01:8000` | `07:FD08` | JSL to the listed service. |
| `07:FD17` | `35 BE 04` | encoded | `04:BE35` | `07:FD16` | JSL to the listed service. |
| `07:FD1D` | `61 FD` | `07` | `07:FD61` | `07:FD1C` | JSR to the listed service. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:D0BC` | `0350BC` | `07:FC88`, `07:FC73` | 8 | 3 | 2 + 1 | 24 | DBR $06. A word covers displacement bytes zero and one. The earlier byte load reads the variant. $07:FC95 also reads bytes one and two, discarding the upper half. The two-word union ends at the same byte as the variant. Y takes the eight offsets 0, 3, …, 21. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:9115

Use the outer script and return to its long caller.

```asm
; Source    M   X   Instruction       Interpretation
00:9115   8   8   LDX $3A           ; Read the byte displacement in $3A. Do not scale it again.
00:9117   8   8   JSR ($911B,X)     ; Call the word selected in bank zero and push a short return.
00:911A   8   8   RTL               ; The selected step returned by RTS or a tail with the same convention.
```

### 00:91D2

The same delay worker is used three times.

```asm
; Source    M   X   Instruction       Interpretation
00:91D2   8   8   DEC $D9           ; Decrement a byte. From zero this takes 256 visits to reach zero again.
00:91D4   8   8   BNE $00:91DA      ; Branch on the new value. The state of $3B never affects this wait.
00:91D6   8   8   INC $3A           ; Advance the outer byte displacement by two.
00:91D8   8   8   INC $3A
00:91DA   8   8   RTS
```

### 00:91F2

Dispatch checkpoint six using the unchanged substep.

```asm
; Source    M   X   Instruction       Interpretation
00:91F2   8   8   LDX $3B           ; Dispatch checkpoint six using the unchanged substep.
00:91F4   8   8   JMP ($91F7,X)     ; Indirect short jump in the program bank. Preserve the caller's short return.
```

### 00:9205

Prepare the scrolling panel and chain into the paired channel setup.

```asm
; Source    M   X   Instruction       Interpretation
00:9205   8   8   REP #$10          ; Switch only the index registers to words.
00:9207   8  16   LDY #$01C4        ; Use selectors $01C4 then $011C with the long service.
00:920A   8  16   JSL $01805B
00:920E   8  16   LDY #$011C
00:9211   8  16   JSL $01805B
00:9215   8  16   SEP #$10          ; Restore byte Y before the group offsets.
00:9217   8   8   LDA #$01
00:9219   8   8   TSB $00A3         ; Merge bit zero into the pending byte.
00:921C   8   8   JSR $8162         ; Yield once before the first group.
00:921F   8   8   LDY #$50          ; Group $50. Each group call below has a separate yield.
00:9221   8   8   JSR $B47A
00:9224   8   8   JSR $8162
00:9227   8   8   LDY #$38          ; Group $38.
00:9229   8   8   JSR $B47A
00:922C   8   8   JSR $8162
00:922F   8   8   LDY #$C8          ; Group $C8.
00:9231   8   8   JSR $B47A
00:9234   8   8   JSR $8162
00:9237   8   8   REP #$20          ; Store full coordinates.
00:9239  16   8   LDA #$0100
00:923C  16   8   STA $B5           ; Seed horizontal coordinate $0100.
00:923E  16   8   LDA #$0018
00:9241  16   8   STA $B7           ; Seed the companion value 24.
00:9243  16   8   LDA #$FFE0
00:9246  16   8   STA $BB           ; Set the other word to −32.
00:9248  16   8   SEP #$20
00:924A   8   8   JSR $9564         ; Reset the scene actor field and write four after the long call.
00:924D   8   8   INC $3B           ; Advance immediately before issuing the channel setup.
00:924F   8   8   INC $3B
00:9251   8   8   JMP $915C         ; The routines at $9571 and $95BD execute in that order.
```

### 00:926B

Run the 48-visit wait, then attempt the eight allocations.

```asm
; Source    M   X   Instruction       Interpretation
00:926B   8   8   DEC $D8           ; The preceding step wrote $30 and posted the transition.
00:926D   8   8   BNE $00:928B      ; Nothing else changes in this body on the first 47 admitted calls.
00:926F   8   8   LDA #$04
00:9271   8   8   STA $D8           ; Replace the elapsed timer with four.
00:9273   8   8   LDA #$80
00:9275   8   8   STA $D9           ; Install 128 for the later fade.
00:9277   8   8   LDA #$19
00:9279   8   8   JSL $00E97B       ; External request. Its effects are held outside the timing probe.
00:927D   8   8   INC $1F2B
00:9280   8   8   INC $1F55         ; Increment the flag whose address is passed to the new slots.
00:9283   8   8   JSL $07FC50       ; Return after all eight attempts, including failed admissions.
00:9287   8   8   INC $3B           ; Advance even on complete allocation failure.
00:9289   8   8   INC $3B
00:928B   8   8   RTS
```

### 00:928C

Stage three channel values and sample the external signal after the optional motion.

```asm
; Source    M   X   Instruction       Interpretation
00:928C   8   8   LDA $09CB         ; Stage three channel values and sample the external signal after the optional motion.
00:928F   8   8   AND #$07          ; Only multiples of eight pass this clock test.
00:9291   8   8   BNE $00:92A4
00:9293   8   8   LDA $CB
00:9295   8   8   BEQ $00:92A4      ; The first channel protects the whole decrement.
00:9297   8   8   DEC $CB
00:9299   8   8   DEC $CC
00:929B   8   8   DEC $CD
00:929D   8   8   REP #$20          ; The increment applies to words, with natural wrap.
00:929F  16   8   INC $BB
00:92A1  16   8   INC $1E60         ; Advance the second vertical word in lockstep.
00:92A4  16   8   SEP #$20          ; Restore byte width even on either bypass.
00:92A6   8   8   LDA $1F50
00:92A9   8   8   BEQ $00:92BB      ; A zero signal still runs the two common services.
00:92AB   8   8   LDA #$01
00:92AD   8   8   STA $CA
00:92AF   8   8   LDA #$1F          ; Reset all three channels to 31, replacing any decrement earlier on this visit.
00:92B1   8   8   STA $CB
00:92B3   8   8   STA $CC
00:92B5   8   8   STA $CD
00:92B7   8   8   INC $3B           ; Advance to the independent parity gate.
00:92B9   8   8   INC $3B
00:92BB   8   8   JSR $D957
00:92BE   8   8   JMP $DD59         ; Tail into $DD59. The isolated tests stop at its boundary.
```

### 00:92C1

Wait for the same signal and use only even ticks.

```asm
; Source    M   X   Instruction       Interpretation
00:92C1   8   8   LDA $1F50         ; Wait for the same signal and use only even ticks.
00:92C4   8   8   BEQ $00:92DB      ; With no signal the horizontal high byte survives.
00:92C6   8   8   STZ $B6           ; Clear the high byte before the clock test, even on an odd tick.
00:92C8   8   8   LDA $09CB
00:92CB   8   8   AND #$01
00:92CD   8   8   BNE $00:92DB
00:92CF   8   8   DEC $CB           ; Decrement each channel independently in byte width.
00:92D1   8   8   DEC $CC
00:92D3   8   8   DEC $CD
00:92D5   8   8   BNE $00:92DB      ; Only the third result determines whether to advance.
00:92D7   8   8   INC $3B
00:92D9   8   8   INC $3B
00:92DB   8   8   RTS
```

### 00:92DC

Clear this gate only when the task at $0060 is idle.

```asm
; Source    M   X   Instruction       Interpretation
00:92DC   8   8   LDA $0060         ; Clear this gate only when the task at $0060 is idle.
00:92DF   8   8   BNE $00:92E5      ; The task posted to $0070 may still be active.
00:92E1   8   8   INC $3B
00:92E3   8   8   INC $3B
00:92E5   8   8   RTS
```

### 00:92E6

Count down from 128 through the falling request to the next delay.

```asm
; Source    M   X   Instruction       Interpretation
00:92E6   8   8   LDA $D9           ; Count down from 128 through the falling request to the next delay.
00:92E8   8   8   CMP #$20          ; Test the incoming count, before the decrement.
00:92EA   8   8   BNE $00:92EF
00:92EC   8   8   JSR $867B         ; Post $8687 to task offset $40 once per downward crossing of 32.
00:92EF   8   8   DEC $D9
00:92F1   8   8   BNE $00:9302      ; Keep the old state and substep while any ticks remain.
00:92F3   8   8   LDA #$60
00:92F5   8   8   STA $D9           ; The shared wait starts at 96.
00:92F7   8   8   LDA #$80
00:92F9   8   8   STA $1F36         ; Set bit seven by replacing the whole byte.
00:92FC   8   8   INC $3A           ; Advance the state by two.
00:92FE   8   8   INC $3A
00:9300   8   8   STZ $3B           ; Clear only the substep.
00:9302   8   8   RTS
```

### 00:931A

Complete the three-group panel after the first two yields.

```asm
; Source    M   X   Instruction       Interpretation
00:931A   8   8   LDY #$B6          ; The prior offsets were $B8 and $B4. The final one is $B6.
00:931C   8   8   JSR $B47A
00:931F   8   8   JSR $8162         ; There is a separate third yield before the index width changes.
00:9322   8   8   REP #$10
00:9324   8  16   LDY #$0174        ; The first selector here is $0174, unlike $01C4 at $9207.
00:9327   8  16   JSL $01805B
00:932B   8  16   LDY #$011C        ; Both panels share $011C as the second selector.
00:932E   8  16   JSL $01805B
00:9332   8  16   SEP #$10          ; Return to byte indices before $9334.
```

### 00:935B

Move the horizontal shadow even while a substep waits.

```asm
; Source    M   X   Instruction       Interpretation
00:935B   8   8   REP #$20          ; Move the horizontal shadow even while a substep waits.
00:935D  16   8   LDA $00B9         ; Read the full horizontal word.
00:9360  16   8   SEC               ; Start subtraction without borrow.
00:9361  16   8   SBC #$0008        ; Subtract eight with 16-bit wrap.
00:9364  16   8   STA $00B9
00:9367  16   8   SEP #$20          ; Use byte dispatch state again.
00:9369   8   8   LDX $3B
00:936B   8   8   JMP ($936E,X)     ; Select a same-bank tail.
```

### 00:9374

Start a request on the last of 48 visits.

```asm
; Source    M   X   Instruction       Interpretation
00:9374   8   8   DEC $D8           ; Start a request on the last of 48 visits.
00:9376   8   8   BNE $00:9382      ; Use the new timer value.
00:9378   8   8   LDA #$22
00:937A   8   8   JSL $00E97B       ; Keep the external request outside the test.
00:937E   8   8   LDA #$02
00:9380   8   8   STA $3B           ; Select substep two.
00:9382   8   8   RTS
```

### 00:9383

Poll the independent task after moving.

```asm
; Source    M   X   Instruction       Interpretation
00:9383   8   8   LDA $0060         ; Poll the independent task after moving.
00:9386   8   8   BNE $00:9390      ; Leave both the substep and timer alone while busy.
00:9388   8   8   LDA #$C0
00:938A   8   8   STA $D9           ; Set 192 only on the idle observation.
00:938C   8   8   LDA #$04
00:938E   8   8   STA $3B
00:9390   8   8   RTS
```

### 00:9391

Post the falling task at 32 and give the next delay 32 ticks.

```asm
; Source    M   X   Instruction       Interpretation
00:9391   8   8   LDA $D9           ; Post the falling task at 32 and give the next delay 32 ticks.
00:9393   8   8   CMP #$20
00:9395   8   8   BNE $00:939A      ; A nonmatching count still decrements.
00:9397   8   8   JSR $867B         ; The same task request as at $92EC.
00:939A   8   8   DEC $D9
00:939C   8   8   BNE $00:93A8      ; Only zero can change the outer state.
00:939E   8   8   LDA #$20
00:93A0   8   8   STA $D9           ; Reload for offset $10.
00:93A2   8   8   INC $3A
00:93A4   8   8   INC $3A
00:93A6   8   8   STZ $3B           ; Make the next subdispatch start at zero.
00:93A8   8   8   RTS
```

### 00:93BD

Write the display request before the checkpoint-one load.

```asm
; Source    M   X   Instruction       Interpretation
00:93BD   8   8   LDA #$01          ; Write the display request before the checkpoint-one load.
00:93BF   8   8   STA $00C9         ; First control is one.
00:93C2   8   8   LDA #$A0
00:93C4   8   8   STA $00CA         ; Second control is $A0.
00:93C7   8   8   LDA #$10
00:93C9   8   8   STA $00CB         ; Request sixteen in each component before the later setup overwrites these bytes.
00:93CC   8   8   STA $00CC
00:93CF   8   8   STA $00CD
00:93D2   8   8   LDA #$FF
00:93D4   8   8   STA $26           ; Put $FF into the scratch byte.
00:93D6   8   8   LDA #$08
00:93D8   8   8   STA $1E           ; Eight precedes the call at $93DA.
```

### 00:93EA

Return to the caller after the long scene setup.

```asm
; Source    M   X   Instruction       Interpretation
00:93EA   8   8   JSL $048000       ; Return to the caller after the long scene setup.
00:93EE   8   8   JSR $9564         ; Clear the scene actor field and reissue the request.
00:93F1   8   8   INC $1F2A         ; Increment the independent byte as it stands.
00:93F4   8   8   REP #$10          ; Make Y wide for $011C only.
00:93F6   8  16   LDY #$011C
00:93F9   8  16   JSL $01805B
00:93FD   8  16   SEP #$10          ; Restore the index width.
00:93FF   8   8   RTS
```

### 00:9400

Dispatch the last panel using byte offsets.

```asm
; Source    M   X   Instruction       Interpretation
00:9400   8   8   LDX $3B           ; Dispatch the last panel using byte offsets.
00:9402   8   8   JMP ($9405,X)     ; Select one of eight words in bank zero.
```

### 00:9427

Branch around setup while the independent task is still active.

```asm
; Source    M   X   Instruction       Interpretation
00:9427   8   8   LDA $0060         ; Branch around setup while the independent task is still active.
00:942A   8   8   BNE $00:9477      ; A busy slot still runs the common processing at $9477.
00:942C   8   8   LDA #$04
00:942E   8   8   TSB $00A3         ; Merge bit two without clearing other bits.
00:9431   8   8   LDA #$08
00:9433   8   8   JSR $816E         ; Yield for eight by the scheduler interface.
00:9436   8   8   LDA #$40
00:9438   8   8   STA $D8           ; Seed the timer pair $FF40. Both bytes get cleared later at $949C and $949E.
00:943A   8   8   LDA #$FF
00:943C   8   8   STA $D9
00:943E   8   8   INC $3B           ; Select the expansion state.
00:9440   8   8   INC $3B
00:9442   8   8   LDA #$0A
00:9444   8   8   STA $1F18         ; Set the request index before the call.
00:9447   8   8   JSR $B1E0         ; The following $944A block sets vertical position $0480 and bounds 112 and 113.
```

### 00:9477

Process the busy and the admitted path through the same service.

```asm
; Source    M   X   Instruction       Interpretation
00:9477   8   8   JSR $D957         ; Process the busy and the admitted path through the same service.
00:947A   8   8   RTS               ; Return before the first expanding visit.
```

### 00:94A6

The cleared counter gives exactly 256 admissions, including the change of phase.

```asm
; Source    M   X   Instruction       Interpretation
00:94A6   8   8   JSR $95ED         ; Check the flash divider before any coordinate draws.
00:94A9   8   8   JSL $07FCAB       ; Generate the first coordinate pair. The closed gate can return M16.
00:94AD   8   8   JSL $07FCCF       ; Reassert word A before the second pair, regardless of the caller width.
00:94B1   8   8   JSL $07FD0D       ; Normalize to byte A and indices, then test the eight-tick request.
00:94B5   8   8   DEC $D9           ; The first admitted visit wraps zero to $FF.
00:94B7   8   8   BNE $00:94C0      ; Skip both the phase change and flag clear while nonzero.
00:94B9   8   8   INC $3B
00:94BB   8   8   INC $3B
00:94BD   8   8   STZ $1F55         ; Release the flag on the visit that reaches zero.
00:94C0   8   8   BRA $00:94E6      ; Run the same end services on both paths.
```

### 00:94C2

Subtract four while the sign bit of the comparison is clear.

```asm
; Source    M   X   Instruction       Interpretation
00:94C2   8   8   JSR $95ED         ; Subtract four while the sign bit of the comparison is clear.
00:94C5   8   8   JSL $07FCCF       ; Only the second coordinate generator runs in this phase.
00:94C9   8   8   JSL $07FD0D       ; Also call the eight-tick generator.
00:94CD   8   8   REP #$20
00:94CF  16   8   LDA $09E0
00:94D2  16   8   CMP #$0140        ; Compare the old coordinate with 320.
00:94D5  16   8   BMI $00:94E0      ; Test N alone. The synthetic $813F and $8140 probes distinguish this from an unsigned limit.
00:94D7  16   8   SEC
00:94D8  16   8   SBC #$0004        ; Equality still subtracts four, leaving 316 on the aligned route.
00:94DB  16   8   STA $09E0
00:94DE  16   8   BRA $00:94E6      ; End this visit with a word accumulator.
```

### 00:94E0

Advance on a negative result.

```asm
; Source    M   X   Instruction       Interpretation
00:94E0  16   8   SEP #$20          ; On the next admitted visit the negative result selects the next phase.
00:94E2   8   8   INC $3B
00:94E4   8   8   INC $3B
```

### 00:94E6

Normalize the accumulator for common processing.

```asm
; Source    M   X   Instruction       Interpretation
00:94E6   8   8   SEP #$20          ; Normalize the accumulator for common processing.
00:94E8   8   8   JSR $D957         ; Process before the tail call.
00:94EB   8   8   JMP $DD59         ; The tests stop before the object service, with no pending short call in the inner dispatch.
```

### 00:94EE

Begin contraction with the same flash logic. The actor requests at $94F1 and $94F5 follow.

```asm
; Source    M   X   Instruction       Interpretation
00:94EE   8   8   JSR $95ED         ; Begin contraction with the same flash logic. The actor requests at $94F1 and $94F5 follow.
```

### 00:9517

Run the flash logic before the two requests and final poll.

```asm
; Source    M   X   Instruction       Interpretation
00:9517   8   8   JSR $95ED         ; Run the flash logic before the two requests and final poll.
```

### 00:9522

Poll the independent task after both requests.

```asm
; Source    M   X   Instruction       Interpretation
00:9522   8   8   LDA $0060         ; Poll the independent task after both requests.
00:9525   8   8   BNE $00:94E6      ; A busy slot returns through the common path. The idle arm seeds 240 and posts $8687.
```

### 00:9532

Retire the panel after 240 more admissions.

```asm
; Source    M   X   Instruction       Interpretation
00:9532   8   8   DEC $D9           ; Retire the panel after 240 more admissions.
00:9534   8   8   BNE $00:953C      ; The decrement happens before the test.
00:9536   8   8   INC $3A           ; Advance the main table by two.
00:9538   8   8   INC $3A
00:953A   8   8   STZ $3B           ; Clear the substep on the last admission.
00:953C   8   8   RTS
```

### 00:954C

Clear both controls and the channel triple on exit.

```asm
; Source    M   X   Instruction       Interpretation
00:954C   8   8   STZ $00C9         ; Clear both controls and the channel triple on exit.
00:954F   8   8   STZ $00CA
00:9552   8   8   STZ $00CB
00:9555   8   8   STZ $00CC
00:9558   8   8   STZ $00CD
00:955B   8   8   LDA #$04          ; Set the parent phase to four.
00:955D   8   8   STA $39
00:955F   8   8   STZ $3A           ; Clear the outer script index.
00:9561   8   8   JMP $A52B         ; Continue with the common reset. The isolated test stops at its entry.
```

### 00:9564

Use the same scene helper before two different panels.

```asm
; Source    M   X   Instruction       Interpretation
00:9564   8   8   STZ $09E6         ; Clear a byte in the fixed actor area.
00:9567   8   8   JSL $04D034
00:956B   8   8   LDA #$04          ; The value four is written after the long call.
00:956D   8   8   STA $1F22
00:9570   8   8   RTS
```

### 00:95ED

Decrement the flash channels without consuming the delay or a draw.

```asm
; Source    M   X   Instruction       Interpretation
00:95ED   8   8   LDA $CB           ; Decrement the flash channels without consuming the delay or a draw.
00:95EF   8   8   BEQ $00:95FC      ; Only an already idle first component can visit the delay.
00:95F1   8   8   DEC $CB
00:95F3   8   8   LDA $CC           ; The second component protects both remaining decrements.
00:95F5   8   8   BEQ $00:95FB
00:95F7   8   8   DEC $CC
00:95F9   8   8   DEC $CD           ; The third can wrap when the second was nonzero.
00:95FB   8   8   RTS
```

### 00:95FC

Select a new delay when the entry byte is zero.

```asm
; Source    M   X   Instruction       Interpretation
00:95FC   8   8   LDA $D8           ; Select a new delay when the entry byte is zero.
00:95FE   8   8   BNE $00:960A      ; Count down only when the delay was already present.
00:9600   8   8   JSL $04BE35       ; Advance the same generator used by the following effects.
00:9604   8   8   AND #$1F          ; Select the low five bits.
00:9606   8   8   STA $D8
00:9608   8   8   BRA $00:95FB      ; A zero draw is retried on a later visit, with no immediate flash.
```

### 00:960A

Publish the flash only when the stored nonzero delay expires.

```asm
; Source    M   X   Instruction       Interpretation
00:960A   8   8   DEC $D8           ; Publish the flash only when the stored nonzero delay expires.
00:960C   8   8   BNE $00:95FB      ; The first decrement that reaches zero reloads all three bytes.
00:960E   8   8   LDA #$0A
00:9610   8   8   STA $CB           ; Ten long ticks.
00:9612   8   8   LDA #$02
00:9614   8   8   STA $CC           ; Two short ticks in both remaining components.
00:9616   8   8   STA $CD
00:9618   8   8   RTS
```

### 00:9668

An independent posted task ramps up three bytes together.

```asm
; Source    M   X   Instruction       Interpretation
00:9668   8   8   LDA #$1D          ; An independent posted task ramps up three bytes together.
00:966A   8   8   JSL $018000       ; Issue the selector before the first suspension.
00:966E   8   8   JSR $8162         ; The task resumes here before the channel reset.
00:9671   8   8   LDA #$E0
00:9673   8   8   STZ $00CB         ; Clear all three components.
00:9676   8   8   STZ $00CC
00:9679   8   8   STZ $00CD
00:967C   8   8   LDA #$3F
00:967E   8   8   STA $00CA         ; Write the control pair $3F00 in two separate byte stores.
00:9681   8   8   STZ $00C9
00:9684   8   8   INC $00CB         ; Increment all three bytes before each yield.
00:9687   8   8   INC $00CC
00:968A   8   8   INC $00CD
00:968D   8   8   JSR $8162         ; Wait with values one through 31 inclusive.
00:9690   8   8   LDA $00CB         ; Check the first component after returning.
00:9693   8   8   CMP #$1F
00:9695   8   8   BNE $00:9684
00:9697   8   8   LDA #$01
00:9699   8   8   JSL $00868D       ; After this call the $904C worker at $969D adds another yield before the 31-count delay.
```

### 00:96AB

Resume after the explicit wait and ramp down to zero.

```asm
; Source    M   X   Instruction       Interpretation
00:96AB   8   8   DEC $00CB         ; Use three byte decrements.
00:96AE   8   8   DEC $00CC
00:96B1   8   8   DEC $00CD
00:96B4   8   8   JSR $8162         ; Suspend at 30 through zero inclusive.
00:96B7   8   8   LDA $00CB
00:96BA   8   8   BNE $00:96AB      ; Only the first channel controls the loop.
00:96BC   8   8   JMP $815A         ; Retire this task through the scheduler.
```

### 00:96D1

A separate worker samples a word and checks the saved copy after suspension.

```asm
; Source    M   X   Instruction       Interpretation
00:96D1   8   8   REP #$20          ; A separate worker samples a word and checks the saved copy after suspension.
00:96D3  16   8   LDA $00B5         ; Read the current word at $B5.
00:96D6  16   8   STA $00BD         ; Publish the comparison sample before yielding.
00:96D9  16   8   SEP #$20
00:96DB   8   8   JSR $8162         ; The source can change while this task is suspended.
00:96DE   8   8   LDA $00BD
00:96E1   8   8   BNE $00:96D1      ; A nonzero low byte always forces another visit.
00:96E3   8   8   LDA #$0F
00:96E5   8   8   LDX $1FAE
00:96E8   8   8   CPX #$08          ; Only index eight uses $0F00. All other tested values require $0300.
00:96EA   8   8   BEQ $00:96EE
00:96EC   8   8   LDA #$03
00:96EE   8   8   CMP $00BE         ; Compare high bytes only after the low-byte gate passed.
00:96F1   8   8   BNE $00:96D1
00:96F3   8   8   JMP $815A         ; Retire on equality, even if the source now differs.
```

### 07:FC50

Attempt all eight template records even when the first slot search fails.

```asm
; Source    M   X   Instruction       Interpretation
07:FC50   8   8   PHP               ; Save P for the short-count caller in bank zero.
07:FC51   8   8   SEP #$20
07:FC53   8   8   REP #$10          ; Widen the two index registers.
07:FC55   8  16   LDY #$0000
07:FC58   8  16   JSR $FC65         ; Probe the same 40-slot pool for every record.
07:FC5B   8  16   INY               ; Advance by three independently of the return flags.
07:FC5C   8  16   INY
07:FC5D   8  16   INY
07:FC5E   8  16   CPY #$0018        ; Stop after offsets $00 through $15.
07:FC61   8  16   BCC $07:FC58
07:FC63   8  16   PLP               ; Restore caller status.
```

### 07:FC64

Return to the script with the saved status.

```asm
; Source    M   X   Instruction       Interpretation
07:FC64   8   8   RTL               ; Return to the script with the saved status.
```

### 07:FC65

Create an effect only when the occupancy word was zero.

```asm
; Source    M   X   Instruction       Interpretation
07:FC65   8  16   JSL $02D859       ; $02:D859 scans $1818 through $1CF8 at stride $20. A nonzero high byte suffices to reject.
07:FC69   8  16   BNE $07:FCA8      ; On failure normalize M and return without writing a slot.
07:FC6B   8  16   INC $0000,X       ; Mark occupancy in the low byte.
07:FC6E   8  16   LDA #$10
07:FC70   8  16   STA $000A,X       ; Write effect kind $10.
07:FC73   8  16   LDA $D0BE,Y       ; Read the third byte in DBR $06.
07:FC76   8  16   STA $000B,X
07:FC79   8  16   LDA #$1E
07:FC7B   8  16   STA $0002,X       ; Write $1E to offset two.
07:FC7E   8  16   INC $0003,X       ; Increment the next byte. The test uses initially clear work fields.
07:FC81   8  16   LDA #$3F
07:FC83   8  16   STA $0011,X       ; Write $3F to offset $11.
07:FC86   8  16   REP #$20
07:FC88  16  16   LDA $D0BC,Y       ; Word read of horizontal and vertical bytes. Retain only the first.
07:FC8B  16  16   AND #$00FF
07:FC8E  16  16   CLC
07:FC8F  16  16   ADC $1E5D         ; Add with carry cleared, modulo 65536.
07:FC92  16  16   STA $0005,X
07:FC95  16  16   LDA $D0BD,Y       ; The next word overlaps the variant byte. Mask before the sum.
07:FC98  16  16   AND #$00FF
07:FC9B  16  16   CLC
07:FC9C  16  16   ADC $1E60         ; Add the unsigned vertical displacement.
07:FC9F  16  16   STA $0008,X
07:FCA2  16  16   LDA #$1F55
07:FCA5  16  16   STA $000C,X       ; Copy the address of $1F55 into the slot.
07:FCA8  16  16   SEP #$20          ; Return with a byte accumulator and word indices.
07:FCAA   8  16   RTS
```

### 07:FCAB

Generate a lower strip position before testing the request clock.

```asm
; Source    M   X   Instruction       Interpretation
07:FCAB   8   8   REP #$20          ; Generate a lower strip position before testing the request clock.
07:FCAD  16   8   JSL $04BE35       ; First draw supplies an unsigned horizontal offset.
07:FCB1  16   8   AND #$00FF
07:FCB4  16   8   CLC
07:FCB5  16   8   ADC $1E5D
07:FCB8  16   8   STA $0000         ; Store the horizontal word in scratch.
07:FCBB  16   8   JSL $04BE35       ; Second draw contributes the low four bits to Y.
07:FCBF  16   8   AND #$000F
07:FCC2  16   8   CLC
07:FCC3  16   8   ADC $1E60
07:FCC6  16   8   CLC
07:FCC7  16   8   ADC #$00C0        ; Add 192 independently, with carry cleared.
07:FCCA  16   8   STA $0002
07:FCCD  16   8   BRA $07:FCF1      ; Use the common request test.
```

### 07:FCCF

Generate the side position and enter the shared clock test.

```asm
; Source    M   X   Instruction       Interpretation
07:FCCF   8   8   REP #$20          ; Force word A even when $FCAB returned with M8.
07:FCD1  16   8   JSL $04BE35
07:FCD5  16   8   AND #$003F        ; Retain six random bits.
07:FCD8  16   8   CLC
07:FCD9  16   8   ADC $1E5D
07:FCDC  16   8   CLC
07:FCDD  16   8   ADC #$00B0        ; Add 176 after the horizontal base.
07:FCE0  16   8   STA $0000
07:FCE3  16   8   JSL $04BE35
07:FCE7  16   8   AND #$00FF        ; The second draw contributes a full unsigned byte to Y.
07:FCEA  16   8   CLC
07:FCEB  16   8   ADC $1E60
07:FCEE  16   8   STA $0002
07:FCF1  16   8   LDA $09CB         ; Also entered directly from $FCCD after the other two draws.
07:FCF4  16   8   AND #$000F        ; Use only bits 0 through 3 of the tick word.
07:FCF7  16   8   BEQ $07:FCFA
07:FCF9  16   8   RTL               ; The closed gate returns with a word accumulator.
```

### 07:FCFA

Issue a coordinate request every sixteenth tick.

```asm
; Source    M   X   Instruction       Interpretation
07:FCFA  16   8   LDA #$0508        ; Issue a coordinate request every sixteenth tick.
07:FCFD  16   8   STA $0004         ; Supply parameter word $0508.
07:FD00  16   8   SEP #$20          ; The admitted return uses a byte accumulator.
07:FD02   8   8   JSL $04D6AE       ; The called service can consume a slot before $FD0D.
07:FD06   8   8   LDA #$23
07:FD08   8   8   JSL $018000       ; Forward the separate request after the attempt.
07:FD0C   8   8   RTL
```

### 07:FD0D

Use the eight-tick test after normalizing both widths.

```asm
; Source    M   X   Instruction       Interpretation
07:FD0D   8   8   SEP #$30          ; Both exits from the preceding coordinate routine can enter here.
07:FD0F   8   8   LDA $09CB
07:FD12   8   8   AND #$07
07:FD14   8   8   BNE $07:FD1F      ; No draw by this service with a nonzero remainder.
07:FD16   8   8   JSL $04BE35       ; Advance once before testing capacity.
07:FD1A   8   8   AND #$01
07:FD1C   8   8   JSR $FD61         ; The slot helper advances once more only when its search succeeds.
07:FD1F   8   8   RTL
```

## Sources

- `docs/parity/native-code/x3/x3-additional-checkpoints-00.md`
- `docs/parity/native-code/x3/x3-shared-009571.md`
- `docs/parity/native-code/x3/x3-shared-0095dc.md`
- `docs/parity/native-code/x3/x3-shared-009619.md`
- `docs/parity/native-code/x3/x3-shared-008669.md`
- `docs/parity/native-code/x3/x3-shared-07fd20.md`
- `docs/parity/native-code/x3/x3-shared-009043.md`
- `tools/parity/test_x3_scripted_windows.py`
- `XSharp/Engine/Demos/X3StageOpening.cs`

## Open questions

- For a bounded timing test start at offset $12 with a clean low WRAM mirror and observe the checkpoint request. Count the first offset $14 visit as zero. Keep $0060 and the external tick zero and stop each processing tail before $00:DD59. The transitions occur on visits 0, 1, 46, 302, 512, 555, 556 and 796. The two vertical stopping rules differ. A coordinate equal to 320 still moves down numerically to 316. The lower window edge reaches 159 on 554, then changes phase on 555 without another rebuild. The final 240 visits start after the falling request. A busy descriptor at $0060 delays the initial setup or the falling request. This is a count of visits, independent of wall time and scheduler latency.
- For a second control enter substep six with a delay of six at $D8 and generator word $1234. Tick 16 always uses four coordinate draws and one selection draw. The first two slot requests can use all remaining space before the last helper. Two free slots leave $39EC after five draws. Three free slots leave $AD99 after six. Tick eight skips the first two requests yet keeps their draws. Tick seven uses just the four coordinate draws. The eight-template producer at $07:FC50 (file $03FC50) is independent of that gate. All 14 test methods on the pinned image reach the 391 instruction starts in this note collectively.
- Use python -B tools/parity/test_x3_scripted_windows.py --complete for all common $D957 visits on the final route. The short run retains one real pass per admitted substep and samples the same transition counts. Calls to $E97B, scheduler waits, map requests and selected setup services are external boundaries in these tests. The program does not advance interrupt time or render a scene.
- The earlier $08 path uses supplied signal changes at $1F50. The channel and status probes are independent states. A capture through all panels would be needed to place the pauses, ordinary tick sequence and object pressure on one timeline.
- X3StageOpening in XSharp models the READY overlay from a remaining count. Its phase values alone cannot identify this outer script, the separate task at $0060 or the allocator sequence. A divergence of the full engine on these panels has not been measured.
- The selectors, coordinates and descriptors here are for the X3 USA image only. No corresponding X1 or X2 scheduler entry was used as a timing oracle.

# X2 — Crash Roader wall kicks, dust and fragment attempts

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. Type 3 ID $65 selects the Crash Roader controller. Eighteen source placements were checked, eleven in stage 7 and seven in stage 9, all with parameter zero. The fourth main entry only reapplies saved flags and submits the body. Normal drive requests dust every fourth global tick, even without floor contact, while wall contact requests a different offset immediately. The four fragment attempts proceed in descending order even after an allocation failure. The failure branch skips the current record's writes but still decrements the counter and retries while nonnegative. This corrects the earlier review's stopping rule. Program-bank jump tables and DB-relative data accesses are distinguished below. DB $06 is the normal data-bank assumption from startup and the checked profiles.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Enemy slot | +$01 | 1 | Even routine byte. 0 initialization, 2 active, 4 death or cull, 6 submission only. | `2A:DD32`, `00:DA24`, `2A:DDAC`, `2A:DDB3` |
| Enemy slot | +$02 | 1 | Active offsets 0, 2, 4, 6 select drive, flight, landing, restart. Routine 4 reuses offsets 0, 2, 4. | `2A:DD8D`, `2A:DE27`, `2A:DE59`, `2A:DE69`, `2A:DE7A` |
| Enemy slot | +$0A | 1 | Native actor ID $65 selects directory offset $CA and profile index $C8. | `00:D221`, `00:DA2A` |
| Enemy slot | +$0C | 2 | Optional pointer to a bank $7E row whose status is cleared during retirement. | `00:DB4F`, `00:DB58` |
| Enemy slot | +$0F | 1 | Animation bit 7 advances each recovery state on its next test. | `2A:DE5C`, `2A:DE6C` |
| Enemy slot | +$11 | 1 | Bit 6 selects horizontal acceleration and dust offsets. Bits 1..3 are cleared after a positive weapon result. | `2A:DD8B`, `2A:DD9C`, `2A:DDC0`, `2A:DE3C` |
| Enemy slot | +$1A | 2 | Signed 8.8 X velocity. Drive moves before clamping stored speed to 640 subpixels in its expected direction. | `2A:DDCD`, `2A:DDD1`, `2A:DDE2`, `2A:DE21` |
| Enemy slot | +$1C | 2 | Signed 8.8 upward velocity. The sign is read from its high byte at +$1D. | `2A:DE1F`, `2A:DE2A`, `2A:DE32`, `2A:DE48` |
| Enemy slot | +$1E | 1 | Gravity of 64 subpixels per update squared. | `2A:DD70` |
| Enemy slot | +$1F | 1 | Horizontal acceleration magnitude 16 subpixels per update squared. | `2A:DD6C` |
| Enemy slot | +$20 | 2 | Box reference $DC13 in the assumed data bank $06. | `2A:DD62` |
| Enemy slot | +$26 | 1 | Contact damage byte initialized to two. | `2A:DD51` |
| Enemy slot | +$27 | 1 | Interaction bits initially $07. | `2A:DD4D` |
| Enemy slot | +$28 | 1 | Response row one overrides the common initializer. | `00:DA28`, `2A:DD49` |
| Enemy slot | +$2B | 1 | Bits 0..1 wall, bit 2 floor, bit 3 ceiling. Wall bits take priority during drive. | `2A:DDEA`, `2A:DDEC`, `2A:DDF0`, `2A:DE4C` |
| Enemy slot | +$33 | 1 | Saved dynamic flags ORed into live flags by active and submission-only paths. | `2A:DD55`, `2A:DD89`, `2A:DEDD` |
| Enemy slot | +$35 | 1 | Signed descending attempt counter. Starts at three and reaches $FF after four visits. | `2A:DE87`, `2A:DEA8`, `2A:DECE`, `2A:DED0` |
| Enemy slot | +$37 | 1 | Reused as jump sign history or dust index 0 through 3. | `2A:DE2C`, `2A:DE34`, `2A:DEE9`, `2A:DF0B` |
| Global WRAM | $09CC | 1 | Ordinary dust is eligible when both low tick bits are zero. | `2A:DDF8`, `2A:DDFB` |
| ROM under DB $06 | $DC1D | 16 | Four signed pixel pairs (dx,dy) at stride four. Ordinary left (+18,-12), ordinary right (-18,-12), wall left (-14,+6), wall right (+14,+6). | `2A:DF13`, `2A:DF1C` |
| Small pool | $1818 | 1280 | 40 records at stride $20, each tested for a zero leading word. Both child kinds use this pool. | `00:DA99`, `00:DA9C`, `00:DAA3`, `00:DAA7` |
| Small slot | +$0A | 1 | Dust ID $10 and debris ID $37 use the same dispatch table. | `2A:DEF6`, `2A:DEA5`, `00:D018` |
| Small slot | +$0B | 1 | Dust subtype $2B or fragment subtype $AB..$A8. Fragments replace this with ($slot - $1818) & $20 after launch. | `2A:DEFB`, `2A:DEAD`, `01:F085`, `01:F0BC`, `01:F0E8` |
| Small slot | +$0C | 2 | Optional bounce threshold cleared only in the fragment constructor reviewed here. | `2A:DEBF`, `01:F0F3` |
| Small slot | +$10 | 1 | Fragment age low bit is compared against slot parity after movement. | `01:F0B8`, `01:F10A`, `01:F127` |
| ROM under DB $06 | $EDD4 | 16 | Four selected fragment descriptors, four bytes each. Selectors 5..8 are used in descending order. | `01:F07C`, `01:F089`, `01:F0EB` |
| ROM under DB $06 | $EE38 | 16 | Eight signed 8.8 horizontal launch words, chosen by draw one masked with $0E. | `01:F0C9`, `01:F0CD` |
| ROM under DB $06 | $EE48 | 16 | Eight signed 8.8 upward launch words, chosen by a separate draw masked with $0E. | `01:F0D6`, `01:F0DA` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:D1CE` | `11 D2` | `00` | `00:D211` | `00:D1CD` | Update the active slot. |
| `00:FE4B` | `32 DD 2A` | encoded | `2A:DD32` | `00:FE4A` | Call the bank $2A controller. |
| `2A:DD40` | `22 DA 00` | encoded | `00:DA22` | `2A:DD3F` | The common initializer selects routine two and reads the slot profile. |
| `2A:DD5A` | `90 C6 08` | encoded | `08:C690` | `2A:DD59` | Set selector one. |
| `2A:DD78` | `13 D8 00` | encoded | `00:D813` | `2A:DD77` | The camera helper returns carry set outside its outer rectangle. |
| `2A:DD82` | `5C CB 08` | encoded | `08:CB5C` | `2A:DD81` | Sample the center before movement. |
| `2A:DD93` | `9A D7 08` | encoded | `08:D79A` | `2A:DD92` | Test weapon interaction after motion. |
| `2A:DD9F` | `52 D7 08` | encoded | `08:D752` | `2A:DD9E` | Run the contact helper. |
| `2A:DDA3` | `73 C6 08` | encoded | `08:C673` | `2A:DDA2` | Tick animation even after a state selected a new sequence. |
| `2A:DDA7` | `59 D8 00` | encoded | `00:D859` | `2A:DDA6` | Tail-call the draw-window helper. |
| `2A:DDC5` | `3A D9 00` | encoded | `00:D93A` | `2A:DDC4` | Subtract gravity, add acceleration and integrate before capping. |
| `2A:DDD6` | `19 D9 00` | encoded | `00:D919` | `2A:DDD5` | Integrate the accelerated negative velocity first. |
| `2A:DDE7` | `5E CD 08` | encoded | `08:CD5E` | `2A:DDE6` | Request terrain correction and contact bits. |
| `2A:DE08` | `E5 DE` | `2A` | `2A:DEE5` | `2A:DE07` | Tail-jump so the dust helper returns to the motion caller. |
| `2A:DE0D` | `90 C6 08` | encoded | `08:C690` | `2A:DE0C` | Select jump animation two. |
| `2A:DE18` | `E5 DE` | `2A` | `2A:DEE5` | `2A:DE17` | Request wall dust. Failure still reaches the velocity writes. |
| `2A:DE2F` | `8D D9 00` | encoded | `00:D98D` | `2A:DE2E` | Apply gravity and integrate. |
| `2A:DE3F` | `5E CD 08` | encoded | `08:CD5E` | `2A:DE3E` | Resolve terrain after direction selection. |
| `2A:DE54` | `90 C6 08` | encoded | `08:C690` | `2A:DE53` | Set selector three. |
| `2A:DE64` | `90 C6 08` | encoded | `08:C690` | `2A:DE63` | Set selector four. |
| `2A:DE74` | `90 C6 08` | encoded | `08:C690` | `2A:DE73` | Select sequence one. |
| `2A:DE8A` | `F0 E0 08` | encoded | `08:E0F0` | `2A:DE89` | Request the common explosion path. |
| `2A:DE90` | `F5 DF 08` | encoded | `08:DFF5` | `2A:DE8F` | Invoke the drop selector with zero. |
| `2A:DE9B` | `97 DA 00` | encoded | `00:DA97` | `2A:DE9A` | The first-free helper returns byte A and word X. |
| `2A:DEDA` | `4B DB 00` | encoded | `00:DB4B` | `2A:DED9` | The cull and completed burst converge on linked-row retirement. |
| `2A:DEE2` | `59 D8 00` | encoded | `00:D859` | `2A:DEE1` | Only run the common submission path. No body animation step here. |
| `2A:DEEC` | `97 DA 00` | encoded | `00:DA97` | `2A:DEEB` | Dust competes for the same small slots as fragments. |
| `00:F72C` | `C3 EA 03` | encoded | `03:EAC3` | `00:F72B` | Small ID $10 reaches a generic effect controller. |
| `03:EB00` | `90 C6 08` | encoded | `08:C690` | `03:EAFF` | Initialize the selector from the third byte. |
| `03:EB2D` | `5C DB 00` | encoded | `00:DB5C` | `03:EB2C` | A set flag retires this small record locally. |
| `03:EB31` | `73 C6 08` | encoded | `08:C673` | `03:EB30` | Advance animation once. |
| `03:EB35` | `59 D8 00` | encoded | `00:D859` | `03:EB34` | Submit without integrating velocity. |
| `00:F7EB` | `68 F0 01` | encoded | `01:F068` | `00:F7EA` | Small ID $37 reaches the parameterized fragment routine. |
| `01:F06D` | `F1 F0` | `01` | `01:F0F1` | `01:F06C` | An initialized child takes the independent flight path. |
| `01:F0C6` | `42 CB 08` | encoded | `08:CB42` | `01:F0C5` | First independent draw. |
| `01:F0D3` | `42 CB 08` | encoded | `08:CB42` | `01:F0D2` | Second independent draw. |
| `01:F0EE` | `90 C6 08` | encoded | `08:C690` | `01:F0ED` | Tail-call initialization without taking a flight step. |
| `01:F11C` | `5C DB 00` | encoded | `00:DB5C` | `01:F11B` | Use local cleanup without a camera-row release. |
| `01:F120` | `19 D9 00` | encoded | `00:D919` | `01:F11F` | Horizontal acceleration is zero, so only gravity changes velocity. |
| `01:F124` | `73 C6 08` | encoded | `08:C673` | `01:F123` | Advance the fragment before the parity gate. |
| `01:F135` | `59 D8 00` | encoded | `00:D859` | `01:F134` | Only opposite parities reach camera submission. |
| `00:D1F2` | `1B D2` | `00` | `00:D21B` | `00:D1F1` | Negative status dispatches without the coordinate backup. |
| `00:D1FB` | `34 D8 00` | encoded | `00:D834` | `00:D1FA` | Use the shared submission helper without running body code. |
| `00:FC58` | `4A FE` | `00` | `00:FE4A` | `00:D225` | Enemy $65. |
| `2A:DD37` | `3F DD` | `2A` | `2A:DD3F` | `2A:DD34` | Main initialization. |
| `2A:DD39` | `77 DD` | `2A` | `2A:DD77` | `2A:DD34` | Main active update. |
| `2A:DD3B` | `7A DE` | `2A` | `2A:DE7A` | `2A:DD34` | Death or cull. |
| `2A:DD3D` | `DD DE` | `2A` | `2A:DEDD` | `2A:DD34` | Submission only. |
| `2A:DDB8` | `C0 DD` | `2A` | `2A:DDC0` | `2A:DD8F` | Drive. |
| `2A:DDBA` | `2A DE` | `2A` | `2A:DE2A` | `2A:DD8F` | Flight. |
| `2A:DDBC` | `5C DE` | `2A` | `2A:DE5C` | `2A:DD8F` | Landing marker. |
| `2A:DDBE` | `6C DE` | `2A` | `2A:DE6C` | `2A:DD8F` | Restart marker. |
| `2A:DE7F` | `85 DE` | `2A` | `2A:DE85` | `2A:DE7C` | Explosion and drop setup. |
| `2A:DE81` | `98 DE` | `2A` | `2A:DE98` | `2A:DE7C` | Four fragment attempts. |
| `2A:DE83` | `D9 DE` | `2A` | `2A:DED9` | `2A:DE7C` | Linked release. |
| `00:F673` | `2B F7` | `00` | `00:F72B` | `00:D01C` | Dust $10. |
| `00:F6C1` | `EA F7` | `00` | `00:F7EA` | `00:D01C` | Fragment $37. |
| `03:EB08` | `28 EB` | `03` | `03:EB28` | `03:EB05` | Dust state zero. |
| `2A:DD60` | `13 DC` | `06` | `06:DC13` | `2A:DD5F` | Body box base. |
| `2A:DF14` | `1D DC` | `06` | `06:DC1D` | `2A:DF13` | Dust X base. |
| `2A:DF1D` | `1F DC` | `06` | `06:DC1F` | `2A:DF1C` | Dust Y base. |
| `01:F07D` | `34 ED` | `06` | `06:ED34` | `01:F07C` | Fragment descriptor base. |
| `01:F0CE` | `38 EE` | `06` | `06:EE38` | `01:F0CD` | Horizontal launch base. |
| `01:F0DB` | `48 EE` | `06` | `06:EE48` | `01:F0DA` | Upward launch base. |
| `03:EAD1` | `EF E7` | `06` | `06:E7EF` | `03:EAD0` | Dust descriptor base. |
| `00:DA30` | `4D A3` | `06` | `06:A34D` | `00:DA2F` | Actor profile base. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8036

Establish the ordinary data-bank convention at reset.

```asm
; Source    M   X   Instruction       Interpretation
00:8036  16  16   SEP #$30          ; Byte widths before the push.
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; DB becomes $06. JSL changes the program bank independently.
```

### 00:D1C1

Locate occupied enemy records in the regular pass.

```asm
; Source    M   X   Instruction       Interpretation
00:D1C1   8   8   REP #$20
00:D1C3  16   8   LDA #$0D18        ; First record $0D18.
00:D1C6  16   8   TCD               ; Set direct page to this record.
00:D1C7  16   8   SEP #$30          ; Dispatch with byte A and indexes.
00:D1C9   8   8   LDA $00
00:D1CB   8   8   BEQ $00:D1D0      ; Skip status zero.
00:D1CD   8   8   JSR $D211         ; Update the active slot.
00:D1D0   8   8   LDA $1F27         ; The listed path returns with byte indexes. Cleanup can return with word indexes, unused until the iterator restores both widths.
00:D1D3   8   8   BNE $00:D1FE      ; Alternate scheduling branches away from this ordinary loop.
00:D1D5   8   8   REP #$21
00:D1D7  16   8   TDC
00:D1D8  16   8   ADC #$0040        ; Advance by $40.
00:D1DB  16   8   CMP #$10D8
00:D1DE  16   8   BCC $00:D1C6      ; Stop before $10D8, giving 15 records.
00:D1E0  16   8   SEP #$30
00:D1E2   8   8   RTS
```

### 00:D211

Resolve the actor ID after saving the previous position.

```asm
; Source    M   X   Instruction       Interpretation
00:D211   8   8   REP #$20
00:D213  16   8   LDA $05
00:D215  16   8   STA $22           ; Save integer X.
00:D217  16   8   LDA $08
00:D219  16   8   STA $24           ; Save integer Y.
00:D21B  16   8   SEP #$20
00:D21D   8   8   LDA #$80
00:D21F   8   8   TRB $0E           ; Clear the submission bit.
00:D221   8   8   LDA $0A
00:D223   8   8   ASL A             ; Double ID $65 to byte index $CA.
00:D224   8   8   TAX
00:D225   8   8   JMP ($FB8E,X)     ; Read the program-bank word at $00:FC58.
```

### 00:FE4A

Bridge the enemy iterator to the actor.

```asm
; Source    M   X   Instruction       Interpretation
00:FE4A   8   8   JSL $2ADD32       ; Call the bank $2A controller.
00:FE4E   8   8   RTS               ; Return to the ordinary slot iterator.
```

### 2A:DD32

Dispatch on the main routine.

```asm
; Source    M   X   Instruction       Interpretation
2A:DD32   8   8   LDX $01           ; The routine byte already holds a word offset.
2A:DD34   8   8   JMP ($DD37,X)     ; Offsets 0, 2, 4 and 6 have distinct targets.
```

### 2A:DD3F

Initialize the chassis without taking a drive step.

```asm
; Source    M   X   Instruction       Interpretation
2A:DD3F   8   8   JSL $00DA22       ; The common initializer selects routine two and reads the slot profile.
2A:DD43   8   8   LDA #$04
2A:DD45   8   8   STA $12           ; Set queue selector four.
2A:DD47   8   8   LDA #$01
2A:DD49   8   8   STA $28           ; Response row one.
2A:DD4B   8   8   LDA #$07
2A:DD4D   8   8   STA $27           ; Write contact flags $07.
2A:DD4F   8   8   LDA #$02
2A:DD51   8   8   STA $26           ; Contact damage two.
2A:DD53   8   8   LDA $11
2A:DD55   8   8   STA $33           ; Save the full profile flag byte, including facing bit 6.
2A:DD57   8   8   LDA #$01
2A:DD59   8   8   JSL $08C690       ; Set selector one.
2A:DD5D   8   8   REP #$20
2A:DD5F  16   8   LDA #$DC13
2A:DD62  16   8   STA $20           ; Set the bank $06 box reference.
2A:DD64  16   8   STZ $1A           ; Start with zero horizontal speed.
2A:DD66  16   8   STZ $1C           ; Start with zero upward speed.
2A:DD68  16   8   SEP #$20
2A:DD6A   8   8   LDA #$10
2A:DD6C   8   8   STA $1F           ; Acceleration is 16 subpixels per update squared.
2A:DD6E   8   8   LDA #$40
2A:DD70   8   8   STA $1E           ; Gravity is 64 in the same units.
2A:DD72   8   8   STZ $02           ; Start in drive.
2A:DD74   8   8   STZ $03
2A:DD76   8   8   RTL               ; No animation tick or movement on this entry.
```

### 00:DA22

Read the actor profile and dynamic flags.

```asm
; Source    M   X   Instruction       Interpretation
00:DA22   8   8   LDA #$02
00:DA24   8   8   STA $01           ; Select active routine $02.
00:DA26   8   8   LDA #$03
00:DA28   8   8   STA $28
00:DA2A   8   8   LDA $0A
00:DA2C   8   8   DEC A
00:DA2D   8   8   ASL A             ; Compute 2 * (ID - 1), yielding $C8 for $65.
00:DA2E   8   8   TAX
00:DA2F   8   8   LDA $A34D,X       ; Under DB $06 the indexed word starts at $06:A415, bytes $9B and $9F.
00:DA32   8   8   STA $16
00:DA34   8   8   LDA $A34E,X       ; Read the second byte as a runtime profile index.
00:DA37   8   8   TAX
00:DA38   8   8   LDA $7F8200,X     ; Fetch the dynamic slot byte at $7F:829F.
00:DA3C   8   8   STA $18
00:DA3E   8   8   LDA $7F8300,X     ; Load flags from $7F:839F for this actor.
00:DA42   8   8   STA $11           ; The caller copies this byte to +$33.
00:DA44   8   8   STZ $30
00:DA46   8   8   REP #$20
00:DA48  16   8   STZ $1A
00:DA4A  16   8   STZ $1C
00:DA4C  16   8   STZ $1E           ; Clear both acceleration bytes before the caller sets them.
00:DA4E  16   8   SEP #$20
00:DA50   8   8   RTL
```

### 2A:DD77

Separate culling, center material, weapon handling and contact.

```asm
; Source    M   X   Instruction       Interpretation
2A:DD77   8   8   JSL $00D813       ; The camera helper returns carry set outside its outer rectangle.
2A:DD7B   8   8   BCS $2A:DDB1      ; Outside selects the final cleanup offset without explosion or fragments.
2A:DD7D   8   8   STZ $29           ; Zero X probe offset.
2A:DD7F   8   8   STZ $2A           ; Zero Y probe offset.
2A:DD81   8   8   JSL $08CB5C       ; Sample the center before movement.
2A:DD85   8   8   CMP #$33
2A:DD87   8   8   BCS $2A:DDAA      ; Unsigned material at least $33 selects destruction. There is no low-six-bit mask here.
2A:DD89   8   8   LDA $33
2A:DD8B   8   8   TSB $11           ; OR saved flags into live flags. TSB cannot clear an existing facing bit.
2A:DD8D   8   8   LDX $02
2A:DD8F   8   8   JSR ($DDB8,X)     ; Call the current motion state.
2A:DD92   8   8   JSL $08D79A       ; Test weapon interaction after motion.
2A:DD96   8   8   BEQ $2A:DD9E      ; Zero result goes directly to contact.
2A:DD98   8   8   BMI $2A:DDAA      ; Negative result selects destructive exit.
2A:DD9A   8   8   LDA #$0E
2A:DD9C   8   8   TRB $11           ; A positive result clears bits 1 through 3.
2A:DD9E   8   8   JSL $08D752       ; Run the contact helper.
2A:DDA2   8   8   JSL $08C673       ; Tick animation even after a state selected a new sequence.
2A:DDA6   8   8   JML $00D859       ; Tail-call the draw-window helper.
```

### 2A:DDAA

Schedule destruction.

```asm
; Source    M   X   Instruction       Interpretation
2A:DDAA   8   8   LDA #$04
2A:DDAC   8   8   STA $01           ; Main routine four.
2A:DDAE   8   8   STZ $02           ; Substate zero requests setup on a later dispatch.
2A:DDB0   8   8   RTL
```

### 2A:DDB1

Schedule quiet retirement.

```asm
; Source    M   X   Instruction       Interpretation
2A:DDB1   8   8   LDA #$04
2A:DDB3   8   8   STA $01           ; Main routine four.
2A:DDB5   8   8   STA $02           ; Substate four skips setup and fragment allocation.
2A:DDB7   8   8   RTL
```

### 2A:DDC0

Accelerate toward positive X, then cap the stored velocity.

```asm
; Source    M   X   Instruction       Interpretation
2A:DDC0   8   8   BIT $11           ; In byte mode BIT transfers bit 6 of the live flags into V.
2A:DDC2   8   8   BVC $2A:DDD5      ; V clear selects negative drive.
2A:DDC4   8   8   JSL $00D93A       ; Subtract gravity, add acceleration and integrate before capping.
2A:DDC8   8   8   REP #$20
2A:DDCA  16   8   LDA #$0280
2A:DDCD  16   8   CMP $1A
2A:DDCF  16   8   BCS $2A:DDE4      ; Unsigned $0280 greater than or equal to the positive velocity keeps it.
2A:DDD1  16   8   STA $1A           ; Store 640 only after the movement.
2A:DDD3  16   8   BRA $2A:DDE4      ; Join terrain resolution.
```

### 2A:DDD5

Apply negative drive, then resolve walls before vertical contacts.

```asm
; Source    M   X   Instruction       Interpretation
2A:DDD5   8   8   JSL $00D919       ; Integrate the accelerated negative velocity first.
2A:DDD9   8   8   REP #$20
2A:DDDB  16   8   LDA #$FD80
2A:DDDE  16   8   CMP $1A
2A:DDE0  16   8   BCC $2A:DDE4      ; Unsigned $FD80 below the stored word means the ordinary negative magnitude is under 640.
2A:DDE2  16   8   STA $1A           ; Cap the negative velocity at -640 on the expected sign path.
2A:DDE4  16   8   SEP #$20
2A:DDE6   8   8   JSL $08CD5E       ; Request terrain correction and contact bits.
2A:DDEA   8   8   LDA $2B
2A:DDEC   8   8   BIT #$03
2A:DDEE   8   8   BNE $2A:DE0A      ; Either side bit wins over simultaneous vertical contact.
2A:DDF0   8   8   BIT #$0C
2A:DDF2   8   8   BEQ $2A:DDF8      ; No vertical contact still reaches the dust gate.
2A:DDF4   8   8   STZ $1C           ; Clear both vertical velocity bytes on floor or ceiling.
2A:DDF6   8   8   STZ $1D
2A:DDF8   8   8   LDA $09CC
2A:DDFB   8   8   AND #$03          ; Test the two low bits of the shared tick byte.
2A:DDFD   8   8   BEQ $2A:DE00      ; Only zero selects ordinary dust. There is no positive floor requirement.
2A:DDFF   8   8   RTS
```

### 2A:DE00

Pick ordinary dust offset zero or one.

```asm
; Source    M   X   Instruction       Interpretation
2A:DE00   8   8   LDA #$00
2A:DE02   8   8   BIT $11           ; Use current facing, not player position.
2A:DE04   8   8   BVC $2A:DE07      ; V clear keeps zero. V set increments the selector.
2A:DE06   8   8   INC A
2A:DE07   8   8   JMP $DEE5         ; Tail-jump so the dust helper returns to the motion caller.
```

### 2A:DE0A

Start a wall kick regardless of the global tick.

```asm
; Source    M   X   Instruction       Interpretation
2A:DE0A   8   8   LDA #$02
2A:DE0C   8   8   JSL $08C690       ; Select jump animation two.
2A:DE10   8   8   LDA #$02
2A:DE12   8   8   BIT $11
2A:DE14   8   8   BVC $2A:DE17      ; Use dust offset two or three from facing.
2A:DE16   8   8   INC A
2A:DE17   8   8   JSR $DEE5         ; Request wall dust. Failure still reaches the velocity writes.
2A:DE1A   8   8   REP #$20
2A:DE1C  16   8   LDA #$0400
2A:DE1F  16   8   STA $1C           ; Set upward velocity to 1024.
2A:DE21  16   8   STZ $1A           ; Clear horizontal velocity.
2A:DE23  16   8   SEP #$20
2A:DE25   8   8   LDA #$02
2A:DE27   8   8   STA $02           ; Enter jump on the next active update.
2A:DE29   8   8   RTS
```

### 2A:DE2A

Reverse on a velocity sign change before resolving vertical contacts.

```asm
; Source    M   X   Instruction       Interpretation
2A:DE2A   8   8   LDA $1D
2A:DE2C   8   8   STA $37           ; Save the old high byte of the upward speed.
2A:DE2E   8   8   JSL $00D98D       ; Apply gravity and integrate.
2A:DE32   8   8   LDA $1D
2A:DE34   8   8   EOR $37           ; XOR the high bytes, so bit 7 reports any sign change.
2A:DE36   8   8   BPL $2A:DE3E      ; A nonnegative XOR leaves facing unchanged. Reaching zero from positive is insufficient.
2A:DE38   8   8   LDA $11
2A:DE3A   8   8   EOR #$40
2A:DE3C   8   8   STA $11           ; Store the toggled direction bit.
2A:DE3E   8   8   JSL $08CD5E       ; Resolve terrain after direction selection.
2A:DE42   8   8   LDA $2B
2A:DE44   8   8   BIT #$0C
2A:DE46   8   8   BEQ $2A:DE50      ; No ceiling or floor leaves the jump running.
2A:DE48   8   8   STZ $1C           ; Clear vertical velocity on either contact.
2A:DE4A   8   8   STZ $1D
2A:DE4C   8   8   BIT #$04
2A:DE4E   8   8   BNE $2A:DE51      ; Only the floor bit starts landing. A ceiling can leave a zero speed for the next gravity step.
2A:DE50   8   8   RTS
```

### 2A:DE51

Enter landing.

```asm
; Source    M   X   Instruction       Interpretation
2A:DE51   8   8   LDA #$03
2A:DE53   8   8   JSL $08C690       ; Set selector three.
2A:DE57   8   8   LDA #$04
2A:DE59   8   8   STA $02           ; Set active offset four.
2A:DE5B   8   8   RTS
```

### 2A:DE5C

Wait for the first recovery marker.

```asm
; Source    M   X   Instruction       Interpretation
2A:DE5C   8   8   LDA $0F
2A:DE5E   8   8   BMI $2A:DE61      ; A negative animation flag advances to restart.
2A:DE60   8   8   RTS
```

### 2A:DE61

Start restart animation.

```asm
; Source    M   X   Instruction       Interpretation
2A:DE61   8   8   LDA #$04
2A:DE63   8   8   JSL $08C690       ; Set selector four.
2A:DE67   8   8   LDA #$06
2A:DE69   8   8   STA $02           ; Set active offset six.
2A:DE6B   8   8   RTS
```

### 2A:DE6C

Wait for the second recovery marker.

```asm
; Source    M   X   Instruction       Interpretation
2A:DE6C   8   8   LDA $0F
2A:DE6E   8   8   BMI $2A:DE71      ; Bit 7 set returns the body to drive.
2A:DE70   8   8   RTS
```

### 2A:DE71

Reenter drive.

```asm
; Source    M   X   Instruction       Interpretation
2A:DE71   8   8   LDA #$01
2A:DE73   8   8   JSL $08C690       ; Select sequence one.
2A:DE77   8   8   STZ $02           ; Clear the motion offset. The common tick runs before any new drive movement.
2A:DE79   8   8   RTS
```

### 2A:DE7A

Dispatch the death or culling sequence.

```asm
; Source    M   X   Instruction       Interpretation
2A:DE7A   8   8   LDX $02
2A:DE7C   8   8   JMP ($DE7F,X)     ; The same substate byte now selects setup, fragment burst or cleanup.
```

### 2A:DE85

Initialize a deferred four-attempt burst.

```asm
; Source    M   X   Instruction       Interpretation
2A:DE85   8   8   LDA #$03
2A:DE87   8   8   STA $35           ; Seed the descending counter with three.
2A:DE89   8   8   JSL $08E0F0       ; Request the common explosion path.
2A:DE8D   8   8   LDA #$00
2A:DE8F   8   8   JSL $08DFF5       ; Invoke the drop selector with zero.
2A:DE93   8   8   LDA #$02
2A:DE95   8   8   STA $02           ; Select offset two and return before requesting any fragments.
2A:DE97   8   8   RTL
```

### 2A:DE98

Attempt all four small records even after a failed search.

```asm
; Source    M   X   Instruction       Interpretation
2A:DE98   8   8   REP #$10          ; Widen indexes for small-slot addresses.
2A:DE9A   8  16   JSL $00DA97       ; The first-free helper returns byte A and word X.
2A:DE9E   8  16   BNE $2A:DECE      ; Failure branches to DEC, skipping only this attempt's writes.
2A:DEA0   8  16   INC $0000,X       ; Claim the free slot.
2A:DEA3   8  16   LDA #$37
2A:DEA5   8  16   STA $000A,X       ; Use small object ID $37.
2A:DEA8   8  16   LDA $35
2A:DEAA   8  16   CLC
2A:DEAB   8  16   ADC #$A8          ; Add $A8 to the counter for subtype $AB, $AA, $A9 or $A8.
2A:DEAD   8  16   STA $000B,X       ; Write the launch subtype.
2A:DEB0   8  16   LDA $11
2A:DEB2   8  16   AND #$F1          ; Keep parent bits 7..4 and bit 0.
2A:DEB4   8  16   STA $0011,X       ; Copy the filtered flags, not an owner address.
2A:DEB7   8  16   STZ $0001,X       ; Clear the child routine.
2A:DEBA   8  16   REP #$20
2A:DEBC  16  16   STZ $0002,X       ; Clear both child state bytes.
2A:DEBF  16  16   STZ $000C,X       ; Disable the optional vertical threshold by clearing the word at +$0C.
2A:DEC2  16  16   LDA $05
2A:DEC4  16  16   STA $0005,X       ; Copy integer X only.
2A:DEC7  16  16   LDA $08
2A:DEC9  16  16   STA $0008,X       ; Copy integer Y only. Both fractional bytes survive.
2A:DECC  16  16   SEP #$20
2A:DECE   8  16   DEC $35           ; Decrement on success and failure alike.
2A:DED0   8  16   BPL $2A:DE9A      ; Counters two, one and zero all request another slot. Only $FF terminates this loop.
2A:DED2   8  16   SEP #$10
2A:DED4   8   8   LDA #$04
2A:DED6   8   8   STA $02           ; Select cleanup for the next dispatch.
2A:DED8   8   8   RTL
```

### 2A:DED9

Release the event and body.

```asm
; Source    M   X   Instruction       Interpretation
2A:DED9   8   8   JML $00DB4B       ; The cull and completed burst converge on linked-row retirement.
```

### 2A:DEDD

Handle main offset six separately.

```asm
; Source    M   X   Instruction       Interpretation
2A:DEDD   8   8   LDA $33
2A:DEDF   8   8   TSB $11           ; Reapply saved flags without entering the motion table.
2A:DEE1   8   8   JML $00D859       ; Only run the common submission path. No body animation step here.
```

### 2A:DEE5

Build a dust record from one of four signed displacement pairs.

```asm
; Source    M   X   Instruction       Interpretation
2A:DEE5   8   8   SEP #$20
2A:DEE7   8   8   REP #$10
2A:DEE9   8  16   STA $37           ; Reuse +$37 as the dust index before allocating.
2A:DEEB   8  16   JSL $00DA97       ; Dust competes for the same small slots as fragments.
2A:DEEF   8  16   BNE $2A:DF25      ; Failure returns without attempting further allocations.
2A:DEF1   8  16   INC $0000,X       ; Activate the record.
2A:DEF4   8  16   LDA #$10
2A:DEF6   8  16   STA $000A,X       ; Set ID $10.
2A:DEF9   8  16   LDA #$2B
2A:DEFB   8  16   STA $000B,X       ; Set subtype $2B.
2A:DEFE   8  16   LDA #$34
2A:DF00   8  16   STA $0011,X       ; Use fixed flags $34 for all four positions.
2A:DF03   8  16   STZ $0001,X       ; Clear routine.
2A:DF06   8  16   REP #$20
2A:DF08  16  16   STZ $0002,X       ; Clear the two local state bytes.
2A:DF0B  16  16   LDA $37
2A:DF0D  16  16   AND #$00FF        ; Discard the adjacent byte before computing the table offset.
2A:DF10  16  16   ASL A
2A:DF11  16  16   ASL A             ; Two left shifts multiply a 0..3 selector by four.
2A:DF12  16  16   TAY
2A:DF13  16  16   LDA $DC1D,Y       ; Read signed X from DB:$DC1D plus Y.
2A:DF16  16  16   CLC
2A:DF17  16  16   ADC $05
2A:DF19  16  16   STA $0005,X       ; Write parent integer X plus displacement.
2A:DF1C  16  16   LDA $DC1F,Y       ; Read signed Y two bytes later.
2A:DF1F  16  16   CLC
2A:DF20  16  16   ADC $08
2A:DF22  16  16   STA $0008,X       ; Write parent integer Y plus displacement. No parent pointer is installed.
```

### 2A:DF25

Return from dust allocation.

```asm
; Source    M   X   Instruction       Interpretation
2A:DF25  16  16   SEP #$30          ; Success enters with word A and failure with byte A. SEP restores both widths on either path.
2A:DF27   8   8   RTS
```

### 00:DA97

Search 40 small slots from the beginning on every attempt.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8   8   REP #$30          ; Use word-width A and indexes.
00:DA99  16  16   LDX #$1818        ; First small slot.
00:DA9C  16  16   LDA $0000,X       ; Read its full status and routine word.
00:DA9F  16  16   BEQ $00:DAFF      ; Zero takes the common success exit.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020        ; Next 32-byte slot.
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18
00:DAAA  16  16   BCC $00:DA9C      ; Stop at the exclusive $1D18 bound. Last base $1CF8.
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01          ; Exhaustion returns one with Z clear and X at $1D18.
00:DAB0   8  16   RTL
```

### 00:DAFF

Return a free small-slot address.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set byte A and Z. Index width remains 16 bits.
00:DB01   8  16   RTL
```

### 00:DB4B

Rearm any linked event before clearing local body words.

```asm
; Source    M   X   Instruction       Interpretation
00:DB4B   8   8   SEP #$20
00:DB4D   8   8   REP #$10
00:DB4F   8  16   LDX $0C           ; Read the bank $7E event-row link.
00:DB51   8  16   BEQ $00:DB5C      ; A zero link skips the external write.
00:DB53   8  16   PHB
00:DB54   8  16   LDA #$7E
00:DB56   8  16   PHA
00:DB57   8  16   PLB
00:DB58   8  16   STZ $0000,X       ; Clear the status of the linked row.
00:DB5B   8  16   PLB
00:DB5C   8  16   REP #$20
00:DB5E  16  16   STZ $00           ; Clear body status and routine.
00:DB60  16  16   STZ $02           ; Clear local state bytes.
00:DB62  16  16   STZ $0E           ; Clear the trailing status word at +$0E.
00:DB64  16  16   SEP #$20
00:DB66   8  16   RTL
```

### 00:D008

Dispatch active small objects in ascending slot order.

```asm
; Source    M   X   Instruction       Interpretation
00:D008   8   8   REP #$20
00:D00A  16   8   LDA #$1818
00:D00D  16   8   TCD               ; Set the small record as direct page.
00:D00E  16   8   SEP #$30          ; Select byte widths for each dispatch.
00:D010   8   8   LDA $00
00:D012   8   8   BEQ $00:D01F      ; Skip an empty status byte.
00:D014   8   8   LDA #$80
00:D016   8   8   TRB $0E
00:D018   8   8   LDA $0A
00:D01A   8   8   ASL A             ; Double the object ID before table lookup.
00:D01B   8   8   TAX
00:D01C   8   8   JSR ($F653,X)     ; IDs $10 and $37 select different child handlers.
00:D01F   8   8   REP #$21
00:D021  16   8   TDC
00:D022  16   8   ADC #$0020        ; Advance by 32 bytes.
00:D025  16   8   CMP #$1D18
00:D028  16   8   BCC $00:D00D      ; Check against the same exclusive bound as allocation.
00:D02A  16   8   SEP #$30
00:D02C   8   8   RTS
```

### 00:F72B

Route wheel dust.

```asm
; Source    M   X   Instruction       Interpretation
00:F72B   8   8   JSL $03EAC3       ; Small ID $10 reaches a generic effect controller.
00:F72F   8   8   RTS
```

### 03:EAC3

Read the dust descriptor and initialize its one-shot state.

```asm
; Source    M   X   Instruction       Interpretation
03:EAC3   8   8   LDA $01
03:EAC5   8   8   BNE $03:EB03      ; A nonzero routine uses the local state table.
03:EAC7   8   8   INC $01           ; Advance the routine before initializing.
03:EAC9   8   8   LDA $0B
03:EACB   8   8   STZ $0B           ; Clear the stored subtype after loading it.
03:EACD   8   8   ASL A
03:EACE   8   8   ASL A             ; Subtype $2B times four gives byte offset $AC.
03:EACF   8   8   TAY
03:EAD0   8   8   LDA $E7EF,Y       ; Under DB $06 the record starts at $06:E89B.
03:EAD3   8   8   TAX
03:EAD4   8   8   LDA #$02
03:EAD6   8   8   STA $7F82FE
03:EADA   8   8   LDA $7F8200,X
03:EADE   8   8   STA $18
03:EAE0   8   8   LDA $11
03:EAE2   8   8   BIT #$0E
03:EAE4   8   8   BNE $03:EAF2      ; Inherited flags $34 have bit 2 set and bypass the conditional merge.
03:EAE6   8   8   AND #$70
03:EAE8   8   8   STA $11
03:EAEA   8   8   LDA $7F8300,X
03:EAEE   8   8   AND #$0F
03:EAF0   8   8   TSB $11
03:EAF2   8   8   LDA $E7F2,Y
03:EAF5   8   8   STA $12           ; Store the fourth descriptor byte.
03:EAF7   8   8   LDA $E7F0,Y
03:EAFA   8   8   STA $16           ; Store its second byte.
03:EAFC   8   8   LDA $E7F1,Y
03:EAFF   8   8   JML $08C690       ; Initialize the selector from the third byte.
```

### 03:EB03

Dispatch the zero dust substate.

```asm
; Source    M   X   Instruction       Interpretation
03:EB03   8   8   LDX $02
03:EB05   8   8   JMP ($EB08,X)     ; The constructor zeroed the child word at +$02, selecting the first entry.
```

### 03:EB28

Test dust expiry before advancing.

```asm
; Source    M   X   Instruction       Interpretation
03:EB28   8   8   LDA $0F
03:EB2A   8   8   BPL $03:EB30      ; While the end flag is clear, take the update path.
03:EB2C   8   8   JML $00DB5C       ; A set flag retires this small record locally.
```

### 03:EB30

Advance stationary dust.

```asm
; Source    M   X   Instruction       Interpretation
03:EB30   8   8   JSL $08C673       ; Advance animation once.
03:EB34   8   8   JML $00D859       ; Submit without integrating velocity.
```

### 00:F7EA

Route debris.

```asm
; Source    M   X   Instruction       Interpretation
00:F7EA   8   8   JSL $01F068       ; Small ID $37 reaches the parameterized fragment routine.
00:F7EE   8   8   RTS
```

### 01:F068

Dispatch fragment initialization or update.

```asm
; Source    M   X   Instruction       Interpretation
01:F068   8   8   LDA $01
01:F06A   8   8   BEQ $01:F06F      ; A zero routine initializes this fragment.
01:F06C   8   8   JMP $F0F1         ; An initialized child takes the independent flight path.
```

### 01:F06F

Decode the fragment subtype, launch and slot parity.

```asm
; Source    M   X   Instruction       Interpretation
01:F06F   8   8   INC $01           ; Advance routine once.
01:F071   8   8   REP #$20
01:F073  16   8   LDA #$EB38
01:F076  16   8   LDX $0A
01:F078  16   8   CPX #$37
01:F07A  16   8   BNE $01:F07F      ; ID $37 overrides the default descriptor base.
01:F07C  16   8   LDA #$ED34
01:F07F  16   8   STA $0E           ; For these fragments store $ED34 as the indirect base under DB $06.
01:F081  16   8   REP #$10
01:F083  16  16   LDA $0B
01:F085  16  16   AND #$007F        ; Mask to seven bits. The original high bit remains available at +$0B.
01:F088  16  16   ASL A
01:F089  16  16   ASL A             ; Use four bytes per descriptor. $2B down to $28 maps to $06:EDE0 down to $06:EDD4.
01:F08A  16  16   TAY
01:F08B  16  16   SEP #$20
01:F08D   8  16   LDA #$00
01:F08F   8  16   XBA
01:F090   8  16   LDA ($0E),Y       ; Fetch the first descriptor byte as the runtime index.
01:F092   8  16   TAX
01:F093   8  16   LDA $7F8200,X
01:F097   8  16   STA $18
01:F099   8  16   LDA $11
01:F09B   8  16   BIT #$0E
01:F09D   8  16   BNE $01:F0AB      ; The parent's $F1 mask has already cleared bits 1..3, so take the merge path.
01:F09F   8  16   AND #$70
01:F0A1   8  16   STA $11
01:F0A3   8  16   LDA $7F8300,X
01:F0A7   8  16   AND #$0F
01:F0A9   8  16   TSB $11           ; Merge the low nibble into the preserved flag bits.
01:F0AB   8  16   INY
01:F0AC   8  16   INY
01:F0AD   8  16   INY
01:F0AE   8  16   LDA ($0E),Y
01:F0B0   8  16   STA $12           ; Store the fourth descriptor byte.
01:F0B2   8  16   DEY
01:F0B3   8  16   DEY
01:F0B4   8  16   LDA ($0E),Y
01:F0B6   8  16   STA $16           ; Store the second byte.
01:F0B8   8  16   STZ $10           ; Clear the flight counter.
01:F0BA   8  16   REP #$20
01:F0BC  16  16   BIT $0A           ; Word BIT reads N from subtype bit 7, not the high bit of the object ID.
01:F0BE  16  16   BPL $01:F0DF      ; All four subtypes here have the launch flag.
01:F0C0  16  16   LDA #$0030
01:F0C3  16  16   STA $1E           ; Store gravity 48 and zero horizontal acceleration in one word.
01:F0C5  16  16   JSL $08CB42       ; First independent draw.
01:F0C9  16  16   AND #$000E        ; Even displacement 0 through 14 into eight words.
01:F0CC  16  16   TAX
01:F0CD  16  16   LDA $EE38,X
01:F0D0  16  16   STA $1A           ; Store signed horizontal velocity.
01:F0D2  16  16   JSL $08CB42       ; Second independent draw.
01:F0D6  16  16   AND #$000E
01:F0D9  16  16   TAX
01:F0DA  16  16   LDA $EE48,X
01:F0DD  16  16   STA $1C           ; Store positive-up velocity.
01:F0DF  16  16   TDC
01:F0E0  16  16   SEC
01:F0E1  16  16   SBC #$1818        ; Subtract the small-pool base from the direct page.
01:F0E4  16  16   SEP #$20
01:F0E6   8  16   AND #$20
01:F0E8   8  16   STA $0B           ; Replace the subtype with slot parity in bit 5.
01:F0EA   8  16   INY
01:F0EB   8  16   LDA ($0E),Y       ; Load selector 8, 7, 6 or 5 from the descriptor's third byte.
01:F0ED   8  16   JML $08C690       ; Tail-call initialization without taking a flight step.
```

### 01:F0F1

Cull or update an existing fragment.

```asm
; Source    M   X   Instruction       Interpretation
01:F0F1   8   8   REP #$20
01:F0F3  16   8   LDA $0C
01:F0F5  16   8   BEQ $01:F108      ; Crash Roader cleared this threshold. Skip the optional one-time velocity modification.
01:F0F7  16   8   CMP $08
01:F0F9  16   8   BCS $01:F108      ; Other records keep their velocity until integer Y exceeds the threshold.
01:F0FB  16   8   STA $08
01:F0FD  16   8   STZ $0C           ; Clear the threshold after use.
01:F0FF  16   8   LDA $1C
01:F101  16   8   EOR #$FFFF
01:F104  16   8   INC A
01:F105  16   8   LSR A
01:F106  16   8   STA $1C
01:F108  16   8   SEP #$20
01:F10A   8   8   INC $10           ; Increment the visibility counter even before checking outer bounds.
01:F10C   8   8   JSL $00D813
01:F110   8   8   BCC $01:F11F      ; In-range children proceed to movement.
01:F112   8   8   LDA $0A
01:F114   8   8   CMP #$08
01:F116   8   8   BNE $01:F11B      ; ID $37 bypasses the special ID $08 decrement.
01:F118   8   8   DEC $0A0D
01:F11B   8   8   JML $00DB5C       ; Use local cleanup without a camera-row release.
```

### 01:F11F

Move and test odd-slot visibility.

```asm
; Source    M   X   Instruction       Interpretation
01:F11F   8   8   JSL $00D919       ; Horizontal acceleration is zero, so only gravity changes velocity.
01:F123   8   8   JSL $08C673       ; Advance the fragment before the parity gate.
01:F127   8   8   LDA $10
01:F129   8   8   LSR A             ; Transfer the low counter bit to carry.
01:F12A   8   8   LDX $0B
01:F12C   8   8   BEQ $01:F132      ; A zero slot-parity byte takes the even-slot path.
01:F12E   8   8   BCS $01:F138      ; Odd slots skip submission on odd counter values.
01:F130   8   8   BRA $01:F134      ; Odd slots submit on even values.
```

### 01:F132

Test even-slot visibility.

```asm
; Source    M   X   Instruction       Interpretation
01:F132   8   8   BCC $01:F138      ; Even slots skip submission on even values.
01:F134   8   8   JML $00D859       ; Only opposite parities reach camera submission.
```

### 01:F138

Skip this submission.

```asm
; Source    M   X   Instruction       Interpretation
01:F138   8   8   RTL               ; The fragment remains active for the next update.
```

### 00:CE8A

Identify the shared tick used by ordinary dust.

```asm
; Source    M   X   Instruction       Interpretation
00:CE8A  16   8   SEP #$20          ; Narrow A for the shared byte increment.
00:CE8C   8   8   INC $09CC         ; The actor tests the low two bits of this global counter, independent of its local age.
```

### 00:D1E3

Restrict alternate dispatch by the leading status sign.

```asm
; Source    M   X   Instruction       Interpretation
00:D1E3   8   8   REP #$20
00:D1E5  16   8   LDA #$0D18
00:D1E8  16   8   TCD               ; Install the same record bases.
00:D1E9  16   8   SEP #$30
00:D1EB   8   8   LDA $00
00:D1ED   8   8   BEQ $00:D1FE      ; Skip empty records.
00:D1EF   8   8   BPL $00:D1F6      ; Nonnegative status takes the submission-only test.
00:D1F1   8   8   JSR $D21B         ; Negative status dispatches without the coordinate backup.
00:D1F4   8   8   BRA $00:D1FE      ; Rejoin iteration.
```

### 00:D1F6

Apply the alternate submission test and advance.

```asm
; Source    M   X   Instruction       Interpretation
00:D1F6   8   8   LDA $0E
00:D1F8   8   8   BPL $00:D1FE      ; Skip direct submission when status bit 7 at +$0E is clear.
00:D1FA   8   8   JSL $00D834       ; Use the shared submission helper without running body code.
00:D1FE   8   8   LDA $1F27
00:D201   8   8   BEQ $00:D1D0      ; If the pass flag cleared, rejoin ordinary processing.
00:D203   8   8   REP #$21
00:D205  16   8   TDC
00:D206  16   8   ADC #$0040
00:D209  16   8   CMP #$10D8
00:D20C  16   8   BCC $00:D1E8      ; Repeat over the same 15 enemy records.
00:D20E  16   8   SEP #$30
00:D210   8   8   RTS
```

## Sources

- `docs/enemies/native/review/X2-CrashRoader.md`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/parity/native-code/x2/x2-wheel-gator.md`
- `XSharp.Enemies.X2/Roster.cs`
- `XSharp.Enemies.X2/Enemies/Functional/CrashRoader.cs`
- `XSharp.Enemies.X2/Enemies/Functional/CrashRoaderMotion.cs`
- `XSharp.Enemies.X2/Enemies/Functional/CrashRoaderFragment.cs`
- `XSharp.Tests/X2CrashRoaderReviewTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/07.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/09.xlevel`

## Open questions

- CrashRoaderFragment.Emit stops at the first false callback. DeathRequestsFourPartsInReverseOrderAndStopsOnAllocationFailure expects only 8 and 7 when call two fails. The ROM still attempts descriptors 6 and 5. With an unchanged full pool all remaining attempts also fail, so the successful children can still agree despite the different call counts.
- CrashRoader.OnExplode requests fragments immediately. The native destructive path selects routine $04 first, then runs the explosion and drop setup on a later dispatch and the fragment loop on the next one. Direct culling bypasses both. Native dust requests and their competition for the same 40 small slots are absent in CrashRoaderMotion.
- Initial +$11 comes from dynamic WRAM. TSB at $2A:DD8B ORs the saved +$33 every ordinary active update. If its bit 6 remains set, the next update can reassert that bit after a reversal. The managed motion simply toggles Facing. No live stage capture here establishes that initial flag or an observed divergence.
- No runtime comparison was performed. Placement does not establish activation timing. The caller that selects main offset $06, full weapon and terrain handling, stage-specific flag preparation and display timing remain outside this review.

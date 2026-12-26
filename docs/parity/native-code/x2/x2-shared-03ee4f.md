# X2 — Wire Sponge guard links return directly after reversal

Entry `$03:EE4F` at file offset `$01EE4F` in the unheadered image. X2 USA type 1 ID $1F subtype $02 with D at a small link, DBR=$06, M8, X8 and binary arithmetic. The reported continuation at $03:EE4F follows a conditional secondary request inside a contiguous fragment starting at $03:EE3D. Its code can wait for an ordinal and set phase eight. The live guard table at $03:EDBA instead dispatches offsets zero, two, four and six directly to setup, wait, outbound and return. A release negates velocity and sets six. The preceding submission ends in RTS at $03:EE3C. No caller into the intervening fragment was established.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 1 ID $1F subtype $02 | $01 | 1 | Even phase byte. The isolated write of eight is outside the live guard table. | `03:EDA0`, `03:EE12`, `03:EE30`, `03:EE59` |
| Type 1 ID $1F subtype $02 | $02 | 2 | Owner direct page used for coordinate reads. | `03:EE3F`, `03:EE62` |
| Type 1 ID $1F subtype $02 | $05 | 2 | Integer X used before each return step. | `03:EE68` |
| Type 1 ID $1F subtype $02 | $08 | 2 | Integer Y refreshed by the isolated fragment only in this comparison. | `03:EE48` |
| Type 1 ID $1F subtype $02 | $0C | 1 | Zero-based ordinal. | `03:EE08`, `03:EE4F` |
| Type 1 ID $1F subtype $02 | $1A | 2 | Signed Q8 horizontal velocity. | `03:EE24`, `03:EE2A` |
| WRAM | $7F:CD90 | 1 | Current extension for outgoing links, also read by the isolated fragment. | `03:EE0A`, `03:EE51` |
| WRAM | $7F:CD91 | 1 | Release signal. | `03:EE02`, `03:EE1C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:ECC3` | `D3 EC` | `03` | `03:ECD3` | `03:ECC0` | link subtype offset $00. |
| `03:ECC5` | `A0 ED` | `03` | `03:EDA0` | `03:ECC0` | link subtype offset $02. |
| `03:EDBA` | `C2 ED` | `03` | `03:EDC2` | `03:EDA2` | Guard link phase 0. |
| `03:EDBC` | `02 EE` | `03` | `03:EE02` | `03:EDA2` | Guard link phase 2. |
| `03:EDBE` | `19 EE` | `03` | `03:EE19` | `03:EDA2` | Guard link phase 4. |
| `03:EDC0` | `60 EE` | `03` | `03:EE60` | `03:EDA2` | Guard link phase 6. |
| `03:EE15` | `59 D8 00` | encoded | `00:D859` | `03:EE14` | Submit the link without moving. |
| `03:EE1A` | `42 F2` | `03` | `03:F242` | `03:EE19` | Test the boosted secondary request. |
| `03:EE35` | `E3 D9 00` | encoded | `00:D9E3` | `03:EE34` | Integrate horizontal velocity. |
| `03:EE39` | `59 D8 00` | encoded | `00:D859` | `03:EE38` | Submit the link. |
| `03:EE4D` | `42 F2` | `03` | `03:F242` | `03:EE4C` | Existing optional secondary request. |
| `03:EE5C` | `59 D8 00` | encoded | `00:D859` | `03:EE5B` | Submit without horizontal movement. |
| `03:EE78` | `42 F2` | `03` | `03:F242` | `03:EE77` | Test the optional secondary request. |
| `03:EE7B` | `E3 D9 00` | encoded | `00:D9E3` | `03:EE7A` | Move immediately without waiting for the ordinal. |
| `03:EE7F` | `59 D8 00` | encoded | `00:D859` | `03:EE7E` | Submit the new position. |
| `03:EE84` | `5C DB 00` | encoded | `00:DB5C` | `03:EE83` | Clear the current small slot. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:ECBE

Existing link subtype dispatch anchoring the bank-local table.

```asm
; Source    M   X   Instruction       Interpretation
03:ECBE   8   8   LDX $0B           ; Read an even byte offset.
03:ECC0   8   8   JMP ($ECC3,X)     ; Use the word at that displacement in the local table.
```

### 03:EDA0

The existing guard table contains four words before its initializer.

```asm
; Source    M   X   Instruction       Interpretation
03:EDA0   8   8   LDX $01           ; Read the phase byte.
03:EDA2   8   8   JSR ($EDBA,X)     ; Call the selected state. The linked-owner guard runs after return.
```

### 03:EE02

Existing waiting state makes the outbound ordinal test only before release.

```asm
; Source    M   X   Instruction       Interpretation
03:EE02   8   8   LDA $7FCD91       ; Inspect the shared signal first.
03:EE06   8   8   BNE $03:EE22      ; A nonzero signal skips the ordinal test and reverses velocity.
03:EE08   8   8   LDA $0C
03:EE0A   8   8   CMP $7FCD90       ; Equality admits this link to the outgoing path.
03:EE0E   8   8   BNE $03:EE14
03:EE10   8   8   LDA #$04
03:EE12   8   8   STA $01           ; Set phase four before submitting.
03:EE14   8   8   JSL $00D859       ; Submit the link without moving.
03:EE18   8   8   RTS
```

### 03:EE19

Existing active state and shared reversal edge.

```asm
; Source    M   X   Instruction       Interpretation
03:EE19   8   8   JSR $F242         ; Test the boosted secondary request.
03:EE1C   8   8   LDA $7FCD91
03:EE20   8   8   BEQ $03:EE34      ; No release means another outbound step.
03:EE22   8   8   REP #$20
03:EE24  16   8   LDA $1A
03:EE26  16   8   EOR #$FFFF        ; Negate velocity in a word.
03:EE29  16   8   INC A
03:EE2A  16   8   STA $1A
03:EE2C  16   8   SEP #$20
03:EE2E   8   8   LDA #$06
03:EE30   8   8   STA $01           ; Store phase six, whose table word points to $03:EE60.
03:EE32   8   8   BRA $03:EE38      ; Submit now without moving on the reversal visit.
```

### 03:EE34

Existing move and submission boundary.

```asm
; Source    M   X   Instruction       Interpretation
03:EE34   8   8   JSL $00D9E3       ; Integrate horizontal velocity.
03:EE38   8   8   JSL $00D859       ; Submit the link.
03:EE3C   8   8   RTS               ; Return before the intervening fragment.
```

### 03:EE3D

Isolated fragment tested by direct entry only.

```asm
; Source    M   X   Instruction       Interpretation
03:EE3D   8   8   REP #$30          ; Word accumulator and indices.
03:EE3F  16  16   LDX $02           ; Read the owner pointer.
03:EE41  16  16   LDA $0008,X
03:EE44  16  16   SEC
03:EE45  16  16   SBC #$0007        ; Subtract seven from owner Y.
03:EE48  16  16   STA $08           ; Update the local integer Y.
03:EE4A  16  16   SEP #$30
03:EE4C   8   8   JSR $F242         ; Existing optional secondary request.
03:EE4F   8   8   LDA $0C           ; Read the local ordinal after the request.
03:EE51   8   8   CMP $7FCD90       ; Compare to the current extension.
03:EE55   8   8   BNE $03:EE5B      ; A mismatch skips the phase write.
03:EE57   8   8   LDA #$08
03:EE59   8   8   STA $01           ; Equality writes eight, outside the reviewed guard table.
03:EE5B   8   8   JSL $00D859       ; Submit without horizontal movement.
03:EE5F   8   8   RTS
```

### 03:EE60

Existing live phase six ignores ordinal and owner Y.

```asm
; Source    M   X   Instruction       Interpretation
03:EE60   8   8   REP #$30
03:EE62  16  16   LDX $02           ; Read owner pointer.
03:EE64  16  16   LDA $0005,X
03:EE67  16  16   SEC
03:EE68  16  16   SBC $05           ; Form owner X minus local X.
03:EE6A  16  16   BPL $03:EE70
03:EE6C  16  16   EOR #$FFFF        ; Negate a negative difference.
03:EE6F  16  16   INC A
03:EE70  16  16   CMP #$0012        ; Compare absolute distance to eighteen.
03:EE73  16  16   SEP #$30
03:EE75   8   8   BMI $03:EE83      ; N set retires in the measured arena range.
03:EE77   8   8   JSR $F242         ; Test the optional secondary request.
03:EE7A   8   8   JSL $00D9E3       ; Move immediately without waiting for the ordinal.
03:EE7E   8   8   JSL $00D859       ; Submit the new position.
03:EE82   8   8   RTS
```

### 03:EE83

Existing proximity retirement.

```asm
; Source    M   X   Instruction       Interpretation
03:EE83   8   8   JSL $00DB5C       ; Clear the current small slot.
03:EE87   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-wire-sponge.md`
- `docs/parity/native-code/x2/x2-pool-f653-1f.md`
- `docs/parity/native-code/x2/x2-pool-fa37-10.md`
- `XSharp.Bosses.X2/WireSponge.cs`
- `XSharp.Bosses.X2/WireSpongeShot.cs`
- `XSharp.Bosses.X2/Controllers/WireSpongeControl.cs`
- `XSharp.Bosses.X2/Controllers/WireSpongeHook.cs`
- `XSharp.Tests/X2WireSpongeControlTests.cs`
- `XSharp.Tests/X2WireSpongeHookTests.cs`
- `tools/parity/test_x2_bank01_pickups.py`
- `XSharp.Tests/X2WireSpongeTerrainTests.cs`
- `tools/parity/test_x2_bank03_wire.py`
- `tools/parity/test_x2_bank03_wire_order.py`

## Open questions

- Regular scheduler evidence in test_x2_bank03_wire_order.py runs $00:CEAB up to $00:CF3C each visit. With the gates clear, $00:CED4 scans main projectiles, $00:CEEE scans bodies and $00:CF39 scans small effects. scheduled_guard_link_samples uses owner (208,160), target X 150, seed 11 and empty terrain. Combat visit 144 is n=0. The hook is still at X=208, all ten links at 182. From n=1 through 40 each row equals the previous row of the body-first control below. At n=20 the hook is at 41 with signal zero. At n=21 it reverses without moving. At n=22 all ten links reach $03:EE60 and move seven pixels, yielding X=189,175,161,147,133,119,105,91,77,63 with extension one. At n=41 the hook at 174 publishes two, the owner selects Choose, then $03:EDB2 retires the last link in the owner check. The main hook remains allocated until n=42. Its final extension increment reaches eleven before $03:D70E. The same order on the original stage 2 and stage 12 maps yields reversal at n=21 and n=18, Choose at n=41 and n=35, then main retirement at n=42 and n=36. This measures a scheduled CPU slice with controlled positions and load completion.
- These visit counts describe a controller comparison. The probe calls the body before the main projectile and then the small effects. In the game loop $00:CED4 precedes $00:CEEE. A newly cast hook waits for the next main projectile scan there. Do not use the hook and link frame numbers below as a game-loop timeline.
- guard_link_samples runs type-three bodies, eight main projectiles and forty small effects in that order. Start with body (208,160), player X=150, seed eleven and empty terrain. Count the actual cast marker on combat visit 144 as n=0. The hook begins at X=174 and links at 182. At n=20 the hook reverses at 41 with signal one, extension zero. The ten link X values in ordinal order are 182,168,154,140,126,112,98,84,70,56. Every link executes $03:EE60 on n=21 and adds seven pixels even though the new extension is one. Retire link i at n=23+2i. On n=40 only the last remains at 196. The n=41 body update returns to Choose, then the last link and hook disappear.
- The original stage 2 event 107 produces the same timing with camera (6144,0), body (6352,166) and player X 58 left at Choose. The stage 12 event 19 control places the body at (960,1174). Reversal at n=17 there comes from a terrain query before timer expiry. Both original-room tests run through body admission and HP fill. They supply loader completion before the first busy poll. They do not remove or replace link timing. The separate threshold test moves the owner vertically and shows that phase six ignores the changed Y. Distances 17, 18 and 19 confirm removal strictly below 18 in either direction.
- WireSpongeHook.Reverse enters Anchored. GuardLink then follows the owner Y and waits for Index == Extension before entering Returning. This resembles the isolated fragment. WireSpongeShot.AdvanceHook passes the main hook to each link. Compare the n=21 positions and later retirement visits even when the final hook signal agrees. The direct $03:EE3D control tests equal and unequal ordinals in isolation and supplies no evidence of encounter reachability. Do not add a fifth pointer beyond the existing four words.

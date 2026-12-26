# X2 — Nonlethal spikes on original X2 foregrounds, vertical rejection and body armor

Entry `$08:D509` at file offset `$045509` in the unheadered image. In X2 the tick suffix at $00:CF10 sets $1F2E=$80 and can call $08:C314 with D switched to $09D8. The world resolver at $08:CD5E uses D=0, DBR=$06, A8/X16 at the two material dispatches, with the slot address saved in $2C. Floor $08:D509 and ceiling $08:D116 (file $045116) write two to $09FE for player contact with material $3E. Sibling $3F requests $7F. Side contacts reuse the documented $08:CFD6 path. Each accepted player contact checks $0A62 after correcting position. A nonzero byte skips the health reaction while keeping the request and contact flags.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Direct page zero | $08 | 1 | Low-seven-bit floor lookahead used in the depth test. | `08:D51F`, `08:D521`, `08:D523` |
| Direct page zero | $0E | 1 | Local vertical sample adjusted by two only after floor acceptance. | `08:D525`, `08:D531`, `08:D533` |
| Direct page zero | $2C | 2 | Saved slot base. Both position helpers reload X before the +$A7 clear. | `08:D12C`, `08:D535` |
| Slot X | +$A7 | 2 | Cleared on player contact before the immunity check. Later use is unresolved. | `08:D13C`, `08:D13E`, `08:D545`, `08:D547` |
| Low WRAM | $09FE | 1 | Raw cost, two or 127. This byte alone does not imply health loss. | `08:D11D`, `08:D129`, `08:D510`, `08:D51C` |
| Low WRAM | $09FF | 1 | Seven health bits and the HUD refresh marker updated by the common reaction. | `08:D145`, `08:D54E` |
| Low WRAM | $0A62 | 1 | Nonzero suppresses damage after correction. | `08:D140`, `08:D143`, `08:D549`, `08:D54C` |
| Low WRAM | $1F2D | 1 | Facing bit copied before the reaction. | `08:D139`, `08:D542` |
| Low WRAM | $1F2E | 1 | Player-context flag. The ordinary player terrain pass sets $80 then clears it. | `08:D116`, `08:D122`, `08:D12F`, `08:D509`, `08:D515`, `08:D538` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:D0C0` | `16 D1` | `08` | `08:D116` | `08:D02B` | Ceiling material $3E. |
| `08:D0C2` | `22 D1` | `08` | `08:D122` | `08:D02B` | Ceiling material $3F. |
| `08:D226` | `09 D5` | `08` | `08:D509` | `08:D18E` | Floor material $3E. |
| `08:D228` | `15 D5` | `08` | `08:D515` | `08:D18E` | Floor material $3F. |
| `08:D12D` | `DC D0` | `08` | `08:D0DC` | `08:D12C` | Reload X from $2C and correct integer Y with $11 minus local depth. |
| `08:D146` | `E4 DB 08` | encoded | `08:DBE4` | `08:D145` | Apply the shared reaction, mitigation and health update. |
| `08:D52F` | `51 D3` | `08` | `08:D351` | `08:D52E` | Reject with A=0 and Z set, leaving any earlier request byte intact. |
| `08:D536` | `42 D2` | `08` | `08:D242` | `08:D535` | Reload X from $2C, adjust integer Y and clear +$2F. |
| `08:D54F` | `E4 DB 08` | encoded | `08:DBE4` | `08:D54E` | Use the same player damage path as for ceiling and wall spikes. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:D023

Bind the vertical upper material entries to the ceiling directory.

```asm
; Source    M   X   Instruction       Interpretation
08:D023   8  16   AND #$3F          ; Mask the raw material to six bits, double the index and zero-extend through B.
08:D025   8  16   ASL A
08:D026   8  16   XBA
08:D027   8  16   LDA #$00
08:D029   8  16   XBA
08:D02A   8  16   TAX
08:D02B   8  16   JSR ($D044,X)     ; JSR through $08:D044 with X=$007C for $3E or $007E for $3F.
```

### 08:D116

Ceiling $3E requests two only in player context.

```asm
; Source    M   X   Instruction       Interpretation
08:D116   8  16   LDA $1F2E
08:D119   8  16   BEQ $08:D12C      ; Z set skips the player request and still corrects position.
08:D11B   8  16   LDA #$02
08:D11D   8  16   STA $09FE         ; Write the pre-armor health cost.
08:D120   8  16   BRA $08:D12C      ; Join the shared correction and immunity gate.
```

### 08:D122

Ceiling $3F requests 127.

```asm
; Source    M   X   Instruction       Interpretation
08:D122   8  16   LDA $1F2E
08:D125   8  16   BEQ $08:D12C      ; Z set bypasses the request for other actors.
08:D127   8  16   LDA #$7F
08:D129   8  16   STA $09FE         ; Replace the cost with $7F for this material.
```

### 08:D12C

Apply the ceiling correction before immunity.

```asm
; Source    M   X   Instruction       Interpretation
08:D12C   8  16   JSR $D0DC         ; Reload X from $2C and correct integer Y with $11 minus local depth.
08:D12F   8  16   LDA $1F2E
08:D132   8  16   BEQ $08:D14B      ; No player context means a collision result without a player reaction.
08:D134   8  16   LDA $09E9
08:D137   8  16   AND #$40
08:D139   8  16   STA $1F2D         ; Copy player facing bit six into $1F2D.
08:D13C   8  16   STZ $A7,X         ; Clear the slot word at +$A7 before testing immunity.
08:D13E   8  16   STZ $A8,X
08:D140   8  16   LDA $0A62
08:D143   8  16   BNE $08:D14B      ; Any nonzero immunity byte skips damage but still reports contact.
08:D145   8  16   JSL $08DBE4       ; Apply the shared reaction, mitigation and health update.
08:D149   8  16   REP #$10          ; Ensure word indices before returning.
08:D14B   8  16   LDA #$01          ; A=1, Z clear. The caller sets the ceiling flag.
08:D14D   8  16   RTS
```

### 08:D18C

Bind both floor entries to the floor directory.

```asm
; Source    M   X   Instruction       Interpretation
08:D18C   8  16   LDX $28
08:D18E   8  16   JSR ($D1AA,X)     ; JSR through $08:D1AA at the doubled six-bit material index.
```

### 08:D509

Floor $3E requests two before checking depth.

```asm
; Source    M   X   Instruction       Interpretation
08:D509   8  16   LDA $1F2E
08:D50C   8  16   BEQ $08:D51F      ; A nonplayer probe skips the cost and still tests geometry.
08:D50E   8  16   LDA #$02
08:D510   8  16   STA $09FE         ; The raw cost can be visible even if the upcoming depth check fails.
08:D513   8  16   BRA $08:D51F      ; Join the common depth test.
```

### 08:D515

Floor $3F requests 127 before the same depth check.

```asm
; Source    M   X   Instruction       Interpretation
08:D515   8  16   LDA $1F2E
08:D518   8  16   BEQ $08:D51F      ; Z set skips the cost.
08:D51A   8  16   LDA #$7F
08:D51C   8  16   STA $09FE         ; The shared damage handler consumes this only after acceptance.
```

### 08:D51F

Resolve the two-pixel offset before the common solid-floor adjustment.

```asm
; Source    M   X   Instruction       Interpretation
08:D51F   8  16   LDA $08
08:D521   8  16   AND #$7F
08:D523   8  16   STA $00           ; Keep the low seven bits of the lookahead byte.
08:D525   8  16   LDA $0E
08:D527   8  16   SEC
08:D528   8  16   SBC $00           ; Subtract that amount from the local vertical sample.
08:D52A   8  16   CMP #$02
08:D52C   8  16   BPL $08:D531      ; BPL accepts a difference of at least two in the ordinary probe range.
08:D52E   8  16   JMP $D351         ; Reject with A=0 and Z set, leaving any earlier request byte intact.
```

### 08:D531

Adjust floor depth, correct the slot and check immunity.

```asm
; Source    M   X   Instruction       Interpretation
08:D531   8  16   DEC $0E           ; Remove the two extra pixels before the solid-floor helper.
08:D533   8  16   DEC $0E
08:D535   8  16   JSR $D242         ; Reload X from $2C, adjust integer Y and clear +$2F.
08:D538   8  16   LDA $1F2E
08:D53B   8  16   BEQ $08:D554      ; When the player flag is absent skip all reaction work.
08:D53D   8  16   LDA $09E9
08:D540   8  16   AND #$40
08:D542   8  16   STA $1F2D         ; Record the player facing bit for the response.
08:D545   8  16   STZ $A7,X         ; Clear the word at +$A7 before immunity.
08:D547   8  16   STZ $A8,X
08:D549   8  16   LDA $0A62
08:D54C   8  16   BNE $08:D554      ; A nonzero $0A62 bypasses damage while preserving contact.
08:D54E   8  16   JSL $08DBE4       ; Use the same player damage path as for ceiling and wall spikes.
08:D552   8  16   REP #$10          ; Return with 16-bit indices.
08:D554   8  16   LDA #$01          ; A=1 signals contact. The caller ORs bit two into +$2B.
08:D556   8  16   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-checkpoint-loader.md`
- `docs/parity/native-code/x2/x2-spin-wheel.md`
- `docs/parity/native-code/x2/x2-terrain-slopes.md`
- `docs/parity/native-code/x2/x2-service-08ceb5.md`
- `docs/parity/native-code/x2/x2-service-08dc3c.md`
- `docs/parity/native-code/x2/x2-body-giga-crush.md`
- `docs/parity/native-code/x2/x2-shared-00d4bb.md`
- `docs/parity/native-code/x3/x3-shared-04c8e4.md`
- `tools/parity/test_x3_collision_dynamic.py`
- `tools/parity/native_layouts.py`
- `XSharpShared/Engine/Collision/CollisionData.cs`
- `XSharpShared/Engine/Consts.cs`
- `XSharp/Engine/Entities/Player.cs`
- `tools/parity/test_x2_bank08_spikes.py`

## Open questions

- The spike_damage regression loads static foregrounds and uses the $06:A153 descriptor, current and previous player coordinates, 16 HP and one ordinary terrain pass with the global and local skip gates open. The 384 supported $3E cells are distributed across stages 0,1,4,9 as 8,30,325,21. The count omits stage nine map words $04FE and $0BFE, beyond the reviewed 1,024-entry material range. Dynamic changes and ability to enter each location in normal play remain separate questions.
- On stage nine the inputs (1816,1073), (1816,1137), (1829,1096) and (2010,1448) cover down, up, left and right. Move one integer pixel into each test from the opposite side. Corrected positions are (1816,1073), (1816,1138), (1830,1096), (2009,1448), with respective flags 4,8,2,1. A downward test at Y=1072 already requests two but fails the floor threshold. It produces no floor flag and leaves HP unchanged. The global $1F2B and local $0A3C gates can instead prevent the request entirely.
- Health reaches 14 normally, 15 with $1FD0 bit two and 16 when immune in all seven tested routes. The shared $08:DBE4 service marks the changed health byte, increments $0A08 and selects command $8E for these surviving hits. The existing HUD pass at $00:D4A7 consumes the marker once on the stage-nine floor and ceiling tests. A controlled $3F case requests 127 and depletes the supplied 16 HP even with body armor. The sister floor comparison in test_x3_collision_dynamic.py fixes the raw $3E requests for X1, X2 and X3 at 8, 2 and 2 respectively.
- The engine constant NON_LETHAN_SPIKE_DAMAGE is four. Separate X2-profile Player.Tick probes on synthetic floor and wall geometry measured 12 HP without armor, 13 with body armor and 16 with immunity. The native result differs before mitigation. The controlled engine ceiling case initially retained 16 HP, so compare the path to Player.OnBlockedUp as well as the amount. The original foreground tests establish CPU contact and HUD state. They do not compare rendered frames or prove the stage collision representation in XSharp.

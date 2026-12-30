# X2 — Slidame ladder approaches before and after the foreground closes

X2 USA, $08:B334 at headerless file offset $043334. The same ladder remains usable below the shaft after the body parks. The map cell directly above its top changes to material $3B. Holding Up first stops when the earlier head sample reaches that cell. Down still works. Fresh Jump requests falling. An earlier return to the opening on Counter Hunter I marker 40 instead takes lethal damage from one moving side.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player at D=$09D8 | +$1C | 2 | Signed upward velocity, including the blocked zero. | `08:B324`, `08:B34D`, `08:B35E`, `08:B397` |
| Low WRAM | $1FD0 | 2 | Both bits in mask $000A allow speed doubling. | `08:B353` |
| Player at D=$09D8 | +$29 | 2 | Signed X and Y displacements for the next material request. | `08:B32E`, `08:B332`, `08:B362`, `08:B385` |
| Player at D=$09D8 | +$37 | 1 | Held vertical directions in bits two and three. | `08:B328`, `08:B340`, `08:B36F` |
| Player at D=$09D8 | +$3B | 1 | Jump edge in bit seven. | `08:B378` |
| Player at D=$09D8 | +$64 | 1 | Ladder marker cleared on dismount. | `08:B37E` |
| Low WRAM | $0A04 | 1 | The lower two bits alone count horizontal contact. | `01:ADB0` |
| WRAM bank $7E | $4FF6 | 2 | Intro marker 56, at (6584,767). Tile index in the cell immediately above the ladder top. | `2A:A8C4` |
| WRAM bank $7E | $8972 | 2 | Counter Hunter I marker 55, at (1432,3775). Tile index in the cell immediately above the ladder top. | `2A:A8C4` |
| WRAM bank $7E | $692C | 2 | Counter Hunter I marker 40, at (872,2975). Tile index in the cell immediately above the ladder top. | `2A:A8C4` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `2A:A8C9` | `EF A8` | `2A` | `2A:A8EF` | `2A:A8C8` | After the map write. |
| `08:B335` | `27 C3` | `08` | `08:C327` | `08:B334` | Head sample. |
| `08:B365` | `27 C3` | `08` | `08:C327` | `08:B364` | Center sample. |
| `08:B376` | `CB BA` | `08` | `08:BACB` | `08:B375` | Request the top transition. |
| `08:B381` | `25 BA` | `08` | `08:BA25` | `08:B380` | Dismount to fall. |
| `08:B388` | `27 C3` | `08` | `08:C327` | `08:B387` | Lower sample. |
| `08:B39C` | `15 C6` | `08` | `08:C615` | `08:B39B` | Integrate vertical velocity. |
| `08:B3A1` | `57 B9` | `08` | `08:B957` | `08:B3A0` | Select presentation after motion. |
| `08:BA2A` | `64 C6` | `08` | `08:C664` | `08:BA29` | Store action $08 and reset the phase. |
| `08:BAD0` | `64 C6` | `08` | `08:C664` | `08:BACF` | Store action $26 and reset the phase. |
| `08:C32E` | `5C CB 08` | encoded | `08:CB5C` | `08:C32D` | Read the map under the current offsets. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 2A:A8BE

Map worker with M16/X16. The watched writes belong to layer zero.

```asm
; Source    M   X   Instruction       Interpretation
2A:A8BE  16  16   CLC
2A:A8BF  16  16   ADC $28
2A:A8C1  16  16   TAX               ; Use the returned byte displacement for X.
2A:A8C2  16  16   LDA ($24)         ; Load the tile index from the current recipe.
2A:A8C4  16  16   STA $7E2800,X     ; At the sampled columns, replace $0000 by $0004 in the Intro and $0089 by $000C in Counter Hunter I. The effective addresses and visits are checked against both CPU registers and WRAM.
2A:A8C8  16  16   JSR $A8EF         ; The map store has already occurred before this call.
```

### 08:B324

Ladder $2A substate one. D on the player, DBR $06, M8/X8.

```asm
; Source    M   X   Instruction       Interpretation
08:B324   8   8   STZ $1C           ; Clear both bytes of vertical speed before deciding direction.
08:B326   8   8   STZ $1D
08:B328   8   8   LDA $37
08:B32A   8   8   BIT #$08
08:B32C   8   8   BEQ $08:B33B      ; Up needs a separate test. Down alone goes straight to speed selection.
08:B32E   8   8   STZ $29           ; No horizontal displacement.
08:B330   8   8   LDA #$EA
08:B332   8   8   STA $2A           ; Probe at Y minus 22.
08:B334   8   8   JSR $C327         ; Read the cell at the previous integer position with this signed offset.
08:B337   8   8   CMP #$33          ; The 24th Up call after parking sees $13. The 25th sees $3B.
08:B339   8   8   BCS $08:B351      ; The latter meets the unsigned $33 threshold and bypasses the speed store.
08:B33B   8   8   REP #$10
08:B33D   8  16   LDX #$FE88        ; Prepare downward speed 376/256.
08:B340   8  16   LDA $37
08:B342   8  16   BIT #$0C
08:B344   8  16   BEQ $08:B34F      ; Neither key skips the store.
08:B346   8  16   BIT #$04
08:B348   8  16   BNE $08:B34D      ; Down keeps the negative word.
08:B34A   8  16   LDX #$0178        ; Up alone loads the positive word.
08:B34D   8  16   STX $1C           ; Store both bytes even with byte A.
08:B34F   8  16   SEP #$10
```

### 08:B351

Second ladder probe at the center.

```asm
; Source    M   X   Instruction       Interpretation
08:B351   8   8   REP #$20
08:B353  16   8   LDA $1FD0
08:B356  16   8   AND #$000A
08:B359  16   8   CMP #$000A
08:B35C  16   8   BNE $08:B360      ; The main runs have neither required bit. The separate first-step control has both.
08:B35E  16   8   ASL $1C           ; Double the stored speed from 376 to 752 in the positive control.
08:B360  16   8   SEP #$20
08:B362   8   8   STZ $2A           ; Reset the Y offset.
08:B364   8   8   JSR $C327
08:B367   8   8   CMP #$00
08:B369   8   8   BEQ $08:B37E      ; A missing center can end the climb before the Jump check.
08:B36B   8   8   CMP #$13
08:B36D   8   8   BNE $08:B378      ; The blocked ascent stays on ordinary $12 ladder material.
08:B36F   8   8   LDA $37
08:B371   8   8   BIT #$08
08:B373   8   8   BEQ $08:B378
08:B375   8   8   JMP $BACB         ; The earlier return reaches $13 under the center and requests action $26.
```

### 08:B378

The player can still dismount below the changed cell.

```asm
; Source    M   X   Instruction       Interpretation
08:B378   8   8   LDA $3B
08:B37A   8   8   BIT #$80          ; Check the new Jump edge, independent of held Up.
08:B37C   8   8   BEQ $08:B383
08:B37E   8   8   STZ $64           ; Clear the ladder marker.
08:B380   8   8   JMP $BA25         ; Request falling immediately. Climbing and ground jumping are separate dispatches.
```

### 08:B383

Probe below after a held climb without a fresh edge.

```asm
; Source    M   X   Instruction       Interpretation
08:B383   8   8   LDA #$10
08:B385   8   8   STA $2A           ; Look sixteen pixels below the current center.
08:B387   8   8   JSR $C327
08:B38A   8   8   CMP #$3B
08:B38C   8   8   BNE $08:B393      ; The late $12 result takes the timer path.
```

### 08:B393

Shooting timer and movement.

```asm
; Source    M   X   Instruction       Interpretation
08:B393   8   8   LDA $50
08:B395   8   8   BPL $08:B39E      ; A negative timer admits movement.
08:B397   8   8   LDA $1D
08:B399   8   8   BEQ $08:B3A3      ; The ceiling-suppressed high velocity byte is zero.
08:B39B   8   8   JSR $C615         ; When allowed, integrate exactly one step.
08:B39E   8   8   LDA #$6B
08:B3A0   8   8   JMP $B957         ; Tail-call the selector service.
```

### 08:B3A3

No displacement.

```asm
; Source    M   X   Instruction       Interpretation
08:B3A3   8   8   RTS               ; Keep the previous fraction.
```

### 08:BA25

Fall request after pressing Jump on the ladder.

```asm
; Source    M   X   Instruction       Interpretation
08:BA25   8   8   SEP #$30
08:BA27   8   8   LDA #$08
08:BA29   8   8   JSR $C664         ; Select $08/00 without a vertical jump impulse.
08:BA2C   8   8   LDA #$08
08:BA2E   8   8   STA $2F           ; Set the support-loss byte to eight.
08:BA30   8   8   RTS
```

### 08:BACB

Top transition on the earlier ascent.

```asm
; Source    M   X   Instruction       Interpretation
08:BACB   8   8   SEP #$30
08:BACD   8   8   LDA #$26
08:BACF   8   8   JMP $C664         ; Select $26 with a clear substate.
```

### 08:C327

Material helper with the shared suppression bit clear.

```asm
; Source    M   X   Instruction       Interpretation
08:C327   8   8   LDA $7E
08:C329   8   8   BIT #$10
08:C32B   8   8   BNE $08:C332      ; The probe is enabled on each tested ascent.
08:C32D   8   8   JSL $08CB5C       ; Query the foreground at the prepared offsets.
08:C331   8   8   RTS
```

### 01:ADB0

Body test after the regular fields, with a word X.

```asm
; Source    M   X   Instruction       Interpretation
01:ADB0   8  16   LDA $0A04
01:ADB3   8  16   AND #$03
01:ADB5   8  16   BEQ $01:ADF3      ; The lower bits select horizontal contact. The protected route below the shaft has neither.
01:ADB7   8  16   LDA $09D9
01:ADBA   8  16   CMP #$02
01:ADBC   8  16   BNE $01:ADCD      ; Outer phase two permits the ladder exception.
01:ADBE   8  16   LDA $09DA
01:ADC1   8  16   CMP #$26
01:ADC3   8  16   BEQ $01:ADD6      ; The marker 40 vertical follow control takes this branch with action $26 and contact $CA.
01:ADC5   8  16   CMP #$28
01:ADC7   8  16   BEQ $01:ADD6
01:ADC9   8  16   CMP #$2A
01:ADCB   8  16   BEQ $01:ADD6      ; The stable camera takes this branch with action $2A and contact $C2. Either reaches $01:ADD6 with only one horizontal bit set.
```

## Sources

- `docs/parity/native-code/x2/x2-camera-scroll.md`
- `docs/parity/native-code/x2/x2-actor-slidame.md`
- `docs/parity/native-code/x2/x2-actor-4f.md`
- `docs/parity/native-code/x2/x2-shared-08bacb.md`
- `docs/parity/native-code/x2/x2-service-08b957.md`
- `docs/parity/native-code/x2/x2-service-08b9c8.md`
- `tools/parity/test_x2_slidame_exit.py`
- `tools/parity/test_x2_slidame_kick.py`
- `tools/parity/test_x2_slidame_pressure.py`
- `tools/parity/test_x2_slidame_contact.py`
- `XSharp.Enemies.X2/Enemies/Functional/Slidame.cs`
- `XSharp.Enemies.X2/Enemies/Functional/SlidameFieldContact.cs`
- `XSharp/Engine/Entities/Player.cs`
- `tools/parity/test_x2_slidame_approach.py`

## Open questions

- The fixture supplies the actual foreground and type 3 marker, body slot, initial scroll at marker minus (128,112), player fall with +$2F=8 and 16 HP, default button mapping, clock and empty queues. Each pass from zero maps a raw pad at $00:E52E and runs $00:CE73 through its own return. The main routes have no later edits to player, actors, map, HP, contact or mode. Each independent control below specifies its intervention. Starts relative to markers 56, 55 and 40 are (0,+63), (−40,+15) and (−40,+31). The initial standing rectangle samples empty materials. The CPU still runs camera follow. The fixture supplies 0 to 256 focus bands on both axes ($1E82 and $1E86 each $0100) and verifies the original scroll after each main visit. A separate initial fork with both limits zero runs the same $00:DE41 on visit one, moves the camera by (+8,+8) and yields the same player state for these first two visits. No claim about camera admission, checkpoint bounds, adjacent events, visibility at these positions, asynchronous work, save restoration, rendering or frame time.
- An independent control on the parked state sets the inventory byte $1FD0 to $0A. Both masked bits are required. The first Up step then advances 752/256, leaving the player 53 + 8/256 below the top in all three cases. This control does not establish that those inventory bits are available in these encounters.
- Raw controls for markers 56, 55 and 40 respectively. Hold Right on visits 6–46, 6–52 and 241–252. Hold Down immediately afterward for 44 visits, then release all buttons. The first neutral visits are 91, 97 and 297. All three retain ladder action $2A, 55 + 248/256 pixels below the top of the $13 cell. The map word over each top changes on 210, 323 or 345. The sampled old material is zero, the new one $3B. The $13 and $12 rows below it survive.
- Return early by holding Up starting one visit after that neutral input. On the first two ladders the 29th Up press selects action $26 on visits 120 and 126. One visit later both retain 16 HP. At marker 40 with stable scroll, visit 323 pushes X from 872 to 876 while the player is still in $2A at Y=2993. The single side queues $8C. A separate vertical follow control reaches $26 before taking lethal damage on visit 327. See the $01:D784 range test for the paired states.
- Wait instead through parking on visits 315, 364 and 385. Six, eight and ten live fields remain. Hold Up beginning on the next visit. All three climbs travel 24 times by 376/256. Their final Y values are 788, 3796 and 2996 plus 184/256. The next head sample, two integer pixels above the top cell, blocks travel. Center and lower samples still return $12. Down moves 376/256 on the next visit. A fresh Jump requests fall without moving, then the player drops 64/256. Keeping Up with Jump additionally requests ladder entry $24 on that second call. This route blocks ascent beneath the shaft while controls remain responsive.
- XSharp master 999a448e642383ac27becbd99b747a622864db12. See docs/parity/cloud-reviews/field-reports-2026-12-27.md B37–B38 and docs/parity/x2-slidame-closed-fields.md at that revision. The comparison is source-only. At Player.cs near lines 2858–2893 the held-Up ladder branch samples the center for TOP_LADDER and otherwise assigns upward EffectiveLadderSpeed. Check the separate native Y−22 comparison against the later world collision pass before changing this branch. The current test does not measure that managed correction. The Jump dismount branch near line 3038 already requests falling. SlidameFieldContact.Crushes allows a single side on ladder actions. No ordinary run from a checkpoint, live graphic comparison or general fix for a trapped player follows from these controls.

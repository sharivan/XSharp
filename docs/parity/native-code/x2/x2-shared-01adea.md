# X2 — Slidame pinch after a fresh ground Jump

X2 USA, $01:ADEA at headerless file offset $00ADEA. At Intro marker 56 and Counter Hunter I markers 55 and 40, fresh Jump at the first paired contact does reach the ordinary impulse setup. Direct damage later in the same pass replaces the pending player action. Afterward a new Jump edge is mapped while death is already counting down.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player at D=$09D8 | +$02 | 2 | Action and phase. The tested fresh edge leaves $06/00 on the pinch, $0C/02 one visit later. | `08:B9CE`, `08:962F`, `08:A641` |
| Player at D=$09D8 | +$3B | 1 | High byte of the mapped edge word. | `08:96EC` |
| Player at D=$09D8 | +$8B | 1 | Death delay. Remains live after the impulse is superseded. | `08:A66D`, `08:A687` |
| Low WRAM | $09FE | 1 | Incoming damage byte. | `01:ADEC`, `08:DBF9` |
| Low WRAM | $09FF | 1 | HP and result marker, with three observed writes on the pinch. | `08:DC14`, `08:DC1B`, `08:DC2A` |
| Low WRAM | $0A04 | 1 | Player solid contacts including the side publication. | `01:ADCD` |
| Low WRAM | $0A7B | 1 | Pending action, equivalent to player +$A3. | `08:DBF1`, `08:DC20`, `08:962D` |
| Low WRAM | $1F25 | 7 | Updated scheduler gates. | `08:A651`, `08:A654`, `08:A657`, `08:A661` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:E558` | `6B E5` | `00` | `00:E56B` | `00:E557` | Map six buttons. |
| `08:96F3` | `B5 D5 08` | encoded | `08:D5B5` | `08:96F2` | Sample space above the player. |
| `08:96F9` | `C8 B9` | `08` | `08:B9C8` | `08:96F8` | Stationary Jump preparation. |
| `08:B9DB` | `64 C6` | `08` | `08:C664` | `08:B9DA` | Reset action phase. |
| `08:B9DE` | `74 BE` | `08` | `08:BE74` | `08:B9DD` | Initialize ordinary movement. |
| `08:B9E1` | `69 C6` | `08` | `08:C669` | `08:B9E0` | Restore the air speed. |
| `01:ADF0` | `E4 DB 08` | encoded | `08:DBE4` | `01:ADEF` | Direct player damage. |
| `08:9616` | `9E B9` | `08` | `08:B99E` | `08:9615` | Filter the pending action. |
| `08:961F` | `64 C6` | `08` | `08:C664` | `08:961E` | Store action $0C. |
| `08:A665` | `00 C4` | `08` | `08:C400` | `08:A664` | Common death preparation. |
| `08:9640` | `32 A6` | `08` | `08:A632` | `08:9631` | Player death dispatch. |
| `08:A637` | `3F A6` | `08` | `08:A63F` | `08:A634` | First death update. |
| `08:A639` | `7D A6` | `08` | `08:A67D` | `08:A634` | Delayed death updates. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:E550

D zero, DBR $06. Finish mapping the pad before the player and object scheduler.

```asm
; Source    M   X   Instruction       Interpretation
00:E550   8   8   LDA $A9           ; The raw pad high byte includes Jump at bit seven.
00:E552   8   8   AND #$0F
00:E554   8   8   STA $0A0F
00:E557   8   8   JSR $E56B         ; Merge the default assignments installed at $00:82A7.
00:E55A   8   8   REP #$20
00:E55C  16   8   LDA $0A10
00:E55F  16   8   EOR #$FFFF        ; Invert the previous held word.
00:E562  16   8   AND $0A0E         ; Leave only rising edges.
00:E565  16   8   STA $0A12         ; Publish both bytes. Holding Jump on the next visit supplies no second edge.
00:E568  16   8   SEP #$20
00:E56A   8   8   RTS               ; Return with byte registers.
```

### 08:96EC

Idle ground path with D on the player.

```asm
; Source    M   X   Instruction       Interpretation
08:96EC   8   8   LDA $3B           ; Read the high edge byte.
08:96EE   8   8   BIT #$80
08:96F0   8   8   BEQ $08:96FB      ; No edge follows the ordinary ground path.
08:96F2   8   8   JSL $08D5B5       ; Check the world ceiling.
08:96F6   8   8   BCS $08:96FB      ; Carry stays clear on all three tested floors before the paired overlap.
08:96F8   8   8   JMP $B9C8         ; Select the impulse. There is no immediate $08:9827 jump movement from this caller.
```

### 08:B9C8

Normal stationary impulse, with +$55 clear.

```asm
; Source    M   X   Instruction       Interpretation
08:B9C8   8   8   SEP #$30
08:B9CA   8   8   LDA #$08
08:B9CC   8   8   STA $2F           ; Set the support-loss byte to eight.
08:B9CE   8   8   LDA $02
08:B9D0   8   8   CMP #$04
08:B9D2   8   8   BEQ $08:B9E3      ; The sustained walking case is separate.
08:B9D4   8   8   LDA $55
08:B9D6   8   8   BNE $08:BA14      ; The nonwalking dash latch is clear here.
08:B9D8   8   8   LDA #$06
08:B9DA   8   8   JSR $C664         ; Install $06/00 on the player.
08:B9DD   8   8   JSR $BE74         ; Load the ordinary upward speed, 1363 subpixels per update.
08:B9E0   8   8   JMP $C669         ; Restore the ordinary air speed and return through the player caller.
```

### 01:ADCD

After both field visits, D is on the Slidame body. Normal player actions require both horizontal bits.

```asm
; Source    M   X   Instruction       Interpretation
01:ADCD   8  16   LDA $0A04         ; Read contact $83 from the absolute player address.
01:ADD0   8  16   AND #$03
01:ADD2   8  16   CMP #$03
01:ADD4   8  16   BNE $01:ADF3      ; The preceding single side alone did not reach the damage store.
01:ADD6   8  16   SEP #$20
01:ADD8   8  16   REP #$10
01:ADDA   8  16   LDX $39           ; Fetch the left side pointer as a word.
01:ADDC   8  16   LDA $0037,X
01:ADDF   8  16   LDX $3B
01:ADE1   8  16   AND $0037,X       ; AND with the right side flags.
01:ADE4   8  16   SEP #$10
01:ADE6   8   8   AND #$01
01:ADE8   8   8   BNE $01:ADF3      ; Skip if both low stop bits are set. The two moving sides here admit damage.
01:ADEA   8   8   LDA #$32          ; Prepare 50 damage.
01:ADEC   8   8   STA $09FE         ; Store the amount even though the new jump impulse is still present.
01:ADEF   8   8   JSL $08DBE4       ; Apply damage in byte widths before the scheduler returns.
```

### 08:DBE4

Direct damage entry. DBR still $06. Player fields are absolute, independent of the caller's direct page.

```asm
; Source    M   X   Instruction       Interpretation
08:DBE4   8   8   PHP               ; Preserve the caller status.
08:DBE5   8   8   SEP #$30
08:DBE7   8   8   INC $0A08
08:DBEA   8   8   LDA #$08
08:DBEC   8   8   STA $0A07
08:DBEF   8   8   LDA #$8E
08:DBF1   8   8   STA $0A7B         ; Queue ordinary hurt $8E first.
08:DBF4   8   8   LDA #$80
08:DBF6   8   8   TRB $0A7D         ; Clear the saved-phase override.
08:DBF9   8   8   LDA $09FE
08:DBFC   8   8   BEQ $08:DC2F      ; The amount is nonzero.
08:DBFE   8   8   STA $0000
08:DC01   8   8   LDA $1FD0
08:DC04   8   8   BIT #$04
08:DC06   8   8   BEQ $08:DC0B      ; Body armor is absent, so use the full amount.
```

### 08:DC0B

Unsigned current HP with marker removed, followed by a byte subtraction.

```asm
; Source    M   X   Instruction       Interpretation
08:DC0B   8   8   LDA $09FF
08:DC0E   8   8   AND #$7F
08:DC10   8   8   SEC
08:DC11   8   8   SBC $0000         ; 16 minus 50 wraps to $DE.
08:DC14   8   8   STA $09FF         ; The intermediate result reaches WRAM.
08:DC17   8   8   BEQ $08:DC1B
08:DC19   8   8   BPL $08:DC2F      ; N is set even though this is a nonzero difference.
08:DC1B   8   8   STZ $09FF         ; Clamp HP to zero.
08:DC1E   8   8   LDA #$8C
08:DC20   8   8   STA $0A7B         ; Replace $8E by $8C.
08:DC23   8   8   LDA #$80
08:DC25   8   8   TRB $0A7D
08:DC28   8   8   LDA #$80
08:DC2A   8   8   TSB $09FF         ; Mark HP as $80 for this result.
08:DC2D   8   8   PLP               ; Restore status. The player action remains $06/00 for the rest of this encounter pass.
```

### 08:9611

The next active player call occurs before either field can offer a new jump.

```asm
; Source    M   X   Instruction       Interpretation
08:9611   8   8   LDA $A3
08:9613   8   8   BPL $08:962F      ; The request sign bit forces the filter call.
08:9615   8   8   JSR $B99E
08:9618   8   8   BEQ $08:962F      ; The pending $8C is admitted.
08:961A   8   8   LDA $A3
08:961C   8   8   AND #$7F          ; Strip the sign bit.
08:961E   8   8   JSR $C664         ; Select $0C/00 in place of the jump.
08:9621   8   8   LDA $A5
08:9623   8   8   BPL $08:962D      ; No saved phase applies.
```

### 08:962D

Consume the request then dispatch by byte offset.

```asm
; Source    M   X   Instruction       Interpretation
08:962D   8   8   STZ $A3           ; Clear the accepted request.
08:962F   8   8   LDX $02
08:9631   8   8   JMP ($9634,X)     ; Read the bank-local word at $08:9640 for action $0C.
```

### 08:A632

Death's own table dispatch.

```asm
; Source    M   X   Instruction       Interpretation
08:A632   8   8   LDX $03
08:A634   8   8   JMP ($A637,X)     ; New action means offset zero. Later calls use offset two.
```

### 08:A63F

Initial death dispatch.

```asm
; Source    M   X   Instruction       Interpretation
08:A63F   8   8   LDA #$02
08:A641   8   8   STA $03           ; Set substate two.
08:A643   8   8   LDA $87
08:A645   8   8   BIT #$10
08:A647   8   8   BEQ $08:A64C      ; No optional +$87 bit-four call in these trials.
```

### 08:A64C

Arm the scheduler restrictions and delay.

```asm
; Source    M   X   Instruction       Interpretation
08:A64C   8   8   REP #$20
08:A64E  16   8   LDA #$0101
08:A651  16   8   STA $1F25         ; Set both $1F25 and $1F26 to one.
08:A654  16   8   STA $1F27
08:A657  16   8   STA $1F29         ; The six bytes through $1F2A now all equal one.
08:A65A  16   8   LDA #$9609
08:A65D  16   8   STA $31
08:A65F  16   8   SEP #$20
08:A661   8   8   STA $1F2B         ; Low A still holds nine. Store a single byte at $1F2B.
08:A664   8   8   JSR $C400
08:A667   8   8   STZ $6B
08:A669   8   8   STZ $58
08:A66B   8   8   LDA #$1E
08:A66D   8   8   STA $8B           ; Thirty updates remain. The two following calls count 29 and 28.
08:A66F   8   8   STA $64
```

### 08:A687

Death countdown on the held and renewed inputs.

```asm
; Source    M   X   Instruction       Interpretation
08:A687   8   8   DEC $8B           ; Decrement even when a new Jump edge is present.
08:A689   8   8   BNE $08:A67C      ; Nonzero returns without reentering ground admission.
```

## Sources

- `docs/parity/native-code/x2/x2-camera-scroll.md`
- `docs/parity/native-code/x2/x2-actor-slidame.md`
- `docs/parity/native-code/x2/x2-shared-00e56b.md`
- `docs/parity/native-code/x2/x2-service-08b9c8.md`
- `docs/parity/native-code/x2/x2-service-08dc3c.md`
- `docs/parity/native-code/x2/x2-player-states.md`
- `docs/parity/native-code/x2/x2-pool-f653-0e.md`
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
- Single contact first appears at visits 289, 259 and 280. On the two Counter Hunter I approaches Left and Jump on the next visit set the impulse. One update later Y has risen from 3759 or 2959 plus 128/256 to 3754 or 2954 plus 109/256. That control ends after the first movement.
- Starting again from the neutral path, wait until visit 290, 339 or 360. Neutral, fresh Jump, Jump with Left and Jump with Right all leave the player centered at X=6528, 1408 or 896 and 16 HP becomes zero with the result marker. The three Jump branches end the visit with upward speed 1363/256. The next scheduler call enters death without using this speed for a jump displacement. On the third later call a renewed Jump edge still leaves death active. This proves a lethal case, without identifying the reported living lockup.
- XSharp master 999a448e642383ac27becbd99b747a622864db12. See docs/parity/cloud-reviews/field-reports-2026-12-27.md B37–B38 and docs/parity/x2-slidame-closed-fields.md at that revision. The comparison is source-only. X2SlidameReachabilityTests.SlidameNeutralApproachKeepsXOnTheFloorUntilThePairedCrush expects the same integer Y, final X and zero health on the neutral calls. Slidame.ApplyCrush subtracts directly while SlidameFieldContact.Crushes excludes a pair of stopped sides. The current CPU controls add active edges and the death handoff beyond the neutral endpoint. They do not exercise the managed response after zero HP.

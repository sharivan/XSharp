# X2 — Crystal Snail defeat, task publication and the eight stage clocks

Entry `$07:BD4A` at file offset `$03BD4A` in the unheadered image. X2 USA. Type three ID $1D, D at the body, DBR=$06, M8 X8, decimal clear. $07:B630 enters the common damage receiver. On a lethal result $07:B638 clears $1F24, selects body mode four, resets both nested offsets and +$33, and writes four to $1F1D. Selector $18 becomes $17 if +$3A is negative. Terrain precedes submission. Each subsequent $07:BD4A visit pretests the sign of +$33 and jumps straight to the shared machine until completion. No additional pose tick runs in this callback. Completing outside stage $0C increments $1F36 and grants $40 at $1FBB.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D at body | +$01 | 1 | Body mode four dispatches here. | `07:B3D3` |
| D at body | +$33 | 1 | Completion sign checked before advancing the task. | `07:BD4A` |
| Low WRAM | $1FAD | 1 | Stage identifier $0C selects rematch. | `07:BD52` |
| Low WRAM | $1F36 | 1 | Positive stage completion signal. | `07:BD59` |
| Low WRAM | $1FBB | 1 | Ordinary stage-six award $40. | `07:BD5E` |
| Low WRAM | $1FD9 | 1 | Rematch mask bit five. | `07:BD6B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:B3DC` | `4A BD` | `07` | `07:BD4A` | `07:B3D5` | Crystal Snail defeat callback at offset four. |
| `07:BD4F` | `CB BF 2A` | encoded | `2A:BFCB` | `07:BD4E` | Tail directly into the common machine. A new $FF is consumed on the next visit. |
| `07:BD62` | `5C DB 00` | encoded | `00:DB5C` | `07:BD61` | Tail through body retirement. |
| `07:BD66` | `F1 E2 08` | encoded | `08:E2F1` | `07:BD65` | Set the reload fields, including negative $1F36. |
| `07:BD6F` | `5C DB 00` | encoded | `00:DB5C` | `07:BD6E` | Retire the body without granting the ordinary byte. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:B3D3

Body callback dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:B3D3   8   8   LDX $01           ; Read the top-level byte offset.
07:B3D5   8   8   JMP ($B3D8,X)     ; Dispatch through the current program bank. The lethal receiver stores offset four.
```

### 07:BD4A

Pretest the completion byte.

```asm
; Source    M   X   Instruction       Interpretation
07:BD4A   8   8   LDA $33           ; Shared status one suppresses presentation but still needs updates.
07:BD4C   8   8   BMI $07:BD52      ; Only a negative value exits the machine.
07:BD4E   8   8   JML $2ABFCB       ; Tail directly into the common machine. A new $FF is consumed on the next visit.
```

### 07:BD52

Choose the ordinary room completion.

```asm
; Source    M   X   Instruction       Interpretation
07:BD52   8   8   LDA $1FAD         ; Read the stage byte.
07:BD55   8   8   CMP #$0C
07:BD57   8   8   BEQ $07:BD65      ; Stage $0C takes the rematch route.
07:BD59   8   8   INC $1F36         ; Advance the ordinary stage signal.
07:BD5C   8   8   LDA #$40
07:BD5E   8   8   STA $1FBB         ; Publish the $40 completion byte.
07:BD61   8   8   JML $00DB5C       ; Tail through body retirement.
```

### 07:BD65

Signal rematch reload and retire.

```asm
; Source    M   X   Instruction       Interpretation
07:BD65   8   8   JSL $08E2F1       ; Set the reload fields, including negative $1F36.
07:BD69   8   8   LDA #$20
07:BD6B   8   8   TSB $1FD9         ; Merge the sixth stage bit without disturbing earlier clears.
07:BD6E   8   8   JML $00DB5C       ; Retire the body without granting the ordinary byte.
```

## Sources

- `docs/parity/native-code/x2/x2-boss-damage.md`
- `docs/parity/native-code/x2/x2-shared-2ac082.md`
- `docs/parity/native-code/x2/x2-shared-0093a8.md`
- `docs/parity/native-code/x2/x2-boss-victory.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-12.md`
- `tools/parity/test_x2_bank00_defeat.py`
- `XSharp/Engine/Entities/Enemies/Bosses/Boss.cs`
- `docs/parity/native-code/x2/x2-crystal-snail.md`
- `docs/parity/native-code/x2/x2-shared-15f9d3.md`
- `docs/parity/native-code/x2/x2-pool-f653-09.md`
- `docs/parity/native-code/x2/x2-pool-f653-02.md`
- `docs/parity/native-code/x2/x2-actor-4b.md`
- `docs/parity/native-code/x2/x2-morph-moth.md`
- `docs/parity/native-code/x2/x2-actor-3c.md`
- `docs/parity/native-code/x2/x2-magna-centipede.md`
- `docs/parity/native-code/x2/x2-wire-sponge.md`
- `docs/parity/native-code/x2/x2-flame-stag.md`
- `docs/parity/native-code/x2/x2-bubble-crab.md`
- `docs/parity/native-code/x2/x2-overdrive-ostrich.md`
- `XSharp.Bosses.X2/Controllers/CrystalSnailControl.cs`
- `XSharp.Bosses.X2/CrystalSnail.cs`
- `tools/parity/test_x2_boss_victory.py`

## Open questions

- The linked test uses a genuine buster launch in $10D8. For each stage 01..08 seed active type-three $0D18 with the indicated vulnerable descriptor, positive player HP and boss HP one. At t0 the aligned hit reaches $08:DA9B. Body HP writes are $01 then zero at $08:DB28 then $80 at $08:DB36. $1F30 retains $10D8. At HP 24 the result is $97, and moving the shot 78 pixels right leaves HP one unchanged. This exercises the receiver and its tail independently of the preceding AI. Moth uses the adult successor of event 158. Flame Stag uses Y=560.
- The first defeat-pose packet for stages 01..08 appears at t1,2,0,1,1,0,0,0. Pointers copied by $00:D42A into $6227..29 are respectively $0F:FB33, $0F:AE3C, $0E:ECD7, $10:9A2C, $0F:C84D, $0E:CB8A, $0F:F0FB and $10:D067. Crystal Snail snaps from X=5584 to 5586. Its separated control gives $0E:D64E. Wire and Stag also submit their prior poses at t0. The CPU reaches the $7E:2680 command with device reads held at zero. These are queue observations. Actual Cx4 output, OAM and visibility require separate measurement.
- Under continuous admission with player grounded, $2A:BFCB first runs at t2,2,1,1,1,1,1,1. Release follows after 60 visits. Registration R at $2A:C016 occurs at t63,63,62,89,62,62,62,62. Moth first meets the floor at t102 and double-submits at t2. Wire weapon $0B settles at t78, splits at 108, emits a fragment at 114 and finishes drifting at 174, so R moves to 175. Weapon $14 retains the ordinary schedule. These numbers depend on the fixture positions, map and active callbacks.
- R stores task word $0101 and entry $93A8 at $0050..53. Slot $20 runs after the body in slot zero. The first dispatch saves a wait of two and a return to $00:93D3. Elapsed 0,62,154,246,368,488,520 publish $0058=0,1,2,3,4,5,$FF. The body sees these one visit later. The test joins the previously measured waits to admitted actor visits and runs all 32 final palette steps with only the delay hook. At R+519 sample words $0300 and $0480 are $1655 and $7C21. At R+520 they return to $1234 and $7C00, $0400 stays unchanged, $A1 is set and the transfer path consumes it at $7E:2093. CGRAM visibility is a later boundary.
- First burst request at $15:F9E3 occurs at R+1. It costs three random draws including the command choice even with no slots free. A separate $09/$80 request at $2A:C0E3 needs status below three and $09CC divisible by four. With $09CC=t its first opportunity is (R+4) rounded down to a multiple of four. Successful allocation costs two draws before the burst. At coincidence with one free slot this effect takes it and $02/$05 fails. With two free, both can submit on the ensuing $00:D008 scan. No visual identity for either effect is inferred from timing alone.
- The normal body sees status five at R+489 and $FF at R+521. After a further 60 visits the shared code stores $FF at +$33. Pretest callbacks raise $1F36 at R+582. Moth tests after the call, gaining one visit. Thus V is 644,645,644,671,644,644,644,644 for the eight controlled ordinary kills and 757 for split Wire. $00:990B selects phase eight with 480 remaining on V. On V+1 $08:95DC reaches $08:BA9D and $08:C664 to set player $09DA..DB to $1A/$00. The first $08:B0C2 dispatch is V+2 and gives $1A/$04 when grounded. A terminal stage-$0C control instead writes $1FB4=1, $1F36=$80 and the corresponding bit at $1FD9. Its stage phase is $0E. The test intercepts the command call at $00:8457 and omits rematch traversal.
- CrystalSnailControl selects 23 or 24 and requests a terrain sweep. Its DefeatFinished input comes from the host explosion ending. Boss.ExplosionFinished defaults to 542 on the non-X1 branch. Align the start of that counter, the distinct R event, final status publication, room signal and player visits when testing the engine. A single fixed delay cannot encode all eight measured paths.

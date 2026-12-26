# X2 — Crystal Snail run toward a kicked shell and wall restart

Entry `$07:BD21` at file offset `$03BD21` in the unheadered image. X2 USA. D selects type 3 ID $1D and DBR=$06. The actor wrapper at $00:D211 copies integer X and Y to +$22 and +$24 and clears the display sign before each byte-width dispatch. An unobstructed runner beyond the collection window reaches $07:BD21. Either wall bit instead takes $07:BD03 → $07:BD0F and only resets the local phase. This precedes the distance and shell-floor calls. Combined with the existing $07:BCFF decision in x2-crystal-snail, the new setup and movement continuations explain a reproducible difference from CrystalSnailControl.Retrieve.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $1D at D | +$03 | 1 | Even local phase. | `07:BCC6`, `07:BCD1`, `07:BCE2` |
| Type 3 ID $1D at D | +$0F | 1 | Marker sign for the windup. | `07:BCDC` |
| Type 3 ID $1D at D | +$1A | 2 | Horizontal velocity ±1024 in 8.8 units. | `07:BCF0` |
| Type 3 ID $1D at D | +$39 | 1 | Bit six tested via a word read at +$38. | `07:BCE9` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:BCC9` | `CF BC` | `07` | `07:BCCF` | `07:BCC6` | Running pursuit offset $00. |
| `07:BCCB` | `DC BC` | `07` | `07:BCDC` | `07:BCC6` | Running pursuit offset $02. |
| `07:BCD6` | `90 C6 08` | encoded | `08:C690` | `07:BCD5` | Start animation seventeen. |
| `07:BCDA` | `CD BF` | `07` | `07:BFCD` | `07:BCD9` | Tail call the absolute shell X comparison. It is not repeated at launch. |
| `07:BCF7` | `90 C6 08` | encoded | `08:C690` | `07:BCF6` | Start animation eighteen. |
| `07:BCFB` | `73 C6 08` | encoded | `08:C673` | `07:BCFA` | Advance immediately. The first movement is on the next visit. |
| `07:BD22` | `E3 D9 00` | encoded | `00:D9E3` | `07:BD21` | Integrate the horizontal velocity once. Terrain in the shared tail feeds the next wall check. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:BCC6

Link setup words to the established running dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
07:BCC6   8   8   JMP ($BCC9,X)     ; X is the even phase. The offset-four word and its wall decision are in x2-crystal-snail.
```

### 07:BCCF

Choose facing before the windup.

```asm
; Source    M   X   Instruction       Interpretation
07:BCCF   8   8   LDA #$02
07:BCD1   8   8   STA $03           ; Select local phase two.
07:BCD3   8   8   LDA #$11
07:BCD5   8   8   JSL $08C690       ; Start animation seventeen.
07:BCD9   8   8   JMP $BFCD         ; Tail call the absolute shell X comparison. It is not repeated at launch.
```

### 07:BCDC

Use the stored facing on the terminal marker.

```asm
; Source    M   X   Instruction       Interpretation
07:BCDC   8   8   LDA $0F           ; Read the sign marker.
07:BCDE   8   8   BPL $07:BCFA      ; A nonterminal visit advances only.
07:BCE0   8   8   LDA #$04
07:BCE2   8   8   STA $03           ; Select phase four.
07:BCE4   8   8   REP #$20          ; Widen A.
07:BCE6  16   8   LDA #$0400        ; Assume four pixels right.
07:BCE9  16   8   BIT $38           ; Word BIT reads bit six of +$39 into V.
07:BCEB  16   8   BVS $07:BCF0      ; A rightward launch retains the positive velocity.
07:BCED  16   8   LDA #$FC00        ; Select four pixels left.
07:BCF0  16   8   STA $1A           ; Store the signed velocity.
07:BCF2  16   8   SEP #$20          ; Restore byte A.
07:BCF4   8   8   LDA #$12
07:BCF6   8   8   JSL $08C690       ; Start animation eighteen.
07:BCFA   8   8   JSL $08C673       ; Advance immediately. The first movement is on the next visit.
07:BCFE   8   8   RTS
```

### 07:BD21

Move only after both side bits were clear and the window test failed.

```asm
; Source    M   X   Instruction       Interpretation
07:BD21   8   8   JSL $00D9E3       ; Integrate the horizontal velocity once. Terrain in the shared tail feeds the next wall check.
07:BD25   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-boss-damage.md`
- `docs/parity/native-code/x2/x2-shared-07bd72.md`
- `docs/parity/native-code/x2/x2-shared-07bd97.md`
- `docs/parity/native-code/x2/x2-shared-07bdb4.md`
- `docs/parity/native-code/x2/x2-crystal-snail.md`
- `docs/parity/native-code/x2/x2-service-07bdc6.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/parity/native-code/x2/x2-shared-07be83.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-12.md`
- `docs/parity/native-code/x2/x2-terrain-slopes.md`
- `MegaEDXCore/Research/mmx2-crystal-snail.json`
- `docs/bosses/encounters/X2-CrystalSnail.md`
- `docs/bosses/review/X2-CrystalSnail.md`
- `docs/bosses/review/crystal-snail/README.md`
- `docs/bosses/review/crystal-snail/Contact.md`
- `docs/bosses/review/crystal-snail/Timing.md`
- `docs/bosses/review/crystal-snail/Shell.md`
- `XSharp.Bosses.X2/Controllers/CrystalSnailContact.cs`
- `XSharp.Tests/X2CrystalSnailContactTests.cs`
- `XSharp.Bosses.X2/Controllers/CrystalSnailControl.cs`
- `XSharp.Bosses.X2/Controllers/CrystalSnailTerrain.cs`
- `XSharp.Bosses.X2/CrystalSnail.cs`
- `XSharp.Tests/X2CrystalSnailTerrainTests.cs`
- `XSharp.Tests/X2CrystalSnailControlTests.cs`
- `docs/parity/native-code/x2/x2-pool-f90d-0d.md`
- `XSharp.Bosses.X2/CrystalSnailShell.cs`
- `XSharp.Bosses.X2/Controllers/CrystalSnailShellControl.cs`
- `XSharp.Tests/X2CrystalSnailShellTests.cs`
- `tools/parity/test_x2_bank07_snail_recovery.py`

## Open questions

- recovery_samples starts the stage six actor fixture at (5584,681+76/256), camera (5376,512), facing left with HP 32, exposed for an admitted pose-two Magnet Mine at (5572,681). Clock is (t+1) modulo 256. Each pass runs from $00:CEAB up to $00:CF10. The detached shell at $1318 acts before the boss at $0D18. Each sample records inputs at body dispatch after projectile movement and push, then outputs after the actor pass. Player placement and kick speed are controlled inputs. The test does not run player physics or establish a pad route.
- The mine at t0 takes three HP. The hold cues at 20,36,52,68,84, shell allocation at 100 and wall loss at 145 leave 27 HP. The shell is resting at (5541,686) by t173, clock 174. The run starts facing right at t174, loads +1024 on the marker at t191 and first moves at t192. At t219 place the left-facing player at (5559,687). The negative control uses −512 and the kick uses −768 for that turn, with zero speed at t220. Both push player X to 5565 then 5567. Only −768 requests the kick at $02:DD88 and reaches $02:DD30 on the next pass.
- Control t221 has body X=5526 and a grounded shell at +15. The run flips facing, selects rejoin and clears the projectile header, retaining the separation bit until t222. Ascent begins at t265. With the kick, t221 still tests proximity but the shell is airborne. Phase resets. At t222 the shell X of 5537 selects right. It crosses behind during the hold and reaches 5503 by t239 while the runner launches to the right using the saved facing.
- At t257 the foreground corrects the body to (5597,681+52/256) and stores $05 at +$2B. On t258, clock three, shell (5465,644) airborne, $07:BD03 skips both $07:BFE4 and $07:C090. The first changed phase field is +$03, four to zero. The action stays $16, separated and facing right, with the shell still active. Facing changes at t259. The marker at t276 loads −1024. A directed matrix covers differences −17,−16,15,16, each wall and both floor states. Any side flag takes priority even with a near, grounded shell.
- CrystalSnailControl.Retrieve, running step two, currently enters the Rejoin and RemoveShell arm for a true input.Wall. The CPU regression distinguishes an immediate phase reset from collection. Keep the ordinary no-wall window [−16,16) and its separate airborne reset. The managed actor also maintains a virtual shell under pool pressure. A separate synthetic full-pool control leaves $1F56=$1458 pointing to a slot of ID $0B. A near grounded test on that stale base clears only its first four bytes, preserving the ID and pointer. There is no demonstrated live saturation or alias here.

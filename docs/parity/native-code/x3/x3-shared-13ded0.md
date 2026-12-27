# X3 — Neon Tiger can guard on the release visit, until the decision timer expires

X3 USA stage 08, actor $56. The idle entry $13:DED0 is at headerless offset $09DED0. Mode two selects combat and action zero selects idle at $13:DE4A. The existing x3-neon-tiger review covers the caller and charge action. Only the indexed JSR is repeated here to bind its idle word. This action has an independent substate at +$03. Enter in binary mode with D pointing to the body ($0D18), DBR $06, M8 and X8. The combat caller invokes $04:D8D5 and $02:DF64 first. All normal idle returns resume the post-action weapon scan at $13:DE4D, so changing +$28 in this handler changes the very next response. X is a scratch index. No time elapses between this JSR and the scan in the actor pass.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Neon Tiger direct page | +$02 | 1 | Even combat action. Zero enters idle. A new choice takes effect on the next action pass. | `13:DE4A`, `13:DF19`, `13:DF37` |
| Neon Tiger direct page | +$03 | 1 | Idle byte substate. Values 0, 2 and 4 are not ordinal word indices. | `13:DED0`, `13:DEDD`, `13:DF09`, `13:DF1B`, `13:DF39` |
| Neon Tiger direct page | +$11 | 1 | Bit 6 set for facing right by the tracking helper. Guard preserves this orientation. | `13:DEEA`, `13:DF45` |
| Neon Tiger direct page | +$27 | 1 | Low seven health bits, previous-hit flag in bit 7. | `13:DF27`, `13:DF29`, `13:DF2B` |
| Neon Tiger direct page | +$28 | 1 | Current damage row. $0D guards, $19 is ordinary and the common hit path can temporarily set 1. | `13:DF02`, `13:DF3F` |
| Neon Tiger direct page | +$39 | 1 | Wait counter measured in actor calls. Tracking decrements first and may reload. A later guarded visit can only decrement. | `13:DEE1`, `13:DEEE`, `13:DEFE`, `13:DF45` |
| Neon Tiger direct page | +$3B | 1 | Movement leg counter reset when the new action is selected. | `13:DF3B` |
| Neon Tiger direct page | +$3D | 1 | Reset on the ordinary draw. This handler alone does not establish its subsequent use. | `13:DF1E` |
| Low WRAM | $09DA | 1 | X's live action. $74 suppresses the selection. | `13:DF12`, `13:DF15` |
| Low WRAM | $0A0B | 1 | X's weapon selection. Only zero permits the guard. | `13:DEF2`, `13:DEF5` |
| Low WRAM | $0A55 | 1 | Count of live charged shots. ID 01 increments at $01:898B and ID 03 at $01:8FBE. The request reads its current value. | `13:DEF7`, `13:DEFA` |
| Low WRAM | $1F57 | 1 | Receiver to restore on flash expiry at $02:DF87. Updated alongside +$28 for ordinary and guarded states. | `13:DF04`, `13:DF41` |
| Low WRAM | $09D6 | 2 | Word consumed and updated by the random routine. The returned byte is masked with three. | `13:DF20`, `13:DF24` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `13:DEC0` | `D0 DE` | `13` | `13:DED0` | `13:DE4A` | Action zero enters the idle selector. |
| `13:DED5` | `DB DE` | `13` | `13:DEDB` | `13:DED2` | Step zero sets up the first wait. |
| `13:DED7` | `EA DE` | `13` | `13:DEEA` | `13:DED2` | Step two faces X before decrementing. |
| `13:DED9` | `45 DF` | `13` | `13:DF45` | `13:DED2` | Step four counts down the fixed guard. |
| `13:DEE6` | `67 B9 04` | encoded | `04:B967` | `13:DEE5` | Set ordinary pose. |
| `13:DEEB` | `3F E1 02` | encoded | `02:E13F` | `13:DEEA` | Update orientation from the player coordinate. |
| `13:DF0E` | `67 B9 04` | encoded | `04:B967` | `13:DF0D` | Set guarded pose. |
| `13:DF21` | `35 BE 04` | encoded | `04:BE35` | `13:DF20` | Read and advance the random state. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:ECCF` | `036CCF` | `13:DF2F` | 4 | 1 | 1 | 4 | Keys 0..3 at health below ten. |
| `06:ECD3` | `036CD3` | `13:DF34` | 4 | 1 | 1 | 4 | Keys 0..3 at ten or more HP. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 13:DE4A

Bind only the idle word in the existing eight-action table.

```asm
; Source    M   X   Instruction       Interpretation
13:DE4A   8   8   JSR ($DEC0,X)     ; LDX +$02 selects byte offset zero. JSR through the PBR-relative word at $13:DEC0. RTS from an idle substate resumes the caller at $13:DE4D.
```

### 13:DED0

Select the idle substate, preserving the return address.

```asm
; Source    M   X   Instruction       Interpretation
13:DED0   8   8   LDX $03           ; Even offsets 0, 2 and 4 select initialization, tracking and guard. There is no bounds check.
13:DED2   8   8   JMP ($DED5,X)     ; No new return address. The last word uses $13:DED9.
```

### 13:DEDB

Arm the initial wait once. Do not face, decrement or inspect shots yet.

```asm
; Source    M   X   Instruction       Interpretation
13:DEDB   8   8   LDA #$02
13:DEDD   8   8   STA $03           ; Next visit enters tracking.
13:DEDF   8   8   LDA #$3C
13:DEE1   8   8   STA $39           ; Load decimal 60. The first decrement comes on the following visit.
13:DEE3   8   8   LDA #$00
13:DEE5   8   8   JSL $04B967       ; Script 0 for group $79. Standalone selection sets cursor $BC90 before the actor tail ticks it.
13:DEE9   8   8   RTS               ; No receiver change, including after the unavailable-player exit.
```

### 13:DEEA

Face, then decrement. Only a nonzero result admits a guard request.

```asm
; Source    M   X   Instruction       Interpretation
13:DEEA   8   8   JSL $02E13F       ; $02:E13F sets bit 6 of +$11 when the signed word difference player X minus body X is nonnegative. Equality faces right.
13:DEEE   8   8   DEC $39           ; Eight-bit decrement. Timer 1 expires and a synthetic 0 wraps to $FF.
13:DEF0   8   8   BEQ $13:DF12      ; Z takes priority over the weapon test even when a charged shot was just created.
13:DEF2   8   8   LDA $0A0B         ; Player $09D8 +$33. An equipped special returns without reading the live counter.
13:DEF5   8   8   BNE $13:DF11
13:DEF7   8   8   LDA $0A55         ; Player +$7D. A nonzero count is required. Merely holding Y and building charge does not set this byte.
13:DEFA   8   8   BEQ $13:DF11
13:DEFC   8   8   LDA #$3C
13:DEFE   8   8   STA $39           ; Rearm to a full 60, even on the last eligible guard visit.
13:DF00   8   8   LDA #$0D
13:DF02   8   8   STA $28           ; Install row $0D before the weapon scan. This also replaces temporary row 1 while +$37 is counting down.
13:DF04   8   8   STA $1F57         ; Change the saved receiver too. A later flash expiry restores the guard instead of row $19.
13:DF07   8   8   LDA #$04
13:DF09   8   8   STA $03           ; Enter guarded wait. No further automatic turn on step 4.
13:DF0B   8   8   LDA #$11
13:DF0D   8   8   JSL $04B967       ; Group $79 script $11 selects cursor $BD87 before the actor tail advances it.
13:DF11   8   8   RTS               ; Also the early return for an inactive request and a nonexpired guarded timer.
```

### 13:DF12

On either timer expiry, check the current player action before drawing.

```asm
; Source    M   X   Instruction       Interpretation
13:DF12   8   8   LDA $09DA         ; Player +$02. This is a single byte equality test.
13:DF15   8   8   CMP #$74
13:DF17   8   8   BNE $13:DF1E      ; Any value other than $74 goes to the ordinary draw.
13:DF19   8   8   STZ $02           ; Clear only the action and substate here. Leave +$3B, +$3D and both receiver bytes unchanged.
13:DF1B   8   8   STZ $03
13:DF1D   8   8   RTS               ; Return with Z still set by CMP. The next idle setup reloads 60 without restoring receiver $19.
```

### 13:DF1E

Choose an action for the next visit, then restore ordinary weapon acceptance.

```asm
; Source    M   X   Instruction       Interpretation
13:DF1E   8   8   STZ $3D           ; Clear +$3D on the draw branch only.
13:DF20   8   8   JSL $04BE35       ; $04:BE35 advances the word at $09D6. Isolate this call from unrelated draws in the player pass.
13:DF24   8   8   AND #$03
13:DF26   8   8   TAX               ; X = low two bits, a byte index from zero through three.
13:DF27   8   8   LDA $27
13:DF29   8   8   AND #$7F          ; Remove the previous-hit flag before the ten-HP comparison.
13:DF2B   8   8   CMP #$0A
13:DF2D   8   8   BPL $13:DF34      ; BPL is equivalent to masked HP >= 10 for 0..127. Equality uses the normal table.
13:DF2F   8   8   LDA $ECCF,X       ; Low-HP bytes 02, 0A, 0C, 0C. The last two keys choose the charge action.
13:DF32   8   8   BRA $13:DF37
```

### 13:DF34

The normal row and shared exit restore ordinary acceptance.

```asm
; Source    M   X   Instruction       Interpretation
13:DF34   8   8   LDA $ECD3,X       ; Regular bytes 02, 0A, 04, 0A. The second and fourth keys both select volley.
13:DF37   8   8   STA $02           ; Write +$02, clear step and +$3B. The caller still scans weapons before this newly selected action can run.
13:DF39   8   8   STZ $03
13:DF3B   8   8   STZ $3B
13:DF3D   8   8   LDA #$19
13:DF3F   8   8   STA $28           ; Commit ordinary row $19 on the decision visit, before returning to the weapon scan.
13:DF41   8   8   STA $1F57         ; Record the same choice for flash expiry. The early return through $13:DF1D leaves it intact.
13:DF44   8   8   RTS
```

### 13:DF45

Count down guard without turning or testing the projectile again.

```asm
; Source    M   X   Instruction       Interpretation
13:DF45   8   8   DEC $39           ; Leaving this step depends on the counter alone. The shot may already have retired.
13:DF47   8   8   BNE $13:DF11      ; Nonzero returns with Z clear. Zero falls through to the same availability gate as a tracking timeout.
13:DF49   8   8   BRA $13:DF12      ; Unconditional branch to $13:DF12.
```

## Sources

- `docs/bosses/review/X3-NeonTiger.md`
- `docs/parity/native-code/x3/x3-neon-tiger.md`
- `docs/parity/native-code/x3/x3-shared-00fcb5.md`
- `docs/parity/native-code/x3/x3-shared-13e398.md`
- `docs/parity/native-code/x3/x3-service-02df64.md`
- `docs/parity/native-code/x3/x3-pool-f7a8-01.md`
- `docs/parity/native-code/x3/x3-pool-f7a8-03.md`
- `docs/parity/native-code/x3/x3-pool-f7a8-04.md`
- `docs/parity/native-damage-rows/README.md`
- `tools/parity/test_x3_neon_guard.py`
- `tools/parity/test_x3_dispatch_boundaries.py`
- `tools/parity/test_x3_saber_motion.py`
- `XSharp.Bosses.X3/Controllers/NeonTigerControl.cs`
- `XSharp.Bosses.X3/Controllers/NeonTigerContact.cs`
- `XSharp.Bosses.X3/NeonTiger.cs`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp.Tests/X3NeonTigerControlTests.cs`

## Open questions

- The earlier damage-row matrix intentionally starts the receiver in combat at its marker and fixes the camera position without simulating both pairs of camera limits. In that short setup the player can move to X=248 after the first shot has launched. Its cells are evidence of the lookup, not room timing. Here the real stage 08 foreground, both camera limits and the entire player-to-actor pass $00:9C40..9C53 keep the player at (7552,1455) in the tested release window. The body lands at (7632,1447). The fixed camera is (7424,1280).
- Regression in test_x3_neon_guard.py. Count t0 as the first room pass. Start at the admitted original placement with player floor, pose, health and counter limits supplied. No shot, charge, body state or movement is assigned later. Only clocks, controller state and queue cursors are supplied. The CPU transfer request at $00:83D5 is acknowledged at its boundary. No synchronization with video or device execution is inferred.
- The t194 player release request precedes combat. Hold Y from t195. Releasing on t215 with counter 19 does not launch, t216 with 20 does. At t254 the prior idle count is two. A release on this visit stores ID 01, increments $0A55 and selects guard. The t266 weapon load sees $06:E668 = $80. The guard expires at t314. Releasing at t255 instead sees timer one. It skips $0A55, chooses action 02 and sets row $19. At t265 the moving body at (7620,1441) takes one from $06:E856 and then enters row 01.
- Shift the press to t196 and release at t226. A pellet reduces health to 31 at t205. The charged shot then replaces the flash row with $0D when 39 flash visits remain. It reflects at t238. At t265 the last flash visit restores the saved $0D. The charge count reaches zero at t253, independently of the guard expiry at t286.
- NeonTigerControl.Fight and Idle decrement the flash and wait in the observed order. NeonTigerContact.GuardRequested also requires the Buster and an active charged projectile. The controller tests cover a supplied request and the ten-HP split. A managed replay of the complete player request, admission, projectile lifetime, first damaging visit and simultaneous flash remains open. Cross-title guard equivalence has not been established.

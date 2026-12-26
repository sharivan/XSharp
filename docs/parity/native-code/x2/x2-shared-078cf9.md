# X2 — Mecha Arm claw weapon results, reflection and published X

Entry `$07:8CF9` at file offset `$038CF9` in the unheadered image. X2 USA. D addresses the ID $07 claw and DBR=$06. The M8/X8 result at $07:8CED comes from the final PLA of $08:D79A via the response dispatcher, or a zero return on a skipped scan. A zero result at $07:8CED jumps straight to $07:8D07 (file $038D07). A strictly positive result enters $07:8CF9 and can request a second command after numeric damage. Both paths save the current integer X before transferring to the display queue. The negative arm in x2-actor-mecha-arm instead defers teardown. For the three placed anchors the first branch also handles an actual reflected projectile.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Claw D | +$11 | 1 | Live flags, masked by $F1 only on the positive path. | `07:8CFB` |
| Claw D | +$0B | 1 | Child subtype suppressing the second request when nonzero. | `07:8CFD`, `07:8CFF` |
| Claw D | +$05 | 2 | Current integer world X after the pose update. | `07:8D09` |
| Shared WRAM | $7FCD67 | 2 | Latest submitted claw X before the display helper rechecks bounds. | `07:8D0B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:8D04` | `1E 85 00` | encoded | `00:851E` | `07:8D03` | Pass A and the current claw D to the position-dependent queue writer. It restores the entry widths. |
| `07:8D12` | `59 D8 00` | encoded | `00:D859` | `07:8D11` | Transfer to the camera bounds test and +$12 queue selector. Its return goes directly to the actor scheduler. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:8CF9

Positive response only. Suppress the extra request for a nonzero subtype.

```asm
; Source    M   X   Instruction       Interpretation
07:8CF9   8   8   LDA #$0E          ; Z=0 and N=0 from the weapon result. Load the mask for flag bits one through three.
07:8CFB   8   8   TRB $11           ; A8 TRB clears these live bits. Its prior-overlap Z is replaced by the subtype load.
07:8CFD   8   8   LDA $0B           ; Read the child subtype, independent of the anchor parameter.
07:8CFF   8   8   BNE $07:8D07      ; Any nonzero subtype joins publication before the extra request.
07:8D01   8   8   LDA #$2A          ; The zero subtype supplies command $2A.
07:8D03   8   8   JSL $00851E       ; Pass A and the current claw D to the position-dependent queue writer. It restores the entry widths.
```

### 07:8D07

Common nonnegative return. Publish one word and tail-submit.

```asm
; Source    M   X   Instruction       Interpretation
07:8D07   8   8   REP #$20          ; Widen A only. A reflected shot also arrives directly from $07:8CED.
07:8D09  16   8   LDA $05           ; Read both integer bytes. Do not copy the fraction at +$04.
07:8D0B  16   8   STA $7FCD67       ; Store little-endian in bank $7F, independent of DBR. The hold timer at the next byte is separate.
07:8D0F  16   8   SEP #$30          ; Set M and X for the display helper.
07:8D11   8   8   JML $00D859       ; Transfer to the camera bounds test and +$12 queue selector. Its return goes directly to the actor scheduler.
```

## Sources

- `docs/parity/native-code/x2/x2-actor-mecha-arm.md`
- `docs/parity/native-code/x2/x2-shared-078e68.md`
- `docs/parity/native-code/x2/x2-service-08d865.md`
- `docs/parity/native-code/x2/x2-boss-damage.md`
- `docs/parity/native-code/x2/x2-actor-42.md`
- `docs/parity/native-code/x2/x2-service-00851e.md`
- `tools/parity/test_x2_bank02_actors.py`
- `XSharp.Enemies.Common/ContentEnemy.cs`
- `XSharp.Enemies.X2/Enemies/Functional/MechaArm.cs`
- `XSharp.Tests/X2MechaArmReviewTests.cs`
- `tools/parity/test_x2_bank07_mecha.py`

## Open questions

- Use claw_buster_samples on stage 00 record 44 (6344,856) and stage 09 records 41 and 51 (1000,1328 and 1432,1296). Parameters are 0,1,1 respectively. With the stage camera and player held as in admit, t0 admits the anchor in $0D18. The t1 actor scan allocates $0D58 with subtype zero and predecessor $1898. The t2 claw is 20 px below the anchor, the t3 claw 90 px below. At t3 a pose-two rightward launch from (anchor X − 25 + dx, anchor Y + 92 + dy) places the shot at (claw X + dx, claw Y − 4 + dy). Player trajectory and offscreen event admission remain external.
- The claw uses $06:C0E9 and the shot $06:B5DA. The outer included corners (±6,±9) reflect. Moving either coordinate one more pixel outward misses. A hit follows $08:DADF through the $08:DB79 word to $08:DB7D, sets shot +$01=4 and +$30=1 and queues $2A at $08:DB9E. All 38 cells of row zero at $06:F456 select that handler. Both reflection and miss leave claw HP 127 and store its X. A search for the literal long address $7FCD67 only found this store. An indirect reader is unconfirmed.
- To exercise the additional arm, substitute row one, HP 10 and flags $5F. Weapon zero subtracts 3, leaving $87 with the response bit, flags $51 and shot mode 8. The commands are $20 then $2A at separation 25 (pan 12). A nonzero subtype suppresses the latter. HP 4 survives. HP 3 or 2 selects shot mode 6, HP byte $80, local reason +$3B=1 and main state 4, retaining occupancy and the prior published value. Neither a naturally selected numeric row nor a placed nonzero claw was observed.
- An independent saturated-pool test enters the previously decoded allocator at $07:8B98. With all fifteen actor headers occupied and no ID $07, $00:DAFC returns A=1 and X=$10D8. The caller ignores failure and writes 15 bytes of the first weapon slot including predecessor, position, ID $07, subtype zero and the header. The old +$30 survives. A last free actor or an existing claw prevents these writes. All paths select shared phase two. This directed test stops before the next dispatch. Actual stage exhaustion remains open.
- MechaArm combines anchor, links and claw, reports Health 127 and its GetHitbox places a 4 by 10 rectangle at (−2,−9) from the tip. ContentEnemy maps Armored to REFLECT. These agree on size and response class. Check exact corner admission, command count and projectile gate in a managed collision test. The combined object has no separate claw allocation at this transition.

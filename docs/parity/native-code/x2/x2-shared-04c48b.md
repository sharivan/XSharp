# X2 — Flame Stag dash counts its opening visit and skips the terminal move

Entry `$04:C48B` at file offset `$02448B` in the unheadered image. X2 USA, DBR=$06, binary arithmetic and M8/X8 at dispatch. D selects the type 3 ID $38 body or its indicated companion. Action six enters $04:C454. The opener in x2-pool-fa37-1a allocates ID $1A with argument zero, selects charge and stores 20 in +$34. Its unconditional branch reaches this decrement immediately. The first possible allocation sets the time origin. The random duration begins nineteen visits later, followed by up to 39 moving scans. Trail creation runs before both the timer and terrain tests. The final scan can still leave a trail.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $38 role 0 | +$02 | 1 | Combat action. Four schedules wall jump. | `04:C512` |
| Type 3 ID $38 role 0 | +$03 | 1 | Even dispatch offset for opener, charge and dash. | `04:C454`, `04:C491`, `04:C514` |
| Type 3 ID $38 role 0 | +$05 | 2 | Integer position used for the facing comparison. | `04:C4BD` |
| Type 3 ID $38 role 0 | +$11 | 1 | Right-facing bit six. Word mask leaves the next byte unchanged. | `04:C4B5`, `04:C4C4` |
| Type 3 ID $38 role 0 | +$1A | 2 | Signed horizontal speed in 1/256 pixels. | `04:C4C9` |
| Type 3 ID $38 role 0 | +$1C | 2 | Upward speed reset on launch. | `04:C4CB` |
| Type 3 ID $38 role 0 | +$20 | 2 | DBR-relative pointer used by collision and terrain. | `04:C4B0` |
| Type 3 ID $38 role 0 | +$2B | 1 | Wall flags in the two low bits. | `04:C506` |
| Type 3 ID $38 role 0 | +$34 | 1 | Windup and then dash timer. Zero after DEC triggers the boundary. | `04:C48B`, `04:C4A9`, `04:C4FA` |
| Type 3 ID $38 role 0 | +$39 | 1 | Recovery observed as 63 on return from the full owner update. | `04:C50E` |
| Low WRAM | $09DD | 2 | Player X sampled when windup reaches zero. | `04:C4BA` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:C459` | `5F C4` | `04` | `04:C45F` | `04:C456` | Dash phase offset $00. |
| `04:C45B` | `8B C4` | `04` | `04:C48B` | `04:C456` | Dash phase offset $02. |
| `04:C45D` | `D4 C4` | `04` | `04:C4D4` | `04:C456` | Dash phase offset $04. |
| `04:C4AE` | `58 D0` | `06` | `06:D058` | `04:C4AD` | Dash contact and terrain descriptor in DBR $06. |
| `04:C496` | `90 C6 08` | encoded | `08:C690` | `04:C495` | Select group $58 script four at age zero. |
| `04:C49C` | `1E 85 00` | encoded | `00:851E` | `04:C49B` | Enqueue command $74 through the ordinary request service. |
| `04:C4A0` | `42 CB 08` | encoded | `08:CB42` | `04:C49F` | Advance the shared random word once at the windup boundary. |
| `04:C4D0` | `73 C6 08` | encoded | `08:C673` | `04:C4CF` | Advance the selected charge or dash script. The new script also advances on its first visit. |
| `04:C4FF` | `AF D9 00` | encoded | `00:D9AF` | `04:C4FE` | Integrate both fixed point axes using the new rush speed. |
| `04:C503` | `5E CD 08` | encoded | `08:CD5E` | `04:C502` | Collect terrain flags only after a real move. |
| `04:C517` | `73 C6 08` | encoded | `08:C673` | `04:C516` | Tick even on a wall and on timeout. Grab has a different wall exit. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:D078` | `035078` | `04:C4A6` | 4 | 1 | 1 | 4 | Four possible dash times after masking the shared draw by three. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:C454

Dispatch the byte substep.

```asm
; Source    M   X   Instruction       Interpretation
04:C454   8   8   LDX $03           ; Combat already called action six. Preserve its return while routing the child phase.
04:C456   8   8   JMP ($C459,X)     ; X is the even byte offset, indexing bank $04 words. The caller resumes at $04:C099.
```

### 04:C48B

Charge, choose duration, install rush speed and tick once.

```asm
; Source    M   X   Instruction       Interpretation
04:C48B   8   8   DEC $34           ; Enter via BRA $04:C486 on success or the phase table on later visits. DEC tests the byte after subtraction.
04:C48D   8   8   BNE $04:C4CF      ; Nonzero joins the selector tick. No random call on that path.
04:C48F   8   8   LDA #$04
04:C491   8   8   STA $03           ; Install moving substep four before the selector changes.
04:C493   8   8   LDA #$04
04:C495   8   8   JSL $08C690       ; Select group $58 script four at age zero.
04:C499   8   8   LDA #$74
04:C49B   8   8   JSL $00851E       ; Enqueue command $74 through the ordinary request service.
04:C49F   8   8   JSL $08CB42       ; Advance the shared random word once at the windup boundary.
04:C4A3   8   8   AND #$03          ; Retain two bits for an unscaled byte index.
04:C4A5   8   8   TAX
04:C4A6   8   8   LDA $D078,X       ; DBR $06 maps X=0..3 to 16,24,32,40.
04:C4A9   8   8   STA $34
04:C4AB   8   8   REP #$30          ; Widen A and both indexes for the descriptor, flip and velocity.
04:C4AD  16  16   LDA #$D058        ; Set the dash collision descriptor before the common receiver runs.
04:C4B0  16  16   STA $20
04:C4B2  16  16   LDA #$0040
04:C4B5  16  16   TRB $11           ; Clear only bit six. +$12 is preserved by the word mask.
04:C4B7  16  16   LDX #$FC00        ; Prepare signed left velocity of four pixels per visit.
04:C4BA  16  16   LDA $09DD
04:C4BD  16  16   CMP $05
04:C4BF  16  16   BMI $04:C4C9      ; N of player X minus integer body X selects left within room distances. Equality goes right.
04:C4C1  16  16   LDA #$0040
04:C4C4  16  16   TSB $11           ; Restore horizontal flip for the rightward case.
04:C4C6  16  16   LDX #$0400
04:C4C9  16  16   STX $1A           ; Install signed 8.8 speed and cancel vertical motion.
04:C4CB  16  16   STZ $1C
04:C4CD  16  16   SEP #$30          ; Resume byte register widths for all joins.
04:C4CF   8   8   JSL $08C673       ; Advance the selected charge or dash script. The new script also advances on its first visit.
04:C4D3   8   8   RTS               ; Return directly to the recovery and collision tail.
```

### 04:C4FA

Resolve the timer before integration, then test walls.

```asm
; Source    M   X   Instruction       Interpretation
04:C4FA   8   8   DEC $34           ; Both paths out of the emission test at $04:C4D4 rejoin here. The trail can use pre-motion X even on timeout.
04:C4FC   8   8   BEQ $04:C50C      ; On zero take the same recovery exit as a wall without moving.
04:C4FE   8   8   JSL $00D9AF       ; Integrate both fixed point axes using the new rush speed.
04:C502   8   8   JSL $08CD5E       ; Collect terrain flags only after a real move.
04:C506   8   8   LDA $2B
04:C508   8   8   AND #$03          ; Either low bit is a wall. Floor alone does not end this action.
04:C50A   8   8   BEQ $04:C516
04:C50C   8   8   LDA #$40          ; Set 64 before the common $04:C09D decrement on this same visit.
04:C50E   8   8   STA $39
04:C510   8   8   LDA #$04
04:C512   8   8   STA $02           ; Action four will begin with the next owner dispatch.
04:C514   8   8   STZ $03
04:C516   8   8   JSL $08C673       ; Tick even on a wall and on timeout. Grab has a different wall exit.
04:C51A   8   8   RTS               ; Return M8/X8 with action and timer in the owner record.
```

## Sources

- `docs/parity/native-code/x2/x2-flame-stag.md`
- `docs/parity/native-code/x2/x2-pool-fa37-1a.md`
- `docs/parity/native-code/x2/x2-pool-f653-26.md`
- `docs/parity/native-code/x2/x2-actor-tiranos.md`
- `docs/parity/native-code/x2/x2-service-08d865.md`
- `docs/bosses/review/X2-FlameStag.md`
- `docs/bosses/review/flame-stag/Timing.md`
- `docs/bosses/review/flame-stag/Contact.md`
- `XSharp.Bosses.X2/Controllers/FlameStagControl.cs`
- `XSharp.Bosses.X2/Controllers/FlameStagAnimation.cs`
- `XSharp.Bosses.X2/Controllers/FlameStagContact.cs`
- `XSharp.Tests/X2FlameStagControlTests.cs`
- `tools/parity/test_x2_bank04_stag_rush.py`

## Open questions

- The owner fixture follows X2FlameStagControlTests.Decision. Hold player (100,256), minimum camera Y zero, scroll Y 128. Return a wall and floor at (100,256) on the third scan. Preserve the first combat jump X at its next air visit and set Y=63 with a wall. Return the original landing pair at the first drop. Keep other terrain responses clear. The room lock, loader completion, selector changes, HP refill and combat choice all run before the attack. Children remain allocated without receiving their own scheduler scans. Commands at $00:849D and $00:8457 are intercepted.
- For rush_samples(image,4,blocked,draw,100) n=-1 supplies random 4 for the decision. Use n as the low frame byte, saturate eight hostile slots for n=0..blocked-1, then free $1318. On success its header becomes $00FF with ID $1A, argument zero and owner word $0D18 at +$37. The test also blocks twice. Failed passes leave substep zero, charge unselected, standing duration 14, stale timer two, and return to the collision tail with X8.
- With blocked=0 n0 returns timer 19 and charge duration two. On n2 the flags already change from $02 to $83. At n19 supplying random low bits 0 through 3 yields timer 16,24,32,40. The command request precedes this draw. Equality of body and target X chooses right. At n20 a trail at (78,265) precedes X=104. Draw zero ends n35 at X=160, recovery 63. With blocked=1 the last visit is n36, requesting a trail even though terrain and integration are skipped. A wall on the first moving visit still advances the pose.
- FlameStagControl.Rush returns after Select(Charge) and DashRetriesAllocationAndSkipsMovementOnItsLastTick explicitly asserts 20 after allocation. ROM leaves 19 with one advance already consumed. Compare signals, random requests and phase of the frame-modulo-four trail calls at a fixed global clock. These are synthetic owner inputs with the player descriptor unset. Simultaneous actor saturation and player motion require a separate run.

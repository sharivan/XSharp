# X2 — Overdrive Ostrich five-blade rise, column assignment, impact and reuse

Entry `$08:FC4B` at file offset `$047C4B` in the unheadered image. X2 USA. Action $0A emits up to five projectile ID $17 requests through $08:F594. The $00:D15A scan precedes the body, so the first admission is on the next pass. D points to one of eight 64-byte slots from $1318, DBR=$06, M8/X8, decimal clear. Subtypes $02,12,22,32,42 use $08:FC2F. Its words at $08:FC43..FC4A select $FC4B, FC94, FCD5, FD04 via even +$01. These handlers RTS before the existing first-child check and visibility call. The first pose starts without an advance. Each rise subtracts 6.5 pixels. After contact, camera top minus 64 admits a turn at equality. The high nibble selects a signed offset from current player X. The word store preserves the slot fraction. Each fall adds 6.5 pixels. Positive contact on either leg enters impact before the height branch. Otherwise camera top plus 240 retires a falling child at equality. $00:DB67 clears selected words and leaves the coordinate fractions intact.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Projectile $17 at D | +$01 | 1 | Even displacement in the local motion phase table. | `08:FC4D`, `08:FCCC`, `08:FCFC` |
| Projectile $17 at D | +$10 | 1 | Object resource key $4F. | `08:FC68` |
| Projectile $17 at D | +$11 | 1 | Orientation bits retained above the resource-derived attributes. | `08:FC55`, `08:FC60`, `08:FCC8` |
| Projectile $17 at D | +$12 | 1 | Render queue class six. | `08:FC64` |
| Projectile $17 at D | +$16 | 1 | Animation group $4B. | `08:FC8B` |
| Projectile $17 at D | +$18 | 1 | Per-resource metadata copied from $7F:824F. | `08:FC53` |
| Projectile $17 at D | +$20 | 2 | Near pointer to the bank $06 contact descriptor. | `08:FC7E` |
| Projectile $17 at D | +$26 | 1 | Base player damage of two. | `08:FC6C` |
| Projectile $17 at D | +$27 | 1 | Local live value also initialized to two, required by contact dispatch. | `08:FC6E` |
| Projectile $17 at D | +$28 | 1 | Response row zeroed on admission. | `08:FC70` |
| Projectile $17 at D | +$30 | 1 | Clear the previous local contact gate. | `08:FC72` |
| Projectile $17 at D | +$31 | 2 | Bank $05 frame directory pointer. | `08:FC79` |
| WRAM object cache | $7F:824F | 1 | Resource $4F metadata copied to +$18. | `08:FC4F` |
| WRAM object cache | $7F:834F | 1 | Base attribute combined with the two orientation bits. | `08:FC59` |
| Projectile $17 at D | +$05 | 2 | Integer X replaced at the turn. Fraction at +$04 persists. | `08:FCC2` |
| Projectile $17 at D | +$08 | 2 | Integer Y after motion. | `08:FCA9`, `08:FCE3` |
| Projectile $17 at D | +$0B | 1 | Subtype with attempt ordinal in the high nibble. | `08:FCB2`, `08:FCB4` |
| Projectile $17 at D | +$0F | 1 | Negative impact completion marker. | `08:FD04` |
| Projectile $17 at D | +$1A | 2 | Horizontal velocity initialized to zero. | `08:FC80` |
| Projectile $17 at D | +$1C | 2 | Signed upward speed. $0680 becomes $F980 after the upper line. | `08:FC85`, `08:FCB0` |
| Low WRAM | $09DD | 2 | Current integer player X. | `08:FCBF` |
| Low WRAM | $1E60 | 2 | Current integer camera top. | `08:FCA2`, `08:FCE9` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:FC77` | `68 A5` | `05` | `05:A568` | `08:FC76` | Frame directory for the resource. |
| `08:FC7C` | `BD E0` | `06` | `06:E0BD` | `08:FC7B` | Square contact box centered at the child position, half extents 6 and 6. |
| `08:FC90` | `90 C6 08` | encoded | `08:C690` | `08:FC8F` | Initialize the first pose. |
| `08:FC95` | `AF D9 00` | encoded | `00:D9AF` | `08:FC94` | Integrate both signed velocities with the existing fractions. |
| `08:FC99` | `52 D7 08` | encoded | `08:D752` | `08:FC98` | Use the prior display latch to test a player or vehicle. |
| `08:FCD1` | `73 C6 08` | encoded | `08:C673` | `08:FCD0` | Advance the same script without restarting at the turn. |
| `08:FCD6` | `AF D9 00` | encoded | `00:D9AF` | `08:FCD5` | Apply the downward step. |
| `08:FCDA` | `52 D7 08` | encoded | `08:D752` | `08:FCD9` | Probe contact before the bottom line. |
| `08:FCF1` | `67 DB 00` | encoded | `00:DB67` | `08:FCF0` | Clear selected header and state words through the retirement service. |
| `08:FCF6` | `73 C6 08` | encoded | `08:C673` | `08:FCF5` | Advance script two by one visit. |
| `08:FD01` | `90 C6 08` | encoded | `08:C690` | `08:FD00` | Start impact and fall directly into the end check. |
| `08:FD09` | `73 C6 08` | encoded | `08:C673` | `08:FD08` | Tick the current impact pose. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:E0C2` | `0360C2` | `08:FCBB` | 5 | 2 | 2 | 10 | Five signed displacements in attempt order. Values in pixels are -112,-60,-8,44,96. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:FC4B

Initialize an allocated volley child without stepping its script.

```asm
; Source    M   X   Instruction       Interpretation
08:FC4B   8   8   LDA #$02          ; Enter rising phase two.
08:FC4D   8   8   STA $01           ; Write only the phase byte.
08:FC4F   8   8   LDA $7F824F       ; Read the resource entry for key $4F.
08:FC53   8   8   STA $18           ; Store the per-resource metadata.
08:FC55   8   8   LDA $11           ; Recover attributes copied from the boss.
08:FC57   8   8   AND #$C0          ; Keep the orientation pair.
08:FC59   8   8   ORA $7F834F       ; Merge the cached attribute byte.
08:FC5D   8   8   CLC               ; Clear carry before applying the palette adjustment.
08:FC5E   8   8   ADC #$02          ; Add two as a byte.
08:FC60   8   8   STA $11           ; Store the resulting attribute.
08:FC62   8   8   LDA #$06          ; Select queue six.
08:FC64   8   8   STA $12           ; Set the render queue.
08:FC66   8   8   LDA #$4F          ; Load object key $4F.
08:FC68   8   8   STA $10           ; Store the resource key.
08:FC6A   8   8   LDA #$02          ; Load two for damage and local live state.
08:FC6C   8   8   STA $26           ; Set player damage.
08:FC6E   8   8   STA $27           ; Enable contact with a positive local value.
08:FC70   8   8   STZ $28           ; Clear the response row.
08:FC72   8   8   STZ $30           ; Clear the contact gate.
08:FC74   8   8   REP #$20          ; Use word width for pointers and motion.
08:FC76  16   8   LDA #$A568        ; Load the frame directory.
08:FC79  16   8   STA $31           ; Use the bank $05 near pointer.
08:FC7B  16   8   LDA #$E0BD        ; Load the square volley descriptor.
08:FC7E  16   8   STA $20           ; Set the bank $06 contact pointer.
08:FC80  16   8   STZ $1A           ; Set horizontal velocity to zero without clearing fractional X.
08:FC82  16   8   LDA #$0680        ; Load positive upward speed 6.5.
08:FC85  16   8   STA $1C           ; Store signed 8.8 velocity.
08:FC87  16   8   SEP #$20          ; Restore byte width.
08:FC89   8   8   LDA #$4B          ; Select animation group $4B.
08:FC8B   8   8   STA $16           ; Store the group.
08:FC8D   8   8   LDA #$02          ; Choose script two.
08:FC8F   8   8   JSL $08C690       ; Initialize the first pose.
08:FC93   8   8   RTS               ; Return with its full duration intact.
```

### 08:FC94

Move upward before testing player contact and the top threshold.

```asm
; Source    M   X   Instruction       Interpretation
08:FC94   8   8   JSL $00D9AF       ; Integrate both signed velocities with the existing fractions.
08:FC98   8   8   JSL $08D752       ; Use the prior display latch to test a player or vehicle.
08:FC9C   8   8   BEQ $08:FCA0      ; Zero result admits the height check.
08:FC9E   8   8   BPL $08:FCFA      ; A positive result prioritizes impact. Negative continues to height.
08:FCA0   8   8   REP #$20          ; Use 16-bit coordinates.
08:FCA2  16   8   LDA $1E60         ; Read integer camera top.
08:FCA5  16   8   SEC               ; Start a subtraction without borrow.
08:FCA6  16   8   SBC #$0040        ; Form the upper turn line 64 pixels above the screen.
08:FCA9  16   8   CMP $08           ; Compare the line with the post-move integer Y.
08:FCAB  16   8   BMI $08:FCCE      ; Negative keeps rising. Equality turns.
08:FCAD  16   8   LDA #$F980        ; Load negative upward velocity for descent.
08:FCB0  16   8   STA $1C           ; Store minus 6.5 for the next step.
08:FCB2  16   8   LDA $0B           ; Fetch the subtype word including the adjacent byte.
08:FCB4  16   8   AND #$00F0        ; Keep only the attempt nibble.
08:FCB7  16   8   LSR A             ; Begin converting the high nibble to a word offset.
08:FCB8  16   8   LSR A             ; Shift for the second time.
08:FCB9  16   8   LSR A             ; Produce offsets 0,2,4,6,8.
08:FCBA  16   8   TAX               ; Transfer the small offset to byte X.
08:FCBB  16   8   LDA $E0C2,X       ; Load one signed displacement from bank $06.
08:FCBE  16   8   CLC               ; Clear carry for addition.
08:FCBF  16   8   ADC $09DD         ; Use player X on this visit.
08:FCC2  16   8   STA $05           ; Replace only integer X, preserving the old low fraction at +$04.
08:FCC4  16   8   SEP #$20          ; Restore A8.
08:FCC6   8   8   LDA #$80          ; Select vertical flip.
08:FCC8   8   8   TSB $11           ; Set bit seven without changing facing.
08:FCCA   8   8   LDA #$04          ; Enter falling phase.
08:FCCC   8   8   STA $01           ; Store phase four.
08:FCCE   8   8   SEP #$20          ; Restore A8 even for a blade still rising.
08:FCD0   8   8   JSL $08C673       ; Advance the same script without restarting at the turn.
08:FCD4   8   8   RTS               ; Return to the subtype tail.
```

### 08:FCD5

Advance the falling child and prefer an impact to bottom retirement.

```asm
; Source    M   X   Instruction       Interpretation
08:FCD5   8   8   JSL $00D9AF       ; Apply the downward step.
08:FCD9   8   8   JSL $08D752       ; Probe contact before the bottom line.
08:FCDD   8   8   BEQ $08:FCE1      ; Zero skips impact.
08:FCDF   8   8   BPL $08:FCFA      ; Positive admits the hit. Negative falls through.
08:FCE1   8   8   REP #$20          ; Use A16 for camera-relative coordinates.
08:FCE3  16   8   LDA $08           ; Read integer Y after motion.
08:FCE5  16   8   SEC               ; Prepare subtraction.
08:FCE6  16   8   SBC #$00F0        ; Subtract 240 pixels.
08:FCE9  16   8   CMP $1E60         ; Compare against camera top.
08:FCEC  16   8   SEP #$20          ; Restore A8 without replacing N.
08:FCEE   8   8   BMI $08:FCF5      ; Negative keeps the current script alive.
08:FCF0   8   8   JSL $00DB67       ; Clear selected header and state words through the retirement service.
08:FCF4   8   8   RTS               ; Return even when the outer dispatcher still refreshes visibility.
```

### 08:FCF5

Ordinary fall continuation.

```asm
; Source    M   X   Instruction       Interpretation
08:FCF5   8   8   JSL $08C673       ; Advance script two by one visit.
08:FCF9   8   8   RTS               ; Return to the subtype tail.
```

### 08:FCFA

Enter impact without waiting another visit.

```asm
; Source    M   X   Instruction       Interpretation
08:FCFA   8   8   LDA #$06          ; Load the final phase offset.
08:FCFC   8   8   STA $01           ; Set phase six.
08:FCFE   8   8   LDA #$03          ; Choose script three.
08:FD00   8   8   JSL $08C690       ; Start impact and fall directly into the end check.
```

### 08:FD04

Impact has no subsequent movement.

```asm
; Source    M   X   Instruction       Interpretation
08:FD04   8   8   BIT $0F           ; Test the negative pose marker.
08:FD06   8   8   BMI $08:FCF0      ; Retire before another advance when set.
08:FD08   8   8   JSL $08C673       ; Tick the current impact pose.
08:FD0C   8   8   RTS               ; Return to the common visibility tail.
```

## Sources

- `docs/parity/native-code/x2/x2-overdrive-ostrich.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-07.md`
- `docs/parity/native-code/x2/x2-shared-08ea62.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-pool-f653-24.md`
- `docs/parity/native-code/x2/x2-service-00d98d.md`
- `docs/bosses/review/X2-OverdriveOstrich.md`
- `docs/bosses/review/X2-OverdriveBlade.md`
- `XSharp.Bosses.X2/Controllers/OverdriveOstrichControl.cs`
- `XSharp.Bosses.X2/Controllers/OverdriveBladeControl.cs`
- `XSharp.Bosses.X2/OverdriveOstrich.cs`
- `XSharp.Bosses.X2/OverdriveBlade.cs`
- `XSharp.Tests/X2OverdriveBladeControlTests.cs`
- `tools/parity/test_x2_crab_rematch.py`
- `tools/parity/test_x2_bank07_snail_entry.py`
- `docs/parity/native-code/x2/x2-shared-08f152.md`
- `docs/parity/native-code/x2/x2-service-08c9b8.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/parity/native-code/x2/x2-service-00d25a.md`
- `tools/parity/test_x2_ostrich_blades.py`

## Open questions

- Regression test_neutral_checkpoint_three_reuses_the_single_and_the_impacted_volley_slot starts with the stage-seven map, CP3, seed $63D4 and full HP 16. The first $D2=4 pass is t0. Hold the controller neutral. The stage runs movement, collisions, boss, projectiles and the $09CC clock. Execute the $00:AD38 resource task with its own stack, 14 polls, with the ordinary actor pass between them. The opening releases the battle on t483. The selection, seed and completed foreground are supplied. Presentation tasks, empty transformation windows, an unstalled divider and synchronous CX4 command $10 are environmental assumptions. No full emulator trace or external movie is required.
- At t694 the body chooses volley and on t752 divides 89×256 by 48. The order is emission t802, all five initializations t803, all five columns t812. With player X=5944, positions are 5832,5884,5936,5988,6040. The third hits at t842 (HP 12 to 10), enters script three with one tick left and retires t852. Its Y remains 921 + 128/256. The other four clear on t859. A separate single shot leaves (2,161) fractions in the first slot at t1011.
- At t852 the outer visibility tail runs after $00:DB67. The header is zero when $00:D43F reads the $1398 attributes for a presentation record. The display latch has returned to $81 and the frame index is 20. OverdriveBlade.OnThink kills an inactive child before normal submission, and OverdriveBladeControl.Visible is false there. Check whether the extra submitted record reaches the screen. A CPU record alone does not establish a visible frame.
- The second volley is chosen on t1018 and emitted on t1108. All five integer origins are (5950,821). Fractions are (2,161), (0,0), (0,128), (0,0), (0,0). After 16 admissions at t1124 the integer heights are 724,723,724,723,723. Replaying just the release with these fractions reproduces all 80 motion, frame and duration rows. Fresh slots instead give five 723s. All five retire together on t1172 in this path.
- OverdriveOstrichControl.Emit supplies integer origins. OverdriveBladeControl.Initialize takes the fractions of that new origin. Its relocation preserves the current fraction but lacks this earlier slot history. Follow both the old position and the request ordinal when comparing the engine. The control tests also impose return classes zero, one and $80 directly at the height boundaries. They do not establish that a real overlap is possible beyond the previous visibility latch.

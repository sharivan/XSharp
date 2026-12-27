# X2 — Overdrive Ostrich checks facing once, aims later and advances the landing pose immediately

Entry `$08:EEBD` at file offset `$046EBD` in the unheadered image. X2 USA event $35, type 3. The $00:D211 pass reaches $08:E989 with D at the body, DBR=$06, decimal clear and M8/X8. Action $0A indexes $08:EA52. The existing dispatch $08:EEAA uses even +$03 as a byte displacement from $08:EEAF. Words $EEBD, $EEEE and $EF8C at $08:EEAF, EEB1 and EEB9 select phases 0, 2 and 10. The first initializes selector 14 and either accepts it or immediately replaces it with 13, with zero script advances. $08:F625 returns C from integer positions and bit 6 of +$11. In the arena the right-facing case requires body X strictly below player X. Equality accepts left facing. A negative +$0F in phase two flips facing after reinitialization, without rereading player X. A second marker in phase four samples that later X for movement. Blade origin still follows facing. The actor first integrates and then tests resolved contact in phase ten. Only floor bit 2 starts selector 18 and requests cue $71. The common RTS returns with byte widths and no caller-visible flag contract.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Ostrich body at D | +$03 | 1 | Even phase byte at the volley dispatch. | `08:EEBF`, `08:EEE5`, `08:EEF4`, `08:EF9C` |
| Ostrich body at D | +$0F | 1 | Negative marker from the turn script. | `08:EEEE` |
| Ostrich body at D | +$11 | 1 | Bit 6 faces right. XOR toggles this bit after the pose update. | `08:EEFC`, `08:EF00` |
| Ostrich body at D | +$1A | 2 | Signed horizontal speed in units of 1/256 pixel. | `08:EEC9` |
| Ostrich body at D | +$1C | 2 | Signed upward speed in units of 1/256 pixel. | `08:EECE` |
| Ostrich body at D | +$1E | 2 | Word gravity initialized through separate byte writes. | `08:EED7`, `08:EEDB` |
| Ostrich body at D | +$20 | 2 | Word pointer to upright terrain descriptor $06:CF06. | `08:EED3` |
| Ostrich body at D | +$2B | 1 | Terrain contact flags. Bit 2 admits the landing script. | `08:EF94`, `08:EF96` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:EED1` | `06 CF` | `06` | `06:CF06` | `08:EED0` | Immediate word pointer to the upright descriptor. |
| `08:EEC4` | `90 C6 08` | encoded | `08:C690` | `08:EEC3` | Initialize the pose. No animation advance on this path. |
| `08:EEDE` | `25 F6 08` | encoded | `08:F625` | `08:EEDD` | Compare body and player integer X against current facing. |
| `08:EEEA` | `90 C6 08` | encoded | `08:C690` | `08:EEE9` | Initialize turn over the first script, still without advancing. |
| `08:EEF9` | `90 C6 08` | encoded | `08:C690` | `08:EEF8` | Initialize selector 14 before changing orientation. |
| `08:EF03` | `C9 F6` | `08` | `08:F6C9` | `08:EF02` | Advance once via $08:C673, including the flip visit. |
| `08:EF8D` | `8D D9 00` | encoded | `00:D98D` | `08:EF8C` | Integrate speed, gravity and position after the held volley. |
| `08:EF91` | `5E CD 08` | encoded | `08:CD5E` | `08:EF90` | Resolve the stage foreground and update the contact mask. |
| `08:EFA1` | `90 C6 08` | encoded | `08:C690` | `08:EFA0` | Initialize the landing pose. |
| `08:EFA7` | `1E 85 00` | encoded | `00:851E` | `08:EFA6` | Submit the cue through the CPU command service. |
| `08:EFAB` | `C9 F6` | `08` | `08:F6C9` | `08:EFAA` | Advance one pose whether airborne or just landed. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:EEBD

Choose the volley preparation or replace it with a turn before returning.

```asm
; Source    M   X   Instruction       Interpretation
08:EEBD   8   8   LDA #$04          ; Default directly to phase four.
08:EEBF   8   8   STA $03           ; Store phase before any facing test.
08:EEC1   8   8   LDA #$0E          ; Select group $49 script 14.
08:EEC3   8   8   JSL $08C690       ; Initialize the pose. No animation advance on this path.
08:EEC7   8   8   REP #$20          ; Switch A to word width for motion and the shape pointer.
08:EEC9  16   8   STZ $1A           ; Zero both horizontal speed bytes.
08:EECB  16   8   LDA #$070D        ; Positive upward launch speed 1805/256.
08:EECE  16   8   STA $1C           ; Store the full speed before either preparatory phase.
08:EED0  16   8   LDA #$CF06        ; Use the upright descriptor at $06:CF06.
08:EED3  16   8   STA $20           ; Replace the previous shape pointer.
08:EED5  16   8   SEP #$20          ; Restore A8.
08:EED7   8   8   STZ $1F           ; Clear the high byte of gravity.
08:EED9   8   8   LDA #$40          ; Set gravity to one quarter pixel per admitted movement step.
08:EEDB   8   8   STA $1E           ; Write the low byte after the high byte.
08:EEDD   8   8   JSL $08F625       ; Compare body and player integer X against current facing.
08:EEE1   8   8   BCS $08:EEED      ; Carry set keeps phase four with selector 14.
08:EEE3   8   8   LDA #$02          ; Otherwise prepare a turn.
08:EEE5   8   8   STA $03           ; Replace the phase before changing the selector.
08:EEE7   8   8   LDA #$0D          ; Select group $49 script 13.
08:EEE9   8   8   JSL $08C690       ; Initialize turn over the first script, still without advancing.
```

### 08:EEED

Both facing outcomes return immediately.

```asm
; Source    M   X   Instruction       Interpretation
08:EEED   8   8   RTS               ; Return through the action dispatcher.
```

### 08:EEEE

Wait on the old marker, then flip after selection and advance the new pose.

```asm
; Source    M   X   Instruction       Interpretation
08:EEEE   8   8   BIT $0F           ; Copy flag bit 7 to N. A is irrelevant to the branch.
08:EEF0   8   8   BPL $08:EF02      ; Skip the flip while the old script has no negative marker.
08:EEF2   8   8   LDA #$04          ; Resume phase four.
08:EEF4   8   8   STA $03           ; Publish the preparation phase.
08:EEF6   8   8   LDA #$0E          ; Reuse the same script as the no-turn path.
08:EEF8   8   8   JSL $08C690       ; Initialize selector 14 before changing orientation.
08:EEFC   8   8   LDA $11           ; Read the current sprite attribute.
08:EEFE   8   8   EOR #$40          ; Invert only horizontal facing.
08:EF00   8   8   STA $11           ; Preserve all other bits.
08:EF02   8   8   JSR $F6C9         ; Advance once via $08:C673, including the flip visit.
08:EF05   8   8   RTS               ; Return to the body contact tail.
```

### 08:EF8C

Resume movement and dispatch landing only after terrain resolution.

```asm
; Source    M   X   Instruction       Interpretation
08:EF8C   8   8   JSL $00D98D       ; Integrate speed, gravity and position after the held volley.
08:EF90   8   8   JSL $08CD5E       ; Resolve the stage foreground and update the contact mask.
08:EF94   8   8   LDA $2B           ; Read the returned contact byte.
08:EF96   8   8   AND #$04          ; Keep only the floor bit.
08:EF98   8   8   BEQ $08:EFAA      ; No floor. Stay in phase ten and still advance.
08:EF9A   8   8   LDA #$0C          ; Select phase twelve.
08:EF9C   8   8   STA $03           ; Publish landing before the pose and command.
08:EF9E   8   8   LDA #$12          ; Select script 18.
08:EFA0   8   8   JSL $08C690       ; Initialize the landing pose.
08:EFA4   8   8   LDA #$71          ; Request command $71.
08:EFA6   8   8   JSL $00851E       ; Submit the cue through the CPU command service.
08:EFAA   8   8   JSR $F6C9         ; Advance one pose whether airborne or just landed.
08:EFAD   8   8   RTS               ; Return without clearing vertical speed.
```

## Sources

- `docs/parity/native-code/x2/x2-overdrive-ostrich.md`
- `docs/parity/native-code/x2/x2-shared-08ea62.md`
- `docs/parity/native-code/x2/x2-shared-08f66d.md`
- `docs/parity/native-code/x2/x2-actor-tiranos.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-service-00d98d.md`
- `docs/parity/native-code/x2/x2-actor-disk-boy08.md`
- `docs/parity/native-code/x2/x2-pool-f653-24.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-07.md`
- `docs/bosses/review/X2-OverdriveOstrich.md`
- `XSharp.Bosses.X2/Controllers/OverdriveOstrichControl.cs`
- `XSharp.Tests/X2OverdriveOstrichControlTests.cs`
- `tools/parity/test_x2_bank08_ostrich_hop.py`
- `tools/parity/test_x2_bank07_08_crab_ostrich.py`
- `tools/parity/test_x2_ostrich_volley.py`

## Open questions

- volley_samples sets up the stage-seven event 99 at (6184,908), right facing, 24 HP, empty projectile pool, no active player shot, seed 13. At t0 the real decision picks action ten. Supply player Y=978 and X initially four pixels ahead or behind the body. Cross at three pixels per update toward the opposite 96-pixel offset. Only the body moves through the stage floor in this control. The harness supplies the quotient for the observed register writes and the low clock byte. Children are held after allocation.
- Starting ahead selects $2F:CD80 with 16 visits left on t1. Starting behind selects $2F:CD72 with six visits left after both writes on t1, reaches the negative marker on t19 and flips at t20, which already decrements the new 16 to 15. The turn costs 18 visits. The first variant starts moving left one update after aiming on t40 while facing right. The other aims right on t58 while facing left. Both use magnitude 512. Position holds from aim+29 through aim+66 inclusive, with five $17 requests at aim+50. Origins (6129,800) and (6239,800) retain the respective facing offsets despite opposite movement.
- First floor contact is t138 or t152. The downward velocities 2099 and 1843 persist. Both enter $2F:CDAF with three visits left and return to decision 61 visits later. OverdriveOstrichControl.PrepareFacing, TurnIfReady and Shoot have this order in source. BladeRequestsOccurOnceAtThePreAdvanceMarker uses a target staying ahead, so retain the crossing and both non-level-floor controls. This probe does not compare a live managed terrain callback or full scheduler timing.

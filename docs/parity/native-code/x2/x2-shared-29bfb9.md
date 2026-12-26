# X2 — Zero high-target approach and one-time fortress map change

Entry `$29:BFB9` at file offset `$14BFB9` in the unheadered image. Mode two action eight uses the six-entry step table at $29:BFAD. D is the $68 actor, DBR=$06 and A/X/Y are bytes. Step four compares the low byte of the absolute X distance before moving. Below 32 it stops immediately. Otherwise it moves and tests walls or ceiling after correction, ignoring floor. Both stopping paths clear $7F:CD90 before selecting step six and pose eight. The close high-target decision can also enter step six directly. Animation bit six at $29:BFEC triggers a shake with X=2, step eight and a command before the separate latch at $29:C00A. Only the first pass updates terrain and requests the stronger shake and small effect.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor at D | +$11 | 1 | Facing bit for the movement service. | `29:BFC0` |
| Actor at D | +$2B | 1 | Post-correction stop mask. | `29:BFD2` |
| Long WRAM | $7F:CD90 | 1 | Cleared on approach termination. | `29:BFDA` |
| Long WRAM | $7F:CD91 | 1 | One-time latch initialized at $29:BB4E. | `29:C00A`, `29:C011` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `29:BFBA` | `20 C6` | `29` | `29:C620` | `29:BFB9` | Compute the word X magnitude, exposing the low byte. |
| `29:BFC5` | `3A D9 00` | encoded | `00:D93A` | `29:BFC4` | Apply rightward motion. |
| `29:BFCB` | `19 D9 00` | encoded | `00:D919` | `29:BFCA` | Apply leftward motion. |
| `29:BFCF` | `5E CD 08` | encoded | `08:CD5E` | `29:BFCE` | Resolve the new actor position. |
| `29:C018` | `00 A8 2A` | encoded | `2A:A800` | `29:C017` | Apply the first 17 foreground words. |
| `29:C01E` | `00 A8 2A` | encoded | `2A:A800` | `29:C01D` | Apply the next 24 words. |
| `29:C028` | `B2 DF 08` | encoded | `08:DFB2` | `29:C027` | Request the second shake before $29:C02B prepares the effect. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 29:BFB9

Stop at close range before moving, otherwise choose the horizontal service

```asm
; Source    M   X   Instruction       Interpretation
29:BFB9   8   8   JSR $C620         ; Compute the word X magnitude, exposing the low byte.
29:BFBC   8   8   CMP #$20          ; Compare with 32.
29:BFBE   8   8   BCC $29:BFD8      ; Below 32 skip motion and contact tests.
29:BFC0   8   8   BIT $11           ; Read facing into V.
29:BFC2   8   8   BVC $29:BFCA      ; Clear V takes the left path.
29:BFC4   8   8   JSL $00D93A       ; Apply rightward motion.
29:BFC8   8   8   BRA $29:BFCE      ; Join terrain correction.
```

### 29:BFCA

Stop on a side or ceiling and clear the active effect

```asm
; Source    M   X   Instruction       Interpretation
29:BFCA   8   8   JSL $00D919       ; Apply leftward motion.
29:BFCE   8   8   JSL $08CD5E       ; Resolve the new actor position.
29:BFD2   8   8   LDA $2B           ; Read contacts.
29:BFD4   8   8   AND #$0B          ; Exclude floor from the stop mask.
29:BFD6   8   8   BEQ $29:BFE8      ; With no wall or ceiling, keep approaching.
29:BFD8   8   8   LDA #$00          ; Prepare zero.
29:BFDA   8   8   STA $7FCD90       ; Clear the active effect before step six.
```

### 29:C00A

Commit the map change once before attempting the extra effect

```asm
; Source    M   X   Instruction       Interpretation
29:C00A   8   8   LDA $7FCD91       ; Read the encounter latch.
29:C00E   8   8   BNE $29:C034      ; Once set, skip both changes, the second shake and allocation.
29:C010   8   8   INC A             ; Increment zero to one.
29:C011   8   8   STA $7FCD91       ; Commit before the first map call.
29:C015   8   8   LDA #$08          ; Choose program eight.
29:C017   8   8   JSL $2AA800       ; Apply the first 17 foreground words.
29:C01B   8   8   LDA #$09          ; Choose program nine.
29:C01D   8   8   JSL $2AA800       ; Apply the next 24 words.
29:C021   8   8   LDA #$3C          ; Load 60 visits.
29:C023   8   8   LDX #$04          ; Select magnitude four.
29:C025   8   8   LDY #$01          ; Set Y to one.
29:C027   8   8   JSL $08DFB2       ; Request the second shake before $29:C02B prepares the effect.
```

## Sources

- `docs/bosses/X2.md`
- `XSharp.Bosses.X2/Module.cs`
- `docs/parity/native-code/x2/x2-shared-298083.md`
- `docs/parity/native-code/x2/x2-shared-29c7a7.md`
- `docs/parity/native-code/x2/x2-pool-f653-3f.md`
- `docs/parity/native-code/x2/x2-pool-fa37-2e.md`
- `tools/parity/native_map_programs.py`
- `docs/parity/native-code/x2/x2-shared-29c740.md`
- `tools/parity/test_x2_bank29_fortress.py`

## Open questions

- On the stage 05 grid the regression compares the actual ordered writes with both independently decoded map programs. Selector eight at $04:E3E4 supplies 17 words and selector nine at $04:E41B supplies 24. The 82 byte writes match in order. A full small pool still commits both programs and the latch. The $29:C60D allocator itself respects failure. An available slot receives ID $3F, argument six. The retrigger control supplies animation bit six again and sees only the first shake.
- Both orientations are tested at distances 31 and 32 on the edited room floor. A target moved farther away on subsequent visits causes a wall stop. XSharp has no matching $68 handler in this checkout. Keep the approach condition separate from the one-shot map change, and the two shake requests separate from any displayed result. No visible tile or hardware timing claim follows from the WRAM checks.

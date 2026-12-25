# X1 — Actor material probes and Crusher floor replacement

Static X1 review for SHA-1 449a00631208fbcc8d58209e66d0d488674b7fb1. The actor entry used by $88:8270 and $81:9D76 converts D into an entity index and joins the documented foreground sampler. The accumulator carries the low material byte, while the final PLD sets Z and N from the restored direct page. Crusher's detached head tests both sides at Y+32 before allowing changes at Y+24. The attached drill proceeds to the Y+24 row on contact. The replacement pass compares raw material bytes, writes the right column before the left and exposes a provisional map to subsequent probes. A four-bit index selects the final map word. An adjacent broken map receives a single independent recalculation, including the map above the current column. The explicit map writer shares the foreground index routine with the sampler. This order matters when two adjacent changes are visible to later probes in the same update.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Crusher head direct page | +$01 | 1 | Detached routine state. The retirement transition writes four, including cases where terrain replacement was skipped. | `82:871A` |
| Crusher head direct page | +$03 | 1 | Attached drill substate. Contact enters state six. | `82:879E` |
| Crusher head direct page | +$05 | 2 | Integer head X in pixels. Each column recomputes its world coordinate with either +8 or -8. Neighbor updates add sign-extended offsets. | `82:89D5`, `82:8A4D`, `82:8BC8` |
| Crusher head direct page | +$08 | 2 | Integer head Y in pixels. Column writes use +24, eight pixels above the detached gate's +32 row. | `82:89DD`, `82:8A55`, `82:8BD0` |
| Crusher head direct page | +$0B | 1 | Attached head delay initialized to 16 on impact. | `82:87A8` |
| Crusher head direct page | +$0E | 1 | Zero bypasses the detached fall and landing work. The managed comparison interprets this as the prior visibility flag. | `82:86D5`, `82:86D7` |
| Crusher head direct page | +$0F | 1 | One-pass latch. Set if the right column caused the effect request so the left need not request it again. | `82:89BA`, `82:89CE`, `82:8A44`, `82:8A46` |
| Crusher head direct page | +$19 | 1 | Secondary four-bit mask for a broken neighbor. Bit 3 selects material $10. Bits 0, 1, 2 encode right, lower and left codes at least $34 respectively. | `82:8B5B`, `82:8B63`, `82:8B76`, `82:8B89`, `82:8BA3`, `82:8BD9`, `82:8BF0` |
| Crusher head direct page | +$1F | 1 | Primary four-bit mask. Bit 3 selects material $35. Bits 0, 1, 2 encode right, lower and left edges. The upper probe can refresh a neighbor and contributes no bit. | `82:89BC`, `82:89CC`, `82:8A13`, `82:8A42`, `82:8AF7`, `82:8B17`, `82:8B3E`, `82:8AA2` |
| Crusher head direct page | +$29 | 1 | Signed horizontal probe offset in pixels. The detached gate goes left then right. The replacement pass goes right then left. Neighbors use 16-pixel steps. | `82:86F3`, `82:8705`, `82:89B8`, `82:8A30`, `82:8ADE`, `82:8AFE`, `82:8BB1` |
| Crusher head direct page | +$2A | 1 | Signed vertical probe offset in pixels. The detached gate uses +32. The replacement row is +24. Its vertical neighbors are +40 and +8. | `82:86EF`, `82:89B4`, `82:8A2C`, `82:8B25`, `82:8B45`, `82:8BBE` |
| Crusher head direct page | +$2B | 1 | Contact flags after the collision resolver. Bit 2 permits the impact path. | `82:86E1`, `82:86E3`, `82:8796`, `82:8798` |
| X1 low WRAM | $0000 | 2 | Integer world X of the sample or explicit replacement, with the local offsets rebuilt after neighbor calls. | `82:89DA`, `82:8A07`, `82:8A52`, `82:8A7F`, `82:8BCD`, `84:911D` |
| X1 low WRAM | $0002 | 2 | Integer world Y of the sample or replacement. | `82:89E3`, `82:8A10`, `82:8A5B`, `82:8A88`, `82:8BD6`, `84:911D` |
| X1 low WRAM | $0008 | 2 | New map word for an explicit replacement. The common index helper leaves this input available at $84:9120. | `82:89F4`, `82:8A1D`, `82:8A6C`, `82:8A95`, `82:8BE3`, `84:9120` |
| X1 low WRAM | $0B92 | 3 | Little-endian 24-bit material-table base. Low word from $0B92 and bank from $0B94. A word fetch also reads $0B95, which is outside the pointer. | `84:90FE`, `84:9103`, `84:9108` |
| X1 low WRAM | $0010 | 3 | Temporary long material pointer at D zero. The indirect load adds the map ID as a byte index. | `84:9101`, `84:9106`, `84:9108` |
| X1 foreground cell words at $7E:2000 | +X | 2 | Live map ID at an even byte offset from the foreground scene index. Both paths use the same cell address. | `84:90F6`, `84:90F9`, `84:911D`, `84:9122` |
| X1 ROM bank $86 | $C0EA | 32 | Sixteen little-endian map IDs, stride two. Index is a four-bit neighbor mask, including the family bit. The values range from $0300 to $030B. They are map numbers rather than code addresses. | `82:8A1A`, `82:8A92`, `82:8BE0` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `84:90A1` | `A4 90` | `84` | `84:90A4` | `84:90A0` | Long-call wrapper enters the actor adapter in program bank $84. |
| `84:90F7` | `6A 91` | `84` | `84:916A` | `84:90F6` | Compute the foreground index for a material read. |
| `84:9112` | `15 91` | `84` | `84:9115` | `84:9111` | Local entry of the explicit foreground map writer. |
| `84:911E` | `6A 91` | `84` | `84:916A` | `84:911D` | Compute the matching index for a map write. |
| `82:86F6` | `A0 90 84` | encoded | `84:90A0` | `82:86F5` | Detached left material at signed offset (-8,+32). |
| `82:8708` | `A0 90 84` | encoded | `84:90A0` | `82:8707` | Detached right material at signed offset (+8,+32). |
| `82:8716` | `B2 89` | `82` | `82:89B2` | `82:8715` | Detached head invokes the two-column routine after the material gate. |
| `82:87AB` | `B2 89` | `82` | `82:89B2` | `82:87AA` | Attached drill invokes the same routine after the pulse setup. |
| `82:89BF` | `A0 90 84` | encoded | `84:90A0` | `82:89BE` | Right column probe (+8,+24). |
| `82:8A35` | `A0 90 84` | encoded | `84:90A0` | `82:8A34` | Left column probe (-8,+24). |
| `82:89F8` | `11 91 84` | encoded | `84:9111` | `82:89F7` | Right provisional map write. |
| `82:8A70` | `11 91 84` | encoded | `84:9111` | `82:8A6F` | Left provisional map write. |
| `82:8A21` | `11 91 84` | encoded | `84:9111` | `82:8A20` | Right final map write. |
| `82:8A99` | `11 91 84` | encoded | `84:9111` | `82:8A98` | Left final map write. |
| `82:89FE` | `D9 8A` | `82` | `82:8AD9` | `82:89FD` | Right column four-neighbor walk. |
| `82:8A76` | `D9 8A` | `82` | `82:8AD9` | `82:8A75` | Left column four-neighbor walk. |
| `82:8AF1` | `5B 8B` | `82` | `82:8B5B` | `82:8AF0` | Recalculate the broken right neighbor. |
| `82:8B11` | `5B 8B` | `82` | `82:8B5B` | `82:8B10` | Recalculate the broken left neighbor. |
| `82:8B38` | `5B 8B` | `82` | `82:8B5B` | `82:8B37` | Recalculate the broken lower neighbor. |
| `82:8B58` | `5B 8B` | `82` | `82:8B5B` | `82:8B57` | Recalculate the broken upper neighbor. |
| `82:8BE7` | `11 91 84` | encoded | `84:9111` | `82:8BE6` | Commit a broken neighbor's corrected map. |
| `82:8BEB` | `D7 B8 80` | encoded | `80:B8D7` | `82:8BEA` | Separate display update after the neighbor write. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 84:90A0

Long-call entry with the actor base in D. The Crusher callers shown here use M8/X8.

```asm
; Source    M   X   Instruction       Interpretation
84:90A0   8   8   JSR $90A4         ; Call the local actor adapter with D as the actor base. $88:8270 consumes an exact $3B comparison. $81:9D76 passes the material through a separate water-related wrapper.
84:90A3   8   8   RTL               ; RTL leaves the status from the local return intact.
```

### 84:90A4

Adapt an actor-relative probe to the existing direct-page-zero sampler.

```asm
; Source    M   X   Instruction       Interpretation
84:90A4   8   8   PHD               ; Push the 16-bit actor direct page.
84:90A5   8   8   PHX               ; Preserve X before widening it. This saves one byte on the illustrated path.
84:90A6   8   8   PHP               ; Save P for the shared return.
84:90A7   8   8   REP #$30          ; Widen A and both indices.
84:90A9  16  16   TDC
84:90AA  16  16   TAX               ; Use the former direct page as the absolute 16-bit actor index.
84:90AB  16  16   LDA #$0000
84:90AE  16  16   TCD               ; Set D to zero for global scratch and indexed actor accesses.
84:90AF  16  16   SEP #$20          ; Use M8/X16 for the signed offset arithmetic.
84:90B1   8  16   BRA $84:90BA      ; Join $84:90BA. Actor +$29 and +$2A are signed byte offsets added to integer words +$05 and +$08. The separate prologue at $84:90B3 takes an existing actor index.
```

### 84:90F6

Material lookup after the shared coordinate arithmetic and REP at $84:90F4. This tail connects the read to the map writer below.

```asm
; Source    M   X   Instruction       Interpretation
84:90F6  16  16   JSR $916A         ; Compute the foreground byte offset. The helper indexes $7E:E800 using the scene row and column and adds the offset within a 16 by 16 grid of words.
84:90F9  16  16   LDA $7E2000,X     ; Read the current map word, including a replacement by $84:9111.
84:90FD  16  16   TAY               ; Use the full map ID as the byte offset in the material directory.
84:90FE  16  16   LDA $0B92
84:9101  16  16   STA $10           ; Stage the low word of the material base address.
84:9103  16  16   LDA $0B94
84:9106  16  16   STA $12           ; The next low byte supplies the bank. Only three of the four staged bytes form the long pointer.
84:9108  16  16   LDA [$10],Y       ; Fetch a word at base plus Y. There is no multiplication of the map ID by two.
84:910A  16  16   AND #$00FF        ; Keep its low byte, including bits 6 and 7.
84:910D  16  16   PLP               ; Restore caller widths and flags, replacing the AND result flags.
```

### 84:910E

Actor return after PLP restored the caller's widths.

```asm
; Source    M   X   Instruction       Interpretation
84:910E   8   8   PLX               ; Pop X at its entry width. A retains the material.
84:910F   8   8   PLD               ; PLD restores D and overwrites N and Z from that word. A zero material alone does not set the return Z flag.
84:9110   8   8   RTS               ; RTS returns to $84:90A3 with the PLD flags.
```

### 84:9111

Foreground map writer, shown for the first provisional write. Final writes enter with M16/X8.

```asm
; Source    M   X   Instruction       Interpretation
84:9111  16  16   JSR $9115         ; Call the local writer with coordinates in global scratch $0000 and $0002 and the new map word at $0008.
84:9114  16  16   RTL               ; Return to the map-changing actor. Neither return instruction depends on the index width.
```

### 84:9115

Compute the same foreground index using explicit scratch coordinates. PHP saves the incoming widths on both call paths.

```asm
; Source    M   X   Instruction       Interpretation
84:9115  16  16   PHP               ; Save status before forcing both widths to 16.
84:9116  16  16   PHD               ; Save the actor direct page.
84:9117  16  16   REP #$30
84:9119  16  16   LDA #$0000
84:911C  16  16   TCD               ; Select direct page zero for coordinates and the new map word.
84:911D  16  16   JSR $916A         ; Resolve the cell using the same program-bank entry as the material sampler.
84:9120  16  16   LDA $08           ; Load the full replacement map word from global scratch.
84:9122  16  16   STA $7E2000,X     ; Replace the live WRAM map immediately. This store is separate from the later display update.
84:9126  16  16   PLD               ; Restore the actor direct page.
84:9127  16  16   PLP               ; Restore the caller's widths. X and Y were scratch registers.
```

### 84:9128

Width-independent return shown for a provisional write.

```asm
; Source    M   X   Instruction       Interpretation
84:9128  16  16   RTS               ; Return to the long-call wrapper.
```

### 82:86D5

Detached head visibility, landing and preflight probes. The effect helper saves P at $84:A4AB and restores it at $84:A4A9. The actor is in M8/X8 for the offset stores.

```asm
; Source    M   X   Instruction       Interpretation
82:86D5   8   8   LDA $0E
82:86D7   8   8   BEQ $82:8718      ; Skip the fall if the previous visibility byte is zero and go to the phase change.
82:86D9   8   8   JSL $828174       ; Advance the detached head. The movement helper saves status on entry.
82:86DD   8   8   JSL $8491BE       ; Resolve contact before probing materials. The collision wrapper saves P and D.
82:86E1   8   8   LDA $2B
82:86E3   8   8   BIT #$04
82:86E5   8   8   BEQ $82:871C      ; No ground contact returns without falling through to phase four.
82:86E7   8   8   JSL $84A4AB       ; Trigger the impact effect before testing whether any map will be replaced.
82:86EB   8   8   STZ $27           ; Clear the head field at +$27 even if the later probes suppress terrain replacement.
82:86ED   8   8   LDA #$20
82:86EF   8   8   STA $2A           ; Select the gate row 32 pixels below the integer head position.
82:86F1   8   8   LDA #$F8
82:86F3   8   8   STA $29           ; Start eight pixels left.
82:86F5   8   8   JSL $8490A0       ; Probe the actor-relative material.
82:86F9   8   8   BEQ $82:8707      ; This BEQ tests the restored D. For nonzero actor D, fall through even when A is zero.
82:86FB   8   8   CMP #$0D
82:86FD   8   8   BCC $82:8718      ; Unsigned codes below $0D skip the ground update.
82:86FF   8   8   CMP #$34
82:8701   8   8   BEQ $82:8718      ; Exact $34 also skips the update.
82:8703   8   8   LDA #$08
82:8705   8   8   STA $29           ; Use +8 for the second probe.
82:8707   8   8   JSL $8490A0       ; Probe the right side on the same row.
82:870B   8   8   BEQ $82:8715      ; The immediate BEQ again sees Z from PLD. A normal, nonzero actor address falls through.
82:870D   8   8   CMP #$0D
82:870F   8   8   BCC $82:8718      ; Reject a right code below $0D.
82:8711   8   8   CMP #$34
82:8713   8   8   BEQ $82:8718      ; Reject exact $34 on the right.
82:8715   8   8   JSR $89B2         ; Invoke the two-column change only after the separate gate checks.
82:8718   8   8   LDA #$04
82:871A   8   8   STA $01           ; Write phase four even when the gate skipped the terrain call.
82:871C   8   8   RTS
```

### 82:8792

Attached drill after collision resolution. The byte contact mask and pulse call precede the terrain update.

```asm
; Source    M   X   Instruction       Interpretation
82:8792   8   8   JSL $8491BE       ; Resolve contact on the attached drill path using the same status-saving wrapper.
82:8796   8   8   LDA $2B
82:8798   8   8   BIT #$04          ; Test bit 2 of the contact byte.
82:879A   8   8   BEQ $82:87AD      ; With no contact, jump past the impact setup.
82:879C   8   8   LDA #$06
82:879E   8   8   STA $03           ; Enter substate six.
82:87A0   8   8   LDA #$1E
82:87A2   8   8   JSL $84A333       ; Pass 30 to the pulse routine. Its PHP and PLP preserve M8/X8.
82:87A6   8   8   LDA #$10
82:87A8   8   8   STA $0B           ; Set the head countdown to 16.
82:87AA   8   8   JSR $89B2         ; Enter the same two-column writer without the detached head's preliminary row test.
82:87AD   8   8   JMP $8929         ; Continue at the head's common chain update.
```

### 82:89B2

Right column at integer (X+8,Y+24). The sole admission test here is an unsigned byte comparison.

```asm
; Source    M   X   Instruction       Interpretation
82:89B2   8   8   LDA #$18
82:89B4   8   8   STA $2A           ; Set the work row to 24 pixels below the head.
82:89B6   8   8   LDA #$08
82:89B8   8   8   STA $29           ; Set the right offset to +8.
82:89BA   8   8   STZ $0F           ; Clear the latch for the once-per-impact effect batch.
82:89BC   8   8   STZ $1F           ; Clear the primary replacement mask.
82:89BE   8   8   JSL $8490A0       ; Read the current right material.
82:89C2   8   8   CMP #$34
82:89C4   8   8   BCC $82:8A2A      ; If it is below $34, leave the right cell intact and start the left column.
82:89C6   8   8   CMP #$35
82:89C8   8   8   BNE $82:89CE      ; Only exact $35 selects the second family.
82:89CA   8   8   LDA #$08
82:89CC   8   8   STA $1F           ; Initialize mask bit 3 for $35.
82:89CE   8   8   INC $0F           ; Latch that the right column already requested the shared effect batch.
82:89D0   8   8   JSR $8AA5         ; Request the effect batch once. The helper forces X16, attempts allocations from Y=5 down to zero and returns through SEP #$10 at $82:8AD6.
82:89D3   8   8   REP #$31          ; Set A and index width to 16 and clear carry for the X addition.
82:89D5  16  16   LDA $05
82:89D7  16  16   ADC #$0008
82:89DA  16  16   STA $0000         ; Store X+8 in absolute scratch.
82:89DD  16  16   LDA $08
82:89DF  16  16   CLC
82:89E0  16  16   ADC #$0018
82:89E3  16  16   STA $0002         ; Store Y+24 in absolute scratch.
82:89E6  16  16   LDX #$0307        ; Default provisional map ID for other admitted materials.
82:89E9  16  16   LDA $1F
82:89EB  16  16   AND #$00FF
82:89EE  16  16   BEQ $82:89F3      ; Keep $0307 if the family bit is clear.
82:89F0  16  16   LDX #$0304        ; Use $0304 for the $35 family.
82:89F3  16  16   TXA
82:89F4  16  16   STA $0008         ; Place the 16-bit map ID at $0008.
82:89F7  16  16   JSL $849111       ; Write the provisional cell before sampling any neighbor.
```

### 82:89FB

Refresh adjacent cells, then recompute the original point for the right column's final map.

```asm
; Source    M   X   Instruction       Interpretation
82:89FB  16  16   SEP #$30          ; Restore byte widths before the neighbor walk.
82:89FD   8   8   JSR $8AD9         ; Build +$1F and refresh immediately adjacent broken maps. This changes the probe offsets.
82:8A00   8   8   REP #$21          ; Use A16 with X8 and clear carry.
82:8A02  16   8   LDA $05
82:8A04  16   8   ADC #$0008
82:8A07  16   8   STA $0000         ; Rebuild X+8 because neighboring probes used the global scratch words.
82:8A0A  16   8   LDA $08
82:8A0C  16   8   CLC
82:8A0D  16   8   ADC #$0018
82:8A10  16   8   STA $0002         ; Rebuild Y+24.
82:8A13  16   8   LDA $1F
82:8A15  16   8   AND #$00FF
82:8A18  16   8   ASL A             ; Scale the low-byte mask by two for a 16-bit table entry.
82:8A19  16   8   TAX
82:8A1A  16   8   LDA $C0EA,X       ; Read the replacement map ID at $86:C0EA plus twice the four-bit mask, assuming the level data bank $86.
82:8A1D  16   8   STA $0008         ; Pass the selected map word to the writer.
82:8A20  16   8   JSL $849111       ; Commit the right column before processing the left.
82:8A24  16   8   JSL $80B8D7       ; Request display refresh after the final write. $80:B8DB saves the bank, D and P. $80:B9C7 restores status.
82:8A28  16   8   SEP #$20          ; Return to byte accumulator mode.
```

### 82:8A2A

Left column at integer (X-8,Y+24). A prior right-side change remains visible.

```asm
; Source    M   X   Instruction       Interpretation
82:8A2A   8   8   LDA #$18
82:8A2C   8   8   STA $2A           ; Reset the work row after the earlier neighbor scan.
82:8A2E   8   8   LDA #$F8
82:8A30   8   8   STA $29           ; Select the signed offset -8.
82:8A32   8   8   STZ $1F           ; Clear the mask for the new column, preserving +$0F.
82:8A34   8   8   JSL $8490A0       ; Read the current left material.
82:8A38   8   8   CMP #$34
82:8A3A   8   8   BCC $82:8AA2      ; Skip the left replacement for codes below $34.
82:8A3C   8   8   CMP #$35
82:8A3E   8   8   BNE $82:8A44      ; Only $35 changes the initial family.
82:8A40   8   8   LDA #$08
82:8A42   8   8   STA $1F           ; Start with mask bit 3 set.
82:8A44   8   8   LDA $0F
82:8A46   8   8   BNE $82:8A4B      ; If the right column already triggered effects, skip a second batch.
82:8A48   8   8   JSR $8AA5         ; Request effects on the first successful column.
82:8A4B   8   8   REP #$31          ; Force both widths to 16 and clear carry.
82:8A4D  16  16   LDA $05
82:8A4F  16  16   ADC #$FFF8
82:8A52  16  16   STA $0000         ; Use X-8, adding signed $FFF8 modulo 65536.
82:8A55  16  16   LDA $08
82:8A57  16  16   CLC
82:8A58  16  16   ADC #$0018
82:8A5B  16  16   STA $0002         ; Use Y+24.
82:8A5E  16  16   LDX #$0307
82:8A61  16  16   LDA $1F
82:8A63  16  16   AND #$00FF
82:8A66  16  16   BEQ $82:8A6B      ; Keep $0307 when the mask is zero.
82:8A68  16  16   LDX #$0304        ; Choose $0304 for the second family.
82:8A6B  16  16   TXA
82:8A6C  16  16   STA $0008         ; Stage the provisional map word.
82:8A6F  16  16   JSL $849111       ; Change the left map before examining its neighbors.
```

### 82:8A73

Finalize the left column. Clear the primary mask on both exit paths.

```asm
; Source    M   X   Instruction       Interpretation
82:8A73  16  16   SEP #$30
82:8A75   8   8   JSR $8AD9         ; Refresh neighbors, including the right column if its material now selects a broken map.
82:8A78   8   8   REP #$21
82:8A7A  16   8   LDA $05
82:8A7C  16   8   ADC #$FFF8
82:8A7F  16   8   STA $0000         ; Rebuild X-8 in absolute scratch.
82:8A82  16   8   LDA $08
82:8A84  16   8   CLC
82:8A85  16   8   ADC #$0018
82:8A88  16   8   STA $0002         ; Rebuild Y+24.
82:8A8B  16   8   LDA $1F
82:8A8D  16   8   AND #$00FF
82:8A90  16   8   ASL A             ; Double the four-bit mask.
82:8A91  16   8   TAX
82:8A92  16   8   LDA $C0EA,X       ; Use the same 16-word table as the right column.
82:8A95  16   8   STA $0008         ; Stage the final map ID.
82:8A98  16   8   JSL $849111       ; Write the left column using the resolved index.
82:8A9C  16   8   JSL $80B8D7       ; Request display-side refresh after the WRAM change.
82:8AA0  16   8   SEP #$20
82:8AA2   8   8   STZ $1F           ; Clear the primary mask even when the left probe was rejected.
82:8AA4   8   8   RTS
```

### 82:8AD9

First neighbor, one cell to the right of the active column.

```asm
; Source    M   X   Instruction       Interpretation
82:8AD9   8   8   LDA $29
82:8ADB   8   8   CLC
82:8ADC   8   8   ADC #$10
82:8ADE   8   8   STA $29           ; Move the signed X offset right by 16 pixels.
82:8AE0   8   8   JSL $8490A0       ; Read the right neighbor after the provisional center write.
82:8AE4   8   8   CMP #$34
82:8AE6   8   8   BCS $82:8AF5      ; A raw value at least $34 sets the right-edge bit.
82:8AE8   8   8   CMP #$0F
82:8AEA   8   8   BEQ $82:8AF0      ; Code $0F requires an independent neighbor recalculation.
82:8AEC   8   8   CMP #$10
82:8AEE   8   8   BNE $82:8AF9      ; Only the remaining code $10 also requests a recalculation.
82:8AF0   8   8   JSR $8B5B         ; Rebuild this broken neighbor without propagating a second refresh.
82:8AF3   8   8   BRA $82:8AF9      ; Proceed without setting the right-edge bit.
```

### 82:8AF5

Right edge is present.

```asm
; Source    M   X   Instruction       Interpretation
82:8AF5   8   8   LDA #$01
82:8AF7   8   8   TSB $1F           ; OR bit 0 into the primary mask.
```

### 82:8AF9

Second neighbor, one cell left of the active column.

```asm
; Source    M   X   Instruction       Interpretation
82:8AF9   8   8   LDA $29
82:8AFB   8   8   SEC
82:8AFC   8   8   SBC #$20
82:8AFE   8   8   STA $29           ; Subtract 32 pixels from the previous right offset.
82:8B00   8   8   JSL $8490A0       ; Fetch the left material.
82:8B04   8   8   CMP #$34
82:8B06   8   8   BCS $82:8B15      ; An unsigned code at least $34 takes the left-edge path.
82:8B08   8   8   CMP #$0F
82:8B0A   8   8   BEQ $82:8B10      ; Rebuild a broken $0F neighbor.
82:8B0C   8   8   CMP #$10
82:8B0E   8   8   BNE $82:8B19      ; Skip rebuilding unless the other broken code $10 matches.
82:8B10   8   8   JSR $8B5B         ; Recompute the left neighbor from three surrounding edges.
82:8B13   8   8   BRA $82:8B19      ; Skip the primary left-edge bit for a broken map.
```

### 82:8B15

Left edge is present.

```asm
; Source    M   X   Instruction       Interpretation
82:8B15   8   8   LDA #$04
82:8B17   8   8   TSB $1F           ; OR bit 2 into the primary mask.
```

### 82:8B19

Third neighbor, below the current column.

```asm
; Source    M   X   Instruction       Interpretation
82:8B19   8   8   LDA $29
82:8B1B   8   8   CLC
82:8B1C   8   8   ADC #$10
82:8B1E   8   8   STA $29           ; Restore the original X offset.
82:8B20   8   8   LDA $2A
82:8B22   8   8   CLC
82:8B23   8   8   ADC #$10
82:8B25   8   8   STA $2A           ; Move the vertical probe down one cell.
82:8B27   8   8   JSL $8490A0       ; Fetch the lower material.
82:8B2B   8   8   CMP #$34
82:8B2D   8   8   BCS $82:8B3C      ; Codes at least $34 set the lower-edge bit.
82:8B2F   8   8   CMP #$0F
82:8B31   8   8   BEQ $82:8B37      ; Rebuild the lower $0F neighbor.
82:8B33   8   8   CMP #$10
82:8B35   8   8   BNE $82:8B40      ; Other codes skip recalculation except $10.
82:8B37   8   8   JSR $8B5B         ; Recompute the lower broken neighbor once.
82:8B3A   8   8   BRA $82:8B40      ; Skip the primary lower-edge bit.
```

### 82:8B3C

Lower edge is present.

```asm
; Source    M   X   Instruction       Interpretation
82:8B3C   8   8   LDA #$02
82:8B3E   8   8   TSB $1F           ; OR bit 1 into the primary mask.
```

### 82:8B40

Fourth neighbor, above the current column. There is no corresponding mask bit.

```asm
; Source    M   X   Instruction       Interpretation
82:8B40   8   8   LDA $2A
82:8B42   8   8   SEC
82:8B43   8   8   SBC #$20
82:8B45   8   8   STA $2A           ; Move up by 32 pixels from the lower probe.
82:8B47   8   8   JSL $8490A0       ; Fetch the upper material.
82:8B4B   8   8   CMP #$34
82:8B4D   8   8   BCS $82:8B5A      ; A code at least $34 ends the scan without changing the mask.
82:8B4F   8   8   CMP #$0F
82:8B51   8   8   BEQ $82:8B57      ; Refresh an upper neighbor with code $0F.
82:8B53   8   8   CMP #$10
82:8B55   8   8   BNE $82:8B5A      ; Skip further work unless the code is $10.
82:8B57   8   8   JSR $8B5B         ; Recalculate the upper broken neighbor.
82:8B5A   8   8   RTS               ; Return with the probe offset on the upper cell. The caller rebuilds its own center.
```

### 82:8B5B

Rebuild one adjacent broken map. The entry receives raw material $0F or $10 in A and the neighbor's signed offsets in the record. This helper issues three reads and no recursive calls.

```asm
; Source    M   X   Instruction       Interpretation
82:8B5B   8   8   STZ $19           ; Reset the secondary mask without changing the material in A.
82:8B5D   8   8   CMP #$10
82:8B5F   8   8   BNE $82:8B65      ; Only $10 selects the second family.
82:8B61   8   8   LDA #$08
82:8B63   8   8   STA $19           ; Initialize bit 3 for a broken $10 map.
82:8B65   8   8   LDA $29
82:8B67   8   8   CLC
82:8B68   8   8   ADC #$10
82:8B6A   8   8   STA $29           ; Probe 16 pixels right of the broken neighbor.
82:8B6C   8   8   JSL $8490A0       ; Read the right material relative to that neighbor.
82:8B70   8   8   CMP #$34
82:8B72   8   8   BCC $82:8B78      ; Below $34, leave bit 0 clear.
82:8B74   8   8   LDA #$01
82:8B76   8   8   TSB $19           ; Set the secondary right bit.
82:8B78   8   8   LDA $29
82:8B7A   8   8   SEC
82:8B7B   8   8   SBC #$20
82:8B7D   8   8   STA $29           ; Move two cells left from the right position.
82:8B7F   8   8   JSL $8490A0       ; Read the left material.
82:8B83   8   8   CMP #$34
82:8B85   8   8   BCC $82:8B8B      ; Below $34, leave bit 2 clear.
82:8B87   8   8   LDA #$04
82:8B89   8   8   TSB $19           ; Set the secondary left bit.
82:8B8B   8   8   LDA $29
82:8B8D   8   8   CLC
82:8B8E   8   8   ADC #$10
82:8B90   8   8   STA $29           ; Return X to the broken neighbor.
82:8B92   8   8   LDA $2A
82:8B94   8   8   CLC
82:8B95   8   8   ADC #$10
82:8B97   8   8   STA $2A           ; Move down a cell.
82:8B99   8   8   JSL $8490A0       ; Read the lower material.
82:8B9D   8   8   CMP #$34
82:8B9F   8   8   BCC $82:8BA5      ; Below $34, leave bit 1 clear.
82:8BA1   8   8   LDA #$02
82:8BA3   8   8   TSB $19           ; Set the secondary lower bit.
82:8BA5   8   8   LDA $2A
82:8BA7   8   8   SEC
82:8BA8   8   8   SBC #$10
82:8BAA   8   8   STA $2A           ; Restore the original neighbor Y offset.
82:8BAC   8   8   STZ $0001         ; Initialize the X sign-extension byte to zero.
82:8BAF   8   8   LDA $29
82:8BB1   8   8   STA $0000         ; Store the low byte of signed X.
82:8BB4   8   8   BPL $82:8BB9      ; Nonnegative X keeps a zero high byte.
82:8BB6   8   8   DEC $0001         ; Negative X receives high byte $FF.
82:8BB9   8   8   STZ $0003         ; Initialize the Y sign-extension byte.
82:8BBC   8   8   LDA $2A
82:8BBE   8   8   STA $0002         ; Store the low byte of signed Y.
82:8BC1   8   8   BPL $82:8BC6      ; Nonnegative Y keeps a zero high byte.
82:8BC3   8   8   DEC $0003         ; Negative Y receives high byte $FF.
82:8BC6   8   8   REP #$21          ; Clear carry and widen A for the absolute coordinate sums.
82:8BC8  16   8   LDA $05
82:8BCA  16   8   ADC $0000
82:8BCD  16   8   STA $0000         ; Pass head X plus signed neighbor X.
82:8BD0  16   8   LDA $08
82:8BD2  16   8   CLC
82:8BD3  16   8   ADC $0002
82:8BD6  16   8   STA $0002         ; Pass head Y plus signed neighbor Y.
82:8BD9  16   8   LDA $19
82:8BDB  16   8   AND #$00FF
82:8BDE  16   8   ASL A             ; Double the low-byte secondary mask for a word lookup.
82:8BDF  16   8   TAX
82:8BE0  16   8   LDA $C0EA,X       ; Fetch the map from the same bank-$86 table.
82:8BE3  16   8   STA $0008         ; Stage the replacement word.
82:8BE6  16   8   JSL $849111       ; Commit this neighbor before the main walk resumes.
82:8BEA  16   8   JSL $80B8D7       ; Request display refresh for this neighbor.
82:8BEE  16   8   SEP #$20
82:8BF0   8   8   STZ $19           ; Clear the secondary mask without disturbing the primary one.
82:8BF2   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-terrain-slopes.md`
- `MegaEDXCore/Research/mmx1-slope-contact.json`
- `docs/parity/native-code/x1/x1-bosspider.md`
- `docs/parity/native-code/x1/x1-water-surface.md`
- `docs/parity/x1-intro/README.md`
- `XSharp.Enemies.X1/Enemies/Functional/CrusherTerrain.cs`
- `XSharp.Enemies.X1/Enemies/Functional/CrusherMotion.cs`
- `XSharp.Tests/CrusherTerrainTests.cs`
- `XSharp.Enemies.X1/Enemies/Functional/CrusherParts.cs`
- `XSharp.Enemies.X1/Enemies/Functional/Crusher.cs`
- `XSharp.Tests/CrusherMotionTests.cs`

## Open questions

- XSharp.Enemies.X1/Enemies/Functional/CrusherTerrain.cs and docs/parity/x1-intro/README.md cite $82:89B9 and $82:8B62 for the USA Rev 1 movie revision. In the pinned extraction revision those positions are operands and the verified JSR targets are $82:89B2 and $82:8B5B. Keep the two address sets separate. No Rev 1 binary comparison was performed.
- The shared sampler body from $84:90BA and the scene index at $84:916A are covered in x1-terrain-slopes.md. The short material return is shown here for an actor calling with X8. No assumption is made that Y or condition codes are preserved across this call.
- Static only. The controlled material grids in CrusherTerrainTests.cs exercise update order and immediate neighbor writes. The tests were not run here. Actual slot exhaustion, stage-specific material pointer contents, display refresh and whole-scene timing remain unverified.
- CrusherMotion.AdvanceHead proceeds directly from detached contact to its BreakGround helper. That helper tests Y+24 to invoke the terrain callback. In the pinned ROM the earlier Y+32 probes reject $34 and codes below $0D on either side for nonzero actor D. A useful regression would supply a uniform $34 floor after contact and compare attached versus detached calls. No live discrepancy or applicability to another revision has been established.

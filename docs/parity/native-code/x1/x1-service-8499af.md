# X1 — Facing-dependent obstruction before walking and dashing

X1 SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. The two long calls to $84:99AF use the already stored facing in +$11 bit 6. Idle can first write a new direction to +$69, but the ordinary end-of-update merge into +$11 comes later. The helper samples the leading side at two heights, lower first. A material whose low six bits are $34 through $3F immediately sets carry. Only two misses permit the separate +$2C side mask to decide. For the idle descriptor at $86:A552, the offsets are X = +8 or -8 and Y = +8 then -10 pixels. Carry alone identifies an obstruction. The routine leaves the last probe offsets in the player record, with no write to action, facing, coordinates or contact bytes. At $81:8130 the player wrapper selects M8/X8 and direct page $0BA8. The descriptor assumes the startup data bank $86 from $80:801B..801E. The local sampler preserves caller widths and direct page.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page $0BA8 | +$02 | 1 | Action byte. An unobstructed idle request selects $02 or $04. The remaining vertical tests may still write $24 or $28. | `81:835B`, `81:8365`, `81:96E9`, `81:96FB` |
| Player direct page $0BA8 | +$03 | 1 | Action substate byte. Zero enters idle setup and two selects the continuing idle route. New action requests reset it to zero. | `81:82E9`, `81:82F4`, `81:835D`, `81:96EB`, `81:96FD` |
| Player direct page $0BA8 | +$11 | 1 | Sprite attribute byte. Bit 6 set selects the right probe and mask $01. Clear selects the left probe and mask $02. This is read twice on the two-miss path. | `84:99B7`, `84:99F3`, `81:818F`, `81:8195` |
| Player direct page $0BA8 | +$20 | 2 | Little-endian descriptor offset. The data bank supplies the bank byte. No null or length check guards the two reads in the side helper. | `81:8300`, `84:99B1`, `84:99D9` |
| Player direct page $0BA8 | +$29 | 1 | Signed X sample displacement in integer pixels. The descriptor center receives either +(half-width + 1) or -(half-width + 1). Both heights use this byte. | `84:99C1`, `81:836E` |
| Player direct page $0BA8 | +$2A | 1 | Signed Y sample displacement in integer pixels. A lower hit leaves the lower offset, all other side exits leave the upper offset. A subsequent downward probe writes +24. | `84:99CE`, `84:99E6`, `81:8372` |
| Player direct page $0BA8 | +$2B | 1 | Primary terrain contacts included in the earlier combined snapshot. The final side fallback does not read this byte. | `81:813C` |
| Player direct page $0BA8 | +$2C | 1 | Secondary contacts. Bit 0 is right and bit 1 is left for this test. The wrapper clears the byte after the player phase returns. | `81:813E`, `84:99FA`, `81:8165` |
| Player direct page $0BA8 | +$37 | 1 | Held directions. Bits 0 and 1 are consumed by the direction helper, bits 2 and 3 select remaining down and up checks. | `81:834E`, `81:8368`, `81:837E` |
| Player direct page $0BA8 | +$3B | 1 | Fresh high input byte. A set bit 7 enables the earlier jump clearance check. | `81:8339`, `81:833B` |
| Player direct page $0BA8 | +$4F | 1 | Unsigned walking resume counter. A nonzero value decreases before obstruction testing, even if no walk is requested. | `81:8348`, `81:834C`, `81:835F` |
| Player direct page $0BA8 | +$5E | 1 | Snapshot formed by combining +$2B and +$2C before the phase handler. Its value can differ from the byte selected for the side fallback. | `81:8140` |
| Player direct page $0BA8 | +$69 | 1 | Requested facing, conventionally $00 for left and $40 for right. The ordinary wrapper merges it into +$11 after the phase. | `81:834E`, `81:8193` |
| Current descriptor, idle $86:A552 | +$05 | 1 | Signed X center in pixels. Idle descriptor value 0. Applied after choosing the signed leading offset. | `84:99BE` |
| Current descriptor, idle $86:A552 | +$06 | 1 | Signed Y center in pixels. The idle value $FF represents -1. | `84:99C3`, `84:99DB` |
| Current descriptor, idle $86:A552 | +$07 | 1 | Horizontal half-width in pixels. The idle value 7 becomes an eight-pixel displacement on either side. | `84:99B3` |
| Current descriptor, idle $86:A552 | +$08 | 1 | Vertical half-height in pixels. The idle value is 17. Added below and subtracted above the center. | `84:99C7`, `84:99DF` |
| Current descriptor, idle $86:A552 | +$09 | 1 | Vertical inset of each side sample in pixels. The idle value 8 moves both probes nine pixels away from the center for half-height 17. | `84:99CB`, `84:99E3` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:82EE` | `F2 82` | `81` | `81:82F2` | `81:82EB` | First word of the idle substate table, indexed by byte offset 0. |
| `81:82F0` | `1B 83` | `81` | `81:831B` | `81:82EB` | Second word of the idle substate table, indexed by byte offset 2. |
| `81:82FE` | `52 A5` | `86` | `86:A552` | `81:82FD` | Immediate 16-bit offset stored at +$20 and loaded into X by $84:99B1. World geometry occupies bytes 5 through 9 with DBR $86. |
| `81:8340` | `58 99 84` | encoded | `84:9958` | `81:833F` | Jump clearance can bypass the walking probe. |
| `81:834F` | `76 95` | `81` | `81:9576` | `81:834E` | Direction helper called before the idle obstruction test. |
| `81:8354` | `AF 99 84` | encoded | `84:99AF` | `81:8353` | Idle requests use the incoming sprite orientation even if requested facing has changed. |
| `81:9781` | `AF 99 84` | encoded | `84:99AF` | `81:9780` | Dash admission maps the same carry result to A equal to one on rejection or zero on success. |
| `84:99D1` | `A4 90` | `84` | `84:90A4` | `84:99D0` | Near call to the terrain material sampler for the lower point, using the current direct page. |
| `84:99E9` | `A4 90` | `84` | `84:90A4` | `84:99E8` | Upper point uses the same local sampler only after a lower miss. |
| `81:8375` | `70 9D` | `81` | `81:9D70` | `81:8374` | Downward idle check uses the gated material lookup. |
| `81:837C` | `F7 96` | `81` | `81:96F7` | `81:837B` | A lower material match requests action $28. |
| `81:8385` | `B1 9F` | `81` | `81:9FB1` | `81:8384` | Upper-route material comparison returns its match in Z. |
| `81:838E` | `E5 96` | `81` | `81:96E5` | `81:838D` | A match on the upward route requests action $24. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:813C

Capture the broader player contact state before phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
81:813C   8   8   LDA $2B           ; Read the terrain contact byte.
81:813E   8   8   ORA $2C           ; Merge the second contact byte for ordinary controller tests.
81:8140   8   8   STA $5E           ; Save the combined snapshot at +$5E. The obstruction probe later consults +$2C directly.
```

### 81:8160

Bound the lifetime of the secondary contacts in the ordinary player wrapper.

```asm
; Source    M   X   Instruction       Interpretation
81:8160   8   8   LDX $01           ; Use the current primary phase as an index.
81:8162   8   8   JSR ($819A,X)     ; Run the phase before clearing secondary contacts. Walking and dash admission can still observe them.
81:8165   8   8   STZ $2C           ; Clear the entire secondary byte after phase return.
```

### 81:818F

Commit the requested direction at the common end of the update.

```asm
; Source    M   X   Instruction       Interpretation
81:818F   8   8   LDA $11           ; Read the sprite attribute byte used by the earlier side probe.
81:8191   8   8   AND #$3F          ; Keep its lower six bits.
81:8193   8   8   ORA $69           ; Merge the requested orientation from +$69.
81:8195   8   8   STA $11           ; Publish the resulting attributes. The ordinary idle direction helper writes +$69 before this point.
81:8197   8   8   PLD               ; Restore the previous direct page.
81:8198   8   8   PLP               ; Restore the saved status. The following RTL does not depend on register widths.
```

### 81:82E9

Select the idle initializer or the continuing idle path.

```asm
; Source    M   X   Instruction       Interpretation
81:82E9   8   8   LDX $03           ; An even substate byte is already a table offset.
81:82EB   8   8   JMP ($82EE,X)     ; Offset zero goes to $82F2, offset two to $831B in program bank $81.
```

### 81:82F2

Install the idle descriptor before any idle admission test.

```asm
; Source    M   X   Instruction       Interpretation
81:82F2   8   8   LDA #$02
81:82F4   8   8   STA $03           ; Select the continuing idle substate.
81:82F6   8   8   REP #$20          ; Use A16 for the following word writes. Index width stays eight.
81:82F8  16   8   LDA #$0178
81:82FB  16   8   STA $5C           ; Store the movement parameter separately from the geometry.
81:82FD  16   8   LDA #$A552        ; Load the descriptor address. Its second five-byte group supplies world geometry.
81:8300  16   8   STA $20           ; Store the complete pointer at +$20. This is the source of the ordinary idle offsets below.
```

### 81:8339

A successful idle jump request preempts both the direction change and the side test.

```asm
; Source    M   X   Instruction       Interpretation
81:8339   8   8   LDA $3B
81:833B   8   8   BIT #$80
81:833D   8   8   BEQ $81:8348      ; Without a fresh jump bit, continue to the walking request logic.
81:833F   8   8   JSL $849958       ; Run the distinct jump clearance test.
81:8343   8   8   BCS $81:8348      ; Blocked jump clearance branches to ordinary movement admission at $81:8348.
81:8345   8   8   JMP $95E2         ; Clearance lets the jump request exit before the resume counter changes.
```

### 81:8348

Idle caller. The input helper updates requested orientation, while obstruction reads the stored sprite orientation.

```asm
; Source    M   X   Instruction       Interpretation
81:8348   8   8   LDA $4F
81:834A   8   8   BEQ $81:834E      ; Keep an already exhausted resume counter at zero.
81:834C   8   8   DEC $4F           ; Age any remaining resume interval even if this tick will encounter a blocked side.
81:834E   8   8   JSR $9576         ; Read held horizontal input. $81:9576 writes +$69 for left or right and leaves +$11 unchanged.
81:8351   8   8   BEQ $81:8368      ; No direction bypasses the obstruction call and the pre-walk request.
81:8353   8   8   JSL $8499AF       ; Check the side chosen by +$11 bit 6 with the current descriptor.
81:8357   8   8   BCS $81:8368      ; Carry set skips both walking requests and continues with the other idle checks.
81:8359   8   8   LDA #$02
81:835B   8   8   STA $02           ; A clear result writes action 2 for pre-walk.
81:835D   8   8   STZ $03           ; Clear its substate before checking the resume interval.
81:835F   8   8   LDA $4F
81:8361   8   8   BEQ $81:8368      ; With no remaining window the pre-walk request still passes through the remaining idle checks.
81:8363   8   8   LDA #$04
81:8365   8   8   STA $02           ; A nonzero window replaces action 2 with action 4 and returns immediately.
81:8367   8   8   RTS
```

### 81:8368

An obstructed horizontal request can still reach the downward idle test.

```asm
; Source    M   X   Instruction       Interpretation
81:8368   8   8   LDA $37
81:836A   8   8   BIT #$04
81:836C   8   8   BEQ $81:837E      ; Without held down, proceed to the upward check.
81:836E   8   8   STZ $29           ; Discard the last horizontal offset for a probe at the player center.
81:8370   8   8   LDA #$18
81:8372   8   8   STA $2A           ; Overwrite the vertical offset with +24 pixels.
81:8374   8   8   JSR $9D70         ; Use the gated material reader. Its disabled path returns zero.
81:8377   8   8   CMP #$13
81:8379   8   8   BNE $81:837E      ; Only the exact returned byte $13 takes this exit.
81:837B   8   8   JMP $96F7         ; Request action $28. The earlier side obstruction does not cancel this route.
```

### 81:837E

The upward idle test can also overwrite the side probe offsets.

```asm
; Source    M   X   Instruction       Interpretation
81:837E   8   8   LDA $37
81:8380   8   8   BIT #$08
81:8382   8   8   BEQ $81:8390      ; Without held up, finish the ordinary idle checks.
81:8384   8   8   JSR $9FB1         ; Test the exact material $12 at relative Y zero and X offsets 0, +8, -8, stopping on a match.
81:8387   8   8   BNE $81:8390      ; A nonzero comparison result means no match.
81:8389   8   8   LDA #$2A
81:838B   8   8   STA $4E           ; Set the transition counter to $2A.
81:838D   8   8   JMP $96E5         ; Request action $24.
```

### 81:8390

Finish the ordinary idle branch.

```asm
; Source    M   X   Instruction       Interpretation
81:8390   8   8   LDA #$22
81:8392   8   8   CLC
81:8393   8   8   ADC $73           ; Add the player pose adjustment to the base value $22.
81:8395   8   8   JMP $9560         ; Tail-call the common pose routine without another action write here.
```

### 81:96E5

Record the matched upper-route request.

```asm
; Source    M   X   Instruction       Interpretation
81:96E5   8   8   SEP #$30          ; Normalize A and index widths to bytes.
81:96E7   8   8   LDA #$24
81:96E9   8   8   STA $02           ; Write action $24.
81:96EB   8   8   STZ $03           ; Reset the substate before returning.
81:96ED   8   8   RTS
```

### 81:96F7

Record the matched lower-route request.

```asm
; Source    M   X   Instruction       Interpretation
81:96F7   8   8   SEP #$30          ; Normalize A and index widths to bytes.
81:96F9   8   8   LDA #$28
81:96FB   8   8   STA $02           ; Write action $28.
81:96FD   8   8   STZ $03           ; Reset the substate before returning.
81:96FF   8   8   RTS
```

### 81:977D

Return the same rejection value for a failed dash state or a blocked side.

```asm
; Source    M   X   Instruction       Interpretation
81:977D   8   8   LDA #$01          ; A value of 1 makes the caller see Z clear.
81:977F   8   8   RTS
```

### 81:9780

Dash caller. States $00, $02, $04 or $0A reach this common check from $81:976D.

```asm
; Source    M   X   Instruction       Interpretation
81:9780   8   8   JSL $8499AF       ; Both command and button paths can use this test. The command refresh at $81:975C comes after acceptance.
81:9784   8   8   BCS $81:977D      ; Carry set forces a nonzero result even when a material compare happened to leave Z set.
81:9786   8   8   LDA #$00          ; Return zero with Z set to admit the dash request.
81:9788   8   8   RTS
```

### 84:99AF

Build the leading-side X offset and sample the lower point. Entry is M8/X8 from both long callers.

```asm
; Source    M   X   Instruction       Interpretation
84:99AF   8   8   REP #$11          ; Clear the index width flag and carry together. A remains eight bits.
84:99B1   8  16   LDX $20           ; Load the current 16-bit descriptor offset. Indexed absolute reads use DBR.
84:99B3   8  16   LDA $0007,X       ; Load horizontal half-width in pixels.
84:99B6   8  16   INC A             ; Add one pixel to reach beyond the hull. INC leaves carry clear.
84:99B7   8  16   BIT $11           ; Memory BIT transfers attribute bit 6 to V. It does not change carry.
84:99B9   8  16   BVS $84:99BE      ; Set bit 6 keeps the positive displacement, testing the right side.
84:99BB   8  16   EOR #$FF          ; Complement then increment for the negative displacement on the left.
84:99BD   8  16   INC A
84:99BE   8  16   ADC $0005,X       ; Add the descriptor X center, with carry still clear from entry. Byte arithmetic wraps.
84:99C1   8  16   STA $29           ; Save the resulting signed horizontal offset. Both probes share it.
84:99C3   8  16   LDA $0006,X       ; Load the vertical center offset.
84:99C6   8  16   CLC
84:99C7   8  16   ADC $0008,X       ; Add half-height.
84:99CA   8  16   SEC
84:99CB   8  16   SBC $0009,X       ; Subtract the inset. The ordinary idle descriptor gives -1 + 17 - 8 = +8.
84:99CE   8  16   STA $2A           ; Save the signed lower offset.
84:99D0   8  16   JSR $90A4         ; The local sampler adds signed offsets to the integer coordinates and returns a material byte in A. It saves P, X and direct page.
84:99D3   8  16   AND #$3F          ; Discard the two high material bits.
84:99D5   8  16   CMP #$34          ; Unsigned threshold test. A masked material of exactly $34 sets both carry and zero.
84:99D7   8  16   BCS $84:99FF      ; A hit skips the upper sample and the contact mask, leaving the lower offset at +$2A.
```

### 84:99D9

After a lower miss sample the upper point at the same X.

```asm
; Source    M   X   Instruction       Interpretation
84:99D9   8  16   LDX $20           ; Reload the descriptor word. The sampler restored the index width to 16 bits.
84:99DB   8  16   LDA $0006,X
84:99DE   8  16   SEC
84:99DF   8  16   SBC $0008,X       ; Subtract half-height from the vertical center.
84:99E2   8  16   CLC
84:99E3   8  16   ADC $0009,X       ; Add the inset. The idle descriptor gives -1 - 17 + 8 = -10.
84:99E6   8  16   STA $2A           ; Replace the lower offset with the upper offset.
84:99E8   8  16   JSR $90A4         ; Look up this second point. There is no center sample between the two heights.
84:99EB   8  16   AND #$3F          ; Apply the same six-bit material mask.
84:99ED   8  16   CMP #$34          ; The inclusive unsigned cutoff is again $34.
84:99EF   8  16   BCS $84:99FF      ; On a hit, preserve compare carry and skip the contact mask.
```

### 84:99F1

Only after both material misses, check the independent side bits.

```asm
; Source    M   X   Instruction       Interpretation
84:99F1   8  16   LDA #$01          ; Start with bit 0 for right-side contact.
84:99F3   8  16   BIT $11           ; Select the same orientation source as the geometric probe.
84:99F5   8  16   BVS $84:99F9      ; If bit 6 is set, keep mask $01.
84:99F7   8  16   LDA #$02          ; Otherwise choose mask $02 for left-side contact.
84:99F9   8  16   CLC               ; Default to carry clear for a free side.
84:99FA   8  16   AND $2C           ; Intersect the chosen bit with +$2C alone. Leave both contact bytes unchanged.
84:99FC   8  16   BEQ $84:99FF      ; A zero result returns clear carry.
84:99FE   8  16   SEC               ; The selected contact bit forces carry set even when both sampled tiles passed.
```

### 84:99FF

Return obstruction in carry with byte registers.

```asm
; Source    M   X   Instruction       Interpretation
84:99FF   8  16   SEP #$10          ; Restore eight-bit indexes without changing carry. This truncates the high bytes of X and Y.
84:9A01   8   8   RTL               ; A can contain a masked material, a selected contact bit or zero. Callers test carry first.
```

## Sources

- `docs/parity/x1-collision-regression/source.json`
- `docs/parity/x1-collision-regression/README.md`
- `docs/parity/native-code/x1/x1-player-states.md`
- `docs/parity/native-code/x1/x1-dash-command.md`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp/Engine/Entities/PlayerCommandDash.cs`
- `XSharp.Tests/X1WallReplayTests.cs`

## Open questions

- This review reads the local revision only. The README and some C# comments use Rev 1 call sites. The obstruction helper begins at the same address in both spans recorded by source.json, but the caller addresses below follow the local ROM.
- The descriptor is read from +$20 each time. The fixed offsets shown here follow only from the verified idle descriptor. Dash admission precedes dash initialization, so the wider dash hull is not a general assumption at entry.
- Player.cs uses lastDirection for a blocked idle turn. PlayerCommandDash.cs reads BlockedLeft or BlockedRight before assigning the requested facing. Those observations alone do not prove that the managed flags match the two ordered point samples and the independent +$2C fallback.
- No emulator, replay or test run. Useful boundaries for a later trace include material $33 versus $34, flagged material $F4, a lower-only hit, an upper-only hit, +$2B alone versus +$2C alone and a simultaneous turn with a dash request.

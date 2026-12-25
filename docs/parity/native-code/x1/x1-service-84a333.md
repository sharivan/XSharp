# X1 — Independent camera shake channels and pulse timing

Static X1 analysis traces both axes from command entry to camera publication. The default vertical entry $84:A333 takes the low A byte as duration and sets amplitude 3 and period 1. A new request overwrites that axis, restarts its phase and leaves the other axis enabled if it was already active. The camera consumes horizontal then vertical after its primary state handler. It decrements lifetime first, toggles phase on countdown expiry and adds a zero-extended pixel amplitude only on the clear phase. The 15-visit ceiling request therefore adds three pixels on visits 2, 4, 6, 8, 10, 12 and 14, then clears its enable bit on visit 15. These are additions inside the routine, not measured screen positions.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1F19 | 1 | Nonzero skips the camera call at $80:D28A on this scheduler path. Other callers can enter separately. | `80:D285`, `80:D288` |
| Camera direct page D = $1E48 | +$01 | 1 | Byte offset into the word table at $80:DE29. The three entries precede the first handler and the dispatch has no local bounds check. | `80:DDF9`, `80:DDFB` |
| Camera direct page D = $1E48 | +$30 ($1E78) | 1 | Bit 0 enables horizontal and bit 1 enables vertical. Initializers use byte TSB, consumers clear their own bit with byte TRB. The dispatch reads 16 bits but tests only the low byte. | `84:A32E`, `84:A350`, `80:DDFE`, `80:DE00`, `80:DE08`, `80:DE0A`, `80:E195`, `80:E1C6` |
| Camera direct page D = $1E48 | +$05 ($1E4D) | 2 | Horizontal camera word in pixels. The horizontal pulse adds unsigned amplitude with 16-bit wrap before subsequent camera services. | `80:E18B`, `80:E190`, `80:DE1C` |
| Camera direct page D = $1E48 | +$08 ($1E50) | 2 | Vertical camera word in pixels. The vertical pulse adds unsigned amplitude with 16-bit wrap before subsequent camera services. | `80:E1BC`, `80:E1C1`, `80:DE21` |
| Camera direct page D = $1E48 | +$31 ($1E79) | 1 | Horizontal lifetime. Remaining visits, predecremented before the phase. An enabled zero wraps on the first visit. | `84:A31D`, `80:E16B` |
| Camera direct page D = $1E48 | +$32 ($1E7A) | 1 | Vertical lifetime. Remaining visits, predecremented before the phase. An enabled zero wraps on the first visit. | `84:A33F`, `80:E19C` |
| Camera direct page D = $1E48 | +$36 ($1E7E) | 1 | Horizontal period. Reload count in surviving visits per phase change. The writer copies Y here and to the live countdown. | `84:A323`, `80:E179` |
| Camera direct page D = $1E48 | +$37 ($1E7F) | 1 | Vertical period. Reload count in surviving visits per phase change. The writer copies Y here and to the live countdown. | `84:A345`, `80:E1AA` |
| Camera direct page D = $1E48 | +$38 ($1E80) | 1 | Horizontal countdown. Live count. Zero after decrement toggles bit 7 and reloads the period. | `84:A326`, `80:E16F`, `80:E17B` |
| Camera direct page D = $1E48 | +$39 ($1E81) | 1 | Vertical countdown. Live count. Zero after decrement toggles bit 7 and reloads the period. | `84:A348`, `80:E1A0`, `80:E1AC` |
| Camera direct page D = $1E48 | +$3A ($1E82) | 1 | Horizontal strength. Unsigned amplitude from X, in pixels. Zero extension occurs in absolute scratch. | `84:A320`, `80:E181` |
| Camera direct page D = $1E48 | +$3B ($1E83) | 1 | Vertical strength. Unsigned amplitude from X, in pixels. Zero extension occurs in absolute scratch. | `84:A342`, `80:E1B2` |
| Camera direct page D = $1E48 | +$3C ($1E84) | 1 | Horizontal phase. Cleared on every request. Bit 7 clear permits the positive pulse, bit 7 set skips it. | `84:A329`, `80:E173`, `80:E177`, `80:E17D` |
| Camera direct page D = $1E48 | +$3D ($1E85) | 1 | Vertical phase. Cleared on every request. Bit 7 clear permits the positive pulse, bit 7 set skips it. | `84:A34B`, `80:E1A4`, `80:E1A8`, `80:E1AE` |
| Low WRAM | $0000 | 2 | Absolute two-byte scratch holding zero-extended strength, reused between the axes. | `80:E183`, `80:E186`, `80:E18D`, `80:E1B4`, `80:E1B7`, `80:E1BE` |
| Low WRAM | $00B4 | 2 | Published horizontal camera coordinate in pixels after the effect and later services. | `80:DE1E` |
| Low WRAM | $00B6 | 2 | Published vertical camera coordinate in pixels after the effect and later services. | `80:DE23` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:84D2` | `33 A3 84` | encoded | `84:A333` | `81:84D1` | Player ceiling interaction, 15 visits. |
| `87:943E` | `33 A3 84` | encoded | `84:A333` | `87:943D` | Flame Mammoth landing, 75 visits. |
| `82:D6DC` | `3C A3 84` | encoded | `84:A33C` | `82:D6DB` | Explicit vertical request with duration 120, amplitude 5 and period 2. |
| `87:BCEC` | `1A A3 84` | encoded | `84:A31A` | `87:BCEB` | Explicit horizontal request with duration 6, amplitude 5 and period 2. |
| `81:AF32` | `11 A3 84` | encoded | `84:A311` | `81:AF31` | Default horizontal request with duration 16. |
| `80:D28B` | `F1 DD` | `80` | `80:DDF1` | `80:D28A` | Camera pass under the scheduler gate. |
| `80:DE06` | `69 E1` | `80` | `80:E169` | `80:DE05` | Apply or expire the horizontal effect. |
| `80:DE10` | `9A E1` | `80` | `80:E19A` | `80:DE0F` | Apply or expire the vertical effect. |
| `80:DE13` | `CB E1` | `80` | `80:E1CB` | `80:DE12` | Downstream camera service before publication. |
| `80:DE1A` | `E6 B5` | `80` | `80:B5E6` | `80:DE19` | Conditional service before publication. |
| `80:DE29` | `2F DE` | `80` | `80:DE2F` | `80:DDFB` | Program-bank camera state word at byte offset $00. The effects run after the selected handler returns. |
| `80:DE2B` | `56 DE` | `80` | `80:DE56` | `80:DDFB` | Program-bank camera state word at byte offset $02. The effects run after the selected handler returns. |
| `80:DE2D` | `55 DE` | `80` | `80:DE55` | `80:DDFB` | Program-bank camera state word at byte offset $04. The effects run after the selected handler returns. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:84C7

Qualifying player ceiling interaction. The byte-mode air-control path records a two-step substate counter separately from the camera duration.

```asm
; Source    M   X   Instruction       Interpretation
81:84C7   8   8   LDA #$04
81:84C9   8   8   STA $03           ; Select jump substate four.
81:84CB   8   8   LDA #$02
81:84CD   8   8   STA $84           ; Set the short player counter to two.
81:84CF   8   8   LDA #$0F          ; Load 15 camera visits into the low accumulator byte.
81:84D1   8   8   JSL $84A333       ; Use the standard vertical amplitude and period.
81:84D5   8   8   RTS
```

### 87:9437

Flame Mammoth landing. The reviewed caller uses byte operands for both independent counters.

```asm
; Source    M   X   Instruction       Interpretation
87:9437   8   8   LDA #$1E
87:9439   8   8   STA $3A           ; Store the 30-update boss counter in the actor direct page.
87:943B   8   8   LDA #$4B          ; Request a separate duration of 75 camera visits.
87:943D   8   8   JSL $84A333       ; Use the same vertical channel as the ceiling impact.
87:9441   8   8   RTS
```

### 82:D6D5

A parameterized vertical request with one-byte immediate loads for X, Y and A.

```asm
; Source    M   X   Instruction       Interpretation
82:D6D5   8   8   LDX #$05          ; Select an unsigned amplitude of five pixels.
82:D6D7   8   8   LDY #$02          ; Request a phase change every two surviving visits.
82:D6D9   8   8   LDA #$78          ; Request a lifetime of 120.
82:D6DB   8   8   JSL $84A33C       ; Bypass the default X and Y loads.
```

### 87:BCE5

Missile terrain event with byte-sized amplitude, period and duration.

```asm
; Source    M   X   Instruction       Interpretation
87:BCE5   8   8   LDX #$05          ; Set amplitude to five pixels.
87:BCE7   8   8   LDY #$02          ; Choose a two-visit period.
87:BCE9   8   8   LDA #$06          ; Request six visits.
87:BCEB   8   8   JSL $84A31A       ; Initialize the parameterized horizontal channel.
```

### 81:AF2F

Another byte-mode caller selects fixed horizontal defaults.

```asm
; Source    M   X   Instruction       Interpretation
81:AF2F   8   8   LDA #$10          ; Request 16 visits.
81:AF31   8   8   JSL $84A311       ; Use the default horizontal entry.
```

### 84:A333

Default vertical request. The caller supplies the duration in A.

```asm
; Source    M   X   Instruction       Interpretation
84:A333   8   8   PHP               ; Save status before changing widths.
84:A334   8   8   SEP #$30          ; Select 8-bit A and indexes for the request.
84:A336   8   8   LDX #$03          ; Choose three pixels.
84:A338   8   8   LDY #$01          ; Choose a one-visit phase period.
84:A33A   8   8   BRA $84:A33F      ; Join the common writer without saving status twice.
```

### 84:A33C

Explicit vertical request. The reviewed caller already supplies byte arguments.

```asm
; Source    M   X   Instruction       Interpretation
84:A33C   8   8   PHP               ; Save caller status.
84:A33D   8   8   SEP #$30          ; Use low bytes of A, X and Y. The later PLP restores widths, not discarded high index bytes.
```

### 84:A33F

Overwrite the shared vertical request even if the same channel is already active.

```asm
; Source    M   X   Instruction       Interpretation
84:A33F   8   8   STA $1E7A         ; Write the supplied duration byte without a zero guard.
84:A342   8   8   STX $1E83         ; Store unsigned pixel strength from X.
84:A345   8   8   STY $1E7F         ; Keep the reload period from Y.
84:A348   8   8   STY $1E81         ; Start the live countdown at the same period.
84:A34B   8   8   STZ $1E85         ; Reset phase to zero before the first consumer visit.
84:A34E   8   8   LDA #$02
84:A350   8   8   TSB $1E78         ; Set bit mask $02 without clearing the other axis or any unrelated bits.
84:A353   8   8   PLP               ; Restore caller status. The next block describes the byte-mode callers shown here.
```

### 84:A354

Return to the reviewed vertical callers.

```asm
; Source    M   X   Instruction       Interpretation
84:A354   8   8   RTL               ; Return long. A contains the bit mask on the byte-mode path.
```

### 84:A311

Default horizontal request. The caller supplies the duration in A.

```asm
; Source    M   X   Instruction       Interpretation
84:A311   8   8   PHP               ; Save status before changing widths.
84:A312   8   8   SEP #$30          ; Select 8-bit A and indexes for the request.
84:A314   8   8   LDX #$03          ; Choose three pixels.
84:A316   8   8   LDY #$01          ; Choose a one-visit phase period.
84:A318   8   8   BRA $84:A31D      ; Join the common writer without saving status twice.
```

### 84:A31A

Explicit horizontal request. The reviewed caller already supplies byte arguments.

```asm
; Source    M   X   Instruction       Interpretation
84:A31A   8   8   PHP               ; Save caller status.
84:A31B   8   8   SEP #$30          ; Use low bytes of A, X and Y. The later PLP restores widths, not discarded high index bytes.
```

### 84:A31D

Overwrite the shared horizontal request even if the same channel is already active.

```asm
; Source    M   X   Instruction       Interpretation
84:A31D   8   8   STA $1E79         ; Write the supplied duration byte without a zero guard.
84:A320   8   8   STX $1E82         ; Store unsigned pixel strength from X.
84:A323   8   8   STY $1E7E         ; Keep the reload period from Y.
84:A326   8   8   STY $1E80         ; Start the live countdown at the same period.
84:A329   8   8   STZ $1E84         ; Reset phase to zero before the first consumer visit.
84:A32C   8   8   LDA #$01
84:A32E   8   8   TSB $1E78         ; Set bit mask $01 without clearing the other axis or any unrelated bits.
84:A331   8   8   PLP               ; Restore caller status. The next block describes the byte-mode callers shown here.
```

### 84:A332

Return to the reviewed horizontal callers.

```asm
; Source    M   X   Instruction       Interpretation
84:A332   8   8   RTL               ; Return long. A contains the bit mask on the byte-mode path.
```

### 80:D285

One scheduler path into the camera routine. Byte-mode caller, with the index width also visible in the camera initialization path.

```asm
; Source    M   X   Instruction       Interpretation
80:D285   8   8   LDX $1F19         ; Read the update gate before the camera and subsequent calls.
80:D288   8   8   BNE $80:D293      ; Nonzero bypasses this camera pass and continues at $80:D293.
80:D28A   8   8   JSR $DDF1         ; Enter the local camera routine when the gate is clear.
```

### 80:DDF1

Camera dispatch, effect consumption and publication. REP #$20 selects word A, retaining byte indexes.

```asm
; Source    M   X   Instruction       Interpretation
80:DDF1   8   8   PHP               ; Preserve caller status before widening A.
80:DDF2   8   8   PHD               ; Save the prior direct page.
80:DDF3   8   8   REP #$20
80:DDF5  16   8   LDA #$1E48
80:DDF8  16   8   TCD               ; Set D = $1E48 so +$30 is the shared flag byte at $1E78.
80:DDF9  16   8   LDX $01
80:DDFB  16   8   JSR ($DE29,X)     ; Run the indexed camera state first. The three reviewed table words use offsets $00, $02 and $04.
80:DDFE  16   8   LDA $30           ; Read a word containing flags and the adjacent horizontal lifetime. Only bit zero is tested here.
80:DE00  16   8   BIT #$0001
80:DE03  16   8   BEQ $80:DE08      ; Skip the horizontal consumer if bit zero is clear.
80:DE05  16   8   JSR $E169         ; Consume the horizontal request. Every exit returns with word A.
80:DE08  16   8   LDA $30           ; Reload the same word after any horizontal expiry.
80:DE0A  16   8   BIT #$0002        ; Mask only the vertical enable bit. The high byte cannot affect this test.
80:DE0D  16   8   BEQ $80:DE12      ; Skip the vertical consumer if bit one is clear.
80:DE0F  16   8   JSR $E19A         ; Consume the vertical request independently of horizontal activity.
80:DE12  16   8   JSR $E1CB         ; Run the subsequent camera service before publishing the final coordinates.
80:DE15  16   8   LDX $00
80:DE17  16   8   BEQ $80:DE1C      ; A zero byte at D+$00 skips the next service.
80:DE19  16   8   JSR $B5E6         ; Run the conditional service with the camera direct page.
80:DE1C  16   8   LDA $05
80:DE1E  16   8   STA $00B4         ; Copy the resulting horizontal camera word to $00B4.
80:DE21  16   8   LDA $08
80:DE23  16   8   STA $00B6         ; Copy the resulting vertical camera word to $00B6.
80:DE26  16   8   PLD               ; Restore the original direct page.
80:DE27  16   8   PLP               ; Recover the caller status saved on entry.
```

### 80:DE28

Return to the selected byte-mode caller.

```asm
; Source    M   X   Instruction       Interpretation
80:DE28   8   8   RTS               ; Return to the scheduler after publication.
```

### 80:E169

Consume the horizontal request. Camera dispatch enters with 16-bit A and 8-bit indexes.

```asm
; Source    M   X   Instruction       Interpretation
80:E169  16   8   SEP #$20          ; Narrow A and memory operations to one byte.
80:E16B   8   8   DEC $31           ; Predecrement the lifetime modulo 256. An active zero wraps to 255.
80:E16D   8   8   BEQ $80:E193      ; Expiry bypasses both the countdown and coordinate addition.
80:E16F   8   8   DEC $38           ; Predecrement the live countdown modulo 256.
80:E171   8   8   BNE $80:E17D      ; A positive or wrapped nonzero countdown preserves the current phase.
80:E173   8   8   LDA $3C
80:E175   8   8   EOR #$80          ; Invert only bit 7 on a countdown expiry.
80:E177   8   8   STA $3C           ; Commit the phase before deciding whether to apply the effect.
80:E179   8   8   LDA $36
80:E17B   8   8   STA $38           ; Reload the live countdown from its saved period.
80:E17D   8   8   LDA $3C
80:E17F   8   8   BMI $80:E197      ; Phase bit 7 set skips the coordinate write. The alternate phase adds no negative displacement.
80:E181   8   8   LDA $3A
80:E183   8   8   STA $0000         ; Copy the low strength byte to absolute scratch, outside the camera direct page.
80:E186   8   8   STZ $0001         ; Zero the high scratch byte, making the amplitude unsigned.
80:E189   8   8   REP #$21          ; Select 16-bit A and clear carry for the word addition.
80:E18B  16   8   LDA $05
80:E18D  16   8   ADC $0000         ; Add the zero-extended amplitude to the current camera word.
80:E190  16   8   STA $05           ; Write the result back to the live camera coordinate.
80:E192  16   8   RTS
```

### 80:E193

Expire the horizontal channel or return from the suppressed phase.

```asm
; Source    M   X   Instruction       Interpretation
80:E193   8   8   LDA #$01
80:E195   8   8   TRB $30           ; Clear only this channel enable bit. The other axis remains eligible.
80:E197   8   8   REP #$20          ; Suppressed phases join here without clearing the enable bit. Widen A for the caller.
80:E199  16   8   RTS
```

### 80:E19A

Consume the vertical request. Camera dispatch enters with 16-bit A and 8-bit indexes.

```asm
; Source    M   X   Instruction       Interpretation
80:E19A  16   8   SEP #$20          ; Narrow A and memory operations to one byte.
80:E19C   8   8   DEC $32           ; Predecrement the lifetime modulo 256. An active zero wraps to 255.
80:E19E   8   8   BEQ $80:E1C4      ; Expiry bypasses both the countdown and coordinate addition.
80:E1A0   8   8   DEC $39           ; Predecrement the live countdown modulo 256.
80:E1A2   8   8   BNE $80:E1AE      ; A positive or wrapped nonzero countdown preserves the current phase.
80:E1A4   8   8   LDA $3D
80:E1A6   8   8   EOR #$80          ; Invert only bit 7 on a countdown expiry.
80:E1A8   8   8   STA $3D           ; Commit the phase before deciding whether to apply the effect.
80:E1AA   8   8   LDA $37
80:E1AC   8   8   STA $39           ; Reload the live countdown from its saved period.
80:E1AE   8   8   LDA $3D
80:E1B0   8   8   BMI $80:E1C8      ; Phase bit 7 set skips the coordinate write. The alternate phase adds no negative displacement.
80:E1B2   8   8   LDA $3B
80:E1B4   8   8   STA $0000         ; Copy the low strength byte to absolute scratch, outside the camera direct page.
80:E1B7   8   8   STZ $0001         ; Zero the high scratch byte, making the amplitude unsigned.
80:E1BA   8   8   REP #$21          ; Select 16-bit A and clear carry for the word addition.
80:E1BC  16   8   LDA $08
80:E1BE  16   8   ADC $0000         ; Add the zero-extended amplitude to the current camera word.
80:E1C1  16   8   STA $08           ; Write the result back to the live camera coordinate.
80:E1C3  16   8   RTS
```

### 80:E1C4

Expire the vertical channel or return from the suppressed phase.

```asm
; Source    M   X   Instruction       Interpretation
80:E1C4   8   8   LDA #$02
80:E1C6   8   8   TRB $30           ; Clear only this channel enable bit. The other axis remains eligible.
80:E1C8   8   8   REP #$20          ; Suppressed phases join here without clearing the enable bit. Widen A for the caller.
80:E1CA  16   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-airborne-movement.md`
- `docs/parity/native-code/x1/x1-flame-mammoth.md`
- `tools/parity/extract_x1_terrain.py`
- `tools/parity/extract_x1_missile_source.py`
- `XSharpShared/Engine/Players/X1/X1HeadImpactShakeControl.cs`
- `XSharpShared/Engine/Enemies/X1/X1MissileControl.cs`
- `XSharpShared/Engine/Levels/SteppedShakeControl.cs`
- `XSharp/Engine/NativeX1Terrain.cs`
- `XSharp.Bosses.X1/Mammoth.cs`

## Open questions

- The ROM has one writable request per axis. NativeX1Terrain.cs adds head-impact and entity offsets, and Mammoth.cs owns an independent clock. Concurrent same-axis requests are a candidate difference. Their overlap in actual gameplay has not been demonstrated.
- SteppedShakeControl and X1HorizontalShakeControl reject a zero period and treat a zero duration as inactive. The ROM writers accept both. A live zero duration wraps to 255 on first use and a zero period wraps the countdown. No reviewed caller here requests those values.
- The low-WRAM interpretation assumes the normal mirrored data bank. Counts refer to visits to the enabled consumer, not guaranteed video frames. The scheduler gate, other camera callers and downstream camera services can affect observable timing and position. No playback or rendering was tested.

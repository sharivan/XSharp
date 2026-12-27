# X2 — Tubamail S release, slot accounting and child retirement

X2 USA SHA-1 637079014421563283cded6aeaa0604597b2e33c. The generator tests the shared count before opening but increments it at $08:F844 before requesting a child slot. Failure returns without a local rollback. The X2 dispatcher preserves the increment on failed reservations and decrements it on generated-child cleanup. The generator never keeps a pointer to its $58 child. The child's +$3A points instead to a separate launch effect, with a reverse link at effect +$0C. A falling child gets a setup visit followed by at most 20 moving visits. The effect allocation at $08:FAB3 runs even on setup and the terminal visit. Only successful allocations consume the random value. The falling setup and its effect allocations remain based on static analysis.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Enemy slot at $0D18 + $40 * n | +$00 | 1 | Activation byte in one of fifteen records. The scan checks this byte alone. Allocation checks it and +$01 as a word. | `00:D1C9`, `00:DAEA`, `08:F84D`, `00:DB5E` |
| Enemy slot at $0D18 + $40 * n | +$01 | 1 | Main routine offset. Both records use 0 setup, 2 active, 4 release. The child additionally uses 6 falling. | `08:F793`, `08:F7C1`, `08:F801`, `08:F89B`, `08:F8DF`, `08:F910`, `08:F91A`, `08:FA69` |
| Enemy slot at $0D18 + $40 * n | +$02 | 1 | Generator phase selects prepare or open. Child phase selects vertical or horizontal during normal movement, then setup, accelerating fall or constant-speed fall during destruction. | `08:F7D2`, `08:F835`, `08:F86B`, `08:F8F5`, `08:F96A`, `08:F9A1`, `08:FA08`, `08:FA40`, `08:FA4A` |
| Enemy slot at $0D18 + $40 * n | +$03 | 1 | Entry latch for generator preparation or child vertical setup. Horizontal child uses byte offsets 0, 2, 4 and 6. | `08:F808`, `08:F816`, `08:F824`, `08:F943`, `08:F984`, `08:F9A8`, `08:F9D9`, `08:F9E2`, `08:F9EC` |
| Enemy slot at $0D18 + $40 * n | +$04 | 3 | Fractional X followed by a two-byte integer. Generator writes only destination +$05..06. Integrator uses the whole 24-bit quantity. | `08:F85A`, `08:F85C`, `00:D9B6`, `00:D9C3` |
| Enemy slot at $0D18 + $40 * n | +$07 | 3 | Fractional Y followed by a two-byte integer. Spawn subtracts four from integer Y only. Fractional movement survives the horizontal delay. | `08:F85F`, `08:F862`, `08:F865`, `00:D9CC`, `00:D9DF` |
| Enemy slot at $0D18 + $40 * n | +$0A | 1 | Enemy ID $57 generator or $58 child. Used as an ordinal by the main directory and as ID minus one for setup. | `00:D221`, `00:DA2A`, `08:F852` |
| Enemy slot at $0D18 + $40 * n | +$0B | 1 | Child variant. Zero rises and consumes count, one descends and bypasses count cleanup. The native dispatch doubles the byte, while cleanup tests the raw byte against zero. | `08:F855`, `08:F921`, `08:F923`, `08:F9F5` |
| Enemy slot at $0D18 + $40 * n | +$0C | 2 | Optional placement link used by the generator and placed child cleanup. The generated child bypasses it. | `00:DB4F`, `00:DB58`, `08:F870`, `08:F9F9`, `08:FA00` |
| Enemy slot at $0D18 + $40 * n | +$0F | 1 | Generator script marker. Zero waits, negative ends opening, positive initiates an allocation attempt. | `08:F83E`, `08:F840`, `08:F842` |
| Enemy slot at $0D18 + $40 * n | +$11 | 1 | Actor flags. Bit 6 selects rightward movement, tested as V by byte BIT +$11 or word BIT +$10. | `04:81AD`, `04:81BD`, `08:F9BA`, `08:FA77`, `08:FA87` |
| Enemy slot at $0D18 + $40 * n | +$1A | 2 | Signed X velocity in 1/256 pixel units. Magnitude starts at $01C0 and increases by $40 per accelerating movement until $0480. | `08:F9C1`, `08:FA18`, `08:FA26`, `08:FA8B`, `08:FA96`, `00:D936`, `00:D953` |
| Enemy slot at $0D18 + $40 * n | +$1C | 2 | Signed Y speed in 1/256 pixel units. Native motion subtracts this speed, so positive means rising. | `08:F937`, `08:F97C`, `08:F9C3`, `08:FA28`, `00:D928`, `00:D949`, `00:D9CA` |
| Enemy slot at $0D18 + $40 * n | +$1E | 1 | Unsigned decrement to Y speed. Eight in the falling state. | `08:F9CB`, `08:FA34`, `00:D91D`, `00:D93E` |
| Enemy slot at $0D18 + $40 * n | +$1F | 1 | Unsigned X acceleration magnitude. Direction selects add or subtract. The cap routine clears this byte without writing the speed. | `08:F9C9`, `08:FA2E`, `08:FA9F`, `00:D92B`, `00:D94C` |
| Enemy slot at $0D18 + $40 * n | +$20 | 2 | Collision descriptor address. Under DBR $06 the generator uses $D900 and child $D905. The first four bytes encode signed center offsets and unsigned half-extents in XSharp. | `08:F7BB`, `08:F8C9` |
| Enemy slot at $0D18 + $40 * n | +$26 | 1 | Contact damage of two for the generator and one for the child. | `08:F7AC`, `08:F8B6` |
| Enemy slot at $0D18 + $40 * n | +$27 | 1 | Initial health of 24 for the generator and four for the child. | `08:F7A8`, `08:F8B2` |
| Enemy slot at $0D18 + $40 * n | +$33 | 1 | Cached flags merged back into +$11 during updates. | `08:F7A4`, `08:F7CE`, `08:F8AE`, `08:F8F1`, `08:FA04` |
| Enemy slot at $0D18 + $40 * n | +$34 | 1 | Local timer in handler visits. Generator 30, ascent gate 10, launch hold 16, falling movement 20. | `08:F814`, `08:F819`, `08:F941`, `08:F94E`, `08:F9CF`, `08:F9DC`, `08:FA38`, `08:FA4F` |
| Enemy slot at $0D18 + $40 * n | +$3A | 2 | Optional child-owned effect address. Only a valid active type $10 target receives the stop signal. No generator link is written here. | `08:F8CB`, `03:A572`, `03:A59E`, `03:A5B3`, `03:A5B5` |
| Enemy slot at $0D18 + $40 * n | +$3C | 2 | Unsigned integer spawn Y. The limit words wrap 192 pixels above or below this value. | `08:F8CF`, `08:F953`, `08:F956`, `08:F98D`, `08:F98F` |
| Low WRAM | $1F61 | 1 | Shared counter tested against three before opening, incremented before each attempt and decremented in zero-variant cleanup. Its lifetime beyond this pair is unresolved. | `08:F81D`, `08:F844`, `08:F9FD` |
| Low WRAM | $1F72 | 1 | Bit 7 forces an active retained child into the falling state before normal movement. | `08:F8EC`, `08:F8EF` |
| Low WRAM | $09CC | 1 | Global update counter. Bit 1 gates a flag clear and the low two bits gate the periodic request, independently of effect allocation. | `08:FA6B`, `08:FA70`, `08:FAA6`, `08:FAA9` |
| Low WRAM | $09D6 | 2 | State advanced by the successful falling-effect path. The next low byte determines the even displacement-table index. | `08:CB45`, `08:CB4A`, `08:CB50`, `08:CB54`, `08:CB57`, `08:FADF` |
| Effect slot at $1818 + $20 * n | +$02 | 1 | Type $10 effect mode, $16 for the linked launch helper and $10 for an independent falling request. | `03:A584`, `08:FAC8` |
| Effect slot at $1818 + $20 * n | +$03 | 1 | Stop signal initialized to zero and set to one by valid link cleanup. | `03:A587`, `03:A5B0` |
| Effect slot at $1818 + $20 * n | +$0C | 2 | Reverse link written from D at launch. The later validity check does not compare this word. | `03:A591`, `03:A592` |
| Data bank $06 | $D90F | 4 | Two signed 16-bit X displacements, -16 and +16 pixels, indexed by the doubled burst number. | `08:F7EF`, `08:F7F4`, `08:F87C`, `08:F883` |
| Data bank $06 | $D915 | 16 | Eight signed 16-bit Y displacements selected by mask $000E, in order 4, 8, -6, -8, 0, -2, 6, 1 pixels. | `08:FADF`, `08:FAE3`, `08:FAE7` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:FC3C` | `0D FE` | `00` | `00:FE0D` | `00:D225` | Type $57 entry at $FB8E + 2 * $57. |
| `00:FC3E` | `12 FE` | `00` | `00:FE12` | `00:D225` | Type $58 entry at $FB8E + 2 * $58. |
| `00:FE0E` | `93 F7 08` | encoded | `08:F793` | `00:FE0D` | Long call to generator. |
| `00:FE13` | `9B F8 08` | encoded | `08:F89B` | `00:FE12` | Long call to child. |
| `08:F798` | `9E F7` | `08` | `08:F79E` | `08:F795` | Generator setup at byte offset 0. |
| `08:F79A` | `C8 F7` | `08` | `08:F7C8` | `08:F795` | Active generator at byte offset 2. |
| `08:F79C` | `70 F8` | `08` | `08:F870` | `08:F795` | Placement release at byte offset 4. |
| `08:F804` | `08 F8` | `08` | `08:F808` | `08:F7D4` | Preparation at byte offset 0. |
| `08:F806` | `3A F8` | `08` | `08:F83A` | `08:F7D4` | Opening at byte offset 2. |
| `08:F8A0` | `A8 F8` | `08` | `08:F8A8` | `08:F89D` | Child setup at byte offset 0. |
| `08:F8A2` | `E6 F8` | `08` | `08:F8E6` | `08:F89D` | Active child at byte offset 2. |
| `08:F8A4` | `F1 F9` | `08` | `08:F9F1` | `08:F89D` | Count and placement cleanup at byte offset 4. |
| `08:F8A6` | `04 FA` | `08` | `08:FA04` | `08:F89D` | Falling at byte offset 6. |
| `08:F91D` | `21 F9` | `08` | `08:F921` | `08:F8F7` | Vertical selection at byte offset 0. |
| `08:F91F` | `A8 F9` | `08` | `08:F9A8` | `08:F8F7` | Horizontal dispatch at byte offset 2. |
| `08:F928` | `2C F9` | `08` | `08:F92C` | `08:F925` | Generated ascent at byte offset 0. |
| `08:F92A` | `71 F9` | `08` | `08:F971` | `08:F925` | Placed descent at byte offset 2. |
| `08:F9AD` | `B5 F9` | `08` | `08:F9B5` | `08:F9AA` | Launch setup at byte offset 0. |
| `08:F9AF` | `DC F9` | `08` | `08:F9DC` | `08:F9AA` | Hold at byte offset 2. |
| `08:F9B1` | `E5 F9` | `08` | `08:F9E5` | `08:F9AA` | Speed check at byte offset 4. |
| `08:F9B3` | `EE F9` | `08` | `08:F9EE` | `08:F9AA` | Direct motion at byte offset 6. |
| `08:FA10` | `16 FA` | `08` | `08:FA16` | `08:FA0A` | Falling setup at byte offset 0. |
| `08:FA12` | `43 FA` | `08` | `08:FA43` | `08:FA0A` | Accelerating fall at byte offset 2. |
| `08:FA14` | `4C FA` | `08` | `08:FA4C` | `08:FA0A` | Direct falling movement at byte offset 4. |
| `08:F848` | `E5 DA 00` | encoded | `00:DAE5` | `08:F847` | First-free enemy scan after the counter increment. |
| `08:F9D4` | `69 A5 03` | encoded | `03:A569` | `08:F9D3` | Launch effect attempt. |
| `03:A56D` | `97 DA 00` | encoded | `00:DA97` | `03:A56C` | Allocate from the separate effect pool. |
| `03:A596` | `D4 E2 08` | encoded | `08:E2D4` | `03:A595` | Copy the owner's coordinates into the linked slot. |
| `08:F9F2` | `9C A5 03` | encoded | `03:A59C` | `08:F9F1` | Retirement requests effect release. |
| `08:FA3B` | `9C A5 03` | encoded | `03:A59C` | `08:FA3A` | Fall setup uses the same release gate. |
| `08:FAB4` | `97 DA 00` | encoded | `00:DA97` | `08:FAB3` | Falling requests use the same effect pool, independent of the periodic gate. |
| `08:FADC` | `42 CB 08` | encoded | `08:CB42` | `08:FADB` | Random state advances after allocation succeeds. |
| `08:FB03` | `59 D8 00` | encoded | `00:D859` | `08:FB02` | The complete final operand extends three bytes past the 880-byte manifest span. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D1C1

Normal enemy loop. $40-byte records occupy $0D18 through $1098.

```asm
; Source    M   X   Instruction       Interpretation
00:D1C1   8   8   REP #$20
00:D1C3  16   8   LDA #$0D18        ; Load the first slot in M16.
00:D1C6  16   8   TCD               ; Set D to the current record.
00:D1C7  16   8   SEP #$30          ; Normalize to M8/X8 for actor logic.
00:D1C9   8   8   LDA $00
00:D1CB   8   8   BEQ $00:D1D0      ; A zero activation byte skips dispatch.
00:D1CD   8   8   JSR $D211         ; Call the common directory entry.
00:D1D0   8   8   LDA $1F27
00:D1D3   8   8   BNE $00:D1FE      ; A nonzero $1F27 switches to the restricted scan.
00:D1D5   8   8   REP #$21          ; Clear M and carry. An actor may return X16, which is immaterial to this stride.
00:D1D7  16   8   TDC
00:D1D8  16   8   ADC #$0040        ; Advance by $40.
00:D1DB  16   8   CMP #$10D8
00:D1DE  16   8   BCC $00:D1C6      ; Repeat below $10D8. A newly occupied later slot can be visited on this same unrestricted pass.
00:D1E0  16   8   SEP #$30          ; Normalize both widths.
00:D1E2   8   8   RTS
```

### 00:D211

Type 3 dispatch in the bank $00 LoROM view.

```asm
; Source    M   X   Instruction       Interpretation
00:D211   8   8   REP #$20
00:D213  16   8   LDA $05
00:D215  16   8   STA $22           ; Snapshot integer X.
00:D217  16   8   LDA $08
00:D219  16   8   STA $24           ; Snapshot integer Y.
00:D21B  16   8   SEP #$20          ; Narrow A before actor lookup.
00:D21D   8   8   LDA #$80
00:D21F   8   8   TRB $0E           ; Clear bit 7 of the status byte.
00:D221   8   8   LDA $0A
00:D223   8   8   ASL A             ; Double the ID for a two-byte near pointer.
00:D224   8   8   TAX
00:D225   8   8   JMP ($FB8E,X)     ; Resolve IDs $57 and $58 at $FC3C and $FC3E.
```

### 00:FE0D

Generator trampoline.

```asm
; Source    M   X   Instruction       Interpretation
00:FE0D   8   8   JSL $08F793       ; Long call with the generator record in D.
00:FE11   8   8   RTS               ; Return to the scanner.
```

### 00:FE12

Child trampoline.

```asm
; Source    M   X   Instruction       Interpretation
00:FE12   8   8   JSL $08F89B       ; The placed and generated variants share this call.
00:FE16   8   8   RTS               ; Return to the scanner.
```

### 08:F793

Generator main directory.

```asm
; Source    M   X   Instruction       Interpretation
08:F793   8   8   LDX $01           ; Read the main routine as a byte offset.
08:F795   8   8   JMP ($F798,X)     ; Select setup, active processing or release.
```

### 08:F79E

Initialize the stationary source without reading its placement parameter.

```asm
; Source    M   X   Instruction       Interpretation
08:F79E   8   8   JSL $00DA22       ; Run shared actor setup.
08:F7A2   8   8   LDA $11
08:F7A4   8   8   STA $33           ; Cache initial flags.
08:F7A6   8   8   LDA #$18
08:F7A8   8   8   STA $27           ; Set HP to 24.
08:F7AA   8   8   LDA #$02
08:F7AC   8   8   STA $26           ; Set contact damage to two.
08:F7AE   8   8   LDA #$02
08:F7B0   8   8   STA $28           ; Choose response index two.
08:F7B2   8   8   STZ $12           ; Clear presentation selection.
08:F7B4   8   8   STZ $2F           ; Clear the auxiliary byte.
08:F7B6   8   8   REP #$20
08:F7B8  16   8   LDA #$D900
08:F7BB  16   8   STA $20           ; Store the word $D900 for the generator collision descriptor.
08:F7BD  16   8   SEP #$20
08:F7BF   8   8   LDA #$02
08:F7C1   8   8   STA $01           ; Activate routine $02.
08:F7C3   8   8   STZ $02           ; Select preparation.
08:F7C5   8   8   STZ $03           ; Reset the entry latch.
08:F7C7   8   8   RTL
```

### 08:F7C8

Guard active processing and dispatch the generator phase before testing damage.

```asm
; Source    M   X   Instruction       Interpretation
08:F7C8   8   8   JSL $00D813
08:F7CC   8   8   BCS $08:F7FF      ; Out of range goes directly to deferred release.
08:F7CE   8   8   LDA $33
08:F7D0   8   8   TSB $11           ; Merge cached flags into current flags.
08:F7D2   8   8   LDX $02
08:F7D4   8   8   JSR ($F804,X)     ; Select preparation or opening.
08:F7D7   8   8   JSL $08D752       ; Run player-contact logic after the selected phase.
08:F7DB   8   8   JSL $08D79A       ; Run the weapon-contact service.
08:F7DF   8   8   BEQ $08:F7E7      ; Z set goes to presentation.
08:F7E1   8   8   BMI $08:F7EB      ; A negative result enters destruction.
08:F7E3   8   8   LDA #$0E
08:F7E5   8   8   TRB $11           ; Otherwise clear bits 1 through 3.
08:F7E7   8   8   JML $00D859       ; Transfer to the common presentation service.
```

### 08:F7EB

Generator destruction and deferred cleanup.

```asm
; Source    M   X   Instruction       Interpretation
08:F7EB   8   8   JSL $08E0F0       ; Request the common destruction effect.
08:F7EF   8   8   LDX #$00
08:F7F1   8   8   JSR $F874         ; Run the first side burst with X=0.
08:F7F4   8   8   LDX #$01
08:F7F6   8   8   JSR $F874         ; Run the second with X=1.
08:F7F9   8   8   LDA #$01
08:F7FB   8   8   JSL $08DFF5       ; Submit the generator-specific final request.
08:F7FF   8   8   LDA #$04          ; Culling joins after the destruction calls.
08:F801   8   8   STA $01           ; Select cleanup for the next dispatch.
08:F803   8   8   RTL
```

### 08:F808

One preparation setup visit.

```asm
; Source    M   X   Instruction       Interpretation
08:F808   8   8   LDA $03
08:F80A   8   8   BNE $08:F819      ; A nonzero latch resumes the countdown.
08:F80C   8   8   LDA #$00
08:F80E   8   8   JSL $08C690       ; Select the waiting script.
08:F812   8   8   LDA #$1E
08:F814   8   8   STA $34           ; Set the counter to 30.
08:F816   8   8   INC $03           ; Mark entry complete without consuming a tick.
08:F818   8   8   RTS
```

### 08:F819

Test population only when the wait expires.

```asm
; Source    M   X   Instruction       Interpretation
08:F819   8   8   DEC $34
08:F81B   8   8   BNE $08:F839      ; Any remaining time returns via $F839.
08:F81D   8   8   LDA $1F61         ; Read the shared byte before opening.
08:F820   8   8   CMP #$03
08:F822   8   8   BCC $08:F827      ; Only values below three permit opening.
08:F824   8   8   STZ $03           ; At capacity, restart preparation from setup on the next visit.
08:F826   8   8   RTS
```

### 08:F827

Begin opening without reserving a slot.

```asm
; Source    M   X   Instruction       Interpretation
08:F827   8   8   LDA #$30
08:F829   8   8   JSL $00851E       ; Submit the preparation request.
08:F82D   8   8   LDA #$01
08:F82F   8   8   JSL $08C690       ; Select the opening script.
08:F833   8   8   LDA #$02
08:F835   8   8   STA $02           ; Enter opening phase $02.
08:F837   8   8   STZ $03           ; Reset the preparation latch.
08:F839   8   8   RTS
```

### 08:F83A

Interpret the current script flags and account for a release before allocation.

```asm
; Source    M   X   Instruction       Interpretation
08:F83A   8   8   JSL $08C673       ; Advance the script.
08:F83E   8   8   LDA $0F
08:F840   8   8   BEQ $08:F86F      ; Zero performs no release.
08:F842   8   8   BMI $08:F86B      ; Bit 7 takes precedence and returns to preparation.
08:F844   8   8   INC $1F61         ; Increment the shared byte unconditionally for a positive marker. $F845 is the first operand byte.
08:F847   8   8   JSL $00DAE5       ; Request an enemy slot. Both returns leave M8/X16.
```

### 08:F84B

Release an ascending child into the first free enemy slot.

```asm
; Source    M   X   Instruction       Interpretation
08:F84B   8  16   BNE $08:F868      ; Failure jumps to SEP without undoing the increment or creating a child.
08:F84D   8  16   INC $0000,X       ; Activate the zero header with a byte increment.
08:F850   8  16   LDA #$58
08:F852   8  16   STA $000A,X       ; Store ID $58.
08:F855   8  16   STZ $000B,X       ; Store variant zero regardless of the generator parameter.
08:F858   8  16   REP #$20
08:F85A  16  16   LDA $05
08:F85C  16  16   STA $0005,X       ; Copy integer X only.
08:F85F  16  16   LDA $08
08:F861  16  16   SEC
08:F862  16  16   SBC #$0004        ; Subtract four pixels from integer Y.
08:F865  16  16   STA $0008,X       ; Write integer Y, leaving both destination fractions untouched.
08:F868  16  16   SEP #$30          ; Normalize M and X after success or failure.
08:F86A   8   8   RTS
```

### 08:F86B

End marker or no-op exit.

```asm
; Source    M   X   Instruction       Interpretation
08:F86B   8   8   STZ $02           ; Return to preparation on a negative marker.
08:F86D   8   8   STZ $03           ; Clear the entry latch.
08:F86F   8   8   RTS               ; A zero marker enters directly here.
```

### 08:F870

Generator release.

```asm
; Source    M   X   Instruction       Interpretation
08:F870   8   8   JML $00DB4B       ; Use the placement-aware cleanup service.
```

### 08:F874

Compute the two generator destruction positions.

```asm
; Source    M   X   Instruction       Interpretation
08:F874   8   8   LDA $D913,X       ; Index the side parameter with zero or one.
08:F877   8   8   JSL $00851E       ; Submit the associated CPU-side request.
08:F87B   8   8   TXA
08:F87C   8   8   ASL A             ; Double the side index for word access.
08:F87D   8   8   TAX
08:F87E   8   8   REP #$20
08:F880  16   8   LDA $05
08:F882  16   8   CLC
08:F883  16   8   ADC $D90F,X       ; With DBR=$06, the two X offsets are -16 and +16 pixels.
08:F886  16   8   STA $0000         ; Store the displaced X in scratch.
08:F889  16   8   LDA $08
08:F88B  16   8   STA $0002         ; Retain generator Y.
08:F88E  16   8   LDA #$0508
08:F891  16   8   STA $0004         ; Store the effect parameter word.
08:F894  16   8   SEP #$20
08:F896   8   8   JSL $08E0BE       ; Submit this side independently.
08:F89A   8   8   RTS
```

### 00:DAE5

Enemy allocation uses a 16-bit free-header test in a 15-slot arena.

```asm
; Source    M   X   Instruction       Interpretation
00:DAE5   8   8   REP #$30          ; Force M16/X16.
00:DAE7  16  16   LDX #$0D18        ; Start at $0D18 on every request.
00:DAEA  16  16   LDA $0000,X       ; Test activation and routine together as one word.
00:DAED  16  16   BEQ $00:DAFF      ; A zero word branches to the common success exit.
00:DAEF  16  16   TXA
00:DAF0  16  16   CLC
00:DAF1  16  16   ADC #$0040        ; Step by $40 bytes.
00:DAF4  16  16   TAX
00:DAF5  16  16   CPX #$10D8
00:DAF8  16  16   BCC $00:DAEA      ; Stop before $10D8.
00:DAFA  16  16   SEP #$20          ; Restore only M8.
00:DAFC   8  16   LDA #$01          ; Return one and Z clear when all slots are occupied.
00:DAFE   8  16   RTL
```

### 00:DAFF

Common free-slot exit for both pools.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set M and Z together. The address remains in 16-bit X.
00:DB01   8  16   RTL               ; The caller must mark the record active.
```

### 08:F89B

Child main directory.

```asm
; Source    M   X   Instruction       Interpretation
08:F89B   8   8   LDX $01           ; Read the main routine byte.
08:F89D   8   8   JMP ($F8A0,X)     ; Offsets zero through six in steps of two include separate cleanup and falling handlers.
```

### 08:F8A8

Initialize a released or independently placed child.

```asm
; Source    M   X   Instruction       Interpretation
08:F8A8   8   8   JSL $00DA22       ; Reset common enemy state.
08:F8AC   8   8   LDA $11
08:F8AE   8   8   STA $33           ; Cache initial flags before computing facing.
08:F8B0   8   8   LDA #$04
08:F8B2   8   8   STA $27           ; Set HP to four.
08:F8B4   8   8   LDA #$01
08:F8B6   8   8   STA $26           ; Set contact damage to one.
08:F8B8   8   8   LDA #$02
08:F8BA   8   8   STA $28           ; Select response index two.
08:F8BC   8   8   LDA #$01
08:F8BE   8   8   STA $2F           ; Set auxiliary byte to one.
08:F8C0   8   8   LDA #$06
08:F8C2   8   8   STA $12           ; Select presentation value six.
08:F8C4   8   8   REP #$20
08:F8C6  16   8   LDA #$D905
08:F8C9  16   8   STA $20           ; Use child descriptor $D905.
08:F8CB  16   8   STZ $3A           ; Clear both bytes of the optional effect link.
08:F8CD  16   8   LDA $08
08:F8CF  16   8   STA $3C           ; Save integer home Y only.
08:F8D1  16   8   SEP #$20
08:F8D3   8   8   LDA #$02
08:F8D5   8   8   JSL $08C690       ; Select script two.
08:F8D9   8   8   JSL $0481A8       ; Choose facing from the unsigned player-versus-child X comparison.
08:F8DD   8   8   LDA #$02
08:F8DF   8   8   STA $01           ; Enter active processing.
08:F8E1   8   8   STZ $02           ; Start with vertical motion.
08:F8E3   8   8   STZ $03           ; Clear the entry latch.
08:F8E5   8   8   RTL
```

### 04:81A8

Establish the horizontal facing bit at child setup.

```asm
; Source    M   X   Instruction       Interpretation
04:81A8   8   8   PHP
04:81A9   8   8   SEP #$20
04:81AB   8   8   LDA #$40
04:81AD   8   8   TRB $11           ; Clear bit 6 of +$11.
04:81AF   8   8   REP #$20
04:81B1  16   8   LDA $09DD
04:81B4  16   8   SEC
04:81B5  16   8   SBC $05           ; Compute unsigned player X minus child X. Carry is set on equality.
04:81B7  16   8   SEP #$20
04:81B9   8   8   LDA #$00
04:81BB   8   8   ROR A             ; Rotate carry into bit 7 of zero.
04:81BC   8   8   LSR A             ; Move that bit into position six.
04:81BD   8   8   TSB $11           ; Set the right-facing bit for player X greater than or equal to child X.
04:81BF   8   8   PLP               ; Restore caller flags.
```

### 04:81C0

Return after restoring the incoming M8/X8 status.

```asm
; Source    M   X   Instruction       Interpretation
04:81C0   8   8   RTL               ; Resume child initialization.
```

### 08:F8E6

Child culling, forced fall and damage ordering.

```asm
; Source    M   X   Instruction       Interpretation
08:F8E6   8   8   JSL $00D813
08:F8EA   8   8   BCS $08:F918      ; Outside the retention window, skip motion and fall setup.
08:F8EC   8   8   LDA $1F72
08:F8EF   8   8   BMI $08:F90E      ; Bit 7 of $1F72 requests falling without a hit test or a movement call.
08:F8F1   8   8   LDA $33
08:F8F3   8   8   TSB $11           ; Merge cached flags.
08:F8F5   8   8   LDX $02
08:F8F7   8   8   JSR ($F91D,X)     ; Dispatch the vertical or horizontal phase.
08:F8FA   8   8   JSL $08D752       ; Check player contact.
08:F8FE   8   8   JSL $08D79A       ; Process weapon contact.
08:F902   8   8   BEQ $08:F90A      ; Z set selects presentation.
08:F904   8   8   BMI $08:F90E      ; Negative result selects the same fall route as $1F72 bit 7.
08:F906   8   8   LDA #$0E
08:F908   8   8   TRB $11           ; Clear flag bits 1 through 3 for the remaining result.
08:F90A   8   8   JML $00D859       ; Present this update, including the transition to falling.
```

### 08:F90E

Queue falling without executing its setup in this update.

```asm
; Source    M   X   Instruction       Interpretation
08:F90E   8   8   LDA #$06
08:F910   8   8   STA $01           ; Select main routine $06.
08:F912   8   8   STZ $02           ; Reset phase.
08:F914   8   8   STZ $03           ; Reset subphase.
08:F916   8   8   BRA $08:F90A      ; Join ordinary presentation.
```

### 08:F918

Culling bypasses the falling routine.

```asm
; Source    M   X   Instruction       Interpretation
08:F918   8   8   LDA #$04
08:F91A   8   8   STA $01           ; Select cleanup directly. The count is changed only in cleanup.
08:F91C   8   8   RTL
```

### 08:F921

Variant lookup.

```asm
; Source    M   X   Instruction       Interpretation
08:F921   8   8   LDA $0B           ; Read the entire parameter byte.
08:F923   8   8   ASL A             ; Double it in eight bits. There is no bit-zero mask here.
08:F924   8   8   TAX
08:F925   8   8   JMP ($F928,X)     ; The two verified words select ascent for zero and descent for one.
```

### 08:F92C

Ascent setup only.

```asm
; Source    M   X   Instruction       Interpretation
08:F92C   8   8   LDA $03
08:F92E   8   8   BNE $08:F946      ; An initialized child starts moving at $F946.
08:F930   8   8   REP #$20
08:F932  16   8   STZ $1A           ; Clear X speed.
08:F934  16   8   LDA #$01C0
08:F937  16   8   STA $1C           ; Set native Y speed to +$01C0, or 1.75 pixels upward per visit.
08:F939  16   8   SEP #$20
08:F93B   8   8   STZ $1F           ; Clear horizontal acceleration.
08:F93D   8   8   STZ $1E           ; Clear vertical acceleration.
08:F93F   8   8   LDA #$0A
08:F941   8   8   STA $34           ; Seed ten moves before the first comparison.
08:F943   8   8   INC $03           ; Mark setup complete.
08:F945   8   8   RTS
```

### 08:F946

Unconditional early ascent.

```asm
; Source    M   X   Instruction       Interpretation
08:F946   8   8   JSL $00D9AF       ; Move before inspecting the timer.
08:F94A   8   8   LDA $34
08:F94C   8   8   BEQ $08:F951      ; A previously zero timer permits checks.
08:F94E   8   8   DEC $34           ; Decrement and return even when the new value is zero.
08:F950   8   8   RTS
```

### 08:F951

Unsigned integer comparisons begin on movement eleven.

```asm
; Source    M   X   Instruction       Interpretation
08:F951   8   8   REP #$20
08:F953  16   8   LDA $3C
08:F955  16   8   SEC
08:F956  16   8   SBC #$00C0        ; Compute home Y minus 192 modulo 65536.
08:F959  16   8   CMP $08
08:F95B  16   8   BCS $08:F966      ; A limit greater than or equal to the child Y ends ascent.
08:F95D  16   8   LDA $08
08:F95F  16   8   CMP $09E0
08:F962  16   8   BEQ $08:F966      ; Equal integer player and child Y also ends ascent.
08:F964  16   8   BCS $08:F96E      ; Continue only when child integer Y remains above the player numerically.
08:F966  16   8   SEP #$20
08:F968   8   8   LDA #$02
08:F96A   8   8   STA $02           ; Select horizontal motion.
08:F96C   8   8   STZ $03           ; Clear its substate.
08:F96E   8   8   SEP #$20          ; Normalize A on either path.
08:F970   8   8   RTS
```

### 08:F971

Descent setup.

```asm
; Source    M   X   Instruction       Interpretation
08:F971   8   8   LDA $03
08:F973   8   8   BNE $08:F987      ; After setup use the descending step.
08:F975   8   8   REP #$20
08:F977  16   8   STZ $1A           ; Clear X speed.
08:F979  16   8   LDA #$FE00
08:F97C  16   8   STA $1C           ; Set native Y speed to -$0200, or two pixels downward per visit.
08:F97E  16   8   SEP #$20
08:F980   8   8   STZ $1F           ; Clear both acceleration bytes separately.
08:F982   8   8   STZ $1E
08:F984   8   8   INC $03           ; There is no initial ten-move gate on this path.
08:F986   8   8   RTS
```

### 08:F987

Descending motion includes a strict travel limit.

```asm
; Source    M   X   Instruction       Interpretation
08:F987   8   8   JSL $00D9AF       ; Integrate before testing.
08:F98B   8   8   REP #$21
08:F98D  16   8   LDA $3C
08:F98F  16   8   ADC #$00C0        ; Add 192 to home Y with 16-bit wrap.
08:F992  16   8   CMP $08
08:F994  16   8   BCC $08:F99D      ; Stop only when child Y exceeds this limit.
08:F996  16   8   LDA $08
08:F998  16   8   CMP $09E0
08:F99B  16   8   BCC $08:F9A5      ; If still within range, continue while child integer Y is less than player Y.
08:F99D  16   8   SEP #$20
08:F99F   8   8   LDA #$02
08:F9A1   8   8   STA $02           ; Select horizontal motion when either condition finishes descent.
08:F9A3   8   8   STZ $03           ; Reset its substate.
08:F9A5   8   8   SEP #$20
08:F9A7   8   8   RTS
```

### 08:F9A8

Four horizontal substates.

```asm
; Source    M   X   Instruction       Interpretation
08:F9A8   8   8   LDX $03
08:F9AA   8   8   JMP ($F9AD,X)     ; Setup, hold, accelerating and constant speed are separate entries.
```

### 08:F9B5

Set launch speed before a stationary hold.

```asm
; Source    M   X   Instruction       Interpretation
08:F9B5   8   8   REP #$20
08:F9B7  16   8   LDA #$01C0
08:F9BA  16   8   BIT $10           ; M16 BIT reads V from bit 6 of +$11.
08:F9BC  16   8   BVS $08:F9C1      ; Keep positive $01C0 when facing right.
08:F9BE  16   8   LDA #$FE40
08:F9C1  16   8   STA $1A           ; Store signed horizontal speed.
08:F9C3  16   8   STZ $1C           ; Stop vertical motion.
08:F9C5  16   8   SEP #$20
08:F9C7   8   8   LDA #$40
08:F9C9   8   8   STA $1F           ; Load horizontal acceleration $40.
08:F9CB   8   8   STZ $1E           ; Clear vertical acceleration.
08:F9CD   8   8   LDA #$10
08:F9CF   8   8   STA $34           ; Hold for sixteen subsequent visits.
08:F9D1   8   8   LDA #$25
08:F9D3   8   8   JSL $03A569       ; Try to attach an effect with parameter $25.
08:F9D7   8   8   LDA #$02
08:F9D9   8   8   STA $03           ; Select the hold whether or not the effect was allocated.
08:F9DB   8   8   RTS
```

### 08:F9DC

Stationary countdown.

```asm
; Source    M   X   Instruction       Interpretation
08:F9DC   8   8   DEC $34
08:F9DE   8   8   BNE $08:F9E4      ; Nonzero returns immediately.
08:F9E0   8   8   LDA #$04
08:F9E2   8   8   STA $03           ; Select acceleration on expiry without moving yet.
08:F9E4   8   8   RTS
```

### 08:F9E5

Check the existing speed before moving.

```asm
; Source    M   X   Instruction       Interpretation
08:F9E5   8   8   JSR $FA85         ; Test for the limit.
08:F9E8   8   8   BCC $08:F9EE      ; Carry clear leaves this acceleration substate selected.
08:F9EA   8   8   LDA #$06
08:F9EC   8   8   STA $03           ; At the limit switch to constant speed.
08:F9EE   8   8   JMP $FA77         ; Both paths move. Substate $06 jumps directly here.
```

### 08:F9F1

Detach a valid effect and choose cleanup by raw parameter.

```asm
; Source    M   X   Instruction       Interpretation
08:F9F1   8   8   JSL $03A59C       ; Signal the linked actor if still valid.
08:F9F5   8   8   LDA $0B
08:F9F7   8   8   BEQ $08:F9FD      ; Only zero uses the counted path.
08:F9F9   8   8   JML $00DB4B       ; Nonzero uses the placement-aware service without decrementing.
```

### 08:F9FD

Generated-child cleanup.

```asm
; Source    M   X   Instruction       Interpretation
08:F9FD   8   8   DEC $1F61         ; Subtract one from the shared count with no local zero guard.
08:FA00   8   8   JML $00DB5C       ; Clear the record header directly, skipping placement-flag release.
```

### 08:FA04

Falling routine dispatch and unconditional common tail.

```asm
; Source    M   X   Instruction       Interpretation
08:FA04   8   8   LDA $33
08:FA06   8   8   TSB $11           ; Restore cached flags before each fall visit.
08:FA08   8   8   LDX $02
08:FA0A   8   8   JSR ($FA10,X)     ; Call setup, accelerating fall or terminal-speed fall.
08:FA0D   8   8   JMP $FAA6         ; All three return here, including the visit that selects cleanup.
```

### 08:FA16

Fall setup changes acceleration and releases the launch effect without moving.

```asm
; Source    M   X   Instruction       Interpretation
08:FA16   8   8   REP #$20
08:FA18  16   8   LDA $1A
08:FA1A  16   8   BNE $08:FA30      ; Preserve both existing velocities and horizontal acceleration when X speed is already nonzero.
08:FA1C  16   8   LDA #$01C0
08:FA1F  16   8   BIT $10
08:FA21  16   8   BVS $08:FA26      ; For zero X speed use facing to choose the sign.
08:FA23  16   8   LDA #$FE40
08:FA26  16   8   STA $1A           ; Seed a horizontal magnitude of $01C0.
08:FA28  16   8   STZ $1C           ; Clear the old vertical speed on this branch only.
08:FA2A  16   8   SEP #$20
08:FA2C   8   8   LDA #$40
08:FA2E   8   8   STA $1F           ; Enable acceleration by $40.
08:FA30   8   8   SEP #$20          ; Rejoin in M8 after either setup path.
08:FA32   8   8   LDA #$08
08:FA34   8   8   STA $1E           ; Set downward acceleration to eight subpixels per visit.
08:FA36   8   8   LDA #$14
08:FA38   8   8   STA $34           ; Seed twenty moving visits.
08:FA3A   8   8   JSL $03A59C       ; Signal any linked launch effect.
08:FA3E   8   8   LDA #$02
08:FA40   8   8   STA $02           ; Select the accelerating fall.
08:FA42   8   8   RTS
```

### 08:FA43

Falling speed gate.

```asm
; Source    M   X   Instruction       Interpretation
08:FA43   8   8   JSR $FA85         ; Check horizontal speed before accelerating.
08:FA46   8   8   BCC $08:FA4C      ; If not capped yet, move without changing phase.
08:FA48   8   8   LDA #$04
08:FA4A   8   8   STA $02           ; Select the direct movement entry for later visits.
```

### 08:FA4C

Move before decrement and check terrain only while time remains.

```asm
; Source    M   X   Instruction       Interpretation
08:FA4C   8   8   JSR $FA77         ; Move using both acceleration bytes.
08:FA4F   8   8   DEC $34           ; Consume one of the twenty visits.
08:FA51   8   8   BEQ $08:FA5D      ; Timeout skips the terrain probe.
08:FA53   8   8   JSL $08CD5E       ; Probe after motion.
08:FA57   8   8   LDA $2B
08:FA59   8   8   BIT #$07          ; Test only bits 0 through 2.
08:FA5B   8   8   BEQ $08:FA6B      ; Zero avoids the terminal requests.
08:FA5D   8   8   JSL $08E0F0       ; Invoke the common destruction effect.
08:FA61   8   8   LDA #$02
08:FA63   8   8   JSL $08DFF5       ; Submit the final request.
08:FA67   8   8   LDA #$04
08:FA69   8   8   STA $01           ; Select cleanup for next dispatch, leaving the count unchanged now.
08:FA6B   8   8   LDA $09CC
08:FA6E   8   8   LSR A
08:FA6F   8   8   LSR A
08:FA70   8   8   BCC $08:FA76      ; Two shifts put global counter bit 1 in carry.
08:FA72   8   8   LDA #$0E
08:FA74   8   8   TRB $11           ; Clear flag bits 1 through 3 when that bit is set.
08:FA76   8   8   RTS
```

### 08:FA77

Move left when facing bit 6 is clear.

```asm
; Source    M   X   Instruction       Interpretation
08:FA77   8   8   BIT $11
08:FA79   8   8   BVS $08:FA80      ; V comes from bit 6 of +$11 in M8.
08:FA7B   8   8   JSL $00D919       ; Subtract both acceleration magnitudes, then integrate.
08:FA7F   8   8   RTS
```

### 08:FA80

Right-facing movement.

```asm
; Source    M   X   Instruction       Interpretation
08:FA80   8   8   JSL $00D93A       ; Subtract vertical acceleration and add horizontal acceleration before integrating.
08:FA84   8   8   RTS
```

### 08:FA85

Pre-step cap check for leftward motion.

```asm
; Source    M   X   Instruction       Interpretation
08:FA85   8   8   REP #$20
08:FA87  16   8   BIT $10
08:FA89  16   8   BVS $08:FA96      ; With M16, V again reads +$11 bit 6.
08:FA8B  16   8   LDA $1A
08:FA8D  16   8   CMP #$FB80        ; Compare the stored word against negative $0480.
08:FA90  16   8   BEQ $08:FA9D      ; Equality disables horizontal acceleration.
08:FA92  16   8   BCC $08:FA9D      ; Unsigned values below $FB80 on this path do so as well.
08:FA94  16   8   BRA $08:FAA2      ; Otherwise keep accelerating.
```

### 08:FA96

Rightward limit and common capped return.

```asm
; Source    M   X   Instruction       Interpretation
08:FA96  16   8   LDA $1A
08:FA98  16   8   CMP #$0480
08:FA9B  16   8   BCC $08:FAA2      ; Values below positive $0480 continue accelerating.
08:FA9D  16   8   SEP #$21          ; Return carry set and force M8.
08:FA9F   8   8   STZ $1F           ; Zero the acceleration byte. No write clamps an already excessive velocity.
08:FAA1   8   8   RTS
```

### 08:FAA2

Uncapped return.

```asm
; Source    M   X   Instruction       Interpretation
08:FAA2  16   8   SEP #$20
08:FAA4   8   8   CLC               ; Carry clear leaves the speed-check phase active.
08:FAA5   8   8   RTS
```

### 08:FAA6

The periodic request does not gate effect allocation.

```asm
; Source    M   X   Instruction       Interpretation
08:FAA6   8   8   LDA $09CC
08:FAA9   8   8   AND #$03          ; Use the low two bits of the global update counter.
08:FAAB   8   8   BNE $08:FAB3      ; Nonzero skips only the CPU-side request.
08:FAAD   8   8   LDA #$23
08:FAAF   8   8   JSL $00851E       ; Submit the periodic request on multiples of four.
08:FAB3   8   8   JSL $00DA97       ; Always attempt a separate effect slot. Returns M8/X16.
```

### 08:FAB7

A successful falling-effect allocation consumes one random value.

```asm
; Source    M   X   Instruction       Interpretation
08:FAB7   8  16   BNE $08:FB00      ; A full pool branches to the final SEP before any random draw.
08:FAB9   8  16   INC $0000,X       ; Activate the slot.
08:FABC   8  16   LDA #$10
08:FABE   8  16   STA $000A,X       ; Set effect ID $10.
08:FAC1   8  16   LDA #$14
08:FAC3   8  16   STA $000B,X       ; Set effect parameter $14.
08:FAC6   8  16   LDA #$10
08:FAC8   8  16   STA $0002,X       ; Set effect mode $10, distinct from the launch mode.
08:FACB   8  16   LDA $11
08:FACD   8  16   AND #$F0
08:FACF   8  16   ORA #$04
08:FAD1   8  16   STA $0011,X       ; Use the high nibble of the source flags and low value four.
08:FAD4   8  16   REP #$20
08:FAD6  16  16   LDA $05
08:FAD8  16  16   STA $0005,X       ; Copy integer X.
08:FADB  16  16   JSL $08CB42       ; Advance the generator once after allocation succeeds.
08:FADF  16  16   AND #$000E        ; Mask to the eight even offsets zero through fourteen.
08:FAE2  16  16   TAY
08:FAE3  16  16   LDA $D915,Y       ; Select one word at DBR:$D915 plus the offset.
08:FAE6  16  16   CLC
08:FAE7  16  16   ADC $08
08:FAE9  16  16   STA $0008,X       ; Apply this displacement to child integer Y.
08:FAEC  16  16   LDA #$0100
08:FAEF  16  16   BIT $10
08:FAF1  16  16   BVC $08:FAF7      ; Leave +$0100 for a left-facing child, negate it for a right-facing child.
08:FAF3  16  16   EOR #$FFFF
08:FAF6  16  16   INC A
08:FAF7  16  16   STA $001A,X       ; Store effect X speed opposite the child direction.
08:FAFA  16  16   LDA #$0080
08:FAFD  16  16   STA $001C,X       ; Store native Y speed +$0080.
08:FB00  16  16   SEP #$30          ; Restore M8/X8 on both outcomes.
08:FB02   8   8   JML $00D859       ; The manifest range ends on this opcode. The next three ROM bytes complete the long transfer to $00:D859.
```

### 03:A569

Launch effect request.

```asm
; Source    M   X   Instruction       Interpretation
03:A569   8   8   STA $0000         ; Save parameter $25 in absolute scratch.
03:A56C   8   8   JSL $00DA97       ; Search a separate pool and return with 16-bit indexes.
```

### 03:A570

Create reciprocal links for the launch effect only.

```asm
; Source    M   X   Instruction       Interpretation
03:A570   8  16   BNE $03:A599      ; A failed allocation skips every link and effect write.
03:A572   8  16   STX $3A           ; Save the 16-bit effect address in the child.
03:A574   8  16   INC $0000,X       ; Mark the effect active.
03:A577   8  16   LDA #$10
03:A579   8  16   STA $000A,X       ; Use effect ID $10.
03:A57C   8  16   LDA $0000
03:A57F   8  16   STA $000B,X       ; Copy the saved parameter.
03:A582   8  16   LDA #$16
03:A584   8  16   STA $0002,X       ; Set mode $16.
03:A587   8  16   STZ $0003,X       ; Initialize the stop byte to zero.
03:A58A   8  16   LDA $11
03:A58C   8  16   STA $0011,X       ; Copy child flags.
03:A58F   8  16   REP #$20
03:A591  16  16   TDC               ; Transfer the child direct-page base into 16-bit A.
03:A592  16  16   STA $000C,X       ; Store it as the effect's reverse link.
03:A595  16  16   JSL $08E2D4       ; Copy both integer coordinates.
03:A599  16  16   SEP #$30          ; Restore M8/X8 on either path.
03:A59B   8   8   RTL
```

### 08:E2D4

Copy integer position into a linked record.

```asm
; Source    M   X   Instruction       Interpretation
08:E2D4  16  16   LDA $05
08:E2D6  16  16   STA $0005,X       ; Write child X to effect +$05.
08:E2D9  16  16   LDA $08
08:E2DB  16  16   STA $0008,X       ; Write child Y to effect +$08.
08:E2DE  16  16   RTL
```

### 03:A59C

Release request validates the forward link, activation and effect ID.

```asm
; Source    M   X   Instruction       Interpretation
03:A59C   8   8   REP #$10
03:A59E   8  16   LDX $3A           ; Load the effect address from the child.
03:A5A0   8  16   BEQ $03:A5B7      ; No link returns immediately.
03:A5A2   8  16   LDA $0000,X
03:A5A5   8  16   BEQ $03:A5B7      ; An inactive target also skips the stores.
03:A5A7   8  16   LDA $000A,X
03:A5AA   8  16   CMP #$10
03:A5AC   8  16   BNE $03:A5B7      ; Require ID $10. This code does not compare the reverse link or mode.
03:A5AE   8  16   LDA #$01
03:A5B0   8  16   STA $0003,X       ; Set linked +$03 to one.
03:A5B3   8  16   STZ $3A           ; Clear the child link low byte only on this valid path.
03:A5B5   8  16   STZ $3B           ; Clear its high byte.
03:A5B7   8  16   SEP #$10          ; Return with 8-bit indexes.
03:A5B9   8   8   RTL
```

### 00:DA97

First-free scan for the separate effect pool.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8   8   REP #$30
00:DA99  16  16   LDX #$1818        ; First effect slot is $1818.
00:DA9C  16  16   LDA $0000,X
00:DA9F  16  16   BEQ $00:DAFF      ; A zero header word reaches the same success exit as the enemy allocator.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020        ; Step by $20 bytes.
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18
00:DAAA  16  16   BCC $00:DA9C      ; Forty possible slots end just before $1D18.
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01          ; Return one and Z clear on exhaustion.
00:DAB0   8  16   RTL
```

### 00:D813

Shared generator and child retention test, using unsigned word comparisons.

```asm
; Source    M   X   Instruction       Interpretation
00:D813   8   8   REP #$20
00:D815  16   8   SEC
00:D816  16   8   LDA $05
00:D818  16   8   SBC $1E5D         ; Subtract camera X from integer actor X.
00:D81B  16   8   CLC
00:D81C  16   8   ADC #$0040
00:D81F  16   8   CMP #$0180
00:D822  16   8   BCS $00:D831      ; After adding 64, a result at least 384 rejects the actor immediately.
00:D824  16   8   SEC
00:D825  16   8   LDA $08
00:D827  16   8   SBC $1E60         ; Subtract camera Y from integer actor Y.
00:D82A  16   8   CLC
00:D82B  16   8   ADC #$0040
00:D82E  16   8   CMP #$0160        ; After adding 64, compare against 352. Ordinary retained offsets are X -64..319 and Y -64..287.
00:D831  16   8   SEP #$20          ; Restore M8 without changing carry.
00:D833   8   8   RTL
```

### 00:DB4B

Placement-aware removal.

```asm
; Source    M   X   Instruction       Interpretation
00:DB4B   8   8   SEP #$20
00:DB4D   8   8   REP #$10
00:DB4F   8  16   LDX $0C           ; Load the record's placement pointer in X16.
00:DB51   8  16   BEQ $00:DB5C      ; Skip the optional store when it is zero.
00:DB53   8  16   PHB               ; Save the data bank.
00:DB54   8  16   LDA #$7E
00:DB56   8  16   PHA
00:DB57   8  16   PLB               ; Select WRAM bank $7E.
00:DB58   8  16   STZ $0000,X       ; Clear one byte at the supplied address.
00:DB5B   8  16   PLB               ; Restore DBR before entering common cleanup.
```

### 00:DB5C

Common cleanup shown for the directly generated child. Placement cleanup can also arrive with X16.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20          ; Force M16. Index width is unused through RTL.
00:DB5E  16   8   STZ $00           ; Clear the activation and routine bytes as one word.
00:DB60  16   8   STZ $02           ; Clear phase and subphase.
00:DB62  16   8   STZ $0E           ; Clear the status pair. Neither coordinate nor fraction is reset here.
00:DB64  16   8   SEP #$20          ; Restore M8.
00:DB66   8   8   RTL
```

### 00:DA22

Shared defaults leave old slot fractions untouched.

```asm
; Source    M   X   Instruction       Interpretation
00:DA22   8   8   LDA #$02
00:DA24   8   8   STA $01           ; Set active routine $02.
00:DA26   8   8   LDA #$03
00:DA28   8   8   STA $28           ; Set the default response index, overridden by this pair.
00:DA2A   8   8   LDA $0A
00:DA2C   8   8   DEC A             ; Convert the ID to a zero-based index.
00:DA2D   8   8   ASL A             ; Double it for the pair table.
00:DA2E   8   8   TAX
00:DA2F   8   8   LDA $A34D,X       ; Under DBR=$06 both entries begin with group $8A.
00:DA32   8   8   STA $16           ; Store the group.
00:DA34   8   8   LDA $A34E,X       ; Both second bytes select $91.
00:DA37   8   8   TAX
00:DA38   8   8   LDA $7F8200,X
00:DA3C   8   8   STA $18           ; Store the first indexed WRAM attribute.
00:DA3E   8   8   LDA $7F8300,X
00:DA42   8   8   STA $11           ; Store initial flags from the second WRAM array.
00:DA44   8   8   STZ $30           ; Clear the hit timer.
00:DA46   8   8   REP #$20
00:DA48  16   8   STZ $1A           ; Clear horizontal speed.
00:DA4A  16   8   STZ $1C           ; Clear vertical speed.
00:DA4C  16   8   STZ $1E           ; Clear both acceleration bytes.
00:DA4E  16   8   SEP #$20          ; Restore M8.
00:DA50   8   8   RTL
```

### 00:D919

Leftward acceleration helper.

```asm
; Source    M   X   Instruction       Interpretation
00:D919   8   8   PHP
00:D91A   8   8   REP #$20
00:D91C  16   8   SEC
00:D91D  16   8   LDA $1E
00:D91F  16   8   AND #$00FF        ; Use only the vertical acceleration byte.
00:D922  16   8   SBC $1C
00:D924  16   8   EOR #$FFFF
00:D927  16   8   INC A
00:D928  16   8   STA $1C           ; Complement plus increment implements Y speed minus acceleration.
00:D92A  16   8   SEC
00:D92B  16   8   LDA $1F
00:D92D  16   8   AND #$00FF        ; Use only the horizontal acceleration byte.
00:D930  16   8   SBC $1A
00:D932  16   8   EOR #$FFFF
00:D935  16   8   INC A
00:D936  16   8   STA $1A           ; Store X speed minus acceleration.
00:D938  16   8   BRA $00:D9B0      ; Continue at the integrator after its initial PHP. The helper already saved status.
```

### 00:D93A

Rightward acceleration helper.

```asm
; Source    M   X   Instruction       Interpretation
00:D93A   8   8   PHP
00:D93B   8   8   REP #$20
00:D93D  16   8   SEC
00:D93E  16   8   LDA $1E
00:D940  16   8   AND #$00FF
00:D943  16   8   SBC $1C
00:D945  16   8   EOR #$FFFF
00:D948  16   8   INC A
00:D949  16   8   STA $1C           ; Reduce vertical speed by the unsigned vertical acceleration.
00:D94B  16   8   CLC
00:D94C  16   8   LDA $1F
00:D94E  16   8   AND #$00FF
00:D951  16   8   ADC $1A           ; Add the unsigned horizontal acceleration to the signed speed word.
00:D953  16   8   STA $1A           ; Store X speed.
00:D955  16   8   BRA $00:D9B0      ; Continue into the shared integrator.
```

### 00:D9AF

Both vertical routes enter at PHP. Accelerated motion joins at $D9B0 in M16.

```asm
; Source    M   X   Instruction       Interpretation
00:D9AF   8   8   PHP
00:D9B0   8   8   REP #$21          ; Force M16 and clear carry before adding speed.
00:D9B2  16   8   LDA $04
00:D9B4  16   8   ADC $1A
00:D9B6  16   8   STA $04           ; Write fraction and low integer X as one word.
00:D9B8  16   8   SEP #$20
00:D9BA   8   8   LDA #$00
00:D9BC   8   8   BIT $1B
00:D9BE   8   8   BPL $00:D9C1      ; Nonnegative X speed needs no high sign byte.
00:D9C0   8   8   DEC A
00:D9C1   8   8   ADC $06
00:D9C3   8   8   STA $06           ; Update high X with sign extension and carry.
00:D9C5   8   8   REP #$20
00:D9C7  16   8   SEC
00:D9C8  16   8   LDA $07
00:D9CA  16   8   SBC $1C           ; Subtract Y speed. A positive value moves upward.
00:D9CC  16   8   STA $07           ; Store the fraction and low integer Y byte.
00:D9CE  16   8   SEP #$20
00:D9D0   8   8   STZ $0000         ; Initialize a high sign byte.
00:D9D3   8   8   BIT $1D
00:D9D5   8   8   BPL $00:D9DA      ; Skip the decrement for nonnegative Y speed.
00:D9D7   8   8   DEC $0000         ; Use $FF for a negative speed.
00:D9DA   8   8   LDA $09
00:D9DC   8   8   SBC $0000
00:D9DF   8   8   STA $09           ; Update high Y with sign extension and borrow.
00:D9E1   8   8   PLP               ; Restore the caller's status.
```

### 00:D9E2

Return from motion.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E2   8   8   RTL               ; These callers resume with M8/X8.
```

### 08:CB42

Random-state advance used by a successful falling-effect request.

```asm
; Source    M   X   Instruction       Interpretation
08:CB42  16  16   PHP               ; Preserve M16/X16 from the effect path.
08:CB43  16  16   REP #$20
08:CB45  16  16   LDA $09D6
08:CB48  16  16   ASL A
08:CB49  16  16   CLC
08:CB4A  16  16   ADC $09D6         ; Compute three times the old state modulo 65536.
08:CB4D  16  16   XBA               ; Exchange the result bytes.
08:CB4E  16  16   SEP #$20
08:CB50   8  16   STA $09D7         ; Store the high byte of that product into the state high byte.
08:CB53   8  16   CLC
08:CB54   8  16   ADC $09D6         ; Add the old low byte without carry-in.
08:CB57   8  16   STA $09D6         ; Store the result as the new low byte and leave it in A.
08:CB5A   8  16   PLP               ; Restore the saved widths.
```

### 08:CB5B

Return from the random helper.

```asm
; Source    M   X   Instruction       Interpretation
08:CB5B  16  16   RTL               ; The caller masks the word with $000E.
```

## Sources

- `docs/enemies/native/review/X2-TubamailS.md`
- `docs/enemies/native/review/X2-SemanticPlacement.md`
- `docs/enemies/native/direct-control-source.json`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `XSharp.Enemies.X2/Enemies/Functional/TubamailS.cs`
- `XSharp.Enemies.X2/Enemies/Functional/IX2LegacyPlacement.cs`
- `XSharp.Enemies.X2/X2ActorDispatcher.cs`
- `XSharp.Enemies.X2/Module.cs`
- `XSharp.Tests/X2TubamailSReviewTests.cs`
- `XSharp.Tests/X2TubamailSlotTests.cs`
- `XSharp.Enemies.X2/Enemies/Functional/TubamailSlot.cs`
- `XSharp.Enemies.X2/X2ActorDispatcher.Tubamail.cs`
- `XSharp.Tests/X2SemanticPlacementReviewTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/08.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/11.xlevel`

## Open questions

- The checked 880-byte source range matches SHA-256 B824E81F34E8CAA6EDC3264DF145448F2E53087F78F671D5B1014D17A44ABBC9. Its final byte at $08:FB02 is the JML opcode, so the review also verified the three operand bytes through $08:FB05. This is a source-span boundary observation, not evidence that the managed controller executes truncated code.
- The packaged native event lists contain six $57/00 generators and seven $58/01 children in 08.xlevel, plus two $57/00 generators in 11.xlevel. No standalone $58/00 was found in the checked X2 packages. Placement alone does not establish activation or simultaneous occupancy. No other parameter values are validated by the native two-entry variant table. The legacy save adapter uses bit 0, whereas native dispatch doubles the byte directly.
- The release counter starts at $08:F844. Two generators admitted at count two could each release because opening has no second cap test. A full pool also leaves the pre-increment in place. Other writers or resets of $1F61 and the reachability of these cases in actual stages remain unverified.
- The Gator Capsule capture places the $57 owner in $0D18 at 206. Setup finishes at 207 and preparation begins at 208. The opening admits $58 in $0D58 at 262 and that later slot initializes on the same pass. Vertical motion begins at 264 and aligns at Y=639.5 on 277. The child enters cleanup at 515 before any movement, keeping the shared count at one until 516. A failed reservation, recycled lower slot and nonzero slot fractions are covered by synthetic tests. Simultaneous openings and falling destruction still need a native capture.
- C# clamps acceleration numerically. The native branch instead disables acceleration when the existing word reaches the limit. The normal $01C0 plus eleven increments of $40 reaches $0480 exactly. The native falling setup has no integration, can attempt a separate effect on each of 21 uninterrupted visits, and tests low contact bits only before timeout. Terrain and full-scene equivalence remain unverified.

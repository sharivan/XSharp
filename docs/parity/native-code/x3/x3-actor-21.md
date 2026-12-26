# X3 — Mine impact signal triggers delayed foreground patches

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Stage $00 type 3 ID $21 has seven subtype-zero placements, indices 61 through 67 at X 5760 and Y 720 through 1392 in steps of 112. A nonzero $7F:CD90 latches each already waiting slot independently. Nearby Ganseki Mines can set this byte on wall contact. After 33 countdown updates the slot requests four effects, applies foreground patch two and retires without rearming its source. Projecting all seven patches onto the initial stage gives 168 distinct writes and 112 changed map IDs. All 168 initial map IDs matched the package and every original and replacement material byte was zero. The initial stage layout, scene, block and collision pointers resolve to $35:F800, $38:8000, $16:8000 and $14:D000. Only scene IDs 9, 16, 23 and 29 decimal are touched. None repeat elsewhere in the initial layout.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| $21 slot | +$01 | 1 | Routine byte. Zero initializes, two waits, four counts down and retires. | `04:DF93`, `04:DFAF`, `04:DFF2` |
| $21 slot | +$05 | 2 | Integer X coordinate in pixels. | `04:E036`, `04:E039` |
| $21 slot | +$08 | 2 | Integer Y coordinate in pixels. | `04:E03F`, `04:E042` |
| $21 slot | +$12 | 1 | Even display-list selector. $0C initially, $08 once signaled. | `04:DFAB`, `04:DFE8`, `02:D663` |
| $21 slot | +$34 | 1 | Countdown in actor dispatches. Zero is still waiting. | `04:DFE4`, `04:E000`, `04:E002` |
| Mine slot | +$2B | 1 | Side-contact mask $03 reaches the pulse writer from flight and rolling. | `07:C8CE`, `07:C8D0`, `07:C961`, `07:C963` |
| Mine slot | +$36 | 1 | Local pulse countdown. An uninterrupted impact normally decrements twice across two tails. | `07:C939`, `07:C87A` |
| WRAM bank $7F | $CD90 | 1 | Shared impact byte. Waiting slots read it without consuming it. Initialization or a mine tail can clear it. | `04:DFB5`, `04:DFD8`, `07:C933`, `07:C880` |
| Low WRAM | $002C | 4 | Two consecutive origin words containing X minus 40 and Y minus 24. | `04:E03C`, `04:E045` |
| Patch $05:E7FE | +$01 | 28 | After foreground header $01, four seven-byte commands use $8C, zero X, Y offsets 0/16/32/48 and relative sources $32/$3E/$4A/$56. Each writes six horizontal cells. Offset $1D terminates the list. | `02:C433`, `02:C436`, `02:C4C2`, `02:C4C4` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FA71` | `AC FB` | `80` | `80:FBAC` | `80:DD24` | Type 3 ID $21 in the mirrored program bank. |
| `80:FBAD` | `93 DF 04` | encoded | `04:DF93` | `80:FBAC` | Long-call bridge. |
| `04:DF99` | `A5 DF` | `04` | `04:DFA5` | `04:DF95` | Setup. |
| `04:DF9B` | `D8 DF` | `04` | `04:DFD8` | `04:DF95` | Wait for a signal. |
| `04:DF9D` | `FC DF` | `04` | `04:DFFC` | `04:DF95` | Delay and patch. |
| `04:DF9F` | `C0 DF` | `04` | `04:DFC0` | `04:DF95` | Response. |
| `04:DFA1` | `CD DF` | `04` | `04:DFCD` | `04:DF95` | Resume. |
| `04:DFA3` | `D3 DF` | `04` | `04:DFD3` | `04:DF95` | Hurt. |
| `04:DFDF` | `36 D6 02` | encoded | `02:D636` | `04:DFDE` | Initial range test. |
| `04:E017` | `6D D9 02` | encoded | `02:D96D` | `04:E016` | First of four effect requests. |
| `04:E02D` | `34 E0` | `04` | `04:E034` | `04:E02C` | Compute patch origin. |
| `04:E030` | `28 D9 02` | encoded | `02:D928` | `04:E02F` | Direct slot release. |
| `04:E050` | `11 C4 02` | encoded | `02:C411` | `04:E04F` | Relative patch interpreter. |
| `02:D678` | `8E D6` | `02` | `02:D68E` | `02:D669` | Selector $0C. |
| `02:D674` | `E3 D6` | `02` | `02:D6E3` | `02:D669` | Selector $08. |
| `05:E759` | `FE E7` | `05` | `05:E7FE` | `02:C433` | Stage zero, patch two. Data bank $05. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DD20

Normal enemy dispatch through the ROM mirror.

```asm
; Source    M   X   Instruction       Interpretation
80:DD20   8   8   LDA $0A           ; Byte widths from $00:DCC6. D advances in $40-byte steps from $0D18 through $1098.
80:DD22   8   8   ASL A             ; Double ID $21.
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Index the program-bank word at $FA2F plus $42.
```

### 80:FBAC

Assigned bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FBAC   8   8   JSL $04DF93       ; Enter bank $04.
80:FBB0   8   8   RTS               ; Return to the scanner.
```

### 04:DF93

Select a routine.

```asm
; Source    M   X   Instruction       Interpretation
04:DF93   8   8   LDX $01           ; Read an unscaled even offset from +$01.
04:DF95   8   8   JSR ($DF99,X)     ; Six words before $DFA5. No local bound check.
04:DF98   8   8   RTL
```

### 04:DFA5

Initialize a waiting slot.

```asm
; Source    M   X   Instruction       Interpretation
04:DFA5   8   8   JSL $02E15C       ; $02:E15C uses a five-byte row at $E28E plus five times (ID minus one). With DB $06, $E32E supplies damage one and HP five.
04:DFA9   8   8   LDA #$0C
04:DFAB   8   8   STA $12           ; Select submission offset $0C.
04:DFAD   8   8   LDA #$02
04:DFAF   8   8   STA $01           ; Enter routine two.
04:DFB1   8   8   STZ $02           ; Clear the auxiliary state.
04:DFB3   8   8   LDA #$00
04:DFB5   8   8   STA $7FCD90       ; Clear the shared byte even if another slot has set it.
04:DFB9   8   8   LDA #$00
04:DFBB   8   8   JSL $04B967       ; Initialize script zero.
04:DFBF   8   8   RTS
```

### 04:DFC0

Alternate routine six.

```asm
; Source    M   X   Instruction       Interpretation
04:DFC0   8   8   LDA $33
04:DFC2   8   8   BMI $04:DFC8      ; A negative +$33 bypasses the decrement.
04:DFC4   8   8   DEC $30
04:DFC6   8   8   BNE $04:DFD8      ; Nonzero remaining delay also visits the signal test.
04:DFC8   8   8   JSL $02DB3F       ; Otherwise invoke the common response.
04:DFCC   8   8   RTS
```

### 04:DFCD

Resume waiting.

```asm
; Source    M   X   Instruction       Interpretation
04:DFCD   8   8   LDA #$02
04:DFCF   8   8   STA $01           ; Restore routine two.
04:DFD1   8   8   BRA $04:DFD8      ; Test the signal immediately.
```

### 04:DFD3

Alternate routine ten.

```asm
; Source    M   X   Instruction       Interpretation
04:DFD3   8   8   JSL $02DDF6       ; Delegate to shared hurt handling.
04:DFD7   8   8   RTS
```

### 04:DFD8

Latch the impact once.

```asm
; Source    M   X   Instruction       Interpretation
04:DFD8   8   8   LDA $7FCD90       ; Read a global byte without comparing coordinates or subtype.
04:DFDC   8   8   BEQ $04:DFF6      ; Zero returns before submission.
04:DFDE   8   8   JSL $02D636       ; Check the display range using the old selector $0C.
04:DFE2   8   8   LDA #$20
04:DFE4   8   8   STA $34           ; Seed 32. No decrement occurs here.
04:DFE6   8   8   LDA #$08
04:DFE8   8   8   STA $12           ; Change the submission selector to eight.
04:DFEA   8   8   LDA #$00
04:DFEC   8   8   JSL $04B967       ; Restart script zero.
04:DFF0   8   8   LDA #$04
04:DFF2   8   8   STA $01           ; Switch to routine four, independent of subsequent signal changes.
04:DFF4   8   8   STZ $02           ; Reset the auxiliary byte.
04:DFF6   8   8   RTS
```

### 04:DFFC

Run the delayed effect and patch.

```asm
; Source    M   X   Instruction       Interpretation
04:DFFC   8   8   JSL $02D636       ; Attempt submission each update. Its result does not gate the countdown.
04:E000   8   8   DEC $34           ; Decrement a byte from $20.
04:E002   8   8   BPL $04:E033      ; Return through zero. The next decrement gives $FF and falls through.
04:E004   8   8   LDA #$2C
04:E006   8   8   JSL $01802B       ; Issue the one-time request.
04:E00A   8   8   LDA #$02
04:E00C   8   8   STA $0000         ; Seed scratch arguments. The fragment helper rewrites these bytes.
04:E00F   8   8   LDA #$2B
04:E011   8   8   STA $0001
04:E014   8   8   LDA #$00
04:E016   8   8   JSL $02D96D       ; Request index zero. $06:A69F plus four times $21 gives selectors one through four at $06:A723.
04:E01A   8   8   LDA #$01
04:E01C   8   8   JSL $02D96D       ; Request index one regardless of prior allocation.
04:E020   8   8   LDA #$02
04:E022   8   8   JSL $02D96D       ; Request index two.
04:E026   8   8   LDA #$03
04:E028   8   8   JSL $02D96D       ; Request index three.
04:E02C   8   8   JSR $E034         ; Apply the map change even if all allocations failed.
04:E02F   8   8   JSL $02D928       ; Clear slot words at +$00, +$02 and +$0E. Entering $D928 skips the source rearm at $D917.
04:E033   8   8   RTS
```

### 04:E034

Derive an origin from integer slot coordinates.

```asm
; Source    M   X   Instruction       Interpretation
04:E034   8   8   REP #$21          ; Widen A only.
04:E036  16   8   LDA $05
04:E038  16   8   CLC
04:E039  16   8   ADC #$FFD8        ; Add signed -40 to X.
04:E03C  16   8   STA $002C         ; Pass X 5720 through absolute scratch.
04:E03F  16   8   LDA $08
04:E041  16   8   CLC
04:E042  16   8   ADC #$FFE8        ; Add signed -24 to Y.
04:E045  16   8   STA $002E         ; Pass Y 696 through 1368 in steps of 112.
04:E048  16   8   AND #$00FF
04:E04B  16   8   SEP #$20          ; Narrow A.
04:E04D   8   8   LDA #$02
04:E04F   8   8   JSL $02C411       ; Pass selector two to the relative patch reader. Target columns are 357 through 362 and starting rows 43, 50, 57, 64, 71, 78 and 85.
04:E053   8   8   RTS
```

### 02:D65B

Resolve the submission selector in range.

```asm
; Source    M   X   Instruction       Interpretation
02:D65B  16   8   SEP #$20          ; The in-range branch at $02:D654 arrives with word A from $02:D636 and byte indexes. SEP narrows A before the submission flag is loaded.
02:D65D   8   8   LDA #$81
02:D65F   8   8   STA $0E           ; Mark +$0E as $81.
02:D661   8   8   SEP #$30          ; Force byte widths.
02:D663   8   8   LDX $12           ; Read +$12.
02:D665   8   8   BPL $02:D669      ; Both observed selectors are nonnegative.
02:D667   8   8   LDX #$0A
02:D669   8   8   JMP ($D66C,X)     ; Dispatch through bank-$02 words.
```

### 02:D68E

Initial submission.

```asm
; Source    M   X   Instruction       Interpretation
02:D68E   8   8   RTL               ; Selector $0C returns without queuing a slot.
```

### 02:D6E3

Delayed submission.

```asm
; Source    M   X   Instruction       Interpretation
02:D6E3   8   8   LDA $00ED
02:D6E6   8   8   CMP #$20
02:D6E8   8   8   BCS $02:D6F7      ; Reject a full list at 32 entries.
02:D6EA   8   8   ASL A             ; Double the count for word indexing.
02:D6EB   8   8   TAX
02:D6EC   8   8   REP #$20
02:D6EE  16   8   TDC
02:D6EF  16   8   STA $0840,X       ; Append D at $0840 plus twice the count.
02:D6F2  16   8   SEP #$20
02:D6F4   8   8   INC $00ED         ; Increment only on success.
02:D6F7   8   8   RTL
```

### 07:C8CA

Mine in flight.

```asm
; Source    M   X   Instruction       Interpretation
07:C8CA   8   8   JSL $04C0F7       ; Resolve terrain.
07:C8CE   8   8   LDA $2B
07:C8D0   8   8   BIT #$03
07:C8D2   8   8   BNE $07:C92B      ; Either low side bit branches to $C92B before the floor test.
```

### 07:C95D

Rolling mine.

```asm
; Source    M   X   Instruction       Interpretation
07:C95D   8   8   JSL $04C0F7       ; Check terrain.
07:C961   8   8   LDA $2B
07:C963   8   8   BIT #$03
07:C965   8   8   BNE $07:C92B      ; The same side mask reaches the shared writer.
```

### 07:C92B

Start the global pulse.

```asm
; Source    M   X   Instruction       Interpretation
07:C92B   8   8   LDA #$20
07:C92D   8   8   JSL $04D577       ; Request horizontal shake.
07:C931   8   8   LDA #$01
07:C933   8   8   STA $7FCD90       ; Publish one to all waiting slots.
07:C937   8   8   LDA #$02
07:C939   8   8   STA $36           ; Load two into the mine's own timer.
```

### 07:C87A

End the pulse on the ordinary mine tail.

```asm
; Source    M   X   Instruction       Interpretation
07:C87A   8   8   DEC $36           ; If reached on impact, decrement two to one immediately.
07:C87C   8   8   BNE $07:C884      ; Return while nonzero.
07:C87E   8   8   LDA #$00
07:C880   8   8   STA $7FCD90       ; Clear the shared byte at zero without checking which mine set it.
07:C884   8   8   RTS
```

### 02:C411

Resolve patch two from the stage directory.

```asm
; Source    M   X   Instruction       Interpretation
02:C411   8   8   PHP               ; Save status and use byte widths for selector scaling.
02:C412   8   8   SEP #$30
02:C414   8   8   XBA
02:C415   8   8   LDA #$00
02:C417   8   8   XBA
02:C418   8   8   ASL A             ; Double the selector before widening Y.
02:C419   8   8   TAY
02:C41A   8   8   PHD
02:C41B   8   8   PHB
02:C41C   8   8   LDA #$05
02:C41E   8   8   PHA
02:C41F   8   8   PLB               ; Set DB to $05.
02:C420   8   8   PEA $0000
02:C423   8   8   PLD               ; Select direct page zero.
02:C424   8   8   REP #$31          ; Widen A and indexes. Y already holds twice the selector.
02:C426  16  16   LDA $1FAE
02:C429  16  16   AND #$00FF
02:C42C  16  16   ASL A             ; Double the stage index.
02:C42D  16  16   TAX
02:C42E  16  16   TYA
02:C42F  16  16   ADC $E739,X       ; Stage zero adds $001C to four.
02:C432  16  16   TAX
02:C433  16  16   LDA $E739,X       ; Read $05:E759, which points to $05:E7FE.
02:C436  16  16   STA $20           ; Save the script pointer.
```

### 02:C4C2

Commit a map cell.

```asm
; Source    M   X   Instruction       Interpretation
02:C4C2  16  16   LDA ($24)         ; Read the selected map word.
02:C4C4  16  16   STA $7E2800,X     ; Write at $7E:2800 plus the scene-relative index.
02:C4C8  16  16   JSR $C4EF         ; Check display eligibility only after the write.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `XSharp.LevelSandbox/Assets/Levels/X3/00.xlevel`
- `docs/enemies/native/review/X3-GansekiMine.md`
- `XSharp.Enemies.X3/Enemies/Functional/GansekiMine.cs`
- `XSharp.Enemies.X3/Roster.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `MegaEDXCore/MegaEDX/MMXCore.cs`

## Open questions

- The package retains indices 57 through 63 in entities/entities.json as original_object. LevelEntityLoader calls AddObjectEvent. No dedicated X3 $21 binding was found in the roster or fallback. GansekiMine.ReverseAtWall handles shake and smoke without forwarding this shared byte. No live activation or C# replay was tested.
- A mine is a verified writer, not a unique owner. Other writers, initialization order, slot pressure and camera admission can affect which placements react. No timing claim assumes all seven coexist. The unused five bytes at $04:DFF7 have no established incoming edge from this controller.

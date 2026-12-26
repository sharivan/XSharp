# X2 — Opening group palette children, launch interval and two restore paths

Entry `$07:F387` at file offset `$03F387` in the unheadered image. X2 USA. D is one moving item of type 0 ID $09. DBR=$06, M8 X8 at dispatch, decimal clear. Existing substate 2 increments +$2B by two. Only results below eight and member 0 or 1 reach this gate. With group bit 1 and camera X < integer item X ≤ camera X + 256 each can allocate a type 1 ID $33 scene slot. Parameters 2 and 4 drive palette programs for colors 92..94 and 79. Substate 4 clears saved slots and restores fixed words before the following scene scan.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 0 ID $09 at D | +$05 | 2 | Whole item X. The eligible interval excludes the left coordinate and includes left plus 256. | `07:F396`, `07:F39E`, `07:F3C8` |
| Type 0 ID $09 at D | +$08 | 2 | Whole item Y copied without adjustment. | `07:F3CD`, `07:F3CF` |
| Type 0 ID $09 at D | +$0B | 1 | Member number. Zero supplies 2 and one supplies 4, with separate release paths. | `07:F3B4`, `07:F3DE`, `07:F405` |
| Type 0 ID $09 at D | +$26 | 1 | Delay chosen by the preceding item code. The three observed allocations all begin at 90. | `07:F3D9`, `07:F3DB` |
| Type 0 ID $09 at D | +$2C | 1 | Group flag index, read as one byte. | `07:F387`, `07:F389` |
| Type 0 ID $09 at D | +$2E | 2 | Saved scene address. The earlier initialization zeros it, cleanup tests only for zero. | `07:F3AA`, `07:F3E4`, `07:F3EE`, `07:F40D`, `07:F417` |
| WRAM | $7F:CD70+X | 1 | Bit 1 enables the additional program. | `07:F389`, `07:F38D` |
| Scene at X | +$00 | 4 | Activation byte then three initialized state bytes. Cleanup zeros both words together. | `07:F3AC`, `07:F3BD`, `07:F3C0`, `07:F3C3`, `07:F3E8`, `07:F3EB`, `07:F411`, `07:F414` |
| Scene at X | +$05 | 2 | Whole X copied from the item. | `07:F3CA` |
| Scene at X | +$08 | 2 | Whole Y copied from the item. | `07:F3CF` |
| Scene at X | +$0A | 2 | Type 1 ID $33 followed by raw program selector. | `07:F3B1`, `07:F3BA` |
| Low WRAM | $1E5D | 2 | Whole camera X for both interval tests. | `07:F393`, `07:F396`, `07:F39E` |
| Low WRAM | $03B8 | 6 | Staging range for colors 92..94. | `07:F3F7` |
| Low WRAM | $039E | 2 | Staging word for color 79. | `07:F41D` |
| Low WRAM | $00A1 | 2 | Pending update increments as a word here. The program interpreter increments the low byte only. | `07:F3FE`, `07:F420` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:F41A` | `5E D3 05` | encoded | `05:D35E` | `07:F419` | Single restoration word for member one, independent of its final frame. |
| `07:F3A5` | `97 DA 00` | encoded | `00:DA97` | `07:F3A4` | Find the lowest zero header word in $1818..1D17, stride 32. A8 X16 on return. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `05:D378` | `02D378` | `07:F3F3` | 3 | 2 | 2 | 6 | Three fixed words read with X=4, 2 and 0 from the explicit long bank. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:F387

Substate 2, group and camera gates before one allocation

```asm
; Source    M   X   Instruction       Interpretation
07:F387   8   8   LDX $2C           ; Read the group byte offset attached to this member.
07:F389   8   8   LDA $7FCD70,X     ; Load the group flags from bank $7F.
07:F38D   8   8   BIT #$02          ; Immediate BIT tests bit 1 in the accumulator via Z.
07:F38F   8   8   BEQ $07:F3D2      ; Clear bit skips the allocation.
07:F391   8   8   REP #$20          ; Widen A, keep the index byte-sized.
07:F393  16   8   LDA $1E5D         ; Read camera left in whole pixels.
07:F396  16   8   CMP $05           ; Unsigned compare with item X.
07:F398  16   8   BCS $07:F3D2      ; Carry set excludes the left edge and all points to its left.
07:F39A  16   8   CLC
07:F39B  16   8   ADC #$0100        ; Add 256 modulo 65536. The tested room never wraps.
07:F39E  16   8   CMP $05           ; Compare the right endpoint with item X.
07:F3A0  16   8   BCC $07:F3D2      ; Carry clear excludes points beyond the right edge. Equality remains eligible.
07:F3A2  16   8   SEP #$20          ; Return to byte A for the allocator.
07:F3A4   8   8   JSL $00DA97       ; Find the lowest zero header word in $1818..1D17, stride 32. A8 X16 on return.
```

### 07:F3A8

Allocator status in byte A and word X

```asm
; Source    M   X   Instruction       Interpretation
07:F3A8   8  16   BNE $07:F3D2      ; Z clear reports exhaustion. Both outcomes enter substate 4 without retry.
```

### 07:F3AA

Success, save the link and initialize a type 1 program slot

```asm
; Source    M   X   Instruction       Interpretation
07:F3AA   8  16   STX $2E           ; Save the word address for eventual cleanup.
07:F3AC   8  16   INC $0000,X       ; Increment the zero low header byte to one.
07:F3AF   8  16   LDA #$33
07:F3B1   8  16   STA $000A,X       ; Install type 1 ID $33.
07:F3B4   8  16   LDA $0B           ; Read member 0 or 1.
07:F3B6   8  16   ASL A             ; Double the member index.
07:F3B7   8  16   CLC
07:F3B8   8  16   ADC #$02          ; Add two with C clear, selecting program 2 or 4.
07:F3BA   8  16   STA $000B,X       ; Write the full parameter byte.
07:F3BD   8  16   STZ $0001,X       ; Clear all three phase bytes. The allocator does not clear the rest of this record.
07:F3C0   8  16   STZ $0002,X
07:F3C3   8  16   STZ $0003,X
07:F3C6   8  16   REP #$20          ; Widen A for coordinate copies.
07:F3C8  16  16   LDA $05
07:F3CA  16  16   STA $0005,X       ; Copy integer X alone.
07:F3CD  16  16   LDA $08
07:F3CF  16  16   STA $0008,X       ; Copy integer Y. The known $07:F3D2 tail normalizes A and selects substate 4. X stays 16 until $07:F4D9 for these two members.
```

### 07:F3D9

Substate 4, decrement before testing

```asm
; Source    M   X   Instruction       Interpretation
07:F3D9   8   8   DEC $26           ; Byte decrement of the previously selected delay.
07:F3DB   8   8   BEQ $07:F3DE      ; Z set processes cleanup in this visit.
07:F3DD   8   8   RTS               ; Return M8 X8 while still waiting.
```

### 07:F3DE

Member zero, clear four header bytes then restore three words

```asm
; Source    M   X   Instruction       Interpretation
07:F3DE   8   8   LDA $0B           ; Read member number.
07:F3E0   8   8   BNE $07:F403      ; Other members enter the second test.
07:F3E2   8   8   REP #$30          ; Widen A and indexes together.
07:F3E4  16  16   LDX $2E           ; Fetch the saved scene slot address.
07:F3E6  16  16   BEQ $07:F423      ; Zero bypasses both cleanup and palette writes.
07:F3E8  16  16   STZ $0000,X       ; Clear target +$00..01 without verifying its present owner.
07:F3EB  16  16   STZ $0002,X       ; Clear +$02..03 only.
07:F3EE  16  16   STZ $2E           ; Drop the saved pointer.
07:F3F0  16  16   LDX #$0004        ; Start the descending loop at byte displacement four.
07:F3F3  16  16   LDA $05D378,X     ; Read in bank $05 at offsets 4, 2, 0.
07:F3F7  16  16   STA $03B8,X       ; Stage the three words in colors 94, 93 and 92.
07:F3FA  16  16   DEX
07:F3FB  16  16   DEX
07:F3FC  16  16   BPL $07:F3F3      ; Two decrements turn zero into $FFFE. N then ends the loop.
07:F3FE  16  16   INC $00A1         ; Increment the word at $00A1, carrying into the adjacent byte if needed.
07:F401  16  16   BRA $07:F423      ; Enter the common movement or fall decision. $07:F423 restores M8 X8.
```

### 07:F403

Member one, single word restore

```asm
; Source    M   X   Instruction       Interpretation
07:F403   8   8   SEP #$20          ; Keep A byte-sized from the nonzero member branch.
07:F405   8   8   LDA $0B           ; Reload the member.
07:F407   8   8   CMP #$01
07:F409   8   8   BNE $07:F423      ; Only member 1 owns the second restoration.
07:F40B   8   8   REP #$30          ; Widen both registers for header cleanup.
07:F40D  16  16   LDX $2E           ; Fetch the saved target.
07:F40F  16  16   BEQ $07:F423      ; A missing target bypasses the entire restore.
07:F411  16  16   STZ $0000,X       ; Clear the target header word.
07:F414  16  16   STZ $0002,X       ; Clear the other two phase bytes.
07:F417  16  16   STZ $2E           ; Forget the slot.
07:F419  16  16   LDA $05D35E       ; Read one fixed word in bank $05.
07:F41D  16  16   STA $039E         ; Stage color 79.
07:F420  16  16   INC $00A1         ; Increment the same pending word. Fall through to the previously listed $07:F423.
```

## Sources

- `docs/parity/native-code/x2/x2-event-07.md`
- `docs/parity/native-code/x2/x2-event-06.md`
- `docs/parity/native-code/x2/x2-pool-f653-15.md`
- `docs/parity/native-code/x2/x2-pool-f653-33.md`
- `docs/parity/native-code/x2/x2-shared-07f4f9.md`
- `docs/parity/native-code/x2/x2-shared-018115.md`
- `docs/parity/native-palette-cycles/README.md`
- `ROMExporter/NativePalettePrograms.cs`
- `XSharp/Engine/Entities/Logical/PaletteAnimation.cs`
- `XSharp.RomCompatibility/MMXCoreLoader.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/00.xlevel`
- `tools/parity/native_palette_cycles.py`
- `tools/parity/test_x2_bank02_actors.py`
- `tools/parity/test_x2_bank07_scene_follower.py`

## Open questions

- From admitted stage 00 event 38 ($29:D516), use the type 2 constructor and first batch in test_x2_bank02_actors.intro_setup. Let t0 be the first subsequent item pass. Keep a live player at (5552,924), camera Y=800 and camera X=5424 until t109, then use X=5424+floor(688×(t−109)/300) through t409 and hold 6112. Set $1F2B=1 to supply this camera and skip independent player correction. Run $00:CEAB through the ordinary scene scan stopping before $00:CF3C. The second marker, further type 2 passes, external enemies, PPU and NMI timing are outside this probe.
- At t7 the middle member supplies the attached actor route. Members zero and one reach (5600,972), (5871,942) and (6145,973) together on t34,220,407. Each time the scene slots $1838/$1858 initialize in the same pass, first publish on the next pass, then restore on t124,310,497. At t543 the next signal reaches eight and skips both allocations. The ordinary placements of type 1 ID $33 in stage 00 have selectors 3,1,0,1,0,3 and do not account for the generated pair.
- With a live player the first staging writes are one scan after allocation. Program 2 at $05:80B2 traverses three eight-visit frames, program 4 at $05:80D1 eight four-visit frames. Both publish again at age 89. The age 90 item pass restores in descending word order for member zero, then the one word for member one, before either scene slot can run. A dead player prevents first publication. $1F2C suppresses the running clock after its first publication. Neither condition stops the independently admitted parent countdown. Observe the low-WRAM staging bytes here. Pixel presentation is unmeasured.
- The reviewed X2/00.xlevel carries programs 00, 01, 03. opening_inventory reports 02 and 04 absent and verifies their content against the ROM if definitions are added. MMXCoreLoader has no type-zero $09 item case in its reviewed switch. PaletteAnimation supports a player rectangle, start delay and duplicate check, but those settings alone do not generate the two selectors, phase-dependent lifetime or word restores. Check other engine publishers before attributing a visible mismatch.
- A synthetic higher duplicate retires the lower slot in $01:F1E0. Member one can then reuse it for another selector. The first parent retains its old +$2E and clears the replacement header when its countdown ends. The code reads no owner ID or generation at retirement. No duplicate of either selector occurs in the single-batch route. Overlapping batches, pool pressure and camera pacing in live play remain unverified. The X1 and X3 palette tables use their own actor routes.

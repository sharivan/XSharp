# X1 — Segmented enemy hit precedence and the delayed terminal defeat

X1 USA 1.0. $82:C7CE maps to file $0147CE. The two words immediately before it occupy file $0147CA..0147CD. The first routine is one RTS. The bridge for actor $25 calls it at $82:C78E with action +$02=0 before sampling history and testing weapons. A lethal hit on this actor sets action 2 at $82:C7B0, so $82:C7CF first runs next visit. A lethal hit on the head instead changes the later followers to phase 4 immediately, before this dispatch. See x1-event-14 for the common caller and x1-shared-82c4e5 for retirement. The two cases are distinct even though both the head and tail use response row 6. D is the terminal slot ($1028 in these tests), DBR=$86, PBR=$82, M8, X8, binary arithmetic. Both local entries return via RTS to $82:C791. A, X, Y and arithmetic flags are scratch across helpers.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Terminal actor in D | +$02 | 1 | Unscaled action offset, zero or two. | `82:C78C`, `82:C78E` |
| Terminal actor in D | +$03 | 1 | Initialization latch. | `82:C7CF`, `82:C7D3` |
| Terminal actor in D | +$0C | 2 | Pointer to the head. X receives the full word. | `82:C7F6` |
| Terminal actor in D | +$0F | 1 | Low nibble supplies a byte displacement from $CD09. | `82:C796`, `82:C798`, `82:C79B` |
| Current actor | +$20 | 2 | Bank $86 rectangle pointer. Body and terminal paths publish it differently. | `82:C3F4`, `82:C3F8`, `82:C79E`, `84:9C47` |
| Terminal actor in D | +$34 | 2 | Distance 560,520,...,0, then $FFD8. This is distinct from the head cursor at the same offset. | `82:C7DF`, `82:C7E3`, `82:C7F8`, `82:C7FE`, `82:C818` |
| Terminal actor in D | +$36 | 1 | Four-visit counter, reloaded even on the final negative result. | `82:C7DB`, `82:C7E6`, `82:C7EC` |
| Owner through X | +$01 | 3 | Phase, action and step become 4,0,0 on negative distance. | `82:C806`, `82:C809`, `82:C80C` |
| Owner through X | +$27 | 1 | Head HP remains positive during the countdown. Zero ends it. | `82:C80F` |
| Owner through X | +$34 | 2 | Offset of the next five-byte history store, masked with $03FF after each advance. | `82:C814` |
| Bank $7F | $D200 | 1029 | History of X, Y and marker. Ordinary reads here use four bytes at a masked starting offset. The setup and the fifth byte of moving records are covered in x1-event-14. | `82:C81E`, `82:C825` |
| WRAM low mirror | $0000 | 6 | X word, Y word, assembly and subtype staged before a request. | `82:C7F3`, `82:C822`, `82:C829`, `82:C82C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `82:C7CA` | `CE C7` | `82` | `82:C7CE` | `82:C78E` | Action zero. |
| `82:C7CC` | `CF C7` | `82` | `82:C7CF` | `82:C78E` | Action two, selected on lethal tail damage. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:CC30` | `034C30` | `84:9C80`, `84:9C4E`, `84:9C59` | 1 | 4 | 2 + 1 + 1 | 4 | Operand `86:0000`, first byte index 52272. Head rectangle. Offset (0,5), half extents (11,19). |
| `86:CCC2` | `034CC2` | `84:9C80`, `84:9C4E`, `84:9C59` | 1 | 4 | 2 + 1 + 1 | 4 | Operand `86:0000`, first byte index 52418. Body rectangle after its two byte writes. Offset (0,0), half extents (10,12). |
| `86:CD09` | `034D09` | `84:9C80`, `84:9C4E`, `84:9C59` | 2 | 4 | 2 + 1 + 1 | 8 | Operand `86:0000`, first byte index 52489. Tail rectangles. Offsets (0,0) and (0,−15), half extents (12,13) and (10,26). |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 82:C78C

The surviving-head path has already restored byte indices.

```asm
; Source    M   X   Instruction       Interpretation
82:C78C   8   8   LDX $02           ; Use +$02 directly as a byte offset into the two words.
82:C78E   8   8   JSR ($C7CA,X)     ; Push a local return and call through the word in PBR. Both entries return to the history reader.
```

### 82:C7CE

Active action zero.

```asm
; Source    M   X   Instruction       Interpretation
82:C7CE   8   8   RTS               ; No animation, movement or damage work inside the action. Return to $82:C791.
```

### 82:C7CF

Action two starts on the visit after a lethal hit on the tail.

```asm
; Source    M   X   Instruction       Interpretation
82:C7CF   8   8   LDX $03           ; The byte step controls initialization. X and Z are live here.
82:C7D1   8   8   BNE $82:C7E6      ; Any nonzero step selects the timer.
82:C7D3   8   8   INC $03           ; Set the step to one before asking for the first effect.
82:C7D5   8   8   JSL $84A4AB       ; Request the centered effect at the current tail location. A free slot reaches the cartridge boundary in the allocator.
82:C7D9   8   8   LDA #$04
82:C7DB   8   8   STA $36           ; Delay the first history request by four more visits.
82:C7DD   8   8   LDA #$30
82:C7DF   8   8   STA $34           ; Low byte of the history distance.
82:C7E1   8   8   LDA #$02
82:C7E3   8   8   STA $35           ; High byte completes $0230, or 560 bytes back from the next record.
82:C7E5   8   8   RTS               ; Do not decrement on entry.
```

### 82:C7E6

Each fourth later visit subtracts 40 bytes before selecting a record.

```asm
; Source    M   X   Instruction       Interpretation
82:C7E6   8   8   DEC $36           ; The byte counter reaches zero every fourth visit.
82:C7E8   8   8   BNE $82:C832      ; Z clear returns without looking at the owner.
82:C7EA   8   8   LDA #$04
82:C7EC   8   8   STA $36           ; Reload before either branch.
82:C7EE   8   8   REP #$30          ; Use word operands and indices for the packed request and history.
82:C7F0  16  16   LDA #$0508
82:C7F3  16  16   STA $0004         ; Assembly $08 and subtype $05 at DBR:$0004.
82:C7F6  16  16   LDX $0C           ; X is now the head slot.
82:C7F8  16  16   LDA $34           ; Read the distance as one little-endian word.
82:C7FA  16  16   SEC
82:C7FB  16  16   SBC #$0028        ; SEC and SBC subtract $28, eight five-byte records.
82:C7FE  16  16   STA $34           ; Keep the result including the final $FFD8. STA preserves N.
82:C800  16  16   BPL $82:C814      ; N clear includes zero. The last request uses the next write offset.
```

### 82:C802

Negative result forces defeat on the owner.

```asm
; Source    M   X   Instruction       Interpretation
82:C802  16  16   SEP #$20          ; Byte A with X still wide.
82:C804   8  16   LDA #$04
82:C806   8  16   STA $0001,X       ; Select head phase four.
82:C809   8  16   STZ $0002,X       ; Clear head action.
82:C80C   8  16   STZ $0003,X       ; Clear head substate.
82:C80F   8  16   STZ $0027,X       ; Zero the head HP. The earlier slots have already run in this sweep.
82:C812   8  16   BRA $82:C830      ; Join the common width reset without emitting another history request.
```

### 82:C814

Nonnegative result stages two words from the history area.

```asm
; Source    M   X   Instruction       Interpretation
82:C814  16  16   LDA $0034,X       ; The head publishes its next write offset, not the last occupied record.
82:C817  16  16   SEC
82:C818  16  16   SBC $34           ; Subtract the positive or zero history distance with carry set.
82:C81A  16  16   AND #$03FF        ; Wrap only the starting address modulo 1024.
82:C81D  16  16   TAX               ; X changes from owner pointer to byte index.
82:C81E  16  16   LDA $7FD200,X     ; Fetch the X word via a long indexed read, independent of DBR.
82:C822  16  16   STA $0000         ; Store to absolute scratch through the low WRAM mirror.
82:C825  16  16   LDA $7FD202,X     ; Read the following two bytes as Y. No second ring mask.
82:C829  16  16   STA $0002         ; Store the Y word.
82:C82C  16  16   JSL $84A462       ; Request a small effect from the staged coordinates and packed selector. The capacity control takes the failure return.
```

### 82:C830

Return to shared follower processing.

```asm
; Source    M   X   Instruction       Interpretation
82:C830  16  16   SEP #$30          ; The request arrives with word A and the defeat branch with byte A. SEP itself has a fixed two-byte encoding and restores both byte widths.
82:C832   8   8   RTS               ; The waiting path reaches this RTS directly in M8 and X8.
```

### 82:C3F2

The sixth body, like each earlier body, replaces its player-contact box before the weapon test.

```asm
; Source    M   X   Instruction       Interpretation
82:C3F2   8   8   LDA #$C2
82:C3F4   8   8   STA $20           ; Write the low byte of $CCC2 after sampling history.
82:C3F6   8   8   LDA #$CC
82:C3F8   8   8   STA $21           ; Finish the pointer through +$21. No 16-bit store here.
82:C3FA   8   8   JSL $849B43       ; An accepted projectile can be deflected before the tail can act.
```

### 82:C794

After either tail action the low marker nibble selects the weapon descriptor.

```asm
; Source    M   X   Instruction       Interpretation
82:C794   8   8   REP #$21          ; REP clears carry and widens A.
82:C796  16   8   LDA $0F           ; Fetch the marker and adjacent byte.
82:C798  16   8   AND #$000F        ; Only the low four bits survive.
82:C79B  16   8   ADC #$CD09        ; The observed displacements are zero and four. No general bounds check.
82:C79E  16   8   STA $20           ; Store $CD09 or $CD0D at +$20 with word A.
82:C7A0  16   8   SEP #$20          ; Narrow before the weapon scan.
```

### 84:9C47

Capture the current descriptor, then change D to zero for the common rectangle math.

```asm
; Source    M   X   Instruction       Interpretation
84:9C47   8  16   LDX $20           ; X is the actor descriptor and Y is the weapon descriptor.
84:9C49   8  16   PHD
84:9C4A   8  16   PEA $0000
84:9C4D   8  16   PLD               ; Subsequent absolute indexed reads use DBR $86. D now addresses scratch.
```

### 84:9C4E

Shared rectangle consumer.

```asm
; Source    M   X   Instruction       Interpretation
84:9C4E   8  16   LDA $0002,X       ; Half width of the current actor. The tests also exercise the paired projectile at $BE1D.
```

### 84:9C59

Shared rectangle consumer.

```asm
; Source    M   X   Instruction       Interpretation
84:9C59   8  16   LDA $0003,X       ; Half height of the current actor. The tests also exercise the paired projectile at $BE1D.
```

### 84:9C80

Shared rectangle consumer.

```asm
; Source    M   X   Instruction       Interpretation
84:9C80  16  16   LDA $0000,X       ; Word containing both offsets of the current actor. The tests also exercise the paired projectile at $BE1D.
```

### 84:9CCE

Shared rectangle consumer.

```asm
; Source    M   X   Instruction       Interpretation
84:9CCE  16  16   LDA $0001,X       ; Overlapping word with vertical offset in the low byte of the current actor. The tests also exercise the paired projectile at $BE1D.
```

## Sources

- `docs/parity/native-code/x1/x1-event-14.md`
- `docs/parity/native-code/x1/x1-shared-82c4e5.md`
- `docs/parity/native-code/x1/x1-service-84a4ab.md`
- `docs/parity/native-code/x1/x1-shared-82c533.md`
- `docs/parity/native-code/x1/x1-pool-f793-06.md`
- `tools/parity/test_x1_terminal_segment.py`
- `tools/parity/native_damage_rows.py`
- `tools/parity/test_x1_stage01_emitter.py`
- `tools/parity/test_x1_bank82_successors.py`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp.Bosses.X1/Module.cs`

## Open questions

- test_x1_terminal_segment launches an ordinary pellet through $81:93A8 with a controlled player origin, then sweeps slots in order. No collision byte is supplied to the head or followers. Origin, camera and object-set metadata are experimental inputs. Marker 46 with origin (5872,1048) makes the tail visible at t128. On t129 at Y=1184, X=6148 deflects at $0FE8 and 6149 damages $1028. Marker 52 uses (6272,496). The old visibility byte prevents a tail hit on t434. At t435 with X=6400, Y=702..734 deflects at the sixth body, 735..751 damages the tail. The preceding body is at Y=718 and the tail at Y=734. Their half heights plus the pellet radius are 16 and 17. At 734 both rectangles admit contact geometrically but the earlier slot changes the pellet to phase 4.
- With marker 52 and camera Y=536 supplied on t116, the same X on t117 gives the tail at Y=694..746, the sixth body at 747..751 and the head at 752..777 within the sampled range. The tail uses $CD0D with center Y=724. Run python -B tools/parity/test_x1_terminal_segment.py --complete to measure all 270 horizontal and vertical samples. The default suite checks interval endpoints. These views are controlled camera states. They do not establish an input route, muzzle reachability from terrain or the visibility of every aimed point.
- Both end pieces select row 6, normal shot column 0, $86:F013=1. The body selects row 0, $86:EFB9=$80. The ordinary tail hit copies $C7 to head HP and +$3C, then both HP bytes become 71 and the head indicator clears on the following visit. The head hit lets the tail consume the indicator in the same sweep. A one-HP fork at the head enters phase 4 in all eight records immediately. At the tail it leaves the head alive, with terminal action 2 starting on the next visit.
- In a separate occupied-effect-pool control count from that next visit as 1. The initial request fails. Visits 5,9,...,57 stage fourteen history requests. Visit 61 changes the head to phase 4. The tail follows on 62. At visit 57 distance zero reads offset 77, starting one byte into the old record at 76 written on t225 as (6400,770,6). At this point only byte 76 has been overwritten by the new marker. The four surviving bytes, its X high byte, both Y bytes and marker, become coordinates (537,1539). A separate fork with one free slot confirms those coordinates before $84:A46D. The original free-slot fork stops there on visit 1 at (6400,734). No external access, successful effect creation, later visibility or identical cadence with hardware is inferred.
- The export and loader sources in x1-event-14 still lack a dedicated stage 01 event $14 route in the reviewed checkout. The $24/$25 debris effects from XSharp.Bosses.X1 belong to another family. A future comparison should test first-receiver order and the different head and tail defeat times. In X2 the same numerical response rows and column contain $80 and 1, in X3 both contain 3. Neither later cartridge contains an identical 23-byte initializer or 28-byte history path. Matching row numbers alone cannot identify the same actor.

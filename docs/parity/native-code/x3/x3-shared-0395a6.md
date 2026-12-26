# X3 — Station replacement, mounting and model-specific initialization

$03:95A6 (headerless file offset $0195A6). Action $2A follows the station write of $2A00 to $0CC9 and the next vehicle initialization. This route calls the boarding helper directly. The setup and script installation finish in one active pass, after which step two leaves the action for the station to release. The fixed vehicle uses D=$0CC8, DBR=$06, binary M8 X8. $03:93ED copies mapped held and edge words before the active controller indexes actions. Normal returns to $03:94ED leave the accumulator, indexes and arithmetic flags as scratch. The dispatcher then runs recoil and contact work.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Vehicle | +$02 | 2 | Raw action offset and step byte. $03:A272 sets the action and clears the step. | `03:94E8`, `03:95A6` |
| Vehicle | +$0B | 1 | Bit six indicates a rider. The slot replacement leaves stale state until $03:941B clears it. $03:A149 sets it again. | `03:95AC` |
| Vehicle | +$20 | 2 | Bank $06 occupied descriptor word. | `03:95C5` |
| Vehicle | +$4B | 1 | Model index from station +$34. No bounds check precedes the table read. | `03:95AF`, `03:95B3` |
| Station | +$34 | 1 | Menu row seeded by the old slot during station initialization. The opening path unconditionally clears it before input. | `03:95AF` |
| Player | $0A53 | 1 | Requested pilot selector. Selector zero applies on the transition from step one to two. | `03:95D2` |
| WRAM | $0480 | 32 | Sixteen palette words written via $01:804A after the separate pilot setup. | `03:95BE` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:9540` | `A6 95` | `03` | `03:95A6` | `03:94EA` | Deployment after a station change. |
| `03:95AD` | `49 A1` | `03` | `03:A149` | `03:95AC` | Board directly through the usual pilot initializer. |
| `03:95BF` | `4A 80 01` | encoded | `01:804A` | `03:95BE` | Apply the list with X=$0040 and Y equal to twice the selector. |
| `03:95D3` | `67 A2` | `03` | `03:A267` | `03:95D2` | Update the pilot selector unless +$3E is nonzero. |
| `03:95D6` | `67 B9 04` | encoded | `04:B967` | `03:95D5` | Install the selected vehicle script. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:B549` | `033549` | `03:95B3` | 4 | 1 | 2 | 5 | Chimera, Kangaroo, Hawk and Frog read $73, $CA, $CB and $CC. Word loads overlap. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:94E8

Active mode in the fixed slot.

```asm
; Source    M   X   Instruction       Interpretation
03:94E8   8   8   LDX $02           ; The action byte is already a byte offset.
03:94EA   8   8   JSR ($9516,X)     ; Read the word from program bank $03. A tail transfer inside the selected action can use this same return address.
03:94ED   8   8   JSR $A554         ; Resume without rereading the action.
```

### 03:95A6

Join the pilot, install the model palette and wait.

```asm
; Source    M   X   Instruction       Interpretation
03:95A6   8   8   LDA $03
03:95A8   8   8   BNE $03:95C9      ; Any nonzero step skips boarding. Step one can still install selector zero.
03:95AA   8   8   INC $03           ; Step zero becomes one before the pilot path.
03:95AC   8   8   JSR $A149         ; Issue $AC, install pilot pointers $B51B and $D568, set bit six of +$0B and copy position and facing via $03:A39E.
03:95AF   8   8   LDX $4B           ; Load a byte index in the range zero through three. REP does not sign-extend it.
03:95B1   8   8   REP #$30
03:95B3  16  16   LDA $B549,X       ; Read a word from DBR=$06 with one-byte stride. The AND discards the next entry.
03:95B6  16  16   AND #$00FF
03:95B9  16  16   ASL A             ; Twice the masked selector selects a pointer at $06:8180. The carry clears on the four legal models.
03:95BA  16  16   TAY
03:95BB  16  16   LDX #$0040        ; The palette service doubles X to a byte displacement of $80. Each list adds a starting index of $80 colors.
03:95BE  16  16   JSL $01804A       ; Writes sixteen words to $0480..049F and restores D, M and X width.
03:95C2  16  16   LDA #$B503
03:95C5  16  16   STA $20           ; Replace the empty vehicle descriptor $06:B50D.
03:95C7  16  16   SEP #$30
03:95C9   8   8   LDA $03           ; Fall through here on first use. Reload after any helper clobbers.
03:95CB   8   8   DEC A             ; Test step minus one in A only. Step two yields A low one, Z and N clear, C and V unchanged.
03:95CC   8   8   BNE $03:95D9
03:95CE   8   8   INC $03           ; Only step one reaches this increment. Step two remains active through contraction.
03:95D0   8   8   LDA #$00
03:95D2   8   8   JSR $A267         ; Unless +$3E is set, clear pilot selector and step. This call leaves A low zero.
03:95D5   8   8   JSL $04B967       ; Install script zero even if pilot installation was inhibited.
03:95D9   8   8   RTS               ; The parent still runs recoil, collision and the mounted copy.
```

## Sources

- `docs/parity/native-code/x3/x3-shared-039683.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-03a25c.md`
- `XSharp/Engine/Entities/Objects/ChimeraRideArmor.cs`
- `docs/parity/native-code/x3/x3-ride-dock.md`
- `docs/parity/native-code/x3/x3-shared-03960e.md`
- `docs/parity/native-code/x3/x3-shared-039f6e.md`
- `docs/parity/native-code/x3/x3-shared-03db75.md`
- `docs/parity/native-code/x3/x3-shared-03a39e.md`
- `docs/parity/native-code/x3/x3-pool-f527-11.md`
- `docs/parity/native-code/x3/x3-service-04b6d6.md`
- `docs/parity/native-code/x3/x3-event-20.md`
- `docs/parity/native-code/x3/x3-resource-worker.md`
- `XSharp/Engine/Entities/Objects/RideArmorStation.cs`

## Open questions

- Regression. test_x3_vehicle_handoff.py follows the mapped stage 4 station from fixed-slot admission at visit zero through selection, replacement and release. It supplies a camera top of 464, deck center (2992,624), all four models available, mapped controls and empty transfer cursors between visits. Each movement pass runs $00:D957 including vehicle, player and station. No NMI or visual result is assumed.
- Frog from the center keeps row three through visit 46. $03:D87B resets the row on 47. Down edges at 100 and 102 followed by Shot at 104 select Hawk. At 265 the station clears only occupancy. At 266 $03:DA0F posts selector $D4 to the $00:B51C job. Slots $10 and $60 run with serial grants, using their ROM stack seeds. This tests task contents independently of actual asynchronous latency.
- For the four models the post selectors $D0, $D2, $D4, $D6 resolve through $06:F493 to $F6FC, $F702, $F708, $F70E. The individual tasks request $32, $33, $34, $3A respectively. Each queue entry names $7F:0000 to VRAM word $7400 for 960, 2048, 1376 or 1184 bytes. Independently, the four palette list addresses are $06:856A, $8713, $8718, $871D. The test checks each task, destination and final palette cursor.
- Visit 416 creates Hawk with action $2A and step zero. The station word clear resets the X fraction but preserves the Y fraction. The separate stale-field control starts with one HP and a mounted bit. Only the next vehicle initialization sets HP to 32 and clears that bit. In the scheduled run the station adjusts Y from 585 on visit 416 to 584 on 417. The pilot remains at (2993,584) until this action copies (2992,584) on visit 418. Release via $04:D188 sets idle step zero at 478. Idle step one follows at 479.
- A separate Chimera trial selects Hawk using Down on 75 and 77, cancels on 78 with Jump, walks left on 132..186, pulses Jump on 187 and holds Right on 188..189. It rearms on 186 with pilot X offset minus 65 and readmits on 189 at minus 63. Selection two survives cancellation and admission. $03:D87B changes it to zero on visit 265, before the menu becomes responsive again. Neither task nor deployment runs.
- XSharp. RideArmorStation.OnSpawn seeds Selection and Begin keeps a valid row through opening. Compare the two observed resets. DeployAtStation immediately sets health, position and the pilot on the retained managed entity. The native slot has a separate initialization and boarding phase. Compare state, availability and pilot timing independently of any display timing.

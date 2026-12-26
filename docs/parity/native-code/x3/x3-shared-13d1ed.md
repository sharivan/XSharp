# X3 — Press Disposer queues two tasks and prepares the flood window before enabling it

$13:D1ED (headerless file offset $09D1ED). Core $5A enters through $13:C623 with D on an enemy record, DBR=$06 and byte A and indices. The display setup schedules both workers, requests an indexed palette, builds two indirect window descriptors and seeds four word ranges. Both enables remain zero until the flood projectile receives its first animation marker. The attachment requests which follow have a distinct exhausted-pool width hazard.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Task slots | $0040 | 20 | Empty records receive $0101 plus the local worker pointer at offsets +2 and +18. | `13:D1F2`, `13:D200` |
| Low WRAM | $00F2 | 1 | Selector $70 for the second worker. | `13:D1FD` |
| Low WRAM | $00C1 | 2 | Main and sub masks initialized equally. | `13:D247`, `13:D24A` |
| Low WRAM | $00C4 | 1 | Pending mask later rebuilt from the live descriptors. | `13:D242`, `08:D1E6`, `08:D1E9` |
| Low WRAM | $1FA9 | 2 | Window layer masks also published to $212E and $212F. | `13:D234`, `13:D237`, `13:D23A`, `13:D23D` |
| Low WRAM | $08ED | 14 | Two seven-byte descriptors. Live, mode $40, register $26 or $27, long table address, indirect bank $7F. | `13:D265`, `13:D292`, `13:D295`, `08:D1E6`, `08:D1E9` |
| Bank $7F | $D000 | 26 | Two source groups copied without relocation. The second group starts at $D00D. | `13:D271` |
| Bank $7F | $D040 | 42 | All bytes initialized to 255. | `13:D27B` |
| Bank $7F | $D080 | 42 | All bytes initialized to 255. | `13:D27F` |
| Bank $7F | $D0C0 | 42 | All bytes initialized to 0. | `13:D284` |
| Bank $7F | $D100 | 42 | All bytes initialized to 0. | `13:D288` |
| Child | +$3E | 2 | Parent slot offset. | `13:CD4B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `13:C603` | `0F C6` | `13` | `13:C60F` | `13:C5FF` | Introduction phase. |
| `13:C615` | `23 C6` | `13` | `13:C623` | `13:C611` | First setup. |
| `13:C617` | `5B C6` | `13` | `13:C65B` | `13:C611` | Set up the core. |
| `13:C619` | `AC C6` | `13` | `13:C6AC` | `13:C611` | Fill HP. |
| `13:C628` | `6D 85 00` | encoded | `00:856D` | `13:C627` | CPU request. |
| `13:C62C` | `5C E1 02` | encoded | `02:E15C` | `13:C62B` | Actor defaults. |
| `13:C63A` | `CA D1 04` | encoded | `04:D1CA` | `13:C639` | Player restraint. |
| `13:C644` | `ED D1` | `13` | `13:D1ED` | `13:C643` | Stage setup. |
| `13:D1F3` | `A5 B5 00` | encoded | `00:B5A5` | `13:D1F2` | First task request. |
| `13:D201` | `FF B4 00` | encoded | `00:B4FF` | `13:D200` | Second task request. |
| `13:D21B` | `4A 80 01` | encoded | `01:804A` | `13:D21A` | Palette loader. |
| `08:D1DD` | `67 B9 04` | encoded | `04:B967` | `08:D1DC` | Select pour animation. |
| `13:CD2E` | `A7 D8 02` | encoded | `02:D8A7` | `13:CD2D` | Enemy slot search. |
| `13:C649` | `2D CD` | `13` | `13:CD2D` | `13:C648` | Child subtype 1. |
| `13:C64E` | `2D CD` | `13` | `13:CD2D` | `13:C64D` | Child subtype 2. |
| `13:C653` | `2D CD` | `13` | `13:CD2D` | `13:C652` | Child subtype 3. |
| `13:C658` | `2D CD` | `13` | `13:CD2D` | `13:C657` | Child subtype 4. |
| `06:CEC4` | `00 D0 7F` | encoded | `7F:D000` | `13:D265` | The first record programs $4332..34 for the $2126 target. |
| `06:CECB` | `04 D0 7F` | encoded | `7F:D004` | `13:D265` | The second programs $4322..24 for the $2127 target. This points four bytes into the first group. |
| `06:CED0` | `40 D0` | `7F` | `7F:D040` | `13:D271` | Word in the copied triplets. Indirect bank $7F. |
| `06:CED9` | `80 D0` | `7F` | `7F:D080` | `13:D271` | Word in the copied triplets. Indirect bank $7F. |
| `06:CEDD` | `C0 D0` | `7F` | `7F:D0C0` | `13:D271` | Word in the copied triplets. Indirect bank $7F. |
| `06:CEE6` | `00 D1` | `7F` | `7F:D100` | `13:D271` | Word in the copied triplets. Indirect bank $7F. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:CEC1` | `034EC1` | `13:D265` | 14 | 1 | 1 | 14 | Two seven-byte descriptor records for channels 3 and 2. |
| `06:CECF` | `034ECF` | `13:D271` | 26 | 1 | 1 | 26 | Two groups of four $A8 triplets, each followed by a zero. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 13:C5FD

Main actor dispatch.

```asm
; Source    M   X   Instruction       Interpretation
13:C5FD   8   8   LDX $01           ; Main phase zero enters the introduction. The index is an unscaled byte offset.
13:C5FF   8   8   JSR ($C603,X)
13:C602   8   8   RTL
```

### 13:C60F

Nested setup.

```asm
; Source    M   X   Instruction       Interpretation
13:C60F   8   8   LDX $02           ; The first three offsets initialize the core, install the timer and run the fill.
13:C611   8   8   JSR ($C615,X)
13:C614   8   8   RTS
```

### 13:C623

First core visit.

```asm
; Source    M   X   Instruction       Interpretation
13:C623   8   8   LDY #$01
13:C625   8   8   LDA #$F6
13:C627   8   8   JSL $00856D       ; CPU request before loading actor defaults.
13:C62B   8   8   JSL $02E15C
13:C62F   8   8   LDA #$02
13:C631   8   8   STA $02
13:C633   8   8   STZ $01           ; Remain in the introduction even though the common initializer normally selects active mode.
13:C635   8   8   STZ $03
13:C637   8   8   STZ $37           ; Start with no flash countdown.
13:C639   8   8   JSL $04D1CA
13:C63D   8   8   LDA #$00
13:C63F   8   8   STA $7FCD90       ; Release any prior nozzle or tether request.
13:C643   8   8   JSR $D1ED         ; Run display setup before requesting children.
```

### 13:D1ED

Task launch and temporary direct page.

```asm
; Source    M   X   Instruction       Interpretation
13:D1ED   8   8   LDA #$01
13:D1EF   8   8   STA $1F19         ; Publish the stage setup selector.
13:D1F2   8   8   JSL $00B5A5       ; On empty task records this posts entry $B5CC at $0052 with $0050=$0101.
13:D1F6   8   8   PHD
13:D1F7   8   8   PEA $0000
13:D1FA   8   8   PLD               ; Select D=0 temporarily. Absolute $00F2 always uses DBR.
13:D1FB   8   8   LDA #$70
13:D1FD   8   8   STA $00F2
13:D200   8   8   JSL $00B4FF       ; Post entry $B51C at $0042 after supplying selector $70. The tasks have not executed yet.
13:D204   8   8   PLD               ; Restore the actor D.
```

### 13:D205

Initial display state.

```asm
; Source    M   X   Instruction       Interpretation
13:D205   8   8   LDA #$E0
13:D207   8   8   STA $00CB
13:D20A   8   8   LDA #$FF
13:D20C   8   8   STA $2126         ; Window 1 left coordinate 255, right coordinate zero.
13:D20F   8   8   STZ $2127
13:D212   8   8   REP #$10
13:D214   8  16   LDX #$0000
13:D217   8  16   LDY #$0054
13:D21A   8  16   JSL $01804A       ; Palette request X=0 and Y=$54 using word indices and byte A.
13:D21E   8  16   SEP #$10
13:D220   8   8   LDA #$80
13:D222   8   8   TSB $1F3F         ; Set bit 7 without replacing the low bits.
13:D225   8   8   LDA #$02
13:D227   8   8   STA $00C6
13:D22A   8   8   STA $00C9
13:D22D   8   8   LDA #$7F
13:D22F   8   8   STA $00CA         ; Set two further shadow bytes $C9/$CA to $02/$7F.
13:D232   8   8   LDA #$04
13:D234   8   8   STA $1FA9
13:D237   8   8   STA $212E         ; Write layer bit 2 for both window masks and mirror each into low RAM.
13:D23A   8   8   STA $1FAA
13:D23D   8   8   STA $212F
13:D240   8   8   LDA #$03
13:D242   8   8   STA $00C4         ; The value 3 at $C4 is temporary. The interrupt loop reconstructs the mask from record heads.
13:D245   8   8   LDA #$13
13:D247   8   8   STA $00C1         ; Initialize the main and sub screen masks to $13. The later hit branch changes bit 1 of the main mask.
13:D24A   8   8   STA $00C2
```

### 13:D24D

Prepare tables with byte counts encoded as length minus one.

```asm
; Source    M   X   Instruction       Interpretation
13:D24D   8   8   REP #$30
13:D24F  16  16   LDA #$0070
13:D252  16  16   STA $1F60
13:D255  16  16   STZ $00BF         ; Zero the two BG3 scroll words before the flood initializes.
13:D258  16  16   STZ $00BD
13:D25B  16  16   PHB
13:D25C  16  16   LDX #$CEC1
13:D25F  16  16   LDY #$08ED
13:D262  16  16   LDA #$000D
13:D265  16  16   MVN $06,$00       ; Fourteen bytes from $06:CEC1 to $00:08ED, then DBR=0.
13:D268  16  16   LDX #$CECF
13:D26B  16  16   LDY #$D000
13:D26E  16  16   LDA #$0019
13:D271  16  16   MVN $06,$7F       ; Twenty-six bytes from $06:CECF to $7F:D000, then DBR=$7F.
13:D274  16  16   PLB               ; Restore DBR=$06 before low absolute stores.
```

### 13:D275

Descending fill and release.

```asm
; Source    M   X   Instruction       Interpretation
13:D275  16  16   LDX #$0028        ; Start at byte offset 40, inclusive.
13:D278  16  16   LDA #$FFFF
13:D27B  16  16   STA $7FD040,X     ; Two $FFFF words followed by two zero words at the corresponding offset.
13:D27F  16  16   STA $7FD080,X
13:D283  16  16   INC A             ; Increment wraps in 16 bits.
13:D284  16  16   STA $7FD0C0,X
13:D288  16  16   STA $7FD100,X
13:D28C  16  16   DEX
13:D28D  16  16   DEX
13:D28E  16  16   BPL $13:D278      ; Repeat at offsets 40,38,...,0 for 21 words per range.
13:D290  16  16   SEP #$30
13:D292   8   8   STZ $08ED         ; Zero both live bytes without destroying mode and pointer fields.
13:D295   8   8   STZ $08F4
13:D298   8   8   RTS               ; Return A=$0000, X=$FE, Y=$1A, N set, Z clear, M8/X8. No final carry or overflow normalization.
```

### 08:D1D6

Later projectile $1B, parameter 4.

```asm
; Source    M   X   Instruction       Interpretation
08:D1D6   8   8   LDA $0F
08:D1D8   8   8   BPL $08:D1FC      ; A negative marker starts the 96-update pour.
08:D1DA   8   8   LDA #$10
08:D1DC   8   8   JSL $04B967
08:D1E0   8   8   LDA #$60
08:D1E2   8   8   STA $34
08:D1E4   8   8   LDA #$01
08:D1E6   8   8   STA $08ED         ; Turn on channel three.
08:D1E9   8   8   STA $08F4         ; Turn on channel two with the same value. In the isolated two-record fixture the real WRAM routine $7E:2156 now constructs mask $0C.
08:D1EC   8   8   LDA #$02
08:D1EE   8   8   STA $03
```

### 13:C646

Attachment calls in the normal byte-index path.

```asm
; Source    M   X   Instruction       Interpretation
13:C646   8   8   LDY #$01
13:C648   8   8   JSR $CD2D         ; Subtype one. Every successful call restores X8. Exhaustion leaves X16.
13:C64B   8   8   LDY #$02          ; After failure on call one the same bytes instead form LDY #$2002 at X16. The $20 byte belongs to the following JSR on the ordinary path.
13:C64D   8   8   JSR $CD2D
13:C650   8   8   LDY #$03          ; After failure on call two this is LDY #$2003.
13:C652   8   8   JSR $CD2D
13:C655   8   8   LDY #$04          ; After failure on call three this is LDY #$2004.
13:C657   8   8   JSR $CD2D
13:C65A   8   8   RTS               ; If only the last request fails, the RTS is reached with X16.
```

### 13:CD2D

Common slot request.

```asm
; Source    M   X   Instruction       Interpretation
13:CD2D   8   8   JSL $02D8A7       ; Read a zero header in the fifteen-slot enemy range. The allocator returns M8/X16 in either case.
13:CD31   8   8   BNE $13:CD50      ; Failure branches directly to RTS, bypassing SEP.
```

### 13:CD33

Successful child.

```asm
; Source    M   X   Instruction       Interpretation
13:CD33   8  16   REP #$10
13:CD35   8  16   INC $0000,X
13:CD38   8  16   LDA #$5A
13:CD3A   8  16   STA $000A,X
13:CD3D   8  16   TYA
13:CD3E   8  16   STA $000B,X       ; Y low is 1,2,3 or 4.
13:CD41   8  16   CLC
13:CD42   8  16   ADC #$02
13:CD44   8  16   ASL A
13:CD45   8  16   STA $0002,X       ; Initial role is twice subtype plus four.
13:CD48   8  16   REP #$20
13:CD4A  16  16   TDC
13:CD4B  16  16   STA $003E,X       ; The parent direct page becomes a 16-bit owner pointer.
13:CD4E  16  16   SEP #$30
13:CD50   8   8   RTS               ; On exhaustion the path enters this return with X=$10D8.
```

## Sources

- `docs/parity/native-code/x3/x3-actor-5a.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-pool-f8d8-1b.md`
- `docs/parity/native-code/x3/x3-shared-008824.md`
- `docs/parity/native-code/x3/x3-shared-08d53f.md`
- `XSharp.Bosses.X3/PressDisposer.cs`
- `XSharp.Bosses.X3/PressDisposerPart.cs`
- `XSharp.Bosses.X3/PressDisposerShot.cs`

## Open questions

- Regression. test_x3_banks13_3f.py checks task slots, register writes and exact memory boundaries. The marker test supplies the projectile state directly and executes the actual WRAM descriptor consumer before and after enabling. The full flood path in the same module exercises the marker through normal projectile dispatch.
- The second pointer is $7F:D004 even though the next four-triplet group starts at $7F:D00D. The CPU programs that literal $D004. Capture the active tables and any intervening writers on hardware before drawing conclusions about the scanlines. PressDisposer uses a scrolling background and PressDisposerShot computes a surface in software. The CPU checks cover register order, not rendered output.
- Capacity regression. With 0,1,2,3,4 vacancies the creator is called 1,2,3,4,4 times. With zero vacant slots, X16 produces $C64E AND $A0CD, $C651 ORA $20,S, $C653 AND $A0CD, $C656 TSB $20, then $C658 AND $60CD. One free slot joins at $C653 and two at $C658. The probe stops before the $06:60CD device read. Keep the ordinary X8 decode in the listing. PressDisposerPart.Attach handles a failed TryCreate by returning. A failed early allocation can change native instruction boundaries. The fixture does not establish exhaustion in the original room.

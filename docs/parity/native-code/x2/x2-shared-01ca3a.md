# X2 — Pararoid S-38 component cleanup and 16-word staging call

Entry `$01:CA3A` at file offset `$00CA3A` in the unheadered image. At $01:C8B1 X2 type 3 ID $12 first scans the entire small-object pool, then writes 16 consecutive words into the final 32 bytes of the $0200..03FF staging area. D selects the parent. Both calls start and finish A8/X8 with DBR=$06. The first service compares low ID and subtype bytes independently after checking the full occupancy word. The second leaves its three-byte source pointer in the parent. No asset content is emitted.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Small-object X | +$00 | 2 | Word occupancy checked and cleared only on a full match. | `01:CA3F`, `01:CA42`, `01:CA5A` |
| Small-object X | +$0A | 2 | ID $33 and subtype $1E in consecutive bytes. | `01:CA44`, `01:CA4A`, `01:CA4F`, `01:CA55` |
| Actor D | +$39 | 3 | Transient long source pointer $05:D040. | `01:CA74`, `01:CA7A`, `01:CA86` |
| Low WRAM | $0000 | 2 | Temporary word count. Ends at zero. | `01:CA81`, `01:CA8F` |
| Low WRAM | $03E0 | 32 | Sixteen staged words. | `01:CA88` |
| Low WRAM | $00A1 | 1 | Update counter incremented after the copy. | `01:CA96` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:CA72` | `40 D0` | `05` | `05:D040` | `01:CA71` | Immediate offset paired with bank $05 at $01:CA78. |
| `01:C8B2` | `3A CA` | `01` | `01:CA3A` | `01:C8B1` | Clear matching small-object occupancy words across the whole pool. |
| `01:C8B5` | `6B CA` | `01` | `01:CA6B` | `01:C8B4` | Stage a 16-word source and raise the update counter. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:C8B1

Execute the two cleanup services in order.

```asm
; Source    M   X   Instruction       Interpretation
01:C8B1   8   8   JSR $CA3A         ; Clear matching small-object occupancy words across the whole pool.
01:C8B4   8   8   JSR $CA6B         ; Stage a 16-word source and raise the update counter.
```

### 01:CA3A

Filter all 40 effect slots.

```asm
; Source    M   X   Instruction       Interpretation
01:CA3A   8   8   REP #$30          ; Use A16 and X16 for the scan.
01:CA3C  16  16   LDX #$1818
01:CA3F  16  16   LDA $0000,X
01:CA42  16  16   BEQ $01:CA5D      ; Skip a zero occupancy word.
01:CA44  16  16   LDA $000A,X
01:CA47  16  16   AND #$00FF        ; Discard the subtype from the ID word.
01:CA4A  16  16   CMP #$0033
01:CA4D  16  16   BNE $01:CA5D      ; Require ID $33.
01:CA4F  16  16   LDA $000B,X
01:CA52  16  16   AND #$00FF        ; Discard the byte following the subtype.
01:CA55  16  16   CMP #$001E
01:CA58  16  16   BNE $01:CA5D      ; Require subtype $1E.
01:CA5A  16  16   STZ $0000,X       ; Clear only the leading word. No owner test occurs.
01:CA5D  16  16   TXA
01:CA5E  16  16   CLC
01:CA5F  16  16   ADC #$0020        ; Next 32-byte record.
01:CA62  16  16   TAX
01:CA63  16  16   CPX #$1D18
01:CA66  16  16   BCC $01:CA3F      ; C clear continues below the exclusive limit $1D18.
01:CA68  16  16   SEP #$30
01:CA6A   8   8   RTS
```

### 01:CA6B

Issue the staging writes with a direct-page long pointer.

```asm
; Source    M   X   Instruction       Interpretation
01:CA6B   8   8   LDY #$00
01:CA6D   8   8   LDX #$00
01:CA6F   8   8   REP #$20
01:CA71  16   8   LDA #$D040        ; Set the source offset.
01:CA74  16   8   STA $39
01:CA76  16   8   SEP #$20
01:CA78   8   8   LDA #$05          ; Set source bank five.
01:CA7A   8   8   STA $3B
01:CA7C   8   8   REP #$20
01:CA7E  16   8   LDA #$0010        ; Sixteen word loads. X and Y remain byte indices.
01:CA81  16   8   STA $0000
01:CA84  16   8   LDX #$00
01:CA86  16   8   LDA [$39],Y       ; Read through the newly formed long pointer. The test records addresses only.
01:CA88  16   8   STA $03E0,X       ; Write a word at offset X in the staging area.
01:CA8B  16   8   INX
01:CA8C  16   8   INX
01:CA8D  16   8   INY
01:CA8E  16   8   INY
01:CA8F  16   8   DEC $0000
01:CA92  16   8   BNE $01:CA86      ; Nonzero count continues with both indices advanced by two.
01:CA94  16   8   SEP #$20
01:CA96   8   8   INC $00A1         ; Increment the update byte once after all writes.
01:CA99   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-actor-pararoid-s38.md`
- `docs/parity/native-code/x2/x2-pool-f653-02.md`
- `docs/enemies/native/pararoid-s38-source.json`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38.cs`
- `docs/parity/native-code/x2/x2-pool-f653-33.md`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Junk.cs`
- `tools/parity/test_x2_bank01_actors.py`

## Open questions

- The regression enters at $01:C8B1 with mixed free, occupied, wrong-ID and wrong-subtype slots. An occupied high byte alone still qualifies. Only matching occupancy words clear, even with arbitrary following bytes. The scan stops before $1D18. The second call writes exactly $03E0..03FF and wraps $00A1 from 255 to zero.
- PararoidS38.DetachArmor removes linked parts. PararoidS38Junk.OnDeath limits its component search by Chassis.Target. The native sweep here has no parent filter. Verify whether two such assemblies can coexist before treating that source distinction as an observable difference. The test observes staging addresses and control state only. Hardware transfer timing, appearance and X1/X3 equivalents remain open.

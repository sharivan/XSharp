# X3 — Kangaroo drill follower allocation can wrap a retained subtype into a second head

$01:C7A0 (headerless file offset $00C7A0). The existing ID $22 review establishes how +$0B selects the head or shaft. This follows its lifetime across actual frees and another ascending sweep. M8 X8, DBR=$06, binary arithmetic. D moves from $0CC8 at production through nine weapon records starting at $10D8. The internal increment itself requires M8 X16 and a successful allocator return.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Weapon | +$00 | 2 | Active byte and mode. A free candidate has both bytes zero. | `02:D8C9`, `03:A5DD`, `01:C798`, `02:D935` |
| Weapon | +$0B | 1 | Zero selects a head. Other values select a shaft. | `03:A5E6`, `01:C784`, `01:C7A0` |
| Weapon | +$30 | 1 | Retained descriptor selector. The shaft increments this separate byte. | `01:C790`, `01:C7AB` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:A5D8` | `C4 D8 02` | encoded | `02:D8C4` | `03:A5D7` | Head allocation. |
| `00:DBAC` | `EF DB` | `00` | `00:DBEF` | `00:DBAB` | Weapon dispatch. |
| `01:C78B` | `67 B9 04` | encoded | `04:B967` | `01:C78A` | Head script. |
| `01:C793` | `C4 D8 02` | encoded | `02:D8C4` | `01:C792` | Shaft allocation. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:A5D4

Vehicle producer.

```asm
; Source    M   X   Instruction       Interpretation
03:A5D4   8   8   STA $0000         ; Save byte ID $22 in low WRAM while searching for the first clear status word.
03:A5D7   8   8   JSL $02D8C4
```

### 03:A5DB

Head claim.

```asm
; Source    M   X   Instruction       Interpretation
03:A5DB   8  16   BNE $03:A5E9      ; The allocator returned Z set on success and left 16-bit X at the record.
03:A5DD   8  16   INC $0000,X
03:A5E0   8  16   LDA $0000
03:A5E3   8  16   STA $000A,X
03:A5E6   8  16   STZ $000B,X       ; An explicit clear guarantees a head even after reuse.
03:A5E9   8  16   SEP #$10          ; Restore byte indexes on both outcomes.
03:A5EB   8   8   RTS
```

### 02:D8C4

Shared first-fit search.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C4   8   8   REP #$30
02:D8C6  16  16   LDX #$10D8
02:D8C9  16  16   LDA $0000,X       ; Both status bytes must be clear.
02:D8CC  16  16   BEQ $02:D8C1
02:D8CE  16  16   TXA
02:D8CF  16  16   CLC
02:D8D0  16  16   ADC #$0040
02:D8D3  16  16   TAX
02:D8D4  16  16   CPX #$1318        ; Stop before $1318.
02:D8D7  16  16   BCC $02:D8C9
02:D8D9  16  16   SEP #$20
02:D8DB   8  16   LDA #$01          ; On exhaustion return A low one and Z clear, X=$1318.
02:D8DD   8  16   RTL
```

### 02:D8C1

Claimable record.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set M and Z. X remains a full pointer into low memory.
02:D8C3   8  16   RTL
```

### 00:DB9F

Ordinary sweep.

```asm
; Source    M   X   Instruction       Interpretation
00:DB9F   8   8   REP #$20
00:DBA1  16   8   LDA #$10D8
00:DBA4  16   8   TCD               ; Use each record as direct page.
00:DBA5  16   8   SEP #$30
00:DBA7   8   8   LDA $00
00:DBA9   8   8   BEQ $00:DBAE
00:DBAB   8   8   JSR $DBEF         ; Dispatch any record with a nonzero status byte, including a new later record.
00:DBAE   8   8   LDA $1F25
00:DBB1   8   8   BNE $00:DBDC      ; The test keeps $1F25 zero.
00:DBB3   8   8   REP #$21
00:DBB5  16   8   TDC
00:DBB6  16   8   ADC #$0040        ; Advance the record address by 64 bytes.
00:DBB9  16   8   CMP #$1318
00:DBBC  16   8   BCC $00:DBA4
00:DBBE  16   8   SEP #$30
00:DBC0   8   8   RTS
```

### 01:C772

ID $22 initialization.

```asm
; Source    M   X   Instruction       Interpretation
01:C772   8   8   LDA #$02
01:C774   8   8   STA $01
01:C776   8   8   LDA #$3D
01:C778   8   8   STA $16
01:C77A   8   8   LDA $0CE0
01:C77D   8   8   STA $18
01:C77F   8   8   LDA $0CDA
01:C782   8   8   STA $12
01:C784   8   8   LDA $0B           ; Read all eight subtype bits.
01:C786   8   8   BNE $01:C7A7      ; Any nonzero value skips the nested claim.
01:C788   8   8   LDA #$01
01:C78A   8   8   JSL $04B967
01:C78E   8   8   STZ $39
01:C790   8   8   STZ $30           ; Head starts with +$30 cleared.
01:C792   8   8   JSL $02D8C4       ; Ask for a shaft before returning to the sweep.
```

### 01:C796

Companion claim.

```asm
; Source    M   X   Instruction       Interpretation
01:C796   8  16   BNE $01:C7A3      ; No available slot still rejoins head processing.
01:C798   8  16   INC $0000,X
01:C79B   8  16   LDA $0A
01:C79D   8  16   STA $000A,X       ; Reuse the current ID.
01:C7A0   8  16   INC $000B,X       ; INC changes only the stale byte at +$0B, leaving $FF as zero. No carry is consumed or generated. Z from the wrap does not redirect this head.
01:C7A3   8  16   SEP #$10
01:C7A5   8   8   BRA $01:C7BD
```

### 01:C7A7

Nonzero subtype.

```asm
; Source    M   X   Instruction       Interpretation
01:C7A7   8   8   LDA #$06          ; Select shaft action six directly. This record issues no additional claim.
01:C7A9   8   8   STA $02
01:C7AB   8   8   INC $30
01:C7AD   8   8   LDA #$09
01:C7AF   8   8   STA $17
01:C7B1   8   8   BRA $01:C7BD
```

### 02:D933

Weapon retirement.

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20
02:D935  16   8   STZ $00           ; Clear status and mode together.
02:D937  16   8   STZ $02
02:D939  16   8   STZ $0E
02:D93B  16   8   STZ $2C           ; Only four words are cleared. Neither ID nor subtype belongs to them.
02:D93D  16   8   SEP #$20
02:D93F   8   8   RTL
```

## Sources

- `docs/parity/native-code/x3/x3-pool-f7a8-22.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-pool-f7a8-19.md`
- `XSharp/Engine/Entities/Weapons/X3KangarooDrill.cs`
- `XSharp.Tests/X3RideArmorSlotTests.cs`

## Open questions

- Regression. test_x3_bank01_03_hud.py places a right-facing vehicle at (128,96) and seeds only the second free record subtype with $FE once. Three requests via $03:A5D4 and 44 ordinary sweeps per request produce subtypes [0,255], [0,0,1], then [0,1]. Every head starts at (180,101) and the shaft at (236,102). The shaft retires on visit 43 and the heads on 44. A separate stress case seeds all eight potential followers with $FF and produces nine heads in one pass.
- XSharp. X3KangarooDrill.Launch has a head and optional companion. Its retained descriptor handling covers +$30 separately. A reused subtype wrapping into another allocating head would require additional pool history. The first stale byte is a test input. Establish whether ordinary play can build that history before inferring a visible mismatch.

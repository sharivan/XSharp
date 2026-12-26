# X3 — Wall Cancer drop roll, centered effect and four orientation draws

$07:AFBA (headerless file offset $03AFBA). The $0E enemy increments its retirement substate twice before emitting anything. $07:AFE1 (file $03AFE1) rolls row ten, requests a centered explosion and repeats command $23. $07:AFBA then attempts four shatter pieces. Its four random orientation draws occur even if the center consumed the last slot. The following visit retires the owner and can clear one byte through its linked placement. D is the Wall Cancer record in $0D18..$1098, DBR=$06, binary M8/X8.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Enemy D | +$02 | 1 | Zero permits both increments. A later nonzero visit releases the body. | `07:AD6F`, `07:AD73`, `07:AFE3`, `07:AD7C` |
| Enemy D | +$0A | 1 | ID $0E selects the four-byte row. | `02:D97E`, `02:D980`, `02:D986` |
| Enemy D | +$12 | 1 | Priority inherited by each successful fragment. | `07:AFBD`, `02:D98C`, `02:D98E` |
| Page zero | $0001 | 1 | The $2D write is replaced with random bits seven and six. | `07:AFC4`, `02:D995`, `02:D997` |
| Page zero | $0002 | 2 | Column word before the allocator reuses the same scratch. | `02:D97B`, `02:D986` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:AD76` | `E1 AF` | `07` | `07:AFE1` | `07:AD75` | Roll and center. |
| `07:AD79` | `BA AF` | `07` | `07:AFBA` | `07:AD78` | Shatter. |
| `07:AD7D` | `17 D9 02` | encoded | `02:D917` | `07:AD7C` | Release. |
| `07:AFE8` | `E5 D5 04` | encoded | `04:D5E5` | `07:AFE7` | Row ten. |
| `07:AFEC` | `E0 D6 04` | encoded | `04:D6E0` | `07:AFEB` | Common center. |
| `07:AFF2` | `2B 80 01` | encoded | `01:802B` | `07:AFF1` | Explicit command. |
| `02:D992` | `35 BE 04` | encoded | `04:BE35` | `02:D991` | Orientation draw. |
| `04:D5EB` | `35 BE 04` | encoded | `04:BE35` | `04:D5EA` | Pickup draw. |
| `07:AFCA` | `6D D9 02` | encoded | `02:D96D` | `07:AFC9` | Column 0. |
| `07:AFD0` | `6D D9 02` | encoded | `02:D96D` | `07:AFCF` | Column 1. |
| `07:AFD6` | `6D D9 02` | encoded | `02:D96D` | `07:AFD5` | Column 2. |
| `07:AFDC` | `6D D9 02` | encoded | `02:D96D` | `07:AFDB` | Column 3. |
| `04:D5FD` | `25 D6` | `04` | `04:D625` | `04:D5FA` | No item. |
| `04:D5FF` | `1A D6` | `04` | `04:D61A` | `04:D5FA` | Small health. |
| `04:D603` | `11 D6` | `04` | `04:D611` | `04:D5FA` | Small ammo. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:A6D7` | `0326D7` | `02:D99A` | 4 | 1 | 1 | 4 | Operand `06:A69F`, first byte index 56. The four Wall Cancer selectors. |
| `06:B4C3` | `0334C3` | `04:D5F0` | 4 | 1 | 1 | 4 | Operand `06:B473`, first byte index 80. Only the reachable prefix of row ten. The first four weights already sum to 256. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:AD6F

Defeat entry.

```asm
; Source    M   X   Instruction       Interpretation
07:AD6F   8   8   LDA $02
07:AD71   8   8   BNE $07:AD7C      ; A nonzero substate goes to release with no new rewards.
07:AD73   8   8   INC $02           ; First increment before entering the reward procedure.
07:AD75   8   8   JSR $AFE1
07:AD78   8   8   JSR $AFBA         ; The center has already had its opportunity to reserve one of the forty effect records.
07:AD7B   8   8   RTS
```

### 07:AD7C

Later visit.

```asm
; Source    M   X   Instruction       Interpretation
07:AD7C   8   8   JSL $02D917       ; $02:D917 conditionally clears one byte through +$0C, then clears the local header, action and marker words.
```

### 07:AD80

Return after release.

```asm
; Source    M   X   Instruction       Interpretation
07:AD80   8  16   RTS               ; The release helper returns with narrow A and wide indexes.
```

### 07:AFE1

Reward and center.

```asm
; Source    M   X   Instruction       Interpretation
07:AFE1   8   8   SEP #$30
07:AFE3   8   8   INC $02           ; Second increment. The ordinary path enters the roll with +$02 already two.
07:AFE5   8   8   LDA #$0A
07:AFE7   8   8   JSL $04D5E5       ; One draw. Row $0A has 190 empty results, 33 small health and 33 small ammo. A full item pool still permits the next calls.
07:AFEB   8   8   JSL $04D6E0       ; The common helper first invokes $01:8000 with command $23, then attempts the centered effect.
07:AFEF   8   8   LDA #$23
07:AFF1   8   8   JSL $01802B       ; The explicit second request enters $01:802B. No dependency on the effect allocation result.
07:AFF5   8   8   RTS
```

### 07:AFBA

Four independent orientation requests.

```asm
; Source    M   X   Instruction       Interpretation
07:AFBA   8   8   PHP
07:AFBB   8   8   SEP #$20
07:AFBD   8   8   LDA $12
07:AFBF   8   8   STA $0000         ; The shared helper reloads priority from the same body on every call.
07:AFC2   8   8   LDA #$2D
07:AFC4   8   8   STA $0001         ; This seed byte is overwritten by the first orientation draw before being used by the direct fragment allocator.
07:AFC7   8   8   LDA #$00
07:AFC9   8   8   JSL $02D96D       ; Input columns zero, one, two and three resolve to selectors $09, $0D, $10 and $0C.
07:AFCD   8   8   LDA #$01
07:AFCF   8   8   JSL $02D96D
07:AFD3   8   8   LDA #$02
07:AFD5   8   8   JSL $02D96D
07:AFD9   8   8   LDA #$03
07:AFDB   8   8   JSL $02D96D       ; Always attempt the fourth piece.
07:AFDF   8   8   PLP               ; Restore P including the entry carry, independently of final allocation success.
```

### 07:AFE0

Return.

```asm
; Source    M   X   Instruction       Interpretation
07:AFE0   8   8   RTS               ; M8/X8 and caller D and DBR. A and indexes are scratch.
```

### 02:D96D

Wall Cancer specialization of the shared fragment lookup.

```asm
; Source    M   X   Instruction       Interpretation
02:D96D   8   8   PHP
02:D96E   8   8   REP #$30
02:D970  16  16   TAX
02:D971  16  16   AND #$0080
02:D974  16  16   STA $0004         ; All four requests supply a zero high subtype bit.
02:D977  16  16   TXA
02:D978  16  16   AND #$0003
02:D97B  16  16   STA $0002
02:D97E  16  16   LDA $0A
02:D980  16  16   AND #$00FF
02:D983  16  16   ASL A
02:D984  16  16   ASL A
02:D985  16  16   CLC
02:D986  16  16   ADC $0002         ; Form four times $0E plus the low two column bits.
02:D989  16  16   TAX
02:D98A  16  16   SEP #$20
02:D98C   8  16   LDA $12
02:D98E   8  16   STA $0000
02:D991   8  16   JSL $04BE35       ; Consume a random byte before testing either the table result or slot availability.
02:D995   8  16   AND #$C0
02:D997   8  16   STA $0001         ; Save only the two high bits for XOR with +$11.
02:D99A   8  16   LDA $06A69F,X     ; The long table operand plus $38 selects $06:A6D7..A6DA. All four bytes reach the branch to $D9A3.
02:D99E   8  16   BPL $02:D9A3
02:D9A0   8  16   PLP
```

### 02:D9A3

Valid selector.

```asm
; Source    M   X   Instruction       Interpretation
02:D9A3   8  16   ORA $0004
02:D9A6   8  16   BRA $02:D9C1      ; Join the existing $D9C1 direct reservation after its PHP. That path restores the status saved at $D96D and then reports success in carry.
```

### 04:D5E5

Reward row selection.

```asm
; Source    M   X   Instruction       Interpretation
04:D5E5   8   8   ASL A
04:D5E6   8   8   ASL A
04:D5E7   8   8   ASL A
04:D5E8   8   8   DEC A             ; First index is row times eight minus one.
04:D5E9   8   8   TAX
04:D5EA   8   8   JSL $04BE35
04:D5EE   8   8   INX
04:D5EF   8   8   SEC
04:D5F0   8   8   SBC $B473,X       ; Stop on the first subtraction with borrow. Row ten reaches indices $50, $51, $52 and $53. Its zero weight for index $52 cannot select that column.
04:D5F3   8   8   BCS $04:D5EE
04:D5F5   8   8   TXA
04:D5F6   8   8   AND #$07
04:D5F8   8   8   ASL A
04:D5F9   8   8   TAX
04:D5FA   8   8   JMP ($D5FD,X)     ; Use a near pointer indexed by twice the consumed column. The common reward review lists the item builders.
```

## Sources

- `docs/parity/native-code/x3/x3-actor-wall-cancer.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-07cb3f.md`
- `docs/parity/native-code/x3/x3-shared-07caac.md`
- `docs/parity/native-code/x3/x3-actor-hamma-hamma.md`
- `docs/parity/native-code/x3/x3-pool-f527-02.md`
- `XSharp.Enemies.X3/Enemies/Functional/WallCancer.cs`
- `XSharp.Enemies.X3/Enemies/Functional/X3WeaponDrops.cs`
- `XSharp.Enemies.X3/Enemies/Functional/X3ShatterPiece.cs`

## Open questions

- Regression. Check roll boundaries 189, 190, 222 and 223 with available and blocked item records, then force zero to five free small slots. Seed $1273 reaches $829A after the drop and four orientation draws. Only the first later small-pool pass draws the two velocities per admitted fragment.
- WallCancer.EmitDefeat orders the roll, explosion, repeated command and random pieces consistently with these sites. For normal assembly $24, masked image values 18, 22, 25 and 21 match WallCancerFragment.Emit. X3WeaponDrops.Roll also uses the same three reachable weight intervals.
- The command calls are observed separately at the CPU boundary. Compare the host creation and spawn order with the native division between orientation and velocity draws before assuming later random states match.

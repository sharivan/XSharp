# X3 — Gravity Well fragment requests, RNG order and velocity assignment

$02:DC4D (headerless file offset $015C4D). Continue the milestone calls from $02:DC37 and $02:DCBA. A captured enemy tries two fragments during a complete response. A projectile takes an earlier exit. The enemy path consumes a draw before checking either the actor’s fragment table or available capacity. Only a successful allocation recomputes the direction and installs the fragment velocity.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| WRAM | $0008 | 2 | Selector written by the capture phase. The high bit is added to A here. | `02:DC57`, `02:DC5A` |
| WRAM | $0002 | 2 | First free address on allocator success. Saved before aiming. | `02:DC64`, `02:DC67`, `02:DC6B` |
| Small effect Y, stride $20 | +$1A | 6 | Two signed 8.8 components and two zero acceleration bytes. | `02:DC71`, `02:DC79`, `02:DC7F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `02:DC5D` | `6D D9 02` | encoded | `02:D96D` | `02:DC5C` | Randomize attributes, select a part and allocate. |
| `02:DC69` | `5C DD` | `02` | `02:DD5C` | `02:DC68` | Recompute the field direction using the body coordinates. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:E10E` | `03610E` | `02:DC6C`, `02:DC74` | 32 | 4 | 2 + 2 | 128 | Signed component pairs. An axial direction gives ±768 subpixels after doubling. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 02:DC4D

Filter by pool before asking the existing fragment allocator.

```asm
; Source    M   X   Instruction       Interpretation
02:DC4D   8   8   REP #$20          ; Shake and lift enter M8/X8. Pull enters M16/X16. The width-independent REP widens A on both paths. DBR $06 and D = target.
02:DC4F  16   8   TDC
02:DC50  16   8   CMP #$1318        ; TDC gives the absolute slot base. For the captured pools the sign of D − $1318 distinguishes enemies from projectiles.
02:DC53  16   8   BPL $02:DC82      ; Projectiles at $1318 and above take RTS before the draw.
02:DC55  16   8   SEP #$20
02:DC57   8   8   LDA $0008         ; Low two bits select part one or two. The caller chooses the order.
02:DC5A   8   8   ORA #$80          ; Retain bit seven on the output subtype when the table supplies a part.
02:DC5C   8   8   JSL $02D96D       ; $02:D96D draws at $02:D991 before $06:A69F + 4 × ID + index. Negative values stop. Otherwise $02:D859 scans 40 slots of 32 bytes at $1818.
02:DC60   8   8   BCS $02:DC82      ; Carry set means no allocation. A is byte-sized here. The two callers each restore the widths they require.
```

### 02:DC62

Assign the spawned type $2B slot a constant velocity.

```asm
; Source    M   X   Instruction       Interpretation
02:DC62   8   8   REP #$30
02:DC64  16  16   LDX $0002         ; Allocator left the new small-slot address in $0002.
02:DC67  16  16   PHX               ; Save that address while the direction helper reuses scratch.
02:DC68  16  16   JSR $DD5C         ; X becomes the four-byte displacement for the direction from actor to field.
02:DC6B  16  16   PLY               ; Restore the destination in Y.
02:DC6C  16  16   LDA $06E10E,X     ; Double both signed components of the first direction table.
02:DC70  16  16   ASL A
02:DC71  16  16   STA $001A,Y       ; Fragment +$1A is horizontal velocity, without changing the captured actor’s stored velocity.
02:DC74  16  16   LDA $06E110,X
02:DC78  16  16   ASL A
02:DC79  16  16   STA $001C,Y       ; Fragment +$1C is positive upward.
02:DC7C  16  16   LDA #$0000
02:DC7F  16  16   STA $001E,Y       ; Clear both acceleration bytes.
02:DC82  16  16   RTS               ; Success returns wide A and indexes with Z set. The failure and projectile paths join at this RTS with their own widths.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-service-02df64.md`
- `docs/parity/native-code/x3/x3-actor-blady.md`
- `docs/parity/native-code/x3/x3-actor-tombort.md`
- `docs/parity/native-code/x3/x3-actor-wall-cancer.md`
- `docs/parity/native-code/x3/x3-actor-helit.md`
- `XSharp/Engine/Players/X3GravityReaction.cs`
- `XSharp/Engine/Entities/Enemies/EnemyGravityWell.cs`
- `XSharp/Engine/Players/X3GravityWellData.g.cs`
- `EnemyExtractor/PlayerWeaponExtractor.GravityWell.cs`
- `XSharp.Tests/GravityWellReceiverTests.cs`
- `docs/parity/native-code/x3/x3-actor-hamma-hamma.md`
- `docs/parity/native-code/x3/x3-shared-07afba.md`
- `XSharp/Engine/RNG.cs`
- `XSharp.Enemies.X3/Enemies/Functional/Blady.cs`

## Open questions

- Regression. test_x3_gravity_reactions checks order and allocation. Pull calls after movement at t38 and t46 with indices two then one. Shake and lift call before movement at t8 and t16 with indices one then two. ID $03 produces $88 twice. ID $0E produces $8D and $90. IDs $06 and $1F take the negative-entry exit. A prefilled pool suppresses the effect but still consumes the draw.
- The isolated CPU cases seed $09D6 with $5678 and obtain $037B then $0A85 without other consumers. XSharp’s managed receiver in docs/parity/native-gravity-reactions makes no corresponding requests or draws. Separate engine death effects, global clocks and rendering are excluded. No shared seed claim is made for a full level.

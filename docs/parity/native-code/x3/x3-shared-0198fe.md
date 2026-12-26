# X3 — Parasitic Bomb rolling carrier gravity and collision precedence

$01:98FE (headerless file offset $0098FE). Continuation of reaction $06 via $01:98E7. D is the weapon slot, DBR $06, M8 and X16. The caller borrows the captive rectangle if its high byte is negative and decrements +$37. Zero jumps directly to termination. This nonzero branch applies gravity and collision. Side contact wins over floor correction and bypasses restoration of the weapon rectangle.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Carrier D | +$1C | 2 | Vertical speed in signed 8.8, positive upward. | `01:9902`, `01:9914`, `01:9916` |
| Carrier D | +$1E | 1 | Gravity of 32 subpixels per update squared. | `01:9900`, `01:9902` |
| Carrier D | +$20 | 2 | Working hit rectangle. The early side exit bypasses restoration. | `01:9906`, `01:991A`, `01:991E` |
| Carrier D | +$2B | 1 | Side bits $03 checked before floor bit $04. | `01:990A`, `01:990C`, `01:9910` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:9903` | `F8 D6 02` | encoded | `02:D6F8` | `01:9902` | Acceleration before movement. |
| `01:9907` | `F7 C0 04` | encoded | `04:C0F7` | `01:9906` | Terrain and contact flags. |
| `01:9921` | `4A B9 04` | encoded | `04:B94A` | `01:9920` | Animation on continuing visits. |
| `01:9925` | `9C 97` | `01` | `01:979C` | `01:9924` | Common area tail. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:98FE

Apply acceleration, integrate and check the sides

```asm
; Source    M   X   Instruction       Interpretation
01:98FE   8  16   LDA #$20          ; Wrap completion cleared both acceleration bytes. Write $20 to vertical acceleration only.
01:9900   8  16   STA $1E
01:9902   8  16   JSL $02D6F8       ; Subtract unsigned +$1E from upward speed and +$1F from horizontal speed before the shared position step.
01:9906   8  16   JSL $04C0F7       ; Use the rectangle selected by the caller for terrain response.
01:990A   8  16   LDA $2B
01:990C   8  16   BIT #$03          ; Any low pair bit takes $98FB then $99EF, even when the floor bit is set.
01:990E   8  16   BNE $01:98FB
```

### 01:9910

Floor only clears both speed bytes

```asm
; Source    M   X   Instruction       Interpretation
01:9910   8  16   BIT #$04          ; +2B bit two indicates support.
01:9912   8  16   BEQ $01:9918
01:9914   8  16   STZ $1C           ; Ground contact clears vertical velocity. No support leaves the post-gravity vertical speed in place.
01:9916   8  16   STZ $1D
```

### 01:9918

Restore the weapon shape and check the area

```asm
; Source    M   X   Instruction       Interpretation
01:9918   8  16   LDA #$2F          ; Restore the carrier rectangle $B92F before pose advancement.
01:991A   8  16   STA $20
01:991C   8  16   LDA #$B9
01:991E   8  16   STA $21
01:9920   8  16   JSL $04B94A       ; Only the surviving branch reaches the animation call.
01:9924   8  16   JMP $979C         ; $979C sets both widths eight. An already clear +$0E goes to $97A2. Otherwise $02:D636 can clear +$0E for next visit.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-pool-f8a4-02.md`
- `docs/parity/native-code/x3/x3-actor-blady.md`
- `XSharp/Engine/Entities/Weapons/X3ParasiticBombWeapon.cs`
- `XSharp/Engine/NativeParasiticBomb.cs`
- `XSharp.Tests/ParasiticBombTests.cs`

## Open questions

- Regression. test_x3_weapon_pool_gaps uses the stage $03 first Blady placement (3184,2384), original terrain, a fixed centered camera and an injected weapon overlap. It executes attachment and wrap. With VX +768 subpixels the first carry visit reaches (3186,2386), contact $05, timer 239, VY $FFE0 and mode $0A with shape $BC9E. VX −768 gives (3181,2386), contact $04, VY zero and shape $B92F. $02:D636 clears visibility on visit 54. Visit 55 still steps to (3019,2418) before $97A4 changes mode.
- Synthetic controls raise the starting point by 54 pixels and preload the countdown. One expires before terrain with the borrowed shape intact. Zero wraps to 255 and continues. The probes omit the enemy walker and input route. They establish weapon behavior on this terrain, without proving those exact overlaps during play.
- XSharp at 62966228 uses GetGravity, world collision in DoPhysics and Kill for a zero horizontal velocity or a blocked facing side. Compare rectangle ownership, both side bits, compound contacts and the one-visit visibility handoff with actual player and captive physics. The managed Seek comparison does not measure rolling physics.

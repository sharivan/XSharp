# X3 — Frost Shield muzzle material, windup and upload gate

$01:A6C6 (headerless file offset $00A6C6). Ordinary weapon $0D. The initial main dispatch enters $01:A683. The retained $01:A6AC..A6C4 listing in x3-frost-shield clears local offsets and reads the muzzle material before this continuation. Enter with D at the weapon, DBR $06, M8 and X8. Horizontal speed starts at ±16 subpixels. The material selects the windup script. The independent graphics-residency latch controls how soon the receiver gate opens.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Weapon D | +$1A | 4 | Initial horizontal and upward speeds in signed 8.8. | `01:A6CF`, `01:A6D1` |
| Weapon D | +$20 | 2 | Initial collision record offset in DBR $06. | `01:A6D6` |
| Weapon D | +$30 | 1 | Four-visit gate for a resident image. Cold startup clears the remaining gate on the last request. | `01:A68F`, `01:A6F7` |
| Weapon D | +$31 | 2 | Frame transfer table offset. | `01:A6DB` |
| Weapon D | +$38 | 1 | Signed upload cursor $FF or one, independent of windup timer. | `01:A695`, `01:A6F7` |
| Weapon D | +$39 | 1 | Variant saved from material $0D or $0E at the launch center. | `01:A6E3`, `01:A6E5` |
| Low WRAM | $1F64 | 1 | Resident latch checked independently of variant and incremented only from zero. | `01:A6ED`, `01:A6F2` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:A6A1` | `99 8B 01` | encoded | `01:8B99` | `01:A6A0` | Muzzle helper. |
| `01:A6A7` | `A4 8C 01` | encoded | `01:8CA4` | `01:A6A6` | Signed byte transform. |
| `01:A6CC` | `A4 8C 01` | encoded | `01:8CA4` | `01:A6CB` | Signed word transform. |
| `01:A6EA` | `67 B9 04` | encoded | `04:B967` | `01:A6E9` | First pose. |
| `01:A6FC` | `2F 87 00` | encoded | `00:872F` | `01:A6FB` | Queue Y=$66. |
| `01:A700` | `CB A9` | `01` | `01:A9CB` | `01:A6FF` | Common visibility and previous flags. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:A683

Initialize the newly allocated slot

```asm
; Source    M   X   Instruction       Interpretation
01:A683   8   8   LDA #$02          ; Enter active routine two. The next weapon visit will dispatch $01:A702.
01:A685   8   8   STA $01
01:A687   8   8   LDA #$FF
01:A689   8   8   STA $10
01:A68B   8   8   STZ $18
01:A68D   8   8   LDA #$04          ; Seed the receiver gate with four visits.
01:A68F   8   8   STA $30
01:A691   8   8   STZ $12
01:A693   8   8   LDA #$FF          ; Negative upload cursor suppresses subsequent requests unless $1F64 was zero.
01:A695   8   8   STA $38
01:A697   8   8   LDA $09E9
01:A69A   8   8   AND #$70          ; Copy the middle player attribute bits, retaining horizontal orientation.
01:A69C   8   8   ORA #$06
01:A69E   8   8   STA $11
01:A6A0   8   8   JSL $018B99       ; Resolve the initial muzzle from the player image before material sampling.
01:A6A4   8   8   LDA #$F0
01:A6A6   8   8   JSL $018CA4
01:A6AA   8   8   STA $1F           ; Store −16 for left or +16 for right. The retained code clears +$29 and +$2A before $04:BE4F.
```

### 01:A6C6

Start the selected animation and inspect graphics residency

```asm
; Source    M   X   Instruction       Interpretation
01:A6C6   8   8   REP #$20          ; Both sides of the material branch reconverge here.
01:A6C8  16   8   LDA #$FFF0
01:A6CB  16   8   JSL $018CA4       ; The helper now takes a full word. Bit six of +$11 negates −16 for a rightward launch.
01:A6CF  16   8   STA $1A
01:A6D1  16   8   STZ $1C           ; Vertical speed starts at zero. Neither position is moved by this block.
01:A6D3  16   8   LDA #$B9EA
01:A6D6  16   8   STA $20           ; Initial rectangle $06:B9EA. The later flight pointer depends on the material.
01:A6D8  16   8   LDA #$E485
01:A6DB  16   8   STA $31           ; Transfer directory offset $E485 in bank $05.
01:A6DD  16   8   SEP #$20
01:A6DF   8   8   LDA #$10
01:A6E1   8   8   STA $16
01:A6E3   8   8   LDA $39
01:A6E5   8   8   ASL A             ; Select zero for dry startup and two for either wet material.
01:A6E6   8   8   CLC
01:A6E7   8   8   ADC #$00
01:A6E9   8   8   JSL $04B967
01:A6ED   8   8   LDA $1F64         ; Any nonzero byte skips the first request and retains +$38=$FF.
01:A6F0   8   8   BNE $01:A6FF
```

### 01:A6F2

Cold request and common exit

```asm
; Source    M   X   Instruction       Interpretation
01:A6F2   8   8   INC $1F64         ; Latch immediately on request. The producer does not wait for VRAM completion.
01:A6F5   8   8   LDA #$01
01:A6F7   8   8   STA $38           ; Cursor one means Y=$64 then $62 on the next two active visits.
01:A6F9   8   8   LDY #$66          ; Y is already the byte displacement within the $06:97AD directory.
01:A6FB   8   8   JSL $00872F
01:A6FF   8   8   JMP $A9CB         ; $A9CB checks the area and retains animation flags for later cue changes.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-frost-shield.md`
- `docs/parity/native-code/x3/x3-service-018ca4.md`
- `docs/parity/native-code/x3/x3-service-00872f.md`
- `docs/parity/native-code/x3/x3-shared-01bad9.md`
- `XSharp/Engine/Entities/Weapons/X3FrostShieldWeapon.cs`
- `XSharp/Engine/Players/X3FrostShieldControl.cs`
- `XSharp.Tests/X3FrostShieldTests.cs`

## Open questions

- Regression. test_x3_bank01_successors uses a supplied player position on the original stage $04 foreground and a Shot edge. Left launches at X=2667. Y=959 returns material zero, selector zero and script $8B2F. Y=960 and 976 give $0E and $0D, selector two and $8BB4. With the weapon walker alone the first flight phase is visit 70 or 72 respectively. The cap is −1024 or −768 and the selected shape is $B9F4 or $B9FE.
- At Y=960, holding Right on the press places the muzzle at X=2695 in material $3B. Recoil phase $0C starts on the next visit before horizontal displacement. The cold transfer descriptors request $400, $300 and $100 bytes at VRAM word offsets $6300, $6500 and $6700. The gate follows 4,3,0. With a supplied resident byte of one or $FF these requests disappear and the gate goes 4,3,2,1,0.
- X3FrostShieldControl.Begin and Step implement the observed material selection and upload countdown. Verify XSharp world-to-material lookup at the boundary and the residency lifetime between separate shots. The placement control fixes the camera and omits room scripts, DMA completion and rendering. The older second-contact question is independent of this startup test.

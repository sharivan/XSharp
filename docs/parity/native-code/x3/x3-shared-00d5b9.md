# X3 — Pause tilemap capture and the matching reverse transfer request

$00:D5B9 (headerless file offset $0055B9). The opening helper captures VRAM before the pause screen is built. It programs channel zero for $1000 bytes from VRAM word $5800 through the read pair $2139/$213A into $7F:A400. The close helper at $00:D5F7 reverses direction over the same span using the write pair at $2118. These are CPU-side transfer requests only. The menu caller has selected D zero, M8/X8 and the normal I/O mirror through DBR=$06.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $00C3 | 1 | Read for both interrupt writes. No read of the old hardware register is needed. | `04:DA6B`, `04:DA74` |
| Low WRAM | $00B4 | 1 | Forced-blank shadow, then zero. | `00:CB8B`, `00:CB95`, `00:CC9B` |
| I/O mirror | $4300 | 7 | Control, port, A-bus destination low/high/bank and transfer length. | `00:D5C7`, `00:D5CC`, `00:D5D1`, `00:D5D9`, `00:D5DF` |
| I/O mirror | $2116 | 2 | Initial VRAM word address for the read. | `00:D5E5` |
| I/O mirror | $213A | 1 | Single pre-transfer high-port read. | `00:D5EA` |
| WRAM bank $7F | $A400 | 4096 | Intended capture area reused on close. | `00:D5CC`, `00:D5D9`, `00:D5DF`, `00:D5EF`, `00:CC98` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:CB8E` | `B9 D5` | `00` | `00:D5B9` | `00:CB8D` | Capture. |
| `00:D5BA` | `74 DA 04` | encoded | `04:DA74` | `00:D5B9` | Mask. |
| `00:D5F3` | `6B DA 04` | encoded | `04:DA6B` | `00:D5F2` | Enable. |
| `00:CC99` | `F7 D5` | `00` | `00:D5F7` | `00:CC98` | Matching writeback. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:CB7B

Existing opening setup.

```asm
; Source    M   X   Instruction       Interpretation
00:CB7B   8   8   PHB
00:CB7C   8   8   PHD
00:CB7D   8   8   PHP
00:CB7E   8   8   REP #$20
00:CB80  16   8   LDA #$0000
00:CB83  16   8   TCD               ; Select direct page zero while keeping the menu D on the stack.
00:CB84  16   8   SEP #$20
00:CB86   8   8   LDA #$80
00:CB88   8   8   STA $2100         ; Request forced blank.
00:CB8B   8   8   STA $B4           ; Set the shadow too, unlike the later close path.
00:CB8D   8   8   JSR $D5B9         ; Save the tilemap before loading pause data.
00:CB90   8   8   LDA #$07
00:CB92   8   8   TSB $00A3         ; Set low three request bits without clearing other bits.
00:CB95   8   8   STZ $B4           ; Clear brightness shadow, then yield.
00:CB97   8   8   JSR $8162
```

### 00:D5B9

Channel-zero capture.

```asm
; Source    M   X   Instruction       Interpretation
00:D5B9   8   8   JSL $04DA74       ; Mask interrupt enable to shadow bit zero.
00:D5BD   8   8   STZ $420C         ; Disable all HDMA channels locally.
00:D5C0   8   8   LDA #$80
00:D5C2   8   8   STA $2115         ; VMAIN=$80.
00:D5C5   8   8   LDA #$39
00:D5C7   8   8   STA $4301         ; B-bus base $39 selects $2139 and $213A.
00:D5CA   8   8   LDA #$7F
00:D5CC   8   8   STA $4304         ; A-bus bank $7F.
00:D5CF   8   8   LDA #$81
00:D5D1   8   8   STA $4300         ; Bit seven selects B-to-A, mode one alternates the two read registers.
00:D5D4   8   8   REP #$20
00:D5D6  16   8   LDA #$A400
00:D5D9  16   8   STA $4302         ; Destination offset $A400.
00:D5DC  16   8   LDA #$1000
00:D5DF  16   8   STA $4305         ; Transfer $1000 bytes.
00:D5E2  16   8   LDA #$5800
00:D5E5  16   8   STA $2116         ; VMADD=$5800, a word address.
00:D5E8  16   8   SEP #$20
00:D5EA   8   8   LDA $213A         ; Read $213A once before the trigger. The next LDA discards the returned byte.
00:D5ED   8   8   LDA #$01
00:D5EF   8   8   STA $420B         ; Request channel zero only.
00:D5F2   8   8   JSL $04DA6B       ; Write shadow OR $80, without restoring HDMA locally.
00:D5F6   8   8   RTS               ; A low is the enabled control value, B=$58, N set and Z clear. C/V, indexes, D and DBR preserved.
```

### 00:CC93

Existing restore point.

```asm
; Source    M   X   Instruction       Interpretation
00:CC93   8   8   LDA #$80
00:CC95   8   8   STA $2100
00:CC98   8   8   JSR $D5F7         ; The inverse routine at $D5F7 changes B-bus base to $18 and channel mode to $01. It does not read $213A.
00:CC9B   8   8   STZ $00B4
```

### 04:DA6B

Enable helper.

```asm
; Source    M   X   Instruction       Interpretation
04:DA6B   8   8   LDA $00C3
04:DA6E   8   8   ORA #$80
04:DA70   8   8   STA $4200         ; Set bit seven even if it was clear in the shadow.
04:DA73   8   8   RTL
```

### 04:DA74

Mask helper.

```asm
; Source    M   X   Instruction       Interpretation
04:DA74   8   8   LDA $00C3
04:DA77   8   8   AND #$01
04:DA79   8   8   STA $4200         ; Use only bit zero.
04:DA7C   8   8   RTL
```

## Sources

- `docs/parity/native-code/x3/x3-shared-00d415.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-00cc88.md`
- `XSharp/Engine/NativePauseMenu.cs`
- `XSharpShared/Engine/Menus/X3PauseMenuRaster.cs`

## Open questions

- Regression. Seed five shadow values, require an explicit $213A response for the capture and compare every port write against the restore request. Verify matching length, A-bus range and VRAM word origin, opposite directions and distinct port pairs.
- X3PauseMenuRaster.Begin clears its private composition buffer and Draw restores elements from the package. NativePauseMenu retains a video snapshot for managed state. This test checks the native live tilemap transaction independently of that presentation model. VRAM read buffering, exact payload and timing around HDMA still require console measurements.

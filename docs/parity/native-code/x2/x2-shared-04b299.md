# X2 — Magna Centipede throw allocation and first displacement within the actor pass

Entry `$04:B299` at file offset `$023299` in the unheadered image. X2 USA, DBR=$06, binary arithmetic and M8/X8 at dispatch. D selects the type 3 ID $34 body or its indicated companion. Role three uses the same player-integer initializer as the pull. The throw falls directly through to the movement gate, including on the first dispatch. The ordinary release and integration paths are documented at x2-shared-04b538. The slot order determines whether that gate sees the current or the following scan.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $34 role 3 | +$01 | 1 | Lifetime two moves, four retires the slot. | `04:B28E`, `04:B29B` |
| Type 3 ID $34 role 3 | +$0C | 2 | Back pointer to the body. | `04:B72F` |
| Type 3 ID $34 role 3 | +$11 | 1 | Orientation captured on the request and tested in a word starting at +$10. | `04:B729`, `04:B2A9` |
| Type 3 ID $34 role 3 | +$1A | 4 | Two signed Q8 velocities. X is plus or minus 1024, upward initially zero. | `04:B2B0`, `04:B2B2` |
| Type 3 ID $34 role 3 | +$1E | 2 | Gravity 64 and no horizontal acceleration. | `04:B2B7` |
| Type 3 ID $34 role 3 | +$33 | 1 | Countdown initialized to sixty. A clear first contact spends the first tick on the initialization visit. | `04:B29F`, `04:B2C2` |
| Low WRAM | $0A03 | 1 | Player contacts. Low three bits gate movement, ceiling bit three alone does not release. | `04:B2BB` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:B293` | `99 B2` | `04` | `04:B299` | `04:B290` | Throw role lifetime offset $00. |
| `04:B295` | `BB B2` | `04` | `04:B2BB` | `04:B290` | Throw role lifetime offset $02. |
| `04:B297` | `CE B1` | `04` | `04:B1CE` | `04:B290` | Throw role lifetime offset $04. |
| `04:B0C0` | `14 B7` | `04` | `04:B714` | `04:B0BF` | Reserve the new throw before advancing. |
| `04:B0C3` | `94 B3` | `04` | `04:B394` | `04:B0C2` | Load the following marker. |
| `04:B0C6` | `20 B6` | `04` | `04:B620` | `04:B0C5` | Perform any remaining grip write after allocation. |
| `04:B715` | `E5 DA 00` | encoded | `00:DAE5` | `04:B714` | Return with the free slot in X16 and Z set on success. |
| `04:B2A4` | `35 B7` | `04` | `04:B735` | `04:B2A3` | Copy the player integer words in A16. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:B0BB

Existing body cue before advancing the script.

```asm
; Source    M   X   Instruction       Interpretation
04:B0BB   8   8   BIT $0F           ; Read the current marker.
04:B0BD   8   8   BVC $04:B0C2      ; Bit six gates the role allocation.
04:B0BF   8   8   JSR $B714         ; Reserve the new throw before advancing.
04:B0C2   8   8   JSR $B394         ; Load the following marker.
04:B0C5   8   8   JMP $B620         ; Perform any remaining grip write after allocation.
```

### 04:B714

Role-three allocation.

```asm
; Source    M   X   Instruction       Interpretation
04:B714   8   8   JSL $00DAE5       ; Return with the free slot in X16 and Z set on success.
```

### 04:B718

Record initialization by the body.

```asm
; Source    M   X   Instruction       Interpretation
04:B718   8  16   BNE $04:B732      ; Failure skips the new record.
04:B71A   8  16   INC $0000,X       ; Set occupancy.
04:B71D   8  16   LDA #$34
04:B71F   8  16   STA $000A,X       ; Assign ID $34.
04:B722   8  16   LDA #$03
04:B724   8  16   STA $000B,X       ; Request role three.
04:B727   8  16   LDA $33
04:B729   8  16   STA $0011,X       ; Copy orientation into the role attribute byte.
04:B72C   8  16   REP #$20
04:B72E  16  16   TDC
04:B72F  16  16   STA $000C,X       ; Install a back pointer to the body.
04:B732  16  16   SEP #$30          ; Restore A8/X8 regardless of success.
04:B734   8   8   RTS
```

### 04:B28E

Existing role-three dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:B28E   8   8   LDX $01           ; Read lifetime.
04:B290   8   8   JMP ($B293,X)     ; Dispatch to initialization, movement or cleanup.
```

### 04:B299

Initialize and enter the existing movement gate immediately.

```asm
; Source    M   X   Instruction       Interpretation
04:B299   8   8   LDA #$02
04:B29B   8   8   STA $01           ; Set lifetime two.
04:B29D   8   8   LDA #$3C
04:B29F   8   8   STA $33           ; Load sixty.
04:B2A1   8   8   REP #$20
04:B2A3  16   8   JSR $B735         ; Copy the player integer words in A16.
04:B2A6  16   8   LDA #$FC00
04:B2A9  16   8   BIT $10           ; Word BIT reads the facing flag from role +$11.
04:B2AB  16   8   BVC $04:B2B0      ; Clear V chooses left.
04:B2AD  16   8   LDA #$0400        ; Right-facing uses +1024.
04:B2B0  16   8   STA $1A
04:B2B2  16   8   STZ $1C           ; Initialize upward velocity to zero.
04:B2B4  16   8   LDA #$0040
04:B2B7  16   8   STA $1E           ; Gravity 64 and horizontal acceleration zero.
04:B2B9  16   8   SEP #$20          ; Restore byte mode and fall through.
04:B2BB   8   8   LDA $0A03         ; Read the current player contacts, including on this initialization.
04:B2BE   8   8   AND #$07
04:B2C0   8   8   BNE $04:B2C6      ; A side or floor hit enters release before decrementing.
04:B2C2   8   8   DEC $33           ; Spend the first count now if clear.
04:B2C4   8   8   BNE $04:B2DC      ; Nonzero admits the existing movement path.
```

## Sources

- `docs/parity/native-code/x2/x2-magna-centipede.md`
- `docs/parity/native-code/x2/x2-shared-04b538.md`
- `docs/parity/native-code/x2/x2-service-08dc3c.md`
- `docs/bosses/review/magna-centipede/Capture.md`
- `docs/bosses/review/magna-centipede/Timing.md`
- `XSharp.Bosses.X2/MagnaCentipedeCapture.cs`
- `XSharp.Bosses.X2/Controllers/MagnaCentipedeCaptureControl.cs`
- `XSharp.Bosses.X2/Controllers/MagnaCentipedeControl.cs`
- `XSharp.Bosses.X2/Controllers/MagnaCentipedeAnimation.cs`
- `XSharp.Tests/X2MagnaCentipedeCaptureTests.cs`
- `XSharp.Tests/X2MagnaCentipedeControlTests.cs`
- `tools/parity/test_x2_bank04_pull.py`

## Open questions

- Run capture_samples from stage 5 with player HP 16 and body HP 32. The body starts Grab at (7616,1467) on visit zero. Player position is (7636,1424) with no keys. An isolated Cx4 result (1024,0) puts the player at the target and both distance replies are zero. Count only type-three scans with the queues reset. At 235 the marker $46 has placed the player at (7614,1433). At 236 the body requests a throw, advances to marker $10 and leaves the player coordinates for the role to read.
- With body $0D18, tail $0D58 and reusable role $0D98, the same scan moves the helper to (7610,1433.25) with 59 remaining. Player X becomes 7610 and integer Y remains 1433. After n moving visits the helper has Y=1433×256+32n(n+1) subpixels. Without any player collision pass there are 59 such visits. At 295 the actor clears the low capture bit and requests $88. Reversing to helper $0D18 and body $0D58 delays movement and release to 237 and 296. The earlier role-two reply still produced capture at 91 because it ran before the body that visit.
- With player contact bit two supplied at 236, the later helper requests $88 before moving or decrementing. The count remains sixty. With residual helper fractions $AB and $CC, the first downward quarter pixel instead carries integer Y by one when movement is admitted. A full actor pool at $04:B714 leaves capture flags $81 and the detached marker $10 without a new role or immediate release. No indefinite wait is inferred.
- MagnaCentipedeCapture.Handle calls BeginThrow after its Throwing branch. BeginThrow stores sixty and the host cannot advance the new throw until a later update. Compare X=7614 and remaining sixty at the request against the later native slot control. These are scheduler and publication differences. The experiment deliberately omits real player motion, collision responses and a full Cx4 device. It gives no physical endpoint for a live throw.

# X2 — Pararoid R5 contact-only terrain entry and stationary bypass

Entry `$08:CD4D` at file offset `$044D4D` in the unheadered image. The long entry called by $01:B863 is distinct from $08:CD5E. It saves P and D, widens A and both indexes, moves the actor base to X, switches to D=0 and sets the restore word $14 to one. It jumps past the null-descriptor guard and past the ordinary zero initialization. The shared passes clear +$2B while retaining +$2C, check horizontal movement first and select vertical movement from current versus previous integer Y. Equal Y with zero vertical speed skips the floor fallback when $14 is nonzero. The correction paths use $08:CEA8 to restore saved integer coordinates. Caller D, DBR=$06 and P return intact. The Pararoid caller uses byte registers and consumes the low contact nibble.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor at D | +$3A | 1 | Collision phase. One bypasses the probe. Clear movement increments this byte. | `01:B85E`, `01:B86E` |
| Actor at X | +$2B | 2 | Low byte reset before the two tests. The adjacent byte survives. | `08:CD6E`, `08:CD73` |
| Actor at D | +$2B | 1 | Low contact nibble consumed after D is restored. | `01:B867`, `01:B869` |
| Low WRAM | $0014 | 2 | Coordinate restore and stationary-mode selector. | `08:CD5A`, `08:CD7E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:B864` | `4D CD 08` | encoded | `08:CD4D` | `01:B863` | Use the noncommitting terrain entry. |
| `08:CD76` | `4C CE` | `08` | `08:CE4C` | `08:CD75` | Compare current and prior X before selecting a wall probe. |
| `08:CD79` | `8D CD` | `08` | `08:CD8D` | `08:CD78` | Choose the floor, ceiling or stationary return from Y and speed. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:B85E

Suppression test from the existing Pararoid review.

```asm
; Source    M   X   Instruction       Interpretation
01:B85E   8   8   LDA $3A
01:B860   8   8   DEC A             ; Decrement only A. Phase one therefore skips the probe.
01:B861   8   8   BEQ $01:B86D
01:B863   8   8   JSL $08CD4D       ; Use the noncommitting terrain entry.
01:B867   8   8   LDA $2B
01:B869   8   8   AND #$0F          ; Keep only the low four contact bits.
01:B86B   8   8   BEQ $01:B86E
01:B86D   8   8   RTS               ; Return nonzero for contact, zero for the phase-one bypass.
```

### 01:B86E

No contact.

```asm
; Source    M   X   Instruction       Interpretation
01:B86E   8   8   INC $3A           ; Advance the phase as a byte.
01:B870   8   8   LDA #$00          ; Return zero to permit movement.
01:B872   8   8   RTS
```

### 08:CD4D

Alternate terrain entry.

```asm
; Source    M   X   Instruction       Interpretation
08:CD4D   8   8   PHP               ; Save the caller status before changing widths.
08:CD4E   8   8   PHD               ; Save actor D.
08:CD4F   8   8   REP #$30
08:CD51  16  16   TDC               ; Keep the original actor base in word X.
08:CD52  16  16   TAX
08:CD53  16  16   LDA #$0000
08:CD56  16  16   TCD               ; Make scratch absolute in bank zero.
08:CD57  16  16   LDA #$0001
08:CD5A  16  16   STA $14           ; Enable coordinate restoration.
08:CD5C  16  16   BRA $08:CD6E      ; Bypass both the ordinary descriptor guard and STZ $14.
```

### 08:CD6E

Shared contact reset and movement passes.

```asm
; Source    M   X   Instruction       Interpretation
08:CD6E  16  16   LDA $2B,X
08:CD70  16  16   AND #$FF00        ; Keep the high contact byte.
08:CD73  16  16   STA $2B,X         ; Clear just the low byte.
08:CD75  16  16   JSR $CE4C         ; Compare current and prior X before selecting a wall probe.
08:CD78  16  16   JSR $CD8D         ; Choose the floor, ceiling or stationary return from Y and speed.
08:CD7B  16  16   PLD               ; Restore actor D.
08:CD7C  16  16   PLP               ; Restore caller flags and register widths.
```

### 08:CD7D

Return with caller widths.

```asm
; Source    M   X   Instruction       Interpretation
08:CD7D   8   8   RTL               ; Long return to the Pararoid caller.
```

### 08:CD7E

Equal Y with zero velocity from the terrain review.

```asm
; Source    M   X   Instruction       Interpretation
08:CD7E  16  16   LDA $14           ; Read the mode word set by the entry.
08:CD80  16  16   BEQ $08:CDE2      ; Only the ordinary mode falls through to a stationary floor probe.
08:CD82  16  16   SEP #$30          ; Otherwise return to the common epilogue with byte registers.
08:CD84   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-actor-pararoid-r5.md`
- `docs/parity/native-code/x2/x2-terrain-slopes.md`
- `docs/parity/native-code/x2/x2-service-08ceb5.md`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidR5Motion.cs`
- `XSharp.Tests/PararoidR5MotionTests.cs`
- `tools/parity/test_x2_bank08_objects.py`

## Open questions

- With an all-solid synthetic type $33 field, descriptor $C199, integer X=$0234 and Y=$014B, stationary $08:CD4D produces zero contacts and no terrain lookup. Ordinary $08:CD5E on the same input records floor mask $04 and snaps Y to $014A. For displacements +1 and -1 on X the probe returns masks $01 and $02 respectively. On Y it returns $04 and $08. Neither integer nor fractional coordinates change in the contact-only cases.
- PararoidR5Motion.SuppressCollision saves the origin and calls Resolve. Resolve tests the floor whenever upward <= 0, including a stationary zero. It assigns side masks $01 for negative horizontal speed and $02 for positive. The synthetic equal-position case can therefore retain suppression where the native caller increments +$3A. The managed combined side mask still detects either wall. Check reachability with a captured detached transition and simultaneous horizontal and vertical motion.
- Probe the early return at phase one, no contact at phase zero, phase wrap and a contact. A stationary null descriptor case confirms that only the ordinary entry preserves the old contact byte. A null pointer on a moving entry would bypass the ordinary guard, so the test supplies real descriptors for movement.

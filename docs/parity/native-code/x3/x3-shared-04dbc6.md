# X3 — Anchored Gravity Beetle field and the player Y displacement

$04:DBC6 (headerless file offset $025BC6). The anchored projectile tries to move the player up 32 subpixels before the independent contact pass. Visibility and the distance between the two records never enter this displacement. The service preserves the caller status except for C, which is clear exactly on an applied displacement. D is the projectile slot and DBR=$06. The shown caller uses M8/X8, with binary arithmetic.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $0A03 | 2 | Bits two and three mark vertical contacts. | `04:DBC9`, `04:DBCC`, `04:DBF1`, `04:DBFB` |
| Low WRAM | $0000 | 2 | Signed displacement scratch. | `04:DBE0`, `04:DBEC`, `04:DC07`, `04:DC11` |
| Player $09D8 | +$27 | 1 | Low seven health bits. | `04:DC23`, `04:DC26` |
| Player $09D8 | +$02 | 1 | Action exclusion set. | `04:DC2A`, `04:DC2D`, `04:DC31`, `04:DC35`, `04:DC39`, `04:DC3D` |
| Player $09D8 | +$07 | 3 | 16.8 Y position. Vertical velocity remains unchanged. | `04:DC03`, `04:DC0A`, `04:DC17`, `04:DC1A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:A72E` | `59 A7` | `08` | `08:A759` | `08:A721` | Anchored action. |
| `08:A75A` | `C6 DB 04` | encoded | `04:DBC6` | `08:A759` | Pull. |
| `08:A75E` | `31 CB 04` | encoded | `04:CB31` | `08:A75D` | Contact. |
| `08:A725` | `36 D6 02` | encoded | `02:D636` | `08:A724` | Submission. |
| `08:A729` | `4A B9 04` | encoded | `04:B94A` | `08:A728` | Tick. |
| `04:DBE6` | `23 DC` | `04` | `04:DC23` | `04:DBE5` | HP and action gate. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:A71F

Projectile dispatch.

```asm
; Source    M   X   Instruction       Interpretation
08:A71F   8   8   LDX $02
08:A721   8   8   JSR ($A72C,X)     ; Action two selects the anchored entry.
08:A724   8   8   JSL $02D636
08:A728   8   8   JML $04B94A
```

### 08:A759

Anchored entry.

```asm
; Source    M   X   Instruction       Interpretation
08:A759   8   8   JSL $04DBC6       ; Try the displacement even when contact will be skipped.
08:A75D   8   8   JSL $04CB31       ; Independent contact work. Carry from the pull is unused.
08:A761   8   8   RTS
```

### 04:DBC6

Initial floor veto.

```asm
; Source    M   X   Instruction       Interpretation
04:DBC6   8   8   PHP
04:DBC7   8   8   REP #$20
04:DBC9  16   8   LDA $0A03
04:DBCC  16   8   BIT #$0004        ; Bit two prevents even the scratch write.
04:DBCF  16   8   BNE $04:DBD6
04:DBD1  16   8   LDA #$FFE0        ; Signed word minus 32.
04:DBD4  16   8   BRA $04:DBE0
```

### 04:DBD6

Early refusal.

```asm
; Source    M   X   Instruction       Interpretation
04:DBD6  16   8   PLP               ; Restore status before publishing carry.
```

### 04:DBD7

Early refusal return.

```asm
; Source    M   X   Instruction       Interpretation
04:DBD7   8   8   SEC               ; C set.
04:DBD8   8   8   RTL
```

### 04:DBD9

Separate experimental entry at file $025BD9.

```asm
; Source    M   X   Instruction       Interpretation
04:DBD9   8   8   PHP               ; This entry negates B:A as a word. No direct X3 long caller established.
04:DBDA   8   8   REP #$20
04:DBDC  16   8   EOR #$FFFF
04:DBDF  16   8   INC A             ; Two’s complement, including the self-negating $8000.
```

### 04:DBE0

Common health and action checks, negative displacement branch.

```asm
; Source    M   X   Instruction       Interpretation
04:DBE0  16   8   STA $0000         ; Publish the delta before checking health.
04:DBE3  16   8   SEP #$20
04:DBE5   8   8   JSR $DC23
04:DBE8   8   8   BEQ $04:DC20      ; Zero result vetoes both signs.
04:DBEA   8   8   REP #$20
04:DBEC  16   8   LDA $0000
04:DBEF  16   8   BPL $04:DBFB
04:DBF1  16   8   LDA $0A03
04:DBF4  16   8   BIT #$0008        ; Bit three blocks an upward movement. The main entry has already excluded bit two.
04:DBF7  16   8   BNE $04:DC20
04:DBF9  16   8   BRA $04:DC03
```

### 04:DBFB

Nonnegative gate and shared 24-bit addition.

```asm
; Source    M   X   Instruction       Interpretation
04:DBFB  16   8   LDA $0A03
04:DBFE  16   8   BIT #$0004        ; Bit two blocks nonnegative movements at the alternative entry.
04:DC01  16   8   BNE $04:DC20
04:DC03  16   8   LDA $09DF
04:DC06  16   8   CLC
04:DC07  16   8   ADC $0000         ; Add to the low 16 bits of the 16.8 position.
04:DC0A  16   8   STA $09DF
04:DC0D  16   8   SEP #$20
04:DC0F   8   8   LDA #$00
04:DC11   8   8   BIT $0001         ; BIT preserves the carry and takes N from the delta sign byte.
04:DC14   8   8   BPL $04:DC17
04:DC16   8   8   DEC A             ; Produce $FF as sign extension for negative increments.
04:DC17   8   8   ADC $09E1         ; Include carry out of the fraction and low integer byte.
04:DC1A   8   8   STA $09E1
04:DC1D   8   8   PLP               ; Restore widths and caller flags.
```

### 04:DC1E

Successful return.

```asm
; Source    M   X   Instruction       Interpretation
04:DC1E   8   8   CLC               ; C clear, indexes and D/DBR unchanged. B:A scratch.
04:DC1F   8   8   RTL
```

### 04:DC20

Other refusals.

```asm
; Source    M   X   Instruction       Interpretation
04:DC20   8   8   PLP               ; Health and action exits reach PLP with M8. Contact exits arrive with M16.
```

### 04:DC21

Refused return.

```asm
; Source    M   X   Instruction       Interpretation
04:DC21   8   8   SEC               ; C set with no player position write.
04:DC22   8   8   RTL
```

### 04:DC23

Existing shared gate used for both axes.

```asm
; Source    M   X   Instruction       Interpretation
04:DC23   8   8   LDA $09FF
04:DC26   8   8   AND #$7F          ; Ignore HP bit seven.
04:DC28   8   8   BEQ $04:DC3F
04:DC2A   8   8   LDA $09DA
04:DC2D   8   8   CMP #$10          ; Reject $10, $12, $4A and $4C by early equality.
04:DC2F   8   8   BEQ $04:DC3F
04:DC31   8   8   CMP #$12
04:DC33   8   8   BEQ $04:DC3F
04:DC35   8   8   CMP #$4A
04:DC37   8   8   BEQ $04:DC3F
04:DC39   8   8   CMP #$4C
04:DC3B   8   8   BEQ $04:DC3F
04:DC3D   8   8   CMP #$2C          ; Reject $2C by returning its Z directly.
04:DC3F   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-pool-f527-23.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-event-0e.md`
- `docs/parity/native-code/x3/x3-gravity-beetle.md`
- `XSharp.Bosses.X3/GravityBeetleProjectile.cs`
- `XSharp.Bosses.X3/Controllers/GravityBeetleFieldControl.cs`
- `XSharp.Tests/X3GravityBeetleFieldControlTests.cs`

## Open questions

- Regression. Exercise both terrain bits separately, low-seven-bit zero HP and all five actions. Verify 24-bit underflow, preserved P except C and unchanged velocity. Start the anchored action with the previous visibility byte zero. Exercise both signs of the separate negating entry in isolation.
- GravityBeetleFieldControl.CanPull matches the native gates for byte inputs. GravityBeetleProjectile.Pull runs after player motion and maps wall states, mounting and ground arm firing to four nonzero actions. Its local mapping never emits $4C. Check which managed states must represent that action and whether another guard excludes them. GodMode, NoClip and Dying are additional host conditions.

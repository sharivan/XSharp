# X3 — Blizzard Buffalo, impact priority, charge recovery and later contact

$03:CB75 (headerless file offset $01CB75). Timed command four and unbounded command six share movement. A lateral collision wins over the timer, causing 60 waiting visits and a separate marker wait. The next decision can select a grab. Charge recovery and grab recovery write different contact bytes even at the same wall.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $52, D | +$02 | 1 | Four consumes time. Six waits for a wall. | `03:CB7C` |
| Type 3 ID $52, D | +$03 | 1 | Even movement substate. | `03:CB2E`, `03:CB41`, `03:CB8C`, `03:CB95` |
| Type 3 ID $52, D | +$0F | 1 | Incoming pose marker. | `03:CB3B`, `03:CBA2` |
| Type 3 ID $52, D | +$26 | 1 | Nominal contact damage, five on entry into motion. | `03:CB49` |
| Type 3 ID $52, D | +$39 | 1 | Movement duration, then pause. No decrement on the impact visit. | `03:CB82`, `03:CB88`, `03:CB8F` |
| Type 3 ID $52, D | +$3D | 1 | Effect flags. End the helper after the pause. | `03:CB45`, `03:CB99` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:CB33` | `3B CB` | `03` | `03:CB3B` | `03:CB30` | Preparation marker. |
| `03:CB35` | `52 CB` | `03` | `03:CB52` | `03:CB30` | Integration, trail and collision. |
| `03:CB37` | `8F CB` | `03` | `03:CB8F` | `03:CB30` | Pause. |
| `03:CB39` | `A2 CB` | `03` | `03:CBA2` | `03:CB30` | Recovery marker. |
| `03:CB4E` | `67 B9 04` | encoded | `04:B967` | `03:CB4D` | Charge pose. |
| `03:CB78` | `00 80 01` | encoded | `01:8000` | `03:CB77` | Impact signal. |
| `03:CB9E` | `67 B9 04` | encoded | `04:B967` | `03:CB9D` | Recovery pose. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:CB2E

Common body for commands four and six.

```asm
; Source    M   X   Instruction       Interpretation
03:CB2E   8   8   LDX $03           ; D points to the $52 actor, M8/X8 and DBR=$06. $03:CA0A enters through $CA9B or $CA9D. X is replaced by +3.
03:CB30   8   8   JMP ($CB33,X)     ; Even byte offsets select the next step in PB=$03. Eventual RTS resumes the weapon scan.
```

### 03:CB3B

Do not move on the marker transition.

```asm
; Source    M   X   Instruction       Interpretation
03:CB3B   8   8   LDA $0F
03:CB3D   8   8   BPL $03:CB51      ; Wait for bit 7 of the incoming marker. The animation tick is later.
03:CB3F   8   8   LDA #$02
03:CB41   8   8   STA $03           ; Step two will integrate on subsequent visits.
03:CB43   8   8   LDA #$02
03:CB45   8   8   TSB $3D           ; Set helper bit 1 without losing upper bits.
03:CB47   8   8   LDA #$05
03:CB49   8   8   STA $26           ; Increase the ordinary contact byte to five.
03:CB4B   8   8   LDA #$05
03:CB4D   8   8   JSL $04B967       ; Select pose five. Keep the previously chosen duration.
03:CB51   8   8   RTS
```

### 03:CB75

On lateral contact, return immediately after the command.

```asm
; Source    M   X   Instruction       Interpretation
03:CB75   8   8   LDA #$49          ; $03:CB52 integrates X, clocks the trail, then probes terrain. Existing $CB5D sees either low bit, writes step four, timer 60 and requests shake (40,2,1).
03:CB77   8   8   JSL $018000       ; A=$49 on the contact path. The movement timer is not decremented.
03:CB7B   8   8   RTS
```

### 03:CB7C

Otherwise, floor contact alone still consumes the timed charge.

```asm
; Source    M   X   Instruction       Interpretation
03:CB7C   8   8   LDA $02
03:CB7E   8   8   CMP #$04
03:CB80   8   8   BNE $03:CB8E      ; Only command four can expire on open ground. Six keeps moving even when the unused byte is zero.
03:CB82   8   8   DEC $39           ; DEC wraps 0 to 255.
03:CB84   8   8   BNE $03:CB8E
03:CB86   8   8   LDA #$02
03:CB88   8   8   STA $39           ; Timeout grants a two-visit pause instead of the 60-visit wall pause.
03:CB8A   8   8   LDA #$04
03:CB8C   8   8   STA $03           ; Step four, the same pause handler as for wall contact.
03:CB8E   8   8   RTS
```

### 03:CB8F

Pause expiration clears two effect flags.

```asm
; Source    M   X   Instruction       Interpretation
03:CB8F   8   8   DEC $39
03:CB91   8   8   BNE $03:CBA1      ; Stay until DEC sets Z.
03:CB93   8   8   LDA #$06
03:CB95   8   8   STA $03           ; Next visit checks the old marker in step six.
03:CB97   8   8   LDA #$03
03:CB99   8   8   TRB $3D           ; Clear only the low two bits, unlike the full entrance clear at $C995.
03:CB9B   8   8   LDA #$06
03:CB9D   8   8   JSL $04B967       ; Pose six is installed before the common animation tick.
03:CBA1   8   8   RTS
```

### 03:CBA2

Step six reaches the previously documented $CBA6 wait.

```asm
; Source    M   X   Instruction       Interpretation
03:CBA2   8   8   LDA $0F
03:CBA4   8   8   BPL $03:CBA1      ; BPL goes to the nearby RTS. On negative marker, $CBA6 sets 30, selects pose zero, stores damage three and changes to command two.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-blizzard-buffalo.md`
- `docs/parity/native-code/x3/x3-boss-damage.md`
- `docs/parity/native-code/x3/x3-service-03cde0.md`
- `XSharp.Bosses.X3/Controllers/BlizzardBuffaloControl.cs`
- `XSharp.Tests/X3BlizzardBuffaloControlTests.cs`
- `docs/bosses/review/X3-BlizzardBuffalo-details.md`
- `docs/parity/native-code/x3/x3-service-04d5a2.md`
- `XSharp.Bosses.X3/Controllers/BlizzardBuffaloTerrain.cs`
- `XSharp.Tests/X3BlizzardBuffaloTerrainTests.cs`
- `XSharp.Bosses.X3/BlizzardBuffalo.cs`

## Open questions

- Regression. test_wall_precedes_timeout_and_unbounded_charge_preserves_timer checks a one-pixel edge. A left step of three from X=5941 to 5938 lands on floor only. Starting at 5940 instead snaps back to 5938 with lateral bits as well. A second control gives command six one tick in +$39 and a live shard. It completes 138 rightward steps without consuming the timer, reaching X=6349 on step 138. Using $00:DD10 matters because $04:C1E5 subtracts the saved X at +$22 to identify the moving side.
- Body visits in test_wall_slam_real_overlap_damage_and_escape_boundary start with stage 02 or 0C, stationary target at camera left + 128, RNG $8AAC. Charge t246, motion armed t262, wall after 48 moves t310, pose six t370, damage three t383. The later grab at t450 is the independent $CC42 branch in x3-blizzard-buffalo. With +$3A still one, four struggle pulses release on t480. Three do not.
- Evidence for XSharp. In both slam cases the target follows the proposed position before wall correction, hence body X 6349 and held X 6376 on t575 in stage 02. The branch at $CCD6 skips $CCC3 on t579. Damage stays five over the following 20 recovery and 30 waiting visits, until $CB23 on t629. The released-run control writes three at wall contact. RecoverGrab in BlizzardBuffaloControl writes three in both cases, as the managed tests currently expect.
- Single-visit controls clear only $0A43 in independent copies at t575,578,579,599,628,629 with the camera tracking the held target and normal standing descriptor $06:B404. Visible, overlapping and without mitigation, the first five subtract five HP at $04:CD6A and the final control subtracts three. Untouched copies remain at 16. These are isolated contacts. They establish neither repeated hits nor how long a real player stays vulnerable after release.

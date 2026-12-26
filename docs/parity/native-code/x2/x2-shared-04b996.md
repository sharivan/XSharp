# X2 — Roaming Agile dash, two contact origins and the temporary row-zero receiver

Entry `$04:B996` at file offset `$023996` in the unheadered image. X2 USA, DBR=$06, binary arithmetic and M8/X8 at dispatch. D selects the type 3 ID $36 body or its indicated companion. Action two initializes a five-pixel velocity without moving. Each following visit can request a small effect, tests a forward descriptor with temporary row zero, then checks the lateral flags from the preceding terrain sweep. On a clear path the body advances horizontally before the usual $04:B91B sweep. Even a blocked visit executes both contact pairs, with the second pair at the unchanged origin.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $36 role 0 | +$03 | 1 | Nonzero marks speed and pose already installed. | `04:B996`, `04:B99A` |
| Type 3 ID $36 role 0 | +$10 | 1 | Dash effect success count initialized to zero. | `04:B9AC` |
| Type 3 ID $36 role 0 | +$11 | 1 | Oriented contact attributes. | `04:BD14`, `04:BD1A` |
| Type 3 ID $36 role 0 | +$1A | 2 | Signed 8.8 speed, positive right. | `04:B9A8` |
| Type 3 ID $36 role 0 | +$20 | 2 | DBR-relative contact pointer, transient $CF6D then forced $CF63. | `04:BD10`, `04:BD29` |
| Type 3 ID $36 role 0 | +$28 | 1 | Resistance row, cleared only for the front sweeps. | `04:BD05`, `04:BD09`, `04:BD2F` |
| Type 3 ID $36 role 0 | +$2B | 1 | Either low bit cancels this movement visit. | `04:B9C6` |
| Type 3 ID $36 role 0 | +$34 | 1 | Facing in bit six, tested through word BIT and applied to the attributes. | `04:B9A1`, `04:BD18` |
| Type 3 ID $36 role 0 | +$36 | 1 | Saved resistance row across both temporary interactions. | `04:BD07`, `04:BD2D` |
| Low WRAM | $09CC | 1 | Low three bits select command visits. The effect helper separately uses the low two. | `04:B9B3` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:BD0E` | `6D CF` | `06` | `06:CF6D` | `04:BD0D` | Forward receiver centered 65 pixels ahead and six below, half extents 16 and 28. |
| `04:BD27` | `63 CF` | `06` | `06:CF63` | `04:BD26` | Standard receiver centered three below, half extents ten and 27. |
| `04:B9B1` | `2D BC` | `04` | `04:BC2D` | `04:B9B0` | Select animation seven without moving. |
| `04:B9BD` | `1E 85 00` | encoded | `00:851E` | `04:B9BC` | Queue the positional command. |
| `04:B9C1` | `C7 BD` | `04` | `04:BDC7` | `04:B9C0` | Test count and frame for a type-one $31 request. |
| `04:B9C4` | `05 BD` | `04` | `04:BD05` | `04:B9C3` | Temporarily switch receiver and perform both sweeps. |
| `04:B9CF` | `37 BC` | `04` | `04:BC37` | `04:B9CE` | Otherwise clear the action and return to the ordinary sweeps. |
| `04:B9D2` | `E3 D9 00` | encoded | `00:D9E3` | `04:B9D1` | Add signed horizontal velocity to the 24-bit coordinate. |
| `04:B9D6` | `32 BC` | `04` | `04:BC32` | `04:B9D5` | Advance the animation before restoring normal contacts. |
| `04:BD1D` | `9A D7 08` | encoded | `08:D79A` | `04:BD1C` | Test weapons at the original X, with no local branch on result flags. |
| `04:BD21` | `52 D7 08` | encoded | `08:D752` | `04:BD20` | Test the player at the same origin. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:B996

Select signed dash speed.

```asm
; Source    M   X   Instruction       Interpretation
04:B996   8   8   LDX $03           ; Skip setup if the substep is already nonzero.
04:B998   8   8   BNE $04:B9B3
04:B99A   8   8   INC $03           ; Mark initialization.
04:B99C   8   8   REP #$20
04:B99E  16   8   LDA #$0500        ; Prepare +5.0 in 8.8 units.
04:B9A1  16   8   BIT $33           ; Word BIT reads V from the facing mask at +$34.
04:B9A3  16   8   BVS $04:B9A8
04:B9A5  16   8   LDA #$FB00        ; With V clear use −5.0.
04:B9A8  16   8   STA $1A           ; Write horizontal speed.
04:B9AA  16   8   SEP #$20
04:B9AC   8   8   STZ $10           ; Reset the successful effect count.
04:B9AE   8   8   LDA #$07
04:B9B0   8   8   JMP $BC2D         ; Select animation seven without moving.
```

### 04:B9B3

Command cadence, front interactions and wall stop.

```asm
; Source    M   X   Instruction       Interpretation
04:B9B3   8   8   LDA $09CC         ; Sample the shared frame byte.
04:B9B6   8   8   AND #$07
04:B9B8   8   8   BNE $04:B9C0      ; Low three bits zero admit the command.
04:B9BA   8   8   LDA #$71
04:B9BC   8   8   JSL $00851E       ; Queue the positional command.
04:B9C0   8   8   JSR $BDC7         ; Test count and frame for a type-one $31 request.
04:B9C3   8   8   JSR $BD05         ; Temporarily switch receiver and perform both sweeps.
04:B9C6   8   8   LDA $2B           ; Inspect the previous terrain contacts after the temporary test.
04:B9C8   8   8   BIT #$03
04:B9CA   8   8   BEQ $04:B9D1      ; Both lateral bits clear permit translation.
04:B9CC   8   8   LDA #$00
04:B9CE   8   8   JMP $BC37         ; Otherwise clear the action and return to the ordinary sweeps.
```

### 04:B9D1

Unobstructed step.

```asm
; Source    M   X   Instruction       Interpretation
04:B9D1   8   8   JSL $00D9E3       ; Add signed horizontal velocity to the 24-bit coordinate.
04:B9D5   8   8   JMP $BC32         ; Advance the animation before restoring normal contacts.
```

### 04:BD05

Temporary receiver around the first two calls.

```asm
; Source    M   X   Instruction       Interpretation
04:BD05   8   8   LDA $28           ; Read the current row.
04:BD07   8   8   STA $36           ; Save it on the body.
04:BD09   8   8   STZ $28           ; Install row zero.
04:BD0B   8   8   REP #$20
04:BD0D  16   8   LDA #$CF6D        ; Point to the forward descriptor in DBR $06.
04:BD10  16   8   STA $20
04:BD12  16   8   SEP #$20
04:BD14   8   8   LDA $11           ; Rebuild orientation before contact.
04:BD16   8   8   AND #$3F
04:BD18   8   8   ORA $34
04:BD1A   8   8   STA $11
04:BD1C   8   8   JSL $08D79A       ; Test weapons at the original X, with no local branch on result flags.
04:BD20   8   8   JSL $08D752       ; Test the player at the same origin.
04:BD24   8   8   REP #$20
04:BD26  16   8   LDA #$CF63        ; Force the usual descriptor address.
04:BD29  16   8   STA $20
04:BD2B  16   8   SEP #$20
04:BD2D   8   8   LDA $36           ; Recover the saved row.
04:BD2F   8   8   STA $28
04:BD31   8   8   RTS               ; Resume the wall test.
```

## Sources

- `docs/parity/native-code/x2/x2-fortress-boss.md`
- `docs/parity/native-code/x2/x2-boss-damage.md`
- `docs/parity/native-code/x2/x2-pool-fa37-18.md`
- `docs/parity/native-code/x2/x2-pool-f653-31.md`
- `docs/parity/native-code/x2/x2-shared-04bcd1.md`
- `docs/parity/native-code/x2/x2-service-08d865.md`
- `docs/bosses/X2.md`
- `XSharp.Bosses.X2/Module.cs`
- `tools/parity/test_x2_bank04_agile.py`

## Open questions

- For the stage 01 room probe count the first combat visit as t0, $09CC=t. Agile faces left at (4048,673), the standing player is fixed at (3888,673), seed one. The pre-movement strike deals three on t17, from X=3973 before moving to 3968. The camera stays at (3840,512) via $1E59=4. The test holds the player after impact. Terrain clamps the candidate on t38 from 3863 to 3866 and sets +$2B=6. At t39 both interaction pairs run but the action clears and movement is skipped. With right facing and player X=4080, X reaches 4053 on t2.
- In dash_collision use body (3968,673), signed axis x positive in the travel direction, and y positive downward relative to the pre-step origin. Player descriptor $06:A153 meets the front at x=43..87, y=−35..49 and the moved body at x=−11..21, y=−37..45. All endpoints are inclusive. Both checks deal three at full HP without armor. The test covers both orientations and the first outside coordinate on every edge.
- The $06:B5DA Buster meets the front at x=45..85, y=−26..38, consuming the shot into phase four with the one-HP body intact. The moved body region x=−9..19, y=−28..34 gives shot phase six and lethal HP $80. The isolated test supplies the Buster Y after real initialization and stops before terrain. Row seven and descriptor $CF63 have already returned at either stop.
- Successive type-one $31 allocations occur at t4,8,12,16,20,24 in the ordinary run. With a full pool at t4 the first success occurs at t8 after opening a slot. Slot pressure never spends the six-success budget. The X2 module lacks this dash. Combining the temporary receiver with the moving body would change shot outcomes.

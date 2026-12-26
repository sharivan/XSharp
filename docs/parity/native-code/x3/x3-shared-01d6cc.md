# X3 — Placed health recovery from launch through contact, belt release and slot reuse

$01:D6CC (headerless file offset $00D6CC). All 45 placed health items in the fifteen X3 event streams have parameter $80. Like the nine energy items they suppress the upward impulse but still take one apex movement and one extra fall integration on the transition to support. The grounded health script begins one dispatch later. This extends the prior transaction and dispenser analyses through movement, two-item arbitration and retirement. Ordinary dispatch uses D equal to a 48-byte slot in $1518..$17E8, DBR=$06, binary M8 X8. The controller returns M8 X8 with A, X, Y and arithmetic flags scratch.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Item | +$01 | 1 | Outer mode byte, active two or retirement four. | `01:D6BD`, `01:D6CE`, `01:D71A`, `01:D800` |
| Item | +$02 | 2 | Action displacement and independent setup or transaction step. | `01:D71D`, `01:D72A`, `01:D75C`, `01:D781`, `01:D783`, `01:D815` |
| Item | +$0B | 1 | Placed parameter $80. Sign suppresses impulse and expiration, low seven bits choose radius and pose. | `01:D6EA`, `01:D739`, `01:D7CD`, `01:D7EE` |
| Item | +$1C | 2 | Signed vertical velocity in 1/256 pixel per update, positive upward. | `01:D737`, `01:D73D`, `01:D795`, `01:D79F`, `01:D7E5`, `01:D7E7` |
| Item | +$20 | 2 | Collision descriptor word in $06. | `01:D6F3`, `01:D684`, `01:D694` |
| Item | +$26 | 2 | Remaining count then blink byte, reused in health recovery. | `01:D6D8`, `01:D785`, `01:D78B`, `01:D78D`, `01:D7F8`, `01:D7FA` |
| Item | +$28 | 1 | Attachment bypasses terrain and expiration. | `01:D6D4`, `01:D614`, `01:D7EA` |
| Item | +$2B | 1 | Bit two support and bit three ceiling. | `01:D748`, `01:D777`, `01:D7DB` |
| Item | +$2F | 1 | Suppress extra floor reach until support. | `01:D6E3`, `01:D77D` |
| WRAM | $09FF | 1 | Tagged health value already written when the CPU command producer starts. | `01:D8EA`, `01:D8EF` |
| Item | +$27 | 1 | Budget. Decrement follows the producer cursor update, even on a clamped award. | `01:D8F3` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:F49F` | `D7 F4` | `00` | `00:F4D7` | `00:DB04` | Health pickup bridge. |
| `01:D6C6` | `CC D6` | `01` | `01:D6CC` | `01:D6BF` | Initialize. |
| `01:D6C8` | `09 D7` | `01` | `01:D709` | `01:D6BF` | Active. |
| `01:D6CA` | `2E D9` | `01` | `01:D92E` | `01:D6BF` | Release. |
| `01:D722` | `2A D7` | `01` | `01:D72A` | `01:D71F` | Setup and rise. |
| `01:D724` | `77 D7` | `01` | `01:D777` | `01:D71F` | Fall. |
| `01:D726` | `C7 D7` | `01` | `01:D7C7` | `01:D71F` | Ground. |
| `01:D728` | `20 D8` | `01` | `01:D820` | `01:D71F` | Health transaction. |
| `01:D6E8` | `D5 D4` | `06` | `06:D4D5` | `01:D6E7` | Large initial. |
| `01:D6F1` | `CB D4` | `06` | `06:D4CB` | `01:D6F0` | Small initial. |
| `01:D682` | `DF D4` | `06` | `06:D4DF` | `01:D681` | Attached. |
| `01:D689` | `D5 D4` | `06` | `06:D4D5` | `01:D688` | Large refresh. |
| `01:D692` | `CB D4` | `06` | `06:D4CB` | `01:D691` | Small refresh. |
| `00:F4D8` | `BD D6 01` | encoded | `01:D6BD` | `00:F4D7` | Enter the health controller. |
| `01:D6C3` | `7B D6` | `01` | `01:D67B` | `01:D6C2` | Refresh bounds. |
| `01:D6F8` | `36 D6 02` | encoded | `02:D636` | `01:D6F7` | Draw-window test. |
| `01:D705` | `67 B9 04` | encoded | `04:B967` | `01:D704` | Install pose. |
| `01:D70A` | `8A D5 02` | encoded | `02:D58A` | `01:D709` | Release-window test. |
| `01:D714` | `17 D9 02` | encoded | `02:D917` | `01:D713` | Rearm and release. |
| `01:D74F` | `F8 D6 02` | encoded | `02:D6F8` | `01:D74E` | Accelerate and integrate. |
| `01:D753` | `36 D6 02` | encoded | `02:D636` | `01:D752` | Draw-window test. |
| `01:D764` | `14 D6 01` | encoded | `01:D614` | `01:D763` | Item terrain. |
| `01:D768` | `9E D6 01` | encoded | `01:D69E` | `01:D767` | Health contact. |
| `01:D774` | `20 D8` | `01` | `01:D820` | `01:D773` | Apply health transaction. |
| `01:D790` | `F8 D6 02` | encoded | `02:D6F8` | `01:D78F` | Accelerate and integrate. |
| `01:D7B0` | `36 D6 02` | encoded | `02:D636` | `01:D7AF` | Draw-window test. |
| `01:D7B4` | `14 D6 01` | encoded | `01:D614` | `01:D7B3` | Item terrain. |
| `01:D7B8` | `9E D6 01` | encoded | `01:D69E` | `01:D7B7` | Health contact. |
| `01:D7C4` | `20 D8` | `01` | `01:D820` | `01:D7C3` | Apply health transaction. |
| `01:D7D4` | `67 B9 04` | encoded | `04:B967` | `01:D7D3` | Install pose. |
| `01:D7D8` | `14 D6 01` | encoded | `01:D614` | `01:D7D7` | Item terrain. |
| `01:D80A` | `36 D6 02` | encoded | `02:D636` | `01:D809` | Draw-window test. |
| `01:D80E` | `9E D6 01` | encoded | `01:D69E` | `01:D80D` | Health contact. |
| `01:D81C` | `4A B9 04` | encoded | `04:B94A` | `01:D81B` | Advance pose. |
| `01:D61E` | `F7 C0 04` | encoded | `04:C0F7` | `01:D61D` | Terrain service. |
| `01:D92F` | `28 D9 02` | encoded | `02:D928` | `01:D92E` | Release only. |
| `01:D8F0` | `2B 80 01` | encoded | `01:802B` | `01:D8EF` | Health tick producer. The NMI consumer is outside this item dispatch. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DAF0

Ordinary and restricted dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:DAF0   8   8   REP #$20
00:DAF2  16   8   LDA $05           ; Only the ordinary dispatch updates the integer position snapshot.
00:DAF4  16   8   STA $22
00:DAF6  16   8   LDA $08
00:DAF8  16   8   STA $24
00:DAFA  16   8   SEP #$20          ; The restricted pass enters here with the previous snapshot.
00:DAFC   8   8   LDA #$80
00:DAFE   8   8   TRB $0E           ; Clear the submission bit before selecting the controller.
00:DB00   8   8   LDA $0A
00:DB02   8   8   ASL A
00:DB03   8   8   TAX
00:DB04   8   8   JMP ($F49B,X)     ; ID two uses word offset four in program bank zero.
```

### 00:F4D7

Health bridge.

```asm
; Source    M   X   Instruction       Interpretation
00:F4D7   8   8   JSL $01D6BD       ; JSL keeps D at the selected item.
00:F4DB   8   8   RTS
```

### 01:D6BD

Outer state.

```asm
; Source    M   X   Instruction       Interpretation
01:D6BD   8   8   LDX $01
01:D6BF   8   8   JSR ($D6C6,X)     ; The mode byte already contains the word-table displacement.
01:D6C2   8   8   JSR $D67B         ; Refresh the size or attachment pointer even after retirement.
01:D6C5   8   8   RTL
```

### 01:D6CC

First dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:D6CC   8   8   LDA #$02
01:D6CE   8   8   STA $01           ; Set active mode two. This code has no velocity or fraction initialization.
01:D6D0   8   8   STZ $12
01:D6D2   8   8   STZ $18
01:D6D4   8   8   STZ $28           ; Start unattached.
01:D6D6   8   8   LDA #$FF
01:D6D8   8   8   STA $26           ; Negative sentinel until support.
01:D6DA   8   8   LDA $09E9
01:D6DD   8   8   AND #$30
01:D6DF   8   8   ORA #$04
01:D6E1   8   8   STA $11
01:D6E3   8   8   STA $2F           ; The flags copied to +$2F initially suppress the extra vertical reach.
01:D6E5   8   8   REP #$10
01:D6E7   8  16   LDX #$D4D5
01:D6EA   8  16   LDA $0B
01:D6EC   8  16   AND #$7F
01:D6EE   8  16   BEQ $01:D6F3      ; Low seven parameter bits zero keep radii six. A nonzero value selects four.
01:D6F0   8  16   LDX #$D4CB
01:D6F3   8  16   STX $20
01:D6F5   8  16   SEP #$10
01:D6F7   8   8   JSL $02D636       ; Request a draw in the inner camera window.
01:D6FB   8   8   LDA #$12
01:D6FD   8   8   STA $16           ; Vehicle-independent item script family $12.
01:D6FF   8   8   LDA $0B
01:D701   8   8   AND #$7F
01:D703   8   8   INC A
01:D704   8   8   JSL $04B967       ; Use (parameter & $7F) plus one. The first placed script is selector one.
01:D708   8   8   RTS
```

### 01:D709

Active stage area.

```asm
; Source    M   X   Instruction       Interpretation
01:D709   8   8   JSL $02D58A
01:D70D   8   8   BCC $01:D71D      ; C clear inside X [-64,320) and Y [-64,288) relative to the camera, in the ordinary local range.
01:D70F   8   8   LDA $0B
01:D711   8   8   BPL $01:D718
01:D713   8   8   JSL $02D917       ; Negative parameter outside the release window clears the linked marker then frees the slot.
01:D717   8   8   RTS
```

### 01:D718

Other offscreen exit.

```asm
; Source    M   X   Instruction       Interpretation
01:D718   8   8   LDA #$04          ; Nonnegative parameter requests mode four for later retirement.
01:D71A   8   8   STA $01
01:D71C   8   8   RTS
```

### 01:D71D

Action selection.

```asm
; Source    M   X   Instruction       Interpretation
01:D71D   8   8   LDX $02           ; Action offsets zero, two, four and six index the local table.
01:D71F   8   8   JMP ($D722,X)
```

### 01:D72A

Setup dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:D72A   8   8   LDX $03
01:D72C   8   8   BNE $01:D748
01:D72E   8   8   INC $03           ; Mark the one-time speed reset.
01:D730   8   8   REP #$20
01:D732  16   8   STZ $1A           ; Clear both horizontal velocity bytes.
01:D734  16   8   LDA #$02F5
01:D737  16   8   STA $1C
01:D739  16   8   LDY $0B           ; Y stays byte-wide. N comes from parameter bit seven.
01:D73B  16   8   BPL $01:D73F
01:D73D  16   8   STZ $1C           ; Placed items discard the +757 upward impulse.
01:D73F  16   8   SEP #$20
01:D741   8   8   LDA #$37
01:D743   8   8   STA $1E           ; 55 subpixels downward per integration. No draw or collision on setup.
01:D745   8   8   STZ $1F
01:D747   8   8   RTS
```

### 01:D748

Overhead and apex.

```asm
; Source    M   X   Instruction       Interpretation
01:D748   8   8   LDA $2B
01:D74A   8   8   BIT #$08
01:D74C   8   8   BNE $01:D75A      ; An existing ceiling bit bypasses integration and draw.
01:D74E   8   8   JSL $02D6F8       ; On placed dispatch three this adds 55 to screen Y.
01:D752   8   8   JSL $02D636
01:D756   8   8   LDA $1D
01:D758   8   8   BPL $01:D763      ; Nonnegative native speed is still rising or stationary.
01:D75A   8   8   LDA #$02
01:D75C   8   8   STA $02           ; Enter fall, leave step untouched.
01:D75E   8   8   STZ $1C           ; Clear vertical speed but keep the position fraction. No terrain, overlap or pose tick on this return.
01:D760   8   8   STZ $1D
01:D762   8   8   RTS
```

### 01:D763

Still rising.

```asm
; Source    M   X   Instruction       Interpretation
01:D763   8   8   JSL $01D614
01:D767   8   8   JSL $01D69E       ; The health overlap entry bypasses the energy-specific $0A8E guard.
01:D76B   8   8   BEQ $01:D776      ; Miss returns without an animation tick.
01:D76D   8   8   LDA #$06
01:D76F   8   8   STA $02
01:D771   8   8   STZ $03
01:D773   8   8   JMP $D820         ; Enter the transaction in this same dispatch.
```

### 01:D776

Rising miss.

```asm
; Source    M   X   Instruction       Interpretation
01:D776   8   8   RTS               ; Return to the post-action bounds refresh.
```

### 01:D777

Fall and support commitment.

```asm
; Source    M   X   Instruction       Interpretation
01:D777   8   8   LDA $2B
01:D779   8   8   BIT #$04
01:D77B   8   8   BEQ $01:D78F      ; Read support from the preceding terrain pass.
01:D77D   8   8   STZ $2F           ; When present, remove the reach suppression and select ground before integrating again.
01:D77F   8   8   LDA #$04
01:D781   8   8   STA $02
01:D783   8   8   STZ $03
01:D785   8   8   LDA $26
01:D787   8   8   BPL $01:D78D      ; A nonnegative remaining count survives. Any high-bit value is reset to 240.
01:D789   8   8   LDA #$F0
01:D78B   8   8   STA $26
01:D78D   8   8   STZ $27           ; Clear blink parity.
01:D78F   8   8   JSL $02D6F8       ; The fall and first support paths share this integration.
01:D793   8   8   REP #$20
01:D795  16   8   LDA $1C
01:D797  16   8   CMP #$FB00
01:D79A  16   8   BPL $01:D7A1      ; Use the wrapped N from CMP. In the normal range the stored speed is capped at -1280 only after position changes.
01:D79C  16   8   LDA #$FB00
01:D79F  16   8   STA $1C
01:D7A1  16   8   SEP #$20
01:D7A3   8   8   LDA $26
01:D7A5   8   8   CMP #$3C
01:D7A7   8   8   BCS $01:D7AF      ; Counts at least 60 submit without checking parity.
01:D7A9   8   8   LDA $09CC
01:D7AC   8   8   LSR A
01:D7AD   8   8   BCC $01:D7B3      ; Below 60, even global ticks skip the draw only.
01:D7AF   8   8   JSL $02D636
01:D7B3   8   8   JSL $01D614       ; Terrain can correct the origin including its X fraction on a belt.
01:D7B7   8   8   JSL $01D69E
01:D7BB   8   8   BEQ $01:D7C6      ; Z set skips the transaction.
01:D7BD   8   8   LDA #$06
01:D7BF   8   8   STA $02
01:D7C1   8   8   STZ $03
01:D7C3   8   8   JMP $D820         ; Even the final falling dispatch can jump to recovery after contact.
```

### 01:D7C6

Falling miss.

```asm
; Source    M   X   Instruction       Interpretation
01:D7C6   8   8   RTS               ; No flight animation tick here, unlike $01:D4E5 in the energy controller.
```

### 01:D7C7

Grounded action $04.

```asm
; Source    M   X   Instruction       Interpretation
01:D7C7   8   8   LDX $03
01:D7C9   8   8   BNE $01:D7D7
01:D7CB   8   8   INC $03           ; First ground dispatch only. The earlier support commitment reset this step.
01:D7CD   8   8   LDA $0B
01:D7CF   8   8   AND #$7F
01:D7D1   8   8   INC A
01:D7D2   8   8   INC A
01:D7D3   8   8   JSL $04B967       ; Use low seven bits plus two. Placed items select two.
01:D7D7   8   8   JSL $01D614       ; Recheck support without integrating the stored velocity.
01:D7DB   8   8   LDA $2B
01:D7DD   8   8   BIT #$04
01:D7DF   8   8   BNE $01:D7EA      ; Ground contact retains the last velocity.
01:D7E1   8   8   LDA #$02
01:D7E3   8   8   STA $02           ; On loss of support clear Y speed and return to fall. No overlap, draw or animation on that dispatch.
01:D7E5   8   8   STZ $1C
01:D7E7   8   8   STZ $1D
01:D7E9   8   8   RTS
```

### 01:D7EA

Timed path.

```asm
; Source    M   X   Instruction       Interpretation
01:D7EA   8   8   LDA $28
01:D7EC   8   8   BNE $01:D809      ; Attached items bypass expiration.
01:D7EE   8   8   LDA $0B
01:D7F0   8   8   BMI $01:D809      ; Negative parameter also bypasses it.
01:D7F2   8   8   LDA $26
01:D7F4   8   8   CMP #$3C
01:D7F6   8   8   BCS $01:D7FA      ; Check 60 before decrement. Only a smaller old value changes parity.
01:D7F8   8   8   DEC $27
01:D7FA   8   8   DEC $26
01:D7FC   8   8   BNE $01:D803
01:D7FE   8   8   LDA #$04          ; Expiration schedules mode four without a final overlap.
01:D800   8   8   STA $01
01:D802   8   8   RTS
```

### 01:D803

Ground contact.

```asm
; Source    M   X   Instruction       Interpretation
01:D803   8   8   LDA $27
01:D805   8   8   BIT #$01
01:D807   8   8   BNE $01:D80D      ; Odd local blink parity skips only the submission.
01:D809   8   8   JSL $02D636
01:D80D   8   8   JSL $01D69E       ; Use the same low-seven-HP and $1F1D gates as flight.
01:D811   8   8   BEQ $01:D81B
01:D813   8   8   LDA #$06
01:D815   8   8   STA $02
01:D817   8   8   STZ $03
01:D819   8   8   BRA $01:D820      ; Resume with the existing health transaction on the same dispatch.
```

### 01:D81B

Ground miss.

```asm
; Source    M   X   Instruction       Interpretation
01:D81B   8   8   JSL $04B94A       ; Only now advance the health pose.
01:D81F   8   8   RTS
```

### 01:D614

Terrain wrapper shared with energy.

```asm
; Source    M   X   Instruction       Interpretation
01:D614   8   8   LDA $28
01:D616   8   8   BNE $01:D624      ; A nonzero attachment skips the entire service.
01:D618   8   8   LDA $30
01:D61A   8   8   PHA
01:D61B   8   8   STZ $30           ; Temporarily clear +$30, the first byte just beyond this 48-byte record.
01:D61D   8   8   JSL $04C0F7
01:D621   8   8   PLA
01:D622   8   8   STA $30           ; Restore it before the scheduler can process the next item.
01:D624   8   8   RTL
```

### 01:D67B

Attachment descriptor.

```asm
; Source    M   X   Instruction       Interpretation
01:D67B   8   8   REP #$10
01:D67D   8  16   LDA $28           ; Widen indexes only.
01:D67F   8  16   BEQ $01:D688
01:D681   8  16   LDX #$D4DF        ; Attached overlap uses radii 16 and 6.
01:D684   8  16   STX $20
01:D686   8  16   BRA $01:D696
```

### 01:D688

Ordinary descriptor.

```asm
; Source    M   X   Instruction       Interpretation
01:D688   8  16   LDX #$D4D5
01:D68B   8  16   LDA $0B
01:D68D   8  16   AND #$7F
01:D68F   8  16   BEQ $01:D694      ; Parameter $80 selects the large descriptor.
01:D691   8  16   LDX #$D4CB
01:D694   8  16   STX $20
01:D696   8  16   SEP #$10          ; Normalize indexes even if the retirement service returned X16.
01:D698   8   8   RTS
```

### 01:D8E8

Due HP tick and command at $01:D8ED, file $00D8ED.

```asm
; Source    M   X   Instruction       Interpretation
01:D8E8   8   8   ORA #$80          ; The current HP increment or clamp has already been selected.
01:D8EA   8   8   STA $09FF         ; Commit the tagged player HP byte before publishing the request.
01:D8ED   8   8   LDA #$15          ; A=$15. This load clears N and Z and preserves the capacity comparison in carry.
01:D8EF   8   8   JSL $01802B       ; Submit the command with parameter zero. X and Y return unchanged.
01:D8F3   8   8   DEC $27           ; Only now spend one unit of the recovery budget.
01:D8F5   8   8   BNE $01:D8FB      ; A nonempty budget leaves any earlier release decision intact.
01:D8F7   8   8   LDA #$04          ; Also reached before the countdown when masked HP is already zero.
01:D8F9   8   8   STA $03
01:D8FB   8   8   RTS
```

### 01:D92E

Normal collection retirement.

```asm
; Source    M   X   Instruction       Interpretation
01:D92E   8   8   JSL $02D928       ; The short release leaves the placement marker alone.
01:D932   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-sub-tanks.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-actor-65.md`
- `docs/parity/native-code/x3/x3-pool-f49b-01.md`
- `docs/parity/native-code/x3/x3-shared-01dae1.md`
- `docs/parity/native-code/x3/x3-stage-variant.md`
- `docs/parity/native-code/x3/x3-proximity.md`
- `docs/parity/native-code/x3/x3-terrain-motion.md`
- `docs/parity/native-code/x3/x3-shared-02d76c.md`
- `docs/parity/native-code/x3/x3-service-04c0f7.md`
- `tools/parity/native_placements.py`
- `tools/parity/native_layouts.py`
- `XSharp/Engine/Entities/Items/Item.cs`
- `XSharp/Engine/Entities/Items/BigHealthRecover.cs`
- `XSharp/Engine/Entities/Items/BigAmmoRecover.cs`
- `XSharp/Engine/PlayerWeapons.cs`
- `XSharpShared/Engine/Enemies/X1/X1EnemyTerrain.cs`
- `XSharp.Tests/X3PlacedHealthTests.cs`
- `XSharp.Tests/X3RecoveryTimingTests.cs`
- `docs/parity/native-code/x3/x3-service-01802b.md`
- `docs/parity/native-code/x1/x1-sub-tanks.md`
- `docs/parity/native-code/x2/x2-sub-tanks.md`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Players/CollectionAudio.cs`

## Open questions

- Regression. test_x3_bank01_pickups.py pickup_traces measures centered-camera item dispatches without a player. The first phase-four visit and final Y delta in subpixels are (5,-1572) twice, (5,-548) three times, (8,368) 33 times, (10,827) three times, (11,1523) twelve times and (14,2405) once. The 13 placements in stages two and three give identical observations on the alternate layouts. Here and below a visit counts an item update, with no assumption about screen refresh.
- The stage four event at $3C:DD58 (file $1E5D58, index 27) is the only one of 54 whose X changes in that window. conveyor_cycles uses actual $00:DD75 and $00:DE3A with a supplied camera crossing to X=1472, Y=822. Floor $37 calls $04:C938 on visits 9 through 101, moving left by 128 subpixels each while X speed stays zero. Support is lost at 102. Visit 148 rearms $7E:FA89 and clears the slot. Repeating the same crossing without resetting RAM preserves fraction bytes X=128, Y=50 and speed -1280 on the first dispatch. This time support ends on 103 and retirement is on 149. Dynamic stage edits and route reachability are outside this result.
- paired_recoveries runs stage three events 76 and 77 ($3C:DAF8 and $3C:DAFF), then independently 79 and 80 ($3C:DB0D and $3C:DB14). The camera moves to (4288,1620) or (4288,2132). After fourteen passes place the player at X=4560 on the source Y with HP 8/16 and weapon offset two at $4000. Contact visit one selects the first slot, giving eight increments on 5 through 33 at stride four. The other slot only resubmits. On 34 the first cleanup writes zero to $1F28. The ordinary continuation starts the second transaction and writes one before the pass ends. It increments on 38 through 66 at stride four, unlocks on 67 and both slots retire on 68. The first pair grants energy then HP, the other HP then energy. This is an item-pass trace with synthetic player state.
- XSharp. Item.AdvanceX3PlacedHealth isolates launch, apex, support and retained velocity, with partial coverage in X3PlacedHealthTests. BigAmmoRecover is outside the X3PlacedHealth condition even though the ROM shares this motion on every corresponding energy placement. Compare its nine paths separately. Check whether player healing and PlayerWeapons.StartWeaponEnergyRecovery reproduce the paired same-pass unlock and second award. The overlap probes supply the standing descriptor and exclude player dispatch.
- Command order. test_x3_health_command.py starts a due award with D=$1518, item step two, maximum 16 and command cursor $1E. After the HP store, $01:D8ED supplies $15 while the item still has its old budget. The request writes $09C0=$15 and $09C1=0, wraps $09D3 to zero, then spends the budget. X1 $82:E566 uses command $0C and the pair $0B90..91. X2 $01:D62A and X3 $01:D8C7 both use $15. In all three, HP 15 reaches 16 on the fourth countdown visit. An injected 16 during the same active transaction still issues the command after clamping. Zero or $80 selects release before decrementing either counter. These tests neither consume the queue nor simulate a device.
- BaseEngine.X3RecoveryTick and CommonAudioProfile.ResolveCollection support the expected ordinary four-update cadence and default X3 command. The managed tick checks Health below HealthCapacity before awarding. Native code checks zero before the countdown and clamps after increment even if already at capacity. Whether an external HP change can occur during this hold needs a separate gameplay trace.

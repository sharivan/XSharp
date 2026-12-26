# X3 — Dialogue departure, upward integration and the transition byte

$04:A09E (headerless file offset $02209E). Stage 00 event 99 posts $B4 after the player task. The next player pass consumes the request as action $34. Its startup animation publishes a negative marker on t8. The action consumes it on t9, fixes the requested scroll limits and installs the upward speed. Motion starts on t10. The first position outside the wider window selects $18 and can set $1F36.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player | +$03 | 1 | Substates zero, two and four. | `04:A09E`, `04:A0AB`, `04:A0BB` |
| Player | +$0F | 1 | Previous animation marker. Bit seven initiates the travel transition. | `04:A0B5` |
| Player | +$1A | 4 | Signed 8.8 X and Y velocities at $09F2 and $09F4. Zero and +2726 in flight. | `04:A0C9`, `04:A0CE`, `04:A0ED` |
| Player | +$30 | 1 | Hurt gate at $0A08. | `04:A0BF` |
| Player | +$64 | 1 | Motion gate at $0A3C. The t9 and later scene passes skip $04:B597. | `04:A0BD` |
| Camera | $1E6E | 4 | Two requested horizontal limits copied from $1E5D. | `04:A0D0`, `04:A0D3`, `04:A0D6` |
| Camera | $1E78 | 2 | Vertical request copied from $1E60. | `04:A0D9`, `04:A0DC` |
| Camera | $1E7E | 2 | The second vertical request uses the same word. | `04:A0DF` |
| Low WRAM | $1F5F | 1 | Bit five suppresses one transition-byte write and is consumed either way. | `04:A0F8` |
| Low WRAM | $1F36 | 1 | Receive $FF only if the previous bit five was clear. | `04:A0FF` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:827F` | `9E A0` | `04` | `04:A09E` | `04:8241` | Pending $B4 with its high bit removed selects action $34. |
| `04:A0A3` | `A9 A0` | `04` | `04:A0A9` | `04:A0A0` | Initialize the animation. |
| `04:A0A5` | `B5 A0` | `04` | `04:A0B5` | `04:A0A0` | Poll its previous marker. |
| `04:A0A7` | `ED A0` | `04` | `04:A0ED` | `04:A0A0` | Integrate and check the new coordinates. |
| `04:A0AE` | `3C A6` | `04` | `04:A63C` | `04:A0AD` | Install the player group. |
| `04:A0B3` | `F4 B8` | `04` | `04:B8F4` | `04:A0B2` | Install the startup script. |
| `04:A0C4` | `2B 80 01` | encoded | `01:802B` | `04:A0C3` | Issue the command. |
| `04:A0E7` | `F4 B8` | `04` | `04:B8F4` | `04:A0E6` | Install the travel script. |
| `04:A0EA` | `FB B8` | `04` | `04:B8FB` | `04:A0E9` | Advance the current script. |
| `04:A0EE` | `67 B8` | `04` | `04:B867` | `04:A0ED` | Integrate once. |
| `04:A0F1` | `8A D5 02` | encoded | `02:D58A` | `04:A0F0` | Check the wider retention rectangle. |
| `04:A103` | `55 A8` | `04` | `04:A855` | `04:A102` | Enter action $18. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:823F

Read the current player action in byte mode after the request gate. D=$09D8, DBR=$06, M8/X8.

```asm
; Source    M   X   Instruction       Interpretation
04:823F   8   8   LDX $02           ; Load an even byte offset. Admission at $04:822B has already cleared the substate.
04:8241   8   8   JSR ($824B,X)     ; The table is read in program bank $04. The selected routine returns here through RTS.
```

### 04:A09E

Substate is an even byte offset into the adjacent table in program bank $04.

```asm
; Source    M   X   Instruction       Interpretation
04:A09E   8   8   LDX $03           ; Use the player substate at +$03.
04:A0A0   8   8   JMP ($A0A3,X)     ; Tail dispatch preserves the return address of the player action call.
```

### 04:A0A9

First visit. Install selector $7F without advancing it again.

```asm
; Source    M   X   Instruction       Interpretation
04:A0A9   8   8   LDA #$02
04:A0AB   8   8   STA $03           ; Set substate two.
04:A0AD   8   8   JSR $A63C         ; With a normal player the equipment low bit selects group 0 or $18.
04:A0B0   8   8   LDA #$7F
04:A0B2   8   8   JMP $B8F4         ; The script initializer stores selector $7F at +$AD.
```

### 04:A0B5

Poll first, then run the clock once. A prior negative marker changes both the substate and script.

```asm
; Source    M   X   Instruction       Interpretation
04:A0B5   8   8   LDA $0F           ; LDA sets N from the old marker at +$0F.
04:A0B7   8   8   BPL $04:A0E9      ; No negative marker yet. Advance once and return.
04:A0B9   8   8   LDA #$04
04:A0BB   8   8   STA $03           ; Select movement for the following player visit.
04:A0BD   8   8   STA $64           ; Set the late movement gate to four.
04:A0BF   8   8   STA $30           ; Write four to the hurt gate as well.
04:A0C1   8   8   LDA #$11
04:A0C3   8   8   JSL $01802B       ; Request command $11 once. Only CPU order is tested.
04:A0C7   8   8   REP #$20          ; Widen A for velocity and scroll words. X remains a byte.
04:A0C9  16   8   STZ $1A
04:A0CB  16   8   LDA #$0AA6
04:A0CE  16   8   STA $1C           ; Store +$0AA6. The integrator subtracts this value from Y in 1/256-pixel units.
04:A0D0  16   8   LDA $1E5D
04:A0D3  16   8   STA $1E6E         ; Both requested horizontal limits receive the current left edge.
04:A0D6  16   8   STA $1E70
04:A0D9  16   8   LDA $1E60
04:A0DC  16   8   STA $1E78         ; Both requested vertical limits receive the current top.
04:A0DF  16   8   STA $1E7E
04:A0E2  16   8   SEP #$20          ; Restore byte A.
04:A0E4   8   8   LDA #$7D
04:A0E6   8   8   JSR $B8F4         ; Initialize the travel script.
04:A0E9   8   8   JSR $B8FB         ; On the transition visit this advances the new script once. No integration yet.
04:A0EC   8   8   RTS
```

### 04:A0ED

Integrate before the screen check. Carry and the old flag bit have different roles.

```asm
; Source    M   X   Instruction       Interpretation
04:A0ED   8   8   JSR $B867         ; Subtract the signed upward velocity from the full 16.8 coordinate.
04:A0F0   8   8   JSL $02D58A       ; The tested window is relative X in [−64,320) and Y in [−64,288), using integer words.
04:A0F4   8   8   BCC $04:A0EC      ; Carry clear returns directly to the player dispatcher with action $34/04.
04:A0F6   8   8   LDA #$20
04:A0F8   8   8   TRB $1F5F         ; Clear bit five. TRB sets Z if and only if that bit had been clear.
04:A0FB   8   8   BNE $04:A102      ; The old set bit suppresses the transition-byte write.
04:A0FD   8   8   LDA #$FF
04:A0FF   8   8   STA $1F36         ; An old clear bit gives $FF.
04:A102   8   8   JMP $A855         ; Both outside paths select action $18 and substate zero. Carry remains set through the return.
```

## Sources

- `docs/parity/native-code/x3/x3-pool-f527-19.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-player-states.md`
- `docs/parity/native-code/x3/x3-service-04a63c.md`
- `docs/parity/native-code/x3/x3-boss-victory.md`
- `docs/parity/native-code/x3/x3-service-04a89d.md`
- `XSharp/Engine/Entities/Player.cs`
- `XSharpShared/Engine/PlayerPhysicsProfile.cs`
- `XSharpShared/Engine/Consts.cs`
- `tools/parity/test_x1_bank03.py`
- `tools/parity/test_x2_shared_queue.py`

## Open questions

- Regression. test_x3_player_requests.py supplies the positive dialogue return for stage 00 row 99 at $3C:D154, a waiting player at (6976,687+69/256), and camera (6912,512). At t0 the player has already run when $08:D77D calls $04:D2D6. At t1 $04:823A clears the request before action dispatch. For groups zero and $18, the eight startup visits select images 62, 63, 64, 65, 66, 61, 61 and 61. The flight script holds image 60. After 23 integrations Y is 442+91/256, terminal at t32.
- Independent controls use one upward subpixel to isolate the integer boundaries. Relative Y=−64 plus zero fraction leaves the window on this integration, while fraction one stays inside. From Y=288 the opposite pair switches. With $1F5F=$A2 the outside path preserves a supplied $1F36=$5A. With $82 the same path writes $FF. Both leave $1F5F=$82.
- The nine-byte velocity setup matches X1 $81:9205 and the full 29-byte velocity and camera block matches X2 $08:B5DB. The camera left operand is $1E4D on X1 and $1E5D on X2 and X3. Travel selectors are $47, $6F and $7D. The existing X1 bank03 and X2 shared queue tests also exercise the negative marker and first movement using their own initial positions.
- The generic Player PRE_TELEPORTING completion applies Physics.TeleportSpeed upward. The default profile inherits Consts.TELEPORT_SPEED=8, equivalent to 2048 subpixels per visit compared with 2726 here. This is a parameter difference. Verify the actual stage handler, any scene-specific overrides and the first movement relative to its animation before assigning an engine timing discrepancy. Earlier dialogue rendering and room completion after $1F36 are outside these controls.

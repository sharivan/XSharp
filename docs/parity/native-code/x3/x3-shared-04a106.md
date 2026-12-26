# X3 — Capsule pose request, marker order and crystal capacity

$04:A106 (headerless file offset $022106). The capsule queues $B8 on the last visit of its outgoing delay, after the player has already run. The player installs selector $84 on the next visit. Reading the previous marker before the animation step makes t10 the single crystal request and t59 the return to idle. A full scene32 pool loses this request. A restricted sweep delays the child after allocation.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Capsule | +$03 | 1 | Even phase offset for action eight. Switch from $0A to $0C before posting $B8. | `13:C261`, `13:C3C4` |
| Capsule | +$34 | 1 | Outgoing delay byte reused as the 60-visit release timer. | `13:C3BE`, `13:C3C8` |
| Player | +$A3 | 1 | Pending request at $0A7B. | `04:D219` |
| Player | +$A5 | 1 | Bit seven at $0A7D would override the new player substate. | `04:D21E` |
| Player | +$03 | 1 | Player animation initialization flag. | `04:A106`, `04:A10A` |
| Player | +$0F | 1 | Negative marker completes the pose. Otherwise bit zero requests a crystal. | `04:A111`, `04:A118` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:8283` | `06 A1` | `04` | `04:A106` | `04:8241` | The queued $B8 becomes $38 after removing bit seven. |
| `13:C270` | `BE C3` | `13` | `13:C3BE` | `13:C263` | Phase $0A counts down to the player request. |
| `13:C3CB` | `17 D2 04` | encoded | `04:D217` | `13:C3CA` | Write the pending player action. |
| `04:A10F` | `F4 B8` | `04` | `04:B8F4` | `04:A10E` | Install selector $84. |
| `04:A116` | `EA A6` | `04` | `04:A6EA` | `04:A115` | Return to idle. |
| `04:A11E` | `2B 80 01` | encoded | `01:802B` | `04:A11D` | Issue the marker command. |
| `04:A122` | `27 B1` | `04` | `04:B127` | `04:A121` | Request and allocate the crystal. |
| `04:A125` | `FB B8` | `04` | `04:B8FB` | `04:A124` | Advance the player animation. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:823F

Read the current player action in byte mode after the request gate. D=$09D8, DBR=$06, M8/X8.

```asm
; Source    M   X   Instruction       Interpretation
04:823F   8   8   LDX $02           ; Load an even byte offset. Admission at $04:822B has already cleared the substate.
04:8241   8   8   JSR ($824B,X)     ; The table is read in program bank $04. The selected routine returns here through RTS.
```

### 13:C261

Body action $08, direct page $0D18. Select a program-bank word by the even phase byte.

```asm
; Source    M   X   Instruction       Interpretation
13:C261   8   8   LDX $03           ; Phase $0A in the t0 fixture. The previous acquisition and overlay are supplied.
13:C263   8   8   JMP ($C266,X)     ; Tail dispatch. The final outgoing visit switches to $0C for the release delay.
```

### 13:C3BE

Last unit of the outgoing delay. Initialize the new timer before the player request.

```asm
; Source    M   X   Instruction       Interpretation
13:C3BE   8   8   DEC $34           ; Consume the remaining byte. The controlled entry supplies one.
13:C3C0   8   8   BNE $13:C3CE
13:C3C2   8   8   LDA #$0C
13:C3C4   8   8   STA $03           ; The following capsule visit will use phase $0C.
13:C3C6   8   8   LDA #$3C
13:C3C8   8   8   STA $34           ; The release delay starts with 60.
13:C3CA   8   8   JSL $04D217       ; Queue the player pose. This cannot alter the player task that already ran.
13:C3CE   8   8   RTS
```

### 04:D217

Long-call writer under the caller’s capsule direct page. Use DBR $06 for absolute low WRAM.

```asm
; Source    M   X   Instruction       Interpretation
04:D217   8   8   LDA #$B8
04:D219   8   8   STA $0A7B         ; Save $B8 at player +$A3.
04:D21C   8   8   LDA #$80
04:D21E   8   8   TRB $0A7D         ; Clear the substate override flag at +$A5. Bits zero through six survive.
04:D221   8   8   RTL
```

### 04:A106

On the first player visit set substate one and initialize the animation without advancing it.

```asm
; Source    M   X   Instruction       Interpretation
04:A106   8   8   LDX $03
04:A108   8   8   BNE $04:A111      ; A nonzero substate checks the marker before touching the animation clock.
04:A10A   8   8   INC $03           ; Increment the zero substate.
04:A10C   8   8   LDA #$84
04:A10E   8   8   JMP $B8F4         ; Selector $84 resolves to the script described by the capsule pose extraction.
```

### 04:A111

A negative marker has priority over its low bit.

```asm
; Source    M   X   Instruction       Interpretation
04:A111   8   8   LDA $0F           ; Test the old +$0F marker with LDA.
04:A113   8   8   BPL $04:A118
04:A115   8   8   JMP $A6EA         ; Tail jump resets the player action and substate. A synthetic $81 marker also exits without requesting a crystal.
```

### 04:A118

Advance the animation after processing the old marker.

```asm
; Source    M   X   Instruction       Interpretation
04:A118   8   8   LSR A             ; Shift the old marker’s low bit into carry.
04:A119   8   8   BCC $04:A124      ; Zero skips both requests.
04:A11B   8   8   LDA #$1D
04:A11D   8   8   JSL $01802B       ; Issue command $1D.
04:A121   8   8   JSR $B127         ; Request transfer $16 before the scene32 allocation. No branch here retries a failed allocation.
04:A124   8   8   JMP $B8FB         ; The animation step replaces the marker even if no child was allocated.
```

## Sources

- `docs/parity/native-code/x3/x3-capsule.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-player-states.md`
- `docs/parity/native-code/x3/x3-boss-victory.md`
- `docs/parity/native-code/x3/x3-pool-f527-39.md`
- `docs/parity/native-code/x3/x3-actor-hamma-hamma.md`
- `docs/parity/armor-capsules.md`
- `XSharp/Engine/Entities/Objects/ArmorCapsule.cs`
- `XSharp/Engine/Entities/Effects/X3CapsuleCrystalEffect.cs`
- `XSharp/Engine/Players/X3CapsulePlayerAnimation.cs`
- `tools/parity/test_x1_bank03.py`

## Open questions

- Regression. test_x3_player_requests.py places the stage 6 body at its table position (1344,1922), with a waiting player at (1344+119/256,1933+69/256). The t0 pass leaves action $1E/04 and request $B8. The player holds image $50 from t1 to t58. Marker one is visible after t9. At t10 $04:B127 stores type $10 and subtype $22, copies only integer position, and updates $7F:839B/$7F:829B. The later $02:F263 visit in that same pass clears the subtype and installs group $A3. Display requests run t11 through t18. The child clears at t19.
- The allocator tests a full header word. Artificially occupying only header high bytes leaves the dispatch low bytes zero. With 39 occupied records the request reaches $1CF8. With 40 it fails, leaves the resource pair unchanged and does not retry over the remaining pose even after a vacancy. With only $1F29 asserted, allocation succeeds but the restricted sweep skips the new positive header. The first ordinary pass then initializes it. Compare X1 test_x1_bank03.py for the single crystal marker under a full pool.
- The previous pose extraction in docs/parity/armor-capsules.md predicts the same t10 and t59. X3CapsulePlayerAnimation tests the preceding marker, and X3CapsuleCrystalEffect requests same-update initialization. ArmorCapsule.AdvanceCelebration allocates through the engine entity manager. Check the separate 40-slot limit and a restricted scene pass before claiming capacity parity. The body remains in release phase at t59. No earlier reward sequence is simulated.

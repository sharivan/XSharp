# X2 — Crystal Snail ejection hold, effect allocation and alternate landing paths

Entry `$07:BBA2` at file offset `$03BBA2` in the unheadered image. X2 USA. D selects type 3 ID $1D and DBR=$06. The actor wrapper at $00:D211 copies integer X and Y to +$22 and +$24 and clears the display sign before each byte-width dispatch. During combat action $12, the count at +$33 has already been decremented on the route to $07:BBA2. Only positive multiples of 16 during that countdown request the periodic cue. The effect is requested when the count begins and the physical shell only after it expires. The existing x2-crystal-snail note owns the countdown, launch choice and shell constructor. The ordinary wall response is in x2-shared-08df87.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $1D at D | +$03 | 1 | Even subphase, selected before the shared contact tail. | `07:BB4F`, `07:BB60`, `07:BB73`, `07:BBE5` |
| Type 3 ID $1D at D | +$0F | 1 | Marker bit six starts the hold, bit seven ends alternate landing. | `07:BB6D`, `07:BBFA` |
| Type 3 ID $1D at D | +$2B | 1 | Bit two floor result. | `07:BBDD`, `07:BBDF` |
| Type 3 ID $1D at D | +$33 | 1 | Remaining hold visits and initial effect duration. | `07:BB77`, `07:BBA2`, `07:BF76` |
| Type 3 ID $1D at D | +$39 | 1 | Facing bit forwarded to the effect. | `07:BF89` |
| Type 3 ID $1D at D | +$3A | 1 | Separation flag set on the first ejection turn. | `07:BB64` |
| Small effect X | +$00 | 1 | Occupancy byte. | `07:BF6E` |
| Small effect X | +$02 | 1 | Initial action. | `07:BF7D` |
| Small effect X | +$05 | 2 | Integer X from actor. | `07:BF92` |
| Small effect X | +$08 | 2 | Integer Y from actor. | `07:BF97` |
| Small effect X | +$0A | 2 | ID and subtype bytes. | `07:BF73`, `07:BF82` |
| Small effect X | +$11 | 1 | Attributes and pending facing. | `07:BF8B` |
| Small effect X | +$1F | 1 | Copied hold duration. | `07:BF78` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:BB52` | `5E BB` | `07` | `07:BB5E` | `07:BB4F` | Ejection phase $00. |
| `07:BB54` | `6D BB` | `07` | `07:BB6D` | `07:BB4F` | Ejection phase $02. |
| `07:BB58` | `AF BB` | `07` | `07:BBAF` | `07:BB4F` | Ejection phase $06. |
| `07:BB5A` | `DD BB` | `07` | `07:BBDD` | `07:BB4F` | Ejection phase $08. |
| `07:BB5C` | `FA BB` | `07` | `07:BBFA` | `07:BB4F` | Ejection phase $0A. |
| `07:BB69` | `90 C6 08` | encoded | `08:C690` | `07:BB68` | Select animation five. |
| `07:BB7A` | `68 BF` | `07` | `07:BF68` | `07:BB79` | Transfer to the small-object request. |
| `07:BB7D` | `73 C6 08` | encoded | `08:C673` | `07:BB7C` | Continue animation five and return without recomputing the marker. |
| `07:BBAB` | `1E 85 00` | encoded | `00:851E` | `07:BBAA` | Queue command $72 before returning. |
| `07:BBEA` | `1E 85 00` | encoded | `00:851E` | `07:BBE9` | Queue landing command nine. |
| `07:BBF0` | `90 C6 08` | encoded | `08:C690` | `07:BBEF` | Select body animation thirteen. |
| `07:BBF4` | `19 D9 00` | encoded | `00:D919` | `07:BBF3` | Apply gravity even on the transition. |
| `07:BBF8` | `8E BD` | `07` | `07:BD8E` | `07:BBF7` | Transfer to the vertical speed limiter. |
| `07:BBFF` | `AA BE` | `07` | `07:BEAA` | `07:BBFE` | Choose pursuit from the stored pointer and frame parity. |
| `07:BC02` | `73 C6 08` | encoded | `08:C673` | `07:BC01` | Advance body animation thirteen. |
| `07:BF69` | `97 DA 00` | encoded | `00:DA97` | `07:BF68` | Request a zero word header in the $1818..$1D17 pool. The allocator returns M8/X16. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:BB4F

Link the remaining ejection words to the established phase dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
07:BB4F   8   8   JMP ($BB52,X)     ; X holds +$03. The countdown word is already in x2-crystal-snail.
```

### 07:BB5E

Mark separation before requesting the first animation.

```asm
; Source    M   X   Instruction       Interpretation
07:BB5E   8   8   LDA #$02
07:BB60   8   8   STA $03           ; Phase two waits on the marker.
07:BB62   8   8   LDA #$80
07:BB64   8   8   TSB $3A           ; Set bit seven even before a shell exists.
07:BB66   8   8   LDA #$05
07:BB68   8   8   JSL $08C690       ; Select animation five.
07:BB6C   8   8   RTS
```

### 07:BB6D

Wait for the cue and then request the companion effect.

```asm
; Source    M   X   Instruction       Interpretation
07:BB6D   8   8   BIT $0F           ; BIT exposes marker bit six in V.
07:BB6F   8   8   BVC $07:BB7C      ; A missing marker only advances animation.
07:BB71   8   8   LDA #$04
07:BB73   8   8   STA $03           ; Select the hold.
07:BB75   8   8   LDA #$5A
07:BB77   8   8   STA $33           ; Load 90 before allocation.
07:BB79   8   8   JMP $BF68         ; Transfer to the small-object request.
```

### 07:BB7C

Advance the marker program.

```asm
; Source    M   X   Instruction       Interpretation
07:BB7C   8   8   JSL $08C673       ; Continue animation five and return without recomputing the marker.
07:BB80   8   8   RTS
```

### 07:BBA2

Handle nonzero countdown visits.

```asm
; Source    M   X   Instruction       Interpretation
07:BBA2   8   8   LDA $33           ; Read the remaining count after $07:BB81.
07:BBA4   8   8   AND #$0F          ; Test its low nibble.
07:BBA6   8   8   BNE $07:BBAE      ; Suppress the cue unless the count is divisible by sixteen.
07:BBA8   8   8   LDA #$72
07:BBAA   8   8   JSL $00851E       ; Queue command $72 before returning.
07:BBAE   8   8   RTS               ; The zero-count case bypasses this entire block.
```

### 07:BBDD

Alternate falling continuation at offset eight.

```asm
; Source    M   X   Instruction       Interpretation
07:BBDD   8   8   LDA $2B           ; Read prior terrain.
07:BBDF   8   8   BIT #$04          ; Isolate the floor bit.
07:BBE1   8   8   BEQ $07:BBF3      ; Without floor, continue integrating.
07:BBE3   8   8   LDA #$0A
07:BBE5   8   8   STA $03           ; Select offset ten.
07:BBE7   8   8   LDA #$09
07:BBE9   8   8   JSL $00851E       ; Queue landing command nine.
07:BBED   8   8   LDA #$0D
07:BBEF   8   8   JSL $08C690       ; Select body animation thirteen.
07:BBF3   8   8   JSL $00D919       ; Apply gravity even on the transition.
07:BBF7   8   8   JMP $BD8E         ; Transfer to the vertical speed limiter.
```

### 07:BBFA

Alternate landing animation completion.

```asm
; Source    M   X   Instruction       Interpretation
07:BBFA   8   8   LDA $0F           ; Read the sign marker.
07:BBFC   8   8   BPL $07:BC01      ; A nonterminal program advances once.
07:BBFE   8   8   JMP $BEAA         ; Choose pursuit from the stored pointer and frame parity.
```

### 07:BC01

Continue the alternate landing script.

```asm
; Source    M   X   Instruction       Interpretation
07:BC01   8   8   JSL $08C673       ; Advance body animation thirteen.
07:BC05   8   8   RTS
```

### 07:BF68

Allocate the small effect before any shell exists.

```asm
; Source    M   X   Instruction       Interpretation
07:BF68   8   8   JSL $00DA97       ; Request a zero word header in the $1818..$1D17 pool. The allocator returns M8/X16.
```

### 07:BF6C

Initialize the selected slot.

```asm
; Source    M   X   Instruction       Interpretation
07:BF6C   8  16   BNE $07:BF9A      ; Failure leaves byte A and word X and skips all initialization.
07:BF6E   8  16   INC $0000,X       ; Increment the low occupancy byte.
07:BF71   8  16   LDA #$10
07:BF73   8  16   STA $000A,X       ; Select small ID $10.
07:BF76   8  16   LDA $33
07:BF78   8  16   STA $001F,X       ; Copy the initial hold count.
07:BF7B   8  16   LDA #$0E
07:BF7D   8  16   STA $0002,X       ; Select the effect action $0E.
07:BF80   8  16   LDA #$0F
07:BF82   8  16   STA $000B,X       ; Store subtype $0F.
07:BF85   8  16   LDA $11
07:BF87   8  16   AND #$30          ; Preserve attribute bits four and five.
07:BF89   8  16   ORA $39           ; Add pending facing.
07:BF8B   8  16   STA $0011,X       ; Store the effect flags.
```

### 07:BF8E

Copy whole pixels only.

```asm
; Source    M   X   Instruction       Interpretation
07:BF8E   8  16   REP #$20          ; Widen A.
07:BF90  16  16   LDA $05
07:BF92  16  16   STA $0005,X       ; Copy body X to the small slot.
07:BF95  16  16   LDA $08
07:BF97  16  16   STA $0008,X       ; Copy body Y.
```

### 07:BF9A

Converge after success or exhaustion.

```asm
; Source    M   X   Instruction       Interpretation
07:BF9A  16  16   SEP #$30          ; Success arrives in M16/X16 and failure in M8/X16. Both leave M8/X8.
07:BF9C   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-boss-damage.md`
- `docs/parity/native-code/x2/x2-shared-07bd72.md`
- `docs/parity/native-code/x2/x2-shared-07bd97.md`
- `docs/parity/native-code/x2/x2-shared-07bdb4.md`
- `docs/parity/native-code/x2/x2-crystal-snail.md`
- `docs/parity/native-code/x2/x2-service-07bdc6.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/parity/native-code/x2/x2-shared-07be83.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-12.md`
- `docs/parity/native-code/x2/x2-terrain-slopes.md`
- `MegaEDXCore/Research/mmx2-crystal-snail.json`
- `docs/bosses/encounters/X2-CrystalSnail.md`
- `docs/bosses/review/X2-CrystalSnail.md`
- `docs/bosses/review/crystal-snail/README.md`
- `docs/bosses/review/crystal-snail/Contact.md`
- `docs/bosses/review/crystal-snail/Timing.md`
- `docs/bosses/review/crystal-snail/Shell.md`
- `XSharp.Bosses.X2/Controllers/CrystalSnailContact.cs`
- `XSharp.Tests/X2CrystalSnailContactTests.cs`
- `XSharp.Bosses.X2/Controllers/CrystalSnailControl.cs`
- `XSharp.Bosses.X2/Controllers/CrystalSnailTerrain.cs`
- `XSharp.Bosses.X2/CrystalSnail.cs`
- `XSharp.Tests/X2CrystalSnailTerrainTests.cs`
- `XSharp.Tests/X2CrystalSnailControlTests.cs`
- `docs/parity/native-code/x2/x2-shared-08df87.md`
- `docs/parity/native-code/x2/x2-actor-mecha-arm.md`
- `tools/parity/test_x2_bank07_snail_contact.py`

## Open questions

- At t0 in the contact fixture a pose-two Magnet Mine reaches the exposed body. The next dispatch sets bit seven before checking contacts. The marker at t10 selects the hold and requests the separate small effect. With a free slot, $1818 has ID $10, subtype $0F, state $0E, hold 90 and position (5584,681) immediately after the body call. A pool containing forty nonzero word headers prevents creation without preventing the phase change. The $07:BBA2 branch operates after the decrement, so a forced count 17 cues at 16 and the next visit at 15 does not. The final 1→0 transition takes the launch route.
- The shell request uses a distinct eight-slot projectile pool. With that pool full, launch still selects phase six. In the directed test an older $1F56=$1458 remains unchanged. This does not establish saturation in a normal room. The managed CrystalSnail and CrystalSnailControl instead retain a virtual shell in that case.
- The ordinary impact writes phase eight and a pending loss. The owner then runs $07:C007 before dispatching another turn, so a surviving body instead starts recoil on its next visit. The landing and terminal continuations here have direct-entry controls only. Their ordinary reachability and any presentation effect of a failed small allocation are unresolved.

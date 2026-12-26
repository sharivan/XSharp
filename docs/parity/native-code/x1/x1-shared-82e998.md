# X1 — Single road slab, byte-indexed release and conditional BRK boundary

X1 USA v1.0, $82:E998 at headerless file offset $016998. The release overlap uses the low byte of the last small-effect search result. It does not reload the word player index. Five stage 00 single placements in isolated tests all reach the release with carry clear even while the standing player touches the top edge. A synthetic low-WRAM alias can return carry set. In that case $82:E99B consumes one immediate byte and $82:E99D decodes as BRK. No ordinary release was observed taking that branch.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D = $1628 in the slab fixture | +$01 | 1 | State two until release, then four for falling. | `82:E989`, `82:E98B` |
| D = $1628 in the slab fixture | +$0B | 1 | Slab parameter used for the second debris burst. | `82:E98D` |
| D = $1628 in the slab fixture | +$20 | 2 | Local collision pointer. The release reads only the low byte in Y. | `84:9C0F` |
| DBR $86 plus byte X | $0020 | 1 | Low-WRAM alias, one of $28, $48, $68, $88, $A8, $C8, $E8 or $0108. | `84:9C16` |
| Low WRAM | $0BD3 | 1 | Floor flags. Also sampled in the warning pass with a real player pointer. | `82:E9F1`, `82:E998` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `82:E9EC` | `0E 9C 84` | encoded | `84:9C0E` | `82:E9EB` | Read two full descriptor words. This is the setup path. |
| `82:EA7F` | `D3 82 82` | encoded | `82:82D3` | `82:EA7E` | Search 31 compact slots. Successful X is the address of a slot, failed X is $1D08. |
| `82:E990` | `55 EA` | `82` | `82:EA55` | `82:E98F` | Allocate up to eight additional pieces. |
| `82:E993` | `0E 9C 84` | encoded | `84:9C0E` | `82:E992` | No REP or LDX between the burst's SEP and this call. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 82:E9E6

Contrast the warning test in x1-pool-f336-09. D is the $30-byte slab, DBR $86, binary mode and byte registers on entry.

```asm
; Source    M   X   Instruction       Interpretation
82:E9E6   8   8   REP #$10
82:E9E8   8  16   LDX #$0BA8        ; Explicit player base, X16.
82:E9EB   8  16   JSL $849C0E       ; Read two full descriptor words. This is the setup path.
82:E9EF   8  16   BCC $82:EA24      ; Carry clear rejects.
82:E9F1   8  16   LDA $0BD3         ; Require floor bit two. A subsequent strict horizontal distance threshold also applies.
82:E9F4   8  16   AND #$04
82:E9F6   8  16   BEQ $82:EA24
```

### 82:EA7A

Second burst in x1-pool-f3cf-23. Entry M16 and byte indexes. Only the loop head, back edge and epilogue matter to the return contract.

```asm
; Source    M   X   Instruction       Interpretation
82:EA7A  16   8   LDY #$07          ; Seven down through zero.
82:EA7C  16   8   SEP #$20
82:EA7E   8   8   JSL $8282D3       ; Search 31 compact slots. Successful X is the address of a slot, failed X is $1D08.
82:EA82   8   8   BNE $82:EAB8      ; Either failure or the last successful draw eventually reaches $82:EAB8.
```

### 82:EAB5

Successful loop tail and both exit cases. D remains the slab.

```asm
; Source    M   X   Instruction       Interpretation
82:EAB5  16  16   DEY               ; The next successful iteration can change X again.
82:EAB6  16  16   BPL $82:EA7C      ; Underflow means eight successful writes.
82:EAB8  16  16   SEP #$30          ; Truncate X and Y to bytes, including X from an unsuccessful search.
82:EABA   8   8   STZ $19           ; STZ does not repopulate X.
82:EABC   8   8   RTS
```

### 82:E989

The presentation service has restored byte widths after the patch program.

```asm
; Source    M   X   Instruction       Interpretation
82:E989   8   8   INC $01
82:E98B   8   8   INC $01           ; Advance from state two to four.
82:E98D   8   8   LDY $0B
82:E98F   8   8   JSR $EA55         ; Allocate up to eight additional pieces.
82:E992   8   8   JSL $849C0E       ; No REP or LDX between the burst's SEP and this call.
82:E996   8   8   BCC $82:E9A3      ; C clear lands on the existing RTL at $82:E9A3. All five normal fixtures do this.
```

### 84:9C0E

Shared overlap service decoded here under the actual release call widths.

```asm
; Source    M   X   Instruction       Interpretation
84:9C0E   8   8   PHY               ; Push one Y byte.
84:9C0F   8   8   LDY $20           ; Only the slab descriptor low byte $55 is loaded.
84:9C11   8   8   BNE $84:9C16
84:9C13   8   8   PLY
84:9C14   8   8   CLC               ; An absent local descriptor would also return a miss.
84:9C15   8   8   RTL
```

### 84:9C16

Second descriptor.

```asm
; Source    M   X   Instruction       Interpretation
84:9C16   8   8   LDY $0020,X       ; Read one byte at DBR:$0020 + X. X cannot still be the player base.
84:9C19   8   8   BNE $84:9C1E      ; Nonzero enters overlap with byte indexes.
84:9C1B   8   8   PLY
84:9C1C   8   8   CLC               ; All 32 prefix-occupancy cases with the prepared foreground return here.
84:9C1D   8   8   RTL
```

### 84:9D01

Return from the nonzero-descriptor path.

```asm
; Source    M   X   Instruction       Interpretation
84:9D01   8   8   SEP #$20          ; A8 on exit. Index width is unchanged.
84:9D03   8   8   PLD
84:9D04   8   8   PLX
84:9D05   8   8   PLY               ; Neither restoration changes carry.
84:9D06   8   8   RTL
```

### 82:E998

Carry-set continuation reached by the synthetic alias test. The test stops before the third instruction.

```asm
; Source    M   X   Instruction       Interpretation
82:E998   8   8   LDA $0BD3         ; Read the player floor flags only now.
82:E99B   8   8   AND #$04          ; A is eight bits. The immediate is $04, leaving the following $00 as the next opcode.
82:E99D   8   8   BRK #$85          ; BRK with signature $85. Static boundary only. No word AND or store to +$2C is justified by this decoded path.
```

## Sources

- `docs/parity/native-code/x1/x1-pool-f336-09.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-23.md`
- `XSharp.Enemies.X1/Enemies/Functional/HighwayCollapseMotion.cs`
- `XSharp.Enemies.X1/Enemies/Functional/HighwayCollapse.cs`
- `XSharp.Tests/HighwayCollapseMotionTests.cs`
- `tools/parity/native_placements.py`
- `tools/parity/test_x1_bank81_effects.py`
- `tools/parity/test_x1_bank82_successors.py`

## Open questions

- Regression case. Initialize the first slab at (3984,386) and the standing player at (3984,345) with $0BD3 = 4. Hold the player still. Visit 2 arms 30, visit 32 changes the foreground and releases without setting +$2C or $0BD4. Visit 33 moves down 48 subpixels and sets them to 1 and 4. Vary initial occupied small slots from zero to 31. Separately, six occupied slots and synthetic coordinates at $00ED and $00F0 with $0108 = $55 admit the byte-mask branch.
- HighwayCollapseMotion.Release sets CarryPlayer and PlayerContact immediately on landed overlap. The probe shows a one-visit flag difference on this fixture. The class comment cites USA 1.1. This evidence uses the pinned USA 1.0 image. A flag difference does not establish a displacement difference.
- The alias fixture deliberately supplies low WRAM geometry. It does not prove a real stage can reach BRK. The probe never executes that exception and does not interpret the following bytes as ordinary control flow. Full scheduler state, joined-section releases and other games need separate measurements.

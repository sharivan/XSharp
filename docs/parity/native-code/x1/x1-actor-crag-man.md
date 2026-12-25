# X1 — Crag Man landing debris, rock handoff and fragment speeds

X1 USA 1.0, header revision $00, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. Enemy $34 has five stage 02 placements matching ROM records $85887D, $858885, $858895, $85889D and $8588A5. The first landing attempts three preset and five randomized effects. The fatal path attempts four preset and eight randomized effects after the common destruction and drop calls. These type 1 children clear their +$0C word. The falling rock uses a separate projectile pool and a direct receiver link. Each successful randomized body effect consumes three draws after allocation. Thrown-rock breakup instead spends two draws before each of four attempts. The latter uses the full returned accumulator for velocity, which differs from the committed seed used by CragManRock.BreakIntoFragments.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Enemy $34, 64-byte direct page | +$01 | 1 | Even offsets from $00 through $0E select the eight phase words in bank $83. | `83:D860`, `83:D862`, `83:D8FD`, `83:D924`, `83:D972`, `83:D998`, `83:D9FA`, `83:DA1C` |
| Enemy $34, 64-byte direct page | +$02 | 1 | Second-contact latch in phase six, cleared on entry to phase eight. In phase $0E it prevents repeated throws even if allocation fails. | `83:D953`, `83:D965`, `83:D974`, `83:DA39`, `83:DA43`, `83:DA90` |
| Enemy $34, 64-byte direct page | +$03 | 1 | Support state. Zero probes for floor. A miss sets nonzero for integration on a later dispatch. | `83:D967`, `83:DB67`, `83:DB75`, `83:DB96` |
| Enemy $34, 64-byte direct page | +$0B | 1 | Reply from the falling rock. Zero waits, positive one signals catch, negative $80 reports loss. | `83:DA02`, `83:DA14`, `83:DA18`, `83:A7DC`, `83:A7FC` |
| Enemy $34, 64-byte direct page | +$0F | 1 | Sequence flags. Bit $80 marks completion. A low-nibble event latches a throw. | `83:D96C`, `83:D992`, `83:DA3D`, `83:DA82` |
| Enemy $34, 64-byte direct page | +$11 | 1 | Bit $40 selects the right launch offset and reverses preset debris X and horizontal speed. The fatal path toggles it between batches. | `83:D890`, `83:DA60`, `83:DA66`, `83:DAC1`, `83:DADF` |
| Enemy $34, 64-byte direct page | +$1C | 2 | Signed vertical speed in 1/256 pixel per update with upward positive. The first landing negates and shifts twice. | `83:D92E`, `83:D936`, `83:DB7B` |
| Enemy $34, 64-byte direct page | +$20 | 2 | Collision record offset $D024 before the first sequence-end transition and $D02E afterward. | `83:D8E1`, `83:D981` |
| Enemy $34, 64-byte direct page | +$27 | 1 | Temporary $7F health during entry. Replaced by eight on entering reload. | `83:D8D0`, `83:D90B`, `83:D94C`, `83:D987`, `83:D98C`, `83:D9A6` |
| Enemy $34, 64-byte direct page | +$2B | 1 | Floor contact mask $04 drives both arrival contacts and independent support checks. | `83:D916`, `83:D95F`, `83:DB6F`, `83:DB90` |
| Enemy $34, 64-byte direct page | +$34 | 1 | Batch counter. Presets spend it in descending order. Random creation attempts five on landing or eight on death. | `83:D87D`, `83:D886`, `83:D897`, `83:D93E`, `83:D945`, `83:DAFA`, `83:DB60` |
| Enemy $34, 64-byte direct page | +$35 | 1 | Eligible reload updates, rearmed to 30 after the RNG gate regardless of projectile capacity. | `83:D99C`, `83:D9B3`, `83:DA08` |
| Enemy $34, 64-byte direct page | +$3A | 1 | Preset starting row. Zero at landing, three and then four on death. The selected row is base plus remaining minus one. | `83:D87F`, `83:D88A`, `83:D93A`, `83:DAB1`, `83:DAB4` |
| Projectile $17, 64-byte direct page | +$01 | 1 | Phase offsets 0, 2 and 4 select initialization, falling and aimed movement. | `83:A73E`, `83:A740`, `83:A766`, `83:A7AD` |
| Projectile $17, 64-byte direct page | +$02 | 1 | Nonzero suppresses checks and loss replies after detachment from an inactive receiver. | `83:A7C7`, `83:A7E5`, `83:A7F2` |
| Projectile $17, 64-byte direct page | +$0B | 1 | Zero initializes falling. A thrown rock starts at $17 then stores the computed raw aim angle before local clamping. | `83:D9CF`, `83:DA53`, `83:A760`, `83:A76C` |
| Projectile $17, 64-byte direct page | +$0C | 2 | Receiver address written from TDC only on falling spawn. The update checks activity and collision before writing the reply. | `83:D9E3`, `83:D9E4`, `83:A7CD`, `83:A7CF`, `83:A7D4`, `83:A7F8` |
| Projectile $17, 64-byte direct page | +$39 | 2 | Random horizontal fragment magnitude from ten bits plus $0100 before applying sign. | `83:A869`, `83:A89D`, `83:A8A5` |
| Projectile $17, 64-byte direct page | +$3B | 2 | Initial upward bonus $0300 or zero, overwritten by the result of adding nine random bits. | `83:A824`, `83:A826`, `83:A844`, `83:A873`, `83:A875`, `83:A8A8` |
| Effect $2B, 32-byte direct page | +$0B | 1 | Subtype indexes a four-byte row. After initialization the slot address supplies a parity bit at this same offset. | `83:DABB`, `83:DB21`, `83:A887`, `83:F94D`, `83:F9AC`, `83:F9E5` |
| Effect $2B, 32-byte direct page | +$0C | 2 | Optional Y limit, cleared by all three writers here. The normal body debris carries no receiver pointer. | `83:DAF5`, `83:DB53`, `83:A8B7`, `83:F9B7`, `83:F9B9` |
| Effect $2B, 32-byte direct page | +$10 | 1 | Age counter. Its parity and slot parity select the alternating visibility calls. | `83:F97C`, `83:F9CE`, `83:F9E2`, `83:F9E4` |
| Effect $2B, 32-byte direct page | +$1A | 4 | Signed horizontal and vertical velocity words in 8.8 fixed point. | `83:DAEC`, `83:DAF2`, `83:DB38`, `83:DB46`, `83:A8A5`, `83:A8AA` |
| Effect $2B, 32-byte direct page | +$1E | 2 | Vertical acceleration $40 followed by horizontal acceleration zero. | `83:DAA6`, `83:DAAB`, `83:DB58`, `83:DB5D`, `83:A88A`, `83:A88F` |
| ROM with DBR $86 | $D038 | 48 | Four parallel six-word arrays for signed X, Y, VX and VY at $D038, $D044, $D050 and $D05C. Positions use pixels and velocities use subpixels per update. Valid emitted indices are zero through five. | `83:DAC7`, `83:DAD6`, `83:DAE3`, `83:DAEF` |
| ROM with DBR $86 | $D068 | 6 | Preset subtype lookup. Landing requests $17, $16, $15. Death requests $1D, $1C, $1B and the mirrored $1C. | `83:DAB8`, `83:DABB` |
| ROM with DBR $86 | $D06E | 64 | Sixteen horizontal magnitudes then sixteen upward speeds at $D08E, using even byte offsets from zero through $1E. | `83:DB2F`, `83:DB43` |
| ROM with DBR $86 | $D0AE | 16 | Random child subtype lookup indexed by the low nibble of hidden B after the first draw. Outputs are $18 through $1A. | `83:DB1A`, `83:DB1B`, `83:DB1E` |
| WRAM | $0BA6 | 2 | Committed RNG seed. The returned accumulator high byte is the low byte of triple the old seed, independently of the committed high byte. | `84:9089`, `84:908E`, `84:9091`, `84:9094`, `84:909B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F95B` | `CB FA` | `80` | `80:FACB` | `80:D55A` | Enemy table $80F8F3 plus twice $34. |
| `80:FACC` | `5C D8 83` | encoded | `83:D85C` | `80:FACB` | Long call to the body controller. |
| `83:D8B2` | `C2 D8` | `83` | `83:D8C2` | `83:D862` | Initialize. |
| `83:D8B4` | `E6 D8` | `83` | `83:D8E6` | `83:D862` | Wait within 80 pixels. |
| `83:D8B6` | `0E D9` | `83` | `83:D90E` | `83:D862` | Drop and rebound. |
| `83:D8B8` | `4F D9` | `83` | `83:D94F` | `83:D862` | Wait for second contact and sequence completion. |
| `83:D8BA` | `8A D9` | `83` | `83:D98A` | `83:D862` | Finish unfolding. |
| `83:D8BC` | `AF D9` | `83` | `83:D9AF` | `83:D862` | Reload. |
| `83:D8BE` | `0D DA` | `83` | `83:DA0D` | `83:D862` | Receive a reply. |
| `83:D8C0` | `2E DA` | `83` | `83:DA2E` | `83:D862` | Throw once. |
| `80:F7C1` | `67 F8` | `80` | `80:F867` | `80:D4FD` | Projectile table $80F793 plus twice $17. |
| `80:F868` | `3E A7 83` | encoded | `83:A73E` | `80:F867` | Long call to the rock. |
| `83:A743` | `49 A7` | `83` | `83:A749` | `83:A740` | Initialize the rock. |
| `83:A745` | `BF A7` | `83` | `83:A7BF` | `83:A740` | Falling and linked. |
| `83:A747` | `03 A8` | `83` | `83:A803` | `83:A740` | Aimed flight. |
| `80:F425` | `22 F5` | `80` | `80:F522` | `80:D36F` | Effect table $80F3CF plus twice $2B. |
| `80:F523` | `45 F9 83` | encoded | `83:F945` | `80:F522` | Long call to the shared debris controller. |
| `83:D882` | `93 DA` | `83` | `83:DA93` | `83:D881` | First fatal preset batch. |
| `83:D893` | `93 DA` | `83` | `83:DA93` | `83:D892` | Mirrored fatal preset. |
| `83:D89A` | `01 DB` | `83` | `83:DB01` | `83:D899` | Fatal random batch. |
| `83:D941` | `93 DA` | `83` | `83:DA93` | `83:D940` | Landing preset batch. |
| `83:D948` | `01 DB` | `83` | `83:DB01` | `83:D947` | Landing random batch. |
| `83:D96A` | `67 DB` | `83` | `83:DB67` | `83:D969` | Independent support check. |
| `83:A829` | `5C A8` | `83` | `83:A85C` | `83:A828` | First fragment attempt. |
| `83:D9C2` | `58 83 82` | encoded | `82:8358` | `83:D9C1` | Falling rock allocation. |
| `83:DA46` | `58 83 82` | encoded | `82:8358` | `83:DA45` | Thrown rock allocation. |
| `83:DA94` | `D3 82 82` | encoded | `82:82D3` | `83:DA93` | Preset debris allocation. |
| `83:DB02` | `D3 82 82` | encoded | `82:82D3` | `83:DB01` | Random debris allocation before drawing. |
| `83:DB15` | `86 90 84` | encoded | `84:9086` | `83:DB14` | First draw for the random subtype. |
| `83:A85F` | `86 90 84` | encoded | `84:9086` | `83:A85E` | First draw for the fragment speed. |
| `83:A878` | `D3 82 82` | encoded | `82:82D3` | `83:A877` | Projectile fragments allocate after both draws. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D546

Identify the enemy directory and width contract.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Save integer X before the actor runs.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Save integer Y.
80:D550  16   8   SEP #$20          ; Use byte A with the short indexes selected by the enemy scanner.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear the old high view bit.
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A             ; Double enemy ID $34 to obtain $68.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Program bank $80 supplies the word at $F8F3 plus $68.
```

### 80:FACB

Enter Crag Man.

```asm
; Source    M   X   Instruction       Interpretation
80:FACB   8   8   JSL $83D85C       ; Call the body with a 64-byte enemy slot as direct page.
80:FACF   8   8   RTS
```

### 83:D85C

Dispatch the body and handle lethal contact.

```asm
; Source    M   X   Instruction       Interpretation
83:D85C   8   8   LDA $33
83:D85E   8   8   TSB $11           ; Merge the saved presentation flags before dispatch.
83:D860   8   8   LDX $01
83:D862   8   8   JSR ($D8B2,X)     ; Use +$01 directly as an even offset into eight bank-$83 words.
83:D865   8   8   JSL $849B03       ; Test body contact after the phase routine.
83:D869   8   8   JSL $849B43       ; Check incoming hits.
83:D86D   8   8   BEQ $83:D8A4      ; Zero bypasses hit reactions.
83:D86F   8   8   BPL $83:D8A0      ; A positive result takes the surviving-hit branch. A negative result enters destruction.
83:D871   8   8   JSL $84A4AB       ; Run the common destruction service first.
83:D875   8   8   LDA #$01
83:D877   8   8   JSL $84A37F       ; Request the common drop decision with argument one.
83:D87B   8   8   LDA #$03
83:D87D   8   8   STA $34           ; First preset count is three.
83:D87F   8   8   STA $3A           ; Base three selects rows 5, 4 and 3.
83:D881   8   8   JSR $DA93         ; Attempt the first preset batch.
83:D884   8   8   LDA #$01
83:D886   8   8   STA $34           ; Attempt one more preset child.
83:D888   8   8   LDA #$04
83:D88A   8   8   STA $3A           ; Use row four again.
83:D88C   8   8   LDA $11
83:D88E   8   8   EOR #$40
83:D890   8   8   STA $11           ; Flip bit $40 before repeating it.
83:D892   8   8   JSR $DA93         ; Attempt the mirrored row even if the preceding batch ran out of slots.
83:D895   8   8   LDA #$08
83:D897   8   8   STA $34           ; Set the random batch count to eight.
83:D899   8   8   JSR $DB01         ; Try the random children after both preset calls.
83:D89C   8   8   JML $828387       ; Release the body and its optional link.
```

### 83:D8A0

Handle nonlethal contact and camera retirement.

```asm
; Source    M   X   Instruction       Interpretation
83:D8A0   8   8   LDA #$0E
83:D8A2   8   8   TRB $11           ; Clear bits $0E on the nonfatal hit path.
83:D8A4   8   8   JSL $82806E       ; Run the camera-margin test.
83:D8A8   8   8   BCS $83:D8AE      ; Outside the margin releases the body.
83:D8AA   8   8   JML $8280B4       ; Otherwise update visibility.
```

### 83:D8AE

Offscreen exit.

```asm
; Source    M   X   Instruction       Interpretation
83:D8AE   8   8   JML $828387       ; Release without executing the fatal effect batches.
```

### 83:D8C2

Initialize the waiting body.

```asm
; Source    M   X   Instruction       Interpretation
83:D8C2   8   8   JSL $82827D       ; Common enemy initialization selects phase $02.
83:D8C6   8   8   STZ $28           ; Clear the initial response byte.
83:D8C8   8   8   LDA $11
83:D8CA   8   8   AND #$0E
83:D8CC   8   8   STA $33           ; Remember bits $0E from +$11.
83:D8CE   8   8   LDA #$7F
83:D8D0   8   8   STA $27           ; Use the temporary $7F health value.
83:D8D2   8   8   LDA #$02
83:D8D4   8   8   STA $26           ; Set contact damage two.
83:D8D6   8   8   LDA #$00
83:D8D8   8   8   JSL $848F07       ; Select initial sequence zero.
83:D8DC   8   8   REP #$20
83:D8DE  16   8   LDA #$D024
83:D8E1  16   8   STA $20           ; Set the initial collision record offset to $D024.
83:D8E3  16   8   SEP #$20
83:D8E5   8   8   RTS
```

### 83:D8E6

Trigger on strict integer horizontal proximity.

```asm
; Source    M   X   Instruction       Interpretation
83:D8E6   8   8   REP #$20          ; Select word A for integer X subtraction.
83:D8E8  16   8   LDA $05
83:D8EA  16   8   SEC
83:D8EB  16   8   SBC $0BAD
83:D8EE  16   8   BCS $83:D8F4      ; Negate the difference only when subtraction borrows.
83:D8F0  16   8   EOR #$FFFF
83:D8F3  16   8   INC A
83:D8F4  16   8   CMP #$0050
83:D8F7  16   8   SEP #$20
83:D8F9   8   8   BCS $83:D909      ; A gap of 80 or greater stays in waiting.
83:D8FB   8   8   LDA #$04
83:D8FD   8   8   STA $01           ; Set phase $04. Movement starts on the next visit.
83:D8FF   8   8   STZ $34           ; Clear the batch counter.
83:D901   8   8   LDA #$40
83:D903   8   8   STA $1E           ; Set vertical acceleration to 64 subpixels.
83:D905   8   8   LDA #$FF
83:D907   8   8   STA $2F           ; Set the falling marker.
83:D909   8   8   LDA #$7F
83:D90B   8   8   STA $27           ; Refresh the temporary health byte even when still waiting.
83:D90D   8   8   RTS
```

### 83:D90E

First landing and two separate effect batches.

```asm
; Source    M   X   Instruction       Interpretation
83:D90E   8   8   JSL $8281E8       ; Advance with vertical acceleration.
83:D912   8   8   JSL $8491BE       ; Resolve terrain before inspecting contact.
83:D916   8   8   LDA $2B
83:D918   8   8   AND #$04
83:D91A   8   8   BEQ $83:D94A      ; No floor bit means no impact this update.
83:D91C   8   8   LDA #$06
83:D91E   8   8   JSL $848F07       ; Select sequence six.
83:D922   8   8   LDA #$06
83:D924   8   8   STA $01           ; Enter phase six.
83:D926   8   8   LDA #$20
83:D928   8   8   JSL $8088A2       ; Submit the impact event before rebounding.
83:D92C   8   8   REP #$20
83:D92E  16   8   LDA $1C
83:D930  16   8   EOR #$FFFF
83:D933  16   8   INC A
83:D934  16   8   LSR A
83:D935  16   8   LSR A
83:D936  16   8   STA $1C           ; Store the negated velocity word shifted right twice, truncating the quarter-speed rebound.
83:D938  16   8   SEP #$20
83:D93A   8   8   STZ $3A           ; Start at preset base zero.
83:D93C   8   8   LDA #$03
83:D93E   8   8   STA $34           ; Request three rows, in order 2, 1, 0.
83:D940   8   8   JSR $DA93         ; Create deterministic effects before any random batch.
83:D943   8   8   LDA #$05
83:D945   8   8   STA $34           ; Request five more.
83:D947   8   8   JSR $DB01         ; Only successful random allocations spend RNG here.
83:D94A   8   8   LDA #$7F
83:D94C   8   8   STA $27           ; Keep the temporary health value.
83:D94E   8   8   RTS
```

### 83:D94F

Require second contact and the first sequence end.

```asm
; Source    M   X   Instruction       Interpretation
83:D94F   8   8   JSL $848EEA       ; Advance the rebound sequence.
83:D953   8   8   LDA $02
83:D955   8   8   BNE $83:D969      ; After second contact skip the rebound integrator.
83:D957   8   8   JSL $8281E8       ; Continue the rebound arc.
83:D95B   8   8   JSL $8491BE       ; Resolve terrain.
83:D95F   8   8   LDA $2B
83:D961   8   8   AND #$04
83:D963   8   8   BEQ $83:D985      ; Until a second floor contact, skip the sequence-end transition.
83:D965   8   8   INC $02           ; Latch second contact.
83:D967   8   8   STZ $03           ; Reset the support substate.
83:D969   8   8   JSR $DB67         ; Probe support on the same dispatch.
83:D96C   8   8   LDA $0F
83:D96E   8   8   BPL $83:D985      ; Require bit $80 in +$0F before leaving this phase.
83:D970   8   8   LDA #$08
83:D972   8   8   STA $01           ; Select phase $08.
83:D974   8   8   STZ $02           ; Clear the latch for later use.
83:D976   8   8   LDA #$05
83:D978   8   8   JSL $848F07       ; Start sequence five.
83:D97C   8   8   REP #$20
83:D97E  16   8   LDA #$D02E
83:D981  16   8   STA $20           ; Switch the collision record to $D02E.
83:D983  16   8   SEP #$20
83:D985   8   8   LDA #$7F
83:D987   8   8   STA $27           ; Retain the temporary health value.
83:D989   8   8   RTS
```

### 83:D98A

Wait for a second sequence end before reloading.

```asm
; Source    M   X   Instruction       Interpretation
83:D98A   8   8   LDA #$7F
83:D98C   8   8   STA $27           ; Keep the temporary health value while unfolding.
83:D98E   8   8   JSL $848EEA       ; Advance the sequence.
83:D992   8   8   LDA $0F
83:D994   8   8   BPL $83:D9AC      ; A clear high bit leaves the reload timer uninitialized here.
83:D996   8   8   LDA #$0A
83:D998   8   8   STA $01           ; Set phase $0A.
83:D99A   8   8   LDA #$1E
83:D99C   8   8   STA $35           ; Load the 30-update reload.
83:D99E   8   8   LDA #$10
83:D9A0   8   8   JSL $848F07       ; Select sequence $10.
83:D9A4   8   8   LDA #$08
83:D9A6   8   8   STA $27           ; Set HP to eight.
83:D9A8   8   8   LDA #$03
83:D9AA   8   8   STA $28           ; Set the response byte to three.
83:D9AC   8   8   JMP $DB67         ; In either case run the support check.
```

### 83:D9AF

Gate a falling rock before checking projectile capacity.

```asm
; Source    M   X   Instruction       Interpretation
83:D9AF   8   8   JSL $84AC9B       ; Track the player horizontally. Equal integer X faces right.
83:D9B3   8   8   DEC $35           ; Age the reload byte.
83:D9B5   8   8   BNE $83:DA0A      ; Before expiry go straight to support.
83:D9B7   8   8   JSL $849086       ; Advance RNG on expiry.
83:D9BB   8   8   AND #$0F
83:D9BD   8   8   CMP #$0A
83:D9BF   8   8   BCC $83:DA06      ; Low nibble below ten skips allocation and reloads.
83:D9C1   8   8   JSL $828358       ; Search the projectile pool. Both returns have short A and long indexes.
```

### 83:D9C5

Initialize a receiver-linked rock.

```asm
; Source    M   X   Instruction       Interpretation
83:D9C5   8  16   BNE $83:DA04      ; A full pool bypasses child writes.
83:D9C7   8  16   INC $0000,X       ; Activate the free record.
83:D9CA   8  16   LDA #$17
83:D9CC   8  16   STA $000A,X       ; Set projectile ID $17.
83:D9CF   8  16   STZ $000B,X       ; Subtype zero falls toward the receiver.
83:D9D2   8  16   LDA $11
83:D9D4   8  16   STA $0011,X       ; Copy body flags.
83:D9D7   8  16   LDA $18
83:D9D9   8  16   STA $0018,X       ; Copy the presentation byte at +$18.
83:D9DC   8  16   LDA $16
83:D9DE   8  16   STA $0016,X       ; Copy the selector at +$16.
83:D9E1   8  16   REP #$20
83:D9E3  16  16   TDC
83:D9E4  16  16   STA $000C,X       ; Store the body direct page as a 16-bit receiver link.
83:D9E7  16  16   LDA $05
83:D9E9  16  16   STA $0005,X       ; Copy integer body X.
83:D9EC  16  16   LDA $1E50
83:D9EF  16  16   CLC
83:D9F0  16  16   ADC #$0008
83:D9F3  16  16   STA $0008,X       ; Set integer Y to camera top plus eight.
83:D9F6  16  16   SEP #$20
83:D9F8   8  16   LDA #$0C
83:D9FA   8  16   STA $01           ; Select receive phase $0C.
83:D9FC   8  16   LDA #$07
83:D9FE   8  16   JSL $848F07       ; Start sequence seven.
83:DA02   8  16   STZ $0B           ; Clear the body reply byte after publishing the child.
83:DA04   8  16   SEP #$10          ; Restore byte indexes after either allocator outcome.
```

### 83:DA06

Rearm before the catch or retry.

```asm
; Source    M   X   Instruction       Interpretation
83:DA06   8   8   LDA #$1E
83:DA08   8   8   STA $35           ; Load 30 on random rejection, pool failure and success. The receive and throw phases do not decrement this timer.
83:DA0A   8   8   JMP $DB67         ; Check support independently.
```

### 83:DA0D

Receive a signed rock response.

```asm
; Source    M   X   Instruction       Interpretation
83:DA0D   8   8   JSL $84AC9B       ; Track X while awaiting the rock.
83:DA11   8   8   JSR $DB67         ; Process support before reading the reply.
83:DA14   8   8   LDA $0B
83:DA16   8   8   BEQ $83:DA22      ; Zero waits.
83:DA18   8   8   BMI $83:DA23      ; A negative reply restores reload.
83:DA1A   8   8   LDA #$0E
83:DA1C   8   8   STA $01           ; A positive reply selects phase $0E.
83:DA1E   8   8   JSL $848EEA       ; Advance the existing sequence once on acceptance.
83:DA22   8   8   RTS
```

### 83:DA23

Handle a lost rock.

```asm
; Source    M   X   Instruction       Interpretation
83:DA23   8   8   LDA #$10
83:DA25   8   8   JSL $848F07       ; Return to sequence $10.
83:DA29   8   8   LDA #$0A
83:DA2B   8   8   STA $01           ; Resume phase $0A with the previously loaded timer.
83:DA2D   8   8   RTS
```

### 83:DA2E

Consume the throw event before attempting allocation.

```asm
; Source    M   X   Instruction       Interpretation
83:DA2E   8   8   JSL $84AC9B       ; Refresh facing even during the wind-up.
83:DA32   8   8   JSR $DB67         ; Process loss of support separately.
83:DA35   8   8   JSL $848EEA       ; Advance the sequence first.
83:DA39   8   8   LDA $02
83:DA3B   8   8   BNE $83:DA82      ; A latched attempt goes directly to completion testing.
83:DA3D   8   8   LDA $0F
83:DA3F   8   8   AND #$0F
83:DA41   8   8   BEQ $83:DA92      ; Until a low-nibble event occurs, return.
83:DA43   8   8   INC $02           ; Latch the attempt before allocation. A full pool will not cause a retry.
83:DA45   8   8   JSL $828358       ; Request a new projectile slot. Returns M8 X16.
```

### 83:DA49

Launch a separate aimed rock.

```asm
; Source    M   X   Instruction       Interpretation
83:DA49   8  16   BNE $83:DA80      ; A full pool skips publication.
83:DA4B   8  16   INC $0000,X       ; Activate the slot.
83:DA4E   8  16   LDA #$17
83:DA50   8  16   STA $000A,X       ; Set projectile ID $17.
83:DA53   8  16   STA $000B,X       ; Also set subtype $17, selecting aimed initialization.
83:DA56   8  16   LDA $18
83:DA58   8  16   STA $0018,X       ; Copy +$18.
83:DA5B   8  16   LDA $16
83:DA5D   8  16   STA $0016,X       ; Copy +$16.
83:DA60   8  16   LDA $11
83:DA62   8  16   STA $0011,X       ; Copy current flags.
83:DA65   8  16   ASL A
83:DA66   8  16   ASL A             ; The second shift puts original bit $40 into carry.
83:DA67   8  16   REP #$20
83:DA69  16  16   LDA #$0016
83:DA6C  16  16   BCS $83:DA71      ; Carry set keeps +22. Otherwise use -22.
83:DA6E  16  16   LDA #$FFEA
83:DA71  16  16   CLC
83:DA72  16  16   ADC $05
83:DA74  16  16   STA $0005,X       ; Write integer X only.
83:DA77  16  16   LDA $08
83:DA79  16  16   SEC
83:DA7A  16  16   SBC #$0008
83:DA7D  16  16   STA $0008,X       ; Write integer Y minus eight.
83:DA80  16  16   SEP #$30          ; Restore both byte widths after either outcome.
```

### 83:DA82

Complete a throw only at sequence end.

```asm
; Source    M   X   Instruction       Interpretation
83:DA82   8   8   LDA $0F
83:DA84   8   8   BPL $83:DA92      ; Wait for the sign bit of the sequence flags.
83:DA86   8   8   LDA #$10
83:DA88   8   8   JSL $848F07       ; Select sequence $10.
83:DA8C   8   8   LDA #$0A
83:DA8E   8   8   STA $01           ; Return to reload.
83:DA90   8   8   STZ $02           ; Clear the attempt latch.
83:DA92   8   8   RTS
```

### 83:DB67

Probe support while stationary.

```asm
; Source    M   X   Instruction       Interpretation
83:DB67   8   8   LDA $03
83:DB69   8   8   BNE $83:DB88      ; Nonzero selects the unsupported update.
83:DB6B   8   8   JSL $8491BE       ; Resolve terrain without applying gravity.
83:DB6F   8   8   LDA $2B
83:DB71   8   8   AND #$04
83:DB73   8   8   BNE $83:DB9A      ; A floor bit returns immediately.
83:DB75   8   8   INC $03           ; Arm unsupported motion.
83:DB77   8   8   REP #$20
83:DB79  16   8   STZ $1A           ; Clear horizontal velocity.
83:DB7B  16   8   STZ $1C           ; Clear vertical velocity.
83:DB7D  16   8   SEP #$20
83:DB7F   8   8   LDA #$40
83:DB81   8   8   STA $1E           ; Set vertical acceleration $40.
83:DB83   8   8   LDA #$FF
83:DB85   8   8   STA $2F           ; Set the falling marker. Integration starts later.
83:DB87   8   8   RTS
```

### 83:DB88

Continue falling without replaying the rebound.

```asm
; Source    M   X   Instruction       Interpretation
83:DB88   8   8   JSL $8281E8       ; Apply gravity.
83:DB8C   8   8   JSL $8491BE       ; Resolve terrain.
83:DB90   8   8   LDA $2B
83:DB92   8   8   AND #$04
83:DB94   8   8   BEQ $83:DB9A      ; Stay unsupported until the floor bit reappears.
83:DB96   8   8   STZ $03           ; Clear the support substate.
83:DB98   8   8   STZ $2F           ; Clear the falling marker independently of attack phase.
83:DB9A   8   8   RTS
```

### 83:DA93

Reserve a preset debris slot.

```asm
; Source    M   X   Instruction       Interpretation
83:DA93   8   8   JSL $8282D3       ; First entry has byte indexes. The loop repeats with long indexes. The allocator forces both widths to 16 and returns M8 X16.
```

### 83:DA97

Place predetermined debris rows in descending order.

```asm
; Source    M   X   Instruction       Interpretation
83:DA97   8  16   BNE $83:DAFE      ; Allocation failure ends this batch immediately.
83:DA99   8  16   INC $0000,X       ; Activate the effect.
83:DA9C   8  16   LDA #$2B
83:DA9E   8  16   STA $000A,X       ; Select effect $2B.
83:DAA1   8  16   LDA $11
83:DAA3   8  16   STA $0011,X       ; Copy current facing and flags.
83:DAA6   8  16   STZ $001F,X       ; Clear horizontal acceleration.
83:DAA9   8  16   LDA #$40
83:DAAB   8  16   STA $001E,X       ; Set vertical acceleration to 64.
83:DAAE   8  16   LDA #$00
83:DAB0   8  16   XBA               ; With A short, exchange the loaded zero into hidden B to zero-extend the following index.
83:DAB1   8  16   LDA $3A
83:DAB3   8  16   CLC
83:DAB4   8  16   ADC $34
83:DAB6   8  16   DEC A
83:DAB7   8  16   TAY               ; Row equals +$3A plus remaining +$34 minus one. Observed callers use indices 0 through 5.
83:DAB8   8  16   LDA $D068,Y       ; Look up subtype by byte index.
83:DABB   8  16   STA $000B,X       ; Use the chosen subtype for effect initialization.
83:DABE   8  16   TYA
83:DABF   8  16   ASL A
83:DAC0   8  16   TAY               ; Double the row index to address each signed word array.
83:DAC1   8  16   LDA $11
83:DAC3   8  16   ASL A
83:DAC4   8  16   ASL A             ; Shift parent +$11 bit $40 into carry.
83:DAC5   8  16   REP #$20
83:DAC7  16  16   LDA $D038,Y
83:DACA  16  16   BCC $83:DAD0      ; When clear use the original X displacement. When set negate it.
83:DACC  16  16   EOR #$FFFF
83:DACF  16  16   INC A
83:DAD0  16  16   CLC
83:DAD1  16  16   ADC $05
83:DAD3  16  16   STA $0005,X       ; Write integer parent X plus the signed displacement.
83:DAD6  16  16   LDA $D044,Y
83:DAD9  16  16   CLC
83:DADA  16  16   ADC $08
83:DADC  16  16   STA $0008,X       ; Write parent Y plus the row Y displacement.
83:DADF  16  16   LDA $10
83:DAE1  16  16   ASL A
83:DAE2  16  16   ASL A             ; With word A, shifting +$10 twice also selects bit $40 of +$11.
83:DAE3  16  16   LDA $D050,Y
83:DAE6  16  16   BCC $83:DAEC      ; Apply the same mirroring to horizontal velocity.
83:DAE8  16  16   EOR #$FFFF
83:DAEB  16  16   INC A
83:DAEC  16  16   STA $001A,X       ; Store signed 8.8 horizontal velocity.
83:DAEF  16  16   LDA $D05C,Y
83:DAF2  16  16   STA $001C,X       ; Store the upward velocity without mirroring.
83:DAF5  16  16   STZ $000C,X       ; Zero the effect limit word. This child receives no body pointer.
83:DAF8  16  16   SEP #$20
83:DAFA   8  16   DEC $34           ; Spend one preset entry.
83:DAFC   8  16   BNE $83:DA93      ; Try the next smaller row while entries remain.
83:DAFE   8  16   SEP #$30          ; Restore short A and indexes.
83:DB00   8   8   RTS
```

### 83:DB01

Reserve a randomized debris slot before drawing.

```asm
; Source    M   X   Instruction       Interpretation
83:DB01   8   8   JSL $8282D3       ; The loop can reenter with long indexes. The same allocator returns M8 X16.
```

### 83:DB05

Use exactly three RNG calls per successfully allocated random child.

```asm
; Source    M   X   Instruction       Interpretation
83:DB05   8  16   BNE $83:DB64      ; A failed search stops the batch before drawing.
83:DB07   8  16   INC $0000,X       ; Activate the record.
83:DB0A   8  16   LDA #$2B
83:DB0C   8  16   STA $000A,X       ; Select effect $2B.
83:DB0F   8  16   LDA $11
83:DB11   8  16   STA $0011,X       ; Copy parent flags.
83:DB14   8  16   JSL $849086       ; First draw returns the low byte of three times the previous seed in hidden B.
83:DB18   8  16   LDA #$00
83:DB1A   8  16   XBA               ; The zero load and XBA expose that hidden byte, leaving a zero high byte.
83:DB1B   8  16   AND #$0F
83:DB1D   8  16   TAY
83:DB1E   8  16   LDA $D0AE,Y       ; The low four bits select one of 16 subtype bytes.
83:DB21   8  16   STA $000B,X       ; Store subtype $18, $19 or $1A.
83:DB24   8  16   REP #$20
83:DB26  16  16   JSL $849086       ; Second draw with word A supplies a magnitude index and sign.
83:DB2A  16  16   LSR A             ; Keep bit zero in carry. AND and TAY preserve it.
83:DB2B  16  16   AND #$001E
83:DB2E  16  16   TAY
83:DB2F  16  16   LDA $D06E,Y       ; Index $86D06E by (draw >> 1) & $1E, even offsets 0 through 30.
83:DB32  16  16   BCC $83:DB38      ; A set original bit zero negates the horizontal magnitude.
83:DB34  16  16   EOR #$FFFF
83:DB37  16  16   INC A
83:DB38  16  16   STA $001A,X       ; Store signed horizontal speed.
83:DB3B  16  16   JSL $849086       ; Third draw supplies vertical speed.
83:DB3F  16  16   AND #$001E
83:DB42  16  16   TAY
83:DB43  16  16   LDA $D08E,Y       ; Read $86D08E at draw & $1E.
83:DB46  16  16   STA $001C,X       ; Store positive upward speed.
83:DB49  16  16   LDA $05
83:DB4B  16  16   STA $0005,X       ; Copy integer X with no displacement.
83:DB4E  16  16   LDA $08
83:DB50  16  16   STA $0008,X       ; Copy integer Y.
83:DB53  16  16   STZ $000C,X       ; Clear the optional limit word.
83:DB56  16  16   SEP #$20
83:DB58   8  16   STZ $001F,X       ; No horizontal acceleration.
83:DB5B   8  16   LDA #$40
83:DB5D   8  16   STA $001E,X       ; Vertical acceleration is $40.
83:DB60   8  16   DEC $34           ; Decrement the remaining count only on success.
83:DB62   8  16   BNE $83:DB01      ; Repeat until zero or capacity failure.
83:DB64   8  16   SEP #$30          ; Restore byte widths.
83:DB66   8   8   RTS
```

### 84:9086

Distinguish the returned RNG word from the committed seed.

```asm
; Source    M   X   Instruction       Interpretation
84:9086   8  16   PHP               ; Preserve the incoming status. The caller at $83DB14 enters M8 X16. Word callers also use this helper.
84:9087   8  16   REP #$20
84:9089  16  16   LDA $0BA6
84:908C  16  16   ASL A
84:908D  16  16   CLC
84:908E  16  16   ADC $0BA6         ; Compute three times the old seed modulo 65536.
84:9091  16  16   XBA               ; Move its low byte into B and its high byte into the visible low byte.
84:9092  16  16   SEP #$20
84:9094   8  16   STA $0BA7         ; Commit the high byte of the product.
84:9097   8  16   CLC
84:9098   8  16   ADC $0BA6
84:909B   8  16   STA $0BA6         ; Commit the low byte of old seed plus product high, modulo 256. B still contains product low.
84:909E   8  16   PLP               ; Restore the entry widths without changing the accumulator contents.
```

### 84:909F

Return the RNG accumulator.

```asm
; Source    M   X   Instruction       Interpretation
84:909F   8  16   RTL               ; Widths shown for the first randomized debris draw. PLP restores word A for callers that requested it.
```

### 82:82D3

Find the first free effect record.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8   8   REP #$30          ; Normalize both widths to 16, including word entry from the fragment path.
82:82D5  16  16   LDX #$1928
82:82D8  16  16   LDA $0000,X
82:82DB  16  16   BEQ $82:833B      ; A zero activity and phase word selects the shared success return.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Advance by 32 bytes.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08
82:82E6  16  16   BCC $82:82D8      ; Search 31 slots from $1928 through $1CE8.
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; Full pool returns nonzero with word indexes.
82:82EC   8  16   RTL
```

### 82:833B

Return an available slot.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set Z and short A while leaving the 16-bit address in X.
82:833D   8  16   RTL
```

### 80:D36B

Resolve the active effect selector.

```asm
; Source    M   X   Instruction       Interpretation
80:D36B   8   8   LDA $0A
80:D36D   8   8   ASL A             ; Double the effect ID $2B.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Read $80F425 at offset $56 of the effect table.
```

### 80:F522

Enter the shared debris controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F522   8   8   JSL $83F945       ; Type 1 selector $2B calls $83F945.
80:F526   8   8   RTS
```

### 83:F945

Initialize the common effect from its supplied subtype.

```asm
; Source    M   X   Instruction       Interpretation
83:F945   8   8   LDA $01
83:F947   8   8   BNE $83:F9B5      ; A nonzero phase enters the update loop.
83:F949   8   8   INC $01           ; Mark the initialized record.
83:F94B   8   8   REP #$30
83:F94D  16  16   LDA $0B
83:F94F  16  16   AND #$007F        ; Only the seven low bits of the original subtype select a row.
83:F952  16  16   ASL A
83:F953  16  16   ASL A
83:F954  16  16   TAY               ; Multiply by four for the row stride.
83:F955  16  16   SEP #$20
83:F957   8  16   LDA #$00
83:F959   8  16   XBA
83:F95A   8  16   LDA $E025,Y
83:F95D   8  16   TAX
83:F95E   8  16   LDA $7F8200,X
83:F962   8  16   STA $18           ; Save the runtime property for the selected row.
83:F964   8  16   LDA $11
83:F966   8  16   AND #$70
83:F968   8  16   STA $11           ; Keep bits $70 only.
83:F96A   8  16   LDA $7F8300,X
83:F96E   8  16   AND #$0F
83:F970   8  16   TSB $11           ; Merge four runtime flag bits.
83:F972   8  16   LDA $E028,Y
83:F975   8  16   STA $12           ; Copy row byte three.
83:F977   8  16   LDA $E026,Y
83:F97A   8  16   STA $16           ; Copy row byte one.
83:F97C   8  16   STZ $10           ; Clear the local age.
83:F97E   8  16   REP #$20
83:F980  16  16   BIT $0A           ; Word BIT at +$0A sees the sign bit of subtype +$0B.
83:F982  16  16   BPL $83:F9A3      ; All observed Crag Man subtypes are below $80. They bypass the velocity randomization branch and retain supplied speeds.
```

### 83:F9A3

Replace the subtype with a parity bit for subsequent updates.

```asm
; Source    M   X   Instruction       Interpretation
83:F9A3  16  16   TDC
83:F9A4  16  16   SEC
83:F9A5  16  16   SBC #$1928        ; Subtract the first effect slot address from the current direct page.
83:F9A8  16  16   SEP #$20
83:F9AA   8  16   AND #$20
83:F9AC   8  16   STA $0B           ; Keep bit $20, alternating between consecutive 32-byte slots.
83:F9AE   8  16   LDA $E027,Y       ; Read the sequence selector using the earlier four-byte row offset.
83:F9B1   8  16   JML $848F07       ; Transfer to initialization with short A and long indexes.
```

### 83:F9B5

Check optional rebound and retirement before integration.

```asm
; Source    M   X   Instruction       Interpretation
83:F9B5   8   8   REP #$20
83:F9B7  16   8   LDA $0C
83:F9B9  16   8   BEQ $83:F9CC      ; Crag Man clears +$0C, bypassing this optional Y limit.
83:F9BB  16   8   CMP $08
83:F9BD  16   8   BCS $83:F9CC      ; Otherwise clamp only after Y exceeds the limit.
83:F9BF  16   8   STA $08           ; Snap to the limit.
83:F9C1  16   8   STZ $0C           ; Consume it once.
83:F9C3  16   8   LDA $1C
83:F9C5  16   8   EOR #$FFFF
83:F9C8  16   8   INC A
83:F9C9  16   8   LSR A
83:F9CA  16   8   STA $1C           ; Reverse and halve the incoming vertical magnitude.
83:F9CC  16   8   SEP #$20
83:F9CE   8   8   INC $10           ; Increment age.
83:F9D0   8   8   JSL $82806E       ; Check expanded camera bounds before motion.
83:F9D4   8   8   BCC $83:F9DA      ; Inside proceeds to movement.
83:F9D6   8   8   JML $828398       ; Outside releases the effect.
```

### 83:F9DA

Alternate the visibility call by age and slot parity.

```asm
; Source    M   X   Instruction       Interpretation
83:F9DA   8   8   JSL $828174       ; Subtract the two acceleration bytes from their velocity words and integrate.
83:F9DE   8   8   JSL $848EEA       ; Advance the presentation state.
83:F9E2   8   8   LDA $10
83:F9E4   8   8   LSR A             ; Put the low age bit in carry.
83:F9E5   8   8   LDX $0B
83:F9E7   8   8   BEQ $83:F9ED      ; Even-numbered slots use the complementary test.
83:F9E9   8   8   BCS $83:F9F3      ; Odd-numbered slots skip visibility on odd ages.
83:F9EB   8   8   BRA $83:F9EF      ; Otherwise call visibility.
```

### 83:F9ED

Even slots reach visibility on odd ages.

```asm
; Source    M   X   Instruction       Interpretation
83:F9ED   8   8   BCC $83:F9F3      ; Skip on an even age.
83:F9EF   8   8   JML $8280B4       ; Tail-call the shared visibility routine.
```

### 83:F9F3

Skip only the visibility call.

```asm
; Source    M   X   Instruction       Interpretation
83:F9F3   8   8   RTL               ; Movement and script advancement have already run.
```

### 82:8358

Find an enemy projectile slot.

```asm
; Source    M   X   Instruction       Interpretation
82:8358   8   8   REP #$30          ; Force word widths.
82:835A  16  16   LDX #$1428
82:835D  16  16   LDA $0000,X
82:8360  16  16   BEQ $82:833B      ; Select a free leading word via the shared success exit.
82:8362  16  16   TXA
82:8363  16  16   CLC
82:8364  16  16   ADC #$0040        ; Advance by 64 bytes.
82:8367  16  16   TAX
82:8368  16  16   CPX #$1628
82:836B  16  16   BCC $82:835D      ; There are eight slots at $1428 through $15E8.
82:836D  16  16   SEP #$20
82:836F   8  16   LDA #$01          ; Failure returns nonzero with 16-bit indexes.
82:8371   8  16   RTL
```

### 80:D4F3

Dispatch the projectile in its own pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D4F3  16   8   SEP #$20          ; The position snapshot uses word A before the byte selector.
80:D4F5   8   8   LDA #$80
80:D4F7   8   8   TRB $0E           ; Clear the old visibility bit.
80:D4F9   8   8   LDA $0A
80:D4FB   8   8   ASL A             ; Double ID $17 for directory offset $2E.
80:D4FC   8   8   TAX
80:D4FD   8   8   JMP ($F793,X)     ; Read the veneer word at $80F7C1.
```

### 80:F867

Enter rock projectile $17.

```asm
; Source    M   X   Instruction       Interpretation
80:F867   8   8   JSL $83A73E       ; The falling and aimed variants share this program.
80:F86B   8   8   RTS
```

### 83:A73E

Dispatch the rock by phase.

```asm
; Source    M   X   Instruction       Interpretation
83:A73E   8   8   LDX $01
83:A740   8   8   JMP ($A743,X)     ; Use even offsets 0, 2 and 4 in the three-entry word table.
```

### 83:A749

Initialize the hit record and split falling from aimed motion.

```asm
; Source    M   X   Instruction       Interpretation
83:A749   8   8   REP #$20
83:A74B  16   8   LDA #$C2D5
83:A74E  16   8   STA $20           ; Set the rock collision record.
83:A750  16   8   SEP #$20
83:A752   8   8   LDA #$0C
83:A754   8   8   JSL $848F07       ; Initialize sequence $0C.
83:A758   8   8   LDA #$02
83:A75A   8   8   STA $27           ; Set health two.
83:A75C   8   8   STA $26           ; Set damage two.
83:A75E   8   8   STZ $28           ; Clear the response byte.
83:A760   8   8   LDA $0B
83:A762   8   8   BEQ $83:A7AB      ; Zero subtype enters the falling path.
83:A764   8   8   LDA #$04
83:A766   8   8   STA $01           ; Aimed motion uses phase four.
83:A768   8   8   JSL $84A07C       ; Choose an angle from the projectile and player positions at initialization.
83:A76C   8   8   STA $0B           ; Overwrite the original subtype with the resulting angle.
83:A76E   8   8   LDA $11
83:A770   8   8   ASL A
83:A771   8   8   ASL A
83:A772   8   8   LDA $0B
83:A774   8   8   BCC $83:A786      ; Facing bit $40 clear chooses the left arc.
83:A776   8   8   CMP #$0D
83:A778   8   8   BCC $83:A77E      ; Right-facing values below 13 continue to the minimum test.
83:A77A   8   8   LDA #$0C
83:A77C   8   8   BRA $83:A794      ; Clamp larger values to twelve.
```

### 83:A77E

Bound the right-facing minimum.

```asm
; Source    M   X   Instruction       Interpretation
83:A77E   8   8   CMP #$04
83:A780   8   8   BCS $83:A794      ; Keep values of four or greater.
83:A782   8   8   LDA #$04
83:A784   8   8   BRA $83:A794      ; Otherwise use four.
```

### 83:A786

Bound the left-facing maximum.

```asm
; Source    M   X   Instruction       Interpretation
83:A786   8   8   CMP #$1D
83:A788   8   8   BCC $83:A78E      ; Values below 29 continue.
83:A78A   8   8   LDA #$1C
83:A78C   8   8   BRA $83:A794      ; Otherwise use 28.
```

### 83:A78E

Bound the left-facing minimum.

```asm
; Source    M   X   Instruction       Interpretation
83:A78E   8   8   CMP #$14
83:A790   8   8   BCS $83:A794      ; Keep values of at least 20, otherwise load 20.
83:A792   8   8   LDA #$14
```

### 83:A794

Set velocity from the clamped local angle.

```asm
; Source    M   X   Instruction       Interpretation
83:A794   8   8   ASL A
83:A795   8   8   ASL A
83:A796   8   8   TAX               ; Use a four-byte stride for two word components.
83:A797   8   8   REP #$20
83:A799  16   8   LDA $EE37,X
83:A79C  16   8   ASL A
83:A79D  16   8   STA $1A           ; Double the first signed component for horizontal motion.
83:A79F  16   8   LDA $EE39,X
83:A7A2  16   8   ASL A
83:A7A3  16   8   STA $1C           ; Double the second for upward motion.
83:A7A5  16   8   SEP #$20
83:A7A7   8   8   JML $8280B4       ; Update visibility without moving yet.
```

### 83:A7AB

Initialize the falling variant.

```asm
; Source    M   X   Instruction       Interpretation
83:A7AB   8   8   LDA #$02
83:A7AD   8   8   STA $01           ; Select phase two.
83:A7AF   8   8   REP #$20
83:A7B1  16   8   STZ $1C           ; Clear vertical velocity.
83:A7B3  16   8   STZ $1A           ; Clear horizontal velocity.
83:A7B5  16   8   SEP #$20
83:A7B7   8   8   LDA #$40
83:A7B9   8   8   STA $1E           ; Set acceleration 64.
83:A7BB   8   8   JML $8280B4       ; Transfer to visibility.
```

### 83:A7BF

Notify an active receiver on overlap.

```asm
; Source    M   X   Instruction       Interpretation
83:A7BF   8   8   JSL $8281E8       ; Apply falling acceleration and move.
83:A7C3   8   8   JSL $849B03       ; Check contact before testing the receiver.
83:A7C7   8   8   LDA $02
83:A7C9   8   8   BNE $83:A7E7      ; A detached rock skips future receiver tests.
83:A7CB   8   8   REP #$10
83:A7CD   8  16   LDX $0C           ; Load the receiver slot offset as a word.
83:A7CF   8  16   LDA $0000,X
83:A7D2   8  16   BEQ $83:A7E3      ; A zero receiver activity marks detachment. No actor ID check appears here.
83:A7D4   8  16   JSL $849C0E       ; Test the two collision records.
83:A7D8   8  16   BCC $83:A7E7      ; Without overlap continue to visibility.
83:A7DA   8  16   LDA #$01
83:A7DC   8  16   STA $000B,X       ; Signal +1 in receiver +$0B.
83:A7DF   8  16   JML $8283A3       ; Retire the projectile immediately.
```

### 83:A7E3

Latch detachment after receiver inactivity.

```asm
; Source    M   X   Instruction       Interpretation
83:A7E3   8  16   SEP #$10
83:A7E5   8   8   INC $02           ; A detached rock also suppresses the later loss notification.
```

### 83:A7E7

Check remaining visibility.

```asm
; Source    M   X   Instruction       Interpretation
83:A7E7   8   8   SEP #$10          ; Restore byte indexes on all paths, including a failed overlap with long X.
83:A7E9   8   8   JSL $8280B4       ; Refresh the visibility byte.
83:A7ED   8   8   LDA $0E
83:A7EF   8   8   BEQ $83:A7F2      ; Zero enters the loss path.
83:A7F1   8   8   RTL
```

### 83:A7F2

Report a lost rock only while still linked.

```asm
; Source    M   X   Instruction       Interpretation
83:A7F2   8   8   LDA $02
83:A7F4   8   8   BNE $83:A7FF      ; Skip notification after detachment.
83:A7F6   8   8   REP #$10
83:A7F8   8  16   LDX $0C
83:A7FA   8  16   LDA #$80
83:A7FC   8  16   STA $000B,X       ; Write $80 to receiver +$0B, selecting the negative reply path.
83:A7FF   8  16   JML $8283A3       ; Release with either index width depending on linkage.
```

### 83:A803

Distinguish shattering from silent retirement.

```asm
; Source    M   X   Instruction       Interpretation
83:A803   8   8   JSL $82820A       ; Integrate the constant aimed velocity.
83:A807   8   8   JSL $849B03       ; Test contact.
83:A80B   8   8   BNE $83:A81C      ; Nonzero shatters.
83:A80D   8   8   JSL $82806E       ; Check the camera margin.
83:A811   8   8   BCS $83:A81C      ; Outside the margin also shatters.
83:A813   8   8   JSL $8280B4       ; Otherwise refresh visibility.
83:A817   8   8   LDA $0E
83:A819   8   8   BEQ $83:A858      ; Zero here releases via $83A858 without attempting fragments.
83:A81B   8   8   RTL
```

### 83:A81C

Prepare four fragment roles in fixed order.

```asm
; Source    M   X   Instruction       Interpretation
83:A81C   8   8   STZ $38           ; First horizontal sign is negative.
83:A81E   8   8   LDA #$18
83:A820   8   8   STA $37           ; First subtype $18.
83:A822   8   8   LDA #$03
83:A824   8   8   STA $3C           ; Set the high vertical bonus byte to three.
83:A826   8   8   STZ $3B           ; The low byte is zero.
83:A828   8   8   JSR $A85C         ; Attempt one with $0300 bonus.
83:A82B   8   8   LDA #$40
83:A82D   8   8   STA $38           ; Second sign is positive.
83:A82F   8   8   LDA #$19
83:A831   8   8   STA $37           ; Second subtype $19.
83:A833   8   8   LDA #$03
83:A835   8   8   STA $3C           ; Restore the high bonus byte.
83:A837   8   8   STZ $3B           ; Clear its low byte.
83:A839   8   8   JSR $A85C         ; Attempt two with $0300 bonus.
83:A83C   8   8   STZ $38           ; Third sign is negative.
83:A83E   8   8   LDA #$19
83:A840   8   8   STA $37           ; Third subtype $19.
83:A842   8   8   STZ $3B           ; Clear the low bonus byte.
83:A844   8   8   STZ $3C           ; Clear the high byte.
83:A846   8   8   JSR $A85C         ; Attempt three with no bonus.
83:A849   8   8   LDA #$40
83:A84B   8   8   STA $38           ; Fourth sign is positive.
83:A84D   8   8   LDA #$1A
83:A84F   8   8   STA $37           ; Fourth subtype $1A.
83:A851   8   8   STZ $3B           ; Clear the low byte.
83:A853   8   8   STZ $3C           ; Clear the high byte.
83:A855   8   8   JSR $A85C         ; Attempt four with no bonus.
83:A858   8   8   JML $8283A3       ; Release the projectile.
```

### 83:A85C

Draw both speeds before each allocation.

```asm
; Source    M   X   Instruction       Interpretation
83:A85C   8   8   REP #$20
83:A85E  16   8   JSL $849086       ; Read the full returned accumulator, including B.
83:A862  16   8   AND #$03FF        ; The ten-bit mask includes two bits from hidden B.
83:A865  16   8   CLC
83:A866  16   8   ADC #$0100
83:A869  16   8   STA $39           ; Store horizontal magnitude from $0100 to $04FF.
83:A86B  16   8   JSL $849086       ; Second full-width RNG call.
83:A86F  16   8   AND #$01FF        ; The nine-bit vertical mask includes one bit from B.
83:A872  16   8   CLC
83:A873  16   8   ADC $3B
83:A875  16   8   STA $3B           ; Add the supplied bonus and store the result over the bonus word.
83:A877  16   8   JSL $8282D3       ; Only now search for an effect. All four attempts spend both draws even when full.
```

### 83:A87B

Publish a fragment when capacity permits.

```asm
; Source    M   X   Instruction       Interpretation
83:A87B   8  16   BNE $83:A8BA      ; The allocator returns M8 X16. On failure return to the caller for its next attempt.
83:A87D   8  16   INC $0000,X       ; Activate the slot.
83:A880   8  16   LDA #$2B
83:A882   8  16   STA $000A,X       ; Select the same effect $2B as body debris.
83:A885   8  16   LDA $37
83:A887   8  16   STA $000B,X       ; Copy the per-attempt subtype.
83:A88A   8  16   STZ $001F,X       ; Clear horizontal acceleration.
83:A88D   8  16   LDA #$40
83:A88F   8  16   STA $001E,X       ; Set vertical acceleration $40.
83:A892   8  16   LDA $38
83:A894   8  16   ORA #$30
83:A896   8  16   STA $0011,X       ; Set role flags plus $30.
83:A899   8  16   ASL A
83:A89A   8  16   ASL A
83:A89B   8  16   REP #$20
83:A89D  16  16   LDA $39
83:A89F  16  16   BCS $83:A8A5      ; A set sign selector preserves positive speed. Otherwise negate it.
83:A8A1  16  16   EOR #$FFFF
83:A8A4  16  16   INC A
83:A8A5  16  16   STA $001A,X       ; Set horizontal velocity.
83:A8A8  16  16   LDA $3B
83:A8AA  16  16   STA $001C,X       ; Set upward velocity.
83:A8AD  16  16   LDA $05
83:A8AF  16  16   STA $0005,X       ; Copy integer X.
83:A8B2  16  16   LDA $08
83:A8B4  16  16   STA $0008,X       ; Copy integer Y.
83:A8B7  16  16   STZ $000C,X       ; Zero the optional limit.
83:A8BA  16  16   SEP #$30          ; Restore byte A and indexes.
83:A8BC   8   8   RTS
```

## Sources

- `docs/enemies/native/review/X1-CragMan.md`
- `docs/enemies/native/crag-man-terrain-landing-source.json`
- `XSharp.Enemies.X1/Enemies/Functional/CragMan.cs`
- `XSharp/Engine/RNG.cs`
- `XSharp.Tests/CragManArrivalTests.cs`
- `XSharp.Tests/X1CragManReviewTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X1/02.xlevel`

## Open questions

- Static review of the supplied ROM and source only. The five package records establish placement. No stage traversal, contact trace, effect-pool occupancy measurement, rendering check or test run was performed. Tables assume reset DBR $86, mirrored in $06. Shared terrain resolution, resource entries and exact script durations remain outside this review.
- CragMan.DoPhysics calls BeginReload upon the second landing. The ROM also waits for the sign flag at +$0F in phases $06 and $08 before loading the 30-update counter. The class does not issue the two dedicated landing effect batches here. Its rock allocation uses the global entity count. Native requests search eight projectile slots and the auxiliary effects search 31 separate slots. Other host layers and live timing were not measured.
- CragManRock.BreakIntoFragments masks RNG.NextValue(), the stored seed. The native word masks apply to the accumulator represented by RNG.NextAccumulatorValue(). For an illustrative input seed $0D37, the first draw stores $275E but returns $A55E. The first horizontal magnitude is therefore $025E natively and $045E in that host expression. This is arithmetic on a chosen seed, not a recorded hit.

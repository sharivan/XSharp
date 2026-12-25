# X3 — Wall spike damage and deferred player actions

In the X3 USA revision, all six reviewed player paths for material $3E write damage 2 when +$8A is clear. The kick uses a six-bit contact result. The sustained slide samples a single offset and compares the full material byte. Both return before normal movement. $04:D06F requests $8E, increments +$30 and sets +$2F to eight before applying damage. Current HP changes immediately. Depletion replaces the pending request with $8C. The later player dispatcher normally turns these into hurt $0E or death $0C. The separate $04:D065 entry skips the initial reaction, while $04:D06A shares it. These are ROM entry points, with no work RAM relocation on the reviewed calls. The player callers use D=$09D8 and byte registers. The shared routine saves P and forces byte widths for absolute player accesses.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page $09D8 | +$02 | 1 | Current action, an even byte offset into the word table at $04:824B. The relevant offsets are $0C and $0E. | `04:823F`, `04:8241` |
| Player direct page $09D8 | +$03 | 1 | Action substate. The common action installer clears it, with a possible override from +$A6 when +$A5 bit 7 is set. | `04:8238`, `04:8613`, `04:924B` |
| Player direct page $09D8 | +$20 | 2 | Pointer to the current player descriptor in the data bank. The slide selects it with a word load before accessing byte offsets +$05 through +$09. | `04:B517` |
| Player direct page $09D8 | +$26 | 1 | Absolute $09FE. Unadjusted hit amount, 2 for all six reviewed $3E player branches, $7F for the separate collision and wrapper examples. The shared routine adjusts a copy. | `04:8556`, `04:8914`, `04:8A03`, `04:995C`, `04:9AB1`, `04:9BD4`, `04:C058`, `00:E307`, `05:BD29`, `04:D084` |
| Player direct page $09D8 | +$27 | 1 | Absolute $09FF. Current HP uses bits 0 through 6. Both exits set bit 7. A depleted result is stored as $80. | `00:E2FD`, `04:D08F`, `04:D098`, `04:D09F`, `04:D0AE`, `04:D0B5` |
| Player direct page $09D8 | +$29 | 1 | Horizontal displacement sampled as a signed byte. Take descriptor byte 5 plus or minus the quantity byte 7 plus eight, wrapping to one byte. | `04:B519`, `04:B51C`, `04:B526`, `04:B529` |
| Player direct page $09D8 | +$2A | 1 | Vertical displacement sampled as a signed byte, descriptor byte 6 plus byte 8 minus byte 9, modulo 256. | `04:B52B`, `04:B52F`, `04:B533`, `04:B536` |
| Player direct page $09D8 | +$2D | 1 | A cached side material of $36 ends the sustained slide before the fresh wall sample. | `04:89ED`, `04:89EF` |
| Player direct page $09D8 | +$2F | 1 | Absolute $0A07. Full hit entry writes eight. The abbreviated entry leaves it unchanged here. | `04:D081` |
| Player direct page $09D8 | +$30 | 1 | Absolute $0A08. Full entry increments this inhibition contributor as a byte. The player update combines it with +$88 and $1F1D. | `04:8017`, `04:D07C` |
| Player direct page $09D8 | +$37 | 1 | Held directional bits 0 and 1 must intersect +$5E for the sustained-slide test. | `04:89E5`, `04:89E7` |
| Player direct page $09D8 | +$4F | 1 | Bit 6 controls the slide sample direction. Set adds the extension and clear subtracts it. | `04:B51E`, `04:B520` |
| Player direct page $09D8 | +$5E | 1 | Cached union of +$2B and +$2C. Only the two low bits are tested against held horizontal input in this slide path. | `04:800E`, `04:8010`, `04:8012`, `04:89E9` |
| Player direct page $09D8 | +$7E | 1 | Bit 4 suppresses the conditional terrain sample and returns zero. Three additional hit sites clear bit 0 through $04:9CF7, leaving the suppression bit unchanged. | `04:B5AD`, `04:B5AF`, `04:9CF9` |
| Player direct page $09D8 | +$88 | 1 | Second player-local contribution to the cached inhibition byte. | `04:8019` |
| Player direct page $09D8 | +$8A | 1 | Absolute $0A62. Cached result of $1F1D OR +$30 OR +$88. Any nonzero value skips the reviewed wall-hit calls. The destination differs by action. | `04:801B`, `04:8550`, `04:890E`, `04:89F6`, `04:9956`, `04:9AAB`, `04:9BCE` |
| Player direct page $09D8 | +$A3 | 1 | Absolute $0A7B. The high bit marks a pending action and the low seven bits select it. Full entry writes $8E before testing HP. Any entry reaching depletion writes $8C. | `04:D074`, `04:D0A4`, `04:8227`, `04:8229`, `04:823A` |
| Player direct page $09D8 | +$A5 | 1 | Absolute $0A7D. Clearing bit 7 prevents an older saved substate from overriding the newly installed substate zero. | `04:D079`, `04:D0A9`, `04:822E`, `04:8234` |
| Player direct page $09D8 | +$A6 | 1 | Saved substate used only when the override flag survives until request consumption. | `04:8236` |
| Absolute low WRAM | $0000 | 1 | Adjusted damage scratch. The helper at $04:CE3C operates on this copy and the caller consumes it with an eight-bit subtraction. | `04:D089`, `04:D08C`, `04:D095` |
| Absolute low WRAM | $1F1D | 1 | Global contribution to the initial player inhibition byte. | `04:8014` |
| Absolute low WRAM | $0010 | 2 | Other body address used for the collision example. The word-indexed +$2B flag test is separate from the player movement probes. | `04:C04C`, `04:C04F` |
| Collision resolver direct page | +$2C | 1 | In the separate shared-resolver example bit 7 suppresses the $7F hit. D belongs to the resolving object at this call. | `04:C048`, `04:C04A` |
| Player descriptor, expected DB $06 | +$05 | 5 | Contiguous byte fields in read order by address. The horizontal base, vertical base, horizontal extension component and two vertical adjustment bytes are at +$05 through +$09. No local descriptor bounds check is present. | `04:B526`, `04:B52B`, `04:B519`, `04:B52F`, `04:B533` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:8559` | `6F D0 04` | encoded | `04:D06F` | `04:8558` | Airborne caller with two points of raw damage. |
| `04:8917` | `6F D0 04` | encoded | `04:D06F` | `04:8916` | Active wall kick with two points of raw damage. |
| `04:8A06` | `6F D0 04` | encoded | `04:D06F` | `04:8A05` | Sustained slide with two points of raw damage. |
| `04:995F` | `6F D0 04` | encoded | `04:D06F` | `04:995E` | First call before $9CF7 with two points of raw damage. |
| `04:9AB4` | `6F D0 04` | encoded | `04:D06F` | `04:9AB3` | Second call before $9CF7 with two points of raw damage. |
| `04:9BD7` | `6F D0 04` | encoded | `04:D06F` | `04:9BD6` | Third call before $9CF7 with two points of raw damage. |
| `04:C05C` | `6F D0 04` | encoded | `04:D06F` | `04:C05B` | Full hit service with the separate $7F collision input and word indexes. |
| `00:E30B` | `6A D0 04` | encoded | `04:D06A` | `00:E30A` | Alternate full hit service with $7F from byte X and a word accumulator. |
| `05:BD2D` | `65 D0 04` | encoded | `04:D065` | `05:BD2C` | Abbreviated damage-only entry with $7F from byte A. |
| `04:D08D` | `3C CE` | `04` | `04:CE3C` | `04:D08C` | Near call to the body and barrier reduction service, using program bank $04. |
| `04:D0BB` | `2B 80 01` | encoded | `01:802B` | `04:D0BA` | Shared CPU command interface reached by the surviving or zero-input exit. |
| `04:88F6` | `88 C9 04` | encoded | `04:C988` | `04:88F5` | Active kick headroom gate. |
| `04:88FC` | `52 CA 04` | encoded | `04:CA52` | `04:88FB` | Active kick side contact probe. Tests the returned carry before comparing the material. |
| `04:89FB` | `13 B5` | `04` | `04:B513` | `04:89FA` | Near call to the slide-specific single sample. |
| `04:B539` | `AD B5` | `04` | `04:B5AD` | `04:B538` | Near call to the conditional material read with word indexes. |
| `04:B5B4` | `4F BE 04` | encoded | `04:BE4F` | `04:B5B3` | Map service wrapper returning the full byte with restored caller status. |
| `04:822C` | `00 B9` | `04` | `04:B900` | `04:822B` | Install the unflagged pending action and clear substate. |
| `04:8920` | `5D A8` | `04` | `04:A85D` | `04:891F` | Direct action request for the distinct $3F material during a kick. |
| `04:8A0F` | `5D A8` | `04` | `04:A85D` | `04:8A0E` | Same direct request for $3F during a slide. |
| `04:9963` | `F7 9C` | `04` | `04:9CF7` | `04:9962` | Near tail transfer to clear player +$7E bit 0 after the full hit. |
| `04:9AB8` | `F7 9C` | `04` | `04:9CF7` | `04:9AB7` | Near tail transfer to clear player +$7E bit 0 after the full hit. |
| `04:9BDB` | `F7 9C` | `04` | `04:9CF7` | `04:9BDA` | Near tail transfer to clear player +$7E bit 0 after the full hit. |
| `04:8257` | `4B 92` | `04` | `04:924B` | `04:8241` | Action offset $0C for a lethal result. Program-bank word indexed by an even byte offset. |
| `04:8259` | `13 86` | `04` | `04:8613` | `04:8241` | Action offset $0E for the ordinary hurt reaction. Program-bank word indexed by an even byte offset. |
| `04:8618` | `1C 86` | `04` | `04:861C` | `04:8615` | Hurt substate zero. Program-bank word indexed by an even byte offset. |
| `04:9250` | `58 92` | `04` | `04:9258` | `04:924D` | Death substate zero. Program-bank word indexed by an even byte offset. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:E2FD

A word-accumulator caller distinguishes the alternate setup entry from the narrower wall sites.

```asm
; Source    M   X   Instruction       Interpretation
00:E2FD  16   8   LDA $09FF
00:E300  16   8   AND #$007F        ; Retain current HP bits 0 through 6. The three-byte immediate establishes word A.
00:E303  16   8   BEQ $00:E316      ; Skip the hit if those bits are zero.
00:E305  16   8   LDX #$7F          ; Load byte X with the much larger hit amount.
00:E307  16   8   STX $09FE         ; Store a single byte at $09FE without writing the adjacent HP byte.
00:E30A  16   8   JSL $04D06A       ; Call $04:D06A, which shares the full setup and restores this caller's status.
```

### 04:8002

Establish the player direct page and build the contact and inhibition bytes used by both wall paths.

```asm
; Source    M   X   Instruction       Interpretation
04:8002   8   8   SEP #$30          ; The incoming width before SEP is immaterial. This instruction fixes byte widths for the player update.
04:8004   8   8   PEA $09D8         ; Push the fixed player base.
04:8007   8   8   PLD               ; Set D to $09D8, making +$26 the absolute byte $09FE.
04:8008   8   8   JSL $04CAFB       ; Call the update helper before caching the current contacts.
04:800C   8   8   STA $65           ; Save its result at +$65.
04:800E   8   8   LDA $2B
04:8010   8   8   ORA $2C           ; Combine the actor contact bytes.
04:8012   8   8   STA $5E           ; Store their union for the later sustained-side test.
04:8014   8   8   LDA $1F1D         ; Start the inhibition mask with global $1F1D.
04:8017   8   8   ORA $30
04:8019   8   8   ORA $88           ; Include both +$30 and +$88. Any set bit can inhibit a wall spike response.
04:801B   8   8   STA $8A           ; Cache the result as +$8A, also visible at $0A62.
```

### 04:8227

Ordinary request consumption. On actions $10 and $12 the $04:A6D4 filter allows either wall result when dispatch reaches the pending check.

```asm
; Source    M   X   Instruction       Interpretation
04:8227   8   8   LDA $A3
04:8229   8   8   AND #$7F          ; Strip the request bit. $8E becomes action $0E, while $8C becomes action $0C.
04:822B   8   8   JSR $B900         ; Install the action and reset its substate through $04:B900.
04:822E   8   8   LDA $A5
04:8230   8   8   BPL $04:823A      ; The hit path cleared bit 7 of +$A5, normally skipping a saved-substate override.
04:8232   8   8   LDA #$80
04:8234   8   8   TRB $A5           ; Otherwise consume the saved-substate flag.
04:8236   8   8   LDA $A6
04:8238   8   8   STA $03           ; Apply the saved substate only on the override branch.
04:823A   8   8   STZ $A3           ; Clear the consumed request.
```

### 04:823C

Dispatch the selected action through the program-bank word table.

```asm
; Source    M   X   Instruction       Interpretation
04:823C   8   8   JSR $A9E0         ; Run the common pre-dispatch helper.
04:823F   8   8   LDX $02           ; Read the current action as an even byte offset.
04:8241   8   8   JSR ($824B,X)     ; The word at $04:8257 selects action $0C. The word at $04:8259 selects action $0E.
```

### 04:8537

A second airborne probe route distinguishes the same exceptional results before requesting a kick.

```asm
; Source    M   X   Instruction       Interpretation
04:8537   8   8   JSL $04C988       ; Check headroom first. This route has its own blocked destination.
04:853B   8   8   BCS $04:8573      ; On carry set, leave the side probe uncalled.
04:853D   8   8   JSL $04CA52       ; Run the two-direction side probe with byte registers.
04:8541   8   8   BCC $04:8564      ; Carry clear skips the exceptional tests.
04:8543   8   8   CMP #$3E
04:8545   8   8   BEQ $04:8550      ; Code $3E selects the two-point route.
04:8547   8   8   CMP #$3F
04:8549   8   8   BEQ $04:855D      ; Code $3F has its own action path.
04:854B   8   8   BVC $04:854D      ; The zero displacement rejoins the next instruction regardless of V.
04:854D   8   8   JMP $A77D         ; Request an ordinary kick on the remaining path.
```

### 04:8550

Airborne material $3E uses the same damage and short return as the active kick.

```asm
; Source    M   X   Instruction       Interpretation
04:8550   8   8   LDA $8A
04:8552   8   8   BNE $04:854D      ; Inhibition selects the ordinary kick instead of the hit.
04:8554   8   8   LDA #$02
04:8556   8   8   STA $26           ; Write two to +$26.
04:8558   8   8   JSL $04D06F       ; Use the full player hit service.
04:855C   8   8   RTS               ; Return immediately.
```

### 04:8613

Hurt action substate dispatch for a surviving hit.

```asm
; Source    M   X   Instruction       Interpretation
04:8613   8   8   LDX $03           ; Use the action's substate as another byte offset.
04:8615   8   8   JMP ($8618,X)     ; With the new substate zero, index the first word at $04:8618.
```

### 04:88F5

Active wall kick, following a fresh Jump. The side result is meaningful here only on carry set.

```asm
; Source    M   X   Instruction       Interpretation
04:88F5   8   8   JSL $04C988       ; Ask the headroom gate before testing the wall.
04:88F9   8   8   BCS $04:8922      ; Carry set returns to the normal kick timer.
04:88FB   8   8   JSL $04CA52       ; Probe the two sides. The terrain reads inside $04:CA52 are masked to six bits at $04:CA97, $04:CAAD and $04:CAC3. A successful result retains that byte in A.
04:88FF   8   8   BCC $04:8922      ; Carry clear also returns to the normal timer.
04:8901   8   8   CMP #$3E
04:8903   8   8   BEQ $04:890E      ; Material $3E takes the damage branch.
04:8905   8   8   CMP #$3F
04:8907   8   8   BEQ $04:891B      ; Material $3F takes a distinct action branch.
04:8909   8   8   BVC $04:890B      ; The displacement is zero. Both outcomes reach the same jump.
04:890B   8   8   JMP $A77D         ; Request an ordinary kick, also used when the exceptional code is inhibited.
```

### 04:890E

Active kick hit path. The setup and return establish the input and exit contract of $04:D06F.

```asm
; Source    M   X   Instruction       Interpretation
04:890E   8   8   LDA $8A
04:8910   8   8   BNE $04:890B      ; Nonzero inhibition falls back to the ordinary kick request.
04:8912   8   8   LDA #$02
04:8914   8   8   STA $26           ; Write two to player +$26 at $09FE, the exact byte consumed by the long call.
04:8916   8   8   JSL $04D06F       ; Enter the shared damage routine with byte A and byte indexes.
04:891A   8   8   RTS               ; Return without decrementing the kick timer or integrating velocity on this path.
```

### 04:891B

Keep the adjacent lethal material separate from the HP-based response.

```asm
; Source    M   X   Instruction       Interpretation
04:891B   8   8   LDA $8A
04:891D   8   8   BNE $04:890B      ; Inhibition also falls back to the ordinary kick for code $3F.
04:891F   8   8   JMP $A85D         ; Use the direct action request for material $3F, bypassing the $3E arithmetic.
```

### 04:89E5

Slide route after fresh Jump and floor checks. Require sustained side contact before sampling the wall.

```asm
; Source    M   X   Instruction       Interpretation
04:89E5   8   8   LDA $37
04:89E7   8   8   AND #$03          ; Isolate the two held horizontal bits.
04:89E9   8   8   BIT $5E           ; Compare the held bits to the cached contact union.
04:89EB   8   8   BEQ $04:89F3      ; No overlap leaves the slide.
04:89ED   8   8   LDA $2D
04:89EF   8   8   CMP #$36
04:89F1   8   8   BNE $04:89F6      ; Only continue to the spike checks when the contact value differs from $36.
04:89F3   8   8   JMP $A75B         ; Exit to the fall request.
```

### 04:89F6

Slide hit path. Unlike the kick, this reads a fresh sample from the wall probe.

```asm
; Source    M   X   Instruction       Interpretation
04:89F6   8   8   LDA $8A
04:89F8   8   8   BNE $04:8A11      ; Any nonzero inhibition goes straight to ordinary movement.
04:89FA   8   8   JSR $B513         ; Sample the biased wall location. The caller compares A itself, ignoring the helper's carry result.
04:89FD   8   8   CMP #$3E
04:89FF   8   8   BNE $04:8A0A      ; A material other than $3E is checked separately against $3F.
04:8A01   8   8   LDA #$02
04:8A03   8   8   STA $26           ; Store damage two at +$26.
04:8A05   8   8   JSL $04D06F       ; The slide and kick use exactly the same player hit entry.
04:8A09   8   8   RTS               ; Return before restoring or integrating the slide velocity.
```

### 04:8A0A

Distinguish an ordinary slide from the separate $3F transfer.

```asm
; Source    M   X   Instruction       Interpretation
04:8A0A   8   8   CMP #$3F
04:8A0C   8   8   BNE $04:8A11      ; If the sample is neither special code, proceed with movement.
04:8A0E   8   8   JMP $A85D         ; Material $3F requests its own action without a two-point HP deduction here.
```

### 04:924B

Death action substate dispatch for a lethal hit.

```asm
; Source    M   X   Instruction       Interpretation
04:924B   8   8   LDX $03           ; Read the substate installed by request consumption.
04:924D   8   8   JMP ($9250,X)     ; For zero, the word at $04:9250 routes to $04:9258.
```

### 04:9937

Additional player path with a cleanup tail. Probe results have the same meanings, but the blocked and missed destinations differ.

```asm
; Source    M   X   Instruction       Interpretation
04:9937   8   8   JSL $04C988       ; Check headroom before probing the side.
04:993B   8   8   BCS $04:9984      ; Carry set exits this probe sequence.
04:993D   8   8   JSL $04CA52       ; Read the side material.
04:9941   8   8   BCC $04:996F      ; Carry clear branches elsewhere in this action.
04:9943   8   8   CMP #$3E
04:9945   8   8   BEQ $04:9956      ; Only $3E enters the damage setup at $9956.
04:9947   8   8   CMP #$3F
04:9949   8   8   BEQ $04:9965      ; Code $3F selects a separate path.
04:994B   8   8   BVC $04:994D      ; The zero offset lands on $994D, the ordinary route.
```

### 04:9956

Two-point response with subsequent player flag cleanup.

```asm
; Source    M   X   Instruction       Interpretation
04:9956   8   8   LDA $8A
04:9958   8   8   BNE $04:994D      ; The inhibited case goes back to the ordinary route at $994D.
04:995A   8   8   LDA #$02
04:995C   8   8   STA $26           ; Write the two-point input.
04:995E   8   8   JSL $04D06F       ; Request the same damage and deferred action.
04:9962   8   8   JMP $9CF7         ; Tail-call the helper clearing +$7E bit 0.
```

### 04:9A8C

Parallel side probe with its own fallback routes.

```asm
; Source    M   X   Instruction       Interpretation
04:9A8C   8   8   JSL $04C988       ; Run the headroom test.
04:9A90   8   8   BCS $04:9AD9      ; A blocked result exits to $9AD9.
04:9A92   8   8   JSL $04CA52       ; Check for side eligibility.
04:9A96   8   8   BCC $04:9AC4      ; A miss leaves the special-material tests.
04:9A98   8   8   CMP #$3E
04:9A9A   8   8   BEQ $04:9AAB      ; Code $3E enters the hit route.
04:9A9C   8   8   CMP #$3F
04:9A9E   8   8   BEQ $04:9ABA      ; Code $3F is handled separately.
04:9AA0   8   8   BVC $04:9AA2      ; The zero displacement lands at $9AA2 on either outcome.
```

### 04:9AAB

Second response with a common cleanup tail.

```asm
; Source    M   X   Instruction       Interpretation
04:9AAB   8   8   LDA $8A
04:9AAD   8   8   BNE $04:9AA2      ; Inhibition bypasses the damage setup.
04:9AAF   8   8   LDA #$02
04:9AB1   8   8   STA $26           ; Write two to the player damage byte.
04:9AB3   8   8   JSL $04D06F       ; Use the shared hit service.
04:9AB7   8   8   JMP $9CF7         ; Clear the same player flag as the call at $995E.
```

### 04:9BB6

Further airborne route that bypasses the ordinary kick request on its inhibited branch.

```asm
; Source    M   X   Instruction       Interpretation
04:9BB6   8   8   JSL $04C988       ; Run the initial headroom test.
04:9BBA   8   8   BCS $04:9BEE      ; A blocked result transfers to $9BEE.
04:9BBC   8   8   JSL $04CA52       ; Probe the side only when clear.
04:9BC0   8   8   BCC $04:9BE7      ; A failed side test branches to $9BE7.
04:9BC2   8   8   CMP #$3E
04:9BC4   8   8   BEQ $04:9BCE      ; Code $3E goes to the two-point branch.
04:9BC6   8   8   CMP #$3F
04:9BC8   8   8   BEQ $04:9BDD      ; Code $3F again has its own branch.
04:9BCA   8   8   BRA $04:9BEE      ; Other materials go directly to $9BEE here.
```

### 04:9BCC

Inhibited exceptional material.

```asm
; Source    M   X   Instruction       Interpretation
04:9BCC   8   8   BRA $04:9BEE      ; Join $9BEE, bypassing this damage call and its cleanup tail.
```

### 04:9BCE

Third two-point response with the common cleanup tail.

```asm
; Source    M   X   Instruction       Interpretation
04:9BCE   8   8   LDA $8A
04:9BD0   8   8   BNE $04:9BCC      ; Inhibition reaches the short jump at $9BCC.
04:9BD2   8   8   LDA #$02
04:9BD4   8   8   STA $26           ; Write the two-point input.
04:9BD6   8   8   JSL $04D06F       ; Call the full entry.
04:9BDA   8   8   JMP $9CF7         ; Clear +$7E bit 0 before returning.
```

### 04:9CF7

Common cleanup for the last three $3E hit sites.

```asm
; Source    M   X   Instruction       Interpretation
04:9CF7   8   8   LDA #$01
04:9CF9   8   8   TRB $7E           ; Clear bit 0 only. This differs from bit 4, which suppresses slide material sampling.
04:9CFB   8   8   RTS
```

### 04:B513

Slide sampler. Player +$20 is a 16-bit descriptor pointer. Bit 6 of +$4F determines the direction of horizontal extension.

```asm
; Source    M   X   Instruction       Interpretation
04:B513   8   8   SEP #$20          ; Select byte A.
04:B515   8   8   REP #$11          ; Enable 16-bit X and Y and clear carry before the addition.
04:B517   8  16   LDX $20           ; Read the descriptor address as a word from player +$20. Absolute indexed accesses use the player data bank, conventionally $06.
04:B519   8  16   LDA $0007,X       ; Read the byte at descriptor +$07.
04:B51C   8  16   ADC #$08          ; Extend the offset by eight pixels modulo 256.
04:B51E   8  16   BIT $4F           ; BIT transfers bit 6 of +$4F to V.
04:B520   8  16   BVS $04:B525      ; When V is set, use the positive extension. Otherwise negate the byte.
04:B522   8  16   EOR #$FF
04:B524   8  16   INC A             ; Complete the two's complement negation.
04:B525   8  16   CLC
04:B526   8  16   ADC $0005,X       ; Add descriptor +$05 to the signed extension.
04:B529   8  16   STA $29           ; Write the horizontal probe displacement.
04:B52B   8  16   LDA $0006,X       ; Start the vertical displacement from descriptor +$06.
04:B52E   8  16   CLC
04:B52F   8  16   ADC $0008,X       ; Add descriptor +$08.
04:B532   8  16   SEC
04:B533   8  16   SBC $0009,X       ; Subtract descriptor +$09 with no initial borrow.
04:B536   8  16   STA $2A           ; Write the vertical probe displacement.
04:B538   8  16   JSR $B5AD         ; Use the conditional sample helper with byte A and word indexes.
04:B53B   8  16   CMP #$3C          ; Compare the full material byte with $3C without modifying A. The slide caller then compares it directly against $3E and $3F.
04:B53D   8  16   SEP #$10          ; Return the indexes to byte width for the slide caller.
04:B53F   8   8   RTS
```

### 04:B5AD

Only query terrain when the local suppression bit is clear.

```asm
; Source    M   X   Instruction       Interpretation
04:B5AD   8  16   LDA $7E
04:B5AF   8  16   BIT #$10
04:B5B1   8  16   BNE $04:B5B8      ; Bit 4 of player +$7E bypasses the map read.
04:B5B3   8  16   JSL $04BE4F       ; Call the map sampler with signed byte offsets +$29 and +$2A. Its $04:BEB9 mask keeps all eight material bits and PLP restores byte A and word indexes.
04:B5B7   8  16   RTS               ; Return its byte to the slide probe.
```

### 04:B5B8

Suppressed sample result.

```asm
; Source    M   X   Instruction       Interpretation
04:B5B8   8  16   LDA #$00          ; Return zero so neither $3E nor $3F matches.
04:B5BA   8  16   RTS
```

### 04:C046

A separate collision route calls the same player service with a different direct page and word indexes.

```asm
; Source    M   X   Instruction       Interpretation
04:C046  16  16   SEP #$20          ; Enter from the nonnegative vertical branch of the word-width contact resolver. Set A to eight bits.
04:C048   8  16   LDA $2C
04:C04A   8  16   BMI $04:C05F      ; Skip this path when bit 7 of the resolving object control byte is set.
04:C04C   8  16   LDY $0010         ; Recover the other body address as a word.
04:C04F   8  16   LDA $002B,Y
04:C052   8  16   BIT #$04
04:C054   8  16   BEQ $04:C05F      ; Require bit 2 of that body's +$2B before issuing the hit.
04:C056   8  16   LDA #$7F
04:C058   8  16   STA $09FE         ; Write $7F directly to the player damage byte even though D still identifies the resolving object.
04:C05B   8  16   JSL $04D06F       ; Use the full setup with input $7F. PHP and PLP preserve index width, but the initial SEP loses old high index bytes.
```

### 04:D065

Damage-only entry. This sibling omits the ordinary request and initial timer writes.

```asm
; Source    M   X   Instruction       Interpretation
04:D065   8   8   PHP               ; Save caller status. The example uses byte A and the helper itself accepts either index width.
04:D066   8   8   SEP #$30          ; Normalize both register widths.
04:D068   8   8   BRA $04:D084      ; Jump straight to the damage-byte test. Only the lethal branch below can install a new action through this entry.
```

### 04:D06A

Alternate long-call entry sharing the complete $04:D06F body.

```asm
; Source    M   X   Instruction       Interpretation
04:D06A  16   8   PHP               ; Preserve caller status. The nearby caller at $00:E30A has a word accumulator and byte indexes.
04:D06B  16   8   SEP #$30          ; Select byte register widths.
04:D06D   8   8   BRA $04:D072      ; Join immediately after the main entry's width setup.
```

### 04:D06F

Main wall contact entry. Absolute stores target the player even when another object's direct page is active.

```asm
; Source    M   X   Instruction       Interpretation
04:D06F   8   8   PHP               ; Save status for either long return. The wall callers use byte A and indexes. The collision path at $04:C05B instead uses word indexes.
04:D070   8   8   SEP #$30          ; Force byte A, X and Y. PLP restores caller flags and widths. Narrowing indexes clears any high bytes, which PLP cannot recover.
04:D072   8   8   LDA #$8E
04:D074   8   8   STA $0A7B         ; Queue $8E, the pending marker and action $0E.
04:D077   8   8   LDA #$80
04:D079   8   8   TRB $0A7D         ; Clear only bit 7 of the pending substate control.
04:D07C   8   8   INC $0A08         ; Increment player +$30 modulo 256. A subsequent player update can include this byte in its inhibition mask.
04:D07F   8   8   LDA #$08
04:D081   8   8   STA $0A07         ; Set player +$2F to eight.
```

### 04:D084

Reduce damage and subtract it from the low seven HP bits. The store before the two branches leaves Z and N from SBC intact.

```asm
; Source    M   X   Instruction       Interpretation
04:D084   8   8   LDA $09FE         ; Read damage from the absolute player byte used by both wall callers.
04:D087   8   8   BEQ $04:D0B3      ; Zero bypasses the armor helper and subtraction, proceeding to the common marked-HP exit.
04:D089   8   8   STA $0000         ; Copy positive wall damage to the byte scratch location.
04:D08C   8   8   JSR $CE3C         ; Apply the $04:CE3C rule documented in the armor review. Damage two remains two without the body reduction. The halving and minimum-one clamp make it one for all enabled barrier states. A request can be set before lethal HP is determined.
04:D08F   8   8   LDA $09FF
04:D092   8   8   AND #$7F          ; Discard the old HP marker bit. The masks and amount keep wall subtraction in the signed-byte range.
04:D094   8   8   SEC
04:D095   8   8   SBC $0000         ; Subtract the adjusted byte with carry set so there is no input borrow.
04:D098   8   8   STA $09FF         ; Temporarily store the result, including any wrapped negative value.
04:D09B   8   8   BEQ $04:D09F      ; Exactly zero takes the lethal branch.
04:D09D   8   8   BPL $04:D0B3      ; A strictly positive remainder reaches the common marked-HP exit. A negative remainder falls into depletion.
04:D09F   8   8   STZ $09FF         ; Erase any wrapped result or exact zero.
04:D0A2   8   8   LDA #$8C
04:D0A4   8   8   STA $0A7B         ; Replace the request with pending death action $0C, including on entry via $04:D065.
04:D0A7   8   8   LDA #$80
04:D0A9   8   8   TRB $0A7D         ; Clear pending substate bit 7 even when using the abbreviated entry.
04:D0AC   8   8   LDA #$80
04:D0AE   8   8   TSB $09FF         ; Set the marked HP byte to $80, retaining zero current HP.
04:D0B1   8   8   PLP               ; Restore the original flags and widths before the lethal return.
```

### 04:D0B2

Lethal exit with restored status. Widths shown are those of the two wall callers.

```asm
; Source    M   X   Instruction       Interpretation
04:D0B2   8   8   RTL               ; Return without issuing the surviving-hit command. A wider caller regains its own status through the preceding PLP.
```

### 04:D0B3

Surviving or zero-input exit.

```asm
; Source    M   X   Instruction       Interpretation
04:D0B3   8   8   LDA #$80
04:D0B5   8   8   TSB $09FF         ; Set the HP marker while preserving the lower seven bits.
04:D0B8   8   8   LDA #$0D
04:D0BA   8   8   JSL $01802B       ; Submit the shared feedback request only on this exit.
04:D0BE   8   8   PLP               ; Restore the flags and widths saved at the selected entry.
```

### 04:D0BF

Common marked-HP exit with restored wall caller status.

```asm
; Source    M   X   Instruction       Interpretation
04:D0BF   8   8   RTL               ; Return with the original flags. The displayed widths describe the wall call sites.
```

### 05:BD27

Damage-only call with byte A established by $05:BD0A. Index width is shown as eight by actor convention and does not affect any of these instructions.

```asm
; Source    M   X   Instruction       Interpretation
05:BD27   8   8   LDA #$7F
05:BD29   8   8   STA $09FE         ; Provide $7F damage in absolute player memory.
05:BD2C   8   8   JSL $04D065       ; Call the damage-only wrapper, omitting the usual $8E request, +$30 increment and +$2F store.
05:BD30   8   8   RTS               ; Return to the calling actor.
```

## Sources

- `docs/parity/native-code/x3/x3-wall-contact.md`
- `XSharpShared/Engine/Collision/CollisionData.cs`
- `XSharp/Engine/Collision/CollisionChecker.cs`
- `XSharp/Engine/Players/ArmorProfile.cs`
- `XSharp/Engine/Players/X3BodyBarrierControl.cs`
- `XSharp.Tests/X3BodyBarrierTests.cs`
- `XSharp.Tests/NativeCapsuleCollisionMachine.cs`
- `docs/parity/native-code/x3/x3-player-states.md`
- `docs/parity/native-code/x3/x3-armor-shield.md`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp/Engine/Entities/PlayerBodyBarrier.cs`
- `XSharpShared/Engine/Consts.cs`

## Open questions

- Static evidence from the SHA-checked X3 USA revision. No emulator replay or gameplay test was run. The pending-action consumer can be delayed or superseded by other logic before its next dispatch.
- The XSharp wall-kick code in Player.cs calls Hurt with NON_LETHAN_SPIKE_DAMAGE, defined as 4 in Consts.cs, or plays only the hurt animation if the matching direction is released. The reviewed X3 $3E kick route writes 2 after its probe and +$8A checks. There is no further held-direction test between the successful probe and damage here. Verify the equivalent collision and input path before changing the shared constant.
- The mask differences describe the code path. Whether a stage supplies a high-bit variant of material $3E or $3F at a reachable wall was not established.
- With no body reduction, the reviewed two-point hit is lethal at one or two current HP. With the X3 body rule active it costs one even with either complete barrier pair. The generic XSharp OnTakeDamage path also asks for Hyper Charge absorption, while $04:D06F goes straight through the damage reducer. Other sources of energy changes were not excluded.
- The project names material $3E NON_LETHAL_SPIKE. This denotes HP-based damage, which can still be lethal. The exact alignment of the collision probe, animation-only branch and action update in XSharp remains unverified. The probe service and body helper are cross-referenced, without duplicating their complete disassembly.
- Player descriptor reads assume the standard player data bank $06. Low absolute player addresses use the WRAM mirror. The abbreviated $05:BD27 caller establishes byte A and does not require a specific index width. Other branches in the object collision resolver and all collision material table bounds are outside this review.

# X3 — Ordinary player animation family and transfer selection

On the pinned X3 USA revision, $04:A63C selects the ordinary assembly and a separate transfer table. X uses the same $05:CE45 transfer table with assembly $00 or $18, chosen by armor bit zero. A nonzero +$B6 selects $4A and $05:D6A8. The separate initializer at $04:B5BB conditionally populates three records at $20-byte intervals. Ordinary X family setup rewrites two fields in all three records regardless of ownership. The player refresh key contains only the low transfer pointer byte and the low seven image bits. The first grounded arm shot resets the family, while the stored shot retains it. The wait selector also uses the low-byte cache to decide whether to refresh the family. The explicit alternate-idle input in X3PlayerWaitControl.Advance mirrors the wait selector branch for action $1E. Its grounded case also advances a newly selected script on the decision pass.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page ($09D8) | +$16 | 1 | Ordinary assembly ID. X uses $00 or $18 according to armor bit zero. A nonzero character selector uses $4A. | `04:A64E`, `04:A673` |
| Player direct page ($09D8) | +$6F | 1 | Bias added to the base horizontal air dash selector $16 using byte arithmetic. | `04:8ACE`, `04:937B` |
| Player direct page ($09D8) | +$90 | 1 | Phase added to first-shot base $30, then cleared. | `04:9425`, `04:942A` |
| Player direct page ($09D8) | +$B6 | 1 | Character selector tested before the armor check. Zero selects the X path. | `04:A63E`, `04:A640` |
| Low WRAM | $1FD1 | 1 | Armor inventory. Only bit zero affects the ordinary X animation assembly here. | `04:A66A`, `04:A66D` |
| Player direct page ($09D8) | +$31 | 2 | Little-endian transfer-table offset used with bank $05. The ordinary X path writes $CE45, and the other character path writes $D6A8. Only the low byte is used as the family part of the comparison key. | `04:A645`, `04:A64A`, `04:A65F`, `04:A664`, `04:8090`, `04:80A2` |
| Player direct page ($09D8) | +$17 | 1 | Bit seven marks a newly loaded entry. The player-side comparison masks it out, while the transfer helper tests it separately. | `04:8096`, `04:8098`, `04:80A6`, `04:80A8` |
| Player direct page ($09D8) | +$A4 | 1 | Cached image ID with bit seven stripped. Absolute $00A4 addresses a different variable. | `04:809A`, `04:80AA` |
| Player direct page ($09D8) | +$B3 | 1 | Cached low byte of the transfer table offset. Value $45 skips both calls to ordinary setup in $04:B90F. The high byte is never tested here. | `04:8092`, `04:80A4`, `04:B920`, `04:B934` |
| Player direct page ($09D8) | +$AD | 1 | Cached animation selector used for deciding whether to reload before a tick. | `04:B92B`, `04:B93F` |
| Equipment record $0AE8 + $20*n, n=0..2 | +$01 | 1 | Cleared in enabled records during initialization. Ordinary X setup clears all three. The other character path writes $FF to all three. | `04:A652`, `04:A655`, `04:A658`, `04:A680`, `04:A683`, `04:A686` |
| Equipment record $0AE8 + $20*n, n=0..2 | +$10 | 1 | The enabled-record initializer and ordinary X setup write $5D. Ordinary X writes this field even if its equipment bit is clear. | `04:A677`, `04:A67A`, `04:A67D` |
| Low WRAM | $0CD3 | 1 | Bit six bypasses both player-side transfer key comparisons. It does not remove the later helper gate. | `04:808B`, `04:808E` |
| Player direct page ($09D8) | +$02 | 1 | Action doubles as the byte offset into a bank-$04 pointer table. In wait substate four the handler also compares the action directly to $46. | `04:823F`, `04:93C8`, `04:93CA` |
| Player direct page ($09D8) | +$03 | 1 | Substate byte offset. A lost floor can reset the wait substate to zero before an idle tick. | `04:936E`, `04:93D4`, `04:940C`, `04:9481` |
| Player direct page ($09D8) | +$87 | 1 | Mask $02 can be set during action $4A and consumed by the $4C entry to change its selector base from $36 to $2A. | `04:940A`, `04:9498`, `04:949C` |
| Low WRAM | $0060 | 1 | A nonzero task state is required to select alternate idle. The local wait research identifies it as the text task. | `04:B90F`, `04:B912` |
| Low WRAM | $1F50 | 2 | Two independent bytes, the visibility counter and mouth state. Alternate idle requires the first equal two and the second equal zero. | `04:B914`, `04:B919`, `04:B91C`, `04:B91E` |
| Player direct page ($09D8) | +$1C | 2 | Vertical speed compared after movement during airborne wait. Positive values correspond to upward motion. | `04:93BF`, `04:93C3` |
| Player direct page ($09D8) | +$5F | 2 | Vertical speed bound compared against the post-movement word using the N flag. | `04:93BD`, `04:93BF`, `04:93C1` |
| Player direct page ($09D8) | +$5E | 1 | Contact snapshot. Mask $04 indicates support. Action $46 bypasses this test only on the reviewed grounded branch. | `04:9385`, `04:9387`, `04:93A7`, `04:93A9`, `04:93CE`, `04:93D0` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:809F` | `A2 BC 04` | encoded | `04:BCA2` | `04:809E` | Invoke the transfer service after the player-side key check. |
| `04:8269` | `6E 93` | `04` | `04:936E` | `04:8241` | Action $1E shares the wait dispatcher with $46. |
| `04:8291` | `6E 93` | `04` | `04:936E` | `04:8241` | Player action $46 reaches the wait dispatcher. |
| `04:8295` | `FC 93` | `04` | `04:93FC` | `04:8241` | Player action $4A, first arm action. |
| `04:8297` | `81 94` | `04` | `04:9481` | `04:8241` | Player action $4C, stored arm action. |
| `04:8AC9` | `3C A6` | `04` | `04:A63C` | `04:8AC8` | Ordinary family setup on horizontal air dash entry. |
| `04:8AD1` | `F4 B8` | `04` | `04:B8F4` | `04:8AD0` | Install the selected dash script in the current assembly. |
| `04:9373` | `79 93` | `04` | `04:9379` | `04:9370` | Phase zero initializes the ordinary family and selects grounded or airborne wait. |
| `04:9375` | `A4 93` | `04` | `04:93A4` | `04:9370` | Phase two advances air wait. |
| `04:9377` | `C8 93` | `04` | `04:93C8` | `04:9370` | Wait substate $04 reaches the idle selector gate via $04:93D6. |
| `04:9380` | `3C A6` | `04` | `04:A63C` | `04:937F` | Both ordinary wait initializers begin with the ordinary family. |
| `04:9383` | `45 B6` | `04` | `04:B645` | `04:9382` | Restore the ordinary terrain and collision descriptor. |
| `04:9392` | `F4 B8` | `04` | `04:B8F4` | `04:9391` | Start airborne wait selector $57. |
| `04:9395` | `67 AF` | `04` | `04:AF67` | `04:9394` | Tail transfer to the ordinary action motion loader. |
| `04:93A2` | `F4 B8` | `04` | `04:B8F4` | `04:93A1` | Select ordinary idle on grounded wait entry. |
| `04:93A5` | `FB B8` | `04` | `04:B8FB` | `04:93A4` | Advance air wait before looking for support. |
| `04:93B6` | `F4 B8` | `04` | `04:B8F4` | `04:93B5` | On landing, start the grounded selector without another tick. |
| `04:93B9` | `6C B8` | `04` | `04:B86C` | `04:93B8` | Advance movement before comparing the stored vertical speed. |
| `04:93D7` | `0F B9` | `04` | `04:B90F` | `04:93D6` | Grounded wait tail transfer to the selector gate. |
| `04:9411` | `17 94` | `04` | `04:9417` | `04:940E` | First arm substate $00 sets up the ordinary family. |
| `04:9420` | `3C A6` | `04` | `04:A63C` | `04:941F` | Ordinary family setup for the first grounded arm shot. |
| `04:9428` | `F4 B8` | `04` | `04:B8F4` | `04:9427` | Install the $30 plus saved phase selector. |
| `04:9486` | `8C 94` | `04` | `04:948C` | `04:9483` | Stored arm substate $00 retains the prior family. |
| `04:94A5` | `F4 B8` | `04` | `04:B8F4` | `04:94A4` | The stored shot loads its selector in the retained family. |
| `04:B927` | `3C A6` | `04` | `04:A63C` | `04:B926` | Ordinary branch refresh when the cached low byte differs from $45. |
| `04:B930` | `F4 B8` | `04` | `04:B8F4` | `04:B92F` | Install changed selector $50. |
| `04:B93B` | `3C A6` | `04` | `04:A63C` | `04:B93A` | Alternate branch uses the same refresh. |
| `04:B944` | `F4 B8` | `04` | `04:B8F4` | `04:B943` | Install changed selector $87. |
| `04:B947` | `FB B8` | `04` | `04:B8FB` | `04:B946` | Tick the current script on both paths. |
| `06:B268` | `45 CE` | `05` | `05:CE45` | `04:A65C` | Ordinary X transfer table. The low and high bytes are read at $04:A65C and $04:A661. The transfer helper loads DBR $05 at $04:BCB6 before $04:BCCF reads a relative word with (+$31),Y. |
| `06:B26A` | `A8 D6` | `05` | `05:D6A8` | `04:A642` | Other ordinary character table. The two byte loads at $04:A642 and $04:A647 assemble the offset used in bank $05 by the same transfer helper. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:8088

Compare the transfer key after the player action has run.

```asm
; Source    M   X   Instruction       Interpretation
04:8088   8   8   JSR $B380         ; The service ends with SEP #$30 at $04:B3C1. The following BIT reads a byte.
04:808B   8   8   BIT $0CD3         ; Use bit six of $0CD3 through the processor overflow flag.
04:808E   8   8   BVS $04:809E      ; A set bit bypasses the key checks and requests a call.
04:8090   8   8   LDA $31           ; Read just the low byte of the transfer table word at +$31.
04:8092   8   8   CMP $B3
04:8094   8   8   BNE $04:809E      ; A changed low byte calls the transfer helper even if the image number is unchanged.
04:8096   8   8   LDA $17
04:8098   8   8   AND #$7F          ; Ignore the high bit of +$17 when comparing the image number.
04:809A   8   8   CMP $A4
04:809C   8   8   BEQ $04:80A2      ; Skip the call when the low pointer byte and masked image both match and the override is clear.
04:809E   8   8   JSL $04BCA2       ; The helper at $04:BCA2 has its own bit-seven gate. Reaching the call alone does not prove a queued transfer.
04:80A2   8   8   LDA $31
04:80A4   8   8   STA $B3           ; Cache only the low pointer byte at +$B3 on either path.
04:80A6   8   8   LDA $17
04:80A8   8   8   AND #$7F
04:80AA   8   8   STA $A4           ; Store the masked image ID at player +$A4. This is distinct from absolute queue cursor $00A4.
```

### 04:823F

Enter the reviewed handlers through the active player action table.

```asm
; Source    M   X   Instruction       Interpretation
04:823F   8   8   LDX $02           ; Load the even action offset directly.
04:8241   8   8   JSR ($824B,X)     ; Index a bank-$04 word table with no scale or local bounds check.
```

### 04:8AC8

Example caller on horizontal air dash entry. Both widths are bytes.

```asm
; Source    M   X   Instruction       Interpretation
04:8AC8   8   8   JSR $A63C         ; Install the ordinary animation family before applying the action selector.
04:8ACB   8   8   LDA #$16          ; Start at selector $16. This immediate is distinct from the player field at +$16.
04:8ACD   8   8   CLC
04:8ACE   8   8   ADC $6F           ; Add the player selector bias with carry explicitly cleared.
04:8AD0   8   8   JSR $B8F4         ; Load the selected script. At bias $50 the selector becomes $66.
```

### 04:936E

Wait handler substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:936E   8   8   LDX $03           ; Load the unscaled wait substate.
04:9370   8   8   JMP ($9373,X)     ; Word offset four selects the grounded wait path at $04:93C8.
```

### 04:9379

Start the wait in the ordinary family and test support.

```asm
; Source    M   X   Instruction       Interpretation
04:9379   8   8   LDA #$50
04:937B   8   8   STA $6F           ; Use a $50 selector bias on entry.
04:937D   8   8   STZ $64
04:937F   8   8   JSR $A63C         ; Select the ordinary transfer and assembly family.
04:9382   8   8   JSR $B645         ; Restore the ordinary collision descriptor. The helper narrows A at $04:B655.
04:9385   8   8   LDA $5E
04:9387   8   8   BIT #$04
04:9389   8   8   BNE $04:9397      ; Floor support selects the grounded initializer.
04:938B   8   8   LDA #$02
04:938D   8   8   STA $03           ; Without support, use substate two.
04:938F   8   8   LDA #$57
04:9391   8   8   JSR $B8F4         ; Load selector $57.
04:9394   8   8   JMP $AF67         ; Tail-call the action motion initializer. No position integration occurs in this block.
```

### 04:9397

Enter grounded wait directly from the ordinary-family setup.

```asm
; Source    M   X   Instruction       Interpretation
04:9397   8   8   LDA #$04
04:9399   8   8   STA $03           ; Set substate four.
04:939B   8   8   STZ $2F           ; Clear the two local flags at +$2F and +$55.
04:939D   8   8   STZ $55
04:939F   8   8   LDA #$50
04:93A1   8   8   JMP $B8F4         ; Tail-call the selector loader for $50. The first tick is deferred to a subsequent grounded pass.
```

### 04:93A4

Advance air wait before checking for a landing.

```asm
; Source    M   X   Instruction       Interpretation
04:93A4   8   8   JSR $B8FB         ; Tick the preexisting air animation first.
04:93A7   8   8   LDA $5E
04:93A9   8   8   BIT #$04
04:93AB   8   8   BEQ $04:93B8      ; Remain airborne when floor bit two is clear.
04:93AD   8   8   LDA #$04
04:93AF   8   8   STA $03           ; On support, change to grounded substate four.
04:93B1   8   8   STZ $2F           ; Clear the auxiliary byte.
04:93B3   8   8   LDA #$50
04:93B5   8   8   JMP $B8F4         ; Install selector $50 and return without advancing that new selection here.
```

### 04:93B8

Clamp the stored velocity after the airborne movement call.

```asm
; Source    M   X   Instruction       Interpretation
04:93B8   8   8   JSR $B86C         ; Integrate via the ordinary movement helper first.
04:93BB   8   8   REP #$20          ; Switch to word data for the bound comparison.
04:93BD  16   8   LDA $5F
04:93BF  16   8   CMP $1C           ; Compare the bound at +$5F against the updated speed by wrapped word subtraction.
04:93C1  16   8   BMI $04:93C5      ; A negative comparison result preserves velocity.
04:93C3  16   8   STA $1C           ; Otherwise replace the stored speed. This does not undo displacement.
04:93C5  16   8   SEP #$20          ; Return to byte data before RTS.
04:93C7   8   8   RTS
```

### 04:93C8

Reach the selector gate on grounded wait updates.

```asm
; Source    M   X   Instruction       Interpretation
04:93C8   8   8   LDA $02
04:93CA   8   8   CMP #$46
04:93CC   8   8   BEQ $04:93D6      ; Action $46 bypasses the floor test even if contact is lost.
04:93CE   8   8   LDA $5E
04:93D0   8   8   BIT #$04
04:93D2   8   8   BNE $04:93D6      ; With support, retain the current substate.
04:93D4   8   8   STZ $03           ; Otherwise reset the substate, but still select or advance idle on this pass.
04:93D6   8   8   JMP $B90F         ; Tail-call the idle selection and tick logic.
```

### 04:93FC

The first arm action can prepare a later stored-shot override.

```asm
; Source    M   X   Instruction       Interpretation
04:93FC   8   8   LDA $AC
04:93FE   8   8   BIT #$01
04:9400   8   8   BNE $04:940C      ; Bit zero of +$AC suppresses this flag-setting path.
04:9402   8   8   LDA $3B
04:9404   8   8   BIT #$40
04:9406   8   8   BEQ $04:940C      ; A missing Shot edge leaves +$87 unchanged.
04:9408   8   8   LDA #$02
04:940A   8   8   TSB $87           ; Set mask $02 without disturbing the other flags.
04:940C   8   8   LDX $03
04:940E   8   8   JMP ($9411,X)     ; Offset zero enters the first shot at $04:9417.
```

### 04:9417

The first grounded arm-shot entry reselects the ordinary family.

```asm
; Source    M   X   Instruction       Interpretation
04:9417   8   8   LDA #$02
04:9419   8   8   STA $03           ; Advance the action substate to two.
04:941B   8   8   LDA #$01
04:941D   8   8   TSB $7E           ; Set bit zero of the action flags.
04:941F   8   8   JSR $A63C         ; Restore the character-specific ordinary animation family before selecting this script.
04:9422   8   8   LDA #$30
04:9424   8   8   CLC
04:9425   8   8   ADC $90           ; Add the saved phase to $30 with carry clear.
04:9427   8   8   JSR $B8F4         ; Load the selector in the newly chosen family.
04:942A   8   8   STZ $90           ; Consume the saved phase.
```

### 04:9481

The stored arm action has a different substate table.

```asm
; Source    M   X   Instruction       Interpretation
04:9481   8   8   LDX $03           ; Use the incoming substate as a byte offset.
04:9483   8   8   JMP ($9486,X)     ; Offset zero enters the stored-shot initializer.
```

### 04:948C

Stored-shot entry retains the current assembly and transfer pointer.

```asm
; Source    M   X   Instruction       Interpretation
04:948C   8   8   LDA #$02
04:948E   8   8   STA $03           ; Select the running substate.
04:9490   8   8   LDA #$01
04:9492   8   8   TSB $7E           ; Set the same action flag as first-shot entry.
04:9494   8   8   LDX #$36          ; Default selector base is $36.
04:9496   8   8   LDA #$02
04:9498   8   8   BIT $87
04:949A   8   8   BEQ $04:94A0      ; Keep $36 when mask $02 is clear.
04:949C   8   8   TRB $87           ; Otherwise consume that mask only.
04:949E   8   8   LDX #$2A          ; Select base $2A for the override.
04:94A0   8   8   TXA
04:94A1   8   8   CLC
04:94A2   8   8   ADC $90           ; Add the saved phase with carry clear.
04:94A4   8   8   JSR $B8F4         ; Load the script without a preceding $04:A63C call.
04:94A7   8   8   STZ $90           ; Clear the saved phase after use.
```

### 04:A63C

Install the ordinary animation family for a nonzero character selector.

```asm
; Source    M   X   Instruction       Interpretation
04:A63C   8   8   SEP #$30          ; Force M and X to byte widths before reading the player record.
04:A63E   8   8   LDA $B6
04:A640   8   8   BEQ $04:A65C      ; The $B6 zero path handles X separately.
04:A642   8   8   LDA $B26A         ; With DBR=$06, read the low byte of the bank-$05 table word at $06:B26A.
04:A645   8   8   STA $31           ; Write the low byte to the player transfer pointer.
04:A647   8   8   LDA $B26B
04:A64A   8   8   STA $32           ; The two byte stores build $D6A8 at +$31.
04:A64C   8   8   LDA #$4A
04:A64E   8   8   STA $16           ; Select assembly $4A for the nonzero character route.
04:A650   8   8   LDA #$FF
04:A652   8   8   STA $0AE9         ; Store $FF to the first of three control bytes at a $20-byte stride.
04:A655   8   8   STA $0B09
04:A658   8   8   STA $0B29         ; Complete the three writes. The corresponding record +$10 values are not reset by this branch.
04:A65B   8   8   RTS               ; Return with both widths set to eight bits.
```

### 04:A65C

Choose an X animation assembly independently of the ordinary transfer table.

```asm
; Source    M   X   Instruction       Interpretation
04:A65C   8   8   LDA $B268         ; Read the other little-endian table word, starting at $06:B268.
04:A65F   8   8   STA $31
04:A661   8   8   LDA $B269
04:A664   8   8   STA $32           ; The low and high stores build $CE45 at +$31.
04:A666   8   8   SEP #$20
04:A668   8   8   LDX #$00          ; Use assembly zero by default.
04:A66A   8   8   LDA $1FD1
04:A66D   8   8   BIT #$01          ; Test bit zero of the armor byte without changing A.
04:A66F   8   8   BEQ $04:A673      ; When clear, retain zero. No other equipment bit is used in this choice.
04:A671   8   8   LDX #$18          ; With bit zero set, replace the assembly index by $18.
04:A673   8   8   STX $16           ; Store the assembly index at +$16 independently of the pointer at +$31.
04:A675   8   8   LDA #$5D
04:A677   8   8   STA $0AF8         ; Set record +$10 to $5D, matching the separate equipment initializer at $04:B5E6.
04:A67A   8   8   STA $0B18
04:A67D   8   8   STA $0B38         ; The same byte is written at $0AF8, $0B18 and $0B38.
04:A680   8   8   STZ $0AE9         ; Clear the first companion control byte.
04:A683   8   8   STZ $0B09
04:A686   8   8   STZ $0B29         ; Finish clearing the three control bytes.
04:A689   8   8   RTS               ; The caller still needs to choose a script selector.
```

### 04:B90F

Choose an ordinary selector unless the global state requests the alternate branch.

```asm
; Source    M   X   Instruction       Interpretation
04:B90F   8   8   LDA $0060
04:B912   8   8   BEQ $04:B920      ; A zero absolute $0060 selects the ordinary $50 branch.
04:B914   8   8   LDA $1F51
04:B917   8   8   BNE $04:B920      ; So does nonzero $1F51.
04:B919   8   8   LDA $1F50
04:B91C   8   8   CMP #$02
04:B91E   8   8   BEQ $04:B934      ; Only $0060 nonzero, $1F51 zero and $1F50 equal to two select the $87 branch.
04:B920   8   8   LDA $B3
04:B922   8   8   CMP #$45
04:B924   8   8   BEQ $04:B929      ; Skip family setup when the cached low transfer byte is $45.
04:B926   8   8   JSR $A63C         ; Otherwise reinstall the ordinary family for the current character.
04:B929   8   8   LDA #$50
04:B92B   8   8   CMP $AD           ; Compare the desired selector against the cached script selector.
04:B92D   8   8   BEQ $04:B946      ; No selector change still advances the current script.
04:B92F   8   8   JSR $B8F4         ; Load selector $50 when it differs.
04:B932   8   8   BRA $04:B946      ; Share the final advance with the alternate branch.
```

### 04:B934

Apply the same low-byte guard to the alternate selector.

```asm
; Source    M   X   Instruction       Interpretation
04:B934   8   8   LDA $B3
04:B936   8   8   CMP #$45
04:B938   8   8   BEQ $04:B93D      ; The same $45 comparison can preserve the prior family.
04:B93A   8   8   JSR $A63C         ; Call ordinary family setup if the cached byte differs.
04:B93D   8   8   LDA #$87          ; Use selector $87 on this branch.
04:B93F   8   8   CMP $AD
04:B941   8   8   BEQ $04:B946      ; If unchanged, skip only the selection call.
04:B943   8   8   JSR $B8F4         ; Install the changed selector.
04:B946   8   8   JSR $B8FB         ; Both branches advance exactly once, including after a new selection.
04:B949   8   8   RTS
```

## Sources

- `docs/parity/x3-presentation-checks.md`
- `docs/parity/x3-player-wait.md`
- `docs/parity/x23-movies/README.md`
- `EnemyExtractor/X3CapsulePlayerArtExporter.cs`
- `XSharp/Engine/Players/X3PlayerWaitControl.cs`

## Open questions

- Static CPU and ROM-table evidence only. No new emulator capture or rendering check. Selecting an animation script, calling the transfer helper and completing a visible upload are separate events.
- Ordinary setup reads words through the normal DBR=$06 mapping. The transfer service chooses bank $05 internally. Other callers with a different DBR, uninitialized record contents or out-of-range action offsets were not assumed to follow this mapping.
- The cached low byte cannot uniquely identify an arbitrary transfer table. The code establishes the comparison, not the reachability of collisions between different tables. The producer of the $0CD3 override and the consumer of each equipment record are not traced end to end.
- The XSharp wait controller covers the ordinary $1E path. Action $46, the character-dependent family reload and the transfer cache require separate coverage. This comparison reads managed code without executing it.

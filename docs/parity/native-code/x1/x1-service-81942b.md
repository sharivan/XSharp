# X1 — Dash recovery firing pose and special weapon energy admission

Static analysis of the pinned X1 USA revision. Dash recovery passes $16 to a firing helper that writes gun offset $2C only after slot admission, local activation and a nonzero pose gate. The adjacent firing helper adds a sequence flag nibble and restores the previous countdown. Special weapons require at least one whole energy point even when the base cost is fractional. Request $04 applies a second saturating debit and adds nine to the actor. The debit and one-based firing marker precede the player +$3D test. The helper consumes the pending request on every exit.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page $0BA8 | +$33 | 2 | The low byte is the weapon selector. The energy path reads a full word including +$34 into X. Validated offsets assume +$34 zero and ordinary selectors $02 through $10 in steps of two. | `81:9448`, `81:94D4`, `81:951A` |
| Player direct page $0BA8 | +$35 | 1 | Unsigned active-projectile count. Compared with the quota before allocation and incremented after the +$3D gate. | `81:943D`, `81:9476` |
| Player direct page $0BA8 | +$67 | 1 | Active projectile quota. Equality already rejects another attempt. | `81:943F` |
| Player direct page $0BA8 | +$7D | 1 | Charged ownership count. Selector $08 checks it before the slot scan independently of the later request-level ownership gate. | `81:944E` |
| Player direct page $0BA8 | +$59 | 1 | Pending request byte. Value four selects the charged supplement for special weapons. Every return clears the request. | `81:94F3`, `81:94A2` |
| Player direct page $0BA8 | +$3D | 1 | Nonzero skips local activation after mapping, any ammunition debit and the marker write. This test precedes the player and slot increments. | `81:9472` |
| Player direct page $0BA8 | +$87 | 1 | Bit 6 requests an additional command and is cleared when consumed. | `81:9464`, `81:946A` |
| Player direct page $0BA8 | +$50 | 1 | Firing timer loaded with $10 only after a nonzero actor gate. | `81:948E`, `81:93FE` |
| Player direct page $0BA8 | +$6F | 1 | Player sequence offset reset when a firing pose is requested. | `81:9490`, `81:9400` |
| Player direct page $0BA8 | +$0F | 1 | Low four bits select the variable pose offset. Read on both sides of sequence selection in the variable path. | `81:9408`, `81:9415` |
| Player direct page $0BA8 | +$13 | 1 | The variable path saves and restores the prior sequence countdown across pose selection. The fixed path does not perform this preservation. | `81:9402`, `81:9424` |
| Absolute low RAM | $0000 | 1 | Saved selector argument. Recovery uses $16. The slot receives a doubled offset and the sequence receives the original selector. | `81:942B`, `81:9492`, `81:9499` |
| Absolute low RAM | $0004 | 2 | Extra actor offset initialized to zero, changed to nine for special request $04. The final addition uses the low byte. | `81:94F0`, `81:9515`, `81:9529` |
| Absolute low RAM | $1F0D | 1 | Shared one-based actor marker. A nonzero value blocks another firing request in the same pass. It can survive skipped local activation. | `81:9443`, `81:945E`, `81:9481` |
| Absolute low RAM | $1F85 + X | 2 | Selected packed energy amount. Bits 0 through 7 are fractional, bits 8 through 13 are whole points, and writes force bits 14 and 15. One point is 256 units. | `81:94D6`, `81:94ED`, `81:94FD`, `81:950F` |
| Data bank $86 | $BA92 + X | 2 | Unsigned base cost in 1/256 point units at the even selector offset. The eight costs are 128, 128, 256, 16, 256, 256, 256 and 256. | `81:94E2` |
| Data bank $86 | $BAA4 + X | 2 | Unsigned extra cost for request $04, same units and offsets. The eight supplements are 640, 896, 256, 752, 256, 256, 256 and 128. | `81:9504` |
| Data bank $86 | $BB1F + Y | 1 | A zero gate leaves a locally activated candidate without the pose writes. At ordinary marker indexes 1 through 24, zeros occur at $12, $13 and $15, corresponding to actors $11, $12 and $14. | `81:9487`, `81:93F7` |
| Candidate weapon record at $1228 + $40 times slot index 0 through 7 | +$00 | 1 | Active byte. Incremented from zero only if the +$3D gate permits local activation. | `81:9478` |
| Candidate weapon record at $1228 + $40 times slot index 0 through 7 | +$0A | 1 | Special actor number equals 6 plus half the selector, plus 9 only for request $04. | `81:952C` |
| Candidate weapon record at $1228 + $40 times slot index 0 through 7 | +$0B | 1 | Variant. Selector $02 clears it during mapping and all local activations clear it again. | `81:9521`, `81:947B` |
| Candidate weapon record at $1228 + $40 times slot index 0 through 7 | +$3C | 1 | Byte index into the gun offset pairs. Recovery writes $2C when the gate permits. The variable path incorporates the post-selection flag nibble. | `81:9496`, `81:941E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:89CE` | `2B 94` | `81` | `81:942B` | `81:89CD` | Recovery passes selector $16 to the fixed firing helper in program bank $81. |
| `81:9453` | `3E 83 82` | encoded | `82:833E` | `81:9452` | Search the weapon pool and return byte accumulator with word indexes. |
| `81:9459` | `A5 94` | `81` | `81:94A5` | `81:9458` | Shared admission and mapping routine. Its nonzero-selector arm begins at $81:94D2. |
| `81:9462` | `FA 9F` | `81` | `81:9FFA` | `81:9461` | Command control with wide primary index saved and restored. |
| `81:946F` | `CD 88 80` | encoded | `80:88CD` | `81:946E` | Optional command queue call preserving status and index registers. |
| `81:947F` | `3D 9D` | `81` | `81:9D3D` | `81:947E` | Optional secondary Buster record after primary activation. |
| `81:949D` | `07 8F 84` | encoded | `84:8F07` | `81:949C` | Fixed sequence selection after writing the gun pair index. |
| `81:9411` | `07 8F 84` | encoded | `84:8F07` | `81:9410` | Variable sequence selection before computing the gun pair index. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:89CB

Dash recovery submits its fixed selector from the byte-width player action.

```asm
; Source    M   X   Instruction       Interpretation
81:89CB   8   8   LDA #$16          ; The recovery handler reaches this load on a pending request or a fresh Shot bit. It passes $16 directly.
81:89CD   8   8   JSR $942B         ; The callee returns to the recovery countdown at $81:89D0 on both acceptance and rejection.
```

### 81:942B

Save the fixed selector and check quota, per-pass ownership and the special selector gate.

```asm
; Source    M   X   Instruction       Interpretation
81:942B   8   8   STA $0000         ; Store the call argument in absolute low RAM. This differs from direct-page +$00 at the player base.
81:942E   8   8   LDA $809E75
81:9432   8   8   CMP $81853A
81:9436   8   8   BEQ $81:943D      ; Both compared bytes are $EE in the pinned image. The conditional flag write is bypassed.
81:9438   8   8   LDA #$80
81:943A   8   8   TSB $1F9E         ; The unequal path would set bit 7 at $1F9E.
81:943D   8   8   LDA $35
81:943F   8   8   CMP $67
81:9441   8   8   BCS $81:94A0      ; Reject an unsigned active count at or above the current quota.
81:9443   8   8   LDA $1F0D
81:9446   8   8   BNE $81:94A0      ; Reject a second marker in this pass.
81:9448   8   8   LDA $33
81:944A   8   8   CMP #$08
81:944C   8   8   BNE $81:9452      ; Only selector $08 receives the additional ownership test before allocation.
81:944E   8   8   LDA $7D
81:9450   8   8   BNE $81:94A0      ; For $08, reject even an ordinary request when charged ownership is nonzero.
81:9452   8   8   JSL $82833E       ; Search the eight $40-byte records for a zero first word. The helper sets M8 and leaves 16-bit indexes on either result.
```

### 81:9456

Map the request and commit its marker before checking local activation.

```asm
; Source    M   X   Instruction       Interpretation
81:9456   8  16   BNE $81:94A0      ; Z clear reports a full pool. Z set leaves X at a free candidate.
81:9458   8  16   JSR $94A5         ; The shared mapper keeps Y as the candidate during special-weapon debit. Its success exit restores X from Y and sets flags from the nonzero address.
81:945B   8  16   BEQ $81:94A0      ; Z set rejects admission or insufficient whole energy. Mapped actor zero can succeed because TYX supplies the success flags.
81:945D   8  16   INC A             ; Convert the actor number to a one-based marker.
81:945E   8  16   STA $1F0D         ; Publish the marker after any energy debit and before the +$3D gate.
81:9461   8  16   JSR $9FFA         ; The command helper saves X, narrows its indexes internally and restores X at width 16.
81:9464   8  16   BIT $87           ; V receives bit 6 of the player flag byte.
81:9466   8  16   BVC $81:9472      ; Skip the optional command if the bit is clear.
81:9468   8  16   LDA #$40
81:946A   8  16   TRB $87           ; Consume bit 6 only.
81:946C   8  16   LDA #$17
81:946E   8  16   JSL $8088CD       ; The command queue saves the status and both index registers, restoring the incoming widths.
81:9472   8  16   LDA $3D
81:9474   8  16   BNE $81:94A0      ; A nonzero +$3D skips local activation, leaving the marker and any debit intact.
81:9476   8  16   INC $35           ; Increment player ownership only on local activation.
81:9478   8  16   INC $0000,X       ; Activate the candidate by incrementing its zero first byte.
81:947B   8  16   STZ $000B,X       ; Clear the primary slot variant byte.
81:947E   8  16   JSR $9D3D         ; Allow an extra record for Buster actor $02. The helper preserves the primary X and can leave a nonzero hidden accumulator high byte if the rescan fails.
```

### 81:9481

Check the actor gate and use a fixed gun-offset pair independently of pose flags.

```asm
; Source    M   X   Instruction       Interpretation
81:9481   8  16   LDA $1F0D         ; Reload the marker, normally actor ID plus one.
81:9484   8  16   AND #$FF          ; The accumulator is byte-wide. This AND leaves its hidden high byte unchanged.
81:9486   8  16   TAY               ; Y is 16-bit. TAY transfers the full accumulator. The ordinary success path has a zero high byte.
81:9487   8  16   LDA $BB1F,Y       ; With DBR $86 and high byte zero, index $BB1F by the marker. Verified special actors $11, $12 and $14 have zero entries.
81:948A   8  16   BEQ $81:94A0      ; A zero entry skips the timer, slot pose and animation writes after activation.
81:948C   8  16   LDA #$10
81:948E   8  16   STA $50           ; Set the player firing timer to 16.
81:9490   8  16   STZ $6F           ; Reset the player sequence offset.
81:9492   8  16   LDA $0000         ; Read the original argument directly. This path does not add the low nibble of +$0F.
81:9495   8  16   ASL A
81:9496   8  16   STA $003C,X       ; Store twice the selector as the byte offset of a coordinate pair. Recovery passes $16, producing $2C.
81:9499   8  16   LDA $0000         ; Reload the undoubled selector for the player sequence.
81:949C   8  16   JSL $848F07       ; Select the sequence. The helper saves P at $84:8F07 and restores it at $84:8F50.
```

### 81:94A0

Consume every attempt and restore byte indexes.

```asm
; Source    M   X   Instruction       Interpretation
81:94A0   8  16   SEP #$10          ; The displayed entry mode is the post-scan path. Early rejects can arrive with X8 already set. SEP makes both paths identical.
81:94A2   8   8   STZ $59           ; Clear the pending request even if quota, allocation, mapping, energy or pose selection failed.
81:94A4   8   8   RTS               ; Return M8 and X8 to the action handler.
```

### 81:94D2

Special-weapon branch of the shared mapper. Y still points to the free candidate.

```asm
; Source    M   X   Instruction       Interpretation
81:94D2   8  16   REP #$20          ; The caller entered the mapper with M8 and X16. The branch at $81:94D0 skips this section for selector zero.
81:94D4  16  16   LDX $33           ; Read +$33 and +$34 together into X. A zero upper byte makes the even selector the byte offset for all three word tables.
81:94D6  16  16   LDA $1F85,X       ; Read the selected packed energy word.
81:94D9  16  16   BIT #$3F00        ; Test whole energy bits 8 through 13. Fractional energy alone cannot pass, even if it could pay a fractional cost.
81:94DC  16  16   BEQ $81:9533      ; Zero branches directly to SEP #$20 and RTS at $81:9533. Z stays set and the energy word remains unchanged.
81:94DE  16  16   AND #$3FFF        ; Discard the top two bits before subtraction.
81:94E1  16  16   SEC
81:94E2  16  16   SBC $BA92,X       ; Subtract the base cost from the low 14 bits with carry initially set.
81:94E5  16  16   BPL $81:94EA      ; A nonnegative difference skips the clamp.
81:94E7  16  16   LDA #$0000        ; Saturate an underfunded debit at zero.
81:94EA  16  16   ORA #$C000        ; Force the upper two bits on the stored word.
81:94ED  16  16   STA $1F85,X       ; Commit the base debit before considering the charged increment.
81:94F0  16  16   STZ $0004         ; Initialize the extra actor offset word to zero.
81:94F3  16  16   LDA $59
81:94F5  16  16   AND #$00FF        ; Ignore the adjacent byte loaded with the request.
81:94F8  16  16   CMP #$0004
81:94FB  16  16   BNE $81:9518      ; Only request $04 enters the additional debit and actor offset path.
81:94FD  16  16   LDA $1F85,X
81:9500  16  16   AND #$3FFF        ; Remove the two forced bits from the already debited amount.
81:9503  16  16   SEC
81:9504  16  16   SBC $BAA4,X       ; Subtract the charged supplement at the same selector offset.
81:9507  16  16   BPL $81:950C      ; A nonnegative result bypasses the second clamp.
81:9509  16  16   LDA #$0000        ; Saturate again if the supplement exceeds the remainder.
81:950C  16  16   ORA #$C000        ; Reapply both top bits.
81:950F  16  16   STA $1F85,X       ; Store the final packed charged balance.
81:9512  16  16   LDA #$0009
81:9515  16  16   STA $0004         ; Use nine as the charged actor-number increment.
```

### 81:9518

Build the actor ID after energy admission.

```asm
; Source    M   X   Instruction       Interpretation
81:9518  16  16   SEP #$20          ; Narrow only the accumulator. Both indexes remain words.
81:951A   8  16   LDA $33
81:951C   8  16   CMP #$02
81:951E   8  16   BNE $81:9524      ; Selector $02 alone clears the candidate variant at this early stage.
81:9520   8  16   TYX               ; Recover the candidate record address from Y.
81:9521   8  16   STZ $000B,X       ; Zero the variant before the caller checks +$3D.
81:9524   8  16   LSR A             ; Divide the unsigned selector byte by two.
81:9525   8  16   CLC
81:9526   8  16   ADC #$06          ; Add six to get ordinary actors 7 through 14 for selectors 2 through 16 in steps of two.
81:9528   8  16   CLC
81:9529   8  16   ADC $0004         ; Add the low byte of the scratch offset. Charged actors are 16 through 23.
81:952C   8  16   STA $000A,Y       ; Replace the provisional Buster mapping. The shared exit at $81:952F reads this byte and restores X from Y.
```

### 81:93F1

Compare the adjacent variable-pose entry after its own activation step.

```asm
; Source    M   X   Instruction       Interpretation
81:93F1   8  16   LDA $1F0D
81:93F4   8  16   AND #$FF
81:93F6   8  16   TAY               ; Transfer the marker using the same M8 to X16 convention.
81:93F7   8  16   LDA $BB1F,Y       ; Read the same actor-dependent pose gate.
81:93FA   8  16   BEQ $81:9426      ; If zero, branch to the other cleanup.
81:93FC   8  16   LDA #$10
81:93FE   8  16   STA $50           ; Initialize the same timer to 16.
81:9400   8  16   STZ $6F           ; Clear the sequence offset.
81:9402   8  16   LDA $13
81:9404   8  16   STA $0001         ; Keep the previous sequence countdown in absolute $0001.
81:9407   8  16   PHX               ; Save the wide primary slot address.
81:9408   8  16   LDA $0F
81:940A   8  16   AND #$0F          ; Isolate the current sequence flag nibble.
81:940C   8  16   CLC
81:940D   8  16   ADC $0000         ; Add the incoming pose base before selecting the sequence.
81:9410   8  16   JSL $848F07       ; Selection refreshes player +$0F and +$13 at $84:8F44 and $84:8F3E.
81:9414   8  16   PLX               ; Restore the primary slot index.
81:9415   8  16   LDA $0F           ; Read the newly selected sequence flags, which may differ from the flags before the call.
81:9417   8  16   AND #$0F
81:9419   8  16   CLC
81:941A   8  16   ADC $0000         ; Add the new low nibble to the saved base.
81:941D   8  16   ASL A
81:941E   8  16   STA $003C,X       ; Write twice that sum to the slot. The fixed path at $81:9492 never performs this addition.
81:9421   8  16   LDA $0001
81:9424   8  16   STA $13           ; Restore the pre-call countdown and fall through to the other cleanup.
```

## Sources

- `docs/parity/x1-charge-admission.md`
- `docs/parity/x1-charge-admission-source.json`
- `XSharpShared/Engine/Players/X1/X1ArmBusterControl.cs`
- `XSharpShared/Engine/Players/NativeWeaponEnergyCost.cs`
- `XSharp/Engine/PlayerWeapons.cs`
- `EnemyExtractor/PlayerWeaponExtractor.ChameleonSting.cs`
- `XSharp/Engine/Entities/PlayerX1GunPose.cs`
- `XSharp.Tests/NativeWeaponEnergyTests.cs`
- `docs/parity/native-code/x1/x1-dash-command.md`
- `docs/parity/native-code/x1/x1-buster-charge.md`

## Open questions

- The Chameleon Sting extractor sets minimumShotEnergy to 1 with 256 units per point. PlayerWeapons.TryFireSelectedWeapon compares the raw amount to that minimum and debits only after the fire callback succeeds. At 128 units the native $3F00 test rejects the shot, while the generated minimum alone allows it. No installed profile or live callback was exercised.
- X1ArmBusterControl.GunPose adds the low nibble to the supplied base. The recovery caller needs an effective zero nibble to obtain $2C. Actual pose selection in each managed action was not replayed.
- DBR $86 follows the reset setup at $80:801B and the existing pinned table layout. The code reads +$34 as the high byte of the selector for debit indexing. All documented table bounds assume this byte is zero. No dynamic bank or selector trace was taken.
- If the secondary Buster scan exhausts the pool after primary actor $02, the scan can retain $14 in the hidden high byte from the final $1428 stride. The M8 AND cannot clear it before the wide TAY. This would index $86:CF22 rather than $86:BB22. Both bytes are nonzero in this revision. Reachability in normal play remains open.
- The meaning of player +$3D, the complete set of external marker consumers and the runtime visibility of suppressed poses remain unresolved. No emulation was performed.

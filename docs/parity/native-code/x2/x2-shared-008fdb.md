# X2 — Playback admission, packed controller words and the shared return

Entry `$00:8FDB` at file offset `$000FDB` in the unheadered image. The jump target is an RTS shared by playback phases $04 and $06, selected via $00:8E59 with D=0, DBR=$06, M8/X8 and decimal mode clear. Phase $04 posts $1E18 before testing a signed gate. If active, the gate increments modulo 256, forces bit seven on and skips the rest whenever the updated byte intersects $1F33. The accepted path conditionally advances the input stream, checks $1F37 before the ordinary work calls and gives stream completion priority over a signed outcome and raw health. Phase $06 omits the input reader and explicit RNG step. Its own increment and $CE8C together advance $09CC twice per admitted call in the empty-scene regression. This entry has no common result in A or P. Each caller reaches it with distinct flags.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1E18 | 1 | Set to one even on a rejected visit. | `00:8F77` |
| Low WRAM | $1F32 | 1 | Bit seven enables the wrapping admission phase. | `00:8F7A`, `00:8F7F`, `00:8F84`, `00:8F87` |
| Low WRAM | $1F33 | 1 | Reject if any masked phase bit is one. | `00:8F8A` |
| Low WRAM | $1F24 | 1 | Nonzero inhibits the stream reader. | `00:8F92` |
| Low WRAM | $1F37 | 1 | Separate route selected before the explicit RNG and scene calls. | `00:8F9A` |
| Low WRAM | $1F36 | 1 | Signed outcome. Only negative values force the early reset here. | `00:8FBE` |
| Low WRAM | $1F71 | 1 | Cleared only if stream completion and the signed outcome both fall through. | `00:8FC6` |
| Low WRAM | $09FF | 1 | Unmasked player health byte. | `00:8FC9` |
| Low WRAM | $09CC | 1 | Counter incremented explicitly in phase six as well as inside the object pass. | `00:9015`, `00:9018` |
| Low WRAM | $1F1C | 1 | Nonzero ends phase six even before the header reaches four. | `00:9029` |
| Low WRAM | $09D6 | 2 | RNG word restored on stream termination, subject to later advancement. | `00:E428`, `00:E42F` |
| Low WRAM | $0A0E | 2 | Held controller. The phase-six selector clears the low byte, the state-four reader clears both. | `00:8FD2`, `00:E28B`, `00:E291`, `00:E448`, `00:E45A`, `00:E467`, `00:E475` |
| Low WRAM | $0A10 | 2 | Previous held word. | `00:8FD5`, `00:E28E`, `00:E294`, `00:E460`, `00:E479` |
| Low WRAM | $0A12 | 2 | Rising edges. | `00:8FD8`, `00:E46B`, `00:E47D` |
| Direct page $0000 | $39 | 4 | Four phase bytes reset together. The third indexes this table. | `00:8E57`, `00:8FD0`, `00:902E`, `00:9030`, `00:9032`, `00:9034` |
| Direct page $0000 | $00 | 1 | Temporary masked component for each half of the held word. | `00:E43D`, `00:E446`, `00:E451`, `00:E458` |
| Bank $7F | $8400 | 1 | Even state offset. Zero initializes, two decodes, four clears. | `00:8FB6`, `00:9021`, `00:E379`, `00:E422` |
| Bank $7F | $8401 | 1 | Duration decremented with wrap. Reload uses the low six bits of byte b. | `00:E3FB`, `00:E401`, `00:E413` |
| Bank $7F | $8402 | 2 | Saved RNG value. | `00:E425`, `00:E42C` |
| Bank $7F | $8408 | 2 | Byte cursor from $8440, advanced in steps of two. | `00:E406`, `00:E40B`, `00:E435` |
| Bank $7F | $840D | 2 | Exclusive length checked only after advancing. | `00:E41B` |
| Bank $7F | $8440 + cursor | 2 | Packed controller a and controller-duration byte b. | `00:E40E`, `00:E438`, `00:E43F`, `00:E44C`, `00:E453` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:8E60` | `75 8F` | `00` | `00:8F75` | `00:8E59` | Phase $04. Test admission and conditionally advance playback. |
| `00:8E62` | `15 90` | `00` | `00:9015` | `00:8E59` | Phase $06. Run the completion loop. |
| `00:E383` | `89 E3` | `00` | `00:E389` | `00:E37C` | Header initialization, covered in x2-additional-checkpoints-06. |
| `00:E385` | `F9 E3` | `00` | `00:E3F9` | `00:E37C` | Advance packed input on subsequent calls. |
| `00:E387` | `70 E4` | `00` | `00:E470` | `00:E37C` | Clear the three controller words on every completed visit. |
| `00:8F90` | `DB 8F` | `00` | `00:8FDB` | `00:8F8F` | Reject through the shared RTS. A holds the nonzero intersection, C and V are unchanged. |
| `00:8F98` | `8B E2` | `00` | `00:E28B` | `00:8F97` | Save the previous controller and dispatch by stream state. |
| `00:8FA0` | `42 CB 08` | encoded | `08:CB42` | `00:8F9F` | Advance the RNG before the scene calls. |
| `00:8FA4` | `73 CE` | `00` | `00:CE73` | `00:8FA3` | Run the object pass. Its $CE8C instruction increments $09CC. |
| `00:8FA7` | `50 DC` | `00` | `00:DC50` | `00:8FA6` | Process camera-dependent work. |
| `00:8FAA` | `3E 9F` | `00` | `00:9F3E` | `00:8FA9` | Run the pause admission checks, including masked health. |
| `00:8FB4` | `5A D2` | `00` | `00:D25A` | `00:8FB3` | Pack the display queues and submit to the C4 path. |
| `00:8FC4` | `2E 90` | `00` | `00:902E` | `00:8FC3` | Negative outcome goes directly to the reset path. |
| `00:9019` | `73 CE` | `00` | `00:CE73` | `00:9018` | Run object work including a second increment at $CE8C. |
| `00:901C` | `50 DC` | `00` | `00:DC50` | `00:901B` | Run the camera pass. |
| `00:901F` | `5A D2` | `00` | `00:D25A` | `00:901E` | Submit display work before testing either exit condition. |
| `00:9039` | `B6 81` | `00` | `00:81B6` | `00:9038` | Clear the task word at $60 using X=$30. |
| `00:903E` | `B6 81` | `00` | `00:81B6` | `00:903D` | Clear the task word at $70 using X=$40. |
| `00:9041` | `19 86` | `00` | `00:8619` | `00:9040` | Transfer to the fade path, retaining the original return address. |
| `00:E298` | `70 E3` | `00` | `00:E370` | `00:E297` | Tail-enter the header dispatcher. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8E57

Existing phase dispatch. The selected handlers tail-return through $8FDB or change route.

```asm
; Source    M   X   Instruction       Interpretation
00:8E57   8   8   LDX $3B           ; X is an even byte offset at D=0.
00:8E59   8   8   JMP ($8E5C,X)     ; Use the program-bank table. Only the last two words are followed here.
```

### 00:8F75

Phase $04. Admission precedes input, RNG and the other calls.

```asm
; Source    M   X   Instruction       Interpretation
00:8F75   8   8   LDA #$01
00:8F77   8   8   STA $1E18         ; Store one even on the rejection path.
00:8F7A   8   8   LDA $1F32
00:8F7D   8   8   BPL $00:8F92      ; Nonnegative $1F32 bypasses the mask with no increment.
00:8F7F   8   8   INC $1F32         ; Increment in byte mode, including $FF to $00.
00:8F82   8   8   LDA #$80
00:8F84   8   8   TSB $1F32         ; Force the sign bit on again. TSB Z is superseded by LDA.
00:8F87   8   8   LDA $1F32
00:8F8A   8   8   AND $1F33         ; Use all eight mask bits.
00:8F8D   8   8   BEQ $00:8F92      ; A zero intersection admits this visit.
00:8F8F   8   8   JMP $8FDB         ; Reject through the shared RTS. A holds the nonzero intersection, C and V are unchanged.
```

### 00:8F92

Admitted visit. Nonzero $1F37 leaves the path before the work calls.

```asm
; Source    M   X   Instruction       Interpretation
00:8F92   8   8   LDA $1F24
00:8F95   8   8   BNE $00:8F9A      ; Skip the reader if the player inhibit byte is nonzero.
00:8F97   8   8   JSR $E28B         ; Save the previous controller and dispatch by stream state.
00:8F9A   8   8   LDA $1F37
00:8F9D   8   8   BNE $00:8FEE      ; Any nonzero value selects the separate $8FEE route. Its first BPL consumes this load.
00:8F9F   8   8   JSL $08CB42       ; Advance the RNG before the scene calls.
00:8FA3   8   8   JSR $CE73         ; Run the object pass. Its $CE8C instruction increments $09CC.
00:8FA6   8   8   JSR $DC50         ; Process camera-dependent work.
00:8FA9   8   8   JSR $9F3E         ; Run the pause admission checks, including masked health.
00:8FAC   8   8   BRA $00:8FB3      ; Proceed straight to display packing, skipping $8FAE.
```

### 00:8FB3

Check completion before the signed outcome.

```asm
; Source    M   X   Instruction       Interpretation
00:8FB3   8   8   JSR $D25A         ; Pack the display queues and submit to the C4 path.
00:8FB6   8   8   LDA $7F8400
00:8FBA   8   8   CMP #$04
00:8FBC   8   8   BEQ $00:8FCE      ; End of input wins even if $1F36 is negative.
00:8FBE   8   8   LDA $1F36
00:8FC1   8   8   BPL $00:8FC6      ; Zero and positive outcomes proceed to raw health.
00:8FC3   8   8   JMP $902E         ; Negative outcome goes directly to the reset path.
```

### 00:8FC6

Clear the latch only on the health path. Select phase six or return unchanged.

```asm
; Source    M   X   Instruction       Interpretation
00:8FC6   8   8   STZ $1F71         ; Clear before testing the player byte.
00:8FC9   8   8   LDA $09FF         ; Read all eight bits. In particular $80 survives.
00:8FCC   8   8   BNE $00:8FDC      ; The branch stub returns with N and Z from the raw byte.
00:8FCE   8   8   LDA #$06
00:8FD0   8   8   STA $3B           ; Advance the playback phase to six.
00:8FD2   8   8   STZ $0A0E         ; Clear only the low byte of each of the three controller words.
00:8FD5   8   8   STZ $0A10
00:8FD8   8   8   STZ $0A12         ; High bytes survive if the reader has not already cleared them.
00:8FDB   8   8   RTS               ; This single RTS consumes the original short return address. No status restoration.
```

### 00:8FDC

Nonzero health branch stub.

```asm
; Source    M   X   Instruction       Interpretation
00:8FDC   8   8   BRA $00:8FDB      ; Jump back to the shared return without changing P.
```

### 00:9015

Phase six increments once here and once in $CE73, then checks the end conditions.

```asm
; Source    M   X   Instruction       Interpretation
00:9015   8   8   INC $09CC         ; Add one modulo 256 before running the pass.
00:9018   8   8   JSR $CE73         ; Run object work including a second increment at $CE8C.
00:901B   8   8   JSR $DC50         ; Run the camera pass.
00:901E   8   8   JSR $D25A         ; Submit display work before testing either exit condition.
00:9021   8   8   LDA $7F8400
00:9025   8   8   CMP #$04
00:9027   8   8   BEQ $00:902E      ; Stream state four resets unconditionally.
00:9029   8   8   LDA $1F1C
00:902C   8   8   BEQ $00:8FDB      ; A zero signal takes the shared RTS with Z set.
00:902E   8   8   STZ $39           ; Clear four consecutive phase bytes.
00:9030   8   8   STZ $3A
00:9032   8   8   STZ $3B
00:9034   8   8   STZ $3C
00:9036   8   8   LDX #$30
00:9038   8   8   JSR $81B6         ; Clear the task word at $60 using X=$30.
00:903B   8   8   LDX #$40
00:903D   8   8   JSR $81B6         ; Clear the task word at $70 using X=$40.
00:9040   8   8   JMP $8619         ; Transfer to the fade path, retaining the original return address.
```

### 00:E28B

Existing reader prefix in the normal data bank.

```asm
; Source    M   X   Instruction       Interpretation
00:E28B   8   8   LDA $0A0E
00:E28E   8   8   STA $0A10         ; Save the old held low byte.
00:E291   8   8   LDA $0A0F
00:E294   8   8   STA $0A11         ; Save the high byte alongside it.
00:E297   8   8   JMP $E370         ; Tail-enter the header dispatcher.
```

### 00:E370

The program-bank dispatch table and the data bank differ.

```asm
; Source    M   X   Instruction       Interpretation
00:E370   8   8   PHB               ; Save DBR, D and P in that order.
00:E371   8   8   PHD
00:E372   8   8   PHP
00:E373   8   8   SEP #$30
00:E375   8   8   LDA #$7F
00:E377   8   8   PHA
00:E378   8   8   PLB               ; DBR is now $7F. D stays zero.
00:E379   8   8   LDX $8400         ; Read the byte offset in $7F:8400.
00:E37C   8   8   JSR ($E383,X)     ; JSR uses bank $00. Zero selects the previously reviewed initialization, two the decoder and four the clear.
```

### 00:E37F

Restore byte widths and the caller environment. M16/X16 on the decoder return.

```asm
; Source    M   X   Instruction       Interpretation
00:E37F  16  16   PLP               ; PLP restores M8/X8. The state-four entry also reaches this instruction with X8.
```

### 00:E380

Finish restoring the environment.

```asm
; Source    M   X   Instruction       Interpretation
00:E380   8   8   PLD               ; Restore the direct page.
00:E381   8   8   PLB               ; Restoring DBR=$06 leaves N and Z clear.
00:E382   8   8   RTS               ; Return directly to $8F9A.
```

### 00:E3F9

State two. The countdown is eight bits while the stream cursor is sixteen.

```asm
; Source    M   X   Instruction       Interpretation
00:E3F9   8   8   REP #$10          ; Widen both indexes without widening A.
00:E3FB   8  16   LDA $8401
00:E3FE   8  16   DEC A             ; A zero input underflows to $FF instead of advancing.
00:E3FF   8  16   BEQ $00:E406      ; Advance only when the decrement yields zero.
00:E401   8  16   STA $8401         ; Keep the decremented count and decode the same pair.
00:E404   8  16   BRA $00:E435      ; Skip the cursor and boundary checks.
```

### 00:E406

Advance one pair. The new duration is loaded before either end check.

```asm
; Source    M   X   Instruction       Interpretation
00:E406   8  16   LDX $8408         ; Read the old byte offset.
00:E409   8  16   INX
00:E40A   8  16   INX
00:E40B   8  16   STX $8408         ; Publish the cursor plus two before reading the next record.
00:E40E   8  16   LDA $8441,X       ; The upper two bits of the second byte belong to controller data.
00:E411   8  16   AND #$3F
00:E413   8  16   STA $8401         ; Even a terminating visit replaces the duration.
00:E416   8  16   CPX #$1BFE
00:E419   8  16   BEQ $00:E420      ; Stop on exact equality, without an unsigned greater-than test here.
00:E41B   8  16   CPX $840D
00:E41E   8  16   BCC $00:E435      ; Otherwise only a cursor strictly below the length can continue.
00:E420   8  16   LDA #$04
00:E422   8  16   STA $8400         ; Publish completed state four.
00:E425   8  16   LDA $8402
00:E428   8  16   STA $0009D6       ; Restore the low RNG byte saved at initialization.
00:E42C   8  16   LDA $8403
00:E42F   8  16   STA $0009D7       ; Restore its companion byte.
00:E433   8  16   BRA $00:E470      ; Join the word clear with X16. Dispatching directly to that clear uses X8.
```

### 00:E435

Decode packed bytes a and b into a held word and rising edges.

```asm
; Source    M   X   Instruction       Interpretation
00:E435   8  16   LDX $8408
00:E438   8  16   LDA $8440,X       ; Read a from the current pair.
00:E43B   8  16   AND #$CF
00:E43D   8  16   STA $00           ; Retain a AND $CF in direct scratch.
00:E43F   8  16   LDA $8441,X
00:E442   8  16   LSR A
00:E443   8  16   LSR A
00:E444   8  16   AND #$10          ; Move b bit six to high-controller bit four.
00:E446   8  16   ORA $00
00:E448   8  16   STA $000A0F       ; Write the combined high byte.
00:E44C   8  16   LDA $8440,X
00:E44F   8  16   AND #$30          ; Use a bits four and five for the low controller byte.
00:E451   8  16   STA $00
00:E453   8  16   LDA $8441,X
00:E456   8  16   AND #$80          ; Bring in bit seven of b.
00:E458   8  16   ORA $00
00:E45A   8  16   STA $000A0E       ; Other low-byte bits remain clear.
00:E45E   8  16   REP #$20
00:E460  16  16   LDA $000A10       ; Read the previous held word as a whole.
00:E464  16  16   EOR #$FFFF
00:E467  16  16   AND $000A0E       ; New edges equal current AND complement of previous.
00:E46B  16  16   STA $000A12       ; Write the rising-edge word.
00:E46F  16  16   RTS               ; Return to PLP with M16/X16.
```

### 00:E470

State four or the transition to it. No index operand depends on the incoming index width.

```asm
; Source    M   X   Instruction       Interpretation
00:E470   8   8   REP #$20          ; Force word A.
00:E472  16   8   LDA #$0000
00:E475  16   8   STA $000A0E       ; Clear all sixteen bits of held input.
00:E479  16   8   STA $000A10       ; Clear the previous word.
00:E47D  16   8   STA $000A12       ; Clear all edge bits.
00:E481  16   8   RTS               ; The dispatcher restores P, D and DBR.
```

## Sources

- `docs/parity/native-code/x2/x2-pool-f90d-10.md`
- `docs/parity/native-code/x2/x2-service-00d834.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-06.md`
- `docs/parity/native-code/x2/x2-boss-victory.md`
- `docs/parity/native-code/x2/x2-shared-00859d.md`
- `docs/parity/native-code/x2/x2-proximity.md`
- `docs/parity/native-code/x2/x2-service-00d25a.md`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/NativeCrystalHunter.cs`
- `XSharpShared/Engine/Players/X2/X2CrystalHunterTimeControl.cs`
- `XSharp.Tests/X2CrystalHunterTests.cs`
- `tools/parity/test_x2_bank00_services.py`

## Open questions

- X2CrystalHunterTimeControl.Admit matches the mask-one alternation for 482 visits from $80, including the wrap. The CPU reads a separate mask and can produce other patterns. BaseEngine also gates its call around freeze states. Establish live mask values and freeze interaction before extending that comparison. Ordinary victory routing in x2-boss-victory uses different priorities from this playback loop.
- A full bounded empty-scene run starts $09CC at $FF and the RNG word at $634B. A rejection leaves both intact. An admitted phase $04 ends at $00 and $2974. Phase $06 ends at $01 and $634B. The ROM loader installs the real $7E:2680 service. Device reads assume $7F5E and $6620 both zero, with no hardware progress inferred. Independent call interceptions test route priority even when the services would modify shared fields.
- A separate regression feeds synthetic packed pairs to the real reader, including a zero counter, a length already passed and the exact $1BFE cap. Initial header setup remains in x2-additional-checkpoints-06. Capture live input durations, simultaneous signals and the fade handoff before equating admitted calls with displayed frames. The tested paths do not establish a caller for $8FAE or $8FDE.

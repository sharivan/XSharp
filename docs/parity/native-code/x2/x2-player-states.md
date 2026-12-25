# X2 — Player dispatch, walk startup and ground speed selection

The X2 player entry sets D=$09D8 and selects an outer handler by +$01. Its active route consumes an optional state request and indexes 51 contiguous bank-$08 words at $08:9634 with +$02. The neutral, walk-start and sustained-walk handlers each dispatch +$03 separately. On uninterrupted flat ground the first direction chooses 02/00 without applying velocity. Walk startup loads 5 and decrements immediately, so only four calls add $0100 each. Expiry writes 04/00 and retains $0100 without displacement. The following update selects and applies $0178. XSharp comparisons should check both stored speed and displacement on these two transitions. The retained X2 command-dash CSV (case held, steps 10 through 16) independently shows X in subpixels 32768, 33024, 33280, 33536, 33792, 33792, 34168 and vx 0, 256, 256, 256, 256, 256, 376. This is static analysis with an existing capture, without a new emulator run.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page $09D8 | +$01 | 1 | Outer player phase as a byte offset. The active phase uses $02. | `08:9479`, `08:94E6` |
| Player direct page $09D8 | +$02 | 1 | Main state byte. Even offsets $00, $02 and $04 select neutral, startup and sustained walk. Multiplication by three also selects the movement record. | `08:962F`, `08:B9BA`, `08:C664`, `08:BE74` |
| Player direct page $09D8 | +$03 | 1 | Substate byte within the selected state. The three reviewed ground handlers use $00 on entry and $02 on repeat. | `08:962B`, `08:969A`, `08:974A`, `08:97B1`, `08:97BC`, `08:C666` |
| Player direct page $09D8 | +$04 | 3 | Packed X coordinate in 1/256 pixel units. The fractional byte precedes the two integer bytes. Integration adds a sign-extended velocity and propagates carry through +$06. | `00:D9E6`, `00:D9EA`, `00:D9F6`, `00:D9FE` |
| Player direct page $09D8 | +$11 | 1 | Committed flags. Bit 6 supplies directional selection when vx is zero. | `08:94C1`, `08:D742`, `08:D749` |
| Player direct page $09D8 | +$1A | 2 | Signed horizontal speed in subpixels per movement update. The speed can survive an update with no integration. | `08:BE8C`, `08:BEAE`, `08:D71C`, `08:D71E`, `08:D72A`, `00:D9E8`, `00:D9EE` |
| Player direct page $09D8 | +$1C | 2 | Vertical speed copied as a word from the movement record. | `08:BE91` |
| Player direct page $09D8 | +$1E | 1 | Fifth byte of the movement record, zero on the reviewed ground records. | `08:BE98` |
| Player direct page $09D8 | +$2B | 2 | Two separate contact bytes ORed into +$5E before dispatch. | `08:9436`, `08:9438` |
| Player direct page $09D8 | +$2E | 1 | Surface classification input. For ordinary low codes the thresholds are 3, 5, 9 and 13. Input zero returns raw class four. | `08:D6FC` |
| Player direct page $09D8 | +$37 | 1 | Held input high byte. Masks $01, $02, $04 and $08 are Right, Left, Down and Up respectively. | `08:971A`, `08:9730`, `08:9784`, `08:97ED`, `08:B96A` |
| Player direct page $09D8 | +$3B | 1 | Fresh input high byte. Mask $40 requests Shot and $80 requests Jump. | `08:96DE`, `08:96EC`, `08:976A`, `08:9775`, `08:97D0`, `08:97DB` |
| Player direct page $09D8 | +$4E | 1 | Walk-start countdown loaded with five and decremented on entry and repeats after contact and direction checks. | `08:975C`, `08:97A0` |
| Player direct page $09D8 | +$4F | 1 | Context-specific resume window. Sustained release writes ten, a matching horizontal obstruction clears it and neutral decrements before testing whether to skip startup. | `08:96FB`, `08:96FF`, `08:9711`, `08:97F5`, `08:980A` |
| Player direct page $09D8 | +$5C | 2 | Separate speed word initialized to $0178. It is distinct from the word used by the horizontal integrator. | `08:C66E` |
| Player direct page $09D8 | +$5E | 1 | Snapshot of +$2B OR +$2C. Bits 0 and 1 block the matching held direction, bit 2 is the support test. | `08:943A`, `08:96D1`, `08:9788`, `08:978F`, `08:97F1`, `08:97FA` |
| Player direct page $09D8 | +$69 | 1 | Requested orientation. Left writes $00 and Right writes $40. The 16-bit BIT at +$68 tests bit 6 of this high byte via V. | `08:94BF`, `08:B970`, `08:B979`, `08:BE84`, `08:BEA6` |
| Player direct page $09D8 | +$A3 | 1 | Pending transition. Bit 7 marks a request and bits 0 through 6 supply the state offset when accepted. | `08:9611`, `08:961A`, `08:962D`, `08:B9A8` |
| Player direct page $09D8 | +$A5 | 1 | Bit 7 requests a substate override on acceptance. The neutral initializer separately clears bit 4. | `08:9621`, `08:9627`, `08:96AD` |
| Player direct page $09D8 | +$A6 | 1 | Replacement substate copied after the state setter clears +$03 when +$A5 bit 7 is set. | `08:9629` |
| ROM $08:9634 | +$00 | 102 | 51 little-endian words ending immediately before $08:969A. Even byte offsets $00 through $64 map to code in program bank $08. | `08:9631` |
| ROM $06:AE5D | +$00 | 18 | First three six-byte movement records under DBR=$06. Word zero is horizontal magnitude ($0000, $0100, $0178 respectively), word two is vertical velocity and byte four feeds +$1E. Byte five is not read by this helper. | `08:BE81`, `08:BE8E`, `08:BE95` |
| ROM $06:AF11 | +$00 | 12 | Six little-endian speed magnitudes indexed by twice the directional class under DBR=$06. Indices zero through five read $01C8, $0178, $0198, $0178, $0178 and $0178. Classes four and five give identical magnitudes before sign selection. | `08:BEA3` |
| ROM $06:B08F | +$00 | 4 | Directional permutation for raw classes zero through three under DBR=$06. It swaps zero with one and two with three. | `08:D736`, `08:D74E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:CEA5` | `28 94 08` | encoded | `08:9428` | `00:CEA4` | Long call to the player update when $1F24 is zero. |
| `08:94C6` | `CA 94` | `08` | `08:94CA` | `08:947B` | Outer phase $00 enters initialization. The caller uses +$01 directly as a byte offset. |
| `08:94C8` | `CB 95` | `08` | `08:95CB` | `08:947B` | Outer phase $02 enters the active player path. |
| `08:9634` | `9A 96` | `08` | `08:969A` | `08:9631` | State $00. Neutral ground control. |
| `08:9636` | `4A 97` | `08` | `08:974A` | `08:9631` | State $02. Walk startup. |
| `08:9638` | `B1 97` | `08` | `08:97B1` | `08:9631` | State $04. Sustained walk. |
| `08:963A` | `27 98` | `08` | `08:9827` | `08:9631` | State $06. Jump substate dispatch. |
| `08:963C` | `A2 98` | `08` | `08:98A2` | `08:9631` | State $08. Fall substate dispatch. |
| `08:963E` | `79 99` | `08` | `08:9979` | `08:9631` | State $0A. Bank-$08 target only. Behavior unreviewed here. |
| `08:9640` | `32 A6` | `08` | `08:A632` | `08:9631` | State $0C. Bank-$08 target only. Behavior unreviewed here. |
| `08:9642` | `CD 99` | `08` | `08:99CD` | `08:9631` | State $0E. Bank-$08 target only. Behavior unreviewed here. |
| `08:9644` | `8C 9A` | `08` | `08:9A8C` | `08:9631` | State $10. Wall-kick handler identified by the X2 wall-kick source review. |
| `08:9646` | `A6 9B` | `08` | `08:9BA6` | `08:9631` | State $12. Bank-$08 target only. Behavior unreviewed here. |
| `08:9648` | `70 9C` | `08` | `08:9C70` | `08:9631` | State $14. Ground dash in the X2 release review. |
| `08:964A` | `26 A7` | `08` | `08:A726` | `08:9631` | State $16. Bank-$08 target only. Behavior unreviewed here. |
| `08:964C` | `34 A7` | `08` | `08:A734` | `08:9631` | State $18. Bank-$08 target only. Behavior unreviewed here. |
| `08:964E` | `AD B0` | `08` | `08:B0AD` | `08:9631` | State $1A. Bank-$08 target only. Behavior unreviewed here. |
| `08:9650` | `35 A7` | `08` | `08:A735` | `08:9631` | State $1C. Bank-$08 target only. Behavior unreviewed here. |
| `08:9652` | `3E A7` | `08` | `08:A73E` | `08:9631` | State $1E. Shares its target with offset $46. |
| `08:9654` | `85 9D` | `08` | `08:9D85` | `08:9631` | State $20. Post-dash in the X2 release review. |
| `08:9656` | `DC A5` | `08` | `08:A5DC` | `08:9631` | State $22. Bank-$08 target only. Behavior unreviewed here. |
| `08:9658` | `45 B2` | `08` | `08:B245` | `08:9631` | State $24. Bank-$08 target only. Behavior unreviewed here. |
| `08:965A` | `82 B2` | `08` | `08:B282` | `08:9631` | State $26. Bank-$08 target only. Behavior unreviewed here. |
| `08:965C` | `C1 B2` | `08` | `08:B2C1` | `08:9631` | State $28. Bank-$08 target only. Behavior unreviewed here. |
| `08:965E` | `F6 B2` | `08` | `08:B2F6` | `08:9631` | State $2A. Bank-$08 target only. Behavior unreviewed here. |
| `08:9660` | `A4 B3` | `08` | `08:B3A4` | `08:9631` | State $2C. Bank-$08 target only. Behavior unreviewed here. |
| `08:9662` | `B2 B3` | `08` | `08:B3B2` | `08:9631` | State $2E. Bank-$08 target only. Behavior unreviewed here. |
| `08:9664` | `B4 B3` | `08` | `08:B3B4` | `08:9631` | State $30. Bank-$08 target only. Behavior unreviewed here. |
| `08:9666` | `B4 B5` | `08` | `08:B5B4` | `08:9631` | State $32. Bank-$08 target only. Behavior unreviewed here. |
| `08:9668` | `B5 B5` | `08` | `08:B5B5` | `08:9631` | State $34. Bank-$08 target only. Behavior unreviewed here. |
| `08:966A` | `12 B6` | `08` | `08:B612` | `08:9631` | State $36. Bank-$08 target only. Behavior unreviewed here. |
| `08:966C` | `13 B6` | `08` | `08:B613` | `08:9631` | State $38. Bank-$08 target only. Behavior unreviewed here. |
| `08:966E` | `34 B6` | `08` | `08:B634` | `08:9631` | State $3A. Bank-$08 target only. Behavior unreviewed here. |
| `08:9670` | `B3 B3` | `08` | `08:B3B3` | `08:9631` | State $3C. Bank-$08 target only. Behavior unreviewed here. |
| `08:9672` | `B5 B3` | `08` | `08:B3B5` | `08:9631` | State $3E. Bank-$08 target only. Behavior unreviewed here. |
| `08:9674` | `B6 B3` | `08` | `08:B3B6` | `08:9631` | State $40. Bank-$08 target only. Behavior unreviewed here. |
| `08:9676` | `3A B4` | `08` | `08:B43A` | `08:9631` | State $42. Bank-$08 target only. Behavior unreviewed here. |
| `08:9678` | `22 B5` | `08` | `08:B522` | `08:9631` | State $44. Bank-$08 target only. Behavior unreviewed here. |
| `08:967A` | `3E A7` | `08` | `08:A73E` | `08:9631` | State $46. Shares its target with offset $1E. |
| `08:967C` | `A0 A7` | `08` | `08:A7A0` | `08:9631` | State $48. Bank-$08 target only. Behavior unreviewed here. |
| `08:967E` | `BA A7` | `08` | `08:A7BA` | `08:9631` | State $4A. Bank-$08 target only. Behavior unreviewed here. |
| `08:9680` | `34 A8` | `08` | `08:A834` | `08:9631` | State $4C. Bank-$08 target only. Behavior unreviewed here. |
| `08:9682` | `AC AD` | `08` | `08:ADAC` | `08:9631` | State $4E. Bank-$08 target only. Behavior unreviewed here. |
| `08:9684` | `FC AE` | `08` | `08:AEFC` | `08:9631` | State $50. Bank-$08 target only. Behavior unreviewed here. |
| `08:9686` | `AC B0` | `08` | `08:B0AC` | `08:9631` | State $52. Bank-$08 target only. Behavior unreviewed here. |
| `08:9688` | `04 9D` | `08` | `08:9D04` | `08:9631` | State $54. Air dash in the X2 release review. |
| `08:968A` | `D2 9D` | `08` | `08:9DD2` | `08:9631` | State $56. Air-dash recovery in the X2 release review. |
| `08:968C` | `21 9E` | `08` | `08:9E21` | `08:9631` | State $58. Bank-$08 target only. Behavior unreviewed here. |
| `08:968E` | `9D A8` | `08` | `08:A89D` | `08:9631` | State $5A. Bank-$08 target only. Behavior unreviewed here. |
| `08:9690` | `7E AC` | `08` | `08:AC7E` | `08:9631` | State $5C. Bank-$08 target only. Behavior unreviewed here. |
| `08:9692` | `FD AC` | `08` | `08:ACFD` | `08:9631` | State $5E. Bank-$08 target only. Behavior unreviewed here. |
| `08:9694` | `5F AD` | `08` | `08:AD5F` | `08:9631` | State $60. Bank-$08 target only. Behavior unreviewed here. |
| `08:9696` | `EB AB` | `08` | `08:ABEB` | `08:9631` | State $62. Bank-$08 target only. Behavior unreviewed here. |
| `08:9698` | `B1 AA` | `08` | `08:AAB1` | `08:9631` | State $64. Bank-$08 target only. Behavior unreviewed here. |
| `08:969F` | `A3 96` | `08` | `08:96A3` | `08:969C` | Neutral substate $00 initializes and falls through to the update. |
| `08:96A1` | `D1 96` | `08` | `08:96D1` | `08:969C` | Neutral substate $02 skips the entry initialization. |
| `08:974F` | `53 97` | `08` | `08:9753` | `08:974C` | Walk startup substate $00 initializes and falls through to the update. |
| `08:9751` | `66 97` | `08` | `08:9766` | `08:974C` | Walk startup substate $02 skips the entry initialization. |
| `08:97B6` | `BA 97` | `08` | `08:97BA` | `08:97B3` | Sustained walk substate $00 initializes and falls through to the update. |
| `08:97B8` | `CC 97` | `08` | `08:97CC` | `08:97B3` | Sustained walk substate $02 skips the entry initialization. |
| `08:C611` | `E3 D9 00` | encoded | `00:D9E3` | `08:C610` | Signed horizontal velocity integrator, called through the common movement wrapper. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8036

Establish the expected data bank during initialization.

```asm
; Source    M   X   Instruction       Interpretation
00:8036  16  16   SEP #$30          ; Force byte accumulator and index registers before the byte push.
00:8038   8   8   LDA #$06          ; Load the data bank number used for the speed tables.
00:803A   8   8   PHA
00:803B   8   8   PLB               ; PLB selects $06. The later indirect code tables instead use the program bank.
```

### 00:CE9F

Conditional player call in the update loop.

```asm
; Source    M   X   Instruction       Interpretation
00:CE9F   8   8   LDX $1F24         ; Test the byte at $1F24 after the preceding update helpers.
00:CEA2   8   8   BNE $00:CEA8      ; Skip the long player call when the byte is nonzero.
00:CEA4   8   8   JSL $089428       ; Enter the player code in bank $08.
```

### 08:9428

Select the player direct page and merge prior contact information.

```asm
; Source    M   X   Instruction       Interpretation
08:9428   8   8   PHP               ; Save caller status and direct page.
08:9429   8   8   PHD
08:942A   8   8   SEP #$30          ; Establish M=8 and X=8 before reading byte offsets.
08:942C   8   8   PEA $09D8         ; Push the literal player base for PLD.
08:942F   8   8   PLD               ; Set D=$09D8. Offset +$02 now addresses $09DA.
08:9430   8   8   JSL $08D71C       ; Obtain the directional surface index used at update entry.
08:9434   8   8   STA $65           ; Retain that index in +$65.
08:9436   8   8   LDA $2B           ; Start with the first contact byte.
08:9438   8   8   ORA $2C           ; Merge the second contact byte.
08:943A   8   8   STA $5E           ; Freeze the combined tests for the state handlers.
```

### 08:946B

Resume after 16-bit input merging and dispatch by player phase.

```asm
; Source    M   X   Instruction       Interpretation
08:946B  16   8   SEP #$20          ; Restore byte A. X remained a byte during the input merge.
08:946D   8   8   JSR $BECC         ; Run the pre-dispatch helpers before sampling +$01.
08:9470   8   8   JSR $C43E
08:9473   8   8   JSR $C452
08:9476   8   8   JSR $C475
08:9479   8   8   LDX $01           ; Read the outer byte offset without doubling.
08:947B   8   8   JSR ($94C6,X)     ; Call a bank-$08 word selected from $94C6. Offset $02 reaches $95CB.
```

### 08:94B9

Commit facing after the phase handler and restore the caller.

```asm
; Source    M   X   Instruction       Interpretation
08:94B9   8   8   LDA $11
08:94BB   8   8   AND #$0F          ; Keep the low nibble.
08:94BD   8   8   ORA $A2           ; Incorporate +$A2 before the requested direction.
08:94BF   8   8   ORA $69           ; Include +$69, which receives $00 for Left or $40 for Right.
08:94C1   8   8   STA $11           ; Commit the combined flags.
08:94C3   8   8   PLD               ; Restore the caller direct page.
08:94C4   8   8   PLP               ; Restore the saved register widths.
```

### 08:94C5

Return to the outer caller.

```asm
; Source    M   X   Instruction       Interpretation
08:94C5   8   8   RTL               ; RTL has no width-dependent operands. Status has been restored.
```

### 08:94E4

Initialization chooses the active phase.

```asm
; Source    M   X   Instruction       Interpretation
08:94E4   8   8   LDA #$02          ; Offset two selects the second outer word.
08:94E6   8   8   STA $01           ; Install that offset in +$01.
```

### 08:95F9

Process a pending transition before selecting the current state.

```asm
; Source    M   X   Instruction       Interpretation
08:95F9   8   8   LDA $56           ; Read the wall buffer.
08:95FB   8   8   BEQ $08:95FF      ; A zero buffer remains zero.
08:95FD   8   8   DEC $56           ; Decrement the active buffer before command handling.
08:95FF   8   8   JSR $C52E
08:9602   8   8   JSR $BBD1
08:9605   8   8   JSR $C520
08:9608   8   8   JSR $BAE7         ; Run the double-tap parser before state selection.
08:960B   8   8   JSR $BB8D
08:960E   8   8   JSR $BFAD
08:9611   8   8   LDA $A3           ; The sign bit requests a state change.
08:9613   8   8   BPL $08:962F      ; With no request, dispatch the existing state directly.
08:9615   8   8   JSR $B99E         ; Test whether this transition is currently allowed.
08:9618   8   8   BEQ $08:962F      ; A zero result leaves the request unconsumed.
08:961A   8   8   LDA $A3
08:961C   8   8   AND #$7F          ; Strip the request bit. The remainder is an offset, already in bytes.
08:961E   8   8   JSR $C664         ; Set the state and clear its substate.
08:9621   8   8   LDA $A5
08:9623   8   8   BPL $08:962D      ; If bit 7 is clear, retain substate zero.
08:9625   8   8   LDA #$80
08:9627   8   8   TRB $A5           ; Consume bit 7 of +$A5.
08:9629   8   8   LDA $A6           ; Read the explicit substate override.
08:962B   8   8   STA $03           ; Replace the substate after the common reset.
08:962D   8   8   STZ $A3           ; Clear the consumed request.
08:962F   8   8   LDX $02           ; Load +$02 as a byte offset. There is no range check or scaling here.
08:9631   8   8   JMP ($9634,X)     ; Tail-dispatch via $08:9634. The next code starts at $969A after 51 words.
```

### 08:969A

Dispatch the neutral ground substate.

```asm
; Source    M   X   Instruction       Interpretation
08:969A   8   8   LDX $03           ; Read +$03 as a byte offset.
08:969C   8   8   JMP ($969F,X)     ; Offsets $00 and $02 select initialization and the common update.
```

### 08:96A3

Initialize neutral control and immediately test ground support.

```asm
; Source    M   X   Instruction       Interpretation
08:96A3   8   8   LDA #$02
08:96A5   8   8   STA $03           ; Next dispatch will enter the common update at $96D1.
08:96A7   8   8   LDA #$01
08:96A9   8   8   TRB $7E           ; Clear bit 0 of +$7E.
08:96AB   8   8   LDA #$10
08:96AD   8   8   TRB $A5           ; Clear bit 4 of +$A5.
08:96AF   8   8   REP #$20          ; Widen A while keeping the index byte-sized.
08:96B1  16   8   LDA #$A153
08:96B4  16   8   STA $20           ; Set the word later indexed by the movement probes.
08:96B6  16   8   LDA #$9609
08:96B9  16   8   STA $31           ; Install the second word at +$31.
08:96BB  16   8   JSR $BE74         ; Here the speed initializer enters with M=16 and X=8. TAX uses only the low product byte.
08:96BE  16   8   SEP #$20          ; Ensure byte A after the initializer.
08:96C0   8   8   JSR $C669         ; Reset +$5C to $0178.
08:96C3   8   8   JSR $B97C         ; Prepare the additional neutral state data.
08:96C6   8   8   LDA #$00
08:96C8   8   8   CLC
08:96C9   8   8   ADC $6F
08:96CB   8   8   CLC
08:96CC   8   8   ADC $73
08:96CE   8   8   JSR $C65A         ; Select animation using +$6F and +$73, then fall into the update.
08:96D1   8   8   LDA $5E
08:96D3   8   8   BIT #$04          ; Test support bit 2 in the combined contacts.
08:96D5   8   8   BNE $08:96DA      ; A supported player proceeds to firing and jump checks.
08:96D7   8   8   JMP $BA25         ; Missing support immediately selects the fall path.
```

### 08:96DA

Evaluate neutral action and fresh jump before directional startup.

```asm
; Source    M   X   Instruction       Interpretation
08:96DA   8   8   LDA $59
08:96DC   8   8   BNE $08:96E4      ; Nonzero +$59 enters the animation request directly.
08:96DE   8   8   LDA $3B
08:96E0   8   8   BIT #$40
08:96E2   8   8   BEQ $08:96EC      ; Skip that request without a fresh Shot bit.
08:96E4   8   8   LDA #$00
08:96E6   8   8   CLC
08:96E7   8   8   ADC $73
08:96E9   8   8   JSR $B79A         ; Process the animation request with +$73 as its offset.
08:96EC   8   8   LDA $3B
08:96EE   8   8   BIT #$80          ; Test fresh Jump.
08:96F0   8   8   BEQ $08:96FB      ; With no jump edge continue to directional input.
08:96F2   8   8   JSL $08D5B5       ; Call the clearance check.
08:96F6   8   8   BCS $08:96FB      ; Carry set rejects the jump and continues to walking checks.
08:96F8   8   8   JMP $B9C8         ; Transfer to jump admission before handling a direction.
```

### 08:96FB

Choose startup or an immediate return to sustained walking.

```asm
; Source    M   X   Instruction       Interpretation
08:96FB   8   8   LDA $4F
08:96FD   8   8   BEQ $08:9701      ; Leave zero unchanged.
08:96FF   8   8   DEC $4F           ; Decrement the remaining resume window before the directional test.
08:9701   8   8   JSR $B96A         ; Resolve the held direction and return Z for no direction.
08:9704   8   8   BEQ $08:971A      ; No direction leaves this route for the vertical input checks.
08:9706   8   8   JSL $08D60C       ; Perform the side probe before changing state.
08:970A   8   8   BCS $08:971A      ; Carry set prevents walk admission.
08:970C   8   8   LDA #$02
08:970E   8   8   JSR $C664         ; Install state $02 and reset +$03, with no movement call here.
08:9711   8   8   LDA $4F           ; Test the remaining window after the decrement.
08:9713   8   8   BEQ $08:971A      ; Zero keeps the chosen startup state.
08:9715   8   8   LDA #$04          ; A surviving window replaces startup with state $04.
08:9717   8   8   JMP $C664         ; Tail-call the setter without entering the sustained handler yet.
```

### 08:971A

Check Down after neutral direction processing.

```asm
; Source    M   X   Instruction       Interpretation
08:971A   8   8   LDA $37
08:971C   8   8   BIT #$04          ; Test held Down.
08:971E   8   8   BEQ $08:9730      ; Continue to the Up route if clear.
08:9720   8   8   STZ $29           ; Set the horizontal probe offset to zero.
08:9722   8   8   LDA #$18
08:9724   8   8   STA $2A           ; Use vertical offset $18.
08:9726   8   8   JSR $C327         ; Query the probe.
08:9729   8   8   CMP #$13
08:972B   8   8   BNE $08:9730      ; Only result $13 takes the following transfer.
08:972D   8   8   JMP $BAD2         ; Exit via the Down-specific route.
```

### 08:9730

Check Up before the neutral animation tail.

```asm
; Source    M   X   Instruction       Interpretation
08:9730   8   8   LDA $37
08:9732   8   8   BIT #$08          ; Test held Up.
08:9734   8   8   BEQ $08:9742      ; With no Up bit, finish the ordinary update.
08:9736   8   8   JSR $C418         ; Check Up admission.
08:9739   8   8   BNE $08:9742      ; A nonzero return rejects it.
08:973B   8   8   LDA #$2A
08:973D   8   8   STA $4E           ; Set the local timer to $2A.
08:973F   8   8   JMP $BAC0         ; Exit via the Up-specific route.
```

### 08:9742

Finish ordinary neutral control, including a newly admitted walk.

```asm
; Source    M   X   Instruction       Interpretation
08:9742   8   8   LDA #$49          ; Start from animation selector $49.
08:9744   8   8   CLC
08:9745   8   8   ADC $73           ; Include the current variant.
08:9747   8   8   JMP $B957         ; Finish through the animation timer. No velocity integration occurs on this route.
```

### 08:974A

Dispatch walk startup by substate.

```asm
; Source    M   X   Instruction       Interpretation
08:974A   8   8   LDX $03           ; Load the byte offset.
08:974C   8   8   JMP ($974F,X)     ; Offsets zero and two select $9753 and $9766.
```

### 08:9753

Load startup speed and timer, then process the first update immediately.

```asm
; Source    M   X   Instruction       Interpretation
08:9753   8   8   LDA #$02
08:9755   8   8   STA $03           ; Set substate $02.
08:9757   8   8   JSR $BE74         ; Initialize velocity from the state record, signed by the requested facing.
08:975A   8   8   LDA #$05          ; Start at five before this update's decrement.
08:975C   8   8   STA $4E           ; Save the startup counter.
08:975E   8   8   LDA #$1D
08:9760   8   8   CLC
08:9761   8   8   ADC $6F
08:9763   8   8   JSR $C65A         ; Select animation base $1D plus +$6F.
08:9766   8   8   LDA $59           ; Repeated updates enter here, skipping the speed and timer loads.
08:9768   8   8   BNE $08:9770      ; A nonzero action byte takes the animation request.
08:976A   8   8   LDA $3B
08:976C   8   8   BIT #$40
08:976E   8   8   BEQ $08:9775      ; Skip it if fresh Shot is clear.
08:9770   8   8   LDA #$1D
08:9772   8   8   JSR $B79A         ; Process the startup animation request.
08:9775   8   8   LDA $3B
08:9777   8   8   BIT #$80          ; Test fresh Jump before checking the wall and support.
08:9779   8   8   BEQ $08:9784      ; A clear bit continues startup checks.
08:977B   8   8   JSL $08D5B5       ; Test clearance.
08:977F   8   8   BCS $08:9784      ; Carry set continues to the blocked-direction check.
08:9781   8   8   JMP $B9C8         ; Jump admission exits the current handler.
```

### 08:9784

Stop startup if a requested horizontal direction is blocked.

```asm
; Source    M   X   Instruction       Interpretation
08:9784   8   8   LDA $37
08:9786   8   8   AND #$03          ; Keep only Right and Left.
08:9788   8   8   BIT $5E           ; Test those bits against the merged contact byte.
08:978A   8   8   BEQ $08:978F      ; With no overlap, test support.
08:978C   8   8   JMP $B9B4         ; Overlap returns to neutral without decrementing the timer.
```

### 08:978F

Reject unsupported startup.

```asm
; Source    M   X   Instruction       Interpretation
08:978F   8   8   LDA $5E
08:9791   8   8   BIT #$04          ; Test support bit 2.
08:9793   8   8   BNE $08:9798      ; Supported movement continues to the facing check.
08:9795   8   8   JMP $BA25         ; Transfer to state $08 via the fall helper.
```

### 08:9798

Stop startup on directional release.

```asm
; Source    M   X   Instruction       Interpretation
08:9798   8   8   JSR $B96A         ; Resolve held direction before using the timer.
08:979B   8   8   BNE $08:97A0      ; A nonzero direction reaches the decrement.
08:979D   8   8   JMP $B9B4         ; No direction resets to neutral without applying the stored velocity.
```

### 08:97A0

Expiry changes state without applying the startup speed.

```asm
; Source    M   X   Instruction       Interpretation
08:97A0   8   8   DEC $4E           ; The initialization update also performs this decrement.
08:97A2   8   8   BNE $08:97A9      ; Only results 4, 3, 2 and 1 reach horizontal integration on the ordinary path.
08:97A4   8   8   LDA #$04          ; Zero selects sustained walking.
08:97A6   8   8   JMP $C664         ; Reset the substate and return. Stored vx remains unchanged on this transition.
```

### 08:97A9

Apply the startup displacement when the counter survives.

```asm
; Source    M   X   Instruction       Interpretation
08:97A9   8   8   JSR $C610         ; Add the stored signed speed to X without reselection here.
08:97AC   8   8   LDA #$66          ; Load the animation timer selector.
08:97AE   8   8   JMP $B957         ; Finish via the animation timer.
```

### 08:97B1

Dispatch sustained walking.

```asm
; Source    M   X   Instruction       Interpretation
08:97B1   8   8   LDX $03           ; Index with the current substate.
08:97B3   8   8   JMP ($97B6,X)     ; Initialize at offset zero or resume at offset two.
```

### 08:97BA

Initialize sustained movement and give eligible jumps an immediate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
08:97BA   8   8   LDA #$02
08:97BC   8   8   STA $03           ; Install repeat substate $02.
08:97BE   8   8   JSR $C669         ; Load $0178 into +$5C.
08:97C1   8   8   JSR $BE74         ; Initialize the state record, including the horizontal speed.
08:97C4   8   8   LDA #$09
08:97C6   8   8   CLC
08:97C7   8   8   ADC $6F
08:97C9   8   8   JSR $C65A         ; Select animation base $09 plus +$6F.
08:97CC   8   8   LDA $59           ; Offset two resumes here.
08:97CE   8   8   BNE $08:97D6      ; A nonzero action byte reaches the animation request.
08:97D0   8   8   LDA $3B
08:97D2   8   8   BIT #$40
08:97D4   8   8   BEQ $08:97DB      ; With no fresh Shot, skip that request.
08:97D6   8   8   LDA #$09
08:97D8   8   8   JSR $B6E7         ; Call the sustained animation helper.
08:97DB   8   8   LDA $3B
08:97DD   8   8   BIT #$80          ; Test fresh Jump.
08:97DF   8   8   BEQ $08:97ED      ; Without an edge, test contacts.
08:97E1   8   8   JSL $08D5B5       ; Check clearance before leaving the ground.
08:97E5   8   8   BCS $08:97ED      ; Carry set leaves the player on the contact path.
08:97E7   8   8   JSR $B9C8         ; Call jump admission and return here.
08:97EA   8   8   JMP $9827         ; Immediately execute the state-$06 dispatcher. The neutral and startup handlers instead end at jump admission.
```

### 08:97ED

A blocked direction cancels the resume window.

```asm
; Source    M   X   Instruction       Interpretation
08:97ED   8   8   LDA $37
08:97EF   8   8   AND #$03          ; Isolate held horizontal input.
08:97F1   8   8   BIT $5E           ; Compare against both horizontal contact bits.
08:97F3   8   8   BEQ $08:97FA      ; No matching contact continues to support.
08:97F5   8   8   STZ $4F           ; Clear the resume counter for this blocked stop.
08:97F7   8   8   JMP $B9B4         ; Reset the state and substate to neutral.
```

### 08:97FA

Loss of support takes the fall route.

```asm
; Source    M   X   Instruction       Interpretation
08:97FA   8   8   LDA $5E
08:97FC   8   8   BIT #$04          ; Test ground contact.
08:97FE   8   8   BNE $08:9803      ; If present, check the held direction.
08:9800   8   8   JMP $BA25         ; Transfer to the common fall setter.
```

### 08:9803

Releasing direction on supported ground opens the resume window.

```asm
; Source    M   X   Instruction       Interpretation
08:9803   8   8   JSR $B96A         ; Resolve horizontal direction.
08:9806   8   8   BNE $08:980F      ; A held direction takes the movement route.
08:9808   8   8   LDA #$0A          ; Load ten for a voluntary stop.
08:980A   8   8   STA $4F           ; Preserve the counter through the neutral reset. Neutral decrements it before testing for a restart.
08:980C   8   8   JMP $B9B4         ; Reset to neutral without changing the counter.
```

### 08:980F

Select and apply a signed surface speed before the animation tail.

```asm
; Source    M   X   Instruction       Interpretation
08:980F   8   8   JSR $BE9B         ; Recalculate vx for the surface class and requested facing.
08:9812   8   8   JSR $C610         ; Add that speed to the three-byte X coordinate.
08:9815   8   8   LDA $7E
08:9817   8   8   BIT #$08          ; Test bit 3 of +$7E after displacement.
08:9819   8   8   BEQ $08:9821      ; A clear bit goes directly to the animation helper.
08:981B   8   8   LDA $09CC         ; Read the update counter.
08:981E   8   8   LSR A
08:981F   8   8   BCC $08:9826      ; When bit 3 was set, an even counter bypasses the animation call only.
08:9821   8   8   LDA #$52          ; Use animation selector $52.
08:9823   8   8   JMP $B930         ; Exit through the sustained animation helper.
```

### 08:9826

Early return after displacement.

```asm
; Source    M   X   Instruction       Interpretation
08:9826   8   8   RTS               ; X has already been updated at $9812.
```

### 08:9827

The sustained-walk jump tail enters this dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
08:9827   8   8   LDX $03           ; Read the jump substate.
08:9829   8   8   JMP ($982C,X)     ; Use the jump subtable at $982C. Jump motion itself is outside this review.
```

### 08:B96A

Resolve Left first.

```asm
; Source    M   X   Instruction       Interpretation
08:B96A   8   8   LDA $37           ; Inspect the held high input byte.
08:B96C   8   8   BIT #$02          ; Test Left before Right.
08:B96E   8   8   BEQ $08:B973      ; If clear, test Right instead.
08:B970   8   8   STZ $69           ; STZ clears requested facing and preserves Z=0 from the successful bit test.
08:B972   8   8   RTS               ; A Left request therefore returns nonzero status even though +$69 is zero.
```

### 08:B973

Resolve Right or report no direction.

```asm
; Source    M   X   Instruction       Interpretation
08:B973   8   8   BIT #$01          ; Test held Right.
08:B975   8   8   BEQ $08:B97B      ; With neither bit set return Z=1 and preserve the previous facing.
08:B977   8   8   LDA #$40          ; A rightward request produces Z=0.
08:B979   8   8   STA $69           ; Write bit 6 into the requested facing byte.
08:B97B   8   8   RTS
```

### 08:B99E

Filter a pending state request using the returned zero flag.

```asm
; Source    M   X   Instruction       Interpretation
08:B99E   8   8   LDA $02
08:B9A0   8   8   CMP #$0C
08:B9A2   8   8   BEQ $08:B9B0      ; State $0C reaches RTS with Z=1 and defers consumption.
08:B9A4   8   8   CMP #$58
08:B9A6   8   8   BNE $08:B9B0      ; Other states except $58 return Z=0 from CMP.
08:B9A8   8   8   LDA $A3
08:B9AA   8   8   CMP #$8C          ; In state $58 only request $8C can pass.
08:B9AC   8   8   BEQ $08:B9B1      ; The matching request takes the nonzero return.
08:B9AE   8   8   LDA #$00          ; Otherwise produce Z=1.
08:B9B0   8   8   RTS
```

### 08:B9B1

Admit the exceptional state request.

```asm
; Source    M   X   Instruction       Interpretation
08:B9B1   8   8   LDA #$01          ; Return Z=0 for $58 with pending byte $8C.
08:B9B3   8   8   RTS
```

### 08:B9B4

Reset to neutral while retaining the resume counter and stored velocity.

```asm
; Source    M   X   Instruction       Interpretation
08:B9B4   8   8   SEP #$30          ; Restore byte registers.
08:B9B6   8   8   STZ $55           ; Clear +$55.
08:B9B8   8   8   STZ $2F           ; Clear +$2F.
08:B9BA   8   8   STZ $02           ; Select state zero.
08:B9BC   8   8   STZ $03           ; Select initialization substate zero.
08:B9BE   8   8   RTS
```

### 08:BA25

Common loss-of-support transition.

```asm
; Source    M   X   Instruction       Interpretation
08:BA25   8   8   SEP #$30          ; Force byte A and indexes.
08:BA27   8   8   LDA #$08          ; Select the falling state.
08:BA29   8   8   JSR $C664         ; Clear the substate through the common setter.
08:BA2C   8   8   LDA #$08
08:BA2E   8   8   STA $2F           ; Store $08 in +$2F.
08:BA30   8   8   RTS
```

### 08:BE74

Load state movement data on the walk paths with byte A and X.

```asm
; Source    M   X   Instruction       Interpretation
08:BE74   8   8   LDA $02           ; On entry from $9757 or $97C1, read the byte offset, not the state ordinal.
08:BE76   8   8   STA $0000         ; Preserve that offset in absolute scratch.
08:BE79   8   8   ASL A             ; Double the offset.
08:BE7A   8   8   CLC
08:BE7B   8   8   ADC $0000         ; Add the original offset. Even states therefore use a six-byte stride.
08:BE7E   8   8   TAX               ; Take the low product byte as the index.
08:BE7F   8   8   REP #$20          ; Widen A only.
08:BE81  16   8   LDA $AE5D,X       ; Load the unsigned horizontal magnitude at DBR:$AE5D+X.
08:BE84  16   8   BIT $68           ; For a word BIT, V comes from bit 6 of +$69.
08:BE86  16   8   BVS $08:BE8C      ; Preserve a positive magnitude when facing right.
08:BE88  16   8   EOR #$FFFF        ; Otherwise form the two's complement with EOR and INC.
08:BE8B  16   8   INC A
08:BE8C  16   8   STA $1A           ; Store signed horizontal velocity.
08:BE8E  16   8   LDA $AE5F,X       ; Read the vertical velocity from the same record.
08:BE91  16   8   STA $1C           ; Store the word without horizontal sign conversion.
08:BE93  16   8   SEP #$20          ; Return to byte A.
08:BE95   8   8   LDA $AE61,X       ; Fetch the fifth record byte. The sixth is not read here.
08:BE98   8   8   STA $1E           ; Set +$1E.
08:BE9A   8   8   RTS
```

### 08:BE9B

Recalculate sustained horizontal velocity from the surface class.

```asm
; Source    M   X   Instruction       Interpretation
08:BE9B   8   8   JSL $08D71C       ; Resolve the directional class before overwriting vx.
08:BE9F   8   8   ASL A             ; Multiply the index by two for a word table.
08:BEA0   8   8   TAX
08:BEA1   8   8   REP #$20          ; Widen A only.
08:BEA3  16   8   LDA $AF11,X       ; Fetch the magnitude from DBR:$AF11+X.
08:BEA6  16   8   BIT $68           ; Read the sign selector from +$69 bit 6 through V.
08:BEA8  16   8   BVS $08:BEAE      ; Skip negation for Right.
08:BEAA  16   8   EOR #$FFFF        ; For Left, complement the magnitude and add one.
08:BEAD  16   8   INC A
08:BEAE  16   8   STA $1A           ; Replace vx before the integration call at $9812.
08:BEB0  16   8   SEP #$20          ; Return with M=8.
08:BEB2   8   8   RTS
```

### 08:C610

Forward the X movement call to bank zero.

```asm
; Source    M   X   Instruction       Interpretation
08:C610   8   8   JSL $00D9E3       ; Use the signed three-byte addition routine.
08:C614   8   8   RTS               ; Return to the ground handler.
```

### 08:C664

Change the state without running its entry code.

```asm
; Source    M   X   Instruction       Interpretation
08:C664   8   8   STA $02           ; Save A as the byte offset for the main table.
08:C666   8   8   STZ $03           ; Select the new handler's initialization substate.
08:C668   8   8   RTS
```

### 08:C669

Initialize the separate speed word.

```asm
; Source    M   X   Instruction       Interpretation
08:C669   8   8   REP #$20          ; Widen A.
08:C66B  16   8   LDA #$0178        ; Load 376 subpixels.
08:C66E  16   8   STA $5C           ; Write +$5C, distinct from the live vx at +$1A.
08:C670  16   8   SEP #$20          ; Restore byte A.
08:C672   8   8   RTS
```

### 08:D6FA

Classify the surface byte, including the zero case.

```asm
; Source    M   X   Instruction       Interpretation
08:D6FA   8   8   LDA #$00          ; Start with class zero.
08:D6FC   8   8   LDX $2E           ; Read the surface byte.
08:D6FE   8   8   BNE $08:D703      ; A nonzero input proceeds to the comparison cascade.
08:D700   8   8   LDA #$04          ; Zero returns class four before directional remapping.
08:D702   8   8   RTL
```

### 08:D703

First surface threshold.

```asm
; Source    M   X   Instruction       Interpretation
08:D703   8   8   CPX #$03          ; Compare the input with three.
08:D705   8   8   BPL $08:D708      ; BPL tests N after CPX. For small nonnegative codes this advances on 3 or greater.
08:D707   8   8   RTL               ; Return class zero for ordinary codes 1 and 2.
```

### 08:D708

Second surface threshold.

```asm
; Source    M   X   Instruction       Interpretation
08:D708   8   8   INC A             ; Advance to class one.
08:D709   8   8   CPX #$05
08:D70B   8   8   BPL $08:D70E      ; Small codes of 5 or more continue.
08:D70D   8   8   RTL               ; Return class one for codes 3 and 4.
```

### 08:D70E

Third surface threshold.

```asm
; Source    M   X   Instruction       Interpretation
08:D70E   8   8   INC A             ; Advance to class two.
08:D70F   8   8   CPX #$09
08:D711   8   8   BPL $08:D714      ; Small codes of 9 or more continue.
08:D713   8   8   RTL               ; Return class two for codes 5 through 8.
```

### 08:D714

Fourth surface threshold.

```asm
; Source    M   X   Instruction       Interpretation
08:D714   8   8   INC A             ; Advance to class three.
08:D715   8   8   CPX #$0D
08:D717   8   8   BPL $08:D71A      ; Small codes of 13 or more continue.
08:D719   8   8   RTL               ; Return class three for codes 9 through 12.
```

### 08:D71A

Final class.

```asm
; Source    M   X   Instruction       Interpretation
08:D71A   8   8   INC A             ; Return class four for codes that passed all four sign tests.
08:D71B   8   8   RTL
```

### 08:D71C

Use the previous signed speed to resolve the directional surface index.

```asm
; Source    M   X   Instruction       Interpretation
08:D71C   8   8   LDA $1B           ; Combine both bytes to test vx for zero.
08:D71E   8   8   ORA $1A
08:D720   8   8   BEQ $08:D73A      ; A stationary player uses the flag-based route.
08:D722   8   8   JSL $08D6FA       ; Resolve the raw class.
08:D726   8   8   CMP #$04
08:D728   8   8   BNE $08:D731      ; Classes zero through three use the remapping branch.
08:D72A   8   8   BIT $1B           ; Test the previous sign byte directly.
08:D72C   8   8   BPL $08:D730      ; Nonnegative travel retains class four.
08:D72E   8   8   LDA #$05          ; Negative travel converts class four to five.
08:D730   8   8   RTL
```

### 08:D731

Directional remapping of classes zero through three.

```asm
; Source    M   X   Instruction       Interpretation
08:D731   8   8   BIT $1B           ; Read the previous speed sign before the new speed is written.
08:D733   8   8   BMI $08:D739      ; Negative travel keeps the raw class.
08:D735   8   8   TAX
08:D736   8   8   LDA $B08F,X       ; Otherwise index the four-byte permutation at DBR:$B08F.
08:D739   8   8   RTL
```

### 08:D73A

Stationary directional classification for class four.

```asm
; Source    M   X   Instruction       Interpretation
08:D73A   8   8   JSL $08D6FA       ; Resolve the same raw class without a velocity sign.
08:D73E   8   8   CMP #$04
08:D740   8   8   BNE $08:D749      ; Other classes go to the separate flag-based permutation.
08:D742   8   8   BIT $11           ; Use bit 6 of +$11 in place of the previous velocity.
08:D744   8   8   BVS $08:D748      ; A set bit keeps four.
08:D746   8   8   LDA #$05          ; A clear bit selects five.
08:D748   8   8   RTL
```

### 08:D749

Stationary remapping for the first four classes.

```asm
; Source    M   X   Instruction       Interpretation
08:D749   8   8   BIT $11           ; Test the current flags.
08:D74B   8   8   BVC $08:D751      ; A clear bit retains the raw class.
08:D74D   8   8   TAX
08:D74E   8   8   LDA $B08F,X       ; A set bit applies the permutation at DBR:$B08F.
08:D751   8   8   RTL
```

### 00:D9E3

Integrate signed vx across all three X bytes, including nonnegative carry.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E3   8   8   PHP               ; Save the incoming widths.
00:D9E4   8   8   REP #$21          ; Clear carry and widen A together.
00:D9E6  16   8   LDA $04           ; Read the low word of the packed horizontal coordinate.
00:D9E8  16   8   ADC $1A           ; Add the signed velocity as a word.
00:D9EA  16   8   STA $04           ; Commit the low result.
00:D9EC  16   8   SEP #$20          ; Narrow A without changing carry.
00:D9EE   8   8   BIT $1B           ; BIT reads N from the high byte of vx and preserves the addition carry.
00:D9F0   8   8   BMI $00:D9FA      ; Negative velocity uses the sign-extension path.
00:D9F2   8   8   LDA $06
00:D9F4   8   8   ADC #$00          ; Add only carry for a nonnegative velocity.
00:D9F6   8   8   STA $06           ; Commit the top coordinate byte.
00:D9F8   8   8   PLP               ; Restore the caller status.
```

### 00:D9F9

Return from nonnegative integration.

```asm
; Source    M   X   Instruction       Interpretation
00:D9F9   8   8   RTL               ; RTL returns to $08:C614 for this caller.
```

### 00:D9FA

Finish a negative displacement using sign extension.

```asm
; Source    M   X   Instruction       Interpretation
00:D9FA   8   8   LDA $06           ; Load the top X byte with carry still live.
00:D9FC   8   8   ADC #$FF          ; Add $FF and the low-word carry to propagate a borrow if necessary.
00:D9FE   8   8   STA $06           ; Store the top byte.
00:DA00   8   8   PLP               ; Restore the caller status.
```

### 00:DA01

Return from negative integration.

```asm
; Source    M   X   Instruction       Interpretation
00:DA01   8   8   RTL               ; RTL returns to the same movement wrapper.
```

## Sources

- `docs/parity/command-dash/README.md`
- `docs/parity/command-dash/manifest.json`
- `docs/parity/command-dash/x2-command-dash.csv`
- `docs/parity/x2-wall-kick-input-source.json`
- `docs/parity/x2-neon-dash-release.md`
- `XSharp.Tests/CommandDashTests.cs`

## Open questions

- Absolute indexed speed loads assume DBR=$06, consistent with the reset bank selection and trace values. This review did not trace every bank save and restore from reset to player entry.
- The table extent follows the start of the first handler and the contiguous words. Dispatch performs no local bounds check. The remaining state handlers and the reachability of individual offsets need separate review.
- The walk timings concern uninterrupted held Right with ordinary support. Reversal, the +$4F shortcut, variant terrain speeds, contact probes, animation timing and external offsets were not independently exercised here. The cited CSV does not establish whole-scene parity.

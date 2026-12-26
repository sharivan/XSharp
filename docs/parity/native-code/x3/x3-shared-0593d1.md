# X3 — Cap Sigma entrance, window admission, HP count and first jump

$05:93D1 (headerless file offset $0293D1). Stage 13 record 30 places type three $5E. Phase zero at $05:939E selects this entry through the word at $05:93A3. D addresses one $40-byte body, DBR=$06, M=X=8 on entry and return. The actor changes from class defaults to a zero-HP entrance. Floor contact and a signed difference test on player X gate a single projectile request. A decaying vertical oscillation leads to a window and then 32 HP increments. The next eligible visit enables combat. The separate action-$04 dispatcher at $05:9619 (file $029619) shares its movement and landing gates with the defeat path. This review preserves the actual window and worker delays under one fixed grant policy.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Body | +$01 | 3 | Phase, opening action and step. All three are byte selectors. | `05:93D1`, `05:93EF`, `05:944C`, `05:9503` |
| Body | +$05 | 2 | Camera left plus 208. | `05:941C`, `05:941F` |
| Body | +$08 | 2 | World Y starts at zero and settles at the center. | `05:942A`, `05:94AE` |
| Body | +$1A | 6 | Amplitude, delta, center, each a word. The shared routine halves the low delta byte every eighth visit. | `05:9428`, `05:9434`, `05:9439`, `05:94AE` |
| Body | +$20 | 2 | Box pointer in bank $06. | `05:942F` |
| Body | +$27 | 2 | HP with dirty bit, followed by damage row $1F. | `05:93E8`, `05:940B`, `05:94ED`, `05:94F8` |
| Body | +$39 | 1 | Initial 30, oscillator count then HP divider. | `05:9443`, `05:949E`, `05:94D0`, `05:94E5` |
| Absolute | $0040 | 1 | Resource slot activity. Only checked before positioning. | `05:9403` |
| Player | $09DD | 2 | Threshold $0742 after the request for $0740. | `05:947E`, `05:9481` |
| Absolute | $1F1F | 2 | Current body owner. | `05:9487` |
| Absolute | $1F3F | 1 | Negative while a window is pending. | `05:94C5`, `05:94C8` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `05:93D6` | `DC 93` | `05` | `05:93DC` | `05:93D3` | Load class defaults. |
| `05:93D8` | `03 94` | `05` | `05:9403` | `05:93D3` | Wait for slot $10. |
| `05:93DA` | `4C 94` | `05` | `05:944C` | `05:93D3` | Run the entrance action. |
| `05:9459` | `65 94` | `05` | `05:9465` | `05:944E` | Wait for the floor. |
| `05:945B` | `7C 94` | `05` | `05:947C` | `05:944E` | Wait for horizontal approach. |
| `05:945D` | `98 94` | `05` | `05:9498` | `05:944E` | Request the linked projectile once. |
| `05:945F` | `AE 94` | `05` | `05:94AE` | `05:944E` | Damp the entrance. |
| `05:9461` | `C5 94` | `05` | `05:94C5` | `05:944E` | Wait for the window. |
| `05:9463` | `E5 94` | `05` | `05:94E5` | `05:944E` | Count HP. |
| `05:961E` | `2A 96` | `05` | `05:962A` | `05:961B` | Set initial velocities. |
| `05:9620` | `53 96` | `05` | `05:9653` | `05:961B` | Wait for the marker, then integrate. |
| `05:9622` | `83 96` | `05` | `05:9683` | `05:961B` | Step $04 after the unsuccessful carry test at $05:9673. |
| `05:9624` | `B0 96` | `05` | `05:96B0` | `05:961B` | Step $06, later attack path. |
| `05:9626` | `BF 96` | `05` | `05:96BF` | `05:961B` | Step $08 after a set carry at $05:9673. |
| `05:9628` | `E0 96` | `05` | `05:96E0` | `05:961B` | Step $0A, later attack path. |
| `05:93E1` | `6D 85 00` | encoded | `00:856D` | `05:93E0` | Two-byte command producer. |
| `05:93E5` | `5C E1 02` | encoded | `02:E15C` | `05:93E4` | Class loader. |
| `05:93FA` | `2F 87 00` | encoded | `00:872F` | `05:93F9` | VRAM descriptors. |
| `05:9448` | `67 B9 04` | encoded | `04:B967` | `05:9447` | Set sequence. |
| `05:9452` | `36 D6 02` | encoded | `02:D636` | `05:9451` | Advance animation. |
| `05:9456` | `4A B9 04` | encoded | `04:B94A` | `05:9455` | Submit sprite. |
| `05:9472` | `4B D2 04` | encoded | `04:D24B` | `05:9471` | Forced movement request. |
| `05:94AA` | `67 B9 04` | encoded | `04:B967` | `05:94A9` | Reset sequence. |
| `05:94AF` | `CA 98 05` | encoded | `05:98CA` | `05:94AE` | Shared vertical oscillator. |
| `05:94C1` | `B1 FC 02` | encoded | `02:FCB1` | `05:94C0` | Request window. |
| `05:94E1` | `4B E2 02` | encoded | `02:E24B` | `05:94E0` | Window relay. |
| `05:94FD` | `2B 80 01` | encoded | `01:802B` | `05:94FC` | HP cue request. |
| `05:942D` | `9B ED` | `06` | `06:ED9B` | `05:942C` | Class box reference through DBR $06. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 05:93D1

Phase-zero substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
05:93D1   8   8   LDX $02           ; Byte offsets 0, 2, 4. No local range check.
05:93D3   8   8   JMP ($93D6,X)
```

### 05:93DC

Queue the class and transfers, then return to the walker.

```asm
; Source    M   X   Instruction       Interpretation
05:93DC   8   8   LDY #$01
05:93DE   8   8   LDA #$F6
05:93E0   8   8   JSL $00856D       ; Post the two command bytes $F6, $01 at the current $09D3 cursor.
05:93E4   8   8   JSL $02E15C       ; Load the five-byte class row for selector $5E. The loader itself selects phase two.
05:93E8   8   8   LDA $28
05:93EA   8   8   STA $1F57         ; Publish the incoming +$28 value $1F before clearing +$01.
05:93ED   8   8   LDA #$02
05:93EF   8   8   STA $02
05:93F1   8   8   STZ $01           ; Restore phase zero. The nested selector is now two.
05:93F3   8   8   STZ $03
05:93F5   8   8   STZ $37
05:93F7   8   8   LDY #$60
05:93F9   8   8   JSL $00872F       ; Y=$60 yields two eight-byte transfer requests with an empty queue.
05:93FD   8   8   LDA #$08
05:93FF   8   8   TSB $1F5D         ; Set only bit 3. TSB sets Z from the old masked byte.
05:9402   8   8   RTL
```

### 05:9403

Wait without reissuing the transfer.

```asm
; Source    M   X   Instruction       Interpretation
05:9403   8   8   LDA $0040
05:9406   8   8   BEQ $05:9409      ; Only $0040 equal to zero can continue.
05:9408   8   8   RTL
```

### 05:9409

Prepare the hidden initial Y and its oscillation parameters.

```asm
; Source    M   X   Instruction       Interpretation
05:9409   8   8   STZ $18
05:940B   8   8   STZ $27           ; Zero the class HP before any count-up.
05:940D   8   8   LDA #$06
05:940F   8   8   STA $12
05:9411   8   8   LDA #$29
05:9413   8   8   STA $11           ; Use $29 both here and in the saved flags byte.
05:9415   8   8   STA $38
05:9417   8   8   REP #$21          ; Widen A and clear carry for the first addition.
05:9419  16   8   LDA #$00D0
05:941C  16   8   ADC $1E5D
05:941F  16   8   STA $05
05:9421  16   8   LDA #$00A0        ; Camera top +160 is the center, distinct from initial world Y=0.
05:9424  16   8   CLC
05:9425  16   8   ADC $1E60
05:9428  16   8   STA $1E
05:942A  16   8   STZ $08
05:942C  16   8   LDA #$ED9B
05:942F  16   8   STA $20           ; DBR-relative box $06:ED9B.
05:9431  16   8   LDA #$0020
05:9434  16   8   STA $1C           ; Start delta at 32 and amplitude at 240.
05:9436  16   8   LDA #$00F0
05:9439  16   8   STA $1A
05:943B  16   8   SEP #$20
05:943D   8   8   LDA #$04
05:943F   8   8   STA $02
05:9441   8   8   LDA #$1E
05:9443   8   8   STA $39           ; Temporary timer 30. Step four explicitly clears it.
05:9445   8   8   LDA #$00
05:9447   8   8   JSL $04B967       ; Select sequence zero.
05:944B   8   8   RTL
```

### 05:944C

Run one of six steps before common animation and submission.

```asm
; Source    M   X   Instruction       Interpretation
05:944C   8   8   LDX $03
05:944E   8   8   JSR ($9459,X)     ; This JSR consumes a byte offset. The callee returns by RTS.
05:9451   8   8   JSL $02D636
05:9455   8   8   JML $04B94A       ; Tail transfer returns to the enemy walker.
```

### 05:9465

Only floor bit 2 enables the forced-X request.

```asm
; Source    M   X   Instruction       Interpretation
05:9465   8   8   LDA $0A03
05:9468   8   8   BIT #$04          ; BIT immediate affects Z without copying the operand into N.
05:946A   8   8   BEQ $05:947B
05:946C   8   8   REP #$20
05:946E  16   8   LDA #$0740
05:9471  16   8   JSL $04D24B       ; Word A is $0740. With the ordinary player flags the request at $0A7B becomes $E6.
05:9475  16   8   SEP #$20
05:9477   8   8   LDA #$02
05:9479   8   8   STA $03
05:947B   8   8   RTS
```

### 05:947C

Claim ownership on crossing left of the threshold.

```asm
; Source    M   X   Instruction       Interpretation
05:947C   8   8   REP #$20
05:947E  16   8   LDA $09DD
05:9481  16   8   CMP #$0742
05:9484  16   8   BPL $05:9495      ; Branch on N clear after a 16-bit subtraction. Equality still waits. This is not an unsigned comparison across a wrap.
05:9486  16   8   TDC
05:9487  16   8   STA $1F1F         ; TDC gives the actual owner, such as $0D18.
05:948A  16   8   SEP #$20
05:948C   8   8   LDA #$04
05:948E   8   8   STA $03
05:9490   8   8   LDA #$40
05:9492   8   8   TSB $09E9         ; Set bit 6 of the player flags without disturbing the rest.
05:9495   8   8   SEP #$20
05:9497   8   8   RTS
```

### 05:9498

Commit before the allocator in x3-pool-f8d8-2c.

```asm
; Source    M   X   Instruction       Interpretation
05:9498   8   8   LDA #$06
05:949A   8   8   STA $03           ; Advance to step six even on failure at $02:D8F7.
05:949C   8   8   LDA #$00
05:949E   8   8   STZ $39           ; Remove the temporary 30 before the first oscillation.
05:94A0   8   8   STA $7FCD91       ; Zero the long byte, then $05:94A4 calls $05:985D. Successful allocation links subtype zero to D.
```

### 05:94A7

Rejoin after either result from the eight-slot allocator.

```asm
; Source    M   X   Instruction       Interpretation
05:94A7   8   8   LDA #$00
05:94A9   8   8   JSL $04B967       ; Restart sequence zero on both paths.
05:94AD   8   8   RTS
```

### 05:94AE

Wait for the shared damped step and post dialogue $32.

```asm
; Source    M   X   Instruction       Interpretation
05:94AE   8   8   JSL $0598CA       ; The implementation in x3-actor-63 sets Z only at completion. Odd counts reduce amplitude before adding it to the center. Even counts subtract and check the residual.
05:94B2   8   8   BNE $05:94C4
05:94B4   8   8   LDA #$08          ; Set step eight and publish $1F56 before trying to allocate the window.
05:94B6   8   8   STA $03
05:94B8   8   8   STA $1F56
05:94BB   8   8   LDA #$32
05:94BD   8   8   STA $0008
05:94C0   8   8   JSL $02FCB1       ; If all 40 slots are busy, no $1F3F bit 7 is raised by this attempt.
05:94C4   8   8   RTS
```

### 05:94C5

Check window activity by sign.

```asm
; Source    M   X   Instruction       Interpretation
05:94C5   8   8   LDA $1F3F
05:94C8   8   8   BMI $05:94D3      ; BMI observes the shared window flag, not the previous allocator return.
05:94CA   8   8   LDA #$0A
05:94CC   8   8   STA $03
05:94CE   8   8   LDA #$02
05:94D0   8   8   STA $39           ; First eligible HP increment is two visits later.
05:94D2   8   8   RTS
```

### 05:94D3

While active, relay the text status through $02:E24B.

```asm
; Source    M   X   Instruction       Interpretation
05:94D3   8   8   LDA #$00
05:94D5   8   8   STA $0000         ; Absolute stores use page zero even with D on the actor.
05:94D8   8   8   LDA #$01
05:94DA   8   8   STA $0001
05:94DD   8   8   STZ $0002
05:94E0   8   8   JSL $02E24B       ; Supply bytes 0, 1, 0. The relay can change $1F56 while step eight persists.
05:94E4   8   8   RTS
```

### 05:94E5

Count on even visits and dispatch one command per actual increment.

```asm
; Source    M   X   Instruction       Interpretation
05:94E5   8   8   DEC $39           ; Zero on entry wraps to $FF and waits.
05:94E7   8   8   BNE $05:9517
05:94E9   8   8   LDA #$02
05:94EB   8   8   STA $39
05:94ED   8   8   LDA $27
05:94EF   8   8   AND #$7F
05:94F1   8   8   CMP #$20
05:94F3   8   8   BEQ $05:9501      ; Only equality after stripping the high bit enables combat. An artificial $A1 increments to $A2.
05:94F5   8   8   INC A
05:94F6   8   8   ORA #$80
05:94F8   8   8   STA $27           ; Store the new count with bit 7 set.
05:94FA   8   8   LDA #$15
05:94FC   8   8   JSL $01802B       ; Command $15. No increment on the later equality visit.
05:9500   8   8   RTS
```

### 05:9501

Enter phase two. Continue at $05:950D in x3-shared-0084bc.

```asm
; Source    M   X   Instruction       Interpretation
05:9501   8   8   LDA #$02
05:9503   8   8   STA $01           ; Action and step both reset to zero.
05:9505   8   8   STZ $02
05:9507   8   8   STZ $03
05:9509   8   8   LDA #$02
05:950B   8   8   STA $36           ; Initialize +$36 to two. The next two long calls release the player and request command $2D.
```

### 05:9619

Combat action $04, via $05:9522 and word $05:9590.

```asm
; Source    M   X   Instruction       Interpretation
05:9619   8   8   LDX $03
05:961B   8   8   JMP ($961E,X)     ; The selected target returns to the common combat caller. Steps zero and two are in x3-shared-05979c.
```

### 05:9682

Shared return before a marker or while rising.

```asm
; Source    M   X   Instruction       Interpretation
05:9682   8   8   RTS               ; RTS preserves the flags from the branch path. A nonnegative +$0F can keep +$3B zero. After activation, a nonnegative velocity high byte also reaches this return.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/bosses/X3.md`
- `docs/parity/native-placements/x3.md`
- `docs/parity/native-code/x3/x3-shared-05979c.md`
- `XSharp.Bosses.X3/Module.cs`
- `tools/parity/test_x3_sigma_defeat.py`
- `docs/parity/native-code/x3/x3-pool-f527-38.md`
- `docs/parity/native-code/x3/x3-pool-f8d8-2c.md`
- `docs/parity/native-code/x3/x3-pool-f527-2a.md`
- `docs/parity/native-code/x3/x3-actor-48.md`
- `docs/parity/native-code/x3/x3-actor-63.md`
- `docs/parity/native-code/x3/x3-service-00872f.md`
- `docs/parity/native-code/x3/x3-service-01802b.md`
- `docs/parity/native-code/x3/x3-shared-0084bc.md`
- `XSharp/Engine/Entities/Enemies/Bosses/Sigma/CapSigma.cs`

## Open questions

- Regression. test_x3_sigma_opening.py fixes camera (1792,2560), player (1856,2743) and one scheduler grant per scan. On visits 0 through 4 the placed body loads, positions, passes the floor and X checks, then allocates $2C at $1318 with +$38=$0D18. With X=$0742 it waits. With X=$0741 it advances. Exhausting either pool and freeing one word on the next visit proves that neither admission is retried.
- Oscillation visits 1 through 32 run at t5..36. Y starts at 2928 then 2512 and settles at 2720. Window $32 takes $1818. Slot $30 runs t127..452 (326 grants) with mapped bit 7. The owner observes completion at t503. HP rises every second visit from t505 to t567. Combat begins at t569 with HP=$A0, +$28=$1F and $0A7B=$80. The separate player and projectile walkers do not run. Command dispatch at $00:84BC is suppressed by $1FB2=1.
- A forced combat action $04 sets velocity Y=$0600. The next ten integrations subtract $40 before moving, with horizontal steps of four pixels in the direction selected by +$11 bit 6. A forced zero marker on the second visit prevents that integration. The natural choice of attack and the later landing branches are outside this control.
- XSharp. CapSigma.cs declares an empty Boss subclass. Module.cs has no $5E controller. Compare the delayed admission to player control, the two no-retry paths and the extra two visits after HP reaches 32 before binding the encounter. These counts do not establish video timing or availability of the later attack steps.

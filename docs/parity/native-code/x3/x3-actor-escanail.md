# X3 — Escanail patrol, shell transitions and platform contacts

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. ID $09 reaches $05:B7AC through a program-bank word and a long-call veneer. The ordinary pass saves both integer coordinates before the controller. Patrol precedes contact damage and the weapon scan. Shell loss samples the new patrol phase, while a turn uses the old phase. The exposed selectors agree for all four turns. A rider already supported by an exposed body receives integer displacement after patrol. A hit that first exposes the body occurs after that update's support test. The two debris requests are independent and neither result gates the collision change. The review verifies the packet's 540-byte body against its recorded hash. The dispatch uses the $80 mirror of bank zero and absolute data tables assume the ordinary DB $06. The caller selects byte registers. The initializer, effect allocator and shared hit routines explicitly widen indices. The release path returns M8 X16.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Escanail direct page | +$00 | 1 | Activity. The ordinary loop admits nonzero records among 15 slots at $0D18 plus $40 times index. | `80:DCC8`, `80:DCD7`, `02:D92A` |
| Escanail direct page | +$01 | 1 | Mode byte offset for the six-entry primary table. Ordinary two, deferred release four and stun ten are written on reviewed paths. | `05:B7AC`, `05:B7ED`, `05:B87C`, `04:CF95`, `05:B817` |
| Escanail direct page | +$02 | 1 | Patrol byte offset. Zero and four wait, two descends, six ascends. Offset eight has a return-only handler. | `05:B84D`, `05:B897`, `05:B8B7`, `05:B8C3`, `05:B8E5`, `05:B9A1` |
| Escanail direct page | +$04 | 3 | X position with low fraction and integer word at +05. Horizontal speed is initialized to zero. | `02:D791`, `02:D795`, `80:DD12` |
| Escanail direct page | +$07 | 3 | Y position with low fraction and integer word at +08. Positive stored speed moves upward. | `02:D7A7`, `02:D7AB`, `02:D7BE`, `80:DD16` |
| Escanail direct page | +$0A | 1 | Enemy ID nine. Two times ID selects the dispatch word. Five times ID minus five selects the initialization row. | `80:DD20`, `02:E160`, `02:E16C` |
| Escanail direct page | +$0B | 1 | Variant high nibble is merged into flags and separately tested for each probe. Zero gives offsets -8 and +5. Nonzero gives +8 and -5. | `05:B7CA`, `05:B936`, `05:B957` |
| Escanail direct page | +$0C | 2 | Source offset in bank $7E, optional on direct retirement. | `02:D91B`, `02:D924` |
| Escanail direct page | +$0E | 1 | Submission byte. Zero blocks a weapon scan. | `80:DD1E`, `04:CB82` |
| Escanail direct page | +$10 | 2 | Saved and working flag bytes. The ordinary update sets saved bits in +11 and a surviving hit clears mask $0E after the debris calls. | `05:B7D0`, `05:B7D2`, `05:B835`, `05:B871` |
| Escanail direct page | +$1C | 2 | Signed vertical speed in 1/256 pixel units. $FF00 persists during lower wait, $0040 drives ascent and upper wait clears it. | `05:B89E`, `05:B8CA`, `05:B8DA`, `02:D7A9` |
| Escanail direct page | +$20 | 2 | Collision record offset in DB $06. The first four bytes at $BCF7 decode to signed center (-12,-1) and half extents (12,20). At $BD01 they give (-16,0) and (16,5) before mirroring. | `05:B7D9`, `05:B97F` |
| Escanail direct page | +$22 | 4 | Two integer coordinate words from the ordinary pass, used for rider transfer after patrol. | `80:DD14`, `80:DD18`, `04:C085`, `04:C091` |
| Escanail direct page | +$27 | 1 | HP starts at 63. A surviving hit tags bit 7. The next scan strips it before testing inhibition. | `02:E187`, `04:CFA1`, `05:B96A`, `04:CB7A`, `05:B81B` |
| Escanail direct page | +$28 | 1 | Receiver two changes to one on shell loss. | `02:E18C`, `05:B987` |
| Escanail direct page | +$29 | 2 | Signed point offsets in X and Y. Both probes use Y +26 descending or -41 ascending. | `05:B942`, `05:B934`, `05:B963`, `05:B955` |
| Escanail direct page | +$2C | 1 | Platform flags. Ordinary processing tests the low seven bits. Stun tests bit zero. | `05:B847`, `05:B852`, `05:B823`, `05:B829` |
| Escanail direct page | +$2F | 1 | Nonzero skips column $12 during the shared weapon scan. | `05:B7C8`, `04:CB9C` |
| Escanail direct page | +$30 | 1 | Scan inhibitor or stun countdown. Shell loss writes one. The ordinary stun path resumes on negative, the selected $10 path on zero. | `05:B985`, `04:CB7E`, `02:DE16`, `02:DE3B` |
| Escanail direct page | +$33 | 1 | Special response byte. The selected $04 branch can instead read a word here including the adjacent timer. | `04:CF81`, `02:DE21`, `02:DE63`, `02:DE69` |
| Escanail direct page | +$34 | 1 | Wait countdown, reloaded to 120 at initialization and both endpoints. | `05:B7E7`, `05:B88E`, `05:B8B3`, `05:B8BA`, `05:B8E0` |
| Escanail direct page | +$35 | 1 | Shell absent when nonzero. Selects the platform and adjusts ordinary turns by two script indices. | `05:B7E9`, `05:B972`, `05:B841`, `05:B905` |
| Weapon record in X | +$38 | 2 | Special surviving hits store the Escanail record address in the attacking weapon. | `04:CF99`, `04:CF9A` |
| Small effect record in X | +$0A | 2 | Effect ID $2B and selector $0A or $0B in adjacent bytes. The initializer does not install a parent address. | `02:D9EB`, `02:D9F1` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FA41` | `34 FB` | `80` | `80:FB34` | `80:DD24` | Enemy ID $09 at directory $80:FA2F plus $12. |
| `80:FB35` | `AC B7 05` | encoded | `05:B7AC` | `80:FB34` | Long operand for the native controller. |
| `05:B7B2` | `BE B7` | `05` | `05:B7BE` | `05:B7AE` | Mode $00 selects setup. |
| `05:B7B4` | `33 B8` | `05` | `05:B833` | `05:B7AE` | Mode $02 selects ordinary. |
| `05:B7B6` | `89 B8` | `05` | `05:B889` | `05:B7AE` | Mode $04 selects release. |
| `05:B7B8` | `F8 B7` | `05` | `05:B7F8` | `05:B7AE` | Mode $06 selects conditional countdown. |
| `05:B7BA` | `05 B8` | `05` | `05:B805` | `05:B7AE` | Mode $08 selects resume. |
| `05:B7BC` | `0B B8` | `05` | `05:B80B` | `05:B7AE` | Mode $0A selects stun. |
| `05:B87F` | `8E B8` | `05` | `05:B88E` | `05:B84F` | Phase $00 selects upper wait. |
| `05:B881` | `A3 B8` | `05` | `05:B8A3` | `05:B84F` | Phase $02 selects descent. |
| `05:B883` | `BA B8` | `05` | `05:B8BA` | `05:B84F` | Phase $04 selects lower wait. |
| `05:B885` | `CF B8` | `05` | `05:B8CF` | `05:B84F` | Phase $06 selects ascent. |
| `05:B887` | `E9 B8` | `05` | `05:B8E9` | `05:B84F` | Phase $08 selects return only. |
| `05:B7BF` | `5C E1 02` | encoded | `02:E15C` | `05:B7BE` | Five-byte enemy initializer. |
| `05:B80C` | `F6 DD 02` | encoded | `02:DDF6` | `05:B80B` | Shared stun. |
| `05:B859` | `7F C0 04` | encoded | `04:C07F` | `05:B858` | Rider transfer. |
| `05:B865` | `74 CB 04` | encoded | `04:CB74` | `05:B864` | Weapon scan. |
| `05:B88A` | `17 D9 02` | encoded | `02:D917` | `05:B889` | Release. |
| `05:B8A4` | `8E D7 02` | encoded | `02:D78E` | `05:B8A3` | Move down. |
| `05:B8D0` | `8E D7 02` | encoded | `02:D78E` | `05:B8CF` | Move up. |
| `05:B997` | `C0 D9 02` | encoded | `02:D9C0` | `05:B996` | First debris request. |
| `05:B99D` | `C0 D9 02` | encoded | `02:D9C0` | `05:B99C` | Second debris request. |
| `02:D9CE` | `59 D8 02` | encoded | `02:D859` | `02:D9CD` | Small pool search. |
| `05:B86D` | `6A B9` | `05` | `05:B96A` | `05:B86C` | Shell test. |
| `05:B975` | `8A B9` | `05` | `05:B98A` | `05:B974` | Debris pair. |
| `05:B978` | `A1 B9` | `05` | `05:B9A1` | `05:B977` | Exposed script. |
| `05:B915` | `28 B9` | `05` | `05:B928` | `05:B914` | Open side. |
| `05:B91C` | `49 B9` | `05` | `05:B949` | `05:B91B` | Wall side. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DCC0

Ordinary enemy pass and fixed stride.

```asm
; Source    M   X   Instruction       Interpretation
80:DCC0   8   8   REP #$20
80:DCC2  16   8   LDA #$0D18        ; Start at $0D18.
80:DCC5  16   8   TCD
80:DCC6  16   8   SEP #$30          ; Select M8 X8 for each record.
80:DCC8   8   8   LDA $00
80:DCCA   8   8   BEQ $80:DCCF      ; Skip inactive records.
80:DCCC   8   8   JSR $DD10         ; Save the previous integer origin before dispatch.
80:DCCF   8   8   LDA $1F27
80:DCD2   8   8   BNE $80:DCFD      ; A nonzero $1F27 switches to the alternate iteration tail.
80:DCD4   8   8   REP #$21
80:DCD6  16   8   TDC
80:DCD7  16   8   ADC #$0040        ; Advance the direct page by $40.
80:DCDA  16   8   CMP #$10D8
80:DCDD  16   8   BCC $80:DCC5      ; Stop at $10D8 exclusive. Fifteen records are possible.
80:DCDF  16   8   SEP #$30
80:DCE1   8   8   RTS
```

### 80:DCE2

Alternate pass reaches the same directory without the snapshot.

```asm
; Source    M   X   Instruction       Interpretation
80:DCE2   8   8   REP #$20
80:DCE4  16   8   LDA #$0D18
80:DCE7  16   8   TCD
80:DCE8  16   8   SEP #$30
80:DCEA   8   8   LDA $00
80:DCEC   8   8   BEQ $80:DCFD      ; Skip a zero activity byte.
80:DCEE   8   8   BPL $80:DCF5      ; A positive activity byte bypasses this controller call.
80:DCF0   8   8   JSR $DD1A         ; A negative activity byte calls $DD1A directly.
80:DCF3   8   8   BRA $80:DCFD      ; Join the alternate iteration tail.
```

### 80:DD10

Remember integer coordinates, then scale the enemy ID.

```asm
; Source    M   X   Instruction       Interpretation
80:DD10   8   8   REP #$20
80:DD12  16   8   LDA $05
80:DD14  16   8   STA $22           ; Save integer X at +$22.
80:DD16  16   8   LDA $08
80:DD18  16   8   STA $24           ; Save integer Y at +$24.
80:DD1A  16   8   SEP #$20          ; The alternate entry starts here.
80:DD1C   8   8   LDA #$80
80:DD1E   8   8   TRB $0E           ; Clear bit 7 of the submission byte.
80:DD20   8   8   LDA $0A
80:DD22   8   8   ASL A             ; Double ID $09 to obtain byte index $12.
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; The program-bank word at $80:FA41 targets the Escanail veneer.
```

### 80:FB34

Escanail veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:FB34   8   8   JSL $05B7AC       ; Long-call bank $05.
80:FB38   8   8   RTS               ; RTS returns to the enemy pass. Its encoding also works after wide-index release.
```

### 05:B7AC

Dispatch the mode as an even byte offset.

```asm
; Source    M   X   Instruction       Interpretation
05:B7AC   8   8   LDX $01
05:B7AE   8   8   JSR ($B7B2,X)     ; Six program-bank words precede the initialization code. There is no local bounds guard.
05:B7B1   8   8   RTL               ; Return to the veneer after the selected RTS.
```

### 05:B7BE

Set up the shell, initial delay and animation.

```asm
; Source    M   X   Instruction       Interpretation
05:B7BE   8   8   JSL $02E15C       ; Load the five-byte enemy row. The shared initializer returns M8 X8.
05:B7C2   8   8   LDA #$06
05:B7C4   8   8   STA $12           ; Set submission class six.
05:B7C6   8   8   LDA #$01
05:B7C8   8   8   STA $2F           ; Mark this body to skip weapon ID $12 in the common scan.
05:B7CA   8   8   LDA $0B
05:B7CC   8   8   AND #$F0          ; Retain the placement's entire upper nibble.
05:B7CE   8   8   ORA $11
05:B7D0   8   8   STA $11           ; Merge those bits with the loaded flags.
05:B7D2   8   8   STA $10           ; Keep a copy for the ordinary update.
05:B7D4   8   8   REP #$20
05:B7D6  16   8   LDA #$BCF7
05:B7D9  16   8   STA $20           ; Store the intact collision offset $BCF7.
05:B7DB  16   8   STZ $1C           ; Zero both velocity words.
05:B7DD  16   8   STZ $1A
05:B7DF  16   8   SEP #$20
05:B7E1   8   8   STZ $1E           ; Clear the two acceleration bytes.
05:B7E3   8   8   STZ $1F
05:B7E5   8   8   LDA #$78
05:B7E7   8   8   STA $34           ; Seed 120 patrol calls.
05:B7E9   8   8   STZ $35           ; Start with the shell present.
05:B7EB   8   8   LDA #$02
05:B7ED   8   8   STA $01           ; Select ordinary mode.
05:B7EF   8   8   STZ $02           ; Start in upper wait.
05:B7F1   8   8   LDA #$04
05:B7F3   8   8   JSL $04B967       ; Load selector four and return without ticking the timer or the animation.
05:B7F7   8   8   RTS
```

### 05:B7F8

Mode six conditionally rejoins ordinary control.

```asm
; Source    M   X   Instruction       Interpretation
05:B7F8   8   8   LDA $33
05:B7FA   8   8   BMI $05:B800      ; If +33 bit 7 is set, bypass the countdown.
05:B7FC   8   8   DEC $30           ; Otherwise decrement the byte timer.
05:B7FE   8   8   BNE $05:B833      ; A remaining nonzero value enters the ordinary body this call.
05:B800   8   8   JSL $02DB3F       ; Delegate the expired or high-bit case to the shared service.
05:B804   8   8   RTS
```

### 05:B805

Mode eight resumes normal processing immediately.

```asm
; Source    M   X   Instruction       Interpretation
05:B805   8   8   LDA #$02
05:B807   8   8   STA $01           ; Write mode two.
05:B809   8   8   BRA $05:B833      ; Run the ordinary body in the same call.
```

### 05:B80B

Mode ten recovers a requested defeat and still checks the platform.

```asm
; Source    M   X   Instruction       Interpretation
05:B80B   8   8   JSL $02DDF6       ; Run the shared stun policy.
05:B80F   8   8   LDA $01
05:B811   8   8   CMP #$04
05:B813   8   8   BNE $05:B81D      ; Preserve other returned modes.
05:B815   8   8   LDA #$02
05:B817   8   8   STA $01           ; Replace mode four with mode two.
05:B819   8   8   LDA #$01
05:B81B   8   8   STA $27           ; Force one HP on that path.
05:B81D   8   8   LDA $35
05:B81F   8   8   BEQ $05:B832      ; An intact shell skips platform handling.
05:B821   8   8   LDA #$80
05:B823   8   8   STA $2C           ; Seed the contact flags with $80.
05:B825   8   8   JSL $04BFAE       ; Resolve player contact.
05:B829   8   8   LDA $2C
05:B82B   8   8   LSR A
05:B82C   8   8   BCC $05:B832      ; LSR makes the original bit zero the sole rider condition.
05:B82E   8   8   JSL $04C07F       ; Transfer integer displacement without running patrol here.
05:B832   8   8   RTS
```

### 05:B833

Ordinary update order from old-position submission through the first weapon hit.

```asm
; Source    M   X   Instruction       Interpretation
05:B833   8   8   LDA $10
05:B835   8   8   TSB $11           ; OR the saved flags back into the working flags.
05:B837   8   8   JSL $02D636       ; Submit at the pre-movement origin through the inner visibility window.
05:B83B   8   8   JSL $02D58A       ; Apply the wider lifetime window separately.
05:B83F   8   8   BCS $05:B87A      ; Outside that window, queue mode four without advancing patrol.
05:B841   8   8   LDA $35
05:B843   8   8   BEQ $05:B84D      ; An intact shell skips solid contact.
05:B845   8   8   LDA #$80
05:B847   8   8   STA $2C           ; Seed the platform contact byte.
05:B849   8   8   JSL $04BFAE       ; Resolve the player before movement.
05:B84D   8   8   LDX $02
05:B84F   8   8   JSR ($B87F,X)     ; Run one patrol phase using +02 as a byte offset.
05:B852   8   8   LDA $2C
05:B854   8   8   AND #$7F
05:B856   8   8   BEQ $05:B85C      ; The ordinary path accepts any set low-seven contact bit.
05:B858   8   8   JSL $04C07F       ; Apply integer displacement after patrol.
05:B85C   8   8   LDA $35
05:B85E   8   8   BNE $05:B864      ; An exposed platform skips the player damage test.
05:B860   8   8   JSL $04CB31       ; Check intact-shell contact damage.
05:B864   8   8   JSL $04CB74       ; Scan player weapons after both platform and patrol decisions.
05:B868   8   8   BEQ $05:B875      ; A zero response goes to the animation tick.
05:B86A   8   8   BMI $05:B87A      ; A negative response queues release before shell selection or animation advance.
05:B86C   8   8   JSR $B96A         ; Test tagged HP with the patrol phase already updated.
05:B86F   8   8   LDA #$0E
05:B871   8   8   TRB $11           ; Clear bits 1 to 3 of the working flags.
05:B873   8   8   BRA $05:B875      ; The same call continues to the animation advance.
```

### 05:B875

Ordinary animation tail.

```asm
; Source    M   X   Instruction       Interpretation
05:B875   8   8   JSL $04B94A       ; Tick the active script, including one selected by a turn or shell loss in this update.
05:B879   8   8   RTS
```

### 05:B87A

Defer release.

```asm
; Source    M   X   Instruction       Interpretation
05:B87A   8   8   LDA #$04
05:B87C   8   8   STA $01           ; Select mode four and return. No slot clear or drop call here.
05:B87E   8   8   RTS
```

### 05:B889

Mode four releases the slot.

```asm
; Source    M   X   Instruction       Interpretation
05:B889   8   8   JSL $02D917       ; The shared release helper clears the record and optional source flag with M8 X16 on return.
```

### 05:B88D

Release exit.

```asm
; Source    M   X   Instruction       Interpretation
05:B88D   8  16   RTS               ; No subsequent explosion, drop or animation request.
```

### 05:B88E

Phase zero waits before descending.

```asm
; Source    M   X   Instruction       Interpretation
05:B88E   8   8   DEC $34
05:B890   8   8   BNE $05:B8A2      ; Nonzero after decrement keeps the body still.
05:B892   8   8   JSR $B8EA         ; Use the outgoing phase to select the transition.
05:B895   8   8   LDA #$02
05:B897   8   8   STA $02           ; Set phase two.
05:B899   8   8   REP #$20
05:B89B  16   8   LDA #$FF00
05:B89E  16   8   STA $1C           ; Store signed $FF00. The movement helper subtracts this from Y on the next call.
05:B8A0  16   8   SEP #$20
05:B8A2   8   8   RTS
```

### 05:B8A3

Phase two descends before testing both probes.

```asm
; Source    M   X   Instruction       Interpretation
05:B8A3   8   8   JSL $02D78E       ; Apply the stored velocity.
05:B8A7   8   8   JSR $B914         ; Test the new position.
05:B8AA   8   8   BEQ $05:B8B9      ; Zero means continue.
05:B8AC   8   8   STZ $1E           ; Only clear +1E. The descent velocity stays stored during lower wait.
05:B8AE   8   8   JSR $B8EA         ; Use outgoing phase two for the turn.
05:B8B1   8   8   LDA #$78
05:B8B3   8   8   STA $34           ; Reset the wait to 120.
05:B8B5   8   8   LDA #$04
05:B8B7   8   8   STA $02           ; Enter phase four.
05:B8B9   8   8   RTS
```

### 05:B8BA

Phase four waits before ascending.

```asm
; Source    M   X   Instruction       Interpretation
05:B8BA   8   8   DEC $34
05:B8BC   8   8   BNE $05:B8CE      ; Keep waiting until decrement reaches zero.
05:B8BE   8   8   JSR $B8EA         ; Use outgoing phase four for the turn.
05:B8C1   8   8   LDA #$06
05:B8C3   8   8   STA $02           ; Select phase six.
05:B8C5   8   8   REP #$20
05:B8C7  16   8   LDA #$0040
05:B8CA  16   8   STA $1C           ; Store positive $0040, giving a quarter-pixel rise per moving call.
05:B8CC  16   8   SEP #$20
05:B8CE   8   8   RTS
```

### 05:B8CF

Phase six ascends before testing the upper end.

```asm
; Source    M   X   Instruction       Interpretation
05:B8CF   8   8   JSL $02D78E       ; Subtract the signed vertical velocity from Y.
05:B8D3   8   8   JSR $B914         ; Test the resulting position.
05:B8D6   8   8   BEQ $05:B8E7      ; Zero continues the ascent.
05:B8D8   8   8   REP #$20
05:B8DA  16   8   STZ $1C           ; Clear the vertical speed on this turn.
05:B8DC  16   8   SEP #$20
05:B8DE   8   8   LDA #$78
05:B8E0   8   8   STA $34           ; Reload 120 calls.
05:B8E2   8   8   JSR $B8EA         ; Use outgoing phase six for the turn.
05:B8E5   8   8   STZ $02           ; Return to phase zero.
05:B8E7   8   8   RTS
```

### 05:B8E9

Fifth patrol dispatch word.

```asm
; Source    M   X   Instruction       Interpretation
05:B8E9   8   8   RTS               ; Return without moving. No ordinary patrol writer here selects offset eight.
```

### 05:B8EA

Choose the next script using the old phase.

```asm
; Source    M   X   Instruction       Interpretation
05:B8EA   8   8   LDA $02
05:B8EC   8   8   BEQ $05:B8FA      ; Zero chooses five.
05:B8EE   8   8   CMP #$02
05:B8F0   8   8   BEQ $05:B8FE      ; Two chooses zero.
05:B8F2   8   8   CMP #$04
05:B8F4   8   8   BEQ $05:B902      ; Four chooses one.
05:B8F6   8   8   LDA #$04
05:B8F8   8   8   BRA $05:B904      ; The remaining ordinary phase six chooses four.
```

### 05:B8FA

Leave upper wait.

```asm
; Source    M   X   Instruction       Interpretation
05:B8FA   8   8   LDA #$05          ; Base selector five.
05:B8FC   8   8   BRA $05:B904
```

### 05:B8FE

Leave descent.

```asm
; Source    M   X   Instruction       Interpretation
05:B8FE   8   8   LDA #$00          ; Base selector zero.
05:B900   8   8   BRA $05:B904
```

### 05:B902

Leave lower wait or adjust the common selector for the shell.

```asm
; Source    M   X   Instruction       Interpretation
05:B902   8   8   LDA #$01          ; Base selector one for the upward turn.
05:B904   8   8   PHA               ; Save the incoming selector.
05:B905   8   8   LDA $35
05:B907   8   8   BEQ $05:B90E      ; Use the saved value unchanged with an intact shell.
05:B909   8   8   PLA
05:B90A   8   8   CLC
05:B90B   8   8   ADC #$02          ; An exposed body adds two. The resulting selectors for old phases 0, 2, 4 and 6 are 7, 2, 3 and 6.
05:B90D   8   8   PHA
05:B90E   8   8   PLA
05:B90F   8   8   JSL $04B967       ; Load the chosen script.
05:B913   8   8   RTS
```

### 05:B914

Short-circuit the two wall tests.

```asm
; Source    M   X   Instruction       Interpretation
05:B914   8   8   JSR $B928         ; Check the open side first.
05:B917   8   8   AND #$7F
05:B919   8   8   BNE $05:B925      ; A nonzero low-seven-bit result immediately turns the body.
05:B91B   8   8   JSR $B949         ; Only test the supporting side if the first point was clear.
05:B91E   8   8   AND #$7F
05:B920   8   8   BEQ $05:B925      ; Turn when the masked wall value is zero.
05:B922   8   8   LDA #$00          ; Return zero only with open travel and retained wall support.
05:B924   8   8   RTS
```

### 05:B925

Endpoint result.

```asm
; Source    M   X   Instruction       Interpretation
05:B925   8   8   LDA #$01          ; Return one for an obstruction or loss of support.
05:B927   8   8   RTS
```

### 05:B928

First probe, descending.

```asm
; Source    M   X   Instruction       Interpretation
05:B928   8   8   LDA $02
05:B92A   8   8   CMP #$02
05:B92C   8   8   BNE $05:B932      ; Use the upward offset unless the phase is two.
05:B92E   8   8   LDA #$1A          ; During descent sample 26 pixels below the origin.
05:B930   8   8   BRA $05:B934
```

### 05:B932

First probe, vertical offset and default wall.

```asm
; Source    M   X   Instruction       Interpretation
05:B932   8   8   LDA #$D7          ; Signed $D7 is minus 41 pixels.
05:B934   8   8   STA $2A           ; Save the selected Y offset.
05:B936   8   8   LDA $0B
05:B938   8   8   AND #$F0
05:B93A   8   8   BNE $05:B940      ; Any upper parameter nibble reverses the horizontal sign.
05:B93C   8   8   LDA #$F8          ; Default X offset is minus eight.
05:B93E   8   8   BRA $05:B942
```

### 05:B940

Read the open-side collision.

```asm
; Source    M   X   Instruction       Interpretation
05:B940   8   8   LDA #$08          ; Reversed X offset is plus eight.
05:B942   8   8   STA $29           ; Store the signed X byte.
05:B944   8   8   JSL $04BE4F       ; Sample the collision value using +29 and +2A.
05:B948   8   8   RTS
```

### 05:B949

Second probe, descending.

```asm
; Source    M   X   Instruction       Interpretation
05:B949   8   8   LDA $02
05:B94B   8   8   CMP #$02
05:B94D   8   8   BNE $05:B953      ; Choose the same vertical offset as the open-side probe.
05:B94F   8   8   LDA #$1A          ; Downward offset is plus 26.
05:B951   8   8   BRA $05:B955
```

### 05:B953

Second probe, vertical offset and default wall.

```asm
; Source    M   X   Instruction       Interpretation
05:B953   8   8   LDA #$D7          ; Upward offset is minus 41.
05:B955   8   8   STA $2A           ; Store signed Y.
05:B957   8   8   LDA $0B
05:B959   8   8   AND #$F0
05:B95B   8   8   BNE $05:B961      ; The same high-nibble test reverses the wall side.
05:B95D   8   8   LDA #$05          ; Default X is plus five.
05:B95F   8   8   BRA $05:B963
```

### 05:B961

Read the supporting-side collision.

```asm
; Source    M   X   Instruction       Interpretation
05:B961   8   8   LDA #$FB          ; Reversed X offset is minus five.
05:B963   8   8   STA $29           ; Store the signed X byte.
05:B965   8   8   JSL $04BE4F       ; Sample the second collision point.
05:B969   8   8   RTS
```

### 05:B96A

Use the subtraction sign on tagged HP, then expose the platform.

```asm
; Source    M   X   Instruction       Interpretation
05:B96A   8   8   LDA $27
05:B96C   8   8   CMP #$38          ; CMP computes N from the wrapped byte difference against $38.
05:B96E   8   8   BMI $05:B989      ; Tagged $B8 minus $38 gives $80 and skips loss. Tagged $B7 gives $7F and falls through. This is a sign-bit check, not a carry test.
05:B970   8   8   LDA #$01
05:B972   8   8   STA $35           ; Mark the shell absent.
05:B974   8   8   JSR $B98A         ; Attempt the two debris allocations before changing the collision pointer.
05:B977   8   8   JSR $B9A1         ; Use the current phase after any patrol turn this update.
05:B97A   8   8   REP #$20
05:B97C  16   8   LDA #$BD01
05:B97F  16   8   STA $20           ; Change the collision record from $BCF7 to $BD01.
05:B981  16   8   SEP #$20
05:B983   8   8   LDA #$01
05:B985   8   8   STA $30           ; Overwrite the scan inhibitor or stun timer with one even after a larger shared stun write.
05:B987   8   8   STA $28           ; Set receiver one.
05:B989   8   8   RTS
```

### 05:B98A

Attempt two effects independently.

```asm
; Source    M   X   Instruction       Interpretation
05:B98A   8   8   LDA #$02
05:B98C   8   8   STA $0000         ; Set the child class byte to two.
05:B98F   8   8   LDA #$2B
05:B991   8   8   STA $0001         ; Write $2B as the orientation-mask source. Its high two bits are zero.
05:B994   8   8   LDA #$0A
05:B996   8   8   JSL $02D9C0       ; Attempt selector $0A. Neither carry result is tested.
05:B99A   8   8   LDA #$0B
05:B99C   8   8   JSL $02D9C0       ; Attempt selector $0B even if the first allocation failed.
05:B9A0   8   8   RTS
```

### 05:B9A1

Choose the exposed script from the current phase.

```asm
; Source    M   X   Instruction       Interpretation
05:B9A1   8   8   LDA $02
05:B9A3   8   8   BEQ $05:B9B9      ; Current upper wait chooses six.
05:B9A5   8   8   CMP #$02
05:B9A7   8   8   BEQ $05:B9BD      ; Current descent chooses seven.
05:B9A9   8   8   CMP #$04
05:B9AB   8   8   BEQ $05:B9C1      ; Current lower wait chooses two.
05:B9AD   8   8   CMP #$06
05:B9AF   8   8   BEQ $05:B9B5      ; Current ascent chooses three.
05:B9B1   8   8   LDA #$02          ; An unexpected phase defaults to two.
05:B9B3   8   8   BRA $05:B9C3
```

### 05:B9B5

Expose during ascent.

```asm
; Source    M   X   Instruction       Interpretation
05:B9B5   8   8   LDA #$03          ; Use three, the same result as exposed phase four turning to six.
05:B9B7   8   8   BRA $05:B9C3
```

### 05:B9B9

Expose during upper wait.

```asm
; Source    M   X   Instruction       Interpretation
05:B9B9   8   8   LDA #$06          ; Use six, matching the exposed turn from phase six.
05:B9BB   8   8   BRA $05:B9C3
```

### 05:B9BD

Expose during descent.

```asm
; Source    M   X   Instruction       Interpretation
05:B9BD   8   8   LDA #$07          ; Use seven, matching the exposed turn from phase zero.
05:B9BF   8   8   BRA $05:B9C3
```

### 05:B9C1

Expose during lower wait and install the script.

```asm
; Source    M   X   Instruction       Interpretation
05:B9C1   8   8   LDA #$02          ; Use two, matching the exposed turn from phase two.
05:B9C3   8   8   JSL $04B967       ; Load the chosen script. The later ordinary tail ticks it once.
05:B9C7   8   8   RTS
```

### 02:E15C

Resolve the five-byte initialization row.

```asm
; Source    M   X   Instruction       Interpretation
02:E15C   8   8   REP #$30
02:E15E  16  16   STZ $30           ; Clear +30 and +31.
02:E160  16  16   LDA $0A
02:E162  16  16   AND #$00FF        ; Mask the high byte so the placement parameter cannot change the ID.
02:E165  16  16   DEC A             ; Convert ID nine to index eight.
02:E166  16  16   STA $0000
02:E169  16  16   ASL A
02:E16A  16  16   ASL A
02:E16B  16  16   CLC
02:E16C  16  16   ADC $0000         ; Add the saved index to four times itself. The byte offset is $28.
02:E16F  16  16   STA $0000
02:E172  16  16   TAX
02:E173  16  16   STZ $1A           ; Clear both velocity words and the acceleration pair.
02:E175  16  16   STZ $1C
02:E177  16  16   STZ $1E
02:E179  16  16   SEP #$20
02:E17B   8  16   LDA #$02
02:E17D   8  16   STA $01           ; Set ordinary mode.
02:E17F   8  16   LDA $E290,X
02:E182   8  16   STA $26           ; Store row byte two at +26.
02:E184   8  16   LDA $E291,X
02:E187   8  16   STA $27           ; Row byte three at $06:E2B9 gives 63 HP.
02:E189   8  16   LDA $E292,X
02:E18C   8  16   STA $28           ; Row byte four gives receiver two.
02:E18E   8  16   LDA $E28E,X
02:E191   8  16   STA $16           ; Row byte zero selects assembly $0A.
02:E193   8  16   LDA $E28F,X       ; Read row byte one, $06.
02:E196   8  16   XBA
02:E197   8  16   LDA #$00
02:E199   8  16   XBA
02:E19A   8  16   TAX               ; Transfer the zero-extended lookup index into X16.
02:E19B   8  16   LDA $7F8200,X
02:E19F   8  16   STA $18           ; Store the first resource lookup at +18.
02:E1A1   8  16   LDA $7F8300,X
02:E1A5   8  16   STA $11           ; Load flags from the companion lookup.
02:E1A7   8  16   STZ $10           ; Clear the saved copy before the actor-specific merge.
02:E1A9   8  16   SEP #$30          ; Restore byte registers.
02:E1AB   8   8   RTL
```

### 02:D58A

Unsigned lifetime margins.

```asm
; Source    M   X   Instruction       Interpretation
02:D58A   8   8   REP #$20
02:D58C  16   8   SEC
02:D58D  16   8   LDA $05
02:D58F  16   8   SBC $1E5D
02:D592  16   8   CLC
02:D593  16   8   ADC #$0040
02:D596  16   8   CMP #$0180        ; Compare wrapped X minus camera plus 64 against 384.
02:D599  16   8   BCS $02:D5A8      ; Reject outside [-64,320) horizontally.
02:D59B  16   8   SEC
02:D59C  16   8   LDA $08
02:D59E  16   8   SBC $1E60
02:D5A1  16   8   CLC
02:D5A2  16   8   ADC #$0040
02:D5A5  16   8   CMP #$0160        ; The vertical comparison keeps [-64,288).
02:D5A8  16   8   SEP #$20          ; Restore byte A without altering carry.
02:D5AA   8   8   RTL
```

### 02:D78E

Move in 24-bit positions with an 8-bit fraction.

```asm
; Source    M   X   Instruction       Interpretation
02:D78E   8   8   PHP
02:D78F   8   8   REP #$21
02:D791  16   8   LDA $04
02:D793  16   8   ADC $1A
02:D795  16   8   STA $04           ; Add the horizontal speed to the low position word.
02:D797  16   8   SEP #$20
02:D799   8   8   LDA #$00
02:D79B   8   8   BIT $1B
02:D79D   8   8   BPL $02:D7A0      ; Sign-extend the high speed byte.
02:D79F   8   8   DEC A
02:D7A0   8   8   ADC $06
02:D7A2   8   8   STA $06           ; Include carry in the top position byte.
02:D7A4   8   8   REP #$20
02:D7A6  16   8   SEC
02:D7A7  16   8   LDA $07
02:D7A9  16   8   SBC $1C           ; Subtract vertical speed from the fraction and low integer Y byte.
02:D7AB  16   8   STA $07
02:D7AD  16   8   SEP #$20
02:D7AF   8   8   STZ $0000
02:D7B2   8   8   BIT $1D
02:D7B4   8   8   BPL $02:D7B9      ; For negative vertical speed form a $FF extension in scratch.
02:D7B6   8   8   DEC $0000
02:D7B9   8   8   LDA $09
02:D7BB   8   8   SBC $0000         ; Include the previous borrow in the high Y calculation.
02:D7BE   8   8   STA $09           ; Write the upper byte of Y.
02:D7C0   8   8   PLP               ; Restore caller widths.
```

### 02:D7C1

Movement return.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C1   8   8   RTL               ; The patrol probe now sees the updated origin.
```

### 04:C07F

Carry the rider by the integer displacement.

```asm
; Source    M   X   Instruction       Interpretation
04:C07F   8   8   PHP
04:C080   8   8   REP #$20
04:C082  16   8   LDA $05
04:C084  16   8   SEC
04:C085  16   8   SBC $22           ; Subtract saved integer X.
04:C087  16   8   CLC
04:C088  16   8   ADC $09DD
04:C08B  16   8   STA $09DD         ; Add the displacement to player integer X.
04:C08E  16   8   LDA $08
04:C090  16   8   SEC
04:C091  16   8   SBC $24           ; Subtract saved integer Y.
04:C093  16   8   CLC
04:C094  16   8   ADC $09E0
04:C097  16   8   STA $09E0         ; Add the displacement to player integer Y without touching the player fraction.
04:C09A  16   8   SEP #$20
04:C09C   8   8   PLP               ; Restore incoming flags.
```

### 04:C09D

Transfer return.

```asm
; Source    M   X   Instruction       Interpretation
04:C09D   8   8   RTL               ; Return to the actor.
```

### 04:CB74

Clear the previous hit tag before checking inhibition.

```asm
; Source    M   X   Instruction       Interpretation
04:CB74   8   8   REP #$50          ; Clear V and widen indices without changing M8.
04:CB76   8  16   LDA $27
04:CB78   8  16   AND #$7F
04:CB7A   8  16   STA $27           ; Strip bit 7 before the guards.
04:CB7C   8  16   BEQ $04:CBBF      ; Skip scanning when no HP remain.
04:CB7E   8  16   LDA $30
04:CB80   8  16   BNE $04:CBBF      ; A nonzero +30 blocks the scan. Ordinary patrol never decrements it.
04:CB82   8  16   LDA $0E
04:CB84   8  16   BEQ $04:CBBF      ; A zero submission byte also prevents scanning.
04:CB86   8  16   LDX #$10D8        ; Start with the first weapon record.
04:CB89   8  16   SEP #$20
04:CB8B   8  16   LDA $0000,X
04:CB8E   8  16   BEQ $04:CBB3      ; Skip inactive weapons.
04:CB90   8  16   LDA $0030,X
04:CB93   8  16   BNE $04:CBB3      ; Skip a weapon with a nonzero timer.
04:CB95   8  16   LDA $000A,X
04:CB98   8  16   CMP #$12
04:CB9A   8  16   BNE $04:CBA2      ; The special exclusion here is for weapon $12.
04:CB9C   8  16   LDA $2F
04:CB9E   8  16   BNE $04:CBB3      ; Escanail's initialized +2F sends that weapon to the next slot.
04:CBA0   8  16   BRA $04:CBAA      ; Other eligible targets could reach the common collision test.
```

### 04:CBA2

Weapon scan contact test.

```asm
; Source    M   X   Instruction       Interpretation
04:CBA2   8  16   CMP #$0C
04:CBA4   8  16   BEQ $04:CBBF      ; Weapon $0C exits the scan.
04:CBA6   8  16   CMP #$15
04:CBA8   8  16   BEQ $04:CBBF      ; Weapon $15 does too.
04:CBAA   8  16   JSL $04CC5C       ; Test the indexed weapon against this body.
04:CBAE   8  16   BCC $04:CBB3      ; No contact advances the slot pointer.
04:CBB0   8  16   JMP $CEDC         ; A hit tail-jumps to the common response.
```

### 04:CBB3

Scan stride and no-hit result.

```asm
; Source    M   X   Instruction       Interpretation
04:CBB3   8  16   REP #$21
04:CBB5  16  16   TXA
04:CBB6  16  16   ADC #$0040        ; Advance by $40 bytes.
04:CBB9  16  16   TAX
04:CBBA  16  16   CMP #$1318
04:CBBD  16  16   BCC $04:CB89      ; Loop below $1318 for nine possible weapon slots.
04:CBBF  16  16   SEP #$30          ; Narrow both registers.
04:CBC1   8   8   LDA #$00          ; A zero result skips the shell test.
04:CBC3   8   8   RTL
```

### 04:CF6A

Classify the attack for a surviving body.

```asm
; Source    M   X   Instruction       Interpretation
04:CF6A   8  16   LDA $000A,X
04:CF6D   8  16   CMP #$04
04:CF6F   8  16   BEQ $04:CF7B      ; Column four uses the longer timer and adjacent response byte.
04:CF71   8  16   CMP #$17
04:CF73   8  16   BEQ $04:CF89      ; Column $17 enters the shorter stun.
04:CF75   8  16   CMP #$0E
04:CF77   8  16   BNE $04:CF9F      ; All remaining columns except $0E skip mode ten and go directly to tagging.
04:CF79   8  16   BRA $04:CF89      ; Column $0E shares the shorter timer.
```

### 04:CF7B

Long stun preparation.

```asm
; Source    M   X   Instruction       Interpretation
04:CF7B   8  16   SEP #$20
04:CF7D   8  16   INY
04:CF7E   8  16   LDA $E4A5,Y
04:CF81   8  16   STA $33           ; Store the next response byte in +33.
04:CF83   8  16   LDA #$44
04:CF85   8  16   STA $30           ; Seed $44 before any shell-loss overwrite.
04:CF87   8  16   BRA $04:CF93      ; Set up the shared mode and weapon link.
```

### 04:CF89

Short stun, link and shared surviving-hit tag.

```asm
; Source    M   X   Instruction       Interpretation
04:CF89   8  16   SEP #$20
04:CF8B   8  16   LDA $30
04:CF8D   8  16   BNE $04:CF93      ; Keep a pre-existing nonzero timer.
04:CF8F   8  16   LDA #$10
04:CF91   8  16   STA $30           ; Otherwise seed $10.
04:CF93   8  16   LDA #$0A
04:CF95   8  16   STA $01           ; Request mode $0A.
04:CF97   8  16   REP #$20
04:CF99  16  16   TDC
04:CF9A  16  16   STA $0038,X       ; Store this actor's direct-page address in weapon +38 as a word.
04:CF9D  16  16   SEP #$20
04:CF9F   8  16   LDA #$80
04:CFA1   8  16   TSB $27           ; Set the high HP bit. Ordinary hits enter at $CF9F without writing the link.
```

### 04:CFDB

Restore the scan result at the end of the contact path.

```asm
; Source    M   X   Instruction       Interpretation
04:CFDB  16  16   SEP #$30          ; Select byte widths.
04:CFDD   8   8   PLA
04:CFDE   8   8   BEQ $04:CFE2      ; Skip setting V if the saved flag is zero.
04:CFE0   8   8   SEP #$40
04:CFE2   8   8   PLA               ; The last PLA supplies A, N and Z to the actor.
04:CFE3   8   8   RTL
```

### 02:DDF6

Enter shared stun with the visibility check enabled.

```asm
; Source    M   X   Instruction       Interpretation
02:DDF6   8   8   LDA #$00
02:DDF8   8   8   STA $7FCFE0       ; Zero the global branch selector.
02:DDFC   8   8   BRA $02:DE04      ; Join the shared selection test.
```

### 02:DE04

Test the selected weapon before counting down.

```asm
; Source    M   X   Instruction       Interpretation
02:DE04   8   8   JSR $DEA7         ; Refresh flags through the shared helper.
02:DE07   8   8   LDA $0A0B
02:DE0A   8   8   CMP #$10
02:DE0C   8   8   BEQ $02:DE3B      ; Selection $10 takes the zero-based exit path.
02:DE0E   8   8   CMP #$04
02:DE10   8   8   BEQ $02:DE63      ; Selection $04 takes the linked-record route.
02:DE12   8   8   BIT $27
02:DE14   8   8   BVS $02:DE1C      ; Bit 6 of HP chooses additional subtraction.
02:DE16   8   8   DEC $30
02:DE18   8   8   BMI $02:DE2F      ; Without bit 6, only a negative post-decrement timer resumes ordinary mode.
02:DE1A   8   8   BRA $02:DE88      ; At zero the ordinary path still stays in stun.
```

### 02:DE1C

Additional damage path.

```asm
; Source    M   X   Instruction       Interpretation
02:DE1C   8   8   LDA $27
02:DE1E   8   8   AND #$3F
02:DE20   8   8   SEC
02:DE21   8   8   SBC $33           ; Subtract +33 from the masked low six bits.
02:DE23   8   8   STA $27
02:DE25   8   8   BEQ $02:DE59      ; Zero selects defeat.
02:DE27   8   8   BMI $02:DE59      ; A negative result does too.
02:DE29   8   8   LDA #$20
02:DE2B   8   8   STA $30           ; A surviving result sets the timer to $20.
02:DE2D   8   8   BRA $02:DE53      ; Join the working-flag clear.
```

### 02:DE2F

Resume ordinary control.

```asm
; Source    M   X   Instruction       Interpretation
02:DE2F   8   8   LDA #$40
02:DE31   8   8   TRB $27           ; Clear HP bit 6.
02:DE33   8   8   STZ $30           ; Clear the scan inhibitor.
02:DE35   8   8   LDA #$02
02:DE37   8   8   STA $01           ; Select mode two.
02:DE39   8   8   BRA $02:DE88      ; Continue to visibility checks.
```

### 02:DE3B

Selected $10 exits on zero.

```asm
; Source    M   X   Instruction       Interpretation
02:DE3B   8   8   DEC $30
02:DE3D   8   8   BNE $02:DE49      ; Only a remaining nonzero timer attempts another scan.
02:DE3F   8   8   LDA $27
02:DE41   8   8   BEQ $02:DE59      ; At zero, zero HP still requests defeat.
02:DE43   8   8   LDA #$02
02:DE45   8   8   STA $01           ; Otherwise resume mode two immediately.
02:DE47   8   8   BRA $02:DE88      ; Skip rescanning on the zero tick.
```

### 02:DE49

Selected $10 scan result.

```asm
; Source    M   X   Instruction       Interpretation
02:DE49   8   8   JSL $04CB74       ; Call the regular scan, which itself tests +30.
02:DE4D   8   8   BEQ $02:DE61      ; Zero bypasses the flag clear.
02:DE4F   8   8   BVS $02:DE61      ; So does V set.
02:DE51   8   8   BMI $02:DE59      ; A negative result with V clear requests defeat.
02:DE53   8   8   LDA #$0E
02:DE55   8   8   TRB $11           ; Clear bits 1 through 3.
02:DE57   8   8   BRA $02:DE61      ; Rejoin the common tail.
```

### 02:DE59

Shared defeat request.

```asm
; Source    M   X   Instruction       Interpretation
02:DE59   8   8   STZ $27           ; Clear HP.
02:DE5B   8   8   LDA #$04
02:DE5D   8   8   STA $01           ; Mode four is intercepted by this actor's stun wrapper.
02:DE5F   8   8   STZ $02           ; Clear the phase before that wrapper regains control.
02:DE61   8   8   BRA $02:DE88      ; Continue to visibility checks.
```

### 02:DE63

Selected $04 checks an alternate record link.

```asm
; Source    M   X   Instruction       Interpretation
02:DE63   8   8   LDA $33
02:DE65   8   8   BEQ $02:DE2F      ; A zero low byte returns to ordinary mode.
02:DE67   8   8   REP #$30
02:DE69  16  16   LDX $33           ; Otherwise read a word beginning at +33, overlapping the patrol timer at +34. This path's reachability is unproven.
02:DE6B  16  16   LDA $0000,X
02:DE6E  16  16   AND #$0040
02:DE71  16  16   BNE $02:DE7E      ; Bit 6 set jumps to the coordinate copies with 16-bit A.
02:DE73  16  16   SEP #$20          ; The other route narrows A while keeping X wide.
02:DE75   8  16   LDA #$00
02:DE77   8  16   EOR $000E,X
02:DE7A   8  16   STA $02           ; Copy the linked record's +0E byte to the local phase.
02:DE7C   8  16   BEQ $02:DE9C      ; Zero requests mode four. Nonzero reaches the same copies with 8-bit A.
```

### 02:DE7E

Linked-coordinate copies with path-dependent accumulator width.

```asm
; Source    M   X   Instruction       Interpretation
02:DE7E  16  16   LDA $0005,X       ; Shown with M16 from the taken bit-6 branch. Fallthrough from $DE7C uses M8 and copies only the low bytes at the same instruction boundaries.
02:DE81  16  16   STA $05           ; Write linked X to local +05.
02:DE83  16  16   LDA $0008,X
02:DE86  16  16   STA $08           ; Write linked Y to local +08.
```

### 02:DE88

Shared stun visibility and release decision.

```asm
; Source    M   X   Instruction       Interpretation
02:DE88   8   8   SEP #$30          ; Force byte registers on every incoming route.
02:DE8A   8   8   LDA $7FCFE0
02:DE8E   8   8   BNE $02:DEA0      ; Nonzero would skip submission. The Escanail entry cleared the selector.
02:DE90   8   8   JSL $02D636       ; Submit the actor.
02:DE94   8   8   JSL $02D58A       ; Check the wider lifetime margins.
02:DE98   8   8   BCC $02:DEA0      ; An in-range result returns without overriding the mode.
02:DE9A   8   8   INC $01
02:DE9C   8   8   LDA #$04
02:DE9E   8   8   STA $01           ; Out of range requests mode four, also caught by $05:B80F.
02:DEA0   8   8   SEP #$10          ; Return with byte indices.
02:DEA2   8   8   RTL
```

### 02:D9C0

Allocate one small effect and initialize it on success.

```asm
; Source    M   X   Instruction       Interpretation
02:D9C0   8   8   PHP
02:D9C1   8   8   SEP #$20
02:D9C3   8   8   REP #$10
02:D9C5   8  16   STA $0002         ; Keep the requested selector in scratch.
02:D9C8   8  16   LDA #$2B
02:D9CA   8  16   STA $0003         ; Use effect ID $2B.
02:D9CD   8  16   JSL $02D859       ; Ask for the first free small slot.
02:D9D1   8  16   BNE $02:DA18      ; Nonzero bypasses every child write.
02:D9D3   8  16   LDA #$01
02:D9D5   8  16   STA $0000,X       ; Activate the selected child.
02:D9D8   8  16   LDA $16
02:D9DA   8  16   STA $0016,X       ; Copy the assembly byte.
02:D9DD   8  16   LDA $18
02:D9DF   8  16   STA $0018,X       ; Copy the resource byte.
02:D9E2   8  16   LDA $0000
02:D9E5   8  16   STA $0012,X       ; Copy the requested class from absolute scratch.
02:D9E8   8  16   LDA $0003
02:D9EB   8  16   STA $000A,X       ; Set the child ID.
02:D9EE   8  16   LDA $0002
02:D9F1   8  16   STA $000B,X       ; Put the selector in child +0B.
02:D9F4   8  16   LDA $0001
02:D9F7   8  16   AND #$C0
02:D9F9   8  16   EOR $11           ; The caller supplied $2B. Masking with $C0 yields zero, so child flags inherit the current +11 unchanged.
02:D9FB   8  16   STA $0011,X
02:D9FE   8  16   REP #$20
02:DA00  16  16   STZ $000C         ; Clear absolute scratch $000C, not child +0C.
02:DA03  16  16   LDA $05
02:DA05  16  16   STA $0005,X       ; Copy the integer X word.
02:DA08  16  16   LDA $08
02:DA0A  16  16   STA $0008,X       ; Copy the integer Y word. Neither fraction is copied.
02:DA0D  16  16   SEP #$20
02:DA0F   8  16   LDA $0002
02:DA12   8  16   STX $0002         ; Return the child slot address through scratch $0002. The second request overwrites it.
02:DA15   8  16   PLP               ; Restore entry status before the success flag.
```

### 02:DA16

Successful effect return.

```asm
; Source    M   X   Instruction       Interpretation
02:DA16   8   8   CLC               ; Return carry clear.
02:DA17   8   8   RTL
```

### 02:DA18

Failed effect allocation.

```asm
; Source    M   X   Instruction       Interpretation
02:DA18   8  16   PLP               ; Restore entry status without child initialization.
```

### 02:DA19

Failed effect return.

```asm
; Source    M   X   Instruction       Interpretation
02:DA19   8   8   SEC               ; Carry set is ignored by the shell-loss caller.
02:DA1A   8   8   RTL
```

### 02:D859

Small-slot search.

```asm
; Source    M   X   Instruction       Interpretation
02:D859   8  16   REP #$30
02:D85B  16  16   LDX #$1818        ; First record starts at $1818.
02:D85E  16  16   LDA $0000,X
02:D861  16  16   BEQ $02:D8C1      ; A zero first word selects this slot.
02:D863  16  16   TXA
02:D864  16  16   CLC
02:D865  16  16   ADC #$0020        ; Increment by $20 bytes.
02:D868  16  16   TAX
02:D869  16  16   CPX #$1D18
02:D86C  16  16   BCC $02:D85E      ; Stop at $1D18 exclusive, for 40 records.
02:D86E  16  16   SEP #$20
02:D870   8  16   LDA #$01          ; Report exhaustion with Z clear.
02:D872   8  16   RTL
```

### 02:D8C1

Small-slot success.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set M and Z while retaining the wide slot pointer.
02:D8C3   8  16   RTL
```

### 02:D917

Direct retirement shared by lifetime and lethal exits.

```asm
; Source    M   X   Instruction       Interpretation
02:D917   8   8   SEP #$20
02:D919   8   8   REP #$10
02:D91B   8  16   LDX $0C           ; Read the word at +0C.
02:D91D   8  16   BEQ $02:D928      ; Zero skips the external byte clear.
02:D91F   8  16   PHB
02:D920   8  16   LDA #$7E
02:D922   8  16   PHA
02:D923   8  16   PLB               ; Use bank $7E temporarily.
02:D924   8  16   STZ $0000,X       ; Clear the indexed source byte.
02:D927   8  16   PLB               ; Restore DB.
02:D928   8  16   REP #$20
02:D92A  16  16   STZ $00           ; Clear activity and mode.
02:D92C  16  16   STZ $02           ; Clear phase and its neighboring byte.
02:D92E  16  16   STZ $0E           ; Clear the submission word.
02:D930  16  16   SEP #$20          ; Narrow A and leave X wide.
02:D932   8  16   RTL
```

## Sources

- `docs/enemies/native/review/X3-Escanail.md`
- `docs/enemies/native/direct-control-source.json`
- `docs/enemies/native/x3-weapon-scan.md`
- `XSharp.Enemies.X3/Enemies/Functional/Escanail.cs`
- `XSharp.Enemies.X3/Enemies/Functional/EscanailShellPiece.cs`
- `XSharp.Enemies.X3/X3EnemyDamage.cs`
- `XSharp.Tests/X3EscanailReviewTests.cs`

## Open questions

- The project review records five event placements in each of the stage 11 and 14 streams. Directory membership and the actor initializer do not prove that all markers become active. The spawn allocator, alternate-stage routing, original traversal and rendering were not tested.
- Escanail.AdvancePatrol, SelectTransition and OnDamaged model the four patrol phases, turn speeds, masked probes and exposed selectors. Escanail.ThinkOriginalControl and X3EnemyDamage.AdvanceDrillStun implement timed stun but have no corresponding selected-$04 linked-record transfer or general mode $06 and $08 dispatch in the inspected methods. Reaching these paths with this body in normal play is unconfirmed.
- The native ordinary rider gate uses all low seven bits of +2C while stun checks only bit zero. The managed stun branch resolves a platform without applying the ordinary displacement. The possible contact values and any resulting observable motion difference still require a live trace.
- Only the special hit classification, tag and selected portions of the shared scan, stun and contact helpers were reviewed. The full weapon response graph, effect lifetime and treatment of unusual untagged HP values are outside this result. No emulator or builds were run.

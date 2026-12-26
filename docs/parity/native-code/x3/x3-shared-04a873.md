# X3 — Grounded first arm action $4A across stock release, Hyper Charge and landing

The X3 USA helper at $04A873 forces 8-bit A and indexes, loads $4A and jumps to $04B900. With D=$09D8 its only memory writes are $09DA=$4A and $09DB=0. RTS returns with A low $4A, N=0, Z=0, C and V unchanged. All four verified callers use byte registers. Three JSRs select the action before the player dispatch. The landing JMP instead exits a running $4E callback, carrying the low three marker bits to the next ground entry. The first ground callback can queue a second shot, switch back to air, or allocate a primary weapon at a marker. The setter itself leaves velocity, stocks, input, animation and +$90 alone. In the usual X3 path SnesArmFiringControl queues a resume selector of 48 plus the three-bit phase on landing, matching the ground entry at $049422.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player D = $09D8 | +$02 | 1 | Action byte, already a byte offset. Ground first $4A, ground second $4C, air first $4E, air second $50. | `04:B900`, `04:823F`, `04:ADEB`, `04:AE1F` |
| Player D = $09D8 | +$03 | 1 | Substate byte set to zero by the service and advanced to 2 by entry callbacks. | `04:B902`, `04:940C`, `04:9419`, `04:98AB`, `04:98B8`, `04:8238` |
| Player D = $09D8 | +$0F | 1 | Marker bits 0..2 resume across landing and jump. Bit 6 requests emission, bit 4 allows a buffered second and bit 7 ends the action. | `04:98DB`, `04:986B`, `04:9448`, `04:945F`, `04:9473` |
| Player D = $09D8 | +$1C | 2 | Vertical velocity in subpixels. The separate Jump helper loads $0553. Lost support explicitly cancels it. | `04:987E`, `04:9441`, `04:9443` |
| Player D = $09D8 | +$1E | 1 | Vertical decrement $40 installed by the air transition. | `04:9877`, `04:98C2` |
| Player D = $09D8 | +$2F | 1 | Jump transfer flag 8, cleared on landing or idle. | `04:9873`, `04:98E1`, `04:A6EE` |
| Player D = $09D8 | +$33 | 1 | Selected weapon. Hyper is $12. Other nonzero selections intercept ordinary release. | `04:ABA0`, `04:ADAC`, `04:AE51`, `04:AEE0` |
| Player D = $09D8 | +$35 | 1 | Active weapon count incremented on successful slot creation. | `04:9CD9` |
| Player D = $09D8 | +$37 | 1 | Held input. Bit 6 allows Hyper activation or continues ordinary charging. | `04:AAEF`, `04:ACB8`, `04:AD2C` |
| Player D = $09D8 | +$3B | 1 | New input. Bit 6 buffers a second arm, bit 7 requests Jump. | `04:9402`, `04:942C`, `04:98A1`, `04:AE49`, `04:AED8` |
| Player D = $09D8 | +$57 | 1 | Charge counter. Threshold 200 becomes 201 in the maximum phase. | `04:ACFC`, `04:ACFE`, `04:AD2A` |
| Player D = $09D8 | +$58 | 1 | Charge phase, an even byte offset. Release from 8 clears it. Release from $0A may retain $0C. | `04:ABB0`, `04:ACF5`, `04:AD06`, `04:AD66`, `04:AD6C` |
| Player D = $09D8 | +$59 | 1 | Pending shot request. Support routes use it instead of an arm action. | `04:AB17`, `04:ACD3`, `04:ACDC`, `04:AD49`, `04:AE5B` |
| Player D = $09D8 | +$5C | 2 | Shared speed parameter set to $0178 on ground-to-air transfer. | `04:B90A` |
| Player D = $09D8 | +$5E | 1 | Combined movement contact. Bit 2 floor wins over bit 3 ceiling in airborne action $4E. | `04:8012`, `04:9438`, `04:98D5` |
| Player D = $09D8 | +$7D | 1 | Nonzero gates the Hyper opener and further charging. | `04:AAE5`, `04:AB6A` |
| Player D = $09D8 | +$7E | 1 | Bit 0 set on arm entry and cleared on terminal exit. | `04:941D`, `04:98BC`, `04:9CF9` |
| Player D = $09D8 | +$87 | 1 | Bit 1 retains a second Shot edge. Grounded second entry consumes this bit to select $2A rather than $36. | `04:940A`, `04:9465`, `04:9498`, `04:949C`, `04:98A9`, `04:9A18` |
| Player D = $09D8 | +$8E | 1 | First arm stock. Set to 2 for Hyper and consumed only by the selected release route or builder. | `04:AAFB`, `04:AB1D`, `04:ACF3`, `04:AD60`, `04:9C8D`, `04:9C9A` |
| Player D = $09D8 | +$8F | 1 | Second arm stock, checked in the Hyper exit and by the independent second-shot path. | `04:AAFD`, `04:AB3F`, `04:ACD7`, `04:AE4D` |
| Player D = $09D8 | +$90 | 1 | Saved marker offset. Ground and air entries consume it. Hyper clears it before either setter while landing supplies a new value. | `04:AB27`, `04:AB33`, `04:98DF`, `04:986F`, `04:9425`, `04:942A`, `04:98CA`, `04:98D3` |
| Player D = $09D8 | +$A3 | 1 | Negative pending action can supersede a release before player action dispatch. | `04:8213`, `04:8227`, `04:823A`, `04:AAC3` |
| Player D = $09D8 | +$A5 | 1 | Bit 7 permits an explicit override substate. Bit 1 marks first airborne emission. | `04:822E`, `04:98D1`, `04:99AA` |
| Player D = $09D8 | +$A9 | 1 | Shot request modifier, set to 8 on support paths. | `04:AB1B`, `04:ACE0`, `04:AD4D` |
| Player D = $09D8 | +$AC | 1 | Transient bit 0 blocks a repeated press on Hyper entry. Bit 5 gates release and bit 7 changes cleanup. Mask $29 clears after the callback. | `04:AAF7`, `04:93FC`, `04:989B`, `04:8246`, `04:AD76`, `04:AEC6` |
| Player D = $09D8 | +$AD | 1 | Current selector written by sequence initialization. | `04:B8F4` |
| Player D = $09D8 | +$B6 | 1 | Character selector used by stock classification and weapon ID lookup. | `04:ACCD`, `04:9C89`, `04:9CCB` |
| Player D = $09D8 | +$B7 | 1 | Optional saber stock. Checked in both the maximum charge exit and Hyper phase 4. | `04:AB04`, `04:AB08`, `04:AB41`, `04:AD62`, `04:AEDC`, `04:AEF4` |
| Player D = $09D8 | +$B8 | 1 | Post-callback request, consumed before indexing its own table. | `04:A600`, `04:A609` |
| Player D = $09D8 | +$BE | 1 | Hyper phase. Ready 2 becomes 4 on a successful action match. Phase 4 waits for all three stocks to clear. | `04:AA4F`, `04:AB3A`, `04:AB47` |
| Weapon slot, X | +$00 | 1 | Activation byte incremented on success. Search tests the full header word. | `02:D8C9`, `04:9CD6` |
| Weapon slot, X | +$0A | 1 | ID from the first-stock table. | `04:9C93` |
| Weapon slot, X | +$0B | 1 | Character selector copied as parameter. | `04:9CCD` |
| Weapon slot, X | +$3C | 1 | Shot family $60 when grounded or $86 in air. | `04:9457`, `04:99AE` |
| Low WRAM | +$1F44 | 1 | Mirrored ground or air family. | `04:945A`, `04:99B1` |
| Low WRAM | +$1FB2 | 1 | Bit 7 controls optional third stock on Hyper setup for X. | `04:AAFF`, `04:AEC1` |
| Low WRAM | +$1FCC | 1 | Whole points in the low six bits gate phase dispatch. | `04:AA46` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:A878` | `00 B9` | `04` | `04:B900` | `04:A877` | Same-bank tail jump. There is no return to $A87A. |
| `04:8009` | `FB CA 04` | encoded | `04:CAFB` | `04:8008` | Player status probe. |
| `04:8205` | `46 AA` | `04` | `04:AA46` | `04:8204` | Hyper processing precedes the ordinary charge dispatch. |
| `04:8208` | `61 AB` | `04` | `04:AB61` | `04:8207` | Check stock actions and ordinary charge. |
| `04:820B` | `C8 A8` | `04` | `04:A8C8` | `04:820A` | Check directional requests. |
| `04:820E` | `94 A9` | `04` | `04:A994` | `04:820D` | Check dash requests. |
| `04:8211` | `04 B1` | `04` | `04:B104` | `04:8210` | Update the low-HP state. |
| `04:8218` | `D4 A6` | `04` | `04:A6D4` | `04:8217` | Test override eligibility. |
| `04:8223` | `D0 A7` | `04` | `04:A7D0` | `04:8222` | Handle the exceptional $EC request. |
| `04:822C` | `00 B9` | `04` | `04:B900` | `04:822B` | Another caller of the shared body supplies the low seven bits of +$A3. |
| `04:823D` | `E0 A9` | `04` | `04:A9E0` | `04:823C` | Final pre-dispatch service. |
| `04:8249` | `00 A6` | `04` | `04:A600` | `04:8248` | Deferred requests are processed next. |
| `04:9420` | `3C A6` | `04` | `04:A63C` | `04:941F` | Prepare player sequence group. |
| `04:9428` | `F4 B8` | `04` | `04:B8F4` | `04:9427` | Begin the resulting sequence. |
| `04:9433` | `6B 98` | `04` | `04:986B` | `04:9432` | Save the current marker phase and prepare upward velocity. |
| `04:9436` | `88 A8` | `04` | `04:A888` | `04:9435` | Switch to action $4E without running it here. |
| `04:943F` | `6B 98` | `04` | `04:986B` | `04:943E` | On lost support prepare the same marker transfer. |
| `04:9446` | `88 A8` | `04` | `04:A888` | `04:9445` | Switch to $4E with no upward impulse. |
| `04:944D` | `C4 D8 02` | encoded | `02:D8C4` | `04:944C` | Search weapon slots, returning M8 X16. |
| `04:9453` | `86 9C` | `04` | `04:9C86` | `04:9452` | Build first stock in the free slot. |
| `04:946C` | `2A A6` | `04` | `04:A62A` | `04:946B` | Sample direction. |
| `04:9471` | `7A A8` | `04` | `04:A87A` | `04:9470` | Select $4C. SEP there normalizes either index width. |
| `04:9478` | `F7 9C` | `04` | `04:9CF7` | `04:9477` | Clear activity bit 0. |
| `04:947B` | `EA A6` | `04` | `04:A6EA` | `04:947A` | Return to action zero. |
| `04:947E` | `FB B8` | `04` | `04:B8FB` | `04:947D` | Tail to the sequence tick when neither follow-up nor terminal path wins. |
| `04:94A5` | `F4 B8` | `04` | `04:B8F4` | `04:94A4` | Start the selected sequence. |
| `04:9883` | `05 B9` | `04` | `04:B905` | `04:9882` | Tail to the speed-parameter setter. |
| `04:98C5` | `3C A6` | `04` | `04:A63C` | `04:98C4` | Prepare the player group. |
| `04:98CD` | `F4 B8` | `04` | `04:B8F4` | `04:98CC` | Start the sequence. |
| `04:98E4` | `73 A8` | `04` | `04:A873` | `04:98E3` | Tail jump installs $4A. The shared RTS returns to $048244, so the new ground callback waits until another action dispatch. |
| `04:98F5` | `A6 AF` | `04` | `04:AFA6` | `04:98F4` | Reapply steering before further movement tests. |
| `04:99A0` | `C4 D8 02` | encoded | `02:D8C4` | `04:999F` | Search weapon slots, returning M8 X16. |
| `04:99A6` | `86 9C` | `04` | `04:9C86` | `04:99A5` | Same first-stock builder as the ground path. |
| `04:99C3` | `2A A6` | `04` | `04:A62A` | `04:99C2` | Sample input. |
| `04:99C6` | `8F A8` | `04` | `04:A88F` | `04:99C5` | Switch to airborne second action $50. |
| `04:9A08` | `3C A6` | `04` | `04:A63C` | `04:9A07` | Prepare the player group. |
| `04:9A21` | `F4 B8` | `04` | `04:B8F4` | `04:9A20` | Start the second airborne sequence. |
| `04:9CD3` | `2B 80 01` | encoded | `01:802B` | `04:9CD2` | Submit control request 5. |
| `04:A7F2` | `00 B9` | `04` | `04:B900` | `04:A7F1` | Call the same action body with a different byte and return through a local RTS. |
| `04:A7FA` | `00 B9` | `04` | `04:B900` | `04:A7F9` | Write $70 and clear the substate. |
| `04:A802` | `00 B9` | `04` | `04:B900` | `04:A801` | Write $72 and clear the substate. |
| `04:A87F` | `00 B9` | `04` | `04:B900` | `04:A87E` | Use the same stores with action $4C. |
| `04:A886` | `00 B9` | `04` | `04:B900` | `04:A885` | The adjacent entry selects $5C. |
| `04:A88D` | `00 B9` | `04` | `04:B900` | `04:A88C` | Same width and flag contract, action $4E. |
| `04:A894` | `00 B9` | `04` | `04:B900` | `04:A893` | Action $50. |
| `04:A89B` | `00 B9` | `04` | `04:B900` | `04:A89A` | The adjacent entry selects $5E. |
| `04:AB0B` | `EB AD` | `04` | `04:ADEB` | `04:AB0A` | Test the current action with Z and V. |
| `04:AB22` | `2B 80 01` | encoded | `01:802B` | `04:AB21` | Submit control request 5. |
| `04:AB2A` | `73 A8` | `04` | `04:A873` | `04:AB29` | Call the $4A setter with byte registers. |
| `04:AB2F` | `1F AE` | `04` | `04:AE1F` | `04:AB2E` | Test secondary actions. |
| `04:AB36` | `88 A8` | `04` | `04:A888` | `04:AB35` | Air match selects $4E after clearing +$90. |
| `04:AB62` | `38 AE` | `04` | `04:AE38` | `04:AB61` | Test a separate second-stock request. |
| `04:AB65` | `BD AE` | `04` | `04:AEBD` | `04:AB64` | Test the saber request. |
| `04:AB68` | `13 AF` | `04` | `04:AF13` | `04:AB67` | Advance presentation state. |
| `04:AB96` | `2B 80 01` | encoded | `01:802B` | `04:AB95` | Submit the conditional control request. |
| `04:ACBF` | `76 AD` | `04` | `04:AD76` | `04:ACBE` | Common release cleanup. |
| `04:ACC2` | `AC AD` | `04` | `04:ADAC` | `04:ACC1` | Check special selection. |
| `04:ACC7` | `EB AD` | `04` | `04:ADEB` | `04:ACC6` | Primary classifier. |
| `04:ACE5` | `73 A8` | `04` | `04:A873` | `04:ACE4` | Install action $4A, leaving +$90 untouched. |
| `04:ACEA` | `1F AE` | `04` | `04:AE1F` | `04:ACE9` | Check secondary actions. |
| `04:ACEF` | `88 A8` | `04` | `04:A888` | `04:ACEE` | Select airborne $4E. |
| `04:AD39` | `76 AD` | `04` | `04:AD76` | `04:AD38` | Release cleanup. |
| `04:AD3C` | `AC AD` | `04` | `04:ADAC` | `04:AD3B` | Test special selection before classification. |
| `04:AD41` | `EB AD` | `04` | `04:ADEB` | `04:AD40` | Primary classifier. |
| `04:AD52` | `73 A8` | `04` | `04:A873` | `04:AD51` | Call $A873 with byte registers. |
| `04:AD57` | `1F AE` | `04` | `04:AE1F` | `04:AD56` | Check secondary actions. |
| `04:AD5C` | `88 A8` | `04` | `04:A888` | `04:AD5B` | Air match installs $4E. |
| `04:AD82` | `2B 80 01` | encoded | `01:802B` | `04:AD81` | Submit request 3. |
| `04:AD86` | `D6 B6` | `04` | `04:B6D6` | `04:AD85` | Tail into the shared reset. |
| `04:ADB9` | `CA AD` | `04` | `04:ADCA` | `04:ADB8` | Check blocked states. |
| `04:AE60` | `EB AD` | `04` | `04:ADEB` | `04:AE5F` | Classify again. |
| `04:AEB0` | `7A A8` | `04` | `04:A87A` | `04:AEAF` | Request $4C. |
| `04:AEB3` | `1F AE` | `04` | `04:AE1F` | `04:AEB2` | Test air actions. |
| `04:AEBA` | `8F A8` | `04` | `04:A88F` | `04:AEB9` | Request $50 after clearing +$90. |
| `04:AEF7` | `9C AD` | `04` | `04:AD9C` | `04:AEF6` | Request release presentation cleanup. |
| `04:AEFA` | `EB AD` | `04` | `04:ADEB` | `04:AEF9` | Reuse the primary classifier. |
| `04:AF08` | `81 A8` | `04` | `04:A881` | `04:AF07` | Tail call the $5C setter. |
| `04:AF0B` | `1F AE` | `04` | `04:AE1F` | `04:AF0A` | Check remaining actions. |
| `04:AF10` | `96 A8` | `04` | `04:A896` | `04:AF0F` | Air match requests $5E. |
| `04:B8F7` | `67 B9 04` | encoded | `04:B967` | `04:B8F6` | Start sequence. |
| `04:B8FC` | `4A B9 04` | encoded | `04:B94A` | `04:B8FB` | Advance the current sequence. |
| `80:D98C` | `00 80 04` | encoded | `04:8000` | `80:D98B` | JSL explicitly selects bank $04. The caller bytes also mirror at $00D98B. |
| `04:8295` | `FC 93` | `04` | `04:93FC` | `04:8241` | Arm action $4A, First grounded arm action $4A |
| `04:8297` | `81 94` | `04` | `04:9481` | `04:8241` | Arm action $4C, Grounded second action $4C |
| `04:8299` | `9B 98` | `04` | `04:989B` | `04:8241` | Arm action $4E, Airborne first arm action $4E |
| `04:829B` | `F4 99` | `04` | `04:99F4` | `04:8241` | Arm action $50, Airborne second action $50 |
| `04:9411` | `17 94` | `04` | `04:9417` | `04:940E` | Ground first stage $00, Ground entry |
| `04:9413` | `2C 94` | `04` | `04:942C` | `04:940E` | Ground first stage $02, Ground Jump priority |
| `04:9415` | `80 94` | `04` | `04:9480` | `04:940E` | Ground first stage $04, Ground substate 4 |
| `04:98B0` | `B6 98` | `04` | `04:98B6` | `04:98AD` | Air first stage $00, Air entry |
| `04:98B2` | `D5 98` | `04` | `04:98D5` | `04:98AD` | Air first stage $02, Land during air shot |
| `04:98B4` | `EB 99` | `04` | `04:99EB` | `04:98AD` | Air first stage $04, Air substate 4 |
| `04:9486` | `8C 94` | `04` | `04:948C` | `04:9483` | Ground second entry 0. |
| `04:AA56` | `BF AA` | `04` | `04:AABF` | `04:AA51` | Hyper phase $02, Hyper ready exclusions |
| `04:AA58` | `3D AB` | `04` | `04:AB3D` | `04:AA51` | Hyper phase $04, Wait for all stocks |
| `04:ABBD` | `B8 AC` | `04` | `04:ACB8` | `04:ABB2` | Ordinary charge phase $08, Phase 8 release |
| `04:ABBF` | `28 AD` | `04` | `04:AD28` | `04:ABB2` | Ordinary charge phase $0A, Maximum phase |
| `04:A60E` | `ED A7` | `04` | `04:A7ED` | `04:A60B` | Request offset after subtraction $00, Deferred action $6E |
| `04:A610` | `F5 A7` | `04` | `04:A7F5` | `04:A60B` | Request offset after subtraction $02, Deferred action $70 |
| `04:A612` | `FD A7` | `04` | `04:A7FD` | `04:A60B` | Request offset after subtraction $04, Deferred action $72 |
| `04:A614` | `81 A8` | `04` | `04:A881` | `04:A60B` | Request offset after subtraction $06, Ground saber setter |
| `04:99F9` | `FF 99` | `04` | `04:99FF` | `04:99F6` | Air second entry 0. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:A873

Grounded first arm setter

```asm
; Source    M   X   Instruction       Interpretation
04:A873   8   8   SEP #$30          ; Force both widths to 8. If entering with wide indexes this discards their high bytes. C and V survive.
04:A875   8   8   LDA #$4A          ; Load constant $4A, clearing N and Z. No input register value selects the action.
04:A877   8   8   JMP $B900         ; Same-bank tail jump. There is no return to $A87A.
```

### 02:D8C1

Weapon slot available

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Force Z=1 and M8 with X16 containing the slot address.
02:D8C3   8  16   RTL
```

### 02:D8C4

Weapon slot search

```asm
; Source    M   X   Instruction       Interpretation
02:D8C4   8   8   REP #$30
02:D8C6  16  16   LDX #$10D8        ; Begin at $10D8.
02:D8C9  16  16   LDA $0000,X
02:D8CC  16  16   BEQ $02:D8C1      ; Zero header word takes the success exit.
02:D8CE  16  16   TXA
02:D8CF  16  16   CLC
02:D8D0  16  16   ADC #$0040        ; Step by $40.
02:D8D3  16  16   TAX
02:D8D4  16  16   CPX #$1318        ; Stop at $1318 exclusive.
02:D8D7  16  16   BCC $02:D8C9
02:D8D9  16  16   SEP #$20
02:D8DB   8  16   LDA #$01          ; Failure returns A=1 and Z clear with M8 X16.
02:D8DD   8  16   RTL
```

### 04:8000

Player direct page

```asm
; Source    M   X   Instruction       Interpretation
04:8000   8   8   PHP
04:8001   8   8   PHD
04:8002   8   8   SEP #$30          ; Force byte A and indexes before the player update.
04:8004   8   8   PEA $09D8         ; Stack the direct page base $09D8.
04:8007   8   8   PLD               ; Install it in D.
04:8008   8   8   JSL $04CAFB       ; Player status probe.
04:800C   8   8   STA $65
04:800E   8   8   LDA $2B
04:8010   8   8   ORA $2C           ; Combine +$2B and +$2C into +$5E before action tests.
04:8012   8   8   STA $5E
```

### 04:8204

Player update order

```asm
; Source    M   X   Instruction       Interpretation
04:8204   8   8   JSR $AA46         ; Hyper processing precedes the ordinary charge dispatch.
04:8207   8   8   JSR $AB61         ; Check stock actions and ordinary charge.
04:820A   8   8   JSR $A8C8         ; Check directional requests.
04:820D   8   8   JSR $A994         ; Check dash requests.
04:8210   8   8   JSR $B104         ; Update the low-HP state.
04:8213   8   8   LDA $A3
04:8215   8   8   BPL $04:823C      ; Without a negative pending code, skip to final preparation.
04:8217   8   8   JSR $A6D4         ; Test override eligibility.
04:821A   8   8   BEQ $04:823C
04:821C   8   8   LDA $A3
04:821E   8   8   CMP #$EC
04:8220   8   8   BNE $04:8227
04:8222   8   8   JSR $A7D0         ; Handle the exceptional $EC request.
04:8225   8   8   BRA $04:823A
```

### 04:8227

Commit overrides and run one action

```asm
; Source    M   X   Instruction       Interpretation
04:8227   8   8   LDA $A3
04:8229   8   8   AND #$7F
04:822B   8   8   JSR $B900         ; Another caller of the shared body supplies the low seven bits of +$A3.
04:822E   8   8   LDA $A5
04:8230   8   8   BPL $04:823A
04:8232   8   8   LDA #$80
04:8234   8   8   TRB $A5
04:8236   8   8   LDA $A6
04:8238   8   8   STA $03           ; Optional substate override from +$A6.
04:823A   8   8   STZ $A3
04:823C   8   8   JSR $A9E0         ; Final pre-dispatch service.
04:823F   8   8   LDX $02           ; X is already an even byte offset.
04:8241   8   8   JSR ($824B,X)     ; JSR uses the current action once. The return address is shared by all action tails.
04:8244   8   8   LDA #$29
04:8246   8   8   TRB $AC           ; Clear temporary bits $29 in +$AC only after the callback returns.
04:8248   8   8   JMP $A600         ; Deferred requests are processed next.
```

### 04:93FC

First grounded arm action $4A

```asm
; Source    M   X   Instruction       Interpretation
04:93FC   8   8   LDA $AC
04:93FE   8   8   BIT #$01          ; Test transient bit 0 before looking at the fresh Shot bit.
04:9400   8   8   BNE $04:940C      ; Skip the buffer update when Hyper just selected the action.
04:9402   8   8   LDA $3B
04:9404   8   8   BIT #$40
04:9406   8   8   BEQ $04:940C      ; Without a fresh edge retain existing buffer.
04:9408   8   8   LDA #$02
04:940A   8   8   TSB $87           ; Set bit 1 in +$87.
04:940C   8   8   LDX $03
04:940E   8   8   JMP ($9411,X)     ; Substate already indexes the $9411 word table.
```

### 04:9417

Ground entry

```asm
; Source    M   X   Instruction       Interpretation
04:9417   8   8   LDA #$02
04:9419   8   8   STA $03           ; Set active substate 2.
04:941B   8   8   LDA #$01
04:941D   8   8   TSB $7E           ; Set activity bit 0.
04:941F   8   8   JSR $A63C         ; Prepare player sequence group.
04:9422   8   8   LDA #$30
04:9424   8   8   CLC
04:9425   8   8   ADC $90           ; Add +$90 to selector $30 with carry clear.
04:9427   8   8   JSR $B8F4         ; Begin the resulting sequence.
04:942A   8   8   STZ $90           ; Consume saved phase and fall through into normal handling.
```

### 04:942C

Ground Jump priority

```asm
; Source    M   X   Instruction       Interpretation
04:942C   8   8   LDA $3B
04:942E   8   8   BIT #$80
04:9430   8   8   BEQ $04:9438      ; Test fresh Jump before floor contact.
04:9432   8   8   JSR $986B         ; Save the current marker phase and prepare upward velocity.
04:9435   8   8   JMP $A888         ; Switch to action $4E without running it here.
```

### 04:9438

Ground support test

```asm
; Source    M   X   Instruction       Interpretation
04:9438   8   8   LDA $5E
04:943A   8   8   BIT #$04
04:943C   8   8   BNE $04:9448      ; Floor permits firing.
04:943E   8   8   JSR $986B         ; On lost support prepare the same marker transfer.
04:9441   8   8   STZ $1C           ; Clear both vertical speed bytes on this path only.
04:9443   8   8   STZ $1D
04:9445   8   8   JMP $A888         ; Switch to $4E with no upward impulse.
```

### 04:9448

Ground emission

```asm
; Source    M   X   Instruction       Interpretation
04:9448   8   8   BIT $0F
04:944A   8   8   BVC $04:945F      ; BIT direct sets V from marker bit 6. Skip allocation when clear.
04:944C   8   8   JSL $02D8C4       ; Search weapon slots, returning M8 X16.
```

### 04:9450

Ground slot result

```asm
; Source    M   X   Instruction       Interpretation
04:9450   8  16   BNE $04:945F      ; A miss bypasses activation and stock consumption. X is still wide on that branch.
04:9452   8  16   JSR $9C86         ; Build first stock in the free slot.
04:9455   8  16   LDA #$60
04:9457   8  16   STA $003C,X       ; Store $60 in the slot and mirror it to $1F44.
04:945A   8  16   STA $1F44
04:945D   8  16   SEP #$10          ; Narrow indexes only on success.
```

### 04:945F

Ground follow-up

```asm
; Source    M   X   Instruction       Interpretation
04:945F   8   8   LDA $0F           ; Also entered with X16 after failure. The tests use byte A only.
04:9461   8   8   BIT #$10
04:9463   8   8   BEQ $04:9473      ; Marker bit 4 opens the follow-up.
04:9465   8   8   LDA $87
04:9467   8   8   BIT #$02
04:9469   8   8   BEQ $04:9473      ; Require buffered bit 1 as well.
04:946B   8   8   JSR $A62A         ; Sample direction.
04:946E   8   8   STZ $90           ; Clear the transfer phase.
04:9470   8   8   JMP $A87A         ; Select $4C. SEP there normalizes either index width.
```

### 04:9473

Ground terminal test

```asm
; Source    M   X   Instruction       Interpretation
04:9473   8   8   LDA $0F
04:9475   8   8   BPL $04:947D      ; Nonnegative marker keeps the action. This path can inherit wide X on a miss.
04:9477   8   8   JSR $9CF7         ; Clear activity bit 0.
04:947A   8   8   JMP $A6EA         ; Return to action zero.
```

### 04:947D

Ground sequence advance

```asm
; Source    M   X   Instruction       Interpretation
04:947D   8   8   JMP $B8FB         ; Tail to the sequence tick when neither follow-up nor terminal path wins.
```

### 04:9480

Ground substate 4

```asm
; Source    M   X   Instruction       Interpretation
04:9480   8   8   RTS               ; Immediate return.
```

### 04:9481

Grounded second action $4C

```asm
; Source    M   X   Instruction       Interpretation
04:9481   8   8   LDX $03
04:9483   8   8   JMP ($9486,X)     ; The separate word table is indexed by substate.
```

### 04:948C

Consume ground buffer

```asm
; Source    M   X   Instruction       Interpretation
04:948C   8   8   LDA #$02
04:948E   8   8   STA $03
04:9490   8   8   LDA #$01
04:9492   8   8   TSB $7E
04:9494   8   8   LDX #$36          ; Default base selector $36.
04:9496   8   8   LDA #$02
04:9498   8   8   BIT $87
04:949A   8   8   BEQ $04:94A0      ; Bit 1 clear retains the default.
04:949C   8   8   TRB $87           ; Clear the latched bit.
04:949E   8   8   LDX #$2A          ; Buffered base selector $2A.
04:94A0   8   8   TXA
04:94A1   8   8   CLC
04:94A2   8   8   ADC $90           ; Add saved phase.
04:94A4   8   8   JSR $B8F4         ; Start the selected sequence.
04:94A7   8   8   STZ $90           ; Clear the transfer byte.
```

### 04:986B

Ground-to-air transfer

```asm
; Source    M   X   Instruction       Interpretation
04:986B   8   8   LDA $0F
04:986D   8   8   AND #$07
04:986F   8   8   STA $90           ; Save the low three bits of the current marker.
04:9871   8   8   LDA #$08
04:9873   8   8   STA $2F           ; Set +$2F to 8.
04:9875   8   8   LDA #$40
04:9877   8   8   STA $1E           ; Set vertical decrement $40.
04:9879   8   8   REP #$20
04:987B  16   8   LDA #$0553
04:987E  16   8   STA $1C           ; Prepare upward velocity $0553.
04:9880  16   8   SEP #$20
04:9882   8   8   JMP $B905         ; Tail to the speed-parameter setter.
```

### 04:989B

Airborne first arm action $4E

```asm
; Source    M   X   Instruction       Interpretation
04:989B   8   8   LDA $AC
04:989D   8   8   BIT #$01
04:989F   8   8   BNE $04:98AB      ; Temporary bit 0 suppresses fresh-edge buffering here too.
04:98A1   8   8   LDA $3B
04:98A3   8   8   BIT #$40
04:98A5   8   8   BEQ $04:98AB
04:98A7   8   8   LDA #$02
04:98A9   8   8   TSB $87           ; Set +$87 bit 1 on an eligible edge.
04:98AB   8   8   LDX $03
04:98AD   8   8   JMP ($98B0,X)     ; Substate table at $98B0.
```

### 04:98B6

Air entry

```asm
; Source    M   X   Instruction       Interpretation
04:98B6   8   8   LDA #$02
04:98B8   8   8   STA $03           ; Enter substate 2.
04:98BA   8   8   LDA #$01
04:98BC   8   8   TSB $7E
04:98BE   8   8   STZ $64
04:98C0   8   8   LDA #$40
04:98C2   8   8   STA $1E           ; Apply vertical decrement $40.
04:98C4   8   8   JSR $A63C         ; Prepare the player group.
04:98C7   8   8   LDA #$43
04:98C9   8   8   CLC
04:98CA   8   8   ADC $90           ; Add saved marker bits to base $43.
04:98CC   8   8   JSR $B8F4         ; Start the sequence.
04:98CF   8   8   LDA #$02
04:98D1   8   8   TRB $A5           ; Clear the air emission latch.
04:98D3   8   8   STZ $90           ; Consume +$90 then fall through.
```

### 04:98D5

Land during air shot

```asm
; Source    M   X   Instruction       Interpretation
04:98D5   8   8   LDA $5E
04:98D7   8   8   BIT #$04
04:98D9   8   8   BEQ $04:98E6      ; Test floor before ceiling or fresh Jump.
04:98DB   8   8   LDA $0F
04:98DD   8   8   AND #$07          ; Save only the marker low three bits.
04:98DF   8   8   STA $90
04:98E1   8   8   STZ $2F           ; Clear +$2F without writing velocity.
04:98E3   8   8   JMP $A873         ; Tail jump installs $4A. The shared RTS returns to $048244, so the new ground callback waits until another action dispatch.
```

### 04:98E6

No floor

```asm
; Source    M   X   Instruction       Interpretation
04:98E6   8   8   BIT #$08
04:98E8   8   8   BEQ $04:98EE      ; When ceiling bit 3 is set clear both vertical velocity bytes.
04:98EA   8   8   STZ $1C
04:98EC   8   8   STZ $1D
04:98EE   8   8   STZ $1A           ; Clear horizontal velocity and +$1F.
04:98F0   8   8   STZ $1B
04:98F2   8   8   STZ $1F
04:98F4   8   8   JSR $AFA6         ; Reapply steering before further movement tests.
```

### 04:999B

Air emission after intervening movement gates

```asm
; Source    M   X   Instruction       Interpretation
04:999B   8   8   BIT $0F
04:999D   8   8   BVC $04:99B6      ; Marker bit 6 controls the allocation attempt.
04:999F   8   8   JSL $02D8C4       ; Search weapon slots, returning M8 X16.
```

### 04:99A3

Air slot result

```asm
; Source    M   X   Instruction       Interpretation
04:99A3   8  16   BNE $04:99B6      ; Miss skips consumption and leaves X wide.
04:99A5   8  16   JSR $9C86         ; Same first-stock builder as the ground path.
04:99A8   8  16   LDA #$02
04:99AA   8  16   TSB $A5           ; Latch air emission.
04:99AC   8  16   LDA #$86
04:99AE   8  16   STA $003C,X       ; Slot and global family $86 differ from the ground $60.
04:99B1   8  16   STA $1F44
04:99B4   8  16   SEP #$10
```

### 04:99B6

Air follow-up

```asm
; Source    M   X   Instruction       Interpretation
04:99B6   8   8   LDA $0F
04:99B8   8   8   BIT #$10
04:99BA   8   8   BEQ $04:99C8      ; Require marker bit 4.
04:99BC   8   8   LDA $87
04:99BE   8   8   BIT #$02
04:99C0   8   8   BEQ $04:99C8      ; Require buffer bit 1. X16 after a failed request does not change this byte test.
04:99C2   8   8   JSR $A62A         ; Sample input.
04:99C5   8   8   JMP $A88F         ; Switch to airborne second action $50.
```

### 04:99EB

Air substate 4

```asm
; Source    M   X   Instruction       Interpretation
04:99EB   8   8   DEC $84           ; Decrement the delay.
04:99ED   8   8   BNE $04:99F3
04:99EF   8   8   LDA #$02          ; Resume substate 2 on zero.
04:99F1   8   8   STA $03
04:99F3   8   8   RTS
```

### 04:99F4

Airborne second action $50

```asm
; Source    M   X   Instruction       Interpretation
04:99F4   8   8   LDX $03
04:99F6   8   8   JMP ($99F9,X)     ; Independent substate table at $99F9.
```

### 04:99FF

Consume air buffer

```asm
; Source    M   X   Instruction       Interpretation
04:99FF   8   8   LDA #$02
04:9A01   8   8   STA $03
04:9A03   8   8   LDA #$01
04:9A05   8   8   TSB $7E
04:9A07   8   8   JSR $A63C         ; Prepare the player group.
04:9A0A   8   8   STZ $64
04:9A0C   8   8   LDA #$40
04:9A0E   8   8   STA $1E
04:9A10   8   8   LDX #$49          ; Use base $49 normally.
04:9A12   8   8   LDA #$02
04:9A14   8   8   BIT $87
04:9A16   8   8   BEQ $04:9A1C
04:9A18   8   8   TRB $87           ; Clear an existing buffer and use $3D.
04:9A1A   8   8   LDX #$3D
04:9A1C   8   8   TXA
04:9A1D   8   8   CLC
04:9A1E   8   8   ADC $90           ; Add the transfer byte.
04:9A20   8   8   JSR $B8F4         ; Start the second airborne sequence.
04:9A23   8   8   LDA #$08
04:9A25   8   8   TRB $A5
04:9A27   8   8   STZ $90
04:9A29   8   8   RTS               ; Unlike first-arm entry this returns without the live substep.
```

### 04:9C86

First stock builder

```asm
; Source    M   X   Instruction       Interpretation
04:9C86   8  16   LDA #$00
04:9C88   8  16   XBA               ; Zero hidden high byte before transferring to 16-bit Y.
04:9C89   8  16   LDA $B6
04:9C8B   8  16   ASL A
04:9C8C   8  16   CLC
04:9C8D   8  16   ADC $8E           ; Byte index = twice character plus first stock.
04:9C8F   8  16   TAY
04:9C90   8  16   LDA $B3F4,Y       ; Assuming bank $06, indices 1 and 2 both read ID $1D.
04:9C93   8  16   STA $000A,X
04:9C96   8  16   INC A
04:9C97   8  16   STA $1F1E         ; Publish ID plus one.
04:9C9A   8  16   STZ $8E           ; Consume +$8E after the successful search.
04:9C9C   8  16   LDA #$08
04:9C9E   8  16   STA $0018,X
04:9CA1   8  16   STZ $0012,X
04:9CA4   8  16   BRA $04:9CCB      ; Join common activation.
```

### 04:9CCB

Weapon slot activation

```asm
; Source    M   X   Instruction       Interpretation
04:9CCB   8  16   LDA $B6
04:9CCD   8  16   STA $000B,X       ; Copy character to parameter.
04:9CD0   8  16   LDA #$05
04:9CD2   8  16   JSL $01802B       ; Submit control request 5.
04:9CD6   8  16   INC $0000,X       ; Activate the slot.
04:9CD9   8  16   INC $35           ; Increment the player weapon count.
04:9CDB   8  16   RTS
```

### 04:9CF7

Release pose

```asm
; Source    M   X   Instruction       Interpretation
04:9CF7   8   8   LDA #$01
04:9CF9   8   8   TRB $7E           ; Clear bit 0 of +$7E.
04:9CFB   8   8   RTS
```

### 04:A600

Deferred request check

```asm
; Source    M   X   Instruction       Interpretation
04:A600   8   8   LDA $B8
04:A602   8   8   BNE $04:A605      ; A nonzero request leaves this fast path.
04:A604   8   8   RTS               ; No request returns without dispatching the new action again.
```

### 04:A605

Deferred dispatch

```asm
; Source    M   X   Instruction       Interpretation
04:A605   8   8   SEC
04:A606   8   8   SBC #$02          ; Subtract 2 from the request byte.
04:A608   8   8   TAX
04:A609   8   8   STZ $B8           ; Consume it before entering the separate request table.
04:A60B   8   8   JMP ($A60E,X)
```

### 04:A6EA

Idle reset

```asm
; Source    M   X   Instruction       Interpretation
04:A6EA   8   8   SEP #$30
04:A6EC   8   8   STZ $55           ; Also clear +$55 and +$2F, unlike the first arm setter.
04:A6EE   8   8   STZ $2F
04:A6F0   8   8   STZ $02           ; Clear both action bytes.
04:A6F2   8   8   STZ $03
04:A6F4   8   8   RTS
```

### 04:A7ED

Deferred action $6E

```asm
; Source    M   X   Instruction       Interpretation
04:A7ED   8   8   SEP #$30
04:A7EF   8   8   LDA #$6E
04:A7F1   8   8   JSR $B900         ; Call the same action body with a different byte and return through a local RTS.
04:A7F4   8   8   RTS
```

### 04:A7F5

Deferred action $70

```asm
; Source    M   X   Instruction       Interpretation
04:A7F5   8   8   SEP #$30
04:A7F7   8   8   LDA #$70
04:A7F9   8   8   JSR $B900         ; Write $70 and clear the substate.
04:A7FC   8   8   RTS
```

### 04:A7FD

Deferred action $72

```asm
; Source    M   X   Instruction       Interpretation
04:A7FD   8   8   SEP #$30
04:A7FF   8   8   LDA #$72
04:A801   8   8   JSR $B900         ; Write $72 and clear the substate.
04:A804   8   8   RTS
```

### 04:A87A

Grounded second arm setter

```asm
; Source    M   X   Instruction       Interpretation
04:A87A   8   8   SEP #$30
04:A87C   8   8   LDA #$4C
04:A87E   8   8   JMP $B900         ; Use the same stores with action $4C.
```

### 04:A881

Ground saber setter

```asm
; Source    M   X   Instruction       Interpretation
04:A881   8   8   SEP #$30
04:A883   8   8   LDA #$5C
04:A885   8   8   JMP $B900         ; The adjacent entry selects $5C.
```

### 04:A888

Airborne first arm setter

```asm
; Source    M   X   Instruction       Interpretation
04:A888   8   8   SEP #$30
04:A88A   8   8   LDA #$4E
04:A88C   8   8   JMP $B900         ; Same width and flag contract, action $4E.
```

### 04:A88F

Airborne second arm setter

```asm
; Source    M   X   Instruction       Interpretation
04:A88F   8   8   SEP #$30
04:A891   8   8   LDA #$50
04:A893   8   8   JMP $B900         ; Action $50.
```

### 04:A896

Air saber setter

```asm
; Source    M   X   Instruction       Interpretation
04:A896   8   8   SEP #$30
04:A898   8   8   LDA #$5E
04:A89A   8   8   JMP $B900         ; The adjacent entry selects $5E.
```

### 04:AA46

Hyper dispatcher

```asm
; Source    M   X   Instruction       Interpretation
04:AA46   8   8   LDA $1FCC
04:AA49   8   8   AND #$3F          ; No whole points clears +$BE before indexing.
04:AA4B   8   8   BNE $04:AA4F
04:AA4D   8   8   STZ $BE
04:AA4F   8   8   LDX $BE
04:AA51   8   8   JMP ($AA54,X)     ; Table uses the even phase unchanged. Follow ready and stock-consumption words.
```

### 04:AABF

Hyper ready exclusions

```asm
; Source    M   X   Instruction       Interpretation
04:AABF   8   8   LDA $6E
04:AAC1   8   8   BNE $04:AB3C      ; A control lock blocks entry.
04:AAC3   8   8   LDA $A3
04:AAC5   8   8   BMI $04:AB3C      ; Negative pending override blocks it too.
04:AAC7   8   8   LDA $02
04:AAC9   8   8   CMP #$0E
04:AACB   8   8   BEQ $04:AB3C
04:AACD   8   8   CMP #$4A          ; Exclude $0E, all four arm actions and the two saber actions.
04:AACF   8   8   BEQ $04:AB3C
04:AAD1   8   8   CMP #$4E
04:AAD3   8   8   BEQ $04:AB3C
04:AAD5   8   8   CMP #$4C
04:AAD7   8   8   BEQ $04:AB3C
04:AAD9   8   8   CMP #$50
04:AADB   8   8   BEQ $04:AB3C
04:AADD   8   8   CMP #$5C
04:AADF   8   8   BEQ $04:AB3C
04:AAE1   8   8   CMP #$5E
04:AAE3   8   8   BEQ $04:AB3C
04:AAE5   8   8   LDX $7D
04:AAE7   8   8   BEQ $04:AAEF      ; Zero +$7D permits the input test.
04:AAE9   8   8   LDA #$20
04:AAEB   8   8   TSB $AC           ; Otherwise set temporary block bit $20.
04:AAED   8   8   BRA $04:AB3C
```

### 04:AAEF

Hyper first request

```asm
; Source    M   X   Instruction       Interpretation
04:AAEF   8   8   LDA $37
04:AAF1   8   8   BIT #$40
04:AAF3   8   8   BEQ $04:AB3C      ; Require held Shot, independent of the fresh edge.
04:AAF5   8   8   LDA #$01
04:AAF7   8   8   TSB $AC           ; Set temporary bit 0 to inhibit immediate buffering.
04:AAF9   8   8   LDA #$02
04:AAFB   8   8   STA $8E           ; Load both arm stocks with 2.
04:AAFD   8   8   STA $8F
04:AAFF   8   8   BIT $1FB2
04:AB02   8   8   BPL $04:AB08      ; Branch on bit 7 of $1FB2.
04:AB04   8   8   STA $B7           ; BIT left A=2, so the optional third stock also receives 2.
04:AB06   8   8   BRA $04:AB0A
```

### 04:AB08

Hyper classification

```asm
; Source    M   X   Instruction       Interpretation
04:AB08   8   8   STZ $B7           ; Clear third stock only on the bit-clear path.
04:AB0A   8   8   JSR $ADEB         ; Test the current action with Z and V.
04:AB0D   8   8   BNE $04:AB2E      ; A miss uses the air classifier.
04:AB0F   8   8   BVC $04:AB27      ; Z=1 and V=0 selects the ground path.
04:AB11   8   8   LDA #$08
04:AB13   8   8   TSB $AC           ; Support sets bypass bit 3.
04:AB15   8   8   LDA #$06
04:AB17   8   8   STA $59
04:AB19   8   8   LDA #$08
04:AB1B   8   8   STA $A9
04:AB1D   8   8   STZ $8E           ; Consume first stock after queueing request 6 with modifier 8.
04:AB1F   8   8   LDA #$05
04:AB21   8   8   JSL $01802B       ; Submit control request 5.
04:AB25   8   8   BRA $04:AB38
```

### 04:AB27

Hyper ground match

```asm
; Source    M   X   Instruction       Interpretation
04:AB27   8   8   STZ $90           ; Explicitly clear saved marker bits.
04:AB29   8   8   JSR $A873         ; Call the $4A setter with byte registers.
04:AB2C   8   8   BRA $04:AB38      ; Branch unconditionally to the phase write.
```

### 04:AB2E

Hyper air alternative and join

```asm
; Source    M   X   Instruction       Interpretation
04:AB2E   8   8   JSR $AE1F         ; Test secondary actions.
04:AB31   8   8   BNE $04:AB3C      ; A miss returns before phase commit.
04:AB33   8   8   STZ $90
04:AB35   8   8   JSR $A888         ; Air match selects $4E after clearing +$90.
04:AB38   8   8   LDA #$04
04:AB3A   8   8   STA $BE           ; Ground, air and support reach phase 4.
04:AB3C   8   8   RTS
```

### 04:AB3D

Wait for all stocks

```asm
; Source    M   X   Instruction       Interpretation
04:AB3D   8   8   LDA $8E
04:AB3F   8   8   ORA $8F
04:AB41   8   8   ORA $B7           ; Include +$B7 in the aggregate with +$8E and +$8F.
04:AB43   8   8   BNE $04:AB49      ; Nonzero keeps phase 4.
04:AB45   8   8   LDA #$02
04:AB47   8   8   STA $BE           ; Otherwise rearm phase 2.
04:AB49   8   8   RTS
```

### 04:AB60

Common early return

```asm
; Source    M   X   Instruction       Interpretation
04:AB60   8   8   RTS               ; Exits the ordinary charge path without an additional action change.
```

### 04:AB61

Stock services precede normal charging

```asm
; Source    M   X   Instruction       Interpretation
04:AB61   8   8   JSR $AE38         ; Test a separate second-stock request.
04:AB64   8   8   JSR $AEBD         ; Test the saber request.
04:AB67   8   8   JSR $AF13         ; Advance presentation state.
04:AB6A   8   8   LDA $7D
04:AB6C   8   8   BNE $04:AB60      ; Nonzero +$7D suppresses normal charge processing.
04:AB6E   8   8   LDA $B6
04:AB70   8   8   BNE $04:AB82
04:AB72   8   8   LDA $1FB2
04:AB75   8   8   BMI $04:AB82
04:AB77   8   8   LDA $1FD1
04:AB7A   8   8   BIT #$02
04:AB7C   8   8   BNE $04:AB82
04:AB7E   8   8   LDA $33
04:AB80   8   8   BNE $04:AB8B
04:AB82   8   8   LDA $7C
04:AB84   8   8   BNE $04:AB8B
04:AB86   8   8   LDA $1F36
04:AB89   8   8   BEQ $04:ABA0      ; Continue to the ordinary table gates when clear.
04:AB8B   8   8   BIT $87
04:AB8D   8   8   BVC $04:AB99
04:AB8F   8   8   LDA #$40
04:AB91   8   8   TRB $87
04:AB93   8   8   LDA #$03
04:AB95   8   8   JSL $01802B       ; Submit the conditional control request.
04:AB99   8   8   STZ $58           ; Clear phase and presentation counters on this exit.
04:AB9B   8   8   STZ $5B
04:AB9D   8   8   STZ $5A
04:AB9F   8   8   RTS
```

### 04:ABA0

Ordinary charge dispatcher

```asm
; Source    M   X   Instruction       Interpretation
04:ABA0   8   8   LDA $33
04:ABA2   8   8   CMP #$12
04:ABA4   8   8   BEQ $04:AB60      ; Hyper selection $12 bypasses the ordinary phase table.
04:ABA6   8   8   LDA $A3
04:ABA8   8   8   CMP #$8E
04:ABAA   8   8   BEQ $04:AB60      ; Pending code $8E also skips it.
04:ABAC   8   8   LDA $6E
04:ABAE   8   8   BNE $04:AB60      ; Control lock returns.
04:ABB0   8   8   LDX $58
04:ABB2   8   8   JMP ($ABB5,X)     ; Even offsets 8 and $0A select the two release paths.
```

### 04:ACB8

Phase 8 release

```asm
; Source    M   X   Instruction       Interpretation
04:ACB8   8   8   LDA $37
04:ACBA   8   8   BIT #$40
04:ACBC   8   8   BNE $04:ACF8      ; Held Shot continues counting.
04:ACBE   8   8   JSR $AD76         ; Common release cleanup.
04:ACC1   8   8   JSR $ADAC         ; Check special selection.
04:ACC4   8   8   BNE $04:AD27      ; Nonzero result intercepts ordinary action selection.
04:ACC6   8   8   JSR $ADEB         ; Primary classifier.
04:ACC9   8   8   BNE $04:ACE9      ; Miss goes to air test.
04:ACCB   8   8   BVC $04:ACE4      ; Ground match enters $ACE4.
04:ACCD   8   8   LDA $B6
04:ACCF   8   8   BNE $04:ACD7      ; Support checks character before choosing a request.
04:ACD1   8   8   LDA #$06
04:ACD3   8   8   STA $59
04:ACD5   8   8   BRA $04:ACDE
```

### 04:ACD7

Support request

```asm
; Source    M   X   Instruction       Interpretation
04:ACD7   8   8   LDX $8F
04:ACD9   8   8   LDA $B332,X       ; Index by stock byte directly.
04:ACDC   8   8   STA $59
04:ACDE   8   8   LDA #$08
04:ACE0   8   8   STA $A9           ; Both support cases use modifier 8 and clear first stock at $ACF3.
04:ACE2   8   8   BRA $04:ACF3
```

### 04:ACE4

Phase 8 ground match

```asm
; Source    M   X   Instruction       Interpretation
04:ACE4   8   8   JSR $A873         ; Install action $4A, leaving +$90 untouched.
04:ACE7   8   8   BRA $04:ACF5      ; Skip the first-stock clear and reset only charge phase.
```

### 04:ACE9

Phase 8 air match

```asm
; Source    M   X   Instruction       Interpretation
04:ACE9   8   8   JSR $AE1F         ; Check secondary actions.
04:ACEC   8   8   BNE $04:ACF3      ; Unmatched drops +$8E.
04:ACEE   8   8   JSR $A888         ; Select airborne $4E.
04:ACF1   8   8   BRA $04:ACF5
```

### 04:ACF3

Phase 8 exit

```asm
; Source    M   X   Instruction       Interpretation
04:ACF3   8   8   STZ $8E           ; Support or failed classification clears the first stock.
04:ACF5   8   8   STZ $58           ; Both arm matches enter here with +$8E retained.
04:ACF7   8   8   RTS
```

### 04:ACF8

Continue held charge

```asm
; Source    M   X   Instruction       Interpretation
04:ACF8   8   8   LDA #$20
04:ACFA   8   8   TSB $AC
04:ACFC   8   8   INC $57           ; Increment the byte counter.
04:ACFE   8   8   LDA $57
04:AD00   8   8   CMP #$C8
04:AD02   8   8   BCC $04:AD27      ; Below 200 returns.
04:AD04   8   8   LDA #$0A
04:AD06   8   8   STA $58           ; Enter phase $0A at the threshold.
04:AD08   8   8   LDA #$02
04:AD0A   8   8   STA $8E           ; Two stocks become 2.
04:AD0C   8   8   STA $8F
04:AD0E   8   8   LDA $B6
04:AD10   8   8   BNE $04:AD1B
04:AD12   8   8   LDA $33
04:AD14   8   8   BNE $04:AD27
04:AD16   8   8   LDA $1FB2
04:AD19   8   8   BPL $04:AD23      ; Optional saber follows the sign of $1FB2 for character zero.
04:AD1B   8   8   STA $B7           ; This write uses the live accumulator, unlike the Hyper constant.
04:AD1D   8   8   LDA #$08
04:AD1F   8   8   STA $82
04:AD21   8   8   BRA $04:AD27
```

### 04:AD23

End continued charge

```asm
; Source    M   X   Instruction       Interpretation
04:AD23   8   8   LDA #$04
04:AD25   8   8   STA $82           ; Set the non-saber selector.
04:AD27   8   8   RTS               ; Shared return.
```

### 04:AD28

Maximum phase

```asm
; Source    M   X   Instruction       Interpretation
04:AD28   8   8   LDA #$C9
04:AD2A   8   8   STA $57           ; Force 201 before testing input.
04:AD2C   8   8   LDA $37
04:AD2E   8   8   BIT #$40
04:AD30   8   8   BEQ $04:AD38      ; Release proceeds to cleanup.
04:AD32   8   8   LDA #$20
04:AD34   8   8   TSB $AC           ; Held Shot sets bit $20 and returns.
04:AD36   8   8   BRA $04:AD6E
```

### 04:AD38

Maximum release

```asm
; Source    M   X   Instruction       Interpretation
04:AD38   8   8   JSR $AD76         ; Release cleanup.
04:AD3B   8   8   JSR $ADAC         ; Test special selection before classification.
04:AD3E   8   8   BNE $04:AD6E
04:AD40   8   8   JSR $ADEB         ; Primary classifier.
04:AD43   8   8   BNE $04:AD56      ; A miss branches to the air test.
04:AD45   8   8   BVC $04:AD51      ; Ground match goes to $AD51.
04:AD47   8   8   LDA #$06
04:AD49   8   8   STA $59           ; Support queues 6 with modifier 8 and clears first stock.
04:AD4B   8   8   LDA #$08
04:AD4D   8   8   STA $A9
04:AD4F   8   8   BRA $04:AD60
```

### 04:AD51

Maximum ground match

```asm
; Source    M   X   Instruction       Interpretation
04:AD51   8   8   JSR $A873         ; Call $A873 with byte registers.
04:AD54   8   8   BRA $04:AD62      ; Skip the first-stock clear and check the third stock.
```

### 04:AD56

Maximum air match

```asm
; Source    M   X   Instruction       Interpretation
04:AD56   8   8   JSR $AE1F         ; Check secondary actions.
04:AD59   8   8   BNE $04:AD60      ; A miss drops first stock.
04:AD5B   8   8   JSR $A888         ; Air match installs $4E.
04:AD5E   8   8   BRA $04:AD62
```

### 04:AD60

Maximum phase exit

```asm
; Source    M   X   Instruction       Interpretation
04:AD60   8   8   STZ $8E           ; Support or unmatched action drops first stock.
04:AD62   8   8   LDA $B7
04:AD64   8   8   BNE $04:AD6A      ; Both arm matches retain +$8E and branch on +$B7.
04:AD66   8   8   STZ $58           ; Zero third stock clears phase.
04:AD68   8   8   BRA $04:AD6E
```

### 04:AD6A

Third stock retained

```asm
; Source    M   X   Instruction       Interpretation
04:AD6A   8   8   LDA #$0C
04:AD6C   8   8   STA $58           ; Nonzero third stock selects phase $0C.
04:AD6E   8   8   RTS
```

### 04:AD76

Release cleanup gate

```asm
; Source    M   X   Instruction       Interpretation
04:AD76   8   8   LDA $AC
04:AD78   8   8   BPL $04:AD7B      ; Only a clear high bit runs the command path. The caller continues with classification either way.
04:AD7A   8   8   RTS
```

### 04:AD7B

Release cleanup

```asm
; Source    M   X   Instruction       Interpretation
04:AD7B   8   8   LDA #$40
04:AD7D   8   8   TRB $87           ; Clear bit 6 of +$87.
04:AD7F   8   8   LDA #$03
04:AD81   8   8   JSL $01802B       ; Submit request 3.
04:AD85   8   8   JMP $B6D6         ; Tail into the shared reset.
```

### 04:ADAC

Special selection interception

```asm
; Source    M   X   Instruction       Interpretation
04:ADAC   8   8   LDA $33
04:ADAE   8   8   BEQ $04:ADC9      ; Zero +$33 returns with Z set.
04:ADB0   8   8   STZ $5B
04:ADB2   8   8   STZ $5A
04:ADB4   8   8   STZ $8F
04:ADB6   8   8   STZ $B7           ; Clear secondary and third stock.
04:ADB8   8   8   JSR $ADCA         ; Check blocked states.
04:ADBB   8   8   BEQ $04:ADC3      ; Equal skips the additional queued request.
04:ADBD   8   8   LDA #$04
04:ADBF   8   8   STA $59
04:ADC1   8   8   STZ $A9
04:ADC3   8   8   STZ $8E           ; Clear first stock and charge phase.
04:ADC5   8   8   STZ $58
04:ADC7   8   8   LDA #$01          ; Return nonzero to bypass arm setters.
04:ADC9   8   8   RTS
```

### 04:ADEB

Primary release classifier

```asm
; Source    M   X   Instruction       Interpretation
04:ADEB   8   8   LDA $02           ; Test the live action. Zero reaches the matched exit from LDA.
04:ADED   8   8   BEQ $04:AE19
04:ADEF   8   8   CMP #$02
04:ADF1   8   8   BEQ $04:AE19
04:ADF3   8   8   CMP #$04
04:ADF5   8   8   BEQ $04:AE19
04:ADF7   8   8   CMP #$0A
04:ADF9   8   8   BEQ $04:AE19
04:ADFB   8   8   CMP #$10
04:ADFD   8   8   BEQ $04:AE1C      ; Matched $10 or $12 instead sets V.
04:ADFF   8   8   CMP #$12
04:AE01   8   8   BEQ $04:AE1C
04:AE03   8   8   CMP #$14
04:AE05   8   8   BEQ $04:AE19
04:AE07   8   8   CMP #$68
04:AE09   8   8   BEQ $04:AE19
04:AE0B   8   8   CMP #$6A
04:AE0D   8   8   BEQ $04:AE19
04:AE0F   8   8   CMP #$20
04:AE11   8   8   BEQ $04:AE19
04:AE13   8   8   CMP #$54
04:AE15   8   8   BEQ $04:AE19
04:AE17   8   8   CMP #$56          ; Final CMP preserves its Z result through REP.
04:AE19   8   8   REP #$40          ; Clear V, preserving Z. Z=1 here for $00, $02, $04, $0A, $14, $68, $6A, $20, $54 and $56.
04:AE1B   8   8   RTS
```

### 04:AE1C

Support match

```asm
; Source    M   X   Instruction       Interpretation
04:AE1C   8   8   SEP #$40          ; Set V while keeping Z=1. This path queues a request instead of selecting $4A.
04:AE1E   8   8   RTS
```

### 04:AE1F

Secondary release classifier

```asm
; Source    M   X   Instruction       Interpretation
04:AE1F   8   8   LDA $02           ; Test only after a primary miss.
04:AE21   8   8   CMP #$06
04:AE23   8   8   BEQ $04:AE37
04:AE25   8   8   CMP #$08
04:AE27   8   8   BEQ $04:AE37
04:AE29   8   8   CMP #$24
04:AE2B   8   8   BEQ $04:AE37
04:AE2D   8   8   CMP #$26
04:AE2F   8   8   BEQ $04:AE37
04:AE31   8   8   CMP #$28
04:AE33   8   8   BEQ $04:AE37
04:AE35   8   8   CMP #$2A          ; Z is set for $06, $08, $24, $26, $28 or $2A. No action is written here.
04:AE37   8   8   RTS
```

### 04:AE38

Separate second-stock gate

```asm
; Source    M   X   Instruction       Interpretation
04:AE38   8   8   LDA $B6
04:AE3A   8   8   BNE $04:AE43
04:AE3C   8   8   LDA $1FD1
04:AE3F   8   8   BIT #$02
04:AE41   8   8   BEQ $04:AEBC      ; Character zero needs the arm flag.
04:AE43   8   8   LDA $6E
04:AE45   8   8   BNE $04:AEBC
04:AE47   8   8   LDA #$40
04:AE49   8   8   BIT $3B
04:AE4B   8   8   BEQ $04:AEBC      ; Require a fresh Shot.
04:AE4D   8   8   LDA $8F
04:AE4F   8   8   BEQ $04:AEBC      ; Require second stock.
04:AE51   8   8   LDA $33
04:AE53   8   8   BEQ $04:AE59
04:AE55   8   8   CMP #$12
04:AE57   8   8   BNE $04:AEBC      ; Allow selection zero or Hyper only.
04:AE59   8   8   LDA $8E
04:AE5B   8   8   ORA $59
04:AE5D   8   8   BNE $04:AEBC      ; Nonzero first stock or pending request prevents an immediate second launch.
04:AE5F   8   8   JSR $ADEB         ; Classify again.
04:AE62   8   8   BNE $04:AEB2
04:AE64   8   8   BVC $04:AEAD      ; A ground match enters the distinct second arm action.
```

### 04:AEAD

Second ground request

```asm
; Source    M   X   Instruction       Interpretation
04:AEAD   8   8   STZ $90           ; Clear saved phase.
04:AEAF   8   8   JMP $A87A         ; Request $4C.
```

### 04:AEB2

Second air request

```asm
; Source    M   X   Instruction       Interpretation
04:AEB2   8   8   JSR $AE1F         ; Test air actions.
04:AEB5   8   8   BNE $04:AEBC      ; Miss returns.
04:AEB7   8   8   STZ $90
04:AEB9   8   8   JMP $A88F         ; Request $50 after clearing +$90.
```

### 04:AEBC

Second-stock return

```asm
; Source    M   X   Instruction       Interpretation
04:AEBC   8   8   RTS               ; Eligibility or classifier miss.
```

### 04:AEBD

Optional saber gate

```asm
; Source    M   X   Instruction       Interpretation
04:AEBD   8   8   LDA $B6
04:AEBF   8   8   BNE $04:AEC6
04:AEC1   8   8   LDA $1FB2
04:AEC4   8   8   BPL $04:AF12      ; Character zero needs $1FB2 bit 7.
04:AEC6   8   8   LDA $AC
04:AEC8   8   8   BIT #$20
04:AECA   8   8   BNE $04:AF12
04:AECC   8   8   LDA $8F
04:AECE   8   8   ORA $59
04:AED0   8   8   BNE $04:AF12      ; Second stock or queued request blocks this path.
04:AED2   8   8   LDA $6E
04:AED4   8   8   BNE $04:AF12
04:AED6   8   8   LDA #$40
04:AED8   8   8   BIT $3B
04:AEDA   8   8   BEQ $04:AF12      ; Require a fresh Shot edge.
04:AEDC   8   8   LDA $B7
04:AEDE   8   8   BEQ $04:AF12      ; No third stock exits.
04:AEE0   8   8   LDA $33
04:AEE2   8   8   BEQ $04:AEE8
04:AEE4   8   8   CMP #$12
04:AEE6   8   8   BNE $04:AF12      ; A nonzero selection must be $12.
04:AEE8   8   8   LDA $7D
04:AEEA   8   8   ORA $AA
04:AEEC   8   8   BEQ $04:AEF4      ; Clear conflict bytes permit consumption.
04:AEEE   8   8   LDA #$20
04:AEF0   8   8   TSB $AC           ; On conflict block temporarily while preserving the stock.
04:AEF2   8   8   BRA $04:AF12
```

### 04:AEF4

Third-stock consumption

```asm
; Source    M   X   Instruction       Interpretation
04:AEF4   8   8   STZ $B7           ; Consume before action classification.
04:AEF6   8   8   JSR $AD9C         ; Request release presentation cleanup.
04:AEF9   8   8   JSR $ADEB         ; Reuse the primary classifier.
04:AEFC   8   8   BNE $04:AF0A
04:AEFE   8   8   BVC $04:AF07      ; Ground match goes to saber action $5C.
04:AF00   8   8   LDA #$20
04:AF02   8   8   STA $59           ; Support route queues $20 instead.
04:AF04   8   8   STZ $A9
04:AF06   8   8   RTS
```

### 04:AF07

Saber ground route

```asm
; Source    M   X   Instruction       Interpretation
04:AF07   8   8   JMP $A881         ; Tail call the $5C setter.
```

### 04:AF0A

Saber air route

```asm
; Source    M   X   Instruction       Interpretation
04:AF0A   8   8   JSR $AE1F         ; Check remaining actions.
04:AF0D   8   8   BNE $04:AF12
04:AF0F   8   8   JMP $A896         ; Air match requests $5E.
```

### 04:AF12

Saber miss

```asm
; Source    M   X   Instruction       Interpretation
04:AF12   8   8   RTS               ; Return on ineligibility or an unsupported action.
```

### 04:B8F4

Sequence selection

```asm
; Source    M   X   Instruction       Interpretation
04:B8F4   8   8   STA $AD           ; Save the selector in +$AD.
04:B8F6   8   8   JSL $04B967       ; Start sequence.
04:B8FA   8   8   RTS
```

### 04:B8FB

Sequence tick

```asm
; Source    M   X   Instruction       Interpretation
04:B8FB   8   8   JSL $04B94A       ; Advance the current sequence.
04:B8FF   8   8   RTS
```

### 04:B900

Commit action and restart substate

```asm
; Source    M   X   Instruction       Interpretation
04:B900   8   8   STA $02           ; Store byte A as the action. Direct users of this shared body must provide the width and value themselves.
04:B902   8   8   STZ $03           ; Clear just the substate byte, preserving flags.
04:B904   8   8   RTS               ; RTS uses the original caller return address. Neither store nor RTS changes the flags from LDA.
```

### 04:B905

Shared speed parameter

```asm
; Source    M   X   Instruction       Interpretation
04:B905   8   8   REP #$20
04:B907  16   8   LDA #$0178
04:B90A  16   8   STA $5C           ; Set +$5C to word $0178.
04:B90C  16   8   SEP #$20
04:B90E   8   8   RTS
```

### 80:D98B

Player bank evidence

```asm
; Source    M   X   Instruction       Interpretation
80:D98B   8   8   JSL $048000       ; JSL explicitly selects bank $04. The caller bytes also mirror at $00D98B.
```

## Sources

- `docs/parity/native-code/x3/x3-hyper-charge.md`
- `docs/parity/native-code/x3/x3-service-04ad76.md`
- `docs/parity/native-code/x3/x3-service-04c988.md`
- `docs/parity/native-code/x3/x3-service-04a63c.md`
- `docs/parity/native-code/x3/x3-player-states.md`
- `XSharp/Engine/Players/SnesArmFiringControl.cs`
- `XSharp/Engine/Players/SnesBusterChargeControl.cs`
- `XSharp/Engine/Entities/PlayerArmFiring.cs`
- `XSharp/Engine/Entities/PlayerBusterCharge.cs`
- `XSharp/Engine/Entities/PlayerX3HyperCharge.cs`
- `XSharp/Engine/Entities/Player.cs`
- `XSharpShared/Engine/Players/X3/X3HyperChargeControl.cs`
- `XSharp.Tests/Fixtures/Armor/x3-hyper-charge.csv`
- `XSharp.Tests/PlayerHyperChargeTests.cs`
- `XSharp.Tests/X3HyperChargeTests.cs`

## Open questions

- Static difference worth testing with a fresh Shot edge in ready Hyper mode and no prior buffer. Native $04AAF7 sets +$AC bit 0 before $0493FE tests it. This skips buffering the initiating edge on the first callback. PlayerX3HyperCharge begins the pair and advances the arm on the same input. PlayerArmFiring forwards PressedShot and SnesArmFiringControl.Step sets buffered when the first arm sees that edge. Verify the integrated Buffered value and eventual second shot on a single press followed by a hold.
- A second difference concerns +$B7. With $1FB2 bit 7 the ROM stores 2 and includes it in the phase 4 exit test. X3HyperChargeControl.Step accepts only two stocks. PlayerX3HyperCharge starts those two at 2 while SnesBusterChargeControl.Restore admits SaberStored values 0, 1 and 128. Check the optional saber path separately. The fixture does not establish its reachability.
- The local x3-hyper-charge.csv fixture has 1,687 captured rows. At step 27 the hold case has action 0, second stock 2 and Hyper phase 4. The full case with a second Shot at step 22 has action $4C, substate 0 and second stock 2 at step 27. This compares existing records only. No fresh replay or game execution was performed.
- The ground release paths can reach dispatch in the same update unless another service replaces the action. External control overrides, the full air callback, script timing, the sensor services and all equipment combinations are outside this review. Indexed ROM values assume DBR $06.

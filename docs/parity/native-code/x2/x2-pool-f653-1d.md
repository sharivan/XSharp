# X2 — Type 1 $1D and the CF-0 completion signal

The X2 USA placement tuples contain no direct type 1 ID $1D. A verified chain starts with the Gigantic Mechaniloid CF-0 event at stage 00 ordinal 72, type 3 ID $0E, argument 0, X=7296 and Y=864. Its second successful subordinate allocation supplies role $0A, whose initialization in turn requests one $20-byte type 1 slot for $1D. That slot points to the role, one link away from the primary. While waiting it copies integer position from the role without stepping its own animation. A nonzero $1F5C changes the next update to a stationary sequence that still mirrors the role attribute. Bit 7 of the current control byte causes the slot to post $1F5C=2 and change the role's +$12 from its initial 6 to 4. The animation step and camera test still run on this update. The next admission clears local state. Primary action $16 accepts exactly 2 and starts a two-count interval. This is static control-flow evidence. No proof of all successful allocations or a live timing trace is implied.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 1 direct page | +$00 | 1 | Activity byte set to one by the role. The restricted pass tests bit 7. | `07:A1F4`, `80:D039`, `00:DB5E` |
| Type 1 direct page | +$01 | 1 | Even phase offset. Zero initializes, two updates, four retires. | `02:E309`, `02:E316`, `02:E36E`, `00:DB5E` |
| Type 1 direct page | +$02 | 1 | Action offset. Zero follows. Two consumes control flags without updating position. | `02:E331`, `02:E355`, `00:DB60` |
| Type 1 direct page | +$05 | 2 | Integer X copied at creation and on each action zero visit. | `08:E2D6`, `02:E345` |
| Type 1 direct page | +$08 | 2 | Integer Y copied from the role after its adjustment. | `08:E2DB`, `02:E34A` |
| Type 1 direct page | +$0A | 1 | ID $1D in the $F653 family. | `07:A1F9`, `80:D018` |
| Type 1 direct page | +$0C | 2 | Low WRAM address of the role, stored directly from its direct page. No lifetime check here. | `07:A204`, `02:E328`, `02:E340`, `02:E377` |
| Type 1 direct page | +$0E | 1 | Presentation byte. The wide gate can update this after both actions. | `80:D016`, `02:E336`, `00:DB62` |
| Type 1 direct page | +$0F | 1 | Current animation flags. Bit 6 permits the optional request. Bit 7 commits completion. | `02:E358`, `02:E368`, `02:E380` |
| Type 1 direct page | +$11 | 1 | Mirror of the linked attribute during both actions. | `02:E32A`, `02:E32D` |
| Type 1 direct page | +$12 | 1 | Byte set to four during initialization and consumed by the common presentation path. | `02:E31A`, `02:E336` |
| Type 1 direct page | +$16 | 1 | Sheet index $0A for the initial selector 1. | `02:E31E`, `02:E322` |
| Type 1 direct page | +$18 | 1 | Inherited from the freshly zeroed role field. | `07:9F8B`, `07:A1FC`, `07:A1FE` |
| Linked type 3 role | +$0B | 1 | Even role offset, $0A on the second successful iteration. | `07:9408`, `07:9329` |
| Linked type 3 role | +$0C | 2 | Distinct raw address of its own primary slot. | `07:9418` |
| Linked type 3 role | +$12 | 1 | Starts at six. Companion completion writes four through the link. | `07:9F81`, `02:E37B` |
| Primary type 3 record | +$02 | 1 | Action byte used directly as a word offset. New actions also clear adjacent substate. | `07:9457`, `07:A2D3`, `07:A2D5` |
| Primary type 3 record | +$33 | 1 | Countdown seeded to two after acknowledgment. | `07:9487` |
| Low WRAM | $1F53 | 1 | Role acknowledgments. The traced command requires mask $0C. | `07:9AF0`, `07:9C17`, `07:9556` |
| Low WRAM | $1F5C | 1 | Primary publishes one. The child accepts any nonzero start, then publishes two for the exact primary test. | `07:9564`, `02:E34E`, `02:E372`, `07:947C` |
| Bank $00 | $1F39 | 1 | Additional nonzero condition on the bit 6 request only. | `02:E35C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F68D` | `68 F7` | `80` | `80:F768` | `80:D01C` | Type 1 word at $F653 + 2 * $1D. The same word is used by the restricted call at $80:D043. |
| `80:F769` | `09 E3 02` | encoded | `02:E309` | `80:F768` | Long operand of the type 1 bridge. |
| `02:E30E` | `14 E3` | `02` | `02:E314` | `02:E30B` | Offset 0 initializes. |
| `02:E310` | `26 E3` | `02` | `02:E326` | `02:E30B` | Offset 2 mirrors and runs the selected action. |
| `02:E312` | `85 E3` | `02` | `02:E385` | `02:E30B` | Offset 4 retires locally. |
| `02:E33A` | `3E E3` | `02` | `02:E33E` | `02:E333` | Action 0 copies position and samples the command. |
| `02:E33C` | `58 E3` | `02` | `02:E358` | `02:E333` | Action 2 steps without copying position. |
| `02:E323` | `90 C6 08` | encoded | `08:C690` | `02:E322` | Selector setup, tail return to the bridge. |
| `02:E337` | `34 D8 00` | encoded | `00:D834` | `02:E336` | Wide camera clipping service. |
| `02:E381` | `73 C6 08` | encoded | `08:C673` | `02:E380` | Advance the current animation record. |
| `02:E386` | `5C DB 00` | encoded | `00:DB5C` | `02:E385` | Local retirement target. |
| `80:FBAA` | `A4 FC` | `80` | `80:FCA4` | `80:D225` | Type 3 $FB8E + 2 * $0E. |
| `80:FCA5` | `29 93 07` | encoded | `07:9329` | `80:FCA4` | Long control transfer to CF-0. |
| `07:A1EF` | `97 DA 00` | encoded | `00:DA97` | `07:A1EE` | Type 1 allocator. |
| `07:A208` | `D4 E2 08` | encoded | `08:E2D4` | `07:A207` | Word-coordinate copy from role to companion. |
| `07:93F9` | `E5 DA 00` | encoded | `00:DAE5` | `07:93F8` | Type 3 allocator. |
| `07:941C` | `D4 E2 08` | encoded | `08:E2D4` | `07:941B` | Word-coordinate copy from primary to role. |
| `07:932E` | `3C 93` | `07` | `07:933C` | `07:932B` | Role zero is the primary. |
| `07:9338` | `47 9F` | `07` | `07:9F47` | `07:932B` | Role $0A creates the type 1 companion. |
| `07:9349` | `EA 93` | `07` | `07:93EA` | `07:933E` | Phase 8 builds the roles. |
| `07:934B` | `46 94` | `07` | `07:9446` | `07:933E` | Phase $0A can dispatch a primary action. |
| `07:9F4C` | `52 9F` | `07` | `07:9F52` | `07:9F49` | Role phase zero. |
| `07:9F4E` | `A0 9F` | `07` | `07:9FA0` | `07:9F49` | Role phase 2. |
| `07:9F50` | `21 A1` | `07` | `07:A121` | `07:9F49` | Role phase 4. |
| `07:9F94` | `EE A1` | `07` | `07:A1EE` | `07:9F93` | Near type 1 constructor. |
| `07:9462` | `E5 94` | `07` | `07:94E5` | `07:9459` | Primary action 2. |
| `07:94EE` | `51 95` | `07` | `07:9551` | `07:94E7` | Substate 4 of action 2. |
| `07:9476` | `78 94` | `07` | `07:9478` | `07:9459` | Primary action $16 waits for 2. |
| `07:956A` | `D3 A2` | `07` | `07:A2D3` | `07:9569` | Reset primary action and substate. |
| `07:94EA` | `F0 94` | `07` | `07:94F0` | `07:94E7` | Substate zero resets the mask. |
| `07:94EC` | `03 95` | `07` | `07:9503` | `07:94E7` | Substate two executes the bit 2 check at $07:9517. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D00E

Ordinary type 1 dispatch from the $80 LoROM mirror.

```asm
; Source    M   X   Instruction       Interpretation
80:D00E  16   8   SEP #$30          ; Select byte registers for this record. The loop starts at $1818 and advances by $20 to below $1D18.
80:D010   8   8   LDA $00
80:D012   8   8   BEQ $80:D01F      ; Skip a zero activity byte.
80:D014   8   8   LDA #$80
80:D016   8   8   TRB $0E           ; Clear the old presentation bit before dispatch.
80:D018   8   8   LDA $0A
80:D01A   8   8   ASL A
80:D01B   8   8   TAX
80:D01C   8   8   JSR ($F653,X)     ; Use twice the byte ID as a word offset into $F653.
```

### 80:D033

Restricted pass on the same forty slots.

```asm
; Source    M   X   Instruction       Interpretation
80:D033  16   8   SEP #$30          ; Reset both widths to eight for the current slot.
80:D035   8   8   LDA $00
80:D037   8   8   BEQ $80:D050      ; Skip a zero entry.
80:D039   8   8   BPL $80:D048      ; A positive entry bypasses controller execution. Only bit 7 admits the restricted call.
80:D03B   8   8   LDA #$80
80:D03D   8   8   TRB $0E
80:D03F   8   8   LDA $0A
80:D041   8   8   ASL A
80:D042   8   8   TAX
80:D043   8   8   JSR ($F653,X)     ; The restricted pass uses the same ID and program-bank word.
80:D046   8   8   BRA $80:D050      ; Rejoin the slot stride update.
```

### 80:F768

Type 1 ID $1D bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F768   8   8   JSL $02E309       ; Long call switches the program bank and retains the source direct page.
80:F76C   8   8   RTS               ; The near return consumes no width-dependent operand.
```

### 02:E309

Primary type 1 phase table.

```asm
; Source    M   X   Instruction       Interpretation
02:E309   8   8   LDX $01           ; Read the byte offset directly. The range 0, 2, 4 is established by local stores.
02:E30B   8   8   JMP ($E30E,X)     ; Bank $02 supplies the absolute jump words.
```

### 02:E314

Initialize one companion.

```asm
; Source    M   X   Instruction       Interpretation
02:E314   8   8   LDA #$02
02:E316   8   8   STA $01           ; Enter phase 2. This path relies on zero action at acquisition.
02:E318   8   8   LDA #$04
02:E31A   8   8   STA $12           ; Set the local +$12 parameter to four.
02:E31C   8   8   LDA #$0A
02:E31E   8   8   STA $16           ; Use the same sheet index as the linked role.
02:E320   8   8   LDA #$01
02:E322   8   8   JML $08C690       ; Tail-load selector 1. The first visit has no follow or presentation call.
```

### 02:E326

All active visits mirror the role before action dispatch.

```asm
; Source    M   X   Instruction       Interpretation
02:E326   8   8   REP #$10
02:E328   8  16   LDX $0C           ; Load the raw 16-bit linked address with A still eight bits.
02:E32A   8  16   LDA $0011,X       ; No test of the linked activity byte, ID or subtype precedes this read.
02:E32D   8  16   STA $11           ; Mirror one attribute byte independently of the position copies.
02:E32F   8  16   SEP #$10
02:E331   8   8   LDX $02
02:E333   8   8   JSR ($E33A,X)     ; The two byte offsets select near-returning actions.
02:E336   8   8   JML $00D834       ; Tail-test presentation even on the visit which schedules retirement.
```

### 02:E33E

Follow until the signal is nonzero.

```asm
; Source    M   X   Instruction       Interpretation
02:E33E   8   8   REP #$30
02:E340  16  16   LDX $0C
02:E342  16  16   LDA $0005,X       ; Read only the linked integer coordinates.
02:E345  16  16   STA $05
02:E347  16  16   LDA $0008,X
02:E34A  16  16   STA $08           ; The transition visit still copies both positions.
02:E34C  16  16   SEP #$30
02:E34E   8   8   LDA $1F5C         ; Read a single command byte after restoring byte widths.
02:E351   8   8   BEQ $02:E357      ; Zero holds indefinitely within this action. There is no local decrement.
02:E353   8   8   LDA #$02
02:E355   8   8   STA $02           ; Switch to action 2 for a later update. No animation step occurs here.
02:E357   8   8   RTS
```

### 02:E358

Consume the current control flags before advancing.

```asm
; Source    M   X   Instruction       Interpretation
02:E358   8   8   BIT $0F           ; BIT sends bit 6 of +$0F to V.
02:E35A   8   8   BVC $02:E368
02:E35C   8   8   LDA $001F39       ; A bit 6 request also needs a nonzero byte at explicit bank $00.
02:E360   8   8   BEQ $02:E368
02:E362   8   8   LDA #$74
02:E364   8   8   JSL $00851E       ; Issue request $74. The helper saves and restores status.
02:E368   8   8   LDA $0F           ; Reload current flags after the optional call. The two tests can both succeed.
02:E36A   8   8   BPL $02:E380      ; A clear high bit skips the completion writes only.
02:E36C   8   8   LDA #$04
02:E36E   8   8   STA $01           ; Schedule phase 4. Leave the slot active through the rest of this visit.
02:E370   8   8   LDA #$02
02:E372   8   8   STA $1F5C         ; Publish the exact byte required by CF-0 action $16.
02:E375   8   8   REP #$10
02:E377   8  16   LDX $0C
02:E379   8  16   LDA #$04
02:E37B   8  16   STA $0012,X       ; Write four into +$12 of the linked type 3 role, using a wide index and byte A.
02:E37E   8  16   SEP #$10
02:E380   8   8   JSL $08C673       ; Step even on completion. The flags loaded by this helper were not tested above.
02:E384   8   8   RTS               ; Return to the camera tail at $02:E336.
```

### 02:E385

Retire on a separate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
02:E385   8   8   JML $00DB5C       ; Use the local clear, bypassing event back-reference processing.
```

### 00:DB5C

Local clear reached with byte registers.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20
00:DB5E  16   8   STZ $00           ; Clear the activity and phase word.
00:DB60  16   8   STZ $02           ; Clear action and its neighbor.
00:DB62  16   8   STZ $0E           ; Clear presentation and flags. The raw +$0C pointer storage survives.
00:DB64  16   8   SEP #$20
00:DB66   8   8   RTL               ; Return M8/X8 to the bridge.
```

### 80:D221

Separate type 3 directory for the spawning chain.

```asm
; Source    M   X   Instruction       Interpretation
80:D221   8   8   LDA $0A           ; Use type 3 object ID $0E, independent of the type 1 ID.
80:D223   8   8   ASL A
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; Program bank $80 supplies the directory and near target.
```

### 80:FCA4

Type 3 ID $0E veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:FCA4   8   8   JSL $079329       ; This entry is shared by the primary and its role slots.
80:FCA8   8   8   RTS               ; Near return to the type 3 caller.
```

### 07:9329

Type 3 subtype selection.

```asm
; Source    M   X   Instruction       Interpretation
07:9329   8   8   LDX $0B           ; The event uses role zero. Primary-generated records use even offsets.
07:932B   8   8   JMP ($932E,X)     ; The immediate owner of the type 1 slot is role $0A.
```

### 07:933C

CF-0 primary phase selection.

```asm
; Source    M   X   Instruction       Interpretation
07:933C   8   8   LDX $01           ; The primary keeps its phase in +$01.
07:933E   8   8   JMP ($9341,X)     ; Trace creation at offset 8 and the next phase at $0A.
```

### 07:93EA

Generate the type 3 roles and enter active phase.

```asm
; Source    M   X   Instruction       Interpretation
07:93EA   8   8   LDA #$0A
07:93EC   8   8   STA $01           ; Set the primary phase to $0A before any allocation.
07:93EE   8   8   LDA #$02
07:93F0   8   8   JSR $A2D3         ; Select action 2 and clear its substate.
07:93F3   8   8   REP #$10
07:93F5   8  16   LDY #$0006        ; Six attempts at most, descending from Y=6.
07:93F8   8  16   JSL $00DAE5       ; First free word in $0D18 to below $10D8, stride $40. Returns M8/X16 and preserves Y.
07:93FC   8  16   BNE $07:9424      ; On exhaustion abandon remaining requests and join normal setup.
07:93FE   8  16   INC $0000,X
07:9401   8  16   LDA #$0E
07:9403   8  16   STA $000A,X
07:9406   8  16   TYA
07:9407   8  16   ASL A
07:9408   8  16   STA $000B,X       ; Twice Y gives $0C, $0A, $08, $06, $04, $02. Role $0A requires two successes.
07:940B   8  16   LDA $18
07:940D   8  16   STA $0018,X
07:9410   8  16   LDA $11
07:9412   8  16   STA $0011,X
07:9415   8  16   REP #$20
07:9417  16  16   TDC
07:9418  16  16   STA $000C,X       ; The type 3 role receives the primary DP address.
07:941B  16  16   JSL $08E2D4       ; Copy integer coordinates without changing Y.
07:941F  16  16   SEP #$20
07:9421   8  16   DEY
07:9422   8  16   BNE $07:93F8      ; Only successful allocations decrement the loop count.
07:9424   8  16   SEP #$10          ; Both exits return to byte index mode.
07:9426   8   8   STZ $1F5B         ; Clear $1F5B and $1F5A here. Neither store touches $1F5C.
07:9429   8   8   STZ $1F5A
07:942C   8   8   LDA #$02
07:942E   8   8   TSB $00C1
07:9431   8   8   STZ $1A
07:9433   8   8   STZ $1B
07:9435   8   8   STZ $36
07:9437   8   8   STZ $26
07:9439   8   8   LDA #$40
07:943B   8   8   STA $1E
07:943D   8   8   STZ $27
07:943F   8   8   STZ $30
07:9441   8   8   LDA #$01
07:9443   8   8   STA $0E
07:9445   8   8   RTL
```

### 07:9F47

Role $0A phase selection.

```asm
; Source    M   X   Instruction       Interpretation
07:9F47   8   8   LDX $01           ; A fresh role reaches offset zero.
07:9F49   8   8   JMP ($9F4C,X)     ; Only initialization is needed for the child constructor.
```

### 07:9F52

Role $0A setup and its nested type 1 request.

```asm
; Source    M   X   Instruction       Interpretation
07:9F52   8   8   JSL $00DA22       ; The generic initializer sets role phase 2 and returns in byte mode.
07:9F56   8   8   REP #$21          ; Clear carry while selecting word A.
07:9F58  16   8   LDA $08
07:9F5A  16   8   ADC #$FF99        ; Subtract 103 from the inherited integer Y modulo 65536.
07:9F5D  16   8   STA $08
07:9F5F  16   8   LDA #$A3B0
07:9F62  16   8   STA $31
07:9F64  16   8   LDA #$C2BA
07:9F67  16   8   STA $20
07:9F69  16   8   SEP #$20
07:9F6B   8   8   LDA #$03
07:9F6D   8   8   STA $28
07:9F6F   8   8   STZ $36
07:9F71   8   8   STZ $35
07:9F73   8   8   LDA #$20
07:9F75   8   8   STA $27
07:9F77   8   8   LDA #$02
07:9F79   8   8   STA $26
07:9F7B   8   8   LDA #$06
07:9F7D   8   8   STA $10
07:9F7F   8   8   LDA #$06
07:9F81   8   8   STA $12           ; Initialize role +$12 to six before asking for the companion.
07:9F83   8   8   LDA #$01
07:9F85   8   8   TRB $11
07:9F87   8   8   LDA $11
07:9F89   8   8   STA $34           ; Remember the role attribute after clearing its low bit.
07:9F8B   8   8   STZ $18           ; The following constructor copies this zero byte.
07:9F8D   8   8   STZ $33
07:9F8F   8   8   STZ $35
07:9F91   8   8   STZ $37
07:9F93   8   8   JSR $A1EE         ; Attempt a type 1 allocation once in the initialization path.
07:9F96   8   8   LDA #$0A          ; Resume here after success or exhaustion, in byte mode.
07:9F98   8   8   STA $16
07:9F9A   8   8   LDA #$00
07:9F9C   8   8   JML $08C690       ; Role uses sheet $0A selector zero.
```

### 07:A1EE

Nested type 1 slot request.

```asm
; Source    M   X   Instruction       Interpretation
07:A1EE   8   8   JSL $00DA97       ; The allocator returns byte A and word indices on both exits.
```

### 07:A1F2

Seed the companion and restore widths on either exit.

```asm
; Source    M   X   Instruction       Interpretation
07:A1F2   8  16   BNE $07:A20B      ; Nonzero skips every write into the requested slot.
07:A1F4   8  16   INC $0000,X       ; Increment a free slot byte to one.
07:A1F7   8  16   LDA #$1D
07:A1F9   8  16   STA $000A,X       ; Write $1D, the type 1 ID.
07:A1FC   8  16   LDA $18
07:A1FE   8  16   STA $0018,X       ; Inherit role +$18.
07:A201   8  16   REP #$20
07:A203  16  16   TDC               ; D is the current role address, independent of its own +$0C.
07:A204  16  16   STA $000C,X       ; Store this address in the new companion.
07:A207  16  16   JSL $08E2D4       ; Copy role X and adjusted Y as words.
07:A20B  16  16   SEP #$30          ; Restore M8/X8, including on failed allocation.
07:A20D   8   8   RTS
```

### 08:E2D4

Shared coordinate copy contract.

```asm
; Source    M   X   Instruction       Interpretation
08:E2D4  16  16   LDA $05
08:E2D6  16  16   STA $0005,X       ; X indexes the new record and D identifies the source.
08:E2D9  16  16   LDA $08
08:E2DB  16  16   STA $0008,X       ; Only the integer words are copied. No fraction or mode change.
08:E2DE  16  16   RTL
```

### 07:9446

Primary active gate.

```asm
; Source    M   X   Instruction       Interpretation
07:9446   8   8   LDA $1F5A
07:9449   8   8   BEQ $07:9457      ; A zero $1F5A allows action dispatch. Nonzero selects phase $0C instead.
07:944B   8   8   LDA #$0C
07:944D   8   8   STA $01
07:944F   8   8   STZ $02           ; Clear action and substate together on the alternate route.
07:9451   8   8   STZ $03
07:9453   8   8   STA $1F4F
07:9456   8   8   RTL
```

### 07:9457

Primary action table.

```asm
; Source    M   X   Instruction       Interpretation
07:9457   8   8   LDX $02
07:9459   8   8   JSR ($9460,X)     ; Trace the initial action 2 and the signaling action $16.
07:945C   8   8   JML $00E26D       ; The near action returns here.
```

### 07:94E5

Action 2 selects the current substate.

```asm
; Source    M   X   Instruction       Interpretation
07:94E5   8   8   LDX $03
07:94E7   8   8   JMP ($94EA,X)     ; Offset 4 enters the two-bit check.
```

### 07:9AEB

One source of the required bits.

```asm
; Source    M   X   Instruction       Interpretation
07:9AEB   8   8   STZ $1F56
07:9AEE   8   8   LDA #$04
07:9AF0   8   8   TSB $1F53         ; Set bit 2 of $1F53 while preserving the others.
07:9AF3   8   8   RTS
```

### 07:9C12

Second source of the required bits.

```asm
; Source    M   X   Instruction       Interpretation
07:9C12   8   8   STZ $1F57
07:9C15   8   8   LDA #$08
07:9C17   8   8   TSB $1F53         ; Set bit 3 of $1F53 while preserving the others.
07:9C1A   8   8   RTS
```

### 07:9551

Signal the type 1 companion only from the zero state.

```asm
; Source    M   X   Instruction       Interpretation
07:9551   8   8   LDA #$83
07:9553   8   8   TSB $1F5B         ; Update $1F5B independently.
07:9556   8   8   LDA $1F53
07:9559   8   8   AND #$0C
07:955B   8   8   CMP #$0C          ; Require both bits 2 and 3, ignoring all other bits.
07:955D   8   8   BNE $07:956F      ; Missing bits skip the request.
07:955F   8   8   LDA $1F5C
07:9562   8   8   BNE $07:956C      ; An existing nonzero value bypasses the increment.
07:9564   8   8   INC $1F5C         ; Zero becomes one, enough for the companion to switch action.
07:9567   8   8   LDA #$16
07:9569   8   8   JMP $A2D3         ; Select action $16 with substate zero through a near tail transfer.
```

### 07:A2D3

Primary action reset.

```asm
; Source    M   X   Instruction       Interpretation
07:A2D3   8   8   STA $02           ; Store the action offset supplied by A.
07:A2D5   8   8   STZ $03           ; Force substate zero.
07:A2D7   8   8   RTS
```

### 07:9478

Action $16 checks the exact completion value.

```asm
; Source    M   X   Instruction       Interpretation
07:9478   8   8   LDX $03
07:947A   8   8   BNE $07:9492      ; After admission, later visits enter the countdown path.
07:947C   8   8   LDA $1F5C
07:947F   8   8   CMP #$02          ; Only two releases this wait.
07:9481   8   8   BNE $07:9491      ; Any other value returns without progress.
07:9483   8   8   INC $03           ; Admit once.
07:9485   8   8   LDA #$02
07:9487   8   8   STA $33           ; Seed the two-count interval.
07:9489   8   8   REP #$20
07:948B  16   8   TDC
07:948C  16   8   STA $1F1F         ; Store primary D as a word.
07:948F  16   8   SEP #$20
07:9491   8   8   RTS
```

### 00:DA97

Type 1 allocation from role initialization.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8   8   REP #$30
00:DA99  16  16   LDX #$1818
00:DA9C  16  16   LDA $0000,X       ; Check both activity and phase as a word. A zero activity byte alone does not suffice.
00:DA9F  16  16   BEQ $00:DAFF      ; A free word branches to the common success return.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020        ; Advance by $20.
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18        ; Exclude $1D18.
00:DAAA  16  16   BCC $00:DA9C
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01          ; Exhaustion returns A=1 with wide indices.
00:DAB0   8  16   RTL
```

### 00:DAFF

Success return shared by both allocation services.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set the Z and M flags. X stays wide.
00:DB01   8  16   RTL
```

### 07:94F0

Initialize action 2.

```asm
; Source    M   X   Instruction       Interpretation
07:94F0   8   8   LDA #$02
07:94F2   8   8   STA $03           ; Enter substate 2.
07:94F4   8   8   STZ $1F53         ; Start a fresh acknowledgment mask.
07:94F7   8   8   LDA #$80
07:94F9   8   8   TRB $1F5B
07:94FC   8   8   REP #$20
07:94FE  16   8   STZ $1C
07:9500  16   8   SEP #$20
07:9502   8   8   RTS
```

### 07:9515

Advance the substate and send the paired commands.

```asm
; Source    M   X   Instruction       Interpretation
07:9515   8   8   LDA $2B
07:9517   8   8   BIT #$04
07:9519   8   8   BEQ $07:9550      ; No bit 2 means no transition this visit.
07:951B   8   8   LDA #$04
07:951D   8   8   STA $03           ; The next action 2 dispatch reaches offset 4.
07:951F   8   8   LDA #$25
07:9521   8   8   JSL $00851E
07:9525   8   8   LDA #$48
07:9527   8   8   JSL $08DFA9
07:952B   8   8   LDA #$82
07:952D   8   8   STA $1F57         ; Send $82 to the role clearing $1F57.
07:9530   8   8   STA $1F56         ; And to the one clearing $1F56.
```

## Sources

- `docs/bosses/X2.md`
- `XSharp.Enemies.X2/X2ActorDispatcher.cs`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-service-00d834.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`

## Open questions

- Other CF-0 roles, later boss actions and alternative writers of $1F5C are outside this trace. A missing type 1 slot bypasses this writer. The trace does not establish a permanent wait.
- The active path trusts the raw linked address. Slot lifetime, reuse, live frame count, and execution under interruption remain untested. The meaning of +$12 beyond the observed constants is unresolved.

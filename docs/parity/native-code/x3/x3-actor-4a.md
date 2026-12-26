# X3 — Volt Kurageil port selection and return flight

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. The one type 3 event $4A is stage $0B record 87 at $3C:F851 with parameter zero at (4384,384). Module.cs registers this stage and parameter. The alternate Doppler II stream has no such row. The core requests five more $4A actors for independently scheduled ports. They share a selected-role byte and mirrored core coordinates. Each successful projectile $1A request links back to the firing port. The lower shot reverses after contact and counts back the outbound steps, then travels for forty updates. At $08:CE50 the stored Y velocity is signed -64 subpixels. The subtractive integrator at $02:D7A9 makes this +64 world Y per update, or ten pixels down. KurageilShotControl.Advance adds -64 to world Y and VoltKurageilTests expects ten pixels up. The two endpoints differ by 20 pixels for uninterrupted travel. This is a static arithmetic comparison.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Event $4A direct page | +$01 | 1 | Major mode displacement. Zero initializes, two runs and four finalizes. | `3C:B5FD`, `3C:B7A0`, `3C:B971` |
| Event $4A direct page | +$02 | 1 | Initializer displacement. Generated ports receive 2 * (role + 2) for roles one through five. | `3C:B60F`, `3C:BC53`, `3C:BC83` |
| Event $4A direct page | +$03 | 1 | Nested phase displacement into the introduction or port-specific word tables. | `3C:B6F4`, `3C:B9D1`, `3C:BA81`, `3C:BB42` |
| Event $4A direct page | +$0B | 1 | Core zero, upper left and right one and two, bottom three, lower left and right four and five. | `3C:BC4C`, `3C:BC7C`, `3C:B8FD`, `3C:BC20` |
| Event $4A direct page | +$27 | 1 | Low seven bits count the filling meter. Incremented values are stored with bit seven set. | `3C:B66A`, `3C:B77C`, `3C:B787` |
| Event $4A direct page | +$39 | 1 | Per-record countdown. The core loads 30 then 112. Each port has its own independent delays. | `3C:B771`, `3C:B7A8`, `3C:B98A`, `3C:B99B`, `3C:BA18`, `3C:BA32`, `3C:BAD7` |
| Event $4A direct page | +$3A | 1 | Bottom missile index descending from five through zero, consumed on each launch attempt. | `3C:B9FA`, `3C:BA34`, `3C:BCDC` |
| Event $4A direct page | +$3B | 1 | Introduction readiness bit, later reused as a byte offset into the defeat table. | `3C:BEA4`, `3C:BBC0`, `3C:BBD7`, `3C:BC0E` |
| Event $4A direct page | +$3E | 2 | Parent slot offset in mirrored low WRAM for each dynamically created attachment. | `3C:BC59`, `3C:BC89`, `3C:B8ED` |
| Shared WRAM bank $7F | +$CD90 | 1 | Selected port role. Zero permits tracking. Clear on close to resume the preloaded delay. | `3C:B6E2`, `3C:B984`, `3C:B9BA`, `3C:BA72`, `3C:BB2C`, `3C:BBA7` |
| Shared WRAM bank $7F | +$CD91 | 1 | Aim shared by the spiral group. Each projectile also receives its own rotation seed. | `3C:BAC2` |
| Shared WRAM bank $7F | +$CD92 | 4 | Integer X and Y words mirrored from the core for port attachment. | `3C:B685`, `3C:B692`, `3C:BE23`, `3C:BE31`, `3C:BE3B` |
| Shared WRAM bank $7F | +$CD96 | 1 | Return latch read by the lower ports. Set on terminal countdown expiry and cleared on a successful lower launch. | `3C:BB97`, `3C:BDAC`, `08:CE66` |
| Bank $06 | +$C962 | 20 | Roles one through five address $C95E plus four times role. Signed pairs are (-37,-19), (37,-19), (0,74), (-32,28), (32,28). | `3C:BE36`, `3C:BE40` |
| Bank $06 | +$C976 | 8 | Two records of stride four. Lower launch reads just the leading X words -60 and +62. | `3C:BD88`, `3C:BD95` |
| Projectile $1A direct page | +$0B | 1 | Subtype displacement zero for homing, two for spiral or four for the returning shot. | `3C:BCD7`, `3C:BD15`, `3C:BD73`, `08:CC21` |
| Projectile $1A direct page | +$1A | 2 | Horizontal speed in signed subpixels per update. Terminal magnitude 192. | `08:CE17`, `08:CE4E`, `02:D793` |
| Projectile $1A direct page | +$1C | 2 | Vertical speed in signed subpixels per update, positive upward. Terminal $FFC0 moves down in world coordinates. | `08:CE1F`, `08:CE53`, `02:D7A9` |
| Projectile $1A direct page | +$35 | 1 | Terminal countdown starts at 40 and decrements after each movement. | `08:CE3C`, `08:CE58` |
| Projectile $1A direct page | +$36 | 2 | Word counter of outbound updates including the impact step. Reverse travel consumes the same number. | `08:CCB2`, `08:CE23`, `08:CE2A` |
| Projectile $1A direct page | +$3E | 2 | Firing port address, checked for activity and major mode four before motion. | `3C:BCEC`, `3C:BD4F`, `3C:BDA5`, `08:CCE4` |
| Bank $06 | +$C97F | 5 | Cleanup selectors indexed by roles one through five relative to $C97E, used only if the retired role was selected. | `3C:BEA9`, `3C:B911`, `3C:B913` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FAC3` | `79 FC` | `80` | `80:FC79` | `80:DD24` | Type 3 selector $4A at $FA2F + $94. |
| `80:F90C` | `BB F9` | `80` | `80:F9BB` | `80:DCBD` | Projectile $1A at $F8D8 + $34. |
| `3C:B603` | `0F B6` | `3C` | `3C:B60F` | `3C:B5FF` | Major offset $00 selects initialization. |
| `3C:B605` | `E7 B8` | `3C` | `3C:B8E7` | `3C:B5FF` | Major offset $02 selects active processing. |
| `3C:B607` | `BB BB` | `3C` | `3C:BBBB` | `3C:B5FF` | Major offset $04 selects defeat. |
| `3C:B609` | `AB B8` | `3C` | `3C:B8AB` | `3C:B5FF` | Major offset $06 selects alternate timer. |
| `3C:B60B` | `B8 B8` | `3C` | `3C:B8B8` | `3C:B5FF` | Major offset $08 selects resume. |
| `3C:B60D` | `BE B8` | `3C` | `3C:B8BE` | `3C:B5FF` | Major offset $0A selects status handling. |
| `3C:B615` | `25 B6` | `3C` | `3C:B625` | `3C:B611` | Setup offset $00 selects core preparation. |
| `3C:B617` | `5E B6` | `3C` | `3C:B65E` | `3C:B611` | Setup offset $02 selects polling. |
| `3C:B619` | `F1 B6` | `3C` | `3C:B6F1` | `3C:B611` | Setup offset $04 selects introduction. |
| `3C:B61B` | `B5 B7` | `3C` | `3C:B7B5` | `3C:B611` | Setup offset $06 selects upper left. |
| `3C:B61D` | `E7 B7` | `3C` | `3C:B7E7` | `3C:B611` | Setup offset $08 selects upper right. |
| `3C:B61F` | `1B B8` | `3C` | `3C:B81B` | `3C:B611` | Setup offset $0A selects bottom. |
| `3C:B621` | `4D B8` | `3C` | `3C:B84D` | `3C:B611` | Setup offset $0C selects lower left. |
| `3C:B623` | `7B B8` | `3C` | `3C:B87B` | `3C:B611` | Setup offset $0E selects lower right. |
| `3C:B702` | `08 B7` | `3C` | `3C:B708` | `3C:B6F6` | Introduction offset $00 selects approach. |
| `3C:B704` | `5B B7` | `3C` | `3C:B75B` | `3C:B6F6` | Introduction offset $02 selects polling. |
| `3C:B706` | `74 B7` | `3C` | `3C:B774` | `3C:B6F6` | Introduction offset $04 selects meter. |
| `3C:B921` | `2D B9` | `3C` | `3C:B92D` | `3C:B901` | Role offset $00 selects core. |
| `3C:B923` | `81 BA` | `3C` | `3C:BA81` | `3C:B901` | Role offset $02 selects upper left. |
| `3C:B925` | `81 BA` | `3C` | `3C:BA81` | `3C:B901` | Role offset $04 selects upper right. |
| `3C:B927` | `D1 B9` | `3C` | `3C:B9D1` | `3C:B901` | Role offset $06 selects bottom. |
| `3C:B929` | `42 BB` | `3C` | `3C:BB42` | `3C:B901` | Role offset $08 selects lower left. |
| `3C:B92B` | `42 BB` | `3C` | `3C:BB42` | `3C:B901` | Role offset $0A selects lower right. |
| `3C:B9DE` | `E8 B9` | `3C` | `3C:B9E8` | `3C:B9D3` | Bottom offset $00 selects idle. |
| `3C:B9E0` | `08 BA` | `3C` | `3C:BA08` | `3C:B9D3` | Bottom offset $02 selects open. |
| `3C:B9E2` | `23 BA` | `3C` | `3C:BA23` | `3C:B9D3` | Bottom offset $04 selects fire. |
| `3C:B9E4` | `4A BA` | `3C` | `3C:BA4A` | `3C:B9D3` | Bottom offset $06 selects cooldown. |
| `3C:B9E6` | `5D BA` | `3C` | `3C:BA5D` | `3C:B9D3` | Bottom offset $08 selects close. |
| `3C:BA8A` | `96 BA` | `3C` | `3C:BA96` | `3C:BA83` | Upper offset $00 selects idle. |
| `3C:BA8C` | `BA BA` | `3C` | `3C:BABA` | `3C:BA83` | Upper offset $02 selects fire. |
| `3C:BA8E` | `F2 BA` | `3C` | `3C:BAF2` | `3C:BA83` | Upper offset $04 selects first delay. |
| `3C:BA90` | `03 BB` | `3C` | `3C:BB03` | `3C:BA83` | Upper offset $06 selects second delay. |
| `3C:BA92` | `16 BB` | `3C` | `3C:BB16` | `3C:BA83` | Upper offset $08 selects close. |
| `3C:BA94` | `39 BB` | `3C` | `3C:BB39` | `3C:BA83` | Upper offset $0A selects hold. |
| `3C:BB4B` | `53 BB` | `3C` | `3C:BB53` | `3C:BB44` | Lower offset $00 selects idle. |
| `3C:BB4D` | `78 BB` | `3C` | `3C:BB78` | `3C:BB44` | Lower offset $02 selects launch. |
| `3C:BB4F` | `97 BB` | `3C` | `3C:BB97` | `3C:BB44` | Lower offset $04 selects wait. |
| `3C:BB51` | `B2 BB` | `3C` | `3C:BBB2` | `3C:BB44` | Lower offset $06 selects hold. |
| `3C:BBC4` | `CA BB` | `3C` | `3C:BBCA` | `3C:BBC0` | Defeat offset $00 selects start. |
| `3C:BBC6` | `FC BB` | `3C` | `3C:BBFC` | `3C:BBC0` | Defeat offset $02 selects delay. |
| `3C:BBC8` | `20 BC` | `3C` | `3C:BC20` | `3C:BBC0` | Defeat offset $04 selects release. |
| `08:CC07` | `13 CC` | `08` | `08:CC13` | `08:CC03` | Projectile offset $00 selects initialization. |
| `08:CC09` | `E2 CC` | `08` | `08:CCE2` | `08:CC03` | Projectile offset $02 selects active processing. |
| `08:CC0B` | `0D CD` | `08` | `08:CD0D` | `08:CC03` | Projectile offset $04 selects release. |
| `08:CC27` | `2D CC` | `08` | `08:CC2D` | `08:CC23` | Shot type offset $00 selects homing. |
| `08:CC29` | `63 CC` | `08` | `08:CC63` | `08:CC23` | Shot type offset $02 selects spiral. |
| `08:CC2B` | `87 CC` | `08` | `08:CC87` | `08:CC23` | Shot type offset $04 selects returning. |
| `08:CD07` | `1A CD` | `08` | `08:CD1A` | `08:CCFA` | Shot action offset $00 selects homing. |
| `08:CD09` | `7D CD` | `08` | `08:CD7D` | `08:CCFA` | Shot action offset $02 selects spiral. |
| `08:CD0B` | `E1 CD` | `08` | `08:CDE1` | `08:CCFA` | Shot action offset $04 selects returning. |
| `08:CDFD` | `03 CE` | `08` | `08:CE03` | `08:CDE7` | Return offset $00 selects outbound. |
| `08:CDFF` | `28 CE` | `08` | `08:CE28` | `08:CDE7` | Return offset $02 selects reverse. |
| `08:CE01` | `58 CE` | `08` | `08:CE58` | `08:CDE7` | Return offset $04 selects terminal drift. |
| `80:FC7A` | `FD B5 3C` | encoded | `3C:B5FD` | `80:FC79` | Long call to the $4A handler followed by the return to the slot sweep. |
| `3C:B72E` | `31 BC` | `3C` | `3C:BC31` | `3C:B72D` | Try role one with Y = 1. |
| `3C:B733` | `31 BC` | `3C` | `3C:BC31` | `3C:B732` | Role two uses the same reservation code. |
| `3C:B738` | `31 BC` | `3C` | `3C:BC31` | `3C:B737` | Role three is the bottom launcher. |
| `3C:B73D` | `61 BC` | `3C` | `3C:BC61` | `3C:B73C` | Role four uses the second allocation helper. |
| `3C:B742` | `61 BC` | `3C` | `3C:BC61` | `3C:B741` | Role five uses that helper too. |
| `3C:BC32` | `A7 D8 02` | encoded | `02:D8A7` | `3C:BC31` | Use the 15-record enemy pool at $0D18 with stride $40. The allocator returns A8, X16 and Z set on success. |
| `3C:BC62` | `A7 D8 02` | encoded | `02:D8A7` | `3C:BC61` | Use the 15-record enemy pool at $0D18 with stride $40. The allocator returns A8, X16 and Z set on success. |
| `3C:B98F` | `EF BD` | `3C` | `3C:BDEF` | `3C:B98E` | Track only on the remaining free updates. |
| `3C:B99E` | `91 BC` | `3C` | `3C:BC91` | `3C:B99D` | Classify the player relative to the core. |
| `3C:B9AD` | `B1 BD` | `3C` | `3C:BDB1` | `3C:B9AC` | Test the side. |
| `3C:B9C6` | `B1 BD` | `3C` | `3C:BDB1` | `3C:B9C5` | Test horizontal position. |
| `3C:BA28` | `B8 BC` | `3C` | `3C:BCB8` | `3C:BA27` | Request a missile even if earlier reservations failed. |
| `3C:BAC9` | `F4 BC` | `3C` | `3C:BCF4` | `3C:BAC8` | First independent launch. |
| `3C:BACE` | `F4 BC` | `3C` | `3C:BCF4` | `3C:BACD` | Second launch. |
| `3C:BAD3` | `F4 BC` | `3C` | `3C:BCF4` | `3C:BAD2` | Third launch. |
| `3C:BB81` | `57 BD` | `3C` | `3C:BD57` | `3C:BB80` | Exactly one attempts to launch the linked shot. |
| `3C:BCBB` | `DE D8 02` | encoded | `02:D8DE` | `3C:BCBA` | Search the eight projectile slots. |
| `3C:BCF7` | `DE D8 02` | encoded | `02:D8DE` | `3C:BCF6` | Search the projectile pool. |
| `3C:BD58` | `DE D8 02` | encoded | `02:D8DE` | `3C:BD57` | The projectile search returns byte A, word indices and Z set on success. |
| `80:F9BC` | `01 CC 08` | encoded | `08:CC01` | `80:F9BB` | Call the shared $1A projectile handler. |
| `08:CDE2` | `8E D7 02` | encoded | `02:D78E` | `08:CDE1` | Integrate signed velocity before checking terrain or countdown. |
| `3C:B914` | `A7 BE` | `3C` | `3C:BEA7` | `3C:B913` | Selected-port removal uses the role-indexed cleanup selector. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DCB3

Resolve projectile dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:DCB3   8   8   SEP #$20
80:DCB5   8   8   LDA #$80
80:DCB7   8   8   TRB $0E
80:DCB9   8   8   LDA $0A           ; Read ID $1A with byte registers.
80:DCBB   8   8   ASL A
80:DCBC   8   8   TAX
80:DCBD   8   8   JMP ($F8D8,X)     ; Use the word at $F8D8 plus $34.
```

### 80:DD1A

Resolve the enemy selector in the inventory mirror.

```asm
; Source    M   X   Instruction       Interpretation
80:DD1A   8   8   SEP #$20
80:DD1C   8   8   LDA #$80
80:DD1E   8   8   TRB $0E           ; Clear the prior submission high bit.
80:DD20   8   8   LDA $0A           ; Read the ID at direct-page offset ten.
80:DD22   8   8   ASL A
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Double $4A to select word $80:FAC3. The outer sweep supplies a byte index.
```

### 80:F9BB

Enter the projectile controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F9BB   8   8   JSL $08CC01       ; Call the shared $1A projectile handler.
80:F9BF   8   8   RTS
```

### 80:FC79

Enter the shared core and port code.

```asm
; Source    M   X   Instruction       Interpretation
80:FC79   8   8   JSL $3CB5FD       ; Long call to the $4A handler followed by the return to the slot sweep.
80:FC7D   8   8   RTS
```

### 3C:B5FD

Dispatch the major state.

```asm
; Source    M   X   Instruction       Interpretation
3C:B5FD   8   8   LDX $01           ; The current record is based at D. Both registers are byte-sized at dispatch.
3C:B5FF   8   8   JSR ($B603,X)     ; Use an even byte offset into six words in program bank $3C.
3C:B602   8   8   RTL
```

### 3C:B60F

Dispatch initialization.

```asm
; Source    M   X   Instruction       Interpretation
3C:B60F   8   8   LDX $02
3C:B611   8   8   JSR ($B615,X)     ; A placed record begins at zero. Generated attachments enter directly at offsets six through fourteen.
3C:B614   8   8   RTS
```

### 3C:B625

Prepare the core scratch area.

```asm
; Source    M   X   Instruction       Interpretation
3C:B625   8   8   LDA #$27
3C:B627   8   8   JSL $0084BC       ; Submit the transition request before the word-mode setup.
3C:B62B   8   8   REP #$30
3C:B62D  16  16   PHB
3C:B62E  16  16   LDX #$0300
3C:B631  16  16   LDY #$CB40
3C:B634  16  16   LDA #$00FF
3C:B637  16  16   MVN $00,$7F       ; Move 256 bytes to bank $7F with the previous data bank on the stack.
3C:B63A  16  16   PLB               ; Restore the original data bank.
3C:B63B  16  16   LDX #$00FF
3C:B63E  16  16   LDA #$0000
3C:B641  16  16   STA $7FC940,X     ; Clear a word at each odd offset from $FF through one.
3C:B645  16  16   DEX
3C:B646  16  16   DEX
3C:B647  16  16   BPL $3C:B641      ; Stop when X has wrapped to $FFFF.
```

### 3C:B649

Arm the introductory gate after initial setup.

```asm
; Source    M   X   Instruction       Interpretation
3C:B649  16  16   SEP #$30          ; Return to byte mode.
3C:B64B   8   8   LDA $1F5F
3C:B64E   8   8   ORA #$80
3C:B650   8   8   STA $1F5F         ; Set bit 7 of $1F5F.
3C:B653   8   8   LDA #$02
3C:B655   8   8   STA $02           ; Advance to polling state two.
3C:B657   8   8   STZ $3B           ; Clear the local gate.
3C:B659   8   8   JSL $04D1CA       ; Call the control service.
3C:B65D   8   8   RTS
```

### 3C:B65E

Poll until initialization can proceed.

```asm
; Source    M   X   Instruction       Interpretation
3C:B65E   8   8   LDA $3B
3C:B660   8   8   BNE $3C:B666      ; A nonzero local gate takes the setup branch.
3C:B662   8   8   JSR $BE8F         ; Otherwise poll and return, even if this poll sets the gate.
3C:B665   8   8   RTS
```

### 3C:B666

Position the core relative to the chamber camera.

```asm
; Source    M   X   Instruction       Interpretation
3C:B666   8   8   JSL $02E15C       ; Apply the event initializer.
3C:B66A   8   8   STZ $27           ; Begin with empty health.
3C:B66C   8   8   LDA #$0C
3C:B66E   8   8   STA $12
3C:B670   8   8   LDA #$39
3C:B672   8   8   STA $11
3C:B674   8   8   STA $38           ; Cache the initial flags.
3C:B676   8   8   LDA $28
3C:B678   8   8   STA $1F57         ; Publish the initial receiver byte.
3C:B67B   8   8   REP #$21
3C:B67D  16   8   LDA #$0100
3C:B680  16   8   ADC $1E5D
3C:B683  16   8   STA $05           ; Integer X is camera X plus 256.
3C:B685  16   8   STA $7FCD92       ; Mirror X for all five attachments.
3C:B689  16   8   LDA #$0118
3C:B68C  16   8   CLC
3C:B68D  16   8   ADC $1E60
3C:B690  16   8   STA $08           ; Integer Y is camera Y plus 280.
3C:B692  16   8   STA $7FCD94       ; Mirror Y separately.
3C:B696  16   8   LDA #$C92C
3C:B699  16   8   STA $20           ; Install the core descriptor.
3C:B69B  16   8   SEP #$20
3C:B69D   8   8   JSL $04D1EF       ; Invoke the next control service.
3C:B6A1   8   8   LDA #$0C
3C:B6A3   8   8   STA $1E99         ; Set the secondary camera mode.
```

### 3C:B6A6

Run the chamber setup service with a temporary direct page.

```asm
; Source    M   X   Instruction       Interpretation
3C:B6A6   8   8   PHD
3C:B6A7   8   8   PEA $0000
3C:B6AA   8   8   PLD               ; Select direct page zero.
3C:B6AB   8   8   LDA #$D8
3C:B6AD   8   8   STA $00F2         ; Store the setup selector.
3C:B6B0   8   8   JSL $00B4FF       ; Call the common service.
3C:B6B4   8   8   PLD               ; Return D to the boss record.
3C:B6B5   8   8   LDA #$59
3C:B6B7   8   8   STA $2108
3C:B6BA   8   8   LDA #$17
3C:B6BC   8   8   STA $00C1         ; Set the two initial display control bytes.
3C:B6BF   8   8   LDA #$13
3C:B6C1   8   8   STA $00C2
3C:B6C4   8   8   STZ $00B9         ; Reset the low scroll bytes.
3C:B6C7   8   8   STZ $00BB
```

### 3C:B6CA

Prepare the scripted walk.

```asm
; Source    M   X   Instruction       Interpretation
3C:B6CA   8   8   REP #$20
3C:B6CC  16   8   JSR $BDC6         ; Update the secondary scroll, preserving word A through the helper.
3C:B6CF  16   8   LDA #$1200
3C:B6D2  16   8   JSL $04D24B       ; Request the scripted walk toward $1200.
3C:B6D6  16   8   SEP #$20
3C:B6D8   8   8   LDA #$04
3C:B6DA   8   8   STA $02           ; Select introduction offset four.
3C:B6DC   8   8   STZ $01           ; Keep major mode zero and clear the nested phase.
3C:B6DE   8   8   STZ $03
3C:B6E0   8   8   LDA #$00
3C:B6E2   8   8   STA $7FCD90       ; Reset the selected port. This store does not cover $7F:CD96.
3C:B6E6   8   8   LDA #$06
3C:B6E8   8   8   JSL $04B967       ; Select the introduction sequence.
3C:B6EC   8   8   JSL $04B94A       ; Advance it.
3C:B6F0   8   8   RTS
```

### 3C:B6F1

Run one introduction phase.

```asm
; Source    M   X   Instruction       Interpretation
3C:B6F1   8   8   JSR $BDC6         ; Update the scroll anchor.
3C:B6F4   8   8   LDX $03
3C:B6F6   8   8   JSR ($B702,X)     ; Dispatch by the byte at offset three.
3C:B6F9   8   8   JSL $02D636       ; Submit the core after the phase.
3C:B6FD   8   8   JSL $04B94A       ; Advance once.
3C:B701   8   8   RTS
```

### 3C:B708

Wait for the player to cross the threshold.

```asm
; Source    M   X   Instruction       Interpretation
3C:B708   8   8   REP #$20
3C:B70A  16   8   LDA #$1200
3C:B70D  16   8   SEC
3C:B70E  16   8   SBC #$0008        ; Compute $1200 minus eight.
3C:B711  16   8   CMP $09DD
3C:B714  16   8   BCS $3C:B758      ; Unsigned carry keeps waiting at or below $11F8.
3C:B716  16   8   STA $09DD         ; Clamp the player to 4600 after the crossing.
3C:B719  16   8   JSL $04D169       ; The called routine saves and restores status.
3C:B71D  16   8   TDC
3C:B71E  16   8   STA $1F1F         ; Save the core offset from D as a word.
3C:B721  16   8   SEP #$20
3C:B723   8   8   JSL $04D1CA       ; Enter the next control state.
3C:B727   8   8   LDA #$02
3C:B729   8   8   STA $03           ; Advance the introduction before allocating children.
3C:B72B   8   8   LDY #$01
3C:B72D   8   8   JSR $BC31         ; Try role one with Y = 1.
```

### 3C:B730

Request the other four attachments on the successful path.

```asm
; Source    M   X   Instruction       Interpretation
3C:B730   8   8   LDY #$02
3C:B732   8   8   JSR $BC31         ; Role two uses the same reservation code.
3C:B735   8   8   LDY #$03
3C:B737   8   8   JSR $BC31         ; Role three is the bottom launcher.
3C:B73A   8   8   LDY #$04
3C:B73C   8   8   JSR $BC61         ; Role four uses the second allocation helper.
3C:B73F   8   8   LDY #$05
3C:B741   8   8   JSR $BC61         ; Role five uses that helper too.
3C:B744   8   8   REP #$30
3C:B746  16  16   PHB
3C:B747  16  16   LDX #$CB40
3C:B74A  16  16   LDY #$C940
3C:B74D  16  16   LDA #$00FF
3C:B750  16  16   MVN $7F,$7F       ; Complete the pending bank-local copy.
3C:B753  16  16   PLB
3C:B754  16  16   SEP #$30
3C:B756   8   8   STZ $3B           ; Reset the local gate for another poll.
3C:B758   8   8   SEP #$20          ; The threshold bypass can also arrive here with word A.
3C:B75A   8   8   RTS
```

### 3C:B75B

Wait for the second gate.

```asm
; Source    M   X   Instruction       Interpretation
3C:B75B   8   8   LDA $3B
3C:B75D   8   8   BNE $3C:B763      ; A nonzero gate permits filling.
3C:B75F   8   8   JSR $BE8F         ; Otherwise poll once and return.
3C:B762   8   8   RTS
```

### 3C:B763

Begin the health meter delay.

```asm
; Source    M   X   Instruction       Interpretation
3C:B763   8   8   LDA $1F5F
3C:B766   8   8   AND #$7F
3C:B768   8   8   STA $1F5F         ; Clear bit seven of $1F5F.
3C:B76B   8   8   LDA #$04
3C:B76D   8   8   STA $03           ; Select nested phase four.
3C:B76F   8   8   LDA #$02
3C:B771   8   8   STA $39           ; Load a two-update timer.
3C:B773   8   8   RTS
```

### 3C:B774

Fill one unit every two admitted updates.

```asm
; Source    M   X   Instruction       Interpretation
3C:B774   8   8   DEC $39
3C:B776   8   8   BNE $3C:B7B4      ; Skip work until zero.
3C:B778   8   8   LDA #$02
3C:B77A   8   8   STA $39           ; Reload two before testing health.
3C:B77C   8   8   LDA $27
3C:B77E   8   8   AND #$7F          ; Ignore the top bit in the displayed count.
3C:B780   8   8   CMP #$20
3C:B782   8   8   BEQ $3C:B79E      ; A count already at 32 begins combat. This needs one more timer expiry after the last increment.
3C:B784   8   8   INC A
3C:B785   8   8   ORA #$80
3C:B787   8   8   STA $27           ; Store the incremented count with bit seven set.
3C:B789   8   8   LDA #$01
3C:B78B   8   8   STA $2F           ; Set the local flag.
3C:B78D   8   8   REP #$20
3C:B78F  16   8   LDA #$01C8
3C:B792  16   8   STA $1E78         ; Request minimum camera Y 456.
3C:B795  16   8   SEP #$20
3C:B797   8   8   LDA #$15
3C:B799   8   8   JSL $01802B       ; Submit the associated CPU request.
3C:B79D   8   8   RTS
```

### 3C:B79E

Begin tracking after the final fill interval.

```asm
; Source    M   X   Instruction       Interpretation
3C:B79E   8   8   LDA #$02
3C:B7A0   8   8   STA $01           ; Use active mode two.
3C:B7A2   8   8   STZ $02           ; Clear both nested states.
3C:B7A4   8   8   STZ $03
3C:B7A6   8   8   LDA #$1E
3C:B7A8   8   8   STA $39           ; Set the first selection delay to 30.
3C:B7AA   8   8   JSL $04D1EF       ; Invoke the control service.
3C:B7AE   8   8   LDA #$1A
3C:B7B0   8   8   JSL $0084BC       ; Dispatch the transition request.
3C:B7B4   8   8   RTS
```

### 3C:B7B5

Initialize the upper left attachment.

```asm
; Source    M   X   Instruction       Interpretation
3C:B7B5   8   8   JSL $02E15C
3C:B7B9   8   8   LDA #$02
3C:B7BB   8   8   STA $12
3C:B7BD   8   8   LDA #$01
3C:B7BF   8   8   STA $30
3C:B7C1   8   8   LDA #$39
3C:B7C3   8   8   STA $11
3C:B7C5   8   8   STA $38
3C:B7C7   8   8   LDA #$00
3C:B7C9   8   8   JSL $04B967
3C:B7CD   8   8   JSR $BE2A         ; Apply the role offset. Setup then overwrites Y until the active position refresh.
3C:B7D0   8   8   REP #$21
3C:B7D2  16   8   LDA #$0118
3C:B7D5  16   8   ADC #$00EC
3C:B7D8  16   8   STA $08
3C:B7DA  16   8   SEP #$20
3C:B7DC   8   8   LDA #$04
3C:B7DE   8   8   STA $02           ; Set the local mode for the upper left port. The major mode becomes two.
3C:B7E0   8   8   STZ $03
3C:B7E2   8   8   LDA #$02
3C:B7E4   8   8   STA $01
3C:B7E6   8   8   RTS
```

### 3C:B7E7

Initialize the upper right attachment.

```asm
; Source    M   X   Instruction       Interpretation
3C:B7E7   8   8   JSL $02E15C
3C:B7EB   8   8   LDA #$02
3C:B7ED   8   8   STA $12
3C:B7EF   8   8   LDA #$01
3C:B7F1   8   8   STA $30
3C:B7F3   8   8   LDA #$39
3C:B7F5   8   8   EOR #$40
3C:B7F7   8   8   STA $11
3C:B7F9   8   8   STA $38
3C:B7FB   8   8   LDA #$00
3C:B7FD   8   8   JSL $04B967
3C:B801   8   8   JSR $BE2A         ; Apply the role offset. Setup then overwrites Y until the active position refresh.
3C:B804   8   8   REP #$21
3C:B806  16   8   LDA #$0118
3C:B809  16   8   ADC #$00EC
3C:B80C  16   8   STA $08
3C:B80E  16   8   SEP #$20
3C:B810   8   8   LDA #$04
3C:B812   8   8   STA $02           ; Set the local mode for the upper right port. The major mode becomes two.
3C:B814   8   8   STZ $03
3C:B816   8   8   LDA #$02
3C:B818   8   8   STA $01
3C:B81A   8   8   RTS
```

### 3C:B81B

Initialize the bottom attachment.

```asm
; Source    M   X   Instruction       Interpretation
3C:B81B   8   8   JSL $02E15C
3C:B81F   8   8   LDA #$02
3C:B821   8   8   STA $12
3C:B823   8   8   LDA #$01
3C:B825   8   8   STA $30
3C:B827   8   8   LDA #$39
3C:B829   8   8   STA $11
3C:B82B   8   8   STA $38
3C:B82D   8   8   LDA #$03
3C:B82F   8   8   JSL $04B967
3C:B833   8   8   JSR $BE2A         ; Apply the role offset. Setup then overwrites Y until the active position refresh.
3C:B836   8   8   REP #$21
3C:B838  16   8   LDA #$0118
3C:B83B  16   8   ADC #$014C
3C:B83E  16   8   STA $08
3C:B840  16   8   SEP #$20
3C:B842   8   8   LDA #$02
3C:B844   8   8   STA $02           ; Set the local mode for the bottom port. The major mode becomes two.
3C:B846   8   8   STZ $03
3C:B848   8   8   LDA #$02
3C:B84A   8   8   STA $01
3C:B84C   8   8   RTS
```

### 3C:B84D

Initialize the lower left attachment.

```asm
; Source    M   X   Instruction       Interpretation
3C:B84D   8   8   LDA #$02
3C:B84F   8   8   STA $12
3C:B851   8   8   LDA #$01
3C:B853   8   8   STA $30
3C:B855   8   8   LDA #$39
3C:B857   8   8   STA $11
3C:B859   8   8   STA $38
3C:B85B   8   8   LDA #$00
3C:B85D   8   8   JSL $04B967
3C:B861   8   8   JSR $BE2A         ; Apply the role offset. Setup then overwrites Y until the active position refresh.
3C:B864   8   8   REP #$21
3C:B866  16   8   LDA #$0118
3C:B869  16   8   ADC #$011C
3C:B86C  16   8   STA $08
3C:B86E  16   8   SEP #$20
3C:B870   8   8   LDA #$06
3C:B872   8   8   STA $02           ; Set the local mode for the lower left port. The major mode becomes two.
3C:B874   8   8   STA $03
3C:B876   8   8   LDA #$02
3C:B878   8   8   STA $01
3C:B87A   8   8   RTS
```

### 3C:B87B

Initialize the lower right attachment.

```asm
; Source    M   X   Instruction       Interpretation
3C:B87B   8   8   LDA #$02
3C:B87D   8   8   STA $12
3C:B87F   8   8   LDA #$01
3C:B881   8   8   STA $30
3C:B883   8   8   LDA #$39
3C:B885   8   8   EOR #$40
3C:B887   8   8   STA $11
3C:B889   8   8   STA $38
3C:B88B   8   8   LDA #$00
3C:B88D   8   8   JSL $04B967
3C:B891   8   8   JSR $BE2A         ; Apply the role offset. Setup then overwrites Y until the active position refresh.
3C:B894   8   8   REP #$20
3C:B896  16   8   LDA #$0118
3C:B899  16   8   ADC #$011C
3C:B89C  16   8   STA $08
3C:B89E  16   8   SEP #$20
3C:B8A0   8   8   LDA #$06
3C:B8A2   8   8   STA $02           ; Set the local mode for the lower right port. The major mode becomes two.
3C:B8A4   8   8   STA $03
3C:B8A6   8   8   LDA #$02
3C:B8A8   8   8   STA $01
3C:B8AA   8   8   RTS
```

### 3C:B8AB

Handle the alternate status countdown.

```asm
; Source    M   X   Instruction       Interpretation
3C:B8AB   8   8   LDA $33
3C:B8AD   8   8   BMI $3C:B8B3      ; Negative status bypasses the countdown.
3C:B8AF   8   8   DEC $30
3C:B8B1   8   8   BNE $3C:B8BC      ; A nonzero count jumps back to active processing.
3C:B8B3   8   8   JSL $02DB3F       ; Invoke the shared alternate handler.
3C:B8B7   8   8   RTS
```

### 3C:B8B8

Rejoin active processing.

```asm
; Source    M   X   Instruction       Interpretation
3C:B8B8   8   8   LDA #$02
3C:B8BA   8   8   STA $02           ; Set local mode two.
3C:B8BC   8   8   BRA $3C:B8E7      ; Enter the common owner test.
```

### 3C:B8BE

Check the core after a shared status update.

```asm
; Source    M   X   Instruction       Interpretation
3C:B8BE   8   8   JSL $02DDFE       ; Run the shared status helper.
3C:B8C2   8   8   LDA $01
3C:B8C4   8   8   CMP #$04
3C:B8C6   8   8   BEQ $3C:B8D4      ; Major mode four selects the defeat path.
3C:B8C8   8   8   LDA $0B
3C:B8CA   8   8   BNE $3C:B8D2      ; A nonzero role skips the core HP test.
3C:B8CC   8   8   LDA $27
3C:B8CE   8   8   BEQ $3C:B8D4      ; Zero or negative HP selects defeat.
3C:B8D0   8   8   BMI $3C:B8D4
3C:B8D2   8   8   BRA $3C:B8E7      ; Otherwise rejoin active dispatch.
```

### 3C:B8D4

Schedule defeat from the alternate path.

```asm
; Source    M   X   Instruction       Interpretation
3C:B8D4   8   8   LDA #$7F
3C:B8D6   8   8   STA $1F45         ; Set both control bytes to $7F.
3C:B8D9   8   8   STA $1F4F
3C:B8DC   8   8   LDA #$04
3C:B8DE   8   8   STA $01           ; Select mode four.
3C:B8E0   8   8   STZ $02
3C:B8E2   8   8   STZ $03
3C:B8E4   8   8   STZ $3B           ; Reset the defeat phase.
3C:B8E6   8   8   RTS
```

### 3C:B8E7

Validate attached actors and dispatch the role.

```asm
; Source    M   X   Instruction       Interpretation
3C:B8E7   8   8   LDA $0B
3C:B8E9   8   8   BEQ $3C:B8FD      ; Role zero is the core and has no parent check.
3C:B8EB   8   8   REP #$10
3C:B8ED   8  16   LDX $3E           ; Read the 16-bit saved owner offset.
3C:B8EF   8  16   LDA $0000,X
3C:B8F2   8  16   BEQ $3C:B909      ; A free owner retires the attachment.
3C:B8F4   8  16   LDA $0001,X
3C:B8F7   8  16   CMP #$04
3C:B8F9   8  16   BEQ $3C:B909      ; Owner mode four also retires it.
3C:B8FB   8  16   SEP #$10
3C:B8FD   8   8   LDA $0B
3C:B8FF   8   8   ASL A             ; Double role 0 through 5 for the word table.
3C:B900   8   8   TAX
3C:B901   8   8   JSR ($B921,X)     ; Call one of four distinct role handlers.
3C:B904   8   8   LDA $0B
3C:B906   8   8   BEQ $3C:B908      ; This zero-displacement branch reaches the same RTS on both outcomes.
3C:B908   8   8   RTS
```

### 3C:B909

Retire an orphaned attachment.

```asm
; Source    M   X   Instruction       Interpretation
3C:B909   8  16   SEP #$10
3C:B90B   8   8   LDA $7FCD90
3C:B90F   8   8   CMP $0B
3C:B911   8   8   BNE $3C:B916      ; Skip the closing request for an unselected port.
3C:B913   8   8   JSR $BEA7         ; Apply its cleanup request only if selected.
3C:B916   8   8   LDA #$04
3C:B918   8   8   STA $3B           ; Set both defeat phase and major mode to four. This takes a short cleanup path.
3C:B91A   8   8   STA $01
3C:B91C   8   8   STZ $02
3C:B91E   8   8   STZ $03           ; Clear the local phase.
3C:B920   8   8   RTS
```

### 3C:B92D

Update the core before contact and weapon tests.

```asm
; Source    M   X   Instruction       Interpretation
3C:B92D   8   8   REP #$20
3C:B92F  16   8   LDA #$01C8
3C:B932  16   8   STA $1E78         ; Keep minimum camera Y at $01C8.
3C:B935  16   8   SEP #$20
3C:B937   8   8   JSL $04D8D5       ; Enter the shared prepass.
3C:B93B   8   8   JSL $02DF64       ; Service hit timing.
3C:B93F   8   8   JSR $BEB0         ; Handle the local flash gate.
3C:B942   8   8   JSR $B980         ; Run tracking or attack selection.
3C:B945   8   8   JSL $04CB31       ; Perform player contact first.
3C:B949   8   8   JSL $04CB74       ; Test the weapon result.
3C:B94D   8   8   BMI $3C:B967      ; Negative selects defeat.
3C:B94F   8   8   BNE $3C:B953      ; A positive result arms the reaction.
3C:B951   8   8   BRA $3C:B97F      ; Zero returns directly.
```

### 3C:B953

Arm the positive hit reaction.

```asm
; Source    M   X   Instruction       Interpretation
3C:B953   8   8   LDA #$21
3C:B955   8   8   JSL $01802B       ; Submit feedback.
3C:B959   8   8   LDA #$3C
3C:B95B   8   8   STA $37           ; Set timer $37 to 60.
3C:B95D   8   8   LDA #$01
3C:B95F   8   8   STA $28           ; Change receiver byte $28 to one.
3C:B961   8   8   LDA #$0E
3C:B963   8   8   TRB $11           ; Clear masked response bits.
3C:B965   8   8   BRA $3C:B97F      ; Return through $B97F.
```

### 3C:B967

Switch from the lethal hit to defeat mode.

```asm
; Source    M   X   Instruction       Interpretation
3C:B967   8   8   LDA #$7F
3C:B969   8   8   STA $1F45         ; Set the control gates.
3C:B96C   8   8   STA $1F4F
3C:B96F   8   8   LDA #$04
3C:B971   8   8   STA $01           ; Enter major mode four.
3C:B973   8   8   STZ $02
3C:B975   8   8   STZ $03
3C:B977   8   8   STZ $3B           ; Reset the defeat index.
3C:B979   8   8   STZ $34           ; Clear the transition byte.
3C:B97B   8   8   JSL $04D1CA       ; Call the control service.
3C:B97F   8   8   RTS
```

### 3C:B980

Hold position while any port owns the attack.

```asm
; Source    M   X   Instruction       Interpretation
3C:B980   8   8   JSL $02D636       ; Submit the core.
3C:B984   8   8   LDA $7FCD90
3C:B988   8   8   BNE $3C:B991      ; A nonzero selection skips both countdown and tracking.
3C:B98A   8   8   DEC $39
3C:B98C   8   8   BEQ $3C:B999      ; At zero choose an attack before another X step.
3C:B98E   8   8   JSR $BDEF         ; Track only on the remaining free updates.
3C:B991   8   8   JSR $BDC6         ; Refresh the anchor.
3C:B994   8   8   JSL $04B94A       ; Advance the current sequence.
3C:B998   8   8   RTS
```

### 3C:B999

Reset the delay and resolve a lower attack.

```asm
; Source    M   X   Instruction       Interpretation
3C:B999   8   8   LDA #$70
3C:B99B   8   8   STA $39           ; Preload 112 now. The nonzero selection holds this value until close.
3C:B99D   8   8   JSR $BC91         ; Classify the player relative to the core.
3C:B9A0   8   8   BEQ $3C:B9B8      ; Zero selects bottom.
3C:B9A2   8   8   CMP #$01
3C:B9A4   8   8   BEQ $3C:B9BF      ; One selects the upper pair.
3C:B9A6   8   8   LDA #$04
3C:B9A8   8   8   STA $7FCD90       ; Default to lower left.
3C:B9AC   8   8   JSR $BDB1         ; Test the side.
3C:B9AF   8   8   BNE $3C:B9B7      ; A left player keeps role four.
3C:B9B1   8   8   LDA #$05
3C:B9B3   8   8   STA $7FCD90       ; Otherwise choose role five.
3C:B9B7   8   8   RTS
```

### 3C:B9B8

Select the bottom port.

```asm
; Source    M   X   Instruction       Interpretation
3C:B9B8   8   8   LDA #$03
3C:B9BA   8   8   STA $7FCD90       ; Publish role three.
3C:B9BE   8   8   RTS
```

### 3C:B9BF

Resolve the upper pair.

```asm
; Source    M   X   Instruction       Interpretation
3C:B9BF   8   8   LDA #$01
3C:B9C1   8   8   STA $7FCD90       ; Begin with role one.
3C:B9C5   8   8   JSR $BDB1         ; Test horizontal position.
3C:B9C8   8   8   BNE $3C:B9D0      ; Negative relative X retains role one.
3C:B9CA   8   8   LDA #$02
3C:B9CC   8   8   STA $7FCD90       ; Equality and right-side positions select role two.
3C:B9D0   8   8   RTS
```

### 3C:B9D1

Run the bottom port.

```asm
; Source    M   X   Instruction       Interpretation
3C:B9D1   8   8   LDX $03
3C:B9D3   8   8   JSR ($B9DE,X)     ; Dispatch by the even phase.
3C:B9D6   8   8   JSL $04CB74       ; Test weapon contact.
3C:B9DA   8   8   JSR $BE2A         ; Refresh position afterward.
3C:B9DD   8   8   RTS
```

### 3C:B9E8

Activate the bottom launcher.

```asm
; Source    M   X   Instruction       Interpretation
3C:B9E8   8   8   LDA $7FCD90
3C:B9EC   8   8   CMP #$03
3C:B9EE   8   8   BNE $3C:BA07      ; Only selection three opens it.
3C:B9F0   8   8   LDA #$02
3C:B9F2   8   8   STA $12
3C:B9F4   8   8   LDA #$02
3C:B9F6   8   8   STA $03           ; Select opening phase.
3C:B9F8   8   8   LDA #$05
3C:B9FA   8   8   STA $3A           ; Initialize the descending missile index to five.
3C:B9FC   8   8   LDA #$04
3C:B9FE   8   8   JSL $04B967       ; Set the opening sequence.
3C:BA02   8   8   LDA #$04
3C:BA04   8   8   JSR $BE48         ; Request open patch four.
3C:BA07   8   8   RTS
```

### 3C:BA08

Wait for a nonzero opening flag.

```asm
; Source    M   X   Instruction       Interpretation
3C:BA08   8   8   LDA $0F
3C:BA0A   8   8   BEQ $3C:BA1A      ; Zero continues waiting. The native test accepts any nonzero byte, while the managed opening uses bit seven.
3C:BA0C   8   8   LDA #$05
3C:BA0E   8   8   JSL $04B967
3C:BA12   8   8   LDA #$04
3C:BA14   8   8   STA $03           ; Begin the volley.
3C:BA16   8   8   LDA #$10
3C:BA18   8   8   STA $39           ; First delay is sixteen.
3C:BA1A   8   8   JSL $04B94A       ; Advance the sequence.
3C:BA1E   8   8   JSL $02D636       ; Submit.
3C:BA22   8   8   RTS
```

### 3C:BA23

Attempt six launches in descending index order.

```asm
; Source    M   X   Instruction       Interpretation
3C:BA23   8   8   DEC $39
3C:BA25   8   8   BNE $3C:BA38      ; Skip until timer expiry.
3C:BA27   8   8   JSR $BCB8         ; Request a missile even if earlier reservations failed.
3C:BA2A   8   8   LDA #$50
3C:BA2C   8   8   JSL $01802B
3C:BA30   8   8   LDA #$20
3C:BA32   8   8   STA $39           ; Reload 32 between launches.
3C:BA34   8   8   DEC $3A           ; Decrement after each attempt.
3C:BA36   8   8   BMI $3C:BA3D      ; Negative ends the volley after index zero.
3C:BA38   8   8   JSL $02D636       ; Submit.
3C:BA3C   8   8   RTS
```

### 3C:BA3D

Prepare bottom cooldown.

```asm
; Source    M   X   Instruction       Interpretation
3C:BA3D   8   8   LDA #$50
3C:BA3F   8   8   STA $39           ; Store 80.
3C:BA41   8   8   LDA #$06
3C:BA43   8   8   STA $03           ; Advance to the signed countdown.
3C:BA45   8   8   JSL $02D636
3C:BA49   8   8   RTS
```

### 3C:BA4A

Close on the 81st cooldown dispatch.

```asm
; Source    M   X   Instruction       Interpretation
3C:BA4A   8   8   DEC $39
3C:BA4C   8   8   BPL $3C:BA58      ; BPL includes zero. With starting count 80, only the next decrement to $FF starts closing.
3C:BA4E   8   8   LDA #$08
3C:BA50   8   8   JSL $04B967       ; Set the closing sequence.
3C:BA54   8   8   LDA #$08
3C:BA56   8   8   STA $03           ; Select closing state.
3C:BA58   8   8   JSL $02D636
3C:BA5C   8   8   RTS
```

### 3C:BA5D

Release the bottom selection.

```asm
; Source    M   X   Instruction       Interpretation
3C:BA5D   8   8   LDA $0F
3C:BA5F   8   8   BPL $3C:BA78      ; Wait for bit seven.
3C:BA61   8   8   LDA #$03
3C:BA63   8   8   JSL $04B967
3C:BA67   8   8   LDA #$0C
3C:BA69   8   8   STA $12
3C:BA6B   8   8   LDA #$09
3C:BA6D   8   8   JSR $BE48         ; Request close patch nine.
3C:BA70   8   8   LDA #$00
3C:BA72   8   8   STA $7FCD90       ; Clear the selection so the core can count again.
3C:BA76   8   8   STZ $03           ; Reset local state.
3C:BA78   8   8   JSL $04B94A
3C:BA7C   8   8   JSL $02D636
3C:BA80   8   8   RTS
```

### 3C:BA81

Run an upper port.

```asm
; Source    M   X   Instruction       Interpretation
3C:BA81   8   8   LDX $03
3C:BA83   8   8   JSR ($BA8A,X)     ; Dispatch six phases.
3C:BA86   8   8   JSR $BE2A         ; Refresh position after the action.
3C:BA89   8   8   RTS
```

### 3C:BA96

Wait for the selected upper role.

```asm
; Source    M   X   Instruction       Interpretation
3C:BA96   8   8   LDA $7FCD90
3C:BA9A   8   8   BEQ $3C:BAB4      ; Remain idle when none is selected.
3C:BA9C   8   8   CMP $0B
3C:BA9E   8   8   BNE $3C:BAB5      ; A different active role enters the hold state.
3C:BAA0   8   8   LDA #$01
3C:BAA2   8   8   JSL $04B967
3C:BAA6   8   8   LDA $0B
3C:BAA8   8   8   DEC A
3C:BAA9   8   8   JSR $BE48         ; Open patch zero or one.
3C:BAAC   8   8   LDA #$02
3C:BAAE   8   8   STA $03           ; Advance the local phase.
3C:BAB0   8   8   JSL $02D636
3C:BAB4   8   8   RTS
```

### 3C:BAB5

Yield to another port.

```asm
; Source    M   X   Instruction       Interpretation
3C:BAB5   8   8   LDA #$0A
3C:BAB7   8   8   STA $03           ; Set the upper hold offset ten.
3C:BAB9   8   8   RTS
```

### 3C:BABA

Launch a spiral group.

```asm
; Source    M   X   Instruction       Interpretation
3C:BABA   8   8   LDA $0F
3C:BABC   8   8   BPL $3C:BAE9      ; Wait for the high flag.
3C:BABE   8   8   JSL $04D308       ; Compute a common aim.
3C:BAC2   8   8   STA $7FCD91       ; Save it separately from each rotational direction.
3C:BAC6   8   8   LDY #$00
3C:BAC8   8   8   JSR $BCF4         ; First independent launch.
3C:BACB   8   8   LDY #$01
3C:BACD   8   8   JSR $BCF4         ; Second launch.
3C:BAD0   8   8   LDY #$02
3C:BAD2   8   8   JSR $BCF4         ; Third launch.
3C:BAD5   8   8   LDA #$30
3C:BAD7   8   8   STA $39           ; Set 48.
3C:BAD9   8   8   LDA #$38
3C:BADB   8   8   JSL $01802B
3C:BADF   8   8   LDA #$02
3C:BAE1   8   8   JSL $04B967
3C:BAE5   8   8   LDA #$04
3C:BAE7   8   8   STA $03           ; Select the first delay.
3C:BAE9   8   8   JSL $04B94A
3C:BAED   8   8   JSL $02D636
3C:BAF1   8   8   RTS
```

### 3C:BAF2

Count 48 upper-port updates.

```asm
; Source    M   X   Instruction       Interpretation
3C:BAF2   8   8   DEC $39
3C:BAF4   8   8   BNE $3C:BAFE      ; Wait until expiration.
3C:BAF6   8   8   LDA #$70
3C:BAF8   8   8   STA $39           ; Load 112.
3C:BAFA   8   8   LDA #$06
3C:BAFC   8   8   STA $03           ; Enter the second delay.
3C:BAFE   8   8   JSL $02D636
3C:BB02   8   8   RTS
```

### 3C:BB03

Count the second upper delay.

```asm
; Source    M   X   Instruction       Interpretation
3C:BB03   8   8   DEC $39
3C:BB05   8   8   BNE $3C:BB11      ; Wait until expiration.
3C:BB07   8   8   LDA #$07
3C:BB09   8   8   JSL $04B967       ; Begin closing.
3C:BB0D   8   8   LDA #$08
3C:BB0F   8   8   STA $03           ; Enter the closing phase.
3C:BB11   8   8   JSL $02D636
3C:BB15   8   8   RTS
```

### 3C:BB16

Release the upper attack.

```asm
; Source    M   X   Instruction       Interpretation
3C:BB16   8   8   LDA $0F
3C:BB18   8   8   BPL $3C:BB30      ; Wait for bit seven.
3C:BB1A   8   8   LDA #$00
3C:BB1C   8   8   JSL $04B967
3C:BB20   8   8   LDA $0B
3C:BB22   8   8   CLC
3C:BB23   8   8   ADC #$04
3C:BB25   8   8   JSR $BE48         ; Close patch is role plus four.
3C:BB28   8   8   STZ $03           ; Reset the phase.
3C:BB2A   8   8   LDA #$00
3C:BB2C   8   8   STA $7FCD90       ; Clear the shared selection.
3C:BB30   8   8   JSL $02D636
3C:BB34   8   8   JSL $04B94A
3C:BB38   8   8   RTS
```

### 3C:BB39

Upper hold phase.

```asm
; Source    M   X   Instruction       Interpretation
3C:BB39   8   8   LDA $7FCD90
3C:BB3D   8   8   BNE $3C:BB41      ; Do not rearm while another role is active.
3C:BB3F   8   8   STZ $03           ; Reset when the selection clears.
3C:BB41   8   8   RTS
```

### 3C:BB42

Run a lower port.

```asm
; Source    M   X   Instruction       Interpretation
3C:BB42   8   8   LDX $03
3C:BB44   8   8   JSR ($BB4B,X)     ; Dispatch four phases.
3C:BB47   8   8   JSR $BE2A         ; Refresh after the action.
3C:BB4A   8   8   RTS
```

### 3C:BB53

Open a matching lower port.

```asm
; Source    M   X   Instruction       Interpretation
3C:BB53   8   8   LDA $7FCD90
3C:BB57   8   8   BEQ $3C:BB72      ; Zero waits.
3C:BB59   8   8   CMP $0B
3C:BB5B   8   8   BNE $3C:BB73      ; A different role yields.
3C:BB5D   8   8   LDA #$00
3C:BB5F   8   8   JSL $04B967
3C:BB63   8   8   LDA $0B
3C:BB65   8   8   DEC A
3C:BB66   8   8   DEC A
3C:BB67   8   8   JSR $BE48         ; Open patch is role minus two.
3C:BB6A   8   8   LDA #$02
3C:BB6C   8   8   STA $03           ; Select the launch phase.
3C:BB6E   8   8   JSL $02D636
3C:BB72   8   8   RTS
```

### 3C:BB73

Yield to another role.

```asm
; Source    M   X   Instruction       Interpretation
3C:BB73   8   8   LDA #$06
3C:BB75   8   8   STA $03           ; Lower hold offset six.
3C:BB77   8   8   RTS
```

### 3C:BB78

Check the lower launch flag.

```asm
; Source    M   X   Instruction       Interpretation
3C:BB78   8   8   LDA $0F
3C:BB7A   8   8   BEQ $3C:BB8E      ; Zero advances without firing.
3C:BB7C   8   8   CMP #$01
3C:BB7E   8   8   BNE $3C:BB85      ; Any other nonzero value except one selects the wait phase.
3C:BB80   8   8   JSR $BD57         ; Exactly one attempts to launch the linked shot.
```

### 3C:BB83

Return from the launch helper.

```asm
; Source    M   X   Instruction       Interpretation
3C:BB83   8  16   BRA $3C:BB8E      ; The allocator leaves word indices. Rejoin the common sequence path.
```

### 3C:BB85

Begin waiting for the shot.

```asm
; Source    M   X   Instruction       Interpretation
3C:BB85   8   8   LDA #$04
3C:BB87   8   8   STA $03           ; Select phase four.
3C:BB89   8   8   JSL $02D636       ; Submit without advancing the opening sequence.
3C:BB8D   8   8   RTS
```

### 3C:BB8E

Continue opening.

```asm
; Source    M   X   Instruction       Interpretation
3C:BB8E   8   8   JSL $04B94A       ; Advance after either a zero flag or launch. The launch path can arrive with 16-bit indices. These long calls have fixed-size operands.
3C:BB92   8   8   JSL $02D636       ; Submit the port.
3C:BB96   8   8   RTS
```

### 3C:BB97

Consume the returning shot signal.

```asm
; Source    M   X   Instruction       Interpretation
3C:BB97   8   8   LDA $7FCD96
3C:BB9B   8   8   BEQ $3C:BBAD      ; Zero leaves the port selected.
3C:BB9D   8   8   LDA $0B
3C:BB9F   8   8   CLC
3C:BBA0   8   8   ADC #$03
3C:BBA2   8   8   JSR $BE48         ; Close patch is role plus three.
3C:BBA5   8   8   LDA #$00
3C:BBA7   8   8   STA $7FCD90       ; Clear the shared selection without clearing the completion byte.
3C:BBAB   8   8   STZ $03           ; Reset the phase.
3C:BBAD   8   8   JSL $02D636
3C:BBB1   8   8   RTS
```

### 3C:BBB2

Lower hold phase.

```asm
; Source    M   X   Instruction       Interpretation
3C:BBB2   8   8   LDA $7FCD90
3C:BBB6   8   8   BNE $3C:BBBA      ; Stay until the active role clears.
3C:BBB8   8   8   STZ $03           ; Return to idle.
3C:BBBA   8   8   RTS
```

### 3C:BBBB

Dispatch the defeat phase.

```asm
; Source    M   X   Instruction       Interpretation
3C:BBBB   8   8   JSR $BDC6         ; Maintain the scroll anchor.
3C:BBBE   8   8   LDX $3B
3C:BBC0   8   8   JSR ($BBC4,X)     ; The child cleanup path enters at offset four directly.
3C:BBC3   8   8   RTS
```

### 3C:BBCA

Begin core defeat.

```asm
; Source    M   X   Instruction       Interpretation
3C:BBCA   8   8   STZ $00CB
3C:BBCD   8   8   STZ $00CC
3C:BBD0   8   8   STZ $00CD
3C:BBD3   8   8   STZ $0B           ; Reset the role to zero.
3C:BBD5   8   8   LDA #$02
3C:BBD7   8   8   STA $3B           ; Select the delayed transition.
3C:BBD9   8   8   STZ $1F1F         ; Clear both owner address bytes.
3C:BBDC   8   8   STZ $1F20
3C:BBDF   8   8   LDA #$1E
3C:BBE1   8   8   STA $39           ; Set a thirty-update delay.
3C:BBE3   8   8   LDA $38
3C:BBE5   8   8   TSB $11
3C:BBE7   8   8   LDA $00C1
3C:BBEA   8   8   EOR #$02
3C:BBEC   8   8   STA $00C1         ; Toggle bit one of the first display control byte.
3C:BBEF   8   8   LDA $00C2
3C:BBF2   8   8   EOR #$02
3C:BBF4   8   8   STA $00C2         ; Toggle the second byte.
3C:BBF7   8   8   JSL $02D636       ; Submit the body.
3C:BBFB   8   8   RTS
```

### 3C:BBFC

Continue the defeat delay.

```asm
; Source    M   X   Instruction       Interpretation
3C:BBFC   8   8   LDA $39
3C:BBFE   8   8   BEQ $3C:BC04      ; Check for zero before decrement.
3C:BC00   8   8   DEC $39
3C:BC02   8   8   BRA $3C:BBE7      ; Repeat the control toggle.
```

### 3C:BC04

Check transition progress.

```asm
; Source    M   X   Instruction       Interpretation
3C:BC04   8   8   JSL $3FE1C9       ; Call the transition service.
3C:BC08   8   8   LDA $34
3C:BC0A   8   8   BPL $3C:BC11      ; A clear sign bit selects the intermediate test.
3C:BC0C   8   8   LDA #$04
3C:BC0E   8   8   STA $3B           ; A negative status schedules final release.
3C:BC10   8   8   RTS
```

### 3C:BC11

Handle the intermediate marker.

```asm
; Source    M   X   Instruction       Interpretation
3C:BC11   8   8   LDA $34
3C:BC13   8   8   CMP #$01
3C:BC15   8   8   BNE $3C:BBE7      ; Only value one clears the two mask bits here.
3C:BC17   8   8   LDA #$02
3C:BC19   8   8   TRB $00C1         ; Clear bit one.
3C:BC1C   8   8   TRB $00C2         ; Clear its counterpart.
3C:BC1F   8   8   RTS
```

### 3C:BC20

Advance fortress progress only for the core.

```asm
; Source    M   X   Instruction       Interpretation
3C:BC20   8   8   LDA $0B
3C:BC22   8   8   BNE $3C:BC2C      ; Nonzero roles bypass both progression writes.
3C:BC24   8   8   INC $1F36         ; Increment the completion byte.
3C:BC27   8   8   LDA #$02
3C:BC29   8   8   STA $1FAF         ; Write fortress progression two.
3C:BC2C   8   8   JSL $02D928       ; Release the current record.
3C:BC30   8   8   RTS
```

### 3C:BC31

Request one ordinary port.

```asm
; Source    M   X   Instruction       Interpretation
3C:BC31   8   8   JSL $02D8A7       ; Use the 15-record enemy pool at $0D18 with stride $40. The allocator returns A8, X16 and Z set on success.
```

### 3C:BC35

Initialize the ordinary port link.

```asm
; Source    M   X   Instruction       Interpretation
3C:BC35   8  16   BNE $3C:BC60      ; A full pool branches to RTS before the local SEP.
3C:BC37   8  16   REP #$10
3C:BC39   8  16   INC $0000,X       ; Claim the record.
3C:BC3C   8  16   LDA #$4A
3C:BC3E   8  16   STA $000A,X       ; Use the same event $4A as the owner.
3C:BC41   8  16   LDA $18
3C:BC43   8  16   STA $0018,X       ; Copy owner byte $18.
3C:BC46   8  16   LDA $16
3C:BC48   8  16   STA $0016,X       ; Set child byte $16 from the owner.
3C:BC4B   8  16   TYA
3C:BC4C   8  16   STA $000B,X       ; Store Y as role 1 through 5.
3C:BC4F   8  16   CLC
3C:BC50   8  16   ADC #$02
3C:BC52   8  16   ASL A
3C:BC53   8  16   STA $0002,X       ; Initialization offset is twice role plus four.
3C:BC56   8  16   REP #$20
3C:BC58  16  16   TDC
3C:BC59  16  16   STA $003E,X       ; Store the owner direct-page address as a word.
3C:BC5C  16  16   SEP #$30          ; Normalize both widths after successful setup.
3C:BC5E   8   8   LDA #$00          ; Return zero.
3C:BC60   8   8   RTS
```

### 3C:BC61

Request one lower port.

```asm
; Source    M   X   Instruction       Interpretation
3C:BC61   8   8   JSL $02D8A7       ; Use the 15-record enemy pool at $0D18 with stride $40. The allocator returns A8, X16 and Z set on success.
```

### 3C:BC65

Initialize the lower port link.

```asm
; Source    M   X   Instruction       Interpretation
3C:BC65   8  16   BNE $3C:BC90      ; A full pool branches to RTS before the local SEP.
3C:BC67   8  16   REP #$10
3C:BC69   8  16   INC $0000,X       ; Claim the record.
3C:BC6C   8  16   LDA #$4A
3C:BC6E   8  16   STA $000A,X       ; Use the same event $4A as the owner.
3C:BC71   8  16   LDA $18
3C:BC73   8  16   STA $0018,X       ; Copy owner byte $18.
3C:BC76   8  16   LDA #$A1
3C:BC78   8  16   STA $0016,X       ; Override child byte $16 with $A1.
3C:BC7B   8  16   TYA
3C:BC7C   8  16   STA $000B,X       ; Store Y as role 1 through 5.
3C:BC7F   8  16   CLC
3C:BC80   8  16   ADC #$02
3C:BC82   8  16   ASL A
3C:BC83   8  16   STA $0002,X       ; Initialization offset is twice role plus four.
3C:BC86   8  16   REP #$20
3C:BC88  16  16   TDC
3C:BC89  16  16   STA $003E,X       ; Store the owner direct-page address as a word.
3C:BC8C  16  16   SEP #$30          ; Normalize both widths after successful setup.
3C:BC8E   8   8   LDA #$00          ; Return zero.
3C:BC90   8   8   RTS
```

### 3C:BC91

Use integer coordinates to select an attack family.

```asm
; Source    M   X   Instruction       Interpretation
3C:BC91   8   8   REP #$20
3C:BC93  16   8   LDA $09E0
3C:BC96  16   8   CMP $08
3C:BC98  16   8   BMI $3C:BCB3      ; A negative Y difference selects the upper pair. Equal height follows the lower test.
3C:BC9A  16   8   LDA $09DD
3C:BC9D  16   8   SEC
3C:BC9E  16   8   SBC $05           ; Subtract core X from player X.
3C:BCA0  16   8   BPL $3C:BCA6      ; Negate only negative differences.
3C:BCA2  16   8   EOR #$FFFF
3C:BCA5  16   8   INC A
3C:BCA6  16   8   CMP #$0040        ; Compare magnitude with 64.
3C:BCA9  16   8   SEP #$20
3C:BCAB   8   8   BMI $3C:BCB0      ; The sign bit selects the bottom at ordinary gaps 0 through 63.
3C:BCAD   8   8   LDA #$02          ; Magnitude 64 or larger returns two for the lower pair.
3C:BCAF   8   8   RTS
```

### 3C:BCB0

Return bottom category zero.

```asm
; Source    M   X   Instruction       Interpretation
3C:BCB0   8   8   LDA #$00          ; A zero return sets Z for the caller.
3C:BCB2   8   8   RTS
```

### 3C:BCB3

Return upper category one.

```asm
; Source    M   X   Instruction       Interpretation
3C:BCB3  16   8   SEP #$20          ; Restore byte A after the vertical comparison.
3C:BCB5   8   8   LDA #$01
3C:BCB7   8   8   RTS
```

### 3C:BCB8

Construct a homing request.

```asm
; Source    M   X   Instruction       Interpretation
3C:BCB8   8   8   REP #$10
3C:BCBA   8  16   JSL $02D8DE       ; Search the eight projectile slots.
3C:BCBE   8  16   BNE $3C:BCF1      ; Failure skips every child write.
3C:BCC0   8  16   INC $0000,X
3C:BCC3   8  16   LDA #$1A
3C:BCC5   8  16   STA $000A,X       ; Projectile ID $1A.
3C:BCC8   8  16   LDA $18
3C:BCCA   8  16   STA $0018,X
3C:BCCD   8  16   LDA #$A2
3C:BCCF   8  16   STA $0016,X
3C:BCD2   8  16   LDA $38
3C:BCD4   8  16   STA $0011,X
3C:BCD7   8  16   STZ $000B,X       ; Zero selects homing.
3C:BCDA   8  16   LDA $3A
3C:BCDC   8  16   STA $003A,X       ; Copy the current descending index.
3C:BCDF   8  16   REP #$20
3C:BCE1  16  16   LDA $05
3C:BCE3  16  16   STA $0005,X       ; Copy integer X.
3C:BCE6  16  16   LDA $08
3C:BCE8  16  16   STA $0008,X       ; Copy integer Y.
3C:BCEB  16  16   TDC
3C:BCEC  16  16   STA $003E,X       ; Save the firing port offset.
3C:BCEF  16  16   SEP #$20
3C:BCF1   8  16   SEP #$10
3C:BCF3   8   8   RTS
```

### 3C:BCF4

Construct a spiral request.

```asm
; Source    M   X   Instruction       Interpretation
3C:BCF4   8   8   REP #$10
3C:BCF6   8  16   JSL $02D8DE       ; Search the projectile pool.
3C:BCFA   8  16   BNE $3C:BD54      ; Failure skips the launch.
3C:BCFC   8  16   INC $0000,X
3C:BCFF   8  16   LDA #$1A
3C:BD01   8  16   STA $000A,X       ; Select $1A.
3C:BD04   8  16   LDA $18
3C:BD06   8  16   STA $0018,X
3C:BD09   8  16   LDA $16
3C:BD0B   8  16   STA $0016,X
3C:BD0E   8  16   LDA $38
3C:BD10   8  16   STA $0011,X
3C:BD13   8  16   LDA #$02
3C:BD15   8  16   STA $000B,X       ; Select subtype two.
3C:BD18   8  16   PHY
3C:BD19   8  16   LDA $11
3C:BD1B   8  16   BIT #$40
3C:BD1D   8  16   BNE $3C:BD24      ; Bit six set uses the first three direction rows.
3C:BD1F   8  16   TYA
3C:BD20   8  16   CLC
3C:BD21   8  16   ADC #$03
3C:BD23   8  16   TAY
3C:BD24   8  16   LDA $C958,Y       ; Read the direction byte.
3C:BD27   8  16   STA $0034,X       ; Store the individual rotation seed.
3C:BD2A   8  16   PLY
3C:BD2B   8  16   TYA
3C:BD2C   8  16   ASL A
3C:BD2D   8  16   ASL A
3C:BD2E   8  16   TAY
3C:BD2F   8  16   LDA $11
3C:BD31   8  16   BIT #$40
3C:BD33   8  16   BNE $3C:BD3A      ; The same bit selects a half of the paired offset table.
3C:BD35   8  16   TYA
3C:BD36   8  16   CLC
3C:BD37   8  16   ADC #$0C
3C:BD39   8  16   TAY
3C:BD3A   8  16   REP #$20
3C:BD3C  16  16   LDA $05
3C:BD3E  16  16   CLC
3C:BD3F  16  16   ADC $C940,Y       ; Add signed X.
3C:BD42  16  16   STA $0005,X
3C:BD45  16  16   LDA $08
3C:BD47  16  16   CLC
3C:BD48  16  16   ADC $C942,Y       ; Add signed Y.
3C:BD4B  16  16   STA $0008,X
3C:BD4E  16  16   TDC
3C:BD4F  16  16   STA $003E,X       ; Link back to the port.
3C:BD52  16  16   SEP #$20
3C:BD54   8  16   SEP #$10
3C:BD56   8   8   RTS
```

### 3C:BD57

Reserve a returning shot.

```asm
; Source    M   X   Instruction       Interpretation
3C:BD57   8   8   JSL $02D8DE       ; The projectile search returns byte A, word indices and Z set on success.
```

### 3C:BD5B

Create the returning shot and clear the latch on success only.

```asm
; Source    M   X   Instruction       Interpretation
3C:BD5B   8  16   BNE $3C:BDB0      ; Failure returns without changing $7F:CD96.
3C:BD5D   8  16   REP #$10
3C:BD5F   8  16   INC $0000,X       ; Claim the record.
3C:BD62   8  16   LDA #$1A
3C:BD64   8  16   STA $000A,X       ; Write projectile $1A.
3C:BD67   8  16   LDA $18
3C:BD69   8  16   STA $0018,X
3C:BD6C   8  16   LDA #$A1
3C:BD6E   8  16   STA $0016,X
3C:BD71   8  16   LDA #$04
3C:BD73   8  16   STA $000B,X       ; Select subtype four.
3C:BD76   8  16   LDA $11
3C:BD78   8  16   ORA $38
3C:BD7A   8  16   EOR #$40
3C:BD7C   8  16   STA $0011,X       ; Invert orientation bit six after combining the port flags.
3C:BD7F   8  16   LDY #$0000
3C:BD82   8  16   LDA $0B
3C:BD84   8  16   CMP #$05
3C:BD86   8  16   BNE $3C:BD8B      ; Only role five advances the offset index by four.
3C:BD88   8  16   LDY #$0004
3C:BD8B   8  16   REP #$20
3C:BD8D  16  16   TYA
3C:BD8E  16  16   AND #$00FF
3C:BD91  16  16   TAY
3C:BD92  16  16   LDA $05
3C:BD94  16  16   CLC
3C:BD95  16  16   ADC $C976,Y       ; Add -60 or +62 to the port X.
3C:BD98  16  16   STA $0005,X
3C:BD9B  16  16   LDA $08
3C:BD9D  16  16   SEC
3C:BD9E  16  16   SBC #$0010
3C:BDA1  16  16   STA $0008,X       ; Store port Y minus sixteen.
3C:BDA4  16  16   TDC
3C:BDA5  16  16   STA $003E,X       ; Store the firing port offset, not the core offset.
3C:BDA8  16  16   SEP #$20
3C:BDAA   8  16   LDA #$00
3C:BDAC   8  16   STA $7FCD96       ; Clear the completion latch. No SEP for index width precedes RTS.
3C:BDB0   8  16   RTS
```

### 3C:BDB1

Choose a side within the chamber.

```asm
; Source    M   X   Instruction       Interpretation
3C:BDB1   8   8   REP #$20
3C:BDB3  16   8   LDA $09DD
3C:BDB6  16   8   CMP $05
3C:BDB8  16   8   BPL $3C:BDBC      ; A nonnegative player X minus core X selects the right side.
3C:BDBA  16   8   BRA $3C:BDC1      ; Negative selects the left side.
```

### 3C:BDBC

Signal right or exact horizontal tie.

```asm
; Source    M   X   Instruction       Interpretation
3C:BDBC  16   8   SEP #$20
3C:BDBE   8   8   LDA #$00          ; Zero selects the right port.
3C:BDC0   8   8   RTS
```

### 3C:BDC1

Signal left.

```asm
; Source    M   X   Instruction       Interpretation
3C:BDC1  16   8   SEP #$20
3C:BDC3   8   8   LDA #$01          ; One retains the default left port.
3C:BDC5   8   8   RTS
```

### 3C:BDC6

Derive the secondary scroll anchor from the core.

```asm
; Source    M   X   Instruction       Interpretation
3C:BDC6   8   8   PHP               ; Save the incoming widths. Callers include both byte and word A.
3C:BDC7   8   8   REP #$20
3C:BDC9  16   8   LDA $05
3C:BDCB  16   8   SEC
3C:BDCC  16   8   SBC $1E5D
3C:BDCF  16   8   EOR #$FFFF
3C:BDD2  16   8   INC A
3C:BDD3  16   8   CLC
3C:BDD4  16   8   ADC #$0080
3C:BDD7  16   8   STA $1E9D         ; Write camera X minus core X plus 128.
3C:BDDA  16   8   LDA $08
3C:BDDC  16   8   SEC
3C:BDDD  16   8   SBC $1E60
3C:BDE0  16   8   EOR #$FFFF
3C:BDE3  16   8   INC A
3C:BDE4  16   8   CLC
3C:BDE5  16   8   ADC #$006B
3C:BDE8  16   8   STA $1EA0         ; Write camera Y minus core Y plus 107.
3C:BDEB  16   8   SEP #$20
3C:BDED   8   8   PLP               ; Restore the incoming CPU flags.
```

### 3C:BDEE

Return with caller widths restored.

```asm
; Source    M   X   Instruction       Interpretation
3C:BDEE   8   8   RTS               ; RTS uses no width-dependent operand.
```

### 3C:BDEF

Track right in directions 1 through 15.

```asm
; Source    M   X   Instruction       Interpretation
3C:BDEF   8   8   JSL $04D308       ; Read the common direction result.
3C:BDF3   8   8   AND #$1F
3C:BDF5   8   8   BEQ $3C:BE21      ; Direction zero holds position.
3C:BDF7   8   8   CMP #$10
3C:BDF9   8   8   BEQ $3C:BE21      ; Direction sixteen also holds.
3C:BDFB   8   8   BIT #$10
3C:BDFD   8   8   BNE $3C:BE11      ; Higher sectors go left.
3C:BDFF   8   8   REP #$20
3C:BE01  16   8   INC $05           ; Move right by one integer pixel.
3C:BE03  16   8   LDA $05
3C:BE05  16   8   CMP #$1270
3C:BE08  16   8   BMI $3C:BE21      ; Keep values below $1270.
3C:BE0A  16   8   LDA #$1270
3C:BE0D  16   8   STA $05           ; Clamp X to 4720.
3C:BE0F  16   8   BRA $3C:BE21      ; Publish the updated word.
```

### 3C:BE11

Track left in directions 17 through 31.

```asm
; Source    M   X   Instruction       Interpretation
3C:BE11   8   8   REP #$20
3C:BE13  16   8   DEC $05           ; Move left by one integer pixel.
3C:BE15  16   8   LDA $05
3C:BE17  16   8   CMP #$11A0
3C:BE1A  16   8   BPL $3C:BE21      ; Keep values at or above $11A0.
3C:BE1C  16   8   LDA #$11A0
3C:BE1F  16   8   STA $05           ; Clamp X to 4512.
```

### 3C:BE21

Publish X for the port records.

```asm
; Source    M   X   Instruction       Interpretation
3C:BE21  16   8   LDA $05           ; Moving branches arrive with word A. The two hold branches arrive with byte A, so they refresh the low byte alone.
3C:BE23  16   8   STA $7FCD92       ; The destination is the common X mirror.
3C:BE27  16   8   SEP #$20
3C:BE29   8   8   RTS
```

### 3C:BE2A

Refresh a port after its state handler.

```asm
; Source    M   X   Instruction       Interpretation
3C:BE2A   8   8   LDA $0B
3C:BE2C   8   8   ASL A             ; Two shifts give four bytes per role.
3C:BE2D   8   8   ASL A
3C:BE2E   8   8   TAY
3C:BE2F   8   8   REP #$20
3C:BE31  16   8   LDA $7FCD92       ; Read shared core X.
3C:BE35  16   8   CLC
3C:BE36  16   8   ADC $C95E,Y       ; Add signed X from $06:C95E plus four times role.
3C:BE39  16   8   STA $05           ; Write the integer coordinate.
3C:BE3B  16   8   LDA $7FCD94       ; Read shared core Y.
3C:BE3F  16   8   CLC
3C:BE40  16   8   ADC $C960,Y       ; Add the paired signed offset.
3C:BE43  16   8   STA $08           ; Store the updated Y.
3C:BE45  16   8   SEP #$20
3C:BE47   8   8   RTS
```

### 3C:BE8F

Latch readiness from the common poll.

```asm
; Source    M   X   Instruction       Interpretation
3C:BE8F   8   8   REP #$30
3C:BE91  16  16   LDA #$0080
3C:BE94  16  16   STA $0008         ; Set the word argument to $0080.
3C:BE97  16  16   LDX #$0000
3C:BE9A  16  16   JSL $02E016       ; Use word X zero and the shared polling service.
3C:BE9E  16  16   SEP #$30
3C:BEA0   8   8   BCS $3C:BEA6      ; Carry set keeps waiting.
3C:BEA2   8   8   LDA #$01
3C:BEA4   8   8   TSB $3B           ; Carry clear sets bit zero of the local gate.
3C:BEA6   8   8   RTS
```

### 3C:BEA7

Select cleanup by the abandoned port role.

```asm
; Source    M   X   Instruction       Interpretation
3C:BEA7   8   8   LDX $0B           ; Use the role directly as a byte index.
3C:BEA9   8   8   LDA $C97E,X       ; The five entries at $06:C97F through $06:C983 are 5, 6, 9, 7 and 6. The last differs from ordinary role-five completion.
3C:BEAC   8   8   JSR $BE48         ; Forward the selected index to the shared request routine.
3C:BEAF   8   8   RTS
```

### 3C:BEB0

Toggle the paired control bits during a hit.

```asm
; Source    M   X   Instruction       Interpretation
3C:BEB0   8   8   LDA $37
3C:BEB2   8   8   BEQ $3C:BEC5      ; A zero local timer takes the restore path.
3C:BEB4   8   8   LDA $00C1
3C:BEB7   8   8   EOR #$02
3C:BEB9   8   8   STA $00C1         ; Toggle bit one in the first control byte.
3C:BEBC   8   8   LDA $00C2
3C:BEBF   8   8   EOR #$02
3C:BEC1   8   8   STA $00C2         ; Toggle the same bit in its counterpart.
3C:BEC4   8   8   RTS
```

### 3C:BEC5

Restore the paired control bits when idle.

```asm
; Source    M   X   Instruction       Interpretation
3C:BEC5   8   8   LDA #$02
3C:BEC7   8   8   TSB $00C1         ; Set bit one in the first byte.
3C:BECA   8   8   TSB $00C2         ; Set the same bit in the second byte.
3C:BECD   8   8   RTS
```

### 02:D78E

Check the signed velocity convention used by the returning shot.

```asm
; Source    M   X   Instruction       Interpretation
02:D78E   8   8   PHP               ; Save status.
02:D78F   8   8   REP #$21
02:D791  16   8   LDA $04
02:D793  16   8   ADC $1A           ; Add horizontal speed to the low position word.
02:D795  16   8   STA $04
02:D797  16   8   SEP #$20
02:D799   8   8   LDA #$00
02:D79B   8   8   BIT $1B
02:D79D   8   8   BPL $02:D7A0      ; Extend the sign into the high byte.
02:D79F   8   8   DEC A
02:D7A0   8   8   ADC $06
02:D7A2   8   8   STA $06           ; Store high X.
02:D7A4   8   8   REP #$20
02:D7A6  16   8   SEC               ; Set carry to subtract without a prior borrow.
02:D7A7  16   8   LDA $07
02:D7A9  16   8   SBC $1C           ; Subtract the stored vertical speed from the low Y position word.
02:D7AB  16   8   STA $07           ; Write fraction and low integer Y.
02:D7AD  16   8   SEP #$20
02:D7AF   8   8   STZ $0000
02:D7B2   8   8   BIT $1D
02:D7B4   8   8   BPL $02:D7B9      ; Negative speeds use $FF as the extension.
02:D7B6   8   8   DEC $0000
02:D7B9   8   8   LDA $09
02:D7BB   8   8   SBC $0000         ; Include the propagated borrow.
02:D7BE   8   8   STA $09           ; Store high Y.
02:D7C0   8   8   PLP               ; Restore caller status.
```

### 02:D7C1

Return to the return-shot phase selector.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C1   8   8   RTL               ; Resume in byte mode.
```

### 08:CC01

Dispatch the projectile major mode.

```asm
; Source    M   X   Instruction       Interpretation
08:CC01   8   8   LDX $01
08:CC03   8   8   JSR ($CC07,X)     ; Major mode selects initialization, update or release among the table entries.
08:CC06   8   8   RTL
```

### 08:CC13

Initialize the projectile subtype.

```asm
; Source    M   X   Instruction       Interpretation
08:CC13   8   8   LDA #$02
08:CC15   8   8   STA $01           ; Set active mode two.
08:CC17   8   8   STZ $03           ; Clear the nested phase.
08:CC19   8   8   LDA #$02
08:CC1B   8   8   STA $12
08:CC1D   8   8   LDA $11
08:CC1F   8   8   STA $10
08:CC21   8   8   LDX $0B
08:CC23   8   8   JSR ($CC27,X)     ; Subtype four enters the return-shot initializer.
08:CC26   8   8   RTS
```

### 08:CC87

Aim the returning projectile from the offset launch point.

```asm
; Source    M   X   Instruction       Interpretation
08:CC87   8   8   LDA #$01
08:CC89   8   8   JSL $04B967
08:CC8D   8   8   LDA #$0D
08:CC8F   8   8   STA $28           ; Set receiver row $0D.
08:CC91   8   8   LDA #$06
08:CC93   8   8   STA $26           ; Contact damage six.
08:CC95   8   8   STA $27           ; Initial health six.
08:CC97   8   8   STZ $30
08:CC99   8   8   LDA #$40
08:CC9B   8   8   TSB $00           ; Set status bit six.
08:CC9D   8   8   JSL $04D308       ; Compute aim before multiplying by four.
08:CCA1   8   8   ASL A
08:CCA2   8   8   ASL A
08:CCA3   8   8   TAX
08:CCA4   8   8   REP #$20
08:CCA6  16   8   LDA $E18E,X
08:CCA9  16   8   ASL A
08:CCAA  16   8   STA $1A           ; Store doubled horizontal speed.
08:CCAC  16   8   LDA $E190,X
08:CCAF  16   8   ASL A
08:CCB0  16   8   STA $1C           ; Store doubled vertical speed.
08:CCB2  16   8   STZ $36           ; Clear the word flight counter.
08:CCB4  16   8   LDA #$D42B
08:CCB7  16   8   STA $20
08:CCB9  16   8   SEP #$20
08:CCBB   8   8   LDA #$04
08:CCBD   8   8   STA $02           ; Set the return-shot handler offset.
08:CCBF   8   8   RTS
```

### 08:CCE2

Validate the firing port before motion.

```asm
; Source    M   X   Instruction       Interpretation
08:CCE2   8   8   REP #$10
08:CCE4   8  16   LDX $3E           ; Read the saved word link.
08:CCE6   8  16   LDA $0000,X
08:CCE9   8  16   BEQ $08:CCFE      ; A missing port exits early.
08:CCEB   8  16   LDA $0001,X
08:CCEE   8  16   CMP #$04
08:CCF0   8  16   BEQ $08:CCFE      ; Mode four also stops the projectile.
08:CCF2   8  16   SEP #$10
08:CCF4   8   8   JSL $02D636       ; Submit before movement.
08:CCF8   8   8   LDX $02
08:CCFA   8   8   JSR ($CD07,X)     ; Dispatch by local offset.
08:CCFD   8   8   RTS
```

### 08:CCFE

Schedule silent removal.

```asm
; Source    M   X   Instruction       Interpretation
08:CCFE   8  16   SEP #$10
08:CD00   8   8   LDA #$04
08:CD02   8   8   STA $01           ; Enter major mode four.
08:CD04   8   8   STA $02           ; A nonzero local mode skips the explosion.
08:CD06   8   8   RTS
```

### 08:CD0D

Release the projectile.

```asm
; Source    M   X   Instruction       Interpretation
08:CD0D   8   8   LDA $02
08:CD0F   8   8   BNE $08:CD15      ; Skip the effect when local mode is nonzero.
08:CD11   8   8   JSL $04D6E0
08:CD15   8   8   JSL $02D933       ; Clear the projectile record.
08:CD19   8   8   RTS
```

### 08:CDE1

Move before updating the return phase.

```asm
; Source    M   X   Instruction       Interpretation
08:CDE1   8   8   JSL $02D78E       ; Integrate signed velocity before checking terrain or countdown.
08:CDE5   8   8   LDX $03
08:CDE7   8   8   JSR ($CDFD,X)     ; Dispatch flight phases zero, two and four.
08:CDEA   8   8   JSL $04CB31       ; Check player contact.
08:CDEE   8   8   JSL $04CB74       ; Check weapons.
08:CDF2   8   8   LDA $03
08:CDF4   8   8   CMP #$04
08:CDF6   8   8   BEQ $08:CDFC      ; Phase four bypasses advancement.
08:CDF8   8   8   JSL $04B94A
08:CDFC   8   8   RTS
```

### 08:CE03

Count outbound moves including the collision step.

```asm
; Source    M   X   Instruction       Interpretation
08:CE03   8   8   JSL $04C0F7       ; Check terrain at the new position.
08:CE07   8   8   LDA $2B
08:CE09   8   8   BEQ $08:CE21      ; A zero collision byte skips reversal.
08:CE0B   8   8   LDA #$02
08:CE0D   8   8   STA $03           ; Select phase two.
08:CE0F   8   8   REP #$20
08:CE11  16   8   LDA $1A
08:CE13  16   8   EOR #$FFFF
08:CE16  16   8   INC A
08:CE17  16   8   STA $1A           ; Negate the horizontal word.
08:CE19  16   8   LDA $1C
08:CE1B  16   8   EOR #$FFFF
08:CE1E  16   8   INC A
08:CE1F  16   8   STA $1C           ; Negate the vertical word.
08:CE21  16   8   REP #$20
08:CE23  16   8   INC $36           ; Increment the word count even on reversal.
08:CE25  16   8   SEP #$20
08:CE27   8   8   RTS
```

### 08:CE28

Count backward to the launch position.

```asm
; Source    M   X   Instruction       Interpretation
08:CE28   8   8   REP #$20
08:CE2A  16   8   DEC $36           ; Decrement after moving back.
08:CE2C  16   8   SEP #$20
08:CE2E   8   8   BNE $08:CE57      ; A nonzero count retains reverse velocity.
08:CE30   8   8   LDA #$04
08:CE32   8   8   STA $03           ; Select terminal phase four.
08:CE34   8   8   LDA #$01
08:CE36   8   8   JSL $04B967
08:CE3A   8   8   LDA #$28
08:CE3C   8   8   STA $35           ; Store 40.
08:CE3E   8   8   LDA $11
08:CE40   8   8   BIT #$40
08:CE42   8   8   REP #$20
08:CE44  16   8   BNE $08:CE4B      ; Flag bit six set selects positive horizontal speed.
08:CE46  16   8   LDA #$FF40        ; Otherwise use -192 subpixels.
08:CE49  16   8   BRA $08:CE4E      ; Join the velocity stores.
```

### 08:CE4B

Set the terminal drift.

```asm
; Source    M   X   Instruction       Interpretation
08:CE4B  16   8   LDA #$00C0        ; Positive horizontal speed is 192 subpixels.
08:CE4E  16   8   STA $1A           ; Store the selected X speed.
08:CE50  16   8   LDA #$FFC0        ; The vertical immediate $FFC0 is signed -64.
08:CE53  16   8   STA $1C           ; The integrator subtracts it, moving down by a quarter pixel per update.
08:CE55  16   8   SEP #$20
08:CE57   8   8   RTS
```

### 08:CE58

Signal completion on the fortieth movement.

```asm
; Source    M   X   Instruction       Interpretation
08:CE58   8   8   DEC $35
08:CE5A   8   8   BNE $08:CE6A      ; Return until zero.
08:CE5C   8   8   LDA #$04
08:CE5E   8   8   STA $01           ; Enter mode four.
08:CE60   8   8   STA $02           ; Keep local mode nonzero for silent release.
08:CE62   8   8   STZ $03
08:CE64   8   8   LDA #$01
08:CE66   8   8   STA $7FCD96       ; Signal one to the lower port before the next release pass.
08:CE6A   8   8   RTS
```

## Sources

- `docs/bosses/encounters/X3-VoltKurageil.md`
- `docs/levels/native-stage-variants.md`
- `XSharp.Bosses.X3/Module.cs`
- `XSharp.Bosses.X3/VoltKurageil.cs`
- `XSharp.Bosses.X3/VoltKurageilShot.cs`
- `XSharp.Bosses.X3/Controllers/VoltKurageilControl.cs`
- `XSharp.Bosses.X3/Controllers/KurageilShotControl.cs`
- `XSharp.Tests/VoltKurageilTests.cs`

## Open questions

- The attachment loop is decoded for successful reservations. The allocator returns a word index on exhaustion and the failure branches skip the local byte-width restoration. No continuation with an exhausted enemy pool is assumed.
- The lower projectile request clears $7F:CD96 only after a successful reservation. The native failure branch leaves the prior value in place. VoltKurageil.OnThink sets returned true on a failed lower request. The previous WRAM value and actual pool-pressure reachability were not measured.
- The checked normal return sets $7F:CD96 on timer expiry. VoltKurageilShot.OnDeath also notifies on destruction. An equivalent native signal on every interrupted path was not established.
- The Y comparison assumes all forty terminal steps run without an external collision, pause or slot release. No live timing or input replay was performed. Full spiral and homing flight, render transfers, rare status paths and hit arbitration outside these routines remain separate.
- Program-bank tables use the bank of their dispatch instructions. Absolute ROM tables at $C940 through $C983 and $E18E assume the ordinary DBR $06. The dispatcher listing uses the $80 LoROM mirror in the inventory.
- The selected-port cleanup table requests index six for role five at $06:C983, whereas ordinary completion uses role plus three, or eight. This is the observed selector difference. No display effect is inferred.

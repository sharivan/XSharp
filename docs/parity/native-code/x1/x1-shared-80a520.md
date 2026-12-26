# X1 — Stage-zero completion, two text requests and a terminal yielding loop

X1 USA v1.0, $80:A520 at headerless file offset $002520. The stage-zero completion signal sets $1F7F negative. Stage phase $0C tail-jumps into this routine. It resets transient state and runs an eight-entry controller at $1E48. After the first text task clears, 60, 60, 30 and 30 visits separate the timed changes. A fixed-color ramp takes another 31 visits. The final handler is a single RTS inside a loop that always yields and redispatches. It never directly returns the gameplay stack frame.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D = $1E48 | +$01 | 1 | Even controller phase $00..$0E. Last phase is idle. | `80:A530`, `80:A550`, `80:A5D8`, `80:A5ED`, `80:A605`, `80:A618`, `80:A62B`, `80:A64B` |
| D = $1E48 | +$10 | 1 | Byte timer. The final value of 60 survives the ramp. | `80:A5D4`, `80:A5DB`, `80:A5F1`, `80:A609`, `80:A61C`, `80:A62F` |
| Low WRAM | $1F7F | 1 | Sign requests the special stage-zero completion route. | `83:F872`, `80:9AE2` |
| Low WRAM | $00D3 | 2 | Gameplay phase and nested step. | `80:9AE9`, `80:9AEB`, `80:9976` |
| Low WRAM | $0060 | 1 | Text task status, tested only while phase two is active. | `80:A5C5`, `80:A5C8` |
| Low WRAM | $1F32 | 1 | Text request. The worker indexes with twice its low six bits. | `80:A5BA`, `80:A645`, `80:E6D3`, `80:E6DC` |
| Low WRAM | $1F34 | 1 | Default two at registration, then overridden to one for the first request. | `80:A5BA`, `80:A5C0`, `80:A645` |
| Low WRAM | $00CB | 3 | Fixed color components, initialized to 31, then decreased in lockstep. | `80:A5A4`, `80:A5AA`, `80:A632`, `80:A63C` |
| Low WRAM | $00A2 | 1 | Bit two requests a map fill. | `80:A5F5` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:9987` | `4C 9D` | `80` | `80:9D4C` | `80:9978` | Stage phase $0C. |
| `80:A53E` | `4E A5` | `80` | `80:A54E` | `80:A532` | Offset $00. Setup. |
| `80:A540` | `C5 A5` | `80` | `80:A5C5` | `80:A532` | Offset $02. Text poll. |
| `80:A542` | `DB A5` | `80` | `80:A5DB` | `80:A532` | Offset $04. First delay. |
| `80:A544` | `F9 A5` | `80` | `80:A5F9` | `80:A532` | Offset $06. Palette $2A. |
| `80:A546` | `0C A6` | `80` | `80:A60C` | `80:A532` | Offset $08. Palette $28. |
| `80:A548` | `1F A6` | `80` | `80:A61F` | `80:A532` | Offset $0A. Palette $24. |
| `80:A54A` | `32 A6` | `80` | `80:A632` | `80:A532` | Offset $0C. Fixed color ramp. |
| `80:A54C` | `4D A6` | `80` | `80:A64D` | `80:A532` | Offset $0E. Idle. |
| `80:9D66` | `20 A5` | `80` | `80:A520` | `80:9D65` | Tail entry. |
| `80:A521` | `55 DB` | `80` | `80:DB55` | `80:A520` | Transient clear. |
| `80:A524` | `CB 8B` | `80` | `80:8BCB` | `80:A523` | HDMA reset. |
| `80:A527` | `45 8A` | `80` | `80:8A45` | `80:A526` | Presentation reset. |
| `80:A52A` | `1B 89` | `80` | `80:891B` | `80:A529` | Layer defaults. |
| `80:A53A` | `00 81` | `80` | `80:8100` | `80:A539` | Scheduler wait. |
| `80:A5B6` | `73 89` | `80` | `80:8973` | `80:A5B5` | Brightness transition. |
| `80:A5BB` | `EE E9 80` | encoded | `80:E9EE` | `80:A5BA` | First text request. |
| `80:A646` | `EE E9 80` | encoded | `80:E9EE` | `80:A645` | Final text request. |
| `80:A55D` | `01 B3` | `80` | `80:B301` | `80:A55C` | Staged request. |
| `86:F5E1` | `E5 F6` | `86` | `86:F6E5` | `80:A55C` | List for byte offset $72. |
| `80:A565` | `01 B3` | `80` | `80:B301` | `80:A564` | Staged request. |
| `86:F5E3` | `EB F6` | `86` | `86:F6EB` | `80:A564` | List for byte offset $74. |
| `80:A56D` | `01 B3` | `80` | `80:B301` | `80:A56C` | Staged request. |
| `86:F5E5` | `F1 F6` | `86` | `86:F6F1` | `80:A56C` | List for byte offset $76. |
| `80:A575` | `01 B3` | `80` | `80:B301` | `80:A574` | Staged request. |
| `86:F58F` | `3F F6` | `86` | `86:F63F` | `80:A574` | List for byte offset $20. |
| `86:992F` | `AB 9A` | `86` | `86:9AAB` | `80:A57C` | Direct list for selector $6A. |
| `86:8145` | `6A 83` | `86` | `86:836A` | `80:A581` | Program $12. |
| `86:8327` | `5C 88` | `86` | `86:885C` | `80:A58A` | Program $1F4. |
| `86:8157` | `8E 83` | `86` | `86:838E` | `80:A592` | Program $24. |
| `86:814D` | `7A 83` | `86` | `86:837A` | `80:A598` | Program $1A. |
| `86:815D` | `9D 83` | `86` | `86:839D` | `80:A5FF` | Program $2A. |
| `86:815B` | `98 83` | `86` | `86:8398` | `80:A612` | Program $28. |
| `84:C8CA` | `B1 EC` | `84` | `84:ECB1` | `80:E6DC` | Control stream pointer for request $E2. |
| `84:C8C8` | `21 EB` | `84` | `84:EB21` | `80:E6DC` | Control stream pointer for request $61. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 83:F868

Producer in x1-pool-f3cf-44. The direct page is the small record, separate from this route's controller.

```asm
; Source    M   X   Instruction       Interpretation
83:F868   8   8   REP #$20
83:F86A  16   8   DEC $16           ; Final 600-visit word countdown.
83:F86C  16   8   SEP #$20
83:F86E   8   8   BNE $83:F875      ; Test word Z despite returning to M8.
83:F870   8   8   LDA #$80
83:F872   8   8   STA $1F7F         ; Replace $1F7F with $80.
83:F875   8   8   RTL
```

### 80:9AE2

Gameplay route after its previous admission tests. D zero.

```asm
; Source    M   X   Instruction       Interpretation
80:9AE2   8   8   LDA $1F7F
80:9AE5   8   8   BPL $80:9AEE      ; Negative selects the ending path.
80:9AE7   8   8   LDA #$0C
80:9AE9   8   8   STA $D3           ; Phase $0C.
80:9AEB   8   8   STZ $D4           ; Start at nested step zero.
80:9AED   8   8   RTS
```

### 80:9976

Outer byte dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:9976   8   8   LDX $D3
80:9978   8   8   JMP ($997B,X)     ; Offset $0C resolves to $80:9D4C.
```

### 80:9D4C

Cleanup already listed in x1-shared-808b90.

```asm
; Source    M   X   Instruction       Interpretation
80:9D4C   8   8   JSR $8995         ; Transition before resetting both windows.
80:9D4F   8   8   LDX #$00
80:9D51   8   8   JSR $8B90
80:9D54   8   8   LDX #$01
80:9D56   8   8   JSR $8B90
80:9D59   8   8   JSR $891B
80:9D5C   8   8   JSR $DB55         ; Clear transient RAM here.
80:9D5F   8   8   JSR $8BCB
80:9D62   8   8   JSR $8A45         ; Clear presentation state and yield.
80:9D65   8   8   JMP $A520         ; Transfer control without pushing another return.
```

### 80:A520

D zero, M8/X8, DBR $86, active bank-$80 task. No incoming value selects the initial phase.

```asm
; Source    M   X   Instruction       Interpretation
80:A520   8   8   JSR $DB55         ; Clear transient RAM again, including $1E49.
80:A523   8   8   JSR $8BCB         ; HDMA reset.
80:A526   8   8   JSR $8A45         ; Repeat the presentation reset and wait.
80:A529   8   8   JSR $891B         ; Reset layer shadows.
80:A52C   8   8   PEA $1E48
80:A52F   8   8   PLD               ; D = $1E48 for the local handler.
80:A530   8   8   LDX $01
80:A532   8   8   JSR ($A53E,X)     ; Call at the current even phase.
80:A535   8   8   PEA $0000
80:A538   8   8   PLD               ; Always return to D zero.
80:A539   8   8   JSR $8100         ; One explicit scheduler wait per outer visit, in addition to any waits inside the handler.
80:A53C   8   8   BRA $80:A52C      ; Always repeat. No test for text completion, input or exit at this boundary.
```

### 80:A54E

Phase zero stages resources.

```asm
; Source    M   X   Instruction       Interpretation
80:A54E   8   8   LDA #$02
80:A550   8   8   STA $01           ; Mark phase two before suspending.
80:A552   8   8   STZ $00B3         ; Clear the brightness shadow.
80:A555   8   8   PHD
80:A556   8   8   PEA $0000
80:A559   8   8   PLD               ; Use D zero for the staged lists.
80:A55A   8   8   LDY #$72          ; Selector $72 to VRAM word $1100.
80:A55C   8   8   JSR $B301
80:A55F   8   8   JSR $8100
80:A562   8   8   LDY #$74          ; Selector $74 to $5000.
80:A564   8   8   JSR $B301
80:A567   8   8   JSR $8100
80:A56A   8   8   LDY #$76          ; Selector $76 to $5800.
80:A56C   8   8   JSR $B301
80:A56F   8   8   JSR $8100
80:A572   8   8   LDY #$20          ; Selector $20 to $0080.
80:A574   8   8   JSR $B301
80:A577   8   8   JSR $8100         ; Fourth explicit wait after a staged publication.
80:A57A   8   8   LDY #$6A
80:A57C   8   8   JSR $8A87         ; Append direct list $6A. Count $0720 bytes to word $1200.
```

### 80:A57F

Palette and task initialization.

```asm
; Source    M   X   Instruction       Interpretation
80:A57F   8   8   LDY #$12
80:A581   8   8   JSL $828011       ; Load palette program $12.
80:A585   8   8   REP #$10          ; Widen Y for selector $01F4.
80:A587   8  16   LDY #$01F4
80:A58A   8  16   JSL $828011
80:A58E   8  16   SEP #$10
80:A590   8   8   LDY #$24          ; Then $24 followed by $1A.
80:A592   8   8   JSL $828011
80:A596   8   8   LDY #$1A
80:A598   8   8   JSL $828011
80:A59C   8   8   LDA #$30
80:A59E   8   8   JSL $8087A2       ; Issue command $30 before the color setup.
80:A5A2   8   8   LDA #$1F
80:A5A4   8   8   STA $00CB         ; Initialize all three fixed color shadows to 31.
80:A5A7   8   8   STA $00CC
80:A5AA   8   8   STA $00CD
80:A5AD   8   8   STZ $00C9
80:A5B0   8   8   LDA #$81
80:A5B2   8   8   STA $00CA         ; Control byte $81.
80:A5B5   8   8   JSR $8973         ; Run the brightness transition before text registration.
80:A5B8   8   8   LDA #$E2
80:A5BA   8   8   JSL $80E9EE       ; Start text request $E2.
80:A5BE   8   8   LDA #$01
80:A5C0   8   8   STA $1F34         ; Override option $1F34 to one after registration.
80:A5C3   8   8   PLD               ; Restore the local D.
80:A5C4   8   8   RTS
```

### 80:A5C5

Phase two is the only controller phase waiting on text status.

```asm
; Source    M   X   Instruction       Interpretation
80:A5C5   8   8   LDA $0060
80:A5C8   8   8   BNE $80:A5DA      ; Any nonzero byte keeps the same phase.
80:A5CA   8   8   LDA #$F6
80:A5CC   8   8   LDY #$02
80:A5CE   8   8   JSL $80887F       ; On completion issue command $F6 with explicit argument two.
80:A5D2   8   8   LDA #$3C
80:A5D4   8   8   STA $10           ; Load the first byte timer with 60.
80:A5D6   8   8   LDA #$04
80:A5D8   8   8   STA $01           ; Choose phase four without spending a timer tick.
80:A5DA   8   8   RTS
```

### 80:A5DB

Phase four.

```asm
; Source    M   X   Instruction       Interpretation
80:A5DB   8   8   DEC $10           ; Only expiry performs the following sequence.
80:A5DD   8   8   BNE $80:A5F8
80:A5DF   8   8   LDA #$1D
80:A5E1   8   8   JSL $8087A2       ; Issue command $1D.
80:A5E5   8   8   LDA #$F5
80:A5E7   8   8   JSL $80887F       ; Then $F5 with Y inherited from that service. No immediate argument load here.
80:A5EB   8   8   LDA #$06
80:A5ED   8   8   STA $01           ; Advance to phase six.
80:A5EF   8   8   LDA #$3C
80:A5F1   8   8   STA $10           ; Wait 60 more visits.
80:A5F3   8   8   LDA #$04
80:A5F5   8   8   TSB $00A2         ; Merge bit two into pending map clears.
80:A5F8   8   8   RTS
```

### 80:A5F9

Phase $06.

```asm
; Source    M   X   Instruction       Interpretation
80:A5F9   8   8   DEC $10           ; Spend one byte tick.
80:A5FB   8   8   BNE $80:A60B
80:A5FD   8   8   LDY #$2A
80:A5FF   8   8   JSL $828011       ; On zero load palette program $2A.
80:A603   8   8   LDA #$08
80:A605   8   8   STA $01           ; Select phase $08.
80:A607   8   8   LDA #$1E
80:A609   8   8   STA $10           ; Store 30 at +$10.
80:A60B   8   8   RTS
```

### 80:A60C

Phase $08.

```asm
; Source    M   X   Instruction       Interpretation
80:A60C   8   8   DEC $10           ; Spend one byte tick.
80:A60E   8   8   BNE $80:A61E
80:A610   8   8   LDY #$28
80:A612   8   8   JSL $828011       ; On zero load palette program $28.
80:A616   8   8   LDA #$0A
80:A618   8   8   STA $01           ; Select phase $0A.
80:A61A   8   8   LDA #$1E
80:A61C   8   8   STA $10           ; Store 30 at +$10.
80:A61E   8   8   RTS
```

### 80:A61F

Phase $0A.

```asm
; Source    M   X   Instruction       Interpretation
80:A61F   8   8   DEC $10           ; Spend one byte tick.
80:A621   8   8   BNE $80:A631
80:A623   8   8   LDY #$24
80:A625   8   8   JSL $828011       ; On zero load palette program $24.
80:A629   8   8   LDA #$0C
80:A62B   8   8   STA $01           ; Select phase $0C.
80:A62D   8   8   LDA #$3C
80:A62F   8   8   STA $10           ; Store 60 at +$10. The next phase ignores this timer.
80:A631   8   8   RTS
```

### 80:A632

Phase $0C reduces fixed color every visit. The terminal phase $0E enters directly at the RTS.

```asm
; Source    M   X   Instruction       Interpretation
80:A632   8   8   LDA $00CB         ; Read the red shadow, ignoring +$10.
80:A635   8   8   DEC A             ; Decrement with byte wrap.
80:A636   8   8   STA $00CB
80:A639   8   8   STA $00CC
80:A63C   8   8   STA $00CD         ; All three shadows receive the same value.
80:A63F   8   8   CMP #$00
80:A641   8   8   BNE $80:A64D      ; Only the zero result starts another text program.
80:A643   8   8   LDA #$61
80:A645   8   8   JSL $80E9EE       ; Request $61 after 31 ordinary steps. This time the default $1F34 survives.
80:A649   8   8   LDA #$0E
80:A64B   8   8   STA $01           ; Select phase $0E.
80:A64D   8   8   RTS               ; Return to $80:A535 with byte registers. The caller discards D and does not inspect flags. Repeated visits to $0E do not poll the new task.
```

### 80:E6D3

Text worker lookup in x1-pool-f3cf-3d. This accounts for the two different words selected by the request bytes.

```asm
; Source    M   X   Instruction       Interpretation
80:E6D3   8   8   LDA $1F32
80:E6D6   8   8   AND #$3F          ; Only low six bits select the pointer.
80:E6D8   8   8   ASL A
80:E6D9   8   8   TAX
80:E6DA   8   8   REP #$20
80:E6DC  16   8   LDA $84C886,X     ; Explicit long table. Request $E2 selects offset $44, $61 offset $42.
80:E6E0  16   8   STA $68           ; Read the program through a bank-$84 pointer.
```

### 80:E994

Bank used for fetching a control byte. No text content is included.

```asm
; Source    M   X   Instruction       Interpretation
80:E994   8   8   PEA $8684
80:E997   8   8   PLB               ; DBR temporarily $84.
80:E998   8   8   LDA ($68),Y       ; Read the next byte through $68.
80:E99A   8   8   INY
80:E99B   8   8   PLB               ; Restore $86 from the other byte of the saved literal.
80:E99C   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-pool-f3cf-44.md`
- `docs/parity/native-code/x1/x1-boss-victory.md`
- `docs/parity/native-code/x1/x1-shared-808b90.md`
- `docs/parity/native-code/x1/x1-shared-808a45.md`
- `docs/parity/native-code/x1/x1-shared-80891b.md`
- `docs/parity/native-code/x1/x1-shared-808147.md`
- `docs/parity/native-code/x1/x1-shared-8087a2.md`
- `docs/parity/native-code/x1/x1-shared-8088a2.md`
- `docs/parity/native-code/x1/x1-shared-80b301.md`
- `docs/parity/native-code/x1/x1-pool-f336-12.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-3d.md`
- `docs/parity/native-code/x1/x1-service-828011.md`
- `XSharp/Engine/Games/GameManager.cs`
- `XSharp/Engine/X1IntroPassword.cs`
- `XSharpShared/Engine/Menus/X1PasswordScreen.cs`
- `XSharp.Tests/X1PasswordScreenTests.cs`
- `tools/parity/test_x1_scene_services.py`

## Open questions

- Regression case. Hold $0060 nonzero and verify no countdown. Release it and count 211 subsequent phase visits to the final text request. The stale timer at +$10 remains 60. Change $0060 afterward and verify that the branch at $80:A53C still loops through idle.
- BaseEngine.CanShowIntroPassword checks X1, stage zero and a manager option. CampaignGameManager.OnPlayerTeleportCompleted can load stage selection when the intro password finishes. The later native stage-zero route depends on the sign of $1F7F and reaches an independent terminal loop. Keep these outcomes distinct when testing campaign completion.
- The text worker and scheduler can run while the local phase is idle. Live worker completion, external task replacement, input handling outside this loop and any equivalent behavior in X2 or X3 need separate traces.

# X1 — Death Rogumer Cannon firing order, contact and debris

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. Stage 05 has type 3 ID $50 at (6086,178) and (6190,178), both subtype zero. The ordinary hostile-shot pass precedes the cannon, and the small-effect pass follows it. The cannon attempts shot $13 and smoke $09 independently, even if the eight-shot pool is full. An initial draw miss leaves the shot alive but zeroes +$0E. With no intervening writer, the next player-contact helper returns zero before geometry. Thus the C# test FirstActiveContactAfterInvisibleSpawnExplodesBeforeMovementOrCull injects a result the normal native path suppresses. Native death requests small $38 then up to six $2B records. Each successful fragment consumes one random draw at allocation and two more on initialization. The current C# cannon classes omit these small effects.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Main enemy $0E68 + $40 * i | +$01 | 1 | Even state offset. 0 initializes, 2 counts down or fires, 4 turns. | `87:D3AF`, `87:D559`, `87:D484` |
| Main enemy $0E68 + $40 * i | +$33 | 1 | Wait in body visits. Starts at 1. Reloads to 90 after firing or completing a turn. | `87:D434`, `87:D43D`, `87:D467`, `87:D488` |
| Main enemy $0E68 + $40 * i | +$34 | 1 | Saved attribute bits 1..3, restored on normal frames and copied into child attributes. | `87:D411`, `87:D3E9`, `87:D4A7`, `87:D5B0` |
| Main enemy $0E68 + $40 * i | +$35 | 1 | Preparation latch. Script zero takes 18 advances to reach its terminal flag and fires on the next check. | `87:D427`, `87:D441`, `87:D44D`, `87:D46F` |
| Main enemy $0E68 + $40 * i | +$36 | 1 | Contact sector result. One for codes 4..27, zero otherwise. | `87:D56E`, `87:D58A`, `87:D58F` |
| Main enemy $0E68 + $40 * i | +$11 | 1 | Bit 6 indicates right-facing. The flag controls both muzzle displacement and velocity sign. | `87:D47A`, `87:D4BD`, `87:D50F` |
| Main enemy $0E68 + $40 * i | +$27 | 1 | Initial health 13. After the weapon check a zero low-seven-bit result takes the death branch. | `87:D419`, `87:D3CF` |
| Main enemy $0E68 + $40 * i | +$20 | 2 | Collision descriptor offset $D3E8 in bank $86, with radii 16 and 14. | `87:D42E` |
| WRAM | $0BD3 | 1 | A nonzero player contact byte enables the aiming-sector test when already facing the player. | `87:D566` |
| Hostile projectile $1428 + $40 * i | +$0A | 1 | Hostile ID $13, dispatched from its own pool using a two-byte directory entry. | `87:D49F`, `80:D4F9` |
| Hostile projectile $1428 + $40 * i | +$0B | 1 | Script 2 of inherited assembly $28. The projectile entry consumes this at initialization. | `87:D4B5`, `83:A676` |
| Hostile projectile $1428 + $40 * i | +$0E | 1 | Previous visibility. Dispatch clears bit 7 only. The contact gate rejects zero before motion and the next draw. | `80:D4F7`, `84:9B09`, `82:80D6`, `82:80DD`, `83:A69E` |
| Hostile projectile $1428 + $40 * i | +$1A | 2 | Horizontal 8.8 signed speed $0200 or $FE00. Up to 95 moves precede timeout, totaling 190 pixels. | `87:D4CD`, `87:D4DC`, `83:A692` |
| Hostile projectile $1428 + $40 * i | +$20 | 2 | Collision descriptor offset $D3ED in bank $86 with radii 8 and 5. | `87:D4F4` |
| Hostile projectile $1428 + $40 * i | +$28 | 1 | Spawn clears it and initialization sets it to one. The normal active branch skips the player weapon receiver. | `87:D4B8`, `83:A664`, `83:A684` |
| Hostile projectile $1428 + $40 * i | +$39 | 1 | 96 active visits. Decrement before contact and motion. | `83:A674`, `83:A67D` |
| Small effect $1928 + $20 * i | +$00 | 2 | Activity and state header. Both bytes must be zero for allocation. Activation changes only the low byte. | `82:82D8`, `87:D502`, `87:D59A`, `87:D5D4` |
| Small $09 | +$13 | 1 | Timer for the current record. Script 0 reaches its final two-tick record on advance 24 and releases on advance 25. | `81:F03B`, `81:F047`, `81:F04B` |
| Small $2B | +$0B | 1 | Initial variant bit 7 enables randomized velocity. Low seven bits index a four-byte descriptor. Initialization then stores slot parity as $00 or $20. | `87:D5FA`, `83:F94D`, `83:F980`, `83:F9AC` |
| Small $2B | +$0C | 2 | Optional vertical threshold. The producer zeroes only the low byte. The high byte may depend on prior allocation history. | `87:D5FE`, `83:F9B7`, `83:F9C1` |
| Small $2B | +$1A | 2 | Signed horizontal 8.8 velocity from an eight-word table at $86:E1D5 using random bits 1..3. | `83:F991`, `83:F994` |
| Small $2B | +$1C | 2 | Vertical 8.8 velocity from the independent eight-word table at $86:E1E5. | `83:F99E`, `83:F9A1` |
| Small $38 | +$03 | 1 | First interval 16, then 8. Reload occurs even if the small pool is full. | `87:F48E`, `87:F4D3`, `87:F4D9` |
| Small $38 | +$1E | 2 | Word initialized to 256. Reaching zero restores one, disabling further child attempts after at most 30 opportunities. | `87:F488`, `87:F4CD`, `87:F4E3` |
| WRAM | $1F41 | 1 | A nonzero value retires substate-zero small $38 after its interval logic. | `87:F4E7` |
| WRAM | $0BA6 | 2 | Shared state. Compute three times the old word modulo 65536, store its high byte and add that byte to the old low byte modulo 256. | `84:9089`, `84:9094`, `84:9098`, `84:909B` |
| ROM $86 | $D3F2 | 4 | Byte mapping for random low bits 0..3. Entries $D8, $D9, $DA, $D8 select three distinct fragment variants. | `87:D5F7` |
| ROM $86 | $E185 | 12 | Three four-byte records for variants $58..$5A. Each selects style $34, assembly $28, script 4..6 and order 2. | `83:F95A`, `83:F972`, `83:F977`, `83:F9AE` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F993` | `57 FB` | `80` | `80:FB57` | `80:D55A` | Body ID $50 at $F8F3 + $A0. |
| `80:F7B9` | `53 F8` | `80` | `80:F853` | `80:D4FD` | Hostile ID $13 at $F793 + $26. |
| `80:F3E1` | `84 F4` | `80` | `80:F484` | `80:D36F` | Small ID $09, offset $12. |
| `80:F425` | `22 F5` | `80` | `80:F522` | `80:D36F` | Small ID $2B, offset $56. |
| `80:F43F` | `63 F5` | `80` | `80:F563` | `80:D36F` | Small ID $38, offset $70. |
| `87:D3FF` | `05 D4` | `87` | `87:D405` | `87:D3B1` | Cannon state zero. |
| `87:D401` | `3D D4` | `87` | `87:D43D` | `87:D3B1` | Cannon state two. |
| `87:D403` | `72 D4` | `87` | `87:D472` | `87:D3B1` | Cannon state four. |
| `83:A658` | `5C A6` | `83` | `83:A65C` | `83:A654` | Shot initialization. |
| `83:A65A` | `7D A6` | `83` | `83:A67D` | `83:A654` | Active shot. |
| `87:F4C3` | `C7 F4` | `87` | `87:F4C7` | `87:F4C0` | Small $38 substate zero. |
| `80:FB58` | `AF D3 87` | encoded | `87:D3AF` | `80:FB57` | Body wrapper. |
| `80:F854` | `52 A6 83` | encoded | `83:A652` | `80:F853` | Projectile wrapper. |
| `80:F485` | `F1 EF 81` | encoded | `81:EFF1` | `80:F484` | Smoke wrapper. |
| `80:F523` | `45 F9 83` | encoded | `83:F945` | `80:F522` | Fragment wrapper. |
| `80:F564` | `77 F4 87` | encoded | `87:F477` | `80:F563` | Emitter wrapper. |
| `87:D454` | `92 D4` | `87` | `87:D492` | `87:D453` | Try shot. |
| `87:D457` | `FA D4` | `87` | `87:D4FA` | `87:D456` | Always try smoke next. |
| `87:D3D6` | `92 D5` | `87` | `87:D592` | `87:D3D5` | Try small $38. |
| `87:D3D9` | `C9 D5` | `87` | `87:D5C9` | `87:D3D8` | Try fragments next. |
| `87:D5EC` | `86 90 84` | encoded | `84:9086` | `87:D5EB` | Choose a fragment variant. |
| `83:F98A` | `86 90 84` | encoded | `84:9086` | `83:F989` | Sample horizontal speed. |
| `83:F997` | `86 90 84` | encoded | `84:9086` | `83:F996` | Sample vertical speed. |
| `87:F4DC` | `19 F5` | `87` | `87:F519` | `87:F4DB` | Request small $39. |
| `83:A68D` | `03 9B 84` | encoded | `84:9B03` | `83:A68C` | Check previous visibility before testing contact. |
| `87:D495` | `58 83 82` | encoded | `82:8358` | `87:D494` | Search hostile projectile slots. |
| `87:D4FD` | `D3 82 82` | encoded | `82:82D3` | `87:D4FC` | Search small slots for smoke. |
| `87:D5CF` | `D3 82 82` | encoded | `82:82D3` | `87:D5CE` | Search small slots for fragments. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D24D

Select the hostile-shot pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D24D   8   8   LDX $1F14
80:D250   8   8   BEQ $80:D257      ; A clear scheduler byte runs the normal projectile pass.
80:D252   8   8   JSR $D4C0         ; The alternate path does not imply an ordinary projectile tick.
80:D255   8   8   BRA $80:D25A
```

### 80:D257

Process existing hostile shots.

```asm
; Source    M   X   Instruction       Interpretation
80:D257   8   8   JSR $D4A3         ; This call precedes the body dispatch at $80:D271. A new shot therefore misses this pass.
```

### 80:D267

Select the body pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D267   8   8   LDX $1F15
80:D26A   8   8   BEQ $80:D271      ; With the normal gate open use the active enemy scan.
80:D26C   8   8   JSR $D51D         ; Nonzero selects a different pass.
80:D26F   8   8   BRA $80:D274
```

### 80:D271

Update active enemies.

```asm
; Source    M   X   Instruction       Interpretation
80:D271   8   8   JSR $D500         ; The cannon may create a projectile and a small effect here.
```

### 80:D293

Select the later small-effect pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D293   8   8   LDX $1F17
80:D296   8   8   BEQ $80:D29D      ; Zero selects the ordinary small-effect dispatch.
80:D298   8   8   JSR $D380         ; Nonzero takes the alternate pass.
80:D29B   8   8   BRA $80:D2A0
```

### 80:D29D

Visit small records after the body.

```asm
; Source    M   X   Instruction       Interpretation
80:D29D   8   8   JSR $D35B         ; Fresh smoke and debris can initialize here in the same scheduler update.
```

### 80:D500

Scan 15 main enemy records.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68        ; Start at $0E68.
80:D505  16   8   TCD               ; Direct page follows each record.
80:D506  16   8   SEP #$30          ; Establish byte A and indexes.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Skip inactive slots.
80:D50C   8   8   JSR $D546         ; Enter the body dispatcher.
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; Step $40 bytes.
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505      ; Stop before $1228.
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D546

Resolve the main identity.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Snapshot integer X.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Snapshot integer Y.
80:D550  16   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear visibility bit 7 only.
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A             ; Double the identity.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; ID $50 indexes $80:F993 in the word directory.
```

### 80:FB57

Bridge the body dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:FB57   8   8   JSL $87D3AF       ; Enter the cannon with the main record as direct page.
80:FB5B   8   8   RTS
```

### 87:D3AF

Execute the current action before checking hits.

```asm
; Source    M   X   Instruction       Interpretation
87:D3AF   8   8   LDX $01
87:D3B1   8   8   JSR ($D3FF,X)     ; Index three local words by even +$01.
87:D3B4   8   8   LDA $0F
87:D3B6   8   8   AND #$06
87:D3B8   8   8   CMP #$06
87:D3BA   8   8   BEQ $87:D3C5      ; Skip tracking while both animation bits $06 are set.
87:D3BC   8   8   LDA $01
87:D3BE   8   8   CMP #$04
87:D3C0   8   8   BEQ $87:D3C5      ; Already turning also skips tracking.
87:D3C2   8   8   JSR $D53A         ; Otherwise check facing and the contact sector.
87:D3C5   8   8   LDA $27
87:D3C7   8   8   BEQ $87:D3F3      ; A preexisting zero health byte goes to presentation.
87:D3C9   8   8   JSL $849B43       ; Test incoming player weapons after action processing.
87:D3CD   8   8   BEQ $87:D3E9      ; A zero result restores saved attribute bits.
87:D3CF   8   8   LDA $27
87:D3D1   8   8   AND #$7F
87:D3D3   8   8   BNE $87:D3E1      ; A surviving hit clears attribute bits instead.
87:D3D5   8   8   JSR $D592         ; A lethal result first requests small $38.
87:D3D8   8   8   JSR $D5C9         ; Next request up to six fragments.
87:D3DB   8   8   JSL $84A4AB       ; Only then call the shared centered explosion helper.
87:D3DF   8   8   BRA $87:D3FA      ; Continue to body removal.
```

### 87:D3E1

Clear attribute bits on a surviving hit.

```asm
; Source    M   X   Instruction       Interpretation
87:D3E1   8   8   LDA #$F1
87:D3E3   8   8   AND $11
87:D3E5   8   8   STA $11           ; Mask out bits 1 through 3.
87:D3E7   8   8   BRA $87:D3EF      ; Join player contact.
```

### 87:D3E9

Restore attributes, test contact and submit the body.

```asm
; Source    M   X   Instruction       Interpretation
87:D3E9   8   8   LDA $34
87:D3EB   8   8   ORA $11
87:D3ED   8   8   STA $11           ; Restore saved low attribute bits.
87:D3EF   8   8   JSL $849B03       ; Run the shared player-contact helper.
87:D3F3   8   8   JSL $8280B4       ; Update visibility after contact.
87:D3F7   8   8   JMP $D3FE         ; Bypass retirement.
```

### 87:D3FA

Finish a lethal body hit.

```asm
; Source    M   X   Instruction       Interpretation
87:D3FA   8   8   JSL $828398       ; Clear this record through the short shared release path.
87:D3FE   8   8   RTL               ; Return to the main ID veneer.
```

### 87:D405

Initialize the cannon.

```asm
; Source    M   X   Instruction       Interpretation
87:D405   8   8   JSL $82827D       ; Common setup chooses phase 2 and assembly $28.
87:D409   8   8   LDA $11
87:D40B   8   8   ORA #$10
87:D40D   8   8   STA $11           ; Set bit 4 in the body attributes.
87:D40F   8   8   AND #$0E
87:D411   8   8   STA $34           ; Save mask $0E for later restoration.
87:D413   8   8   JSL $879ED4       ; Initially face right when player X is at least body X.
87:D417   8   8   LDA #$0D
87:D419   8   8   STA $27           ; Install 13 health.
87:D41B   8   8   LDA #$01
87:D41D   8   8   STA $28           ; Select damage row 1.
87:D41F   8   8   LDA #$03
87:D421   8   8   STA $26           ; Set contact damage 3.
87:D423   8   8   LDA #$04
87:D425   8   8   STA $12           ; Set presentation order 4.
87:D427   8   8   STZ $35           ; Clear the preparation latch.
87:D429   8   8   REP #$20
87:D42B  16   8   LDA #$D3E8
87:D42E  16   8   STA $20           ; Use collider offset $D3E8 in the data bank.
87:D430  16   8   SEP #$20
87:D432   8   8   LDA #$01
87:D434   8   8   STA $33           ; One active update until preparation starts.
87:D436   8   8   LDA #$01
87:D438   8   8   JSL $848F07       ; Start closed script 1.
87:D43C   8   8   RTS
```

### 82:827D

Resolve assembly and attribute indices for an enemy.

```asm
; Source    M   X   Instruction       Interpretation
82:827D   8   8   LDA #$02
82:827F   8   8   STA $01           ; Select state 2.
82:8281   8   8   LDA #$03
82:8283   8   8   STA $28
82:8285   8   8   LDA $0A
82:8287   8   8   DEC A             ; Convert one-based ID to a zero-based index.
82:8288   8   8   ASL A             ; Two bytes per definition. ID $50 gives offset $9E.
82:8289   8   8   TAX
82:828A   8   8   LDA $A5E4,X       ; $86:A682 contains assembly $28.
82:828D   8   8   STA $16
82:828F   8   8   LDA $A5E5,X       ; $86:A683 supplies index $34 for the two live tables.
82:8292   8   8   TAX
82:8293   8   8   LDA $7F8200,X
82:8297   8   8   STA $18           ; Store the first indexed value.
82:8299   8   8   LDA $7F8300,X
82:829D   8   8   STA $11           ; Store the initial attribute byte.
82:829F   8   8   STZ $30
82:82A1   8   8   REP #$20
82:82A3  16   8   STZ $1A           ; Zero three movement words.
82:82A5  16   8   STZ $1C
82:82A7  16   8   STZ $1E
82:82A9  16   8   SEP #$20
82:82AB   8   8   RTL
```

### 87:D43D

Count down and attempt both children.

```asm
; Source    M   X   Instruction       Interpretation
87:D43D   8   8   DEC $33
87:D43F   8   8   BNE $87:D471      ; Only expiry advances the firing script.
87:D441   8   8   LDA $35
87:D443   8   8   BNE $87:D44F      ; A set latch keeps the current script.
87:D445   8   8   LDA #$00
87:D447   8   8   JSL $848F07       ; Select script zero on first expiry.
87:D44B   8   8   LDA #$01
87:D44D   8   8   STA $35           ; Remember preparation across visits.
87:D44F   8   8   LDA $0F
87:D451   8   8   BPL $87:D45C      ; A clear terminal bit advances the timer instead.
87:D453   8   8   JSR $D492         ; Attempt shot allocation.
87:D456   8   8   JSR $D4FA         ; Attempt smoke regardless of the prior result.
87:D459   8   8   JMP $D465         ; Both failures and successes lead to reload.
```

### 87:D45C

Keep the firing action alive.

```asm
; Source    M   X   Instruction       Interpretation
87:D45C   8   8   INC $33           ; Restore the just-expired wait to one.
87:D45E   8   8   JSL $848EEA       ; Advance a script tick. The terminal check is on the next entry.
87:D462   8   8   JMP $D471
```

### 87:D465

Reload on a terminal record.

```asm
; Source    M   X   Instruction       Interpretation
87:D465   8   8   LDA #$5A
87:D467   8   8   STA $33           ; Set the wait to 90.
87:D469   8   8   LDA #$01
87:D46B   8   8   JSL $848F07       ; Restart script 1.
87:D46F   8   8   STZ $35           ; Clear preparation.
87:D471   8   8   RTS
```

### 87:D472

Finish a turn when the current flags are negative.

```asm
; Source    M   X   Instruction       Interpretation
87:D472   8   8   LDA $0F
87:D474   8   8   BPL $87:D48D      ; Otherwise take one animation step.
87:D476   8   8   LDA $11
87:D478   8   8   EOR #$40          ; Toggle facing bit 6.
87:D47A   8   8   STA $11
87:D47C   8   8   LDA #$01
87:D47E   8   8   JSL $848F07       ; Restart the closed script.
87:D482   8   8   LDA #$02
87:D484   8   8   STA $01           ; Resume state 2.
87:D486   8   8   LDA #$5A
87:D488   8   8   STA $33           ; Reload 90 even though no shot was emitted.
87:D48A   8   8   JMP $D491
```

### 87:D48D

Advance an unfinished turn.

```asm
; Source    M   X   Instruction       Interpretation
87:D48D   8   8   JSL $848EEA       ; Four eight-tick records precede the terminal marker. The next check flips facing.
87:D491   8   8   RTS
```

### 87:D53A

Compare player X against body X.

```asm
; Source    M   X   Instruction       Interpretation
87:D53A   8   8   REP #$20
87:D53C  16   8   LDA $0BAD
87:D53F  16   8   SEC
87:D540  16   8   SBC $05
87:D542  16   8   BCC $87:D54E      ; Unsigned borrow selects the player-left branch. Equality follows the right branch.
87:D544  16   8   LDA $11
87:D546  16   8   AND #$0040
87:D549  16   8   BNE $87:D564      ; Right-facing passes to the contact gate.
87:D54B  16   8   JMP $D555         ; A mismatch starts turning.
```

### 87:D54E

Handle the left comparison or start a turn.

```asm
; Source    M   X   Instruction       Interpretation
87:D54E  16   8   LDA $11
87:D550  16   8   AND #$0040
87:D553  16   8   BEQ $87:D564      ; Left-facing also passes when the player is left.
87:D555  16   8   SEP #$20
87:D557   8   8   LDA #$04
87:D559   8   8   STA $01           ; Request state 4.
87:D55B   8   8   LDA #$01
87:D55D   8   8   JSL $848F07       ; Start script 1 without flipping immediately.
87:D561   8   8   JMP $D575
```

### 87:D564

Apply the contact-sector result.

```asm
; Source    M   X   Instruction       Interpretation
87:D564  16   8   SEP #$20
87:D566   8   8   LDA $0BD3
87:D569   8   8   BEQ $87:D575      ; Zero player contact flags skip the sector test.
87:D56B   8   8   JSR $D576         ; Classify the player direction.
87:D56E   8   8   LDA $36
87:D570   8   8   BNE $87:D575      ; A nonzero result leaves facing unchanged.
87:D572   8   8   JMP $D555         ; Other sectors start a turn.
```

### 87:D575

Return after tracking.

```asm
; Source    M   X   Instruction       Interpretation
87:D575   8   8   RTS               ; State processing is complete.
```

### 87:D576

Compare the bounded direction code.

```asm
; Source    M   X   Instruction       Interpretation
87:D576   8   8   JSL $84A07C       ; Use the shared 32-direction calculation.
87:D57A   8   8   CMP #$04
87:D57C   8   8   BMI $87:D58F      ; In the 0..31 domain, reject codes below 4.
87:D57E   8   8   CMP #$1C
87:D580   8   8   BPL $87:D58F      ; Reject codes 28 through 31.
87:D582   8   8   LDA #$01
87:D584   8   8   JSL $848F07       ; Codes 4..27 restart script 1.
87:D588   8   8   LDA #$01
87:D58A   8   8   STA $36           ; Return the accepted-sector flag via +$36.
87:D58C   8   8   JMP $D591
```

### 87:D58F

Reject the remaining sectors.

```asm
; Source    M   X   Instruction       Interpretation
87:D58F   8   8   STZ $36           ; Clear +$36.
87:D591   8   8   RTS
```

### 87:D492

Request a hostile projectile and set up a right-facing shot.

```asm
; Source    M   X   Instruction       Interpretation
87:D492   8   8   REP #$10
87:D494   8  16   JSL $828358       ; Search the hostile pool with wide X.
87:D498   8  16   BNE $87:D4F7      ; Failure skips all projectile writes.
87:D49A   8  16   INC $0000,X       ; Activate the low header byte.
87:D49D   8  16   LDA #$13
87:D49F   8  16   STA $000A,X       ; Assign ID $13.
87:D4A2   8  16   LDA $18
87:D4A4   8  16   STA $0018,X       ; Copy the body table value.
87:D4A7   8  16   LDA $34
87:D4A9   8  16   ORA $11
87:D4AB   8  16   STA $0011,X       ; Combine saved and current attributes.
87:D4AE   8  16   LDA $16
87:D4B0   8  16   STA $0016,X       ; Inherit assembly $28.
87:D4B3   8  16   LDA #$02
87:D4B5   8  16   STA $000B,X       ; Select script 2.
87:D4B8   8  16   STZ $0028,X       ; Clear +$28 temporarily. Initialization overwrites it.
87:D4BB   8  16   REP #$20
87:D4BD  16  16   LDA $11
87:D4BF  16  16   AND #$0040
87:D4C2  16  16   BEQ $87:D4D3      ; A clear facing bit selects negative displacement.
87:D4C4  16  16   LDA #$0020
87:D4C7  16  16   STA $0000         ; Set the horizontal offset to +32 pixels.
87:D4CA  16  16   LDA #$0200
87:D4CD  16  16   STA $001A,X       ; Set signed 8.8 speed +2.
87:D4D0  16  16   JMP $D4DF
```

### 87:D4D3

Place a left or right shot at the muzzle.

```asm
; Source    M   X   Instruction       Interpretation
87:D4D3  16  16   LDA #$FFE0
87:D4D6  16  16   STA $0000         ; Set offset -32 on left-facing entry.
87:D4D9  16  16   LDA #$FE00
87:D4DC  16  16   STA $001A,X       ; Set signed 8.8 speed -2.
87:D4DF  16  16   LDA $05           ; Both directions join here.
87:D4E1  16  16   CLC
87:D4E2  16  16   ADC $0000
87:D4E5  16  16   STA $0005,X       ; Store integer X. The preceding fraction is untouched.
87:D4E8  16  16   LDA $08
87:D4EA  16  16   SEC
87:D4EB  16  16   SBC #$0002        ; Use integer Y minus two.
87:D4EE  16  16   STA $0008,X
87:D4F1  16  16   LDA #$D3ED
87:D4F4  16  16   STA $0020,X       ; Store collider offset $D3ED.
```

### 87:D4F7

Normalize shot allocation status.

```asm
; Source    M   X   Instruction       Interpretation
87:D4F7  16  16   SEP #$30          ; Restore both byte widths on success or exhaustion. A is already narrow on failure.
87:D4F9   8   8   RTS
```

### 82:8358

Scan the hostile projectile pool.

```asm
; Source    M   X   Instruction       Interpretation
82:8358   8  16   REP #$30
82:835A  16  16   LDX #$1428        ; First of eight $40-byte records.
82:835D  16  16   LDA $0000,X       ; A free record must have both header bytes zero.
82:8360  16  16   BEQ $82:833B      ; Return the full address in X and Z set.
82:8362  16  16   TXA
82:8363  16  16   CLC
82:8364  16  16   ADC #$0040        ; Advance one record.
82:8367  16  16   TAX
82:8368  16  16   CPX #$1628
82:836B  16  16   BCC $82:835D      ; Stop before $1628.
82:836D  16  16   SEP #$20
82:836F   8  16   LDA #$01          ; A=1 returns Z clear on exhaustion.
82:8371   8  16   RTL
```

### 80:D4A3

Dispatch the same eight records.

```asm
; Source    M   X   Instruction       Interpretation
80:D4A3   8   8   REP #$20
80:D4A5  16   8   LDA #$1428        ; Start at $1428.
80:D4A8  16   8   TCD               ; Install the record as direct page.
80:D4A9  16   8   SEP #$30
80:D4AB   8   8   LDA $00
80:D4AD   8   8   BEQ $80:D4B2      ; Skip an inactive low byte.
80:D4AF   8   8   JSR $D4E9         ; Run the projectile dispatcher.
80:D4B2   8   8   REP #$21
80:D4B4  16   8   TDC
80:D4B5  16   8   ADC #$0040        ; Advance by $40.
80:D4B8  16   8   CMP #$1628
80:D4BB  16   8   BCC $80:D4A8      ; Exclude the bound $1628.
80:D4BD  16   8   SEP #$30
80:D4BF   8   8   RTS
```

### 80:D4E9

Preserve the previous visibility result for collision.

```asm
; Source    M   X   Instruction       Interpretation
80:D4E9   8   8   REP #$20
80:D4EB  16   8   LDA $05
80:D4ED  16   8   STA $22           ; Snapshot X.
80:D4EF  16   8   LDA $08
80:D4F1  16   8   STA $24           ; Snapshot Y.
80:D4F3  16   8   SEP #$20
80:D4F5   8   8   LDA #$80
80:D4F7   8   8   TRB $0E           ; Remove bit 7 of +$0E. A prior $81 becomes $01, a miss remains zero.
80:D4F9   8   8   LDA $0A
80:D4FB   8   8   ASL A
80:D4FC   8   8   TAX
80:D4FD   8   8   JMP ($F793,X)     ; Index the local word directory by twice projectile ID.
```

### 80:F853

Bridge hostile ID $13.

```asm
; Source    M   X   Instruction       Interpretation
80:F853   8   8   JSL $83A652       ; Call the independent projectile handler.
80:F857   8   8   RTS
```

### 83:A652

Select projectile state.

```asm
; Source    M   X   Instruction       Interpretation
83:A652   8   8   LDX $01
83:A654   8   8   JSR ($A658,X)     ; Dispatch by offset 0 or 2 at $83:A658.
83:A657   8   8   RTL
```

### 83:A65C

Initialize before testing visibility.

```asm
; Source    M   X   Instruction       Interpretation
83:A65C   8   8   LDA #$02
83:A65E   8   8   STA $01           ; Select active phase 2.
83:A660   8   8   STA $27           ; Set health 2.
83:A662   8   8   LDA #$01
83:A664   8   8   STA $28           ; Set +$28 to one, bypassing the optional weapon test.
83:A666   8   8   LDA #$02
83:A668   8   8   STA $26           ; Set contact damage 2.
83:A66A   8   8   LDA #$02
83:A66C   8   8   STA $12           ; Set presentation order 2.
83:A66E   8   8   JSL $8280B4       ; Draw once without retiring on failure.
83:A672   8   8   LDA #$60
83:A674   8   8   STA $39           ; Initialize a 96-visit countdown.
83:A676   8   8   LDA $0B
83:A678   8   8   JSL $848F07       ; Load the inherited script selector.
83:A67C   8   8   RTS
```

### 83:A67D

Check the timeout before contact.

```asm
; Source    M   X   Instruction       Interpretation
83:A67D   8   8   DEC $39           ; Decrement the active countdown.
83:A67F   8   8   BNE $83:A684      ; A nonzero remainder admits collision.
83:A681   8   8   JMP $A6A5         ; Expiry skips motion and goes to the impact path.
```

### 83:A684

Check contact, then move and cull.

```asm
; Source    M   X   Instruction       Interpretation
83:A684   8   8   LDA $28
83:A686   8   8   BNE $83:A68C      ; Nonzero +$28 skips the player weapon receiver.
83:A688   8   8   JSL $849B43
83:A68C   8   8   JSL $849B03       ; The shared player-contact helper checks the previous visibility byte first.
83:A690   8   8   BNE $83:A6A5      ; A nonzero result triggers impact before movement.
83:A692   8   8   JSL $82823E       ; Integrate signed horizontal speed.
83:A696   8   8   JSL $848EEA       ; Advance the animation.
83:A69A   8   8   JSL $8280B4       ; Refresh visibility at the new position.
83:A69E   8   8   LDA $0E
83:A6A0   8   8   BNE $83:A6B3      ; Visible shots survive.
83:A6A2   8   8   JMP $A6AF         ; A failed active draw bypasses the explosion.
```

### 83:A6A5

Select impact behavior and clear the projectile.

```asm
; Source    M   X   Instruction       Interpretation
83:A6A5   8   8   LDA $16
83:A6A7   8   8   CMP #$28
83:A6A9   8   8   BNE $83:A6AF      ; Only assembly $28 requests the centered explosion.
83:A6AB   8   8   JSL $84A4AB       ; Request the shared impact.
83:A6AF   8   8   JSL $8283A3       ; Release the hostile record.
83:A6B3   8   8   RTS
```

### 82:80B4

Evaluate the unsigned draw window.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020
82:80C0  16   8   CMP #$0140
82:80C3  16   8   BCS $82:80D4      ; Fail if unsigned X minus scroll plus 32 is at least 320.
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010
82:80CF  16   8   CMP #$0100
82:80D2  16   8   BCC $82:80D9      ; Y minus scroll plus 16 must be below 256.
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; Clear the entire visibility byte on a failed window check.
82:80D8   8   8   RTL
```

### 82:80D9

Record a successful draw-window test.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Write $81 before choosing the presentation queue.
```

### 84:9B03

Gate a shot's player-contact check.

```asm
; Source    M   X   Instruction       Interpretation
84:9B03   8   8   REP #$10
84:9B05   8  16   LDA $27
84:9B07   8  16   BEQ $84:9B79      ; Zero health returns through the companion zero-result exit.
84:9B09   8  16   LDA $0E
84:9B0B   8  16   BEQ $84:9B3E      ; Zero prior visibility jumps directly to a no-hit result.
84:9B0D   8  16   LDA $1F0C
84:9B10   8  16   BNE $84:9B3E      ; A global gate can also reject contact before overlap tests.
```

### 84:9B3E

Return no player hit.

```asm
; Source    M   X   Instruction       Interpretation
84:9B3E   8  16   SEP #$10          ; Restore byte indexes.
84:9B40   8   8   LDA #$00          ; Return zero and Z set to the caller at $83:A690.
84:9B42   8   8   RTL
```

### 84:9B79

Return no hit with zero health.

```asm
; Source    M   X   Instruction       Interpretation
84:9B79   8  16   SEP #$30          ; Restore byte registers before the zero result.
84:9B7B   8   8   LDA #$00
84:9B7D   8   8   RTL
```

### 87:D4FA

Attempt independent smoke allocation.

```asm
; Source    M   X   Instruction       Interpretation
87:D4FA   8   8   REP #$20          ; Widen A before the long call.
87:D4FC  16   8   JSL $8282D3       ; The allocator returns byte A and 16-bit X.
```

### 87:D500

Spawn small effect $09.

```asm
; Source    M   X   Instruction       Interpretation
87:D500   8  16   BNE $87:D537      ; On exhaustion skip smoke without affecting reload.
87:D502   8  16   INC $0000,X       ; Activate the selected slot.
87:D505   8  16   LDA #$09
87:D507   8  16   STA $000A,X       ; Set small identity $09.
87:D50A   8  16   STZ $000B,X       ; Variant zero selects stationary smoke.
87:D50D   8  16   REP #$20
87:D50F  16  16   LDA $11
87:D511  16  16   AND #$0040
87:D514  16  16   BEQ $87:D51F      ; Clear bit 6 takes the left displacement.
87:D516  16  16   LDA #$0020
87:D519  16  16   STA $0000         ; Set +32 for right.
87:D51C  16  16   JMP $D525
```

### 87:D51F

Set smoke integer coordinates.

```asm
; Source    M   X   Instruction       Interpretation
87:D51F  16  16   LDA #$FFE0
87:D522  16  16   STA $0000         ; Use -32 on the left.
87:D525  16  16   LDA $05
87:D527  16  16   CLC
87:D528  16  16   ADC $0000
87:D52B  16  16   STA $0005,X       ; Both paths place smoke at the shot's integer muzzle X.
87:D52E  16  16   LDA $08
87:D530  16  16   SEC
87:D531  16  16   SBC #$0002
87:D534  16  16   STA $0008,X       ; Use the same Y minus two.
```

### 87:D537

Normalize smoke return widths.

```asm
; Source    M   X   Instruction       Interpretation
87:D537  16  16   SEP #$30          ; Failure enters with byte A. Both exits restore byte indexes.
87:D539   8   8   RTS
```

### 82:82D3

Allocate from the shared small-effect pool.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3  16   8   REP #$30          ; Normalize both registers to 16 bits. Smoke enters M16/X8. Death allocations enter M8/X16.
82:82D5  16  16   LDX #$1928        ; First record at $1928.
82:82D8  16  16   LDA $0000,X
82:82DB  16  16   BEQ $82:833B      ; Both header bytes must be zero.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Advance $20 bytes.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08
82:82E6  16  16   BCC $82:82D8      ; Search 31 records through $1CE8 inclusive.
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; Report exhaustion.
82:82EC   8  16   RTL
```

### 82:833B

Return either allocation success.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z, leaving indexes wide.
82:833D   8  16   RTL
```

### 80:D35B

Dispatch the small pool after enemies.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928
80:D360  16   8   TCD               ; Use each record as direct page.
80:D361  16   8   SEP #$30          ; Restore byte mode on every dispatch.
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Ignore inactive slots.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear display bit 7.
80:D36B   8   8   LDA $0A
80:D36D   8   8   ASL A
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Read a local pointer at twice the small identity.
80:D372   8   8   REP #$21          ; Called handlers may leave wide indexes. Traversal does not index until the next mode reset.
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020        ; Increase direct page by 32 bytes.
80:D378  16   8   CMP #$1D08
80:D37B  16   8   BCC $80:D360      ; Stop before $1D08.
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:F484

Bridge small $09.

```asm
; Source    M   X   Instruction       Interpretation
80:F484   8   8   JSL $81EFF1       ; Enter the smoke controller.
80:F488   8   8   RTS
```

### 81:EFF1

Initialize the stationary smoke path.

```asm
; Source    M   X   Instruction       Interpretation
81:EFF1   8   8   LDA $01
81:EFF3   8   8   BNE $81:F03B      ; Subsequent visits advance the script directly.
81:EFF5   8   8   INC $01           ; Set state 1.
81:EFF7   8   8   STZ $18
81:EFF9   8   8   LDA $0BB9
81:EFFC   8   8   AND #$30
81:EFFE   8   8   ORA #$04
81:F000   8   8   STA $11           ; Combine player attributes masked by $30 with bit 2.
81:F002   8   8   LDA #$17
81:F004   8   8   STA $16           ; Select assembly $17.
81:F006   8   8   LDA #$FF
81:F008   8   8   STA $12
81:F00A   8   8   LDA #$78
81:F00C   8   8   STA $1E           ; Write $78, which the cannon variant does not use as its lifetime.
81:F00E   8   8   LDA $0B
81:F010   8   8   AND #$7F
81:F012   8   8   JSL $848F07       ; Load script zero.
81:F016   8   8   LDA $0B
81:F018   8   8   BPL $81:F03B      ; The nonnegative variant advances immediately on its first visit.
```

### 81:F03B

Retire smoke from the animation timer.

```asm
; Source    M   X   Instruction       Interpretation
81:F03B   8   8   JSL $848EEA       ; Advance before testing the marker.
81:F03F   8   8   LDA $0B
81:F041   8   8   BMI $81:F05B      ; Negative variants have another motion path.
81:F043   8   8   LDA $0F
81:F045   8   8   BPL $81:F057      ; Present while bit 7 is clear.
81:F047   8   8   LDA $13
81:F049   8   8   CMP #$01
81:F04B   8   8   BEQ $81:F053      ; On the final record retire when one tick remains.
81:F04D   8   8   BRA $81:F057      ; Otherwise present. No fallthrough into $81:F04F here.
```

### 81:F053

Release stationary smoke.

```asm
; Source    M   X   Instruction       Interpretation
81:F053   8   8   JML $828398       ; Clear the small record on visit 25 of an uninterrupted run.
```

### 81:F057

Submit stationary smoke.

```asm
; Source    M   X   Instruction       Interpretation
81:F057   8   8   JML $8280B4       ; Present without integrating velocity.
```

### 87:D592

Reserve the primary death effect before debris.

```asm
; Source    M   X   Instruction       Interpretation
87:D592   8   8   REP #$10
87:D594   8  16   JSL $8282D3       ; Request one small record.
87:D598   8  16   BNE $87:D5C6      ; Failure returns to the caller, which still invokes the fragment loop.
87:D59A   8  16   INC $0000,X
87:D59D   8  16   LDA #$38
87:D59F   8  16   STA $000A,X       ; Assign $38.
87:D5A2   8  16   REP #$20
87:D5A4  16  16   LDA $05
87:D5A6  16  16   STA $0005,X       ; Copy integer body X.
87:D5A9  16  16   LDA $08
87:D5AB  16  16   STA $0008,X       ; Copy integer body Y.
87:D5AE  16  16   SEP #$20
87:D5B0   8  16   LDA $34
87:D5B2   8  16   ORA $11
87:D5B4   8  16   STA $0011,X       ; Restore original attribute bits for this effect.
87:D5B7   8  16   LDA #$00
87:D5B9   8  16   STA $0002,X       ; Choose substate zero.
87:D5BC   8  16   LDA #$02
87:D5BE   8  16   STA $000B,X       ; Variant 2 indexes the four-byte descriptor at $86:E402.
87:D5C1   8  16   LDA #$01
87:D5C3   8  16   STA $000C,X       ; Enable periodic child requests.
87:D5C6   8  16   SEP #$10          ; Restore byte indexes.
87:D5C8   8   8   RTS
```

### 87:D5C9

Request at most six small $2B fragments.

```asm
; Source    M   X   Instruction       Interpretation
87:D5C9   8   8   REP #$10
87:D5CB   8  16   LDY #$0006        ; Use a 16-bit loop count of six.
87:D5CE   8  16   JSL $8282D3       ; The small pool scan preserves Y.
87:D5D2   8  16   BNE $87:D604      ; The first failure stops all remaining requests before drawing another random value.
87:D5D4   8  16   INC $0000,X
87:D5D7   8  16   LDA #$2B
87:D5D9   8  16   STA $000A,X       ; Assign fragment identity $2B.
87:D5DC   8  16   REP #$20
87:D5DE  16  16   LDA $05
87:D5E0  16  16   STA $0005,X       ; Copy body X.
87:D5E3  16  16   LDA $08
87:D5E5  16  16   STA $0008,X       ; Copy body Y.
87:D5E8  16  16   SEP #$20
87:D5EA   8  16   PHY               ; Save the remaining count before using Y as a table index.
87:D5EB   8  16   JSL $849086       ; Consume one random value for each allocated slot.
87:D5EF   8  16   REP #$20
87:D5F1  16  16   AND #$0003        ; Keep two low bits.
87:D5F4  16  16   TAY
87:D5F5  16  16   SEP #$20
87:D5F7   8  16   LDA $D3F2,Y       ; Read one of $D8,$D9,$DA,$D8 in bank $86.
87:D5FA   8  16   STA $000B,X       ; Store the full variant including bit 7.
87:D5FD   8  16   PLY               ; Restore the loop count.
87:D5FE   8  16   STZ $000C,X       ; Clear the low byte of the fragment's vertical threshold only.
87:D601   8  16   DEY
87:D602   8  16   BNE $87:D5CE      ; Repeat until six records succeed.
87:D604   8  16   SEP #$10          ; Return with byte indexes.
87:D606   8   8   RTS
```

### 84:9086

Advance the shared random state once.

```asm
; Source    M   X   Instruction       Interpretation
84:9086   8  16   PHP               ; Preserve entry flags. The producer uses M8/X16, fragment initialization uses M16/X16.
84:9087   8  16   REP #$20
84:9089  16  16   LDA $0BA6
84:908C  16  16   ASL A             ; Double the 16-bit state.
84:908D  16  16   CLC
84:908E  16  16   ADC $0BA6         ; Add the original word modulo 65536.
84:9091  16  16   XBA               ; Exchange accumulator bytes to expose the product's high byte.
84:9092  16  16   SEP #$20
84:9094   8  16   STA $0BA7         ; Replace the state high byte.
84:9097   8  16   CLC
84:9098   8  16   ADC $0BA6         ; Add the original low byte with carry clear.
84:909B   8  16   STA $0BA6         ; Store the low result that feeds the caller's mask.
84:909E   8  16   PLP               ; Restore the saved status.
```

### 84:909F

Return the random result.

```asm
; Source    M   X   Instruction       Interpretation
84:909F   8  16   RTL               ; The low byte is consumed on both reviewed paths. RTL itself ignores M and X.
```

### 80:F522

Bridge small $2B.

```asm
; Source    M   X   Instruction       Interpretation
80:F522   8   8   JSL $83F945       ; Enter the fragment handler.
```

### 80:F526

Return from fragment initialization.

```asm
; Source    M   X   Instruction       Interpretation
80:F526   8  16   RTS               ; Initial script selection can leave X wide. The next small record dispatch resets it.
```

### 83:F945

Convert a fragment variant into two independently sampled velocities.

```asm
; Source    M   X   Instruction       Interpretation
83:F945   8   8   LDA $01
83:F947   8   8   BNE $83:F9B5      ; Only state zero takes this path.
83:F949   8   8   INC $01           ; Latch initialized state.
83:F94B   8   8   REP #$30
83:F94D  16  16   LDA $0B
83:F94F  16  16   AND #$007F        ; Remove the high flag from the low byte of the wide read.
83:F952  16  16   ASL A
83:F953  16  16   ASL A
83:F954  16  16   TAY               ; Multiply the seven-bit selector by four to index $86:E025.
83:F955  16  16   SEP #$20
83:F957   8  16   LDA #$00
83:F959   8  16   XBA               ; Clear the hidden accumulator byte before TAX.
83:F95A   8  16   LDA $E025,Y       ; Selectors $58..$5A address records $E185, $E189 and $E18D.
83:F95D   8  16   TAX
83:F95E   8  16   LDA $7F8200,X
83:F962   8  16   STA $18           ; Read the live style entry.
83:F964   8  16   LDA $11
83:F966   8  16   AND #$70
83:F968   8  16   STA $11
83:F96A   8  16   LDA $7F8300,X
83:F96E   8  16   AND #$0F
83:F970   8  16   TSB $11           ; Merge the low attribute nibble.
83:F972   8  16   LDA $E028,Y
83:F975   8  16   STA $12           ; Install presentation order.
83:F977   8  16   LDA $E026,Y
83:F97A   8  16   STA $16           ; Select assembly $28 for these variants.
83:F97C   8  16   STZ $10           ; Clear the alternation counter.
83:F97E   8  16   REP #$20
83:F980  16  16   BIT $0A           ; A 16-bit BIT on +$0A tests bit 7 of +$0B through N.
83:F982  16  16   BPL $83:F9A3      ; All four producer choices carry that flag, so this skip is not taken.
83:F984  16  16   LDA #$0030
83:F987  16  16   STA $1E           ; Set the vertical acceleration byte to $30 and the horizontal term to zero.
83:F989  16  16   JSL $849086       ; First additional random draw, for horizontal speed.
83:F98D  16  16   AND #$000E        ; Choose an even offset from 0 through 14.
83:F990  16  16   TAX
83:F991  16  16   LDA $E1D5,X
83:F994  16  16   STA $1A           ; Store signed horizontal speed.
83:F996  16  16   JSL $849086       ; Second additional draw, for vertical speed.
83:F99A  16  16   AND #$000E
83:F99D  16  16   TAX
83:F99E  16  16   LDA $E1E5,X
83:F9A1  16  16   STA $1C           ; Store upward speed.
83:F9A3  16  16   TDC
83:F9A4  16  16   SEC
83:F9A5  16  16   SBC #$1928        ; Subtract the pool base from the record address.
83:F9A8  16  16   SEP #$20
83:F9AA   8  16   AND #$20
83:F9AC   8  16   STA $0B           ; Replace the consumed variant with $00 or $20 according to slot parity.
83:F9AE   8  16   LDA $E027,Y       ; Use the retained Y offset for script 4, 5 or 6.
83:F9B1   8  16   JML $848F07       ; Initialize that script without moving on this visit.
```

### 83:F9B5

Check fragment threshold and retirement before movement.

```asm
; Source    M   X   Instruction       Interpretation
83:F9B5   8   8   REP #$20
83:F9B7  16   8   LDA $0C           ; This is a word read, even though the creator clears only +$0C.
83:F9B9  16   8   BEQ $83:F9CC      ; Skip the vertical threshold if the entire word is zero.
83:F9BB  16   8   CMP $08
83:F9BD  16   8   BCS $83:F9CC      ; Also skip it unless integer Y has exceeded the unsigned threshold.
83:F9BF  16   8   STA $08           ; Clamp Y to the threshold.
83:F9C1  16   8   STZ $0C           ; Clear both threshold bytes.
83:F9C3  16   8   LDA $1C
83:F9C5  16   8   EOR #$FFFF
83:F9C8  16   8   INC A
83:F9C9  16   8   LSR A
83:F9CA  16   8   STA $1C           ; Store the logical right shift of the negated vertical velocity.
83:F9CC  16   8   SEP #$20
83:F9CE   8   8   INC $10           ; Increment the alternation counter.
83:F9D0   8   8   JSL $82806E       ; Check the wider pre-move window.
83:F9D4   8   8   BCC $83:F9DA      ; Carry clear permits movement.
83:F9D6   8   8   JML $828398       ; Otherwise retire immediately.
```

### 83:F9DA

Update fragments and alternate submission.

```asm
; Source    M   X   Instruction       Interpretation
83:F9DA   8   8   JSL $828174       ; Accelerate and integrate.
83:F9DE   8   8   JSL $848EEA       ; Advance the script even on a skipped display visit.
83:F9E2   8   8   LDA $10
83:F9E4   8   8   LSR A             ; Carry holds counter bit zero.
83:F9E5   8   8   LDX $0B
83:F9E7   8   8   BEQ $83:F9ED      ; Even-numbered pool slots use the opposite parity.
83:F9E9   8   8   BCS $83:F9F3      ; Odd slots skip odd counter values.
83:F9EB   8   8   BRA $83:F9EF      ; Otherwise present.
```

### 83:F9ED

Submit even slots on odd counters.

```asm
; Source    M   X   Instruction       Interpretation
83:F9ED   8   8   BCC $83:F9F3      ; Even slots skip even counters.
83:F9EF   8   8   JML $8280B4       ; Tail-call the presentation service.
```

### 83:F9F3

Return without presentation.

```asm
; Source    M   X   Instruction       Interpretation
83:F9F3   8   8   RTL               ; Motion was already integrated.
```

### 80:F563

Bridge small $38.

```asm
; Source    M   X   Instruction       Interpretation
80:F563   8   8   JSL $87F477       ; Call the primary death effect.
80:F567   8   8   RTS
```

### 87:F477

Start the secondary emitter.

```asm
; Source    M   X   Instruction       Interpretation
87:F477   8   8   LDA $01
87:F479   8   8   BNE $87:F4BE      ; Subsequent visits dispatch by +$02.
87:F47B   8   8   INC $01           ; Advance to state one.
87:F47D   8   8   LDA $02
87:F47F   8   8   CMP #$02
87:F481   8   8   BEQ $87:F48A      ; Only substate 2 skips the lifetime word assignment. This cannon supplied zero.
87:F483   8   8   REP #$20
87:F485  16   8   LDA #$0100
87:F488  16   8   STA $1E           ; Initialize the 16-bit counter to 256.
87:F48A  16   8   SEP #$20
87:F48C   8   8   LDA #$10
87:F48E   8   8   STA $03           ; First child attempt follows 16 countdown visits.
87:F490   8   8   LDA $0B
87:F492   8   8   ASL A
87:F493   8   8   ASL A
87:F494   8   8   TAY               ; Multiply variant 2 by four.
87:F495   8   8   LDA $E3FA,Y       ; Use the descriptor at $86:E402.
87:F498   8   8   TAX
87:F499   8   8   LDA $7F8200,X
87:F49D   8   8   STA $18
87:F49F   8   8   LDA $11
87:F4A1   8   8   AND #$70
87:F4A3   8   8   STA $11
87:F4A5   8   8   LDA $7F8300,X
87:F4A9   8   8   AND #$0F
87:F4AB   8   8   TSB $11           ; Merge the low attribute nibble.
87:F4AD   8   8   LDA $E3FD,Y
87:F4B0   8   8   STA $12           ; Set the ordering byte.
87:F4B2   8   8   LDA $E3FB,Y
87:F4B5   8   8   STA $16           ; Set assembly $28.
87:F4B7   8   8   LDA $E3FC,Y
87:F4BA   8   8   JML $848F07       ; Initialize script 3.
```

### 87:F4BE

Dispatch the active death effect.

```asm
; Source    M   X   Instruction       Interpretation
87:F4BE   8   8   LDX $02
87:F4C0   8   8   JMP ($F4C3,X)     ; Substate zero selects the first local word.
```

### 87:F4C7

Schedule repeated small $39 attempts.

```asm
; Source    M   X   Instruction       Interpretation
87:F4C7   8   8   LDA $0C
87:F4C9   8   8   BEQ $87:F4E7      ; The cannon set +$0C to one so this branch does not skip emission.
87:F4CB   8   8   REP #$20
87:F4CD  16   8   DEC $1E           ; Decrement a word, not a byte.
87:F4CF  16   8   BEQ $87:F4E1      ; On expiry bypass the secondary timer.
87:F4D1  16   8   SEP #$20
87:F4D3   8   8   DEC $03           ; Count down the interval.
87:F4D5   8   8   BNE $87:F4E7      ; No request until it reaches zero.
87:F4D7   8   8   LDA #$08
87:F4D9   8   8   STA $03           ; Reload eight before checking allocation.
87:F4DB   8   8   JSR $F519         ; Attempt a child on active visits 16, 24, ... 248 if uninterrupted.
87:F4DE   8   8   JMP $F4E7         ; Test the retirement gate after the attempt.
```

### 87:F4E1

Stop emission without retiring solely on timeout.

```asm
; Source    M   X   Instruction       Interpretation
87:F4E1  16   8   REP #$20
87:F4E3  16   8   INC $1E           ; Restore expired zero to one. Future decrements keep taking this branch.
87:F4E5  16   8   SEP #$20
87:F4E7   8   8   LDA $1F41         ; Read the separate global retirement gate.
87:F4EA   8   8   BNE $87:F4F4      ; A nonzero value retires this emitter.
87:F4EC   8   8   JSL $848EEA       ; Otherwise keep the animation alive.
87:F4F0   8   8   JML $8280B4       ; Present the emitter.
```

### 87:F4F4

Release the primary death effect.

```asm
; Source    M   X   Instruction       Interpretation
87:F4F4   8   8   JML $828398       ; Clear the small slot.
```

### 87:F519

Allocate a secondary child and sample its location.

```asm
; Source    M   X   Instruction       Interpretation
87:F519   8   8   REP #$10
87:F51B   8  16   JSL $8282D3       ; Attempt a small slot.
87:F51F   8  16   BNE $87:F56C      ; On failure skip both random draws.
87:F521   8  16   INC $0000,X
87:F524   8  16   LDA #$39
87:F526   8  16   STA $000A,X       ; Select ID $39.
87:F529   8  16   LDA #$01
87:F52B   8  16   STA $000C,X       ; Set the secondary selector to one.
87:F52E   8  16   LDA #$80
87:F530   8  16   STA $000B,X       ; Choose the moving $80 variant.
87:F533   8  16   REP #$20
87:F535  16  16   JSL $849086       ; Sample a horizontal offset.
87:F539  16  16   AND #$0007        ; Use magnitude 0..7.
87:F53C  16  16   STA $0000
87:F53F  16  16   JSL $849086       ; Sample an independent vertical offset.
87:F543  16  16   AND #$000F        ; Use 0..15 pixels.
87:F546  16  16   STA $0002
87:F549  16  16   LDA $11
87:F54B  16  16   AND #$0040
87:F54E  16  16   BEQ $87:F55A      ; Keep a nonnegative horizontal offset for a clear facing bit.
87:F550  16  16   LDA $0000
87:F553  16  16   EOR #$FFFF
87:F556  16  16   INC A
87:F557  16  16   STA $0000         ; Otherwise negate the offset.
87:F55A  16  16   LDA $05
87:F55C  16  16   CLC
87:F55D  16  16   ADC $0000
87:F560  16  16   STA $0005,X       ; Write the child's integer X.
87:F563  16  16   LDA $08
87:F565  16  16   CLC
87:F566  16  16   ADC $0002
87:F569  16  16   STA $0008,X       ; Write its integer Y.
87:F56C  16  16   SEP #$30          ; Restore both byte widths.
87:F56E   8   8   RTS
```

## Sources

- `docs/enemies/native/review/X1-DeathRogumerCannon.md`
- `docs/enemies/native/death-rogumer-cannon-source.json`
- `XSharp.Enemies.X1/Enemies/Functional/DeathRogumerCannon.cs`
- `XSharp.Enemies.X1/Enemies/Functional/DeathRogumerCannonMotion.cs`
- `XSharp.Enemies.X1/Enemies/Functional/DeathRogumerCannonShot.cs`
- `XSharp.Tests/X1DeathRogumerCannonReviewTests.cs`
- `XSharp.Tests/DeathRogumerCannonSourceTests.cs`
- `XSharp.Tests/DeathRogumerCannonTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X1/05.xlevel`

## Open questions

- Static code and package checks only. The ordinary pass order does not establish live spawn frames, player positioning, alternate scheduling or whole-scene parity. The synthetic invisible-spawn contact test differs from the native prior-visibility gate when no intervening writer changes +$0E.
- The host uses a global entity-count limit for shot creation and approximates the contact byte with landed or blocked flags. The ROM uses an eight-slot hostile pool and reads $0BD3. No live capacity or geometry comparison was performed.
- The fragment random count is scoped to the producer and each surviving child's first initialization. Other effects, including later $39 requests, can consume additional draws. Slot reuse, the source of $1F41 and the later $39 lifetime remain open.
- Animation evidence is limited to script timing, flags and selectors. No graphics, audio, emulation, managed test or engine run was used to establish runtime parity.

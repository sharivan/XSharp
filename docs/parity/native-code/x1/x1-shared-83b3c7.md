# X1 — Armored Armadillo nonlethal body contact and player HP latch

X1 USA v1.0, $83:B3C7 at headerless file offset $01B3C7. The common tail calls the player or vehicle contact service after the weapon result. Regardless of that service's result byte, player HP without its pending bit controls a one-way write to the boss weapon gate. Lethal boss damage instead submits immediately and skips body contact. This extends the threat and reflection analysis in x1-armored-armadillo.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$01 | 3 | Primary, action and substate. | `83:B144`, `83:B2E8`, `83:B354`, `83:B376`, `83:B394`, `83:B3A8` |
| Actor direct page | +$11 | 1 | Facing mask $40, temporary flash bits $0E. | `83:B328`, `83:B37C`, `83:B381`, `83:B3C1` |
| Actor direct page | +$27 | 1 | Boss HP and update flag. | `83:B2ED`, `83:B362`, `83:B3A0` |
| Actor direct page | +$30 | 1 | Boss weapon-scan gate. The common tail writes one only on zero player HP. | `83:B3D4`, `84:9B4D` |
| Actor direct page | +$33 | 1 | Armor loss latch. | `83:B383` |
| Actor direct page | +$37 | 1 | Guard in bit zero. | `83:B33B` |
| Actor direct page | +$38 | 2 | Remaining immunity and saved pre-contact HP. | `83:B2EF`, `83:B311`, `83:B360`, `83:B368`, `83:B398` |
| Actor direct page | +$3B | 2 | Guard expiry and push budget. | `83:B339`, `83:B335` |
| Low WRAM | $0BCF | 1 | Player HP after contact. | `83:B3CB` |
| Low WRAM | $1F1B | 1 | Hit-facing mask from the weapon service. | `83:B37E` |
| Low WRAM | $1F1D | 1 | Weapon column. | `83:B343`, `83:B387` |
| Low WRAM | $1F0C | 1 | Global interaction gate. | `83:B3B3`, `84:9B0D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `83:B149` | `51 B1` | `83` | `83:B151` | `83:B146` | Offset $00. Setup. |
| `83:B14B` | `FC B1` | `83` | `83:B1FC` | `83:B146` | Offset $02. Introduction. |
| `83:B14D` | `E8 B2` | `83` | `83:B2E8` | `83:B146` | Offset $04. Combat. |
| `83:B14F` | `08 B9` | `83` | `83:B908` | `83:B146` | Offset $06. Defeat. |
| `83:B3DA` | `E4 B3` | `83` | `83:B3E4` | `83:B2EA` | Offset $00. Movement. |
| `83:B3DC` | `9D B6` | `83` | `83:B69D` | `83:B2EA` | Offset $02. Volley. |
| `83:B3DE` | `F5 B5` | `83` | `83:B5F5` | `83:B2EA` | Offset $04. Wait. |
| `83:B3E0` | `84 B7` | `83` | `83:B784` | `83:B2EA` | Offset $06. Counter. |
| `83:B3E2` | `26 B8` | `83` | `83:B826` | `83:B2EA` | Offset $08. Reaction. |
| `83:B32B` | `43 9B 84` | encoded | `84:9B43` | `83:B32A` | Use the actual weapon helper. Its hit path can deliberately set V. |
| `83:B341` | `C7 B3` | `83` | `83:B3C7` | `83:B340` | A reflected contact outside active guard joins the body path directly. |
| `83:B39D` | `A2 88 80` | encoded | `80:88A2` | `83:B39C` | Submit CPU request $13 before the HP check. |
| `83:B3B9` | `C8 B9` | `83` | `83:B9C8` | `83:B3B8` | Request seven through the armor-dependent script map. |
| `83:B3C4` | `B4 80 82` | encoded | `82:80B4` | `83:B3C3` | Presentation bypasses $B3C7. |
| `83:B3C8` | `03 9B 84` | encoded | `84:9B03` | `83:B3C7` | Check body contact with the previous visibility value. The caller ignores A and flags returned by this helper. |
| `83:B3D7` | `B4 80 82` | encoded | `82:80B4` | `83:B3D6` | Jump to presentation in M8/X8 with D and DBR unchanged. The final RTL and flags depend on visibility and queue capacity. |
| `84:9B20` | `0E 9C 84` | encoded | `84:9C0E` | `84:9B1F` | Player overlap. |
| `84:9B26` | `07 9D` | `84` | `84:9D07` | `84:9B25` | On a hit the next path includes a cartridge access. |
| `84:9B36` | `0E 9C 84` | encoded | `84:9C0E` | `84:9B35` | Use the fixed vehicle slot. |
| `84:9B3C` | `7E 9D` | `84` | `84:9D7E` | `84:9B3B` | Successful contact applies vehicle damage. |
| `83:B909` | `6D A6 84` | encoded | `84:A66D` | `83:B908` | Delegate to the shared defeat sequence. |
| `83:B918` | `A2 87 80` | encoded | `80:87A2` | `83:B917` | First request. |
| `83:B920` | `7F 88 80` | encoded | `80:887F` | `83:B91F` | Second request with parameter three. |
| `83:B924` | `98 83 82` | encoded | `82:8398` | `83:B923` | Release boss. |
| `83:B92D` | `EA 8E 84` | encoded | `84:8EEA` | `83:B92C` | Pose advance. |
| `83:B937` | `B4 80 82` | encoded | `82:80B4` | `83:B936` | Present the still-live boss. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 83:B144

Enemy $14. Boss direct page, DBR $86, M8/X8 and binary arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
83:B144   8   8   LDX $01
83:B146   8   8   JMP ($B149,X)     ; Primary offset four runs combat. Six runs defeat.
```

### 83:B2E8

Before weapon resolution in x1-armored-armadillo.

```asm
; Source    M   X   Instruction       Interpretation
83:B2E8   8   8   LDX $02
83:B2EA   8   8   JSR ($B3DA,X)     ; Call the selected combat action.
83:B2ED   8   8   LDA $27
83:B2EF   8   8   STA $39           ; Save the entire pre-contact HP byte.
```

### 83:B30B

Existing response-row and cooldown checks.

```asm
; Source    M   X   Instruction       Interpretation
83:B30B   8   8   STA $28           ; Store the selected response row.
83:B30D   8   8   LDA $38
83:B30F   8   8   BEQ $83:B32A
83:B311   8   8   DEC $38           ; Decrement the immunity byte first. One expires before contact.
83:B313   8   8   LDA $02
83:B315   8   8   CMP #$08
83:B317   8   8   BNE $83:B31F
83:B319   8   8   LDA $03
83:B31B   8   8   CMP #$08
83:B31D   8   8   BCS $83:B32A      ; Skip the flash during advanced reaction offsets.
83:B31F   8   8   LDA $38
83:B321   8   8   LSR A
83:B322   8   8   LSR A
83:B323   8   8   LSR A
83:B324   8   8   BCC $83:B32A      ; Other phases test bit two of the remaining count.
83:B326   8   8   LDA #$0E
83:B328   8   8   TRB $11
83:B32A   8   8   JSL $849B43       ; Use the actual weapon helper. Its hit path can deliberately set V.
83:B32E   8   8   BVC $83:B35A      ; V takes priority over Z. Interpret the flags as returned, including early exits.
83:B330   8   8   LDA $3C
83:B332   8   8   CLC
83:B333   8   8   ADC #$02
83:B335   8   8   STA $3C           ; Add two to the push budget modulo 256.
83:B337   8   8   LDA #$01
83:B339   8   8   STA $3B           ; Set the guard countdown to one.
83:B33B   8   8   LDA $37
83:B33D   8   8   LSR A
83:B33E   8   8   BCS $83:B343      ; The low guard bit admits the column check.
83:B340   8   8   JMP $B3C7         ; A reflected contact outside active guard joins the body path directly.
```

### 83:B343

Guard-only counter from x1-armored-armadillo.

```asm
; Source    M   X   Instruction       Interpretation
83:B343   8   8   LDA $1F1D
83:B346   8   8   CMP #$02
83:B348   8   8   BEQ $83:B352
83:B34A   8   8   CMP #$03
83:B34C   8   8   BEQ $83:B352
83:B34E   8   8   CMP #$01
83:B350   8   8   BNE $83:B3C7      ; Only columns one, two or three select counter action six.
83:B352   8   8   LDA #$06
83:B354   8   8   STA $02
83:B356   8   8   STZ $03           ; Reset the counter substate.
83:B358   8   8   BRA $83:B3C7      ; Continue to body contact.
```

### 83:B35A

V clear.

```asm
; Source    M   X   Instruction       Interpretation
83:B35A   8   8   BEQ $83:B3C7      ; Z set goes straight to body contact.
83:B35C   8   8   LDA $38
83:B35E   8   8   BEQ $83:B366      ; Only an expired count accepts a new hit.
83:B360   8   8   LDA $39
83:B362   8   8   STA $27           ; Restore the whole saved boss HP byte. This does not undo changes to the weapon.
83:B364   8   8   BRA $83:B3C7
```

### 83:B366

Accepted ordinary hit.

```asm
; Source    M   X   Instruction       Interpretation
83:B366   8   8   LDA #$3C
83:B368   8   8   STA $38           ; Standard immunity 60.
83:B36A   8   8   LDA $02
83:B36C   8   8   BNE $83:B374
83:B36E   8   8   LDA $03
83:B370   8   8   CMP #$0C
83:B372   8   8   BCC $83:B39A      ; Movement offsets below twelve keep their action and facing.
83:B374   8   8   LDA #$08
83:B376   8   8   STA $02           ; Otherwise select reaction eight and clear its substate.
83:B378   8   8   STZ $03
83:B37A   8   8   LDA #$40
83:B37C   8   8   TRB $11           ; Remove old facing.
83:B37E   8   8   LDA $1F1B
83:B381   8   8   TSB $11           ; Install the facing chosen from the hit.
83:B383   8   8   LDA $33
83:B385   8   8   BNE $83:B39A      ; Nonzero armor-loss state excludes the special branch.
83:B387   8   8   LDA $1F1D
83:B38A   8   8   CMP #$0C
83:B38C   8   8   BEQ $83:B392
83:B38E   8   8   CMP #$15
83:B390   8   8   BNE $83:B39A      ; Columns $0C and $15 select shock while armor is present.
83:B392   8   8   LDA #$02
83:B394   8   8   STA $03           ; Reaction offset two.
83:B396   8   8   LDA #$B4
83:B398   8   8   STA $38           ; Override cooldown to 180.
```

### 83:B39A

Accepted damage.

```asm
; Source    M   X   Instruction       Interpretation
83:B39A   8   8   LDA #$13
83:B39C   8   8   JSL $8088A2       ; Submit CPU request $13 before the HP check.
83:B3A0   8   8   LDA $27
83:B3A2   8   8   AND #$7F
83:B3A4   8   8   BNE $83:B3C7      ; Any remaining boss HP still permits body contact.
83:B3A6   8   8   LDA #$06
83:B3A8   8   8   STA $01           ; Zero selects primary six.
83:B3AA   8   8   STZ $02
83:B3AC   8   8   STZ $03           ; Reset both secondary bytes.
83:B3AE   8   8   LDA #$01
83:B3B0   8   8   STA $0BD8
83:B3B3   8   8   STA $1F0C         ; Set the two interaction gates without testing player health first.
83:B3B6   8   8   LDA #$07
83:B3B8   8   8   JSR $B9C8         ; Request seven through the armor-dependent script map.
83:B3BB   8   8   LDA $11
83:B3BD   8   8   AND #$F1
83:B3BF   8   8   ORA #$08
83:B3C1   8   8   STA $11           ; Replace flag bits one through three with mask eight.
83:B3C3   8   8   JML $8280B4       ; Presentation bypasses $B3C7.
```

### 83:B3C7

Common tail.

```asm
; Source    M   X   Instruction       Interpretation
83:B3C7   8   8   JSL $849B03       ; Check body contact with the previous visibility value. The caller ignores A and flags returned by this helper.
83:B3CB   8   8   LDA $0BCF         ; Read player health after contact.
83:B3CE   8   8   AND #$7F          ; Mask out the pending HUD bit.
83:B3D0   8   8   BNE $83:B3D6      ; A living player leaves +$30 unchanged, including a stale nonzero value.
83:B3D2   8   8   LDA #$01
83:B3D4   8   8   STA $30           ; A dead player forces it to exactly one.
83:B3D6   8   8   JML $8280B4       ; Jump to presentation in M8/X8 with D and DBR unchanged. The final RTL and flags depend on visibility and queue capacity.
```

### 84:9B43

Following visit in the ordinary weapon helper.

```asm
; Source    M   X   Instruction       Interpretation
84:9B43   8   8   REP #$10
84:9B45   8  16   LDA $27
84:9B47   8  16   AND #$7F
84:9B49   8  16   STA $27           ; Remove the HUD bit.
84:9B4B   8  16   BEQ $84:9B79
84:9B4D   8  16   LDA $30
84:9B4F   8  16   BNE $84:9B79      ; Nonzero +$30 skips the weapon scan.
84:9B51   8  16   LDA $0E
84:9B53   8  16   BEQ $84:9B79      ; Zero prior visibility also skips it.
```

### 84:9B79

Early exit from weapon scan.

```asm
; Source    M   X   Instruction       Interpretation
84:9B79   8  16   SEP #$30          ; Restore narrow widths.
84:9B7B   8   8   LDA #$00          ; Z set, V preserved. A direct early exit need not clear incoming V.
84:9B7D   8   8   RTL
```

### 84:9B03

Body service in x1-service-849b03.

```asm
; Source    M   X   Instruction       Interpretation
84:9B03   8   8   REP #$10
84:9B05   8  16   LDA $27
84:9B07   8  16   BEQ $84:9B79      ; Test the literal boss health byte.
84:9B09   8  16   LDA $0E
84:9B0B   8  16   BEQ $84:9B3E      ; Then prior visibility.
84:9B0D   8  16   LDA $1F0C
84:9B10   8  16   BNE $84:9B3E      ; Global interaction gate.
84:9B12   8  16   LDA $0C32
84:9B15   8  16   BNE $84:9B28
84:9B17   8  16   LDA $0C30
84:9B1A   8  16   BNE $84:9B28      ; Player state gates may redirect to a vehicle.
84:9B1C   8  16   LDX #$0BA8
84:9B1F   8  16   JSL $849C0E       ; Player overlap.
84:9B23   8  16   BCC $84:9B3E
84:9B25   8  16   JMP $9D07         ; On a hit the next path includes a cartridge access.
```

### 84:9B28

Alternate contact.

```asm
; Source    M   X   Instruction       Interpretation
84:9B28   8  16   LDA $0E18
84:9B2B   8  16   BEQ $84:9B3E
84:9B2D   8  16   LDA $0E48
84:9B30   8  16   BNE $84:9B3E      ; Reject a nonzero Ride Armor damage latch.
84:9B32   8  16   LDX #$0E18
84:9B35   8  16   JSL $849C0E       ; Use the fixed vehicle slot.
84:9B39   8  16   BCC $84:9B3E
84:9B3B   8  16   JMP $9D7E         ; Successful contact applies vehicle damage.
```

### 84:9B3E

Miss.

```asm
; Source    M   X   Instruction       Interpretation
84:9B3E   8  16   SEP #$10
84:9B40   8   8   LDA #$00          ; Return zero. Caller still checks player HP.
84:9B42   8   8   RTL
```

### 83:B908

Defeat primary handler.

```asm
; Source    M   X   Instruction       Interpretation
83:B908   8   8   JSL $84A66D       ; Delegate to the shared defeat sequence.
83:B90C   8   8   BPL $83:B927      ; N clear continues to script and display gating.
83:B90E   8   8   LDA $1F7A
83:B911   8   8   CMP #$09
83:B913   8   8   BCC $83:B923      ; Stages below nine skip the final CPU command pair.
83:B915   8   8   LDA #$1C
83:B917   8   8   JSL $8087A2       ; First request.
83:B91B   8   8   LDA #$F5
83:B91D   8   8   LDY #$03
83:B91F   8   8   JSL $80887F       ; Second request with parameter three.
83:B923   8   8   JML $828398       ; Release boss.
```

### 83:B927

Defeat in progress.

```asm
; Source    M   X   Instruction       Interpretation
83:B927   8   8   LDA $1F15
83:B92A   8   8   BNE $83:B930      ; A nonzero restricted-pass selector suppresses the script tick.
83:B92C   8   8   JSL $848EEA
83:B930   8   8   LDA $03
83:B932   8   8   CMP #$14
83:B934   8   8   BCS $83:B93A      ; At offset $14 or above skip submission.
83:B936   8   8   JML $8280B4       ; Present the still-live boss.
```

### 83:B93A

No presentation.

```asm
; Source    M   X   Instruction       Interpretation
83:B93A   8   8   RTL               ; Return to actor caller.
```

## Sources

- `docs/parity/native-code/x1/x1-armored-armadillo.md`
- `docs/parity/native-code/x1/x1-service-83b9c8.md`
- `docs/parity/native-code/x1/x1-service-849b03.md`
- `docs/parity/native-code/x1/x1-service-8280b4.md`
- `docs/parity/native-code/x1/x1-shared-8088a2.md`
- `XSharp.Bosses.X1/Armadillo.cs`
- `XSharp.Bosses.X1/Controllers/ArmoredArmadilloControl.cs`
- `XSharp.Tests/X1ArmoredArmadilloControlTests.cs`
- `tools/parity/test_x1_bank03.py`

## Open questions

- Regression case. Inject an accepted column $0C hit with one immunity count on entry. An armored boss with action four and HP remaining selects reaction eight, offset two and immunity 180. With two counts it restores the saved HP and keeps one. Set the player HP byte to $80 during body processing and confirm +$30 becomes one. A lethal boss hit skips the body call entirely.
- ArmoredArmadilloControl.Hit mirrors the 60 and 180 delays. Armadillo.OnThink returns early for a dying player before running Control.Step. Native active processing checks low player HP after contact and writes the scan gate even when no body collision occurs. Confirm the external scheduler permits another update before attributing a visible difference.
- The fixture isolates the weapon flags for selected rows and stops before the cartridge write on a direct player hit. Check V on live early returns and whether death changes the pass selector first. Compare X1 normal stage and fortress rematch separately. No X2 or X3 guard mapping is established.

# X1 — Permanent sub-tank motion and the uncommitted contact visit

X1 USA v1.0, $81:E4CD at headerless file offset $00E4CD. Selector $05. The falling and supported routes only set a marker and select acquisition. The following admitted visit still checks the camera window, effective HP and reserve ownership. It does not repeat the physical contact test. A player who leaves contact can still claim the item. Losing the slot to camera culling can leave the shared marker set.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Group $96 at $AF:E130 | +$0000 | 2 | Selector $00. Add the word to the group base for $AF:E132. Initial duration 4, marker $00 and image $00. | `81:E4FD` |
| D = current type-zero slot, $1628 in the probes | +$02 | 1 | Motion or acquisition phase. | `81:E543`, `81:E564`, `81:E57A`, `81:E5C4`, `81:E5DC` |
| D = current type-zero slot, $1628 in the probes | +$03 | 1 | One-shot initialization, then acquisition substate. | `81:E51A`, `81:E51E`, `81:E566`, `81:E5C6` |
| D = current type-zero slot, $1628 in the probes | +$0B | 1 | Permanent acquisition mask, also a lifetime exemption. | `81:E5E7` |
| D = current type-zero slot, $1628 in the probes | +$11 | 1 | Attributes assembled from player, constant and resource flag. | `81:E4E0`, `81:E4E8` |
| D = current type-zero slot, $1628 in the probes | +$18 | 1 | Resource byte. | `81:E4D7` |
| D = current type-zero slot, $1628 in the probes | +$1A | 2 | Horizontal subpixel rate. | `81:E522` |
| D = current type-zero slot, $1628 in the probes | +$1C | 2 | Upward subpixel rate. | `81:E524`, `81:E53D`, `81:E58C`, `81:E596`, `81:E5DE` |
| D = current type-zero slot, $1628 in the probes | +$1E | 2 | Vertical and horizontal acceleration bytes. | `81:E52A`, `81:E52C` |
| D = current type-zero slot, $1628 in the probes | +$20 | 2 | Collision definition. | `81:E4EF` |
| D = current type-zero slot, $1628 in the probes | +$26 | 1 | Lifetime while supported. | `81:E4CF`, `81:E57C`, `81:E582`, `81:E59A`, `81:E5EB`, `81:E5F3` |
| D = current type-zero slot, $1628 in the probes | +$27 | 1 | Blink parity counter, reused as a hold countdown. | `81:E584`, `81:E5F1`, `81:E5FC` |
| D = current type-zero slot, $1628 in the probes | +$28 | 1 | Terrain bypass and lifetime exemption. | `81:E5E3` |
| D = current type-zero slot, $1628 in the probes | +$2B | 1 | Ceiling bit three and floor bit two. | `81:E52F`, `81:E570`, `81:E5D4` |
| D = current type-zero slot, $1628 in the probes | +$2F | 1 | Terrain mode. | `81:E4D1`, `81:E576` |
| Low WRAM | $0BB9 | 1 | Player attributes. | `81:E4D9` |
| Low WRAM | $0BCF | 1 | Effective HP in low seven bits. | `81:E54E`, `81:E5AE` |
| Low WRAM | $1F3B | 1 | Shared acquisition marker, preceding the ownership write. | `81:E568`, `81:E5C8` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F340` | `79 F3` | `80` | `80:F379` | `80:D358` | Selector $05. |
| `80:F37A` | `AB E4 81` | encoded | `81:E4AB` | `80:F379` | Enter the handler with D unchanged. |
| `81:E4F4` | `B4 80 82` | encoded | `82:80B4` | `81:E4F3` | Submit before initializing pose zero. |
| `81:E4FE` | `07 8F 84` | encoded | `84:8F07` | `81:E4FD` | Pose selection. |
| `81:E503` | `6E 80 82` | encoded | `82:806E` | `81:E502` | C clear accepts relative integer X from -64 to 319 and Y from -64 to 287. |
| `81:E509` | `87 83 82` | encoded | `82:8387` | `81:E508` | Clear any nonzero +$0C link via bank $7E and release the slot. X stays 16-bit. This exit skips the $1F3B clear. |
| `81:E536` | `74 81 82` | encoded | `82:8174` | `81:E535` | Subtract 55 from upward velocity then integrate. With the normal zero seed, Y increases by 55 subpixels. |
| `81:E53A` | `B4 80 82` | encoded | `82:80B4` | `81:E539` | Submit the new position. |
| `81:E54B` | `F9 E0 81` | encoded | `81:E0F9` | `81:E54A` | Probe terrain unless +$28 is set. |
| `81:E55B` | `0E 9C 84` | encoded | `84:9C0E` | `81:E55A` | Word X = $0BA8. The contact helper returns carry set for inclusive integer overlap. |
| `81:E56C` | `EA 8E 84` | encoded | `84:8EEA` | `81:E56B` | Advance the pose even on contact. |
| `81:E587` | `74 81 82` | encoded | `82:8174` | `81:E586` | Move with the accelerated rate before testing its limit. |
| `81:E5A7` | `B4 80 82` | encoded | `82:80B4` | `81:E5A6` | Narrow presentation window, independent of contact. |
| `81:E5AB` | `F9 E0 81` | encoded | `81:E0F9` | `81:E5AA` | Terrain can adjust the submitted center. |
| `81:E5BB` | `0E 9C 84` | encoded | `84:9C0E` | `81:E5BA` | Word X selects the player. Carry clear or zero HP leaves phase unchanged. |
| `81:E5CC` | `EA 8E 84` | encoded | `84:8EEA` | `81:E5CB` | Pose advancement is unconditional here. |
| `81:E5D1` | `F9 E0 81` | encoded | `81:E0F9` | `81:E5D0` | Recheck support without integrating the stored velocity. |
| `81:E603` | `B4 80 82` | encoded | `82:80B4` | `81:E602` | Present before checking player overlap. |
| `81:E512` | `1A E5` | `81` | `81:E51A` | `81:E50F` | Offset $00. Initial motion. |
| `81:E514` | `70 E5` | `81` | `81:E570` | `81:E50F` | Offset $02. Fall. |
| `81:E516` | `D0 E5` | `81` | `81:E5D0` | `81:E50F` | Offset $04. Support. |
| `81:E518` | `28 E6` | `81` | `81:E628` | `81:E50F` | Offset $06. Claim and hold in x1-sub-tanks. |
| `81:E4ED` | `BD D8` | `86` | `86:D8BD` | `81:E4EC` | DBR-relative collision descriptor. Zero offsets, half extents 6 by 8. |
| `AF:A1C2` | `30 E1 AF` | encoded | `AF:E130` | `81:E4FD` | Group $96. Each selector addresses a relative word from this base. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D358

Type zero, at the tail of $80:D344. D is the $30-byte slot, DBR $86, binary mode and byte registers. X is twice the selector.

```asm
; Source    M   X   Instruction       Interpretation
80:D358   8   8   JMP ($F336,X)     ; Program bank $80, local bridge table.
```

### 80:F379

The selected long call returns to this RTS.

```asm
; Source    M   X   Instruction       Interpretation
80:F379   8   8   JSL $81E4AB       ; Enter the handler with D unchanged.
80:F37D   8   8   RTS
```

### 81:E4CD

Initialization after the unowned-mask branch at $81:E4BC in x1-sub-tanks. The enclosing $81:E4AD JSR consumes +$01 as a byte offset.

```asm
; Source    M   X   Instruction       Interpretation
81:E4CD   8   8   LDA #$FF          ; Initial lifetime and terrain mode both $FF.
81:E4CF   8   8   STA $26
81:E4D1   8   8   STA $2F
81:E4D3   8   8   LDA $7F828C       ; Copy the resource byte at index $8C.
81:E4D7   8   8   STA $18
81:E4D9   8   8   LDA $0BB9         ; Keep only player attribute bits four and five, then add bit two.
81:E4DC   8   8   AND #$30
81:E4DE   8   8   ORA #$04
81:E4E0   8   8   STA $11
81:E4E2   8   8   LDA $7F838C       ; TSB ORs in only bit zero. Its zero result is unused.
81:E4E6   8   8   AND #$01
81:E4E8   8   8   TSB $11
81:E4EA   8   8   REP #$20
81:E4EC  16   8   LDA #$D8BD        ; Two-byte pointer into bank $86.
81:E4EF  16   8   STA $20
81:E4F1  16   8   SEP #$20
81:E4F3   8   8   JSL $8280B4       ; Submit before initializing pose zero.
81:E4F7   8   8   LDA #$96
81:E4F9   8   8   STA $16           ; Group $96.
81:E4FB   8   8   LDA #$00
81:E4FD   8   8   JSL $848F07
81:E501   8   8   RTS               ; Return with the previous slot velocities unchanged.
```

### 81:E502

Active state, including the acquisition visit.

```asm
; Source    M   X   Instruction       Interpretation
81:E502   8   8   JSL $82806E       ; C clear accepts relative integer X from -64 to 319 and Y from -64 to 287.
81:E506   8   8   BCC $81:E50D      ; Only admitted visits reach the phase table.
81:E508   8   8   JSL $828387       ; Clear any nonzero +$0C link via bank $7E and release the slot. X stays 16-bit. This exit skips the $1F3B clear.
81:E50C   8   8   RTS
```

### 81:E50F

Table site from x1-sub-tanks. Values in +$02 are byte offsets.

```asm
; Source    M   X   Instruction       Interpretation
81:E50F   8   8   JMP ($E512,X)     ; Inner states return through the outer short call.
```

### 81:E51A

First motion visit.

```asm
; Source    M   X   Instruction       Interpretation
81:E51A   8   8   LDX $03
81:E51C   8   8   BNE $81:E52F      ; The one-shot latch survives into the falling and supported states.
81:E51E   8   8   INC $03
81:E520   8   8   REP #$20
81:E522  16   8   STZ $1A           ; Clear both old rates.
81:E524  16   8   STZ $1C
81:E526  16   8   SEP #$20
81:E528   8   8   LDA #$37
81:E52A   8   8   STA $1E           ; Vertical gravity 55 subpixels per visit. No movement or player probe here.
81:E52C   8   8   STZ $1F
81:E52E   8   8   RTS
```

### 81:E52F

Initial vertical motion.

```asm
; Source    M   X   Instruction       Interpretation
81:E52F   8   8   LDA $2B
81:E531   8   8   BIT #$08
81:E533   8   8   BNE $81:E541      ; Previous ceiling bit skips both integration and submission.
81:E535   8   8   JSL $828174       ; Subtract 55 from upward velocity then integrate. With the normal zero seed, Y increases by 55 subpixels.
81:E539   8   8   JSL $8280B4       ; Submit the new position.
81:E53D   8   8   LDA $1D
81:E53F   8   8   BPL $81:E54A      ; A nonnegative rate can reach contact. Ordinary activation already has a negative rate.
81:E541   8   8   LDA #$02
81:E543   8   8   STA $02           ; Select falling, clearing the rate after the displacement.
81:E545   8   8   STZ $1C
81:E547   8   8   STZ $1D
81:E549   8   8   RTS
```

### 81:E54A

Only for a nonnegative rate after motion.

```asm
; Source    M   X   Instruction       Interpretation
81:E54A   8   8   JSL $81E0F9       ; Probe terrain unless +$28 is set.
81:E54E   8   8   LDA $0BCF
81:E551   8   8   AND #$7F
81:E553   8   8   BEQ $81:E56B      ; Masked HP zero skips player contact.
81:E555   8   8   REP #$10
81:E557   8  16   LDX #$0BA8
81:E55A   8  16   JSL $849C0E       ; Word X = $0BA8. The contact helper returns carry set for inclusive integer overlap.
81:E55E   8  16   SEP #$10
81:E560   8   8   BCC $81:E56B      ; SEP preserved carry.
81:E562   8   8   LDA #$06
81:E564   8   8   STA $02           ; Schedule acquisition, clear its substate and publish the shared marker.
81:E566   8   8   STZ $03
81:E568   8   8   STA $1F3B
81:E56B   8   8   JSL $848EEA       ; Advance the pose even on contact.
81:E56F   8   8   RTS
```

### 81:E570

Falling. A previous floor result changes the phase before one more integration.

```asm
; Source    M   X   Instruction       Interpretation
81:E570   8   8   LDA $2B
81:E572   8   8   BIT #$04
81:E574   8   8   BEQ $81:E586      ; Bit two clear keeps the airborne settings.
81:E576   8   8   STZ $2F           ; Clear terrain mode and advance to phase four.
81:E578   8   8   LDA #$04
81:E57A   8   8   STA $02
81:E57C   8   8   LDA $26
81:E57E   8   8   BPL $81:E584      ; Only a negative timer is replaced by 240.
81:E580   8   8   LDA #$F0
81:E582   8   8   STA $26
81:E584   8   8   STZ $27
81:E586   8   8   JSL $828174       ; Move with the accelerated rate before testing its limit.
81:E58A   8   8   REP #$20
81:E58C  16   8   LDA $1C
81:E58E  16   8   CMP #$FB00        ; N of the word subtraction controls the cap at -1280. No overflow correction.
81:E591  16   8   BPL $81:E598
81:E593  16   8   LDA #$FB00
81:E596  16   8   STA $1C           ; Limit stored speed, retaining displacement.
81:E598  16   8   SEP #$20
```

### 81:E59A

Falling contact can supersede the tentative landing.

```asm
; Source    M   X   Instruction       Interpretation
81:E59A   8   8   LDA $26
81:E59C   8   8   CMP #$3C
81:E59E   8   8   BCS $81:E5A6      ; Unsigned 60 and above always submits.
81:E5A0   8   8   LDA $0B9C
81:E5A3   8   8   LSR A
81:E5A4   8   8   BCC $81:E5AA      ; Below 60 only odd global ticks submit.
81:E5A6   8   8   JSL $8280B4       ; Narrow presentation window, independent of contact.
81:E5AA   8   8   JSL $81E0F9       ; Terrain can adjust the submitted center.
81:E5AE   8   8   LDA $0BCF
81:E5B1   8   8   AND #$7F
81:E5B3   8   8   BEQ $81:E5CB
81:E5B5   8   8   REP #$10
81:E5B7   8  16   LDX #$0BA8
81:E5BA   8  16   JSL $849C0E       ; Word X selects the player. Carry clear or zero HP leaves phase unchanged.
81:E5BE   8  16   SEP #$10
81:E5C0   8   8   BCC $81:E5CB
81:E5C2   8   8   LDA #$06
81:E5C4   8   8   STA $02           ; Queue phase six without claiming a slot.
81:E5C6   8   8   STZ $03
81:E5C8   8   8   STA $1F3B         ; Marker six is observable before ownership.
81:E5CB   8   8   JSL $848EEA       ; Pose advancement is unconditional here.
81:E5CF   8   8   RTS
```

### 81:E5D0

Supported.

```asm
; Source    M   X   Instruction       Interpretation
81:E5D0   8   8   JSL $81E0F9       ; Recheck support without integrating the stored velocity.
81:E5D4   8   8   LDA $2B
81:E5D6   8   8   BIT #$04
81:E5D8   8   8   BNE $81:E5E3      ; Without a floor, switch to falling and return before contact.
81:E5DA   8   8   LDA #$02
81:E5DC   8   8   STA $02
81:E5DE   8   8   STZ $1C           ; Clear the vertical rate.
81:E5E0   8   8   STZ $1D
81:E5E2   8   8   RTS
```

### 81:E5E3

Supported lifetime.

```asm
; Source    M   X   Instruction       Interpretation
81:E5E3   8   8   LDA $28
81:E5E5   8   8   BNE $81:E602      ; A nonzero exemption byte skips both counters.
81:E5E7   8   8   LDA $0B
81:E5E9   8   8   BNE $81:E602      ; All four real masks are nonzero, so their timer does not run.
81:E5EB   8   8   LDA $26
81:E5ED   8   8   CMP #$3C
81:E5EF   8   8   BCS $81:E5F3      ; Blink starts with pre-decrement values below 60.
81:E5F1   8   8   DEC $27
81:E5F3   8   8   DEC $26           ; If the zero-mask timer expires, request release before another collision check.
81:E5F5   8   8   BNE $81:E5FC
81:E5F7   8   8   LDA #$04
81:E5F9   8   8   STA $01
81:E5FB   8   8   RTS
```

### 81:E5FC

Continue to the existing supported contact report at $81:E606.

```asm
; Source    M   X   Instruction       Interpretation
81:E5FC   8   8   LDA $27
81:E5FE   8   8   BIT #$01
81:E600   8   8   BNE $81:E606      ; An odd blink counter only suppresses submission.
81:E602   8   8   JSL $8280B4       ; Present before checking player overlap.
```

## Sources

- `docs/parity/native-code/x1/x1-sub-tanks.md`
- `docs/parity/native-code/x1/x1-proximity.md`
- `docs/parity/native-code/x1/x1-drop-motion.md`
- `XSharp/Engine/Entities/Items/Item.cs`
- `XSharp/Engine/Entities/Items/SubTankItem.cs`
- `XSharp/Engine/Games/GameManager.cs`
- `XSharp/Engine/BaseEngine.cs`
- `tools/parity/native_placements.py`
- `tools/parity/native_layouts.py`
- `tools/parity/test_x1_bank81_effects.py`

## Open questions

- Regression case. With the real stage 03 foreground, X 2580 and initial Y 880, visit thirteen commits support at Y 887 plus 8/256. On the synthetic platform, set HP to $80 or fill all four slots between contact and acquisition. Both cases select retirement without ownership. Moving only the player away still allows a claim. A camera shift to relative X -65 instead clears the placement link immediately and leaves marker six.
- Item.OnStartTouch calls GameManager.TryCollect before SubTankItem.OnCollecting starts the 84-frame host freeze. This order cannot express the observed deferred recheck. The successful probe sees 80 decrement visits after the claim, followed by lock release. Compare admission, UI and retirement separately before assigning a total gameplay duration.
- No full stage scheduler was run. The synthetic camera and HP changes test branch contracts, not the likelihood of those transitions during play. Restoration stops at $84:9FAD before device-dependent work. X2 and X3 require separate placement and phase checks.

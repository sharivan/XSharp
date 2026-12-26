# X1 — Placed and dropped health before recovery

X1 USA v1.0, $82:E3FF at headerless file offset $0163FF. The previously unlisted exits at $82:E3FF, $82:E466 and $82:E4C9 belong to three phases of the same selector $02 controller. Rise and fall misses return without ticking the animation. A supported miss advances it. Only nonnegative subtypes launch upward or consume their lifetime on ordinary support. All seventeen placements have bit seven set.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Group $12 at $AF:AC88 | +$0002 | 2 | Selector $01. Add the word to the group base for $AF:AC9A. Initial duration 8, marker $80 and image $02. | `82:E37F` |
| Group $12 at $AF:AC88 | +$0006 | 2 | Selector $03. Add the word to the group base for $AF:ACAD. Initial duration 8, marker $80 and image $06. | `82:E37F` |
| Group $12 at $AF:AC88 | +$0004 | 2 | Selector $02. Add the word to the group base for $AF:AC9F. Initial duration 2, marker $00 and image $03. | `82:E473` |
| Group $12 at $AF:AC88 | +$0008 | 2 | Selector $04. Add the word to the group base for $AF:ACB2. Initial duration 2, marker $00 and image $07. | `82:E473` |
| D = current type-zero slot, $1628 in the probes | +$01 | 1 | Outer routine. | `82:E349`, `82:E395`, `82:E4A0` |
| D = current type-zero slot, $1628 in the probes | +$02 | 1 | Inner phase. | `82:E3D7`, `82:E40A`, `82:E483` |
| D = current type-zero slot, $1628 in the probes | +$03 | 1 | Launch or supported-pose latch. | `82:E3A5`, `82:E3A9`, `82:E40C`, `82:E467`, `82:E46B` |
| D = current type-zero slot, $1628 in the probes | +$0B | 1 | Subtype. Bit seven identifies the no-launch and linked-retirement path. | `82:E365`, `82:E37A`, `82:E38A`, `82:E3B4`, `82:E46D`, `82:E48E` |
| D = current type-zero slot, $1628 in the probes | +$11 | 1 | Initial attributes. | `82:E35C` |
| D = current type-zero slot, $1628 in the probes | +$16 | 1 | Pose group. | `82:E378` |
| D = current type-zero slot, $1628 in the probes | +$1A | 2 | Horizontal rate. | `82:E3AD` |
| D = current type-zero slot, $1628 in the probes | +$1C | 2 | Upward rate. Preserved on ordinary support. | `82:E3B2`, `82:E3B8`, `82:E3D1`, `82:E3D9`, `82:E427`, `82:E431`, `82:E485` |
| D = current type-zero slot, $1628 in the probes | +$1E | 2 | Gravity then horizontal acceleration. | `82:E3BE`, `82:E3C0` |
| D = current type-zero slot, $1628 in the probes | +$20 | 2 | Collision descriptor. | `82:E36E` |
| D = current type-zero slot, $1628 in the probes | +$26 | 1 | Lifetime. | `82:E353`, `82:E40E`, `82:E414`, `82:E41D`, `82:E435`, `82:E492`, `82:E49A` |
| D = current type-zero slot, $1628 in the probes | +$27 | 1 | Blink parity. | `82:E41F`, `82:E498`, `82:E4A3` |
| D = current type-zero slot, $1628 in the probes | +$28 | 1 | Exemption byte. | `82:E34F`, `82:E48A` |
| D = current type-zero slot, $1628 in the probes | +$2B | 1 | Prior ceiling or floor flags, then current floor result. | `82:E3C3`, `82:E400`, `82:E47B` |
| D = current type-zero slot, $1628 in the probes | +$2F | 1 | Terrain mode. | `82:E35E`, `82:E406` |
| Low WRAM | $0BB9 | 1 | Player attributes. | `82:E355` |
| Low WRAM | $1F9D | 1 | Status input tested by sign on landing with a negative timer. | `82:E416` |
| Low WRAM | $0B9C | 1 | Global low bit used during falling presentation. | `82:E43B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F33A` | `6A F3` | `80` | `80:F36A` | `80:D358` | Selector $02. |
| `80:F36B` | `3B E3 82` | encoded | `82:E33B` | `80:F36A` | Enter the handler with D unchanged. |
| `82:E373` | `B4 80 82` | encoded | `82:80B4` | `82:E372` | Present before setting the initial pose. |
| `82:E380` | `07 8F 84` | encoded | `84:8F07` | `82:E37F` | Group $12, selector one or three for the observed subtypes. |
| `82:E385` | `6E 80 82` | encoded | `82:806E` | `82:E384` | Relative X -64 through 319 and Y -64 through 287 return C clear. |
| `82:E38F` | `87 83 82` | encoded | `82:8387` | `82:E38E` | A negative subtype clears the nonzero +$0C link in bank $7E and releases immediately. X remains 16-bit. |
| `82:E3CA` | `74 81 82` | encoded | `82:8174` | `82:E3C9` | Accelerate and integrate before the apex test. |
| `82:E3CE` | `B4 80 82` | encoded | `82:80B4` | `82:E3CD` | Submit first. |
| `82:E3DF` | `F9 E0 81` | encoded | `81:E0F9` | `82:E3DE` | Conditionally probe terrain, preserving +$30. |
| `82:E422` | `74 81 82` | encoded | `82:8174` | `82:E421` | Accelerate and move even after selecting phase four. |
| `82:E442` | `B4 80 82` | encoded | `82:80B4` | `82:E441` | Submit the position before terrain. |
| `82:E446` | `F9 E0 81` | encoded | `81:E0F9` | `82:E445` | Terrain can correct the center and update floor bit two. |
| `82:E474` | `07 8F 84` | encoded | `84:8F07` | `82:E473` | Select low seven subtype bits plus two. |
| `82:E478` | `F9 E0 81` | encoded | `81:E0F9` | `82:E477` | Recheck terrain before advancing any timer. |
| `82:E4AA` | `B4 80 82` | encoded | `82:80B4` | `82:E4A9` | Present when visible. |
| `82:E4CA` | `EA 8E 84` | encoded | `84:8EEA` | `82:E4C9` | The only one of these three misses that advances the pose. |
| `82:E39D` | `A5 E3` | `82` | `82:E3A5` | `82:E39A` | Offset $00. Launch. |
| `82:E39F` | `00 E4` | `82` | `82:E400` | `82:E39A` | Offset $02. Fall. |
| `82:E3A1` | `67 E4` | `82` | `82:E467` | `82:E39A` | Offset $04. Support. |
| `82:E3A3` | `CE E4` | `82` | `82:E4CE` | `82:E39A` | Offset $06. Recovery on the contact visit. |
| `82:E363` | `A5 D8` | `86` | `86:D8A5` | `82:E362` | DBR-relative collision descriptor. Zero offsets, half extents 6 by 6. |
| `82:E36C` | `9B D8` | `86` | `86:D89B` | `82:E36B` | DBR-relative collision descriptor. Zero offsets, half extents 4 by 4. |
| `AF:A036` | `88 AC AF` | encoded | `AF:AC88` | `82:E37F` | Group $12. Each selector addresses a relative word from this base. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D358

Type zero, at the tail of $80:D344. D is the $30-byte slot, DBR $86, binary mode and byte registers. X is twice the selector.

```asm
; Source    M   X   Instruction       Interpretation
80:D358   8   8   JMP ($F336,X)     ; Program bank $80, local bridge table.
```

### 80:F36A

The selected long call returns to this RTS.

```asm
; Source    M   X   Instruction       Interpretation
80:F36A   8   8   JSL $82E33B       ; Enter the handler with D unchanged.
80:F36E   8   8   RTS
```

### 82:E347

The setup branch of $82:E33D in x1-sub-tanks. D is the pickup slot. The short return resumes at $82:E340.

```asm
; Source    M   X   Instruction       Interpretation
82:E347   8   8   LDA #$02
82:E349   8   8   STA $01           ; Enter active state.
82:E34B   8   8   STZ $12
82:E34D   8   8   STZ $18
82:E34F   8   8   STZ $28
82:E351   8   8   LDA #$FF          ; Negative lifetime sentinel until first support.
82:E353   8   8   STA $26
82:E355   8   8   LDA $0BB9         ; Keep player attribute bits four and five and force bit two.
82:E358   8   8   AND #$30
82:E35A   8   8   ORA #$04
82:E35C   8   8   STA $11
82:E35E   8   8   STA $2F           ; Copy to the initial terrain mode.
82:E360   8   8   REP #$10
82:E362   8  16   LDX #$D8A5        ; Default to half extents six.
82:E365   8  16   LDA $0B
82:E367   8  16   AND #$7F
82:E369   8  16   BEQ $82:E36E      ; Only low seven bits zero keep the larger definition.
82:E36B   8  16   LDX #$D89B        ; The smaller definition uses half extents four.
82:E36E   8  16   STX $20
82:E370   8  16   SEP #$10          ; Back to byte indexes.
82:E372   8   8   JSL $8280B4       ; Present before setting the initial pose.
82:E376   8   8   LDA #$12
82:E378   8   8   STA $16
82:E37A   8   8   LDA $0B
82:E37C   8   8   AND #$7F
82:E37E   8   8   INC A
82:E37F   8   8   JSL $848F07       ; Group $12, selector one or three for the observed subtypes.
82:E383   8   8   RTS
```

### 82:E384

Active camera gate.

```asm
; Source    M   X   Instruction       Interpretation
82:E384   8   8   JSL $82806E       ; Relative X -64 through 319 and Y -64 through 287 return C clear.
82:E388   8   8   BCC $82:E398      ; Continue through the existing phase dispatch.
82:E38A   8   8   LDA $0B
82:E38C   8   8   BPL $82:E393      ; On culling, nonnegative drops defer removal.
82:E38E   8   8   JSL $828387       ; A negative subtype clears the nonzero +$0C link in bank $7E and releases immediately. X remains 16-bit.
82:E392   8   8   RTS
```

### 82:E393

Dynamic drop outside the retention area.

```asm
; Source    M   X   Instruction       Interpretation
82:E393   8   8   LDA #$04
82:E395   8   8   STA $01           ; Request plain release on the next dispatch.
82:E397   8   8   RTS
```

### 82:E39A

Table site from x1-sub-tanks.

```asm
; Source    M   X   Instruction       Interpretation
82:E39A   8   8   JMP ($E39D,X)     ; X indexes by bytes, using inner phase +$02.
```

### 82:E3A5

Initial motion setup, one dispatch after initialization.

```asm
; Source    M   X   Instruction       Interpretation
82:E3A5   8   8   LDX $03
82:E3A7   8   8   BNE $82:E3C3      ; The nonzero step skips setup.
82:E3A9   8   8   INC $03
82:E3AB   8   8   REP #$20
82:E3AD  16   8   STZ $1A           ; Zero horizontal rate.
82:E3AF  16   8   LDA #$02F5        ; Upward launch 757 subpixels per visit.
82:E3B2  16   8   STA $1C
82:E3B4  16   8   LDY $0B           ; Byte Y sets N from the signed subtype while the accumulator stays 16-bit.
82:E3B6  16   8   BPL $82:E3BA
82:E3B8  16   8   STZ $1C           ; Placed pickups cancel the launch.
82:E3BA  16   8   SEP #$20
82:E3BC   8   8   LDA #$37
82:E3BE   8   8   STA $1E           ; Gravity 55. No integration yet.
82:E3C0   8   8   STZ $1F
82:E3C2   8   8   RTS
```

### 82:E3C3

Rising or the first placed-item displacement.

```asm
; Source    M   X   Instruction       Interpretation
82:E3C3   8   8   LDA $2B
82:E3C5   8   8   BIT #$08
82:E3C7   8   8   BNE $82:E3D5      ; Ceiling bit three skips integration.
82:E3C9   8   8   JSL $828174       ; Accelerate and integrate before the apex test.
82:E3CD   8   8   JSL $8280B4       ; Submit first.
82:E3D1   8   8   LDA $1D
82:E3D3   8   8   BPL $82:E3DE      ; Nonnegative upward rate permits probing terrain and player.
82:E3D5   8   8   LDA #$02
82:E3D7   8   8   STA $02           ; A negative rate selects falling. No contact on this dispatch.
82:E3D9   8   8   STZ $1C           ; Zero the rate after applying the downward displacement.
82:E3DB   8   8   STZ $1D
82:E3DD   8   8   RTS
```

### 82:E3DE

Continue into the existing rising contact block.

```asm
; Source    M   X   Instruction       Interpretation
82:E3DE   8   8   JSL $81E0F9       ; Conditionally probe terrain, preserving +$30.
```

### 82:E3FF

Rising miss.

```asm
; Source    M   X   Instruction       Interpretation
82:E3FF   8   8   RTS               ; RTS skips pose advancement whether HP masked to zero or contact returned C clear.
```

### 82:E400

Fall and tentative settlement.

```asm
; Source    M   X   Instruction       Interpretation
82:E400   8   8   LDA $2B
82:E402   8   8   BIT #$04
82:E404   8   8   BEQ $82:E421      ; Use the previous terrain result. Without a floor skip setup.
82:E406   8   8   STZ $2F           ; Clear terrain mode, select phase four and reset the pose latch.
82:E408   8   8   LDA #$04
82:E40A   8   8   STA $02
82:E40C   8   8   STZ $03
82:E40E   8   8   LDA $26
82:E410   8   8   BPL $82:E41F      ; Only a negative lifetime is replaced.
82:E412   8   8   LDA #$F0
82:E414   8   8   STA $26           ; Normal starting lifetime 240.
82:E416   8   8   LDA $1F9D
82:E419   8   8   BPL $82:E41F      ; An already negative global status shortens this to six.
82:E41B   8   8   LDA #$06
82:E41D   8   8   STA $26
82:E41F   8   8   STZ $27           ; Reset blink parity.
```

### 82:E421

Full integration on the landing visit.

```asm
; Source    M   X   Instruction       Interpretation
82:E421   8   8   JSL $828174       ; Accelerate and move even after selecting phase four.
82:E425   8   8   REP #$20
82:E427  16   8   LDA $1C
82:E429  16   8   CMP #$FB00        ; N of rate minus $FB00 gates the -1280 cap after movement.
82:E42C  16   8   BPL $82:E433
82:E42E  16   8   LDA #$FB00
82:E431  16   8   STA $1C
82:E433  16   8   SEP #$20
82:E435   8   8   LDA $26           ; Compare lifetime as an unsigned byte.
82:E437   8   8   CMP #$3C
82:E439   8   8   BCS $82:E441      ; At least 60 always submits.
82:E43B   8   8   LDA $0B9C
82:E43E   8   8   LSR A
82:E43F   8   8   BCC $82:E445      ; Below 60, skip only on even global ticks.
82:E441   8   8   JSL $8280B4       ; Submit the position before terrain.
```

### 82:E445

Continue into the existing falling contact block.

```asm
; Source    M   X   Instruction       Interpretation
82:E445   8   8   JSL $81E0F9       ; Terrain can correct the center and update floor bit two.
```

### 82:E466

Falling miss.

```asm
; Source    M   X   Instruction       Interpretation
82:E466   8   8   RTS               ; Return without advancing the pose, even if the next visit will be supported.
```

### 82:E467

First and subsequent supported visits.

```asm
; Source    M   X   Instruction       Interpretation
82:E467   8   8   LDX $03
82:E469   8   8   BNE $82:E477      ; The step latch avoids restarting the supported pose.
82:E46B   8   8   INC $03
82:E46D   8   8   LDA $0B
82:E46F   8   8   AND #$7F
82:E471   8   8   INC A
82:E472   8   8   INC A
82:E473   8   8   JSL $848F07       ; Select low seven subtype bits plus two.
82:E477   8   8   JSL $81E0F9       ; Recheck terrain before advancing any timer.
82:E47B   8   8   LDA $2B
82:E47D   8   8   BIT #$04
82:E47F   8   8   BNE $82:E48A      ; A retained floor allows contact.
82:E481   8   8   LDA #$02
82:E483   8   8   STA $02           ; Support loss changes phase, zeros vertical speed and returns before contact.
82:E485   8   8   STZ $1C
82:E487   8   8   STZ $1D
82:E489   8   8   RTS
```

### 82:E48A

Supported lifetime.

```asm
; Source    M   X   Instruction       Interpretation
82:E48A   8   8   LDA $28
82:E48C   8   8   BNE $82:E4A9      ; A nonzero bypass skips the lifetime clock.
82:E48E   8   8   LDA $0B
82:E490   8   8   BMI $82:E4A9      ; All original placements also skip the lifetime clock.
82:E492   8   8   LDA $26
82:E494   8   8   CMP #$3C
82:E496   8   8   BCS $82:E49A      ; Test before decrement. The first blink tick is 59 to 58.
82:E498   8   8   DEC $27
82:E49A   8   8   DEC $26           ; Expiration before contact selects outer release.
82:E49C   8   8   BNE $82:E4A3
82:E49E   8   8   LDA #$04
82:E4A0   8   8   STA $01           ; No submission or last-chance pickup here.
82:E4A2   8   8   RTS
```

### 82:E4A3

Continue to the supported contact in x1-sub-tanks.

```asm
; Source    M   X   Instruction       Interpretation
82:E4A3   8   8   LDA $27
82:E4A5   8   8   BIT #$01
82:E4A7   8   8   BNE $82:E4AD      ; Odd blink parity suppresses submission only. A hidden pickup can still be collected.
82:E4A9   8   8   JSL $8280B4       ; Present when visible.
```

### 82:E4C9

Supported miss.

```asm
; Source    M   X   Instruction       Interpretation
82:E4C9   8   8   JSL $848EEA       ; The only one of these three misses that advances the pose.
82:E4CD   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-sub-tanks.md`
- `docs/parity/native-code/x1/x1-drop-motion.md`
- `docs/parity/native-code/x1/x1-proximity.md`
- `XSharp/Engine/Entities/Items/Item.cs`
- `XSharp/Engine/Entities/Items/BigHealthRecover.cs`
- `XSharp/Engine/Entities/Items/SmallHealthRecover.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/NativeX1ItemDrops.cs`
- `XSharp/Engine/NativeX1Reserve.cs`
- `tools/parity/native_layouts.py`
- `tools/parity/native_placements.py`
- `tools/parity/test_x1_bank81_effects.py`

## Open questions

- Regression case. On a floor at 128, the large dynamic pickup starts at Y 112, crosses its apex on visit 16 at Y 93 plus 41/256 and records a floor on 32. Visit 33 commits support. Visit 34 changes pose and decrements 240. A hidden 59 to 58 tick can still grant the last unit to a reserve at $8D without overflowing to a second tank. Repeat admission with $80 and $82 to see no launch and no ordinary expiration.
- Item.AdvanceX1Recovery has the upward launch and delayed pose switch for dynamic drops. BaseEngine.AddBigHealthRecover and AddSmallHealthRecover set DurationFrames to zero without requesting that motion path. Compare the actual placed-item path against pickup_traces before reusing the dynamic launch. X3PlacedHealth has its own gate and is not an X1 binding.
- No claim about the origin of the short-lifetime status. The probe uses direct slot dispatches, the original foreground or an explicitly flat test platform, and a standing player definition. Moving geometry, mounted players, other titles and full scheduler ordering need separate measurement.

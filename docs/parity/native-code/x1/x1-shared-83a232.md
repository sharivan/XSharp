# X1 — Charged Boomerang Cutter, setup and optional trail allocation

X1 USA v1.0, $83:A232 at headerless file offset $01A232. Each initialized blade adds one to $0C25. The lead alone submits two pose requests at launch and reserves up to three siblings in quarter-turn order. Every initialized blade then attempts one independent trail allocation. This report connects $83:A232, $83:A25E and $83:A29C around the existing vector and sibling loops in x1-boomerang-cutter. The probe starts after player admission with $0BDD already one.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Group $97 at $AF:E13A | +$0000 | 2 | Selector $00. Add the word to the group base for $AF:E13E. Initial duration 1, marker $00 and image $00. | `83:A256` |
| D = weapon slot at $1228 + $40 times index | +$01 | 1 | Primary state. | `83:A1DB`, `83:A1EC` |
| D = weapon slot at $1228 + $40 times index | +$05 | 2 | Integer X. | `83:A23F` |
| D = weapon slot at $1228 + $40 times index | +$08 | 2 | Integer Y. | `83:A24A` |
| D = weapon slot at $1228 + $40 times index | +$10 | 1 | Resource selector. | `83:A204` |
| D = weapon slot at $1228 + $40 times index | +$11 | 1 | Orientation and attribute bits. | `83:A1F8`, `83:A2AA` |
| D = weapon slot at $1228 + $40 times index | +$16 | 1 | Pose group. | `83:A208` |
| D = weapon slot at $1228 + $40 times index | +$17 | 1 | Image marker. High bit arms a request. | `83:A266`, `83:A26E`, `83:A279` |
| D = weapon slot at $1228 + $40 times index | +$18 | 1 | Main or trail displacement. | `83:A200`, `83:A264`, `83:A276` |
| D = weapon slot at $1228 + $40 times index | +$20 | 2 | Contact descriptor address. | `83:A235` |
| D = weapon slot at $1228 + $40 times index | +$28 | 2 | Recent integer X. | `83:A241` |
| D = weapon slot at $1228 + $40 times index | +$2A | 2 | Middle X. | `83:A243` |
| D = weapon slot at $1228 + $40 times index | +$2D | 2 | Oldest X. | `83:A245` |
| D = weapon slot at $1228 + $40 times index | +$30 | 1 | Cleared interruption field. | `83:A1FA` |
| D = weapon slot at $1228 + $40 times index | +$31 | 2 | Request directory. | `83:A23A` |
| D = weapon slot at $1228 + $40 times index | +$3A | 2 | Recent Y. | `83:A24C` |
| D = weapon slot at $1228 + $40 times index | +$3C | 2 | Middle Y. | `83:A24E` |
| D = weapon slot at $1228 + $40 times index | +$3E | 2 | Oldest Y. | `83:A250` |
| X = free effect slot | +$00 | 1 | Effect occupancy. | `83:A2A2` |
| X = free effect slot | +$0A | 1 | Effect type. | `83:A2A7` |
| X = free effect slot | +$0C | 2 | Blade pointer. | `83:A2B2` |
| X = free effect slot | +$11 | 1 | Copied attributes. | `83:A2AC` |
| DBR $86 | $C01C | 4 | Signed center offsets (0,0) followed by half extents (16,16). | `83:A232`, `83:A235` |
| Low WRAM | $0BAD | 2 | Player integer X. | `83:A23C` |
| Low WRAM | $0BB0 | 2 | Player integer Y. | `83:A247` |
| Low WRAM | $0BB9 | 1 | Player attributes. | `83:A1F1` |
| Low WRAM | $0C25 | 1 | Initialized charged blades on this path. | `83:A1EE` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F750` | `DB A1 83` | encoded | `83:A1DB` | `80:F74F` | Enter the charged cutter with D still selecting the blade. |
| `83:A257` | `07 8F 84` | encoded | `84:8F07` | `83:A256` | Load selector zero. The nonzero-offset test at $83:A25C skips both requests and sibling allocation. |
| `83:A25F` | `CA 8F 84` | encoded | `84:8FCA` | `83:A25E` | Consume the pending main image marker. |
| `83:A271` | `CA 8F 84` | encoded | `84:8FCA` | `83:A270` | Consume the child marker. |
| `83:A29D` | `ED 82 82` | encoded | `82:82ED` | `83:A29C` | Search $0C98 through $0DF8 by $20. A zero first word returns Z set with M8/X16. |
| `83:A2B8` | `B4 80 82` | encoded | `82:80B4` | `83:A2B7` | Submit the blade for camera-relative presentation, even if the trail pool is full. |
| `80:F6D1` | `4F F7` | `80` | `80:F74F` | `80:D44D` | Weapon selector $16. |
| `83:A1E0` | `EA A1` | `83` | `83:A1EA` | `83:A1DD` | Offset $00. Setup. |
| `83:A1E2` | `C1 A2` | `83` | `83:A2C1` | `83:A1DD` | Offset $02. Motion dispatch. |
| `83:A1E4` | `87 A3` | `83` | `83:A387` | `83:A1DD` | Offset $04. Remove. |
| `83:A1E6` | `BB A2` | `83` | `83:A2BB` | `83:A1DD` | Offset $06. Resume and move. |
| `83:A1E8` | `87 A3` | `83` | `83:A387` | `83:A1DD` | Offset $08. Remove. |
| `83:A233` | `1C C0` | `86` | `86:C01C` | `83:A232` | Contact descriptor in DBR. |
| `83:A238` | `A7 AD` | `85` | `85:ADA7` | `83:A237` | Transfer directory read under DBR $85 in $84:8FCA. |
| `AF:A1C5` | `3A E1 AF` | encoded | `AF:E13A` | `83:A256` | Group $97. Each selector addresses a relative word from this base. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D44D

Normal weapon pass at $80:D439, M8/X8 after the position snapshot. D selects one of eight $40-byte slots. DBR $86, binary mode.

```asm
; Source    M   X   Instruction       Interpretation
80:D44D   8   8   JMP ($F6A5,X)     ; Selector $16 doubles to byte offset $2C.
```

### 80:F74F

Local bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F74F   8   8   JSL $83A1DB       ; Enter the charged cutter with D still selecting the blade.
80:F753   8   8   RTS
```

### 83:A1DB

Dispatch reused from x1-boomerang-cutter to verify the five state destinations.

```asm
; Source    M   X   Instruction       Interpretation
83:A1DB   8   8   LDX $01           ; Even primary byte.
83:A1DD   8   8   JMP ($A1E0,X)     ; Both deletion states share $83:A387.
```

### 83:A1EA

Setup before the ten-visit heading seed at $83:A20A.

```asm
; Source    M   X   Instruction       Interpretation
83:A1EA   8   8   LDA #$02
83:A1EC   8   8   STA $01           ; Activate for the next weapon pass.
83:A1EE   8   8   INC $0C25         ; Count a blade on its own setup visit.
83:A1F1   8   8   LDA $0BB9
83:A1F4   8   8   AND #$70          ; Keep player bits 4 through 6.
83:A1F6   8   8   ORA #$06          ; Set bits 1 and 2. Bit 6 selects the horizontal direction.
83:A1F8   8   8   STA $11
83:A1FA   8   8   STZ $30           ; Clear the primary interruption field.
83:A1FC   8   8   STZ $12
83:A1FE   8   8   LDA #$08
83:A200   8   8   STA $18           ; Base displacement for the main image.
83:A202   8   8   LDA #$FF
83:A204   8   8   STA $10           ; Use resource index $FF.
83:A206   8   8   LDA #$97
83:A208   8   8   STA $16           ; Pose group $97. Next seed heading as (offset + 8 right or 24 left) modulo 32.
```

### 83:A232

M16/X8 after setting both velocity words. The initial coordinates have integer precision.

```asm
; Source    M   X   Instruction       Interpretation
83:A232  16   8   LDA #$C01C        ; Descriptor at $86:C01C.
83:A235  16   8   STA $20
83:A237  16   8   LDA #$ADA7        ; Bank $85 request directory relative to $ADA7.
83:A23A  16   8   STA $31
83:A23C  16   8   LDA $0BAD         ; Read player integer X.
83:A23F  16   8   STA $05           ; Keep the slot fraction at +$04.
83:A241  16   8   STA $28
83:A243  16   8   STA $2A
83:A245  16   8   STA $2D           ; All three X samples start equal.
83:A247  16   8   LDA $0BB0         ; Read player integer Y.
83:A24A  16   8   STA $08           ; Keep the slot fraction at +$07.
83:A24C  16   8   STA $3A
83:A24E  16   8   STA $3C
83:A250  16   8   STA $3E           ; All three Y samples start equal.
83:A252  16   8   SEP #$20
83:A254   8   8   LDA #$00
83:A256   8   8   JSL $848F07       ; Load selector zero. The nonzero-offset test at $83:A25C skips both requests and sibling allocation.
```

### 83:A25E

Zero-offset lead only. These calls build CPU queue records.

```asm
; Source    M   X   Instruction       Interpretation
83:A25E   8   8   JSL $848FCA       ; Consume the pending main image marker.
83:A262   8   8   LDA #$0C
83:A264   8   8   STA $18           ; Temporarily select the child's displacement.
83:A266   8   8   LDA $17
83:A268   8   8   PHA               ; Save the consumed main marker.
83:A269   8   8   CLC
83:A26A   8   8   ADC #$08          ; Child image index is eight higher.
83:A26C   8   8   ORA #$80          ; Arm a second request.
83:A26E   8   8   STA $17
83:A270   8   8   JSL $848FCA       ; Consume the child marker.
83:A274   8   8   LDA #$08
83:A276   8   8   STA $18           ; Restore main displacement.
83:A278   8   8   PLA
83:A279   8   8   STA $17           ; Restore the saved main marker. The loop at $83:A27B then tries offsets 24, 16 and 8 until the first failure.
```

### 83:A29C

All blades converge here. X may already be wide after a sibling search. The trail allocator sets both widths itself.

```asm
; Source    M   X   Instruction       Interpretation
83:A29C   8   8   JSL $8282ED       ; Search $0C98 through $0DF8 by $20. A zero first word returns Z set with M8/X16.
83:A2A0   8   8   BNE $83:A2B5      ; Failure skips only the child stores.
83:A2A2   8   8   INC $0000,X       ; Claim the effect with positive status.
83:A2A5   8   8   LDA #$03
83:A2A7   8   8   STA $000A,X       ; Type three in the $80:F777 directory.
83:A2AA   8   8   LDA $11
83:A2AC   8   8   STA $0011,X       ; Copy orientation.
83:A2AF   8   8   REP #$20
83:A2B1  16   8   TDC               ; TDC supplies the owner slot address.
83:A2B2  16   8   STA $000C,X       ; Word pointer in the trail, independent of DBR.
```

### 83:A2B5

Success enters M16/X16. Failure enters M8/X16. Both narrow immediately.

```asm
; Source    M   X   Instruction       Interpretation
83:A2B5  16  16   SEP #$30          ; Restore byte widths.
83:A2B7   8   8   JML $8280B4       ; Submit the blade for camera-relative presentation, even if the trail pool is full.
```

## Sources

- `docs/parity/native-code/x1/x1-boomerang-cutter.md`
- `docs/parity/native-code/x1/x1-pool-f6a5-0e.md`
- `docs/parity/native-code/x1/x1-service-848fca.md`
- `XSharp/Engine/Players/X1BoomerangCutterControl.cs`
- `XSharp/Engine/Entities/Weapons/X1BoomerangCutterWeapon.cs`
- `XSharp/Engine/NativeBoomerangCutter.cs`
- `XSharp/Engine/Entities/Effects/X1BoomerangCutterTrail.cs`
- `tools/parity/test_x1_bank83_weapons.py`

## Open questions

- Regression case. With all later slots free, the first sweep creates four blades and four child records. The heading offsets are 0, 24, 16 and 8. Setup calls the request helper twice, advancing $00A3 by 32. Running only the lead with one free weapon slot and no free effect slot leaves $0BDD at two and $0C25 at one, with the lead still submitted.
- NativeBoomerangCutter.FireCutter uses the same offset order and optional eight-slot pool. SpawnCutterTrail uses a separate twelve-slot pool. The managed loop creates siblings together, while native activation depends on their slot positions in the current sweep. With the lead in slot one and slot zero free, the first sweep leaves $0BDD at four and $0C25 at three. The earlier sibling at $1228 initializes on the second sweep with timer ten, one visit behind all other blades.
- The pending request queue starts empty. DMA, prior admission and wall direction selection are outside this test. The counter name describes only the observed path. Other weapons also use $0C25.

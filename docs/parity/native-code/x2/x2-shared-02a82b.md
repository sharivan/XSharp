# X2 — Vehicle and Road Rider phase-gated effects follow the owner’s integer displacement

Entry `$02:A82B` at file offset `$01282B` in the unheadered image. The ordinary entry sets subtype $20. The adjacent $02:A832 entry selects $1F. Both write absolute scratch $0000 before sampling global count $09CC. On multiples of eight each call independently tries a type 1 slot. A successful request gets ID $10, action offset $14, the owner’s integer position and the owner address. A failed allocation or off-phase visit returns without creating a child. D is the vehicle singleton ($0CC8) or a Road Rider slot. The reviewed callers enter with byte A and indices and gameplay DBR $06.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Vehicle or Road Rider D | +$05 | 2 | Integer X. The low fractional byte does not participate. | `02:A862`, `02:A864` |
| Vehicle or Road Rider D | +$08 | 2 | Integer Y copied without a displacement. | `02:A867`, `02:A869` |
| Vehicle or Road Rider D | +$11 | 1 | Published attributes supply the low six bits. | `02:A857`, `02:A859` |
| Vehicle or Road Rider D | +$19 | 1 | Cached terrain bits are tested after the ordinary attempt. | `02:A16E`, `02:A97B` |
| Vehicle or Road Rider D | +$33 | 1 | Direction byte ORed with the masked flags. | `02:A85B` |
| Type 1 slot at X, stride $20 | +$00 | 2 | Zero header word required. Activation increments +$00 and leaves +$01 clear. | `02:A83E`, `02:A842`, `02:A844` |
| Type 1 slot at X, stride $20 | +$02 | 1 | Byte displacement $14 in the later update directory. | `02:A84E`, `03:EB03` |
| Type 1 slot at X, stride $20 | +$0A | 2 | Type 1 ID $10 followed by subtype $20 or $1F. | `02:A849`, `02:A854`, `03:EAC9` |
| Type 1 slot at X, stride $20 | +$0C | 2 | Raw owner D, used by the existing $03:EBF7 handler to read +$05/+08 and +$22/+24. | `02:A86C`, `02:A86D`, `03:EB05` |
| Type 1 slot at X, stride $20 | +$11 | 1 | Result of (owner flags AND $3F) OR owner direction. This precedes the child’s own attribute merge. | `02:A85D` |
| Low WRAM | $0000 | 1 | Scratch subtype written before every request, even when skipped. | `02:A82D`, `02:A834`, `02:A851` |
| Low WRAM | $09CC | 1 | Logic phase admits counts $00,$08 through $F8. | `02:A837`, `02:A83A` |
| DBR $06 | $E86B | 8 | Two four-byte rows have index $23, group $22 and output zero. Subtype $1F selects script $1F and subtype $20 selects $22. | `03:EACE`, `03:EAD0` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F673` | `2B F7` | `80` | `80:F72B` | `80:D01C` | Family one ID $10 at $F653+2*$10. |
| `03:EB1C` | `F7 EB` | `03` | `03:EBF7` | `03:EB05` | Action $14 follows owner deltas before the retirement check. See x2-actor-2e. |
| `03:EAD1` | `EF E7` | `06` | `06:E7EF` | `03:EAD0` | Four-byte descriptor directory in DBR $06. |
| `02:A16C` | `2B A8` | `02` | `02:A82B` | `02:A16B` | Request $20 before checking support. |
| `02:A177` | `2C A4` | `02` | `02:A42C` | `02:A176` | The ungrounded jump sets substate eight after the first attempt. |
| `02:A979` | `2B A8` | `02` | `02:A82B` | `02:A978` | Request $20 using the rider as owner. |
| `02:A984` | `2C A4` | `02` | `02:A42C` | `02:A983` | The ungrounded branch selects substate four. |
| `02:A34F` | `32 A8` | `02` | `02:A832` | `02:A34E` | Request $1F on held boost, independently of the command cadence. |
| `02:A99C` | `32 A8` | `02` | `02:A832` | `02:A99B` | Try $1F even if the copied column is zero. |
| `02:A99F` | `CA A4` | `02` | `02:A4CA` | `02:A99E` | Continue to ordinary slope integration. |
| `02:A83F` | `97 DA 00` | encoded | `00:DA97` | `02:A83E` | Scan $1818 in $20-byte steps. Return A8 and both indices wide. |
| `80:F72C` | `C3 EA 03` | encoded | `03:EAC3` | `80:F72B` | Enter the shared type 1 effect controller. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 02:A16B

Vehicle substate four starts with the ordinary request.

```asm
; Source    M   X   Instruction       Interpretation
02:A16B   8   8   JSR $A82B         ; Request $20 before checking support.
02:A16E   8   8   LDA $19
02:A170   8   8   BIT #$04          ; A missing cached floor bit selects falling.
02:A172   8   8   BNE $02:A179      ; The grounded branch can later reach $02:A34E.
02:A174   8   8   LDA #$08
02:A176   8   8   JMP $A42C         ; The ungrounded jump sets substate eight after the first attempt.
```

### 02:A978

Rider drive attempts the same effect before the floor branch.

```asm
; Source    M   X   Instruction       Interpretation
02:A978   8   8   JSR $A82B         ; Request $20 using the rider as owner.
02:A97B   8   8   LDA $19
02:A97D   8   8   BIT #$04          ; Test cached floor bit 2.
02:A97F   8   8   BNE $02:A986      ; The grounded branch can also request $1F.
02:A981   8   8   LDA #$04
02:A983   8   8   JMP $A42C         ; The ungrounded branch selects substate four.
```

### 02:A34E

The vehicle’s boost path can enter the adjacent selector in the same visit.

```asm
; Source    M   X   Instruction       Interpretation
02:A34E   8   8   JSR $A832         ; Request $1F on held boost, independently of the command cadence.
02:A351   8   8   LDA #$02
02:A353   8   8   STA $3D           ; Set the speed column even if allocation failed.
```

### 02:A991

The rider’s second entry has a separate occupied-vehicle gate.

```asm
; Source    M   X   Instruction       Interpretation
02:A991   8   8   BIT $0CD8         ; Test the control bit in the vehicle, independently of the speed column.
02:A994   8   8   BVC $02:A99E      ; Skip $1F when bit 6 is clear.
02:A996   8   8   LDA $0D05
02:A999   8   8   STA $3D
02:A99B   8   8   JSR $A832         ; Try $1F even if the copied column is zero.
02:A99E   8   8   JMP $A4CA         ; Continue to ordinary slope integration.
```

### 02:A82B

Ordinary entry.

```asm
; Source    M   X   Instruction       Interpretation
02:A82B   8   8   LDA #$20
02:A82D   8   8   STA $0000         ; Write the absolute low WRAM byte. No owner field changes here.
02:A830   8   8   BRA $02:A837      ; Skip the alternate selector.
```

### 02:A832

Alternate entry.

```asm
; Source    M   X   Instruction       Interpretation
02:A832   8   8   LDA #$1F          ; Use descriptor selector $1F.
02:A834   8   8   STA $0000         ; Reuse absolute scratch even on rejection.
```

### 02:A837

Common phase gate.

```asm
; Source    M   X   Instruction       Interpretation
02:A837   8   8   LDA $09CC         ; Global logic count, independent of parent age and action.
02:A83A   8   8   BIT #$07          ; Test the low three bits without changing A.
02:A83C   8   8   BNE $02:A872      ; Nonzero returns directly with Z clear and the counter in A. X and Y are unchanged.
02:A83E   8   8   JSL $00DA97       ; Scan $1818 in $20-byte steps. Return A8 and both indices wide.
```

### 02:A842

Create the child only when the allocator returned a zero word.

```asm
; Source    M   X   Instruction       Interpretation
02:A842   8  16   BNE $02:A870      ; On failure A=$01 and X=$1D18. Skip all child writes.
02:A844   8  16   INC $0000,X       ; Claim the low byte. +$01 remains zero.
02:A847   8  16   LDA #$10
02:A849   8  16   STA $000A,X       ; Small controller $10.
02:A84C   8  16   LDA #$14
02:A84E   8  16   STA $0002,X       ; Set action offset $14 before initialization.
02:A851   8  16   LDA $0000
02:A854   8  16   STA $000B,X       ; Copy the chosen selector from scratch.
02:A857   8  16   LDA $11
02:A859   8  16   AND #$3F          ; Discard bits 6..7 of the ordinary published flags.
02:A85B   8  16   ORA $33           ; OR the owner direction byte without masking it again.
02:A85D   8  16   STA $0011,X
02:A860   8  16   REP #$20
02:A862  16  16   LDA $05
02:A864  16  16   STA $0005,X       ; Integer X only.
02:A867  16  16   LDA $08
02:A869  16  16   STA $0008,X       ; Integer Y only.
02:A86C  16  16   TDC               ; TDC sets N and Z from the full parent address.
02:A86D  16  16   STA $000C,X       ; Raw parent link, little-endian.
```

### 02:A870

Restore byte widths after either allocator result. A is already a byte on failure.

```asm
; Source    M   X   Instruction       Interpretation
02:A870  16  16   SEP #$30          ; Truncate X. The allocator preserves the original Y. On success A retains the low byte of D.
```

### 02:A872

All paths share the same local return.

```asm
; Source    M   X   Instruction       Interpretation
02:A872   8   8   RTS               ; No dedicated Boolean return. The caller next loads a condition or starts movement.
```

### 80:D018

Ordinary family one dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D018   8   8   LDA $0A
80:D01A   8   8   ASL A
80:D01B   8   8   TAX
80:D01C   8   8   JSR ($F653,X)     ; Double ID $10 for the word at $80:F673.
```

### 80:F72B

Child bridge in the $80 mirror.

```asm
; Source    M   X   Instruction       Interpretation
80:F72B   8   8   JSL $03EAC3       ; Enter the shared type 1 effect controller.
80:F72F   8   8   RTS
```

### 03:EAC9

On initialization, use the two adjacent descriptors. The controller’s complete selection path is in x2-actor-2e.

```asm
; Source    M   X   Instruction       Interpretation
03:EAC9   8   8   LDA $0B           ; Read subtype $1F or $20.
03:EACB   8   8   STZ $0B           ; Clear the subtype on the first visit.
03:EACD   8   8   ASL A
03:EACE   8   8   ASL A             ; Multiply by four in byte mode for Y=$7C or $80.
03:EACF   8   8   TAY
03:EAD0   8   8   LDA $E7EF,Y       ; DBR $06 maps these displacements to $E86B and $E86F.
```

### 03:EB03

Later child updates use the preinstalled action.

```asm
; Source    M   X   Instruction       Interpretation
03:EB03   8   8   LDX $02
03:EB05   8   8   JMP ($EB08,X)     ; Offset $14 targets $03:EBF7 through table word $EB1C.
```

## Sources

- `docs/parity/native-code/x2/x2-actor-road-rider.md`
- `docs/parity/native-code/x2/x2-pool-f90d-24.md`
- `docs/parity/native-code/x2/x2-pool-f90d-25.md`
- `docs/parity/native-dispatch/x2.md`
- `docs/enemies/native/review/X2-RoadRider.md`
- `XSharp.Enemies.X2/Enemies/Functional/RoadRider.cs`
- `XSharpShared/Engine/Parity/X2SceneMemory.cs`
- `XSharp.Tests/X2RoadRiderReviewTests.cs`
- `docs/parity/native-code/x2/x2-actor-2e.md`
- `docs/parity/native-code/x2/x2-actor-crash-roader.md`
- `tools/parity/test_x2_shared_queue.py`

## Open questions

- With global count eight and a grounded rider in vehicle mode, test zero, one and two free slots. The $20 request occurs first, then $1F can claim the next slot. With count seven neither allocates. For the ungrounded caller, the first request still precedes the floor test.
- The $20 and $1F descriptors select different scripts. The $14 handler adds the current owner position minus its saved words without testing ownership. If D has been reused by then it can follow a different record. Slot reuse, child scheduling and which visit first contributes a delta need capture evidence.
- RoadRider.UpdateController advances the body, synchronizes it and calls Break on crash. It has no corresponding independent phase-gated type 1 requests in the inspected code. Verify the two effects separately from the mandatory $30 companion at $02:AA2B and the later break fragments. The visible identity and duration of each effect are not inferred from the descriptor alone.

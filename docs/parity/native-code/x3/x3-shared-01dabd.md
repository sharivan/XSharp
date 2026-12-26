# X3 — Three pickup descriptor selectors and refresh timing

$01:DABD (headerless file offset $00DABD). The extra-life selector, the Sub Tank selector at $01:DCB2 (file $00DCB2) and the Heart Tank selector at $01:EA43 (file $00EA43) each occupy 21 bytes. Only their ordinary descriptor immediates differ. Any nonzero +$28 selects $06:D4DF. For life and Sub Tank this refresh follows even the retirement handler. For an active Heart Tank it precedes the movement or acquisition dispatch. D is an item slot, normally $1518 through $17E8 at stride $30. DBR=$06 supplies the eventual table bank. Entry and exit are M8/X8.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Item D | +$01 | 1 | Outer primary byte for extra lives and Sub Tanks. | `01:D933`, `01:DAD2` |
| Item D | +$02 | 1 | Active secondary byte for Heart Tanks. | `01:E89A`, `01:E89C` |
| Item D | +$28 | 1 | Attachment flag. Initialization can clear it before the first refresh. | `01:D94A`, `01:DAF5`, `01:DABF`, `01:DCB4`, `01:EA45` |
| Item D | +$20 | 2 | Little-endian bounds offset in bank $06. The two tank offsets identify distinct records with equal first four bytes. | `01:DAC6`, `01:DACD`, `01:DCBB`, `01:DCC2`, `01:EA4C`, `01:EA53`, `01:E87A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:D93C` | `42 D9` | `01` | `01:D942` | `01:D935` | Initialization. |
| `01:D93E` | `6A D9` | `01` | `01:D96A` | `01:D935` | Active. |
| `01:D940` | `9C DA` | `01` | `01:DA9C` | `01:D935` | Retirement. |
| `01:D939` | `BD DA` | `01` | `01:DABD` | `01:D938` | Extra life descriptor selector. |
| `01:DAC4` | `DF D4` | `06` | `06:D4DF` | `01:DAC3` | Shared attached box, center (0, 0), half extents (16, 6). |
| `01:DACB` | `01 D5` | `06` | `06:D501` | `01:DACA` | Extra life ordinary descriptor. |
| `01:DADB` | `E1 DA` | `01` | `01:DAE1` | `01:DAD4` | Initialization. |
| `01:DADD` | `23 DB` | `01` | `01:DB23` | `01:DAD4` | Active. |
| `01:DADF` | `AA DC` | `01` | `01:DCAA` | `01:DAD4` | Retirement. |
| `01:DAD8` | `B2 DC` | `01` | `01:DCB2` | `01:DAD7` | Sub Tank descriptor selector. |
| `01:DCB9` | `DF D4` | `06` | `06:D4DF` | `01:DCB8` | Shared attached box, center (0, 0), half extents (16, 6). |
| `01:DCC0` | `0B D5` | `06` | `06:D50B` | `01:DCBF` | Sub Tank ordinary descriptor. |
| `01:E89F` | `A7 E8` | `01` | `01:E8A7` | `01:E89C` | First phase. |
| `01:E8A1` | `EE E8` | `01` | `01:E8EE` | `01:E89C` | Second phase. |
| `01:E8A3` | `2D E9` | `01` | `01:E92D` | `01:E89C` | Third phase. |
| `01:E8A5` | `5B E9` | `01` | `01:E95B` | `01:E89C` | Acquisition. |
| `01:E898` | `43 EA` | `01` | `01:EA43` | `01:E897` | Heart Tank descriptor selector. |
| `01:EA4A` | `DF D4` | `06` | `06:D4DF` | `01:EA49` | Shared attached box, center (0, 0), half extents (16, 6). |
| `01:EA51` | `31 D8` | `06` | `06:D831` | `01:EA50` | Heart Tank ordinary descriptor. |
| `01:E878` | `31 D8` | `06` | `06:D831` | `01:E877` | Initial Heart Tank box. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:D933

Extra life outer dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
01:D933   8   8   LDX $01           ; Even primary offset.
01:D935   8   8   JSR ($D93C,X)     ; Call through the program-bank handler table.
01:D938   8   8   JSR $DABD         ; Update the pointer on return without rechecking activity.
01:D93B   8   8   RTL
```

### 01:DABD

Extra life attached branch.

```asm
; Source    M   X   Instruction       Interpretation
01:DABD   8   8   REP #$10          ; Widen X/Y. A stays one byte wide.
01:DABF   8  16   LDA $28           ; Read only the flag byte. $80 has the same effect as one.
01:DAC1   8  16   BEQ $01:DACA
01:DAC3   8  16   LDX #$D4DF        ; Shared data-bank offset.
01:DAC6   8  16   STX $20           ; Write both pointer bytes directly to the item.
01:DAC8   8  16   BRA $01:DACF
```

### 01:DACA

Extra life ordinary branch and shared return.

```asm
; Source    M   X   Instruction       Interpretation
01:DACA   8  16   LDX #$D501        ; Ordinary box with center (+1, −2), half extents (6, 9).
01:DACD   8  16   STX $20
01:DACF   8  16   SEP #$10          ; Narrow indexes. N remains set from the 16-bit pointer, including when its low byte is positive.
01:DAD1   8   8   RTS               ; X is the low pointer byte. A retains +$28, B and Y survive. Z clear, C/V unchanged, D and DBR preserved.
```

### 01:DAD2

Sub Tank outer dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
01:DAD2   8   8   LDX $01           ; Even primary offset.
01:DAD4   8   8   JSR ($DADB,X)     ; Call through the program-bank handler table.
01:DAD7   8   8   JSR $DCB2         ; Update the pointer on return without rechecking activity.
01:DADA   8   8   RTL
```

### 01:DCB2

Sub Tank attached branch.

```asm
; Source    M   X   Instruction       Interpretation
01:DCB2   8   8   REP #$10          ; Widen X/Y. A stays one byte wide.
01:DCB4   8  16   LDA $28           ; Read only the flag byte. $80 has the same effect as one.
01:DCB6   8  16   BEQ $01:DCBF
01:DCB8   8  16   LDX #$D4DF        ; Shared data-bank offset.
01:DCBB   8  16   STX $20           ; Write both pointer bytes directly to the item.
01:DCBD   8  16   BRA $01:DCC4
```

### 01:DCBF

Sub Tank ordinary branch and shared return.

```asm
; Source    M   X   Instruction       Interpretation
01:DCBF   8  16   LDX #$D50B        ; Ordinary box with center (0, 0), half extents (6, 8).
01:DCC2   8  16   STX $20
01:DCC4   8  16   SEP #$10          ; Narrow indexes. N remains set from the 16-bit pointer, including when its low byte is positive.
01:DCC6   8   8   RTS               ; X is the low pointer byte. A retains +$28, B and Y survive. Z clear, C/V unchanged, D and DBR preserved.
```

### 01:E897

Active Heart Tank.

```asm
; Source    M   X   Instruction       Interpretation
01:E897   8   8   JSR $EA43         ; Refresh before selecting the handler.
01:E89A   8   8   LDX $02           ; Use the secondary offset. A later change to +$28 is not seen by this refresh.
01:E89C   8   8   JMP ($E89F,X)     ; Jump through four phase words.
```

### 01:EA43

Heart Tank attached branch.

```asm
; Source    M   X   Instruction       Interpretation
01:EA43   8   8   REP #$10          ; Widen X/Y. A stays one byte wide.
01:EA45   8  16   LDA $28           ; Read only the flag byte. $80 has the same effect as one.
01:EA47   8  16   BEQ $01:EA50
01:EA49   8  16   LDX #$D4DF        ; Shared data-bank offset.
01:EA4C   8  16   STX $20           ; Write both pointer bytes directly to the item.
01:EA4E   8  16   BRA $01:EA55
```

### 01:EA50

Heart Tank ordinary branch and shared return.

```asm
; Source    M   X   Instruction       Interpretation
01:EA50   8  16   LDX #$D831        ; Ordinary box with center (0, 0), half extents (6, 8).
01:EA53   8  16   STX $20
01:EA55   8  16   SEP #$10          ; Narrow indexes. N remains set from the 16-bit pointer, including when its low byte is positive.
01:EA57   8   8   RTS               ; X is the low pointer byte. A retains +$28, B and Y survive. Z clear, C/V unchanged, D and DBR preserved.
```

### 01:D942

Extra life on initialization.

```asm
; Source    M   X   Instruction       Interpretation
01:D942   8   8   LDA #$02
01:D944   8   8   STA $01
01:D946   8   8   STZ $12
01:D948   8   8   STZ $18
01:D94A   8   8   STZ $28           ; Clear the attachment flag before returning to the outer refresh.
```

### 01:DAED

Sub Tank on successful initialization.

```asm
; Source    M   X   Instruction       Interpretation
01:DAED   8   8   LDA #$02
01:DAEF   8   8   STA $01
01:DAF1   8   8   STZ $12
01:DAF3   8   8   STZ $18
01:DAF5   8   8   STZ $28           ; Clear the flag before the outer refresh.
```

### 01:E875

Heart Tank initialization bypasses the active selector.

```asm
; Source    M   X   Instruction       Interpretation
01:E875   8   8   REP #$20
01:E877  16   8   LDA #$D831        ; Explicit ordinary pointer in word A.
01:E87A  16   8   STA $20           ; Store the same word used later when detached.
01:E87C  16   8   SEP #$20
```

## Sources

- `docs/parity/native-code/x3/x3-life-cycle.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-sub-tanks.md`
- `docs/parity/native-code/x3/x3-pool-f49b-17.md`
- `docs/parity/native-code/x3/x3-pool-f49b-01.md`
- `XSharp/Engine/Entities/Items/Item.cs`
- `XSharp/Engine/Entities/Items/LifeUp.cs`
- `XSharp/Engine/Entities/Items/SubTankItem.cs`
- `XSharp/Engine/Entities/Items/HeartTank.cs`

## Open questions

- Regression. Read the four signed centers and positive extents from the original table addresses, switch through zero, one and $80, and verify P and adjacent bytes. Run both outer initialization and retirement dispatches. Stop the Heart Tank at each of its four phase entries and check the installed pointer.
- Item.GetHitbox supplies the same wide carrier box. LifeUp and SubTankItem inherit the ordinary path. HeartTank explicitly supplies the centered (6, 8) extents only under X1 NativeTiming. Compare the X3 fallback animation bounds, especially the asymmetric extra-life center and the frame on which a retrieval carrier detaches.
- These selectors assign near addresses. The center and half-extent interpretation follows the other pickup descriptors. The probes do not establish contact edge inclusivity or a particular attachment source.

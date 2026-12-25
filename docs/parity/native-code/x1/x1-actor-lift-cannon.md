# X1 — Lift Cannon support, firing and linked slots

X1 USA 1.0 SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. The 13 ordinary stage streams contain one regular $59 placement, at $85:92BF in stage 05, matching native record 37 at (1363,920) with parameter zero. No regular $58 or $5A record occurs in those streams. Platform, gun and shaft have separate 64-byte slots. The regular dispatch selects A8 and X8. The support resolver at $82:D7D0 saves and restores status. Allocation returns A8/X16 with Z set on success. The platform supplies $80 in +$2C on each support check. Only a shallow overlap from above sets bit 0. The horizontal separation path writes player flags without setting support. This distinction controls carrying, the upper stop and the ninety-call recovery counter. The primary shaft sets its extension latch before trying to allocate the decorative segment, even on failure.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Platform $59 at D | +$01 | 1 | Even dispatch offset 0 through $10. Gun loss after dispatch overrides the selected phase with $0C. | `87:E7D4`, `87:E7DF`, `87:E874`, `87:E88A`, `87:E983`, `87:E9BB`, `87:E9DD` |
| Platform $59 at D | +$02 | 1 | Direction phase to resume when firing completes. | `87:EA1F`, `87:E981` |
| Platform $59 at D | +$03 | 1 | Marker gate mode 0 requires bit 0 and mode 1 requires bit 1. | `87:E835`, `87:E8B2`, `87:E921`, `87:EA35`, `87:EA3C` |
| Platform $59 at D | +$1C | 2 | Signed upward 8.8 speed, subtracted from Y. Zeroed on head loss. | `87:E7E7`, `87:E86E`, `87:E884`, `87:E9E4` |
| Platform $59 at D | +$1E | 1 | Gravity magnitude of 64 subpixels per falling update. | `87:E7ED`, `87:E9AB` |
| Platform $59 at D | +$1F | 1 | Initial one-call delay, then 96 calls between target choices. Reused as the grounded streak counter. | `87:E82B`, `87:E857`, `87:E89B`, `87:E9BD`, `87:E9CE`, `87:E9D3` |
| Platform $59 at D | +$2C | 1 | Seed $80 suppresses the underside special path. Low bits are cleared before the probe. Bit 0 reports shallow top support. | `87:E851`, `87:E904`, `87:E99B`, `87:E9C2`, `87:E9CA`, `87:EA0A`, `82:D82E`, `82:D847`, `87:E9C8` |
| Platform $59 at D | +$33 | 2 | Regular gun slot address, installed only on allocation success. | `87:EA49`, `87:E8B0`, `87:E987`, `87:EAC4` |
| Platform $59 at D | +$35 | 2 | Primary shaft slot address, installed only on success. | `87:EA78`, `87:EADA` |
| Platform $59 at D | +$37 | 2 | Integer target Y, either player Y plus 32, player Y minus 72, or landing Y minus 200. | `87:E895`, `87:E8F2`, `87:E957`, `87:E9EC`, `87:E9FE` |
| Platform $59 at D | +$39 | 1 | Gate countdown decremented only in moving phases without pending gun loss. A missing marker restores 1. | `87:E827`, `87:E8AC`, `87:E8C9`, `87:E91B`, `87:E938`, `87:EA17` |
| Platform $59 at D | +$3A | 1 | Fire pause counter initialized to 16. | `87:EA1B`, `87:E97D` |
| Platform $59 at D | +$3B | 1 | Pending destruction flag from the gun. Consumed after one platform state dispatch. | `87:E7D9`, `87:E7E1`, `87:E81D`, `87:E8A6`, `87:E915` |
| Platform $59 at D | +$3C | 2 | Integer spawn Y minus 144, tested before each upward move. | `87:E844`, `87:E8DC` |
| Platform $59 at D | +$3E | 2 | Lower shaft address checked for type $5A on cleanup. | `87:EAF0`, `87:EAF4` |
| Regular slot | +$24 | 2 | Previous integer Y captured by the ordinary scheduler before the controller runs. | `80:D54C`, `80:D54E` |
| Low WRAM | $0000 | 2 | Signed horizontal overlap in pixels after the descriptor test. A negative value requests leftward correction. | `84:9CB8`, `82:D80A` |
| Low WRAM | $0002 | 2 | Signed inclusive vertical overlap. Negative when the player center is at or above the actor center and a valid overlap exists. | `84:9CFF`, `82:D826` |
| Low WRAM | $0004 | 2 | Unsigned inclusive X depth on overlap. The horizontal correction uses min(depth,7) minus one. | `84:9CAE`, `82:D7FE`, `82:D809` |
| Low WRAM | $0006 | 2 | Unsigned inclusive Y depth on overlap. Values 1 through 7 use the vertical path, 8 and greater select horizontal separation. | `84:9CF5`, `82:D7F3`, `82:D7F6`, `82:D833`, `82:D85D` |
| Low WRAM | $0010 | 2 | Temporary sign indicator. The low byte becomes the high byte of the word BIT reads from $0F. | `84:9CCC`, `84:9CE7`, `84:9CF7` |
| Low WRAM | $0BD4 | 2 | Player collision flags are ORed by a word TSB. Horizontal corrections use masks 1 and 2, upper support uses 4 and underside uses 8. These are distinct from actor +$2C. | `82:D81E`, `82:D870` |
| Low WRAM | $0BAD | 2 | Player integer world X. May receive a bounded push and a later carry delta. | `82:D81A`, `82:C71A` |
| Low WRAM | $0BB0 | 2 | Player integer world Y. The seek target reads this coordinate after resolving support. | `82:D86C`, `82:C726`, `87:E85D`, `87:E88E` |
| Gun $58 at D | +$01 | 1 | Even state offset 0, 2 or 4. The gun stores its previous step in +$02 while firing. | `87:E547`, `87:E634`, `87:E638`, `87:E604` |
| Gun $58 at D | +$08 | 2 | Integer Y updated by the change in platform integer Y while in tracking state. Gun setup and firing wait do not execute this tracking write. | `87:E5D3`, `87:E6EB`, `87:E7C3` |
| Gun $58 at D | +$0F | 1 | Bit 0 or bit 1 permits a shot in the corresponding owner mode. Exact value 1 determines horizontal launches. Bit 7 marks firing animation end. | `87:E5FA`, `87:E63A`, `87:E8B6`, `87:E8C0`, `87:EA2E` |
| Gun $58 at D | +$26 | 1 | Contact damage value 3. | `87:E5A5` |
| Gun $58 at D | +$27 | 1 | Initial gun HP 4. The death branch checks the low seven bits after weapon reception. | `87:E59D`, `87:E54C`, `87:E556`, `87:E558` |
| Gun $58 at D | +$28 | 1 | Response row 1. The managed weapon receiver reads the corresponding 30-column table at $86:EF7D for reviewed X1 indexes. | `87:E5A1`, `87:E550` |
| Gun $58 at D | +$38 | 1 | Hostile pair count starts at 2. A successful first allocation selects the negative horizontal offset. The second selects the positive offset. | `87:E653`, `87:E655`, `87:E693`, `87:E74B` |
| Gun $58 at D | +$3A | 2 | Platform slot address copied from D on regular gun allocation. Used for positioning and death notification. | `87:EA6A`, `87:E5C7`, `87:E57D` |
| Gun $58 at D | +$3C | 1 | Shot request set by the platform and cleared after both independent batches. | `87:EA56`, `87:EA2B`, `87:E5D7`, `87:E5E1` |
| Gun $58 at D | +$3D | 1 | Release latch set by the platform after its 16-call pause and consumed only with the end marker. | `87:E5AF`, `87:E98B`, `87:E5FE`, `87:E606` |
| Gun $58 at D | +$3E | 1 | Saved firing marker shared by hostile and smoke selection. | `87:E63C`, `87:E66A`, `87:E771`, `87:E798` |
| Column $5A at D | +$33 | 2 | Integer initial shaft Y minus 96. Only a strictly negative current Y minus this threshold triggers the extension. | `87:EB5A`, `87:EBA4`, `87:EBA6` |
| Column $5A at D | +$35 | 1 | Zero for the primary, one for the decorative extension. Nonzero skips the contact descriptor, receiver, solid resolution and carry. | `87:EA99`, `87:EBDD`, `87:EB10`, `87:EB47`, `87:EB7E`, `87:EBB7` |
| Column $5A at D | +$36 | 1 | One-shot extension latch, initially zero for primary and one for the lower instance. Set before the slot request. | `87:EA96`, `87:EB5C`, `87:EB9A`, `87:EBAC`, `87:EBD8` |
| Column $5A at D | +$3A | 2 | Both shaft actors point to the same platform slot. | `87:EA93`, `87:EB65`, `87:EB8C`, `87:EBF0`, `87:EBF2` |
| Low WRAM during emission | $0000 | 4 | Two signed 16-bit offsets in pixels. Gun and smoke preparation overwrite the same scratch separately. | `87:E6A4`, `87:E6A7`, `87:E6E5`, `87:E6EE`, `87:E77C`, `87:E77F`, `87:E7BD`, `87:E7C6` |
| New hostile slot at X | +$05 | 2 | Integer X after muzzle adjustment. This write leaves the previous +$04 fraction untouched. | `87:E6E8` |
| New hostile slot at X | +$08 | 2 | Integer Y after muzzle adjustment. This write leaves the previous +$07 fraction untouched. | `87:E6F1` |
| New hostile slot at X | +$1A | 2 | Signed X velocity in 8.8 units. Horizontal shots receive plus or minus 512, diagonals plus or minus 368. | `87:E711`, `87:E71C`, `87:E735`, `87:E740` |
| New hostile slot at X | +$1C | 2 | Positive upward speed 368 for both diagonal shots. No vertical speed word is written on the two horizontal paths in this emitter. | `87:E722`, `87:E746` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D50D` | `46 D5` | `80` | `80:D546` | `80:D50C` | Save previous position and dispatch the active enemy. |
| `80:F9A3` | `7F FB` | `80` | `80:FB7F` | `80:D55A` | Regular $58 gun. |
| `80:F9A5` | `84 FB` | `80` | `80:FB84` | `80:D55A` | Regular $59 platform. |
| `80:F9A7` | `89 FB` | `80` | `80:FB89` | `80:D55A` | Regular $5A primary or decorative column. |
| `80:FB80` | `47 E5 87` | encoded | `87:E547` | `80:FB7F` | Call the gun with D at its own regular slot. |
| `80:FB85` | `D4 E7 87` | encoded | `87:E7D4` | `80:FB84` | Call the platform at $87:E7D4. |
| `80:FB8A` | `09 EB 87` | encoded | `87:EB09` | `80:FB89` | Both column variants share the handler. |
| `87:E7F0` | `43 9B 84` | encoded | `84:9B43` | `87:E7EF` | Run the weapon receiver without a local death branch here. |
| `87:E7F4` | `8F 80 82` | encoded | `82:808F` | `87:E7F3` | Test extended visibility against the camera. |
| `87:E7FA` | `C2 EA` | `87` | `87:EAC2` | `87:E7F9` | Clear matching linked slots before releasing the platform. |
| `87:E7FD` | `87 83 82` | encoded | `82:8387` | `87:E7FC` | Rearm the original placement and release this slot. |
| `87:E801` | `13 E8` | `87` | `87:E813` | `87:E7D6` | Offset 0 initializes the platform. |
| `87:E803` | `4F E8` | `87` | `87:E84F` | `87:E7D6` | Offset 2 selects a target. |
| `87:E805` | `9E E8` | `87` | `87:E89E` | `87:E7D6` | Offset 4 rises. |
| `87:E807` | `0D E9` | `87` | `87:E90D` | `87:E7D6` | Offset 6 descends. |
| `87:E809` | `75 E9` | `87` | `87:E975` | `87:E7D6` | Offset 8 pauses for a shot. |
| `87:E80B` | `91 E9` | `87` | `87:E991` | `87:E7D6` | Offset $0A waits at the top. |
| `87:E80D` | `AB E9` | `87` | `87:E9AB` | `87:E7D6` | Offset $0C falls after head loss. |
| `87:E80F` | `C0 E9` | `87` | `87:E9C0` | `87:E7D6` | Offset $0E counts support. |
| `87:E811` | `F1 E9` | `87` | `87:E9F1` | `87:E7D6` | Offset $10 lifts the rider. |
| `87:E814` | `7D 82 82` | encoded | `82:827D` | `87:E813` | Common setup selects phase 2 and clears motion words. |
| `87:E830` | `07 8F 84` | encoded | `84:8F07` | `87:E82F` | Load selector 7. |
| `87:E849` | `41 EA` | `87` | `87:EA41` | `87:E848` | Request the gun. Failure can leave X16 on return. |
| `87:E84C` | `70 EA` | `87` | `87:EA70` | `87:E84B` | Request the primary column even when the gun request failed. |
| `87:E854` | `D0 D7 82` | encoded | `82:D7D0` | `87:E853` | Resolve solid contact before sampling player Y. |
| `87:E8A3` | `D0 D7 82` | encoded | `82:D7D0` | `87:E8A2` | Resolve solid contact. |
| `87:E8D1` | `15 EA` | `87` | `87:EA15` | `87:E8D0` | Latch phase and notify the gun. |
| `87:E8EA` | `5D 82 82` | encoded | `82:825D` | `87:E8E9` | Subtract signed upward velocity from the fixed-point position. This helper restores A16. |
| `87:E8FF` | `EA 8E 84` | encoded | `84:8EEA` | `87:E8FE` | Advance the platform sequence even on entry to upper wait. |
| `87:E909` | `0E C7 82` | encoded | `82:C70E` | `87:E908` | Transfer the integer displacement to the player. |
| `87:E912` | `D0 D7 82` | encoded | `82:D7D0` | `87:E911` | Resolve support. |
| `87:E940` | `15 EA` | `87` | `87:EA15` | `87:E93F` | Request the shot and preserve descent. |
| `87:E948` | `5D 82 82` | encoded | `82:825D` | `87:E947` | Move by the stored signed speed. |
| `87:E94C` | `BE 91 84` | encoded | `84:91BE` | `87:E94B` | Apply terrain correction at the updated position. |
| `87:E967` | `EA 8E 84` | encoded | `84:8EEA` | `87:E966` | Advance the sequence. |
| `87:E971` | `0E C7 82` | encoded | `82:C70E` | `87:E970` | Carry a supported player by integer displacement. |
| `87:E97A` | `D0 D7 82` | encoded | `82:D7D0` | `87:E979` | Resolve support while stationary. |
| `87:E996` | `D0 D7 82` | encoded | `82:D7D0` | `87:E995` | Refresh the support result. |
| `87:E9A7` | `EA 8E 84` | encoded | `84:8EEA` | `87:E9A6` | Tick the sequence while held. |
| `87:E9AC` | `E8 81 82` | encoded | `82:81E8` | `87:E9AB` | Apply the gravity byte and move. |
| `87:E9B0` | `BE 91 84` | encoded | `84:91BE` | `87:E9AF` | Resolve terrain. |
| `87:E9C5` | `D0 D7 82` | encoded | `82:D7D0` | `87:E9C4` | Resolve the player contact and set bit 0 only on the shallow upper branch. |
| `87:E9F6` | `D0 D7 82` | encoded | `82:D7D0` | `87:E9F5` | Probe for support but do not require it to keep moving. |
| `87:EA05` | `5D 82 82` | encoded | `82:825D` | `87:EA04` | Move upward even at equality. |
| `87:EA0F` | `0E C7 82` | encoded | `82:C70E` | `87:EA0E` | Carry by the actual displacement. |
| `87:EA44` | `21 83 82` | encoded | `82:8321` | `87:EA43` | Scan the 15 regular slots for a zero first word. |
| `87:EA73` | `21 83 82` | encoded | `82:8321` | `87:EA72` | Search the same regular pool. |
| `82:D7E0` | `0E 9C 84` | encoded | `84:9C0E` | `82:D7DF` | Return carry set for inclusive descriptor overlap and populate signed separation scratch. |
| `82:D858` | `2A 9F 84` | encoded | `84:9F2A` | `82:D857` | Invoke the shared response on that unseeded path. |
| `87:E551` | `43 9B 84` | encoded | `84:9B43` | `87:E550` | Apply the shared weapon receiver to the gun. |
| `87:E55D` | `AB A4 84` | encoded | `84:A4AB` | `87:E55C` | Run the common destruction effect on a lethal result. |
| `87:E58B` | `91 E5` | `87` | `87:E591` | `87:E549` | Gun step 0 initializes. |
| `87:E58D` | `C5 E5` | `87` | `87:E5C5` | `87:E549` | Gun step 2 follows the platform and polls the fire request. |
| `87:E58F` | `FA E5` | `87` | `87:E5FA` | `87:E549` | Gun step 4 waits for both completion conditions. |
| `87:E571` | `03 9B 84` | encoded | `84:9B03` | `87:E570` | Test contact against the player. |
| `87:E575` | `B4 80 82` | encoded | `82:80B4` | `87:E574` | Update gun visibility separately from the owner. |
| `87:E587` | `98 83 82` | encoded | `82:8398` | `87:E586` | Release the gun directly without rearming the placement. |
| `87:E592` | `7D 82 82` | encoded | `82:827D` | `87:E591` | Common initialization selects phase 2 and clears velocity. |
| `87:E5C1` | `07 8F 84` | encoded | `84:8F07` | `87:E5C0` | Load selector zero. |
| `87:E5DC` | `2A E6` | `87` | `87:E62A` | `87:E5DB` | Select the firing pose and try the hostile pair. The return has X16 even if the pool is full. |
| `87:E5DF` | `51 E7` | `87` | `87:E751` | `87:E5DE` | Attempt the separate effect pair. The helper narrows indexes before returning. |
| `87:E5F6` | `EA 8E 84` | encoded | `84:8EEA` | `87:E5F5` | Advance on the other platform phases. |
| `87:E614` | `07 8F 84` | encoded | `84:8F07` | `87:E613` | Nonzero mode loads selector 0. |
| `87:E61D` | `07 8F 84` | encoded | `84:8F07` | `87:E61C` | Restore selector 14 after the other gate mode. |
| `87:E624` | `EA 8E 84` | encoded | `84:8EEA` | `87:E623` | Neither condition can be skipped. Tick the sequence while waiting. |
| `87:E645` | `07 8F 84` | encoded | `84:8F07` | `87:E644` | Load selector 13 for diagonal fire. |
| `87:E64E` | `07 8F 84` | encoded | `84:8F07` | `87:E64D` | Load selector 2 for horizontal fire. |
| `87:E65F` | `58 83 82` | encoded | `82:8358` | `87:E65E` | Scan the eight hostile slots beginning at $1428 with stride $40. |
| `87:E757` | `D3 82 82` | encoded | `82:82D3` | `87:E756` | Scan the 31 small slots at $1928 with stride $20. |
| `87:EB13` | `43 9B 84` | encoded | `84:9B43` | `87:EB12` | Apply the weapon receiver to the primary shaft only. |
| `87:EB2F` | `8F 80 82` | encoded | `82:808F` | `87:EB2E` | Test the shaft against the extended display bounds. |
| `87:EB33` | `37 EB` | `87` | `87:EB37` | `87:EB0B` | Step 0 initializes either shaft. |
| `87:EB35` | `7E EB` | `87` | `87:EB7E` | `87:EB0B` | Step 2 follows the owner and may extend the shaft. |
| `87:EB38` | `7D 82 82` | encoded | `82:827D` | `87:EB37` | Common actor setup selects tracking phase 2. |
| `87:EB7A` | `07 8F 84` | encoded | `84:8F07` | `87:EB79` | Initialize selector 6. |
| `87:EB87` | `D0 D7 82` | encoded | `82:D7D0` | `87:EB86` | Resolve player contact before moving the primary shaft. |
| `87:EBAF` | `C6 EB` | `87` | `87:EBC6` | `87:EBAE` | Try once to create the lower shaft. |
| `87:EBB4` | `EA 8E 84` | encoded | `84:8EEA` | `87:EBB3` | Advance the shaft animation. |
| `87:EBC2` | `0E C7 82` | encoded | `82:C70E` | `87:EBC1` | Transfer the primary shaft displacement. |
| `87:EBC9` | `21 83 82` | encoded | `82:8321` | `87:EBC8` | The allocator normalizes both widths and returns A8/X16. |
| `87:E83A` | `C9 D4` | `86` | `86:D4C9` | `87:E839` | Immediate descriptor word stored at actor +$20. Platform with radii 17,6. |
| `87:E5B4` | `BA D4` | `86` | `86:D4BA` | `87:E5B3` | Immediate descriptor word stored at actor +$20. Gun with radii 14,11. |
| `87:EB4E` | `D3 D4` | `86` | `86:D4D3` | `87:EB4D` | Immediate descriptor word stored at actor +$20. Primary shaft with Y offset 24 and radii 15,105. |
| `87:E6F5` | `C4 D4` | `86` | `86:D4C4` | `87:E6F4` | Immediate descriptor word stored at actor +$20. Hostile contact descriptor with radii 5,5. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D500

Establish the ordinary enemy slot pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68        ; Start at $0E68.
80:D505  16   8   TCD               ; Select this slot as direct page.
80:D506  16   8   SEP #$30          ; Reset both widths to eight before each occupied slot.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Skip inactive entries.
80:D50C   8   8   JSR $D546         ; Save previous position and dispatch the active enemy.
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; The $40 stride and exclusive end $1228 give fifteen slots.
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505      ; Continue until the upper bound.
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D546

Save previous coordinates for linked movement.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Save previous integer X.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Save previous integer Y for gun, shaft and rider deltas.
80:D550  16   8   SEP #$20          ; The ordinary path enters this SEP with A16. An alternate call enters here with A8.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Remove the display high bit.
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A             ; Double the regular ID for the bank-local word table.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; IDs $58, $59 and $5A select three consecutive wrappers.
```

### 80:FB7F

Enter the gun.

```asm
; Source    M   X   Instruction       Interpretation
80:FB7F   8   8   JSL $87E547       ; Call the gun with D at its own regular slot.
80:FB83   8   8   RTS
```

### 80:FB84

Enter the placed platform.

```asm
; Source    M   X   Instruction       Interpretation
80:FB84   8   8   JSL $87E7D4       ; Call the platform at $87:E7D4.
80:FB88   8   8   RTS
```

### 80:FB89

Enter either column.

```asm
; Source    M   X   Instruction       Interpretation
80:FB89   8   8   JSL $87EB09       ; Both column variants share the handler.
80:FB8D   8   8   RTS
```

### 87:E7D4

Dispatch platform state, consume head loss and retire off camera.

```asm
; Source    M   X   Instruction       Interpretation
87:E7D4   8   8   LDX $01
87:E7D6   8   8   JSR ($E801,X)     ; Index nine words by the even phase offset.
87:E7D9   8   8   LDA $3B
87:E7DB   8   8   BEQ $87:E7EF      ; A zero gun-loss flag skips the falling override.
87:E7DD   8   8   LDA #$0C
87:E7DF   8   8   STA $01           ; Force phase $0C only after the selected phase has run.
87:E7E1   8   8   STZ $3B           ; Consume the pending loss.
87:E7E3   8   8   REP #$20
87:E7E5  16   8   STZ $1A           ; Zero horizontal speed.
87:E7E7  16   8   STZ $1C           ; Zero vertical speed before the first gravity update.
87:E7E9  16   8   SEP #$20
87:E7EB   8   8   LDA #$40
87:E7ED   8   8   STA $1E           ; Set gravity to 64 subpixels per call.
87:E7EF   8   8   JSL $849B43       ; Run the weapon receiver without a local death branch here.
87:E7F3   8   8   JSL $82808F       ; Test extended visibility against the camera.
87:E7F7   8   8   BCC $87:E800      ; Carry clear keeps the composite active.
87:E7F9   8   8   JSR $EAC2         ; Clear matching linked slots before releasing the platform.
87:E7FC   8   8   JSL $828387       ; Rearm the original placement and release this slot.
87:E800   8   8   RTL
```

### 87:E813

Initialize the platform and request both children.

```asm
; Source    M   X   Instruction       Interpretation
87:E813   8   8   JSL $82827D       ; Common setup selects phase 2 and clears motion words.
87:E817   8   8   LDA #$01
87:E819   8   8   STA $27           ; Set HP to 1.
87:E81B   8   8   STZ $28           ; Select response row zero.
87:E81D   8   8   STZ $3B           ; Clear gun-loss notification.
87:E81F   8   8   INC $30
87:E821   8   8   LDA #$04
87:E823   8   8   STA $12           ; Set display queue offset 4.
87:E825   8   8   LDA #$25
87:E827   8   8   STA $39           ; Begin a 37-count gate.
87:E829   8   8   LDA #$01
87:E82B   8   8   STA $1F           ; First target wait lasts one handler call.
87:E82D   8   8   LDA #$07
87:E82F   8   8   JSL $848F07       ; Load selector 7.
87:E833   8   8   STZ $2F
87:E835   8   8   STZ $03           ; Initially require gun marker bit 0.
87:E837   8   8   REP #$20
87:E839  16   8   LDA #$D4C9
87:E83C  16   8   STA $20           ; Install $86:D4C9 with radii 17 and 6.
87:E83E  16   8   LDA $08
87:E840  16   8   SEC
87:E841  16   8   SBC #$0090
87:E844  16   8   STA $3C           ; Save integer spawn Y minus 144 as the upper limit.
87:E846  16   8   SEP #$20
87:E848   8   8   JSR $EA41         ; Request the gun. Failure can leave X16 on return.
87:E84B   8   8   JSR $EA70         ; Request the primary column even when the gun request failed.
87:E84E   8   8   RTS
```

### 87:E84F

Test support, then choose a lower target when the player is level or below.

```asm
; Source    M   X   Instruction       Interpretation
87:E84F   8   8   LDA #$80
87:E851   8   8   STA $2C           ; Reset contact to $80.
87:E853   8   8   JSL $82D7D0       ; Resolve solid contact before sampling player Y.
87:E857   8   8   DEC $1F           ; Decrement the one- or 96-count wait.
87:E859   8   8   BNE $87:E89D      ; Return if the timer remains nonzero.
87:E85B   8   8   REP #$20
87:E85D  16   8   LDA $0BB0
87:E860  16   8   SEC
87:E861  16   8   SBC $08
87:E863  16   8   BCC $87:E879      ; A borrow means the player is above the platform.
87:E865  16   8   LDA #$FFE0
87:E868  16   8   STA $0000         ; Save -32 as a subtractive adjustment.
87:E86B  16   8   LDA #$FE80
87:E86E  16   8   STA $1C           ; Store downward speed -384 in upward-positive units.
87:E870  16   8   SEP #$20
87:E872   8   8   LDA #$06
87:E874   8   8   STA $01           ; Select descent.
87:E876   8   8   JMP $E88C         ; Join the target calculation.
```

### 87:E879

Select ascent or complete a common target.

```asm
; Source    M   X   Instruction       Interpretation
87:E879  16   8   REP #$20
87:E87B  16   8   LDA #$0048
87:E87E  16   8   STA $0000         ; An upper target subtracts 72 pixels.
87:E881  16   8   LDA #$0180
87:E884  16   8   STA $1C           ; Store upward speed +384 in 8.8 units.
87:E886  16   8   SEP #$20
87:E888   8   8   LDA #$04
87:E88A   8   8   STA $01           ; Select ascent.
87:E88C   8   8   REP #$20          ; The descending path joins with A8. REP makes the target arithmetic 16-bit.
87:E88E  16   8   LDA $0BB0
87:E891  16   8   SEC
87:E892  16   8   SBC $0000         ; Subtract either 72 or -32 from current player Y.
87:E895  16   8   STA $37           ; Latch the target rather than tracking each change of player Y.
87:E897  16   8   SEP #$20
87:E899   8   8   LDA #$60
87:E89B   8   8   STA $1F           ; Reload 96 for the next wait.
87:E89D   8   8   RTS
```

### 87:E89E

Test the firing gate before upward movement.

```asm
; Source    M   X   Instruction       Interpretation
87:E89E   8   8   LDA #$80
87:E8A0   8   8   STA $2C           ; Reset the support byte.
87:E8A2   8   8   JSL $82D7D0       ; Resolve solid contact.
87:E8A6   8   8   LDA $3B
87:E8A8   8   8   BNE $87:E8D6      ; Pending head loss suppresses the gate decrement.
87:E8AA   8   8   REP #$10
87:E8AC   8  16   DEC $39
87:E8AE   8  16   BNE $87:E8D6      ; Only the zero crossing reads the gun marker.
87:E8B0   8  16   LDX $33           ; Fetch the linked gun base with X16.
87:E8B2   8  16   LDA $03
87:E8B4   8  16   BNE $87:E8C0      ; Nonzero mode tests marker bit 1.
87:E8B6   8  16   LDA $000F,X
87:E8B9   8  16   AND #$01
87:E8BB   8  16   BNE $87:E8CE      ; A set marker bit 0 starts firing.
87:E8BD   8  16   JMP $E8C7         ; Otherwise retry after one motion call.
```

### 87:E8C0

Check the second marker bit or retry next time.

```asm
; Source    M   X   Instruction       Interpretation
87:E8C0   8  16   LDA $000F,X
87:E8C3   8  16   AND #$02
87:E8C5   8  16   BNE $87:E8CE      ; A set bit 1 starts firing.
87:E8C7   8  16   SEP #$10
87:E8C9   8   8   INC $39           ; Increment the exhausted counter to 1.
87:E8CB   8   8   JMP $E8D6         ; Continue the same upward motion call.
```

### 87:E8CE

Pause on an accepted ascending shot.

```asm
; Source    M   X   Instruction       Interpretation
87:E8CE   8  16   SEP #$10
87:E8D0   8   8   JSR $EA15         ; Latch phase and notify the gun.
87:E8D3   8   8   JMP $E902         ; Skip motion and sequence advance but keep the support test.
```

### 87:E8D6

Check the upper stop before moving.

```asm
; Source    M   X   Instruction       Interpretation
87:E8D6   8  16   SEP #$10          ; A pending head loss can enter with X8. The usual countdown path arrives with X16.
87:E8D8   8   8   REP #$20
87:E8DA  16   8   LDA $08
87:E8DC  16   8   CMP $3C
87:E8DE  16   8   BPL $87:E8E9      ; Nonnegative Y minus limit still moves, including equality.
87:E8E0  16   8   SEP #$20
87:E8E2   8   8   LDA #$0A
87:E8E4   8   8   STA $01           ; After crossing the limit, enter upper wait.
87:E8E6   8   8   JMP $E8FC         ; Continue to the sequence tick, skipping motion.
```

### 87:E8E9

Move upward and carry a supported player.

```asm
; Source    M   X   Instruction       Interpretation
87:E8E9  16   8   JSL $82825D       ; Subtract signed upward velocity from the fixed-point position. This helper restores A16.
87:E8ED  16   8   REP #$20
87:E8EF  16   8   LDA $08
87:E8F1  16   8   SEC
87:E8F2  16   8   SBC $37
87:E8F4  16   8   BPL $87:E8FC      ; Continue at equality. Only a strictly negative Y minus target returns to waiting.
87:E8F6  16   8   SEP #$20
87:E8F8   8   8   LDA #$02
87:E8FA   8   8   STA $01           ; Set phase 2.
87:E8FC   8   8   SEP #$20          ; Normalize A on the different target and limit paths.
87:E8FE   8   8   JSL $848EEA       ; Advance the platform sequence even on entry to upper wait.
87:E902   8   8   LDA $2C
87:E904   8   8   AND #$7F
87:E906   8   8   BEQ $87:E90C      ; Ignore bit 7, returning when there is no lower contact bit.
87:E908   8   8   JSL $82C70E       ; Transfer the integer displacement to the player.
87:E90C   8   8   RTS
```

### 87:E90D

Check the same gun gate while descending.

```asm
; Source    M   X   Instruction       Interpretation
87:E90D   8   8   LDA #$80
87:E90F   8   8   STA $2C           ; Seed contact with $80.
87:E911   8   8   JSL $82D7D0       ; Resolve support.
87:E915   8   8   LDA $3B
87:E917   8   8   BNE $87:E945      ; Skip the gun gate on pending loss.
87:E919   8   8   REP #$10
87:E91B   8  16   DEC $39
87:E91D   8  16   BNE $87:E945      ; A nonzero timer keeps moving.
87:E91F   8  16   LDX $33           ; Read the gun slot.
87:E921   8  16   LDA $03
87:E923   8  16   BNE $87:E92F      ; Alternate mode selects marker bit 1.
87:E925   8  16   LDA $000F,X
87:E928   8  16   AND #$01
87:E92A   8  16   BNE $87:E93D      ; Bit 0 starts firing in the initial mode.
87:E92C   8  16   JMP $E936         ; A missing marker retries next time.
```

### 87:E92F

Retry a missing diagonal marker.

```asm
; Source    M   X   Instruction       Interpretation
87:E92F   8  16   LDA $000F,X
87:E932   8  16   AND #$02
87:E934   8  16   BNE $87:E93D      ; A matching second bit accepts the request.
87:E936   8  16   SEP #$10
87:E938   8   8   INC $39           ; Restore one count when the gun is not ready.
87:E93A   8   8   JMP $E945         ; Fall through to descent work via the common jump.
```

### 87:E93D

Pause on a descending shot.

```asm
; Source    M   X   Instruction       Interpretation
87:E93D   8  16   SEP #$10
87:E93F   8   8   JSR $EA15         ; Request the shot and preserve descent.
87:E942   8   8   JMP $E96A         ; Skip movement but retain the rider transfer gate.
```

### 87:E945

Integrate downward motion before testing floor and target.

```asm
; Source    M   X   Instruction       Interpretation
87:E945   8  16   SEP #$10          ; Reset X width on both wide and narrow entries.
87:E947   8   8   JSL $82825D       ; Move by the stored signed speed.
87:E94B   8   8   JSL $8491BE       ; Apply terrain correction at the updated position.
87:E94F   8   8   LDA $2B
87:E951   8   8   AND #$04
87:E953   8   8   BNE $87:E95E      ; Floor bit 2 immediately ends descent.
87:E955   8   8   REP #$20
87:E957  16   8   LDA $37
87:E959  16   8   SEC
87:E95A  16   8   SBC $08
87:E95C  16   8   BPL $87:E964      ; Otherwise continue if target minus current integer Y is nonnegative.
87:E95E  16   8   SEP #$20
87:E960   8   8   LDA #$02
87:E962   8   8   STA $01           ; Select target waiting.
87:E964   8   8   SEP #$20
87:E966   8   8   JSL $848EEA       ; Advance the sequence.
87:E96A   8   8   LDA $2C
87:E96C   8   8   AND #$7F
87:E96E   8   8   BEQ $87:E90C      ; With no support return through the ascent RTS.
87:E970   8   8   JSL $82C70E       ; Carry a supported player by integer displacement.
87:E974   8   8   RTS
```

### 87:E975

Handshake after a sixteen-count pause.

```asm
; Source    M   X   Instruction       Interpretation
87:E975   8   8   LDA #$80
87:E977   8   8   STA $2C
87:E979   8   8   JSL $82D7D0       ; Resolve support while stationary.
87:E97D   8   8   DEC $3A           ; Decrement the fire wait.
87:E97F   8   8   BNE $87:E990      ; Do not resume while nonzero.
87:E981   8   8   LDA $02
87:E983   8   8   STA $01           ; Restore the saved platform phase.
87:E985   8   8   REP #$10
87:E987   8  16   LDX $33           ; Fetch the regular gun slot.
87:E989   8  16   LDA #$01
87:E98B   8  16   STA $003D,X       ; Set the completion latch in the gun.
87:E98E   8  16   SEP #$10
87:E990   8   8   RTS
```

### 87:E991

Wait at the top while supported.

```asm
; Source    M   X   Instruction       Interpretation
87:E991   8   8   LDA #$80
87:E993   8   8   STA $2C
87:E995   8   8   JSL $82D7D0       ; Refresh the support result.
87:E999   8   8   LDA $2C
87:E99B   8   8   AND #$7F          ; Discard the seeded high bit.
87:E99D   8   8   BNE $87:E9A6      ; With support, advance the pose and stay here.
87:E99F   8   8   LDA #$02
87:E9A1   8   8   STA $01           ; Otherwise select the next wait.
87:E9A3   8   8   JMP $E9AA         ; Skip the sequence tick on release.
```

### 87:E9A6

Continue the upper wait.

```asm
; Source    M   X   Instruction       Interpretation
87:E9A6   8   8   JSL $848EEA       ; Tick the sequence while held.
87:E9AA   8   8   RTS
```

### 87:E9AB

Apply gravity after gun loss.

```asm
; Source    M   X   Instruction       Interpretation
87:E9AB   8   8   JSL $8281E8       ; Apply the gravity byte and move.
87:E9AF   8   8   JSL $8491BE       ; Resolve terrain.
87:E9B3   8   8   LDA $2B
87:E9B5   8   8   AND #$04
87:E9B7   8   8   BEQ $87:E9BF      ; Keep falling unless floor bit 2 is set.
87:E9B9   8   8   LDA #$0E
87:E9BB   8   8   STA $01           ; Select grounded phase $0E.
87:E9BD   8   8   STZ $1F           ; Start with zero consecutive support calls.
87:E9BF   8   8   RTS
```

### 87:E9C0

Reset the recovery streak when unsupported.

```asm
; Source    M   X   Instruction       Interpretation
87:E9C0   8   8   LDA #$80
87:E9C2   8   8   STA $2C           ; Reset the result to $80 before every probe.
87:E9C4   8   8   JSL $82D7D0       ; Resolve the player contact and set bit 0 only on the shallow upper branch.
87:E9C8   8   8   LDA $2C
87:E9CA   8   8   AND #$7F
87:E9CC   8   8   BNE $87:E9D3      ; A nonzero low result permits one count.
87:E9CE   8   8   STZ $1F           ; Side separation, underside contact or no overlap clears the entire streak.
87:E9D0   8   8   JMP $E9F0         ; Skip the positive count path.
```

### 87:E9D3

Require ninety consecutive successful probes.

```asm
; Source    M   X   Instruction       Interpretation
87:E9D3   8   8   INC $1F           ; Increment the support count.
87:E9D5   8   8   LDA $1F
87:E9D7   8   8   CMP #$5A
87:E9D9   8   8   BNE $87:E9F0      ; Only equality with decimal 90 selects recovery.
87:E9DB   8   8   LDA #$10
87:E9DD   8   8   STA $01           ; Enter phase $10.
87:E9DF   8   8   REP #$20
87:E9E1  16   8   LDA #$0180
87:E9E4  16   8   STA $1C           ; Store +384 upward velocity.
87:E9E6  16   8   LDA $08
87:E9E8  16   8   SEC
87:E9E9  16   8   SBC #$00C8
87:E9EC  16   8   STA $37           ; Latch integer Y minus 200 as recovery target.
87:E9EE  16   8   SEP #$20
87:E9F0   8   8   RTS
```

### 87:E9F1

Lift until the integer position is strictly above the target.

```asm
; Source    M   X   Instruction       Interpretation
87:E9F1   8   8   LDA #$80
87:E9F3   8   8   STA $2C
87:E9F5   8   8   JSL $82D7D0       ; Probe for support but do not require it to keep moving.
87:E9F9   8   8   REP #$20
87:E9FB  16   8   LDA $08
87:E9FD  16   8   SEC
87:E9FE  16   8   SBC $37
87:EA00  16   8   BMI $87:EA12      ; Negative Y minus target skips movement. Phase $10 remains set.
87:EA02  16   8   SEP #$20
87:EA04   8   8   JSL $82825D       ; Move upward even at equality.
87:EA08   8   8   LDA $2C
87:EA0A   8   8   AND #$7F
87:EA0C   8   8   BEQ $87:EA12      ; Without support skip the carry routine.
87:EA0E   8   8   JSL $82C70E       ; Carry by the actual displacement.
87:EA12   8   8   SEP #$20          ; Both the early A16 path and moving A8 path restore A8.
87:EA14   8   8   RTS
```

### 87:EA15

Latch a gun request and choose the next marker.

```asm
; Source    M   X   Instruction       Interpretation
87:EA15   8   8   LDA #$25
87:EA17   8   8   STA $39           ; Reload the 37-count gate.
87:EA19   8   8   LDA #$10
87:EA1B   8   8   STA $3A           ; Pause for 16 updates.
87:EA1D   8   8   LDA $01
87:EA1F   8   8   STA $02           ; Save the current direction phase.
87:EA21   8   8   LDA #$08
87:EA23   8   8   STA $01           ; Switch to the firing pause.
87:EA25   8   8   REP #$10
87:EA27   8  16   LDX $33
87:EA29   8  16   LDA #$01
87:EA2B   8  16   STA $003C,X       ; Write request 1 to the linked gun.
87:EA2E   8  16   LDA $000F,X
87:EA31   8  16   CMP #$01
87:EA33   8  16   BEQ $87:EA3A      ; Only the exact marker value 1 selects mode 1 next time.
87:EA35   8  16   STZ $03           ; Otherwise restore mode zero.
87:EA37   8  16   JMP $EA3E         ; Exit with narrow indexes.
```

### 87:EA3A

Alternate the requested marker bit.

```asm
; Source    M   X   Instruction       Interpretation
87:EA3A   8  16   LDA #$01
87:EA3C   8  16   STA $03           ; Set mode 1 for marker bit 1.
87:EA3E   8  16   SEP #$10          ; Narrow indexes on both paths.
87:EA40   8   8   RTS
```

### 87:EA41

Try to create the regular gun.

```asm
; Source    M   X   Instruction       Interpretation
87:EA41   8   8   REP #$10
87:EA43   8  16   JSL $828321       ; Scan the 15 regular slots for a zero first word.
87:EA47   8  16   BNE $87:EA6F      ; Failure returns before writing the link and bypasses the final SEP.
87:EA49   8  16   STX $33           ; Retain the gun slot address.
87:EA4B   8  16   INC $0000,X       ; Activate it.
87:EA4E   8  16   LDA #$58
87:EA50   8  16   STA $000A,X       ; Set regular ID $58.
87:EA53   8  16   STZ $000B,X       ; Clear the parameter.
87:EA56   8  16   STZ $003C,X       ; Clear the pending shot request.
87:EA59   8  16   REP #$20
87:EA5B  16  16   LDA $08
87:EA5D  16  16   SEC
87:EA5E  16  16   SBC #$000E
87:EA61  16  16   STA $0008,X       ; Set integer Y to platform Y minus 14.
87:EA64  16  16   LDA $05
87:EA66  16  16   STA $0005,X       ; Copy integer X.
87:EA69  16  16   TDC
87:EA6A  16  16   STA $003A,X       ; Store owner D as a word in gun +$3A.
87:EA6D  16  16   SEP #$30
87:EA6F   8   8   RTS               ; Failure reaches this return with A8/X16, success with A8/X8.
```

### 87:EA70

Request the solid primary shaft independently.

```asm
; Source    M   X   Instruction       Interpretation
87:EA70   8   8   REP #$10          ; Both possible gun returns normalize to X16.
87:EA72   8  16   JSL $828321       ; Search the same regular pool.
87:EA76   8  16   BNE $87:EA9C      ; Failure skips the link write and restores widths.
87:EA78   8  16   STX $35           ; Save the primary shaft address.
87:EA7A   8  16   INC $0000,X       ; Activate the free slot.
87:EA7D   8  16   LDA #$5A
87:EA7F   8  16   STA $000A,X       ; Set regular ID $5A.
87:EA82   8  16   REP #$20
87:EA84  16  16   LDA $08
87:EA86  16  16   CLC
87:EA87  16  16   ADC #$0053
87:EA8A  16  16   STA $0008,X       ; Copy integer Y plus 83.
87:EA8D  16  16   LDA $05
87:EA8F  16  16   STA $0005,X       ; Copy integer X.
87:EA92  16  16   TDC
87:EA93  16  16   STA $003A,X       ; Store the platform address in child +$3A.
87:EA96  16  16   STZ $0036,X       ; Clear the extension latch and the following byte with a word store.
87:EA99  16  16   STZ $0035,X       ; Clear the decorative flag and latch together.
87:EA9C  16  16   SEP #$30          ; Restore A8/X8.
87:EA9E   8   8   RTS
```

### 87:EAC2

Clear recorded child slots on platform retirement.

```asm
; Source    M   X   Instruction       Interpretation
87:EAC2   8   8   REP #$30
87:EAC4  16  16   LDX $33           ; Load the gun link.
87:EAC6  16  16   SEP #$20
87:EAC8   8  16   LDA $000A,X
87:EACB   8  16   CMP #$58
87:EACD   8  16   BNE $87:EADA      ; Require ID $58 before clearing three words.
87:EACF   8  16   REP #$20
87:EAD1  16  16   STZ $0000,X       ; Clear activity and phase.
87:EAD4  16  16   STZ $0002,X       ; Clear state bytes 2 and 3.
87:EAD7  16  16   STZ $000E,X       ; Clear flags and marker.
87:EADA  16  16   LDX $35           ; Read the primary shaft address with X16. A may be 8 or 16 depending on the prior match. The following SEP normalizes A.
87:EADC  16  16   SEP #$20
87:EADE   8  16   LDA $000A,X
87:EAE1   8  16   CMP #$5A
87:EAE3   8  16   BNE $87:EAF0      ; Skip the clear unless its type is $5A.
87:EAE5   8  16   REP #$20
87:EAE7  16  16   STZ $0000,X       ; Clear primary activity.
87:EAEA  16  16   STZ $0002,X       ; Clear primary state bytes.
87:EAED  16  16   STZ $000E,X       ; Clear primary flags and marker.
87:EAF0  16  16   LDX $3E           ; Read the lower shaft link with X16. The primary match leaves A16 and the skipped clear leaves A8. The next SEP normalizes A.
87:EAF2  16  16   SEP #$20
87:EAF4   8  16   LDA $000A,X
87:EAF7   8  16   CMP #$5A
87:EAF9   8  16   BNE $87:EB06      ; Check type $5A. These tests do not compare owner pointers.
87:EAFB   8  16   REP #$20
87:EAFD  16  16   STZ $0000,X       ; Clear lower shaft activity.
87:EB00  16  16   STZ $0002,X       ; Clear lower shaft state bytes.
87:EB03  16  16   STZ $000E,X       ; Clear lower shaft flags and marker.
87:EB06  16  16   SEP #$30          ; Restore both widths on every exit.
87:EB08   8   8   RTS
```

### 82:D7D0

Require a live player and a genuine overlap.

```asm
; Source    M   X   Instruction       Interpretation
82:D7D0   8   8   PHP               ; Save caller widths before using A8/X16.
82:D7D1   8   8   SEP #$20
82:D7D3   8   8   REP #$10
82:D7D5   8  16   LDA $0BCF
82:D7D8   8  16   AND #$7F
82:D7DA   8  16   BEQ $82:D7E5      ; Health low seven bits zero bypasses contact.
82:D7DC   8  16   LDX #$0BA8        ; Pass player slot $0BA8 in X.
82:D7DF   8  16   JSL $849C0E       ; Return carry set for inclusive descriptor overlap and populate signed separation scratch.
82:D7E3   8  16   BCS $82:D7E7      ; Only a successful overlap proceeds to separation.
82:D7E5   8  16   PLP               ; Restore status on the ignored path.
```

### 82:D7E6

Return from the early overlap exit.

```asm
; Source    M   X   Instruction       Interpretation
82:D7E6   8   8   RTL               ; The platform and shaft here use an A8/X8 caller.
```

### 82:D7E7

Classify deep vertical overlap as horizontal separation.

```asm
; Source    M   X   Instruction       Interpretation
82:D7E7   8  16   REP #$20
82:D7E9  16  16   LDA $0BAD
82:D7EC  16  16   SEC
82:D7ED  16  16   SBC $0BCA         ; Compute player integer X minus its saved X.
82:D7F0  16  16   STA $0008         ; Keep this delta in scratch.
82:D7F3  16  16   LDA $0006
82:D7F6  16  16   CMP #$0008        ; Compare inclusive Y depth against 8.
82:D7F9  16  16   BCC $82:D823      ; Only depths below 8 use vertical separation.
82:D7FB  16  16   LDX #$0002        ; Start with horizontal player flag 2.
82:D7FE  16  16   LDA $0004
82:D801  16  16   CMP #$0008
82:D804  16  16   BCC $82:D809      ; Cap inclusive X depth at 7 before subtracting one.
82:D806  16  16   LDA #$0007
82:D809  16  16   DEC A
82:D80A  16  16   LDY $0000
82:D80D  16  16   BPL $82:D816      ; A negative signed X overlap selects the opposite correction.
82:D80F  16  16   LDX #$0001        ; Select player flag 1.
82:D812  16  16   EOR #$FFFF
82:D815  16  16   INC A
82:D816  16  16   CLC
82:D817  16  16   ADC $0BAD
82:D81A  16  16   STA $0BAD         ; Write the bounded horizontal correction to player X.
82:D81D  16  16   TXA
82:D81E  16  16   TSB $0BD4         ; Set a player flag, leaving the platform support byte unchanged.
82:D821  16  16   BRA $82:D873      ; Exit without executing the support write at $82:D82E.
```

### 82:D823

Mark only the shallow upper contact.

```asm
; Source    M   X   Instruction       Interpretation
82:D823  16  16   LDX #$0008        ; Start with underside flag 8.
82:D826  16  16   LDY $0002         ; Read signed inclusive Y overlap.
82:D829  16  16   BPL $82:D845      ; A nonnegative value selects the underside response.
82:D82B  16  16   LDA #$0001
82:D82E  16  16   TSB $2C           ; This is the sole support write. With D at the platform it transforms $80 to $81. The word mask is $0001.
82:D830  16  16   LDX #$0004        ; Select player flag 4.
82:D833  16  16   LDA $0006
82:D836  16  16   CMP #$0004
82:D839  16  16   BCC $82:D83E      ; Cap inclusive depth at 3.
82:D83B  16  16   LDA #$0003
82:D83E  16  16   DEC A             ; Subtract one before negation. Depths 1, 2, 3 through 7 yield 0, -1, -2 pixels respectively.
82:D83F  16  16   EOR #$FFFF
82:D842  16  16   INC A
82:D843  16  16   BRA $82:D868      ; Join the player Y correction.
```

### 82:D845

Handle underside contact and merge vertical player flags.

```asm
; Source    M   X   Instruction       Interpretation
82:D845  16  16   SEP #$20
82:D847   8  16   LDA $2C
82:D849   8  16   BMI $82:D85B      ; The platform and shaft seed bit 7 and therefore bypass the special response.
82:D84B   8  16   LDA $0BD3
82:D84E   8  16   BIT #$04
82:D850   8  16   BEQ $82:D85B      ; With bit 7 clear this second condition can also skip it.
82:D852   8  16   LDA #$7F
82:D854   8  16   STA $0BCE         ; Write the special response byte only on that alternative path.
82:D857   8  16   JSL $849F2A       ; Invoke the shared response on that unseeded path.
82:D85B   8  16   REP #$20          ; Resume 16-bit correction arithmetic.
82:D85D  16  16   LDA $0006
82:D860  16  16   CMP #$0004
82:D863  16  16   BCC $82:D868      ; Cap underside pushes at 3 pixels.
82:D865  16  16   LDA #$0003
82:D868  16  16   CLC
82:D869  16  16   ADC $0BB0
82:D86C  16  16   STA $0BB0         ; Apply either signed vertical correction to player Y.
82:D86F  16  16   TXA
82:D870  16  16   TSB $0BD4         ; Merge flag 4 or 8 into the player without separately setting platform support.
82:D873  16  16   PLP               ; Restore the original A and index widths.
```

### 82:D874

Finish player separation.

```asm
; Source    M   X   Instruction       Interpretation
82:D874   8   8   RTL               ; Return with the saved caller status.
```

### 84:9C0E

Require an actor contact descriptor.

```asm
; Source    M   X   Instruction       Interpretation
84:9C0E   8  16   PHY
84:9C0F   8  16   LDY $20           ; Read the actor descriptor pointer in the current direct page.
84:9C11   8  16   BNE $84:9C16      ; Continue only if it is nonzero.
84:9C13   8  16   PLY
84:9C14   8  16   CLC               ; A missing actor descriptor returns carry clear.
84:9C15   8  16   RTL
```

### 84:9C16

Require a player contact descriptor.

```asm
; Source    M   X   Instruction       Interpretation
84:9C16   8  16   LDY $0020,X       ; X still holds $0BA8 on this path.
84:9C19   8  16   BNE $84:9C1E      ; A nonzero player descriptor permits the overlap calculation.
84:9C1B   8  16   PLY
84:9C1C   8  16   CLC               ; A missing player descriptor also returns carry clear.
84:9C1D   8  16   RTL
```

### 84:9C1E

Assemble integer centers and sum descriptor radii.

```asm
; Source    M   X   Instruction       Interpretation
84:9C1E   8  16   REP #$20
84:9C20  16  16   PHX
84:9C21  16  16   LDA $0005,X
84:9C24  16  16   STA $0004         ; Copy player integer X to absolute scratch.
84:9C27  16  16   LDA $0008,X
84:9C2A  16  16   STA $0006         ; Copy player integer Y.
84:9C2D  16  16   LDA $05
84:9C2F  16  16   STA $000C         ; Copy actor integer X.
84:9C32  16  16   LDA $08
84:9C34  16  16   STA $000E         ; Copy actor integer Y.
84:9C37  16  16   SEP #$20
84:9C39   8  16   LDA $0011,X
84:9C3C   8  16   STA $0008         ; Save player flags.
84:9C3F   8  16   LDA $11
84:9C41   8  16   STA $0009         ; Save actor flags.
84:9C44   8  16   LDY $0020,X       ; Y becomes the player descriptor address.
84:9C47   8  16   LDX $20           ; X becomes the actor descriptor address.
84:9C49   8  16   PHD
84:9C4A   8  16   PEA $0000
84:9C4D   8  16   PLD               ; Temporarily set D to zero. The following scratch offsets are no longer actor fields.
84:9C4E   8  16   LDA $0002,X
84:9C51   8  16   CLC
84:9C52   8  16   ADC $0002,Y
84:9C55   8  16   STA $00           ; Store the byte sum of both X radii.
84:9C57   8  16   STZ $01           ; Zero the high byte.
84:9C59   8  16   LDA $0003,X
84:9C5C   8  16   CLC
84:9C5D   8  16   ADC $0003,Y
84:9C60   8  16   STA $02           ; Store the byte sum of both Y radii.
84:9C62   8  16   STZ $03           ; Zero the high byte.
```

### 84:9C64

Test horizontal overlap inclusively.

```asm
; Source    M   X   Instruction       Interpretation
84:9C64   8  16   REP #$21          ; Select word arithmetic with carry clear.
84:9C66  16  16   LDA $0000,Y
84:9C69  16  16   AND #$00FF
84:9C6C  16  16   BIT #$0080
84:9C6F  16  16   BEQ $84:9C74      ; Sign-extend the player horizontal center offset.
84:9C71  16  16   ORA #$FF00
84:9C74  16  16   BIT $07
84:9C76  16  16   BVC $84:9C7C      ; Mirror that offset when player flag bit 6 is set.
84:9C78  16  16   EOR #$FFFF
84:9C7B  16  16   INC A
84:9C7C  16  16   STA $0A           ; Save the signed offset.
84:9C7E  16  16   STZ $10           ; Clear the side indicator.
84:9C80  16  16   LDA $0000,X
84:9C83  16  16   AND #$00FF
84:9C86  16  16   BIT #$0080
84:9C89  16  16   BEQ $84:9C8E      ; Sign-extend the actor offset.
84:9C8B  16  16   ORA #$FF00
84:9C8E  16  16   BIT $08
84:9C90  16  16   BVC $84:9C96      ; Reflect it using the actor flag if needed.
84:9C92  16  16   EOR #$FFFF
84:9C95  16  16   INC A
84:9C96  16  16   ADC $0C
84:9C98  16  16   SEC
84:9C99  16  16   SBC $04
84:9C9B  16  16   SEC
84:9C9C  16  16   SBC $0A           ; Finish actor center minus player center.
84:9C9E  16  16   BPL $84:9CA6      ; Skip the negative-distance correction for a nonnegative difference.
84:9CA0  16  16   DEC $10           ; Record the sign before taking the magnitude.
84:9CA2  16  16   EOR #$FFFF
84:9CA5  16  16   INC A
84:9CA6  16  16   STA $04
84:9CA8  16  16   LDA $00
84:9CAA  16  16   SEC
84:9CAB  16  16   SBC $04           ; Carry is set for center distance no larger than the summed radii.
84:9CAD  16  16   INC A
84:9CAE  16  16   STA $04           ; Store inclusive X depth, equal to sum minus distance plus one.
84:9CB0  16  16   BIT $0F
84:9CB2  16  16   BMI $84:9CB8      ; Keep the depth positive if the actor is left of the player. Otherwise negate it.
84:9CB4  16  16   EOR #$FFFF
84:9CB7  16  16   INC A
84:9CB8  16  16   STA $00           ; Store signed X separation.
84:9CBA  16  16   BCC $84:9D01      ; Reject a horizontal miss before testing Y.
```

### 84:9CBC

Derive signed vertical depth and return overlap carry.

```asm
; Source    M   X   Instruction       Interpretation
84:9CBC  16  16   LDA $0001,Y
84:9CBF  16  16   AND #$00FF
84:9CC2  16  16   BIT #$0080
84:9CC5  16  16   BEQ $84:9CCA      ; Sign-extend the player Y center offset.
84:9CC7  16  16   ORA #$FF00
84:9CCA  16  16   STA $0A           ; Save the offset.
84:9CCC  16  16   STZ $10           ; Clear the vertical sign indicator.
84:9CCE  16  16   LDA $0001,X
84:9CD1  16  16   AND #$00FF
84:9CD4  16  16   BIT #$0080
84:9CD7  16  16   BEQ $84:9CDC      ; Sign-extend the actor Y center offset.
84:9CD9  16  16   ORA #$FF00
84:9CDC  16  16   CLC
84:9CDD  16  16   ADC $0E
84:9CDF  16  16   SEC
84:9CE0  16  16   SBC $06
84:9CE2  16  16   SEC
84:9CE3  16  16   SBC $0A           ; Finish actor Y center minus player Y center.
84:9CE5  16  16   BPL $84:9CED      ; A nonnegative difference means the player is at or above the actor center.
84:9CE7  16  16   DEC $10           ; A negative difference stores $FFFF in the sign scratch.
84:9CE9  16  16   EOR #$FFFF
84:9CEC  16  16   INC A
84:9CED  16  16   STA $06
84:9CEF  16  16   LDA $02
84:9CF1  16  16   SEC
84:9CF2  16  16   SBC $06           ; Subtract absolute center distance from summed radii. Carry denotes overlap including equality.
84:9CF4  16  16   INC A
84:9CF5  16  16   STA $06           ; Store the inclusive depth after adding one.
84:9CF7  16  16   BIT $0F           ; BIT at $0F reads the sign from bit 7 of byte $10.
84:9CF9  16  16   BMI $84:9CFF      ; When the actor is above the player, keep the depth positive. Otherwise negate it.
84:9CFB  16  16   EOR #$FFFF
84:9CFE  16  16   INC A
84:9CFF  16  16   STA $02           ; Store signed Y overlap. Only overlaps are consumed by the caller.
84:9D01  16  16   SEP #$20
84:9D03   8  16   PLD               ; Restore the original slot direct page.
84:9D04   8  16   PLX
84:9D05   8  16   PLY
84:9D06   8  16   RTL               ; Return with comparison carry unchanged.
```

### 82:C70E

Carry by actual integer displacement.

```asm
; Source    M   X   Instruction       Interpretation
82:C70E   8   8   PHP
82:C70F   8   8   REP #$20
82:C711  16   8   LDA $05
82:C713  16   8   SEC
82:C714  16   8   SBC $22           ; Subtract the saved actor X.
82:C716  16   8   CLC
82:C717  16   8   ADC $0BAD
82:C71A  16   8   STA $0BAD         ; Add that delta to the player integer X.
82:C71D  16   8   LDA $08
82:C71F  16   8   SEC
82:C720  16   8   SBC $24           ; Subtract the saved actor Y.
82:C722  16   8   CLC
82:C723  16   8   ADC $0BB0
82:C726  16   8   STA $0BB0         ; Add the integer Y delta to the player. No fractional byte is copied.
82:C729  16   8   SEP #$20
82:C72B   8   8   PLP               ; Restore the caller status.
```

### 82:C72C

Return after carrying.

```asm
; Source    M   X   Instruction       Interpretation
82:C72C   8   8   RTL               ; The platform and primary shaft invoke the routine with A8/X8.
```

### 82:8321

Select a free regular slot for a linked part.

```asm
; Source    M   X   Instruction       Interpretation
82:8321   8  16   REP #$30          ; Normalize to word accumulator and indexes. Either caller width is accepted.
82:8323  16  16   LDX #$0E68        ; Start at $0E68.
82:8326  16  16   LDA $0000,X
82:8329  16  16   BEQ $82:833B      ; A zero word takes the success return.
82:832B  16  16   TXA
82:832C  16  16   CLC
82:832D  16  16   ADC #$0040        ; Advance one 64-byte slot.
82:8330  16  16   TAX
82:8331  16  16   CPX #$1228
82:8334  16  16   BCC $82:8326      ; Repeat below $1228.
82:8336  16  16   SEP #$20
82:8338   8  16   LDA #$01          ; Exhaustion returns 1 with Z clear.
82:833A   8  16   RTL
```

### 82:833B

Return a free slot.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z together. A is eight bits and X remains a 16-bit address.
82:833D   8  16   RTL
```

### 82:808F

Check the extended camera rectangle.

```asm
; Source    M   X   Instruction       Interpretation
82:808F   8   8   REP #$20
82:8091  16   8   SEC
82:8092  16   8   LDA $05           ; Test integer X relative to camera left with bias 96.
82:8094  16   8   SBC $1E4D
82:8097  16   8   CLC
82:8098  16   8   ADC #$0060
82:809B  16   8   CMP #$01C0
82:809E  16   8   BCS $82:80AF      ; A result at least 448 exits with carry set.
82:80A0  16   8   SEC
82:80A1  16   8   LDA $08
82:80A3  16   8   SBC $1E50         ; Test integer Y relative to camera top with bias 80.
82:80A6  16   8   CLC
82:80A7  16   8   ADC #$0050
82:80AA  16   8   CMP #$0180
82:80AD  16   8   BCC $82:80D9      ; Values below 384 enter the display branch. In room coordinates the retained rectangle is X -96 through 351 and Y -80 through 303.
82:80AF  16   8   SEP #$20
82:80B1   8   8   STZ $0E           ; Clear visibility without losing the rejection carry.
82:80B3   8   8   RTL
```

### 82:8387

Rearm the platform placement on camera exit.

```asm
; Source    M   X   Instruction       Interpretation
82:8387   8   8   SEP #$20
82:8389   8   8   REP #$10
82:838B   8  16   LDX $0C           ; Load the placement record pointer.
82:838D   8  16   BEQ $82:8398      ; A zero pointer skips the rearm write.
82:838F   8  16   PHB
82:8390   8  16   LDA #$7E
82:8392   8  16   PHA
82:8393   8  16   PLB               ; Select bank $7E.
82:8394   8  16   STZ $0000,X       ; Clear the placement claim byte.
82:8397   8  16   PLB               ; Restore the previous data bank.
82:8398   8  16   REP #$20          ; A direct gun release enters here with eight-bit indexes and skips the placement write.
82:839A  16  16   STZ $00           ; Clear activity and phase.
82:839C  16  16   STZ $02           ; Clear the next state word.
82:839E  16  16   STZ $0E           ; Clear flags and marker.
82:83A0  16  16   SEP #$20          ; Restore byte accumulator mode.
82:83A2   8  16   RTL
```

### 87:E547

Dispatch the linked gun before damage.

```asm
; Source    M   X   Instruction       Interpretation
87:E547   8   8   LDX $01
87:E549   8   8   JSR ($E58B,X)     ; Select the gun phase by even byte offset.
87:E54C   8   8   LDA $27           ; The tracking path may return X16. This health test only reads A8.
87:E54E   8   8   BEQ $87:E574      ; Zero health skips weapon and player contact processing.
87:E550   8   8   JSL $849B43       ; Apply the shared weapon receiver to the gun.
87:E554   8   8   BEQ $87:E56A      ; A zero result restores the saved flags.
87:E556   8   8   LDA $27
87:E558   8   8   AND #$7F
87:E55A   8   8   BNE $87:E562      ; A nonzero low-seven health result keeps the gun alive.
87:E55C   8   8   JSL $84A4AB       ; Run the common destruction effect on a lethal result.
87:E560   8   8   BRA $87:E57B      ; Then notify the platform.
```

### 87:E562

Handle a surviving weapon hit.

```asm
; Source    M   X   Instruction       Interpretation
87:E562   8   8   LDA #$F1
87:E564   8   8   AND $11
87:E566   8   8   STA $11           ; Clear bits 1 through 3 while preserving the other flags.
87:E568   8   8   BRA $87:E570      ; Continue to player contact.
```

### 87:E56A

Restore gun flags and process contact.

```asm
; Source    M   X   Instruction       Interpretation
87:E56A   8   8   LDA $33
87:E56C   8   8   ORA $11
87:E56E   8   8   STA $11           ; Merge the originally saved low flag bits.
87:E570   8   8   JSL $849B03       ; Test contact against the player.
87:E574   8   8   JSL $8280B4       ; Update gun visibility separately from the owner.
87:E578   8   8   JMP $E58A         ; Return without reporting death.
```

### 87:E57B

Notify the platform and release the gun.

```asm
; Source    M   X   Instruction       Interpretation
87:E57B   8   8   REP #$10
87:E57D   8  16   LDX $3A           ; Read the owner address with 16-bit X.
87:E57F   8  16   LDA #$01
87:E581   8  16   STA $003B,X       ; Set platform +$3B to 1. The platform will consume it after running its own state.
87:E584   8  16   SEP #$10
87:E586   8   8   JSL $828398       ; Release the gun directly without rearming the placement.
87:E58A   8   8   RTL               ; Return to the gun wrapper.
```

### 87:E591

Initialize the gun as a regular enemy.

```asm
; Source    M   X   Instruction       Interpretation
87:E591   8   8   JSL $82827D       ; Common initialization selects phase 2 and clears velocity.
87:E595   8   8   LDA $11
87:E597   8   8   AND #$0E
87:E599   8   8   STA $33           ; Retain flag mask $0E for later restoration.
87:E59B   8   8   LDA #$04
87:E59D   8   8   STA $27           ; Assign 4 HP.
87:E59F   8   8   LDA #$01
87:E5A1   8   8   STA $28           ; Select weapon response row 1.
87:E5A3   8   8   LDA #$03
87:E5A5   8   8   STA $26           ; Contact damage is 3.
87:E5A7   8   8   LDA #$04
87:E5A9   8   8   STA $12           ; Set display offset 4.
87:E5AB   8   8   LDA #$50
87:E5AD   8   8   STA $35           ; Initialize the local byte to $50.
87:E5AF   8   8   STZ $3D           ; Clear the platform completion latch.
87:E5B1   8   8   REP #$20
87:E5B3  16   8   LDA #$D4BA
87:E5B6  16   8   STA $20           ; Install the $86:D4BA descriptor with radii 14 and 11.
87:E5B8  16   8   SEP #$20
87:E5BA   8   8   LDA #$01
87:E5BC   8   8   STA $34           ; Set the local byte at +$34 to 1.
87:E5BE   8   8   LDA #$00
87:E5C0   8   8   JSL $848F07       ; Load selector zero.
87:E5C4   8   8   RTS
```

### 87:E5C5

Follow integer Y and consume a request.

```asm
; Source    M   X   Instruction       Interpretation
87:E5C5   8   8   REP #$30
87:E5C7  16  16   LDX $3A           ; Load the platform slot address.
87:E5C9  16  16   LDA $0008,X
87:E5CC  16  16   SEC
87:E5CD  16  16   SBC $0024,X       ; Subtract previous owner Y from current integer owner Y.
87:E5D0  16  16   CLC
87:E5D1  16  16   ADC $08
87:E5D3  16  16   STA $08           ; Add the signed difference to the gun Y, retaining its own fraction.
87:E5D5  16  16   SEP #$30
87:E5D7   8   8   LDA $3C
87:E5D9   8   8   BEQ $87:E5E6      ; Without a request follow the owner phase gate.
87:E5DB   8   8   JSR $E62A         ; Select the firing pose and try the hostile pair. The return has X16 even if the pool is full.
```

### 87:E5DE

Emit smoke independently of the hostile result.

```asm
; Source    M   X   Instruction       Interpretation
87:E5DE   8  16   JSR $E751         ; Attempt the separate effect pair. The helper narrows indexes before returning.
87:E5E1   8  16   STZ $3C           ; Clear the request even if either pool was full.
87:E5E3   8  16   JMP $E5F9         ; Skip ordinary pose advancement.
```

### 87:E5E6

Suppress idle advancement in two platform phases.

```asm
; Source    M   X   Instruction       Interpretation
87:E5E6   8   8   REP #$10
87:E5E8   8  16   LDX $3A           ; Read the platform with X16.
87:E5EA   8  16   LDA $0001,X
87:E5ED   8  16   CMP #$02
87:E5EF   8  16   BEQ $87:E5F9      ; Platform 2 waits without advancing the gun.
87:E5F1   8  16   CMP #$0A
87:E5F3   8  16   BEQ $87:E5F9      ; Phase $0A also suppresses the tick.
87:E5F5   8  16   JSL $848EEA       ; Advance on the other platform phases.
87:E5F9   8  16   RTS               ; On the no-request path X can remain wide. The smoke path arrives with X8.
```

### 87:E5FA

Wait for the firing marker and owner release.

```asm
; Source    M   X   Instruction       Interpretation
87:E5FA   8   8   LDA $0F
87:E5FC   8   8   BPL $87:E623      ; A nonnegative marker continues advancement regardless of the owner latch.
87:E5FE   8   8   LDA $3D
87:E600   8   8   BEQ $87:E623      ; A negative marker alone is insufficient while completion is zero.
87:E602   8   8   LDA $02
87:E604   8   8   STA $01           ; Restore saved gun phase.
87:E606   8   8   STZ $3D           ; Consume the platform completion signal.
87:E608   8   8   REP #$10
87:E60A   8  16   LDX $3A           ; Load the owner with wide indexes.
87:E60C   8  16   LDA $0003,X
87:E60F   8  16   BEQ $87:E61A      ; Mode zero selects the alternate pose.
87:E611   8  16   LDA #$00
87:E613   8  16   JSL $848F07       ; Nonzero mode loads selector 0.
87:E617   8  16   JMP $E627         ; Return through index restoration.
```

### 87:E61A

Resume the alternate pose.

```asm
; Source    M   X   Instruction       Interpretation
87:E61A   8  16   LDA #$0E
87:E61C   8  16   JSL $848F07       ; Restore selector 14 after the other gate mode.
87:E620   8  16   JMP $E627         ; Return through the common width fix.
```

### 87:E623

Advance a still-waiting firing sequence.

```asm
; Source    M   X   Instruction       Interpretation
87:E623   8   8   JSL $848EEA       ; Neither condition can be skipped. Tick the sequence while waiting.
87:E627   8   8   SEP #$10          ; Completed branches arrive here with X16. Restore byte indexes on all paths.
87:E629   8   8   RTS
```

### 87:E62A

Capture the actual marker before changing the firing pose.

```asm
; Source    M   X   Instruction       Interpretation
87:E62A   8   8   LDA #$50
87:E62C   8   8   STA $35           ; Reload the local $50 byte.
87:E62E   8   8   LDA #$10
87:E630   8   8   STA $39           ; Store a local 16-count byte.
87:E632   8   8   LDA $01
87:E634   8   8   STA $02           ; Save the gun phase before firing.
87:E636   8   8   LDA #$04
87:E638   8   8   STA $01           ; Select gun step 4.
87:E63A   8   8   LDA $0F
87:E63C   8   8   STA $3E           ; Save the marker for both hostile and smoke allocation.
87:E63E   8   8   CMP #$01
87:E640   8   8   BEQ $87:E64B      ; Exact value 1 means horizontal. Every other accepted value takes the diagonal branch.
87:E642   8   8   LDA #$0D
87:E644   8   8   JSL $848F07       ; Load selector 13 for diagonal fire.
87:E648   8   8   JMP $E651         ; Join the pair loop.
```

### 87:E64B

Set up a two-shot descending loop.

```asm
; Source    M   X   Instruction       Interpretation
87:E64B   8   8   LDA #$02
87:E64D   8   8   JSL $848F07       ; Load selector 2 for horizontal fire.
87:E651   8   8   LDA #$02
87:E653   8   8   STA $38           ; Set remaining shots to 2 on both pose paths.
87:E655   8   8   LDA $38           ; Load the remaining byte. The first pass has X8 and the retry has X16. The count test is independent of index width.
87:E657   8   8   BNE $87:E65C      ; A nonzero count enters the hostile allocator.
87:E659   8   8   JMP $E750         ; Count zero returns without another attempt.
```

### 87:E65C

Request one hostile slot.

```asm
; Source    M   X   Instruction       Interpretation
87:E65C   8   8   REP #$10          ; Force X16 even on the first attempt.
87:E65E   8  16   JSL $828358       ; Scan the eight hostile slots beginning at $1428 with stride $40.
87:E662   8  16   BEQ $87:E667      ; Z set means the candidate in X is free.
87:E664   8  16   JMP $E750         ; On failure stop the pair without canceling smoke.
```

### 87:E667

Claim the slot and choose horizontal type.

```asm
; Source    M   X   Instruction       Interpretation
87:E667   8  16   INC $0000,X       ; Activate the hostile slot.
87:E66A   8  16   LDA $3E
87:E66C   8  16   CMP #$01
87:E66E   8  16   BNE $87:E678      ; Anything except exact marker 1 selects diagonal.
87:E670   8  16   LDA #$13
87:E672   8  16   STA $000A,X       ; Store hostile type $13.
87:E675   8  16   JMP $E67D         ; Join common settings.
```

### 87:E678

Initialize projectile attributes and the left horizontal origin.

```asm
; Source    M   X   Instruction       Interpretation
87:E678   8  16   LDA #$27
87:E67A   8  16   STA $000A,X       ; Store hostile type $27 for the diagonal case.
87:E67D   8  16   LDA $18
87:E67F   8  16   STA $0018,X       ; Copy the gun attribute byte.
87:E682   8  16   LDA $33
87:E684   8  16   ORA $11
87:E686   8  16   STA $0011,X       ; Combine saved and live gun flags.
87:E689   8  16   LDA $16
87:E68B   8  16   STA $0016,X       ; Copy the sequence set.
87:E68E   8  16   LDA #$05
87:E690   8  16   STA $000B,X       ; Store selector 5 in the subtype byte.
87:E693   8  16   LDA $38
87:E695   8  16   CMP #$02
87:E697   8  16   BNE $87:E6BE      ; Count 2 is the first shot. Count 1 selects the right one.
87:E699   8  16   LDA $3E
87:E69B   8  16   CMP #$01
87:E69D   8  16   BNE $87:E6AD      ; Nonhorizontal first shots use the diagonal offset.
87:E69F   8  16   REP #$20
87:E6A1  16  16   LDA #$FFF0
87:E6A4  16  16   STA $0000         ; First horizontal X offset is -16.
87:E6A7  16  16   STZ $0002         ; Clear the Y offset word.
87:E6AA  16  16   JMP $E6E2         ; Join the coordinate writes.
```

### 87:E6AD

Use the left diagonal muzzle.

```asm
; Source    M   X   Instruction       Interpretation
87:E6AD   8  16   REP #$20
87:E6AF  16  16   LDA #$FFF8
87:E6B2  16  16   STA $0000         ; Set X offset -8.
87:E6B5  16  16   LDA #$FFF8
87:E6B8  16  16   STA $0002         ; Set Y offset -8.
87:E6BB  16  16   JMP $E6E2         ; Join the common origin calculation.
```

### 87:E6BE

Select the right horizontal muzzle.

```asm
; Source    M   X   Instruction       Interpretation
87:E6BE   8  16   SEP #$20
87:E6C0   8  16   LDA $3E
87:E6C2   8  16   CMP #$01
87:E6C4   8  16   BNE $87:E6D4      ; A nonhorizontal second shot uses the alternate pair.
87:E6C6   8  16   REP #$20
87:E6C8  16  16   LDA #$0010
87:E6CB  16  16   STA $0000         ; Set X offset +16.
87:E6CE  16  16   STZ $0002         ; Set Y offset zero.
87:E6D1  16  16   JMP $E6E2         ; Join the origin calculation.
```

### 87:E6D4

Write integer shot coordinates and select leftward speed.

```asm
; Source    M   X   Instruction       Interpretation
87:E6D4   8  16   REP #$20
87:E6D6  16  16   LDA #$0008
87:E6D9  16  16   STA $0000         ; Right diagonal X offset is +8.
87:E6DC  16  16   LDA #$FFF8
87:E6DF  16  16   STA $0002         ; Right diagonal Y offset is -8.
87:E6E2  16  16   LDA $05
87:E6E4  16  16   CLC
87:E6E5  16  16   ADC $0000
87:E6E8  16  16   STA $0005,X       ; Store gun integer X plus the signed offset.
87:E6EB  16  16   LDA $08
87:E6ED  16  16   CLC
87:E6EE  16  16   ADC $0002
87:E6F1  16  16   STA $0008,X       ; Store gun integer Y plus the signed offset.
87:E6F4  16  16   LDA #$D4C4
87:E6F7  16  16   STA $0020,X       ; Reference the $86:D4C4 contact descriptor.
87:E6FA  16  16   LDA $38
87:E6FC  16  16   AND #$00FF        ; Ignore the adjacent byte after the word load of remaining count.
87:E6FF  16  16   CMP #$0002
87:E702  16  16   BNE $87:E728      ; Count 1 takes the positive speed path.
87:E704  16  16   SEP #$20
87:E706   8  16   LDA $3E
87:E708   8  16   CMP #$01
87:E70A   8  16   BNE $87:E717      ; Nonhorizontal first shots also set upward speed.
87:E70C   8  16   REP #$20
87:E70E  16  16   LDA #$FE00
87:E711  16  16   STA $001A,X       ; Set X velocity to -512 subpixels. This branch does not write the vertical word here.
87:E714  16  16   JMP $E749         ; Join the loop decrement.
```

### 87:E717

Apply the left diagonal speed.

```asm
; Source    M   X   Instruction       Interpretation
87:E717   8  16   REP #$20
87:E719  16  16   LDA #$FE90
87:E71C  16  16   STA $001A,X       ; Set X to -368 subpixels per update.
87:E71F  16  16   LDA #$0170
87:E722  16  16   STA $001C,X       ; Set upward speed to +368.
87:E725  16  16   JMP $E749         ; Join the loop decrement.
```

### 87:E728

Apply the right horizontal speed.

```asm
; Source    M   X   Instruction       Interpretation
87:E728  16  16   SEP #$20
87:E72A   8  16   LDA $3E
87:E72C   8  16   CMP #$01
87:E72E   8  16   BNE $87:E73B      ; A nonhorizontal second shot takes the diagonal assignment.
87:E730   8  16   REP #$20
87:E732  16  16   LDA #$0200
87:E735  16  16   STA $001A,X       ; Set positive X velocity to 512 subpixels.
87:E738  16  16   JMP $E749         ; Join the loop decrement.
```

### 87:E73B

Apply right diagonal velocity and advance the pair.

```asm
; Source    M   X   Instruction       Interpretation
87:E73B   8  16   REP #$20
87:E73D  16  16   LDA #$0170
87:E740  16  16   STA $001A,X       ; Set X to +368 subpixels.
87:E743  16  16   LDA #$0170
87:E746  16  16   STA $001C,X       ; Set upward speed to +368.
87:E749  16  16   SEP #$20
87:E74B   8  16   DEC $38           ; Decrement only after a successful slot initialization.
87:E74D   8  16   JMP $E655         ; Repeat the count check with A8 and X16.
```

### 87:E750

Return from hostile allocation.

```asm
; Source    M   X   Instruction       Interpretation
87:E750   8  16   RTS               ; Both exhaustion and successful completion leave X16 for the independent smoke routine.
```

### 87:E751

Allocate the first smoke effect independently.

```asm
; Source    M   X   Instruction       Interpretation
87:E751   8  16   REP #$10
87:E753   8  16   LDY #$0002        ; Y counts two attempts in descending order.
87:E756   8  16   JSL $8282D3       ; Scan the 31 small slots at $1928 with stride $20.
87:E75A   8  16   BNE $87:E7D1      ; A failure stops this effect loop only.
87:E75C   8  16   INC $0000,X       ; Activate the effect.
87:E75F   8  16   LDA #$09
87:E761   8  16   STA $000A,X       ; Store effect ID 9.
87:E764   8  16   STZ $000B,X       ; Set subtype zero explicitly.
87:E767   8  16   LDA $11
87:E769   8  16   STA $0011,X       ; Copy live gun flags.
87:E76C   8  16   CPY #$0002
87:E76F   8  16   BNE $87:E796      ; The second successful pass uses a right muzzle.
87:E771   8  16   LDA $3E
87:E773   8  16   CMP #$01
87:E775   8  16   BNE $87:E785      ; The saved marker still chooses between horizontal and diagonal.
87:E777   8  16   REP #$20
87:E779  16  16   LDA #$FFEC
87:E77C  16  16   STA $0000         ; First horizontal X offset is -20.
87:E77F  16  16   STZ $0002         ; Its Y offset is zero.
87:E782  16  16   JMP $E7BA         ; Join the smoke origin stores.
```

### 87:E785

Use the left diagonal smoke origin.

```asm
; Source    M   X   Instruction       Interpretation
87:E785   8  16   REP #$20
87:E787  16  16   LDA #$FFF4
87:E78A  16  16   STA $0000         ; X offset is -12.
87:E78D  16  16   LDA #$FFF4
87:E790  16  16   STA $0002         ; Y offset is -12.
87:E793  16  16   JMP $E7BA         ; Join the common writes.
```

### 87:E796

Set the second horizontal smoke offset.

```asm
; Source    M   X   Instruction       Interpretation
87:E796   8  16   SEP #$20
87:E798   8  16   LDA $3E
87:E79A   8  16   CMP #$01
87:E79C   8  16   BNE $87:E7AC      ; A marker other than 1 uses the diagonal offset.
87:E79E   8  16   REP #$20
87:E7A0  16  16   LDA #$0014
87:E7A3  16  16   STA $0000         ; X offset is +20.
87:E7A6  16  16   STZ $0002         ; Y offset is zero.
87:E7A9  16  16   JMP $E7BA         ; Join the coordinate writes.
```

### 87:E7AC

Write smoke coordinates and finish the independent pair.

```asm
; Source    M   X   Instruction       Interpretation
87:E7AC   8  16   REP #$20
87:E7AE  16  16   LDA #$000C
87:E7B1  16  16   STA $0000         ; Right diagonal X offset is +12.
87:E7B4  16  16   LDA #$FFF4
87:E7B7  16  16   STA $0002         ; Right diagonal Y offset is -12.
87:E7BA  16  16   LDA $05
87:E7BC  16  16   CLC
87:E7BD  16  16   ADC $0000
87:E7C0  16  16   STA $0005,X       ; Store integer gun X plus offset.
87:E7C3  16  16   LDA $08
87:E7C5  16  16   CLC
87:E7C6  16  16   ADC $0002
87:E7C9  16  16   STA $0008,X       ; Store integer gun Y plus offset.
87:E7CC  16  16   SEP #$20
87:E7CE   8  16   DEY               ; Count one completed effect.
87:E7CF   8  16   BNE $87:E756      ; Y nonzero retries the allocator.
87:E7D1   8  16   SEP #$10          ; Restore X8 on both exits.
87:E7D3   8   8   RTS
```

### 87:EB09

Dispatch the shaft and suppress decorative contact.

```asm
; Source    M   X   Instruction       Interpretation
87:EB09   8   8   LDX $01
87:EB0B   8   8   JSR ($EB33,X)     ; Both columns share the same two phase words.
87:EB0E   8   8   LDA $35
87:EB10   8   8   BNE $87:EB16      ; Nonzero decorative flag skips the receiver.
87:EB12   8   8   JSL $849B43       ; Apply the weapon receiver to the primary shaft only.
87:EB16   8   8   REP #$20
87:EB18  16   8   LDA $08
87:EB1A  16   8   SEC
87:EB1B  16   8   SBC #$0020
87:EB1E  16   8   STA $08           ; Store a temporary Y minus 32.
87:EB20  16   8   SEP #$20
87:EB22   8   8   REP #$20
87:EB24  16   8   LDA $08
87:EB26  16   8   CLC
87:EB27  16   8   ADC #$0020
87:EB2A  16   8   STA $08           ; The next word addition exactly restores Y with no intervening call.
87:EB2C  16   8   SEP #$20
87:EB2E   8   8   JSL $82808F       ; Test the shaft against the extended display bounds.
87:EB32   8   8   RTL
```

### 87:EB37

Initialize a shaft and account for the owner delta.

```asm
; Source    M   X   Instruction       Interpretation
87:EB37   8   8   JSL $82827D       ; Common actor setup selects tracking phase 2.
87:EB3B   8   8   LDA #$01
87:EB3D   8   8   STA $27           ; Assign HP 1.
87:EB3F   8   8   STA $30           ; Set the adjacent control flag to 1.
87:EB41   8   8   STZ $28           ; Select receiver row zero.
87:EB43   8   8   LDA #$04
87:EB45   8   8   STA $12           ; Set display offset 4.
87:EB47   8   8   LDA $35
87:EB49   8   8   BNE $87:EB52      ; Decorative instances skip descriptor installation.
87:EB4B   8   8   REP #$20
87:EB4D  16   8   LDA #$D4D3
87:EB50  16   8   STA $20           ; Store $86:D4D3 for the primary shaft.
87:EB52  16   8   REP #$20
87:EB54  16   8   LDA $08
87:EB56  16   8   SEC
87:EB57  16   8   SBC #$0060
87:EB5A  16   8   STA $33           ; Save initial shaft Y minus 96 as the extension threshold.
87:EB5C  16   8   LDA $36
87:EB5E  16   8   AND #$00FF
87:EB61  16   8   BEQ $87:EB75      ; The primary shaft starts with latch zero and skips this delta.
87:EB63  16   8   REP #$10
87:EB65  16  16   LDX $3A           ; The decorative copy starts latched. Load the owner address.
87:EB67  16  16   LDA $0008,X
87:EB6A  16  16   SEC
87:EB6B  16  16   SBC $0024,X       ; Compute the integer platform Y delta.
87:EB6E  16  16   CLC
87:EB6F  16  16   ADC $08
87:EB71  16  16   STA $08           ; Apply the delta to the existing decorative Y on initialization.
87:EB73  16  16   SEP #$10
87:EB75  16   8   SEP #$20
87:EB77   8   8   LDA #$06
87:EB79   8   8   JSL $848F07       ; Initialize selector 6.
87:EB7D   8   8   RTS
```

### 87:EB7E

Follow the owner and latch the extension attempt.

```asm
; Source    M   X   Instruction       Interpretation
87:EB7E   8   8   LDA $35
87:EB80   8   8   BNE $87:EB8A      ; Decorative instances skip player collision.
87:EB82   8   8   LDA #$80
87:EB84   8   8   STA $2C           ; Reset the support byte for the solid shaft.
87:EB86   8   8   JSL $82D7D0       ; Resolve player contact before moving the primary shaft.
87:EB8A   8   8   REP #$30
87:EB8C  16  16   LDX $3A           ; Load the shared platform base.
87:EB8E  16  16   LDA $0008,X
87:EB91  16  16   SEC
87:EB92  16  16   SBC $0024,X       ; Subtract previous integer platform Y.
87:EB95  16  16   CLC
87:EB96  16  16   ADC $08
87:EB98  16  16   STA $08           ; Write the adjusted shaft Y.
87:EB9A  16  16   LDA $36
87:EB9C  16  16   AND #$00FF
87:EB9F  16  16   BNE $87:EBB1      ; A nonzero latch excludes both a second attempt and recursive extensions.
87:EBA1  16  16   LDA $08
87:EBA3  16  16   SEC
87:EBA4  16  16   SBC $33
87:EBA6  16  16   BPL $87:EBB1      ; Equality with initial Y minus 96 still waits. Trigger only after crossing above it.
87:EBA8  16  16   SEP #$30
87:EBAA   8   8   LDA #$01
87:EBAC   8   8   STA $36           ; Set latch 1 before allocation, so a failed attempt is consumed.
87:EBAE   8   8   JSR $EBC6         ; Try once to create the lower shaft.
```

### 87:EBB1

Advance the shaft and conditionally carry the player.

```asm
; Source    M   X   Instruction       Interpretation
87:EBB1  16  16   SEP #$30          ; A skipped request can arrive with A16/X16. A completed request returns A8/X8.
87:EBB3   8   8   JSL $848EEA       ; Advance the shaft animation.
87:EBB7   8   8   LDA $35
87:EBB9   8   8   BNE $87:EBC5      ; Decorative instances never carry.
87:EBBB   8   8   LDA $2C
87:EBBD   8   8   AND #$7F
87:EBBF   8   8   BEQ $87:EBC5      ; The primary requires a low support bit.
87:EBC1   8   8   JSL $82C70E       ; Transfer the primary shaft displacement.
87:EBC5   8   8   RTS
```

### 87:EBC6

Try to reserve a regular slot for the lower shaft.

```asm
; Source    M   X   Instruction       Interpretation
87:EBC6   8   8   REP #$20
87:EBC8  16   8   JSL $828321       ; The allocator normalizes both widths and returns A8/X16.
```

### 87:EBCC

Link the decorative instance directly to the platform.

```asm
; Source    M   X   Instruction       Interpretation
87:EBCC   8  16   BNE $87:EBFB      ; A full pool exits without setting a new link and without clearing the primary latch.
87:EBCE   8  16   INC $0000,X       ; Activate the free slot.
87:EBD1   8  16   LDA #$5A
87:EBD3   8  16   STA $000A,X       ; Assign the same regular ID $5A.
87:EBD6   8  16   LDA #$01
87:EBD8   8  16   STA $0036,X       ; Mark this slot as already extended.
87:EBDB   8  16   LDA #$01
87:EBDD   8  16   STA $0035,X       ; Mark it decorative, suppressing contact and carry.
87:EBE0   8  16   REP #$20
87:EBE2  16  16   LDA $08
87:EBE4  16  16   CLC
87:EBE5  16  16   ADC #$0040
87:EBE8  16  16   STA $0008,X       ; Copy the current primary Y plus 64 pixels.
87:EBEB  16  16   LDA $05
87:EBED  16  16   STA $0005,X       ; Copy the integer X word.
87:EBF0  16  16   LDA $3A
87:EBF2  16  16   STA $003A,X       ; Copy the platform address from the primary so both shafts have the same owner.
87:EBF5  16  16   TXA
87:EBF6  16  16   LDX $3A           ; Change X from the new slot to its platform.
87:EBF8  16  16   STA $003E,X       ; Publish the saved new slot address at platform +$3E.
87:EBFB  16  16   SEP #$30          ; Restore both widths.
87:EBFD   8   8   RTS
```

## Sources

- `docs/enemies/native/review/X1-LiftCannon.md`
- `docs/enemies/native/lift-cannon-controller.md`
- `docs/enemies/native/lift-cannon-controller-source.json`
- `XSharpShared/Engine/Enemies/X1/X1LiftCannonControl.cs`
- `XSharp.Enemies.X1/Enemies/Functional/LiftCannon.cs`
- `XSharp.Enemies.X1/Enemies/Functional/LiftCannonParts.cs`
- `XSharp.Tests/LiftCannonNativeTests.cs`
- `XSharp.Tests/X1LiftCannonControlTests.cs`
- `XSharp.Tests/X1LiftCannonReviewTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X1/05.xlevel`

## Open questions

- Static review only. Active slot order, swept contact and exact collision outcomes have not been measured in a paired recording. The data pointers use the standard X1 bank $86. The placement came from the default stage stream, not an execution trace.
- LiftCannon.HasPlayerContact uses a one-pixel-expanded box on every side. LiftCannonNativeRecoveryCountsSideContactAsWellAsTopSupport expects recovery on a side contact. The native horizontal path sets a player collision bit but no low bit in platform +$2C. With inclusive vertical depth 8 or more, the counter resets. Compare depth 7 against 8, top against underside and a broken streak at update 89.
- LiftCannon.OnPostSpawn kills its owner if gun or column creation fails. In the native setup the two requests are independent. Failure skips the corresponding link write. A stale or zero link is possible, but no particular residual address or runtime outcome is assumed.
- The C# extension creation condition is tested on later updates while the extension is missing. The native shaft latches the attempt first. No retry follows a full pool. The primary and decorative $5A actors move by integer owner deltas. Retained slot fractions and same-update order can affect comparison.
- X1LiftCannonControl.Advance exits immediately on the upper-limit transition. The native branch still reaches the sequence tick and support test. The head waits for both a completion latch and an end marker. Detailed rendering, projectile flight, shared weapon effects and live camera timing are outside this review.
- The three state tables were followed through all listed targets. The bytes at $87:EA9F through $87:EAC1 have no identified incoming branch from these handlers and are excluded. The player support service is decoded separately from the generic receiver.

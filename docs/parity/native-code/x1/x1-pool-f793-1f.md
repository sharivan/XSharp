# X1 — Dripping Lava emitter and falling projectile

X1 USA 1.0 SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. The $F793 pool has no stage-placement family. Its $1F projectile comes from type 3 actor $4C, mapped by BaseEngine to DrippingLava. The six matching stage $04 emitter rows in the source and 04.xlevel have parameter zero. They are index 69 at $85:90DB (5760,591), 72 at $85:90F3 (5952,591), 73 at $85:90FB (6144,639), 78 at $85:9123 (6592,623), 80 at $85:9133 (6752,623) and 82 at $85:9143 (6880,623). The parent waits for a sequence marker and 21 updates, attempts one independent drop, then chooses a repeat delay even if no slot was free. The child probes material eight pixels below its current integer position before moving. Any nonzero material suppresses contact and begins impact in the same call. During unobstructed flight, starting from zero speed, the displacement after n admitted movement calls is n(n+1)/8 pixels before integer extraction or wrapping. Only a change to the entire player HP byte suppresses further processing after the contact service. The routine does not test its return code. M and X enter at eight bits from the slot loops. Allocation uses word X. Position and collision words use explicit REP. Static data words use the established X1 DB $86 and indexed calls use the current program bank.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Current object direct page | +$00 | 1 | Projectile status. Claimed from a zero word by incrementing its low byte. The ordinary pass accepts this positive status. | `87:CA47`, `80:D4AB`, `80:D4C8`, `82:83A5` |
| Current object direct page | +$01 | 1 | Even routine offset zero for initialization, two for flight, four for impact. | `87:858F`, `87:85C1`, `87:8605` |
| Current object direct page | +$02 | 1 | Temporary full player HP byte saved immediately before contact. This is not a phase-table index. | `87:859F`, `87:85A8` |
| Current object direct page | +$03 | 1 | Removal request. Set when the impact sequence marker is negative and consumed before checking contact. | `87:8594`, `87:85D1`, `87:8634` |
| Current object direct page | +$04 | 3 | Horizontal 16.8 position. The parent copies the integer word only. Gravity flight starts at zero horizontal velocity. | `87:CA6A`, `80:D4EB`, `82:820D`, `82:8211`, `82:821E` |
| Current object direct page | +$07 | 3 | Vertical 16.8 position. Spawn overwrites only the integer word. Movement subtracts upward-positive velocity. | `87:CA6F`, `80:D4EF`, `82:8223`, `82:8227`, `82:823A` |
| Current object direct page | +$0A | 1 | Hostile family selector $1F, doubled in an eight-bit accumulator to select the bridge. | `87:CA4C`, `80:D4F9` |
| Current object direct page | +$0E | 1 | Previous visibility with bit seven cleared gates the contact attempt. The refreshed whole byte determines offscreen removal. | `80:D4F7`, `84:9B09`, `82:80D6`, `82:80DD`, `87:85B0` |
| Current object direct page | +$0F | 1 | Impact sequence byte. Exact one can fire the one-shot request. Bit seven selects completion. | `87:8617`, `87:8627` |
| Current object direct page | +$11 | 1 | Attribute byte inherited from the emitter. | `87:CA56` |
| Current object direct page | +$12 | 1 | Presentation queue offset six. Accepted records reach the queue with count at $00EB. | `87:85CF`, `82:80E1` |
| Current object direct page | +$16 | 1 | Sequence family inherited independently from the local selector. | `87:CA5B` |
| Current object direct page | +$18 | 1 | Parent presentation byte copied into the allocated slot. | `87:CA51` |
| Current object direct page | +$1A | 2 | Horizontal velocity in 1/256 pixel per update. Zeroed at allocation. | `87:CA72`, `82:820F` |
| Current object direct page | +$1C | 2 | Signed upward velocity in 1/256 pixel per update. Initially zero and decremented by 64 on clear probes. | `87:CA75`, `82:81F1`, `82:81F7`, `82:8225` |
| Current object direct page | +$1E | 2 | Acceleration pair. The low byte $40 supplies gravity and the high byte is cleared. | `87:CA60`, `87:CA63`, `82:81EC` |
| Current object direct page | +$20 | 2 | Contact descriptor pointer in data bank $86. | `87:85E0` |
| Current object direct page | +$22 | 4 | Two previous integer coordinates saved only on the full path. | `80:D4ED`, `80:D4F1` |
| Current object direct page | +$26 | 1 | Two units of base contact damage. The direct player branch can reduce this to one, while the vehicle branch subtracts two. | `87:85CB`, `84:9D37`, `84:9DB1` |
| Current object direct page | +$27 | 1 | Local HP initialized to two. Zero suppresses contact. The projectile tail does not use its own HP as its removal criterion. | `87:85C3`, `84:9B05` |
| Current object direct page | +$28 | 1 | Setup writes the value one twice. No interpretation of that byte is needed for the visible trigger branches. | `87:85C7`, `87:85D9` |
| Current object direct page | +$29 | 2 | Signed horizontal and vertical material probe offsets (0,+8) measured from current integer coordinates. | `87:85E4`, `87:85E8`, `84:90BC`, `84:90CF` |
| Current object direct page | +$37 | 1 | Contact suppression latch set on the first nonzero material sample. It remains set through impact. | `87:85D3`, `87:8601`, `87:8598` |
| Current object direct page | +$38 | 1 | One-shot latch preventing repeated cue requests while the marker equals one. | `87:85D5`, `87:8613`, `87:861F` |
| Stage 04 emitter direct page | +$01 | 1 | Offsets zero, two, four and six select setup, marker wait, pre-spawn delay and repeat delay. | `87:C994`, `82:827F`, `87:C9E0`, `87:C9FD`, `87:CA35` |
| Stage 04 emitter direct page | +$05 | 2 | Parent integer X copied at launch. | `87:CA68` |
| Stage 04 emitter direct page | +$08 | 2 | Parent integer Y copied at launch. | `87:CA6D` |
| Stage 04 emitter direct page | +$0C | 2 | Stage-claim link used only on parent cleanup. The spawn routine does not write this field in the child. | `82:838B`, `82:8394` |
| Stage 04 emitter direct page | +$0F | 1 | Sign bit starts the 21-update delay when the emitter is in phase two. | `87:C9DA`, `87:C9DC` |
| Stage 04 emitter direct page | +$20 | 2 | Stationary contact record at $86:D311, distinct from the falling projectile. | `87:C9CF` |
| Stage 04 emitter direct page | +$33 | 1 | Pre-decremented update counter. Start with 21 and after each allocation attempt wait 40, 60 or 80 calls. | `87:C9EA`, `87:C9F4`, `87:CA17`, `87:CA1E`, `87:CA25`, `87:CA2F` |
| Low WRAM | +$0BA6 | 2 | Shared generator state. Multiply the old word by three modulo 65536, keep the new high byte, and add it to the old low byte modulo 256. | `84:9089`, `84:908E`, `84:9094`, `84:909B` |
| Low WRAM | +$0BCF | 1 | Player HP with seven magnitude bits plus flag. The entire byte participates in the projectile comparison. | `87:859C`, `87:85A5`, `84:9D54`, `84:9D68` |
| Low WRAM | +$0E3F | 1 | Vehicle HP. A write here alone cannot satisfy the player-byte change check. | `84:9DAB`, `84:9DB3`, `84:9DBD` |
| Low WRAM | +$1F14 | 1 | Zero selects the ordinary eight-slot pass. Nonzero selects restricted traversal beginning at $1228. | `80:D24D` |
| Low WRAM | +$0B92 | 3 | Runtime material pointer loaded through a pair of word transfers. The byte beyond the bank is not part of the pointer. | `84:90FE`, `84:9103`, `84:9108` |
| Low WRAM | +$00EB | 1 | Number of entries in the projectile presentation queue. Capacity 32. | `82:814A`, `82:815B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D253` | `C0 D4` | `80` | `80:D4C0` | `80:D252` | Restricted scheduling pass. |
| `80:D258` | `A3 D4` | `80` | `80:D4A3` | `80:D257` | Ordinary scheduling pass. |
| `80:D4B0` | `E9 D4` | `80` | `80:D4E9` | `80:D4AF` | Capture previous coordinates before dispatch. |
| `80:D4CF` | `F3 D4` | `80` | `80:D4F3` | `80:D4CE` | Restricted dispatch bypasses the snapshot. |
| `80:F7D1` | `8F F8` | `80` | `80:F88F` | `80:D4FD` | Two-byte entry indexed by twice $1F in program bank $80. |
| `80:F890` | `8F 85 87` | encoded | `87:858F` | `80:F88F` | Hostile projectile $1F. This is not the type 3 actor directory. |
| `87:85B9` | `BF 85` | `87` | `87:85BF` | `87:8591` | Offset $00 selects initialization. |
| `87:85BB` | `F1 85` | `87` | `87:85F1` | `87:8591` | Offset $02 selects falling. |
| `87:85BD` | `13 86` | `87` | `87:8613` | `87:8591` | Offset $04 selects impact. |
| `87:85A2` | `03 9B 84` | encoded | `84:9B03` | `87:85A1` | Contact service. The caller tests the player HP byte for change, regardless of returned flags. |
| `87:85AD` | `B4 80 82` | encoded | `82:80B4` | `87:85AC` | Visibility refresh after interactions. |
| `87:85B5` | `A3 83 82` | encoded | `82:83A3` | `87:85B4` | Clear the slot state without releasing a stage record. |
| `87:85F2` | `A0 90 84` | encoded | `84:90A0` | `87:85F1` | Point query using the two signed displacements. |
| `87:860B` | `E8 81 82` | encoded | `82:81E8` | `87:860A` | Apply downward acceleration and integrate coordinates. |
| `87:85ED` | `07 8F 84` | encoded | `84:8F07` | `87:85EC` | Install the flight sequence. |
| `87:862C` | `EA 8E 84` | encoded | `84:8EEA` | `87:862B` | Advance an unfinished impact sequence. |
| `80:F98B` | `43 FB` | `80` | `80:FB43` | `80:D55A` | Type 3 ID $4C uses table offset $98. This differs from the $47 Flame Pillar handler. |
| `80:FB44` | `94 C9 87` | encoded | `87:C994` | `80:FB43` | Stage 04 emitter controller. |
| `87:C9AC` | `B4 C9` | `87` | `87:C9B4` | `87:C996` | Offset $00 selects setup. |
| `87:C9AE` | `DA C9` | `87` | `87:C9DA` | `87:C996` | Offset $02 selects sequence marker wait. |
| `87:C9B0` | `F4 C9` | `87` | `87:C9F4` | `87:C996` | Offset $04 selects spawn countdown. |
| `87:C9B2` | `2F CA` | `87` | `87:CA2F` | `87:C996` | Offset $06 selects repeat delay. |
| `87:C9B5` | `7D 82 82` | encoded | `82:827D` | `87:C9B4` | Shared actor initializer, with a two-byte record per one-based ID. |
| `87:C9F9` | `3F CA` | `87` | `87:CA3F` | `87:C9F8` | Attempt one projectile and return regardless of success. |
| `87:CA42` | `58 83 82` | encoded | `82:8358` | `87:CA41` | Eight-record projectile pool search. |
| `87:CA06` | `86 90 84` | encoded | `84:9086` | `87:CA05` | Advance the shared random generator once per request. |
| `87:C9A2` | `6E 80 82` | encoded | `82:806E` | `87:C9A1` | Check the broad actor retention window. |
| `87:C9A8` | `87 83 82` | encoded | `82:8387` | `87:C9A7` | Clear the parent marker on retirement. |
| `82:828B` | `E4 A5` | `86` | `86:A5E4` | `82:828A` | Two-byte actor initialization records with DB=$86. ID $4C yields family $0D and lookup index six at $86:A67A. |
| `87:C9CD` | `11 D3` | `86` | `86:D311` | `87:C9CC` | Parent contact descriptor. Signed offsets (0,-13), half extents (6,5). |
| `87:85DE` | `60 C3` | `86` | `86:C360` | `87:85DD` | Child contact descriptor. Zero displacement and half extents (5,5). |
| `85:82CA` | `BE 8E` | `85` | `85:8EBE` | `80:DB9D` | Stage four source stream in DB $85. The six emitter records are in this stream. |
| `84:90A1` | `A4 90` | `84` | `84:90A4` | `84:90A0` | Actor-relative material adapter. |
| `84:90F7` | `6A 91` | `84` | `84:916A` | `84:90F6` | Calculate the stage-map word index in X. |
| `82:80F0` | `4A 81` | `82` | `82:814A` | `82:80E7` | Queue selector six uses the fourth program-bank word at $80EA plus six. |
| `84:9B20` | `0E 9C 84` | encoded | `84:9C0E` | `84:9B1F` | Player overlap test with X=$0BA8. Carry indicates overlap. |
| `84:9B36` | `0E 9C 84` | encoded | `84:9C0E` | `84:9B35` | Alternative overlap with X=$0E18, using the same descriptor. |
| `84:9B3C` | `7E 9D` | `84` | `84:9D7E` | `84:9B3B` | Use vehicle damage handling. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D24D

Choose restricted scheduling when $1F14 is nonzero.

```asm
; Source    M   X   Instruction       Interpretation
80:D24D   8   8   LDX $1F14
80:D250   8   8   BEQ $80:D257      ; Zero selects the normal pass.
80:D252   8   8   JSR $D4C0         ; Otherwise visit a larger range and filter by status.
80:D255   8   8   BRA $80:D25A
```

### 80:D257

Request the ordinary projectile pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D257   8   8   JSR $D4A3         ; Call the eight-slot loop.
```

### 80:D4A3

Visit the ordinary records in ascending order.

```asm
; Source    M   X   Instruction       Interpretation
80:D4A3   8   8   REP #$20
80:D4A5  16   8   LDA #$1428        ; First address $1428.
80:D4A8  16   8   TCD               ; Make the slot the direct page.
80:D4A9  16   8   SEP #$30          ; Force byte A and byte indexes.
80:D4AB   8   8   LDA $00
80:D4AD   8   8   BEQ $80:D4B2      ; Skip empty records.
80:D4AF   8   8   JSR $D4E9         ; Subroutine dispatch will save integer coordinates.
80:D4B2   8   8   REP #$21
80:D4B4  16   8   TDC
80:D4B5  16   8   ADC #$0040        ; Advance by $40.
80:D4B8  16   8   CMP #$1628
80:D4BB  16   8   BCC $80:D4A8      ; Repeat below $1628.
80:D4BD  16   8   SEP #$30
80:D4BF   8   8   RTS
```

### 80:D4C0

Test restricted eligibility.

```asm
; Source    M   X   Instruction       Interpretation
80:D4C0   8   8   REP #$20
80:D4C2  16   8   LDA #$1228        ; This pass begins at $1228, before the normal range.
80:D4C5  16   8   TCD
80:D4C6  16   8   SEP #$30
80:D4C8   8   8   LDA $00
80:D4CA   8   8   BEQ $80:D4DB      ; Skip zero.
80:D4CC   8   8   BPL $80:D4D3      ; Positive status skips logic. The spawner initializes $1F to status one.
80:D4CE   8   8   JSR $D4F3         ; Negative status enters after the position snapshot.
80:D4D1   8   8   BRA $80:D4DB
```

### 80:D4D3

Refresh presentation for a positive record.

```asm
; Source    M   X   Instruction       Interpretation
80:D4D3   8   8   LDA $0E
80:D4D5   8   8   BPL $80:D4DB      ; Skip if the previous visibility high bit is clear.
80:D4D7   8   8   JSL $8280B4       ; This call does not decrement the projectile timer or move it.
80:D4DB   8   8   REP #$21
80:D4DD  16   8   TDC
80:D4DE  16   8   ADC #$0040        ; Keep the 64-byte stride.
80:D4E1  16   8   CMP #$1628
80:D4E4  16   8   BCC $80:D4C5      ; End at the normal exclusive bound.
80:D4E6  16   8   SEP #$30
80:D4E8   8   8   RTS
```

### 80:D4E9

Route a live projectile by ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D4E9   8   8   REP #$20
80:D4EB  16   8   LDA $05
80:D4ED  16   8   STA $22           ; Save integer X.
80:D4EF  16   8   LDA $08
80:D4F1  16   8   STA $24           ; Save integer Y.
80:D4F3  16   8   SEP #$20          ; Restricted calls enter here.
80:D4F5   8   8   LDA #$80
80:D4F7   8   8   TRB $0E           ; Clear bit seven of the old visibility byte.
80:D4F9   8   8   LDA $0A
80:D4FB   8   8   ASL A             ; Double ID $1F to $3E in byte mode.
80:D4FC   8   8   TAX
80:D4FD   8   8   JMP ($F793,X)     ; Use $F793+$3E in the program bank.
```

### 80:F88F

Enter the falling projectile controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F88F   8   8   JSL $87858F       ; Long call with D addressing the slot.
80:F893   8   8   RTS               ; Return to the selected slot loop.
```

### 87:858F

Run the local state first, then check damage and visibility.

```asm
; Source    M   X   Instruction       Interpretation
87:858F   8   8   LDX $01           ; Load the raw even routine byte.
87:8591   8   8   JSR ($85B9,X)     ; Select one of three near calls.
87:8594   8   8   LDA $03
87:8596   8   8   BNE $87:85B4      ; A pending removal bypasses both contact and visibility.
87:8598   8   8   LDA $37
87:859A   8   8   BNE $87:85AC      ; Impact skips contact even on the update that detects terrain.
87:859C   8   8   LDA $0BCF         ; Read the entire player HP byte including bit seven.
87:859F   8   8   STA $02           ; Save the pre-contact value locally.
87:85A1   8   8   JSL $849B03       ; Attempt the shared player or vehicle interaction.
87:85A5   8   8   LDA $0BCF
87:85A8   8   8   CMP $02           ; Compare the entire player byte with the snapshot.
87:85AA   8   8   BNE $87:85B4      ; A difference immediately removes the projectile.
87:85AC   8   8   JSL $8280B4       ; Otherwise refresh visibility using current coordinates.
87:85B0   8   8   LDA $0E
87:85B2   8   8   BNE $87:85B8      ; A nonzero refreshed result survives.
87:85B4   8   8   JSL $8283A3       ; Clear the projectile without the actor event-release step.
87:85B8   8   8   RTL
```

### 87:85BF

Initialize projectile state.

```asm
; Source    M   X   Instruction       Interpretation
87:85BF   8   8   LDA #$02
87:85C1   8   8   STA $01           ; Select flight for the next dispatch.
87:85C3   8   8   STA $27           ; Set local HP to two.
87:85C5   8   8   LDA #$01
87:85C7   8   8   STA $28           ; Set the receiver byte to one.
87:85C9   8   8   LDA #$02
87:85CB   8   8   STA $26           ; Set contact damage to two.
87:85CD   8   8   LDA #$06
87:85CF   8   8   STA $12           ; Set presentation index six.
87:85D1   8   8   STZ $03           ; Clear pending removal.
87:85D3   8   8   STZ $37           ; Clear contact suppression.
87:85D5   8   8   STZ $38           ; Reset the one-shot marker latch.
87:85D7   8   8   LDA #$01
87:85D9   8   8   STA $28           ; Repeat the receiver assignment.
87:85DB   8   8   REP #$20
87:85DD  16   8   LDA #$C360
87:85E0  16   8   STA $20           ; Install descriptor $C360.
87:85E2  16   8   SEP #$20
87:85E4   8   8   STZ $29           ; Horizontal probe displacement zero.
87:85E6   8   8   LDA #$08
87:85E8   8   8   STA $2A           ; Vertical probe displacement plus eight.
87:85EA   8   8   LDA #$02
87:85EC   8   8   JSL $848F07       ; Start sequence two. There is no flight integration on this call.
87:85F0   8   8   RTS
```

### 87:85F1

Probe before movement.

```asm
; Source    M   X   Instruction       Interpretation
87:85F1   8   8   JSL $8490A0       ; Test the current point displaced by the probe bytes.
87:85F5   8   8   CMP #$00          ; Test the returned byte for exact zero.
87:85F7   8   8   BEQ $87:860A      ; Only zero permits movement.
87:85F9   8   8   LDA #$03
87:85FB   8   8   JSL $848F07       ; Start sequence three on a nonzero result.
87:85FF   8   8   LDA #$01
87:8601   8   8   STA $37           ; Inhibit subsequent contact.
87:8603   8   8   LDA #$04
87:8605   8   8   STA $01           ; Select impact routine four.
87:8607   8   8   JMP $8612         ; Skip both motion and sequence advancement on the transition.
```

### 87:860A

Integrate one falling step.

```asm
; Source    M   X   Instruction       Interpretation
87:860A   8   8   JSL $8281E8       ; Subtract $40 from upward velocity before updating position.
87:860E   8   8   JSL $848EEA       ; Advance the current sequence.
87:8612   8   8   RTS               ; Return to the shared post-state checks.
```

### 87:8613

Process impact markers.

```asm
; Source    M   X   Instruction       Interpretation
87:8613   8   8   LDA $38
87:8615   8   8   BNE $87:8627      ; Once latched bypass the cue test.
87:8617   8   8   LDA $0F
87:8619   8   8   CMP #$01          ; Only the exact value one triggers the request.
87:861B   8   8   BNE $87:8627
87:861D   8   8   LDA #$01
87:861F   8   8   STA $38           ; Latch before calling the service.
87:8621   8   8   LDA #$56
87:8623   8   8   JSL $8088A2       ; Issue a single control request.
87:8627   8   8   LDA $0F           ; Reread the marker.
87:8629   8   8   BMI $87:8632      ; Negative marks completion.
87:862B   8   8   JSL $848EEA       ; Otherwise advance the sequence once.
87:862F   8   8   JMP $8636         ; Finish without movement.
```

### 87:8632

End the impact.

```asm
; Source    M   X   Instruction       Interpretation
87:8632   8   8   LDA #$01
87:8634   8   8   STA $03           ; The shared tail consumes this flag in the same dispatch.
87:8636   8   8   RTS
```

### 80:D556

Select the parent by the type 3 actor ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A             ; Double $4C to byte offset $98.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Use the separate actor table based at $F8F3.
```

### 80:FB43

Call the stage 04 emitter.

```asm
; Source    M   X   Instruction       Interpretation
80:FB43   8   8   JSL $87C994       ; Long call to the actor with ID $4C.
80:FB47   8   8   RTS               ; The near return also works after offscreen cleanup leaves 16-bit indexes.
```

### 87:C994

Dispatch the parent and run its post-state checks.

```asm
; Source    M   X   Instruction       Interpretation
87:C994   8   8   LDX $01
87:C996   8   8   JSR ($C9AC,X)     ; Four program-bank words lead to setup, marker wait, spawn countdown or repeat wait.
87:C999   8   8   JSL $849B03       ; Contact is still checked on the parent.
87:C99D   8   8   JSL $8280B4       ; Present the stationary actor separately.
87:C9A1   8   8   JSL $82806E       ; Use the wider retention bounds.
87:C9A5   8   8   BCC $87:C9AB      ; Carry clear keeps the emitter.
87:C9A7   8   8   JSL $828387       ; Otherwise release its own stage event.
87:C9AB   8   8   RTL
```

### 87:C9B4

Initialize the emitter.

```asm
; Source    M   X   Instruction       Interpretation
87:C9B4   8   8   JSL $82827D       ; Common actor setup selects routine two.
87:C9B8   8   8   LDA #$01
87:C9BA   8   8   STA $27           ; Set parent HP to one.
87:C9BC   8   8   LDA #$02
87:C9BE   8   8   STA $26           ; Set contact damage to two.
87:C9C0   8   8   LDA #$04
87:C9C2   8   8   STA $12           ; Presentation index four.
87:C9C4   8   8   LDA #$01
87:C9C6   8   8   STA $30           ; Set the local inhibition byte.
87:C9C8   8   8   STZ $35
87:C9CA   8   8   REP #$20
87:C9CC  16   8   LDA #$D311
87:C9CF  16   8   STA $20           ; Install descriptor $D311.
87:C9D1  16   8   SEP #$20
87:C9D3   8   8   LDA #$00
87:C9D5   8   8   JSL $848F07       ; Start sequence zero.
87:C9D9   8   8   RTS
```

### 87:C9DA

Check for a negative marker before advancing the parent sequence.

```asm
; Source    M   X   Instruction       Interpretation
87:C9DA   8   8   LDA $0F
87:C9DC   8   8   BPL $87:C9EF      ; A nonnegative marker keeps waiting.
87:C9DE   8   8   LDA #$04
87:C9E0   8   8   STA $01           ; Select routine four.
87:C9E2   8   8   LDA #$01
87:C9E4   8   8   JSL $848F07       ; Start sequence one.
87:C9E8   8   8   LDA #$15
87:C9EA   8   8   STA $33           ; Set the spawn delay to 21 admitted parent calls.
87:C9EC   8   8   JMP $C9F3         ; Skip the sequence step on transition.
```

### 87:C9EF

Continue waiting for the marker.

```asm
; Source    M   X   Instruction       Interpretation
87:C9EF   8   8   JSL $848EEA       ; Advance one update.
87:C9F3   8   8   RTS               ; Return to the common parent checks.
```

### 87:C9F4

Request a falling projectile on countdown expiry.

```asm
; Source    M   X   Instruction       Interpretation
87:C9F4   8   8   DEC $33
87:C9F6   8   8   BNE $87:CA2A      ; Only the zero result reaches allocation.
87:C9F8   8   8   JSR $CA3F         ; Try a child before changing the parent phase.
87:C9FB   8   8   LDA #$06
87:C9FD   8   8   STA $01           ; Enter phase six whether or not the request succeeded.
87:C9FF   8   8   LDA #$00
87:CA01   8   8   JSL $848F07       ; Restart sequence zero.
87:CA05   8   8   JSL $849086       ; Advance the shared generator even after a failed request.
87:CA09   8   8   AND #$03          ; Keep two low bits.
87:CA0B   8   8   BEQ $87:CA15      ; Zero selects 80.
87:CA0D   8   8   CMP #$01
87:CA0F   8   8   BEQ $87:CA1C      ; One selects 60.
87:CA11   8   8   CMP #$02
87:CA13   8   8   BEQ $87:CA23      ; Two selects 40. Three falls through to 80.
87:CA15   8   8   LDA #$50
87:CA17   8   8   STA $33           ; Store 80.
87:CA19   8   8   JMP $CA27
```

### 87:CA1C

Store the middle delay.

```asm
; Source    M   X   Instruction       Interpretation
87:CA1C   8   8   LDA #$3C
87:CA1E   8   8   STA $33           ; Store 60.
87:CA20   8   8   JMP $CA27
```

### 87:CA23

Store the short delay and join the common exit.

```asm
; Source    M   X   Instruction       Interpretation
87:CA23   8   8   LDA #$28
87:CA25   8   8   STA $33           ; Store 40.
87:CA27   8   8   JMP $CA2E         ; All three delays skip the pre-spawn animation step.
```

### 87:CA2A

Advance during the 21-count wait.

```asm
; Source    M   X   Instruction       Interpretation
87:CA2A   8   8   JSL $848EEA       ; Only the first twenty countdown calls reach the sequence service.
87:CA2E   8   8   RTS               ; The allocation call returns here without advancing.
```

### 87:CA2F

Count down the repeat delay.

```asm
; Source    M   X   Instruction       Interpretation
87:CA2F   8   8   DEC $33
87:CA31   8   8   BNE $87:CA3A      ; A nonzero result advances the current sequence.
87:CA33   8   8   LDA #$02
87:CA35   8   8   STA $01           ; Zero restores phase two.
87:CA37   8   8   JMP $CA3E         ; Return without testing the phase-two marker until the next dispatch.
```

### 87:CA3A

Wait for the repeat timer.

```asm
; Source    M   X   Instruction       Interpretation
87:CA3A   8   8   JSL $848EEA       ; Advance on nonfinal calls.
87:CA3E   8   8   RTS
```

### 87:CA3F

Try to create one independent child.

```asm
; Source    M   X   Instruction       Interpretation
87:CA3F   8   8   REP #$10
87:CA41   8  16   JSL $828358       ; Search the $1428 projectile pool with word indexes.
87:CA45   8  16   BNE $87:CA78      ; Exhaustion skips all writes and returns to the parent delay selection.
87:CA47   8  16   INC $0000,X       ; Claim the free record.
87:CA4A   8  16   LDA #$1F
87:CA4C   8  16   STA $000A,X       ; Store projectile ID $1F.
87:CA4F   8  16   LDA $18
87:CA51   8  16   STA $0018,X       ; Inherit the byte at offset $18.
87:CA54   8  16   LDA $11
87:CA56   8  16   STA $0011,X       ; Copy parent attributes.
87:CA59   8  16   LDA $16
87:CA5B   8  16   STA $0016,X       ; Inherit the sequence family.
87:CA5E   8  16   LDA #$40
87:CA60   8  16   STA $001E,X       ; Set downward acceleration to 64 subpixels per update squared.
87:CA63   8  16   STZ $001F,X       ; Clear the adjacent acceleration byte.
87:CA66   8  16   REP #$20
87:CA68  16  16   LDA $05
87:CA6A  16  16   STA $0005,X       ; Copy only integer X.
87:CA6D  16  16   LDA $08
87:CA6F  16  16   STA $0008,X       ; Copy only integer Y.
87:CA72  16  16   STZ $001A,X       ; No initial horizontal velocity.
87:CA75  16  16   STZ $001C,X       ; No initial vertical velocity.
87:CA78  16  16   SEP #$30          ; Restore byte widths on both exits.
87:CA7A   8   8   RTS
```

### 82:8358

Search for free projectile storage.

```asm
; Source    M   X   Instruction       Interpretation
82:8358   8  16   REP #$30
82:835A  16  16   LDX #$1428        ; Start at $1428.
82:835D  16  16   LDA $0000,X       ; The test covers both occupancy and routine, unlike the scheduler.
82:8360  16  16   BEQ $82:833B      ; A zero word returns the current X.
82:8362  16  16   TXA
82:8363  16  16   CLC
82:8364  16  16   ADC #$0040        ; Try the next record 64 bytes later.
82:8367  16  16   TAX
82:8368  16  16   CPX #$1628        ; The exclusive limit gives eight records.
82:836B  16  16   BCC $82:835D
82:836D  16  16   SEP #$20
82:836F   8  16   LDA #$01          ; Return one with Z clear on exhaustion.
82:8371   8  16   RTL
```

### 82:833B

Report allocator success.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set Z and return to byte A, keeping the full address in X.
82:833D   8  16   RTL
```

### 82:827D

Prepare an actor by ID.

```asm
; Source    M   X   Instruction       Interpretation
82:827D   8   8   LDA #$02
82:827F   8   8   STA $01           ; Write phase two.
82:8281   8   8   LDA #$03
82:8283   8   8   STA $28
82:8285   8   8   LDA $0A
82:8287   8   8   DEC A             ; Form twice ID minus two.
82:8288   8   8   ASL A
82:8289   8   8   TAX
82:828A   8   8   LDA $A5E4,X       ; For $4C the operand plus $96 resolves to $86:A67A.
82:828D   8   8   STA $16
82:828F   8   8   LDA $A5E5,X       ; Read the adjacent lookup selector.
82:8292   8   8   TAX
82:8293   8   8   LDA $7F8200,X
82:8297   8   8   STA $18           ; Set the byte later copied to the child.
82:8299   8   8   LDA $7F8300,X
82:829D   8   8   STA $11           ; Set attributes later copied to the child.
82:829F   8   8   STZ $30
82:82A1   8   8   REP #$20
82:82A3  16   8   STZ $1A           ; Clear both speeds and acceleration as words.
82:82A5  16   8   STZ $1C
82:82A7  16   8   STZ $1E
82:82A9  16   8   SEP #$20
82:82AB   8   8   RTL
```

### 84:9086

Advance the shared random state.

```asm
; Source    M   X   Instruction       Interpretation
84:9086   8   8   PHP
84:9087   8   8   REP #$20
84:9089  16   8   LDA $0BA6         ; Read the old little-endian seed.
84:908C  16   8   ASL A
84:908D  16   8   CLC
84:908E  16   8   ADC $0BA6         ; Add the original value to twice itself modulo 65536.
84:9091  16   8   XBA               ; Move the high result byte to A low.
84:9092  16   8   SEP #$20
84:9094   8   8   STA $0BA7         ; Write the new high byte.
84:9097   8   8   CLC
84:9098   8   8   ADC $0BA6         ; Add it to the old low byte.
84:909B   8   8   STA $0BA6         ; Write the new low byte returned in A.
84:909E   8   8   PLP               ; Restore byte A for this caller.
```

### 84:909F

Return the low random byte.

```asm
; Source    M   X   Instruction       Interpretation
84:909F   8   8   RTL               ; The emitter masks it to two bits.
```

### 80:DB92

Locate the source records for the parent.

```asm
; Source    M   X   Instruction       Interpretation
80:DB92   8   8   LDA #$85
80:DB94   8   8   PHA
80:DB95   8   8   PLB               ; Select DB $85.
80:DB96   8   8   LDA $1F7A
80:DB99   8   8   ASL A             ; Stage four produces offset eight.
80:DB9A   8   8   TAX
80:DB9B   8   8   REP #$20
80:DB9D  16   8   LDA $82C2,X       ; Read the stage pointer from $85:82CA.
80:DBA0  16   8   STA $10
```

### 84:90A0

Enter the material sampler.

```asm
; Source    M   X   Instruction       Interpretation
84:90A0   8   8   JSR $90A4         ; Pass the current direct page to the actor adapter.
84:90A3   8   8   RTL
```

### 84:90A4

Switch from actor-relative to scratch addressing.

```asm
; Source    M   X   Instruction       Interpretation
84:90A4   8   8   PHD
84:90A5   8   8   PHX
84:90A6   8   8   PHP
84:90A7   8   8   REP #$30
84:90A9  16  16   TDC               ; Transfer the old direct page into X.
84:90AA  16  16   TAX
84:90AB  16  16   LDA #$0000
84:90AE  16  16   TCD               ; Use zero as D.
84:90AF  16  16   SEP #$20
84:90B1   8  16   BRA $84:90BA      ; Start the point calculation with byte A and full X.
```

### 84:90BA

Look up material for the biased integer position.

```asm
; Source    M   X   Instruction       Interpretation
84:90BA   8  16   STZ $01
84:90BC   8  16   LDA $29,X         ; Sign extend the X displacement, here zero.
84:90BE   8  16   BPL $84:90C2
84:90C0   8  16   DEC $01
84:90C2   8  16   CLC
84:90C3   8  16   ADC $05,X         ; Add to actor integer X.
84:90C5   8  16   STA $00
84:90C7   8  16   LDA $06,X
84:90C9   8  16   ADC $01
84:90CB   8  16   STA $01
84:90CD   8  16   STZ $03
84:90CF   8  16   LDA $2A,X         ; Read the signed Y displacement, here eight.
84:90D1   8  16   BPL $84:90D5
84:90D3   8  16   DEC $03
84:90D5   8  16   CLC
84:90D6   8  16   ADC $08,X         ; Add before the flight step.
84:90D8   8  16   STA $02
84:90DA   8  16   AND #$F0
84:90DC   8  16   STA $0A
84:90DE   8  16   LDA $09,X
84:90E0   8  16   ADC $03
84:90E2   8  16   STA $03
84:90E4   8  16   STA $0B
84:90E6   8  16   LDA $00
84:90E8   8  16   AND #$0F
84:90EA   8  16   INC A
84:90EB   8  16   STA $0C
84:90ED   8  16   LDA $02
84:90EF   8  16   AND #$0F
84:90F1   8  16   INC A
84:90F2   8  16   STA $0E
84:90F4   8  16   REP #$20
84:90F6  16  16   JSR $916A         ; Map the point to a foreground index.
84:90F9  16  16   LDA $7E2000,X     ; Read the live map word as the material index.
84:90FD  16  16   TAY
84:90FE  16  16   LDA $0B92         ; Load the low word of the material table pointer.
84:9101  16  16   STA $10
84:9103  16  16   LDA $0B94         ; Read the bank byte with an adjacent extra byte.
84:9106  16  16   STA $12
84:9108  16  16   LDA [$10],Y       ; Index the long pointer without replacing the actor position.
84:910A  16  16   AND #$00FF        ; Keep the low material byte only.
84:910D  16  16   PLP               ; Restore caller flags. The following comparison in the projectile sets its own Z.
```

### 84:910E

Restore the actor context.

```asm
; Source    M   X   Instruction       Interpretation
84:910E   8   8   PLX               ; Recover the original X.
84:910F   8   8   PLD               ; Make the projectile D again.
84:9110   8   8   RTS
```

### 82:81E8

Update signed upward velocity.

```asm
; Source    M   X   Instruction       Interpretation
82:81E8   8   8   PHP
82:81E9   8   8   REP #$20
82:81EB  16   8   SEC
82:81EC  16   8   LDA $1E           ; Read the word beginning at the acceleration byte.
82:81EE  16   8   AND #$00FF        ; Keep the unsigned vertical component.
82:81F1  16   8   SBC $1C           ; Start with acceleration minus old velocity.
82:81F3  16   8   EOR #$FFFF
82:81F6  16   8   INC A
82:81F7  16   8   STA $1C           ; After two's complement store old velocity minus acceleration.
82:81F9  16   8   BRA $82:820B      ; Continue into integration with a saved status.
```

### 82:820B

Apply velocity to 16.8 positions.

```asm
; Source    M   X   Instruction       Interpretation
82:820B  16   8   REP #$21          ; Widen A and clear carry.
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A           ; Add VX to the horizontal low word including its fraction.
82:8211  16   8   STA $04
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B
82:8219   8   8   BPL $82:821C
82:821B   8   8   DEC A
82:821C   8   8   ADC $06           ; Propagate sign and carry to the high byte.
82:821E   8   8   STA $06
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract VY from the vertical low word, moving downward when VY is negative.
82:8227  16   8   STA $07
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000         ; Apply sign and borrow to the high byte.
82:823A   8   8   STA $09
82:823C   8   8   PLP               ; Restore caller widths.
```

### 82:823D

Return from acceleration and motion.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; Continue with sequence advancement.
```

### 82:806E

Check parent retention separately from visibility.

```asm
; Source    M   X   Instruction       Interpretation
82:806E   8   8   REP #$20
82:8070  16   8   SEC
82:8071  16   8   LDA $05
82:8073  16   8   SBC $1E4D
82:8076  16   8   CLC
82:8077  16   8   ADC #$0040
82:807A  16   8   CMP #$0180        ; Require unsigned X minus camera plus 64 below 384.
82:807D  16   8   BCS $82:808C      ; Carry set rejects immediately.
82:807F  16   8   SEC
82:8080  16   8   LDA $08
82:8082  16   8   SBC $1E50
82:8085  16   8   CLC
82:8086  16   8   ADC #$0040
82:8089  16   8   CMP #$0160        ; Require unsigned Y minus camera plus 64 below 352.
82:808C  16   8   SEP #$20          ; Preserve the final carry for the caller.
82:808E   8   8   RTL
```

### 82:80B4

Cull the projectile or suppress parent presentation.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020        ; Bias horizontal difference by 32.
82:80C0  16   8   CMP #$0140        ; Require unsigned result below 320.
82:80C3  16   8   BCS $82:80D4
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010        ; Bias vertical difference by 16.
82:80CF  16   8   CMP #$0100        ; Require unsigned result below 256.
82:80D2  16   8   BCC $82:80D9      ; Both comparisons passed.
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; Failure clears the visibility byte without touching routine.
82:80D8   8   8   RTL
```

### 82:80D9

Mark the accepted record before queue admission.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Set $81 before testing queue capacity.
82:80DF   8   8   SEP #$30
82:80E1   8   8   LDX $12           ; Parent uses index four. Projectile uses six.
82:80E3   8   8   BPL $82:80E7
82:80E5   8   8   LDX #$0A
82:80E7   8   8   JMP ($80EA,X)     ; Pick the presentation queue by raw offset.
```

### 82:814A

Append the projectile to its presentation queue if possible.

```asm
; Source    M   X   Instruction       Interpretation
82:814A   8   8   LDA $00EB
82:814D   8   8   CMP #$20          ; Compare against 32 entries.
82:814F   8   8   BCS $82:815E      ; Saturation returns without clearing visibility.
82:8151   8   8   ASL A
82:8152   8   8   TAX
82:8153   8   8   REP #$20
82:8155  16   8   TDC
82:8156  16   8   STA $0A20,X       ; Store the direct-page address at twice the old count.
82:8159  16   8   SEP #$20
82:815B   8   8   INC $00EB         ; Increment after the store.
82:815E   8   8   RTL
```

### 82:8387

Retire the emitter and release its event claim.

```asm
; Source    M   X   Instruction       Interpretation
82:8387   8   8   SEP #$20
82:8389   8   8   REP #$10
82:838B   8  16   LDX $0C           ; Optional marker offset in bank $7E.
82:838D   8  16   BEQ $82:8398      ; Zero skips the marker write.
82:838F   8  16   PHB
82:8390   8  16   LDA #$7E
82:8392   8  16   PHA
82:8393   8  16   PLB
82:8394   8  16   STZ $0000,X       ; Clear the cached event byte.
82:8397   8  16   PLB
82:8398   8  16   REP #$20
82:839A  16  16   STZ $00           ; Start clearing actor words.
82:839C  16  16   STZ $02
82:839E  16  16   STZ $0E
82:83A0  16  16   SEP #$20
82:83A2   8  16   RTL               ; Return with word indexes.
```

### 82:83A3

Release an independent projectile.

```asm
; Source    M   X   Instruction       Interpretation
82:83A3   8   8   REP #$20
82:83A5  16   8   STZ $00           ; Clear status and phase.
82:83A7  16   8   STZ $02           ; Clear both local control bytes.
82:83A9  16   8   STZ $0E           ; Clear visibility and marker.
82:83AB  16   8   STZ $2C           ; Clear contact state. No coordinate or fractional byte is reset.
82:83AD  16   8   SEP #$20
82:83AF   8   8   RTL
```

### 84:9B03

Select contact target before testing overlap.

```asm
; Source    M   X   Instruction       Interpretation
84:9B03   8   8   REP #$10
84:9B05   8  16   LDA $27           ; Exact zero local HP disables contact.
84:9B07   8  16   BEQ $84:9B79
84:9B09   8  16   LDA $0E
84:9B0B   8  16   BEQ $84:9B3E      ; Prior visibility with bit seven cleared must still be nonzero.
84:9B0D   8  16   LDA $1F0C
84:9B10   8  16   BNE $84:9B3E      ; The global gate also rejects.
84:9B12   8  16   LDA $0C32
84:9B15   8  16   BNE $84:9B28      ; Either player gate redirects to the vehicle.
84:9B17   8  16   LDA $0C30
84:9B1A   8  16   BNE $84:9B28
84:9B1C   8  16   LDX #$0BA8        ; Use the player base when both gates are clear.
84:9B1F   8  16   JSL $849C0E
84:9B23   8  16   BCC $84:9B3E      ; Carry clear rejects overlap.
84:9B25   8  16   JMP $9D07         ; Jump to the player response, whose positive-damage branch reaches $9D23.
```

### 84:9B28

Attempt contact with the vehicle.

```asm
; Source    M   X   Instruction       Interpretation
84:9B28   8  16   LDA $0E18
84:9B2B   8  16   BEQ $84:9B3E      ; Require an active vehicle.
84:9B2D   8  16   LDA $0E48
84:9B30   8  16   BNE $84:9B3E      ; A nonzero vehicle guard prevents another hit.
84:9B32   8  16   LDX #$0E18
84:9B35   8  16   JSL $849C0E
84:9B39   8  16   BCC $84:9B3E      ; Reject a missed overlap.
84:9B3B   8  16   JMP $9D7E         ; The vehicle path has a different HP destination.
```

### 84:9B3E

Return without a hit.

```asm
; Source    M   X   Instruction       Interpretation
84:9B3E   8  16   SEP #$10
84:9B40   8   8   LDA #$00          ; Return zero. Projectile removal instead depends on the HP comparison.
84:9B42   8   8   RTL
```

### 84:9B79

Reject contact when local HP is zero.

```asm
; Source    M   X   Instruction       Interpretation
84:9B79   8  16   SEP #$30          ; Restore byte registers.
84:9B7B   8   8   LDA #$00
84:9B7D   8   8   RTL
```

### 84:9D23

Follow the positive-damage player response.

```asm
; Source    M   X   Instruction       Interpretation
84:9D23   8  16   LDA $26
84:9D25   8  16   BEQ $84:9D79      ; Zero or negative damage bypasses ordinary subtraction.
84:9D27   8  16   BMI $84:9D79
84:9D29   8  16   INC $0BD8
84:9D2C   8  16   INC $0C32
84:9D2F   8  16   LDA #$0E
84:9D31   8  16   STA $0BAA
84:9D34   8  16   STZ $0BAB
84:9D37   8  16   LDA $26           ; Load the actor damage, here two.
84:9D39   8  16   STA $0000
84:9D3C   8  16   LDA $1F99
84:9D3F   8  16   BIT #$04          ; Bit two enables halving with upward rounding.
84:9D41   8  16   BEQ $84:9D4B
84:9D43   8  16   LSR $0000         ; Shift the pending amount.
84:9D46   8  16   BCC $84:9D4B
84:9D48   8  16   INC $0000
84:9D4B   8  16   LDA $0BCF         ; Read player HP.
84:9D4E   8  16   AND #$7F          ; Remove its high bit.
84:9D50   8  16   SEC
84:9D51   8  16   SBC $0000
84:9D54   8  16   STA $0BCF         ; Store the result.
84:9D57   8  16   BEQ $84:9D5B
84:9D59   8  16   BPL $84:9D66
84:9D5B   8  16   STZ $0BCF         ; Clamp depletion to zero.
84:9D5E   8  16   LDA #$0C
84:9D60   8  16   STA $0BAA
84:9D63   8  16   STZ $0BAB
84:9D66   8  16   LDA #$80
84:9D68   8  16   TSB $0BCF         ; Set the high bit even on depletion.
84:9D6B   8  16   LDA #$00
84:9D6D   8  16   LDY $05
84:9D6F   8  16   CPY $0BAD
84:9D72   8  16   BCC $84:9D76
84:9D74   8  16   LDA #$40
84:9D76   8  16   STA $0C11
84:9D79   8  16   SEP #$10
84:9D7B   8   8   LDA #$01          ; Return one.
84:9D7D   8   8   RTL
```

### 84:9D7E

Apply vehicle damage.

```asm
; Source    M   X   Instruction       Interpretation
84:9D7E   8  16   LDA $26
84:9D80   8  16   BMI $84:9DC5
84:9D82   8  16   INC $0E48         ; Set the vehicle guard.
84:9D85   8  16   LDA #$79
84:9D87   8  16   STA $0E3E
84:9D8A   8  16   LDA #$00
84:9D8C   8  16   LDY $05
84:9D8E   8  16   CPY $0E1D
84:9D91   8  16   BCC $84:9D95
84:9D93   8  16   LDA #$40
84:9D95   8  16   STA $0E4B
84:9D98   8  16   LDA $26
84:9D9A   8  16   CMP #$08
84:9D9C   8  16   BCC $84:9DA0
84:9D9E   8  16   LDA #$07
84:9DA0   8  16   BIT $0E4B
84:9DA3   8  16   BVC $84:9DA8
84:9DA5   8  16   EOR #$FF
84:9DA7   8  16   INC A
84:9DA8   8  16   STA $0E57         ; Set the direction-dependent response.
84:9DAB   8  16   LDA $0E3F         ; Read vehicle HP rather than the byte saved by the projectile.
84:9DAE   8  16   AND #$7F
84:9DB0   8  16   SEC
84:9DB1   8  16   SBC $26           ; Subtract the full damage byte.
84:9DB3   8  16   STA $0E3F
84:9DB6   8  16   BPL $84:9DBB
84:9DB8   8  16   STZ $0E3F
84:9DBB   8  16   LDA #$80
84:9DBD   8  16   TSB $0E3F         ; Set the HP flag.
84:9DC0   8  16   SEP #$10
84:9DC2   8   8   LDA #$01          ; A successful vehicle hit returns one without changing the player HP operand used at $87:85A8.
84:9DC4   8   8   RTL
```

## Sources

- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Entities/Enemies/DrippingLava.cs`
- `XSharp.LevelSandbox/Assets/Levels/X1/04.xlevel`
- `docs/levels/native-stage-variants.md`
- `docs/enemies/native/review/X1-FlamePillar.md`
- `docs/parity/native-code/x1/x1-actor-flame-pillar.md`
- `docs/parity/native-code/x1/x1-proximity.md`
- `docs/parity/native-code/x1/x1-service-80d2c1.md`
- `docs/parity/native-code/x1/x1-service-849b03.md`
- `docs/parity/native-code/x1/x1-service-8490a0.md`

## Open questions

- The current DrippingLava.cs declares an empty Enemy subclass. BaseEngine creates and places it, but that class contains none of the original marker checks, repeat timing, gravity or projectile contact logic. The package still represents all six emitters as original_object entries.
- The separate $47 Flame Pillar performs its own Chill Penguin route check. No matching $1F96 bit-six test occurs in this $4C emitter or its $1F projectile. This does not establish stage admission or material results in every variant.
- The two-bit delay choice maps zero and three to 80, one to 60 and two to 40. Enumerating one update from every 16-bit generator state gives 32768, 16384 and 16384 inputs for 80, 60 and 40 respectively. Those are state counts, not observed gameplay frequencies. Sequence-marker timing also contributes to the interval.
- Only the integer coordinate words are copied. The observed initializer and disposal paths do not clear fractions. No initial fraction, impact height or exact frame lifetime is assumed. Successful Ride Armor contact can leave the player byte unchanged, in which case the subsequent visibility check still runs. This is static analysis and a package comparison without runtime or controller-input verification.

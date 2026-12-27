# X3 — REX-2000 creates a parent and three timed terrain writers

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. The type 3 inventory has no stand-alone $3E records. REX-2000 ($51) at stage $0A event 45, (2688,672), requests a $3E controller with parameter zero. It tries to allocate three more $3E records with parameters 1 to 3 in the same 15-slot pool. Each child independently requests patch 9 every 300 eligible dispatches. The three ten-cell-wide regions line up horizontally, and successive three-row patches overlap by two rows. The ninth request is still made. The shared remaining count stays at 1 on this exit, as decrementing to zero skips the global store. REX-2000 reacts to that shared byte, including a defeat test at exactly 2.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Enemy slot | +$00 | 1 | Activity byte at the start of each 64-byte slot. The allocator tests the first word. | `02:D8AC`, `3C:CE3D`, `3C:B4DA`, `3C:B486` |
| Enemy slot | +$01 | 1 | Even outer mode. Mode 4 retires the actor and tells its children to stop. | `3C:B357`, `3C:B36F`, `3C:B48B`, `3C:B4CD` |
| Enemy slot | +$02 | 1 | Zero runs parent logic, 2 runs child logic. In mode 4 any nonzero value suppresses requests. | `3C:B38B`, `3C:B3D2`, `3C:B40E`, `3C:B43A` |
| Enemy slot | +$05 | 2 | Integer X in pixels. Parent X is fixed. Children use 2656, 2816 and 2976. | `3C:B3A1`, `3C:B3E2`, `3C:B4F3` |
| Enemy slot | +$08 | 2 | Integer Y. Each child starts at 552 and advances by 16 after each of its first eight requests. | `3C:B3A6`, `3C:B3E7`, `3C:B4C4` |
| Enemy slot | +$0A | 1 | The same local ID $3E is assigned to the parent and its three children. | `3C:CE42`, `3C:B4DF`, `80:DD20` |
| Enemy slot | +$0B | 1 | Zero chooses the parent. Values 1 through 3 select child columns. | `3C:CE45`, `3C:B377`, `3C:B4E3`, `3C:B413` |
| Parent | +$20 | 2 | Near descriptor $06:C6B1, containing two centered groups with half extents 24. | `3C:B3A8`, `3C:B3AB` |
| Parent | +$26 | 1 | Contact damage override 3. | `3C:B393` |
| Parent | +$27 | 1 | HP override 48 instead of metadata default 32. | `3C:B38F` |
| Enemy slot | +$30 | 1 | Cleared on the parent, set on the children. The wrapper also excludes child parameters from its weapon call. | `3C:B395`, `3C:B3D6`, `3C:B415` |
| Child | +$34 | 2 | Unsigned countdown reset to 300 before every request. Nine complete intervals require 2700 eligible child updates. | `3C:B3EC`, `3C:B496`, `3C:B49D` |
| Child | +$36 | 1 | Nine local requests. The last decrement to zero retires instead of publishing zero. | `3C:B3CB`, `3C:B4B3`, `3C:B4B5` |
| Enemy slot | +$3E | 2 | Each child keeps the parent address. The parent retains only the most recently allocated child. | `3C:B4E9`, `3C:B4EC`, `3C:B484` |
| Low RAM | $1F58 | 1 | Shared remaining count. The boss gates actions and animation at four and checks equality with two on the no-hit path. | `3C:B3CD`, `3C:B4B9`, `3C:CB3B`, `3C:CB4F`, `3C:CB95` |
| Low RAM | $1F5F | 1 | Parent clears bit 1 on creation and checks it for retirement. REX-2000 sets a separate bit 0. | `3C:B399`, `3C:B474`, `3C:B477`, `3C:CAA2` |
| Low RAM | $09FA | 1 | Incremented after each child patch including the last. | `3C:B4A4` |
| Low RAM | $002C | 4 | Two word coordinates. The three initial origins are (2584,520), (2744,520), (2904,520). | `3C:B4F9`, `3C:B502`, `02:C496`, `02:C49F` |
| Bank $06 | $C6BB | 10 | Four signed X,Y byte pairs followed by a zero word. Coordinates are (-16,-16), (16,-4), (-20,8), (24,16). | `3C:B519`, `02:DEE9`, `02:DEFF` |
| Bank $06 | $C6C5 | 6 | Three little-endian child X words indexed by twice the zero-based child number. | `3C:B3DC`, `3C:B3DF` |
| Stage patch $05:EE72 | +$01 | 7 | Three seven-byte rows at offsets 1, 8 and 15 share header $94. Y offsets are 0, 16 and 32. Relative sources are $0126, $013A and $014E. A zero header follows. | `02:C473`, `02:C478`, `02:C493`, `02:C49C`, `02:C4A5`, `02:C4AA` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `3C:B35D` | `69 B3` | `3C` | `3C:B369` | `3C:B359` | Offset $00. Initialize and dispatch by parameter. |
| `3C:B35F` | `06 B4` | `3C` | `3C:B406` | `3C:B359` | Offset $02. Submit first and update the selected substate before the weapon check. |
| `3C:B361` | `36 B4` | `3C` | `3C:B436` | `3C:B359` | Offset $04. Distinguish destructive from quiet retirement. |
| `3C:B363` | `F1 B3` | `3C` | `3C:B3F1` | `3C:B359` | Offset $06. Resume from mode 6. |
| `3C:B365` | `F7 B3` | `3C` | `3C:B3F7` | `3C:B359` | Offset $08. Mode 8 resumes the same way. |
| `3C:B367` | `FD B3` | `3C` | `3C:B3FD` | `3C:B359` | Offset $0A. Special mode $0A uses a shared helper. |
| `3C:B37F` | `87 B3` | `3C` | `3C:B387` | `3C:B37B` | Offset $00. Parameter zero establishes the parent. |
| `3C:B381` | `C5 B3` | `3C` | `3C:B3C5` | `3C:B37B` | Offset $02. Parameters 1 through 3 share a child initializer. |
| `3C:B383` | `C5 B3` | `3C` | `3C:B3C5` | `3C:B37B` | Offset $04. Parameters 1 through 3 share a child initializer. |
| `3C:B385` | `C5 B3` | `3C` | `3C:B3C5` | `3C:B37B` | Offset $06. Parameters 1 through 3 share a child initializer. |
| `3C:B432` | `68 B4` | `3C` | `3C:B468` | `3C:B410` | Offset $00. Monitor the global exit bit on the parent. |
| `3C:B434` | `82 B4` | `3C` | `3C:B482` | `3C:B410` | Offset $02. Check ownership before ticking the 16-bit child counter. |
| `80:FAD1` | `9C FC` | `80` | `80:FC9C` | `80:DD24` | Enemy $51 indexes the same table at byte offset $A2. |
| `3C:CA2A` | `36 CA` | `3C` | `3C:CA36` | `3C:CA27` | The first boss mode selects entry setup. |
| `3C:CA3B` | `41 CA` | `3C` | `3C:CA41` | `3C:CA38` | The first introduction step creates the auxiliary parent. |
| `05:E7CD` | `72 EE` | `05` | `05:EE72` | `02:C433` | Stage $0A displacement $0082 plus selector 9 times 2 resolves patch 9. |
| `80:FAAB` | `3D FC` | `80` | `80:FC3D` | `80:DD24` | Local ID $3E selects this bridge through the $FA2F word directory. |
| `02:C44C` | `EB C4` | `02` | `02:C4EB` | `02:C44B` | A zero word exits. |
| `02:C4E9` | `67 C4` | `02` | `02:C467` | `02:C4E8` | Continue with Y advanced by seven bytes. |
| `3C:B3B8` | `D2 B4` | `3C` | `3C:B4D2` | `3C:B3B7` | Try child 1. |
| `3C:B3BD` | `D2 B4` | `3C` | `3C:B4D2` | `3C:B3BC` | Try child 2 independently. |
| `3C:B3C2` | `D2 B4` | `3C` | `3C:B4D2` | `3C:B3C1` | Try child 3 even after earlier failures. |
| `3C:B461` | `11 B5` | `3C` | `3C:B511` | `3C:B460` | Process the signed offset list. |
| `3C:B4A2` | `F1 B4` | `3C` | `3C:B4F1` | `3C:B4A1` | Apply the patch at the current position. |
| `3C:B4D5` | `A7 D8 02` | encoded | `02:D8A7` | `3C:B4D4` | Search the enemy pool, preserving parameter Y. |
| `3C:B50D` | `11 C4 02` | encoded | `02:C411` | `3C:B50C` | Request selector 9 in the current stage. |
| `3C:B520` | `D5 DE 02` | encoded | `02:DED5` | `3C:B51F` | Pass the offset pair to a status-preserving service. |
| `3C:CA9E` | `35 CE` | `3C` | `3C:CE35` | `3C:CA9D` | Request the $3E parent. |
| `3C:CE38` | `A7 D8 02` | encoded | `02:D8A7` | `3C:CE37` | Ask for a free enemy slot with a 16-bit index. |
| `80:FC3E` | `57 B3 3C` | encoded | `3C:B357` | `80:FC3D` | Call the bank-$3C routine with D at its enemy slot. |
| `80:FC9D` | `25 CA 3C` | encoded | `3C:CA25` | `80:FC9C` | Enter the verified REX-2000 controller. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DD20

Dispatch inside the byte-width enemy pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DD20   8   8   LDA $0A           ; Use +$0A as the local ID.
80:DD22   8   8   ASL A
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Double the ID for a word in the program bank.
```

### 80:FC3D

Bridge the requested $3E controller.

```asm
; Source    M   X   Instruction       Interpretation
80:FC3D   8   8   JSL $3CB357       ; Call the bank-$3C routine with D at its enemy slot.
80:FC41   8   8   RTS
```

### 80:FC9C

Bridge the placed $51 boss.

```asm
; Source    M   X   Instruction       Interpretation
80:FC9C   8   8   JSL $3CCA25       ; Enter the verified REX-2000 controller.
80:FCA0   8   8   RTS
```

### 3C:CA25

Identify the creator's outer dispatch.

```asm
; Source    M   X   Instruction       Interpretation
3C:CA25   8   8   LDX $01
3C:CA27   8   8   JMP ($CA2A,X)     ; Mode zero indexes the first word.
```

### 3C:CA36

Follow the boss introduction steps.

```asm
; Source    M   X   Instruction       Interpretation
3C:CA36   8   8   LDX $02
3C:CA38   8   8   JMP ($CA3B,X)     ; Step zero reaches the allocation path.
```

### 3C:CA41

Create the auxiliary actor during REX-2000 setup.

```asm
; Source    M   X   Instruction       Interpretation
3C:CA41   8   8   REP #$20
3C:CA43  16   8   LDA $1E6E
3C:CA46  16   8   STA $7FCD98       ; Save the first camera word.
3C:CA4A  16   8   LDA $1E70
3C:CA4D  16   8   STA $7FCD9A       ; Save the second.
3C:CA51  16   8   LDA #$0120
3C:CA54  16   8   CLC
3C:CA55  16   8   ADC $1E5D
3C:CA58  16   8   STA $05           ; Set boss X relative to the camera.
3C:CA5A  16   8   LDA #$00A0
3C:CA5D  16   8   CLC
3C:CA5E  16   8   ADC $1E60
3C:CA61  16   8   STA $08           ; Set boss Y relative to the camera.
3C:CA63  16   8   LDA #$EA83
3C:CA66  16   8   STA $20           ; Bind the boss descriptor.
3C:CA68  16   8   SEP #$20
3C:CA6A   8   8   JSL $02E15C       ; Apply the common five-byte metadata record.
3C:CA6E   8   8   LDA $28
3C:CA70   8   8   STA $1F57         ; Preserve the receiver.
3C:CA73   8   8   LDA #$06
3C:CA75   8   8   STA $12
3C:CA77   8   8   LDA #$02
3C:CA79   8   8   STA $02           ; Advance the intro step.
3C:CA7B   8   8   STZ $01           ; Keep intro mode active.
3C:CA7D   8   8   STZ $37
3C:CA7F   8   8   LDA #$01
3C:CA81   8   8   TSB $1F5F         ; Set bit 0. The $3E parent separately clears bit 1.
3C:CA84   8   8   LDA #$80
3C:CA86   8   8   STA $1A
3C:CA88   8   8   LDA #$FF
3C:CA8A   8   8   STA $1B
3C:CA8C   8   8   LDA #$29
3C:CA8E   8   8   STA $11
3C:CA90   8   8   STA $38
3C:CA92   8   8   JSL $02E13F       ; Face the player.
3C:CA96   8   8   JSL $04D1CA       ; Request the wait action.
3C:CA9A   8   8   JSR $CD96         ; Try an independent small-effect allocation.
3C:CA9D   8   8   JSR $CE35         ; Request the $3E parent.
3C:CAA0   8   8   LDA #$01
3C:CAA2   8   8   TSB $1F5F         ; Continue regardless of the result.
3C:CAA5   8   8   LDA #$10
3C:CAA7   8   8   STA $36
3C:CAA9   8   8   LDA #$00
3C:CAAB   8   8   JML $04B967       ; Tail-call script initialization.
```

### 3C:CE35

Try a parent allocation once.

```asm
; Source    M   X   Instruction       Interpretation
3C:CE35   8   8   REP #$10
3C:CE37   8  16   JSL $02D8A7       ; Ask for a free enemy slot with a 16-bit index.
3C:CE3B   8  16   BNE $3C:CE48      ; Failure skips all writes.
3C:CE3D   8  16   INC $0000,X       ; Activate the returned record.
3C:CE40   8  16   LDA #$3E
3C:CE42   8  16   STA $000A,X       ; Install ID $3E.
3C:CE45   8  16   STZ $000B,X       ; Clear its parameter for parent initialization.
3C:CE48   8  16   SEP #$30          ; Restore byte widths.
3C:CE4A   8   8   RTS
```

### 02:D8A7

Search the 15-record enemy pool.

```asm
; Source    M   X   Instruction       Interpretation
02:D8A7   8  16   REP #$30
02:D8A9  16  16   LDX #$0D18        ; Start at $0D18.
02:D8AC  16  16   LDA $0000,X       ; Test both activity and mode.
02:D8AF  16  16   BEQ $02:D8C1      ; A zero word reports success.
02:D8B1  16  16   TXA
02:D8B2  16  16   CLC
02:D8B3  16  16   ADC #$0040        ; Advance 64 bytes.
02:D8B6  16  16   TAX
02:D8B7  16  16   CPX #$10D8
02:D8BA  16  16   BCC $02:D8AC      ; Loop below $10D8.
02:D8BC  16  16   SEP #$20
02:D8BE   8  16   LDA #$01          ; Return one on exhaustion.
02:D8C0   8  16   RTL
```

### 02:D8C1

Report a free record.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set Z and narrow A while keeping the slot index 16-bit.
02:D8C3   8  16   RTL
```

### 3C:B357

Select the $3E mode.

```asm
; Source    M   X   Instruction       Interpretation
3C:B357   8   8   LDX $01           ; Load a byte offset from the current slot.
3C:B359   8   8   JSR ($B35D,X)     ; Call one of six near routines.
3C:B35C   8   8   RTL
```

### 3C:B369

Initialize and dispatch by parameter.

```asm
; Source    M   X   Instruction       Interpretation
3C:B369   8   8   JSL $02E15C       ; Apply the default $06:E3BF metadata row for $3E.
3C:B36D   8   8   LDA #$02
3C:B36F   8   8   STA $01           ; Enter mode 2.
3C:B371   8   8   LDA #$29
3C:B373   8   8   STA $11           ; Set current attributes to $29.
3C:B375   8   8   STA $10           ; Save the same bits.
3C:B377   8   8   LDA $0B           ; Load the parameter and double it.
3C:B379   8   8   ASL A
3C:B37A   8   8   TAX
3C:B37B   8   8   JSR ($B37F,X)     ; Four words cover parameters 0 through 3. There is no bounds check here.
3C:B37E   8   8   RTS
```

### 3C:B387

Parameter zero establishes the parent.

```asm
; Source    M   X   Instruction       Interpretation
3C:B387   8   8   LDA #$06
3C:B389   8   8   STA $12           ; Set priority 6.
3C:B38B   8   8   STZ $02           ; Use substate zero.
3C:B38D   8   8   LDA #$30
3C:B38F   8   8   STA $27           ; Override HP with 48.
3C:B391   8   8   LDA #$03
3C:B393   8   8   STA $26           ; Set contact damage 3.
3C:B395   8   8   STZ $30           ; Clear the weapon inhibit byte.
3C:B397   8   8   LDA #$02
3C:B399   8   8   TRB $1F5F         ; Clear bit 1 of $1F5F.
3C:B39C   8   8   REP #$20
3C:B39E  16   8   LDA #$0BD0
3C:B3A1  16   8   STA $05           ; Set integer X to 3024.
3C:B3A3  16   8   LDA #$02A8
3C:B3A6  16   8   STA $08           ; Set Y to 680.
3C:B3A8  16   8   LDA #$C6B1
3C:B3AB  16   8   STA $20           ; Install near descriptor $C6B1.
3C:B3AD  16   8   SEP #$20
3C:B3AF   8   8   LDA #$00
3C:B3B1   8   8   JSL $04B967       ; Select script zero.
3C:B3B5   8   8   LDY #$01
3C:B3B7   8   8   JSR $B4D2         ; Try child 1.
3C:B3BA   8   8   LDY #$02
3C:B3BC   8   8   JSR $B4D2         ; Try child 2 independently.
3C:B3BF   8   8   LDY #$03
3C:B3C1   8   8   JSR $B4D2         ; Try child 3 even after earlier failures.
3C:B3C4   8   8   RTS
```

### 3C:B3C5

Parameters 1 through 3 share a child initializer.

```asm
; Source    M   X   Instruction       Interpretation
3C:B3C5   8   8   LDA #$0C
3C:B3C7   8   8   STA $12           ; Set priority 12.
3C:B3C9   8   8   LDA #$09
3C:B3CB   8   8   STA $36           ; Give this child nine patch requests.
3C:B3CD   8   8   STA $1F58         ; Also initialize the shared count to 9.
3C:B3D0   8   8   LDA #$02
3C:B3D2   8   8   STA $02           ; Use substate 2.
3C:B3D4   8   8   LDA #$01
3C:B3D6   8   8   STA $30           ; Set the local inhibit byte.
3C:B3D8   8   8   LDA $0B
3C:B3DA   8   8   DEC A
3C:B3DB   8   8   ASL A
3C:B3DC   8   8   TAY               ; Twice parameter minus two selects one of three words.
3C:B3DD   8   8   REP #$20
3C:B3DF  16   8   LDA $C6C5,Y       ; Read X using DB=$06 and byte-sized Y.
3C:B3E2  16   8   STA $05           ; Install the selected integer X.
3C:B3E4  16   8   LDA #$0228
3C:B3E7  16   8   STA $08           ; Set initial Y to 552.
3C:B3E9  16   8   LDA #$012C
3C:B3EC  16   8   STA $34           ; Seed the 16-bit interval at 300.
3C:B3EE  16   8   SEP #$20
3C:B3F0   8   8   RTS
```

### 3C:B3F1

Resume from mode 6.

```asm
; Source    M   X   Instruction       Interpretation
3C:B3F1   8   8   LDA #$02
3C:B3F3   8   8   STA $01           ; Set mode 2.
3C:B3F5   8   8   BRA $3C:B406      ; Immediately run the active handler.
```

### 3C:B3F7

Mode 8 resumes the same way.

```asm
; Source    M   X   Instruction       Interpretation
3C:B3F7   8   8   LDA #$02
3C:B3F9   8   8   STA $01           ; Restore active mode.
3C:B3FB   8   8   BRA $3C:B406      ; Continue directly to active processing.
```

### 3C:B3FD

Special mode $0A uses a shared helper.

```asm
; Source    M   X   Instruction       Interpretation
3C:B3FD   8   8   LDA $10
3C:B3FF   8   8   TSB $11           ; Restore saved attribute bits.
3C:B401   8   8   JSL $02DDF6       ; Delegate this mode.
3C:B405   8   8   RTS
```

### 3C:B406

Submit first and update the selected substate before the weapon check.

```asm
; Source    M   X   Instruction       Interpretation
3C:B406   8   8   LDA $10
3C:B408   8   8   TSB $11           ; Merge saved attributes.
3C:B40A   8   8   JSL $02D636       ; Submit at the current position.
3C:B40E   8   8   LDX $02
3C:B410   8   8   JSR ($B432,X)     ; Choose the parent or child update.
3C:B413   8   8   LDA $0B
3C:B415   8   8   BNE $3C:B423      ; Nonzero parameters skip the weapon pass.
3C:B417   8   8   JSL $04CB74       ; Test the parent even after the substate may have changed its mode.
3C:B41B   8   8   BEQ $3C:B423      ; A zero result returns.
3C:B41D   8   8   BMI $3C:B42B      ; Negative schedules burst cleanup.
3C:B41F   8   8   LDA #$0E
3C:B421   8   8   TRB $11           ; Otherwise clear attribute bits 1 through 3.
3C:B423   8   8   RTS
```

### 3C:B42B

Select the destruction path.

```asm
; Source    M   X   Instruction       Interpretation
3C:B42B   8   8   LDA #$04
3C:B42D   8   8   STA $01           ; Set mode 4.
3C:B42F   8   8   STZ $02           ; Substate zero permits the burst.
3C:B431   8   8   RTS
```

### 3C:B436

Distinguish destructive from quiet retirement.

```asm
; Source    M   X   Instruction       Interpretation
3C:B436   8   8   LDA $10
3C:B438   8   8   TSB $11           ; Merge saved attributes.
3C:B43A   8   8   LDA $02
3C:B43C   8   8   BNE $3C:B463      ; A nonzero substate skips both sets of requests.
3C:B43E   8   8   LDA #$02
3C:B440   8   8   STA $0000         ; Set scratch context 2.
3C:B443   8   8   LDA #$2B
3C:B445   8   8   STA $0001         ; Set the second context byte to $2B.
3C:B448   8   8   LDA #$00
3C:B44A   8   8   JSL $02D96D       ; Request selector zero.
3C:B44E   8   8   LDA #$01
3C:B450   8   8   JSL $02D96D       ; Request one.
3C:B454   8   8   LDA #$02
3C:B456   8   8   JSL $02D96D       ; Request two.
3C:B45A   8   8   LDA #$03
3C:B45C   8   8   JSL $02D96D       ; Request three.
3C:B460   8   8   JSR $B511         ; Process the signed offset list.
3C:B463   8   8   JSL $02D928       ; Clear the local slot.
3C:B467   8   8   RTS
```

### 3C:B468

Monitor the global exit bit on the parent.

```asm
; Source    M   X   Instruction       Interpretation
3C:B468   8   8   JSL $04B94A       ; Advance its script.
3C:B46C   8   8   LDA #$80
3C:B46E   8   8   STA $2C           ; Set +$2C to $80 before the contact helper.
3C:B470   8   8   JSL $04BFAE       ; Test player contact.
3C:B474   8   8   LDA $1F5F
3C:B477   8   8   AND #$02
3C:B479   8   8   BEQ $3C:B481      ; Leave mode unchanged when bit 1 is clear.
3C:B47B   8   8   LDA #$04
3C:B47D   8   8   STA $01           ; Otherwise schedule mode 4.
3C:B47F   8   8   STA $02           ; Substate 4 requests quiet retirement.
3C:B481   8   8   RTS
```

### 3C:B482

Check ownership before ticking the 16-bit child counter.

```asm
; Source    M   X   Instruction       Interpretation
3C:B482   8   8   REP #$10
3C:B484   8  16   LDX $3E           ; Load the owner slot address.
3C:B486   8  16   LDA $0000,X
3C:B489   8  16   BEQ $3C:B4C9      ; Retire on zero owner activity.
3C:B48B   8  16   LDA $0001,X
3C:B48E   8  16   CMP #$04
3C:B490   8  16   BEQ $3C:B4C9      ; Retire when the owner is in mode 4.
3C:B492   8  16   SEP #$10
3C:B494   8   8   REP #$20
3C:B496  16   8   DEC $34           ; Decrement one word per eligible dispatch.
3C:B498  16   8   BNE $3C:B4C6      ; A nonzero result returns without moving.
3C:B49A  16   8   LDA #$012C
3C:B49D  16   8   STA $34           ; Reload 300 before the patch request.
3C:B49F  16   8   SEP #$20
3C:B4A1   8   8   JSR $B4F1         ; Apply the patch at the current position.
3C:B4A4   8   8   INC $09FA         ; Increment the global byte once per request.
3C:B4A7   8   8   LDA #$49
3C:B4A9   8   8   JSL $01802B       ; Issue the associated command.
3C:B4AD   8   8   LDA #$10
3C:B4AF   8   8   JSL $04D599       ; Request 16 shake ticks.
3C:B4B3   8   8   DEC $36           ; Consume a local request.
3C:B4B5   8   8   BEQ $3C:B4C9      ; Zero skips both the global count update and the Y step.
3C:B4B7   8   8   LDA $36
3C:B4B9   8   8   STA $1F58         ; Otherwise publish the remaining count.
3C:B4BC   8   8   REP #$20
3C:B4BE  16   8   LDA $08
3C:B4C0  16   8   CLC
3C:B4C1  16   8   ADC #$0010
3C:B4C4  16   8   STA $08           ; Move 16 pixels down.
3C:B4C6  16   8   SEP #$20
3C:B4C8   8   8   RTS
```

### 3C:B4C9

Quiet retirement accepts either index width.

```asm
; Source    M   X   Instruction       Interpretation
3C:B4C9   8  16   SEP #$10          ; Normalize word indexes from the owner test or byte indexes from the final request.
3C:B4CB   8   8   LDA #$04
3C:B4CD   8   8   STA $01           ; Select cleanup.
3C:B4CF   8   8   STA $02           ; Skip destructive effects.
3C:B4D1   8   8   RTS
```

### 3C:B4D2

Link a successful child to its creator.

```asm
; Source    M   X   Instruction       Interpretation
3C:B4D2   8   8   REP #$10
3C:B4D4   8  16   JSL $02D8A7       ; Search the enemy pool, preserving parameter Y.
3C:B4D8   8  16   BNE $3C:B4EE      ; On failure leave the prior parent link alone.
3C:B4DA   8  16   INC $0000,X       ; Activate the allocated slot.
3C:B4DD   8  16   LDA #$3E
3C:B4DF   8  16   STA $000A,X       ; Install ID $3E again.
3C:B4E2   8  16   TYA
3C:B4E3   8  16   STA $000B,X       ; Store the requested parameter from Y.
3C:B4E6   8  16   REP #$20
3C:B4E8  16  16   TDC
3C:B4E9  16  16   STA $003E,X       ; Copy parent D to the child link.
3C:B4EC  16  16   STX $3E           ; Replace the parent link with this successful child's address.
3C:B4EE  16  16   SEP #$30          ; Restore byte widths.
3C:B4F0   8   8   RTS
```

### 3C:B4F1

Supply the upper-left point of patch 9.

```asm
; Source    M   X   Instruction       Interpretation
3C:B4F1   8   8   REP #$20
3C:B4F3  16   8   LDA $05
3C:B4F5  16   8   SEC
3C:B4F6  16   8   SBC #$0048
3C:B4F9  16   8   STA $002C         ; Write child X minus 72 pixels.
3C:B4FC  16   8   LDA $08
3C:B4FE  16   8   SEC
3C:B4FF  16   8   SBC #$0020
3C:B502  16   8   STA $002E         ; Write child Y minus 32 pixels.
3C:B505  16   8   AND #$00FF
3C:B508  16   8   SEP #$20
3C:B50A   8   8   LDA #$09
3C:B50C   8   8   JSL $02C411       ; Request selector 9 in the current stage.
3C:B510   8   8   RTS
```

### 02:C411

Resolve the stage stride before loading the near patch pointer.

```asm
; Source    M   X   Instruction       Interpretation
02:C411   8   8   PHP
02:C412   8   8   SEP #$30
02:C414   8   8   XBA
02:C415   8   8   LDA #$00
02:C417   8   8   XBA
02:C418   8   8   ASL A             ; Double the eight-bit selector.
02:C419   8   8   TAY
02:C41A   8   8   PHD
02:C41B   8   8   PHB
02:C41C   8   8   LDA #$05
02:C41E   8   8   PHA
02:C41F   8   8   PLB               ; Select bank $05.
02:C420   8   8   PEA $0000
02:C423   8   8   PLD               ; D becomes zero for shared working words.
02:C424   8   8   REP #$31          ; Widen A and indexes and clear carry.
02:C426  16  16   LDA $1FAE
02:C429  16  16   AND #$00FF        ; Use the stage low byte.
02:C42C  16  16   ASL A
02:C42D  16  16   TAX
02:C42E  16  16   TYA
02:C42F  16  16   ADC $E739,X       ; Add selector times two to the stage-directory displacement. Stage $0A supplies $0082.
02:C432  16  16   TAX
02:C433  16  16   LDA $E739,X       ; Read at $05:E739 plus $94 for selector 9.
02:C436  16  16   STA $20           ; Store the near pointer $EE72 in scratch.
02:C438  16  16   LDX #$5000
02:C43B  16  16   STX $1FE2         ; Initialize the foreground base.
02:C43E  16  16   LDX $09C5
02:C441  16  16   STX $1FEE         ; Copy the foreground definition offset.
02:C444  16  16   LDX #$0000
02:C447  16  16   LDA ($20)
02:C449  16  16   BNE $02:C44E      ; The first word is nonzero.
02:C44B  16  16   JMP $C4EB         ; A zero word exits.
```

### 02:C44E

Decode the foreground patch's seven-byte row descriptors.

```asm
; Source    M   X   Instruction       Interpretation
02:C44E  16  16   LSR A
02:C44F  16  16   BCS $02:C460      ; Low bit set keeps foreground and X zero.
02:C451  16  16   LDX #$5800
02:C454  16  16   STX $1FE2         ; The alternate path chooses a different base.
02:C457  16  16   LDX $09C8
02:C45A  16  16   STX $1FEE
02:C45D  16  16   LDX #$7E00
02:C460  16  16   STX $28           ; Save the layer offset.
02:C462  16  16   LDY #$0001        ; The first row begins at +1.
02:C465  16  16   REP #$20
02:C467  16  16   STZ $1FE6
02:C46A  16  16   STZ $1FE4
02:C46D  16  16   LDX #$0020
02:C470  16  16   STZ $1FEA         ; Default to advancing X.
02:C473  16  16   LDA ($20),Y
02:C475  16  16   AND #$007F        ; Mask the high flag. $94 becomes $14.
02:C478  16  16   BEQ $02:C4EB      ; A zero low-seven-bit header ends the list.
02:C47A  16  16   LSR A
02:C47B  16  16   BCC $02:C486      ; Even headers use horizontal steps.
02:C47D  16  16   LDX #$0001
02:C480  16  16   INC $1FEA
02:C483  16  16   INC $1FEA
02:C486  16  16   STX $08           ; Save the chosen stride value.
02:C488  16  16   STA $0A           ; The shifted count is ten words for each of these rows.
02:C48A  16  16   LDA ($20),Y
02:C48C  16  16   AND #$0081
02:C48F  16  16   STA $1FE8         ; Save the flag bits separately.
02:C492  16  16   INY
02:C493  16  16   LDA ($20),Y
02:C495  16  16   CLC
02:C496  16  16   ADC $2C
02:C498  16  16   STA $00           ; Add the signed X displacement to the supplied origin.
02:C49A  16  16   INY
02:C49B  16  16   INY
02:C49C  16  16   LDA ($20),Y
02:C49E  16  16   CLC
02:C49F  16  16   ADC $2E
02:C4A1  16  16   STA $02           ; Add the Y displacement.
02:C4A3  16  16   INY
02:C4A4  16  16   INY
02:C4A5  16  16   LDA ($20),Y       ; Load the relative source word.
02:C4A7  16  16   CLC
02:C4A8  16  16   ADC $20
02:C4AA  16  16   STA $24           ; Resolve its offset relative to the patch itself.
02:C4AC  16  16   INY
02:C4AD  16  16   INY
02:C4AE  16  16   PHY
02:C4AF  16  16   LDA $28
02:C4B1  16  16   BNE $02:C4B9      ; A nonzero layer would choose the other resolver.
02:C4B3  16  16   JSL $04BF1B       ; Translate this foreground coordinate.
02:C4B7  16  16   BRA $02:C4BD      ; Join the write loop.
```

### 02:C4BD

Store the map words and step to the next descriptor.

```asm
; Source    M   X   Instruction       Interpretation
02:C4BD  16  16   PLY               ; Recover the next descriptor displacement.
02:C4BE  16  16   CLC
02:C4BF  16  16   ADC $28
02:C4C1  16  16   TAX
02:C4C2  16  16   LDA ($24)         ; Read one map ID through the patch source pointer.
02:C4C4  16  16   STA $7E2800,X     ; Write it in the mutable map array.
02:C4C8  16  16   JSR $C4EF         ; Submit the cell for further processing.
02:C4CB  16  16   INC $24           ; Two pointer increments advance one word.
02:C4CD  16  16   INC $24
02:C4CF  16  16   PHX
02:C4D0  16  16   LDX $1FEA         ; Zero selects the X scratch word.
02:C4D3  16  16   LDA $00,X
02:C4D5  16  16   CLC
02:C4D6  16  16   ADC #$0010
02:C4D9  16  16   STA $00,X         ; Add 16 pixels to the selected coordinate.
02:C4DB  16  16   PLX
02:C4DC  16  16   DEC $0A           ; Decrement the row count.
02:C4DE  16  16   BNE $02:C4AE      ; Continue until all ten cells are written.
02:C4E0  16  16   LDA $1FE4
02:C4E3  16  16   BEQ $02:C4E8      ; Skip the secondary call on a zero flag.
02:C4E5  16  16   JSR $C55A         ; Run the pending row helper.
02:C4E8  16  16   JMP $C467         ; Continue with Y advanced by seven bytes.
```

### 02:C4EB

Restore patch caller context.

```asm
; Source    M   X   Instruction       Interpretation
02:C4EB  16  16   PLB               ; Restore DB.
02:C4EC  16  16   PLD               ; Restore the child slot as D.
02:C4ED  16  16   PLP               ; Restore saved status.
```

### 02:C4EE

Return to the child.

```asm
; Source    M   X   Instruction       Interpretation
02:C4EE   8   8   RTL               ; The patch caller used byte widths.
```

### 3C:B511

Iterate four packed offset words in the destructive path.

```asm
; Source    M   X   Instruction       Interpretation
3C:B511   8   8   PHP
3C:B512   8   8   SEP #$30          ; Force byte widths before clearing X.
3C:B514   8   8   LDA #$00
3C:B516   8   8   TAX
3C:B517   8   8   REP #$20          ; Widen only A for the packed pair.
3C:B519  16   8   LDA $C6BB,X       ; Read a near word in bank $06.
3C:B51C  16   8   BEQ $3C:B528      ; The zero word at $06:C6C3 terminates this list.
3C:B51E  16   8   PHX               ; Save the one-byte index.
3C:B51F  16   8   JSL $02DED5       ; Pass the offset pair to a status-preserving service.
3C:B523  16   8   PLX               ; Restore X.
3C:B524  16   8   INX
3C:B525  16   8   INX
3C:B526  16   8   BRA $3C:B519      ; Loop in steps of two bytes.
```

### 3C:B528

Finish the packed list.

```asm
; Source    M   X   Instruction       Interpretation
3C:B528  16   8   PLP               ; Recover saved flags.
```

### 3C:B529

End the parent's burst pass.

```asm
; Source    M   X   Instruction       Interpretation
3C:B529   8   8   RTS               ; Return to local cleanup.
```

### 02:DED5

Interpret each packed pair as two signed pixel offsets.

```asm
; Source    M   X   Instruction       Interpretation
02:DED5  16   8   PHP
02:DED6  16   8   REP #$20
02:DED8  16   8   STA $0004         ; Preserve the pair.
02:DEDB  16   8   AND #$00FF
02:DEDE  16   8   BIT #$0080
02:DEE1  16   8   BEQ $02:DEE6      ; Skip sign extension for a nonnegative low byte.
02:DEE3  16   8   ORA #$FF00
02:DEE6  16   8   CLC
02:DEE7  16   8   ADC $05
02:DEE9  16   8   STA $0000         ; Add signed low byte to actor X.
02:DEEC  16   8   LDA $0004
02:DEEF  16   8   XBA               ; Exchange halves to inspect the original high byte.
02:DEF0  16   8   AND #$00FF
02:DEF3  16   8   BIT #$0080
02:DEF6  16   8   BEQ $02:DEFB      ; Skip sign extension for a nonnegative high byte.
02:DEF8  16   8   ORA #$FF00
02:DEFB  16   8   CLC
02:DEFC  16   8   CLC
02:DEFD  16   8   ADC $08
02:DEFF  16   8   STA $0002         ; Add the signed high byte to actor Y.
02:DF02  16   8   LDA #$0508
02:DF05  16   8   STA $0004         ; Save the request descriptor.
02:DF08  16   8   JSL $04D6AE       ; Submit one effect at the resulting coordinates.
02:DF0C  16   8   SEP #$20
02:DF0E   8   8   LDA #$23
02:DF10   8   8   JSL $018000       ; Issue the associated command.
02:DF14   8   8   PLP               ; Restore word A and byte indexes.
```

### 02:DF15

Return to the offset loop.

```asm
; Source    M   X   Instruction       Interpretation
02:DF15  16   8   RTL               ; The caller restores its saved X next.
```

### 3C:CB3B

REX-2000 reads the count independently from the $3E slots.

```asm
; Source    M   X   Instruction       Interpretation
3C:CB3B   8   8   LDA $1F58
3C:CB3E   8   8   CMP #$04
3C:CB40   8   8   BCC $3C:CB47      ; Skip the boss action below 4.
3C:CB42   8   8   LDX $02
3C:CB44   8   8   JSR ($CBA1,X)     ; Otherwise dispatch the current boss action.
3C:CB47   8   8   JSL $04CB74       ; Test weapons in either case.
3C:CB4B   8   8   BMI $3C:CB74      ; Negative starts boss defeat.
3C:CB4D   8   8   BNE $3C:CB60      ; A different nonzero result takes the hit path before the count check.
3C:CB4F   8   8   LDA $1F58
3C:CB52   8   8   CMP #$02
3C:CB54   8   8   BEQ $3C:CB74      ; Exactly 2 starts defeat on the zero-result path.
3C:CB56   8   8   LDA $27
3C:CB58   8   8   BEQ $3C:CB74      ; Zero HP also starts defeat.
3C:CB5A   8   8   JSL $04CB31       ; Otherwise continue to contact.
3C:CB5E   8   8   BRA $3C:CB82      ; Proceed to state publication.
```

### 3C:CB74

Schedule the boss's own cleanup.

```asm
; Source    M   X   Instruction       Interpretation
3C:CB74   8   8   LDA #$04
3C:CB76   8   8   STA $01           ; Set mode 4.
3C:CB78   8   8   STZ $02           ; Clear action.
3C:CB7A   8   8   STZ $03           ; Clear nested step.
3C:CB7C   8   8   STZ $3B           ; Clear the defeat phase.
3C:CB7E   8   8   JSL $04D1CA       ; Request the player wait.
3C:CB82   8   8   LDA $01
3C:CB84   8   8   STA $1F54         ; Publish mode.
3C:CB87   8   8   LDA $02
3C:CB89   8   8   STA $1F55         ; Publish action.
3C:CB8C   8   8   LDA $03
3C:CB8E   8   8   STA $1F56         ; Publish step.
```

### 3C:CB95

Compare the shared count again after submission.

```asm
; Source    M   X   Instruction       Interpretation
3C:CB95   8   8   LDA $1F58
3C:CB98   8   8   CMP #$04
3C:CB9A   8   8   BCC $3C:CBA0      ; Below 4 return without advancing the boss script.
3C:CB9C   8   8   JML $04B94A       ; Otherwise tail-call the script update.
```

### 3C:CBA0

Hold the script.

```asm
; Source    M   X   Instruction       Interpretation
3C:CBA0   8   8   RTL               ; Return from this body update.
```

## Sources

- `docs/bosses/X3.md`
- `docs/parity/native-code/x3/x3-proximity.md`
- `EnemyExtractor/RomImage.cs`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `docs/parity/native-code/x3/x3-shared-03bb11.md`
- `tools/parity/test_x3_rex_events.py`
- `tools/parity/test_x3_bank03_successors.py`

## Open questions

- The boss name follows the X3 boss inventory and its verified $51 bridge. No independent in-game name is assigned to $3E. Static placement and the allocation path do not establish successful creation in a live encounter.
- The span addresses assume ordinary DB=$06 except where the patch reader explicitly selects $05. The shared byte is updated independently by each admitted child. No assumption is made that all three start together or every allocation succeeds.
- The consumer of $09FA, visible transfer timing and owner-slot reuse before the next check remain unresolved. The child tests activity and mode without comparing ID.
- The fixed actor supplies $1F5F bit 1 in two places. See x3-shared-03b0dc and test_x3_rex_window.py. On transition of its word from one to zero, $03:B193 writes 2 even while $51 is active. Independently $03:B1A5 writes 2 for an inactive body. The ordinary short test puts the last count and a zero control before an otherwise identical actor pass.
- In the longer --complete projection with stage $0A event 45, all four companions lose 473 updates while the fixed actor restricts the scan. After the sixth publication at t2273 the shared value is 3. At t2434 the fixed expiry precedes $3C:B47D, then all three children see mode 4 before decrement. At t2435 all four retire with each child still 140 visits from the next publication. The nine-request sequence assumes uninterrupted service and no stop signal.

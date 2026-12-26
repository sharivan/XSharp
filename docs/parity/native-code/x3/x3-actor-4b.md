# X3 — A linked column becomes a repeating falling obstacle

Static review of the X3 USA LoROM, SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Type 3 ID $4B uses slot $80:FAC5, bridge $80:FC7E and controller $05:C378. The four stage 01 native records also appear as original_object entries in X3/01.xlevel. Index 107 at (6656,2216), subtype $80, clears a shared mask. Index 108 at (6792,2264) uses bit $01 and attempts five children. Indices 110 at (7000,2216) and 112 at (7208,2216) use bits $02 and $04 and attempt four each. With all allocations successful, each column's highest child has integer Y 2024. A cleared bit initially creates a weapon-sensitive parent with vertically spaced children. After the parent's breakup it signals the children and sets the corresponding bit. Initialization with that bit already set chooses a falling body above the camera. The first wait is 30 updates. Repeat waits are 60 and start four pixels higher. These are functional descriptions, with no confirmed actor name.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$00 | 1 | Occupied byte. A successful child request increments it in a record whose first word was zero. | `05:C566`, `05:C56C` |
| Actor direct page | +$01 | 1 | Outer phase byte indexes the six bank-$05 words at $C37D. Phase zero initializes, two runs the active update and four releases the slot. | `05:C378`, `05:C3D7`, `05:C401`, `05:C466`, `05:C4EF`, `05:C50D`, `05:C597` |
| Actor direct page | +$02 | 1 | Action offset zero waits, two falls, four runs the burst, six manages the column and eight immediately returns. All entries are indexed by byte displacement. | `05:C431`, `05:C479`, `05:C4A7`, `05:C529`, `05:C545`, `05:C59C` |
| Actor direct page | +$03 | 1 | Local role. Zero is the falling form, one is the stationary parent, two is a new linked child and three is a child polling its owner. Gating follows the action update. | `05:C3DB`, `05:C409`, `05:C436`, `05:C460`, `05:C4E6`, `05:C4F6`, `05:C52C`, `05:C548`, `05:C5A1` |
| Actor direct page | +$05 | 2 | Integer X in pixels, copied to every linked child at the same horizontal location. The write leaves the fractional byte at +$04 alone. | `05:C5B3`, `05:C5B5` |
| Actor direct page | +$08 | 2 | Integer Y in pixels. A child receives the parent Y plus its accumulated vertical displacement. Camera-relative restarts only replace this word. | `05:C3C0`, `05:C485`, `05:C497`, `05:C519`, `05:C5AE`, `05:C5B0` |
| Actor direct page | +$0A | 1 | Actor ID. A linked child is also ID $4B and starts at phase two. It does not need to repeat phase zero. | `80:DD20`, `05:C571`, `05:C597` |
| Actor direct page | +$0B | 1 | Subtype. Bit 7 takes the reset exit. Otherwise the low seven bits test or accumulate shared progress. Bit zero adds a fifth child request when constructing a column. | `05:C389`, `05:C3B1`, `05:C3F2`, `05:C4F8`, `05:C4FA` |
| Actor direct page | +$0C | 2 | Optional placement offset used by the role-zero cleanup helper. The reset and linked-child paths jump past its external clear. | `05:C393`, `05:C55C`, `05:C560` |
| Actor direct page | +$0E | 1 | Bounds and submission flags. A zero result after the draw-window service only schedules removal for role zero. | `05:C44A`, `05:C44E`, `05:C450`, `05:C462` |
| Actor direct page | +$1A | 2 | Signed 8.8 horizontal velocity. The initial falling setup clears it. | `05:C3C4`, `05:C48E` |
| Actor direct page | +$1C | 2 | Signed upward 8.8 velocity. The repeated fall zeros this word without repeating full initialization. | `05:C3C2`, `05:C48E`, `05:C51B` |
| Actor direct page | +$1E | 1 | Vertical acceleration magnitude $40 or 64 subpixels per update squared. The movement helper subtracts it from upward velocity before applying velocity. | `05:C3CF`, `05:C48E` |
| Actor direct page | +$20 | 2 | Data-bank collision pointer. The standing parent uses $CC82. Children, the newly released parent and the falling form use $CC78. | `05:C3C9`, `05:C3E8`, `05:C509`, `05:C5BB` |
| Actor direct page | +$26 | 1 | Contact damage set to eight. The explicit player damage call only runs for role zero. | `05:C3A9`, `05:C446`, `05:C527`, `05:C592` |
| Actor direct page | +$27 | 1 | Health byte initialized to eight. The shared weapon scan tests the low seven bits. The special countdown path tests the entire byte for zero. | `05:C3A7`, `05:C41B`, `05:C43C`, `05:C525`, `05:C58F` |
| Actor direct page | +$28 | 1 | Receiver row $0F, replacing the initializer's $0E. The word at $06:E4C3 is $006C relative to $06:E4A5, selecting row $06:E511. | `05:C3A3`, `05:C43C`, `05:C588`, `05:C58A` |
| Actor direct page | +$2B | 1 | Terrain flags after resolution. The fall handler accepts any nonzero value as impact. | `05:C49D`, `05:C4A1`, `05:C4A3` |
| Actor direct page | +$2C | 1 | Set to $80 before the solid-overlap helpers, even on the linked children that skip later combat calls. | `05:C427`, `05:C429`, `05:C42D` |
| Actor direct page | +$30 | 1 | Incoming weapon inhibitor cleared on normal initialization and conditionally decremented by phases six and ten. | `05:C3AB`, `05:C415`, `05:C419` |
| Actor direct page | +$35 | 1 | Delay in active waiting updates. First wait $1E, subsequent waits $3C. The $1C stored at impact is not the count used by action four. | `05:C3D3`, `05:C473`, `05:C4AB`, `05:C521` |
| Actor direct page | +$36 | 1 | Scatter-request count, initialized to zero on lethal contact, terrain contact or a parent signal. Incremented before each service call until six. | `05:C458`, `05:C4AD`, `05:C4C0`, `05:C4DF`, `05:C541` |
| Actor direct page | +$37 | 1 | Remaining allocation attempts. Copies to a successful child before decrementing, but its later purpose in the child is unresolved. | `05:C3F0`, `05:C3FA`, `05:C574`, `05:C576`, `05:C5C4` |
| Linked child direct page | +$38 | 2 | Absolute low WRAM address of the parent record. The child reads the low byte at parent +$3A through this link. | `05:C536`, `05:C538`, `05:C5BE`, `05:C5BF` |
| Parent direct page | +$3A | 2 | Word used for temporary downward-axis displacement while allocating, subtracting 48 pixels per success. After setup both bytes are zero. The low byte later becomes $FF on release. | `05:C3EA`, `05:C3FC`, `05:C40B`, `05:C40D`, `05:C4F4`, `05:C538`, `05:C5A9`, `05:C5AB` |
| Absolute low WRAM | +$1E60 | 2 | Integer camera top used by the initial wait, repeat wait and both vertical motion bounds. | `05:C3B9`, `05:C47E`, `05:C494`, `05:C512` |
| Bank $7F WRAM | +$CD90 | 1 | Shared mask. A negative subtype clears all bits. Other records test the intersection with their low seven bits or merge those bits after breakup. | `05:C38F`, `05:C3AD`, `05:C4FC`, `05:C500` |
| Data bank $06 | $E2E8 | 5 | Explicit descriptor $13 at five-byte stride. It provides initial contact zero, HP ten and receiver $0E. The controller immediately overrides all three. The nominal $4B descriptor at $E400 has HP five and is bypassed here. | `05:C397`, `05:C399`, `05:C3A3`, `05:C3A7`, `05:C3A9` |
| Data bank $06 | $CC78 | 10 | Two five-byte records. The four leading bytes of each give zero center displacements and half-extents 18 by 20 then 22 by 24 pixels. | `05:C3C9`, `05:C509`, `05:C5BB` |
| Data bank $06 | $CC82 | 10 | Both five-byte parent records begin with zero offsets and extent bytes $18 and $E0. The shared box overlap uses unsigned byte sums for the half-extents. | `05:C3E8`, `05:C429`, `05:C43C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FC7F` | `78 C3 05` | encoded | `05:C378` | `80:FC7E` | The three-byte operand points directly to $05:C378. D is still the actor slot. |
| `05:C394` | `28 D9 02` | encoded | `02:D928` | `05:C393` | Clear local words +$00, +$02 and +$0E through $02:D928, bypassing the placement rearm at $02:D917. |
| `05:C39A` | `58 E1 02` | encoded | `02:E158` | `05:C399` | The alternate initializer masks A to a byte, indexes $06:E28E + 5*(A-1), zeroes motion words and restores byte widths. Here the record is $06:E2E8. |
| `05:C3E0` | `67 B9 04` | encoded | `04:B967` | `05:C3DF` | Initialize selector two via a long tail transfer. |
| `05:C3FD` | `64 C5` | `05` | `05:C564` | `05:C3FC` | Construct children synchronously. Any failed allocation consumes one attempt. |
| `05:C412` | `67 B9 04` | encoded | `04:B967` | `05:C411` | Initialize selector two for the parent. |
| `05:C42A` | `AE BF 04` | encoded | `04:BFAE` | `05:C429` | Resolve player displacement through the shared overlap path, subject to the helper's player-state gates. |
| `05:C42E` | `30 CA 04` | encoded | `04:CA30` | `05:C42D` | A second overlap call can set bits 7 and 6 of player $0A04, clearing bit 6 on a negative horizontal correction. |
| `05:C43D` | `74 CB 04` | encoded | `04:CB74` | `05:C43C` | Roles zero and one enter the shared incoming-weapon scan. Its gates include HP, +$30 and +$0E. |
| `05:C447` | `31 CB 04` | encoded | `04:CB31` | `05:C446` | Only role zero reaches this player or vehicle damage service. |
| `05:C44B` | `36 D6 02` | encoded | `02:D636` | `05:C44A` | Refresh visibility after the action and combat tests. The helper checks unsigned camera deltas plus 32 against 320 and 288. |
| `05:C453` | `4A B9 04` | encoded | `04:B94A` | `05:C452` | A visible instance advances animation through the tail call. |
| `05:C48C` | `E6 C4` | `05` | `05:C4E6` | `05:C48B` | For a negative difference, enter the role-specific finish directly, skipping the impact burst. |
| `05:C48F` | `F8 D6 02` | encoded | `02:D6F8` | `05:C48E` | The shared motion routine subtracts +$1E from upward velocity and subtracts the new velocity from Y. |
| `05:C49E` | `F7 C0 04` | encoded | `04:C0F7` | `05:C49D` | Resolve terrain through the current descriptor. |
| `05:C4B2` | `2B 80 01` | encoded | `01:802B` | `05:C4B1` | Request the shared impact notification. |
| `05:C4BC` | `A2 D5 04` | encoded | `04:D5A2` | `05:C4BB` | Invoke the shake service with A=$20, X=2 and Y=1. It sets bit 1 of $1E88. |
| `05:C4E2` | `FB D6 04` | encoded | `04:D6FB` | `05:C4E1` | The helper draws independent masked offsets, giving -23 through +8 on each axis, and attempts an ID two effect in the small-object pool. |
| `05:C551` | `67 B9 04` | encoded | `04:B967` | `05:C550` | Initialize selector two. The parent flag is first polled on a later action pass. |
| `05:C55D` | `17 D9 02` | encoded | `02:D917` | `05:C55C` | If +$0C is nonzero, clear the placement byte at that offset in bank $7E, then release the local record. |
| `05:C561` | `28 D9 02` | encoded | `02:D928` | `05:C560` | Clear the local slot header and +$0E without rearming a map placement. |
| `05:C567` | `A7 D8 02` | encoded | `02:D8A7` | `05:C566` | $02:D8A7 scans 15 slots in $40-byte steps from $0D18 up to but excluding $10D8. A zero word at +$00 gives Z set and a 16-bit slot base in X, with A narrowed to a byte. |
| `80:FAC5` | `7E FC` | `80` | `80:FC7E` | `80:DD24` | ID $4B selects word $FA2F + 2*$4B using program bank $80. |
| `05:C37D` | `89 C3` | `05` | `05:C389` | `05:C37A` | Outer phase $00, Treat a negative subtype as a mask reset, independent of its low bits. |
| `05:C37F` | `25 C4` | `05` | `05:C425` | `05:C37A` | Outer phase $02, Main active handler. Resolve solid contact before processing the action, combat and visibility. |
| `05:C381` | `58 C5` | `05` | `05:C558` | `05:C37A` | Outer phase $04, Phase-four cleanup of role zero. |
| `05:C383` | `15 C4` | `05` | `05:C415` | `05:C37A` | Outer phase $06, Outer phases six and ten share a countdown check before active processing. |
| `05:C385` | `21 C4` | `05` | `05:C421` | `05:C37A` | Outer phase $08, Phase eight restores active phase two and falls through. |
| `05:C387` | `15 C4` | `05` | `05:C415` | `05:C37A` | Outer phase $0A, Outer phases six and ten share a countdown check before active processing. |
| `05:C469` | `73 C4` | `05` | `05:C473` | `05:C433` | Active action $00, Wait above the camera before falling. |
| `05:C46B` | `7C C4` | `05` | `05:C47C` | `05:C433` | Active action $02, Check whether the body already passed the lower threshold before integrating. |
| `05:C46D` | `C0 C4` | `05` | `05:C4C0` | `05:C433` | Active action $04, Request one scattered effect on each of the first six action-four passes. |
| `05:C46F` | `2C C5` | `05` | `05:C52C` | `05:C433` | Active action $06, Action six either idles the stationary parent, starts a child or polls the parent's release flag. |
| `05:C471` | `55 C5` | `05` | `05:C555` | `05:C433` | Active action $08, No-op action offset eight in the observed table. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DD20

Use the current actor's ID as a byte index into program-bank words. The ordinary $80:DCC0 loop walks $0D18 through $1098 at stride $40 and sets byte indexes at $80:DCC6.

```asm
; Source    M   X   Instruction       Interpretation
80:DD20   8   8   LDA $0A           ; Read ID $4B from direct page +$0A.
80:DD22   8   8   ASL A             ; Double it to reach byte offset $96.
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Tail-jump through the bank $80 directory. The indexed word at $80:FAC5 holds $FC7E.
```

### 80:FC7E

Type 3 bridge for ID $4B.

```asm
; Source    M   X   Instruction       Interpretation
80:FC7E   8   8   JSL $05C378       ; The three-byte operand points directly to $05:C378. D is still the actor slot.
80:FC82   8   8   RTS               ; Return to the actor loop after the controller's long return.
```

### 05:C378

Select one of six phase entries with byte registers inherited from the bank $80 walker.

```asm
; Source    M   X   Instruction       Interpretation
05:C378   8   8   LDX $01           ; Phase is already a byte offset, with known values 0,2,4,6,8 and $0A.
05:C37A   8   8   JMP ($C37D,X)     ; Use program bank $05 for the word table at $C37D. Entries six and ten share code.
```

### 05:C389

Treat a negative subtype as a mask reset, independent of its low bits.

```asm
; Source    M   X   Instruction       Interpretation
05:C389   8   8   LDA $0B           ; Read the subtype as a byte.
05:C38B   8   8   BPL $05:C397      ; Bit 7 clear enters ordinary initialization.
05:C38D   8   8   LDA #$00
05:C38F   8   8   STA $7FCD90       ; The stage's $80 marker clears the full shared byte, not just one bit.
05:C393   8   8   JML $02D928       ; Clear local words +$00, +$02 and +$0E through $02:D928, bypassing the placement rearm at $02:D917.
```

### 05:C397

Initialize a nonnegative subtype, then enter the falling form when its shared bit is already set.

```asm
; Source    M   X   Instruction       Interpretation
05:C397   8   8   LDA #$13          ; Pass explicit descriptor ID $13 rather than the actor ID in +$0A.
05:C399   8   8   JSL $02E158       ; The alternate initializer masks A to a byte, indexes $06:E28E + 5*(A-1), zeroes motion words and restores byte widths. Here the record is $06:E2E8.
05:C39D   8   8   LDA #$06
05:C39F   8   8   STA $12           ; Set local class six.
05:C3A1   8   8   LDA #$0F
05:C3A3   8   8   STA $28           ; Override receiver selection with row $0F.
05:C3A5   8   8   LDA #$08
05:C3A7   8   8   STA $27           ; Set HP to eight.
05:C3A9   8   8   STA $26           ; Also set contact damage to eight.
05:C3AB   8   8   STZ $30           ; Clear the local weapon inhibitor.
05:C3AD   8   8   LDA $7FCD90       ; Read the shared stage byte through a long address.
05:C3B1   8   8   AND $0B           ; Test the intersection with this instance's subtype bits.
05:C3B3   8   8   AND #$7F
05:C3B5   8   8   BEQ $05:C3E3      ; A zero result selects the linked-column path.
05:C3B7   8   8   REP #$20
05:C3B9  16   8   LDA $1E60
05:C3BC  16   8   SEC
05:C3BD  16   8   SBC #$0018        ; Subtract 24 from the current camera top.
05:C3C0  16   8   STA $08           ; Assign only the integer Y word. The slot fraction survives.
05:C3C2  16   8   STZ $1C           ; Clear vertical and horizontal velocity as words.
05:C3C4  16   8   STZ $1A
05:C3C6  16   8   LDA #$CC78
05:C3C9  16   8   STA $20           ; Point to the paired descriptor at $06:CC78.
05:C3CB  16   8   SEP #$20
05:C3CD   8   8   LDA #$40
05:C3CF   8   8   STA $1E           ; Set downward acceleration magnitude to 64 subpixels per update squared.
05:C3D1   8   8   LDA #$1E
05:C3D3   8   8   STA $35           ; First countdown is 30.
05:C3D5   8   8   LDA #$02
05:C3D7   8   8   STA $01           ; Enter active phase two.
05:C3D9   8   8   STZ $02           ; Select waiting action zero.
05:C3DB   8   8   STZ $03           ; Role zero denotes the independently falling body.
05:C3DD   8   8   LDA #$02
05:C3DF   8   8   JML $04B967       ; Initialize selector two via a long tail transfer.
```

### 05:C3E3

A clear mask bit creates the stationary parent and attempts to build its column.

```asm
; Source    M   X   Instruction       Interpretation
05:C3E3   8   8   REP #$20
05:C3E5  16   8   LDA #$CC82
05:C3E8  16   8   STA $20           ; Use $06:CC82 for the parent descriptor.
05:C3EA  16   8   STZ $3A           ; Clear both bytes of the running vertical displacement.
05:C3EC  16   8   SEP #$20
05:C3EE   8   8   LDA #$04
05:C3F0   8   8   STA $37           ; Start with four allocation attempts.
05:C3F2   8   8   LDA $0B
05:C3F4   8   8   BIT #$01
05:C3F6   8   8   BEQ $05:C3FC      ; Keep four unless the subtype contains bit zero.
05:C3F8   8   8   LDA #$05
05:C3FA   8   8   STA $37           ; With bit zero set, use five attempts.
05:C3FC   8   8   JSR $C564         ; Construct children synchronously. Any failed allocation consumes one attempt.
05:C3FF   8   8   LDA #$02
05:C401   8   8   STA $01           ; Store active phase two.
05:C403   8   8   LDA #$06
05:C405   8   8   STA $02           ; Action six handles the parent and its linked children.
05:C407   8   8   LDA #$01
05:C409   8   8   STA $03           ; Mark the originating record as role one.
05:C40B   8   8   STZ $3A           ; Clear both displacement bytes after the loop. Children now poll the low byte as a release flag.
05:C40D   8   8   STZ $3B
05:C40F   8   8   LDA #$02
05:C411   8   8   JML $04B967       ; Initialize selector two for the parent.
```

### 05:C415

Outer phases six and ten share a countdown check before active processing.

```asm
; Source    M   X   Instruction       Interpretation
05:C415   8   8   LDA $30
05:C417   8   8   BEQ $05:C41F      ; A zero +$30 skips both the decrement and the HP check.
05:C419   8   8   DEC $30           ; Decrement a nonzero inhibitor.
05:C41B   8   8   LDA $27
05:C41D   8   8   BEQ $05:C456      ; A zero HP byte now branches directly to breakup setup.
05:C41F   8   8   BRA $05:C425      ; Otherwise process the active action without writing phase two here.
```

### 05:C421

Phase eight restores active phase two and falls through.

```asm
; Source    M   X   Instruction       Interpretation
05:C421   8   8   LDA #$02
05:C423   8   8   STA $01           ; Phase eight alone enters at this store. Phase two starts at $C425.
```

### 05:C425

Main active handler. Resolve solid contact before processing the action, combat and visibility.

```asm
; Source    M   X   Instruction       Interpretation
05:C425   8   8   LDA #$80
05:C427   8   8   STA $2C           ; Set bit 7 of the actor's contact flags before resolving solid overlap.
05:C429   8   8   JSL $04BFAE       ; Resolve player displacement through the shared overlap path, subject to the helper's player-state gates.
05:C42D   8   8   JSL $04CA30       ; A second overlap call can set bits 7 and 6 of player $0A04, clearing bit 6 on a negative horizontal correction.
05:C431   8   8   LDX $02           ; Read the current action after the solid-object checks.
05:C433   8   8   JSR ($C469,X)     ; Call a program-bank word indexed by the unscaled action offset.
05:C436   8   8   LDA $03           ; Test the role after the action. An action can change it immediately.
05:C438   8   8   CMP #$02
05:C43A   8   8   BPL $05:C44A      ; BPL tests the sign of role minus two. For roles 0-3, both child roles skip the two combat calls.
05:C43C   8   8   JSL $04CB74       ; Roles zero and one enter the shared incoming-weapon scan. Its gates include HP, +$30 and +$0E.
05:C440   8   8   BMI $05:C456      ; A negative response skips player damage and queues breakup.
05:C442   8   8   LDA $03
05:C444   8   8   BNE $05:C44A      ; The stationary parent skips the direct player damage call.
05:C446   8   8   JSL $04CB31       ; Only role zero reaches this player or vehicle damage service.
05:C44A   8   8   JSL $02D636       ; Refresh visibility after the action and combat tests. The helper checks unsigned camera deltas plus 32 against 320 and 288.
05:C44E   8   8   LDA $0E
05:C450   8   8   BEQ $05:C460      ; A rejected position enters the role-specific retirement test.
05:C452   8   8   JML $04B94A       ; A visible instance advances animation through the tail call.
```

### 05:C456

Start the breakup action after the negative weapon response or auxiliary zero-HP branch.

```asm
; Source    M   X   Instruction       Interpretation
05:C456   8   8   STZ $35           ; Clear the local delay byte.
05:C458   8   8   STZ $36           ; Reset the burst counter.
05:C45A   8   8   LDA #$04
05:C45C   8   8   STA $02           ; Select action four for a later dispatch.
05:C45E   8   8   BRA $05:C44A      ; Rejoin the visibility test without executing the burst immediately.
```

### 05:C460

A failed draw-window test requests removal for role zero only.

```asm
; Source    M   X   Instruction       Interpretation
05:C460   8   8   LDA $03
05:C462   8   8   BNE $05:C468      ; Parent and linked roles retain their phase on this branch.
05:C464   8   8   LDA #$04
05:C466   8   8   STA $01           ; Role zero schedules phase-four cleanup.
05:C468   8   8   RTL               ; Return directly to the bank $80 bridge.
```

### 05:C473

Wait above the camera before falling.

```asm
; Source    M   X   Instruction       Interpretation
05:C473   8   8   DEC $35           ; Decrement the byte once per waiting action.
05:C475   8   8   BNE $05:C47B      ; Retain action zero until it reaches zero.
05:C477   8   8   LDA #$02
05:C479   8   8   STA $02           ; Set action two without integrating on this pass.
05:C47B   8   8   RTS
```

### 05:C47C

Check whether the body already passed the lower threshold before integrating.

```asm
; Source    M   X   Instruction       Interpretation
05:C47C   8   8   REP #$20
05:C47E  16   8   LDA $1E60
05:C481  16   8   CLC
05:C482  16   8   ADC #$00F0        ; Use camera top plus 240 pixels.
05:C485  16   8   CMP $08
05:C487  16   8   SEP #$20
05:C489   8   8   BPL $05:C48E      ; A nonnegative 16-bit difference includes equality and allows movement.
05:C48B   8   8   JMP $C4E6         ; For a negative difference, enter the role-specific finish directly, skipping the impact burst.
```

### 05:C48E

A falling body accelerates before movement. Test terrain only after it descends below the camera top.

```asm
; Source    M   X   Instruction       Interpretation
05:C48E   8   8   JSL $02D6F8       ; The shared motion routine subtracts +$1E from upward velocity and subtracts the new velocity from Y.
05:C492   8   8   REP #$20
05:C494  16   8   LDA $1E60
05:C497  16   8   CMP $08           ; Compare camera top with the updated integer Y.
05:C499  16   8   SEP #$20
05:C49B   8   8   BPL $05:C47B      ; Skip terrain while the difference is nonnegative, including equality.
05:C49D   8   8   JSL $04C0F7       ; Resolve terrain through the current descriptor.
05:C4A1   8   8   LDA $2B
05:C4A3   8   8   BEQ $05:C47B      ; Any nonzero +$2B qualifies. This handler does not mask for a particular wall or floor.
05:C4A5   8   8   LDA #$04
05:C4A7   8   8   STA $02           ; Switch to action four.
05:C4A9   8   8   LDA #$1C
05:C4AB   8   8   STA $35           ; Store $1C in +$35. The action below uses +$36 for its six attempts.
05:C4AD   8   8   STZ $36           ; Start the burst counter at zero.
05:C4AF   8   8   LDA #$31
05:C4B1   8   8   JSL $01802B       ; Request the shared impact notification.
05:C4B5   8   8   LDA #$20
05:C4B7   8   8   LDX #$02
05:C4B9   8   8   LDY #$01
05:C4BB   8   8   JSL $04D5A2       ; Invoke the shake service with A=$20, X=2 and Y=1. It sets bit 1 of $1E88.
05:C4BF   8   8   RTS
```

### 05:C4C0

Request one scattered effect on each of the first six action-four passes.

```asm
; Source    M   X   Instruction       Interpretation
05:C4C0   8   8   LDA $36
05:C4C2   8   8   CMP #$06
05:C4C4   8   8   BPL $05:C4E6      ; For counts zero through five continue here. Count six reaches the role-specific finish on its own pass.
05:C4C6   8   8   REP #$20
05:C4C8  16   8   LDA #$FFE9
05:C4CB  16   8   STA $0000         ; Set the horizontal base displacement to -23.
05:C4CE  16   8   STA $0002         ; Use the same vertical displacement.
05:C4D1  16   8   LDA #$001F
05:C4D4  16   8   STA $0004         ; Store horizontal random mask $001F.
05:C4D7  16   8   STA $0006         ; Store the vertical mask as well.
05:C4DA  16   8   SEP #$20
05:C4DC   8   8   STZ $0008         ; Clear the helper's cadence mask, so none of these requests are filtered by its $09CC test.
05:C4DF   8   8   INC $36           ; Count the attempt before the effect allocation.
05:C4E1   8   8   JSL $04D6FB       ; The helper draws independent masked offsets, giving -23 through +8 on each axis, and attempts an ID two effect in the small-object pool.
05:C4E5   8   8   RTS
```

### 05:C4E6

Choose the post-breakup path by role.

```asm
; Source    M   X   Instruction       Interpretation
05:C4E6   8   8   LDA $03
05:C4E8   8   8   BEQ $05:C510      ; Role zero resets its fall above the camera.
05:C4EA   8   8   DEC A
05:C4EB   8   8   BEQ $05:C4F2      ; Role one publishes a completion flag and changes form.
05:C4ED   8   8   LDA #$04
05:C4EF   8   8   STA $01           ; Remaining roles schedule local cleanup through phase four.
05:C4F1   8   8   RTS
```

### 05:C4F2

A broken column publishes the parent flag, sets its shared bit and asks to initialize again.

```asm
; Source    M   X   Instruction       Interpretation
05:C4F2   8   8   LDA #$FF
05:C4F4   8   8   STA $3A           ; Set parent +$3A to $FF for children observing this slot.
05:C4F6   8   8   STZ $03           ; Switch the parent's role to zero before the outer post-action checks.
05:C4F8   8   8   LDA $0B
05:C4FA   8   8   AND #$7F          ; Keep only subtype bits 0-6.
05:C4FC   8   8   ORA $7FCD90       ; Merge existing bits to preserve the other columns.
05:C500   8   8   STA $7FCD90       ; Publish the result to $7F:CD90.
05:C504   8   8   REP #$20
05:C506  16   8   LDA #$CC78
05:C509  16   8   STA $20           ; Replace the large parent descriptor with $CC78.
05:C50B  16   8   SEP #$20
05:C50D   8   8   STZ $01           ; Reset phase to zero. The outer routine still checks combat and visibility, so offscreen retirement can supersede reinitialization.
05:C50F   8   8   RTS
```

### 05:C510

Reset the independent falling form for another pass.

```asm
; Source    M   X   Instruction       Interpretation
05:C510   8   8   REP #$20
05:C512  16   8   LDA $1E60
05:C515  16   8   SEC
05:C516  16   8   SBC #$001C        ; Use camera top minus 28 instead of the first entry's minus 24.
05:C519  16   8   STA $08           ; Replace integer Y without clearing its fraction.
05:C51B  16   8   STZ $1C           ; Zero the word velocity, retaining the earlier acceleration.
05:C51D  16   8   SEP #$20
05:C51F   8   8   LDA #$3C
05:C521   8   8   STA $35           ; Load the longer 60-update wait.
05:C523   8   8   LDA #$08
05:C525   8   8   STA $27           ; Restore eight HP.
05:C527   8   8   STA $26           ; Restore contact damage eight.
05:C529   8   8   STZ $02           ; Select the waiting action.
05:C52B   8   8   RTS
```

### 05:C52C

Action six either idles the stationary parent, starts a child or polls the parent's release flag.

```asm
; Source    M   X   Instruction       Interpretation
05:C52C   8   8   LDA $03
05:C52E   8   8   DEC A
05:C52F   8   8   BEQ $05:C554      ; Role one returns immediately.
05:C531   8   8   DEC A
05:C532   8   8   BEQ $05:C548      ; Role two performs its one-time setup.
05:C534   8   8   REP #$10
05:C536   8  16   LDX $38           ; In role three load the parent address with a wide index.
05:C538   8  16   LDA $003A,X       ; Read the parent's low +$3A byte with byte A. No lifetime or ID comparison precedes this read.
05:C53B   8  16   SEP #$10
05:C53D   8   8   BEQ $05:C554      ; A zero flag leaves the child waiting.
05:C53F   8   8   STZ $35           ; Clear the delay and burst count after the signal.
05:C541   8   8   STZ $36
05:C543   8   8   LDA #$04
05:C545   8   8   STA $02           ; Switch to action four without changing the child role.
05:C547   8   8   RTS
```

### 05:C548

Initialize a newly allocated linked child.

```asm
; Source    M   X   Instruction       Interpretation
05:C548   8   8   INC $03           ; Increment role two to three.
05:C54A   8   8   LDA #$06
05:C54C   8   8   STA $12           ; Set class six.
05:C54E   8   8   LDA #$02
05:C550   8   8   JSL $04B967       ; Initialize selector two. The parent flag is first polled on a later action pass.
05:C554   8   8   RTS
```

### 05:C555

No-op action offset eight in the observed table.

```asm
; Source    M   X   Instruction       Interpretation
05:C555   8   8   SEP #$20          ; Set byte A and return. No assignment to this action was found in the controller.
05:C557   8   8   RTS
```

### 05:C558

Phase-four cleanup of role zero.

```asm
; Source    M   X   Instruction       Interpretation
05:C558   8   8   LDA $03
05:C55A   8   8   BNE $05:C560      ; Nonzero roles use the local-only cleanup.
05:C55C   8   8   JML $02D917       ; If +$0C is nonzero, clear the placement byte at that offset in bank $7E, then release the local record.
```

### 05:C560

Release a nonzero-role object.

```asm
; Source    M   X   Instruction       Interpretation
05:C560   8   8   JML $02D928       ; Clear the local slot header and +$0E without rearming a map placement.
```

### 05:C564

Attempt to create one linked child per remaining count in the ordinary enemy pool.

```asm
; Source    M   X   Instruction       Interpretation
05:C564   8   8   REP #$10          ; Widen indexes before allocation.
05:C566   8  16   JSL $02D8A7       ; $02:D8A7 scans 15 slots in $40-byte steps from $0D18 up to but excluding $10D8. A zero word at +$00 gives Z set and a 16-bit slot base in X, with A narrowed to a byte.
05:C56A   8  16   BNE $05:C5C2      ; A full pool skips all child writes and the Y displacement update, but still decrements the attempt count.
05:C56C   8  16   INC $0000,X       ; Claim the selected record.
05:C56F   8  16   LDA #$4B
05:C571   8  16   STA $000A,X       ; Give the child the same ID $4B.
05:C574   8  16   LDA $37
05:C576   8  16   STA $0037,X       ; Copy the current pre-decrement attempt count.
05:C579   8  16   LDA $18
05:C57B   8  16   STA $0018,X       ; Copy the parent's +$18 byte.
05:C57E   8  16   LDA $16
05:C580   8  16   STA $0016,X       ; Copy +$16.
05:C583   8  16   LDA $11
05:C585   8  16   STA $0011,X       ; Copy live flags.
05:C588   8  16   LDA $28
05:C58A   8  16   STA $0028,X       ; Copy the receiver row.
05:C58D   8  16   LDA #$08
05:C58F   8  16   STA $0027,X       ; Initialize HP and contact damage to eight.
05:C592   8  16   STA $0026,X
05:C595   8  16   LDA #$02
05:C597   8  16   STA $0001,X       ; Set phase two, bypassing the normal subtype initializer.
05:C59A   8  16   LDA #$06
05:C59C   8  16   STA $0002,X       ; Set linked action six.
05:C59F   8  16   LDA #$02
05:C5A1   8  16   STA $0003,X       ; Mark the new child as role two.
05:C5A4   8  16   REP #$21          ; Widen A and clear carry together.
05:C5A6  16  16   LDA #$FFD0
05:C5A9  16  16   ADC $3A           ; Subtract 48 from the signed displacement for each successful allocation.
05:C5AB  16  16   STA $3A           ; Accumulate this word in the parent, not the child.
05:C5AD  16  16   CLC
05:C5AE  16  16   ADC $08           ; Add the parent integer Y.
05:C5B0  16  16   STA $0008,X       ; Store the child's integer Y only.
05:C5B3  16  16   LDA $05
05:C5B5  16  16   STA $0005,X       ; Copy the parent's integer X without overwriting the slot fraction.
05:C5B8  16  16   LDA #$CC78
05:C5BB  16  16   STA $0020,X       ; Set the smaller descriptor $CC78.
05:C5BE  16  16   TDC               ; Fetch the parent direct-page base in A.
05:C5BF  16  16   STA $0038,X       ; Store that address in the child's +$38 word.
05:C5C2  16  16   SEP #$30          ; Restore both byte widths. On a failed request A is already eight bits.
05:C5C4   8   8   DEC $37           ; Consume one trial in either case.
05:C5C6   8   8   BNE $05:C564      ; Repeat until the byte reaches zero.
05:C5C8   8   8   RTS
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `XSharp.LevelSandbox/Assets/Levels/X3/01.xlevel`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/StageProgress.cs`
- `XSharp.Enemies.X3/Roster.cs`
- `docs/enemies/native/x3-weapon-scan.md`

## Open questions

- Source placements and packaged entities are verified independently of gameplay. The generic loader admits these records through StageObjectEnabled and AddObjectEvent. No $4B mapping was found in the inspected X3 roster, its definition metadata or the BaseEngine fallback switch. An optional external content provider, actual spawn order and runtime behavior were not tested.
- The mask at $7F:CD90 also appears outside this controller. Persistence across scene changes, the reachability of the auxiliary outer states and the circumstances of each reset require a trace. No child-generation check protects the raw parent pointer. The order in which a child observes a reused slot has not been measured.
- The two descriptor addresses are data-bank offsets interpreted under DBR $06. Common collision and effect helpers are summarized at the call sites. Their per-material outcomes, resource availability, individual player damage and exact visibility during camera changes are unverified. The six effect attempts are independent of the $1C written at impact. A successful effect allocation is not guaranteed.

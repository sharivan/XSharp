# X3 — Carry Arm carrier and attachment retire with different effect orders

$07:A22D (headerless file offset $03A22D). Enemy $0A has two independent producers in the $20-byte pool. For role and parameter both zero, $07:A275 (file $03A275) rolls pickup row two and requests a centered effect. The carrier then calls $07:A22D for five fragments. A destroyed attachment takes $07:A254 (file $03A254) after two offset effects and does not roll for an item here. D is the body being processed, DBR=$06. The carrier fragment entry is M8/X8. The attachment entry is M8/X16.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Body D | +$02 | 1 | Retirement role. Zero and parameter zero admit the carrier batch. | `07:A288`, `07:A296`, `07:A29C` |
| Body D | +$0B | 1 | Parameter zero only for this carrier route. | `07:A28C` |
| Attachment D | +$1A | 2 | Carrier pointer used before reservation. | `07:A180` |
| Carrier X | +$35 | 1 | Bit six signals attachment destruction. | `07:A182`, `07:A185`, `07:A187` |
| Page zero | $0000 | 2 | Priority and orientation mask source. Both of the latter’s high bits are clear. | `07:A232`, `07:A237`, `07:A259`, `07:A25E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:A291` | `75 A2` | `07` | `07:A275` | `07:A290` | Reward and center. |
| `07:A294` | `2D A2` | `07` | `07:A22D` | `07:A293` | Five fragments. |
| `07:A2A0` | `28 D9 02` | encoded | `02:D928` | `07:A29F` | Release. |
| `07:A27A` | `E5 D5 04` | encoded | `04:D5E5` | `07:A279` | Pickup roll. |
| `07:A27E` | `E0 D6 04` | encoded | `04:D6E0` | `07:A27D` | Center and command. |
| `07:A284` | `00 80 01` | encoded | `01:8000` | `07:A283` | Repeat command. |
| `07:A19A` | `D5 DE 02` | encoded | `02:DED5` | `07:A199` | First offset. |
| `07:A1A1` | `D5 DE 02` | encoded | `02:DED5` | `07:A1A0` | Second offset. |
| `07:A1A7` | `54 A2` | `07` | `07:A254` | `07:A1A6` | Four fragments. |
| `07:A23D` | `C0 D9 02` | encoded | `02:D9C0` | `07:A23C` | One direct $2B request. |
| `07:A241` | `C0 D9 02` | encoded | `02:D9C0` | `07:A240` | One direct $2B request. |
| `07:A247` | `C0 D9 02` | encoded | `02:D9C0` | `07:A246` | One direct $2B request. |
| `07:A24B` | `C0 D9 02` | encoded | `02:D9C0` | `07:A24A` | One direct $2B request. |
| `07:A24F` | `C0 D9 02` | encoded | `02:D9C0` | `07:A24E` | One direct $2B request. |
| `07:A264` | `C0 D9 02` | encoded | `02:D9C0` | `07:A263` | One direct $2B request. |
| `07:A268` | `C0 D9 02` | encoded | `02:D9C0` | `07:A267` | One direct $2B request. |
| `07:A26C` | `C0 D9 02` | encoded | `02:D9C0` | `07:A26B` | One direct $2B request. |
| `07:A270` | `C0 D9 02` | encoded | `02:D9C0` | `07:A26F` | One direct $2B request. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:A288

First retirement visit.

```asm
; Source    M   X   Instruction       Interpretation
07:A288   8   8   LDA $02
07:A28A   8   8   BNE $07:A299      ; A nonzero role bypasses both producers.
07:A28C   8   8   LDA $0B
07:A28E   8   8   BNE $07:A296      ; A nonzero parameter also suppresses the pair. Advance to role one in either case with initial role zero.
07:A290   8   8   JSR $A275         ; Reward attempt, first command, centered request and repeated command.
07:A293   8   8   JSR $A22D         ; The remaining capacity determines how many of the five fragments can be reserved.
07:A296   8   8   INC $02
07:A298   8   8   RTL
```

### 07:A299

Second visit.

```asm
; Source    M   X   Instruction       Interpretation
07:A299   8   8   DEC A
07:A29A   8   8   BNE $07:A29F
07:A29C   8   8   INC $02           ; Role one advances to two without repeating the requests.
07:A29E   8   8   RTL
```

### 07:A29F

Final visit.

```asm
; Source    M   X   Instruction       Interpretation
07:A29F   8   8   JML $02D928       ; Role two or greater goes to the local header clear.
```

### 07:A275

Carrier reward and centered request.

```asm
; Source    M   X   Instruction       Interpretation
07:A275   8   8   SEP #$30
07:A277   8   8   LDA #$02
07:A279   8   8   JSL $04D5E5       ; Row two weights are 190 empty, 42 small health and 24 large health. Item slots and small effects are independent.
07:A27D   8   8   JSL $04D6E0       ; This helper sends command $23 to $01:8000 and then attempts the $02 effect at the carrier center.
07:A281   8   8   LDA #$23
07:A283   8   8   JSL $018000       ; Repeat command $23 even if allocation failed.
07:A287   8   8   RTS
```

### 07:A22D

Carrier fragment requests.

```asm
; Source    M   X   Instruction       Interpretation
07:A22D   8   8   PHP
07:A22E   8   8   SEP #$20
07:A230   8   8   LDA $12
07:A232   8   8   STA $0000         ; Pass the parent priority and an orientation source with both high bits zero.
07:A235   8   8   LDA #$2B
07:A237   8   8   STA $0001
07:A23A   8   8   LDA #$03
07:A23C   8   8   JSL $02D9C0       ; First selector three. A successful direct allocator returns the selector in low A.
07:A240   8   8   JSL $02D9C0       ; Reuse A. A prior refusal returns one, but the same full pool refuses the next scan as well.
07:A244   8   8   LDA #$04          ; Reload selector four for the final three requests.
07:A246   8   8   JSL $02D9C0
07:A24A   8   8   JSL $02D9C0
07:A24E   8   8   JSL $02D9C0
07:A252   8   8   PLP               ; Restore P, including carry. No orientation draws were made. A, X and Y are scratch.
```

### 07:A253

Return to the retirement handler.

```asm
; Source    M   X   Instruction       Interpretation
07:A253   8   8   RTS               ; M8/X8 as saved.
```

### 07:A17E

Attachment destruction.

```asm
; Source    M   X   Instruction       Interpretation
07:A17E   8   8   REP #$10          ; Force wide indexes. The $07:A15F branch arrives with X16, while $07:A1B0 and $07:A1C9 can enter with byte indexes.
07:A180   8  16   LDX $1A           ; Dereference the carrier through the attachment pointer.
07:A182   8  16   LDA $0035,X
07:A185   8  16   ORA #$40
07:A187   8  16   STA $0035,X       ; Preserve remaining signal bits and set bit six.
07:A18A   8  16   LDA #$06
07:A18C   8  16   STA $03           ; Set attachment substep six before the effects.
07:A18E   8  16   LDA #$02
07:A190   8  16   JSL $04B967
07:A194   8  16   REP #$20
07:A196  16  16   LDA #$0FF0
07:A199  16  16   JSL $02DED5       ; Signed byte pair −16 and +15. Reserve first, then send command $23.
07:A19D  16  16   LDA #$1010
07:A1A0  16  16   JSL $02DED5       ; Signed pair +16 and +16. The second command attempt does not require allocation success.
07:A1A4  16  16   SEP #$20
07:A1A6   8  16   JSR $A254         ; A is narrow and indexes remain wide at this near call.
07:A1A9   8  16   RTL
```

### 07:A254

Attachment fragment requests.

```asm
; Source    M   X   Instruction       Interpretation
07:A254   8  16   PHP
07:A255   8  16   SEP #$20
07:A257   8  16   LDA $12
07:A259   8  16   STA $0000         ; Use the attachment priority and unflipped inherited flags.
07:A25C   8  16   LDA #$2B
07:A25E   8  16   STA $0001
07:A261   8  16   LDA #$06
07:A263   8  16   JSL $02D9C0       ; Selector six reused across four direct requests, all from the same small pool as the paired effects.
07:A267   8  16   JSL $02D9C0
07:A26B   8  16   JSL $02D9C0
07:A26F   8  16   JSL $02D9C0
07:A273   8  16   PLP               ; Preserve entry flags and widths even if the last allocator refused.
```

### 07:A274

Return to the attachment.

```asm
; Source    M   X   Instruction       Interpretation
07:A274   8  16   RTS               ; M8/X16 here. Neither helper changes owner D or DBR.
```

## Sources

- `docs/parity/native-code/x3/x3-actor-0a.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-07caac.md`
- `docs/parity/native-code/x3/x3-actor-hamma-hamma.md`
- `docs/parity/native-code/x3/x3-pool-f527-02.md`
- `XSharp.Enemies.X3/Enemies/Functional/CarryArmPayload.cs`
- `XSharp.Enemies.X3/Enemies/Functional/X3WeaponDrops.cs`

## Open questions

- Regression. Vary free capacity from zero through six. Verify the admitted prefix, both command sites and the absence of orientation draws. For assembly $14, selector three, four or six initializes image low bits 17, 18 or 20. Each allocated fragment draws two velocities only on its first small-pool dispatch.
- CarryArmPayload models the carrier and attachment logically and overrides DropItems with an empty method. The placed payload has separate combat controls. Compare retirement of the logical transport with the native carrier’s conditional roll, preserving the distinction between the enemy and projectile slots.
- The tests isolate the destruction and retirement entries and intercept CPU command calls. The number of native carriers naturally reaching role zero at removal remains unmeasured.

# X3 — Dynamic background rise and camera ascent

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. All 673 type 2 and 559 type 3 records in the fourteen primary streams and the alternate stream matched package metadata. No type 2 placement uses ID $20. Stage 13 places actor $5E once. A conditional $5E to $5F to $60 sequence offers a route to dynamic event $20 at (1920, 2624). The creator retries a full event pool. After a duplicate check the event schedules a background transfer and makes one attempt to allocate actor $2E. It increments secondary Y on 247 of 248 running dispatches, moves both vertical camera bounds until the updated bottom equals $0600, then waits for player X at least $0900 before scheduling release.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 record at D | +$00 | 1 | Active byte. The allocator tests a full header word while the normal dispatcher checks only this byte. | `02:D892`, `05:A2B1`, `80:DB65`, `02:D92A` |
| Type 2 record at D | +$01 | 1 | Even offsets 0 for setup, 2 for running and 4 for removal. | `39:C0CD`, `39:C0FE`, `39:C18A` |
| Type 2 record at D | +$02 | 1 | Even substate offsets 0 for motion, 2 for bound changes and 4 for the X threshold. | `39:C100`, `39:C126`, `39:C14D`, `39:C173` |
| Type 2 record at D | +$03 | 1 | Counter initialized to 248. The last decrement only changes substate. | `39:C104`, `39:C132` |
| Type 2 record at D | +$05 | 2 | Integer placement X, 1920. The body compares player X against 2304 instead. | `05:A2C1`, `39:C17E` |
| Type 2 record at D | +$08 | 2 | Integer placement Y, 2624. No use in the running scroll operations. | `05:A2C7` |
| Type 2 record at D | +$0A | 1 | ID $20 indexes the event directory and controls duplicate matching. | `05:A2B6`, `80:DB69`, `04:D3FA` |
| Type 2 record at D | +$0B | 1 | Creator parameter zero. The local states do not branch on it. | `05:A2B9` |
| Type 2 record at D | +$0C | 2 | Optional bank $7E marker address. The release path clears its destination only when nonzero. | `02:D91B`, `02:D924` |
| Stage 13 actor chain | +$0A | 1 | The placed $5E record becomes $5F in place. Its terminal logic creates another actor with ID $60 before clearing the old record. | `05:97F1`, `05:9E6C`, `80:DD20` |
| Stage 13 actor chain | +$3B | 1 | Even terminal selector for $5E. Offset $0E rewrites the record identity. | `05:9557`, `05:9726`, `05:97EC` |
| Stage 13 actor chain | +$3A | 1 | Even terminal selector for $5F. Actor $60 reuses this offset for its 126-count setup and 120-count pre-allocation delay. | `05:9B8B`, `05:9DAD`, `05:9E58`, `05:A050`, `05:A0C2`, `05:A0C5` |
| Stage 13 actor chain | +$03 | 1 | Parent substep. Offset four remains selected on a failed type 2 request. Success changes the parent action to two and clears this substep. | `05:A089`, `05:A0BE`, `05:A0CC`, `05:A0D6` |
| Stage 13 actor chain | +$3E | 1 | Buildup phase. Mask to seven bits in the first step and compare the unmasked next step against $80. | `05:A043`, `05:A09B`, `05:A0B4`, `05:A0B8` |
| Actor $2E record at D | +$01 | 1 | Primary offset zero initializes, two updates, four releases. Subtype zero and one use separate state tables. | `07:F727`, `07:F7AD`, `07:F7B5`, `07:F7FB`, `02:E17D` |
| Actor $2E record at D | +$0B | 1 | Zero selects the original body. Its setup can allocate a second record with subtype one. | `39:C1B2`, `07:F720`, `07:F877` |
| Actor $2E record at D | +$05 | 2 | Integer X is effective camera left plus 128 for both variants. | `07:F75B`, `07:F77E`, `07:F84F`, `07:F812` |
| Actor $2E record at D | +$08 | 2 | Integer Y begins at effective top plus 444 for the first and tracks top plus 240 for the second. The first later follows top plus 196. | `07:F764`, `07:F786`, `07:F791`, `07:F81B` |
| Actor $2E record at D | +$34 | 2 | Independent motion budget 248, tested before decrement. The first actor moves even on the final decrement. | `07:F76E`, `07:F780`, `07:F784` |
| Actor $2E record at D | +$2C | 1 | Auxiliary contact status. Subtype one seeds bit 7 and tests the lower seven bits after positioning. | `07:F826`, `07:F831`, `07:F833` |
| Primary and secondary camera records | $1E5D | 2 | Primary integer X. The event copies it during active scroll, bound movement and the final wait. | `39:C138`, `39:C152`, `39:C178` |
| Primary and secondary camera records | $1E60 | 2 | Actual camera Y, consumed by actor $60 independently of the requested bottom. | `05:A0F5`, `05:A0F8` |
| Primary and secondary camera records | $1E66 | 2 | Effective left bound in pixels. Both actor variants add 128 to it. | `07:F754`, `07:F777`, `07:F80B` |
| Primary and secondary camera records | $1E6A | 2 | Effective top bound in pixels, decremented once per bound step with word wrap. | `39:C158`, `39:C15B`, `07:F75D`, `07:F78A`, `07:F814` |
| Primary and secondary camera records | $1E6C | 2 | Effective bottom. The code decrements before checking equality with $0600. An initial $0600 would require a full 65536 steps without intervening writes. | `39:C161`, `39:C164`, `39:C16A` |
| Primary and secondary camera records | $1E78 | 2 | Requested top receives the new effective top. | `39:C15E` |
| Primary and secondary camera records | $1E7E | 2 | Requested bottom receives the new effective bottom. | `39:C167` |
| Primary and secondary camera records | $1E98 | 1 | Secondary post-pass gate, cleared on unique setup. | `39:C0E4`, `00:E0DF`, `00:E0E1` |
| Primary and secondary camera records | $1E99 | 1 | Secondary mode $0C is written before duplicate rejection. It resolves to an immediate return in the secondary mode table. | `39:C0DA`, `00:E0DA`, `00:E0DC`, `00:E111` |
| Primary and secondary camera records | $1E9D | 2 | Secondary integer X. Cleared at setup, then refreshed from primary X except on the counter-expiry dispatch. | `39:C10E`, `39:C13B`, `39:C155`, `39:C17B` |
| Primary and secondary camera records | $1EA0 | 2 | Secondary integer Y. The event initializes zero and adds one on each of 247 updates. | `39:C111`, `39:C141`, `00:E0EB` |
| Primary and secondary camera records | $1EBA | 4 | Previous secondary X and Y words. Both are cleared on setup. The event increments only previous Y. | `39:C114`, `39:C117`, `39:C144`, `00:E0D4`, `00:E0D8` |
| Shared low RAM | $09DD | 2 | Unsigned integer player X. At $0900 or greater the event and both active actor variants separately schedule retirement. | `39:C17E`, `07:F798`, `07:F7E8` |
| Shared low RAM | $00B9 | 4 | Two BG2 scroll shadows in two-byte units. Only the second is incremented directly by the event. | `39:C108`, `39:C10B`, `39:C13E`, `00:E0E8`, `00:E0ED` |
| Shared low RAM | $00C1 | 2 | Adjacent one-byte controls, each assigned $13 during unique setup. The normal terminal handler does not restore these bytes. | `39:C0F4`, `39:C0F9` |
| Shared low RAM | $00F2 | 1 | Selector $90 supplied to the scheduler. This value is read when the task runs. | `39:C197`, `00:B522` |
| Shared low RAM | $0042 | 2 | Deferred bank-zero task word written using D zero at $32 plus $10. The installer writes the active header at $0040. | `00:B50F`, `00:B512`, `00:81A6`, `00:81AB`, `00:8148` |
| Shared low RAM | $0500 | 8 | Transfer record at byte cursor X. Control byte, destination word, size word, source word and source bank. The request advances X by eight. | `00:B561`, `00:B56F`, `00:B57B`, `00:B589`, `00:B58E`, `00:B593` |
| Hardware register | $2108 | 1 | BG2SC. Unique setup writes $5A and the ordinary terminal state writes $59. Duplicate rejection bypasses both writes. | `39:C0EF`, `39:C11F` |
| Bank $06 transfer list | $F63C | 6 | When the selector remains $90, index $75 requests one $1000-byte item. Bit 15 of $D800 ends that resource, the masked destination is $5800 and the next selector $FF ends the list. | `00:B524`, `00:B52D`, `00:B55D`, `00:B566`, `00:B59A` |
| Bank $3C event stream | $FBCA | 7 | Stage 13 event index 30. Type 3 ID $5E, subtype zero, X 1984, Y 2576, match zero, flags four. This is a placed actor. ID $20 belongs to the separate type 2 directory. | `00:DD8B`, `00:DD8E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F70F` | `9D F7` | `80` | `80:F79D` | `80:DB6D` | Selector $20 indexes $F6CF plus $40. Bank $80 is the high LoROM alias of bank zero. |
| `80:F79E` | `CB C0 39` | encoded | `39:C0CB` | `80:F79D` | Full long-call target of the event veneer. |
| `39:C0D2` | `D8 C0` | `39` | `39:C0D8` | `39:C0CF` | Primary word for setup. |
| `39:C0D4` | `26 C1` | `39` | `39:C126` | `39:C0CF` | Primary word for running. |
| `39:C0D6` | `1D C1` | `39` | `39:C11D` | `39:C0CF` | Primary word for removal. |
| `39:C12C` | `32 C1` | `39` | `39:C132` | `39:C128` | Running word for the 248-count phase. |
| `39:C12E` | `50 C1` | `39` | `39:C150` | `39:C128` | Running word for camera-bound movement. |
| `39:C130` | `76 C1` | `39` | `39:C176` | `39:C128` | Running word for the player-X wait. |
| `39:C0DE` | `E8 D3 04` | encoded | `04:D3E8` | `39:C0DD` | Count other matching records. |
| `39:C0E8` | `8D C1` | `39` | `39:C18D` | `39:C0E7` | Prepare the deferred background task. |
| `39:C0EB` | `A1 C1` | `39` | `39:C1A1` | `39:C0EA` | Attempt the companion allocation. |
| `39:C19B` | `FF B4 00` | encoded | `00:B4FF` | `39:C19A` | Register the scheduler task. |
| `39:C1A5` | `A7 D8 02` | encoded | `02:D8A7` | `39:C1A4` | Search the independent actor pool. |
| `39:C123` | `17 D9 02` | encoded | `02:D917` | `39:C122` | Release the optional marker and state. |
| `05:A0CA` | `A9 A2` | `05` | `05:A2A9` | `05:A0C9` | Call the dynamic creator. |
| `05:A2AC` | `8D D8 02` | encoded | `02:D88D` | `05:A2AB` | Allocate from the type 2 pool. |
| `80:FAEB` | `DD FC` | `80` | `80:FCDD` | `80:DD24` | Actor $5E at directory offset $BC. |
| `80:FAED` | `E2 FC` | `80` | `80:FCE2` | `80:DD24` | Actor $5F at directory offset $BE. |
| `80:FAEF` | `E7 FC` | `80` | `80:FCE7` | `80:DD24` | Actor $60 at directory offset $C0. |
| `80:FCDE` | `9E 93 05` | encoded | `05:939E` | `80:FCDD` | Enter the stage 13 actor. |
| `80:FCE3` | `04 99 05` | encoded | `05:9904` | `80:FCE2` | Enter the converted actor. |
| `80:FCE8` | `77 9F 05` | encoded | `05:9F77` | `80:FCE7` | Enter the producer. |
| `05:93A5` | `18 95` | `05` | `05:9518` | `05:93A0` | Combat routine for $5E. |
| `05:93A7` | `26 97` | `05` | `05:9726` | `05:93A0` | Terminal routine for $5E. |
| `05:9737` | `C9 97` | `05` | `05:97C9` | `05:9728` | Terminal offset $0C polls for completion. |
| `05:9739` | `EF 97` | `05` | `05:97EF` | `05:9728` | Terminal offset $0E performs in-place conversion. |
| `05:990B` | `4D 9B` | `05` | `05:9B4D` | `05:9906` | Combat routine for $5F. |
| `05:990D` | `AD 9D` | `05` | `05:9DAD` | `05:9906` | Terminal routine for $5F. |
| `05:9DBC` | `51 9E` | `05` | `05:9E51` | `05:9DAF` | Terminal offset $0A checks the shared flag. |
| `05:9DBE` | `5F 9E` | `05` | `05:9E5F` | `05:9DAF` | Terminal offset $0C creates actor $60. |
| `05:9E62` | `A7 D8 02` | encoded | `02:D8A7` | `05:9E61` | Actor allocator before retiring $5F. |
| `05:9E72` | `28 D9 02` | encoded | `02:D928` | `05:9E71` | Local clear entry bypassing external marker handling. |
| `05:9F7C` | `A1 9F` | `05` | `05:9FA1` | `05:9F79` | Producer setup. |
| `05:9F7E` | `72 A0` | `05` | `05:A072` | `05:9F79` | Producer action loop. |
| `05:9FA6` | `AE 9F` | `05` | `05:9FAE` | `05:9FA3` | Zero the shared range. |
| `05:9FA8` | `CB 9F` | `05` | `05:9FCB` | `05:9FA3` | Initialize the producer. |
| `05:9FAA` | `57 A0` | `05` | `05:A057` | `05:9FA3` | Wait for the first delay. |
| `05:9FAC` | `66 A0` | `05` | `05:A066` | `05:9FA3` | Enter the action loop. |
| `05:A081` | `89 A0` | `05` | `05:A089` | `05:A074` | First action dispatch. |
| `05:A083` | `DC A0` | `05` | `05:A0DC` | `05:A074` | Post-allocation camera observation. |
| `05:A08E` | `94 A0` | `05` | `05:A094` | `05:A08B` | First buildup step. |
| `05:A090` | `AF A0` | `05` | `05:A0AF` | `05:A08B` | Second buildup step. |
| `05:A092` | `C5 A0` | `05` | `05:A0C5` | `05:A08B` | Wait and allocate. |
| `05:A0CF` | `EF D1 04` | encoded | `04:D1EF` | `05:A0CE` | Player-state operation after successful allocation. |
| `80:FA8B` | `ED FB` | `80` | `80:FBED` | `80:DD24` | Actor $2E uses directory offset $5C. |
| `80:FBEE` | `1E F7 07` | encoded | `07:F71E` | `80:FBED` | Enter the two-variant actor. |
| `07:F72D` | `39 F7` | `07` | `07:F739` | `07:F729` | Primary zero initializes subtype zero. |
| `07:F72F` | `75 F7` | `07` | `07:F775` | `07:F729` | Primary two moves subtype zero. |
| `07:F731` | `B0 F7` | `07` | `07:F7B0` | `07:F729` | Primary four removes subtype zero. |
| `07:F7BB` | `C7 F7` | `07` | `07:F7C7` | `07:F7B7` | Primary zero initializes subtype one. |
| `07:F7BD` | `DD F7` | `07` | `07:F7DD` | `07:F7B7` | Primary two follows the bound. |
| `07:F7BF` | `FE F7` | `07` | `07:F7FE` | `07:F7B7` | Primary four removes subtype one. |
| `07:F750` | `3D F8` | `07` | `07:F83D` | `07:F74F` | Try a second actor allocation. |
| `07:F841` | `A7 D8 02` | encoded | `02:D8A7` | `07:F840` | Use the shared actor allocator. |
| `07:F73A` | `5C E1 02` | encoded | `02:E15C` | `07:F739` | Initialize the base record. |
| `07:F7C8` | `5C E1 02` | encoded | `02:E15C` | `07:F7C7` | Initialize the other variant. |
| `07:F7B1` | `17 D9 02` | encoded | `02:D917` | `07:F7B0` | Retire the first actor. |
| `07:F7FF` | `17 D9 02` | encoded | `02:D917` | `07:F7FE` | Retire the second actor. |
| `00:E0FF` | `11 E1` | `00` | `00:E111` | `00:E0DC` | Secondary camera mode $0C indexes the word at $E0F3 plus $0C. |
| `00:B500` | `03 B5` | `00` | `00:B503` | `00:B4FF` | Invoke the local task installer. |
| `00:B515` | `A3 81` | `00` | `00:81A3` | `00:B514` | Copy the code word to the scheduler slot. |
| `00:B510` | `1C B5` | `00` | `00:B51C` | `00:8148` | Immediate at $00:B50F is copied to $0042 at $00:81A6. The scheduler consumes it with X equal to $10. |
| `06:F453` | `3C F6` | `06` | `06:F63C` | `00:B524` | Background selector $90 indexes the two-byte directory at DBR:$F3C3. Bank $06 resolves the transfer list. |
| `00:B53F` | `11 B7` | `00` | `00:B711` | `00:B53E` | Register the staging operation. |
| `00:B542` | `62 81` | `00` | `00:8162` | `00:B541` | Yield before checking the pending word. |
| `3C:CE65` | `EC FA` | `3C` | `3C:FAEC` | `00:DD8B` | Stage 13 source stream. Its final event is type 3 actor $5E at $3C:FBCA. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DB5D

Normal type 2 scan.

```asm
; Source    M   X   Instruction       Interpretation
80:DB5D   8   8   REP #$20
80:DB5F  16   8   LDA #$1D18        ; Start at $1D18.
80:DB62  16   8   TCD               ; Select the current record as D.
80:DB63  16   8   SEP #$30          ; Force byte widths on each iteration.
80:DB65   8   8   LDA $00
80:DB67   8   8   BEQ $80:DB70      ; Skip a zero active byte.
80:DB69   8   8   LDA $0A
80:DB6B   8   8   ASL A             ; Double ID $20 to obtain offset $40.
80:DB6C   8   8   TAX
80:DB6D   8   8   JSR ($F6CF,X)     ; Use the program-bank word at $80:F70F.
80:DB70   8   8   REP #$21          ; Use word A and clear carry even on a return with wide X.
80:DB72  16   8   TDC
80:DB73  16   8   ADC #$0010        ; Step sixteen bytes.
80:DB76  16   8   CMP #$1E18
80:DB79  16   8   BCC $80:DB62      ; Stop before $1E18.
80:DB7B  16   8   SEP #$30
80:DB7D   8   8   RTS
```

### 80:DB7E

Restricted type 2 scan.

```asm
; Source    M   X   Instruction       Interpretation
80:DB7E   8   8   REP #$20
80:DB80  16   8   LDA #$1D18        ; Use the same pool start.
80:DB83  16   8   TCD
80:DB84  16   8   SEP #$30          ; Reset both widths for each record.
80:DB86   8   8   LDA $00
80:DB88   8   8   BPL $80:DB91      ; Skip a nonnegative active byte. Fresh event $20 has value one.
80:DB8A   8   8   LDA $0A
80:DB8C   8   8   ASL A
80:DB8D   8   8   TAX
80:DB8E   8   8   JSR ($F6CF,X)     ; Only high-bit records dispatch through the same ID table.
80:DB91   8   8   REP #$21
80:DB93  16   8   TDC
80:DB94  16   8   ADC #$0010        ; Step sixteen bytes.
80:DB97  16   8   CMP #$1E18        ; Use the same end address.
80:DB9A  16   8   BCC $80:DB83
80:DB9C  16   8   SEP #$30
80:DB9E   8   8   RTS
```

### 80:F79D

Enter bank $39 from the type 2 directory.

```asm
; Source    M   X   Instruction       Interpretation
80:F79D   8   8   JSL $39C0CB       ; Call the event with its direct page unchanged.
80:F7A1   8   8   RTS               ; Return to the scanner after the long return.
```

### 39:C0CB

Dispatch three primary states.

```asm
; Source    M   X   Instruction       Interpretation
39:C0CB   8   8   SEP #$30          ; Restore byte A and indexes.
39:C0CD   8   8   LDX $01           ; Use the even byte displacement directly.
39:C0CF   8   8   JMP ($C0D2,X)     ; Jump through the three words at $39:C0D2.
```

### 39:C0D8

Initialize only one instance.

```asm
; Source    M   X   Instruction       Interpretation
39:C0D8   8   8   LDA #$0C
39:C0DA   8   8   STA $1E99         ; Install secondary camera mode $0C before checking duplicates.
39:C0DD   8   8   JSL $04D3E8       ; Search the event pool by ID, without a position test.
39:C0E1   8   8   TYA               ; Y counts two bytes per other match.
39:C0E2   8   8   BNE $39:C122      ; A nonzero result skips all remaining setup and the normal BG2SC restore.
39:C0E4   8   8   STZ $1E98         ; Disable the secondary post-pass.
39:C0E7   8   8   JSR $C18D         ; Register a background request.
39:C0EA   8   8   JSR $C1A1         ; Try once to allocate actor $2E. Continue even after failure.
39:C0ED   8   8   LDA #$5A
39:C0EF   8   8   STA $2108         ; Write $5A to BG2SC.
39:C0F2   8   8   LDA #$13
39:C0F4   8   8   STA $00C1         ; Store $13 in the first layer-control byte.
39:C0F7   8   8   LDA #$13
39:C0F9   8   8   STA $00C2         ; Set the adjacent byte to the same value.
39:C0FC   8   8   LDA #$02
39:C0FE   8   8   STA $01           ; Enter primary state 2.
39:C100   8   8   STZ $02           ; Select the first running substate.
39:C102   8   8   LDA #$F8
39:C104   8   8   STA $03           ; Load $F8 for 248 decrement-before-test calls.
39:C106   8   8   REP #$20          ; Widen A for six word clears.
39:C108  16   8   STZ $00B9         ; Clear the BG2 horizontal shadow.
39:C10B  16   8   STZ $00BB         ; Clear the vertical shadow.
39:C10E  16   8   STZ $1E9D         ; Clear secondary integer X.
39:C111  16   8   STZ $1EA0         ; Clear secondary integer Y.
39:C114  16   8   STZ $1EBA         ; Clear the previous X sample.
39:C117  16   8   STZ $1EBC         ; Clear the previous Y sample.
39:C11A  16   8   SEP #$20          ; Return with byte A.
39:C11C   8   8   RTL
```

### 39:C11D

Restore the normal BG2 arrangement and release the record.

```asm
; Source    M   X   Instruction       Interpretation
39:C11D   8   8   LDA #$59
39:C11F   8   8   STA $2108         ; Write $59 on an ordinary terminal dispatch.
39:C122   8   8   JML $02D917       ; Duplicate rejection joins after the register write and releases without this restoration.
```

### 39:C126

Dispatch the running substate.

```asm
; Source    M   X   Instruction       Interpretation
39:C126   8   8   LDX $02           ; Load byte +$02 without scaling.
39:C128   8   8   JSR ($C12C,X)     ; Call the handler for offset 0, 2 or 4.
39:C12B   8   8   RTL               ; A newly selected phase runs on a later dispatch.
```

### 39:C132

Move the background on 247 of 248 running dispatches.

```asm
; Source    M   X   Instruction       Interpretation
39:C132   8   8   DEC $03           ; Decrement first.
39:C134   8   8   BEQ $39:C14B      ; The zero result skips all four coordinate writes.
39:C136   8   8   REP #$20
39:C138  16   8   LDA $1E5D
39:C13B  16   8   STA $1E9D         ; Copy current primary X to secondary X.
39:C13E  16   8   INC $00BB         ; Increment the vertical shadow by one.
39:C141  16   8   INC $1EA0         ; Increment secondary Y.
39:C144  16   8   INC $1EBC         ; Increment the previous secondary Y sample as well.
39:C147  16   8   SEP #$20
39:C149   8   8   BRA $39:C14F      ; Exit via the common return.
```

### 39:C14B

Switch to moving the camera bounds.

```asm
; Source    M   X   Instruction       Interpretation
39:C14B   8   8   LDA #$02
39:C14D   8   8   STA $02           ; Select inner offset two with no scroll change on this boundary.
39:C14F   8   8   RTS
```

### 39:C150

Translate effective and requested bounds together.

```asm
; Source    M   X   Instruction       Interpretation
39:C150   8   8   REP #$20
39:C152  16   8   LDA $1E5D
39:C155  16   8   STA $1E9D         ; Copy primary X into the secondary record.
39:C158  16   8   DEC $1E6A         ; Decrement the effective top with 16-bit wrap.
39:C15B  16   8   LDA $1E6A
39:C15E  16   8   STA $1E78         ; Replace requested top with the new effective value.
39:C161  16   8   DEC $1E6C         ; Decrement the effective bottom independently.
39:C164  16   8   LDA $1E6C
39:C167  16   8   STA $1E7E         ; Mirror it to requested bottom.
39:C16A  16   8   CMP #$0600        ; Test the updated bottom for exact equality with $0600.
39:C16D  16   8   SEP #$20
39:C16F   8   8   BNE $39:C175      ; SEP preserves Z. Any other bottom continues moving on the next update.
39:C171   8   8   LDA #$04
39:C173   8   8   STA $02           ; Select the player-X wait. The current update does not check the player.
39:C175   8   8   RTS
```

### 39:C176

Observe player X after the camera phase.

```asm
; Source    M   X   Instruction       Interpretation
39:C176   8   8   REP #$20
39:C178  16   8   LDA $1E5D
39:C17B  16   8   STA $1E9D         ; Continue copying primary X.
39:C17E  16   8   LDA $09DD         ; Read player integer X independently of event X.
39:C181  16   8   CMP #$0900        ; Compare unsigned with $0900, or 2304 pixels.
39:C184  16   8   SEP #$20
39:C186   8   8   BCC $39:C18C      ; Carry clear retains the current state.
39:C188   8   8   LDA #$04
39:C18A   8   8   STA $01           ; Schedule primary 4. Cleanup waits for one more admitted dispatch.
39:C18C   8   8   RTS
```

### 39:C18D

Prepare background selector $90.

```asm
; Source    M   X   Instruction       Interpretation
39:C18D   8   8   PHP               ; Save status.
39:C18E   8   8   SEP #$30
39:C190   8   8   PHD               ; Preserve the event direct page.
39:C191   8   8   PEA $0000
39:C194   8   8   PLD               ; Use scratch page zero.
39:C195   8   8   LDA #$90
39:C197   8   8   STA $00F2         ; Set the selector as a byte displacement.
39:C19A   8   8   JSL $00B4FF       ; Install a deferred task without waiting for completion here.
39:C19E   8   8   PLD               ; Restore the event record.
39:C19F   8   8   PLP               ; Restore the incoming byte widths.
```

### 39:C1A0

Return from the background request.

```asm
; Source    M   X   Instruction       Interpretation
39:C1A0   8   8   RTS               ; Resume event setup.
```

### 39:C1A1

Request a companion actor once.

```asm
; Source    M   X   Instruction       Interpretation
39:C1A1   8   8   PHP               ; Save the caller flags.
39:C1A2   8   8   REP #$10          ; Widen X for actor addresses.
39:C1A4   8  16   JSL $02D8A7       ; Allocate from the actor pool at $0D18, independently of the event pool.
39:C1A8   8  16   BNE $39:C1BA      ; A full pool skips every child write.
39:C1AA   8  16   SEP #$20
39:C1AC   8  16   INC $0000,X       ; Activate the free record.
39:C1AF   8  16   STZ $0001,X       ; Start the primary routine at zero.
39:C1B2   8  16   STZ $000B,X       ; Select subtype zero.
39:C1B5   8  16   LDA #$2E
39:C1B7   8  16   STA $000A,X       ; Write actor ID $2E. Neither the event position nor its address is copied here.
39:C1BA   8  16   PLP               ; Restore the original status, discarding allocator flags.
```

### 39:C1BB

Resume setup in byte mode.

```asm
; Source    M   X   Instruction       Interpretation
39:C1BB   8   8   RTS               ; Both allocation outcomes return here.
```

### 04:D3E8

Count other occupied type 2 records by ID.

```asm
; Source    M   X   Instruction       Interpretation
04:D3E8   8   8   REP #$30          ; Widen both registers for slot addresses and offsets.
04:D3EA  16  16   LDY #$0000        ; Initialize the byte count to zero.
04:D3ED  16  16   LDX #$1D18        ; Start with the first event record.
04:D3F0  16  16   LDA $0000,X       ; A word read includes both active and primary bytes.
04:D3F3  16  16   BEQ $04:D40F      ; Skip a zero header.
04:D3F5  16  16   SEP #$20
04:D3F7   8  16   LDA $000A,X
04:D3FA   8  16   CMP $0A           ; Compare each ID byte with the caller ID.
04:D3FC   8  16   REP #$20
04:D3FE  16  16   BNE $04:D40F      ; Skip different IDs.
04:D400  16  16   TXA
04:D401  16  16   STA $0000,Y       ; Store the matching record address before checking for self.
04:D404  16  16   TDC
04:D405  16  16   STA $002C         ; Save the caller address for comparison.
04:D408  16  16   CPX $002C
04:D40B  16  16   BEQ $04:D40F      ; Exclude the caller from the returned length.
04:D40D  16  16   INY               ; Advance Y twice per other record.
04:D40E  16  16   INY
04:D40F  16  16   TXA
04:D410  16  16   CLC
04:D411  16  16   ADC #$0010        ; Add a stride of sixteen bytes.
04:D414  16  16   TAX
04:D415  16  16   CMP #$1E18
04:D418  16  16   BCC $04:D3F0      ; Stop before $1E18.
04:D41A  16  16   SEP #$30          ; Return in byte mode. Y can reach 30 inside this pool.
04:D41C   8   8   RTL
```

### 02:D917

Release an event and clear its optional byte marker.

```asm
; Source    M   X   Instruction       Interpretation
02:D917   8   8   SEP #$20
02:D919   8   8   REP #$10          ; Read the +$0C link as a word.
02:D91B   8  16   LDX $0C
02:D91D   8  16   BEQ $02:D928      ; A zero link bypasses the external clear.
02:D91F   8  16   PHB
02:D920   8  16   LDA #$7E
02:D922   8  16   PHA
02:D923   8  16   PLB               ; Switch data bank to $7E only for this store.
02:D924   8  16   STZ $0000,X       ; Clear one byte at the linked address.
02:D927   8  16   PLB               ; Restore DBR.
02:D928   8  16   REP #$20          ; Widen A for the local clears.
02:D92A  16  16   STZ $00           ; Clear active and primary bytes.
02:D92C  16  16   STZ $02           ; Clear substate and counter.
02:D92E  16  16   STZ $0E           ; Clear the last pair. ID, position and link are outside these stores.
02:D930  16  16   SEP #$20          ; Return with byte A and word indexes.
02:D932   8  16   RTL
```

### 02:D8A7

Search for the first unused actor record.

```asm
; Source    M   X   Instruction       Interpretation
02:D8A7   8  16   REP #$30          ; Widen A and indexes.
02:D8A9  16  16   LDX #$0D18        ; Begin at $0D18.
02:D8AC  16  16   LDA $0000,X       ; The full first word must be zero.
02:D8AF  16  16   BEQ $02:D8C1      ; Use the common success return with X wide.
02:D8B1  16  16   TXA
02:D8B2  16  16   CLC
02:D8B3  16  16   ADC #$0040        ; Advance by $40 bytes.
02:D8B6  16  16   TAX
02:D8B7  16  16   CPX #$10D8
02:D8BA  16  16   BCC $02:D8AC      ; Exclude $10D8.
02:D8BC  16  16   SEP #$20
02:D8BE   8  16   LDA #$01          ; Return one with Z clear on exhaustion.
02:D8C0   8  16   RTL
```

### 02:D8C1

Return a free record.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Force Z set and A back to eight bits. X keeps the slot address.
02:D8C3   8  16   RTL
```

### 05:A0C5

Gate the dynamic creator on the parent countdown.

```asm
; Source    M   X   Instruction       Interpretation
05:A0C5   8   8   LDA $3A
05:A0C7   8   8   BNE $05:A0D9      ; Decrement only when nonzero. Allocation starts on the call after reaching zero.
05:A0C9   8   8   JSR $A2A9         ; Attempt to allocate a type 2 record.
05:A0CC   8   8   BEQ $05:A0DB      ; Z set indicates failure. Leave this substep and its zero timer unchanged for a retry.
05:A0CE   8   8   JSL $04D1EF       ; Call the player-state helper on success.
05:A0D2   8   8   LDA #$02
05:A0D4   8   8   STA $02           ; Select parent action two.
05:A0D6   8   8   STZ $03           ; Clear the parent substep.
05:A0D8   8   8   RTS
```

### 05:A0D9

Spend a parent timer tick or return from a missed allocation.

```asm
; Source    M   X   Instruction       Interpretation
05:A0D9   8   8   DEC $3A           ; Decrement on the nonzero path.
05:A0DB   8   8   RTS               ; A failed attempt enters directly at this return.
```

### 05:A2A9

Populate the event from actor $60.

```asm
; Source    M   X   Instruction       Interpretation
05:A2A9   8   8   REP #$10          ; Use word X for the slot address.
05:A2AB   8  16   JSL $02D88D       ; Search the dedicated type 2 pool.
05:A2AF   8  16   BNE $05:A2CD      ; Z clear from the allocator means no record available.
05:A2B1   8  16   INC $0000,X       ; Increment the low byte of the zero header to one.
05:A2B4   8  16   LDA #$20
05:A2B6   8  16   STA $000A,X       ; Write type 2 ID $20.
05:A2B9   8  16   STZ $000B,X       ; Clear the parameter. The optional link at +$0C is not written.
05:A2BC   8  16   REP #$20
05:A2BE  16  16   LDA #$0780
05:A2C1  16  16   STA $0005,X       ; Store integer X $0780, or 1920.
05:A2C4  16  16   LDA #$0A40
05:A2C7  16  16   STA $0008,X       ; Store integer Y $0A40, or 2624. The preceding nonzero load left Z clear.
05:A2CA  16  16   SEP #$30          ; Restore byte registers without changing Z. The outer caller recognizes success.
05:A2CC   8   8   RTS
```

### 05:A2CD

Report a failed allocation to the caller.

```asm
; Source    M   X   Instruction       Interpretation
05:A2CD   8  16   SEP #$30          ; Restore both byte widths.
05:A2CF   8   8   LDA #$00          ; Return zero with Z set, reversing the inner allocation flag.
05:A2D1   8   8   RTS
```

### 02:D88D

Find a free type 2 record.

```asm
; Source    M   X   Instruction       Interpretation
02:D88D   8  16   REP #$30          ; Use word registers for the search.
02:D88F  16  16   LDX #$1D18        ; Start at $1D18.
02:D892  16  16   LDA $0000,X       ; Require zero active and primary bytes together.
02:D895  16  16   BEQ $02:D8C1      ; Use the common success exit.
02:D897  16  16   TXA
02:D898  16  16   CLC
02:D899  16  16   ADC #$0010        ; Step by $10.
02:D89C  16  16   TAX
02:D89D  16  16   CPX #$1E18
02:D8A0  16  16   BCC $02:D892      ; Stop before $1E18.
02:D8A2  16  16   SEP #$20
02:D8A4   8  16   LDA #$01          ; Return one with Z clear on exhaustion.
02:D8A6   8  16   RTL
```

### 00:DD75

Select the physical stream.

```asm
; Source    M   X   Instruction       Interpretation
00:DD75   8   8   PHB               ; Preserve DBR.
00:DD76   8   8   PHD
00:DD77   8   8   PHP
00:DD78   8   8   REP #$20
00:DD7A  16   8   LDA #$0000
00:DD7D  16   8   TCD               ; Use D zero for the source cursor.
00:DD7E  16   8   SEP #$30
00:DD80   8   8   LDA #$3C
00:DD82   8   8   PHA
00:DD83   8   8   PLB               ; Select bank $3C.
00:DD84   8   8   LDA $1FAE         ; Read the stage number.
00:DD87   8   8   ASL A             ; Double the selector. Stage 13 gives $1A.
00:DD88   8   8   TAX
00:DD89   8   8   REP #$20
00:DD8B  16   8   LDA $CE4B,X       ; Fetch $FAEC from $3C:CE65 for stage 13.
00:DD8E  16   8   STA $10           ; Set the cursor. Column headers occupy one byte and each event uses seven bytes.
```

### 80:DCC0

Reach the creator and its companions through the actor scan.

```asm
; Source    M   X   Instruction       Interpretation
80:DCC0   8   8   REP #$20
80:DCC2  16   8   LDA #$0D18        ; Actors start at $0D18.
80:DCC5  16   8   TCD               ; Point D at the active record.
80:DCC6  16   8   SEP #$30          ; Use byte A and indexes at dispatch.
80:DCC8   8   8   LDA $00
80:DCCA   8   8   BEQ $80:DCCF      ; Skip a zero active byte.
80:DCCC   8   8   JSR $DD10         ; Dispatch by actor ID.
80:DCCF   8   8   LDA $1F27
80:DCD2   8   8   BNE $80:DCFD      ; A changed gate can leave this ordinary scan.
80:DCD4   8   8   REP #$21
80:DCD6  16   8   TDC
80:DCD7  16   8   ADC #$0040        ; Step $40 bytes, four times the type 2 stride.
80:DCDA  16   8   CMP #$10D8
80:DCDD  16   8   BCC $80:DCC5      ; Exclude $10D8.
80:DCDF  16   8   SEP #$30
80:DCE1   8   8   RTS
```

### 80:DD10

Resolve the actor through its distinct directory.

```asm
; Source    M   X   Instruction       Interpretation
80:DD10   8   8   REP #$20
80:DD12  16   8   LDA $05
80:DD14  16   8   STA $22           ; Cache incoming X.
80:DD16  16   8   LDA $08
80:DD18  16   8   STA $24           ; Cache incoming Y.
80:DD1A  16   8   SEP #$20
80:DD1C   8   8   LDA #$80
80:DD1E   8   8   TRB $0E           ; Clear the visibility high bit.
80:DD20   8   8   LDA $0A           ; Read the actor ID.
80:DD22   8   8   ASL A             ; Double the ID for a word pointer.
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Jump to the long-call stub in the program bank.
```

### 80:FCDD

Call actor $5E from the actor directory.

```asm
; Source    M   X   Instruction       Interpretation
80:FCDD   8   8   JSL $05939E       ; This ID occurs at (1984,2576) in the stage 13 package.
80:FCE1   8   8   RTS               ; Return to the actor scan.
```

### 80:FCE2

Call actor $5F after an in-place conversion.

```asm
; Source    M   X   Instruction       Interpretation
80:FCE2   8   8   JSL $059904       ; The new ID changes the dispatch destination.
80:FCE6   8   8   RTS               ; Return to the actor scanner.
```

### 80:FCE7

Enter actor $60, the event producer.

```asm
; Source    M   X   Instruction       Interpretation
80:FCE7   8   8   JSL $059F77       ; Call the bank $05 parent with a distinct actor record.
80:FCEB   8   8   RTS               ; Return to the actor scanner.
```

### 05:939E

Select the placed actor routine.

```asm
; Source    M   X   Instruction       Interpretation
05:939E   8   8   LDX $01           ; Index the six-word table by the primary byte.
05:93A0   8   8   JMP ($93A3,X)     ; Offsets two and four select combat and terminal logic.
```

### 05:9518

Follow the first combat exit.

```asm
; Source    M   X   Instruction       Interpretation
05:9518   8   8   JSL $04D8D5
05:951C   8   8   JSL $02DF64       ; Tick the existing flash before movement.
05:9520   8   8   LDX $02
05:9522   8   8   JSR ($958C,X)     ; Dispatch one action.
05:9525   8   8   JSL $02D636
05:9529   8   8   JSL $04CB74       ; Scan incoming weapons.
05:952D   8   8   BMI $05:954F      ; A negative result selects primary four.
05:952F   8   8   BNE $05:953B
05:9531   8   8   LDA $27
05:9533   8   8   BEQ $05:954F      ; Zero HP also selects this path after a zero result.
05:9535   8   8   JSL $04CB31
05:9539   8   8   BRA $05:9579      ; Bypass the terminal writes on a normal no-hit update.
```

### 05:954F

Enter the terminal state for $5E.

```asm
; Source    M   X   Instruction       Interpretation
05:954F   8   8   LDA #$04
05:9551   8   8   STA $01           ; Select primary four.
05:9553   8   8   STZ $02
05:9555   8   8   STZ $03
05:9557   8   8   STZ $3B           ; Reset the terminal selector at +$3B.
05:9559   8   8   STZ $34           ; Clear the shared sequence status.
05:955B   8   8   STZ $1A           ; Begin clearing both velocity words.
05:955D   8   8   STZ $1B
05:955F   8   8   STZ $1C
05:9561   8   8   STZ $1D
05:9563   8   8   LDA $38
05:9565   8   8   TSB $11           ; Restore saved attribute bits.
```

### 05:9726

Select one of eight terminal states.

```asm
; Source    M   X   Instruction       Interpretation
05:9726   8   8   LDX $3B           ; Actor $5E uses +$3B here.
05:9728   8   8   JMP ($972B,X)     ; Offset $0E points to the in-place conversion.
```

### 05:973B

Wait for floor contact if airborne.

```asm
; Source    M   X   Instruction       Interpretation
05:973B   8   8   LDA $2F
05:973D   8   8   BEQ $05:9752      ; A zero flight byte bypasses the motion and terrain calls.
05:973F   8   8   JSL $02D6F8       ; Integrate movement.
05:9743   8   8   JSL $04C0F7       ; Resolve terrain.
05:9747   8   8   LDA $2B
05:9749   8   8   BIT #$04
05:974B   8   8   BNE $05:9750      ; Floor correction allows the next step.
05:974D   8   8   JMP $977F         ; Otherwise return through visibility.
```

### 05:9750

Prepare the terminal delay.

```asm
; Source    M   X   Instruction       Interpretation
05:9750   8   8   STZ $2F           ; Clear the flight byte on contact.
05:9752   8   8   LDA #$00
05:9754   8   8   JSL $04B967       ; Initialize pose zero.
05:9758   8   8   LDA #$1E
05:975A   8   8   STA $39           ; Store a 30-count delay.
05:975C   8   8   LDA $38
05:975E   8   8   TSB $11
05:9760   8   8   LDA #$02
05:9762   8   8   STA $3B           ; Write substep two.
05:9764   8   8   LDA #$04
05:9766   8   8   STA $3B           ; Fall through and replace two with four before returning.
05:9768   8   8   BRA $05:977F      ; Exit through visibility.
```

### 05:976A

Advance from offset four.

```asm
; Source    M   X   Instruction       Interpretation
05:976A   8   8   LDA #$06
05:976C   8   8   STA $3B           ; Select substep six.
05:976E   8   8   BRA $05:977F      ; Leave via the common exit.
```

### 05:9770

Arm the sequence wait.

```asm
; Source    M   X   Instruction       Interpretation
05:9770   8   8   STZ $00CB         ; Clear three adjacent control bytes.
05:9773   8   8   STZ $00CC
05:9776   8   8   STZ $00CD
05:9779   8   8   LDA #$08
05:977B   8   8   STA $3B           ; Select offset eight.
05:977D   8   8   STA $0B           ; Also store eight as the local variant.
05:977F   8   8   JML $02D636       ; Transfer to the visibility service.
```

### 05:9783

Spend the delay before polling.

```asm
; Source    M   X   Instruction       Interpretation
05:9783   8   8   LDA $39
05:9785   8   8   BEQ $05:978B      ; Zero on entry allows a poll.
05:9787   8   8   DEC $39           ; A positive count decrements and returns.
05:9789   8   8   BRA $05:977F      ; Update visibility while waiting.
```

### 05:978B

Poll the terminal sequence.

```asm
; Source    M   X   Instruction       Interpretation
05:978B   8   8   JSL $3FE1C9       ; Request the shared sequence update.
05:978F   8   8   LDA $34
05:9791   8   8   BPL $05:979B      ; A nonnegative status keeps the current phase.
05:9793   8   8   LDA #$0A
05:9795   8   8   STA $3B           ; Select offset $0A when bit 7 is set.
05:9797   8   8   LDA #$1E
05:9799   8   8   STA $39           ; Seed the local timer.
05:979B   8   8   RTL
```

### 05:97BA

Leave the preparation phase with byte registers.

```asm
; Source    M   X   Instruction       Interpretation
05:97BA  16  16   SEP #$30          ; Narrow A and indexes after the shared setup.
05:97BC   8   8   LDA #$50
05:97BE   8   8   TSB $1F5F         ; Set the control mask.
05:97C1   8   8   STZ $1F57         ; Clear the saved receiver.
05:97C4   8   8   LDA #$0C
05:97C6   8   8   STA $3B           ; Select offset $0C.
05:97C8   8   8   RTL
```

### 05:97C9

Wait for completion of the word comparison service.

```asm
; Source    M   X   Instruction       Interpretation
05:97C9   8   8   REP #$30
05:97CB  16  16   LDA #$0080
05:97CE  16  16   STA $0008         ; Set a count of 128 words.
05:97D1  16  16   LDX #$0000
05:97D4  16  16   JSL $02E016       ; Poll with X zero.
05:97D8  16  16   SEP #$30
05:97DA   8   8   BCS $05:97EE      ; Carry set leaves the phase unchanged.
05:97DC   8   8   REP #$10
05:97DE   8  16   LDX #$00A0
05:97E1   8  16   LDY #$001C
05:97E4   8  16   JSL $01804A       ; Run the completion service with word indexes.
05:97E8   8  16   SEP #$10
05:97EA   8   8   LDA #$0E
05:97EC   8   8   STA $3B           ; Select offset $0E.
05:97EE   8   8   RTL
```

### 05:97EF

Change identity in the existing record.

```asm
; Source    M   X   Instruction       Interpretation
05:97EF   8   8   LDA #$5F
05:97F1   8   8   STA $0A           ; Replace actor $5E with $5F without allocation.
05:97F3   8   8   STZ $01           ; Clear primary state.
05:97F5   8   8   STZ $02           ; Reset action.
05:97F7   8   8   STZ $03           ; Reset the substep.
05:97F9   8   8   STZ $0E           ; Clear visibility. The active byte survives.
05:97FB   8   8   RTL
```

### 05:9904

Select the primary state after conversion.

```asm
; Source    M   X   Instruction       Interpretation
05:9904   8   8   LDX $01           ; Load the byte displacement.
05:9906   8   8   JMP ($9909,X)     ; Offsets two and four select combat and terminal logic for $5F.
```

### 05:9B4D

Follow the second combat exit.

```asm
; Source    M   X   Instruction       Interpretation
05:9B4D   8   8   JSL $04D8D5
05:9B51   8   8   JSL $02DF64       ; Advance any existing flash.
05:9B55   8   8   LDX $02
05:9B57   8   8   JSR ($9BB6,X)     ; Call the selected action.
05:9B5A   8   8   JSR $9F10
05:9B5D   8   8   JSL $04CB74       ; Inspect the weapon result.
05:9B61   8   8   BMI $05:9B83      ; Negative selects primary four.
05:9B63   8   8   BNE $05:9B6F
05:9B65   8   8   LDA $27
05:9B67   8   8   BEQ $05:9B83      ; Zero HP after a zero result also selects the terminal path.
05:9B69   8   8   JSL $04CB31
05:9B6D   8   8   BRA $05:9B9F      ; A surviving no-hit update bypasses it.
```

### 05:9B83

Select the later terminal dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
05:9B83   8   8   LDA #$04
05:9B85   8   8   STA $01           ; Select primary four.
05:9B87   8   8   STZ $02
05:9B89   8   8   STZ $03
05:9B8B   8   8   STZ $3A           ; Initialize this form's selector at +$3A.
05:9B8D   8   8   STZ $34           ; Clear the sequence status.
05:9B8F   8   8   LDA $38
05:9B91   8   8   TSB $11           ; Restore saved flags.
```

### 05:9DAD

Follow the seven-word late-state table.

```asm
; Source    M   X   Instruction       Interpretation
05:9DAD   8   8   LDX $3A           ; Actor $5F reads +$3A in this phase.
05:9DAF   8   8   JMP ($9DB2,X)     ; The last word selects the allocation of $60.
```

### 05:9DC6

Initialize the later countdown.

```asm
; Source    M   X   Instruction       Interpretation
05:9DC6   8   8   LDA #$5A
05:9DC8   8   8   STA $39           ; Set 90.
05:9DCA   8   8   LDA $38
05:9DCC   8   8   TSB $11           ; Merge saved attribute bits.
05:9DCE   8   8   LDA #$02
05:9DD0   8   8   STA $3A           ; Advance to substep two.
05:9DD2   8   8   STZ $1F1F         ; Clear two adjacent controls.
05:9DD5   8   8   STZ $1F20
05:9DD8   8   8   BRA $05:9DEE      ; Exit via visibility.
```

### 05:9DDA

Prepare for the next poll.

```asm
; Source    M   X   Instruction       Interpretation
05:9DDA   8   8   STZ $00CB         ; Clear three control bytes.
05:9DDD   8   8   STZ $00CC
05:9DE0   8   8   STZ $00CD
05:9DE3   8   8   LDA #$04
05:9DE5   8   8   STA $3A           ; Select substep four.
05:9DE7   8   8   STA $0B           ; Write the same value to the variant byte.
05:9DE9   8   8   LDA #$01
05:9DEB   8   8   TSB $1F5D         ; Set the shared low bit.
05:9DEE   8   8   JML $02D636       ; Return through visibility.
```

### 05:9DF2

Count before polling.

```asm
; Source    M   X   Instruction       Interpretation
05:9DF2   8   8   LDA $39
05:9DF4   8   8   BEQ $05:9DFA      ; Zero on entry proceeds to the sequence call.
05:9DF6   8   8   DEC $39           ; Spend one positive count.
05:9DF8   8   8   BRA $05:9DEE      ; Exit through visibility.
```

### 05:9DFA

Wait for a nonzero sequence result.

```asm
; Source    M   X   Instruction       Interpretation
05:9DFA   8   8   JSL $3FE1C9       ; Call the shared sequence update.
05:9DFE   8   8   LDA $34
05:9E00   8   8   BEQ $05:9E0F      ; Unlike the earlier sign test, any nonzero status advances this path.
05:9E02   8   8   LDA #$11
05:9E04   8   8   STA $00C1         ; Store the layer control byte.
05:9E07   8   8   LDA #$06
05:9E09   8   8   STA $3A           ; Select substep six.
05:9E0B   8   8   LDA #$1E
05:9E0D   8   8   STA $39           ; Set a 30-count delay.
05:9E0F   8   8   RTL
```

### 05:9E10

Wait before replacing secondary offsets.

```asm
; Source    M   X   Instruction       Interpretation
05:9E10   8   8   DEC $39           ; Decrement before testing.
05:9E12   8   8   BNE $05:9E0F      ; Return if counts remain.
05:9E14   8   8   LDA #$01
05:9E16   8   8   TRB $1F5D         ; Clear the shared low bit.
05:9E19   8   8   REP #$10
05:9E1B   8  16   LDX #$8000
05:9E1E   8  16   STX $1EA2         ; Set both secondary offsets to $8000.
05:9E21   8  16   STX $1EA4
05:9E24   8  16   LDX #$00A0
05:9E27   8  16   LDY #$001C
05:9E2A   8  16   JSL $01804A       ; Request the completion service.
05:9E2E   8  16   SEP #$10          ; Restore byte indexes.
```

### 05:9E36

Schedule the next delayed step.

```asm
; Source    M   X   Instruction       Interpretation
05:9E36   8   8   LDA #$1E
05:9E38   8   8   STA $39           ; Load another 30-count delay.
05:9E3A   8   8   LDA #$08
05:9E3C   8   8   STA $3A           ; Select offset eight.
05:9E3E   8   8   RTL
```

### 05:9E3F

Arm the global wait.

```asm
; Source    M   X   Instruction       Interpretation
05:9E3F   8   8   DEC $39
05:9E41   8   8   BNE $05:9E50      ; Wait until zero after decrement.
05:9E43   8   8   LDA #$1F
05:9E45   8   8   STA $0008         ; Supply a byte argument to the shared service.
05:9E48   8   8   JSL $02FCB1       ; Request the operation.
05:9E4C   8   8   LDA #$0A
05:9E4E   8   8   STA $3A           ; Select offset $0A.
05:9E50   8   8   RTL
```

### 05:9E51

Wait on the sign of the shared control byte.

```asm
; Source    M   X   Instruction       Interpretation
05:9E51   8   8   LDA $1F3F
05:9E54   8   8   BMI $05:9E5E      ; A negative result retains this state.
05:9E56   8   8   LDA #$0C
05:9E58   8   8   STA $3A           ; Select allocation offset $0C.
05:9E5A   8   8   JSL $04D1EF       ; Call the player-state helper.
05:9E5E   8   8   RTL
```

### 05:9E5F

Allocate before retiring the previous actor.

```asm
; Source    M   X   Instruction       Interpretation
05:9E5F   8   8   REP #$10
05:9E61   8  16   JSL $02D8A7       ; Search the separate actor pool while the current slot is still occupied.
05:9E65   8  16   BNE $05:9E75      ; On failure retain the current state for retry.
05:9E67   8  16   INC $0000,X       ; Mark the new slot active.
05:9E6A   8  16   LDA #$60
05:9E6C   8  16   STA $000A,X       ; Give the new actor ID $60. A zero header supplies primary zero.
05:9E6F   8  16   SEP #$10
05:9E71   8   8   JML $02D928       ; Clear the former slot only after success.
```

### 05:9E75

Retry an unsuccessful actor allocation on a later dispatch.

```asm
; Source    M   X   Instruction       Interpretation
05:9E75   8  16   SEP #$10          ; Restore byte X without a state change.
05:9E77   8   8   RTL
```

### 05:9F77

Resolve the parent routine.

```asm
; Source    M   X   Instruction       Interpretation
05:9F77   8   8   LDX $01           ; Load the primary offset.
05:9F79   8   8   JMP ($9F7C,X)     ; Offset zero initializes. Offset two selects the action loop.
```

### 05:9FA1

Dispatch actor $60 setup.

```asm
; Source    M   X   Instruction       Interpretation
05:9FA1   8   8   LDX $02           ; Read the action.
05:9FA3   8   8   JMP ($9FA6,X)     ; Four setup words select offsets zero through six.
```

### 05:9FAE

Initialize the shared counters.

```asm
; Source    M   X   Instruction       Interpretation
05:9FAE   8   8   REP #$20
05:9FB0  16   8   LDX #$3E          ; Begin at displacement $3E.
05:9FB2  16   8   STZ $0880,X       ; Clear one word at a time.
05:9FB5  16   8   DEX
05:9FB6  16   8   DEX
05:9FB7  16   8   BPL $05:9FB2      ; Iterate down to $0880, clearing 64 bytes including $0880 and $0889.
05:9FB9  16   8   SEP #$20
05:9FBB   8   8   LDA #$FF
05:9FBD   8   8   STA $1F60         ; Set the shared selector to $FF.
05:9FC0   8   8   STZ $1F45         ; Clear a shared control.
05:9FC3   8   8   STZ $1F4F         ; Clear a second shared control.
05:9FC6   8   8   LDA #$02
05:9FC8   8   8   STA $02           ; Advance setup to offset two.
05:9FCA   8   8   RTL
```

### 05:9FCB

Seed position and contact values for the creator.

```asm
; Source    M   X   Instruction       Interpretation
05:9FCB   8   8   REP #$21
05:9FCD  16   8   LDA #$0080
05:9FD0  16   8   STA $0884         ; Seed the horizontal offset with 128.
05:9FD3  16   8   CLC
05:9FD4  16   8   ADC $1E5D
05:9FD7  16   8   STA $05           ; Store camera X plus 128.
05:9FD9  16   8   LDA #$0048
05:9FDC  16   8   STA $0886         ; Seed the vertical offset with 72.
05:9FDF  16   8   CLC
05:9FE0  16   8   ADC $1E60
05:9FE3  16   8   STA $08           ; Store camera Y plus 72.
05:9FE5  16   8   LDA #$EDAF
05:9FE8  16   8   STA $20           ; Install descriptor word $EDAF.
05:9FEA  16   8   SEP #$20
05:9FEC   8   8   LDA $05
05:9FEE   8   8   STA $08A2
05:9FF1   8   8   LDA $08
05:9FF3   8   8   STA $08A3
05:9FF6   8   8   LDA #$13
05:9FF8   8   8   STA $00C1         ; Set the layer-control byte.
05:9FFB   8   8   LDA #$01
05:9FFD   8   8   STA $0E           ; Set the visibility byte.
05:9FFF   8   8   LDA #$40
05:A001   8   8   STA $27           ; Set HP byte $40.
05:A003   8   8   LDA #$02
05:A005   8   8   STA $26           ; Set contact damage 2.
05:A007   8   8   LDA #$01
05:A009   8   8   STA $28           ; Select receiver 1.
```

### 05:A041

Finish the setup state.

```asm
; Source    M   X   Instruction       Interpretation
05:A041   8   8   STZ $3D           ; Clear three parent phase bytes including +$3E.
05:A043   8   8   STZ $3E
05:A045   8   8   STZ $3F
05:A047   8   8   STZ $0012         ; Clear the scratch byte.
05:A04A   8   8   LDA #$01
05:A04C   8   8   STA $3C           ; Set the parent flag.
05:A04E   8   8   LDA #$7E
05:A050   8   8   STA $3A           ; Load 126 for the first delay.
05:A052   8   8   LDA #$04
05:A054   8   8   STA $02           ; Choose offset four.
05:A056   8   8   RTL
```

### 05:A057

Complete the initial delay.

```asm
; Source    M   X   Instruction       Interpretation
05:A057   8   8   DEC $3A           ; Decrement before testing.
05:A059   8   8   BNE $05:A065      ; Retain the phase while positive.
05:A05B   8   8   LDY #$A4
05:A05D   8   8   JSL $00872F       ; Invoke the shared service on expiry.
05:A061   8   8   LDA #$06
05:A063   8   8   STA $02           ; Choose the final setup step.
05:A065   8   8   RTL
```

### 05:A066

Enter the parent action loop.

```asm
; Source    M   X   Instruction       Interpretation
05:A066   8   8   JSR $A216         ; Update shared state.
05:A069   8   8   LDA #$02
05:A06B   8   8   STA $01           ; Select primary two.
05:A06D   8   8   STZ $02           ; Clear action.
05:A06F   8   8   STZ $03           ; Clear the nested substep.
05:A071   8   8   RTL
```

### 05:A072

Run a parent action and common continuation.

```asm
; Source    M   X   Instruction       Interpretation
05:A072   8   8   LDX $02
05:A074   8   8   JSR ($A081,X)     ; Offset zero leads to the event creation sequence.
05:A077   8   8   JSR $A1E5         ; Apply conditional updates after the selected action.
05:A07A   8   8   JSR $A216         ; Run the common update.
05:A07D   8   8   JSR $A27C         ; Continue even when an allocation failed.
05:A080   8   8   RTL
```

### 05:A089

Dispatch the buildup or allocation substep.

```asm
; Source    M   X   Instruction       Interpretation
05:A089   8   8   LDX $03           ; Read the nested offset from +$03.
05:A08B   8   8   JMP ($A08E,X)     ; The third word selects the creation gate.
```

### 05:A094

Build to the first threshold.

```asm
; Source    M   X   Instruction       Interpretation
05:A094   8   8   LDA $3E
05:A096   8   8   CLC
05:A097   8   8   ADC #$03          ; Add three per update.
05:A099   8   8   AND #$7F          ; Mask the phase modulo 128.
05:A09B   8   8   STA $3E           ; Store the new phase.
05:A09D   8   8   LDA $0880
05:A0A0   8   8   INC A             ; Increment the shared byte in A.
05:A0A1   8   8   CMP #$70
05:A0A3   8   8   BCC $05:A0AB      ; Below $70, skip the state change.
05:A0A5   8   8   LDA #$02
05:A0A7   8   8   STA $03           ; Select offset two at the threshold.
05:A0A9   8   8   LDA #$70
05:A0AB   8   8   STA $0880         ; Store the result capped at $70.
05:A0AE   8   8   RTS
```

### 05:A0AF

Prepare the 120-count delay.

```asm
; Source    M   X   Instruction       Interpretation
05:A0AF   8   8   LDA $3E
05:A0B1   8   8   CLC
05:A0B2   8   8   ADC #$03          ; Add three without masking.
05:A0B4   8   8   STA $3E           ; Store the phase.
05:A0B6   8   8   CMP #$80
05:A0B8   8   8   BCC $05:A0C4      ; Continue until the updated unsigned byte reaches $80.
05:A0BA   8   8   STZ $3E           ; Reset the phase.
05:A0BC   8   8   LDA #$04
05:A0BE   8   8   STA $03           ; Select allocation offset four.
05:A0C0   8   8   LDA #$78
05:A0C2   8   8   STA $3A           ; Load 120 without spending a count yet.
05:A0C4   8   8   RTS
```

### 05:A0DC

Watch actual camera Y after successful event creation.

```asm
; Source    M   X   Instruction       Interpretation
05:A0DC   8   8   LDX $03
05:A0DE   8   8   JSR ($A115,X)     ; Run the current post-creation substep.
05:A0E1   8   8   REP #$20
05:A0E3  16   8   LDA $0884
05:A0E6  16   8   CLC
05:A0E7  16   8   ADC $1E5D
05:A0EA  16   8   STA $05           ; Set parent X using primary camera X and the shared offset.
05:A0EC  16   8   LDA $0886
05:A0EF  16   8   CLC
05:A0F0  16   8   ADC $1E60
05:A0F3  16   8   STA $08           ; Set parent Y using primary camera Y and the shared offset.
05:A0F5  16   8   LDA $1E60
05:A0F8  16   8   CMP #$0600        ; Compare actual camera Y with $0600 independently of the event's bound comparison.
05:A0FB  16   8   BEQ $05:A10C      ; Exact equality takes the terminal branch.
05:A0FD  16   8   CMP #$0680
05:A100  16   8   BMI $05:A105      ; A negative difference from $0680 instead selects a later substep.
05:A102  16   8   SEP #$20          ; Return to byte mode.
05:A104   8   8   RTS
```

### 05:A105

Select the late post-creation step.

```asm
; Source    M   X   Instruction       Interpretation
05:A105  16   8   SEP #$20
05:A107   8   8   LDA #$06
05:A109   8   8   STA $03           ; Write offset six.
05:A10B   8   8   RTS
```

### 05:A10C

Leave the active phase at camera Y $0600.

```asm
; Source    M   X   Instruction       Interpretation
05:A10C  16   8   SEP #$20
05:A10E   8   8   LDA #$04
05:A110   8   8   STA $01           ; Select primary four.
05:A112   8   8   STZ $3C           ; Clear the parent flag.
05:A114   8   8   RTS
```

### 04:D1EF

Guard the player operation by state.

```asm
; Source    M   X   Instruction       Interpretation
04:D1EF   8   8   LDA $09DA
04:D1F2   8   8   CMP #$1E          ; Compare the current player-state byte to $1E.
04:D1F4   8   8   BEQ $04:D1F7      ; Other states return immediately.
04:D1F6   8   8   RTL
```

### 04:D1F7

Check the secondary player flag.

```asm
; Source    M   X   Instruction       Interpretation
04:D1F7   8   8   LDA $0A7D
04:D1FA   8   8   BIT #$10
04:D1FC   8   8   BNE $04:D211      ; Bit 4 set selects a different request.
04:D1FE   8   8   LDA #$80
04:D200   8   8   STA $0A7B         ; Write $80 to the control byte.
04:D203   8   8   LDA #$80
04:D205   8   8   TRB $0A7D         ; Clear bit 7 of the flag byte.
04:D208   8   8   STZ $0A46         ; Clear the auxiliary byte.
04:D20B   8   8   LDA #$20
04:D20D   8   8   TRB $0A7D         ; Clear flag bit 5.
04:D210   8   8   RTL
```

### 04:D211

Record a deferred request.

```asm
; Source    M   X   Instruction       Interpretation
04:D211   8   8   LDA #$40
04:D213   8   8   TSB $0A84         ; Set bit 6 of $0A84 without taking the normal flag-clearing path.
04:D216   8   8   RTL
```

### 80:FBED

Route actor $2E independently of the event.

```asm
; Source    M   X   Instruction       Interpretation
80:FBED   8   8   JSL $07F71E       ; Call the common actor family for both subtypes.
80:FBF1   8   8   RTS               ; Return to the actor pool.
```

### 07:F71E

Separate a zero subtype from its optional companion.

```asm
; Source    M   X   Instruction       Interpretation
07:F71E   8   8   SEP #$30          ; Force byte registers.
07:F720   8   8   LDA $0B
07:F722   8   8   BEQ $07:F727      ; A zero variant enters the first table.
07:F724   8   8   JMP $F7B5         ; A nonzero variant jumps to the second table.
```

### 07:F727

Dispatch subtype zero.

```asm
; Source    M   X   Instruction       Interpretation
07:F727   8   8   LDX $01           ; Read its even primary offset.
07:F729   8   8   JSR ($F72D,X)     ; Call the handler in the table at $07:F72D.
07:F72C   8   8   RTL               ; Return to the actor stub.
```

### 07:F739

Initialize the first rising actor.

```asm
; Source    M   X   Instruction       Interpretation
07:F739   8   8   JSL $02E15C       ; Initialize the shared actor fields and set primary two.
07:F73D   8   8   LDA #$01
07:F73F   8   8   STA $26           ; Force contact damage one.
07:F741   8   8   LDA #$0C
07:F743   8   8   STA $12           ; Set the display selector to $0C.
07:F745   8   8   LDA #$01
07:F747   8   8   STA $27           ; Set HP one.
07:F749   8   8   STZ $30           ; Clear the collision gate.
07:F74B   8   8   LDA #$30
07:F74D   8   8   TSB $11           ; Set attribute mask $30.
07:F74F   8   8   JSR $F83D         ; Try once for another actor of the same family.
07:F752   8   8   REP #$20
07:F754  16   8   LDA $1E66
07:F757  16   8   CLC
07:F758  16   8   ADC #$0080
07:F75B  16   8   STA $05           ; Set X to effective camera left plus 128.
07:F75D  16   8   LDA $1E6A
07:F760  16   8   CLC
07:F761  16   8   ADC #$01BC
07:F764  16   8   STA $08           ; Set Y to effective camera top plus $01BC, or 444 pixels.
07:F766  16   8   LDA #$C459
07:F769  16   8   STA $20           ; Use descriptor $C459.
07:F76B  16   8   LDA #$00F8
07:F76E  16   8   STA $34           ; Set the independent word countdown to 248.
07:F770  16   8   SEP #$20
07:F772   8   8   STZ $02           ; Clear the action byte.
07:F774   8   8   RTS
```

### 07:F775

Raise the first actor while its count is nonzero.

```asm
; Source    M   X   Instruction       Interpretation
07:F775   8   8   REP #$20
07:F777  16   8   LDA $1E66
07:F77A  16   8   CLC
07:F77B  16   8   ADC #$0080
07:F77E  16   8   STA $05           ; Recompute integer X from the effective left bound.
07:F780  16   8   LDA $34
07:F782  16   8   BEQ $07:F78A      ; An already-zero timer selects the bound-relative Y branch.
07:F784  16   8   DEC $34           ; Decrement the word count.
07:F786  16   8   DEC $08           ; Decrement integer actor Y even on the 1 to 0 edge.
07:F788  16   8   BRA $07:F793      ; Rejoin the player test. This path performs 248 decrements, while event scroll performs 247 increments.
```

### 07:F78A

Follow the moving top bound after 248 actor motion calls.

```asm
; Source    M   X   Instruction       Interpretation
07:F78A  16   8   LDA $1E6A
07:F78D  16   8   CLC
07:F78E  16   8   ADC #$00C4        ; Add 196. This equals the initial 444 minus 248.
07:F791  16   8   STA $08           ; Store the new integer Y.
07:F793  16   8   LDA #$C459
07:F796  16   8   STA $20           ; Both paths select descriptor $C459.
07:F798  16   8   LDA $09DD
07:F79B  16   8   CMP #$0900        ; Test the same $0900 player threshold as the parent event.
07:F79E  16   8   SEP #$20
07:F7A0   8   8   BCS $07:F7AB      ; At or beyond the threshold skip contact and visibility.
07:F7A2   8   8   JSL $04CB31       ; Check player contact.
07:F7A6   8   8   JSL $02D636       ; Refresh visibility afterward.
07:F7AA   8   8   RTS
```

### 07:F7AB

Request actor retirement.

```asm
; Source    M   X   Instruction       Interpretation
07:F7AB   8   8   LDA #$04
07:F7AD   8   8   STA $01           ; Select primary four without examining the event state.
07:F7AF   8   8   RTS
```

### 07:F7B0

Release the first actor.

```asm
; Source    M   X   Instruction       Interpretation
07:F7B0   8   8   JSL $02D917       ; Invoke linked-record cleanup.
```

### 07:F7B4

Return after the release helper.

```asm
; Source    M   X   Instruction       Interpretation
07:F7B4   8  16   RTS               ; Return with byte A and word indexes.
```

### 07:F83D

Attempt the optional second actor from the first actor's setup.

```asm
; Source    M   X   Instruction       Interpretation
07:F83D   8   8   PHP               ; Save caller status.
07:F83E   8   8   SEP #$20
07:F840   8   8   JSL $02D8A7       ; Scan the actor pool again.
07:F844   8   8   BNE $07:F883      ; A failed request skips all slot writes and is not retried here.
07:F846   8   8   REP #$30
07:F848  16  16   LDA $1E66
07:F84B  16  16   CLC
07:F84C  16  16   ADC #$0080
07:F84F  16  16   STA $0005,X       ; Store effective left plus 128.
07:F852  16  16   LDA $1E6A
07:F855  16  16   CLC
07:F856  16  16   ADC #$00F0
07:F859  16  16   STA $0008,X       ; Store effective top plus 240.
07:F85C  16  16   SEP #$20
07:F85E   8  16   INC $0000,X       ; Mark the second actor active.
07:F861   8  16   LDA $11
07:F863   8  16   STA $0011,X       ; Copy parent attribute flags.
07:F866   8  16   LDA $18
07:F868   8  16   STA $0018,X       ; Copy the resource index.
07:F86B   8  16   LDA $0A
07:F86D   8  16   STA $000A,X       ; Copy actor ID $2E.
07:F870   8  16   LDA $16
07:F872   8  16   STA $0016,X       ; Copy the assembly index.
07:F875   8  16   LDA #$01
07:F877   8  16   STA $000B,X       ; Select subtype one.
07:F87A   8  16   STZ $0001,X       ; Clear primary, action and substep bytes.
07:F87D   8  16   STZ $0002,X
07:F880   8  16   STZ $0003,X
07:F883   8  16   PLP               ; Restore the first actor's status.
```

### 07:F884

Return to the first actor.

```asm
; Source    M   X   Instruction       Interpretation
07:F884   8   8   RTS               ; Resume without an allocation-result test.
```

### 07:F7B5

Dispatch a nonzero variant.

```asm
; Source    M   X   Instruction       Interpretation
07:F7B5   8   8   LDX $01           ; Read the primary offset.
07:F7B7   8   8   JSR ($F7BB,X)     ; Use a second six-word table beginning at $07:F7BB.
07:F7BA   8   8   RTL
```

### 07:F7C7

Initialize subtype one.

```asm
; Source    M   X   Instruction       Interpretation
07:F7C7   8   8   JSL $02E15C       ; Run the standard actor initializer.
07:F7CB   8   8   LDA #$0C
07:F7CD   8   8   STA $12           ; Set the display selector.
07:F7CF   8   8   LDA #$30
07:F7D1   8   8   TSB $11           ; Apply attribute mask $30.
07:F7D3   8   8   JSR $F821         ; Prepare the auxiliary contact pass.
07:F7D6   8   8   JSR $F803         ; Update the bound-relative position.
07:F7D9   8   8   JSR $F82E         ; Run the conditional follow-up.
07:F7DC   8   8   RTS
```

### 07:F7DD

Update the second actor before testing the player threshold.

```asm
; Source    M   X   Instruction       Interpretation
07:F7DD   8   8   JSR $F821         ; Call the prepass before replacing the position.
07:F7E0   8   8   JSR $F803         ; Set X and Y relative to the effective bounds.
07:F7E3   8   8   JSR $F82E         ; Run the post-pass.
07:F7E6   8   8   REP #$20
07:F7E8  16   8   LDA $09DD
07:F7EB  16   8   CMP #$0900        ; Compare integer player X with $0900.
07:F7EE  16   8   SEP #$20
07:F7F0   8   8   BCS $07:F7F9      ; Carry set schedules retirement.
07:F7F2   8   8   JSL $02D636       ; Refresh visibility.
07:F7F6   8   8   STZ $0E           ; Clear the visibility byte after that call.
07:F7F8   8   8   RTS
```

### 07:F7F9

Schedule removal of the second actor.

```asm
; Source    M   X   Instruction       Interpretation
07:F7F9   8   8   LDA #$04
07:F7FB   8   8   STA $01           ; Select primary four.
07:F7FD   8   8   RTS
```

### 07:F7FE

Retire the second actor.

```asm
; Source    M   X   Instruction       Interpretation
07:F7FE   8   8   JSL $02D917       ; Invoke linked-record cleanup.
```

### 07:F802

Return after the release helper.

```asm
; Source    M   X   Instruction       Interpretation
07:F802   8  16   RTS               ; Return with byte A and word indexes.
```

### 07:F803

Position the second actor.

```asm
; Source    M   X   Instruction       Interpretation
07:F803   8   8   PHP
07:F804   8   8   REP #$20
07:F806  16   8   LDA #$C459
07:F809  16   8   STA $20           ; Install descriptor $C459.
07:F80B  16   8   LDA $1E66
07:F80E  16   8   CLC
07:F80F  16   8   ADC #$0080        ; Add 128 to the effective left bound.
07:F812  16   8   STA $05           ; Write the integer X word.
07:F814  16   8   LDA $1E6A
07:F817  16   8   CLC
07:F818  16   8   ADC #$00F0        ; Add 240 to the effective top bound.
07:F81B  16   8   STA $08           ; Write the integer Y word.
07:F81D  16   8   SEP #$20
07:F81F   8   8   PLP               ; Restore the byte-mode caller.
```

### 07:F820

Return after the coordinate update.

```asm
; Source    M   X   Instruction       Interpretation
07:F820   8   8   RTS               ; Resume at the auxiliary post-pass.
```

### 07:F821

Prepare the contact status byte.

```asm
; Source    M   X   Instruction       Interpretation
07:F821   8   8   PHP
07:F822   8   8   SEP #$20
07:F824   8   8   LDA #$80
07:F826   8   8   STA $2C           ; Start +$2C at $80.
07:F828   8   8   JSL $04BFAE       ; Call the external contact helper.
07:F82C   8   8   PLP               ; Restore the saved status.
```

### 07:F82D

Return from the prepass.

```asm
; Source    M   X   Instruction       Interpretation
07:F82D   8   8   RTS               ; The caller next updates coordinates.
```

### 07:F82E

Gate the second contact call.

```asm
; Source    M   X   Instruction       Interpretation
07:F82E   8   8   PHP
07:F82F   8   8   SEP #$30
07:F831   8   8   LDA $2C
07:F833   8   8   AND #$7F          ; Keep only the low seven bits of +$2C.
07:F835   8   8   BEQ $07:F83B      ; Skip the follow-up when all are zero.
07:F837   8   8   JSL $04C07F       ; Invoke the external helper after repositioning.
07:F83B   8   8   PLP               ; Restore caller status.
```

### 07:F83C

Return from the post-pass.

```asm
; Source    M   X   Instruction       Interpretation
07:F83C   8   8   RTS               ; Continue the selected actor state.
```

### 02:E15C

Initialize an actor record by a five-byte ID directory.

```asm
; Source    M   X   Instruction       Interpretation
02:E15C   8   8   REP #$30
02:E15E  16  16   STZ $30           ; Clear the auxiliary word.
02:E160  16  16   LDA $0A
02:E162  16  16   AND #$00FF        ; Use only the actor ID.
02:E165  16  16   DEC A             ; Convert to a zero-based index.
02:E166  16  16   STA $0000
02:E169  16  16   ASL A
02:E16A  16  16   ASL A
02:E16B  16  16   CLC
02:E16C  16  16   ADC $0000         ; Add the original index after two shifts, yielding 5 times (ID minus 1).
02:E16F  16  16   STA $0000
02:E172  16  16   TAX
02:E173  16  16   STZ $1A           ; Begin clearing the initial movement words.
02:E175  16  16   STZ $1C
02:E177  16  16   STZ $1E
02:E179  16  16   SEP #$20
02:E17B   8  16   LDA #$02
02:E17D   8  16   STA $01           ; Select active primary two.
02:E17F   8  16   LDA $E290,X
02:E182   8  16   STA $26           ; Install base damage.
02:E184   8  16   LDA $E291,X
02:E187   8  16   STA $27           ; Install base health.
02:E189   8  16   LDA $E292,X
02:E18C   8  16   STA $28           ; Install the receiver.
02:E18E   8  16   LDA $E28E,X
02:E191   8  16   STA $16           ; Install the assembly selector.
02:E193   8  16   LDA $E28F,X       ; Read the mapping index.
02:E196   8  16   XBA
02:E197   8  16   LDA #$00
02:E199   8  16   XBA
02:E19A   8  16   TAX
02:E19B   8  16   LDA $7F8200,X
02:E19F   8  16   STA $18           ; Copy its runtime resource byte.
02:E1A1   8  16   LDA $7F8300,X
02:E1A5   8  16   STA $11           ; Copy its attribute byte.
02:E1A7   8  16   STZ $10           ; Clear the companion flag byte.
02:E1A9   8  16   SEP #$30          ; Return to byte widths.
02:E1AB   8   8   RTL
```

### 00:E0C6

Interpret the secondary camera state used by the event.

```asm
; Source    M   X   Instruction       Interpretation
00:E0C6   8   8   PHP               ; Preserve flags and the caller direct page.
00:E0C7   8   8   PHD
00:E0C8   8   8   REP #$20
00:E0CA  16   8   LDA #$1E98
00:E0CD  16   8   TCD               ; Set D to $1E98.
00:E0CE  16   8   LDX $12
00:E0D0  16   8   BNE $00:E0DA      ; A nonzero +$12 skips capture of previous X and Y.
00:E0D2  16   8   LDA $05
00:E0D4  16   8   STA $22           ; Copy X into the previous-position field.
00:E0D6  16   8   LDA $08
00:E0D8  16   8   STA $24           ; Copy Y likewise.
00:E0DA  16   8   LDX $01           ; Read the mode byte at $1E99.
00:E0DC  16   8   JSR ($E0F3,X)     ; Mode $0C selects an immediate return.
00:E0DF  16   8   LDX $00
00:E0E1  16   8   BEQ $00:E0E6      ; With $1E98 zero the extra post-pass is skipped.
00:E0E3  16   8   JSR $B889
00:E0E6  16   8   LDA $05
00:E0E8  16   8   STA $00B9         ; Write integer X to the BG2 shadow.
00:E0EB  16   8   LDA $08
00:E0ED  16   8   STA $00BB         ; Write integer Y to its shadow.
00:E0F0  16   8   PLD               ; Restore D.
00:E0F1  16   8   PLP               ; Restore flags.
```

### 00:E111

Hold the secondary coordinates.

```asm
; Source    M   X   Instruction       Interpretation
00:E111  16   8   RTS               ; This table entry returns without moving either coordinate.
```

### 00:B4FF

Register a task before returning to event setup.

```asm
; Source    M   X   Instruction       Interpretation
00:B4FF   8   8   JSR $B503         ; Enter the scheduler installer.
00:B502   8   8   RTL               ; Return to the waiting caller with no transfer-completion test.
```

### 00:B503

Write the deferred entry to scheduler slot $10.

```asm
; Source    M   X   Instruction       Interpretation
00:B503   8   8   PHX
00:B504   8   8   PHY
00:B505   8   8   PHP               ; Preserve state after saving both caller indexes.
00:B506   8   8   PHD
00:B507   8   8   REP #$20
00:B509  16   8   SEP #$10
00:B50B  16   8   LDA #$0000
00:B50E  16   8   TCD               ; Set scratch D to zero.
00:B50F  16   8   LDA #$B51C        ; Load the code word $B51C in program bank zero.
00:B512  16   8   LDX #$10          ; Select scheduler byte offset $10.
00:B514  16   8   JSR $81A3         ; Install the entry and active flag.
00:B517  16   8   PLD               ; Restore D.
00:B518  16   8   PLP               ; Restore caller widths.
```

### 00:B519

Unwind the installer.

```asm
; Source    M   X   Instruction       Interpretation
00:B519   8   8   PLY               ; Restore saved byte Y.
00:B51A   8   8   PLX               ; Restore saved byte X.
00:B51B   8   8   RTS
```

### 00:81A3

Write a two-word scheduler record.

```asm
; Source    M   X   Instruction       Interpretation
00:81A3  16   8   PHP
00:81A4  16   8   REP #$20          ; Force word writes.
00:81A6  16   8   STA $32,X         ; Store the entry at $32 plus X, hence $0042 for this request.
00:81A8  16   8   LDA #$0101
00:81AB  16   8   STA $30,X         ; Store $0101 at $30 plus X.
00:81AD  16   8   PLP               ; Restore status.
```

### 00:81AE

Return to the installer.

```asm
; Source    M   X   Instruction       Interpretation
00:81AE  16   8   RTS               ; Resume with word A and byte X on this route.
```

### 00:813C

Consume a scheduled entry.

```asm
; Source    M   X   Instruction       Interpretation
00:813C   8   8   STX $A0           ; Record the active slot index.
00:813E   8   8   LDA #$03
00:8140   8   8   STA $30,X         ; Mark its state three.
00:8142   8   8   LDA $37,X
00:8144   8   8   XBA               ; Combine the saved stack bytes.
00:8145   8   8   LDA $36,X
00:8147   8   8   TCS               ; Switch stack pointer.
00:8148   8   8   JMP ($0032,X)     ; Use the bank-zero word at $0032 plus X. Slot $10 reaches $00:B51C.
```

### 00:B51C

Read the background transfer selector at task execution.

```asm
; Source    M   X   Instruction       Interpretation
00:B51C   8   8   REP #$20          ; Use a word accumulator.
00:B51E  16   8   SEP #$10          ; Use byte indexes.
00:B520  16   8   STZ $F9           ; Clear the work word.
00:B522  16   8   LDY $F2           ; Read $F2 at this later time.
00:B524  16   8   LDA $F3C3,Y       ; With DBR $06 and selector $90, $F3C3 plus $90 points to $06:F453.
00:B527  16   8   STA $F3           ; Save the directory word $F63C in low scratch.
00:B529  16   8   LDY #$00
00:B52B  16   8   LDX $A4           ; Start from the current queue offset.
00:B52D  16   8   LDA ($F3),Y       ; Read a selector byte indirectly from the list.
00:B52F  16   8   INY
00:B530  16   8   AND #$00FF
00:B533  16   8   CMP #$00FF
00:B536  16   8   BEQ $00:B59E      ; The $FF sentinel leads to publication.
00:B538  16   8   SEP #$20
00:B53A   8   8   STA $98           ; Save the selected resource index.
00:B53C   8   8   REP #$20
00:B53E  16   8   JSR $B711         ; Request its staging worker.
```

### 00:B541

Wait for staging and append an eight-byte transfer descriptor.

```asm
; Source    M   X   Instruction       Interpretation
00:B541  16   8   JSR $8162         ; Yield through the scheduler.
00:B544  16   8   LDA $F5
00:B546  16   8   BNE $00:B541      ; Repeat while the pending word is nonzero.
00:B548  16   8   PHX
00:B549  16   8   REP #$10
00:B54B  16  16   LDA $98
00:B54D  16  16   AND #$00FF
00:B550  16  16   ASL A             ; Double the resource ID for a word lookup.
00:B551  16  16   TAX
00:B552  16  16   LDA $7F8000,X     ; Read the staging base once the worker is ready.
00:B556  16  16   STA $06           ; Save the base.
00:B558  16  16   SEP #$10
00:B55A  16   8   PLX
00:B55B  16   8   STZ $02           ; Reset the running source offset.
00:B55D  16   8   LDA ($F3),Y       ; Read the transfer size and advance the cursor twice.
00:B55F  16   8   INY
00:B560  16   8   INY
00:B561  16   8   STA $0503,X       ; Store the byte count at queue offset three.
00:B564  16   8   STA $08
00:B566  16   8   LDA ($F3),Y       ; Read the packed destination word.
00:B568  16   8   INY
00:B569  16   8   INY
00:B56A  16   8   STA $04           ; Save the original word for its end flag.
00:B56C  16   8   AND #$7FFF        ; Clear bit 15 for the actual destination.
00:B56F  16   8   STA $0501,X       ; Store the destination at offset one.
00:B572  16   8   LDA #$0000
00:B575  16   8   CLC
00:B576  16   8   ADC $06
00:B578  16   8   CLC
00:B579  16   8   ADC $02
00:B57B  16   8   STA $0505,X       ; Store the source low word at offset five.
00:B57E  16   8   LDA $02
00:B580  16   8   CLC
00:B581  16   8   ADC $08
00:B583  16   8   STA $02           ; Advance the running source offset by the count.
00:B585  16   8   SEP #$20
00:B587   8   8   LDA #$7F
00:B589   8   8   STA $0507,X       ; Use bank $7F for the staging buffer.
00:B58C   8   8   LDA #$80
00:B58E   8   8   STA $0500,X       ; Write control byte $80.
00:B591   8   8   TXA
00:B592   8   8   CLC
00:B593   8   8   ADC #$08          ; Advance the byte cursor by eight.
00:B595   8   8   TAX
00:B596   8   8   REP #$20
00:B598  16   8   LDA $04
00:B59A  16   8   BPL $00:B55D      ; A nonnegative packed destination continues the same resource.
00:B59C  16   8   BRA $00:B52D      ; A negative one fetches the next selector.
```

### 00:B59E

Publish the cursor and release the task.

```asm
; Source    M   X   Instruction       Interpretation
00:B59E  16   8   SEP #$20
00:B5A0   8   8   STX $A4           ; Store the queue cursor after encountering $FF.
00:B5A2   8   8   JMP $815A         ; Tail transfer to scheduler cleanup.
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/x3-open-event-audit.md`
- `docs/parity/native-code/x3/x3-camera-scroll.md`
- `docs/bosses/X3.md`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp.LevelSandbox/Assets/Levels/X3/11.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X3/13.xlevel`
- `XSharp.Bosses.X3/Module.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `docs/parity/native-code/x3/x3-proximity.md`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Sigma/CapSigma.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Sigma/KaiserSigma.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Sigma/SigmaVirus.cs`
- `XSharp.Enemies.X3/Module.cs`

## Open questions

- Static control flow and event package comparison only. The route depends on combat and controller state, free records and clean substates. Live admission, the identities of individual boss forms, animation, collision and elapsed frames remain unverified. Actor $60 watches actual camera Y separately from the event's check of the bottom bound.
- The event allocator tests the first word. The actor $60 writer leaves +$0C untouched and cleanup reads that link conditionally. External initialization or reuse may change the link. No stale write is asserted.
- The task reads shared $F2 at execution. The decoded request assumes selector $90 remains and DBR is $06. The queue producer does not establish the time of transfer, final visibility or the last writer to layer control.
- Package 13 retains the actor as original_object. The loader can route it to AddObjectEvent, which tries the active content registry. The reviewed X3 boss registrations and Sigma class shells do not establish a managed $5E to $60 transition or creation of event $20. A generic object record alone does not demonstrate that behavior.

# X3 — Interrupted first airborne arm shot and pending request ownership

On X3 USA, four exits from action $4E call $04:9C31 before changing to a ladder mount, a wall kick or a wall slide. In M8/X8 with D=$09D8, the helper rejects an already committed first shot or empty first stock. Otherwise it replaces +$59, spends +$8E and sets +$A9 to eight before any allocation. Every caller then clears +$7E bit 0 and proceeds regardless of admission. The ordinary animation marker takes a different route and allocates before spending stock. With DBR $06, selection +$33 zero and tiers 1 or 2, both routes select type $1D for X and $01 or $03 for Zero. XSharp keeps an interrupted X3 buster request in the optional player runtime state until the incoming wall action can reserve a slot.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player D=$09D8 | +$01 | 1 | Outer player phase. Offset two selects active processing. | `04:8054` |
| Player D=$09D8 | +$02 | 1 | Player action used directly as a byte offset into program-bank words at $04:824B. The first airborne shot is $4E, the second $50. | `04:823F`, `04:B900` |
| Player D=$09D8 | +$03 | 1 | Even substate. The first sequence uses zero, two and four. The action setter clears it. | `04:98AB`, `04:98B8`, `04:99F1`, `04:B902` |
| Player D=$09D8 | +$0F | 1 | Sequence flags. The low three bits save phase on landing. Bits 4, 6 and 7 are chain, emission and completion markers. | `04:98DB`, `04:999B`, `04:99B6`, `04:99C8` |
| Player D=$09D8 | +$1C | 2 | Vertical speed. Cleared as individual bytes on head contact and jump release. Compared as a word on the continuing path. | `04:98EA`, `04:98EC`, `04:98F7`, `04:9901`, `04:9903`, `04:99DD`, `04:99E1` |
| Player D=$09D8 | +$2C | 1 | Contact mask included in +$5E. Bit 7 admits a direct kick and bit 6 supplies its side. | `04:8010`, `04:9923` |
| Player D=$09D8 | +$2D | 1 | Side code. Value $36 suppresses the held-contact interruption in both airborne sequences. | `04:998C`, `04:9AE1` |
| Player D=$09D8 | +$33 | 1 | Weapon selection. Selection zero underlies the demonstrated direct and queued type equivalence. | `04:A33A`, `04:A4D2`, `04:A521` |
| Player D=$09D8 | +$35 | 1 | Active shot count. Both routes increment only when activating a record. | `04:9CD9`, `04:A346`, `04:A39B` |
| Player D=$09D8 | +$37 | 1 | Held directions in bits 0 and 1, Up in bit 3 and held Jump in bit 7. | `04:98FB`, `04:9905`, `04:9984` |
| Player D=$09D8 | +$3B | 1 | New Shot and Jump inputs in bits 6 and 7. A queued launch does not require another Shot edge. | `04:98A1`, `04:991D`, `04:8996` |
| Player D=$09D8 | +$4E | 1 | On the ladder path holds follow-up action $2A. The kick separately uses this byte as a countdown. | `04:9918`, `04:9ED3`, `04:887E` |
| Player D=$09D8 | +$4F | 1 | Kick facing obtained by flipping side bit 6 of Y. Both interruption helpers leave Y intact. | `04:A786` |
| Player D=$09D8 | +$57 | 1 | Charge counter tested after increment. Thresholds $8C and $C8 produce the two demonstrated tier values. | `04:AC8E`, `04:AC90`, `04:ACFC`, `04:ACFE` |
| Player D=$09D8 | +$58 | 1 | Charge phase set to eight then ten at the two thresholds. | `04:ACA3`, `04:AD06` |
| Player D=$09D8 | +$59 | 1 | Pending request at $0A31. First interruption replaces it with $06 or an indexed code. Early rejection and post-scan cleanup in the moving launcher both clear it. | `04:9C48`, `04:9C66`, `04:8882`, `04:8992`, `04:9F6D`, `04:A32C`, `04:A342`, `04:A404`, `04:A4FF` |
| Player D=$09D8 | +$5E | 1 | Latched contact mask from +$2B OR +$2C. Side bits are tested against held directions. Bits 2 and 3 indicate support and overhead contact. | `04:8012`, `04:98D5`, `04:9988` |
| Player D=$09D8 | +$7E | 1 | Bit 0 is set on airborne entry and cleared on interruption irrespective of pending-shot admission. | `04:98BC`, `04:9CF9`, `04:9A05` |
| Player D=$09D8 | +$81 | 1 | Set to one by the direct latched kick before the first-stock helper. | `04:992A`, `04:992C` |
| Player D=$09D8 | +$87 | 1 | Bit 1 buffers a second shot. Bit 2 is set on completion of the first sequence. | `04:98A9`, `04:99BC`, `04:99CE`, `04:9A14`, `04:9A18` |
| Player D=$09D8 | +$8A | 1 | Combined condition from $1F1D, +$30 and +$88. Nonzero permits the ordinary kick path for side results $3E and $3F. | `04:801B`, `04:9956`, `04:9965` |
| Player D=$09D8 | +$8E | 1 | First stored tier at $0A66. Zero means empty. Both interruption and successful direct emission clear this byte. | `04:80CC`, `04:ACB1`, `04:AD0A`, `04:9C37`, `04:9C4A`, `04:9C8D`, `04:9C9A` |
| Player D=$09D8 | +$8F | 1 | Independent second tier at $0A67. Only the adjacent helper consumes this reserve on interruption. | `04:80CE`, `04:ACB3`, `04:AD0C`, `04:9C57`, `04:9C68` |
| Player D=$09D8 | +$90 | 1 | Low three phase bits carried across landing. Added to the entry base then cleared. | `04:98CA`, `04:98D3`, `04:98DF` |
| Player D=$09D8 | +$A5 | 1 | Commit flags at $0A7D. Mask $02 guards the first debit, mask $08 guards the second. First entry clears its mask and a successful marker sets it. | `04:98D1`, `04:99AA`, `04:9A25`, `04:9C31`, `04:9C51` |
| Player D=$09D8 | +$A9 | 1 | Pending record parameter at $0A81. First interruption sets eight and second clears it. Guard failure leaves the previous value alone. | `04:9C4E`, `04:9C6A`, `04:A3A7` |
| Player D=$09D8 | +$AC | 1 | Bit 0 inhibits the buffer. Bit 5 can reject a moving shot. Bit 7 preserves the blink on second cleanup. | `04:989B`, `04:AC8C`, `04:A334`, `04:AD8A` |
| Player D=$09D8 | +$B6 | 1 | Selector at $0A8E. Zero is X, two is Zero. The request helper tests zero versus nonzero, while both type lookups use the actual value. | `04:80C3`, `03:AC76`, `04:9C3B`, `04:9C5B`, `04:9C89`, `04:A4F8` |
| Player D=$09D8 | +$B7 | 1 | Saber reserve. Left unchanged by the first interruption and tested by second cleanup. | `04:80D0`, `04:ACB5`, `04:AD1B`, `04:AD8E` |
| DBR $06 | $B332 | 3 | Verified request entries for tiers 0 through 2 are $00, $02, $08. The guards skip index zero. The size describes this prefix only. | `04:9C43`, `04:9C5F` |
| DBR $06 | $B336 | 13 | Examined prefix through index 12. Four times selector plus floor(request/2) yields indices 3, 9 and 12 for the observed first-shot inputs. Resulting types are $1D, $01 and $03. | `04:A507` |
| DBR $06 | $B3F4 | 7 | Examined prefix through index 6. Two times selector plus first tier yields $1D for indices 1 and 2, $01 for 5 and $03 for 6. | `04:9C90` |
| Shared low RAM | $1F1E | 1 | Type plus one interlock. Blocks the moving launcher before allocation. Both builders publish it. | `04:9C97`, `04:A34C`, `04:A383` |
| Weapon slot $10D8 + $40*i | +$00 | 2 | Allocator tests the word for zero across nine records. Activation increments only the low byte. | `02:D8C9`, `04:9CD6`, `04:A39D` |
| Weapon slot $10D8 + $40*i | +$0A | 1 | Type byte. The direct path uses the first tier and the queued path converts the request. | `04:9C93`, `04:A50A`, `04:A54F` |
| Weapon slot $10D8 + $40*i | +$0B | 1 | Character byte for the ordinary buster. | `04:9CCD`, `04:A3B6` |
| Weapon slot $10D8 + $40*i | +$18 | 1 | First shot parameter eight. Direct assignment or a later copy of +$A9 after admission. | `04:9C9E`, `04:A3A0`, `04:A3A9` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:9AE8` | `51 9C` | `04` | `04:9C51` | `04:9AE7` | Action $50 uses the second tier. |
| `04:9AEB` | `F7 9C` | `04` | `04:9CF7` | `04:9AEA` | Clear the action lock. |
| `04:9AEE` | `8D A7` | `04` | `04:A78D` | `04:9AED` | Choose slide. |
| `04:9C6D` | `88 AD` | `04` | `04:AD88` | `04:9C6C` | Conditional blink cleanup after a second debit. |
| `04:AD97` | `D6 B6` | `04` | `04:B6D6` | `04:AD96` | Shared blink reset. |
| `04:80C1` | `D0 81` | `04` | `04:81D0` | `04:8056` | Outer offset $02 selects active player processing. |
| `04:8299` | `9B 98` | `04` | `04:989B` | `04:8241` | Action $4E selects the first airborne arm sequence. |
| `04:829B` | `F4 99` | `04` | `04:99F4` | `04:8241` | Action $50 selects the second sequence. |
| `04:825B` | `37 88` | `04` | `04:8837` | `04:8241` | Action $10 selects the kick. |
| `04:825D` | `58 89` | `04` | `04:8958` | `04:8241` | Action $12 selects the slide. |
| `04:826F` | `9D 9E` | `04` | `04:9E9D` | `04:8241` | Action $24 selects the ladder mount. |
| `04:8275` | `51 9F` | `04` | `04:9F51` | `04:8241` | Action $2A selects ladder movement. |
| `04:8295` | `FC 93` | `04` | `04:93FC` | `04:8241` | Action $4A selects the grounded first sequence. |
| `04:98B0` | `B6 98` | `04` | `04:98B6` | `04:98AD` | Substate zero begins the airborne first sequence. |
| `04:98B2` | `D5 98` | `04` | `04:98D5` | `04:98AD` | Substate two runs the contact checks. |
| `04:98B4` | `EB 99` | `04` | `04:99EB` | `04:98AD` | Substate four decrements a timer. |
| `04:80BF` | `C3 80` | `04` | `04:80C3` | `04:8056` | Offset zero initializes the player. |
| `04:895D` | `61 89` | `04` | `04:8961` | `04:895A` | Slide initialization. |
| `04:895F` | `92 89` | `04` | `04:8992` | `04:895A` | Slide continuation. |
| `04:883E` | `7E 88` | `04` | `04:887E` | `04:8839` | Kick pending-request window. |
| `04:99F9` | `FF 99` | `04` | `04:99FF` | `04:99F6` | Initialize action $50. |
| `04:99FB` | `2A 9A` | `04` | `04:9A2A` | `04:99F6` | Continue the second sequence. |
| `04:8009` | `FB CA 04` | encoded | `04:CAFB` | `04:8008` | Call the player helper before capturing contacts. |
| `04:8249` | `00 A6` | `04` | `04:A600` | `04:8248` | Continue after the selected action. |
| `04:98C5` | `3C A6` | `04` | `04:A63C` | `04:98C4` | Shared player setup. |
| `04:98CD` | `F4 B8` | `04` | `04:B8F4` | `04:98CC` | Initialize the airborne sequence. |
| `04:98E4` | `73 A8` | `04` | `04:A873` | `04:98E3` | Switch to action $4A without calling the interruption helper. |
| `04:98F5` | `A6 AF` | `04` | `04:AFA6` | `04:98F4` | Apply the held-direction speed. This routine saves status and restores it at $AFBC. |
| `04:990C` | `23 B7` | `04` | `04:B723` | `04:990B` | Compare up to three samples to $12 and retain the signed correction in +$86. |
| `04:9911` | `31 9C` | `04` | `04:9C31` | `04:9910` | Try to queue the uncommitted first shot. |
| `04:9914` | `F7 9C` | `04` | `04:9CF7` | `04:9913` | Clear the lock even if the queue did nothing. |
| `04:991B` | `9D A8` | `04` | `04:A89D` | `04:991A` | Enter action $24. |
| `04:992F` | `31 9C` | `04` | `04:9C31` | `04:992E` | No headroom test on this route. The helper preserves Y. |
| `04:9932` | `F7 9C` | `04` | `04:9CF7` | `04:9931` | Clear bit 0 without disturbing the saved side. |
| `04:9935` | `7D A7` | `04` | `04:A77D` | `04:9934` | The kick consumes Y, ignoring A and flags. |
| `04:9938` | `88 C9 04` | encoded | `04:C988` | `04:9937` | Headroom service switches to X16 for sampling and back to X8 at $C9CC. |
| `04:993E` | `52 CA 04` | encoded | `04:CA52` | `04:993D` | Carry set identifies contact with Y=$00 or $40. |
| `04:994E` | `31 9C` | `04` | `04:9C31` | `04:994D` | Queue at most one first stock, preserving the probe side. |
| `04:9951` | `F7 9C` | `04` | `04:9CF7` | `04:9950` | Always unlock. |
| `04:9954` | `7D A7` | `04` | `04:A77D` | `04:9953` | Kick regardless of queue result. |
| `04:995F` | `6F D0 04` | encoded | `04:D06F` | `04:995E` | Run the special handling. |
| `04:9963` | `F7 9C` | `04` | `04:9CF7` | `04:9962` | Unlock and return without queuing the interruption. |
| `04:996A` | `F7 9C` | `04` | `04:9CF7` | `04:9969` | Zero unlocks without the first debit. |
| `04:996D` | `5D A8` | `04` | `04:A85D` | `04:996C` | Transfer to the alternate action. |
| `04:9974` | `F7 9C` | `04` | `04:9CF7` | `04:9973` | Nonzero unlocks directly. |
| `04:9977` | `FE A6` | `04` | `04:A6FE` | `04:9976` | Alternate transfer bypasses $9C31. |
| `04:997A` | `0F A3` | `04` | `04:A30F` | `04:9979` | Test the additional action. |
| `04:997F` | `F7 9C` | `04` | `04:9CF7` | `04:997E` | Otherwise unlock without spending first stock here. |
| `04:9982` | `C1 A8` | `04` | `04:A8C1` | `04:9981` | The selected transition bypasses the held-contact check. |
| `04:9993` | `31 9C` | `04` | `04:9C31` | `04:9992` | Debit pending first stock before changing action. This call does not allocate. |
| `04:9996` | `F7 9C` | `04` | `04:9CF7` | `04:9995` | Unlock on all returns. |
| `04:9999` | `8D A7` | `04` | `04:A78D` | `04:9998` | Choose action $12 without running the ordinary marker. |
| `04:99A0` | `C4 D8 02` | encoded | `02:D8C4` | `04:999F` | Request a free weapon slot. This long call returns M8/X16 on both paths. |
| `04:99A6` | `86 9C` | `04` | `04:9C86` | `04:99A5` | Initialize the free slot and consume stock directly. |
| `04:99C3` | `2A A6` | `04` | `04:A62A` | `04:99C2` | Read direction again before the chain. |
| `04:99C6` | `8F A8` | `04` | `04:A88F` | `04:99C5` | Select the second airborne action $50. |
| `04:99D1` | `F7 9C` | `04` | `04:9CF7` | `04:99D0` | Clear active lock. |
| `04:99D4` | `5B A7` | `04` | `04:A75B` | `04:99D3` | Leave through the fall action. |
| `04:99D7` | `FB B8` | `04` | `04:B8FB` | `04:99D6` | Continue the sequence. |
| `04:99E6` | `6C B8` | `04` | `04:B86C` | `04:99E5` | Player movement service. |
| `04:99E9` | `40 B5` | `04` | `04:B540` | `04:99E8` | Continue through terrain processing. |
| `04:80C6` | `A6 DB 04` | encoded | `04:DBA6` | `04:80C5` | Shared initialization. |
| `04:9CD3` | `2B 80 01` | encoded | `01:802B` | `04:9CD2` | Issue the shared request, retaining the slot index. |
| `04:A78B` | `00 B9` | `04` | `04:B900` | `04:A78A` | Commit action $10. |
| `04:A798` | `00 B9` | `04` | `04:B900` | `04:A797` | Action $12 begins with substate zero. No weapon allocation here. |
| `04:A878` | `00 B9` | `04` | `04:B900` | `04:A877` | Select the first grounded sequence, action $4A. |
| `04:A894` | `00 B9` | `04` | `04:B900` | `04:A893` | Select the second airborne sequence, action $50. |
| `04:A8AA` | `00 B9` | `04` | `04:B900` | `04:A8A9` | Enter action $24 without changing +$4E. |
| `04:896C` | `2B 80 01` | encoded | `01:802B` | `04:896B` | Issue the shared request. |
| `04:8970` | `67 AF` | `04` | `04:AF67` | `04:896F` | Set up motion. |
| `04:897B` | `05 B9` | `04` | `04:B905` | `04:897A` | Initialize motion state. |
| `04:8988` | `3C A6` | `04` | `04:A63C` | `04:8987` | Player setup. |
| `04:8990` | `F4 B8` | `04` | `04:B8F4` | `04:898F` | Initialize the sequence then continue at $8992. |
| `04:899F` | `2F A3` | `04` | `04:A32F` | `04:899E` | Use $1F as the base selector. |
| `04:89A4` | `D9 A5` | `04` | `04:A5D9` | `04:89A3` | Resume slide processing with the common weapon update. |
| `04:888F` | `07 A4` | `04` | `04:A407` | `04:888E` | Invoke the fixed launcher with base $22. |
| `04:8894` | `17 A6` | `04` | `04:A617` | `04:8893` | Continue kick processing. |
| `04:9ED6` | `00 B9` | `04` | `04:B900` | `04:9ED5` | Commit the saved action. |
| `04:9F78` | `2A A6` | `04` | `04:A62A` | `04:9F77` | Update facing. |
| `04:9F7D` | `07 A4` | `04` | `04:A407` | `04:9F7C` | Invoke the fixed launcher with base $29. |
| `04:9A08` | `3C A6` | `04` | `04:A63C` | `04:9A07` | Initialize player state. |
| `04:9A21` | `F4 B8` | `04` | `04:B8F4` | `04:9A20` | Start the second sequence. |
| `04:A372` | `C4 D8 02` | encoded | `02:D8C4` | `04:A371` | Enter M8/X8 and return M8/X16. |
| `04:A378` | `02 A4` | `04` | `04:A402` | `04:A377` | Full pool clears the request with no first-tier refund. |
| `04:A37B` | `CA A4` | `04` | `04:A4CA` | `04:A37A` | The zero high accumulator byte from allocation is still available. |
| `04:A380` | `02 A4` | `04` | `04:A402` | `04:A37F` | Failure still discards the queued request. |
| `04:A387` | `29 B8` | `04` | `04:B829` | `04:A386` | The helper saves and restores the wide slot index. |
| `04:A394` | `2B 80 01` | encoded | `01:802B` | `04:A393` | Issue an additional request. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:9C31

First-shot interruption. All four near calls enter with byte registers.

```asm
; Source    M   X   Instruction       Interpretation
04:9C31   8   8   LDA $A5           ; Read the commitment bits. A retains this byte on either early return.
04:9C33   8   8   BIT #$02          ; Immediate BIT changes Z alone. N still reflects bit 7 of +$A5.
04:9C35   8   8   BNE $04:9C50      ; Bit 1 set returns with Z clear and X unchanged. No pending fields are touched.
04:9C37   8   8   LDX $8E           ; X becomes the first stored tier. The second tier is independent.
04:9C39   8   8   BEQ $04:9C50      ; An empty first slot returns X=0, Z=1 and N=0.
04:9C3B   8   8   LDA $B6           ; Check the player selector only after both guards pass.
04:9C3D   8   8   BNE $04:9C43      ; Nonzero selector uses the tier conversion table.
04:9C3F   8   8   LDA #$06          ; Selector zero always queues request $06 for a nonempty first slot.
04:9C41   8   8   BRA $04:9C48      ; Skip the conversion lookup.
```

### 04:9C43

Alternate player conversion uses a byte index.

```asm
; Source    M   X   Instruction       Interpretation
04:9C43   8   8   LDA $B332,X       ; DBR:$B332 plus the unsigned first tier gives $02 for 1 or $08 for 2. No bounds check.
04:9C46   8   8   BRA $04:9C48      ; Zero displacement. Execution continues at the common store.
```

### 04:9C48

Publish and consume the first stock in one call.

```asm
; Source    M   X   Instruction       Interpretation
04:9C48   8   8   STA $59           ; Overwrite the pending request. Neither an old request nor pool occupancy is checked.
04:9C4A   8   8   STZ $8E           ; Spend the first tier even if a later launcher fails. Leave +$8F and +$B7 intact.
04:9C4C   8   8   LDA #$08          ; Successful A=8, N=Z=0. X remains the former tier.
04:9C4E   8   8   STA $A9           ; Queue slot parameter eight, copied on the normal activation path.
04:9C50   8   8   RTS               ; All exits preserve carry, overflow, Y, D, DBR and widths. Carry cannot indicate admission.
```

### 04:9CF7

Unconditional unlock after each interruption attempt.

```asm
; Source    M   X   Instruction       Interpretation
04:9CF7   8   8   LDA #$01          ; Overwrite A regardless of the helper result.
04:9CF9   8   8   TRB $7E           ; Clear only bit 0. Z now reports whether the old bit was clear. Y still holds the kick side.
04:9CFB   8   8   RTS               ; The four callers transfer to their destinations without testing this result.
```

### 04:9C51

Adjacent second-shot helper has a different commitment bit and stock index.

```asm
; Source    M   X   Instruction       Interpretation
04:9C51   8   8   LDA $A5
04:9C53   8   8   BIT #$08          ; Bit 3 belongs to the second shot.
04:9C55   8   8   BNE $04:9C6F      ; Already committed returns without a second debit.
04:9C57   8   8   LDX $8F           ; Inspect +$8F instead of +$8E.
04:9C59   8   8   BEQ $04:9C6F      ; No second tier returns directly.
04:9C5B   8   8   LDA $B6
04:9C5D   8   8   BNE $04:9C64      ; Selector zero now uses the indexed conversion.
04:9C5F   8   8   LDA $B332,X       ; Convert tier 1 to $02 or tier 2 to $08.
04:9C62   8   8   BRA $04:9C66      ; Skip the alternate constant.
```

### 04:9C64

Record the second request and transfer to the conditional charge cleanup.

```asm
; Source    M   X   Instruction       Interpretation
04:9C64   8   8   LDA #$08          ; A nonzero player selector fixes the second request at eight.
04:9C66   8   8   STA $59           ; Replace the request.
04:9C68   8   8   STZ $8F           ; Consume only the second stock.
04:9C6A   8   8   STZ $A9           ; The second request uses slot parameter zero.
04:9C6C   8   8   JMP $AD88         ; Tail-call the blink cleanup guarded by +$AC bit 7 and +$B7.
```

### 04:9C6F

Only the second helper guard exits return here.

```asm
; Source    M   X   Instruction       Interpretation
04:9C6F   8   8   RTS               ; No writes on either rejection.
```

### 04:AD88

Second-shot cleanup respects the reserve.

```asm
; Source    M   X   Instruction       Interpretation
04:AD88   8   8   PHX               ; Save the caller index and status.
04:AD89   8   8   PHP
04:AD8A   8   8   LDA $AC
04:AD8C   8   8   BMI $04:AD99      ; A negative control byte bypasses reset.
04:AD8E   8   8   LDA $B7
04:AD90   8   8   BNE $04:AD99      ; Any saber stock also preserves the blink.
04:AD92   8   8   STZ $5B           ; Clear the blink counters only on the unreserved path.
04:AD94   8   8   STZ $5A
04:AD96   8   8   JSR $B6D6         ; Invoke the shared reset.
04:AD99   8   8   PLP               ; Restore caller status before pulling its index.
```

### 04:AD9A

Restore the second-shot caller index.

```asm
; Source    M   X   Instruction       Interpretation
04:AD9A   8   8   PLX               ; This route used X8 at entry.
04:AD9B   8   8   RTS
```

### 04:9AD9

Matched side-contact code in action $50 selects the second helper.

```asm
; Source    M   X   Instruction       Interpretation
04:9AD9   8   8   LDA $37
04:9ADB   8   8   AND #$03          ; Restrict held input to horizontal directions.
04:9ADD   8   8   BIT $5E
04:9ADF   8   8   BEQ $04:9AF0      ; No held contact proceeds to the second marker test at $9AF0.
04:9AE1   8   8   LDA $2D
04:9AE3   8   8   CMP #$36
04:9AE5   8   8   BEQ $04:9AF0      ; Code $36 bypasses the slide.
04:9AE7   8   8   JSR $9C51         ; This operand selects $9C51, beyond the complete first helper.
04:9AEA   8   8   JSR $9CF7         ; Unlock either way.
04:9AED   8   8   JMP $A78D         ; The same slide destination follows.
```

### 04:8000

Player context and prior contact capture.

```asm
; Source    M   X   Instruction       Interpretation
04:8000   8   8   PHP
04:8001   8   8   PHD
04:8002   8   8   SEP #$30          ; Set accumulator and index registers to byte width.
04:8004   8   8   PEA $09D8
04:8007   8   8   PLD               ; Install D=$09D8. Player +$8E is $0A66.
04:8008   8   8   JSL $04CAFB       ; Call the player helper before capturing contacts.
04:800C   8   8   STA $65
04:800E   8   8   LDA $2B
04:8010   8   8   ORA $2C
04:8012   8   8   STA $5E           ; Latch +$2B OR +$2C for the action checks below.
04:8014   8   8   LDA $1F1D
04:8017   8   8   ORA $30
04:8019   8   8   ORA $88
04:801B   8   8   STA $8A           ; Store the combined $1F1D, +$30 and +$88 condition.
```

### 04:8054

Outer player dispatch uses a raw byte offset.

```asm
; Source    M   X   Instruction       Interpretation
04:8054   8   8   LDX $01           ; Offset two selects the active action path.
04:8056   8   8   JSR ($80BF,X)     ; Near indirect JSR reads its word in program bank $04.
```

### 04:823F

Inner player action dispatch and common return.

```asm
; Source    M   X   Instruction       Interpretation
04:823F   8   8   LDX $02           ; Read the even action offset directly.
04:8241   8   8   JSR ($824B,X)     ; Index $4E reads the word at $04:8299. The handler eventually returns to $8244.
04:8244   8   8   LDA #$29
04:8246   8   8   TRB $AC           ; Clear mask $29 in +$AC on the common path.
04:8248   8   8   JMP $A600         ; Continue after the selected action.
```

### 04:989B

Airborne first arm action. Buffer a follow-up shot before substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:989B   8   8   LDA $AC
04:989D   8   8   BIT #$01
04:989F   8   8   BNE $04:98AB      ; Inhibit buffering when +$AC bit 0 is set.
04:98A1   8   8   LDA $3B
04:98A3   8   8   BIT #$40
04:98A5   8   8   BEQ $04:98AB      ; No new Shot edge skips the request.
04:98A7   8   8   LDA #$02
04:98A9   8   8   TSB $87           ; Latch bit 1 for the later chain marker.
04:98AB   8   8   LDX $03           ; Use the even substate as a byte displacement, with no local range check.
04:98AD   8   8   JMP ($98B0,X)     ; Three words lead to initialization, active motion and a countdown.
```

### 04:98B6

Initialize the airborne action and fall through to its tests.

```asm
; Source    M   X   Instruction       Interpretation
04:98B6   8   8   LDA #$02
04:98B8   8   8   STA $03           ; Select substate two on subsequent updates.
04:98BA   8   8   LDA #$01
04:98BC   8   8   TSB $7E           ; Set bit 0 of the action lock.
04:98BE   8   8   STZ $64
04:98C0   8   8   LDA #$40
04:98C2   8   8   STA $1E           ; Set +$1E to $40.
04:98C4   8   8   JSR $A63C         ; Shared player setup.
04:98C7   8   8   LDA #$43
04:98C9   8   8   CLC
04:98CA   8   8   ADC $90           ; Add the saved phase to $43.
04:98CC   8   8   JSR $B8F4         ; Initialize the airborne sequence.
04:98CF   8   8   LDA #$02
04:98D1   8   8   TRB $A5           ; Clear commitment bit 1 on entry. No tier is spent.
04:98D3   8   8   STZ $90           ; Clear the transfer phase before the first active update.
```

### 04:98D5

Landing takes priority and preserves the sequence phase.

```asm
; Source    M   X   Instruction       Interpretation
04:98D5   8   8   LDA $5E
04:98D7   8   8   BIT #$04
04:98D9   8   8   BEQ $04:98E6      ; With no support bit, continue airborne.
04:98DB   8   8   LDA $0F
04:98DD   8   8   AND #$07
04:98DF   8   8   STA $90           ; Save only bits 0 through 2.
04:98E1   8   8   STZ $2F           ; Clear the support timer.
04:98E3   8   8   JMP $A873         ; Switch to action $4A without calling the interruption helper.
```

### 04:98E6

Air motion before the four interception sites.

```asm
; Source    M   X   Instruction       Interpretation
04:98E6   8   8   BIT #$08
04:98E8   8   8   BEQ $04:98EE      ; Without overhead contact keep vertical speed for now.
04:98EA   8   8   STZ $1C           ; Clear both bytes of vertical speed.
04:98EC   8   8   STZ $1D
04:98EE   8   8   STZ $1A           ; Reset horizontal motion before directional input.
04:98F0   8   8   STZ $1B
04:98F2   8   8   STZ $1F
04:98F4   8   8   JSR $AFA6         ; Apply the held-direction speed. This routine saves status and restores it at $AFBC.
04:98F7   8   8   LDA $1D
04:98F9   8   8   BMI $04:9905      ; Negative vertical speed bypasses the jump-release cut.
04:98FB   8   8   LDA $37
04:98FD   8   8   BIT #$80
04:98FF   8   8   BNE $04:9905      ; A held Jump also keeps the speed.
04:9901   8   8   STZ $1C           ; Otherwise zero the vertical word.
04:9903   8   8   STZ $1D
```

### 04:9905

First exit. Held Up and a successful ladder-body probe.

```asm
; Source    M   X   Instruction       Interpretation
04:9905   8   8   LDA $37
04:9907   8   8   BIT #$08
04:9909   8   8   BEQ $04:991D      ; Skip probing if Up is not held.
04:990B   8   8   JSR $B723         ; Compare up to three samples to $12 and retain the signed correction in +$86.
04:990E   8   8   BNE $04:991D      ; Z clear rejects the mount.
04:9910   8   8   JSR $9C31         ; Try to queue the uncommitted first shot.
04:9913   8   8   JSR $9CF7         ; Clear the lock even if the queue did nothing.
04:9916   8   8   LDA #$2A
04:9918   8   8   STA $4E           ; Follow the mount with action $2A.
04:991A   8   8   JMP $A89D         ; Enter action $24.
```

### 04:991D

Second exit. A fresh Jump can use the latched side directly.

```asm
; Source    M   X   Instruction       Interpretation
04:991D   8   8   LDA $3B
04:991F   8   8   BIT #$80
04:9921   8   8   BEQ $04:9984      ; No Jump edge goes to the held-contact fallback.
04:9923   8   8   LDA $2C
04:9925   8   8   BPL $04:9937      ; A nonnegative +$2C requires the terrain probes.
04:9927   8   8   AND #$40
04:9929   8   8   TAY               ; Save bit 6 as Y=$00 or $40.
04:992A   8   8   STZ $81
04:992C   8   8   INC $81           ; Set +$81 to exactly one.
04:992E   8   8   JSR $9C31         ; No headroom test on this route. The helper preserves Y.
04:9931   8   8   JSR $9CF7         ; Clear bit 0 without disturbing the saved side.
04:9934   8   8   JMP $A77D         ; The kick consumes Y, ignoring A and flags.
```

### 04:9937

Third exit. Fresh Jump, clear headroom and a current side hit.

```asm
; Source    M   X   Instruction       Interpretation
04:9937   8   8   JSL $04C988       ; Headroom service switches to X16 for sampling and back to X8 at $C9CC.
04:993B   8   8   BCS $04:9984      ; Carry set rejects the kick and still allows the held-contact fallback.
04:993D   8   8   JSL $04CA52       ; Carry set identifies contact with Y=$00 or $40.
04:9941   8   8   BCC $04:996F      ; Carry clear takes the no-contact alternatives.
04:9943   8   8   CMP #$3E
04:9945   8   8   BEQ $04:9956      ; Code $3E has an additional gate.
04:9947   8   8   CMP #$3F
04:9949   8   8   BEQ $04:9965      ; Code $3F has a different alternative.
04:994B   8   8   BVC $04:994D      ; The branch displacement is zero. Both values of V reach the same call.
04:994D   8   8   JSR $9C31         ; Queue at most one first stock, preserving the probe side.
04:9950   8   8   JSR $9CF7         ; Always unlock.
04:9953   8   8   JMP $A77D         ; Kick regardless of queue result.
```

### 04:9956

Special $3E result.

```asm
; Source    M   X   Instruction       Interpretation
04:9956   8   8   LDA $8A
04:9958   8   8   BNE $04:994D      ; A nonzero combined condition rejoins the kick before the debit.
04:995A   8   8   LDA #$02
04:995C   8   8   STA $26           ; Otherwise store two in +$26.
04:995E   8   8   JSL $04D06F       ; Run the special handling.
04:9962   8   8   JMP $9CF7         ; Unlock and return without queuing the interruption.
```

### 04:9965

Special $3F result.

```asm
; Source    M   X   Instruction       Interpretation
04:9965   8   8   LDA $8A
04:9967   8   8   BNE $04:994D      ; A nonzero condition also permits the kick here.
04:9969   8   8   JSR $9CF7         ; Zero unlocks without the first debit.
04:996C   8   8   JMP $A85D         ; Transfer to the alternate action.
```

### 04:996F

No current side hit.

```asm
; Source    M   X   Instruction       Interpretation
04:996F   8   8   LDA $3C
04:9971   8   8   BEQ $04:9979      ; Zero proceeds to an additional eligibility check.
04:9973   8   8   JSR $9CF7         ; Nonzero unlocks directly.
04:9976   8   8   JMP $A6FE         ; Alternate transfer bypasses $9C31.
```

### 04:9979

Last alternative before held contact.

```asm
; Source    M   X   Instruction       Interpretation
04:9979   8   8   JSR $A30F         ; Test the additional action.
04:997C   8   8   BNE $04:9984      ; Z clear falls back to held contact.
04:997E   8   8   JSR $9CF7         ; Otherwise unlock without spending first stock here.
04:9981   8   8   JMP $A8C1         ; The selected transition bypasses the held-contact check.
```

### 04:9984

Fourth exit. Matching held direction and side latch allow a slide before the marker.

```asm
; Source    M   X   Instruction       Interpretation
04:9984   8   8   LDA $37
04:9986   8   8   AND #$03          ; Only bits 0 and 1 participate.
04:9988   8   8   BIT $5E
04:998A   8   8   BEQ $04:999B      ; No intersection with +$5E allows the ordinary marker test.
04:998C   8   8   LDA $2D
04:998E   8   8   CMP #$36
04:9990   8   8   BEQ $04:999B      ; A contact value of $36 also bypasses the slide.
04:9992   8   8   JSR $9C31         ; Debit pending first stock before changing action. This call does not allocate.
04:9995   8   8   JSR $9CF7         ; Unlock on all returns.
04:9998   8   8   JMP $A78D         ; Choose action $12 without running the ordinary marker.
```

### 04:999B

No interruption. Ordinary emission marker precedes the chain check.

```asm
; Source    M   X   Instruction       Interpretation
04:999B   8   8   BIT $0F           ; Memory BIT copies bit 6 of +$0F into V.
04:999D   8   8   BVC $04:99B6      ; V clear skips allocation and retains X8.
04:999F   8   8   JSL $02D8C4       ; Request a free weapon slot. This long call returns M8/X16 on both paths.
```

### 04:99A3

Direct allocation succeeded only when Z is set.

```asm
; Source    M   X   Instruction       Interpretation
04:99A3   8  16   BNE $04:99B6      ; A failed scan branches past SEP with X16, leaving stock and commitment untouched.
04:99A5   8  16   JSR $9C86         ; Initialize the free slot and consume stock directly.
04:99A8   8  16   LDA #$02
04:99AA   8  16   TSB $A5           ; Mark first emission only after the builder returns.
04:99AC   8  16   LDA #$86
04:99AE   8  16   STA $003C,X       ; Write $86 to the selected record.
04:99B1   8  16   STA $1F44         ; Mirror $86 to the shared location.
04:99B4   8  16   SEP #$10          ; Restore byte indices on the success path.
```

### 04:99B6

Chain test. X8 shown for marker skip and success. The failure edge has X16 and the same instruction sizes.

```asm
; Source    M   X   Instruction       Interpretation
04:99B6   8   8   LDA $0F
04:99B8   8   8   BIT #$10
04:99BA   8   8   BEQ $04:99C8      ; No chain marker goes to the completion test.
04:99BC   8   8   LDA $87
04:99BE   8   8   BIT #$02
04:99C0   8   8   BEQ $04:99C8      ; A marker alone does not chain. Require bit 1 of +$87.
04:99C2   8   8   JSR $A62A         ; Read direction again before the chain.
04:99C5   8   8   JMP $A88F         ; Select the second airborne action $50.
```

### 04:99C8

Completion check. X8 shown, also decodable after a failed scan with X16.

```asm
; Source    M   X   Instruction       Interpretation
04:99C8   8   8   LDA $0F
04:99CA   8   8   BPL $04:99D6      ; Bit 7 clear continues motion.
04:99CC   8   8   LDA #$04
04:99CE   8   8   TSB $87           ; Latch bit 2 of +$87.
04:99D0   8   8   JSR $9CF7         ; Clear active lock.
04:99D3   8   8   JMP $A75B         ; Leave through the fall action.
```

### 04:99D6

Continuing airborne motion. Index width does not affect the listed operands.

```asm
; Source    M   X   Instruction       Interpretation
04:99D6   8   8   JSR $B8FB         ; Continue the sequence.
04:99D9   8   8   REP #$20          ; Use a word accumulator for vertical speed.
04:99DB  16   8   LDA $5F
04:99DD  16   8   CMP $1C
04:99DF  16   8   BMI $04:99E3      ; Skip the write when the subtraction sets N.
04:99E1  16   8   STA $1C           ; Write the limit word.
04:99E3  16   8   SEP #$20          ; Return to byte A.
04:99E5   8   8   JSR $B86C         ; Player movement service.
04:99E8   8   8   JMP $B540         ; Continue through terrain processing.
```

### 04:99EB

Substate four waits for a countdown.

```asm
; Source    M   X   Instruction       Interpretation
04:99EB   8   8   DEC $84
04:99ED   8   8   BNE $04:99F3      ; A nonzero decremented count returns directly.
04:99EF   8   8   LDA #$02
04:99F1   8   8   STA $03           ; At zero, resume substate two for the next update.
04:99F3   8   8   RTS
```

### 00:8038

Usual data-bank selection after SEP #$30 at $00:8036.

```asm
; Source    M   X   Instruction       Interpretation
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Install DBR=$06. Absolute indexed data reads use this bank under the ordinary player convention.
```

### 04:80C3

Player initialization separates the selector from the two stored tiers.

```asm
; Source    M   X   Instruction       Interpretation
04:80C3   8   8   STZ $B6           ; Initialize selector zero.
04:80C5   8   8   JSL $04DBA6       ; Shared initialization.
04:80C9   8   8   STZ $1FFF
04:80CC   8   8   STZ $8E           ; Start with no first stock.
04:80CE   8   8   STZ $8F           ; No second stock.
04:80D0   8   8   STZ $B7           ; No saber stock.
```

### 03:AC74

Alternate selector write in the character switch path.

```asm
; Source    M   X   Instruction       Interpretation
03:AC74   8   8   LDA #$02
03:AC76   8   8   STA $0A8E         ; Absolute $0A8E is $09D8 plus $B6. Here the selected byte is two.
03:AC79   8   8   TSB $1FFF         ; Set the corresponding flag.
```

### 04:AC8A

First two-stock producer. The charge counter must reach $8C.

```asm
; Source    M   X   Instruction       Interpretation
04:AC8A   8   8   LDA #$20
04:AC8C   8   8   TSB $AC           ; Set bit 5 in the shot control byte.
04:AC8E   8   8   INC $57           ; Increment the byte before applying the threshold.
04:AC90   8   8   LDA $57
04:AC92   8   8   CMP #$8C
04:AC94   8   8   BCC $04:ACB7      ; Below 140 return without stocking.
04:AC96   8   8   LDA $B6
04:AC98   8   8   BNE $04:ACA1      ; A nonzero selector skips the equipment bit check.
04:AC9A   8   8   LDA $1FD1
04:AC9D   8   8   BIT #$02
04:AC9F   8   8   BEQ $04:ACB7      ; Selector zero needs $1FD1 bit 1.
04:ACA1   8   8   LDA #$08
04:ACA3   8   8   STA $58           ; Enter charge phase eight.
04:ACA5   8   8   LDA #$01
04:ACA7   8   8   STA $5B
04:ACA9   8   8   STA $5A
04:ACAB   8   8   LDA #$0C
04:ACAD   8   8   STA $82
04:ACAF   8   8   LDA #$01
04:ACB1   8   8   STA $8E           ; First tier becomes one.
04:ACB3   8   8   STA $8F           ; Second tier also becomes one.
04:ACB5   8   8   STZ $B7           ; Clear saber reserve.
04:ACB7   8   8   RTS
```

### 04:ACF8

Both stocks advance when the counter reaches $C8.

```asm
; Source    M   X   Instruction       Interpretation
04:ACF8   8   8   LDA #$20
04:ACFA   8   8   TSB $AC
04:ACFC   8   8   INC $57           ; Test after the increment.
04:ACFE   8   8   LDA $57
04:AD00   8   8   CMP #$C8
04:AD02   8   8   BCC $04:AD27      ; Below 200 return with the existing stocks.
04:AD04   8   8   LDA #$0A
04:AD06   8   8   STA $58           ; Set phase $0A.
04:AD08   8   8   LDA #$02
04:AD0A   8   8   STA $8E           ; First tier becomes two.
04:AD0C   8   8   STA $8F           ; Second tier becomes two.
04:AD0E   8   8   LDA $B6
04:AD10   8   8   BNE $04:AD1B      ; A nonzero selector goes to the reserve write.
04:AD12   8   8   LDA $33
04:AD14   8   8   BNE $04:AD27      ; For selector zero skip reserve setup on nonzero weapon selection.
04:AD16   8   8   LDA $1FB2
04:AD19   8   8   BPL $04:AD23      ; A nonnegative global byte takes the alternate blink setting.
04:AD1B   8   8   STA $B7           ; Store the actual nonzero selector or negative global byte as reserve.
04:AD1D   8   8   LDA #$08
04:AD1F   8   8   STA $82
04:AD21   8   8   BRA $04:AD27      ; Return without the alternate write.
```

### 04:AD23

Alternate blink value and shared return.

```asm
; Source    M   X   Instruction       Interpretation
04:AD23   8   8   LDA #$04
04:AD25   8   8   STA $82           ; Set the blink offset to four.
04:AD27   8   8   RTS               ; Both the $C8 threshold failure and the reserve paths return here.
```

### 04:9C86

Direct first-shot builder entered with a valid wide slot address in X.

```asm
; Source    M   X   Instruction       Interpretation
04:9C86   8  16   LDA #$00
04:9C88   8  16   XBA               ; Clear the hidden accumulator byte before forming 16-bit Y.
04:9C89   8  16   LDA $B6
04:9C8B   8  16   ASL A
04:9C8C   8  16   CLC
04:9C8D   8  16   ADC $8E           ; Compute 2 * player selector + first tier.
04:9C8F   8  16   TAY
04:9C90   8  16   LDA $B3F4,Y       ; Read a type directly at DBR:$B3F4 plus Y.
04:9C93   8  16   STA $000A,X       ; Write the chosen type to the free record.
04:9C96   8  16   INC A
04:9C97   8  16   STA $1F1E         ; Publish type plus one in the interlock.
04:9C9A   8  16   STZ $8E           ; Consume only after the caller has secured a slot.
04:9C9C   8  16   LDA #$08
04:9C9E   8  16   STA $0018,X       ; Write eight directly to the record.
04:9CA1   8  16   STZ $0012,X       ; Clear the record modifier.
04:9CA4   8  16   BRA $04:9CCB      ; Join common activation with the original slot in X.
```

### 04:9CCB

Direct activation before the commitment bit is set by the caller.

```asm
; Source    M   X   Instruction       Interpretation
04:9CCB   8  16   LDA $B6
04:9CCD   8  16   STA $000B,X       ; Copy the player selector into the record.
04:9CD0   8  16   LDA #$05
04:9CD2   8  16   JSL $01802B       ; Issue the shared request, retaining the slot index.
04:9CD6   8  16   INC $0000,X       ; Activate the record by incrementing its first byte.
04:9CD9   8  16   INC $35           ; Increment active shot count.
04:9CDB   8  16   RTS               ; Keep X16 for the remaining slot store in the caller.
```

### 02:D8C4

Both routes use this allocator. Entry M8/X8, return M8/X16.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C4   8   8   REP #$30          ; Scan with word A and index.
02:D8C6  16  16   LDX #$10D8        ; First weapon record is $10D8.
02:D8C9  16  16   LDA $0000,X       ; Read a two-byte occupancy value.
02:D8CC  16  16   BEQ $02:D8C1      ; Zero selects the current address. The full accumulator word is now zero.
02:D8CE  16  16   TXA
02:D8CF  16  16   CLC
02:D8D0  16  16   ADC #$0040        ; Advance by $40 bytes.
02:D8D3  16  16   TAX
02:D8D4  16  16   CPX #$1318
02:D8D7  16  16   BCC $02:D8C9      ; Try nine slots through $12D8. $1318 is exclusive.
02:D8D9  16  16   SEP #$20          ; Only A returns to byte width.
02:D8DB   8  16   LDA #$01          ; Failure A=1 and Z clear, X=$1318.
02:D8DD   8  16   RTL
```

### 02:D8C1

Free-slot return with high accumulator byte zero.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set Z and M. Preserve X16 and the zero word from the successful load.
02:D8C3   8  16   RTL               ; Both builders receive the address in X.
```

### 04:A77D

Both kick callers deliver the preserved byte Y.

```asm
; Source    M   X   Instruction       Interpretation
04:A77D   8   8   SEP #$30          ; Normalize both widths to eight bits.
04:A77F   8   8   STZ $55
04:A781   8   8   STZ $6C
04:A783   8   8   TYA               ; This is the side saved by TAY or returned by the side probe.
04:A784   8   8   EOR #$40          ; Invert bit 6.
04:A786   8   8   STA $4F           ; Store the new facing for kick entry.
04:A788   8   8   LDA #$10
04:A78A   8   8   JMP $B900         ; Commit action $10.
```

### 04:A78D

Commit the slide action.

```asm
; Source    M   X   Instruction       Interpretation
04:A78D   8   8   SEP #$30          ; Force byte registers.
04:A78F   8   8   STZ $55
04:A791   8   8   STZ $2F           ; Clear the support timer.
04:A793   8   8   STZ $6C
04:A795   8   8   LDA #$12
04:A797   8   8   JMP $B900         ; Action $12 begins with substate zero. No weapon allocation here.
```

### 04:A873

Landing transition.

```asm
; Source    M   X   Instruction       Interpretation
04:A873   8   8   SEP #$30
04:A875   8   8   LDA #$4A
04:A877   8   8   JMP $B900         ; Select the first grounded sequence, action $4A.
```

### 04:A88F

Buffered chain transition.

```asm
; Source    M   X   Instruction       Interpretation
04:A88F   8   8   SEP #$30
04:A891   8   8   LDA #$50
04:A893   8   8   JMP $B900         ; Select the second airborne sequence, action $50.
```

### 04:A89D

Mount transition preserves the requested follow-up action.

```asm
; Source    M   X   Instruction       Interpretation
04:A89D   8   8   SEP #$30          ; Normalize registers.
04:A89F   8   8   STZ $A7
04:A8A1   8   8   STZ $A8
04:A8A3   8   8   STZ $B4
04:A8A5   8   8   STZ $B5
04:A8A7   8   8   LDA #$24
04:A8A9   8   8   JMP $B900         ; Enter action $24 without changing +$4E.
```

### 04:B900

Shared action setter.

```asm
; Source    M   X   Instruction       Interpretation
04:B900   8   8   STA $02           ; Replace the action with A.
04:B902   8   8   STZ $03           ; Start the new action at offset zero.
04:B904   8   8   RTS               ; Return through the indirect JSR frame. The setter does not consume +$59.
```

### 04:8958

Slide dispatcher selects entry or ongoing contact processing.

```asm
; Source    M   X   Instruction       Interpretation
04:8958   8   8   LDX $03
04:895A   8   8   JMP ($895D,X)     ; The two program-bank words are at $895D and $895F.
```

### 04:8961

Slide entry falls through into request handling.

```asm
; Source    M   X   Instruction       Interpretation
04:8961   8   8   LDA #$02
04:8963   8   8   STA $03           ; Set the next substate to two.
04:8965   8   8   LDA #$01
04:8967   8   8   TSB $C2
04:8969   8   8   LDA #$12
04:896B   8   8   JSL $01802B       ; Issue the shared request.
04:896F   8   8   JSR $AF67         ; Set up motion.
04:8972   8   8   LDA #$08
04:8974   8   8   STA $77
04:8976   8   8   LDA $69
04:8978   8   8   STA $4E           ; Save facing for the slide.
04:897A   8   8   JSR $B905         ; Initialize motion state.
04:897D   8   8   REP #$20          ; Copy vertical speed as a word.
04:897F  16   8   LDA $1C
04:8981  16   8   STA $61
04:8983  16   8   STZ $79
04:8985  16   8   SEP #$20          ; Resume byte A.
04:8987   8   8   JSR $A63C         ; Player setup.
04:898A   8   8   LDA #$1F
04:898C   8   8   CLC
04:898D   8   8   ADC $6F
04:898F   8   8   JSR $B8F4         ; Initialize the sequence then continue at $8992.
```

### 04:8992

Pending requests take precedence over a new Shot edge.

```asm
; Source    M   X   Instruction       Interpretation
04:8992   8   8   LDA $59
04:8994   8   8   BNE $04:899C      ; Nonzero +$59 proceeds to the launcher without another Shot input.
04:8996   8   8   LDA $3B
04:8998   8   8   BIT #$40
04:899A   8   8   BEQ $04:89A1      ; An empty request and no Shot edge skip the launcher.
04:899C   8   8   LDA #$1F
04:899E   8   8   JSR $A32F         ; Use $1F as the base selector.
04:89A1   8   8   LDA #$6F
04:89A3   8   8   JSR $A5D9         ; Resume slide processing with the common weapon update.
```

### 04:887E

Kick substate two has a separate pending-request consumer.

```asm
; Source    M   X   Instruction       Interpretation
04:887E   8   8   DEC $4E
04:8880   8   8   BMI $04:8896      ; A negative decremented timer exits this early window at $8896.
04:8882   8   8   LDA $59
04:8884   8   8   BNE $04:888C      ; A pending request bypasses the input check.
04:8886   8   8   LDA $3B
04:8888   8   8   BIT #$40
04:888A   8   8   BEQ $04:8891      ; If the request and the new edge are both absent, skip the launch.
04:888C   8   8   LDA #$22
04:888E   8   8   JSR $A407         ; Invoke the fixed launcher with base $22.
04:8891   8   8   LDA #$72
04:8893   8   8   JMP $A617         ; Continue kick processing.
```

### 04:9ECF

Ladder mount follows the saved action on completion.

```asm
; Source    M   X   Instruction       Interpretation
04:9ECF   8   8   LDA $0F
04:9ED1   8   8   BPL $04:9ED8      ; While bit 7 is clear the mount continues at $9ED8.
04:9ED3   8   8   LDA $4E           ; Reload +$4E, set to $2A by this interruption.
04:9ED5   8   8   JMP $B900         ; Commit the saved action.
```

### 04:9F6D

Ladder movement also checks pending requests before new input.

```asm
; Source    M   X   Instruction       Interpretation
04:9F6D   8   8   LDA $59
04:9F6F   8   8   BNE $04:9F77      ; A pending request bypasses the Shot edge check.
04:9F71   8   8   LDA $3B
04:9F73   8   8   BIT #$40
04:9F75   8   8   BEQ $04:9F7F      ; If both are absent skip directly to the motion reset.
04:9F77   8   8   JSR $A62A         ; Update facing.
04:9F7A   8   8   LDA #$29
04:9F7C   8   8   JSR $A407         ; Invoke the fixed launcher with base $29.
04:9F7F   8   8   STZ $1C           ; Begin the vertical motion reset.
```

### 04:8837

Kick table uses byte offsets.

```asm
; Source    M   X   Instruction       Interpretation
04:8837   8   8   LDX $03
04:8839   8   8   JMP ($883C,X)     ; Substate two selects the pending-request window.
```

### 04:99F4

Second airborne sequence dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
04:99F4   8   8   LDX $03
04:99F6   8   8   JMP ($99F9,X)     ; Different action table from the first sequence.
```

### 04:99FF

Action $50 initialization has its own commitment mask.

```asm
; Source    M   X   Instruction       Interpretation
04:99FF   8   8   LDA #$02
04:9A01   8   8   STA $03           ; Select active substate two.
04:9A03   8   8   LDA #$01
04:9A05   8   8   TSB $7E           ; Set the action lock.
04:9A07   8   8   JSR $A63C         ; Initialize player state.
04:9A0A   8   8   STZ $64
04:9A0C   8   8   LDA #$40
04:9A0E   8   8   STA $1E
04:9A10   8   8   LDX #$49
04:9A12   8   8   LDA #$02
04:9A14   8   8   BIT $87
04:9A16   8   8   BEQ $04:9A1C      ; Without a buffered follow-up keep base $49.
04:9A18   8   8   TRB $87           ; Clear the follow-up and substitute $3D.
04:9A1A   8   8   LDX #$3D
04:9A1C   8   8   TXA
04:9A1D   8   8   CLC
04:9A1E   8   8   ADC $90           ; Merge the saved phase.
04:9A20   8   8   JSR $B8F4         ; Start the second sequence.
04:9A23   8   8   LDA #$08
04:9A25   8   8   TRB $A5           ; Reset bit 3 only. The first commitment bit is independent.
04:9A27   8   8   STZ $90
04:9A29   8   8   RTS               ; This initialization returns immediately.
```

### 04:A32F

Slide launch begins with the temporary block.

```asm
; Source    M   X   Instruction       Interpretation
04:A32F   8   8   STA $0000         ; Save the caller selector in absolute scratch, separate from player D.
04:A332   8   8   LDA #$20
04:A334   8   8   BIT $AC
04:A336   8   8   BEQ $04:A33A      ; Bit 5 clear continues.
04:A338   8   8   BRA $04:A32A      ; Otherwise discard the pending request.
```

### 04:A32A

Early moving-launch rejection.

```asm
; Source    M   X   Instruction       Interpretation
04:A32A   8   8   SEP #$10          ; Restore byte indices.
04:A32C   8   8   STZ $59           ; Discard +$59 without restoring stock.
04:A32E   8   8   RTS
```

### 04:A33A

A charged request bypasses only the active-count gate for selections zero and $12.

```asm
; Source    M   X   Instruction       Interpretation
04:A33A   8   8   LDA $33
04:A33C   8   8   BEQ $04:A342      ; Selection zero checks for an existing request.
04:A33E   8   8   CMP #$12
04:A340   8   8   BNE $04:A346      ; Selections other than zero and $12 must pass the count check.
04:A342   8   8   LDA $59
04:A344   8   8   BNE $04:A34C      ; Nonzero request skips +$35 versus +$67.
04:A346   8   8   LDA $35
04:A348   8   8   CMP $67
04:A34A   8   8   BCS $04:A32A      ; At or over the limit reject.
04:A34C   8   8   LDA $1F1E
04:A34F   8   8   BNE $04:A32A      ; The global interlock can still reject the request.
04:A351   8   8   LDA $33
04:A353   8   8   BEQ $04:A363      ; Zero bypasses the extra selection checks.
04:A355   8   8   CMP #$12
04:A357   8   8   BEQ $04:A363      ; So does $12.
04:A359   8   8   LDA $A5
04:A35B   8   8   BIT #$04
04:A35D   8   8   BNE $04:A32A      ; Other selections reject bit 2 of +$A5.
04:A35F   8   8   LDA $7D
04:A361   8   8   BNE $04:A32A      ; Nonzero +$7D also rejects these selections.
04:A363   8   8   LDA $59
04:A365   8   8   CMP #$20
04:A367   8   8   BNE $04:A371      ; All demonstrated first requests proceed to allocation.
04:A369   8   8   STZ $59           ; The separate request $20 goes to a deferred action.
04:A36B   8   8   LDA #$08
04:A36D   8   8   STA $B8
04:A36F   8   8   BRA $04:A32A      ; Return through the early cleanup.
```

### 04:A371

Only now does the queued slide request need an available weapon slot.

```asm
; Source    M   X   Instruction       Interpretation
04:A371   8   8   JSL $02D8C4       ; Enter M8/X8 and return M8/X16.
```

### 04:A375

Check the allocator status immediately.

```asm
; Source    M   X   Instruction       Interpretation
04:A375   8  16   BEQ $04:A37A      ; Zero selects the builder with X pointing at the free record.
04:A377   8  16   JMP $A402         ; Full pool clears the request with no first-tier refund.
```

### 04:A37A

Validate the candidate record.

```asm
; Source    M   X   Instruction       Interpretation
04:A37A   8  16   JSR $A4CA         ; The zero high accumulator byte from allocation is still available.
04:A37D   8  16   BNE $04:A382      ; The normal builder returns Z from TYX.
04:A37F   8  16   JMP $A402         ; Failure still discards the queued request.
```

### 04:A382

Publish type plus one, then activate only if +$3D is clear.

```asm
; Source    M   X   Instruction       Interpretation
04:A382   8  16   INC A
04:A383   8  16   STA $1F1E         ; Store the interlock before the activation gate.
04:A386   8  16   JSR $B829         ; The helper saves and restores the wide slot index.
04:A389   8  16   BIT $87
04:A38B   8  16   BVC $04:A397      ; Skip the optional request when +$87 bit 6 is clear.
04:A38D   8  16   LDA #$40
04:A38F   8  16   TRB $87
04:A391   8  16   LDA #$03
04:A393   8  16   JSL $01802B       ; Issue an additional request.
04:A397   8  16   LDA $3D
04:A399   8  16   BNE $04:A402      ; Nonzero +$3D skips activation.
04:A39B   8  16   INC $35           ; Count the shot.
04:A39D   8  16   INC $0000,X       ; Activate this slot.
04:A3A0   8  16   STZ $0018,X       ; Default slot parameter to zero.
04:A3A3   8  16   LDA $59
04:A3A5   8  16   BEQ $04:A3AC      ; An empty request keeps the zero value.
04:A3A7   8  16   LDA $A9
04:A3A9   8  16   STA $0018,X       ; A nonzero request copies +$A9, eight after the first interruption.
04:A3AC   8  16   LDY #$0000
04:A3AF   8  16   LDA $33
04:A3B1   8  16   BNE $04:A3B5      ; Nonzero weapon selection uses the zero default.
04:A3B3   8  16   LDY $B6           ; Wide Y reads both +$B6 and +$B7. TYA with M8 selects the low byte.
04:A3B5   8  16   TYA
04:A3B6   8  16   STA $000B,X       ; Store the selector byte.
```

### 04:A402

Moving-launch cleanup.

```asm
; Source    M   X   Instruction       Interpretation
04:A402   8  16   SEP #$10          ; Return to byte indices.
04:A404   8   8   STZ $59           ; Clear the pending request. There is no write to +$8E here.
04:A406   8   8   RTS
```

### 04:A4CA

Shared queued type builder, shown with wide slot index.

```asm
; Source    M   X   Instruction       Interpretation
04:A4CA   8  16   LDA $59
04:A4CC   8  16   BEQ $04:A4F7      ; Zero request selects the base conversion.
04:A4CE   8  16   CMP #$01
04:A4D0   8  16   BEQ $04:A4F7      ; One also goes directly to conversion.
04:A4D2   8  16   LDA $33
04:A4D4   8  16   BEQ $04:A4F7      ; For the ordinary buster, all three interruption request values reach $A4F7.
04:A4D6   8  16   CMP #$04
04:A4D8   8  16   BEQ $04:A4F0      ; Selection four rejects here.
04:A4DA   8  16   CMP #$10
04:A4DC   8  16   BEQ $04:A4F0      ; Selection $10 also rejects.
04:A4DE   8  16   CMP #$06
04:A4E0   8  16   BEQ $04:A4F3      ; Selection six checks +$3C.
04:A4E2   8  16   CMP #$12
04:A4E4   8  16   BEQ $04:A4F3      ; Selection $12 uses the same check.
04:A4E6   8  16   LDA $35
04:A4E8   8  16   BNE $04:A4F0      ; Other selections reject a live shot count.
04:A4EA   8  16   LDA $7D
04:A4EC   8  16   ORA $AA
04:A4EE   8  16   BEQ $04:A4F7      ; Both additional locks must be zero.
04:A4F0   8  16   LDA #$00          ; Reject with Z set.
04:A4F2   8  16   RTS
```

### 04:A4F3

Conditional selection gate.

```asm
; Source    M   X   Instruction       Interpretation
04:A4F3   8  16   LDA $3C
04:A4F5   8  16   BNE $04:A4F0      ; Nonzero +$3C rejects. Otherwise fall through.
```

### 04:A4F7

Queued type conversion for a selected free slot.

```asm
; Source    M   X   Instruction       Interpretation
04:A4F7   8  16   TXY               ; Preserve the record address in wide Y.
04:A4F8   8  16   LDA $B6
04:A4FA   8  16   ASL A
04:A4FB   8  16   ASL A
04:A4FC   8  16   STA $0006         ; Scratch holds four times the character selector.
04:A4FF   8  16   LDA $59
04:A501   8  16   LSR A             ; Shift the pending code right once.
04:A502   8  16   CLC
04:A503   8  16   ADC $0006         ; Add the selector row.
04:A506   8  16   TAX               ; TAX into X16 uses both accumulator bytes. The successful allocator supplied a zero high byte.
04:A507   8  16   LDA $B336,X       ; At DBR $06 read index 3 for X or indices 9 and 12 for Zero.
04:A50A   8  16   STA $000A,Y       ; Store the candidate type.
04:A50D   8  16   BNE $04:A51C      ; All demonstrated first tiers are nonzero and bypass the zero-type fallback.
04:A50F   8  16   LDA $55
04:A511   8  16   BEQ $04:A51C      ; Skip substitution if +$55 is zero.
04:A513   8  16   LDA $63
04:A515   8  16   BNE $04:A51C      ; Also skip if +$63 is set.
04:A517   8  16   LDA #$06
04:A519   8  16   STA $000A,Y       ; Substitute six only in the exceptional zero-type case.
04:A51C   8  16   LDA #$00
04:A51E   8  16   STA $0012,Y       ; Initialize the modifier.
04:A521   8  16   LDA $33
04:A523   8  16   BEQ $04:A54A      ; Selection zero jumps directly to the ordinary builder return.
```

### 04:A54A

Ordinary buster builder return.

```asm
; Source    M   X   Instruction       Interpretation
04:A54A   8  16   LDA #$00
04:A54C   8  16   STA $0012,Y
04:A54F   8  16   LDA $000A,Y       ; Return the chosen type in A.
04:A552   8  16   TYX               ; Recover the original nonzero slot address in X, setting Z clear.
04:A553   8  16   SEP #$20          ; Keep A short without changing Z or the index width.
04:A555   8  16   RTS
```

## Sources

- `XSharp/Engine/Entities/PlayerArmFiring.cs`
- `XSharp/Engine/Entities/PlayerX3InterruptedArm.cs`
- `XSharp.Tests/X3InterruptedArmTests.cs`
- `XSharp/Engine/PlayerArmBuster.cs`
- `XSharp/Engine/Players/SnesBusterChargeControl.cs`
- `XSharp/Engine/Players/SnesArmFiringControl.cs`
- `XSharp.Tests/PlayerArmFiringTests.cs`
- `XSharp.Tests/PlayerWallArmFiringTests.cs`
- `docs/parity/native-code/x3/x3-player-states.md`
- `docs/parity/native-code/x3/x3-wall-contact.md`

## Captured interruptions

In Catfish Stage (climbing to body armor) 455, X faces left in action
$4E/02 with both stocks at tier 2 and side contact $02. At 456 the
slide request $12/00 keeps image $5C, the position and both speeds.
+$59 is $06, +$A9 is $08 and only the first stock has cleared. The
pool is empty. At 457, +$59 clears and the carrier with ID $1D is
at (1167, 1381), offset (−23, −7) from X. Three orbiters have also
appeared. The slide requests fall while retaining firing image $2C.

The Catfish Stage (heart tank) recording shows the other stock. At
263 X is in $50/02 with only tier 2 in +$8F. At 264 a Jump edge
leads to $10/00 without a prior side bit. Image $5F is retained,
+$59 becomes $08 and +$8F clears. At 265, +$59 clears, image $2F
faces right and a type $03 shot appears at (1663, 1396), offset
(+20, −6). No new Shot edge was necessary in either example.

The translated gameplay tests cover those two debit and launch
boundaries. They also exercise tier one, cancellation, save and
restore, and the allocator running out of space. The full-pool
case follows the disassembly. Both movies had a free slot.

## Open questions

- The fixtures cover X with the standard buster and the X3 arms.
  Ladder exits, the other character, special weapon selection and
  exceptional spike or interlock paths need separate comparisons.
- Per-slot residual data and the complete actor order still require
  replay comparisons beyond these two transitions.

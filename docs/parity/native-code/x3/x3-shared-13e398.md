# X3 — The eight Mavericks from a lethal pellet through the first victory dispatch

$13:E398 (headerless file offset $09E398). The two unlisted Neon Tiger defeat entries complete the selector already identified in x3-event-13. The first tail-jumps to initialization and the second tail-jumps to the countdown. That difference from a returning JSL costs one whole visit. test_x3_boss_defeat measures all eight normal paths from their post-action weapon calls. Visit t=0 includes the lethal hit, new death image selection and first queued body. D=$0D18, DBR=$06, M8/X8, decimal clear. The fixture supplies a centered normal buster, one HP, a live player, an available presentation queue and the regular control flags. The stage-one case uses the original foreground. Timing below is in successful actor visits, with one slot-$20 scheduler admission after each. It measures requests at the CPU boundary. It does not assert a display frame, a complete fight or a pixel.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Maverick D | +$01 | 1 | Primary phase. Two selects combat and four selects defeat for these eight actors. | `13:DCA2`, `13:DE97` |
| Maverick D | +$02 | 2 | Action and nested selector. Both are cleared at contact, then reused by the common service. | `13:DE99`, `13:DE9B`, `3F:E221`, `3F:E241`, `3F:E263`, `3F:E265` |
| Maverick D | +$0B | 1 | Variant. A zero entry bypasses conditional late clears independently of +$34. | `13:E398`, `03:CD85`, `13:F7A6`, `39:A0ED`, `3F:E273` |
| Maverick D | +$27 | 1 | Health in low seven bits, high bit set after this weapon contact. The lethal branch tests N from the scan, not the raw HP byte for zero. | `13:DE4D`, `13:DE51` |
| Maverick D | +$34 | 1 | Zero when initialized. The service writes one on hide and $FF on its final visit. | `02:E0C5`, `02:E0F2`, `39:A13A`, `3F:E23D`, `3F:E28B` |
| Maverick D | +$35 | 1 | Post-restore countdown. Separate from the earlier delay at +$39. | `3F:E25F`, `3F:E268` |
| Maverick D | +$36 | 1 | Burst divider, initially one. $3F:E34A owns the later reloads. | `3F:E225` |
| Maverick D | +$39 | 1 | Initial countdown with different first-decrement visits. This holds a fall-dependent interval for Hornet. | `02:E0CD`, `02:E0EA`, `13:F7AE`, `39:A0F9`, `39:A12E` |
| Maverick D | +$3A | 1 | Defeat selector. Zero initializes, two polls, four publishes the outcome. | `13:DE9D`, `13:E38D`, `02:E0C7`, `02:E0F6`, `39:A141` |
| Blast Hornet D | +$3C | 1 | Landing latch. First floor contact also releases the HUD owner. | `39:A0EB`, `39:A110`, `39:A122`, `39:A132` |
| Crush Crawfish D | +$3C | 1 | The same offset has a different meaning on this body. Negative is attached. | `03:D24E` |
| Low WRAM | $0058 | 1 | Status in the posted task. P is the actor visit issuing the request. A status published on admission k is visible on actor visit P+k in the tested ordering. | `3F:E21B`, `3F:E22A`, `3F:E258` |
| Low WRAM | $1F1F | 2 | Boss owner slot. Zero at initialization except for Hornet, where the first floor contact clears both bytes. | `02:E0CF`, `02:E0D2`, `39:A124`, `39:A127` |
| Low WRAM | $1F36 | 1 | Ordinary completion increments. In stage $0C the alternate helper instead sets $80. | `13:E3AD`, `13:E3B2`, `39:A14E` |
| Low WRAM | $1FC4 | 1 | Ordinary Neon Tiger result. The actor and the earlier event documented in x3-event-13 can enter different parts of this logic. | `13:E3AA` |
| Low WRAM | $1FDA | 1 | Rematch bits in ID order $52..59 are $02,$01,$80,$40,$08,$04,$10,$20. | `13:E3B8` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `13:DCAB` | `8D E3` | `13` | `13:E38D` | `13:DCA4` | Mode four after lethal contact. |
| `13:E392` | `98 E3` | `13` | `13:E398` | `13:E38F` | Delay setup. |
| `13:E394` | `9E E3` | `13` | `13:E39E` | `13:E38F` | Countdown and shared service. |
| `13:E396` | `A2 E3` | `13` | `13:E3A2` | `13:E38F` | Signal then release. |
| `13:DE4E` | `74 CB 04` | encoded | `04:CB74` | `13:DE4D` | Scan at most nine weapon slots. |
| `13:DEA2` | `67 B9 04` | encoded | `04:B967` | `13:DEA1` | Install script $12. |
| `13:DEB5` | `36 D6 02` | encoded | `02:D636` | `13:DEB4` | Append a visible slot pointer. |
| `13:DEB9` | `4A B9 04` | encoded | `04:B94A` | `13:DEB8` | Tick the chosen script. |
| `13:DEBD` | `A2 BC 04` | encoded | `04:BCA2` | `13:DEBC` | Queue the selected transfer. |
| `13:E39B` | `BA E0 02` | encoded | `02:E0BA` | `13:E39A` | Initialize, submit and return to the actor caller. |
| `13:E39F` | `E6 E0 02` | encoded | `02:E0E6` | `13:E39E` | Test the delay or dispatch the worker. |
| `13:E3A3` | `CF D8 04` | encoded | `04:D8CF` | `13:E3A2` | Compare the current stage with $0C. |
| `13:E3B3` | `E1 D8 04` | encoded | `04:D8E1` | `13:E3B2` | Choose the rematch exit. |
| `13:E3BC` | `28 D9 02` | encoded | `02:D928` | `13:E3BB` | Clear the actor header. |
| `02:E0D6` | `CA D1 04` | encoded | `04:D1CA` | `02:E0D5` | Player hold request. |
| `02:E0E3` | `36 D6 02` | encoded | `02:D636` | `02:E0E2` | Common visible submission. |
| `02:E0EF` | `C9 E1 3F` | encoded | `3F:E1C9` | `02:E0EE` | Worker with its own nested selectors. |
| `03:CD88` | `BA E0 02` | encoded | `02:E0BA` | `03:CD87` | Blizzard Buffalo initialization. |
| `03:CD8C` | `E6 E0 02` | encoded | `02:E0E6` | `03:CD8B` | Blizzard Buffalo countdown. |
| `13:F7A9` | `BA E0 02` | encoded | `02:E0BA` | `13:F7A8` | Gravity Beetle initialization. |
| `13:F7B1` | `E6 E0 02` | encoded | `02:E0E6` | `13:F7B0` | Gravity Beetle countdown. |
| `03:D259` | `67 B9 04` | encoded | `04:B967` | `03:D258` | Choose a pincer-dependent script. |
| `39:A0FC` | `CA D1 04` | encoded | `04:D1CA` | `39:A0FB` | Player hold before the fall. |
| `39:A10C` | `36 D6 02` | encoded | `02:D636` | `39:A10B` | Submit the falling body. |
| `39:A115` | `F8 D6 02` | encoded | `02:D6F8` | `39:A114` | Integrate motion with acceleration. |
| `39:A119` | `F7 C0 04` | encoded | `04:C0F7` | `39:A118` | Terrain resolution. |
| `39:A137` | `C9 E1 3F` | encoded | `3F:E1C9` | `39:A136` | Bypass the $02:E0E6 wrapper. |
| `39:A144` | `CF D8 04` | encoded | `04:D8CF` | `39:A143` | Stage comparison after the negative result. |
| `3F:E21C` | `AF 81 00` | encoded | `00:81AF` | `3F:E21B` | Post to task slot $20. |
| `3F:E228` | `93 E3` | `3F` | `3F:E393` | `3F:E227` | Submit when the global gates allow it. |
| `3F:E246` | `00 80 01` | encoded | `01:8000` | `3F:E245` | Command request instead of submission. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 13:DCA0

ID $56 primary mode dispatch.

```asm
; Source    M   X   Instruction       Interpretation
13:DCA0   8   8   SEP #$30
13:DCA2   8   8   LDX $01
13:DCA4   8   8   JMP ($DCA7,X)     ; X=4 after the hit, even offsets in program bank $13. There are other primary modes.
```

### 13:DE4D

Post-action weapon test. The seeded one-HP shot takes BMI.

```asm
; Source    M   X   Instruction       Interpretation
13:DE4D   8   8   JSL $04CB74       ; At $04:CF5C clear the low HP. $04:CFA1 sets bit 7 again. $04:CFE2 restores A low=$FF, N=1, Z=0. In this fixture P=$B1 and X=Y=$D8. The shot enters mode six.
13:DE51   8   8   BMI $13:DE95
13:DE53   8   8   BNE $13:DE66      ; Two HP takes this nonzero path with one HP remaining and mode eight on the shot.
```

### 13:DE95

Choose an image and append a body pointer.

```asm
; Source    M   X   Instruction       Interpretation
13:DE95   8   8   LDA #$04
13:DE97   8   8   STA $01           ; Combat mode 2 becomes 4. Clear both action bytes and start +$3A at zero.
13:DE99   8   8   STZ $02
13:DE9B   8   8   STZ $03
13:DE9D   8   8   STZ $3A
13:DE9F   8   8   LDA #$12
13:DEA1   8   8   JSL $04B967       ; Group $79 selector $12 sets image $2D, cursor $BD92 and marker $80.
13:DEA5   8   8   LDA $01
13:DEA7   8   8   STA $1F54
13:DEAA   8   8   LDA $02
13:DEAC   8   8   STA $1F55
13:DEAF   8   8   LDA $03
13:DEB1   8   8   STA $1F56
13:DEB4   8   8   JSL $02D636       ; With +$12=4 the empty queue receives $0D18 at $07C0.
13:DEB8   8   8   JSL $04B94A       ; This tick changes the timer to $FE. No further script tick occurs on the standard defeat branch.
13:DEBC   8   8   JML $04BCA2       ; Consume the high bit of +$17. The later CPU record packer selects the image by the low seven bits.
```

### 13:E38D

Defeat entry with actor D preserved.

```asm
; Source    M   X   Instruction       Interpretation
13:E38D   8   8   LDX $3A
13:E38F   8   8   JMP ($E392,X)     ; The three words are addresses within this bank. +$3A is an unscaled byte displacement.
```

### 13:E398

First visit after the hit.

```asm
; Source    M   X   Instruction       Interpretation
13:E398   8   8   STZ $0B           ; Clear the variant. The late worker tests this byte before considering a second pair of global clears.
13:E39A   8   8   JML $02E0BA       ; There is no return to $E39E on this visit. +$39 remains 60 after t=1.
```

### 13:E39E

Subsequent visits.

```asm
; Source    M   X   Instruction       Interpretation
13:E39E   8   8   JML $02E0E6       ; t=2..61 reach the decrement. t=62 enters the shared service.
```

### 13:E3A2

Completion selector on a separate visit.

```asm
; Source    M   X   Instruction       Interpretation
13:E3A2   8   8   JSL $04D8CF       ; The shared service sets +$34=$FF at t=704 and +$3A reaches four. This path runs on t=705.
13:E3A6   8   8   BEQ $13:E3B2
13:E3A8   8   8   LDA #$FF
13:E3AA   8   8   STA $1FC4         ; Set $1FC4=$FF, independent of the separate type-two event.
13:E3AD   8   8   INC $1F36         ; In a fixture with no previous writer, 0 becomes 1. The active-stage health check follows the enemy pass.
13:E3B0   8   8   BRA $13:E3BB
```

### 13:E3B2

Rematch alternative and common release.

```asm
; Source    M   X   Instruction       Interpretation
13:E3B2   8   8   JSL $04D8E1       ; The stage-$0C branch instead sets $1F36=$80 and $1FB5=1.
13:E3B6   8   8   LDA #$08
13:E3B8   8   8   TSB $1FDA         ; OR bit three into the rematch flags.
13:E3BB   8   8   JML $02D928       ; Retire the record and return to the enemy scan.
```

### 02:E0BA

Compare the initializer return sites.

```asm
; Source    M   X   Instruction       Interpretation
02:E0BA   8   8   SEP #$30
02:E0BC   8   8   STZ $00CB
02:E0BF   8   8   STZ $00CC
02:E0C2   8   8   STZ $00CD
02:E0C5   8   8   STZ $34
02:E0C7   8   8   INC $3A           ; Unlike +$02 and +$03, this selector is outside the worker state machine.
02:E0C9   8   8   INC $3A
02:E0CB   8   8   LDA #$3C
02:E0CD   8   8   STA $39           ; 60. No subtraction here.
02:E0CF   8   8   STZ $1F1F         ; Both bytes of the HUD owner clear before the control request.
02:E0D2   8   8   STZ $1F20
02:E0D5   8   8   JSL $04D1CA       ; The live unblocked case writes $9E to the player request byte.
02:E0D9   8   8   LDA #$7F
02:E0DB   8   8   STA $1F4F
02:E0DE   8   8   LDA $38
02:E0E0   8   8   TSB $11
02:E0E2   8   8   JML $02D636       ; Submit once on this path. An actor returning to a second submission can occupy two queue entries.
```

### 02:E0E6

A test before the decrement.

```asm
; Source    M   X   Instruction       Interpretation
02:E0E6   8   8   LDA $39
02:E0E8   8   8   BEQ $02:E0EE
02:E0EA   8   8   DEC $39           ; A transition from one to zero still submits, without entering the worker.
02:E0EC   8   8   BRA $02:E0E2
```

### 02:E0EE

Dispatch until status becomes negative.

```asm
; Source    M   X   Instruction       Interpretation
02:E0EE   8   8   JSL $3FE1C9       ; The worker uses +$02, +$03 and the separate $0058 status.
02:E0F2   8   8   LDA $34
02:E0F4   8   8   BPL $02:E0FA      ; 1 continues. Only the negative result advances +$3A by two.
02:E0F6   8   8   INC $3A
02:E0F8   8   8   INC $3A
02:E0FA   8   8   RTL
```

### 03:CD85

Blizzard Buffalo uses a returning call.

```asm
; Source    M   X   Instruction       Interpretation
03:CD85   8   8   STZ $0B
03:CD87   8   8   JSL $02E0BA       ; Both this JSL and the adjacent JML submit on t=1. The countdown leaves 59.
03:CD8B   8   8   JML $02E0E6       ; One visit earlier than Neon Tiger.
```

### 13:F7A6

Gravity Beetle overrides the shared delay after the color restore.

```asm
; Source    M   X   Instruction       Interpretation
13:F7A6   8   8   STZ $0B
13:F7A8   8   8   JSL $02E0BA       ; Returning call as in Blizzard Buffalo.
13:F7AC   8   8   LDA #$46
13:F7AE   8   8   STA $39           ; Replace 60 by 70 before the first subtraction, leaving 69 on t=1.
13:F7B0   8   8   JML $02E0E6
```

### 03:D24E

Crush Crawfish with pincer attached.

```asm
; Source    M   X   Instruction       Interpretation
03:D24E   8   8   LDA $3C
03:D250   8   8   BPL $03:D256      ; A negative +$3C selects $0C. Request pointer $10:C67A, image $11.
03:D252   8   8   LDA #$0C
03:D254   8   8   BRA $03:D258
```

### 03:D256

Detached and common selection.

```asm
; Source    M   X   Instruction       Interpretation
03:D256   8   8   LDA #$0D          ; Selector $0D in the same group $68 gives $10:CC4B, image $26.
03:D258   8   8   JSL $04B967
```

### 39:A0E2

Blast Hornet replaces the first delay by a fall and a post-contact interval.

```asm
; Source    M   X   Instruction       Interpretation
39:A0E2   8   8   STZ $00CB
39:A0E5   8   8   STZ $00CC
39:A0E8   8   8   STZ $00CD
39:A0EB   8   8   STZ $3C           ; Clear the floor latch before moving. Do not clear the HUD owner yet.
39:A0ED   8   8   STZ $0B
39:A0EF   8   8   LDA #$02
39:A0F1   8   8   STA $3A
39:A0F3   8   8   LDA #$40
39:A0F5   8   8   STA $1E           ; Vertical acceleration magnitude $40 in 8.8 units.
39:A0F7   8   8   LDA #$1E
39:A0F9   8   8   STA $39           ; 30 still present on t=1.
39:A0FB   8   8   JSL $04D1CA
39:A0FF   8   8   LDA $38
39:A101   8   8   TSB $11
39:A103   8   8   REP #$20
39:A105  16   8   STZ $1C           ; Set initial velocity to zero. Remaining position fractions are not cleared.
39:A107  16   8   STZ $1A
39:A109  16   8   SEP #$20
39:A10B   8   8   JSL $02D636
39:A10F   8   8   RTL
```

### 39:A110

Blast Hornet starts counting on contact.

```asm
; Source    M   X   Instruction       Interpretation
39:A110   8   8   LDA $3C
39:A112   8   8   BNE $39:A12A
39:A114   8   8   JSL $02D6F8       ; Update velocity and position before the collision test.
39:A118   8   8   JSL $04C0F7
39:A11C   8   8   LDA $2B
39:A11E   8   8   BIT #$04
39:A120   8   8   BEQ $39:A10B      ; Without floor bit two branch back to the submission.
39:A122   8   8   INC $3C           ; At (8096,2119), zero fractions and the stage-one foreground, the first contact corrects Y to 2199 on t=26.
39:A124   8   8   STZ $1F1F
39:A127   8   8   STZ $1F20
39:A12A   8   8   LDA $39
39:A12C   8   8   BEQ $39:A132
39:A12E   8   8   DEC $39           ; Counter goes from 30 to 29 on this contact visit.
39:A130   8   8   BRA $39:A10B
```

### 39:A132

Enter the common worker only after a latched landing.

```asm
; Source    M   X   Instruction       Interpretation
39:A132   8   8   LDA $3C
39:A134   8   8   BEQ $39:A10B
39:A136   8   8   JSL $3FE1C9       ; First call on t=56 for the 80-pixel case. +$34 turns negative on t=698.
39:A13A   8   8   LDA $34
39:A13C   8   8   BMI $39:A13F
39:A13E   8   8   RTL
```

### 39:A13F

No extra exit visit for Hornet.

```asm
; Source    M   X   Instruction       Interpretation
39:A13F   8   8   LDA #$04
39:A141   8   8   STA $3A           ; Fall through after the store.
39:A143   8   8   JSL $04D8CF
39:A147   8   8   BEQ $39:A153
39:A149   8   8   LDA #$FF
39:A14B   8   8   STA $1FBE
39:A14E   8   8   INC $1F36         ; Increment on t=698, the same visit as the final negative status.
39:A151   8   8   BRA $39:A15C
```

### 3F:E214

Common post, called P in the timing comparisons.

```asm
; Source    M   X   Instruction       Interpretation
3F:E214   8   8   LDA #$96
3F:E216   8   8   XBA               ; XBA builds B:A=$96F6 after the next immediate.
3F:E217   8   8   LDA #$F6
3F:E219   8   8   LDX #$20
3F:E21B   8   8   JSL $0081AF       ; The D=0 adapter stores $96F6 at $52 and $0101 at $50.
3F:E21F   8   8   LDA #$02
3F:E221   8   8   STA $03
3F:E223   8   8   LDA #$01
3F:E225   8   8   STA $36           ; One makes the first periodic request due on P+1.
3F:E227   8   8   JMP $E393
```

### 3F:E22A

Five suppresses the next submission.

```asm
; Source    M   X   Instruction       Interpretation
3F:E22A   8   8   LDA $0058
3F:E22D   8   8   CMP #$05          ; The task publishes five on admission 489 after P+488. The actor observes it on P+489.
3F:E22F   8   8   BNE $3F:E249
3F:E231   8   8   LDA $1EAA
3F:E234   8   8   BEQ $3F:E23B
3F:E236   8   8   LDA #$02
3F:E238   8   8   TRB $00C1
3F:E23B   8   8   LDA #$01
3F:E23D   8   8   STA $34           ; Positive marker one until the end of the final countdown.
3F:E23F   8   8   LDA #$04
3F:E241   8   8   STA $03
3F:E243   8   8   LDA #$29
3F:E245   8   8   JML $018000
```

### 3F:E258

Wait for the last restored palette.

```asm
; Source    M   X   Instruction       Interpretation
3F:E258   8   8   LDA $0058
3F:E25B   8   8   BPL $3F:E267      ; The ordinary task writes $FF at $00:9829 on admission 521, after restoring the words. Actor visit P+521 observes it.
3F:E25D   8   8   LDA #$3C
3F:E25F   8   8   STA $35           ; Start 60. This branch does not decrement.
3F:E261   8   8   LDA #$04
3F:E263   8   8   STA $02
3F:E265   8   8   STZ $03
3F:E267   8   8   RTL
```

### 3F:E268

Delay to the negative owner status.

```asm
; Source    M   X   Instruction       Interpretation
3F:E268   8   8   DEC $35           ; The first subtraction is P+522 and the last P+581.
3F:E26A   8   8   BNE $3F:E28D
3F:E26C   8   8   LDA $09FF
3F:E26F   8   8   AND #$7F
3F:E271   8   8   BEQ $3F:E289
3F:E273   8   8   LDA $0B           ; The regular Maverick initializers clear this field. They skip the conditional pair of stores.
3F:E275   8   8   BEQ $3F:E289
3F:E277   8   8   LDA $1FAE
3F:E27A   8   8   CMP #$0B
3F:E27C   8   8   BNE $3F:E283
3F:E27E   8   8   LDA $0CC8
3F:E281   8   8   BNE $3F:E289
3F:E283   8   8   STZ $1F45
3F:E286   8   8   STZ $1F4F
3F:E289   8   8   LDA #$FF
3F:E28B   8   8   STA $34           ; Selector 2 of the shared countdown now advances. Hornet consumes the same value in its own caller.
3F:E28D   8   8   RTL
```

## Sources

- `docs/parity/native-code/x3/x3-event-13.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-13e3bf.md`
- `docs/parity/native-code/x3/x3-neon-tiger.md`
- `docs/parity/native-code/x3/x3-boss-victory.md`
- `docs/parity/native-code/x3/x3-buster-hit.md`
- `docs/parity/native-code/x3/x3-shared-00dd55.md`
- `docs/parity/native-code/x3/x3-shared-0096f6.md`
- `docs/parity/native-code/x3/x3-shared-3fe2fc.md`
- `docs/parity/native-code/x3/x3-shared-3fe34a.md`
- `docs/parity/native-code/x3/x3-shared-3fe2d3.md`
- `docs/parity/native-code/x3/x3-pool-f527-1d.md`
- `docs/parity/native-code/x3/x3-actor-54.md`
- `docs/parity/native-code/x3/x3-crush-crawfish.md`
- `docs/parity/native-code/x3/x3-actor-55.md`
- `docs/parity/native-code/x3/x3-actor-58.md`
- `docs/parity/native-code/x3/x3-actor-59.md`
- `docs/parity/native-code/x3/x3-toxic-seahorse.md`
- `docs/parity/native-code/x3/x3-service-04d8cf.md`
- `docs/parity/native-placements/x3.md`
- `tools/parity/test_x3_banks3c_3f.py`
- `XSharp.Bosses.X3/Controllers/NeonTigerControl.cs`
- `XSharp.Bosses.X3/Controllers/BlastHornetControl.cs`
- `XSharp.Bosses.X3/Controllers/CrushCrawfishControl.cs`
- `XSharp.Bosses.X3/NeonTiger.cs`
- `XSharp.Bosses.X3/BlastHornet.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Boss.cs`

## Open questions

- Regression. test_x3_boss_defeat.py runs the real scan with a centered ID zero projectile ($06:B7FB rectangle) and the stage marker coordinates. All eight native damage rows cost one HP. It checks a surviving two-HP control, the lethal scan, queue entry and the pointer actually written by $03:8EF9 through $03:8F70. No graphics are extracted. Contact ends before any subsequent enemy visits.
- First image on t=0. Hex ID, selector, group, image index and request pointer respectively. $52 0D 61 10 10:A722. $53 08 52 19 0F:EB49. $54 attached 0C 68 11 10:C67A and detached 0D 68 26 10:CC4B. $55 0A 25 19 0E:DC6B. $56 12 79 2D 11:8546. $57 02 92 04 11:CC40. $58 10 AE 2A 12:C260. $59 0C 5B 14 10:873A. Neon Tiger enters $07C0. The other seven enter $0800.
- Ordinary schedule. P=123 for Crush Crawfish, Tunnel Rhino, Neon Tiger, Toxic Seahorse and Volt Catfish. Blizzard Buffalo posts on 122 and Gravity Beetle on 132. Their returning calls explain two submissions on t=1 in the empty fixture. Each post is 61 visits after entering $3F:E1C9. The initial wait, gated interval and release request are consumed by the supplied player on t=2, P-60 and P respectively.
- Hornet. From X=8096, Y=2119 in the original stage-one foreground, contact is t=26, P=117. Starting instead at Y=2199 gives t=2. Other tested origins 2176,2167,2151,2135,2112 contact on t=14,16,20,23,27. The resulting rule is P=contact+91. The marker itself at Y=2208 is below the corrected origin. The test subtracts height before contact. The placement, floor and empty-slot conditions do not establish that exact lethal hits occurred in play.
- Effects. The $09/$80 moving request occurs on multiples of four of $09CC from P+1 through P+246. With $09CC=t it first occurs on 124 for the five ordinary cases and Buffalo, 120 for Hornet and 136 for Beetle. With a clock offset of one Buffalo starts on 123. The independent $02/$05 periodic request has 43 visits from P+1 through P+487 with nominal radii 8,16,24,32. On Neon Tiger t=124 both requests succeed in that order and both reach the later effect sweep. Counts of requests after that need no assumption of successful allocation.
- Release. The final body submission is P+488, hide P+489. The last original palette restoration in the tested worker is after the actor on P+520. The actor sees the negative status at P+521 and reaches +$34=$FF on P+581. Ordinary $1F36 goes from zero to one on 705 for the five, 704 Buffalo, 714 Beetle, 698 Hornet. Hornet signals on the same visit as the final worker result. The others need one more. With the normal stage and living player gates, the next player visit requests action $1A and the following visit first executes $04:9D12. Supplied floor bit two selects step four. Without it the step becomes two.
- Limits. Task $20 is replayed by its measured status sequence in test_x3_banks3c_3f.py. The fixture supplies one gate per admission, $1F72 zero, no competing task, initially free queues, no competing sprites and player dispatch on control requests and the first two victory visits. A separate test injects defeat selector four at stage $0C and sets $1FB2 bit zero to avoid processing a device command. That branch gives stage selector $0E without action $1A. No rematch fight or interrupted scheduler is claimed.
- XSharp. NeonTigerControl selects 18 after lethal damage and BlastHornetControl counts 30 starting at landing. CrushCrawfishControl defers its first subtraction like the CPU. The generic non-X1 Boss path instead requests a fixed series of 78 offsets every five exploding updates, fades backgrounds on its own timeline and checks completion at counter 542. These counters have different origins. Compare the actual per-boss handoff to Die, the freeze callback, first image and first player action separately before converting the visit deltas to rendered frames.

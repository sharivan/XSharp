# X2 — Sole Solar rider motion, linked slots and attack phases

X2 USA SHA-1 637079014421563283cded6aeaa0604597b2e33c. Enemy $1A uses two distinct small effect links and a separate eight-slot projectile pool. The lower seven contact bits determine whether tracking follows the player or oscillates with a rider. A contact correction precedes movement, then an integer position delta transfers to the player. Beam and seeker attacks latch light at opening but accumulate charge from the live index. The death path attempts five debris allocations and descends for 64 calls. The range exit bypasses this sequence. Parsing all 13 event streams at $29:D3D1 with the seven-byte type 3 layout located seven records, all in stage 2. Placement byte 2 selects seekers at $29:DB1C, $29:DD4D and $29:DD6C. Byte zero selects the beam at $29:DB24, $29:DB3A, $29:DB5F and $29:DD5C. Isolated one-pixel camera crossings admit all seven records from the stage directory. XSharp tests the nonzero variant with 1, which takes the same branch. The regular enemy scheduler forces M8/X8 at $00:D1C7. The local REP and SEP instructions select word arithmetic and slot pointers as required. Width-preserving helpers have one representative decode at joins. The 32 signed velocity pairs at $06:F224 match the quarter-wave reconstruction in SoleSolarSeeker.cs. The stage 02 switch test runs two of these records through $07:AE25 (file $03AE25) after a Crystal Hunter hit. The published light at $1F53 changes after the actor pass. A beam cancels while a seeker burst finishes at the slower rate. At the (1304,952) beam marker, $08:CC7F (file $044C7F) detects an upper rider before motion. $08:CD2E adds the integer displacement. In the bright trial, the first four beams share launch times with XSharp but all four Y origins differ. Two simultaneous plants share effect capacity. With three vacancies the first frees its charge slot at $07:B007 (file $03B007) on visit 185 and the second takes it on that pass. The second plant fires 43 visits later than in the unrestricted trial. Projectile ages below start at 1 for setup. $04:CE11 (file $024E11) continues the beam after a player hit. $02:D81B (file $01581B) retires the seeker and returns one owner credit on the next visit. During destruction at $07:B225 (file $03B225) the charge slot becomes the first fragment. The body still rewrites its integer center on 63 visits. Both range and damage paths call the same row-three drop service, with different placement outcomes. A charged Strike Chain can kill the seeker and still hit the plant on age 24. The last receiver sets the pending weapon response. Only one late debit follows.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Sole Solar body direct page | +$01 | 1 | Even lifecycle byte. 0 initializes, 2 runs, 4 retires. | `07:AE25`, `07:AE70`, `07:AE96` |
| Sole Solar body direct page | +$02 | 1 | Live group offsets 0, 2, 4, 6, 8 and $0A. In retirement the same byte selects start, debris, descent or cleanup. | `07:AE7B`, `07:AEF1`, `07:AF5D`, `07:B017`, `07:B01E`, `07:AF7C`, `07:B216`, `07:B244`, `07:B299` |
| Sole Solar body direct page | +$03 | 1 | Even nested offset local to each live group. The burst has five entries through 8. | `07:AEF6`, `07:AF67`, `07:B026`, `07:B0D2`, `07:B1BF` |
| Sole Solar body direct page | +$05 | 2 | Integer X in pixels. Snapshot at +$22 precedes the ordinary update. | `00:D213`, `00:D215`, `07:AF0D`, `07:B364`, `08:CD31` |
| Sole Solar body direct page | +$07 | 3 | Y in 16.8 pixels. +$08 is the integer word. The ordinary scheduler saves it to +$24 for rider transport. | `00:D217`, `00:D219`, `07:AE5F`, `07:B2F9`, `08:CD3D` |
| Sole Solar body direct page | +$0A | 1 | Enemy ID $1A. Doubled to table offset $34 in the body scheduler. | `00:D221`, `00:D223` |
| Sole Solar body direct page | +$0B | 1 | Placement type. Zero selects a beam with a cutoff at 2. Nonzero selects seekers with a cutoff at 3. Actual nonzero placements use 2. | `07:AE98`, `07:B011`, `07:B3C2` |
| Sole Solar body direct page | +$0F | 1 | Bit 7 means an end marker. Low seven bits independently gate firing. | `07:AF2D`, `07:B050`, `07:B11D`, `07:B195` |
| Sole Solar body direct page | +$11 | 1 | Bit 6 selects positive horizontal offsets and velocity. Saved flags are merged from +$39. | `07:AE38`, `07:AE79`, `07:B39C`, `07:B3AB`, `07:B13B` |
| Sole Solar body direct page | +$1A | 1 | Low byte used as the direction latch during riding. Zero descends and one ascends. Start of lowering resets the full word. | `07:AE4E`, `07:B313`, `07:B330`, `07:B349`, `07:B1F4` |
| Sole Solar body direct page | +$1C | 2 | Signed upward-positive 8.8 velocity. $0100 rises by one pixel, $FF00 lowers by one. | `07:AF37`, `07:B1F2`, `07:B306`, `07:B343`, `07:B386`, `07:B394` |
| Sole Solar body direct page | +$1E | 1 | Debris subtype base, $AE for the primary body and $AF on the nonzero destruction path. | `07:AE52`, `07:AE9E`, `07:B260` |
| Sole Solar body direct page | +$1F | 1 | Latched illumination. Beam records use twice this value, seekers index the burst table directly. | `07:AF89`, `07:B069`, `07:B0FB` |
| Sole Solar body direct page | +$20 | 2 | Offset $C525 in the assumed data bank. Four collision bytes are signed center offsets +1 and -3 and half sizes 11 and 13. | `07:AE56`, `07:AE59`, `08:CC98` |
| Sole Solar body direct page | +$27 | 1 | Eight initial HP. The common damage service runs after the active state. | `07:AE3E`, `07:AE80` |
| Sole Solar body direct page | +$2C | 1 | Set to $80 before each contact check. A successful upper contact sets bit zero. Low seven bits gate rider movement. | `07:B3B0`, `08:CCE7`, `07:B2EE`, `07:B3B7` |
| Sole Solar body direct page | +$33 | 2 | Untagged stem slot base, assigned after successful small allocation. Integer position follows the body at Y + 32. | `07:AE5D`, `07:AEBE`, `07:B35A`, `07:B229`, `07:B2AA` |
| Sole Solar body direct page | +$35 | 2 | Optional charging slot pointer. Normal completion and retraction clear it. Destruction clears the target header while retaining the pointer. | `07:AE5B`, `07:AF99`, `07:B00D`, `07:B1D9`, `07:B232`, `07:B369`, `07:B2B2` |
| Sole Solar body direct page | +$37 | 2 | Initial integer Y. Active movement tests the interval from base minus 64 through base. Alignment requires Y no greater than base minus 16. | `07:AE61`, `07:B036`, `07:B0E6`, `07:B31B`, `07:B336` |
| Sole Solar body direct page | +$3B | 1 | Byte countdown for rise, shots and death. Destruction first writes word 4, then counts 4 through 0 for debris, then loads 64 for descent. | `07:AF3D`, `07:B100`, `07:B19A`, `07:B23F`, `07:B282`, `07:B291` |
| Sole Solar body direct page | +$3C | 1 | Modulo-256 charge. Carry changes state before movement. A charge starting at zero takes 43, 86 or 256 additions at constant rates 6, 3 or 1. | `07:AFCB`, `07:AFF6`, `07:AFFC`, `07:AFFE` |
| Sole Solar body direct page | +$3E | 1 | Outstanding seekers. The cap is five. Only successful launches increment it. A later projectile lifecycle call decrements it. | `07:AE4A`, `07:B117`, `07:B183`, `02:D91B` |
| Low RAM | $1F53 | 2 | The low byte supplies the threshold, speed class and saved strength. The charging LDX also reads $1F54 as its high byte. | `07:AF86`, `07:AFF3`, `07:AFF9`, `07:B2E1`, `07:B3C6`, `07:B3CD` |
| Low RAM | $1818 + $20 * n | 32 | Forty small slots, indices 0 through 39. First zero leading word wins. | `00:DA99`, `00:DA9C`, `00:DAA3`, `00:DAA7` |
| Low RAM | $1318 + $40 * n | 64 | Eight projectile slots for the beam and seekers. First zero leading word wins. | `00:DB1E`, `00:DB21`, `00:DB28`, `00:DB2C` |
| Small effect slot at X | +$0A | 2 | Type and subtype bytes. Stem $10/$09 later becomes $10/$1D. Charging uses $10/$0A. Debris uses $2B plus a separate subtype. | `07:AED5`, `07:AEDA`, `07:AFA0`, `07:AFA5`, `07:B22D`, `07:B256`, `07:B262` |
| Beam direct page | +$0B | 1 | Even offset into paired damage and selector bytes at DB:$DE82, and a word table at DB:$DE88. | `07:B06C`, `04:CE24`, `04:CE26`, `04:CE2F`, `04:CE3A` |
| Beam direct page | +$37 | 1 | Remaining lifetime in active calls. Initially 96, with a finish-call skip on odd ticks below 16. | `04:CE45`, `04:CE61`, `04:CE65`, `04:CE6E` |
| Seeker direct page | +$37 | 2 | Raw originating body slot base, supplied by TDC. No tag or generation number participates in release. | `07:B146`, `07:B147`, `02:D919`, `02:D91B` |
| Seeker direct page | +$39 | 2 | 8.8 heading initialized to 8 or 24. Steering adds or subtracts $C0 every fourth global tick. Only five integer bits select the 32 four-byte velocity pairs. | `02:D83B`, `02:D83F`, `02:D89D`, `02:D8A5`, `02:D8A8`, `02:D8C0` |
| Seeker direct page | +$3D | 1 | Flight budget of 200. Collision and range can preempt decrement. | `02:D875`, `02:D905` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:FBC2` | `E0 FC` | `00` | `00:FCE0` | `00:D225` | Offset $34 in the program-bank word table. Enemy $1A. |
| `00:FA45` | `BB FA` | `00` | `00:FABB` | `00:D1BE` | Offset $0E in the program-bank word table. Beam $07. |
| `00:FA47` | `C0 FA` | `00` | `00:FAC0` | `00:D1BE` | Offset $10 in the program-bank word table. Seeker $08. |
| `07:AE2A` | `30 AE` | `07` | `07:AE30` | `07:AE27` | Offset $00 in the program-bank word table. Initialize. |
| `07:AE2C` | `66 AE` | `07` | `07:AE66` | `07:AE27` | Offset $02 in the program-bank word table. Update live body. |
| `07:AE2E` | `16 B2` | `07` | `07:B216` | `07:AE27` | Offset $04 in the program-bank word table. Retire. |
| `07:AEA3` | `AF AE` | `07` | `07:AEAF` | `07:AE7D` | Offset $00 in the program-bank word table. Allocate stem. |
| `07:AEA5` | `F6 AE` | `07` | `07:AEF6` | `07:AE7D` | Offset $02 in the program-bank word table. Wake and rise. |
| `07:AEA7` | `64 AF` | `07` | `07:AF64` | `07:AE7D` | Offset $04 in the program-bank word table. Open and charge. |
| `07:AEA9` | `23 B0` | `07` | `07:B023` | `07:AE7D` | Offset $06 in the program-bank word table. Beam. |
| `07:AEAB` | `CF B0` | `07` | `07:B0CF` | `07:AE7D` | Offset $08 in the program-bank word table. Seeker burst. |
| `07:AEAD` | `BC B1` | `07` | `07:B1BC` | `07:AE7D` | Offset $0A in the program-bank word table. Retract. |
| `07:AEFB` | `01 AF` | `07` | `07:AF01` | `07:AEF8` | Offset $00 in the program-bank word table. Dormant gate. |
| `07:AEFD` | `2D AF` | `07` | `07:AF2D` | `07:AEF8` | Offset $02 in the program-bank word table. Wake marker. |
| `07:AEFF` | `44 AF` | `07` | `07:AF44` | `07:AEF8` | Offset $04 in the program-bank word table. Rise. |
| `07:AF6F` | `73 AF` | `07` | `07:AF73` | `07:AF69` | Offset $00 in the program-bank word table. Open. |
| `07:AF71` | `D8 AF` | `07` | `07:AFD8` | `07:AF69` | Offset $02 in the program-bank word table. Accumulate. |
| `07:B02E` | `34 B0` | `07` | `07:B034` | `07:B028` | Offset $00 in the program-bank word table. Align. |
| `07:B030` | `50 B0` | `07` | `07:B050` | `07:B028` | Offset $02 in the program-bank word table. Attempt beam. |
| `07:B032` | `C1 B0` | `07` | `07:B0C1` | `07:B028` | Offset $04 in the program-bank word table. Recover. |
| `07:B0DA` | `E4 B0` | `07` | `07:B0E4` | `07:B0D4` | Offset $00 in the program-bank word table. Align. |
| `07:B0DC` | `07 B1` | `07` | `07:B107` | `07:B0D4` | Offset $02 in the program-bank word table. Opening marker. |
| `07:B0DE` | `17 B1` | `07` | `07:B117` | `07:B0D4` | Offset $04 in the program-bank word table. Attempt seeker. |
| `07:B0E0` | `95 B1` | `07` | `07:B195` | `07:B0D4` | Offset $06 in the program-bank word table. Interval. |
| `07:B0E2` | `AE B1` | `07` | `07:B1AE` | `07:B0D4` | Offset $08 in the program-bank word table. Closing marker. |
| `07:B1C7` | `CD B1` | `07` | `07:B1CD` | `07:B1C1` | Offset $00 in the program-bank word table. Clear charge link. |
| `07:B1C9` | `E8 B1` | `07` | `07:B1E8` | `07:B1C1` | Offset $02 in the program-bank word table. Closing marker. |
| `07:B1CB` | `FD B1` | `07` | `07:B1FD` | `07:B1C1` | Offset $04 in the program-bank word table. Descend. |
| `07:B21B` | `25 B2` | `07` | `07:B225` | `07:B218` | Offset $00 in the program-bank word table. Prepare death. |
| `07:B21D` | `47 B2` | `07` | `07:B247` | `07:B218` | Offset $02 in the program-bank word table. Five attempts. |
| `07:B21F` | `9C B2` | `07` | `07:B29C` | `07:B218` | Offset $04 in the program-bank word table. Fixed descent. |
| `07:B221` | `A8 B2` | `07` | `07:B2A8` | `07:B218` | Offset $06 in the program-bank word table. Cleanup alias. |
| `07:B223` | `A8 B2` | `07` | `07:B2A8` | `07:B218` | Offset $08 in the program-bank word table. Range cleanup. |
| `04:CE16` | `1A CE` | `04` | `04:CE1A` | `04:CE13` | Offset $00 in the program-bank word table. Beam initialization. |
| `04:CE18` | `4C CE` | `04` | `04:CE4C` | `04:CE13` | Offset $02 in the program-bank word table. Beam update. |
| `02:D820` | `26 D8` | `02` | `02:D826` | `02:D81D` | Offset $00 in the program-bank word table. Seeker initialization. |
| `02:D822` | `7E D8` | `02` | `02:D87E` | `02:D81D` | Offset $02 in the program-bank word table. Seeker update. |
| `02:D824` | `15 D9` | `02` | `02:D915` | `02:D81D` | Offset $04 in the program-bank word table. Release body count. |
| `00:FCE1` | `25 AE 07` | encoded | `07:AE25` | `00:FCE0` | Body entry for the event $1A wrapper. |
| `00:FABC` | `11 CE 04` | encoded | `04:CE11` | `00:FABB` | Beam controller. |
| `00:FAC1` | `1B D8 02` | encoded | `02:D81B` | `00:FAC0` | Seeker controller. |
| `07:AEB4` | `97 DA 00` | encoded | `00:DA97` | `07:AEB3` | Allocate the persistent stem. |
| `07:AF91` | `97 DA 00` | encoded | `00:DA97` | `07:AF90` | Allocate the temporary charging effect. |
| `07:B24C` | `97 DA 00` | encoded | `00:DA97` | `07:B24B` | Each debris attempt uses the same small pool. |
| `07:B05A` | `1C DB 00` | encoded | `00:DB1C` | `07:B059` | Beam allocation. |
| `07:B127` | `1C DB 00` | encoded | `00:DB1C` | `07:B126` | Seeker allocation. |
| `07:B3B3` | `7F CC 08` | encoded | `08:CC7F` | `07:B3B2` | Probe vertical or side contact before movement. |
| `07:B3BE` | `2E CD 08` | encoded | `08:CD2E` | `07:B3BD` | Carry the player after state movement. |
| `07:B001` | `D2 B2` | `07` | `07:B2D2` | `07:B000` | Track only while the charge has not carried. |
| `07:B043` | `D2 B2` | `07` | `07:B2D2` | `07:B042` | Continue tracking until high enough for a beam. |
| `07:B0F3` | `D2 B2` | `07` | `07:B2D2` | `07:B0F2` | Continue tracking until high enough for seekers. |
| `07:B34C` | `79 B3` | `07` | `07:B379` | `07:B34B` | Apply signed vertical endpoint guards. |
| `07:B353` | `57 B3` | `07` | `07:B357` | `07:B352` | Synchronize links after tracking. |
| `07:B2A5` | `57 B3` | `07` | `07:B357` | `07:B2A4` | Synchronize remaining links during death descent. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:C52F` | `03452F` | `07:B0FD` | 3 | 1 | 1 | 3 | Budget of 3, 2 or 1 seeker attempts. Byte X takes saved strength 0..2 at alignment. |
| `06:C533` | `034533` | `07:AFF9` | 3 | 1 | 1 | 3 | Charge increments 6, 3 and 1 from live light. Word X takes 0..2 with $1F54 zero in the measured stage path. |
| `06:DE82` | `035E82` | `04:CE26`, `04:CE2F` | 2 | 2 | 1 + 1 | 4 | Damage and frame selector byte pairs for eligible beam strengths 0 and 1, DBR=$06 and X=0,2. |
| `06:DE88` | `035E88` | `04:CE3A` | 2 | 2 | 2 | 4 | Word offsets of the two collision records selected by those same X values. |
| `06:F224` | `037224` | `02:D8C7`, `02:D8CD` | 32 | 4 | 2 + 2 | 128 | Horizontal and upward velocity words for 32 headings. All 32 pairs execute in one rightward bright flight with contact blocked. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D1BA

Route emitted projectiles by their own IDs.

```asm
; Source    M   X   Instruction       Interpretation
00:D1BA   8   8   LDA $0A
00:D1BC   8   8   ASL A             ; Double ID 7 or 8 to form offsets $0E or $10.
00:D1BD   8   8   TAX
00:D1BE   8   8   JMP ($FA37,X)     ; Use the separate projectile word table at $00:FA37.
```

### 00:D1C1

Iterate the normal enemy pool.

```asm
; Source    M   X   Instruction       Interpretation
00:D1C1   8   8   REP #$20
00:D1C3  16   8   LDA #$0D18
00:D1C6  16   8   TCD               ; Use each $40-byte slot as D, starting at $0D18.
00:D1C7  16   8   SEP #$30          ; Force M8/X8 before checking occupancy.
00:D1C9   8   8   LDA $00
00:D1CB   8   8   BEQ $00:D1D0      ; Skip empty slots.
00:D1CD   8   8   JSR $D211         ; Dispatch the occupied slot through the snapshot path.
00:D1D0   8   8   LDA $1F27         ; $07:B246 returns M16/X16. This load then sees $1F28 as the high byte. With $1F27=0, $1F28=1 the second placed plant skips one initialization under the alternate check. The next slot sees byte reads again.
00:D1D3   8   8   BNE $00:D1FE      ; An external scheduler flag can switch the loop path.
00:D1D5   8   8   REP #$21
00:D1D7  16   8   TDC
00:D1D8  16   8   ADC #$0040        ; Compute the next slot using a word.
00:D1DB  16   8   CMP #$10D8
00:D1DE  16   8   BCC $00:D1C6      ; The exclusive bound $10D8 yields 15 body slots.
00:D1E0  16   8   SEP #$30
00:D1E2   8   8   RTS
```

### 00:D1E3

Recognize the alternate scheduler route.

```asm
; Source    M   X   Instruction       Interpretation
00:D1E3   8   8   REP #$20
00:D1E5  16   8   LDA #$0D18
00:D1E8  16   8   TCD               ; Use the same body pool.
00:D1E9  16   8   SEP #$30          ; Set both widths to eight before inspecting the slot.
00:D1EB   8   8   LDA $00
00:D1ED   8   8   BEQ $00:D1FE      ; Skip empty slots.
00:D1EF   8   8   BPL $00:D1F6      ; A nonnegative slot byte takes the alternate handling path.
00:D1F1   8   8   JSR $D21B         ; Enter after the snapshot, retaining previous +$22 and +$24. Controlled $1F27=1 and active byte $81 pass through $00:D21B with a seeded snapshot X=123 unchanged and charge 0→6.
00:D1F4   8   8   BRA $00:D1FE      ; Advance through the shared scheduler check.
```

### 00:D1F6

Advance between the two body passes.

```asm
; Source    M   X   Instruction       Interpretation
00:D1F6   8   8   LDA $0E
00:D1F8   8   8   BPL $00:D1FE      ; A nonnegative +$0E skips the helper.
00:D1FA   8   8   JSL $00D834       ; Invoke the common helper. A positive active header and +$0E=$81 reach $00:D834 only. With +$0E=1 even that call is skipped. Both hold the charge.
00:D1FE   8   8   LDA $1F27
00:D201   8   8   BEQ $00:D1D0      ; If $1F27 is clear, resume the ordinary loop.
00:D203   8   8   REP #$21
00:D205  16   8   TDC
00:D206  16   8   ADC #$0040        ; Advance by one $40-byte body.
00:D209  16   8   CMP #$10D8
00:D20C  16   8   BCC $00:D1E8      ; Continue while the base is below $10D8.
00:D20E  16   8   SEP #$30          ; Restore byte widths.
00:D210   8   8   RTS
```

### 00:D211

Snapshot position and dispatch the type 3 enemy.

```asm
; Source    M   X   Instruction       Interpretation
00:D211   8   8   REP #$20
00:D213  16   8   LDA $05
00:D215  16   8   STA $22           ; Remember integer X at the start of the ordinary pass.
00:D217  16   8   LDA $08
00:D219  16   8   STA $24           ; Remember integer Y for the later rider delta.
00:D21B  16   8   SEP #$20          ; The alternate scheduler entry skips the snapshot and resumes byte A here.
00:D21D   8   8   LDA #$80
00:D21F   8   8   TRB $0E           ; Clear bit 7 in the update flags.
00:D221   8   8   LDA $0A
00:D223   8   8   ASL A             ; Double ID $1A to $34.
00:D224   8   8   TAX
00:D225   8   8   JMP ($FB8E,X)     ; Read the program-bank word at $00:FBC2, mirrored at $80:FBC2.
```

### 00:D813

Check range with unsigned camera-relative comparisons.

```asm
; Source    M   X   Instruction       Interpretation
00:D813   8   8   REP #$20
00:D815  16   8   SEC
00:D816  16   8   LDA $05
00:D818  16   8   SBC $1E5D         ; Subtract camera X from body X.
00:D81B  16   8   CLC
00:D81C  16   8   ADC #$0040        ; Add a 64-pixel margin.
00:D81F  16   8   CMP #$0180
00:D822  16   8   BCS $00:D831      ; Carry set rejects horizontal offsets outside [-64, 319].
00:D824  16   8   SEC
00:D825  16   8   LDA $08
00:D827  16   8   SBC $1E60         ; Subtract camera Y.
00:D82A  16   8   CLC
00:D82B  16   8   ADC #$0040        ; Use the same margin.
00:D82E  16   8   CMP #$0160        ; Vertical offsets must fall within [-64, 287].
00:D831  16   8   SEP #$20          ; Restore byte A without changing carry.
00:D833   8   8   RTL
```

### 00:DA97

Allocate a small effect for stem, charge or debris.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8  16   REP #$30          ; Search in word mode.
00:DA99  16  16   LDX #$1818        ; First candidate $1818.
00:DA9C  16  16   LDA $0000,X
00:DA9F  16  16   BEQ $00:DAFF      ; Both leading bytes must be zero to qualify.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020        ; Stride $20.
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18
00:DAAA  16  16   BCC $00:DA9C      ; Exclusive limit $1D18, hence 40 entries.
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01          ; Return Z clear with X16 when full.
00:DAB0   8  16   RTL
```

### 00:DAFF

Return an available slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set both M and Z while preserving the word slot address in X.
00:DB01   8  16   RTL               ; Return with M8/X16.
```

### 00:DB1C

Allocate a beam or seeker.

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8  16   REP #$30          ; Use word mode for the slot search.
00:DB1E  16  16   LDX #$1318        ; First candidate $1318.
00:DB21  16  16   LDA $0000,X
00:DB24  16  16   BEQ $00:DAFF      ; A zero header word selects the current slot.
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040        ; Stride $40.
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518
00:DB2F  16  16   BCC $00:DB21      ; Exclusive limit $1518 gives eight entries.
00:DB31  16  16   SEP #$20
00:DB33   8  16   LDA #$01          ; Return Z clear on failure.
00:DB35   8  16   RTL
```

### 00:DB4B

Separate placement reset from direct body release.

```asm
; Source    M   X   Instruction       Interpretation
00:DB4B   8   8   SEP #$20
00:DB4D   8   8   REP #$10
00:DB4F   8  16   LDX $0C           ; Read the optional placement link.
00:DB51   8  16   BEQ $00:DB5C      ; Skip the placement write on a null link.
00:DB53   8  16   PHB
00:DB54   8  16   LDA #$7E
00:DB56   8  16   PHA
00:DB57   8  16   PLB               ; Use bank $7E for this one byte.
00:DB58   8  16   STZ $0000,X       ; Clear the linked placement byte. For the first seeker record the owner is $0D18 and +$0C=$FA34 from $00:DD92. The next crossing reclaims it. An unlinked control leaves the occupancy byte unchanged.
00:DB5B   8  16   PLB               ; Restore DBR.
00:DB5C   8  16   REP #$20          ; The destruction path joins directly here. After lethal damage the row still holds 1. A repeated camera sweep skips allocation until the stage table rebuild at $00:DB8B.
00:DB5E  16  16   STZ $00           ; Clear the active and lifecycle bytes.
00:DB60  16  16   STZ $02           ; Clear both nested state bytes.
00:DB62  16  16   STZ $0E           ; Clear the status and marker pair.
00:DB64  16  16   SEP #$20
00:DB66   8  16   RTL
```

### 00:FABB

Resolve the beam projectile.

```asm
; Source    M   X   Instruction       Interpretation
00:FABB   8   8   JSL $04CE11       ; Projectile 7 enters bank four.
00:FABF   8   8   RTS               ; Return to the projectile loop.
```

### 00:FAC0

Resolve the seeker projectile.

```asm
; Source    M   X   Instruction       Interpretation
00:FAC0   8   8   JSL $02D81B       ; Projectile 8 enters bank two.
00:FAC4   8   8   RTS               ; Return to the projectile loop.
```

### 00:FCE0

Call the body in bank seven.

```asm
; Source    M   X   Instruction       Interpretation
00:FCE0   8   8   JSL $07AE25       ; The long operand is the entry for ID $1A.
00:FCE4   8   8   RTS               ; Return to the slot scheduler.
```

### 02:D81B

Dispatch seeker lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
02:D81B   8   8   LDX $01
02:D81D   8   8   JMP ($D820,X)     ; Select setup, update or owner release.
```

### 02:D826

Choose the initial heading from the spawn subtype.

```asm
; Source    M   X   Instruction       Interpretation
02:D826   8   8   SEP #$10
02:D828   8   8   REP #$20
02:D82A  16   8   LDA #$DEAC
02:D82D  16   8   STA $20           ; Set collision offset $DEAC.
02:D82F  16   8   SEP #$20
02:D831   8   8   LDA $0B
02:D833   8   8   BPL $02:D839      ; Nonnegative subtype selects heading 24. Left launch +$0B=8 reaches $02:D839 and starts at angle $1800. Right launch +$0B=$FF gives $0800. D=$1318, DBR=$06, M8/X8.
02:D835   8   8   LDA #$08
02:D837   8   8   BRA $02:D83B      ; The rightward negative subtype uses heading 8.
```

### 02:D839

Initialize seeker motion and lifetime.

```asm
; Source    M   X   Instruction       Interpretation
02:D839   8   8   LDA #$18
02:D83B   8   8   STA $3A           ; Set the integer heading.
02:D83D   8   8   STA $3E           ; Seed the comparison copy.
02:D83F   8   8   STZ $39           ; Clear the fraction.
02:D841   8   8   LDA #$02
02:D843   8   8   STA $12           ; Initialize mode 2.
02:D845   8   8   LDA #$02
02:D847   8   8   STA $26           ; Set two damage.
02:D849   8   8   LDA #$02
02:D84B   8   8   STA $27           ; Set two HP.
02:D84D   8   8   STZ $30           ; Clear the contact timer.
02:D84F   8   8   LDA $7F8215
02:D853   8   8   STA $18           ; Store the runtime attribute.
02:D855   8   8   LDA $7F8315
02:D859   8   8   ORA #$30
02:D85B   8   8   STA $11           ; Set the flags.
02:D85D   8   8   STA $3F           ; Remember these flags.
02:D85F   8   8   STZ $1F           ; Clear the upper scratch byte.
02:D861   8   8   STZ $1E           ; Clear the lower scratch byte.
02:D863   8   8   LDA #$15
02:D865   8   8   STA $16           ; Select assembly $15.
02:D867   8   8   LDA $3A
02:D869   8   8   LSR A
02:D86A   8   8   AND #$0F
02:D86C   8   8   CLC
02:D86D   8   8   ADC #$0B
02:D86F   8   8   JSL $08C690       ; Choose a direction selector from $0B through $1A.
02:D873   8   8   LDA #$C8
02:D875   8   8   STA $3D           ; Set lifetime 200. Age 1 initializes 200, with launch velocity still ±$0400. Age 2 selects the first flight velocity. A straight step has magnitude $0180.
02:D877   8   8   LDA #$02
02:D879   8   8   STA $01           ; Choose update phase.
02:D87B   8   8   STZ $02           ; Clear the nested phase.
02:D87D   8   8   RTL
```

### 02:D87E

Steer on every fourth global update.

```asm
; Source    M   X   Instruction       Interpretation
02:D87E   8   8   LDA $3F
02:D880   8   8   TSB $11           ; Merge saved flags.
02:D882   8   8   LDA $09CC
02:D885   8   8   AND #$03
02:D887   8   8   BNE $02:D8BC      ; If either low tick bit is set, reuse the current direction. The low tick byte is the reservation tick plus age. Bright, partial and dim seeker reservations on ticks 212, 255 and 425 give the first steering samples on ages 4, 5 and 3 respectively.
02:D889   8   8   LDA $3A
02:D88B   8   8   STA $3E           ; Save the old integer heading.
02:D88D   8   8   JSL $08DD6A       ; Quantize the player direction.
02:D891   8   8   SEC
02:D892   8   8   SBC $3A
02:D894   8   8   AND #$10          ; Difference bit 4 sets the turn direction.
02:D896   8   8   REP #$20
02:D898  16   8   BNE $02:D8A2      ; A set bit subtracts $C0.
02:D89A  16   8   LDA $39
02:D89C  16   8   CLC
02:D89D  16   8   ADC #$00C0        ; Otherwise add $C0, even on equality.
02:D8A0  16   8   BRA $02:D8A8      ; Join the word store.
```

### 02:D8A2

Update the vector before terrain, movement and life checks.

```asm
; Source    M   X   Instruction       Interpretation
02:D8A2  16   8   LDA $39
02:D8A4  16   8   SEC
02:D8A5  16   8   SBC #$00C0        ; Subtract three quarters of one heading.
02:D8A8  16   8   STA $39           ; Store the full word without wrapping here. Without player contact, the right bright launch reaches raw $FFC0 on age 76. The host stores $1FC0. The two have the same table and frame indices.
02:D8AA  16   8   SEP #$20
02:D8AC   8   8   LDA $3A
02:D8AE   8   8   CMP $3E
02:D8B0   8   8   BEQ $02:D8BC      ; Only an integer heading change reloads the selector.
02:D8B2   8   8   LSR A
02:D8B3   8   8   AND #$0F
02:D8B5   8   8   CLC
02:D8B6   8   8   ADC #$0B
02:D8B8   8   8   JSL $08C690       ; Use the new selector.
02:D8BC   8   8   SEP #$10
02:D8BE   8   8   LDA $3A
02:D8C0   8   8   AND #$1F          ; Mask the high byte to 32 possible headings before scaling by four.
02:D8C2   8   8   ASL A
02:D8C3   8   8   ASL A
02:D8C4   8   8   TAX
02:D8C5   8   8   REP #$20
02:D8C7  16   8   LDA $06F224,X     ; Read a signed component from the explicit bank $06 pair table. M16/X8. The age 2 through 201 path visits all 32 offsets 0, 4, …, 124. $00:D9AF adds X and subtracts the Y word.
02:D8CB  16   8   STA $1A           ; Store horizontal speed.
02:D8CD  16   8   LDA $06F226,X
02:D8D1  16   8   STA $1C           ; Store vertical speed.
02:D8D3  16   8   SEP #$20
02:D8D5   8   8   STZ $29           ; Clear the horizontal query offset.
02:D8D7   8   8   STZ $2A           ; Clear the vertical query offset.
02:D8D9   8   8   JSL $08CB5C       ; Query terrain before movement.
02:D8DD   8   8   CMP #$33
02:D8DF   8   8   BCS $02:D90C      ; Unsigned code $33 or above ends flight. The left bright path with $1F1D=1 reads $3B at (799,897) on age 72. Motion and decrement are skipped with timer 130.
02:D8E1   8   8   JSL $00D9AF       ; Move on the selected vector.
02:D8E5   8   8   LDA #$03
02:D8E7   8   8   STA $28           ; Set receiver byte 3.
02:D8E9   8   8   JSL $08D79A       ; Check damage.
02:D8ED   8   8   BEQ $02:D8F5      ; Zero continues.
02:D8EF   8   8   BMI $02:D90C      ; A negative result ends flight. A charged Strike Chain can deal one point to a two-HP seeker. A=1 clears the flag bits and continues. A=$FF on the next visit skips the player probe. The second seeker at (921 + 20/256,882 + 187/256) takes its last point from a tip at (914,878). With $08:DB31 selecting 6, +$30 of the weapon is still zero.
02:D8F1   8   8   LDA #$0E
02:D8F3   8   8   TRB $11           ; Otherwise clear bits 1 through 3.
02:D8F5   8   8   JSL $08D752       ; Run the second contact service.
02:D8F9   8   8   BNE $02:D90C      ; Any nonzero result ends flight. Player (968,872) or (840,872) takes two points on age 29. The seeker enters retirement immediately with 173 on its timer.
02:D8FB   8   8   JSL $00D813       ; Check camera range after movement.
02:D8FF   8   8   BCS $02:D910      ; Range failure skips the retirement effect. Post-move camera offsets −64..319 and −64..287 pass, inclusive. Outside the padded bounds, branch to $02:D910 directly without calling $08:E0F0.
02:D901   8   8   JSL $00D859       ; Run the common finish.
02:D905   8   8   DEC $3D           ; Spend a lifetime call.
02:D907   8   8   BEQ $02:D90C      ; Zero ends flight. With the right launch and player contact blocked, the last submission precedes expiry on age 201.
02:D909   8   8   STZ $28           ; Clear the temporary receiver byte on normal return.
02:D90B   8   8   RTL
```

### 02:D90C

Request seeker retirement.

```asm
; Source    M   X   Instruction       Interpretation
02:D90C   8   8   JSL $08E0F0       ; Invoke the common termination effect.
02:D910   8   8   LDA #$04
02:D912   8   8   STA $01           ; Select lifecycle 4. The owner count is still unchanged.
02:D914   8   8   RTL
```

### 02:D915

Release the owner count in a separate lifecycle call.

```asm
; Source    M   X   Instruction       Interpretation
02:D915   8   8   SEP #$20
02:D917   8   8   REP #$10
02:D919   8  16   LDX $37           ; Read the untagged 16-bit owner pointer.
02:D91B   8  16   DEC $003E,X       ; Decrement owner +$3E without checking owner type or identity. The ordinary age 30 release reduces one to zero. Replacing the owner ID and zeroing its count in a separate control produces $FF. Natural reuse of the owner address remains open.
02:D91E   8  16   JML $00DB67       ; Release the projectile slot.
```

### 04:CE11

Dispatch beam lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
04:CE11   8   8   LDX $01
04:CE13   8   8   JMP ($CE16,X)     ; Select setup or active movement by byte offset.
```

### 04:CE1A

Read paired strength records.

```asm
; Source    M   X   Instruction       Interpretation
04:CE1A   8   8   SEP #$30          ; Force byte widths.
04:CE1C   8   8   LDA #$06
04:CE1E   8   8   STA $12           ; Store mode 6.
04:CE20   8   8   LDA #$15
04:CE22   8   8   STA $16           ; Choose assembly $15.
04:CE24   8   8   LDX $0B
04:CE26   8   8   LDA $DE82,X       ; Read damage from DB:$DE82 + twice the sampled light. X8 is 0 or 2 on both tested facings. Only light 0 and 1 pass the ordinary beam gate. No reachability claim for the third record.
04:CE29   8   8   STA $26           ; Store damage. For the legal beam light levels this is 5 or 3.
04:CE2B   8   8   LDA #$FF
04:CE2D   8   8   STA $27           ; Store $FF in the health field.
04:CE2F   8   8   LDA $DE83,X
04:CE32   8   8   JSL $08C690       ; Use the adjacent selector, 9 or 8. Selector 9 cycles through frames 19..22 and selector 8 holds frame 18. The respective descriptors are $DEA2 and $DE98.
04:CE36   8   8   REP #$20
04:CE38  16   8   LDX $0B
04:CE3A  16   8   LDA $DE88,X
04:CE3D  16   8   STA $20           ; Store the corresponding collision offset from DB:$DE88.
04:CE3F  16   8   SEP #$20
04:CE41   8   8   STZ $28           ; Clear the receiver byte.
04:CE43   8   8   LDA #$60
04:CE45   8   8   STA $37           ; Set lifetime to 96.
04:CE47   8   8   LDA #$02
04:CE49   8   8   STA $01           ; Select movement.
04:CE4B   8   8   RTL
```

### 04:CE4C

Move, decrement and conditionally skip the finish call.

```asm
; Source    M   X   Instruction       Interpretation
04:CE4C   8   8   JSL $00D813       ; Run the padded camera test before horizontal movement.
04:CE50   8   8   BCS $04:CE75      ; Out-of-range beams retire before movement. Fixed camera centered on (1032,904). Rightward X=1224 fails on age 48, leftward X=840 still passes before moving to 836, which fails on 49.
04:CE52   8   8   JSL $00D9E3       ; Update horizontal position.
04:CE56   8   8   JSL $08D752       ; Call the shared interaction service. The service returns 1 on a successful hit but the beam continues to the animation and lifetime update. The bright and partial shots hit on ages 9 and 11.
04:CE5A   8   8   JSL $08C673       ; Advance the current sequence.
04:CE5E   8   8   LDA $37
04:CE60   8   8   DEC A
04:CE61   8   8   STA $37           ; Store the remaining lifetime.
04:CE63   8   8   BEQ $04:CE75      ; Zero retires immediately. Under a camera following horizontal movement, the final four-pixel step precedes cleanup on age 97.
04:CE65   8   8   CMP #$10
04:CE67   8   8   BCS $04:CE70      ; At least 16 calls remaining uses the normal finish.
04:CE69   8   8   LDA $09CC
04:CE6C   8   8   BIT #$01
04:CE6E   8   8   BNE $04:CE74      ; For remaining counts 1 through 15, odd global ticks skip the finish call. Early and even late submissions increment $EC and set +$0E=$81. The skipped ages leave $EC=0 and +$0E=1 in the isolated projectile scan.
04:CE70   8   8   JML $00D859       ; Enter the common finish routine.
```

### 04:CE74

Skip the finish routine on alternate late ticks.

```asm
; Source    M   X   Instruction       Interpretation
04:CE74   8   8   RTL               ; The movement and decrement already happened.
```

### 04:CE75

Release the beam.

```asm
; Source    M   X   Instruction       Interpretation
04:CE75   8   8   JML $00DB67       ; Tail-call common projectile cleanup.
```

### 07:AE25

Dispatch the body lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
07:AE25   8   8   LDX $01           ; Read the even lifecycle offset from the current body slot.
07:AE27   8   8   JMP ($AE2A,X)     ; Select initialization, active update or retirement through three bank-local words.
```

### 07:AE30

Prepare the body and remember its origin.

```asm
; Source    M   X   Instruction       Interpretation
07:AE30   8   8   JSL $00DA22       ; The common initializer selects lifecycle 2 and clears both velocity words.
07:AE34   8   8   LDA #$02
07:AE36   8   8   STA $12           ; Set mode byte 2.
07:AE38   8   8   LDA $11
07:AE3A   8   8   STA $39           ; Save the initial flags.
07:AE3C   8   8   LDA #$08
07:AE3E   8   8   STA $27           ; Set eight hit points.
07:AE40   8   8   LDA #$FF
07:AE42   8   8   STA $26           ; Initialize +$26 to $FF.
07:AE44   8   8   LDA #$00
07:AE46   8   8   JSL $08C690       ; Select the idle sequence.
07:AE4A   8   8   STZ $3E           ; Clear the outstanding seeker count.
07:AE4C   8   8   STZ $3C           ; Clear charge.
07:AE4E   8   8   STZ $1A           ; Clear the rider direction latch.
07:AE50   8   8   LDA #$AE
07:AE52   8   8   STA $1E           ; Seed the debris subtype base with $AE.
07:AE54   8   8   REP #$20
07:AE56  16   8   LDA #$C525
07:AE59  16   8   STA $20           ; Store the collision record offset at DB:$C525.
07:AE5B  16   8   STZ $35           ; Clear the charging effect link.
07:AE5D  16   8   STZ $33           ; Clear the stem link.
07:AE5F  16   8   LDA $08
07:AE61  16   8   STA $37           ; Remember the integer base Y.
07:AE63  16   8   SEP #$20
07:AE65   8   8   RTL
```

### 07:AE66

Retire outside the padded camera bounds before running any live state.

```asm
; Source    M   X   Instruction       Interpretation
07:AE66   8   8   SEP #$20
07:AE68   8   8   JSL $00D813       ; The bounds helper tests X relative to camera plus 64 against 384, then Y plus 64 against 352.
07:AE6C   8   8   BCC $07:AE77      ; Carry clear permits the active update.
07:AE6E   8   8   LDA #$04
07:AE70   8   8   STA $01           ; Select lifecycle 4.
07:AE72   8   8   LDA #$08
07:AE74   8   8   STA $02           ; Select immediate cleanup offset 8, bypassing the debris and descent states. The live charge keeps eight HP on rejection. The next visit still submits the row-three request.
07:AE76   8   8   RTL
```

### 07:AE77

Run the current state before advancing its sequence.

```asm
; Source    M   X   Instruction       Interpretation
07:AE77   8   8   LDA $39
07:AE79   8   8   TSB $11           ; Merge the saved bits into the body flags.
07:AE7B   8   8   LDX $02
07:AE7D   8   8   JSR ($AEA3,X)     ; Use the current even offset into six live states.
07:AE80   8   8   JSL $08D79A       ; Read the shared result. The stem and charge paths can return with X16. The service forces X16 at $08:D79A and returns byte indexes on its zero-result path. Later on that same visit the body at (904,888) reaches $08:DAD4 with the same weapon, X=$10D8 and Y=$0139. The row-three byte $06:F4DD again yields 1. The surviving body replaces selector 6 with 8 and closes the gate at +$30.
07:AE84   8   8   BEQ $07:AE8C      ; Zero preserves the flags.
07:AE86   8   8   BMI $07:AE94      ; A negative result selects the destruction path.
07:AE88   8   8   LDA #$0E
07:AE8A   8   8   TRB $11           ; Otherwise clear bits 1 through 3.
07:AE8C   8   8   JSL $08C673       ; Advance after the state has read the old marker.
07:AE90   8   8   JML $00D859       ; Tail-call the common finish routine.
```

### 07:AE94

Start destruction after the negative result.

```asm
; Source    M   X   Instruction       Interpretation
07:AE94   8   8   LDA #$04
07:AE96   8   8   STA $01           ; Select lifecycle 4. The same attack's return deals the last point at age 37. The tip is at X=890 during the read, then the row-seven request precedes payment and movement to 896.
07:AE98   8   8   LDA $0B
07:AE9A   8   8   BEQ $07:AEA0      ; Placement zero keeps the original subtype base.
07:AE9C   8   8   LDA #$AF
07:AE9E   8   8   STA $1E           ; Other placements use $AF.
07:AEA0   8   8   STZ $02           ; Start at retirement state zero. Byte store. A fatal charged buster at visit 154 leaves +$02/03=$0200 for one visit and +$27=$80. The next retirement selector reads only the low byte.
07:AEA2   8   8   RTL
```

### 07:AEAF

Acquire the mandatory stem before activation.

```asm
; Source    M   X   Instruction       Interpretation
07:AEAF   8   8   SEP #$20
07:AEB1   8   8   REP #$10          ; Use a word slot index.
07:AEB3   8  16   JSL $00DA97       ; Search the 40-slot effect pool.
07:AEB7   8  16   BEQ $07:AEBC      ; Z set gives the free slot in X. On failure return without advancing the state. Weather occupies $1818. The first successful request receives $1838 and later the charge uses $1858. The small-object pass consumes subtypes $09 and $0A at $03:EACB, clearing +$0B in each record. $00:DA97 tests 40 words at $1818 + 32n. Failure returns X=$1D18, A.low=1, Z=0 with M8/X16. Each body without a stem retries from the start on the next visit.
07:AEB9   8  16   SEP #$10          ; Narrow the index on failure.
07:AEBB   8   8   RTS
```

### 07:AEBC

Initialize the stem and activate dormant logic.

```asm
; Source    M   X   Instruction       Interpretation
07:AEBC   8  16   REP #$20
07:AEBE  16  16   STX $33           ; Save the exact low-RAM slot base.
07:AEC0  16  16   LDA $05
07:AEC2  16  16   STA $0005,X       ; Copy body X.
07:AEC5  16  16   LDA $08
07:AEC7  16  16   CLC
07:AEC8  16  16   ADC #$0020        ; Place the stem 32 pixels below the body.
07:AECB  16  16   STA $0008,X       ; Store integer Y.
07:AECE  16  16   SEP #$20
07:AED0   8  16   INC $0000,X       ; Activate the selected slot.
07:AED3   8  16   LDA #$10
07:AED5   8  16   STA $000A,X       ; Effect type $10.
07:AED8   8  16   LDA #$09
07:AEDA   8  16   STA $000B,X       ; Stem subtype $09.
07:AEDD   8  16   STZ $0001,X       ; Clear its lifecycle byte.
07:AEE0   8  16   LDA #$0C
07:AEE2   8  16   STA $0002,X       ; Set both nested bytes to $0C.
07:AEE5   8  16   STA $0003,X       ; Second nested byte.
07:AEE8   8  16   LDA $11
07:AEEA   8  16   AND #$F1
07:AEEC   8  16   STA $0011,X       ; Copy the masked flags.
07:AEEF   8  16   LDA #$02
07:AEF1   8  16   STA $02           ; Select dormant, wake and rise group.
07:AEF3   8  16   STZ $03           ; Start at nested offset zero.
07:AEF5   8  16   RTS
```

### 07:AEF6

Select dormant, waking or rising.

```asm
; Source    M   X   Instruction       Interpretation
07:AEF6   8   8   LDX $03
07:AEF8   8   8   JMP ($AEFB,X)     ; Jump through three bank-local words.
```

### 07:AF01

Test illumination before player distance.

```asm
; Source    M   X   Instruction       Interpretation
07:AF01   8   8   JSR $B3C2         ; The placement selects a threshold of 2 or 3.
07:AF04   8   8   BCC $07:AF07      ; Only carry clear advances to the distance check.
07:AF06   8   8   RTS
```

### 07:AF07

Test absolute horizontal distance in integer pixels.

```asm
; Source    M   X   Instruction       Interpretation
07:AF07   8   8   REP #$20
07:AF09  16   8   LDA $09DD
07:AF0C  16   8   SEC
07:AF0D  16   8   SBC $05           ; Subtract body X from player X.
07:AF0F  16   8   BPL $07:AF15      ; Keep nonnegative differences. Complement and increment negative ones.
07:AF11  16   8   EOR #$FFFF
07:AF14  16   8   INC A
07:AF15  16   8   CMP #$0080        ; Compare magnitude with 128.
07:AF18  16   8   SEP #$20
07:AF1A   8   8   BCC $07:AF1F      ; Exactly 128 remains dormant. All seven stage 02 records pass ±127 and stay dormant at ±128 in the horizontal sweep with light zero. Equal X faces right at light 1.
07:AF1C   8   8   SEP #$20
07:AF1E   8   8   RTS
```

### 07:AF1F

Start the wake sequence.

```asm
; Source    M   X   Instruction       Interpretation
07:AF1F   8   8   JSR $B398         ; Latch facing, including right on equal X.
07:AF22   8   8   LDA #$01
07:AF24   8   8   JSL $08C690       ; Select sequence one.
07:AF28   8   8   LDA #$02
07:AF2A   8   8   STA $03           ; Wait for the end marker.
07:AF2C   8   8   RTS
```

### 07:AF2D

Gate rise on the current marker.

```asm
; Source    M   X   Instruction       Interpretation
07:AF2D   8   8   LDA $0F
07:AF2F   8   8   BMI $07:AF32      ; Bit 7 starts the next phase.
07:AF31   8   8   RTS
```

### 07:AF32

Arm exactly 64 upward steps.

```asm
; Source    M   X   Instruction       Interpretation
07:AF32   8   8   REP #$20
07:AF34  16   8   LDA #$0100
07:AF37  16   8   STA $1C           ; Positive $0100 moves upward by one pixel.
07:AF39  16   8   SEP #$20
07:AF3B   8   8   LDA #$40
07:AF3D   8   8   STA $3B           ; Count 64 movement calls.
07:AF3F   8   8   LDA #$04
07:AF41   8   8   STA $03           ; Select rising without moving on this call.
07:AF43   8   8   RTS
```

### 07:AF44

Process contact, rise, synchronize links and carry the rider.

```asm
; Source    M   X   Instruction       Interpretation
07:AF44   8   8   JSR $B3AE         ; Probe contact before moving. With X at (1312,888 + 33/256), contact first succeeds on visit 53. The pre-move body Y is 917. This step carries X upward once, reaching 887 + 33/256.
07:AF47   8   8   JSL $00DA02       ; Subtract signed velocity from Y.
07:AF4B   8   8   JSR $B357         ; Update linked positions.
07:AF4E   8   8   DEC $3B           ; Count this step.
07:AF50   8   8   BEQ $07:AF55      ; Zero selects the opening sequence.
07:AF52   8   8   JMP $B3B7         ; Transfer the body displacement to an attached player.
```

### 07:AF55

Complete rise and open.

```asm
; Source    M   X   Instruction       Interpretation
07:AF55   8   8   LDA #$02
07:AF57   8   8   JSL $08C690       ; Select sequence two.
07:AF5B   8   8   LDA #$04
07:AF5D   8   8   STA $02           ; Enter opening and charging.
07:AF5F   8   8   STZ $03           ; Clear nested phase.
07:AF61   8   8   JMP $B3B7         ; The last upward step also carries the rider.
```

### 07:AF64

Wrap opening and charging with rider checks.

```asm
; Source    M   X   Instruction       Interpretation
07:AF64   8   8   JSR $B3AE         ; Establish current contact.
07:AF67   8   8   LDX $03
07:AF69   8   8   JSR ($AF6F,X)     ; Select opening or charging.
07:AF6C   8   8   JMP $B3B7         ; Apply rider displacement after either branch.
```

### 07:AF73

Abort opening if light was lost.

```asm
; Source    M   X   Instruction       Interpretation
07:AF73   8   8   SEP #$20
07:AF75   8   8   JSR $B3C2         ; Test the current light.
07:AF78   8   8   BCC $07:AF81      ; Pass to the end-marker check when bright enough.
07:AF7A   8   8   LDA #$0A
07:AF7C   8   8   STA $02           ; Otherwise request phase $0A.
07:AF7E   8   8   STZ $03           ; Start its cleanup state.
07:AF80   8   8   RTS
```

### 07:AF81

Wait for an opening marker.

```asm
; Source    M   X   Instruction       Interpretation
07:AF81   8   8   LDA $0F
07:AF83   8   8   BMI $07:AF86      ; Only bit 7 permits sampling the attack parameters.
07:AF85   8   8   RTS
```

### 07:AF86

Latch light and facing before requesting the charge effect.

```asm
; Source    M   X   Instruction       Interpretation
07:AF86   8   8   LDA $1F53
07:AF89   8   8   STA $1F           ; Remember the current light as attack strength. On visit 142 the scene already holds 1. D=$0D18 saves that strength for both placements, independent of the later write of 2. Every retry samples strength and then facing. In the delayed control the second actor changes +$1F from 0 to 1 and sets +$11 bit 6 on 185 while allocation still fails.
07:AF8B   8   8   JSR $B398         ; Sample facing again.
07:AF8E   8   8   REP #$10
07:AF90   8  16   JSL $00DA97       ; Request a second small slot.
07:AF94   8  16   BEQ $07:AF99      ; Failure leaves this phase unchanged, allowing resampling on a later eligible call. After placing stems at $1CB8 and $1CD8, $0D18 takes $1CF8 on 142 with Z=1. $0D58 sees Z=0 for 43 consecutive visits.
07:AF96   8  16   SEP #$10
07:AF98   8   8   RTS
```

### 07:AF99

Initialize the charging effect at the body origin.

```asm
; Source    M   X   Instruction       Interpretation
07:AF99   8  16   STX $35           ; Save its slot base independently of the stem.
07:AF9B   8  16   INC $0000,X       ; Activate it.
07:AF9E   8  16   LDA #$10
07:AFA0   8  16   STA $000A,X       ; Set type $10.
07:AFA3   8  16   LDA #$0A
07:AFA5   8  16   STA $000B,X       ; Use subtype $0A.
07:AFA8   8  16   LDA $11
07:AFAA   8  16   AND #$F1
07:AFAC   8  16   STA $0011,X       ; Copy masked flags.
07:AFAF   8  16   STZ $0001,X       ; Clear lifecycle.
07:AFB2   8  16   STZ $0003,X       ; This zero is overwritten below.
07:AFB5   8  16   LDA #$0C
07:AFB7   8  16   STA $0002,X       ; Set the two nested state bytes.
07:AFBA   8  16   STA $0003,X       ; The final value here is $0C.
07:AFBD   8  16   REP #$20
07:AFBF  16  16   LDA $05
07:AFC1  16  16   STA $0005,X       ; Copy integer X.
07:AFC4  16  16   LDA $08
07:AFC6  16  16   STA $0008,X       ; Copy integer Y.
07:AFC9  16  16   SEP #$30          ; Restore byte widths.
07:AFCB   8   8   STZ $3C           ; Start a fresh charge.
07:AFCD   8   8   LDA #$03
07:AFCF   8   8   JSL $08C690       ; Select sequence three.
07:AFD3   8   8   LDA #$02
07:AFD5   8   8   STA $03           ; Select charging.
07:AFD7   8   8   RTS
```

### 07:AFD8

Check the light threshold again while charging.

```asm
; Source    M   X   Instruction       Interpretation
07:AFD8   8   8   SEP #$20
07:AFDA   8   8   REP #$10          ; Widen the index registers.
07:AFDC   8  16   JSR $B3C2         ; The light test only reads the low byte.
07:AFDF   8  16   BCC $07:AFE8      ; If bright enough, advance the accumulator. On visit 203, live light 2 passes only the nonzero placement gate. The beam instead keeps charge 180, enters retraction and clears its charge link on 204.
07:AFE1   8  16   LDA #$0A
07:AFE3   8  16   STA $02           ; Otherwise select retraction.
07:AFE5   8  16   STZ $03           ; Clear its nested phase.
07:AFE7   8  16   RTS
```

### 07:AFE8

Accumulate charge or enter tracking.

```asm
; Source    M   X   Instruction       Interpretation
07:AFE8   8  16   LDA $09CC
07:AFEB   8  16   AND #$01
07:AFED   8  16   BEQ $07:AFF3      ; Even global ticks skip the flag change.
07:AFEF   8  16   LDA #$0E
07:AFF1   8  16   TRB $11           ; Clear bits 1 through 3 on odd ticks.
07:AFF3   8  16   LDX $1F53         ; X is 16-bit here. The index spans $1F53 and $1F54.
07:AFF6   8  16   LDA $3C
07:AFF8   8  16   CLC
07:AFF9   8  16   ADC $C533,X       ; Add the current rate from DB:$C533,X to the byte accumulator. The first 60 additions of 3 on visits 143..202 finish before $07:FC1E publishes 2. With the seeker placement, 76 more additions of 1 complete the charge on 278. M8/X16, DBR=$06. The final ADC has C=1 and stores zero before branching.
07:AFFC   8  16   STA $3C           ; Store the wrapped result.
07:AFFE   8  16   BCS $07:B003      ; Carry skips movement and releases the effect.
07:B000   8  16   JMP $B2D2         ; The no-carry path tracks with current contact.
```

### 07:B003

Release the charge slot before choosing a weapon.

```asm
; Source    M   X   Instruction       Interpretation
07:B003   8  16   REP #$20
07:B005  16  16   LDX $35           ; Read the retained charge slot pointer.
07:B007  16  16   STZ $0000,X       ; Clear active and lifecycle bytes. On visit 185 charge wraps from 252 to 2. The two zeroed words and cleared +$35 make the same effect slot available to the second actor before the small-object pass.
07:B00A  16  16   STZ $0002,X       ; Clear the two nested bytes.
07:B00D  16  16   STZ $35           ; Drop the pointer. On visit 278 +$35 and the header at $1858 become zero, while the stem remains active. No tracking on this visit.
07:B00F  16  16   SEP #$20
07:B011   8  16   LDA $0B
07:B013   8  16   BNE $07:B01C      ; Nonzero placement branches to the seeker group.
07:B015   8  16   LDA #$06
07:B017   8  16   STA $02           ; Zero selects the beam group.
07:B019   8  16   STZ $03           ; Start its alignment state.
07:B01B   8  16   RTS
```

### 07:B01C

Select the seeker branch.

```asm
; Source    M   X   Instruction       Interpretation
07:B01C   8  16   LDA #$08
07:B01E   8  16   STA $02           ; Select phase 8.
07:B020   8  16   STZ $03           ; Reset its nested state.
07:B022   8  16   RTS
```

### 07:B023

Dispatch beam substates.

```asm
; Source    M   X   Instruction       Interpretation
07:B023   8   8   JSR $B3AE         ; Probe the rider.
07:B026   8   8   LDX $03
07:B028   8   8   JSR ($B02E,X)     ; Select beam alignment, fire or recovery.
07:B02B   8   8   JMP $B3B7         ; Apply any carried displacement.
```

### 07:B034

Require sufficient elevation.

```asm
; Source    M   X   Instruction       Interpretation
07:B034   8   8   REP #$20
07:B036  16   8   LDA $37
07:B038  16   8   SEC
07:B039  16   8   SBC #$0010        ; Compute base Y minus 16.
07:B03C  16   8   CMP $08
07:B03E  16   8   SEP #$20
07:B040   8   8   BCS $07:B045      ; Body Y at or above this height permits firing.
07:B042   8   8   JMP $B2D2         ; Otherwise continue tracking. A lower target delays the second beam. Tracking runs on 285..308. It first reaches integer base−16 on 308 and accepts the height on 309.
```

### 07:B045

Prepare the beam.

```asm
; Source    M   X   Instruction       Interpretation
07:B045   8   8   LDA #$05
07:B047   8   8   JSL $08C690       ; Select sequence five.
07:B04B   8   8   LDA #$02
07:B04D   8   8   STA $03           ; Wait for its low-bit marker.
07:B04F   8   8   RTS
```

### 07:B050

Wait for the beam launch flag.

```asm
; Source    M   X   Instruction       Interpretation
07:B050   8   8   LDA $0F
07:B052   8   8   AND #$7F          ; Ignore end bit 7.
07:B054   8   8   BNE $07:B057      ; Nonzero low bits permit exactly one attempt.
07:B056   8   8   RTS
```

### 07:B057

Reserve a projectile and prepare the left beam.

```asm
; Source    M   X   Instruction       Interpretation
07:B057   8   8   REP #$10
07:B059   8  16   JSL $00DB1C       ; Search the eight-slot projectile pool.
07:B05D   8  16   BNE $07:B0BA      ; Exhaustion still consumes the marker. $00:DB1C searches eight words at $1318 + 64n. With zero vacancies X=$1518, A.low=1, Z=0 and M8/X16. The recovery phase still starts on 206.
07:B05F   8  16   LDA #$01
07:B061   8  16   STA $0000,X       ; Activate the allocated slot.
07:B064   8  16   LDA #$07
07:B066   8  16   STA $000A,X       ; Projectile ID $07.
07:B069   8  16   LDA $1F
07:B06B   8  16   ASL A
07:B06C   8  16   STA $000B,X       ; Twice the saved strength indexes the beam records.
07:B06F   8  16   LDA $11
07:B071   8  16   STA $0011,X       ; Copy body flags.
07:B074   8  16   LDA $18
07:B076   8  16   STA $0018,X       ; Copy the second body attribute.
07:B079   8  16   REP #$20
07:B07B  16  16   LDA $11
07:B07D  16  16   BIT #$0040
07:B080  16  16   BNE $07:B08A      ; Facing bit 6 selects the positive offset.
07:B082  16  16   LDA $05
07:B084  16  16   SEC
07:B085  16  16   SBC #$0008        ; Subtract eight pixels for left.
07:B088  16  16   BRA $07:B090      ; Merge the two origins.
```

### 07:B08A

Complete beam placement and velocity.

```asm
; Source    M   X   Instruction       Interpretation
07:B08A  16  16   LDA $05
07:B08C  16  16   CLC
07:B08D  16  16   ADC #$0008        ; Add eight pixels for right.
07:B090  16  16   STA $0005,X       ; Write integer X.
07:B093  16  16   LDA $08
07:B095  16  16   SEC
07:B096  16  16   SBC #$0005
07:B099  16  16   STA $0008,X       ; Write body Y minus five.
07:B09C  16  16   STZ $001C,X       ; Zero vertical motion.
07:B09F  16  16   LDA #$FC00
07:B0A2  16  16   STA $001A,X       ; Default to -4 pixels per call.
07:B0A5  16  16   LDA $11
07:B0A7  16  16   BIT #$0040
07:B0AA  16  16   BEQ $07:B0B2      ; Keep the negative velocity when facing left.
07:B0AC  16  16   LDA #$0400
07:B0AF  16  16   STA $001A,X       ; Otherwise write +4.
07:B0B2  16  16   SEP #$30          ; Restore byte widths. The beam at marker $29:DB24 takes $1358 at (1024,835), velocity ($FC00,0), under unrestricted occupancy.
07:B0B4   8   8   LDA #$5E
07:B0B6   8   8   JSL $00851E       ; Only a successful launch submits the command.
```

### 07:B0BA

Consume the beam attempt on success or failure.

```asm
; Source    M   X   Instruction       Interpretation
07:B0BA   8  16   SEP #$10          ; Failure arrives with X16, success with X8. SEP normalizes both. The normal launch comes here with X8. Reservation failure comes with X16 and skips the command.
07:B0BC   8   8   LDA #$04
07:B0BE   8   8   STA $03           ; Select recovery.
07:B0C0   8   8   RTS
```

### 07:B0C1

Wait for recovery.

```asm
; Source    M   X   Instruction       Interpretation
07:B0C1   8   8   LDA $0F
07:B0C3   8   8   BMI $07:B0C6      ; The end flag permits another attack cycle.
07:B0C5   8   8   RTS
```

### 07:B0C6

Return to opening after a beam.

```asm
; Source    M   X   Instruction       Interpretation
07:B0C6   8   8   STZ $3C           ; Clear the charge.
07:B0C8   8   8   LDA #$04
07:B0CA   8   8   STA $02           ; Reenter phase four.
07:B0CC   8   8   STZ $03           ; Reset the nested state.
07:B0CE   8   8   RTS
```

### 07:B0CF

Dispatch seeker substates.

```asm
; Source    M   X   Instruction       Interpretation
07:B0CF   8   8   JSR $B3AE         ; Probe the rider.
07:B0D2   8   8   LDX $03
07:B0D4   8   8   JSR ($B0DA,X)     ; Select among five bank-local functions.
07:B0D7   8   8   JMP $B3B7         ; Apply the displacement.
```

### 07:B0E4

Gate a seeker burst by height.

```asm
; Source    M   X   Instruction       Interpretation
07:B0E4   8   8   REP #$20
07:B0E6  16   8   LDA $37
07:B0E8  16   8   SEC
07:B0E9  16   8   SBC #$0010        ; Use the same base minus 16 as the beam.
07:B0EC  16   8   CMP $08
07:B0EE  16   8   SEP #$20
07:B0F0   8   8   BCS $07:B0F5      ; Pass at equality.
07:B0F2   8   8   JMP $B2D2         ; Continue tracking below that height. With latched strength 0 and live light 2, this branch runs on 399..432. The gate accepts base−16 plus 128/256 on 433.
```

### 07:B0F5

Load the burst budget from the saved light.

```asm
; Source    M   X   Instruction       Interpretation
07:B0F5   8   8   LDA #$06
07:B0F7   8   8   JSL $08C690       ; Select sequence six.
07:B0FB   8   8   LDX $1F           ; Use the byte latched on opening, not the current rate index.
07:B0FD   8   8   LDA $C52F,X       ; Read 3, 2 or 1 at DB:$C52F plus strength.
07:B100   8   8   STA $3B           ; Remember attempts remaining. On 279 X=1 selects $06:C530 with M8/X8. Live light 2 has no effect on the two-shot budget.
07:B102   8   8   LDA #$02
07:B104   8   8   STA $03           ; Wait for the opening marker.
07:B106   8   8   RTS
```

### 07:B107

Wait for burst opening.

```asm
; Source    M   X   Instruction       Interpretation
07:B107   8   8   LDA $0F
07:B109   8   8   BMI $07:B10C      ; Bit 7 permits the launch sequence.
07:B10B   8   8   RTS
```

### 07:B10C

Arm the burst.

```asm
; Source    M   X   Instruction       Interpretation
07:B10C   8   8   LDA #$0A
07:B10E   8   8   JSL $08C690       ; Select sequence $0A.
07:B112   8   8   LDA #$04
07:B114   8   8   STA $03           ; Enter the launch check.
07:B116   8   8   RTS
```

### 07:B117

Check the seeker cap before the launch flag.

```asm
; Source    M   X   Instruction       Interpretation
07:B117   8   8   LDA $3E           ; The switched route reaches frame 16 with a launch marker on 304 and 324. It requests command $13 on 305 and 325 after successful reservations.
07:B119   8   8   CMP #$05
07:B11B   8   8   BCS $07:B18A      ; At least five outstanding seekers ends the burst even without a marker. The held-flight control reaches +$3E=5 by visit 376. Even after retiring the first beam explicitly, this gate bypasses the free slot on visit 378.
07:B11D   8   8   LDA $0F
07:B11F   8   8   AND #$7F
07:B121   8   8   BNE $07:B124      ; Otherwise require nonzero low marker bits.
07:B123   8   8   RTS
```

### 07:B124

Launch a seeker and install the body back-reference.

```asm
; Source    M   X   Instruction       Interpretation
07:B124   8   8   REP #$10
07:B126   8  16   JSL $00DB1C       ; Request the same projectile pool as the beam.
07:B12A   8  16   BNE $07:B18A      ; Failure takes the short-burst path. Zero or one free projectile slot fails the first seeker request on 212. Two slots fail on 232, three on 252 and four fit the entire volley and the earlier beam.
07:B12C   8  16   LDA #$01
07:B12E   8  16   STA $0000,X       ; Activate the slot.
07:B131   8  16   LDA #$08
07:B133   8  16   STA $000A,X       ; Projectile ID $08.
07:B136   8  16   STA $000B,X       ; Default subtype $08 selects left.
07:B139   8  16   LDA $11
07:B13B   8  16   BIT #$40
07:B13D   8  16   BEQ $07:B144      ; Keep this subtype when facing left.
07:B13F   8  16   LDA #$FF
07:B141   8  16   STA $000B,X       ; Negative subtype $FF selects right.
07:B144   8  16   REP #$20
07:B146  16  16   TDC               ; Read the current direct page as a word.
07:B147  16  16   STA $0037,X       ; Store the body slot base at seeker +$37. The three unrestricted shots store $0D18 in $1398+$37, $13D8+$37 and $1418+$37. All three start at (916,883), +$0A..0B=$FF08 and +$1A=$0400.
07:B14A  16  16   STZ $001C,X       ; Clear vertical motion.
07:B14D  16  16   LDA #$FC00
07:B150  16  16   STA $001A,X       ; Default to -4 pixels per call.
07:B153  16  16   LDA $05
07:B155  16  16   SEC
07:B156  16  16   SBC #$000C
07:B159  16  16   STA $0005,X       ; Default X is body X minus 12.
07:B15C  16  16   LDA $08
07:B15E  16  16   SEC
07:B15F  16  16   SBC #$0005
07:B162  16  16   STA $0008,X       ; Y is body Y minus five.
07:B165  16  16   LDA $11
07:B167  16  16   BIT #$0040
07:B16A  16  16   BEQ $07:B17B      ; Keep left defaults when bit 6 is clear.
07:B16C  16  16   LDA $05
07:B16E  16  16   CLC
07:B16F  16  16   ADC #$000C
07:B172  16  16   STA $0005,X       ; Right-facing X is body X plus 12.
07:B175  16  16   LDA #$0400
07:B178  16  16   STA $001A,X       ; Rightward launch velocity is +4.
07:B17B  16  16   SEP #$30
07:B17D   8   8   LDA #$13
07:B17F   8   8   JSL $00851E       ; Issue the successful launch command.
07:B183   8   8   INC $3E           ; Increment the body count only on success.
07:B185   8   8   LDA #$06
07:B187   8   8   STA $03           ; Select the interval state.
07:B189   8   8   RTS
```

### 07:B18A

Consume the burst after a rejected attempt.

```asm
; Source    M   X   Instruction       Interpretation
07:B18A   8   8   SEP #$30          ; Normalize both widths for cap or allocator failure. The actor cap comes here with X8, allocation failure with X16. Neither path issues the seeker command or increments +$3E.
07:B18C   8   8   LDA #$01
07:B18E   8   8   STA $3B           ; Force one remaining attempt.
07:B190   8   8   LDA #$06
07:B192   8   8   STA $03           ; The next interval marker will therefore close the burst.
07:B194   8   8   RTS
```

### 07:B195

Wait for the interval marker.

```asm
; Source    M   X   Instruction       Interpretation
07:B195   8   8   LDA $0F
07:B197   8   8   BMI $07:B19A      ; Bit 7 permits decrementing the burst budget.
07:B199   8   8   RTS               ; With shots held, the next capped cycle waits on visits 474..482 before the negative marker. The previous failure at a launch marker closed on the next visit.
```

### 07:B19A

Advance to the next shot if needed.

```asm
; Source    M   X   Instruction       Interpretation
07:B19A   8   8   DEC $3B           ; Decrement after the interval.
07:B19C   8   8   BEQ $07:B1A3      ; Zero closes the sequence.
07:B19E   8   8   LDA #$04
07:B1A0   8   8   STA $03           ; Otherwise return to the launch check.
07:B1A2   8   8   RTS
```

### 07:B1A3

Close the burst.

```asm
; Source    M   X   Instruction       Interpretation
07:B1A3   8   8   LDA #$24
07:B1A5   8   8   JSL $08C690       ; Select sequence $24.
07:B1A9   8   8   LDA #$08
07:B1AB   8   8   STA $03           ; Wait for the last marker.
07:B1AD   8   8   RTS
```

### 07:B1AE

Check the closing marker.

```asm
; Source    M   X   Instruction       Interpretation
07:B1AE   8   8   LDA $0F
07:B1B0   8   8   BMI $07:B1B3      ; Bit 7 restarts the attack cycle.
07:B1B2   8   8   RTS
```

### 07:B1B3

Return to opening after seekers.

```asm
; Source    M   X   Instruction       Interpretation
07:B1B3   8   8   STZ $3C           ; Reset charge.
07:B1B5   8   8   LDA #$04
07:B1B7   8   8   STA $02           ; Choose phase four.
07:B1B9   8   8   STZ $03           ; Clear its nested state.
07:B1BB   8   8   RTS
```

### 07:B1BC

Dispatch retraction.

```asm
; Source    M   X   Instruction       Interpretation
07:B1BC   8   8   JSR $B3AE         ; Probe contact.
07:B1BF   8   8   LDX $03
07:B1C1   8   8   JSR ($B1C7,X)     ; Call cleanup, end-marker wait or lowering.
07:B1C4   8   8   JMP $B3B7         ; Apply the final body delta.
```

### 07:B1CD

Retire any remaining charge effect and start closing.

```asm
; Source    M   X   Instruction       Interpretation
07:B1CD   8   8   REP #$30
07:B1CF  16  16   LDX $35
07:B1D1  16  16   BEQ $07:B1DB      ; Skip the effect writes if the link is zero.
07:B1D3  16  16   STZ $0000,X       ; Clear the first slot word.
07:B1D6  16  16   STZ $0002,X       ; Clear the second slot word.
07:B1D9  16  16   STZ $35           ; Forget the link.
07:B1DB  16  16   SEP #$30
07:B1DD   8   8   LDA #$04
07:B1DF   8   8   JSL $08C690       ; Select sequence four.
07:B1E3   8   8   LDA #$02
07:B1E5   8   8   STA $03           ; Wait for the end marker.
07:B1E7   8   8   RTS
```

### 07:B1E8

Wait for closing.

```asm
; Source    M   X   Instruction       Interpretation
07:B1E8   8   8   LDA $0F
07:B1EA   8   8   BMI $07:B1ED      ; Bit 7 permits descent.
07:B1EC   8   8   RTS
```

### 07:B1ED

Start lowering.

```asm
; Source    M   X   Instruction       Interpretation
07:B1ED   8   8   REP #$20
07:B1EF  16   8   LDA #$FF00
07:B1F2  16   8   STA $1C           ; Set downward speed to one pixel per call.
07:B1F4  16   8   STZ $1A           ; Clear both bytes including the rider direction latch.
07:B1F6  16   8   SEP #$20
07:B1F8   8   8   LDA #$04
07:B1FA   8   8   STA $03           ; Select descent.
07:B1FC   8   8   RTS
```

### 07:B1FD

Check base height before descending.

```asm
; Source    M   X   Instruction       Interpretation
07:B1FD   8   8   REP #$20          ; After a cancelled beam the body descends one pixel per visit on 275..338 and returns to dormancy on 339.
07:B1FF  16   8   LDA $08
07:B201  16   8   CMP $37
07:B203  16   8   SEP #$20
07:B205   8   8   BCS $07:B20F      ; At or below the base, stop without another movement.
07:B207   8   8   JSL $00DA02       ; Subtract the negative signed speed.
07:B20B   8   8   JSR $B357         ; Update linked positions.
07:B20E   8   8   RTS
```

### 07:B20F

Enter dormancy without replacing the stem.

```asm
; Source    M   X   Instruction       Interpretation
07:B20F   8   8   LDA #$02
07:B211   8   8   STA $02           ; Return to phase two.
07:B213   8   8   STZ $03           ; Clear nested phase.
07:B215   8   8   RTS
```

### 07:B216

Dispatch retirement.

```asm
; Source    M   X   Instruction       Interpretation
07:B216   8   8   LDX $02
07:B218   8   8   JMP ($B21B,X)     ; Five words indexed by the even retirement offset. The final two alias cleanup.
```

### 07:B225

Convert the stem and invalidate the charging slot on death.

```asm
; Source    M   X   Instruction       Interpretation
07:B225   8   8   SEP #$20
07:B227   8   8   REP #$10
07:B229   8  16   LDX $33           ; Load the saved stem slot without testing for zero. With all 40 slots reserved before admission the stem remains zero. The fatal buster control writes $1D to $06:000B.
07:B22B   8  16   LDA #$1D
07:B22D   8  16   STA $000B,X       ; Write $1D to the stem's +$0B command byte. The initial $09 set at $07:AEDA was consumed during setup. The late action $0C reads $1D at $03:EB98, selects the sequence and clears the byte at $03:EBA2.
07:B230   8  16   REP #$20
07:B232  16  16   LDX $35
07:B234  16  16   BEQ $07:B23C      ; Skip charge invalidation if no link exists.
07:B236  16  16   STZ $0000,X       ; Clear the first word of the charge slot.
07:B239  16  16   STZ $0002,X       ; Clear the second word, leaving the parent link intact. Visit 155 clears $1838..183B. Parent +$35 still reads $1838.
07:B23C  16  16   LDA #$0004
07:B23F  16  16   STA $3B           ; Store 4 across +$3B and +$3C.
07:B241  16  16   LDA #$0002
07:B244  16  16   STA $02           ; Select retirement offset 2 and clear the nested byte in one word store.
07:B246  16  16   RTL
```

### 07:B247

Attempt five debris slots on one retirement call.

```asm
; Source    M   X   Instruction       Interpretation
07:B247   8   8   SEP #$20
07:B249   8   8   REP #$10
07:B24B   8  16   JSL $00DA97       ; Search the small pool anew. A just-freed charge slot is a candidate even though +$35 still references it. On 156 the first success claims $1838, which carries ID $2B in the subsequent small-object pass.
07:B24F   8  16   BNE $07:B280      ; Failure skips initialization but still spends this attempt.
07:B251   8  16   INC $0000,X       ; Activate the allocated slot.
07:B254   8  16   LDA #$2B
07:B256   8  16   STA $000A,X       ; Effect type $2B.
07:B259   8  16   XBA
07:B25A   8  16   LDA #$00
07:B25C   8  16   XBA
07:B25D   8  16   LDA $3B
07:B25F   8  16   CLC
07:B260   8  16   ADC $1E           ; Add countdown 4 through 0 to the saved subtype base.
07:B262   8  16   STA $000B,X       ; The resulting byte ranges from $B2 down to $AE for a beam body or $B3 down to $AF for a burst body.
07:B265   8  16   LDA $18
07:B267   8  16   STA $0018,X       ; Copy the body attribute.
07:B26A   8  16   LDA $11
07:B26C   8  16   AND #$F1
07:B26E   8  16   STA $0011,X       ; Copy masked flags.
07:B271   8  16   REP #$20
07:B273  16  16   LDA $05
07:B275  16  16   STA $0005,X       ; Copy integer X.
07:B278  16  16   LDA $08
07:B27A  16  16   STA $0008,X       ; Copy integer Y.
07:B27D  16  16   STZ $000C,X       ; Zero the effect word at +$0C.
07:B280  16  16   SEP #$20          ; Choose byte A on either outcome.
07:B282   8  16   DEC $3B           ; Decrement after success or failure.
07:B284   8  16   BPL $07:B24B      ; Repeat after each nonnegative result, with X16 and M8. The fifth decrement produces $FF and ends the loop.
07:B286   8  16   REP #$20
07:B288  16  16   LDA #$FF00
07:B28B  16  16   STA $1C           ; Set downward speed one.
07:B28D  16  16   SEP #$30
07:B28F   8   8   LDA #$40
07:B291   8   8   STA $3B           ; Initialize 64 movement calls.
07:B293   8   8   JSL $08E0F0       ; Invoke the common retirement service. Command $23 precedes a sixth search for ID $02 parameter 5. It needs a sixth vacancy. The $2B initializers then use two velocity draws each, leaving seed $FD9B after five fragments from $0D37.
07:B297   8   8   LDA #$04
07:B299   8   8   STA $02           ; Move to retirement offset 4.
07:B29B   8   8   RTL
```

### 07:B29C

Move the dying body for a fixed duration.

```asm
; Source    M   X   Instruction       Interpretation
07:B29C   8   8   JSL $00DA02       ; Advance downward without a base-height test.
07:B2A0   8   8   DEC $3B           ; Spend one of 64 updates.
07:B2A2   8   8   BEQ $07:B2A8      ; The last call falls into cleanup without synchronizing children.
07:B2A4   8   8   JSR $B357         ; Earlier updates still use both saved links. Visits 157..219 overwrite the first fragment's center before its own update. Fractions and velocity remain live.
07:B2A7   8   8   RTL
```

### 07:B2A8

Clear the linked records before selecting the retirement service.

```asm
; Source    M   X   Instruction       Interpretation
07:B2A8   8   8   REP #$30
07:B2AA  16  16   LDX $33           ; Read the stem slot unconditionally. The range control with a missing stem writes zero to $06:0000..0003.
07:B2AC  16  16   STZ $0000,X       ; Clear its active word.
07:B2AF  16  16   STZ $0002,X       ; Clear the nested state word.
07:B2B2  16  16   LDX $35
07:B2B4  16  16   BEQ $07:B2BC      ; Only a nonzero charge pointer is followed.
07:B2B6  16  16   STZ $0000,X       ; Clear the first linked word again, without verifying slot identity or ownership. On 220 destruction clears the first fragment before its next update. The four other fragments still have header word $0101.
07:B2B9  16  16   STZ $0002,X       ; Clear its nested state word.
07:B2BC  16  16   SEP #$30
07:B2BE   8   8   LDA #$03
07:B2C0   8   8   JSL $08DFF5       ; Submit the common cleanup request with A = 3. One draw at $08:DFF5 selects row $06:B0AE. Range controls at rolls 219,220,243,244,255 give no item, ID 1 parameter 1 twice and ID 1 parameter 0 twice. Successful requests copy the body center to $1518 before placement release.
07:B2C4   8   8   LDA $02
07:B2C6   8   8   CMP #$08
07:B2C8   8   8   BNE $07:B2CE      ; Only offset 8 takes the linked placement reset.
07:B2CA   8   8   JML $00DB4B       ; If body +$0C is nonzero, $00:DB4B also clears the byte at $7E:[+$0C].
```

### 07:B2CE

Finish destruction.

```asm
; Source    M   X   Instruction       Interpretation
07:B2CE   8   8   JML $00DB5C       ; Other offsets enter $00:DB5C directly, clearing the body slot header.
```

### 07:B2D2

Choose current vertical speed and separate pursuit from rider motion.

```asm
; Source    M   X   Instruction       Interpretation
07:B2D2   8  16   PHP               ; Save incoming widths. Charging enters with 16-bit indexes, alignment with byte indexes.
07:B2D3   8  16   SEP #$20
07:B2D5   8  16   STZ $1C           ; Start with zero vertical speed.
07:B2D7   8  16   STZ $1D           ; Clear its high byte too.
07:B2D9   8  16   STZ $0000         ; Build a positive magnitude in absolute scratch.
07:B2DC   8  16   LDA #$01
07:B2DE   8  16   STA $0001         ; Bright uses $0100.
07:B2E1   8  16   LDA $1F53
07:B2E4   8  16   BEQ $07:B2EE      ; Nonzero light instead selects $0080.
07:B2E6   8  16   STZ $0001         ; Clear the high byte.
07:B2E9   8  16   LDA #$80
07:B2EB   8  16   STA $0000         ; Set the low byte to half a pixel.
07:B2EE   8  16   LDA $2C
07:B2F0   8  16   AND #$7F
07:B2F2   8  16   BNE $07:B311      ; Any low contact bit selects the rider direction latch. The untouched $80 seed alone still follows player Y.
07:B2F4   8  16   REP #$20
07:B2F6  16  16   LDA $09E0
07:B2F9  16  16   CMP $08
07:B2FB  16  16   BEQ $07:B34B      ; Equal integer heights keep zero speed.
07:B2FD  16  16   BCC $07:B30A      ; A smaller player Y requests upward movement.
07:B2FF  16  16   LDA $0000
07:B302  16  16   EOR #$FFFF
07:B305  16  16   INC A
07:B306  16  16   STA $1C           ; Otherwise negate the magnitude for descent.
07:B308  16  16   BRA $07:B34B      ; Apply bounds and move.
```

### 07:B30A

Pursue a higher player.

```asm
; Source    M   X   Instruction       Interpretation
07:B30A  16  16   LDA $0000
07:B30D  16  16   STA $1C           ; Use positive magnitude for ascent.
07:B30F  16  16   BRA $07:B34B      ; Apply bounds and move.
```

### 07:B311

A riding player changes tracking into vertical oscillation.

```asm
; Source    M   X   Instruction       Interpretation
07:B311   8  16   SEP #$20
07:B313   8  16   LDA $1A           ; Read the low byte of the horizontal word as a direction latch. Under bright light this latch is still clear on visit 264. It becomes 1 on 265 at Y=953 and returns to 0 on 445 at Y=888.
07:B315   8  16   AND #$FF
07:B317   8  16   REP #$20
07:B319  16  16   BNE $07:B334      ; A nonzero latch selects the ascending branch.
07:B31B  16  16   LDA $37
07:B31D  16  16   CMP $08
07:B31F  16  16   BCC $07:B32C      ; Reverse only if the body is strictly below the base in integer coordinates.
07:B321  16  16   LDA $0000
07:B324  16  16   EOR #$FFFF
07:B327  16  16   INC A
07:B328  16  16   STA $1C           ; At equality still request descent.
07:B32A  16  16   BRA $07:B34B      ; Apply the lower guard before motion.
```

### 07:B32C

Turn upward without moving.

```asm
; Source    M   X   Instruction       Interpretation
07:B32C  16  16   SEP #$20
07:B32E   8  16   LDA #$01
07:B330   8  16   STA $1A           ; Latch the ascending direction. +$1C remains zero for this call. The lower turn is stationary with +$1C=$0000. Upward motion resumes on visit 266.
07:B332   8  16   BRA $07:B34B      ; Continue through the zero-speed step.
```

### 07:B334

Ascend toward the upper endpoint.

```asm
; Source    M   X   Instruction       Interpretation
07:B334  16  16   REP #$20
07:B336  16  16   LDA $37
07:B338  16  16   SEC
07:B339  16  16   SBC #$0040        ; Upper endpoint is base Y minus 64.
07:B33C  16  16   CMP $08
07:B33E  16  16   BCS $07:B347      ; At or above the endpoint, turn without moving.
07:B340  16  16   LDA $0000
07:B343  16  16   STA $1C           ; Request upward motion.
07:B345  16  16   BRA $07:B34B      ; Apply bounds.
```

### 07:B347

Turn downward without moving.

```asm
; Source    M   X   Instruction       Interpretation
07:B347  16  16   SEP #$20
07:B349   8  16   STZ $1A           ; Clear the direction latch at the upper endpoint. The upper turn is also stationary. The first downward step after it is on visit 446.
```

### 07:B34B

Clamp before moving, then update linked positions.

```asm
; Source    M   X   Instruction       Interpretation
07:B34B  16  16   JSR $B379         ; Use the current integer Y to suppress motion beyond the allowed endpoints. M8 also reaches this join on a turn.
07:B34E  16  16   JSL $00DA02       ; Subtract signed 8.8 velocity from the 16.8 position. With a rider and light 1 the 8.8 velocity is $FF80. Visits changing only the fraction move neither the player nor the linked integer coordinates.
07:B352  16  16   JSR $B357         ; Only integer coordinates are copied into the effects.
07:B355  16  16   PLP               ; Restore original status before returning to the contact wrapper.
```

### 07:B356

Return from the shared tracking path.

```asm
; Source    M   X   Instruction       Interpretation
07:B356   8  16   RTS               ; Charging restores M8/X16, alignment restores M8/X8. RTS is width independent.
```

### 07:B357

Synchronize stem and charging effect after motion.

```asm
; Source    M   X   Instruction       Interpretation
07:B357   8   8   PHP               ; Rise and lowering enter in byte mode. Tracking can enter with word A or indexes. REP below makes the following pointer reads unambiguous.
07:B358   8   8   REP #$31          ; Select 16-bit A and indexes with carry clear.
07:B35A  16  16   LDX $33           ; Read the stem pointer without an active or type check.
07:B35C  16  16   LDA $08
07:B35E  16  16   ADC #$0020
07:B361  16  16   STA $0008,X       ; Update the stem Y to body Y plus 32.
07:B364  16  16   LDA $05
07:B366  16  16   STA $0005,X       ; Copy body X.
07:B369  16  16   LDX $35
07:B36B  16  16   BEQ $07:B377      ; Skip the second pair only for a zero charge link.
07:B36D  16  16   LDA $05
07:B36F  16  16   STA $0005,X       ; Copy X into the charge slot.
07:B372  16  16   LDA $08
07:B374  16  16   STA $0008,X       ; Copy body Y unchanged. At X=904 the displaced fragment ends visits 157 and 158 at (906,883 + 176/256) and (906,885 + 144/256). The prior integer step is lost at each synchronization.
07:B377  16  16   PLP               ; Restore the incoming status.
```

### 07:B378

Return after link synchronization.

```asm
; Source    M   X   Instruction       Interpretation
07:B378   8   8   RTS               ; The caller retains its original widths.
```

### 07:B379

Gate downward movement.

```asm
; Source    M   X   Instruction       Interpretation
07:B379  16  16   PHP
07:B37A  16  16   REP #$20
07:B37C  16  16   LDA $1C
07:B37E  16  16   BPL $07:B38A      ; The vertical sign is bit 15. Nonnegative velocity goes to the upper bound.
07:B380  16  16   LDA $37
07:B382  16  16   CMP $08
07:B384  16  16   BCS $07:B396      ; Keep a downward step when base Y is at least current Y, including equality.
07:B386  16  16   STZ $1C           ; Cancel descent if already below the base. With the player below and clear of the body, integer Y reaches base+1. The first cancelled step is 265 for the bright beam and 273 for the half-speed seeker.
07:B388  16  16   BRA $07:B396      ; Restore the saved flags.
```

### 07:B38A

Gate upward movement.

```asm
; Source    M   X   Instruction       Interpretation
07:B38A  16  16   LDA $37
07:B38C  16  16   SEC
07:B38D  16  16   SBC #$0040        ; Compute the upper endpoint.
07:B390  16  16   CMP $08
07:B392  16  16   BCC $07:B396      ; Only a body strictly below that endpoint can ascend.
07:B394  16  16   STZ $1C           ; Otherwise clear velocity.
07:B396  16  16   PLP               ; Restore the incoming status.
```

### 07:B397

Return from the vertical guard.

```asm
; Source    M   X   Instruction       Interpretation
07:B397  16  16   RTS               ; The motion service consumes the resulting velocity word.
```

### 07:B398

Refresh horizontal facing.

```asm
; Source    M   X   Instruction       Interpretation
07:B398   8   8   SEP #$20
07:B39A   8   8   LDA #$40
07:B39C   8   8   TRB $11           ; Clear facing bit 6.
07:B39E   8   8   REP #$20
07:B3A0  16   8   LDA $09DD
07:B3A3  16   8   CMP $05
07:B3A5  16   8   SEP #$20
07:B3A7   8   8   BCC $07:B3AD      ; A player strictly to the left leaves it clear.
07:B3A9   8   8   LDA #$40
07:B3AB   8   8   TSB $11           ; Set it for equal or greater X.
07:B3AD   8   8   RTS
```

### 07:B3AE

Initialize the contact byte and probe.

```asm
; Source    M   X   Instruction       Interpretation
07:B3AE   8   8   LDA #$80
07:B3B0   8   8   STA $2C           ; Replace prior contact with $80.
07:B3B2   8   8   JSL $08CC7F       ; Test the player before moving the body. One vertical contact path sets bit zero.
07:B3B6   8   8   RTS
```

### 07:B3B7

Carry the rider after the state action.

```asm
; Source    M   X   Instruction       Interpretation
07:B3B7   8   8   LDA $2C
07:B3B9   8   8   AND #$7F
07:B3BB   8   8   BEQ $07:B3C1      ; Ignore the initial high bit. A zero low mask skips carry.
07:B3BD   8   8   JSL $08CD2E       ; Add the integer position delta to the player. The slot reads here are byte A, with either X8 or X16 depending on the caller. D=$0D18, DBR=$06. The upper rider keeps the original Y fraction $21. For X=1312 his integer Y remains body Y minus 29 from visit 53 through 505.
07:B3C1   8   8   RTS
```

### 07:B3C2

Gate the primary placement.

```asm
; Source    M   X   Instruction       Interpretation
07:B3C2   8   8   LDA $0B
07:B3C4   8   8   BNE $07:B3CD      ; Nonzero selects the alternate threshold. The same byte test runs in X8 during opening and X16 during charging.
07:B3C6   8   8   LDA $1F53
07:B3C9   8   8   CMP #$02          ; Carry set blocks light indices 2 and above.
07:B3CB   8   8   BRA $07:B3D2      ; Preserve comparison flags for the caller.
```

### 07:B3CD

Gate the seeker placement.

```asm
; Source    M   X   Instruction       Interpretation
07:B3CD   8   8   LDA $1F53
07:B3D0   8   8   CMP #$03          ; Carry set blocks light indices 3 and above.
07:B3D2   8   8   RTS               ; Both variants return the unsigned comparison result.
```

### 08:CC7F

Gate the shared player-contact test.

```asm
; Source    M   X   Instruction       Interpretation
08:CC7F   8   8   PHP               ; Save both incoming widths.
08:CC80   8   8   SEP #$20
08:CC82   8   8   REP #$10
08:CC84   8  16   BIT $0CD8
08:CC87   8  16   BVS $08:CC9E      ; Bit 6 at $0CD8 inhibits contact.
08:CC89   8  16   LDA $0A3C
08:CC8C   8  16   BNE $08:CC9E      ; A nonzero $0A3C also bypasses the test.
08:CC8E   8  16   LDA $09FF
08:CC91   8  16   AND #$7F
08:CC93   8  16   BEQ $08:CC9E      ; Require nonzero player health in the low seven bits. $00 and $80 both bypass. $81 passes when $0CD8 bit 6 and $0A3C are clear. Player descriptor $A153 faces right in the geometry sweeps.
08:CC95   8  16   LDX #$09D8        ; Player slot base $09D8.
08:CC98   8  16   JSL $08D865       ; Test the body and player collision records.
08:CC9C   8  16   BCS $08:CCA0      ; Only carry set reaches the correction logic.
08:CC9E   8  16   PLP               ; Otherwise restore the saved status.
```

### 08:CC9F

Return without a contact response.

```asm
; Source    M   X   Instruction       Interpretation
08:CC9F   8   8   RTL               ; The body keeps its initialized $80 contact byte.
```

### 08:CCA0

Separate side correction from a shallow vertical overlap.

```asm
; Source    M   X   Instruction       Interpretation
08:CCA0   8  16   REP #$20
08:CCA2  16  16   LDA $09DD
08:CCA5  16  16   SEC
08:CCA6  16  16   SBC $09FA
08:CCA9  16  16   STA $0008         ; Save current minus previous player X in scratch.
08:CCAC  16  16   LDA $0006         ; Load the unsigned vertical overlap measure.
08:CCAF  16  16   CMP #$0008
08:CCB2  16  16   BCC $08:CCDC      ; Less than eight selects vertical resolution.
08:CCB4  16  16   LDX #$0002
08:CCB7  16  16   LDA $0004
08:CCBA  16  16   CMP #$0008
08:CCBD  16  16   BCC $08:CCC2      ; Otherwise use the horizontal measure if under eight.
08:CCBF  16  16   LDA #$0007        ; Larger side overlaps substitute seven before decrementing.
08:CCC2  16  16   DEC A
08:CCC3  16  16   LDY $0000
08:CCC6  16  16   BPL $08:CCCF      ; The signed horizontal result selects the direction.
08:CCC8  16  16   LDX #$0001
08:CCCB  16  16   EOR #$FFFF
08:CCCE  16  16   INC A
08:CCCF  16  16   CLC
08:CCD0  16  16   ADC $09DD
08:CCD3  16  16   STA $09DD         ; Correct player X in integer pixels. At equal origin Y, right-facing Sole Solar accepts player X deltas −18..16 and left-facing −16..18. Side displacement magnitude is min(6,17−distance from the shifted center). The tie goes left and both edges set a mask even at zero correction.
08:CCD6  16  16   TXA
08:CCD7  16  16   TSB $0A04         ; Merge side bit 1 or 2 into player contact.
08:CCDA  16  16   BRA $08:CD2C      ; Side contact alone does not set the body rider bit.
```

### 08:CCDC

Identify an upper-surface rider.

```asm
; Source    M   X   Instruction       Interpretation
08:CCDC  16  16   LDX #$0008
08:CCDF  16  16   LDY $0002         ; Read the signed vertical overlap from $08:D956. For a player above the body the center difference is nonnegative and the overlap is negated.
08:CCE2  16  16   BPL $08:CCFE      ; Nonnegative selects the underside branch.
08:CCE4  16  16   LDA #$0001
08:CCE7  16  16   TSB $2C           ; Set bit zero in the body contact word. With the $80 seed this yields $81 in the low byte. For equal origin X on the right-facing body, relative Y −29..−23 sets bit 0. −22..18 gives side correction and 19..25 the underside. These ranges include their endpoints.
08:CCE9  16  16   LDX #$0004        ; Prepare player contact mask 4.
08:CCEC  16  16   LDA $0006
08:CCEF  16  16   CMP #$0004
08:CCF2  16  16   BCC $08:CCF7      ; A measure of four or greater is reduced to three.
08:CCF4  16  16   LDA #$0003
08:CCF7  16  16   DEC A             ; Subtract one before negating the top correction.
08:CCF8  16  16   EOR #$FFFF
08:CCFB  16  16   INC A
08:CCFC  16  16   BRA $08:CD21      ; Join the player Y adjustment.
```

### 08:CCFE

Correct player Y and publish the contact mask.

```asm
; Source    M   X   Instruction       Interpretation
08:CCFE  16  16   SEP #$20
08:CD00   8  16   LDA $2C
08:CD02   8  16   BMI $08:CD14      ; The initial high bit set by Sole Solar skips this alternate response.
08:CD04   8  16   LDA $0A03
08:CD07   8  16   BIT #$04
08:CD09   8  16   BEQ $08:CD14      ; The shared path also checks the player flag.
08:CD0B   8  16   LDA #$7F
08:CD0D   8  16   STA $09FE         ; Write the alternative response value only on that path.
08:CD10   8  16   JSL $08DBE4       ; Invoke its secondary service. The direct helper control clears body +$2C and sets player +$2B bit 2. At Y=body+19 this produces requested damage $7F and leaves HP byte $80. The normal $07:B3AE wrapper preserves 16 HP and applies the same three-pixel correction.
08:CD14   8  16   REP #$20          ; Resume 16-bit A for the unsigned correction.
08:CD16  16  16   LDA $0006
08:CD19  16  16   CMP #$0004
08:CD1C  16  16   BCC $08:CD21      ; Use the smaller vertical measure when below four.
08:CD1E  16  16   LDA #$0003
08:CD21  16  16   CLC
08:CD22  16  16   ADC $09E0
08:CD25  16  16   STA $09E0         ; Write corrected integer player Y.
08:CD28  16  16   TXA
08:CD29  16  16   TSB $0A04         ; Set player contact mask 4 for a rider or 8 for the underside.
08:CD2C  16  16   PLP               ; Restore the incoming status.
```

### 08:CD2D

Return from contact resolution.

```asm
; Source    M   X   Instruction       Interpretation
08:CD2D   8   8   RTL               ; The body now dispatches its current substate.
```

### 08:CD2E

Transfer the body displacement to the player after the state action.

```asm
; Source    M   X   Instruction       Interpretation
08:CD2E   8   8   PHP               ; Preserve caller status.
08:CD2F   8   8   REP #$20
08:CD31  16   8   LDA $05
08:CD33  16   8   SEC
08:CD34  16   8   SBC $22           ; Subtract the body X snapshot from current X.
08:CD36  16   8   CLC
08:CD37  16   8   ADC $09DD
08:CD3A  16   8   STA $09DD         ; Add this difference to the corrected player X.
08:CD3D  16   8   LDA $08
08:CD3F  16   8   SEC               ; Compute the integer Y displacement.
08:CD40  16   8   SBC $24
08:CD42  16   8   CLC
08:CD43  16   8   ADC $09E0
08:CD46  16   8   STA $09E0         ; Add it to player Y without copying subpixel bytes. On visit 53 the resolver leaves integer player Y at 888. This STA publishes 887. No independent movement of the player is modeled.
08:CD49  16   8   SEP #$20
08:CD4B   8   8   PLP               ; Restore the incoming widths.
```

### 08:CD4C

Return to the body wrapper.

```asm
; Source    M   X   Instruction       Interpretation
08:CD4C   8   8   RTL               ; The body can proceed with its post-state checks.
```

## Sources

- `docs/enemies/native/review/X2-SoleSolar.md`
- `docs/enemies/native/projectile-source.json`
- `EnemyExtractor/RomImage.cs`
- `XSharp.Enemies.X2/Enemies/Functional/SoleSolar.cs`
- `XSharp.Enemies.X2/Enemies/Functional/SoleSolarSeeker.cs`
- `XSharp.Tests/X2SoleSolarReviewTests.cs`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `docs/enemies/native/conversion-progress.json`
- `tools/parity/test_x2_solar_light.py`
- `tools/parity/native_solar_light.py`
- `tools/parity/test_x2_croaker_weather.py`
- `tools/parity/native_notes/x2-actor-20.json`
- `tools/parity/native_notes/x2-pool-f653-19.json`
- `XSharp.Gameplay.X2/WeatherSelectionController.cs`
- `XSharp.Gameplay.X2/X2WeatherSelection.cs`
- `XSharp.Enemies.Common/ContentEnemyRegistration.cs`
- `XSharp.Tests/CommonEnemyIntegrationTests.cs`
- `tools/parity/test_x2_solar_rider.py`
- `tools/parity/native_solar_rider.py`
- `XSharp/Engine/Entities/Entity.cs`
- `XSharp/Engine/Entities/Enemies/Enemy.cs`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp.Enemies.Common/ContentEnemy.cs`
- `tools/parity/test_x2_solar_slots.py`
- `tools/parity/native_solar_slots.py`
- `XSharp/Engine/Entities/SnesObjectPoolController.cs`
- `XSharp.Enemies.X2/X2ActorDispatcher.cs`
- `XSharpShared/Engine/Parity/SnesObjectSlotPool.cs`
- `XSharpShared/Engine/Parity/ContentObjectSlotPool.cs`
- `XSharp.Tests/X2CameraEnemyPoolTests.cs`
- `tools/parity/test_x2_solar_flight.py`
- `tools/parity/native_solar_flight.py`
- `XSharp.Enemies.Common/EnemyDefinition.cs`
- `XSharp.Enemies.X2/Assets/Enemies/SoleSolar.json`
- `XSharp/Engine/Entities/Weapons/X2StrikeChainWeapon.cs`
- `tools/parity/native_notes/x2-shared-01a874.json`
- `tools/parity/native_notes/x2-boss-damage.json`
- `tools/parity/test_x2_solar_descent.py`
- `tools/parity/native_notes/x2-event-dispatch.json`
- `tools/parity/native_notes/x2-service-08cc7f.json`
- `tools/parity/native_notes/x2-actor-beetron.json`
- `tools/parity/native_notes/x2-actor-slidame.json`
- `tools/parity/test_x2_solar_chain.py`
- `tools/parity/native_solar_chain.py`
- `XSharpShared/Engine/Players/X2/X2StrikeChainControl.cs`
- `XSharp/Engine/Entities/Weapons/Weapon.cs`
- `XSharp/Engine/Entities/Sprite.cs`
- `XSharp.Tests/X2StrikeChainTests.cs`

## Open questions

- test_x2_solar_light.py admits weather and the stage 02 switch at count 0. A Crystal Hunter request at (695,854) on count 2 queues the transition. At count 20 each fork admits a plant and centers the camera, with a stationary target at body+(48,−64). This is visit 0. From this point the test runs the weapons, projectiles and actors before the small-object pass. The approach and normal camera admission are still open.
- test_x2_solar_rider.py admits the stage 02 weather controller and the (1304,952) plant at visit 0. The player uses (1312,888 + 33/256), a stationary normal descriptor and 16 HP. Light 0 reaches the body on 22. After the rise the first charge moves down on 143..184 to Y=930. The second reaches base+1 on 264. The lower and upper turns on 265 and 445 are motionless. At X=1313 the late weather pass publishes light 3 on 106, cancelling before charge. The body lowers through 242 and the player reaches 923 + 33/256.
- native_solar_slots.py exercises real XSharp body controllers with UseOriginalObjectSlots and matching reserved headers. The 62966228 and 3f93d11e runs both leave the two host pools unchanged. HasSpace tests the global count. Unrestricted phases, frames and commands agree. With two free effects the CPU remains Open on 142 while both host plants reach Charging. With zero projectile vacancies only the host emits the four commands.
- test_x2_solar_descent.py builds the stage 02 table with $00:DB74 and $00:DB8B. The camera enters each target column separately from the left. Six plants take $0D18. At X=4744 another type 3 claims it first and the plant takes $0D58. Independent tests of the first two columns then center the camera and hold the player at marker+(64,−64) with applied light zero and seed $0D37. Visit 0 initializes the plant. A left-facing charged buster request at $08:B711 on 143 admits ID 3. Its hit at (marker X+24, marker Y−58) on 154 selects $06:F4CB and deals eight. Normal projectile, weapon, actor and small-object scans run through the descent. Player motion and the approach to each column are outside the trial.
- The staged visits measure the weather queue and the two actor paths. $1F54 remains zero throughout these samples. The synthetic high-byte control reaches $07:AFF9 with X=$0101 and stops before reading outside the verified three rates. The runs do not establish a global invariant, complete video output or continuous gameplay.
- The physical event table has 13 reviewed stage streams. Stage 2 spans $29:DACD through $29:DE04 inclusive. The four beam records are at pixel positions (1032,904), (1224,952), (1304,952), (4744,432). The three seeker records are at (904,952), (4608,424), (4912,392). Reaching those records in play was not tested.
- WeatherSelectionController returns candidate 2 in region 6 throughout the two runs. The CPU reads applied light 1 on visit 1, 0 on 2..118, 1 on 119..202 and 2 on 203..340. With the previous publication supplied before each body update, native_solar_light.py finds all 11 fields equal for both 340-visit sequences, including frame, launch marker, charge byte, phase and command. The fixture advances the body and weather selector, without integrating host projectiles.
- In the 62966228 control with no external light writes, SoleSolar keeps the default Bright. The opening latch first differs on visit 142, charge on 143 and phase on 185. The host fires seekers on 212, 232 and 252 and beams on 206 and 305. The CPU requests only the two seekers. Supplying each end-of-visit light too early changes the final +3 to +1 for the seeker and delays its launch to 307, while the beam aborts on 202.
- native_solar_rider.py exercises StepSoleSolar with the X2 player profile, an active contact receiver and the measured light. The 62966228 and 3f93d11e runs both begin touching on 48. Enemy.OnTouching requests two damage on 49. The receiver records and rejects the request. No host HP loss is inferred. The CPU keeps 16 HP and carries the player from 53. Neither side runs a free player physics trajectory.
- Even supplying the managed rider with the 29 rising steps on 53..81 leaves body Y at 888 on 143 while the ROM moves to 889. Track uses relative player height. The CPU uses the direction latch under contact. Bright beam times agree at 206, 305, 404 and 503, with CPU Y origins 925, 930, 888 and 919 versus 883 each time. Blocking both contacts reproduces the first launch at Y=883. No comparison of subsequent host beam travel is implied.
- test_x2_solar_slots.py admits both plants at $29:DB1C and $29:DB24 simultaneously with the weather owner and its companion. The player stays at (968,824). The unrestricted and three-effect marker-order trials run weapon, projectile, actor and small-object passes. Other admission trials isolate the actor pass under the measured light 1 through visit 21 and 0 from 22. Extra high-byte-only busy headers and the reversed order are controlled inputs.
- The beam moves from 206 to 249 with three effect slots. Reversing the order keeps the beam on 206 and moves the first seeker from 212 to 255. Holding launched shots after 252 isolates the five-child guard. These controls leave natural room pressure, continuous player travel and ordinary five-seeker coexistence open. The host fixture does not advance projectiles.
- test_x2_solar_flight.py reserves the first shot from the real body at (904,952) or (1032,904), then advances its projectile pool. A stationary unarmored 16 HP target is 64 pixels to either side and respectively 80 or 64 above the marker. The stage map remains intact. Contact controls use $1F1D and the timer control follows the beam with the camera.
- native_solar_flight.py compares 18 scenarios. The 62966228 and 3f93d11e runs agree. In all four seeker controls without player contact, 11 fields agree with the CPU including masked heading and frame. With contact the host touches on 30, deals two on 31 and keeps flying. The CPU ends flight on 29. The host supplies only the sampled wall cell, an X2 receiver accepting the first hit and no free player updates.
- The managed EnemyShot touches on 12 and deals five or three on 13, then stops. The native beam hits earlier and continues. Both blocked fixed-camera sides agree on range retirement. With a following camera both expire on 97. The host ends one four-pixel step short. Its shot sequence has source frame 18 for both strengths. This comparison excludes rendering.
- In the additional X2 weapon trial, age is relative to the first bright rightward seeker. A single left-facing request at $08:B711 on age 3 admits ID $15. Row 3 column $15 reads $06:F4DD. One point on 18 and 19 retires the first seeker. On 20 the projectile pass frees $1318 and the body reclaims it at (916,883) with fractions (160,24) intact. The new seeker takes one point each on 23 and 24. The body takes hits on 24..29 and 36..37. A request of 2 or 4 with the buster instead admits ID 1 or 3, ending the first seeker on 13 or 12 respectively.
- The unrestricted charge-slot reuse and 64-step descent execute for both attack variants. Separate branches force effect shortages using nonzero high header bytes, hold scheduler flags, vary the camera and bracket the range drop thresholds. Neither a missing stem nor a simultaneous high scheduler byte is inferred during ordinary play. The charged-body trial reaches the lethal branch without manually changing HP.
- SoleSolar.cs has no retirement state in SoleSolarPhase. The inherited ContentEnemy.OnBroke handles a configured death child and does not implement the $1838 link writes. Compare placement lifetime, deferred item roll and debris independently before treating the generic destruction effect as equivalent. Visual output, RNG consumption by other actors and uninterrupted room traversal remain open.
- The alignment trial advances the actor pool alone. X stays 64 to the right. Target Y starts 32 below the marker and moves 64 above it at 292 for the beam and 400 for the seeker. The latter receives live light 2 from 143. The underside and scheduler controls use prepared flags, including direct entry to $08:CC7F with the plant's guard removed. The shared squeeze outcome is excluded by $07:B3AE.
- test_x2_solar_chain.py observes the deferred weapon scan after both receiver pools. At age 3 initialization sets $1F35 and the same visit includes the first late step. At age 24 the lethal then surviving results leave raw HP $80 and $87. The late weapon update restores phase 2 and moves left to 908. One debit of 16 follows both hits. Across ages 18..37 there are 12 receiver reads on 11 charged visits. The two row-seven requests occur on 19 and 37.
- native_solar_chain.py holds the measured centers and calls XSharp CanHit and Weapon.Hit in receiver order. Both 62966228 and 3f93d11e supply four points by default, killing the first seeker on the age-18 sample. A one-point input restores its survival. With that same input at age 24 the body alone loses one point, but a lethal first contact leaves it untouched at eight. The controller no longer permits a second hit. This isolates the damage amount from eligibility. Production contact order and integrated flight remain open.

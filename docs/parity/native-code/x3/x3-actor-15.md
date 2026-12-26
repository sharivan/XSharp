# X3 — Type 3 $15 entrance, contact ordering and two exit paths

X3 USA, SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. In the $40-byte actor pool ($0D18 through $1098), type 3 ID $15 doubles to $2A. Bank $80 dispatches through $FA59 and $FB70 to $07:BC3A. None of the 1,637 decoded stage events in 15 stage streams places this pair. The $1FBE flag and $1FDA bit agree with Blast Hornet ownership, but the separately documented boss uses $39:9C7F and a different setup. Preserve this routine separately. The observed landing sets step $08 with a saturated zero counter, so its first DEC wraps and the step takes 256 calls without outside writes. The alternate $06 to $08 route explicitly seeds 20. Normal entry to active mode selects an empty action while keeping contact, weapon and display processing live. All selectors below are even byte displacements into program-bank word tables.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$01 | 1 | Main byte displacement. $00 enters setup, $02 active and $0C defeat. | `07:BC3A`, `07:BDDB`, `07:BE4A` |
| Actor direct page | +$02 | 1 | Entrance phase, active action or shared defeat service selector, depending on main mode. | `07:BC5C`, `07:BCAC`, `07:BDDD`, `07:BE0A`, `07:BF6D` |
| Actor direct page | +$03 | 1 | Even step offset reused between entrance and jump tables. | `07:BD0D`, `07:BD53`, `07:BE63`, `07:BEBC` |
| Actor direct page | +$05 | 2 | World X integer word, seeded from the camera page with offset $D0 or $C0. +$04 holds the fraction for integration. | `07:BCE6`, `07:BE79` |
| Actor direct page | +$08 | 2 | World Y integer word seeded from camera Y masked by $1F00. +$07 holds the fraction. | `07:BCEE` |
| Actor direct page | +$0A | 1 | Type 3 ID $15. $02:E15C indexes $06:E28E + 5 * (ID - 1), giving $06:E2F2 under DBR $06. Defaults for +$26..+$28 are 1, 5 and 3 before overrides. | `80:DD20`, `07:BCA4` |
| Actor direct page | +$0F | 1 | Current sequence flags. Bit 7 controls recovery and bit 6 releases the HP divider. | `07:BD60`, `07:BDAC`, `07:BECF` |
| Actor direct page | +$10 | 1 | Saved attribute mask $0E, used to restore the blinking bits. | `07:BCB8`, `07:BE06`, `07:C02F`, `07:C042` |
| Actor direct page | +$11 | 1 | Attribute bits. Bit 6 supplies V on M16 BIT +$10 and controls movement sign. | `07:BE08`, `07:BE77`, `07:BE89`, `07:BFE2`, `07:C03C` |
| Actor direct page | +$12 | 1 | Display service subselector four. | `07:BCC6` |
| Actor direct page | +$1A | 2 | Signed horizontal velocity in units of 1/256 pixel per integration. Added by $02:D78E. | `07:BCF0`, `07:BE90`, `07:BEC6`, `07:BF5C`, `07:BFE9` |
| Actor direct page | +$1C | 2 | Signed vertical velocity subtracted from Y. $FE00 descends two pixels per step. | `07:BD30`, `07:BD47`, `07:BE95`, `07:BEB6` |
| Actor direct page | +$1E | 1 | Unsigned acceleration subtracted by $02:D76C before position integration. | `07:BD01`, `07:BEA6`, `07:BF66` |
| Actor direct page | +$20 | 2 | Terrain descriptor address $C023. $04:C0F7 reads this word, $04:C1F2 loads it into Y and accesses data via DBR $06. | `07:BCF7`, `07:BD39`, `07:BE9A`, `07:BEAC` |
| Actor direct page | +$26 | 1 | Contact damage override five. | `07:BCBC`, `07:BE0F` |
| Actor direct page | +$27 | 1 | HP. The fill uses bits 0..6, sets bit 7 on each increment and stops on equality with $20. Lethal testing masks bit 7. | `07:BCBE`, `07:BDC5`, `07:BDD0`, `07:BE2D` |
| Actor direct page | +$28 | 1 | Weapon receiver override nine. | `07:BCC2`, `07:BE1C` |
| Actor direct page | +$2B | 1 | Terrain flags. Bit 2 triggers landing and bits 0..1 indicate side contacts. | `07:BD3D`, `07:BEB0`, `07:BEC0`, `07:BFA5` |
| Actor direct page | +$30 | 1 | Nonzero blocks the shared weapon scan. Set to one when player health collapses. | `07:BE02`, `07:BE1A`, `07:BE1C` |
| Actor direct page | +$34 | 1 | Reused timer. Saturating descent delay, wrapping step-$08 delay, 60-call wait, two-call HP divider, then defeat completion sign. | `07:BD0B`, `07:BD55`, `07:BD59`, `07:BD8A`, `07:BD9A`, `07:BDC3`, `07:BEF0`, `07:BF08` |
| Actor direct page | +$36 | 2 | Horizontal reference saved as camera X plus 16 on activation. Consumer unresolved. | `07:BDFF` |
| Actor direct page | +$38 | 1 | Blink countdown, 60 on a surviving hit and 59 after the same update. This alone does not establish a damage immunity window. | `07:BCC8`, `07:BE35`, `07:C02B`, `07:C03E` |
| Actor direct page | +$3A | 1 | Alternate exit delay, first 30 then 60 calls. | `07:BFA3`, `07:BFB8`, `07:BFEF`, `07:BFFC` |
| Actor direct page | +$3C | 1 | Defeat selector. Zero initializes, two waits, four exits, six selects an alternate path. | `07:BE50`, `07:BEE2`, `07:BEFF`, `07:BF17` |
| Actor direct page | +$3D | 1 | Alternate path step in even increments through $0C. | `07:BE52`, `07:BF37`, `07:BF4C`, `07:C008` |
| Actor direct page | +$3E | 1 | Last observed hit result copied from $1F2F. Both initialization stores clear this same byte. | `07:BCB0`, `07:BCB2`, `07:BE2B` |
| Global WRAM | $1F1F | 2 | Current actor direct-page base published by TDC. | `07:BCF9`, `07:BCFA` |
| Global WRAM | $1FAE | 1 | Stage $0C switches to the rematch setup and exit rules. | `07:BCCF`, `07:BC67`, `07:BF19` |
| Global WRAM | $1FBE | 1 | Bit 6 suppresses ordinary setup, normal exit writes $FF. | `07:BC6D`, `07:BF21` |
| Global WRAM | $1FDA | 1 | Rematch completion bit zero set by TSB. | `07:BF32` |
| Global WRAM | $1F1D | 1 | Defeat latch set on lethal hit and alternate path. | `07:BE56`, `07:BF6A`, `07:BF77` |
| Global WRAM | $1F36 | 1 | Ordinary exit increments this byte while the rematch service assigns $80. | `07:BF24`, `07:BF2C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FA59` | `70 FB` | `80` | `80:FB70` | `80:DD24` | JMP in bank $80, word at $FA2F + $2A. Bridge for type 3 ID $15. |
| `07:BC40` | `5C BC` | `07` | `07:BC5C` | `07:BC3C` | JSR in bank $07, word at $BC40 + $00. Mode $00 dispatches three entrance phases. |
| `07:BC42` | `02 BE` | `07` | `07:BE02` | `07:BC3C` | JSR in bank $07, word at $BC40 + $02. Mode $02 handles action, contact, weapon result, blink and display. |
| `07:BC44` | `4E BC` | `07` | `07:BC4E` | `07:BC3C` | JSR in bank $07, word at $BC40 + $04. Mode $04 switches to defeat. |
| `07:BC46` | `57 BC` | `07` | `07:BC57` | `07:BC3C` | JSR in bank $07, word at $BC40 + $06. Modes $06, $08 and $0A restore active processing. |
| `07:BC48` | `57 BC` | `07` | `07:BC57` | `07:BC3C` | JSR in bank $07, word at $BC40 + $08. Modes $06, $08 and $0A restore active processing. |
| `07:BC4A` | `57 BC` | `07` | `07:BC57` | `07:BC3C` | JSR in bank $07, word at $BC40 + $0A. Modes $06, $08 and $0A restore active processing. |
| `07:BC4C` | `E2 BE` | `07` | `07:BEE2` | `07:BC3C` | JSR in bank $07, word at $BC40 + $0C. Mode $0C dispatches defeat. |
| `07:BC61` | `67 BC` | `07` | `07:BC67` | `07:BC5E` | JMP in bank $07, word at $BC61 + $00. Test rematch before completion. |
| `07:BC63` | `9F BC` | `07` | `07:BC9F` | `07:BC5E` | JMP in bank $07, word at $BC61 + $02. Wait for $0040 then override generic initialization. |
| `07:BC65` | `0D BD` | `07` | `07:BD0D` | `07:BC5E` | JMP in bank $07, word at $BC61 + $04. Entrance phase $04 dispatches eight steps. |
| `07:BD17` | `27 BD` | `07` | `07:BD27` | `07:BD0F` | JSR in bank $07, word at $BD17 + $00. Start descent. |
| `07:BD19` | `35 BD` | `07` | `07:BD35` | `07:BD0F` | JSR in bank $07, word at $BD17 + $02. Integrate, test terrain and saturate the delay at zero. |
| `07:BD1B` | `60 BD` | `07` | `07:BD60` | `07:BD0F` | JSR in bank $07, word at $BD17 + $04. Alternate sign-gated entrance step. |
| `07:BD1D` | `73 BD` | `07` | `07:BD73` | `07:BD0F` | JSR in bank $07, word at $BD17 + $06. Alternate entry into the wait step. |
| `07:BD1F` | `8A BD` | `07` | `07:BD8A` | `07:BD0F` | JSR in bank $07, word at $BD17 + $08. Step $08 counts down modulo 256. |
| `07:BD21` | `9D BD` | `07` | `07:BD9D` | `07:BD0F` | JSR in bank $07, word at $BD17 + $0A. Wait 60 calls. |
| `07:BD23` | `AC BD` | `07` | `07:BDAC` | `07:BD0F` | JSR in bank $07, word at $BD17 + $0C. Gate health fill on sequence bit 6. |
| `07:BD25` | `BD BD` | `07` | `07:BDBD` | `07:BD0F` | JSR in bank $07, word at $BD17 + $0E. Fill low seven HP bits on alternate calls. |
| `07:BE5E` | `62 BE` | `07` | `07:BE62` | `07:BE0C` | JSR in bank $07, word at $BE5E + $00. Empty action $00. |
| `07:BE60` | `63 BE` | `07` | `07:BE63` | `07:BE0C` | JSR in bank $07, word at $BE5E + $02. Action $02 dispatches a jump sequence. |
| `07:BE68` | `6E BE` | `07` | `07:BE6E` | `07:BE65` | JMP in bank $07, word at $BE68 + $00. Begin the jump. |
| `07:BE6A` | `A4 BE` | `07` | `07:BEA4` | `07:BE65` | JMP in bank $07, word at $BE68 + $02. Accelerate and give the floor test precedence. |
| `07:BE6C` | `CF BE` | `07` | `07:BECF` | `07:BE65` | JMP in bank $07, word at $BE68 + $04. Jump recovery. |
| `07:BEE8` | `F0 BE` | `07` | `07:BEF0` | `07:BEE4` | JSR in bank $07, word at $BEE8 + $00. Reset shared sequence storage. |
| `07:BEEA` | `08 BF` | `07` | `07:BF08` | `07:BEE4` | JSR in bank $07, word at $BEE8 + $02. Wait for completion. |
| `07:BEEC` | `19 BF` | `07` | `07:BF19` | `07:BEE4` | JSR in bank $07, word at $BEE8 + $04. Ordinary exit and common cleanup. |
| `07:BEEE` | `37 BF` | `07` | `07:BF37` | `07:BEE4` | JSR in bank $07, word at $BEE8 + $06. Alternate defeat path indexed by +$3D. |
| `07:BF3C` | `4A BF` | `07` | `07:BF4A` | `07:BF39` | JMP in bank $07, word at $BF3C + $00. Reverse horizontal velocity and prime the alternate path. |
| `07:BF3E` | `6D BF` | `07` | `07:BF6D` | `07:BF39` | JMP in bank $07, word at $BF3C + $02. Wait on a nonzero shared action. |
| `07:BF40` | `81 BF` | `07` | `07:BF81` | `07:BF39` | JMP in bank $07, word at $BF3C + $04. Move until floor contact and test sides independently. |
| `07:BF42` | `B8 BF` | `07` | `07:BFB8` | `07:BF39` | JMP in bank $07, word at $BF3C + $06. Delay for 30 calls. |
| `07:BF44` | `CD BF` | `07` | `07:BFCD` | `07:BF39` | JMP in bank $07, word at $BF3C + $08. Start signed drift when sequence bit 7 sets. |
| `07:BF46` | `FC BF` | `07` | `07:BFFC` | `07:BF39` | JMP in bank $07, word at $BF3C + $0A. Drift and change step on the sixtieth call. |
| `07:BF48` | `17 C0` | `07` | `07:C017` | `07:BF39` | JMP in bank $07, word at $BF3C + $0C. Final alternate step tests +$34. |
| `80:FB71` | `3A BC 07` | encoded | `07:BC3A` | `80:FB70` | Call $07:BC3A with M8/X8 and actor D unchanged. |
| `07:BC68` | `CF D8 04` | encoded | `04:D8CF` | `07:BC67` | Compare $1FAE with stage $0C. |
| `07:BC73` | `15 BF` | `07` | `07:BF15` | `07:BC72` | A set bit skips straight to exit selection. |
| `07:BC7A` | `CA D1 04` | encoded | `04:D1CA` | `07:BC79` | Apply the shared player lock. |
| `07:BC80` | `0F 85 00` | encoded | `00:850F` | `07:BC7F` | Submit a command. |
| `07:BC8C` | `BC 84 00` | encoded | `00:84BC` | `07:BC8B` | Submit the gated command. |
| `07:BC90` | `CF D8 04` | encoded | `04:D8CF` | `07:BC8F` | Repeat the stage comparison. |
| `07:BC9B` | `DC B1 00` | encoded | `00:B1DC` | `07:BC9A` | Start the shared request service. |
| `07:BCA5` | `5C E1 02` | encoded | `02:E15C` | `07:BCA4` | Load actor defaults via the $06:E28E five-byte records. |
| `07:BD06` | `67 B9 04` | encoded | `04:B967` | `07:BD05` | Select sequence $03. |
| `07:BD13` | `36 D6 02` | encoded | `02:D636` | `07:BD12` | The regular M8 return and exceptional M16 return from $BE01 both reach $02:D636, which begins REP #$20 and returns M8. |
| `07:BD36` | `8E D7 02` | encoded | `02:D78E` | `07:BD35` | Apply movement on both axes without gravity. |
| `07:BD3A` | `F7 C0 04` | encoded | `04:C0F7` | `07:BD39` | Update terrain flags. |
| `07:BD4E` | `67 B9 04` | encoded | `04:B967` | `07:BD4D` | Select sequence $0D. |
| `07:BD5C` | `4A B9 04` | encoded | `04:B94A` | `07:BD5B` | Advance the sequence. |
| `07:BD67` | `67 B9 04` | encoded | `04:B967` | `07:BD66` | Select sequence $02. |
| `07:BD6F` | `4A B9 04` | encoded | `04:B94A` | `07:BD6E` | Run the sequence update. |
| `07:BD7E` | `67 B9 04` | encoded | `04:B967` | `07:BD7D` | Select sequence $10. |
| `07:BD86` | `4A B9 04` | encoded | `04:B94A` | `07:BD85` | Advance the sequence. |
| `07:BD95` | `67 B9 04` | encoded | `04:B967` | `07:BD94` | Select sequence $0B. |
| `07:BDA8` | `67 B9 04` | encoded | `04:B967` | `07:BDA7` | Select sequence $02. |
| `07:BDB9` | `4A B9 04` | encoded | `04:B94A` | `07:BDB8` | Advance the sequence. |
| `07:BDD5` | `00 80 01` | encoded | `01:8000` | `07:BDD4` | Request a command for this increment. |
| `07:BDE2` | `EF D1 04` | encoded | `04:D1EF` | `07:BDE1` | Request player release, conditional on $09DA equal to $1E. |
| `07:BDE8` | `67 B9 04` | encoded | `04:B967` | `07:BDE7` | Select sequence zero. |
| `07:BDF4` | `BC 84 00` | encoded | `00:84BC` | `07:BDF3` | Submit the gated command. |
| `07:BE03` | `D5 D8 04` | encoded | `04:D8D5` | `07:BE02` | Masked player HP zero sets +$30 to one. |
| `07:BE10` | `31 CB 04` | encoded | `04:CB31` | `07:BE0F` | Process contact first. |
| `07:BE1D` | `74 CB 04` | encoded | `04:CB74` | `07:BE1C` | Weapon scan masks HP and gates on +$30 and +$0E. |
| `07:BE25` | `00 80 01` | encoded | `01:8000` | `07:BE24` | Request a hit command. |
| `07:BE38` | `2B C0` | `07` | `07:C02B` | `07:BE37` | Apply blink logic. |
| `07:BE3B` | `36 D6 02` | encoded | `02:D636` | `07:BE3A` | Refresh display eligibility. |
| `07:BE5A` | `36 D6 02` | encoded | `02:D636` | `07:BE59` | Keep the display pass on this update. |
| `07:BEA1` | `67 B9 04` | encoded | `04:B967` | `07:BEA0` | Select sequence $0A. |
| `07:BEA9` | `6C D7 02` | encoded | `02:D76C` | `07:BEA8` | Subtract acceleration from vertical velocity then integrate both axes. |
| `07:BEAD` | `F7 C0 04` | encoded | `04:C0F7` | `07:BEAC` | Refresh terrain flags. |
| `07:BECB` | `4A B9 04` | encoded | `04:B94A` | `07:BECA` | Advance the sequence. |
| `07:BEDA` | `67 B9 04` | encoded | `04:B967` | `07:BED9` | Select sequence $09. |
| `07:BEDE` | `4A B9 04` | encoded | `04:B94A` | `07:BEDD` | Advance the sequence. |
| `07:BF04` | `67 B9 04` | encoded | `04:B967` | `07:BF03` | Select sequence $0A. |
| `07:BF0D` | `C9 E1 3F` | encoded | `3F:E1C9` | `07:BF0C` | Call $3F:E1C9 which dispatches by +$02. |
| `07:BF11` | `4A B9 04` | encoded | `04:B94A` | `07:BF10` | Advance the sequence. |
| `07:BF1A` | `CF D8 04` | encoded | `04:D8CF` | `07:BF19` | Compare stage with $0C. |
| `07:BF28` | `28 D9 02` | encoded | `02:D928` | `07:BF27` | Clear words at +$00, +$02 and +$0E. |
| `07:BF2D` | `E1 D8 04` | encoded | `04:D8E1` | `07:BF2C` | Request checkpoint one and transition $80 via $04:D8E1. |
| `07:BF51` | `67 B9 04` | encoded | `04:B967` | `07:BF50` | Select sequence $0A. |
| `07:BF7D` | `C9 E1 3F` | encoded | `3F:E1C9` | `07:BF7C` | Run the shared defeat dispatcher. |
| `07:BF86` | `6C D7 02` | encoded | `02:D76C` | `07:BF85` | Apply acceleration and movement. |
| `07:BF8A` | `F7 C0 04` | encoded | `04:C0F7` | `07:BF89` | Refresh terrain flags. |
| `07:BF9E` | `67 B9 04` | encoded | `04:B967` | `07:BF9D` | Select sequence zero. |
| `07:BFB0` | `4A B9 04` | encoded | `04:B94A` | `07:BFAF` | Advance the sequence. |
| `07:BFB4` | `36 D6 02` | encoded | `02:D636` | `07:BFB3` | Refresh display eligibility. |
| `07:BFC3` | `67 B9 04` | encoded | `04:B967` | `07:BFC2` | Select sequence $09. |
| `07:BFC9` | `36 D6 02` | encoded | `02:D636` | `07:BFC8` | Run display processing with X8. |
| `07:BFD8` | `67 B9 04` | encoded | `04:B967` | `07:BFD7` | Select sequence $0B. |
| `07:BFF4` | `4A B9 04` | encoded | `04:B94A` | `07:BFF3` | Advance the sequence. |
| `07:BFF8` | `36 D6 02` | encoded | `02:D636` | `07:BFF7` | Refresh display eligibility. |
| `07:C003` | `67 B9 04` | encoded | `04:B967` | `07:C002` | Select sequence $0A. |
| `07:C00B` | `8E D7 02` | encoded | `02:D78E` | `07:C00A` | Integrate both axes even on expiry. |
| `07:C00F` | `4A B9 04` | encoded | `04:B94A` | `07:C00E` | Advance the sequence. |
| `07:C013` | `36 D6 02` | encoded | `02:D636` | `07:C012` | Refresh display eligibility. |
| `07:C01C` | `19 BF` | `07` | `07:BF19` | `07:C01B` | On completion jump to the stage-dependent exit. |
| `07:C01F` | `C9 E1 3F` | encoded | `3F:E1C9` | `07:C01E` | Run the shared defeat dispatcher. |
| `07:C023` | `8E D7 02` | encoded | `02:D78E` | `07:C022` | Integrate both axes. |
| `07:C027` | `4A B9 04` | encoded | `04:B94A` | `07:C026` | Advance the sequence. |
| `07:BCF5` | `23 C0` | `06` | `06:C023` | `07:BCF4` | Initial terrain descriptor literal stored at +$20 for DBR $06 relative reads. |
| `07:BE98` | `23 C0` | `06` | `06:C023` | `07:BE97` | Jump restores the same descriptor pointer for $04:C0F7. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DD1A

Type 3 ID dispatch with actor direct page.

```asm
; Source    M   X   Instruction       Interpretation
80:DD1A  16   8   SEP #$20          ; SEP normalizes the M16 path from $DD10 and M8 path from $DCF0. Both use X8.
80:DD1C   8   8   LDA #$80
80:DD1E   8   8   TRB $0E           ; Clear bit 7 of +$0E before dispatch.
80:DD20   8   8   LDA $0A           ; Fetch the table-local ID.
80:DD22   8   8   ASL A             ; Double $15 to $2A.
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Fetch the bank-$80 word at $FA59.
```

### 80:FB70

Bridge for type 3 ID $15.

```asm
; Source    M   X   Instruction       Interpretation
80:FB70   8   8   JSL $07BC3A       ; Call $07:BC3A with M8/X8 and actor D unchanged.
80:FB74   8   8   RTS               ; Return to the pool scan.
```

### 07:BC3A

Main mode offsets $00 through $0C.

```asm
; Source    M   X   Instruction       Interpretation
07:BC3A   8   8   LDX $01           ; Load +$01 without scaling.
07:BC3C   8   8   JSR ($BC40,X)     ; JSR by mode. Handlers return by RTS.
07:BC3F   8   8   RTL               ; Return long to the bridge.
```

### 07:BC4E

Mode $04 switches to defeat.

```asm
; Source    M   X   Instruction       Interpretation
07:BC4E   8   8   LDA #$0C
07:BC50   8   8   STA $01           ; Set mode $0C.
07:BC52   8   8   STZ $02           ; Reset action and step without clearing +$3C here.
07:BC54   8   8   STZ $03
07:BC56   8   8   RTS
```

### 07:BC57

Modes $06, $08 and $0A restore active processing.

```asm
; Source    M   X   Instruction       Interpretation
07:BC57   8   8   LDA #$02
07:BC59   8   8   STA $01           ; Write mode $02 and preserve action and step.
07:BC5B   8   8   RTS
```

### 07:BC5C

Mode $00 dispatches three entrance phases.

```asm
; Source    M   X   Instruction       Interpretation
07:BC5C   8   8   LDX $02           ; Use +$02 as a byte displacement.
07:BC5E   8   8   JMP ($BC61,X)     ; Tail-dispatch via $BC61.
```

### 07:BC67

Test rematch before completion.

```asm
; Source    M   X   Instruction       Interpretation
07:BC67   8   8   JSL $04D8CF       ; Compare $1FAE with stage $0C.
07:BC6B   8   8   BEQ $07:BC75      ; Rematches bypass the ownership test.
07:BC6D   8   8   BIT $1FBE         ; BIT maps bit 6 of $1FBE to V.
07:BC70   8   8   BVC $07:BC75      ; A clear bit enters setup.
07:BC72   8   8   JMP $BF15         ; A set bit skips straight to exit selection.
```

### 07:BC75

Start the encounter and conditionally request setup.

```asm
; Source    M   X   Instruction       Interpretation
07:BC75   8   8   LDA #$02
07:BC77   8   8   STA $02           ; Advance to the busy wait.
07:BC79   8   8   JSL $04D1CA       ; Apply the shared player lock.
07:BC7D   8   8   LDA #$58
07:BC7F   8   8   JSL $00850F       ; Submit a command.
07:BC83   8   8   LDA $001F39
07:BC87   8   8   BEQ $07:BC8F      ; Zero skips the optional command.
07:BC89   8   8   LDA #$27
07:BC8B   8   8   JSL $0084BC       ; Submit the gated command.
07:BC8F   8   8   JSL $04D8CF       ; Repeat the stage comparison.
07:BC93   8   8   BEQ $07:BC9E      ; Stage $0C skips the following request.
07:BC95   8   8   LDA #$05
07:BC97   8   8   STA $1F18         ; Set request $05.
07:BC9A   8   8   JSL $00B1DC       ; Start the shared request service.
07:BC9E   8   8   RTS
```

### 07:BC9F

Wait for $0040 then override generic initialization.

```asm
; Source    M   X   Instruction       Interpretation
07:BC9F   8   8   LDA $0040
07:BCA2   8   8   BNE $07:BC9E      ; Return while busy.
07:BCA4   8   8   JSL $02E15C       ; Load actor defaults via the $06:E28E five-byte records.
07:BCA8   8   8   STZ $01           ; Reset main mode.
07:BCAA   8   8   LDA #$04
07:BCAC   8   8   STA $02           ; Choose entrance phase $04 and clear +$03.
07:BCAE   8   8   STZ $03
07:BCB0   8   8   STZ $3E           ; Clear the same byte twice. +$3F is untouched by these writes.
07:BCB2   8   8   STZ $3E
07:BCB4   8   8   LDA $11
07:BCB6   8   8   AND #$0E
07:BCB8   8   8   STA $10           ; Save +$11 bits 1 through 3.
07:BCBA   8   8   LDA #$05
07:BCBC   8   8   STA $26           ; Set contact damage to five.
07:BCBE   8   8   STZ $27           ; Begin with zero HP.
07:BCC0   8   8   LDA #$09
07:BCC2   8   8   STA $28           ; Override the receiver with $09.
07:BCC4   8   8   LDA #$04
07:BCC6   8   8   STA $12           ; Set parameter +$12 to four.
07:BCC8   8   8   STZ $38           ; Reset the blink countdown.
```

### 07:BCCA

Initialize world position and publish actor D.

```asm
; Source    M   X   Instruction       Interpretation
07:BCCA   8   8   REP #$21          ; Clear carry and widen A, keeping X8.
07:BCCC  16   8   LDA #$00D0
07:BCCF  16   8   LDX $1FAE
07:BCD2  16   8   CPX #$0C
07:BCD4  16   8   BNE $07:BCD9      ; Use $D0 unless stage $0C selects $C0.
07:BCD6  16   8   LDA #$00C0
07:BCD9  16   8   STA $0000         ; Use absolute scratch, distinct from slot +$00.
07:BCDC  16   8   LDA $1E5D
07:BCDF  16   8   AND #$1F00
07:BCE2  16   8   CLC
07:BCE3  16   8   ADC $0000
07:BCE6  16   8   STA $05           ; X = (camera X AND $1F00) + offset.
07:BCE8  16   8   LDA $1E60
07:BCEB  16   8   AND #$1F00
07:BCEE  16   8   STA $08           ; Y = camera Y AND $1F00.
07:BCF0  16   8   STZ $1A           ; Clear both movement words.
07:BCF2  16   8   STZ $1C
07:BCF4  16   8   LDA #$C023
07:BCF7  16   8   STA $20           ; Store literal $C023 in +$20.
07:BCF9  16   8   TDC
07:BCFA  16   8   STA $1F1F         ; Publish D at $1F1F.
07:BCFD  16   8   SEP #$20          ; Return to byte A.
```

### 07:BCFF

Initialize the entrance and continue in the same update.

```asm
; Source    M   X   Instruction       Interpretation
07:BCFF   8   8   LDA #$40
07:BD01   8   8   STA $1E           ; Set +$1E to $40.
07:BD03   8   8   LDA #$03
07:BD05   8   8   JSL $04B967       ; Select sequence $03.
07:BD09   8   8   LDA #$14
07:BD0B   8   8   STA $34           ; Seed the descent gate with 20.
```

### 07:BD0D

Entrance phase $04 dispatches eight steps.

```asm
; Source    M   X   Instruction       Interpretation
07:BD0D   8   8   LDX $03           ; Use +$03 as a raw offset.
07:BD0F   8   8   JSR ($BD17,X)     ; JSR through $BD17. The last step can return M16.
```

### 07:BD12

Shared display pass after the entrance step.

```asm
; Source    M   X   Instruction       Interpretation
07:BD12   8   8   JSL $02D636       ; The regular M8 return and exceptional M16 return from $BE01 both reach $02:D636, which begins REP #$20 and returns M8.
07:BD16   8   8   RTS
```

### 07:BD27

Start descent.

```asm
; Source    M   X   Instruction       Interpretation
07:BD27   8   8   LDA #$02
07:BD29   8   8   STA $03           ; Advance to step $02.
07:BD2B   8   8   REP #$20
07:BD2D  16   8   LDA #$FE00
07:BD30  16   8   STA $1C           ; Write the signed vertical movement word $FE00.
07:BD32  16   8   SEP #$20          ; Restore M8.
07:BD34   8   8   RTS
```

### 07:BD35

Integrate, test terrain and saturate the delay at zero.

```asm
; Source    M   X   Instruction       Interpretation
07:BD35   8   8   JSL $02D78E       ; Apply movement on both axes without gravity.
07:BD39   8   8   JSL $04C0F7       ; Update terrain flags.
07:BD3D   8   8   LDA $2B
07:BD3F   8   8   AND #$04
07:BD41   8   8   BEQ $07:BD55      ; Skip the transition without floor bit 2.
07:BD43   8   8   LDA $34
07:BD45   8   8   BNE $07:BD55      ; Test the old timer. Earliest transition is the 21st descent call.
07:BD47   8   8   STZ $1C           ; Clear both vertical bytes.
07:BD49   8   8   STZ $1D
07:BD4B   8   8   LDA #$0D
07:BD4D   8   8   JSL $04B967       ; Select sequence $0D.
07:BD51   8   8   LDA #$08
07:BD53   8   8   STA $03           ; Jump to step $08 without reseeding +$34.
07:BD55   8   8   DEC $34
07:BD57   8   8   BPL $07:BD5B      ; Leave nonnegative decrements alone.
07:BD59   8   8   INC $34           ; Undo the decrement from zero to $FF.
07:BD5B   8   8   JSL $04B94A       ; Advance the sequence.
07:BD5F   8   8   RTS
```

### 07:BD60

Alternate sign-gated entrance step.

```asm
; Source    M   X   Instruction       Interpretation
07:BD60   8   8   BIT $0F
07:BD62   8   8   BPL $07:BD6E      ; A clear sign only advances the sequence.
07:BD64   8   8   LDA #$02
07:BD66   8   8   JSL $04B967       ; Select sequence $02.
07:BD6A   8   8   LDA #$06
07:BD6C   8   8   STA $03           ; Advance to $06.
07:BD6E   8   8   JSL $04B94A       ; Run the sequence update.
07:BD72   8   8   RTS
```

### 07:BD73

Alternate entry into the wait step.

```asm
; Source    M   X   Instruction       Interpretation
07:BD73   8   8   BIT $0F
07:BD75   8   8   BPL $07:BD85      ; Wait for +$0F bit 7.
07:BD77   8   8   LDA #$08
07:BD79   8   8   STA $03           ; Advance to $08.
07:BD7B   8   8   LDA #$10
07:BD7D   8   8   JSL $04B967       ; Select sequence $10.
07:BD81   8   8   LDA #$14
07:BD83   8   8   STA $34           ; Seed 20 here, unlike the floor branch.
07:BD85   8   8   JSL $04B94A       ; Advance the sequence.
07:BD89   8   8   RTS
```

### 07:BD8A

Step $08 counts down modulo 256.

```asm
; Source    M   X   Instruction       Interpretation
07:BD8A   8   8   DEC $34           ; Zero wraps to $FF on the direct landing route.
07:BD8C   8   8   BNE $07:BD9C      ; Hold until the decrement reaches zero.
07:BD8E   8   8   LDA #$0A
07:BD90   8   8   STA $03           ; Advance to $0A.
07:BD92   8   8   LDA #$0B
07:BD94   8   8   JSL $04B967       ; Select sequence $0B.
07:BD98   8   8   LDA #$3C
07:BD9A   8   8   STA $34           ; Seed 60.
07:BD9C   8   8   RTS
```

### 07:BD9D

Wait 60 calls.

```asm
; Source    M   X   Instruction       Interpretation
07:BD9D   8   8   DEC $34
07:BD9F   8   8   BNE $07:BDAB      ; Return on nonzero.
07:BDA1   8   8   LDA #$0C
07:BDA3   8   8   STA $03           ; Select step $0C.
07:BDA5   8   8   LDA #$02
07:BDA7   8   8   JSL $04B967       ; Select sequence $02.
07:BDAB   8   8   RTS
```

### 07:BDAC

Gate health fill on sequence bit 6.

```asm
; Source    M   X   Instruction       Interpretation
07:BDAC   8   8   BIT $0F
07:BDAE   8   8   BVC $07:BDB8      ; Wait while V is clear.
07:BDB0   8   8   LDA #$0E
07:BDB2   8   8   STA $03           ; Advance to $0E.
07:BDB4   8   8   LDA #$02
07:BDB6   8   8   STA $34           ; Set a two-call divider.
07:BDB8   8   8   JSL $04B94A       ; Advance the sequence.
07:BDBC   8   8   RTS
```

### 07:BDBD

Fill low seven HP bits on alternate calls.

```asm
; Source    M   X   Instruction       Interpretation
07:BDBD   8   8   DEC $34
07:BDBF   8   8   BNE $07:BE01      ; Nonzero jumps directly to RTS at $BE01 in M8.
07:BDC1   8   8   LDA #$02
07:BDC3   8   8   STA $34           ; Reload two.
07:BDC5   8   8   LDA $27
07:BDC7   8   8   AND #$7F
07:BDC9   8   8   CMP #$20
07:BDCB   8   8   BEQ $07:BDD9      ; Equality with 32 ends the fill before incrementing.
07:BDCD   8   8   INC A
07:BDCE   8   8   ORA #$80
07:BDD0   8   8   STA $27           ; Write incremented HP with bit 7 set.
07:BDD2   8   8   LDA #$15
07:BDD4   8   8   JSL $018000       ; Request a command for this increment.
07:BDD8   8   8   RTS
```

### 07:BDD9

On the next divider expiry after 32 HP, activate.

```asm
; Source    M   X   Instruction       Interpretation
07:BDD9   8   8   LDA #$02
07:BDDB   8   8   STA $01           ; Choose main mode $02.
07:BDDD   8   8   STZ $02           ; Clear action and step, selecting the empty action.
07:BDDF   8   8   STZ $03
07:BDE1   8   8   JSL $04D1EF       ; Request player release, conditional on $09DA equal to $1E.
07:BDE5   8   8   LDA #$00
07:BDE7   8   8   JSL $04B967       ; Select sequence zero.
07:BDEB   8   8   LDA $001F39
07:BDEF   8   8   BEQ $07:BDF7      ; Skip the optional command on zero.
07:BDF1   8   8   LDA #$1A
07:BDF3   8   8   JSL $0084BC       ; Submit the gated command.
```

### 07:BDF7

Store the horizontal reference and return M16 on this path.

```asm
; Source    M   X   Instruction       Interpretation
07:BDF7   8   8   REP #$21          ; Widen A and clear carry.
07:BDF9  16   8   LDA $1E5D
07:BDFC  16   8   ADC #$0010
07:BDFF  16   8   STA $36           ; Save camera X plus $10.
07:BE01  16   8   RTS               ; The short return itself is width-independent.
```

### 07:BE02

Mode $02 handles action, contact, weapon result, blink and display.

```asm
; Source    M   X   Instruction       Interpretation
07:BE02   8   8   JSL $04D8D5       ; Masked player HP zero sets +$30 to one.
07:BE06   8   8   LDA $10
07:BE08   8   8   TSB $11           ; Restore saved attribute bits.
07:BE0A   8   8   LDX $02
07:BE0C   8   8   JSR ($BE5E,X)     ; Dispatch by +$02.
07:BE0F   8   8   JSL $04CB31       ; Process contact first.
07:BE13   8   8   LDA $09FF
07:BE16   8   8   BNE $07:BE1C      ; Raw player HP zero sets +$30 after contact.
07:BE18   8   8   LDA #$01
07:BE1A   8   8   STA $30
07:BE1C   8   8   JSL $04CB74       ; Weapon scan masks HP and gates on +$30 and +$0E.
07:BE20   8   8   BEQ $07:BE37      ; Zero bypasses hit handling.
07:BE22   8   8   LDA #$21
07:BE24   8   8   JSL $018000       ; Request a hit command.
07:BE28   8   8   LDA $1F2F
07:BE2B   8   8   STA $3E           ; Save the shared result from $1F2F.
07:BE2D   8   8   LDA $27
07:BE2F   8   8   AND #$7F
07:BE31   8   8   BEQ $07:BE3F      ; Zero masked HP on a hit selects defeat.
07:BE33   8   8   LDA #$3C
07:BE35   8   8   STA $38           ; Set blink to 60 before decrementing this update.
07:BE37   8   8   JSR $C02B         ; Apply blink logic.
07:BE3A   8   8   JSL $02D636       ; Refresh display eligibility.
07:BE3E   8   8   RTS
```

### 07:BE3F

Lethal result bypasses blink.

```asm
; Source    M   X   Instruction       Interpretation
07:BE3F   8   8   LDA #$40
07:BE41   8   8   TRB $11           ; Clear bit 6.
07:BE43   8   8   LDA $1F2D
07:BE46   8   8   TSB $11           ; Merge $1F2D into attributes.
07:BE48   8   8   LDA #$0C
07:BE4A   8   8   STA $01           ; Set mode $0C and reset +$02, +$03, +$3C and +$3D.
07:BE4C   8   8   STZ $02
07:BE4E   8   8   STZ $03
07:BE50   8   8   STZ $3C
07:BE52   8   8   STZ $3D
07:BE54   8   8   LDA #$01
07:BE56   8   8   STA $1F1D         ; Write one to the global defeat latch.
07:BE59   8   8   JSL $02D636       ; Keep the display pass on this update.
07:BE5D   8   8   RTS
```

### 07:BE62

Empty action $00.

```asm
; Source    M   X   Instruction       Interpretation
07:BE62   8   8   RTS               ; Return to contact processing without local movement.
```

### 07:BE63

Action $02 dispatches a jump sequence.

```asm
; Source    M   X   Instruction       Interpretation
07:BE63   8   8   LDX $03           ; Load step.
07:BE65   8   8   JMP ($BE68,X)     ; Tail-dispatch the three bank-local words at $BE68.
```

### 07:BE6E

Begin the jump.

```asm
; Source    M   X   Instruction       Interpretation
07:BE6E   8   8   LDA #$02
07:BE70   8   8   STA $03           ; Advance to step $02 before moving.
```

### 07:BE72

Choose signed horizontal velocity using M16 BIT.

```asm
; Source    M   X   Instruction       Interpretation
07:BE72   8   8   REP #$20          ; Widen A only.
07:BE74  16   8   LDA #$0040
07:BE77  16   8   TRB $11           ; Clear bit 6 of +$11.
07:BE79  16   8   LDA $05
07:BE7B  16   8   SEC
07:BE7C  16   8   SBC $09DD
07:BE7F  16   8   BPL $07:BE86      ; Keep clear on a nonnegative actor X minus player X.
07:BE81  16   8   LDA #$0040
07:BE84  16   8   TSB $11           ; Set bit 6 on negative.
07:BE86  16   8   LDA #$0100
07:BE89  16   8   BIT $10           ; In M16, V sees bit 6 of +$11, the high byte at +$10.
07:BE8B  16   8   BVC $07:BE90      ; Keep $0100 if clear, otherwise use $FF00.
07:BE8D  16   8   LDA #$FF00
07:BE90  16   8   STA $1A           ; Store horizontal velocity.
07:BE92  16   8   LDA #$0221
07:BE95  16   8   STA $1C           ; Use vertical velocity $0221.
07:BE97  16   8   LDA #$C023
07:BE9A  16   8   STA $20           ; Restore terrain pointer $C023.
07:BE9C  16   8   SEP #$20          ; Restore M8.
```

### 07:BE9E

Select a sequence then fall through.

```asm
; Source    M   X   Instruction       Interpretation
07:BE9E   8   8   LDA #$0A
07:BEA0   8   8   JSL $04B967       ; Select sequence $0A.
```

### 07:BEA4

Accelerate and give the floor test precedence.

```asm
; Source    M   X   Instruction       Interpretation
07:BEA4   8   8   LDA #$40
07:BEA6   8   8   STA $1E           ; Set acceleration $40.
07:BEA8   8   8   JSL $02D76C       ; Subtract acceleration from vertical velocity then integrate both axes.
07:BEAC   8   8   JSL $04C0F7       ; Refresh terrain flags.
07:BEB0   8   8   LDA $2B
07:BEB2   8   8   AND #$04
07:BEB4   8   8   BEQ $07:BEC0      ; No floor bit leads to a wall test.
07:BEB6   8   8   STZ $1C           ; Zero vertical velocity on landing.
07:BEB8   8   8   STZ $1D
07:BEBA   8   8   LDA #$04
07:BEBC   8   8   STA $03           ; Select step $04.
07:BEBE   8   8   BRA $07:BECA      ; Skip the wall path this update.
```

### 07:BEC0

Wall handling and common update.

```asm
; Source    M   X   Instruction       Interpretation
07:BEC0   8   8   LDA $2B
07:BEC2   8   8   AND #$03
07:BEC4   8   8   BEQ $07:BECA      ; Both low bits clear leave horizontal movement intact.
07:BEC6   8   8   STZ $1A           ; Clear horizontal velocity on side contact.
07:BEC8   8   8   STZ $1B
07:BECA   8   8   JSL $04B94A       ; Advance the sequence.
07:BECE   8   8   RTS
```

### 07:BECF

Jump recovery.

```asm
; Source    M   X   Instruction       Interpretation
07:BECF   8   8   LDA $0F
07:BED1   8   8   BPL $07:BEDD      ; Wait for bit 7 of +$0F.
07:BED3   8   8   STZ $02           ; Return to action zero with step zero.
07:BED5   8   8   STZ $03
07:BED7   8   8   LDA #$09
07:BED9   8   8   JSL $04B967       ; Select sequence $09.
07:BEDD   8   8   JSL $04B94A       ; Advance the sequence.
07:BEE1   8   8   RTS
```

### 07:BEE2

Mode $0C dispatches defeat.

```asm
; Source    M   X   Instruction       Interpretation
07:BEE2   8   8   LDX $3C           ; Index by +$3C.
07:BEE4   8   8   JSR ($BEE8,X)     ; Call one of four handlers through $BEE8.
07:BEE7   8   8   RTS
```

### 07:BEF0

Reset shared sequence storage.

```asm
; Source    M   X   Instruction       Interpretation
07:BEF0   8   8   STZ $34           ; Clear +$34 and +$3D.
07:BEF2   8   8   STZ $3D
07:BEF4   8   8   STZ $00CB         ; Clear global bytes $CB through $CD.
07:BEF7   8   8   STZ $00CC
07:BEFA   8   8   STZ $00CD
07:BEFD   8   8   LDA #$02
07:BEFF   8   8   STA $3C           ; Set +$3C to two.
07:BF01   8   8   LDA #$0A
07:BF03   8   8   JSL $04B967       ; Select sequence $0A.
07:BF07   8   8   RTS
```

### 07:BF08

Wait for completion.

```asm
; Source    M   X   Instruction       Interpretation
07:BF08   8   8   LDA $34
07:BF0A   8   8   BMI $07:BF15      ; Bit 7 of +$34 skips the service and finishes.
07:BF0C   8   8   JSL $3FE1C9       ; Call $3F:E1C9 which dispatches by +$02.
07:BF10   8   8   JSL $04B94A       ; Advance the sequence.
07:BF14   8   8   RTS
```

### 07:BF15

Select exit and continue immediately.

```asm
; Source    M   X   Instruction       Interpretation
07:BF15   8   8   LDA #$04
07:BF17   8   8   STA $3C           ; Set +$3C to four.
```

### 07:BF19

Ordinary exit and common cleanup.

```asm
; Source    M   X   Instruction       Interpretation
07:BF19   8   8   JSL $04D8CF       ; Compare stage with $0C.
07:BF1D   8   8   BEQ $07:BF2C      ; Rematches branch to separate bookkeeping.
07:BF1F   8   8   LDA #$FF
07:BF21   8   8   STA $1FBE         ; Mark $1FBE with $FF.
07:BF24   8   8   INC $1F36         ; Increment the transition byte.
07:BF27   8   8   JSL $02D928       ; Clear words at +$00, +$02 and +$0E.
07:BF2B   8   8   RTS
```

### 07:BF2C

Rematch exit.

```asm
; Source    M   X   Instruction       Interpretation
07:BF2C   8   8   JSL $04D8E1       ; Request checkpoint one and transition $80 via $04:D8E1.
07:BF30   8   8   LDA #$01
07:BF32   8   8   TSB $1FDA         ; Set bit zero at $1FDA without replacing other bits.
07:BF35   8   8   BRA $07:BF27      ; Rejoin common cleanup.
```

### 07:BF37

Alternate defeat path indexed by +$3D.

```asm
; Source    M   X   Instruction       Interpretation
07:BF37   8   8   LDX $3D           ; Load alternate step.
07:BF39   8   8   JMP ($BF3C,X)     ; Tail-dispatch seven words at $BF3C.
```

### 07:BF4A

Reverse horizontal velocity and prime the alternate path.

```asm
; Source    M   X   Instruction       Interpretation
07:BF4A   8   8   LDA #$02
07:BF4C   8   8   STA $3D           ; Select step two.
07:BF4E   8   8   LDA #$0A
07:BF50   8   8   JSL $04B967       ; Select sequence $0A.
07:BF54   8   8   REP #$20
07:BF56  16   8   LDA $1A
07:BF58  16   8   EOR #$FFFF
07:BF5B  16   8   INC A
07:BF5C  16   8   STA $1A           ; Negate the horizontal word.
07:BF5E  16   8   STZ $1C           ; Clear vertical velocity.
07:BF60  16   8   SEP #$20
07:BF62   8   8   STZ $1F           ; Clear +$1F and set +$1E to $40.
07:BF64   8   8   LDA #$40
07:BF66   8   8   STA $1E
07:BF68   8   8   LDA #$01
07:BF6A   8   8   STA $1F1D         ; Assert the defeat latch.
```

### 07:BF6D

Wait on a nonzero shared action.

```asm
; Source    M   X   Instruction       Interpretation
07:BF6D   8   8   LDA $02
07:BF6F   8   8   BEQ $07:BF7C      ; A zero action invokes the shared service.
07:BF71   8   8   LDA #$04
07:BF73   8   8   STA $3D           ; Select step four.
07:BF75   8   8   LDA #$01
07:BF77   8   8   STA $1F1D         ; Assert the defeat latch.
07:BF7A   8   8   BRA $07:BF81      ; Execute the movement step immediately.
```

### 07:BF7C

Alternate shared service wait.

```asm
; Source    M   X   Instruction       Interpretation
07:BF7C   8   8   JSL $3FE1C9       ; Run the shared defeat dispatcher.
07:BF80   8   8   RTS
```

### 07:BF81

Move until floor contact and test sides independently.

```asm
; Source    M   X   Instruction       Interpretation
07:BF81   8   8   LDA #$FF
07:BF83   8   8   STA $2F           ; Write $FF to +$2F.
07:BF85   8   8   JSL $02D76C       ; Apply acceleration and movement.
07:BF89   8   8   JSL $04C0F7       ; Refresh terrain flags.
07:BF8D   8   8   LDA $2B
07:BF8F   8   8   AND #$04
07:BF91   8   8   BEQ $07:BFA5      ; Without floor continue to the side check.
07:BF93   8   8   STZ $1C           ; Zero vertical velocity.
07:BF95   8   8   STZ $1D
07:BF97   8   8   LDA #$06
07:BF99   8   8   STA $3D           ; Select step six.
07:BF9B   8   8   LDA #$00
07:BF9D   8   8   JSL $04B967       ; Select sequence zero.
07:BFA1   8   8   LDA #$1E
07:BFA3   8   8   STA $3A           ; Start a 30-call delay.
07:BFA5   8   8   LDA $2B
07:BFA7   8   8   AND #$03
07:BFA9   8   8   BEQ $07:BFAF      ; No side contact skips the horizontal reset.
07:BFAB   8   8   STZ $1A           ; Zero horizontal velocity.
07:BFAD   8   8   STZ $1B
07:BFAF   8   8   JSL $04B94A       ; Advance the sequence.
07:BFB3   8   8   JSL $02D636       ; Refresh display eligibility.
07:BFB7   8   8   RTS
```

### 07:BFB8

Delay for 30 calls.

```asm
; Source    M   X   Instruction       Interpretation
07:BFB8   8   8   DEC $3A
07:BFBA   8   8   BNE $07:BFC6      ; Nonzero skips the transition.
07:BFBC   8   8   LDA #$08
07:BFBE   8   8   STA $3D           ; Set step $08.
07:BFC0   8   8   LDA #$09
07:BFC2   8   8   JSL $04B967       ; Select sequence $09.
07:BFC6   8   8   SEP #$10
07:BFC8   8   8   JSL $02D636       ; Run display processing with X8.
07:BFCC   8   8   RTS
```

### 07:BFCD

Start signed drift when sequence bit 7 sets.

```asm
; Source    M   X   Instruction       Interpretation
07:BFCD   8   8   LDA $0F
07:BFCF   8   8   BPL $07:BFF3      ; A clear sign skips drift setup.
07:BFD1   8   8   LDA #$0A
07:BFD3   8   8   STA $3D           ; Select step $0A.
07:BFD5   8   8   LDA #$0B
07:BFD7   8   8   JSL $04B967       ; Select sequence $0B.
07:BFDB   8   8   REP #$20
07:BFDD  16   8   STZ $1C           ; Clear vertical velocity.
07:BFDF  16   8   LDA #$0010
07:BFE2  16   8   BIT $10
07:BFE4  16   8   BVC $07:BFE9      ; BIT reads +$11 bit 6 via the M16 operand at +$10.
07:BFE6  16   8   LDA #$FFF0
07:BFE9  16   8   STA $1A           ; Store $0010 or $FFF0.
07:BFEB  16   8   SEP #$20
07:BFED   8   8   LDA #$3C
07:BFEF   8   8   STA $3A           ; Set the delay to 60.
07:BFF1   8   8   SEP #$10
07:BFF3   8   8   JSL $04B94A       ; Advance the sequence.
07:BFF7   8   8   JSL $02D636       ; Refresh display eligibility.
07:BFFB   8   8   RTS
```

### 07:BFFC

Drift and change step on the sixtieth call.

```asm
; Source    M   X   Instruction       Interpretation
07:BFFC   8   8   DEC $3A
07:BFFE   8   8   BNE $07:C00A      ; Nonzero skips the change.
07:C000   8   8   LDA #$0A
07:C002   8   8   JSL $04B967       ; Select sequence $0A.
07:C006   8   8   LDA #$0C
07:C008   8   8   STA $3D           ; Set step $0C.
07:C00A   8   8   JSL $02D78E       ; Integrate both axes even on expiry.
07:C00E   8   8   JSL $04B94A       ; Advance the sequence.
07:C012   8   8   JSL $02D636       ; Refresh display eligibility.
07:C016   8   8   RTS
```

### 07:C017

Final alternate step tests +$34.

```asm
; Source    M   X   Instruction       Interpretation
07:C017   8   8   LDA $34
07:C019   8   8   BPL $07:C01E      ; While bit 7 is clear continue the shared sequence.
07:C01B   8   8   JMP $BF19         ; On completion jump to the stage-dependent exit.
```

### 07:C01E

Alternate service and drift tail.

```asm
; Source    M   X   Instruction       Interpretation
07:C01E   8   8   JSL $3FE1C9       ; Run the shared defeat dispatcher.
07:C022   8   8   JSL $02D78E       ; Integrate both axes.
07:C026   8   8   JSL $04B94A       ; Advance the sequence.
07:C02A   8   8   RTS
```

### 07:C02B

Blink saved bits during the active countdown.

```asm
; Source    M   X   Instruction       Interpretation
07:C02B   8   8   LDA $38
07:C02D   8   8   BEQ $07:C046      ; Zero returns immediately.
07:C02F   8   8   LDA $10
07:C031   8   8   TSB $11           ; Merge saved bits into +$11.
07:C033   8   8   LDA $09CC
07:C036   8   8   LSR A
07:C037   8   8   LSR A
07:C038   8   8   BCC $07:C03E      ; After two shifts carry holds bit 1 of $09CC. Clear skips masking.
07:C03A   8   8   LDA #$0E
07:C03C   8   8   TRB $11           ; Clear attribute bits 1 through 3.
07:C03E   8   8   DEC $38           ; Decrement once per call.
07:C040   8   8   BNE $07:C046      ; Nonzero retains this phase.
07:C042   8   8   LDA $10
07:C044   8   8   TSB $11           ; Restore saved bits on the last call.
07:C046   8   8   RTS
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `EnemyExtractor/Cpu65816.cs`
- `docs/bosses/encounters/X3-BlastHornet.md`
- `docs/levels/native-stage-variants.md`

## Open questions

- No runtime trace establishes identity, entry conditions or parity. Neighbor $14 goes through $80:FA57 and $80:FB6B to the independent $07:BB2A. No $15 literal or $02:D8A7 allocation was found from there through $07:BC39.
- The only direct JSL to $07:BC3A found was the assigned bridge. Three literal $15 stores to $000A,X follow calls to $02:D859 ($07:EDBE and $07:FACD, $1818 pool) or $02:D8DE ($07:F4F4, $1318 pool). No immediate $15 load of A, X or Y within 130 bytes of the $02:D8A7 call sites established a type 3 creator. Table-driven allocation, mutations and alternate entry paths remain possible.
- No local transition to entrance step $04, action $02 or defeat path $06 was established. Their table words show available behavior only. No external writer, stage dependency or exact callback latency has been proven.
- No graphics, audio, dynamic damage amounts or animation durations are inferred. Completion and actor ownership require separate runtime validation in each host.

# X3 — Vile lift boarding edges and falling projectiles

X3 USA, SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. The fifteen physical streams contain only two type 3 ID $31 rows. Stage $09 rows 15 and 60 at $3C:F038 and $3C:F18F select shafts 0 and 1. Both native event rows have packed flags 4 and match the two original_object entries in the level package. The controller replaces the integer X of each event, (1104,1696) and (3664,1184), with 1152 and 3712 respectively. BaseEngine.AddVileLift and VileLift.OnPostSpawn make the same correction. Volt Catfish power selects the initial wait. Even an unpowered lift tests both decks for standing contact and has already requested its projectile controller. The countdown checks only the selected deck until expiry. On the 96th countdown visit the lift selects ascent and probes both decks. A rider on either deck delays the first motion to the next visit. A miss already moves 384 subpixels upward. The ascent tests home Y minus integer Y against 826 before integration. On reaching the threshold the lift selects the stopped state but a missed standing check executes one last movement. For a zero starting fraction, 551 integrations reach home minus 826.5. With no rider on the stop visit, the final position is home minus 828. With a rider it remains home minus 826.5. Across all 256 initial fractions, the first threshold sample is 826 or 827 integer pixels above home. The extra step always gives 828 integer pixels. VileLift.Advance omits both conditional steps. X3LiftImportTests checks the state after dismounting but samples height before the final call. ID $16 in the eight-slot projectile pool is a two-stage hazard. The stationary subtype 0 periodically creates subtype 1 above the player, with randomized camera-relative X. These falling objects check the player, weapons, the linked lift and terrain. Neither the lift initialization nor AddVileLift in the inspected C# requests this controller. The native spawner uses its initial shaft anchor for admission. The falling child follows a raw address for the moving lift test. A full pool can therefore suppress the entire generator at initialization or just one later drop.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Lift direct page, 64 bytes | +$01 | 1 | Even mode offset into six words. | `04:E054`, `04:E070`, `04:E0D1` |
| Lift direct page, 64 bytes | +$02 | 1 | States 0 waiting, 2 starting, 4 rising and 6 stationary. | `04:E072`, `04:E0C5`, `04:E0F0`, `04:E12B`, `04:E15C` |
| Lift direct page, 64 bytes | +$05 | 2 | Integer shaft X, independent of the original camera marker. | `04:E07D`, `04:E196`, `04:C082` |
| Lift direct page, 64 bytes | +$08 | 2 | Integer lift Y. Motion leaves fractional residue at +$07. | `04:E088`, `04:E13C`, `04:E19B`, `04:C08E` |
| Lift direct page, 64 bytes | +$0B | 1 | Observed shaft index 0 or 1, doubled for the word table. | `04:E074` |
| Lift direct page, 64 bytes | +$12 | 1 | Submission class 6. | `04:E06C` |
| Lift direct page, 64 bytes | +$1C | 2 | Vertical speed zero then positive 384 subpixels in native upward convention. | `04:E07F`, `04:E125` |
| Lift direct page, 64 bytes | +$20 | 2 | Active deck descriptor offset in bank $06. | `04:E086`, `04:E1B5` |
| Lift direct page, 64 bytes | +$22 | 2 | Previous integer X before body dispatch. | `80:DD14`, `04:C085` |
| Lift direct page, 64 bytes | +$24 | 2 | Previous integer Y before body dispatch. | `80:DD18`, `04:C091` |
| Lift direct page, 64 bytes | +$2C | 1 | Reset to $80 for each probe. Standing sets bit 0. | `04:E10B`, `04:E111`, `04:E1C2`, `04:E1C8`, `04:E1D4`, `04:E1DA` |
| Lift direct page, 64 bytes | +$2C | 2 | The shared resolver sets bit zero with a word TSB, leaving neighboring bits intact. | `04:C021` |
| Lift direct page, 64 bytes | +$34 | 1 | Countdown loaded with 96 on boarding, decremented on later visits. | `04:E0FA`, `04:E101` |
| Lift direct page, 64 bytes | +$35 | 2 | Initial Y used as the ascent reference even after losing contact. | `04:E08A`, `04:E139` |
| Lift direct page, 64 bytes | +$37 | 1 | Current descriptor flag. Zero lower, one upper. Toggled only on a failed first standing check. | `04:E092`, `04:E1A7`, `04:E1BD` |
| Lift direct page, 64 bytes | +$3E | 1 | One-byte clear at lift retirement. A generator stores its separate link in its own record. | `04:E0E2` |
| Projectile $16 direct page, 64 bytes | +$00 | 1 | Activity. Generator initialization sets bit 6 in addition to reservation. | `04:E17A`, `3F:EFE5`, `3F:F0D1` |
| Projectile $16 direct page, 64 bytes | +$01 | 1 | Even mode. Cleanup runs on a subsequent dispatch. | `3F:EFBB`, `3F:EFCF`, `3F:F0BD`, `3F:F0C4` |
| Projectile $16 direct page, 64 bytes | +$02 | 1 | Action zero generates, 2 falls and 4 suppresses impact effects on retirement. | `3F:EFEB`, `3F:F016`, `3F:F03E`, `3F:F048`, `3F:F0BF`, `3F:F0C6` |
| Projectile $16 direct page, 64 bytes | +$03 | 1 | Extra explosion flag set by a nonzero weapon response. | `3F:EFD1`, `3F:F06E`, `3F:F0B3`, `3F:F0B9` |
| Projectile $16 direct page, 64 bytes | +$05 | 2 | Fixed shaft X for the stationary generator. New hazards use camera left plus 80, 93, 106, 119, 132, 145, 158 or 171. | `04:E198`, `02:DAAB`, `3F:F0F7`, `3F:F172` |
| Projectile $16 direct page, 64 bytes | +$08 | 2 | Original lift Y for the generator. A falling child starts 128 pixels above the player. | `04:E19D`, `3F:F138`, `3F:F101`, `3F:F187` |
| Projectile $16 direct page, 64 bytes | +$0A | 1 | Both roles use ID $16 in the projectile directory. | `04:E17F`, `3F:F0D6` |
| Projectile $16 direct page, 64 bytes | +$0B | 1 | Generator 0 or falling hazard 1. The initializer doubles this byte. | `04:E191`, `3F:EFD3`, `3F:F0ED` |
| Projectile $16 direct page, 64 bytes | +$0E | 1 | Submission byte after the falling object's current draw check. | `80:DCB7`, `3F:F092` |
| Projectile $16 direct page, 64 bytes | +$1C | 2 | Signed velocity -1024 in upward convention, giving four pixels down. | `3F:F005` |
| Projectile $16 direct page, 64 bytes | +$20 | 2 | Offset $D3BB in bank $06 for a centered contact and terrain pair. | `3F:F00C` |
| Projectile $16 direct page, 64 bytes | +$26 | 1 | Contact damage 1. | `3F:EFF8` |
| Projectile $16 direct page, 64 bytes | +$27 | 1 | Initial HP 3 on subtype 1. | `3F:EFF4` |
| Projectile $16 direct page, 64 bytes | +$28 | 1 | Receiver 1 on the generator, 3 on falling objects. | `3F:EFE9`, `3F:EFFE` |
| Projectile $16 direct page, 64 bytes | +$34 | 1 | First check after one visit. Repeat every visit while gated, otherwise use the delay table. | `3F:EFE1`, `3F:F07B`, `3F:F08B`, `3F:F119` |
| Projectile $16 direct page, 64 bytes | +$3E | 2 | Direct-page address of the original lift in both projectile roles. | `04:E1A1`, `3F:F104`, `3F:F106`, `3F:F16C` |
| Low WRAM | $1FC0 | 1 | Bit 6 selects powered waiting versus stationary support on initialization. | `04:E097` |
| Low WRAM | $09DD | 2 | Player integer X used for admission and integer carry. | `02:DAA7`, `04:C08B` |
| Low WRAM | $09E0 | 2 | Player integer Y used for admission, falling Y and carry. | `3F:F13B`, `3F:F0FA`, `04:C097` |
| Low WRAM | $09D7 | 1 | High generator byte used independently by delay and script selection. | `3F:F110`, `3F:F120` |
| Low WRAM | $1E5D | 2 | Camera left used for the hazard's horizontal position. | `3F:F162` |
| Data bank $06 | $C51E | 10 | Lower deck. Both five-byte records have center (0,+28) and half-extents (32,6). | `04:E083`, `04:E1AD` |
| Data bank $06 | $C528 | 10 | Upper deck. Both records have center (0,-30) and the same half-extents. | `04:E1B2` |
| Data bank $06 | $C532 | 4 | Two little-endian shaft X words selected by the placed subtypes. | `04:E07A` |
| Data bank $06 | $D3C5 | 4 | Delay bytes 30, 45, 60 and 90. | `3F:F116` |
| Data bank $06 | $D3C9 | 8 | Selector bytes indexed by the three low bits of the upper random byte. | `3F:F126` |
| Data bank $06 | $D3D1 | 16 | Eight X displacement words 80 through 171 in steps of 13. | `3F:F166` |
| Data bank $06 | $D3BB | 10 | Two centered five-byte records, each with X and Y half-extents 8. The falling actor loads this offset explicitly. | `3F:F009`, `3F:F00C` |
| Data bank $06 | $E37E | 5 | The shared initializer selects set $72 and lookup index $62, followed by contact byte 1, HP byte 1 and receiver zero. Deck contact then uses the separate support routine. | `04:E066` |
| Projectile $16 direct page, 64 bytes | +$10 | 1 | Saved flags $29 for subtype 1. The generator itself sets no saved flags here. | `3F:F0E8` |
| Projectile $16 direct page, 64 bytes | +$11 | 1 | Subtype zero copies lift flags. A new falling object uses $29 instead. | `04:E18E`, `3F:F0E5` |
| Projectile $16 direct page, 64 bytes | +$16 | 1 | The generator inherits the set. Falling objects explicitly select $7F. | `04:E189`, `3F:F0E0` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FA91` | `FC FB` | `80` | `80:FBFC` | `80:DD24` | Type 3 directory word for ID $31 at base $FA2F plus $62. |
| `80:F904` | `A7 F9` | `80` | `80:F9A7` | `80:DCBD` | Projectile $16 selects base $F8D8 plus $2C. |
| `04:E05A` | `66 E0` | `04` | `04:E066` | `04:E056` | Offset $00. Initialize the shaft. |
| `04:E05C` | `C1 E0` | `04` | `04:E0C1` | `04:E056` | Offset $02. Submit and dispatch. |
| `04:E05E` | `DE E0` | `04` | `04:E0DE` | `04:E056` | Offset $04. Release the shaft. |
| `04:E060` | `B0 E0` | `04` | `04:E0B0` | `04:E056` | Offset $06. Rejoin ordinary mode. |
| `04:E062` | `B6 E0` | `04` | `04:E0B6` | `04:E056` | Offset $08. Second ordinary re-entry. |
| `04:E064` | `BC E0` | `04` | `04:E0BC` | `04:E056` | Offset $0A. Delegate auxiliary handling. |
| `04:E0D6` | `E9 E0` | `04` | `04:E0E9` | `04:E0C7` | Offset $00. Wait for a rider. |
| `04:E0D8` | `01 E1` | `04` | `04:E101` | `04:E0C7` | Offset $02. Count down on one deck. |
| `04:E0DA` | `37 E1` | `04` | `04:E137` | `04:E0C7` | Offset $04. Check distance before rising. |
| `04:E0DC` | `68 E1` | `04` | `04:E168` | `04:E0C7` | Offset $06. Offer support without motion. |
| `3F:EFC1` | `CD EF` | `3F` | `3F:EFCD` | `3F:EFBD` | Offset $00. Initialize by subtype. |
| `3F:EFC3` | `3E F0` | `3F` | `3F:F03E` | `3F:EFBD` | Offset $02. Dispatch the current action. |
| `3F:EFC5` | `48 F0` | `3F` | `3F:F048` | `3F:EFBD` | Offset $04. Process release. |
| `3F:EFC7` | `1C F0` | `3F` | `3F:F01C` | `3F:EFBD` | Offset $06. Conditional auxiliary route. |
| `3F:EFC9` | `33 F0` | `3F` | `3F:F033` | `3F:EFBD` | Offset $08. Set release and still update. |
| `3F:EFCB` | `39 F0` | `3F` | `3F:F039` | `3F:EFBD` | Offset $0A. Delegate auxiliary handling. |
| `3F:EFDB` | `DF EF` | `3F` | `3F:EFDF` | `3F:EFD7` | Offset $00. Generator subtype 0. |
| `3F:EFDD` | `EE EF` | `3F` | `3F:EFEE` | `3F:EFD7` | Offset $02. Falling subtype 1. |
| `3F:F044` | `7B F0` | `3F` | `3F:F07B` | `3F:F040` | Offset $00. Admission and countdown. |
| `3F:F046` | `8E F0` | `3F` | `3F:F08E` | `3F:F040` | Offset $02. Move, test impact and queue retirement. |
| `80:D9BC` | `59 DC` | `80` | `80:DC59` | `80:D9BB` | Enter the projectile loop before visiting enemies. |
| `80:D9D6` | `C0 DC` | `80` | `80:DCC0` | `80:D9D5` | The shaft can create a generator after the current projectile scan has finished. |
| `80:FBFD` | `54 E0 04` | encoded | `04:E054` | `80:FBFC` | Call the lift with D identifying the current $40-byte slot. |
| `04:E067` | `5C E1 02` | encoded | `02:E15C` | `04:E066` | Generic initializer restores byte registers. ID $31 selects $06:E37E using a five-byte stride from $E28E. |
| `04:E095` | `72 E1` | `04` | `04:E172` | `04:E094` | Attempt one projectile generator allocation before looking at power. |
| `04:E0C2` | `36 D6 02` | encoded | `02:D636` | `04:E0C1` | A failed window test clears the submission byte. There is no conditional return here. |
| `04:E0CB` | `4A B9 04` | encoded | `04:B94A` | `04:E0CA` | Advance the script after its state action. |
| `04:E0E5` | `17 D9 02` | encoded | `02:D917` | `04:E0E4` | The release service clears a nonzero marker in bank $7E and frees the slot. It leaves word indices. |
| `04:E0EA` | `C0 E1` | `04` | `04:E1C0` | `04:E0E9` | Try the current deck, then the other if there was no standing contact. |
| `04:E0FD` | `7F C0 04` | encoded | `04:C07F` | `04:E0FC` | Apply any integer displacement to the player. |
| `04:E106` | `7F C0 04` | encoded | `04:C07F` | `04:E105` | Transfer displacement before this countdown contact check. |
| `04:E10E` | `AE BF 04` | encoded | `04:BFAE` | `04:E10D` | Probe only the current descriptor, without the fallback switch. |
| `04:E12E` | `C0 E1` | `04` | `04:E1C0` | `04:E12D` | Retry both decks on this transition. |
| `04:E133` | `7F C0 04` | encoded | `04:C07F` | `04:E132` | Standing contact calls the carry helper and returns before motion on this visit. |
| `04:E147` | `C0 E1` | `04` | `04:E1C0` | `04:E146` | Below the threshold try either deck. |
| `04:E14C` | `7F C0 04` | encoded | `04:C07F` | `04:E14B` | Add the current minus saved integer position to the player before integration. |
| `04:E150` | `8E D7 02` | encoded | `02:D78E` | `04:E14F` | Apply signed motion even on a miss dispatched from the startup or arrival branch. |
| `04:E15F` | `C0 E1` | `04` | `04:E1C0` | `04:E15E` | Try both decks. |
| `04:E164` | `7F C0 04` | encoded | `04:C07F` | `04:E163` | A rider suppresses the extra integration at the stop. |
| `04:E169` | `C0 E1` | `04` | `04:E1C0` | `04:E168` | State 6 retains deck contact regardless of how it was entered. |
| `04:E16E` | `7F C0 04` | encoded | `04:C07F` | `04:E16D` | The stationary path has no integration. |
| `04:E175` | `DE D8 02` | encoded | `02:D8DE` | `04:E174` | The projectile allocator returns Z set with a word X on success. |
| `04:E1C5` | `AE BF 04` | encoded | `04:BFAE` | `04:E1C4` | Enter the player contact service. |
| `04:E1D0` | `A7 E1` | `04` | `04:E1A7` | `04:E1CF` | Toggle the descriptor and the selection byte. |
| `04:E1D7` | `AE BF 04` | encoded | `04:BFAE` | `04:E1D6` | Check again using the other deck. |
| `04:BFC8` | `5C CC 04` | encoded | `04:CC5C` | `04:BFC7` | Test inclusive descriptor overlap. |
| `80:DC66` | `A9 DC` | `80` | `80:DCA9` | `80:DC65` | Snapshot prior coordinates before projectile dispatch. |
| `80:F9A8` | `BB EF 3F` | encoded | `3F:EFBB` | `80:F9A7` | Subtype 0 and subtype 1 share this bridge. |
| `3F:F019` | `1C F1` | `3F` | `3F:F11C` | `3F:F018` | Choose one of the script selectors through a random draw. |
| `3F:F059` | `C0 D9 02` | encoded | `02:D9C0` | `3F:F058` | Request small-effect fragments with four distinct parameters. |
| `3F:F073` | `E0 D6 04` | encoded | `04:D6E0` | `3F:F072` | Request a small explosion. |
| `3F:F077` | `33 D9 02` | encoded | `02:D933` | `3F:F076` | Release through the projectile cleanup routine. |
| `3F:F080` | `2E F1` | `3F` | `3F:F12E` | `3F:F07F` | Test player coordinates against the original generator anchor. |
| `3F:F085` | `C9 F0` | `3F` | `3F:F0C9` | `3F:F084` | Request one falling object. |
| `3F:F088` | `0C F1` | `3F` | `3F:F10C` | `3F:F087` | Redraw the cooldown even when the projectile pool rejected the request. |
| `3F:F08F` | `36 D6 02` | encoded | `02:D636` | `3F:F08E` | A falling object submits before moving. |
| `3F:F097` | `8E D7 02` | encoded | `02:D78E` | `3F:F096` | Integrate the downward velocity. |
| `3F:F09B` | `31 CB 04` | encoded | `04:CB31` | `3F:F09A` | Player or vehicle contact is tested first. |
| `3F:F0A1` | `74 CB 04` | encoded | `04:CB74` | `3F:F0A0` | Then check weapons. |
| `3F:F0A7` | `6A F1` | `3F` | `3F:F16A` | `3F:F0A6` | Test the moving lift through the inherited address. |
| `3F:F0AC` | `F7 C0 04` | encoded | `04:C0F7` | `3F:F0AB` | Test terrain last. |
| `3F:F0CC` | `DE D8 02` | encoded | `02:D8DE` | `3F:F0CB` | Search the eight-slot pool again. |
| `3F:F0F4` | `52 F1` | `3F` | `3F:F152` | `3F:F0F3` | Return a word X coordinate in A. |
| `3F:F10D` | `35 BE 04` | encoded | `04:BE35` | `3F:F10C` | Advance the generator after an eligible attempt. |
| `3F:F11D` | `35 BE 04` | encoded | `04:BE35` | `3F:F11C` | The falling initializer consumes another draw. |
| `3F:F131` | `99 DA 02` | encoded | `02:DA99` | `3F:F130` | Require -80 through +79 horizontal displacement relative to the original shaft. |
| `3F:F155` | `35 BE 04` | encoded | `04:BE35` | `3F:F154` | Advance the generator and use its returned low byte. |
| `04:E07B` | `32 C5` | `06` | `06:C532` | `04:E07A` | Inherited DBR $06. Read a shaft center from data bank $06. |
| `04:E084` | `1E C5` | `06` | `06:C51E` | `04:E083` | Inherited DBR $06. Immediate descriptor offset loaded before storing +$20. |
| `04:E1AE` | `1E C5` | `06` | `06:C51E` | `04:E1AD` | Inherited DBR $06. A previous upper deck switches to the lower. |
| `04:E1B3` | `28 C5` | `06` | `06:C528` | `04:E1B2` | Inherited DBR $06. Load the upper descriptor ten bytes after the lower. |
| `3F:F00A` | `BB D3` | `06` | `06:D3BB` | `3F:F009` | Inherited DBR $06. Immediate descriptor offset loaded before storing +$20. |
| `3F:F117` | `C5 D3` | `06` | `06:D3C5` | `3F:F116` | Inherited DBR $06. Four unscaled bytes in bank $06 select the delay. |
| `3F:F127` | `C9 D3` | `06` | `06:D3C9` | `3F:F126` | Inherited DBR $06. Choose the selector from a byte table in data bank $06. |
| `3F:F167` | `D1 D3` | `06` | `06:D3D1` | `3F:F166` | Inherited DBR $06. The eight offsets are 80 plus 13 times the index. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D9B1

On ordinary scheduler passes, the projectile pool runs before the lift.

```asm
; Source    M   X   Instruction       Interpretation
80:D9B1   8   8   LDA $1F26
80:D9B4   8   8   BEQ $80:D9BB      ; A zero restriction byte selects the ordinary projectile scan.
80:D9B6   8   8   JSR $DC7B         ; Restricted path for the same pool.
80:D9B9   8   8   BRA $80:D9BE
```

### 80:D9BB

Enter the projectile loop before visiting enemies.

```asm
; Source    M   X   Instruction       Interpretation
80:D9BB   8   8   JSR $DC59         ; Enter the projectile loop before visiting enemies.
80:D9BE   8   8   LDX $1F28         ; A separate pool is processed between the two scans.
80:D9C1   8   8   BEQ $80:D9C8
80:D9C3   8   8   JSR $DAC2
80:D9C6   8   8   BRA $80:D9CB
```

### 80:D9C8

Ordinary intermediate pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D9C8   8   8   JSR $DAA0         ; Ordinary intermediate pass.
80:D9CB   8   8   LDA $1F27         ; Check the enemy pass restriction.
80:D9CE   8   8   BEQ $80:D9D5
80:D9D0   8   8   JSR $DCE2         ; Restricted enemy route.
80:D9D3   8   8   BRA $80:D9D8
```

### 80:D9D5

The shaft can create a generator after the current projectile scan has finished.

```asm
; Source    M   X   Instruction       Interpretation
80:D9D5   8   8   JSR $DCC0         ; The shaft can create a generator after the current projectile scan has finished.
```

### 80:DD10

The ordinary enemy pass saves whole-pixel position and doubles the selector.

```asm
; Source    M   X   Instruction       Interpretation
80:DD10   8   8   REP #$20
80:DD12  16   8   LDA $05
80:DD14  16   8   STA $22           ; Store the prior X at +$22.
80:DD16  16   8   LDA $08
80:DD18  16   8   STA $24           ; Store the prior Y at +$24.
80:DD1A  16   8   SEP #$20          ; Select byte A. The ordinary caller already selected byte indices.
80:DD1C   8   8   LDA #$80
80:DD1E   8   8   TRB $0E           ; Clear only the fresh submission bit.
80:DD20   8   8   LDA $0A           ; Load type 3 selector $31 for the lift.
80:DD22   8   8   ASL A
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Word $FA91 in the program bank resolves to the long-call bridge.
```

### 80:FBFC

Type 3 selector $31 enters the lift in bank $04.

```asm
; Source    M   X   Instruction       Interpretation
80:FBFC   8   8   JSL $04E054       ; Call the lift with D identifying the current $40-byte slot.
80:FC00   8   8   RTS               ; Return to the enemy scan.
```

### 04:E054

Index the six lift modes with an even byte offset.

```asm
; Source    M   X   Instruction       Interpretation
04:E054   8   8   LDX $01           ; Read the raw mode.
04:E056   8   8   JSR ($E05A,X)     ; Index the bank-$04 word table directly.
04:E059   8   8   RTL               ; Return to the bridge after the selected handler returns.
```

### 04:E066

Initialize a shaft and run its ordinary or auxiliary mode.

```asm
; Source    M   X   Instruction       Interpretation
04:E066   8   8   JSL $02E15C       ; Generic initializer restores byte registers. ID $31 selects $06:E37E using a five-byte stride from $E28E.
04:E06A   8   8   LDA #$06
04:E06C   8   8   STA $12           ; Priority class 6.
04:E06E   8   8   LDA #$02
04:E070   8   8   STA $01           ; Select ordinary mode 2.
04:E072   8   8   STZ $02           ; Start in waiting state zero.
04:E074   8   8   LDA $0B           ; Placement supplies shaft index 0 or 1.
04:E076   8   8   ASL A             ; Double it once as a byte. No explicit bounds check occurs here.
04:E077   8   8   TAY
04:E078   8   8   REP #$20
04:E07A  16   8   LDA $C532,Y       ; Read a shaft center from data bank $06.
04:E07D  16   8   STA $05           ; Replace integer X. Both observed markers gain 48 pixels.
04:E07F  16   8   STZ $1C           ; Zero native Y velocity.
04:E081  16   8   STZ $1A           ; Zero native X velocity.
04:E083  16   8   LDA #$C51E
04:E086  16   8   STA $20           ; Start with the lower deck descriptor at $06:C51E.
04:E088  16   8   LDA $08
04:E08A  16   8   STA $35           ; Store integral home Y, leaving the fractional byte unchanged.
04:E08C  16   8   SEP #$20
04:E08E   8   8   STZ $1F
04:E090   8   8   STZ $1E
04:E092   8   8   STZ $37           ; Descriptor selector zero means the lower deck is current.
04:E094   8   8   JSR $E172         ; Attempt one projectile generator allocation before looking at power.
04:E097   8   8   LDA $1FC0         ; Read the progress byte at initialization.
04:E09A   8   8   BIT #$40
04:E09C   8   8   BNE $04:E0A9      ; Bit 6 set retains waiting state zero.
04:E09E   8   8   LDA #$00
04:E0A0   8   8   JSL $04B967       ; Select script zero when the power condition is false.
04:E0A4   8   8   LDA #$06
04:E0A6   8   8   STA $02           ; Enter the stationary state also used after arriving at the top.
04:E0A8   8   8   RTS
```

### 04:E0A9

Powered entry selects script one.

```asm
; Source    M   X   Instruction       Interpretation
04:E0A9   8   8   LDA #$01          ; Powered entry selects script one.
04:E0AB   8   8   JSL $04B967       ; The lift now waits for standing contact.
04:E0AF   8   8   RTS
```

### 04:E0B0

Auxiliary offset 6 returns to mode 2 immediately.

```asm
; Source    M   X   Instruction       Interpretation
04:E0B0   8   8   LDA #$02          ; Auxiliary offset 6 returns to mode 2 immediately.
04:E0B2   8   8   STA $01
04:E0B4   8   8   BRA $04:E0C1      ; Join ordinary submission.
```

### 04:E0B6

Auxiliary offset 8 performs the same reset.

```asm
; Source    M   X   Instruction       Interpretation
04:E0B6   8   8   LDA #$02          ; Auxiliary offset 8 performs the same reset.
04:E0B8   8   8   STA $01
04:E0BA   8   8   BRA $04:E0C1      ; Join ordinary submission.
```

### 04:E0BC

Mode $0A calls the common auxiliary handler.

```asm
; Source    M   X   Instruction       Interpretation
04:E0BC   8   8   JSL $02DDF6       ; Mode $0A calls the common auxiliary handler.
04:E0C0   8   8   RTS
```

### 04:E0C1

A failed window test clears the submission byte. There is no conditional return here.

```asm
; Source    M   X   Instruction       Interpretation
04:E0C1   8   8   JSL $02D636       ; A failed window test clears the submission byte. There is no conditional return here.
04:E0C5   8   8   LDX $02
04:E0C7   8   8   JSR ($E0D6,X)     ; Dispatch the active state even offscreen.
04:E0CA   8   8   JSL $04B94A       ; Advance the script after its state action.
04:E0CE   8   8   RTS
```

### 04:E0CF

Local exit setter outside the traced paths.

```asm
; Source    M   X   Instruction       Interpretation
04:E0CF   8   8   LDA #$04
04:E0D1   8   8   STA $01           ; This setter selects cleanup, but the ordinary lift states have no observed edge to it.
04:E0D3   8   8   STZ $02
04:E0D5   8   8   RTS
```

### 04:E0DE

Explicit mode 4 release rearms the linked marker.

```asm
; Source    M   X   Instruction       Interpretation
04:E0DE   8   8   LDA $02
04:E0E0   8   8   BNE $04:E0E2      ; A zero displacement takes both outcomes to the same instruction.
04:E0E2   8   8   STZ $3E           ; Clear one byte of the lift record. The generator link is stored in a different record.
04:E0E4   8   8   JSL $02D917       ; The release service clears a nonzero marker in bank $7E and frees the slot. It leaves word indices.
```

### 04:E0E8

Return after the marker service.

```asm
; Source    M   X   Instruction       Interpretation
04:E0E8   8  16   RTS               ; The release path does not need another index before returning.
```

### 04:E0E9

Detect a rider and keep the selected deck latched during startup.

```asm
; Source    M   X   Instruction       Interpretation
04:E0E9   8   8   JSR $E1C0         ; Try the current deck, then the other if there was no standing contact.
04:E0EC   8   8   BNE $04:E100      ; Return on a double miss.
04:E0EE   8   8   LDA #$02
04:E0F0   8   8   STA $02           ; Enter countdown state 2.
04:E0F2   8   8   LDA #$02
04:E0F4   8   8   JSL $04B967       ; Select the motion script.
04:E0F8   8   8   LDA #$60
04:E0FA   8   8   STA $34           ; Set 96. The boarding visit does not debit it.
04:E0FC   8   8   JSL $04C07F       ; Apply any integer displacement to the player.
04:E100   8   8   RTS
```

### 04:E101

Spend one count before checking continued contact.

```asm
; Source    M   X   Instruction       Interpretation
04:E101   8   8   DEC $34           ; Spend one count before checking continued contact.
04:E103   8   8   BEQ $04:E120      ; On expiry skip the single-deck test.
04:E105   8   8   JSL $04C07F       ; Transfer displacement before this countdown contact check.
04:E109   8   8   LDA #$80
04:E10B   8   8   STA $2C           ; Set bit 7 and clear old contact bits.
04:E10D   8   8   JSL $04BFAE       ; Probe only the current descriptor, without the fallback switch.
04:E111   8   8   LDA $2C
04:E113   8   8   LSR A
04:E114   8   8   BCC $04:E117      ; A clear low bit cancels startup.
04:E116   8   8   RTS
```

### 04:E117

Re-enter the wait without changing the selected deck.

```asm
; Source    M   X   Instruction       Interpretation
04:E117   8   8   STZ $02           ; Re-enter the wait without changing the selected deck.
04:E119   8   8   LDA #$01
04:E11B   8   8   JSL $04B967       ; Restore selector 1.
04:E11F   8   8   RTS
```

### 04:E120

Load a signed 8.8 upward velocity on expiry.

```asm
; Source    M   X   Instruction       Interpretation
04:E120   8   8   REP #$20          ; Load a signed 8.8 upward velocity on expiry.
04:E122  16   8   LDA #$0180
04:E125  16   8   STA $1C           ; Positive $0180 is subtracted from the native fixed-point Y.
04:E127  16   8   SEP #$20
04:E129   8   8   LDA #$04
04:E12B   8   8   STA $02           ; Switch to ascent state 4.
04:E12D   8   8   JSR $E1C0         ; Retry both decks on this transition.
04:E130   8   8   BNE $04:E14F      ; A double miss goes to the integrator immediately.
04:E132   8   8   JSL $04C07F       ; Standing contact calls the carry helper and returns before motion on this visit.
04:E136   8   8   RTS
```

### 04:E137

Check traveled integer distance before each integration, including the arrival visit.

```asm
; Source    M   X   Instruction       Interpretation
04:E137   8   8   REP #$20
04:E139  16   8   LDA $35           ; Start with the original Y.
04:E13B  16   8   SEC
04:E13C  16   8   SBC $08           ; Subtract current integer Y.
04:E13E  16   8   SEC
04:E13F  16   8   SBC #$033A        ; Subtract 826. The next branch uses the word sign bit.
04:E142  16   8   SEP #$20
04:E144   8   8   BPL $04:E154      ; For ordinary shaft coordinates a nonnegative result enters the stop handler.
04:E146   8   8   JSR $E1C0         ; Below the threshold try either deck.
04:E149   8   8   BNE $04:E14F      ; No rider skips only the carry call.
04:E14B   8   8   JSL $04C07F       ; Carry before integrating. Unless another routine already changed the lift coordinates, this integer delta is zero.
04:E14F   8   8   JSL $02D78E       ; Apply signed motion even on a miss dispatched from the startup or arrival branch.
04:E153   8   8   RTS
```

### 04:E154

Select the stationary script.

```asm
; Source    M   X   Instruction       Interpretation
04:E154   8   8   LDA #$00          ; Select the stationary script.
04:E156   8   8   JSL $04B967
04:E15A   8   8   LDA #$06
04:E15C   8   8   STA $02           ; Set state 6 before the last standing test.
04:E15E   8   8   JSR $E1C0         ; Try both decks.
04:E161   8   8   BNE $04:E14F      ; With no rider integrate once more after selecting state 6. At zero starting fraction, final integer Y is 868 or 356.
04:E163   8   8   JSL $04C07F       ; Standing contact suppresses the extra step. At zero starting fraction, final integer Y is 869 or 357.
04:E167   8   8   RTS
```

### 04:E168

State 6 retains deck contact regardless of how it was entered.

```asm
; Source    M   X   Instruction       Interpretation
04:E168   8   8   JSR $E1C0         ; State 6 retains deck contact regardless of how it was entered.
04:E16B   8   8   BNE $04:E171      ; On a double miss stay put.
04:E16D   8   8   JSL $04C07F       ; The stationary path has no integration.
04:E171   8   8   RTS
```

### 04:E172

Reserve a projectile record for the unmoving generator.

```asm
; Source    M   X   Instruction       Interpretation
04:E172   8   8   REP #$10
04:E174   8  16   JSL $02D8DE       ; The projectile allocator returns Z set with a word X on success.
04:E178   8  16   BNE $04:E1A4      ; Failure skips all writes and is not retried by an ordinary lift state.
04:E17A   8  16   INC $0000,X       ; Mark the record active.
04:E17D   8  16   LDA #$16
04:E17F   8  16   STA $000A,X       ; Assign projectile ID $16, independent of the enemy and small-effect directories.
04:E182   8  16   LDA $18
04:E184   8  16   STA $0018,X       ; Copy the source lookup byte.
04:E187   8  16   LDA $16
04:E189   8  16   STA $0016,X       ; Copy the lift set identifier.
04:E18C   8  16   LDA $11
04:E18E   8  16   STA $0011,X       ; Copy the current flags.
04:E191   8  16   STZ $000B,X       ; Set subtype zero.
04:E194   8  16   REP #$20
04:E196  16  16   LDA $05
04:E198  16  16   STA $0005,X       ; Anchor at the corrected shaft center.
04:E19B  16  16   LDA $08
04:E19D  16  16   STA $0008,X       ; Copy the original integer Y. This is not continuously synchronized with the lift.
04:E1A0  16  16   TDC               ; Get the lift direct-page address.
04:E1A1  16  16   STA $003E,X       ; Put the lift address in the generator link.
04:E1A4  16  16   SEP #$30          ; Both allocation paths restore byte registers.
04:E1A6   8   8   RTS
```

### 04:E1A7

Try the second deck only if the first check did not set standing bit 0.

```asm
; Source    M   X   Instruction       Interpretation
04:E1A7   8   8   LDA $37           ; Read the current deck flag.
04:E1A9   8   8   REP #$20
04:E1AB  16   8   BEQ $04:E1B2      ; The zero test survives REP. Zero switches to the upper deck.
04:E1AD  16   8   LDA #$C51E        ; A previous upper deck switches to the lower.
04:E1B0  16   8   BRA $04:E1B5
```

### 04:E1B2

Load the upper descriptor ten bytes after the lower.

```asm
; Source    M   X   Instruction       Interpretation
04:E1B2  16   8   LDA #$C528        ; Load the upper descriptor ten bytes after the lower.
04:E1B5  16   8   STA $20           ; Replace the entire descriptor offset.
04:E1B7  16   8   SEP #$20
04:E1B9   8   8   LDA $37
04:E1BB   8   8   EOR #$01          ; Toggle the low bit rather than restoring a fixed order.
04:E1BD   8   8   STA $37           ; Persist this selection even if the second test will fail.
04:E1BF   8   8   RTS
```

### 04:E1C0

Try the second deck only if the first check did not set standing bit 0.

```asm
; Source    M   X   Instruction       Interpretation
04:E1C0   8   8   LDA #$80
04:E1C2   8   8   STA $2C           ; Initialize the contact byte to $80.
04:E1C4   8   8   JSL $04BFAE       ; Enter the player contact service.
04:E1C8   8   8   LDA $2C
04:E1CA   8   8   LSR A             ; Shift standing bit 0 into carry.
04:E1CB   8   8   BCC $04:E1CF      ; Switch only on a miss.
04:E1CD   8   8   BRA $04:E1DF      ; A standing hit returns immediately with zero.
```

### 04:E1CF

Toggle the descriptor and the selection byte.

```asm
; Source    M   X   Instruction       Interpretation
04:E1CF   8   8   JSR $E1A7         ; Toggle the descriptor and the selection byte.
04:E1D2   8   8   LDA #$80
04:E1D4   8   8   STA $2C           ; Clear prior contact results before the second attempt.
04:E1D6   8   8   JSL $04BFAE       ; Check again using the other deck.
04:E1DA   8   8   LDA $2C
04:E1DC   8   8   LSR A
04:E1DD   8   8   BCC $04:E1E2      ; Both misses return one.
04:E1DF   8   8   LDA #$00          ; Return zero with Z set for a standing rider.
04:E1E1   8   8   RTS
```

### 04:E1E2

Return one with Z clear otherwise.

```asm
; Source    M   X   Instruction       Interpretation
04:E1E2   8   8   LDA #$01          ; Return one with Z clear otherwise.
04:E1E4   8   8   RTS
```

### 04:BFAE

Standing checks use the player record and can be suppressed by vehicle or player state.

```asm
; Source    M   X   Instruction       Interpretation
04:BFAE   8   8   PHP
04:BFAF   8   8   SEP #$20
04:BFB1   8   8   REP #$10
04:BFB3   8  16   BIT $0CD3         ; Test the vehicle status byte.
04:BFB6   8  16   BVS $04:BFCD      ; Bit 6 bypasses player contact.
04:BFB8   8  16   LDA $0A3C
04:BFBB   8  16   BNE $04:BFCD      ; A nonzero player condition also suppresses contact.
04:BFBD   8  16   LDA $09FF
04:BFC0   8  16   AND #$7F
04:BFC2   8  16   BEQ $04:BFCD      ; Require at least one low-seven HP bit.
04:BFC4   8  16   LDX #$09D8        ; Select the player at $09D8.
04:BFC7   8  16   JSL $04CC5C       ; Test inclusive descriptor overlap.
04:BFCB   8  16   BCS $04:BFD0      ; Carry set proceeds to the shared displacement resolver.
04:BFCD   8  16   PLP               ; Restore caller status on a miss.
```

### 04:C016

The shallow vertical-overlap path distinguishes the top from the underside.

```asm
; Source    M   X   Instruction       Interpretation
04:C016  16  16   LDX #$0008
04:C019  16  16   LDY $0002         ; The signed overlap word identifies the side of the deck.
04:C01C  16  16   BPL $04:C046      ; The underside path bypasses the standing write.
04:C01E  16  16   LDA #$0001
04:C021  16  16   TSB $2C           ; OR bit 0 into the two-byte pair starting at the lift contact byte.
04:C023  16  16   LDA $0010
04:C026  16  16   CMP #$09D8        ; The player branch additionally clears the two words at $0A7F and $0A8C.
04:C029  16  16   BNE $04:C031
04:C02B  16  16   STZ $0A7F
04:C02E  16  16   STZ $0A8C
```

### 04:C07F

Carry uses the saved integer position before the lift moves.

```asm
; Source    M   X   Instruction       Interpretation
04:C07F   8   8   PHP
04:C080   8   8   REP #$20
04:C082  16   8   LDA $05
04:C084  16   8   SEC
04:C085  16   8   SBC $22           ; Subtract the saved X.
04:C087  16   8   CLC
04:C088  16   8   ADC $09DD
04:C08B  16   8   STA $09DD         ; Update player integer X.
04:C08E  16   8   LDA $08
04:C090  16   8   SEC
04:C091  16   8   SBC $24           ; Subtract the saved Y.
04:C093  16   8   CLC
04:C094  16   8   ADC $09E0
04:C097  16   8   STA $09E0         ; Update player integer Y. The ordinary shaft route generally has not yet integrated a new Y.
04:C09A  16   8   SEP #$20
04:C09C   8   8   PLP               ; Restore the caller status.
```

### 04:BFD0

Select the shallow vertical path from the overlap routine result.

```asm
; Source    M   X   Instruction       Interpretation
04:BFD0   8  16   REP #$20
04:BFD2  16  16   STX $0010         ; Keep the target address.
04:BFD5  16  16   TXY
04:BFD6  16  16   LDA $0005,Y
04:BFD9  16  16   SEC
04:BFDA  16  16   SBC $0022,Y
04:BFDD  16  16   STA $0008
04:BFE0  16  16   LDA $0006         ; Read the one-based vertical overlap.
04:BFE3  16  16   CMP #$0008
04:BFE6  16  16   BCC $04:C016      ; Values below eight reach the top or underside resolver. Deeper overlap uses the side path.
```

### 80:DC59

Walk the projectile pool in ascending slot order.

```asm
; Source    M   X   Instruction       Interpretation
80:DC59   8   8   REP #$20
80:DC5B  16   8   LDA #$1318        ; The first slot begins at $1318.
80:DC5E  16   8   TCD
80:DC5F  16   8   SEP #$30          ; Use byte registers for each active record.
80:DC61   8   8   LDA $00
80:DC63   8   8   BEQ $80:DC68
80:DC65   8   8   JSR $DCA9         ; Snapshot prior coordinates before projectile dispatch.
80:DC68   8   8   LDA $1F26
80:DC6B   8   8   BNE $80:DC96      ; A change in restriction can alter subsequent visits.
80:DC6D   8   8   REP #$21
80:DC6F  16   8   TDC
80:DC70  16   8   ADC #$0040        ; Step by 64 bytes.
80:DC73  16   8   CMP #$1518        ; Stop before $1518, giving eight records.
80:DC76  16   8   BCC $80:DC5E
80:DC78  16   8   SEP #$30
80:DC7A   8   8   RTS
```

### 80:DCA9

Construct the projectile selector index in bank $80.

```asm
; Source    M   X   Instruction       Interpretation
80:DCA9   8   8   REP #$20
80:DCAB  16   8   LDA $05
80:DCAD  16   8   STA $22           ; Cache integer X.
80:DCAF  16   8   LDA $08
80:DCB1  16   8   STA $24           ; Cache integer Y.
80:DCB3  16   8   SEP #$20
80:DCB5   8   8   LDA #$80
80:DCB7   8   8   TRB $0E           ; Clear only the previous high submission bit.
80:DCB9   8   8   LDA $0A
80:DCBB   8   8   ASL A
80:DCBC   8   8   TAX
80:DCBD   8   8   JMP ($F8D8,X)     ; Projectile $16 indexes $F904 in this table.
```

### 80:F9A7

Enter the separate projectile controller in bank $3F.

```asm
; Source    M   X   Instruction       Interpretation
80:F9A7   8   8   JSL $3FEFBB       ; Subtype 0 and subtype 1 share this bridge.
80:F9AB   8   8   RTS               ; Return to the projectile loop.
```

### 3F:EFBB

Use the raw even mode byte to index six program-bank words.

```asm
; Source    M   X   Instruction       Interpretation
3F:EFBB   8   8   LDX $01
3F:EFBD   8   8   JSR ($EFC1,X)     ; Dispatch this projectile slot.
3F:EFC0   8   8   RTL               ; Return to the shared bridge.
```

### 3F:EFCD

Initialize the projectile record by subtype.

```asm
; Source    M   X   Instruction       Interpretation
3F:EFCD   8   8   LDA #$02
3F:EFCF   8   8   STA $01           ; Select ordinary mode 2.
3F:EFD1   8   8   STZ $03           ; Clear the secondary impact flag.
3F:EFD3   8   8   LDA $0B
3F:EFD5   8   8   ASL A             ; Double the subtype, unlike the mode and active state offsets.
3F:EFD6   8   8   TAX
3F:EFD7   8   8   JSR ($EFDB,X)     ; The lift supplies 0 and its generator supplies 1.
3F:EFDA   8   8   RTS
```

### 3F:EFDF

Generator initialization, falling actor initialization and auxiliary modes.

```asm
; Source    M   X   Instruction       Interpretation
3F:EFDF   8   8   LDA #$01
3F:EFE1   8   8   STA $34           ; The first generator check occurs one active visit after initialization.
3F:EFE3   8   8   LDA #$40
3F:EFE5   8   8   TSB $00           ; Set flag $40 in the activity byte.
3F:EFE7   8   8   LDA #$01
3F:EFE9   8   8   STA $28           ; Install receiver 1 for the generator.
3F:EFEB   8   8   STZ $02           ; Active offset zero is the generator loop.
3F:EFED   8   8   RTS
```

### 3F:EFEE

Subtype one begins here.

```asm
; Source    M   X   Instruction       Interpretation
3F:EFEE   8   8   LDA #$04          ; Subtype one begins here.
3F:EFF0   8   8   STA $12           ; Set submission class 4.
3F:EFF2   8   8   LDA #$03
3F:EFF4   8   8   STA $27           ; Initialize falling object HP to 3.
3F:EFF6   8   8   LDA #$01
3F:EFF8   8   8   STA $26           ; Contact damage is 1.
3F:EFFA   8   8   STZ $30
3F:EFFC   8   8   LDA #$03
3F:EFFE   8   8   STA $28           ; Use receiver 3.
3F:F000   8   8   REP #$20
3F:F002  16   8   LDA #$FC00
3F:F005  16   8   STA $1C           ; Native $FC00 gives four pixels downward per movement visit.
3F:F007  16   8   STZ $1A           ; Horizontal velocity is zero.
3F:F009  16   8   LDA #$D3BB
3F:F00C  16   8   STA $20           ; Use the centered descriptor in bank $06.
3F:F00E  16   8   SEP #$20
3F:F010   8   8   STZ $1F
3F:F012   8   8   STZ $1E           ; Clear the last of the two acceleration bytes.
3F:F014   8   8   LDA #$02
3F:F016   8   8   STA $02           ; Active offset 2 is the falling path.
3F:F018   8   8   JSR $F11C         ; Choose one of the script selectors through a random draw.
3F:F01B   8   8   RTS
```

### 3F:F01C

Auxiliary mode 6 distinguishes generator and falling subtype.

```asm
; Source    M   X   Instruction       Interpretation
3F:F01C   8   8   LDA $0B           ; Auxiliary mode 6 distinguishes generator and falling subtype.
3F:F01E   8   8   BEQ $3F:F02D
3F:F020   8   8   LDA $33
3F:F022   8   8   BMI $3F:F028
3F:F024   8   8   DEC $30
3F:F026   8   8   BNE $3F:F03E      ; A nonzero timer can still reach the active update.
3F:F028   8   8   JSL $02DB3F       ; Delegate the expired or negative case.
3F:F02C   8   8   RTS
```

### 3F:F02D

A generator resets mode 2 first.

```asm
; Source    M   X   Instruction       Interpretation
3F:F02D   8   8   LDA #$02          ; A generator resets mode 2 first.
3F:F02F   8   8   STA $01
3F:F031   8   8   BRA $3F:F03E      ; Join the active pass.
```

### 3F:F033

Auxiliary mode 8 requests mode 4 but still runs the current action.

```asm
; Source    M   X   Instruction       Interpretation
3F:F033   8   8   LDA #$04          ; Auxiliary mode 8 requests mode 4 but still runs the current action.
3F:F035   8   8   STA $01
3F:F037   8   8   BRA $3F:F03E      ; Continue to active dispatch.
```

### 3F:F039

Auxiliary mode $0A delegates to common code.

```asm
; Source    M   X   Instruction       Interpretation
3F:F039   8   8   JSL $02DDF6       ; Auxiliary mode $0A delegates to common code.
3F:F03D   8   8   RTS
```

### 3F:F03E

Index the active table without doubling again.

```asm
; Source    M   X   Instruction       Interpretation
3F:F03E   8   8   LDX $02           ; Index the active table without doubling again.
3F:F040   8   8   JSR ($F044,X)     ; Two action words precede cleanup.
3F:F043   8   8   RTS
```

### 3F:F048

Resolve pending exits or run one generator or falling visit.

```asm
; Source    M   X   Instruction       Interpretation
3F:F048   8   8   LDA $02
3F:F04A   8   8   BNE $3F:F076      ; A nonzero action skips the impact requests, including an offscreen retirement.
3F:F04C   8   8   LDA #$02
3F:F04E   8   8   STA $0000
3F:F051   8   8   LDA #$2D
3F:F053   8   8   STA $0001
3F:F056   8   8   LDA #$02
3F:F058   8   8   JSL $02D9C0       ; Request small-effect fragments with four distinct parameters.
3F:F05C   8   8   LDA #$03
3F:F05E   8   8   JSL $02D9C0
3F:F062   8   8   LDA #$06
3F:F064   8   8   JSL $02D9C0
3F:F068   8   8   LDA #$07
3F:F06A   8   8   JSL $02D9C0       ; Final fragment request. Each request can independently fail.
3F:F06E   8   8   LDA $03
3F:F070   8   8   BEQ $3F:F076      ; Only the extra weapon-impact flag selects the explosion request.
3F:F072   8   8   JSL $04D6E0       ; Request a small explosion.
3F:F076   8   8   JSL $02D933       ; Release through the projectile cleanup routine.
3F:F07A   8   8   RTS
```

### 3F:F07B

The generator decrements a byte before checking admission.

```asm
; Source    M   X   Instruction       Interpretation
3F:F07B   8   8   DEC $34           ; The generator decrements a byte before checking admission.
3F:F07D   8   8   BNE $3F:F08D      ; Nonzero waits without sampling the player.
3F:F07F   8   8   JSR $F12E         ; Test player coordinates against the original generator anchor.
3F:F082   8   8   BNE $3F:F08B      ; A failed position test skips the random cooldown.
3F:F084   8   8   JSR $F0C9         ; Request one falling object.
3F:F087   8   8   JSR $F10C         ; Redraw the cooldown even when the projectile pool rejected the request.
3F:F08A   8   8   RTS
```

### 3F:F08B

Increment the expired counter to one so admission is rechecked next visit.

```asm
; Source    M   X   Instruction       Interpretation
3F:F08B   8   8   INC $34           ; Increment the expired counter to one so admission is rechecked next visit.
3F:F08D   8   8   RTS
```

### 3F:F08E

A falling object submits before moving.

```asm
; Source    M   X   Instruction       Interpretation
3F:F08E   8   8   JSL $02D636       ; Submit before moving. The common window is [-32,288) in X and [-32,256) in Y, relative to the camera.
3F:F092   8   8   LDA $0E
3F:F094   8   8   BEQ $3F:F0C2      ; Retirement outside the draw window skips all remaining contact checks.
3F:F096   8   8   JSL $02D78E       ; Integrate the downward velocity.
3F:F09A   8   8   JSL $04CB31       ; Player or vehicle contact is tested first.
3F:F09E   8   8   BNE $3F:F0B3      ; Nonzero selects an ordinary impact.
3F:F0A0   8   8   JSL $04CB74       ; Then check weapons.
3F:F0A4   8   8   BNE $3F:F0B7      ; A nonzero weapon response selects the additional explosion.
3F:F0A6   8   8   JSR $F16A         ; Test the moving lift through the inherited address.
3F:F0A9   8   8   BNE $3F:F0B3
3F:F0AB   8   8   JSL $04C0F7       ; Test terrain last.
3F:F0AF   8   8   AND #$7F          ; Mask the returned accumulator, without a new load from the stored contact flags.
3F:F0B1   8   8   BEQ $3F:F0C1      ; Zero continues falling.
3F:F0B3   8   8   STZ $03           ; Clear the additional explosion flag.
3F:F0B5   8   8   BRA $3F:F0BB
```

### 3F:F0B7

Set it for the weapon branch.

```asm
; Source    M   X   Instruction       Interpretation
3F:F0B7   8   8   LDA #$01          ; Set it for the weapon branch.
3F:F0B9   8   8   STA $03
3F:F0BB   8   8   LDA #$04          ; Select cleanup mode.
3F:F0BD   8   8   STA $01
3F:F0BF   8   8   STZ $02           ; Action zero requests the impact sequence on the next dispatch.
3F:F0C1   8   8   RTS
```

### 3F:F0C2

A draw miss sets both mode and action to 4.

```asm
; Source    M   X   Instruction       Interpretation
3F:F0C2   8   8   LDA #$04          ; A draw miss sets both mode and action to 4.
3F:F0C4   8   8   STA $01
3F:F0C6   8   8   STA $02           ; Nonzero action suppresses the fragments.
3F:F0C8   8   8   RTS
```

### 3F:F0C9

Allocate one falling member of the same projectile class.

```asm
; Source    M   X   Instruction       Interpretation
3F:F0C9   8   8   REP #$10
3F:F0CB   8  16   JSL $02D8DE       ; Search the eight-slot pool again.
3F:F0CF   8  16   BNE $3F:F109      ; On failure no position draw occurs.
3F:F0D1   8  16   INC $0000,X
3F:F0D4   8  16   LDA #$16
3F:F0D6   8  16   STA $000A,X       ; Assign the same projectile ID $16.
3F:F0D9   8  16   LDA #$00
3F:F0DB   8  16   STA $0018,X       ; The new object uses its own configuration.
3F:F0DE   8  16   LDA #$7F
3F:F0E0   8  16   STA $0016,X
3F:F0E3   8  16   LDA #$29
3F:F0E5   8  16   STA $0011,X
3F:F0E8   8  16   STA $0010,X       ; Copy the initial flags to the saved field.
3F:F0EB   8  16   LDA #$01
3F:F0ED   8  16   STA $000B,X       ; Subtype 1 selects the falling initializer.
3F:F0F0   8  16   REP #$20
3F:F0F2  16  16   PHX               ; Preserve the destination index while choosing an X.
3F:F0F3  16  16   JSR $F152         ; Return a word X coordinate in A.
3F:F0F6  16  16   PLX
3F:F0F7  16  16   STA $0005,X       ; Copy that integer X without clearing the record fraction.
3F:F0FA  16  16   LDA $09E0
3F:F0FD  16  16   SEC
3F:F0FE  16  16   SBC #$0080        ; Subtract 128 from the player integer Y.
3F:F101  16  16   STA $0008,X       ; Store player Y minus 128. With unchanged camera and spawn-relative player Y below 96, the falling object fails its first window test.
3F:F104  16  16   LDA $3E           ; Read the original lift link from the generator.
3F:F106  16  16   STA $003E,X       ; Copy that link rather than the generator address.
3F:F109  16  16   SEP #$30          ; Normalize byte widths on success or failure.
3F:F10B   8   8   RTS
```

### 3F:F10C

Random delay, initial selector and eligibility gate are separate calls.

```asm
; Source    M   X   Instruction       Interpretation
3F:F10C   8   8   JSL $04BE35       ; Advance the generator after an eligible attempt.
3F:F110   8   8   LDA $09D7         ; Read the updated upper generator byte.
3F:F113   8   8   AND #$03          ; Keep the low two bits.
3F:F115   8   8   TAX
3F:F116   8   8   LDA $D3C5,X       ; Four unscaled bytes in bank $06 select the delay.
3F:F119   8   8   STA $34           ; Store 30, 45, 60 or 90 visits.
3F:F11B   8   8   RTS
```

### 3F:F11C

The falling initializer consumes another draw.

```asm
; Source    M   X   Instruction       Interpretation
3F:F11C   8   8   JSL $04BE35       ; The falling initializer consumes another draw.
3F:F120   8   8   LDA $09D7
3F:F123   8   8   AND #$07          ; Mask to an eight-entry index from the upper byte.
3F:F125   8   8   TAX
3F:F126   8   8   LDA $D3C9,X       ; Choose the selector from a byte table in data bank $06.
3F:F129   8   8   JSL $04B967       ; Install the selected script.
3F:F12D   8   8   RTS
```

### 3F:F12E

Set half-width 80 for the shared test.

```asm
; Source    M   X   Instruction       Interpretation
3F:F12E   8   8   LDY #$50          ; Set half-width 80 for the shared test.
3F:F130   8   8   JSL $02DA99       ; The biased X test accepts player integer X 1072 through 1231 on shaft 0, or 3632 through 3791 on shaft 1.
3F:F134   8   8   BCS $3F:F14D      ; Carry set rejects the attempt.
3F:F136   8   8   REP #$20
3F:F138  16   8   LDA $08
3F:F13A  16   8   SEC
3F:F13B  16   8   SBC $09E0         ; Compute initial shaft Y minus player Y.
3F:F13E  16   8   CMP #$0060
3F:F141  16   8   BMI $3F:F14D      ; For ordinary stage coordinates reject differences below 96.
3F:F143  16   8   CMP #$02A0
3F:F146  16   8   BPL $3F:F14D      ; Reject at or above 672. Together the sign tests admit player Y 1025 through 1600 on shaft 0 or 513 through 1088 on shaft 1.
3F:F148  16   8   SEP #$20
3F:F14A   8   8   LDA #$00          ; Return zero to permit allocation.
3F:F14C   8   8   RTS
```

### 3F:F14D

Horizontal rejection arrives with byte A and vertical rejection with word A.

```asm
; Source    M   X   Instruction       Interpretation
3F:F14D  16   8   SEP #$20          ; Normalize A before returning the common rejection.
3F:F14F   8   8   LDA #$01          ; Return one without a draw.
3F:F151   8   8   RTS
```

### 3F:F152

Choose a camera-relative X on successful allocation only.

```asm
; Source    M   X   Instruction       Interpretation
3F:F152  16  16   SEP #$20          ; The allocation code entered with word A and word indices.
3F:F154   8  16   JSL $04BE35       ; Advance the generator and use the returned low byte. The upper byte read for the interval is a separate value.
3F:F158   8  16   AND #$07          ; Choose one of eight positions.
3F:F15A   8  16   ASL A             ; Multiply by the two-byte word stride.
3F:F15B   8  16   XBA
3F:F15C   8  16   LDA #$00
3F:F15E   8  16   XBA
3F:F15F   8  16   TAX               ; X is a word and now holds a zero-extended table offset.
3F:F160   8  16   REP #$20
3F:F162  16  16   LDA $1E5D         ; Start with camera left, independent of shaft X.
3F:F165  16  16   CLC
3F:F166  16  16   ADC $D3D1,X       ; The eight offsets are 80 plus 13 times the index.
3F:F169  16  16   RTS
```

### 3F:F16A

Check the current lift position without validating identity or activity.

```asm
; Source    M   X   Instruction       Interpretation
3F:F16A   8   8   REP #$30
3F:F16C  16  16   LDX $3E           ; Follow the word link copied from the original generator.
3F:F16E  16  16   LDA $0005,X
3F:F171  16  16   SEC
3F:F172  16  16   SBC $05           ; Subtract the falling object X from lift X.
3F:F174  16  16   BPL $3F:F17A
3F:F176  16  16   EOR #$FFFF
3F:F179  16  16   INC A
3F:F17A  16  16   CMP #$0030        ; Compare magnitude to 48.
3F:F17D  16  16   BPL $3F:F194      ; A separation of exactly 48 fails.
3F:F17F  16  16   LDA $0008,X
3F:F182  16  16   SEC
3F:F183  16  16   SBC #$0030        ; Aim the Y test 48 pixels above the current lift origin.
3F:F186  16  16   SEC
3F:F187  16  16   SBC $08           ; Subtract the falling object Y.
3F:F189  16  16   BPL $3F:F18F
3F:F18B  16  16   EOR #$FFFF
3F:F18E  16  16   INC A
3F:F18F  16  16   CMP #$0003        ; A tolerance of two pixels in either direction is accepted.
3F:F192  16  16   BMI $3F:F199      ; An absolute difference below 3 requests impact.
3F:F194  16  16   SEP #$30          ; Restore byte registers and reject.
3F:F196   8   8   LDA #$00
3F:F198   8   8   RTS
```

### 3F:F199

Restore byte registers and accept.

```asm
; Source    M   X   Instruction       Interpretation
3F:F199  16  16   SEP #$30          ; Restore byte registers and accept.
3F:F19B   8   8   LDA #$01
3F:F19D   8   8   RTS
```

### 02:DA99

The position gate uses an unsigned comparison after biasing by the search radius.

```asm
; Source    M   X   Instruction       Interpretation
02:DA99   8   8   PHP
02:DA9A   8   8   REP #$20
02:DA9C  16   8   TYA
02:DA9D  16   8   AND #$00FF        ; Keep the input Y low byte.
02:DAA0  16   8   STA $0000
02:DAA3  16   8   ASL A
02:DAA4  16   8   STA $0002         ; Store twice the radius as the exclusive bound.
02:DAA7  16   8   LDA $09DD
02:DAAA  16   8   SEC
02:DAAB  16   8   SBC $05           ; Subtract stationary generator X from player X.
02:DAAD  16   8   CLC
02:DAAE  16   8   ADC $0000         ; Add 80 for this caller.
02:DAB1  16   8   CMP $0002
02:DAB4  16   8   BCS $02:DAD8      ; Reject values at least 160 using unsigned carry.
02:DAB6  16   8   BRA $02:DAD5      ; Otherwise return clear.
```

### 02:DAD5

Restore the saved widths on acceptance.

```asm
; Source    M   X   Instruction       Interpretation
02:DAD5  16   8   PLP               ; The generator caller saved byte widths.
```

### 02:DAD6

Return the successful X test.

```asm
; Source    M   X   Instruction       Interpretation
02:DAD6   8   8   CLC               ; Clear carry after restoring status.
02:DAD7   8   8   RTL
```

### 02:DAD8

Restore the saved widths on rejection.

```asm
; Source    M   X   Instruction       Interpretation
02:DAD8  16   8   PLP               ; A rejection still restores the generator caller widths.
```

### 02:DAD9

Return the failed X test.

```asm
; Source    M   X   Instruction       Interpretation
02:DAD9   8   8   SEC               ; Set carry explicitly after restoration.
02:DADA   8   8   RTL
```

## Sources

- `docs/levels/native-stage-variants.md`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Entities/CameraEventSpawner.cs`
- `XSharp/Engine/Entities/Objects/VileLift.cs`
- `XSharpShared/Engine/Parity/X3VerticalLiftControl.cs`
- `XSharp.Tests/X3LiftImportTests.cs`
- `XSharp.Tests/X3VerticalLiftTests.cs`
- `tests/XSharp.LevelSmoke/VileRoundTripSmoke.cs`
- `XSharp.LevelSandbox/Assets/Levels/X3/09.xlevel`

## Open questions

- This is a static route and arithmetic check. No gameplay or frame capture establishes which contact sequence occurs in a real ride. Test loss of contact on countdown expiry and on the first visit at or above 826 integer pixels. Record position, deck word, movement state and player correction before and after each visit.
- The spawner makes no local power or parent-liveness check in its ordinary path. Global slot purges, the activity flag bit 6 and lifetime across a shaft departure require tracing. A stale link can address a reused slot. No actual reuse is claimed.
- The names of the falling objects, exact visual timing and possible separate host producers are unresolved. The movement and collision paths establish behavior independently of appearance. The extra hazard is absent from the inspected VileLift class and factory only.
- On ordinary ascent the slot snapshot precedes the controller. Its carry call uses the current minus saved integer coordinates before integration. VileLift.OnThink corrects by the integer change after advancing. The native overlap resolver can already shift player Y, so total player travel needs a separate trace.
- The generator eligibility ranges were checked against the branch arithmetic for both shafts and all coordinates from 0 through 8191 on each axis. They describe the position checks only. The drop also needs an available record and a successful draw-window check on its first active pass.

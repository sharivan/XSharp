# X1 — Axe Max, linked logs and player contact

X1 USA v1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. The two controller spans match the Axe Max catalog. The regular $0B body must reserve a base from the projectile pool, then independently requests two $08 logs. A missing lower link can be replaced by the surviving upper child. The child checks the body pointers against its own address before unlinking. Throwing reconciles links without counting down regeneration. A fatal body hit leaves the pile controller in phase six until camera retirement. Five static placements use parameter zero. Listed as stage, zero-based source event index, ID, parameter, X and Y with hexadecimal IDs and decimal coordinates, the rows are (02,5,$0B,0,440,666) at $85:87E3, (02,6,$0B,0,696,585) at $85:87EB, (02,9,$0B,0,944,663) at $85:8802, (08,1,$0B,0,469,1160) at $85:9A1F and (08,7,$0B,0,981,1128) at $85:9A4F.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Enemy $0B at D, regular pool stride $40 | +$01 | 1 | Even primary offset. Values 0, 2, 4 and 6 select setup, wait, throwing and defeated pile maintenance. | `81:D027`, `81:D048`, `81:D145`, `81:D1DD` |
| Enemy $0B at D, regular pool stride $40 | +$02 | 1 | Wait or throw byte offset. The complete-pile return leaves word indexes, so loads at $D109 and $D16B also read +$03. Offsets shown assume a zero high byte. | `81:D109`, `81:D12B`, `81:D147`, `81:D165`, `81:D16B`, `81:D1A4`, `81:D1DF` |
| Enemy $0B at D, regular pool stride $40 | +$05 | 2 | Integer X, normally anchor plus 32 while alive. Camera retirement temporarily substitutes the anchor. | `81:D08B`, `81:D0E9`, `81:D052`, `81:D2B8`, `81:D2C6` |
| Enemy $0B at D, regular pool stride $40 | +$08 | 2 | Integer Y, normally anchor minus 14 while alive. | `81:D092`, `81:D0F1`, `81:D056`, `81:D2BC`, `81:D2C3` |
| Enemy $0B at D, regular pool stride $40 | +$0B | 1 | Incoming source parameter cleared on setup and reused as the missing-child delay. A running delay survives incomplete-link checks. | `81:D0F5`, `81:D1E7`, `81:D22A`, `81:D230`, `81:D248`, `81:D276`, `81:D2A9` |
| Enemy $0B at D, regular pool stride $40 | +$0F | 1 | Sequence flags. Bit 7 gates both throw recovery transitions. | `81:D1B8`, `81:D1CB` |
| Enemy $0B at D, regular pool stride $40 | +$13 | 1 | Remaining sequence ticks after advancing. Recovery waits for two and then one. | `81:D1BC`, `81:D1CF` |
| Enemy $0B at D, regular pool stride $40 | +$20 | 2 | Body descriptor offset $C82F in the ordinary $86 data bank. | `81:D089` |
| Enemy $0B at D, regular pool stride $40 | +$26 | 1 | Body contact damage three. | `81:D07C` |
| Enemy $0B at D, regular pool stride $40 | +$27 | 1 | Health initially eight. The low seven bits gate contact, death and submission. | `81:D02C`, `81:D040`, `81:D05D`, `81:D080` |
| Enemy $0B at D, regular pool stride $40 | +$33 | 2 | Original integer X anchor for child placements, defeat, and camera retirement. | `81:D08D`, `81:D050`, `81:D27C`, `81:D2B6` |
| Enemy $0B at D, regular pool stride $40 | +$35 | 2 | Original integer Y anchor for the pile and promoted child landing height. | `81:D094`, `81:D054`, `81:D213`, `81:D28B`, `81:D29B`, `81:D2BA` |
| Enemy $0B at D, regular pool stride $40 | +$37 | 2 | Lower log address or zero. A throw detaches this link before a later maintenance pass promotes the survivor. | `81:D0C3`, `81:D196`, `81:D1A8`, `81:D234`, `81:D25B`, `81:D2A3`, `81:B361`, `81:B366` |
| Enemy $0B at D, regular pool stride $40 | +$39 | 2 | Upper log address or zero. Only the live upper child state is checked directly for readiness. | `81:D0D9`, `81:D136`, `81:D13A`, `81:D23D`, `81:D24B`, `81:D26B`, `81:D297`, `81:B36B`, `81:B370` |
| Enemy $0B at D, regular pool stride $40 | +$3B | 1 | Action countdown in admitted updates. Initial wait 30, retry one, throw 36, resumed wait 32, laugh 120. | `81:D0FD`, `81:D121`, `81:D130`, `81:D14E`, `81:D155`, `81:D161`, `81:D18A`, `81:D190`, `81:D1E3` |
| Enemy $0B at D, regular pool stride $40 | +$3C | 1 | Saved flag bits 1 through 3 restored before dispatch. | `81:D023`, `81:D078` |
| Enemy $0B at D, regular pool stride $40 | +$3D | 1 | Pending laugh byte, incremented by a thrown child after contact. The standing handler consumes it. | `81:D082`, `81:D11B`, `81:D12D`, `81:B273` |
| Projectile $08 at X during creation and D during its update, stride $40 | +$01 | 1 | Even child state. Constructor parameter supplies two or four, parent release selects six and promotion selects eight. | `81:D19C`, `81:D25F`, `81:B19E`, `81:B1E3`, `81:B22F`, `81:B2AB` |
| Projectile $08 at X during creation and D during its update, stride $40 | +$02 | 1 | Child entry latch. Reset on release, promotion and transitions to rest. | `81:D19F`, `81:D262`, `81:B219`, `81:B231`, `81:B23A`, `81:B28A`, `81:B2AF` |
| Projectile $08 at X during creation and D during its update, stride $40 | +$05 | 2 | Integer X initialized from the anchor. Fractional X at +$04 survives construction. | `81:D204`, `81:B244`, `81:B324` |
| Projectile $08 at X during creation and D during its update, stride $40 | +$08 | 2 | Integer Y. Each rise subtracts one pixel. Promotion snaps to the saved height without rewriting the fraction. | `81:D20A`, `81:B225`, `81:B29E`, `81:B2A7` |
| Projectile $08 at X during creation and D during its update, stride $40 | +$0A | 1 | Projectile selector eight, temporarily changed to $0B while invoking shared setup. | `81:D1FC`, `81:B1D3`, `81:B1DF` |
| Projectile $08 at X during creation and D during its update, stride $40 | +$0C | 2 | Packed little-endian kind and phase. $0402 creates a base, $0403 a stacked log, $0203 a rising replacement. | `81:D210`, `81:B1E1`, `81:B1EB` |
| Projectile $08 at X during creation and D during its update, stride $40 | +$1A | 2 | Signed horizontal speed in 1/256 pixel units. Launch magnitude is $0300. | `81:B250`, `81:B25A`, `81:B290` |
| Projectile $08 at X during creation and D during its update, stride $40 | +$20 | 2 | Active descriptor. The two contact tests temporarily use $C0CE and $C0D2 before restoring $C0D6. | `81:B20A`, `81:B2C5`, `81:B2D1`, `81:B33E` |
| Projectile $08 at X during creation and D during its update, stride $40 | +$22 | 2 | Previous integer X used to transport a rider. | `81:B327` |
| Projectile $08 at X during creation and D during its update, stride $40 | +$27 | 1 | Low health initially three, also cleared on thrown terrain contact. | `81:B1B7`, `81:B1F9`, `81:B283` |
| Projectile $08 at X during creation and D during its update, stride $40 | +$28 | 1 | Weapon resistance row three for this update only. | `81:B189`, `81:B1C4` |
| Projectile $08 at X during creation and D during its update, stride $40 | +$2C | 1 | Temporary support flag, set to four on negative Y correction. | `81:B2C0`, `81:B2FB`, `81:B31E` |
| Projectile $08 at X during creation and D during its update, stride $40 | +$30 | 1 | Weapon scan inhibition byte incremented on kind two only. | `81:B1F1` |
| Projectile $08 at X during creation and D during its update, stride $40 | +$37 | 2 | Parent address from TDC. Used to select throw direction and to unlink only the matching child address. | `81:D21D`, `81:B191`, `81:B23E`, `81:B271`, `81:B35C` |
| Projectile $08 at X during creation and D during its update, stride $40 | +$39 | 1 | Rising motion counter, initialized to 16. | `81:B21D`, `81:B229` |
| Projectile $08 at X during creation and D during its update, stride $40 | +$3A | 2 | Absolute lower landing Y, computed as anchor Y minus 16 for every new record. | `81:D219`, `81:B2A1`, `81:B2A5` |
| Projectile $08 at X during creation and D during its update, stride $40 | +$3D | 1 | Parent activity cache. Nonzero refreshes it from the parent low status byte. Zero suppresses subsequent refresh and parent writes. | `81:B18B`, `81:B196`, `81:B1DB`, `81:B26B`, `81:B358` |
| Low WRAM | $0000 | 6 | Constructor scratch words for X, Y and packed kind/phase. The upper initialization relies on the previous kind/phase word. | `81:D08F`, `81:D096`, `81:D09C`, `81:D0BD`, `81:D0D6`, `81:D201`, `81:D207`, `81:D20D`, `81:D284` |
| Low WRAM | $0000 | 8 | Intersection result in the child contact pass. Signed X and Y at +0/+2, unsigned depths at +4/+6. Equal depths use X. | `81:B2CA`, `81:B2D7`, `81:B2DA`, `81:B2E1`, `81:B302`, `81:B337` |
| Low WRAM | $0BAD | 2 | Integer player X after horizontal separation or rider transport. | `81:B309`, `81:B32D` |
| Low WRAM | $0BB0 | 2 | Integer player Y. The log writes it only for an upward correction. | `81:B2E8`, `81:B2EB` |
| Low WRAM | $0BD4 | 1 | Player contact mask. Side bits 0 and 1 and vertical bits 2 and 3 are accumulated with TSB. | `81:B2FD`, `81:B319`, `81:B34F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F7A3` | `1C F8` | `80` | `80:F81C` | `80:D4FD` | Projectile selector eight at table offset $10. |
| `80:F81D` | `87 B1 81` | encoded | `81:B187` | `80:F81C` | Controller shared by base and logs. |
| `80:F909` | `FE F9` | `80` | `80:F9FE` | `80:D55A` | Regular enemy ID $0B selects $80:F8F3 + $16. |
| `80:F9FF` | `23 D0 81` | encoded | `81:D023` | `80:F9FE` | Long-call operand of the five-byte bridge. |
| `81:B1A4` | `B4 80 82` | encoded | `82:80B4` | `81:B1A3` | Child visibility and submission. |
| `81:B1A8` | `6E 80 82` | encoded | `82:806E` | `81:B1A7` | Camera lifetime. |
| `81:B1AE` | `43 9B 84` | encoded | `84:9B43` | `81:B1AD` | Weapon collision scan. |
| `81:B1BE` | `AB A4 84` | encoded | `84:A4AB` | `81:B1BD` | Defeat effect. |
| `81:B1C2` | `53 B3` | `81` | `81:B353` | `81:B1C1` | Detach and retire. |
| `81:B1C7` | `D1 B1` | `81` | `81:B1D1` | `81:B1A0` | Child state zero, setup. |
| `81:B1C9` | `15 B2` | `81` | `81:B215` | `81:B1A0` | Child state two, rise. |
| `81:B1CB` | `0E B2` | `81` | `81:B20E` | `81:B1A0` | Child state four, rest. |
| `81:B1CD` | `36 B2` | `81` | `81:B236` | `81:B1A0` | Child state six, throw. |
| `81:B1CF` | `86 B2` | `81` | `81:B286` | `81:B1A0` | Child state eight, settle. |
| `81:B1D6` | `7D 82 82` | encoded | `82:827D` | `81:B1D5` | Initialize through the temporary $0B association. |
| `81:B1F4` | `07 8F 84` | encoded | `84:8F07` | `81:B1F3` | Set the initial role sequence. |
| `81:B202` | `A2 88 80` | encoded | `80:88A2` | `81:B201` | Common formation request. |
| `81:B213` | `B6 B2` | `81` | `81:B2B6` | `81:B212` | Resting contact. |
| `81:B234` | `B6 B2` | `81` | `81:B2B6` | `81:B233` | Rising contact. |
| `81:B257` | `07 8F 84` | encoded | `84:8F07` | `81:B256` | Set thrown sequence. |
| `81:B25B` | `3E 82 82` | encoded | `82:823E` | `81:B25A` | Add stored horizontal speed. |
| `81:B25F` | `B6 B2` | `81` | `81:B2B6` | `81:B25E` | Moving contact. |
| `81:B262` | `03 9B 84` | encoded | `84:9B03` | `81:B261` | Player contact damage test. |
| `81:B268` | `AB A4 84` | encoded | `84:A4AB` | `81:B267` | Contact effect. |
| `81:B277` | `53 B3` | `81` | `81:B353` | `81:B276` | Release on successful contact. |
| `81:B27C` | `BE 91 84` | encoded | `84:91BE` | `81:B27B` | World terrain collision. |
| `81:B299` | `E8 81 82` | encoded | `82:81E8` | `81:B298` | Accelerate downward and integrate. |
| `81:B2B4` | `B6 B2` | `81` | `81:B2B6` | `81:B2B3` | Falling contact. |
| `81:B2CB` | `0E 9C 84` | encoded | `84:9C0E` | `81:B2CA` | First overlap for correction and support. |
| `81:B338` | `0E 9C 84` | encoded | `84:9C0E` | `81:B337` | Second overlap for side flags only. |
| `81:B374` | `A3 83 82` | encoded | `82:83A3` | `81:B373` | Clear the projectile without freeing its parent event. |
| `81:D033` | `03 9B 84` | encoded | `84:9B03` | `81:D032` | Player contact service. |
| `81:D037` | `43 9B 84` | encoded | `84:9B43` | `81:D036` | Weapon contact service. |
| `81:D04B` | `AB A4 84` | encoded | `84:A4AB` | `81:D04A` | Common defeat effect request. |
| `81:D05B` | `AE D2` | `81` | `81:D2AE` | `81:D05A` | Temporary anchor-based camera test. |
| `81:D065` | `B4 80 82` | encoded | `82:80B4` | `81:D064` | Visibility and submission for the living body. |
| `81:D068` | `70 D0` | `81` | `81:D070` | `81:D029` | Offset zero initializes the body and linked slots. |
| `81:D06A` | `06 D1` | `81` | `81:D106` | `81:D029` | Second primary handler at byte offset two. |
| `81:D06C` | `68 D1` | `81` | `81:D168` | `81:D029` | Third primary handler at byte offset four. |
| `81:D06E` | `EA D1` | `81` | `81:D1EA` | `81:D029` | Primary offset six selected on defeat. |
| `81:D071` | `7D 82 82` | encoded | `82:827D` | `81:D070` | Common object initialization. |
| `81:D0A0` | `F0 D1` | `81` | `81:D1F0` | `81:D09F` | Mandatory base. |
| `81:D0A9` | `87 83 82` | encoded | `82:8387` | `81:D0A8` | Release after failed base allocation. |
| `81:D0C1` | `F0 D1` | `81` | `81:D1F0` | `81:D0C0` | Initial lower log. |
| `81:D0D7` | `F0 D1` | `81` | `81:D1F0` | `81:D0D6` | Initial upper log. |
| `81:D102` | `07 8F 84` | encoded | `84:8F07` | `81:D101` | Start standing. |
| `81:D107` | `2A D2` | `81` | `81:D22A` | `81:D106` | Reconcile links before any wait action. |
| `81:D10F` | `72 D2` | `81` | `81:D272` | `81:D10E` | Wait path regenerates after the substate. |
| `81:D111` | `17 D1` | `81` | `81:D117` | `81:D10B` | Initial standing wait. |
| `81:D113` | `17 D1` | `81` | `81:D117` | `81:D10B` | Resumed standing wait. |
| `81:D115` | `51 D1` | `81` | `81:D151` | `81:D10B` | Laughter. |
| `81:D118` | `EA 8E 84` | encoded | `84:8EEA` | `81:D117` | Advance standing. |
| `81:D126` | `07 8F 84` | encoded | `84:8F07` | `81:D125` | Start laughter. |
| `81:D152` | `EA 8E 84` | encoded | `84:8EEA` | `81:D151` | Advance laughter. |
| `81:D15C` | `07 8F 84` | encoded | `84:8F07` | `81:D15B` | Return to standing. |
| `81:D169` | `2A D2` | `81` | `81:D22A` | `81:D168` | Throw path reconciles without decrement. |
| `81:D170` | `7E D1` | `81` | `81:D17E` | `81:D16D` | First preparation. |
| `81:D172` | `8C D1` | `81` | `81:D18C` | `81:D16D` | First timer. |
| `81:D174` | `B4 D1` | `81` | `81:D1B4` | `81:D16D` | First recovery. |
| `81:D176` | `7E D1` | `81` | `81:D17E` | `81:D16D` | Second preparation. |
| `81:D178` | `8C D1` | `81` | `81:D18C` | `81:D16D` | Second timer. |
| `81:D17A` | `B4 D1` | `81` | `81:D1B4` | `81:D16D` | Second recovery. |
| `81:D17C` | `C7 D1` | `81` | `81:D1C7` | `81:D16D` | Final recovery. |
| `81:D185` | `07 8F 84` | encoded | `84:8F07` | `81:D184` | Start the current throw. |
| `81:D18D` | `EA 8E 84` | encoded | `84:8EEA` | `81:D18C` | Advance before decrement. |
| `81:D1B5` | `EA 8E 84` | encoded | `84:8EEA` | `81:D1B4` | Advance before testing for two ticks. |
| `81:D1C8` | `EA 8E 84` | encoded | `84:8EEA` | `81:D1C7` | Advance before testing for one tick. |
| `81:D1D8` | `07 8F 84` | encoded | `84:8F07` | `81:D1D7` | Restore standing at recovery. |
| `81:D1EB` | `2A D2` | `81` | `81:D22A` | `81:D1EA` | Post-defeat link maintenance. |
| `81:D1EE` | `72 D2` | `81` | `81:D272` | `81:D1ED` | Post-defeat regeneration. |
| `81:D1F2` | `58 83 82` | encoded | `82:8358` | `81:D1F1` | Eight-slot projectile allocation. |
| `81:D295` | `F0 D1` | `81` | `81:D1F0` | `81:D294` | Replacement upper. |
| `81:D2A1` | `F0 D1` | `81` | `81:D1F0` | `81:D2A0` | Replacement lower. |
| `81:D2BF` | `6E 80 82` | encoded | `82:806E` | `81:D2BE` | Anchor camera test. |
| `81:D2CB` | `87 83 82` | encoded | `82:8387` | `81:D2CA` | Clear event ownership and release. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D4F9

A separate projectile directory selects the base and both logs.

```asm
; Source    M   X   Instruction       Interpretation
80:D4F9   8   8   LDA $0A           ; Read the projectile selector with byte registers selected by the enclosing scanner.
80:D4FB   8   8   ASL A             ; Double the byte index for a directory of words.
80:D4FC   8   8   TAX
80:D4FD   8   8   JMP ($F793,X)     ; Selector eight chooses $80:F7A3 in the program bank.
```

### 80:D556

Regular enemy dispatch in the byte-width actor scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D556   8   8   LDA $0A           ; Read the live slot selector. The caller uses byte indexes and $D550 selects byte A.
80:D558   8   8   ASL A             ; Scale the selector by the two-byte entry stride.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Use program-bank word $80:F909 for enemy $0B. The index has no local bounds check.
```

### 80:F81C

Projectile $08 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F81C   8   8   JSL $81B187       ; Enter the linked child controller with its own slot in D.
80:F820   8   8   RTS               ; Return to the projectile scan.
```

### 80:F9FE

Bridge for enemy $0B.

```asm
; Source    M   X   Instruction       Interpretation
80:F9FE   8   8   JSL $81D023       ; Long call to the Axe Max body in bank $81. D remains the active enemy slot.
80:FA02   8   8   RTS               ; Return to the near dispatcher after the long return. RTS itself is width independent.
```

### 81:B187

Child update, temporary weapon row and cleanup.

```asm
; Source    M   X   Instruction       Interpretation
81:B187   8   8   LDA #$03
81:B189   8   8   STA $28           ; Install resistance row three for the update.
81:B18B   8   8   LDA $3D
81:B18D   8   8   BEQ $81:B19A      ; Zero suppresses parent refresh.
81:B18F   8   8   REP #$10          ; Widen indexes for the parent pointer.
81:B191   8  16   LDX $37           ; Read the body address from the child.
81:B193   8  16   LDA $0000,X
81:B196   8  16   STA $3D           ; Cache the parent low status byte without verifying its selector.
81:B198   8  16   SEP #$10          ; Restore byte indexes before dispatch.
81:B19A   8   8   LDA $3C
81:B19C   8   8   TSB $11           ; Merge child flag bits.
81:B19E   8   8   LDX $01
81:B1A0   8   8   JSR ($B1C7,X)     ; Call one of five words selected by the even child state.
81:B1A3   8   8   JSL $8280B4       ; Run the ordinary visibility and submission pass.
81:B1A7   8   8   JSL $82806E       ; Use the wider camera lifetime test at the current child position.
81:B1AB   8   8   BCS $81:B1C1      ; Outside the region, unlink without a defeat effect.
81:B1AD   8   8   JSL $849B43       ; Apply the weapon scan to the child.
81:B1B1   8   8   BEQ $81:B1B7      ; A zero result skips flag clearing.
81:B1B3   8   8   LDA #$0E
81:B1B5   8   8   TRB $11           ; Clear bits 1..3 after a reported hit.
81:B1B7   8   8   LDA $27
81:B1B9   8   8   AND #$7F
81:B1BB   8   8   BNE $81:B1C4      ; Nonzero low health skips defeat cleanup.
81:B1BD   8   8   JSL $84A4AB       ; Request the shared defeat effect.
81:B1C1   8   8   JSR $B353         ; Unlink the matching child and clear its slot.
81:B1C4   8   8   STZ $28           ; Clear the temporary resistance row before returning.
81:B1C6   8   8   RTL
```

### 81:B1D1

Borrow the body selector for setup and select a child role from the passed bytes.

```asm
; Source    M   X   Instruction       Interpretation
81:B1D1   8   8   LDA #$0B
81:B1D3   8   8   STA $0A           ; Temporarily use ID $0B for the shared initializer.
81:B1D5   8   8   JSL $82827D       ; Common actor setup also resets the velocity words.
81:B1D9   8   8   LDA #$01
81:B1DB   8   8   STA $3D           ; Enable parent status refresh.
81:B1DD   8   8   LDA #$08
81:B1DF   8   8   STA $0A           ; Restore projectile ID eight.
81:B1E1   8   8   LDA $0D           ; Read the high byte of the construction argument.
81:B1E3   8   8   STA $01           ; Enter state four for a stacked object or two for a replacement.
81:B1E5   8   8   LDA $11
81:B1E7   8   8   AND #$0E
81:B1E9   8   8   STA $3C           ; Save flag bits 1..3.
81:B1EB   8   8   LDA $0C           ; Read the low argument byte.
81:B1ED   8   8   CMP #$02
81:B1EF   8   8   BNE $81:B1F3      ; Only kind two takes the extra base write.
81:B1F1   8   8   INC $30           ; Increment the weapon-scan inhibition byte for the base.
81:B1F3   8   8   JSL $848F07       ; Pass the role byte as the sequence selector.
81:B1F7   8   8   LDA #$03
81:B1F9   8   8   STA $27           ; Set low health to three.
81:B1FB   8   8   LDA #$02
81:B1FD   8   8   STA $26           ; Set contact damage to two.
81:B1FF   8   8   LDA #$7D
81:B201   8   8   JSL $8088A2       ; Call the shared request service during setup. Its internals are outside this review.
81:B205   8   8   REP #$20          ; Use word A for the descriptor.
81:B207  16   8   LDA #$C0D6
81:B20A  16   8   STA $20           ; Set the default child collision descriptor to $C0D6.
81:B20C  16   8   SEP #$20          ; Resume byte A and fall through to the resting path.
```

### 81:B20E

Resting state and first update of a new child.

```asm
; Source    M   X   Instruction       Interpretation
81:B20E   8   8   LDA #$04
81:B210   8   8   STA $12           ; Set child byte +$12 to four.
81:B212   8   8   JMP $B2B6         ; Run the solid-contact path. A new rising log first moves on its next state dispatch.
```

### 81:B215

Rise by one integer pixel on each of 16 movement updates.

```asm
; Source    M   X   Instruction       Interpretation
81:B215   8   8   LDA $02
81:B217   8   8   BNE $81:B223      ; Later movements bypass entry setup.
81:B219   8   8   INC $02           ; Mark the rising state initialized.
81:B21B   8   8   LDA #$10
81:B21D   8   8   STA $39           ; Start the 16-step counter.
81:B21F   8   8   LDA #$06
81:B221   8   8   STA $12           ; Set +$12 to six during the rise.
81:B223   8   8   REP #$20          ; Use word A for the integer coordinate.
81:B225  16   8   DEC $08           ; Subtract one from integer Y while preserving its fraction.
81:B227  16   8   SEP #$20          ; Return to byte A for the timer.
81:B229   8   8   DEC $39           ; Count the movement on the first visit too.
81:B22B   8   8   BNE $81:B233      ; Continue rising while steps remain.
81:B22D   8   8   LDA #$04
81:B22F   8   8   STA $01           ; Select resting state four on the final move.
81:B231   8   8   STZ $02           ; Reset the entry latch without resetting health.
81:B233   8   8   JMP $B2B6         ; Resolve solid contact on every movement including the final one.
```

### 81:B236

Choose the thrown direction from parent and child X.

```asm
; Source    M   X   Instruction       Interpretation
81:B236   8   8   LDA $02
81:B238   8   8   BNE $81:B25A      ; Later updates continue directly to movement.
81:B23A   8   8   INC $02           ; Mark throw initialization.
81:B23C   8   8   REP #$30          ; Use word coordinates and a full parent address.
81:B23E  16  16   LDX $37           ; Read the saved parent pointer.
81:B240  16  16   LDA $0005,X
81:B243  16  16   SEC
81:B244  16  16   SBC $05           ; Subtract child X from parent X as unsigned integers.
81:B246  16  16   BCC $81:B24D      ; Borrow selects the positive direction.
81:B248  16  16   LDA #$FD00        ; Parent X greater than or equal to child X gives minus three pixels per update.
81:B24B  16  16   BRA $81:B250      ; Join the common speed write.
```

### 81:B24D

Parent left of log.

```asm
; Source    M   X   Instruction       Interpretation
81:B24D  16  16   LDA #$0300        ; Use positive three pixels per update.
```

### 81:B250

Apply the horizontal launch speed.

```asm
; Source    M   X   Instruction       Interpretation
81:B250  16  16   STA $1A           ; Write signed speed in 1/256 pixel units.
81:B252  16  16   SEP #$20          ; Request the next selector with byte A while keeping word indexes.
81:B254   8  16   LDA #$04
81:B256   8  16   JSL $848F07       ; Select the thrown sequence once. The helper preserves status, including word indexes on this entry.
```

### 81:B25A

Apply horizontal movement, contact and terrain in sequence.

```asm
; Source    M   X   Instruction       Interpretation
81:B25A   8  16   JSL $82823E       ; Advance fractional X. First entry has word indexes and later entry can have byte indexes.
81:B25E   8  16   JSR $B2B6         ; Resolve child solidity against the player.
81:B261   8  16   JSL $849B03       ; Then test damaging contact separately.
81:B265   8  16   BEQ $81:B27B      ; No contact skips the hit reaction.
81:B267   8  16   JSL $84A4AB       ; Request the hit effect.
81:B26B   8  16   LDA $3D
81:B26D   8  16   BEQ $81:B276      ; Skip parent notification when its cached status is zero.
81:B26F   8  16   REP #$10          ; Widen indexes to address the body.
81:B271   8  16   LDX $37
81:B273   8  16   INC $003D,X       ; Increment the parent laugh request.
81:B276   8  16   JSR $B353         ; Release this projectile through matching-link cleanup.
81:B279   8  16   SEP #$10          ; Restore byte indexes.
81:B27B   8   8   JSL $8491BE       ; Even after the contact path, invoke the terrain pass.
81:B27F   8   8   LDA $2B
81:B281   8   8   BEQ $81:B285      ; A zero terrain mask leaves health unchanged.
81:B283   8   8   STZ $27           ; Any nonzero terrain mask clears health before the outer child checks.
81:B285   8   8   RTS
```

### 81:B286

A promoted upper log falls to the lower position.

```asm
; Source    M   X   Instruction       Interpretation
81:B286   8   8   LDA $02
81:B288   8   8   BNE $81:B298      ; Skip initial velocity setup on repeated visits.
81:B28A   8   8   INC $02           ; Mark falling initialized.
81:B28C   8   8   REP #$20          ; Use word velocities.
81:B28E  16   8   STZ $1C           ; Clear vertical speed.
81:B290  16   8   STZ $1A           ; Clear horizontal speed.
81:B292  16   8   SEP #$20          ; Use a byte acceleration.
81:B294   8   8   LDA #$40
81:B296   8   8   STA $1E           ; Set the downward acceleration increment to 64 subpixels per update squared.
81:B298   8   8   JSL $8281E8       ; Apply gravity before position integration.
81:B29C   8   8   REP #$20          ; Compare integer Y against the saved landing height.
81:B29E  16   8   LDA $08
81:B2A0  16   8   SEC
81:B2A1  16   8   SBC $3A
81:B2A3  16   8   BCC $81:B2B1      ; Unsigned Y below the target value continues falling.
81:B2A5  16   8   LDA $3A
81:B2A7  16   8   STA $08           ; Snap the integer only. The fraction survives.
81:B2A9  16   8   LDX #$04          ; The immediate byte index also confirms narrow indexes despite word A.
81:B2AB  16   8   STX $01           ; Enter resting state four.
81:B2AD  16   8   LDX #$00
81:B2AF  16   8   STX $02           ; Clear the substate.
81:B2B1  16   8   SEP #$20          ; Resume byte A.
81:B2B3   8   8   JMP $B2B6         ; Resolve solid contact whether falling or settled.
```

### 81:B2B6

Bypass player displacement when player health is empty.

```asm
; Source    M   X   Instruction       Interpretation
81:B2B6   8   8   LDA $0BCF         ; Read player health. This path can also arrive with word indexes from initial throw movement.
81:B2B9   8   8   AND #$7F
81:B2BB   8   8   BNE $81:B2BE      ; Any nonzero low seven bits enable the first contact pass.
81:B2BD   8   8   RTS
```

### 81:B2BE

Choose the smaller penetration, with horizontal priority on a tie.

```asm
; Source    M   X   Instruction       Interpretation
81:B2BE   8   8   REP #$10          ; Force word indexes for player and descriptor addresses.
81:B2C0   8  16   STZ $2C           ; Clear the local riding flag.
81:B2C2   8  16   LDX #$C0CE
81:B2C5   8  16   STX $20           ; Use the narrow descriptor at $86:C0CE, center (0,-4), half-extents (10,7).
81:B2C7   8  16   LDX #$0BA8        ; Target the player slot.
81:B2CA   8  16   JSL $849C0E       ; The common intersection returns overlap in carry, signed corrections in $0000 and $0002 and unsigned depths in $0004 and $0006.
81:B2CE   8  16   LDX #$C0D2
81:B2D1   8  16   STX $20           ; Install the second descriptor before branching on the first result. STX preserves carry.
81:B2D3   8  16   BCC $81:B31C      ; A miss skips the primary correction.
81:B2D5   8  16   REP #$20          ; Compare unsigned depths as words.
81:B2D7  16  16   LDA $0004
81:B2DA  16  16   CMP $0006
81:B2DD  16  16   BEQ $81:B302      ; Equal depths take horizontal correction.
81:B2DF  16  16   BCC $81:B302      ; Smaller horizontal depth also selects X.
81:B2E1  16  16   LDA $0002         ; Read the signed Y correction.
81:B2E4  16  16   BPL $81:B2EE      ; Nonnegative values skip the player Y write entirely and proceed to flag selection.
81:B2E6  16  16   INC A             ; Reduce the upward correction magnitude by one pixel.
81:B2E7  16  16   CLC
81:B2E8  16  16   ADC $0BB0
81:B2EB  16  16   STA $0BB0         ; Apply only the adjusted negative result to integer player Y.
81:B2EE  16  16   SEP #$20          ; Use byte A for the contact bits.
81:B2F0   8  16   LDA $0003
81:B2F3   8  16   BMI $81:B2F9      ; A negative high byte selects support from above.
81:B2F5   8  16   LDA #$08
81:B2F7   8  16   BRA $81:B2FD      ; Nonnegative Y sets bit 3 without setting the riding flag.
```

### 81:B2F9

Set vertical contact bits.

```asm
; Source    M   X   Instruction       Interpretation
81:B2F9   8  16   LDA #$04
81:B2FB   8  16   STA $2C           ; Keep bit 2 in the riding latch only on the negative branch.
81:B2FD   8  16   TSB $0BD4         ; Merge the selected vertical bit into the player contact byte.
81:B300   8  16   BRA $81:B31C      ; Join the riding check.
```

### 81:B302

Apply horizontal separation to the player.

```asm
; Source    M   X   Instruction       Interpretation
81:B302  16  16   LDA $0000         ; Read the signed X correction.
81:B305  16  16   CLC
81:B306  16  16   ADC $0BAD
81:B309  16  16   STA $0BAD         ; Write the corrected integer player X, preserving fractional X.
81:B30C  16  16   SEP #$20          ; Resume byte A.
81:B30E   8  16   LDA $0001
81:B311   8  16   BMI $81:B317      ; Negative X selects mask one.
81:B313   8  16   LDA #$02
81:B315   8  16   BRA $81:B319      ; Nonnegative X selects mask two.
```

### 81:B317

Apply side flags and move a rider with the log.

```asm
; Source    M   X   Instruction       Interpretation
81:B317   8  16   LDA #$01
81:B319   8  16   TSB $0BD4         ; Merge the primary horizontal bit if this was an X correction.
81:B31C   8  16   SEP #$10          ; Return to byte indexes on all paths.
81:B31E   8   8   LDA $2C
81:B320   8   8   BEQ $81:B332      ; Without support, skip transport but still perform the second intersection.
81:B322   8   8   REP #$20          ; Compute a word horizontal delta.
81:B324  16   8   LDA $05
81:B326  16   8   SEC
81:B327  16   8   SBC $22           ; Subtract previous integer child X from current X.
81:B329  16   8   CLC
81:B32A  16   8   ADC $0BAD
81:B32D  16   8   STA $0BAD         ; Add that delta to integer player X.
81:B330  16   8   SEP #$20          ; Return to byte A.
```

### 81:B332

Repeat the overlap with a wider side descriptor.

```asm
; Source    M   X   Instruction       Interpretation
81:B332   8   8   REP #$10          ; Use word indexes for the player and descriptor.
81:B334   8  16   LDX #$0BA8
81:B337   8  16   JSL $849C0E       ; Test the updated player position using $86:C0D2, center (0,0), half-extents (13,7).
81:B33B   8  16   LDX #$C0D6
81:B33E   8  16   STX $20           ; Restore $C0D6 before testing the carry result.
81:B340   8  16   SEP #$10          ; Narrow indexes without changing carry.
81:B342   8   8   BCC $81:B352      ; No second overlap ends contact processing.
81:B344   8   8   LDA $0001
81:B347   8   8   BMI $81:B34D      ; A negative X correction selects side bit zero.
81:B349   8   8   LDA #$02
81:B34B   8   8   BRA $81:B34F      ; Otherwise select bit one.
```

### 81:B34D

Second pass flags only.

```asm
; Source    M   X   Instruction       Interpretation
81:B34D   8   8   LDA #$01          ; Select mask one for a negative correction.
81:B34F   8   8   TSB $0BD4         ; Merge a horizontal bit without moving the player again.
81:B352   8   8   RTS
```

### 81:B353

Clear a lower link only when it still names this child.

```asm
; Source    M   X   Instruction       Interpretation
81:B353   8   8   PHP               ; Preserve widths. The thrown-contact path can arrive with word indexes.
81:B354   8   8   SEP #$20          ; Use byte A for the parent status latch.
81:B356   8   8   REP #$10          ; Force full pointers.
81:B358   8  16   LDA $3D
81:B35A   8  16   BEQ $81:B373      ; Skip parent writes for a zero cached status.
81:B35C   8  16   LDX $37           ; Use the saved parent address.
81:B35E   8  16   REP #$20          ; Compare 16-bit slot addresses.
81:B360  16  16   TDC               ; The current direct-page address is this child.
81:B361  16  16   CMP $0037,X
81:B364  16  16   BNE $81:B36B      ; If the lower pointer differs, try the upper pointer.
81:B366  16  16   STZ $0037,X       ; Clear the entire lower word on an exact match.
81:B369  16  16   BRA $81:B373      ; Continue to child-only release.
```

### 81:B36B

Check the upper link and release the child.

```asm
; Source    M   X   Instruction       Interpretation
81:B36B  16  16   CMP $0039,X
81:B36E  16  16   BNE $81:B373      ; A mismatch leaves both links untouched. A previously thrown child can already have been detached.
81:B370  16  16   STZ $0039,X       ; Clear the matching upper address.
81:B373  16  16   JSL $8283A3       ; Release the projectile slot without interpreting its packed argument as an event pointer. The zero-parent branch can enter with byte A.
```

### 81:B377

Restore widths after the release helper finishes in byte A.

```asm
; Source    M   X   Instruction       Interpretation
81:B377   8  16   PLP               ; Recover caller status including its index width.
```

### 81:B378

Return to the child caller.

```asm
; Source    M   X   Instruction       Interpretation
81:B378   8   8   RTS               ; The ordinary outer release has byte indexes. RTS is independent of restored widths.
```

### 81:D023

Apply the flag mask and select one of four primary routines.

```asm
; Source    M   X   Instruction       Interpretation
81:D023   8   8   LDA $3C           ; Read the stored flag mask.
81:D025   8   8   TSB $11           ; Merge the mask into the actor flags before the state routine.
81:D027   8   8   LDX $01           ; Read the primary state as a byte offset.
81:D029   8   8   JSR ($D068,X)     ; Call a primary handler by a two-byte word in bank $81. The first handler follows four table entries.
```

### 81:D02C

Check contact and health. Initialization returns with byte indexes. The complete-pile path can return with wide indexes, which do not change these operand lengths.

```asm
; Source    M   X   Instruction       Interpretation
81:D02C   8   8   LDA $27
81:D02E   8   8   AND #$7F
81:D030   8   8   BEQ $81:D036      ; Skip player-contact handling when the low seven health bits are zero.
81:D032   8   8   JSL $849B03       ; Test contact with the player while low health is nonzero.
81:D036   8   8   JSL $849B43       ; Run the separate weapon-contact scan. Its return restores byte widths.
81:D03A   8   8   BEQ $81:D05A      ; A zero result bypasses the damage response.
81:D03C   8   8   LDA #$0E
81:D03E   8   8   TRB $11           ; Clear bits 1 through 3 of the actor flags on a reported hit.
81:D040   8   8   LDA $27
81:D042   8   8   AND #$7F
81:D044   8   8   BNE $81:D05A      ; Remaining health skips the death transition.
81:D046   8   8   LDA #$06
81:D048   8   8   STA $01           ; Select primary byte offset six for the next state call.
81:D04A   8   8   JSL $84A4AB       ; Request the common defeat effect before restoring the anchor.
81:D04E   8   8   REP #$20          ; Use word A for integer coordinates.
81:D050  16   8   LDA $33
81:D052  16   8   STA $05           ; Restore the saved integer X only.
81:D054  16   8   LDA $35
81:D056  16   8   STA $08           ; Restore the saved integer Y only.
81:D058  16   8   SEP #$20          ; Resume byte A.
81:D05A   8   8   JSR $D2AE         ; Apply the camera-retirement check after the state and damage paths.
```

### 81:D05D

The anchor check returns with word indexes. Test low health again.

```asm
; Source    M   X   Instruction       Interpretation
81:D05D   8  16   LDA $27
81:D05F   8  16   AND #$7F
81:D061   8  16   BNE $81:D064      ; Request the drawing service only for nonzero remaining health.
81:D063   8  16   RTL               ; Only zero low health selects this immediate return. Event release does not itself clear +$27.
```

### 81:D064

Request the visibility pass for nonzero low health.

```asm
; Source    M   X   Instruction       Interpretation
81:D064   8  16   JML $8280B4       ; A nonzero low health value still reaches the visibility helper after event release because $82:8398 leaves health untouched. Actual display is a separate decision.
```

### 81:D070

Initialize body health and require one projectile-pool slot for the base.

```asm
; Source    M   X   Instruction       Interpretation
81:D070   8   8   JSL $82827D       ; Common enemy setup selects phase two and resistance row three.
81:D074   8   8   LDA $11
81:D076   8   8   AND #$0E
81:D078   8   8   STA $3C           ; Cache actor flag bits 1..3.
81:D07A   8   8   LDA #$03
81:D07C   8   8   STA $26           ; Set contact damage to three.
81:D07E   8   8   LDA #$08
81:D080   8   8   STA $27           ; Initialize body health to eight.
81:D082   8   8   STZ $3D           ; Clear the laugh request.
81:D084   8   8   REP #$20          ; Use words for the descriptor, coordinates and construction arguments.
81:D086  16   8   LDA #$C82F
81:D089  16   8   STA $20           ; Set the body descriptor offset.
81:D08B  16   8   LDA $05
81:D08D  16   8   STA $33           ; Keep placement X as the pile anchor.
81:D08F  16   8   STA $0000         ; Pass base X through absolute scratch.
81:D092  16   8   LDA $08
81:D094  16   8   STA $35           ; Save the original Y before moving the lumberjack.
81:D096  16   8   STA $0002         ; Pass base Y through scratch.
81:D099  16   8   LDA #$0402
81:D09C  16   8   STA $0004         ; Pass child kind two and initial state four as little-endian bytes.
81:D09F  16   8   JSR $D1F0         ; Try to create the mandatory base. The helper preserves caller widths.
81:D0A2  16   8   CMP #$0000        ; Explicitly test the returned address because PLP restored the caller flags.
81:D0A5  16   8   BNE $81:D0AC      ; A nonzero base permits both log requests.
81:D0A7  16   8   PLA               ; Pop the two-byte near return from the state dispatch, skipping all post-state contact work.
81:D0A8  16   8   JML $828387       ; Release the uninitialized body through the event-aware cleanup. Its RTL returns to the long-call veneer.
```

### 81:D0AC

Request both logs independently and offset the body from its anchored base.

```asm
; Source    M   X   Instruction       Interpretation
81:D0AC  16   8   LDA $05
81:D0AE  16   8   STA $0000         ; Reuse placement X for the lower log.
81:D0B1  16   8   LDA $08
81:D0B3  16   8   SEC
81:D0B4  16   8   SBC #$0010
81:D0B7  16   8   STA $0002         ; Start the lower log 16 pixels above the base.
81:D0BA  16   8   LDA #$0403
81:D0BD  16   8   STA $0004         ; Pass kind three and state four for an already stacked log.
81:D0C0  16   8   JSR $D1F0         ; The lower log can fail without aborting the actor.
81:D0C3  16   8   STA $37           ; Save the returned address or zero.
81:D0C5  16   8   LDA $05
81:D0C7  16   8   STA $0000         ; Reuse placement X again.
81:D0CA  16   8   LDA $08
81:D0CC  16   8   SEC
81:D0CD  16   8   SBC #$0020
81:D0D0  16   8   STA $0002         ; Start the upper log 32 pixels above the base.
81:D0D3  16   8   LDA #$0403        ; This immediate is not stored. The upper call reuses the scratch word left at $0004 by $D0BD.
81:D0D6  16   8   JSR $D1F0         ; Try the upper log even if the lower allocation failed.
81:D0D9  16   8   STA $39           ; Store the independent upper address or zero.
81:D0DB  16   8   SEP #$20          ; Return to byte fields.
81:D0DD   8   8   LDA #$04
81:D0DF   8   8   STA $12           ; Set actor byte +$12 to four.
81:D0E1   8   8   REP #$20          ; Widen A for the integer position change.
81:D0E3  16   8   LDA #$0020
81:D0E6  16   8   CLC
81:D0E7  16   8   ADC $05
81:D0E9  16   8   STA $05           ; Place the body 32 pixels right of the base.
81:D0EB  16   8   LDA $08
81:D0ED  16   8   SEC
81:D0EE  16   8   SBC #$000E
81:D0F1  16   8   STA $08           ; Place the body 14 pixels above the base.
81:D0F3  16   8   SEP #$20          ; Resume byte A for timers.
81:D0F5   8   8   STZ $0B           ; Replace the incoming parameter with the regeneration countdown, initially zero.
81:D0F7   8   8   LDA #$40
81:D0F9   8   8   STA $1E           ; Set +$1E to $40.
81:D0FB   8   8   LDA #$1E
81:D0FD   8   8   STA $3B           ; Start a 30-update wait.
81:D0FF   8   8   LDA #$05
81:D101   8   8   JSL $848F07       ; Select standing sequence five.
81:D105   8   8   RTS
```

### 81:D106

Waiting and laughter share child maintenance.

```asm
; Source    M   X   Instruction       Interpretation
81:D106   8   8   JSR $D22A         ; Return with byte indexes for a missing child but word indexes for two occupied links.
```

### 81:D109

Dispatch waiting behavior and then regenerate. Widths shown for two occupied links.

```asm
; Source    M   X   Instruction       Interpretation
81:D109   8  16   LDX $02           ; With both links active, X reads +$02..03 as a word. Missing-child paths read only +$02. Table entries start at offsets 0, 2 and 4.
81:D10B   8  16   JSR ($D111,X)     ; Use the wait table in bank $81. Offsets zero and two share the same routine.
81:D10E   8  16   JMP $D272         ; Tail-call regeneration after the wait action. The complete-pile case can still have X16. Other paths return with X8. Both reach $D272 with byte A.
```

### 81:D117

Advance standing before checking the child feedback byte.

```asm
; Source    M   X   Instruction       Interpretation
81:D117   8  16   JSL $848EEA       ; Advance the current sequence. The helper preserves status. Byte indexes are also possible after missing-child maintenance.
81:D11B   8  16   LDA $3D
81:D11D   8  16   BEQ $81:D130      ; No request continues to the ordinary timer.
81:D11F   8  16   LDA #$78
81:D121   8  16   STA $3B           ; A request replaces the timer with 120.
81:D123   8  16   LDA #$00
81:D125   8  16   JSL $848F07       ; Select sequence zero.
81:D129   8  16   LDA #$04
81:D12B   8  16   STA $02           ; Set wait substate four for laughter.
81:D12D   8  16   STZ $3D           ; Consume the request. The new timer is first decremented on a later update.
81:D12F   8  16   RTS
```

### 81:D130

A completed wait requires a ready upper log.

```asm
; Source    M   X   Instruction       Interpretation
81:D130   8  16   DEC $3B           ; Count down the current wait.
81:D132   8  16   BNE $81:D150      ; A nonzero remaining timer bypasses the readiness gate.
81:D134   8  16   REP #$10          ; Use word X regardless of how maintenance returned.
81:D136   8  16   LDX $39           ; Read the upper child address.
81:D138   8  16   BEQ $81:D14A      ; Retry if there is no upper child.
81:D13A   8  16   LDA $0001,X       ; Examine the upper primary state only.
81:D13D   8  16   CMP #$04
81:D13F   8  16   BNE $81:D14A      ; Only state four passes.
81:D141   8  16   SEP #$10          ; Restore byte indexes.
81:D143   8   8   LDA #$04
81:D145   8   8   STA $01           ; Enter the throw controller on the next dispatch.
81:D147   8   8   STZ $02           ; Reset the throw substate to zero.
81:D149   8   8   RTS
```

### 81:D14A

Retry readiness on the next waiting update.

```asm
; Source    M   X   Instruction       Interpretation
81:D14A   8  16   SEP #$10          ; Normalize byte indexes after a missing or unready upper log.
81:D14C   8   8   LDA #$01
81:D14E   8   8   STA $3B           ; Reload one rather than restarting the long wait.
81:D150   8   8   RTS               ; Return to the regeneration tail. An early timer branch can arrive here with either index width.
```

### 81:D151

Finish laughter and resume the ordinary wait.

```asm
; Source    M   X   Instruction       Interpretation
81:D151   8  16   JSL $848EEA       ; Advance the current sequence with the entry widths preserved.
81:D155   8  16   DEC $3B           ; Consume one laughter update.
81:D157   8  16   BNE $81:D167      ; Skip the reset until the timer reaches zero.
81:D159   8  16   LDA #$05
81:D15B   8  16   JSL $848F07       ; Select standing sequence five.
81:D15F   8  16   LDA #$20
81:D161   8  16   STA $3B           ; Wait another 32 admitted updates.
81:D163   8  16   LDA #$02
81:D165   8  16   STA $02           ; Resume substate two.
81:D167   8  16   RTS
```

### 81:D168

Throwing still reconciles missing links.

```asm
; Source    M   X   Instruction       Interpretation
81:D168   8   8   JSR $D22A         ; Maintain links and arm a missing-child delay, without taking the regeneration tail.
```

### 81:D16B

Choose one of seven throw offsets.

```asm
; Source    M   X   Instruction       Interpretation
81:D16B   8  16   LDX $02           ; X reads two bytes when both links are occupied and one otherwise. The actor normally uses zero in the high byte.
81:D16D   8  16   JMP ($D170,X)     ; Tail jump to the throw substate. No code follows the selected routine before returning to the primary caller.
```

### 81:D17E

Offsets zero and six start the same throw preparation.

```asm
; Source    M   X   Instruction       Interpretation
81:D17E   8  16   INC $02           ; Advance by two bytes using successive byte increments.
81:D180   8  16   INC $02
81:D182   8  16   LDA #$01
81:D184   8  16   JSL $848F07       ; Select sequence one.
81:D188   8  16   LDA #$24
81:D18A   8  16   STA $3B           ; Store 36, then fall directly into the countdown. The first decrement occurs now.
```

### 81:D18C

Release the lower log on timer expiry.

```asm
; Source    M   X   Instruction       Interpretation
81:D18C   8  16   JSL $848EEA       ; Advance the sequence before the timer test. The second preparation can have byte indexes.
81:D190   8  16   DEC $3B           ; Decrement the release timer.
81:D192   8  16   BNE $81:D1B3      ; Keep waiting if nonzero.
81:D194   8  16   REP #$10          ; Force word X for the full slot address.
81:D196   8  16   LDX $37           ; Use the lower link, including an upper log promoted on an earlier update.
81:D198   8  16   BEQ $81:D1AD      ; Without a lower log skip to the final sequence wait.
81:D19A   8  16   LDA #$06
81:D19C   8  16   STA $0001,X       ; Request child state six, the thrown-log path.
81:D19F   8  16   STZ $0002,X       ; Reset the child secondary state.
81:D1A2   8  16   SEP #$10          ; Restore byte indexes.
81:D1A4   8   8   INC $02           ; Advance to the matching recovery offset.
81:D1A6   8   8   INC $02
81:D1A8   8   8   STZ $37           ; Clear the low byte of the released link.
81:D1AA   8   8   STZ $38           ; Clear its high byte. The child remains active separately.
81:D1AC   8   8   RTS
```

### 81:D1AD

No lower child at release time.

```asm
; Source    M   X   Instruction       Interpretation
81:D1AD   8  16   SEP #$10          ; Return to byte indexes.
81:D1AF   8   8   LDA #$0C
81:D1B1   8   8   STA $02           ; Go directly to final recovery at $0C.
81:D1B3   8   8   RTS
```

### 81:D1B4

Offsets four and ten wait for a terminal marker with two ticks left.

```asm
; Source    M   X   Instruction       Interpretation
81:D1B4   8   8   JSL $848EEA       ; Advance the sequence before testing its flags.
81:D1B8   8   8   LDA $0F
81:D1BA   8   8   BPL $81:D1C6      ; Wait while bit 7 of +$0F is clear.
81:D1BC   8   8   LDA $13
81:D1BE   8   8   CMP #$02
81:D1C0   8   8   BNE $81:D1C6      ; Require exactly two remaining ticks.
81:D1C2   8   8   INC $02           ; Advance by two to the second preparation or final recovery.
81:D1C4   8   8   INC $02
81:D1C6   8   8   RTS
```

### 81:D1C7

Final recovery triggers standing and a regeneration delay.

```asm
; Source    M   X   Instruction       Interpretation
81:D1C7   8   8   JSL $848EEA       ; Advance before sampling the terminal condition.
81:D1CB   8   8   LDA $0F
81:D1CD   8   8   BPL $81:D1E9      ; Require bit 7.
81:D1CF   8   8   LDA $13
81:D1D1   8   8   CMP #$01
81:D1D3   8   8   BNE $81:D1E9      ; Only remaining time one completes recovery.
81:D1D5   8   8   LDA #$05
81:D1D7   8   8   JSL $848F07       ; Select standing sequence five.
81:D1DB   8   8   LDA #$02
81:D1DD   8   8   STA $01           ; Restore primary state two.
81:D1DF   8   8   STA $02           ; Select waiting substate two.
81:D1E1   8   8   LDA #$20
81:D1E3   8   8   STA $3B           ; Set the normal action delay to 32.
81:D1E5   8   8   LDA #$28
81:D1E7   8   8   STA $0B           ; Set a distinct 40-update delay before a missing log can regenerate.
81:D1E9   8   8   RTS
```

### 81:D1EA

Defeated body retains pile maintenance.

```asm
; Source    M   X   Instruction       Interpretation
81:D1EA   8   8   JSR $D22A         ; Check the two links even though body health is zero.
81:D1ED   8   8   JMP $D272         ; Continue regeneration after defeat with the X8 or X16 selected by $D22A. No wait or throw action is requested.
```

### 81:D1F0

Common constructor for projectile-pool object $08.

```asm
; Source    M   X   Instruction       Interpretation
81:D1F0  16   8   PHP               ; Save widths and flags. Initial calls have byte indexes, regeneration has word indexes. Both supply word A.
81:D1F1  16   8   JSL $828358       ; Search the eight $40-byte slots from $1428 to before $1628. Both returns give byte A and word indexes. Zero flag set indicates success.
```

### 81:D1F5

Construct a linked child in the selected slot.

```asm
; Source    M   X   Instruction       Interpretation
81:D1F5   8  16   BNE $81:D223      ; A full pool returns zero.
81:D1F7   8  16   INC $0000,X       ; Activate the low status byte of the selected slot.
81:D1FA   8  16   LDA #$08
81:D1FC   8  16   STA $000A,X       ; Write projectile selector eight.
81:D1FF   8  16   REP #$20          ; Use word A for the initialization payload.
81:D201  16  16   LDA $0000
81:D204  16  16   STA $0005,X       ; Copy integer X from scratch without touching fractional X.
81:D207  16  16   LDA $0002
81:D20A  16  16   STA $0008,X       ; Copy integer Y, preserving fractional Y.
81:D20D  16  16   LDA $0004
81:D210  16  16   STA $000C,X       ; Copy the kind and requested initial state as a little-endian pair.
81:D213  16  16   LDA $35
81:D215  16  16   SEC
81:D216  16  16   SBC #$0010        ; Compute anchor Y minus 16.
81:D219  16  16   STA $003A,X       ; Save the landing height for a log promoted from the upper position.
81:D21C  16  16   TDC               ; Read the body slot address directly from D.
81:D21D  16  16   STA $0037,X       ; Link this child to the body.
81:D220  16  16   TXA               ; Return the allocated slot address in A.
81:D221  16  16   PLP               ; Restore the caller status. The address, not the resulting flags, indicates success.
```

### 81:D222

Successful constructor return.

```asm
; Source    M   X   Instruction       Interpretation
81:D222  16   8   RTS               ; A is a word. Restored index width depends on the caller.
```

### 81:D223

Allocation failure.

```asm
; Source    M   X   Instruction       Interpretation
81:D223   8  16   REP #$20          ; Widen A before returning a null address.
81:D225  16  16   LDA #$0000        ; Zero both result bytes.
81:D228  16  16   PLP               ; Restore saved status without changing the zero result in A.
```

### 81:D229

Null constructor return.

```asm
; Source    M   X   Instruction       Interpretation
81:D229  16   8   RTS               ; Return with either caller index width.
```

### 81:D22A

Maintain linked addresses and clear the delay for a complete pile.

```asm
; Source    M   X   Instruction       Interpretation
81:D22A   8   8   LDA $0B
81:D22C   8   8   BNE $81:D232      ; Do not restart an existing countdown.
81:D22E   8   8   LDA #$10
81:D230   8   8   STA $0B           ; If initially zero, tentatively arm 16.
81:D232   8   8   REP #$10          ; Use full slot addresses.
81:D234   8  16   LDX $37
81:D236   8  16   BEQ $81:D252      ; A null lower link takes the promotion path.
81:D238   8  16   LDA $0000,X
81:D23B   8  16   BEQ $81:D252      ; So does a zero low status byte in the referenced record.
81:D23D   8  16   LDX $39
81:D23F   8  16   BEQ $81:D24B      ; A null upper link needs only upper cleanup.
81:D241   8  16   LDA $0000,X
81:D244   8  16   BEQ $81:D24B      ; Treat an inactive upper slot the same way. No selector or owner equality test occurs here.
81:D246   8  16   REP #$10          ; This second REP leaves X wide. The incomplete-pile exits use SEP instead. The next LDX may therefore read a word.
81:D248   8  16   STZ $0B           ; Two occupied links cancel the tentative or pending timer.
81:D24A   8  16   RTS
```

### 81:D24B

Preserve the lower log and the active countdown.

```asm
; Source    M   X   Instruction       Interpretation
81:D24B   8  16   STZ $39           ; Clear both bytes of the missing upper link.
81:D24D   8  16   STZ $3A
81:D24F   8  16   SEP #$10          ; Narrow indexes on this return.
81:D251   8   8   RTS
```

### 81:D252

Promote an occupied upper log into an empty lower position.

```asm
; Source    M   X   Instruction       Interpretation
81:D252   8  16   LDX $39
81:D254   8  16   BEQ $81:D267      ; Clear both links if no upper address remains.
81:D256   8  16   LDA $0000,X
81:D259   8  16   BEQ $81:D267      ; Also clear them for an inactive upper record.
81:D25B   8  16   STX $37           ; Copy the full surviving address into the lower link.
81:D25D   8  16   LDA #$08
81:D25F   8  16   STA $0001,X       ; Request child state eight to move down toward the saved landing height.
81:D262   8  16   STZ $0002,X       ; Clear its entry latch.
81:D265   8  16   BRA $81:D26B      ; Skip the lower clear and discard only the former upper reference.
```

### 81:D267

Finish missing-lower maintenance.

```asm
; Source    M   X   Instruction       Interpretation
81:D267   8  16   STZ $37           ; Clear both bytes of an absent lower child.
81:D269   8  16   STZ $38
81:D26B   8  16   STZ $39           ; Clear the former upper word on either path.
81:D26D   8  16   STZ $3A
81:D26F   8  16   SEP #$10          ; Resume byte indexes.
81:D271   8   8   RTS
```

### 81:D272

Decrement outside the throw controller. Both $D10E and $D1ED can enter with X8 or X16. The path through $D278 uses only byte A, direct-page memory and branches. An early RTS needs no index operand. Otherwise $D27A forces both widths to 16 before any index access.

```asm
; Source    M   X   Instruction       Interpretation
81:D272   8   8   LDA $0B
81:D274   8   8   BEQ $81:D2AD      ; Zero bypasses regeneration. The complete-pile path can arrive with word indexes.
81:D276   8   8   DEC $0B           ; Count down once after maintenance.
81:D278   8   8   BNE $81:D2AD      ; Only the transition to zero attempts a new log.
81:D27A   8   8   REP #$30          ; Select word A and indexes for setup.
81:D27C  16  16   LDA $33
81:D27E  16  16   STA $0000         ; Use the original placement X.
81:D281  16  16   LDA #$0203
81:D284  16  16   STA $0004         ; Pass kind three and state two, the rising state.
81:D287  16  16   LDX $37
81:D289  16  16   BEQ $81:D29B      ; With no lower address, create a lower log instead.
81:D28B  16  16   LDA $35
81:D28D  16  16   SEC
81:D28E  16  16   SBC #$0010
81:D291  16  16   STA $0002         ; Upper regeneration starts at anchor Y minus 16.
81:D294  16  16   JSR $D1F0         ; Request a rising upper log.
81:D297  16  16   STA $39           ; Store the address or zero. On failure, the next maintenance arms the next delay.
81:D299  16  16   BRA $81:D2AB      ; Skip the explicit lower-path reload.
```

### 81:D29B

Recreate a lower log at the original placement.

```asm
; Source    M   X   Instruction       Interpretation
81:D29B  16  16   LDA $35
81:D29D  16  16   STA $0002         ; The lower rising log starts at anchor Y.
81:D2A0  16  16   JSR $D1F0         ; Try the same constructor.
81:D2A3  16  16   STA $37           ; Save the address or zero.
81:D2A5  16  16   SEP #$20          ; Restore byte A for the timer.
81:D2A7   8  16   LDA #$10
81:D2A9   8  16   STA $0B           ; Reload 16 regardless of lower allocation success.
```

### 81:D2AB

Normalize successful or failed requests.

```asm
; Source    M   X   Instruction       Interpretation
81:D2AB  16  16   SEP #$30          ; The upper branch brings word A and the lower branch byte A. Both leave with byte registers.
81:D2AD   8   8   RTS               ; Early timer exits retain their incoming X8 or X16. RTS is width independent. The next body instruction at $D02C uses only byte A.
```

### 81:D2AE

Evaluate lifetime using the pile anchor even while the body is offset.

```asm
; Source    M   X   Instruction       Interpretation
81:D2AE   8   8   REP #$10          ; Use word indexes for coordinate saves, without changing byte A.
81:D2B0   8  16   LDX $05
81:D2B2   8  16   PHX               ; Push the current integer body X.
81:D2B3   8  16   LDX $08
81:D2B5   8  16   PHX               ; Push the current integer body Y.
81:D2B6   8  16   LDX $33
81:D2B8   8  16   STX $05           ; Substitute the original anchor X.
81:D2BA   8  16   LDX $35
81:D2BC   8  16   STX $08           ; Substitute the original anchor Y.
81:D2BE   8  16   JSL $82806E       ; Compare against camera-relative X in [-64,320) and Y in [-64,288) for ordinary coordinates. Carry set signals outside.
81:D2C2   8  16   PLX
81:D2C3   8  16   STX $08           ; Restore body Y without changing carry.
81:D2C5   8  16   PLX
81:D2C6   8  16   STX $05           ; Restore body X as well.
81:D2C8   8  16   BCC $81:D2CE      ; Within the retention rectangle keep the event.
81:D2CA   8  16   JSL $828387       ; Release the event record and clear the body status words. The cleanup leaves +$27 and the child records untouched.
81:D2CE   8  16   RTS               ; Both outcomes return with byte A and word indexes.
```

## Sources

- `docs/enemies/native/axemax-controller.md`
- `MegaEDXCore/Research/mmx1-axemax.json`
- `XSharpShared/Engine/Enemies/X1/X1AxeMaxCycle.cs`
- `XSharp/Engine/Entities/Enemies/AxeMax/AxeMaxLumberjack.cs`
- `XSharp/Engine/Entities/Enemies/AxeMax/AxeMaxTrunk.cs`
- `XSharp.Tests/AxeMaxNativeCycleTests.cs`
- `XSharp.Tests/AxeMaxProjectileSlotTests.cs`
- `docs/parity/native-code/x1/x1-proximity.md`
- `XSharp/Engine/Entities/Enemies/AxeMax/AxeMaxTrunkBase.cs`
- `XSharp/Engine/Players/X3CapsuleCollisionControl.cs`
- `XSharp.Tests/X1FullChargeMotionTests.cs`

## Open questions

- The native primary contact branch skips player Y displacement for nonnegative signed Y. AxeMaxTrunk.RisingDisplacement returns the positive value in that case. For example, a log at (100,100) and a player at (100,117) with a centered half-size (7,14) give X depth 18 and Y depth 1. Native $81:B2E4 bypasses the Y store and sets contact mask $08 before the side test. The managed helper returns (0,+1). This is a static boundary case. No live occurrence or final scene divergence is established.
- The native readiness gate tests an active upper link and its state four after maintenance. Managed AxeMaxLumberjack passes TrunkBase.IsReady, which requires the whole configured pile to be ready. Its release also checks the lower Ready property. These are different predicates. Reachability of a discrepancy was not tested.
- The slot scan, packed parameters and controller branches are for USA v1.0. The complete-pile X16 dispatch reads the high byte at +$03. The listed states assume that byte is zero. Static placement and routine coverage do not verify runtime admission, cross-revision equivalence or gameplay parity.

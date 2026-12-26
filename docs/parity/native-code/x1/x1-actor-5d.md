# X1 — Rangda Bangda room dispatch, component synchronization and defeat

X1 USA v1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. The only type 3 ID $5D in thirteen streams is stage $0A, index 76, block $A7, ROM $85:A2B3, parameter 0, flags 4, match 0 at (5344,128). This matches the stage package and the optional X1 boss registration for RangdaRoom. The native controller has separate dispatches for player alignment, camera alignment and allocation. Combat uses three component flags for victory and reads three slot pointers separately for its gauge. A single eye destruction changes both the number of random draws and the destinations of the next command. Wall completion is a shared byte. The defeat burst uses a global frame gate, with three RNG calls before each attempted allocation. A scan from $88:A985 (file $042985) with seed $1239 and three one-HP targets reaches progression two on t868. The next player check selects action $1A. The room itself keeps its terminal slot.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Room actor direct page | +$01 | 1 | Lifecycle word-table offset in bytes. Zero introduces the boss, two runs combat and four handles defeat. | `88:A985`, `88:AA48`, `88:AAAF` |
| Room actor direct page | +$02 | 1 | Byte offset into the active lifecycle directory. Introduction and defeat each use offsets 0 through 10 by twos. Combat uses 0, 2 and 4. | `88:A990`, `88:AA73`, `88:AA80`, `88:AB6D`, `88:ABE0`, `88:ACD9` |
| Room actor direct page | +$03 | 1 | Combat substate. Eyes use 0, 2 and 4. Wall and nose control also uses 6. The delay branch treats it as a one-time initialization flag. | `88:AA75`, `88:AA8F`, `88:AA93`, `88:AAC1`, `88:AB77`, `88:ABC8` |
| Room actor direct page | +$05 | 2 | Room X becomes the effect center at $1480 on defeat. | `88:AC06`, `84:A4EA` |
| Room actor direct page | +$08 | 2 | Room Y becomes $0080 on defeat. | `88:AC0B`, `84:A501` |
| Room actor direct page | +$0A | 1 | Type 3 ID $5D in the placement and bridge lookup. | `80:D556` |
| Room actor direct page | +$27 | 1 | Low seven bits contain intro HP or sum of child HP. Bit 7 is set when updating the gauge. | `88:A9A7`, `88:AA33`, `88:AA3E`, `88:AD8D` |
| Room actor direct page | +$33 | 2 | Little-endian left eye slot address. Selector zero. | `88:ACFA`, `88:AAFD`, `88:AB32`, `88:AD68` |
| Room actor direct page | +$35 | 2 | Little-endian right eye slot address. Selector one, allocated first. | `88:ACF6`, `88:AB0A`, `88:AB4A`, `88:AD72` |
| Room actor direct page | +$37 | 2 | Nose slot address stored with X wide after the allocator. | `88:AD28`, `88:ABA5`, `88:AD7C` |
| Room actor direct page | +$39 | 1 | One to three eye activations left in this series. Decremented only when the combined low flag bits are zero. | `88:AADA`, `88:AB67` |
| Room actor direct page | +$3A | 1 | Repeat budget, two through five. Sent to the commanded eye or both saved slots, then reused as wall +$34. | `88:AB1D`, `88:AB45`, `88:AB55`, `88:AD5B` |
| Room actor direct page | +$3B | 1 | Countdown in controller updates, reused for reveal, gauge filling, the 40-tick delay, the 255-tick burst and the 192-tick flash. | `88:A9F2`, `88:AA22`, `88:AA97`, `88:ABF7`, `88:AC78` |
| Room actor direct page | +$3D | 1 | Fixed-color intensity from 1 to 31. OR with $E0 enables all three components. | `88:AC71`, `88:AC82`, `88:AC88`, `88:ADB0`, `88:ADD7` |
| Room actor direct page | +$3E | 1 | Even byte displacement used for four reveal requests and incremented twice per request. | `88:A9A9`, `88:AA03`, `88:AA0D`, `88:AA0F` |
| Allocated enemy at 16-bit X | +$00 | 1 | Increment activates a free slot returned by the common allocator. | `88:ACE8`, `88:AD20`, `88:AD49` |
| Allocated enemy at 16-bit X | +$02 | 1 | Command byte. Eye values 2, 4, 6 and 8 dispatch single, chase, split and volley. Nose receives 2. Walls receive 2 or 4. | `88:AB02`, `88:AB0F`, `88:AB37`, `88:AB4F`, `88:ABA9`, `88:AD58` |
| Allocated enemy at 16-bit X | +$03 | 1 | Child action substate reset to zero when the room issues a new eye or nose command. | `88:AB05`, `88:AB12`, `88:AB3A`, `88:AB52`, `88:ABAC` |
| Allocated enemy at 16-bit X | +$05 | 2 | Integer X written from the selected eye socket or the nose center. | `88:AD08`, `88:AD2F` |
| Allocated enemy at 16-bit X | +$08 | 2 | Integer Y for the eye or nose. | `88:AD0E`, `88:AD35` |
| Allocated enemy at 16-bit X | +$0A | 1 | Child type $5E for either eye, $5F for nose and $60 for either wall. | `88:ACED`, `88:AD25`, `88:AD4E` |
| Allocated enemy at 16-bit X | +$0B | 1 | Side byte from the descending allocation ordinal, one for right or east, zero for left or west. | `88:ACF1`, `88:AD52` |
| Allocated enemy at 16-bit X | +$27 | 1 | HP of a linked eye or nose. The gauge helper reads all three without checking their flags. | `88:AD6A`, `88:AD74`, `88:AD7E` |
| Allocated enemy at 16-bit X | +$34 | 1 | Wall copy of the repeat budget. The close and reopen commands do not read it in their movement paths. | `88:AD5D` |
| Allocated enemy at 16-bit X | +$3A | 1 | Assigned eye repeat counter. Both reduced-path writes use the same value. | `88:AB1F`, `88:AB47`, `88:AB57` |
| Low WRAM | $0BAD | 2 | Player integer X. Unsigned admission threshold $1400. | `88:A9C7` |
| Low WRAM | $0BCF | 1 | Low seven player HP bits must be nonzero for the room to enter its victory delay. | `88:AA6A`, `88:AA6D` |
| Low WRAM | $1E56 | 2 | Camera X word used for the exact alignment wait. | `88:A9E2` |
| Low WRAM | $1E5E | 4 | Two adjacent camera words set to $1400 on reaching the room threshold. | `88:A9D6`, `88:A9D9` |
| Low WRAM | $1F0E | 2 | Gauge owner address copied directly from the room direct page. | `88:AA27` |
| Low WRAM | $1F3F | 2 | Left then right status bytes. Zero is idle, one is active and $80 is retired. The eye side is the byte index. | `88:AA5D`, `88:AA60`, `88:AAE1`, `88:AAE4`, `88:AB60`, `88:AE9F`, `88:B1CC`, `88:B137` |
| Low WRAM | $1F41 | 1 | Nose status with the same zero, one and $80 values. | `88:AA63`, `88:AB84`, `88:ABB2`, `88:B2A6`, `88:B2C9`, `88:B3DC` |
| Low WRAM | $1F42 | 1 | Shared wall completion byte. The parent polls for any nonzero value. No side counter is read. | `88:AB92`, `88:AB9A`, `88:ABD6`, `88:B46B`, `88:B5A2` |
| Low WRAM | $0B9C | 1 | Global clock controlling the burst, tremor and even-tick intensity changes. | `88:AC0E`, `88:AC7B`, `88:ACBB`, `84:A4C9` |
| Low WRAM | $00CB | 3 | Three consecutive level bytes start at 31 and decrement together on even global ticks. | `88:ACA2`, `88:ACA5`, `88:ACA8`, `88:ACC2`, `88:ACC5`, `88:ACC8` |
| Low WRAM | $1F23 | 1 | Completion byte set to one when all level decrements finish. | `88:ACCF` |
| Low WRAM | $1F7B | 1 | Stage control byte set to two before terminal dispatch. | `88:ACD4` |
| Data bank $86 | $D4EC | 8 | Two four-byte rows of little-endian X then Y for the eye sockets. | `88:AD05`, `88:AD0B` |
| Data bank $86 | $D4F4 | 16 | Sixteen round-count bytes indexed by the low nibble. | `88:AAD4`, `88:AAD7` |
| Data bank $86 | $D504 | 32 | Sixteen pairs of command bytes. First column left, second right. The pair offset is random AND $1E. | `88:AAEF`, `88:AAFF`, `88:AB0C` |
| Data bank $86 | $D524 | 2 | Reduced commands $06 and $08 indexed by random bit zero. | `88:AB2B`, `88:AB34`, `88:AB4C` |
| WRAM bank $7F | $D000 | 224 | COLDATA work area cleared in words. The two update routines move bytes in opposite directions before inserting the current encoded intensity. | `88:AE02`, `88:AD9E`, `88:ADAA`, `88:ADB4`, `88:ADC5`, `88:ADD1`, `88:ADDB`, `88:ADF7` |
| Low WRAM | $0AA1 | 7 | First HDMA descriptor for channel 7. The initial byte enables it, then the remaining six bytes select $40, $32, $00:0AD2 and bank $7F. | `88:AC4C`, `88:AC52`, `88:ACAB` |
| Low WRAM | $0B22 | 10 | Staged indirect runs copied to $0AD2 on ordinary publication. Pointers target $7F:D000, $7F:D070, $7F:D0E0. | `88:AC58`, `88:AC5E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F9AD` | `98 FB` | `80` | `80:FB98` | `80:D55A` | Type 3 ID $5D at $80:F8F3 plus twice $5D. |
| `80:FB99` | `85 A9 88` | encoded | `88:A985` | `80:FB98` | Long call to the Rangda room controller. |
| `84:A4D2` | `86 90 84` | encoded | `84:9086` | `84:A4D1` | Additional draw before computing position. |
| `84:A4DB` | `A2 88 80` | encoded | `80:88A2` | `84:A4DA` | Restore the incoming widths before the coordinate draws. |
| `84:A4E1` | `86 90 84` | encoded | `84:9086` | `84:A4E0` | Effect X draw. |
| `84:A4F8` | `86 90 84` | encoded | `84:9086` | `84:A4F7` | Effect Y draw. |
| `84:A515` | `62 A4 84` | encoded | `84:A462` | `84:A514` | Attempt a small-effect allocation. |
| `88:A98A` | `90 A9` | `88` | `88:A990` | `88:A987` | Introduction at byte offset $00. |
| `88:A98C` | `57 AA` | `88` | `88:AA57` | `88:A987` | Combat at byte offset $02. |
| `88:A98E` | `E0 AB` | `88` | `88:ABE0` | `88:A987` | Defeat at byte offset $04. |
| `88:A995` | `A1 A9` | `88` | `88:A9A1` | `88:A992` | Initialize at byte offset $00. |
| `88:A997` | `C5 A9` | `88` | `88:A9C5` | `88:A992` | Wait for player X at byte offset $02. |
| `88:A999` | `E0 A9` | `88` | `88:A9E0` | `88:A992` | Wait for camera X at byte offset $04. |
| `88:A99B` | `FB A9` | `88` | `88:A9FB` | `88:A992` | Reveal at byte offset $06. |
| `88:A99D` | `1C AA` | `88` | `88:AA1C` | `88:A992` | Attach gauge at byte offset $08. |
| `88:A99F` | `2B AA` | `88` | `88:AA2B` | `88:A992` | Fill and release at byte offset $0A. |
| `88:A9B1` | `11 80 82` | encoded | `82:8011` | `88:A9B0` | Initial word-selector load. |
| `88:A9BC` | `E6 9F 84` | encoded | `84:9FE6` | `88:A9BB` | Set the player lock. |
| `88:A9C2` | `A2 87 80` | encoded | `80:87A2` | `88:A9C1` | End the setup dispatch with a long tail call. |
| `88:A9F5` | `DD AC` | `88` | `88:ACDD` | `88:A9F4` | Allocate two eyes. |
| `88:A9F8` | `1A AD` | `88` | `88:AD1A` | `88:A9F7` | Allocate the nose. |
| `88:AA0A` | `11 80 82` | encoded | `82:8011` | `88:AA09` | One reveal step. |
| `88:AA43` | `CD 88 80` | encoded | `80:88CD` | `88:AA42` | End one gauge increment by queueing a command. |
| `88:AA4D` | `FE 9F 84` | encoded | `84:9FFE` | `88:AA4C` | Clear the player lock. |
| `88:AA53` | `A2 87 80` | encoded | `80:87A2` | `88:AA52` | End release with a long tail call. |
| `88:AA7D` | `00 80 84` | encoded | `84:8000` | `88:AA7C` | Map command removing the spike strip. |
| `88:AA86` | `66 AD` | `88` | `88:AD66` | `88:AA85` | Recompute gauge HP. |
| `88:AA89` | `C1 AA` | `88` | `88:AAC1` | `88:AA82` | Eye series at byte offset $00. |
| `88:AA8B` | `77 AB` | `88` | `88:AB77` | `88:AA82` | Wall and nose cycle at byte offset $02. |
| `88:AA8D` | `8F AA` | `88` | `88:AA8F` | `88:AA82` | Victory delay at byte offset $04. |
| `88:AA9A` | `85 9F 84` | encoded | `84:9F85` | `88:AA99` | Enter the temporary player state. |
| `88:AABD` | `E6 9F 84` | encoded | `84:9FE6` | `88:AABC` | Restore the player lock. |
| `88:AAC6` | `CC AA` | `88` | `88:AACC` | `88:AAC3` | Count rounds at byte offset $00. |
| `88:AAC8` | `DD AA` | `88` | `88:AADD` | `88:AAC3` | Issue eye command at byte offset $02. |
| `88:AACA` | `5D AB` | `88` | `88:AB5D` | `88:AAC3` | Poll eye completion at byte offset $04. |
| `88:AAD1` | `86 90 84` | encoded | `84:9086` | `88:AAD0` | Round-count RNG draw. |
| `88:AAEC` | `86 90 84` | encoded | `84:9086` | `88:AAEB` | Pair RNG draw. |
| `88:AAF7` | `86 90 84` | encoded | `84:9086` | `88:AAF6` | Side RNG draw. |
| `88:AB16` | `86 90 84` | encoded | `84:9086` | `88:AB15` | Two-eye repeat RNG draw. |
| `88:AB28` | `86 90 84` | encoded | `84:9086` | `88:AB27` | Reduced command RNG draw. |
| `88:AB3E` | `86 90 84` | encoded | `84:9086` | `88:AB3D` | Reduced repeat RNG draw. |
| `88:AB7C` | `84 AB` | `88` | `88:AB84` | `88:AB79` | Start walls at byte offset $00. |
| `88:AB7E` | `9A AB` | `88` | `88:AB9A` | `88:AB79` | Launch nose at byte offset $02. |
| `88:AB80` | `B2 AB` | `88` | `88:ABB2` | `88:AB79` | Monitor nose at byte offset $04. |
| `88:AB82` | `D6 AB` | `88` | `88:ABD6` | `88:AB79` | Wait for reopening at byte offset $06. |
| `88:AB98` | `3B AD` | `88` | `88:AD3B` | `88:AB97` | Allocate closing walls. |
| `88:ABCD` | `3B AD` | `88` | `88:AD3B` | `88:ABCC` | Allocate opening walls. |
| `88:ABE5` | `F1 AB` | `88` | `88:ABF1` | `88:ABE2` | Initialize burst at byte offset $00. |
| `88:ABE7` | `0E AC` | `88` | `88:AC0E` | `88:ABE2` | Burst update at byte offset $02. |
| `88:ABE9` | `42 AC` | `88` | `88:AC42` | `88:ABE2` | Initialize HDMA at byte offset $04. |
| `88:ABEB` | `7B AC` | `88` | `88:AC7B` | `88:ABE2` | Flash update at byte offset $06. |
| `88:ABED` | `BB AC` | `88` | `88:ACBB` | `88:ABE2` | Fade update at byte offset $08. |
| `88:ABEF` | `DC AC` | `88` | `88:ACDC` | `88:ABE2` | Terminal return at byte offset $0A. |
| `88:ABFE` | `7F 88 80` | encoded | `80:887F` | `88:ABFD` | Return to room recentering with byte registers. |
| `88:AC18` | `33 A3 84` | encoded | `84:A333` | `88:AC17` | Request tremor on the 32-tick boundary. |
| `88:AC3F` | `C6 A4 84` | encoded | `84:A4C6` | `88:AC3E` | Clock-gated effect service. |
| `88:AC62` | `FC AD` | `88` | `88:ADFC` | `88:AC61` | Clear work area. |
| `88:AC74` | `92 AD` | `88` | `88:AD92` | `88:AC73` | Initial single-byte central update. |
| `88:AC93` | `CD 88 80` | encoded | `80:88CD` | `88:AC92` | Return to the same timer decrement. |
| `88:ACB4` | `92 AD` | `88` | `88:AD92` | `88:ACB3` | Narrow update in the first interval. |
| `88:ACB8` | `B9 AD` | `88` | `88:ADB9` | `88:ACB7` | Wide update in the second interval. |
| `88:ACE3` | `21 83 82` | encoded | `82:8321` | `88:ACE2` | One eye slot per attempt. |
| `88:AD1B` | `21 83 82` | encoded | `82:8321` | `88:AD1A` | Independent nose allocation. |
| `88:AD44` | `21 83 82` | encoded | `82:8321` | `88:AD43` | One wall slot per attempt. |
| `88:B13B` | `98 83 82` | encoded | `82:8398` | `88:B13A` | Release an eye. |
| `88:B3E0` | `98 83 82` | encoded | `82:8398` | `88:B3DF` | Release the nose. |
| `88:B5A6` | `98 83 82` | encoded | `82:8398` | `88:B5A5` | Release a wall. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:D526` | `035526` | `88:AC52` | 7 | 1 | 1 | 7 | One enabled channel descriptor, mode $40 for indirect HDMA to COLDATA, source $00:0AD2 and indirect data in bank $7F. |
| `86:D52D` | `03552D` | `88:AC5E` | 10 | 1 | 1 | 10 | Three indirect runs and a terminator. Two runs request 112 single bytes each. One further transfer reads from $7F:D0E0 outside the 224-byte update buffer. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D550

Type 3 directory selection.

```asm
; Source    M   X   Instruction       Interpretation
80:D550   8   8   SEP #$20          ; Enemy sweeps set byte indices before dispatch. This entry also forces byte A.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear bit 7 at actor +$0E.
80:D556   8   8   LDA $0A           ; Load the actor ID from +$0A.
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Double $5D for byte offset $BA into the bank $80 word table.
```

### 80:FB98

Room trampoline.

```asm
; Source    M   X   Instruction       Interpretation
80:FB98   8   8   JSL $88A985       ; Call the room with the current enemy slot as direct page.
80:FB9C   8   8   RTS               ; RTS is width independent. Some handlers return with word A before the outer scan normalizes it.
```

### 84:A4C6

Defeat effect scheduling uses the global clock.

```asm
; Source    M   X   Instruction       Interpretation
84:A4C6   8   8   PHP               ; Save flags across the shared service.
84:A4C7   8   8   SEP #$30
84:A4C9   8   8   LDA $0B9C
84:A4CC   8   8   AND $0008         ; The room supplies mask three.
84:A4CF   8   8   BNE $84:A518      ; Skip every draw and allocation unless the two low global clock bits are zero.
84:A4D1   8   8   JSL $849086       ; Consume one RNG result before either position draw. An intervening peripheral call restores the widths.
```

### 84:A4DA

CPU command handoff.

```asm
; Source    M   X   Instruction       Interpretation
84:A4DA   8   8   JSL $8088A2       ; Restore the incoming widths before the coordinate draws.
```

### 84:A4DE

The next two draws position the attempted effect.

```asm
; Source    M   X   Instruction       Interpretation
84:A4DE   8   8   REP #$20
84:A4E0  16   8   JSL $849086       ; The second draw is masked for X.
84:A4E4  16   8   AND $0004
84:A4E7  16   8   STA $0004
84:A4EA  16   8   LDA $05
84:A4EC  16   8   CLC
84:A4ED  16   8   ADC $0000         ; Add the signed base displacement to the room X.
84:A4F0  16   8   CLC
84:A4F1  16   8   ADC $0004
84:A4F4  16   8   STA $0000         ; Store final X, from $1440 through $14BF inclusive.
84:A4F7  16   8   JSL $849086       ; The third draw is masked for Y.
84:A4FB  16   8   AND $0006
84:A4FE  16   8   STA $0006
84:A501  16   8   LDA $08
84:A503  16   8   CLC
84:A504  16   8   ADC $0002         ; Add the signed displacement to the room Y.
84:A507  16   8   CLC
84:A508  16   8   ADC $0006
84:A50B  16   8   STA $0002         ; Store final Y, from $0040 through $00BF inclusive.
84:A50E  16   8   LDA #$0508
84:A511  16   8   STA $0004         ; Prepare the effect parameters.
84:A514  16   8   JSL $84A462       ; Attempt allocation only after consuming all three RNG calls.
84:A518  16   8   PLP               ; Restore status even on the skipped path.
```

### 84:A519

Finish the shared tail call.

```asm
; Source    M   X   Instruction       Interpretation
84:A519   8   8   RTL               ; Return to the bank $80 bridge with the original byte widths.
```

### 88:A985

Three lifecycle branches.

```asm
; Source    M   X   Instruction       Interpretation
88:A985   8   8   LDX $01           ; Load the byte offset without scaling it.
88:A987   8   8   JMP ($A98A,X)     ; Select introduction, active room or defeat from the program bank.
```

### 88:A990

Six introduction steps.

```asm
; Source    M   X   Instruction       Interpretation
88:A990   8   8   LDX $02
88:A992   8   8   JMP ($A995,X)     ; Dispatch by the even offset in +$02.
```

### 88:A9A1

Initialize the encounter.

```asm
; Source    M   X   Instruction       Interpretation
88:A9A1   8   8   LDA #$02
88:A9A3   8   8   STA $02           ; Select the player-position wait.
88:A9A5   8   8   STA $30           ; Write two to the actor exclusion byte.
88:A9A7   8   8   STZ $27           ; Clear the room gauge.
88:A9A9   8   8   STZ $3E           ; Start the reveal offset at zero.
88:A9AB   8   8   REP #$10
88:A9AD   8  16   LDY #$0112        ; Load a word selector after widening Y.
88:A9B0   8  16   JSL $828011       ; The standard loader restores the incoming widths.
88:A9B4   8  16   SEP #$10          ; Return to byte indices.
88:A9B6   8   8   LDA #$08
88:A9B8   8   8   STA $1F08         ; Set the global byte to eight.
88:A9BB   8   8   JSL $849FE6       ; Enter player state $1E via the shared lock helper before a peripheral tail call.
```

### 88:A9C1

CPU command handoff.

```asm
; Source    M   X   Instruction       Interpretation
88:A9C1   8   8   JML $8087A2       ; End the setup dispatch with a long tail call.
```

### 88:A9C5

Wait for player X first.

```asm
; Source    M   X   Instruction       Interpretation
88:A9C5   8   8   REP #$20
88:A9C7  16   8   LDA $0BAD         ; Read the integer player X word.
88:A9CA  16   8   CMP #$1400
88:A9CD  16   8   BCC $88:A9DF      ; Keep waiting unsigned below 5120. Equality advances.
88:A9CF  16   8   LDX #$04
88:A9D1  16   8   STX $02           ; Only the state byte is written since X remains narrow.
88:A9D3  16   8   LDA #$1400
88:A9D6  16   8   STA $1E5E         ; Set the first camera bound to $1400.
88:A9D9  16   8   STA $1E60         ; Set the second to the same value.
88:A9DC  16   8   STZ $1E6E         ; Clear the word at $1E6E.
88:A9DF  16   8   RTL               ; Return with M = 16 on either path.
```

### 88:A9E0

Align camera X and attempt the parts once.

```asm
; Source    M   X   Instruction       Interpretation
88:A9E0   8   8   REP #$20
88:A9E2  16   8   LDA $1E56         ; Read camera X independently of player X. A prior player X of 5120 advances the phase. On the next dispatch even 5119 is accepted if this camera word now equals 5120.
88:A9E5  16   8   CMP #$1400
88:A9E8  16   8   SEP #$20
88:A9EA   8   8   BNE $88:A9FA      ; Require exact equality to $1400. SEP preserved the comparison.
88:A9EC   8   8   LDA #$06
88:A9EE   8   8   STA $02           ; Advance before any allocations are attempted.
88:A9F0   8   8   LDA #$08
88:A9F2   8   8   STA $3B           ; Start the first eight-tick interval.
88:A9F4   8   8   JSR $ACDD         ; Attempt eye one, then eye zero.
88:A9F7   8   8   JSR $AD1A         ; Attempt the nose even after a failed eye allocation. Zero, one, two and three free regular slots produce 2,3,3,3 total allocation attempts. A missing eye does not cancel the nose attempt.
88:A9FA   8   8   RTL
```

### 88:A9FB

Four reveal requests eight updates apart.

```asm
; Source    M   X   Instruction       Interpretation
88:A9FB   8   8   DEC $3B
88:A9FD   8   8   BNE $88:AA1B      ; A nonzero countdown skips the request.
88:A9FF   8   8   LDA #$08
88:AA01   8   8   STA $3B           ; Reload eight.
88:AA03   8   8   LDA $3E
88:AA05   8   8   CLC
88:AA06   8   8   ADC #$B8          ; The selector equals $B8 plus the current even byte offset.
88:AA08   8   8   TAY
88:AA09   8   8   JSL $828011       ; Ordinary loader receives Y = $B8, $BA, $BC or $BE.
88:AA0D   8   8   INC $3E
88:AA0F   8   8   INC $3E           ; The two increments advance one word entry.
88:AA11   8   8   LDA $3E
88:AA13   8   8   CMP #$08
88:AA15   8   8   BCC $88:AA1B      ; Repeat while the updated offset is below eight.
88:AA17   8   8   LDA #$08
88:AA19   8   8   STA $02           ; After the fourth request select gauge setup.
88:AA1B   8   8   RTL
```

### 88:AA1C

Publish the gauge owner.

```asm
; Source    M   X   Instruction       Interpretation
88:AA1C   8   8   LDA #$0A
88:AA1E   8   8   STA $02           ; Advance to periodic filling.
88:AA20   8   8   LDA #$02
88:AA22   8   8   STA $3B           ; Load two updates until the first increment.
88:AA24   8   8   REP #$20
88:AA26  16   8   TDC
88:AA27  16   8   STA $1F0E         ; Save the room direct-page address as a word.
88:AA2A  16   8   RTL               ; Return with a word accumulator.
```

### 88:AA2B

Fill low HP bits on alternate dispatches.

```asm
; Source    M   X   Instruction       Interpretation
88:AA2B   8   8   DEC $3B
88:AA2D   8   8   BNE $88:AA56      ; Skip until the timer reaches zero.
88:AA2F   8   8   LDA #$02
88:AA31   8   8   STA $3B           ; Reload two before comparing.
88:AA33   8   8   LDA $27
88:AA35   8   8   AND #$7F          ; Ignore gauge bit 7.
88:AA37   8   8   CMP #$20
88:AA39   8   8   BEQ $88:AA46      ; Test before incrementing. The release requires one more two-tick interval after the 32nd increment.
88:AA3B   8   8   INC A
88:AA3C   8   8   ORA #$80
88:AA3E   8   8   STA $27           ; Store the incremented low value with bit 7 set before the peripheral tail call.
```

### 88:AA42

CPU command handoff.

```asm
; Source    M   X   Instruction       Interpretation
88:AA42   8   8   JML $8088CD       ; End one gauge increment by queueing a command.
```

### 88:AA46

Release control on a subsequent full-gauge check.

```asm
; Source    M   X   Instruction       Interpretation
88:AA46   8   8   LDA #$02          ; Gauge setup t35 leads to 32 increments on t37..99 odd and release on t101.
88:AA48   8   8   STA $01           ; Enter combat lifecycle $02.
88:AA4A   8   8   STZ $02           ; Select the eye branch.
88:AA4C   8   8   JSL $849FFE       ; Clear the player state fields before the external tail call.
```

### 88:AA52

CPU command handoff.

```asm
; Source    M   X   Instruction       Interpretation
88:AA52   8   8   JML $8087A2       ; End release with a long tail call.
```

### 88:AA56

Intervening fill tick.

```asm
; Source    M   X   Instruction       Interpretation
88:AA56   8   8   RTL               ; Return without updating the gauge.
```

### 88:AA57

Victory depends on retirement flags and a living player.

```asm
; Source    M   X   Instruction       Interpretation
88:AA57   8   8   LDA $02
88:AA59   8   8   CMP #$04
88:AA5B   8   8   BEQ $88:AA80      ; Once waiting for defeat, bypass the victory gate.
88:AA5D   8   8   LDA $1F3F
88:AA60   8   8   AND $1F40
88:AA63   8   8   AND $1F41         ; Combine both eye flags and the nose flag by bitwise AND. The two eye retirements precede the last nose hit at t315. The nose writes $80 on t316. Victory becomes eligible at t317.
88:AA66   8   8   CMP #$80
88:AA68   8   8   BNE $88:AA80      ; Only a combined byte exactly equal to $80 qualifies.
88:AA6A   8   8   LDA $0BCF
88:AA6D   8   8   AND #$7F
88:AA6F   8   8   BEQ $88:AA80      ; Skip the transition if the low seven player HP bits are zero.
88:AA71   8   8   LDA #$04
88:AA73   8   8   STA $02           ; Select the combat delay branch.
88:AA75   8   8   STZ $03           ; Reset its local phase.
88:AA77   8   8   STA $0BD8         ; Write four to the player exclusion byte.
88:AA7A   8   8   LDA #$02
88:AA7C   8   8   JML $848000       ; Tail-call map command two to remove spikes. This dispatch skips the usual health recomputation. The $84:BA8E program changes six map IDs from 3 to 4, X=5200..5280 at 16-pixel intervals and Y=208.
```

### 88:AA80

Normal combat updates one branch, then the gauge.

```asm
; Source    M   X   Instruction       Interpretation
88:AA80   8   8   LDX $02
88:AA82   8   8   JSR ($AA89,X)     ; Use +$02 as the byte offset for a same-bank indirect subroutine call.
88:AA85   8   8   JSR $AD66         ; Recompute the room HP after the subroutine returns. The wall allocator may leave X wide. AD66 widens it explicitly.
88:AA88   8   8   RTL               ; Return after the gauge routine has restored byte indices.
```

### 88:AA8F

Start the defeat delay on the next combat dispatch.

```asm
; Source    M   X   Instruction       Interpretation
88:AA8F   8   8   LDX $03
88:AA91   8   8   BNE $88:AAA9      ; Nonzero local phase selects the countdown.
88:AA93   8   8   INC $03           ; Initialize only once.
88:AA95   8   8   LDA #$28
88:AA97   8   8   STA $3B           ; Load 40 without decrementing on this dispatch.
88:AA99   8   8   JSL $849F85       ; Request the shared player-state transition to $18. The player is already excluded at t317. Action $18 begins on t318 and action $1E on t358.
88:AA9D   8   8   LDA #$01
88:AA9F   8   8   STA $1F13         ; Set the first global update flag.
88:AAA2   8   8   STA $1F14         ; Set the second.
88:AAA5   8   8   STA $1F17         ; Set $1F17, selecting the restricted effect sweep at $80:D293.
88:AAA8   8   8   RTS
```

### 88:AAA9

After forty decrements enter defeat.

```asm
; Source    M   X   Instruction       Interpretation
88:AAA9   8   8   DEC $3B
88:AAAB   8   8   BNE $88:AAC0      ; While nonzero the caller still recomputes health.
88:AAAD   8   8   LDA #$04
88:AAAF   8   8   STA $01           ; Set lifecycle $04.
88:AAB1   8   8   STZ $02           ; Start at the first defeat branch.
88:AAB3   8   8   STZ $1F13         ; Clear the first update flag.
88:AAB6   8   8   STZ $1F14         ; Clear the second.
88:AAB9   8   8   STZ $1F17         ; Restore the ordinary effect sweep.
88:AABC   8   8   JSL $849FE6       ; Request the shared player lock.
88:AAC0   8   8   RTS
```

### 88:AAC1

Eye substate directory.

```asm
; Source    M   X   Instruction       Interpretation
88:AAC1   8   8   LDX $03
88:AAC3   8   8   JMP ($AAC6,X)     ; Three byte offsets select round count, command issue and completion polling.
```

### 88:AACC

Draw the round count on a separate update.

```asm
; Source    M   X   Instruction       Interpretation
88:AACC   8   8   LDA #$02
88:AACE   8   8   STA $03           ; Set command-issue substate.
88:AAD0   8   8   JSL $849086       ; Draw once. The generator preserves status and indices. For seed $1239 the first result leaves $366F and selects two rounds on t102.
88:AAD4   8   8   AND #$0F          ; Use the low nibble as a byte index.
88:AAD6   8   8   TAX
88:AAD7   8   8   LDA $D4F4,X       ; Read one of sixteen counts, all between one and three.
88:AADA   8   8   STA $39           ; Save the count and return before issuing any command.
88:AADC   8   8   RTS
```

### 88:AADD

Choose an attack pair and then one side.

```asm
; Source    M   X   Instruction       Interpretation
88:AADD   8   8   LDA #$04
88:AADF   8   8   STA $03           ; Select polling before writing a command.
88:AAE1   8   8   LDA $1F3F
88:AAE4   8   8   ORA $1F40
88:AAE7   8   8   BMI $88:AB25      ; Either eye flag with bit 7 set selects the reduced path, including the case where both are set.
88:AAE9   8   8   REP #$10
88:AAEB   8  16   JSL $849086       ; First draw supplies a pair offset. Three draws on t103 leave $BDB8 and issue command two to the right eye.
88:AAEF   8  16   AND #$1E          ; Even offsets from zero to thirty select sixteen pairs.
88:AAF1   8  16   XBA
88:AAF2   8  16   LDA #$00
88:AAF4   8  16   XBA
88:AAF5   8  16   TAY               ; The preceding exchanges zero-extend the offset into word Y.
88:AAF6   8  16   JSL $849086       ; A separate draw supplies the side.
88:AAFA   8  16   LSR A
88:AAFB   8  16   BCS $88:AB0A      ; Low bit one chooses the right eye.
88:AAFD   8  16   LDX $33           ; Otherwise use the left address.
88:AAFF   8  16   LDA $D504,Y       ; Read the first byte of the pair.
88:AB02   8  16   STA $0002,X       ; Write left eye action.
88:AB05   8  16   STZ $0003,X       ; Restart its action substate.
88:AB08   8  16   BRA $88:AB15      ; Join the repeat draw.
```

### 88:AB0A

Right side uses the second byte of the same pair.

```asm
; Source    M   X   Instruction       Interpretation
88:AB0A   8  16   LDX $35           ; Fetch the right slot pointer.
88:AB0C   8  16   LDA $D505,Y       ; Read the adjacent command with the same Y.
88:AB0F   8  16   STA $0002,X       ; Write right eye action.
88:AB12   8  16   STZ $0003,X       ; Restart its substate.
```

### 88:AB15

Set the repeat budget after either side selection.

```asm
; Source    M   X   Instruction       Interpretation
88:AB15   8  16   JSL $849086       ; Draw once more, preserving X.
88:AB19   8  16   AND #$03          ; Mask to 0 through 3 before adding two.
88:AB1B   8  16   INC A
88:AB1C   8  16   INC A
88:AB1D   8  16   STA $3A           ; Keep a room copy of 2 through 5.
88:AB1F   8  16   STA $003A,X       ; Write the same byte to the chosen eye.
88:AB22   8  16   SEP #$10          ; Restore byte indices.
88:AB24   8   8   RTS
```

### 88:AB25

The reduced path writes both saved eye addresses.

```asm
; Source    M   X   Instruction       Interpretation
88:AB25   8   8   REP #$10
88:AB27   8  16   JSL $849086       ; Use one draw for the low-bit selector, with no side draw.
88:AB2B   8  16   AND #$01
88:AB2D   8  16   XBA
88:AB2E   8  16   LDA #$00
88:AB30   8  16   XBA
88:AB31   8  16   TAY               ; Zero-extend the index into Y.
88:AB32   8  16   LDX $33           ; Load the left pointer unconditionally.
88:AB34   8  16   LDA $D524,Y       ; Read $06 or $08 at offsets zero and one.
88:AB37   8  16   STA $0002,X       ; Write the left command even if its retired flag selected this path.
88:AB3A   8  16   STZ $0003,X       ; Reset the left action phase.
88:AB3D   8  16   JSL $849086       ; One additional draw supplies a shared repeat count.
88:AB41   8  16   AND #$03
88:AB43   8  16   INC A
88:AB44   8  16   INC A
88:AB45   8  16   STA $3A           ; Keep the room copy.
88:AB47   8  16   STA $003A,X       ; Write the left count.
88:AB4A   8  16   LDX $35           ; Switch to the right pointer without rechecking its flag.
88:AB4C   8  16   LDA $D524,Y       ; Y still indexes the same reduced entry.
88:AB4F   8  16   STA $0002,X       ; Write the right command. On t136 the retired right eye still receives command eight and repeat four. The live left eye also receives both fields.
88:AB52   8  16   STZ $0003,X       ; Reset the right phase.
88:AB55   8  16   LDA $3A
88:AB57   8  16   STA $003A,X       ; Reuse the saved count. No additional random draw occurs.
88:AB5A   8  16   SEP #$10
88:AB5C   8   8   RTS
```

### 88:AB5D

Poll the low bits of both eye flags.

```asm
; Source    M   X   Instruction       Interpretation
88:AB5D   8   8   LDA $1F3F
88:AB60   8   8   ORA $1F40
88:AB63   8   8   AND #$7F          ; Ignore the retirement bits after OR.
88:AB65   8   8   BNE $88:AB76      ; Any low bit still set defers the next round.
88:AB67   8   8   DEC $39           ; Consume one round once neither eye reports busy.
88:AB69   8   8   BNE $88:AB72      ; A remaining round returns to command issue.
88:AB6B   8   8   LDA #$02
88:AB6D   8   8   STA $02           ; Otherwise switch to the wall and nose branch.
88:AB6F   8   8   STZ $03           ; Clear its local phase.
88:AB71   8   8   RTS
```

### 88:AB72

Continue the current eye series.

```asm
; Source    M   X   Instruction       Interpretation
88:AB72   8   8   LDA #$02
88:AB74   8   8   STA $03           ; Return to command issue without drawing another round count.
88:AB76   8   8   RTS               ; The busy branch enters only at this RTS.
```

### 88:AB77

Four wall and nose substates.

```asm
; Source    M   X   Instruction       Interpretation
88:AB77   8   8   LDX $03
88:AB79   8   8   JMP ($AB7C,X)     ; Index the word directory with +$03.
```

### 88:AB84

Check whether the nose can start a cycle.

```asm
; Source    M   X   Instruction       Interpretation
88:AB84   8   8   LDA $1F41
88:AB87   8   8   BPL $88:AB8E      ; A clear sign bit permits a closing request.
88:AB89   8   8   STZ $02           ; A retired nose returns the room to eye rounds.
88:AB8B   8   8   STZ $03           ; Reset the count-selection phase.
88:AB8D   8   8   RTS
```

### 88:AB8E

Start closing walls.

```asm
; Source    M   X   Instruction       Interpretation
88:AB8E   8   8   LDA #$02
88:AB90   8   8   STA $03           ; Advance to the close-completion poll.
88:AB92   8   8   STZ $1F42         ; Clear the shared completion byte before allocation.
88:AB95   8   8   LDA #$02
88:AB97   8   8   JMP $AD3B         ; Tail-call the paired allocator with command two.
```

### 88:AB9A

A single nonzero wall signal releases the nose.

```asm
; Source    M   X   Instruction       Interpretation
88:AB9A   8   8   LDA $1F42         ; The right wall acknowledges on t234. The t235 nose command precedes the second wall retirement on t236.
88:AB9D   8   8   BEQ $88:ABB1      ; Wait only while the shared byte is zero.
88:AB9F   8   8   LDA #$04
88:ABA1   8   8   STA $03           ; Select the nose monitor.
88:ABA3   8   8   REP #$10
88:ABA5   8  16   LDX $37           ; Read the saved nose pointer with 16-bit X.
88:ABA7   8  16   LDA #$02
88:ABA9   8  16   STA $0002,X       ; Write nose action two.
88:ABAC   8  16   STZ $0003,X       ; Restart its substate.
88:ABAF   8  16   SEP #$10          ; Restore byte indices.
88:ABB1   8   8   RTS
```

### 88:ABB2

Idle nose with both eyes retired.

```asm
; Source    M   X   Instruction       Interpretation
88:ABB2   8   8   LDA $1F41
88:ABB5   8   8   BNE $88:ABCF      ; Nonzero nose flag branches to the sign test.
88:ABB7   8   8   LDA $1F3F
88:ABBA   8   8   AND $1F40         ; AND the two eye flags.
88:ABBD   8   8   CMP #$80
88:ABBF   8   8   BNE $88:ABC6      ; Reopen unless the combined result is exactly $80.
88:ABC1   8   8   LDA #$02
88:ABC3   8   8   STA $03           ; Return to the completion poll without clearing the prior close signal or allocating walls. A following dispatch can relaunch the nose.
88:ABC5   8   8   RTS
```

### 88:ABC6

Request reopening when an eye remains.

```asm
; Source    M   X   Instruction       Interpretation
88:ABC6   8   8   LDA #$06
88:ABC8   8   8   STA $03           ; Set the opening wait state.
88:ABCA   8   8   LDA #$04
88:ABCC   8   8   JMP $AD3B         ; Request command four. This caller does not clear $1F42 before allocation. New walls clear it at initialization.
```

### 88:ABCF

Distinguish a busy nose from a destroyed one.

```asm
; Source    M   X   Instruction       Interpretation
88:ABCF   8   8   BPL $88:ABD5      ; Positive means keep waiting, using flags from the original nose-byte load.
88:ABD1   8   8   STZ $02           ; A negative byte switches directly to the eye branch.
88:ABD3   8   8   STZ $03           ; Restart its round count. No opening request occurs on this path.
88:ABD5   8   8   RTS
```

### 88:ABD6

Complete an opening cycle.

```asm
; Source    M   X   Instruction       Interpretation
88:ABD6   8   8   LDA $1F42
88:ABD9   8   8   BEQ $88:ABDF      ; Wait on zero.
88:ABDB   8   8   STZ $02           ; The first nonzero signal selects eye rounds.
88:ABDD   8   8   STZ $03           ; Restart at count selection.
88:ABDF   8   8   RTS
```

### 88:ABE0

Six defeat steps.

```asm
; Source    M   X   Instruction       Interpretation
88:ABE0   8   8   LDX $02
88:ABE2   8   8   JMP ($ABE5,X)     ; Index the final program-bank directory using +$02.
```

### 88:ABF1

Set up the burst phase.

```asm
; Source    M   X   Instruction       Interpretation
88:ABF1   8   8   LDA #$02
88:ABF3   8   8   STA $02           ; Select the burst update.
88:ABF5   8   8   LDA #$FF
88:ABF7   8   8   STA $3B           ; Load 255 before publishing the transition request.
88:ABF9   8   8   LDY #$02          ; Select parameter two for the CPU command ring.
88:ABFB   8   8   LDA #$F6          ; Supply its command byte. The next block issues the call.
```

### 88:ABFD

CPU command handoff.

```asm
; Source    M   X   Instruction       Interpretation
88:ABFD   8   8   JSL $80887F       ; Return to room recentering with byte registers.
```

### 88:AC01

Move the room origin to the effect center.

```asm
; Source    M   X   Instruction       Interpretation
88:AC01   8   8   REP #$20
88:AC03  16   8   LDA #$1480
88:AC06  16   8   STA $05           ; Set world X to $1480.
88:AC08  16   8   LDA #$0080
88:AC0B  16   8   STA $08           ; Set world Y to $0080.
88:AC0D  16   8   RTL               ; Return with word A.
```

### 88:AC0E

Gate tremor with the global clock and request burst effects.

```asm
; Source    M   X   Instruction       Interpretation
88:AC0E   8   8   LDA $0B9C
88:AC11   8   8   AND #$1F          ; Retain five low clock bits.
88:AC13   8   8   BNE $88:AC1B      ; Skip the tremor unless those bits are zero.
88:AC15   8   8   LDA #$20
88:AC17   8   8   JSL $84A333       ; Request the shared tremor with duration $20. It restores P.
88:AC1B   8   8   DEC $3B           ; Count down the burst.
88:AC1D   8   8   BNE $88:AC23      ; Leave the phase unchanged until zero.
88:AC1F   8   8   LDA #$04
88:AC21   8   8   STA $02           ; Select flash setup but continue through the last effect request.
88:AC23   8   8   REP #$20
88:AC25  16   8   LDA #$FFC0
88:AC28  16   8   STA $0000         ; Set X displacement to minus 64.
88:AC2B  16   8   STA $0002         ; Set Y displacement to minus 64.
88:AC2E  16   8   LDA #$007F
88:AC31  16   8   STA $0004         ; Use a seven-bit mask on each coordinate draw.
88:AC34  16   8   STA $0006         ; The same mask applies to Y.
88:AC37  16   8   SEP #$20
88:AC39   8   8   LDA #$03
88:AC3B   8   8   STA $0008         ; Set the global clock mask to three.
88:AC3E   8   8   JML $84A4C6       ; Tail-call the shared effect service on every burst update, including the terminal one. All 255 calls run on t360..614. The mask admits t360,364,...,612 and consumes 192 RNG calls even with no vacancy.
```

### 88:AC42

Configure indirect HDMA and start the flash timer.

```asm
; Source    M   X   Instruction       Interpretation
88:AC42   8   8   LDA #$06
88:AC44   8   8   STA $02           ; Set the next step to six.
88:AC46   8   8   PHB               ; Save the data bank before block moves change it.
88:AC47   8   8   REP #$30
88:AC49  16  16   LDX #$D526
88:AC4C  16  16   LDY #$0AA1
88:AC4F  16  16   LDA #$0006
88:AC52  16  16   MVN $86,$00       ; Move seven configuration bytes from $86:D526 to $00:0AA1. Block length is A plus one.
88:AC55  16  16   LDX #$D52D
88:AC58  16  16   LDY #$0B22
88:AC5B  16  16   LDA #$0009
88:AC5E  16  16   MVN $86,$00       ; Move ten further bytes from $86:D52D to $00:0B22.
88:AC61  16  16   JSR $ADFC         ; Clear the 224-byte COLDATA buffer with word registers.
88:AC64  16  16   SEP #$30
88:AC66   8   8   PLB               ; Restore the previous data bank.
88:AC67   8   8   LDA #$3F
88:AC69   8   8   STA $00CA         ; Set the control byte to $3F.
88:AC6C   8   8   STZ $00CB         ; Clear the first level byte.
88:AC6F   8   8   LDA #$01
88:AC71   8   8   STA $3D           ; Initialize the intensity to one.
88:AC73   8   8   JSR $AD92         ; Run the narrow update once immediately.
88:AC76   8   8   LDA #$C0
88:AC78   8   8   STA $3B           ; Start a 192-update countdown.
88:AC7A   8   8   RTL
```

### 88:AC7B

Raise intensity on even global ticks.

```asm
; Source    M   X   Instruction       Interpretation
88:AC7B   8   8   LDA $0B9C
88:AC7E   8   8   AND #$01
88:AC80   8   8   BNE $88:AC8A      ; On odd ticks only the timer section runs.
88:AC82   8   8   LDA $3D
88:AC84   8   8   CMP #$1F
88:AC86   8   8   BEQ $88:AC8A      ; Stop raising intensity at 31.
88:AC88   8   8   INC $3D           ; Increment the level by one.
88:AC8A   8   8   LDA $3B
88:AC8C   8   8   CMP #$B0
88:AC8E   8   8   BNE $88:AC96      ; An intervening command runs only when the pre-decrement timer is $B0.
```

### 88:AC90

CPU command handoff.

```asm
; Source    M   X   Instruction       Interpretation
88:AC90   8   8   LDA #$21          ; Only pre-decrement $B0 reaches this neutral-parameter request.
88:AC92   8   8   JSL $8088CD       ; Return to the same timer decrement. The pre-decrement comparison fires on t632.
```

### 88:AC96

Switch to fading on expiry.

```asm
; Source    M   X   Instruction       Interpretation
88:AC96   8   8   DEC $3B           ; Decrement once regardless of clock parity.
88:AC98   8   8   LDA $3B
88:AC9A   8   8   BNE $88:ACAF      ; A nonzero post-decrement count selects one of the two COLDATA updates.
88:AC9C   8   8   LDA #$08
88:AC9E   8   8   STA $02           ; Select fade step eight.
88:ACA0   8   8   LDA #$1F
88:ACA2   8   8   STA $00CB         ; Set the first level byte to 31.
88:ACA5   8   8   STA $00CC         ; Set the second to 31.
88:ACA8   8   8   STA $00CD         ; Set the third to 31.
88:ACAB   8   8   STZ $0AA1         ; Disable channel 7 by clearing its descriptor enable byte.
88:ACAE   8   8   RTL
```

### 88:ACAF

Select the narrow update from the remaining count.

```asm
; Source    M   X   Instruction       Interpretation
88:ACAF   8   8   CMP #$B0
88:ACB1   8   8   BCC $88:ACB7      ; Counts below 176 select the wider update.
88:ACB3   8   8   JSR $AD92         ; Counts 191 through 176 use the narrow helper.
88:ACB6   8   8   RTL
```

### 88:ACB7

Use the wider update for the rest of the flash.

```asm
; Source    M   X   Instruction       Interpretation
88:ACB7   8   8   JSR $ADB9         ; Counts 175 through one invoke the second helper.
88:ACBA   8   8   RTL
```

### 88:ACBB

Apply 31 even-tick decrements and publish completion.

```asm
; Source    M   X   Instruction       Interpretation
88:ACBB   8   8   LDA $0B9C
88:ACBE   8   8   AND #$01
88:ACC0   8   8   BNE $88:ACDB      ; Odd global clock values defer all three decrements.
88:ACC2   8   8   DEC $00CB         ; Decrement level byte one.
88:ACC5   8   8   DEC $00CC         ; Decrement byte two.
88:ACC8   8   8   DEC $00CD         ; Decrement byte three, setting the flags for termination.
88:ACCB   8   8   BNE $88:ACDB      ; Return while the third level is nonzero.
88:ACCD   8   8   LDA #$01
88:ACCF   8   8   STA $1F23         ; Set the completion flag to one. At t868, 553 visits after the third pellet, the room sets the player request. $81:8258 then selects $1A and returns at $81:96E4.
88:ACD2   8   8   LDA #$02
88:ACD4   8   8   STA $1F7B         ; Set the stage control byte to two.
88:ACD7   8   8   LDA #$0A
88:ACD9   8   8   STA $02           ; Select the terminal step $0A.
88:ACDB   8   8   RTL
```

### 88:ACDC

Terminal lifecycle dispatch.

```asm
; Source    M   X   Instruction       Interpretation
88:ACDC   8   8   RTL               ; Return immediately. This step does not clear the room slot.
```

### 88:ACDD

Allocate right eye first, then left.

```asm
; Source    M   X   Instruction       Interpretation
88:ACDD   8   8   REP #$10
88:ACDF   8  16   LDY #$0001        ; Start 16-bit Y at one.
88:ACE2   8  16   JSL $828321       ; The shared enemy allocator scans 15 slots at $0E68 in $40-byte steps. It returns byte A, word X and Z set on a free slot.
88:ACE6   8  16   BNE $88:AD17      ; Abort this loop on failure without undoing any earlier eye.
88:ACE8   8  16   INC $0000,X       ; Activate the selected slot.
88:ACEB   8  16   LDA #$5E
88:ACED   8  16   STA $000A,X       ; Set actor ID $5E.
88:ACF0   8  16   TYA
88:ACF1   8  16   STA $000B,X       ; Store the side selected by Y.
88:ACF4   8  16   BEQ $88:ACFA      ; Zero selects the left pointer.
88:ACF6   8  16   STX $35           ; Remember the right slot address.
88:ACF8   8  16   BRA $88:ACFC      ; Join common socket initialization.
```

### 88:ACFA

Keep the left slot address.

```asm
; Source    M   X   Instruction       Interpretation
88:ACFA   8  16   STX $33           ; Store the second eye pointer as a word.
```

### 88:ACFC

Index four-byte socket rows by side.

```asm
; Source    M   X   Instruction       Interpretation
88:ACFC   8  16   PHY               ; Preserve the ordinal while Y is used for table lookup.
88:ACFD   8  16   REP #$20
88:ACFF  16  16   AND #$00FF
88:AD02  16  16   ASL A
88:AD03  16  16   ASL A
88:AD04  16  16   TAY               ; Four times the zero-extended ordinal selects X then Y.
88:AD05  16  16   LDA $D4EC,Y       ; Side zero uses $1448, side one $14B8.
88:AD08  16  16   STA $0005,X       ; Store the integer socket X.
88:AD0B  16  16   LDA $D4EE,Y       ; Both Y values equal $0053.
88:AD0E  16  16   STA $0008,X       ; Store the integer socket Y.
88:AD11  16  16   SEP #$20
88:AD13   8  16   PLY
88:AD14   8  16   DEY
88:AD15   8  16   BPL $88:ACE2      ; Repeat once when the decremented ordinal is zero.
88:AD17   8  16   SEP #$10          ; Restore byte indices on exhaustion or success.
88:AD19   8   8   RTS
```

### 88:AD1A

The nose requests its own slot.

```asm
; Source    M   X   Instruction       Interpretation
88:AD1A   8   8   JSL $828321       ; The callee explicitly widens both registers at $82:8321 and returns with A narrow but X and Y wide.
```

### 88:AD1E

Initialize the nose with a word slot index.

```asm
; Source    M   X   Instruction       Interpretation
88:AD1E   8  16   BNE $88:AD38      ; A failed allocation skips all writes.
88:AD20   8  16   INC $0000,X       ; Activate the selected slot.
88:AD23   8  16   LDA #$5F
88:AD25   8  16   STA $000A,X       ; Set child type $5F.
88:AD28   8  16   STX $37           ; Store the nose slot pointer as a word despite the byte-width entry to this subroutine.
88:AD2A   8  16   REP #$20
88:AD2C  16  16   LDA #$1480
88:AD2F  16  16   STA $0005,X       ; Set X to $1480.
88:AD32  16  16   LDA #$0088
88:AD35  16  16   STA $0008,X       ; Set Y to $0088.
88:AD38  16  16   SEP #$30          ; Restore both byte widths on either exit.
88:AD3A   8   8   RTS
```

### 88:AD3B

Allocate the paired walls one slot at a time.

```asm
; Source    M   X   Instruction       Interpretation
88:AD3B   8   8   REP #$10
88:AD3D   8  16   STA $0000         ; Save caller command two or four across allocation.
88:AD40   8  16   LDY #$0001        ; Try side one before side zero.
88:AD43   8  16   JSL $828321       ; Use the same enemy pool as the room components.
88:AD47   8  16   BNE $88:AD63      ; Stop immediately on failure. There is no rollback or two-slot preflight.
88:AD49   8  16   INC $0000,X       ; Activate one wall.
88:AD4C   8  16   LDA #$60
88:AD4E   8  16   STA $000A,X       ; Set type $60.
88:AD51   8  16   TYA
88:AD52   8  16   STA $000B,X       ; Set wall side.
88:AD55   8  16   LDA $0000
88:AD58   8  16   STA $0002,X       ; Set the wall motion command from the saved byte.
88:AD5B   8  16   LDA $3A
88:AD5D   8  16   STA $0034,X       ; Copy the room repeat budget into wall +$34.
88:AD60   8  16   DEY
88:AD61   8  16   BPL $88:AD43      ; Iterate for side zero after side one.
88:AD63   8  16   SEP #$20          ; Only A is narrowed. Word indices survive this return to $88:AA85.
88:AD65   8  16   RTS
```

### 88:AD66

Sum all three child HP values independently of retirement flags.

```asm
; Source    M   X   Instruction       Interpretation
88:AD66   8   8   REP #$10          ; Widen X explicitly. Wall allocation already returns with wide X.
88:AD68   8  16   LDX $33           ; Load left slot address.
88:AD6A   8  16   LDA $0027,X
88:AD6D   8  16   AND #$7F
88:AD6F   8  16   STA $0000         ; Keep low seven HP bits in scratch byte zero.
88:AD72   8  16   LDX $35           ; Load right slot address.
88:AD74   8  16   LDA $0027,X
88:AD77   8  16   AND #$7F
88:AD79   8  16   STA $0001         ; Keep its low seven HP bits in scratch byte one.
88:AD7C   8  16   LDX $37           ; Load the nose slot address.
88:AD7E   8  16   LDA $0027,X
88:AD81   8  16   AND #$7F          ; Mask the nose HP as well.
88:AD83   8  16   CLC
88:AD84   8  16   ADC $0000         ; Add the left value.
88:AD87   8  16   CLC
88:AD88   8  16   ADC $0001         ; Add the right value.
88:AD8B   8  16   ORA #$80          ; Set gauge bit 7 even if the sum is zero.
88:AD8D   8  16   STA $27           ; Write the room HP byte without testing slot status.
88:AD8F   8  16   SEP #$10          ; Restore 8-bit indices.
88:AD91   8   8   RTS
```

### 88:AD92

Shift the narrow COLDATA band from the middle outward.

```asm
; Source    M   X   Instruction       Interpretation
88:AD92   8   8   PHB
88:AD93   8   8   REP #$30
88:AD95  16  16   LDX #$D001
88:AD98  16  16   LDY #$D000
88:AD9B  16  16   LDA #$006F
88:AD9E  16  16   MVN $7F,$7F       ; Copy 112 bytes forward from $7F:D001 to $7F:D000.
88:ADA1  16  16   LDX #$D0DE
88:ADA4  16  16   LDY #$D0DF
88:ADA7  16  16   LDA #$006E
88:ADAA  16  16   MVP $7F,$7F       ; Copy 111 bytes backward from $7F:D0DE to $7F:D0DF.
88:ADAD  16  16   SEP #$30
88:ADAF   8   8   PLB               ; Restore the caller data bank.
88:ADB0   8   8   LDA $3D
88:ADB2   8   8   ORA #$E0
88:ADB4   8   8   STA $7FD070       ; Write the level OR $E0 to the single central address.
88:ADB8   8   8   RTS
```

### 88:ADB9

Widen the central write to eight bytes.

```asm
; Source    M   X   Instruction       Interpretation
88:ADB9   8   8   PHB
88:ADBA   8   8   REP #$30
88:ADBC  16  16   LDX #$D008
88:ADBF  16  16   LDY #$D000
88:ADC2  16  16   LDA #$006C
88:ADC5  16  16   MVN $7F,$7F       ; Move 109 bytes forward from $7F:D008 to $7F:D000.
88:ADC8  16  16   LDX #$D0D5
88:ADCB  16  16   LDY #$D0DF
88:ADCE  16  16   LDA #$006C
88:ADD1  16  16   MVP $7F,$7F       ; Move 109 bytes backward from $7F:D0D5 to $7F:D0DF.
88:ADD4  16  16   SEP #$30
88:ADD6   8   8   PLB               ; Restore the data bank.
88:ADD7   8   8   LDA $3D
88:ADD9   8   8   ORA #$E0
88:ADDB   8   8   STA $7FD06C       ; Begin writing the same encoded level to the central eight bytes.
88:ADDF   8   8   STA $7FD06D
88:ADE3   8   8   STA $7FD06E
88:ADE7   8   8   STA $7FD06F
88:ADEB   8   8   STA $7FD070
88:ADEF   8   8   STA $7FD071
88:ADF3   8   8   STA $7FD072
88:ADF7   8   8   STA $7FD073       ; Last address in the run is $7F:D073.
88:ADFB   8   8   RTS
```

### 88:ADFC

Initialize the COLDATA buffer.

```asm
; Source    M   X   Instruction       Interpretation
88:ADFC  16  16   LDX #$00DE        ; Start at offset 222.
88:ADFF  16  16   LDA #$0000
88:AE02  16  16   STA $7FD000,X     ; Write a zero word at each even offset.
88:AE06  16  16   DEX
88:AE07  16  16   DEX
88:AE08  16  16   BPL $88:AE02      ; Step down by two through zero for 112 stores.
88:AE0A  16  16   RTS
```

### 88:AE9D

An idle eye clears its flag.

```asm
; Source    M   X   Instruction       Interpretation
88:AE9D   8   8   LDX $0B
88:AE9F   8   8   STZ $1F3F,X       ; Write zero at the side-indexed flag address.
```

### 88:B133

Eye retirement is separate from the HP debit.

```asm
; Source    M   X   Instruction       Interpretation
88:B133   8   8   LDX $0B
88:B135   8   8   LDA #$80
88:B137   8   8   STA $1F3F,X       ; Publish $80 at the side-indexed flag.
88:B13A   8   8   JML $828398       ; Release the slot. The room still holds its earlier address.
```

### 88:B1C8

An eye signals activity.

```asm
; Source    M   X   Instruction       Interpretation
88:B1C8   8   8   LDX $0B
88:B1CA   8   8   LDA #$01
88:B1CC   8   8   STA $1F3F,X       ; Write one to the flag for this side.
88:B1CF   8   8   RTS
```

### 88:B2A6

Idle nose status.

```asm
; Source    M   X   Instruction       Interpretation
88:B2A6   8   8   STZ $1F41         ; Clear the nose byte on entry to the rest substate.
```

### 88:B2C7

Nose activity status.

```asm
; Source    M   X   Instruction       Interpretation
88:B2C7   8   8   LDA #$01
88:B2C9   8   8   STA $1F41         ; Publish one for the nose monitor.
```

### 88:B3DA

Nose retirement status.

```asm
; Source    M   X   Instruction       Interpretation
88:B3DA   8   8   LDA #$80
88:B3DC   8   8   STA $1F41         ; Publish $80 for the nose.
88:B3DF   8   8   JML $828398       ; Release its enemy slot.
```

### 88:B46B

Each wall resets the shared completion byte.

```asm
; Source    M   X   Instruction       Interpretation
88:B46B   8   8   STZ $1F42         ; A newly initialized wall clears the room signal.
```

### 88:B5A0

Each retiring wall signals independently.

```asm
; Source    M   X   Instruction       Interpretation
88:B5A0   8   8   LDA #$80
88:B5A2   8   8   STA $1F42         ; Publish $80 without testing the peer wall.
88:B5A5   8   8   JML $828398       ; Release this slot.
```

## Sources

- `docs/bosses/encounters/X1-Rangda.md`
- `MegaEDXCore/Research/mmx1-rangda-bangda.json`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `XSharp.LevelSandbox/Assets/Levels/X1/10.xlevel`
- `XSharp.Bosses.X1/Module.cs`
- `XSharp.Bosses.X1/RangdaRoom.cs`
- `XSharp.Bosses.X1/RangdaPart.cs`
- `XSharp.Bosses.X1/RangdaWall.cs`
- `XSharp.Bosses.X1/Controllers/RangdaPattern.cs`
- `XSharp/Engine/X1SmallEffectSlots.cs`
- `XSharp/Engine/RNG.cs`
- `XSharp.Tests/X1RangdaTests.cs`
- `tests/XSharp.LevelSmoke/RangdaSmoke.cs`
- `tools/parity/test_x1_fortress_victory.py`
- `docs/parity/native-code/x1/x1-actor-5e.md`
- `docs/parity/native-code/x1/x1-actor-5f.md`
- `docs/parity/native-code/x1/x1-rangda-bangda.md`
- `docs/parity/native-code/x1/x1-actor-62.md`
- `docs/parity/native-code/x1/x1-service-8196dc.md`
- `tools/parity/test_x1_strip_flash.py`
- `docs/parity/native-code/x1/x1-shared-8088a2.md`
- `docs/parity/native-code/x1/x1-actor-61.md`
- `tools/parity/native_hdma_tables.py`

## Open questions

- RangdaRoom.AwaitCamera combines both position tests and retries Admit on allocation failure. Native code changes state between tests, reads only the camera X word at $88:A9E2 and advances before allocating. Nothing here retries missing components or checks the three pointers before summing. With three null links, the controlled sum counts $0027 three times. Synthetic pressure verifies that missing actors are not retried. Actual reachability under slot pressure remains unknown.
- Choose draws a round count and can issue an attack in the same managed update. The native count and command are separate dispatches. When either eye has retired the native reduced command is written through both saved addresses, even if both eyes are gone. The managed code targets a surviving eye or skips to the nose. The right address is inactive at t136 but receives the reduced command. A test replacement also receives the write. The ordinary trace later reuses both slots for walls.
- MoveWalls requires capacity for two actors and waits for both. The native allocator can leave a partial pair and one shared completion write can release the wait. While in the nose phase, a negative nose flag resets the native room to eye selection. Managed code checks the active eyes after the nose stops being busy. Test alternate destruction orders and the managed wall scheduler against the one-wall result.
- The managed victory test checks the live HP sum. Native entry combines three flags and also checks masked player HP. RangdaRoom uses a local 255 countdown for 63 explosion attempts, with two explicit position draws in OnThink. The tested ROM alignment has 64 attempts and three draws before allocation. The managed fade has a fixed 62 visits. The native even-clock fade takes 61 or 62. Compare the full RNG stream and rendered result independently.
- Controlled CPU visits from $80:D267 with DBR $86 and M8/X8. The fixture holds $1F19=1, drives the actors before the small slots, sets target HP to one at each launch and reserves small capacity with nonzero header words. The APU worker is observed by selector only. A single free effect slot reaches $84:A46D, where the probe stops. These times omit live weapon travel, player input, NMI and display delivery.
- The missing immediate operands at $88:ABF9 (file $042BF9) and $88:AC90 (file $042C90) are CPU control inputs. Offset zero at $88:ABE0 first publishes a pair with Y=2 through $80:887F, then recenters. Beginning with $0BA3=$1E writes $02F6 to $0B90 and wraps the cursor to zero. The later $80:88CD uses neutral Y instead. Its $21 command occurs only at the pre-decrement count $B0. That same update selects the wide helper using the post-decrement count $AF. Compare $B1, $B0 and $AF in test_x1_strip_flash.py.
- Rangda starts the flash at t615 and the D-Rex child at t544. The independent flash probe enters with D=$0E68 or $0EA8, M8/X8, DBR=$86, clock $0B9C=t modulo 256, black initial fixed color, no other channels and $00C9=0. It follows Rangda through $88:ABE0 and D-Rex through $88:BC30/$BC6C, stopping at the latter’s pose submission. The native display producer at $80:83D9 publishes channel 7 through $4370..$4374 and $4377. The two block moves use the same 17 source bytes ($86:D526..D536, file $035526..035536) in both fights. $0B22 stages to $0AD2. The first two indirect runs use $7F:D000 and $7F:D070. The trailing one-byte run points to $7F:D0E0, which keeps a sentinel in this test. It is excluded from the 224-position profile.
- The first buffer has a single $E1 update at index 112. A zero byte selects no COLDATA component, so with the tested starting color the first 112 transfer positions remain black and the last 112 hold level one. The predicted level concerns transfer ordinals. A physical scanline, final pixel color or actual HDMA start time is not inferred. $2131=$3F requests fixed-color addition in this fixture. Both clocks reach a nonzero level at all 224 positions 28 visits after setup. The maximum first reaches 31 at t674 for Rangda and t604 for D-Rex. Every position reaches 31 at t688 and t618. At t807 and t736 respectively the owner clears the channel descriptor and fills all three ordinary components with 31. D-Rex also increments $1F3F.
- The two copies in $88:ADB9 overlap. Seed byte i with i. MVN first moves 8..116 to 0..108. MVP then moves 105..213 to 115..223 in reverse order. After filling indices 108..115 with the new level, indices 116..118 contain original 114..116. Index 119 resumes with original 109. At the clock-aligned first wide visit, t632 for Rangda and t561 for D-Rex, the predicted levels at indices 0, 112 and 223 are 0/10/1 versus 0/9/1. The maximum differs because only even clock ticks advance +$3D.
- RangdaRoom checks the same pre-decrement value 176 but uses a single Fade level on each layout. That source path has neither the 224-position variation nor the copy overlap. Matching the maximum alone would not reproduce the regional effect. Live display timing, inherited PPU state, transfer 225 and final colors remain separate checks.

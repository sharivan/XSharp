# X1 — Fortress encounter request and right camera limit

X1 USA 1.0, header $00, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. One stage $09 placement at $85:9E53 matches native package index 47, type 2 selector $0C, parameter zero, position (2688, 1392). The controller tests the unsigned player X word before the encounter flag on every eligible pass. At X >= 2688 it requests a maximum camera X of 3840 and retires without rearming, including when encounter state two first appears on that pass. At smaller X it stays live. State two with a clear local latch schedules object group ten once. Changing the encounter state away from two and back cannot reset that latch. A separate actor $69 can publish state two before the type 2 pass. Stage nine contains no direct actor $69 placement. The shown allocation paths and task reads establish conditional routes, not a live timeline.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 slot, $1D08 + $10*n, n = 0..15 | +$00 | 1 | Activity byte. The free-word test includes the latch. A new placed event starts at $01, accepted by the ordinary pass and skipped by the sign-only pass. | `82:830C`, `80:DDA0`, `80:D3B9`, `80:D3DA`, `82:839A` |
| Type 2 slot, $1D08 + $10*n, n = 0..15 | +$01 | 1 | Per-slot request latch. Zero allows one request when encounter state is two. Incrementing it does not release the placement. Word clearing at +$00 retires the latch together with the activity byte. | `88:EBD7`, `88:EBDB`, `82:839A` |
| Type 2 slot, $1D08 + $10*n, n = 0..15 | +$05 | 2 | Integer X copied from the low thirteen bits of the source word. The event compares the player against a literal matching this placement, without reading this slot coordinate. | `80:DD96`, `80:DD9B`, `80:DD9D` |
| Type 2 slot, $1D08 + $10*n, n = 0..15 | +$08 | 2 | Integer Y, 1392 in the only placement. Once admitted, the handler has no Y test. | `80:DD7E`, `80:DD84` |
| Type 2 slot, $1D08 + $10*n, n = 0..15 | +$0A | 1 | Selector $0C, doubled for the type 2 dispatch. | `80:DD8A`, `80:D3BD`, `80:D3DE` |
| Type 2 slot, $1D08 + $10*n, n = 0..15 | +$0B | 1 | Parameter zero in the single placement, copied by the scanner and unused by $88:EBBA. | `80:DD90` |
| Type 2 slot, $1D08 + $10*n, n = 0..15 | +$0C | 2 | Address of the claim in bank $7E. The non-rearming retirement leaves this link and its target untouched. | `80:DDA5`, `80:DDA7` |
| Type 2 slot, $1D08 + $10*n, n = 0..15 | +$0E | 2 | Final two slot bytes cleared on retirement. The controller does not otherwise interpret them. | `82:839E` |
| Stage nine ROM event at $85:9E53 | +$00 | 1 | Header $02. The low nibble selects the type 2 pool and the $F8 mask contributes zero to the threshold check. | `80:DD52`, `80:DD54`, `80:DD61` |
| Stage nine ROM event at $85:9E53 | +$05 | 2 | Packed little-endian X word $8A80. The top bit ends column $54. X is $0A80 after masking. | `80:DD93`, `80:DD99`, `80:DD9B` |
| Low WRAM mirror | $0BAD | 2 | Player integer X in pixels, compared unsigned. The equality case already retires the event. | `88:EBBC`, `80:E220` |
| Low WRAM mirror | $1E60 | 2 | Requested maximum foreground X. The event writes 3840. Actor $67 can independently request 2688. The camera sees this word at D+$18 with D equal to $1E48. | `88:EBC7`, `83:E7FF`, `80:E20B`, `80:E247` |
| Low WRAM mirror | $1E58 | 2 | Effective right camera limit at camera D+$10. It may differ from the most recent request. | `80:E20D`, `80:E249` |
| Low WRAM mirror | $1F7D | 1 | Encounter state. Actor $69 can write two and the type 2 controller tests equality with exactly two. Actor $67 also checks for three. | `88:EBD0`, `88:DB19`, `88:DBE4`, `83:E7EC` |
| Low WRAM mirror | $1F2C | 1 | Bit 7 delays publication of state two on the reviewed actor $69 path. | `88:DBD9` |
| Low WRAM mirror | $1F08 | 1 | Object group selector. The controller writes ten and the task later masks its word read to the low byte. | `88:EBDF`, `80:B0B3`, `80:B0B6` |
| Low WRAM mirror | $1F18 | 1 | Selects the ordinary or sign-restricted type 2 pass. No duration or ownership is inferred. | `80:D2A0` |
| Low WRAM mirror | $0040 | 1 | Task status low byte. The scheduling wrapper writes $10 before the scheduler installs $0101 as a word. The worker zeroes the low byte at its terminal branch. | `80:B09C`, `80:8143`, `80:B127`, `88:D661` |
| Low WRAM mirror | $0042 | 2 | Program-bank task entry stored by D+$32+X with D zero and X equal to $10. Here the offset is $B0A7. | `80:B097`, `80:813E` |
| Actor $69 direct page | +$02 | 1 | Active actor substate, independent of any type 2 slot. Substate $06 reaches the conditional state writer and $08 follows a successful write. | `88:DB22`, `88:DB2D`, `88:DB30`, `88:DBD0`, `88:DBE0` |
| Object group directory relative to $86:ACEE | +$0012 | 2 | Stage nine word at $86:AD00. The relative offset $00EE selects the stage group directory. | `80:B0C4` |
| Object group directory relative to $86:ACEE | +$0102 | 2 | Stage nine group ten word at $86:ADF0 contains $025C. The relative target $86:AF4A has four six-byte entries before the $FF terminator. | `80:B0C8`, `80:B0CB`, `80:B0D1`, `80:B116` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F633` | `BA EB 88` | encoded | `88:EBBA` | `80:F632` | Selector $0C long call. The following RTS completes the indexed subroutine. |
| `88:EBCB` | `98 83 82` | encoded | `82:8398` | `88:EBCA` | Direct non-rearming retirement when player X reaches the fixed boundary. |
| `88:EBE3` | `87 B0 80` | encoded | `80:B087` | `88:EBE2` | Tail transfer requesting the object task. |
| `80:D272` | `00 D5` | `80` | `80:D500` | `80:D271` | Ordinary enemy scan before the event pass. |
| `80:D28B` | `F1 DD` | `80` | `80:DDF1` | `80:D28A` | Conditional foreground camera pass. |
| `80:D2A6` | `D2 D3` | `80` | `80:D3D2` | `80:D2A5` | Restricted type 2 scan. |
| `80:D2AB` | `B1 D3` | `80` | `80:D3B1` | `80:D2AA` | Ordinary type 2 scan. |
| `80:DD67` | `AC 82 82` | encoded | `82:82AC` | `80:DD66` | Select the pool from the low header nibble. |
| `80:B088` | `8B B0` | `80` | `80:B08B` | `80:B087` | Enter the group scheduler wrapper. |
| `80:B0A0` | `3B 81` | `80` | `80:813B` | `80:B09F` | Write the task entry and marker. |
| `80:D50D` | `46 D5` | `80` | `80:D546` | `80:D50C` | Dispatch a live enemy. |
| `80:FBCB` | `E1 E7 83` | encoded | `83:E7E1` | `80:FBCA` | Stage nine actor $67. |
| `83:E805` | `1F EF` | `83` | `83:EF1F` | `83:E804` | Attempt creation of actor $66 before the actor $69 request. |
| `83:E808` | `08 D8 88` | encoded | `88:D808` | `83:E807` | Actor $67 in encounter state two can request $69. |
| `83:E80C` | `98 83 82` | encoded | `82:8398` | `83:E80B` | Retire actor $67 on the branches shown. |
| `88:D66E` | `08 D8 88` | encoded | `88:D808` | `88:D66D` | Second actor-side request after the $0040 test. |
| `88:D809` | `21 83 82` | encoded | `82:8321` | `88:D808` | Allocate a separate enemy slot. |
| `80:FBD5` | `D3 DA 88` | encoded | `88:DAD3` | `80:FBD4` | Actor $69 encounter writer. |
| `88:DBEA` | `B4 80 82` | encoded | `82:80B4` | `88:DBE9` | Actor presentation follows the conditional encounter update. |
| `80:F5C8` | `32 F6` | `80` | `80:F632` | `80:D3C1` | For selector $0C, $80:F5B0 + 2 * $0C. The restricted pass at $80:D3E2 uses the same word. |
| `82:82B5` | `07 83` | `82` | `82:8307` | `82:82AE` | Type two selects the third allocator word. |
| `80:F9C1` | `CA FB` | `80` | `80:FBCA` | `80:D55A` | Enemy ID $67 multiplied by two into the bank $80 actor directory. |
| `80:F9C5` | `D4 FB` | `80` | `80:FBD4` | `80:D55A` | Enemy ID $69 multiplied by two into the same directory. |
| `83:E7E6` | `EC E7` | `83` | `83:E7EC` | `83:E7E3` | Initial phase of actor $67. |
| `88:DAD8` | `E0 DA` | `88` | `88:DAE0` | `88:DAD5` | Actor $69 initialization includes the phase and encounter test at $88:DB0C. |
| `88:DADA` | `30 DB` | `88` | `88:DB30` | `88:DAD5` | Active phase $02 for actor $69. |
| `88:DB3A` | `A2 DB` | `88` | `88:DBA2` | `88:DB32` | Substate four can set substate six at $88:DBD0. |
| `88:DB3C` | `D9 DB` | `88` | `88:DBD9` | `88:DB32` | Substate six can publish encounter state two. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:F632

Type 2 selector $0C enters the fortress controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F632   8   8   JSL $88EBBA       ; The word at $80:F5C8 selects this veneer. The type 2 loop leaves D on the event and A, X and Y at eight bits.
80:F636   8   8   RTS               ; The local RTL or either tail service returns here. RTS then returns to the pool scan.
```

### 88:EBBA

Player X at or beyond the boundary always takes priority.

```asm
; Source    M   X   Instruction       Interpretation
88:EBBA   8   8   REP #$20          ; Widen A only for integer X and the camera request.
88:EBBC  16   8   LDA $0BAD         ; Read player $0BA8 + $05. This is independent of the event X stored at its own +$05.
88:EBBF  16   8   CMP #$0A80        ; Unsigned comparison against the constant $0A80 (2688 pixels).
88:EBC2  16   8   BCC $88:EBCE      ; Only values strictly below 2688 enter the encounter-state path.
88:EBC4  16   8   LDA #$0F00        ; Select $0F00 (3840 pixels) as the requested maximum camera X.
88:EBC7  16   8   STA $1E60         ; Write $1E60 as a word even if the local request latch was already set.
88:EBCA  16   8   JML $828398       ; Retire the slot without touching the placement claim. The object request is skipped even if $1F7D equals two.
```

### 88:EBCE

Below the boundary, one encounter state can request a resource group once.

```asm
; Source    M   X   Instruction       Interpretation
88:EBCE  16   8   SEP #$20          ; The branch at $88:EBC2 arrives with 16-bit A and 8-bit indexes. SEP now selects byte A for the state and latch tests.
88:EBD0   8   8   LDA $1F7D         ; Read the global encounter state.
88:EBD3   8   8   CMP #$02
88:EBD5   8   8   BNE $88:EBE6      ; Any value other than two leaves the event resident with its current latch.
88:EBD7   8   8   LDX $01           ; Read the local byte at D+1, separate from the activity byte at D+0.
88:EBD9   8   8   BNE $88:EBE6      ; Any nonzero latch suppresses a duplicate request without retiring the event.
88:EBDB   8   8   INC $01           ; Latch the request before entering the scheduler. This is a zero-to-one transition on this path.
88:EBDD   8   8   LDA #$0A          ; The object group is fixed at ten. Neither the event parameter nor its Y coordinate selects the group.
88:EBDF   8   8   STA $1F08         ; Store only the low selector byte at $1F08.
88:EBE2   8   8   JML $80B087       ; Tail-call the wrapper. No completion check or latch reset is present in the controller.
```

### 88:EBE6

Preserve the live slot while waiting.

```asm
; Source    M   X   Instruction       Interpretation
88:EBE6   8   8   RTL               ; Return to $80:F636. The next eligible type 2 scan repeats the player X comparison.
```

### 82:8398

Camera exit clears the local slot without releasing the source record.

```asm
; Source    M   X   Instruction       Interpretation
82:8398  16   8   REP #$20          ; A already holds a word on the branch from $88:EBCA. Force word stores for all callers.
82:839A  16   8   STZ $00           ; Clear the activity and latch bytes together.
82:839C  16   8   STZ $02           ; Clear the next two bytes.
82:839E  16   8   STZ $0E           ; Clear bytes +$0E and +$0F. No store here follows the placement pointer at +$0C.
82:83A0  16   8   SEP #$20          ; Restore A to eight bits.
82:83A2   8   8   RTL               ; Return through the veneer. Entering at $82:8398 skipped the rearm logic at $82:8387.
```

### 80:D271

In the ordinary enemy pass, enemy dispatch precedes the camera calls and type 2 scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D271   8   8   JSR $D500         ; Run the full enemy loop. The alternate path at $80:D26C skips directly to $80:D274 after its own enemy loop.
80:D274   8   8   LDA #$80
80:D276   8   8   STA $1F1C         ; Set the temporary $1F1C flag for the next conditional call.
80:D279   8   8   LDX $1F19
80:D27C   8   8   BNE $80:D282      ; A nonzero $1F19 skips that call.
80:D27E   8   8   JSL $819D5D
80:D282   8   8   STZ $1F1C         ; Clear the temporary flag.
80:D285   8   8   LDX $1F19
80:D288   8   8   BNE $80:D293      ; If $1F19 is nonzero, skip the three calls ending at $80:D290.
80:D28A   8   8   JSR $DDF1         ; Foreground camera work precedes the event scan in this sequence.
80:D28D   8   8   JSR $D55D
80:D290   8   8   JSR $DEF1         ; The subsequent type 1 and type 2 selections still follow this call.
```

### 80:D2A0

Select the applicable type 2 activity test.

```asm
; Source    M   X   Instruction       Interpretation
80:D2A0   8   8   LDX $1F18         ; Check $1F18 after the preceding type 1 pass.
80:D2A3   8   8   BEQ $80:D2AA      ; Zero selects the ordinary pool scan at $80:D2AA.
80:D2A5   8   8   JSR $D3D2         ; Nonzero selects the sign-bit-only pass.
80:D2A8   8   8   BRA $80:D2AD      ; Both calls rejoin at $80:D2AD.
```

### 80:D2AA

Ordinary type 2 scan call.

```asm
; Source    M   X   Instruction       Interpretation
80:D2AA   8   8   JSR $D3B1         ; Call the loop accepting any nonzero activity byte.
```

### 80:D3B1

Ordinary scan indexes one selector word per live type 2 slot.

```asm
; Source    M   X   Instruction       Interpretation
80:D3B1   8   8   REP #$20
80:D3B3  16   8   LDA #$1D08        ; The first slot starts at $1D08.
80:D3B6  16   8   TCD               ; Set D to the slot base.
80:D3B7  16   8   SEP #$30          ; Force eight-bit A and indexes before both the activity test and dispatch.
80:D3B9   8   8   LDA $00
80:D3BB   8   8   BEQ $80:D3C4      ; Skip vacant slots.
80:D3BD   8   8   LDA $0A           ; Read the selector byte at +$0A.
80:D3BF   8   8   ASL A             ; Double $0C to byte offset $18.
80:D3C0   8   8   TAX
80:D3C1   8   8   JSR ($F5B0,X)     ; Call through $80:F5B0 plus X. The 35-entry directory places $0C at $80:F5C8.
80:D3C4   8   8   REP #$21          ; Select word A and clear carry for the address calculation.
80:D3C6  16   8   TDC
80:D3C7  16   8   ADC #$0010        ; Advance by sixteen bytes.
80:D3CA  16   8   CMP #$1E08
80:D3CD  16   8   BCC $80:D3B6      ; Addresses below $1E08 are eligible, giving sixteen slots through $1DF8.
80:D3CF  16   8   SEP #$30          ; Leave the loop with 8-bit register widths.
80:D3D1   8   8   RTS
```

### 80:D3D2

Restricted scan uses the same selector directory but requires bit 7.

```asm
; Source    M   X   Instruction       Interpretation
80:D3D2   8   8   REP #$20
80:D3D4  16   8   LDA #$1D08
80:D3D7  16   8   TCD               ; D again selects a slot in the same pool.
80:D3D8  16   8   SEP #$30          ; Normalize both widths to eight bits.
80:D3DA   8   8   LDA $00
80:D3DC   8   8   BPL $80:D3E5      ; Skip any activity byte below $80, including the $01 produced by ordinary admission.
80:D3DE   8   8   LDA $0A
80:D3E0   8   8   ASL A
80:D3E1   8   8   TAX
80:D3E2   8   8   JSR ($F5B0,X)     ; The same selector table is reachable for sign-marked slots.
80:D3E5   8   8   REP #$21
80:D3E7  16   8   TDC
80:D3E8  16   8   ADC #$0010        ; Advance by one $10-byte slot.
80:D3EB  16   8   CMP #$1E08
80:D3EE  16   8   BCC $80:D3D7      ; Repeat up to the same exclusive boundary.
80:D3F0  16   8   SEP #$30
80:D3F2   8   8   RTS
```

### 80:DD3C

After the column and Y checks, claim eligibility depends on state, header and pool space.

```asm
; Source    M   X   Instruction       Interpretation
80:DD3C  16  16   LDA ($14)         ; Read the five-byte WRAM record through the scanner pointer in bank $7E.
80:DD3E  16  16   AND #$00FF
80:DD41  16  16   BNE $80:DDAD      ; A nonzero state byte suppresses a new claim.
80:DD43  16  16   INY
80:DD44  16  16   INY
80:DD45  16  16   LDA ($14),Y       ; Y has advanced from one to three. Read the bank-local ROM pointer.
80:DD47  16  16   STA $18           ; Keep the source address in direct-page scratch.
80:DD49  16  16   PHB
80:DD4A  16  16   SEP #$20
80:DD4C   8  16   LDA #$85
80:DD4E   8  16   PHA
80:DD4F   8  16   PLB               ; Use bank $85 for the seven-byte ROM event.
80:DD50   8  16   SEP #$20
80:DD52   8  16   LDA ($18)
80:DD54   8  16   AND #$F8          ; For the placed header $02 this mask yields zero.
80:DD56   8  16   CMP $1FFE
80:DD59   8  16   BEQ $80:DD5D      ; Equality is accepted.
80:DD5B   8  16   BCS $80:DDAA      ; Only an unsigned value above $1FFE is rejected. A masked zero always passes.
80:DD5D   8  16   REP #$20
80:DD5F  16  16   LDA ($18)
80:DD61  16  16   AND #$000F        ; Select the low nibble. Header $02 gives pool two.
80:DD64  16  16   ASL A             ; Scale by the two-byte allocator dispatch entries.
80:DD65  16  16   TAX
80:DD66  16  16   JSL $8282AC       ; Call with 16-bit A and indexes. The result returns with 8-bit A and 16-bit indexes.
```

### 80:DD6A

Publish the placement claim only after successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
80:DD6A   8  16   BNE $80:DDAA      ; A full pool returns Z clear and skips the claim.
80:DD6C   8  16   SEP #$20
80:DD6E   8  16   PHB
80:DD6F   8  16   LDA #$7E
80:DD71   8  16   PHA
80:DD72   8  16   PLB               ; Switch DBR temporarily to $7E.
80:DD73   8  16   LDA #$01
80:DD75   8  16   STA ($14)         ; Write one to the placement state.
80:DD77   8  16   PLB               ; Restore the ROM source bank $85.
80:DD78   8  16   LDY #$0001
80:DD7B   8  16   LDA ($18),Y
80:DD7D   8  16   INY
80:DD7E   8  16   STA $0008,X       ; Copy low Y and then high Y to slot +$08..09.
80:DD81   8  16   LDA ($18),Y
80:DD83   8  16   INY
80:DD84   8  16   STA $0009,X
80:DD87   8  16   LDA ($18),Y
80:DD89   8  16   INY
80:DD8A   8  16   STA $000A,X       ; Install selector $0C from this record.
80:DD8D   8  16   LDA ($18),Y
80:DD8F   8  16   INY
80:DD90   8  16   STA $000B,X       ; Copy the parameter, zero in this placement.
80:DD93   8  16   LDA ($18),Y
80:DD95   8  16   INY
80:DD96   8  16   STA $0005,X       ; Copy integer X low byte.
80:DD99   8  16   LDA ($18),Y
80:DD9B   8  16   AND #$1F          ; Keep the five high coordinate bits. The source word $8A80 becomes $0A80.
80:DD9D   8  16   STA $0006,X
80:DDA0   8  16   INC $0000,X       ; Increment the low occupancy byte from zero to one. The allocator required the entire word to be zero, so +$01 starts clear.
80:DDA3   8  16   REP #$20          ; Use word A for the placement link.
80:DDA5  16  16   LDA $14
80:DDA7  16  16   STA $000C,X       ; Save the bank $7E claim address at +$0C. The camera exit does not dereference this word.
```

### 82:82AC

Pool dispatch for a type 2 placement.

```asm
; Source    M   X   Instruction       Interpretation
82:82AC  16  16   REP #$30          ; Use word A and indexes for the occupancy scan.
82:82AE  16  16   JMP ($82B1,X)     ; The doubled pool selector $04 reads the program-bank word at $82:82B5.
```

### 82:8307

Allocation requires an empty activity and latch word.

```asm
; Source    M   X   Instruction       Interpretation
82:8307  16  16   REP #$30
82:8309  16  16   LDX #$1D08        ; Start at $1D08.
82:830C  16  16   LDA $0000,X       ; Read both +$00 and +$01.
82:830F  16  16   BEQ $82:833B      ; A zero word branches to the common success exit.
82:8311  16  16   TXA
82:8312  16  16   CLC
82:8313  16  16   ADC #$0010        ; Advance by $10 bytes.
82:8316  16  16   TAX
82:8317  16  16   CPX #$1E08
82:831A  16  16   BCC $82:830C      ; Search only addresses below $1E08.
82:831C  16  16   SEP #$20
82:831E   8  16   LDA #$01          ; Return one with Z clear on exhaustion.
82:8320   8  16   RTL
```

### 82:833B

Success returns a free address in 16-bit X.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z, leaving indexes at 16 bits. No allocation write occurs until the caller claims it.
82:833D   8  16   RTL
```

### 80:B087

The request tail hands off to the task scheduler.

```asm
; Source    M   X   Instruction       Interpretation
80:B087   8   8   JSR $B08B         ; Call the local scheduling wrapper.
80:B08A   8   8   RTL               ; Return to the event veneer, with the event latch already set.
```

### 80:B08B

Preserve the event slot and install the group task.

```asm
; Source    M   X   Instruction       Interpretation
80:B08B   8   8   PHX               ; Save X, Y, processor status and the event direct page.
80:B08C   8   8   PHY
80:B08D   8   8   PHP
80:B08E   8   8   PHD
80:B08F   8   8   REP #$20          ; Use word A for the task entry and a byte index for the task slot.
80:B091  16   8   SEP #$10
80:B093  16   8   LDA #$0000
80:B096  16   8   TCD               ; Use direct page zero inside the scheduling call.
80:B097  16   8   LDA #$B0A7        ; Prepare the bank $80 task entry $B0A7.
80:B09A  16   8   LDX #$10
80:B09C  16   8   STX $0040         ; Write the task selector $10 to $0040.
80:B09F  16   8   JSR $813B         ; Pass the entry in A and selector in X to the scheduler.
80:B0A2  16   8   PLD               ; Restore the event direct page.
80:B0A3  16   8   PLP               ; Restore caller status, including byte indexes.
```

### 80:B0A4

Return from scheduling with the original index widths.

```asm
; Source    M   X   Instruction       Interpretation
80:B0A4   8   8   PLY               ; Pop Y and X at their saved byte widths on the event path.
80:B0A5   8   8   PLX
80:B0A6   8   8   RTS               ; Return to $80:B08A.
```

### 80:813B

Scheduler stores a task entry in low RAM.

```asm
; Source    M   X   Instruction       Interpretation
80:813B  16   8   PHP
80:813C  16   8   REP #$20          ; Write words while retaining X equal to $10.
80:813E  16   8   STA $32,X         ; Store $B0A7 at D+$32+X, here $0042.
80:8140  16   8   LDA #$0101
80:8143  16   8   STA $30,X         ; Mark the task at $0040 with the word $0101.
80:8145  16   8   PLP               ; Restore processor status.
```

### 80:8146

Return to the group wrapper.

```asm
; Source    M   X   Instruction       Interpretation
80:8146  16   8   RTS               ; Return with word A and byte indexes on this call.
```

### 80:B0B3

The scheduled worker reads the current stage and object selector when it executes.

```asm
; Source    M   X   Instruction       Interpretation
80:B0B3  16  16   LDA $1F08         ; The worker has set D to zero and selected word A and indexes at $80:B0A7. Read the selector at execution time.
80:B0B6  16  16   AND #$00FF        ; Use only the low byte, nominally $0A for this request.
80:B0B9  16  16   ASL A
80:B0BA  16  16   STA $00           ; Save twice the group index ($14).
80:B0BC  16  16   LDA $1F7A
80:B0BF  16  16   AND #$00FF        ; Use the low byte of $1F7A as the stage.
80:B0C2  16  16   ASL A
80:B0C3  16  16   TAX
80:B0C4  16  16   LDA $ACEE,X       ; With DBR $86, stage nine reads relative offset $00EE at $86:AD00.
80:B0C7  16  16   CLC
80:B0C8  16  16   ADC $00           ; Add $14 for group ten, yielding $0102 relative to $86:ACEE.
80:B0CA  16  16   TAX
80:B0CB  16  16   LDA $ACEE,X       ; Read $025C at $86:ADF0. Adding it to $86:ACEE selects $86:AF4A.
80:B0CE  16  16   TAX
80:B0CF  16  16   SEP #$20          ; Switch to byte reads with word indexes.
80:B0D1   8  16   LDA $ACEE,X
80:B0D4   8  16   CMP #$FF
80:B0D6   8  16   BEQ $80:B121      ; A leading $FF terminates the list. Stage nine group ten has four six-byte records before $86:AF62.
```

### 80:B116

Worker advances to the next group record.

```asm
; Source    M   X   Instruction       Interpretation
80:B116   8  16   INX               ; Six index increments advance one record.
80:B117   8  16   INX
80:B118   8  16   INX
80:B119   8  16   INX
80:B11A   8  16   INX
80:B11B   8  16   INX
80:B11C   8  16   JSR $8100         ; Yield via the scheduler helper.
80:B11F   8  16   BRA $80:B0D1      ; Return to the sentinel check at $80:B0D1.
```

### 80:B121

The worker eventually clears its own task marker.

```asm
; Source    M   X   Instruction       Interpretation
80:B121   8  16   LDA #$04
80:B123   8  16   STA $7F830A       ; Publish a completion-path byte in bank $7F.
80:B127   8  16   STZ $0040         ; Clear $0040. This is separate from event +$01.
80:B12A   8  16   JMP $80F8         ; Tail-jump to the scheduler exit.
```

### 80:D500

Actor $69 can publish the encounter byte in the earlier enemy pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68        ; Start the ordinary enemy pass at $0E68.
80:D505  16   8   TCD
80:D506  16   8   SEP #$30          ; Choose eight-bit registers for each actor.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Skip inactive slots.
80:D50C   8   8   JSR $D546         ; Run the actor dispatch with D on the enemy, distinct from the later event D.
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; Each enemy occupies $40 bytes.
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505      ; Stop at the exclusive limit $1228.
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D546

Select an enemy controller by its own ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05           ; Save integer position in the enemy record before dispatch.
80:D54A  16   8   STA $22
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24
80:D550  16   8   SEP #$20          ; Restore byte A. Index registers are already bytes on the ordinary pass.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear bit 7 of the actor flag byte.
80:D556   8   8   LDA $0A           ; Read enemy +$0A.
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; The program-bank table at $80:F8F3 is indexed by twice the actor ID.
```

### 80:FBCA

Placed actor $67 has an encounter-state-dependent initialization path.

```asm
; Source    M   X   Instruction       Interpretation
80:FBCA   8   8   JSL $83E7E1       ; Dispatch the actor present at stage nine native event index 48.
80:FBCE   8   8   RTS               ; Return to the enemy scan.
```

### 83:E7E1

Actor $67 phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
83:E7E1   8   8   LDX $01
83:E7E3   8   8   JMP ($E7E6,X)     ; At phase zero the word at $83:E7E6 selects the encounter-state test.
```

### 83:E7EC

A separate actor can overwrite the requested limits when encounter state is already two.

```asm
; Source    M   X   Instruction       Interpretation
83:E7EC   8   8   LDA $1F7D
83:E7EF   8   8   CMP #$03
83:E7F1   8   8   BEQ $83:E80B      ; State three retires this actor immediately.
83:E7F3   8   8   CMP #$02
83:E7F5   8   8   BNE $83:E80F      ; States other than two or three continue with ordinary setup outside this block.
83:E7F7   8   8   REP #$20          ; Widen A for both camera words.
83:E7F9  16   8   LDA #$0A80
83:E7FC  16   8   STA $1E5E         ; Request minimum X $0A80.
83:E7FF  16   8   STA $1E60         ; Request maximum X $0A80 as well. This writes the same address used by the type 2 event.
83:E802  16   8   SEP #$20          ; Restore byte A.
83:E804   8   8   JSR $EF1F         ; Attempt to create actor $66.
83:E807   8   8   JSL $88D808       ; Attempt to create actor $69 through a separate allocator call.
83:E80B   8   8   JML $828398       ; Retire the current actor. This branch already requires state two, so it does not by itself explain the first transition to two.
```

### 88:D661

Another actor-side call can allocate $69 after the task marker clears.

```asm
; Source    M   X   Instruction       Interpretation
88:D661   8   8   LDA $0040
88:D664   8   8   BNE $88:D671      ; A nonzero $0040 returns without calling the allocator.
88:D666   8   8   LDA #$08
88:D668   8   8   STA $03           ; Write substate eight before the allocation attempt.
88:D66A   8   8   INC $1F42         ; Increment $1F42 before calling the spawn helper.
88:D66D   8   8   JSL $88D808       ; Call the same helper as $83:E807. The complete route into this caller is not established here.
88:D671   8   8   RTS
```

### 88:D808

Actor $69 is created dynamically, not read as a stage nine placement.

```asm
; Source    M   X   Instruction       Interpretation
88:D808   8   8   JSL $828321       ; Request an enemy slot. The allocator returns 8-bit A, 16-bit indexes and Z set on success.
```

### 88:D80C

Initialize the allocated actor at a fixed position.

```asm
; Source    M   X   Instruction       Interpretation
88:D80C   8  16   BNE $88:D824      ; On allocation failure branch to the width cleanup without writing a slot.
88:D80E   8  16   INC $0000,X       ; Activate the selected enemy slot.
88:D811   8  16   LDA #$69
88:D813   8  16   STA $000A,X       ; Assign the ID $69 at +$0A.
88:D816   8  16   REP #$20          ; Switch to word A for positions.
88:D818  16  16   LDA #$0B30
88:D81B  16  16   STA $0005,X       ; Write integer X $0B30 (2864).
88:D81E  16  16   LDA #$059B
88:D821  16  16   STA $0008,X       ; Write integer Y $059B (1435).
```

### 88:D824

Both actor allocation outcomes restore byte widths.

```asm
; Source    M   X   Instruction       Interpretation
88:D824  16  16   SEP #$30          ; The listed 16-bit A and indexes describe the successful allocation fallthrough. Failure from $88:D80C arrives with 8-bit A and 16-bit indexes. SEP sets both widths to eight bits on either path.
88:D826   8   8   RTL
```

### 80:FBD4

Actor $69 veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:FBD4   8   8   JSL $88DAD3       ; Call the encounter actor with its own direct page.
80:FBD8   8   8   RTS               ; Return to the actor scan.
```

### 88:DAD3

Actor $69 phase selects the state-writing path.

```asm
; Source    M   X   Instruction       Interpretation
88:DAD3   8   8   LDX $01
88:DAD5   8   8   JMP ($DAD8,X)     ; Phase $02 selects $88:DB30 through the word at $88:DADA.
```

### 88:DB0C

Actor initialization distinguishes an existing encounter state of two.

```asm
; Source    M   X   Instruction       Interpretation
88:DB0C  16   8   SEP #$20          ; Restore byte A after the initialization word stores.
88:DB0E   8   8   LDA #$01
88:DB10   8   8   STA $1F81         ; Set checkpoint selector $1F81 to one.
88:DB13   8   8   LDA #$02
88:DB15   8   8   STA $01           ; Select the active phase $02.
88:DB17   8   8   STZ $38
88:DB19   8   8   LDA $1F7D
88:DB1C   8   8   CMP #$02
88:DB1E   8   8   BNE $88:DB2B      ; If encounter state differs from two, start with substate zero.
88:DB20   8   8   LDA #$08
88:DB22   8   8   STA $02           ; When state two is already present, select substate eight directly.
88:DB24   8   8   LDA #$2E
88:DB26   8   8   STA $0C           ; Set the local counter low byte to $2E.
88:DB28   8   8   JMP $DB2F         ; Return via $88:DB2F.
```

### 88:DB2B

Initialization with another encounter state.

```asm
; Source    M   X   Instruction       Interpretation
88:DB2B   8   8   LDA #$00
88:DB2D   8   8   STA $02           ; Select substate zero.
88:DB2F   8   8   RTL               ; Return from initialization.
```

### 88:DB30

Active actor dispatch uses its own even substate.

```asm
; Source    M   X   Instruction       Interpretation
88:DB30   8   8   LDX $02
88:DB32   8   8   JSR ($DB36,X)     ; Substates $04 and $06 address two successive words at $88:DB3A and $88:DB3C.
88:DB35   8   8   RTL               ; Return after the selected actor routine finishes.
```

### 88:DBCE

The end of actor substate four schedules substate six.

```asm
; Source    M   X   Instruction       Interpretation
88:DBCE   8   8   LDA #$06
88:DBD0   8   8   STA $02           ; Store substate six.
88:DBD2   8   8   DEC $0C           ; Decrement the actor-local counter. This field is not the type 2 placement link.
88:DBD4   8   8   JSL $8280B4       ; Call the common presentation service.
88:DBD8   8   8   RTS               ; Return to $88:DB35.
```

### 88:DBD9

The actor writer sets the exact value tested by the event.

```asm
; Source    M   X   Instruction       Interpretation
88:DBD9   8   8   LDA $1F2C
88:DBDC   8   8   BMI $88:DBE9      ; Bit 7 set at $1F2C skips the transition, leaving the actor in this substate.
88:DBDE   8   8   LDA #$08
88:DBE0   8   8   STA $02           ; Otherwise select actor substate eight.
88:DBE2   8   8   LDA #$02
88:DBE4   8   8   STA $1F7D         ; Set $1F7D to two. A later eligible type 2 call can observe this value below the X threshold.
88:DBE7   8   8   STZ $0C           ; Clear the actor-local counter byte.
88:DBE9   8   8   JSL $8280B4       ; Both outcomes call the same presentation helper.
88:DBED   8   8   RTS
```

### 80:E20B

The camera consumes the requested maximum separately from its effective maximum.

```asm
; Source    M   X   Instruction       Interpretation
80:E20B  16   8   LDA $18           ; On foreground camera D=$1E48, +$18 is $1E60, the type 2 event destination.
80:E20D  16   8   CMP $10
80:E20F  16   8   BEQ $80:E24B      ; An already matching effective limit at +$10 skips horizontal work.
80:E211  16   8   CMP $05
80:E213  16   8   BPL $80:E220      ; If the sign of request minus camera X is clear, test the focus region.
80:E215  16   8   LDA $05
80:E217  16   8   SEC
80:E218  16   8   SBC $0A           ; Otherwise subtract the camera step from X.
80:E21A  16   8   CMP $18
80:E21C  16   8   BPL $80:E249      ; If the candidate is still at or above the request in this range, publish it.
80:E21E  16   8   BRA $80:E247      ; Otherwise select the requested value.
```

### 80:E220

A separate camera update decides whether to approach or publish the request.

```asm
; Source    M   X   Instruction       Interpretation
80:E220  16   8   LDA $0BAD
80:E223  16   8   SEC
80:E224  16   8   SBC $05
80:E226  16   8   SEC
80:E227  16   8   SBC $2E           ; Subtract the right focus threshold from player X minus view X.
80:E229  16   8   ADC #$0002        ; The preceding subtraction supplies the incoming carry.
80:E22C  16   8   CMP #$0004
80:E22F  16   8   BCC $80:E247      ; A result below four after the adjustment selects the requested limit.
80:E231  16   8   LDA $0BAD
80:E234  16   8   SEC
80:E235  16   8   SBC $0BCA         ; Compute a player X delta.
80:E238  16   8   BPL $80:E23D      ; Replace a negative delta with zero.
80:E23A  16   8   LDA #$0000
80:E23D  16   8   CLC
80:E23E  16   8   ADC $05
80:E240  16   8   CLC
80:E241  16   8   ADC $0A           ; Include the camera step.
80:E243  16   8   CMP $18
80:E245  16   8   BMI $80:E249      ; Use the candidate when the difference from the requested right bound has its sign bit set.
80:E247  16   8   LDA $18           ; Otherwise load the request directly.
80:E249  16   8   STA $10           ; Publish the effective maximum at $1E58. The type 2 controller itself writes only $1E60.
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/x1-event-review.md`
- `docs/parity/event-activation-source.json`
- `ROMExporter/LevelWriter.cs`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp.LevelSandbox/Assets/Levels/X1/09.xlevel`
- `tools/levels/hooks/x1_crossings.py`

## Open questions

- Static review only. The ROM and package agree on all 117 stage nine records for type, ID, parameter and integer position. No proof is supplied that the camera scan admits index 47 before X reaches 2688 in any particular playthrough. The slot still needs a matching scan, an unclaimed placement, free pool space and an eligible update pass.
- The earlier enemy pass permits an actor write before the event checks state, but the initial route into $88:D661, allocation success, competing writes and exact encounter timing remain open. The actor $67 state-two branch is a separate consumer of that state and cannot establish its first cause.
- The worker uses the ordinary DBR $86 directory and reads the global group selector when scheduled. No guarantee is made about later overwrites, actual transfer completion, visible effects or effective camera timing. The controller does not wait for task completion.
- ROMExporter/LevelWriter.cs reserves group ten for this event. The checked package has all six (object 10, background 0, palette 0 through 5) states, with no entity entry containing the placement X of 2688. MMXCoreLoader.cs contains other-game $0C routes and the X1 crossing hook targets $04. The documented X1 $0C runtime route remains open in the inspected evidence. No runtime or revision-one equivalence was tested.

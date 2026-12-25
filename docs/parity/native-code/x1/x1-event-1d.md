# X1 — RT-55J room and deferred Body capsule

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. The sole exported type 2 ID $1D is stage 02 record 23, at (1536,320), parameter zero and flags four. A normal approach reaches admission at player X 1584. After camera X aligns, six successful piece allocations precede RT-55J. The event waits for the actual slot to clear, including the enemy final phase, then requests group nine and waits 96 updates before requesting the capsule. Existing Body ownership both retires the capsule and satisfies the room gate. On the normal exit, foreground commands 6 through 1 occur at visits 180, 200, 220, 240, 260 and 280 after ownership is observed. The final 255-update delay ends on visit 535. The XSharp package instead includes a directly placed Body capsule from the Chameleon hook. This is a static controller review for this revision only.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 event direct page | +$00 | 1 | Occupancy. Normal sweep requires nonzero. The pass selected by a nonzero $1F18 additionally requires bit 7. | `80:D3B9`, `80:D3DA`, `82:839A` |
| Type 2 event direct page | +$01 | 1 | Even phase byte, 0 through $0E. The phase-two transition writes a word, also clearing +$02. | `87:FB40`, `87:FB71`, `87:FB9E`, `87:FBEB`, `87:FC00`, `87:FC0E`, `87:FC34`, `87:FC39`, `87:FC4D`, `87:FC8B` |
| Type 2 event direct page | +$04 | 1 | Remaining pieces in phase four and descending program number during exit. Initial word write aliases +$05. | `87:FBA6`, `87:FBD3`, `87:FC3D`, `87:FC51`, `87:FC68`, `87:FC85` |
| Type 2 event direct page | +$05 | 2 | Integer event X. The initial word counter overwrites its low byte. Normal ownership later sets effect X to 1552. | `87:FB5E`, `87:FBA6`, `87:FC5C`, `87:FCB0` |
| Type 2 event direct page | +$07 | 1 | Predecrementing timer in controller visits. The initial word write also zeros +$08. The 180, 20 and 255 counts belong to different exit intervals. | `87:FBAB`, `87:FBAE`, `87:FBB8`, `87:FC05`, `87:FC12`, `87:FC1E`, `87:FC41`, `87:FC55`, `87:FC64`, `87:FC83`, `87:FC8F`, `87:FCC2` |
| Type 2 event direct page | +$08 | 2 | Integer event Y, initially 320 in the package. Normal exit effect centers run from 272 to 432 in steps of 32. | `87:FBAB`, `87:FC61`, `87:FC77`, `87:FC7D`, `87:FCB5` |
| Type 2 event direct page | +$0A | 1 | Event ID $1D. The two sweeps double the byte before indexing the directory. | `80:D3BD`, `80:D3DE` |
| Type 2 event direct page | +$0C | 2 | Word address of the regular enemy and later capsule slot. Only the enemy is polled. The normal exit does not clear the referenced slot. | `87:FBFB`, `87:FC08`, `87:FC30`, `82:838B` |
| Low WRAM mirror | $1F49 | 2 | The admission increment is byte-sized. On horizontal convergence the word clear also clears the neighboring byte. Its wider engine meaning is unverified. | `87:FB73`, `87:FBA0` |
| Low WRAM mirror | $1E5E | 4 | Requested X endpoints, two little-endian words in pixels. Both become 1536 on admission, then 0 and 7424 on exit. | `87:FB88`, `87:FB8B`, `87:FB93`, `87:FCCD`, `87:FCD3` |
| Low WRAM mirror | $1E68 | 2 | Requested Y bound 256 on entry and release. | `87:FB82`, `87:FCD9` |
| Low WRAM mirror | $1E6E | 2 | Opposite requested Y bound 256 on entry, 543 on release. | `87:FB7F`, `87:FCDF` |
| Low WRAM mirror | $1F08 | 1 | Object group nine requested when actor occupancy first reads zero. | `87:FC16` |
| Low WRAM mirror | $1F99 | 1 | Bit 2 means Body already owned. Capsule admission and event exit both read it. | `87:FC44`, `87:CABF` |
| Low WRAM mirror | $1F3F | 1 | Only bit 0 is set by the room release. Other bits are preserved. | `87:FCC8` |
| Allocated child record | +$0A | 1 | The falling piece is type $11 in a 48-byte record, the miniboss $09 and capsule $4D in 64-byte records, and randomized effects $2B in 32-byte records. | `87:FBC0`, `87:FBE6`, `87:FC2D`, `87:FC9F` |
| Allocated child record | +$0B | 1 | Local type $2B variant selector. One draw per successful child produces $C4 through $C7. | `87:FCAB` |
| ROM data bank $86 | $D346 | 4 | Stage-two row at $D33E + 4*2. Little-endian integer X and Y for the capsule. | `87:CAEF`, `87:CAF4` |
| ROM data bank $84 | $B905 | 14 | Seven pointer words used by stage two, from $B8A2 + $63. Program zero is relative, programs 6 through 1 use absolute row origins. | `84:8028`, `84:802C`, `84:8031` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D2A6` | `D2 D3` | `80` | `80:D3D2` | `80:D2A5` | Restricted pass in program bank $80. |
| `80:D2AB` | `B1 D3` | `80` | `80:D3B1` | `80:D2AA` | Ordinary pass in the same bank. |
| `80:F5EA` | `87 F6` | `80` | `80:F687` | `80:D3C1` | Type 2 directory $80:F5B0 + 2*$1D. The alternate dispatch at $80:D3E2 reads this same word. |
| `80:F688` | `40 FB 87` | encoded | `87:FB40` | `80:F687` | Type 2 ID $1D long-call operand in the only matching veneer. |
| `87:FB45` | `55 FB` | `87` | `87:FB55` | `87:FB42` | Offset $00. Admission. |
| `87:FB47` | `91 FB` | `87` | `87:FB91` | `87:FB42` | Offset $02. Camera alignment. |
| `87:FB49` | `AE FB` | `87` | `87:FBAE` | `87:FB42` | Offset $04. Six falling pieces and miniboss. |
| `87:FB4B` | `08 FC` | `87` | `87:FC08` | `87:FB42` | Offset $06. Wait for the tracked slot to clear. |
| `87:FB4D` | `1E FC` | `87` | `87:FC1E` | `87:FB42` | Offset $08. Deferred capsule allocation. |
| `87:FB4F` | `44 FC` | `87` | `87:FC44` | `87:FB42` | Offset $0A. Wait for Body ownership. |
| `87:FB51` | `64 FC` | `87` | `87:FC64` | `87:FB42` | Offset $0C. Six exit rows. |
| `87:FB53` | `C2 FC` | `87` | `87:FCC2` | `87:FB42` | Offset $0E. Release camera and retire. |
| `87:FB65` | `6E 80 82` | encoded | `82:806E` | `87:FB64` | Camera range check returns carry set when outside. |
| `87:FB6B` | `87 83 82` | encoded | `82:8387` | `87:FB6A` | Early retirement can also clear a linked byte. |
| `87:FB77` | `E6 9F 84` | encoded | `84:9FE6` | `87:FB76` | Write player action and mirrored control byte. |
| `87:FBB3` | `B9 82 82` | encoded | `82:82B9` | `87:FBB2` | Find an empty 48-byte record. |
| `87:FBD8` | `FE 9F 84` | encoded | `84:9FFE` | `87:FBD7` | Player release resets the state bytes. |
| `87:FBDC` | `21 83 82` | encoded | `82:8321` | `87:FBDB` | Request a regular object record for enemy $09. |
| `87:FC1A` | `87 B0 80` | encoded | `80:B087` | `87:FC19` | Group scheduling wrapper reads the selection through $1F08. |
| `87:FC23` | `21 83 82` | encoded | `82:8321` | `87:FC22` | The capsule uses the same 15-slot pool as RT-55J. |
| `87:FC6B` | `00 80 84` | encoded | `84:8000` | `87:FC6A` | Absolute foreground entry clears coordinate offsets. |
| `87:FC6F` | `AB A4 84` | encoded | `84:A4AB` | `87:FC6E` | Centered effect allocation runs before the local effect loop. |
| `87:FC73` | `92 FC` | `87` | `87:FC92` | `87:FC72` | Bank-local helper uses the room direct page as origin. |
| `87:FC95` | `D3 82 82` | encoded | `82:82D3` | `87:FC94` | Request a 32-byte effect slot. |
| `87:FCA3` | `86 90 84` | encoded | `84:9086` | `87:FCA2` | One shared sample per successful type $2B reservation. |
| `87:FCE3` | `98 83 82` | encoded | `82:8398` | `87:FCE2` | Clear the event record control words only. |
| `80:F358` | `B1 F3` | `80` | `80:F3B1` | `80:D358` | Falling piece $11 selects $F336 + $22. |
| `80:F3B2` | `19 EF 87` | encoded | `87:EF19` | `80:F3B1` | Piece initialization and motion. |
| `87:EF7F` | `11 80 84` | encoded | `84:8011` | `87:EF7E` | Relative foreground entry used by the falling piece. |
| `84:B905` | `CF BB` | `84` | `84:BBCF` | `84:802C` | Command 0. High byte read separately at $84:8031. Origin is relative to the settling piece. |
| `84:B907` | `DF BB` | `84` | `84:BBDF` | `84:802C` | Command 1. High byte read separately at $84:8031. Absolute origin (1536, 416). |
| `84:B909` | `EF BB` | `84` | `84:BBEF` | `84:802C` | Command 2. High byte read separately at $84:8031. Absolute origin (1536, 384). |
| `84:B90B` | `FF BB` | `84` | `84:BBFF` | `84:802C` | Command 3. High byte read separately at $84:8031. Absolute origin (1536, 352). |
| `84:B90D` | `0F BC` | `84` | `84:BC0F` | `84:802C` | Command 4. High byte read separately at $84:8031. Absolute origin (1536, 320). |
| `84:B90F` | `1F BC` | `84` | `84:BC1F` | `84:802C` | Command 5. High byte read separately at $84:8031. Absolute origin (1536, 288). |
| `84:B911` | `2F BC` | `84` | `84:BC2F` | `84:802C` | Command 6. High byte read separately at $84:8031. Absolute origin (1536, 256). |
| `80:F905` | `F4 F9` | `80` | `80:F9F4` | `80:D55A` | RT-55J regular actor directory entry. |
| `80:F9F5` | `03 CC 81` | encoded | `81:CC03` | `80:F9F4` | RT-55J handler. |
| `80:F98D` | `48 FB` | `80` | `80:FB48` | `80:D55A` | Body capsule regular actor directory entry. |
| `80:FB49` | `7B CA 87` | encoded | `87:CA7B` | `80:FB48` | Body capsule handler. |
| `81:CC71` | `C6 CE` | `81` | `81:CEC6` | `81:CC09` | Phase $0A in the actor table at $81:CC67. |
| `81:CEF5` | `98 83 82` | encoded | `82:8398` | `81:CEF4` | Release the tracked regular actor. |
| `87:CA80` | `86 CA` | `87` | `87:CA86` | `87:CA7D` | Initial capsule phase in bank $87. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D2A0

Choose between the normal and restricted type 2 sweeps.

```asm
; Source    M   X   Instruction       Interpretation
80:D2A0   8   8   LDX $1F18         ; Test the sweep gate in byte index mode after the small-effect pass.
80:D2A3   8   8   BEQ $80:D2AA      ; Zero selects the normal pass.
80:D2A5   8   8   JSR $D3D2         ; Otherwise use the sign-bit filter.
80:D2A8   8   8   BRA $80:D2AD      ; Skip the normal pass after the restricted return.
```

### 80:D2AA

Run the normal sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:D2AA   8   8   JSR $D3B1         ; Dispatch all nonzero records.
```

### 80:D3B1

Step through sixteen 16-byte records in low WRAM.

```asm
; Source    M   X   Instruction       Interpretation
80:D3B1   8   8   REP #$20
80:D3B3  16   8   LDA #$1D08        ; Load the first record address with word A.
80:D3B6  16   8   TCD               ; Set D to the current record base.
80:D3B7  16   8   SEP #$30          ; Force byte A and byte indices before each handler.
80:D3B9   8   8   LDA $00
80:D3BB   8   8   BEQ $80:D3C4      ; Zero occupancy skips this slot.
80:D3BD   8   8   LDA $0A           ; Read the event ID from offset $0A.
80:D3BF   8   8   ASL A             ; Double the ID to address a little-endian word.
80:D3C0   8   8   TAX
80:D3C1   8   8   JSR ($F5B0,X)     ; ID $1D reads $80:F5EA. The indexed JSR pushes a short return for the veneer.
80:D3C4   8   8   REP #$21          ; Normalize A and clear carry after returns with varying A and X widths.
80:D3C6  16   8   TDC
80:D3C7  16   8   ADC #$0010        ; Add $10 to D transferred into A.
80:D3CA  16   8   CMP #$1E08
80:D3CD  16   8   BCC $80:D3B6      ; Loop below $1E08. Last record is $1DF8.
80:D3CF  16   8   SEP #$30          ; Restore byte widths.
80:D3D1   8   8   RTS
```

### 80:D3D2

The alternate sweep uses the same records and table.

```asm
; Source    M   X   Instruction       Interpretation
80:D3D2   8   8   REP #$20
80:D3D4  16   8   LDA #$1D08
80:D3D7  16   8   TCD               ; Use the same direct-page base as the normal sweep.
80:D3D8  16   8   SEP #$30          ; Restore byte widths even if the previous handler returned with word indices.
80:D3DA   8   8   LDA $00
80:D3DC   8   8   BPL $80:D3E5      ; Only a negative active byte reaches dispatch.
80:D3DE   8   8   LDA $0A
80:D3E0   8   8   ASL A
80:D3E1   8   8   TAX
80:D3E2   8   8   JSR ($F5B0,X)     ; The same doubled ID selects the same bank $80 veneer.
80:D3E5   8   8   REP #$21          ; Normalize the accumulator for pointer arithmetic.
80:D3E7  16   8   TDC
80:D3E8  16   8   ADC #$0010
80:D3EB  16   8   CMP #$1E08
80:D3EE  16   8   BCC $80:D3D7      ; Advance by 16 until the same exclusive end.
80:D3F0  16   8   SEP #$30
80:D3F2   8   8   RTS
```

### 80:F687

Bridge the bank $80 directory to the bank $87 event.

```asm
; Source    M   X   Instruction       Interpretation
80:F687   8   8   JSL $87FB40       ; The long call uses the event record as D and inherits byte A and X.
80:F68B   8   8   RTS               ; The normal long return reaches this short return to the sweep.
```

### 87:FB40

Index the RT-55J room sequence.

```asm
; Source    M   X   Instruction       Interpretation
87:FB40   8   8   LDX $01           ; Read the even phase offset at +$01. The placement parameter at +$0B does not participate.
87:FB42   8   8   JMP ($FB45,X)     ; JMP uses program bank $87 and adds no return address. Eight words cover offsets 0 through $0E.
```

### 87:FB55

Test player X before any camera-distance retirement.

```asm
; Source    M   X   Instruction       Interpretation
87:FB55   8   8   REP #$20
87:FB57  16   8   LDA $0BAD         ; Read player integer X as a word.
87:FB5A  16   8   SEC
87:FB5B  16   8   SBC #$0030        ; Subtract 48 modulo 65536. This is not a signed distance or a clamped subtraction.
87:FB5E  16   8   CMP $05           ; Compare unsigned against event X, 1536 at the only exported placement.
87:FB60  16   8   SEP #$20
87:FB62   8   8   BCS $87:FB6F      ; Carry admits at normal approach X 1584 and above. X 0..47 also passes by wrap if the slot is live.
87:FB64   8   8   JSL $82806E       ; Only a failed X gate checks the event origin against camera coordinates.
87:FB68   8   8   BCC $87:FB6E      ; Within range wait at phase zero.
87:FB6A   8   8   JML $828387       ; Out of range follow the linked cleanup path.
```

### 87:FB6E

Wait for another pre-entry update.

```asm
; Source    M   X   Instruction       Interpretation
87:FB6E   8   8   RTL               ; Return without changing the phase.
```

### 87:FB6F

Request player restriction and pin camera bounds.

```asm
; Source    M   X   Instruction       Interpretation
87:FB6F   8   8   LDA #$02
87:FB71   8   8   STA $01           ; Select phase two.
87:FB73   8   8   INC $1F49         ; Increment only the low byte at $1F49.
87:FB76   8   8   JSL $849FE6       ; Request player state $1E and clear its substate.
87:FB7A   8   8   REP #$20
87:FB7C  16   8   LDA #$0100
87:FB7F  16   8   STA $1E6E         ; Write requested Y bound 256.
87:FB82  16   8   STA $1E68         ; Make the other Y bound equal to it.
87:FB85  16   8   LDA #$0600
87:FB88  16   8   STA $1E60         ; Write requested X bound 1536.
87:FB8B  16   8   STA $1E5E         ; Make the other X bound equal to it.
87:FB8E  16   8   SEP #$20          ; Restore byte A before returning.
87:FB90   8   8   RTL
```

### 87:FB91

Wait only for horizontal camera convergence.

```asm
; Source    M   X   Instruction       Interpretation
87:FB91   8   8   REP #$20
87:FB93  16   8   LDA $1E60
87:FB96  16   8   CMP $1E4D         ; Compare requested X with current X. There is no equivalent Y comparison here.
87:FB99  16   8   BNE $87:FBAD      ; An unequal result leaves the phase unchanged.
87:FB9B  16   8   LDA #$0004
87:FB9E  16   8   STA $01           ; Word store selects $04 and clears +$02.
87:FBA0  16   8   STZ $1F49         ; Word clear affects both $1F49 and $1F4A, unlike the byte increment on admission.
87:FBA3  16   8   LDA #$0006
87:FBA6  16   8   STA $04           ; Word $0006 sets the count and zeros the low byte of the former X coordinate at +$05.
87:FBA8  16   8   LDA #$003C
87:FBAB  16   8   STA $07           ; Word $003C sets the countdown and zeros the low byte of the former Y coordinate at +$08.
87:FBAD  16   8   RTL               ; This return leaves A at 16 bits. The sweep normalizes it before the next record.
```

### 87:FBAE

Spend a 60-update interval only once per successful piece.

```asm
; Source    M   X   Instruction       Interpretation
87:FBAE   8   8   DEC $07           ; The next dispatch restores byte mode. Decrement just +$07.
87:FBB0   8   8   BNE $87:FC07      ; A nonzero count returns without an allocation.
87:FBB2   8   8   JSL $8282B9       ; Try the $30-byte pool. On return A is a byte, X is a word and Z indicates success.
87:FBB6   8   8   BEQ $87:FBBB      ; Zero takes the initialization path.
87:FBB8   8   8   INC $07           ; Restore zero to one on failure, so the next update retries immediately.
87:FBBA   8   8   RTL
```

### 87:FBBB

Initialize a falling piece and request RT-55J on the sixth success.

```asm
; Source    M   X   Instruction       Interpretation
87:FBBB   8  16   INC $0000,X       ; Activate the returned record using word X and a byte increment.
87:FBBE   8  16   LDA #$11
87:FBC0   8  16   STA $000A,X       ; Assign falling-piece type $11.
87:FBC3   8  16   REP #$20
87:FBC5  16  16   LDA #$0610
87:FBC8  16  16   STA $0005,X       ; Write X = 1552, independently of the saved event position.
87:FBCB  16  16   LDA #$0100
87:FBCE  16  16   STA $0008,X       ; Write Y = 256.
87:FBD1  16  16   SEP #$20          ; Restore byte A while retaining word indices.
87:FBD3   8  16   DEC $04           ; Only successful allocations spend the six-piece counter.
87:FBD5   8  16   BNE $87:FC03      ; More pieces reload a full 60-update delay.
87:FBD7   8  16   JSL $849FFE       ; Release the player before requesting the miniboss.
87:FBDB   8  16   JSL $828321       ; The regular pool checks the first word of each 64-byte record.
87:FBDF   8  16   BNE $87:FBFE      ; Failure skips both boss tracking and capsule setup.
87:FBE1   8  16   INC $0000,X       ; Activate the regular slot.
87:FBE4   8  16   LDA #$09
87:FBE6   8  16   STA $000A,X       ; Select enemy $09, whose directory entry points through $80:F9F4 to $81:CC03.
87:FBE9   8  16   LDA #$06
87:FBEB   8  16   STA $01           ; Enter phase $06 on success.
87:FBED   8  16   REP #$20
87:FBEF  16  16   LDA #$06D0
87:FBF2  16  16   STA $0005,X       ; Set enemy X to 1744.
87:FBF5  16  16   LDA #$00E0
87:FBF8  16  16   STA $0008,X       ; Set enemy Y to 224.
87:FBFB  16  16   STX $0C           ; Save the slot address as a word, not an ordinal or health counter.
87:FBFD  16  16   RTL               ; The veneer accepts this return with both A and indices still wide.
```

### 87:FBFE

Handle a failed miniboss reservation.

```asm
; Source    M   X   Instruction       Interpretation
87:FBFE   8  16   LDA #$0C
87:FC00   8  16   STA $01           ; Only +$01 changes to $0C. Both +$04 and +$07 have just reached zero. This branch does not initialize six exit rows or a two-update delay.
87:FC02   8  16   RTL
```

### 87:FC03

Reload a full piece interval.

```asm
; Source    M   X   Instruction       Interpretation
87:FC03   8  16   LDA #$3C
87:FC05   8  16   STA $07           ; Store 60 as a byte. The word X returned by the allocator is still live.
```

### 87:FC07

Return from a piece wait or timer reload.

```asm
; Source    M   X   Instruction       Interpretation
87:FC07   8   8   RTL               ; A countdown-only return has byte indices. The reload path has word indices. RTL consumes no width-dependent operand.
```

### 87:FC08

Wait for slot release, then request an object group.

```asm
; Source    M   X   Instruction       Interpretation
87:FC08   8   8   LDA ($0C)         ; Read just the first byte through the stored 16-bit address in the low WRAM mirror. No type or health check follows.
87:FC0A   8   8   BNE $87:FC1D      ; Any nonzero value prolongs the wait, including a reused slot if that occurs.
87:FC0C   8   8   LDA #$08
87:FC0E   8   8   STA $01           ; Switch to phase eight.
87:FC10   8   8   LDA #$60
87:FC12   8   8   STA $07           ; Delay capsule allocation by 96 controller updates from this observation.
87:FC14   8   8   LDA #$09
87:FC16   8   8   STA $1F08         ; Request object group nine.
87:FC19   8   8   JSL $80B087       ; Call the group scheduler. Its return is not a readiness check.
87:FC1D   8   8   RTL
```

### 87:FC1E

Count down to the capsule allocation.

```asm
; Source    M   X   Instruction       Interpretation
87:FC1E   8   8   DEC $07
87:FC20   8   8   BNE $87:FC36      ; Return immediately while the byte countdown is nonzero.
87:FC22   8   8   JSL $828321       ; Request a regular slot, returning with word indices.
```

### 87:FC26

Publish the stage-bound capsule.

```asm
; Source    M   X   Instruction       Interpretation
87:FC26   8  16   BNE $87:FC37      ; Nonzero means no free slot. This failure branches to an unusual short return.
87:FC28   8  16   INC $0000,X       ; Activate the returned slot.
87:FC2B   8  16   LDA #$4D
87:FC2D   8  16   STA $000A,X       ; Assign type $4D. The room does not supply its world coordinates.
87:FC30   8  16   STX $0C           ; Replace the saved enemy pointer with the capsule address.
87:FC32   8  16   LDA #$0A
87:FC34   8  16   STA $01           ; Enter phase $0A. That phase polls ownership instead of the capsule pointer.
```

### 87:FC36

Return from the capsule timer or successful spawn.

```asm
; Source    M   X   Instruction       Interpretation
87:FC36   8   8   RTL               ; Both paths use RTL, with word indices only after allocation.
```

### 87:FC37

Record the exceptional capsule-allocation branch.

```asm
; Source    M   X   Instruction       Interpretation
87:FC37   8  16   LDA #$0C
87:FC39   8  16   STA $01           ; Write phase $0C.
87:FC3B   8  16   LDA #$06
87:FC3D   8  16   STA $04           ; Write six as the exit counter without resetting the effect origin.
87:FC3F   8  16   LDA #$02
87:FC41   8  16   STA $07           ; Set a two-update countdown.
87:FC43   8  16   RTS               ; This is RTS. The verified veneer uses JSL and the phase dispatcher uses JMP, so a normal return to the veneer cannot be assumed on this path.
```

### 87:FC44

Wait for the persistent Body ownership bit.

```asm
; Source    M   X   Instruction       Interpretation
87:FC44   8   8   LDA $1F99
87:FC47   8   8   AND #$04          ; Test bit 2 without comparing the capsule state.
87:FC49   8   8   BEQ $87:FC63      ; Remain here while clear. An already owned Body passes on the first test.
87:FC4B   8   8   LDA #$0C
87:FC4D   8   8   STA $01           ; Select phase $0C.
87:FC4F   8   8   LDA #$06
87:FC51   8   8   STA $04           ; Initialize six foreground commands.
87:FC53   8   8   LDA #$B4
87:FC55   8   8   STA $07           ; Set the first delay to 180 updates.
87:FC57   8   8   REP #$20
87:FC59  16   8   LDA #$0610
87:FC5C  16   8   STA $05           ; Rewrite the effect X word with 1552.
87:FC5E  16   8   LDA #$0110
87:FC61  16   8   STA $08           ; Rewrite effect Y with 272, 16 pixels below the first foreground row origin.
87:FC63  16   8   RTL               ; A can be byte or word at this RTL depending on the ownership branch.
```

### 87:FC64

Issue one exit command and its effects before moving the origin.

```asm
; Source    M   X   Instruction       Interpretation
87:FC64   8   8   DEC $07           ; Predecrement a byte. Entering with zero wraps to 255 and takes 256 visits to reach the first command.
87:FC66   8   8   BNE $87:FC91      ; Do nothing else during the delay.
87:FC68   8   8   LDA $04           ; Use the current count as the command before decrementing it.
87:FC6A   8   8   JSL $848000       ; Apply the stage foreground command with zero coordinate bias. Normal commands descend from 6 to 1.
87:FC6E   8   8   JSL $84A4AB       ; Request one centered type $02 effect before the local type $2B loop. This routine restores the caller status.
87:FC72   8   8   JSR $FC92         ; Attempt up to eight additional small effects using the same pool.
87:FC75   8   8   REP #$20
87:FC77  16   8   LDA $08
87:FC79  16   8   CLC
87:FC7A  16   8   ADC #$0020
87:FC7D  16   8   STA $08           ; Advance effect Y by 32 even when an effect allocation failed.
87:FC7F  16   8   SEP #$20
87:FC81   8   8   LDA #$14
87:FC83   8   8   STA $07           ; Set 20 updates between rows.
87:FC85   8   8   DEC $04           ; Decrement the byte count after issuing the command. The boss-failure path can reach the first command with count zero.
87:FC87   8   8   BNE $87:FC91      ; Nonzero schedules another row.
87:FC89   8   8   LDA #$0E
87:FC8B   8   8   STA $01           ; After command one switch to the release delay.
87:FC8D   8   8   LDA #$FF
87:FC8F   8   8   STA $07           ; Override the 20 count with 255 on the final row.
87:FC91   8   8   RTL
```

### 87:FC92

Start a batch with Y = 7.

```asm
; Source    M   X   Instruction       Interpretation
87:FC92   8   8   LDY #$07          ; Byte Y is zero extended by the following allocator when it widens indices.
87:FC94   8   8   JSL $8282D3       ; The first iteration enters with byte X and Y, subsequent iterations with word indices. REP at the allocator entry makes both cases word-sized.
```

### 87:FC98

Stop at the first failed effect allocation.

```asm
; Source    M   X   Instruction       Interpretation
87:FC98   8  16   BNE $87:FCBF      ; Failure skips RNG and the rest of this row.
87:FC9A   8  16   INC $0000,X       ; Activate a slot using a byte write at word X.
87:FC9D   8  16   LDA #$2B
87:FC9F   8  16   STA $000A,X       ; Assign effect type $2B.
87:FCA2   8  16   JSL $849086       ; Advance the shared random state once per successful allocation. The helper preserves the slot and loop indices.
87:FCA6   8  16   AND #$03          ; Keep the low two bits.
87:FCA8   8  16   CLC
87:FCA9   8  16   ADC #$C4
87:FCAB   8  16   STA $000B,X       ; Write subtype $C4 through $C7.
87:FCAE   8  16   REP #$20
87:FCB0  16  16   LDA $05
87:FCB2  16  16   STA $0005,X       ; Copy integer effect X from the room record.
87:FCB5  16  16   LDA $08
87:FCB7  16  16   STA $0008,X       ; Copy integer effect Y before the caller advances it.
87:FCBA  16  16   SEP #$20          ; Restore byte A.
87:FCBC   8  16   DEY               ; Decrement word Y from seven toward minus one.
87:FCBD   8  16   BPL $87:FC94      ; Loop on nonnegative, for at most eight successes.
87:FCBF   8  16   SEP #$10          ; Restore byte indices on completion and early failure.
87:FCC1   8   8   RTS
```

### 87:FCC2

Release the arena and retire.

```asm
; Source    M   X   Instruction       Interpretation
87:FCC2   8   8   DEC $07
87:FCC4   8   8   BNE $87:FCE6      ; Only the zero countdown performs release.
87:FCC6   8   8   LDA #$01
87:FCC8   8   8   TSB $1F3F         ; Set bit zero of $1F3F without clearing any other bit.
87:FCCB   8   8   REP #$20
87:FCCD  16   8   STZ $1E5E         ; Restore requested minimum X to zero.
87:FCD0  16   8   LDA #$1D00
87:FCD3  16   8   STA $1E60         ; Set maximum X to 7424.
87:FCD6  16   8   LDA #$0100
87:FCD9  16   8   STA $1E68         ; Set the lower numerical Y bound to 256.
87:FCDC  16   8   LDA #$021F
87:FCDF  16   8   STA $1E6E         ; Set the upper numerical Y bound to 543.
87:FCE2  16   8   JML $828398       ; Enter the common clear directly with word A. This skips the linked-record clear used on early retirement.
```

### 87:FCE6

Wait in the final phase.

```asm
; Source    M   X   Instruction       Interpretation
87:FCE6   8   8   RTL               ; Return without modifying bounds.
```

### 82:806E

Derive the pre-entry retirement rectangle.

```asm
; Source    M   X   Instruction       Interpretation
82:806E   8   8   REP #$20
82:8070  16   8   SEC
82:8071  16   8   LDA $05
82:8073  16   8   SBC $1E4D         ; Subtract camera X from the event origin, not player X.
82:8076  16   8   CLC
82:8077  16   8   ADC #$0040
82:807A  16   8   CMP #$0180        ; Require unsigned (dx + 64) modulo 65536 below 384.
82:807D  16   8   BCS $82:808C      ; An out-of-range X returns carry set without a Y test.
82:807F  16   8   SEC
82:8080  16   8   LDA $08
82:8082  16   8   SBC $1E50         ; Subtract camera Y from event Y.
82:8085  16   8   CLC
82:8086  16   8   ADC #$0040
82:8089  16   8   CMP #$0160        ; Require unsigned (dy + 64) modulo 65536 below 352. In local signed coordinates the accepted ranges are X -64..319 and Y -64..287.
82:808C  16   8   SEP #$20          ; Restore byte A and keep comparison carry.
82:808E   8   8   RTL
```

### 82:8387

Early cleanup may clear a linked record.

```asm
; Source    M   X   Instruction       Interpretation
82:8387   8   8   SEP #$20
82:8389   8   8   REP #$10
82:838B   8  16   LDX $0C           ; Read +$0C with word X.
82:838D   8  16   BEQ $82:8398      ; Zero skips the linked byte clear.
82:838F   8  16   PHB
82:8390   8  16   LDA #$7E
82:8392   8  16   PHA
82:8393   8  16   PLB               ; Temporarily use bank $7E.
82:8394   8  16   STZ $0000,X       ; Clear the byte at the nonzero link. No type check is made here.
82:8397   8  16   PLB               ; Restore DBR before falling into the shared record clear.
```

### 82:8398

Clear three control words.

```asm
; Source    M   X   Instruction       Interpretation
82:8398  16   8   REP #$20          ; REP normalizes either incoming accumulator width. The normal room exit has byte indices and early cleanup has word indices.
82:839A  16   8   STZ $00           ; Clear occupancy and phase.
82:839C  16   8   STZ $02           ; Clear the following two bytes.
82:839E  16   8   STZ $0E           ; Clear the final two bytes of the 16-byte slot. Other payload bytes, including +$0C, are not cleared by this entry.
82:83A0  16   8   SEP #$20          ; Restore byte A.
82:83A2   8   8   RTL
```

### 84:9FE6

Request the player state used during room entry.

```asm
; Source    M   X   Instruction       Interpretation
84:9FE6   8   8   LDA #$1E
84:9FE8   8   8   STA $0BAA         ; Set $0BAA to $1E.
84:9FEB   8   8   STZ $0BAB         ; Clear the player substate.
84:9FEE   8   8   STA $0C16         ; Mirror $1E at $0C16.
84:9FF1   8   8   RTL
```

### 84:9FFE

Release the player after the final piece request.

```asm
; Source    M   X   Instruction       Interpretation
84:9FFE   8  16   STZ $0BAA         ; Reset player action.
84:A001   8  16   STZ $0BAB         ; Reset its substate.
84:A004   8  16   STZ $0C16         ; Clear the mirrored state. The caller still holds word indices.
84:A007   8  16   RTL
```

### 82:82B9

Scan the falling-piece pool.

```asm
; Source    M   X   Instruction       Interpretation
82:82B9   8   8   REP #$30          ; Set word A and indices, normalizing the different widths of the callers.
82:82BB  16  16   LDX #$1628        ; Begin at $1628, first of 16 records.
82:82BE  16  16   LDA $0000,X
82:82C1  16  16   BEQ $82:833B      ; Only an empty first word returns through the success epilogue.
82:82C3  16  16   TXA
82:82C4  16  16   CLC
82:82C5  16  16   ADC #$0030        ; Advance by 48 bytes.
82:82C8  16  16   TAX
82:82C9  16  16   CPX #$1928
82:82CC  16  16   BCC $82:82BE      ; Continue below the exclusive limit $1928.
82:82CE  16  16   SEP #$20          ; Exhaustion restores byte A and leaves word indices.
82:82D0   8  16   LDA #$01          ; Return nonzero for failure.
82:82D2   8  16   RTL
```

### 82:82D3

Scan the small-effect pool.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8   8   REP #$30          ; Set word A and indices, normalizing the different widths of the callers.
82:82D5  16  16   LDX #$1928        ; Begin at $1928, first of 31 records.
82:82D8  16  16   LDA $0000,X
82:82DB  16  16   BEQ $82:833B      ; Only an empty first word returns through the success epilogue.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Advance by 32 bytes.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08
82:82E6  16  16   BCC $82:82D8      ; Continue below the exclusive limit $1D08.
82:82E8  16  16   SEP #$20          ; Exhaustion restores byte A and leaves word indices.
82:82EA   8  16   LDA #$01          ; Return nonzero for failure.
82:82EC   8  16   RTL
```

### 82:8321

Scan the regular actor pool.

```asm
; Source    M   X   Instruction       Interpretation
82:8321   8  16   REP #$30          ; Set word A and indices, normalizing the different widths of the callers.
82:8323  16  16   LDX #$0E68        ; Begin at $0E68, first of 15 records.
82:8326  16  16   LDA $0000,X
82:8329  16  16   BEQ $82:833B      ; Only an empty first word returns through the success epilogue.
82:832B  16  16   TXA
82:832C  16  16   CLC
82:832D  16  16   ADC #$0040        ; Advance by 64 bytes.
82:8330  16  16   TAX
82:8331  16  16   CPX #$1228
82:8334  16  16   BCC $82:8326      ; Continue below the exclusive limit $1228.
82:8336  16  16   SEP #$20          ; Exhaustion restores byte A and leaves word indices.
82:8338   8  16   LDA #$01          ; Return nonzero for failure.
82:833A   8  16   RTL
```

### 82:833B

Shared allocation success.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set Z and byte A while keeping the slot address in word X.
82:833D   8  16   RTL
```

### 80:D344

Resolve a type $11 record in the 48-byte pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D344   8   8   REP #$20
80:D346  16   8   LDA $05
80:D348  16   8   STA $22           ; Snapshot integer X.
80:D34A  16   8   LDA $08
80:D34C  16   8   STA $24           ; Snapshot integer Y.
80:D34E  16   8   SEP #$20
80:D350   8   8   LDA #$80
80:D352   8   8   TRB $0E           ; Clear the high flag before dispatch.
80:D354   8   8   LDA $0A           ; Read the piece type.
80:D356   8   8   ASL A
80:D357   8   8   TAX
80:D358   8   8   JMP ($F336,X)     ; The doubled type indexes a word table in bank $80.
```

### 80:F3B1

Call the independent falling-piece controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F3B1   8   8   JSL $87EF19       ; This movement runs independently of the room countdown.
80:F3B5   8   8   RTS
```

### 87:EF19

Drop the piece and apply foreground program zero when it settles.

```asm
; Source    M   X   Instruction       Interpretation
87:EF19   8   8   LDA $01
87:EF1B   8   8   BNE $87:EF46      ; Skip setup after the first update.
87:EF1D   8   8   INC $01           ; Mark the record initialized.
87:EF1F   8   8   LDA $7F8212
87:EF23   8   8   STA $18           ; Copy the first loaded parameter.
87:EF25   8   8   LDA $7F8312
87:EF29   8   8   STA $11           ; Copy the second loaded parameter.
87:EF2B   8   8   LDA #$14
87:EF2D   8   8   STA $16           ; Select the group byte.
87:EF2F   8   8   LDA #$00
87:EF31   8   8   JSL $848F07       ; Initialize script zero.
87:EF35   8   8   REP #$20
87:EF37  16   8   STZ $1C           ; Zero upward speed.
87:EF39  16   8   STZ $1A           ; Zero horizontal speed.
87:EF3B  16   8   LDA #$DB4E
87:EF3E  16   8   STA $20           ; Set the collision descriptor offset.
87:EF40  16   8   SEP #$20
87:EF42   8   8   LDA #$40
87:EF44   8   8   STA $1E           ; Set gravity to 64 velocity units per update.
87:EF46   8   8   JSL $8281E8       ; Apply gravity and integrate motion on the initialization update too.
87:EF4A   8   8   JSL $8491BE       ; Apply terrain corrections.
87:EF4E   8   8   LDA $2B
87:EF50   8   8   AND #$04
87:EF52   8   8   BEQ $87:EF8E      ; No ground bit means no bounce or foreground edit.
87:EF54   8   8   LDA #$10
87:EF56   8   8   JSL $84A333       ; Request a landing shake.
87:EF5A   8   8   LDA #$1A
87:EF5C   8   8   JSL $8088CD       ; Issue the external landing request.
87:EF60   8   8   REP #$20
87:EF62  16   8   LDA $1C
87:EF64  16   8   CMP #$FE00
87:EF67  16   8   BMI $87:EF86      ; Branch on the sign of the word subtraction speed minus $FE00. For ordinary downward speeds this bounces only below -512.
87:EF69  16   8   LDA $05
87:EF6B  16   8   SEC
87:EF6C  16   8   SBC #$0008
87:EF6F  16   8   STA $002C         ; Save piece integer X minus eight as the horizontal patch origin.
87:EF72  16   8   LDA $08
87:EF74  16   8   SEC
87:EF75  16   8   SBC #$0008
87:EF78  16   8   STA $002E         ; Save piece integer Y minus eight as vertical origin.
87:EF7B  16   8   LDA #$0000
87:EF7E  16   8   JSL $848011       ; Use the coordinate-preserving entry with program zero.
87:EF82  16   8   JML $828398       ; Clear the piece record after the patch.
```

### 87:EF86

Reduce the rebound speed.

```asm
; Source    M   X   Instruction       Interpretation
87:EF86  16   8   EOR #$FFFF        ; Negate the incoming word with complement and increment.
87:EF89  16   8   INC A
87:EF8A  16   8   LSR A
87:EF8B  16   8   LSR A             ; The two logical shifts divide its unsigned magnitude by four.
87:EF8C  16   8   STA $1C           ; Store the reduced positive upward speed.
87:EF8E  16   8   JML $8280B4       ; Common tail also receives byte A on the airborne path.
```

### 84:8000

Select absolute foreground mode for the six exit rows.

```asm
; Source    M   X   Instruction       Interpretation
84:8000   8   8   PHP               ; Save caller status before forcing byte widths.
84:8001   8   8   SEP #$30
84:8003   8   8   STZ $002C         ; Clear the four coordinate-bias bytes at $002C through $002F.
84:8006   8   8   STZ $002D
84:8009   8   8   STZ $002E
84:800C   8   8   STZ $002F
84:800F   8   8   BRA $84:8014      ; Skip the relative entry and reuse the stage lookup.
```

### 84:8011

Keep the piece-relative foreground origin.

```asm
; Source    M   X   Instruction       Interpretation
84:8011  16   8   PHP               ; Save the word accumulator status from the piece path.
84:8012  16   8   SEP #$30          ; Use byte widths without erasing the coordinate bias.
```

### 84:8014

Read the bank $84 stage-command pointer.

```asm
; Source    M   X   Instruction       Interpretation
84:8014   8   8   XBA
84:8015   8   8   LDA #$00
84:8017   8   8   XBA
84:8018   8   8   ASL A             ; Double command zero through six. These commands leave carry clear for the later ADC.
84:8019   8   8   TAY
84:801A   8   8   PHD
84:801B   8   8   PHB
84:801C   8   8   LDA #$84
84:801E   8   8   PHA
84:801F   8   8   PLB               ; Set DBR to $84.
84:8020   8   8   PEA $0000
84:8023   8   8   PLD               ; Set D to zero while preserving the calling record on the stack.
84:8024   8   8   TYA
84:8025   8   8   LDX $1F7A         ; Read stage index two.
84:8028   8   8   ADC $B8A2,X       ; Add byte $63 at $84:B8A4 to the doubled command.
84:802B   8   8   TAX
84:802C   8   8   LDA $B8A2,X       ; Load the low byte at $84:B905 + 2*command.
84:802F   8   8   STA $20           ; Store it at scratch $20.
84:8031   8   8   LDA $B8A3,X       ; Read the high byte at the next address.
84:8034   8   8   STA $21           ; Complete the two-byte offset in bank $84. The script interpreter lies outside this slice.
```

### 80:D550

Resolve regular actors $09 and $4D.

```asm
; Source    M   X   Instruction       Interpretation
80:D550  16   8   SEP #$20          ; Restore byte A after position snapshots in the regular object sweep.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear bit 7 of the frame flags.
80:D556   8   8   LDA $0A           ; Read the assigned actor type.
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; The doubled type selects a program-bank word at $80:F8F3 + 2*type.
```

### 80:F9F4

RT-55J long-call bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F9F4   8   8   JSL $81CC03       ; Pass the regular record as direct page.
80:F9F8   8   8   RTS
```

### 80:FB48

Body capsule long-call bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FB48   8   8   JSL $87CA7B       ; Pass the regular record as direct page.
80:FB4C   8   8   RTS
```

### 81:CC03

Locate the tracked enemy final phase.

```asm
; Source    M   X   Instruction       Interpretation
81:CC03   8   8   LDA $33
81:CC05   8   8   TSB $11           ; Merge stored flags.
81:CC07   8   8   LDX $01           ; Read the enemy phase, separate from the event phase.
81:CC09   8   8   JSR ($CC67,X)     ; The sixth program-bank word selects the retirement handler.
```

### 81:CC40

Identify the negative weapon-result transition.

```asm
; Source    M   X   Instruction       Interpretation
81:CC40   8   8   BEQ $81:CC60      ; Zero bypasses this path after the weapon check at $81:CC3C.
81:CC42   8   8   BPL $81:CC54      ; A positive result also skips the final phase transition.
81:CC44   8   8   INC $37           ; Increment the enemy-local latch.
81:CC46   8   8   LDA #$0A
81:CC48   8   8   STA $01           ; Select final phase $0A.
81:CC4A   8   8   STZ $02           ; Clear its initialization byte. This does not yet clear occupancy.
```

### 81:CEC6

Retire the tracked slot after a separate 120-update phase.

```asm
; Source    M   X   Instruction       Interpretation
81:CEC6   8   8   LDA $02
81:CEC8   8   8   BNE $81:CED0      ; Skip initialization if the latch is nonzero.
81:CECA   8   8   LDA #$78
81:CECC   8   8   STA $34           ; Set 120 on first entry.
81:CECE   8   8   INC $02           ; Mark the countdown initialized.
81:CED0   8   8   REP #$20
81:CED2  16   8   LDA #$FFE1
81:CED5  16   8   STA $0000         ; Prepare two signed bounds and two extents in scratch.
81:CED8  16   8   STA $0002
81:CEDB  16   8   LDA #$003F
81:CEDE  16   8   STA $0004
81:CEE1  16   8   STA $0006
81:CEE4  16   8   LDA #$0003
81:CEE7  16   8   STA $0008         ; Pass the local parameter three.
81:CEEA  16   8   SEP #$20
81:CEEC   8   8   JSL $84A4C6       ; Request the secondary effect.
81:CEF0   8   8   DEC $34           ; The first final-phase tick also decrements the timer.
81:CEF2   8   8   BNE $81:CEF8      ; A nonzero result leaves the slot occupied.
81:CEF4   8   8   JSL $828398       ; Clear the actor record only on expiry. The room observes occupancy later through its saved pointer.
81:CEF8   8   8   RTS
```

### 87:CA7B

Follow the capsule initializer.

```asm
; Source    M   X   Instruction       Interpretation
87:CA7B   8   8   LDX $01           ; Index by the capsule phase.
87:CA7D   8   8   JMP ($CA80,X)     ; Word zero reaches the stage test.
```

### 87:CA86

Select the ordinary stage branch.

```asm
; Source    M   X   Instruction       Interpretation
87:CA86   8   8   LDX $1F7A         ; Load stage number in byte X.
87:CA89   8   8   CPX #$03
87:CA8B   8   8   BNE $87:CAB9      ; Stage two skips the special stage-three path.
```

### 87:CAB9

Honor existing ownership before positioning the capsule.

```asm
; Source    M   X   Instruction       Interpretation
87:CAB9   8   8   LDY $D362,X       ; With DBR $86, stage two reads ordinal 2 at $D364.
87:CABC   8   8   LDA $D3D5,Y       ; Ordinal 2 selects mask $04 at $D3D7.
87:CABF   8   8   AND $1F99         ; Read the same ownership byte tested by the event.
87:CAC2   8   8   BEQ $87:CAC8      ; Only an unowned part proceeds to initialization.
87:CAC4   8   8   JML $828398       ; With Body owned the capsule frees itself. Event phase $0A independently accepts this ownership.
```

### 87:CAC8

Initialize the unowned stage-two capsule from its own table.

```asm
; Source    M   X   Instruction       Interpretation
87:CAC8   8   8   JSL $82827D       ; Run shared initialization.
87:CACC   8   8   STZ $18
87:CACE   8   8   STZ $26           ; Clear the contact amount.
87:CAD0   8   8   LDA #$02
87:CAD2   8   8   STA $12
87:CAD4   8   8   STA $30
87:CAD6   8   8   LDA #$01
87:CAD8   8   8   STA $27           ; Set the capsule health byte to one.
87:CADA   8   8   STZ $0F
87:CADC   8   8   LDA #$25
87:CADE   8   8   STA $10
87:CAE0   8   8   LDA #$02
87:CAE2   8   8   STA $02           ; Set the initial local step to two.
87:CAE4   8   8   REP #$20
87:CAE6  16   8   LDA $1F7A
87:CAE9  16   8   AND #$00FF        ; Retain the stage byte only.
87:CAEC  16   8   ASL A
87:CAED  16   8   ASL A             ; Two shifts produce a four-byte row offset.
87:CAEE  16   8   TAX
87:CAEF  16   8   LDA $D33E,X       ; Stage two reads $06D8 at $86:D346.
87:CAF2  16   8   STA $05           ; Assign X = 1752.
87:CAF4  16   8   LDA $D340,X       ; The next word at $86:D348 is $01F0.
87:CAF7  16   8   STA $08           ; Assign Y = 496.
87:CAF9  16   8   LDA #$D316
87:CAFC  16   8   STA $20           ; Install the capsule descriptor.
87:CAFE  16   8   LDA #$B2E0
87:CB01  16   8   STA $31           ; Store the second local offset.
87:CB03  16   8   SEP #$20
87:CB05   8   8   LDA $1F7A
87:CB08   8   8   CMP #$02
87:CB0A   8   8   BEQ $87:CB10      ; Stage two enters the extra initialization path.
87:CB0C   8   8   CMP #$05
87:CB0E   8   8   BNE $87:CB15      ; Stage five can also reach it.
87:CB10   8   8   STZ $02           ; Reset the local step.
87:CB12   8   8   JSR $CF38         ; Call the local setup helper.
87:CB15   8   8   RTL
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/x1-chameleon-arena.md`
- `tools/levels/hooks/chameleon.py`
- `XSharp.LevelSandbox/Assets/Levels/X1/02.xlevel`
- `XSharp.Bosses.X1/Module.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp/Engine/Entities/Objects/ArmorCapsule.cs`
- `XSharp/Engine/Entities/Objects/ArmorCapsule.X1.cs`
- `docs/parity/x1-capsule-world-source.json`

## Open questions

- The capsule reservation failure ends in RTS at $87:FC43 despite the JSL veneer and JMP phase dispatch. The writes before it are verified, but a clean return or successful exit after that failure is unproven.
- The miniboss reservation failure jumps directly to phase $0C with zero timer and counter. A subsequent ordinary countdown wraps and the first foreground selector is zero. No live pool exhaustion, later command handling or complete fallback sequence was tested.
- The event placement is in events/native.json. The exported entities use a proximity-based func_capsule at (1752,496) and the reviewed X1 module has no RT-55J room factory. No playable encounter or frame timing was validated.
- The exact placement activation window, mapping of placement flags to active status, slot reuse, object-group completion and wider meanings of $1F49 and $1F3F are unresolved. Table reads for the capsule assume the regular actor DBR $86. The foreground interpreter explicitly sets DBR $84.
